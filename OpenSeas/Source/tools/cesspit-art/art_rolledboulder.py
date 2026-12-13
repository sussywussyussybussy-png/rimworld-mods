# Round 239 of the perfect cesspit: boulders on the hollow moon, three ways (Graphic_Random). 1x1, impassable.
#   RolledBoulder/RolledBoulderA.png  a big rounded boulder sat in a skirt of the dust it shoved up, a few chips beside it.
#   RolledBoulder/RolledBoulderB.png  a boulder split in two where it landed, the halves leant apart.
#   RolledBoulder/RolledBoulderC.png  an angular block splashed with black glass from the strike that threw it.
#   python art_rolledboulder.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'RolledBoulder')
S = 4
OL = (52, 48, 46, 255)
ROCK, ROCK2, ROCK3, ROCK4 = (150, 146, 140, 255), (112, 108, 104, 255), (190, 186, 178, 255), (88, 84, 82, 255)
DUST, DUST2 = (214, 204, 180, 230), (190, 178, 152, 200)
SHADOW = (40, 36, 34, 110)
GLASS, GLASS2 = (34, 32, 40, 255), (110, 120, 150, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, r, n, rnd, jag=0.12, sq=0.85):
    pts = []
    for k in range(n):
        a = 2 * math.pi * k / n + rnd.uniform(-0.12, 0.12)
        rr = r * rnd.uniform(1 - jag, 1 + jag)
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * sq))
    return pts


def rock(d, pts, rnd, light=(-0.6, -0.8)):
    # a stone: outline, a shaded underside, a lit face, a couple of cracks and pits
    cx = sum(x for x, _ in pts) / len(pts)
    cy = sum(y for _, y in pts) / len(pts)
    d.polygon(sc([(x + 4, y + 5) for x, y in pts]), fill=SHADOW)
    d.polygon(sc(pts), fill=ROCK2, outline=OL, width=int(1.8 * S))
    lit = [(cx + (x - cx) * 0.78 + light[0] * 3, cy + (y - cy) * 0.72 + light[1] * 3) for x, y in pts]
    d.polygon(sc(lit), fill=ROCK)
    top = [(cx + (x - cx) * 0.38 + light[0] * 8, cy + (y - cy) * 0.32 + light[1] * 7) for x, y in pts]
    d.polygon(sc(top), fill=ROCK3)
    w = max(x for x, _ in pts) - min(x for x, _ in pts)
    for _ in range(3):
        px, py = cx + rnd.uniform(-0.3, 0.3) * w, cy + rnd.uniform(-0.2, 0.3) * w
        rr = rnd.uniform(1.2, 2.4)
        d.ellipse(sc([(px - rr, py - rr * 0.8), (px + rr, py + rr * 0.8)]), fill=ROCK4)
    x0, y0 = cx + rnd.uniform(-0.1, 0.2) * w, cy - 0.3 * w
    d.line(sc([(x0, y0), (x0 + 3, y0 + 6), (x0 + 1, y0 + 12)]), fill=OL, width=int(1.2 * S))


def chip(d, x, y, r, rnd):
    pts = blob(x, y, r, 6, rnd, 0.2)
    d.polygon(sc([(px + 1.5, py + 2) for px, py in pts]), fill=SHADOW)
    d.polygon(sc(pts), fill=ROCK, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.6), (x, y - r * 0.1)]), fill=ROCK3)


def skirt(d, cx, cy, rx, ry):
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=DUST2)
    d.ellipse(sc([(cx - rx * 0.8, cy - ry * 0.75), (cx + rx * 0.8, cy + ry * 0.75)]), fill=DUST)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(2)
    skirt(d, 64, 80, 50, 22)
    for (x, y, r) in ((22, 90, 5), (104, 94, 4), (96, 70, 3.5)):
        chip(d, x, y, r, rnd)
    rock(d, blob(62, 62, 36, 14, rnd, 0.08), rnd)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(4)
    skirt(d, 64, 82, 52, 20)
    left = [(18, 74), (22, 48), (36, 30), (52, 26), (58, 40), (54, 62), (58, 84), (40, 92), (24, 88)]
    right = [(66, 40), (70, 26), (88, 28), (104, 42), (110, 64), (104, 86), (86, 94), (70, 90), (64, 64)]
    rock(d, right, rnd)
    rock(d, left, rnd)
    for (x, y) in ((60, 98), (64, 102), (56, 104)):
        chip(d, x, y, 3, rnd)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(6)
    skirt(d, 62, 84, 48, 20)
    block = [(24, 78), (20, 54), (34, 32), (62, 22), (90, 28), (106, 50), (102, 78), (80, 94), (46, 94)]
    rock(d, block, rnd)
    # the black glass splashed over one shoulder, and beads of it in the dust
    splash = [(70, 26), (88, 30), (100, 44), (92, 50), (84, 44), (78, 52), (70, 44), (62, 40), (58, 30)]
    d.polygon(sc(splash), fill=GLASS, outline=OL, width=int(1.2 * S))
    d.line(sc([(68, 30), (82, 34), (92, 42)]), fill=GLASS2, width=int(1.4 * S))
    for (x, y, r) in ((14, 96, 2.4), (108, 92, 2), (98, 104, 2.6), (30, 104, 1.8), (116, 80, 1.6)):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=GLASS, outline=OL, width=int(0.8 * S))
        d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x, y - r * 0.1)]), fill=GLASS2)
    return im


save(a(), 'RolledBoulderA')
save(b(), 'RolledBoulderB')
save(c(), 'RolledBoulderC')
print('ok')
