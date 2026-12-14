# The stratum's new life, XLVII (PitStratumLifeXLVII.cs): the choir pipefish of the bone choir (white, thin as a reed,
# ringed in bony plates like a flute), the pelagothuria of the unbottom (a swimming sea cucumber, clear and rose inside,
# with a webbed veil), the argonaut of the kraken's garden (a little octopus in her own paper shell), and the prism goby
# of the prism caves (clear as crystal, splitting the light into colours).
#   python art_stratumlife47.py <OpenSeas Textures>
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


# ---- the choir pipefish
BN, BNL, BND = (236, 230, 214, 255), (252, 250, 242, 255), (180, 170, 150, 255)


def pipe_side():
    im = new()
    spine = spline([(214, 104), (190, 106), (160, 108), (120, 110), (80, 110), (44, 108), (22, 108)], 8)
    top, bot, body = side_body(spine, [8, 9, 14, 14, 12, 9, 6, 3])
    if sum(y for x, y in top) > sum(y for x, y in bot): top, bot = bot, top
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(26, 108), (8, 96), (4, 108), (8, 120), (26, 110)], 6)), fill=BND)                 # the little fan of a tail
    for k in range(5): fd.line(sc([(24, 108), (6, 98 + k * 5)]), fill=BN, width=int(0.6 * S))
    fd.polygon(sc(spline([(112, 103), (106, 94), (90, 94), (86, 104)], 6)), fill=(240, 236, 226, 200))        # dorsal, a little clear fan
    for k in range(6): fd.line(sc([(88 + k * 4.4, 104), (90 + k * 3.6, 95)]), fill=BND, width=int(0.6 * S))
    im.alpha_composite(outlined(fl, 0.7))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=BN)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(top), fill=BNL, width=int(4 * S)); gd.line(sc(bot), fill=BND, width=int(5 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.5 * S)), body))
    rg = new(); rd = ImageDraw.Draw(rg)
    for x in range(36, 172, 7):                                                                              # the bony rings, like a flute's
        rd.line(sc([(x, 90), (x + 2, 130)]), fill=BND, width=int(1 * S))
    for x in (60, 95, 130): rd.ellipse(sc([(x - 2, 108), (x + 2, 112)]), fill=(90, 80, 70, 255))            # finger holes, as it looks
    im.alpha_composite(clip_to(rg, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(214, 102), (220, 107)]), fill=OL)                                                         # the little mouth at the snout's end
    eye(od, 168, 104, 3.4, iris=(60, 50, 40, 255))
    return out


def pipe_top(rnd):
    return top_fish(200, [4, 5, 9, 10, 9, 8, 7, 5, 3, 1], BN, BND, [spline([(112 - 4, 74), (112 - 12, 80), (112 - 4, 84)], 6), spline([(112 + 4, 74), (112 + 12, 80), (112 + 4, 84)], 6), [(112, 206), (102, 220), (122, 220)]], rnd, eyes=[(112 - 5, 52, 2.4), (112 + 5, 52, 2.4)], eyecol=(60, 50, 40, 255))


# ---- the pelagothuria
ROSE, ROSEL, GUT = (240, 170, 180, 150), (255, 220, 225, 170), (200, 70, 90, 230)


def cuke_side():
    im = new(); rnd = random.Random(4711)
    body = spline([(150, 100), (110, 96), (70, 104), (44, 116), (40, 126), (64, 130), (110, 128), (150, 124)], 8)
    veil = new(); vd = ImageDraw.Draw(veil)
    tips = []
    for k in range(9):                                                                                       # the webbed veil, open like an umbrella
        a = math.radians(-80 + k * 20)
        tips.append((150 + math.cos(a) * 46, 112 + math.sin(a) * 50))
    vd.polygon(sc([(146, 102)] + [(x, y) for x, y in tips] + [(146, 122)]), fill=ROSE)
    for x, y in tips: vd.line(sc([(150, 112), (x, y)]), fill=(255, 200, 210, 230), width=int(1.4 * S))
    for x, y in tips: vd.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(255, 150, 170, 255))
    im.alpha_composite(outlined(veil, 0.6))
    d = ImageDraw.Draw(im)
    b = new(); bd = ImageDraw.Draw(b); bd.polygon(sc(body), fill=ROSE)
    im.alpha_composite(outlined(b, 0.8))
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(spline([(146, 112), (110, 114), (80, 118), (56, 122), (46, 122)], 8)), fill=GUT, width=int(5 * S))   # the gut, showing through
    gd.line(sc([(144, 104), (60, 112)]), fill=ROSEL, width=int(3 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    for k in range(10):
        x = 60 + k * 9; d = ImageDraw.Draw(im)
        d.ellipse(sc([(x - 1, 127), (x + 1, 131)]), fill=(255, 160, 175, 255))                                # little tube feet
    return im


def cuke_top(rnd):
    im = new()
    veil = new(); vd = ImageDraw.Draw(veil)
    tips = [(112 + math.cos(math.radians(k * 360 / 14)) * 62, 86 + math.sin(math.radians(k * 360 / 14)) * 62) for k in range(14)]
    vd.polygon(sc(tips), fill=ROSE)
    for x, y in tips: vd.line(sc([(112, 86), (x, y)]), fill=(255, 200, 210, 230), width=int(1.4 * S))
    for x, y in tips: vd.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(255, 150, 170, 255))
    im.alpha_composite(outlined(veil, 0.6))
    b = new(); bd = ImageDraw.Draw(b); bd.ellipse(sc([(96, 90), (128, 190)]), fill=ROSE)
    im.alpha_composite(outlined(b, 0.8))
    g = new(); gd = ImageDraw.Draw(g); gd.line(sc([(112, 90), (112, 180)]), fill=GUT, width=int(5 * S))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.2 * S)))
    d = ImageDraw.Draw(im); d.ellipse(sc([(106, 80), (118, 92)]), fill=(150, 40, 60, 255), outline=OL)       # the mouth
    return im


# ---- the argonaut
PAPER, PAPERD, OCTO = (248, 246, 236, 255), (206, 200, 186, 255), (176, 120, 150, 255)


def argo_side():
    im = new(); rnd = random.Random(4721)
    # the paper shell: a flat fluted spiral, opening to the right, the keel along the bottom knobbed
    cx, cy = 104, 108
    outer, inner = [], []
    for k in range(60):
        t = k / 59; a = math.radians(250 - t * 330); r = 26 + t * 42; ri = 8 + t * 18
        outer.append((cx + math.cos(a) * r * 1.1, cy - math.sin(a) * r * 0.9))
        inner.append((cx + math.cos(a) * ri * 1.1, cy - math.sin(a) * ri * 0.9))
    shellp = outer + inner[::-1]
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.polygon(sc(shellp), fill=PAPER)
    sd.ellipse(sc([(cx - 14, cy - 12), (cx + 14, cy + 12)]), fill=PAPER)
    im.alpha_composite(outlined(sh, 1.0))
    rib = new(); rd = ImageDraw.Draw(rib)
    for k in range(1, 15):                                                                                    # the flutes, radiating
        t = k / 15; a = math.radians(250 - t * 330); r = 26 + t * 42; ri = 8 + t * 18
        rd.line(sc([(cx + math.cos(a) * ri * 1.1, cy - math.sin(a) * ri * 0.9), (cx + math.cos(a) * r * 1.1, cy - math.sin(a) * r * 0.9)]), fill=PAPERD, width=int(1.2 * S))
    for p in outer[::4]: rd.ellipse(sc([(p[0] - 2, p[1] - 2), (p[0] + 2, p[1] + 2)]), fill=(230, 226, 214, 255))   # the knobbed keel
    rd.ellipse(sc([(cx - 12, cy - 10), (cx + 12, cy + 10)]), fill=(210, 190, 160, 255))                      # the coil, a little brown
    im.alpha_composite(clip_to(rib, shellp))
    ImageDraw.Draw(im).line(sc(inner), fill=PAPERD, width=int(1.4 * S))
    o = new(); od = ImageDraw.Draw(o)
    od.ellipse(sc([(146, 96), (176, 126)]), fill=OCTO)                                                       # her, looking out of it
    for k in range(5):
        a = math.radians(-20 + k * 18)
        pts = spline([(156, 118), (168 + math.cos(a) * 12, 124 + math.sin(a) * 16), (174 + math.cos(a) * 28, 132 + math.sin(a) * 26)], 6)
        od.line(sc(pts), fill=OCTO, width=int(4 * S))
    od.polygon(sc(spline([(150, 96), (120, 70), (90, 64), (110, 80), (140, 100)], 6)), fill=(220, 210, 225, 255))   # a broad arm laid over the shell, silvery
    im.alpha_composite(outlined(o, 0.9))
    d = ImageDraw.Draw(im)
    for k in range(6): d.ellipse(sc([(100 + k * 8, 72 + k * 4), (103 + k * 8, 75 + k * 4)]), fill=(250, 240, 250, 255))
    eye(d, 158, 104, 3.6, iris=(200, 160, 40, 255))
    return im


def argo_top(rnd):
    im = new()
    sh = new(); sd = ImageDraw.Draw(sh)
    shell = spline([(112, 200), (80, 170), (72, 120), (84, 76), (112, 64), (140, 76), (152, 120), (144, 170), (112, 200)], 8)
    sd.polygon(sc(shell), fill=PAPER)
    im.alpha_composite(outlined(sh, 1.0))
    rib = new(); rd = ImageDraw.Draw(rib)
    for k in range(-5, 6):
        rd.line(sc([(112 + k * 2, 196), (112 + k * 8, 70)]), fill=PAPERD, width=int(1 * S))
    rd.line(sc([(112, 196), (112, 70)]), fill=(226, 220, 206, 255), width=int(4 * S))
    im.alpha_composite(clip_to(rib, shell))
    o = new(); od = ImageDraw.Draw(o)
    od.ellipse(sc([(96, 40), (128, 76)]), fill=OCTO)
    for k in range(6):
        a = math.radians(-150 + k * 24)
        od.line(sc(spline([(112, 50), (112 + math.cos(a) * 20, 46 + math.sin(a) * 16), (112 + math.cos(a) * 40, 40 + math.sin(a) * 26)], 6)), fill=OCTO, width=int(4 * S))
    im.alpha_composite(outlined(o, 0.9))
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, 112 + s * 8, 60, 3.0, iris=(200, 160, 40, 255))
    return im


# ---- the prism goby
def goby_side():
    im = new()
    spine = spline([(196, 110), (170, 108), (130, 110), (90, 114), (56, 116), (36, 116)], 8)
    top, bot, body = side_body(spine, [40, 44, 40, 30, 20, 12, 8])
    if sum(y for x, y in top) > sum(y for x, y in bot): top, bot = bot, top
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(40, 116), (14, 96), (10, 116), (14, 136), (40, 118)], 6)), fill=(232, 242, 252, 190))
    fd.polygon(sc(spline([(146, 92), (138, 70), (120, 72), (118, 94)], 6)), fill=(232, 242, 252, 190))     # two dorsals
    fd.polygon(sc(spline([(104, 96), (94, 76), (70, 82), (68, 104)], 6)), fill=(232, 242, 252, 190))
    fd.polygon(sc(spline([(150, 128), (150, 148), (132, 146), (136, 126)], 6)), fill=(232, 242, 252, 190))    # the pelvic sucker
    im.alpha_composite(outlined(fl, 0.6))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=(232, 242, 252, 215))
    rb = new(); rd = ImageDraw.Draw(rb)                                                                      # the light through it, split
    for k in range(7):
        rd.line(sc([(60 + k * 16, 140), (120 + k * 16, 80)]), fill=hue(k / 7.0, 150, 0.6, 1.0), width=int(9 * S))
    im.alpha_composite(clip_to(rb.filter(ImageFilter.GaussianBlur(2.5 * S)), body))
    g = new(); gd = ImageDraw.Draw(g); gd.line(sc(top), fill=(255, 255, 255, 230), width=int(3 * S))
    gd.line(sc(spline([(170, 112), (130, 114), (90, 116), (50, 116)], 6)), fill=(190, 200, 214, 200), width=int(1.4 * S))   # the backbone, showing
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 180, 96, 6, iris=(40, 120, 200, 255))
    od.arc(sc([(188, 108), (200, 120)]), 20, 120, fill=OL, width=int(1.2 * S))
    return out


def goby_top(rnd):
    im = top_fish(170, [34, 40, 36, 30, 22, 14, 8, 4], (232, 242, 252, 215), (210, 226, 244, 200),
                  [spline([(112 - 16, 80), (112 - 42, 94), (112 - 36, 108), (112 - 14, 96)], 6), spline([(112 + 16, 80), (112 + 42, 94), (112 + 36, 108), (112 + 14, 96)], 6), [(112, 190), (98, 210), (126, 210)]],
                  rnd, eyes=[(112 - 11, 44, 5), (112 + 11, 44, 5)], eyecol=(40, 120, 200, 255))
    rb = new(); rd = ImageDraw.Draw(rb)
    for k in range(7): rd.line(sc([(84, 60 + k * 18), (140, 40 + k * 18)]), fill=hue(k / 7.0, 120, 0.6, 1.0), width=int(8 * S))
    body = poly(*nosed([(112, 112 - 85 + t * 170 / 30) for t in range(31)], [34, 40, 36, 30, 22, 14, 8, 4], 0.1))
    im.alpha_composite(clip_to(rb.filter(ImageFilter.GaussianBlur(2.5 * S)), body))
    return im


r = random.Random(4700)
save_all('Fish_Pit_ChoirPipefish', pipe_side(), pipe_top(r))
save_all('Fish_Pit_Pelagothuria', cuke_side(), cuke_top(r))
save_all('Fish_Pit_Argonaut', argo_side(), argo_top(r))
save_all('Fish_Pit_PrismGoby', goby_side(), goby_top(r))
print('ok')
