# Round 512 of the perfect cesspit: the drowned sky's banks, bow and rain (PitPlacesH.cs, the end of DrownedSkyLayout).
#   Weathervanes A/B/C   a weathervane come down point first and stuck in a cloudbank: an iron cockerel on its arrow over
#                        the four letters, green with age, a little crater of cloud heaped round the foot of the post
#   SpiltColours A/B/C   the rainbow's colours run off it in little spills, side by side and not mixing, glossy
#   RainPuddles A/B/C    a puddle under the rain holding the sky, blue with a white cloud in it, ringed by drops
#   BallLightning A/B/C  a ball of blue-white lightning crawling with threads of light, lying in a thunderhead's heart
#   128x128 each, drawn at 4x and brought down.
#   python art_sky512.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




IRON = (52, 70, 62, 255); VERD = (96, 150, 128, 255)


def vane(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    bx, by = 64 + random.uniform(-5, 5), 90 + random.uniform(-3, 3)
    # the crater of cloud round the foot
    for k in range(9):
        a = k * 6.283 / 9 + random.uniform(-0.2, 0.2); r = random.uniform(9, 13)
        x, y = bx + math.cos(a) * r, by + math.sin(a) * r * 0.45
        rr = random.uniform(4, 6.5)
        d.ellipse(sc([(x - rr, y - rr * 0.7), (x + rr, y + rr * 0.7)]), fill=(250, 250, 252, 255), outline=(170, 178, 196, 255), width=int(0.7 * S))
    d.ellipse(sc([(bx - 4, by - 2), (bx + 4, by + 2)]), fill=(150, 156, 170, 255))
    tilt = random.uniform(-0.18, 0.18)
    top = (bx + math.sin(tilt) * 58, by - math.cos(tilt) * 58)
    def P(t, off=0.0):
        return (bx + (top[0] - bx) * t + off, by + (top[1] - by) * t)
    d.line(sc([P(0), top]), fill=OL, width=int(3.2 * S)); d.line(sc([P(0), top]), fill=IRON, width=int(1.8 * S))
    # the four letters on their cross
    cx, cy = P(0.38)
    for (dx, dy, ch) in ((-16, 0, 'W'), (16, 0, 'E'), (0, -6, 'N'), (0, 6, 'S')):
        d.line(sc([(cx, cy), (cx + dx * 0.8, cy + dy * 0.8)]), fill=OL, width=int(2.2 * S)); d.line(sc([(cx, cy), (cx + dx * 0.8, cy + dy * 0.8)]), fill=IRON, width=int(1.1 * S))
    for (dx, dy) in ((-16, 0), (16, 0), (0, -7), (0, 7)):
        lx, ly = cx + dx, cy + dy
        d.rectangle(sc([(lx - 2.4, ly - 2.4), (lx + 2.4, ly + 2.4)]), fill=VERD, outline=OL, width=int(0.6 * S))
    # the arrow, and the cockerel standing on it
    ax, ay = P(0.78)
    turn = random.uniform(-0.35, 0.35)
    ca, sa = math.cos(turn), math.sin(turn)
    def R(x, y): return (ax + x * ca - y * sa * 0.4, ay + x * sa * 0.4 + y)
    d.line(sc([R(-26, 0), R(24, 0)]), fill=OL, width=int(2.6 * S)); d.line(sc([R(-26, 0), R(24, 0)]), fill=IRON, width=int(1.3 * S))
    d.polygon(sc([R(24, -4), R(31, 0), R(24, 4)]), fill=VERD, outline=OL)                                     # the point
    d.polygon(sc([R(-26, -5), R(-20, 0), R(-26, 5), R(-31, 5), R(-26, 0), R(-31, -5)]), fill=VERD, outline=OL) # the fletch
    cock = [(-12, -1), (-16, -9), (-20, -18), (-14, -15), (-10, -10), (-4, -12), (2, -14), (5, -20), (9, -21), (12, -18), (10, -15), (13, -13), (8, -11), (8, -6), (4, -1)]
    d.polygon(sc([R(x, y) for x, y in cock]), fill=(70, 96, 84, 255), outline=OL)
    g = new(); gd = ImageDraw.Draw(g)                                                                           # the green of age, in streaks
    for k in range(14):
        x, y = random.uniform(-14, 10), random.uniform(-18, -3)
        gd.ellipse(sc([R(x - 1.4, y - 1.0), R(x + 1.4, y + 1.0)]), fill=(140, 200, 170, 170))
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc([R(x, y) for x, y in cock]), fill=255)
    lay.paste(g, (0, 0), Image.composite(g.split()[3], Image.new('L', (W, W), 0), m))
    d = ImageDraw.Draw(lay)
    d.polygon(sc([R(8, -20), R(10, -24), R(11, -21)]), fill=(170, 60, 50, 255), outline=OL)                    # the comb, a fleck of the old paint
    d.ellipse(sc([R(8, -18.2), R(9.6, -16.8)]), fill=(240, 230, 200, 255))
    drop_shadow(im, lay, a=80, dx=2.6, dy=2.2, blur=1.3)
    return im


def spills(seed):
    random.seed(seed)
    im = new(); lay = new()
    cols = [(220, 48, 52), (240, 132, 40), (246, 214, 60), (90, 180, 80), (70, 120, 220), (130, 80, 190)]
    k0 = random.randint(0, 3); n = random.randint(3, 4)
    ang = random.uniform(-0.5, 0.5)
    for i in range(n):
        col = cols[(k0 + i) % len(cols)]
        cx = 64 + (i - (n - 1) / 2.0) * 19 * math.cos(ang); cy = 60 + (i - (n - 1) / 2.0) * 19 * math.sin(ang) + random.uniform(-3, 3)
        pts = []
        for j in range(48):
            a = j / 48.0 * 6.283
            r = 11 + 1.6 * math.sin(a * 3 + i) + 1.2 * math.sin(a * 7 + i * 2) + (5 if 1.1 < a < 2.0 else 0) * math.sin((a - 1.1) / 0.9 * math.pi)   # a run of it downhill
            pts.append((cx + math.cos(a) * r * 0.8, cy + math.sin(a) * r))
        g = new(); gd = ImageDraw.Draw(g)
        gd.polygon(sc(pts), fill=col + (235,), outline=tuple(int(c * 0.55) for c in col) + (255,))
        gd.ellipse(sc([(cx - 4.5, cy - 6), (cx - 0.5, cy - 2.5)]), fill=(255, 255, 255, 190))                  # the gloss
        gd.arc(sc([(cx - 7, cy - 8), (cx + 7, cy + 8)]), 200, 260, fill=(255, 255, 255, 140), width=int(0.8 * S))
        lay.alpha_composite(g)
    drop_shadow(im, lay, a=60, dx=0.8, dy=1.0, blur=1.0)
    return im


def puddle(seed):
    random.seed(seed)
    im = new(); lay = new()
    cx, cy = 64 + random.uniform(-4, 4), 64 + random.uniform(-4, 4)
    rx, ry = random.uniform(40, 48), random.uniform(28, 34)
    pts = []
    for j in range(60):
        a = j / 60.0 * 6.283
        f = 1 + 0.07 * math.sin(a * 3 + seed) + 0.05 * math.sin(a * 5)
        pts.append((cx + math.cos(a) * rx * f, cy + math.sin(a) * ry * f))
    sky = new(); sd = ImageDraw.Draw(sky)
    for k in range(40):                                                                                         # the sky in it, deeper at the top
        t = k / 39.0
        sd.rectangle(sc([(0, cy - ry * 1.2 + t * ry * 2.4), (128, cy - ry * 1.2 + (t + 0.03) * ry * 2.4)]), fill=lerp((120, 170, 230), (190, 220, 248), t) + (255,))
    ox, oy = cx + random.uniform(-12, 6), cy + random.uniform(-10, 2)
    for k in range(6):                                                                                          # a cloud going over that is not over the layer
        x, y = ox + random.uniform(-14, 14), oy + random.uniform(-4, 4); r = random.uniform(5, 8)
        sd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(250, 252, 255, 255))
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    lay.paste(sky, (0, 0), m)
    d = ImageDraw.Draw(lay)
    d.polygon(sc(pts), outline=(70, 96, 130, 255))
    d.line(sc(pts[34:52]), fill=(250, 252, 255, 200), width=int(1.0 * S))                                       # the near lip catching light
    rg = new(); rd = ImageDraw.Draw(rg)
    for k in range(random.randint(4, 6)):                                                                       # drops still falling, ringing it
        x, y = cx + random.uniform(-rx * 0.6, rx * 0.6), cy + random.uniform(-ry * 0.5, ry * 0.5)
        for rr in (2.5, 5, 7.5):
            rd.ellipse(sc([(x - rr, y - rr * 0.5), (x + rr, y + rr * 0.5)]), outline=(255, 255, 255, int(220 - rr * 22)), width=int(0.6 * S))
    lay.alpha_composite(rg)
    im.alpha_composite(lay)
    return im


def ball(seed):
    random.seed(seed)
    im = new()
    cx, cy = 64 + random.uniform(-3, 3), 62 + random.uniform(-3, 3)
    R = random.uniform(15, 18)
    blurred(im, lambda d: d.ellipse(sc([(cx - R * 2.3, cy - R * 2.1), (cx + R * 2.3, cy + R * 2.1)]), fill=(120, 160, 255, 90)), 8)
    blurred(im, lambda d: d.ellipse(sc([(cx - R * 1.3, cy - R * 1.25), (cx + R * 1.3, cy + R * 1.25)]), fill=(170, 200, 255, 180)), 4)
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(18):                                                                                         # the ball, bright to the heart
        t = k / 17.0; r = R * (1 - t * 0.85)
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=lerp((110, 150, 250), (250, 252, 255), t ** 0.8) + (255,))
    im.alpha_composite(lay)
    th = new(); td = ImageDraw.Draw(th)
    for k in range(random.randint(9, 12)):                                                                      # the threads crawling on it and off it
        a = random.uniform(0, 6.283)
        x, y = cx + math.cos(a) * R * random.uniform(0.2, 0.7), cy + math.sin(a) * R * random.uniform(0.2, 0.7)
        L = random.uniform(R * 0.7, R * 1.9)
        pts = [(x, y)]
        for j in range(6):
            a += random.uniform(-0.9, 0.9)
            x += math.cos(a) * L / 6; y += math.sin(a) * L / 6
            pts.append((x, y))
        td.line(sc(pts), fill=(200, 220, 255, 255), width=int(1.4 * S))
        td.line(sc(pts), fill=(255, 255, 255, 255), width=int(0.6 * S))
    im.alpha_composite(th.filter(ImageFilter.GaussianBlur(0.25 * S)))
    blurred(im, lambda d: d.ellipse(sc([(cx - R * 0.4, cy - R * 0.4), (cx + R * 0.4, cy + R * 0.4)]), fill=(255, 255, 255, 230)), 2)
    return im


for n, sd in zip('ABC', (5121, 5122, 5123)):
    save(vane(sd), 'Weathervanes', 'Weathervanes' + n)
    save(spills(sd + 10), 'SpiltColours', 'SpiltColours' + n)
    save(puddle(sd + 20), 'RainPuddles', 'RainPuddles' + n)
    save(ball(sd + 30), 'BallLightning', 'BallLightning' + n)
print('ok')
