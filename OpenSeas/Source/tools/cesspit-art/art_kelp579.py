# Round 579 of the perfect cesspit: the kelp cathedral's sunk kelp cutters, the bales along their swaths, and the bull
# kelp at the transept's doors (PitPlacesG.cs, KelpLayout).
#   KelpCutterHull  a flat rusted barge seen from above, a wheelhouse at the stern with its glass gone, a conveyor up the
#                   middle heaped with cut blades, the cutter bar of reaping teeth lowered out in front (drawn 3x3)
#   KelpBale        a square bale of pressed kelp tied twice round with wire, dark and slick outside, gold where torn
#   BullKelpBells   a whip of stalk up from a holdfast, a bunch of round golden floats like bells at its top, blades
#                   streaming off them
#   128x128 each, drawn at 4x and brought down.
#   python art_kelp579.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (18, 20, 16, 255)
RUST, RUSTD, RUSTL = (150, 82, 46, 255), (96, 50, 30, 255), (190, 116, 66, 255)
KELP, KELPD, KELPL = (176, 132, 40, 255), (112, 80, 26, 255), (222, 182, 80, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def poly(d, pts, fill, w=1.4):
    d.polygon(sc(pts), fill=OL); d.line(sc(pts + [pts[0]]), fill=OL, width=lw(w * 2))
    d.polygon(sc(pts), fill=fill)


def shadow(im, box, blur=3, a=110):
    s = new(); ImageDraw.Draw(s).ellipse(sc([box[:2], box[2:]]), fill=(0, 0, 0, a))
    im.alpha_composite(s.filter(ImageFilter.GaussianBlur(blur * S)))


def blade(d, pts, w, col=KELP):
    d.line(sc(pts), fill=OL, width=lw(w + 1.2), joint='curve')
    d.line(sc(pts), fill=col, width=lw(w), joint='curve')


def spline(ps, n=8):
    out = []
    for i in range(len(ps) - 1):
        p0 = ps[max(i - 1, 0)]; p1 = ps[i]; p2 = ps[i + 1]; p3 = ps[min(i + 2, len(ps) - 1)]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * (2 * p1[j] + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in range(2)))
    out.append(ps[-1])
    return out


def cutter():
    rnd = random.Random(5791)
    im = new()
    shadow(im, (18, 20, 116, 120), 4, 120)
    d = ImageDraw.Draw(im)
    # the cutter bar out in front (at the top), lowered: a long beam with a row of reaping teeth
    poly(d, [(14, 10), (114, 10), (114, 18), (14, 18)], (120, 120, 116, 255))
    for k in range(17):
        x = 16 + k * 6
        poly(d, [(x, 10), (x + 3, 3), (x + 6, 10)], (196, 196, 188, 255), 0.8)
    for x in (44, 84):                                                      # the arms that hold it
        poly(d, [(x - 3, 16), (x + 3, 16), (x + 3, 30), (x - 3, 30)], RUSTD)
    # the hull, broad and flat, a little blunt at both ends
    hull = [(26, 28), (102, 28), (110, 36), (110, 112), (102, 120), (26, 120), (18, 112), (18, 36)]
    poly(d, hull, RUST, 1.6)
    d.polygon(sc([(24, 34), (104, 34), (104, 114), (24, 114)]), fill=RUSTD)       # the deck, below the gunwale
    d.line(sc([(22, 32), (106, 32)]), fill=RUSTL, width=lw(1.2))
    for _ in range(90):                                                     # rust blooms and scale
        x, y = rnd.uniform(22, 106), rnd.uniform(30, 118)
        r = rnd.uniform(0.8, 2.6)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice([RUST, RUSTL, (120, 64, 38, 255), (84, 96, 70, 255)]))
    # the conveyor up the middle, heaped with cut blades
    poly(d, [(50, 30), (78, 30), (78, 86), (50, 86)], (70, 66, 60, 255), 1.0)
    for y in range(33, 85, 4): d.line(sc([(51, y), (77, y)]), fill=(96, 92, 84, 255), width=lw(0.8))
    for k in range(22):
        y = rnd.uniform(34, 82); x = rnd.uniform(52, 72)
        pts = [(x, y), (x + rnd.uniform(-3, 3), y + rnd.uniform(4, 8)), (x + rnd.uniform(-5, 5), y + rnd.uniform(8, 14))]
        blade(d, spline(pts, 4), rnd.uniform(2.2, 3.4), rnd.choice([KELP, KELPL, KELPD]))
    # bollards and a coil of wire on deck
    for (x, y) in ((30, 40), (98, 40), (30, 106), (98, 106)):
        d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=(70, 70, 66, 255), outline=OL, width=lw(1))
    d.ellipse(sc([(30, 60), (44, 74)]), outline=(150, 150, 140, 255), width=lw(1.6))
    d.ellipse(sc([(33, 63), (41, 71)]), outline=(120, 120, 112, 255), width=lw(1.2))
    # the wheelhouse at the stern, its glass gone
    poly(d, [(46, 92), (82, 92), (82, 116), (46, 116)], (176, 170, 150, 255), 1.4)
    d.rectangle(sc([(49, 95), (79, 113)]), fill=(120, 112, 96, 255))
    for x in (50, 60, 70):
        d.rectangle(sc([(x, 94), (x + 8, 97)]), fill=(30, 40, 44, 255))      # empty window frames
    d.line(sc([(64, 100), (64, 110)]), fill=(80, 72, 60, 255), width=lw(1))
    d.ellipse(sc([(58, 101), (70, 113)]), outline=(60, 50, 40, 255), width=lw(1.6))     # the wheel
    # kelp grown over the gunwale on one side
    for k in range(5):
        y0 = 44 + k * 14
        blade(d, spline([(16, y0), (20, y0 + 4), (26, y0 + 6), (30, y0 + 12)], 5), 2.6, rnd.choice([KELP, KELPD]))
    save(im, 'KelpCutterHull')


def bale():
    rnd = random.Random(5792)
    im = new()
    shadow(im, (16, 84, 116, 120), 3, 120)
    d = ImageDraw.Draw(im)
    # a squat block seen a little from above: top face and front face
    top = [(24, 34), (100, 26), (114, 44), (36, 54)]
    front = [(36, 54), (114, 44), (112, 100), (36, 112)]
    left = [(24, 34), (36, 54), (36, 112), (22, 92)]
    poly(d, front, (64, 58, 30, 255))
    poly(d, left, (50, 44, 24, 255))
    poly(d, top, (88, 76, 36, 255))
    # pressed blades, the folds showing on the faces
    for k in range(9):
        y0 = 60 + k * 5.6
        d.line(sc(spline([(38, y0 - 1), (60, y0 + 1), (88, y0 - 2), (112, y0 - 3)], 5)), fill=(40, 36, 20, 255), width=lw(0.9))
    for k in range(7):
        t = k / 6
        d.line(sc([(26 + t * 72, 36 - t * 8 + 2), (38 + t * 72, 52 - t * 8)]), fill=(110, 96, 46, 255), width=lw(0.9))
    # torn at a corner: gold inside
    tear = [(80, 66), (96, 62), (100, 80), (86, 86)]
    d.polygon(sc(tear), fill=KELPL, outline=OL)
    for k in range(4): d.line(sc([(84 + k * 3, 66), (86 + k * 3, 82)]), fill=KELP, width=lw(1))
    # the wire, twice round
    for x0, x1 in ((54, 52), (84, 86)):
        d.line(sc([(x0 - 14, 31 + (x0 - 54) * 0.0), (x0, 50 - (x0 - 54) * 0.11)]), fill=OL, width=lw(2.4))
        d.line(sc([(x0 - 14, 31), (x0, 50 - (x0 - 54) * 0.11)]), fill=(180, 180, 170, 255), width=lw(1.2))
        d.line(sc([(x0, 50 - (x0 - 54) * 0.11), (x1, 108 - (x0 - 54) * 0.1)]), fill=OL, width=lw(2.4))
        d.line(sc([(x0, 50 - (x0 - 54) * 0.11), (x1, 108 - (x0 - 54) * 0.1)]), fill=(180, 180, 170, 255), width=lw(1.2))
    # a few blades loose off it, and a float
    for k in range(3):
        x = 40 + k * 26
        blade(d, spline([(x, 110), (x + 6, 116), (x + 14, 118)], 4), 3, rnd.choice([KELP, KELPD]))
    d.ellipse(sc([(100, 100), (112, 112)]), fill=KELPL, outline=OL, width=lw(1.2))
    save(im, 'KelpBale')


def bells():
    rnd = random.Random(5793)
    im = new()
    shadow(im, (30, 96, 98, 122), 3, 110)
    d = ImageDraw.Draw(im)
    # the holdfast, a knot of roots on the floor
    for k in range(9):
        a = math.radians(200 + k * 17)
        blade(d, spline([(64, 108), (64 + math.cos(a) * 10, 110 - math.sin(a) * 4), (64 + math.cos(a) * 20, 114 - math.sin(a) * 2)], 4), 2.4, (120, 96, 50, 255))
    # the stalk, a whip up to the bunch
    stalk = spline([(64, 108), (60, 90), (66, 70), (62, 54)], 8)
    blade(d, stalk, 5.0, (150, 112, 44, 255))
    # the blades streaming off the floats to the right, on the current, behind them
    for k in range(7):
        y0 = 24 + k * 6
        pts = spline([(70, y0 + 12), (90, y0 + 6 + k), (108, y0 + 12 + k * 1.4), (124, y0 + 8 + k * 2)], 6)
        blade(d, pts, 4.2 - k * 0.2, rnd.choice([KELP, KELPD, KELPL]))
    # the floats, round, like bells, lit through
    floats = [(52, 34, 13), (74, 30, 12), (62, 50, 11), (40, 52, 9), (84, 48, 9), (60, 18, 9)]
    glow = new(); gd = ImageDraw.Draw(glow)
    for (x, y, r) in floats: gd.ellipse(sc([(x - r * 1.5, y - r * 1.5), (x + r * 1.5, y + r * 1.5)]), fill=(255, 200, 100, 70))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(5 * S)))
    d = ImageDraw.Draw(im)
    for (x, y, r) in sorted(floats, key=lambda f: f[1]):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(214, 160, 60, 255), outline=OL, width=lw(1.4))
        d.ellipse(sc([(x - r * 0.75, y - r * 0.7), (x + r * 0.6, y + r * 0.6)]), fill=(240, 196, 96, 255))
        d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.05, y - r * 0.2)]), fill=(255, 240, 190, 255))
        d.arc(sc([(x - r * 0.9, y - r * 0.2), (x + r * 0.9, y + r * 1.0)]), 20, 160, fill=(150, 100, 36, 255), width=lw(1.2))   # a bell's lip
    save(im, 'BullKelpBells')


cutter()
bale()
bells()
print('ok')
