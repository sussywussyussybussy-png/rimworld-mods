# Round 313 of the perfect cesspit: pen shells on the pearl beds' open sand, the great fan mussels that stand point-down
# in the sand held by a tuft of golden thread, three ways (Graphic_Random). 1x1.
#   PenShells/PenShellsA.png  a stand of three, gaping a little, ridged and brown.
#   PenShells/PenShellsB.png  one tall old shell crusted at the lip, a young one by it.
#   PenShells/PenShellsC.png  one torn up and lying open, the nacre inside and the gold silk spilled out of its point.
#   python art_penshells.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'PenShells')
S = 4
OL = (26, 18, 14, 255)
SH1, SH2, SH3 = (150, 92, 58, 255), (190, 128, 84, 255), (112, 66, 42, 255)
LIP = (214, 170, 120, 255)
NAC1, NAC2 = (226, 220, 236, 255), (196, 210, 226, 255)
SILK, SILK2 = (214, 168, 64, 255), (244, 206, 110, 255)
SAND = (0, 0, 0, 55)
CRUST = (176, 170, 150, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def halfw(u, w):
    if u < 0.78: return w * math.sin(u / 0.78 * math.pi / 2) ** 0.9
    return w * math.sqrt(max(0.0, 1 - ((u - 0.78) / 0.22) ** 2))


def fan(x, y, ang, l, w, skew=0.0):
    """outline of a pen shell: a long ham, point at (x, y), the broad end rounded, length l, half-width w"""
    ca, sa = math.cos(ang), math.sin(ang)
    px, py = -sa, ca
    pts = [(u * l, -halfw(u, w) * (1 + skew)) for u in [k / 24 for k in range(25)]]
    pts += [(u * l, halfw(u, w) * (1 - skew)) for u in [k / 24 for k in range(24, -1, -1)]]
    return [(x + ca * u + px * v, y + sa * u + py * v) for (u, v) in pts], (ca, sa, px, py)


def upright(d, rnd, x, y, l, w, lean=0.0, crust=False):
    # standing point-down: the shell rises from the sand at (x, y), its gape facing us a little
    ang = -math.pi / 2 + lean
    d.ellipse(sc([(x - w * 0.9, y - 2), (x + w * 1.6, y + 5)]), fill=SAND)
    pts, (ca, sa, px, py) = fan(x, y, ang, l, w)
    d.polygon(sc(pts), fill=SH1, outline=OL, width=int(1.4 * S))
    hi, _ = fan(x - px * w * 0.25, y - py * w * 0.25, ang, l * 0.92, w * 0.5)
    d.polygon(sc(hi), fill=SH2)
    def at(u, v): return (x + ca * l * u + px * w * v, y + sa * l * u + py * w * v)
    for v in (-0.6, -0.2, 0.2, 0.6):
        d.line(sc([at(0.12, v * 0.2), at(0.9, v)]), fill=SH3, width=int(1 * S))
    # the gape: the two valves parting along the broad end
    d.line(sc([at(0.45, 0.35), at(0.8, 0.5), at(0.99, 0.3)]), fill=OL, width=int(2 * S), joint='curve')
    d.line(sc([at(0.86, 0.75), at(1.0, 0.1)]), fill=LIP, width=int(1.6 * S))
    if crust:
        for k in range(7):
            cx, cy = at(rnd.uniform(0.6, 0.95), rnd.uniform(-0.8, 0.1))
            d.ellipse(sc([(cx - 2.2, cy - 1.7), (cx + 2.2, cy + 1.7)]), fill=CRUST, outline=OL, width=S)
    d.line(sc([(x - w * 0.5, y + 1), (x + w * 0.5, y + 1)]), fill=OL, width=int(1.2 * S))     # the sand line it stands in


def a():
    im, d = new(); rnd = random.Random(51)
    for (x, y, l, w, lean) in ((36, 96, 50, 14, -0.16), (66, 106, 62, 17, 0.03), (96, 92, 44, 12, 0.2)):
        upright(d, rnd, x, y, l, w, lean)
    return im


def b():
    im, d = new(); rnd = random.Random(52)
    upright(d, rnd, 54, 112, 80, 22, -0.08, crust=True)
    upright(d, rnd, 96, 104, 38, 11, 0.22)
    return im


def c():
    im, d = new(); rnd = random.Random(53)
    # torn up and lying on the sand, the valves fallen open along the hinge, the gold silk spilled out of the point
    x, y = 26, 80
    for k in range(16):
        a = math.pi + rnd.uniform(-0.9, 0.9); l = rnd.uniform(10, 18)
        pts = [(x, y)]
        cx, cy = x, y
        for s2 in range(4):
            a += rnd.uniform(-0.4, 0.4)
            cx += math.cos(a) * l / 4; cy += math.sin(a) * l / 4 * 0.6
            pts.append((cx, cy))
        d.line(sc(pts), fill=OL, width=int(2.4 * S), joint='curve')
        d.line(sc(pts), fill=rnd.choice((SILK, SILK2)), width=int(1.2 * S), joint='curve')
    lower, _ = fan(x, y, 0.22, 84, 18, skew=-0.6)
    d.polygon(sc([(px + 3, py + 4) for (px, py) in lower]), fill=SAND)
    d.polygon(sc(lower), fill=SH1, outline=OL, width=int(1.4 * S))
    upper, _ = fan(x, y, -0.18, 80, 17, skew=0.6)
    d.polygon(sc(upper), fill=NAC1, outline=OL, width=int(1.4 * S))
    inner, _ = fan(x + 8, y - 2, -0.2, 66, 10, skew=0.6)
    d.polygon(sc(inner), fill=NAC2)
    return im


save(a(), 'PenShellsA')
save(b(), 'PenShellsB')
save(c(), 'PenShellsC')
print('ok')
