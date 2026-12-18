Gravelight Halloween UI Lite v1.0.1
Renamed from Hudsmith Halloween Kit Lite in v1.0.1. Nothing else changed.
================================
Spooky pixel-art UI skin + 16x16 Halloween icons with engine-ready 9-slice data. By coohell.

CONTENTS
--------
23 sprites in total, every one in 1 palette, at 1x and 4x.
- Icons: 12 Halloween icons, 16x16, 1 px dark outline, light from the top-left
    pumpkin, jack_grin, ghost, bat_up, skull, candle_lit, potion_round, witch_hat, tombstone,
    moon_crescent, black_cat, candy_corn
- Panels: 2 panel styles = 2 nine-slice sprites
    tombstone, cobweb
- Buttons: 1 styles x 4 states (normal, hover, pressed, disabled) = 4 sprites
    pumpkin
- Bars: 1 styles (frame + fill + damage-ghost + flash each; cell bars add half / empty cells) = 4 sprites
    pumpkin_hp
- Cursors: 1 at 16x16 (hotspots in data/ui_data.json)

Palettes (the alternate palette is an exact index remap of the same pixels):
  pumpkin  Pumpkin Night
Slot order (1-14): outline, shadow, base, light, highlight, bone (white), pumpkin (gold), pumpkin-dark (gold-dark), blood (red), blood-dark (red-dark), slime (green), slime-dark (green-dark), ghost (blue), ghost-dark (blue-dark)
  pumpkin  #140c18 #2b1d36 #45304f #6c4f7c #a88cbc #f2e6cc #f28c28 #a8501e #c8323c #6e1a26 #8bd450 #3e7a33 #8fd6d0 #3a6f78

FOLDERS
-------
png/<palette>/1x/<category>/<name>.png   single sprites, source size
png/<palette>/4x/<category>/<name>.png   same, scaled x4 (nearest neighbour)
sheets/<palette>/gravelight_halloween_ui_<palette>_1x.png / _4x.png   everything on one sheet
sheets/<palette>/atlas_1x.json / atlas_4x.json   name -> {x, y, w, h}
sheets/<palette>/atlas_hash_1x.json   same rects in the common 'JSON hash' layout (frames{})
data/nine_slice.json (+ nine_slice_4x.json)   name -> rect, margins, content insets, stretch mode
data/ui_data.json   button label colours per state, bar parts + fill insets, overlay anchors (speech
                    tails, slime drips), cursor hotspots, widget anchors, animation frame lists + fps
godot4/gravelight_halloween_ui/   StyleBoxTexture .tres per 9-slice sprite + a Theme per palette (UNTESTED)
love/   gravelight_halloween_ui.lua (draw / draw9 / anim helper) + gravelight_halloween_ui_data.lua (UNTESTED)
palettes/   .hex, .gpl (GIMP / Aseprite) and palettes.json with the exact slot maps
tools/nineslice_render.py   the reference 9-slice renderer used to verify this pack
previews/   labelled contact sheets and a 9-slice demo

HOW THE 9-SLICE DATA WORKS
--------------------------
margins = left, top, right, bottom in source pixels. Corners are drawn 1:1; edges and the centre
stretch. Every edge and centre slice in this pack is uniform along its stretch axis, so plain
STRETCH mode is pixel-perfect at any size in any engine. All decoration (moss, cracks, cobwebs,
bone knobs, slime drips, brass corners, wings, horns) sits in the fixed corners. Before release
every 9-slice sprite was rendered at 4 sizes in every palette with tools/nineslice_render.py and
compared pixel by pixel with an independently built expectation.
content = where text / icons go (insets from the sprite edges). min_size = smallest size that
keeps all corners intact. Use integer sizes and positions; scale the whole game view by an integer
for crisp pixels, and turn texture filtering OFF (nearest / point).

BUTTON STATES
-------------
All four states of a style share one size and one set of margins, so you can swap them without
moving anything. The face travels: hover = raised 1 px, pressed = sunk 1 px; disabled = grey.
Each state has its own content rect, so a label centred in it moves with the face. The ghost style
is flat. tombstone is a small button sized for the Pocketpip 3x5 font. Label colours per state and
palette are in data/ui_data.json.

BARS
----
Continuous bars: draw the frame (9-slice) at the bar size; inside it, at fill_inset, draw the ghost
(damage trail) and then the fill on top, each 9-sliced to value x inner width and the inner height.
Swap frame -> flash for 1-2 frames on a hit. Horizontal bars stretch horizontally and keep their
height. Vertical bars (candle, potion): height = value x inner height, anchored at the bottom; the
candle flame and the potion's round bottom live in the fill's fixed slices (fill_min_height).
Cell bars (bone, pumpkin_heart, soul_pip): draw one cell every 'pitch' pixels. All numbers:
data/ui_data.json -> bars.

CURSORS (16x16)  hotspot x,y
  cursor_bone_pointer        5,0

ENGINE NOTES (all UNTESTED - written from each engine's documentation, not run)
--------------------------------------------------------------------------------
Godot 4: copy godot4/gravelight_halloween_ui into your project root so the paths resolve as
  res://gravelight_halloween_ui/... . Each .tres is a StyleBoxTexture (texture_margin_*, content_margin_*,
  axis_stretch_* = stretch, region_rect on the palette sheet). themes/gravelight_halloween_ui_<palette>.tres
  styles Button (pumpkin) and PanelContainer variations PanelTombstone / PanelCobweb.
  Set Project Settings > Rendering > Textures > Default Texture Filter = Nearest.
  Bars: use two NinePatchRect nodes (frame, fill) and set the fill size from code.
Unity: import the 1x sheet (or single PNGs), Texture Type Sprite (2D and UI), Filter Mode Point,
  Compression None; Sprite Mode Multiple and slice by the atlas rects; set Border in the Sprite
  Editor (Unity order L, B, R, T - see the table); Image Type Sliced (Fill Center on).
GameMaker: import a PNG as a sprite, open Nine Slice, enable it and enter Left, Top, Right, Bottom
  from the table; leave every region on Stretch. Texture interpolation off.
LOVE: see love/gravelight_halloween_ui.lua (ui.load / ui.draw / ui.draw9 / ui.anim). Draw to a 1x canvas,
  scale by an integer. love.graphics.setDefaultFilter('nearest', 'nearest').
Phaser 3 (3.60+): this.load.atlas('ui', 'gravelight_halloween_ui_pumpkin_1x.png', 'atlas_hash_1x.json');
  this.add.nineslice(x, y, 'ui', 'panel_tombstone', w, h, left, right, top, bottom) - Phaser's
  argument order is left, right, top, bottom. Set pixelArt: true in the game config.
Defold / other engines: the atlas JSON + nine_slice.json carry everything (rects, margins).

9-SLICE TABLE (1x source pixels)
--------------------------------
sprite                            size  GameMaker L,T,R,B  Unity L,B,R,T    content L,T,R,B
panel_tombstone                  34x38  12,15,12,9         12,9,12,15       8,11,8,9       
panel_cobweb                     36x32  16,16,16,4         16,4,16,16       5,5,5,5        
button_pumpkin_normal            18x16  5,5,5,5            5,5,5,5          4,3,4,3        
button_pumpkin_hover             18x16  5,5,5,5            5,5,5,5          4,2,4,4        
button_pumpkin_pressed           18x16  5,5,5,5            5,5,5,5          4,4,4,2        
button_pumpkin_disabled          18x16  5,5,5,5            5,5,5,5          4,3,4,3        
bar_pumpkin_hp_frame             30x12  11,5,11,6          11,6,11,5        0,0,0,0        
bar_pumpkin_hp_fill                8x4  1,1,1,1            1,1,1,1          0,0,0,0        
bar_pumpkin_hp_ghost               8x4  1,1,1,1            1,1,1,1          0,0,0,0        
bar_pumpkin_hp_flash             30x12  11,5,11,6          11,6,11,5        0,0,0,0        
At 4x multiply every number by 4 (or use data/nine_slice_4x.json).

LIMITS / GOOD TO KNOW
---------------------
- No text is baked into any sprite (the RIP on one tombstone icon is part of the picture); labels in
  the previews use the Lanternbit and Pocketpip pixel fonts (sold separately, not included).
- Engine files (Godot .tres / Theme, LOVE helper, Phaser notes) were generated and checked for
  consistency with the data, but never opened in those engines.
- Bars, buttons and tabs are designed for horizontal stretching; keep them at source height.
- Cobweb threads and the spider's thread are 1 px lines without an outline (made for dark UIs).
- Pixels are fully opaque or fully transparent (no soft alpha), no anti-aliasing. The ghostly
  panel fakes translucency with flat bands of ghost teal.
- Lite is a free subset in Pumpkin Night only. The full kit has 72 icons, 15 panels, 7 button
  styles, 13 bar styles, widgets, 5 cursors, animated decorations and the Slate & Gold palette.

HOW IT WAS MADE
---------------
The sprites use pixel grids. A generator script builds the PNGs, sheets and data.

Same family by coohell: Slatework UI Kit (https://coohell.itch.io/hudsmith-ui-kit), Keycap Prompts
(https://coohell.itch.io/hudsmith-prompts), Glyphbit Icons (https://coohell.itch.io/hudsmith-icon-font),
Lanternbit (https://coohell.itch.io/lanternbit-pixel-font), Pocketpip
(https://coohell.itch.io/pocketpip-pixel-font), Bannerstone (https://coohell.itch.io/bannerstone-pixel-font).

License: see LICENSE.txt (commercial use OK, no credit required, no redistribution).
