# Round 536 (14 Dec): the sponge cathedral's stone pews, shell rosettes and glass rope sponges (PitPlacesF.cs, SpongesLayout).
#   python art_sponges536.py <OpenSeas Textures>/Cesspit/Features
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




def enlarge(im, f):
    w = int(W * f); big = im.resize((w, w), Image.LANCZOS)
    out = new(); o = (W - w) // 2
    out.alpha_composite(big.crop((-o, -o, -o + W, -o + W)) if o < 0 else big, (0, 0) if o < 0 else (o, o))
    return out


def stone(d, rnd, x0, y0, x1, y1, base):
    # a flat stone seen from above: a rough rounded slab with a lighter top and a crack or two
    pts = []
    cx, cy, rx, ry = (x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2, (y1 - y0) / 2
    for k in range(14):
        a = k / 14 * 2 * math.pi
        r = 1 + rnd.uniform(-0.1, 0.06)
        pts.append((cx + math.cos(a) * rx * r * (1.0 if abs(math.cos(a)) < 0.7 else 0.97), cy + math.sin(a) * ry * r))
    j = rnd.randint(-16, 16); w = rnd.randint(-4, 4)
    col = (max(0, min(255, base[0] + j + w)), max(0, min(255, base[1] + j)), max(0, min(255, base[2] + j - w)))
    d.polygon(sc(pts), fill=col + (255,), outline=OL)
    d.polygon(sc([(cx + (x - cx) * 0.7 - 0.6, cy + (y - cy) * 0.6 - 0.8) for x, y in pts]), fill=lerp(col, (236, 234, 226), 0.28) + (255,))
    if rnd.random() < 0.5:
        d.line(sc([(cx - rx * 0.4, cy + rnd.uniform(-ry, ry) * 0.4), (cx + rx * 0.2, cy + rnd.uniform(-ry, ry) * 0.4)]), fill=lerp(col, (40, 40, 40), 0.4) + (255,), width=int(0.6 * S))


def pew(seed):
    rnd = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    x0, x1 = 50, 78
    y = 14
    rows = []
    while y < 112:                                                     # the lower course: big slabs across the bench
        h = rnd.uniform(9, 14)
        rows.append((y, min(114, y + h)))
        y += h + rnd.uniform(-0.5, 0.8)
    for (a, b) in rows:
        stone(d, rnd, x0 + rnd.uniform(-1.5, 1), a, x1 + rnd.uniform(-1, 1.5), b, (128, 126, 120))
    # the seat: a long top course of thinner slabs, a little narrower, with the worn hollow in one
    y = 18; k = 0
    hollow = rnd.randrange(0, 4)
    while y < 106:
        h = rnd.uniform(16, 24)
        b = min(108, y + h)
        stone(d, rnd, x0 + 3 + rnd.uniform(-1, 1), y, x1 - 3 + rnd.uniform(-1, 1), b, (150, 148, 140))
        if k == hollow:
            cy = (y + b) / 2
            d.ellipse(sc([(x0 + 8, cy - 4), (x1 - 8, cy + 4)]), fill=(122, 120, 114, 255))
            d.ellipse(sc([(x0 + 9, cy - 2.6), (x1 - 10, cy + 2)]), fill=(170, 168, 160, 255))
        y = b + rnd.uniform(0, 0.8); k += 1
    for k in range(rnd.randint(2, 4)):                                 # a little sand drifted against its foot
        yy = rnd.uniform(24, 104)
        d.ellipse(sc([(x0 - 6, yy - 3), (x0 + 1, yy + 3)]), fill=(214, 206, 180, 200))
    shadow(im, 64, 64, 18, 52, 90)
    drop_shadow(im, lay, 90, 1.5, 2, 1.4)
    return im


def scallop(d, cx, cy, r, ang, col):
    pts = [(cx, cy)]
    for k in range(13):
        a = math.radians(ang - 70 + k * 140 / 12)
        rr = r * (1 + 0.06 * math.cos(k * math.pi))
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr))
    d.polygon(sc(pts), fill=col + (255,), outline=OL)
    for k in range(1, 6):                                              # its ribs
        a = math.radians(ang - 60 + k * 120 / 6)
        d.line(sc([(cx, cy), (cx + math.cos(a) * r * 0.92, cy + math.sin(a) * r * 0.92)]), fill=lerp(col, (90, 60, 40), 0.35) + (255,), width=max(1, int(0.5 * S)))
    a = math.radians(ang + 180)
    d.polygon(sc([(cx + math.cos(a + 0.9) * r * 0.3, cy + math.sin(a + 0.9) * r * 0.3), (cx, cy), (cx + math.cos(a - 0.9) * r * 0.3, cy + math.sin(a - 0.9) * r * 0.3)]), fill=lerp(col, (255, 255, 255), 0.2) + (255,), outline=OL)


def coin(d, x, y, gold):
    c = (232, 196, 80) if gold else (200, 204, 210)
    d.ellipse(sc([(x - 2.6, y - 2.6), (x + 2.6, y + 2.6)]), fill=c + (255,), outline=OL)
    d.ellipse(sc([(x - 1.4, y - 1.6), (x + 0.4, y - 0.2)]), fill=lerp(c, (255, 255, 255), 0.5) + (255,))


def rose(seed):
    rnd = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64, 64
    pal = [(236, 196, 170), (240, 222, 196), (220, 150, 120), (246, 236, 220), (210, 170, 200), (236, 180, 120)]
    outer = rnd.choice([12, 14]); a0 = rnd.uniform(0, 30)
    c1, c2 = rnd.sample(pal, 2)
    for k in range(outer):                                             # the outer ring, scallops pointing out
        a = a0 + k * 360 / outer
        x, y = cx + math.cos(math.radians(a)) * 38, cy + math.sin(math.radians(a)) * 38
        scallop(d, x - math.cos(math.radians(a)) * 6, y - math.sin(math.radians(a)) * 6, 11, a, c1 if k % 2 == 0 else c2)
    c3 = rnd.choice(pal)
    for k in range(8):                                                 # the inner ring, cockles
        a = a0 + 22.5 + k * 45
        x, y = cx + math.cos(math.radians(a)) * 20, cy + math.sin(math.radians(a)) * 20
        scallop(d, x - math.cos(math.radians(a)) * 4, y - math.sin(math.radians(a)) * 4, 8, a, c3)
    # the whelk in the middle, a spiral
    d.ellipse(sc([(cx - 9, cy - 9), (cx + 9, cy + 9)]), fill=(232, 214, 186, 255), outline=OL)
    pts = [(cx + math.cos(t) * (8 - t * 0.55), cy + math.sin(t) * (8 - t * 0.55)) for t in [i * 0.25 for i in range(52)]]
    d.line(sc(pts), fill=(170, 130, 96, 255), width=int(0.9 * S))
    for k in range(rnd.randint(5, 8)):                                 # coins pushed in among the shells, for luck
        a = rnd.uniform(0, 360); r = rnd.choice([12, 29, 30, 47])
        coin(d, cx + math.cos(math.radians(a)) * r, cy + math.sin(math.radians(a)) * r, rnd.random() < 0.2)
    shadow(im, 64, 64, 50, 50, 60)
    drop_shadow(im, lay, 70, 0.8, 1.2, 1.0)
    return im


def rope_sponge(lay, rnd, bx, by, h, lean):
    d = ImageDraw.Draw(lay)
    tx, ty = bx + lean, by - h
    for k in range(4):                                                 # the rope: strands of glass twisted round each other
        pts = []
        for j in range(25):
            t = j / 24
            x = bx + (tx - bx) * t + math.sin(t * 14 + k * 1.6) * 1.5
            y = by + (ty - by) * t
            pts.append((x, y))
        d.line(sc(pts), fill=(214, 234, 236, 220) if k % 2 else (170, 200, 206, 220), width=max(1, int(0.8 * S)))
    d.line(sc([(bx, by), (tx, ty)]), fill=(250, 255, 255, 140), width=max(1, int(0.4 * S)))
    # the cup of lace at the top
    w = rnd.uniform(9, 12)
    cup = [(tx - w, ty - 12), (tx + w, ty - 12), (tx + 2.5, ty + 1), (tx - 2.5, ty + 1)]
    d.polygon(sc(cup), fill=(206, 228, 230, 170), outline=(120, 150, 156, 255))
    for k in range(6):                                                 # the lattice
        x = tx - w + k * w * 2 / 5
        d.line(sc([(x, ty - 12), (tx + (x - tx) * 0.25, ty)]), fill=(240, 252, 252, 220), width=max(1, int(0.5 * S)))
    for k in range(3):
        y = ty - 10 + k * 4; f = 1 - (k + 1) / 4 * 0.75
        d.line(sc([(tx - w * f, y), (tx + w * f, y)]), fill=(240, 252, 252, 200), width=max(1, int(0.5 * S)))
    d.ellipse(sc([(tx - w, ty - 14.5), (tx + w, ty - 9.5)]), fill=(150, 186, 192, 200), outline=(120, 150, 156, 255))
    d.ellipse(sc([(bx - 3, by - 1.5), (bx + 3, by + 1.5)]), fill=(120, 116, 104, 255))    # where it goes into the silt


def rope_sponges(seed):
    rnd = random.Random(seed)
    im = new()
    n = rnd.choice([2, 3, 3])
    lay = new()
    spots = [(48, 108), (78, 104), (62, 116)][:n]
    spots.sort(key=lambda s: s[1])
    for (x, y) in spots:
        rope_sponge(lay, rnd, x + rnd.uniform(-4, 4), y, rnd.uniform(56, 84), rnd.uniform(-14, 14))
    for (x, y) in spots: shadow(im, x + 10, y, 14, 4, 70)
    glow = lay.filter(ImageFilter.GaussianBlur(2.5 * S)); im.alpha_composite(Image.blend(Image.new('RGBA', (W, W), (0, 0, 0, 0)), glow, 0.5))
    drop_shadow(im, lay, 50, 1, 1.5, 1.2)
    return im


for i, L in enumerate('ABC'):
    save(enlarge(pew(5360 + i), 1.05), 'StonePews', 'StonePews' + L)
    save(rose(5363 + i), 'ShellRose', 'ShellRose' + L)
    save(enlarge(rope_sponges(5366 + i), 1.0), 'GlassRopeSponges', 'GlassRopeSponges' + L)
print('ok')
