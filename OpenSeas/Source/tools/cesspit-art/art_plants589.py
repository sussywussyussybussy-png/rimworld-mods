# Plants round 589 (14 Dec): four more drowned places that grew nothing get a plant of their own: marble sea grapes (the
# drowned toyshop: sea grapes' green runners and upright stalks crowded with glassy green beads, grown out of a split bag
# of marbles), suds bubble weed (the drowned launderette: heaps of glossy green single-celled bubbles like suds, on the
# black-and-white floor tiles), chalkweed (the drowned school: stiff jointed pink-and-white coralline fronds like little
# antlers, white chalk smears on the boards under them) and spiral wrack (the drowned clockworks: olive-brown fronds that
# twist like watch springs, with knobbed tips, on iron plate); three growing looks each (Plants/NAME/NAMEA..C, 256) and
# the harvest (Harvest/NAME, 128).
#   python art_plants589.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


def stalk(d, pts, col, w=2.6):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6)); d.line(sc(pts), fill=col, width=lw(w))


def base(d, col, grout=None):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    if grout:
        for x in range(70, 190, 14): d.line(sc([(x, 224), (x - 2, 244)]), fill=grout, width=lw(0.8))


def bead(d, x, y, r, col, hi):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col, outline=OL, width=lw(0.6))
    d.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.1, y - r * 0.15)]), fill=hi)


# ---------------- marble sea grapes
GR, GRD, GRL = (80, 170, 90, 255), (40, 110, 54, 255), (190, 240, 190, 255)
MARBLES = [((220, 80, 70, 255), (255, 200, 190, 255)), ((70, 120, 210, 255), (200, 220, 255, 255)), ((240, 200, 70, 255), (255, 245, 200, 255)), ((240, 240, 240, 255), (255, 255, 255, 255))]


def grapes(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 120, 90, 255), (110, 86, 62, 255))   # the toyshop's floorboards
    d.polygon(sc([(74, 236), (96, 222), (118, 226), (120, 240), (92, 244)]), fill=(170, 140, 100, 255), outline=OL)   # the split marble bag
    for _ in range(9):
        x, y = rnd.uniform(80, 180), rnd.uniform(226, 242)
        c, h = rnd.choice(MARBLES)
        bead(d, x, y, 3.2, c, h)
    stalk(d, [(70, 236), (110, 232), (150, 236), (190, 230)], GRD, 2.2)   # the creeping runner
    for k in range(rnd.randint(6, 8)):
        x = rnd.uniform(78, 182); top = rnd.uniform(90, 150); lean = rnd.uniform(-10, 10)
        pts = [(x, 234), (x + lean * 0.5, (234 + top) / 2), (x + lean, top)]
        stalk(d, pts, GRD, 1.8)
        n = int((234 - top) / 6)
        for j in range(n):   # the beads crowded up the stalk
            t = 0.2 + 0.8 * j / max(1, n - 1)
            px, py = x + lean * t, 234 + (top - 234) * t
            for s in (-1, 1):
                bead(d, px + s * rnd.uniform(3, 5), py + rnd.uniform(-1.5, 1.5), rnd.uniform(3.2, 4.2), GR, GRL)
        bead(d, x + lean, top - 3, 4.4, GR, GRL)
    return im


def grapes_harvest():
    rnd = random.Random(5891)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(4):   # a little bunch of stalks fanned from where they were cut
        a = math.radians(-120 + k * 20)
        L = 62 + rnd.uniform(-6, 6)
        x1, y1 = 60 + math.cos(a) * L, 104 + math.sin(a) * L
        stalk(d, [(60, 104), (x1, y1)], GRD, 1.6)
        for j in range(7):
            t = 0.25 + 0.75 * j / 6
            px, py = 60 + (x1 - 60) * t, 104 + (y1 - 104) * t
            for sgn in (-1, 1): bead(d, px + sgn * 3.4 * math.sin(a + math.pi / 2) * -1, py + sgn * 3.4 * math.cos(a + math.pi / 2) * -1, 3.0, GR, GRL)
        bead(d, x1, y1, 3.6, GR, GRL)
    return im


# ---------------- suds bubble weed
BU, BUD, BUL = (60, 150, 110, 230), (30, 96, 70, 255), (220, 255, 240, 255)


def suds(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(58, 222), (198, 246)]), fill=(230, 230, 226, 255), outline=OL)   # black-and-white launderette tiles
    for i in range(10):
        for j in range(2):
            if (i + j) % 2: d.rectangle(sc([(66 + i * 13, 226 + j * 8), (79 + i * 13, 234 + j * 8)]), fill=(40, 40, 44, 255))
    d.ellipse(sc([(58, 222), (198, 246)]), outline=OL, width=lw(1.2))
    # heaps of bubbles, biggest at the bottom, mounding up
    for k in range(rnd.randint(2, 3)):
        cx = rnd.uniform(90, 166); h = rnd.uniform(70, 110)
        pts = []
        for _ in range(int(h * 0.9)):
            t = rnd.random() ** 0.7
            y = 232 - t * h
            half = (1 - t) * 34 + 6
            pts.append((cx + rnd.uniform(-half, half), y, rnd.uniform(5, 10) * (1.1 - t * 0.5)))
        for x, y, r in sorted(pts, key=lambda q: -q[1]):
            d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BU, outline=BUD, width=lw(0.8))
            d.ellipse(sc([(x - r * 0.6, y - r * 0.65), (x - r * 0.15, y - r * 0.2)]), fill=BUL)
    for _ in range(14):   # a few loose suds drifting up
        x, y, r = rnd.uniform(80, 180), rnd.uniform(40, 110), rnd.uniform(1.5, 3)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(220, 240, 250, 200), width=lw(0.7))
    return im


def suds_harvest():
    rnd = random.Random(5892)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for _ in range(26):
        x, y, r = rnd.uniform(36, 92), rnd.uniform(40, 96), rnd.uniform(6, 10)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BU, outline=BUD, width=lw(0.8))
        d.ellipse(sc([(x - r * 0.6, y - r * 0.65), (x - r * 0.15, y - r * 0.2)]), fill=BUL)
    return im


# ---------------- chalkweed
CK, CKD, CKL = (232, 150, 170, 255), (170, 90, 110, 255), (252, 230, 236, 255)


def branch(d, x, y, ang, L, depth, rnd):
    # jointed: short segments, a white joint between each, forking
    if depth <= 0 or L < 4: return
    x2, y2 = x + math.cos(ang) * L, y + math.sin(ang) * L
    d.line(sc([(x, y), (x2, y2)]), fill=OL, width=lw(4.4))
    d.line(sc([(x, y), (x2, y2)]), fill=CK if depth % 2 else CKL, width=lw(3))
    d.ellipse(sc([(x2 - 1.8, y2 - 1.8), (x2 + 1.8, y2 + 1.8)]), fill=(255, 255, 255, 255), outline=CKD, width=lw(0.5))
    spread = rnd.uniform(0.3, 0.55)
    branch(d, x2, y2, ang - spread, L * 0.86, depth - 1, rnd)
    branch(d, x2, y2, ang + spread, L * 0.86, depth - 1, rnd)


def chalk(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (110, 84, 60, 255), (80, 60, 42, 255))   # the school's floorboards
    for _ in range(6):   # white chalk smears
        x, y = rnd.uniform(70, 180), rnd.uniform(226, 240)
        d.line(sc([(x, y), (x + rnd.uniform(10, 22), y + rnd.uniform(-2, 2))]), fill=(240, 240, 236, 200), width=lw(2.2))
    for k in range(rnd.randint(4, 6)):
        x = rnd.uniform(86, 170)
        branch(d, x, 234, math.radians(-90 + rnd.uniform(-20, 20)), rnd.uniform(16, 22), 5, rnd)
    return im


def chalk_harvest():
    rnd = random.Random(5893)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(3):
        branch(d, 46 + k * 16, 104, math.radians(-80 + k * 8), 13, 5, rnd)
    d.line(sc([(40, 92), (90, 96)]), fill=(230, 220, 190, 255), width=lw(2))
    return im


# ---------------- spiral wrack
WR, WRD, WRL = (130, 120, 50, 255), (80, 72, 26, 255), (176, 166, 86, 255)


def spiral_frond(d, x, y, ang, L, turns, rnd):
    # a strap frond rising and coiling tight at the end like a watch spring
    pts = []
    n = 40
    for k in range(n + 1):
        t = k / n
        if t < 0.55:
            s = t / 0.55
            pts.append((x + math.cos(ang) * L * 0.6 * s, y + math.sin(ang) * L * 0.6 * s))
        else:
            s = (t - 0.55) / 0.45
            r = L * 0.22 * (1 - s * 0.85)
            a0 = ang + math.pi / 2
            cx, cy = x + math.cos(ang) * L * 0.6 + math.cos(a0) * L * 0.22, y + math.sin(ang) * L * 0.6 + math.sin(a0) * L * 0.22
            a = a0 + math.pi + s * turns * 2 * math.pi
            pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
    d.line(sc(pts), fill=OL, width=lw(5.6), joint='curve')
    d.line(sc(pts), fill=WR, width=lw(4), joint='curve')
    d.line(sc(pts[:22]), fill=WRD, width=lw(0.8))   # the midrib
    ex, ey = pts[int(n * 0.5)]
    d.ellipse(sc([(ex - 4, ey - 3), (ex + 4, ey + 3)]), fill=WRL, outline=OL)   # a knobbed swollen receptacle


def wrack(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (90, 86, 84, 255))   # iron plate, riveted
    for x in range(72, 190, 16): d.ellipse(sc([(x - 1.6, 232), (x + 1.6, 235)]), fill=(150, 146, 140, 255))
    for k in range(rnd.randint(7, 9)):
        x = rnd.uniform(92, 164)
        spiral_frond(d, x, 234, math.radians(-90 + rnd.uniform(-22, 22)), rnd.uniform(80, 120), rnd.uniform(1.4, 2.0), rnd)
    return im


def wrack_harvest():
    rnd = random.Random(5894)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(3):
        spiral_frond(d, 46 + k * 14, 106, math.radians(-82 + k * 10), 70, 1.4, rnd)
    return im


for i, L in enumerate('ABC'):
    save_plant(grapes(5970 + i), 'MarbleGrapes', L)
    save_plant(suds(5980 + i), 'SudsBubbleWeed', L)
    save_plant(chalk(5990 + i), 'Chalkweed', L)
    save_plant(wrack(6000 + i), 'SpiralWrack', L)
save_harvest(grapes_harvest(), 'MarbleGrapes')
save_harvest(suds_harvest(), 'SudsBubbleWeed')
save_harvest(chalk_harvest(), 'Chalkweed')
save_harvest(wrack_harvest(), 'SpiralWrack')
print('ok')
