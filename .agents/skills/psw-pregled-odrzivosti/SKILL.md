---
name: psw-pregled-odrzivosti
description: Reviews maintainability changes in a specific pull request and reports up to 10 justified findings in Serbian. Runs only when the student explicitly invokes /psw-pregled-odrzivosti.
---

# Pull request maintainability review

Input: whatever the student wrote after `/psw-pregled-odrzivosti` in the message that invoked this skill: a PR number or GitHub URL.

Review only the changes in the specified pull request against its target branch. Look for issues that make the changed code harder to understand or maintain. Do not repeat architecture or lint checks, comment on unchanged code, or change code.

## Guarantees

- Run only after the student explicitly invokes `/psw-pregled-odrzivosti`.
- Do not change the tracked working tree or application code, post GitHub comments or reviews, or merge the pull request.
- The only file write is the local report in `.workspace/pregled-odrzivosti/`.
- `git fetch` may update local Git metadata and refs, but does not change the remote repository.
- Do not treat uncommitted local changes as part of the pull request diff.
- Do not report a finding without a specific changed line that supports it.
- Do not present a maintainability review as a guarantee that the code has no functional, security, or other defects.

## 1. Input

Accept a pull request number (digits, optionally prefixed by `#`) or a GitHub URL of the form `https://github.com/<owner>/<repo>/pull/<number>`. The URL must refer to the repository configured as local `origin`; reject another host or repository. If the input is empty, ask only: `Koji PR (broj) ili koji GitHub link PR-a da pregledam?` and wait.

If the format is invalid, say in Serbian that the input must be a PR number or GitHub URL and that no report was created. Stop.

## 2. Resolve the pull request and its comparison

First try the available GitHub integration for pull request metadata. Confirm the repository, base branch, `base.sha`, and `head.sha`.

If metadata is available, fetch `origin development`, fetch `origin/<base.ref>` when the base is not `development`, and fetch the PR head to `refs/psw/maintainability/pr-<number>`:

```
git fetch origin development
git fetch origin <base.ref>
git fetch origin +pull/<number>/head:refs/psw/maintainability/pr-<number>
```

Use the metadata's exact `base.sha` and `head.sha` for the PR comparison. This preserves the original PR changes even after the PR has been merged. If fetching the base or PR head fails, explain the failure in Serbian and stop without creating or replacing a report.

If GitHub metadata is unavailable, use this fallback only when the PR head ref can be fetched:

```
git fetch origin development
git fetch origin +pull/<number>/head:refs/psw/maintainability/pr-<number>
git diff --name-status origin/development...refs/psw/maintainability/pr-<number>
git diff --unified=0 origin/development...refs/psw/maintainability/pr-<number>
```

In this fallback, state in the report that the comparison basis is `origin/development...refs/psw/maintainability/pr-<number>`. Do not claim this is the original PR base/head comparison; it is a comparison against the currently fetched `origin/development`. If either fetch fails, explain the failure in Serbian and stop without creating or replacing a report.

When metadata is available, state in the report that the comparison uses the original PR `base.sha...head.sha`. Do not silently switch between comparison bases after review begins.

## 3. Read the changed code

For metadata-based review, use the exact `base.sha` and `head.sha` from the pull request:

```
git diff --name-status <base.sha>...<head.sha>
git diff --unified=0 <base.sha>...<head.sha>
```

For fallback review, use the exact fallback comparison stated above. Review only added or changed lines. Read surrounding code for context, but do not report unchanged lines. If the diff is empty, say in Serbian that there are no changes to review and do not create a report.

Read each changed file from the PR head, not from the working tree, for example with `git show <head-ref-or-sha>:<path>`. Identify the exact path and line in the reviewed version for every finding.

## 4. Context and review boundaries

Read relevant `AGENTS.md` files and existing project patterns for the changed files. Use them as maintainability context; do not repeat architecture checks or checks already covered by the linter.

Review only:

- duplicated code;
- methods that are too long or classes with too many responsibilities;
- unclear names;
- magic numbers that should be named constants or enum values;
- dead or commented-out code;
- inconsistency with existing project patterns when it makes maintenance harder;
- missing comments only when non-trivial logic cannot be understood from the code.

When a change modifies a method signature or contract, inspect related call sites and consumers as context, including unchanged ones. Anchor any finding to a changed line. Check whether new arguments are clear at the call site; consecutive primitive arguments of the same type, such as two `bool` values, may be hard to understand or easy to swap. Suggest named arguments or another small improvement only when it materially clarifies the call.

For repeated branches that implement the same ranking or sorting policy, check whether the same tie-break condition is repeated and could drift after a future change. Suggest consolidation only when it preserves the primary ordering and makes the policy easier to maintain. Similar-looking expressions alone are not a finding.

Do not report formatting, style already covered by a linter, architecture violations, possible functional or security defects, or problems in unchanged code. Omit issues that belong to another kind of review. Do not request comments where intent is clear from names and structure.

## 5. Classify and select findings

Every finding must be supported by a specific changed line and explain how it makes understanding, changing, or maintaining the code harder.

Use these labels:

- **Obavezno**: a concrete, significant maintainability problem that should be addressed before merge under the provisional criterion. This label does not decide whether the PR is merged; the student or reviewer decides.
- **Predlog**: an optional improvement to readability or maintainability when the existing solution is acceptable.

If significance is uncertain, omit the finding or label it `Predlog`; never label it `Obavezno` based only on preference. Group findings with the same root cause. Show at most 10 findings: mandatory findings first, then suggestions; within each group, order by impact on understanding and maintenance. Do not fill the limit without justified findings.

## 6. Report

Write the report in Serbian, Latin script and Ekavian, addressing the student as “ti”. Keep code identifiers and paths in English. Start with the PR number and target branch, then state the comparison basis: original PR `base.sha...head.sha` when metadata was available, or the exact fallback ref comparison otherwise.

Each finding must include:

- the label `Obavezno` or `Predlog`;
- the file and exact changed line;
- the specific maintainability reason;
- a concrete improvement.

When there are no justified findings, say: `Pregled je završen. U pregledanim izmenama nisu pronađeni problemi održivosti.` Do not invent findings or claim that the code is entirely correct.

## 7. Print and save

Print the report, then save the same text to:

```
.workspace/pregled-odrzivosti/pr-<number>.md
```

Create the directory if needed. A successful re-review replaces the previous report for that PR. If any earlier step fails, do not create or change a report.

Finish with a short path to the saved report.
