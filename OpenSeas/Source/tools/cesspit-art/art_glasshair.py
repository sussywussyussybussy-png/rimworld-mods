# Round 318 of the perfect cesspit: glass hair in the lava gardens, the threads of gold glass the wind spins off the
# fire lake's spray and drifts into the lee of whatever stands, three ways (Graphic_Random). 1x1.
#   GlassHair/GlassHairA.png  a tangled tuft, like a bird's nest of gold wire, a few tears of glass at the ends.
#   GlassHair/GlassHairB.png  a long drift of it combed out by the wind across the glass.
#   GlassHair/GlassHairC.png  a tuft caught against a black stone, streaming out behind it.
#   python art_glasshair.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'GlassHair')
S = 4
OL = (36, 24, 10, 255)
GOLD = [(214, 164, 60, 255), (236, 196, 96, 255), (176, 124, 44, 255), (250, 226, 150, 255)]
TEAR, TEAR2 = (40, 34, 30, 255), (120, 110, 100, 255)
ROCK, ROCK2 = (40, 38, 44, 255), (72, 70, 80, 255)
SHADOW = (0, 0, 0, 50)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def thread(rnd, x, y, ang, l, curl):
    pts = [(x, y)]
    for s in range(10):
        ang += rnd.uniform(-curl, curl)
        x += math.cos(ang) * l / 10; y += math.sin(ang) * l / 10 * 0.75
        pts.append((x, y))
    return pts


def draw_threads(d, rnd, threads, tears=0):
    for pts in threads:
        d.line(sc(pts), fill=OL, width=int(1.8 * S), joint='curve')
    for pts in threads:
        d.line(sc(pts), fill=rnd.choice(GOLD), width=int(0.8 * S), joint='curve')
    for pts in rnd.sample(threads, min(tears, len(threads))):
        x, y = pts[-1]
        d.ellipse(sc([(x - 1.8, y - 1.4), (x + 1.8, y + 1.6)]), fill=TEAR, outline=OL, width=S)
        d.ellipse(sc([(x - 0.9, y - 0.9), (x, y)]), fill=TEAR2)


def a():
    im, d = new(); rnd = random.Random(1)
    d.ellipse(sc([(30, 56), (100, 96)]), fill=SHADOW)
    ts = []
    for k in range(70):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(0, 18)
        ts.append(thread(rnd, 64 + math.cos(a) * r, 72 + math.sin(a) * r * 0.6, rnd.uniform(0, 2 * math.pi), rnd.uniform(16, 34), 0.9))
    draw_threads(d, rnd, ts, tears=6)
    return im


def b():
    im, d = new(); rnd = random.Random(2)
    d.ellipse(sc([(14, 62), (116, 92)]), fill=SHADOW)
    ts = []
    for k in range(80):
        x0 = rnd.uniform(14, 70); y0 = rnd.uniform(64, 86)
        ts.append(thread(rnd, x0, y0, rnd.uniform(-0.35, 0.25), rnd.uniform(22, 50), 0.35))
    draw_threads(d, rnd, ts, tears=8)
    return im


def c():
    im, d = new(); rnd = random.Random(3)
    d.ellipse(sc([(18, 66), (108, 96)]), fill=SHADOW)
    ts = []
    for k in range(60):
        ts.append(thread(rnd, rnd.uniform(36, 46), rnd.uniform(62, 86), rnd.uniform(-0.4, 0.3), rnd.uniform(26, 60), 0.4))
    draw_threads(d, rnd, ts, tears=5)
    # the stone it caught against, drawn over the roots of the tuft
    pts = [(18, 74), (24, 60), (36, 54), (46, 60), (48, 76), (40, 88), (26, 88)]
    d.polygon(sc(pts), fill=ROCK, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(24, 64), (34, 58), (40, 62), (32, 70)]), fill=ROCK2)
    ts2 = [thread(rnd, rnd.uniform(40, 48), rnd.uniform(62, 84), rnd.uniform(-0.3, 0.3), rnd.uniform(10, 22), 0.5) for k in range(14)]
    draw_threads(d, rnd, ts2)
    return im


save(a(), 'GlassHairA')
save(b(), 'GlassHairB')
save(c(), 'GlassHairC')
print('ok')
