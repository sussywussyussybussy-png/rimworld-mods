# Round 260 of the perfect cesspit: the unbottom's lifted slab corners, three ways (Graphic_Random). 1x1.
#   LiftedSlab/LiftedSlabA.png  a corner of black slab tipped up out of the floor, the dark under it, pale feelers coming out.
#   LiftedSlab/LiftedSlabB.png  a lifted corner with a blind white crab come half out from under it.
#   LiftedSlab/LiftedSlabC.png  a lifted corner cracked across, one shard fallen, pale shrimp-things on the wet underside.
#   python art_liftedslab.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'LiftedSlab')
S = 4
OL = (12, 10, 14, 255)
TOP, TOP2, EDGE = (70, 70, 82, 255), (96, 96, 110, 255), (44, 42, 52, 255)
DARK = (18, 16, 22, 255)
PALE, PALE2 = (236, 232, 224, 255), (196, 190, 182, 255)
WET = (120, 140, 160, 255)
SHADOW = (8, 6, 10, 110)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def slab(d, x, y, w=1.0, crack=False):
    # a thick slab in perspective, its back edge still on the floor, its front-right corner lifted, the dark under it
    P = lambda px, py: (x + px * w, y + py * w)
    back_l, back_r, front_r, front_l = P(-46, -20), P(26, -34), P(48, -26), P(-22, 0)
    ground_r = P(48, 2)
    th = 6 * w
    d.polygon(sc([P(-40, 4), P(54, 0), P(52, 8), P(-30, 10)]), fill=SHADOW)
    d.polygon(sc([front_l, ground_r, (front_r[0], front_r[1] + th), (front_l[0], front_l[1] + th)]), fill=DARK, outline=OL, width=int(1.4 * S))
    d.polygon(sc([front_l, front_r, (front_r[0], front_r[1] + th), (front_l[0], front_l[1] + th)]), fill=EDGE, outline=OL, width=int(1.6 * S))
    d.polygon(sc([back_l, back_r, front_r, front_l]), fill=TOP, outline=OL, width=int(2 * S))
    d.line(sc([P(-38, -18), P(22, -30)]), fill=TOP2, width=int(1.6 * S))
    d.line(sc([P(-16, -2), P(40, -24)]), fill=TOP2, width=int(1.2 * S))
    if crack:
        d.line(sc([P(-6, -28), P(0, -18), P(-4, -10), P(4, -4)]), fill=OL, width=int(1.6 * S))
    # pale lichen spots on the top
    for (px, py) in ((-26, -14), (8, -22), (14, -14)):
        q = P(px, py)
        d.ellipse(sc([(q[0] - 1.6 * w, q[1] - 1.1 * w), (q[0] + 1.6 * w, q[1] + 1.1 * w)]), fill=(150, 156, 140, 255))
    return P


def feelers(d, x, y, n, spread):
    for k in range(n):
        a = -spread + 2 * spread * k / max(1, n - 1)
        d.line(sc([(x, y), (x + 10 + k * 2, y + a)]), fill=PALE, width=int(1 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    P = slab(d, 62, 90)
    feelers(d, P(30, -4)[0], P(30, -4)[1], 3, 5)
    for (px, py) in ((22, -2), (26, -4)):
        q = P(px, py)
        d.ellipse(sc([(q[0] - 1, q[1] - 1), (q[0] + 1, q[1] + 1)]), fill=PALE2)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    P = slab(d, 56, 88, 0.95)
    # a blind white crab half out from under it
    cx, cy = P(34, 6)
    for sg in (-1, 1):
        for k in range(3):
            d.line(sc([(cx + sg * 4, cy - 2 + k * 2.4), (cx + sg * (12 + k * 2), cy + 4 + k * 3)]), fill=OL, width=int(2.6 * S))
            d.line(sc([(cx + sg * 4, cy - 2 + k * 2.4), (cx + sg * (12 + k * 2), cy + 4 + k * 3)]), fill=PALE2, width=int(1.2 * S))
        d.line(sc([(cx + sg * 5, cy - 4), (cx + sg * 10, cy - 10)]), fill=OL, width=int(2.6 * S))
        d.ellipse(sc([(cx + sg * 10 - 3, cy - 14), (cx + sg * 10 + 3, cy - 8)]), fill=PALE, outline=OL, width=S)
    d.ellipse(sc([(cx - 7, cy - 6), (cx + 7, cy + 6)]), fill=PALE, outline=OL, width=int(1.4 * S))
    d.arc(sc([(cx - 5, cy - 4), (cx + 5, cy + 4)]), 200, 330, fill=(255, 255, 255, 255), width=S)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    P = slab(d, 56, 84, 0.85, True)
    # the shard that broke off, lying wet side up
    d.polygon(sc([(76, 100), (108, 102), (100, 116), (72, 112)]), fill=WET, outline=OL, width=int(1.8 * S))
    d.line(sc([(80, 106), (102, 107)]), fill=(160, 180, 196, 255), width=int(1.2 * S))
    for (x, y) in ((84, 109), (95, 108)):
        d.arc(sc([(x - 4, y - 3), (x + 4, y + 3)]), 180, 360, fill=OL, width=int(2.6 * S))
        d.arc(sc([(x - 4, y - 3), (x + 4, y + 3)]), 180, 360, fill=PALE, width=int(1.4 * S))
        d.line(sc([(x + 4, y), (x + 8, y - 4)]), fill=PALE, width=S)
    q = P(28, -4)
    feelers(d, q[0], q[1], 2, 4)
    return im


save(a(), 'LiftedSlabA')
save(b(), 'LiftedSlabB')
save(c(), 'LiftedSlabC')
print('ok')
