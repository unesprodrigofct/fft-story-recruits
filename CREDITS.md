# Credits and Third-Party Material

Credits cover the modding ecosystem, development tools, technical references, and any content actually reused. The sections below distinguish confirmed development/research use from planned runtime integration. Inclusion is not an endorsement or a claim that a dependency is already implemented.

## Modding ecosystem — planned integration

| Project | Maintainers / contributors | Intended role |
| --- | --- | --- |
| [Reloaded-II](https://github.com/Reloaded-Project/Reloaded-II) | Reloaded-Project, Sewer56, and contributors | Mod host and loader infrastructure |
| [FFTIVC Mod Loader](https://github.com/Nenkai/fftivc.utility.modloader) | Nenkai and contributors | Game-specific loading, interfaces, and table integration |
| [Mod Studio Framework](https://github.com/Zodi-ark/Mod-Studio-Event-Setup) | Zodi-ark and contributors | Supported custom job, ability, and event integration |
| [Reloaded.SharedLib.Hooks](https://github.com/Sewer56/Reloaded.SharedLib.Hooks) | Sewer56 and contributors | Hooking support, only if a future adapter actually requires it |
| [Reloaded.Memory.SigScan](https://github.com/Reloaded-Project/Reloaded.Memory.SigScan) | Reloaded-Project and contributors | Signature-scanning support, only if a future adapter actually requires it |

No runtime dependencies have been added or redistributed yet. Record exact package/component versions, authorship notices, license terms, and direct/transitive usage when they are introduced. Remove optional planned entries if they are not used.

## Development and research tools — used

| Project | Maintainers / contributors | Contribution |
| --- | --- | --- |
| The Ivalice Chronicles Mod Studio | Zodi-ark and contributors | Supplied source used as technical reference; its PZD reader was used externally during research, not copied into this repository |
| [FF16Tools](https://github.com/Nenkai/FF16Tools) | Nenkai and contributors | CLI 1.13.0 used to inspect/convert reference NXD data outside the repository |
| [FFTIVC Nex layouts](https://github.com/Nenkai/fftivc-nex-layouts) | Nenkai and contributors | Table-schema reference consulted through the supplied tooling and documentation |
| [OpenCode](https://opencode.ai/) | OpenCode maintainers and contributors | AI-assisted research, documentation, and repository setup |
| [Superpowers](https://github.com/obra/superpowers) | Superpowers maintainers and contributors | Agent skills for design, review, and verification |
| [.NET](https://dotnet.microsoft.com/) | Microsoft and contributors | Inspected SDK/runtime toolchain; selected technology for the planned C# implementation |
| [Git](https://git-scm.com/) | Git contributors | Version control and remote synchronization |
| [Python](https://www.python.org/) | Python Software Foundation and contributors | Local inspection, validation, and setup scripts |
| [libarchive / Windows tar](https://www.libarchive.org/) | libarchive and Windows contributors | Listing and temporary extraction of the supplied research archive |
| [GitHub](https://github.com/) | GitHub | Private repository hosting |

Tool use does not mean those tools are bundled with the mod. Their licenses do not grant rights to the game or to other mods' assets. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) for the redistribution policy and notice-inventory status.

## WotL Restoration

- **Project:** WotL Restoration
- **Author:** Dana Crysalis / DanaCrysalis
- **Reference version:** 3.1.0
- **Source:** https://www.nexusmods.com/finalfantasytacticstheivalicechronicles/mods/33
- **Reference contribution:** restoration of War of the Lions scenes and encounters, including Delita and Ovelia at Zeirchele Falls.
- **Current status:** reference analysis only; no scripts, dialogue files, binaries, or artwork from this mod are included in this repository.

The source page requires permission for modification and asset reuse, including generative-AI modification and forks/parallel versions. Permission has not been established for this project. Attribution does not grant permission.

Before any direct reuse, record the applicable permission, exact files/contributions reused, changes made, and required notices here. Do not publish the original package or derived assets without the necessary rights.

The upstream page also credits:

- spikedrose — art acquisition, including icons and portraits.
- UrbanGarlic — testing and the mod icon.
- Talcall — the Rendezvous icon, help, and guidance.
- FFHacktics contributors — help and guidance.

Retain the relevant upstream credits if any of those contributions are eventually reused. No endorsement of this project is implied.

## Technical reference

[fft-job-expansion / Legendary Jobs](https://github.com/unesprodrigofct/fft-job-expansion) is consulted for architecture and integration context only. It is a separate project, not a build dependency or source included here.

## Game

Final Fantasy Tactics, The War of the Lions, The Ivalice Chronicles, and the original game content belong to their respective rights holders. This project is unofficial.

## Project licensing

This project's original code and documentation are licensed under the [MIT License](LICENSE), selected by the project owner. This grant applies only to original project material; it does not relicense the game, other mods, upstream code, or third-party assets.

Third-party components retain their own terms. Do not assume that reference-project licenses or third-party asset permissions are covered by the MIT License.

Maintain these credits as the project evolves. Each release must credit what it actually uses and preserve all notices and license texts required for any redistributed component, including applicable transitive dependencies. Technical acknowledgements never replace license compliance or permission.
