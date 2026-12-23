# Verification Report: RFC-0100

**RFC:** RFC-0100 - Add Subtract and Multiply to Calculator with unit tests
**Date:** 2026-12-23
**Verifier:** rfc-verifier (agent), without `--fix`
**Overall Result:** PASS
**Verified state:** uncommitted working tree on `feature/rfc-0100-calculator-subtract-multiply`, compared with HEAD `aa9df03` (same commit as local `develop`)

## Acceptance Criteria Results

| # | Criterion | Status | Evidence |
|---|-----------|--------|----------|
| AC-1 | `Subtract(2, 3)` returns `-1` | PASS | `Subtract_returns_the_difference` passed; it asserts exactly this call |
| AC-2 | `Multiply(-2, 3)` returns `-6` | PASS | `Multiply_returns_the_product` passed; it asserts exactly this call |
| AC-3 | Signatures; no `checked` | PASS | `src/Trial.App/Calculator.cs:7-8`: both `public static int X(int a, int b)`; no `checked` in the file, no `CheckForOverflowUnderflow` in `Trial.App.csproj` |
| AC-4 | 4 passed, 0 failed, 0 skipped | PASS | `dotnet test Trial.slnx`: Failed 0, Passed 4, Skipped 0, Total 4, exit 0 |
| AC-5 | Build and format exit 0 | PASS | Build: exit 0, 0 warnings, 0 errors (also with `--no-incremental`). Format: exit 0 |
| AC-6 | Scope | PASS | `git diff HEAD --numstat`: `Calculator.cs` +2/-0, `CalculatorTests.cs` +6/-0; no other source or test file is modified or untracked |

## Test Suite Results

| Check | Result | Command |
|-------|--------|---------|
| Build | PASS | `dotnet build Trial.slnx -warnaserror` |
| Tests | PASS, 4/4 | `dotnet test Trial.slnx` |
| Format | PASS | `dotnet format Trial.slnx --verify-no-changes` |

## Test Strength (by reasoning; no source was edited)

| Test | Wrong implementation | Would return | Caught |
|------|----------------------|--------------|--------|
| Subtract, expects -1 | `b - a` | 1 | Yes |
| Subtract, expects -1 | `a + b` | 5 | Yes |
| Subtract, expects -1 | `a * b` | 6 | Yes |
| Multiply, expects -6 | `a + b` | 1 | Yes |
| Multiply, expects -6 | `a - b` | -5 | Yes |
| Multiply, expects -6 | `a / b` | 0 | Yes |
| Multiply, expects -6 | sign lost | 6 | Yes |

Limit: each method has one example, so a hard-coded constant would pass. The code was read and is
not a constant.

## Standards

- CD-NO-MOCKS-FAKES: no mocks; the tests call the real methods.
- UI verification: not applicable, no UI.

## Not Verified

- CI on GitHub: nothing is committed or pushed.
- Overflow wrapping (DR-2): no runtime test, as the RFC states; confirmed only by reading the code
  and the project file.
- Coverage percentage: not measured. Each new method is one expression, called by its test.

## Summary

- Criteria checked: 6. Passed: 6. Failed: 0. Escalated: 0.
- The Approval Checklist and Approvals were left untouched.
- Next step: `/kit:finalize RFC-0100`. A human merges the PR (OD-1).
