# Round 234 of the perfect cesspit: tubeworm bushes along the brine vents' rift, three ways (Graphic_Random). 1x1.
#   Tubeworms/TubewormsA.png  a bush of tall white tubes, a red plume out of the top of each.
#   Tubeworms/TubewormsB.png  a smaller clump with a pale vent crab picking about at its foot.
#   Tubeworms/TubewormsC.png  a clump with half its plumes drawn in, the tube mouths showing dark.
#   python art_tubeworms.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Tubeworms')
S = 4
OL = (26, 20, 20, 255)
TUBE, TUBE2, TUBE3 = (232, 226, 210, 255), (190, 182, 164, 255), (150, 140, 124, 255)
PLUME, PLUME2, PLUME3 = (214, 40, 48, 255), (160, 24, 36, 255), (250, 110, 110, 255)
CRUST = (150, 74, 46, 255)
CRAB, CRAB2 = (236, 226, 214, 255), (196, 184, 170, 255)
DARK = (40, 30, 30, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def tube(d, x0, y0, x1, y1, w, plume=True):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int((w + 2) * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=TUBE, width=int(w * S))
    d.line(sc([(x0 + w * 0.25, y0), (x1 + w * 0.25, y1)]), fill=TUBE2, width=int(w * 0.35 * S))
    for t in (0.25, 0.5, 0.75):   # growth rings
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        d.line(sc([(x - w / 2, y), (x + w / 2, y + 0.6)]), fill=TUBE3, width=int(0.8 * S))
    if plume:
        # a feathery red plume: a fan of fronds out of the tube's mouth
        r = w * 1.9
        for k in range(7):
            a = math.radians(-160 + k * (140 / 6))
            ex, ey = x1 + math.cos(a) * r, y1 + math.sin(a) * r * 1.1
            d.line(sc([(x1, y1), (ex, ey)]), fill=OL, width=int(3.2 * S))
        for k in range(7):
            a = math.radians(-160 + k * (140 / 6))
            ex, ey = x1 + math.cos(a) * r, y1 + math.sin(a) * r * 1.1
            d.line(sc([(x1, y1), (ex, ey)]), fill=PLUME if k % 2 else PLUME2, width=int(2 * S))
            d.ellipse(sc([(ex - 1.3, ey - 1.3), (ex + 1.3, ey + 1.3)]), fill=PLUME3)
        d.ellipse(sc([(x1 - w * 0.6, y1 - w * 0.4), (x1 + w * 0.6, y1 + w * 0.4)]), fill=PLUME, outline=OL, width=int(1 * S))
    else:
        d.ellipse(sc([(x1 - w * 0.6, y1 - w * 0.35), (x1 + w * 0.6, y1 + w * 0.35)]), fill=DARK, outline=OL, width=int(1 * S))


def foot(d, cx, cy, rx):
    rnd = random.Random(int(cx * 7))
    pts = [(cx + math.cos(2 * math.pi * i / 14) * rx * (1 + rnd.uniform(-0.1, 0.1)),
            cy + math.sin(2 * math.pi * i / 14) * rx * 0.4 * (1 + rnd.uniform(-0.1, 0.1))) for i in range(14)]
    d.polygon(sc(pts), fill=CRUST, outline=OL, width=int(1.8 * S))


def bush(seed, n, spread, h0, h1, plumes=1.0, cx=64, cy=104):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    foot(d, cx, cy, spread + 8)
    rnd = random.Random(seed)
    ts = []
    for i in range(n):
        bx = cx + rnd.uniform(-spread, spread)
        h = rnd.uniform(h0, h1)
        lean = (bx - cx) * 0.5 + rnd.uniform(-6, 6)
        ts.append((bx, cy - rnd.uniform(-2, 3), bx + lean, cy - h, rnd.uniform(3.4, 4.6), rnd.random() < plumes))
    ts.sort(key=lambda t: t[3])           # far (tall) ones first
    for (x0, y0, x1, y1, w, pl) in ts:
        tube(d, x0, y0, x1, y1, w, pl)
    return im, d


def crab(d, x, y):
    # a pale vent crab, wide and flat, claws held up in front
    for sg in (-1, 1):
        for k in range(3):
            pts = [(x + sg * 8, y + k * 2.5 - 1), (x + sg * 16, y + k * 3), (x + sg * 18, y + k * 3 + 5)]
            d.line(sc(pts), fill=OL, width=int(2.6 * S))
            d.line(sc(pts), fill=CRAB2, width=int(1.2 * S))
        arm = [(x + sg * 7, y - 3), (x + sg * 12, y - 9)]
        d.line(sc(arm), fill=OL, width=int(3.4 * S))
        d.line(sc(arm), fill=CRAB2, width=int(1.8 * S))
        d.pieslice(sc([(x + sg * 12 - 5, y - 16), (x + sg * 12 + 5, y - 6)]), 200 if sg < 0 else -20, 160 if sg < 0 else 340, fill=CRAB, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(x - 10, y - 5), (x + 10, y + 6)]), fill=CRAB, outline=OL, width=int(1.6 * S))
    d.arc(sc([(x - 6, y - 3), (x + 6, y + 4)]), 200, 340, fill=CRAB2, width=int(1 * S))


a, _ = bush(1, 13, 22, 40, 78)
save(a, 'TubewormsA')
b, d = bush(2, 8, 14, 30, 56, cx=56)
crab(d, 92, 104)
save(b, 'TubewormsB')
c, _ = bush(3, 11, 20, 34, 66, plumes=0.45)
save(c, 'TubewormsC')
print('ok')
