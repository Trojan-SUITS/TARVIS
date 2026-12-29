## Using and Editing the Issue Template

The bug report template is stored in `.github/ISSUE_TEMPLATE/bug_report.md`. It helps people provide the information needed to investigate application issues.

### Report an Issue

1. Open the repository on GitHub.
2. Select the **Issues** tab.
3. Click **New issue**.
4. Choose **Bug report**.
5. Enter a short, descriptive title.
6. Complete the template:
   - **Description:** Explain the problem.
   - **Steps to Reproduce:** List the steps that trigger it.
   - **Expected Behavior:** Describe what should happen.
   - **Actual Behavior:** Describe what happens instead.
   - **Environment:** Include the application version, device.
   - **Frequency and Impact:** Explain how often it happens and what it prevents you from doing.
   - **Screenshots or Recordings:** Add visuals when helpful.
   - **Relevant Logs:** Include error messages or logs.
   - **Related Issues or Tickets:** Link existing reports or tickets.
   - **Additional Notes:** Add any other useful context.
7. Review the checklist and submit the issue.

Use “Not applicable” or “Unknown” when you cannot complete a field. Remove passwords, access tokens, and personal information before submitting logs or attachments.

### Edit the Template on GitHub

1. Open the repository on GitHub.
2. Navigate to `.github/ISSUE_TEMPLATE/bug_report.md`.
3. Click the pencil icon (**Edit this file**).
4. Update the headings, instructions, or checklist items.
5. Click **Commit changes** and choose to create a new branch.
6. Open a pull request describing your updates.

### Edit the Template Locally

1. Create a branch:

   ```bash
   git switch -c docs/update-issue-template
   ```

2. Open `.github/ISSUE_TEMPLATE/bug_report.md` in your editor.
3. Make your changes.
4. Commit and push:

   ```bash
   git add .github/ISSUE_TEMPLATE/bug_report.md
   git commit -m "docs: update bug report template"
   git push -u origin docs/update-issue-template
   ```

5. Open a pull request on GitHub.

### Template Settings

The YAML block at the top of the file controls how GitHub presents the template:

```yaml
---
name: Bug report
about: Report an application issue
title: "[Bug]: "
labels: bug
assignees: ""
---
```

| Setting | Purpose |
| --- | --- |
| `name` | Name shown in the issue template chooser. |
| `about` | Short description shown beneath the template name. |
| `title` | Text prefilled in the issue title. |
| `labels` | Labels to apply. The labels must already exist in the repository. |
| `assignees` | GitHub usernames to assign automatically. Leave empty for no default assignee. |

Keep the opening and closing `---` lines around these settings.

### Formatting Tips

- Use `##` for section headings.
- Use numbered lists for reproduction steps.
- Use `- [ ]` for checklist items.
- Use `<!-- Instruction text -->` for guidance that is hidden in the rendered issue.
- Use fenced code blocks for logs and error messages.

### Verify the Update

After merging the changes into the repository’s default branch:

1. Open **Issues** → **New issue**.
2. Confirm that **Bug report** appears.
3. Select it and check the title, sections, and instructions.
4. Confirm that any configured labels and assignees are correct.

You can inspect the template without submitting a test issue. Template updates apply to new issues; existing issue descriptions remain unchanged.