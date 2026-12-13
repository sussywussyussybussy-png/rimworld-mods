# Redraws of two of the dullest pit creatures (they were a flat black blob and a black stick):
#   Fish_Pit_HushRay   the pressing dark's silent ray: an owl of the water, sooty velvet with ash-grey owl barring,
#                      a soft fringed rim on its wings (an owl's silent edge) and two pale forward eyes.
#   Fish_Pit_TongsEel  the drowned smithy's dobsonfly: iron-black, smoky net-veined wings folded over its back,
#                      and mandibles as long as tongs with tips that glow like iron fresh out of the forge.
#   FishAnimal/<def>_{east,north,south}.png  224x224   Cesspit/Fish/<def>.png  128x128
#   python art_redraw_hushtongs.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
W = 224
OL = (8, 8, 12, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, path, size):
    im.resize((size, size), Image.LANCZOS).save(path)


# ---------------------------------------------------------------- the hush ray (drawn top-down, head up)
def ray_outline(cx, cy, span, length, k):
    # a manta-ish disc: wide pointed wings, a soft rounded head, the wing tips swept back a little
    pts = []
    for i in range(181):
        a = math.radians(i * 2)
        x = math.sin(a)
        y = -math.cos(a)
        w = span * (0.5 + 0.5 * abs(x) ** 0.6)
        sweep = 0.18 * abs(x) ** 3
        px = cx + x * w * (1.0 + 0.12 * math.cos(2 * a))
        py = cy + y * length * (0.55 + 0.45 * (1 - abs(x))) + sweep * length * 1.2
        pts.append((px, py))
    return pts


def hush_top():
    im = Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))
    cx, cy = 112, 100
    span, length = 92, 64
    out = ray_outline(cx, cy, span, length, 0)
    # the tail first, under the body: a long whip with a soft fin near its root
    tail = [(cx, cy + 40)] + [(cx + 2.5 * math.sin(t * 3.2), cy + 40 + t * 74) for t in np.linspace(0.05, 1, 24)]
    d = ImageDraw.Draw(im)
    d.line(sc(tail), fill=OL, width=int(7 * S), joint='curve')
    d.line(sc(tail), fill=(40, 42, 50, 255), width=int(4 * S), joint='curve')
    d.line(sc(tail[2:10]), fill=(70, 72, 82, 255), width=int(1.4 * S), joint='curve')
    d.polygon(sc([(cx - 7, cy + 50), (cx, cy + 44), (cx + 7, cy + 50), (cx, cy + 62)]), fill=OL)
    d.polygon(sc([(cx - 5, cy + 50), (cx, cy + 46.5), (cx + 5, cy + 50), (cx, cy + 59)]), fill=(52, 54, 62, 255))
    # the fringed rim: many soft pale filaments round the wing edge (an owl's silent feather edge)
    fringe = Image.new('RGBA', im.size, (0, 0, 0, 0))
    fd = ImageDraw.Draw(fringe)
    for i in range(0, len(out) - 1):
        x, y = out[i]
        dx, dy = x - cx, y - cy
        L = math.hypot(dx, dy) or 1
        wingness = min(1.0, abs(dx) / span * 1.4)
        if wingness < 0.25: continue
        n = 1.8 + 3.2 * wingness
        fd.line(sc([(x - dx / L * 2, y - dy / L * 2), (x + dx / L * n, y + dy / L * n)]),
                fill=(150, 148, 156, int(110 + 90 * wingness)), width=int(1.1 * S))
    im.alpha_composite(fringe.filter(ImageFilter.GaussianBlur(S * 0.5)))
    d = ImageDraw.Draw(im)
    d.polygon(sc(out), fill=OL)
    inner = ray_outline(cx, cy, span - 2.2, length - 2.2, 0)
    d.polygon(sc(inner), fill=(30, 32, 40, 255))
    # owl barring: soft crescent bands that follow the wing, ash grey on soot, broken by a velvet noise
    body = Image.new('L', im.size, 0)
    ImageDraw.Draw(body).polygon(sc(inner), fill=255)
    yy, xx = np.mgrid[0:W * S, 0:W * S].astype(np.float32) / S
    r = np.hypot((xx - cx) / span, (yy - cy + 12) / length)
    ang = np.arctan2(xx - cx, -(yy - cy))
    rng = np.random.RandomState(7)
    nz = Image.fromarray((rng.rand(56, 56) * 255).astype(np.uint8)).resize((W * S, W * S), Image.BICUBIC)
    nz = np.asarray(nz, np.float32) / 255.0
    bars = 0.5 + 0.5 * np.sin(r * 34.0 + nz * 2.4 + np.abs(ang) * 1.1)
    bars = np.clip((bars - 0.55) * 3.0, 0, 1) * np.clip((r - 0.32) * 3.0, 0, 1)
    spots = np.clip((nz - 0.78) * 6.0, 0, 1) * np.clip(r * 2.0, 0, 1)
    tone = np.zeros((W * S, W * S, 4), np.float32)
    tone[..., 0] = 96; tone[..., 1] = 96; tone[..., 2] = 106
    tone[..., 3] = 150 * np.maximum(bars, spots * 0.8)
    m = np.asarray(body, np.float32) / 255.0
    tone[..., 3] *= m
    im.alpha_composite(Image.fromarray(tone.astype(np.uint8)).filter(ImageFilter.GaussianBlur(S * 0.6)))
    # a velvet sheen down the midline, darker head
    sheen = Image.new('RGBA', im.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(sheen)
    sd.ellipse(sc([(cx - 16, cy - 34), (cx + 16, cy + 36)]), fill=(84, 86, 98, 90))
    im.alpha_composite(sheen.filter(ImageFilter.GaussianBlur(S * 5)))
    d = ImageDraw.Draw(im)
    # cephalic lobes: two soft rolled flaps either side of the mouth
    for sgn in (-1, 1):
        lobe = [(cx + sgn * 8, cy - 52), (cx + sgn * 15, cy - 60), (cx + sgn * 13, cy - 49), (cx + sgn * 10, cy - 46)]
        d.polygon(sc(lobe), fill=OL)
        lobe2 = [(cx + sgn * 9, cy - 51.5), (cx + sgn * 13.5, cy - 57), (cx + sgn * 12, cy - 49.5), (cx + sgn * 10, cy - 47.5)]
        d.polygon(sc(lobe2), fill=(54, 56, 66, 255))
    # two pale forward eyes, owl-like, with a ring
    for sgn in (-1, 1):
        ex, ey = cx + sgn * 10, cy - 40
        d.ellipse(sc([(ex - 5.2, ey - 5.2), (ex + 5.2, ey + 5.2)]), fill=OL)
        d.ellipse(sc([(ex - 4.2, ey - 4.2), (ex + 4.2, ey + 4.2)]), fill=(206, 204, 186, 255))
        d.ellipse(sc([(ex - 3.0, ey - 3.0), (ex + 3.0, ey + 3.0)]), fill=(232, 228, 200, 255))
        d.ellipse(sc([(ex - 1.9, ey - 2.2), (ex + 1.9, ey + 2.2)]), fill=(10, 10, 14, 255))
        d.ellipse(sc([(ex - 1.6, ey - 2.6), (ex - 0.4, ey - 1.4)]), fill=(255, 255, 255, 230))
        # a pale facial disc arc round each eye
        d.arc(sc([(ex - 8, ey - 8), (ex + 8, ey + 8)]), 200 if sgn < 0 else -20, 340 if sgn < 0 else 160,
              fill=(120, 118, 128, 200), width=int(1.3 * S))
    # spiracles behind the eyes and a faint midline
    for sgn in (-1, 1):
        d.ellipse(sc([(cx + sgn * 9 - 2, cy - 28), (cx + sgn * 9 + 2, cy - 25)]), fill=(14, 14, 20, 255))
    d.line(sc([(cx, cy - 20), (cx, cy + 36)]), fill=(20, 22, 28, 160), width=int(1.2 * S))
    return im


# ---------------------------------------------------------------- the tongs dobsonfly
IRON, IRON2, IRON3 = (30, 30, 36, 255), (62, 62, 72, 255), (98, 98 , 110, 255)
HOT, HOTC = (255, 120, 40), (255, 220, 140)
WING, VEIN = (70, 74, 84, 150), (24, 24, 30, 220)


def hot_tip(im, at, r):
    g = Image.new('RGBA', im.size, (0, 0, 0, 0))
    gd = ImageDraw.Draw(g)
    x, y = at
    gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=HOT + (170,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * S * 0.5)))


def tong(d, root, mid, tip, w):
    d.line(sc([root, mid, tip]), fill=OL, width=int((w + 2.2) * S), joint='curve')
    d.line(sc([root, mid, tip]), fill=IRON2, width=int(w * S), joint='curve')
    # the hot end: the last third shades from iron to forge orange
    for k in range(6):
        t = 0.55 + k * 0.08
        x = mid[0] + (tip[0] - mid[0]) * t; y = mid[1] + (tip[1] - mid[1]) * t
        x2 = mid[0] + (tip[0] - mid[0]) * min(1, t + 0.1); y2 = mid[1] + (tip[1] - mid[1]) * min(1, t + 0.1)
        c = tuple(int(IRON2[i] + (HOT[i] - IRON2[i]) * (k / 5.0)) for i in range(3)) + (255,)
        d.line(sc([(x, y), (x2, y2)]), fill=c, width=int(w * S * (1 - k * 0.08)))
    d.ellipse(sc([(tip[0] - w * 0.35, tip[1] - w * 0.35), (tip[0] + w * 0.35, tip[1] + w * 0.35)]), fill=HOTC + (255,))


def leg(d, pts, w=1.6):
    d.line(sc(pts), fill=OL, width=int((w + 1.6) * S), joint='curve')
    d.line(sc(pts), fill=IRON2, width=int(w * S), joint='curve')
    # a little hooked foot
    x, y = pts[-1]
    d.line(sc([(x, y), (x + 1.8, y + 0.6)]), fill=OL, width=int(1.2 * S))


def segs(d, x0, x1, y, h0, h1, n):
    # abdomen: overlapping plates, each a rounded slab with a lighter top edge
    for i in range(n):
        t = i / (n - 1)
        xa = x0 + (x1 - x0) * i / n
        xb = x0 + (x1 - x0) * (i + 1.25) / n
        h = h0 + (h1 - h0) * t
        d.rounded_rectangle(sc([(xa, y - h), (xb, y + h)]), radius=int(h * S * 0.7), fill=OL)
        d.rounded_rectangle(sc([(xa + 0.9, y - h + 1.0), (xb - 0.9, y + h - 1.0)]), radius=int(h * S * 0.6), fill=IRON)
        d.line(sc([(xa + 2, y - h + 2.0), (xb - 2, y - h + 2.0)]), fill=IRON3, width=int(1.0 * S))


def wing_side(im, x0, x1, ytop, ybot):
    wl = Image.new('RGBA', im.size, (0, 0, 0, 0))
    wd = ImageDraw.Draw(wl)
    # a long rounded blade: the upper edge arched, the tip rounded, the lower edge nearly straight
    up = [(x0 + (x1 - x0) * t, ybot - (ybot - ytop) * math.sin(math.pi * (0.08 + 0.92 * t)) ** 0.3) for t in np.linspace(0, 1, 30)]
    poly = up + [(x1 - 6, ybot + 1), (x0 + 30, ybot + 1.5)]
    wd.polygon(sc(poly), fill=WING)
    # net veins: long veins along, short cross-veins between (the dobsonfly's net wing)
    longs = []
    for k in range(5):
        f = (k + 0.6) / 5.4
        a = (x0 + 6, ybot + (ytop - ybot) * f)
        b = (x1 - 4, ytop + 4 + (ybot - 2 - ytop - 4) * (1 - f) * 0.9)
        longs.append((a, b))
        wd.line(sc([a, b]), fill=VEIN, width=int(0.9 * S))
    for k in range(4):
        (a0, b0), (a1, b1) = longs[k], longs[k + 1]
        for j in range(16):
            t = (j + 0.5) / 16 + 0.02 * ((k * 7 + j) % 3)
            p = (a0[0] + (b0[0] - a0[0]) * t, a0[1] + (b0[1] - a0[1]) * t)
            q = (a1[0] + (b1[0] - a1[0]) * t, a1[1] + (b1[1] - a1[1]) * t)
            wd.line(sc([p, q]), fill=(30, 30, 38, 150), width=int(0.6 * S))
    # smoky spots, as on a real dobsonfly wing
    rng = random.Random(3)
    for k in range(14):
        x = rng.uniform(x0 + 14, x1 - 10); y = rng.uniform(ytop + 3, ybot - 3)
        wd.ellipse(sc([(x - 1.6, y - 1.1), (x + 1.6, y + 1.1)]), fill=(200, 200, 210, 70))
    wd.line(sc(poly + [poly[0]]), fill=OL, width=int(1.4 * S), joint='curve')
    im.alpha_composite(wl)


def tongs_side():
    im = Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    y = 116
    # far legs (darker) first
    for lx, k in ((96, 0), (112, 1), (128, 2)):
        pts = [(lx, y + 4), (lx - 6 + k * 4, y + 13), (lx - 10 + k * 7, y + 22)]
        d.line(sc(pts), fill=(20, 20, 24, 255), width=int(2.2 * S), joint='curve')
    segs(d, 116, 196, y + 1, 7.5, 4.0, 8)
    # thorax and the long square prothorax, then the flat head
    d.rounded_rectangle(sc([(92, y - 8), (122, y + 7)]), radius=5 * S, fill=OL)
    d.rounded_rectangle(sc([(93.5, y - 6.5), (120.5, y + 5.5)]), radius=4 * S, fill=IRON)
    d.rounded_rectangle(sc([(66, y - 7), (95, y + 6)]), radius=3 * S, fill=OL)
    d.rounded_rectangle(sc([(67.5, y - 5.5), (93.5, y + 4.5)]), radius=2 * S, fill=IRON2)
    d.line(sc([(70, y - 4), (91, y - 4)]), fill=IRON3, width=int(1.2 * S))
    d.ellipse(sc([(42, y - 9), (70, y + 7)]), fill=OL)
    d.ellipse(sc([(43.5, y - 7.5), (68.5, y + 5.5)]), fill=IRON)
    d.line(sc([(48, y - 5), (64, y - 6)]), fill=IRON3, width=int(1.1 * S))
    # eye and antennae
    d.ellipse(sc([(52, y - 6), (59, y)]), fill=OL)
    d.ellipse(sc([(53, y - 5), (58, y - 1)]), fill=(150, 60, 40, 255))
    d.ellipse(sc([(54, y - 4.5), (55.5, y - 3)]), fill=(255, 200, 160, 220))
    for k in range(2):
        pts = [(50, y - 7), (40 - k * 3, y - 24 - k * 3), (26 - k * 4, y - 34 - k * 6)]
        d.line(sc(pts), fill=OL, width=int(1.4 * S), joint='curve')
        for j in range(1, 9):
            t = j / 9.0
            if t < 0.5:
                x = pts[0][0] + (pts[1][0] - pts[0][0]) * t * 2; yy = pts[0][1] + (pts[1][1] - pts[0][1]) * t * 2
            else:
                x = pts[1][0] + (pts[2][0] - pts[1][0]) * (t - 0.5) * 2; yy = pts[1][1] + (pts[2][1] - pts[1][1]) * (t - 0.5) * 2
            d.ellipse(sc([(x - 0.7, yy - 0.7), (x + 0.7, yy + 0.7)]), fill=IRON3)
    # wings folded roof-like over the back
    wing_side(im, 84, 208, y - 20, y - 2)
    d = ImageDraw.Draw(im)
    # near legs
    for lx, k in ((88, 0), (106, 1), (124, 2)):
        pts = [(lx, y + 4), (lx - 9 + k * 6, y + 15), (lx - 14 + k * 11, y + 27)]
        leg(d, pts)
    # the tongs: two great mandibles, the far one behind, crossing at the tips
    hot_tip(im, (10, y + 6), 7)
    d = ImageDraw.Draw(im)
    tong(d, (46, y + 1), (27, y - 4), (9, y + 4), 3.2)
    tong(d, (46, y + 4), (27, y + 3), (10, y + 8), 3.6)
    return im


def tongs_top():
    im = Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx = 112
    # legs: three pairs spread wide
    for sgn in (-1, 1):
        for k, (y0, dy) in enumerate(((92, -10), (104, 2), (116, 16))):
            pts = [(cx + sgn * 6, y0), (cx + sgn * 22, y0 + dy * 0.6 - 6), (cx + sgn * 34, y0 + dy + 6)]
            leg(d, pts, 1.7)
    # abdomen under the wings shows only at the tip
    d.ellipse(sc([(cx - 8, 150), (cx + 8, 200)]), fill=OL)
    d.ellipse(sc([(cx - 6.5, 151.5), (cx + 6.5, 198.5)]), fill=IRON)
    # folded wings: two long overlapping blades down the back
    wl = Image.new('RGBA', im.size, (0, 0, 0, 0))
    wd = ImageDraw.Draw(wl)
    for sgn in (-1, 1):
        poly = [(cx, 96), (cx + sgn * 17, 106), (cx + sgn * 20, 160), (cx + sgn * 10, 204), (cx, 200)]
        wd.polygon(sc(poly), fill=WING)
        for k in range(4):
            f = (k + 0.7) / 4.5
            wd.line(sc([(cx + sgn * 2, 100 + 4 * f), (cx + sgn * (3 + 15 * f), 160), (cx + sgn * (2 + 7 * f), 200)]),
                    fill=VEIN, width=int(0.8 * S), joint='curve')
        for j in range(18):
            yy = 108 + j * 5.2
            half = 17 if yy < 160 else 17 - (yy - 160) * 0.22
            wd.line(sc([(cx + sgn * 3, yy), (cx + sgn * half, yy + 2)]), fill=(30, 30, 38, 140), width=int(0.6 * S))
        rng = random.Random(5 + sgn)
        for k in range(8):
            x = cx + sgn * rng.uniform(5, 15); yy = rng.uniform(112, 186)
            wd.ellipse(sc([(x - 1.4, yy - 1.0), (x + 1.4, yy + 1.0)]), fill=(200, 200, 210, 70))
        wd.line(sc(poly + [poly[0]]), fill=OL, width=int(1.4 * S), joint='curve')
    im.alpha_composite(wl)
    d = ImageDraw.Draw(im)
    # prothorax, a long square plate, then the flat broad head
    d.rounded_rectangle(sc([(cx - 9, 74), (cx + 9, 100)]), radius=3 * S, fill=OL)
    d.rounded_rectangle(sc([(cx - 7.5, 75.5), (cx + 7.5, 98.5)]), radius=2 * S, fill=IRON2)
    d.line(sc([(cx, 77), (cx, 97)]), fill=IRON, width=int(1.0 * S))
    d.rounded_rectangle(sc([(cx - 14, 54), (cx + 14, 76)]), radius=7 * S, fill=OL)
    d.rounded_rectangle(sc([(cx - 12.5, 55.5), (cx + 12.5, 74.5)]), radius=6 * S, fill=IRON)
    for sgn in (-1, 1):
        d.ellipse(sc([(cx + sgn * 12 - 3.5, 60), (cx + sgn * 12 + 3.5, 68)]), fill=OL)
        d.ellipse(sc([(cx + sgn * 12 - 2.5, 61), (cx + sgn * 12 + 2.5, 67)]), fill=(150, 60, 40, 255))
        d.line(sc([(cx + sgn * 5, 56), (cx + sgn * 16, 40), (cx + sgn * 30, 30)]), fill=OL, width=int(1.4 * S), joint='curve')
    # the tongs: long, crossing near the tips, hot at the ends
    hot_tip(im, (cx, 14), 7)
    d = ImageDraw.Draw(im)
    tong(d, (cx - 7, 56), (cx - 11, 32), (cx + 3, 14), 3.4)
    tong(d, (cx + 7, 56), (cx + 11, 32), (cx - 3, 14), 3.4)
    return im


def fit(im, pad=6):
    # crop to the drawing with a margin and re-centre it on a square canvas of the same size
    bb = im.getbbox()
    x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


h = fit(hush_top(), 4)
save(h, os.path.join(T, 'FishAnimal', 'Fish_Pit_HushRay_north.png'), 224)
save(h.transpose(Image.FLIP_TOP_BOTTOM), os.path.join(T, 'FishAnimal', 'Fish_Pit_HushRay_south.png'), 224)
he = h.rotate(-90, resample=Image.BICUBIC)
save(he, os.path.join(T, 'FishAnimal', 'Fish_Pit_HushRay_east.png'), 224)
save(he, os.path.join(T, 'Cesspit', 'Fish', 'Fish_Pit_HushRay.png'), 128)

e = fit(tongs_side(), 5)
n = fit(tongs_top(), 5)
save(e, os.path.join(T, 'FishAnimal', 'Fish_Pit_TongsEel_east.png'), 224)
save(n, os.path.join(T, 'FishAnimal', 'Fish_Pit_TongsEel_north.png'), 224)
save(n.transpose(Image.FLIP_TOP_BOTTOM), os.path.join(T, 'FishAnimal', 'Fish_Pit_TongsEel_south.png'), 224)
save(e, os.path.join(T, 'Cesspit', 'Fish', 'Fish_Pit_TongsEel.png'), 128)
