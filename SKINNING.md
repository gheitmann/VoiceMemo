# Skinning VoiceMemo

The plugin loads `GUIGraphicsContext.Skin + "\\VoiceMemo.xml"`.

## Layouts

The VoiceMemo window layout is maintained by the skin projects, not by this
plugin repository or its packages. Titan, DefaultWideHD and the other
maintained MediaPortal 1.39 skins ship `VoiceMemo.xml`; third-party skins can
add their own layout using the control contract below.

## Window ID

`3363`

## Controls

- `3` `listcontrol` – WAV recordings
- `4` `label` – header
- `5` `label` – status

## Customising

Copy the `VoiceMemo.xml` of a maintained skin to the skin folder, adjust
positions/fonts/textures, and keep the control IDs and types unchanged.
