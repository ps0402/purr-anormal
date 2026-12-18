-- Hudsmith Dialogue - tiny typewriter example for LOVE 11.x.  UNTESTED: written without running LOVE.
-- Copy hudsmith_dialogue.lua, hudsmith_dialogue_data.lua and sheets/slate/hudsmith_dialogue_slate_1x.png
-- next to this main.lua. Put Lanternbit-Regular.ttf here too if you have it (falls back to LOVE's font).
-- Space / Enter / click: finish the line, then go to the next one.
local ui = require("hudsmith_dialogue")
local W, H, SCALE = 320, 180, 4
local canvas, font, tw, line, clock
local script = {
  {"Mira", "The bridge key is gone. Someone took it in the night."},
  {"Mira", "Find the bog king before the tide turns."},
  {"Oak", "Then we leave at dawn."},
}

function love.load()
  love.window.setMode(W * SCALE, H * SCALE)
  ui.load("hudsmith_dialogue_slate_1x.png")
  canvas = love.graphics.newCanvas(W, H)
  local ok, f = pcall(love.graphics.newFont, "Lanternbit-Regular.ttf", 10)
  font = ok and f or love.graphics.newFont(10)
  font:setFilter("nearest", "nearest")
  line, clock = 1, 0
  tw = ui.typewriter(script[line][2], 40)
end

function love.update(dt)
  clock = clock + dt
  tw:update(dt)
end

local function advance()
  if not tw:done() then tw:skip() return end
  line = line % #script + 1
  tw = ui.typewriter(script[line][2], 40)
end

function love.keypressed(k) if k == "space" or k == "return" then advance() end end
function love.mousepressed() advance() end

function love.draw()
  love.graphics.setCanvas(canvas)
  love.graphics.clear(0.16, 0.18, 0.23)
  love.graphics.setFont(font)
  local bx, by, bw, bh = 8, 120, 304, 52
  ui.draw9("box_classic", bx, by, bw, bh)
  ui.draw9("plate_left_red", bx + 4, by - 9, 56, 15)
  love.graphics.setColor(0.94, 0.91, 0.82)
  love.graphics.print(script[line][1], bx + 14, by - 9 + 3)   -- plates: label line top = 3 (ui_data)
  local ox, oy = ui.text_origin("box_classic", "lanternbit")
  love.graphics.printf(tw:visible(), bx + ox, by + oy, bw - ox * 2)
  love.graphics.setColor(1, 1, 1)
  if tw:done() then ui.draw(ui.anim("caret_next", clock), bx + bw - 15, by + bh - 13) end
  love.graphics.setCanvas()
  love.graphics.draw(canvas, 0, 0, 0, SCALE, SCALE)
end
