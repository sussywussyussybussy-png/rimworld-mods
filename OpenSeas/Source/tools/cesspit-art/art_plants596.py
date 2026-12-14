# Plants round 596 (14 Dec): four more drowned places that grew nothing get a plant of their own:
#   skittle squirt (the drowned bowling alley: a solitary sea squirt, white and skittle-shaped, a round head on a narrow
#     neck over a fat body, two red bands round the neck, standing in little triangles like a set of pins, a few lying
#     knocked over),
#   petrol weed (the drowned motor garage: an iridescent red alga, Mazzaella, broad rubbery blades with a sheen of blue
#     and green and violet across them like a petrol slick on a wet forecourt),
#   pigeon plume (the drowned pigeon loft: feather duster worms, Sabella, grey tubes with crowns of feathery tentacles
#     barred slate and white like a pigeon's wing, a sheen of green and violet at the collar like a pigeon's neck),
#   wax fingers (the drowned waxworks: dead man's fingers, Alcyonium, a soft coral in lumpy pale lobes like melted
#     candles or the fingers of a wax hand, furred with tiny white polyps, drooping and dripping);
# three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants596.py <OpenSeas Textures>/Cesspit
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


# ---------------- skittle squirt
PIN, PIND, PINL = (240, 236, 226, 235), (170, 160, 150, 255), (255, 255, 252, 255)
PRED = (200, 40, 44, 255)


def pin_outline(x, y, h, ang=0.0):
    """The skittle's profile: foot, fat belly, narrow neck, round head; turned by ang about its foot."""
    prof = [(0.0, 0.16), (0.08, 0.22), (0.3, 0.27), (0.48, 0.18), (0.6, 0.1), (0.68, 0.1), (0.78, 0.15), (0.9, 0.13), (0.98, 0.06), (1.0, 0.0)]
    left = [(-w * h, -t * h) for t, w in prof]
    right = [(w * h, -t * h) for t, w in prof][::-1]
    ca, sa = math.cos(ang), math.sin(ang)
    return [(x + px * ca - py * sa, y + px * sa + py * ca) for px, py in left + right]


def skittle(im, x, y, h, ang=0.0):
    d = ImageDraw.Draw(im)
    pts = pin_outline(x, y, h, ang)
    d.polygon(sc(pts), fill=PIN, outline=OL)
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    ca, sa = math.cos(ang), math.sin(ang)

    def P(px, py): return (x + px * ca - py * sa, y + px * sa + py * ca)
    # the bands at the neck, the shading down one side, the gloss down the other
    for t in (0.6, 0.67):
        gd.line(sc([P(-0.3 * h, -t * h), P(0.3 * h, -t * h)]), fill=PRED, width=lw(h * 0.035))
    gd.polygon(sc([P(0.08 * h, 0), P(0.3 * h, 0), P(0.3 * h, -h), P(0.05 * h, -h)]), fill=PIND[:3] + (110,))
    gd.line(sc([P(-0.14 * h, -0.12 * h), P(-0.16 * h, -0.36 * h)]), fill=PINL, width=lw(h * 0.04))
    gd.line(sc([P(-0.06 * h, -0.8 * h), P(-0.07 * h, -0.9 * h)]), fill=PINL, width=lw(h * 0.03))
    clipto(im, g, pts)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), outline=OL)
    # the two siphons: one at the crown, one on the shoulder of the head
    for (px, py, r) in ((0.0, -0.99, 0.045), (0.11, -0.85, 0.035)):
        cx, cy = P(px * h, py * h)
        d.ellipse(sc([(cx - r * h, cy - r * h * 0.7), (cx + r * h, cy + r * h * 0.7)]), fill=(120, 60, 60, 255), outline=OL)


def skittles(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (214, 180, 130, 255), (176, 138, 92, 255), False)   # the maple lane
    d.line(sc([(70, 238), (186, 238)]), fill=(150, 110, 70, 255), width=lw(1.0))
    # a set standing in a triangle, the back rows higher up the picture and smaller, one or two lying knocked over
    rows = [(4, 222, 52), (3, 228, 58), (2, 234, 64), (1, 240, 70)]
    stand = []
    for n, y, h in rows:
        for k in range(n):
            x = 128 + (k - (n - 1) / 2.0) * 30
            if rnd.random() < 0.18: continue
            stand.append((y, x + rnd.uniform(-2, 2), h * rnd.uniform(0.85, 1.15)))
    down = rnd.randint(1, 2)
    for _ in range(down):
        skittle(im, rnd.uniform(84, 112), 242, 52, math.radians(rnd.choice([-80, 84])))
    for y, x, h in sorted(stand):
        skittle(im, x, y, h)
    return im


def skittles_harvest():
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    for x, y, a in ((70, 200, -70), (110, 214, -84), (150, 196, -64)):
        skittle(big, x, y, 92, math.radians(a + 90))
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- petrol weed
PW, PWD, PWL = (130, 40, 50, 255), (70, 18, 26, 255), (190, 80, 90, 255)
SHEEN = [(90, 120, 230), (60, 200, 170), (180, 90, 220), (230, 200, 90), (80, 160, 240)]


def blade(im, x, y, h, lean, wide, rnd):
    """A broad rubbery blade, rounded and lobed, with a petrol sheen across it."""
    d = ImageDraw.Draw(im)
    tip = (x + lean, y - h)
    pts = []
    for k in range(25):
        t = k / 24.0
        w = wide * math.sin(math.pi * min(1.0, t * 1.15)) ** 0.7 * (1 + 0.12 * math.sin(t * 17 + rnd.uniform(0, 3)))
        pts.append((x + lean * t - w, y - h * t))
    for k in range(24, -1, -1):
        t = k / 24.0
        w = wide * math.sin(math.pi * min(1.0, t * 1.15)) ** 0.7 * (1 + 0.12 * math.cos(t * 13 + 1))
        pts.append((x + lean * t + w, y - h * t))
    d.polygon(sc(pts), fill=PW, outline=OL)
    # the sheen: soft stripes of colour sliding across the blade
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    off = rnd.uniform(0, 30)
    for k in range(12):
        c = SHEEN[k % len(SHEEN)]
        yy = y - h * 0.05 - k * h * 0.09 - off * 0.2
        gd.line(sc([(x - wide * 1.3, yy + wide * 0.6), (x + lean * (y - yy) / h + wide * 1.3, yy - wide * 0.6)]), fill=c + (120,), width=lw(h * 0.05))
    clipto(im, g.filter(ImageFilter.GaussianBlur(2.2 * S)), pts)
    g = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(g).line(sc([(x - wide * 0.3, y - h * 0.1), (x + lean * 0.6 - wide * 0.4, y - h * 0.7)]), fill=(255, 255, 255, 110), width=lw(2.4))
    clipto(im, g.filter(ImageFilter.GaussianBlur(1.0 * S)), pts)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), outline=OL)
    stalk(d, [(x, y + 2), (x, y - 6)], PWD, 2.4)


def petrolweed(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (120, 118, 112, 255), (92, 90, 86, 255), True)   # the forecourt's concrete
    # a slick of rainbow on the concrete
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for k, c in enumerate(SHEEN):
        gd.ellipse(sc([(96 + k * 3, 228 + k * 0.8), (170 - k * 3, 242 - k * 0.8)]), outline=c + (160,), width=lw(1.6))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(0.8 * S)))
    n = rnd.randint(4, 6)
    items = [(rnd.uniform(40, 120), rnd.uniform(96, 160), rnd.uniform(-30, 30), rnd.uniform(14, 22)) for _ in range(n)]
    for h, x, lean, wide in sorted(items, key=lambda c: -c[0]):
        blade(im, x, 236, h, lean, wide, rnd)
    return im


def petrolweed_harvest():
    rnd = random.Random(5962)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    for x, y, h, lean, w in ((96, 226, 150, 40, 30), (150, 230, 130, -30, 26)):
        blade(big, x, y, h, lean, w, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- pigeon plume
SL, SLD, SLL = (130, 140, 160, 255), (70, 76, 92, 255), (200, 206, 220, 255)
NECK_G, NECK_V = (80, 170, 130, 255), (150, 90, 170, 255)
TUBE, TUBED = (150, 130, 110, 255), (90, 76, 60, 255)


def plume(im, x, y, h, lean, r, rnd):
    """A worm's tube up out of the floor and its crown of feathery tentacles spread like a fan of pigeon feathers."""
    d = ImageDraw.Draw(im)
    tx, ty = x + lean, y - h
    stalk(d, spl([(x, y), (x + lean * 0.4, y - h * 0.5), (tx, ty)], 6), TUBED, 6.0)
    stalk(d, spl([(x, y), (x + lean * 0.4, y - h * 0.5), (tx, ty)], 6), TUBE, 4.2)
    for k in range(int(h / 8)):   # the tube's sand rings
        t = (k + 0.5) / (h / 8)
        px, py = x + lean * 0.4 * t * 2 if t < 0.5 else x + lean * (0.2 + 0.8 * (t - 0.5) * 2) * 1.0, y - h * t
        d.line(sc([(px - 3, py), (px + 3, py - 1)]), fill=TUBED, width=lw(0.8))
    # the collar: the sheen of a pigeon's neck
    d.ellipse(sc([(tx - 6, ty - 3), (tx + 6, ty + 3)]), fill=NECK_G, outline=OL)
    d.arc(sc([(tx - 6, ty - 3), (tx + 6, ty + 3)]), 200, 340, fill=NECK_V, width=lw(1.6))
    # the crown, a fan of feathered tentacles opening upward, banded like a wing: the neck's sheen at the root, slate,
    # a white bar, slate, and dark tips; the tentacles' lines over it and a feathery scalloped edge
    a0, a1 = -168, -12
    def fanpts(rr, wob=0.0):
        pts = [(tx, ty)]
        for k in range(0, 41):
            a = math.radians(a0 + (a1 - a0) * k / 40.0)
            q = rr * (1 + wob * math.cos(k * math.pi / 2.0))
            pts.append((tx + math.cos(a) * q, ty + math.sin(a) * q))
        return pts
    d.polygon(sc(fanpts(r, 0.05)), fill=SLD, outline=OL)
    for rr, col in ((r * 0.86, SL), (r * 0.62, SLL), (r * 0.5, SL), (r * 0.24, NECK_V), (r * 0.16, NECK_G)):
        d.polygon(sc(fanpts(rr, 0.03)), fill=col)
    n = 13
    for k in range(n):
        a = math.radians(a0 + (a1 - a0) * (k + 0.5) / n)
        d.line(sc([(tx + math.cos(a) * r * 0.16, ty + math.sin(a) * r * 0.16), (tx + math.cos(a) * r * 1.02, ty + math.sin(a) * r * 1.02)]), fill=SLD, width=lw(1.1))
        for t in (0.35, 0.55, 0.75, 0.92):   # barbs
            bx, by = tx + math.cos(a) * r * t, ty + math.sin(a) * r * t
            for sgn in (-1, 1):
                pa = a + sgn * 0.7
                d.line(sc([(bx, by), (bx + math.cos(pa) * 2.4, by + math.sin(pa) * 2.4)]), fill=SLD, width=lw(0.6))
    d.line(sc(fanpts(r, 0.05)[1:]), fill=OL, width=lw(1.4))


def pigeonplume(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (170, 140, 90, 255), (130, 100, 60, 255), True)   # the loft's floorboards with straw and grit
    for _ in range(40):
        x, y = rnd.uniform(70, 186), rnd.uniform(226, 242)
        if ((x - 128) / 66.0) ** 2 + ((y - 234) / 11.0) ** 2 > 0.85: continue
        if rnd.random() < 0.5:
            a = rnd.uniform(0, math.pi); d.line(sc([(x, y), (x + math.cos(a) * 5, y + math.sin(a) * 1.6)]), fill=(220, 196, 120, 255), width=lw(0.8))
        else:
            d.ellipse(sc([(x - 0.8, y - 0.6), (x + 0.8, y + 0.6)]), fill=rnd.choice([(200, 200, 196, 255), (110, 100, 90, 255)]))
    n = rnd.randint(3, 5)
    items = [(rnd.uniform(50, 130), rnd.uniform(98, 158), rnd.uniform(-24, 24), rnd.uniform(30, 42)) for _ in range(n)]
    for h, x, lean, r in sorted(items, key=lambda c: -c[0]):
        plume(im, x, 236, h, lean, r, rnd)
    return im


def pigeonplume_harvest():
    rnd = random.Random(5963)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    for x, y, h, lean, r in ((90, 232, 60, -16, 44), (166, 226, 70, 12, 48)):
        plume(big, x, y, h, lean, r, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- wax fingers
WX, WXD, WXL = (238, 214, 186, 255), (190, 150, 120, 255), (255, 244, 226, 255)
VEL = (130, 24, 36, 255)


def finger(im, x, y, h, lean, w, rnd):
    """One lobe: a lumpy pale finger, thicker at the root, a knuckle or two, wax running down it."""
    d = ImageDraw.Draw(im)
    line = spl([(x, y), (x + lean * 0.3, y - h * 0.4), (x + lean * 0.75, y - h * 0.8), (x + lean, y - h)], 8)
    pts_l, pts_r = [], []
    for i, (px, py) in enumerate(line):
        t = i / float(len(line) - 1)
        ww = w * (1.0 - 0.35 * t) * (1 + 0.12 * math.sin(t * 9 + rnd.uniform(0, 0.4)))
        if i < len(line) - 1:
            dx, dy = line[i + 1][0] - px, line[i + 1][1] - py
        L = math.hypot(dx, dy) or 1
        nx, ny = -dy / L, dx / L
        pts_l.append((px + nx * ww, py + ny * ww)); pts_r.append((px - nx * ww, py - ny * ww))
    ex, ey = line[-1]
    cap = [(ex + math.cos(a) * w * 0.65, ey + math.sin(a) * w * 0.65) for a in [math.pi + k * math.pi / 8 for k in range(9)]]
    pts = pts_l + cap[::-1] + pts_r[::-1]
    d.polygon(sc(pts), fill=WX, outline=OL)
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.line(sc([(p[0] + w * 0.5, p[1]) for p in line]), fill=WXD[:3] + (150,), width=lw(w * 0.9))
    gd.line(sc([(p[0] - w * 0.35, p[1]) for p in line[2:-3]]), fill=WXL, width=lw(w * 0.35))
    clipto(im, g.filter(ImageFilter.GaussianBlur(1.6 * S)), pts)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), outline=OL)
    # the polyps: tiny white eight-armed stars all over it
    for _ in range(int(h * w / 22)):
        i = rnd.randrange(len(line))
        px, py = line[i]
        px += rnd.uniform(-w * 0.7, w * 0.7)
        r = rnd.uniform(1.0, 1.8)
        for k in range(4):
            a = k * math.pi / 4
            d.line(sc([(px - math.cos(a) * r, py - math.sin(a) * r), (px + math.cos(a) * r, py + math.sin(a) * r)]), fill=(255, 255, 255, 230), width=lw(0.5))
    # a drip of it running down, like wax off a candle
    if rnd.random() < 0.7:
        i = rnd.randrange(len(line) // 3, len(line) - 2)
        px, py = line[i]
        s = rnd.choice([-1, 1])
        dl = rnd.uniform(8, 18)
        d.line(sc([(px + s * w * 0.8, py), (px + s * w * 0.9, py + dl)]), fill=OL, width=lw(3.6))
        d.line(sc([(px + s * w * 0.8, py), (px + s * w * 0.9, py + dl)]), fill=WXL, width=lw(2.0))
        d.ellipse(sc([(px + s * w * 0.9 - 2.2, py + dl - 1), (px + s * w * 0.9 + 2.2, py + dl + 3)]), fill=WXL, outline=OL)


def waxfingers(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, VEL, (96, 14, 24, 255), False)   # the gallery's red velvet carpet
    # one or two clumps, each a stout trunk splitting into four or five fingers, like a hand coming up out of the floor
    clumps = rnd.randint(1, 2)
    for c in range(clumps):
        cx = 128 + (c - (clumps - 1) / 2.0) * 44 + rnd.uniform(-6, 6)
        n = rnd.randint(4, 5)
        fs = []
        for k in range(n):
            f = (k - (n - 1) / 2.0)
            fs.append((rnd.uniform(46, 96) * (1 - abs(f) * 0.12), cx + f * 7, f * rnd.uniform(6, 12), rnd.uniform(6.5, 9)))
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(cx - 22, 222), (cx + 22, 242)]), fill=WX, outline=OL)
        for h, x, lean, w in sorted(fs, key=lambda q: abs(q[2])):
            finger(im, x, 236, h, lean, w, rnd)
    # a puddle of wax set on the carpet
    d = ImageDraw.Draw(im)
    x = rnd.uniform(86, 170)
    d.polygon(sc([(x - 10, 240), (x - 4, 236), (x + 8, 237), (x + 12, 241), (x, 244)]), fill=WXL, outline=OL)
    return im


def waxfingers_harvest():
    rnd = random.Random(5964)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    for x, y, h, lean, w in ((80, 220, 110, 30, 16), (130, 230, 120, 10, 17), (176, 222, 100, -24, 15)):
        finger(big, x, y, h, lean, w, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


for i, L in enumerate('ABC'):
    save_plant(skittles(6610 + i), 'SkittleSquirt', L)
    save_plant(petrolweed(6620 + i), 'PetrolWeed', L)
    save_plant(pigeonplume(6630 + i), 'PigeonPlume', L)
    save_plant(waxfingers(6640 + i), 'WaxFingers', L)
save_harvest(skittles_harvest(), 'SkittleSquirt')
save_harvest(petrolweed_harvest(), 'PetrolWeed')
save_harvest(pigeonplume_harvest(), 'PigeonPlume')
save_harvest(waxfingers_harvest(), 'WaxFingers')
