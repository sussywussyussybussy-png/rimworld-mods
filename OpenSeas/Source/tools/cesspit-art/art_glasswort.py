# Round 306 of the perfect cesspit: glasswort (samphire) on the brine lake's mud, three ways (Graphic_Random). 1x1.
#   Glasswort/GlasswortA.png  a green clump, jointed succulent stems branching like little candlesticks.
#   Glasswort/GlasswortB.png  the same gone red and purple at the tips, as it does once the salt has got into it.
#   Glasswort/GlasswortC.png  a low spreading mat of it, green at the heart and red at the rim.
#   python art_glasswort.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Glasswort')
S = 4
OL = (20, 26, 16, 255)
G1, G2, G3 = (78, 128, 56, 255), (116, 168, 74, 255), (52, 92, 40, 255)
R1, R2 = (156, 52, 64, 255), (196, 84, 86, 255)
P1 = (120, 56, 96, 255)
MUD = (0, 0, 0, 55)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def mix(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(4))


def stem(d, rnd, x, y, ang, length, depth, segs, red):
    """a jointed stem: fat beads stacked end to end, each branch splitting off at a joint, tip colour by depth"""
    out = []
    for i in range(segs):
        nx, ny = x + math.cos(ang) * length, y + math.sin(ang) * length
        t = min(1.0, (depth * 0.35 + i / max(1, segs)) * red)
        out.append((x, y, nx, ny, mix(G1, R1, t), mix(G2, R2, t), 3.4 - depth * 0.6))
        if depth < 2 and rnd.random() < 0.55:
            side = rnd.choice((-1, 1))
            out += stem(d, rnd, nx, ny, ang + side * rnd.uniform(0.5, 0.9), length * 0.85, depth + 1, max(1, segs - i - 1), red)
        x, y = nx, ny
        ang += rnd.uniform(-0.15, 0.15)
    return out


def draw_segs(d, segs):
    for (x, y, nx, ny, c, h, w) in segs:
        d.line(sc([(x, y), (nx, ny)]), fill=OL, width=int((w + 2.2) * S))
        d.ellipse(sc([(nx - (w + 2.2) / 2, ny - (w + 2.2) / 2), (nx + (w + 2.2) / 2, ny + (w + 2.2) / 2)]), fill=OL)
    for (x, y, nx, ny, c, h, w) in segs:
        d.line(sc([(x, y), (nx, ny)]), fill=c, width=int(w * S))
        d.ellipse(sc([(nx - w / 2, ny - w / 2), (nx + w / 2, ny + w / 2)]), fill=h)


def clump(d, rnd, cx, cy, n, red, spread=1.0, l=(6.5, 8.5)):
    d.ellipse(sc([(cx - 30 * spread, cy - 6), (cx + 32 * spread, cy + 12)]), fill=MUD)
    segs = []
    for k in range(n):
        ang = -math.pi / 2 + (k - (n - 1) / 2) * 0.32 * spread + rnd.uniform(-0.12, 0.12)
        segs += stem(d, rnd, cx + rnd.uniform(-5, 5) * spread, cy, ang, rnd.uniform(*l), 0, rnd.randint(4, 6), red)
    segs.sort(key=lambda s: -s[1])
    draw_segs(d, segs)


def a():
    im, d = new(); rnd = random.Random(61)
    clump(d, rnd, 64, 104, 7, 0.15)
    return im


def b():
    im, d = new(); rnd = random.Random(62)
    clump(d, rnd, 64, 104, 7, 1.1)
    return im


def c():
    im, d = new(); rnd = random.Random(63)
    d.ellipse(sc([(14, 58), (114, 102)]), fill=MUD)
    for (x, y, n, red) in ((40, 84, 4, 0.9), (88, 86, 4, 0.9), (64, 96, 5, 0.6), (62, 78, 4, 0.25)):
        segs = []
        for k in range(n):
            ang = -math.pi / 2 + (k - (n - 1) / 2) * 0.55 + rnd.uniform(-0.15, 0.15)
            segs += stem(d, rnd, x + rnd.uniform(-4, 4), y, ang, rnd.uniform(4.5, 6), 1, rnd.randint(3, 4), red)
        segs.sort(key=lambda s: -s[1])
        draw_segs(d, segs)
    return im


save(a(), 'GlasswortA')
save(b(), 'GlasswortB')
save(c(), 'GlasswortC')
print('ok')
