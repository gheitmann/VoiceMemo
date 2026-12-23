# Skinning VoiceMemo

The plugin loads `GUIGraphicsContext.Skin + "\\VoiceMemo.xml"`.

## Installation strategy

The MPE1 installs polished files for Backdrop, Titan and Apollo, per-skin
layouts for all 26 selectable MediaPortal 1.39 skins (scaled from the generic
layout to the skin reference resolution), and a generic fallback via
`GenericSkinFile` into every other installed skin. Stock files on DefaultWideHD,
LCARS, PureVisionHD 1080 and PureVisionHD 1080 XMAS 2026 are protected with
`NeverOverwrite`; aMPed imports `aMPed.settings.xml`.

The generic fallback uses `font12` and bundled `VoiceMemo_panel.png` /
`VoiceMemo_focus.png`.

## Window ID

`3363`

## Controls

- `3` `listcontrol` – WAV recordings
- `4` `label` – header
- `5` `label` – status

## Customising

Copy `Skins\Generic\VoiceMemo.xml` to the skin folder, adjust positions/fonts/
textures, and keep the control IDs and types unchanged.
