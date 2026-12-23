# Voice Memo for MediaPortal 1.39

A clean-room AnyCPU WAV voice memo recorder for MediaPortal 1.

## Features

- Record a WAV memo with the default Windows recording device
- Play a selected memo
- Delete a selected memo with confirmation
- Recordings are stored in `Music\Voice Memos`
- Backdrop, DefaultWideHD, Titan, Apollo and PureVisionHD skin files plus a
  generic fallback for every other installed skin

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual install.

1. Close MediaPortal.
2. Copy `Plugins\Windows\VoiceMemo.dll` to `<MediaPortal>\plugins\windows`.
3. The MPE1 installs skin files for all 26 selectable 1.39 skins with a generic
   fallback for other installed skins.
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

## Licence

GNU GPL v3. See `LICENSE`.
