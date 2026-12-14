# The stratum's new life, XLVIII (PitStratumLifeXLVIII.cs): the scaly-foot snail of the lava gardens (a black shell
# plated in iron on a foot armoured in iron scales), the seep mussel of the tar pits (long and brown, its mantle
# fringed), the osedax of the leviathan's road (red plumes like flowers growing out of a bone), and the sinus ray of
# the beating heart (a little round electric ray as red as the floor, sparking).
#   python art_stratumlife48.py <OpenSeas Textures>
import sys, os, math, random, colorsys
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





def hue(h, a=255, s=0.75, v=1.0):
    r, g, b = colorsys.hsv_to_rgb(h % 1.0, s, v)
    return (int(r * 255), int(g * 255), int(b * 255), a)


def nosed(spine, ws, nose=0.14):
    # tubei's widths, with the head end rounded off instead of cut square
    n = len(spine); out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        w = ws[k] + (ws[k + 1] - ws[k]) * (f - k)
        t = i / max(1, n - 1)
        out.append(w * math.sqrt(max(0.0, 1.0 - (1.0 - min(1.0, t / nose)) ** 2)))
    return tube(spine, out)


def side_body(spine, ws):
    top, bot = nosed(spine, ws)
    return top, bot, poly(top, bot)


def top_fish(L, ws, col, cold, fins, rnd, eyes=None, eyecol=(40, 30, 20, 255)):
    """A fish from above, head at the top: a body along the middle with the widths ws, side fins as given."""
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 112 - L / 2 + t * L / 30) for t in range(31)]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=cold)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=col)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 112 - L / 2), (cx, 112 + L / 2)]), fill=cold, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    if eyes:
        for (x, y, r) in eyes: eye(od, x, y, r, iris=eyecol)
    return out


def glowdot(im, x, y, r, col, blur):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


IRON, IRONL, IROND = (52, 54, 60, 255), (150, 156, 168, 255), (24, 24, 28, 255)


def scales(d, pts, rnd, r=3.2):
    for (x, y) in pts:
        c = lerpc(IRON, IRONL, rnd.uniform(0, 0.45))
        d.pieslice(sc([(x - r, y - r), (x + r, y + r)]), 0, 180, fill=c, outline=IROND)
        d.arc(sc([(x - r * 0.6, y - r * 0.4), (x + r * 0.3, y + r * 0.5)]), 200, 300, fill=(200, 206, 216, 255), width=max(1, int(0.5 * S)))


def snail_side():
    im = new(); rnd = random.Random(4801)
    foot = new(); fd = ImageDraw.Draw(foot)
    fbody = spline([(40, 150), (70, 136), (120, 132), (170, 134), (196, 146), (190, 158), (120, 162), (50, 160)], 8)
    fd.polygon(sc(fbody), fill=(70, 66, 66, 255))
    pts = []
    for row in range(3):
        for k in range(16):
            x = 50 + k * 9 + (row % 2) * 4.5; y = 140 + row * 6
            pts.append((x, y))
    scales(fd, pts, rnd, 3.6)
    im.alpha_composite(outlined(foot, 1.0))
    # the head and its two tentacles, to the right
    hd = new(); hdd = ImageDraw.Draw(hd)
    hdd.ellipse(sc([(176, 128), (206, 154)]), fill=(96, 86, 84, 255))
    hdd.line(sc(spline([(196, 132), (206, 116), (214, 104)], 6)), fill=(96, 86, 84, 255), width=int(3.4 * S))
    hdd.line(sc(spline([(186, 130), (190, 112), (192, 98)], 6)), fill=(96, 86, 84, 255), width=int(3.4 * S))
    im.alpha_composite(outlined(hd, 0.8))
    # the shell: a low dome coil, black and shining, plated
    sh = new(); sd = ImageDraw.Draw(sh)
    shell = spline([(46, 140), (50, 100), (80, 66), (124, 58), (162, 80), (172, 120), (164, 140)], 10)
    sd.polygon(sc(shell), fill=(30, 30, 36, 255))
    for k in range(5):
        r = 44 - k * 8
        sd.arc(sc([(110 - r * 1.25, 104 - r), (110 + r * 1.25, 104 + r)]), 180, 360, fill=(70, 72, 84, 255), width=int(1.6 * S))
    for k in range(14):
        a = math.radians(180 + k * 13)
        sd.line(sc([(110 + math.cos(a) * 14, 104 + math.sin(a) * 12), (110 + math.cos(a) * 58, 104 + math.sin(a) * 46)]), fill=(56, 58, 68, 255), width=int(1 * S))
    im.alpha_composite(outlined(sh, 1.0))
    hl = Image.new('L', im.size, 0); ImageDraw.Draw(hl).ellipse(sc([(72, 66), (120, 88)]), fill=255)
    shade(im, ImageChops.multiply(hl, sh.split()[3]), (200, 210, 230, 160), 4)
    d = ImageDraw.Draw(im)
    eye(d, 212, 104, 2.4); eye(d, 192, 99, 2.4)
    return im


def snail_top(rnd):
    im = new()
    foot = new(); fd = ImageDraw.Draw(foot)
    fd.ellipse(sc([(66, 42), (158, 196)]), fill=(70, 66, 66, 255))
    pts = []
    for k in range(40):
        a = math.radians(k * 9)
        for rr in (0.9, 0.8):
            pts.append((112 + math.cos(a) * 44 * rr, 120 + math.sin(a) * 74 * rr))
    scales(fd, pts, rnd, 3.4)
    im.alpha_composite(outlined(foot, 1.0))
    hd = new(); hdd = ImageDraw.Draw(hd)
    hdd.ellipse(sc([(96, 26), (128, 58)]), fill=(96, 86, 84, 255))
    for s in (-1, 1): hdd.line(sc([(112 + s * 6, 34), (112 + s * 16, 12)]), fill=(96, 86, 84, 255), width=int(3.4 * S))
    im.alpha_composite(outlined(hd, 0.8))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(74, 68), (150, 170)]), fill=(30, 30, 36, 255))
    pts = [(112 + math.cos(t) * (4 + t * 3.4), 122 + math.sin(t) * (4 + t * 4.2)) for t in [i * 0.2 for i in range(64)]]
    sd.line(sc(pts), fill=(84, 86, 98, 255), width=int(1.8 * S))
    im.alpha_composite(outlined(sh, 1.0))
    hl = Image.new('L', im.size, 0); ImageDraw.Draw(hl).ellipse(sc([(88, 78), (116, 104)]), fill=255)
    shade(im, ImageChops.multiply(hl, sh.split()[3]), (200, 210, 230, 150), 4)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, 112 + s * 16, 12, 2.4)
    return im


MUS, MUSL, MUSD = (84, 58, 40, 255), (150, 112, 74, 255), (44, 30, 22, 255)


def mussel_side():
    im = new(); rnd = random.Random(4802)
    shell = spline([(24, 128), (40, 104), (90, 86), (150, 82), (196, 96), (204, 118), (180, 136), (110, 142), (50, 140)], 10)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.polygon(sc(shell), fill=MUS)
    im.alpha_composite(outlined(sh, 1.0))
    gl = new(); gd = ImageDraw.Draw(gl)
    for k in range(1, 9):                                           # growth lines, round from the hinge at the left
        f = k / 9
        gd.arc(sc([(24 - 10 * f, 128 - 58 * f), (24 + 190 * f, 128 + 18 * f)]), 250, 360, fill=MUSD, width=int(1.1 * S))
    im.alpha_composite(clip_to(gl, shell))
    g = new(); ImageDraw.Draw(g).line(sc(spline([(40, 108), (100, 92), (170, 92)], 8)), fill=(200, 170, 120, 255), width=int(7 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), shell))
    d = ImageDraw.Draw(im)
    # the gape at the bottom, the fringed mantle showing, and a tuft of byssus threads
    gape = spline([(80, 140), (130, 146), (180, 138)], 8)
    d.line(sc(gape), fill=(232, 200, 150, 255), width=int(3 * S))
    for k in range(14):
        x, y = gape[k * len(gape) // 14]
        d.line(sc([(x, y), (x + rnd.uniform(-1, 1), y + 4)]), fill=(250, 226, 180, 255), width=max(1, int(0.8 * S)))
    for k in range(7):
        d.line(sc(spline([(64, 140), (58 + k * 3, 156), (50 + k * 5, 170 + rnd.uniform(0, 8))], 6)), fill=(190, 160, 100, 255), width=max(1, int(0.8 * S)))
    for k in range(10):                                             # a smear of tar on it
        x, y = rnd.uniform(60, 170), rnd.uniform(96, 130)
        d.ellipse(sc([(x - 2, y - 1.4), (x + 2, y + 1.4)]), fill=(20, 16, 14, 230))
    return im


def mussel_top(rnd):
    im = new()
    shell = spline([(112, 24), (126, 50), (134, 110), (128, 170), (112, 204), (96, 170), (90, 110), (98, 50), (112, 24)], 8)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.polygon(sc(shell), fill=MUS)
    im.alpha_composite(outlined(sh, 1.0))
    gl = new(); gd = ImageDraw.Draw(gl)
    for k in range(1, 8):
        y = 40 + k * 20
        gd.arc(sc([(90, y - 10), (134, y + 10)]), 0, 180, fill=MUSD, width=int(1 * S))
    im.alpha_composite(clip_to(gl, shell))
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 30), (112, 198)]), fill=(28, 20, 16, 255), width=int(1.6 * S))     # where the two valves meet
    g = new(); ImageDraw.Draw(g).line(sc([(104, 40), (104, 180)]), fill=(200, 170, 120, 255), width=int(5 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), shell))
    return im


BONE, BONED = (232, 222, 200, 255), (176, 160, 136, 255)
PL, PLL, PLD = (214, 40, 52, 255), (255, 130, 130, 255), (130, 16, 26, 255)


def plume(d, x, y, h, lean, rnd):
    tip = (x + lean, y - h)
    pts = spline([(x, y), (x + lean * 0.3, y - h * 0.4), tip], 8)
    d.line(sc(pts), fill=(240, 170, 160, 255), width=int(2.2 * S))      # the trunk, pale pink
    for k in range(4):                                                  # four red feathery palps
        a = -90 + lean * 1.4 + (k - 1.5) * 22
        e = (tip[0] + math.cos(math.radians(a)) * h * 0.5, tip[1] + math.sin(math.radians(a)) * h * 0.5)
        d.line(sc([tip, e]), fill=PL, width=int(2.6 * S))
        for j in range(1, 7):
            t = j / 7
            px, py = tip[0] + (e[0] - tip[0]) * t, tip[1] + (e[1] - tip[1]) * t
            for s in (-1, 1):
                aa = math.radians(a + s * 70)
                d.line(sc([(px, py), (px + math.cos(aa) * 3.5, py + math.sin(aa) * 3.5)]), fill=PLL, width=max(1, int(0.7 * S)))


def osedax_side():
    im = new(); rnd = random.Random(4803)
    bn = new(); bd = ImageDraw.Draw(bn)
    bone = spline([(20, 160), (60, 150), (110, 152), (160, 148), (204, 156), (206, 176), (160, 172), (110, 176), (60, 174), (18, 180)], 8)
    bd.polygon(sc(bone), fill=BONE)
    for k in range(18):
        x, y = rnd.uniform(30, 196), rnd.uniform(156, 172)
        bd.ellipse(sc([(x - 1.4, y - 1), (x + 1.4, y + 1)]), fill=BONED)
    bd.ellipse(sc([(8, 152), (34, 186)]), fill=BONE); bd.ellipse(sc([(194, 146), (216, 182)]), fill=BONE)
    for (x, y) in ((24, 168), (206, 164)): bd.ellipse(sc([(x - 6, y - 6), (x + 6, y + 6)]), fill=(206, 190, 160, 255))
    im.alpha_composite(outlined(bn, 1.0))
    pl = new(); pd = ImageDraw.Draw(pl)
    for k, x in enumerate((56, 84, 112, 140, 168)):
        plume(pd, x + rnd.uniform(-4, 4), 156, rnd.uniform(48, 92), rnd.uniform(-14, 14), rnd)
    for x in (56, 84, 112, 140, 168): pd.ellipse(sc([(x - 4, 152), (x + 4, 160)]), fill=(150, 60, 50, 255))
    im.alpha_composite(outlined(pl, 0.6))
    return im


def osedax_top(rnd):
    im = new()
    bn = new(); bd = ImageDraw.Draw(bn)
    bd.rounded_rectangle(sc([(92, 20), (132, 204)]), radius=16 * S, fill=BONE)
    for k in range(20):
        x, y = rnd.uniform(96, 128), rnd.uniform(26, 198)
        bd.ellipse(sc([(x - 1.2, y - 1), (x + 1.2, y + 1)]), fill=BONED)
    im.alpha_composite(outlined(bn, 1.0))
    pl = new(); pd = ImageDraw.Draw(pl)
    for y in (48, 86, 124, 162):                                        # the plumes from above: red rosettes
        x = 112 + rnd.uniform(-6, 6)
        for k in range(4):
            a = math.radians(k * 90 + rnd.uniform(-20, 20) + 45)
            e = (x + math.cos(a) * 18, y + math.sin(a) * 18)
            pd.line(sc([(x, y), e]), fill=PL, width=int(2.6 * S))
            for j in range(1, 6):
                t = j / 6
                px, py = x + (e[0] - x) * t, y + (e[1] - y) * t
                for s in (-1, 1):
                    aa = a + s * math.radians(70)
                    pd.line(sc([(px, py), (px + math.cos(aa) * 3.4, py + math.sin(aa) * 3.4)]), fill=PLL, width=max(1, int(0.7 * S)))
        pd.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=(240, 170, 160, 255))
    im.alpha_composite(outlined(pl, 0.6))
    return im


RAY, RAYL, RAYD = (196, 40, 52, 255), (240, 120, 120, 255), (110, 16, 28, 255)


def sparks(im, pts, rnd):
    g = new(); gd = ImageDraw.Draw(g)
    for (x, y) in pts:
        p = [(x, y)]
        for k in range(4):
            x += rnd.uniform(4, 8) * (1 if x > 112 else -1); y += rnd.uniform(-6, 6); p.append((x, y))
        gd.line(sc(p), fill=(250, 250, 200, 255), width=int(1.4 * S))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.6 * S)))
    im.alpha_composite(g)


def ray_top(rnd):
    im = new()
    b = new(); bd = ImageDraw.Draw(b)
    bd.polygon(sc([(94, 140), (130, 140), (120, 196), (104, 196)]), fill=RAY)       # the short thick tail
    bd.polygon(sc(spline([(104, 192), (92, 212), (112, 206), (132, 212), (120, 192)], 6)), fill=RAY)   # its fin
    for y in (160, 178): bd.polygon(sc([(108, y), (112, y - 10), (118, y + 2)]), fill=RAYD)            # the two little dorsals
    bd.polygon(sc(spline([(112, 44), (150, 48), (180, 76), (184, 104), (166, 138), (112, 150), (58, 138), (40, 104), (44, 76), (74, 48), (112, 44)], 8)), fill=RAY)   # the round disc, a little wider than long
    im.alpha_composite(outlined(b, 1.0))
    disc = blob(112, 98, 60, 58)
    for k in range(26):                                                              # pale spots
        x, y = rnd.uniform(64, 160), rnd.uniform(52, 146)
        if (x - 112) ** 2 / 3600 + (y - 98) ** 2 / 3364 > 0.8: continue
        r = rnd.uniform(1.6, 3.4)
        ImageDraw.Draw(im).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=RAYL)
    for s in (-1, 1):                                                                # the two kidney-shaped electric organs, glowing
        o = new(); ImageDraw.Draw(o).ellipse(sc([(112 + s * 34 - 10, 78), (112 + s * 34 + 10, 122)]), fill=(255, 190, 150, 90))
        im.alpha_composite(o.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        eye(d, 112 + s * 9, 62, 2.4, iris=(40, 20, 20, 255))
        d.ellipse(sc([(112 + s * 12 - 2, 70), (112 + s * 12 + 2, 74)]), fill=RAYD)      # the spiracles behind the eyes
    sparks(im, [(46, 96), (178, 100), (52, 70)], rnd)
    return im


def ray_side():
    im = new(); rnd = random.Random(4804)
    b = new(); bd = ImageDraw.Draw(b)
    body = spline([(30, 120), (60, 104), (120, 96), (176, 104), (196, 116), (170, 126), (110, 128), (50, 126)], 8)
    bd.polygon(sc(body), fill=RAY)
    bd.polygon(sc([(36, 118), (8, 112), (6, 124), (36, 124)]), fill=RAY)
    bd.polygon(sc([(12, 104), (2, 118), (14, 132)]), fill=RAY)
    im.alpha_composite(outlined(b, 1.0))
    d = ImageDraw.Draw(im)
    for k in range(12):
        x, y = rnd.uniform(50, 180), rnd.uniform(102, 116)
        d.ellipse(sc([(x - 2, y - 1.4), (x + 2, y + 1.4)]), fill=RAYL)
    d.line(sc(spline([(40, 124), (110, 126), (180, 120)], 6)), fill=RAYD, width=int(1.2 * S))
    eye(d, 150, 98, 3.6, iris=(40, 20, 20, 255))
    sparks(im, [(190, 112), (40, 106)], rnd)
    return im


r = random.Random(4800)
save_all('Fish_Pit_ScalyfootSnail', snail_side(), snail_top(r))
save_all('Fish_Pit_SeepMussel', mussel_side(), mussel_top(r))
save_all('Fish_Pit_Osedax', osedax_side(), osedax_top(r))
save_all('Fish_Pit_SinusRay', ray_side(), ray_top(r))
print('ok')
