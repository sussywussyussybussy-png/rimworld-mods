# Round 297 of the perfect cesspit: black coral on the twilight shelf, grown at the foot of the steps where the current
# comes up over the edge, three ways (Graphic_Random). 1x1.
#   BlackCoral/BlackCoralA.png  a bushy colony like a small fir, its black stems furred with pale orange polyps.
#   BlackCoral/BlackCoralB.png  three whips standing from one holdfast, two of them coiled like corkscrews.
#   BlackCoral/BlackCoralC.png  a colony broken off and lying, the tissue gone from it and the black skeleton bare and glossy.
#   python art_blackcoral.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'BlackCoral')
S = 4
OL = (16, 12, 16, 255)
BONE, BONE2, SHINE = (30, 24, 28, 255), (56, 46, 52, 255), (150, 140, 150, 255)
POLYP, POLYP2, POLYP3 = (236, 170, 110, 255), (250, 214, 160, 255), (200, 130, 86, 255)
HOLD, HOLD2 = (110, 104, 110, 255), (80, 74, 80, 255)
SHADOW = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def holdfast(d, x, y, r):
    d.ellipse(sc([(x - r * 1.6, y - r * 0.4), (x + r * 1.8, y + r * 1.4)]), fill=SHADOW)
    d.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=HOLD, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.4), (x + r * 0.2, y)]), fill=(150, 144, 150, 255))


def stem(d, pts, w):
    d.line(sc(pts), fill=OL, width=int((w + 1.8) * S), joint='curve')
    d.line(sc(pts), fill=BONE, width=int(w * S), joint='curve')


def fuzz(d, rnd, pts, r, n):
    # the living tissue: a pale sleeve over the black stem, little polyps standing off it like the bristles of a brush
    w = r * 1.4
    d.line(sc(pts), fill=OL, width=int((w + 2) * S), joint='curve')
    d.line(sc(pts), fill=POLYP3, width=int(w * S), joint='curve')
    d.line(sc([(x - w * 0.15, y - w * 0.15) for x, y in pts]), fill=POLYP, width=int(w * 0.55 * S), joint='curve')
    for k in range(n):
        i = rnd.randint(0, len(pts) - 2); t = rnd.random()
        x = pts[i][0] + (pts[i + 1][0] - pts[i][0]) * t
        y = pts[i][1] + (pts[i + 1][1] - pts[i][1]) * t
        a = rnd.uniform(0, 2 * math.pi)
        x1, y1 = x + math.cos(a) * (w * 0.5 + 1.8), y + math.sin(a) * (w * 0.5 + 1.8)
        d.line(sc([(x + math.cos(a) * w * 0.3, y + math.sin(a) * w * 0.3), (x1, y1)]), fill=POLYP2, width=int(0.8 * S))
        d.ellipse(sc([(x1 - 0.8, y1 - 0.8), (x1 + 0.8, y1 + 0.8)]), fill=POLYP2)


def a():
    im, d = new(); rnd = random.Random(21)
    holdfast(d, 64, 108, 7)
    trunk = [(64, 108), (63, 90), (65, 70), (64, 50), (64, 22)]
    stem(d, trunk, 3.2)
    arms = []
    for k in range(9):
        y = 96 - k * 8.5
        span = 34 * (1 - k / 10) + 4
        for sg in (-1, 1):
            x0 = 64 + sg * 0.5
            pts = [(x0, y), (x0 + sg * span * 0.5, y - 4 - rnd.uniform(0, 3)), (x0 + sg * span, y - 9 - rnd.uniform(0, 4))]
            stem(d, pts, 1.6)
            arms.append(pts)
    fuzz(d, rnd, trunk[1:], 2.6, 30)
    for pts in arms: fuzz(d, rnd, pts, 2.0, 12)
    return im


def b():
    im, d = new(); rnd = random.Random(22)
    holdfast(d, 62, 110, 8)
    whips = []
    # a straight whip and two corkscrews
    whips.append([(62, 110), (58, 80), (52, 50), (46, 18)])
    for (x0, lean, rad, ph) in ((64, 14, 5, 0.0), (66, 34, 4, 1.4)):
        pts = []
        for k in range(46):
            t = k / 45
            y = 110 - t * 88
            x = x0 + lean * t + math.sin(t * 22 + ph) * rad * (0.4 + t)
            pts.append((x, y))
        whips.append(pts)
    for pts in whips: stem(d, pts, 2.2)
    for pts in whips: fuzz(d, rnd, pts[(len(pts) // 8 if len(pts) > 8 else 1):], 2.2, 40)
    return im


def c():
    im, d = new(); rnd = random.Random(23)
    d.ellipse(sc([(14, 70), (118, 102)]), fill=SHADOW)
    trunk = [(18, 88), (40, 84), (66, 80), (92, 76), (110, 72)]
    stem(d, trunk, 4)
    d.line(sc([(22, 86), (108, 71)]), fill=BONE2, width=int(1.4 * S))
    for k in range(7):
        t = (k + 0.5) / 7
        x, y = 18 + 92 * t, 88 - 16 * t
        sg = 1 if k % 2 else -1
        pts = [(x, y), (x + 8, y + sg * 9), (x + 12 + rnd.uniform(0, 4), y + sg * 15)]
        stem(d, pts, 1.8)
    # the bare skeleton shines where the tissue is gone
    for k in range(6):
        t = (k + 0.3) / 6
        x, y = 18 + 92 * t, 88 - 16 * t
        d.line(sc([(x - 3, y - 1.4), (x + 3, y - 2.4)]), fill=SHINE, width=int(1 * S))
    # the snapped end: pale growth rings
    d.ellipse(sc([(12, 82), (22, 94)]), fill=BONE2, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(14.5, 85), (19.5, 91)]), outline=BONE, width=int(1 * S))
    # a few polyps still living at the tips
    fuzz(d, rnd, trunk[3:], 2.2, 10)
    return im


save(a(), 'BlackCoralA')
save(b(), 'BlackCoralB')
save(c(), 'BlackCoralC')
print('ok')
