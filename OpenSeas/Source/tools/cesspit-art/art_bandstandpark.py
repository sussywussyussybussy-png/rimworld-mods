# Round 478 of the perfect cesspit: the bandstand's park (PitPlacesC.cs, the end of BandstandLayout).
#   ModelYachts A/B/C   on the bed of the boating lake: model yachts keeled over on the mud, a white hull with a red
#                       sail still set, a blue one with its mast snapped, on cracked mud
#   DryLilies A/B/C     on the lake bed: lily pads dried flat and brown with their notch, a white flower pressed among
#                       them, the mud cracked round them
#   RoseBeds A/B/C      in the rose garden's beds: briars arching, dark leaves, red hips, a dark red rose or two open
#   RakedLeaves A/B/C   on the grass by the keeper's hut: heaps of brown and gold leaves, a rake leaning on one, a
#                       loose scatter round them
#   128x128 each, drawn at 4x and brought down.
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




def cracks(o, rng, cx, cy, r, n=10):
    for k in range(n):
        a = rng.uniform(0, 6.28)
        x, y = cx + math.cos(a) * rng.uniform(0, r), cy + math.sin(a) * rng.uniform(0, r)
        pts = [(x, y)]
        b = rng.uniform(0, 6.28)
        for j in range(4):
            b += rng.uniform(-0.7, 0.7)
            x += math.cos(b) * 6; y += math.sin(b) * 6
            pts.append((x, y))
        o.line(sc(pts), fill=(70, 60, 50, 160), width=int(0.8 * S))


def yacht(o, rng, cx, cy, a, hull, sail, broken):
    # lying on its side: the hull seen from above-side, the mast lying along the mud, the sail flat
    def R(pts): return rotp(pts, cx, cy, a)
    o.polygon(sc(R([(cx - 22, cy), (cx - 16, cy - 6), (cx + 18, cy - 6), (cx + 26, cy), (cx + 18, cy + 5), (cx - 16, cy + 5)])), fill=hull + (255,), outline=OL)
    o.line(sc(R([(cx - 16, cy - 1), (cx + 20, cy - 1)])), fill=(250, 250, 240, 255), width=int(0.8 * S))     # the waterline stripe
    o.polygon(sc(R([(cx - 2, cy - 6), (cx + 4, cy - 6), (cx + 4, cy - 10), (cx - 2, cy - 10)])), fill=(60, 40, 30, 255))   # the keel fin, up
    if broken:
        o.line(sc(R([(cx, cy + 5), (cx + 2, cy + 18)])), fill=(160, 120, 70, 255), width=int(1.4 * S))
        o.line(sc(R([(cx + 6, cy + 22), (cx + 10, cy + 40)])), fill=(160, 120, 70, 255), width=int(1.4 * S))
        o.polygon(sc(R([(cx + 6, cy + 22), (cx + 22, cy + 28), (cx + 10, cy + 40)])), fill=sail + (230,), outline=OL)
    else:
        o.line(sc(R([(cx, cy + 5), (cx + 2, cy + 40)])), fill=(160, 120, 70, 255), width=int(1.4 * S))
        o.polygon(sc(R([(cx + 1, cy + 8), (cx + 24, cy + 14), (cx + 2, cy + 38)])), fill=sail + (240,), outline=OL)
        o.polygon(sc(R([(cx - 1, cy + 10), (cx - 12, cy + 20), (cx - 1, cy + 30)])), fill=(246, 244, 236, 230), outline=OL)   # the jib
    o.line(sc(R([(cx + 10, cy + 2), (cx + 16, cy + 2)])), fill=(30, 30, 30, 255), width=int(0.6 * S))      # the name on the stern


def mud(im, rng, n, r):
    lay = new(); o = ImageDraw.Draw(lay)
    o.polygon(sc(wob(64, 64, r, r * 0.8, rng, 28, 0.12)), fill=(110, 96, 76, 110))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(4 * S)))


def yachts(i, seed):
    rng = random.Random(seed)
    im = new()
    mud(im, rng, 0, 46)
    lay = new(); o = ImageDraw.Draw(lay)
    cracks(o, rng, 64, 64, 40)
    if i == 0: yacht(o, rng, 60, 54, 0.2, (246, 244, 236), (200, 50, 40), False)
    elif i == 1: yacht(o, rng, 58, 50, -0.4, (60, 90, 160), (240, 230, 200), True)
    else:
        yacht(o, rng, 44, 40, 0.6, (240, 200, 60), (60, 120, 200), False)
        yacht(o, rng, 84, 76, -1.2, (246, 244, 236), (200, 50, 40), True)
    drop(lay, im, 70)
    return im


def pad(o, rng, cx, cy, r, a):
    pts = []
    for k in range(40):
        t = a + 0.25 + k * (6.283 - 0.5) / 39
        rr = r * rng.uniform(0.95, 1.02)
        pts.append((cx + math.cos(t) * rr, cy + math.sin(t) * rr))
    pts.append((cx, cy))
    o.polygon(sc(pts), fill=rng.choice(((140, 110, 60), (120, 96, 54), (156, 124, 70))) + (255,), outline=OL)
    for k in range(8):                                                       # veins
        t = a + 0.4 + k * 0.72
        o.line(sc([(cx, cy), (cx + math.cos(t) * r * 0.9, cy + math.sin(t) * r * 0.9)]), fill=(100, 80, 44, 255), width=int(0.5 * S))


def pressed_flower(o, rng, cx, cy):
    for k in range(10):
        a = k * 0.628 + rng.uniform(-0.1, 0.1)
        o.polygon(sc([(cx, cy), (cx + math.cos(a - 0.2) * 6, cy + math.sin(a - 0.2) * 6), (cx + math.cos(a) * 9, cy + math.sin(a) * 9), (cx + math.cos(a + 0.2) * 6, cy + math.sin(a + 0.2) * 6)]), fill=(236, 230, 214, 255), outline=OL)
    o.ellipse(sc([(cx - 2.5, cy - 2.5), (cx + 2.5, cy + 2.5)]), fill=(230, 190, 70, 255))


def lilies(i, seed):
    rng = random.Random(seed)
    im = new()
    mud(im, rng, 0, 50)
    lay = new(); o = ImageDraw.Draw(lay)
    cracks(o, rng, 64, 64, 44, 14)
    for k in range((5, 4, 6)[i]):
        pad(o, rng, 64 + rng.uniform(-30, 30), 64 + rng.uniform(-30, 30), rng.uniform(9, 15), rng.uniform(0, 6.28))
    if i != 1: pressed_flower(o, rng, 64 + rng.uniform(-16, 16), 64 + rng.uniform(-16, 16))
    drop(lay, im, 60)
    return im


def briar(o, rng, x0, y0, a, L):
    pts = [(x0, y0)]
    x, y = x0, y0
    for j in range(8):
        a += rng.uniform(-0.25, 0.25) + 0.06
        x += math.cos(a) * L / 8; y += math.sin(a) * L / 8
        pts.append((x, y))
    o.line(sc(pts), fill=(70, 90, 50, 255), width=int(1.3 * S))
    for j in range(1, 8):                                                     # thorns and leaves along it
        px, py = pts[j]
        if j % 2: o.polygon(sc([(px, py), (px + 2, py - 2.5), (px + 1, py)]), fill=(110, 60, 40, 255))
        else:
            b = a + rng.choice((-1, 1)) * 1.2
            o.polygon(sc(wob(px + math.cos(b) * 3.5, py + math.sin(b) * 3.5, 3.4, 2, rng, 10, 0.05, b)), fill=rng.choice(((50, 80, 44), (62, 96, 52))) + (255,), outline=OL)
    return pts


def rose(o, rng, cx, cy, r):
    o.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=(140, 20, 40, 255), outline=OL)
    for k in range(3):
        rr = r * (0.75 - k * 0.22)
        o.arc(sc([(cx - rr, cy - rr), (cx + rr, cy + rr)]), 30 + k * 70, 260 + k * 70, fill=(90, 10, 26, 255), width=int(0.8 * S))


def roses(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    ends = []
    for k in range((6, 8, 5)[i]):
        a = rng.uniform(0, 6.28)
        ends.append(briar(o, rng, 64 + rng.uniform(-10, 10), 64 + rng.uniform(-10, 10), a, rng.uniform(34, 50)))
    for pts in ends:
        if rng.random() < 0.6:
            x, y = pts[-1]
            o.ellipse(sc([(x - 2.6, y - 3.2), (x + 2.6, y + 3.2)]), fill=(210, 80, 40, 255), outline=OL)   # a hip
        if rng.random() < 0.45:
            x, y = pts[rng.randint(3, 6)]
            rose(o, rng, x, y, rng.uniform(4.5, 6))
    drop(lay, im, 80)
    return im


LEAF = ((150, 90, 40), (180, 120, 50), (200, 150, 60), (130, 70, 30), (170, 100, 50))


def leaf(o, rng, x, y, r):
    a = rng.uniform(0, 6.28)
    kind = rng.random()
    if kind < 0.5:                                                            # plane, five points
        pts = []
        for k in range(10):
            t = a + k * 0.628
            rr = r if k % 2 == 0 else r * 0.5
            pts.append((x + math.cos(t) * rr, y + math.sin(t) * rr))
        o.polygon(sc(pts), fill=rng.choice(LEAF) + (255,), outline=OL)
    else:                                                                     # an oval leaf
        o.polygon(sc(wob(x, y, r, r * 0.45, rng, 12, 0.06, a)), fill=rng.choice(LEAF) + (255,), outline=OL)


def leaves(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    heaps = ((64, 64, 30),) if i == 0 else ((48, 52, 24), (86, 82, 20)) if i == 1 else ((62, 60, 26),)
    for hx, hy, hr in heaps:
        lay2 = new(); o2 = ImageDraw.Draw(lay2)
        o2.ellipse(sc([(hx - hr, hy - hr * 0.8), (hx + hr, hy + hr * 0.8)]), fill=(60, 40, 20, 140))
        lay.alpha_composite(lay2.filter(ImageFilter.GaussianBlur(3 * S)))
        o = ImageDraw.Draw(lay)
        for k in range(int(hr * 4)):
            a = rng.uniform(0, 6.28); d = hr * math.sqrt(rng.random()) * 0.9
            leaf(o, rng, hx + math.cos(a) * d, hy + math.sin(a) * d * 0.8, rng.uniform(3, 5))
    for k in range(16):                                                       # the loose scatter round them
        leaf(o, rng, 64 + rng.uniform(-50, 50), 64 + rng.uniform(-50, 50), rng.uniform(3, 4.5))
    if i == 2:                                                                # the rake left leaning on the heap
        o.line(sc([(20, 104), (70, 58)]), fill=(150, 110, 60, 255), width=int(2 * S))
        o.line(sc([(62, 50), (80, 68)]), fill=(80, 80, 80, 255), width=int(2 * S))
        for k in range(7): o.line(sc([(62 + k * 3, 50 + k * 3), (66 + k * 3, 46 + k * 3)]), fill=(80, 80, 80, 255), width=int(0.8 * S))
    drop(lay, im, 70)
    return im


for i, L in enumerate('ABC'):
    save(yachts(i, 4780 + i), 'ModelYachts', 'ModelYachts' + L)
    save(lilies(i, 47800 + i), 'DryLilies', 'DryLilies' + L)
    save(roses(i, 478000 + i), 'RoseBeds', 'RoseBeds' + L)
    save(leaves(i, 4780000 + i), 'RakedLeaves', 'RakedLeaves' + L)
