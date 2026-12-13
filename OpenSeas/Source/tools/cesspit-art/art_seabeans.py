# Round 305 of the perfect cesspit: sea beans on the unbottom's slab edges, the drift seeds that cross whole oceans and
# come ashore here out of the dark water, three ways (Graphic_Random). 1x1.
#   SeaBeans/SeaBeansA.png  a sea heart, the big flat brown one, with grey nickernuts round it.
#   SeaBeans/SeaBeansB.png  three hamburger beans, round and banded black, in a scrap of weed.
#   SeaBeans/SeaBeansC.png  a length of the giant pod they come in, split, two hearts still in it.
#   python art_seabeans.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SeaBeans')
S = 4
OL = (22, 16, 14, 255)
HEART, HEART2, HEART3 = (104, 56, 34, 255), (146, 84, 50, 255), (70, 36, 22, 255)
NICK, NICK2 = (150, 152, 140, 255), (196, 198, 186, 255)
BURG, BURG2, BAND = (150, 90, 50, 255), (196, 130, 80, 255), (30, 24, 22, 255)
WEED, WEED2 = (70, 92, 50, 255), (104, 128, 66, 255)
POD, POD2 = (120, 96, 62, 255), (160, 132, 90, 255)
HI = (255, 246, 230, 255)
SHADOW = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def shadow(d, x, y, rx, ry):
    d.ellipse(sc([(x - rx * 0.9, y - ry * 0.3), (x + rx * 1.2, y + ry * 1.3)]), fill=SHADOW)


def heart(d, x, y, r, a=0.0):
    # a flat bean, roughly heart-shaped: two lobes and a point, glossy
    pts = []
    for k in range(40):
        t = 2 * math.pi * k / 40
        hx = 16 * math.sin(t) ** 3
        hy = -(13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t))
        rx, ry = hx / 17 * r, hy / 17 * r
        ca, sa = math.cos(a), math.sin(a)
        pts.append((x + rx * ca - ry * sa, y + rx * sa + ry * ca))
    shadow(d, x, y, r, r * 0.8)
    d.polygon(sc(pts), fill=HEART, outline=OL, width=int(1.4 * S))
    inner = [(x + (px - x) * 0.7 - r * 0.08, y + (py - y) * 0.7 - r * 0.1) for px, py in pts]
    d.polygon(sc(inner), fill=HEART2)
    d.line(sc([(x - r * 0.5, y + r * 0.2), (x + r * 0.5, y + r * 0.2)]), fill=HEART3, width=int(1 * S))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.45), (x - r * 0.2, y - r * 0.25)]), fill=HI)


def nicker(d, x, y, r):
    shadow(d, x, y, r, r)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=NICK, outline=OL, width=int(1.1 * S))
    d.ellipse(sc([(x - r * 0.7, y - r * 0.7), (x + r * 0.2, y + r * 0.1)]), fill=NICK2)
    for k in range(3):
        a = k * 2.1
        d.line(sc([(x + math.cos(a) * r * 0.3, y + math.sin(a) * r * 0.3), (x + math.cos(a) * r * 0.75, y + math.sin(a) * r * 0.75)]), fill=(120, 122, 112, 255), width=int(0.7 * S))


def burger(d, x, y, r):
    shadow(d, x, y, r, r)
    d.ellipse(sc([(x - r, y - r * 0.85), (x + r, y + r * 0.85)]), fill=BURG, outline=OL, width=int(1.1 * S))
    d.ellipse(sc([(x - r * 0.75, y - r * 0.7), (x + r * 0.2, y)]), fill=BURG2)
    d.arc(sc([(x - r * 1.05, y - r * 0.6), (x + r * 1.05, y + r * 0.35)]), 160, 380, fill=BAND, width=int(2.6 * S))
    d.ellipse(sc([(x - r * 0.45, y - r * 0.6), (x - r * 0.2, y - r * 0.4)]), fill=HI)


def weed(d, rnd, cx, cy, n):
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi); l = rnd.uniform(10, 22)
        pts = [(cx, cy)]
        x, y = cx, cy
        for i in range(4):
            a += rnd.uniform(-0.4, 0.4)
            x += math.cos(a) * l / 4; y += math.sin(a) * l / 4 * 0.7
            pts.append((x, y))
        d.line(sc(pts), fill=OL, width=int(3.4 * S), joint='curve')
        d.line(sc(pts), fill=rnd.choice((WEED, WEED2)), width=int(2 * S), joint='curve')


def a():
    im, d = new(); rnd = random.Random(81)
    for (x, y, r) in ((32, 46, 7), (96, 54, 6), (88, 94, 7), (36, 92, 6)): nicker(d, x, y, r)
    heart(d, 62, 70, 22, a=0.25)
    return im


def b():
    im, d = new(); rnd = random.Random(82)
    weed(d, rnd, 64, 70, 9)
    for (x, y, r) in ((44, 60, 11), (78, 58, 12), (62, 86, 11)): burger(d, x, y, r)
    return im


def c():
    im, d = new(); rnd = random.Random(83)
    # the pod: a long woody strip with segments, split along one side
    x0, y0, x1, y1 = 14, 82, 114, 54
    ang = math.atan2(y1 - y0, x1 - x0); px, py = -math.sin(ang), math.cos(ang); w = 14
    d.polygon(sc([(x0 + px * w, y0 + py * w + 4), (x1 + px * w, y1 + py * w + 4), (x1 - px * w, y1 - py * w + 4), (x0 - px * w, y0 - py * w + 4)]), fill=SHADOW)
    d.polygon(sc([(x0 + px * w, y0 + py * w), (x1 + px * w, y1 + py * w), (x1 - px * w, y1 - py * w), (x0 - px * w, y0 - py * w)]), fill=POD, outline=OL, width=int(1.6 * S))
    d.line(sc([(x0 - px * w * 0.7, y0 - py * w * 0.7), (x1 - px * w * 0.7, y1 - py * w * 0.7)]), fill=POD2, width=int(2 * S))
    for k in range(1, 5):
        t = k / 5
        cx, cy = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        d.line(sc([(cx + px * w, cy + py * w), (cx - px * w, cy - py * w)]), fill=OL, width=int(1.2 * S))
    for t in (0.3, 0.7):
        heart(d, x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, 10, a=ang)
    return im


save(a(), 'SeaBeansA')
save(b(), 'SeaBeansB')
save(c(), 'SeaBeansC')
print('ok')
