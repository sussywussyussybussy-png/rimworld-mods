# The stratum's new life, LIX (PitStratumLifeLIX.cs): the compositor blenny of the drowned printing works (a little
# lead-grey blenny speckled like a case of type, with tiny raised letters on it, a long jaw like a composing stick, a
# tall continuous dorsal inked black at the edge and a cirrus over each eye), the wax angelfish of the drowned waxworks
# (a tall angelfish moulded in cream wax with its stripes and its face painted on in rouge and black, its fins dripping
# a little at the trailing edges), the firehouse molly of the drowned fire station (a white dalmatian molly spotted
# black, with a big sail of a dorsal, a red collar of a fin and a brass tag) and the loupe goby of the drowned pawnshop
# (a little brown goby with one great bulging eye ringed in brass like a jeweller's loupe, a pawn ticket on its fin).
#   python art_stratumlife59.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_stratumlife54.py')).read()
exec(src[src.index("import sys"):src.index("BL, BLB, BLL =")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def lw(w): return max(1, int(w * S))


def finrange(line, x0, x1, step, off, h, up=True, k=0.5):
    base = [(at(line, x)[0], at(line, x)[1] + (off if up else -off)) for x in range(x0, x1, step)]
    sg = -1 if up else 1
    return base + [(p[0], p[1] + sg * (2 + h * math.sin(math.pi * (0.1 + 0.8 * i / (len(base) - 1))) ** k)) for i, p in enumerate(reversed(base))]


# ---------------- the compositor blenny
LD, LDB, LDL = (128, 132, 140, 255), (70, 74, 82, 255), (190, 194, 200, 255)
INK = (20, 20, 26, 255)


def blenny_side():
    spine = [(40 + t * 5.0, 118 + 2 * math.sin(t / 27 * math.pi)) for t in range(28)]
    ws = [16, 22, 26, 26, 24, 20, 14]
    top0, bot0 = nosed2(spine, ws, 0.3)
    fx = max(q[0] for q in top0)
    tail = [(46, 112), (26, 104), (24, 118), (26, 132), (46, 124)]
    dor = finrange(top0, 56, 170, 4, 3, 15, k=0.3)
    an = finrange(bot0, 56, 130, 4, 3, 10, up=False, k=0.3)
    im, top, bot, body = side_fish2(spine, ws, LD, LDB, LDL, [tail, dor, an], (110, 114, 122, 240), nose=0.3)
    d = ImageDraw.Draw(im)
    # the ink edge to the long dorsal and anal fins
    half = len(dor) // 2
    d.line(sc(dor[half:]), fill=INK, width=lw(1.6))
    d.line(sc(an[len(an) // 2:]), fill=INK, width=lw(1.4))
    # speckled like type: little raised letters over it
    l = new(); ld = ImageDraw.Draw(l)
    rnd = random.Random(5691)
    for _ in range(46):
        x, y = rnd.uniform(46, fx - 8), rnd.uniform(104, 134)
        ld.rectangle(sc([(x, y), (x + 2.2, y + 2.6)]), fill=rnd.choice([(84, 88, 96, 255), (176, 180, 188, 255), (60, 62, 70, 255)]))
        ld.line(sc([(x + 0.6, y + 0.6), (x + 1.6, y + 2)]), fill=(40, 40, 46, 255), width=lw(0.4))
    im.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(im)
    # the composing-stick jaw: a long straight lower jaw with a little brass knee
    d.polygon(sc([(fx - 14, 124), (fx + 8, 124), (fx + 8, 128), (fx - 14, 129)]), fill=(196, 170, 90, 255), outline=OL)
    d.rectangle(sc([(fx + 4, 120), (fx + 8, 128)]), fill=(214, 186, 100, 255), outline=OL)
    for k in range(5): d.line(sc([(fx - 12 + k * 4, 124), (fx - 12 + k * 4, 128)]), fill=(140, 116, 50, 255), width=lw(0.5))
    eye(d, fx - 9, 108, 3.6, iris=(30, 30, 36, 255))
    d.line(sc(spline([(fx - 10, 104), (fx - 12, 96), (fx - 8, 92)], 6)), fill=OL, width=lw(1.6))        # the cirrus
    d.line(sc(spline([(fx - 10, 104), (fx - 12, 96), (fx - 8, 92)], 6)), fill=INK, width=lw(0.8))
    pec = [(fx - 24, 118)] + [(fx - 24 - math.cos(a) * 16, 124 + math.sin(a) * 9) for a in [(-0.9 + k * 0.3) for k in range(7)]] + [(fx - 24, 128)]
    d.polygon(sc(pec), fill=(150, 154, 162, 230), outline=OL)
    for k in range(5): d.line(sc([(fx - 24, 123), (fx - 24 - math.cos(-0.7 + k * 0.35) * 15, 124 + math.sin(-0.7 + k * 0.35) * 8)]), fill=LDB, width=lw(0.6))
    return im


def blenny_top(rnd):
    L = 140
    fins = [[(106, 174), (96, 196), (112, 190), (128, 196), (118, 174)],
            [(102, 80), (80, 92), (84, 102), (102, 94)], [(122, 80), (144, 92), (140, 102), (122, 94)]]
    ws = [24, 26, 24, 18, 12, 6]
    im = top_fish(L, ws, LD, LDB, fins, rnd, eyes=[(103, 54, 3.2), (121, 54, 3.2)], eyecol=(30, 30, 36, 255))
    body = topbody(L, ws)
    l = new(); ld = ImageDraw.Draw(l)
    for _ in range(40):
        x, y = rnd.uniform(96, 128), rnd.uniform(50, 170)
        ld.rectangle(sc([(x, y), (x + 2.2, y + 2.6)]), fill=rnd.choice([(84, 88, 96, 255), (176, 180, 188, 255), (60, 62, 70, 255)]))
    ld.line(sc([(112, 66), (112, 170)]), fill=INK, width=lw(2.4))
    im.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.line(sc([(112 + s * 9, 50), (112 + s * 12, 42)]), fill=INK, width=lw(1.0))
    return im


# ---------------- the wax angelfish
WX, WXB, WXL = (240, 222, 190, 255), (196, 170, 130, 255), (255, 244, 224, 255)
ROUGE = (206, 80, 86, 255)


def angel_side():
    cx, cy = 116, 118
    body = [(cx + 34 * math.cos(a) * (1 + 0.25 * math.cos(a)), cy + 30 * math.sin(a)) for a in [math.radians(v) for v in range(0, 360, 8)]]
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    dor = [(cx + 20, cy - 26), (cx - 10, cy - 30), (cx - 34, cy - 66), (cx - 40, cy - 60), (cx - 30, cy - 20)]
    an = [(cx + 20, cy + 26), (cx - 10, cy + 30), (cx - 34, cy + 66), (cx - 40, cy + 60), (cx - 30, cy + 20)]
    tail = [(cx - 30, cy - 8), (cx - 54, cy - 20), (cx - 50, cy), (cx - 54, cy + 20), (cx - 30, cy + 8)]
    for f in (dor, an, tail): bd.polygon(sc(f), fill=WXB)
    im.alpha_composite(outlined(back, 0.9))
    d = ImageDraw.Draw(im)
    for f in (dor, an):                                                      # melt at the trailing edges
        for k in range(4):
            x, y = f[2][0] + 2 + k * 3, f[2][1] + (6 + k * 6) * (1 if f is dor else -1)
            d.line(sc([(x, y), (x, y + (5 if f is an else 4))]), fill=WXB, width=lw(1.6))
            d.ellipse(sc([(x - 1.4, y + 3.6), (x + 1.4, y + 6.4)]) if f is an else sc([(x - 1.4, y + 2.6), (x + 1.4, y + 5.4)]), fill=WXB)
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=WX); im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 30, cy - 36), (cx + 30, cy - 10)]), fill=WXL); sd.ellipse(sc([(cx - 30, cy + 10), (cx + 30, cy + 34)]), fill=(214, 190, 150, 200))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), body))
    d = ImageDraw.Draw(im)
    for x in (cx - 14, cx + 6):                                               # painted stripes, a little wobbly
        d.line(sc(spline([(x, cy - 34), (x + 2, cy - 10), (x - 1, cy + 12), (x + 1, cy + 34)], 6)), fill=(30, 26, 30, 255), width=lw(3))
    d.line(sc(spline([(cx - 34, cy - 64), (cx - 20, cy - 40), (cx - 16, cy - 26)], 6)), fill=(30, 26, 30, 255), width=lw(2))
    d.line(sc(spline([(cx - 34, cy + 64), (cx - 20, cy + 40), (cx - 16, cy + 26)], 6)), fill=(30, 26, 30, 255), width=lw(2))
    # the painted face
    d.ellipse(sc([(cx + 22, cy - 4), (cx + 32, cy + 6)]), fill=(240, 150, 150, 160))                   # rouge
    eye(d, cx + 26, cy - 10, 3.6, iris=(40, 60, 120, 255))
    d.line(sc([(cx + 22, cy - 16), (cx + 31, cy - 17)]), fill=(30, 26, 30, 255), width=lw(1.0))         # a painted brow
    d.polygon(sc([(cx + 36, cy + 2), (cx + 42, cy + 4), (cx + 36, cy + 7)]), fill=ROUGE, outline=OL)    # painted lips
    pf = [(cx + 12, cy + 4)] + [(cx + 12 - 18 * math.cos(math.radians(a)), cy + 4 + 18 * math.sin(math.radians(a))) for a in range(10, 61, 6)]
    d.polygon(sc(pf), fill=(250, 236, 210, 220), outline=OL)
    for a in range(16, 58, 10):
        d.line(sc([(cx + 12, cy + 4), (cx + 12 - 16 * math.cos(math.radians(a)), cy + 4 + 16 * math.sin(math.radians(a)))]), fill=WXB, width=lw(0.6))
    return im


def angel_top(rnd):
    L = 110
    fins = [[(106, 150), (98, 170), (112, 166), (126, 170), (118, 150)],
            [(104, 92), (88, 104), (92, 110), (104, 102)], [(120, 92), (136, 104), (132, 110), (120, 102)]]
    ws = [10, 14, 14, 12, 8, 4]
    im = top_fish(L, ws, WX, WXB, fins, rnd, eyes=[(106, 72, 2.8), (118, 72, 2.8)], eyecol=(40, 60, 120, 255))
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 74), (112, 158)]), fill=WXB, width=lw(3))                                         # the tall fins seen edge-on
    for y in (100, 124): d.line(sc([(104, y), (120, y)]), fill=(30, 26, 30, 255), width=lw(2))
    return im


# ---------------- the firehouse molly
MW, MWB, MWL = (244, 244, 240, 255), (190, 190, 186, 255), (255, 255, 255, 255)
FRED = (204, 40, 36, 255)


def molly_side():
    spine = [(44 + t * 4.6, 120) for t in range(28)]
    ws = [16, 26, 34, 36, 34, 28, 20]
    top0, bot0 = nosed2(spine, ws, 0.3)
    fx = max(q[0] for q in top0)
    tail = [(50, 112), (24, 98), (20, 120), (24, 142), (50, 128)]
    sail = finrange(top0, 70, 150, 4, 3, 26, k=0.4)
    an = finrange(bot0, 84, 112, 4, 3, 8, up=False)
    im, top, bot, body = side_fish2(spine, ws, MW, MWB, MWL, [tail, sail, an], (236, 236, 232, 240), nose=0.3)
    d = ImageDraw.Draw(im)
    rnd = random.Random(5692)
    l = new(); ld = ImageDraw.Draw(l)                                        # the dalmatian's spots
    for _ in range(26):
        x, y, r = rnd.uniform(48, fx - 6), rnd.uniform(102, 138), rnd.uniform(1.4, 3.2)
        ld.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(24, 22, 24, 255))
    im.alpha_composite(clip_to(l, body))
    for _ in range(14):
        x, y, r = rnd.uniform(18, 50), rnd.uniform(100, 140), rnd.uniform(1, 2)
        ld2 = ImageDraw.Draw(l)
    tl = new(); td = ImageDraw.Draw(tl)
    for _ in range(14):
        x, y, r = rnd.uniform(22, 50), rnd.uniform(102, 138), rnd.uniform(1, 2)
        td.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(24, 22, 24, 255))
    for _ in range(14):
        x, y, r = rnd.uniform(70, 150), rnd.uniform(70, 104), rnd.uniform(1, 2)
        td.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(24, 22, 24, 255))
    clipm = Image.new('L', im.size, 0); cd = ImageDraw.Draw(clipm); cd.polygon(sc(tail), fill=255); cd.polygon(sc(sail), fill=255)
    tl.putalpha(ImageChops.multiply(tl.split()[3], clipm)); im.alpha_composite(tl)
    d = ImageDraw.Draw(im)
    # the red collar of a fin round its neck, and the brass tag
    cxn = fx - 22
    d.polygon(sc([(cxn - 3, at(top0, cxn)[1] + 1), (cxn + 3, at(top0, cxn)[1] + 1), (cxn + 4, at(bot0, cxn)[1] - 1), (cxn - 2, at(bot0, cxn)[1] - 1)]), fill=FRED, outline=OL)
    ty = at(bot0, cxn)[1]
    d.line(sc([(cxn + 1, ty - 1), (cxn + 1, ty + 4)]), fill=OL, width=lw(0.8))
    d.ellipse(sc([(cxn - 3, ty + 3), (cxn + 5, ty + 11)]), fill=(222, 182, 70, 255), outline=OL)
    eye(d, fx - 10, 112, 3.6, iris=(30, 24, 20, 255))
    d.line(sc([(fx - 1, 122), (fx - 6, 121)]), fill=OL, width=lw(1.2))
    return im


def molly_top(rnd):
    L = 130
    fins = [[(106, 170), (92, 196), (112, 190), (132, 196), (118, 170)],
            [(102, 84), (82, 96), (86, 104), (102, 96)], [(122, 84), (142, 96), (138, 104), (122, 96)]]
    ws = [20, 28, 26, 20, 12, 6]
    im = top_fish(L, ws, MW, MWB, fins, rnd, eyes=[(103, 58, 3.4), (121, 58, 3.4)], eyecol=(30, 24, 20, 255))
    body = topbody(L, ws)
    l = new(); ld = ImageDraw.Draw(l)
    for _ in range(22):
        x, y, r = rnd.uniform(96, 128), rnd.uniform(56, 170), rnd.uniform(1.4, 3)
        ld.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(24, 22, 24, 255))
    ld.rectangle(sc([(94, 70), (130, 75)]), fill=FRED)
    im.alpha_composite(clip_to(l, body))
    return im


# ---------------- the loupe goby
GB, GBB, GBL = (150, 112, 74, 255), (92, 66, 40, 255), (210, 180, 140, 255)


def loupe_side():
    spine = [(44 + t * 4.8, 120) for t in range(28)]
    ws = [14, 22, 30, 34, 34, 32, 28]
    top0, bot0 = nosed2(spine, ws, 0.34)
    fx = max(q[0] for q in top0)
    tail = [(48, 114), (26, 104), (22, 120), (26, 136), (48, 126)]
    d1 = finrange(top0, 80, 110, 4, 3, 12)
    d2 = finrange(top0, 120, 150, 4, 3, 9)
    an = finrange(bot0, 84, 120, 4, 3, 7, up=False)
    pel = [(fx - 30, 134), (fx - 40, 146), (fx - 22, 146)]
    im, top, bot, body = side_fish2(spine, ws, GB, GBB, GBL, [tail, d1, d2, an, pel], (120, 90, 60, 230), nose=0.34)
    rnd = random.Random(5693)
    l = new(); ld = ImageDraw.Draw(l)
    for _ in range(40):
        x, y, r = rnd.uniform(46, fx - 6), rnd.uniform(102, 138), rnd.uniform(0.8, 1.8)
        ld.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([GBB, (196, 160, 110, 255)]))
    im.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(im)
    # the pawn ticket on its second dorsal, tied on with string
    tx, ty = 134, at(top0, 134)[1] - 10
    d.line(sc([(tx, ty + 2), (tx + 4, ty + 8)]), fill=(80, 70, 60, 255), width=lw(0.7))
    d.polygon(sc([(tx - 8, ty - 6), (tx + 6, ty - 8), (tx + 8, ty + 4), (tx - 6, ty + 6)]), fill=(236, 214, 150, 255), outline=OL)
    d.line(sc([(tx - 4, ty - 3), (tx + 3, ty - 4)]), fill=(150, 40, 40, 255), width=lw(0.8))
    d.line(sc([(tx - 3, ty + 1), (tx + 4, ty)]), fill=(80, 70, 60, 255), width=lw(0.6))
    # the great loupe eye, bulging, ringed in brass
    ex, ey = fx - 12, 108
    d.ellipse(sc([(ex - 9, ey - 9), (ex + 9, ey + 9)]), fill=(214, 176, 70, 255), outline=OL)
    d.ellipse(sc([(ex - 6.6, ey - 6.6), (ex + 6.6, ey + 6.6)]), fill=(196, 220, 230, 255), outline=OL)
    d.ellipse(sc([(ex - 3.4, ey - 3.4), (ex + 3.4, ey + 3.4)]), fill=(20, 20, 26, 255))
    d.ellipse(sc([(ex - 4.6, ey - 5), (ex - 1.6, ey - 2)]), fill=(255, 255, 255, 255))
    for k in range(8):
        a = k * math.pi / 4
        d.ellipse(sc([(ex + math.cos(a) * 7.8 - 0.6, ey + math.sin(a) * 7.8 - 0.6), (ex + math.cos(a) * 7.8 + 0.6, ey + math.sin(a) * 7.8 + 0.6)]), fill=(140, 110, 40, 255))
    d.line(sc([(fx - 1, 124), (fx - 9, 126)]), fill=OL, width=lw(1.2))
    pec = [(fx - 28, 118)] + [(fx - 28 - math.cos(a) * 16, 124 + math.sin(a) * 9) for a in [(-0.9 + k * 0.3) for k in range(7)]] + [(fx - 28, 128)]
    d.polygon(sc(pec), fill=(170, 134, 96, 230), outline=OL)
    return im


def loupe_top(rnd):
    L = 130
    fins = [[(106, 168), (96, 190), (112, 184), (128, 190), (118, 168)],
            [(100, 84), (80, 96), (84, 104), (100, 96)], [(124, 84), (144, 96), (140, 104), (124, 96)]]
    ws = [24, 30, 26, 18, 10, 5]
    im = top_fish(L, ws, GB, GBB, fins, rnd, eyes=[(101, 58, 2.2)], eyecol=(20, 20, 26, 255))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(116, 50), (132, 66)]), fill=(214, 176, 70, 255), outline=OL)                          # the loupe, from above
    d.ellipse(sc([(119, 53), (129, 63)]), fill=(196, 220, 230, 255), outline=OL)
    d.ellipse(sc([(122, 56), (126, 60)]), fill=(20, 20, 26, 255))
    return im


r = random.Random(5690)
save_all('Fish_Pit_CompositorBlenny', blenny_side(), blenny_top(r))
save_all('Fish_Pit_WaxAngelfish', angel_side(), angel_top(r))
save_all('Fish_Pit_FirehouseMolly', molly_side(), molly_top(r))
save_all('Fish_Pit_LoupeGoby', loupe_side(), loupe_top(r))
print('ok')
