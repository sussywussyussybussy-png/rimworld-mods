# The stratum's new life, LVI (PitStratumLifeLVI.cs): the matinee flashlight fish of the drowned cinema (a deep little
# fish of velvet black, with a great bean of cold light under each eye and a black lid it blinks down over it, like a
# projector's shutter), the clockwork seahorse of the drowned toyshop (a seahorse of painted tin, red and gold, riveted
# down its rings, with a wind-up key turning slowly in its back), the crumb blenny of the drowned bakery (a blunt golden-
# brown blenny speckled like a crust and dusted with flour, feathery tufts over its eyes, a long dorsal down its back)
# and the daguerreotype hatchetfish of the drowned photographer's studio (a thin deep hatchet of a fish, its sides a
# mirror toned sepia like an old silver plate, tubular eyes looking up, a row of little lights along its keel).
#   python art_stratumlife56.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_stratumlife54.py')).read()
exec(src[src.index("import sys"):src.index("BL, BLB, BLL =")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

FL, FLB, FLL = (40, 38, 52, 255), (16, 14, 22, 255), (90, 88, 110, 255)
LAMP = (200, 250, 255, 255)
TIN, TIND, GOLD, GOLDD = (196, 52, 46, 255), (126, 28, 26, 255), (232, 184, 70, 255), (160, 116, 36, 255)
CR, CRB, CRL = (196, 140, 70, 255), (130, 84, 36, 255), (240, 206, 150, 255)
HT, HTB, HTL = (186, 170, 146, 255), (110, 94, 74, 255), (244, 236, 220, 255)


# ---------------- the matinee flashlight fish
def lamp(im, x, y, rx, ry, lid):
    glowdot(im, x, y, rx * 2.4, (170, 240, 255, 140), 6)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=LAMP, outline=OL, width=max(1, int(0.8 * S)))
    d.ellipse(sc([(x - rx * 0.5, y - ry * 0.6), (x, y - ry * 0.1)]), fill=(255, 255, 255, 255))
    if lid:                                                               # the black lid, blinked half down over it
        d.chord(sc([(x - rx - 0.6, y - ry - 0.6), (x + rx + 0.6, y + ry + 0.6)]), 180, 360, fill=FLB, outline=OL)


def flash_side():
    rnd = random.Random(5611)
    spine = [(44 + t * 5.0, 116) for t in range(30)]
    ws = [10, 20, 34, 46, 52, 52, 46]
    top0, bot0 = nosed2(spine, ws, 0.32)
    d1 = [at(top0, x) for x in range(118, 138, 4)]
    d2 = [at(top0, x) for x in range(70, 108, 4)]
    fins = [[(p[0], p[1] + 4) for p in d1] + [(130, d1[0][1] - 14), (120, d1[0][1] - 12)],
            [(p[0], p[1] + 4) for p in d2] + [(p[0], p[1] + 2 - 15 * math.sin(math.pi * (0.08 + 0.84 * i / (len(d2) - 1))) ** 0.7) for i, p in enumerate(reversed(d2))],
            [(at(bot0, 72)[0], at(bot0, 72)[1] - 4), (at(bot0, 104)[0], at(bot0, 104)[1] - 4), (100, at(bot0, 104)[1] + 12), (76, at(bot0, 72)[1] + 10)],
            [(50, 110), (18, 88), (30, 116), (18, 144), (50, 122)]]                                                      # the forked tail
    im, top, bot, body = side_fish2(spine, ws, FL, FLB, FLL, fins, (30, 28, 40, 240), nose=0.32)
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for k in range(40):                                                   # the velvet: fine scale glints
        x, y = rnd.uniform(56, 176), rnd.uniform(92, 140)
        sd.arc(sc([(x - 3, y - 2), (x + 3, y + 2)]), 200, 340, fill=(80, 78, 100, 255), width=max(1, int(0.6 * S)))
    im.alpha_composite(clip_to(sc_, body))
    fx = max(q[0] for q in top0)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(fx - 1, 122), (fx - 6, 126), (fx - 13, 125)], 4)), fill=(100, 98, 120, 255), width=int(1.4 * S))
    eye(d, fx - 12, 104, 5, iris=(30, 40, 60, 255))
    lamp(im, fx - 14, 115, 6.4, 3.4, True)
    return im


def flash_top(rnd):
    L = 140
    fins = [[(104, 178), (90, 202), (112, 192), (134, 202), (120, 178)],
            [(100, 80), (78, 92), (82, 100), (100, 94)], [(124, 80), (146, 92), (142, 100), (124, 94)]]
    ws = [26, 32, 28, 20, 12, 5]
    im = top_fish(L, ws, FL, (30, 28, 40, 255), fins, rnd, eyes=[(102, 54, 4), (122, 54, 4)], eyecol=(30, 40, 60, 255))
    for s in (-1, 1): lamp(im, 112 + s * 13, 64, 3.2, 5, False)
    return im


# ---------------- the clockwork seahorse
def seahorse_shape():
    """The seahorse side-on, head at the top right: a spine from the snout's root down the belly to the curled tail."""
    sp = spline([(146, 58), (136, 76), (128, 100), (130, 128), (126, 150), (112, 168), (100, 180), (98, 194), (110, 200), (120, 192), (114, 184)], 8)
    ws = []
    for i in range(len(sp)):
        t = i / float(len(sp) - 1)
        ws.append(max(3.0, 34 * math.sin(math.pi * min(1.0, t * 1.6 + 0.12)) * (1 - t) + 4))
    top, bot = tube(sp, ws)
    return sp, top, bot


def seahorse_side():
    rnd = random.Random(5612)
    im = new()
    sp, top, bot = seahorse_shape()
    body = poly(top, bot)
    fin = new(); ImageDraw.Draw(fin).polygon(sc([(118, 104), (102, 96), (98, 118), (116, 124)]), fill=(240, 220, 160, 230))    # the dorsal fin, on its back
    im.alpha_composite(outlined(fin, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=TIN)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=(240, 120, 100, 255), width=int(6 * S)); sd.line(sc(bot), fill=TIND, width=int(8 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), body))
    rings = new(); rd = ImageDraw.Draw(rings)
    for i in range(6, len(sp) - 4, 4):                                    # the painted rings, gold, riveted
        p, q = top[i], bot[i]
        rd.line(sc([p, q]), fill=GOLD, width=int(2.6 * S))
        for t in (0.2, 0.5, 0.8):
            x, y = p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t
            rd.ellipse(sc([(x - 1.1, y - 1.1), (x + 1.1, y + 1.1)]), fill=GOLDD)
    im.alpha_composite(clip_to(rings, body))
    d = ImageDraw.Draw(im)
    # the head: a horse's head, bent forward, a long tube snout, a little crown
    head = [(140, 44), (156, 42), (166, 50), (190, 54), (192, 60), (166, 64), (150, 72), (136, 70)]
    d.polygon(sc(spline(head + [head[0]], 5)), fill=TIN, outline=OL)
    d.line(sc([(166, 58), (190, 57)]), fill=GOLD, width=max(1, int(1.2 * S)))
    d.polygon(sc([(142, 44), (144, 32), (148, 38), (151, 30), (154, 40)]), fill=GOLD, outline=OL)          # the coronet
    eye(d, 156, 52, 3.6, iris=(30, 30, 40, 255))
    # the wind-up key in its back, turning
    kx, ky = 112, 124
    d.line(sc([(kx, ky), (kx - 16, ky - 2)]), fill=OL, width=int(4 * S)); d.line(sc([(kx, ky), (kx - 16, ky - 2)]), fill=GOLD, width=int(2.4 * S))
    for s in (-1, 1):
        d.ellipse(sc([(kx - 24, ky - 2 + s * 6 - 5), (kx - 14, ky - 2 + s * 6 + 5)]), fill=GOLD, outline=OL)
        d.ellipse(sc([(kx - 21, ky - 2 + s * 6 - 2), (kx - 17, ky - 2 + s * 6 + 2)]), fill=(40, 40, 60, 255))
    # little arcs: it is going round
    d.arc(sc([(kx - 30, ky - 18), (kx - 8, ky + 14)]), 200, 260, fill=(255, 240, 200, 200), width=max(1, int(0.8 * S)))
    return im


def seahorse_top(rnd):
    # from above: its narrow back, the rings across it, the key sticking out to one side, the head forward and the tail curled under
    im = new()
    sp = [(112, 48 + t * 5) for t in range(29)]
    ws = [10, 18, 22, 22, 18, 12, 6]
    top, bot = nosed(sp, ws, 0.12)
    body = poly(top, bot)
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=TIN)
    im.alpha_composite(outlined(b, 1.0))
    rings = new(); rd = ImageDraw.Draw(rings)
    for y in range(66, 184, 10): rd.line(sc([(90, y), (134, y)]), fill=GOLD, width=int(2.4 * S))
    im.alpha_composite(clip_to(rings, body))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(108, 50), (112, 18), (116, 50)]), fill=TIN, outline=OL)                               # the snout, forward
    d.polygon(sc([(106, 50), (110, 40), (112, 46), (114, 40), (118, 50)]), fill=GOLD, outline=OL)       # the coronet
    for s in (-1, 1): eye(d, 112 + s * 7, 56, 2.8, iris=(30, 30, 40, 255))
    d.line(sc([(118, 112), (146, 112)]), fill=OL, width=int(4 * S)); d.line(sc([(118, 112), (146, 112)]), fill=GOLD, width=int(2.4 * S))
    for s in (-1, 1): d.ellipse(sc([(144, 112 + s * 6 - 5), (154, 112 + s * 6 + 5)]), fill=GOLD, outline=OL)
    d.arc(sc([(100, 186), (124, 212)]), 0, 300, fill=OL, width=int(4 * S)); d.arc(sc([(100, 186), (124, 212)]), 0, 300, fill=TIN, width=int(2.4 * S))
    return im


# ---------------- the crumb blenny
def crumb_side():
    rnd = random.Random(5613)
    spine = [(40 + t * 5.2, 120) for t in range(30)]
    ws = [8, 16, 24, 30, 34, 36, 36]
    top0, bot0 = nosed2(spine, ws, 0.36)
    dd = [at(top0, x) for x in range(54, 170, 4)]
    fins = [[(p[0], p[1] + 4) for p in dd] + [(p[0], p[1] + 2 - 10 - 2 * math.sin(i * 1.3)) for i, p in enumerate(reversed(dd))],          # the long dorsal down its back
            [(at(bot0, 56)[0], at(bot0, 56)[1] - 4), (at(bot0, 130)[0], at(bot0, 130)[1] - 4), (128, at(bot0, 130)[1] + 8), (58, at(bot0, 56)[1] + 8)],
            [(46, 112), (20, 104), (16, 120), (20, 136), (46, 128)]]
    im, top, bot, body = side_fish2(spine, ws, CR, CRB, CRL, fins, (210, 160, 90, 235), nose=0.36)
    sp = new(); sd = ImageDraw.Draw(sp)
    for k in range(60):                                                   # crust speckles, dark and light
        x, y = rnd.uniform(46, 196), rnd.uniform(98, 140); r = rnd.uniform(0.8, 2.2)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([(120, 74, 30, 255), (100, 60, 24, 255), (236, 196, 130, 255)]))
    for k in range(40):                                                   # flour dusted over the top of it
        x = rnd.uniform(60, 196); y = at(top0, x)[1] + rnd.uniform(1, 8); r = rnd.uniform(0.6, 1.6)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(252, 248, 240, 230))
    im.alpha_composite(clip_to(sp, body))
    fx = max(q[0] for q in top0)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(fx - 1, 126), (fx - 5, 130), (fx - 12, 129)], 4)), fill=OL, width=int(1.4 * S))
    eye(d, fx - 11, 110, 4.6, iris=(80, 50, 20, 255))
    for k in range(4):                                                    # feathery tufts over the eye, floury at the tips
        x = fx - 14 + k * 2.4
        d.line(sc([(x, 104), (x - 2 + k, 94 - k)]), fill=OL, width=int(1.8 * S))
        d.line(sc([(x, 104), (x - 2 + k, 94 - k)]), fill=(240, 220, 190, 255), width=int(0.9 * S))
    return im


def crumb_top(rnd):
    L = 150
    fins = [[(104, 182), (92, 204), (112, 210), (132, 204), (120, 182)],
            [(100, 80), (74, 92), (76, 108), (100, 98)], [(124, 80), (150, 92), (148, 108), (124, 98)]]
    ws = [26, 28, 24, 18, 12, 6]
    im = top_fish(L, ws, CR, (210, 160, 90, 255), fins, rnd, eyes=[(102, 52, 4), (122, 52, 4)], eyecol=(80, 50, 20, 255))
    sp = new(); sd = ImageDraw.Draw(sp)
    for k in range(70):
        x, y = rnd.uniform(90, 134), rnd.uniform(44, 186); r = rnd.uniform(0.6, 1.8)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([(120, 74, 30, 255), (252, 248, 240, 230), (236, 196, 130, 255)]))
    im.alpha_composite(clip_to(sp, topbody(L, ws)))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for k in range(3): d.line(sc([(112 + s * 10, 48), (112 + s * (12 + k * 3), 38 - k)]), fill=(240, 220, 190, 255), width=max(1, int(1 * S)))
    return im


# ---------------- the daguerreotype hatchetfish
def hatchet_side():
    rnd = random.Random(5614)
    im = new()
    # the hatchet: a thin tail stalk, a deep keeled belly, a straight back, the head blunt
    outline = spline([(48, 108), (84, 102), (120, 92), (160, 90), (178, 96), (182, 112), (172, 136), (150, 160), (120, 168), (96, 156), (78, 130), (52, 120)], 8)
    fins = new(); fd = ImageDraw.Draw(fins)
    fd.polygon(sc([(56, 108), (22, 92), (34, 114), (22, 136), (56, 120)]), fill=(200, 190, 170, 220))          # the tail
    fd.polygon(sc([(124, 92), (118, 74), (108, 72), (106, 94)]), fill=(200, 190, 170, 220))                 # the little dorsal
    fd.polygon(sc([(90, 150), (78, 166), (100, 162)]), fill=(200, 190, 170, 220))                           # the anal fin
    im.alpha_composite(outlined(fins, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(outline), fill=HT)
    im.alpha_composite(outlined(b, 1.0))
    # the mirror sides toned sepia: bright bands and a dark vignette at the edge, like an old silver plate
    m = new(); md = ImageDraw.Draw(m)
    for k in range(7):                                                    # silver bands down the plate, sepia between
        x = 96 + k * 11
        md.line(sc([(x, 92), (x - 10, 168)]), fill=(232, 222, 200, 150), width=int(4 * S))
    md.line(sc([(70, 112), (176, 102)]), fill=(250, 244, 230, 200), width=int(3 * S))
    im.alpha_composite(clip_to(m.filter(ImageFilter.GaussianBlur(2 * S)), outline))
    v = new(); ImageDraw.Draw(v).line(sc(outline + [outline[0]]), fill=HTB, width=int(10 * S))
    im.alpha_composite(clip_to(v.filter(ImageFilter.GaussianBlur(4 * S)), outline))
    d = ImageDraw.Draw(im)
    for k in range(9):                                                    # the little lights along its keel
        t = k / 8.0
        x = 104 + t * 62; y = 162 - t * 26 - math.sin(t * math.pi) * 4
        d.ellipse(sc([(x - 2, y - 1.6), (x + 2, y + 1.6)]), fill=(160, 210, 255, 255), outline=OL)
    for k in range(6):                                                    # faint scratches on the plate
        x, y = rnd.uniform(96, 160), rnd.uniform(100, 140)
        d.line(sc([(x, y), (x + rnd.uniform(4, 10), y + rnd.uniform(-2, 2))]), fill=(255, 250, 236, 160), width=max(1, int(0.6 * S)))
    # the tubular eye, looking up, and the upturned mouth
    d.rectangle(sc([(164, 90), (174, 100)]), fill=HT, outline=OL)
    d.ellipse(sc([(163, 84), (175, 94)]), fill=(20, 20, 26, 255), outline=OL)
    d.ellipse(sc([(166, 86), (169, 89)]), fill=(220, 230, 240, 255))
    d.line(sc([(182, 104), (176, 110)]), fill=OL, width=int(1.4 * S))
    return im


def hatchet_top(rnd):
    # from above it is almost nothing: a thin silver blade, the two eyes looking up, the fins out to the sides
    L = 132
    fins = [[(108, 172), (96, 194), (112, 188), (128, 194), (116, 172)],
            [(106, 92), (88, 104), (92, 110), (106, 102)], [(118, 92), (136, 104), (132, 110), (118, 102)]]
    ws = [12, 14, 12, 9, 6, 3]
    im = top_fish(L, ws, HT, (200, 190, 170, 255), fins, rnd, eyes=[(107, 62, 4.6), (117, 62, 4.6)], eyecol=(20, 20, 26, 255))
    g = new(); ImageDraw.Draw(g).line(sc([(112, 60), (112, 170)]), fill=HTL, width=int(4 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.5 * S)), topbody(L, ws)))
    return im


r = random.Random(5610)
save_all('Fish_Pit_MatineeFlashlightfish', flash_side(), flash_top(r))
save_all('Fish_Pit_ClockworkSeahorse', seahorse_side(), seahorse_top(r))
save_all('Fish_Pit_CrumbBlenny', crumb_side(), crumb_top(r))
save_all('Fish_Pit_DaguerreHatchetfish', hatchet_side(), hatchet_top(r))
print('ok')
