## Editing the Pull Request Template

The pull request template is stored in `.github/pull_request_template.md`. GitHub uses it to prefill the description of new pull requests.

### Edit on GitHub

1. Open the repository on GitHub.
2. Navigate to `.github/pull_request_template.md`.
3. Click the pencil icon (**Edit this file**).
4. Update the template using Markdown.
5. Click **Commit changes** and choose to create a new branch.
6. Open a pull request with your changes.

### Edit Locally

1. Create a branch:

   ```bash
   git switch -c docs/update-pr-template
   ```

2. Open `.github/pull_request_template.md` in your editor.
3. Update the sections, instructions, or checklists as needed.
4. Commit and push your changes:

   ```bash
   git add .github/pull_request_template.md
   git commit -m "docs: update pull request template"
   git push -u origin docs/update-pr-template
   ```

5. Open a pull request on GitHub.

### Formatting Tips
Formatting of github isshues & prs can be done using Markdown. 
- Use `##` for section headings.
- Use `- [ ]` for checklist items.
- Use `<!-- Instruction text -->` for guidance that appears while editing but stays hidden in the rendered description.
- Keep prompts clear and concise.

### Verify the Update

After the changes are merged into the repository’s default branch, start a new pull request and confirm that the updated template appears.

Template changes apply to new pull requests. Existing pull request descriptions remain unchanged.