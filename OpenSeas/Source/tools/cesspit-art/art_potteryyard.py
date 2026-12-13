# Round 449 of the perfect cesspit: the drowned pottery's yard (PitPlacesD.cs, the end of PotteryLayout).
#   Wasters A/B/C       round the bottle kiln: the waster heap, pots that came out of the kiln wrong, slumped, cracked,
#                       blistered, two fused together, with the broken clay stilts they stood on
#   PotSherds A/B/C     across the yard: sherds of unfired and biscuit ware broken underfoot, curved pieces of rim and
#                       base, the pale clay of the inside showing at the breaks
#   SlipSplashes A/B/C  by the slip house and the clay store: splashes of slip slopped from the buckets carried across,
#                       dried pale and crazed, and the tracks of a barrow wheel through them
#   128x128 each, drawn at 4x and brought down.
#   python art_potteryyard.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


TERRA = [(176, 96, 62, 255), (190, 112, 74, 255), (160, 84, 56, 255)]
BISQ = [(220, 196, 160, 255), (206, 180, 146, 255)]
GLAZE = [(70, 110, 90, 255), (120, 80, 50, 255), (60, 70, 110, 255)]


def darker(c, k=40): return tuple(max(0, v - k) for v in c[:3]) + (255,)


def pot(im, rng, cx, cy, r, col, glaze=None, slump=0.0, crack=True):
    # a pot seen from above, lying or standing: the round body, a rim ring, its mouth, a crack; slump squashes it
    d = ImageDraw.Draw(im)
    pts = []
    for i in range(40):
        a = i / 40.0 * 6.283
        k = 1 + slump * math.sin(a * 2 + rng.uniform(-0.3, 0.3)) + rng.uniform(-0.04, 0.04)
        pts.append((cx + math.cos(a) * r * k, cy + math.sin(a) * r * k * (1 - slump * 0.5)))
    d.polygon(sc(pts), fill=col, outline=OL)
    if glaze is not None:                                                     # a runny glaze over the shoulder, blistered
        gp = [(cx + (x - cx) * 0.8, cy + (y - cy) * 0.8) for x, y in pts]
        d.polygon(sc(gp), fill=glaze)
        for k in range(6):
            x, y = cx + rng.uniform(-r * 0.6, r * 0.6), cy + rng.uniform(-r * 0.6, r * 0.6)
            d.ellipse(sc([(x - 1.1, y - 1.1), (x + 1.1, y + 1.1)]), fill=darker(glaze, -50))
    mr = r * 0.48
    d.ellipse(sc([(cx - mr - 1.4, cy - mr - 1.4 * (1 - slump)), (cx + mr + 1.4, cy + mr + 1.4 * (1 - slump))]), fill=darker(col, -20), outline=OL)
    d.ellipse(sc([(cx - mr, cy - mr * (1 - slump * 0.6)), (cx + mr, cy + mr * (1 - slump * 0.6))]), fill=darker(col, 70))
    if crack:
        a = rng.uniform(0, 6.28); x, y = cx + math.cos(a) * mr * 1.1, cy + math.sin(a) * mr * 1.1
        pts = [(x, y)]
        for k in range(4):
            a += rng.uniform(-0.6, 0.6); x += math.cos(a) * r * 0.18; y += math.sin(a) * r * 0.18
            pts.append((x, y))
        d.line(sc(pts), fill=OL, width=max(1, int(0.7 * S)))


def sherd(d, rng, cx, cy, s, col):
    # a curved piece of pot: an arc of rim with a broken inner edge, the pale clay showing along the break
    a0 = rng.uniform(0, 6.28); span = rng.uniform(0.7, 1.5); R = s * rng.uniform(1.6, 2.4)
    ox, oy = cx - math.cos(a0 + span / 2) * R, cy - math.sin(a0 + span / 2) * R
    outer = [(ox + math.cos(a0 + span * t / 8) * R, oy + math.sin(a0 + span * t / 8) * R) for t in range(9)]
    inner = []
    for t in range(8, -1, -1):
        rr = R - s * rng.uniform(0.5, 1.0)
        inner.append((ox + math.cos(a0 + span * t / 8) * rr, oy + math.sin(a0 + span * t / 8) * rr))
    d.polygon(sc(outer + inner), fill=col, outline=OL)
    d.line(sc(inner), fill=(226, 206, 176, 255), width=max(1, int(0.8 * S)))
    if rng.random() < 0.5: d.line(sc(outer), fill=darker(col, 30), width=max(1, int(1.2 * S)))


def wasters(seed):
    rng = random.Random(seed)
    im = new()
    shadow(im, 64, 66, 40, 30, 70)
    blurred(im, lambda d: d.ellipse(sc([(26, 40), (102, 94)]), fill=(120, 96, 80, 200)), 4)     # the heap's bed of grit
    d = ImageDraw.Draw(im)
    for k in range(30):                                                       # broken stuff under the pots
        sherd(d, rng, 64 + rng.gauss(0, 17), 66 + rng.gauss(0, 12), rng.uniform(3, 5), rng.choice(TERRA + BISQ))
    spots = [(48, 56), (78, 52), (60, 80), (86, 78), (40, 82)]
    rng.shuffle(spots)
    n = rng.randint(3, 4)
    for k in range(n):
        x, y = spots[k]
        pot(im, rng, x + rng.uniform(-4, 4), y + rng.uniform(-4, 4), rng.uniform(10, 14), rng.choice(TERRA), glaze=rng.choice(GLAZE) if rng.random() < 0.5 else None, slump=rng.uniform(0.05, 0.25))
    if rng.random() < 0.7:                                                    # two fused together in the firing
        x, y = spots[n]
        pot(im, rng, x - 5, y, 9, TERRA[0], glaze=GLAZE[0], slump=0.15)
        pot(im, rng, x + 6, y + 2, 9, TERRA[1], glaze=GLAZE[0], slump=0.1)
    d = ImageDraw.Draw(im)
    for k in range(5):                                                        # the kiln stilts, little three-armed spurs
        x, y = 64 + rng.gauss(0, 22), 66 + rng.gauss(0, 16)
        a = rng.uniform(0, 6.28)
        for j in range(3):
            b = a + j * 2.094
            d.line(sc([(x, y), (x + math.cos(b) * 3.2, y + math.sin(b) * 3.2)]), fill=(236, 226, 206, 255), width=max(1, int(1.3 * S)))
    return im


def sherds(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(12, 16)):
        sherd(d, rng, 64 + rng.gauss(0, 20), 64 + rng.gauss(0, 18), rng.uniform(3.5, 6.5), rng.choice(TERRA + BISQ + BISQ))
    if rng.random() < 0.6:                                                    # a base, still round, the foot ring on it
        x, y = 64 + rng.uniform(-18, 18), 64 + rng.uniform(-18, 18); r = rng.uniform(7, 9)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BISQ[0], outline=OL)
        d.ellipse(sc([(x - r * 0.65, y - r * 0.65), (x + r * 0.65, y + r * 0.65)]), outline=darker(BISQ[0], 50), width=max(1, int(0.8 * S)))
        d.line(sc([(x - r * 0.3, y + r * 0.1), (x + r * 0.2, y - r * 0.15)]), fill=(110, 80, 60, 255), width=max(1, int(0.5 * S)))   # a name scratched in the foot
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.4 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * 70 // 255))
    im.alpha_composite(ImageChops.offset(sh, int(1 * S), int(2 * S))); im.alpha_composite(lay)
    return im


def splashes(seed):
    rng = random.Random(seed)
    im = new()
    SLIP = (176, 170, 160)
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(3, 5)):                                        # the splashes, each a pool with spatters out from it
        cx, cy = 64 + rng.gauss(0, 18), 64 + rng.gauss(0, 16)
        r = rng.uniform(8, 15)
        pts = []
        for i in range(28):
            a = i / 28.0 * 6.283
            pts.append((cx + math.cos(a) * r * rng.uniform(0.75, 1.15), cy + math.sin(a) * r * rng.uniform(0.7, 1.1)))
        d.polygon(sc(pts), fill=SLIP + (235,))
        for j in range(5):
            a = rng.uniform(0, 6.28); L = r * rng.uniform(1.0, 1.4); s = rng.uniform(1.4, 3.0)
            x, y = cx + math.cos(a) * L, cy + math.sin(a) * L
            d.ellipse(sc([(x - s, y - s), (x + s, y + s)]), fill=SLIP + (235,))
    lay = lay.filter(ImageFilter.GaussianBlur(0.6 * S))
    mask = lay.split()[3].point(lambda v: 255 if v > 90 else 0)
    base = Image.new('RGBA', (W, W), SLIP + (255,)); base.putalpha(mask)
    cr = new(); cd = ImageDraw.Draw(cr)                                       # dried and crazed
    for k in range(70):
        x, y = rng.uniform(10, 118), rng.uniform(10, 118); a = rng.uniform(0, 6.28)
        pts = [(x, y)]
        for j in range(3):
            a += rng.uniform(-0.9, 0.9); x += math.cos(a) * 4; y += math.sin(a) * 4
            pts.append((x, y))
        cd.line(sc(pts), fill=(132, 124, 112, 255), width=max(1, int(0.5 * S)))
    cr.putalpha(ImageChops.multiply(cr.split()[3], mask))
    base.alpha_composite(cr)
    edge = mask.filter(ImageFilter.MaxFilter(5)); ol = Image.new('RGBA', (W, W), (112, 104, 94, 200)); ol.putalpha(ImageChops.subtract(edge, mask))
    im.alpha_composite(ol); im.alpha_composite(base)
    if rng.random() < 0.75:                                                   # the barrow wheel's track through it
        d = ImageDraw.Draw(im)
        a = rng.uniform(0, 3.14); ox, oy = 64 + rng.uniform(-8, 8), 64 + rng.uniform(-8, 8)
        pts = spline([(ox - math.cos(a) * 56, oy - math.sin(a) * 56), (ox + rng.uniform(-6, 6), oy + rng.uniform(-6, 6)), (ox + math.cos(a) * 56, oy + math.sin(a) * 56)], 10)
        d.line(sc(pts), fill=(150, 136, 116, 200), width=int(2.6 * S))
        d.line(sc(pts), fill=(176, 164, 144, 200), width=int(1.2 * S))
    return im


for n, sd in zip('ABC', (4491, 4492, 4493)):
    save(wasters(sd), 'Wasters', 'Wasters' + n)
    save(sherds(sd + 10), 'PotSherds', 'PotSherds' + n)
    save(splashes(sd + 20), 'SlipSplashes', 'SlipSplashes' + n)
print('ok')
