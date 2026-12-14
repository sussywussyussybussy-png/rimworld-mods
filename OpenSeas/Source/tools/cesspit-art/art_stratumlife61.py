# The stratum's new life, LXI (PitStratumLifeLXI.cs): the spark plug blenny of the drowned motor garage (a long blenny
# whose body is white and glossy and ribbed like a spark plug's porcelain, its head a hexagon of dull steel like the
# plug's nut, and on its snout a little bent hook of a barbel with a blue spark at the gap), the christening sprat of the
# drowned boatyard (a slim sprat, bottle-green on the back and silver below, with a collar of gold foil behind its head
# and a white label of a patch on its side), the miller's thumb of the drowned watermill (a bullhead, all broad flat head
# and big fan pectorals, mottled brown and dusted white with old meal) and the thumbprint loach of the drowned pottery (a
# long terracotta loach covered in whorls like the prints of a potter's thumbs on wet clay, with barbels).
#   python art_stratumlife61.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_stratumlife54.py')).read()
exec(src[src.index("import sys"):src.index("BL, BLB, BLL =")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def lw(w): return max(1, int(w * S))


def finrange(line, x0, x1, step, off, h, up=True, k=0.5):
    base = [(at(line, x)[0], at(line, x)[1] + (off if up else -off)) for x in range(x0, x1, step)]
    sg = -1 if up else 1
    return base + [(p[0], p[1] + sg * (2 + h * math.sin(math.pi * (0.1 + 0.8 * i / (len(base) - 1))) ** k)) for i, p in enumerate(reversed(base))]


# ---------------- the spark plug blenny
PW, PWB, PWL = (238, 236, 230, 255), (170, 168, 164, 255), (255, 255, 252, 255)
STEEL, STEELD = (150, 154, 160, 255), (92, 96, 104, 255)
SPARK = (120, 190, 255, 255)


def spark(d, x, y):
    for a in range(0, 360, 45):
        r = 5 if a % 90 == 0 else 3
        d.line(sc([(x, y), (x + r * math.cos(math.radians(a)), y + r * math.sin(math.radians(a)))]), fill=SPARK, width=lw(0.9))
    d.ellipse(sc([(x - 1.5, y - 1.5), (x + 1.5, y + 1.5)]), fill=(240, 250, 255, 255))


def plug_side():
    spine = [(30 + t * 5.6, 122) for t in range(28)]
    ws = [10, 16, 20, 22, 22, 22, 20]
    top0, bot0 = nosed2(spine, ws, 0.3)
    fx = max(q[0] for q in top0)
    tail = [(36, 117), (16, 106), (22, 122), (16, 138), (36, 127)]
    dor = finrange(top0, 50, int(fx) - 40, 4, 3, 7)
    an = finrange(bot0, 60, int(fx) - 50, 4, 3, 6, up=False)
    im, top, bot, body = side_fish2(spine, ws, PW, PWB, PWL, [tail, dor, an], (110, 84, 60, 240), nose=0.3)
    rb = new(); rd = ImageDraw.Draw(rb)
    for k in range(7):                                                   # the porcelain's ribs
        x = 70 + k * 10
        rd.line(sc([(x, 100), (x - 2, 146)]), fill=PWB, width=lw(1.4))
        rd.line(sc([(x + 2, 100), (x, 146)]), fill=PWL, width=lw(1.0))
    im.alpha_composite(clip_to(rb, body))
    hx = new(); hd = ImageDraw.Draw(hx)                                  # the head, a steel nut
    hd.polygon(sc([(fx - 34, 104), (fx - 18, 98), (fx - 2, 108), (fx - 2, 136), (fx - 18, 146), (fx - 34, 140)]), fill=STEEL)
    hd.line(sc([(fx - 18, 98), (fx - 18, 146)]), fill=STEELD, width=lw(1.2))
    hd.line(sc([(fx - 30, 106), (fx - 30, 138)]), fill=(200, 204, 210, 255), width=lw(1.2))
    im.alpha_composite(clip_to(hx, body))
    d = ImageDraw.Draw(im)
    eye(d, fx - 12, 114, 3.6, iris=(40, 40, 50, 255))
    for k in range(3): d.line(sc(spline([(fx - 22 - k * 4, 112), (fx - 24 - k * 4, 122), (fx - 22 - k * 4, 132)], 6)), fill=STEELD, width=lw(0.9))
    # the electrode: a little bent hook of a barbel off the snout, the spark in its gap
    d.line(sc([(fx - 2, 126), (fx + 10, 126), (fx + 10, 118)]), fill=OL, width=lw(2.4))
    d.line(sc([(fx - 2, 126), (fx + 10, 126), (fx + 10, 118)]), fill=STEELD, width=lw(1.2))
    d.line(sc([(fx - 2, 118), (fx + 5, 118)]), fill=OL, width=lw(2.4))
    d.line(sc([(fx - 2, 118), (fx + 5, 118)]), fill=STEEL, width=lw(1.2))
    spark(d, fx + 8, 118)
    pf = [(fx - 40, 130)] + [(fx - 40 - 14 * math.cos(math.radians(a)), 130 + 12 * math.sin(math.radians(a))) for a in range(-10, 61, 8)]
    d.polygon(sc(pf), fill=(130, 100, 72, 220), outline=OL)
    return im


def plug_top(rnd):
    L = 160
    fins = [[(106, 186), (94, 204), (112, 198), (130, 204), (118, 186)],
            [(102, 76), (80, 92), (86, 100), (102, 90)], [(122, 76), (144, 92), (138, 100), (122, 90)]]
    im = top_fish(L, [12, 16, 16, 15, 12, 7], PW, PWB, fins, rnd, eyes=[(104, 44, 3.0), (120, 44, 3.0)], eyecol=(40, 40, 50, 255))
    d = ImageDraw.Draw(im)
    for k in range(7): d.line(sc([(100, 80 + k * 12), (124, 80 + k * 12)]), fill=PWB, width=lw(1.2))
    d.polygon(sc([(104, 34), (120, 34), (126, 46), (120, 60), (104, 60), (98, 46)]), fill=STEEL, outline=OL)
    for s in (-1, 1): eye(d, 112 + s * 8, 46, 2.8, iris=(40, 40, 50, 255))
    d.line(sc([(112, 34), (112, 22), (118, 22)]), fill=STEELD, width=lw(1.6))
    spark(d, 116, 22)
    return im


# ---------------- the christening sprat
CG, CGB, CGL = (180, 196, 190, 255), (30, 80, 52, 255), (236, 244, 240, 255)
FOIL, FOILD = (230, 190, 70, 255), (170, 130, 40, 255)


def sprat_side():
    spine = [(40 + t * 5.4, 120) for t in range(28)]
    ws = [10, 16, 22, 24, 22, 18, 14]
    top0, bot0 = nosed2(spine, ws, 0.3)
    fx = max(q[0] for q in top0)
    tail = [(46, 115), (22, 100), (30, 120), (22, 140), (46, 125)]
    dor = finrange(top0, 100, 128, 4, 3, 12)
    im, top, bot, body = side_fish2(spine, ws, CG, CGB, CGL, [tail, dor], (60, 110, 80, 230), nose=0.3)
    gl = new(); gd = ImageDraw.Draw(gl)
    gd.polygon(sc([(30, 120)] + [at(top0, x) for x in range(40, int(fx), 4)] + [(fx, 116)]), fill=(26, 76, 48, 255))   # the bottle-green back
    gd.line(sc([(60, 110), (fx - 30, 108)]), fill=(140, 210, 170, 200), width=lw(1.6))                                   # its glass shine
    im.alpha_composite(clip_to(gl.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    fo = new(); fd = ImageDraw.Draw(fo)                                                                                   # the gold foil collar
    fd.polygon(sc([(fx - 40, 96), (fx - 28, 96), (fx - 26, 146), (fx - 42, 146)]), fill=FOIL)
    for k in range(4): fd.line(sc([(fx - 40 + k * 4, 96), (fx - 41 + k * 4, 146)]), fill=FOILD, width=lw(0.8))
    fd.rectangle(sc([(76, 118), (104, 132)]), fill=(250, 248, 240, 255))                                                  # the label
    fd.rectangle(sc([(78, 120), (102, 130)]), outline=(200, 60, 60, 255), width=lw(0.8))
    fd.line(sc([(82, 125), (98, 125)]), fill=(120, 110, 100, 255), width=lw(0.8))
    im.alpha_composite(clip_to(fo, body))
    d = ImageDraw.Draw(im)
    eye(d, fx - 12, 116, 3.6, iris=(30, 50, 40, 255))
    d.line(sc([(fx - 2, 124), (fx + 3, 124)]), fill=OL, width=lw(1.0))
    for k in range(5):                                                                                                    # the bubbles off it
        x, y, r = fx + 4 + k * 5, 108 - k * 6, 1.6 + k * 0.5
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(220, 240, 250, 230), width=lw(0.7))
    pf = [(fx - 30, 126)] + [(fx - 30 - 12 * math.cos(math.radians(a)), 126 + 9 * math.sin(math.radians(a))) for a in range(-20, 51, 8)]
    d.polygon(sc(pf), fill=(200, 220, 210, 220), outline=OL)
    return im


def sprat_top(rnd):
    L = 150
    fins = [[(106, 180), (94, 198), (112, 192), (130, 198), (118, 180)],
            [(104, 78), (88, 90), (92, 96), (104, 90)], [(120, 78), (136, 90), (132, 96), (120, 90)]]
    im = top_fish(L, [12, 18, 18, 14, 10, 6], (40, 96, 64, 255), CGB, fins, rnd, eyes=[(104, 52, 3.0), (120, 52, 3.0)], eyecol=(30, 50, 40, 255))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(102, 64), (122, 72)]), fill=FOIL, outline=OL)
    d.line(sc([(112, 80), (112, 170)]), fill=(140, 210, 170, 200), width=lw(1.4))
    return im


# ---------------- the miller's thumb
MT, MTB, MTL = (130, 104, 76, 255), (70, 54, 40, 255), (210, 190, 160, 255)
MEAL = (246, 242, 230, 255)


def meal(im, body, rnd, box, n=90):
    m = new(); md = ImageDraw.Draw(m)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        r = rnd.uniform(0.6, 1.6)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=MEAL[:3] + (rnd.randint(150, 240),))
    im.alpha_composite(clip_to(m, body))


def thumb_side():
    rnd = random.Random(5612)
    spine = [(40 + t * 5.4, 124) for t in range(28)]
    ws = [10, 16, 22, 28, 34, 40, 38]
    top0, bot0 = nosed2(spine, ws, 0.28)
    fx = max(q[0] for q in top0)
    tail = [(46, 119), (26, 108), (24, 124), (26, 140), (46, 129)]
    dor1 = finrange(top0, int(fx) - 66, int(fx) - 44, 3, 3, 8)
    dor2 = finrange(top0, 56, int(fx) - 68, 4, 3, 10)
    an = finrange(bot0, 56, int(fx) - 60, 4, 3, 8, up=False)
    im, top, bot, body = side_fish2(spine, ws, MT, MTB, MTL, [tail, dor1, dor2, an], (110, 88, 64, 235), nose=0.28)
    mt = new(); md = ImageDraw.Draw(mt)
    for _ in range(20):                                                                                                   # the mottle
        x, y = rnd.uniform(46, fx), rnd.uniform(100, 136)
        r = rnd.uniform(3, 7)
        md.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=MTB[:3] + (150,))
    im.alpha_composite(clip_to(mt.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    meal(im, body, rnd, (44, 96, fx, 118), 120)
    d = ImageDraw.Draw(im)
    eye(d, fx - 16, 108, 4.4, iris=(160, 120, 40, 255))
    d.line(sc(spline([(fx - 2, 132), (fx - 12, 136), (fx - 24, 134)], 6)), fill=OL, width=lw(1.4))                        # the wide mouth
    d.line(sc([(fx - 30, 116), (fx - 38, 122)]), fill=MTB, width=lw(1.4))                                                 # the gill spine
    # the great fan pectoral
    pf = [(fx - 40, 128)] + [(fx - 40 - 34 * math.cos(math.radians(a)), 128 + 30 * math.sin(math.radians(a))) for a in range(-40, 71, 6)]
    d.polygon(sc(pf), fill=(150, 124, 92, 225), outline=OL)
    for a in range(-34, 66, 10):
        d.line(sc([(fx - 40, 128), (fx - 40 - 32 * math.cos(math.radians(a)), 128 + 28 * math.sin(math.radians(a)))]), fill=MTB, width=lw(0.7))
    for _ in range(14):
        a = math.radians(rnd.uniform(-30, 60)); r = rnd.uniform(10, 30)
        x, y = fx - 40 - r * math.cos(a), 128 + r * math.sin(a)
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=MTB)
    return im


def thumb_top(rnd):
    cx = 112
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(cx - 4, 176), (cx - 16, 200), (cx, 194), (cx + 16, 200), (cx + 4, 176)]), fill=(110, 88, 64, 240))
    for s in (-1, 1):
        pf = [(cx + s * 22, 80)] + [(cx + s * (22 + 52 * math.cos(math.radians(a))), 80 + 44 * math.sin(math.radians(a))) for a in range(-50, 71, 6)]
        fd.polygon(sc(pf), fill=(150, 124, 92, 240))
        for a in range(-44, 66, 10): fd.line(sc([(cx + s * 22, 80), (cx + s * (22 + 50 * math.cos(math.radians(a))), 80 + 42 * math.sin(math.radians(a)))]), fill=MTB, width=lw(0.7))
    im.alpha_composite(outlined(fl, 0.9))
    body = poly(*nosed([(cx, 34 + t * 4.8) for t in range(31)], [34, 40, 36, 28, 20, 14, 10, 7], 0.12))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=MT); im.alpha_composite(outlined(b, 1.0))
    mt = new(); md = ImageDraw.Draw(mt)
    for _ in range(16):
        x, y = rnd.uniform(cx - 30, cx + 30), rnd.uniform(40, 170)
        r = rnd.uniform(3, 7)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=MTB[:3] + (150,))
    im.alpha_composite(clip_to(mt.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    meal(im, body, rnd, (cx - 34, 34, cx + 34, 180), 160)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 14, 52, 3.6, iris=(160, 120, 40, 255))
    return im


# ---------------- the thumbprint loach
TL, TLB, TLL = (196, 110, 68, 255), (110, 50, 28, 255), (236, 170, 128, 255)


def whorl(d, x, y, r, col):
    for k in range(5):
        rr = r * (1 - k * 0.18)
        d.arc(sc([(x - rr, y - rr * 0.8), (x + rr, y + rr * 0.8)]), 20 + k * 25, 330 - k * 10, fill=col, width=lw(1.2))


def loach_side():
    rnd = random.Random(5613)
    spine = [(24 + t * 6.2, 122 + math.sin(t / 27 * math.pi * 2) * 3) for t in range(28)]
    ws = [10, 14, 16, 18, 18, 18, 16]
    top0, bot0 = nosed2(spine, ws, 0.25)
    fx = max(q[0] for q in top0)
    tail = [(30, 116), (12, 108), (14, 124), (12, 136), (30, 128)]
    dor = finrange(top0, 100, 124, 4, 3, 7)
    im, top, bot, body = side_fish2(spine, ws, TL, TLB, TLL, [tail, dor], (170, 92, 58, 235), nose=0.25)
    wl = new(); wd = ImageDraw.Draw(wl)
    for k in range(9):                                                                                                    # the thumbprints
        x, y = 40 + k * (fx - 60) / 8 + rnd.uniform(-2, 2), 122 + rnd.uniform(-4, 4) + math.sin((40 + k * (fx - 60) / 8) / 168 * math.pi * 2) * 3
        whorl(wd, x, y, rnd.uniform(6, 8), TLB)
    im.alpha_composite(clip_to(wl, body))
    d = ImageDraw.Draw(im)
    eye(d, fx - 10, 116, 2.8, iris=(60, 30, 20, 255))
    for k in range(3):                                                                                                    # the barbels
        d.line(sc(spline([(fx - 2, 126), (fx + 6 + k * 2, 130 + k * 3), (fx + 10 + k * 3, 136 + k * 4)], 6)), fill=OL, width=lw(1.4))
        d.line(sc(spline([(fx - 2, 126), (fx + 6 + k * 2, 130 + k * 3), (fx + 10 + k * 3, 136 + k * 4)], 6)), fill=TLL, width=lw(0.6))
    pf = [(fx - 26, 128)] + [(fx - 26 - 12 * math.cos(math.radians(a)), 128 + 9 * math.sin(math.radians(a))) for a in range(-20, 51, 8)]
    d.polygon(sc(pf), fill=(210, 130, 90, 220), outline=OL)
    return im


def loach_top(rnd):
    L = 176
    fins = [[(106, 192), (96, 208), (112, 204), (128, 208), (118, 192)],
            [(104, 64), (90, 74), (94, 80), (104, 74)], [(120, 64), (134, 74), (130, 80), (120, 74)]]
    im = top_fish(L, [10, 13, 13, 13, 11, 7], TL, TLB, fins, rnd, eyes=[(106, 36, 2.4), (118, 36, 2.4)], eyecol=(60, 30, 20, 255))
    d = ImageDraw.Draw(im)
    for k in range(8): whorl(d, 112 + rnd.uniform(-4, 4), 54 + k * 17, 6, TLB)
    for s in (-1, 1): d.line(sc([(112 + s * 3, 26), (112 + s * 10, 16)]), fill=TLL, width=lw(0.8))
    return im


r = random.Random(5610)
save_all('Fish_Pit_SparkPlugBlenny', plug_side(), plug_top(r))
save_all('Fish_Pit_ChristeningSprat', sprat_side(), sprat_top(r))
save_all('Fish_Pit_MillersThumb', thumb_side(), thumb_top(r))
save_all('Fish_Pit_ThumbprintLoach', loach_side(), loach_top(r))
print('ok')
