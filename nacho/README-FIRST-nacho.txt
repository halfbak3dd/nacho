nacho - RDNA 1 (RX 5000 series) package
===========================================
Custom Nacho launcher and package for the community RDNA1 build of the
LumeGX 1.0.8 engine (GPL-3.0). No game files are included.
The official release files are unchanged; this folder adds the official Agility SDK + FSR
DLLs fetched by the LumeGX launcher, an optional SDL3.dll (controllers), the one-click Nacho
launcher that applies the RDNA 1 low-tier defaults on first run, and this guide.

QUICK START
1. Extract this ZIP anywhere, e.g. C:\nacho.
2. Double-click "Play Nacho Launcher.exe".
3. First time only: pick the folder that contains game_scarlett_master.exe.
   The launcher creates the desktop shortcut "Play Nacho Launcher" and starts directly.
   Later launches need just one click. If updating from an earlier package, delete the old
   "Play Nacho 5600 XT" desktop shortcut; this launcher creates "Play Nacho Launcher".

FIRST-RUN DEFAULTS (applied once; your changes then persist)
- Xbox Series S profile, 1920x1080 output, 30 FPS cap, borderless
- FSR Balanced upscaling, sharpening 0.6, FSR 3.1
- Frame generation: OFF - always forced off, including by this launcher
- Texture detail: 1 level down; World LOD 0.5; stream budget 2500 MB
- Interior lighting fallback on; 5 recording threads; 2 background pipeline workers
- LumeGX RDNA1 fallbacks on: mesh records, barycentrics, no-ray-tracing lighting
- Classic keyboard profile, automatic controller/prompts

RDNA 1 SUPPORT
The launcher does not restrict the GPU model. The defaults are conservative for 6-8 GB
RDNA 1 cards (Radeon RX 5000 series and related RDNA 1 Radeon Pro cards) and were tuned for
an RX 5600 XT 6 GB, where the upstream RDNA 1 engine build was confirmed playable. This
renamed/relabelled launcher build has only passed its contract test so far, not a hardware
run. 4 GB and 3 GB cards are not validated and may not run well (upstream calls 4 GB below
the practical minimum); if one runs and VRAM is tight, lower Texture detail (2 levels down),
use FSR Performance, or drop output resolution. Upstream's engine fix was tested on an
RX 5700 XT 8 GB; other Navi 10/12/14 cards are not confirmed (upstream triage notes list
RX 5600 XT and RX 5500 XT reports).

CHANGING SETTINGS
Use the game's F10 menu (or LumeGX Launcher if you prefer). Changes now persist across
launches; this launcher no longer overwrites your quality choices every time.
- Sharper picture: set Upscaler mode to FSR Quality (or TAA), or raise Texture detail to
  default/full - this uses more VRAM (tight on 4 GB cards) and may lower FPS/stutter.
- Smoother: keep FSR Balanced (or Performance if needed) and Texture detail 1 level down.
- Frame generation stays off no matter what is set in the menu/launcher.

TOO BRIGHT IN SUNLIGHT / ODD LIGHTING
RDNA 1 cards have no hardware ray tracing; LumeGX uses a screen-probe/ambient stand-in that can
overshoot direct sun in some areas/times of day. Try ONE change at a time:
1. In game, F10 menu -> Exposure: lower it live (try -0.5 EV, then -1.0 EV). To keep it,
   edit user.env beside the launcher and uncomment/add:
       LARP_EXPOSURE=-0.5        (or -1.0)
2. If still blown/odd, add this line to user.env and restart:
       LARP_SCREEN_PROBES=title
3. If outdoor fill/sky looks too bright, try:
       LARP_AMBIENT_SKY=0
Keep every line commented again to reset to defaults.

FIRST LAUNCH IS SLOW
LumeGX translates every shader again once and builds its own pipeline cache on first start.
Leave the window open until loading finishes; later launches are faster. Do not copy an
old high-tier cache into this folder.

IF IT CRASHES OR HANGS
Send logs\play.log from this folder (make a ZIP of it) plus a screenshot of the problem area
and what you were doing.

SAVES / OLD PACKAGE
This folder keeps its own data and saves. Keep the old high-tier folder as backup. To reuse
old saves, close the game and copy both saves\ and storage\ from the old folder's
data\7952987A\ into this folder's data\7952987A\ (do not copy settings.ini or temp\).

WHAT IS INCLUDED
- Official LumeGX 1.0.8 files: LumeGX Launcher.exe, bin engine executable, shader-replace\, docs
- bin\D3D12\D3D12Core.dll, bin\D3D12\d3d12SDKLayers.dll  (Microsoft Agility SDK 1.620.2)
- bin\fsr\amd_fidelityfx_*.dll                            (AMD FSR / frame generation)
- bin\SDL3.dll (optional, for controllers other than XInput)
- Play Nacho Launcher.exe (one-click Nacho launcher; starts the engine and keeps FG off)
- user.env (optional troubleshooting overrides only)

Credits: LumeGX-RDNA1 (gabztoo), larp-amd (iceboerg00/larp-amd), LARP, FidelityFX SDK, SDL3.
nacho is the custom package/launcher layer for this build.
