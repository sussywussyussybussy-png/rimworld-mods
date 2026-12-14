# Old Midnight (PitMidnight.cs), the drowned clockworks' leviathan: a chambered nautilus as big as a bandstand whose
# shell has grown into the face of a clock. From the side the coiled shell is an ivory dial ringed in brass and banded
# at its rim with a nautilus's brown flame stripes, twelve hour marks and a thirteenth squeezed in red between the twelve
# and the one, the coil's navel its centre boss; out of the aperture the leathery hood, a pinhole eye and a bundle of
# pale ringed tentacles, and two arms grown longer than the rest, stiff and black, with a clock hand's spade and ring at
# each tip. From above the shell is a narrow striped keel with the hood and the fan of arms ahead of it. Its trophy,
# the dial sawn off and hung in a brass frame with its two black arms pinned across it as hands (OS_PitMidnightDial);
# and its two dishes, old midnight braised in its own chamber (rounds of arm in dark stock in a pearly shell cup under
# a broken dough lid, star anise, steam) and midnight sashimi (twelve white slices round a black plate like the hours,
# two strips across the middle as hands, both at twelve).
#   python art_midnight.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

IV, IVD, IVL = (238, 228, 204, 255), (196, 182, 150, 255), (252, 248, 236, 255)
STRIPE = (138, 72, 38, 255)
BRASS, BRASSD, BRASSL = (196, 154, 70, 255), (120, 88, 36, 255), (240, 210, 130, 255)
HOOD, HOODD = (104, 70, 50, 255), (62, 40, 28, 255)
TENT, TENTD = (232, 196, 160, 255), (180, 132, 100, 255)
HAND = (22, 22, 28, 255)
RED = (170, 30, 30, 255)


def lw(w): return max(1, int(w * S))


def hand_arm(d, pts, w0, w1, ring=True):
    """A long stiff black arm with a clock hand's ring and spade at its tip; tapers from w0 to w1."""
    n = len(pts)
    for i in range(n - 1):
        w = w0 + (w1 - w0) * i / (n - 1)
        d.line(sc([pts[i], pts[i + 1]]), fill=OL, width=lw(w + 1.6))
    for i in range(n - 1):
        w = w0 + (w1 - w0) * i / (n - 1)
        d.line(sc([pts[i], pts[i + 1]]), fill=HAND, width=lw(w))
    # a few faint rings along it, as an arm has
    for i in range(2, n - 3, 3):
        x, y = pts[i]
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(70, 70, 84, 255))
    (x0, y0), (x1, y1) = pts[-2], pts[-1]
    a = math.atan2(y1 - y0, x1 - x0); ca, sa = math.cos(a), math.sin(a)
    if ring:                                                                 # the open ring a little short of the tip
        rx, ry = x1 - ca * 7, y1 - sa * 7
        d.ellipse(sc([(rx - 4.2, ry - 4.2), (rx + 4.2, ry + 4.2)]), outline=OL, width=lw(3.0))
        d.ellipse(sc([(rx - 4.2, ry - 4.2), (rx + 4.2, ry + 4.2)]), outline=HAND, width=lw(1.8))
    # the spade
    tip = (x1 + ca * 7, y1 + sa * 7)
    l = (x1 - sa * 4.2, y1 + ca * 4.2); r = (x1 + sa * 4.2, y1 - ca * 4.2)
    back = (x1 - ca * 2.5, y1 - sa * 2.5)
    d.polygon(sc([back, l, tip, r]), fill=HAND, outline=OL)


def tentacle(d, pts, w):
    d.line(sc(pts), fill=OL, width=lw(w + 1.4), joint='curve')
    d.line(sc(pts), fill=TENT, width=lw(w), joint='curve')
    for i in range(2, len(pts) - 1, 2):
        x, y = pts[i]
        d.ellipse(sc([(x - w * 0.28, y - w * 0.28), (x + w * 0.28, y + w * 0.28)]), fill=TENTD)


def dial(d, im, cx, cy, R, rnd, rim_stripes=True, inner=0.70):
    """The clock face: brass ring, striped rim, ivory face, hour marks, a red thirteenth, the coil at its centre."""
    face = new(); fd = ImageDraw.Draw(face)
    fd.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), fill=IV)
    if rim_stripes:                                                          # the nautilus flames, round the rim
        for k in range(22):
            a0 = math.radians(k * 360 / 22 + rnd.uniform(-3, 3))
            pts = []
            for t in range(9):
                rr = R - t * R * (1 - inner) / 8
                aa = a0 + math.sin(t * 0.9) * 0.06 + t * 0.018
                pts.append((cx + rr * math.cos(aa), cy + rr * math.sin(aa)))
            fd.line(sc(pts), fill=STRIPE, width=lw(3.2 - 0.1 * (k % 3)), joint='curve')
    # the face proper, ivory, with a warm shade toward the bottom
    r2 = R * inner
    fd.ellipse(sc([(cx - r2, cy - r2), (cx + r2, cy + r2)]), fill=IVL, outline=BRASSD, width=lw(1.6))
    im.alpha_composite(face)
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(cx - R * 0.6, cy - R * 0.1), (cx + R * 1.1, cy + R * 1.2)]), fill=(120, 90, 50, 90))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(6 * S)), [(cx + R * math.cos(math.radians(a)), cy + R * math.sin(math.radians(a))) for a in range(0, 360, 6)]))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), outline=BRASS, width=lw(3.2))
    d.ellipse(sc([(cx - R + 1.6, cy - R + 1.6), (cx + R - 1.6, cy + R - 1.6)]), outline=BRASSL, width=lw(0.7))
    # the hour marks: twelve, with a thirteenth crowded in between twelve and one
    for h in range(12):
        a = math.radians(-90 + h * 30)
        big = h % 3 == 0
        r0, r1 = r2 * (0.74 if big else 0.82), r2 * 0.94
        d.line(sc([(cx + r0 * math.cos(a), cy + r0 * math.sin(a)), (cx + r1 * math.cos(a), cy + r1 * math.sin(a))]), fill=HAND, width=lw(2.6 if big else 1.5))
    a = math.radians(-90 + 15)
    r0, r1 = r2 * 0.80, r2 * 0.94
    d.line(sc([(cx + r0 * math.cos(a), cy + r0 * math.sin(a)), (cx + r1 * math.cos(a), cy + r1 * math.sin(a))]), fill=RED, width=lw(2.0))
    for m in range(60):                                                      # minute dots
        a = math.radians(m * 6)
        d.ellipse(sc([(cx + r2 * 0.97 * math.cos(a) - 0.3, cy + r2 * 0.97 * math.sin(a) - 0.3), (cx + r2 * 0.97 * math.cos(a) + 0.3, cy + r2 * 0.97 * math.sin(a) + 0.3)]), fill=(90, 80, 60, 255))
    # the coil's navel, the centre boss: a spiral going in
    sp = []
    for t in range(60):
        th = t * 0.32; rr = r2 * 0.30 * (1 - t / 64)
        sp.append((cx + rr * math.cos(th), cy + rr * math.sin(th)))
    d.line(sc(sp), fill=IVD, width=lw(1.6), joint='curve')
    d.ellipse(sc([(cx - 3.2, cy - 3.2), (cx + 3.2, cy + 3.2)]), fill=BRASS, outline=OL)
    return d


def nautilus_side(rnd):
    """Head to the right."""
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 84, 112, 62
    # the tentacle bundle first, under the hood
    for k in range(9):
        y0 = 118 + k * 2.6
        reach = 50 + rnd.uniform(-8, 10)
        bend = (k - 4) * 3.4
        pts = spline([(cx + R - 8, y0), (cx + R + 12, y0 + bend * 0.4), (cx + R + reach * 0.6, y0 + bend), (cx + R + reach, y0 + bend * 1.6 + rnd.uniform(-6, 6))], 8)
        tentacle(d, pts, 3.4 - k * 0.12)
    # the two hands: the minute hand long and up, the hour hand shorter and down
    minute = spline([(cx + R + 4, 108), (cx + R + 26, 98), (cx + R + 50, 78), (cx + R + 70, 50)], 10)
    hour = spline([(cx + R + 4, 124), (cx + R + 24, 136), (cx + R + 42, 152), (cx + R + 52, 166)], 10)
    hand_arm(d, minute, 5.6, 3.0)
    hand_arm(d, hour, 6.6, 3.6)
    # the shell, a dial
    shell = new()
    sd = dial(ImageDraw.Draw(shell), shell, cx, cy, R, rnd)
    im.alpha_composite(outlined(shell, 1.2))
    d = ImageDraw.Draw(im)
    # the aperture: a dark mouth at the front of the coil, the hood over its top, the eye under it
    ap = spline([(cx + R - 18, cy - R * 0.62), (cx + R + 6, cy - R * 0.34), (cx + R + 10, cy + 6), (cx + R + 2, cy + 28), (cx + R - 16, cy + 34)], 8)
    mouth = new(); md = ImageDraw.Draw(mouth)
    md.polygon(sc(ap + [(cx + R - 26, cy)]), fill=(40, 26, 20, 255))
    im.alpha_composite(outlined(mouth, 0.8))
    hood = spline([(cx + R - 20, cy - R * 0.64), (cx + R + 4, cy - R * 0.58), (cx + R + 18, cy - 22), (cx + R + 20, cy - 4), (cx + R + 6, cy + 2), (cx + R - 14, cy - 10)], 8)
    hl = new(); hd = ImageDraw.Draw(hl)
    hd.polygon(sc(hood), fill=HOOD)
    for _ in range(60):                                                      # leathery bumps
        x, y = rnd.uniform(cx + R - 18, cx + R + 20), rnd.uniform(cy - R * 0.62, cy)
        hd.ellipse(sc([(x - 1, y - 0.8), (x + 1, y + 0.8)]), fill=HOODD)
    for _ in range(30):
        x, y = rnd.uniform(cx + R - 18, cx + R + 20), rnd.uniform(cy - R * 0.62, cy)
        hd.ellipse(sc([(x - 0.8, y - 0.6), (x + 0.8, y + 0.6)]), fill=(150, 108, 80, 255))
    hl = clip_to(hl, hood)
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(cx + R - 10, cy - 46), (cx + R + 12, cy - 30)]), fill=(255, 230, 200, 80))
    hl.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), hood))
    im.alpha_composite(outlined(hl, 1.0))
    d = ImageDraw.Draw(im)
    # the pinhole eye, round and staring
    ex, ey = cx + R + 6, cy + 10
    d.ellipse(sc([(ex - 6, ey - 6), (ex + 6, ey + 6)]), fill=(204, 168, 120, 255), outline=OL, width=lw(1.0))
    d.ellipse(sc([(ex - 3.6, ey - 3.6), (ex + 3.6, ey + 3.6)]), fill=(20, 18, 16, 255))
    d.ellipse(sc([(ex - 1.6, ey - 2.4), (ex - 0.2, ey - 1)]), fill=(240, 240, 240, 255))
    # the funnel under the eye, a short tube
    d.polygon(sc([(cx + R - 4, cy + 22), (cx + R + 10, cy + 26), (cx + R + 9, cy + 32), (cx + R - 6, cy + 30)]), fill=HOODD, outline=OL)
    return im


def nautilus_top(rnd):
    """Head at the top."""
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # the tentacles fanning ahead
    for k in range(11):
        a = math.radians(-90 + (k - 5) * 9)
        L = 46 + rnd.uniform(-6, 8)
        bx, by = cx + (k - 5) * 2.4, 96
        pts = spline([(bx, by), (bx + math.cos(a) * L * 0.4, by + math.sin(a) * L * 0.4), (bx + math.cos(a) * L * 0.8 + rnd.uniform(-4, 4), by + math.sin(a) * L * 0.8), (bx + math.cos(a) * L + rnd.uniform(-5, 5), by + math.sin(a) * L)], 8)
        tentacle(d, pts, 3.0)
    # the hands at ten past ten
    for s, L, w0, w1 in ((-1, 74, 5.0, 2.8), (1, 92, 4.2, 2.2)):
        a = math.radians(-90 + s * 52)
        pts = spline([(cx + s * 6, 92), (cx + s * 6 + math.cos(a) * L * 0.35, 92 + math.sin(a) * L * 0.35), (cx + s * 6 + math.cos(a) * L * 0.7, 92 + math.sin(a) * L * 0.72), (cx + s * 6 + math.cos(a) * L, 92 + math.sin(a) * L)], 10)
        hand_arm(d, pts, w0, w1)
    # the shell: a narrow keel seen from above, striped, the brass ring along its crest
    sp = [(cx, 84 + t * 4.4) for t in range(30)]
    ws = [34, 50, 58, 62, 62, 60, 54, 44, 30, 12]
    top, bot = tubei(sp, ws)
    body = poly(top, bot)
    b = new(); bd = ImageDraw.Draw(b)
    bd.polygon(sc(body), fill=IV)
    st = new(); std = ImageDraw.Draw(st)
    for k in range(16):                                                     # the flames, curving back off the keel
        y = 98 + k * 7.2
        for s in (-1, 1):
            pts = spline([(cx + s * 3, y), (cx + s * 14, y + 3), (cx + s * 26, y + 9), (cx + s * 36, y + 18)], 6)
            std.line(sc(pts), fill=STRIPE, width=lw(3.0), joint='curve')
    b.alpha_composite(clip_to(st, body))
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.ellipse(sc([(cx - 30, 90), (cx - 8, 210)]), fill=(255, 250, 230, 110))
    shd.ellipse(sc([(cx + 12, 90), (cx + 40, 214)]), fill=(90, 60, 30, 90))
    b.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    im.alpha_composite(outlined(b, 1.2))
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 86), (cx, 206)]), fill=OL, width=lw(4.4))
    d.line(sc([(cx, 86), (cx, 206)]), fill=BRASS, width=lw(2.6))
    for k in range(13):                                                     # the hour marks along the crest, the thirteenth red
        y = 94 + k * 8.8
        d.line(sc([(cx - 3.2, y), (cx + 3.2, y)]), fill=RED if k == 1 else HAND, width=lw(1.3))
    # the hood over the front of the shell, the two eyes at its sides
    hood = spline([(cx - 26, 104), (cx - 22, 88), (cx, 80), (cx + 22, 88), (cx + 26, 104), (cx, 100)], 8)
    hl = new(); hd = ImageDraw.Draw(hl)
    hd.polygon(sc(hood), fill=HOOD)
    for _ in range(50):
        x, y = rnd.uniform(cx - 24, cx + 24), rnd.uniform(82, 104)
        hd.ellipse(sc([(x - 1, y - 0.8), (x + 1, y + 0.8)]), fill=HOODD)
    im.alpha_composite(outlined(clip_to(hl, hood), 1.0))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        ex, ey = cx + s * 27, 98
        d.ellipse(sc([(ex - 5, ey - 5), (ex + 5, ey + 5)]), fill=(204, 168, 120, 255), outline=OL)
        d.ellipse(sc([(ex - 3, ey - 3), (ex + 3, ey + 3)]), fill=(20, 18, 16, 255))
    return im


def dial_trophy():
    rnd = random.Random(9363)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).rectangle(sc([(16, 18), (116, 118)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the brass frame, square, with corner bosses
    d.rectangle(sc([(12, 12), (116, 116)]), fill=BRASS, outline=OL, width=lw(1.4))
    d.rectangle(sc([(17, 17), (111, 111)]), fill=BRASSD, outline=OL, width=lw(1))
    d.line(sc([(14, 14), (114, 14)]), fill=BRASSL, width=lw(1))
    for (x, y) in ((16, 16), (112, 16), (16, 112), (112, 112)):
        d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=BRASSL, outline=OL)
    # the dial, drawn in a 224 frame and scaled into this one
    big = new()
    dial(ImageDraw.Draw(big), big, 112, 112, 96, rnd, True, 0.72)
    bd = ImageDraw.Draw(big)
    # the two arms pinned across it as hands, at midnight, or one past
    hand_arm(bd, spline([(112, 112), (110, 80), (108, 48), (106, 26)], 8), 6.0, 3.0)
    hand_arm(bd, spline([(112, 112), (120, 92), (130, 72), (138, 58)], 8), 7.4, 4.0)
    bd.ellipse(sc([(106, 106), (118, 118)]), fill=BRASS, outline=OL, width=lw(1.2))
    small = big.resize((92 * S, 92 * S), Image.LANCZOS)
    im.alpha_composite(small, (18 * S, 18 * S))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(50, 108), (78, 114)]), fill=BRASSL, outline=OL)          # the plate
    for k in range(4): d.line(sc([(53 + k * 6, 111), (57 + k * 6, 111)]), fill=BRASSD, width=lw(0.5))
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def braise():
    rnd = random.Random(9364)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 74), (122, 118)]), fill=(20, 16, 14, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the chamber: a curved cup of shell, pearly inside, striped outside
    cup = spline([(10, 64), (22, 104), (64, 116), (106, 104), (118, 64)], 10)
    d.polygon(sc(cup + [(64, 70)]), fill=IV, outline=OL)
    st = dnew(); std = ImageDraw.Draw(st)
    for k in range(9):
        x = 18 + k * 12
        std.line(sc(spline([(x, 70), (x + 4, 88), (x + 2, 110)], 5)), fill=STRIPE, width=lw(3.4))
    im.alpha_composite(clip_to(st, cup + [(64, 70)]))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(10, 50), (118, 80)]), fill=(232, 226, 236, 255), outline=OL, width=lw(1.2))   # the rim, nacre
    nac = dnew(); nd = ImageDraw.Draw(nac)
    for k, col in enumerate([(210, 230, 240, 120), (240, 210, 230, 110), (220, 240, 210, 100)]):
        nd.arc(sc([(16 + k * 3, 53 + k * 2), (112 - k * 3, 78 - k * 2)]), 180, 360, fill=col, width=lw(1.6))
    im.alpha_composite(nac)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(18, 56), (110, 76)]), fill=(70, 34, 20, 255))             # the dark stock
    d.ellipse(sc([(30, 58), (70, 66)]), fill=(110, 60, 34, 255))
    for (x, y) in ((40, 64), (54, 68), (68, 63), (82, 68), (94, 63), (60, 60)):   # rounds of arm, suckers on them
        d.ellipse(sc([(x - 7, y - 4.5), (x + 7, y + 4.5)]), fill=(214, 170, 140, 255), outline=OL)
        d.ellipse(sc([(x - 4.4, y - 2.6), (x + 4.4, y + 2.6)]), fill=(240, 214, 190, 255))
        d.ellipse(sc([(x - 1.4, y - 1), (x + 1.4, y + 1)]), fill=(180, 120, 96, 255))
    # the dough lid, broken open, leaning on the rim at the back
    lid = [(28, 56), (36, 30), (74, 22), (96, 34), (100, 54)]
    d.polygon(sc(spline(lid, 8)), fill=(226, 186, 120, 255), outline=OL)
    d.line(sc(spline([(40, 44), (60, 36), (88, 40)], 6)), fill=(196, 150, 88, 255), width=lw(1.2))
    for _ in range(16):
        x, y = rnd.uniform(42, 92), rnd.uniform(30, 50)
        d.ellipse(sc([(x - 1, y - 0.7), (x + 1, y + 0.7)]), fill=(240, 210, 150, 255))
    # star anise on the stock
    for (x, y) in ((88, 70), (32, 66)):
        for k in range(8):
            a = math.radians(k * 45)
            d.polygon(sc([(x, y), (x + 4.6 * math.cos(a - 0.25), y + 3 * math.sin(a - 0.25)), (x + 4.6 * math.cos(a + 0.25), y + 3 * math.sin(a + 0.25))]), fill=(96, 44, 26, 255), outline=OL)
    # the steam coming out all at once
    stm = dnew(); sd = ImageDraw.Draw(stm)
    for k in range(4):
        x = 40 + k * 14
        sd.line(sc(spline([(x, 22), (x - 5, 14), (x + 3, 7), (x - 2, 1)], 8)), fill=(255, 255, 255, 140), width=lw(2.4))
    im.alpha_composite(stm.filter(ImageFilter.GaussianBlur(1 * S)))
    dsave(im, 'SignatureMidnight')


def sashimi():
    rnd = random.Random(9365)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 14), (122, 124)]), fill=(10, 10, 14, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    cx, cy = 64, 64
    d.ellipse(sc([(6, 6), (122, 122)]), fill=(28, 28, 34, 255), outline=OL, width=lw(1.4))     # the black plate
    d.ellipse(sc([(12, 12), (116, 116)]), outline=(60, 60, 70, 255), width=lw(1))
    for h in range(12):                                                      # twelve slices, like the hours
        a = math.radians(-90 + h * 30)
        l = dnew(); ld = ImageDraw.Draw(l)
        r0, r1 = 30, 50
        w = 7.0
        ca, sa = math.cos(a), math.sin(a)
        pts = [(cx + ca * r0 - sa * w * 0.7, cy + sa * r0 + ca * w * 0.7), (cx + ca * r1 - sa * w, cy + sa * r1 + ca * w),
               (cx + ca * r1 + sa * w, cy + sa * r1 - ca * w), (cx + ca * r0 + sa * w * 0.7, cy + sa * r0 - ca * w * 0.7)]
        ld.polygon(sc(pts), fill=(246, 240, 226, 235), outline=(176, 166, 146, 255))
        ld.line(sc([(cx + ca * (r0 + 3) - sa * 2, cy + sa * (r0 + 3) + ca * 2), (cx + ca * (r1 - 3) - sa * 3, cy + sa * (r1 - 3) + ca * 3)]), fill=(255, 255, 255, 200), width=lw(1))
        im.alpha_composite(l)
    d = ImageDraw.Draw(im)
    # the thirteenth: a tiny red sliver of pepper between twelve and one
    a = math.radians(-75)
    d.ellipse(sc([(cx + math.cos(a) * 40 - 1.6, cy + math.sin(a) * 40 - 1.6), (cx + math.cos(a) * 40 + 1.6, cy + math.sin(a) * 40 + 1.6)]), fill=RED, outline=OL)
    # the hands: two strips of arm, both at twelve
    d.line(sc([(cx, cy + 4), (cx - 1, cy - 26)]), fill=OL, width=lw(6.4))
    d.line(sc([(cx, cy + 4), (cx - 1, cy - 26)]), fill=(214, 170, 140, 255), width=lw(4.4))
    d.line(sc([(cx + 2, cy + 4), (cx + 3, cy - 16)]), fill=OL, width=lw(7.6))
    d.line(sc([(cx + 2, cy + 4), (cx + 3, cy - 16)]), fill=(196, 150, 120, 255), width=lw(5.6))
    for k in range(4):
        d.ellipse(sc([(cx - 1.8, cy - 6 - k * 5), (cx - 0.2, cy - 4.6 - k * 5)]), fill=(150, 100, 80, 255))
    d.ellipse(sc([(cx - 3, cy + 1), (cx + 5, cy + 9)]), fill=(120, 200, 110, 255), outline=OL)   # a dab of wasabi, the boss
    dsave(im, 'SignatureMidnightSashimi')


e = nautilus_side(random.Random(9360))
n = nautilus_top(random.Random(9361))
save_all('Fish_Pit_Midnight', e, n)
dial_trophy().save(os.path.join(T, 'Cesspit', 'PitMidnightDial.png'))
braise()
sashimi()
print('ok')
