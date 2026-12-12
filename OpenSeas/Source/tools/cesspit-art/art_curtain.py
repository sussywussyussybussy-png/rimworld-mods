# Round 181 of the perfect cesspit: the glowing curtain catches what sinks through it from far above. 128x128 each.
#   CaughtCrate.png     (1x1, drawn at 1.4) a cargo crate come down from the ships above, a length of living chain
#                       wrapped round it where it sank through the curtain, the little animals still glowing violet.
#   CrustedBottles.png  (1x1, drawn at 1.3) wine bottles spilled out of the crate, lying in the silt crusted with pale
#                       growth, corks still in and wax over them, one standing.
#   python art_curtain.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (22, 18, 26, 255)
WOOD, WOOD2, WOOD3 = (128, 98, 66, 255), (94, 70, 46, 255), (156, 124, 88, 255)
VIO, VIO2, VIO3 = (170, 110, 255, 255), (120, 70, 210, 255), (230, 200, 255, 255)
GLASS, GLASS2, GLASS3 = (44, 84, 56, 255), (30, 60, 40, 255), (110, 160, 120, 255)
CRUST, CRUST2 = (210, 206, 190, 255), (170, 166, 150, 255)
WAX = (150, 40, 40, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def glow(im, pts, r, col):
    g = Image.new('RGBA', im.size, (0, 0, 0, 0))
    gd = ImageDraw.Draw(g)
    for x, y in pts:
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * 0.7 * S)))


def chain(d, pts):
    for i, (x, y) in enumerate(pts):
        r = 3.6 if i % 2 == 0 else 2.8
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=VIO if i % 2 == 0 else VIO2, outline=OL, width=int(1.4 * S))
        d.ellipse(sc([(x - r * 0.4, y - r * 0.5), (x + r * 0.1, y - r * 0.05)]), fill=VIO3)


# ---------------------------------------------------------------- the caught crate
im, d = canvas()
d.ellipse(sc([(12, 100), (116, 122)]), fill=(14, 10, 20, 110))
# the crate in three-quarter view: front face and top
front = [(20, 54), (90, 58), (88, 112), (22, 110)]
top = [(20, 54), (44, 34), (112, 38), (90, 58)]
side = [(90, 58), (112, 38), (110, 92), (88, 112)]
d.polygon(sc(front), fill=WOOD, outline=OL, width=3 * S)
d.polygon(sc(top), fill=WOOD3, outline=OL, width=3 * S)
d.polygon(sc(side), fill=WOOD2, outline=OL, width=3 * S)
for t in (0.33, 0.66):                                                                          # the planks
    d.line(sc([(20 + 1, 54 + (110 - 54) * t), (90 - 1, 58 + (112 - 58) * t)]), fill=WOOD2, width=int(1.6 * S))
    d.line(sc([(20 + 24 * t + 2, 54 - 20 * t), (90 + 22 * t - 2, 58 - 20 * t)]), fill=WOOD2, width=int(1.4 * S))
d.line(sc([(22, 60), (86, 108)]), fill=WOOD2, width=int(3 * S))                                  # the brace
d.text((40 * S, 70 * S), '', fill=OL)
d.rectangle(sc([(34, 66), (58, 80)]), outline=(60, 44, 30, 255), width=int(1.4 * S))            # a stencilled mark, half gone
d.line(sc([(38, 73), (54, 73)]), fill=(60, 44, 30, 255), width=int(1.4 * S))
# the living chain wound round it
loop = [(4, 70), (12, 64), (20, 62), (30, 64), (40, 66), (50, 68), (60, 70), (70, 72), (80, 74), (90, 72), (98, 66), (106, 58), (112, 50), (114, 40), (108, 32),
        (98, 30), (86, 34), (74, 38), (62, 42), (50, 44), (40, 42), (34, 34), (32, 22), (36, 12), (40, 4)]
glow(im, loop, 6, (170, 110, 255, 120))
d = ImageDraw.Draw(im)
chain(d, loop)
save(im, 'CaughtCrate')

# ---------------------------------------------------------------- the crusted bottles
im, d = canvas()
rnd = random.Random(3)
d.ellipse(sc([(8, 86), (120, 118)]), fill=(14, 10, 20, 90))


def lying(cx, cy, ang, ln=58, w=13):
    ca, sa = math.cos(ang), math.sin(ang)
    def P(u, v): return (cx + u * ca - v * sa, cy + u * sa + v * ca)
    body = [P(-ln / 2, -w), P(ln * 0.15, -w), P(ln * 0.3, -w * 0.4), P(ln / 2, -w * 0.35), P(ln / 2, w * 0.35), P(ln * 0.3, w * 0.4), P(ln * 0.15, w), P(-ln / 2, w)]
    d.polygon(sc(body), fill=GLASS, outline=OL, width=3 * S)
    d.polygon(sc([P(-ln / 2, w * 0.2), P(ln * 0.15, w * 0.2), P(ln * 0.15, w), P(-ln / 2, w)]), fill=GLASS2)
    d.line(sc([P(-ln / 2 + 4, -w * 0.55), P(ln * 0.1, -w * 0.55)]), fill=GLASS3, width=int(2 * S))
    d.polygon(sc([P(ln / 2 - 6, -w * 0.45), P(ln / 2 + 2, -w * 0.45), P(ln / 2 + 2, w * 0.45), P(ln / 2 - 6, w * 0.45)]), fill=WAX, outline=OL, width=2 * S)
    for k in range(6):                                                                          # the pale crust
        u, v = rnd.uniform(-ln / 2 + 4, ln * 0.12), rnd.uniform(-w * 0.8, w * 0.8)
        x, y = P(u, v); r = rnd.uniform(2.5, 4.5)
        d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(CRUST, CRUST2)[k % 2])
    d.polygon(sc(body), outline=OL, width=3 * S)


lying(44, 96, math.radians(-12))
lying(76, 82, math.radians(200), ln=52, w=12)
# the one standing
d.rectangle(sc([(84, 40), (108, 104)]), fill=GLASS, outline=OL, width=3 * S)
d.rectangle(sc([(98, 42), (106, 102)]), fill=GLASS2)
d.polygon(sc([(84, 40), (90, 26), (102, 26), (108, 40)]), fill=GLASS, outline=OL, width=3 * S)
d.rectangle(sc([(90, 10), (102, 28)]), fill=GLASS, outline=OL, width=3 * S)
d.rectangle(sc([(89, 6), (103, 16)]), fill=WAX, outline=OL, width=2 * S)
d.line(sc([(89, 46), (89, 96)]), fill=GLASS3, width=int(2 * S))
for k in range(7):
    x, y, r = rnd.uniform(86, 106), rnd.uniform(56, 100), rnd.uniform(2.5, 4.5)
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(CRUST, CRUST2)[k % 2])
d.rectangle(sc([(84, 40), (108, 104)]), outline=OL, width=3 * S)
save(im, 'CrustedBottles')
print('ok')
