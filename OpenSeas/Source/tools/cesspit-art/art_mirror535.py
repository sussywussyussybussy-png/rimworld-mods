# Round 535 of the perfect cesspit: the mirror floor past the ripples (PitPlacesH.cs, the end of MirrorLayout).
#   EmptyFrames A/B/C      gilt picture frames laid flat on the mirror, empty, framing the dark reflection
#   TarnishedPlates A/B/C  square silvered-copper plates half sunk in glass sand, black with tarnish, rainbow edges
#   128x128 each, drawn at 4x and brought down.
#   python art_mirror535.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (26, 24, 20, 255)
def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blurred(im, fn, r):
    lay = new(); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def shadow(im, cx, cy, rx, ry, a=110):
    blurred(im, lambda d: d.ellipse(sc([(cx - rx + 2, cy - ry + 3), (cx + rx + 2, cy + ry + 3)]), fill=(30, 26, 18, a)), 2)


def spline(ps, n=10):
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out


def ribbon(pts, w0, w1):
    top, bot = [], []
    n = len(pts)
    for i in range(n):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        t = i / max(1, n - 1); w = (w0 + (w1 - w0) * t) / 2
        top.append((pts[i][0] - nx * w, pts[i][1] - ny * w)); bot.append((pts[i][0] + nx * w, pts[i][1] + ny * w))
    return top + bot[::-1]





def blurred_on(im, fn, r, bg):
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))



def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




GILT, GILTL, GILTD = (206, 164, 70, 255), (250, 222, 140, 255), (130, 96, 34, 255)


def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]


def frame(lay, rnd, cx, cy, w, h, a, oval):
    d = ImageDraw.Draw(lay)
    if oval:
        n = 48
        outer = [(cx + math.cos(2 * math.pi * k / n) * w / 2, cy + math.sin(2 * math.pi * k / n) * h / 2) for k in range(n)]
        inner = [(cx + math.cos(2 * math.pi * k / n) * (w / 2 - 5), cy + math.sin(2 * math.pi * k / n) * (h / 2 - 5)) for k in range(n)]
    else:
        outer = [(cx - w / 2, cy - h / 2), (cx + w / 2, cy - h / 2), (cx + w / 2, cy + h / 2), (cx - w / 2, cy + h / 2)]
        inner = [(cx - w / 2 + 5, cy - h / 2 + 5), (cx + w / 2 - 5, cy - h / 2 + 5), (cx + w / 2 - 5, cy + h / 2 - 5), (cx - w / 2 + 5, cy + h / 2 - 5)]
    outer = rot(outer, cx, cy, a); inner = rot(inner, cx, cy, a)
    d.polygon(sc(outer), fill=GILT, outline=OL)
    # what it frames: the mirror floor's reflection, dark water with a pale glint
    d.polygon(sc(inner), fill=(40, 52, 70, 255), outline=GILTD)
    gl = new(); gd = ImageDraw.Draw(gl)
    gd.line(sc([(cx - w * 0.3, cy - h * 0.2), (cx + w * 0.1, cy - h * 0.35)]), fill=(200, 220, 240, 200), width=int(2 * S))
    lay.alpha_composite(clip_to_poly(gl.filter(ImageFilter.GaussianBlur(1.2 * S)), inner))
    d = ImageDraw.Draw(lay)
    mid = [((o[0] + i[0]) / 2, (o[1] + i[1]) / 2) for o, i in zip(outer, inner)]
    d.line(sc(mid + [mid[0]]), fill=GILTL, width=int(1 * S))
    for k in range(0, len(mid), max(1, len(mid) // 8)):                       # the mouldings: little beads of gilt
        x, y = mid[k]; d.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=GILTL, outline=GILTD)
    for k in range(3):                                                         # gilt flaked off, the wood under it
        x, y = outer[rnd.randrange(len(outer))]
        d.ellipse(sc([(x - 1.8, y - 1.2), (x + 1.8, y + 1.2)]), fill=(130, 90, 60, 255))


def clip_to_poly(layer, pts):
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    out = new(); out.paste(layer, (0, 0), m); return out


def frames(seed):
    rnd = random.Random(seed)
    im = new(); lay = new()
    n = rnd.randint(2, 3)
    spots = [(44, 60), (86, 78), (60, 96)][:n]
    for k, (x, y) in enumerate(spots):
        x += rnd.uniform(-4, 4); y += rnd.uniform(-4, 4)
        oval = rnd.random() < 0.35
        w, h = (rnd.uniform(28, 38), rnd.uniform(36, 46)) if not oval else (rnd.uniform(28, 34), rnd.uniform(38, 44))
        frame(lay, rnd, x, y, w, h, rnd.uniform(-0.5, 0.5), oval)
    drop_shadow(im, lay, 60)
    return im


def plates(seed):
    rnd = random.Random(seed)
    im = new(); lay = new()
    blurred(lay, lambda dd: dd.ellipse(sc([(14, 40), (114, 112)]), fill=(150, 150, 140, 60)), 4)
    for k in range(rnd.randint(3, 5)):
        cx, cy = rnd.uniform(30, 98), rnd.uniform(48, 100)
        s = rnd.uniform(14, 22); a = rnd.uniform(-0.6, 0.6)
        sq = rot([(cx - s, cy - s * 0.75), (cx + s, cy - s * 0.75), (cx + s, cy + s * 0.75), (cx - s, cy + s * 0.75)], cx, cy, a)
        pl = new(); pd = ImageDraw.Draw(pl)
        bands = [(150, 90, 70), (170, 80, 150), (90, 110, 190), (70, 150, 160), (60, 70, 80), (44, 44, 52)]
        for j, col in enumerate(bands):                                        # rainbow tarnish in from the edges, black in the middle
            k = 1.0 - j * 0.11
            pd.polygon(sc(rot([(cx - s * k, cy - s * 0.75 * k), (cx + s * k, cy - s * 0.75 * k), (cx + s * k, cy + s * 0.75 * k), (cx - s * k, cy + s * 0.75 * k)], cx, cy, a)), fill=col + (255,))
        pl = pl.filter(ImageFilter.GaussianBlur(1.6 * S))
        pl = clip_to_poly(pl, sq)
        rb = new(); rd = ImageDraw.Draw(rb)                                    # a patch rubbed bright with a thumb
        rx, ry = cx + rnd.uniform(-s * 0.3, s * 0.3), cy + rnd.uniform(-s * 0.25, s * 0.25)
        rd.ellipse(sc([(rx - 5, ry - 3.5), (rx + 5, ry + 3.5)]), fill=(226, 230, 236, 220))
        pl.alpha_composite(clip_to_poly(rb.filter(ImageFilter.GaussianBlur(1.4 * S)), sq))
        ImageDraw.Draw(pl).polygon(sc(sq), outline=OL, width=int(1 * S))
        sand = new(); sd = ImageDraw.Draw(sand)                                # half sunk: glass sand drifted over one edge
        e0, e1 = sq[2], sq[3]
        sd.polygon(sc([e0, e1, (e1[0] + (cx - e1[0]) * 0.5, e1[1] + (cy - e1[1]) * 0.5), (e0[0] + (cx - e0[0]) * 0.2, e0[1] + (cy - e0[1]) * 0.2)]), fill=(150, 146, 134, 235))
        pl.alpha_composite(clip_to_poly(sand.filter(ImageFilter.GaussianBlur(2 * S)), sq))
        lay.alpha_composite(pl)
    drop_shadow(im, lay, 50)
    return im


for i, L in enumerate('ABC'):
    save(frames(5350 + i), 'EmptyFrames', 'EmptyFrames' + L)
    save(plates(5353 + i), 'TarnishedPlates', 'TarnishedPlates' + L)
print('ok')
