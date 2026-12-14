# Round 532 of the perfect cesspit: the drowned nursery's rooms (PitPlaces2.cs, the end of NurseryLayout).
#   ToyBlocks A/B/C    wooden alphabet blocks on the rug: a tower half fallen, a few loose, faded paint, letters
#   Pram A/B/C         a coachbuilt pram: a deep black body on C-springs, tall spoked wheels, a folding hood, a handle
#   NappyBasket A/B/C  a wicker laundry basket of folded white napkins, one or two fallen out beside it
#   128x128 each, drawn at 4x and brought down.
#   python art_nursery532.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




from PIL import ImageFont
FONT = '/usr/share/fonts/truetype/freefont/FreeSansBold.ttf'
BLOCKS = [(196, 84, 70), (80, 118, 176), (214, 178, 70), (98, 150, 92), (226, 214, 186)]


def cube(d, x, y, s, col, letter, rnd):
    # a block in three-quarter view: the top lighter, the front with its letter, the right side darker
    top = lerp(col, (255, 250, 236), 0.35) + (255,); side = lerp(col, (40, 30, 24), 0.35) + (255,)
    h = s * 0.45
    d.polygon(sc([(x, y), (x + s, y), (x + s + h, y - h), (x + h, y - h)]), fill=top, outline=OL)
    d.polygon(sc([(x + s, y), (x + s + h, y - h), (x + s + h, y + s - h), (x + s, y + s)]), fill=side, outline=OL)
    d.rectangle(sc([(x, y), (x + s, y + s)]), fill=col + (255,), outline=OL)
    d.rectangle(sc([(x + s * 0.12, y + s * 0.12), (x + s * 0.88, y + s * 0.88)]), outline=lerp(col, (255, 250, 236), 0.5) + (255,), width=int(0.6 * S))
    f = ImageFont.truetype(FONT, int(s * 0.62 * S))
    lc = lerp(col, (30, 24, 20), 0.7) + (255,) if sum(col) > 400 else (244, 236, 214, 255)
    d.text(((x + s / 2) * S, (y + s / 2 + 0.5) * S), letter, font=f, fill=lc, anchor='mm')


def blocks(seed):
    rnd = random.Random(seed)
    im = new()
    shadow(im, 64, 74, 40, 22, 70)
    lay = new(); d = ImageDraw.Draw(lay)
    letters = list('ABCDEFGHIJKLMNOPRSTW')
    items = []
    # a tower, two or three high, its top block tipped off beside it
    tx, ty = rnd.uniform(44, 64), rnd.uniform(56, 66)
    hgt = rnd.choice([2, 3])
    for k in range(hgt): items.append((tx, ty - k * 15, 15))
    items.append((tx + 20, ty + 6, 15))
    for k in range(rnd.randint(4, 6)):
        for tries in range(30):
            x, y = rnd.uniform(20, 96), rnd.uniform(46, 98)
            if all(abs(x - a) > 19 or abs(y - b) > 19 for a, b, s in items): break
        items.append((x, y, rnd.uniform(12, 15)))
    tower = items[:hgt]
    loose = sorted(items[hgt:], key=lambda t: t[1])
    for x, y, s in loose:
        if y < ty: cube(d, x, y, s, rnd.choice(BLOCKS), rnd.choice(letters), rnd)
    for x, y, s in tower: cube(d, x, y, s, rnd.choice(BLOCKS), rnd.choice(letters), rnd)
    for x, y, s in loose:
        if y >= ty: cube(d, x, y, s, rnd.choice(BLOCKS), rnd.choice(letters), rnd)
    drop_shadow(im, lay, 70)
    return im


PRAM, PRAML, PRAMD = (36, 34, 40), (92, 88, 100), (16, 14, 18)


def wheel(d, cx, cy, r, rnd):
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), outline=OL, width=int(3.2 * S))
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), outline=(60, 58, 62, 255), width=int(1.6 * S))
    for k in range(12):
        a = k * math.pi / 6 + rnd.uniform(0, 0.1)
        d.line(sc([(cx, cy), (cx + math.cos(a) * (r - 1), cy + math.sin(a) * (r - 1))]), fill=(70, 66, 72, 255), width=int(0.6 * S))
    d.ellipse(sc([(cx - 2.4, cy - 2.4), (cx + 2.4, cy + 2.4)]), fill=(170, 160, 120, 255), outline=OL)


def pram(seed):
    rnd = random.Random(seed)
    im = new()
    flip = seed % 2 == 1
    shadow(im, 64, 98, 44, 10, 90)
    lay = new(); d = ImageDraw.Draw(lay)
    # the far wheels, smaller and darker
    wheel(d, 40, 90, 15, rnd); wheel(d, 92, 92, 13, rnd)
    # the C-springs
    for x0 in (44, 84):
        d.arc(sc([(x0 - 6, 64), (x0 + 6, 84)]), 90, 270, fill=OL, width=int(2.2 * S))
        d.arc(sc([(x0 - 6, 64), (x0 + 6, 84)]), 90, 270, fill=(80, 76, 72, 255), width=int(1 * S))
    d.line(sc([(38, 86), (96, 88)]), fill=OL, width=int(2 * S))
    # the body: a deep boat of black lacquer
    body = spline([(26, 46), (30, 66), (46, 74), (84, 74), (100, 62), (102, 46)], 8)
    d.polygon(sc(body), fill=PRAM + (255,), outline=OL)
    d.line(sc(spline([(30, 54), (50, 64), (84, 64), (98, 52)], 8)), fill=(150, 130, 70, 255), width=int(0.9 * S))      # the gilt line
    blurred(lay, lambda dd: dd.line(sc([(40, 52), (84, 52)]), fill=PRAML + (160,), width=int(4 * S)), 1.5)
    d = ImageDraw.Draw(lay)
    # the blanket, silted grey
    d.polygon(sc(spline([(32, 46), (50, 40), (76, 42), (96, 46), (80, 50), (46, 50)], 6)), fill=(150, 146, 136, 255), outline=OL)
    # the hood, folded back in ribs over the head end
    hood = spline([(26, 46), (24, 28), (34, 14), (52, 10), (60, 20), (58, 46)], 8)
    d.polygon(sc(hood), fill=(46, 44, 50, 255), outline=OL)
    for k in range(4):
        t = 0.25 + k * 0.17
        d.arc(sc([(28 + k * 2, 14 + k * 4), (60 - k * 1, 78 - k * 4)]), 180, 270, fill=(90, 86, 96, 255), width=int(0.8 * S))
    # the handle, bright where it was pushed
    d.line(sc([(100, 50), (118, 30)]), fill=OL, width=int(2.6 * S)); d.line(sc([(100, 50), (118, 30)]), fill=(70, 66, 60, 255), width=int(1.2 * S))
    d.line(sc([(114, 28), (122, 32)]), fill=OL, width=int(3.4 * S)); d.line(sc([(114, 28), (122, 32)]), fill=(196, 180, 140, 255), width=int(2 * S))
    # the near wheels
    wheel(d, 34, 94, 18, rnd); wheel(d, 96, 96, 15, rnd)
    drop_shadow(im, lay, 60)
    if flip: im = im.transpose(Image.FLIP_LEFT_RIGHT)
    return im


WICK, WICKL, WICKD = (176, 140, 88), (214, 184, 128), (118, 88, 52)


def basket(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 60 + rnd.uniform(-4, 4), 62
    shadow(im, cx, cy + 6, 40, 26, 90)
    lay = new(); d = ImageDraw.Draw(lay)
    # napkins fallen out beside it
    for k in range(rnd.randint(1, 2)):
        x, y = cx + rnd.choice([-1, 1]) * rnd.uniform(36, 46), cy + rnd.uniform(14, 30)
        a = rnd.uniform(0, math.pi)
        pts = [(x + math.cos(a + j * math.pi / 2) * 11, y + math.sin(a + j * math.pi / 2) * 7) for j in range(4)]
        d.polygon(sc(pts), fill=(226, 224, 214, 255), outline=OL)
        d.line(sc([pts[0], pts[2]]), fill=(196, 194, 184, 255), width=int(0.6 * S))
    # the basket: an oval rim, the deep side in front
    rx, ry, dep = 36, 20, 16
    d.polygon(sc([(cx - rx, cy)] + [(cx + rx * math.cos(t), cy + dep + ry * math.sin(t)) for t in [k * math.pi / 30 for k in range(31)]] + [(cx + rx, cy)]), fill=WICK + (255,), outline=OL)
    for k in range(-12, 13):                                   # the weave: uprights, and the rows over and under them
        x = cx + k * rx / 12.5
        d.line(sc([(x, cy + 1), (x, cy + dep + ry * math.sqrt(max(0, 1 - ((x - cx) / rx) ** 2)) - 1)]), fill=WICKD + (255,), width=int(0.6 * S))
    for j in range(1, 6):
        yy = j * dep / 6
        for k in range(-12, 12):
            x = cx + (k + 0.5) * rx / 12.5
            y0 = cy + yy + ry * math.sqrt(max(0, 1 - ((x - cx) / rx) ** 2))
            if (k + j) % 2: d.line(sc([(x - 1.2, y0 - 0.6), (x + 1.2, y0 + 0.6)]), fill=WICKL + (255,), width=int(1 * S))
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=WICKD + (255,), outline=OL)
    d.ellipse(sc([(cx - rx + 3, cy - ry + 2), (cx + rx - 3, cy + ry - 2)]), fill=(84, 62, 38, 255))
    # the napkins inside, folded square on square, a little piled
    for k in range(rnd.randint(7, 9)):
        x, y = cx + rnd.uniform(-22, 18), cy + rnd.uniform(-12, 6)
        w, h = rnd.uniform(14, 18), rnd.uniform(8, 10)
        sh = rnd.uniform(-3, 3)
        c = lerp((236, 234, 224), (204, 200, 188), rnd.random()) + (255,)
        d.polygon(sc([(x, y), (x + w, y + sh * 0.3), (x + w + sh, y + h), (x + sh, y + h)]), fill=c, outline=OL)
        d.line(sc([(x + 2, y + h / 2), (x + w - 1, y + h / 2 + sh * 0.2)]), fill=(184, 182, 172, 255), width=int(0.5 * S))
    d.arc(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), 0, 180, fill=WICKL + (255,), width=int(2.6 * S))       # the rim's near edge over them
    d.arc(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), 0, 180, fill=OL, width=int(0.6 * S))
    for sx in (-1, 1):                                          # the handles
        d.arc(sc([(cx + sx * rx - 7, cy - 6), (cx + sx * rx + 7, cy + 6)]), 270 if sx > 0 else 90, 90 if sx > 0 else 270, fill=OL, width=int(2.4 * S))
    drop_shadow(im, lay, 70)
    return im


for i, L in enumerate('ABC'):
    save(blocks(5320 + i), 'ToyBlocks', 'ToyBlocks' + L)
    save(pram(5323 + i), 'Pram', 'Pram' + L)
    save(basket(5326 + i), 'NappyBasket', 'NappyBasket' + L)
print('ok')
