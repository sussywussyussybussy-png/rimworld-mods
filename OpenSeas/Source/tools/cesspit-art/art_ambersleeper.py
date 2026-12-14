# The Amber Sleeper (PitLeviathans.cs, AmberSleeper), the amber trench's leviathan, and what it leaves.
#   Fish_Pit_AmberSleeper  a lobe-finned fish as long as a ship, from the first seas: a deep blue body blotched white,
#                          scales like enamel plates, fleshy lobed fins, a three-lobed tail with a tassel, a heavy head
#                          with a pale eye; crusted along the back and tail with old amber, glossy and see-through, with
#                          bubbles caught in it and drips hanging off
#   FishAnimal/Fish_Pit_AmberSleeper_{east,north,south}.png 224x224   Cesspit/Fish/Fish_Pit_AmberSleeper.png 128x128
#   Cesspit/PitLivingAmber.png 128x128: a barrel-sized lump of honey-gold amber on a plinth of trench stone, with a frond,
#                          a shell, bubbles and something small with legs caught in it
#   python art_ambersleeper.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (10, 12, 18, 255)
BLUE, BLUE2, BLUE3, BELLY = (44, 74, 128, 255), (28, 48, 90, 255), (70, 104, 160, 255), (120, 140, 170, 255)
BLOTCH = (226, 232, 236)
AMB, AMB2, AMB3 = (232, 150, 40), (250, 196, 90), (170, 90, 20)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(w=W): return Image.new('RGBA', (w * S, w * S), (0, 0, 0, 0))


def outlined(im, w=1.6):
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(a.filter(ImageFilter.MaxFilter(k)))
    out.alpha_composite(im)
    return out


def fit(im, pad=5):
    x0, y0, x1, y1 = im.getbbox()
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop((x0, y0, x1, y1)), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def mask_of(pts, w=W):
    m = Image.new('L', (w * S, w * S), 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m


def within(im, layer, mask=None):
    a = im.split()[3] if mask is None else ImageChops.multiply(mask, im.split()[3])
    layer.putalpha(ImageChops.multiply(layer.split()[3], a))
    im.alpha_composite(layer)


def curve(p0, p1, p2, n=24):
    return [((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1])
            for t in [i / n for i in range(n + 1)]]


def lobed_fin(d, root, tip, stalk_w, fan_w, col, ray):
    # a coelacanth's fin: a fleshy scaled stalk, then a fan of rays
    ax, ay = root; bx, by = tip
    a = math.atan2(by - ay, bx - ax); nx, ny = -math.sin(a), math.cos(a)
    L = math.hypot(bx - ax, by - ay)
    s1, s2 = [], []
    for k in range(25):
        t = k / 24
        half = (stalk_w * (1 - t) + fan_w * t * math.sin(math.pi * min(1.0, t * 1.1)) ** 0.6) / 2 if t > 0.45 else stalk_w * (1 - 0.3 * t) / 2
        x, y = ax + math.cos(a) * L * t, ay + math.sin(a) * L * t
        s1.append((x + nx * half, y + ny * half)); s2.append((x - nx * half, y - ny * half))
    d.polygon(sc(s1 + [(bx + math.cos(a) * 2, by + math.sin(a) * 2)] + s2[::-1]), fill=col, outline=OL)
    for k in range(-3, 4):
        x0, y0 = ax + math.cos(a) * L * 0.5, ay + math.sin(a) * L * 0.5
        d.line(sc([(x0 + nx * k * 0.6, y0 + ny * k * 0.6), (bx + nx * k * fan_w * 0.12, by + ny * k * fan_w * 0.12)]), fill=ray, width=int(0.7 * S))
    for k in range(4):
        t = 0.1 + k * 0.1
        x, y = ax + math.cos(a) * L * t, ay + math.sin(a) * L * t
        d.arc(sc([(x - stalk_w * 0.4, y - stalk_w * 0.4), (x + stalk_w * 0.4, y + stalk_w * 0.4)]), 0, 180, fill=(0, 0, 0, 90), width=int(0.6 * S))


def blotches(im, body, rnd, n, box):
    lay = new(); d = ImageDraw.Draw(lay)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        r = rnd.uniform(2.0, 5.5)
        pts = [(x + r * math.cos(a) * rnd.uniform(0.6, 1.2), y + r * 0.8 * math.sin(a) * rnd.uniform(0.6, 1.2)) for a in [2 * math.pi * k / 9 for k in range(9)]]
        d.polygon(sc(pts), fill=BLOTCH + (200,))
    within(im, lay, mask_of(body))


def scales(im, body, box, step=7):
    lay = new(); d = ImageDraw.Draw(lay)
    for row, y in enumerate(range(int(box[1]), int(box[3]), step)):
        for x in range(int(box[0]) + (row % 2) * step // 2, int(box[2]), step):
            d.arc(sc([(x - step * 0.6, y - step * 0.5), (x + step * 0.6, y + step * 0.7)]), 200, 340, fill=(0, 0, 0, 80), width=int(0.7 * S))
            d.point(sc([(x, y - 1)]), fill=(200, 220, 240, 120))
    within(im, lay, mask_of(body))


def amber(im, pts, rnd, bubbles=6, drips=()):
    # a glossy crust of old resin laid over the drawing: see-through gold with rounded edges, brighter at the heart,
    # bubbles caught in it, a shine along the top, drips hanging off
    m = mask_of(pts).filter(ImageFilter.GaussianBlur(2.5 * S)).point(lambda v: 255 if v > 110 else 0)
    md = ImageDraw.Draw(m)
    for (x, y, l) in drips:
        md.line(sc([(x, y - 2), (x, y + l)]), fill=255, width=int(2.4 * S))
        md.ellipse(sc([(x - 2, y + l - 1.5), (x + 2, y + l + 2.5)]), fill=255)
    lay = Image.new('RGBA', m.size, AMB + (0,))
    lay.putalpha(m.point(lambda v: v * 170 // 255))
    cx = sum(p[0] for p in pts) / len(pts); cy = sum(p[1] for p in pts) / len(pts)
    inner = new(); ImageDraw.Draw(inner).polygon(sc([(cx + (x - cx) * 0.6, cy + (y - cy) * 0.5 - 1.5) for (x, y) in pts]), fill=AMB2 + (150,))
    inner = inner.filter(ImageFilter.GaussianBlur(3 * S))
    lay.alpha_composite(inner)
    d3 = ImageDraw.Draw(lay)
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    for _ in range(bubbles):
        bx, by = rnd.uniform(min(xs) + 3, max(xs) - 3), rnd.uniform(min(ys) + 3, max(ys) - 3)
        r = rnd.uniform(0.8, 1.6)
        d3.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), outline=(255, 236, 180, 230), width=int(0.6 * S))
    edge = m.filter(ImageFilter.MaxFilter(5)).point(lambda v: v)
    rim = Image.new('RGBA', m.size, AMB3 + (0,))
    rim.putalpha(ImageChops.subtract(edge, m.filter(ImageFilter.MinFilter(5))).point(lambda v: v * 230 // 255))
    lay.putalpha(ImageChops.multiply(lay.split()[3], m))
    lay.alpha_composite(rim)
    sh = new(); ImageDraw.Draw(sh).line(sc(curve((min(xs) + 3, cy), (cx, min(ys) + 2), (max(xs) - 4, cy - 2), 12)), fill=(255, 248, 215, 170), width=int(1.2 * S))
    sh = sh.filter(ImageFilter.GaussianBlur(0.7 * S))
    sh.putalpha(ImageChops.multiply(sh.split()[3], m))
    lay.alpha_composite(sh)
    im.alpha_composite(lay)


def side():
    rnd = random.Random(31)
    im = new(); d = ImageDraw.Draw(im)
    # far fins
    lobed_fin(d, (120, 140), (104, 168), 8, 18, BLUE2, (20, 34, 66, 255))
    lobed_fin(d, (150, 128), (136, 156), 8, 18, BLUE2, (20, 34, 66, 255))
    # the body: deep, heavy-headed, tapering to the tail stalk
    top = curve((30, 112), (60, 64), (150, 70), 30) + curve((150, 70), (196, 72), (212, 100), 16)[1:]
    bot = curve((212, 100), (206, 132), (170, 146), 16) + curve((170, 146), (90, 158), (30, 118), 30)[1:]
    body = top + bot
    # the tail: three lobes, the middle one a tassel
    d.polygon(sc([(36, 108), (6, 74), (2, 84), (14, 112), (2, 140), (6, 150), (36, 120)]), fill=BLUE)
    d.polygon(sc([(30, 112), (-2 + 6, 110), (4, 114), (30, 118)]), fill=BLUE2)
    d.polygon(sc(body), fill=BLUE)
    lay = new(); ImageDraw.Draw(lay).polygon(sc(curve((40, 130), (120, 170), (206, 120), 30) + [(206, 160), (40, 160)]), fill=BELLY[:3] + (160,))
    within(im, lay, mask_of(body))
    lay = new(); ImageDraw.Draw(lay).polygon(sc(curve((30, 96), (110, 60), (206, 86), 30) + [(206, 40), (30, 40)]), fill=BLUE2[:3] + (170,))
    lay = lay.filter(ImageFilter.GaussianBlur(4 * S))
    within(im, lay, mask_of(body))
    scales(im, body, (36, 66, 178, 156))
    blotches(im, body, rnd, 34, (36, 70, 180, 150))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    # gill cover and the big head
    d.line(sc(curve((174, 76), (164, 106), (178, 140), 16)), fill=OL, width=int(1.2 * S))
    d.line(sc(curve((180, 80), (172, 106), (184, 136), 16)), fill=(90, 120, 170, 255), width=int(0.9 * S))
    d.line(sc(curve((212, 104), (198, 112), (184, 112), 10)), fill=OL, width=int(1.2 * S))
    d.ellipse(sc([(186, 84), (200, 98)]), fill=OL)
    d.ellipse(sc([(187.5, 85.5), (198.5, 96.5)]), fill=(200, 220, 150, 255))
    d.ellipse(sc([(190, 88), (196, 94)]), fill=(20, 30, 20, 255))
    d.ellipse(sc([(190, 87), (192.5, 89.5)]), fill=(255, 255, 255, 230))
    # the fins: first dorsal a spiny fan, then the lobed second dorsal, anal, near pelvic and pectoral
    d.polygon(sc([(110, 70), (100, 44), (112, 40), (128, 48), (132, 68)]), fill=BLUE2, outline=OL)
    for k in range(4):
        d.line(sc([(112 + k * 5, 68), (104 + k * 6, 44)]), fill=(20, 34, 66, 255), width=int(0.8 * S))
    lobed_fin(d, (66, 80), (50, 58), 8, 16, BLUE, (20, 34, 66, 255))
    lobed_fin(d, (66, 138), (50, 160), 8, 16, BLUE, (20, 34, 66, 255))
    lobed_fin(d, (124, 146), (112, 172), 9, 20, BLUE, (20, 34, 66, 255))
    lobed_fin(d, (164, 124), (150, 152), 9, 20, BLUE3, (20, 34, 66, 255))
    out = outlined(im, 1.4)
    # the amber still crusting it: along the back, over the tail, a patch on the flank
    amber(out, [(36, 102), (52, 80), (78, 66), (100, 66), (98, 80), (72, 88), (50, 104)], rnd, 7, ((54, 98, 6), (70, 88, 5)))
    amber(out, [(4, 78), (16, 80), (34, 106), (34, 122), (14, 146), (4, 146), (10, 126), (16, 112)], rnd, 4, ((14, 146, 7),))
    amber(out, [(134, 70), (160, 70), (170, 80), (152, 88), (136, 84)], rnd, 4, ())
    amber(out, [(84, 118), (104, 112), (116, 124), (104, 136), (86, 132)], rnd, 4, ((98, 136, 6),))
    return out


def top():
    rnd = random.Random(32)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # paired lobed fins
    for sgn in (-1, 1):
        lobed_fin(d, (cx + sgn * 22, 70), (cx + sgn * 54, 96), 9, 22, BLUE3, (20, 34, 66, 255))
        lobed_fin(d, (cx + sgn * 16, 128), (cx + sgn * 44, 154), 8, 18, BLUE, (20, 34, 66, 255))
    # tail
    d.polygon(sc([(cx - 6, 186), (cx - 30, 220), (cx - 18, 222), (cx, 204), (cx + 18, 222), (cx + 30, 220), (cx + 6, 186)]), fill=BLUE)
    d.polygon(sc([(cx - 3, 196), (cx - 3, 224), (cx + 3, 224), (cx + 3, 196)]), fill=BLUE2)
    left = curve((cx, 14), (cx - 34, 30), (cx - 30, 80), 16) + curve((cx - 30, 80), (cx - 24, 150), (cx - 6, 192), 20)[1:]
    body = left + [(2 * cx - x, y) for (x, y) in left[::-1]]
    d.polygon(sc(body), fill=BLUE)
    lay = new(); ImageDraw.Draw(lay).polygon(sc([(cx - 10, 20), (cx + 10, 20), (cx + 8, 190), (cx - 8, 190)]), fill=BLUE2[:3] + (180,))
    lay = lay.filter(ImageFilter.GaussianBlur(5 * S))
    within(im, lay, mask_of(body))
    scales(im, body, (cx - 34, 40, cx + 34, 190))
    blotches(im, body, rnd, 26, (cx - 30, 30, cx + 30, 180))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.polygon(sc([(cx - 4, 74), (cx - 12, 56), (cx + 12, 56), (cx + 4, 74)]), fill=BLUE2, outline=OL)
    for sgn in (-1, 1):
        d.line(sc(curve((cx + sgn * 24, 44), (cx + sgn * 30, 58), (cx + sgn * 26, 70), 10)), fill=OL, width=int(1.1 * S))
        d.ellipse(sc([(cx + sgn * 22 - 5, 26), (cx + sgn * 22 + 5, 36)]), fill=OL)
        d.ellipse(sc([(cx + sgn * 22 - 3.6, 27.4), (cx + sgn * 22 + 3.6, 34.6)]), fill=(200, 220, 150, 255))
    out = outlined(im, 1.4)
    amber(out, [(cx - 14, 84), (cx + 12, 80), (cx + 16, 120), (cx + 4, 150), (cx - 12, 140), (cx - 18, 110)], rnd, 7, ())
    amber(out, [(cx - 24, 196), (cx - 6, 190), (cx - 2, 214), (cx - 22, 220)], rnd, 3, ())
    amber(out, [(cx + 18, 44), (cx + 30, 52), (cx + 26, 66), (cx + 16, 60)], rnd, 2, ())
    return out


def trophy():
    rnd = random.Random(33)
    im = new(128); d = ImageDraw.Draw(im)
    # the plinth of trench stone
    d.polygon(sc([(26, 100), (102, 100), (110, 116), (18, 116)]), fill=(96, 84, 72, 255), outline=OL)
    d.polygon(sc([(26, 100), (102, 100), (98, 94), (30, 94)]), fill=(128, 114, 98, 255), outline=OL)
    for x in (40, 62, 86):
        d.line(sc([(x, 102), (x - 3, 114)]), fill=(60, 52, 44, 255), width=int(0.8 * S))
    # the lump: an irregular rounded block, honey-gold, darker at the heart
    pts = []
    for k in range(40):
        a = 2 * math.pi * k / 40
        r = 36 + 4 * math.sin(3 * a + 0.4) + 3 * math.cos(5 * a)
        pts.append((64 + r * math.cos(a), 58 + r * 0.95 * math.sin(a)))
    pts = [(x, min(y, 96)) for (x, y) in pts]
    lay = new(128); ld = ImageDraw.Draw(lay)
    ld.polygon(sc(pts), fill=AMB + (255,))
    core = new(128); ImageDraw.Draw(core).ellipse(sc([(44, 46), (90, 86)]), fill=AMB3 + (210,))
    core = core.filter(ImageFilter.GaussianBlur(8 * S))
    lay.alpha_composite(core)
    glow = new(128); ImageDraw.Draw(glow).ellipse(sc([(36, 28), (78, 58)]), fill=AMB2 + (200,))
    glow = glow.filter(ImageFilter.GaussianBlur(6 * S))
    lay.alpha_composite(glow)
    m = mask_of(pts, 128)
    lay.putalpha(ImageChops.multiply(lay.split()[3], m))
    # what is caught in it
    inc = new(128); di = ImageDraw.Draw(inc)
    stem = curve((44, 84), (48, 60), (60, 44), 14)
    di.line(sc(stem), fill=(90, 50, 10, 200), width=int(1.2 * S))
    for k in range(2, 14, 2):
        x, y = stem[k]
        di.line(sc([(x, y), (x - 6, y - 2)]), fill=(90, 50, 10, 180), width=int(0.9 * S))
        di.line(sc([(x, y), (x + 5, y - 4)]), fill=(90, 50, 10, 180), width=int(0.9 * S))
    for k in range(30):
        a = k * 0.45; r = 1 + k * 0.33
        di.point(sc([(80 + r * math.cos(a), 70 + r * math.sin(a))]), fill=(110, 60, 15, 220))
    di.ellipse(sc([(72, 62), (88, 78)]), outline=(110, 60, 15, 200), width=int(0.9 * S))
    # the small thing with legs
    di.ellipse(sc([(66, 44), (74, 50)]), fill=(70, 36, 8, 230))
    for k in range(3):
        di.line(sc([(68 + k * 2.5, 50), (66 + k * 3, 55)]), fill=(70, 36, 8, 220), width=int(0.6 * S))
        di.line(sc([(68 + k * 2.5, 44), (66 + k * 3, 40)]), fill=(70, 36, 8, 220), width=int(0.6 * S))
    for _ in range(14):
        x, y = rnd.uniform(36, 92), rnd.uniform(30, 90)
        r = rnd.uniform(0.6, 1.8)
        di.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(255, 236, 180, 220), width=int(0.5 * S))
    inc.putalpha(ImageChops.multiply(inc.split()[3], m))
    lay.alpha_composite(inc)
    im.alpha_composite(outlined(lay, 1.2))
    d = ImageDraw.Draw(im)
    d.line(sc(curve((38, 40), (48, 26), (66, 24), 12)), fill=(255, 248, 220, 220), width=int(2.0 * S))
    d.ellipse(sc([(84, 30), (89, 35)]), fill=(255, 250, 230, 230))
    return im


def save(im, path, size):
    im.resize((size, size), Image.LANCZOS).save(path)


e, n = fit(side()), fit(top())
save(e, os.path.join(T, 'FishAnimal', 'Fish_Pit_AmberSleeper_east.png'), 224)
save(n, os.path.join(T, 'FishAnimal', 'Fish_Pit_AmberSleeper_north.png'), 224)
save(n.transpose(Image.FLIP_TOP_BOTTOM), os.path.join(T, 'FishAnimal', 'Fish_Pit_AmberSleeper_south.png'), 224)
save(e, os.path.join(T, 'Cesspit', 'Fish', 'Fish_Pit_AmberSleeper.png'), 128)
save(trophy(), os.path.join(T, 'Cesspit', 'PitLivingAmber.png'), 128)
