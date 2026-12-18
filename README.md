> [!IMPORTANT]
> **This test fork has moved to [halfbak3dnacho/nacho-test-build](https://github.com/halfbak3dnacho/nacho-test-build).**
> Use the new repository for the test build, tester guide, issue reports and release downloads.

> [!IMPORTANT]
> **Public testing fork - launcher v3 candidate, not the stable release.**
> This fork is for testing the pending low-tier launcher v3 candidate on RDNA 1 hardware.
> - Test build: [nacho-launcher-v3-test.zip](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-testing-v3-20261217/nacho-launcher-v3-test.zip) (84,179,417 bytes, SHA-256 `5EA700350C841BCF218CBA86B130726C75790417CCB59F1AD72438D96BCB7306`)
> - Read first: [TESTING.md](TESTING.md) - what changed, how to test, and how to report results
> - Report your test: [open a launcher v3 test report](https://github.com/halfbak3dnacho/nacho-test-build/issues/new?template=testing-report.md)
> - Stable build: [upstream nacho-v1.0.10](https://github.com/halfbak3dnacho/nacho/releases/tag/nacho-v1.0.10)
>
> The candidate is a launcher-only UI/branding change (same official LumeGX 1.0.8 engine and defaults, no performance claim); it has passed the launch contract test but has not been run on RDNA 1 hardware yet. This fork's stable README content is below for reference; use upstream `halfbak3dnacho/nacho` for the stable release and downloads.

# nacho - low-tier build and launcher (RDNA 1 / RX 5000 series)

**nacho** is a custom launcher and package for the **LumeGX 1.0.8**
engine (GPL-3.0-or-later, upstream `gabztoo/LumeGX-RDNA1`), for AMD RDNA 1
cards (Radeon RX 5000 series and related RDNA 1 Radeon Pro cards). The official
engine binary and official rendering are kept intact; the engine selects its
RDNA1 paths from the card's D3D12 capabilities and AMD RDNA1 device family.
Defaults were tuned for an RX 5600 XT 6 GB; the upstream RDNA 1 engine build
was confirmed playable there. This renamed/relabelled launcher build has
string-only changes and has passed its contract test, not a hardware run yet.
Upstream engine tests used an RX 5700 XT 8 GB; other Navi 10/12/14 cards are
not confirmed (upstream triage notes list RX 5600 XT and RX 5500 XT reports).
The package includes the Nacho launcher, migrated LumeGX saves/storage,
saves/storage, FSR/D3D12/SDL3 runtime DLLs, and the official shader-replacement
files. No game files, cache, or logs are included.

## Downloads

Everything is attached to the
[release nacho-v1.0.10](https://github.com/halfbak3dnacho/nacho/releases/tag/nacho-v1.0.10),
and the same build files are stored directly in this repository on `main`:

- packaged zips in the repository root: `nacho-low-tier.zip`,
  `nacho-native-znver3-OPTIONAL.zip`, `LumeGX-RDNA1-d9b9e5e-source.zip`
- unpacked builds in `nacho/` and `nacho-native-znver3-OPTIONAL/`

| File | What it is |
|---|---|
| [nacho-low-tier.zip](https://github.com/halfbak3dnacho/nacho/releases/download/nacho-v1.0.10/nacho-low-tier.zip) | **Recommended.** Official LumeGX 1.0.8 engine binary unchanged; Nacho launcher; migrated saves/storage. |
| [nacho-native-znver3-OPTIONAL.zip](https://github.com/halfbak3dnacho/nacho/releases/download/nacho-v1.0.10/nacho-native-znver3-OPTIONAL.zip) | **Optional, Zen 3 CPUs only.** Same package with the engine rebuilt using `-C target-cpu=znver3`; official engine binary included as fallback. |
| [LumeGX-RDNA1-d9b9e5e-source.zip](https://github.com/halfbak3dnacho/nacho/releases/download/nacho-v1.0.10/LumeGX-RDNA1-d9b9e5e-source.zip) | Upstream source at commit `d9b9e5e` (GPL-3.0-or-later). |

SHA-256 hashes and sizes: [nacho-sha256.txt](nacho-sha256.txt).

## Quick start

1. Extract the zip anywhere, e.g. `C:\nacho`.
2. Double-click **Play Nacho Launcher.exe**.
3. On the first run only, pick the game folder that contains
   `game_scarlett_master.exe`.
4. The first load builds the pipeline cache; leave the window open. Later
   launches reuse `cache\` and are faster. Do not delete `cache\`.
5. Read `nacho-README.txt` inside the package for defaults,
   troubleshooting, clean-cache test notes, and native-build fallback steps.

If updating from an earlier package, delete the old desktop shortcut
`Play Nacho 5600 XT.lnk`; this launcher creates `Play Nacho Launcher.lnk`.

The packages also include the upstream `LumeGX Launcher.exe` (LumeGX Vista by
dgm21) unchanged as an optional advanced launcher. You do not need it when
playing through `Play Nacho Launcher.exe`.

## Defaults (applied on first run; later in-game changes persist)

- Xbox Series S profile, 1920x1080, 30 FPS cap, borderless
- FSR Balanced, sharpening 0.6, frame generation forced OFF
- Texture detail 1 level down, world LOD 0.5, stream budget 2500 MB
- LumeGX RDNA1 fallbacks: mesh records, barycentrics, no-ray-tracing lighting
- The Nacho launcher enables the corner-weights records switch (the same
  switch used by 1.0.8's RX 5700 XT preset script). Upstream describes it as
  avoiding the extra geometry stage for records that read barycentrics (about
  0.7 ms less mesh drawing on the RX 5700 XT). When comparing that switch on
  versus off, use a clean `cache\` folder for the test run.

Compatibility: the package does not gate on a specific RDNA 1 model. The
defaults are conservative for 6-8 GB RDNA 1 cards. 4 GB and 3 GB RDNA 1 cards
are not validated and may not run well (upstream calls 4 GB below the practical
minimum). If one runs and VRAM is tight, try Texture detail `2 levels down`,
FSR Performance, or a lower output resolution in the F10 menu. The engine's
texture auto-drop also steps detail down when the card stays full.

## Optional native Zen 3 candidate

`nacho-native-znver3-OPTIONAL.zip` differs from the standard package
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

This is the low-tier build for RDNA 1 cards (RX 5000 series / related RDNA 1
Radeon Pro cards), with defaults tuned for an RX 5600 XT 6 GB. Do not mix this
folder with other builds or tiers.

## Source and license

- Upstream project: [gabztoo/LumeGX-RDNA1](https://github.com/gabztoo/LumeGX-RDNA1)
  at commit `d9b9e5e787613f529fd77745aad0505a9972d2c5` (LumeGX 1.0.8).
- nacho is the custom launcher/package layer for this build.
- Launcher source: [launcher/PlayNachoLauncher.cs](launcher/PlayNachoLauncher.cs) and [launcher/README.md](launcher/README.md) (GPL-3.0-or-later).
- License: GPL-3.0-or-later; see [LICENSE](LICENSE) and [SOURCE.md](SOURCE.md).
