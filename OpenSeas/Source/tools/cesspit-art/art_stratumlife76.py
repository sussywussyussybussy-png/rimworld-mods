# The stratum's new life, LXXVI (PitStratumLifeLXXVI.cs): four night creatures for the strata. The finder goatfish of
# the lost property office (red back, gold beneath, a gold stripe, two dorsal fins, a forked tail and two long white
# barbels under the chin, raking), the hot-water cowfish of the drowned bathhouse (a longhorn cowfish: a little yellow
# box spotted blue in hexagon plates, two horns over the eyes and two behind, a pouting mouth, a round tail fin, and the
# warmth coming off it), the prompt wrasse of the drowned theatre (a slim electric-blue wrasse with a black stripe from
# snout to tail and a yellow tail flash, mouth open on a word) and the pendulum jelly of the drowned clockworks (a heavy
# round bell the colour of old brass at the bottom of one long thread, a fringe of short tentacles, swinging; drawn the
# same both ways, since a jelly has no front).
#   python art_stratumlife76.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


# ---------------- the finder goatfish
GR, GRD, GRL = (210, 74, 60, 255), (130, 36, 32, 255), (250, 214, 170, 255)
GOLD = (246, 196, 60, 255)
BARB = (244, 240, 226, 255)


def goat_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(194 - t * 7.6, 112 + 2 * math.sin(t / 4.0)) for t in range(22)]
    top, bot, body = body_of(spine, [26, 38, 42, 40, 34, 26, 16, 10], 0.18)
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 22, 26, GRD, GR, 11)
    for x0, x1, h in ((150, 118, 20), (100, 70, 14)):   # the two dorsal fins
        pts = [(x0, at(top, x0)[1] + 2)]
        for k, x in enumerate(range(x0 - 3, x1, -5)): pts.append((x - 2, at(top, x)[1] - h + k * (h / 8.0)))
        pts.append((x1, at(top, x1)[1] + 1))
        d.polygon(sc(pts), fill=GR, outline=OL)
        for x in range(x0 - 3, x1, -5): d.line(sc([(x, at(top, x)[1] + 1), (x - 2, at(top, x)[1] - h * 0.8)]), fill=GRD, width=lw(0.6))
    d.polygon(sc([(98, at(bot, 98)[1] - 1), (86, at(bot, 86)[1] + 12), (70, at(bot, 70)[1] - 1)]), fill=GRL, outline=OL)
    out = outlined(layer_poly(body, GR), 1.0)
    soft(out, body, [(box_of(top, 4), GRD[:3] + (130,)), ([(50, 116), (196, 150)], GRL[:3] + (230,))], 5)
    st = new(); sd = ImageDraw.Draw(st)
    sd.line(sc([(p[0], p[1] + (at(bot, p[0])[1] - p[1]) * 0.48) for p in top[2:-1]]), fill=GOLD, width=lw(3.2))
    for y in range(80, 150, 5):
        for x in range(40, 196, 6):
            sd.arc(sc([(x - 3 + (y % 10) / 2, y - 3), (x + 3 + (y % 10) / 2, y + 3)]), 200, 340, fill=GRD[:3] + (80,), width=lw(0.6))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    d.polygon(sc([(150, 116), (130, 126), (134, 118)]), fill=GR, outline=OL)    # the pectoral
    d.arc(sc([(hx - 36, hy - 20), (hx - 12, hy + 20)]), 280, 80, fill=GRD, width=lw(1.4))
    eye(d, hx - 14, hy - 7, 4.6, iris=(220, 60, 40, 255))
    d.line(sc([(hx - 1, hy + 5), (hx - 9, hy + 6)]), fill=OL, width=lw(1.2))
    # the two long barbels under the chin, raking forward and down to the floor
    for k, (dx, L) in enumerate(((0, 1.0), (4, 0.86))):
        p0 = (hx - 8 - dx, hy + 10)
        line = spline([p0, (hx - 4 - dx, hy + 24), (hx + 6 - dx, hy + 34 * L), (hx + 16 - dx, hy + 38 * L)], 6)
        d.line(sc(line), fill=OL, width=lw(2.6)); d.line(sc(line), fill=BARB, width=lw(1.4))
    return im


def goat_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 22 + t * 7.6) for t in range(22)]
    tx, ty = spine[-1]
    d.polygon(sc([(cx - 3, ty - 4), (cx - 18, ty + 18), (cx, ty + 10), (cx + 18, ty + 18), (cx + 3, ty - 4)]), fill=GRD, outline=OL)
    for s in (-1, 1): d.polygon(sc([(cx + s * 12, 56), (cx + s * 30, 72), (cx + s * 12, 72)]), fill=GR, outline=OL)
    tp, bt = nosed(spine, [12, 18, 20, 18, 15, 11, 7, 4], 0.18)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, GR), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    for s in (-1, 1): sd.line(sc([(p[0] + s * 10, p[1]) for p in spine[3:-4]]), fill=GOLD, width=lw(2.4))
    sd.line(sc(spine[2:-3]), fill=GRD, width=lw(4))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        eye(d, cx + s * 9, 36, 3.4, iris=(220, 60, 40, 255))
        line = spline([(cx + s * 3, 24), (cx + s * 8, 14), (cx + s * 12, 4)], 6)
        d.line(sc(line), fill=OL, width=lw(2.4)); d.line(sc(line), fill=BARB, width=lw(1.2))
    return im


# ---------------- the hot-water cowfish
CW, CWD, CWL = (240, 200, 60, 255), (170, 130, 30, 255), (255, 236, 150, 255)
SPOT = (70, 120, 200, 255)


def warmth(im, box):
    g = new(); ImageDraw.Draw(g).ellipse(sc(box), fill=(255, 140, 60, 70))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(6 * S)))


def hexes(sd, box, col):
    x0, y0, x1, y1 = box
    r = 6.0
    for j in range(int((y1 - y0) / (r * 1.5)) + 2):
        for i in range(int((x1 - x0) / (r * 1.73)) + 2):
            cx = x0 + i * r * 1.73 + (j % 2) * r * 0.87; cy = y0 + j * r * 1.5
            sd.polygon(sc([(cx + r * math.cos(math.radians(30 + 60 * k)), cy + r * math.sin(math.radians(30 + 60 * k))) for k in range(6)]), outline=col, width=lw(0.7))


def cow_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # the round tail fin on its little stalk
    d.polygon(sc([(66, 108), (40, 104), (40, 120), (66, 116)]), fill=CWD, outline=OL)
    d.ellipse(sc([(18, 92), (48, 132)]), fill=CW, outline=OL)
    for k in range(7): d.line(sc([(44, 112), (22 + k * 1.5, 96 + k * 5.5)]), fill=CWD, width=lw(0.6))
    box = [(170, 74), (188, 96), (188, 132), (172, 150), (78, 146), (62, 128), (62, 92), (80, 74)]
    out = outlined(layer_poly(box, CW), 1.0)
    soft(out, box, [([(60, 70), (190, 90)], CWD[:3] + (120,)), ([(70, 120), (190, 150)], CWL[:3] + (160,))], 5)
    st = new(); sd = ImageDraw.Draw(st)
    hexes(sd, (58, 70, 192, 152), CWD[:3] + (170,))
    for _ in range(26):
        x, y = rnd.uniform(70, 182), rnd.uniform(80, 144)
        sd.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=SPOT)
    out.alpha_composite(clip_to(st, box))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the horns: two over the eyes, forward; two behind, on the back corners
    d.polygon(sc([(176, 80), (204, 64), (180, 88)]), fill=CWL, outline=OL)
    d.polygon(sc([(76, 140), (54, 156), (72, 146)]), fill=CWL, outline=OL)
    d.polygon(sc([(140, 110), (118, 118), (122, 106)]), fill=CWD[:3] + (220,), outline=OL)   # the little pectoral, fanning
    d.polygon(sc([(110, 76), (96, 62), (90, 76)]), fill=CWD, outline=OL)                         # the dorsal hump fin
    eye(d, 168, 94, 6.0, iris=(40, 80, 140, 255))
    d.ellipse(sc([(188, 120), (198, 130)]), fill=(220, 120, 110, 255), outline=OL)              # the pouting mouth
    d.ellipse(sc([(192, 123), (196, 127)]), fill=(80, 30, 30, 255))
    for k in range(3):   # the warmth rising off it
        x = 100 + k * 30
        d.line(sc(spline([(x, 66), (x + 4, 56), (x - 2, 46), (x + 3, 36)], 6)), fill=(255, 200, 160, 160), width=lw(1.0))
    return im


def cow_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 4, 158), (cx - 4, 178), (cx + 4, 178), (cx + 4, 158)]), fill=CWD, outline=OL)
    d.ellipse(sc([(cx - 16, 172), (cx + 16, 196)]), fill=CW, outline=OL)
    box = [(cx - 22, 40), (cx + 22, 40), (cx + 34, 64), (cx + 30, 150), (cx + 14, 162), (cx - 14, 162), (cx - 30, 150), (cx - 34, 64)]
    out = outlined(layer_poly(box, CW), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    hexes(sd, (cx - 36, 36, cx + 36, 166), CWD[:3] + (170,))
    for _ in range(26):
        x, y = rnd.uniform(cx - 28, cx + 28), rnd.uniform(46, 156)
        sd.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=SPOT)
    out.alpha_composite(clip_to(st, box))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 14, 44), (cx + s * 22, 12), (cx + s * 20, 46)]), fill=CWL, outline=OL)
        d.polygon(sc([(cx + s * 24, 152), (cx + s * 34, 176), (cx + s * 18, 158)]), fill=CWL, outline=OL)
        d.polygon(sc([(cx + s * 32, 84), (cx + s * 46, 92), (cx + s * 32, 98)]), fill=CWD, outline=OL)
        eye(d, cx + s * 22, 58, 4.4, iris=(40, 80, 140, 255))
    d.ellipse(sc([(cx - 5, 34), (cx + 5, 42)]), fill=(220, 120, 110, 255), outline=OL)
    return im


# ---------------- the prompt wrasse
WB, WBD, WBL = (40, 120, 230, 255), (20, 50, 120, 255), (140, 200, 255, 255)
YEL = (250, 210, 60, 255)


def wrasse_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(188 - t * 7.2, 112) for t in range(22)]
    top, bot, body = body_of(spine, [18, 26, 28, 26, 22, 17, 12, 8], 0.2)
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 16, 20, YEL, (200, 160, 30, 255), 9)
    dor = [(160, at(top, 160)[1] + 2)] + [(x, at(top, x)[1] - 8) for x in range(156, 50, -8)] + [(48, at(top, 48)[1] + 1)]
    d.polygon(sc(dor), fill=WBD, outline=OL)
    d.polygon(sc([(110, at(bot, 110)[1] - 1)] + [(x, at(bot, x)[1] + 7) for x in range(104, 54, -8)] + [(50, at(bot, 50)[1] - 1)]), fill=WBD, outline=OL)
    out = outlined(layer_poly(body, WB), 1.0)
    soft(out, body, [(box_of(top, 3), WBD[:3] + (110,)), ([(40, 114), (190, 130)], WBL[:3] + (160,))], 4)
    st = new(); sd = ImageDraw.Draw(st)
    sd.line(sc([(p[0], p[1] + (at(bot, p[0])[1] - p[1]) * 0.5) for p in top[1:]]), fill=(14, 16, 24, 255), width=lw(4.4))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    d.polygon(sc([(150, 116), (134, 124), (136, 114)]), fill=WBL[:3] + (200,), outline=OL)
    eye(d, hx - 12, hy - 5, 3.4, iris=(20, 20, 30, 255))
    d.polygon(sc([(hx + 1, hy + 1), (hx - 7, hy + 3), (hx + 1, hy + 6)]), fill=(80, 20, 30, 255), outline=OL)   # mouth open on a word
    for k in range(3):   # the whisper going out of it
        r = 6 + k * 6
        d.arc(sc([(hx + 2 - r * 0.4, hy + 3 - r * 0.6), (hx + 2 + r, hy + 3 + r * 0.6)]), 300, 60, fill=(220, 230, 255, 200 - k * 50), width=lw(0.9))
    return im


def wrasse_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 26 + t * 7.4) for t in range(22)]
    tx, ty = spine[-1]
    d.polygon(sc([(cx - 3, ty - 4), (cx - 14, ty + 16), (cx, ty + 8), (cx + 14, ty + 16), (cx + 3, ty - 4)]), fill=YEL, outline=OL)
    for s in (-1, 1): d.polygon(sc([(cx + s * 9, 58), (cx + s * 24, 70), (cx + s * 9, 70)]), fill=WBL[:3] + (200,), outline=OL)
    tp, bt = nosed(spine, [9, 12, 13, 12, 10, 8, 6, 4], 0.2)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, WB), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    sd.line(sc(spine[1:-1]), fill=WBD, width=lw(3.4))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 6, 38, 2.6, iris=(20, 20, 30, 255))
    return im


# ---------------- the pendulum jelly
BR, BRD, BRL = (210, 168, 80, 220), (140, 100, 40, 255), (250, 226, 150, 255)


def pendulum(rnd):
    im = new(); d = ImageDraw.Draw(im)
    pivot = (112, 6)
    bob = (138, 150)
    # the one long thread, the bell swung a little out to the side on it
    d.line(sc([pivot, bob]), fill=(60, 44, 20, 255), width=lw(2.4))
    d.line(sc([pivot, bob]), fill=BRL, width=lw(1.0))
    # the short fringe of tentacles under the bell
    for k in range(11):
        x = bob[0] - 24 + k * 4.8
        line = spline([(x, bob[1] + 12), (x + rnd.uniform(-3, 3), bob[1] + 24), (x - 3 + rnd.uniform(-3, 3), bob[1] + 34 + rnd.uniform(0, 10))], 5)
        d.line(sc(line), fill=BRD, width=lw(1.2))
    # the bell, round and heavy, like the bob of a pendulum: a translucent dome with a brass disc inside
    bell = new(); bd = ImageDraw.Draw(bell)
    bd.chord(sc([(bob[0] - 30, bob[1] - 28), (bob[0] + 30, bob[1] + 28)]), 180, 360, fill=BR, outline=OL, width=lw(1.4))
    bd.rectangle(sc([(bob[0] - 30, bob[1] - 1), (bob[0] + 30, bob[1] + 12)]), fill=BR, outline=OL, width=lw(1.4))
    bd.ellipse(sc([(bob[0] - 16, bob[1] - 16), (bob[0] + 16, bob[1] + 10)]), fill=BRD, outline=OL)
    bd.ellipse(sc([(bob[0] - 12, bob[1] - 13), (bob[0] + 4, bob[1] - 2)]), fill=BRL)
    for k in range(8):   # the radial canals
        a = math.radians(190 + k * 22)
        bd.line(sc([(bob[0], bob[1]), (bob[0] + math.cos(a) * 28, bob[1] + math.sin(a) * 26)]), fill=BRD[:3] + (140,), width=lw(0.8))
    for k in range(13):  # the scalloped rim
        x = bob[0] - 30 + k * 5
        bd.ellipse(sc([(x - 2.4, bob[1] + 10), (x + 2.4, bob[1] + 15)]), fill=BRL, outline=OL)
    im.alpha_composite(bell)
    d = ImageDraw.Draw(im)
    return im


save_all('Fish_Pit_FinderGoatfish', outlined(goat_side(random.Random(7601)), 0.6), outlined(goat_top(random.Random(7602)), 0.6))
def under(glow_box, fg, col=(255, 140, 60, 70), blur=6):
    g = new(); ImageDraw.Draw(g).ellipse(sc(glow_box), fill=col)
    g = g.filter(ImageFilter.GaussianBlur(blur * S)); g.alpha_composite(fg); return g


save_all('Fish_Pit_HotWaterCowfish', under([(30, 50), (200, 170)], outlined(cow_side(random.Random(7603)), 0.6)), under([(60, 30), (164, 200)], outlined(cow_top(random.Random(7604)), 0.6)))
save_all('Fish_Pit_PromptWrasse', outlined(wrasse_side(random.Random(7605)), 0.6), outlined(wrasse_top(random.Random(7606)), 0.6))
pj = under([(94, 110), (182, 190)], outlined(pendulum(random.Random(7607)), 0.6), (255, 210, 120, 60))
save_all('Fish_Pit_PendulumJelly', pj, pj)
