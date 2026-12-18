UNTESTED (generated without a Godot install).
Renamed from Hudsmith Cards Lite in v1.0.1. Nothing else changed.
Copy this folder to res://cardframe_ui/ . styles/<palette>/<name>.tres are StyleBoxTexture resources
(region_rect on textures/cardframe_ui_<sheet>_<palette>.png). themes/cardframe_ui_<palette>.tres is a small Theme:
Button = end-turn style, Panel / PanelContainer / TooltipPanel = tooltip, plus type variations
PanelKeywordPopup, PanelDescBox, PanelArtWindow, PanelCardSlot, PanelDropZone, PanelTableGreen, ...
Use Nearest texture filtering. Fonts are not included.
