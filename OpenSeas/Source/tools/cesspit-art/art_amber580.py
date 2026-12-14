# Round 580 of the perfect cesspit: the amber trench's amber falls, the beads fanned out below them, and the pickers'
# rope ladder (PitPlacesG.cs, AmberLayout).
#   AmberFall      a frozen cascade of amber ropes down from a dark lip of wall to a pool at its foot, lit from inside,
#                  a leaf, a beetle, a feather and a little fish caught in it top to bottom
#   AmberBeads     a fan of amber beads and teardrops in the silt, glowing (drawn for a glow shader)
#   PickersLadder  a tarred rope ladder with pale worn rungs down from an iron spike in the wall's lip, a tin cup on a
#                  string off the third rung, the bottom rungs in the silt
#   128x128 each, drawn at 4x and brought down.
#   python art_amber580.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def clip_to(layer, shape):
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(shape), fill=255)
    a = layer.split()[3]
    from PIL import ImageChops
    layer.putalpha(ImageChops.multiply(a, m))
    return layer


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



AMB, AMBD, AMBL = (226, 140, 40, 255), (150, 76, 20, 255), (255, 214, 120, 255)


def amber_fall():
    rnd = random.Random(5801)
    im = new()
    glow = new(); gd = ImageDraw.Draw(glow)
    gd.ellipse(sc([(20, 14), (108, 120)]), fill=(255, 170, 60, 90))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(10 * S)))
    d = ImageDraw.Draw(im)
    # the wall behind: a dark band of stone across the top
    poly(d, [(0, 0), (128, 0), (128, 22), (96, 28), (64, 24), (30, 30), (0, 24)], (92, 74, 56, 255))
    for _ in range(30):
        x, y = rnd.uniform(4, 124), rnd.uniform(2, 22)
        d.line(sc([(x, y), (x + rnd.uniform(3, 8), y + rnd.uniform(-1, 1))]), fill=(70, 54, 40, 255), width=lw(0.8))
    # the cascade: one sheet of amber poured down from the lip, wavy at its edges, folded, pooling at its foot
    pool = [(12, 104), (28, 92), (64, 96), (102, 90), (118, 104), (100, 120), (60, 124), (22, 118)]
    poly(d, spline(pool + [pool[0]], 6), AMBD)
    left = [(30 + 3 * math.sin(y * 0.18), y) for y in range(20, 102, 4)]
    right = [(98 + 3 * math.sin(y * 0.15 + 1.0) + (y - 20) * 0.08, y) for y in range(20, 102, 4)]
    sheet = left + right[::-1]
    poly(d, sheet, AMB, 1.6)
    hl = new(); hd = ImageDraw.Draw(hl)
    hd.ellipse(sc([(42, 26), (86, 100)]), fill=(255, 226, 150, 170))
    im.alpha_composite(clip_to(hl.filter(ImageFilter.GaussianBlur(7 * S)), sheet))
    d = ImageDraw.Draw(im)
    for k in range(6):                                                       # folds: dark creases and bright ridges
        x0 = 36 + k * 11 + rnd.uniform(-2, 2)
        pts = spline([(x0, 22), (x0 + rnd.uniform(-3, 3), 46), (x0 + rnd.uniform(-4, 4), 70), (x0 + rnd.uniform(-3, 5), 98)], 6)
        d.line(sc(pts), fill=AMBD[:3] + (200,), width=lw(1.6), joint='curve')
        d.line(sc([(q[0] + 2.4, q[1]) for q in pts]), fill=AMBL[:3] + (220,), width=lw(1.2), joint='curve')
    for k in range(5):                                                       # drip ends hanging off the bottom edge into the pool
        x = 34 + k * 14 + rnd.uniform(-2, 2)
        d.polygon(sc([(x - 4, 98), (x + 4, 98), (x + 1.4, 108), (x, 110), (x - 1.4, 108)]), fill=AMB, outline=OL)
    d.polygon(sc(spline([(18, 106), (34, 98), (64, 102), (98, 96), (112, 106), (96, 116), (60, 120), (28, 114), (18, 106)], 6)), fill=AMB)
    d.ellipse(sc([(36, 102), (60, 108)]), fill=AMBL)
    # drips and droplets
    for _ in range(14):
        x, y = rnd.uniform(26, 104), rnd.uniform(30, 100)
        d.ellipse(sc([(x - 2, y - 3), (x + 2, y + 3)]), fill=AMBL, outline=AMBD)
    # the things caught in it, top to bottom: a leaf, a beetle, a feather, a little fish
    d.ellipse(sc([(44, 32), (54, 40)]), fill=(80, 110, 40, 200)); d.line(sc([(44, 40), (54, 32)]), fill=(50, 70, 20, 220), width=lw(0.6))
    d.ellipse(sc([(70, 48), (78, 56)]), fill=(40, 30, 20, 220))
    for k in range(3): d.line(sc([(70, 50 + k * 2.4), (66, 49 + k * 3)]), fill=(40, 30, 20, 220), width=lw(0.5))
    d.line(sc(spline([(50, 64), (54, 72), (52, 82)], 4)), fill=(240, 236, 220, 220), width=lw(1.2))
    for k in range(5): d.line(sc([(52, 66 + k * 3), (57, 65 + k * 3)]), fill=(230, 226, 210, 200), width=lw(0.6))
    d.polygon(sc([(70, 102), (82, 98), (86, 103), (82, 107)]), fill=(150, 110, 70, 230))
    d.polygon(sc([(70, 102), (64, 98), (64, 106)]), fill=(150, 110, 70, 230))
    d.ellipse(sc([(80, 101), (82, 103)]), fill=(20, 16, 10, 255))
    save(im, 'AmberFall')


def amber_beads():
    rnd = random.Random(5802)
    im = new()
    glow = new(); gd = ImageDraw.Draw(glow)
    gd.ellipse(sc([(20, 30), (108, 104)]), fill=(255, 170, 60, 70))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(8 * S)))
    d = ImageDraw.Draw(im)
    for _ in range(26):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(0, 36) ** 0.9 * 1.4
        x, y = 64 + math.cos(a) * r, 66 + math.sin(a) * r * 0.7
        s = rnd.uniform(2.4, 5.2)
        col = rnd.choice([AMB, (240, 170, 60, 255), (200, 90, 30, 255), (250, 200, 90, 255)])
        if rnd.random() < 0.4: d.polygon(sc([(x, y - s * 1.4), (x + s, y + s * 0.4), (x, y + s), (x - s, y + s * 0.4)]), fill=col, outline=OL)
        else: d.ellipse(sc([(x - s, y - s * 0.8), (x + s, y + s * 0.8)]), fill=col, outline=OL)
        d.ellipse(sc([(x - s * 0.5, y - s * 0.6), (x - s * 0.05, y - s * 0.2)]), fill=(255, 240, 200, 255))
    save(im, 'AmberBeads')


def ladder():
    rnd = random.Random(5803)
    im = new()
    shadow(im, (34, 104, 98, 122), 3, 100)
    d = ImageDraw.Draw(im)
    poly(d, [(0, 0), (128, 0), (128, 14), (90, 20), (50, 16), (0, 20)], (92, 74, 56, 255))      # the wall's lip
    d.ellipse(sc([(60, 6), (68, 14)]), fill=(70, 70, 76, 255), outline=OL)                        # the spike
    L = spline([(56, 10), (52, 50), (46, 92), (44, 116)], 8)
    R = spline([(72, 10), (76, 50), (82, 92), (86, 116)], 8)
    for side in (L, R):
        d.line(sc(side), fill=OL, width=lw(4.2), joint='curve')
        d.line(sc(side), fill=(150, 120, 80, 255), width=lw(2.6), joint='curve')
        for k in range(0, len(side) - 1, 2): d.line(sc([side[k], (side[k][0] + 1.6, side[k][1] + 1.6)]), fill=(100, 80, 50, 255), width=lw(1))
    for k in range(1, 10):
        t = k / 10
        a = L[int(t * (len(L) - 1))]; b = R[int(t * (len(R) - 1))]
        d.line(sc([a, b]), fill=OL, width=lw(4.4))
        d.line(sc([a, b]), fill=(214, 190, 140, 255), width=lw(2.8))
        d.line(sc([((a[0] + b[0]) / 2 - 3, (a[1] + b[1]) / 2 - 0.6), ((a[0] + b[0]) / 2 + 3, (a[1] + b[1]) / 2 - 0.6)]), fill=(240, 226, 190, 255), width=lw(1.2))
    # the tin cup on the third rung
    a = L[int(0.3 * (len(L) - 1))]; b = R[int(0.3 * (len(R) - 1))]
    mx = (a[0] + b[0]) / 2 + 8; my = (a[1] + b[1]) / 2
    d.line(sc([(mx, my), (mx + 4, my + 10)]), fill=(200, 190, 170, 255), width=lw(0.8))
    poly(d, [(mx, my + 10), (mx + 9, my + 10), (mx + 8, my + 18), (mx + 1, my + 18)], (170, 176, 184, 255), 1.0)
    # silt over the bottom rungs
    d.polygon(sc(spline([(30, 112), (50, 106), (80, 108), (100, 114), (64, 122), (30, 112)], 6)), fill=(126, 104, 76, 255))
    save(im, 'PickersLadder')


amber_fall()
amber_beads()
ladder()
print('ok')
