# Play Nacho Launcher source

`PlayNachoLauncher.cs` is the GPL-3.0-or-later C# source for the standalone
`Play Nacho Launcher.exe` (18,432 bytes, SHA-256
`27C8A8936EE5A88E47EA081A27C1A26E8AF5C6C332D8516EEA92B30513E67F7C`) shipped in
the `nacho` low-tier package.

It is a small .NET Framework WinForms helper that applies the RDNA 1 / Series S
low-tier defaults on first run, validates `user.env` overrides, keeps frame
generation forced off, enables the corner-weights records switch, writes the
title's default settings/menu files, and starts `bin\larp.exe` through
`%ComSpec%` with the same command line and `LARP_*` environment as before.

Build (from this `launcher\` folder, .NET Framework `csc.exe` 14.8.10001.0):

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" `
  /nologo /codepage:65001 /optimize+ /target:winexe /platform:x64 `
  /out:"Play Nacho Launcher.exe" PlayNachoLauncher.cs
```

The source is provided under GPL-3.0-or-later; see the repository `LICENSE`.
The official LumeGX 1.0.8 engine files are separate upstream work by gabztoo
and contributors (GPL-3.0-or-later); see `SOURCE.md`.

No game files are included. Not affiliated with Rockstar Games or Take-Two
Interactive.
