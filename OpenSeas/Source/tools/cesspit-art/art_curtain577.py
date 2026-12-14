# Round 577 of the perfect cesspit: the glowing curtain's great floats, parting floats and caught divers
# (PitPlacesH.cs, CurtainLayout).
#   GreatFloat     a bladder of gas as big as a boat, clear violet with a ridged crest like a sail, glowing inside, the
#                  living chain running off both ends and little zooids hanging under it (drawn 3x3)
#   PartingFloats  two old orange cork floats on a short line, tied to the last glowing link of a curtain
#   CaughtDiver    a canvas and brass diving suit hanging upright, a length of the living chain wound round and round it,
#                  its faceplate lit violet
#   128x128 each, drawn at 4x and brought down.
#   python art_curtain577.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (16, 14, 24, 255)
VIO, VIOL, VIOD = (170, 140, 255), (226, 212, 255), (96, 70, 170)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def glow(im, pts_or_box, col, r, blur, ellipse=True):
    g = new(); d = ImageDraw.Draw(g)
    if ellipse: d.ellipse(sc(pts_or_box), fill=col)
    else: d.polygon(sc(pts_or_box), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


def link(d, x, y, r=3.0, a=235):
    """One link of the living chain: a little clear bell, lit violet."""
    d.ellipse(sc([(x - r - 0.6, y - r - 0.6), (x + r + 0.6, y + r + 0.6)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=VIO + (a,))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x + r * 0.1, y - r * 0.05)]), fill=VIOL + (240,))


def chain(im, pts, r=3.0, step=5.0):
    gl = new(); gd = ImageDraw.Draw(gl)
    gd.line(sc(pts), fill=VIO + (120,), width=lw(7))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.line(sc(pts), fill=VIOD + (255,), width=lw(1.0))
    # links spaced along the polyline
    acc = 0.0
    for i in range(len(pts) - 1):
        (ax, ay), (bx, by) = pts[i], pts[i + 1]
        L = math.hypot(bx - ax, by - ay)
        t = (step - acc) if acc > 0 else 0.0
        while t <= L:
            link(d, ax + (bx - ax) * t / L, ay + (by - ay) * t / L, r)
            t += step
        acc = (acc + L) % step


def great_float():
    rnd = random.Random(5771)
    im = new()
    # the chain running off both ends, a little sag
    chain(im, [(0, 84), (10, 82), (20, 78)], 3.2, 6)
    chain(im, [(108, 78), (118, 82), (128, 84)], 3.2, 6)
    # zooids hanging under it: short strands of small links
    for k in range(7):
        x = 34 + k * 10 + rnd.uniform(-2, 2)
        L = rnd.uniform(14, 30)
        pts = [(x, 82), (x + rnd.uniform(-3, 3), 82 + L * 0.5), (x + rnd.uniform(-4, 4), 82 + L)]
        chain(im, pts, 1.6, 3.4)
    glow(im, [(12, 34), (116, 100)], VIO + (150,), 0, 10)
    # the bladder
    body = []
    for k in range(60):
        t = k / 60 * 2 * math.pi
        rx, ry = 50, 22
        y = 66 + math.sin(t) * ry * (1.0 if math.sin(t) > 0 else 1.1)
        x = 64 + math.cos(t) * rx
        if math.cos(t) > 0.6: y -= (math.cos(t) - 0.6) * 10              # the raised front end
        body.append((x, y))
    l = new(); d = ImageDraw.Draw(l)
    d.polygon(sc(body), fill=(186, 160, 250, 170))
    im.alpha_composite(l)
    d = ImageDraw.Draw(im)
    # the crest: a ridged sail along the top
    crest = [(28, 52)]
    for k in range(13):
        x = 30 + k * 5.5
        crest.append((x, 44 - 16 * math.sin((k + 0.5) / 13 * math.pi) + (2 if k % 2 else -1)))
    crest.append((102, 52))
    cl = new(); cd = ImageDraw.Draw(cl)
    cd.polygon(sc(crest + [(100, 58), (30, 58)]), fill=(210, 150, 230, 200))
    for k in range(1, 14):
        x = crest[k][0]
        cd.line(sc([(x, 56), crest[k]]), fill=(150, 90, 190, 220), width=lw(0.8))
    im.alpha_composite(cl)
    d = ImageDraw.Draw(im)
    d.line(sc(crest), fill=OL, width=lw(1.2))
    # the inner light, the shine, the outline
    glow(im, [(40, 58), (92, 82)], (240, 228, 255, 200), 0, 6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=lw(1.4))
    d.arc(sc([(26, 48), (100, 82)]), 200, 260, fill=(255, 255, 255, 220), width=lw(2.0))
    for k in range(5):                                                                           # faint veins
        x = 36 + k * 13
        d.line(sc([(x, 60), (x + 4, 84)]), fill=(150, 120, 230, 160), width=lw(0.6))
    save(im, 'GreatFloat')


def cork(d, x, y, rx, ry, a):
    """An old orange cork float, a little tilted, with two dark bands where the paint wore through."""
    pts = []
    for k in range(40):
        t = k / 40 * 2 * math.pi
        px, py = math.cos(t) * rx, math.sin(t) * ry
        ca, sa = math.cos(a), math.sin(a)
        pts.append((x + px * ca - py * sa, y + px * sa + py * ca))
    d.polygon(sc(pts), fill=(222, 120, 50, 255), outline=OL, width=lw(1.2))
    for f in (-0.45, 0.45):
        ca, sa = math.cos(a), math.sin(a)
        bx, by = x + f * rx * ca, y + f * rx * sa
        d.line(sc([(bx - ry * 0.9 * -sa, by - ry * 0.9 * ca), (bx + ry * 0.9 * -sa, by + ry * 0.9 * ca)]), fill=(150, 92, 52, 255), width=lw(2.2))
    d.ellipse(sc([(x - rx * 0.4, y - ry * 0.7), (x, y - ry * 0.2)]), fill=(250, 186, 120, 220))


def parting_floats():
    im = new()
    # the last links of the curtain, coming down from the top edge
    chain(im, [(30, 0), (34, 18), (36, 40), (38, 58)], 3.4, 6)
    d = ImageDraw.Draw(im)
    # the line tied round the last link, out to the two floats
    rope = [(38, 60), (56, 66), (74, 62), (90, 74), (100, 90)]
    d.line(sc(rope), fill=(60, 50, 40, 255), width=lw(2.6), joint='curve')
    d.line(sc(rope), fill=(196, 176, 130, 255), width=lw(1.4), joint='curve')
    d.ellipse(sc([(34, 56), (42, 64)]), outline=(196, 176, 130, 255), width=lw(1.4))
    cork(d, 74, 60, 14, 9, -0.25)
    cork(d, 98, 90, 14, 9, 0.5)
    save(im, 'PartingFloats')


def caught_diver():
    rnd = random.Random(5773)
    im = new()
    d = ImageDraw.Draw(im)
    CAN, CAND = (150, 140, 116, 255), (100, 92, 74, 255)
    BR, BRD, BRL = (190, 146, 70, 255), (120, 86, 36, 255), (236, 200, 120, 255)
    # boots, legs, body, arms of canvas, hanging limp
    d.rounded_rectangle(sc([(44, 98), (58, 118)]), 3 * S, fill=(70, 62, 58, 255), outline=OL, width=lw(1.2))
    d.rounded_rectangle(sc([(68, 98), (82, 118)]), 3 * S, fill=(70, 62, 58, 255), outline=OL, width=lw(1.2))
    d.polygon(sc([(46, 66), (58, 66), (60, 100), (44, 100)]), fill=CAN, outline=OL)
    d.polygon(sc([(68, 66), (80, 66), (82, 100), (66, 100)]), fill=CAN, outline=OL)
    d.rounded_rectangle(sc([(40, 40), (86, 74)]), 8 * S, fill=CAN, outline=OL, width=lw(1.4))
    d.polygon(sc([(40, 44), (30, 60), (28, 84), (36, 86), (40, 64)]), fill=CAN, outline=OL)
    d.polygon(sc([(86, 44), (96, 60), (98, 84), (90, 86), (86, 64)]), fill=CAN, outline=OL)
    d.ellipse(sc([(26, 82), (38, 92)]), fill=(80, 70, 60, 255), outline=OL, width=lw(1.0))
    d.ellipse(sc([(88, 82), (100, 92)]), fill=(80, 70, 60, 255), outline=OL, width=lw(1.0))
    for k in range(8):                                                                             # canvas creases
        x = rnd.uniform(44, 82); y = rnd.uniform(46, 96)
        d.line(sc([(x, y), (x + rnd.uniform(-4, 4), y + rnd.uniform(3, 6))]), fill=CAND, width=lw(0.8))
    # the weight belt with its lead weights, the pouch
    d.rectangle(sc([(40, 70), (86, 76)]), fill=(60, 50, 40, 255), outline=OL, width=lw(0.8))
    for x in (44, 56, 70):
        d.rectangle(sc([(x, 68), (x + 8, 78)]), fill=(96, 100, 108, 255), outline=OL, width=lw(0.8))
    d.rounded_rectangle(sc([(78, 74), (88, 84)]), 2 * S, fill=(110, 80, 50, 255), outline=OL, width=lw(0.8))
    # the corselet and the helmet, brass
    d.polygon(sc([(38, 42), (88, 42), (80, 32), (46, 32)]), fill=BR, outline=OL)
    for x in (44, 54, 72, 82): d.ellipse(sc([(x - 1.2, 38), (x + 1.2, 40.4)]), fill=BRL)
    d.ellipse(sc([(44, 4), (82, 40)]), fill=BR, outline=OL, width=lw(1.4))
    d.arc(sc([(48, 8), (78, 36)]), 200, 280, fill=BRL, width=lw(2.0))
    # the faceplate, lit violet from outside
    d.ellipse(sc([(52, 13), (74, 33)]), fill=BRD, outline=OL, width=lw(1.0))
    d.ellipse(sc([(55, 16), (71, 30)]), fill=(70, 50, 120, 255))
    glow(im, [(55, 16), (71, 30)], VIOL + (200,), 0, 2)
    d = ImageDraw.Draw(im)
    d.line(sc([(63, 16), (63, 30)]), fill=BRD, width=lw(1.0)); d.line(sc([(55, 23), (71, 23)]), fill=BRD, width=lw(1.0))
    for (x, y) in ((44, 22), (82, 22)): d.ellipse(sc([(x - 4, y - 4), (x + 4, y + 4)]), fill=BRD, outline=OL, width=lw(0.8))
    # the living chain wound round and round it, from the curtain above to the floor below
    pts = [(70, 0), (66, 6)]
    for k in range(5):
        y = 30 + k * 18
        pts += [(98 if k % 2 == 0 else 28, y), (28 if k % 2 == 0 else 98, y + 9)]
    pts += [(60, 124), (52, 128)]
    chain(im, pts, 2.8, 5)
    save(im, 'CaughtDiver')


great_float()
parting_floats()
caught_diver()
print('ok')
