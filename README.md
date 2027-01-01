# Voice Memo for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/system-utilities/voicememo
- Original author(s): Alexander Gola (Micropolis)
- Licence: No licence information was published in the original extension listing; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

A clean-room AnyCPU WAV voice memo recorder for MediaPortal 1.

## Features

- Record a WAV memo with the default Windows recording device
- Play a selected memo
- Delete a selected memo with confirmation
- Recordings are stored in `Music\Voice Memos`
- The package ships only the plugin DLL; the window layout is maintained by
  the skin projects

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual install.

1. Close MediaPortal.
2. Copy `Plugins\Windows\VoiceMemo.dll` to `<MediaPortal>\plugins\windows`.
3. Use a skin that provides `VoiceMemo.xml` (Titan, DefaultWideHD and the
   other maintained MediaPortal 1.39 skins do; third-party skins can add their
   own layout using the control contract in `SKINNING.md`).
4. Enable **Voice Memo** in the plugins list.

## Keys

- `REC`: start/stop recording
- `OK` / `PLAY`: play the selected memo
- `DELETE`: delete the selected memo after confirmation
- `BACK`: leave the window

## Notes

Recording uses the Windows MCI waveaudio device. If no recording device is
available, the status line shows the MCI error. The plugin does not change the
default recording device.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

The build writes `dist\VoiceMemo-1.0.3-AnyCPU.zip` and
`dist\VoiceMemo-1.0.3.mpe1` plus SHA256 files.

## Version

- Package: `1.0.3` (the package ships only `Plugins\Windows\VoiceMemo.dll`,
  no `%Skin%` files; the window layout is maintained in the skin projects)

## Licence

GNU GPL v3. See `LICENSE`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (VoiceMemo, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![VoiceMemo - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![VoiceMemo - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![VoiceMemo - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![VoiceMemo - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
