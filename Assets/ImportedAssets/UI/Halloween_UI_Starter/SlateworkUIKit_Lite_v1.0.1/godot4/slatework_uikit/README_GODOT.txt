UNTESTED (generated without a Godot install).
Renamed from Hudsmith UI Kit Lite in v1.0.1. Nothing else changed.
Copy this folder to res://slatework_uikit/ . styles/<palette>/<name>.tres are StyleBoxTexture
resources (region_rect on textures/slatework_uikit_<palette>.png). themes/slatework_<palette>.tres is a
Theme; assign it to a root Control (theme property) or Project Settings > GUI > Theme > Custom.
Type variations: ButtonGold, ButtonRed, ButtonGreen, ButtonBlue, ButtonPill, ButtonArcade,
ButtonSmall, ButtonWood, ButtonMetal, ButtonParchment, ButtonGhost, PanelDialogue, PanelWood, ...
Use Nearest texture filtering. Fonts are not included (labels use Godot's default font).
