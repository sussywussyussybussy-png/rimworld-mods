# Redraw of a dull pit creature:
#   Fish_Pit_PlugSnail   "a little black rubbery sea squirt exactly the size of a bath plug": it was a plain black
#                        slug shape. Now a squat glossy barrel of black rubber with a wine-red sheen, a flanged foot
#                        like a plug's rim, two lobed siphons tipped with orange spots (the mouth tall, the vent short
#                        and leaning), the pale grille of its gill basket showing through a thin band of the tunic,
#                        and its stolon trailing off the foot as a string of beads with a ring on the end: the plug's chain.
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_plugsnail.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (8, 6, 10, 255)
BODY, BODY2, SHEEN = (26, 20, 26, 255), (52, 30, 40, 255), (120, 60, 80)
RIM, SPOT, GRILLE = (44, 34, 40, 255), (240, 150, 50, 255), (200, 170, 160)
CHAIN, CHAIN2 = (70, 52, 58, 255), (140, 100, 105, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.6, col=OL):
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    out = Image.new('RGBA', im.size, col)
    out.putalpha(a.filter(ImageFilter.MaxFilter(k)))
    out.alpha_composite(im)
    return out


def fit(im, pad=6):
    x0, y0, x1, y1 = im.getbbox()
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop((x0, y0, x1, y1)), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def within(im, layer):
    layer.putalpha(ImageChops.multiply(layer.split()[3], im.split()[3]))
    im.alpha_composite(layer)


def save_all(name, east, north):
    e, n = fit(east), fit(north)
    e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_east.png'))
    n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_north.png'))
    n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_south.png'))
    e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))


def lobed(cx, cy, r, lobes, depth, rot=0.0, squash=1.0):
    pts = []
    for i in range(lobes * 12):
        a = rot + 2 * math.pi * i / (lobes * 12)
        rr = r * (1 - depth * (0.5 - 0.5 * math.cos(lobes * (a - rot))))
        pts.append((cx + rr * math.cos(a), cy + rr * math.sin(a) * squash))
    return pts


def chain(d, pts, bead):
    # the stolon: beads with thin joins, the last a ring
    for i in range(len(pts) - 1):
        d.line(sc([pts[i], pts[i + 1]]), fill=CHAIN, width=int(2.2 * S))
    for i, (x, y) in enumerate(pts[:-1]):
        r = bead * (1 - 0.08 * i)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=CHAIN, outline=OL, width=int(1.2 * S))
        d.ellipse(sc([(x - r * 0.55, y - r * 0.7), (x - r * 0.05, y - r * 0.25)]), fill=CHAIN2)
    x, y = pts[-1]
    r = bead * 1.6
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=OL, width=int(4.2 * S))
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=CHAIN, width=int(2.4 * S))


def chain_path(x0, y0, dirx, n=6, step=11.0, sag=0.0):
    pts = []
    for i in range(n + 1):
        t = i / n
        pts.append((x0 + dirx * step * i, y0 + sag * math.sin(t * math.pi) + 3 * t * t * 6))
    return pts


def east():
    random.seed(7)
    body = new()
    d = ImageDraw.Draw(body)
    # the flanged foot, like the rim of a plug
    d.ellipse(sc([(50, 160), (174, 186)]), fill=RIM)
    # the barrel, slightly waisted
    left, right = [], []
    for i in range(41):
        t = i / 40
        y = 172 - 112 * t
        w = 44 + 6 * math.sin(t * math.pi) - 7 * math.sin(t * math.pi * 2.2) * (t > 0.5) - 10 * t * t
        left.append((112 - w, y)); right.append((112 + w, y))
    top = [(112 + 30 * math.cos(a), 62 - 10 * math.sin(a)) for a in [math.pi * k / 16 for k in range(17)]]
    d.polygon(sc(left + top + right[::-1]), fill=BODY)
    # siphons: the mouth tall and upright, the vent short and leaning out
    for (bx, by, mx, my, tx, ty, r) in ((100, 72, 92, 50, 92, 30, 13), (132, 74, 140, 58, 148, 46, 10)):
        for k in range(41):
            t = k / 40
            x = (1 - t) ** 2 * bx + 2 * (1 - t) * t * mx + t * t * tx
            y = (1 - t) ** 2 * by + 2 * (1 - t) * t * my + t * t * ty
            rr = r * (1.7 - 0.95 * t + 0.25 * t ** 6)
            d.ellipse(sc([(x - rr, y - rr * 0.8), (x + rr, y + rr * 0.8)]), fill=BODY)
    # rubber sheen down the left and a wine-red flush round the waist
    glow = new()
    g = ImageDraw.Draw(glow)
    g.ellipse(sc([(60, 80), (170, 176)]), fill=BODY2)
    glow = glow.filter(ImageFilter.GaussianBlur(14 * S))
    within(body, glow)
    sh = new()
    g = ImageDraw.Draw(sh)
    g.line(sc([(80, 150), (76, 120), (80, 92), (90, 74)]), fill=SHEEN + (200,), width=int(6 * S))
    g.line(sc([(86, 58), (84, 40)]), fill=SHEEN + (150,), width=int(3 * S))
    g.line(sc([(146, 140), (150, 116)]), fill=SHEEN + (110,), width=int(3 * S))
    sh = sh.filter(ImageFilter.GaussianBlur(2.4 * S))
    within(body, sh)
    # the gill basket showing through a thin window of tunic: a pale grille, soft-edged
    gr = new()
    g = ImageDraw.Draw(gr)
    for k in range(7):
        x = 100 + k * 7
        g.line(sc([(x, 98), (x + 2, 146)]), fill=GRILLE + (120,), width=int(1.3 * S))
    for k in range(7):
        y = 100 + k * 7
        g.line(sc([(98, y), (150, y + 3)]), fill=GRILLE + (90,), width=int(1.0 * S))
    mask = Image.new('L', gr.size, 0)
    ImageDraw.Draw(mask).ellipse(sc([(100, 96), (150, 150)]), fill=255)
    mask = mask.filter(ImageFilter.GaussianBlur(7 * S))
    gr.putalpha(ImageChops.multiply(gr.split()[3], mask))
    within(body, gr)
    # wrinkles in the rubber round the waist
    wr = new()
    g = ImageDraw.Draw(wr)
    for k in range(5):
        y = 150 + k * 4.2
        g.arc(sc([(70 + k, y - 6), (154 - k, y + 6)]), 15, 165, fill=(10, 8, 12, 160), width=int(1.2 * S))
    within(body, wr)
    # flange rim highlight
    g = ImageDraw.Draw(body)
    g.arc(sc([(54, 162), (170, 184)]), 150, 300, fill=(90, 70, 80, 255), width=int(1.6 * S))
    out = outlined(body, 1.8)
    # the siphon mouths, lobed, the lobes tipped with orange spots
    d = ImageDraw.Draw(out)
    for (cx, cy, r, lobes, rot) in ((92, 30, 13, 8, 0.2), (148, 46, 10, 6, 0.5)):
        d.polygon(sc(lobed(cx, cy, r, lobes, 0.28, rot, 0.42)), fill=RIM, outline=OL)
        d.polygon(sc(lobed(cx, cy, r * 0.62, lobes, 0.2, rot, 0.38)), fill=(12, 4, 8, 255))
        for i in range(lobes):
            a = rot + 2 * math.pi * i / lobes
            x, y = cx + r * 0.86 * math.cos(a), cy + r * 0.86 * math.sin(a) * 0.42
            d.ellipse(sc([(x - 1.9, y - 1.4), (x + 1.9, y + 1.4)]), fill=SPOT)
    # the stolon trailing off the foot: the plug chain
    chain(d, [(170, 176), (180, 182), (190, 186), (199, 188), (207, 186), (213, 181), (214, 172)], 3.6)
    return out


def north():
    body = new()
    d = ImageDraw.Draw(body)
    d.ellipse(sc([(52, 52), (172, 172)]), fill=RIM)
    d.ellipse(sc([(64, 64), (160, 160)]), fill=BODY)
    glow = new()
    g = ImageDraw.Draw(glow)
    g.ellipse(sc([(70, 80), (170, 170)]), fill=BODY2)
    glow = glow.filter(ImageFilter.GaussianBlur(12 * S))
    within(body, glow)
    sh = new()
    g = ImageDraw.Draw(sh)
    g.arc(sc([(72, 72), (152, 152)]), 190, 260, fill=SHEEN + (210,), width=int(5 * S))
    sh = sh.filter(ImageFilter.GaussianBlur(2.2 * S))
    within(body, sh)
    d = ImageDraw.Draw(body)
    d.arc(sc([(55, 55), (169, 169)]), 200, 330, fill=(90, 70, 80, 255), width=int(1.6 * S))
    d.ellipse(sc([(62, 62), (162, 162)]), outline=(10, 8, 12, 255), width=int(1.4 * S))
    out = outlined(body, 1.8)
    d = ImageDraw.Draw(out)
    for (cx, cy, r, lobes, rot) in ((98, 96, 16, 8, 0.2), (132, 130, 12, 6, 0.5)):
        d.polygon(sc(lobed(cx, cy, r, lobes, 0.3, rot)), fill=RIM, outline=OL)
        d.polygon(sc(lobed(cx, cy, r * 0.55, lobes, 0.25, rot)), fill=(12, 4, 8, 255))
        for i in range(lobes):
            a = rot + 2 * math.pi * i / lobes
            x, y = cx + r * 0.82 * math.cos(a), cy + r * 0.82 * math.sin(a)
            d.ellipse(sc([(x - 2.1, y - 2.1), (x + 2.1, y + 2.1)]), fill=SPOT)
    chain(d, [(160, 150), (169, 158), (178, 165), (187, 170), (196, 172), (204, 169), (208, 161)], 3.8)
    return out


save_all('Fish_Pit_PlugSnail', east(), north())
