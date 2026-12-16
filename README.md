# Nacho 5600 XT - low-tier build and launcher (RX 5600 XT / RDNA 1)

**Nacho 5600 XT** is a custom launcher and package for the **LumeGX 1.0.8**
engine (GPL-3.0-or-later, upstream `gabztoo/LumeGX-RDNA1`), configured for an
RX 5600 XT (RDNA 1) card. The official engine binary and official rendering
are kept intact. The package includes the Nacho launcher, migrated LumeGX
saves/storage, FSR/D3D12/SDL3 runtime DLLs, and the official shader-replacement
files. No game files, cache, or logs are included.

## Downloads

Everything is attached to the
[release nacho-v1.0.8](https://github.com/halfbak3dnacho/nacho-5600xt/releases/tag/nacho-v1.0.8),
and the same build files are stored directly in this repository on `main`:

- packaged zips in the repository root: `Nacho-5600XT-low-tier.zip`,
  `Nacho-5600XT-native-znver3-OPTIONAL.zip`, `LumeGX-RDNA1-d9b9e5e-source.zip`
- unpacked builds in `Nacho-5600XT/` and `Nacho-5600XT-native-znver3-OPTIONAL/`

| File | What it is |
|---|---|
| [Nacho-5600XT-low-tier.zip](https://github.com/halfbak3dnacho/nacho-5600xt/releases/download/nacho-v1.0.8/Nacho-5600XT-low-tier.zip) | **Recommended.** Official LumeGX 1.0.8 engine binary unchanged; Nacho launcher; migrated saves/storage. |
| [Nacho-5600XT-native-znver3-OPTIONAL.zip](https://github.com/halfbak3dnacho/nacho-5600xt/releases/download/nacho-v1.0.8/Nacho-5600XT-native-znver3-OPTIONAL.zip) | **Optional, Zen 3 CPUs only.** Same package with the engine rebuilt using `-C target-cpu=znver3`; official engine binary included as fallback. |
| [LumeGX-RDNA1-d9b9e5e-source.zip](https://github.com/halfbak3dnacho/nacho-5600xt/releases/download/nacho-v1.0.8/LumeGX-RDNA1-d9b9e5e-source.zip) | Upstream source at commit `d9b9e5e` (GPL-3.0-or-later). |

SHA-256 hashes and sizes: [Nacho-5600XT-sha256.txt](Nacho-5600XT-sha256.txt).

## Quick start

1. Extract the zip anywhere, e.g. `C:\Nacho-5600XT`.
2. Double-click **Play Nacho 5600 XT.exe**.
3. On the first run only, pick the game folder that contains
   `game_scarlett_master.exe`.
4. The first load builds the pipeline cache; leave the window open. Later
   launches reuse `cache\` and are faster. Do not delete `cache\`.
5. Read `NACHO-5600XT-README.txt` inside the package for defaults,
   troubleshooting, clean-cache test notes, and native-build fallback steps.

The packages also include the upstream `LumeGX Launcher.exe` (LumeGX Vista by
dgm21) unchanged as an optional advanced launcher. You do not need it when
playing through `Play Nacho 5600 XT.exe`.

## Defaults (applied on first run; later in-game changes persist)

- Xbox Series S profile, 1920x1080, 30 FPS cap, borderless
- FSR Balanced, sharpening 0.6, frame generation forced OFF
- Texture detail 1 level down, world LOD 0.5, stream budget 2500 MB
- LumeGX RDNA1 fallbacks: mesh records, barycentrics, no-ray-tracing lighting
- The Nacho launcher enables the corner-weights records switch (the same
  switch used by 1.0.8's RX 5700 XT preset script; no visual change). When
  comparing that switch on versus off, use a clean `cache\` folder for the
  test run.

## Optional native Zen 3 candidate

`Nacho-5600XT-native-znver3-OPTIONAL.zip` differs from the standard package
only in the engine executable and the added fallback helper files. The engine
was rebuilt from the same 1.0.8 source with:

    RUSTFLAGS="-C target-cpu=znver3" cargo build --release --locked

It requires an AMD Zen 3 (or newer Zen) CPU; the Ryzen 5 5500 is Zen 3. It may
crash on older CPUs. The packager did not benchmark it or play it on the target
machine, so there is no performance claim. If it fails to start, crashes, or
misbehaves, close the game and double-click `USE-OFFICIAL-FALLBACK.cmd` in the
package folder, which restores the official 1.0.8 engine binary. Build details
and hashes: [nacho-build-record.txt](nacho-build-record.txt).

## Tiers

This is the low-tier build for RX 5600 XT-class RDNA 1 cards. Do not mix this
folder with other builds or tiers.

## Source and license

- Upstream project: [gabztoo/LumeGX-RDNA1](https://github.com/gabztoo/LumeGX-RDNA1)
  at commit `d9b9e5e787613f529fd77745aad0505a9972d2c5` (LumeGX 1.0.8).
- Nacho 5600 XT is the custom launcher/package layer for this build.
- License: GPL-3.0-or-later; see [LICENSE](LICENSE) and [SOURCE.md](SOURCE.md).