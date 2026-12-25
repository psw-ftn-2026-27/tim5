# Backend

Mandatory patterns for `backend/`. The root `AGENTS.md` holds the project context and
the rules that apply to both tiers; this file adds the backend-specific ones. If a
pattern you are about to write is not described here, stop and ask.

## Shape

One deployable ASP.NET Core host. One database. One schema per module. No foreign keys
across schemas. A module refers to another module's data by ID only and resolves it
through that module's public surface, never with a join.

```
backend/
  Explorer.slnx                    solution (slnx format)                    [platform]
  Directory.Build.props            net10.0, Nullable, TreatWarningsAsErrors  [platform]
  Directory.Packages.props         central package versions                  [platform]
  Host.Api/                        composition root: program, JWT validation
                                   (also from the access_token query string
                                   for /hubs), SignalR, exception middleware,
                                   OpenAPI + Scalar, health check at
                                   /api/health                               [platform]
  Host.Tests/                      ArchUnitNET architecture tests; the host-
                                   level integration test (health check)     [platform]
  Shared/
    Shared.Domain/                 Entity, AggregateRoot, PageResult,
                                   DomainException, NotFoundException;
                                   Images/: UploadedImage (shared aggregate),
                                   ImageFile (value object), UploadQuota
                                   (domain service); Jobs/: ScheduledJob
                                   (shared aggregate); Mail/: MailTemplate
                                   (value object)                            [platform]
    Shared.Api/                    ClaimsPrincipal.GetUserId()               [platform]
    Shared.Infrastructure/         AddModuleDbContext (Npgsql, schema-per-
                                   module, per-schema migrations history);
                                   ConfigureUploadedImages (EF mapping each
                                   module using images calls from its own
                                   DbContext, so the table is in its schema) [platform]
    Shared.Jobs.Contracts/         IJobScheduler, IJobHandler,
                                   IPeriodicJobHandler: background jobs for
                                   modules, references nothing               [platform]
    Shared.Jobs/                   single project like Identity: the
                                   scheduling service, Hangfire adapter,
                                   jobs schema, jobs demo and jobs overview
                                   endpoints; see its README                 [platform]
    Shared.Jobs.Tests/                                                       [platform]
    Shared.Mail.Contracts/         IMailSender: mail to users for modules,
                                   references nothing                        [platform]
    Shared.Mail/                   single project like Shared.Jobs: sending
                                   and delivery over Hangfire, SMTP adapter
                                   (optional login and STARTTLS),
                                   mail demo endpoint; declares the address
                                   port Identity implements; see its README  [platform]
    Shared.Mail.Tests/                                                       [platform]
    Shared.Tests/                  ExplorerApiFactory (per-assembly test DB,
                                   reseed, test JWTs, background job server
                                   off, job test helpers), WellKnownUsers    [platform]
  Modules/
    Identity/
      Identity/                    single project, platform-owned, see below [platform]
      Identity.Contracts/          IIdentityApi: usernames for other modules  [platform]
      Identity.Tests/                                                        [platform]
    <Name>/
      <Name>.Api/                  API controllers, speaking Application DTOs
      <Name>.Application/          services, DTOs, mapper profile (AutoMapper), port interfaces
      <Name>.Contracts/            inter-module interface, where modules interact through RPC
      <Name>.Domain/               entities, value objects, domain services, invariants
      <Name>.Infrastructure/       Persistence/ (DbContext, EF config, repositories,
                                   migrations, module initializer), DI. Future non-persistence
                                   adapters (e.g. an external API client) get sibling folders
      <Name>.Tests/                Unit/ and Integration/ folders
```

Tests live inside the module folder they test, so a team's ownership is one folder. There
is no separate tests tree; the arch tests and the host-level integration test sit in
`Host.Tests` beside the host.

Five source projects per module. That is deliberate: `<Name>.Api` referencing only
`<Name>.Application` means an endpoint physically cannot name the `DbContext`, so the
usual novice shortcut of querying the database straight from an endpoint does not compile.
The compiler enforces the layering instead of a reviewer having to spot it.

## Reference rules

- `Domain` references `Shared.Domain` and nothing else. No EF Core, no ASP.NET.
- `Application` references `Domain`, its own `Contracts`, `Shared.Jobs.Contracts`, and
  `Shared.Mail.Contracts`. Never `Infrastructure`, never ASP.NET.
- `Contracts` references nothing. Primitives, IDs, and contract types built from them.
- `Api` references `Application` and `Shared.Api`, plus
  `<FrameworkReference Include="Microsoft.AspNetCore.App" />`.
- `Infrastructure` references `Application`, `Domain`, and `Shared.Infrastructure`.
  The one exception is `Notifications.Infrastructure`, which also has
  `<FrameworkReference Include="Microsoft.AspNetCore.App" />`, because it holds the
  SignalR hub and the adapter that sends live notifications through it.
- A module may reference another module's `Contracts` project and nothing else from it.
- No module references `Identity`. Other modules carry a `UserId` as a plain ID. A
  module that needs usernames references `Identity.Contracts` from its `Application`,
  the same way it would reference another module's `Contracts`.
- No module references `Shared.Jobs`; background jobs are reached only through
  `Shared.Jobs.Contracts`, which references nothing.
- No module references `Shared.Mail`; mail is reached only through
  `Shared.Mail.Contracts`, which references nothing. `Identity` references `Shared.Mail`
  to implement the port through which the mail service reads a user's address.
- `Host.Api` references every module's `Infrastructure` (for DI) and `Api` (for controller
  discovery), plus the `Identity`, `Shared.Jobs`, and `Shared.Mail` projects.

Verified by ArchUnitNET in `Host.Tests` and run in CI. If you add a project reference,
expect the arch tests to have an opinion about it.

## Project SDKs and build

Only `Host.Api` uses `Microsoft.NET.Sdk.Web`. Every other project, including `<Name>.Api`,
is a plain `Microsoft.NET.Sdk` class library. `<Name>.Api` gets the ASP.NET types through a
`FrameworkReference`, not a NuGet package, so there is no version to drift.

Central package management: `Directory.Packages.props` pins every version; project files
carry versionless `PackageReference` lines. `Directory.Build.props` turns on nullable
reference types and treats warnings as errors, solution-wide. Both files are
platform-owned.

AutoMapper is pinned to 16.3.0 and runs without a license key; this is a settled
platform decision. Do not change the version or add a license key.

## Identity

Identity is a deliberate exception to the module structure: one platform-owned project
that feature teams use but never modify or reference. It holds ASP.NET Core Identity on
the `identity` schema, register/login endpoints issuing JWTs (registration takes an
email, a unique username and a password; login is by email), and role seeding at
startup (`administrator`, `explorer`). Demo users are seeded in Development with the
development password; in Production, with `DemoContent:Enabled` set and no user yet, only
the demo explorers are seeded, with `DemoContent:Password`. In Production the initializer
then creates one administrator from the `Admin` settings when no
administrator exists, never changes an existing account, and fails the start when none
exists and the settings are missing. The details live in the project itself.

Its public surface toward other modules is `Identity.Contracts`, which references
nothing. `IIdentityApi` offers `SearchByUsernameAsync(term, limit)` and
`GetByIdsAsync(userIds)`, both returning `UserSummaryDto(UserId, Username)` and nothing
more; the implementation lives in the `Identity` project. Extending it follows the same
rule as any contract: minimal, and only for a need a module actually has.

What matters outside it: token validation is configured in `Host.Api`; role checks are
`[Authorize(Roles = ...)]` attributes on controllers or actions. Controllers read the
caller's ID with `User.GetUserId()` from `Shared.Api` and pass it to application
services as an explicit `Guid userId` parameter. There is no ambient current-user
abstraction.

Migrations are added with `dotnet ef` (tool manifest in `.config/`), e.g.
`dotnet ef migrations add X --project Modules/Identity/Identity --startup-project Host.Api --context IdentityModuleDbContext`.
`--context` is required because `Host.Api` registers every module's `DbContext`.

## Application layer patterns

**No MediatR. No CQRS in the read-model sense.** What we keep is command/query separation
as a structuring discipline: a method either changes state and returns little, or returns
data and changes nothing. Never both.

The application layer is organized by use case, not as a mirror of the domain. Below the
application layer the code is shaped by data: aggregates own the domain, the persistence,
and the test seeds. From the application layer outward it is shaped by use cases:
application classes, controllers, and integration tests.

Related use cases form a group with its own folder and use-case-named classes:

- `<UseCaseGroup>Service` for commands. Public sealed class, no interface. Constructor
  injects `I<Aggregate>Repository` and `IUnitOfWork`. A command method loads the
  aggregate, calls a method on it, and saves once.
- `<UseCaseGroup>Queries` for reads. Public sealed class, no interface. Constructor
  injects `I<Aggregate>ReadRepository` (or its group's read repositories once that one is
  split, see **Read side**), plus `I<Aggregate>Repository` when a read needs a
  domain-computed value, plus other modules' contracts when it composes data across
  modules. Returns DTOs, never mutates, never saves (an architecture test forbids a
  `*Queries` class from depending on `IUnitOfWork`).

Exploration, for example, has `TourAuthoring` and `TourBrowsing`. Group names often
start with the aggregate name because use cases cluster around aggregates, but a group
spanning aggregates is named after the use case alone. Controllers only ever inject
these service and queries classes; command/query separation lives one level down, in
the two repository interfaces.

**DTO placement.** A DTO is born in the use-case folder that accepts or returns it and
moves to the aggregate-named folder (`Application/Tours/`, which also holds the two
repository interfaces) only when a second group needs it — the same promotion rule as
for `Shared`, one level down.

Business rules live in the domain, not in the service. A service method that contains an
`if` about business state is a smell; move it into the aggregate.

**Interfaces.** An interface earns its place when it points a dependency arrow backwards,
or when the caller lives in a different module. Otherwise write a sealed class. Do not
create `IOrderService` next to `OrderService`; `Api` already depends on `Application`, so
there is nothing to invert and the interface hides nothing.

Interfaces that do belong, all declared in `Application` and implemented in
`Infrastructure`:

- `I<Aggregate>Repository` for the write side, returning aggregates
- `I<Aggregate>ReadRepository` for the read side, returning DTOs (split by use case once it
  outgrows itself, see **Read side**)
- `IUnitOfWork`

Plus `I<Name>Api` in `Contracts`, implemented in `Application`.

**Repositories.** One per aggregate root, concrete and named, with its interface in the
aggregate-named folder. The write repository is never split. No `IRepository<T>`, no
`Find(Expression<Func<T, bool>>)`, no `IQueryable` crossing out of `Infrastructure`. Methods
are named after what the module actually needs and return aggregates.

**Unit of work.** `IUnitOfWork` has a single `SaveChangesAsync` method. The module's
`DbContext` implements it, which requires no code because the method is already there.
Commands call it exactly once, at the end. This is the transaction boundary.

**Read side.** `I<Aggregate>ReadRepository` is implemented in `Infrastructure` by
projecting directly to DTOs. Aggregates may also expose side-effect-free
query methods that return values derived from their own state; commands use them as guards,
and a read use case may reuse them instead of duplicating the derivation in SQL.

By default there is one `I<Aggregate>ReadRepository` per aggregate, in the aggregate-named
folder. When it outgrows itself (the maintainability analyzer flags a metric such as CBO on
it or its implementation), it may be split by use case:

- Each new interface serves the reads of one use-case group and lives in that group's
  folder. It is named after the group (`ITourAuthoringReadRepository`) or, when a group
  needs more than one, after the use case it serves (`ITourPreviewReadRepository`,
  `ITourSearchReadRepository` in `TourBrowsing/`).
- Reads that belong to no single group, such as those behind the module's contract, stay
  in `I<Aggregate>ReadRepository` in the aggregate-named folder.
- Implementations stay in `Infrastructure/Persistence/<Aggregate>/`, one class per interface.
- Split only when the analyzer flags it, not in advance. The platform team approves the
  split in the pull request.

Deciding how to answer a request, in order:

1. Does it change state? Command: the service loads the aggregate, calls a method on it,
   saves once.
2. Is it a list or view of things to display? Query: project through the read repository.
   Never load aggregates to display them.
3. Is it a derived value one aggregate can answer from its own state? Query: load the
   aggregate through `I<Aggregate>Repository` inside the queries class, call its query
   method, wrap the value in a DTO, and do not save.

The hard rule behind all three: queries never mutate and never call `SaveChangesAsync`.
Do not write a `CanX()` next to every command speculatively; the command throwing is the
check, and the query method appears only when a real read use case asks for it.

A list query whose result can grow unbounded returns `PageResult<T>` from `Shared.Domain`
and takes `page` and `pageSize`, clamped in the queries class; a naturally small list
(an author's own tours) may stay unpaged.

**Fat service guard.** If a service passes roughly seven public methods, raise it: the
use-case group has grown too broad and should split into smaller groups.

## Validation and errors

There is no validation layer at the API. Request binding does type-shape checking and
nothing more; the domain is the sole authority on what valid means. Invariants are
enforced in aggregate constructors and methods, which throw `DomainException` (or
`NotFoundException` where a referenced thing does not exist). One platform-owned
middleware in `Host.Api` maps `DomainException` to 400, `NotFoundException` to 404, and
anything else to a logged 500, all as ProblemDetails. Services and controllers contain no
try/catch and no validation code.

## Events

There are none. Modules communicate synchronously through `I<Name>Api` in `Contracts`.
No domain events, no integration events, no in-process bus. If a real cross-module
reaction need appears mid-semester, introducing a bus is a platform-team decision at that
point, not machinery installed in advance.

A contract may expose commands as well as queries. A cross-module command runs in the
callee's own transaction, so there is no atomicity across modules. This is a known and
deliberately accepted trade-off: it keeps inter-module calls on the RPC model students
already know, and the consistency gap is planned course material mid-semester, alongside
distributed transactions. Do not introduce compensating machinery for it.

## Background jobs

Behaviour that must happen at a point in time (a team changes state, a goal expires, a
discount ends) is a background job, not a timer or a hosted service of the module's own.
The platform's `Shared.Jobs` runs the jobs on Hangfire; a module sees only
`Shared.Jobs.Contracts`, already referenced from every `Application` project:

- `IJobScheduler.ScheduleJobAsync(kind, subjectId, runAt)` schedules a one-off job, or moves
  the existing job of the same kind and subject. `CancelJobAsync(kind, subjectId)` cancels
  it. The module injects `IJobScheduler` into its service like any other contract and calls
  it before its own `SaveChangesAsync`; the job is saved in the platform's own transaction,
  the accepted gap described under **Events**.
- A kind is a string the module owns, prefixed with its name (`social.team-expiry`). One
  kind and subject identify one job for good: an executed or cancelled job is not
  scheduled again.
- For each kind the module writes a sealed `IJobHandler` in its `Application` (in the
  use-case folder the job belongs to) and registers it in `AddXxxModule` with
  `services.AddScoped<IJobHandler, X>()`. The handler is a command: it loads the
  aggregate, calls a method on it, and saves once. It decides itself whether a late run
  still makes sense; the platform never skips a job.
- A periodic job is an `IPeriodicJobHandler`, registered the same way, and defined from the
  module initializer with `IJobScheduler.DefinePeriodicJob(kind, interval)` at startup.
- The platform runs a job at least once, retries a failing one up to three times, and
  logs every failure. A handler must therefore tolerate a repeated call.
- A job that still fails after the three retries is marked failed. The module can neither
  move nor cancel it; an administrator sees it on the jobs overview (`/platform/jobs`) and
  may retry it by hand, which runs the same job once more without new automatic retries.

The step-by-step guide, with examples, is `Shared/Shared.Jobs/README.md`.

## Mail

A module sends mail to platform users through `IMailSender` in `Shared.Mail.Contracts`,
already referenced from every `Application` project. It is injected into a service like
any other contract:

- `SendMail(subject, body, data, recipientIds)` takes a template as text, with
  placeholders such as `{teamName}`, the data that fills them, and the recipients as user
  IDs. The module writes its templates in its own code and never sees an address.
- A placeholder without a value (missing or blank) rejects the whole mail with a
  `DomainException` before anything is sent.
- Each recipient gets a background delivery of its own, run on Hangfire under the
  background job rules (at least once, three retries, every failure logged). A user who
  does not exist or a failing mail server shows up only there, never in the module's
  request. Nothing about a mail is stored.

The step-by-step guide, with examples, is `Shared/Shared.Mail/README.md`.

## Controllers

Attribute-routed API controllers in `<Name>.Api`, one per use-case group, marked
`[ApiController]` and routed under `api/<name>/...`. Controllers serving the same
aggregate share its route prefix (`TourAuthoringController` and `TourBrowsingController`
both route under `api/exploration/tours`) and must never declare the same verb and
route twice. Each `Api` project exposes one
`Add<Name>Controllers(this IMvcBuilder)` extension that registers its assembly as an
application part; `Host.Api` calls `AddControllers()` once and chains these. Controllers
inject the application service or the queries class directly. An action does exactly three
things: bind the request, call one application method, map the result to an HTTP response.

Actions return `ActionResult<T>`, never bare `IActionResult`: the OpenAPI document is
generated from the action signatures, so an untyped action documents nothing.

Controllers bind and return the module's Application DTOs directly; there is no second
set of request/response types in `Api`. The Application DTO is therefore the wire
contract, and the frontend's mirrored `api/` types change in the same commit when it
changes. An Api-local record
is the exception, introduced only when the wire shape genuinely diverges from the
application shape, and it needs a reason. DTOs never move to `Contracts`, and actions
never return domain entities (the arch tests enforce the latter).

## Visibility

`Contracts` faces other modules, `Api` faces the outside world; keep the two public
surfaces separate. A module's own DTOs never belong in `Contracts` — contract types are
separate, negotiated, and deliberately minimal. A module that receives another module's
contract type maps it into its own Application DTO; a contract type never crosses the
module's HTTP API, so the frontend only ever mirrors the module's own DTOs.

`Infrastructure` types are `internal` except the `AddXxxModule` extension method. The
`DbContext`, repositories, query implementations, and EF configurations are all internal,
with `InternalsVisibleTo` for the module's test project (declared in the `.csproj`).
Domain and Application types are public because sibling projects in the same module need
them.

## Testing

xUnit with FluentAssertions, pinned to FluentAssertions 7 (the last Apache-licensed line;
do not bump to 8 without a licensing discussion). One test project per module with
`Unit/` and `Integration/` folders. Test projects are exempt from the module reference
rules; they may reference `Host.Api`, `Shared.Tests`, and other modules' test projects.

**What gets a test.** Decided before any test is written:
- Domain rules or complex algorithms with few collaborators (aggregates, domain services,
  complex local technical experts): unit tests.
- Coordination of collaborators (application services): integration tests through HTTP,
  never unit tests with mocked repositories.
- Trivial or pass-through code (properties, DTOs, mapping, repositories, unit of work,
  controllers, thin library wrappers): no test of its own.
- A class that both coordinates and holds a rule: move the rule into the domain first.

Each rule is tested once, at the lowest level where it lives. A command's integration
tests cover the success case and one rejection per layer that can reject the request
(authentication, role, application service, domain).

**What a test asserts.** Keep a test only if a plausible code change could break it;
coverage is not a goal. Assert what the caller observes (return value, state, exception
type, status code, body, stored row), never implementation details (exception messages,
private state, call order). Test through the public entry point another layer calls;
objects an aggregate creates and owns are tested through the aggregate.

**Shape.** Names are domain sentences in snake_case, with no class, method, HTTP verb, or
status code. Arrange, Act, and Assert are separated by blank lines, without comments. Act
is one call, or one HTTP request; needing two means the aggregate lacks a method,
otherwise split the test. Repeated unit-test setup goes into a private method of the test
class; variations of primitive inputs use `[Theory]`. Tests share no mutable state.

**Integration tests.** Each concern has one channel. State enters only through seeds,
restored by `Reseed` before every test. The action is the single HTTP request.
Observation goes through `Factory.CreateContext<TContext>()`, read-only, opened in a
`using` where it is needed and never reused across Act. Never prepare state through
another endpoint or by writing through a context.

**Seeds.** `Integration/Seeds/` holds one static class of named instances per aggregate
and a module class gathering them in `All`. Instances are built only through
constructors and domain methods, as linear statements without branching, helpers, or
parameters; the name states the state, and a variation is a new instance. Tests refer to
rows by instance ID. Seed instances belong to integration tests and are never mutated
outside their static constructor.

**Assertions.** Commands: assert the response, then the database. Success requires the
written consequence; a rejection that reached the application layer requires its
absence; authentication and role rejections check only the response. Counts are
relative to a count read in Arrange. Queries: HTTP only, never a literal count; derive
expectations from seed `All`, or assert shape and membership by seeded ID. Read bodies
with the base class's `JsonOptions`.

**Wiring.** One `BaseIntegrationTest.cs` per test project: factory subclass, the
`Integration` collection fixture, and the abstract base class. Integration folders
mirror the application layer's use-case groups, with `<Group>CommandTests` and
`<Group>QueryTests` side by side. Feature-module tests authenticate with
`Factory.CreateClientFor(userId, role)` and `WellKnownUsers`; only `Identity.Tests`
uses the real register and login endpoints.

**Test doubles.** Only for an out-of-process dependency whose effects other systems see
and that has no test instance. Never for the database or the module's own classes.
The one exception is `Shared.Jobs.Tests`: its factory registers a recording `IJobHandler`
for a test-only kind via `ConfigureTestServices`, because a module's handler has no
observable effect of its own there. The Hangfire server is off in every test host
(`ExplorerApiFactory`), so no job runs in the background during a test; `ExecuteJob` and
`FailJob` are called directly on the service resolved from the factory. `Shared.Mail.Tests` applies the
rule itself: its factory replaces the SMTP mail server with a recording one, because the
mail server is an out-of-process dependency without a test instance. Its tests observe a
handed-over mail in Hangfire's storage and call `DeliverMail` directly, like `ExecuteJob`.

The Identity initializer's tests are a similar exception: their action is
`Factory.StartInProduction(settings)` in `Identity.Tests`, which starts the application once
more in the Production environment with the given settings, and the users it starts from
are set by a seed set reseeded in Arrange.

Two exceptions to the integration-test channels hold for every module that uses jobs.
A handler has no HTTP entry point, so its test's action is
`Factory.RunJobHandlerAsync(kind, subjectId)`. A module cannot open `JobsDbContext`, so
it seeds jobs with `Factory.ReseedJobs(...)` in its base class (with `[]` when it seeds
none) and observes them with `Factory.GetScheduledJob(kind, subjectId)`. See
`Shared/Shared.Jobs/README.md`.

Architecture tests in `Host.Tests` use ArchUnitNET and encode the reference rules above.
The module list in `BaseArchitectureTests` is the only place they change when a module
is added. Beside them, `Host.Tests/Integration/` holds the integration test of what the
host itself exposes (the health check at `/api/health`), wired like a module's tests.

## Conventions

- Each module wires itself through exactly two extensions, both called by `Host.Api` and
  nothing else: `AddXxxModule(IServiceCollection, IConfiguration)` in `Infrastructure`
  (which registers the module's `DbContext` on its own schema via `AddModuleDbContext`)
  and `Add<Name>Controllers(IMvcBuilder)` in `Api`. The one exception is Notifications,
  which adds a third, `MapNotificationsHub(IEndpointRouteBuilder)` in `Infrastructure`,
  so its SignalR hub can stay `internal` like every other Infrastructure type.
- EF mapping configuration is one static class per aggregate, `<Aggregate>Configuration`,
  exposing a `Configure<Aggregates>(this ModelBuilder)` extension and holding one private
  method per mapped type. `OnModelCreating` calls one extension per aggregate; inner
  entities never get a configuration class of their own.
- Aggregates generate their ID in the constructor (`base(Guid.NewGuid())`), never via EF
  value generation; seed data and tests depend on IDs existing before save.
- Local development configuration (connection string with `postgres`/`admin`, dev JWT
  key) lives in `appsettings.Development.json`. Production values are deliberately blank
  in `appsettings.json`.
- The OpenAPI document is at `/openapi/v1.json`; Scalar's browsable UI is at `/scalar`
  in development.
- No C# primary constructors. Dependencies are assigned to `readonly` fields in an
  explicitly written constructor, because constructor injection in that form is the
  prior knowledge students arrive with.
- No `CancellationToken` parameters in our own code, and tokens are not forwarded to
  framework calls. They appear only where a framework interface forces them into a
  signature (e.g. `IHostedService`), where they are accepted and ignored.

## Migrations

Each module's migrations live in `<Name>.Infrastructure/Persistence/Migrations/` and are
applied by the module initializer at startup (the jobs schema's live in
`Shared.Jobs/Infrastructure/Persistence/Migrations/`, `--context JobsDbContext`); there is no `database update` step. A
migration and the model snapshot are only ever added and removed through `dotnet ef`
(`--context <Name>DbContext`), never written, edited, or merged by hand. The steps are
in `docs/protocols/migracije-lokalni-rad.md`.

A migration may only extend the schema: its `Up` adds tables, columns or indexes and never
drops or renames a column or table. The previous version must keep running on the new
schema, because rolling the server back to it leaves the database as it is. Removing
something that is no longer used is a later migration, once no running version needs it. CI
rejects a pull request whose new migration has `DropColumn`, `DropTable`, `RenameColumn` or
`RenameTable` in `Up`.

Several branches may change the same module's model at once. Before merging the target
branch into a branch that carries a migration, check whether the target branch received a
migration of the same module in the meantime. If it did, or if a merge reports a conflict
on the snapshot, do not resolve it: follow `docs/protocols/migracije-resavanje-konflikata.md`,
which removes the branch's migration, merges, and regenerates it on top. A snapshot that
merges without a conflict is not evidence that the migrations are compatible. CI rejects a
pull request whose migration was generated without a migration of the same module that is
already on the target branch.

## Still open, ask before choosing

- **Mocking library.** Chosen when the first dependency that warrants a test double
  (see Testing) appears.
