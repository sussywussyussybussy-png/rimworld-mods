# Round 91 of the perfect cesspit: the aurora shelf at night. The crystals flare as the sky in the far north does at
# its strongest: the green brighter, and at their tips the fringe a real aurora has at its edges, violet and red.
#   python art_auroranight.py "<Textures>/OpenSeas/Cesspit/Features/AuroraCrystal" "<staged Textures>/.../AuroraCrystalFlare"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

SRC, DST = sys.argv[1], sys.argv[2]
for v in 'ABC':
    base = Image.open(os.path.join(SRC, 'AuroraCrystal' + v + '.png')).convert('RGBA')
    px = base.load()
    w, h = base.size
    solid = [(x, y) for y in range(h) for x in range(w) if px[x, y][3] > 200]
    top = min(y for x, y in solid); bot = max(y for x, y in solid)
    core = Image.new('RGBA', base.size, (0, 0, 0, 0))
    cp = core.load()
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a > 200:
                t = (bot - y) / max(1.0, float(bot - top))               # 0 at the foot, 1 at the tip
                if t < 0.5:   c = (int(r * 0.6 + 140 * 0.4), min(255, g + 30), int(b * 0.7 + 200 * 0.3))     # the green, brighter
                elif t < 0.8: k = (t - 0.5) / 0.3; c = (int(110 + 120 * k), int(255 - 150 * k), int(190 + 50 * k))   # into violet
                else:         k = (t - 0.8) / 0.2; c = (int(230 + 25 * k), int(105 - 40 * k), int(240 - 90 * k))     # the red fringe
                px[x, y] = c + (a,); cp[x, y] = c + (255,)
            elif a > 0:
                px[x, y] = (r, g, b, 0)                                  # the day art's own soft glow, redone below
    halo = core.filter(ImageFilter.GaussianBlur(10))
    hp = halo.load()
    for y in range(h):
        for x in range(w):
            r, g, b, a = hp[x, y]
            hp[x, y] = (r, g, b, min(220, int(a * 2.2)))
    out = Image.new('RGBA', base.size, (0, 0, 0, 0))
    out.alpha_composite(halo)
    out.alpha_composite(base)
    out.save(os.path.join(DST, 'AuroraCrystalFlare' + v + '.png'))
print('ok')
