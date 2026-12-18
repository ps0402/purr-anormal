TRICK-OR-TREAT TOWN - COSTUME CHARACTERS
========================================

4 playable characters in costume and 10 monster neighbors, 16x24 frames,
top-down 3/4 view. Same world as Cozy Town / Cozy Farm: same palette,
same 1 px brown outline, light from the top left.

Files
-----
characters/1x, 2x, 4x/
  player-witch / vampire / wizard / pirate .png   playable (96 x 768 px at 1x)
  neighbor-ghost / mummy / skeleton / cat / bat / pumpkin /
    scarecrow / astronaut / knight / devil .png   neighbors (96 x 192 px at 1x)
  all-costumes.png                                 every character, front idle (preview)
characters/characters.json                         layout (rows, frames, fps, loop)
godot/characters/*.tres                            Godot 4 SpriteFrames (AnimatedSprite2D),
                                                   animations named <animation>_<direction>

Frame
-----
Every frame is 16 x 24 px. The feet rest on pixel row 21 (0 at the top), so a
16x16 tile grid lines up when the frame is drawn 21 px above the feet position.
Left is the mirror of right, with the shading redrawn so light still comes from
the left. Cast shadows are not baked in; draw a soft ellipse under the feet.

Row order (both sheets)
-----------------------
Each animation takes 4 rows, always: down, left, right, up. Frames run left to
right; unused cells are transparent.

Players (32 rows x 6 columns):
  row  0- 3  idle    4 frames   4 fps  loop   (breathing; blinks on frame 2)
  row  4- 7  walk    6 frames  10 fps  loop
  row  8-11  run     6 frames  14 fps  loop
  row 12-15  carry   6 frames  10 fps  loop   (walking with a pumpkin candy pail)
  row 16-19  sit     4 frames   4 fps  loop
  row 20-23  wave    6 frames   8 fps  once
  row 24-27  eat     6 frames   6 fps  once
  row 28-31  water   6 frames   8 fps  loop

Neighbors (8 rows x 6 columns):
  row  0- 3  idle    4 frames   4 fps  loop
  row  4- 7  walk    6 frames  10 fps  loop

Pixel position of a frame: x = column * 16, y = row * 24 (at 1x).

Characters
----------
  player-witch         witch costume, purple robe and pointy hat
  player-vampire       vampire, black suit, red-lined high-collar cape
  player-wizard        wizard, blue-purple robe, starry hat
  player-pirate        pirate, coat, tricorn hat and sash
  neighbor-ghost       ghost costume (child)
  neighbor-mummy       mummy, bandage wraps
  neighbor-skeleton    skeleton suit, painted bones
  neighbor-cat         black cat costume (child)
  neighbor-bat         bat costume, webbed wings
  neighbor-pumpkin     pumpkin costume (child)
  neighbor-scarecrow   scarecrow, burlap sack and straw
  neighbor-astronaut   astronaut suit, bubble helmet
  neighbor-knight      knight, steel armor and helm
  neighbor-devil       little devil, horns and tail (child)

License
-------
See LICENSE.txt in the pack.  Art by Spaceyyy.
