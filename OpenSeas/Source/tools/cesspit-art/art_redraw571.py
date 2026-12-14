# Redraw 571: three drowned-place creatures still drawn as plain land animals. The party-line serval of the drowned
# telephone exchange (now a long, slender, gold catfish-cat spotted and barred black like a page of a directory: its
# great ears two tall rounded fins on its head, whiskers grown into barbels, its long legs four long-rayed fins, a
# ringed tail running into a tail fin), the ball dung beetle of the drowned bowling alley (a glossy black-green beetle
# with the ridge of a dorsal fin down its wing cases, a forked tail fin out from under them, gill slits at the neck and
# paddle-flattened legs, still pushing its ball) and the wish puffin of the wishing floor (a round puffin-fish: its
# wings the flipper fins puffins swim with, a forked fish's tail, orange webbed feet become orange pelvic fins, a
# scaled white belly and gill slits, its striped beak full of coins).
#   python art_redraw571.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')).read()
exec(src[src.index("import sys"):src.index("BLK, WHT, GRY =")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

# ---------------- the party-line serval
SV, SVD, SVL = (222, 176, 92, 255), (150, 104, 48, 255), (246, 226, 180, 255)
SPOT = (30, 24, 20, 255)


def serval_side(rnd):
    spine = [(186 - t * 5.4, 124) for t in range(26)]
    ws = [40, 52, 50, 44, 34, 22, 12, 8]
    top, bot, body = body_of(spine, ws, 0.12)
    im = new(); d = ImageDraw.Draw(im)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 18, 26, SVD, SVL, 9)
    for k in range(4):                                                         # rings round the tail fin
        x = tx - 4 - k * 6
        d.line(sc([(x, ty - 12 + k * 1.5), (x, ty + 12 - k * 1.5)]), fill=SPOT, width=lw(1.6))
    # far long-legs: long-rayed fins down to the floor
    for (x, a) in ((150, 100), (96, 104)):
        fan(d, x, 136, a - 26, a + 14, 30, SVD, SVL, 6)
    out = outlined(layer_poly(body, SV), 1.0)
    sp = new(); spd = ImageDraw.Draw(sp)
    for _ in range(46):                                                        # spots, and bars along the back
        x, y = rnd.uniform(60, 180), rnd.uniform(102, 146)
        r = rnd.uniform(1.6, 3.0)
        spd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=SPOT)
    for k in range(5):
        x = 130 + k * 9
        spd.line(sc([(x, 104), (x + 2, 116)]), fill=SPOT, width=lw(2.4))
    out.alpha_composite(clip_to(sp, body))
    soft(out, body, [([(50, 128), (190, 150)], (255, 248, 230, 140)), ([(50, 96), (190, 112)], (120, 80, 30, 90))])
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the great ears: two tall rounded fins on the head, rayed, dark on the back with a white spot
    for (x, h, c) in ((164, 40, SVD), (174, 44, SV)):
        pts = spline([(x - 8, 106), (x - 10, 110 - h * 0.6), (x - 4, 110 - h), (x + 6, 110 - h * 0.9), (x + 8, 110 - h * 0.4), (x + 6, 112)], 10)
        d.polygon(sc(pts), fill=c, outline=OL)
        for k in range(4): d.line(sc([(x, 112), (x - 6 + k * 4, 112 - h * 0.85)]), fill=SVL, width=lw(0.6))
        d.ellipse(sc([(x - 3, 110 - h * 0.6), (x + 3, 110 - h * 0.45)]), fill=(250, 250, 244, 255))
    # the cat's face: a short muzzle, the eye, barbels for whiskers, gill slits
    d.ellipse(sc([(184, 120), (200, 134)]), fill=SVL, outline=OL)
    d.polygon(sc([(196, 122), (201, 124), (197, 127)]), fill=(60, 40, 40, 255))
    eye(d, 178, 116, 3.4, iris=(170, 150, 40, 255))
    d.line(sc([(176, 110), (170, 122)]), fill=SPOT, width=lw(1.0))
    for k in range(3):
        d.line(sc(spline([(196, 130), (210 + k * 4, 134 + k * 3), (222 + k * 2, 132 + k * 5)], 6)), fill=OL, width=lw(1.4))
        d.line(sc(spline([(196, 130), (210 + k * 4, 134 + k * 3), (222 + k * 2, 132 + k * 5)], 6)), fill=SVL, width=lw(0.6))
    for k in range(3): d.line(sc(spline([(166 - k * 4, 118), (164 - k * 4, 126), (166 - k * 4, 134)], 6)), fill=SVD, width=lw(1.0))
    # near long-legs
    for (x, a) in ((156, 96), (104, 100)):
        fan(d, x, 140, a - 24, a + 16, 32, SV, SVD, 5)
        for k in range(3): d.arc(sc([(x - 12 - k * 7, 128 - k * 7), (x + 12 + k * 7, 152 + k * 7)]), a - 20, a + 12, fill=SPOT, width=lw(1.2))
    return im


def serval_top(rnd):
    cx = 112
    spine = [(cx, 30 + t * 6.8) for t in range(26)]
    ws = [18, 24, 22, 20, 16, 10, 6, 4]
    top, bot = nosed(spine, ws, 0.14)
    body = poly(top, bot)
    im = new(); d = ImageDraw.Draw(im)
    tl = spine[-1]
    d.polygon(sc([(cx - 3, tl[1] - 10), (cx - 18, tl[1] + 18), (cx, tl[1] + 12), (cx + 18, tl[1] + 18), (cx + 3, tl[1] - 10)]), fill=SVD, outline=OL)
    for s in (-1, 1):
        for y in (70, 140):
            fan(d, cx + s * 10, y, (-30 if s > 0 else 170), (10 if s > 0 else 210), 36, SV, SVD, 6)
    out = outlined(layer_poly(body, SV), 1.0)
    sp = new(); spd = ImageDraw.Draw(sp)
    for _ in range(40):
        x, y = rnd.uniform(cx - 12, cx + 12), rnd.uniform(46, 196)
        r = rnd.uniform(1.4, 2.6)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SPOT)
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 14 - 9, 10), (cx + s * 14 + 9, 40)]), fill=SV, outline=OL)
        d.ellipse(sc([(cx + s * 14 - 3, 18), (cx + s * 14 + 3, 28)]), fill=(250, 250, 244, 255))
        eye(d, cx + s * 6, 44, 2.4, iris=(170, 150, 40, 255))
    return im


# ---------------- the ball dung beetle
BT, BTD, BTL = (30, 40, 36, 255), (14, 18, 18, 255), (90, 140, 110, 255)
DUNG, DUNGD = (112, 86, 60, 255), (70, 52, 36, 255)


def beetle_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # the ball, behind it
    d.ellipse(sc([(14, 70), (98, 154)]), fill=DUNG, outline=OL)
    bl = new(); bld = ImageDraw.Draw(bl)
    for _ in range(60):
        x, y, r = rnd.uniform(18, 94), rnd.uniform(74, 150), rnd.uniform(1, 3)
        bld.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([DUNGD, (150, 120, 84, 255)]))
    bld.ellipse(sc([(30, 80), (60, 104)]), fill=(200, 170, 120, 90))
    im.alpha_composite(clip_to(bl.filter(ImageFilter.GaussianBlur(0.6 * S)), blob(56, 112, 42, 42, 60)))
    d = ImageDraw.Draw(im)
    # the forked tail fin out from under the wing cases
    tailfan(d, 104, 118, 16, 24, (120, 160, 140, 220), (200, 230, 210, 255), 7)
    # far legs, flattened to paddles
    for (x0, y0, x1, y1) in ((128, 130, 112, 156), (150, 132, 150, 160), (172, 128, 188, 154)):
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=lw(3.2)); d.line(sc([(x0, y0), (x1, y1)]), fill=BTD, width=lw(1.8))
        d.ellipse(sc([(x1 - 6, y1 - 2), (x1 + 6, y1 + 3)]), fill=BTD, outline=OL)
    # the body: wing cases, glossy
    body = blob(146, 116, 44, 24, 60)
    out = outlined(layer_poly(body, BT), 1.0)
    soft(out, body, [([(116, 94), (170, 108)], (150, 210, 170, 140)), ([(104, 124), (190, 142)], (0, 0, 0, 120))], 3)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the ridge of a dorsal fin down the wing cases
    rid = [(112, 96), (122, 80), (140, 78), (160, 82), (176, 94)]
    d.polygon(sc(rid + [(160, 96), (130, 94)]), fill=(80, 130, 110, 220), outline=OL)
    for k in range(6): d.line(sc([(118 + k * 10, 96), (122 + k * 9, 82)]), fill=BTL, width=lw(0.6))
    d.line(sc([(112, 112), (182, 108)]), fill=BTD, width=lw(1.0))
    # head with its toothed clypeus, eye, gill slits, antennae
    d.polygon(sc([(184, 104), (204, 104), (212, 112), (206, 122), (186, 124)]), fill=BT, outline=OL)
    for k in range(4): d.line(sc([(206 + k * 2, 106 + k * 4), (212 + k * 2, 106 + k * 4)]), fill=OL, width=lw(1.2))
    eye(d, 196, 110, 2.2, iris=(20, 30, 20, 255))
    for k in range(3): d.line(sc(spline([(186 - k * 4, 108), (184 - k * 4, 114), (186 - k * 4, 120)], 6)), fill=BTL, width=lw(0.9))
    d.line(sc([(204, 104), (214, 92), (220, 94)]), fill=OL, width=lw(1.2))
    # near legs, paddles, the back pair on the ball
    for (x0, y0, x1, y1) in ((132, 134, 102, 140), (152, 136, 158, 162), (176, 132, 196, 158)):
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=lw(3.6)); d.line(sc([(x0, y0), (x1, y1)]), fill=BT, width=lw(2.2))
        d.ellipse(sc([(x1 - 7, y1 - 2.5), (x1 + 7, y1 + 3.5)]), fill=BT, outline=OL)
    return im


def beetle_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    d.ellipse(sc([(70, 150), (154, 234)]), fill=DUNG, outline=OL)
    bl = new(); bld = ImageDraw.Draw(bl)
    for _ in range(60):
        x, y, r = rnd.uniform(74, 150), rnd.uniform(154, 230), rnd.uniform(1, 3)
        bld.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([DUNGD, (150, 120, 84, 255)]))
    im.alpha_composite(clip_to(bl, blob(112, 192, 42, 42, 60)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(104, 140), (92, 160), (112, 154), (132, 160), (120, 140)]), fill=(120, 160, 140, 220), outline=OL)
    for s in (-1, 1):
        for (y, dx, dy) in ((70, 30, -14), (96, 34, 0), (120, 30, 14)):
            d.line(sc([(112 + s * 18, y), (112 + s * (18 + dx), y + dy)]), fill=OL, width=lw(3.6)); d.line(sc([(112 + s * 18, y), (112 + s * (18 + dx), y + dy)]), fill=BT, width=lw(2.2))
            d.ellipse(sc([(112 + s * (18 + dx) - 4, y + dy - 6), (112 + s * (18 + dx) + 4, y + dy + 6)]), fill=BT, outline=OL)
    body = blob(112, 100, 26, 44, 60)
    out = outlined(layer_poly(body, BT), 1.0)
    soft(out, body, [([(96, 66), (110, 136)], (150, 210, 170, 140))], 3)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 70), (112, 142)]), fill=(80, 130, 110, 255), width=lw(3))       # the fin ridge down the wing cases
    d.polygon(sc([(96, 58), (128, 58), (134, 40), (112, 32), (90, 40)]), fill=BT, outline=OL)
    for s in (-1, 1): eye(d, 112 + s * 12, 50, 2.0, iris=(20, 30, 20, 255))
    return im


# ---------------- the wish puffin
PF, PFD, PFW = (26, 26, 32, 255), (10, 10, 14, 255), (244, 242, 236, 255)
ORANGE, BEAKR, BEAKY, BEAKG = (240, 120, 40, 255), (220, 60, 40, 255), (240, 200, 60, 255), (90, 96, 110, 255)
GOLD = (230, 190, 70, 255)


def coins(d, pts):
    for (x, y) in pts:
        d.ellipse(sc([(x - 3.4, y - 3.4), (x + 3.4, y + 3.4)]), fill=GOLD, outline=OL)
        d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), outline=(170, 130, 40, 255), width=lw(0.6))


def puffin_side(rnd):
    cx, cy = 108, 122
    body = blob(cx, cy, 46, 38, 70)
    im = new(); d = ImageDraw.Draw(im)
    tailfan(d, cx - 40, cy + 2, 20, 28, PFD, (90, 90, 100, 255), 9)
    fan(d, cx + 4, cy + 32, 70, 115, 22, ORANGE, (180, 80, 20, 255))            # far foot become a pelvic fin
    out = outlined(layer_poly(body, PF), 1.0)
    wb = new(); wbd = ImageDraw.Draw(wb)
    wbd.ellipse(sc([(cx - 14, cy - 18), (cx + 52, cy + 42)]), fill=PFW)          # the white belly
    for row in range(5):                                                       # scaled, the belly
        for k in range(6):
            x, y = cx - 4 + k * 8 + (row % 2) * 4, cy - 6 + row * 8
            wbd.arc(sc([(x - 4, y - 4), (x + 4, y + 4)]), 20, 160, fill=(200, 200, 196, 255), width=lw(0.7))
    out.alpha_composite(clip_to(wb, body))
    soft(out, body, [([(cx - 50, cy - 40), (cx + 20, cy - 10)], (90, 90, 110, 100))])
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the wing as the flipper fin puffins swim with
    wing = [(cx + 6, cy - 14), (cx - 20, cy - 10), (cx - 42, cy + 6), (cx - 30, cy + 12), (cx - 4, cy + 4), (cx + 10, cy - 4)]
    d.polygon(sc(spline(wing, 20)), fill=PFD, outline=OL)
    for k in range(5): d.line(sc([(cx + 4, cy - 8), (cx - 40 + k * 6, cy + 4 + k)]), fill=(70, 70, 84, 255), width=lw(0.6))
    # the head: white face, the striped beak full of coins, gill slits
    d.ellipse(sc([(cx + 10, cy - 50), (cx + 48, cy - 14)]), fill=PF, outline=OL)
    d.ellipse(sc([(cx + 20, cy - 44), (cx + 46, cy - 18)]), fill=PFW)
    eye(d, cx + 34, cy - 34, 2.6, iris=(40, 30, 30, 255))
    d.polygon(sc([(cx + 31, cy - 38), (cx + 34, cy - 41), (cx + 38, cy - 38)]), fill=BEAKR)
    beak = [(cx + 44, cy - 40), (cx + 66, cy - 30), (cx + 64, cy - 22), (cx + 44, cy - 18)]
    d.polygon(sc(beak), fill=BEAKR, outline=OL)
    d.polygon(sc([(cx + 44, cy - 40), (cx + 50, cy - 37), (cx + 50, cy - 19), (cx + 44, cy - 18)]), fill=BEAKG, outline=OL)
    for k in range(2): d.line(sc([(cx + 54 + k * 5, cy - 35 + k * 2), (cx + 54 + k * 5, cy - 21)]), fill=BEAKY, width=lw(1.6))
    coins(d, [(cx + 60, cy - 16), (cx + 54, cy - 14), (cx + 66, cy - 20), (cx + 58, cy - 10)])
    for k in range(3): d.line(sc(spline([(cx + 18 - k * 4, cy - 28), (cx + 16 - k * 4, cy - 20), (cx + 18 - k * 4, cy - 12)], 6)), fill=(110, 110, 120, 255), width=lw(1.0))
    fan(d, cx + 14, cy + 34, 65, 115, 24, ORANGE, (180, 80, 20, 255))          # near foot, a webbed orange pelvic fin
    return im


def puffin_top(rnd):
    cx, cy = 112, 120
    body = blob(cx, cy, 32, 44, 70)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 4, cy + 38), (cx - 24, cy + 66), (cx, cy + 58), (cx + 24, cy + 66), (cx + 4, cy + 38)]), fill=PFD, outline=OL)
    for s in (-1, 1):
        wing = [(cx + s * 26, cy - 14), (cx + s * 66, cy + 4), (cx + s * 74, cy + 18), (cx + s * 50, cy + 14), (cx + s * 26, cy + 8)]
        d.polygon(sc(spline(wing, 16)), fill=PFD, outline=OL)
        d.polygon(sc([(cx + s * 12, cy + 34), (cx + s * 26, cy + 52), (cx + s * 8, cy + 46)]), fill=ORANGE, outline=OL)
    out = outlined(layer_poly(body, PF), 1.0)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 18, cy - 62), (cx + 18, cy - 28)]), fill=PF, outline=OL)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 9 - 7, cy - 54), (cx + s * 9 + 7, cy - 38)]), fill=PFW)
        eye(d, cx + s * 9, cy - 46, 2.2, iris=(40, 30, 30, 255))
    d.polygon(sc([(cx - 6, cy - 62), (cx, cy - 80), (cx + 6, cy - 62)]), fill=BEAKR, outline=OL)
    coins(d, [(cx - 8, cy - 72), (cx + 8, cy - 72), (cx - 10, cy - 66), (cx + 10, cy - 66)])
    return im


save_all('Fish_Pit_PartyLineShark', serval_side(random.Random(5711)), serval_top(random.Random(5711)))
save_all('Fish_Pit_BallSnail', beetle_side(random.Random(5712)), beetle_top(random.Random(5712)))
save_all('Fish_Pit_WishJelly', puffin_side(random.Random(5713)), puffin_top(random.Random(5713)))
print('ok')
