# Pull request notifications in Discord

Posts a card in our Discord dev channel when something happens on a pull request, so we don't have to keep checking GitHub.

It runs on GitHub Actions, and all of the code is in [`pr-discord-notifications.yml`](../../.github/workflows/pr-discord-notifications.yml).

## Setup

You only need to do this once. You need the **Manage Webhooks** permission in Discord and write access to the GitHub repo.

1. In Discord, open the dev channel's settings and go to **Integrations > Webhooks > New Webhook**.
2. Copy the webhook URL. Treat it like a password, since anyone who has it can post in the channel. **Never commit it.**
3. In the GitHub repo, go to **Settings > Secrets and variables > Actions > New repository secret**.
4. Name it `DISCORD_WEBHOOK_URL` and paste the URL as the value.
5. Open a test pull request and check that a card shows up in the channel.

The workflow file has to be on the right branch for some of the cards:

- **Comments** only post once the file is on `main`, our default branch.
- **Merge conflicts** only post for `developer` or `main` once the file is on that branch.

## Getting an @ when your review is requested

This part is required. Without it, the cards still post but nobody gets pinged.

1. In Discord, turn on **User Settings > Advanced > Developer Mode**.
2. Right click the person and pick **Copy User ID**.
3. In the GitHub repo, add a secret named `DISCORD_USERS` in the same place as the webhook URL. Put one person per line, GitHub username first:

   ```
   github-username: 123456789012345678
   other-username: 234567890123456789
   ```

GitHub doesn't show a secret again after you save it, so keep a copy of the list somewhere private. To add someone, paste the whole list again.

Asking a whole GitHub team for a review doesn't ping anyone, only asking people does.

## What gets posted

| What happened | Card says |
| --- | --- |
| Pull request opened | 🟢 Opened |
| Draft opened | 📝 Draft opened |
| Draft marked ready | 🟢 Ready for review |
| Pull request reopened | 🟢 Reopened |
| Someone asked for a review | 🟡 Review requested |
| Review approved | ✅ Approved |
| Review asked for changes | 🟠 Changes requested |
| Review with only comments | 💬 Reviewed with comments |
| Comment on the pull request | 💬 New comment |
| `developer` or `main` changed and now the pull request conflicts | ⚠️ Merge conflict |
| Pull request merged | 🟣 Merged |
| Pull request closed, not merged | 🔴 Closed without merging |

Each card has:

- who did it (for a merge conflict, it's the pull request's author, since they need to fix it)
- the pull request number and title, with a link to GitHub
- the status, plus the first 500 characters of the comment or review
- the repo, the branch and the pull request's author

When someone asks for a review, the reviewers also get an @ above the card. Nobody else gets pinged, even if someone types @everyone in a comment.

## What doesn't get posted

We keep these quiet so the channel doesn't get spammed:

- **Drafts:** only opening it, review requests, reviews and comments post until it's marked ready.
- **Comments on lines of code:** you get one card for the whole review. It shows the summary the reviewer wrote, not each line comment. Click the title to read those on GitHub.
- **New commits:** pushing to a pull request doesn't post anything.
- **A few reviewers at once:** you get one card that pings all of them, not one card each. The other runs show as cancelled in the Actions tab, which is normal.

Pull requests from forks or Dependabot don't get our secret from GitHub, so most of their runs fail. Comments and merge conflicts on them still post.

## Merge conflicts

Every push to `developer` or `main` checks the open pull requests into that branch. If one just got a conflict, you get one card for it.

**If you see a merge conflict card, fix the conflict first.** GitHub doesn't run the workflow for reviews or closing until then. Only comments still post.

There's no card if the conflict came from the pull request's own push, or if it was already there when the pull request was opened. Check the pull request's page for those.

## Keep it on `pull_request`

Don't switch the workflow to `pull_request_target`. Our repo is public, so anyone can open a pull request from a fork (their own copy of the repo).

- `pull_request` never gives our secrets to forks.
- `pull_request_target` does have our secrets, so one careless change could leak the webhook URL.

## Changing things

- **Text or colors:** edit `STATUSES` near the top of the script. The extra line on the merge conflict card is `CONFLICT_NOTE`, right below it.
- **Turn an event off:** remove it from `on:` at the top of the file.
- **Different channel, or the URL leaked:** make a new webhook, update the `DISCORD_WEBHOOK_URL` secret, then delete the old webhook in Discord.

If you change what gets posted, update this page too.

## If nothing shows up

Open the **Actions** tab and click the newest run.

| What you see | What to do |
| --- | --- |
| No run at all | Check if the pull request has a merge conflict. For comments, check that the workflow file is on `main`. |
| Run was skipped | That's normal. It's a draft and we keep that event quiet, or the comment was on an issue. |
| Run for a push passed but no card | That's normal. Nothing got a new conflict. |
| Any other run passed but no card | The webhook probably points at a different channel. Check **Server Settings > Integrations > Webhooks** in Discord. |
| Card shows up but nobody got pinged | Check that the reviewer is in `DISCORD_USERS`. The run says "No Discord id for" and their username if they aren't. |
| "The DISCORD_WEBHOOK_URL secret is missing" | Redo steps 3 and 4 of the setup. If it's from a fork or Dependabot, that's normal. |
| "Discord didn't accept the message" | The webhook was probably deleted or the URL is wrong. Make a new one and update the secret. |
