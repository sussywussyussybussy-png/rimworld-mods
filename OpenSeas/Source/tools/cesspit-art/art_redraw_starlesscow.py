# Redraws of two dull pit creatures:
#   Fish_Pit_StarlessEel    "a black eel with a few white specks, like a night with most of its stars gone out": a long
#                           eel of deep night-blue, a faint milky band down its side, a scatter of tiny stars and a few
#                           bright ones that glow, a soft ribbon of fin round it, pale eyes.
#   Fish_Pit_StellerSeaCow  "a giant bark-skinned sea cow": a vast rotund sea cow whose hide is thick and cracked like
#                           old bark into plates, a small head with a bristly downturned muzzle, stumpy fore flippers
#                           and a broad forked fluke.
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_starlesscow.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (8, 8, 14, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.6, col=OL):
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    out = Image.new('RGBA', im.size, col)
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
    layer.putalpha(ImageChops.multiply(layer.split()[3], im.split()[3]))
    im.alpha_composite(layer)


def save_all(name, east, north):
    e, n = fit(east), fit(north)
    e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_east.png'))
    n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_north.png'))
    n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_south.png'))
    e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))


# ---------------------------------------------------------------- the starless eel
NIGHT, NIGHT2, MILK = (20, 24, 52, 255), (36, 44, 86, 255), (90, 100, 150)
FIN = (70, 88, 150, 190)


def tube(spine, radii):
    L, R = [], []
    for i, (x, y) in enumerate(spine):
        a, b = spine[max(0, i - 1)], spine[min(len(spine) - 1, i + 1)]
        dx, dy = b[0] - a[0], b[1] - a[1]
        n = math.hypot(dx, dy) or 1
        nx, ny = -dy / n, dx / n
        L.append((x + nx * radii[i], y + ny * radii[i])); R.append((x - nx * radii[i], y - ny * radii[i]))
    return L, R


def eel(vertical):
    im = new()
    n = 90
    spine, radii, fins = [], [], []
    for i in range(n):
        t = i / (n - 1)          # 0 the tail, 1 the head
        along = 12 + 200 * t
        wave = 9 * math.sin(t * 2.6 * math.pi + 0.6) * (1 - t) ** 0.8
        x, y = (along, 112 + wave) if not vertical else (112 + wave, 212 - along)
        spine.append((x, y))
        r = 7.5 * t ** 0.75 if t < 0.9 else 7.5 * 0.9 ** 0.75 * math.sqrt(max(0.0, 1.0 - ((t - 0.9) / 0.1) ** 2) * 0.75 + 0.25)
        if vertical: r *= 0.82
        radii.append(r + 0.6)
        fins.append(r + (4.5 if t < 0.8 else max(0.0, 4.5 * (0.92 - t) / 0.12)))
    d = ImageDraw.Draw(im)
    # the fin ribbon all round the back half and along the belly and back
    fl, fr = tube(spine, fins)
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(lay).polygon(sc(fl + fr[::-1]), fill=FIN)
    for i in range(0, n - 10, 2):
        ImageDraw.Draw(lay).line(sc([spine[i], fl[i]]), fill=(110, 130, 190, 90), width=int(0.6 * S))
        ImageDraw.Draw(lay).line(sc([spine[i], fr[i]]), fill=(110, 130, 190, 90), width=int(0.6 * S))
    im.alpha_composite(lay)
    bl, br = tube(spine, radii)
    d = ImageDraw.Draw(im)
    d.polygon(sc(bl + br[::-1]), fill=NIGHT)
    hx0, hy0 = spine[-1]
    d.ellipse(sc([(hx0 - radii[-1], hy0 - radii[-1]), (hx0 + radii[-1], hy0 + radii[-1])]), fill=NIGHT)
    # the milky band down the side, faint, and a darker back
    body = Image.new('RGBA', im.size, (0, 0, 0, 0))
    bd = ImageDraw.Draw(body)
    mid = [((a[0] + s[0]) / 2, (a[1] + s[1]) / 2) for a, s in zip(bl, spine)]
    bd.line(sc(mid[8:-6]), fill=MILK + (110,), width=int(4.0 * S), joint='curve')
    body = body.filter(ImageFilter.GaussianBlur(2.2 * S))
    bd = ImageDraw.Draw(body)
    bd.line(sc([((a[0] * 0.7 + s[0] * 0.3), (a[1] * 0.7 + s[1] * 0.3)) for a, s in zip(br, spine)][6:-4]), fill=(10, 12, 28, 160), width=int(3 * S), joint='curve')
    within(im, body)
    # stars: many tiny, a few bright with a glow and four points
    rnd = random.Random(911 + vertical)
    stars = Image.new('RGBA', im.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(stars)
    for k in range(140):
        i = rnd.randint(4, n - 4)
        f = rnd.uniform(-0.8, 0.8)
        x = spine[i][0] + (bl[i][0] - spine[i][0]) * f
        y = spine[i][1] + (bl[i][1] - spine[i][1]) * f
        r = rnd.uniform(0.3, 0.7)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(220, 230, 255, int(rnd.uniform(120, 240))))
    within(im, stars)
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    bright = []
    for k in range(7):
        i = rnd.randint(10, n - 12)
        f = rnd.uniform(-0.6, 0.6)
        bright.append((spine[i][0] + (bl[i][0] - spine[i][0]) * f, spine[i][1] + (bl[i][1] - spine[i][1]) * f))
    for x, y in bright: gd.ellipse(sc([(x - 3.5, y - 3.5), (x + 3.5, y + 3.5)]), fill=(170, 200, 255, 150))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    for x, y in bright:
        d.line(sc([(x - 2.6, y), (x + 2.6, y)]), fill=(250, 252, 255, 255), width=int(0.6 * S))
        d.line(sc([(x, y - 2.6), (x, y + 2.6)]), fill=(250, 252, 255, 255), width=int(0.6 * S))
        d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(255, 255, 255, 255))
    # a faint line joining three of them, as if somebody had drawn the constellation
    d.line(sc(sorted(bright)[1:4]), fill=(150, 170, 230, 90), width=int(0.5 * S))
    # the head: eyes pale and small, a gill slit
    hx, hy = spine[-6]
    if not vertical:
        d.ellipse(sc([(hx + 1, hy - 4.2), (hx + 4.6, hy - 0.8)]), fill=(200, 220, 255, 255))
        d.ellipse(sc([(hx + 2.2, hy - 3.4), (hx + 3.8, hy - 1.6)]), fill=(10, 10, 20, 255))
        d.line(sc([(hx - 8, hy - 2), (hx - 7, hy + 3)]), fill=(70, 80, 130, 255), width=int(0.8 * S))
        d.line(sc([spine[-1], (spine[-1][0] - 5, spine[-1][1] + 2.6)]), fill=(70, 80, 130, 255), width=int(0.8 * S))
    else:
        for sgn in (-1, 1):
            d.ellipse(sc([(hx + sgn * 3.4 - 1.6, hy - 1.6), (hx + sgn * 3.4 + 1.6, hy + 1.6)]), fill=(200, 220, 255, 255))
            d.ellipse(sc([(hx + sgn * 3.4 - 0.7, hy - 0.7), (hx + sgn * 3.4 + 0.7, hy + 0.7)]), fill=(10, 10, 20, 255))
        # pectoral fins
        px, py = spine[-14]
        for sgn in (-1, 1):
            d.polygon(sc([(px + sgn * 4, py), (px + sgn * 10, py + 3), (px + sgn * 5, py + 6)]), fill=FIN[:3] + (220,))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the Steller's sea cow
BARK, BARK2, BARK3, CRACK = (104, 94, 82, 255), (128, 116, 100, 255), (80, 72, 64, 255), (42, 36, 32, 255)


def bark(im, rnd, box, n_plates):
    # cracked bark: a network of dark cracks with lighter plate tops between, kept inside the body
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(lay)
    x0, y0, x1, y1 = box
    pts = [(rnd.uniform(x0, x1), rnd.uniform(y0, y1)) for k in range(n_plates)]
    for (x, y) in pts:
        w, h = rnd.uniform(6, 11), rnd.uniform(4, 7)
        poly = [(x + w * math.cos(a) * rnd.uniform(0.75, 1.0), y + h * math.sin(a) * rnd.uniform(0.75, 1.0)) for a in np.linspace(0, 2 * math.pi, 7)[:-1]]
        d.polygon(sc(poly), fill=BARK2)
        d.line(sc(poly + [poly[0]]), fill=CRACK, width=int(1.0 * S))
        d.line(sc(poly[3:6]), fill=(150, 138, 120, 255), width=int(0.7 * S))
    # long cracks running along the body
    for k in range(10):
        y = rnd.uniform(y0, y1)
        line = [(x0 + (x1 - x0) * t, y + rnd.uniform(-3, 3)) for t in np.linspace(0, 1, 9)]
        d.line(sc(line), fill=CRACK, width=int(0.8 * S), joint='curve')
    within(im, lay)


def cow_side():
    im = new()
    rnd = random.Random(921)
    d = ImageDraw.Draw(im)
    # the fluke, broad and forked, seen side-on as a thin wedge going back
    d.polygon(sc([(46, 118), (14, 104), (6, 110), (20, 122), (6, 136), (14, 140), (46, 126)]), fill=BARK3)
    # body: a vast barrel, the back bowed, the belly low
    body = []
    for i in range(80):
        a = 2 * math.pi * i / 80
        x = 112 + 72 * math.cos(a)
        y = 116 - 34 * math.sin(a) * (1.1 if math.sin(a) > 0 else 0.95) - 4 * math.cos(a)
        body.append((x, y))
    d.polygon(sc(body), fill=BARK)
    shade = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(shade).ellipse(sc([(50, 120), (190, 160)]), fill=(40, 34, 30, 120))
    within(im, shade.filter(ImageFilter.GaussianBlur(5 * S)))
    bark(im, rnd, (46, 84, 180, 140), 70)
    d = ImageDraw.Draw(im)
    # the small head, low and forward, the muzzle turned down with bristles
    d.ellipse(sc([(170, 102), (204, 132)]), fill=BARK)
    d.ellipse(sc([(190, 114), (214, 142)]), fill=BARK2)
    for k in range(26):
        x = rnd.uniform(194, 214); y = rnd.uniform(126, 142)
        d.line(sc([(x, y), (x + rnd.uniform(-1, 1.5), y + rnd.uniform(2, 4))]), fill=(214, 204, 180, 255), width=int(0.6 * S))
    d.arc(sc([(196, 128), (212, 142)]), 20, 160, fill=CRACK, width=int(1.0 * S))
    d.ellipse(sc([(186, 110), (191, 114.5)]), fill=OL)
    d.ellipse(sc([(187, 110.8), (188.6, 112.4)]), fill=(200, 190, 170, 255))
    # the stumpy fore flipper, bark-tipped
    d.polygon(sc([(154, 132), (170, 136), (172, 156), (160, 158), (150, 146)]), fill=BARK3)
    d.line(sc([(160, 152), (170, 153)]), fill=CRACK, width=int(1.0 * S))
    return outlined(im, 1.6)


def cow_top():
    im = new()
    rnd = random.Random(922)
    d = ImageDraw.Draw(im)
    cx = 112
    # fluke: a broad crescent at the tail
    d.polygon(sc([(cx, 186), (cx - 40, 204), (cx - 46, 214), (cx - 20, 210), (cx, 200), (cx + 20, 210), (cx + 46, 214), (cx + 40, 204)]), fill=BARK3)
    left, right = [], []
    for i in range(61):
        t = i / 60.0
        y = 36 + t * 156
        w = 46 * math.sin(math.pi * (0.1 + 0.85 * t)) ** 0.55 * (1 - 0.5 * max(0.0, t - 0.6) / 0.4) + 3
        left.append((cx - w, y)); right.append((cx + w, y))
    d.polygon(sc(left + right[::-1]), fill=BARK)
    bark(im, rnd, (cx - 46, 50, cx + 46, 180), 90)
    d = ImageDraw.Draw(im)
    for sgn in (-1, 1):
        d.polygon(sc([(cx + sgn * 40, 76), (cx + sgn * 58, 86), (cx + sgn * 56, 100), (cx + sgn * 40, 94)]), fill=BARK3)
    d.ellipse(sc([(cx - 18, 18), (cx + 18, 50)]), fill=BARK)
    d.ellipse(sc([(cx - 14, 10), (cx + 14, 30)]), fill=BARK2)
    for k in range(30):
        x = cx + rnd.uniform(-12, 12); y = rnd.uniform(10, 20)
        d.line(sc([(x, y), (x + rnd.uniform(-1, 1), y - rnd.uniform(1.5, 3.5))]), fill=(214, 204, 180, 255), width=int(0.6 * S))
    for sgn in (-1, 1):
        d.ellipse(sc([(cx + sgn * 11 - 2, 30), (cx + sgn * 11 + 2, 34)]), fill=OL)
    return outlined(im, 1.6)


save_all('Fish_Pit_StarlessEel', eel(False), eel(True))
save_all('Fish_Pit_StellerSeaCow', cow_side(), cow_top())
