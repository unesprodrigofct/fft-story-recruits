# Contributor Instructions

## Current stage

- This is the independent FFT Story Recruits repository.
- The user approved a code-free initial template on `main`: architecture READMEs and native declarative OpenCode configuration, but no mod implementation.
- Read `CONTRIBUTING.md` and `docs/architecture.md` for the template layout, native OpenCode commands, and verification boundaries.
- The full repository-foundation implementation design remains a draft. Do not generate C# files/projects, source scripts, hooks, dependencies, or a build workflow during template setup.
- Create an implementation feature branch only in the subsequent stage after the relevant design is approved, not during this template task.
- Distinguish requirements, research findings, prototype behavior, and in-game verification. Never describe a placeholder as a working feature.

## Boundaries

- Use `https://github.com/unesprodrigofct/fft-job-expansion` only as technical reference. Do not edit, reset, or otherwise modify that repository or sibling projects.
- Do not copy game files or WotL Restoration content into this repository. Direct third-party reuse is pending applicable permission; maintain `CREDITS.md` and provenance.
- Credit the runtime ecosystem and development tools accurately. Maintain `THIRD_PARTY_NOTICES.md` when introducing copied, adapted, or bundled material, including required license texts and applicable transitive dependencies. Distinguish planned dependencies from actual use.
- Never commit tokens, credentials, private saves, memory dumps, extracted mods, or local installation paths.
- Use English for code, identifiers, game content, and repository documentation. Match the user's language in conversation.

## Engineering direction

- Follow the approved design when available: domain/core inward, application use cases around it, plugins declaring features, adapters at external boundaries, and a host as composition root.
- Keep game memory layouts, native hooks, Reloaded-II types, NXD/XML formats, and filesystem operations out of the core.
- Prefer small objects with explicit responsibilities, constructor injection, typed results, and focused interfaces. Avoid global service locators and speculative plugin infrastructure.
- Register plugins explicitly; do not introduce dynamic assembly loading without an approved requirement.

## Workflow

- Read the relevant design and research before changing behavior.
- Keep unverified game mappings explicit rather than inventing IDs or offsets.
- Test new behavior first. Verify build, tests, architecture boundaries, and configuration before claiming success.
- Record commands actually run and their results. Keep unit-test success separate from in-game validation.
- Update `CHANGELOG.md` for notable changes. Keep unreleased work under `Unreleased` and do not invent release versions or claim planned features are implemented.
- Build and package into local artifacts; do not automatically deploy into the game.
- Ask before publishing, changing remote visibility, touching the installed game, or performing destructive Git operations.
