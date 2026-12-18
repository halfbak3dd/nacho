# Nacho low-tier launcher v3 - public testing guide

This is a **public testing fork** for the pending **nacho low-tier launcher v3** candidate
(Style B, "Nacho Medianoche"). It is not the stable release. The stable low-tier build stays at
[halfbak3dnacho/nacho release nacho-v1.0.10](https://github.com/halfbak3dnacho/nacho/releases/tag/nacho-v1.0.10).

## What you are testing

- Test file: `nacho-launcher-v3-test.zip`
  - size: 84,179,417 bytes
  - SHA-256: `5EA700350C841BCF218CBA86B130726C75790417CCB59F1AD72438D96BCB7306`
  - download: [nacho-testing-v3-20261217 release asset](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-testing-v3-20261217/nacho-launcher-v3-test.zip)
- Inside the zip: `Play Nacho Launcher.exe` (81,920 bytes, SHA-256
  `495AB0A6098512DAE06E5176375208FF00BB6175715BA2EEBEF99FFF9C425429`) plus the standard low-tier package.
- What changed: **launcher only** - custom dark UI, chip/wordmark, profile card, theme cycle
  (`Medianoche`, `Sol`, `Comal`, `Clasico`, saved in `nacho-theme.ini`), and `Saves`, `Open logs`,
  `Backup`, `Theme`, `Advanced`, `About` actions. It keeps the same launch contract as the stable
  launcher and adds only `LARP_NACHO_THEME` (the official 1.0.8 engine ignores it; F10/F9 keep the
  stock palette).
- What did **not** change: the official LumeGX 1.0.8 engine binary, shaders, DLLs, saves/settings,
  and first-run defaults. No gameplay/renderer/shader/profile-default change; no performance claim.
- Review status so far: launcher code/contract review passed and the launch contract test passes.
  The candidate has **not yet been run on RDNA 1 hardware**. That is why this test fork exists.

## Who can help

- Best fit: RDNA 1 cards - Radeon RX 5000 series (RX 5300 / 5500 / 5600 / 5700 family) and related
  RDNA 1 Radeon Pro cards. 6-8 GB cards are the expected target (defaults tuned for RX 5600 XT 6 GB).
- 4 GB and 3 GB cards are **not validated** and may not run well (upstream calls 4 GB below the
  practical minimum). If you try one and it runs, lower `Texture detail` to `2 levels down`, use
  `FSR Performance`, or drop output resolution if VRAM is tight.
- Upstream's engine fix was tested on an RX 5700 XT 8 GB; other Navi 10/12/14 cards are not
  confirmed. Upstream triage notes list RX 5600 XT and RX 5500 XT reports.
- Please test the stable build too if you can: [nacho-v1.0.10](https://github.com/halfbak3dnacho/nacho/releases/tag/nacho-v1.0.10).
  Comparing the test candidate against stable on the same PC/settings is the most useful result.

## How to test

1. **Verify the download.** In PowerShell:
   ```powershell
   Get-FileHash .\nacho-launcher-v3-test.zip -Algorithm SHA256
   ```
   It must match `5EA700350C841BCF218CBA86B130726C75790417CCB59F1AD72438D96BCB7306`.
   Or: `certutil -hashfile nacho-launcher-v3-test.zip SHA256`.
2. **Extract to a new empty folder** (for example `C:\nacho-v3-test`). Do not extract over your
   stable `nacho` folder or your game folder. Close the game first. Keep a backup of your saves.
   If you used an older package, delete the old desktop shortcut `Play Nacho 5600 XT.lnk`; this
   launcher creates `Play Nacho Launcher.lnk`.
3. **First start.** Double-click `Play Nacho Launcher.exe` in the test folder. Pick the folder that
   contains `game_scarlett_master.exe`. The first load can take a while while the pipeline cache is
   built; later launches reuse `cache\`.
4. **Check these items:**
   - Launcher opens, default theme is `Medianoche`; the title bar reads `PLAY NACHO LAUNCHER` and
     the profile card shows `RDNA 1 PROFILE` / `RDNA 1 - low tier`.
   - Click `Theme` through all four themes and restart the launcher: does the chosen theme persist
     in `nacho-theme.ini`? Does the theme button work when the folder is read-only / not writable
     (it should show a notice and keep the theme for that window only)?
   - `PLAY` starts the game with the same profile/defaults as stable, frame generation stays OFF,
     and there is no new crash or hang.
   - Try `Saves`, `Open logs`, `Backup` (game closed first), `Advanced` (opens the bundled upstream
     `LumeGX Launcher.exe`), and `About`.
   - Keyboard/mouse: `Enter`/`Space` activates PLAY, `Escape` closes an overlay or the launcher,
     title-bar drag, minimize and close buttons.
   - Gameplay: same route/save as stable if possible; check no new visual holes, color changes,
     flicker, crash, or performance change versus stable. Remember to compare like for like.
   - UI: any clipped/overlapping text on your resolution/DPI scaling? Include a screenshot.

## How to report your result

Please open an issue on this testing fork:

**[Open a launcher v3 test report](https://github.com/halfbak3dnacho/nacho-test-build/issues/new?template=testing-report.md)**

If the template is not shown, use [issues](https://github.com/halfbak3dnacho/nacho-test-build/issues) and copy the
fields from [TESTING-REPORT-TEMPLATE.md](TESTING-REPORT-TEMPLATE.md) in this repository. One issue per test run/configuration is
ideal; a short "works for me" with the required info below is still very useful.

### Required information

- **System:** exact GPU model and VRAM (e.g. RX 5600 XT 6 GB), graphics driver version (Adrenalin),
  CPU, RAM, Windows version/build, display resolution and scaling.
- **Build under test:** package zip name + SHA-256, `Play Nacho Launcher.exe` size + SHA-256,
  `nacho-build-record.txt` from the test folder. Say whether you also tried stable `nacho-v1.0.10`
  and whether it behaved the same.
- **What you did:** steps to reproduce, route/scene or menu, whether you started from a clean or
  existing cache, theme used (`nacho-theme.ini`), and any `user.env` changes.
- **Expected vs actual:** pass/fail, exact error text/exit code if any, screenshots or a short video
  of the launcher/game issue.
- **Logs:** `logs\play.log`; if `logs\play-out.log` exists attach it too. For a crash also attach
  `data\7952987A\crashes.log` if present. `nacho-theme.ini` and `nacho-build-record.txt` help too.
- **Privacy:** logs and screenshots may contain your Windows username, local paths, hardware
  details, or game scenes. Review and redact anything you do not want public. Do not upload game
  executables, game assets, or personal saves unless you are comfortable sharing them publicly.
- **Do not upload:** the game itself, game files, copyrighted assets, or third-party mods.

## Notes

- This test package contains no game files. LumeGX-RDNA1/LumeGX 1.0.8 is GPL-3.0-or-later by
  gabztoo and contributors; see `LICENSE`, `SOURCE.md`, and `nacho-build-record.txt` in the package.
- The stable package and the test candidate share the same launcher launch contract; the
  candidate is a UI/branding change, not a performance improvement. No performance claim is made.
- Not affiliated with Rockstar Games or Take-Two Interactive.
