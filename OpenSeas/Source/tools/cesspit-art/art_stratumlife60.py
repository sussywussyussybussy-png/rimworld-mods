# (The bowling puffer is drawn by art_redraw589.py since redraw 589.)
# The stratum's new life, LX (PitStratumLifeLX.cs): the bowling puffer of the drowned bowling alley (a round, glossy
# black puffer marbled maroon like a bowling ball, with three finger-holes in its side and little fins, big round eyes),
# the matron wrasse of the drowned cottage hospital (a slender cleaner wrasse, starched white with a navy stripe from
# snout to tail, a stiff white frill of a dorsal like a nurse's cap with a red cross on it), the forecast tetra of the
# drowned weather station (a little tetra banded in the colours of a weather map, with a dorsal fin like a wind-vane's
# arrow) and the alderman grouper of the drowned town hall (a fat red grouper with an ermine band of white fin spotted
# black behind its head, like an alderman's robe, and heavy jowls).
#   python art_stratumlife60.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_stratumlife54.py')).read()
exec(src[src.index("import sys"):src.index("BL, BLB, BLL =")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def lw(w): return max(1, int(w * S))


def finrange(line, x0, x1, step, off, h, up=True, k=0.5):
    base = [(at(line, x)[0], at(line, x)[1] + (off if up else -off)) for x in range(x0, x1, step)]
    sg = -1 if up else 1
    return base + [(p[0], p[1] + sg * (2 + h * math.sin(math.pi * (0.1 + 0.8 * i / (len(base) - 1))) ** k)) for i, p in enumerate(reversed(base))]


# ---------------- the bowling puffer
BP, BPB, BPL = (34, 30, 40, 255), (12, 10, 16, 255), (110, 100, 130, 255)
MAROON = (110, 30, 50, 255)


def puffer_side():
    cx, cy = 116, 118
    body = blob(cx, cy, 40, 38, 80)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    bd.polygon(sc([(cx - 36, cy - 4), (cx - 56, cy - 16), (cx - 52, cy), (cx - 56, cy + 16), (cx - 36, cy + 4)]), fill=(60, 50, 70, 240))
    bd.polygon(sc([(cx - 10, cy - 36), (cx - 24, cy - 48), (cx - 26, cy - 34)]), fill=(60, 50, 70, 240))
    bd.polygon(sc([(cx - 10, cy + 36), (cx - 24, cy + 48), (cx - 26, cy + 34)]), fill=(60, 50, 70, 240))
    im.alpha_composite(outlined(back, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=BP); im.alpha_composite(outlined(b, 1.0))
    sw = new(); swd = ImageDraw.Draw(sw)                     # the maroon marbling
    rnd = random.Random(5601)
    for k in range(6):
        pts = [(cx + rnd.uniform(-36, 36), cy + rnd.uniform(-34, 34)) for _ in range(4)]
        swd.line(sc(spline(pts, 10)), fill=MAROON[:3] + (150,), width=lw(rnd.uniform(3, 6)))
    im.alpha_composite(clip_to(sw.filter(ImageFilter.GaussianBlur(3 * S)), body))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 22, cy - 32), (cx + 6, cy - 18)]), fill=(220, 210, 240, 170))   # the shine of a polished ball
    sd.ellipse(sc([(cx - 30, cy + 10), (cx + 36, cy + 40)]), fill=(0, 0, 0, 120))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    d = ImageDraw.Draw(im)
    for (x, y, r) in ((cx - 18, cy - 2, 5), (cx - 4, cy - 12, 4.2), (cx - 4, cy + 6, 4.2)):   # the finger-holes
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BPB, outline=(80, 70, 90, 255))
        d.arc(sc([(x - r, y - r), (x + r, y + r)]), 200, 340, fill=(0, 0, 0, 255), width=lw(1.2))
    eye(d, cx + 26, cy - 12, 5.2, iris=(30, 20, 40, 255))
    d.ellipse(sc([(cx + 36, cy + 2), (cx + 43, cy + 9)]), fill=(200, 190, 210, 255), outline=OL)   # a little beak-mouth
    pf = [(cx + 18, cy + 14)] + [(cx + 18 - 14 * math.cos(math.radians(a)), cy + 14 + 12 * math.sin(math.radians(a))) for a in range(-30, 41, 8)]
    d.polygon(sc(pf), fill=(90, 80, 104, 220), outline=OL)
    return im


def puffer_top(rnd):
    cx, cy = 112, 112
    body = blob(cx, cy, 36, 40, 80)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    bd.polygon(sc([(cx - 4, cy + 36), (cx - 18, cy + 58), (cx, cy + 52), (cx + 18, cy + 58), (cx + 4, cy + 36)]), fill=(60, 50, 70, 240))
    for s in (-1, 1): bd.polygon(sc([(cx + s * 32, cy - 10), (cx + s * 48, cy - 16), (cx + s * 46, cy + 2), (cx + s * 32, cy + 2)]), fill=(90, 80, 104, 240))
    im.alpha_composite(outlined(back, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=BP); im.alpha_composite(outlined(b, 1.0))
    sw = new(); swd = ImageDraw.Draw(sw)
    for k in range(6):
        pts = [(cx + rnd.uniform(-32, 32), cy + rnd.uniform(-36, 36)) for _ in range(4)]
        swd.line(sc(spline(pts, 10)), fill=MAROON, width=lw(rnd.uniform(2, 4)))
    im.alpha_composite(clip_to(sw.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(cx - 20, cy - 30), (cx + 2, cy - 14)]), fill=(220, 210, 240, 170))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    d = ImageDraw.Draw(im)
    for (x, y, r) in ((cx, cy + 6, 4.6), (cx - 8, cy - 6, 3.8), (cx + 8, cy - 6, 3.8)):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BPB, outline=(80, 70, 90, 255))
    for s in (-1, 1): eye(d, cx + s * 18, cy - 26, 4.0, iris=(30, 20, 40, 255))
    return im


# ---------------- the matron wrasse
NW, NWB, NWL = (240, 242, 246, 255), (176, 182, 196, 255), (255, 255, 255, 255)
NAVY, CROSS = (30, 44, 100, 255), (210, 36, 40, 255)


def wrasse_side():
    spine = [(38 + t * 5.6, 120) for t in range(28)]
    ws = [12, 18, 24, 26, 26, 22, 16]
    top0, bot0 = nosed2(spine, ws, 0.35)
    fx = max(q[0] for q in top0)
    tail = [(44, 114), (22, 104), (28, 120), (22, 136), (44, 126)]
    an = finrange(bot0, 70, 130, 4, 3, 8, up=False)
    im, top, bot, body = side_fish2(spine, ws, NW, NWB, NWL, [tail, an], (226, 230, 238, 240), nose=0.35)
    st = new(); sd = ImageDraw.Draw(st)
    sd.line(sc([(30, 120)] + [(x, 120 - (x - 30) * 0.02) for x in range(40, int(fx) + 6, 8)]), fill=NAVY, width=lw(5))
    im.alpha_composite(clip_to(st, body))
    d = ImageDraw.Draw(im)
    # the starched cap of a dorsal: a stiff white frill, pleated, with a red cross on its front
    cap = [(fx - 48, at(top0, fx - 48)[1] + 2), (fx - 46, at(top0, fx - 46)[1] - 16), (fx - 22, at(top0, fx - 22)[1] - 20), (fx - 14, at(top0, fx - 14)[1] + 2)]
    d.polygon(sc(cap), fill=NWL, outline=OL)
    for k in range(5):
        x = fx - 44 + k * 6
        d.line(sc([(x, at(top0, x)[1]), (x + 1, at(top0, x)[1] - 16)]), fill=NWB, width=lw(0.7))
    cx0, cy0 = fx - 26, at(top0, fx - 26)[1] - 10
    d.rectangle(sc([(cx0 - 1.4, cy0 - 5), (cx0 + 1.4, cy0 + 5)]), fill=CROSS)
    d.rectangle(sc([(cx0 - 5, cy0 - 1.4), (cx0 + 5, cy0 + 1.4)]), fill=CROSS)
    dor2 = finrange(top0, 60, 120, 4, 3, 8, k=0.5)
    d.polygon(sc(dor2), fill=(226, 230, 238, 240), outline=OL)
    eye(d, fx - 12, 114, 3.4, iris=(30, 44, 100, 255))
    d.line(sc([(fx - 2, 122), (fx + 4, 122)]), fill=OL, width=lw(1.0))
    pf = [(fx - 26, 122)] + [(fx - 26 - 14 * math.cos(math.radians(a)), 122 + 10 * math.sin(math.radians(a))) for a in range(-20, 51, 8)]
    d.polygon(sc(pf), fill=(240, 240, 246, 220), outline=OL)
    return im


def wrasse_top(rnd):
    L = 150
    fins = [[(106, 180), (94, 198), (112, 194), (130, 198), (118, 180)],
            [(102, 84), (82, 96), (86, 104), (102, 96)], [(122, 84), (142, 96), (138, 104), (122, 96)]]
    ws = [16, 22, 22, 18, 12, 6]
    im = top_fish(L, ws, NW, NWB, fins, rnd, eyes=[(104, 54, 3.0), (120, 54, 3.0)], eyecol=(30, 44, 100, 255))
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 40), (112, 176)]), fill=NAVY, width=lw(2.4))
    d.ellipse(sc([(104, 64), (120, 86)]), fill=NWL, outline=OL)       # the cap from above
    d.rectangle(sc([(110.6, 69), (113.4, 81)]), fill=CROSS); d.rectangle(sc([(106, 73.6), (118, 76.4)]), fill=CROSS)
    return im


# ---------------- the forecast tetra
BANDS = [(70, 120, 220, 255), (90, 200, 220, 255), (110, 210, 110, 255), (240, 220, 80, 255), (240, 140, 60, 255), (220, 60, 60, 255)]


def tetra_side():
    spine = [(44 + t * 5.0, 120) for t in range(28)]
    ws = [12, 20, 30, 36, 34, 28, 20]
    top0, bot0 = nosed2(spine, ws, 0.3)
    fx = max(q[0] for q in top0)
    tail = [(50, 114), (26, 100), (32, 120), (26, 140), (50, 126)]
    an = finrange(bot0, 84, 130, 4, 3, 10, up=False)
    im, top, bot, body = side_fish2(spine, ws, (200, 210, 220, 255), (120, 130, 150, 255), (240, 244, 250, 255), [tail, an], (210, 220, 236, 220), nose=0.3)
    st = new(); sd = ImageDraw.Draw(st)
    for k, c in enumerate(BANDS):                         # the bands of a weather map, curved like isobars
        x = 60 + k * 18
        sd.line(sc(spline([(x + 8, 96), (x, 120), (x + 8, 144)], 8)), fill=c[:3] + (210,), width=lw(9))
    im.alpha_composite(clip_to(st.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    d = ImageDraw.Draw(im)
    for k in range(3):                                    # isobar lines
        d.line(sc(spline([(70 + k * 30, 102), (64 + k * 30, 120), (70 + k * 30, 138)], 6)), fill=(255, 255, 255, 160), width=lw(0.7))
    # the wind-vane dorsal: a fin shaped like the vane's arrow, with a little brass cross-arm
    x0 = 110; y0 = at(top0, x0)[1]
    d.line(sc([(x0, y0), (x0, y0 - 18)]), fill=OL, width=lw(2.0)); d.line(sc([(x0, y0), (x0, y0 - 18)]), fill=(200, 170, 80, 255), width=lw(1.0))
    d.polygon(sc([(x0 - 22, y0 - 18), (x0 - 28, y0 - 26), (x0 - 12, y0 - 20), (x0 + 6, y0 - 20), (x0 + 6, y0 - 24), (x0 + 14, y0 - 18), (x0 + 6, y0 - 12), (x0 + 6, y0 - 16), (x0 - 12, y0 - 16), (x0 - 28, y0 - 10)]), fill=(214, 184, 90, 255), outline=OL)
    eye(d, fx - 10, 114, 4.2, iris=(20, 30, 60, 255))
    d.line(sc([(fx - 2, 124), (fx + 4, 123)]), fill=OL, width=lw(1.0))
    pf = [(fx - 24, 124)] + [(fx - 24 - 14 * math.cos(math.radians(a)), 124 + 10 * math.sin(math.radians(a))) for a in range(-20, 51, 8)]
    d.polygon(sc(pf), fill=(220, 230, 244, 220), outline=OL)
    return im


def tetra_top(rnd):
    L = 130
    fins = [[(106, 172), (94, 190), (112, 186), (130, 190), (118, 172)],
            [(102, 86), (82, 98), (86, 106), (102, 98)], [(122, 86), (142, 98), (138, 106), (122, 98)]]
    ws = [20, 26, 26, 20, 12, 6]
    im = top_fish(L, ws, (200, 210, 220, 255), (120, 130, 150, 255), fins, rnd, eyes=[(103, 62, 3.4), (121, 62, 3.4)], eyecol=(20, 30, 60, 255))
    body = topbody(L, ws)
    st = new(); sd = ImageDraw.Draw(st)
    for k, c in enumerate(BANDS):
        y = 70 + k * 18
        sd.line(sc([(84, y + 6), (112, y), (140, y + 6)]), fill=c[:3] + (210,), width=lw(9))
    im.alpha_composite(clip_to(st.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 96), (112, 140)]), fill=(214, 184, 90, 255), width=lw(2.4))
    d.polygon(sc([(108, 98), (112, 88), (116, 98)]), fill=(214, 184, 90, 255), outline=OL)
    return im


# ---------------- the alderman grouper
AG, AGB, AGL = (176, 40, 44, 255), (100, 20, 26, 255), (220, 120, 110, 255)
ERM, ERMD = (246, 244, 236, 255), (20, 18, 20, 255)


def grouper_side():
    rnd = random.Random(5604)
    spine = [(40 + t * 5.6, 120) for t in range(28)]
    ws = [20, 34, 48, 56, 58, 56, 48]
    top0, bot0 = nosed2(spine, ws, 0.25)
    fx = max(q[0] for q in top0)
    tail = [(46, 110), (22, 98), (20, 120), (22, 142), (46, 130)]
    dor = finrange(top0, 60, 150, 4, 3, 16, k=0.4)
    an = finrange(bot0, 70, 110, 4, 3, 12, up=False)
    im, top, bot, body = side_fish2(spine, ws, AG, AGB, AGL, [tail, dor, an], (150, 34, 40, 240), nose=0.25)
    sp = new(); spd = ImageDraw.Draw(sp)
    for _ in range(40):                                   # a grouper's freckles
        x, y = rnd.uniform(50, fx - 30), rnd.uniform(96, 146)
        spd.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(120, 24, 30, 255))
    # the ermine band behind the head, like an alderman's robe: white spotted with black tails
    er = [(fx - 52, 80), (fx - 38, 80), (fx - 38, 160), (fx - 52, 160)]
    spd.polygon(sc(er), fill=ERM)
    for k in range(10):
        x, y = fx - 48 + (k % 2) * 7, 90 + k * 6.5
        spd.polygon(sc([(x - 1.2, y - 2), (x + 1.2, y - 2), (x, y + 2.4)]), fill=ERMD)
    im.alpha_composite(clip_to(sp, body))
    d = ImageDraw.Draw(im)
    # heavy jowls and a wide underslung mouth
    d.arc(sc([(fx - 30, 118), (fx - 2, 146)]), 20, 140, fill=AGB, width=lw(1.6))
    d.polygon(sc([(fx - 10, 126), (fx + 4, 124), (fx + 2, 132), (fx - 12, 134)]), fill=(120, 30, 36, 255), outline=OL)
    eye(d, fx - 18, 108, 4.0, iris=(40, 20, 10, 255))
    d.line(sc([(fx - 26, 102), (fx - 12, 100)]), fill=AGB, width=lw(1.4))   # a heavy brow
    pf = [(fx - 30, 126)] + [(fx - 30 - 18 * math.cos(math.radians(a)), 126 + 14 * math.sin(math.radians(a))) for a in range(-20, 51, 8)]
    d.polygon(sc(pf), fill=(196, 60, 60, 230), outline=OL)
    for a in range(-12, 48, 10):
        d.line(sc([(fx - 30, 126), (fx - 30 - 16 * math.cos(math.radians(a)), 126 + 12 * math.sin(math.radians(a)))]), fill=AGB, width=lw(0.6))
    return im


def grouper_top(rnd):
    L = 160
    fins = [[(104, 184), (90, 204), (112, 198), (134, 204), (120, 184)],
            [(96, 84), (68, 98), (72, 110), (96, 102)], [(128, 84), (156, 98), (152, 110), (128, 102)]]
    ws = [34, 42, 40, 32, 22, 10]
    im = top_fish(L, ws, AG, AGB, fins, rnd, eyes=[(98, 52, 3.4), (126, 52, 3.4)], eyecol=(40, 20, 10, 255))
    body = topbody(L, ws)
    e = new(); ed = ImageDraw.Draw(e)
    ed.rectangle(sc([(70, 70), (154, 84)]), fill=ERM)
    for k in range(9):
        x = 80 + k * 8
        ed.polygon(sc([(x - 1.2, 74), (x + 1.2, 74), (x, 80)]), fill=ERMD)
    im.alpha_composite(clip_to(e, body))
    return im


r = random.Random(5600)
# save_all('Fish_Pit_BowlingPuffer', puffer_side(), puffer_top(r))   # redrawn by art_redraw589.py
save_all('Fish_Pit_MatronWrasse', wrasse_side(), wrasse_top(r))
save_all('Fish_Pit_ForecastTetra', tetra_side(), tetra_top(r))
save_all('Fish_Pit_AldermanGrouper', grouper_side(), grouper_top(r))
print('ok')
