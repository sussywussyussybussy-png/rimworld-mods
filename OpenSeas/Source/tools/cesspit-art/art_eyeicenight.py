# Round 93 of the perfect cesspit: the open eye and the ice grotto at night.
#  - LashWet: the eye does not close at night. But it waters: the lashes beaded with tears, glistening.
#  - IcePillarDark: no light comes through the ice at night, and in the dark you can see what is frozen in the pillars
#    by its own light: lanternfish, caught in the ice with their photophores still lit.
#   python art_eyeicenight.py "<Textures>/OpenSeas/Cesspit/Features" "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw, ImageFilter

SRC, DST = sys.argv[1], sys.argv[2]
for i, v in enumerate('ABC'):
    random.seed(93 + i)
    # the lashes, beaded with tears
    base = Image.open(os.path.join(SRC, 'Lash', 'Lash' + v + '.png')).convert('RGBA')
    p = base.load(); w, h = base.size
    dark = [(x, y) for y in range(h) for x in range(w) if p[x, y][3] > 200 and max(p[x, y][:3]) < 80]
    d = ImageDraw.Draw(base)
    picks = []
    for k in range(40):
        x, y = random.choice(dark)
        if all((x - a) ** 2 + (y - b) ** 2 > 90 for a, b in picks): picks.append((x, y))
        if len(picks) >= 9: break
    for (x, y) in picks:                                          # a tear hanging under the lash
        d.ellipse((x - 3, y + 1, x + 3, y + 8), fill=(170, 210, 230, 220))
        d.polygon([(x - 2, y + 3), (x, y - 1), (x + 2, y + 3)], fill=(170, 210, 230, 220))
        d.point((x - 1, y + 3), fill=(255, 255, 255, 255)); d.point((x - 1, y + 4), fill=(255, 255, 255, 255))
    base.save(os.path.join(DST, 'LashWet', 'LashWet' + v + '.png'))
    # the ice in the dark, and the lanternfish in it
    base = Image.open(os.path.join(SRC, 'IcePillar', 'IcePillar' + v + '.png')).convert('RGBA')
    p = base.load(); w, h = base.size
    body = []
    for y in range(h):
        for x in range(w):
            r, g, b, a = p[x, y]
            if a < 100: continue
            if r > 225 and g > 225: p[x, y] = (120, 150, 175, a)                     # the streaks of light in it, dim
            else: p[x, y] = (int(r * 0.24), int(g * 0.32), int(b * 0.46), a); body.append((x, y))
    xs = [x for x, y in body]; ys = [y for x, y in body]
    cx, top, bot = (min(xs) + max(xs)) // 2, min(ys), max(ys)
    glow = Image.new('RGBA', base.size, (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    fishl = Image.new('RGBA', base.size, (0, 0, 0, 0)); d = ImageDraw.Draw(fishl)
    for k in range(2):
        fx = cx + random.randint(-12, 12); fy = top + (bot - top) * (0.3 + 0.35 * k) + random.randint(-6, 6)
        s = 1 if random.random() < 0.5 else -1
        d.ellipse((fx - 9, fy - 4, fx + 9, fy + 4), fill=(26, 34, 48, 255))                     # the fish, dark in the ice
        d.polygon([(fx - 9 * s, fy), (fx - 15 * s, fy - 5), (fx - 15 * s, fy + 5)], fill=(26, 34, 48, 255))
        d.ellipse((fx + 4 * s - 2, fy - 2, fx + 4 * s + 2, fy + 2), fill=(200, 230, 255, 255))   # its eye
        for t in range(5):                                                                     # the photophores, a row of lights
            px_ = fx + s * (5 - 3 * t); py_ = fy + 3
            d.point((px_, py_), fill=(160, 240, 255, 255)); g.ellipse((px_ - 3, py_ - 3, px_ + 3, py_ + 3), fill=(120, 220, 255, 255))
    halo = glow.filter(ImageFilter.GaussianBlur(4))
    hp = halo.load()
    for y in range(h):
        for x in range(w):
            r, g_, b, a = hp[x, y]
            hp[x, y] = (r, g_, b, min(230, a * 3))
    out = Image.new('RGBA', base.size, (0, 0, 0, 0))
    out.alpha_composite(base); out.alpha_composite(halo); out.alpha_composite(fishl)
    out.save(os.path.join(DST, 'IcePillarDark', 'IcePillarDark' + v + '.png'))
print('ok')
