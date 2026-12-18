# Repository ignore rules

Unity-specific exclusions are scoped to the nested `TARVIS/` application, alongside shared rules for development tools, operating system files, and credentials.

## Unity

- Commit Unity assets and their corresponding `.meta` files, including scenes, prefabs, scripts and imported plugins.
- Commit `TARVIS/ProjectSettings/` and `TARVIS/Packages/`, including the package manifest, lockfile and MixedReality package archives referenced by the manifest.
- Unity regenerates its Library, Temp, Obj, Logs, UserSettings, IDE solution files and project files. Keep these directories and generated files out of Git, along with local builds, memory captures and recordings.
- The Unity rules also exclude generated Addressables content, Visual Scripting caches and test scenes. If a release needs Addressables content state for future content updates, retain it with the corresponding release artifacts.

## Supporting services and tools

- Keep dependency installations, build output, caches, local test reports and virtual environments out of Git.
- Shared VS Code settings, extensions, launch and task configurations may be committed. Keep personal settings and machine-specific paths local.
- Store credentials and machine-specific configuration in local environment files. Commit sanitized `.env.example` or `.env.sample` templates when needed, using placeholder values. Keep shared configuration files free of secrets.

## Verify a rule

Run `git check-ignore -v -- path/to/file` to see why an untracked file is ignored. 

Use `git status --short --ignored` to inspect local exclusions.

Ignore rules only apply to untracked files. If a generated file was already committed, review it before removing it from the index with `git rm --cached -- path/to/file`. This keeps your local copy but removes it from the commit.
