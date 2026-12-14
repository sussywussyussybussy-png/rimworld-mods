# Round 345 of the perfect cesspit: the lighthouse keepers' lobster pots on the sea floor off the island, three ways
# (Graphic_Random, 128x128).
#   LobsterPots/LobsterPotsA.png  two willow creels on one rope, a float painted in the light's red and white.
#   LobsterPots/LobsterPotsB.png  one creel with its stone in it and the float line coiled by it.
#   LobsterPots/LobsterPotsC.png  a creel stove in on its side, a red lobster walking out of it, and a sound one by it.
#   python art_lobsterpots.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'LobsterPots')
S = 4
OL = (40, 30, 20, 255)
WK, WKH, WKD = (178, 140, 84, 255), (218, 186, 124, 255), (118, 86, 46, 255)
ROPE, ROPED = (190, 172, 132, 255), (130, 114, 84, 255)
RED, WHITE = (198, 52, 44, 255), (240, 236, 226, 255)
LOB, LOBD = (200, 64, 40, 255), (140, 36, 24, 255)
STONE = (128, 126, 120, 255)
SH = (0, 0, 0, 46)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def creel(d, x, y, r, stone=False):
    # a domed willow pot from above: rings of withies round a funnel mouth in the top
    d.ellipse(sc([(x - r + 2, y - r + 3), (x + r + 2, y + r + 3)]), fill=SH)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=WK, outline=OL, width=int(2 * S))
    for k in range(12):
        a = k * math.pi / 6
        d.line(sc([(x + math.cos(a) * r * 0.36, y + math.sin(a) * r * 0.36), (x + math.cos(a) * (r - 1.2), y + math.sin(a) * (r - 1.2))]), fill=WKD, width=int(1.3 * S))
    for f in (0.62, 0.84):
        d.ellipse(sc([(x - r * f, y - r * f), (x + r * f, y + r * f)]), outline=WKD, width=int(1.1 * S))
    d.arc(sc([(x - r + 2.5, y - r + 2.5), (x + r - 2.5, y + r - 2.5)]), 200, 290, fill=WKH, width=int(1.6 * S))
    m = r * 0.34
    d.ellipse(sc([(x - m, y - m), (x + m, y + m)]), fill=(52, 40, 26, 255), outline=OL, width=int(1.4 * S))
    if stone: d.ellipse(sc([(x - m * 0.6, y - m * 0.4), (x + m * 0.5, y + m * 0.5)]), fill=STONE, outline=OL, width=S)


def rope(d, pts):
    d.line(sc(pts), fill=OL, width=int(3.4 * S), joint='curve')
    d.line(sc(pts), fill=ROPE, width=int(1.8 * S), joint='curve')


def flt(d, x, y, r=7):
    # a cork float painted in the light's bands
    d.ellipse(sc([(x - r + 1.5, y - r + 2), (x + r + 1.5, y + r + 2)]), fill=SH)
    d.pieslice(sc([(x - r, y - r), (x + r, y + r)]), 90, 270, fill=RED)
    d.pieslice(sc([(x - r, y - r), (x + r, y + r)]), 270, 450, fill=WHITE)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=OL, width=int(1.8 * S))
    d.line(sc([(x, y - r), (x, y + r)]), fill=OL, width=int(1.2 * S))


def coil(d, x, y, r):
    for k in range(3):
        rr = r - k * 2.6
        d.ellipse(sc([(x - rr, y - rr * 0.7), (x + rr, y + rr * 0.7)]), outline=OL, width=int(3 * S))
        d.ellipse(sc([(x - rr, y - rr * 0.7), (x + rr, y + rr * 0.7)]), outline=ROPE, width=int(1.5 * S))


def lobster(d, x, y, a):
    c, s = math.cos(a), math.sin(a)
    def P(u, v): return (x + u * c - v * s, y + u * s + v * c)
    body = [P(-14, -3.4), P(-6, -5), P(4, -5.5), P(10, -3), P(10, 3), P(4, 5.5), P(-6, 5), P(-14, 3.4)]
    for side in (-1, 1):
        for k in range(3):
            d.line(sc([P(-2 + k * 4, side * 5), P(-4 + k * 4, side * 10)]), fill=OL, width=int(1.6 * S))
        d.line(sc([P(8, side * 3), P(15, side * 8), P(19, side * 7)]), fill=OL, width=int(3.2 * S), joint='curve')
        claw = [P(18, side * 4), P(26, side * 5), P(27, side * 9), P(19, side * 11)]
        d.polygon(sc(claw), fill=LOB, outline=OL)
        d.line(sc(claw + [claw[0]]), fill=OL, width=int(1.4 * S))
        d.line(sc([P(10, side * 1.5), P(30, side * 14)]), fill=LOBD, width=S)
    d.polygon(sc(body), fill=LOB, outline=OL)
    d.line(sc(body + [body[0]]), fill=OL, width=int(1.6 * S))
    for u in (-10, -6, -2):
        d.line(sc([P(u, -4.6), P(u, 4.6)]), fill=LOBD, width=S)
    d.polygon(sc([P(-14, -3.4), P(-19, -6), P(-19, 6), P(-14, 3.4)]), fill=LOBD, outline=OL)


im, d = new()
rope(d, [(36, 70), (52, 60), (72, 74), (88, 62)])
rope(d, [(88, 62), (98, 48), (106, 40)])
creel(d, 34, 72, 19, stone=True)
creel(d, 82, 70, 17)
flt(d, 106, 36)
save(im, 'LobsterPotsA')

im, d = new()
coil(d, 92, 86, 13)
rope(d, [(62, 60), (78, 78), (86, 84)])
creel(d, 54, 58, 24, stone=True)
flt(d, 26, 94, 7)
rope(d, [(32, 92), (48, 80), (52, 70)])
save(im, 'LobsterPotsB')

im, d = new()
creel(d, 86, 52, 17)
# the stove-in one, on its side: an oval of broken withies, the mouth gaping
d.ellipse(sc([(22 + 2, 56 + 3), (66 + 2, 92 + 3)]), fill=SH)
d.ellipse(sc([(22, 56), (66, 92)]), fill=WK, outline=OL, width=int(2 * S))
for k in range(7):
    xx = 27 + k * 5.6
    d.line(sc([(xx, 59), (xx + 1, 89)]), fill=WKD, width=int(1.3 * S))
d.polygon(sc([(46, 64), (58, 70), (52, 84), (40, 80)]), fill=(52, 40, 26, 255), outline=OL)
for (a, b) in (((46, 64), (40, 54)), ((58, 70), (66, 64)), ((52, 84), (56, 96))):
    d.line(sc([a, b]), fill=OL, width=int(2.6 * S)); d.line(sc([a, b]), fill=WKH, width=int(1.2 * S))
lobster(d, 80, 94, -0.35)
save(im, 'LobsterPotsC')
print('ok')
