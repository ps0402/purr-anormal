-- Gravelight Halloween UI - minimal LOVE (11.x) helper.  UNTESTED: written without running LOVE.
-- local ui = require("gravelight_halloween_ui")             -- this file
-- ui.load("gravelight_halloween_ui_pumpkin_1x.png")         -- the 1x sheet of the palette you want
-- ui.draw9("panel_tombstone", x, y, w, h)              -- any sprite that has margins
-- ui.draw("icon_jack_grin", x, y)                      -- any sprite at its own size
-- ui.anim("candle_flicker", t)                         -- frame name of an animation at time t (seconds)
-- Draw at 1x into a small canvas and scale the canvas by an integer for crisp pixels.
local data = require("gravelight_halloween_ui_data")
local M = {quads = {}}

function M.load(path)
  love.graphics.setDefaultFilter("nearest", "nearest")
  M.image = love.graphics.newImage(path)
  M.quads = {}
end

local function quad(x, y, w, h)
  local key = x .. "," .. y .. "," .. w .. "," .. h
  local q = M.quads[key]
  if not q then
    q = love.graphics.newQuad(x, y, w, h, M.image:getDimensions())
    M.quads[key] = q
  end
  return q
end

function M.draw(name, x, y)
  local r = data.rects[name]
  love.graphics.draw(M.image, quad(r[1], r[2], r[3], r[4]), x, y)
end

-- 9-slice: corners 1:1, edges and centre stretched (every edge/centre slice in this pack is
-- uniform along its stretch axis, so scaling a slice is exact at any size)
function M.draw9(name, x, y, w, h)
  local r, m = data.rects[name], data.nine[name]
  local sx, sy, sw, sh = r[1], r[2], r[3], r[4]
  local l, t, rr, b = m[1], m[2], m[3], m[4]
  local cw, ch = sw - l - rr, sh - t - b
  local tw, th = w - l - rr, h - t - b
  local cols = {{0, l, l}, {l, cw, tw}, {sw - rr, rr, rr}}
  local rows = {{0, t, t}, {t, ch, th}, {sh - b, b, b}}
  local dy = y
  for _, rw in ipairs(rows) do
    local dx = x
    for _, cl in ipairs(cols) do
      if cl[2] > 0 and rw[2] > 0 and cl[3] > 0 and rw[3] > 0 then
        love.graphics.draw(M.image, quad(sx + cl[1], sy + rw[1], cl[2], rw[2]), dx, dy, 0,
                           cl[3] / cl[2], rw[3] / rw[2])
      end
      dx = dx + cl[3]
    end
    dy = dy + rw[3]
  end
end

function M.anim(name, t)
  local a = data.anims[name]
  local i = math.floor(t * a.fps) % #a.frames + 1
  return a.frames[i]
end

return M
