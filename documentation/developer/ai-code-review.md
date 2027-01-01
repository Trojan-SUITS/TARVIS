# AI code review with CodeRabbit

## Commands

Post each command as its own pull request comment. Commands inside backticks or code blocks are ignored.

| I want to... | Comment or action | Notes |
| --- | --- | --- |
| Review my new pushes | `@coderabbitai review` | Covers everything since its last review |
| Review everything again | `@coderabbitai full review` | Starts from scratch |
| See if I have a review left | `@coderabbitai reviews remaining?` | Does not use a review |
| Ask about a finding | Reply to the comment and mention `@coderabbitai` | Use it to question or disagree |
| Stop automatic reviews on a pull request | `@coderabbitai pause` | Undo with `@coderabbitai resume` |
| Skip a pull request completely | Put `@coderabbitai ignore` in the description | |
| Close all of its comments | `@coderabbitai resolve` | Read them first |
| See which settings it is using | `@coderabbitai configuration` | Names the branch and file it read |
| List every command | `@coderabbitai help` | |

**These change your code.** They push commits to your branch, so use them only on your own pull request and
review the result:

- The **Autofix** and **Ask CodeRabbit to fix comments** checkboxes
- `@coderabbitai autofix`, `@coderabbitai fix comments` and `@coderabbitai resolve merge conflict`

## What it is

CodeRabbit is an AI reviewer that runs on GitHub pull requests. It posts a summary and comments on specific
lines. There is nothing to install and no API key to manage.

It reviews the files changed in your pull request, not the whole repository. It can read other code for context.
Later reviews cover only what you pushed since the last one.

It is **advisory**. It does not replace testing on a HoloLens 2, and two teammate approvals are still required.

## How it fits our workflow

1. Open a **draft** pull request into `developer` while you are still working. Drafts are not reviewed.
2. Mark it ready. CodeRabbit reviews it, usually within about 10 minutes.
3. Decide on each finding. You do not have to accept them all:
   - **Real problem:** fix it, or leave it open if it needs a closer look.
   - **Intentional:** reply with a short reason and resolve it. CodeRabbit can remember the reason.
   - **Not worth it:** resolve it and move on.
4. Push your fixes together in one push, then ask for teammate reviews.

Pull requests into `main` are reviewed too.

## If there is no review

| What you see | Why | What to do |
| --- | --- | --- |
| "Review skipped", base branch not the default | Your branch does not have `.coderabbit.yaml` yet | Merge `origin/developer` into your branch and push |
| A rate limit comment | You used your review for the hour | Wait, then comment `@coderabbitai review` |
| A green check but no findings | It may have been rate limited, which still passes | Check for a rate limit comment |
| Nothing at all | The pull request is a draft, or needs a manual start | Mark it ready, or comment `@coderabbitai review` |

## Limits

- **Reviews:** TARVIS currently gets 1 per developer per hour. Each person has their own allowance.
- **Pushes count, not commits.** Three commits in one push use one review. Three separate pushes use three.
  The **Update branch** button and edits on the GitHub website also count as pushes.
- **Stars:** public repositories with fewer than 10 stars can need a manual `@coderabbitai review`.
- **Skipped files:** Unity scenes, prefabs, materials, `.asset` and `.meta` files are not reviewed.
- **Accuracy:** it can miss bugs and raise false alarms. Check safety-critical code yourself.

## Pricing

| Repository | Cost | What we get |
| --- | --- | --- |
| Public (TARVIS today) | Free, no card needed | Full reviews, within the limits above |
| Private, free plan | Free | Summaries only, no full reviews |
| Private, paid plan | Charged per review | Full reviews |

If TARVIS becomes private, we need to pay or switch tools. Check the
[current plans](https://docs.coderabbit.ai/management/plans) first, because prices change.

## Privacy

- CodeRabbit states that it does not train AI models on our code.
- It keeps pull request history and what it learns from our replies. Its cache for public repositories is not
  encrypted.
- Never commit credentials or restricted NASA material. This repository is public.

## Change the review rules

The rules are in `.coderabbit.yaml` in the repository root, grouped by folder. Change them through a pull
request, which is reviewed using its own updated rules. See the
[configuration reference](https://docs.coderabbit.ai/reference/configuration).

*Commands, limits and pricing checked 31-12-2026.*
