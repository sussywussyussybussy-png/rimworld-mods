# Round 480 of the perfect cesspit: the drowned pottery's clay pit, throwing house and fields (PitPlacesD.cs, the end
# of PotteryLayout).
#   ClayDiggings A/B/C    the clay pit floor: the face cut back in steps by the spade, the spade marks in it, grey
#                         water lying in the bottom of a cut, and a spade with a broken handle left in one
#   TrimmingCurls A/B/C   the throwing house floor under the wheels: curls of clay turned off the pots, a sponge, a
#                         cutting wire with its two toggles
#   Molehills A/B/C       the hedged fields round about: molehills, the crumbled dark earth thrown up, a sherd in one
#   ClayFootprints A/B/C  the yard round the hole: boot prints in red clay walked across the cobbles from the pit to
#                         the kiln, the last ones fainter, one smeared where somebody slipped
#   128x128 each, drawn at 4x and brought down.
#   python art_potteryfields.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



def darker(c, k=40): return tuple(max(0, min(255, v - k)) for v in c[:3]) + (255,)
CLAY = [(150, 146, 150), (136, 132, 140), (164, 158, 158)]
TERRA = [(176, 96, 62), (190, 112, 74), (160, 84, 56)]


def diggings(seed):
    rng = random.Random(seed)
    im = new()
    shadow(im, 64, 66, 44, 34, 50)
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(wob(64, 64, 46, 36, rng, 30, 0.12)), fill=CLAY[0] + (235,))                    # the clay laid bare
    # the face cut back in steps: three stepped blocks, each a little darker going down
    a = rng.uniform(-0.3, 0.3)
    for k in range(3):
        x0, y0 = 30 + k * 6, 34 + k * 12
        blk = [(x0, y0), (x0 + 60 - k * 8, y0 - 2), (x0 + 62 - k * 8, y0 + 12), (x0 + 2, y0 + 14)]
        blk = rotp(blk, 64, 64, a)
        d.polygon(sc(blk), fill=darker(CLAY[k % 3], 8 + k * 14), outline=OL)
        e = rotp([(x0 + 1, y0 + 1.5), (x0 + 59 - k * 8, y0 - 0.5)], 64, 64, a)
        d.line(sc(e), fill=darker(CLAY[2], -30), width=int(1.2 * S))                             # the cut edge catches the light
        for j in range(5):                                                                       # spade marks, little scoops
            sx = x0 + 6 + j * (10 - k)
            sm = rotp([(sx, y0 + 4), (sx + 3, y0 + 6), (sx + 6, y0 + 4)], 64, 64, a)
            d.line(sc(sm), fill=darker(CLAY[0], 45), width=max(1, int(0.8 * S)))
    # grey water lying in the bottom cut
    wx, wy = 64 + rng.uniform(-8, 8), 80 + rng.uniform(-3, 4)
    d.polygon(sc(wob(wx, wy, 16, 6, rng, 22, 0.15, a)), fill=(88, 98, 108, 255), outline=darker((88, 98, 108), 40))
    d.line(sc([(wx - 9, wy - 2), (wx + 2, wy - 3)]), fill=(190, 200, 210, 200), width=max(1, int(0.9 * S)))
    drop(lay, im, 60)
    if rng.random() < 0.7:                                                                       # the spade, its handle broken
        sp = new(); s = ImageDraw.Draw(sp)
        bx, by = 64 + rng.uniform(-20, 20), 54 + rng.uniform(-10, 10); ang = rng.uniform(0, 6.28)
        blade = rotp([(bx - 4, by - 5), (bx + 4, by - 5), (bx + 4.5, by + 4), (bx, by + 7), (bx - 4.5, by + 4)], bx, by, ang)
        s.polygon(sc(blade), fill=(120, 116, 112, 255), outline=OL)
        h = rotp([(bx, by - 5), (bx, by - 22)], bx, by, ang)
        s.line(sc(h), fill=OL, width=int(3.0 * S)); s.line(sc(h), fill=(150, 112, 70, 255), width=int(1.8 * S))
        tip = h[1]
        s.polygon(sc([(tip[0] - 1.5, tip[1] - 1), (tip[0] + 1.5, tip[1] + 1), (tip[0] + 2.5, tip[1] - 2)]), fill=(196, 160, 110, 255))   # the splintered end
        drop(sp, im, 80)
    return im


def curl(d, rng, x, y, r, col):
    # a curl of clay turned off a pot: a thin ribbon wound round on itself
    a = rng.uniform(0, 6.28); pts = []
    turns = rng.uniform(0.6, 1.1)
    for k in range(26):                                                                          # loose, like apple peel
        t = k / 25.0
        rr = r * (1 - 0.45 * t) + t * r * 0.8
        pts.append((x + math.cos(a + t * turns * 6.28) * rr + t * r * 1.2, y + math.sin(a + t * turns * 6.28) * rr * 0.7))
    d.line(sc(pts), fill=OL, width=int(2.6 * S))
    d.line(sc(pts), fill=col + (255,), width=int(1.6 * S))
    d.line(sc(pts[:12]), fill=darker(col, -35), width=max(1, int(0.6 * S)))


def trimmings(seed):
    rng = random.Random(seed)
    im = new()
    smears = [(64 + rng.gauss(0, 14), 64 + rng.gauss(0, 12)) for k in range(4)]
    blurred_on(im, lambda d: [d.ellipse(sc([(x - 9, y - 6), (x + 9, y + 6)]), fill=(120, 70, 50, 90)) for x, y in smears], 3, (120, 70, 50))   # wet clay smeared on the floor
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(10, 14)):
        curl(d, rng, 64 + rng.gauss(0, 18), 64 + rng.gauss(0, 16), rng.uniform(3.5, 6.0), rng.choice(TERRA))
    if rng.random() < 0.7:                                                                       # the thrower's sponge
        x, y = 64 + rng.uniform(-24, 24), 64 + rng.uniform(-24, 24)
        d.polygon(sc(wob(x, y, 6, 4.5, rng, 16, 0.2, rng.uniform(0, 3))), fill=(214, 186, 110, 255), outline=OL)
        for j in range(6):
            px, py = x + rng.uniform(-4, 4), y + rng.uniform(-3, 3)
            d.ellipse(sc([(px - 0.6, py - 0.6), (px + 0.6, py + 0.6)]), fill=(150, 120, 60, 255))
    if rng.random() < 0.6:                                                                       # the cutting wire and its toggles
        x, y = 64 + rng.uniform(-14, 14), 64 + rng.uniform(-14, 14); a = rng.uniform(0, 3.14)
        p0 = (x - math.cos(a) * 18, y - math.sin(a) * 18); p1 = (x + math.cos(a) * 18, y + math.sin(a) * 18)
        mid = (x + rng.uniform(-4, 4), y + rng.uniform(-4, 4))
        d.line(sc(spline([p0, mid, p1], 8)), fill=(60, 60, 66, 255), width=max(1, int(1.1 * S)))
        for q in (p0, p1):
            tg = rotp([(q[0] - 1.2, q[1] - 3.2), (q[0] + 1.2, q[1] - 3.2), (q[0] + 1.2, q[1] + 3.2), (q[0] - 1.2, q[1] + 3.2)], q[0], q[1], a)
            d.polygon(sc(tg), fill=(150, 112, 70, 255), outline=OL)
    drop(lay, im, 70)
    return im


def molehill(im, rng, x, y, r):
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(wob(x, y, r, r * 0.85, rng, 24, 0.18)), fill=(84, 62, 46, 255), outline=(40, 30, 24, 255))
    d.polygon(sc(wob(x - r * 0.15, y - r * 0.2, r * 0.6, r * 0.45, rng, 18, 0.2)), fill=(104, 80, 60, 255))   # the top, drier
    for k in range(int(r * 3)):                                                                  # the crumbs of it
        a = rng.uniform(0, 6.28); rr = rng.uniform(0, r * 1.25)
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.85
        c = rng.choice(((70, 52, 40), (112, 88, 66), (92, 70, 52)))
        s = rng.uniform(0.5, 1.2)
        d.ellipse(sc([(px - s, py - s), (px + s, py + s)]), fill=c + (255,))
    drop(lay, im, 80)


def molehills(seed):
    rng = random.Random(seed)
    im = new()
    n = rng.randint(3, 5)
    spots = []
    for k in range(n):
        for t in range(30):
            x, y = 64 + rng.uniform(-36, 36), 64 + rng.uniform(-36, 36)
            if all((x - a) ** 2 + (y - b) ** 2 > 24 ** 2 for a, b in spots): break
        spots.append((x, y))
        molehill(im, rng, x, y, rng.uniform(7, 11))
    if rng.random() < 0.6:                                                                       # a sherd turned up in one
        x, y = spots[0]
        d = ImageDraw.Draw(im)
        pts = rotp([(x - 3, y - 1), (x + 3, y - 2), (x + 4, y + 1), (x - 2, y + 2)], x, y, rng.uniform(0, 6))
        d.polygon(sc(pts), fill=TERRA[1] + (255,), outline=OL)
    return im


def footprints(seed):
    rng = random.Random(seed)
    im = new()
    a = rng.uniform(0, 6.28)
    lay = new(); d = ImageDraw.Draw(lay)
    sx, sy = 64 - math.cos(a) * 52, 64 - math.sin(a) * 52
    n = 7
    Z = 1.6
    slip = rng.randint(3, 6) if rng.random() < 0.6 else -1
    for k in range(n):
        t = k * 15.5
        side = 1 if k % 2 else -1
        x = sx + math.cos(a) * t - math.sin(a) * side * 4.5 + rng.uniform(-0.6, 0.6)
        y = sy + math.sin(a) * t + math.cos(a) * side * 4.5 + rng.uniform(-0.6, 0.6)
        al = int(230 * (1 - 0.6 * k / n))                                                        # the clay wearing off the boots
        col = TERRA[0] + (al,)
        if k == slip:                                                                            # somebody slipped here
            pts = rotp([(x - 4, y - 3), (x + 9, y - 4), (x + 11, y + 3), (x - 3, y + 4)], x, y, a + rng.uniform(-0.3, 0.3))
            d.polygon(sc(pts), fill=TERRA[2] + (al,))
            continue
        sole = rotp([(x + Z * u, y + Z * v) for u, v in ((-4.5, -1.6), (-1, -2.6), (2.5, -2.9), (4.4, -1.6), (4.8, 0), (4.4, 1.6), (2.5, 2.9), (-1, 2.6), (-4.5, 1.6))], x, y, a)
        heel = rotp([(x + Z * u, y + Z * v) for u, v in ((-8.2, -1.8), (-5.8, -2.0), (-5.8, 2.0), (-8.2, 1.8))], x, y, a)
        d.polygon(sc(sole), fill=col); d.polygon(sc(heel), fill=col)
        for j in range(3):                                                                       # the tread
            tx, ty = x + Z * (-2 + j * 2.2), y
            tr = rotp([(tx, ty - 2.6), (tx, ty + 2.6)], x, y, a)
            d.line(sc(tr), fill=darker(TERRA[0], 40)[:3] + (al,), width=max(1, int(0.6 * S)))
    im.alpha_composite(lay)
    return im


for n, sd in zip('ABC', (4801, 4802, 4803)):
    save(diggings(sd), 'ClayDiggings', 'ClayDiggings' + n)
    save(trimmings(sd + 10), 'TrimmingCurls', 'TrimmingCurls' + n)
    save(molehills(sd + 20), 'Molehills', 'Molehills' + n)
    save(footprints(sd + 30), 'ClayFootprints', 'ClayFootprints' + n)
print('ok')
