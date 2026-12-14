# The Unclaimed (leviathan 52, the lost property office, 14 Dec): a hermit crab as big as a cart living in a steamer trunk
# out of the stores, labels of hotels and liners all over it, stuck over with what nobody came back for: umbrellas open
# and furled, a bicycle wheel, a bowler hat, a birdcage, claim tickets on strings. Two great claws, red and white like a
# porter's barrow, red legs banded white, eyes on stalks. East: from the side, the crab coming out of the trunk's open
# end. North: from behind, the trunk's back end with its labels, the legs splayed either side. Also its trunk stood on
# end with a claw over the lid (OS_PitUnclaimedTrunk) and its two dishes: unclaimed thermidor (the claw baked brown with
# its meat, in a hat box) and lost and found chirashi (tail meat over rice in a lacquered box, never two of a kind).
#   python art_unclaimed.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

LEA, LEAD, LEAL = (120, 70, 36, 255), (78, 42, 20, 255), (160, 102, 56, 255)      # the trunk's leather
BRASS, BRASSD = (214, 172, 70, 255), (150, 112, 36, 255)
RED, REDD, WHITE = (206, 50, 40, 255), (140, 26, 22, 255), (246, 238, 226, 255)
LABELS = [(232, 214, 160, 255), (120, 170, 210, 255), (210, 110, 90, 255), (150, 190, 120, 255), (240, 236, 220, 255), (200, 160, 220, 255)]
BROLLY = [(40, 40, 50, 255), (170, 40, 60, 255), (60, 110, 170, 255), (220, 190, 60, 255)]


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def label(d, x, y, w, h, rnd, oval=False):
    c = rnd.choice(LABELS)
    if oval: d.ellipse(sc([(x, y), (x + w, y + h)]), fill=c, outline=OL)
    else: d.rectangle(sc([(x, y), (x + w, y + h)]), fill=c, outline=OL)
    for k in range(2):
        yy = y + h * (0.35 + k * 0.3)
        d.line(sc([(x + w * 0.2, yy), (x + w * (0.8 - k * 0.2), yy)]), fill=(70, 50, 40, 255), width=lw(0.6))


def brolly(d, x, y, r, col, tilt=0.0, furled=False):
    """An umbrella stuck in the lid: the shaft, the hooked handle hidden in the trunk, the canopy open (scalloped dome
    with ribs) or furled (a long thin cone)."""
    ca, sa = math.sin(tilt), -math.cos(tilt)      # up, tilted
    tx, ty = x + ca * r * 1.6, y + sa * r * 1.6
    d.line(sc([(x, y), (tx + ca * r * 0.5, ty + sa * r * 0.5)]), fill=OL, width=lw(2.2))
    d.line(sc([(x, y), (tx + ca * r * 0.5, ty + sa * r * 0.5)]), fill=(200, 196, 190, 255), width=lw(1.0))
    if furled:
        nx, ny = -sa, ca
        pts = [(tx - ca * r * 0.9 + nx * 3.4, ty - sa * r * 0.9 + ny * 3.4), (tx + ca * r * 0.4, ty + sa * r * 0.4),
               (tx - ca * r * 0.9 - nx * 3.4, ty - sa * r * 0.9 - ny * 3.4)]
        d.polygon(sc(pts), fill=col, outline=OL)
        return
    pts = []
    for k in range(13):
        a = math.pi + k / 12.0 * math.pi
        px, py = math.cos(a) * r, math.sin(a) * r * 0.62
        pts.append((tx + px * math.cos(tilt) - py * math.sin(tilt), ty + px * math.sin(tilt) + py * math.cos(tilt)))
    # scalloped rim back along the bottom
    rim = []
    for k in range(6, -1, -1):
        a = math.pi + k / 6.0 * math.pi
        px, py = math.cos(a) * r, 2.6 + (0 if k % 2 == 0 else -1.6)
        rim.append((tx + px * math.cos(tilt) - py * math.sin(tilt), ty + px * math.sin(tilt) + py * math.cos(tilt)))
    d.polygon(sc(pts + rim), fill=col, outline=OL)
    for k in range(1, 6):
        a = math.pi + k / 6.0 * math.pi
        px, py = math.cos(a) * r, math.sin(a) * r * 0.62
        d.line(sc([(tx + ca * r * 0.62, ty + sa * r * 0.62), (tx + px * math.cos(tilt) - py * math.sin(tilt), ty + px * math.sin(tilt) + py * math.cos(tilt))]),
               fill=tuple(min(255, c + 50) for c in col[:3]) + (255,), width=lw(0.7))


def wheel(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=OL, width=lw(3.0))
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(60, 60, 64, 255), width=lw(1.8))
    for k in range(12):
        a = k * math.pi / 6
        d.line(sc([(x, y), (x + math.cos(a) * r * 0.92, y + math.sin(a) * r * 0.92)]), fill=(190, 190, 196, 255), width=lw(0.5))
    d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=(150, 150, 156, 255), outline=OL)


def bowler(d, x, y, w):
    d.ellipse(sc([(x - w * 0.75, y - 2), (x + w * 0.75, y + 2.4)]), fill=(30, 30, 34, 255), outline=OL)
    d.chord(sc([(x - w * 0.45, y - w * 0.85), (x + w * 0.45, y + w * 0.5)]), 180, 360, fill=(40, 40, 46, 255), outline=OL)
    d.line(sc([(x - w * 0.44, y - 1.4), (x + w * 0.44, y - 1.4)]), fill=(120, 30, 30, 255), width=lw(1.2))


def birdcage(d, x, y, w):
    d.chord(sc([(x - w, y - w * 1.6), (x + w, y + w * 0.4)]), 180, 360, outline=BRASSD, width=lw(1.0))
    for k in range(5):
        xx = x - w + k * w / 2.0
        top = y - w * 0.6 - math.sqrt(max(0, w * w - (xx - x) ** 2)) * 0.95
        d.line(sc([(xx, max(top, y - w * 1.6)), (xx, y + w * 0.6)]), fill=BRASS, width=lw(0.6))
    d.rectangle(sc([(x - w - 1, y + w * 0.5), (x + w + 1, y + w * 0.9)]), fill=BRASSD, outline=OL)
    d.ellipse(sc([(x - 1.4, y - w * 1.75), (x + 1.4, y - w * 1.45)]), outline=BRASSD, width=lw(0.8))


def ticket(d, x, y, rnd):
    """A claim ticket hanging on a string."""
    dx = rnd.uniform(-2, 2)
    d.line(sc([(x, y), (x + dx, y + 7)]), fill=(240, 236, 220, 255), width=lw(0.5))
    c = rnd.choice([(236, 200, 90, 255), (240, 160, 160, 255), (180, 220, 240, 255), (246, 240, 226, 255)])
    d.polygon(sc([(x + dx - 3, y + 7), (x + dx + 3, y + 7), (x + dx + 3, y + 14), (x + dx - 3, y + 14)]), fill=c, outline=OL)
    d.ellipse(sc([(x + dx - 0.7, y + 8), (x + dx + 0.7, y + 9.4)]), fill=OL)


def leg(d, pts, w=4.4):
    """A walking leg, red, each joint banded white."""
    d.line(sc(pts), fill=OL, width=lw(w + 1.8), joint='curve')
    d.line(sc(pts), fill=RED, width=lw(w), joint='curve')
    for p in pts[1:-1]:
        d.ellipse(sc([(p[0] - w * 0.55, p[1] - w * 0.55), (p[0] + w * 0.55, p[1] + w * 0.55)]), fill=WHITE, outline=OL)
    q = pts[-1]
    d.polygon(sc([(q[0] - 1.6, q[1] - 1), (q[0] + 1.6, q[1] - 1), (q[0], q[1] + 4)]), fill=REDD, outline=OL)


def claw(d, x, y, s, ang=0.0, big=True):
    """A great chela pointing along ang, red above and white below like a porter's barrow: a fat palm, the red dactyl
    curving over, the white fixed finger under it, the gape between toothed."""
    k = s * (1.0 if big else 0.62)
    ca, sa = math.cos(ang), math.sin(ang)

    def T_(pts): return [(x + (u * ca - v * sa) * k, y + (u * sa + v * ca) * k) for u, v in pts]
    d.polygon(sc(T_([(-14, -8), (0, -11), (10, -10), (15, -6), (15, 6), (8, 10), (-6, 10), (-14, 6)])), fill=RED, outline=OL)
    d.polygon(sc(T_([(-14, 2), (15, 2), (15, 6), (8, 10), (-6, 10), (-14, 6)])), fill=WHITE, outline=OL)
    d.polygon(sc(T_([(10, -10), (24, -13), (33, -9), (37, -3), (27, -5), (14, -3)])), fill=RED, outline=OL)
    d.polygon(sc(T_([(14, 1), (28, 3), (37, 0), (35, 6), (23, 10), (12, 8)])), fill=WHITE, outline=OL)
    for j in range(4):
        u = 16 + j * 4.5
        d.polygon(sc(T_([(u, -4), (u + 1.6, -1.4), (u + 3, -4.2)])), fill=WHITE, outline=OL)
    for u, v in ((-6, -5), (0, -7), (6, -6), (20, -10)):
        d.ellipse(sc([T_([(u - 1.1, v - 1.1)])[0], T_([(u + 1.1, v + 1.1)])[0]]) if abs(sa) < 0.01 else sc([(T_([(u, v)])[0][0] - 1.1 * k, T_([(u, v)])[0][1] - 1.1 * k), (T_([(u, v)])[0][0] + 1.1 * k, T_([(u, v)])[0][1] + 1.1 * k)]), fill=REDD)


def stalk_eye(d, x0, y0, x1, y1):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=lw(3.4))
    d.line(sc([(x0, y0), (x1, y1)]), fill=RED, width=lw(2.0))
    d.ellipse(sc([(x1 - 3.2, y1 - 3.2), (x1 + 3.2, y1 + 3.2)]), fill=(20, 20, 26, 255), outline=OL)
    d.ellipse(sc([(x1 - 1.6, y1 - 2.2), (x1 - 0.2, y1 - 0.8)]), fill=(250, 250, 250, 255))


def trunk_side(d, x0, y0, x1, y1, rnd):
    d.rounded_rectangle(sc([(x0, y0), (x1, y1)]), radius=6 * S, fill=LEA, outline=OL, width=lw(1.4))
    d.line(sc([(x0, y0 + (y1 - y0) * 0.32), (x1, y0 + (y1 - y0) * 0.32)]), fill=LEAD, width=lw(1.8))    # the lid's seam
    # wooden slats and brass corners
    for t in (0.14, 0.62, 0.88):
        yy = y0 + (y1 - y0) * t
        d.line(sc([(x0 + 2, yy), (x1 - 2, yy)]), fill=LEAL, width=lw(2.4))
    for cx, cy in ((x0, y0), (x1, y0), (x0, y1), (x1, y1)):
        sx, sy = (1 if cx == x0 else -1), (1 if cy == y0 else -1)
        d.polygon(sc([(cx, cy), (cx + sx * 9, cy), (cx, cy + sy * 9)]), fill=BRASS, outline=OL)
    for xx in (x0 + (x1 - x0) * 0.3, x0 + (x1 - x0) * 0.7):
        d.rectangle(sc([(xx - 2.4, y0), (xx + 2.4, y1)]), fill=(96, 56, 30, 255), outline=OL)
        d.rectangle(sc([(xx - 3.4, y0 + (y1 - y0) * 0.28), (xx + 3.4, y0 + (y1 - y0) * 0.38)]), fill=BRASS, outline=OL)
    # labels all over
    for _ in range(9):
        w, h = rnd.uniform(9, 16), rnd.uniform(6, 11)
        x, y = rnd.uniform(x0 + 4, x1 - w - 4), rnd.uniform(y0 + 4, y1 - h - 4)
        label(d, x, y, w, h, rnd, oval=rnd.random() < 0.35)


def east_view(rnd):
    im = new(); d = ImageDraw.Draw(im)
    tx0, ty0, tx1, ty1 = 24, 94, 128, 158
    wheel(d, 44, 80, 20)                       # a bicycle wheel lashed upright at the back
    for k in range(3):                         # far-side legs
        bx = 130 + k * 3
        leg(d, [(bx, 144 + k * 2), (bx + 20 - k * 8, 160 + k * 2), (bx + 24 - k * 12, 188)], 4.0)
    d.polygon(sc(blob(24, 144, 9, 8, 10)), fill=(226, 150, 130, 255), outline=OL)   # the soft tail out the back
    trunk_side(d, tx0, ty0, tx1, ty1, rnd)
    d = ImageDraw.Draw(im)
    # the cephalothorax coming out of the open end
    d.polygon(sc(blob(144, 126, 22, 18, 16)), fill=RED, outline=OL)
    d.chord(sc([(122, 122), (166, 146)]), 0, 180, fill=(230, 120, 100, 255), outline=OL)
    for a in range(6):
        px = 130 + a * 5.4
        d.ellipse(sc([(px - 1.5, 114 - 1.5 + abs(a - 2.5)), (px + 1.5, 114 + 1.5 + abs(a - 2.5))]), fill=WHITE)
    for k in range(3):                         # near-side legs
        bx = 136 + k * 8
        leg(d, [(bx, 144), (bx + 18 - k * 2, 162 + k), (bx + 26 - k * 4, 192)], 5.0)
    d.line(sc(spline([(160, 112), (190, 82), (214, 88)])), fill=(200, 60, 40, 255), width=lw(1.1))
    d.line(sc(spline([(158, 112), (182, 74), (200, 62)])), fill=(200, 60, 40, 255), width=lw(1.1))
    stalk_eye(d, 154, 112, 164, 88)
    stalk_eye(d, 148, 112, 152, 90)
    claw(d, 158, 158, 1.0, 0.15, big=False)
    claw(d, 166, 130, 1.4, -0.12, big=True)
    brolly(d, 64, 96, 22, BROLLY[1], tilt=-0.25)
    brolly(d, 98, 96, 24, BROLLY[0], tilt=0.12)
    brolly(d, 122, 96, 15, BROLLY[2], tilt=0.55)
    brolly(d, 80, 96, 20, BROLLY[3], tilt=-0.05, furled=True)
    bowler(d, 110, 94, 10)
    birdcage(d, 30, 88, 6)
    for x in (44, 66, 88, 110):
        ticket(d, x, 158, rnd)
    return im


def canopy_top(d, x, y, r, col):
    """An open umbrella from above: an eight-panelled scalloped disc with its ribs and the ferrule in the middle."""
    pts = []
    for k in range(16):
        a = k * math.pi / 8
        rr = r if k % 2 == 0 else r * 0.88
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr))
    d.polygon(sc(pts), fill=col, outline=OL)
    hi = tuple(min(255, c + 50) for c in col[:3]) + (255,)
    for k in range(8):
        a = k * math.pi / 4
        d.line(sc([(x, y), (x + math.cos(a) * r, y + math.sin(a) * r)]), fill=hi, width=lw(0.7))
    d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(210, 206, 200, 255), outline=OL)


def north_view(rnd):
    """From above, heading north: the trunk's lid long down the middle, the crab out of its top end with both claws
    reaching forward, the legs splayed either side, the umbrellas open on the lid seen from above."""
    im = new(); d = ImageDraw.Draw(im)
    x0, y0, x1, y1 = 74, 84, 150, 200
    for s_ in (-1, 1):                          # legs splayed
        for k in range(3):
            by = 74 + k * 11
            leg(d, [(112 + s_ * 14, by), (112 + s_ * (40 + k * 2), by - 8 + k * 4), (112 + s_ * (58 + k * 4), by + 10 + k * 8)], 4.6)
    d.polygon(sc(blob(112, 72, 24, 18, 16)), fill=RED, outline=OL)   # the cephalothorax
    for a in range(5):
        d.ellipse(sc([(100 + a * 6 - 1.5, 66 - 1.5), (100 + a * 6 + 1.5, 66 + 1.5)]), fill=WHITE)
    claw(d, 132, 48, 1.3, -math.pi / 2 + 0.12, big=True)               # the great claw, right
    claw(d, 94, 52, 1.0, -math.pi / 2 - 0.18, big=False)               # the small one, left
    for s_ in (-1, 1):
        d.line(sc(spline([(112 + s_ * 4, 56), (112 + s_ * 14, 30), (112 + s_ * 26, 14)])), fill=(200, 60, 40, 255), width=lw(1.1))
        stalk_eye(d, 112 + s_ * 4, 58, 112 + s_ * 8, 46)
    trunk_side(d, x0, y0, x1, y1, rnd)
    d = ImageDraw.Draw(im)
    canopy_top(d, 92, 112, 22, BROLLY[1])
    canopy_top(d, 136, 140, 20, BROLLY[2])
    canopy_top(d, 96, 172, 18, BROLLY[0])
    d.ellipse(sc([(120, 100), (144, 120)]), fill=(30, 30, 34, 255), outline=OL)      # the bowler from above
    d.ellipse(sc([(125, 104), (139, 116)]), fill=(44, 44, 50, 255), outline=OL)
    d.ellipse(sc([(122, 170), (140, 188)]), outline=BRASSD, width=lw(1.4))           # the birdcage from above
    for k in range(4): d.line(sc([(131, 170), (131 + math.cos(k * 0.785) * 0, 188)]) if k == 0 else sc([(122 + k * 4.5, 171), (122 + k * 4.5, 187)]), fill=BRASS, width=lw(0.6))
    d.polygon(sc(blob(112, 204, 8, 6, 10)), fill=(226, 150, 130, 255), outline=OL)   # the soft tail out the back
    for y in (100, 130, 160, 186):
        ticket(d, x0 - 2, y - 7, rnd); ticket(d, x1 + 2, y - 7, rnd)
    return im


def trunk_trophy():
    rnd = random.Random(5211)
    big = new(); d = ImageDraw.Draw(big)
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(40, 176), (184, 204)]), fill=(20, 14, 10, 110))
    big.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(big)
    # the trunk stood on end, its lid facing us
    trunk_side(d, 66, 46, 158, 192, rnd)
    d = ImageDraw.Draw(big)
    # a claw laid across the lid, the big one
    claw(d, 92, 104, 1.8, 0.0, big=True)
    # a ticket tied to its handle
    d.arc(sc([(98, 36), (126, 54)]), 180, 360, fill=OL, width=lw(3.4))
    d.arc(sc([(98, 36), (126, 54)]), 180, 360, fill=LEAD, width=lw(2.0))
    ticket(d, 124, 44, rnd)
    out = outlined(big, 0.6)
    return out.resize((256, 256), Image.LANCZOS)


def thermidor_dish():
    rnd = random.Random(5213)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 30), (124, 122)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # a hat box, striped, lid off and leaning behind
    d.ellipse(sc([(60, 6), (122, 34)]), fill=(214, 60, 90, 255), outline=OL, width=lw(1.4))
    d.ellipse(sc([(66, 10), (116, 30)]), fill=(240, 220, 200, 255))
    d.rectangle(sc([(6, 50), (118, 96)]), fill=(240, 226, 206, 255), outline=OL, width=lw(1.4))
    for k in range(8):
        d.rectangle(sc([(10 + k * 14, 50), (16 + k * 14, 96)]), fill=(214, 60, 90, 255))
    d.ellipse(sc([(6, 86), (118, 108)]), fill=(240, 226, 206, 255), outline=OL, width=lw(1.4))
    d.ellipse(sc([(6, 38), (118, 62)]), fill=(70, 40, 30, 255), outline=OL, width=lw(1.4))   # the open top, tissue inside
    d.ellipse(sc([(12, 40), (112, 60)]), fill=(250, 246, 236, 255))
    # the claw, red, cut open, the meat baked brown in it
    d.polygon(sc(blob(54, 46, 30, 12, 16)), fill=RED, outline=OL)
    d.polygon(sc([(80, 40), (110, 36), (112, 44), (82, 50)]), fill=RED, outline=OL)
    d.polygon(sc(blob(54, 44, 24, 8, 14)), fill=(232, 190, 110, 255), outline=(140, 90, 40, 255))
    for _ in range(18):
        x, y = rnd.uniform(34, 74), rnd.uniform(38, 50)
        r = rnd.uniform(1, 2.6)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice([(170, 100, 40, 255), (210, 150, 60, 255), (250, 220, 150, 255)]))
    d.ellipse(sc([(46, 40), (52, 44)]), fill=(120, 170, 80, 255))
    d.ellipse(sc([(60, 44), (64, 47)]), fill=(120, 170, 80, 255))
    return dsave(im, 'SignatureUnclaimed')


def chirashi_dish():
    rnd = random.Random(5214)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(12, 26), (124, 120)]), fill=(20, 14, 10, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # a lacquered box, black outside red inside
    d.rounded_rectangle(sc([(6, 18), (122, 112)]), radius=6 * S, fill=(30, 20, 20, 255), outline=OL, width=lw(1.4))
    d.rounded_rectangle(sc([(12, 24), (116, 106)]), radius=4 * S, fill=(150, 30, 30, 255))
    d.rectangle(sc([(16, 28), (112, 102)]), fill=(246, 244, 236, 255))
    for _ in range(120):
        x, y = rnd.uniform(18, 110), rnd.uniform(30, 100)
        d.ellipse(sc([(x - 1.2, y - 0.7), (x + 1.2, y + 0.7)]), fill=(232, 228, 216, 255))
    # everything scattered, never two of a kind
    # tail meat, pale and pink-edged, fanned
    for k in range(4):
        x = 26 + k * 9
        d.polygon(sc([(x, 40), (x + 12, 36), (x + 14, 52), (x + 2, 56)]), fill=(250, 236, 226, 255), outline=(200, 90, 70, 255))
        d.line(sc([(x + 1, 41), (x + 12, 37)]), fill=(220, 90, 70, 255), width=lw(1.4))
    # a slice of salmon-ish orange
    d.polygon(sc([(74, 34), (100, 38), (96, 50), (72, 46)]), fill=(240, 140, 80, 255), outline=OL)
    for k in range(3): d.line(sc([(78 + k * 6, 36), (75 + k * 6, 47)]), fill=(250, 200, 160, 255), width=lw(0.6))
    # a single egg yolk on a leaf
    d.polygon(sc([(84, 62), (108, 58), (100, 78)]), fill=(90, 160, 80, 255), outline=OL)
    d.ellipse(sc([(90, 62), (100, 72)]), fill=(250, 180, 40, 255), outline=OL)
    # a curl of tamago
    d.rectangle(sc([(24, 66), (44, 78)]), fill=(250, 220, 110, 255), outline=OL)
    d.line(sc([(24, 72), (44, 72)]), fill=(220, 180, 70, 255), width=lw(0.8))
    # a ticket of nori with a number
    d.rectangle(sc([(52, 64), (66, 84)]), fill=(30, 50, 34, 255), outline=OL)
    d.text(sc([(55, 68)])[0], "52", fill=(240, 230, 200, 255))
    # roe, a lemon wheel, a shiso flower, a shrimp
    for _ in range(14):
        x, y = 34 + rnd.uniform(-6, 6), 92 + rnd.uniform(-4, 4)
        d.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=(240, 90, 40, 255), outline=(150, 40, 20, 255))
    d.ellipse(sc([(70, 86), (86, 102)]), fill=(250, 230, 90, 255), outline=OL)
    for k in range(6):
        a = k * math.pi / 3
        d.line(sc([(78, 94), (78 + math.cos(a) * 6.4, 94 + math.sin(a) * 6.4)]), fill=(250, 250, 200, 255), width=lw(0.7))
    d.arc(sc([(92, 82), (110, 100)]), 200, 470, fill=(240, 130, 90, 255), width=lw(3.6))
    d.arc(sc([(92, 82), (110, 100)]), 200, 470, fill=(250, 200, 170, 255), width=lw(1.2))
    for k in range(5):
        d.ellipse(sc([(62 + k * 1.4, 46 + k * 2.6), (65 + k * 1.4, 49 + k * 2.6)]), fill=(180, 120, 200, 255))
    return dsave(im, 'SignatureUnclaimedChirashi')


if __name__ == '__main__' or True:
    e = outlined(east_view(random.Random(5200)), 0.6)
    n = outlined(north_view(random.Random(5201)), 0.6)
    save_all('Fish_Pit_Unclaimed', e, n)
    trunk_trophy().save(os.path.join(T, 'Cesspit', 'PitUnclaimedTrunk.png'))
    thermidor_dish(); chirashi_dish()
