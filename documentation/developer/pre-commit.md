# Local Git checks

## Prerequisites

- Install [Git](https://git-scm.com/downloads) and check `git --version`.
- Install [Python 3](https://www.python.org/downloads/) with `venv` and `pip`.
  Check `py -3 --version` on Windows or `python3 --version` on macOS and Linux.
  [pre-commit 4.3.0](https://pypi.org/project/pre-commit/4.3.0/) requires Python 3.9 or newer.
  Python 3.11 was used for the original Windows setup. Other compatible versions work too.
- Allow access to PyPI for the initial installation.

Run the commands for your platform once per clone from the repository root.
`requirements.txt` pins the tested pre-commit release so contributors use the same runner.
The runner installs each hook's dependencies from `.pre-commit-config.yaml` in isolated environments.
Keep the virtual environment in place. Git uses its interpreter automatically.

## Windows PowerShell

If the Python launcher (`py`) is unavailable, check `python --version` and
replace `py -3` with `python` below.

```powershell
$hooks = "$HOME\.venvs\tarvis-hooks"
py -3 -m venv $hooks
$python = "$hooks\Scripts\python.exe"
& $python -m pip install -r requirements.txt
& $python -m pre_commit install --install-hooks
& $python -m pre_commit run --all-files
```

## macOS and Linux

```sh
python3 -m venv ~/.venvs/tarvis-hooks
. ~/.venvs/tarvis-hooks/bin/activate
python -m pip install -r requirements.txt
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
