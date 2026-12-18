-- Cardframe UI - minimal LOVE (11.x) helper.  UNTESTED: written without running LOVE.
-- local cards = require("cardframe_ui")
-- cards.load("slate", "sheets/slate/")              -- palette + folder with the 1x sheets
-- cards.draw("play_s_heart_a", x, y)                -- any sprite at its own size
-- cards.draw9("tooltip", x, y, w, h)                -- any sprite with 9-slice margins
-- cards.card("l", "rare", "skill", 2, x, y)         -- ready card: template + cost gem
-- for i, p in ipairs(cards.fan("s", 5)) do ... end  -- hand-fan anchors (x, y, r in radians, pivot)
-- Draw at 1x into a small canvas and scale the canvas by an integer for crisp pixels.
local data = require("cardframe_ui_data")
local M = {images = {}, quads = {}}

function M.load(palette, folder)
  love.graphics.setDefaultFilter("nearest", "nearest")
  folder = folder or ""
  for sheet, _ in pairs(data.sheets) do
    M.images[sheet] = love.graphics.newImage(folder .. "cardframe_ui_" .. sheet .. "_" .. palette .. "_1x.png")
  end
  M.quads = {}
end

local function quad(sheet, x, y, w, h)
  local key = sheet .. ":" .. x .. "," .. y .. "," .. w .. "," .. h
  local q = M.quads[key]
  if not q then
    q = love.graphics.newQuad(x, y, w, h, M.images[sheet]:getDimensions())
    M.quads[key] = q
  end
  return q
end

function M.draw(name, x, y, r, ox, oy)
  local e = data.rects[name]
  love.graphics.draw(M.images[e[1]], quad(e[1], e[2], e[3], e[4], e[5]), x, y, r or 0, 1, 1, ox or 0, oy or 0)
end

-- 9-slice: corners 1:1; edges / centre stretched, or tiled where the data says "tile"
function M.draw9(name, x, y, w, h)
  local e, m = data.rects[name], data.nine[name]
  local sheet, sx, sy, sw, sh = e[1], e[2], e[3], e[4], e[5]
  local l, t, rr, b, tileh, tilev = m[1], m[2], m[3], m[4], m[5], m[6]
  local cw, ch = sw - l - rr, sh - t - b
  local tw, th = w - l - rr, h - t - b
  local cols = {{0, l, l}, {l, cw, tw}, {sw - rr, rr, rr}}
  local rows = {{0, t, t}, {t, ch, th}, {sh - b, b, b}}
  local img = M.images[sheet]
  local dy = y
  for ri, rw in ipairs(rows) do
    local dx = x
    for ci, cl in ipairs(cols) do
      if cl[2] > 0 and rw[2] > 0 and cl[3] > 0 and rw[3] > 0 then
        local tx = (ci == 2 and tileh) and cl[2] or cl[3]
        local ty = (ri == 2 and tilev) and rw[2] or rw[3]
        local yy = 0
        while yy < rw[3] do
          local hh = math.min(ty, rw[3] - yy)
          local xx = 0
          while xx < cl[3] do
            local ww = math.min(tx, cl[3] - xx)
            local srcw = (tx == cl[3]) and cl[2] or ww
            local srch = (ty == rw[3]) and rw[2] or hh
            love.graphics.draw(img, quad(sheet, sx + cl[1], sy + rw[1], srcw, srch), dx + xx, dy + yy, 0,
                               ww / srcw, hh / srch)
            xx = xx + ww
          end
          yy = yy + hh
        end
      end
      dx = dx + cl[3]
    end
    dy = dy + rw[3]
  end
end

-- a ready deckbuilder card: template + cost gem (cost = 0..9, "x" or nil for none)
function M.card(size, rarity, ctype, cost, x, y)
  M.draw("card_" .. rarity .. "_" .. ctype .. "_" .. size, x, y)
  if cost ~= nil then
    local g = data.layout[size].gem
    M.draw("gem_" .. size .. "_" .. tostring(cost), x + g[1], y + g[2])
  end
end

-- hand fan: list of {x, y, r (radians), ox, oy} for n cards; draw with M.draw(name, ax + p.x, ay + p.y, p.r, p.ox, p.oy)
function M.fan(size, n)
  local out = {}
  local f = data.fan[size]
  for i, c in ipairs(f.hands[n]) do
    out[i] = {x = c[1], y = c[2], r = math.rad(c[3]), ox = f.pivot[1], oy = f.pivot[2]}
  end
  return out
end

return M
