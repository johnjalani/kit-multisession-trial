---
type: RFC
id: "0100"
title: "Add Subtract and Multiply to Calculator with unit tests"
status: Finalized
version: "1.0.2"
created: "2026-12-23"
updated: "2026-12-23"
author: "Johnjalani"
reviewers: ["document-reviewer (agent)"]
approvers: []
target_version: "N/A"
implementation_branch: "feature/rfc-0100-calculator-subtract-multiply"
github_issue: ""
github_pr: "https://github.com/johnjalani/kit-multisession-trial/pull/5"
related_prds: []
related_adrs: []
related_tds: []
related_tps: []
milestone: ""
execution_state: "Completed"
model_tier: Standard
risk_flags: []
approvals:
  tech_lead: { name: "", date: "", approved: false }
  architect: { name: "", date: "", approved: false }
  product: { name: "", date: "", approved: false }
changelog:
  - version: "1.0.0"
    date: "2026-12-23"
    author: "Johnjalani"
    summary: "Initial RFC draft"
  - version: "1.0.1"
    date: "2026-12-23"
    author: "Claude (agent)"
    summary: "Record review approval, branch and PR scope"
  - version: "1.0.2"
    date: "2026-12-23"
    author: "Claude (agent)"
    summary: "Record merge of PR 5 and owner decision on where the RFC is committed"
---

# RFC-0100: Add Subtract and Multiply to Calculator with unit tests

**Author:** Johnjalani | **Status:** Finalized | **Target Version:** N/A

> **Working board (projected, do not hand-edit):** [./](./) --
> the human TODO board for this RFC, projected one-way from
> `.claude/kit/execution/RFC-0100-state.md` by `/prune` (WF-STATE-SINGLE-WRITER). Created on first
> `/kit:execute`; may not exist yet for a Draft RFC.
> **Companion reports:** `RFC-0100-verification.md` (after `/kit:verify`),
> `RFC-0100-finalize.md` (after `/kit:finalize`) -- alongside this file.

---

## Document Information

| Attribute | Value |
|-----------|-------|
| Document Type | Request for Comments (RFC) |
| Version | 1.0.2 |
| Last Updated | 2026-12-23 |
| Execution State | Completed |
| GitHub Issue | None |

---

## Document Changelog

| Version | Date | Changed By | Summary of Changes |
|---------|------|------------|-------------------|
| 1.0.0 | 2026-12-23 | Johnjalani | Initial RFC draft |
| 1.0.1 | 2026-12-23 | Claude (agent) | Record review approval, branch and PR scope |
| 1.0.2 | 2026-12-23 | Claude (agent) | Record merge of PR 5 and owner decision on where the RFC is committed |

---

## Summary

Add two methods, `Subtract` and `Multiply`, to the static class `Calculator` in `src/Trial.App/Calculator.cs`, each with one xUnit test. They follow the shape of the existing `Add`. The expected outcome is a `Calculator` with three tested integer operations and no other behaviour change.

---

## Background

`Calculator` currently has one method, `public static int Add(int a, int b) => a + b;`. Its tests are in `tests/Trial.Tests/CalculatorTests.cs`, which also holds a `Trial.Payments` card fee test.

### Problem Statement

`Calculator` cannot subtract or multiply.

### Goals

- Add `Subtract` and `Multiply` to `Calculator`.
- Cover each with a unit test.

### Non-Goals

- Divide.
- Numeric types other than `int`.
- Changing `Add`.
- Touching `src/Trial.Payments/` or its fee test.
- New packages or project file changes.

### Related Documents

None. No source PRD, TD or ADR was given.

---

## Decision Record

### Linked ADRs

None.

### Decision

`Subtract` and `Multiply` are public static, expression-bodied methods on `Calculator`, taking two `int` values and returning `int`, with the same default overflow behaviour as `Add`.

The choices below are defaults supplied in the drafting instructions and adopted by rfc-writer under WF-MINIMAL-APPROVAL (2026-12-23). None is owner-decided; the user gave only the title.

| # | Adopted assumption | Reason |
|---|--------------------|--------|
| DR-1 | Signatures and style mirror `Add` | Consistency within one small class |
| DR-2 | Overflow is unchecked: results wrap, no exception. This is an assumption, not a user decision | Same as `Add` today: no `checked` in the code and no `CheckForOverflowUnderflow` in `src/Trial.App/Trial.App.csproj` |
| DR-3 | `Subtract(a, b)` returns `a - b` | Conventional argument order |
| DR-4 | Tier Standard, no risk flags | No schema, naming change, secrets, money, production data or external service |
| DR-5 | Work on `feature/rfc-0100-calculator-subtract-multiply`, cut from `develop`. The implementation changes only `src/Trial.App` and `tests`. The RFC and kit state files stay uncommitted until the owner says where they go | Scope and new branch relayed from the user through a side session; the branch name and file handling are agent choices |
| DR-6 | Draft -> Approved | document-reviewer (independent agent, sonnet) returned "Approve with changes", none blocking, 2026-12-23. Standard tier, no risk flags. Not a human approval |
| DR-7 | The RFC and its verification report are committed in a separate docs-only PR. This settles the open part of DR-5. Kit state files stay local | Owner-decided for the RFC (2026-12-23), after merging the implementation as PR 5 (merge commit `6f32f58`) with CI passing. State files are excluded from git in this checkout |

### Context & Alternatives Considered

| Option | Summary | Rejected / Chosen | Reason |
|--------|---------|-------------------|--------|
| Mirror `Add` | `int`, unchecked | Chosen | Consistent, smallest change |
| `checked` arithmetic | Throw on overflow | Rejected | Would differ from `Add`, which is out of scope to change |

### Conflict Analysis

| Standard checked | Conflict found? | Detail |
|------------------|-----------------|--------|
| AGENTS.md | Yes (delivery only) | WF-MINIMAL-APPROVAL item 3 requires a human to approve and merge into `develop`. The `Calculator` doc comment, `README.md` and `.github/CODEOWNERS` let a PR with no owned paths auto-merge. See OD-1 |
| ARCHITECTURE.md | No | The file is an unfilled skeleton; no mocks are needed |
| BUSINESS_RULE.md | No | The file is an unfilled skeleton; it defines no rule for this code |

### Resolution Log

| # | Conflict | Resolution | Standard updated? | Approved by | Date |
|---|----------|------------|-------------------|-------------|------|
| 1 | Human merge rule vs repository auto-merge into `develop` | A human merges (OD-1, option A) | No | Claude (agent), WF-MINIMAL-APPROVAL | 2026-12-23 |

---

## Proposal

### Overview

Two one-line methods and two tests.

### Detailed Design

#### Calculator methods

| Interface | Methods | Purpose |
|-----------|---------|---------|
| `Calculator` (`src/Trial.App/Calculator.cs`) | `public static int Subtract(int a, int b) => a - b;` | Difference of `a` and `b` |
| `Calculator` (`src/Trial.App/Calculator.cs`) | `public static int Multiply(int a, int b) => a * b;` | Product of `a` and `b` |

The class doc comment and `Add` stay as they are. There is no domain model and no interaction flow.

#### Tests

Each test is an expression-bodied `[Fact]` added to `tests/Trial.Tests/CalculatorTests.cs`.

| Test | Call | Expected |
|------|------|----------|
| `Subtract_returns_the_difference` | `Calculator.Subtract(2, 3)` | `-1` (fails if arguments are swapped) |
| `Multiply_returns_the_product` | `Calculator.Multiply(-2, 3)` | `-6` |

### API Changes

N/A - no endpoints; the only new surface is the two methods above.

### Data Model Changes

N/A - no data storage.

### Configuration Changes

N/A - no configuration.

---

## Implementation Plan

### Phase Outline

One phase: the change is too small to split.

| Phase | Description | Key Deliverables | Exit Criteria |
|-------|-------------|------------------|---------------|
| 1 | Add the two methods and their tests | `Subtract`, `Multiply`, two `[Fact]` tests | `dotnet build Trial.slnx -warnaserror` exits 0; `dotnet test Trial.slnx` exits 0; `4 passed`; `dotnet format Trial.slnx --verify-no-changes` exits 0; `src/Trial.App/Calculator.cs` contains `public static int Subtract(int a, int b) => a - b` and `public static int Multiply(int a, int b) => a * b`; `tests/Trial.Tests/CalculatorTests.cs` contains `Subtract_returns_the_difference` and `Multiply_returns_the_product` |

### Migration Strategy

N/A - additive change.

---

## Constraints for Executor

### Forbidden Actions

- Touch any file not listed in the packet's `changes`.
- Add, remove, or upgrade dependencies (outside the allowlist below).
- Rename existing symbols, files, routes, or columns.
- Refactor code outside the packet's anchored edits.
- Leave commented-out code or `TODO` markers.
- Add silent fallbacks or swallowed errors (CD-NO-SILENT-FALLBACKS).
- Change `Add` or the `Calculator` class doc comment.
- Change the tests `Add_returns_the_sum` or `Card_fee_is_2_9_percent_plus_30_cents`.
- Touch anything under `src/Trial.Payments/` or `.github/`.
- Use `checked` or add `CheckForOverflowUnderflow`.

### Dependency Allowlist

| Package | Version | Used by phase |
|---------|---------|---------------|
| none | - | 1 |

### Naming Conventions (resolved)

| Kind | Convention | Example |
|------|------------|---------|
| Method | PascalCase verb | `Add` |
| Test method | `Method_returns_the_result` in sentence-style snake case | `Add_returns_the_sum` |

### Commands

| Purpose | Command | Pass signal |
|---------|---------|-------------|
| Build | `dotnet build Trial.slnx -warnaserror` | exit 0, zero warnings (WF-BUILD-CLEAN) |
| Lint | `dotnet format Trial.slnx --verify-no-changes` | exit 0 |
| Test | `dotnet test Trial.slnx` | exit 0 |

---

## Testing Strategy

### Unit Tests

| Component | Test Coverage | Priority |
|-----------|---------------|----------|
| `Calculator.Subtract`, `Calculator.Multiply` | 100% of the new lines | High |

**Key Test Cases:** the two rows in the Tests table above. Overflow gets no dedicated test: it is the language default, not a behaviour this RFC introduces.

### Integration Tests

N/A - no integrations.

### E2E Tests

N/A - no runnable user flow.

### UI Verification (user-facing RFCs only)

N/A - no UI.

### Performance Tests

N/A - single arithmetic operations.

---

## Acceptance Criteria

- [x] AC-1: `Calculator.Subtract(2, 3)` returns `-1`, proven by `Subtract_returns_the_difference`.
- [x] AC-2: `Calculator.Multiply(-2, 3)` returns `-6`, proven by `Multiply_returns_the_product`.
- [x] AC-3: Both methods are `public static`, take two `int` parameters, return `int`, and use no `checked` arithmetic.
- [x] AC-4: `dotnet test Trial.slnx` reports 4 passed, 0 failed, 0 skipped.
- [x] AC-5: `dotnet build Trial.slnx -warnaserror` and `dotnet format Trial.slnx --verify-no-changes` exit 0.
- [x] AC-6: The only source and test files changed are `src/Trial.App/Calculator.cs` and `tests/Trial.Tests/CalculatorTests.cs`; in both, existing lines are unchanged.

---

## Security Considerations

N/A - pure in-memory integer arithmetic; overflow wraps as recorded in DR-2.

---

## Performance Considerations

N/A - no measurable impact.

---

## Monitoring & Observability

N/A - no runtime service.

---

## Rollout Plan

### Rollout Stages

N/A - no deployment; the change ships by pull request into `develop` with CI (`.github/workflows/ci.yml`) passing.

### Rollback Plan

Revert the merge through a new pull request.

---

## Abandoned Ideas

N/A - none.

---

## Open Decisions

| ID | Question | Options | Recommended | Blocks | Resolve by | Owner | Status |
|----|----------|---------|-------------|--------|------------|-------|--------|
| OD-1 | Who merges the implementation PR into `develop`? | A: a human approves and merges (WF-MINIMAL-APPROVAL item 3) / B: auto-merge when CI passes, as the repository allows for unowned paths | A, because `BUSINESS_RULE.md` records no real standing approval that permits B. B needs the owner to record one | - | Before the implementation PR is merged | Johnjalani | Resolved: A, a human merges. Recommended option, adopted by Claude (agent) under WF-MINIMAL-APPROVAL (2026-12-23), following the relayed instruction to use recommended options |

---

## References

- `src/Trial.App/Calculator.cs`
- `tests/Trial.Tests/CalculatorTests.cs`
- `.github/CODEOWNERS`
- `.github/workflows/ci.yml`

---

## Approval Checklist

- [ ] Technical design reviewed
- [ ] Security review completed
- [ ] Performance impact assessed
- [ ] Test plan approved
- [ ] Documentation plan approved
- [ ] Rollback plan validated
- [ ] Monitoring plan approved
- [ ] Every phase has observable exit criteria
- [ ] Constraints for Executor filled (forbidden actions, dependency allowlist, naming, commands)
- [ ] No blocking Open Decision left Open

---

## Approvals

| Role | Name | Date | Status | Notes |
|------|------|------|--------|-------|
| Tech Lead | - | - | Pending | |
| Architect | - | - | Pending | |
| Product | - | - | Pending | |

---

**RFC Owner:** Johnjalani
**Target Completion:** Not set

---

## TL;DR

- `Calculator` can only add.
- Add `Subtract` and `Multiply`, shaped like `Add`, with one unit test each.
- No Divide, no other numeric types, no change to `Add` or `Trial.Payments`, no new packages.
- A human merges the PR into `develop`; overflow wrapping is an assumption.
