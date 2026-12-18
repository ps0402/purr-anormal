Cardframe UI Lite v1.0.1
Renamed from Hudsmith Cards Lite in v1.0.1. Nothing else changed.
========================
Pixel-art card game UI kit: deckbuilder cards, a full 52 + 2 playing-card deck, table and HUD
pieces, status icons and animation strips, with engine-ready data. By coohell.

CONTENTS
--------
47 sprites in total, every one in 1 palette, at 1x and 4x.
- Card frames: 2 sprites - 
- Card backs: 2 sprites - 
- Suit pips: 12 sprites - 
- Rank glyphs: 26 sprites - 
- Table: 1 sprites - 
- HUD: 4 sprites - 
  (Lite subset: blank cards, the royal back, all suit pips, black rank glyphs, the green felt
   table and the end-turn button in 4 states; Slate & Gold palette only.)

Palettes (alternate palettes are exact index remaps of the same pixels):
  slate      Slate & Gold
Slot order (1-14): outline, shadow, base, light, highlight, white, gold, gold-dark, red, red-dark, green, green-dark, blue, blue-dark
  slate      #14161c #2a2f3a #454c5c #6b7488 #a8b0c0 #f0e8d2 #f0ba46 #b07a24 #d64c40 #8c2c28 #6cc070 #3a7a44 #60a8d8 #33608c

FOLDERS
-------
png/<palette>/1x/<category>/<name>.png   single sprites, source size
png/<palette>/4x/<category>/<name>.png   same, scaled x4 (nearest neighbour)
sheets/<palette>/cardframe_ui_<sheet>_<palette>_1x.png / _4x.png   3 sheets: cards, playing, table
sheets/<palette>/atlas_1x.json / atlas_4x.json   name -> {sheet, x, y, w, h} (all three sheets)
sheets/<palette>/atlas_hash_<sheet>_1x.json   the same rects in the common 'JSON hash' layout, one per sheet
strips/<palette>/<animation>_1x.png / _4x.png   every animation as one horizontal strip (frames left to
                    right, no gaps; frame size, count and fps in data/ui_data.json -> animations)
data/nine_slice.json (+ nine_slice_4x.json)   name -> sheet, rect, margins, content insets, stretch / tile
data/card_layout.json   where the art window, banner, title, gem, crest, description and type plate sit in
                        both card sizes; playing-card index / pip / court positions (pixel exact)
data/hand_fan.json   anchor x / y + rotation for hands of 1-10 cards (both sizes)
data/ui_data.json   end-turn label colours, animations (frames, fps, loop, offset), tooltip tails,
                    counters, piles, chips, dice, digits, orbs, state overlays, banner label colours
godot4/cardframe_ui/   StyleBoxTexture .tres per 9-slice sprite + a small Theme per palette (UNTESTED)
love/   cardframe_ui.lua (draw / draw9 / card / fan) + cardframe_ui_data.lua (UNTESTED)
palettes/   .hex, .gpl (GIMP / Aseprite) and palettes.json with the exact slot maps
tools/nineslice_render.py   the reference 9-slice renderer used to verify this pack
previews/   labelled contact sheets per palette and a 9-slice demo

BUILDING A CARD
---------------
Quick: draw card_<rarity>_<type>_<size>, then gem_<size>_<cost> at the gem position, then your art inside
the art window content rect, then the title and description text (positions in data/card_layout.json).
If you draw art over a template, draw the gem again afterwards (the gem overlaps the art window).
From parts: frame -> art_window -> your art -> desc_box -> header_<type> -> type_tag_<type> -> crest -> gem.
Small card: 32x44, title in Pocketpip caps (about 6 characters), 1 line of Pocketpip in the description.
Large card: 64x88, title in Lanternbit (about 8 characters), 2 lines of Lanternbit in the description.
States / glow: draw state_<kind>_<size> or glow_<size>_<n> at (card_x - 4, card_y - 4).
Hand fan: data/hand_fan.json gives where each card's bottom-centre goes and its rotation. Rotate in your
engine with nearest filtering (or render the hand to a 1x canvas first). No pre-rotated sprites are included.

PLAYING CARDS
-------------
play_<size>_<suit>_<rank> (rank a, 2-10, j, q, k) and play_<size>_joker_red / _black are ready to use.
The parts (pips, ranks, emblems, blank face) and card_layout.json -> playing let you rebuild or restyle them.
Small cards show the index across the top (rank + pip), so a solitaire tableau can overlap them by 10 px.

HOW THE 9-SLICE DATA WORKS
--------------------------
margins = left, top, right, bottom in source pixels. Corners are drawn 1:1; edges and the centre stretch,
or TILE where stretch says 'tile' (table_wood vertically, slot_drop_* on both axes). Every stretch slice is
uniform along its axis, so stretching is pixel-perfect at any size. Before release every 9-slice sprite was
rendered at 4 sizes in every palette with tools/nineslice_render.py and compared pixel by pixel with an
independent expectation. Banners, type plates, keyword tags and the end-turn button are meant to stretch
horizontally; keep their height.

ENGINE NOTES (all UNTESTED - written from each engine's documentation, not run)
--------------------------------------------------------------------------------
Godot 4: copy godot4/cardframe_ui into your project root so the paths resolve as res://cardframe_ui/... .
  styles/<palette>/<name>.tres are StyleBoxTexture resources (region_rect on the sheet texture).
  themes/cardframe_ui_<palette>.tres styles Button (end-turn style), Panel / PanelContainer / TooltipPanel and adds
  type variations PanelDescBox, PanelArtWindow, PanelCardSlot, PanelDropZone, PanelTableGreen, ... .
  For single sprites use AtlasTexture with the atlas rects, or the PNGs in png/. Default Texture Filter = Nearest.
  Fan: Node2D per card, position = anchor + (x, y), rotation_degrees = rotation_deg, offset so the pivot
  (bottom centre) sits at the node origin.
Unity: import the 1x sheets, Texture Type Sprite (2D and UI), Filter Mode Point, Compression None, Sprite
  Mode Multiple, slice by the atlas rects; for 9-slice set Border (Unity order L, B, R, T). Fan: z rotation
  = -rotation_deg.
GameMaker: import single PNGs as sprites; Nine Slice with Left, Top, Right, Bottom from nine_slice.json
  (Repeat for tile axes). Texture interpolation off. Fan: image_angle = -rotation_deg.
LOVE: love/cardframe_ui.lua (load / draw / draw9 / card / fan). Draw to a 1x canvas, scale by an integer.
Phaser 3: this.load.atlas('cards', 'cardframe_ui_cards_slate_1x.png', 'atlas_hash_cards_1x.json') (one per
  sheet); this.add.nineslice(...) for 9-slice (Phaser order left, right, top, bottom); angle = rotation_deg;
  pixelArt: true.

9-SLICE TABLE (1x source pixels)
--------------------------------
sprite                      size  GameMaker L,T,R,B  Unity L,B,R,T    content L,T,R,B  mode
card_blank_s               32x44  2,2,2,2            2,2,2,2          3,3,3,3          stretch/stretch
card_blank_l               64x88  3,3,3,3            3,3,3,3          4,4,4,4          stretch/stretch
table_felt_green           24x24  7,7,7,7            7,7,7,7          8,8,8,8          stretch/stretch
At 4x multiply every number by 4 (or use data/nine_slice_4x.json).

LIMITS / GOOD TO KNOW
---------------------
- The only words baked into sprites are END TURN and JOKER; numbers appear only in gems, orbs and the
  digit sprites, rank letters only on the playing cards. Text in the previews uses the Lanternbit and
  Pocketpip pixel fonts (sold separately, not included).
- Card art, monsters, card names and rules text in the store images are placeholders made for the
  screenshots; they are not part of the pack.
- Engine files (Godot .tres / Theme, LOVE helper, Phaser / Unity / GameMaker notes) were generated and
  checked for consistency with the data, but never opened in those engines.
- Chips are generic game tokens; there are no currency symbols or values.
- Pixels are fully opaque or fully transparent (no soft alpha), no anti-aliasing. The disabled overlay
  darkens with a checker dither for that reason.
- Lite is a free subset in the default palette. The full pack has rarity frames, card types, gems, states, 3 backs, the composed 52 + 2 deck in 2 sizes, table pieces, chips, dice, 30 icons, animation strips and 3 palettes.

HOW IT WAS MADE
---------------
The sprites use pixel grids. A generator script builds the PNGs, sheets and data.

Related by coohell: Slatework UI Kit (https://coohell.itch.io/hudsmith-ui-kit), Pixel Font Bundle
(https://coohell.itch.io/pixel-font-bundle), Glyphbit Icons (https://coohell.itch.io/hudsmith-icon-font).

License: see LICENSE.txt (commercial use OK, no credit required, no redistribution).
