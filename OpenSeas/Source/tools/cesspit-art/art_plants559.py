# Plants round 559 (14 Dec): three more cesspit plants, each its biome's own instead of the plant it shared: sea grapes
# (the reef, was snow anemone), aurora veil (the aurora shelf, was deep lantern) and railing ivy (the drowned city, was
# bell kelp); three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants559.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter

# ---------------- sea grapes: green runners along the sand, upright sprigs off them hung all over with little glassy beads
GR, GRD, GRL = (96, 186, 92, 255), (48, 120, 56, 255), (196, 244, 170, 255)


def sprig(d, rnd, base, h, lean):
    x, y = base
    st = spline([base, (x + lean * 0.4 + rnd.uniform(-3, 3), y - h * 0.5), (x + lean, y - h)], 8)
    d.line(sc(st), fill=OL, width=int(4.2 * S))
    d.line(sc(st), fill=GRD, width=int(2.6 * S))
    for i in range(2, len(st)):                                           # beads up it on alternate sides, each on a tiny stalk
        p = st[i]
        t = i / float(len(st))
        r = 4.8 - 2.0 * t
        s = 1 if i % 2 else -1
        q = (p[0] + s * (r + 1.2), p[1] - 1.0)
        d.line(sc([p, q]), fill=GRD, width=max(1, int(1.2 * S)))
        d.ellipse(sc([(q[0] - r, q[1] - r), (q[0] + r, q[1] + r)]), fill=GR, outline=OL)
        d.ellipse(sc([(q[0] - r * 0.55, q[1] - r * 0.65), (q[0] - r * 0.05, q[1] - r * 0.15)]), fill=GRL)
    tx, ty = st[-1]
    d.ellipse(sc([(tx - 3, ty - 3), (tx + 3, ty + 3)]), fill=GR, outline=OL)


def seagrapes(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (34, 212, 222, 246))
    d = ImageDraw.Draw(im)
    for k in range(16):                                                   # coral sand
        x, y = 128 + rnd.uniform(-80, 80), 230 + rnd.uniform(-4, 8)
        d.ellipse(sc([(x - 2.6, y - 1.4), (x + 2.6, y + 1.4)]), fill=rnd.choice([(240, 226, 196, 255), (250, 200, 190, 255)]))
    run = spline([(40, 232), (90, 226), (140, 234), (190, 224), (222, 230)], 10)     # the runner along the sand
    d.line(sc(run), fill=OL, width=int(5.4 * S))
    d.line(sc(run), fill=GRD, width=int(3.6 * S))
    n = rnd.randint(6, 9)
    for k in range(n):
        p = run[int((k + 0.5) / n * (len(run) - 1))]
        h = rnd.uniform(44, 92) * (1 - abs(p[0] - 128) / 260)
        sprig(d, rnd, (p[0], p[1] - 1), h, rnd.uniform(-14, 14))
    bubbles(d, rnd, 3, (60, 30, 196, 120))
    return im


def seagrapes_harvest():
    rnd = random.Random(5591)
    im = new(128)
    shadow(im, (14, 86, 116, 114), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(4):                                                    # sprigs cut off the runner, laid in a little heap
        sprig(d, rnd, (34 + k * 18, 104 - (k % 2) * 4), rnd.uniform(56, 70), rnd.uniform(-16, 16))
    return im


# ---------------- aurora veil: tall thin translucent ribbons that hang up off the floor and shift green to violet
def veil(im, rnd, x, base_y, h, cols):
    lay = new(256); ld = ImageDraw.Draw(lay)
    w0 = rnd.uniform(8, 13)
    sway = rnd.uniform(-30, 30)
    pts_l, pts_r = [], []
    for i in range(25):
        t = i / 24.0
        cx = x + sway * t * t + math.sin(t * 7 + x) * 5 * t
        cy = base_y - h * t
        w = w0 * (0.4 + 0.8 * math.sin(math.pi * min(1.0, t * 1.1))) * (1 - 0.6 * t)
        pts_l.append((cx - w, cy)); pts_r.append((cx + w, cy))
    shape = pts_l + pts_r[::-1]
    ld.polygon(sc(shape), fill=(255, 255, 255, 255))
    grad = new(256); gd = ImageDraw.Draw(grad)
    for i in range(24):                                                   # green at the foot, through teal, to violet at the top
        t = i / 23.0
        c = cols[0] if t < 0.5 else cols[1]
        k = (t * 2) if t < 0.5 else (t - 0.5) * 2
        a, b = (cols[0], cols[1]) if t < 0.5 else (cols[1], cols[2])
        col = tuple(int(a[j] + (b[j] - a[j]) * k) for j in range(3)) + (170,)
        y0 = base_y - h * t; y1 = base_y - h * (t + 1 / 23.0)
        gd.rectangle(sc([(x - 80, y1), (x + 80, y0 + 1)]), fill=col)
    grad.putalpha(Image.eval(lay.split()[3], lambda v: v * 170 // 255))
    im.alpha_composite(grad.filter(ImageFilter.GaussianBlur(0.6 * S)))
    d = ImageDraw.Draw(im)
    d.line(sc(pts_l), fill=(230, 255, 240, 200), width=max(1, int(1 * S)))
    d.line(sc(pts_r), fill=(120, 90, 170, 200), width=max(1, int(1 * S)))
    for i in range(3, 24, 4):                                             # the folds across it
        d.line(sc([pts_l[i], pts_r[i]]), fill=(255, 255, 255, 90), width=max(1, int(0.8 * S)))
    g = new(256); ImageDraw.Draw(g).line(sc([((pts_l[i][0] + pts_r[i][0]) / 2, pts_l[i][1]) for i in range(25)]), fill=cols[1][:3] + (110,), width=int(8 * S))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(6 * S)))


def auroraveil(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (50, 218, 206, 246))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(96, 222), (160, 240)]), fill=(70, 80, 96, 255), outline=OL)       # the holdfast, a dark knot on the rock
    n = rnd.randint(4, 6)
    for k in range(n):
        x = 128 + (k - (n - 1) / 2) * 12 + rnd.uniform(-3, 3)
        veil(im, rnd, x, 230, rnd.uniform(130, 200), [(90, 240, 140), (80, 210, 220), (170, 110, 240)])
    d = ImageDraw.Draw(im)
    for k in range(10):                                                   # motes of light drifting off it
        x, y = rnd.uniform(60, 196), rnd.uniform(20, 160)
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(220, 255, 230, 200))
    return im


def auroraveil_harvest():
    rnd = random.Random(5592)
    im = new(128)
    shadow(im, (12, 86, 116, 114), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(4):                                                    # long ribbons cut and laid across in waves, still faintly lit
        col = [(110, 230, 150, 210), (90, 210, 220, 210), (150, 120, 240, 210), (120, 220, 190, 210)][k]
        top = [(14 + i * 5, 54 + k * 12 + math.sin(i * 0.6 + k) * 5) for i in range(21)]
        bot = [(x, y + 9 - abs(i - 10) * 0.3) for i, (x, y) in enumerate(top)]
        d.polygon(sc(top + bot[::-1]), fill=col, outline=OL)
        d.line(sc(top), fill=(240, 255, 245, 200), width=max(1, int(0.9 * S)))
    g = new(128); ImageDraw.Draw(g).ellipse(sc([(20, 40), (108, 100)]), fill=(150, 240, 200, 70))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(8 * S)))
    return im


# ---------------- railing ivy: a length of old iron railing gone to rust, and a sea weed like ivy climbing all over it
IRON, IROND, RUST = (70, 66, 64, 255), (40, 36, 34, 255), (170, 90, 50, 255)
IVY, IVYD, IVYL = (64, 120, 70, 255), (34, 76, 44, 255), (130, 180, 110, 255)


def ivyleaf(d, p, r, ang, col):
    pts = []
    for i in range(10):                                                   # a rounded three-lobed leaf
        a = ang + i / 10.0 * 2 * math.pi
        k = 1.0 + 0.28 * math.cos(3 * (a - ang))
        pts.append((p[0] + math.cos(a) * r * k, p[1] + math.sin(a) * r * k))
    d.polygon(sc(pts), fill=col, outline=OL)
    d.line(sc([p, (p[0] + math.cos(ang) * r, p[1] + math.sin(ang) * r)]), fill=IVYD, width=max(1, int(0.6 * S)))


def railingivy(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (30, 214, 226, 248))
    d = ImageDraw.Draw(im)
    # the railing: two rails and the uprights with spear tops, one leaning, rust running down them
    tilt = rnd.uniform(-6, 6)
    for k in range(6):
        x = 46 + k * 33
        lean = (k == rnd.randint(1, 4)) * rnd.uniform(-10, 10)
        top = (x + lean + tilt * 0.3, 74 + rnd.uniform(-4, 4))
        d.line(sc([(x, 236), top]), fill=OL, width=int(7 * S))
        d.line(sc([(x, 236), top]), fill=IRON, width=int(5 * S))
        d.polygon(sc([(top[0] - 6, top[1] + 2), (top[0], top[1] - 14), (top[0] + 6, top[1] + 2)]), fill=IRON, outline=OL)
        d.line(sc([(top[0] + 1, top[1] + 8), (x + 1, 200)]), fill=RUST, width=max(1, int(1.4 * S)))
    for y in (100, 214):
        d.line(sc([(38, y + tilt), (218, y - tilt)]), fill=OL, width=int(7 * S))
        d.line(sc([(38, y + tilt), (218, y - tilt)]), fill=IRON, width=int(5 * S))
        d.line(sc([(38, y + tilt - 1.6), (218, y - tilt - 1.6)]), fill=(110, 104, 100, 255), width=max(1, int(1 * S)))
    for _ in range(14):                                                   # flakes of rust
        x, y = rnd.uniform(40, 216), rnd.uniform(90, 230)
        d.ellipse(sc([(x - 2, y - 1.4), (x + 2, y + 1.4)]), fill=RUST)
    # the ivy: stems winding up the uprights and along the rails, round leaves all along them
    for k in range(rnd.randint(3, 4)):
        x0 = 46 + rnd.randint(0, 5) * 33
        pts = [(x0 + rnd.uniform(-10, 10), 236)]
        for j in range(6):
            pts.append((pts[-1][0] + rnd.uniform(-24, 24), pts[-1][1] - rnd.uniform(18, 30)))
        st = spline(pts, 8)
        d.line(sc(st), fill=OL, width=int(4 * S))
        d.line(sc(st), fill=(96, 84, 50, 255), width=int(2.4 * S))
        for i in range(2, len(st), 3):
            p = st[i]
            s = 1 if (i // 3) % 2 else -1
            ivyleaf(d, (p[0] + s * 7, p[1] - 2), rnd.uniform(6, 9), -math.pi / 2 + s * 0.9 + rnd.uniform(-0.3, 0.3), rnd.choice([IVY, IVY, IVYL, (80, 140, 80, 255)]))
    bubbles(d, rnd, 3, (60, 20, 196, 90))
    return im


def railingivy_harvest():
    rnd = random.Random(5593)
    im = new(128)
    shadow(im, (14, 86, 116, 114), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(3):                                                    # a few long runners pulled off the railing, coiled
        pts = [(20 + k * 6, 96 - k * 6)]
        for j in range(6): pts.append((pts[-1][0] + 14, pts[-1][1] - 6 + rnd.uniform(-6, 6)))
        st = spline(pts, 6)
        d.line(sc(st), fill=OL, width=int(3.6 * S))
        d.line(sc(st), fill=(96, 84, 50, 255), width=int(2.2 * S))
        for i in range(2, len(st), 3):
            p = st[i]; s = 1 if (i // 3) % 2 else -1
            ivyleaf(d, (p[0], p[1] + s * 6), rnd.uniform(5, 7), math.pi / 2 * s + rnd.uniform(-0.4, 0.4), rnd.choice([IVY, IVYL]))
    return im


for i, L in enumerate('ABC'):
    save_plant(seagrapes(5594 + i), 'SeaGrapes', L)
    save_plant(auroraveil(5597 + i), 'AuroraVeil', L)
    save_plant(railingivy(5600 + i), 'RailingIvy', L)
save_harvest(seagrapes_harvest(), 'SeaGrapes')
save_harvest(auroraveil_harvest(), 'AuroraVeil')
save_harvest(railingivy_harvest(), 'RailingIvy')
print('ok')
