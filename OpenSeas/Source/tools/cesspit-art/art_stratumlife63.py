# The stratum's new life, LXIII (PitStratumLifeLXIII.cs): the roses-and-castles tetra of the drowned canal lock (a little
# cream tetra painted in the narrowboat way, a red rose with green leaves on its flank, a white castle on a blue ground on
# its tail, every fin lined in gold), the towpath tench of the drowned canal lock (a fat deep olive-gold tench shining with
# slime, tiny scales, rounded fins, two little barbels, a small red eye), the clocking goby of the drowned pigeon loft (a
# little round slate-blue goby with a racing clock's brass face on its side and a red rubber race ring round a pelvic
# fin) and the fancier's dragonet of the drowned pigeon loft (a dragonet in a racing pigeon's colours, slate grey shot
# with green and violet, a white wattle over its little mouth, two dark bars across its pectorals like wing bars, and a
# tall sail of a dorsal fin).
#   python art_stratumlife63.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_stratumlife62.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_stratumlife54.py')", repr(os.path.join(here, 'art_stratumlife54.py')))
exec(src[src.index("import sys"):src.index("# ---------------- the rasp filefish")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

GOLD = (222, 180, 70, 255)


def rose(d, x, y, r):
    for a in (-40, 40, 160):                                                                    # three green leaves
        ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
        d.polygon(sc([(x + ca * r * 0.6, y + sa * r * 0.6), (x + ca * r * 1.6 - sa * r * 0.4, y + sa * r * 1.6 + ca * r * 0.4),
                      (x + ca * r * 2.0, y + sa * r * 2.0), (x + ca * r * 1.6 + sa * r * 0.4, y + sa * r * 1.6 - ca * r * 0.4)]), fill=(60, 140, 60, 255), outline=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(200, 40, 46, 255), outline=OL, width=lw(0.7))
    d.arc(sc([(x - r * 0.7, y - r * 0.7), (x + r * 0.7, y + r * 0.7)]), 200, 520, fill=(250, 120, 120, 255), width=lw(0.8))
    d.arc(sc([(x - r * 0.35, y - r * 0.35), (x + r * 0.35, y + r * 0.35)]), 30, 330, fill=(130, 20, 30, 255), width=lw(0.7))


def castle(d, x, y, s):
    d.rectangle(sc([(x - 8 * s, y - 8 * s), (x + 8 * s, y + 8 * s)]), fill=(40, 70, 160, 255))
    d.rectangle(sc([(x - 5 * s, y - 2 * s), (x + 5 * s, y + 6 * s)]), fill=(240, 236, 226, 255), outline=OL)
    for k in (-5, -1.5, 2):
        d.rectangle(sc([(x + k * s, y - 4 * s), (x + (k + 2.5) * s, y - 2 * s)]), fill=(240, 236, 226, 255))
    d.rectangle(sc([(x - 1.2 * s, y + 2 * s), (x + 1.2 * s, y + 6 * s)]), fill=(200, 40, 46, 255))


# ---------------- the roses-and-castles tetra
RT, RTB, RTL = (238, 226, 196, 255), (160, 140, 110, 255), (252, 248, 236, 255)


def tetra_side():
    spine = [(34 + t * 5.6, 120) for t in range(28)]
    ws = [8, 14, 30, 42, 46, 40, 20]
    top0, bot0 = nosed2(spine, ws, 0.22)
    fx = max(q[0] for q in top0)
    tail = [(46, 118), (16, 96), (26, 120), (16, 144), (46, 122)]
    dor = finrange(top0, 100, 124, 4, 3, 14)
    adip = finrange(top0, 58, 66, 2, 2, 5)
    an = finrange(bot0, 66, 110, 4, 3, 9, up=False)
    im, top, bot, body = side_fish2(spine, ws, RT, RTB, RTL, [tail, dor, adip, an], (236, 214, 150, 235), nose=0.22)
    d = ImageDraw.Draw(im)
    # gold lines along the fin edges
    d.line(sc(tail[:3]), fill=GOLD, width=lw(1.2)); d.line(sc(tail[2:]), fill=GOLD, width=lw(1.2))
    d.line(sc(dor[len(dor) // 2:]), fill=GOLD, width=lw(1.2))
    d.line(sc(an[len(an) // 2:]), fill=GOLD, width=lw(1.0))
    castle(d, 30, 120, 1.0)                                                                     # the castle on the tail
    r = new(); rd = ImageDraw.Draw(r)
    rose(rd, 110, 120, 9)
    im.alpha_composite(r)
    # a scroll of gold along the back, the narrowboat border
    d = ImageDraw.Draw(im)
    for k in range(9):
        x = 60 + k * 9
        y = at(top0, x)[1] + 6
        d.arc(sc([(x - 3, y - 3), (x + 3, y + 3)]), 180, 360, fill=GOLD, width=lw(0.8))
    eye(d, fx - 14, 114, 4.4, iris=(30, 30, 40, 255))
    d.line(sc([(fx - 4, 124), (fx + 1, 123)]), fill=OL, width=lw(1.0))
    d.line(sc(spline([(fx - 24, 108), (fx - 27, 120), (fx - 24, 132)], 6)), fill=RTB, width=lw(1.2))
    pf = [(fx - 28, 126)] + [(fx - 28 - 12 * math.cos(math.radians(a)), 126 + 8 * math.sin(math.radians(a))) for a in range(-10, 61, 8)]
    d.polygon(sc(pf), fill=(236, 214, 150, 220), outline=OL)
    return im


def tetra_top(rnd):
    L = 150
    fins = [[(106, 182), (92, 204), (112, 196), (132, 204), (118, 182)],
            [(104, 70), (86, 84), (92, 90), (104, 82)], [(120, 70), (138, 84), (132, 90), (120, 82)]]
    im = top_fish(L, [6, 12, 16, 15, 11, 6], RT, RTB, fins, rnd, eyes=[(104, 46, 3.2), (120, 46, 3.2)], eyecol=(30, 30, 40, 255))
    d = ImageDraw.Draw(im)
    for k in range(10): d.arc(sc([(109, 60 + k * 10), (115, 66 + k * 10)]), 180, 360, fill=GOLD, width=lw(0.8))
    for s in (-1, 1):
        d.ellipse(sc([(112 + s * 10 - 4, 104), (112 + s * 10 + 4, 112)]), fill=(200, 40, 46, 255), outline=OL, width=lw(0.6))
    castle(d, 112, 196, 0.8)
    return im


# ---------------- the towpath tench
TE, TEB, TEL = (126, 132, 60, 255), (60, 66, 30, 255), (210, 190, 100, 255)


def slime(im, body, rnd, box, n=40):
    s = new(); sd = ImageDraw.Draw(s)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        sd.ellipse(sc([(x - 2.4, y - 1.2), (x + 2.4, y + 1.2)]), fill=(250, 250, 220, 150))
    im.alpha_composite(clip_to(s, body))


def tench_side():
    rnd = random.Random(5631)
    spine = [(28 + t * 6.0, 122) for t in range(28)]
    ws = [16, 22, 40, 56, 62, 56, 34]
    top0, bot0 = nosed2(spine, ws, 0.28)
    fx = max(q[0] for q in top0)
    tail = [(42, 116), (12, 92), (8, 122), (12, 152), (42, 128)]                                   # a broad square tail
    dor = finrange(top0, 92, 126, 4, 3, 16, k=0.8)
    an = finrange(bot0, 60, 92, 4, 3, 12, up=False, k=0.8)
    pel = finrange(bot0, 104, 124, 4, 3, 10, up=False, k=0.6)
    im, top, bot, body = side_fish2(spine, ws, TE, TEB, TEL, [tail, dor, an, pel], (90, 94, 44, 240), nose=0.28)
    sc_ = new(); sd = ImageDraw.Draw(sc_)                                                       # the tiny scales
    for i in range(30):
        for j in range(9):
            x, y = 50 + i * 5 + (j % 2) * 2.5, 96 + j * 6
            sd.arc(sc([(x - 2.6, y - 2), (x + 2.6, y + 2)]), 270, 90, fill=(80, 84, 36, 200), width=lw(0.4))
    im.alpha_composite(clip_to(sc_, body))
    slime(im, body, rnd, (40, 90, fx, 150), 50)
    d = ImageDraw.Draw(im)
    for k in range(5): d.line(sc([(46, 122), (14, 96 + k * 13)]), fill=TEB, width=lw(0.6))
    eye(d, fx - 16, 114, 3.0, iris=(190, 40, 30, 255))
    d.line(sc([(fx - 2, 126), (fx + 3, 125)]), fill=OL, width=lw(1.2))
    for k in (0, 1): d.line(sc(spline([(fx - 2, 127), (fx + 2, 132 + k * 2), (fx - 1 + k * 3, 138 + k * 2)], 5)), fill=TEB, width=lw(1.0))   # the barbels
    d.line(sc(spline([(fx - 28, 104), (fx - 32, 120), (fx - 28, 136)], 6)), fill=TEB, width=lw(1.4))
    pf = [(fx - 32, 130)] + [(fx - 32 - 16 * math.cos(math.radians(a)), 130 + 12 * math.sin(math.radians(a))) for a in range(-10, 71, 8)]
    d.polygon(sc(pf), fill=(110, 114, 52, 230), outline=OL)
    return im


def tench_top(rnd):
    L = 170
    fins = [[(104, 186), (86, 212), (112, 206), (138, 212), (120, 186)],
            [(100, 74), (78, 92), (86, 100), (100, 88)], [(124, 74), (146, 92), (138, 100), (124, 88)]]
    im = top_fish(L, [8, 16, 22, 21, 16, 9], TE, TEB, fins, rnd, eyes=[(102, 44, 2.6), (122, 44, 2.6)], eyecol=(190, 40, 30, 255))
    body = topbody(L, [8, 16, 22, 21, 16, 9])
    slime(im, body, rnd, (88, 40, 136, 190), 40)
    return im


# ---------------- the clocking goby
CG, CGB, CGL = (96, 112, 140, 255), (46, 54, 74, 255), (170, 184, 206, 255)


def clockface(d, x, y, r):
    d.ellipse(sc([(x - r - 1.6, y - r - 1.6), (x + r + 1.6, y + r + 1.6)]), fill=(170, 130, 50, 255), outline=OL, width=lw(0.8))
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(246, 240, 222, 255), outline=(120, 90, 30, 255), width=lw(0.6))
    for k in range(12):
        a = math.radians(k * 30)
        d.line(sc([(x + math.cos(a) * r * 0.78, y + math.sin(a) * r * 0.78), (x + math.cos(a) * r * 0.92, y + math.sin(a) * r * 0.92)]), fill=OL, width=lw(0.6))
    d.line(sc([(x, y), (x + r * 0.5, y - r * 0.3)]), fill=OL, width=lw(1.0))
    d.line(sc([(x, y), (x - r * 0.15, y - r * 0.75)]), fill=OL, width=lw(0.8))
    d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(200, 40, 40, 255))


def goby_side():
    spine = [(40 + t * 5.0, 122) for t in range(28)]
    ws = [10, 16, 32, 44, 50, 52, 44]
    top0, bot0 = nosed2(spine, ws, 0.4)
    fx = max(q[0] for q in top0)
    tail = [(52, 118), (24, 104), (20, 122), (24, 140), (52, 126)]
    d1 = finrange(top0, 120, 140, 4, 3, 13, k=0.6)
    d2 = finrange(top0, 70, 112, 4, 3, 10)
    an = finrange(bot0, 70, 108, 4, 3, 8, up=False)
    im, top, bot, body = side_fish2(spine, ws, CG, CGB, CGL, [tail, d1, d2, an], (120, 134, 160, 235), nose=0.4)
    d = ImageDraw.Draw(im)
    clockface(d, 120, 122, 13)
    eye(d, fx - 14, 108, 4.2, iris=(40, 30, 20, 255))
    d.line(sc(spline([(fx - 6, 128), (fx, 126), (fx + 2, 122)], 5)), fill=OL, width=lw(1.0))
    # the sucker-disc pelvic fin, a red rubber race ring round it with a number
    px, py = fx - 30, at(bot0, fx - 30)[1]
    d.polygon(sc([(px - 10, py - 2), (px - 12, py + 10), (px + 8, py + 12), (px + 8, py - 2)]), fill=(120, 134, 160, 235), outline=OL)
    d.rectangle(sc([(px - 6, py + 2), (px + 2, py + 10)]), fill=(200, 40, 40, 255), outline=OL)
    d.line(sc([(px - 4, py + 6), (px, py + 6)]), fill=(250, 240, 220, 255), width=lw(0.6))
    pf = [(fx - 24, 124)] + [(fx - 24 - 14 * math.cos(math.radians(a)), 124 + 12 * math.sin(math.radians(a))) for a in range(-60, 61, 8)]
    d.polygon(sc(pf), fill=(120, 134, 160, 220), outline=OL)
    return im


def goby_top(rnd):
    L = 150
    fins = [[(106, 180), (94, 200), (112, 194), (130, 200), (118, 180)],
            [(102, 64), (80, 78), (86, 90), (100, 80)], [(122, 64), (144, 78), (138, 90), (124, 80)]]
    im = top_fish(L, [8, 16, 20, 18, 12, 6], CG, CGB, fins, rnd, eyes=[(104, 46, 3.6), (120, 46, 3.6)], eyecol=(40, 30, 20, 255))
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 66), (112, 84)]), fill=OL, width=lw(2.4))
    d.line(sc([(112, 100), (112, 140)]), fill=OL, width=lw(2.0))
    for s in (-1, 1): d.chord(sc([(112 + s * 14 - 6, 96), (112 + s * 14 + 6, 116)]), 90 if s > 0 else 270, 270 if s > 0 else 450, fill=(170, 130, 50, 255), outline=OL)
    return im


# ---------------- the fancier's dragonet
DR, DRB, DRL = (112, 116, 128, 255), (56, 58, 70, 255), (186, 190, 200, 255)
IRG, IRV = (80, 190, 130, 255), (150, 90, 200, 255)


def sheen(im, body, box):
    g = new(); gd = ImageDraw.Draw(g)
    x0, y0, x1, y1 = box
    gd.ellipse(sc([(x0, y0), ((x0 + x1) / 2 + 10, y1)]), fill=IRG[:3] + (170,))
    gd.ellipse(sc([((x0 + x1) / 2 - 10, y0), (x1, y1)]), fill=IRV[:3] + (160,))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), body))


def dragonet_side():
    spine = [(30 + t * 6.0, 126) for t in range(28)]
    ws = [6, 10, 18, 26, 30, 32, 26]
    top0, bot0 = nosed2(spine, ws, 0.35)
    fx = max(q[0] for q in top0)
    tail = [(40, 124), (8, 112), (4, 128), (8, 144), (40, 130)]
    d2 = finrange(top0, 52, 112, 4, 2, 14)
    an = finrange(bot0, 52, 112, 4, 2, 9, up=False)
    im, top, bot, body = side_fish2(spine, ws, DR, DRB, DRL, [tail, d2, an], (130, 136, 150, 230), nose=0.35)
    sheen(im, body, (fx - 70, 100, fx, 140))
    d = ImageDraw.Draw(im)
    sl = new(); sld = ImageDraw.Draw(sl)
    b0, b1 = at(top0, 114), at(top0, 154)
    sailp = [(b0[0], b0[1] + 3), (b0[0] + 2, b0[1] - 50), (b0[0] + 14, b0[1] - 44), (b1[0] - 8, b1[1] - 22), (b1[0], b1[1] - 4), (b1[0], b1[1] + 3)]
    sld.polygon(sc(spline(sailp, 6)), fill=(92, 98, 118, 235))
    for k in range(6):                                                                          # rays, and a green and violet sheen
        x = b0[0] + 2 + k * 7
        sld.line(sc([(x, at(top0, x)[1] + 2), (b0[0] + 2 + k * 5, b0[1] - 48 + k * 7)]), fill=DRB, width=lw(0.8))
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.ellipse(sc([(b0[0] - 4, b0[1] - 52), (b0[0] + 20, b0[1] - 10)]), fill=IRG[:3] + (150,))
    shd.ellipse(sc([(b0[0] + 14, b0[1] - 34), (b1[0] + 4, b1[1])]), fill=IRV[:3] + (140,))
    sl.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), spline(sailp, 6)))
    im.alpha_composite(outlined(sl, 0.8))
    d = ImageDraw.Draw(im)
    for k in range(5): d.line(sc([(42, 127), (8, 112 + k * 8)]), fill=DRB, width=lw(0.6))
    # the big pectoral fan with two dark wing bars across it
    pc = [(fx - 30, 134)] + [(fx - 30 - 30 * math.cos(math.radians(a)), 134 + 22 * math.sin(math.radians(a))) for a in range(-30, 71, 6)]
    d.polygon(sc(pc), fill=(126, 132, 150, 240), outline=OL)
    for k in range(7): d.line(sc([(fx - 30, 134), (fx - 30 - 28 * math.cos(math.radians(-24 + k * 14)), 134 + 20 * math.sin(math.radians(-24 + k * 14)))]), fill=DRB, width=lw(0.6))
    for rr in (14, 23):                                                                         # the two wing bars, right across
        d.arc(sc([(fx - 30 - rr, 134 - rr * 0.75), (fx - 30 + rr, 134 + rr * 0.75)]), 110, 220, fill=(24, 24, 32, 255), width=lw(2.4))
    eye(d, fx - 12, 118, 3.8, iris=(220, 120, 40, 255))
    d.ellipse(sc([(fx - 6, 124), (fx + 4, 132)]), fill=(244, 240, 230, 255), outline=OL, width=lw(0.7))   # the white wattle
    d.line(sc([(fx - 2, 132), (fx + 3, 133)]), fill=OL, width=lw(0.9))
    return im


def dragonet_top(rnd):
    L = 160
    fins = [[(108, 186), (96, 206), (112, 200), (128, 206), (116, 186)],
            [(102, 70), (64, 96), (72, 112), (102, 92)], [(122, 70), (160, 96), (152, 112), (122, 92)]]
    im = top_fish(L, [8, 16, 15, 12, 8, 4], DR, DRB, fins, rnd, eyes=[(102, 44, 3.2), (122, 44, 3.2)], eyecol=(220, 120, 40, 255))
    body = topbody(L, [8, 16, 15, 12, 8, 4])
    sheen(im, body, (90, 40, 134, 120))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.line(sc([(112 + s * 16, 84), (112 + s * 36, 98)]), fill=(30, 30, 40, 255), width=lw(2.0))
        d.line(sc([(112 + s * 14, 92), (112 + s * 32, 106)]), fill=(30, 30, 40, 255), width=lw(2.0))
    d.line(sc([(112, 60), (112, 90)]), fill=OL, width=lw(2.6))
    d.ellipse(sc([(108, 30), (116, 38)]), fill=(244, 240, 230, 255), outline=OL, width=lw(0.6))
    return im


r = random.Random(5630)
save_all('Fish_Pit_RosesTetra', tetra_side(), tetra_top(r))
save_all('Fish_Pit_TowpathTench', tench_side(), tench_top(r))
save_all('Fish_Pit_ClockingGoby', goby_side(), goby_top(r))
save_all('Fish_Pit_FancierDragonet', dragonet_side(), dragonet_top(r))
print('ok')
