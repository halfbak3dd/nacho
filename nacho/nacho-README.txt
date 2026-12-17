nacho - low-tier package (RDNA 1 / RX 5000 series)
=======================================================

nacho is a custom launcher and package for the LumeGX 1.0.8 engine
(SonicRaT #45 optimizations included), for RDNA 1 cards (Radeon RX 5000 series
and related RDNA 1 Radeon Pro cards). The engine executable in bin\ is the
official LumeGX 1.0.8 release binary, unchanged. The bundled
"Play Nacho Launcher.exe" launcher applies the RDNA 1 / Series S low-tier
profile and enables the RDNA1 fallbacks. Defaults are tuned for an RX 5600 XT
6 GB; the upstream RDNA 1 engine build was confirmed playable there. This
renamed/relabelled launcher build has string-only changes and has passed its
contract test, not a hardware run yet. Upstream engine tests used an
RX 5700 XT 8 GB; other Navi 10/12/14 cards are not confirmed (upstream triage
notes list RX 5600 XT and RX 5500 XT reports).

Your migrated LumeGX progress is already inside this package:

    data\7952987A\saves\0009000000000001\...
    data\7952987A\storage\settings\settings.xml

No files need to be copied.

HOW TO START
1. Extract this zip anywhere, e.g. C:\nacho.
2. Double-click "Play Nacho Launcher.exe".
3. First run only: pick the game folder containing game_scarlett_master.exe
   (D:\Games\Grand Theft Auto VI\game on your PC).
4. The first load builds the pipeline cache; leave the window open. Later
   launches reuse cache\ and are faster. Do not delete cache\.
5. Keep your old LumeGX folder untouched as a backup until the save loads and
   plays correctly.
   If updating from an earlier package, delete the old desktop shortcut
   "Play Nacho 5600 XT.lnk"; this launcher creates "Play Nacho Launcher.lnk".

DEFAULTS (applied by the launcher on first run; later F10 changes persist)
- Xbox Series S profile, 1920x1080, 30 FPS cap, borderless
- FSR Balanced, sharpening 0.6, frame generation OFF (always forced off)
- Texture detail 1 level down, world LOD 0.5, stream budget 2500 MB
- LumeGX RDNA1 fallbacks: mesh records, barycentrics, no-ray-tracing lighting
- The Nacho launcher also sets LARP_RECORDS_CORNER_WEIGHTS=1, the same switch
  used by 1.0.8's play-rx5700xt.cmd. Upstream describes it as avoiding the
  extra geometry stage for records that read barycentrics (about 0.7 ms less
  mesh drawing on the RX 5700 XT).

RDNA 1 COMPATIBILITY
The launcher does not check or restrict the GPU model. The defaults are
conservative for 6-8 GB RDNA 1 cards. 4 GB and 3 GB RDNA 1 cards are not
validated and may not run well (upstream calls 4 GB below the practical
minimum). If one runs and VRAM is tight, set Texture detail to 2 levels down,
use FSR Performance, or lower the output resolution in the F10 menu. The
engine's texture auto-drop also steps detail down when the card stays full.
Upstream's engine fix was tested on an RX 5700 XT 8 GB; other Navi 10/12/14
cards are not confirmed.

CLEAN-CACHE NOTE (important when comparing or testing)
If you test with LARP_RECORDS_CORNER_WEIGHTS=1 after playing with it off (or
the other way around), use a clean cache folder for the test run so pipelines
built under the other setting are not reused. Move or delete cache\ before
the test, let the first load finish rebuilding it, and keep cache\ in place
for normal play.

TROUBLESHOOTING (optional lines in user.env, one at a time, restart after each)
- Black or flickering dots:            LARP_LEGACY_MUL_PLAIN=0
- Odd light in rooms:                  LARP_SCREEN_PROBES=title
- Too bright outdoors / sunlight:      LARP_AMBIENT_SKY=0
- Exposure too bright:                 LARP_EXPOSURE=-0.5  (or -1.0)

If something is wrong, send logs\play.log (and logs\play-out.log if present)
plus a screenshot.

OPTIONAL NATIVE BUILD FOR ZEN 3
A separate optional package (nacho-native-znver3-OPTIONAL.zip) has
the same files, but its engine executable was rebuilt from the same 1.0.8
source with native Zen 3 code generation (-C target-cpu=znver3). It requires
an AMD Zen 3 CPU such as the Ryzen 5 5500 and may crash on older CPUs. Real
hardware performance has not been measured by us; the official engine
executable remains the safe default. The optional package includes the
official executable as a fallback plus USE-OFFICIAL-FALLBACK.cmd. See
nacho-build-record.txt for build details and hashes.

Note: do not mix this folder with the high-tier build; they are separate
tiers. High-tier cards use the high-tier build instead.
