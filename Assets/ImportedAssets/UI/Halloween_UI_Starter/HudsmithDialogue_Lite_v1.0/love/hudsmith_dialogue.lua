-- Hudsmith Dialogue - minimal LOVE (11.x) helper.  UNTESTED: written without running LOVE.
-- local ui = require("hudsmith_dialogue")            -- this file
-- ui.load("hudsmith_dialogue_slate_1x.png")          -- the 1x sheet of the palette you want
-- ui.draw9("box_classic", x, y, w, h)                -- any sprite with 9-slice data (stretch or tile)
-- ui.draw("emote_heart", x, y)                       -- any sprite at its own size
-- ui.draw(ui.anim("caret_next", t), x, y)            -- frame name of an animation at time t (seconds)
-- local tw = ui.typewriter("Hello there.", 40)       -- 40 characters per second; tw:update(dt),
--                                                    -- tw:visible(), tw:done(), tw:skip()
-- ui.text_origin("box_classic", "lanternbit")        -- x, y of the first line inside a box, pitch
-- Draw at 1x into a small canvas and scale the canvas by an integer for crisp pixels.
local utf8 = require("utf8")
local data = require("hudsmith_dialogue_data")
local M = {quads = {}, data = data}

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

-- spans along one axis: {source offset, source length, target offset, target length}
local function spans(src, m0, m1, out, mode)
  local mid_s, mid_o = src - m0 - m1, out - m0 - m1
  local t = {}
  if m0 > 0 then t[#t + 1] = {0, m0, 0, m0} end
  if mid_o > 0 then
    if mode == "tile" then          -- repeat from the inner edge, last tile cropped
      local o = 0
      while o < mid_o do
        local n = math.min(mid_s, mid_o - o)
        t[#t + 1] = {m0, n, m0 + o, n}
        o = o + n
      end
    else                            -- stretch: every stretched slice in this pack is uniform
      t[#t + 1] = {m0, mid_s, m0, mid_o}
    end
  end
  if m1 > 0 then t[#t + 1] = {src - m1, m1, out - m1, m1} end
  return t
end

function M.draw9(name, x, y, w, h)
  local r, n = data.rects[name], data.nine[name]
  local cols = spans(r[3], n[1], n[3], w, n[5])
  local rows = spans(r[4], n[2], n[4], h, n[6])
  for _, rw in ipairs(rows) do
    for _, cl in ipairs(cols) do
      love.graphics.draw(M.image, quad(r[1] + cl[1], r[2] + rw[1], cl[2], rw[2]), x + cl[3], y + rw[3], 0,
                         cl[4] / cl[2], rw[4] / rw[2])
    end
  end
end

function M.anim(name, t)
  local a = data.anims[name]
  local k = math.floor(t * a.fps) % #a.frames
  return a.frames[k + 1]
end

function M.text_origin(box, font)
  local o = data.text[box][font]
  return o[1], o[2], o[3]
end

function M.typewriter(text, cps)
  local tw = {text = text, cps = cps or 40, t = 0, n = 0, total = utf8.len(text)}
  function tw:update(dt)
    if self.n < self.total then
      self.t = self.t + dt
      self.n = math.min(self.total, math.floor(self.t * self.cps))
    end
  end
  function tw:visible()
    if self.n >= self.total then return self.text end
    return string.sub(self.text, 1, utf8.offset(self.text, self.n + 1) - 1)
  end
  function tw:done() return self.n >= self.total end
  function tw:skip() self.n = self.total end
  return tw
end

return M
