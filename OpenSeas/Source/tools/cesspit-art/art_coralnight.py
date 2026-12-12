# Round 88 of the perfect cesspit: the reef at night. Coral feeds in the dark: the polyps that were shut knobs by day
# open, every tip a little crown of tentacles held out into the current, and they fluoresce, the pink coral's green,
# the orange coral's blue, the violet's yellow-green, so the reef glows in specks.
#   python art_coralnight.py "<Textures>/OpenSeas/Cesspit/Features/CoralHead" "<staged Textures>/.../CoralHeadOpen"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

SRC, DST = sys.argv[1], sys.argv[2]
glowcol = {'A': (120, 255, 170), 'B': (110, 210, 255), 'C': (220, 255, 120)}
for v in 'ABC':
    random.seed(88 + ord(v))
    base = Image.open(os.path.join(SRC, 'CoralHead' + v + '.png')).convert('RGBA')
    w, h = base.size
    px = base.load()
    tips = []
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a < 200: continue
            mx, mn = max(r, g, b), min(r, g, b)
            if mx > 215 and mx - mn < 70: tips.append((x, y))           # the pale knobs: the polyps, shut by day
            elif mx > 60:                                                  # the coral itself, dimmer at night
                px[x, y] = (int(r * 0.72), int(g * 0.72), int(b * 0.8), a)
    # the knobs, clustered: one crown per knob
    crowns = []
    for (x, y) in tips:
        if all((x - cx) ** 2 + (y - cy) ** 2 > 36 for cx, cy in crowns): crowns.append((x, y))
    gc = glowcol[v]
    poly = Image.new('RGBA', base.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(poly)
    for (x, y) in crowns:
        d.ellipse((x - 3, y - 3, x + 3, y + 3), fill=gc + (255,))
        n = 8
        a0 = random.uniform(0, math.pi)
        for k in range(n):
            a = a0 + k * 2 * math.pi / n
            L = random.uniform(5, 8)
            d.line((x, y, x + math.cos(a) * L, y + math.sin(a) * L), fill=gc + (235,), width=1)
            d.ellipse((x + math.cos(a) * L - 1, y + math.sin(a) * L - 1, x + math.cos(a) * L + 1, y + math.sin(a) * L + 1), fill=(255, 255, 240, 255))
    halo = poly.filter(ImageFilter.GaussianBlur(6))
    hp = halo.load()
    for y in range(h):
        for x in range(w):
            r, g, b, a = hp[x, y]
            hp[x, y] = (r, g, b, min(255, int(a * 1.6)))
    out = Image.new('RGBA', base.size, (0, 0, 0, 0))
    out.alpha_composite(halo)
    out.alpha_composite(base)
    out.alpha_composite(poly)
    out.save(os.path.join(DST, 'CoralHeadOpen' + v + '.png'))
    print(v, len(tips), len(crowns))
