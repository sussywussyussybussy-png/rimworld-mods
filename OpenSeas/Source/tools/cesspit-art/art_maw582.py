# Round 582 (14 Dec): the black maw's cleaning station (banded red-and-white cleaner shrimp swaying on long white feelers
# at the foot of a great tooth, and two cleaner wrasse, blue with a black stripe, picking it over) and its lip barbels
# (fleshy pale barbels standing up out of the gum, faintly ringed, leaning one way, in toward the hole). 128px, seen
# from above, flat to the floor.
#   python art_maw582.py <OpenSeas Textures>/Cesspit/Features
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (22, 20, 18, 255)
GUM, GUMD, GUML = (120, 50, 64, 255), (78, 28, 40, 255), (160, 86, 98, 255)
IVORY, IVORYD = (236, 226, 200, 255), (176, 164, 136, 255)
SRED, SWHT = (214, 52, 44, 255), (250, 246, 240, 255)
WR, WRD = (60, 140, 230, 255), (20, 30, 60, 255)
BARB, BARBD, BARBL = (226, 196, 186, 255), (170, 130, 124, 255), (246, 226, 218, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def shadow(im, box, blur=3, a=90):
    s = new(); ImageDraw.Draw(s).ellipse(sc([box[:2], box[2:]]), fill=(0, 0, 0, a))
    im.alpha_composite(s.filter(ImageFilter.GaussianBlur(blur * S)))


def spline(ps, n=8):
    out = []
    for i in range(len(ps) - 1):
        p0 = ps[max(i - 1, 0)]; p1 = ps[i]; p2 = ps[i + 1]; p3 = ps[min(i + 2, len(ps) - 1)]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * (2 * p1[j] + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in range(2)))
    out.append(ps[-1])
    return out


def shrimp(d, x, y, a, rnd):
    """A banded cleaner shrimp seen from above, with its long white feelers waving."""
    ux, uy = math.cos(a), math.sin(a); px, py = -uy, ux
    for s in (-1, 1):   # the feelers, long and white
        pts = spline([(x + ux * 5, y + uy * 5), (x + ux * 14 + px * s * 6, y + uy * 14 + py * s * 6), (x + ux * 24 + px * s * (4 + rnd.uniform(-4, 4)), y + uy * 24 + py * s * 4)], 6)
        d.line(sc(pts), fill=SWHT, width=lw(0.7))
    seg = []
    for k in range(6):
        t = k / 5.0; r = 3.2 * (1 - t * 0.5)
        cx, cy = x + ux * (4 - t * 12), y + uy * (4 - t * 12)
        seg.append((cx, cy, r))
    for k, (cx, cy, r) in enumerate(seg[::-1]):
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=SRED if k % 2 else SWHT, outline=OL, width=lw(0.6))
    tx, ty = x - ux * 10, y - uy * 10
    d.polygon(sc([(tx, ty), (tx - ux * 5 + px * 3, ty - uy * 5 + py * 3), (tx - ux * 5 - px * 3, ty - uy * 5 - py * 3)]), fill=SRED, outline=OL)
    for s in (-1, 1): d.ellipse(sc([(x + ux * 5 + px * s * 1.6 - 0.8, y + uy * 5 + py * s * 1.6 - 0.8), (x + ux * 5 + px * s * 1.6 + 0.8, y + uy * 5 + py * s * 1.6 + 0.8)]), fill=OL)


def wrasse(d, x, y, a):
    ux, uy = math.cos(a), math.sin(a); px, py = -uy, ux
    body = [(x + ux * 10, y + uy * 10), (x + ux * 4 + px * 3, y + uy * 4 + py * 3), (x - ux * 8 + px * 2, y - uy * 8 + py * 2), (x - ux * 11, y - uy * 11), (x - ux * 8 - px * 2, y - uy * 8 - py * 2), (x + ux * 4 - px * 3, y + uy * 4 - py * 3)]
    d.polygon(sc(body), fill=WR, outline=OL)
    d.line(sc([(x + ux * 9, y + uy * 9), (x - ux * 10, y - uy * 10)]), fill=WRD, width=lw(1.4))
    tx, ty = x - ux * 11, y - uy * 11
    d.polygon(sc([(tx, ty), (tx - ux * 5 + px * 4, ty - uy * 5 + py * 4), (tx - ux * 4, ty - uy * 4), (tx - ux * 5 - px * 4, ty - uy * 5 - py * 4)]), fill=WR, outline=OL)


def cleaning():
    rnd = random.Random(5821)
    im = new()
    shadow(im, (14, 30, 116, 116))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(14, 34), (114, 114)]), fill=GUM, outline=OL, width=lw(1))          # the gum at the tooth's foot
    for _ in range(14):
        x, y = rnd.uniform(24, 104), rnd.uniform(44, 104)
        d.arc(sc([(x - 6, y - 3), (x + 6, y + 3)]), 0, 180, fill=GUMD, width=lw(0.8))
    # the root of the tooth, coming up out of the gum at the top edge
    d.polygon(sc(spline([(40, 52), (46, 26), (64, 14), (82, 26), (88, 52), (64, 62), (40, 52)], 8)), fill=IVORY, outline=OL)
    d.line(sc([(52, 28), (50, 50)]), fill=(250, 246, 230, 255), width=lw(1.6))
    d.arc(sc([(40, 44), (88, 64)]), 10, 170, fill=IVORYD, width=lw(1))
    for (x, y, a) in [(36, 76, -2.2), (54, 86, -1.7), (74, 84, -1.3), (92, 74, -0.9), (64, 100, -1.6), (30, 96, -2.5)]:
        shrimp(d, x, y, a + rnd.uniform(-0.2, 0.2), rnd)
    wrasse(d, 92, 60, -2.6)
    wrasse(d, 30, 62, -0.5)
    return im


def barbels():
    rnd = random.Random(5822)
    im = new()
    shadow(im, (16, 70, 112, 116))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(18, 78), (110, 112)]), fill=GUM, outline=OL, width=lw(1))
    for k in range(5):   # barbels leaning one way (up the image: toward the hole)
        bx = 30 + k * 17 + rnd.uniform(-3, 3); by = 98 + rnd.uniform(-6, 6)
        lean = rnd.uniform(-10, 10)
        pts = spline([(bx, by), (bx + lean * 0.3 + 3, by - 26), (bx + lean * 0.8 - 2, by - 52), (bx + lean, by - 70 - rnd.uniform(0, 10))], 10)
        n = len(pts)
        for i in range(n - 1):   # thick at the root, tapering
            w = 7.5 * (1 - i / n) + 1.4
            d.line(sc([pts[i], pts[i + 1]]), fill=OL, width=lw(w + 1.6))
        for i in range(n - 1):
            w = 7.5 * (1 - i / n) + 1.4
            d.line(sc([pts[i], pts[i + 1]]), fill=BARB, width=lw(w))
        for i in range(2, n - 2, 3):   # faint rings, like a worm's
            w = 7.5 * (1 - i / n) + 1.4
            x0, y0 = pts[i]; x1, y1 = pts[i + 1]
            ux, uy = x1 - x0, y1 - y0; L = math.hypot(ux, uy) or 1; ux, uy = ux / L, uy / L
            d.line(sc([(x0 - uy * w / 2, y0 + ux * w / 2), (x0 + uy * w / 2, y0 - ux * w / 2)]), fill=BARBD, width=lw(0.7))
        d.line(sc(pts[:int(n * 0.8)]), fill=BARBL, width=lw(1.0))
        d.ellipse(sc([(pts[-1][0] - 2, pts[-1][1] - 2), (pts[-1][0] + 2, pts[-1][1] + 2)]), fill=(240, 170, 170, 255), outline=OL)
    return im


save(cleaning(), 'CleaningStation')
save(barbels(), 'LipBarbels')
print('ok')
