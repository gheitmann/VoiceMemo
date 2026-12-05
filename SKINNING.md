# Skinning VoiceMemo

The plugin loads `GUIGraphicsContext.Skin + "\\VoiceMemo.xml"`.

## Installation strategy

The MPE1 installs polished files for DefaultWideHD, Backdrop, Titan, Apollo and
PureVisionHD 1080 (including XMAS), plus a generic fallback via `GenericSkinFile`
into every other installed skin. Generic files use `NeverOverwrite`.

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
