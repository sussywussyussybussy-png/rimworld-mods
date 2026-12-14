# The Hoardmother (PitHoardmother.cs), the kraken's garden's leviathan: the she-kraken whose arms curl up out of its floor.
#   Fish_Pit_Hoardmother   pale as a drowned candle, a flush of rose along the arms, darker rose freckles over the mantle;
#                          gold eyes with a black bar across each; pale sucker rims down every arm; strings of clear eggs
#                          hung in the webbing between the arms. Side on (head right, the arms streaming behind and
#                          curling), and from above (the arms spread round her, the web between them)
#   Cesspit/PitHoardmotherBeak.png   her trophy: the beak come away whole, two hooked blades of horn black at the tips and
#                          amber gold at the root, on a low plinth of black oak
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_hoardmother.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (10, 12, 14, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.8):
    # a thick dark outline round everything drawn, under it
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k if k % 2 else k + 1))
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(grown)
    out.alpha_composite(im)
    return out


def fit(im, pad=6):
    bb = im.getbbox()
    x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def save_all(name, east, north, flip=False):
    # east must face right (head to the right); flip=True for a side view drawn head to the left
    e, n = fit(east), fit(north)
    if flip: e = e.transpose(Image.FLIP_LEFT_RIGHT)
    e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_east.png'))
    n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_north.png'))
    n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_south.png'))
    e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))


def shade(im, mask, col, blur):
    # a soft tone laid over the drawing, kept inside it
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    m = mask.filter(ImageFilter.GaussianBlur(blur * S))
    m = ImageChops.multiply(m, im.split()[3])
    g.putalpha(m.point(lambda v: int(v * col[3] / 255)))
    im.alpha_composite(g)


def eye(d, x, y, r, iris=(40, 30, 20, 255)):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 226, 170, 255))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.62), (x + r * 0.62, y + r * 0.62)]), fill=iris)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.75), (x - r * 0.1, y - r * 0.3)]), fill=(255, 255, 255, 230))

def seg_body(d, spine, widths, fills, outline_w=0.9, bands=None):
    """A shrimp's abdomen as a tube along a spine of points (tail first), its width given at each point, with a line
    across at every joint and the plates shaded alternately."""
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0)
        nx, ny = -math.sin(a), math.cos(a)
        w = widths[i] / 2.0
        top.append((spine[i][0] - nx * w, spine[i][1] - ny * w)); bot.append((spine[i][0] + nx * w, spine[i][1] + ny * w))
    for i in range(len(spine) - 1):
        d.polygon(sc([top[i], top[i + 1], bot[i + 1], bot[i]]), fill=fills[i % len(fills)])
    d.line(sc(top), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc(bot), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc([top[0], bot[0]]), fill=OL, width=int(outline_w * S))
    for i in range(1, len(spine) - 1):
        d.line(sc([top[i], bot[i]]), fill=(0, 0, 0, 90), width=int(0.8 * S))
    return top, bot


def feeler(d, pts, col, w=1.2):
    d.line(sc(pts), fill=OL, width=int((w + 1.0) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


def curve(p0, p1, p2, n=24):
    out = []
    for i in range(n + 1):
        t = i / n
        out.append(((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]))
    return out


def blob(cx, cy, rx, ry, n=90, wob=None):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 1.0 if wob is None else wob(a)
        pts.append((cx + rx * math.cos(a) * k, cy + ry * math.sin(a) * k))
    return pts


def mask_of(pts):
    m = Image.new('L', (W * S, W * S), 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m


def smooth(ps, n=6):
    out = []
    for i in range(len(ps) - 1):
        out += curve(ps[i], ((ps[i][0] + ps[i + 1][0]) / 2, (ps[i][1] + ps[i + 1][1]) / 2), ps[i + 1], n)
    return out


def tube(spine, widths):
    # the outline of a body along a spine of points, its width given at each
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        top.append((spine[i][0] - nx * widths[i] / 2, spine[i][1] - ny * widths[i] / 2))
        bot.append((spine[i][0] + nx * widths[i] / 2, spine[i][1] + ny * widths[i] / 2))
    return top, bot


def mottle(im, body_pts, rnd, n, cols, rmin, rmax, blur=1.2):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body_pts]; ys = [p[1] for p in body_pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(rmin, rmax)
        md.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice(cols))
    m = m.filter(ImageFilter.GaussianBlur(blur * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body_pts)))
    im.alpha_composite(m)


def tubei(spine, ws):
    # tube() with the widths given at a few points and spread along the spine
    n = len(spine)
    out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        out.append(ws[k] + (ws[k + 1] - ws[k]) * (f - k))
    return tube(spine, out)


def glow_of(im, col, blur, gain=1.0):
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur * S)).point(lambda v: min(255, int(v * gain)))
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    g.putalpha(a)
    return g


def spline(ps, n=10):
    # a Catmull-Rom curve through the points
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n
            t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out






def poly(top, bot): return top + bot[::-1]


def rot90(im): return im.rotate(90, resample=Image.BICUBIC, expand=False)



def clip_to(layer, body):
    layer.putalpha(ImageChops.multiply(layer.split()[3], mask_of(body)))
    return layer


def lerpc(a, b, t): return tuple(int(a[k] + (b[k] - a[k]) * t) for k in range(3)) + (255,)


PALE, ROSE, ROSED, ROSEL, SUCK = (238, 222, 214, 255), (222, 150, 160, 255), (168, 88, 104, 255), (244, 196, 200, 255), (252, 240, 232, 255)
GOLD, EGG = (232, 186, 70, 255), (236, 240, 232, 170)


def rnd_wave(i): return math.sin(i * 1.7)


def armpath(x, y, heading, length, curl, n=16):
    pts = [(x, y)]
    for i in range(1, n):
        t = i / (n - 1.0)
        heading += curl * max(0.0, t - 0.5) ** 1.4 * 0.9 + rnd_wave(i) * 0.05
        x += math.cos(heading) * length / (n - 1.0); y += math.sin(heading) * length / (n - 1.0)
        pts.append((x, y))
    return pts


def arm(im, pts, w0, w1, rnd, under=1):
    sp = spline(pts, 6)
    n = len(sp)
    ws = [w0 + (w1 - w0) * (i / (n - 1.0)) ** 0.8 for i in range(n)]
    top, bot = tube(sp, ws)
    body = poly(top, bot)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=ROSE)
    g = new(); gd = ImageDraw.Draw(g)
    side = bot if under > 0 else top
    gd.line(sc([(sp[i][0] * 0.55 + side[i][0] * 0.45, sp[i][1] * 0.55 + side[i][1] * 0.45) for i in range(n)]), fill=PALE, width=int(max(2, w0 * 0.35) * S))
    gd.line(sc([(sp[i][0] * 0.6 + (top if under > 0 else bot)[i][0] * 0.4, sp[i][1] * 0.6 + (top if under > 0 else bot)[i][1] * 0.4) for i in range(n)]), fill=ROSED, width=int(max(1.5, w0 * 0.22) * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.4 * S)), body))
    d = ImageDraw.Draw(im)
    for i in range(3, n - 2, 3):                                                               # the suckers
        r = ws[i] * 0.2
        if r < 0.7: break
        cx = sp[i][0] * 0.35 + side[i][0] * 0.65; cy = sp[i][1] * 0.35 + side[i][1] * 0.65
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=SUCK, outline=ROSED, width=max(1, int(0.5 * S)))
        d.ellipse(sc([(cx - r * 0.4, cy - r * 0.4), (cx + r * 0.4, cy + r * 0.4)]), fill=ROSEL)
    return body


def eggs_on(im, a, b, rnd, n=7):
    d = ImageDraw.Draw(im)
    d.line(sc([a, b]), fill=(210, 200, 186, 220), width=int(0.8 * S))
    for k in range(n):
        t = (k + 0.5) / n
        x, y = a[0] + (b[0] - a[0]) * t + rnd.uniform(-1.6, 1.6), a[1] + (b[1] - a[1]) * t + rnd.uniform(-1.6, 1.6)
        r = rnd.uniform(1.6, 2.4)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=EGG, outline=(150, 150, 140, 230), width=max(1, int(0.4 * S)))
        d.ellipse(sc([(x - r * 0.45, y - r * 0.2), (x + r * 0.35, y + r * 0.5)]), fill=(236, 196, 140, 220))
        d.ellipse(sc([(x - r * 0.6, y - r * 0.7), (x - r * 0.2, y - r * 0.3)]), fill=(255, 255, 255, 230))


def kraken_eye(d, x, y, r, horiz=True):
    d.ellipse(sc([(x - r - 2.2, y - r - 1.6), (x + r + 2.2, y + r + 1.6)]), fill=ROSED)                       # the lid ridge
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=GOLD, outline=(120, 30, 30, 255), width=int(0.9 * S))
    if horiz: d.rounded_rectangle(sc([(x - r * 0.8, y - r * 0.22), (x + r * 0.8, y + r * 0.22)]), radius=int(r * 0.22 * S), fill=(14, 10, 12, 255))
    else: d.rounded_rectangle(sc([(x - r * 0.22, y - r * 0.8), (x + r * 0.22, y + r * 0.8)]), radius=int(r * 0.22 * S), fill=(14, 10, 12, 255))
    d.chord(sc([(x - r - 1.5, y - r - 1.8), (x + r + 1.5, y + r * 0.9)]), 180, 360, fill=ROSED, outline=OL, width=int(0.7 * S))   # the heavy hood over it
    d.ellipse(sc([(x + r * 0.2, y - r * 0.05), (x + r * 0.55, y + r * 0.3)]), fill=(255, 250, 230, 235))


def freckle(im, body, rnd, n):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys)); r = rnd.uniform(0.5, 1.4)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(186, 100, 118, 120))
    for _ in range(n // 3):                                                                         # the papillae, little warts with a light top
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys)); r = rnd.uniform(1.0, 2.0)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(150, 80, 96, 110))
        md.ellipse(sc([(x - r * 0.6, y - r * 0.8), (x + r * 0.2, y - r * 0.1)]), fill=(255, 246, 240, 150))
    for _ in range(6):                                                                              # veins of darker rose
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys)); a = rnd.uniform(0, 6.28)
        pts = [(x, y)]
        for k in range(5): a += rnd.uniform(-0.6, 0.6); x += math.cos(a) * 5; y += math.sin(a) * 5; pts.append((x, y))
        md.line(sc(pts), fill=(170, 90, 110, 90), width=int(0.8 * S))
    im.alpha_composite(clip_to(m.filter(ImageFilter.GaussianBlur(0.4 * S)), body))


def side_view():
    rnd = random.Random(5120)
    im = new()
    # the far arms, darker
    far = new()
    for hx, curl, L, w in ((-2.95, -3.0, 150, 13), (-3.35, 2.6, 140, 12), (-2.7, 3.2, 120, 11)):
        arm(far, armpath(118, 124, hx, L, curl), w, 2.2, rnd)
    fa = np.array(far).astype(float); fa[:, :, :3] *= 0.78
    im.alpha_composite(Image.fromarray(fa.astype('uint8'), 'RGBA'))
    # the near arms, streaming behind and curling
    for hx, curl, L, w, u in ((-3.05, 3.4, 160, 17, 1), (-2.8, -3.6, 150, 16, -1), (-3.3, -2.8, 150, 16, 1), (-2.55, 4.0, 130, 15, 1), (-3.5, 3.0, 120, 14, -1)):
        arm(im, armpath(122, 128, hx, L, curl), w, 2.4, rnd, u)
    # eggs in the webbing near the roots of the arms
    for a, b in (((100, 122), (82, 136)), ((96, 132), (80, 146)), ((104, 140), (92, 152))):
        eggs_on(im, a, b, rnd)
    # the head and mantle
    d = ImageDraw.Draw(im)
    mantle = [(162 + (x - 162) * math.cos(-0.35) - (y - 92) * math.sin(-0.35), 92 + (x - 162) * math.sin(-0.35) + (y - 92) * math.cos(-0.35)) for x, y in blob(158, 96, 52, 32, wob=lambda a: 1 + 0.06 * math.sin(a * 3) + 0.12 * max(0, math.cos(a)) ** 3)]
    head = blob(126, 116, 26, 22)
    d.polygon(sc(head), fill=ROSEL)
    d.polygon(sc(mantle), fill=PALE)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(130, 100), (214, 140)]), fill=(200, 120, 136, 150))                            # the rose flush underneath
    sd.ellipse(sc([(150, 58), (190, 80)]), fill=(255, 250, 246, 160))                              # the sheen on top
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), mantle))
    freckle(im, mantle, rnd, 160)
    freckle(im, head, rnd, 30)
    d = ImageDraw.Draw(im)
    d.arc(sc([(110, 98), (146, 132)]), 200, 330, fill=ROSED, width=int(1.2 * S))                  # the fold of the head
    kraken_eye(d, 130, 110, 8.5)
    d.ellipse(sc([(140, 126), (146, 131)]), fill=ROSED)                                            # the siphon
    return outlined(im, 1.6)


def top_view():
    rnd = random.Random(5121)
    im = new()
    cx, cy = 112, 112
    heads = [math.radians(a) for a in (-40, -5, 30, 65, 115, 150, 185, 220)]
    curls = [2.4, -2.0, 2.6, -2.4, 2.2, -2.6, 2.0, -2.2]
    roots = []
    for k, (h, c) in enumerate(zip(heads, curls)):
        h2 = h                                                                                      # all round her, but not over the mantle
        L = 84 + rnd.uniform(-8, 8)
        x0, y0 = cx + math.cos(h2) * 16, cy + math.sin(h2) * 16
        roots.append((x0, y0, h2))
        arm(im, armpath(x0, y0, h2, L, c), 15, 2.4, rnd, 1 if k % 2 else -1)
    d = ImageDraw.Draw(im)
    web = []
    for x0, y0, h2 in sorted(roots, key=lambda r: math.atan2(r[1] - cy, r[0] - cx)):
        web.append((cx + math.cos(h2) * 30, cy + math.sin(h2) * 30))
    d.polygon(sc(web), fill=ROSE)
    for i in range(len(web)):                                                                        # eggs strung in the web
        a = web[i]; b = web[(i + 1) % len(web)]
        if rnd.random() < 0.7: eggs_on(im, (a[0] * 0.7 + cx * 0.3, a[1] * 0.7 + cy * 0.3), (b[0] * 0.7 + cx * 0.3, b[1] * 0.7 + cy * 0.3), rnd, 5)
    d = ImageDraw.Draw(im)
    mantle = blob(cx, cy - 26, 26, 40)
    d.polygon(sc(mantle), fill=PALE)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 34, cy - 20), (cx + 34, cy + 14)]), fill=(200, 120, 136, 150))
    sd.ellipse(sc([(cx - 14, cy - 70), (cx + 8, cy - 46)]), fill=(255, 250, 246, 170))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), mantle))
    freckle(im, mantle, rnd, 150)
    d = ImageDraw.Draw(im)
    for s_ in (-1, 1): kraken_eye(d, cx + s_ * 24, cy - 2, 7.5, horiz=True)
    return outlined(im, 1.6)


def beak_trophy():
    R = 128
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(18, 96), (110, 112)]), radius=3 * S, fill=(40, 30, 26, 255), outline=OL, width=int(1.2 * S))      # the black oak plinth
    d.line(sc([(22, 99), (106, 99)]), fill=(70, 56, 46, 255), width=int(1.2 * S))
    def horn(outline, tip, base):
        g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
        xs = [p[0] for p in outline]; ys = [p[1] for p in outline]
        far = max(math.hypot(x - tip[0], y - tip[1]) for x, y in outline)
        for k in range(40, -1, -1):
            t = k / 40.0
            col = lerpc((18, 14, 16), (214, 150, 60), t ** 0.8)
            rr = far * t + 0.5
            gd.ellipse(sc([(tip[0] - rr, tip[1] - rr), (tip[0] + rr, tip[1] + rr)]), fill=col)
        m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(outline), fill=255)
        g.putalpha(ImageChops.multiply(g.split()[3], m))
        im.alpha_composite(g)
        ImageDraw.Draw(im).line(sc(outline + [outline[0]]), fill=OL, width=int(1.1 * S))
    lower = spline([(54, 94), (52, 78), (60, 66), (76, 62), (88, 70), (78, 72), (68, 78), (70, 94)], 6)
    horn(lower, (88, 70), (62, 94))
    upper = spline([(34, 94), (30, 64), (42, 36), (66, 26), (88, 34), (98, 52), (94, 74), (86, 64), (78, 50), (62, 48), (50, 62), (50, 94)], 6)
    horn(upper, (94, 74), (42, 94))
    ImageDraw.Draw(im).line(sc(spline([(40, 80), (40, 56), (52, 38), (72, 32), (88, 40)], 6)), fill=(255, 232, 180, 140), width=int(1.4 * S))   # the sheen
    return im.resize((R, R), Image.LANCZOS)


save_all('Fish_Pit_Hoardmother', side_view(), top_view())
beak_trophy().save(os.path.join(T, 'Cesspit', 'PitHoardmotherBeak.png'))
print('ok')
