# Plants round 597 (14 Dec): the last four drowned places that grew nothing get a plant of their own:
#   chain of office (the drowned town hall: Neptune's necklace, Hormosira, strings of hollow golden-brown beads that
#     branch two by two and hang in loops off the parquet like the mayor's chain off a hook),
#   pledge bubbles (the drowned pawnshop: bubble algae, Valonia, glossy dark green spheres each a single cell, with a
#     silver sheen, growing in threes like the pawnbroker's sign),
#   inkball sponge (the drowned printworks: a black sponge in round pads on short stalks, in pairs like the printer's
#     leather ink balls, its pores ringed with ink that has stained the boards round it),
#   ticker tape weed (the drowned exchange: a thin cream ribbon kelp, Chorda, coiling up in spirals and curling over at
#     the tips, with a row of little dark marks along every ribbon like the prices on a ticker tape);
# three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants597.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def lw(w): return max(1, int(w * S))


def stalk(d, pts, col, w=2.6):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6), joint='curve'); d.line(sc(pts), fill=col, width=lw(w), joint='curve')


def spl(ps, n=8):
    out = []
    for i in range(len(ps) - 1):
        p0 = ps[max(0, i - 1)]; p1 = ps[i]; p2 = ps[i + 1]; p3 = ps[min(len(ps) - 1, i + 2)]
        for k in range(n):
            t = k / n
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t ** 3) for j in range(2)))
    out.append(ps[-1])
    return out


def base(d, col, lines=None, horizontal=False):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    if lines:
        if horizontal:
            for y in range(226, 244, 5): d.line(sc([(66, y), (190, y)]), fill=lines, width=lw(0.8))
        else:
            for x in range(70, 190, 14): d.line(sc([(x, 224), (x - 2, 244)]), fill=lines, width=lw(0.8))


def clipto(im, layer, pts):
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    layer.putalpha(ImageChops.multiply(layer.split()[3], m))
    im.alpha_composite(layer)


def ball(d, x, y, r, col, dark, light, rim=1.2):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=dark, outline=OL, width=lw(rim))
    d.ellipse(sc([(x - r * 0.86, y - r * 0.92), (x + r * 0.7, y + r * 0.6)]), fill=col)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.65), (x - r * 0.1, y - r * 0.25)]), fill=light)


# ---------------- chain of office
GB, GBD, GBL = (186, 140, 50, 255), (112, 78, 24, 255), (246, 214, 120, 255)


def chain(d, pts, r0, rnd, depth=0):
    """A string of beads along a path, the beads shrinking at the stalk end, forking two ways at the end."""
    path = spl(pts, 10)
    L = 0.0; beads = []
    acc = r0 * 1.6
    for i in range(1, len(path)):
        (x0, y0), (x1, y1) = path[i - 1], path[i]
        acc += math.hypot(x1 - x0, y1 - y0)
        if acc >= r0 * 1.9:
            beads.append((x1, y1)); acc = 0.0
    for k, (x, y) in enumerate(beads):
        r = r0 * (0.75 + 0.25 * min(1.0, k / 2.0))
        d.line(sc([(x, y + r * 0.2), (x, y - r * 0.2)]), fill=GBD, width=lw(1.4))
        ball(d, x, y, r, GB, GBD, GBL)
    if depth < 2 and len(beads) > 1:
        ex, ey = beads[-1]
        for s in (-1, 1):
            a = math.atan2(ey - beads[-2][1], ex - beads[-2][0]) + s * rnd.uniform(0.5, 0.9)
            L2 = rnd.uniform(24, 40) / (depth + 1)
            mid = (ex + math.cos(a) * L2 * 0.5, ey + math.sin(a) * L2 * 0.5 + 6)
            end = (ex + math.cos(a) * L2, ey + math.sin(a) * L2 + L2 * 0.5)
            chain(d, [(ex, ey), mid, end], r0 * 0.88, rnd, depth + 1)


def chainofoffice(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 100, 56, 255), (110, 70, 36, 255), False)   # the town hall's parquet
    xs = [96, 128, 160] if rnd.random() < 0.6 else [104, 152]
    for k, x0 in enumerate(xs):
        x = x0 + rnd.uniform(-4, 4)
        s = -1 if x < 120 else (1 if x > 136 else rnd.choice((-1, 1)))
        top = (x + s * rnd.uniform(10, 26), rnd.uniform(80, 120))
        over = (top[0] + s * rnd.uniform(22, 34), top[1] + rnd.uniform(40, 70))   # up, then hanging over in a loop
        chain(d, [(x, 236), (x + (top[0] - x) * 0.4, 180), top, (top[0] + s * 14, top[1] + 6), over], rnd.uniform(7.0, 8.2), rnd, 2)
    return im


def chainofoffice_harvest():
    rnd = random.Random(5971)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    # a loop of it laid down like a chain of office, the medallion bead bigger at the bottom
    pts = []
    for k in range(23):
        a = math.radians(200 + k * (140 / 22.0) * 1.0)
        pts.append((128 + math.cos(a) * 90, 80 - math.sin(a) * 120))
    pts = [(128 + math.cos(math.radians(180 + k * 8.2)) * 86, 90 + math.sin(math.radians(k * 8.2)) * 110) for k in range(23)]
    for x, y in pts:
        ball(d, x, y, 8, GB, GBD, GBL)
    ball(d, 128, 214, 17, GB, GBD, GBL, 1.6)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- pledge bubbles
VG, VGD, VGL = (40, 110, 70, 255), (14, 50, 34, 255), (190, 230, 210, 255)


def trio(d, x, y, r, rnd):
    """Three bubbles hung together on a short holdfast, the way the pawnbroker's balls hang."""
    pts = [(x, y - r * 1.6), (x - r * 0.95, y), (x + r * 0.95, y)]
    d.line(sc([(x, y + r * 0.9), (x, y - r * 0.4)]), fill=(70, 80, 50, 255), width=lw(2.2))
    for k, (px, py) in enumerate(sorted(pts, key=lambda q: q[1])):
        rr = r * rnd.uniform(0.9, 1.05)
        ball(d, px, py, rr, VG, VGD, VGL, 1.4)
        d.arc(sc([(px - rr * 0.8, py - rr * 0.8), (px + rr * 0.8, py + rr * 0.8)]), 20, 120, fill=(200, 210, 220, 200), width=lw(1.2))   # the silver sheen
        d.ellipse(sc([(px + rr * 0.2, py + rr * 0.3), (px + rr * 0.45, py + rr * 0.55)]), fill=(120, 170, 140, 255))


def pledgebubbles(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (120, 90, 60, 255), (86, 62, 40, 255), True)   # the pawnshop's boards
    items = []
    for k in range(rnd.randint(3, 4)):
        items.append((rnd.uniform(140, 200), 80 + k * 30 + rnd.uniform(-6, 6), rnd.uniform(14, 19)))
    for y, x, r in sorted(items):
        stalk(d, spl([(x + rnd.uniform(-8, 8), 236), (x, (236 + y) / 2), (x, y + r * 0.6)], 5), (70, 80, 50, 255), 2.6)
        trio(d, x, y, r, rnd)
    for _ in range(4):   # odd single bubbles on the boards
        x = rnd.uniform(74, 182)
        ball(d, x, 236, rnd.uniform(5, 7), VG, VGD, VGL)
    return im


def pledgebubbles_harvest():
    rnd = random.Random(5972)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    trio(d, 92, 170, 30, rnd); trio(d, 170, 194, 26, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- inkball sponge
INK, INKD, INKL = (40, 40, 52, 255), (14, 14, 20, 255), (110, 116, 140, 255)
STEM, STEMD = (120, 100, 80, 255), (70, 56, 42, 255)


def inkball(im, x, y, h, lean, r, rnd):
    d = ImageDraw.Draw(im)
    tx, ty = x + lean, y - h
    stalk(d, spl([(x, y), (x + lean * 0.5, y - h * 0.5), (tx, ty)], 6), STEM, 5.0)
    # the pad: a domed round sponge, wider than tall, with its pores ringed paler, a sheen of wet ink across it
    pad = [(tx + math.cos(a) * r, ty - r * 0.3 + math.sin(a) * r * 0.78) for a in [k * 2 * math.pi / 28 for k in range(28)]]
    d.polygon(sc(pad), fill=INK, outline=OL)
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(tx - r * 0.8, ty - r * 1.1), (tx + r * 0.2, ty - r * 0.3)]), fill=INKL[:3] + (140,))
    gd.ellipse(sc([(tx - r * 0.2, ty), (tx + r, ty + r * 0.5)]), fill=INKD[:3] + (200,))
    clipto(im, g.filter(ImageFilter.GaussianBlur(3 * S)), pad)
    d = ImageDraw.Draw(im)
    for _ in range(int(r * 0.9)):
        a = rnd.uniform(0, 2 * math.pi); q = rnd.uniform(0, 0.8) ** 0.7
        px, py = tx + math.cos(a) * r * q, ty - r * 0.3 + math.sin(a) * r * 0.78 * q
        pr = rnd.uniform(0.9, 2.0)
        d.ellipse(sc([(px - pr, py - pr * 0.8), (px + pr, py + pr * 0.8)]), fill=INKD, outline=(90, 96, 120, 255), width=lw(0.6))
    # the leather tie round the neck, like the ball's binding
    d.line(sc([(tx - r * 0.35, ty + r * 0.4), (tx + r * 0.35, ty + r * 0.42)]), fill=(150, 110, 70, 255), width=lw(2.2))


def inkballsponge(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 130, 104, 255), (110, 92, 70, 255), False)   # the printworks' boards
    for _ in range(6):   # the ink the sponges have stained the boards with
        x, y = rnd.uniform(80, 176), rnd.uniform(228, 240)
        d.ellipse(sc([(x - 9, y - 3), (x + 9, y + 3)]), fill=(40, 40, 52, 200))
    pairs = rnd.randint(2, 3)
    items = []
    for k in range(pairs):
        x = 84 + k * (90.0 / max(1, pairs - 1)) + rnd.uniform(-8, 8)
        h = rnd.uniform(26, 64)
        items.append((h, x - 14, -10 + rnd.uniform(-6, 2), rnd.uniform(20, 25)))
        items.append((h * rnd.uniform(0.8, 1.1), x + 14, 10 + rnd.uniform(-2, 6), rnd.uniform(20, 25)))
    for h, x, lean, r in sorted(items, key=lambda c: -c[0]):
        inkball(im, x, 236, h, lean, r, rnd)
    return im


def inkballsponge_harvest():
    rnd = random.Random(5973)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    inkball(big, 96, 226, 60, -14, 30, rnd); inkball(big, 160, 230, 50, 12, 28, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- ticker tape weed
TAPE, TAPED, TAPEL = (234, 222, 186, 255), (160, 140, 100, 255), (252, 246, 226, 255)


def tape(im, x, y, h, lean, turns, rnd):
    """A thin cream ribbon coiling up in a loose spiral, curling over at the tip, printed with dark marks along it."""
    d = ImageDraw.Draw(im)
    path = []
    n = 60
    for k in range(n + 1):
        t = k / float(n)
        a = t * turns * 2 * math.pi
        amp = 7 + 5 * t
        px = x + lean * t + math.sin(a) * amp
        py = y - h * t
        path.append((px, py, math.cos(a)))
    # the curl over at the top
    ex, ey = path[-1][0], path[-1][1]
    for k in range(1, 14):
        a = -math.pi / 2 + k * 0.32 * (1 if lean >= 0 else -1)
        path.append((ex + (math.cos(a) * 9 + 0) * (1 if lean >= 0 else 1), ey + 9 + math.sin(a) * 9 - 9 + 9, 1.0))
    for i in range(1, len(path)):
        (x0, y0, f0), (x1, y1, f1) = path[i - 1], path[i]
        face = abs(f1)
        w = 1.2 + 3.2 * face
        col = TAPE if f1 >= 0 else TAPED
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=lw(w + 1.4))
        d.line(sc([(x0, y0), (x1, y1)]), fill=col, width=lw(w))
        if i % 3 == 0 and face > 0.55 and f1 >= 0:
            d.rectangle(sc([(x1 - 0.8, y1 - 0.6), (x1 + 0.8, y1 + 0.6)]), fill=(40, 40, 40, 255))


def tickertape(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (90, 120, 100, 255), (60, 86, 70, 255), True)   # the exchange's green lino
    for _ in range(5):   # dropped curls of it on the lino
        x, y = rnd.uniform(78, 178), rnd.uniform(228, 240)
        d.arc(sc([(x - 6, y - 3), (x + 6, y + 3)]), 0, 300, fill=TAPE, width=lw(1.6))
    items = [(rnd.uniform(90, 170), rnd.uniform(84, 172), rnd.uniform(-20, 20), rnd.uniform(1.6, 2.6)) for _ in range(rnd.randint(4, 6))]
    for h, x, lean, turns in sorted(items, key=lambda c: -c[0]):
        tape(im, x, 236, h, lean, turns, rnd)
    return im


def tickertape_harvest():
    rnd = random.Random(5974)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    # a coil of it, wound up like a spent roll of tape
    for k in range(9):
        r = 14 + k * 9
        d.arc(sc([(128 - r, 150 - r * 0.6), (128 + r, 150 + r * 0.6)]), 0, 360, fill=OL, width=lw(6))
        d.arc(sc([(128 - r, 150 - r * 0.6), (128 + r, 150 + r * 0.6)]), 0, 360, fill=TAPE if k % 2 else TAPEL, width=lw(4.2))
        for q in range(0, 360, 24):
            a = math.radians(q + k * 7)
            d.rectangle(sc([(128 + math.cos(a) * r - 0.9, 150 + math.sin(a) * r * 0.6 - 0.7), (128 + math.cos(a) * r + 0.9, 150 + math.sin(a) * r * 0.6 + 0.7)]), fill=(40, 40, 40, 255))
    tape(big, 190, 220, 70, 10, 1.4, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


for i, L in enumerate('ABC'):
    save_plant(chainofoffice(6650 + i), 'ChainOfOffice', L)
    save_plant(pledgebubbles(6660 + i), 'PledgeBubbles', L)
    save_plant(inkballsponge(6670 + i), 'InkballSponge', L)
    save_plant(tickertape(6680 + i), 'TickerTapeWeed', L)
save_harvest(chainofoffice_harvest(), 'ChainOfOffice')
save_harvest(pledgebubbles_harvest(), 'PledgeBubbles')
save_harvest(inkballsponge_harvest(), 'InkballSponge')
save_harvest(tickertape_harvest(), 'TickerTapeWeed')
