# Redraw 588: four creatures that were still land animals underwater, or dull. The Pitch Wyrm of the tar pits (its
# stubby salamander legs become two pairs of black paddle fins with ember-edged rays, a long tattered dorsal fin runs
# down its back to an eel's paddle of a tail, and gill slits open behind the red frills), the cloak spectral bat of the
# glowing curtain (now a bat-ray: a manta's flat blood-red body and wide wing-fins with fin rays where the finger bones
# were, a scalloped trailing edge, the bat's big ears turned to two rayed head fins, gill slits under the throat, a
# whip tail with a little fin), the hoopla penguin of the drowned fairground (a penguin-fish: the crest of prize tufts
# and the beak kept, the flippers become rayed pectoral fins, the feet a forked tail fin, a small dorsal fin, gill
# slits, scales on the white belly, and a hoopla ring won and worn round its neck) and the plug sea squirt of the
# drowned bathhouse (a glossy black rubbery barrel with a little brass pull-ring grown on top, two siphons rimmed in
# spotted orange, the orange basket showing through a paler window in its side, and the stolon trailing off it like
# the plug's chain, with tiny buds along it).
#   python art_redraw588.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops
wsrc = open(os.path.join(here, 'art_pitchwyrm.py')).read()
exec(wsrc[wsrc.index("PITCH, PITCH2, SHEEN"):wsrc.index("def wyrm_side(")])


def oval(cx, cy, rx, ry, a=0.0, n=28):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + math.cos(t) * rx * ca - math.sin(t) * ry * sa, cy + math.cos(t) * rx * sa + math.sin(t) * ry * ca)
            for t in [k * 2 * math.pi / n for k in range(n)]]


def rayed(d, base, tip, col, ray, w=0.8, n=6):
    """A fin: its base edge then its free edge (both point lists), filled, with rays from base to edge."""
    d.polygon(sc(base + tip[::-1]), fill=col, outline=OL)
    for k in range(n):
        t = (k + 0.5) / n
        a = base[min(len(base) - 1, int(t * (len(base) - 1)))]
        b = tip[min(len(tip) - 1, int(t * (len(tip) - 1)))]
        d.line(sc([a, b]), fill=ray, width=lw(w))


# ---------------- the Pitch Wyrm
def paddle(d, root, ang, L, W):
    # a black paddle fin, rays edged in ember
    ca, sa = math.cos(ang), math.sin(ang)
    P = lambda u, v: (root[0] + u * ca - v * sa, root[1] + u * sa + v * ca)
    edge = [P(L * math.cos(t) * 0.9 + L * 0.1, W * math.sin(t)) for t in [math.pi * (k / 12.0 - 0.5) for k in range(13)]]
    d.polygon(sc([P(0, -W * 0.5)] + edge + [P(0, W * 0.5)]), fill=PITCH2, outline=OL)
    for k in range(1, 12, 2):
        d.line(sc([P(0, 0), edge[k]]), fill=(70, 60, 64, 255), width=lw(0.9))
    d.line(sc(edge[1:-1]), fill=FRILL, width=lw(1.1))


def wyrm_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(204, 104), (182, 100), (156, 112), (126, 124), (96, 114), (66, 102), (40, 110), (14, 120)], 10)
    n = len(spine)
    ws = []
    for i in range(n):
        t = i / (n - 1)
        ws.append(8 + 42 * min(1.0, (t + 0.02) / 0.12) ** 0.4 * (1 - t) ** 0.5)
    bot, top = tube(spine, ws)
    body = poly(top, bot)
    # the long tattered dorsal fin from behind the frills to the tail, and on round under it as a paddle
    df = new(); dd = ImageDraw.Draw(df)
    edge = []
    for i in range(10, n - 1):
        x, y = top[i]
        edge.append((x, y - 9 - 4 * math.sin(i * 0.5) ** 2 - (3 if i % 7 == 0 else 0)))
    tail = [(spine[-1][0] - 14, spine[-1][1] + 2)]
    under = [(bot[i][0], bot[i][1] + 8 + 3 * math.sin(i * 0.6) ** 2) for i in range(n - 2, n - 26, -1)]
    dd.polygon(sc(edge + tail + under + bot[n - 26:n - 1] + top[10:n - 1][::-1]), fill=PITCH2)
    for i in range(10, n - 2, 2):
        dd.line(sc([top[i], (top[i][0] - 1, edge[i - 10][1])]), fill=(70, 60, 64, 255), width=lw(0.8))
    dd.line(sc(edge + tail + under), fill=FRILL[:3] + (200,), width=lw(1.0))
    im.alpha_composite(df)
    d = ImageDraw.Draw(im)
    # the fins where the legs were: two pairs of paddles, the far one darker behind
    for i0, ang in ((int(n * 0.18), 2.0), (int(n * 0.5), 1.9)):
        x, y = bot[i0]
        paddle(d, (x + 6, y - 4), ang + 0.25, 22, 8)
    d.polygon(sc(body), fill=PITCH)
    rg = new(); rd = ImageDraw.Draw(rg)
    for i in range(6, n - 4, 3):
        x, y = top[i]
        h = 2.5 + 1.5 * math.sin(i * 1.7) ** 2
        rd.polygon(sc([(x - 3, y + 1.5), (x - 0.5, y - h), (x + 2.5, y - h * 0.6), (x + 3.5, y + 1.5)]), fill=PITCH2)
    im.alpha_composite(rg)
    sh = new(); shd = ImageDraw.Draw(sh)
    for a, b in ((4, 18), (22, 40), (44, 60), (63, 70)):
        seg = [(top[i][0] * 0.62 + spine[i][0] * 0.38, top[i][1] * 0.62 + spine[i][1] * 0.38) for i in range(a, min(b, n - 1))]
        if len(seg) > 1: shd.line(sc(seg), fill=SHEEN[:3] + (200,), width=int(1.6 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    rf = new(); rfd = ImageDraw.Draw(rf)
    rfd.line(sc([(x, y - 2) for x, y in bot[3:n - 6]]), fill=(120, 60, 30, 170), width=int(3 * S))
    im.alpha_composite(clip_to(rf.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    # the near pair of paddles, over the body
    for i0, ang in ((int(n * 0.2), 2.3), (int(n * 0.52), 2.2)):
        x, y = bot[i0]
        paddle(od, (x - 2, y - 6), ang - 0.6, 32, 11)
    rnd = random.Random(5261)
    for i in range(8, n - 30, 6):   # pitch hanging off the belly in drips
        x, y = bot[i]
        L = rnd.uniform(4, 9)
        od.line(sc([(x, y - 1), (x, y + L)]), fill=PITCH, width=int(2.2 * S))
        od.ellipse(sc([(x - 1.8, y + L - 1.6), (x + 1.8, y + L + 2)]), fill=PITCH)
        od.ellipse(sc([(x - 0.6, y + L - 0.6), (x + 0.3, y + L + 0.6)]), fill=SHEEN)
    hx, hy = spine[4]
    for k in range(4):   # the gill slits, ember inside, behind the frills
        gx = hx - 14 - k * 4.5
        gy = (at(bot, gx)[1] + at(top, gx)[1]) / 2 + 4
        od.arc(sc([(gx - 2, gy - 5), (gx + 2, gy + 5)]), 270, 90, fill=EMBER[:3] + (230,), width=lw(1.2))
    for k, a in enumerate((-2.0, -2.5, -2.95)):
        frill(od, (hx - 2 + k * 2, hy - 12 + k * 8), a, 26 - k * 3, 7, 8)
    mx, my = spine[0][0] - 1, spine[0][1] + 2
    od.ellipse(sc([(mx - 5, my - 9), (mx + 4, my + 9)]), fill=(120, 30, 30, 255), outline=OL)
    for k in range(7):
        a = -1.3 + k * 0.43
        tx, ty = mx + math.cos(a) * 4, my + math.sin(a) * 8
        od.polygon(sc([(tx, ty), (tx - 2.6, ty - 0.8), (tx - 2.6, ty + 0.8)]), fill=(240, 226, 196, 255))
    for s in (-1, 1):
        od.line(sc(spline([(mx - 2, my + s * 6), (mx + 6, my + s * 10), (mx + 10, my + s * 9)], 6)), fill=PITCH2, width=int(1.4 * S))
    coal_eye(od, out, spine[1][0] - 3, spine[1][1] - 10, 5.0)
    return out


def wyrm_top():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 14), (106, 40), (124, 74), (128, 110), (100, 146), (96, 176), (118, 212)], 10)
    n = len(spine)
    ws = [10 + 38 * min(1.0, (i / (n - 1) + 0.02) / 0.12) ** 0.4 * (1 - i / (n - 1)) ** 0.5 for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for i0 in (int(n * 0.22), int(n * 0.52)):   # the paddles, out to both sides and swept back
        for side in (top, bot):
            x, y = side[i0]; cx, cy = spine[i0]
            dx, dy = x - cx, y - cy; m = math.hypot(dx, dy) or 1
            ang = math.atan2(dy / m + 0.7, dx / m)
            paddle(fd, (x - dx / m * 4, y - dy / m * 4), ang, 24, 8)
    # the paddle of a tail
    tx, ty = spine[-1]
    fd.polygon(sc([(tx - 3, ty - 14), (tx + 6, ty + 10), (tx + 2, ty + 12), (tx - 6, ty - 8)]), fill=PITCH2, outline=OL)
    im.alpha_composite(fl)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=PITCH)
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc([(x - 3, y) for x, y in spine[4:n - 6]]), fill=SHEEN[:3] + (170,), width=int(2.0 * S))
    shd.line(sc(spine[8:n - 2]), fill=FRILLD[:3] + (230,), width=int(2.4 * S))   # the dorsal fin's edge, seen from above
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    hx, hy = spine[3]
    for s in (-1, 1):
        for k in range(3):
            a = (0.05 + 0.4 * k) if s > 0 else (math.pi - 0.05 - 0.4 * k)
            frill(od, (hx + s * 15, hy + k * 6 - 4), a, 22 - k * 3, 6, 7)
    mx, my = spine[0]
    od.ellipse(sc([(mx - 8, my - 2), (mx + 8, my + 8)]), fill=(120, 30, 30, 255), outline=OL)
    for s in (-1, 1): coal_eye(od, out, mx + s * 11, my + 12, 4.2)
    return out


# ---------------- the cloak spectral bat, now a bat-ray
CB, CBD, CBL = (150, 26, 36, 255), (84, 12, 20, 255), (214, 86, 90, 255)
WING, WINGD = (110, 20, 34, 240), (60, 8, 16, 255)


def batray_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    # the whip of a tail, with its little fin
    d.line(sc(spline([(cx, 150), (cx + 4, 180), (cx - 2, 206), (cx + 3, 220)], 8)), fill=OL, width=lw(3.4))
    d.line(sc(spline([(cx, 150), (cx + 4, 180), (cx - 2, 206), (cx + 3, 220)], 8)), fill=CBD, width=lw(1.8))
    d.polygon(sc([(cx + 2, 176), (cx + 12, 186), (cx + 3, 190)]), fill=CBL, outline=OL)
    # the wing-fins: a manta's, with fin rays where the finger bones were and a scalloped trailing edge
    for s in (-1, 1):
        lead = spline([(cx + s * 14, 70), (cx + s * 50, 60), (cx + s * 86, 74), (cx + s * 104, 96)], 8)
        trail = []
        for k in range(5):   # the scallops
            t0, t1 = k / 5.0, (k + 1) / 5.0
            a = (cx + s * (104 - 84 * t0), 96 + 44 * t0)
            b = (cx + s * (104 - 84 * t1), 96 + 44 * t1)
            m = ((a[0] + b[0]) / 2 + s * -2, (a[1] + b[1]) / 2 - 6)
            trail += spline([a, m, b], 4)
        wing = lead + trail + [(cx + s * 14, 150)]
        d.polygon(sc(wing), fill=WING, outline=OL)
        for k in range(6):   # the rays, from the body out to the edge
            t = (k + 0.5) / 6.0
            tip = trail[int(t * (len(trail) - 1))] if k > 0 else lead[-1]
            d.line(sc(spline([(cx + s * 16, 82 + k * 8), ((cx + s * 16 + tip[0]) / 2, (82 + k * 8 + tip[1]) / 2 - 4), tip], 6)), fill=WINGD, width=lw(1.2))
        d.line(sc(lead), fill=CBL, width=lw(1.2))
    # the body: a flat teardrop down the middle
    body = spline([(cx, 52), (cx + 18, 70), (cx + 20, 110), (cx + 10, 150), (cx, 158), (cx - 10, 150), (cx - 20, 110), (cx - 18, 70), (cx, 52)], 8)
    out = outlined(layer_poly(body, CB), 1.0)
    soft(out, body, [([(cx - 14, 60), (cx + 6, 120)], CBL[:3] + (150,))], 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the ears, become two rayed head fins
    for s in (-1, 1):
        base = [(cx + s * 6, 60), (cx + s * 14, 64)]
        tip = [(cx + s * 8, 34), (cx + s * 22, 40)]
        rayed(d, base, tip, CBL, CBD, 0.8, 4)
        eye(d, cx + s * 9, 66, 3.6, iris=(30, 10, 10, 255))
    d.polygon(sc([(cx - 3, 56), (cx, 50), (cx + 3, 56), (cx, 60)]), fill=CBD, outline=OL)   # the nose-leaf
    return im


def batray_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # far wing-fin, raised, behind
    far = spline([(120, 100), (110, 60), (90, 34), (70, 30)], 8) + spline([(70, 30), (66, 52), (60, 76), (72, 98)], 8)
    d.polygon(sc(far), fill=WINGD, outline=OL)
    for tip in ((96, 36), (76, 32), (66, 56), (64, 78)):
        d.line(sc([(116, 100), tip]), fill=(40, 4, 10, 255), width=lw(1.2))
    # tail
    d.line(sc(spline([(70, 112), (44, 118), (22, 112), (6, 118)], 8)), fill=OL, width=lw(3.4))
    d.line(sc(spline([(70, 112), (44, 118), (22, 112), (6, 118)], 8)), fill=CBD, width=lw(1.8))
    d.polygon(sc([(30, 114), (22, 102), (18, 116)]), fill=CBL, outline=OL)
    # the body, flattened, with the head at the right
    body = spline([(186, 110), (170, 96), (130, 92), (90, 98), (66, 110), (90, 122), (130, 126), (170, 122), (186, 110)], 8)
    out = outlined(layer_poly(body, CB), 1.0)
    soft(out, body, [([(90, 90), (180, 108)], CBL[:3] + (150,)), ([(80, 114), (180, 130)], CBD[:3] + (130,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # near wing-fin, swept down mid-stroke, rayed, scalloped
    lead = spline([(150, 112), (132, 134), (112, 160), (92, 176)], 8)
    trail = []
    for k in range(4):
        a = (92 + k * 9, 176 - k * 18); b = (92 + (k + 1) * 9, 176 - (k + 1) * 18)
        trail += spline([a, ((a[0] + b[0]) / 2 - 5, (a[1] + b[1]) / 2 - 2), b], 4)
    trail = trail + [(120, 112)]
    d.polygon(sc(lead + trail), fill=WING, outline=OL)
    for k in range(5):
        tip = trail[int((k + 0.5) / 5.0 * (len(trail) - 2))]
        d.line(sc([(140, 114), tip]), fill=WINGD, width=lw(1.2))
    d.line(sc(lead), fill=CBL, width=lw(1.2))
    # the head: the big ears as rayed fins, the nose-leaf, gill slits under the throat
    rayed(d, [(170, 98), (178, 100)], [(160, 66), (176, 72)], CBL, CBD, 0.8, 4)
    for k in range(4):
        gx = 156 - k * 5
        d.arc(sc([(gx - 2, 116), (gx + 2, 124)]), 250, 110, fill=CBD, width=lw(1.2))
    d.polygon(sc([(186, 104), (194, 100), (192, 110), (186, 112)]), fill=CBD, outline=OL)
    eye(d, 176, 104, 4.4, iris=(30, 10, 10, 255))
    for k in range(3):   # the little fangs
        d.polygon(sc([(184 - k * 3, 114), (183 - k * 3, 119), (182 - k * 3, 114)]), fill=(250, 244, 230, 255))
    return im


# ---------------- the hoopla penguin, now a penguin-fish
PB, PBD, PW, PWD = (36, 40, 52, 255), (16, 18, 26, 255), (244, 244, 236, 255), (196, 198, 196, 255)
BEAK = (232, 116, 40, 255)
TUFT = [(255, 210, 40, 255), (240, 60, 90, 255), (60, 170, 240, 255), (120, 220, 90, 255)]
RING = (240, 70, 60, 255)


def tufts(d, x, y, ang, rnd, L=16):
    for k in range(7):
        a = ang + (k - 3) * 0.16
        c = TUFT[k % 4]
        e = (x + math.cos(a) * L * rnd.uniform(0.8, 1.1), y + math.sin(a) * L * rnd.uniform(0.8, 1.1))
        d.line(sc(spline([(x, y), ((x + e[0]) / 2, (y + e[1]) / 2 - 2), e], 5)), fill=OL, width=lw(2.4))
        d.line(sc(spline([(x, y), ((x + e[0]) / 2, (y + e[1]) / 2 - 2), e], 5)), fill=c, width=lw(1.3))


def penguin_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 5.8, 112 + t * 0.4) for t in range(26)]
    top, bot, body = body_of(spine, [40, 46, 44, 36, 24, 12, 7], 0.3)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 22, 26, PB, PBD, 8)   # the forked tail fin where the feet were
    d.polygon(sc([(112, at(top, 112)[1] + 3), (100, at(top, 100)[1] - 16), (88, at(top, 88)[1] + 3)]), fill=PB, outline=OL)
    out = outlined(layer_poly(body, PB), 1.0)
    wb = new(); wd = ImageDraw.Draw(wb)   # the white belly, scaled
    wd.polygon(sc([(p[0], p[1] - 14) for p in bot[2:-6]] + bot[2:-6][::-1]), fill=PW)
    out.alpha_composite(clip_to(wb, body))
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for row in range(3):
        for k in range(14):
            x = 60 + k * 9 + row * 4.5; y = at(bot, x)[1] - 4 - row * 5
            sd.arc(sc([(x - 4, y - 3), (x + 4, y + 3)]), 0, 180, fill=PWD, width=lw(0.8))
    out.alpha_composite(clip_to(sc_, body))
    soft(out, body, [([(70, 80), (190, 104)], (110, 120, 150, 150))], 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    # the hoopla ring, won and worn round its neck
    d.ellipse(sc([(hx - 34, hy - 24), (hx - 24, hy + 26)]), outline=OL, width=lw(4.4))
    d.ellipse(sc([(hx - 34, hy - 24), (hx - 24, hy + 26)]), outline=RING, width=lw(2.6))
    for k in range(5):   # the gill slits
        d.arc(sc([(hx - 46 - k * 4, hy - 6), (hx - 42 - k * 4, hy + 10)]), 250, 110, fill=PWD if k % 2 else (90, 96, 120, 255), width=lw(1.1))
    # the flipper, a rayed pectoral fin
    rayed(d, [(hx - 60, hy + 4), (hx - 48, hy + 2)], [(hx - 92, hy + 30), (hx - 76, hy + 34)], PB, (90, 100, 130, 255), 0.9, 5)
    d.polygon(sc([(hx + 2, hy - 2), (hx + 20, hy + 2), (hx + 2, hy + 6)]), fill=BEAK, outline=OL)
    eye(d, hx - 12, hy - 8, 4.2, iris=(150, 30, 30, 255))
    tufts(d, hx - 14, hy - 14, -2.6, rnd)
    return im


def penguin_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        rayed(d, [(cx + s * 20, 84), (cx + s * 22, 100)], [(cx + s * 52, 118), (cx + s * 46, 128)], PB, (90, 100, 130, 255), 0.9, 5)
    d.polygon(sc([(cx, 186), (cx - 22, 214), (cx, 204), (cx + 22, 214)]), fill=PB, outline=OL)
    spine = [(cx, 40 + t * 5.8) for t in range(26)]
    tp, bt = nosed(spine, [34, 40, 38, 30, 20, 12, 8], 0.3)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, PB), 1.0)
    soft(out, body, [([(cx - 16, 50), (cx + 4, 160)], (110, 120, 150, 160))], 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 120), (cx, 150)]), fill=PBD, width=lw(2.2))   # the dorsal fin from above
    d.ellipse(sc([(cx - 26, 66), (cx + 26, 78)]), outline=OL, width=lw(4.4))
    d.ellipse(sc([(cx - 26, 66), (cx + 26, 78)]), outline=RING, width=lw(2.6))
    d.polygon(sc([(cx - 3, 40), (cx, 26), (cx + 3, 40)]), fill=BEAK, outline=OL)
    for s in (-1, 1):
        eye(d, cx + s * 10, 48, 3.4, iris=(150, 30, 30, 255))
        tufts(d, cx + s * 12, 50, math.radians(90 - s * 70) if s > 0 else math.radians(160), rnd, 14)
    return im


# ---------------- the plug sea squirt
PS, PSD, PSL = (30, 24, 30, 255), (12, 10, 14, 255), (120, 104, 120, 255)
ORG, ORGD = (246, 150, 40, 255), (170, 80, 20, 255)
BRASS, BRASSD = (214, 170, 70, 255), (130, 96, 30, 255)


def siphon(d, x, y, rx, ry, rnd):
    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=PSD, outline=OL)
    for k in range(10):   # the spotted orange rim
        a = k * math.pi / 5
        px, py = x + math.cos(a) * rx * 0.86, y + math.sin(a) * ry * 0.86
        d.ellipse(sc([(px - 1.6, py - 1.6), (px + 1.6, py + 1.6)]), fill=ORG)
    d.ellipse(sc([(x - rx * 0.45, y - ry * 0.45), (x + rx * 0.45, y + ry * 0.45)]), fill=(4, 2, 4, 255))


def stolon(d, pts, rnd):
    d.line(sc(pts), fill=OL, width=lw(3.0)); d.line(sc(pts), fill=PSL, width=lw(1.6))
    for k in range(2, len(pts) - 1, 3):
        x, y = pts[k]; r = 2.2 + (k % 2)
        d.ellipse(sc([(x - r, y - r - 2), (x + r, y + r - 2)]), fill=PS, outline=OL)
        d.ellipse(sc([(x - 0.8, y - r - 2.4), (x + 0.8, y - r - 0.8)]), fill=ORG)


def squirt_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    stolon(d, spline([(146, 176), (168, 184), (188, 178), (204, 186), (214, 180)], 6), rnd)
    body = spline([(80, 176), (70, 140), (76, 96), (92, 70), (112, 64), (134, 72), (148, 100), (152, 140), (146, 176), (112, 184), (80, 176)], 8)
    out = outlined(layer_poly(body, PS), 1.2)
    win = new(); wd = ImageDraw.Draw(win)   # the paler window, with the orange basket through it
    wd.ellipse(sc([(94, 104), (136, 160)]), fill=(80, 60, 76, 200))
    for r in range(5):
        wd.line(sc([(100, 112 + r * 10), (130, 112 + r * 10)]), fill=ORGD[:3] + (200,), width=lw(1.4))
    for c in range(4):
        wd.line(sc([(104 + c * 8, 108), (104 + c * 8, 156)]), fill=ORGD[:3] + (160,), width=lw(1.0))
    wd.ellipse(sc([(116, 140), (128, 152)]), fill=(220, 60, 60, 200))   # the heart
    out.alpha_composite(clip_to(win.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    soft(out, body, [([(78, 70), (104, 160)], PSL[:3] + (160,)), ([(120, 70), (150, 180)], PSD[:3] + (160,))], 6)
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc(spline([(84, 150), (82, 112), (94, 82)], 6)), fill=(230, 220, 240, 200), width=lw(2.2))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the oral siphon on top, the atrial one on the side
    d.polygon(sc([(98, 72), (100, 50), (122, 50), (126, 72)]), fill=PS, outline=OL)
    siphon(d, 111, 50, 12, 5, rnd)
    d.polygon(sc([(144, 96), (162, 92), (164, 112), (148, 116)]), fill=PS, outline=OL)
    siphon(d, 163, 102, 4.5, 10, rnd)
    # the little brass pull-ring grown on its top
    d.ellipse(sc([(102, 22), (120, 40)]), outline=OL, width=lw(4.0))
    d.ellipse(sc([(102, 22), (120, 40)]), outline=BRASS, width=lw(2.4))
    d.arc(sc([(103, 23), (119, 39)]), 200, 300, fill=(255, 236, 170, 255), width=lw(1.0))
    d.line(sc([(111, 40), (111, 46)]), fill=BRASSD, width=lw(2.4))
    # a squirt of water from the side siphon
    for k in range(5):
        d.ellipse(sc([(170 + k * 6, 100 - k * 2), (173 + k * 6, 103 - k * 2)]), fill=(200, 230, 255, 160 - k * 25))
    return im


def squirt_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    stolon(d, spline([(cx + 40, 150), (cx + 62, 168), (cx + 56, 192), (cx + 76, 210)], 6), rnd)
    body = oval(cx, 112, 48, 50, 0, 40)
    out = outlined(layer_poly(body, PS), 1.2)
    soft(out, body, [([(cx - 44, 64), (cx + 4, 130)], PSL[:3] + (170,)), ([(cx, 110), (cx + 48, 162)], PSD[:3] + (170,))], 8)
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.arc(sc([(cx - 40, 70), (cx + 40, 150)]), 190, 250, fill=(230, 220, 240, 200), width=lw(2.4))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    siphon(d, cx - 8, 100, 12, 12, rnd)
    siphon(d, cx + 24, 130, 8, 8, rnd)
    d.ellipse(sc([(cx - 20, 82), (cx + 4, 106)]), outline=OL, width=lw(4.0))
    d.ellipse(sc([(cx - 20, 82), (cx + 4, 106)]), outline=BRASS, width=lw(2.4))
    return im


save_all('Fish_Pit_PitchWyrm', wyrm_side(), wyrm_top())
save_all('Fish_Pit_CloakSquid', batray_side(random.Random(5881)), batray_top(random.Random(5881)))
save_all('Fish_Pit_HooplaCrab', penguin_side(random.Random(5882)), penguin_top(random.Random(5882)))
save_all('Fish_Pit_PlugSnail', squirt_side(random.Random(5883)), squirt_top(random.Random(5883)))
