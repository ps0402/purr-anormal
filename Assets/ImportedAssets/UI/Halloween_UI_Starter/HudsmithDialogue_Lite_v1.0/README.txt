Hudsmith Dialogue Lite v1.0
===========================
Pixel dialogue boxes, name plates, choices, typing indicators, portrait frames and emotes,
with 9-slice data and text insets for pixel-perfect text. By coohell.

CONTENTS
--------
18 sprites, every one in 1 palette, at 1x and 4x.
- Dialogue boxes: 2 styles (9-slice): classic, bubble
  + 1 overlay: bubble_tail_down_left
- Name plates: 1 (plate_left_red)
- Choice UI: 4 sprites: 4 choice buttons
- Typing & flow: 4 sprites: 4 next-page caret frames
- Emotes 16x16: 6 emotes:
    exclaim, question, heart, anger, sweat, music

Palettes (alternate palettes are exact index remaps of the same pixels):
  slate      Slate & Gold
Slot order (1-14): outline, shadow, base, light, highlight, white, gold, gold-dark, red, red-dark, green, green-dark, blue, blue-dark
  slate      #14161c #2a2f3a #454c5c #6b7488 #a8b0c0 #f0e8d2 #f0ba46 #b07a24 #d64c40 #8c2c28 #6cc070 #3a7a44 #60a8d8 #33608c

FOLDERS
-------
png/<palette>/1x/<category>/<name>.png   single sprites, source size
png/<palette>/4x/<category>/<name>.png   same, scaled x4 (nearest neighbour)
sheets/<palette>/hudsmith_dialogue_<palette>_1x.png / _4x.png   everything on one sheet
sheets/<palette>/atlas_1x.json / atlas_4x.json   name -> {x, y, w, h}
sheets/<palette>/atlas_hash_1x.json   same rects in the common 'JSON hash' layout (frames{})
data/nine_slice.json (+ nine_slice_4x.json)   rect, margins, content insets, stretch / tile mode
data/ui_data.json   text insets per box and font, name-plate / tab / tail anchors, caret
                    positions, choice label positions + colours, portrait windows, animations
godot4/hudsmith_dialogue/   StyleBoxTexture .tres per 9-slice sprite + a Theme per palette (UNTESTED)
love/   hudsmith_dialogue.lua (draw / draw9 / anim / typewriter) + data + example/main.lua (UNTESTED)
palettes/   .hex, .gpl (GIMP / Aseprite) and palettes.json with the exact slot maps
tools/nineslice_render.py   the reference 9-slice renderer used to verify this pack
previews/   labelled contact sheets and a 9-slice demo

9-SLICE
-------
margins = left, top, right, bottom in source pixels; corners are drawn 1:1.
STRETCH sprites: every edge and centre slice is uniform along its axis, so plain stretch is
pixel-perfect at any size in any engine.
TILE sprites (patterned edges: thought cloud, whisper dashes, shout spikes): the middle repeats
from the inner edge (Godot axis_stretch = Tile, Unity Tiled, GameMaker Repeat). Use sizes of
margins + n x period (see size_rule / tile_period in nine_slice.json) and every engine gives
the same result. Unity tiles from the bottom-left, so off-rule heights crop at the top there.
content = text / icon insets. min_size = smallest size that keeps every corner whole.
Use integer sizes and positions, scale the whole view by an integer, filtering OFF.
Before release every 9-slice sprite was rendered at 4 sizes in every palette with
tools/nineslice_render.py and compared pixel by pixel with an independent expectation.

TEXT INSET TABLE (1x pixels; Lanternbit 10 px line, pitch 11 / Quillstead 12 px line, pitch 14)
---------------------------------------------------------------------------------------------
first line = (x, y) of the line box top (glyph row 0) inside the box; next lines + pitch.
H1..H4 = box height for 1..4 lines. Fonts by coohell are sold separately (not included);
with another font, put its cap top at the 'cap' row and keep the same bottom padding.
box              inner LTRB   LB first   LB cap/base  H1 H2 H3 H4 QS first   QS cap/base  H1 H2 H3 H4
box_classic      4,4,4,4      9,7         8/15   25 36 47 58      9,6         8/16   26 40 54 68     
box_bubble       2,2,2,2      6,4         5/12   19 30 41 52      6,3         5/13   20 34 48 62     
Caret: x = box width - 15, y = box height - 13 for box_classic (per box in ui_data).
Name plates (15 px tall): label line top y = 3 (Lanternbit) / 1 (Quillstead); place the
  plate at y = box top + nameplate.y_from_top (ui_data), x = inner left (left plates).

ANIMATIONS
----------
Frame lists and fps in ui_data.json -> animations:
  caret_next             4 frames @ 6 fps

ENGINE NOTES (all UNTESTED - written from each engine's documentation, not run)
--------------------------------------------------------------------------------
Godot 4: copy godot4/hudsmith_dialogue into your project root (res://hudsmith_dialogue/...).
  styles/<palette>/<name>.tres = StyleBoxTexture (texture_margin_*, content_margin_*,
  axis_stretch_* = Stretch or Tile, region_rect on the palette sheet).
  themes/hudsmith_dialogue_<palette>.tres styles Button (dark choice), Panel / PanelContainer,
  Label, RichTextLabel and VScrollBar, and adds type variations: DialogueClassic ... DialogueSystem,
  NamePlateLeftGold ..., SpeakerTabClassic ..., ChoiceLight, PromptConfirm, PromptCancel,
  BacklogPanel, BacklogRow, PromptBox, PortraitFrameSquare ... (set theme_type_variation).
  Portrait frames must draw over the portrait: use a NinePatchRect after the TextureRect.
  Project Settings > Rendering > Textures > Default Texture Filter = Nearest.
Unity: import the 1x sheet, Texture Type Sprite (2D and UI), Filter Mode Point, Compression
  None; slice by the atlas rects; set Border in the Sprite Editor (Unity order L, B, R, T);
  Image Type Sliced, or Tiled for the tile sprites.
GameMaker: Nine Slice on, Left / Top / Right / Bottom from nine_slice.json; Stretch, or Repeat
  for the tile sprites. Texture interpolation off.
LOVE: love/hudsmith_dialogue.lua (load / draw / draw9 with tile support / anim / typewriter /
  text_origin) and love/example/main.lua, a short typewriter demo.
Phaser 3 (3.60+): load the sheet with atlas_hash_1x.json; this.add.nineslice(x, y, 'ui', name,
  w, h, left, right, top, bottom) for stretch sprites (Phaser's order is L, R, T, B).

9-SLICE TABLE (1x source pixels)
--------------------------------
sprite                        size  GameMaker L,T,R,B Unity L,B,R,T   content L,T,R,B mode
box_classic                  24x24  4,4,4,4           4,4,4,4         9,8,9,8         stretch
box_bubble                   24x24  6,6,6,6           6,6,6,6         6,5,6,5         stretch
plate_left_red               24x15  2,7,8,7           2,7,8,7         4,2,7,2         stretch
choice_dark_normal           24x15  3,3,3,3           3,3,3,3         5,2,5,2         stretch
choice_dark_hover            24x15  3,3,3,3           3,3,3,3         5,2,5,2         stretch
choice_dark_pressed          24x15  3,3,3,3           3,3,3,3         5,3,5,1         stretch
choice_dark_disabled         24x15  3,3,3,3           3,3,3,3         5,2,5,2         stretch
At 4x multiply every number by 4 (or use data/nine_slice_4x.json).

LIMITS / GOOD TO KNOW
---------------------
- No text is baked into any sprite; labels in the previews use the Lanternbit, Quillstead and
  Pocketpip pixel fonts by coohell (sold separately, not included).
- Engine files (Godot .tres / Theme, LOVE helper and example, Phaser notes) were generated and
  checked for consistency with the data, but never opened in those engines.
- Name plates, choice rows, buttons and tabs stretch horizontally and keep their height.
- Pixels are fully opaque or fully transparent (no soft alpha), no anti-aliasing.
- Lite is a free subset in the default palette. The full pack has 193 sprites (25 boxes, 18 plates, 46 choices, 31 indicators, 12 icons, 16 portraits, 39 emotes, 6 busts) in 3 palettes.

HOW IT WAS MADE
---------------
The sprites use pixel grids. A generator script builds the PNGs, sheets and data.

Fonts by coohell: Quillstead (https://coohell.itch.io/quillstead-pixel-font), Lanternbit
(https://coohell.itch.io/lanternbit-pixel-font), bundle (https://coohell.itch.io/pixel-font-bundle).
Same family: Slatework UI Kit (https://coohell.itch.io/hudsmith-ui-kit).

License: see LICENSE.txt (commercial use OK, no credit required, no redistribution).
