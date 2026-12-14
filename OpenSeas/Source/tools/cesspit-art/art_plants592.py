# Plants round 592 (14 Dec): four more drowned places that grew nothing get a plant of their own: film-strand weed (the
# drowned cinema: Chorda filum, bootlace weed, long brown strings ringed every inch like the frames of a film, spilling
# and looping over the red carpet like a reel that ran off its spool), flashbulb weed (the drowned photographer's
# studio: Valonia, sailors' eyeballs, glossy green-silver bubbles in clusters on the boards, one lit from inside like a
# bulb going off), sea palm (the drowned grand hotel: Postelsia, little rubbery palm trees with a crown of drooping
# blades, growing out of the lobby's brass planters) and mirror weed (the drowned roller rink: Mazzaella, iridescent
# blades of dark wine-red that flash blue and green as they turn, like the mirrorball's light, on the maple boards);
# three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants592.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


def stalk(d, pts, col, w=2.6):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6)); d.line(sc(pts), fill=col, width=lw(w))


def base(d, col, lines=None, horizontal=False):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    if lines:
        if horizontal:
            for y in range(226, 244, 5): d.line(sc([(66, y), (190, y)]), fill=lines, width=lw(0.8))
        else:
            for x in range(70, 190, 14): d.line(sc([(x, 224), (x - 2, 244)]), fill=lines, width=lw(0.8))


# ---------------- film-strand weed
FB, FBD, FBL = (110, 92, 52, 255), (60, 48, 26, 255), (176, 160, 116, 255)


def strand(d, pts, rnd, w=3.0):
    sp = spline(pts, 10)
    d.line(sc(sp), fill=OL, width=lw(w + 1.6))
    d.line(sc(sp), fill=FB, width=lw(w))
    d.line(sc([(x - 0.6, y - 0.6) for x, y in sp]), fill=FBL[:3] + (150,), width=lw(w * 0.3))   # a silver-brown sheen
    acc = 0.0
    for i in range(1, len(sp)):   # the rings, every inch, like the frames of a film
        acc += math.hypot(sp[i][0] - sp[i - 1][0], sp[i][1] - sp[i - 1][1])
        if acc >= 5.5:
            acc = 0.0
            x0, y0 = sp[i - 1]; x1, y1 = sp[i]
            a = math.atan2(y1 - y0, x1 - x0) + math.pi / 2
            d.line(sc([(x1 - math.cos(a) * w * 0.6, y1 - math.sin(a) * w * 0.6), (x1 + math.cos(a) * w * 0.6, y1 + math.sin(a) * w * 0.6)]), fill=FBD, width=lw(0.8))


def filmweed(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (120, 20, 30, 255), (90, 12, 20, 255), True)   # the cinema's red carpet
    for k in range(rnd.randint(6, 8)):
        x = rnd.uniform(90, 166); top = rnd.uniform(40, 130); lean = rnd.uniform(-30, 30)
        pts = [(x, 234), (x + lean * 0.3, (234 + top) / 2 + 20), (x + lean * 0.8, top + 20), (x + lean, top)]
        if rnd.random() < 0.5:   # some fall back over in a loop, a reel run off its spool
            pts += [(x + lean + rnd.choice([-1, 1]) * 18, top + 8), (x + lean + rnd.choice([-1, 1]) * 10, top + 30)]
        strand(d, pts, rnd, rnd.uniform(2.4, 3.4))
    for _ in range(3):   # loose loops lying on the carpet
        x = rnd.uniform(80, 176); y = rnd.uniform(228, 238)
        strand(d, [(x - 22, y), (x - 6, y - 8), (x + 10, y - 2), (x + 2, y + 4), (x + 24, y + 1)], rnd, 2.2)
    return im


def filmweed_harvest():
    rnd = random.Random(5921)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(6):   # a coil of strands, wound like a reel
        r = 10 + k * 5
        pts = [(64 + math.cos(t) * r, 70 + math.sin(t) * r * 0.7) for t in [i * 0.4 for i in range(17)]]
        strand(d, pts, rnd, 2.6)
    return im


# ---------------- flashbulb weed
VG, VGD, VGL = (110, 156, 120, 255), (50, 90, 70, 255), (214, 240, 222, 255)


def bulb(im, x, y, r, rnd, lit=False):
    d = ImageDraw.Draw(im)
    col = (236, 240, 200, 255) if lit else VG
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col, outline=OL, width=lw(1.2))
    g = new(256); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(x - r * 0.9, y), (x + r * 0.9, y + r)]), fill=(VGD if not lit else (230, 200, 120, 255))[:3] + (140,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * 0.3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.7), (x - r * 0.1, y - r * 0.35)]), fill=(255, 255, 255, 230))   # the gloss
    d.arc(sc([(x - r * 0.85, y - r * 0.85), (x + r * 0.85, y + r * 0.85)]), 200, 300, fill=VGL, width=lw(1.0))
    if lit:
        h = new(256); ImageDraw.Draw(h).ellipse(sc([(x - r * 2.4, y - r * 2.4), (x + r * 2.4, y + r * 2.4)]), fill=(255, 250, 210, 110))
        im.alpha_composite(h.filter(ImageFilter.GaussianBlur(r * 0.7 * S)))
        d = ImageDraw.Draw(im)
        for k in range(8):
            a = k * math.pi / 4
            d.line(sc([(x + math.cos(a) * r * 1.2, y + math.sin(a) * r * 1.2), (x + math.cos(a) * r * 1.8, y + math.sin(a) * r * 1.8)]), fill=(255, 250, 220, 220), width=lw(1.2))


def flashbulb(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (92, 60, 36, 255), (66, 40, 22, 255))   # the studio's polished boards
    blobs = []
    for k in range(rnd.randint(9, 13)):
        x = rnd.uniform(84, 172); y = rnd.uniform(150, 228); r = rnd.uniform(9, 19) * (0.6 + 0.4 * (y - 150) / 78)
        blobs.append((y, x, r))
    lit = rnd.randrange(len(blobs))
    for i, (y, x, r) in enumerate(sorted(blobs)):
        bulb(im, x, y, r, rnd, lit=(i == lit))
    return im


def flashbulb_harvest():
    rnd = random.Random(5922)
    im = new(256); shadow(im, (32, 184, 228, 236), 256, 90, 2)
    for x, y, r in ((46, 70, 13), (74, 64, 15), (60, 88, 12), (88, 86, 11)):
        bulb(im, x * 2, y * 2, r * 2, rnd)
    return im.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- sea palm
SP, SPD, SPL = (120, 104, 50, 255), (70, 58, 26, 255), (170, 152, 86, 255)
BR, BRD, BRL = (200, 156, 70, 255), (130, 96, 40, 255), (246, 212, 140, 255)


def palm(d, x, y0, h, lean, rnd, s=1.0):
    top = (x + lean, y0 - h)
    stalk(d, [(x, y0), (x + lean * 0.4, y0 - h * 0.5), top], SP, 4.2 * s)
    d.line(sc([(x - 1, y0), (x + lean * 0.4 - 1, y0 - h * 0.5), (top[0] - 1, top[1])]), fill=SPL, width=lw(1.0))
    for k in range(13):   # the crown of drooping blades
        a = math.radians(-180 + k * 15 + rnd.uniform(-5, 5))
        L = rnd.uniform(22, 32) * s
        droop = math.radians(50 if math.cos(a) > 0 else 130)
        ang = a + (droop - a) * 0.45 if abs(math.cos(a)) > 0.25 else a
        leaf(d, top, ang, L, 3.4 * s, rnd.choice([SP, SPL, (140, 120, 60, 255)]), SPD)


def seapalm(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 24, 30, 255), (220, 180, 80, 255), True)   # the lobby's red and gold carpet
    d.polygon(sc([(92, 200), (164, 200), (156, 236), (100, 236)]), fill=BR, outline=OL)   # a brass planter
    d.rectangle(sc([(88, 194), (168, 202)]), fill=BRL, outline=OL)
    for x in range(102, 158, 10): d.line(sc([(x, 206), (x + 2, 232)]), fill=BRD, width=lw(1.0))
    palms = [(rnd.uniform(104, 152), rnd.uniform(90, 140), rnd.uniform(-16, 16)) for _ in range(rnd.randint(2, 3))]
    for x, h, lean in sorted(palms, key=lambda q: -q[1]):
        palm(d, x, 198, h, lean, rnd)
    return im


def seapalm_harvest():
    rnd = random.Random(5923)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k, (x, y) in enumerate(((44, 92), (66, 98), (86, 90))):   # three little palms laid down, cut at the foot
        palm(d, x, y, 30, (k - 1) * 8, rnd, 0.55)
    return im


# ---------------- mirror weed
MW, MWD = (110, 30, 60, 255), (60, 12, 30, 255)


def mirrorblade(im, base_, ang, L, W, rnd):
    d = ImageDraw.Draw(im)
    P = leaf(d, base_, ang, L, W, MW, MWD)
    sh = new(256); sd = ImageDraw.Draw(sh)   # the sheen, blue and green flashing across it as it turns
    ca, sa = math.cos(ang), math.sin(ang)
    for k in range(3):
        t = rnd.uniform(0.25, 0.85)
        cx, cy = base_[0] + ca * L * t, base_[1] + sa * L * t
        col = rnd.choice([(80, 170, 255, 190), (90, 240, 200, 180), (190, 130, 255, 170)])
        sd.ellipse(sc([(cx - W * 1.1, cy - W * 0.7), (cx + W * 1.1, cy + W * 0.7)]), fill=col)
    mask = new(256); ImageDraw.Draw(mask).polygon(sc(P), fill=(255, 255, 255, 255))
    sh = sh.filter(ImageFilter.GaussianBlur(3 * S))
    sh.putalpha(Image.fromarray(__import__('numpy').minimum(__import__('numpy').array(sh.split()[3]), __import__('numpy').array(mask.split()[3]))))
    im.alpha_composite(sh)
    d = ImageDraw.Draw(im)
    for _ in range(3):   # sparkles
        t = rnd.uniform(0.2, 0.9)
        x, y = base_[0] + ca * L * t + rnd.uniform(-W * 0.5, W * 0.5), base_[1] + sa * L * t + rnd.uniform(-W * 0.5, W * 0.5)
        d.line(sc([(x - 2.4, y), (x + 2.4, y)]), fill=(255, 255, 255, 230), width=lw(0.8))
        d.line(sc([(x, y - 2.4), (x, y + 2.4)]), fill=(255, 255, 255, 230), width=lw(0.8))


def mirrorweed(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (214, 190, 150, 255), (180, 152, 110, 255))   # the rink's pale maple boards
    for k in range(rnd.randint(7, 10)):
        x = rnd.uniform(96, 160)
        ang = math.radians(-90 + rnd.uniform(-60, 60))
        mirrorblade(im, (x, 232), ang, rnd.uniform(60, 120), rnd.uniform(9, 15), rnd)
    return im


def mirrorweed_harvest():
    rnd = random.Random(5924)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    for k, (x, a) in enumerate(((80, -150), (110, -110), (140, -70), (170, -30))):
        mirrorblade(big, (x + 10, 190), math.radians(a + rnd.uniform(-10, 10)), 90, 16, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


for i, L in enumerate('ABC'):
    save_plant(filmweed(6210 + i), 'FilmStrandWeed', L)
    save_plant(flashbulb(6220 + i), 'FlashbulbWeed', L)
    save_plant(seapalm(6230 + i), 'SeaPalm', L)
    save_plant(mirrorweed(6240 + i), 'MirrorWeed', L)
save_harvest(filmweed_harvest(), 'FilmStrandWeed')
save_harvest(flashbulb_harvest(), 'FlashbulbWeed')
save_harvest(seapalm_harvest(), 'SeaPalm')
save_harvest(mirrorweed_harvest(), 'MirrorWeed')
