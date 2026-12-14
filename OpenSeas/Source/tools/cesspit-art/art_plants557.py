# Plants round 557 (14 Dec): three more cesspit plants, each its biome's own instead of the plant it shared: marrow
# plume (the whale fall, was choir lily), candle rush (the sponge cathedral, was glass kelp) and gumroot (the maw, was
# smoke fern); three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants557.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter

BONE, BONED = (232, 224, 204, 255), (190, 178, 150, 255)


# ---------------- marrow plume: red feathery plumes on pale stalks, growing in tufts out of an old whalebone
def plume(d, rnd, base, L, ang, col):
    x, y = base
    tip = (x + math.cos(ang) * L, y + math.sin(ang) * L)
    st = spline([base, (x + math.cos(ang) * L * 0.5 + rnd.uniform(-4, 4), y + math.sin(ang) * L * 0.5), tip], 8)
    d.line(sc(st), fill=OL, width=int(4.6 * S))
    d.line(sc(st), fill=(244, 236, 226, 255), width=int(3 * S))
    hx, hy = st[int(len(st) * 0.55)]
    for k in range(16):                                                   # the plume: fine red filaments fanned up from the top half
        t = k / 15.0
        px, py = hx + (tip[0] - hx) * t, hy + (tip[1] - hy) * t
        for s in (-1, 1):
            a = ang + s * (0.9 - 0.4 * t)
            l = 16 * math.sin(math.pi * (0.15 + 0.85 * t)) + 4
            q = (px + math.cos(a) * l, py + math.sin(a) * l)
            d.line(sc([(px, py), q]), fill=OL, width=int(2.6 * S))
            d.line(sc([(px, py), q]), fill=col, width=int(1.4 * S))
    d.ellipse(sc([(tip[0] - 3, tip[1] - 3), (tip[0] + 3, tip[1] + 3)]), fill=col, outline=OL)


def whalebone(d, x0, y0, x1, y1, w):
    """A length of old whalebone lying on the floor: a pale shaft with knobbed ends, pitted."""
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int((w + 2) * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=BONE, width=int(w * S))
    for (x, y) in ((x0, y0), (x1, y1)):
        d.ellipse(sc([(x - w * 0.9, y - w * 0.7), (x + w * 0.9, y + w * 0.7)]), fill=BONE, outline=OL)
    d.line(sc([(x0 + 4, y0 - w * 0.25), (x1 - 4, y1 - w * 0.25)]), fill=(250, 246, 236, 255), width=max(1, int(w * 0.2 * S)))


def marrowplume(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (40, 214, 216, 248))
    d = ImageDraw.Draw(im)
    whalebone(d, 56, 226, 200, 214, 18)
    for k in range(24):                                                   # the pits in the bone, where the roots go in
        x = rnd.uniform(64, 194); y = 226 + (214 - 226) * (x - 56) / 144 + rnd.uniform(-5, 5)
        d.ellipse(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 1.2)]), fill=BONED)
    n = rnd.randint(7, 10)
    for k in range(n):
        x = 72 + k * (116 / max(1, n - 1)) + rnd.uniform(-5, 5)
        y = 226 + (214 - 226) * (x - 56) / 144 - 6
        L = rnd.uniform(70, 130) * (1 - abs(x - 128) / 200)
        col = rnd.choice([(214, 40, 60, 255), (236, 70, 80, 255), (196, 30, 70, 255)])
        plume(d, rnd, (x, y), L, -math.pi / 2 + (x - 128) / 260 + rnd.uniform(-0.08, 0.08), col)
    # little green-white mats of bacteria on the bone between them
    for k in range(5):
        x = rnd.uniform(70, 190); y = 226 + (214 - 226) * (x - 56) / 144
        d.ellipse(sc([(x - 6, y - 3), (x + 6, y + 3)]), fill=(214, 232, 200, 200))
    bubbles(d, rnd, 3, (60, 20, 196, 110))
    return im


def marrowplume_harvest():
    rnd = random.Random(5571)
    im = new(128)
    shadow(im, (12, 86, 116, 114), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(5):                                                    # a bundle of plumes cut off at the bone, laid together
        plume(d, rnd, (20 + k * 4, 96 - k * 3), 86, -0.35 + k * 0.05, (214 + k * 4, 40 + k * 8, 66, 255))
    d.line(sc([(30, 84), (40, 98)]), fill=OL, width=int(4.4 * S))           # a twist of kelp round them
    d.line(sc([(30, 84), (40, 98)]), fill=(90, 120, 60, 255), width=int(2.8 * S))
    return im


# ---------------- candle rush: tall pale rushes in a row, each topped with a soft golden glow like a candle flame
def candle(im, d, rnd, x, base_y, h):
    top = base_y - h
    st = spline([(x, base_y), (x + rnd.uniform(-3, 3), base_y - h * 0.5), (x + rnd.uniform(-2, 2), top)], 8)
    d.line(sc(st), fill=OL, width=int(6.2 * S))
    d.line(sc(st), fill=(222, 214, 176, 255), width=int(4.4 * S))
    d.line(sc([(p[0] - 1, p[1]) for p in st]), fill=(246, 240, 214, 255), width=max(1, int(1.2 * S)))
    tx, ty = st[-1]
    d.ellipse(sc([(tx - 4.4, ty - 18), (tx + 4.4, ty + 2)]), fill=(150, 104, 60, 255), outline=OL)       # the brown seed head, like a wick
    g = new(256); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(tx - 14, ty - 40), (tx + 14, ty - 6)]), fill=(255, 210, 110, 150))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(6 * S)))
    d = ImageDraw.Draw(im)
    fl = [(tx, ty - 34), (tx + 6, ty - 22), (tx + 4, ty - 15), (tx, ty - 13), (tx - 4, ty - 15), (tx - 6, ty - 22)]
    d.polygon(sc(spline(fl + [fl[0]], 6)), fill=(255, 220, 120, 235), outline=(220, 150, 60, 255))
    d.polygon(sc([(tx, ty - 28), (tx + 2.4, ty - 20), (tx, ty - 16), (tx - 2.4, ty - 20)]), fill=(255, 248, 210, 255))
    for k in range(rnd.randint(1, 2)):                                    # a thin leaf off the stem
        p = st[rnd.randint(2, 4)]
        s = rnd.choice((-1, 1))
        lf = spline([p, (p[0] + s * 12, p[1] - 22), (p[0] + s * 18, p[1] - 50)], 8)
        d.line(sc(lf), fill=OL, width=int(3.6 * S))
        d.line(sc(lf), fill=(196, 196, 140, 255), width=int(2.2 * S))
    return d


def candlerush(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (40, 220, 216, 248))
    d = ImageDraw.Draw(im)
    for k in range(14):                                                   # pale sand round its foot
        x, y = 128 + rnd.uniform(-70, 70), 232 + rnd.uniform(-3, 6)
        d.ellipse(sc([(x - 3, y - 1.4), (x + 3, y + 1.4)]), fill=(232, 216, 160, 255))
    n = rnd.randint(4, 6)
    xs = sorted(128 + (k - (n - 1) / 2) * 22 + rnd.uniform(-4, 4) for k in range(n))
    for i, x in enumerate(xs):
        h = rnd.uniform(110, 170) * (1 - abs(x - 128) / 260)
        d = candle(im, d, rnd, x, 232 - (i % 2) * 4, h)
    return im


def candlerush_harvest():
    rnd = random.Random(5572)
    im = new(128)
    shadow(im, (14, 88, 114, 112), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(6):                                                    # a bundle of rush hearts, peeled white, tied
        x0, y0 = 18 + k * 2, 92 - k * 7
        x1, y1 = 108 + k * 2, 70 - k * 7
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(7.4 * S))
        d.line(sc([(x0, y0), (x1, y1)]), fill=(244, 238, 214, 255), width=int(5.6 * S))
        d.line(sc([(x0, y0 - 1.4), (x1, y1 - 1.4)]), fill=(255, 252, 240, 255), width=max(1, int(1.4 * S)))
        d.ellipse(sc([(x0 - 3, y0 - 3), (x0 + 3, y0 + 3)]), fill=(200, 210, 150, 255), outline=OL)
    d.line(sc([(58, 70), (62, 96)]), fill=OL, width=int(4.4 * S))
    d.line(sc([(58, 70), (62, 96)]), fill=(150, 104, 60, 255), width=int(2.8 * S))
    return im


# ---------------- gumroot: fat pink tubers half-sunk in the maw's floor like gums, white tooth-like shoots through them
GUM, GUMD, GUML = (214, 110, 120, 255), (160, 70, 86, 255), (240, 160, 168, 255)


def tooth(d, x, y, h, w, lean):
    pts = [(x - w, y), (x - w * 0.8 + lean * 0.3, y - h * 0.7), (x + lean, y - h), (x + w * 0.8 + lean * 0.3, y - h * 0.7), (x + w, y)]
    d.polygon(sc(spline(pts, 5)), fill=(246, 242, 228, 255), outline=OL)
    d.line(sc([(x - w * 0.3, y - 2), (x - w * 0.2 + lean * 0.5, y - h * 0.75)]), fill=(255, 255, 250, 255), width=max(1, int(w * 0.3 * S)))


def gumroot(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (44, 206, 212, 246))
    d = ImageDraw.Draw(im)
    n = rnd.randint(3, 4)
    for k in range(n):
        cx = 128 + (k - (n - 1) / 2) * 40 + rnd.uniform(-6, 6)
        cy = 214 + rnd.uniform(-4, 4)
        rx, ry = rnd.uniform(24, 32), rnd.uniform(16, 22)
        d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=GUM, outline=OL, width=int(1.2 * S))
        d.chord(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), 20, 160, fill=GUMD)
        d.arc(sc([(cx - rx * 0.7, cy - ry * 0.8), (cx + rx * 0.2, cy)]), 190, 260, fill=GUML, width=int(2.4 * S))
        for j in range(rnd.randint(2, 4)):                                # the tooth-white shoots coming up through it
            x = cx + rnd.uniform(-rx * 0.6, rx * 0.6)
            tooth(d, x, cy - ry * 0.55, rnd.uniform(22, 60), rnd.uniform(4, 7), rnd.uniform(-8, 8))
        for j in range(4):                                                # little pits in the gum
            x, y = cx + rnd.uniform(-rx * 0.6, rx * 0.6), cy + rnd.uniform(-ry * 0.3, ry * 0.4)
            d.ellipse(sc([(x - 1.4, y - 1), (x + 1.4, y + 1)]), fill=GUMD)
    bubbles(d, rnd, 3, (60, 60, 196, 140))
    return im


def gumroot_harvest():
    rnd = random.Random(5573)
    im = new(128)
    shadow(im, (14, 88, 114, 112), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for (cx, cy, rx, ry) in ((44, 80, 22, 14), (80, 72, 24, 15), (64, 98, 20, 12)):     # a heap of tubers, the shoots broken off
        d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=GUM, outline=OL, width=int(1.2 * S))
        d.chord(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), 20, 160, fill=GUMD)
        d.arc(sc([(cx - rx * 0.7, cy - ry * 0.8), (cx + rx * 0.2, cy)]), 190, 260, fill=GUML, width=int(2 * S))
        for j in range(2):
            x = cx + rnd.uniform(-rx * 0.5, rx * 0.5)
            d.ellipse(sc([(x - 3, cy - ry * 0.6 - 2), (x + 3, cy - ry * 0.6 + 2)]), fill=(246, 242, 228, 255), outline=OL)
    return im


for i, L in enumerate('ABC'):
    save_plant(marrowplume(5574 + i), 'MarrowPlume', L)
    save_plant(candlerush(5577 + i), 'CandleRush', L)
    save_plant(gumroot(5580 + i), 'Gumroot', L)
save_harvest(marrowplume_harvest(), 'MarrowPlume')
save_harvest(candlerush_harvest(), 'CandleRush')
save_harvest(gumroot_harvest(), 'Gumroot')
print('ok')
