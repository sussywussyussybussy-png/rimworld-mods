# The Groundskeeper (PitGroundskeeper.cs), the drowned garden's leviathan: a decorator crab the size of a garden shed,
# its broad orange-brown carapace dressed all over in clipped green topiary (a peacock, two balls, a little arch), an
# urn lodged among it and the sundial's bronze face stuck on the shell like a shield, two great claws like shears and
# long jointed legs; its topiary peacock in its urn as a trophy (OS_PitGroundskeeperTopiary), and its two dishes, dressed
# groundskeeper (white and brown meat in a piece of shell with a stripe of egg and parsley) and claw sashimi (long
# translucent strands over shaved ice in the claw's half-shell, a dab of green horseradish).
#   python art_groundskeeper.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

CR, CRD, CRL = (204, 110, 66, 255), (140, 66, 40, 255), (240, 170, 120, 255)
HG, HGD, HGL = (70, 140, 64, 255), (36, 90, 40, 255), (130, 196, 110, 255)
BRZ, BRZD = (200, 160, 80, 255), (130, 96, 40, 255)
STONE, STONED = (200, 196, 182, 255), (140, 136, 124, 255)


def leg(d, pts, col, dark, w):
    d.line(sc(pts), fill=OL, width=int((w + 1.4) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')
    for p in pts[1:-1]:
        d.ellipse(sc([(p[0] - w * 0.7, p[1] - w * 0.7), (p[0] + w * 0.7, p[1] + w * 0.7)]), fill=dark, outline=OL)


def bush(d, cx, cy, r, rnd, col=HG, dark=HGD, light=HGL):
    """A clipped ball of topiary: a round of leafy bumps, shaded, with little leaf ticks over it."""
    pts = blob(cx, cy, r, r, 40, wob=lambda a: 1.0 + 0.06 * math.sin(a * 9 + cx))
    d.polygon(sc(pts), fill=col, outline=OL)
    d.chord(sc([(cx - r * 0.9, cy - r * 0.2), (cx + r * 0.9, cy + r * 0.95)]), 0, 180, fill=dark)
    d.ellipse(sc([(cx - r * 0.55, cy - r * 0.7), (cx - r * 0.05, cy - r * 0.25)]), fill=light)
    for _ in range(int(r * 1.4)):
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(0, r * 0.85)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
        d.line(sc([(x, y), (x + 1.4, y - 1.2)]), fill=light if y < cy else HG, width=max(1, int(0.8 * S)))


def peacock(d, x, y, s, rnd):
    """A topiary peacock: a fanned tail of clipped weed behind a small round body and a neck and a little crested head."""
    tail = [(x + math.cos(a) * 26 * s, y - 4 * s + math.sin(a) * 22 * s) for a in [math.pi + k * math.pi / 10 for k in range(11)]]
    d.polygon(sc([(x, y)] + tail), fill=HG, outline=OL)
    for k in range(1, 10):
        a = math.pi + k * math.pi / 10
        d.line(sc([(x, y), (x + math.cos(a) * 24 * s, y - 4 * s + math.sin(a) * 20 * s)]), fill=HGD, width=max(1, int(0.9 * S)))
        d.ellipse(sc([(x + math.cos(a) * 19 * s - 1.6, y - 4 * s + math.sin(a) * 16 * s - 1.6), (x + math.cos(a) * 19 * s + 1.6, y - 4 * s + math.sin(a) * 16 * s + 1.6)]), fill=HGL)
    d.ellipse(sc([(x - 7 * s, y - 6 * s), (x + 7 * s, y + 6 * s)]), fill=HG, outline=OL)
    d.polygon(sc([(x + 3 * s, y - 4 * s), (x + 8 * s, y - 18 * s), (x + 11 * s, y - 18 * s), (x + 7 * s, y - 3 * s)]), fill=HG, outline=OL)
    d.ellipse(sc([(x + 6 * s, y - 24 * s), (x + 13 * s, y - 17 * s)]), fill=HG, outline=OL)
    for k in range(3): d.line(sc([(x + 9 * s, y - 23 * s), (x + (7 + k * 2) * s, y - 29 * s)]), fill=HGD, width=max(1, int(0.8 * S)))
    d.polygon(sc([(x + 13 * s, y - 21 * s), (x + 17 * s, y - 20 * s), (x + 13 * s, y - 19 * s)]), fill=HGD)


def urn(d, x, y, s):
    d.polygon(sc([(x - 7 * s, y - 10 * s), (x + 7 * s, y - 10 * s), (x + 5 * s, y + 2 * s), (x + 3 * s, y + 6 * s), (x - 3 * s, y + 6 * s), (x - 5 * s, y + 2 * s)]), fill=STONE, outline=OL)
    d.rectangle(sc([(x - 8 * s, y - 12 * s), (x + 8 * s, y - 9 * s)]), fill=STONE, outline=OL)
    d.line(sc([(x - 5 * s, y - 4 * s), (x + 5 * s, y - 4 * s)]), fill=STONED, width=max(1, int(0.8 * S)))


def sundial(d, x, y, r):
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=BRZ, outline=OL, width=max(1, int(1 * S)))
    d.ellipse(sc([(x - r * 0.8, y - r * 0.64), (x + r * 0.8, y + r * 0.64)]), outline=BRZD, width=max(1, int(0.8 * S)))
    for k in range(12):
        a = k * math.pi / 6
        d.line(sc([(x + math.cos(a) * r * 0.62, y + math.sin(a) * r * 0.5), (x + math.cos(a) * r * 0.78, y + math.sin(a) * r * 0.62)]), fill=BRZD, width=max(1, int(0.8 * S)))
    d.polygon(sc([(x - r * 0.1, y), (x + r * 0.5, y - r * 0.5), (x + r * 0.5, y - r * 0.38), (x + r * 0.1, y + r * 0.05)]), fill=BRZD, outline=OL)


def gk_side(rnd):
    im = new()
    cx, cy = 108, 128
    lay = new(); ld = ImageDraw.Draw(lay)
    for far in (1, 0):                                                    # the long legs, far ones darker
        for k in range(4):
            bx = cx - 34 + k * 18 + (5 if far else 0)
            span = (-1 if k < 2 else 1) * (30 + abs(k - 1.5) * 14)
            knee = (bx + span * 0.55, cy - 14 - (6 if far else 0))
            foot = (bx + span * 0.95, cy + 54 - (6 if far else 0))
            leg(ld, [(bx, cy + 6), knee, foot], CRD if far else CR, CRD, 4.4)
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    # the great claws, out in front, like shears: a thick arm and two long blades, a little open
    for (dy, open_) in ((10, 0.18), (-2, 0.26)):
        leg(d, [(cx + 30, cy + dy), (cx + 52, cy + dy + 8), (cx + 70, cy + dy - 2)], CR, CRD, 7)
        hx, hy = cx + 72, cy + dy - 2
        for s in (-1, 1):
            a = -0.1 + s * open_
            tip = (hx + math.cos(a) * 34, hy + math.sin(a) * 34)
            d.polygon(sc([(hx, hy - 4), (tip[0], tip[1] - 1.6 * s), (tip[0], tip[1] + 1.6 * s), (hx, hy + 4)]), fill=CRL if s < 0 else CR, outline=OL)
            for k in range(4):
                t = 0.35 + k * 0.15
                px, py = hx + (tip[0] - hx) * t, hy + (tip[1] - hy) * t
                d.polygon(sc([(px - 1.6, py), (px, py + s * 3.4), (px + 1.6, py)]), fill=(250, 240, 220, 255))
    # the carapace: broad and low, knobbly
    car = blob(cx, cy, 46, 26, 80, wob=lambda a: 1.0 + 0.04 * math.sin(a * 11))
    c = new(); ImageDraw.Draw(c).polygon(sc(car), fill=CR)
    im.alpha_composite(outlined(c, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 40, cy - 24), (cx + 20, cy - 4)]), fill=CRL); sd.ellipse(sc([(cx - 40, cy + 6), (cx + 50, cy + 30)]), fill=CRD)
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), car))
    d = ImageDraw.Draw(im)
    for _ in range(18):
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(0.2, 0.85)
        x, y = cx + math.cos(a) * 44 * rr, cy + math.sin(a) * 24 * rr
        d.ellipse(sc([(x - 1.8, y - 1.6), (x + 1.8, y + 1.6)]), fill=CRL, outline=CRD)
    # the eyes on stalks at the front
    for (ex, ey) in ((cx + 36, cy - 22), (cx + 42, cy - 18)):
        d.line(sc([(cx + 34, cy - 10), (ex, ey)]), fill=OL, width=int(3.4 * S)); d.line(sc([(cx + 34, cy - 10), (ex, ey)]), fill=CR, width=int(2 * S))
        d.ellipse(sc([(ex - 3, ey - 3), (ex + 3, ey + 3)]), fill=(20, 18, 20, 255), outline=OL)
    # the garden on its back: the sundial on the front like a shield, an urn, two balls, the arch and the peacock
    sundial(d, cx + 26, cy + 2, 13)
    d.arc(sc([(cx - 44, cy - 52), (cx - 14, cy - 18)]), 180, 360, fill=OL, width=int(7.4 * S))
    d.arc(sc([(cx - 44, cy - 52), (cx - 14, cy - 18)]), 180, 360, fill=HG, width=int(5.6 * S))
    bush(d, cx - 8, cy - 26, 11, rnd)
    urn(d, cx + 10, cy - 24, 1.0)
    bush(d, cx + 10, cy - 40, 8, rnd)
    peacock(d, cx - 22, cy - 30, 1.15, rnd)
    bush(d, cx - 40, cy - 18, 8, rnd)
    for _ in range(10):                                                   # clippings drifting off it
        x, y = rnd.uniform(40, 170), rnd.uniform(40, 100)
        d.line(sc([(x, y), (x + 2.4, y - 1.6)]), fill=HGL, width=max(1, int(1 * S)))
    return im


def gk_top(rnd):
    im = new()
    cx, cy = 112, 120
    lay = new(); ld = ImageDraw.Draw(lay)
    for s in (-1, 1):
        for k in range(4):
            by = cy - 18 + k * 14
            leg(ld, [(cx + s * 40, by), (cx + s * 66, by - 10 + k * 3), (cx + s * 82, by + 16 + k * 4)], CR, CRD, 4.2)
        leg(ld, [(cx + s * 20, cy - 34), (cx + s * 30, cy - 58), (cx + s * 22, cy - 70)], CR, CRD, 6.4)
        for t in (-1, 1):                                                 # the shear blades of each claw
            ld.polygon(sc([(cx + s * 22 - 3, cy - 70), (cx + s * 22 + t * 6, cy - 104), (cx + s * 22 + t * 6 + 2, cy - 102), (cx + s * 22 + 3, cy - 70)]), fill=CRL if t < 0 else CR, outline=OL)
    im.alpha_composite(lay)
    car = blob(cx, cy, 42, 46, 80, wob=lambda a: 1.0 + 0.05 * math.sin(a * 9))
    c = new(); ImageDraw.Draw(c).polygon(sc(car), fill=CR)
    im.alpha_composite(outlined(c, 1.0))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 10 - 3, cy - 50), (cx + s * 10 + 3, cy - 44)]), fill=(20, 18, 20, 255), outline=OL)
    # the garden on its back from above: balls of topiary, the urn's round mouth, the peacock's fanned tail, the sundial's face
    sundial(d, cx, cy - 28, 11)
    for (x, y, r) in ((cx - 22, cy - 2, 12), (cx + 22, cy + 2, 11), (cx - 6, cy + 26, 13), (cx + 20, cy + 30, 8)):
        bush(d, x, y, r, rnd)
    d.ellipse(sc([(cx + 2, cy - 10), (cx + 18, cy + 4)]), fill=STONE, outline=OL)
    d.ellipse(sc([(cx + 5, cy - 7), (cx + 15, cy + 1)]), fill=(60, 50, 40, 255))
    fan = [(cx - 16 + math.cos(a) * 20, cy + 40 + math.sin(a) * 14) for a in [k * math.pi / 8 for k in range(9)]]
    d.polygon(sc([(cx - 16, cy + 40)] + fan), fill=HG, outline=OL)
    return im


def topiary_trophy():
    rnd = random.Random(9301)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(24, 106), (104, 124)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(40, 104), (88, 118)]), fill=STONE, outline=OL)                                      # the plinth
    d.rectangle(sc([(36, 100), (92, 105)]), fill=STONE, outline=OL)
    urn(d, 64, 92, 2.0)
    peacock(d, 60, 64, 1.6, rnd)
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def dressed():
    rnd = random.Random(9302)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 40), (120, 122)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    shell = blob(64, 78, 52, 36, 60, wob=lambda a: 1.0 + 0.04 * math.sin(a * 8))
    d.polygon(sc(shell), fill=CR, outline=OL)
    inner = blob(64, 78, 44, 29, 60)
    d.polygon(sc(inner), fill=(250, 236, 214, 255), outline=CRD)
    # brown meat down one side, white down the other, a stripe of egg and parsley between like a bed
    d.chord(sc([(20, 49), (108, 107)]), 90, 270, fill=(170, 120, 70, 255))
    for _ in range(30):
        x, y = rnd.uniform(26, 58), rnd.uniform(56, 100)
        d.ellipse(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 1.2)]), fill=(140, 96, 56, 255))
    for _ in range(30):
        x, y = rnd.uniform(70, 102), rnd.uniform(56, 100)
        d.line(sc([(x, y), (x + rnd.uniform(-4, 4), y + rnd.uniform(-1, 1))]), fill=(232, 220, 200, 255), width=max(1, int(0.8 * S)))
    d.rectangle(sc([(56, 52), (72, 104)]), fill=(250, 220, 90, 255))
    for _ in range(26):
        x, y = rnd.uniform(56, 72), rnd.uniform(52, 104)
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=rnd.choice([(60, 140, 50, 255), (250, 250, 240, 255), (240, 200, 60, 255)]))
    for k in range(3):                                                    # a sprig of herbs on top
        d.line(sc([(64, 64), (60 + k * 5, 44)]), fill=HGD, width=max(1, int(1.2 * S)))
        d.ellipse(sc([(57 + k * 5, 40), (63 + k * 5, 46)]), fill=HG, outline=OL)
    dsave(im, 'SignatureGroundskeeper')


def clawsashimi():
    rnd = random.Random(9303)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 44), (122, 122)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    claw = [(10, 84), (30, 60), (70, 50), (114, 58), (118, 70), (80, 100), (30, 106)]
    d.polygon(sc(spline(claw + [claw[0]], 6)), fill=CR, outline=OL)
    ice = [(18, 84), (34, 66), (70, 58), (106, 64), (110, 70), (78, 94), (32, 98)]
    d.polygon(sc(spline(ice + [ice[0]], 6)), fill=(226, 240, 248, 255), outline=(170, 200, 214, 255))
    for _ in range(40):
        x, y = rnd.uniform(26, 104), rnd.uniform(62, 94)
        d.line(sc([(x, y), (x + 2, y - 1)]), fill=(255, 255, 255, 255), width=max(1, int(0.8 * S)))
    for k in range(7):                                                    # the long translucent strands of claw meat
        y0 = 66 + k * 3.6
        pts = spline([(28 + k * 2, y0 + 6), (60, y0 - 2 + math.sin(k) * 2), (96 - k * 2, y0 - 6)], 8)
        d.line(sc(pts), fill=OL, width=int(4 * S))
        d.line(sc(pts), fill=(252, 236, 228, 235), width=int(2.6 * S))
        d.line(sc([(p[0], p[1] - 0.6) for p in pts]), fill=(240, 150, 140, 255), width=max(1, int(0.7 * S)))
    d.ellipse(sc([(96, 70), (108, 80)]), fill=(150, 200, 90, 255), outline=OL)                         # a dab of green horseradish
    d.ellipse(sc([(99, 72), (103, 75)]), fill=(200, 236, 150, 255))
    dsave(im, 'SignatureGroundskeeperClaw')


save_all('Fish_Pit_Groundskeeper', gk_side(random.Random(9300)), gk_top(random.Random(9300)))
topiary_trophy().save(os.path.join(T, 'Cesspit', 'PitGroundskeeperTopiary.png'))
dressed()
clawsashimi()
print('ok')
