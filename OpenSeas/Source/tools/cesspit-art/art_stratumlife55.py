# The stratum's new life, LV (PitStratumLifeLV.cs): the debutante mandarin of the drowned ballroom (a stubby dragonet,
# blue swirled with orange like a ball gown, a tall sail of a first dorsal, big fanned pectorals), the soap boxfish of the
# drowned launderette (a yellow box of a fish with black spots, a pout, little sculling fins, and a froth of soap round
# it), the school tetra of the drowned school (a slim silver tetra with an ink-blot spot on its shoulder, red-tipped fins
# and a chalk-white line down its side) and the bumblebee goby of the drowned greenhouse (a stout little goby banded
# yellow and black, two dorsals, its pelvic fins joined into a sucker under it).
#   python art_stratumlife55.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_stratumlife54.py')).read()
exec(src[src.index("import sys"):src.index("BL, BLB, BLL =")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

MD, MDB, MDL = (50, 110, 200, 255), (24, 50, 120, 255), (120, 190, 240, 255)
MO = (250, 140, 40, 255)
BX, BXB, BXL = (240, 210, 50, 255), (180, 140, 20, 255), (255, 244, 170, 255)
TT, TTB, TTL = (196, 206, 214, 255), (110, 124, 140, 255), (240, 244, 248, 255)
BG, BGB = (246, 206, 40, 255), (30, 26, 22, 255)


def swirls(im, body, rnd, box, col, n=9, w=1.6):
    s = new(); sd = ImageDraw.Draw(s)
    x0, y0, x1, y1 = box
    for k in range(n):
        y = y0 + (y1 - y0) * (k + 0.5) / n
        pts = [(x, y + 4 * math.sin(x * 0.12 + k * 1.7) + rnd.uniform(-1, 1)) for x in range(int(x0), int(x1), 4)]
        sd.line(sc(pts), fill=col, width=int(w * S))
    im.alpha_composite(clip_to(s, body))


# ---------------- the debutante mandarin
def mandarin_side():
    rnd = random.Random(5501)
    spine = [(46 + t * 5.0, 118) for t in range(30)]
    ws = [10, 22, 34, 44, 50, 54, 52]
    top0, bot0 = nosed2(spine, ws, 0.32)
    d1 = [at(top0, x) for x in (118, 124, 130, 136)]
    d2 = [at(top0, x) for x in range(66, 112, 4)]
    fins = [[(d1[0][0] - 2, d1[0][1] + 6), (d1[-1][0] + 2, d1[-1][1] + 6), (136, 66), (130, 50), (118, 44), (110, 56)],              # the tall sail of a first dorsal
            [(p[0], p[1] + 4) for p in d2] + [(p[0], p[1] + 2 - 18 * math.sin(math.pi * (0.08 + 0.84 * i / (len(d2) - 1))) ** 0.7) for i, p in enumerate(reversed(d2))],
            [(at(bot0, 70)[0], at(bot0, 70)[1] - 4), (at(bot0, 120)[0], at(bot0, 120)[1] - 4), (118, at(bot0, 120)[1] + 12), (72, at(bot0, 70)[1] + 12)],
            [(52, 108), (20, 92), (12, 118), (20, 144), (52, 128)]]                                                    # the round tail
    im, top, bot, body = side_fish2(spine, ws, MD, MDB, MDL, fins, (240, 120, 50, 235), nose=0.32)
    swirls(im, body, rnd, (40, 92, 200, 150), MO, 9, 1.8)
    swirls(im, body, rnd, (40, 96, 200, 150), (60, 200, 140, 255), 7, 0.8)
    pec = new(); ImageDraw.Draw(pec).polygon(sc(spline([(152, 122), (128, 104), (116, 118), (118, 140), (130, 150), (152, 132)], 6)), fill=(240, 120, 50, 235))   # the big fanned pectoral, over the body
    im.alpha_composite(outlined(pec, 0.8))
    d = ImageDraw.Draw(im)
    for k in range(5):                                                    # the rays of the pectoral, and the sail's spots
        d.line(sc([(148, 128), (120 + k * 2, 108 + k * 9)]), fill=(250, 200, 120, 255), width=max(1, int(0.7 * S)))
    for (x, y) in ((118, 60), (124, 70), (114, 72)):
        d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=MD, outline=OL)
    fx = max(q[0] for q in top0)
    d.line(sc(spline([(fx - 1, 126), (fx - 6, 129), (fx - 12, 128)], 4)), fill=OL, width=int(1.4 * S))
    eye(d, fx - 12, 104, 5.2, iris=(200, 80, 30, 255))
    return im


def mandarin_top(rnd):
    L = 150
    fins = [[(104, 184), (88, 206), (112, 212), (136, 206), (120, 184)],
            [(98, 80), (58, 70), (52, 96), (66, 112), (98, 102)], [(126, 80), (166, 70), (172, 96), (158, 112), (126, 102)]]   # the fanned pectorals
    ws = [30, 34, 28, 20, 12, 6]
    im = top_fish(L, ws, MD, (240, 120, 50, 255), fins, rnd, eyes=[(100, 52, 4.4), (124, 52, 4.4)], eyecol=(200, 80, 30, 255))
    swirls(im, topbody(L, ws), rnd, (80, 50, 144, 186), MO, 10, 1.6)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 74), (112, 112)]), fill=OL, width=int(4 * S)); d.line(sc([(112, 74), (112, 112)]), fill=(240, 120, 50, 255), width=int(2.4 * S))   # the sail, folded down the back
    return im


# ---------------- the soap boxfish
def froth(im, rnd, cx, cy, rx, ry, n):
    f = new(); fd = ImageDraw.Draw(f)
    for _ in range(n):
        a = rnd.uniform(0, math.pi * 2); r = math.sqrt(rnd.uniform(0.2, 1))
        x, y = cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r
        rr = rnd.uniform(2, 5.5)
        fd.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(250, 252, 255, 120), outline=(255, 255, 255, 230), width=max(1, int(0.8 * S)))
        fd.ellipse(sc([(x - rr * 0.5, y - rr * 0.6), (x - rr * 0.1, y - rr * 0.2)]), fill=(255, 255, 255, 255))
    im.alpha_composite(f)


def boxfish_side():
    rnd = random.Random(5502)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(64, 112), (36, 96), (28, 116), (36, 138), (64, 124)]), fill=(230, 190, 40, 240))               # the round little tail on its stalk
    fd.polygon(sc([(110, 74), (100, 60), (92, 64), (98, 78)]), fill=(230, 190, 40, 240))                           # the little dorsal, sculling
    fd.polygon(sc([(110, 156), (100, 170), (92, 166), (98, 152)]), fill=(230, 190, 40, 240))                       # the anal
    fd.polygon(sc([(150, 122), (136, 110), (132, 128), (140, 140)]), fill=(230, 190, 40, 240))                     # the pectoral
    im.alpha_composite(outlined(fl, 0.9))
    box = [(66, 104), (74, 78), (100, 72), (150, 74), (172, 92), (176, 120), (170, 150), (146, 160), (96, 160), (72, 150), (64, 126)]
    box = spline(box + [box[0]], 6)
    b = new(); ImageDraw.Draw(b).polygon(sc(box), fill=BX)
    im.alpha_composite(outlined(b, 1.1))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc([(70, 78), (170, 80)]), fill=BXL, width=int(12 * S)); sd.line(sc([(70, 158), (170, 156)]), fill=BXB, width=int(14 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), box))
    d = ImageDraw.Draw(im)
    for x in range(78, 168, 14):                                           # the plates of its box, hexagonal
        for y in range(82, 158, 13):
            xx = x + (7 if (y // 13) % 2 else 0)
            d.regular_polygon((xx * S, y * S, 6.4 * S), 6, outline=BXB, width=max(1, int(0.7 * S)))
    for _ in range(18):
        x, y = rnd.uniform(80, 166), rnd.uniform(84, 154)
        d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=(30, 26, 20, 255))
    d.ellipse(sc([(172, 118), (182, 126)]), fill=(220, 120, 80, 255), outline=OL)                                   # the pout
    eye(d, 156, 98, 6, iris=(40, 30, 20, 255))
    froth(im, rnd, 180, 130, 16, 24, 14)
    froth(im, rnd, 120, 168, 40, 8, 10)
    return im


def boxfish_top(rnd):
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(104, 168), (90, 196), (112, 202), (134, 196), (120, 168)]), fill=(230, 190, 40, 240))
    fd.polygon(sc([(84, 84), (62, 78), (60, 96), (84, 98)]), fill=(230, 190, 40, 240))
    fd.polygon(sc([(140, 84), (162, 78), (164, 96), (140, 98)]), fill=(230, 190, 40, 240))
    im.alpha_composite(outlined(fl, 0.9))
    box = spline([(112, 40), (138, 50), (144, 90), (140, 150), (124, 170), (100, 170), (84, 150), (80, 90), (86, 50), (112, 40)], 6)
    b = new(); ImageDraw.Draw(b).polygon(sc(box), fill=BX)
    im.alpha_composite(outlined(b, 1.1))
    sh = new(); ImageDraw.Draw(sh).line(sc([(112, 46), (112, 166)]), fill=BXL, width=int(10 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), box))
    d = ImageDraw.Draw(im)
    for _ in range(16):
        x, y = rnd.uniform(90, 134), rnd.uniform(60, 160)
        d.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(30, 26, 20, 255))
    for ex in (96, 128): eye(d, ex, 60, 5)
    froth(im, rnd, 112, 30, 20, 10, 10)
    return im


# ---------------- the school tetra
def tetra_side():
    rnd = random.Random(5503)
    spine = [(44 + t * 5.0, 116) for t in range(30)]
    ws = [8, 16, 26, 32, 34, 32, 26]
    top0, bot0 = nosed2(spine, ws, 0.3)
    d1 = [at(top0, x) for x in range(108, 128, 4)]
    fins = [[(p[0], p[1] + 4) for p in d1] + [(118, d1[0][1] - 18), (108, d1[0][1] - 14)],
            [(at(top0, 70)[0], at(top0, 70)[1] + 3), (at(top0, 78)[0], at(top0, 78)[1] + 3), (72, at(top0, 74)[1] - 8)],   # the little adipose fin
            [(at(bot0, 80)[0], at(bot0, 80)[1] - 4), (at(bot0, 112)[0], at(bot0, 112)[1] - 4), (104, at(bot0, 112)[1] + 12), (82, at(bot0, 80)[1] + 10)],
            [(50, 112), (22, 92), (32, 116), (22, 140), (50, 120)]]                                                       # the forked tail
    im, top, bot, body = side_fish2(spine, ws, TT, TTB, TTL, fins, (220, 70, 60, 230), nose=0.3)
    d = ImageDraw.Draw(im)
    d.line(sc([(64, 116), (176, 112)]), fill=(250, 252, 255, 255), width=int(1.8 * S))                             # the chalk-white line down its side
    ink = new(); ImageDraw.Draw(ink).polygon(sc(blob(138, 108, 7, 6, 30, wob=lambda a: 1.0 + 0.25 * math.sin(a * 5 + 1.3))), fill=(16, 20, 40, 255))    # the ink-blot on its shoulder
    im.alpha_composite(clip_to(ink, body))
    d = ImageDraw.Draw(im)
    for (x, y) in ((146, 102), (130, 116)):
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(16, 20, 40, 255))
    fx = max(q[0] for q in top0)
    d.line(sc([(fx - 7, 120), (fx, 118)]), fill=OL, width=int(1.2 * S))
    eye(d, fx - 10, 110, 4.6, iris=(160, 40, 40, 255))
    return im


def tetra_top(rnd):
    L = 140
    fins = [[(106, 178), (92, 202), (112, 192), (132, 202), (118, 178)],
            [(102, 80), (80, 92), (84, 98), (102, 92)], [(122, 80), (144, 92), (140, 98), (122, 92)]]
    ws = [14, 18, 16, 12, 7, 3]
    im = top_fish(L, ws, TT, (220, 70, 60, 255), fins, rnd, eyes=[(104, 52, 3.6), (120, 52, 3.6)], eyecol=(160, 40, 40, 255))
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.ellipse(sc([(112 + s * 7 - 3, 76), (112 + s * 7 + 3, 82)]), fill=(16, 20, 40, 255))
    return im


# ---------------- the bumblebee goby
def goby_side():
    rnd = random.Random(5504)
    spine = [(46 + t * 4.8, 120) for t in range(30)]
    ws = [12, 24, 34, 40, 44, 46, 44]
    top0, bot0 = nosed2(spine, ws, 0.34)
    d1 = [at(top0, x) for x in range(120, 140, 4)]
    d2 = [at(top0, x) for x in range(70, 108, 4)]
    fins = [[(p[0], p[1] + 4) for p in d1] + [(134, d1[0][1] - 14), (122, d1[0][1] - 16)],
            [(p[0], p[1] + 4) for p in d2] + [(p[0], p[1] + 2 - 13 * math.sin(math.pi * (0.08 + 0.84 * i / (len(d2) - 1))) ** 0.7) for i, p in enumerate(reversed(d2))],
            [(at(bot0, 70)[0], at(bot0, 70)[1] - 4), (at(bot0, 104)[0], at(bot0, 104)[1] - 4), (102, at(bot0, 104)[1] + 9), (72, at(bot0, 70)[1] + 9)],
            [(52, 112), (24, 100), (18, 120), (24, 140), (52, 128)],
            [(150, at(bot0, 150)[1] - 6), (130, at(bot0, 130)[1] - 6), (132, at(bot0, 130)[1] + 8), (150, at(bot0, 150)[1] + 8)]]   # the sucker under it
    im, top, bot, body = side_fish2(spine, ws, BG, (200, 160, 20, 255), (255, 236, 140, 255), fins, (230, 220, 200, 220), nose=0.34)
    bands = new(); bd = ImageDraw.Draw(bands)
    for x in (76, 106, 136, 166):                                         # the black bands
        bd.polygon(sc([(x - 7, 80), (x + 7, 80), (x + 5, 160), (x - 9, 160)]), fill=BGB)
    im.alpha_composite(clip_to(bands, body))
    d = ImageDraw.Draw(im)
    fx = max(q[0] for q in top0)
    d.line(sc(spline([(fx - 1, 128), (fx - 6, 131), (fx - 12, 130)], 4)), fill=OL, width=int(1.4 * S))
    eye(d, fx - 12, 108, 5, iris=(40, 30, 20, 255))
    return im


def goby_top(rnd):
    L = 140
    fins = [[(104, 176), (92, 198), (112, 204), (132, 198), (120, 176)],
            [(100, 80), (76, 90), (78, 104), (100, 96)], [(124, 80), (148, 90), (146, 104), (124, 96)]]
    ws = [26, 30, 26, 20, 12, 6]
    im = top_fish(L, ws, BG, (230, 220, 200, 255), fins, rnd, eyes=[(102, 54, 4.2), (122, 54, 4.2)])
    bands = new(); bd = ImageDraw.Draw(bands)
    for y in (78, 108, 138, 162):
        bd.rectangle(sc([(80, y - 7), (144, y + 7)]), fill=BGB)
    im.alpha_composite(clip_to(bands, topbody(L, ws)))
    return im


r = random.Random(5500)
save_all('Fish_Pit_DebutanteMandarin', mandarin_side(), mandarin_top(r))
save_all('Fish_Pit_SoapBoxfish', boxfish_side(), boxfish_top(r))
save_all('Fish_Pit_SchoolTetra', tetra_side(), tetra_top(r))
save_all('Fish_Pit_BumblebeeGoby', goby_side(), goby_top(r))
print('ok')
