# Redraw 576: three more creatures that were still a land animal stood on a fish, or a dark lump.
#  - The egg warden bush dog of the egg orchard: was a fish's body with a bear's head and four dangling boots of legs.
#    Now a sleek seal-shaped dog, red-brown with a paler head and a dark belly, small round ears, a long low dorsal fin,
#    four webbed paws turned into short flipper fins, gill slits behind the jaw and a forked tail fin.
#  - The porthole jumping spider of the field of bells: was a small dark blob. Now a cat-sized furry jumping spider
#    whose two great front eyes are portholes, brass-rimmed and riveted, its abdomen striped brass and ending in a
#    little forked tail fin with a fringe of fin along its back, its eight legs ending in swimming paddles, and green
#    chelicerae under the portholes.
#  - The vein Gila monster of the beating heart: was a dark eel with three red bands. Now a heavy beaded lizard,
#    blue-black netted with the red of the floor, with an axolotl's three feathery red gill stalks each side of its
#    head, a beaded dorsal fin, four lobe fins with claws and a thick tail ending in a fin.
#   python art_redraw576.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def fur(out, body, rnd, box, cols, n=160, L=2.2):
    f = new(); fd = ImageDraw.Draw(f)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        fd.line(sc([(x, y), (x - rnd.uniform(0.8, L), y + rnd.uniform(-0.8, 0.8))]), fill=rnd.choice(cols), width=lw(0.7))
    out.alpha_composite(clip_to(f, body))


# ---------------- the egg warden bush dog
BD, BDD, BDL = (160, 74, 40, 255), (74, 38, 26, 255), (198, 128, 74, 255)
BFIN = (128, 60, 34, 230)


def paw_fin(d, x, y, a, L, col, dark):
    """A short furry leg ending in a webbed paw spread into a flipper fin."""
    ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
    nx, ny = -sa, ca
    d.polygon(sc([(x + nx * 6, y + ny * 6), (x + ca * L * 0.5 + nx * 4, y + sa * L * 0.5 + ny * 4),
                  (x + ca * L * 0.5 - nx * 4, y + sa * L * 0.5 - ny * 4), (x - nx * 6, y - ny * 6)]), fill=dark, outline=OL)
    px, py = x + ca * L * 0.45, y + sa * L * 0.45
    fan(d, px, py, a - 40, a + 40, L * 0.62, col, dark, 9)
    for k in (-1, 0, 1):                                                                       # the toes' claws at the web's edge
        b = math.radians(a + k * 26)
        ex, ey = px + math.cos(b) * L * 0.62, py + math.sin(b) * L * 0.62
        d.line(sc([(ex, ey), (ex + math.cos(b) * 2.6, ey + math.sin(b) * 2.6)]), fill=(230, 220, 200, 255), width=lw(0.9))


def bushdog_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    paw_fin(d, 156, 134, 118, 26, BDD, (50, 26, 18, 255))                                        # the far paws
    paw_fin(d, 84, 132, 132, 26, BDD, (50, 26, 18, 255))
    spine = [(196 - t * 6.0, 122 + math.sin(t / 25 * math.pi) * 3) for t in range(26)]
    top, bot, body = body_of(spine, [24, 30, 32, 38, 42, 42, 38, 30, 20, 11, 5], 0.16)
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 18, 26, BDD, BD, 9)
    # the long low dorsal fin, nape to tail
    dorsal = []
    for i in range(6, 23):
        x, y = at(top, spine[i][0])
        h = 3 + 11 * math.sin((i - 6) / 16.0 * math.pi) ** 0.8
        dorsal.append((x - 3, y - h))
    l = new(); ld = ImageDraw.Draw(l)
    base = [at(top, spine[i][0]) for i in range(6, 23)]
    ld.polygon(sc([(p[0], p[1] + 4) for p in base] + dorsal[::-1]), fill=BFIN)
    for (bx, by), (x, y) in zip(base[::2], dorsal[::2]): ld.line(sc([(bx, by + 2), (x, y)]), fill=BDD, width=lw(0.8))
    im.alpha_composite(outlined(l, 0.8))
    out = outlined(layer_poly(body, BD), 1.0)
    fur(out, body, rnd, (30, 96, 200, 150), [BDD, BDL, (130, 60, 34, 255)], 260)
    # the paler head and shoulders, the dark belly
    soft(out, body, [([(150, 96), (220, 132)], (214, 150, 92, 200)), ([(30, 130), (190, 160)], (48, 24, 16, 200)),
                     ([(40, 98), (180, 112)], (196, 110, 64, 110))], 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # small round ears, laid back for swimming
    for (ex, ey, s) in ((170, 106, 1.0), (176, 104, 0.8)):
        d.ellipse(sc([(ex - 6 * s, ey - 7 * s), (ex + 5 * s, ey + 3 * s)]), fill=BDL if s < 1 else BD, outline=OL, width=lw(0.8))
        d.ellipse(sc([(ex - 3 * s, ey - 4 * s), (ex + 2 * s, ey + 1 * s)]), fill=BDD)
    # the snout: short, dark, black nose; the whistle of a mouth
    d.polygon(sc([(196, 117), (210, 120), (212, 126), (198, 130)]), fill=(92, 50, 32, 255))
    d.ellipse(sc([(206, 118), (214, 125)]), fill=(20, 16, 16, 255), outline=OL, width=lw(0.6))
    d.line(sc(spline([(198, 129), (204, 130), (209, 128)], 5)), fill=(30, 20, 16, 255), width=lw(1.0))
    eye(d, 190, 116, 3.0, iris=(40, 22, 14, 255))
    for k in range(3): d.line(sc(spline([(176 - k * 4, 113), (173 - k * 4, 122), (175 - k * 4, 131)], 6)), fill=BDD, width=lw(1.2))   # gills
    for k in range(3): d.line(sc([(204, 125 + k), (218, 122 + k * 3)]), fill=(240, 230, 210, 200), width=lw(0.4))       # whiskers
    paw_fin(d, 160, 140, 104, 30, BD, BDD)                                                       # the near paws
    paw_fin(d, 88, 138, 120, 30, BD, BDD)
    return im


def bushdog_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + math.sin(t / 25 * math.pi) * 3, 30 + t * 6.4) for t in range(26)]
    for (y, s, a) in ((70, -1, 200), (70, 1, -20), (140, -1, 150), (140, 1, 30)):
        paw_fin(d, cx + s * 24, y, a, 30, BD, BDD)
    tl = spine[-1]
    d.polygon(sc([(tl[0] - 4, tl[1] - 10), (tl[0] - 18, tl[1] + 20), (tl[0], tl[1] + 12), (tl[0] + 18, tl[1] + 20), (tl[0] + 4, tl[1] - 10)]), fill=BDD, outline=OL)
    top, bot = nosed(spine, [18, 24, 28, 34, 38, 38, 34, 26, 16, 9, 4], 0.16)
    body = poly(top, bot)
    out = outlined(layer_poly(body, BD), 1.0)
    fur(out, body, rnd, (cx - 30, 30, cx + 30, 200), [BDD, BDL, (130, 60, 34, 255)], 200)
    soft(out, body, [([(cx - 18, 24), (cx + 18, 70)], (214, 150, 92, 200))], 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for i in range(6, 23):                                                                       # the dorsal fin edge-on
        x, y = spine[i]
        d.line(sc([(x, y - 3), (x, y + 3)]), fill=BFIN, width=lw(2.4))
    d.line(sc([spine[6], spine[22]]), fill=BDD, width=lw(0.6))
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 14 - 6, 42), (cx + s * 14 + 6, 54)]), fill=BDL, outline=OL, width=lw(0.8))
        eye(d, cx + s * 7, 38, 2.4, iris=(40, 22, 14, 255))
    d.ellipse(sc([(cx - 4, 22), (cx + 4, 29)]), fill=(20, 16, 16, 255), outline=OL, width=lw(0.6))
    return im


# ---------------- the porthole jumping spider
SP, SPD, SPL = (36, 34, 36, 255), (16, 16, 18, 255), (78, 74, 72, 255)
BRASS, BRASSD, BRASSL = (196, 150, 64, 255), (130, 92, 34, 255), (238, 206, 120, 255)
CHEL = (64, 160, 140, 255)


def spider_leg(d, pts, col, band, paddle, pw=4.0):
    """A jointed leg along pts, banded brass at the joints, ending in a flat swimming paddle."""
    for i in range(len(pts) - 1):
        d.line(sc([pts[i], pts[i + 1]]), fill=OL, width=lw(pw + 1.6))
        d.line(sc([pts[i], pts[i + 1]]), fill=col, width=lw(pw))
    for p in pts[1:-1]: d.ellipse(sc([(p[0] - pw * 0.6, p[1] - pw * 0.6), (p[0] + pw * 0.6, p[1] + pw * 0.6)]), fill=band, outline=OL, width=lw(0.5))
    (ax, ay), (bx, by) = pts[-2], pts[-1]
    a = math.degrees(math.atan2(by - ay, bx - ax))
    fan(d, bx, by, a - 30, a + 30, 9, paddle, band, 10)


def porthole(d, x, y, r):
    d.ellipse(sc([(x - r - 1, y - r - 1), (x + r + 1, y + r + 1)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BRASS)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=BRASSD, width=lw(1.0))
    for k in range(8):                                                                           # the rivets
        a = k / 8 * 2 * math.pi
        rx, ry = x + math.cos(a) * r * 0.84, y + math.sin(a) * r * 0.84
        d.ellipse(sc([(rx - 0.9, ry - 0.9), (rx + 0.9, ry + 0.9)]), fill=BRASSL)
    g = r * 0.68
    d.ellipse(sc([(x - g, y - g), (x + g, y + g)]), fill=(20, 26, 30, 255), outline=OL, width=lw(0.7))
    d.ellipse(sc([(x - g * 0.55, y - g * 0.55), (x + g * 0.55, y + g * 0.55)]), fill=(52, 80, 70, 255))
    d.ellipse(sc([(x - g * 0.25, y - g * 0.25), (x + g * 0.25, y + g * 0.25)]), fill=(6, 8, 10, 255))
    d.ellipse(sc([(x - g * 0.7, y - g * 0.75), (x - g * 0.15, y - g * 0.25)]), fill=(255, 255, 255, 220))


def spider_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    far = [[(150, 128), (168, 108), (190, 120), (202, 142)], [(144, 130), (156, 106), (170, 126), (178, 148)],
           [(136, 130), (128, 106), (116, 128), (110, 150)], [(130, 130), (110, 110), (92, 130), (80, 152)]]
    for pts in far: spider_leg(d, pts, (26, 24, 26, 255), BRASSD, (60, 56, 54, 255), 3.4)
    # the abdomen, furry and striped brass, ending in a little forked tail fin
    ab = blob(92, 118, 40, 24, wob=lambda a: 1 + 0.06 * math.cos(2 * a))
    tailfan(d, 56, 120, 12, 18, SPL, (110, 104, 100, 255), 7)
    fr = new(); frd = ImageDraw.Draw(fr)                                                       # the fringe of fin along its back
    pts = [(62 + i * 5, 96 - 9 * math.sin(i / 11 * math.pi) - (100 - 96)) for i in range(12)]
    frd.polygon(sc([(60, 104)] + pts + [(124, 100), (118, 104)]), fill=(70, 64, 62, 210))
    for p in pts[::2]: frd.line(sc([(p[0], p[1] + 9), p]), fill=SPL, width=lw(0.6))
    im.alpha_composite(outlined(fr, 0.8))
    out = outlined(layer_poly(ab, SP), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(4):                                                                         # brass bands, a little chevroned
        x = 74 + k * 12
        sd.line(sc(spline([(x + 4, 96), (x, 118), (x + 4, 142)], 8)), fill=BRASS, width=lw(3.0))
    out.alpha_composite(clip_to(st, ab))
    fur(out, ab, rnd, (50, 92, 134, 144), [SPL, SPD, (120, 100, 60, 255)], 260, 2.6)
    soft(out, ab, [([(56, 96), (120, 110)], (140, 130, 120, 90))], 5)
    im.alpha_composite(out)
    # the head and thorax: a squarish box, the great portholes on its front
    ce = [(122, 112), (128, 98), (150, 94), (170, 96), (182, 104), (184, 128), (176, 140), (140, 142), (124, 134)]
    ce = spline(ce + [ce[0]], 6)
    out = outlined(layer_poly(ce, SP), 1.0)
    fur(out, ce, rnd, (120, 92, 186, 144), [SPL, SPD], 160, 2.2)
    st = new(); sd = ImageDraw.Draw(st)
    sd.line(sc(spline([(128, 112), (150, 104), (176, 108)], 6)), fill=BRASS, width=lw(2.4))       # a brass band over the eyes
    out.alpha_composite(clip_to(st, ce))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(170, 132), (182, 130), (184, 146), (176, 150), (172, 142)]), fill=CHEL, outline=OL)  # the green chelicerae
    d.line(sc([(174, 134), (178, 146)]), fill=(140, 220, 200, 255), width=lw(0.8))
    for (x, y) in ((186, 138), (188, 144)):                                                       # the white palps
        d.ellipse(sc([(x - 4, y - 3), (x + 4, y + 3)]), fill=(236, 232, 220, 255), outline=OL, width=lw(0.6))
    for k in range(3): d.line(sc(spline([(126 + k * 4, 108), (124 + k * 4, 118), (126 + k * 4, 128)], 6)), fill=SPL, width=lw(0.9))  # gills
    eye(d, 146, 100, 2.2, iris=(10, 10, 12, 255))                                                # the small eyes on top
    eye(d, 134, 104, 1.8, iris=(10, 10, 12, 255))
    porthole(d, 178, 116, 13)                                                                    # the great porthole eye
    near = [[(150, 136), (172, 120), (196, 134), (208, 156)], [(146, 138), (160, 124), (176, 146), (184, 166)],
            [(138, 138), (126, 126), (114, 148), (106, 168)], [(132, 138), (110, 128), (88, 148), (74, 166)]]
    for pts in near: spider_leg(d, pts, SP, BRASS, SPL, 4.2)
    return im


def spider_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        legs = [[(cx + s * 14, 66), (cx + s * 40, 40), (cx + s * 62, 30), (cx + s * 80, 24)],
                [(cx + s * 16, 74), (cx + s * 46, 60), (cx + s * 72, 56), (cx + s * 92, 60)],
                [(cx + s * 16, 84), (cx + s * 46, 92), (cx + s * 72, 104), (cx + s * 90, 118)],
                [(cx + s * 14, 92), (cx + s * 40, 114), (cx + s * 60, 136), (cx + s * 72, 158)]]
        for pts in legs: spider_leg(d, pts, SP, BRASS, SPL, 4.2)
    d.polygon(sc([(cx - 3, 168), (cx - 14, 196), (cx, 188), (cx + 14, 196), (cx + 3, 168)]), fill=SPL, outline=OL)
    ab = blob(cx, 132, 26, 40)
    out = outlined(layer_poly(ab, SP), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(4):
        y = 110 + k * 13
        sd.line(sc([(cx - 30, y - 6), (cx, y + 2), (cx + 30, y - 6)]), fill=BRASS, width=lw(3.0))
    out.alpha_composite(clip_to(st, ab))
    fur(out, ab, rnd, (cx - 28, 90, cx + 28, 174), [SPL, SPD, (120, 100, 60, 255)], 220, 2.6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for i in range(7):                                                                         # the fin fringe, edge on
        d.line(sc([(cx, 98 + i * 10), (cx, 104 + i * 10)]), fill=(90, 84, 80, 255), width=lw(2.0))
    ce = blob(cx, 72, 22, 26)
    out = outlined(layer_poly(ce, SP), 1.0)
    fur(out, ce, rnd, (cx - 22, 46, cx + 22, 98), [SPL, SPD], 140, 2.2)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        porthole(d, cx + s * 10, 50, 9)
        eye(d, cx + s * 18, 66, 2.0, iris=(10, 10, 12, 255))
        eye(d, cx + s * 16, 82, 1.8, iris=(10, 10, 12, 255))
    return im


# ---------------- the vein Gila monster
GB, GBD = (40, 38, 56, 255), (22, 20, 32, 255)
GR, GRL = (206, 78, 74, 255), (238, 132, 112, 255)
GFIN = (150, 50, 56, 220)


def beads(out, body, rnd, box, net, step=3.2):
    """Bead-scales all over, each blue-black or red as the net pattern says."""
    b = new(); bd = ImageDraw.Draw(b)
    y = box[1]; row = 0
    while y < box[3]:
        x = box[0] + (row % 2) * step / 2
        while x < box[2]:
            red = net(x, y) + rnd.uniform(-0.18, 0.18) > 0.5
            c = GR if red else GB
            r = step * 0.52
            bd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=c)
            bd.ellipse(sc([(x - r * 0.5, y - r * 0.7), (x + r * 0.1, y - r * 0.1)]), fill=GRL if red else (70, 68, 92, 255))
            x += step
        y += step * 0.86; row += 1
    out.alpha_composite(clip_to(b, body))


def gilanet(x, y):
    # irregular red bands across the back, broken into a net
    return 0.5 + 0.5 * math.sin(x / 7.0 + math.sin(y / 5.0) * 1.6) * math.cos(y / 9.0 - x / 23.0)


def gill_stalk(d, a, b, c, col):
    feathered(d, a, b, c, col)
    pts = spline([a, b, c], 10)
    d.line(sc(pts), fill=col, width=lw(1.6))


def gila_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    lobe_fin(d, 162, 136, 116, 22, GBD, (60, 30, 40, 255))
    lobe_fin(d, 92, 136, 104, 22, GBD, (60, 30, 40, 255))
    spine = [(200 - t * 6.8, 124 + math.sin(t / 25 * math.pi * 1.6) * 4) for t in range(26)]
    top, bot, body = body_of(spine, [20, 26, 22, 26, 30, 30, 28, 24, 20, 15, 10, 6], 0.12)
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 14, 22, GFIN, GR, 8)
    dorsal = []; base = []
    for i in range(5, 22):
        x, y = at(top, spine[i][0])
        h = 3 + 10 * math.sin((i - 5) / 16.0 * math.pi) ** 0.7
        dorsal.append((x - 2, y - h)); base.append((x, y))
    l = new(); ld = ImageDraw.Draw(l)
    ld.polygon(sc([(p[0], p[1] + 4) for p in base] + dorsal[::-1]), fill=GFIN)
    for (bx, by), (x, y) in zip(base[::2], dorsal[::2]):
        ld.line(sc([(bx, by + 2), (x, y)]), fill=GBD, width=lw(0.9))
        ld.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=GRL)                        # a bead at each ray's tip
    im.alpha_composite(outlined(l, 0.8))
    out = outlined(layer_poly(body, GB), 1.0)
    beads(out, body, rnd, (18, 96, 214, 156), lambda x, y: 0.0 if x > 176 else gilanet(x, y))
    soft(out, body, [([(20, 132), (200, 156)], (20, 18, 28, 150)), ([(30, 100), (200, 114)], (255, 200, 190, 60))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    eye(d, 188, 117, 2.6, iris=(30, 20, 18, 255))
    d.line(sc(spline([(178, 129), (194, 129), (206, 125)], 6)), fill=GBD, width=lw(1.2))           # the slow mouth
    # the axolotl's gill stalks, three each side, feathery and red
    gill_stalk(d, (172, 112), (166, 98), (154, 90), GR)
    gill_stalk(d, (172, 116), (162, 108), (148, 104), GRL)
    gill_stalk(d, (172, 120), (160, 118), (146, 118), GR)
    lobe_fin(d, 166, 142, 100, 24, GB, GBD)
    lobe_fin(d, 96, 142, 92, 24, GB, GBD)
    for (x, y) in ((168, 166), (100, 166)):                                                     # the claws
        for k in range(3): d.line(sc([(x - 4 + k * 4, y - 2), (x - 5 + k * 4, y + 2)]), fill=(230, 220, 210, 255), width=lw(0.8))
    return im


def gila_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + math.sin(t / 25 * math.pi * 1.4) * 6, 26 + t * 7.0) for t in range(26)]
    for (y, s, a) in ((70, -1, 200), (70, 1, -20), (136, -1, 160), (136, 1, 20)):
        lobe_fin(d, cx + s * 14, y, a, 26, GB, GBD)
    for s in (-1, 1):
        gill_stalk(d, (cx + s * 12, 42), (cx + s * 26, 38), (cx + s * 36, 30), GR)
        gill_stalk(d, (cx + s * 12, 46), (cx + s * 28, 48), (cx + s * 40, 46), GRL)
        gill_stalk(d, (cx + s * 12, 50), (cx + s * 26, 58), (cx + s * 34, 64), GR)
    tl = spine[-1]
    d.polygon(sc([(tl[0] - 3, tl[1] - 8), (tl[0] - 13, tl[1] + 14), (tl[0], tl[1] + 8), (tl[0] + 13, tl[1] + 14), (tl[0] + 3, tl[1] - 8)]), fill=GFIN, outline=OL)
    top, bot = nosed(spine, [18, 22, 18, 22, 26, 26, 24, 20, 15, 10, 6, 3], 0.12)
    body = poly(top, bot)
    out = outlined(layer_poly(body, GB), 1.0)
    beads(out, body, rnd, (cx - 30, 20, cx + 30, 210), lambda x, y: 0.0 if y < 40 else gilanet(y, x))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for i in range(5, 22):
        x, y = spine[i]
        d.line(sc([(x, y - 3), (x, y + 3)]), fill=GFIN, width=lw(2.2))
    for s in (-1, 1): eye(d, cx + s * 8, 34, 2.2, iris=(30, 20, 18, 255))
    return im


save_all('Fish_Pit_EggWarden', bushdog_side(random.Random(5761)), bushdog_top(random.Random(5761)))
save_all('Fish_Pit_PortholeOctopus', spider_side(random.Random(5762)), spider_top(random.Random(5762)))
save_all('Fish_Pit_VeinEel', gila_side(random.Random(5763)), gila_top(random.Random(5763)))
print('ok')
