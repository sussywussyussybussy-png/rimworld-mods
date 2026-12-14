# Plants round 590 (14 Dec): four more drowned places that grew nothing get a plant of their own: lost parasol weed (the
# lost property office: mermaid's wineglass, hair-thin pale stalks each with a round ribbed green cap opened like a
# parasol, coming up through the counter's boards beside a dropped umbrella), sea starwort (the drowned observatory: a
# low mound of tiny five-pointed green rosettes each lit at the heart, on the dark slate set with points of light),
# cradle moss (the drowned nursery: soft cream-to-pink clouds of hair-thin threads, out of a gingham cot blanket) and red
# tape dulse (the sea's post office: flat deep red ribbons branching at the ends, knotted, among dropped envelopes);
# three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants590.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


def stalk(d, pts, col, w=2.6):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6)); d.line(sc(pts), fill=col, width=lw(w))


def base(d, col, grout=None):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    if grout:
        for x in range(70, 190, 14): d.line(sc([(x, 224), (x - 2, 244)]), fill=grout, width=lw(0.8))


# ---------------- lost parasol weed
PA, PAD, PAL = (120, 200, 120, 255), (60, 130, 70, 255), (210, 250, 200, 255)
STEM = (200, 226, 180, 255)


def parasol(d, x, y, r):
    # a round cap seen a little from below/side: a flattened disc with ribs, a little dome
    d.pieslice(sc([(x - r, y - r * 0.55), (x + r, y + r * 0.55)]), 180, 360, fill=PA, outline=OL, width=lw(0.8))
    d.chord(sc([(x - r, y - r * 0.18), (x + r, y + r * 0.18)]), 0, 360, fill=PAD, outline=OL, width=lw(0.6))
    for k in range(7):
        a = math.radians(190 + k * 23)
        d.line(sc([(x, y), (x + math.cos(a) * r * 0.96, y + math.sin(a) * r * 0.52)]), fill=PAL, width=lw(0.7))
    d.ellipse(sc([(x - 1.4, y - 2.2), (x + 1.4, y + 0.6)]), fill=PAL)


def parasols(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (140, 104, 70, 255), (100, 72, 46, 255))   # the counter's boards
    # a dropped black umbrella, furled, across the front
    d.line(sc([(70, 240), (150, 232)]), fill=OL, width=lw(6)); d.line(sc([(70, 240), (150, 232)]), fill=(40, 40, 50, 255), width=lw(4.4))
    d.arc(sc([(144, 226), (160, 240)]), 270, 90, fill=(120, 80, 50, 255), width=lw(2))
    caps = []
    for k in range(rnd.randint(12, 16)):
        x = rnd.uniform(80, 178); top = rnd.uniform(110, 190); lean = rnd.uniform(-8, 8)
        caps.append((top, x, lean))
    for top, x, lean in sorted(caps):
        stalk(d, [(x, 232), (x + lean * 0.5, (232 + top) / 2), (x + lean, top)], STEM, 1.2)
    for top, x, lean in sorted(caps, reverse=True):
        parasol(d, x + lean, top, rnd.uniform(10, 14))
    return im


def parasols_harvest():
    rnd = random.Random(5901)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for _ in range(10):
        parasol(d, rnd.uniform(44, 84), rnd.uniform(52, 90), rnd.uniform(11, 14))
    return im


# ---------------- sea starwort
SW, SWD, SWL = (70, 150, 100, 255), (36, 90, 60, 255), (150, 220, 170, 255)
GLOW = (230, 255, 220, 255)


def star(d, x, y, r, rot):
    pts = []
    for k in range(10):
        a = rot + k * math.pi / 5
        rr = r if k % 2 == 0 else r * 0.45
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr * 0.75))
    d.polygon(sc(pts), fill=SW, outline=SWD)
    d.ellipse(sc([(x - r * 0.25, y - r * 0.2), (x + r * 0.25, y + r * 0.2)]), fill=GLOW)


def starwort(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (44, 48, 60, 255))   # the observatory's dark slate
    for _ in range(14):
        x, y = rnd.uniform(70, 186), rnd.uniform(226, 242)
        d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(240, 240, 200, 255))
    gl = new(256); gd = ImageDraw.Draw(gl)
    pts = []
    for k in range(rnd.randint(2, 3)):   # low mounds of rosettes
        cx = rnd.uniform(96, 160); h = rnd.uniform(40, 64); wd = rnd.uniform(36, 52)
        for _ in range(int(h * 2.2)):
            t = rnd.random() ** 0.8
            y = 232 - t * h
            half = (1 - t) ** 0.6 * wd + 4
            pts.append((cx + rnd.uniform(-half, half), y, rnd.uniform(4, 6.5), rnd.uniform(0, 6.3)))
    for x, y, r, a in sorted(pts, key=lambda q: q[1]):
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(200, 255, 200, 40))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    for x, y, r, a in sorted(pts, key=lambda q: q[1]):
        star(d, x, y, r, a)
    return im


def starwort_harvest():
    rnd = random.Random(5902)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for _ in range(22):
        star(d, rnd.uniform(36, 92), rnd.uniform(44, 96), rnd.uniform(6, 8), rnd.uniform(0, 6.3))
    return im


# ---------------- cradle moss
CR = [(252, 238, 226, 255), (248, 200, 210, 255), (236, 176, 186, 255)]
CRD = (180, 140, 140, 255)


def tuft(d, x, y, h, w, rnd, n=60):
    for _ in range(n):
        a = math.radians(-90 + rnd.uniform(-1, 1) * w)
        L = h * rnd.uniform(0.6, 1.0)
        pts = []
        for k in range(7):
            t = k / 6.0
            pts.append((x + math.cos(a) * L * t + math.sin(t * 4 + rnd.random()) * 3 * t, y + math.sin(a) * L * t))
        d.line(sc(pts), fill=OL[:3] + (90,), width=lw(1.9))
        d.line(sc(pts), fill=rnd.choice(CR), width=lw(1.2))


def cradle(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(58, 222), (198, 246)]), fill=(200, 220, 240, 255), outline=OL)   # a gingham cot blanket
    for i in range(10):
        d.line(sc([(66 + i * 13, 224), (64 + i * 13, 244)]), fill=(150, 180, 220, 255), width=lw(3))
    for j in range(3): d.line(sc([(60, 227 + j * 7), (196, 227 + j * 7)]), fill=(150, 180, 220, 180), width=lw(3))
    d.ellipse(sc([(58, 222), (198, 246)]), outline=OL, width=lw(1.2))
    soft = new(256); sd = ImageDraw.Draw(soft)
    for k in range(rnd.randint(4, 6)):
        x = rnd.uniform(84, 172); h = rnd.uniform(70, 120)
        tuft(sd, x, 234, h, 26, rnd, 120)
    im.alpha_composite(soft)
    return im


def cradle_harvest():
    rnd = random.Random(5903)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(3):   # a soft wad lying on its side
        d.ellipse(sc([(30 + k * 6, 54 + k * 4), (98 - k * 6, 98 - k * 2)]), fill=CR[k][:3] + (255,), outline=CRD)
    for _ in range(80):
        x, y = rnd.uniform(34, 94), rnd.uniform(58, 96)
        a = rnd.uniform(0, 6.3)
        d.line(sc([(x, y), (x + math.cos(a) * 6, y + math.sin(a) * 4)]), fill=rnd.choice(CR), width=lw(0.7))
    return im


# ---------------- red tape dulse
RD, RDD, RDL = (176, 40, 54, 255), (104, 18, 30, 255), (226, 100, 110, 255)


def ribbon(d, x, y, ang, L, w, rnd, fork=True):
    pts = []
    for k in range(9):
        t = k / 8.0
        pts.append((x + math.cos(ang) * L * t + math.sin(t * 3.2 + rnd.random()) * 6 * t, y + math.sin(ang) * L * t))
    d.line(sc(pts), fill=OL, width=lw(w + 1.6), joint='curve')
    d.line(sc(pts), fill=RD, width=lw(w), joint='curve')
    d.line(sc(pts[2:]), fill=RDL, width=lw(0.8))
    ex, ey = pts[-1]
    if fork:
        for s in (-1, 1):
            a2 = ang + s * rnd.uniform(0.3, 0.6)
            ribbon(d, ex, ey, a2, L * 0.4, w * 0.7, rnd, False)
    k = rnd.randint(3, 6)   # a knot
    kx, ky = pts[k]
    d.ellipse(sc([(kx - w * 0.8, ky - w * 0.6), (kx + w * 0.8, ky + w * 0.6)]), fill=RDD, outline=OL)


def dulse(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 120, 84, 255), (110, 84, 56, 255))   # the sorting room's boards
    for _ in range(4):   # dropped envelopes
        x, y = rnd.uniform(74, 170), rnd.uniform(226, 238); a = rnd.uniform(-0.3, 0.3)
        c, s_ = math.cos(a), math.sin(a)
        pts = [(x + dx * c - dy * s_, y + dx * s_ + dy * c) for dx, dy in ((-9, -5), (9, -5), (9, 5), (-9, 5))]
        d.polygon(sc(pts), fill=(244, 236, 214, 255), outline=OL)
        d.line(sc([pts[0], (x, y + 1), pts[1]]), fill=(170, 150, 120, 255), width=lw(0.7))
    for k in range(rnd.randint(6, 8)):
        x = rnd.uniform(88, 168)
        ribbon(d, x, 234, math.radians(-90 + rnd.uniform(-24, 24)), rnd.uniform(70, 110), rnd.uniform(5, 7), rnd)
    return im


def dulse_harvest():
    rnd = random.Random(5904)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(5):
        ribbon(d, 30 + k * 4, 70 + k * 6, math.radians(-8 + k * 4), 62, 5, rnd, False)
    d.line(sc([(62, 60), (60, 104)]), fill=OL, width=lw(4)); d.line(sc([(62, 60), (60, 104)]), fill=RDD, width=lw(2.6))   # tied with itself
    return im


for i, L in enumerate('ABC'):
    save_plant(parasols(6010 + i), 'ParasolWeed', L)
    save_plant(starwort(6020 + i), 'SeaStarwort', L)
    save_plant(cradle(6030 + i), 'CradleMoss', L)
    save_plant(dulse(6040 + i), 'RedTapeDulse', L)
save_harvest(parasols_harvest(), 'ParasolWeed')
save_harvest(starwort_harvest(), 'SeaStarwort')
save_harvest(cradle_harvest(), 'CradleMoss')
save_harvest(dulse_harvest(), 'RedTapeDulse')
print('ok')
