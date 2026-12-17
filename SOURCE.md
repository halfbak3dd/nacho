# Source and attribution

## Upstream

- Project: LumeGX-RDNA1 (LumeGX 1.0.8)
- Upstream repository: https://github.com/gabztoo/LumeGX-RDNA1
- Commit: `d9b9e5e787613f529fd77745aad0505a9972d2c5` (`release: version 1.0.8`)
- License: GPL-3.0-or-later; see [LICENSE](LICENSE)
- Source archive: [LumeGX-RDNA1-d9b9e5e-source.zip](https://github.com/halfbak3dnacho/nacho/releases/download/nacho-v1.0.10/LumeGX-RDNA1-d9b9e5e-source.zip)

## nacho package

nacho is the custom launcher/package layer for this low-tier RDNA 1 build
(Radeon RX 5000 series / related RDNA 1 cards).

- `nacho-low-tier.zip`: official LumeGX 1.0.8 engine executable and
  official `bin\shader-replace` files, redistributed unmodified; D3D12 Agility
  SDK, FSR, and SDL3 runtime DLLs; migrated LumeGX saves/storage under
  `data\7952987A\`; the standalone `Play Nacho Launcher.exe` launcher that
  applies the RDNA 1 / Series S defaults on first run, enables the
  corner-weights records switch, and keeps frame generation off; package
  READMEs and the build record. No game files, cache, or logs are included.
- The unchanged upstream `LumeGX Launcher.exe` (LumeGX Vista by dgm21,
  GPL-3.0-or-later) is included in both packages as an optional advanced
  launcher; normal play uses `Play Nacho Launcher.exe`.
- `nacho-native-znver3-OPTIONAL.zip`: same package, except the engine
  executable is rebuilt from the same source with
  `RUSTFLAGS="-C target-cpu=znver3"`; the official engine executable ships
  beside it as a fallback, restored by `USE-OFFICIAL-FALLBACK.cmd`.
- Build toolchain (pinned by the upstream `rust-toolchain.toml`): rustc 1.98.1
  (48a229cea 2026-09-01), cargo 1.98.1 (797e8a9bc 2026-08-05),
  x86_64-pc-windows-msvc. The launcher is compiled with .NET Framework
  `csc.exe` 14.8.10001.0. See `nacho-build-record.txt` for commands, sizes,
  hashes, and logs summary.

## Launcher

`Play Nacho Launcher.exe` is a small separate helper program that starts the
engine with the RDNA 1 / Series S profile. It does not modify the engine executable
or the official shader-replacement files.
