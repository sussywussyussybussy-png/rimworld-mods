# Round 357 of the perfect cesspit: the wishing floor's clootie thorns (Graphic_Random, 128x128).
#   ClootieThorn/ClootieThorn{A,B,C}.png  a drowned hawthorn come down with the well-sides, seen from above: black
#   crooked branches spreading from a stump, a few grey leaves, and tied all over it the clouties, strips of rag and
#   ribbon left by people wishing at the wells above, faded, all streaming the one way in the slow current.
#   One full, one small and young, one with the rags thick on it and a dropped shoe ribbon among the coins.
#   python art_clootiethorn.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
N = 128 * S
BARK = (46, 36, 32, 255)
BARK_HI = (92, 78, 66, 255)
LEAF = [(108, 122, 100, 255), (128, 140, 112, 255), (90, 104, 88, 255)]
RAGS = [(196, 52, 48), (232, 226, 210), (70, 98, 150), (204, 168, 72), (150, 70, 120), (110, 150, 104), (220, 140, 120)]
OL = (30, 22, 20, 255)


def edge_fade(im):
    px = im.load()
    w, h = im.size
    for y in range(h):
        for x in range(w):
            e = min(x, y, w - 1 - x, h - 1 - y)
            if e < 6:
                r, g, b, a = px[x, y]
                px[x, y] = (r, g, b, min(a, int(a * e / 6)))


def branch(d, rnd, x, y, a, length, width, depth, tips):
    if depth <= 0 or length < 3:
        tips.append((x, y, a))
        return
    segs = 3
    for i in range(segs):
        a += rnd.uniform(-0.35, 0.35)
        nx, ny = x + math.cos(a) * length / segs, y + math.sin(a) * length / segs
        d.line([x * S, y * S, nx * S, ny * S], fill=OL, width=int((width + 1.2) * S))
        d.line([x * S, y * S, nx * S, ny * S], fill=BARK, width=int(width * S))
        if width > 1.6:
            d.line([x * S - 0.4 * S, y * S - 0.4 * S, nx * S - 0.4 * S, ny * S - 0.4 * S], fill=BARK_HI, width=max(1, int(width * 0.3 * S)))
        x, y = nx, ny
        if rnd.random() < 0.35: tips.append((x, y, a))
    for k in (-1, 1):
        branch(d, rnd, x, y, a + k * rnd.uniform(0.35, 0.8), length * rnd.uniform(0.55, 0.75), width * 0.68, depth - 1, tips)


def rag(d, rnd, x, y, flow, col, long=False):
    # a strip of cloth knotted on at (x, y), streaming off in the current, wavering, its end frayed
    L = rnd.uniform(9, 14) * (1.4 if long else 1.0)
    w = rnd.uniform(2.2, 3.2)
    fade = rnd.uniform(0.75, 1.0)
    c = tuple(int(v * fade + 200 * (1 - fade)) for v in col) + (255,)
    pts = []
    for i in range(7):
        t = i / 6
        a = flow + math.sin(t * 5 + rnd.uniform(0, 1)) * 0.25
        pts.append((x + math.cos(a) * L * t + math.cos(a + 1.57) * math.sin(t * 6) * 1.2, y + math.sin(a) * L * t + math.sin(a + 1.57) * math.sin(t * 6) * 1.2))
    sp = [(px_ * S, py_ * S) for px_, py_ in pts]
    d.line(sp, fill=OL, width=int((w + 1.0) * S), joint='curve')
    d.line(sp, fill=c, width=int(w * S), joint='curve')
    d.ellipse([(x - 1.6) * S, (y - 1.6) * S, (x + 1.6) * S, (y + 1.6) * S], fill=c, outline=OL, width=S)    # the knot


def make(name, seed, reach, nbr, nrags, shoe=False):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy = 60, 62
    flow = rnd.uniform(-0.5, 0.2)                 # the current, one way for every rag on the tree
    # shadow
    d.ellipse([(cx - reach * 0.8 + 4) * S, (cy - reach * 0.7 + 6) * S, (cx + reach * 0.8 + 4) * S, (cy + reach * 0.7 + 6) * S], fill=(0, 0, 0, 40))
    tips = []
    for i in range(nbr):
        a = i / nbr * 2 * math.pi + rnd.uniform(-0.3, 0.3)
        branch(d, rnd, cx, cy, a, reach * rnd.uniform(0.55, 0.8), 3.6, 3, tips)
    # the stump, gnarled
    d.ellipse([(cx - 6) * S, (cy - 5.5) * S, (cx + 6) * S, (cy + 5.5) * S], fill=BARK, outline=OL, width=S)
    d.ellipse([(cx - 3.5) * S, (cy - 3.5) * S, (cx + 2) * S, (cy + 2) * S], fill=BARK_HI)
    # a few grey leaves still on, in little sprays at the tips
    for (x, y, a) in tips:
        for k in range(rnd.randint(1, 3)):
            lx, ly = x + rnd.uniform(-3, 3), y + rnd.uniform(-3, 3)
            la = rnd.uniform(0, 6.3)
            pts = [(lx + math.cos(la + q) * r * S / S, ly + math.sin(la + q) * r) for q, r in ((0, 2.6), (1.6, 1.3), (3.14, 2.6), (4.7, 1.3))]
            d.polygon([(px_ * S, py_ * S) for px_, py_ in pts], fill=rnd.choice(LEAF), outline=OL)
    # the clouties, knotted on along the branches
    rnd.shuffle(tips)
    for i in range(min(nrags, len(tips))):
        x, y, a = tips[i]
        rag(d, rnd, x, y, flow, rnd.choice(RAGS), long=rnd.random() < 0.2)
    if shoe:
        # a shoe ribbon dropped on the coins under it, curled
        x0, y0 = cx + 14, cy + 24
        pts = [(x0 + math.cos(t * 0.5) * (6 - t * 0.3), y0 + math.sin(t * 0.5) * (4 - t * 0.2)) for t in range(14)]
        d.line([(px_ * S, py_ * S) for px_, py_ in pts], fill=(220, 60, 90, 255), width=int(1.6 * S), joint='curve')
    im = im.resize((128, 128), Image.LANCZOS)
    edge_fade(im)
    os.makedirs(os.path.join(ROOT, 'ClootieThorn'), exist_ok=True)
    im.save(os.path.join(ROOT, 'ClootieThorn', name + '.png'))


make('ClootieThornA', 1, 27, 6, 20)
make('ClootieThornB', 2, 20, 5, 11)
make('ClootieThornC', 3, 26, 7, 30, shoe=True)
print('ok')
