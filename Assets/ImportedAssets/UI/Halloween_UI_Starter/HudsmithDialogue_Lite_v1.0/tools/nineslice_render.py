"""Hudsmith Dialogue - reference 9-slice renderer (Python 3 + Pillow + numpy).

Render one sprite of the kit at any size, exactly the way the pack was verified:

  python nineslice_render.py <sheet.png> <nine_slice.json> <sprite_name> <width> <height> <out.png> [--scale N]

  sheet.png        e.g. sheets/slate/hudsmith_dialogue_slate_1x.png
  nine_slice.json  data/nine_slice.json (use the 1x sheet with it)
  width height     target size in 1x pixels
  --scale N        enlarge the result by an integer (nearest neighbour) for viewing

Corners are copied 1:1; edges and centre are stretched (nearest neighbour sampled at pixel
centres) or tiled from the inner edge (last tile cropped), per axis, as nine_slice.json says.
Stretch slices in this pack are uniform along their axis, so stretching is pixel-perfect at any
size; tile sprites (patterned edges) are exact at their size rule (margins + whole tiles).
"""
import json
import sys

import numpy as np
from PIL import Image


def axis_map(n_src, m0, m1, n_out, mode="stretch"):
    mid_src = n_src - m0 - m1
    mid_out = n_out - m0 - m1
    if mid_src <= 0:
        raise ValueError("source has no centre slice")
    if mid_out < 0:
        raise ValueError("target smaller than the fixed margins (%d < %d)" % (n_out, m0 + m1))
    idx = np.empty(n_out, np.int64)
    idx[:m0] = np.arange(m0)
    k = np.arange(mid_out)
    if mode == "tile":
        idx[m0:m0 + mid_out] = m0 + (k % mid_src)
    else:
        idx[m0:m0 + mid_out] = m0 + np.minimum(((k + 0.5) * mid_src / max(mid_out, 1)).astype(np.int64), mid_src - 1)
    idx[m0 + mid_out:] = n_src - m1 + np.arange(m1)
    return idx


def render(src, margins, out_w, out_h, h_mode="stretch", v_mode="stretch"):
    src = np.asarray(src)
    l, t, r, b = margins
    h, w = src.shape[:2]
    return src[axis_map(h, t, b, out_h, v_mode)][:, axis_map(w, l, r, out_w, h_mode)]


def main(argv):
    if len(argv) < 7:
        print(__doc__)
        return 1
    sheet, data, name, w, h, out = argv[1:7]
    scale = 1
    if "--scale" in argv:
        scale = int(argv[argv.index("--scale") + 1])
    d = json.load(open(data))["sprites"][name]
    x, y, sw, sh = d["rect"]
    img = np.array(Image.open(sheet).convert("RGBA"))[y:y + sh, x:x + sw]
    m = d["margins"]
    res = render(img, (m["left"], m["top"], m["right"], m["bottom"]), int(w), int(h),
                 d["stretch"]["horizontal"], d["stretch"]["vertical"])
    if scale > 1:
        res = res.repeat(scale, 0).repeat(scale, 1)
    Image.fromarray(res, "RGBA").save(out)
    print("wrote", out, res.shape[1], "x", res.shape[0])
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
