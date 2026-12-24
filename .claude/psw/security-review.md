# Security review

Shared reference for `psw-bezbednosni-pregled`: the seven areas a review covers, what to
look for in each in this project, and how a finding gets its level. The skill says how a
run goes; this file says what counts as a finding.

Report only what falls in one of the seven areas, on a line the PR adds or changes (a
removed protection line, such as an `[Authorize]` or an ownership check, counts as a
change of the code around it). Report a finding only when you can point to the line where
the protection is missing. Never report maintainability; the TT001–TT009 analyzer measures
it (method length, complexity, parameter count, class size, WMC, nesting, method count,
coupling, inheritance depth). Architecture or style rules that carry no security
consequence are not findings either.

## Areas

Use these Serbian labels in the report's `Oblast` line.

### 1. Autorizacija

- A controller or action in `<Name>.Api` without `[Authorize]` or
  `[Authorize(Roles = "...")]` (roles: `explorer`, `administrator`). `Host.Api` sets no
  fallback policy, so an endpoint without the attribute is open to anyone, logged in or
  not. `[AllowAnonymous]` belongs only on deliberately public reads, like the existing
  `ImageViewingController`.
- A role broader than the use case: an administrator action reachable by `explorer`.
  A class attribute and an action attribute both apply.
- The caller's identity comes only from `User.GetUserId()` in the controller, passed to
  the service as `Guid userId`. A user, author, owner or tourist ID taken from the route,
  the query or the DTO and used to act as, or on behalf of, the caller is a finding.
- A resource loaded by an ID from the request without comparing its owner with the
  caller's ID. Ownership is checked in one of two places, and you must follow the call
  into both before reporting:
  - the aggregate, in a method that takes the requester's ID (`Product`, `Bundle`
    compare `OwnerId`; `Notification.Delete(requesterId)` and `MarkAsRead(requesterId)`
    call `EnsureRecipient`);
  - a loading helper in the service, such as `GetOwnedTourAsync` in Exploration, which
    throws `NotFoundException` for someone else's tour.
  For a "my ..." query, the read repository must filter by the caller's ID.
- On the frontend, a hidden button or route is not authorization. A PR that protects
  something only in the client, with no backend check, is a finding on the backend line.

### 2. Validacija unosa

- The domain is the only validator (aggregate constructors and methods throw
  `DomainException`); there is no validation layer at the API. Security-relevant input
  that reaches state without a domain check (a negative amount or quantity, an unbounded
  collection) is a finding.
- Raw SQL built from input (`FromSqlRaw`, `ExecuteSqlRaw` with concatenation or
  interpolation).
- Uploads. On the server, image bytes go through `ImageFile` and `UploadedImage` from
  `Shared.Domain/Images` (size, dimensions and real format checked from the content) and
  `UploadQuota`; the endpoint carries
  `[RequestSizeLimit(ImageFile.MaxSizeInBytes + 64 * 1024)]` (see
  `KeyPointAuthoringController.UploadImage`). On the client, files are picked only through
  `shared/image-picker` (`app-image-picker`). Bypassing it is a finding: a module's own
  `<input type="file">` or upload service, a server endpoint that stores bytes without
  `ImageFile`, no request size limit, or a file name from the user used as a path.
- Markdown and HTML. The client renders no markdown and no `[innerHTML]` today. A PR
  that introduces `[innerHTML]`, `bypassSecurityTrust*`, `DomSanitizer`, a markdown
  library, or direct DOM writes (`nativeElement.innerHTML`) for user-written content
  (blogs, comments, descriptions) is a finding. The token is in `localStorage`
  (`core/auth`), so script in the page can read it.

### 3. Tajni podaci

- Local development values (connection string with `postgres`/`admin`, the dev JWT key,
  the local mail server) live in `backend/Host.Api/appsettings.Development.json`; those
  known values are not findings. Production values are deliberately blank in
  `appsettings.json` (`ConnectionStrings:Database`, `Jwt:Key`, `Mail:Host`).
- A real key, password, token or connection string in `appsettings.json`, in C# or
  TypeScript code, in `.github/` workflows, or in a committed `.env` file. Anything in
  Angular code reaches every browser. Test JWTs from `ExplorerApiFactory` are not findings.

### 4. Osetljivi podaci u DTO objektima i logovima

- The Application DTO is the wire contract: every field in it reaches the client, and
  the mirrored type in `modules/<name>/api/` shows it. A new field carrying an email,
  a password or hash, a token, a gift card or coupon code of someone else, another user's
  balance or purchases, or other internals the screen does not need is a finding. Toward
  other modules, `IIdentityApi` returns only `UserSummaryDto(UserId, Username)`.
- Another user's ID in a DTO, next to their username, is not a finding: the caller's
  identity always comes from the token, so the ID opens nothing. It is a finding only when
  some endpoint accepts it as the caller's identity (area 1), or when it sits next to
  personal data such as an email.
- `ExceptionHandlingMiddleware` sends a `DomainException` or `NotFoundException` message
  to the client as the ProblemDetails title, and answers anything else with a generic
  500. A domain message that contains another user's data or a secret is a finding, as is
  a new try/catch that returns exception details or a stack trace.
- An `ILogger` call that logs a password, a token, the `Authorization` header, a code,
  or a whole request DTO.
- An analytics event (`shared/analytics`) with a personal parameter: name, email,
  username or user ID (its README forbids them).

### 5. Novac i duplo plaćanje

- Payment owns money: shopping and checkout (`ShoppingService.CheckoutAsync`), wallets,
  gift cards, coupons, discounts, deposits and reversals (administrator).
- A price, total, discount or amount taken from the client and charged. Checkout prices
  from the server and only compares the client's `ShownTotal`; keep it that way.
- A charge that a repeated request can make twice (double click, retry): no check that
  the item is already owned or the cart already paid, a code that can be redeemed more
  than allowed, a balance checked in one step and deducted in another.
  `Wallet` and `ShoppingCart` carry an `xmin` row version so concurrent writes fail;
  a new aggregate holding money without one, or a deduction that bypasses those
  aggregates, is a finding.
- A background job handler that charges or credits: jobs run at least once, so a
  handler must tolerate a repeated call.
- Do not report the cross-module non-atomicity itself: `backend/AGENTS.md` accepts it on
  purpose.

### 6. JWT i WebSocket

- Token validation is configured in `backend/Host.Api/Program.cs`: issuer, audience and
  the symmetric key from the `Jwt` section. Turning any validation off
  (`ValidateLifetime`, `ValidateIssuerSigningKey`, `ValidateIssuer`, `ValidateAudience`,
  `RequireSignedTokens` set to `false`), a hardcoded key, or a much longer
  `Jwt:ExpirationMinutes` (360 in `appsettings.json`, 60 in development) is a finding.
- The `access_token` query string is accepted only for paths under `/hubs`, because a
  browser cannot set the header on a WebSocket. Widening that condition is a finding.
- On the client, `core/auth` stores the token and `authInterceptor` attaches it. Module
  code that reads, stores, logs or puts the token into a URL (other than the SignalR
  connection to `/hubs`) is a finding.
- Hubs carry `[Authorize]` (`NotificationHub`, mapped at `/hubs/notifications`) and send
  to a user with `Clients.User(id)` where the ID comes from the server. A hub without
  `[Authorize]`, a hub method that takes a user ID or group name from the client and
  sends to it, or a broadcast with `Clients.All` of user data is a finding.

### 7. CORS i ograničenje broja zahteva

- No CORS is configured: in development the client reaches `/api` and `/hubs` through
  `frontend/proxy.conf.json`, in production through nginx on the same origin. A PR adding
  CORS with `AllowAnyOrigin`, `SetIsOriginAllowed(_ => true)`, or credentials with a
  wildcard origin is a finding.
- Rate limiting: first check whether `backend/Host.Api/Program.cs` (on the reviewed ref)
  calls `AddRateLimiter`.
  - While it does not, missing rate limiting is never a finding; it is a platform matter,
    not this PR's mistake. If the PR adds or changes a login, registration or payment
    endpoint, the report's closing note gets the extra line
    `Projekat nema ograničenje broja zahteva; javi platformskom timu.` It does not affect
    the verdict.
  - Once it does, a new or changed endpoint without a rate limit is a finding: visoko on
    login, registration or payment, srednje elsewhere.

## Levels

Use these Serbian labels in the report's `Nivo` line.

- **kritično**: the answer is "da" to "Može li bilo koji korisnik, prijavljen ili ne,
  običnim zahtevom doći do tuđih podataka, tuđeg novca ili tajnog ključa?"
- **visoko**: the flaw exists but needs an extra condition, or causes no immediate harm.
  A possible double payment is always visoko. Missing rate limiting on login,
  registration or payment is always visoko, under the rule in area 7.
- **srednje**: it weakens a defence without immediate harm, for example a too-open CORS
  policy, or missing rate limiting on an endpoint that is neither login nor payment
  (under the rule in area 7).
