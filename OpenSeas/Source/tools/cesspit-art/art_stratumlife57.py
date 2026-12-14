# The stratum's new life, LVII (PitStratumLifeLVII.cs): the porter lionfish of the drowned grand hotel (a lionfish banded
# hotel red and cream, its long feathered spines and the great fans of its pectorals banded too, a little red pillbox cap
# with a gold band on its head), the rink halfbeak of the drowned roller rink (a long slender silver fish, its lower jaw
# run out in a needle, banded pink and teal at the tail like leg-warmers, catching the mirrorball's light), the sherbet
# nudibranch of the drowned ice-cream parlour (a sea slug striped pink, lemon and mint like a sherbet scoop, its back
# all over cerata like hundreds-and-thousands, a cherry-red pair of horns and a white frill of gills like cream) and the
# barber's pole wrasse of the drowned barber's shop (a slim cleaner wrasse with red, white and blue bands wound round it
# like a barber's pole, a neat little mouth for picking).
#   python art_stratumlife57.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_stratumlife54.py')).read()
exec(src[src.index("import sys"):src.index("BL, BLB, BLL =")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def lw(w): return max(1, int(w * S))


def bands(body, xs, cols, w, slant=0.0):
    """Vertical (or slanted) bands across a side body, clipped to it."""
    l = new(); d = ImageDraw.Draw(l)
    for i, x in enumerate(xs):
        d.polygon(sc([(x - w / 2 + slant, 40), (x + w / 2 + slant, 40), (x + w / 2 - slant, 200), (x - w / 2 - slant, 200)]), fill=cols[i % len(cols)])
    return clip_to(l, body)


# ---------------- the porter lionfish
PR, PRB, PRL, CREAM = (190, 60, 50, 255), (120, 30, 28, 255), (236, 150, 120, 255), (244, 228, 200, 255)
CAP, CAPD, GOLD = (200, 36, 40, 255), (130, 20, 24, 255), (232, 186, 70, 255)


def spine_fin(d, base, tip, col, band):
    d.line(sc([base, tip]), fill=OL, width=lw(2.4)); d.line(sc([base, tip]), fill=col, width=lw(1.3))
    for t in (0.35, 0.7):
        x, y = base[0] + (tip[0] - base[0]) * t, base[1] + (tip[1] - base[1]) * t
        d.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=band)


def porter_side():
    spine = [(48 + t * 5.0, 118) for t in range(28)]
    ws = [8, 18, 30, 42, 46, 44, 36]
    top0, bot0 = nosed2(spine, ws, 0.28)
    tail = [(52, 112), (22, 92), (28, 118), (22, 144), (52, 124)]
    # the great pectoral fan behind the gill, rays banded
    fan = [(150, 118)] + [(150 - math.cos(a) * 62, 118 + math.sin(a) * 50) for a in [0.1 + i * 0.12 for i in range(11)]]
    an = [(at(bot0, 82)[0], at(bot0, 82)[1] - 4), (at(bot0, 104)[0], at(bot0, 104)[1] - 4), (96, at(bot0, 104)[1] + 18), (78, at(bot0, 82)[1] + 14)]
    im, top, bot, body = side_fish2(spine, ws, PR, PRB, PRL, [tail, an], (210, 120, 100, 230), nose=0.28)
    # the fan, translucent, under the body edge but over the tail
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(fan), fill=(236, 190, 170, 170))
    for p in fan[1:]:
        fd.line(sc([fan[0], p]), fill=PRB, width=lw(1.0))
        for t in (0.4, 0.7, 0.92):
            x, y = fan[0][0] + (p[0] - fan[0][0]) * t, fan[0][1] + (p[1] - fan[0][1]) * t
            fd.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=CREAM)
    im.alpha_composite(outlined(fl, 0.7))
    im.alpha_composite(bands(body, [70 + i * 12 for i in range(10)], [CREAM], 4.2, 3))
    d = ImageDraw.Draw(im)
    # the long feathered dorsal spines
    for i, x in enumerate(range(86, 150, 7)):
        b = at(top, x)
        L = 40 - abs(i - 3) * 3
        spine_fin(d, (b[0], b[1] + 2), (b[0] - 12, b[1] - L), PR, CREAM)
    fx = max(q[0] for q in top0)
    eye(d, fx - 14, 108, 4.6, iris=(120, 30, 20, 255))
    d.line(sc(spline([(fx - 1, 122), (fx - 6, 125), (fx - 12, 124)], 4)), fill=PRB, width=lw(1.4))
    for k in range(3):                                                    # the little feathery tentacles over the eye
        d.line(sc([(fx - 16 + k * 3, 103), (fx - 18 + k * 4, 96)]), fill=CREAM, width=lw(1.2))
    # the pillbox cap with its gold band, set at an angle
    cx, cy = fx - 22, 98
    cap = [(cx - 9, cy + 2), (cx - 8, cy - 8), (cx + 8, cy - 10), (cx + 9, cy)]
    d.polygon(sc(cap), fill=CAP, outline=OL)
    d.line(sc([(cx - 8.6, cy - 2), (cx + 8.6, cy - 4)]), fill=GOLD, width=lw(2.0))
    d.ellipse(sc([(cx - 1.6, cy - 12), (cx + 1.6, cy - 9)]), fill=GOLD, outline=OL)
    return im


def porter_top(rnd):
    L = 132
    fins = [[(104, 172), (88, 200), (112, 190), (136, 200), (120, 172)]]
    for s in (-1, 1):
        fins.append([(112 + s * 12, 84)] + [(112 + s * (12 + math.cos(a) * 52), 84 + math.sin(a) * 52) for a in [-0.5 + i * 0.16 for i in range(10)]])
    ws = [24, 30, 26, 18, 10, 5]
    im = top_fish(L, ws, PR, (226, 160, 140, 255), fins, rnd, eyes=[(103, 58, 4), (121, 58, 4)], eyecol=(120, 30, 20, 255))
    fd = ImageDraw.Draw(im)
    for s in (-1, 1):
        for a in [-0.5 + i * 0.16 for i in range(10)]:
            q = (112 + s * (12 + math.cos(a) * 50), 84 + math.sin(a) * 50)
            fd.line(sc([(112 + s * 12, 84), q]), fill=PRB, width=lw(1.0))
            for t in (0.5, 0.8):
                x, y = 112 + s * 12 + (q[0] - 112 - s * 12) * t, 84 + (q[1] - 84) * t
                fd.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=CREAM)
    body = topbody(L, ws)
    l = new(); ld = ImageDraw.Draw(l)
    for k in range(9): ld.line(sc([(80, 70 + k * 12), (144, 74 + k * 12)]), fill=CREAM, width=lw(3.4))
    im.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(im)
    for k in range(8):
        y = 80 + k * 9
        spine_fin(d, (112, y), (112 + (k % 2 * 2 - 1) * 4, y + 6), PR, CREAM)
    return im


# ---------------- the rink halfbeak
RK, RKB, RKL = (196, 204, 214, 255), (92, 104, 124, 255), (240, 244, 248, 255)
PINK, TEAL = (240, 120, 170, 255), (70, 200, 196, 255)


def halfbeak_side():
    rnd = random.Random(5711)
    spine = [(34 + t * 5.4, 116) for t in range(30)]
    ws = [6, 10, 14, 16, 15, 13, 10]
    top0, bot0 = nosed2(spine, ws, 0.2)
    fx = max(q[0] for q in top0)
    tail = [(38, 112), (12, 98), (20, 116), (8, 136), (38, 120)]
    dor = [(at(top0, 56)[0], at(top0, 56)[1] + 2), (at(top0, 74)[0], at(top0, 74)[1] + 2), (66, at(top0, 74)[1] - 12), (50, at(top0, 56)[1] - 8)]
    an = [(at(bot0, 56)[0], at(bot0, 56)[1] - 2), (at(bot0, 74)[0], at(bot0, 74)[1] - 2), (66, at(bot0, 74)[1] + 11), (50, at(bot0, 56)[1] + 8)]
    im, top, bot, body = side_fish2(spine, ws, RK, RKB, RKL, [tail, dor, an], (150, 170, 190, 230), nose=0.2)
    im.alpha_composite(bands(body, [40 + i * 6 for i in range(6)], [PINK, TEAL], 3.0, 1.2))
    d = ImageDraw.Draw(im)
    # the silver stripe down its side, and glints off the mirrorball
    d.line(sc([(60, 117), (fx - 14, 116)]), fill=(250, 252, 255, 255), width=lw(1.6))
    for k in range(5):
        x = rnd.uniform(70, fx - 20); y = 113 + rnd.uniform(-2, 2)
        glowdot(im, x, y, 3.4, (255, 255, 255, 200), 2)
    d = ImageDraw.Draw(im)
    # the needle of its lower jaw, run out far past the upper
    d.polygon(sc([(fx - 6, 118), (fx + 38, 121), (fx - 6, 122)]), fill=RKB, outline=OL)
    d.ellipse(sc([(fx + 34, 119), (fx + 39, 123)]), fill=(240, 80, 80, 255), outline=OL)    # its red tip
    eye(d, fx - 9, 113, 3.4, iris=(30, 40, 60, 255))
    return im


def halfbeak_top(rnd):
    L = 150
    fins = [[(106, 182), (94, 204), (112, 196), (130, 204), (118, 182)],
            [(106, 78), (90, 90), (94, 96), (106, 90)], [(118, 78), (134, 90), (130, 96), (118, 90)]]
    ws = [10, 14, 14, 11, 8, 4]
    im = top_fish(L, ws, RK, RKB, fins, rnd, eyes=[(107, 50, 3), (117, 50, 3)], eyecol=(30, 40, 60, 255))
    body = topbody(L, ws)
    l = new(); ld = ImageDraw.Draw(l)
    for k in range(6): ld.rectangle(sc([(90, 154 + k * 5), (134, 157 + k * 5)]), fill=(PINK, TEAL)[k % 2])
    im.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(110, 40), (112, 6), (114, 40)]), fill=RKB, outline=OL)
    d.ellipse(sc([(110, 4), (114, 9)]), fill=(240, 80, 80, 255), outline=OL)
    return im


# ---------------- the sherbet nudibranch
SB = ((246, 160, 190, 255), (250, 232, 130, 255), (160, 230, 180, 255))
CHERRY = (210, 30, 50, 255)


def nudi_shape(cx, cy, L, H):
    top = [(cx - L / 2 + L * t, cy - H * math.sin(math.pi * t) ** 0.7) for t in [i / 30.0 for i in range(31)]]
    bot = [(cx + L / 2 - L * t, cy + 4 + 2 * math.sin(math.pi * t)) for t in [i / 30.0 for i in range(31)]]
    return top, bot


def nudi_side():
    rnd = random.Random(5712)
    cx, cy = 112, 132
    top, bot = nudi_shape(cx, cy, 150, 30)
    body = top + bot
    im = new()
    # the foot's frilled skirt, pale
    sk = new(); ImageDraw.Draw(sk).polygon(sc([(cx - 78, cy + 4)] + [(cx - 78 + i * 6.5, cy + 8 + 2.4 * math.sin(i * 1.4)) for i in range(25)] + [(cx + 78, cy + 2)]), fill=(250, 236, 236, 255))
    im.alpha_composite(outlined(sk, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=SB[0])
    im.alpha_composite(outlined(b, 1.0))
    # stripes along it, pink, lemon and mint, like a scoop
    l = new(); ld = ImageDraw.Draw(l)
    for k in range(9):
        ld.line(sc([(cx - 80, cy - 30 + k * 4.4), (cx + 80, cy - 30 + k * 4.4)]), fill=SB[k % 3], width=lw(4.6))
    im.alpha_composite(clip_to(l, body))
    sh = new(); ImageDraw.Draw(sh).line(sc(top), fill=(255, 255, 255, 120), width=int(6 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), body))
    d = ImageDraw.Draw(im)
    # cerata all over its back, like hundreds-and-thousands
    for i in range(3, 28):
        p = top[i]
        for k in range(2):
            c = rnd.choice(((240, 80, 120, 255), (90, 180, 230, 255), (250, 210, 60, 255), (140, 220, 120, 255), (250, 250, 250, 255)))
            a = -math.pi / 2 + rnd.uniform(-0.5, 0.5)
            L = rnd.uniform(5, 9)
            q = (p[0] + rnd.uniform(-2, 2), p[1] + 2)
            r = (q[0] + math.cos(a) * L, q[1] + math.sin(a) * L)
            d.line(sc([q, r]), fill=OL, width=lw(3.0)); d.line(sc([q, r]), fill=c, width=lw(1.8))
    # the white frill of gills at the back, like cream
    gx, gy = cx - 40, cy - 22
    for k in range(7):
        a = -math.pi / 2 + (k - 3) * 0.3
        d.ellipse(sc([(gx + math.cos(a) * 9 - 4, gy + math.sin(a) * 9 - 4), (gx + math.cos(a) * 9 + 4, gy + math.sin(a) * 9 + 4)]), fill=(252, 250, 244, 255), outline=OL)
    # the cherry-red horns at the front
    for k, dx in enumerate((0, 6)):
        hx = cx + 60 + dx
        d.line(sc([(hx, cy - 16), (hx + 6, cy - 34)]), fill=OL, width=lw(4.4)); d.line(sc([(hx, cy - 16), (hx + 6, cy - 34)]), fill=CHERRY, width=lw(3.0))
        d.ellipse(sc([(hx + 2, cy - 40), (hx + 10, cy - 32)]), fill=CHERRY, outline=OL)
        d.ellipse(sc([(hx + 4, cy - 39), (hx + 6.5, cy - 36.5)]), fill=(255, 200, 200, 255))
    d.line(sc([(hx + 6, cy - 40), (hx + 9, cy - 46)]), fill=(70, 130, 60, 255), width=lw(1.4))     # a stalk, as on a cherry
    # the oral tentacles
    d.line(sc([(cx + 72, cy), (cx + 84, cy + 4)]), fill=SB[0], width=lw(2.4))
    return im


def nudi_top(rnd):
    cx = 112
    body = [(cx + math.sin(math.pi * t) ** 0.6 * 30 * (1 if i < 31 else -1), 40 + 150 * t) for i, t in enumerate([j / 30.0 for j in range(31)] + [1 - j / 30.0 for j in range(31)])]
    im = new()
    sk = new(); ImageDraw.Draw(sk).polygon(sc([(x * 1.18 - cx * 0.18, y) for (x, y) in body]), fill=(250, 236, 236, 255))
    im.alpha_composite(outlined(sk, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=SB[0])
    im.alpha_composite(outlined(b, 1.0))
    l = new(); ld = ImageDraw.Draw(l)
    for k in range(9): ld.line(sc([(cx - 40 + k * 9, 30), (cx - 40 + k * 9, 200)]), fill=SB[k % 3], width=lw(6))
    im.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(im)
    for _ in range(70):
        y = rnd.uniform(60, 170); half = math.sin(math.pi * (y - 40) / 150.0) ** 0.6 * 26
        x = cx + rnd.uniform(-half, half)
        c = rnd.choice(((240, 80, 120, 255), (90, 180, 230, 255), (250, 210, 60, 255), (140, 220, 120, 255), (250, 250, 250, 255)))
        d.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=c, outline=OL)
    for k in range(7):
        a = k * 2 * math.pi / 7
        d.ellipse(sc([(cx + math.cos(a) * 8 - 4, 160 + math.sin(a) * 8 - 4), (cx + math.cos(a) * 8 + 4, 160 + math.sin(a) * 8 + 4)]), fill=(252, 250, 244, 255), outline=OL)
    for s in (-1, 1): d.ellipse(sc([(cx + s * 8 - 4, 44), (cx + s * 8 + 4, 52)]), fill=CHERRY, outline=OL)
    return im


# ---------------- the barber's pole wrasse
BW, BWB, BWL = (246, 246, 242, 255), (196, 198, 206, 255), (255, 255, 255, 255)
POLE_R, POLE_B = (204, 40, 44, 255), (40, 70, 170, 255)


def wrasse_side():
    spine = [(44 + t * 5.0, 116) for t in range(28)]
    ws = [8, 16, 24, 28, 28, 25, 20]
    top0, bot0 = nosed2(spine, ws, 0.3)
    fx = max(q[0] for q in top0)
    tail = [(48, 112), (22, 100), (26, 116), (22, 134), (48, 120)]
    dor = [(at(top0, x)[0], at(top0, x)[1] + 3) for x in range(62, 150, 6)]
    dor = dor + [(p[0], p[1] - 3 - 9 * math.sin(math.pi * (0.1 + 0.8 * i / (len(dor) - 1))) ** 0.6) for i, p in enumerate(reversed(dor))]
    an = [(at(bot0, x)[0], at(bot0, x)[1] - 3) for x in range(62, 110, 6)]
    an = an + [(p[0], p[1] + 2 + 8 * math.sin(math.pi * (0.1 + 0.8 * i / (len(an) - 1))) ** 0.6) for i, p in enumerate(reversed(an))]
    pec = [(fx - 30, 118), (fx - 48, 126), (fx - 44, 132), (fx - 30, 124)]
    im, top, bot, body = side_fish2(spine, ws, BW, BWB, BWL, [tail, dor, an], (220, 220, 230, 230), nose=0.3)
    # the bands wound round it like a pole: slanted, red, white, blue, white
    im.alpha_composite(bands(body, [52 + i * 9 for i in range(16)], [POLE_R, (0, 0, 0, 0), POLE_B, (0, 0, 0, 0)], 5.0, 6))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=(255, 255, 255, 120), width=int(6 * S)); sd.line(sc(bot), fill=(60, 60, 80, 60), width=int(6 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), body))
    d = ImageDraw.Draw(im)
    d.polygon(sc(pec), fill=(230, 230, 240, 220), outline=OL)
    eye(d, fx - 10, 111, 3.6, iris=(30, 30, 50, 255))
    d.line(sc([(fx - 1, 118), (fx - 6, 119)]), fill=OL, width=lw(1.4))    # the neat little mouth
    d.ellipse(sc([(fx - 1.4, 116), (fx + 1.6, 120)]), fill=(240, 200, 190, 255), outline=OL)
    return im


def wrasse_top(rnd):
    L = 130
    fins = [[(106, 168), (94, 192), (112, 184), (130, 192), (118, 168)],
            [(104, 82), (86, 94), (90, 100), (104, 94)], [(120, 82), (138, 94), (134, 100), (120, 94)]]
    ws = [16, 20, 18, 14, 9, 5]
    im = top_fish(L, ws, BW, BWB, fins, rnd, eyes=[(105, 58, 3), (119, 58, 3)], eyecol=(30, 30, 50, 255))
    body = topbody(L, ws)
    l = new(); ld = ImageDraw.Draw(l)
    for k in range(14):
        c = (POLE_R, None, POLE_B, None)[k % 4]
        if c: ld.polygon(sc([(80, 60 + k * 8), (144, 52 + k * 8), (144, 57 + k * 8), (80, 65 + k * 8)]), fill=c)
    im.alpha_composite(clip_to(l, body))
    return im


r = random.Random(5710)
save_all('Fish_Pit_PorterLionfish', porter_side(), porter_top(r))
save_all('Fish_Pit_RinkHalfbeak', halfbeak_side(), halfbeak_top(r))
save_all('Fish_Pit_SherbetNudibranch', nudi_side(), nudi_top(r))
save_all('Fish_Pit_BarberPoleWrasse', wrasse_side(), wrasse_top(r))
print('ok')
