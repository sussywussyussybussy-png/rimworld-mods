# Round 583 (14 Dec): the drowned bakery's dough mixer (a big iron mixing machine, 2x2: a deep steel bowl on a cast
# frame, the dough hook in it and a mound of dough wound round it, the gear housing and the drive wheel), its faggot
# stacks (bundles of brushwood tied with withies, stacked by the side ovens for firing them) and its bakers' barrows
# (a two-wheeled handcart with a wicker basket of loaves under a cloth). Seen from above. The mixer is drawn at 128 for
# a drawSize of 2.5, the others at 128 for 1.4.
#   python art_bakery583.py <OpenSeas Textures>/Cesspit/Features
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (24, 20, 18, 255)
IRON, IRONL, IROND = (70, 78, 86, 255), (120, 130, 138, 255), (40, 44, 50, 255)
STEEL, STEELL = (168, 176, 184, 255), (214, 220, 226, 255)
DOUGH, DOUGHL, DOUGHD = (238, 222, 186, 255), (252, 244, 222, 255), (204, 182, 140, 255)
FLOUR = (250, 248, 242, 110)
TWIG, TWIGL, TWIGD = (128, 92, 56, 255), (168, 128, 82, 255), (84, 58, 34, 255)
WITHY = (186, 160, 96, 255)
WOOD, WOODL, WOODD = (150, 104, 60, 255), (190, 142, 90, 255), (98, 64, 34, 255)
WICK, WICKL, WICKD = (196, 160, 92, 255), (226, 196, 132, 255), (140, 108, 58, 255)
CLOTH, CLOTHD = (236, 232, 224, 255), (196, 190, 180, 255)
CRUST, CRUSTL = (186, 118, 52, 255), (222, 164, 88, 255)
RED = (176, 48, 40, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def shadow(im, box, blur=3, a=90):
    s = new(); ImageDraw.Draw(s).ellipse(sc([box[:2], box[2:]]), fill=(0, 0, 0, a))
    im.alpha_composite(s.filter(ImageFilter.GaussianBlur(blur * S)))


def rshadow(im, box, blur=3, a=90):
    s = new(); ImageDraw.Draw(s).rounded_rectangle(sc([box[:2], box[2:]]), radius=6 * S, fill=(0, 0, 0, a))
    im.alpha_composite(s.filter(ImageFilter.GaussianBlur(blur * S)))


def flour(im, rnd, n, box):
    s = new(); d = ImageDraw.Draw(s)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3]); r = rnd.uniform(0.6, 2.0)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=FLOUR)
    im.alpha_composite(s.filter(ImageFilter.GaussianBlur(0.8 * S)))


def mixer():
    rnd = random.Random(5831)
    im = new()
    rshadow(im, (14, 18, 120, 122), 4, 110)
    d = ImageDraw.Draw(im)
    # the cast frame: a heavy base plate with feet at the corners
    d.rounded_rectangle(sc([(14, 16), (114, 116)]), radius=8 * S, fill=IRON, outline=OL, width=lw(1.2))
    d.rounded_rectangle(sc([(18, 20), (110, 112)]), radius=6 * S, outline=IRONL, width=lw(0.8))
    for cx, cy in ((22, 24), (106, 24), (22, 108), (106, 108)):
        d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=IROND, outline=OL, width=lw(0.6))
        d.ellipse(sc([(cx - 1.5, cy - 1.5), (cx + 1.5, cy + 1.5)]), fill=IRONL)
    # the gear housing along the back (north), with the drive wheel at its east end
    d.rounded_rectangle(sc([(26, 12), (96, 34)]), radius=5 * S, fill=IRONL, outline=OL, width=lw(1))
    d.rectangle(sc([(30, 18), (92, 22)]), fill=IRON)
    for x in range(34, 92, 8): d.line(sc([(x, 26), (x, 31)]), fill=IROND, width=lw(0.8))
    wx, wy, wr = 104, 26, 15
    d.ellipse(sc([(wx - wr, wy - wr), (wx + wr, wy + wr)]), fill=IRON, outline=OL, width=lw(1.2))
    d.ellipse(sc([(wx - wr + 3, wy - wr + 3), (wx + wr - 3, wy + wr - 3)]), outline=IRONL, width=lw(0.8))
    for k in range(6):
        a = k * math.pi / 3 + 0.3
        d.line(sc([(wx, wy), (wx + math.cos(a) * (wr - 3), wy + math.sin(a) * (wr - 3))]), fill=IRONL, width=lw(1.6))
    d.ellipse(sc([(wx - 4, wy - 4), (wx + 4, wy + 4)]), fill=IROND, outline=OL, width=lw(0.6))
    for k in range(20):   # the cogs round its rim
        a = k * math.pi / 10
        d.line(sc([(wx + math.cos(a) * wr, wy + math.sin(a) * wr), (wx + math.cos(a) * (wr + 2.4), wy + math.sin(a) * (wr + 2.4))]), fill=OL, width=lw(1.6))
    # the bowl: deep, steel, its rim catching the light
    bx, by, br = 62, 72, 38
    d.ellipse(sc([(bx - br, by - br), (bx + br, by + br)]), fill=STEEL, outline=OL, width=lw(1.4))
    d.ellipse(sc([(bx - br + 4, by - br + 4), (bx + br - 4, by + br - 4)]), fill=IROND, outline=STEELL, width=lw(1))
    d.arc(sc([(bx - br + 1.5, by - br + 1.5), (bx + br - 1.5, by + br - 1.5)]), 200, 320, fill=STEELL, width=lw(2))
    # the dough, a big pale mound wound round the hook, slumping to one side
    dough = [(bx - 22, by + 6), (bx - 26, by - 8), (bx - 14, by - 24), (bx + 4, by - 26), (bx + 22, by - 16), (bx + 28, by + 2), (bx + 20, by + 20), (bx + 2, by + 28), (bx - 16, by + 22)]
    d.polygon(sc(dough), fill=DOUGH, outline=DOUGHD)
    for k in range(5):   # the folds, spiralling where the hook turned it
        r0 = 6 + k * 4.4
        d.arc(sc([(bx - r0, by - r0 * 0.9), (bx + r0, by + r0 * 0.9)]), 20 + k * 50, 160 + k * 50, fill=DOUGHD, width=lw(0.9))
    d.ellipse(sc([(bx - 16, by - 18), (bx - 2, by - 8)]), fill=DOUGHL)
    # the dough hook coming down from the housing, a bent steel bar
    hook = [(bx + 2, 30), (bx + 2, by - 6), (bx - 4, by + 2), (bx - 12, by + 4), (bx - 16, by - 2)]
    d.line(sc(hook), fill=OL, width=lw(4.2), joint='curve')
    d.line(sc(hook), fill=STEELL, width=lw(2.4), joint='curve')
    d.ellipse(sc([(bx - 3, 26), (bx + 7, 36)]), fill=IRON, outline=OL, width=lw(0.8))
    # the bowl crank on the west side
    d.line(sc([(bx - br, by), (bx - br - 10, by)]), fill=OL, width=lw(3.4))
    d.line(sc([(bx - br, by), (bx - br - 10, by)]), fill=IRONL, width=lw(1.8))
    d.ellipse(sc([(bx - br - 14, by - 4), (bx - br - 6, by + 4)]), fill=WOOD, outline=OL, width=lw(0.8))
    flour(im, rnd, 60, (18, 40, 114, 116))
    save(im, 'DoughMixer')


def faggot(d, x, y, a, ln, rnd):
    """One bundle of brushwood, seen from above, lying along angle a, tied twice with withies."""
    ux, uy = math.cos(a), math.sin(a); px, py = -uy, ux
    w = 7.5
    for k in range(16):   # the twigs
        o = rnd.uniform(-w, w) * (1 - 0.15 * rnd.random())
        l0, l1 = -ln / 2 - rnd.uniform(0, 5), ln / 2 + rnd.uniform(0, 6)
        bend = rnd.uniform(-2.5, 2.5)
        pts = [(x + ux * l0 + px * o, y + uy * l0 + py * o), (x + px * (o + bend), y + py * (o + bend)), (x + ux * l1 + px * (o * 1.25), y + uy * l1 + py * (o * 1.25))]
        col = rnd.choice([TWIG, TWIGL, TWIGD, TWIG])
        d.line(sc(pts), fill=OL, width=lw(2.4))
        d.line(sc(pts), fill=col, width=lw(1.4))
        if rnd.random() < 0.5:   # a side spray at the brush end
            bx, by = pts[2]
            s = rnd.choice((-1, 1))
            d.line(sc([(bx - ux * 4, by - uy * 4), (bx + ux * 2 + px * s * 4, by + uy * 2 + py * s * 4)]), fill=TWIGD, width=lw(0.8))
    for t in (-ln * 0.22, ln * 0.18):   # the two withy ties
        cx, cy = x + ux * t, y + uy * t
        d.line(sc([(cx + px * (w + 1.5), cy + py * (w + 1.5)), (cx - px * (w + 1.5), cy - py * (w + 1.5))]), fill=OL, width=lw(2.6))
        d.line(sc([(cx + px * (w + 1.5), cy + py * (w + 1.5)), (cx - px * (w + 1.5), cy - py * (w + 1.5))]), fill=WITHY, width=lw(1.5))


def faggots():
    rnd = random.Random(5832)
    im = new()
    shadow(im, (10, 22, 118, 118), 3, 100)
    d = ImageDraw.Draw(im)
    # a stack of five bundles, three below and two laid crosswise above
    for x, y, a in ((64, 98, 0.05), (64, 80, -0.04), (64, 62, 0.06)):
        faggot(d, x, y, a, 74, rnd)
    for x, y, a in ((48, 50, 1.45), (82, 52, 1.65)):
        faggot(d, x, y, a, 62, rnd)
    # an axe-cut log end and a scatter of fallen twigs and ash
    for _ in range(10):
        x, y = rnd.uniform(14, 114), rnd.uniform(104, 120); a = rnd.uniform(0, math.pi); l = rnd.uniform(4, 10)
        d.line(sc([(x, y), (x + math.cos(a) * l, y + math.sin(a) * l)]), fill=TWIGD, width=lw(1))
    save(im, 'FaggotStack')


def loaf(d, x, y, a, l, w):
    ux, uy = math.cos(a), math.sin(a); px, py = -uy, ux
    pts = [(x + ux * l * math.cos(t) + px * w * math.sin(t), y + uy * l * math.cos(t) + py * w * math.sin(t)) for t in [k * math.pi / 10 for k in range(20)]]
    d.polygon(sc(pts), fill=CRUST, outline=OL)
    for k in (-0.45, 0, 0.45):   # the slashes split along the top
        cx, cy = x + ux * l * k, y + uy * l * k
        d.line(sc([(cx + px * w * 0.6 - ux * 2, cy + py * w * 0.6 - uy * 2), (cx - px * w * 0.6 + ux * 2, cy - py * w * 0.6 + uy * 2)]), fill=CRUSTL, width=lw(1.4))


def barrow():
    rnd = random.Random(5833)
    im = new()
    shadow(im, (12, 26, 116, 112), 3, 100)
    d = ImageDraw.Draw(im)
    # the shafts, running out west to the handles
    for y in (40, 96):
        d.line(sc([(30, y), (6, y + (6 if y < 60 else -6))]), fill=OL, width=lw(4))
        d.line(sc([(30, y), (6, y + (6 if y < 60 else -6))]), fill=WOODL, width=lw(2.4))
    # the two wheels either side, seen edge-on from above as long ovals with spokes showing
    for y in (24, 112):
        d.rounded_rectangle(sc([(62, y - 5), (100, y + 5)]), radius=4 * S, fill=WOODD, outline=OL, width=lw(1))
        for x in range(66, 98, 6): d.line(sc([(x, y - 4), (x, y + 4)]), fill=WOOD, width=lw(1))
        d.ellipse(sc([(77, y - 3), (85, y + 3)]), fill=IRON, outline=OL, width=lw(0.6))
    # the bed and the wicker basket on it
    d.rounded_rectangle(sc([(28, 30), (114, 106)]), radius=4 * S, fill=WOOD, outline=OL, width=lw(1.2))
    d.rounded_rectangle(sc([(34, 36), (108, 100)]), radius=10 * S, fill=WICK, outline=OL, width=lw(1.2))
    for k in range(9):   # the weave
        y = 40 + k * 7
        for x in range(38, 106, 8):
            d.arc(sc([(x + (4 if k % 2 else 0), y - 2), (x + 8 + (4 if k % 2 else 0), y + 3)]), 0, 180, fill=WICKD, width=lw(0.8))
    d.rounded_rectangle(sc([(34, 36), (108, 100)]), radius=10 * S, outline=WICKL, width=lw(1))
    d.rounded_rectangle(sc([(40, 42), (102, 94)]), radius=8 * S, fill=WICKD)
    # the loaves, and the cloth thrown back over half of them
    for x, y, a in ((54, 54, 0.3), (74, 50, -0.2), (92, 58, 0.5), (52, 76, -0.4), (70, 72, 0.1), (88, 80, -0.3), (62, 88, 0.2)):
        loaf(d, x, y, a, 10, 6)
    cloth = [(58, 40), (106, 40), (108, 74), (96, 82), (84, 70), (74, 78), (64, 62)]
    d.polygon(sc(cloth), fill=CLOTH, outline=OL)
    for k in range(4): d.line(sc([(62 + k * 12, 42), (68 + k * 10, 70)]), fill=CLOTHD, width=lw(0.9))
    for x in range(60, 106, 10): d.line(sc([(x, 42), (x + 6, 42)]), fill=RED, width=lw(1.6))   # its red stripe
    flour(im, rnd, 18, (36, 40, 106, 98))
    save(im, 'BakersBarrow')


mixer(); faggots(); barrow()
