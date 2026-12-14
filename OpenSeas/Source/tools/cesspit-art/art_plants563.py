# Plants round 563 (14 Dec): three more cesspit plants, each its biome's own instead of the plant it shared: rimefern
# (the brinicle field, was mirror pearlweed), starwort (the fallen stars, was deep lantern) and gulfweed (the
# upside-down sea, was bell kelp); three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME,
# 128).
#   python art_plants563.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


# ---------------- rimefern: feathery fronds standing out of the salt flat, each sheathed in brine ice and furred with salt
RF, RFD = (150, 190, 186, 255), (86, 122, 124, 255)
RIME, RIMED = (236, 246, 250, 255), (176, 204, 216, 255)


def feather(d, rnd, base, ang, L):
    """A frond: a stem with paired leaflets, all of it furred white with rime crystals."""
    ca, sa = math.cos(ang), math.sin(ang)
    pts = [(base[0] + ca * L * t + math.sin(t * 3) * 3 * sa, base[1] + sa * L * t) for t in [i / 12.0 for i in range(13)]]
    d.line(sc(pts), fill=OL, width=lw(4.6)); d.line(sc(pts), fill=RFD, width=lw(3.0))
    for i in range(2, 12):
        x, y = pts[i]; t = i / 12.0
        ll = 18 * (1 - t * 0.6)
        for s in (-1, 1):
            a = ang + s * 1.0 + 0.3 * s * t
            tip = (x + math.cos(a) * ll, y + math.sin(a) * ll)
            d.line(sc([(x, y), tip]), fill=OL, width=lw(3.8)); d.line(sc([(x, y), tip]), fill=RF, width=lw(2.4))
            for k in range(2):                                            # rime on it
                q = (x + (tip[0] - x) * (0.5 + k * 0.4), y + (tip[1] - y) * (0.5 + k * 0.4))
                d.ellipse(sc([(q[0] - 1.9, q[1] - 1.9), (q[0] + 1.9, q[1] + 1.9)]), fill=RIME)
    tx, ty = pts[-1]
    d.ellipse(sc([(tx - 2.4, ty - 2.4), (tx + 2.4, ty + 2.4)]), fill=RIME, outline=OL)


def rimefern(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (36, 218, 220, 246))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(70, 222), (186, 244)]), fill=(232, 236, 236, 255), outline=OL)              # a crust of salt round the foot
    for k in range(10):
        x = rnd.uniform(78, 178)
        d.polygon(sc([(x - 3, 232), (x, 222 - rnd.uniform(0, 6)), (x + 3, 232)]), fill=RIME, outline=OL)
    n = rnd.randint(4, 5)
    for k in sorted(range(n), key=lambda k: -abs(k - (n - 1) / 2.0)):
        f = (k - (n - 1) / 2.0) / ((n - 1) / 2.0)
        ang = -math.pi / 2 + f * 0.75 + rnd.uniform(-0.1, 0.1)
        feather(d, rnd, (128 + f * 14, 230), ang, rnd.uniform(160, 200) * (1 - abs(f) * 0.25))
    # the ice sheath glinting on it
    g = new(256); gd = ImageDraw.Draw(g)
    for k in range(14):
        x, y = 128 + rnd.uniform(-60, 60), rnd.uniform(70, 210)
        gd.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=(200, 240, 255, 150))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(2 * S)))
    bubbles(ImageDraw.Draw(im), rnd, 3, (60, 30, 196, 140))
    return im


def rimefern_harvest():
    rnd = random.Random(5631)
    im = new(128)
    shadow(im, (14, 90, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(4):                                                    # a little pile of cut frond tips, salt-white
        x, y = 36 + k * 18 + rnd.uniform(-3, 3), 98 - abs(k - 1.5) * 3
        feather(d, rnd, (x, y), -math.pi / 2 + rnd.uniform(-0.9, 0.9), rnd.uniform(44, 58))
    for k in range(18):
        x, y = rnd.uniform(24, 104), rnd.uniform(96, 108)
        d.ellipse(sc([(x - 1.4, y - 1), (x + 1.4, y + 1)]), fill=RIME)
    return im


# ---------------- starwort: a cushion of black moss in a little crater, sprinkled with silver star-shaped flowers that glow
MOSS, MOSSD = (44, 46, 58, 255), (24, 24, 32, 255)
SILV = (220, 226, 250)


def star(d, x, y, r, col, n=5):
    pts = []
    for i in range(n * 2):
        a = -math.pi / 2 + i * math.pi / n
        rr = r if i % 2 == 0 else r * 0.42
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr))
    d.polygon(sc(pts), fill=col, outline=OL)


def starwort(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (30, 200, 226, 246))
    d = ImageDraw.Draw(im)
    # the little crater's rim, black and silver dust
    d.ellipse(sc([(36, 168), (220, 244)]), fill=(70, 70, 80, 255), outline=OL)
    d.ellipse(sc([(48, 176), (208, 238)]), fill=(36, 36, 44, 255))
    for k in range(40):
        x, y = rnd.uniform(44, 212), rnd.uniform(172, 242)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(180, 186, 200, 255))
    # the cushion of moss, mounded in lumps
    lumps = [(128 + rnd.uniform(-56, 56), 196 + rnd.uniform(-14, 12), rnd.uniform(18, 30)) for _ in range(9)]
    for (x, y, r) in sorted(lumps, key=lambda q: q[1]):
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=MOSS, outline=OL)
        d.chord(sc([(x - r * 0.8, y - r * 0.2), (x + r * 0.8, y + r * 0.66)]), 0, 180, fill=MOSSD)
        for _ in range(int(r)):
            a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(0, r * 0.8)
            px, py = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.6
            d.line(sc([(px, py), (px + 0.8, py - 2)]), fill=(76, 80, 96, 255), width=lw(0.7))
    # wiry stalks standing up, each with a silver star on top, glowing
    g = new(256); gd = ImageDraw.Draw(g)
    tops = []
    for k in range(rnd.randint(9, 13)):
        x0 = 128 + rnd.uniform(-60, 60); y0 = 196 + rnd.uniform(-10, 10)
        h = rnd.uniform(30, 120)
        x1 = x0 + rnd.uniform(-14, 14); y1 = y0 - h
        d.line(sc(spline([(x0, y0), ((x0 + x1) / 2 + rnd.uniform(-4, 4), (y0 + y1) / 2), (x1, y1)], 6)), fill=OL, width=lw(2.4))
        d.line(sc(spline([(x0, y0), ((x0 + x1) / 2 + rnd.uniform(-4, 4), (y0 + y1) / 2), (x1, y1)], 6)), fill=(110, 116, 140, 255), width=lw(1.0))
        r = rnd.uniform(5, 8)
        tops.append((x1, y1, r))
        gd.ellipse(sc([(x1 - r * 2.4, y1 - r * 2.4), (x1 + r * 2.4, y1 + r * 2.4)]), fill=SILV + (90,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    for (x, y, r) in tops:
        star(d, x, y, r, SILV + (255,))
        d.ellipse(sc([(x - r * 0.25, y - r * 0.25), (x + r * 0.25, y + r * 0.25)]), fill=(255, 250, 220, 255))
    bubbles(d, rnd, 2, (60, 30, 196, 120))
    return im


def starwort_harvest():
    rnd = random.Random(5632)
    im = new(128)
    shadow(im, (14, 90, 116, 116), 128, 90, 2)
    g = new(128); gd = ImageDraw.Draw(g)
    pts = sorted([(80 + rnd.gauss(0, 7), 64 + rnd.gauss(0, 18)) for _ in range(18)])
    for (y, x) in pts: gd.ellipse(sc([(x - 9, y - 9), (x + 9, y + 9)]), fill=SILV + (70,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    for (y, x) in pts:                                                     # a heap of the picked silver stars
        star(d, x, y, rnd.uniform(8, 11), rnd.choice([SILV + (255,), (200, 206, 236, 255), (236, 240, 255, 255)]))
    return im


# ---------------- gulfweed: sargassum hanging down from the bright surface overhead, branched, with round golden floats
GW, GWD, GWL = (186, 140, 52, 255), (120, 86, 30, 255), (236, 196, 100, 255)
SURF = (200, 236, 250)


def sprig(d, rnd, p, ang, L, depth=0):
    ca, sa = math.cos(ang), math.sin(ang)
    pts = [(p[0] + ca * L * t + math.sin(t * 4 + p[0]) * 2, p[1] + sa * L * t) for t in [i / 8.0 for i in range(9)]]
    d.line(sc(pts), fill=OL, width=lw(4.0 - depth * 0.8)); d.line(sc(pts), fill=GWD, width=lw(2.6 - depth * 0.6))
    for i in range(2, 9, 2):                                              # the little toothed leaves along it
        x, y = pts[i]
        s = 1 if i % 4 else -1
        a = ang + s * 0.9
        leaf(d, (x, y), a, 13 - depth * 3, 3.6, GW, GWD)
    for i in (3, 7):                                                      # the round golden floats
        x, y = pts[i]
        s = -1 if i == 3 else 1
        bx, by = x + math.cos(ang + s * 1.4) * 5, y + math.sin(ang + s * 1.4) * 5
        r = 4.2 - depth * 0.8
        d.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=GWL, outline=OL)
        d.ellipse(sc([(bx - r * 0.5, by - r * 0.6), (bx - r * 0.05, by - r * 0.15)]), fill=(255, 240, 190, 255))
    if depth < 1:
        for i in (3, 6):
            sprig(d, rnd, pts[i], ang + rnd.choice((-1, 1)) * rnd.uniform(0.4, 0.8), L * 0.55, depth + 1)


def gulfweed(seed):
    rnd = random.Random(seed)
    im = new(256)
    # the bright ripple of the surface it hangs from, overhead; in the upside-down sea that is the floor
    g = new(256); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(40, 10), (216, 54)]), fill=SURF + (120,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(6 * S)))
    d = ImageDraw.Draw(im)
    for k in range(4):
        y = 22 + k * 7
        d.line(sc(spline([(60 + k * 6, y), (100, y - 3), (128, y + 2), (160, y - 2), (196 - k * 6, y)], 6)), fill=(240, 252, 255, 200), width=lw(1.0))
    # the mat of weed lying on the surface, and the branches hanging down from it
    for k in range(7):
        x = 70 + k * 19 + rnd.uniform(-6, 6)
        d.ellipse(sc([(x - 16, 28), (x + 16, 44)]), fill=GW, outline=OL)
        d.ellipse(sc([(x - 9, 30), (x + 2, 36)]), fill=GWL)
    for k in range(rnd.randint(3, 4)):
        x = 84 + k * 28 + rnd.uniform(-8, 8)
        sprig(d, rnd, (x, 40), math.pi / 2 + rnd.uniform(-0.35, 0.35), rnd.uniform(110, 170))
    bubbles(d, rnd, 3, (60, 60, 196, 200))
    return im


def gulfweed_harvest():
    rnd = random.Random(5633)
    im = new(128)
    shadow(im, (14, 90, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(3):                                                    # crisp golden sheets of pressed and dried weed, stacked aslant
        x, y = 34 + k * 8, 50 + k * 10
        d.polygon(sc([(x, y), (x + 60, y - 6), (x + 64, y + 30), (x + 4, y + 36)]), fill=GW if k % 2 else GWL, outline=OL)
        for _ in range(16):
            px, py = x + rnd.uniform(6, 58), y + rnd.uniform(2, 30)
            d.line(sc([(px, py), (px + rnd.uniform(-4, 4), py + rnd.uniform(-2, 2))]), fill=GWD, width=lw(0.8))
    for k in range(6):
        x, y = 90 + rnd.uniform(-6, 18), 96 + rnd.uniform(-4, 6)
        d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=GWL, outline=OL)
    return im


for i, L in enumerate('ABC'):
    save_plant(rimefern(5634 + i), 'Rimefern', L)
    save_plant(starwort(5637 + i), 'Starwort', L)
    save_plant(gulfweed(5640 + i), 'Gulfweed', L)
save_harvest(rimefern_harvest(), 'Rimefern')
save_harvest(starwort_harvest(), 'Starwort')
save_harvest(gulfweed_harvest(), 'Gulfweed')
print('ok')
