# Redraw 583: four more creatures that were land mammals or birds with a fish's tail stuck on, and nothing else of the sea.
#  - The tank jelly of the upturned aquarium: was a barn owl. Now a tank owl skate: a skate's wide disc for the owl's
#    spread wings, tawny gold flecked white and grey like barn-owl feathers, the edges barred like an owl's flight
#    feathers, and on the snout a white heart-shaped face round two great dark eyes. It lies flat on the tanks' glass,
#    face down, so from inside the tank it is a face.
#  - The curtain jelly of the drowned theatre: was a golden pheasant. Now a pheasant betta, a fighting fish in the
#    pheasant's colours: a scarlet body, a great golden crest of a dorsal, gill covers and pectorals in the cape's orange
#    barred black, and a tail longer than the rest of it, red-brown barred gold, hanging down like a curtain.
#  - The glass squid of the prism caves: was a springhare. Now a glass springer, a blenny of clear pink glass: the spine
#    and the swim bladder showing through, a blunt head with big eyes and two tall branched cirri over them like a
#    hare's ears, long stiff pelvic fins it sits up and springs on, and a long tail with a black tip.
#  - The escapologist of the drowned menagerie: was a spiny mouse. Now an escapologist spiny eel: a long sandy eel
#    mottled pale, a row of short separate spines down its back where the mouse's were, a fleshy pointed snout with a
#    little trunk at the tip for picking locks, big round pink pectorals where the mouse's ears were, and a fringe of fin
#    running round the tail.
#   python art_redraw583.py <OpenSeas Textures>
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


def flecks(out, body, rnd, box, n, cols, r=(0.8, 2.0)):
    fl = new(); fd = ImageDraw.Draw(fl)
    (x0, y0), (x1, y1) = box
    for _ in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1); rr = rnd.uniform(*r)
        fd.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=rnd.choice(cols))
    out.alpha_composite(clip_to(fl, body))


# ---------------- the tank owl skate
OW, OWD, OWL = (214, 168, 96, 255), (150, 110, 60, 255), (240, 210, 150, 255)
FACE, FACED = (246, 240, 230, 255), (200, 180, 160, 255)


def heart(cx, cy, w, h):
    pts = []
    for k in range(41):
        t = k / 40 * 2 * math.pi
        x = 16 * math.sin(t) ** 3
        y = -(13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t))
        pts.append((cx + x / 17 * w, cy + y / 17 * h))
    return pts


def skate_tail(d, pts):
    d.line(sc(pts), fill=OL, width=lw(6)); d.line(sc(pts), fill=OWD, width=lw(4))
    for k in range(2, len(pts) - 1, 2):   # the row of thorns
        x, y = pts[k]; d.polygon(sc([(x - 2, y), (x, y - 4), (x + 2, y)]), fill=FACE, outline=OL)
    x, y = pts[-3]; d.polygon(sc([(x, y), (x - 6, y - 7), (x - 10, y - 1)]), fill=OW, outline=OL)   # the little dorsal fins near the tip


def owl_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    skate_tail(d, spline([(90, 128), (60, 134), (30, 136), (12, 132)], 10))
    disc = spline([(196, 118), (176, 104), (130, 94), (80, 104), (60, 120), (84, 140), (132, 150), (178, 136), (196, 118)], 12)
    out = outlined(layer_poly(disc, OW), 1.0)
    flecks(out, disc, rnd, ((60, 92), (196, 150)), 120, [(250, 248, 240, 255), (120, 110, 100, 255), (255, 236, 200, 255)], (0.6, 1.6))
    bars = new(); bd = ImageDraw.Draw(bars)
    for k in range(9):   # the owl's flight-feather bars round the back edge of the wings
        x = 70 + k * 9
        bd.line(sc([(x, 102 + abs(k - 4) * 0.6), (x - 6, 96)]), fill=OWD[:3] + (200,), width=lw(1.6))
        bd.line(sc([(x, 142 - abs(k - 4) * 0.6), (x - 6, 150)]), fill=OWD[:3] + (200,), width=lw(1.6))
    out.alpha_composite(clip_to(bars, disc))
    soft(out, disc, [([(100, 98), (180, 116)], OWL[:3] + (150,)), ([(70, 130), (180, 150)], OWD[:3] + (120,))], 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hf = heart(172, 120, 18, 16)   # the white heart-shaped face on the snout
    d.polygon(sc(hf), fill=FACE, outline=FACED)
    d.line(sc([(172, 108), (172, 130)]), fill=FACED, width=lw(0.8))
    for s in (-1, 1): eye(d, 172 + s * 7, 118, 4.4, iris=(30, 20, 16, 255))
    d.polygon(sc([(194, 118), (200, 120), (194, 122)]), fill=(200, 160, 120, 255), outline=OL)   # the pointed snout tip
    return im


def owl_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    skate_tail(d, spline([(cx, 140), (cx + 2, 170), (cx - 2, 196), (cx, 214)], 10))
    disc = spline([(cx, 22), (cx + 30, 52), (cx + 82, 96), (cx + 40, 132), (cx, 150), (cx - 40, 132), (cx - 82, 96), (cx - 30, 52), (cx, 22)], 12)
    out = outlined(layer_poly(disc, OW), 1.0)
    flecks(out, disc, rnd, ((cx - 82, 22), (cx + 82, 150)), 220, [(250, 248, 240, 255), (120, 110, 100, 255), (255, 236, 200, 255)], (0.6, 1.6))
    bars = new(); bd = ImageDraw.Draw(bars)
    for s in (-1, 1):
        for k in range(8):
            x, y = cx + s * (40 + k * 6), 88 + k * 5
            bd.line(sc([(x, y), (x + s * 14, y - 6)]), fill=OWD[:3] + (200,), width=lw(1.8))
    out.alpha_composite(clip_to(bars, disc))
    soft(out, disc, [([(cx - 30, 50), (cx + 30, 130)], OWL[:3] + (140,))], 8)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc(heart(cx, 62, 24, 24)), fill=FACE, outline=FACED)
    d.line(sc([(cx, 46), (cx, 76)]), fill=FACED, width=lw(0.8))
    for s in (-1, 1): eye(d, cx + s * 9, 58, 5, iris=(30, 20, 16, 255))
    for s in (-1, 1): d.arc(sc([(cx + s * 12 - 6, 74), (cx + s * 12 + 6, 84)]), 0, 180, fill=OWD, width=lw(1.2))   # the spiracles
    return im


# ---------------- the pheasant betta
RED, REDD, REDL = (200, 36, 30, 255), (120, 16, 16, 255), (240, 90, 70, 255)
GOLDC, GOLDD = (246, 196, 60, 255), (176, 126, 30, 255)
CAPE, BAR = (240, 140, 40, 255), (30, 20, 16, 255)
TAILC = (150, 60, 30, 255)


def barred_fan(d, x, y, a0, a1, r, col, bar, n=7):
    pts = [(x, y)] + [(x + r * math.cos(math.radians(a0 + (a1 - a0) * k / 20)), y + r * math.sin(math.radians(a0 + (a1 - a0) * k / 20))) for k in range(21)]
    d.polygon(sc(pts), fill=col, outline=OL)
    for k in range(1, n):
        rr = r * k / n
        d.arc(sc([(x - rr, y - rr), (x + rr, y + rr)]), a0, a1, fill=bar, width=lw(1.2))


def betta_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(176 - t * 3.6, 104 + (t / 25) ** 2 * 6) for t in range(26)]
    top, bot, body = body_of(spine, [26, 30, 30, 26, 20, 14, 10], 0.16)
    tx, ty = spine[-1]
    # the great tail, hanging down like a curtain, in long folds, barred gold
    tail = spline([(tx + 6, ty - 10), (tx - 30, ty - 22), (tx - 64, ty - 8), (tx - 76, ty + 40), (tx - 70, ty + 86), (tx - 40, ty + 96), (tx - 10, ty + 70), (tx + 8, ty + 12)], 12)
    d.polygon(sc(tail), fill=TAILC, outline=OL)
    for k in range(9):   # the folds
        a = k / 8
        d.line(sc(spline([(tx + 2, ty), (tx - 30 - a * 30, ty + 10 + a * 20), (tx - 60 + a * 40, ty + 80 + a * 8)], 6)), fill=REDD, width=lw(1))
    for k in range(6):   # gold bars across the folds
        y = ty + 6 + k * 14
        d.line(sc(spline([(tx - 4, y - 6), (tx - 34, y + 2), (tx - 66 + k * 4, y - 2)], 6)), fill=GOLDC[:3] + (220,), width=lw(1.8))
    # the anal fin, a red skirt
    an = [(150, at(bot, 150)[1] - 2), (146, at(bot, 146)[1] + 30), (110, at(bot, 110)[1] + 44), (96, at(bot, 96)[1] - 2)]
    d.polygon(sc(spline(an, 6)), fill=RED, outline=OL)
    # the golden crest of a dorsal
    cr = [(140, at(top, 140)[1] + 2), (130, at(top, 130)[1] - 30), (100, at(top, 100)[1] - 40), (84, at(top, 84)[1] - 20), (96, at(top, 96)[1] + 2)]
    d.polygon(sc(spline(cr, 8)), fill=GOLDC, outline=OL)
    for k in range(6): d.line(sc([(138 - k * 8, at(top, 138 - k * 8)[1]), (128 - k * 8, at(top, 128 - k * 8)[1] - 30 + abs(k - 2) * 2)]), fill=GOLDD, width=lw(0.8))
    out = outlined(layer_poly(body, RED), 1.0)
    scales(out, body, rnd, ((96, 84), (180, 132)), REDD[:3] + (160,), 3.6, 6)
    cape = new(); ImageDraw.Draw(cape).polygon(sc([(176, 80), (156, 80), (150, 136), (176, 136)]), fill=CAPE)
    cd = ImageDraw.Draw(cape)
    for k in range(5): cd.arc(sc([(150 - k * 2, 84 + k * 6), (172 - k * 2, 104 + k * 6)]), 90, 270, fill=BAR, width=lw(1.4))
    out.alpha_composite(clip_to(cape, body))
    soft(out, body, [([(110, 86), (180, 100)], REDL[:3] + (140,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    eye(d, hx - 10, hy - 6, 4.2, iris=(30, 14, 10, 255))
    d.arc(sc([(hx - 8, hy - 2), (hx + 2, hy + 8)]), 280, 60, fill=OL, width=lw(1.4))   # the upturned fighter's mouth
    barred_fan(d, 148, 118, 110, 170, 22, CAPE, BAR)   # the pectoral, barred like the cape
    d.line(sc(spline([(150, at(bot, 150)[1]), (156, 150), (164, 160)], 6)), fill=OL, width=lw(2.6)); d.line(sc(spline([(150, at(bot, 150)[1]), (156, 150), (164, 160)], 6)), fill=REDL, width=lw(1.4))   # the long thin pelvic fin
    return im


def betta_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    tail = spline([(cx - 8, 120), (cx - 40, 150), (cx - 30, 210), (cx, 220), (cx + 30, 210), (cx + 40, 150), (cx + 8, 120)], 12)
    d.polygon(sc(tail), fill=TAILC, outline=OL)
    for k in range(7): d.line(sc([(cx, 124), (cx - 30 + k * 10, 212)]), fill=REDD, width=lw(1))
    for k in range(4): d.arc(sc([(cx - 30, 120 + k * 22), (cx + 30, 170 + k * 22)]), 30, 150, fill=GOLDC, width=lw(1.6))
    for s in (-1, 1): barred_fan(d, cx + s * 12, 70, 180 if s < 0 else -40, 230 if s < 0 else 0, 24, CAPE, BAR)
    spine = [(cx, 36 + t * 3.8) for t in range(26)]
    tp, bt = nosed(spine, [18, 22, 20, 16, 12, 9, 6], 0.16)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, RED), 1.0)
    soft(out, body, [([(cx - 4, 46), (cx + 4, 120)], REDL[:3] + (150,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx, 60), (cx - 6, 84), (cx, 116), (cx + 6, 84), (cx, 60)], 6)), fill=GOLDC, outline=OL)   # the crest seen from above
    for s in (-1, 1): eye(d, cx + s * 9, 44, 3.6, iris=(30, 14, 10, 255))
    return im


# ---------------- the glass springer
GL, GLD, GLL = (250, 200, 220, 150), (200, 120, 160, 220), (255, 236, 246, 200)
TIP = (40, 30, 40, 255)


def cirrus(d, x, y, h, lean):
    pts = spline([(x, y), (x + lean * 0.4, y - h * 0.6), (x + lean, y - h)], 6)
    d.line(sc(pts), fill=OL, width=lw(3)); d.line(sc(pts), fill=GLL[:3] + (255,), width=lw(1.8))
    for k in (2, 4):   # branched
        bx, by = pts[k]; d.line(sc([(bx, by), (bx + 5, by - 4)]), fill=OL, width=lw(1.2))


def springer_glow(im, cx, cy, r):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(cx - r, cy - r * 0.6), (cx + r, cy + r * 0.6)]), fill=(255, 140, 190, 70))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(10 * S)))


def springer_side(rnd):
    im = new(); springer_glow(im, 120, 112, 84)
    d = ImageDraw.Draw(im)
    spine = [(170 - t * 5.8, 104 + (t / 25) ** 1.6 * 14) for t in range(26)]
    top, bot, body = body_of(spine, [30, 30, 24, 18, 13, 9, 6], 0.32)
    tx, ty = spine[-1]
    d.polygon(sc([(tx + 8, ty - 4), (tx - 10, ty - 12), (tx - 14, ty + 4), (tx - 6, ty + 12), (tx + 8, ty + 4)]), fill=TIP, outline=OL)   # the black tip
    dor = [(156, at(top, 156)[1] + 2)] + [(150 - k * 8, at(top, 150 - k * 8)[1] - 10) for k in range(12)] + [(tx + 10, at(top, tx + 10)[1] + 2)]
    d.polygon(sc(dor), fill=GL, outline=GLD)
    out = outlined(layer_poly(body, GL), 1.0)
    inner = new(); idr = ImageDraw.Draw(inner)
    idr.line(sc(spine[2:]), fill=GLD, width=lw(1.6))   # the spine showing through
    for k in range(3, 24, 2):
        x, y = spine[k]; idr.line(sc([(x, y - 6), (x - 2, y + 6)]), fill=GLD[:3] + (150,), width=lw(0.7))
    idr.ellipse(sc([(118, 104), (150, 118)]), fill=(255, 250, 220, 200), outline=GLD)   # the silvery swim bladder
    out.alpha_composite(clip_to(inner, body))
    soft(out, body, [([(120, 86), (170, 100)], GLL[:3] + (180,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    eye(d, hx - 12, hy - 14, 6, iris=(40, 20, 30, 255))
    cirrus(d, hx - 16, hy - 20, 30, -6); cirrus(d, hx - 10, hy - 20, 34, 4)   # the tall cirri over the eyes, like a hare's ears
    d.arc(sc([(hx - 8, hy - 4), (hx + 2, hy + 6)]), 300, 80, fill=OL, width=lw(1.4))
    for k in range(2):   # the long stiff pelvic fins it sits up and springs on: a narrow membrane on two thick rays
        x0 = 152 - k * 8
        y0 = at(bot, x0)[1] - 2
        fin = [(x0 + 3, y0), (x0 - 6, 150), (x0 - 4, 166), (x0 + 10, 168), (x0 + 6, 152), (x0 + 8, y0)]
        d.polygon(sc(fin), fill=GL, outline=GLD)
        for q in ((x0 + 3, y0, x0 - 4, 166), (x0 + 7, y0, x0 + 10, 168)):
            d.line(sc([(q[0], q[1]), (q[2], q[3])]), fill=GLL[:3] + (255,), width=lw(1.6))
    fan(d, 140, 116, 120, 200, 18, GLL, GLD, 10)
    return im


def springer_top(rnd):
    cx = 112
    im = new(); springer_glow(im, cx, 100, 70)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        fan(d, cx + s * 14, 74, 180 if s < 0 else -40, 230 if s < 0 else 0, 22, GLL, GLD, 10)
        fin = [(cx + s * 8, 84), (cx + s * 30, 104), (cx + s * 34, 116), (cx + s * 12, 96)]
        d.polygon(sc(fin), fill=GL, outline=GLD)
        d.line(sc([(cx + s * 8, 86), (cx + s * 32, 110)]), fill=GLL[:3] + (255,), width=lw(1.4))
    spine = [(cx, 40 + t * 6.4) for t in range(26)]
    tp, bt = nosed(spine, [24, 22, 18, 13, 9, 6, 4], 0.32)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, GL), 1.0)
    inner = new(); ImageDraw.Draw(inner).line(sc(spine[2:]), fill=GLD, width=lw(1.6))
    out.alpha_composite(clip_to(inner, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    tx, ty = spine[-1]; d.ellipse(sc([(tx - 5, ty - 6), (tx + 5, ty + 8)]), fill=TIP, outline=OL)
    for s in (-1, 1):
        eye(d, cx + s * 10, 50, 5, iris=(40, 20, 30, 255))
        cirrus(d, cx + s * 10, 44, 24, s * 8)
    return im


# ---------------- the escapologist spiny eel
EE, EED, EEL = (196, 160, 110, 255), (120, 90, 56, 255), (232, 210, 170, 255)
EAR = (240, 170, 170, 255)


def spiny_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 6.6, 116 + math.sin(t / 25 * 2.4 * math.pi) * 10) for t in range(26)]
    top, bot, body = body_of(spine, [16, 18, 18, 17, 15, 11, 6], 0.24)
    # the fringe of fin round the tail
    fr = top[12:] + [(spine[-1][0] - 10, spine[-1][1])] + bot[12:][::-1]
    d.polygon(sc(fr), fill=EED)
    out = outlined(layer_poly(body, EE), 1.0)
    flecks(out, body, rnd, ((20, 90), (190, 140)), 90, [EEL, (150, 116, 76, 255)], (1.2, 3.0))
    soft(out, body, [([(30, 100), (186, 110)], EEL[:3] + (120,)), ([(30, 122), (186, 134)], (250, 236, 210, 150))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(4, 14):   # the row of short separate spines where the mouse's were
        x, y = at(top, spine[k][0])
        d.polygon(sc([(x - 2, y + 1), (x + 1, y - 7), (x + 3, y + 1)]), fill=EEL, outline=OL)
    hx, hy = spine[0]
    pts = [(hx - 2, hy - 2), (hx + 10, hy - 3), (hx + 16, hy - 1)]   # the fleshy snout with its little trunk
    d.line(sc(pts), fill=OL, width=lw(5)); d.line(sc(pts), fill=EE, width=lw(3.2))
    d.ellipse(sc([(hx + 14, hy - 3.4), (hx + 19, hy + 1.4)]), fill=EAR, outline=OL)
    eye(d, hx - 8, hy - 5, 4.4, iris=(20, 14, 10, 255))
    d.ellipse(sc([(hx - 26, hy - 4), (hx - 10, hy + 12)]), fill=EAR, outline=OL)   # the big round pink pectoral, where the ear was
    d.arc(sc([(hx - 23, hy - 1), (hx - 13, hy + 9)]), 200, 340, fill=(200, 120, 120, 255), width=lw(0.8))
    return im


def spiny_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + math.sin(t / 25 * 2.0 * math.pi) * 14, 30 + t * 7) for t in range(26)]
    tp, bt = nosed(spine, [9, 10, 10, 9, 8, 6, 3], 0.24)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, EE), 1.0)
    flecks(out, body, rnd, ((cx - 30, 20), (cx + 30, 210)), 70, [EEL, (150, 116, 76, 255)], (1.0, 2.4))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(4, 14, 1):
        x, y = spine[k]; d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=EEL, outline=OL)
    x, y = spine[0]
    d.line(sc([(x, y), (x, y - 12)]), fill=OL, width=lw(4.6)); d.line(sc([(x, y), (x, y - 12)]), fill=EE, width=lw(3))
    for s in (-1, 1):
        d.ellipse(sc([(x + s * 9 - 7, y + 10), (x + s * 9 + 7, y + 24)]), fill=EAR, outline=OL)
        eye(d, x + s * 5, y + 4, 3.4, iris=(20, 14, 10, 255))
    return im


save_all('Fish_Pit_TankJelly', owl_side(random.Random(5831)), owl_top(random.Random(5831)))
save_all('Fish_Pit_CurtainJelly', betta_side(random.Random(5832)), betta_top(random.Random(5832)))
save_all('Fish_Pit_GlassSquid', springer_side(random.Random(5833)), springer_top(random.Random(5833)))
save_all('Fish_Pit_Escapologist', spiny_side(random.Random(5834)), spiny_top(random.Random(5834)))
