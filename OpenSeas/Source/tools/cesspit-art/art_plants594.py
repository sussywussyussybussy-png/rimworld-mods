# Plants round 594 (14 Dec): four more drowned workshops that grew nothing get a plant of their own:
#   horseshoe weed (the drowned smithy: a dark red velvet Codium grown in thick U-shaped loops standing on their ends
#     like horseshoes hung to cool, pocked along each arm with pale pores like nail holes),
#   urn weed (the drowned pottery: bubble alga, Valonia, its great single cells swollen into glossy green jugs and urns
#     with a lip at the top, as if somebody had thrown them on a wheel and glazed them),
#   millwheel weed (the drowned watermill: Acetabularia, mermaid's wineglass, a slender white stalk with a flat ribbed
#     disc on top like a little millwheel, in a stand of them at different heights),
#   cord wrack (the drowned ropewalk: Chorda filum, dead man's rope, long brown hollow cords rising out of the boards
#     and twisting round each other in threes as if somebody had started to lay a rope and left it);
# three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants594.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


def stalk(d, pts, col, w=2.6):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6), joint='curve'); d.line(sc(pts), fill=col, width=lw(w), joint='curve')


def base(d, col, lines=None, horizontal=False, cobbles=None, rnd=None):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    if cobbles and rnd:
        for _ in range(26):
            x, y = rnd.uniform(66, 190), rnd.uniform(226, 242)
            if ((x - 128) / 66.0) ** 2 + ((y - 234) / 11.0) ** 2 > 0.85: continue
            d.ellipse(sc([(x - 5, y - 2.6), (x + 5, y + 2.6)]), fill=cobbles, outline=(0, 0, 0, 90))
    if lines:
        if horizontal:
            for y in range(226, 244, 5): d.line(sc([(66, y), (190, y)]), fill=lines, width=lw(0.8))
        else:
            for x in range(70, 190, 14): d.line(sc([(x, 224), (x - 2, 244)]), fill=lines, width=lw(0.8))


def spl(ps, n=8):
    out = []
    for i in range(len(ps) - 1):
        p0 = ps[max(0, i - 1)]; p1 = ps[i]; p2 = ps[i + 1]; p3 = ps[min(len(ps) - 1, i + 2)]
        for k in range(n):
            t = k / n
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t ** 3) for j in range(2)))
    out.append(ps[-1])
    return out


# ---------------- horseshoe weed
HS, HSD, HSL = (150, 44, 40, 255), (90, 22, 24, 255), (206, 96, 80, 255)


def shoe(d, x, y, h, w, lean, rnd, s=1.0):
    """A thick velvet U standing on its two ends: two arms up from the floor, the crown of the U at the top."""
    th = 7.0 * s
    pts = []
    for k in range(25):
        a = math.pi * k / 24.0                       # round the crown
        pts.append((x + lean + math.cos(math.pi - a) * w, y - h + -math.sin(a) * w * 0.9))
    left = [(x - w * 0.9, y)] + [(x - w + lean * 0.5, y - h * 0.5)] + pts[:1]
    right = pts[-1:] + [(x + w + lean * 0.5, y - h * 0.5), (x + w * 0.9, y)]
    line = spl(left, 6)[:-1] + pts + spl(right, 6)[1:]
    d.line(sc(line), fill=OL, width=lw(th + 2.0), joint='curve')
    d.line(sc(line), fill=HS, width=lw(th), joint='curve')
    d.line(sc([(px - th * 0.22, py - th * 0.15) for px, py in line]), fill=HSL, width=lw(th * 0.28), joint='curve')
    for i in range(3, len(line) - 3, 4):   # the nail holes
        px, py = line[i]
        d.ellipse(sc([(px - 1.3, py - 1.3), (px + 1.3, py + 1.3)]), fill=(236, 200, 180, 255), outline=HSD)
    for ex in (x - w * 0.9, x + w * 0.9):   # the holdfast where each arm meets the floor
        d.ellipse(sc([(ex - th * 0.7, y - 2), (ex + th * 0.7, y + 3)]), fill=HSD, outline=OL)


def horseshoe(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (96, 92, 90, 255), cobbles=(124, 118, 112, 255), rnd=rnd)   # the smithy's cobbles
    n = rnd.randint(3, 5)
    shoes = [(rnd.uniform(88, 168), rnd.uniform(224, 238), rnd.uniform(34, 80), rnd.uniform(11, 17), rnd.uniform(-10, 10)) for _ in range(n)]
    for x, y, h, w, lean in sorted(shoes, key=lambda c: c[1]):
        shoe(d, x, y, h, w, lean, rnd, rnd.uniform(0.85, 1.15))
    return im


def horseshoe_harvest():
    rnd = random.Random(5941)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k, (x, y, lean) in enumerate(((90, 214, -16), (128, 226, 0), (166, 214, 16))):   # three loops cut, laid in a row
        shoe(d, x, y, 74, 26, lean, rnd, 1.8)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- urn weed
UR, URD, URL = (64, 150, 92, 255), (28, 90, 54, 255), (170, 230, 180, 255)


def urn(im, x, y, h, w, rnd):
    """A glossy green bubble cell thrown into a jug: a round belly, a narrowed neck, a flared lip."""
    d = ImageDraw.Draw(im)
    belly_c = y - h * 0.38
    prof = [(0.0, 0.32), (0.12, 0.78), (0.38, 1.0), (0.62, 0.86), (0.8, 0.42), (0.9, 0.36), (1.0, 0.52)]
    pts_r, pts_l = [], []
    for t, r in prof:
        yy = y - t * h
        pts_r.append((x + r * w, yy)); pts_l.append((x - r * w, yy))
    outline = spl(pts_r, 6) + spl(pts_l, 6)[::-1]
    d.polygon(sc(outline), fill=UR, outline=OL)
    sh = new(256); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(x - w * 0.2, belly_c - h * 0.3), (x + w * 1.1, belly_c + h * 0.36)]), fill=URD[:3] + (150,))
    sh = sh.filter(ImageFilter.GaussianBlur(4 * S))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(outline), fill=255)
    from PIL import ImageChops
    sh.putalpha(ImageChops.multiply(sh.split()[3], m)); im.alpha_composite(sh)
    d = ImageDraw.Draw(im)
    d.polygon(sc(outline), outline=OL)
    d.ellipse(sc([(x - 0.52 * w, y - h - 2.2), (x + 0.52 * w, y - h + 2.2)]), fill=URD, outline=OL)    # the mouth
    d.arc(sc([(x - w * 0.8, belly_c - h * 0.3), (x - w * 0.1, belly_c + h * 0.2)]), 150, 250, fill=URL, width=lw(2.4))   # the glaze's shine
    d.ellipse(sc([(x - w * 0.55, belly_c - h * 0.22), (x - w * 0.35, belly_c - h * 0.1)]), fill=(240, 255, 240, 255))
    for k in range(rnd.randint(0, 2)):   # a ring where the thrower's fingers went
        yy = y - h * rnd.uniform(0.2, 0.6)
        d.arc(sc([(x - w * 0.95, yy - 2), (x + w * 0.95, yy + 2)]), 10, 170, fill=URD, width=lw(0.9))


def urnweed(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (170, 90, 60, 255), (120, 56, 36, 255), True)   # the pottery's brick floor
    for _ in range(18):   # a few little bubbles about the feet
        bx, by = rnd.uniform(74, 182), rnd.uniform(226, 240)
        r = rnd.uniform(2, 4)
        d.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=UR, outline=OL)
        d.ellipse(sc([(bx - r * 0.5, by - r * 0.6), (bx - r * 0.1, by - r * 0.2)]), fill=URL)
    urns = [(rnd.uniform(90, 166), rnd.uniform(226, 238), rnd.uniform(36, 76), rnd.uniform(13, 20)) for _ in range(rnd.randint(3, 4))]
    for x, y, h, w in sorted(urns, key=lambda c: c[1]):
        urn(im, x, y, h, w, rnd)
    return im


def urnweed_harvest():
    rnd = random.Random(5942)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    urn(big, 96, 224, 120, 40, rnd)
    urn(big, 168, 228, 86, 30, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- millwheel weed
MW, MWD, MWL = (226, 232, 214, 255), (150, 160, 130, 255), (250, 252, 244, 255)
CAPG, CAPGD, CAPGL = (130, 190, 110, 255), (70, 130, 70, 255), (200, 236, 170, 255)


def wheel(d, x, y, h, r, lean, tilt, rnd):
    top = (x + lean, y - h)
    stalk(d, spl([(x, y), (x + lean * 0.4, y - h * 0.5), top], 6), MW, 2.2)
    # the cap: a flat disc seen a little from above, ribbed like a millwheel's paddles, a little hub
    ry = r * tilt
    d.ellipse(sc([(top[0] - r, top[1] - ry), (top[0] + r, top[1] + ry)]), fill=CAPG, outline=OL, width=lw(1.0))
    n = 18
    for k in range(n):
        a = 2 * math.pi * k / n
        d.line(sc([(top[0] + math.cos(a) * r * 0.25, top[1] + math.sin(a) * ry * 0.25), (top[0] + math.cos(a) * r * 0.96, top[1] + math.sin(a) * ry * 0.96)]), fill=CAPGD, width=lw(0.8))
    d.arc(sc([(top[0] - r * 0.9, top[1] - ry * 0.9), (top[0] + r * 0.9, top[1] + ry * 0.9)]), 190, 290, fill=CAPGL, width=lw(1.4))
    d.ellipse(sc([(top[0] - r * 0.2, top[1] - ry * 0.2), (top[0] + r * 0.2, top[1] + ry * 0.2)]), fill=MWL, outline=OL)
    # the dusting of white lime at the rim, like meal
    for k in range(10):
        a = rnd.uniform(0, 2 * math.pi)
        px, py = top[0] + math.cos(a) * r * 0.86, top[1] + math.sin(a) * ry * 0.86
        d.ellipse(sc([(px - 0.9, py - 0.9), (px + 0.9, py + 0.9)]), fill=MWL)


def millwheel(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 146, 136, 255), (110, 106, 98, 255), False)   # the mill's flagstones
    for _ in range(30):   # meal-white silt
        px, py = rnd.uniform(72, 184), rnd.uniform(226, 242)
        d.ellipse(sc([(px - 1.2, py - 0.8), (px + 1.2, py + 0.8)]), fill=(240, 238, 228, 255))
    ws = [(rnd.uniform(86, 170), rnd.uniform(226, 238), rnd.uniform(40, 120), rnd.uniform(11, 17), rnd.uniform(-12, 12)) for _ in range(rnd.randint(5, 7))]
    for x, y, h, r, lean in sorted(ws, key=lambda c: -c[2]):
        wheel(d, x, y, h, r, lean, rnd.uniform(0.38, 0.55), rnd)
    return im


def millwheel_harvest():
    rnd = random.Random(5943)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k, (x, lean, h) in enumerate(((96, -40, 104), (128, 0, 120), (160, 40, 96))):   # a little bunch, stalks crossed
        wheel(d, 128, 214, h, 36, lean + (x - 128), 0.5, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- cord wrack
CW, CWD, CWL = (128, 96, 50, 255), (76, 54, 24, 255), (180, 146, 90, 255)


def cord(d, pts, w):
    line = spl(pts, 10)
    d.line(sc(line), fill=OL, width=lw(w + 1.8), joint='curve')
    d.line(sc(line), fill=CW, width=lw(w), joint='curve')
    d.line(sc([(px - w * 0.2, py) for px, py in line]), fill=CWL, width=lw(w * 0.3), joint='curve')
    for i in range(6, len(line) - 2, 9):   # the faint constrictions of the hollow cord, and fine hairs
        px, py = line[i]
        d.line(sc([(px - w * 0.5, py), (px + w * 0.5, py)]), fill=CWD, width=lw(0.7))
        d.line(sc([(px + w * 0.5, py), (px + w * 0.5 + 3, py - 2)]), fill=(200, 180, 140, 140), width=lw(0.5))


def plait(d, x, y, h, sway, phase, w=5.4):
    """Three cords rising from one holdfast and laid round each other: each a sine about the middle, a third out."""
    for k in range(3):
        pts = []
        for j in range(9):
            t = j / 8.0
            yy = y - t * h
            cx = x + sway * math.sin(t * 2.4) * t
            off = 6.5 * math.sin(t * 9.0 + phase + k * 2 * math.pi / 3) * min(1.0, t * 3)
            pts.append((cx + off, yy))
        cord(d, pts, w)
    d.ellipse(sc([(x - 7, y - 3), (x + 7, y + 3)]), fill=CWD, outline=OL)


def cordwrack(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 120, 80, 255), (110, 84, 52, 255), True)   # the ropewalk's long boards
    ps = [(rnd.uniform(92, 164), rnd.uniform(226, 238), rnd.uniform(120, 200), rnd.uniform(-30, 30)) for _ in range(rnd.randint(2, 3))]
    for x, y, h, sway in sorted(ps, key=lambda c: c[1]):
        plait(d, x, y, h, sway, rnd.uniform(0, 6))
    for _ in range(rnd.randint(1, 2)):   # a loose single cord that has not been laid in
        x = rnd.uniform(84, 172)
        cord(d, [(x, 236), (x + rnd.uniform(-10, 10), 180), (x + rnd.uniform(-24, 24), 120)], 4.4)
    return im


def cordwrack_harvest():
    rnd = random.Random(5944)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    # a coil of cut cord, as a ropemaker coils it, and its ends
    for k in range(5):
        r = 70 - k * 12
        d.ellipse(sc([(128 - r, 160 - r * 0.6), (128 + r, 160 + r * 0.6)]), outline=OL, width=lw(9.8))
        d.ellipse(sc([(128 - r, 160 - r * 0.6), (128 + r, 160 + r * 0.6)]), outline=CW, width=lw(8.0))
        d.arc(sc([(128 - r, 160 - r * 0.6), (128 + r, 160 + r * 0.6)]), 190, 280, fill=CWL, width=lw(2.4))
    cord(d, [(190, 170), (214, 196), (226, 226)], 8.0)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


for i, L in enumerate('ABC'):
    save_plant(horseshoe(6410 + i), 'HorseshoeWeed', L)
    save_plant(urnweed(6420 + i), 'UrnWeed', L)
    save_plant(millwheel(6430 + i), 'MillwheelWeed', L)
    save_plant(cordwrack(6440 + i), 'CordWrack', L)
save_harvest(horseshoe_harvest(), 'HorseshoeWeed')
save_harvest(urnweed_harvest(), 'UrnWeed')
save_harvest(millwheel_harvest(), 'MillwheelWeed')
save_harvest(cordwrack_harvest(), 'CordWrack')
