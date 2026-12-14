# The Zodiac Ray's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureZodiacRay.png    zodiac hoshi-zukuri: a round black slate, slices of her flesh thin as dark glass laid
#                                     in her constellation, lines of soy between them, gold leaf at her four great stars
#   Cooking/SignatureCometSkewer.png  comet kushiyaki: one long skewer of her wing edge, glazed and blistered, across a long
#                                     white plate, a streak of salt and yuzu behind it for the comet's tail
#   python art_zodiacdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
SLATE, SLATEL, SLATED = (40, 40, 46, 255), (72, 72, 82, 255), (24, 24, 30, 255)
FLESH, FLESHL, FLESHD = (150, 150, 196, 225), (226, 228, 250, 255), (70, 70, 110, 255)
GOLD, GOLDL = (232, 186, 70, 255), (255, 236, 160, 255)
SOY = (196, 160, 96, 255)
PLATE, PLATED = (240, 238, 232, 255), (196, 194, 190, 255)
GLAZE, GLAZED, GLAZEL, CHAR = (150, 70, 34, 255), (100, 44, 22, 255), (214, 130, 70, 255), (40, 24, 18, 255)
STICK, STICKD = (214, 186, 130, 255), (160, 132, 86, 255)
YUZU = (250, 214, 60, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow(im, box):
    sh = new(); ImageDraw.Draw(sh).ellipse(sc(box), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))


def hoshi():
    rnd = random.Random(5921)
    im = new(); shadow(im, [(10, 96), (118, 124)])
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 14), (122, 116)]), fill=SLATE, outline=OL, width=int(2 * S))
    for _ in range(14):                                                        # the slate's grain
        y = rnd.uniform(24, 106); x0 = rnd.uniform(14, 60)
        d.line(sc([(x0, y), (x0 + rnd.uniform(20, 50), y + rnd.uniform(-2, 2))]), fill=SLATED, width=int(0.8 * S))
    d.arc(sc([(10, 18), (118, 112)]), 200, 320, fill=SLATEL, width=int(1.4 * S))
    # her constellation: the kite of four great stars and the lesser ones along the lines
    big = [(24, 64), (104, 64), (64, 34), (64, 96)]
    lines = [(big[0], big[2]), (big[2], big[1]), (big[1], big[3]), (big[3], big[0]), (big[2], big[3])]
    for a, b in lines:
        d.line(sc([a, b]), fill=SOY, width=int(1.0 * S))
    stars = list(big)
    for a, b in lines[:4]:
        for t in (0.35, 0.68):
            stars.append((a[0] + (b[0] - a[0]) * t + rnd.uniform(-2, 2), a[1] + (b[1] - a[1]) * t + rnd.uniform(-2, 2)))
    for k, (x, y) in enumerate(stars):                                         # a slice for each star, thin as dark glass
        big_one = k < 4
        w, h = (10, 7) if big_one else (7, 5)
        ang = rnd.uniform(0, math.pi)
        pts = [(x + math.cos(ang + t) * w * (1 if i % 2 == 0 else 0.55), y + math.sin(ang + t) * h * (1 if i % 2 == 0 else 0.55)) for i, t in enumerate([j * math.pi / 3 for j in range(6)])]
        lay = new(); ld = ImageDraw.Draw(lay)
        ld.ellipse(sc([(x - w, y - h), (x + w, y + h)]), fill=FLESH, outline=FLESHD, width=int(1 * S))
        ld.arc(sc([(x - w + 2, y - h + 1), (x + w - 2, y + h - 1)]), 190, 290, fill=FLESHL, width=int(1.2 * S))
        im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    for x, y in big:                                                           # gold leaf for her four great stars
        pts = []
        for k in range(8):
            a = k * math.pi / 4 + math.pi / 8
            r = 5.2 if k % 2 == 0 else 2.0
            pts.append((x + math.cos(a) * r, y + math.sin(a) * r))
        d.polygon(sc(pts), fill=GOLD, outline=(120, 86, 20, 255))
        d.ellipse(sc([(x - 1.2, y - 1.6), (x + 0.6, y - 0.2)]), fill=GOLDL)
    for _ in range(18):                                                        # flecks of sesame like the dust of small stars
        x, y = 64 + rnd.uniform(-48, 48), 65 + rnd.uniform(-38, 38)
        if ((x - 64) / 54) ** 2 + ((y - 65) / 46) ** 2 > 0.85: continue
        d.ellipse(sc([(x - 0.8, y - 0.5), (x + 0.8, y + 0.5)]), fill=(226, 222, 206, 255))
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'SignatureZodiacRay.png'))


def skewer():
    rnd = random.Random(5922)
    im = new(); shadow(im, [(10, 92), (120, 122)])
    d = ImageDraw.Draw(im)
    # the long white plate, on the diagonal
    def rot(pts, a=-0.5, c=(64, 66)):
        return [(c[0] + (x - c[0]) * math.cos(a) - (y - c[1]) * math.sin(a), c[1] + (x - c[0]) * math.sin(a) + (y - c[1]) * math.cos(a)) for x, y in pts]
    d.polygon(sc(rot([(10, 49), (118, 49), (118, 85), (10, 85)])), fill=PLATE, outline=OL)
    d.line(sc(rot([(10, 49), (118, 49), (118, 85), (10, 85), (10, 49)])), fill=OL, width=int(1.8 * S))
    d.line(sc(rot([(14, 81), (114, 81)])), fill=PLATED, width=int(1.4 * S))
    # the comet's tail: a widening streak of salt and yuzu behind the head
    for k in range(260):
        t = rnd.uniform(0, 1)
        x = 16 + t * 40; spread = 1 + (1 - t) * 13
        y = 67 + rnd.gauss(0, spread * 0.45)
        px, py = rot([(x, y)])[0]
        if rnd.random() < 0.25:
            d.ellipse(sc([(px - 0.9, py - 0.9), (px + 0.9, py + 0.9)]), fill=YUZU)
        else:
            d.rectangle(sc([(px - 0.6, py - 0.6), (px + 0.6, py + 0.6)]), fill=(255, 255, 252, 255), outline=(200, 200, 196, 255))
    # the skewer, and her wing edge woven on it
    d.line(sc(rot([(48, 67), (116, 67)])), fill=STICKD, width=int(2.6 * S))
    d.line(sc(rot([(48, 66.4), (116, 66.4)])), fill=STICK, width=int(1.4 * S))
    for i in range(5):
        x = 58 + i * 12
        body = rot([(x - 6.5, 56), (x + 6.5, 54), (x + 7.5, 68), (x + 5, 79), (x - 6.5, 77), (x - 7.5, 66)])
        d.polygon(sc(body), fill=GLAZE, outline=OL)
        d.line(sc(body + [body[0]]), fill=OL, width=int(1.4 * S))
        d.line(sc(rot([(x - 4, 59), (x + 4, 58)])), fill=GLAZEL, width=int(1.6 * S))
        for _ in range(4):
            cx, cy = rot([(x + rnd.uniform(-4, 4), 66 + rnd.uniform(-5, 7))])[0]
            d.ellipse(sc([(cx - 1.2, cy - 1), (cx + 1.2, cy + 1)]), fill=CHAR)
        cx, cy = rot([(x + 1, 72)])[0]
        d.ellipse(sc([(cx - 1.4, cy - 0.8), (cx + 1.4, cy + 0.8)]), fill=GLAZED)
    for _ in range(10):                                                         # sesame on the glaze
        cx, cy = rot([(rnd.uniform(52, 108), rnd.uniform(60, 72))])[0]
        d.ellipse(sc([(cx - 0.8, cy - 0.5), (cx + 0.8, cy + 0.5)]), fill=(240, 232, 206, 255))
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'SignatureCometSkewer.png'))


hoshi(); skewer()
print('ok')
