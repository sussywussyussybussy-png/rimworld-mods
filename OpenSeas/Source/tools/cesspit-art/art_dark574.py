# Round 574 of the perfect cesspit: the pressing dark's chalk arrows, air pockets and crayfish feelers
# (PitPlacesG.cs, the end of DarkLayout).
#   ChalkArrows   a patch of dark rock with white chalk on it: an arrow back to the hole, a tally, initials, an arrow
#                 crossed out and drawn the other way
#   AirPocket     a silver mirror of trapped air seen from below, wobbling, with a scratched line at its edge
#   FeelerHoles   a run of thumb-wide holes in a strip of wall, a pair of long white feelers waving out of each
#   128x128 each, drawn at 4x and brought down.
#   python art_dark574.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (16, 18, 22, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def rockpatch(rnd, box, col=(56, 58, 64), a=230):
    l = new(); d = ImageDraw.Draw(l)
    x0, y0, x1, y1 = box
    pts = []
    for k in range(18):
        t = k / 18 * 2 * math.pi
        rx, ry = (x1 - x0) / 2, (y1 - y0) / 2
        f = rnd.uniform(0.86, 1.04)
        pts.append(((x0 + x1) / 2 + math.cos(t) * rx * f, (y0 + y1) / 2 + math.sin(t) * ry * f))
    d.polygon(sc(pts), fill=col + (a,))
    for _ in range(40):
        x, y = rnd.uniform(x0 + 6, x1 - 6), rnd.uniform(y0 + 6, y1 - 6)
        r = rnd.uniform(1, 3)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(col[0] - 12, col[1] - 12, col[2] - 10, a))
    return l.filter(ImageFilter.GaussianBlur(0.8 * S))


def chalkline(d, pts, w=2.2):
    d.line(sc(pts), fill=(236, 236, 228, 235), width=lw(w), joint='curve')


def chalk():
    rnd = random.Random(5741)
    im = new()
    im.alpha_composite(rockpatch(rnd, (10, 14, 118, 114)))
    d = ImageDraw.Draw(im)
    # the arrow back to the hole
    chalkline(d, [(26, 64), (84, 60)], 3)
    chalkline(d, [(70, 48), (86, 60), (72, 72)], 3)
    # an old arrow crossed out, pointing the other way
    chalkline(d, [(36, 92), (82, 94)], 1.6)
    chalkline(d, [(44, 86), (34, 92), (44, 100)], 1.6)
    chalkline(d, [(40, 84), (78, 104)], 1.4)
    chalkline(d, [(40, 104), (78, 84)], 1.4)
    # the tally, and initials
    for k in range(6):
        chalkline(d, [(28 + k * 6, 26), (30 + k * 6, 42)], 1.4)
    chalkline(d, [(26, 38), (64, 30)], 1.4)
    chalkline(d, [(78, 26), (78, 40), (88, 40)], 1.6)                 # L
    chalkline(d, [(94, 40), (94, 26), (102, 33), (110, 26), (110, 40)], 1.6)   # M
    for _ in range(30):                                                # chalk dust
        x, y = rnd.uniform(20, 108), rnd.uniform(20, 108)
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(230, 230, 222, 120))
    return im


def pocket():
    rnd = random.Random(5742)
    im = new()
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(10, 22), (118, 106)]), fill=(150, 160, 186, 90))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(7 * S)))
    l = new(); ld = ImageDraw.Draw(l)
    pts = []
    for k in range(40):
        t = k / 40 * 2 * math.pi
        f = 1 + 0.06 * math.sin(t * 5 + 1) + 0.04 * math.sin(t * 9)
        pts.append((64 + math.cos(t) * 44 * f, 64 + math.sin(t) * 30 * f))
    ld.polygon(sc(pts), fill=(176, 186, 204, 235))
    # the mirror: the dark below reflected back, brighter at the rim
    ld.ellipse(sc([(30, 42), (98, 86)]), fill=(120, 132, 156, 235))
    ld.ellipse(sc([(40, 50), (88, 78)]), fill=(84, 96, 120, 235))
    l = l.filter(ImageFilter.GaussianBlur(1.6 * S))
    im.alpha_composite(l)
    d = ImageDraw.Draw(im)
    d.line(sc(pts + [pts[0]]), fill=(230, 236, 246, 255), width=lw(1.4))
    for k in range(3):                                                 # the wobble
        d.arc(sc([(30 + k * 6, 44 + k * 4), (98 - k * 6, 84 - k * 4)]), 200 + k * 10, 330 - k * 10, fill=(220, 228, 240, 160), width=lw(0.9))
    for _ in range(6):                                                 # bubbles rising into it
        x, y, r = rnd.uniform(30, 98), rnd.uniform(96, 116), rnd.uniform(1, 2.4)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(210, 220, 236, 220), width=lw(0.7))
    # the scratched line at its edge, and a second, lower one
    d.line(sc([(100, 52), (112, 50)]), fill=(240, 240, 236, 255), width=lw(1.2))
    d.line(sc([(102, 60), (114, 59)]), fill=(240, 240, 236, 200), width=lw(1.0))
    return im


def feelers():
    rnd = random.Random(5743)
    im = new()
    # a strip of wall foot along the top, the holes in it
    l = new(); ld = ImageDraw.Draw(l)
    pts = [(4, 18)] + [(x, 40 + rnd.uniform(-4, 4)) for x in range(8, 124, 8)] + [(124, 18), (124, 0), (4, 0)]
    ld.polygon(sc(pts), fill=(52, 54, 60, 240))
    im.alpha_composite(l.filter(ImageFilter.GaussianBlur(0.8 * S)))
    d = ImageDraw.Draw(im)
    for k in range(6):
        x = 14 + k * 19 + rnd.uniform(-3, 3)
        y = 34 + rnd.uniform(-3, 3)
        d.ellipse(sc([(x - 4.5, y - 3.5), (x + 4.5, y + 3.5)]), fill=(14, 14, 18, 255), outline=(80, 82, 90, 255), width=lw(0.8))
        for s in (-1, 1):                                              # the two long white feelers
            L = rnd.uniform(46, 76)
            a0 = math.radians(90 + s * rnd.uniform(10, 40))
            bend = rnd.uniform(-0.9, 0.9)
            pp = []
            for i in range(12):
                t = i / 11
                a = a0 + bend * t
                pp.append((x + s * 1.2 + math.cos(a) * L * t, y + 2 + math.sin(a) * L * t))
            d.line(sc(pp), fill=OL, width=lw(1.6), joint='curve')
            d.line(sc(pp), fill=(236, 232, 222, 255), width=lw(0.8), joint='curve')
        if k % 2 == 0:                                                 # a pale claw tip at the mouth of some
            d.polygon(sc([(x - 2, y + 2), (x + 2, y + 2), (x + 3, y + 7), (x, y + 5), (x - 3, y + 7)]), fill=(226, 220, 206, 255), outline=OL)
    return im


save(chalk(), 'ChalkArrows')
save(pocket(), 'AirPocket')
save(feelers(), 'FeelerHoles')
print('ok')
