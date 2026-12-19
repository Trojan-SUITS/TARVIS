# Local Git checks

Install once per clone from the repository root with Git and Python 3.11.
The first install needs network access to download tools from PyPI.
Keep the virtual environment in place. Git uses its interpreter automatically.

## Windows PowerShell

```powershell
$hooks = "$HOME\.venvs\tarvis-hooks"
py -3.11 -m venv $hooks
$python = "$hooks\Scripts\python.exe"
& $python -m pip install pre-commit==4.3.0
& $python -m pre_commit install --install-hooks
& $python -m pre_commit run --all-files
```

## macOS and Linux

```sh
python3.11 -m venv ~/.venvs/tarvis-hooks
source ~/.venvs/tarvis-hooks/bin/activate
python -m pip install pre-commit==4.3.0
pre-commit install --install-hooks
pre-commit run --all-files
```

## Everyday use

Stage files and commit as usual. Only staged files are checked on commit.
To check them manually, run `pre-commit run` in the activated environment
or `& $python -m pre_commit run` in the PowerShell session above.
Append `--all-files` to check the entire tracked tree, including whitespace fixes.

- C# uses clang-format 19.1.7 with the nearest style file or the Microsoft fallback.
  To fix a file with that version, run `clang-format -i --style=file --fallback-style=Microsoft Example.cs`.
- Fix reported YAML syntax errors and Markdown lint violations at the indicated lines.
  Long lines and inline HTML are allowed in Markdown.
- Review whitespace and final newline fixes with `git diff`, stage the intended changes and retry.
  Two trailing spaces for Markdown line breaks are preserved.
- Unstage generated Unity output, local environment files and key files with
  `git restore --staged -- <path>`. Only use placeholders in `.env.example`.
- The offline secret scan flags likely credentials. Review the staged diff yourself too.
  Remove real secrets from the change and rotate any that have been exposed.

## Smoke test

In a disposable clone, stage a YAML file containing `key: [oops` and try to commit.
Expect the YAML check to block it. Replace the line with `key: [ok]`, add a final newline,
then stage it again and retry. The corrected commit should succeed.
