# Round 528 of the perfect cesspit: the bandstand's gravel walks (PitPlacesC.cs, the end of BandstandLayout).
#   Programmes A/B/C   two or three concert programmes blown flat on the gravel, gone the colour of weak tea: a crest
#                      and a title at the top, the order of the marches in lines, one still folded with its crease
#   Hopscotch A/B/C    a hopscotch grid chalked on the gravel, the squares numbered, a half moon at the top, the
#                      throwing stone lying in one of the squares; the chalk half washed off
#   DaisyChains A/B/C  a scatter of daisies in the lawn, half closed, and a daisy chain dropped among them in a loop
#   128x128 each, drawn at 4x and brought down.
#   python art_bandstand528.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops, ImageFont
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



def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




PAPER, TEA, PRINT = (236, 222, 186, 255), (204, 182, 136, 255), (70, 56, 50, 255)


def rot(cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return lambda px, py: (cx + px * ca - py * sa, cy + px * sa + py * ca)


def sheet(im, cx, cy, a, w, h, rnd, folded):
    r = rot(cx, cy, a)
    corners = [r(-w / 2, -h / 2), r(w / 2, -h / 2 + rnd.uniform(-1, 1)), r(w / 2 + rnd.uniform(-1, 1), h / 2), r(-w / 2, h / 2)]
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(corners), fill=PAPER, outline=OL)
    # water stain: tea at the edges, blotches
    stain = new(); sd = ImageDraw.Draw(stain)
    for k in range(5):
        px, py = rnd.uniform(-w / 2, w / 2), rnd.uniform(-h / 2, h / 2)
        q = r(px, py); rr = rnd.uniform(3, 7)
        sd.ellipse(sc([(q[0] - rr, q[1] - rr), (q[0] + rr, q[1] + rr)]), fill=TEA[:3] + (150,))
    stain = stain.filter(ImageFilter.GaussianBlur(1.6 * S))
    mask = lay.split()[3]
    st = Image.new('RGBA', (W, W), (0, 0, 0, 0)); st.paste(stain, (0, 0), mask)
    lay.alpha_composite(st)
    d = ImageDraw.Draw(lay)
    # the crest and title
    cq = r(0, -h / 2 + 5)
    d.ellipse(sc([(cq[0] - 2.6, cq[1] - 2.6), (cq[0] + 2.6, cq[1] + 2.6)]), outline=(150, 40, 40, 255), width=int(0.8 * S))
    d.line(sc([r(-w / 2 + 4, -h / 2 + 10), r(w / 2 - 4, -h / 2 + 10)]), fill=PRINT, width=int(1.6 * S))
    # the order of the marches
    y = -h / 2 + 15
    while y < h / 2 - 4:
        L = rnd.uniform(0.45, 0.85) * (w - 8)
        d.line(sc([r(-w / 2 + 4, y), r(-w / 2 + 4 + L, y)]), fill=PRINT[:3] + (190,), width=int(0.7 * S))
        d.line(sc([r(w / 2 - 7, y), r(w / 2 - 4, y)]), fill=PRINT[:3] + (190,), width=int(0.7 * S))
        y += 3.2
    if folded:                                                                                               # the crease, one half lit
        d.line(sc([r(0, -h / 2), r(0, h / 2)]), fill=(150, 130, 96, 255), width=int(0.9 * S))
        half = new(); hd = ImageDraw.Draw(half)
        hd.polygon(sc([r(0, -h / 2), r(w / 2, -h / 2), r(w / 2, h / 2), r(0, h / 2)]), fill=(255, 250, 230, 60))
        hm = Image.new('RGBA', (W, W), (0, 0, 0, 0)); hm.paste(half, (0, 0), mask); lay.alpha_composite(hm)
    drop_shadow(im, lay, 90, 1.2, 1.8, 1.0)


def programmes(seed):
    rnd = random.Random(seed)
    im = new()
    n = 2 + seed % 2
    spots = [(46, 52), (82, 74), (58, 92), (84, 36)]
    rnd.shuffle(spots)
    for k in range(n):
        x, y = spots[k]
        sheet(im, x + rnd.uniform(-5, 5), y + rnd.uniform(-5, 5), rnd.uniform(-1.2, 1.2), 30, 40, rnd, k == 0)
    return im


CHALK = (244, 242, 236)


def hopscotch(seed):
    rnd = random.Random(seed)
    im = new()
    a = rnd.uniform(-0.5, 0.5) + (math.pi / 2 if seed % 3 == 1 else 0)
    r = rot(64, 64, a)
    s = 11.5                                                                                                 # a square's side
    boxes = []                                                                                               # (cx, cy, number) in grid space, bottom up
    rows = [[1], [2], [3], [4, 5], [6], [7, 8], [9], [10]]
    yy = 5 * s - s / 2
    n = 0
    for row in rows:
        if len(row) == 1: boxes.append((0, yy, row[0]))
        else: boxes.append((-s / 2, yy, row[0])); boxes.append((s / 2, yy, row[1]))
        yy -= s
    top = yy + s / 2
    lay = new(); d = ImageDraw.Draw(lay)
    for (bx, by, k) in boxes:
        q = [r(bx - s / 2, by - s / 2), r(bx + s / 2, by - s / 2), r(bx + s / 2, by + s / 2), r(bx - s / 2, by + s / 2)]
        d.polygon(sc(q), fill=CHALK + (46,))
        d.line(sc(q + [q[0]]), fill=CHALK + (255,), width=int(2.1 * S), joint='curve')
    arc = [r(math.cos(t) * s * 0.8, top - math.sin(t) * s * 0.9) for t in [i * math.pi / 14 for i in range(15)]]
    d.line(sc(arc), fill=CHALK + (255,), width=int(2.1 * S))
    font = ImageFont.load_default(size=int(7.4 * S))
    for (bx, by, k) in boxes:
        tx = Image.new('RGBA', (int(12 * S), int(10 * S)), (0, 0, 0, 0))
        ImageDraw.Draw(tx).text((6 * S, 5 * S), str(k), fill=CHALK + (255,), font=font, stroke_width=int(0.2 * S), stroke_fill=CHALK + (255,), anchor='mm')
        tx = tx.rotate(-math.degrees(a), resample=Image.BICUBIC, expand=True)
        q = r(bx, by)
        lay.alpha_composite(tx, (int(q[0] * S - tx.width / 2), int(q[1] * S - tx.height / 2)))
    # the chalk soft and half washed off: blur a touch, then bite holes in it
    lay = lay.filter(ImageFilter.GaussianBlur(0.35 * S))
    bite = Image.new('L', (W, W), 255); bd = ImageDraw.Draw(bite)
    for k in range(70):
        x, y = rnd.uniform(0, 128), rnd.uniform(0, 128); rr = rnd.uniform(0.8, 3.5)
        bd.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=rnd.randint(110, 210))
    bite = bite.filter(ImageFilter.GaussianBlur(0.6 * S))
    al = ImageChops.multiply(lay.split()[3], bite); lay.putalpha(al)
    im.alpha_composite(lay)
    # the throwing stone in one square
    bx, by, k = boxes[[6, 7, 4, 8][seed % 4] if seed % 4 < 4 else 6]
    q = r(bx + rnd.uniform(-2, 2), by + rnd.uniform(-2, 2))
    st = new(); sd = ImageDraw.Draw(st)
    sd.ellipse(sc([(q[0] - 3.6, q[1] - 2.6), (q[0] + 3.6, q[1] + 2.6)]), fill=(120, 116, 124, 255), outline=OL)
    sd.ellipse(sc([(q[0] - 2.2, q[1] - 1.8), (q[0] + 0.4, q[1] - 0.2)]), fill=(176, 172, 180, 255))
    drop_shadow(im, st, 100, 0.8, 1.2, 0.6)
    return im


def daisy(d, x, y, r, rnd, open_=True):
    n = 11
    for k in range(n):
        a = k * 2 * math.pi / n + rnd.uniform(-0.1, 0.1)
        ex, ey = x + math.cos(a) * r, y + math.sin(a) * r
        d.line(sc([(x, y), (ex, ey)]), fill=(120, 96, 100, 255), width=int(r * 0.62 * S))
        d.line(sc([(x, y), (ex, ey)]), fill=(250, 248, 244, 255), width=int(r * 0.42 * S))
        d.ellipse(sc([(ex - 0.5, ey - 0.5), (ex + 0.5, ey + 0.5)]), fill=(226, 120, 150, 255))
    d.ellipse(sc([(x - r * 0.38, y - r * 0.38), (x + r * 0.38, y + r * 0.38)]), fill=(238, 190, 40, 255), outline=(150, 110, 20, 255))


def daisies(seed):
    rnd = random.Random(seed)
    im = new()
    blurred_on(im, lambda d: [d.ellipse(sc([(x - 9, y - 7), (x + 9, y + 7)]), fill=(120, 138, 70, 90)) for x, y in [(rnd.uniform(30, 98), rnd.uniform(30, 98)) for k in range(5)]], 2.4, (120, 138, 70))   # the uncut strip
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(9 + seed % 3):                                                                          # the daisies, some leaves under them
        x, y = rnd.uniform(16, 112), rnd.uniform(16, 112)
        for j in range(3):
            a = rnd.uniform(0, 6.28)
            d.line(sc([(x, y), (x + math.cos(a) * 6, y + math.sin(a) * 6)]), fill=(70, 110, 50, 255), width=int(2.4 * S))
        daisy(d, x, y, rnd.uniform(3.2, 4.4), rnd)
    cx, cy, R = 64 + rnd.uniform(-8, 8), 64 + rnd.uniform(-8, 8), rnd.uniform(20, 26)                      # the chain
    pts = []
    for k in range(18 if seed % 3 else 13):
        a = k * 2 * math.pi / 18 + seed
        rr = R * (1 + 0.18 * math.sin(k * 1.3 + seed))
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8))
    d.line(sc(spline(pts, 4)), fill=(60, 96, 44, 255), width=int(1.6 * S))
    for (x, y) in pts: daisy(d, x, y, 3.0, rnd)
    drop_shadow(im, lay, 70, 0.8, 1.2, 0.7)
    return im


for i, L in enumerate('ABC'):
    save(daisies(5286 + i), 'DaisyChains', 'DaisyChains' + L)
    save(programmes(5280 + i), 'Programmes', 'Programmes' + L)
    save(hopscotch(5283 + i), 'Hopscotch', 'Hopscotch' + L)
print('ok')
