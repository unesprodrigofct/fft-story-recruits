# Reloaded Adapter — Reserved

Future boundary for Reloaded-II/FFTIVC loader lifecycle translation, diagnostics, and verified game-facing integrations.

- Depend inward on Application/Core; do not reference story plugins or host.
- Keep loader types, native hooks, memory layouts, and build-specific details out of Core.
- Do not introduce unsafe memory access or assume a compatible runtime before verification.

Template only: no hooks, packages, binaries, or C# project exist here.
