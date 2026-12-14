# Round 544 of the perfect cesspit: the amber trench's windows (PitPlacesG.cs, AmberLayout).
#   AmberWindow A/B/C        on the ledges against the trench wall: a face of the wall worn smooth to a window of
#                            amber, honey at the edge and cherry deep in, with a creature caught in it a very long time
#                            ago: an armoured fish (A), a sea scorpion (B), a coiled ammonite (C); bubbles held with it
#   AmberWindowWaking A/B/C  its night twin: the same window, but the thing inside has moved since the day, a ghost of
#                            where it was, its eye open and lit pale green, a crack of the same light round it
#   GreatInclusion           one in an empty cave: a boulder of clear amber the size of a cart, with a whole fish-lizard
#                            curled up in it, ribs and paddles and the long jaw, its eye
#   128x128 each, drawn at 4x and brought down.
#   python art_amberwindows544.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (28, 26, 24, 255)


def save(im, folder, name):
    d = os.path.join(ROOT, folder) if folder else ROOT
    os.makedirs(d, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(d, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blob(cx, cy, rx, ry, rnd, wob=0.12, n=40):
    ph = [rnd.uniform(0, 6.28) for _ in range(3)]
    return [(cx + math.cos(a) * rx * (1 + wob * math.sin(2 * a + ph[0]) + wob * 0.6 * math.sin(5 * a + ph[1])),
             cy + math.sin(a) * ry * (1 + wob * math.cos(3 * a + ph[2]))) for a in [i * 2 * math.pi / n for i in range(n)]]


def clip_to(layer, poly):
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(poly), fill=255)
    out = layer.copy(); out.putalpha(ImageChops.multiply(layer.split()[3], m)); return out


def shadow(im, poly, a=110):
    l = new(); ImageDraw.Draw(l).polygon(sc([(x + 3, y + 4) for (x, y) in poly]), fill=(30, 22, 12, a))
    im.alpha_composite(l.filter(ImageFilter.GaussianBlur(3 * S)))


HONEY, CHERRY, DEEP = (238, 170, 60), (176, 74, 24), (110, 40, 14)
STONE, STONED, STONEL = (120, 94, 64, 255), (78, 60, 40, 255), (160, 132, 96, 255)
GHOST = (170, 255, 190)


def amber_face(im, face, cx, cy, r, rnd):
    """The polished amber: honey at the rim, cherry deeper in, a soft glare, bubbles."""
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(18, 0, -1):
        t = k / 18.0
        c = lerp(DEEP, lerp(CHERRY, HONEY, t), min(1, t * 1.4)) + (255,)
        gd.ellipse(sc([(cx - r * t * 1.3, cy - r * t * 1.1), (cx + r * t * 1.3, cy + r * t * 1.1)]), fill=c)
    im.alpha_composite(clip_to(g, face))
    return g


def bubbles(d, rnd, cx, cy, r, n):
    for _ in range(n):
        x, y, rr = cx + rnd.uniform(-r, r), cy + rnd.uniform(-r * 0.8, r * 0.8), rnd.uniform(0.8, 2.0)
        d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), outline=(255, 230, 170, 200), width=lw(0.5))
        d.ellipse(sc([(x - rr * 0.4, y - rr * 0.6), (x, y - rr * 0.2)]), fill=(255, 245, 220, 220))


def creature(d, kind, cx, cy, s, col, eye=None):
    """The thing in the amber, as a dark shape: 0 an armoured fish, 1 a sea scorpion, 2 an ammonite."""
    if kind == 0:
        body = [(cx - 22 * s, cy), (cx - 12 * s, cy - 8 * s), (cx + 6 * s, cy - 10 * s), (cx + 20 * s, cy - 6 * s), (cx + 24 * s, cy), (cx + 20 * s, cy + 6 * s), (cx + 4 * s, cy + 8 * s), (cx - 12 * s, cy + 6 * s)]
        d.polygon(sc(body), fill=col)
        d.polygon(sc([(cx - 20 * s, cy), (cx - 32 * s, cy - 9 * s), (cx - 30 * s, cy), (cx - 32 * s, cy + 9 * s)]), fill=col)
        for k in range(3): d.line(sc([(cx + (8 - k * 7) * s, cy - 9 * s), (cx + (6 - k * 7) * s, cy + 7 * s)]), fill=lerp(col, (255, 200, 120, 255), 0.25), width=lw(0.9))
        ex, ey = cx + 16 * s, cy - 2 * s
    elif kind == 1:
        for k in range(7):
            x = cx + (14 - k * 5) * s; w = (8 - abs(k - 2) * 1.0) * s
            d.ellipse(sc([(x - 3 * s, cy - w), (x + 3 * s, cy + w)]), fill=col)
        d.line(sc([(cx - 20 * s, cy), (cx - 30 * s, cy - 2 * s)]), fill=col, width=lw(2.6 * s))
        d.polygon(sc([(cx - 30 * s, cy - 2 * s), (cx - 36 * s, cy - 6 * s), (cx - 35 * s, cy + 2 * s)]), fill=col)
        for sgn in (-1, 1):
            d.line(sc([(cx + 16 * s, cy + sgn * 4 * s), (cx + 26 * s, cy + sgn * 9 * s), (cx + 32 * s, cy + sgn * 5 * s)]), fill=col, width=lw(2.2 * s))
            for k in range(3): d.line(sc([(cx + (8 - k * 5) * s, cy + sgn * 6 * s), (cx + (6 - k * 5) * s, cy + sgn * 12 * s)]), fill=col, width=lw(1.2 * s))
        ex, ey = cx + 17 * s, cy - 2 * s
    else:
        pts = []
        for i in range(120):
            a = i / 120.0 * 2.6 * 2 * math.pi
            r = 2 * s + a * 2.3 * s
            pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
        d.line(sc(pts), fill=col, width=lw(4.4 * s))
        for i in range(10, 120, 6):
            a = i / 120.0 * 2.6 * 2 * math.pi; r = 2 * s + a * 2.3 * s
            d.line(sc([(cx + math.cos(a) * (r - 2 * s), cy + math.sin(a) * (r - 2 * s)), (cx + math.cos(a) * (r + 2 * s), cy + math.sin(a) * (r + 2 * s))]), fill=lerp(col, (255, 200, 120, 255), 0.3), width=lw(0.7))
        a = 2.6 * 2 * math.pi; r = 2 * s + a * 2.3 * s
        ex, ey = cx + math.cos(a) * r, cy + math.sin(a) * r
        for k in range(5): d.line(sc([(ex, ey), (ex + (6 + k) * s, ey + (k - 2) * 2.4 * s)]), fill=col, width=lw(1.0))
    return ex, ey


def window(seed, kind, waking):
    rnd = random.Random(seed)
    im = new()
    slab = blob(64, 66, 46, 44, rnd, 0.1)
    shadow(im, slab)
    d = ImageDraw.Draw(im)
    d.polygon(sc(slab), fill=STONE, outline=OL)
    for _ in range(14):                                                   # the rough wall round it, chipped
        x, y = 64 + rnd.uniform(-40, 40), 66 + rnd.uniform(-38, 38)
        d.line(sc([(x, y), (x + rnd.uniform(-6, 6), y + rnd.uniform(-4, 4))]), fill=STONED, width=lw(1.0))
    face = blob(64, 64, 32, 28, rnd, 0.08)
    amber_face(im, face, 64, 64, 30, rnd)
    lay = new(); ld = ImageDraw.Draw(lay)
    col = (66, 26, 10, 230)
    if waking:
        creature(ld, kind, 64, 66, 0.82 if kind < 2 else 0.66, (66, 26, 10, 90))                   # where it was this morning, a ghost in the amber
        ex, ey = creature(ld, kind, 60, 60, 0.82 if kind < 2 else 0.66, col)
    else:
        ex, ey = creature(ld, kind, 64, 66, 0.82 if kind < 2 else 0.66, col)
    bubbles(ld, rnd, 64, 64, 22, 7)
    im.alpha_composite(clip_to(lay, face))
    if waking:
        gl = new(); gd = ImageDraw.Draw(gl)
        gd.ellipse(sc([(ex - 7, ey - 7), (ex + 7, ey + 7)]), fill=GHOST + (160,))
        crack = [(64 + 30 * math.cos(a) * rnd.uniform(0.95, 1.05), 64 + 26 * math.sin(a) * rnd.uniform(0.95, 1.05)) for a in [i * 0.4 for i in range(17)]]
        gd.line(sc(crack), fill=GHOST + (150,), width=lw(2.6))
        im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(2.4 * S)))
        d = ImageDraw.Draw(im)
        d.line(sc(crack), fill=(220, 255, 230, 220), width=lw(0.8))
        d.ellipse(sc([(ex - 1.8, ey - 1.8), (ex + 1.8, ey + 1.8)]), fill=(230, 255, 230, 255))
        d.ellipse(sc([(ex - 0.6, ey - 1.4), (ex + 0.6, ey + 1.4)]), fill=(20, 40, 20, 255))
    d = ImageDraw.Draw(im)
    d.polygon(sc(face), outline=OL)
    d.line(sc([(44, 48), (52, 42), (62, 40)]), fill=(255, 240, 200, 200), width=lw(1.6))    # the glare on the polish
    return im


def great():
    rnd = random.Random(5449)
    im = new()
    rock = [(14, 78), (20, 44), (40, 22), (72, 16), (102, 28), (116, 56), (112, 88), (90, 108), (54, 112), (26, 102)]
    shadow(im, rock, 130)
    d = ImageDraw.Draw(im)
    d.polygon(sc(rock), fill=lerp(CHERRY, HONEY, 0.4) + (255,), outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(20, 0, -1):
        t = k / 20.0
        gd.ellipse(sc([(64 - 56 * t, 64 - 50 * t), (64 + 56 * t, 64 + 50 * t)]), fill=lerp(DEEP, lerp(CHERRY, HONEY, t), min(1, t * 1.3)) + (255,))
    im.alpha_composite(clip_to(g, rock))
    # facets: lighter planes where it broke from the wall
    for f in ([(20, 44), (40, 22), (52, 40), (30, 56)], [(72, 16), (102, 28), (86, 40)], [(90, 108), (54, 112), (66, 96)]):
        l = new(); ImageDraw.Draw(l).polygon(sc(f), fill=(255, 220, 150, 70)); im.alpha_composite(l)
    # the fish-lizard curled inside: a C of body round the middle, the long toothed jaw, the great ringed eye, ribs,
    # paddles and the crescent of the tail
    lay = new(); ld = ImageDraw.Draw(lay)
    bone = (96, 38, 14, 240)
    cxx, cyy, R = 64, 66, 30
    angs = [math.radians(210 - i * 6.5) for i in range(41)]                # head at the left, round over the top, tail low right
    spine = [(cxx + math.cos(a) * R, cyy - math.sin(a) * R) for a in angs]
    prof = [6 + 7 * math.sin(math.pi * min(1, i / 28.0)) if i < 30 else max(1.5, 6 - (i - 30) * 0.5) for i in range(41)]
    top, bot = [], []
    for i, (x, y) in enumerate(spine):
        a = angs[i]
        nx, ny = math.cos(a), -math.sin(a)
        top.append((x + nx * prof[i], y + ny * prof[i])); bot.append((x - nx * prof[i], y - ny * prof[i]))
    ld.polygon(sc(top + bot[::-1]), fill=(110, 44, 16, 120))
    ld.line(sc(spine), fill=bone, width=lw(2.0))
    for i in range(4, 30, 2):
        x, y = spine[i]; a = angs[i]
        L = prof[i] * 0.9
        ld.line(sc([(x + math.cos(a) * L, y - math.sin(a) * L), (x - math.cos(a) * L, y + math.sin(a) * L)]), fill=bone, width=lw(1.0))
    for i in range(30, 41, 2):
        x, y = spine[i]
        ld.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=bone)
    hx, hy = spine[0]; ha = angs[0]
    fx, fy = math.cos(ha + math.pi / 2), -math.sin(ha + math.pi / 2)        # forward, along the curl's start
    jaw_tip = (hx - fx * 34, hy - fy * 34)
    ld.polygon(sc([(hx + 6, hy - 4), jaw_tip, (hx + 2, hy + 6)]), fill=bone)
    for k in range(8):                                                     # teeth along the jaw
        t = 0.2 + k * 0.09
        x, y = hx + (jaw_tip[0] - hx) * t, hy + (jaw_tip[1] - hy) * t
        ld.line(sc([(x, y + 1), (x + 1, y + 3.4)]), fill=(250, 220, 170, 230), width=lw(0.7))
    ex, ey = hx + 1, hy - 2
    ld.ellipse(sc([(ex - 6, ey - 6), (ex + 6, ey + 6)]), outline=bone, width=lw(1.8))      # the great eye's ring of bone
    for k in range(10):
        a = k * 2 * math.pi / 10
        ld.line(sc([(ex + math.cos(a) * 3.6, ey + math.sin(a) * 3.6), (ex + math.cos(a) * 6, ey + math.sin(a) * 6)]), fill=bone, width=lw(0.8))
    for (i, s2) in ((7, 1), (24, 1)):                                      # the paddles
        x, y = spine[i]; a = angs[i]
        px, py = x - math.cos(a) * (prof[i] + 9), y + math.sin(a) * (prof[i] + 9)
        ld.polygon(sc([(x - math.cos(a) * prof[i] * 0.6, y + math.sin(a) * prof[i] * 0.6), (px + 3, py - 2), (px - 2, py + 3)]), fill=bone)
    tx, ty = spine[-1]
    ld.polygon(sc([(tx, ty), (tx + 4, ty - 14), (tx + 2, ty - 2), (tx + 12, ty + 8), (tx, ty + 2)]), fill=bone)    # the tail's crescent
    for _ in range(12):
        x, y, rr = 64 + rnd.uniform(-40, 40), 64 + rnd.uniform(-36, 36), rnd.uniform(1, 2.6)
        ld.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), outline=(255, 230, 170, 200), width=lw(0.5))
    im.alpha_composite(clip_to(lay, rock))
    d = ImageDraw.Draw(im)
    d.polygon(sc(rock), outline=OL)
    d.line(sc([(30, 40), (44, 28), (60, 24)]), fill=(255, 245, 210, 210), width=lw(2.0))
    return im


for n, (sd, kind) in zip('ABC', ((5441, 0), (5442, 1), (5443, 2))):
    save(window(sd, kind, False), 'AmberWindow', 'AmberWindow' + n)
    save(window(sd, kind, True), 'AmberWindowWaking', 'AmberWindowWaking' + n)
save(great(), '', 'GreatInclusion')
print('ok')
