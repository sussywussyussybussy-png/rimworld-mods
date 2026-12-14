# The Grotto Bull, the ice grotto's leviathan (Design/PitLeviathans.md): a bull walrus the size of a boat, tusks like
# spears of ice, frost standing in its bristles, its hide scarred and wrinkled and pinkish-brown under the frost.
#   FishAnimal/Fish_Pit_GrottoBull_{east,north,south}.png   224x224, side view facing east, top view head north/south
#   Cesspit/Fish/Fish_Pit_GrottoBull.png                     128x128, the item's picture (the side view, small)
#   Cesspit/PitGrottoTusks.png                               128x128, its tusks crossed in a foot of grey stone
#   python art_grottobull.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (14, 12, 14, 255)
HIDE, HIDE2, HIDE3 = (150, 104, 90, 255), (118, 78, 70, 255), (184, 138, 120, 255)
FROST = (226, 240, 255)
IVORY, IVORY2 = (246, 240, 222, 255), (206, 196, 172, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.8):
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


def within(im, layer):
    # keep a layer inside what is already drawn
    a = ImageChops.multiply(layer.split()[3], im.split()[3])
    layer.putalpha(a)
    im.alpha_composite(layer)


def frost(im, box, rnd, n, top_bias=True):
    # rime on the back: soft pale patches and little needle crystals
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(lay)
    x0, y0, x1, y1 = box
    for k in range(n):
        x = rnd.uniform(x0, x1)
        y = rnd.uniform(y0, y1) if not top_bias else y0 + (y1 - y0) * rnd.random() ** 2.2
        r = rnd.uniform(1.5, 5)
        d.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=FROST + (int(rnd.uniform(70, 150)),))
    lay = lay.filter(ImageFilter.GaussianBlur(S * 0.8))
    d = ImageDraw.Draw(lay)
    for k in range(n // 2):
        x = rnd.uniform(x0, x1)
        y = rnd.uniform(y0, y1) if not top_bias else y0 + (y1 - y0) * rnd.random() ** 2.5
        L = rnd.uniform(1.5, 3.5)
        a = rnd.uniform(0, math.pi)
        d.line(sc([(x - L * math.cos(a), y - L * math.sin(a)), (x + L * math.cos(a), y + L * math.sin(a))]), fill=FROST + (230,), width=int(0.7 * S))
    within(im, lay)


def wrinkles(im, pts_list, col=HIDE2, w=1.0):
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(lay)
    for pts in pts_list: d.line(sc(pts), fill=col, width=int(w * S), joint='curve')
    within(im, lay)


def tusk(d, root, tip, w):
    # a smooth tapered tusk, curved a little, outlined, with a shade down one side and growth rings near the root
    mx, my = (root[0] + tip[0]) / 2 + (tip[1] - root[1]) * 0.08, (root[1] + tip[1]) / 2 - (tip[0] - root[0]) * 0.08
    cs = []
    for i in range(24):
        t = i / 23
        cs.append(((1 - t) ** 2 * root[0] + 2 * (1 - t) * t * mx + t * t * tip[0],
                   (1 - t) ** 2 * root[1] + 2 * (1 - t) * t * my + t * t * tip[1], t))
    def edge(extra):
        L, R = [], []
        for k, (x, y, t) in enumerate(cs):
            a, b = cs[max(0, k - 1)], cs[min(len(cs) - 1, k + 1)]
            dx, dy = b[0] - a[0], b[1] - a[1]
            n = math.hypot(dx, dy) or 1
            nx, ny = -dy / n, dx / n
            r = w * (1 - t * 0.92) + extra
            L.append((x + nx * r, y + ny * r)); R.append((x - nx * r, y - ny * r))
        tip_pt = (cs[-1][0] + (cs[-1][0] - cs[-2][0]) * 0.8 * (1 + extra), cs[-1][1] + (cs[-1][1] - cs[-2][1]) * 0.8 * (1 + extra))
        return L + [tip_pt] + R[::-1]
    d.polygon(sc(edge(1.0)), fill=OL)
    d.polygon(sc(edge(0.0)), fill=IVORY)
    shade = [(x - (cs[min(k + 1, 23)][1] - cs[max(k - 1, 0)][1]) * 0.0, y) for k, (x, y, t) in enumerate(cs)]
    d.line(sc([(x + w * (1 - t * 0.92) * 0.45, y) for x, y, t in cs[:-3]]), fill=IVORY2, width=int(max(1.0, w * 0.6) * S), joint='curve')
    for k in range(3):
        x, y, t = cs[2 + k * 2]
        r = w * (1 - t * 0.92)
        d.line(sc([(x - r * 0.9, y - 0.4), (x + r * 0.9, y + 0.4)]), fill=IVORY2, width=int(0.6 * S))


def side():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(501)
    # hind flippers trailing behind, then the great body: a blubbery hump falling to a small head
    d.polygon(sc([(36, 140), (14, 128), (8, 146), (16, 160), (40, 152)]), fill=HIDE2)
    d.polygon(sc([(40, 150), (20, 160), (24, 172), (46, 160)]), fill=HIDE2)
    body = []
    for i in range(60):
        t = i / 59
        x = 34 + 150 * t
        hump = 56 * math.sin(math.pi * min(1.0, t ** 0.7 * 0.92)) ** 0.7
        body.append((x, 150 - hump))
    body += [(186, 140), (184, 160), (150, 168), (90, 170), (44, 164), (32, 150)]
    d.polygon(sc(body), fill=HIDE)
    # belly shade
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(lay).ellipse(sc([(40, 146), (190, 188)]), fill=(90, 60, 56, 150))
    within(im, lay.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    # the neck folds: heavy rolls of fat behind the head
    wrinkles(im, [[(150 + k * 7, 98 + k * 2), (146 + k * 7, 126), (152 + k * 7, 158)] for k in range(4)], HIDE2, 1.4)
    wrinkles(im, [[(60 + k * 16, 106 + abs(k - 3) * 4), (64 + k * 16, 130), (60 + k * 16, 162)] for k in range(6)], HIDE2, 0.9)
    # scars across the shoulder
    wrinkles(im, [[(110, 112), (128, 124)], [(106, 120), (126, 134)], [(116, 108), (132, 118)]], (214, 176, 160, 255), 1.1)
    # the head: small for the body, round, with a great whiskered muzzle
    d.ellipse(sc([(160, 92), (206, 142)]), fill=HIDE)
    d.ellipse(sc([(180, 112), (216, 148)]), fill=HIDE3)
    # tusks down from the muzzle, long
    tusk(d, (194, 142), (198, 204), 4.6)
    tusk(d, (202, 142), (210, 202), 4.2)
    d = ImageDraw.Draw(im)
    # bristles on the muzzle
    for k in range(22):
        x = rnd.uniform(184, 214); y = rnd.uniform(118, 146)
        d.line(sc([(x, y), (x + rnd.uniform(1, 4), y + rnd.uniform(1.5, 4))]), fill=(240, 236, 220, 255), width=int(0.7 * S))
    for k in range(14):
        x = rnd.uniform(184, 214); y = rnd.uniform(118, 144)
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(92, 60, 54, 255))
    # eye, small and bloodshot, high on the head
    d.ellipse(sc([(180, 102), (188, 109)]), fill=OL)
    d.ellipse(sc([(181.3, 103.3), (186.7, 107.7)]), fill=(150, 40, 36, 255))
    d.ellipse(sc([(182, 103.8), (183.6, 105.4)]), fill=(255, 220, 200, 230))
    # the fore flipper
    d.polygon(sc([(146, 156), (168, 160), (180, 182), (158, 184), (144, 172)]), fill=HIDE2)
    for k in range(4): d.line(sc([(150 + k * 4, 164), (160 + k * 5, 182)]), fill=(90, 58, 52, 255), width=int(0.8 * S))
    # frost along the back
    frost(im, (40, 92, 200, 140), rnd, 80)
    return outlined(im, 1.8)


def top():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(502)
    cx = 112
    # hind flippers fanned behind
    for sgn in (-1, 1):
        d.polygon(sc([(cx + sgn * 6, 186), (cx + sgn * 30, 206), (cx + sgn * 26, 214), (cx + sgn * 2, 198)]), fill=HIDE2)
    # body: a long fat teardrop, widest at the shoulders
    # a long fat teardrop: widest at the shoulders, tapering to the tail
    left, right = [], []
    for i in range(61):
        t = i / 60.0                       # 0 at the neck, 1 at the tail
        y = 48 + t * 148
        w = 52 * math.sin(math.pi * (0.12 + 0.88 * t)) ** 0.6 * (1.0 - 0.45 * t) + 4
        left.append((cx - w, y)); right.append((cx + w, y))
    body = left + right[::-1]
    d.polygon(sc(body), fill=HIDE)
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(lay).ellipse(sc([(cx - 22, 60), (cx + 22, 180)]), fill=(196, 150, 130, 110))
    within(im, lay.filter(ImageFilter.GaussianBlur(6 * S)))
    # fore flippers out to the sides
    d = ImageDraw.Draw(im)
    for sgn in (-1, 1):
        d.polygon(sc([(cx + sgn * 40, 92), (cx + sgn * 66, 104), (cx + sgn * 70, 122), (cx + sgn * 44, 114)]), fill=HIDE2)
    # rolls of fat across the back
    wrinkles(im, [[(cx - 46 + abs(k - 4), 60 + k * 14), (cx, 64 + k * 14), (cx + 46 - abs(k - 4), 60 + k * 14)] for k in range(9)], HIDE2, 1.1)
    wrinkles(im, [[(cx - 10, 96), (cx + 14, 110)], [(cx - 16, 104), (cx + 8, 120)]], (214, 176, 160, 255), 1.1)
    # head, the tusks forward and down past the muzzle
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 22, 26), (cx + 22, 64)]), fill=HIDE)
    d.ellipse(sc([(cx - 18, 14), (cx + 18, 40)]), fill=HIDE3)
    for sgn in (-1, 1):
        tusk(d, (cx + sgn * 7, 20), (cx + sgn * 8, 2), 3.6)
    d = ImageDraw.Draw(im)
    for k in range(26):
        x = cx + rnd.uniform(-16, 16); y = rnd.uniform(16, 34)
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(92, 60, 54, 255))
    for sgn in (-1, 1):
        d.ellipse(sc([(cx + sgn * 14 - 3, 40), (cx + sgn * 14 + 3, 46)]), fill=OL)
        d.ellipse(sc([(cx + sgn * 14 - 2, 41), (cx + sgn * 14 + 2, 45)]), fill=(150, 40, 36, 255))
    frost(im, (cx - 50, 50, cx + 50, 190), rnd, 100, top_bias=False)
    return outlined(im, 1.8)


def trophy():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # a foot of grey stone
    d.polygon(sc([(30, 104), (98, 104), (106, 118), (22, 118)]), fill=OL)
    d.polygon(sc([(32, 106), (96, 106), (103, 116), (25, 116)]), fill=(124, 130, 140, 255))
    d.line(sc([(32, 106), (96, 106)]), fill=(170, 176, 186, 255), width=int(1.2 * S))
    # two tusks crossed
    tusk(d, (44, 106), (84, 14), 6.5)
    tusk(d, (84, 106), (44, 14), 6.5)
    # a binding of hide where they cross
    d.ellipse(sc([(56, 52), (72, 68)]), fill=OL)
    d.ellipse(sc([(58, 54), (70, 66)]), fill=HIDE2)
    # frost on them
    rnd = random.Random(503)
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ld = ImageDraw.Draw(lay)
    for k in range(60):
        x, y = rnd.uniform(30, 98), rnd.uniform(10, 100)
        L = rnd.uniform(1, 2.6); a = rnd.uniform(0, math.pi)
        ld.line(sc([(x - L * math.cos(a), y - L * math.sin(a)), (x + L * math.cos(a), y + L * math.sin(a))]), fill=FROST + (230,), width=int(0.6 * S))
    within(im, lay)
    return im


def save(im, path, size):
    im.resize((size, size), Image.LANCZOS).save(path)


e = fit(side())
n = fit(top())
save(e, os.path.join(T, 'FishAnimal', 'Fish_Pit_GrottoBull_east.png'), 224)
save(n, os.path.join(T, 'FishAnimal', 'Fish_Pit_GrottoBull_north.png'), 224)
save(n.transpose(Image.FLIP_TOP_BOTTOM), os.path.join(T, 'FishAnimal', 'Fish_Pit_GrottoBull_south.png'), 224)
save(e, os.path.join(T, 'Cesspit', 'Fish', 'Fish_Pit_GrottoBull.png'), 128)
save(trophy(), os.path.join(T, 'Cesspit', 'PitGrottoTusks.png'), 128)
