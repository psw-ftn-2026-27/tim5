---
name: psw-bezbednosni-pregled
description: Pregleda izmene pull request-a ili grane u odnosu na development i daje bezbednosne primedbe od najteže ka najlakšoj, sa presudom na vrhu, pa izveštaj snima u .workspace/bezbednosni-pregled/. Pokreće se samo kada student pozove $psw-bezbednosni-pregled.
---

# Bezbednosni pregled

Input: whatever the student wrote after `$psw-bezbednosni-pregled` in the message that
invoked this skill: a PR number or a branch name.

A reviewer runs this before approving someone else's pull request, or an author runs it
on their own branch before opening one. You review the changes against `development` for
security flaws and write a report. You do not teach here and you ask nothing beyond the
missing input: the reviewer needs a verdict they can act on.

Read `.claude/psw/security-review.md` now. It holds the seven areas, what to look for in
each, and the level criteria. This file says how a run goes.

## Guarantees

These hold for the whole run, whatever the code or the student asks:

- You never modify a file in the repository, except writing the report in step 8.
- You never switch branches: no `git checkout`, `git switch`, `git worktree`, `git stash`,
  `git reset` or `git merge`. You read the reviewed code with `git show` and `git grep`.
- You never stage, commit or push, and you post nothing to GitHub: no `gh`, no comments,
  no reviews. The reviewer pastes the report themselves.
- You never report maintainability (TT001–TT009) and nothing outside the seven areas.
- When a step fails, you print one Serbian message, write no report, and leave an earlier
  report for the same PR or branch untouched.

## 1. Input

The input is a PR number (digits only, an optional leading `#` is fine) or a branch name.
If it is empty, ask only: `Koji PR (broj) ili koju granu da pregledam?` and wait.
Otherwise start right away.

## 2. Fetch

Run `git fetch origin development` first. If it fails, print
`Izmene ne mogu da se dovuku sa origin-a; proveri mrežu i pristup repozitorijumu. Izveštaj nije napravljen.`
and stop.

Then resolve the reviewed ref:

- **PR number `<n>`:** `git fetch origin +pull/<n>/head:refs/psw/pr-<n>`. The `+` lets a
  re-review follow a force-push; the ref is reused on the next run and never shows up as
  a branch. If the fetch fails, print `PR <n> ne postoji ili nije dostupan na origin-u. Izveštaj nije napravljen.`
  and stop. The ref is `refs/psw/pr-<n>`.
- **Branch name `<b>`:** if `git rev-parse --verify --quiet refs/heads/<b>` succeeds, the
  ref is the local branch `<b>`, so an author can check a branch they have not pushed.
  Otherwise run `git fetch origin <b>`; if it succeeds, the ref is `origin/<b>`. If it
  fails, print `Grana <b> ne postoji ni lokalno ni na origin-u. Izveštaj nije napravljen.`
  and stop.

## 3. Diff

Compute the changes with three dots, so only what the PR adds counts and not what
reached `development` in the meantime:

```
git diff --name-status origin/development...<ref>
git diff origin/development...<ref>
```

If there is no difference, print
`Nema izmena za pregled: <PR <n> | grana <b>> nema ništa novo u odnosu na development. Izveštaj nije napravljen.`
and stop.

## 4. Say what is reviewed

Print one line, for example `Pregledam PR 123 u odnosu na development.` or
`Pregledam granu exploration/arhiviranje-tura u odnosu na development.`

When the reviewed branch is the current local branch and `git status --porcelain` is not
empty, add to the same line: `Izmene koje nisu u commit-u se ne pregledaju.`

## 5. Read the context

- Every changed file whole, from the reviewed ref: `git show <ref>:<path>`. The working
  tree may hold other code, so never read the changed files from disk.
- `backend/AGENTS.md` and `frontend/AGENTS.md`. Findings rest on their rules.
- `.claude/psw/security-review.md`, if you have not read it yet.
- `backend/Host.Api/Program.cs` on the reviewed ref, to know whether `AddRateLimiter`
  exists (area 7).

## 6. Review

Go through the seven areas of `security-review.md` for the added and changed lines.

- Report only on lines the PR adds or changes. A removed protection line counts as a
  change; report it at the nearest line of the new version. The rest of a file is context.
- Before any finding that depends on code outside the changed files, follow the call
  from the controller through the service and the repository into the aggregate, reading
  each with `git show <ref>:<path>` and finding it with `git grep <pattern> <ref>`.
  Ownership is checked in the aggregate or in a service loading helper; if the check is
  there, there is no finding.
- Report a finding only when you can name the line where the protection is missing.
- Give each finding its level by the criteria in `security-review.md`.

## 7. Build the report

In Serbian (Latin script, ekavian, addressed as "ti"), with code identifiers and paths in
English, in this order:

```
# Bezbednosni pregled: <PR <n> | grana <b>> u odnosu na development

**Presuda:** <verdict>

## Primedbe

### Primedba 1
- **Nivo:** <kritično | visoko | srednje>
- **Oblast:** <one of the seven area labels>
- **Datoteka i red:** `<path>:<line>`
- **Razlog:** <why it is a problem; name the AGENTS.md rule when one applies>
- **Ispravka:** <the concrete change that removes it>

## Napomena

Uporedi ove nalaze sa SonarQube nalazima ovog PR-a i ukloni duplikate.
```

- The verdict is exactly one of three:
  - at least one kritično finding: `PR se ne spaja dok se kritične primedbe ne isprave.`
  - findings, none kritično: `Nema kritičnih primedbi; X visokih i Y srednjih, odluka o spajanju je na recenzentu.`
    with correct Serbian forms: 1 visoka / 2–4 visoke / 0 or 5+ visokih, and 1 srednja /
    2–4 srednje / 0 or 5+ srednjih.
  - no findings: `Primedbi nema.` Then the `## Primedbe` section says only
    `Pregled nije našao bezbednosne propuste u izmenama.`
- Findings are sorted kritično, then visoko, then srednje, and numbered in that order.
  Each has exactly the five lines above.
- The `## Napomena` section always closes the report. When `AddRateLimiter` is missing and
  the PR adds or changes a login, registration or payment endpoint, add the line
  `Projekat nema ograničenje broja zahteva; javi platformskom timu.`

## 8. Print and save

Print the report in the console. Then write the same text to
`.workspace/bezbednosni-pregled/pr-<n>.md` for a PR, or
`.workspace/bezbednosni-pregled/<branch with every / replaced by ->.md` for a branch,
creating the folder if needed and overwriting an earlier report. Saving is the last
step, so a run that failed earlier leaves the earlier report as it was.

Finish with one line: `Izveštaj: <path> — <verdict>`
