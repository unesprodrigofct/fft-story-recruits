# Contributor Instructions

## Current stage

- This is an independent C# mod project for Final Fantasy Tactics: The Ivalice Chronicles. Delita, Milleuda, Wiegraf, and Ovelia are in scope.
- Production code and tests are C#. Native game data formats may be used only where the verified toolchain requires them; do not add Python product tooling.
- Keep character work in separate feature branches and pull requests. Integrate shared behavior through small, tested C# contracts.
- Distinguish requirements, research findings, automated tests, and in-game verification. Never claim a feature works in game without testing it there.

## Boundaries

- Use `https://github.com/unesprodrigofct/fft-job-expansion` only as technical reference. Do not edit, reset, or otherwise modify that repository or sibling projects.
- Do not copy game files or WotL Restoration content into this repository. Direct third-party reuse requires applicable permission and provenance.
- Keep README credits accurate. If third-party material is bundled, include its required license and notices in the affected release package; distinguish planned dependencies from actual use.
- Never commit tokens, credentials, private saves, memory dumps, extracted mods, or local installation paths.
- Use English for code, identifiers, game content, and repository documentation. Match the user's language in conversation.

## Engineering direction

- Follow the approved design when available: domain/core inward, application use cases around it, plugins declaring features, adapters at external boundaries, and a host as composition root.
- Keep game memory layouts, native hooks, Reloaded-II types, NXD/XML formats, and filesystem operations out of the core.
- Prefer small objects with explicit responsibilities, constructor injection, typed results, and focused interfaces. Avoid global service locators and speculative plugin infrastructure.
- Register plugins explicitly; do not introduce dynamic assembly loading without an approved requirement.

## Workflow

- Verify relevant game/toolchain behavior before changing game-facing behavior.
- Keep unverified game mappings explicit rather than inventing IDs or offsets.
- Test new behavior first. Verify build, tests, architecture boundaries, and configuration before claiming success.
- Record commands actually run and their results. Keep unit-test success separate from in-game validation.
- Update `CHANGELOG.md` for notable changes. Keep unreleased work under `Unreleased` and do not invent release versions or claim planned features are implemented.
- Build and package into local artifacts; do not automatically deploy into the game.
- Ask before publishing, changing remote visibility, touching the installed game, or performing destructive Git operations.
