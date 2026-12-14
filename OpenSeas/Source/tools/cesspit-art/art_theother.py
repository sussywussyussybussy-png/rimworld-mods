# The Other (14 Dec), the second of the summoned leviathans: the mirror floor.
#   FishAnimal/Fish_Pit_TheOther_{east,north,south}.png  224x224, and Cesspit/Fish/Fish_Pit_TheOther.png 128x128:
#       from above, a long pale ribbon in an S, silvered all over like the back of a looking glass, a lattice of faint
#       diamond scales catching the light in bands, a fin frill down each side; where its face should be, a smooth oval of
#       mirror, sky-pale with a bright streak across it, ringed in the pale rim of its head
#   Cesspit/PitOtherFace.png  128x128: its face on a driftwood stand, an oval of mirror in a pale rim
#   Cesspit/Features/CuttersLedger/CuttersLedger{A,B,C}.png  128x128: pages torn from a mirror cutter's ledger, ruled in
#       columns of figures, a note under them, one with a little sketch of two kneeling figures and a third face
#   python art_theother.py "<mod>/Textures/OpenSeas" "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (10, 12, 14, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.8):
    # a thick dark outline round everything drawn, under it
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k if k % 2 else k + 1))
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(grown)
    out.alpha_composite(im)
    return out


def fit(im, pad=6):
    bb = im.getbbox()
    x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def save_all(name, east, north, flip=False):
    # east must face right (head to the right); flip=True for a side view drawn head to the left
    e, n = fit(east), fit(north)
    if flip: e = e.transpose(Image.FLIP_LEFT_RIGHT)
    e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_east.png'))
    n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_north.png'))
    n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_south.png'))
    e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))


def shade(im, mask, col, blur):
    # a soft tone laid over the drawing, kept inside it
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    m = mask.filter(ImageFilter.GaussianBlur(blur * S))
    m = ImageChops.multiply(m, im.split()[3])
    g.putalpha(m.point(lambda v: int(v * col[3] / 255)))
    im.alpha_composite(g)


def eye(d, x, y, r, iris=(40, 30, 20, 255)):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 226, 170, 255))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.62), (x + r * 0.62, y + r * 0.62)]), fill=iris)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.75), (x - r * 0.1, y - r * 0.3)]), fill=(255, 255, 255, 230))

def seg_body(d, spine, widths, fills, outline_w=0.9, bands=None):
    """A shrimp's abdomen as a tube along a spine of points (tail first), its width given at each point, with a line
    across at every joint and the plates shaded alternately."""
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0)
        nx, ny = -math.sin(a), math.cos(a)
        w = widths[i] / 2.0
        top.append((spine[i][0] - nx * w, spine[i][1] - ny * w)); bot.append((spine[i][0] + nx * w, spine[i][1] + ny * w))
    for i in range(len(spine) - 1):
        d.polygon(sc([top[i], top[i + 1], bot[i + 1], bot[i]]), fill=fills[i % len(fills)])
    d.line(sc(top), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc(bot), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc([top[0], bot[0]]), fill=OL, width=int(outline_w * S))
    for i in range(1, len(spine) - 1):
        d.line(sc([top[i], bot[i]]), fill=(0, 0, 0, 90), width=int(0.8 * S))
    return top, bot


def feeler(d, pts, col, w=1.2):
    d.line(sc(pts), fill=OL, width=int((w + 1.0) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


def curve(p0, p1, p2, n=24):
    out = []
    for i in range(n + 1):
        t = i / n
        out.append(((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]))
    return out


def blob(cx, cy, rx, ry, n=90, wob=None):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 1.0 if wob is None else wob(a)
        pts.append((cx + rx * math.cos(a) * k, cy + ry * math.sin(a) * k))
    return pts


def mask_of(pts):
    m = Image.new('L', (W * S, W * S), 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m


def smooth(ps, n=6):
    out = []
    for i in range(len(ps) - 1):
        out += curve(ps[i], ((ps[i][0] + ps[i + 1][0]) / 2, (ps[i][1] + ps[i + 1][1]) / 2), ps[i + 1], n)
    return out


def tube(spine, widths):
    # the outline of a body along a spine of points, its width given at each
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        top.append((spine[i][0] - nx * widths[i] / 2, spine[i][1] - ny * widths[i] / 2))
        bot.append((spine[i][0] + nx * widths[i] / 2, spine[i][1] + ny * widths[i] / 2))
    return top, bot


def mottle(im, body_pts, rnd, n, cols, rmin, rmax, blur=1.2):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body_pts]; ys = [p[1] for p in body_pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(rmin, rmax)
        md.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice(cols))
    m = m.filter(ImageFilter.GaussianBlur(blur * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body_pts)))
    im.alpha_composite(m)


def tubei(spine, ws):
    # tube() with the widths given at a few points and spread along the spine
    n = len(spine)
    out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        out.append(ws[k] + (ws[k + 1] - ws[k]) * (f - k))
    return tube(spine, out)


def glow_of(im, col, blur, gain=1.0):
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur * S)).point(lambda v: min(255, int(v * gain)))
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    g.putalpha(a)
    return g


def spline(ps, n=10):
    # a Catmull-Rom curve through the points
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n
            t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out






def poly(top, bot): return top + bot[::-1]


def rot90(im): return im.rotate(90, resample=Image.BICUBIC, expand=False)



SKIN, SKINL, SKIND = (196, 200, 212, 255), (240, 242, 250, 255), (120, 124, 140, 255)
MIR_TOP, MIR_BOT = (176, 206, 232), (90, 110, 140)


def mirror_oval(im, cx, cy, rx, ry, rim=3.0):
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - rx - rim, cy - ry - rim), (cx + rx + rim, cy + ry + rim)]), fill=(232, 230, 224, 255), outline=OL, width=int(1.2 * S))
    m = new(); md = ImageDraw.Draw(m)
    for k in range(int(ry * 2) + 1):                                                         # sky-pale fading down to dark
        t = k / (ry * 2)
        c = tuple(int(MIR_TOP[i] + (MIR_BOT[i] - MIR_TOP[i]) * t) for i in range(3)) + (255,)
        y = cy - ry + k
        md.rectangle(sc([(cx - rx, y), (cx + rx, y + 1.2)]), fill=c)
    mask = new(); ImageDraw.Draw(mask).ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=(255, 255, 255, 255))
    m.putalpha(ImageChops.multiply(m.split()[3], mask.split()[3]))
    im.alpha_composite(m)
    hl = new(); hd = ImageDraw.Draw(hl)                                                       # the streak of light across the glass
    hd.polygon(sc([(cx - rx * 0.7, cy - ry * 0.2), (cx - rx * 0.2, cy - ry * 0.9), (cx + rx * 0.05, cy - ry * 0.75), (cx - rx * 0.5, cy + ry * 0.05)]), fill=(255, 255, 255, 170))
    hd.polygon(sc([(cx - rx * 0.35, cy + ry * 0.25), (cx + rx * 0.15, cy - ry * 0.45), (cx + rx * 0.28, cy - ry * 0.35), (cx - rx * 0.22, cy + ry * 0.38)]), fill=(255, 255, 255, 110))
    hl.putalpha(ImageChops.multiply(hl.split()[3], mask.split()[3]))
    im.alpha_composite(hl)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), outline=(150, 150, 160, 255), width=int(0.8 * S))


def other_top():
    rnd = random.Random(6001)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 30), (92, 62), (128, 102), (96, 146), (122, 182), (110, 214)], 14)
    # the fin frill down each side: a soft membrane of darker silver, its rays faint in it
    n = len(spine)
    left, right = [], []
    for k in range(n):
        x0, y0 = spine[max(0, k - 1)]; x1, y1 = spine[min(n - 1, k + 1)]
        nx, ny = -(y1 - y0), (x1 - x0); L = math.hypot(nx, ny) or 1; nx /= L; ny /= L
        x, y = spine[k]
        w = (12 + 15 * min(1.0, k / 6.0)) * (1 - (k / n) ** 1.4 * 0.75)
        left.append((x + nx * w, y + ny * w)); right.append((x - nx * w, y - ny * w))
    d.polygon(sc(left + right[::-1]), fill=(150, 156, 178, 255))
    for k in range(2, n - 1, 2):
        x, y = spine[k]
        for q in (left[k], right[k]):
            d.line(sc([(x, y), q]), fill=(186, 190, 206, 255), width=max(1, int(0.8 * S)))
    body = new(); bd = ImageDraw.Draw(body)
    n = len(spine)
    for k in range(n):
        x, y = spine[k]
        w = 16 * (1 - (k / n) ** 1.6 * 0.85)
        bd.ellipse(sc([(x - w, y - w), (x + w, y + w)]), fill=SKIN)
    im.alpha_composite(body)
    # bands of light across the silver, and a lattice of faint diamond scales
    lat = new(); ld = ImageDraw.Draw(lat)
    for k in range(-30, 60):
        ld.line(sc([(k * 6 - 100, 0), (k * 6 + 124, 224)]), fill=(150, 154, 172, 120), width=max(1, int(0.6 * S)))
        ld.line(sc([(k * 6 + 124, 0), (k * 6 - 100, 224)]), fill=(150, 154, 172, 120), width=max(1, int(0.6 * S)))
    for k in range(6):
        y = 50 + k * 30
        ld.rectangle(sc([(0, y), (224, y + 7)]), fill=(255, 255, 255, 70))
    lat.putalpha(ImageChops.multiply(lat.split()[3], body.split()[3]))
    im.alpha_composite(lat)
    d = ImageDraw.Draw(im)
    d.line(sc(spine[2:]), fill=SKIND, width=int(1.2 * S))                                    # the line down its back
    out = outlined(im, 1.0)
    mirror_oval(out, 112, 31, 13, 16, 3.0)                                                     # its face
    return out


def face():
    W = 224
    im = new(); d = ImageDraw.Draw(im)
    # the driftwood stand: two legs and a cross bar
    for x0, x1 in ((70, 92), (154, 132)):
        d.line(sc([(x0, 212), (x1, 150)]), fill=OL, width=int(8 * S)); d.line(sc([(x0, 212), (x1, 150)]), fill=(150, 116, 80, 255), width=int(5.4 * S))
    d.line(sc([(74, 196), (150, 196)]), fill=OL, width=int(7 * S)); d.line(sc([(74, 196), (150, 196)]), fill=(170, 134, 92, 255), width=int(4.4 * S))
    mirror_oval(im, 112, 98, 54, 72, 9)
    d = ImageDraw.Draw(im)
    for a in range(0, 360, 30):                                                               # the pale rim, ridged
        x, y = 112 + math.cos(math.radians(a)) * 59, 98 + math.sin(math.radians(a)) * 77
        d.ellipse(sc([(x - 1.5, y - 1.5), (x + 1.5, y + 1.5)]), fill=(200, 196, 190, 255))
    return outlined(im, 0.8)


def page(seed, sketch):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (512, 512), (0, 0, 0, 0))
    S4 = 4
    def s4(pts): return [(x * S4, y * S4) for x, y in pts]
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(lay)
    a = rnd.uniform(-0.6, 0.6); cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    w, h = 27, 34
    def P(u, v): return (cx + u * math.cos(a) - v * math.sin(a), cy + u * math.sin(a) + v * math.cos(a))
    pts = [P(-w, -h), P(w, -h), P(w - 2, h), P(-w, h)]
    d.polygon(s4(pts), fill=(222, 222, 210, 255), outline=(80, 80, 90, 255))
    rule = (150, 70, 70, 200)                                                                 # red ruled columns
    for u in (-w + 12, 4, w - 10):
        d.line(s4([P(u, -h + 3), P(u, h * 0.15)]), fill=rule, width=3)
    d.line(s4([P(-w + 2, -h + 7), P(w - 2, -h + 7)]), fill=rule, width=3)
    ink = (40, 44, 70, 230)
    for line in range(6):                                                                     # figures in the columns
        v = -h + 11 + line * 5.2
        for u0, u1 in ((-w + 3, -w + 10), (-w + 14, 2), (6, w - 12), (w - 8, w - 3)):
            L = rnd.uniform(0.5, 1.0) * (u1 - u0)
            d.line(s4([P(u0, v), P(u0 + L, v)]), fill=ink, width=3)
    v = h * 0.3
    for line in range(3 if sketch else 5):                                                    # the note under them, smaller
        u = -w + 4
        while u < w - 5:
            L = rnd.uniform(2, 6)
            if u + L > w - 4: break
            d.line(s4([P(u, v), P(u + L, v)]), fill=ink, width=2)
            u += L + rnd.uniform(1.2, 2.2)
        v += 4.4
    if sketch:                                                                                # two kneeling figures and a face between
        for s in (-1, 1):
            hx, hy = P(s * 12, 24)
            d.ellipse(s4([(hx - 2, hy - 2), (hx + 2, hy + 2)]), outline=ink, width=3)
            d.line(s4([P(s * 12, 26), P(s * 10, 30), P(s * 6, 30)]), fill=ink, width=3)
        fx, fy = P(0, 28)
        d.ellipse(s4([(fx - 2.4, fy - 3), (fx + 2.4, fy + 3)]), outline=(120, 40, 40, 230), width=3)
        d.line(s4([P(0, 18), P(0, 33)]), fill=(80, 80, 90, 160), width=2)
    for k in range(2):
        x, y = cx + rnd.uniform(-18, 18), cy + rnd.uniform(-24, 24); r = rnd.uniform(5, 9)
        d.ellipse(s4([(x - r, y - r), (x + r, y + r)]), outline=(170, 160, 130, 150), width=4)
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S4))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * 80 // 255))
    im.alpha_composite(ImageChops.offset(sh, 4, 6)); im.alpha_composite(lay)
    return im.resize((128, 128), Image.LANCZOS)


ot = other_top()
save_all('Fish_Pit_TheOther', rot90(ot), ot, flip=True)
fit(face(), 2).resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'PitOtherFace.png'))
FD = sys.argv[2]
os.makedirs(os.path.join(FD, 'CuttersLedger'), exist_ok=True)
for n, sd, sk in (('A', 6011, False), ('B', 6012, True), ('C', 6013, False)):
    page(sd, sk).save(os.path.join(FD, 'CuttersLedger', 'CuttersLedger' + n + '.png'))
print('ok')
