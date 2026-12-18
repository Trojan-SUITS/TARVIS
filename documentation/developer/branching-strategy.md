# Git branching strategy

## Primary branches (`main` and `developer`)

`main` holds stable, reviewed, tested code. Changes are made by merging pull requests from `developer`

`developer` is the integration branch. Start work here and target it with task pull requests.

Use pull requests for ALL changes to either primary branch.

## Name and create task branches
Create one branch per Clickup task. Use `<type>/<description>` with lowercase words separated by hyphens. Include an issue number after the type when one is available, such as `feature/42-telemetry-dashboard`.

| Type | Example |
| --- | --- |
| `feature/` | `feature/telemetry-dashboard` |
| `bugfix/` | `bugfix/navigation-marker` |
| `hotfix/` | `hotfix/rendering-error` |
| `docs/` | `docs/development-guide` |
| `chore/` | `chore/update-nodeversion` |
| `refactor/` | `refactor/simplify-routing` |
| `test/` | `test/smoke-test` |

Start routine work from the latest remote `developer`:

```bash
git fetch origin
git pull
git switch --no-track -c `<type>/<description>` `origin/developer`
git push -u origin `<type>/<description>`
```

For an urgent fix to the stable application, start a `hotfix/` branch from `origin/main` and open its pull request against `main`. After it merges, open a pull request from `main` into `developer` to carry the fix forward.

## Keep task branches current

Update from the pull request’s target branch when you resume work after a break, when related changes land, and before final review. Merge the target branch into your task branch so teammates sharing the branch can pull normally. Run these commands from your task branch with a clean working tree:

```bash
git fetch origin
git pull
git merge origin/developer
git push
```

For hotfixes, use `origin/main`. Resolve conflicts on the task branch, rerun the affected checks, and push the result.

## Commit conventions

Make small, frequent commits as you work. Each commit should represent one logical change so it is easier to review, debug, and revert if needed.

Use the Conventional Commits format `<type>(<optional-scope>): <description>`.

| Type | Example |
| --- | --- |
| `feat` | `feat(telemetry): add oxygen level display` |
| `fix` | `fix(navigation): correct marker position` |
| `docs` | `docs: update branching guide` |
| `chore` | `chore: update Unity packages` |
| `refactor` | `refactor(ui): simplify panel controller` |
| `test` | `test: add telemetry validation tests` |

- Keep each commit focused on one logical change and avoid grouping unrelated changes together.
- Use concise, descriptive commit messages in the imperative mood (e.g., `add` or `fix`).
- Include a scope when it helps identify the affected component.
- Use the same format for task pull request titles so the resulting squash commit follows these conventions.

## Review and merge

1. Open a pull request against the appropriate target. Use a draft if you want early feedback.
2. In the description, summarize the change, link the corresponding clickup task (assuming there is one), and record what you tested. For Unity changes, include the relevant scene or platform and any manual verification steps. 
3. Get approval from at least two teammates. Resolve review comments and conflicts, and ensure any required checks pass. Ask for another look after substantive changes from this step.
4. Squash merge task pull requests so each task produces one commit on its target branch. Use a descriptive pull request title for the squash commit and delete the task branch after merging to reduce clutter.
5. Use a merge commit for pull requests between `developer` and `main` so both branches retain their shared Git history. For a release, verify the integrated changes and include the verification results in the release pull request.
