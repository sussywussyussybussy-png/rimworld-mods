# Round 457 of the perfect cesspit: the drowned observatory's floor (PitPlaces17.cs, the end of StarsLayout).
#   LensShards A/B/C    round the telescopes: what came off them when they were turned down, eyepieces dropped and
#                       rolled, lens glass broken in curved blue-grey shards with a glint on each, a brass lens cap
#   StarPlates A/B/C    in the ring of rooms: the glass plates the sky was taken on, dark, pricked with stars,
#                       fanned out of their paper sleeves where a drawer was emptied, one cracked across
#   ChalkSums A/B/C     on the slate of the hall: the astronomers' reckonings in chalk, half trodden out, arcs with
#                       their degrees ticked off, a star circled and crossed, columns of figures, the chalk's end
#   DomeSheets A/B/C    outside, round the walls: copper sheathing come off the dome, curved, riveted along its seams,
#                       gone to verdigris but for where it was bent and the copper shows, and the black of the inside
#   128x128 each, drawn at 4x and brought down.
#   python art_observatoryfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def drop(lay, im, a=80):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)


def shard(d, rng, cx, cy, s):
    # a curved piece of lens: a wedge of an arc, pale blue-grey, a white glint on its curve
    a0 = rng.uniform(0, 6.28); sp = rng.uniform(0.5, 1.1); R = s * rng.uniform(1.6, 2.4)
    ox, oy = cx - math.cos(a0) * R, cy - math.sin(a0) * R
    pts = [(ox + math.cos(a0 + sp * (i / 6 - 0.5)) * R, oy + math.sin(a0 + sp * (i / 6 - 0.5)) * R) for i in range(7)]
    inner = R - s * rng.uniform(0.6, 1.0)
    pts += [(ox + math.cos(a0 + sp * 0.3) * inner, oy + math.sin(a0 + sp * 0.3) * inner),
            (ox + math.cos(a0 - sp * 0.2) * (inner + s * 0.3), oy + math.sin(a0 - sp * 0.2) * (inner + s * 0.3))]
    d.polygon(sc(pts), fill=rng.choice([(150, 176, 186, 200), (170, 196, 204, 190), (132, 160, 172, 210)]), outline=(52, 64, 70, 255))
    d.line(sc(pts[1:5]), fill=(240, 252, 255, 230), width=max(1, int(0.7 * S)))


def barrel(d, cx, cy, a, L, r):
    # an eyepiece: a brass tube, its knurled ring, the glass at the end
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
    brass, dark, lit = (176, 138, 66, 255), (112, 82, 34, 255), (228, 198, 120, 255)
    d.polygon(sc([P(-L / 2, -r), P(L / 2, -r), P(L / 2, r), P(-L / 2, r)]), fill=brass, outline=OL)
    d.polygon(sc([P(-L / 2 - 1.5, -r * 1.3), P(-L / 2 + 4, -r * 1.3), P(-L / 2 + 4, r * 1.3), P(-L / 2 - 1.5, r * 1.3)]), fill=dark, outline=OL)
    for k in range(6):
        u = -L / 2 - 1 + k * 0.9
        d.line(sc([P(u, -r * 1.25), P(u, r * 1.25)]), fill=(70, 50, 20, 255), width=max(1, int(0.35 * S)))
    d.line(sc([P(-L / 2 + 5, -r * 0.55), P(L / 2 - 1, -r * 0.55)]), fill=lit, width=max(1, int(0.9 * S)))
    ex, ey = P(L / 2, 0)
    d.ellipse(sc([(ex - r * 0.6, ey - r * 0.6), (ex + r * 0.6, ey + r * 0.6)]), fill=(120, 160, 176, 255), outline=OL)


def lens_shards(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    kind = seed % 3
    cx, cy = 64 + rng.uniform(-8, 8), 64 + rng.uniform(-8, 8)
    if kind == 0:
        barrel(d, cx, cy, rng.uniform(0, 6.28), 26, 4.5)
    elif kind == 1:                                                           # a whole lens, cracked across
        r = 13
        d.ellipse(sc([(cx - r - 2.5, cy - r - 2.5), (cx + r + 2.5, cy + r + 2.5)]), fill=(150, 112, 50, 255), outline=OL)
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=(140, 170, 182, 215), outline=(60, 50, 30, 255))
        a = rng.uniform(0, 6.28)
        for k in range(3):
            t = a + k * 2.1 + rng.uniform(-0.3, 0.3)
            m = (cx + math.cos(t) * r * 0.2, cy + math.sin(t) * r * 0.2)
            e = (cx + math.cos(t + 0.2) * r, cy + math.sin(t + 0.2) * r)
            d.line(sc([(cx, cy), m, e]), fill=(236, 248, 252, 230), width=max(1, int(0.5 * S)))
        d.arc(sc([(cx - r * 0.75, cy - r * 0.75), (cx + r * 0.75, cy + r * 0.75)]), 200, 250, fill=(255, 255, 255, 220), width=int(1.2 * S))
    else:                                                                     # a lens cap, fallen face up, and its eyepiece
        r = 9
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=(40, 34, 30, 255), outline=OL)
        d.ellipse(sc([(cx - r * 0.7, cy - r * 0.7), (cx + r * 0.7, cy + r * 0.7)]), fill=(58, 50, 44, 255), outline=(20, 18, 16, 255))
        d.arc(sc([(cx - r * 0.8, cy - r * 0.8), (cx + r * 0.8, cy + r * 0.8)]), 200, 260, fill=(140, 128, 110, 255), width=int(0.8 * S))
        a = rng.uniform(0, 6.28)
        barrel(d, cx + math.cos(a) * 20, cy + math.sin(a) * 20, a + 1.3, 18, 3.4)
    for k in range(rng.randint(9, 14)):
        a = rng.uniform(0, 6.28); r = rng.uniform(14, 40)
        shard(d, rng, cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85, rng.uniform(2, 4.2))
    drop(lay, im)
    return im


def plate(d, rng, cx, cy, a, w, h, cracked):
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
    d.polygon(sc([P(-w / 2, -h / 2), P(w / 2, -h / 2), P(w / 2, h / 2), P(-w / 2, h / 2)]), fill=(46, 54, 52, 245), outline=OL)
    d.polygon(sc([P(-w / 2 + 2, -h / 2 + 2), P(w / 2 - 2, -h / 2 + 2), P(w / 2 - 2, h / 2 - 2), P(-w / 2 + 2, h / 2 - 2)]), fill=(64, 74, 72, 245))
    for k in range(rng.randint(18, 30)):                                       # the stars it took
        u, v = rng.uniform(-w / 2 + 3, w / 2 - 3), rng.uniform(-h / 2 + 3, h / 2 - 3)
        q = P(u, v); s = rng.choice([0.5, 0.6, 0.8, 1.2])
        d.ellipse(sc([(q[0] - s, q[1] - s), (q[0] + s, q[1] + s)]), fill=(226, 232, 224, 255))
    q = P(-w / 2 + 3.5, h / 2 - 3.5)                                          # the label: a strip of paper, a scrawl
    d.polygon(sc([P(-w / 2 + 2, h / 2 - 6), P(-w / 2 + 12, h / 2 - 6), P(-w / 2 + 12, h / 2 - 2), P(-w / 2 + 2, h / 2 - 2)]), fill=(214, 200, 170, 255))
    d.line(sc([P(-w / 2 + 3.5, h / 2 - 4), P(-w / 2 + 10.5, h / 2 - 4)]), fill=(70, 60, 50, 255), width=max(1, int(0.5 * S)))
    d.line(sc([P(-w / 2 + 1, -h / 2 + 1), P(w / 2 - 1, -h / 2 + 1)]), fill=(200, 220, 214, 160), width=max(1, int(0.6 * S)))
    if cracked:
        u0 = rng.uniform(-w / 3, w / 3)
        d.line(sc([P(u0, -h / 2), P(u0 + rng.uniform(-4, 4), -2), P(u0 + rng.uniform(-6, 6), h / 2)]), fill=(210, 230, 228, 255), width=max(1, int(0.7 * S)))


def star_plates(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    a0 = rng.uniform(0, 6.28)
    # the sleeve they came out of
    ca, sa = math.cos(a0 + 0.4), math.sin(a0 + 0.4)
    sx, sy = cx - ca * 20, cy - sa * 20
    def S2(u, v): return (sx + ca * u - sa * v, sy + sa * u + ca * v)
    d.polygon(sc([S2(-18, -14), S2(18, -14), S2(18, 14), S2(-18, 14)]), fill=(190, 170, 130, 255), outline=OL)
    d.line(sc([S2(-18, -14), S2(0, 0), S2(-18, 14)]), fill=(150, 130, 92, 255), width=max(1, int(0.6 * S)))
    n = 2 + seed % 3
    for k in range(n):
        a = a0 + k * rng.uniform(0.3, 0.6)
        plate(d, rng, cx + math.cos(a) * k * 6, cy + math.sin(a) * k * 6, a, 34, 26, k == n - 1 and seed % 2 == 0)
    if seed % 2 == 1:                                                         # pieces of one broken
        for k in range(5):
            x, y = cx + rng.uniform(-30, 30), cy + rng.uniform(18, 34)
            s = rng.uniform(3, 6); a = rng.uniform(0, 6.28)
            pts = [(x + math.cos(a + t) * s * rng.uniform(0.6, 1.1), y + math.sin(a + t) * s * rng.uniform(0.6, 1.1)) for t in (0, 2.1, 4.2)]
            d.polygon(sc(pts), fill=(60, 70, 68, 240), outline=OL)
    drop(lay, im)
    return im


def chalk_sums(seed):
    rng = random.Random(seed)
    im = new()
    ch = new(); d = ImageDraw.Draw(ch)
    C = (232, 230, 220, 200)
    lw = max(1, int(0.9 * S))
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    kind = seed % 3
    if kind == 0:                                                             # an arc, its degrees ticked off
        R = rng.uniform(30, 40); a0 = rng.uniform(0, 6.28)
        ox, oy = cx - math.cos(a0) * R * 0.5, cy - math.sin(a0) * R * 0.5
        d.arc(sc([(ox - R, oy - R), (ox + R, oy + R)]), math.degrees(a0) - 50, math.degrees(a0) + 50, fill=C, width=lw)
        for k in range(11):
            t = a0 + math.radians(-50 + k * 10); L = 4 if k % 5 == 0 else 2.2
            d.line(sc([(ox + math.cos(t) * R, oy + math.sin(t) * R), (ox + math.cos(t) * (R - L), oy + math.sin(t) * (R - L))]), fill=C, width=lw)
        d.line(sc([(ox, oy), (ox + math.cos(a0 + 0.3) * R, oy + math.sin(a0 + 0.3) * R)]), fill=C, width=lw)
        d.line(sc([(ox, oy), (ox + math.cos(a0 - 0.5) * R, oy + math.sin(a0 - 0.5) * R)]), fill=C, width=lw)
    elif kind == 1:                                                           # a star circled and crossed, sight lines to it
        r = 7
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), outline=C, width=lw)
        d.line(sc([(cx - r - 4, cy), (cx + r + 4, cy)]), fill=C, width=lw)
        d.line(sc([(cx, cy - r - 4), (cx, cy + r + 4)]), fill=C, width=lw)
        for k in range(3):
            a = rng.uniform(0, 6.28); L = rng.uniform(28, 44)
            d.line(sc([(cx + math.cos(a) * (r + 2), cy + math.sin(a) * (r + 2)), (cx + math.cos(a) * L, cy + math.sin(a) * L)]), fill=C, width=lw)
            ex, ey = cx + math.cos(a) * L, cy + math.sin(a) * L
            d.ellipse(sc([(ex - 1.5, ey - 1.5), (ex + 1.5, ey + 1.5)]), fill=C)
    else:                                                                     # a column of figures and a line under it
        x0, y0 = cx - 18, cy - 26
        for row in range(6):
            x = x0
            for k in range(rng.randint(3, 5)):
                g = rng.randint(0, 3); y = y0 + row * 8
                if g == 0: d.ellipse(sc([(x, y), (x + 3.5, y + 5)]), outline=C, width=lw)
                elif g == 1: d.line(sc([(x + 1.5, y), (x + 1.5, y + 5)]), fill=C, width=lw)
                elif g == 2: d.line(sc([(x, y + 1), (x + 3, y), (x + 3.5, y + 2), (x, y + 5), (x + 3.5, y + 5)]), fill=C, width=lw)
                else: d.line(sc([(x + 3.5, y), (x, y + 3.5), (x + 3.5, y + 3.5), (x + 2.5, y + 1), (x + 2.5, y + 5.5)]), fill=C, width=lw)
                x += 5.5
        d.line(sc([(x0 - 2, y0 + 47), (x0 + 30, y0 + 47)]), fill=C, width=lw)
        d.line(sc([(x0 - 2, y0 + 49), (x0 + 30, y0 + 49)]), fill=C, width=lw)
    # trodden: erase in scuffs
    er = Image.new('L', (W, W), 255); de = ImageDraw.Draw(er)
    for k in range(rng.randint(3, 5)):
        x, y = cx + rng.uniform(-30, 30), cy + rng.uniform(-30, 30)
        de.ellipse(sc([(x - 7, y - 4), (x + 7, y + 4)]), fill=rng.choice([0, 60, 110]))
    er = er.filter(ImageFilter.GaussianBlur(2 * S))
    ch.putalpha(ImageChops.multiply(ch.split()[3], er))
    # the dust smeared off it
    def smear(dd):
        for k in range(5):
            x, y = cx + rng.uniform(-26, 26), cy + rng.uniform(-26, 26)
            dd.ellipse(sc([(x - 9, y - 5), (x + 9, y + 5)]), fill=(230, 228, 218, 40))
    blurred(im, smear, 3)
    im.alpha_composite(ch.filter(ImageFilter.GaussianBlur(0.3 * S)))
    # the chalk's end, dropped
    lay = new(); dd = ImageDraw.Draw(lay)
    a = rng.uniform(0, 6.28); x, y = cx + rng.uniform(14, 26), cy + rng.uniform(14, 26)
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
    dd.polygon(sc([P(-5, -1.8), P(5, -1.8), P(5.6, 0), P(5, 1.8), P(-5, 1.8)]), fill=(236, 234, 226, 255), outline=OL)
    dd.line(sc([P(-4, -0.8), P(4, -0.8)]), fill=(255, 255, 255, 255), width=max(1, int(0.5 * S)))
    drop(lay, im)
    return im


def dome_sheets(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    n = 1 + seed % 2
    for k in range(n):
        cx, cy = 64 + rng.uniform(-10, 10) + (k - 0.5) * 20 * (n - 1), 64 + rng.uniform(-10, 10)
        a = rng.uniform(0, 6.28); ca, sa = math.cos(a), math.sin(a)
        def P(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
        Lh, Wh, bow = rng.uniform(20, 28) / (1 + 0.3 * k), rng.uniform(11, 15), rng.uniform(3, 7)
        top = [P(u, -Wh + bow * (1 - (u / Lh) ** 2)) for u in [Lh * (i / 8 - 0.5) * 2 for i in range(9)]]
        bot = [P(u, Wh + bow * (1 - (u / Lh) ** 2) * 0.6) for u in [Lh * (i / 8 - 0.5) * 2 for i in range(9)]]
        poly = top + bot[::-1]
        d.polygon(sc(poly), fill=(86, 150, 128, 255), outline=OL)
        # the curve shading: a darker band down one side, the inside showing black where it curls
        band = top + [P(Lh, -Wh * 0.35), P(-Lh, -Wh * 0.35)]
        d.polygon(sc(top + [P(u, -Wh * 0.3 + bow * 0.7 * (1 - (u / Lh) ** 2)) for u in [Lh * (i / 8 - 0.5) * 2 for i in range(9)]][::-1]), fill=(64, 118, 100, 255))
        d.polygon(sc([P(Lh, -Wh + 1), P(Lh + 3, -Wh * 0.2), P(Lh, Wh * 0.4)]), fill=(34, 30, 28, 255), outline=OL)
        # mottled verdigris
        for j in range(26):
            u, v = rng.uniform(-Lh + 2, Lh - 2), rng.uniform(-Wh * 0.6, Wh * 0.8)
            q = P(u, v + bow * 0.6 * (1 - (u / Lh) ** 2)); r = rng.uniform(1, 2.6)
            d.ellipse(sc([(q[0] - r, q[1] - r * 0.7), (q[0] + r, q[1] + r * 0.7)]), fill=rng.choice([(110, 176, 150, 255), (72, 132, 112, 255), (126, 188, 164, 255)]))
        # a bend where the copper shows
        u0 = rng.uniform(-Lh * 0.4, Lh * 0.4)
        d.line(sc([P(u0, -Wh + bow * (1 - (u0 / Lh) ** 2) + 1), P(u0 + 3, Wh * 0.6)]), fill=(196, 120, 70, 255), width=int(1.4 * S))
        d.line(sc([P(u0 + 0.6, -Wh + bow * (1 - (u0 / Lh) ** 2) + 1.5), P(u0 + 3.4, Wh * 0.5)]), fill=(236, 170, 110, 255), width=max(1, int(0.5 * S)))
        # the rivets along the seams
        for side in (-1, 1):
            for i in range(9):
                u = Lh * (i / 8 - 0.5) * 1.8
                v = (-Wh + 2.5 + bow * (1 - (u / Lh) ** 2)) if side < 0 else (Wh - 2.5 + bow * 0.6 * (1 - (u / Lh) ** 2))
                q = P(u, v)
                d.ellipse(sc([(q[0] - 1.1, q[1] - 1.1), (q[0] + 1.1, q[1] + 1.1)]), fill=(52, 84, 72, 255), outline=(30, 40, 36, 255))
    for k in range(rng.randint(4, 7)):                                        # rivets sprung off
        x, y = 64 + rng.uniform(-40, 40), 64 + rng.uniform(-40, 40)
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(70, 110, 96, 255), outline=OL)
    drop(lay, im, 100)
    return im


for i, L in enumerate('ABC'):
    save(dome_sheets(4580 + i), 'DomeSheets', 'DomeSheets' + L)
    save(lens_shards(457 + i), 'LensShards', 'LensShards' + L)
    save(star_plates(4570 + i), 'StarPlates', 'StarPlates' + L)
    save(chalk_sums(45700 + i), 'ChalkSums', 'ChalkSums' + L)
