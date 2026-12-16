Nacho 5600 XT - low-tier package, NATIVE ZEN 3 CANDIDATE
(RX 5600 XT / RDNA 1)
=========================================================

THIS IS THE OPTIONAL NATIVE-CPU CANDIDATE PACKAGE
- The game engine executable in bin\ was rebuilt from the same LumeGX 1.0.8
  source with native Zen 3 code generation (-C target-cpu=znver3). It needs
  an AMD Zen 3 (or newer Zen) CPU; Ryzen 5 5500 is Zen 3. It may crash on
  older CPUs.
- The official LumeGX 1.0.8 engine executable is included beside it in bin\
  as the fallback. It is not used while the native executable works.
- If the native executable will not start, crashes, or behaves oddly: close
  the game, double-click USE-OFFICIAL-FALLBACK.cmd in this folder, then start
  again. The script copies the official executable over the native one. You
  can delete the fallback executable in bin\ and USE-OFFICIAL-FALLBACK.cmd
  after you decide to stay on the official build.
- Native performance on real hardware has not been measured by the packager.
  Treat this as an optional test; use the standard package if unsure.
- Build details, hashes, and logs summary: nacho-build-record.txt.

Nacho 5600 XT is a custom launcher and package for the LumeGX 1.0.8 engine
(SonicRaT #45 optimizations included), configured for the RX 5600 XT / RDNA 1
card. The bundled "Play Nacho 5600 XT.exe" launcher applies the RX 5600 XT /
Series S profile and enables the RDNA1 fallbacks.

Your migrated LumeGX progress is already inside this package:

    data\7952987A\saves\0009000000000001\...
    data\7952987A\storage\settings\settings.xml

No files need to be copied.

HOW TO START
1. Extract this zip anywhere, e.g. C:\Nacho-5600XT-native.
2. Double-click "Play Nacho 5600 XT.exe".
3. First run only: pick the game folder containing game_scarlett_master.exe
   (D:\Games\Grand Theft Auto VI\game on your PC).
4. The first load builds the pipeline cache; leave the window open. Later
   launches reuse cache\ and are faster. Do not delete cache\.
5. Keep your old LumeGX folder untouched as a backup until the save loads and
   plays correctly.

DEFAULTS (applied by the launcher on first run; later F10 changes persist)
- Xbox Series S profile, 1920x1080, 30 FPS cap, borderless
- FSR Balanced, sharpening 0.6, frame generation OFF (always forced off)
- Texture detail 1 level down, world LOD 0.5, stream budget 2500 MB
- LumeGX RDNA1 fallbacks: mesh records, barycentrics, no-ray-tracing lighting
- The Nacho launcher also sets LARP_RECORDS_CORNER_WEIGHTS=1, the same switch
  used by 1.0.8's play-rx5700xt.cmd. Upstream documentation describes it as
  avoiding the extra geometry stage for records that read barycentrics (about
  0.7 ms less mesh drawing). It does not change visuals.

CLEAN-CACHE NOTE (important when comparing or testing)
If you test with LARP_RECORDS_CORNER_WEIGHTS=1 after playing with it off (or
the other way around), use a clean cache folder for the test run so pipelines
built under the other setting are not reused. Move or delete cache\ before
the test, let the first load finish rebuilding it, and keep cache\ in place
for normal play. The same applies when switching between the native and
official engine executables.

TROUBLESHOOTING (optional lines in user.env, one at a time, restart after each)
- Black or flickering dots:            LARP_LEGACY_MUL_PLAIN=0
- Odd light in rooms:                  LARP_SCREEN_PROBES=title
- Too bright outdoors / sunlight:      LARP_AMBIENT_SKY=0
- Exposure too bright:                 LARP_EXPOSURE=-0.5  (or -1.0)

If something is wrong, send logs\play.log (and logs\play-out.log if present)
plus a screenshot.

Note: do not mix this folder with the high-tier build; they are separate
tiers. High-tier cards use the high-tier build instead.
