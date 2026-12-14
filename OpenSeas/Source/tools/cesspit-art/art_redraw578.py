# Redraw 578: three drowned-place creatures that were small plain land animals, drawn tiny in the corner of the frame.
#  - The swarm budgerigar of the drowned apiary: was a little green bird. Now a budgerigar flying fish: a plump green
#    body barred black and yellow like a bee, a yellow face with the black throat spots and a blue cere over a hooked
#    beak, its wings two long rayed flying-fish pectorals, a forked tail fin, gill slits behind the eye.
#  - The bung nuthatch of the drowned brewery: was a grey bird. Now a nuthatch eel: a long blue-grey eel body with a
#    peach belly, the nuthatch's black mask through the eye and its chisel beak, a white throat, a long low dorsal fin
#    running into a pointed tail fin, small peach pectoral fins, and a dab of the mud it plasters round its bung hole.
#  - The basket pika of the drowned pigeon loft: was a brown lump. Now a pika boxfish: a round box of a body whose
#    plates are woven like wicker, a pika's round face with round ears and whiskers, four little fan fins that scull it
#    along, a tiny tail fin, and a few grains of corn caught in the weave.
#   python art_redraw578.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

# ---------------- the swarm budgerigar
BG, BGD, BGL = (92, 186, 72, 255), (40, 104, 40, 255), (168, 226, 110, 255)
BY, BYD = (246, 220, 72, 255), (176, 140, 30, 255)
BB = (24, 26, 24, 255)
CERE = (92, 130, 210, 255)


def bars(out, body, x0, x1, y0, y1, step, col, w=1.4, curve=3.0):
    b = new(); bd = ImageDraw.Draw(b)
    x = x0
    while x < x1:
        bd.line(sc(spline([(x, y0), (x - curve, (y0 + y1) / 2), (x, y1)], 6)), fill=col, width=lw(w))
        x += step
    out.alpha_composite(clip_to(b, body))


def budgie_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    wing(d, (130, 108), (118, 112), (62, 58), BGD, BG)                                           # the far wing-fin
    spine = [(176 - t * 4.0, 116 + (t / 25) ** 2 * 3) for t in range(26)]
    top, bot, body = body_of(spine, [30, 40, 42, 38, 30, 20, 11, 6], 0.2)
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 20, 30, (60, 120, 170, 255), (30, 70, 110, 255), 9)                 # a blue forked tail fin
    out = outlined(layer_poly(body, BG), 1.0)
    # the yellow face and crown, then black and yellow bars down the back like a bee
    soft(out, body, [([(150, 90), (200, 130)], BY[:3] + (255,)), ([(60, 124), (170, 140)], BGL[:3] + (160,))], 4)
    bars(out, body, 84, 150, 92, 112, 7, BB, 1.6)
    bars(out, body, 87, 150, 92, 108, 7, BY, 0.8)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the hooked beak and the blue cere over it, at the tip of the head
    hx, hy = max(top + bot, key=lambda q: q[0])
    d.polygon(sc([(hx - 4, hy - 5), (hx + 7, hy - 3), (hx + 9, hy + 3), (hx + 3, hy + 9), (hx - 2, hy + 4)]), fill=(226, 200, 120, 255), outline=OL)
    d.line(sc([(hx + 1, hy + 1), (hx + 7, hy + 2)]), fill=(150, 120, 60, 255), width=lw(0.6))
    d.ellipse(sc([(hx - 7, hy - 9), (hx + 1, hy - 3)]), fill=CERE, outline=OL, width=lw(0.6))
    eye(d, hx - 14, hy - 5, 3.0, iris=(14, 12, 10, 255))
    for k in range(3): d.ellipse(sc([(hx - 18 + k * 4, hy + 8), (hx - 15 + k * 4, hy + 11)]), fill=BB)   # the throat spots
    d.ellipse(sc([(hx - 10, hy + 1), (hx - 4, hy + 7)]), fill=(110, 80, 200, 255))                     # the cheek patch
    for k in range(3): d.line(sc(spline([(166 - k * 4, 106), (164 - k * 4, 116), (166 - k * 4, 126)], 6)), fill=BYD, width=lw(1.0))   # gills
    fan(d, 136, 134, 70, 120, 12, BG, BGD, 6)                                                    # pelvic
    d.polygon(sc([(124, 96), (116, 84), (100, 86), (98, 98)]), fill=BG, outline=OL)               # a little dorsal
    for k in range(3): d.line(sc([(118 - k * 7, 97), (114 - k * 6, 88)]), fill=BB, width=lw(0.8))
    wing(d, (146, 116), (128, 122), (52, 96), BG, BGD)                                           # the near wing-fin
    return im


def budgie_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        pts = [(cx + s * 8, 86), (cx + s * 92, 116), (cx + s * 88, 124), (cx + s * 10, 108)]
        d.polygon(sc(spline(pts + [pts[0]], 10)), fill=BG, outline=OL)
        for k in range(8): d.line(sc([(cx + s * 9, 94), (cx + s * (30 + k * 8), 106 + k * 1.6)]), fill=BGD, width=lw(0.6))
        for k in range(3): d.line(sc([(cx + s * (26 + k * 18), 96 + k * 5), (cx + s * (34 + k * 18), 104 + k * 5)]), fill=BB, width=lw(1.0))
    d.polygon(sc([(cx - 3, 156), (cx - 22, 200), (cx, 182), (cx + 22, 200), (cx + 3, 156)]), fill=(60, 120, 170, 255), outline=OL)
    spine = [(cx, 44 + t * 4.6) for t in range(26)]
    top, bot = nosed(spine, [16, 22, 22, 18, 12, 7, 4], 0.2)
    body = poly(top, bot)
    out = outlined(layer_poly(body, BG), 1.0)
    soft(out, body, [([(cx - 16, 36), (cx + 16, 70)], BY[:3] + (255,))], 4)
    b = new(); bd = ImageDraw.Draw(b)
    for k in range(9): bd.line(sc(spline([(cx - 20, 74 + k * 7), (cx, 70 + k * 7), (cx + 20, 74 + k * 7)], 6)), fill=BB, width=lw(1.4))
    out.alpha_composite(clip_to(b, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 4, 42), (cx, 32), (cx + 4, 42)]), fill=(226, 200, 120, 255), outline=OL)
    d.ellipse(sc([(cx - 4, 40), (cx + 4, 46)]), fill=CERE, outline=OL, width=lw(0.6))
    for s in (-1, 1): eye(d, cx + s * 9, 52, 2.8, iris=(14, 12, 10, 255))
    return im


# ---------------- the bung nuthatch eel
NH, NHD, NHL = (110, 128, 150, 255), (64, 76, 96, 255), (160, 176, 196, 255)
PEACH, PEACHD = (226, 164, 120, 255), (170, 110, 74, 255)
MUD = (110, 84, 56, 255)


def nuthatch_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(196 - t * 7.0, 118 + math.sin(t / 25 * 2.2 * math.pi) * 8) for t in range(26)]
    top, bot, body = body_of(spine, [36, 40, 38, 35, 32, 29, 25, 21, 16, 11, 6, 2], 0.18)
    # the long low dorsal fin, neck to tail, running into the pointed tail fin
    dorsal, base = [], []
    for i in range(5, 26):
        x, y = at(top, spine[i][0])
        h = 4 + 5 * math.sin((i - 5) / 20.0 * math.pi * 0.9)
        base.append((x, y + 3)); dorsal.append((x - 2, y - h))
    l = new(); ld = ImageDraw.Draw(l)
    tx, ty = spine[-1]
    ld.polygon(sc(base + [(tx - 16, ty)] + dorsal[::-1]), fill=(90, 104, 128, 230))
    for (bx, by), (x, y) in zip(base[::2], dorsal[::2]): ld.line(sc([(bx, by), (x, y)]), fill=NHD, width=lw(0.7))
    # the anal fin under the back half, peach
    an, ab = [], []
    for i in range(12, 26):
        x, y = at(bot, spine[i][0])
        h = 3 + 3 * math.sin((i - 12) / 13.0 * math.pi)
        ab.append((x, y - 3)); an.append((x - 2, y + h))
    ld.polygon(sc(ab + [(tx - 16, ty)] + an[::-1]), fill=(200, 140, 100, 220))
    im.alpha_composite(outlined(l, 0.8))
    out = outlined(layer_poly(body, NH), 1.0)
    # peach belly, a paler back sheen, faint scales
    soft(out, body, [([(20, 124), (190, 150)], PEACH[:3] + (230,)), ([(30, 96), (200, 112)], NHL[:3] + (120,)),
                     ([(170, 112), (212, 136)], (244, 240, 232, 230))], 5)
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for i in range(18):
        for j in range(3):
            x, y = 40 + i * 8 + (j % 2) * 4, 110 + j * 6 + math.sin(i / 25.0 * 2.2 * math.pi * 7 / 8) * 4
            sd.arc(sc([(x - 4, y - 3), (x + 4, y + 3)]), 270, 90, fill=NHD[:3] + (120,), width=lw(0.5))
    out.alpha_composite(clip_to(sc_, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the black mask through the eye, the chisel beak, mud on its tip
    hx, hy = max(top + bot, key=lambda q: q[0])
    d.polygon(sc(spline([(hx - 1, hy - 3), (hx - 16, hy - 7), (hx - 34, hy - 5), (hx - 46, hy - 1), (hx - 34, hy + 1), (hx - 16, hy + 1)], 12)), fill=(20, 20, 24, 255))
    eye(d, hx - 16, hy - 3, 3.4, iris=(10, 10, 12, 255))
    d.polygon(sc([(hx - 3, hy - 5), (hx + 22, hy), (hx - 3, hy + 5)]), fill=(56, 60, 70, 255), outline=OL)
    d.line(sc([(hx - 2, hy), (hx + 18, hy)]), fill=(120, 124, 134, 255), width=lw(0.6))
    d.polygon(sc([(hx + 8, hy - 2), (hx + 16, hy - 1), (hx + 16, hy + 2), (hx + 8, hy + 3)]), fill=MUD)
    for k in range(3): d.line(sc(spline([(hx - 32 - k * 4, hy + 2), (hx - 34 - k * 4, hy + 10), (hx - 32 - k * 4, hy + 18)], 6)), fill=NHD, width=lw(1.0))   # gills
    fan(d, hx - 44, hy + 14, 40, 110, 16, PEACH, PEACHD, 7)                                              # the near pectoral
    return im


def nuthatch_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + math.sin(t / 25 * 2 * math.pi) * 10, 24 + t * 7.0) for t in range(26)]
    for s in (-1, 1): fan(d, cx + s * 10, 58, (200 if s < 0 else -20) - 30, (200 if s < 0 else -20) + 30, 14, PEACH, PEACHD, 7)
    top, bot = nosed(spine, [12, 14, 13, 12, 11, 10, 8, 7, 5, 3, 1], 0.18)
    body = poly(top, bot)
    out = outlined(layer_poly(body, NH), 1.0)
    soft(out, body, [([(cx - 6, 30), (cx + 6, 200)], NHL[:3] + (140,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc(spline(spine[5:], 4)), fill=(90, 104, 128, 255), width=lw(2.0))                   # the dorsal fin edge-on
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 3, 26), (cx + s * 12, 34), (cx + s * 12, 44), (cx + s * 4, 40)]), fill=(20, 20, 24, 255))
        eye(d, cx + s * 8, 36, 2.4, iris=(10, 10, 12, 255))
    d.polygon(sc([(cx - 4, 26), (cx, 6), (cx + 4, 26)]), fill=(56, 60, 70, 255), outline=OL)
    d.ellipse(sc([(cx - 3, 4), (cx + 3, 10)]), fill=MUD, outline=OL, width=lw(0.6))
    return im


# ---------------- the basket pika boxfish
WK, WKD, WKL = (176, 128, 74, 255), (110, 74, 40, 255), (220, 180, 118, 255)
PK, PKD = (150, 112, 80, 255), (96, 66, 44, 255)
CORN = (240, 200, 80, 255)


def weave(out, body, box, rnd, step=8):
    """Wicker: rows of short over-and-under strands, alternating."""
    w = new(); wd = ImageDraw.Draw(w)
    x0, y0, x1, y1 = box
    row = 0
    y = y0
    while y < y1:
        x = x0 + (step / 2 if row % 2 else 0)
        while x < x1:
            wd.rounded_rectangle(sc([(x, y + 0.6), (x + step - 1.2, y + step * 0.62)]), radius=2 * S, fill=WKL, outline=WKD, width=lw(0.6))
            wd.line(sc([(x + 1.5, y + step * 0.22), (x + step - 3, y + step * 0.22)]), fill=(240, 210, 150, 255), width=lw(0.5))
            x += step
        y += step * 0.66
        row += 1
    # the uprights the weave goes round
    x = x0 + step * 0.5
    while x < x1:
        wd.line(sc([(x, y0), (x, y1)]), fill=WKD[:3] + (150,), width=lw(0.8))
        x += step * 2
    out.alpha_composite(clip_to(w, body))


def pika_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    fan(d, 92, 146, 100, 150, 16, WKD, WK, 6)                                                    # far fins
    fan(d, 142, 148, 80, 130, 16, WKD, WK, 6)
    body = [(56, 112), (60, 90), (80, 76), (130, 72), (164, 80), (178, 100), (178, 132), (162, 150), (110, 156), (70, 150), (56, 132)]
    body = spline(body + [body[0]], 8)
    tailfan(d, 58, 120, 10, 16, WK, WKD, 7)
    out = outlined(layer_poly(body, WK), 1.0)
    weave(out, body, (50, 70, 160, 158), rnd)
    soft(out, body, [([(60, 136), (170, 160)], (60, 40, 20, 120)), ([(80, 72), (160, 92)], (255, 236, 190, 80))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the pika's round furry face set in the front of the box, round ears, whiskers
    for (ex, ey) in ((168, 74), (186, 78)):
        d.ellipse(sc([(ex - 9, ey - 9), (ex + 9, ey + 8)]), fill=PK, outline=OL, width=lw(0.9))
        d.ellipse(sc([(ex - 5, ey - 5), (ex + 5, ey + 4)]), fill=(210, 160, 140, 255))
        d.arc(sc([(ex - 9, ey - 9), (ex + 9, ey + 8)]), 200, 340, fill=(240, 236, 226, 255), width=lw(0.8))
    face = spline([(168, 86), (190, 84), (206, 98), (208, 116), (196, 130), (172, 132), (162, 116), (162, 96), (168, 86)], 8)
    d.polygon(sc(face), fill=PK, outline=OL)
    f = new(); fd = ImageDraw.Draw(f)
    for _ in range(140):
        x, y = rnd.uniform(162, 208), rnd.uniform(84, 132)
        fd.line(sc([(x, y), (x - rnd.uniform(0.8, 2.2), y + rnd.uniform(-0.8, 0.8))]), fill=rnd.choice([PKD, (186, 146, 108, 255)]), width=lw(0.7))
    im.alpha_composite(clip_to(f, face))
    d = ImageDraw.Draw(im)
    eye(d, 190, 102, 3.4, iris=(14, 10, 8, 255))
    d.ellipse(sc([(203, 112), (209, 117)]), fill=(60, 30, 30, 255), outline=OL, width=lw(0.5))
    d.line(sc(spline([(204, 118), (203, 123), (198, 125)], 5)), fill=(40, 24, 20, 255), width=lw(0.9))
    for k in range(4): d.line(sc([(204, 117 + k * 1.2), (222, 110 + k * 4)]), fill=(240, 232, 220, 210), width=lw(0.4))
    for k in range(3): d.line(sc(spline([(170 - k * 3, 104), (168 - k * 3, 114), (170 - k * 3, 124)], 6)), fill=PKD, width=lw(1.0))   # gills
    # grains of corn caught in the weave
    for (x, y) in ((96, 100), (120, 124), (140, 96), (84, 130)):
        d.ellipse(sc([(x - 2.2, y - 1.6), (x + 2.2, y + 1.6)]), fill=CORN, outline=OL, width=lw(0.5))
    fan(d, 98, 150, 90, 140, 17, WK, WKD, 6)                                                    # near fins, sculling
    fan(d, 150, 152, 60, 110, 17, WK, WKD, 6)
    fan(d, 150, 110, 140, 200, 16, WK, WKD, 6)                                                  # pectoral
    return im


def pika_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for (y, a) in ((86, 0), (146, 0)):
        for s in (-1, 1): fan(d, cx + s * 40, y, (180 if s < 0 else 0) - 30, (180 if s < 0 else 0) + 30, 16, WK, WKD, 6)
    d.polygon(sc([(cx - 3, 172), (cx - 14, 196), (cx, 188), (cx + 14, 196), (cx + 3, 172)]), fill=WK, outline=OL)
    body = spline([(cx - 30, 70), (cx, 62), (cx + 30, 70), (cx + 42, 110), (cx + 36, 160), (cx, 176), (cx - 36, 160), (cx - 42, 110), (cx - 30, 70)], 8)
    out = outlined(layer_poly(body, WK), 1.0)
    weave(out, body, (cx - 46, 60, cx + 46, 180), rnd)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    face = spline([(cx - 20, 72), (cx, 40), (cx + 20, 72), (cx, 80), (cx - 20, 72)], 8)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 20 - 9, 46), (cx + s * 20 + 9, 64)]), fill=PK, outline=OL, width=lw(0.9))
        d.ellipse(sc([(cx + s * 20 - 5, 50), (cx + s * 20 + 5, 60)]), fill=(210, 160, 140, 255))
    d.polygon(sc(face), fill=PK, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 9, 58, 2.6, iris=(14, 10, 8, 255))
    d.ellipse(sc([(cx - 3, 40), (cx + 3, 45)]), fill=(60, 30, 30, 255), outline=OL, width=lw(0.5))
    for (x, y) in ((cx - 16, 110), (cx + 12, 132), (cx + 20, 96)):
        d.ellipse(sc([(x - 2.2, y - 1.6), (x + 2.2, y + 1.6)]), fill=CORN, outline=OL, width=lw(0.5))
    return im


save_all('Fish_Pit_SwarmCuttle', budgie_side(random.Random(5781)), budgie_top(random.Random(5781)))
save_all('Fish_Pit_BungEel', nuthatch_side(random.Random(5782)), nuthatch_top(random.Random(5782)))
save_all('Fish_Pit_BasketCuttle', pika_side(random.Random(5783)), pika_top(random.Random(5783)))
