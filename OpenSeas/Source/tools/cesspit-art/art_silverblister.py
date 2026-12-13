# Round 281 of the perfect cesspit: blisters in the mirror floor, where the silver under the glass has lifted, three
# ways (Graphic_Random). 1x1.
#   SilverBlister/SilverBlisterA.png  one round dome lifted in the glass, a star of cracks across its top, tarnish in them.
#   SilverBlister/SilverBlisterB.png  three small blisters, one burst open, curls of silver leaf lifted out of it.
#   SilverBlister/SilverBlisterC.png  a long ridge where the glass has buckled, the silver peeled back in flakes, dark under.
#   python art_silverblister.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SilverBlister')
S = 4
OL = (34, 34, 44, 255)
GLASS, GLASS2, GLASS3 = (206, 216, 224, 255), (170, 180, 192, 255), (246, 250, 252, 255)
SILVER, SILVER2 = (196, 198, 204, 255), (150, 152, 160, 255)
TARN, TARN2 = (98, 90, 104, 255), (66, 60, 72, 255)
UNDER = (44, 40, 50, 255)
SHADOW = (20, 20, 30, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def dome(d, rnd, x, y, r, cracks=True):
    d.ellipse(sc([(x - r + 3, y - r + 4), (x + r + 3, y + r + 4)]), fill=SHADOW)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=GLASS2, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(x - r * 0.8, y - r * 0.85), (x + r * 0.7, y + r * 0.6)]), fill=GLASS)
    d.ellipse(sc([(x - r * 0.6, y - r * 0.7), (x - r * 0.1, y - r * 0.3)]), fill=GLASS3)
    if cracks:
        for k in range(rnd.randint(5, 7)):
            a = rnd.uniform(0, 2 * math.pi)
            ex, ey = x + math.cos(a) * r * 0.95, y + math.sin(a) * r * 0.95
            mx, my = x + math.cos(a + 0.25) * r * 0.5, y + math.sin(a + 0.25) * r * 0.5
            d.line(sc([(x, y), (mx, my), (ex, ey)]), fill=TARN, width=int(1.6 * S))
        d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=TARN2)


def flake(d, x, y, a, l):
    ca, sa = math.cos(a), math.sin(a)
    px, py = -sa, ca
    pts = [(x, y), (x + ca * l * 0.5 + px * l * 0.35, y + sa * l * 0.5 + py * l * 0.35),
           (x + ca * l, y + sa * l), (x + ca * l * 0.6 - px * l * 0.2, y + sa * l * 0.6 - py * l * 0.2)]
    d.polygon(sc(pts), fill=SILVER, outline=OL, width=int(1.2 * S))
    d.line(sc([pts[0], pts[2]]), fill=SILVER2, width=int(1 * S))


def a():
    im, d = new()
    dome(d, random.Random(1), 62, 62, 34)
    # tarnish creeping out round its foot
    for (x, y, r) in ((24, 70, 4), (98, 44, 3), (92, 96, 3.5)):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=TARN)
    return im


def b():
    im, d = new()
    rnd = random.Random(4)
    dome(d, rnd, 38, 44, 16)
    dome(d, rnd, 90, 50, 13)
    # the burst one: a dark hole, the silver curled up out of it
    x, y, r = 62, 88, 20
    d.ellipse(sc([(x - r + 3, y - r + 4), (x + r + 3, y + r + 4)]), fill=SHADOW)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=GLASS2, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.55), (x + r * 0.62, y + r * 0.62)]), fill=UNDER, outline=OL, width=int(1.2 * S))
    for k in range(6):
        ang = k * math.pi / 3 + 0.3
        flake(d, x + math.cos(ang) * r * 0.5, y + math.sin(ang) * r * 0.5, ang, 12)
    return im


def c():
    im, d = new()
    ridge = [(24, 84), (42, 72), (64, 66), (86, 54), (104, 44)]

    def stroke(pts, w, fill):
        d.line(sc(pts), fill=fill, width=int(w * S), joint='curve')
        for (x, y) in (pts[0], pts[-1]):
            d.ellipse(sc([(x - w / 2, y - w / 2), (x + w / 2, y + w / 2)]), fill=fill)
    stroke([(x + 3, y + 5) for x, y in ridge], 30, SHADOW)
    stroke(ridge, 30, OL)
    stroke(ridge, 26, GLASS2)
    stroke([(x - 1, y - 5) for x, y in ridge], 12, GLASS)
    stroke([(x - 2, y - 8) for x, y in ridge[1:4]], 3, GLASS3)
    # the split along its top, dark under, the silver curling back off both lips of it
    split = [(34, 78), (52, 70), (70, 64), (88, 54)]
    d.line(sc(split), fill=OL, width=int(10 * S), joint='curve')
    d.line(sc(split), fill=UNDER, width=int(7 * S), joint='curve')
    for k, (x, y) in enumerate(((40, 74), (52, 69), (64, 65), (76, 60), (86, 55))):
        flake(d, x, y - 3, -math.pi / 2 - 0.5, 10)
        flake(d, x + 2, y + 4, math.pi / 2 - 0.3, 8)
    for (x, y, r) in ((30, 108, 3.5), (100, 84, 4), (110, 98, 2.6)):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=TARN)
    return im


save(a(), 'SilverBlisterA')
save(b(), 'SilverBlisterB')
save(c(), 'SilverBlisterC')
print('ok')
