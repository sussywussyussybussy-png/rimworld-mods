# The stratum's new life, LXXVIII (14 Dec): the ringmaster lionfish, the tea trolley crab, the midnight swimmer and the
# till crab (PitStratumLifeLXXVIII.cs).
#   RingmasterLionfish  a lionfish striped red and white, a gold band round the head like a top hat's, its long
#                       pectoral and dorsal spines fanned behind it like a whip's lash, striped too
#   TeaTrolleyCrab      a crab with a round brass shell like a tea urn, a knob on the lid, a spout at the front, steam at
#                       the vent, holding a thick white cup in its claw
#   MidnightSwimmer     a slim dolphinfish: the high blunt brow, the long dorsal down the whole back dotted red and white
#                       like a lane rope's floats, silver flanks, a back blue as the pool's tiles, a deep forked tail
#   TillCrab            a box crab with a squared brass shell like a cash register, rows of round keys on top and a
#                       little flag, its claws folded flat in front like the drawer
#   python art_stratumlife78.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops
q = open(os.path.join(here, 'art_redraw595.py')).read()
exec(q[q.index('def box_of('):q.index('# ---------------- the fangtooth')])


def stripes(out, body, x0, x1, step, w, col, slant=0.25, y0=0, y1=224):
    g = new(); gd = ImageDraw.Draw(g)
    x = x0
    while x < x1:
        gd.polygon(sc([(x, y0), (x + w, y0), (x + w + (y1 - y0) * slant, y1), (x + (y1 - y0) * slant, y1)]), fill=col)
        x += step
    out.alpha_composite(clip_to(g, body))


def spine_ray(d, x0, y0, x1, y1, w=1.6, bands=5):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=lw(w + 0.8))
    for k in range(bands):
        t0, t1 = k / float(bands), (k + 1) / float(bands)
        d.line(sc([(x0 + (x1 - x0) * t0, y0 + (y1 - y0) * t0), (x0 + (x1 - x0) * t1, y0 + (y1 - y0) * t1)]),
               fill=(200, 50, 40, 255) if k % 2 == 0 else (246, 236, 226, 255), width=lw(w))


# ---------------- the ringmaster lionfish
LRED, LWHT, GOLD = (196, 48, 40, 255), (246, 236, 226, 255), (226, 186, 70, 255)


def lion_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = [(170 - t * 5.6, 112) for t in range(21)]
    top, bot, body = body_of(spine, [40, 50, 52, 48, 40, 30, 22, 14, 10], 0.14)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 14, 20, (240, 220, 210, 200), LRED, 9)
    # the dorsal spines, long, striped, raked back like a whip's lash; a membrane between their roots
    fin(im, [at(top, 150), (120, at(top, 120)[1] - 14), at(top, 90)], (230, 200, 190, 160))
    d = ImageDraw.Draw(im)
    for k in range(11):
        x = 152 - k * 6
        bx, by = at(top, x)
        spine_ray(d, bx, by, bx - 20 - k * 2, by - 42 + k * 1.6, 1.4)
    # the pectoral fan behind the body: long striped rays with a pale web
    fin(im, [(148, 118), (90, 170), (110, 182), (156, 132)], (240, 220, 210, 150))
    d = ImageDraw.Draw(im)
    for k in range(9):
        spine_ray(d, 150, 122, 86 + k * 6, 172 + k * 1.4, 1.3, 6)
    out = outlined(layer_poly(body, LWHT), 1.0)
    stripes(out, body, 40, 190, 11, 5, LRED, 0.15)
    soft(out, body, [(box_of(top, 8), (120, 30, 30, 120))], 5)
    im.alpha_composite(out); out = im
    d = ImageDraw.Draw(out)
    hx, hy = spine[0]
    # the gold head band like a top hat's, the eye, the little feathery tentacles over the eye
    d.line(sc(spline([(156, at(top, 156)[1] + 2), (158, 112), (156, at(bot, 156)[1] - 2)])), fill=OL, width=lw(4.2))
    d.line(sc(spline([(156, at(top, 156)[1] + 2), (158, 112), (156, at(bot, 156)[1] - 2)])), fill=GOLD, width=lw(2.8))
    eye(d, 166, 104, 3.6, iris=(160, 30, 30, 255))
    d.line(sc([(166, 99), (170, 90), (174, 92)]), fill=LRED, width=lw(1.2))
    d.line(sc([(hx - 2, hy + 4), (hx + 2, hy + 6)]), fill=OL, width=lw(1.0))
    return out


def lion_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 40 + t * 6.6) for t in range(21)]
    top, bot, body = body_of(spine, [26, 32, 34, 30, 26, 20, 14, 10, 8], 0.14)
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 2, ty - 2), (tx - 14, ty + 16), (tx, ty + 10), (tx + 14, ty + 16), (tx + 2, ty - 2)]), fill=(240, 220, 210, 220), outline=OL)
    for s in (-1, 1):
        fin(im, [(cx + s * 14, 70), (cx + s * 84, 120), (cx + s * 70, 150), (cx + s * 12, 96)], (240, 220, 210, 150))
        d = ImageDraw.Draw(im)
        for k in range(9):
            spine_ray(d, cx + s * 12, 76 + k, cx + s * (86 - k * 3), 112 + k * 5, 1.3, 6)
    out = outlined(layer_poly(body, LWHT), 1.0)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(14):
        y = 50 + k * 10
        gd.rectangle(sc([(0, y), (224, y + 4.4)]), fill=LRED)
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out); out = im
    d = ImageDraw.Draw(out)
    for k in range(8):   # the dorsal spines from above, a raked row down the back
        y = 60 + k * 8
        spine_ray(d, cx, y, cx + (6 if k % 2 else -6), y + 22, 1.2, 4)
    d.line(sc([(cx - 15, 52), (cx + 15, 52)]), fill=OL, width=lw(4.2))
    d.line(sc([(cx - 15, 52), (cx + 15, 52)]), fill=GOLD, width=lw(2.8))
    for s in (-1, 1): eye(d, cx + s * 10, 44, 2.6, iris=(160, 30, 30, 255))
    return out


# ---------------- the tea trolley crab
BR, BRD, BRL = (206, 160, 70, 255), (140, 100, 36, 255), (246, 214, 130, 255)
CRAB, CRABD = (176, 92, 60, 255), (110, 52, 34, 255)


def crab_leg(d, pts, w=4.2, col=CRAB):
    d.line(sc(pts), fill=OL, width=lw(w + 1.2))
    d.line(sc(pts), fill=col, width=lw(w))
    for x, y in pts[1:-1]:
        d.ellipse(sc([(x - w * 0.5, y - w * 0.5), (x + w * 0.5, y + w * 0.5)]), fill=CRABD)


STEAM = []


def steam(im, x, y):
    STEAM.append((x, y))           # drawn after the outline (steam_layer), or the outline turns it dark


def steam_layer():
    out = new()
    for x, y in STEAM: _steam(out, x, y)
    del STEAM[:]
    return out


def _steam(im, x, y):
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(3):
        pts = [(x + math.sin(t * 0.5 + k) * 4 + k * 3, y - t * 3) for t in range(12)]
        gd.line(sc(pts), fill=(250, 250, 250, 150), width=lw(2.4))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.2 * S)))


def trolley_side():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 106, 112
    for k in range(4):
        bx = cx - 26 + k * 16
        crab_leg(d, [(bx, cy + 22), (bx + (k - 1.5) * 8, cy + 40), (bx + (k - 1.5) * 14, cy + 60)])
    # the urn: a round brass body, a shoulder, the lid and its knob, the spout at the front, a tap
    d.ellipse(sc([(cx - 44, cy - 34), (cx + 44, cy + 34)]), fill=BR, outline=OL, width=lw(1.2))
    d.ellipse(sc([(cx - 38, cy - 28), (cx + 20, cy + 20)]), fill=BRL)
    d.ellipse(sc([(cx - 30, cy - 46), (cx + 30, cy - 26)]), fill=BRD, outline=OL)
    d.ellipse(sc([(cx - 24, cy - 50), (cx + 24, cy - 34)]), fill=BR, outline=OL)
    d.ellipse(sc([(cx - 6, cy - 60), (cx + 6, cy - 46)]), fill=BRD, outline=OL)
    d.polygon(sc([(cx + 40, cy - 6), (cx + 62, cy - 18), (cx + 66, cy - 14), (cx + 44, cy + 4)]), fill=BR, outline=OL)
    for k in range(3): d.arc(sc([(cx - 40, cy - 30 + k * 18), (cx + 40, cy - 10 + k * 18)]), 20, 160, fill=BRD, width=lw(0.8))
    steam(im, cx + 64, cy - 22)
    steam(im, cx, cy - 60)
    d = ImageDraw.Draw(im)
    # eyes on stalks over the lid's rim, and the claw out front holding a thick white station cup
    for x in (cx + 18, cx + 28):
        d.line(sc([(x, cy - 26), (x + 2, cy - 40)]), fill=CRAB, width=lw(2.4))
        eye(d, x + 2, cy - 42, 3.0, iris=(30, 24, 20, 255))
    crab_leg(d, [(cx + 34, cy + 14), (cx + 54, cy + 22), (cx + 70, cy + 14)], 5.0)
    d.polygon(sc(blob(cx + 76, cy + 10, 10, 6, 20)), fill=CRAB, outline=OL)
    d.polygon(sc([(cx + 70, cy - 8), (cx + 88, cy - 8), (cx + 86, cy + 8), (cx + 72, cy + 8)]), fill=(246, 244, 236, 255), outline=OL)
    d.arc(sc([(cx + 84, cy - 4), (cx + 94, cy + 6)]), 270, 90, fill=OL, width=lw(1.6))
    d.ellipse(sc([(cx + 71, cy - 11), (cx + 87, cy - 5)]), fill=(150, 90, 40, 255), outline=OL)
    steam(im, cx + 78, cy - 12)
    return im


def trolley_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    for s in (-1, 1):
        for k in range(4):
            y = cy - 16 + k * 14
            crab_leg(d, [(cx + s * 36, y), (cx + s * 62, y + (k - 1.5) * 6), (cx + s * 80, y + (k - 1.5) * 14)])
    for s in (-1, 1):
        crab_leg(d, [(cx + s * 22, cy - 40), (cx + s * 30, cy - 62), (cx + s * 16, cy - 78)], 5.0)
    d.polygon(sc(blob(cx + 14, cy - 82, 8, 6, 20)), fill=CRAB, outline=OL)
    d.ellipse(sc([(cx - 22, cy - 98), (cx - 4, cy - 80)]), fill=(246, 244, 236, 255), outline=OL)
    d.ellipse(sc([(cx - 19, cy - 95), (cx - 7, cy - 83)]), fill=(150, 90, 40, 255))
    d.polygon(sc([(cx - 8, cy - 40), (cx - 4, cy - 64), (cx + 4, cy - 64), (cx + 8, cy - 40)]), fill=BR, outline=OL)   # the spout
    d.ellipse(sc([(cx - 44, cy - 44), (cx + 44, cy + 44)]), fill=BR, outline=OL, width=lw(1.2))
    d.ellipse(sc([(cx - 30, cy - 30), (cx + 30, cy + 30)]), fill=BRD, outline=OL)
    d.ellipse(sc([(cx - 26, cy - 26), (cx + 26, cy + 26)]), fill=BR)
    d.ellipse(sc([(cx - 8, cy - 8), (cx + 8, cy + 8)]), fill=BRD, outline=OL)
    d.arc(sc([(cx - 40, cy - 40), (cx + 10, cy + 10)]), 190, 260, fill=BRL, width=lw(2.4))
    for s in (-1, 1):
        eye(d, cx + s * 10, cy - 46, 2.6, iris=(30, 24, 20, 255))
    steam(im, cx, cy - 8)
    return im


# ---------------- the midnight swimmer
SIL, SILD, TILE = (210, 220, 228, 255), (140, 156, 170, 255), (70, 160, 210, 255)


def swim_side():
    rnd = random.Random(5781)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 7.2, 112 + 4 * math.sin(t / 20.0 * math.pi)) for t in range(21)]
    top, bot, body = body_of(spine, [46, 50, 46, 40, 34, 28, 20, 12, 8], 0.04)
    tx, ty = spine[-1]
    d.polygon(sc([(tx + 4, ty - 3), (tx - 24, ty - 30), (tx - 12, ty), (tx - 24, ty + 30), (tx + 4, ty + 3)]), fill=TILE, outline=OL)
    # the long dorsal the length of the back, dotted like a lane rope's floats
    pts = [at(top, x) for x in range(176, 56, -4)]
    up = [(x, y - 14 + (176 - x) * 0.04) for x, y in pts]
    fin(im, pts + up[::-1], TILE[:3] + (230,))
    d = ImageDraw.Draw(im)
    for i, (x, y) in enumerate(up[::2]):
        d.ellipse(sc([(x - 2.2, y + 3), (x + 2.2, y + 7.4)]), fill=(220, 50, 50, 255) if i % 2 == 0 else (250, 250, 250, 255), outline=OL)
    pts = [at(bot, x) for x in range(120, 60, -4)]
    fin(im, pts + [(x, y + 8) for x, y in pts][::-1], TILE[:3] + (200,))
    out = outlined(layer_poly(body, SIL), 1.0)
    soft(out, body, [(box_of(top, 10), TILE[:3] + (230,)), ([(80, 110), (180, 130)], (255, 255, 255, 160))], 6)
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(50):   # the tile-blue back flecked, like the pool's tiles
        x = rnd.uniform(60, 180); y = at(top, x)[1] + rnd.uniform(2, 12)
        gd.rectangle(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(150, 210, 240, 200))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out); out = im
    d = ImageDraw.Draw(out)
    fin(out, [(160, 120), (140, 134), (158, 128)], (180, 210, 230, 220))
    d = ImageDraw.Draw(out)
    eye(d, 176, 110, 3.4, iris=(30, 40, 60, 255))
    d.line(sc([(184, 118), (190, 118)]), fill=OL, width=lw(1.0))
    return out


def swim_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 30 + t * 7.6) for t in range(21)]
    top, bot, body = body_of(spine, [26, 28, 26, 22, 18, 14, 10, 7, 5], 0.04)
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 3, ty - 2), (tx - 24, ty + 26), (tx, ty + 14), (tx + 24, ty + 26), (tx + 3, ty - 2)]), fill=TILE, outline=OL)
    for s in (-1, 1): fin(im, [(cx + s * 10, 66), (cx + s * 30, 86), (cx + s * 10, 78)], (180, 210, 230, 220))
    out = outlined(layer_poly(body, TILE), 1.0)
    soft(out, body, [([(cx - 4, 30), (cx + 4, 190)], (40, 100, 160, 200))], 4)
    im.alpha_composite(out); out = im
    d = ImageDraw.Draw(out)
    for k in range(16):
        y = 40 + k * 9
        d.ellipse(sc([(cx - 2, y), (cx + 2, y + 4)]), fill=(220, 50, 50, 255) if k % 2 == 0 else (250, 250, 250, 255), outline=OL)
    for s in (-1, 1): eye(d, cx + s * 9, 38, 2.4, iris=(30, 40, 60, 255))
    return out


# ---------------- the till crab
def keys(d, x0, y0, cols, rows, gap):
    for r in range(rows):
        for c in range(cols):
            x, y = x0 + c * gap, y0 + r * gap * 0.8
            d.ellipse(sc([(x - 3, y - 2.4), (x + 3, y + 2.4)]), fill=(240, 236, 220, 255), outline=OL)
            d.text(sc([(x - 1.6, y - 3.4)])[0], str((r * cols + c) % 10), fill=(60, 50, 40, 255))


def till_side():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 110, 118
    for k in range(4):
        bx = cx - 30 + k * 18
        crab_leg(d, [(bx, cy + 24), (bx + (k - 1.5) * 8, cy + 42), (bx + (k - 1.5) * 14, cy + 60)])
    # the box shell: a cash register from the side, the keyboard sloped, the flag-sign up top
    d.polygon(sc([(cx - 44, cy + 26), (cx - 44, cy - 20), (cx - 10, cy - 30), (cx + 40, cy - 2), (cx + 44, cy + 26)]), fill=BR, outline=OL)
    d.polygon(sc([(cx - 10, cy - 30), (cx + 40, cy - 2), (cx + 36, cy + 4), (cx - 12, cy - 22)]), fill=BRD, outline=OL)
    for k in range(4):
        x = cx - 4 + k * 11
        d.ellipse(sc([(x - 3, cy - 26 + k * 6), (x + 3, cy - 21 + k * 6)]), fill=(240, 236, 220, 255), outline=OL)
    d.rectangle(sc([(cx - 34, cy - 54), (cx - 12, cy - 38)]), fill=(250, 246, 230, 255), outline=OL)
    d.text(sc([(cx - 30, cy - 52)])[0], "1/6", fill=(40, 30, 20, 255))
    d.line(sc([(cx - 23, cy - 38), (cx - 23, cy - 26)]), fill=BRD, width=lw(2.0))
    for k in range(3):   # embossed scrollwork
        d.arc(sc([(cx - 40 + k * 22, cy - 4), (cx - 22 + k * 22, cy + 16)]), 180, 360, fill=BRL, width=lw(1.0))
    # the drawer: its claws folded flat across the front
    d.rectangle(sc([(cx - 36, cy + 14), (cx + 46, cy + 26)]), fill=CRAB, outline=OL)
    d.line(sc([(cx + 4, cy + 14), (cx + 4, cy + 26)]), fill=CRABD, width=lw(1.0))
    d.ellipse(sc([(cx + 40, cy + 16), (cx + 50, cy + 24)]), fill=BRL, outline=OL)
    for x in (cx + 30, cx + 38):
        d.line(sc([(x, cy - 6), (x + 2, cy - 18)]), fill=CRAB, width=lw(2.4))
        eye(d, x + 2, cy - 20, 3.0, iris=(30, 24, 20, 255))
    return im


def till_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 116
    for s in (-1, 1):
        for k in range(4):
            y = cy - 16 + k * 14
            crab_leg(d, [(cx + s * 40, y), (cx + s * 64, y + (k - 1.5) * 6), (cx + s * 82, y + (k - 1.5) * 14)])
    d.rounded_rectangle(sc([(cx - 42, cy - 46), (cx + 42, cy + 46)]), radius=8 * S, fill=BR, outline=OL, width=lw(1.2))
    d.rectangle(sc([(cx - 34, cy - 14), (cx + 34, cy + 38)]), fill=BRD, outline=OL)
    keys(d, cx - 26, cy - 6, 6, 5, 10.4)
    d.rectangle(sc([(cx - 16, cy - 40), (cx + 16, cy - 22)]), fill=(250, 246, 230, 255), outline=OL)
    d.text(sc([(cx - 10, cy - 38)])[0], "1/6", fill=(40, 30, 20, 255))
    d.rectangle(sc([(cx - 40, cy - 60), (cx + 40, cy - 48)]), fill=CRAB, outline=OL)    # the claws folded across the front, like the drawer
    d.line(sc([(cx, cy - 60), (cx, cy - 48)]), fill=CRABD, width=lw(1.0))
    for s in (-1, 1): eye(d, cx + s * 14, cy - 64, 2.6, iris=(30, 24, 20, 255))
    return im


save_all('Fish_Pit_RingmasterLionfish', outlined(lion_side(), 0.6), outlined(lion_top(), 0.6))
te = outlined(trolley_side(), 0.6); te.alpha_composite(steam_layer())
tn = outlined(trolley_top(), 0.6); tn.alpha_composite(steam_layer())
save_all('Fish_Pit_TeaTrolleyCrab', te, tn)
save_all('Fish_Pit_MidnightSwimmer', outlined(swim_side(), 0.6), outlined(swim_top(), 0.6))
save_all('Fish_Pit_TillCrab', outlined(till_side(), 0.6), outlined(till_top(), 0.6))
