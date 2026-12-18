KEYCAP PROMPTS LITE - pixel input prompts (keyboard, mouse, generic gamepad)   version 1.0.1
Renamed from Hudsmith Prompts Lite in v1.0.1. Nothing else changed.
by coohell - part of the wookdev game-UI line

THIS IS THE FREE LITE SET
  22 prompts, normal state only, default palette (Slate & Gold), dark + light theme.
  The full Keycap Prompts pack has 151 prompts (87 keyboard, 8 mouse, 56 gamepad),
  a pressed frame and a 2-frame press strip for every prompt, and 3 palettes
  (Slate & Gold, Parchment, Pocket Green) in both themes.

WHAT IS INSIDE
  22 prompts: 11 keyboard, 2 mouse, 9 gamepad
  States    normal only
  Themes    dark  = dark keycaps with light legends
            light = light keycaps with dark legends
  Palettes  Slate & Gold
  = 44 frames per scale (22 prompts x 1 state x 2 themes x 1 palette)

SIZES
  Every prompt is 16 px tall. Widths used: 16, 32, 48 px.
    32 px: Enter
    48 px: Space
    16 px: everything else
  1x_16px is the original art. 2x_32px and 4x_64px are nearest-neighbour 2x and
  4x copies of the 16 px art (exact pixel doubling, no new detail).
  Every pixel is fully opaque or fully transparent; no anti-aliasing.

FOLDERS
  png/<palette>/<theme>/<1x_16px | 2x_32px | 4x_64px>/<keyboard | mouse | gamepad>/
      <name>.png            normal
  sheets/<palette>_<theme>/KeycapPrompts_Lite_<palette>_<theme>_<1|2|4>x.png
      .json          simple atlas: "frames" {name: {x, y, w, h}} in pixels of that image
      .phaser.json   the same rectangles in TexturePacker "JSON Hash" layout
  Sheets are 256 px wide at 1x with a 2 px transparent gap between frames and one
  block per category. Frame rectangles never overlap.
  prompts.json       every prompt: name, category, group, label, size, legend
  glyphbit_map.json  prompt -> matching Glyphbit Icons character and Private Use
                     Area code (match: exact / related, or null when the font has
                     no such icon), so icon-font prompts in text and sprite
                     prompts can share one naming table
  palettes.json      exact colours, the role table of each theme, index maps

PROMPT NAMES
 keyboard (11)
  key_w, key_a, key_s, key_d, key_up, key_down, key_left, key_right, key_space,
  key_enter, key_esc
 mouse (2)
  mouse_left, mouse_right
 gamepad (9)
  pad_a, pad_b, pad_x, pad_y, dpad, dpad_up, dpad_down, dpad_left, dpad_right

  Gamepad prompts are generic: neutral colours, no brand marks, no console names.
  Letter buttons (A B X Y) and shape buttons are separate sets, so you can show
  whichever your players expect.

PALETTES (exact sRGB)
  Slate & Gold   #14161c  #2a2f3a  #454c5c  #6b7488  #a8b0c0  #f0e8d2  #f0ba46
                 #b07a24  #d64c40  #8c2c28  #6cc070  #3a7a44  #60a8d8  #33608c
  Each palette is an index remap of the same pixels: layouts are identical across
  palettes and themes, so you can swap them at runtime by swapping the sheet.

GETTING SHARP PIXELS
  Use nearest-neighbour ("point") filtering, no mipmaps, integer scales and
  whole-pixel positions. At 1.5x or other fractional scales pixels become uneven.

ENGINE POINTERS (untested - written from each engine's documentation, not tried
in the engines)
  Godot 4     Project Settings > Rendering > Textures > Canvas Textures > Default
              Texture Filter = Nearest. Use a sheet with AtlasTexture regions from
              the .json, or add a _strip2.png to SpriteFrames with "Add Frames from
              Sprite Sheet" (2 x 1).
  Unity       Texture Type Sprite (2D and UI), Filter Mode Point, Compression None,
              Pixels Per Unit 16. Sprite Mode Multiple + Sprite Editor > Slice
              (Grid By Cell Size) for strips, or read the .json rectangles.
  GameMaker   Import <name>_strip2.png: the "_strip2" file-name suffix tells
              GameMaker to split it into 2 frames. Turn off texture interpolation.
  LOVE        love.graphics.setDefaultFilter("nearest", "nearest"); load the sheet
              and build love.graphics.newQuad() rectangles from the .json frames
              (needs a JSON library, e.g. json.lua).
  Phaser 3    this.load.atlas("prompts", "<sheet>.png", "<sheet>.phaser.json");
              set pixelArt: true in the game config.

LIMITS
  - Legends are Latin capitals, digits and ASCII punctuation from Pocketpip 3x5.
    Punctuation keys keep the font's small marks (the period is 1 px), placed on
    the baseline like a real keycap.
  - The engine pointers above are untested.

HOW IT WAS MADE
  The sprites use pixel grids. Keycap legends are stamped from the glyph
  bitmaps of coohell's Pocketpip font. One generator script renders every
  palette, theme, state and scale from the same grids, and a checker script
  verifies palette membership, opaque-or-transparent alpha, exact sizes,
  identical layouts across palettes, the sheet rectangles and the Glyphbit Icons
  code points.

LICENSE
  See LICENSE.txt: commercial use allowed, no attribution required, do not resell
  or redistribute the files themselves.

RELATED (sold separately, same family)
  Glyphbit Icons (169 icons as a font)                 https://coohell.itch.io/hudsmith-icon-font
  Lanternbit (5x7 UI text)                             https://coohell.itch.io/lanternbit-pixel-font
  Pocketpip (3x5 HUD text, used for the key legends)   https://coohell.itch.io/pocketpip-pixel-font
  Bannerstone (heavy titles)                           https://coohell.itch.io/bannerstone-pixel-font
