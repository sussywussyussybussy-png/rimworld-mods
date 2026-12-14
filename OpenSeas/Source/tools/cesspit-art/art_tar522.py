# Round 522 of the perfect cesspit: the tar pits (PitPlacesG.cs, the end of TarLayout).
#   MiredFeathers A/B/C  low ground by a pit: a seabird's wing stuck flat in a smear of pitch, the white flight feathers
#                        splayed with black tips, loose feathers round it half sunk, a few bones
#   SpentTorches A/B/C   out on the shingle: pitch torches burned down to stubs, stuck upright in the stones, the rag
#                        tops charred black, a ring of soot and ash and drips of pitch round them
#   MiredInsects A/B/C   on the silt: a thin glossy skin of pitch with beetles stuck in it, green and blue, and now and
#                        then a dragonfly with its clear wings spread
#   128x128 each, drawn at 4x and brought down.
#   python art_tar522.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]


PITCH, PITCHL, PITCHH = (22, 20, 22, 255), (40, 38, 44, 255), (120, 122, 140, 255)


def blob(cx, cy, r, ry, seed, n=48, wob=0.14):
    rnd = random.Random(seed)
    ph = [rnd.uniform(0, 6.3) for _ in range(4)]
    out = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 1 + wob * (math.sin(a * 2 + ph[0]) + 0.6 * math.sin(a * 3 + ph[1]) + 0.4 * math.sin(a * 5 + ph[2]))
        out.append((cx + math.cos(a) * r * k, cy + math.sin(a) * ry * k))
    return out


def pitch_smear(im, cx, cy, r, ry, seed, a=255):
    """A glossy black puddle of pitch with a soft rim, a sheen and a few highlights."""
    blurred(im, lambda d: d.polygon(sc(blob(cx + 1.5, cy + 2, r + 2, ry + 2, seed)), fill=(40, 32, 22, 70)), 1.6)
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(blob(cx, cy, r, ry, seed)), fill=PITCH[:3] + (a,))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.4 * S)))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - r * 0.55, cy - ry * 0.6), (cx + r * 0.1, cy - ry * 0.25)]), fill=(70, 72, 90, 150))
    sd.ellipse(sc([(cx + r * 0.1, cy + ry * 0.15), (cx + r * 0.6, cy + ry * 0.45)]), fill=(56, 70, 66, 90))
    sh = sh.filter(ImageFilter.GaussianBlur(2.2 * S))
    m = lay.split()[3]
    sh.putalpha(ImageChops.multiply(sh.split()[3], m))
    im.alpha_composite(sh)
    hl = new(); hd = ImageDraw.Draw(hl)
    hd.arc(sc([(cx - r * 0.7, cy - ry * 0.75), (cx + r * 0.3, cy + ry * 0.1)]), 190, 250, fill=(200, 204, 220, 200), width=int(0.8 * S))
    im.alpha_composite(hl.filter(ImageFilter.GaussianBlur(0.3 * S)))


def feather(d, x, y, L, a, k, sunk=0.0):
    """A flight feather: a quill, a vane on each side, a dark tip."""
    w = L * 0.16
    pts = []
    for i in range(14):
        t = i / 13.0
        hw = w * math.sin(math.pi * min(1, t * 1.05)) ** 0.6 * (1.0 if t < 0.85 else 0.8)
        pts.append((x + L * t, y - hw))
    for i in range(14):
        t = 1 - i / 13.0
        hw = w * 0.8 * math.sin(math.pi * min(1, t * 1.05)) ** 0.6
        pts.append((x + L * t, y + hw))
    base = [(236, 234, 226, 255), (214, 214, 208, 255), (186, 188, 186, 255)][k % 3]
    d.polygon(sc(rot(pts, x, y, a)), fill=base, outline=(70, 66, 62, 255))
    tip = [p for p in pts if p[0] > x + L * (0.68 - 0.1 * (k % 2))]
    if len(tip) > 2:
        d.polygon(sc(rot(tip, x, y, a)), fill=(34, 32, 34, 255))
    d.line(sc(rot([(x + L * 0.02, y), (x + L * 0.96, y)], x, y, a)), fill=(150, 140, 120, 255), width=max(1, int(0.5 * S)))
    for j in range(4):                                                                       # the barbs, parted here and there
        t = 0.2 + j * 0.16
        d.line(sc(rot([(x + L * t, y), (x + L * (t + 0.08), y - w * 0.9)], x, y, a)), fill=(150, 150, 146, 200), width=max(1, int(0.3 * S)))


def feathers(seed):
    random.seed(seed)
    im = new()
    cx, cy = 62 + random.uniform(-4, 4), 66 + random.uniform(-4, 4)
    pitch_smear(im, cx, cy, 40, 28, seed)
    lay = new(); d = ImageDraw.Draw(lay)
    root = (cx - 30, cy + 2)
    ang0 = random.uniform(-0.55, -0.25)
    # the wing: the bone, then the fan of primaries
    bone = [root, (root[0] + 16, root[1] - 7), (root[0] + 26, root[1] - 5)]
    for i in range(9):
        a = ang0 + i * 0.11
        L = 44 - abs(i - 3) * 2.2
        feather(d, bone[2][0] - 4 + i * 1.0, bone[2][1] + i * 2.0, L, a, i)
    d.line(sc(bone), fill=(70, 62, 52, 255), width=int(3.2 * S), joint='curve')
    d.line(sc(bone), fill=(212, 200, 176, 255), width=int(2.0 * S), joint='curve')
    for i in range(6):                                                                       # coverts over the bone
        feather(d, root[0] + 4 + i * 3.6, root[1] - 4 + i * 0.7, 14, ang0 + 0.3, i + 1)
    drop_shadow(im, lay, a=80, dx=0.8, dy=1.2, blur=0.8)
    # pitch creeping up over the wing's root
    over = new(); od = ImageDraw.Draw(over)
    od.polygon(sc(blob(root[0] + 2, root[1] + 2, 9, 6, seed + 3)), fill=PITCH)
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(0.5 * S)))
    # loose feathers about, some half sunk
    lf = new(); ld = ImageDraw.Draw(lf)
    for k in range(5):
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(30, 44)
        x, y = cx + math.cos(a) * rr * 0.9, cy + math.sin(a) * rr * 0.7
        feather(ld, x, y, random.uniform(9, 14), random.uniform(0, 6.3), k)
    drop_shadow(im, lf, a=70, dx=0.6, dy=1.0, blur=0.6)
    # a few small bones
    bd = ImageDraw.Draw(im)
    for k in range(2):
        x, y = cx + random.uniform(-6, 20), cy + random.uniform(8, 18)
        a = random.uniform(0, 3.1)
        ps = rot([(x - 5, y), (x + 5, y)], x, y, a)
        bd.line(sc(ps), fill=(70, 62, 52, 255), width=int(2.0 * S))
        bd.line(sc(ps), fill=(214, 204, 182, 255), width=int(1.2 * S))
    return im


def torch(im, x, y, h, burnt, seed):
    rnd = random.Random(seed)
    lay = new(); d = ImageDraw.Draw(lay)
    # the stake
    d.rectangle(sc([(x - 2.4, y - h), (x + 2.4, y)]), fill=(112, 82, 52, 255), outline=OL)
    d.line(sc([(x - 0.6, y - h + 2), (x - 0.6, y - 1)]), fill=(150, 116, 76, 255), width=int(0.6 * S))
    # the rag head, charred
    top = y - h
    hh = 10 + burnt * 4
    head = [(x - 4.6, top + hh), (x - 5.2, top + 2), (x - 3, top - 3), (x + 2.2, top - 3.8), (x + 5.0, top + 1), (x + 4.4, top + hh)]
    d.polygon(sc(head), fill=(30, 26, 24, 255), outline=OL)
    for j in range(3):                                                                        # the wraps
        yy = top + 1.5 + j * (hh - 2) / 3.0
        d.line(sc([(x - 4.8, yy + 1.2), (x + 4.6, yy - 0.6)]), fill=(70, 56, 44, 255), width=int(0.8 * S))
    d.ellipse(sc([(x - 3, top - 3.8), (x + 2.6, top - 0.8)]), fill=(96, 92, 88, 255))
    d.ellipse(sc([(x - 1.2, top - 3.4), (x + 0.6, top - 2.2)]), fill=(196, 80, 36, 255))     # one ember left       # grey ash on top
    for j in range(2):                                                                        # pitch dripping down the stake
        xx = x + rnd.uniform(-1, 1)
        L = rnd.uniform(3, 7)
        d.line(sc([(xx, top + hh), (xx, top + hh + L)]), fill=PITCH, width=int(0.9 * S))
        d.ellipse(sc([(xx - 0.8, top + hh + L - 0.8), (xx + 0.8, top + hh + L + 0.8)]), fill=PITCH)
    drop_shadow(im, lay, a=110, dx=2.0, dy=1.2, blur=1.0)
    return (x, y)


def torches(seed):
    random.seed(seed)
    im = new()
    cx, cy = 64 + random.uniform(-4, 4), 70 + random.uniform(-3, 3)
    # soot and ash
    blurred(im, lambda d: d.polygon(sc(blob(cx, cy + 4, 40, 26, seed, wob=0.2)), fill=(34, 30, 28, 130)), 3.0)
    blurred(im, lambda d: d.polygon(sc(blob(cx + 3, cy - 2, 20, 12, seed + 1)), fill=(120, 116, 110, 90)), 2.0)
    dd = ImageDraw.Draw(im)
    for k in range(14):                                                                      # set drips
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(6, 30)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.6
        r = random.uniform(0.8, 2.2)
        dd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=PITCHL)
        dd.ellipse(sc([(x - r * 0.4, y - r * 0.5), (x, y - r * 0.2)]), fill=(110, 112, 128, 255))
    n = [3, 2, 4][seed % 3]
    spots = []
    for i in range(n):
        x = cx - 26 + 52 * (i + 0.5) / n + random.uniform(-4, 4)
        y = cy + 6 + random.uniform(-6, 8)
        spots.append((y, x))
    spots.sort()
    for i, (y, x) in enumerate(spots):
        h = random.uniform(26, 42)
        torch(im, x, y, h, random.random(), seed * 10 + i)
        # stones wedged round the foot
        sd = ImageDraw.Draw(im)
        for j in range(3):
            sx, sy = x + random.uniform(-5, 5), y + random.uniform(-1, 2.5)
            r = random.uniform(1.6, 2.8)
            sd.ellipse(sc([(sx - r, sy - r * 0.7), (sx + r, sy + r * 0.7)]), fill=random.choice([(170, 164, 150, 255), (140, 134, 124, 255), (196, 190, 176, 255)]), outline=OL)
    # one fallen and burned out on the ground
    if seed % 3 != 1:
        lay = new(); d = ImageDraw.Draw(lay)
        x, y = cx + random.uniform(-14, 10), cy + 24
        a = random.uniform(-0.4, 0.4)
        d.polygon(sc(rot([(x - 16, y - 2.2), (x + 6, y - 2.2), (x + 6, y + 2.2), (x - 16, y + 2.2)], x, y, a)), fill=(108, 80, 52, 255), outline=OL)
        d.polygon(sc(rot([(x + 6, y - 4.0), (x + 15, y - 3.4), (x + 15, y + 3.4), (x + 6, y + 4.0)], x, y, a)), fill=(30, 26, 24, 255), outline=OL)
        drop_shadow(im, lay, a=90, dx=1, dy=1, blur=0.8)
    return im


def beetle(d, x, y, L, a, col):
    w = L * 0.62
    for side in (-1, 1):                                                                     # legs
        for j in range(3):
            t = -0.2 + j * 0.25
            p0 = (x + L * t, y + side * w * 0.3)
            p1 = (x + L * t + L * 0.1 * (j - 1), y + side * w * 0.8)
            d.line(sc(rot([p0, p1], x, y, a)), fill=(20, 18, 18, 255), width=max(1, int(0.5 * S)))
    body = []
    for i in range(20):
        t = 2 * math.pi * i / 20
        body.append((x + math.cos(t) * L * 0.5, y + math.sin(t) * w * 0.5))
    d.polygon(sc(rot(body, x, y, a)), fill=col, outline=(16, 16, 16, 255))
    head = [(x + L * 0.5 + math.cos(t) * L * 0.16, y + math.sin(t) * L * 0.16) for t in [2 * math.pi * i / 10 for i in range(10)]]
    d.polygon(sc(rot(head, x, y, a)), fill=(24, 22, 22, 255))
    d.line(sc(rot([(x + L * 0.38, y), (x - L * 0.46, y)], x, y, a)), fill=(16, 16, 16, 255), width=max(1, int(0.4 * S)))
    hl = lerp(col, (255, 255, 255, 255), 0.55)
    d.line(sc(rot([(x - L * 0.25, y - w * 0.22), (x + L * 0.2, y - w * 0.26)], x, y, a)), fill=hl, width=max(1, int(0.6 * S)))


def dragonfly(im, x, y, a, k=1.0):
    big = im; im = new()
    ox, oy = x, y; x, y = 64, 64
    wl = new(); wd = ImageDraw.Draw(wl)
    for side in (-1, 1):
        for j, off in enumerate((-2.5, 2.5)):
            L = 17 - j * 2
            wa = side * (math.pi / 2 + (0.25 if j == 0 else -0.2))
            w = [(x + off, y)]
            for i in range(9):
                t = i / 8.0
                w.append((x + off + math.cos(wa) * L * t + math.cos(wa + math.pi / 2) * 2.6 * math.sin(math.pi * t),
                          y + math.sin(wa) * L * t + math.sin(wa + math.pi / 2) * 2.6 * math.sin(math.pi * t)))
            for i in range(9):
                t = 1 - i / 8.0
                w.append((x + off + math.cos(wa) * L * t - math.cos(wa + math.pi / 2) * 2.0 * math.sin(math.pi * t),
                          y + math.sin(wa) * L * t - math.sin(wa + math.pi / 2) * 2.0 * math.sin(math.pi * t)))
            wd.polygon(sc(rot(w, x, y, a)), fill=(210, 226, 232, 110), outline=(90, 100, 110, 200))
            wd.line(sc(rot([(x + off, y), (x + off + math.cos(wa) * L, y + math.sin(wa) * L)], x, y, a)), fill=(80, 90, 100, 160), width=max(1, int(0.3 * S)))
    im.alpha_composite(wl)
    d = ImageDraw.Draw(im)
    d.line(sc(rot([(x - 20, y), (x + 4, y)], x, y, a)), fill=OL, width=int(2.0 * S))
    d.line(sc(rot([(x - 20, y), (x + 4, y)], x, y, a)), fill=(46, 120, 128, 255), width=int(1.2 * S))
    for i in range(6):
        xx = x - 18 + i * 3.2
        d.line(sc(rot([(xx, y - 0.9), (xx, y + 0.9)], x, y, a)), fill=(20, 40, 44, 255), width=max(1, int(0.3 * S)))
    d.ellipse(sc(rot([(x + 2, y - 2.4)], x, y, a) + rot([(x + 7, y + 2.4)], x, y, a)), fill=(46, 110, 120, 255), outline=OL)
    hx, hy = rot([(x + 7.5, y)], x, y, a)[0]
    d.ellipse(sc([(hx - 2.2, hy - 2.2), (hx + 2.2, hy + 2.2)]), fill=(70, 150, 120, 255), outline=OL)
    sz = int(W * k)
    im = im.resize((sz, sz), Image.LANCZOS)
    lay = new(); lay.paste(im, (int(ox * S - sz / 2), int(oy * S - sz / 2)))
    big.alpha_composite(lay)


BEETLES = [(40, 120, 70, 255), (40, 80, 150, 255), (110, 60, 130, 255), (150, 110, 40, 255), (40, 110, 120, 255)]


def insects(seed):
    random.seed(seed)
    im = new()
    cx, cy = 64 + random.uniform(-4, 4), 64 + random.uniform(-4, 4)
    pitch_smear(im, cx, cy, 36, 26, seed + 7, a=235)
    lay = new(); d = ImageDraw.Draw(lay)
    bugs = []
    for k in range(6 + seed % 3):
        a = random.uniform(0, 2 * math.pi); rr = 4 + random.uniform(0, 24) ** 0.95
        bugs.append((cy + math.sin(a) * rr * 0.72, cx + math.cos(a) * rr))
    bugs.sort()
    for y, x in bugs:
        beetle(d, x, y, random.uniform(9, 13), random.uniform(0, 6.3), random.choice(BEETLES))
    im.alpha_composite(lay)
    if seed % 3 != 2:
        dragonfly(im, cx + random.uniform(-4, 6), cy + random.uniform(-4, 4), random.uniform(-0.6, 0.6), 1.5)
    # a fresh sheen over the lot, where the pitch has crept over them
    gl = new(); gd = ImageDraw.Draw(gl)
    gd.arc(sc([(cx - 30, cy - 22), (cx + 10, cy + 6)]), 200, 260, fill=(220, 224, 236, 150), width=int(0.8 * S))
    gd.arc(sc([(cx - 6, cy - 4), (cx + 34, cy + 24)]), 20, 70, fill=(180, 190, 200, 110), width=int(0.7 * S))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(0.3 * S)))
    return im


for i, L in enumerate('ABC'):
    save(feathers(5220 + i), 'MiredFeathers', 'MiredFeathers' + L)
    save(torches(5230 + i), 'SpentTorches', 'SpentTorches' + L)
    save(insects(5240 + i), 'MiredInsects', 'MiredInsects' + L)
print('ok')
