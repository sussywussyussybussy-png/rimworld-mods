# Round 533 of the perfect cesspit: the drowned hospital's lawns (PitPlaces7.cs, the end of HospitalLayout).
#   CroquetHoops A/B/C  white iron hoops in the grass, a striped peg, a dropped mallet, coloured balls
#   DeckChairs A/B/C    two or three striped canvas deckchairs on folding frames, one blown over, a tartan rug
#   LavenderBed A/B/C   a row of grey-green lavender bushes with purple spikes
#   128x128 each, drawn at 4x and brought down.
#   python art_hospital533.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




BALLS = [(196, 44, 40), (50, 80, 170), (30, 30, 34), (220, 190, 50)]


def hoop(d, x, y, w=8, h=9):
    # a hoop seen from the front and a little above: an arch of white iron, its feet in the grass
    for col, wd in ((OL, 2.4), ((240, 238, 230, 255), 1.2)):
        d.arc(sc([(x - w / 2, y - h), (x + w / 2, y + h * 0.4)]), 180, 360, fill=col, width=int(wd * S))
        d.line(sc([(x - w / 2, y - h * 0.3), (x - w / 2, y + 1)]), fill=col, width=int(wd * S))
        d.line(sc([(x + w / 2, y - h * 0.3), (x + w / 2, y + 1)]), fill=col, width=int(wd * S))


def croquet(seed):
    rnd = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    spots = [(30, 40), (98, 40), (64, 64), (30, 90), (98, 90)]
    rnd.shuffle(spots)
    for (x, y) in sorted(spots[:rnd.randint(3, 4)], key=lambda t: t[1]):
        blurred(lay, lambda dd: dd.ellipse(sc([(x - 6, y - 1), (x + 6, y + 3)]), fill=(20, 30, 10, 80)), 1)
        d = ImageDraw.Draw(lay)
        hoop(d, x + rnd.uniform(-4, 4), y + rnd.uniform(-4, 4))
    # the winning peg, striped
    px, py = rnd.choice([(64, 30), (64, 100)])
    d.rectangle(sc([(px - 2, py - 22), (px + 2, py)]), fill=(240, 236, 226, 255), outline=OL)
    for k, c in enumerate(BALLS):
        d.rectangle(sc([(px - 2, py - 21 + k * 4), (px + 2, py - 18 + k * 4)]), fill=c + (255,))
    d.ellipse(sc([(px - 2.4, py - 24), (px + 2.4, py - 20)]), fill=(240, 236, 226, 255), outline=OL)
    # a mallet dropped in the grass
    mx, my, a = rnd.uniform(36, 90), rnd.uniform(70, 104), rnd.uniform(-0.6, 0.6)
    hx, hy = mx + math.cos(a) * 30, my + math.sin(a) * 30
    d.line(sc([(mx, my), (hx, hy)]), fill=OL, width=int(3 * S)); d.line(sc([(mx, my), (hx, hy)]), fill=(196, 160, 104, 255), width=int(1.6 * S))
    nx, ny = -math.sin(a), math.cos(a)
    d.polygon(sc([(hx + nx * 6, hy + ny * 6), (hx - nx * 6, hy - ny * 6), (hx - nx * 6 + math.cos(a) * 7, hy - ny * 6 + math.sin(a) * 7), (hx + nx * 6 + math.cos(a) * 7, hy + ny * 6 + math.sin(a) * 7)]), fill=(150, 100, 60, 255), outline=OL)
    for k in range(rnd.randint(2, 3)):
        c = BALLS[rnd.randrange(4)]
        x, y = rnd.uniform(18, 110), rnd.uniform(30, 112)
        d.ellipse(sc([(x - 4.5, y - 4.5), (x + 4.5, y + 4.5)]), fill=c + (255,), outline=OL)
        d.ellipse(sc([(x - 2.6, y - 3.2), (x - 0.6, y - 1.6)]), fill=(255, 255, 255, 140))
    drop_shadow(im, lay, 60)
    return im


def deckchair(d, lay, x, y, col, fallen, flip):
    # a deckchair from the side and above: a sloped canvas sling on a folding frame
    s = -1 if flip else 1
    WOOD = (186, 146, 92, 255)
    if fallen:
        d.polygon(sc([(x - 16, y + 4), (x + 16, y + 4), (x + 14, y + 12), (x - 14, y + 12)]), fill=WOOD, outline=OL)
        d.polygon(sc([(x - 13, y + 5), (x + 13, y + 5), (x + 12, y + 10), (x - 12, y + 10)]), fill=col + (255,))
        for k in range(-12, 13, 6): d.line(sc([(x + k, y + 5), (x + k - 1, y + 10)]), fill=(250, 248, 240, 255), width=int(2.2 * S))
        return
    d.line(sc([(x - 12 * s, y + 14), (x + 8 * s, y - 16)]), fill=OL, width=int(3.2 * S)); d.line(sc([(x - 12 * s, y + 14), (x + 8 * s, y - 16)]), fill=WOOD, width=int(1.8 * S))
    d.line(sc([(x + 12 * s, y + 14), (x - 4 * s, y - 2)]), fill=OL, width=int(3.2 * S)); d.line(sc([(x + 12 * s, y + 14), (x - 4 * s, y - 2)]), fill=WOOD, width=int(1.8 * S))
    sling = [(x + 6 * s, y - 15), (x + 14 * s, y - 13), (x + 2 * s, y + 8), (x - 8 * s, y + 6)]
    d.polygon(sc(sling), fill=col + (255,), outline=OL)
    for k in (0.25, 0.5, 0.75):                                   # the stripes
        a = (sling[0][0] + (sling[1][0] - sling[0][0]) * k, sling[0][1] + (sling[1][1] - sling[0][1]) * k)
        b = (sling[3][0] + (sling[2][0] - sling[3][0]) * k, sling[3][1] + (sling[2][1] - sling[3][1]) * k)
        d.line(sc([a, b]), fill=(250, 248, 240, 255), width=int(1.8 * S))
    d.line(sc([(x - 10 * s, y + 4), (x + 4 * s, y + 6)]), fill=OL, width=int(2.4 * S)); d.line(sc([(x - 10 * s, y + 4), (x + 4 * s, y + 6)]), fill=WOOD, width=int(1.2 * S))


def deckchairs(seed):
    rnd = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cols = [(60, 110, 170), (200, 70, 60), (60, 140, 90), (220, 170, 60)]
    n = rnd.choice([2, 3])
    flip = rnd.random() < 0.5
    xs = [42, 64, 86] if n == 3 else [48, 80]
    fallen = rnd.randrange(n) if rnd.random() < 0.7 else -1
    for i, x in enumerate(xs):
        y = 58 + rnd.uniform(-6, 6) + (i % 2) * 8
        blurred(lay, lambda dd: dd.ellipse(sc([(x - 16, y + 10), (x + 16, y + 18)]), fill=(20, 30, 10, 90)), 1.5)
        d = ImageDraw.Draw(lay)
        deckchair(d, lay, x, y, rnd.choice(cols), i == fallen, flip)
    # the tartan rug over one arm
    i = rnd.randrange(n)
    if i != fallen:
        x = xs[i]; y = 62
        d.polygon(sc([(x - 6, y - 2), (x + 6, y), (x + 4, y + 10), (x - 8, y + 8)]), fill=(140, 40, 40, 255), outline=OL)
        for k in range(3):
            d.line(sc([(x - 6 + k * 4, y - 1), (x - 8 + k * 4, y + 8)]), fill=(40, 70, 50, 255), width=int(0.8 * S))
            d.line(sc([(x - 7, y + 1 + k * 3), (x + 5, y + 2 + k * 3)]), fill=(220, 200, 120, 255), width=int(0.5 * S))
    drop_shadow(im, lay, 50)
    return im


def lavender(seed):
    rnd = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    blurred(lay, lambda dd: dd.rounded_rectangle(sc([(10, 52), (118, 96)]), radius=12 * S, fill=(84, 62, 40, 150)), 2)   # the bed's earth
    bushes = []
    for k in range(rnd.randint(5, 6)):
        x = 18 + k * 19 + rnd.uniform(-3, 3); y = 74 + rnd.uniform(-5, 5)
        bushes.append((x, y))
    for (x, y) in sorted(bushes, key=lambda t: t[1]):
        bl = new(); bd = ImageDraw.Draw(bl)
        for j in range(40):                                        # the grey-green leaves, needles in a mound
            a = rnd.uniform(math.pi, 2 * math.pi); r = rnd.uniform(0, 12)
            px, py = x + math.cos(a) * r, y + math.sin(a) * r * 0.6 + 4
            bd.line(sc([(px, py), (px + rnd.uniform(-2, 2), py - rnd.uniform(3, 6))]), fill=lerp((120, 140, 110, 255), (170, 186, 156, 255), rnd.random()), width=int(1.2 * S))
        bd.ellipse(sc([(x - 13, y - 4), (x + 13, y + 9)]), fill=(118, 136, 106, 255))
        for j in range(26):                                        # the purple spikes, standing up out of it
            sx = x + rnd.uniform(-11, 11); sy = y + rnd.uniform(-2, 4)
            top = sy - rnd.uniform(12, 22)
            bd.line(sc([(sx, sy), (sx + rnd.uniform(-2, 2), top)]), fill=(110, 130, 96, 255), width=int(0.6 * S))
            for q in range(5):
                qy = top + q * 1.6
                bd.ellipse(sc([(sx - 1.2, qy - 1), (sx + 1.2, qy + 1)]), fill=lerp((150, 110, 200, 255), (110, 70, 170, 255), rnd.random()))
        lay.alpha_composite(bl)
    drop_shadow(im, lay, 60)
    return im


def enlarge(im, f):
    w = int(W * f); big = im.resize((w, w), Image.LANCZOS)
    out = new(); o = (W - w) // 2
    out.alpha_composite(big.crop((-o, -o, -o + W, -o + W)) if o < 0 else big, (0, 0) if o < 0 else (o, o))
    return out


for i, L in enumerate('ABC'):
    save(enlarge(croquet(5330 + i), 1.12), 'CroquetHoops', 'CroquetHoops' + L)
    save(enlarge(deckchairs(5333 + i), 1.45), 'DeckChairs', 'DeckChairs' + L)
    save(lavender(5336 + i), 'LavenderBed', 'LavenderBed' + L)
print('ok')
