# The Chainmother (PitChainmother.cs), the glowing curtain's leviathan: a siphonophore as long as a street, a glass
# float lit blue at its head, a run of swimming bells, then stomach after stomach each trailing a curtain of stinging
# threads, all of it running with light. Its float as a trophy (still lit, on a ring of driftwood), and its two dishes:
# a cold salad of its bells cut into ribbons, and shabu-shabu with a pot of bell kelp broth.
#   python art_chainmother.py <OpenSeas Textures>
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


GLOW, PINK, BELL, PALE = (110, 180, 255, 255), (255, 120, 190, 255), (170, 215, 255, 215), (235, 248, 255, 255)


def soft(im, layer, blur, gain=1.0):
    im.alpha_composite(layer.filter(ImageFilter.GaussianBlur(blur * S)))


def float_bell(d, x, y, rx, ry, a=0.0):
    # the glass float: a lit bell of gas, a highlight on it
    pts = blob(x, y, rx, ry, 60)
    d.polygon(sc(pts), fill=(150, 205, 255, 220), outline=(40, 70, 120, 255))
    d.ellipse(sc([(x - rx * 0.55, y - ry * 0.6), (x - rx * 0.05, y - ry * 0.1)]), fill=(240, 250, 255, 220))
    d.ellipse(sc([(x + rx * 0.1, y + ry * 0.1), (x + rx * 0.45, y + ry * 0.5)]), fill=(255, 150, 210, 200))


def swim_bell(d, x, y, r, ang):
    # a swimming bell: a clear cup with its opening facing back
    pts = []
    for k in range(20):
        t = -math.pi * 0.8 + k * math.pi * 1.6 / 19
        pts.append((x + math.cos(t + ang) * r, y + math.sin(t + ang) * r * 0.8))
    d.polygon(sc(pts), fill=BELL, outline=(70, 110, 160, 255))
    d.arc(sc([(x - r * 0.55, y - r * 0.45), (x + r * 0.55, y + r * 0.45)]), int(math.degrees(ang)) + 120, int(math.degrees(ang)) + 240, fill=(255, 255, 255, 200), width=max(1, int(0.6 * S)))


def threads(d, x, y, length, sway, rnd, col):
    # a stinging thread hanging from a stomach, with its little beads of stingers
    pts = [(x + math.sin(k * 0.5 + sway) * 1.6, y + k * length / 10) for k in range(11)]
    d.line(sc(pts), fill=col, width=max(1, int(0.5 * S)))
    for px, py in pts[2::2]:
        d.ellipse(sc([(px - 0.8, py - 0.8), (px + 0.8, py + 0.8)]), fill=PINK)


def chain_side():
    rnd = random.Random(7401)
    im = new(); glow = new(); gd = ImageDraw.Draw(glow)
    stem = [(12 + t * 6.6, 84 + math.sin(t * 0.42) * 6) for t in range(31)]       # tail at the left, float at the right
    for i in range(len(stem) - 1): gd.line(sc([stem[i], stem[i + 1]]), fill=(110, 180, 255, 200), width=int(16 * S))
    soft(im, glow, 5)
    d = ImageDraw.Draw(im)
    d.line(sc(stem), fill=OL, width=int(3.6 * S)); d.line(sc(stem), fill=(230, 170, 240, 255), width=int(2.2 * S))
    # the curtain: threads hanging from every stomach down the siphosome
    for i in range(1, 22):
        x, y = stem[i]
        for k in range(3):
            threads(d, x + k * 1.6 - 1.6, y + 3, rnd.uniform(34, 56), rnd.uniform(0, 6), rnd, (235, 200, 250, 210))
    # the stomachs and their bracts, one group to each link
    for i in range(1, 22, 1):
        x, y = stem[i]
        d.polygon(sc([(x - 3, y - 1), (x, y - 6), (x + 3, y - 1), (x, y + 1)]), fill=(200, 230, 255, 160), outline=(80, 120, 170, 255))   # the bract, a clear shield
        d.ellipse(sc([(x - 2.4, y), (x + 2.4, y + 7)]), fill=(255, 150, 120, 255), outline=(120, 50, 60, 255))                              # the stomach, orange-pink
        if i % 3 == 0: d.ellipse(sc([(x + 1.5, y - 2), (x + 3.5, y)]), fill=(255, 230, 120, 255))                                         # a gonophore, gold
    # the swimming bells, in two rows
    for k in range(6):
        i = 22 + k
        x, y = stem[min(i, len(stem) - 1)]
        swim_bell(d, x, y - 5, 5.4, math.pi)
        swim_bell(d, x + 2, y + 5, 5.4, math.pi)
    x, y = stem[-1]
    lit = new(); ImageDraw.Draw(lit).ellipse(sc([(x - 12, y - 12), (x + 12, y + 12)]), fill=(140, 200, 255, 200))
    soft(im, lit, 5)
    d = ImageDraw.Draw(im)
    float_bell(d, x + 4, y, 10, 7.5)
    return im


def chain_top():
    rnd = random.Random(7402)
    im = new(); glow = new(); gd = ImageDraw.Draw(glow)
    stem = [(112 + math.sin(t * 0.42) * 7, 16 + t * 6.6) for t in range(30)]       # float at the top
    for i in range(len(stem) - 1): gd.line(sc([stem[i], stem[i + 1]]), fill=(110, 180, 255, 200), width=int(16 * S))
    soft(im, glow, 5)
    d = ImageDraw.Draw(im)
    for i in range(8, len(stem)):                                                   # the threads fanning out both sides
        x, y = stem[i]
        for s in (-1, 1):
            L = rnd.uniform(22, 40)
            pts = [(x + s * k * L / 8, y + math.sin(k * 0.8 + i) * 1.6 + k * 0.6) for k in range(9)]
            d.line(sc(pts), fill=(235, 200, 250, 210), width=max(1, int(0.6 * S)))
            for px, py in pts[2::2]: d.ellipse(sc([(px - 0.8, py - 0.8), (px + 0.8, py + 0.8)]), fill=PINK)
    d.line(sc(stem), fill=OL, width=int(3.6 * S)); d.line(sc(stem), fill=(230, 170, 240, 255), width=int(2.2 * S))
    for i in range(8, len(stem)):
        x, y = stem[i]
        d.ellipse(sc([(x - 3.4, y - 2.4), (x + 3.4, y + 2.4)]), fill=(200, 230, 255, 160), outline=(80, 120, 170, 255))
        d.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(255, 150, 120, 255), outline=(120, 50, 60, 255))
    for k in range(6):
        x, y = stem[2 + k]
        swim_bell(d, x - 5, y, 5.4, -math.pi / 2)
        swim_bell(d, x + 5, y, 5.4, -math.pi / 2)
    x, y = stem[0]
    lit = new(); ImageDraw.Draw(lit).ellipse(sc([(x - 12, y - 12), (x + 12, y + 12)]), fill=(140, 200, 255, 200))
    soft(im, lit, 5)
    float_bell(ImageDraw.Draw(im), x, y - 3, 7.5, 10)
    return im


def float_trophy():
    R = 128
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(18, 98), (110, 122)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    lit = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(lit).ellipse(sc([(14, 14), (114, 110)]), fill=(110, 180, 255, 150))
    im.alpha_composite(lit.filter(ImageFilter.GaussianBlur(9 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(20, 94), (108, 116)]), fill=(120, 90, 60, 255), outline=OL, width=int(1.2 * S))     # the driftwood ring
    d.ellipse(sc([(30, 98), (98, 110)]), fill=(70, 52, 36, 255))
    for k in range(5): d.arc(sc([(22 + k, 95 + k * 0.6), (106 - k, 115 - k * 0.6)]), 190, 340, fill=(160, 126, 90, 255), width=max(1, int(0.6 * S)))
    bell = spline([(30, 104), (28, 70), (40, 40), (64, 28), (88, 40), (100, 70), (98, 104)], 8)
    d.polygon(sc(bell), fill=(150, 205, 255, 200), outline=(40, 70, 120, 255))
    rip = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(rip).arc(sc([(34, 52), (94, 92)]), 200, 340, fill=(255, 140, 200, 220), width=int(3 * S))
    im.alpha_composite(rip.filter(ImageFilter.GaussianBlur(1.5 * S)))
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(42, 50), (52, 38), (64, 34)], 6)), fill=(250, 254, 255, 230), width=int(2.4 * S))   # the shine
    d.ellipse(sc([(76, 44), (84, 52)]), fill=(250, 254, 255, 200))
    core = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(core).ellipse(sc([(50, 60), (78, 90)]), fill=(220, 240, 255, 200))
    im.alpha_composite(core.filter(ImageFilter.GaussianBlur(5 * S)))
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def salad():
    rnd = random.Random(7404)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 34), (124, 116)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 28), (120, 108)]), fill=(40, 90, 170, 255), outline=OL, width=int(1.3 * S))       # a blue plate
    d.ellipse(sc([(14, 34), (112, 100)]), fill=(232, 240, 250, 255))
    d.ellipse(sc([(20, 40), (106, 94)]), fill=(70, 120, 200, 255))
    for k in range(70):                                                  # the ribbons, crisp and clear, heaped
        x, y = rnd.uniform(34, 92), rnd.uniform(46, 86)
        if (x - 63) ** 2 / 900 + (y - 66) ** 2 / 400 > 1: continue
        a = rnd.uniform(0, math.pi)
        L = rnd.uniform(8, 16)
        p = spline([(x - math.cos(a) * L / 2, y - math.sin(a) * L / 2), (x + rnd.uniform(-2, 2), y + rnd.uniform(-2, 2)), (x + math.cos(a) * L / 2, y + math.sin(a) * L / 2)], 5)
        d.line(sc(p), fill=OL, width=int(2.6 * S))
        d.line(sc(p), fill=rnd.choice([(236, 214, 170, 255), (246, 230, 196, 255), (220, 196, 150, 255)]), width=int(1.6 * S))
    for k in range(40):                                                  # sesame and chilli
        x, y = rnd.uniform(36, 90), rnd.uniform(48, 84)
        if (x - 63) ** 2 / 900 + (y - 66) ** 2 / 400 > 1: continue
        if k % 4 == 0: d.ellipse(sc([(x - 1, y - 0.7), (x + 1, y + 0.7)]), fill=(200, 40, 30, 255))
        else: d.ellipse(sc([(x - 1, y - 0.6), (x + 1, y + 0.6)]), fill=(250, 246, 230, 255), outline=(120, 100, 70, 255))
    dsave(im, 'SignatureChainmother')


def shabu():
    rnd = random.Random(7405)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(4, 40), (126, 118)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(4, 30), (70, 92)]), fill=(46, 44, 48, 255), outline=OL, width=int(1.3 * S))          # the iron pot
    d.ellipse(sc([(10, 36), (64, 86)]), fill=(196, 178, 120, 255))                                     # the broth
    for k in range(3):                                                   # bell kelp in it
        x = 22 + k * 13
        d.line(sc(spline([(x, 50), (x + 5, 62), (x - 2, 74)], 6)), fill=(70, 110, 60, 255), width=int(3 * S))
    for k in range(3):
        x = 22 + k * 14
        d.line(sc(spline([(x, 30), (x - 4, 20), (x + 3, 10)], 6)), fill=(255, 255, 255, 90), width=int(1.4 * S))
    d.ellipse(sc([(56, 62), (124, 116)]), fill=(28, 28, 32, 255), outline=OL, width=int(1.2 * S))       # a dark plate
    for k in range(7):                                                   # the fan of thin slices, clear and pale
        a = math.radians(196 + k * 25)
        cx, cy = 90, 98
        tip = (cx + math.cos(a) * 26, cy + math.sin(a) * 18)
        l = (cx + math.cos(a - 0.2) * 8, cy + math.sin(a - 0.2) * 6); r = (cx + math.cos(a + 0.2) * 8, cy + math.sin(a + 0.2) * 6)
        lt = (tip[0] + math.cos(a + 1.57) * 7, tip[1] + math.sin(a + 1.57) * 5); rt = (tip[0] - math.cos(a + 1.57) * 7, tip[1] - math.sin(a + 1.57) * 5)
        d.polygon(sc([l, lt, rt, r]), fill=(240, 226, 236, 230), outline=(160, 120, 150, 255))
        d.line(sc([((l[0] + r[0]) / 2, (l[1] + r[1]) / 2), tip]), fill=(255, 170, 210, 255), width=max(1, int(0.6 * S)))
    d.line(sc([(70, 40), (122, 58)]), fill=OL, width=int(2.6 * S)); d.line(sc([(70, 40), (122, 58)]), fill=(180, 140, 90, 255), width=int(1.5 * S))   # chopsticks
    d.line(sc([(72, 46), (122, 62)]), fill=OL, width=int(2.6 * S)); d.line(sc([(72, 46), (122, 62)]), fill=(180, 140, 90, 255), width=int(1.5 * S))
    dsave(im, 'SignatureChainmotherShabu')


save_all('Fish_Pit_Chainmother', chain_side(), chain_top())
float_trophy().save(os.path.join(T, 'Cesspit', 'PitChainmotherFloat.png'))
salad()
shabu()
print('ok')
