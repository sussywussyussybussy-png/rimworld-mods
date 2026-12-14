# Redraw of a dull pit creature:
#   Fish_Pit_Bowhead   "a great black whale with a white chin and a skull like an arch that breaks ice from below":
#                      it was a plain black fish shape with a grey saddle. Now a proper bowhead: a vast head a third
#                      of its length with the bowed mouth line arching high up the cheek, a white chin with the black
#                      'necklace' of spots along its edge, the blowhole hump with its twin slits, no back fin at all,
#                      broad paddle flippers, a pale band of age on the tail stock, old ice scars raked across the
#                      crown, frost caught in the scars, and the aurora's green light lying along its back.
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_bowhead.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (6, 7, 10, 255)
BODY, BODY2 = (20, 22, 28, 255), (38, 44, 54, 255)
AURORA = (90, 230, 170)
AURORA2 = (150, 110, 230)
CHIN, CHIN2 = (232, 236, 236, 255), (176, 190, 196, 255)
SCAR = (150, 160, 170)
FROST = (220, 240, 255)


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


def crspline(pts, n=10):
    # Catmull-Rom through the points, ends held
    p = [pts[0]] + pts + [pts[-1]]
    out = []
    for i in range(1, len(p) - 2):
        p0, p1, p2, p3 = p[i - 1], p[i], p[i + 1], p[i + 2]
        for k in range(n):
            t = k / n
            t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2
                                    + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in range(2)))
    out.append(pts[-1])
    return out


def soft(layer, blur):
    return layer.filter(ImageFilter.GaussianBlur(blur * S))


def scars(d, rng, box, n, ang, length, col, alpha):
    x0, y0, x1, y1 = box
    for _ in range(n):
        x, y = rng.uniform(x0, x1), rng.uniform(y0, y1)
        a = ang + rng.uniform(-0.25, 0.25)
        L = length * rng.uniform(0.6, 1.2)
        for k in range(rng.choice((1, 2, 3))):
            ox, oy = -math.sin(a) * 2.6 * k, math.cos(a) * 2.6 * k
            pts = [(x + ox + math.cos(a) * L * t + rng.uniform(-0.6, 0.6), y + oy + math.sin(a) * L * t + 1.5 * math.sin(t * 3))
                   for t in [i / 6 for i in range(7)]]
            d.line(sc(pts), fill=col + (alpha,), width=int(1.1 * S))


def east():
    rng = random.Random(11)
    body = new()
    d = ImageDraw.Draw(body)
    # profile, head to the right: the crown rises to the blowhole hump, then the long back with no fin
    top = crspline([(214, 120), (208, 100), (192, 84), (174, 74), (160, 72), (150, 77), (130, 79), (100, 82),
                    (72, 90), (50, 102), (34, 110)], 8)
    bottom = crspline([(34, 116), (52, 124), (80, 136), (112, 146), (140, 154), (166, 158), (188, 154),
                       (204, 140), (212, 128), (214, 120)], 8)
    d.polygon(sc(top + bottom), fill=BODY)
    # flukes, seen edge-on: a broad fork tilted a little up
    d.polygon(sc(crspline([(40, 108), (26, 104), (14, 92), (8, 86), (14, 100), (20, 112), (12, 126), (8, 134),
                           (20, 126), (30, 118), (40, 118)], 6)), fill=BODY)
    # under-shading and a cold blue cast on the flanks
    sh = new()
    g = ImageDraw.Draw(sh)
    g.ellipse(sc([(40, 80), (200, 130)]), fill=BODY2)
    within(body, soft(sh, 12))
    # the white chin: the whole front of the lower jaw, its edge broken into the black necklace of spots
    chin = new()
    g = ImageDraw.Draw(chin)
    g.polygon(sc(crspline([(213, 122), (206, 118), (198, 121), (190, 128), (184, 138), (180, 150), (186, 157),
                           (198, 150), (208, 138), (214, 124)], 8)), fill=CHIN)
    within(body, chin)
    g = ImageDraw.Draw(body)
    for (x, y, r) in ((186, 132, 2.2), (184, 140, 1.8), (189, 136, 1.4), (182, 148, 2.0), (188, 144, 1.3),
                      (193, 127, 1.6), (186, 152, 1.5), (191, 140, 1.1), (197, 123, 1.3)):
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BODY)
    ch = new()
    g = ImageDraw.Draw(ch)
    g.ellipse(sc([(192, 142), (216, 162)]), fill=CHIN2)
    within(body, soft(ch, 4))
    # the pale band of age on the tail stock
    band = new()
    g = ImageDraw.Draw(band)
    g.polygon(sc([(46, 100), (58, 94), (62, 128), (48, 122)]), fill=(150, 156, 160, 200))
    within(body, soft(band, 3))
    # aurora light along the back: green on the crown and hump, a violet edge further back
    au = new()
    g = ImageDraw.Draw(au)
    g.line(sc(crspline([(200, 96), (186, 86), (170, 80), (152, 82), (128, 83)], 6)), fill=AURORA + (210,), width=int(5 * S))
    g.line(sc(crspline([(126, 84), (100, 86), (74, 93), (52, 104)], 6)), fill=AURORA2 + (150,), width=int(4 * S))
    au = soft(au, 2.6)
    au = ImageChops.offset(au, 0, 3 * S)
    within(body, au)
    # ice scars raked across the crown and a few down the back, with frost caught in them
    sc_l = new()
    g = ImageDraw.Draw(sc_l)
    scars(g, rng, (146, 80, 190, 96), 4, -0.3, 14, SCAR, 170)
    scars(g, rng, (70, 92, 140, 112), 5, 0.1, 18, SCAR, 120)
    for _ in range(7):
        x, y = rng.uniform(150, 188), rng.uniform(80, 92)
        r = rng.uniform(0.6, 1.3)
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=FROST + (230,))
    within(body, sc_l)
    out = outlined(body, 1.8)
    d = ImageDraw.Draw(out)
    # the bowed mouth: from the snout tip up in a great arch high on the cheek, down behind to the corner
    mouth = crspline([(213, 122), (207, 113), (198, 105), (187, 100), (176, 101), (168, 108), (164, 120), (166, 132)], 10)
    d.line(sc(mouth), fill=OL, width=int(2.2 * S))
    d.line(sc([(x, y + 1.6) for (x, y) in mouth[6:-10]]), fill=(70, 78, 90, 255), width=int(1.0 * S))
    # baleen glimpsed under the arch: fine dark-grey hairs hanging behind the lip line
    for k in range(9):
        x = 200 - k * 3.6
        y0 = 110 - 6 * math.sin(min(1, k / 7) * math.pi * 0.9)
        d.line(sc([(x, y0 + 4), (x - 1.2, y0 + 12 + k * 0.8)]), fill=(52, 50, 56, 255), width=int(0.9 * S))
    # the small eye just behind the mouth corner, low
    d.ellipse(sc([(158, 126), (164, 131)]), fill=(4, 4, 6, 255))
    d.ellipse(sc([(160, 127), (162, 128.6)]), fill=(200, 230, 220, 255))
    # the blowhole hump and twin slits
    d.arc(sc([(160, 72), (176, 82)]), 200, 330, fill=(60, 70, 80, 255), width=int(1.4 * S))
    d.line(sc([(164, 76), (169, 74.5)]), fill=OL, width=int(1.4 * S))
    # the paddle flipper, broad and blunt
    fl = new()
    g = ImageDraw.Draw(fl)
    g.polygon(sc(crspline([(152, 140), (146, 150), (138, 164), (130, 172), (124, 170), (128, 158), (136, 146), (144, 136)], 8)), fill=BODY)
    hl = new()
    ImageDraw.Draw(hl).line(sc([(146, 142), (134, 162)]), fill=AURORA + (120,), width=int(2 * S))
    within(fl, soft(hl, 1.6))
    out.alpha_composite(outlined(fl, 1.6))
    # one breath of frost round the slits
    fr = new()
    g = ImageDraw.Draw(fr)
    for _ in range(10):
        x, y = rng.uniform(158, 178), rng.uniform(66, 74)
        r = rng.uniform(0.6, 1.4)
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=FROST + (200,))
    out.alpha_composite(fr)
    return out


def north():
    rng = random.Random(5)
    body = new()
    d = ImageDraw.Draw(body)
    # from above, head up: the broad head as wide as the body, tapering to the stock
    right = crspline([(112, 12), (128, 16), (140, 30), (146, 52), (148, 80), (146, 110), (140, 140), (128, 168),
                      (118, 188), (115, 196)], 8)
    left = [(224 - x, y) for (x, y) in right[::-1]]
    d.polygon(sc(right + left), fill=BODY)
    # flukes spread wide
    d.polygon(sc(crspline([(115, 192), (136, 200), (164, 204), (178, 210), (160, 214), (132, 212), (112, 206),
                           (92, 212), (64, 214), (46, 210), (60, 204), (88, 200), (109, 192)], 6)), fill=BODY)
    sh = new()
    g = ImageDraw.Draw(sh)
    g.ellipse(sc([(90, 30), (134, 180)]), fill=BODY2)
    within(body, soft(sh, 12))
    # the white chin showing past the head's edges at the front
    chin = new()
    g = ImageDraw.Draw(chin)
    for sx in (1, -1):
        pts = [(112 + sx * a, b) for (a, b) in ((22, 22), (32, 34), (36, 52), (33, 50), (26, 36), (18, 26))]
        g.polygon(sc(pts), fill=CHIN2[:3] + (170,))
    within(body, soft(chin, 2.0))
    # the pale band of age on the stock
    band = new()
    ImageDraw.Draw(band).rectangle(sc([(96, 174), (128, 182)]), fill=(150, 156, 160, 180))
    within(body, soft(band, 2.4))
    # the aurora's light down the spine
    au = new()
    g = ImageDraw.Draw(au)
    g.line(sc([(112, 24), (112, 90)]), fill=AURORA + (200,), width=int(8 * S))
    g.line(sc([(112, 92), (112, 180)]), fill=AURORA2 + (130,), width=int(6 * S))
    within(body, soft(au, 4))
    # ice scars raked across the crown, frost in them
    scl = new()
    g = ImageDraw.Draw(scl)
    scars(g, rng, (94, 28, 122, 52), 4, -0.4, 12, SCAR, 160)
    scars(g, rng, (96, 90, 126, 150), 4, 0.3, 14, SCAR, 110)
    for _ in range(7):
        x, y = rng.uniform(96, 128), rng.uniform(28, 52)
        r = rng.uniform(0.6, 1.3)
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=FROST + (230,))
    within(body, scl)
    out = outlined(body, 1.8)
    d = ImageDraw.Draw(out)
    # the bowed lip line from above: an arch either side of the head
    for sx in (1, -1):
        pts = [(112 + sx * a, b) for (a, b) in ((10, 16), (24, 22), (32, 34), (34, 50), (30, 60))]
        d.line(sc(crspline(pts, 8)), fill=OL, width=int(1.6 * S))
    # the blowhole hump: twin slits in a V
    d.ellipse(sc([(102, 58), (122, 74)]), fill=(28, 32, 40, 255))
    d.line(sc([(108, 62), (110, 70)]), fill=OL, width=int(1.6 * S))
    d.line(sc([(116, 62), (114, 70)]), fill=OL, width=int(1.6 * S))
    # paddle flippers either side behind the head
    for sx in (1, -1):
        fl = new()
        g = ImageDraw.Draw(fl)
        pts = [(112 + sx * a, b) for (a, b) in ((32, 76), (46, 84), (58, 96), (64, 108), (58, 112), (44, 102), (32, 92))]
        g.polygon(sc(crspline(pts, 8)), fill=BODY)
        hl = new()
        ImageDraw.Draw(hl).line(sc([(112 + sx * 36, 82), (112 + sx * 56, 100)]), fill=AURORA + (110,), width=int(2 * S))
        within(fl, soft(hl, 1.4))
        out.alpha_composite(outlined(fl, 1.6))
    # frost breath over the slits
    fr = new()
    g = ImageDraw.Draw(fr)
    for _ in range(12):
        x, y = rng.uniform(102, 122), rng.uniform(54, 64)
        r = rng.uniform(0.6, 1.4)
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=FROST + (200,))
    out.alpha_composite(fr)
    return out


save_all('Fish_Pit_Bowhead', east(), north())
