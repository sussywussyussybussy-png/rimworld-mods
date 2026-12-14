# Plants round 561 (14 Dec): three more cesspit plants, each its biome's own instead of the plant it shared: shroudweed
# (the ship graveyard, was bell kelp), chainbloom (the glowing curtain, was deep lantern) and spinewort (the leviathan's
# road, was deep lantern); three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants561.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


# ---------------- shroudweed: a broken spar with its shrouds and ratlines still standing, and a bladder weed climbing them
WOOD, WOODD = (120, 92, 62, 255), (78, 58, 40, 255)
ROPE, ROPED = (176, 156, 112, 255), (110, 96, 66, 255)
SW, SWD, SWL = (122, 112, 52, 255), (78, 70, 32, 255), (196, 182, 96, 255)


def frond(d, rnd, p, ang, L):
    """A strap of bladder weed: a forked brown-olive strap with paired gas bladders along it."""
    ca, sa = math.cos(ang), math.sin(ang)
    pts = [(p[0] + ca * L * t + rnd.uniform(-1, 1), p[1] + sa * L * t + math.sin(t * 5) * 2) for t in [i / 8.0 for i in range(9)]]
    d.line(sc(pts), fill=OL, width=lw(5.2)); d.line(sc(pts), fill=SW, width=lw(3.6))
    tip = pts[-1]
    for s in (-1, 1):                                                     # the fork at its end
        q = (tip[0] + math.cos(ang + s * 0.5) * 6, tip[1] + math.sin(ang + s * 0.5) * 6)
        d.line(sc([tip, q]), fill=OL, width=lw(4.4)); d.line(sc([tip, q]), fill=SW, width=lw(2.8))
    for i in (2, 5):
        x, y = pts[i]
        for s in (-1, 1):
            bx, by = x - sa * s * 3.4, y + ca * s * 3.4
            d.ellipse(sc([(bx - 2.8, by - 2.2), (bx + 2.8, by + 2.2)]), fill=SWL, outline=OL)
            d.ellipse(sc([(bx - 1.4, by - 1.4), (bx - 0.2, by - 0.4)]), fill=(240, 232, 170, 255))


def shroudweed(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (40, 216, 220, 246))
    d = ImageDraw.Draw(im)
    top = (128 + rnd.uniform(-10, 10), rnd.uniform(36, 60))
    # the broken spar, splintered at the top
    sx = top[0]
    d.polygon(sc([(sx - 7, 236), (sx - 5, top[1] + 6), (sx - 2, top[1] - 4), (sx + 1, top[1] + 4), (sx + 4, top[1] - 6), (sx + 6, top[1] + 8), (sx + 7, 236)]), fill=WOOD, outline=OL)
    for k in range(4): d.line(sc([(sx - 3 + k * 2, top[1] + 14), (sx - 3 + k * 2, 230)]), fill=WOODD, width=lw(0.7))
    d.rectangle(sc([(sx - 8, top[1] + 30), (sx + 8, top[1] + 36)]), fill=WOODD, outline=OL)     # an iron band
    # the shrouds down to the floor either side, and the ratlines across them
    for side in (-1, 1):
        a = (sx + side * 4, top[1] + 32)
        b1 = (sx + side * rnd.uniform(50, 70), 234)
        b2 = (sx + side * rnd.uniform(26, 40), 236)
        for b in (b1, b2):
            d.line(sc([a, b]), fill=OL, width=lw(3.0)); d.line(sc([a, b]), fill=ROPE, width=lw(1.8))
        for k in range(1, 7):
            t = k / 7.0
            p = (a[0] + (b1[0] - a[0]) * t, a[1] + (b1[1] - a[1]) * t)
            q = (a[0] + (b2[0] - a[0]) * t, a[1] + (b2[1] - a[1]) * t)
            d.line(sc([p, q]), fill=OL, width=lw(2.4)); d.line(sc([p, q]), fill=ROPED, width=lw(1.2))
        # the weed climbing the shroud, thickest low down
        for k in range(rnd.randint(5, 7)):
            t = rnd.uniform(0.25, 0.95)
            p = (a[0] + (b1[0] - a[0]) * t, a[1] + (b1[1] - a[1]) * t)
            ang = rnd.choice((-1, 1)) * rnd.uniform(0.6, 1.4) + (math.pi if side < 0 else 0) * 0 - math.pi / 2 + side * 0.5
            frond(d, rnd, p, ang, rnd.uniform(16, 26) * (0.6 + t * 0.6))
        for k in range(rnd.randint(2, 4)):
            t = rnd.uniform(0.4, 0.95)
            p = (a[0] + (b2[0] - a[0]) * t, a[1] + (b2[1] - a[1]) * t)
            frond(d, rnd, p, -math.pi / 2 + rnd.uniform(-0.8, 0.8), rnd.uniform(12, 20))
    # a clump at the foot of the spar
    for k in range(5):
        frond(d, rnd, (sx + rnd.uniform(-10, 10), 232), -math.pi / 2 + rnd.uniform(-1.0, 1.0), rnd.uniform(18, 30))
    bubbles(d, rnd, 3, (60, 30, 196, 140))
    return im


def shroudweed_harvest():
    rnd = random.Random(5611)
    im = new(128)
    shadow(im, (14, 90, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    pts = []
    for k in range(34):                                                   # a heap of picked bladders, like big capers
        x = 64 + rnd.gauss(0, 16); y = 84 + rnd.gauss(0, 6) - max(0, 18 - abs(x - 64)) * 0.7
        pts.append((y, x))
    for (y, x) in sorted(pts):
        r = rnd.uniform(4.2, 5.6)
        c = rnd.choice((SWL, (176, 164, 82, 255), (150, 140, 64, 255)))
        d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=c, outline=OL)
        d.ellipse(sc([(x - r * 0.5, y - r * 0.55), (x - r * 0.05, y - r * 0.15)]), fill=(240, 232, 170, 255))
    for k in range(3): frond(d, rnd, (30 + k * 30, 100), -0.3 + k * 0.2, 14)
    return im


# ---------------- chainbloom: a crook-headed stalk off a dark bulb, hung with chains of violet light that sway
VI, VID, VIL = (176, 112, 240), (96, 56, 150), (236, 210, 255)
STK, STKD = (60, 52, 84, 255), (36, 30, 52, 255)


def chain(im, top, n, rnd, sway):
    """A chain of glowing links let down from top: links alternately face-on and edge-on, smaller towards the end."""
    g = new(256); gd = ImageDraw.Draw(g)
    l = new(256); ld = ImageDraw.Draw(l)
    x, y = top
    for i in range(n):
        r = 4.6 - 2.2 * i / max(1, n)
        x += sway * (i / float(n)) * 0.6 + math.sin(i * 0.9) * 0.6
        if i % 2 == 0:
            box = [(x - r * 0.7, y), (x + r * 0.7, y + r * 2.0)]
            ld.ellipse(sc(box), outline=OL, width=lw(3.2))
            ld.ellipse(sc(box), outline=VI + (255,), width=lw(2.0))
            ld.ellipse(sc([(x - r * 0.3, y + r * 0.4), (x + r * 0.3, y + r * 1.6)]), outline=VIL + (200,), width=lw(0.7))
        else:
            ld.line(sc([(x, y - r * 0.2), (x, y + r * 2.0)]), fill=OL, width=lw(3.2))
            ld.line(sc([(x, y - r * 0.2), (x, y + r * 2.0)]), fill=VIL + (255,), width=lw(1.6))
        gd.ellipse(sc([(x - r * 2.6, y - r * 0.6), (x + r * 2.6, y + r * 2.6)]), fill=VI + (95,))
        y += r * 1.6
    # a bead of light at the end
    gd.ellipse(sc([(x - 6, y - 2), (x + 6, y + 10)]), fill=VIL + (170,))
    ld.ellipse(sc([(x - 2.6, y), (x + 2.6, y + 5.2)]), fill=VIL + (255,), outline=OL)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(4.0 * S)))
    im.alpha_composite(l)


def chainbloom(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (60, 220, 196, 246))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(108, 214), (148, 240)]), fill=STK, outline=OL)       # the bulb
    d.ellipse(sc([(116, 218), (128, 226)]), fill=(90, 80, 120, 255))
    stalks = rnd.randint(2, 3)
    for k in range(stalks):
        side = (-1 if k % 2 == 0 else 1) * (1 if k < 2 else 0.4)
        h = rnd.uniform(150, 196) * (1 if k < 2 else 0.75)
        bx = 128 + side * 6
        top = (bx + side * rnd.uniform(14, 26), 226 - h)
        hook = (top[0] + side * rnd.uniform(20, 32), top[1] + rnd.uniform(6, 14))
        st = spline([(bx, 226), (bx + side * 4, 226 - h * 0.5), top, hook], 12)
        d = ImageDraw.Draw(im)
        d.line(sc(st), fill=OL, width=lw(5.0)); d.line(sc(st), fill=STK, width=lw(3.2))
        d.line(sc(st), fill=(110, 96, 150, 255), width=lw(0.8))
        # leaves, thin and dark, low on the stalk
        for i in (len(st) // 6, len(st) // 3):
            p = st[i]
            leaf(d, p, -math.pi / 2 - side * 0.9, 26, 5.4, (92, 78, 128, 255), (150, 130, 190, 255))
            leaf(d, (p[0], p[1] + 8), -math.pi / 2 + side * 0.7, 20, 4.6, (80, 68, 112, 255), (150, 130, 190, 255))
        chain(im, hook, rnd.randint(9, 13), rnd, rnd.uniform(-4, 4))
        # a shorter chain from partway along the crook
        mid = st[int(len(st) * 0.82)]
        chain(im, (mid[0], mid[1] + 2), rnd.randint(5, 8), rnd, rnd.uniform(-3, 3))
    d = ImageDraw.Draw(im)
    for k in range(8):
        x, y = rnd.uniform(50, 206), rnd.uniform(30, 200)
        d.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=VIL + (200,))
    return im


def chainbloom_harvest():
    rnd = random.Random(5612)
    im = new(128)
    shadow(im, (14, 88, 116, 116), 128, 90, 2)
    g = new(128); gd = ImageDraw.Draw(g); l = new(128); ld = ImageDraw.Draw(l)
    for k in range(5):                                                    # cut lengths of chain coiled in a little heap
        cx, cy = 64 + rnd.uniform(-22, 22), 82 + rnd.uniform(-8, 8)
        for i in range(14):
            a = i * 0.5 + k
            r = 4 + i * 0.9
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.45
            if i % 2 == 0:
                ld.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), outline=OL, width=lw(2.4))
                ld.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), outline=VI + (255,), width=lw(1.3))
            else:
                ld.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=VIL + (255,), outline=OL)
            gd.ellipse(sc([(x - 5, y - 4), (x + 5, y + 4)]), fill=VI + (90,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(3 * S)))
    im.alpha_composite(l)
    return im


# ---------------- spinewort: pale jointed stalks like backbones standing up among the bones, with paired rib-fronds
BONE, BONED, BONEL = (226, 214, 188, 255), (160, 146, 120, 255), (248, 242, 226, 255)
RIB = (236, 196, 190, 220)


def backbone(d, rnd, base, h, lean, w0=6.0):
    pts = spline([base, (base[0] + lean * 0.4, base[1] - h * 0.5), (base[0] + lean, base[1] - h)], 10)
    n = len(pts)
    # paired rib-fronds first, behind the column, curving up and out
    for i in range(3, n - 2, 3):
        p = pts[i]; t = i / float(n)
        L = (24 - 14 * t) * rnd.uniform(0.85, 1.15)
        for s in (-1, 1):
            rib = spline([p, (p[0] + s * L * 0.6, p[1] - L * 0.15), (p[0] + s * L * 0.95, p[1] - L * 0.65)], 6)
            d.line(sc(rib), fill=OL, width=lw(3.6)); d.line(sc(rib), fill=RIB, width=lw(2.0))
            d.ellipse(sc([(rib[-1][0] - 1.5, rib[-1][1] - 1.5), (rib[-1][0] + 1.5, rib[-1][1] + 1.5)]), fill=(250, 220, 214, 255), outline=OL)
    d.line(sc(pts), fill=OL, width=lw(4.6)); d.line(sc(pts), fill=BONED, width=lw(3.0))
    # the vertebrae, a rounded block at each joint, smaller to the top, a little spur out either side
    for i in range(0, n, 2):
        p = pts[i]; t = i / float(n)
        w = w0 * (1 - 0.6 * t); hh = 3.4 - 1.2 * t
        d.line(sc([(p[0] - w - 2.4, p[1] + 0.6), (p[0] + w + 2.4, p[1] - 0.6)]), fill=OL, width=lw(2.4))
        d.line(sc([(p[0] - w - 2.2, p[1] + 0.6), (p[0] + w + 2.2, p[1] - 0.6)]), fill=BONED, width=lw(1.2))
        d.rounded_rectangle(sc([(p[0] - w, p[1] - hh), (p[0] + w, p[1] + hh)]), radius=int(2 * S), fill=BONE, outline=OL, width=lw(0.9))
        d.line(sc([(p[0] - w * 0.6, p[1] - hh * 0.4), (p[0] + w * 0.3, p[1] - hh * 0.4)]), fill=BONEL, width=lw(0.8))
    tx, ty = pts[-1]
    d.ellipse(sc([(tx - 3.2, ty - 4.2), (tx + 3.2, ty + 2)]), fill=(250, 220, 214, 255), outline=OL)   # the soft growing tip


def spinewort(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (44, 218, 214, 246))
    d = ImageDraw.Draw(im)
    for k in range(5):                                                    # old bone shards and grit round the foot
        x, y = 128 + rnd.uniform(-70, 70), 232 + rnd.uniform(-3, 6)
        L = rnd.uniform(8, 16); a = rnd.uniform(-0.4, 0.4)
        d.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=OL, width=lw(4.4))
        d.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=BONED, width=lw(2.8))
    n = rnd.randint(3, 4)
    order = sorted(range(n), key=lambda k: -abs(k - (n - 1) / 2.0))
    for k in order:
        x = 128 + (k - (n - 1) / 2.0) * 22 + rnd.uniform(-4, 4)
        h = rnd.uniform(120, 190) * (1 - abs(k - (n - 1) / 2.0) * 0.18)
        backbone(d, rnd, (x, 232), h, (k - (n - 1) / 2.0) * 16 + rnd.uniform(-8, 8))
    bubbles(d, rnd, 3, (60, 30, 196, 140))
    return im


def spinewort_harvest():
    rnd = random.Random(5613)
    im = new(128)
    shadow(im, (14, 90, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(4):                                                    # a bundle of cut stalks, laid aslant, tied in the middle
        a = (22 + k * 5, 98 - k * 7); b = (104 + k * 3, 54 - k * 5)
        pts = [(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t) for t in [i / 10.0 for i in range(11)]]
        d.line(sc(pts), fill=OL, width=lw(6.4)); d.line(sc(pts), fill=BONE, width=lw(4.6))
        for i, p in enumerate(pts[1:-1]):                                 # the joints, each a raised ring with a spur
            d.ellipse(sc([(p[0] - 3.4, p[1] - 3.4), (p[0] + 3.4, p[1] + 3.4)]), fill=BONEL, outline=OL, width=lw(0.8))
            if i % 2 == 0:
                d.line(sc([p, (p[0] - 2, p[1] - 7)]), fill=OL, width=lw(2.6)); d.line(sc([p, (p[0] - 2, p[1] - 7)]), fill=RIB, width=lw(1.4))
        d.ellipse(sc([(b[0] - 3.4, b[1] - 4), (b[0] + 3.4, b[1] + 3)]), fill=(250, 220, 214, 255), outline=OL)
    d.polygon(sc([(56, 62), (64, 58), (78, 92), (70, 96)]), fill=SW, outline=OL)      # a tie of bladder weed
    return im


for i, L in enumerate('ABC'):
    save_plant(shroudweed(5614 + i), 'Shroudweed', L)
    save_plant(chainbloom(5617 + i), 'Chainbloom', L)
    save_plant(spinewort(5620 + i), 'Spinewort', L)
save_harvest(shroudweed_harvest(), 'Shroudweed')
save_harvest(chainbloom_harvest(), 'Chainbloom')
save_harvest(spinewort_harvest(), 'Spinewort')
print('ok')
