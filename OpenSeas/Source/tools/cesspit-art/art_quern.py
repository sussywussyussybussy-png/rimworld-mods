# The Quern (PitQuern.cs), the pearl beds' leviathan: an eagle ray as wide as a barn, dark on the back and dappled with
# spots as white as pearl, a duck-bill snout and a whip of a tail; its plate (OS_PitQuernPlate, a slab of ridged tooth
# like a millstone), and its two dishes, quern usuzukuri (thin raw slices in a rosette on a dark plate) and quern eihire
# (its fin dried and grilled, torn into strips, with mayonnaise and shichimi).
#   python art_quern.py <OpenSeas Textures>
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



def fpoly(base, tip): return list(base) + list(tip)   # a fin: along its base, then back along its edge


def side_fish(spine, ws, col, back, belly, fins, finc, blur=5, nose=0.14):
    """A fish side view, head to the right: fins under the body, the body shaded dark on the back and pale below."""
    im = new()
    top, bot = nosed(spine, ws, nose)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=finc)
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=col)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=back, width=int(10 * S)); sd.line(sc(bot), fill=belly, width=int(10 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))
    return im, top, bot, body


def fin_rays(d, base, tip_pts, col):
    for (a, b) in zip(base, tip_pts):
        d.line(sc([a, b]), fill=col, width=max(1, int(0.5 * S)))




def clip_im(layer, shape):
    layer.putalpha(ImageChops.multiply(layer.split()[3], shape.split()[3]))
    return layer


def soft(im, layer, blur, gain=1.0):
    im.alpha_composite(layer.filter(ImageFilter.GaussianBlur(blur * S)))


DK, DKL, DKD = (58, 66, 84, 255), (96, 108, 130, 255), (30, 34, 46, 255)
BELLY = (226, 228, 232, 255)


def ray_top(rnd):
    """The ray from above, head to the right, wings up and down."""
    im = new()
    cx, cy = 116, 112
    # the tail first, a long whip trailing off to the left, with its spine near the root
    tail = spline([(cx - 30, cy), (cx - 70, cy + 4), (cx - 104, cy - 6), (cx - 118, cy + 2)], 12)
    tl = new(); td = ImageDraw.Draw(tl)
    for i in range(len(tail) - 1):
        w = max(0.8, 4.2 * (1 - i / len(tail)))
        td.line(sc([tail[i], tail[i + 1]]), fill=DK, width=int(w * 2 * S))
    td.polygon(sc([(cx - 36, cy - 2), (cx - 54, cy - 10), (cx - 52, cy - 4)]), fill=(200, 200, 190, 255))   # the venom spine
    im.alpha_composite(outlined(tl, 0.9))
    # the wings: a broad diamond, leading edges curved forward, trailing edges swept and a little scalloped
    wing = spline([(cx + 34, cy - 10), (cx + 14, cy - 46), (cx - 16, cy - 96), (cx - 26, cy - 92), (cx - 24, cy - 60), (cx - 32, cy - 22),
                   (cx - 36, cy), (cx - 32, cy + 22), (cx - 24, cy + 60), (cx - 26, cy + 92), (cx - 16, cy + 96), (cx + 14, cy + 46), (cx + 34, cy + 10)], 10)
    # the pelvic fins, little flaps behind
    pf = new(); pd = ImageDraw.Draw(pf)
    pd.polygon(sc([(cx - 30, cy - 6), (cx - 46, cy - 16), (cx - 44, cy - 2)]), fill=DKL)
    pd.polygon(sc([(cx - 30, cy + 6), (cx - 46, cy + 16), (cx - 44, cy + 2)]), fill=DKL)
    im.alpha_composite(outlined(pf, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(wing), fill=DK)
    # the head and its duck-bill snout, out in front of the wings
    head = spline([(cx + 26, cy - 14), (cx + 44, cy - 13), (cx + 58, cy - 8), (cx + 64, cy), (cx + 58, cy + 8), (cx + 44, cy + 13), (cx + 26, cy + 14)], 8)
    ImageDraw.Draw(b).polygon(sc(head), fill=DK)
    im.alpha_composite(outlined(b, 1.1))
    body = wing + head
    # a ridge of muscle down the middle, lighter, and the wings darkening to their tips
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 34, cy - 18), (cx + 50, cy + 18)]), fill=DKL)
    im.alpha_composite(clip_im(sh.filter(ImageFilter.GaussianBlur(7 * S)), b))
    tips = new(); tpd = ImageDraw.Draw(tips)
    tpd.ellipse(sc([(cx - 40, cy - 110), (cx + 10, cy - 70)]), fill=DKD); tpd.ellipse(sc([(cx - 40, cy + 70), (cx + 10, cy + 110)]), fill=DKD)
    im.alpha_composite(clip_im(tips.filter(ImageFilter.GaussianBlur(9 * S)), b))
    # the pearl spots, white rings and dots all over the back, with a glint of nacre in some
    sp = new(); spd = ImageDraw.Draw(sp)
    for k in range(150):
        x, y = rnd.uniform(cx - 40, cx + 60), rnd.uniform(cy - 100, cy + 100)
        r = rnd.uniform(1.4, 3.6)
        if rnd.random() < 0.35:
            spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(240, 238, 230, 235), width=max(1, int(0.9 * S)))
        else:
            spd.ellipse(sc([(x - r * 0.7, y - r * 0.7), (x + r * 0.7, y + r * 0.7)]), fill=rnd.choice([(244, 242, 236, 240), (230, 236, 246, 230), (246, 236, 240, 230)]))
    im.alpha_composite(clip_im(sp, b))
    gl = new(); gld = ImageDraw.Draw(gl)
    for k in range(18):
        x, y = rnd.uniform(cx - 30, cx + 40), rnd.uniform(cy - 80, cy + 80)
        gld.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=rnd.choice([(150, 220, 255, 150), (220, 170, 255, 140), (170, 255, 220, 140)]))
    im.alpha_composite(clip_im(gl.filter(ImageFilter.GaussianBlur(1 * S)), b))
    d = ImageDraw.Draw(im)
    # its old scars healed white, two long ones across a wing
    d.line(sc(spline([(cx - 4, cy - 70), (cx + 6, cy - 54), (cx + 10, cy - 36)], 6)), fill=(200, 196, 190, 200), width=max(1, int(0.9 * S)))
    # the eyes, on the sides of the head, and the spiracles behind them
    eye(d, cx + 40, cy - 14, 3.6, iris=(30, 30, 40, 255)); eye(d, cx + 40, cy + 14, 3.6, iris=(30, 30, 40, 255))
    for s in (-1, 1): d.ellipse(sc([(cx + 26, cy + s * 12 - 2), (cx + 31, cy + s * 12 + 2)]), fill=(20, 22, 30, 255))
    d.arc(sc([(cx + 50, cy - 7), (cx + 66, cy + 7)]), 300, 60, fill=(120, 130, 150, 255), width=max(1, int(0.8 * S)))   # the lip of the bill
    return im


def ray_up(rnd):
    return rot90(ray_top(rnd))


def plate_trophy():
    R = 128
    rnd = random.Random(7601)
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(12, 92), (116, 120)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    # the slab, a thick curved plate like a millstone's face, white, its edge showing the layers of tooth
    top = spline([(14, 58), (40, 44), (88, 44), (114, 58)], 8)
    bot = spline([(114, 58), (116, 90), (90, 106), (38, 106), (12, 90), (14, 58)], 8)
    d.polygon(sc(top + bot), fill=(214, 208, 192, 255), outline=OL)
    face = spline([(14, 58), (40, 44), (88, 44), (114, 58), (88, 74), (40, 74)], 8)
    d.polygon(sc(face), fill=(240, 236, 224, 255), outline=OL)
    for k in range(5):                                                   # the layers in the edge
        y = 80 + k * 4.5
        d.line(sc(spline([(14, y - 18 + k), (40, y + 6), (88, y + 6), (114, y - 18 + k)], 8)), fill=(176, 168, 150, 255), width=max(1, int(0.7 * S)))
    # the grinding face: rows of six-sided tiles of tooth, worn smooth in the middle
    for row in range(5):
        for col in range(12):
            x = 22 + col * 7.4 + (row % 2) * 3.7
            y = 50 + row * 5
            fx = (x - 64) / 50.0
            if (y - 59) ** 2 / 225 + fx * fx > 1.05: continue
            hx = [(x + math.cos(a) * 3.2, y + math.sin(a) * 2.0) for a in [i * math.pi / 3 for i in range(6)]]
            worn = abs(x - 64) < 24 and abs(y - 59) < 8
            d.polygon(sc(hx), fill=(248, 246, 238, 255) if worn else (228, 222, 206, 255), outline=(150, 142, 124, 255))
    for k in range(9):                                                   # crumbs of pearl and shell caught in the grooves
        x, y = rnd.uniform(26, 102), rnd.uniform(48, 70)
        r = rnd.uniform(0.8, 1.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([(250, 250, 255, 255), (220, 236, 250, 255), (250, 230, 240, 255)]), outline=(150, 150, 160, 255))
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def usuzukuri():
    rnd = random.Random(7602)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 22), (124, 122)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(4, 16), (120, 114)]), fill=(24, 40, 70, 255), outline=OL, width=int(1.3 * S))       # a dark blue plate
    pat = dnew(); ppd = ImageDraw.Draw(pat)                                # its pattern, waves in gold, under the slices
    for k in range(7):
        ppd.arc(sc([(14 + k * 12, 50), (34 + k * 12, 70)]), 180, 360, fill=(200, 170, 90, 255), width=max(1, int(0.8 * S)))
        ppd.arc(sc([(20 + k * 12, 64), (40 + k * 12, 84)]), 180, 360, fill=(200, 170, 90, 255), width=max(1, int(0.8 * S)))
    im.alpha_composite(pat)
    sl = dnew(); sd = ImageDraw.Draw(sl)
    cx, cy = 62, 65
    for ring, (n, R0, R1, rx) in enumerate([(18, 18, 44, 1.0), (12, 8, 28, 1.0)]):
        for k in range(n):                                                 # the slices, so thin the gold shows through
            a = 2 * math.pi * k / n + ring * 0.13
            l = (cx + math.cos(a - 0.12) * R0, cy + math.sin(a - 0.12) * R0 * 0.82)
            r = (cx + math.cos(a + 0.12) * R0, cy + math.sin(a + 0.12) * R0 * 0.82)
            t1 = (cx + math.cos(a - 0.16) * R1, cy + math.sin(a - 0.16) * R1 * 0.82)
            t2 = (cx + math.cos(a + 0.18) * R1, cy + math.sin(a + 0.18) * R1 * 0.82)
            sd.polygon(sc([l, t1, t2, r]), fill=(250, 242, 246, 165), outline=(196, 150, 176, 255))
            sd.line(sc([((l[0] + r[0]) / 2, (l[1] + r[1]) / 2), ((t1[0] + t2[0]) / 2, (t1[1] + t2[1]) / 2)]), fill=(255, 255, 255, 140), width=max(1, int(0.6 * S)))
    im.alpha_composite(sl)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(55, 58), (69, 72)]), fill=(120, 170, 80, 255), outline=OL)          # a knot of chopped scallion in the middle
    for k in range(10):
        x, y = rnd.uniform(57, 67), rnd.uniform(60, 70)
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(200, 240, 150, 255))
    d.ellipse(sc([(92, 92), (124, 120)]), fill=(240, 236, 228, 255), outline=OL, width=int(1 * S))   # a little dish of ponzu
    d.ellipse(sc([(96, 96), (120, 116)]), fill=(120, 70, 30, 255))
    d.ellipse(sc([(102, 100), (110, 106)]), fill=(230, 110, 70, 255), outline=OL)      # with a dab of grated radish and chilli
    dsave(im, 'SignatureQuern')


def eihire():
    rnd = random.Random(7603)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 34), (124, 118)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(6, 30), (122, 110)]), radius=8 * S, fill=(236, 230, 216, 255), outline=OL, width=int(1.3 * S))   # a long cream plate
    d.rounded_rectangle(sc([(12, 36), (116, 104)]), radius=6 * S, outline=(150, 120, 80, 255), width=max(1, int(0.8 * S)))
    for k in range(7):                                                     # the strips of fin, amber and curled, grill-marked
        x, y = rnd.uniform(26, 70), rnd.uniform(48, 92)
        a = rnd.uniform(-0.6, 0.6)
        L = rnd.uniform(24, 34); w = rnd.uniform(7, 10)
        pts = []
        for i in range(9):
            t = i / 8.0
            u = -L / 2 + t * L
            off = 1.6 * math.sin(t * math.pi * 1.4 + k)
            pts.append((u, off - w / 2))
        pts2 = [(u, v + w) for (u, v) in pts]
        ca, sa = math.cos(a), math.sin(a)
        poly_ = [(x + u * ca - v * sa, y + u * sa + v * ca) for (u, v) in pts + pts2[::-1]]
        d.polygon(sc(poly_), fill=rnd.choice([(196, 132, 60, 255), (212, 150, 74, 255), (180, 116, 52, 255)]), outline=OL)
        for m_ in range(3):
            u = -L / 3 + m_ * L / 3
            p0 = (x + u * ca - (-w / 2) * sa, y + u * sa + (-w / 2) * ca); p1 = (x + (u + 2) * ca - (w / 2) * sa, y + (u + 2) * sa + (w / 2) * ca)
            d.line(sc([p0, p1]), fill=(140, 80, 36, 200), width=max(1, int(0.7 * S)))
    d.ellipse(sc([(86, 62), (112, 88)]), fill=(250, 244, 210, 255), outline=OL)     # mayonnaise
    for k in range(16):                                                    # and shichimi on it
        x, y = rnd.uniform(90, 108), rnd.uniform(66, 84)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=rnd.choice([(200, 40, 30, 255), (40, 30, 20, 255), (220, 120, 40, 255)]))
    dsave(im, 'SignatureQuernEihire')


r = random.Random(7600)
save_all('Fish_Pit_Quern', ray_top(random.Random(7600)), ray_up(random.Random(7600)))
plate_trophy().save(os.path.join(T, 'Cesspit', 'PitQuernPlate.png'))
usuzukuri()
eihire()
print('ok')
