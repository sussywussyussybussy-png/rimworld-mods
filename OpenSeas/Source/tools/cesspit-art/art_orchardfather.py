# The Orchard Father (leviathan 46, the egg orchard, 14 Dec): a sea spider as tall as the egg trees, a narrow pale
# body in four segments on eight long grey knobbly legs that look like the orchard's bare trees, a long ringed
# proboscis in front, a little tower of eyes on his head, and slung under him on two short egg-carrying legs, great
# balls of pink eggs in jelly. Also his head and proboscis on a stand of his own leg joints, with a ball of his eggs
# under a glass dome (OS_PitOrchardFatherHead), and his two dishes: orchard father legs, steamed (long white lengths of
# leg meat on crushed ice with ponzu and grated daikon, cracked shell beside) and orchard father roe gunkan (pink roe
# heaped on rice in bands of nori on a board).
#   python art_orchardfather.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

LG, LGD, LGL = (204, 198, 188, 255), (140, 134, 126, 255), (236, 232, 224, 255)
FAR, FARD = (150, 144, 136, 255), (104, 98, 92, 255)
EGG, EGGD, EGGL = (244, 140, 156, 255), (190, 80, 100, 255), (255, 214, 220, 255)
JEL = (255, 210, 220, 110)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def leg(d, pts, w, col, dark, light, rnd, knobs=True):
    """A long jointed leg through pts (body end first): thick outline, fill, a light edge, knobs at the joints and bumps
    along it like the bark of a bare tree, and a hooked claw at the tip."""
    sp = []
    for i in range(len(pts) - 1):
        a, b = pts[i], pts[i + 1]
        for k in range(8):
            t = k / 8.0
            sp.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
    sp.append(pts[-1])
    n = len(sp)
    for i in range(n - 1):
        ww = w * (1.0 - 0.55 * i / n)
        d.line(sc([sp[i], sp[i + 1]]), fill=OL, width=lw(ww + 1.8))
    for i in range(n - 1):
        ww = w * (1.0 - 0.55 * i / n)
        d.line(sc([sp[i], sp[i + 1]]), fill=col, width=lw(ww))
    for i in range(n - 1):
        ww = w * (1.0 - 0.55 * i / n)
        dx, dy = sp[i + 1][0] - sp[i][0], sp[i + 1][1] - sp[i][1]
        m = math.hypot(dx, dy) or 1
        ox, oy = -dy / m * ww * 0.22, dx / m * ww * 0.22
        d.line(sc([(sp[i][0] + ox, sp[i][1] + oy), (sp[i + 1][0] + ox, sp[i + 1][1] + oy)]), fill=light, width=lw(max(0.6, ww * 0.2)))
    for j, (x, y) in enumerate(pts[1:-1]):   # the knobbly joints
        r = w * (0.75 - 0.1 * j)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=dark, outline=OL)
        d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x, y - r * 0.1)]), fill=light)
    if knobs:
        for _ in range(int(n * 0.6)):
            i = rnd.randint(2, n - 4); x, y = sp[i]; r = w * (1.0 - 0.55 * i / n) * rnd.uniform(0.25, 0.4)
            d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=dark)
    tx, ty = pts[-1]; px, py = pts[-2]
    a = math.atan2(ty - py, tx - px)
    d.line(sc([(tx, ty), (tx + math.cos(a + 0.9) * 5, ty + math.sin(a + 0.9) * 5)]), fill=OL, width=lw(2.0))


def eggball(im, cx, cy, r, rnd):
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - r * 1.15, cy - r * 1.15), (cx + r * 1.15, cy + r * 1.15)]), fill=JEL)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=EGGD, outline=OL)
    pts = []
    for _ in range(int(r * r * 0.9)):
        a = rnd.uniform(0, 2 * math.pi); rr = r * math.sqrt(rnd.uniform(0, 1)) * 0.86
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr))
    pts.sort(key=lambda q: q[1])
    for x, y in pts:
        e = rnd.uniform(1.6, 2.4)
        d.ellipse(sc([(x - e, y - e), (x + e, y + e)]), fill=EGG, outline=EGGD)
        d.ellipse(sc([(x - e * 0.5, y - e * 0.6), (x - e * 0.05, y - e * 0.15)]), fill=EGGL)


def proboscis(d, base, ang, L, W):
    ca, sa = math.cos(ang), math.sin(ang)
    P = lambda u, v: (base[0] + u * ca - v * sa, base[1] + u * sa + v * ca)
    pts = [P(0, -W)] + [P(L * t, -W * (1 - 0.35 * t)) for t in (0.3, 0.7, 1.0)] + [P(L + W * 0.6, 0)] + [P(L * t, W * (1 - 0.35 * t)) for t in (1.0, 0.7, 0.3)] + [P(0, W)]
    d.polygon(sc(spline(pts, 4)), fill=LG, outline=OL)
    for k in range(1, 6):   # the rings
        u = L * k / 6.0; v = W * (1 - 0.35 * k / 6.0)
        d.line(sc([P(u, -v), P(u + 1.5, 0), P(u, v)]), fill=LGD, width=lw(1.0))
    d.line(sc([P(2, -W * 0.5), P(L * 0.9, -W * 0.35)]), fill=LGL, width=lw(1.2))
    tx, ty = P(L + W * 0.6, 0)
    d.ellipse(sc([(tx - 1.6, ty - 1.6), (tx + 1.6, ty + 1.6)]), fill=(60, 40, 44, 255))   # the mouth at its tip


def eyetower(d, x, y, h, s=1.0):
    d.polygon(sc([(x - 3 * s, y), (x - 2 * s, y - h), (x + 2 * s, y - h), (x + 3 * s, y)]), fill=LG, outline=OL)
    for k in (-1, 1):
        d.ellipse(sc([(x + k * 1.6 * s - 1.2 * s, y - h + 1 * s), (x + k * 1.6 * s + 1.2 * s, y - h + 3.4 * s)]), fill=(26, 20, 24, 255))
    d.polygon(sc([(x - 1, y - h - 3 * s), (x, y - h - 0.5), (x + 1, y - h - 3 * s)]), fill=LGD)


def trunk(d, segs, w, rnd):
    """The body: a chain of short segments (list of centre points), each a little barrel with a knob at each side."""
    for i, (x, y) in enumerate(segs):
        d.ellipse(sc([(x - w, y - w * 0.9), (x + w, y + w * 0.9)]), fill=LG, outline=OL)
        d.ellipse(sc([(x - w * 0.6, y - w * 0.7), (x + w * 0.1, y - w * 0.1)]), fill=LGL)


def father_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    segs = [(cx, 84), (cx, 98), (cx, 112), (cx, 126)]
    # eight legs, out from the sides of the segments, each kinking twice, long to the edges
    for i, (x, y) in enumerate(segs):
        for s in (-1, 1):
            a0 = math.atan2(math.sin(math.radians(-50 + i * 34)), s * math.cos(math.radians(-50 + i * 34)))
            p1 = (x + s * 8, y)
            p2 = (p1[0] + math.cos(a0) * 24, p1[1] + math.sin(a0) * 24)
            p3 = (p2[0] + math.cos(a0 + s * 0.35) * 38, p2[1] + math.sin(a0 + s * 0.35) * 38)
            p4 = (p3[0] + math.cos(a0 - s * 0.25) * 42, p3[1] + math.sin(a0 - s * 0.25) * 42)
            leg(d, [p1, p2, p3, p4], 6.2, LG, LGD, LGL, rnd)
    # the egg balls on the short egg-legs, either side of the head
    for s in (-1, 1):
        d.line(sc([(cx + s * 5, 74), (cx + s * 14, 80), (cx + s * 18, 92)]), fill=OL, width=lw(4))
        d.line(sc([(cx + s * 5, 74), (cx + s * 14, 80), (cx + s * 18, 92)]), fill=LGD, width=lw(2.4))
        eggball(im, cx + s * 19, 94, 10, rnd)
    d = ImageDraw.Draw(im)
    trunk(d, segs, 8.5, rnd)
    d.ellipse(sc([(cx - 3.5, 130), (cx + 3.5, 144)]), fill=LG, outline=OL)   # the little stub of an abdomen
    d.ellipse(sc([(cx - 7, 66), (cx + 7, 80)]), fill=LG, outline=OL)        # the head
    proboscis(d, (cx, 68), math.radians(-90), 34, 5.4)
    eyetower(d, cx, 76, 8)
    return im


def father_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    floor = 212
    segs = [(128, 84), (114, 86), (100, 88), (86, 90)]
    # the far legs first, darker, then the near ones: each up from the body, over a knee, and down to the floor
    for far in (True, False):
        for i, (x, y) in enumerate(segs):
            lean = (i - 1.5) * 44 + (10 if far else -10)
            knee = (x + lean * 0.55, y - 36 - (6 if far else 0) + abs(i - 1.5) * 8)
            mid = (x + lean * 1.15, y + 34)
            foot = (x + lean * 1.4 + (8 if far else 0), floor - (6 if far else 0))
            leg(d, [(x, y + 2), knee, mid, foot], 5.4 if far else 6.4, FAR if far else LG, FARD if far else LGD, LG if far else LGL, rnd)
        if far:
            for (ex, ey) in ((136, 110), (120, 116)):   # the egg-legs and their clutch, under the body
                d.line(sc([(132, 90), (ex - 2, ey - 8)]), fill=OL, width=lw(4)); d.line(sc([(132, 90), (ex - 2, ey - 8)]), fill=LGD, width=lw(2.4))
                eggball(im, ex, ey, 11, rnd)
            d = ImageDraw.Draw(im)
    trunk(d, segs, 8.2, rnd)
    d.ellipse(sc([(74, 88), (84, 96)]), fill=LG, outline=OL)        # abdomen stub
    d.ellipse(sc([(130, 74), (148, 92)]), fill=LG, outline=OL)       # head
    proboscis(d, (146, 84), math.radians(22), 34, 5.0)
    eyetower(d, 138, 76, 10)
    return im


def head_trophy():
    rnd = random.Random(4605)
    big = new(); d = ImageDraw.Draw(big)
    # a base of three leg-joints splayed like a tripod, and a leg joint standing up out of them as the stand
    for k, (x0, x1) in enumerate(((112, 66), (112, 158), (112, 112))):
        leg(d, [(112, 172), ((112 + x1) / 2, 196 - (k == 2) * 4), (x1, 212 - (k == 2) * 6)], 6.0, LGD if k == 2 else LG, LGD, LGL, rnd, knobs=False)
    leg(d, [(112, 176), (110, 130), (114, 92)], 7.4, LG, LGD, LGL, rnd, knobs=True)
    # the glass dome with a ball of his eggs, on a little shelf off the stand
    d = ImageDraw.Draw(big)
    d.rectangle(sc([(124, 150), (176, 156)]), fill=(120, 84, 50, 255), outline=OL)
    eggball(big, 150, 136, 11, rnd)
    g = new(); gd = ImageDraw.Draw(g)
    gd.pieslice(sc([(130, 112), (170, 168)]), 180, 360, fill=(200, 230, 255, 60), outline=(230, 245, 255, 200), width=lw(1.2))
    gd.rectangle(sc([(130, 140), (170, 150)]), fill=(200, 230, 255, 60))
    gd.line(sc([(130, 140), (130, 150)]), fill=(230, 245, 255, 200), width=lw(1.2)); gd.line(sc([(170, 140), (170, 150)]), fill=(230, 245, 255, 200), width=lw(1.2))
    gd.arc(sc([(136, 118), (160, 150)]), 200, 250, fill=(255, 255, 255, 220), width=lw(1.6))
    big.alpha_composite(g)
    d = ImageDraw.Draw(big)
    # the head on top, proboscis thrust up and out, the tower of eyes
    d.ellipse(sc([(98, 72), (126, 98)]), fill=LG, outline=OL)
    d.ellipse(sc([(102, 76), (112, 86)]), fill=LGL)
    proboscis(d, (118, 78), math.radians(-48), 46, 7.0)
    eyetower(d, 106, 80, 14, 1.4)
    out = outlined(big, 0.6)
    return out.resize((256, 256), Image.LANCZOS)


def legs_dish():
    rnd = random.Random(4603)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 22), (124, 122)]), fill=(20, 24, 30, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(4, 16), (120, 116)]), fill=(40, 46, 56, 255), outline=OL, width=lw(1.6))   # a dark slate plate
    ice = blob(62, 66, 48, 36, 40, lambda a: 1 + 0.05 * math.sin(a * 11))
    d.polygon(sc(ice), fill=(214, 232, 244, 255), outline=(150, 180, 200, 255))   # crushed ice
    for _ in range(90):
        x, y = rnd.uniform(18, 106), rnd.uniform(34, 98)
        if (x - 62) ** 2 / 46 ** 2 + (y - 66) ** 2 / 34 ** 2 > 0.9: continue
        r = rnd.uniform(1.2, 2.6)
        d.polygon(sc([(x - r, y), (x, y - r), (x + r, y + r * 0.3)]), fill=rnd.choice([(240, 250, 255, 255), (190, 214, 230, 255)]))
    for k in range(3):   # the long white lengths of leg meat, pink-streaked
        y = 46 + k * 15
        pts = [(24, y + 2), (30, y - 3), (98, y - 6), (104, y - 1), (98, y + 4), (30, y + 6)]
        d.polygon(sc(pts), fill=(250, 246, 240, 255), outline=OL)
        for s in range(5):
            x = 36 + s * 13
            d.line(sc([(x, y - 3), (x + 8, y - 4)]), fill=(240, 130, 110, 255), width=lw(1.4))
        d.line(sc([(32, y + 3), (96, y + 1)]), fill=(220, 210, 200, 255), width=lw(0.8))
    # a cracked bit of grey shell with a knob, and the claw
    d.polygon(sc([(84, 90), (106, 84), (110, 92), (88, 98)]), fill=LG, outline=OL)
    d.ellipse(sc([(102, 82), (112, 92)]), fill=LGD, outline=OL)
    # the ponzu in a little dish, and the grated daikon
    d.ellipse(sc([(92, 20), (122, 36)]), fill=(230, 226, 216, 255), outline=OL)
    d.ellipse(sc([(96, 23), (118, 33)]), fill=(110, 60, 30, 255))
    d.ellipse(sc([(99, 24), (106, 27)]), fill=(180, 120, 70, 255))
    d.polygon(sc(blob(28, 92, 9, 6, 14, lambda a: 1 + 0.15 * math.sin(a * 5))), fill=(250, 250, 244, 255), outline=OL)
    for _ in range(14):
        x, y = rnd.uniform(22, 34), rnd.uniform(88, 96)
        d.point(sc([(x, y)]), fill=(210, 210, 200, 255))
    return dsave(im, 'SignatureOrchardFather')


def gunkan():
    rnd = random.Random(4604)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(10, 34), (124, 112)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(6, 30), (122, 106)]), fill=(206, 168, 116, 255), outline=OL, width=lw(1.6))   # the board
    for y in range(36, 104, 7): d.line(sc([(8, y), (120, y + rnd.uniform(-2, 2))]), fill=(182, 142, 94, 255), width=lw(0.8))
    for k in range(3):
        x = 28 + k * 34
        # the nori band round the rice
        d.rounded_rectangle(sc([(x - 14, 56), (x + 14, 92)]), radius=10 * S, fill=(26, 40, 30, 255), outline=OL, width=lw(1.2))
        for s in range(5): d.line(sc([(x - 12 + s * 6, 60), (x - 13 + s * 6, 90)]), fill=(40, 58, 42, 255), width=lw(0.8))
        d.ellipse(sc([(x - 14, 48), (x + 14, 66)]), fill=(26, 40, 30, 255), outline=OL)
        # the roe heaped up out of it
        pts = []
        for _ in range(38):
            a = rnd.uniform(0, 2 * math.pi); r = math.sqrt(rnd.uniform(0, 1))
            pts.append((x + math.cos(a) * r * 12, 54 + math.sin(a) * r * 7 - (1 - r) * 8))
        pts.sort(key=lambda q: q[1])
        for px, py in pts:
            e = rnd.uniform(2.0, 2.6)
            d.ellipse(sc([(px - e, py - e), (px + e, py + e)]), fill=EGG, outline=EGGD)
            d.ellipse(sc([(px - e * 0.55, py - e * 0.6), (px - e * 0.1, py - e * 0.15)]), fill=EGGL)
    d.polygon(sc(blob(104, 100, 8, 5, 16)), fill=(250, 200, 190, 255), outline=OL)   # pickled ginger
    d.polygon(sc(blob(18, 100, 6, 4, 12)), fill=(120, 170, 70, 255), outline=OL)     # wasabi
    return dsave(im, 'SignatureOrchardFatherGunkan')


save_all('Fish_Pit_OrchardFather', father_side(random.Random(4601)), father_top(random.Random(4602)))
head_trophy().save(os.path.join(T, 'Cesspit', 'PitOrchardFatherHead.png'))
legs_dish()
gunkan()
