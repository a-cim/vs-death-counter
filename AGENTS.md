# AGENTS.md

## Agent skills

### Issue tracker

Issues are tracked in GitHub Issues on `a-cim/vs-death-counter`. See `docs/agents/issue-tracker.md`.

### Triage labels

The default five labels: `needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: `CONTEXT.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.

### Code review

Use `/mattpocock-skills:code-review`, comparing against `main` by default. The spec is the GitHub issue the commits reference. For exact behaviour, also check `docs/design.md`. Coding standards are in `CODING_STANDARDS.md`, `.editorconfig` and the ADRs in `docs/adr/`.

## Building and testing

- `VsDeathCounter.Core` and its tests need no game install: `dotnet test tests/VsDeathCounter.Core.Tests`. CI runs exactly that.
- The mod project needs the `VINTAGE_STORY` environment variable pointing at a Vintage Story 1.22.x install. `dotnet publish src/VsDeathCounter/VsDeathCounter.csproj -c Release` builds the mod zip into `dist/`.
- Agent sessions usually have neither .NET nor the game. Mod-side code is then only compiled by the owner, so check every game API call against `VintagestoryAPI.xml` (or the public `anegostudios/vsapi` source) before using it, and say in the PR which calls were checked.

## Conventions

### Commits and PR titles

Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/): `type(scope): summary`.

- **Types:** `feat`, `fix`, `docs`, `test`, `build`, `ci`, `refactor`, `chore`.
- **Scope** is optional and names the area touched, e.g. `core`, `mod`, `lang`, `config`, `packaging`.
- **Summary:** lower case, imperative ("add", not "added"), no trailing period.
- **Breaking changes:** add `!` after the type or scope, and explain in a `BREAKING CHANGE:` footer.
- **PR titles** follow the same format, so the merge commit reads the same way. Put `Closes #N` in the PR body.
- **Author** commits as `Kazimiera <43801062+a-cim@users.noreply.github.com>`.

Examples: `feat(mod): add the death suffix to the death message`, `fix(packaging): match game DLLs by file name`, `ci: build and test VsDeathCounter.Core`.

### Pull requests

- The owner builds and tests every PR locally and merges it. Work that depends on a PR starts only after it's merged.
- Test steps in the PR body are a numbered list: build steps first, then one check per item.
- PR bodies end with a single "Generated with Claude Code" line; don't add a second one.
- Every PR gets a review by a separate agent using `/mattpocock-skills:code-review`.
