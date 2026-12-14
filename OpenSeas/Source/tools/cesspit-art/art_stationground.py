# Round 472 of the perfect cesspit: the drowned railway station's concourse, the ends of its tracks and its approach
# road (PitPlacesA.cs, the end of StationLayout).
#   DroppedTickets A/B/C  on the concourse's chequered floor: little card tickets dropped on the way to the barriers,
#                         buff, green and pink, printed with a line of type and a number, clipped with the inspector's
#                         punch; one torn in half
#   CoalSpill A/B/C       out past the ends of the train shed and along the goods yard: coal shaken off the tenders,
#                         glossy black lumps in a smear of their own dust
#   PlaneLeaves A/B/C     down the station approach between the lamps: the plane trees' leaves blown in off the
#                         streets, broad five-pointed leaves gone tan and gold, curled, with a bristly seed ball or two
#   128x128 each, drawn at 4x and brought down.
#   python art_stationground.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (28, 26, 24, 255)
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



INK = (30, 24, 24, 255)


def drop(lay, im, a=70):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)


def wob(cx, cy, rx, ry, rng, n=28, w=0.12, rot=0.0):
    pts = []
    for i in range(n):
        a = i * 6.283 / n
        k = 1 + rng.uniform(-w, w)
        x, y = math.cos(a) * rx * k, math.sin(a) * ry * k
        pts.append((cx + x * math.cos(rot) - y * math.sin(rot), cy + x * math.sin(rot) + y * math.cos(rot)))
    return pts


def rotp(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]




def ticket(o, rng, cx, cy, a, col, torn):
    w, h = 22, 12
    def R(pts): return rotp(pts, cx, cy, a)
    if torn:
        pts = [(cx - w / 2, cy - h / 2), (cx + 1, cy - h / 2), (cx - 1, cy - 2), (cx + 2, cy + 1), (cx, cy + h / 2), (cx - w / 2, cy + h / 2)]
    else:
        pts = [(cx - w / 2, cy - h / 2), (cx + w / 2, cy - h / 2), (cx + w / 2, cy + h / 2), (cx - w / 2, cy + h / 2)]
    o.polygon(sc(R(pts)), fill=col + (255,), outline=OL)
    o.line(sc(R([(cx - w / 2 + 3, cy - 2), (cx + (0 if torn else w / 2 - 3), cy - 2)])), fill=(60, 54, 50, 255), width=int(0.9 * S))   # the line of type
    o.line(sc(R([(cx - w / 2 + 3, cy + 2), (cx - w / 2 + 10, cy + 2)])), fill=(60, 54, 50, 200), width=int(0.7 * S))
    o.line(sc(R([(cx - w / 2 + 2, cy - h / 2 + 1.5), (cx + (0 if torn else w / 2 - 2), cy - h / 2 + 1.5)])), fill=lerp(col, (0, 0, 0), 0.3) + (255,), width=int(0.6 * S))
    if not torn:                                                              # the clip of the punch
        px, py = R([(cx + w / 2 - 4, cy + h / 2)])[0]
        o.polygon(sc(R([(cx + w / 2 - 6, cy + h / 2), (cx + w / 2 - 4, cy + h / 2 - 3), (cx + w / 2 - 2, cy + h / 2)])), fill=(40, 36, 34, 255))


def tickets(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    cols = ((214, 196, 150), (150, 190, 150), (226, 170, 176), (200, 190, 170))
    n = (4, 3, 5)[i]
    for k in range(n):
        ticket(o, rng, 64 + rng.uniform(-30, 30), 64 + rng.uniform(-28, 28), rng.uniform(0, 3.14), rng.choice(cols), k == 1 and i != 1)
    drop(lay, im, 70)
    return im


def lump(o, rng, cx, cy, r):
    pts = []
    n = rng.randint(5, 7)
    for k in range(n):
        a = k * 6.283 / n + rng.uniform(-0.3, 0.3)
        rr = r * rng.uniform(0.7, 1.1)
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr))
    o.polygon(sc(pts), fill=rng.choice(((30, 30, 34), (24, 24, 28), (38, 38, 42))) + (255,), outline=(12, 12, 14, 255))
    j = rng.randrange(n)                                                     # a glossy facet
    o.polygon(sc([pts[j], pts[(j + 1) % n], (cx, cy)]), fill=(84, 86, 96, 255))
    o.line(sc([pts[j], pts[(j + 1) % n]]), fill=(150, 154, 170, 255), width=max(1, int(0.6 * S)))


def coal(i, seed):
    rng = random.Random(seed)
    im = new()
    dust = new(); dd = ImageDraw.Draw(dust)
    dd.polygon(sc(wob(64, 66, 44, 26, rng, 30, 0.2, 0.0)), fill=(34, 32, 32, 110))
    im.alpha_composite(dust.filter(ImageFilter.GaussianBlur(3 * S)))
    lay = new(); o = ImageDraw.Draw(lay)
    n = (24, 16, 32)[i]
    for k in range(n):
        a, d = rng.uniform(0, 6.28), min(1.0, abs(rng.gauss(0, 0.45)))
        x, y = 64 + math.cos(a) * d * 38, 66 + math.sin(a) * d * 22
        lump(o, rng, x, y, rng.uniform(3.0, 7.0) * (1.2 - d * 0.5))
    drop(lay, im, 90)
    return im


LEAFC = ((176, 130, 64), (196, 160, 80), (150, 106, 54), (206, 176, 96))


def plane_leaf(o, rng, cx, cy, s, a, col):
    pts = []
    lobes = [(-1.25, 0.75), (-0.62, 1.0), (0.0, 1.15), (0.62, 1.0), (1.25, 0.75)]
    for la, lr in lobes:                                                     # five points, with notches between
        pts.append((math.sin(la) * s * lr, -math.cos(la) * s * lr))
        pts.append((math.sin(la + 0.31) * s * 0.5, -math.cos(la + 0.31) * s * 0.5))
    pts = pts[:-1] + [(0, s * 0.25)]
    pts = [(cx + x * math.cos(a) - y * math.sin(a), cy + x * math.sin(a) + y * math.cos(a)) for x, y in pts]
    o.polygon(sc(pts), fill=col + (255,), outline=OL)
    for la, lr in lobes:                                                     # the veins
        x, y = math.sin(la) * s * lr * 0.85, -math.cos(la) * s * lr * 0.85
        o.line(sc([(cx, cy), (cx + x * math.cos(a) - y * math.sin(a), cy + x * math.sin(a) + y * math.cos(a))]), fill=lerp(col, (60, 40, 20), 0.4) + (255,), width=int(0.6 * S))
    sx, sy = 0, s * 0.7
    o.line(sc([(cx, cy), (cx + sx * math.cos(a) - sy * math.sin(a), cy + sx * math.sin(a) + sy * math.cos(a))]), fill=(110, 80, 40, 255), width=int(1.0 * S))


def seedball(o, rng, cx, cy):
    o.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=(120, 96, 60, 255), outline=OL)
    for k in range(14):
        a = rng.uniform(0, 6.28)
        o.line(sc([(cx + math.cos(a) * 3, cy + math.sin(a) * 3), (cx + math.cos(a) * 5.5, cy + math.sin(a) * 5.5)]), fill=(90, 70, 44, 255), width=max(1, int(0.5 * S)))


def leaves(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    n = (3, 2, 4)[i]
    for k in range(n):
        plane_leaf(o, rng, 64 + rng.uniform(-24, 24), 64 + rng.uniform(-22, 22), rng.uniform(19, 25), rng.uniform(0, 6.28), rng.choice(LEAFC))
    if i != 1: seedball(o, rng, 64 + rng.uniform(-30, 30), 64 + rng.uniform(-30, 30))
    drop(lay, im, 80)
    return im


for i, L in enumerate('ABC'):
    save(tickets(i, 4720 + i), 'DroppedTickets', 'DroppedTickets' + L)
    save(coal(i, 47200 + i), 'CoalSpill', 'CoalSpill' + L)
    save(leaves(i, 472000 + i), 'PlaneLeaves', 'PlaneLeaves' + L)
