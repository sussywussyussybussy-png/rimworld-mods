# Redraw 582: four more creatures that were land birds with a fish's tail stuck on, and nothing else of the sea.
#  - The pruner of the egg orchard: was a red crossbill finch. Now a pruner parrotfish, the fish that already has a
#    bird's beak: a stocky brick-red parrotfish in big rounded scales, its fused beak crossed at the tips like a pair
#    of shears, the finch's dusky wing become a dark pectoral, a dark eye-stripe, a rounded tail.
#  - The ladle of the drowned kitchen: was a shoveler duck. Now a ladle paddlefish, the fish with a duck's bill: the
#    drake's glossy green head and white collar ring, chestnut flanks and a white breast on a long sturgeon-like body
#    with a row of bony scutes and a shark's tail, and the paddlefish's long flat snout widened at the tip into a
#    ladle's bowl.
#  - The clapper of the field of bells: was an oropendola. Now a clapper croaker, the drumfish that booms: a deep
#    chestnut croaker with a black head and a pale ivory shield of a snout where the oropendola's casque was, a long
#    black dorsal, and the bright yellow tail kept as a rounded yellow tail fin; little rings of sound off its side.
#  - The wick of the drowned lighthouse: was a black kite with a burning stick. Now a wick hawkfish, the fish that
#    perches: a mottled brown hawkfish with a pale streaked head, tufts of cirri on the tips of its dorsal spines, its
#    thick lower pectoral rays splayed under it like talons, a forked tail, and the lit stick held crossways in its mouth.
#   python art_redraw582.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def scales(out, body, rnd, box, col, r=4.0, step=6.5):
    sl = new(); sd = ImageDraw.Draw(sl)
    (x0, y0), (x1, y1) = box
    row = 0; y = y0
    while y < y1:
        x = x0 + (step / 2 if row % 2 else 0)
        while x < x1:
            sd.arc(sc([(x - r, y - r), (x + r, y + r)]), 90, 270, fill=col, width=lw(0.7))
            x += step
        y += step * 0.8; row += 1
    out.alpha_composite(clip_to(sl, body))


def rounded_tail(d, x, y, h, L, col, ray, n=9):
    pts = [(x, y - 5)] + [(x - L * 0.75 - L * 0.25 * math.cos(math.radians(a)), y + h * math.sin(math.radians(a))) for a in range(-90, 91, 10)] + [(x, y + 5)]
    d.polygon(sc(pts), fill=col, outline=OL)
    for k in range(n):
        a = -80 + 160 * k / (n - 1)
        d.line(sc([(x, y), (x - L * 0.75 - L * 0.22 * math.cos(math.radians(a)), y + h * 0.92 * math.sin(math.radians(a)))]), fill=ray, width=lw(0.7))


# ---------------- the pruner parrotfish
PR, PRD, PRL = (184, 56, 40, 255), (110, 30, 26, 255), (226, 112, 84, 255)
BEAK = (226, 210, 170, 255)


def parrot_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(170 - t * 4.2, 112) for t in range(24)]
    top, bot, body = body_of(spine, [26, 40, 46, 44, 36, 24, 14], 0.2)
    tx, ty = spine[-1]
    rounded_tail(d, tx + 4, ty, 22, 30, PR, PRD)
    d.polygon(sc([(140, at(top, 140)[1] + 2)] + [(136 - k * 8, at(top, 136 - k * 8)[1] - 9 - (k % 2)) for k in range(9)] + [(66, at(top, 66)[1] + 2)]), fill=PRD, outline=OL)
    d.polygon(sc([(110, at(bot, 110)[1] - 2), (100, at(bot, 100)[1] + 9), (76, at(bot, 76)[1] + 8), (70, at(bot, 70)[1] - 2)]), fill=PRD, outline=OL)
    out = outlined(layer_poly(body, PR), 1.0)
    soft(out, body, [([(70, 84), (170, 104)], PRL[:3] + (170,)), ([(70, 122), (170, 140)], PRD[:3] + (110,))], 5)
    scales(out, body, rnd, ((64, 86), (150, 140)), PRD[:3] + (170,), 4.2, 7)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    # the crossed beak, two shear blades
    d.polygon(sc([(hx - 6, hy - 7), (hx + 12, hy - 2), (hx + 16, hy + 5), (hx + 6, hy), (hx - 6, hy - 1)]), fill=BEAK, outline=OL)
    d.polygon(sc([(hx - 6, hy + 7), (hx + 12, hy + 2), (hx + 15, hy - 5), (hx + 6, hy), (hx - 6, hy + 1)]), fill=(206, 188, 146, 255), outline=OL)
    d.line(sc([(hx - 18, hy - 6), (hx - 4, hy - 4)]), fill=PRD, width=lw(3))                    # the eye-stripe
    eye(d, hx - 12, hy - 6, 4.0, iris=(40, 16, 10, 255))
    d.arc(sc([(hx - 34, hy - 16), (hx - 22, hy + 14)]), 300, 60, fill=PRD, width=lw(1.4))      # gill cover
    # the dusky wing become a dark pectoral with two pale bars
    pec = spline([(140, 114), (128, 102), (104, 104), (110, 120), (138, 122)], 20)
    d.polygon(sc(pec), fill=PRD, outline=OL)
    for k in range(2): d.line(sc([(130 - k * 10, 106), (126 - k * 10, 118)]), fill=PRL, width=lw(1.4))
    return im


def parrot_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 4, 158), (cx - 20, 190), (cx, 196), (cx + 20, 190), (cx + 4, 158)]), fill=PR, outline=OL)
    for s in (-1, 1): fan(d, cx + s * 14, 84, 90 - s * 80 - 20, 90 - s * 80 + 20, 26, PRD, PR, 8)
    spine = [(cx, 40 + t * 4.8) for t in range(25)]
    top, bot = nosed(spine, [12, 22, 26, 24, 18, 12, 6], 0.24)
    body = poly(top, bot)
    out = outlined(layer_poly(body, PR), 1.0)
    soft(out, body, [([(cx - 4, 48), (cx + 4, 150)], PRD[:3] + (180,))], 4)
    scales(out, body, rnd, ((cx - 26, 60), (cx + 26, 160)), PRD[:3] + (150,), 3.6, 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 6, 42), (cx + 4, 26), (cx + 6, 42)]), fill=BEAK, outline=OL)
    d.polygon(sc([(cx + 6, 42), (cx - 4, 26), (cx - 6, 42)]), fill=(206, 188, 146, 255), outline=OL)
    for s in (-1, 1): eye(d, cx + s * 9, 52, 3.0, iris=(40, 16, 10, 255))
    return im


# ---------------- the ladle paddlefish
GRN, GRND = (30, 110, 70, 255), (14, 54, 36, 255)
CHS, CHSD = (150, 74, 40, 255), (94, 44, 24, 255)
PW, PG = (232, 230, 222, 255), (112, 116, 112, 255)


def paddle_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(160 - t * 5.0, 116 + math.sin(t / 23 * math.pi) * 2) for t in range(24)]
    top, bot, body = body_of(spine, [28, 34, 34, 30, 22, 14, 8], 0.08)
    tx, ty = spine[-1]
    # the shark's tail, the upper lobe long
    d.polygon(sc([(tx + 6, ty - 4), (tx - 30, ty - 28), (tx - 20, ty - 4), (tx - 14, ty + 12), (tx + 6, ty + 4)]), fill=PG, outline=OL)
    for k in range(6): d.line(sc([(tx + 4, ty), (tx - 28 + k * 3, ty - 26 + k * 7)]), fill=(80, 84, 82, 255), width=lw(0.6))
    d.polygon(sc([(84, at(top, 84)[1] + 2), (76, at(top, 76)[1] - 14), (62, at(top, 62)[1] + 2)]), fill=PG, outline=OL)
    d.polygon(sc([(80, at(bot, 80)[1] - 2), (72, at(bot, 72)[1] + 12), (60, at(bot, 60)[1] - 2)]), fill=PG, outline=OL)
    out = outlined(layer_poly(body, CHS), 1.0)
    hd = new(); hdd = ImageDraw.Draw(hd)
    hdd.polygon(sc([(130, 80), (180, 80), (180, 150), (128, 150)]), fill=GRN)                # the green head
    hdd.rectangle(sc([(124, 80), (130, 150)]), fill=PW)                                        # the white collar ring
    hdd.polygon(sc([(124, 118), (90, 128), (40, 128), (40, 150), (124, 150)]), fill=PW)        # the white breast and belly
    hdd.polygon(sc([(124, 122), (90, 130), (40, 130), (40, 152), (124, 152)]), fill=PW)
    out.alpha_composite(clip_to(hd, body))
    soft(out, body, [([(40, 90), (170, 106)], (255, 255, 255, 60)), ([(134, 86), (166, 100)], (90, 200, 150, 140))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(9):                                                                         # the row of bony scutes
        x = 122 - k * 9; y = at(top, x)[1] + 3
        d.polygon(sc([(x - 3, y + 2), (x, y - 2), (x + 3, y + 2), (x, y + 4)]), fill=(200, 196, 180, 255), outline=OL)
    hx, hy = max(top + bot, key=lambda q: q[0])
    # the paddle snout, widening at the tip into the ladle's bowl
    sn = [(hx - 4, hy - 4), (hx + 20, hy - 3), (hx + 28, hy - 8), (hx + 40, hy - 7), (hx + 44, hy), (hx + 40, hy + 6), (hx + 28, hy + 6), (hx + 20, hy + 3), (hx - 4, hy + 4)]
    d.polygon(sc(sn), fill=(40, 44, 40, 255), outline=OL)
    d.ellipse(sc([(hx + 28, hy - 5), (hx + 41, hy + 4)]), fill=(70, 76, 70, 255))
    eye(d, hx - 12, hy - 4, 3.4, iris=(200, 160, 30, 255))
    d.arc(sc([(hx - 30, hy - 16), (hx - 18, hy + 16)]), 300, 60, fill=GRND, width=lw(1.4))
    fan(d, 122, 132, 60, 140, 18, CHSD, CHS, 10)                                               # the pectoral, chestnut
    return im


def paddle_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 3, 168), (cx - 16, 196), (cx, 190), (cx + 10, 204), (cx + 3, 168)]), fill=PG, outline=OL)
    for s in (-1, 1): fan(d, cx + s * 10, 96, 90 - s * 70 - 18, 90 - s * 70 + 18, 22, CHSD, CHS, 8)
    spine = [(cx, 70 + t * 4.2) for t in range(24)]
    top, bot = nosed(spine, [14, 16, 16, 14, 10, 6, 4], 0.1)
    body = poly(top, bot)
    out = outlined(layer_poly(body, CHS), 1.0)
    hd = new(); ImageDraw.Draw(hd).rectangle(sc([(cx - 30, 60), (cx + 30, 92)]), fill=GRN); ImageDraw.Draw(hd).rectangle(sc([(cx - 30, 92), (cx + 30, 97)]), fill=PW)
    out.alpha_composite(clip_to(hd, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(9): d.ellipse(sc([(cx - 2.5, 104 + k * 7), (cx + 2.5, 109 + k * 7)]), fill=(200, 196, 180, 255), outline=OL)
    d.polygon(sc([(cx - 4, 72), (cx - 3, 46), (cx - 12, 30), (cx - 8, 16), (cx + 8, 16), (cx + 12, 30), (cx + 3, 46), (cx + 4, 72)]), fill=(40, 44, 40, 255), outline=OL)
    d.ellipse(sc([(cx - 8, 18), (cx + 8, 32)]), fill=(70, 76, 70, 255))
    for s in (-1, 1): eye(d, cx + s * 8, 78, 2.6, iris=(200, 160, 30, 255))
    return im


# ---------------- the clapper croaker
CK, CKD, CKL = (128, 56, 30, 255), (70, 30, 18, 255), (176, 92, 54, 255)
BLKH, IVORY, YEL, YELD = (26, 22, 22, 255), (236, 226, 196, 255), (246, 204, 40, 255), (190, 140, 20, 255)


def croaker_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(168 - t * 4.4, 112 + (t / 23) * 4) for t in range(24)]
    top, bot, body = body_of(spine, [34, 50, 52, 46, 36, 22, 12], 0.24)
    tx, ty = spine[-1]
    rounded_tail(d, tx + 4, ty, 24, 34, YEL, YELD, 11)
    # the long dorsal, a spiny front and a soft back, black
    dor = [(150, at(top, 150)[1] + 3), (144, at(top, 144)[1] - 16), (132, at(top, 132)[1] - 18), (122, at(top, 122)[1] - 8), (116, at(top, 116)[1] - 4)] + [(110 - k * 7, at(top, 110 - k * 7)[1] - 10) for k in range(8)] + [(56, at(top, 56)[1] + 2)]
    d.polygon(sc(dor), fill=BLKH, outline=OL)
    for k in range(4): d.line(sc([(148 - k * 7, at(top, 148 - k * 7)[1]), (146 - k * 7, at(top, 146 - k * 7)[1] - 16)]), fill=(80, 70, 66, 255), width=lw(0.7))
    d.polygon(sc([(96, at(bot, 96)[1] - 2), (88, at(bot, 88)[1] + 14), (72, at(bot, 72)[1] + 10), (68, at(bot, 68)[1] - 2)]), fill=CKD, outline=OL)
    out = outlined(layer_poly(body, CK), 1.0)
    hd = new(); ImageDraw.Draw(hd).polygon(sc([(140, 70), (190, 70), (190, 160), (134, 160)]), fill=BLKH)
    out.alpha_composite(clip_to(hd.filter(ImageFilter.GaussianBlur(2 * S)), body))
    soft(out, body, [([(60, 80), (140, 104)], CKL[:3] + (150,)), ([(60, 124), (150, 146)], CKD[:3] + (130,))], 5)
    scales(out, body, rnd, ((56, 82), (134, 144)), CKD[:3] + (150,), 4.0, 7)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(136, 100), (110, 104), (80, 110), (58, 114)], 10)), fill=CKL, width=lw(1.2))   # the lateral line, reaching the tail
    hx, hy = max(top + bot, key=lambda q: q[0])
    # the ivory shield of a snout, the oropendola's casque
    d.polygon(sc([(hx - 18, hy - 16), (hx - 2, hy - 10), (hx + 10, hy - 2), (hx + 12, hy + 3), (hx - 2, hy + 2), (hx - 14, hy - 6)]), fill=IVORY, outline=OL)
    d.line(sc([(hx - 4, hy + 4), (hx + 8, hy + 5)]), fill=OL, width=lw(1.2))                    # the mouth, under it
    eye(d, hx - 16, hy - 4, 4.2, iris=(80, 140, 200, 255))
    d.arc(sc([(hx - 40, hy - 18), (hx - 26, hy + 18)]), 300, 60, fill=(70, 66, 64, 255), width=lw(1.4))
    fan(d, 132, 120, 100, 200, 22, CKD, CK, 10)                                                # the pectoral
    for k in range(3):                                                                         # the boom: rings of sound
        r = 8 + k * 7
        d.arc(sc([(110 - r, 70 - r), (110 + r, 70 + r)]), 200, 340, fill=(240, 220, 150, 200 - k * 50), width=lw(1.2))
    return im


def croaker_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx - 4, 158), (cx - 22, 186), (cx, 200), (cx + 22, 186), (cx + 4, 158)], 12)), fill=YEL, outline=OL)
    for k in range(7): d.line(sc([(cx, 162), (cx - 18 + k * 6, 192 + (3 - abs(k - 3)) * 2)]), fill=YELD, width=lw(0.6))
    for s in (-1, 1): fan(d, cx + s * 16, 86, 90 - s * 80 - 22, 90 - s * 80 + 22, 26, CKD, CK, 8)
    spine = [(cx, 40 + t * 5.0) for t in range(24)]
    top, bot = nosed(spine, [14, 24, 28, 26, 20, 12, 6], 0.24)
    body = poly(top, bot)
    out = outlined(layer_poly(body, CK), 1.0)
    hd = new(); ImageDraw.Draw(hd).rectangle(sc([(cx - 40, 30), (cx + 40, 76)]), fill=BLKH)
    out.alpha_composite(clip_to(hd.filter(ImageFilter.GaussianBlur(2 * S)), body))
    soft(out, body, [([(cx - 4, 60), (cx + 4, 150)], BLKH[:3] + (200,))], 3)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx - 8, 48), (cx - 6, 34), (cx, 30), (cx + 6, 34), (cx + 8, 48)], 8)), fill=IVORY, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 11, 52, 3.0, iris=(80, 140, 200, 255))
    return im


# ---------------- the wick hawkfish
HK, HKD, HKL = (122, 86, 56, 255), (62, 40, 26, 255), (190, 160, 120, 255)
STICK, EMBER, FLAME = (70, 46, 30, 255), (240, 120, 40, 255), (255, 210, 110, 255)


def flame(d, x, y, s=1.0):
    gl = new(); ImageDraw.Draw(gl).ellipse(sc([(x - 12 * s, y - 14 * s), (x + 12 * s, y + 10 * s)]), fill=(255, 190, 90, 120))
    return gl.filter(ImageFilter.GaussianBlur(4 * S))


def hawk_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(166 - t * 4.4, 104) for t in range(24)]
    top, bot, body = body_of(spine, [26, 38, 40, 36, 28, 18, 10], 0.2)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 18, 30, HK, HKD)
    # the dorsal, spines tipped with tufts of cirri
    tips = []
    for k in range(10):
        x = 146 - k * 8; y = at(top, x)[1]
        tips.append((x - 2, y - 16 + (k % 2) * 2))
    d.polygon(sc([(150, at(top, 150)[1] + 2)] + tips + [(64, at(top, 64)[1] + 2)]), fill=HKD, outline=OL)
    for x, y in tips:
        for j in range(4): d.line(sc([(x, y), (x + rnd.uniform(-4, 4), y - rnd.uniform(3, 6))]), fill=(220, 190, 150, 255), width=lw(0.8))
    out = outlined(layer_poly(body, HK), 1.0)
    sp = new(); sd = ImageDraw.Draw(sp)                                                        # the mottling
    for _ in range(40):
        x, y = rnd.uniform(60, 160), rnd.uniform(84, 124); r = rnd.uniform(2, 5)
        sd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice([HKD, HKL])[:3] + (150,))
    out.alpha_composite(clip_to(sp, body))
    hd = new(); hdd = ImageDraw.Draw(hd)
    hdd.polygon(sc([(140, 70), (190, 70), (190, 140), (136, 140)]), fill=HKL)                  # the pale streaked head
    for k in range(5): hdd.line(sc([(144 + k * 6, 82), (150 + k * 6, 100)]), fill=HKD, width=lw(1.0))
    out.alpha_composite(clip_to(hd.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    soft(out, body, [([(60, 120), (160, 136)], HKD[:3] + (120,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    # the thick lower pectoral rays splayed under it like talons, perching
    for k in range(4):
        pts = [(136 - k * 4, 118), (138 - k * 6, 136), (134 - k * 9, 150)]
        d.line(sc(pts), fill=OL, width=lw(3.4)); d.line(sc(pts), fill=HKL, width=lw(2.0))
    fan(d, 136, 110, 120, 190, 22, HK, HKD, 9)                                                 # the soft upper pectoral
    eye(d, hx - 12, hy - 6, 4.0, iris=(220, 140, 30, 255))
    for k in range(3): d.line(sc([(hx - 12 + k * 2, hy - 11), (hx - 14 + k * 3, hy - 16)]), fill=(220, 190, 150, 255), width=lw(0.8))   # cirri over the eye
    # the lit stick, held crossways in its mouth
    d.line(sc([(hx - 6, hy + 8), (hx + 20, hy - 6)]), fill=OL, width=lw(4.4)); d.line(sc([(hx - 6, hy + 8), (hx + 20, hy - 6)]), fill=STICK, width=lw(2.8))
    im.alpha_composite(flame(d, hx + 22, hy - 10))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(hx + 16, hy - 6), (hx + 22, hy - 20), (hx + 27, hy - 6), (hx + 22, hy - 3)]), fill=EMBER, outline=OL)
    d.polygon(sc([(hx + 19, hy - 6), (hx + 22, hy - 14), (hx + 25, hy - 6)]), fill=FLAME)
    d.polygon(sc([(hx - 4, hy - 1), (hx + 4, hy + 1), (hx - 4, hy + 3)]), fill=HKD, outline=OL)
    return im


def hawk_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 3, 156), (cx - 20, 192), (cx, 182), (cx + 20, 192), (cx + 3, 156)]), fill=HK, outline=OL)
    for s in (-1, 1):
        fan(d, cx + s * 12, 82, 90 - s * 80 - 22, 90 - s * 80 + 22, 24, HK, HKD, 8)
        for k in range(4):
            pts = [(cx + s * 12, 92), (cx + s * (26 + k * 2), 96 + k * 5), (cx + s * (32 + k * 3), 104 + k * 6)]
            d.line(sc(pts), fill=OL, width=lw(3.2)); d.line(sc(pts), fill=HKL, width=lw(1.8))
    spine = [(cx, 40 + t * 4.8) for t in range(24)]
    top, bot = nosed(spine, [12, 20, 22, 20, 15, 9, 5], 0.22)
    body = poly(top, bot)
    out = outlined(layer_poly(body, HK), 1.0)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(30):
        x, y = rnd.uniform(cx - 22, cx + 22), rnd.uniform(56, 150); r = rnd.uniform(2, 4)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([HKD, HKL])[:3] + (150,))
    out.alpha_composite(clip_to(sp, body))
    soft(out, body, [([(cx - 3, 60), (cx + 3, 150)], HKD[:3] + (200,))], 3)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(8): d.line(sc([(cx, 64 + k * 10), (cx + rnd.uniform(-3, 3), 60 + k * 10)]), fill=(220, 190, 150, 255), width=lw(1.0))
    for s in (-1, 1): eye(d, cx + s * 8, 50, 2.8, iris=(220, 140, 30, 255))
    d.line(sc([(cx - 22, 40), (cx + 22, 36)]), fill=OL, width=lw(4.2)); d.line(sc([(cx - 22, 40), (cx + 22, 36)]), fill=STICK, width=lw(2.6))
    im.alpha_composite(flame(d, cx + 26, 34))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx + 20, 30), (cx + 30, 40)]), fill=EMBER, outline=OL)
    d.ellipse(sc([(cx + 23, 33), (cx + 27, 37)]), fill=FLAME)
    return im


save_all('Fish_Pit_PrunerCrab', parrot_side(random.Random(5821)), parrot_top(random.Random(5821)))
save_all('Fish_Pit_LadleEel', paddle_side(random.Random(5822)), paddle_top(random.Random(5822)))
save_all('Fish_Pit_Clapper', croaker_side(random.Random(5823)), croaker_top(random.Random(5823)))
save_all('Fish_Pit_Wickfish', hawk_side(random.Random(5824)), hawk_top(random.Random(5824)))
