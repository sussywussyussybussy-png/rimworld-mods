# Round 89 of the perfect cesspit: the kelp cathedral at night. The bars of light are gone, and in the aisles the sea
# otters sleep as sea otters do, on their backs, wrapped in a frond so that they don't drift, paws over their eyes.
#   python art_kelpnight.py "<Textures>/OpenSeas/Cesspit/Features/KelpTrunk" "<staged Textures>/.../KelpTrunkOtter"
import sys, os
from PIL import Image, ImageDraw

SRC, DST = sys.argv[1], sys.argv[2]
K = (22, 18, 14, 255)
for i, v in enumerate('ABC'):
    base = Image.open(os.path.join(SRC, 'KelpTrunk' + v + '.png')).convert('RGBA')
    px = base.load()
    w, h = base.size
    for y in range(h):                                     # no light coming down: the kelp in the dark
        for x in range(w):
            r, g, b, a = px[x, y]
            if a > 0: px[x, y] = (int(r * 0.7), int(g * 0.7), int(b * 0.85), a)
    d = ImageDraw.Draw(base)
    oy = 112 + 16 * i                                       # each trunk's otter at its own height
    ox = 116
    def E(x0, y0, x1, y1, fill): d.ellipse((ox + x0, oy + y0, ox + x1, oy + y1), fill=fill)
    def P(pts, fill): d.polygon([(ox + x, oy + y) for x, y in pts], fill=fill)
    BR, BL, CR = (108, 78, 52, 255), (134, 102, 72, 255), (214, 202, 176, 255)
    P([(-40, -6), (-70, -4), (-72, 6), (-40, 9)], K); P([(-41, -3), (-67, -1), (-68, 4), (-41, 6)], (92, 66, 46, 255))   # the tail
    E(-46, -22, 50, 24, K); E(-42, -18, 46, 20, BR); E(-26, -11, 34, 13, BL)                                            # the body on its back
    P([(-6, -24), (8, -24), (16, 24), (2, 24)], K); P([(-3, -21), (6, -21), (13, 21), (4, 21)], (124, 108, 42, 255))     # the frond round it
    hx, hy = 62, 0
    E(hx - 24, hy - 23, hx + 24, hy + 23, K); E(hx - 20, hy - 19, hx + 20, hy + 19, CR)                                   # the head
    E(hx - 20, hy - 20, hx - 11, hy - 11, BR); E(hx - 20, hy + 11, hx - 11, hy + 20, BR)                                  # ears
    E(hx + 10, hy - 4, hx + 18, hy + 4, (34, 24, 20, 255))                                                                # the nose
    E(hx - 12, hy - 15, hx + 6, hy + 15, BR); E(hx - 9, hy - 12, hx + 3, hy + 12, BL)                                     # the paws, over its eyes
    for k in range(3):
        y = hy - 8 + k * 8
        d.line((ox + hx + 19, oy + y, ox + hx + 32, oy + y + (k - 1) * 3), fill=(236, 228, 210, 220), width=1)             # whiskers
    base.save(os.path.join(DST, 'KelpTrunkOtter' + v + '.png'))
print('ok')
