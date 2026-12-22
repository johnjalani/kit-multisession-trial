# kit-multisession-trial

A throwaway repository. It tests a PR-gated workflow in which several AI coding sessions work in parallel and a
human approves through GitHub pull request reviews. Do not use it for anything else. It will be deleted.

- `src/Trial.App/`: normal code, no code owner. A PR that changes only this may merge into `develop` when CI passes.
- `src/Trial.Payments/`: owned code (`.github/CODEOWNERS`). A PR that changes this waits for the code owner.
- CI: `.github/workflows/ci.yml` (build with warnings as errors, then test).
