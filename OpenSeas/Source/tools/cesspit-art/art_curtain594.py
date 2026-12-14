# Round 594 of the perfect cesspit: the glowing curtain's fallen whale, squid egg masses, sunk diving bells and lost
# lamps (PitPlacesH.cs, the end of CurtainLayout).
#   FallenWhale   a whale fall from above: two curved rows of ribs out of the silt, the spine between, the skull at one
#                 end, all furred white and orange with mats and bone worms, glowing faint green
#   SquidEggMass  a sausage of clear jelly as long as a diver, packed with eggs, each a faint violet light
#   SunkDiveBell  an old brass diving bell on its side, its round window lit from inside, its cut cable trailing
#   LostLamp      a diver's hand lamp on the silt, still lit, its beam going off sideways
#   128x128 each, drawn at 4x and brought down.
#   python art_curtain594.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])
from PIL import ImageChops

BONE, BONED, BONEL = (222, 214, 196, 255), (160, 150, 130, 255), (246, 242, 230, 255)
MAT, MATO = (250, 250, 240, 230), (240, 140, 60, 230)


def spline(ps, n=8):
    out = []
    for i in range(len(ps) - 1):
        p0 = ps[max(0, i - 1)]; p1 = ps[i]; p2 = ps[i + 1]; p3 = ps[min(len(ps) - 1, i + 2)]
        for k in range(n):
            t = k / n
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t ** 3) for j in range(2)))
    out.append(ps[-1])
    return out


def blob(cx, cy, rx, ry, rnd, n=12, j=0.18):
    return [(cx + math.cos(t) * rx * rnd.uniform(1 - j, 1 + j), cy + math.sin(t) * ry * rnd.uniform(1 - j, 1 + j)) for t in [k * 2 * math.pi / n for k in range(n)]]


def furred(d, pts, w, rnd, n=6):
    # the mats and worms on a bone: white fur and orange tufts along it
    for _ in range(n):
        i = rnd.randint(0, len(pts) - 1); x, y = pts[i]
        for k in range(4):
            a = rnd.uniform(0, 2 * math.pi); L = rnd.uniform(1.5, 3.5)
            d.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=rnd.choice([MAT, MAT, MATO]), width=lw(0.8))


def whale():
    rnd = random.Random(5941)
    im = new()
    im.alpha_composite(rockpatch(rnd, (4, 18, 124, 120), (44, 40, 56)))
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(12, 30), (118, 110)]), fill=(110, 230, 150, 70))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(8 * S)))
    d = ImageDraw.Draw(im)
    spine = spline([(20, 72), (46, 68), (76, 70), (104, 76)], 8)
    # the ribs, two curved rows rising out of the silt either side of the spine
    for k in range(9):
        x = 32 + k * 7.5
        L = 30 - abs(k - 3) * 2.6
        for side in (-1, 1):
            pts = spline([(x, 70), (x + 3, 70 + side * L * 0.55), (x - 1, 70 + side * L)], 6)
            d.line(sc(pts), fill=OL, width=lw(4.2)); d.line(sc(pts), fill=BONE, width=lw(2.6))
            d.line(sc(pts[:4]), fill=BONEL, width=lw(1.0))
            furred(d, pts, 2.6, rnd, 2)
    # the spine, vertebra by vertebra
    for i in range(0, len(spine), 2):
        x, y = spine[i]; r = 3.2 - i / len(spine) * 1.4
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BONE, outline=OL)
        d.line(sc([(x, y - r), (x, y - r - 3)]), fill=BONED, width=lw(1.4))
    furred(d, spine, 3, rnd, 8)
    # the skull at the front end, long and flat, the jaw bones splayed
    sk = [(104, 66), (122, 70), (124, 78), (104, 86), (98, 78)]
    d.polygon(sc(sk), fill=BONE, outline=OL)
    d.ellipse(sc([(106, 70), (112, 76)]), fill=(60, 54, 60, 255), outline=OL)
    for side in (-1, 1):
        d.line(sc(spline([(102, 76 + side * 6), (114, 76 + side * 18), (124, 76 + side * 22)], 5)), fill=OL, width=lw(3.4))
        d.line(sc(spline([(102, 76 + side * 6), (114, 76 + side * 18), (124, 76 + side * 22)], 5)), fill=BONE, width=lw(2.0))
    # the worms' plumes, little red feathers along the bones, and the glow on top
    gl = new(); gld = ImageDraw.Draw(gl)
    for _ in range(40):
        x, y = rnd.uniform(28, 118), rnd.uniform(44, 100)
        gld.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(140, 255, 170, 90))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(1.5 * S)))
    d = ImageDraw.Draw(im)
    for _ in range(26):
        x, y = rnd.uniform(30, 104), rnd.uniform(46, 96)
        d.line(sc([(x, y), (x + rnd.uniform(-1, 1), y - 2.6)]), fill=(220, 60, 60, 255), width=lw(1.0))
    return im


def eggmass():
    rnd = random.Random(5942)
    im = new()
    g = new(); gd = ImageDraw.Draw(g)
    body = spline([(14, 70), (34, 56), (66, 58), (98, 52), (116, 62), (110, 78), (80, 80), (46, 84), (18, 82), (14, 70)], 6)
    gd.polygon(sc(body), fill=(190, 120, 255, 90))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(5 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=(220, 210, 240, 110), outline=(170, 150, 210, 230))
    l = new(); ld = ImageDraw.Draw(l)
    for _ in range(300):   # the eggs, each with its tiny squid
        x, y = rnd.uniform(16, 116), rnd.uniform(52, 84)
        r = rnd.uniform(1.4, 2.2)
        ld.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 226, 250, 170), outline=(180, 160, 220, 200))
        ld.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=rnd.choice([(200, 140, 255, 255), (150, 90, 230, 255), (255, 200, 255, 255)]))
    mask = new(); ImageDraw.Draw(mask).polygon(sc(body), fill=(255, 255, 255, 255))
    l.putalpha(ImageChops.multiply(l.split()[3], mask.split()[3]))
    im.alpha_composite(l)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(24, 64), (56, 58), (96, 56)], 6)), fill=(255, 255, 255, 170), width=lw(1.6))   # the jelly's shine
    return im


def bell():
    rnd = random.Random(5943)
    im = new()
    im.alpha_composite(rockpatch(rnd, (12, 80, 120, 120), (50, 46, 60)))
    d = ImageDraw.Draw(im)
    # the cut cable trailing off, coiled on the silt
    d.line(sc(spline([(30, 60), (18, 70), (14, 88), (28, 100), (44, 96), (40, 110)], 6)), fill=OL, width=lw(3.4))
    d.line(sc(spline([(30, 60), (18, 70), (14, 88), (28, 100), (44, 96), (40, 110)], 6)), fill=(140, 120, 90, 255), width=lw(2.0))
    # the bell on its side: a dome, its mouth to the right
    BR, BRD, BRL = (184, 140, 70, 255), (110, 80, 36, 255), (236, 204, 130, 255)
    body = [(34, 52), (50, 36), (80, 32), (104, 38), (106, 92), (80, 98), (50, 94), (34, 80)]
    d.polygon(sc(spline(body + [body[0]], 6)), fill=BR, outline=OL)
    d.polygon(sc([(98, 34), (110, 34), (112, 96), (98, 96)]), fill=BRD, outline=OL)   # the rim of its mouth
    for k in range(3):   # the bands and their rivets
        x = 52 + k * 16
        d.line(sc([(x, 36 + (2 - k) * 0.5), (x + 2, 96)]), fill=BRD, width=lw(2.2))
        for y in range(40, 96, 8): d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=BRL)
    d.line(sc([(42, 50), (60, 38), (90, 36)]), fill=BRL, width=lw(1.6))
    for _ in range(12):   # the verdigris
        x, y = rnd.uniform(40, 100), rnd.uniform(40, 92)
        d.ellipse(sc([(x - 2, y - 1.4), (x + 2, y + 1.4)]), fill=(90, 160, 130, 200))
    # the round window, still lit
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(56, 50), (84, 78)]), fill=(255, 200, 120, 160))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(62, 56), (78, 72)]), fill=BRD, outline=OL)
    d.ellipse(sc([(64, 58), (76, 70)]), fill=(255, 220, 150, 255))
    d.line(sc([(66, 61), (70, 59)]), fill=(255, 255, 230, 255), width=lw(1.2))
    # the lifting eye at its top, where the cable was
    d.ellipse(sc([(26, 56), (36, 66)]), outline=OL, width=lw(3.2)); d.ellipse(sc([(26, 56), (36, 66)]), outline=BRD, width=lw(1.8))
    return im


def lamp():
    rnd = random.Random(5944)
    im = new()
    # the beam going off sideways along the silt
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc([(62, 66), (124, 40), (126, 98)]), fill=(255, 230, 170, 120))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(5 * S)))
    im.alpha_composite(rockpatch(rnd, (20, 60, 76, 92), (56, 52, 64), 160))
    d = ImageDraw.Draw(im)
    # the lamp on its side: a brass body, a glass face, a handle
    d.rounded_rectangle(sc([(30, 58), (62, 78)]), radius=4 * S, fill=(176, 132, 64, 255), outline=OL, width=lw(1.4))
    d.line(sc([(32, 62), (58, 62)]), fill=(232, 200, 130, 255), width=lw(1.2))
    d.ellipse(sc([(58, 56), (70, 80)]), fill=(255, 236, 180, 255), outline=OL)
    d.ellipse(sc([(61, 61), (66, 68)]), fill=(255, 255, 240, 255))
    d.arc(sc([(34, 44), (56, 66)]), 180, 360, fill=OL, width=lw(3.2)); d.arc(sc([(34, 44), (56, 66)]), 180, 360, fill=(120, 90, 50, 255), width=lw(1.8))
    return im


save(whale(), 'FallenWhale')
save(eggmass(), 'SquidEggMass')
save(bell(), 'SunkDiveBell')
save(lamp(), 'LostLamp')
