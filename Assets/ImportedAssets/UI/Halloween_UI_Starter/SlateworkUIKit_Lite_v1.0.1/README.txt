Slatework UI Kit Lite v1.0.1
Renamed from Hudsmith UI Kit Lite in v1.0.1. Nothing else changed.
=========================
Pixel-art HUD / GUI kit with engine-ready 9-slice data. By coohell.

CONTENTS
--------
38 sprites in total, every one in 1 palette, at 1x and 4x.
- Panels: 4 panel styles = 4 nine-slice sprites
    plain, inset, tooltip, dialogue
- Buttons: 2 styles x 4 states (normal, hover, pressed, disabled) = 8 sprites
    slate, gold
- Bars: 4 styles, each frame + fill + damage-ghost + flash frame = 16 sprites
    hp, mp, stamina, xp
- Widgets: 10 sprites: checkbox x4 states, slider (track, fill, knob x4 states)

Palettes (alternate palettes are exact index remaps of the same pixels):
  slate      Slate & Gold
Slot order (1-14): outline, shadow, base, light, highlight, white, gold, gold-dark, red, red-dark, green, green-dark, blue, blue-dark
  slate      #14161c #2a2f3a #454c5c #6b7488 #a8b0c0 #f0e8d2 #f0ba46 #b07a24 #d64c40 #8c2c28 #6cc070 #3a7a44 #60a8d8 #33608c

FOLDERS
-------
png/<palette>/1x/<category>/<name>.png   single sprites, source size
png/<palette>/4x/<category>/<name>.png   same, scaled x4 (nearest neighbour)
sheets/<palette>/slatework_uikit_<palette>_1x.png / _4x.png   everything on one sheet
sheets/<palette>/atlas_1x.json / atlas_4x.json   name -> {x, y, w, h}
sheets/<palette>/atlas_hash_1x.json   same rects in the common 'JSON hash' layout (frames{})
data/nine_slice.json (+ nine_slice_4x.json)   name -> rect, margins, content insets, stretch mode
data/ui_data.json   button label colours per state, bar parts + fill insets, tail anchors,
                    cursor hotspots, widget anchors
godot4/slatework_uikit/   StyleBoxTexture .tres per 9-slice sprite + a Theme per palette (UNTESTED)
love/   slatework_uikit.lua (draw / draw9 helper) + slatework_uikit_data.lua (UNTESTED)
palettes/   .hex, .gpl (GIMP / Aseprite) and palettes.json with the exact slot maps
tools/nineslice_render.py   the reference 9-slice renderer used to verify this pack
previews/   labelled contact sheets and a 9-slice demo

HOW THE 9-SLICE DATA WORKS
--------------------------
margins = left, top, right, bottom in source pixels. Corners are drawn 1:1; edges and the
centre stretch. Every edge and centre slice in this kit is uniform along its stretch axis
(all columns of the top edge are identical, all rows of the side edges are identical, the
centre is one colour pattern repeated), so plain STRETCH mode is pixel-perfect at any size
in any engine - no tile mode needed. Before release every 9-slice sprite was rendered at
4 sizes in every palette with tools/nineslice_render.py and compared pixel by pixel with
the source corners and edge slices.
content = where text / icons go (insets from the sprite edges). min_size = smallest size
that keeps all corners intact. Use integer sizes and positions; scale the whole game view
by an integer for crisp pixels, and turn texture filtering OFF (nearest / point).

BUTTON STATES
-------------
All four states of a style share one size and one set of margins, so you can swap them
without moving anything. The face travels: hover = raised 1 px, pressed = sunk 1 px
(arcade: 2 px), disabled = grey. Each state has its own content rect, so a label centred in
the content rect moves with the face. ghost is flat (no travel). Label colours per state
and palette are in data/ui_data.json.

BARS
----
Continuous bars: draw the frame (9-slice) at the bar size; inside it, at fill_inset, draw
the ghost (damage trail) and then the fill on top, each 9-sliced to value x inner width and
the inner height. Vertical bars: same, height = value x inner height, anchored at the
bottom. Swap frame -> flash for 1-2 frames when hit. Cell bars (segmented, heart, pip):
draw a frame cell every 'pitch' pixels and the fill / ghost cell over it. Bars stretch
horizontally; their height is meant to stay at source size. Shield overlay: draw over a
bar_hp of the same size. All numbers: data/ui_data.json -> bars.

ENGINE NOTES (all UNTESTED - written from each engine's documentation, not run)
--------------------------------------------------------------------------------
Godot 4: copy godot4/slatework_uikit into your project root so the paths resolve as
  res://slatework_uikit/... . Each .tres is a StyleBoxTexture (texture_margin_*, content_margin_*,
  axis_stretch_* = stretch, region_rect on the palette sheet). themes/slatework_<palette>.tres
  styles Button, Panel, PanelContainer, TooltipPanel, LineEdit, CheckBox, CheckButton,
  TabContainer/TabBar, scrollbars, PopupMenu and ItemList, and adds type variations
  ButtonGold, ButtonRed, ... and PanelDialogue, PanelWood, ... (set theme_type_variation).
  Set Project Settings > Rendering > Textures > Default Texture Filter = Nearest.
  Bars: use two NinePatchRect nodes (frame, fill) and set the fill width from code.
Unity: import the 1x sheet (or single PNGs), Texture Type Sprite (2D and UI), Filter Mode
  Point, Compression None, Pixels Per Unit to taste; Sprite Mode Multiple and slice by the
  atlas rects; set Border in the Sprite Editor (Unity order L, B, R, T - see the table);
  Image Type Sliced (Fill Center on).
GameMaker: import a PNG as a sprite, open Nine Slice, enable it and enter Left, Top, Right,
  Bottom from the table; leave every region on Stretch. Texture interpolation off.
LOVE: see love/slatework_uikit.lua (ui.load / ui.draw / ui.draw9). Draw to a 1x canvas,
  scale by an integer. love.graphics.setDefaultFilter('nearest', 'nearest').
Phaser 3 (3.60+): this.load.atlas('ui', 'slatework_uikit_slate_1x.png', 'atlas_hash_1x.json');
  this.add.nineslice(x, y, 'ui', 'panel_plain', w, h, left, right, top, bottom) - note Phaser's
  argument order is left, right, top, bottom. Set pixelArt: true in the game config.
Defold / other engines: the atlas JSON + nine_slice.json carry everything (rects, margins).

9-SLICE TABLE (1x source pixels)
--------------------------------
sprite                            size  GameMaker L,T,R,B  Unity L,B,R,T    content L,T,R,B
panel_plain                      16x16  2,2,2,2            2,2,2,2          4,4,4,4        
panel_inset                      16x16  2,2,2,2            2,2,2,2          3,3,3,3        
panel_tooltip                    12x12  2,2,2,2            2,2,2,2          3,3,3,3        
panel_dialogue                   24x24  4,4,4,4            4,4,4,4          6,5,6,5        
button_slate_normal              16x16  2,4,2,4            2,4,2,4          3,3,3,3        
button_slate_hover               16x16  2,4,2,4            2,4,2,4          3,2,3,4        
button_slate_pressed             16x16  2,4,2,4            2,4,2,4          3,4,3,2        
button_slate_disabled            16x16  2,4,2,4            2,4,2,4          3,3,3,3        
button_gold_normal               16x16  1,4,1,4            1,4,1,4          3,3,3,3        
button_gold_hover                16x16  1,4,1,4            1,4,1,4          3,2,3,4        
button_gold_pressed              16x16  1,4,1,4            1,4,1,4          3,4,3,2        
button_gold_disabled             16x16  1,4,1,4            1,4,1,4          3,3,3,3        
bar_hp_frame                      16x8  2,2,2,2            2,2,2,2          0,0,0,0        
bar_hp_fill                        8x4  1,1,1,1            1,1,1,1          0,0,0,0        
bar_hp_ghost                       8x4  1,1,1,1            1,1,1,1          0,0,0,0        
bar_hp_flash                      16x8  2,2,2,2            2,2,2,2          0,0,0,0        
bar_mp_frame                      16x8  2,2,2,2            2,2,2,2          0,0,0,0        
bar_mp_fill                        8x4  1,1,1,1            1,1,1,1          0,0,0,0        
bar_mp_ghost                       8x4  1,1,1,1            1,1,1,1          0,0,0,0        
bar_mp_flash                      16x8  2,2,2,2            2,2,2,2          0,0,0,0        
bar_stamina_frame                 16x8  2,2,2,2            2,2,2,2          0,0,0,0        
bar_stamina_fill                   8x4  1,1,1,1            1,1,1,1          0,0,0,0        
bar_stamina_ghost                  8x4  1,1,1,1            1,1,1,1          0,0,0,0        
bar_stamina_flash                 16x8  2,2,2,2            2,2,2,2          0,0,0,0        
bar_xp_frame                      16x7  2,2,2,2            2,2,2,2          0,0,0,0        
bar_xp_fill                        8x3  1,1,1,1            1,1,1,1          0,0,0,0        
bar_xp_ghost                       8x3  1,1,1,1            1,1,1,1          0,0,0,0        
bar_xp_flash                      16x7  2,2,2,2            2,2,2,2          0,0,0,0        
slider_track                      16x7  2,2,2,2            2,2,2,2          2,2,2,2        
slider_fill                        6x3  1,1,1,1            1,1,1,1          0,0,0,0        
At 4x multiply every number by 4 (or use data/nine_slice_4x.json).

LIMITS / GOOD TO KNOW
---------------------
- No text is baked into any sprite; labels in the previews use the Lanternbit and Pocketpip
  pixel fonts (sold separately, not included).
- Engine files (Godot .tres / Theme, LOVE helper, Phaser notes) were generated and checked
  for consistency with the data, but never opened in those engines.
- Bars and the banner are designed for horizontal stretching; keep them at source height.
- Pixels are fully opaque or fully transparent (no soft alpha), no anti-aliasing.
- Lite is a free subset: default palette only. The full kit has 16 panels, 12 button styles, 24 bar styles, widgets, cursors and 3 palettes.

HOW IT WAS MADE
---------------
The sprites use pixel grids. A generator script builds the PNGs, sheets and data.

Matching fonts by coohell: Glyphbit Icons (https://coohell.itch.io/hudsmith-icon-font),
Lanternbit (https://coohell.itch.io/lanternbit-pixel-font), Pocketpip
(https://coohell.itch.io/pocketpip-pixel-font), Bannerstone (https://coohell.itch.io/bannerstone-pixel-font).

License: see LICENSE.txt (commercial use OK, no credit required, no redistribution).
