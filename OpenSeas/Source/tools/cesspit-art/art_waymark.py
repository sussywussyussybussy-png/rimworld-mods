# Round 257 of the perfect cesspit: the aurora watchers' waymarks, three ways (Graphic_Random). 1x1.
#   Waymark/WaymarkA.png  a figure of stacked slate slabs, legs apart, a long slab across for arms, a head stone on top.
#   Waymark/WaymarkB.png  a smaller one, one arm longer than the other to point the way, a strip of fur tied to it.
#   Waymark/WaymarkC.png  a figure gone over in a storm and stood half up again, rime on its stones, a white fox sniffing at it.
#   python art_waymark.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Waymark')
S = 4
OL = (24, 26, 34, 255)
SL, SL2, SL3 = (92, 100, 114, 255), (66, 72, 86, 255), (128, 138, 152, 255)
RIME = (226, 240, 246, 255)
GLOW = (150, 240, 196, 255)
SHADOW = (10, 16, 26, 90)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def slab(d, x0, y0, x1, y1, rnd, rime=False):
    j = lambda: rnd.uniform(-1.2, 1.2)
    pts = [(x0 + j(), y0 + j()), (x1 + j(), y0 + j()), (x1 + j(), y1 + j()), (x0 + j(), y1 + j())]
    d.polygon(sc(pts), fill=SL, outline=OL, width=int(1.8 * S))
    d.line(sc([(x0 + 1.4, y0 + 1.4), (x1 - 1.4, y0 + 1.4)]), fill=SL3, width=int(1.4 * S))
    d.line(sc([(x0 + 1.6, y1 - 1.4), (x1 - 1.6, y1 - 1.4)]), fill=SL2, width=int(1.2 * S))
    if rime:
        d.line(sc([(x0 + 1, y0 + 0.6), (x0 + (x1 - x0) * 0.6, y0 + 0.6)]), fill=RIME, width=int(1.8 * S))


def figure(d, rnd, x, y, h=1.0, arm_l=24, arm_r=24, rime=False):
    d.ellipse(sc([(x - 30 * h, y - 4), (x + 30 * h, y + 8)]), fill=SHADOW)
    # two legs, a hip slab, a body stone, the arm slab, the head
    slab(d, x - 14 * h, y - 26 * h, x - 5 * h, y, rnd, rime)
    slab(d, x + 5 * h, y - 26 * h, x + 14 * h, y, rnd, rime)
    slab(d, x - 17 * h, y - 34 * h, x + 17 * h, y - 25 * h, rnd, rime)
    slab(d, x - 9 * h, y - 50 * h, x + 9 * h, y - 34 * h, rnd, rime)
    slab(d, x - arm_l * h, y - 58 * h, x + arm_r * h, y - 50 * h, rnd, rime)
    slab(d, x - 7 * h, y - 70 * h, x + 7 * h, y - 58 * h, rnd, rime)
    # the green rubbed into one notch on the body stone, as on the tally stones
    d.line(sc([(x - 4 * h, y - 42 * h), (x + 4 * h, y - 42 * h)]), fill=GLOW, width=int(1.6 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    figure(d, random.Random(3), 64, 112, 1.0, 26, 26)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    figure(d, random.Random(6), 56, 112, 0.86, 16, 44)
    # a strip of fur tied to the end of the long arm, blowing
    x, y = 56 + 40 * 0.86, 112 - 54 * 0.86
    d.polygon(sc([(x - 3, y - 1), (x + 3, y - 1), (x + 8, y + 10), (x + 10, y + 20), (x + 5, y + 21), (x + 2, y + 11), (x - 3, y + 4)]), fill=(196, 170, 130, 255), outline=OL, width=int(1.4 * S))
    d.line(sc([(x, y + 3), (x + 6, y + 16)]), fill=(150, 124, 90, 255), width=int(1.2 * S))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(11)
    d.ellipse(sc([(20, 104), (110, 118)]), fill=SHADOW)
    # the legs and hips still standing, the rest fallen beside, the head stone stood back on the hips
    slab(d, 28, 86, 37, 112, rnd, True)
    slab(d, 45, 86, 54, 112, rnd, True)
    slab(d, 25, 78, 57, 87, rnd, True)
    slab(d, 34, 66, 48, 78, rnd, True)
    slab(d, 62, 102, 104, 110, rnd, True)
    slab(d, 70, 92, 86, 102, rnd, True)
    # a fox, white, sniffing at the fallen stones
    F, F2 = (236, 240, 244, 255), (200, 210, 220, 255)
    d.ellipse(sc([(88, 80), (112, 92)]), fill=F, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(106, 72), (124, 88)]), fill=F, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(116, 72), (124, 80)]), fill=(255, 255, 255, 255))
    d.ellipse(sc([(78, 82), (92, 92)]), fill=F, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(80, 84), (70, 90), (80, 90)]), fill=F, outline=OL, width=int(1.2 * S))
    d.polygon(sc([(84, 83), (82, 76), (88, 82)]), fill=F, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(69, 88), (72, 91)]), fill=OL)
    d.ellipse(sc([(81, 85), (83, 87)]), fill=OL)
    for lx in (92, 98, 104, 108):
        d.line(sc([(lx, 90), (lx, 98)]), fill=OL, width=int(2.6 * S))
        d.line(sc([(lx, 90), (lx, 97)]), fill=F2, width=int(1.2 * S))
    return im


save(a(), 'WaymarkA')
save(b(), 'WaymarkB')
save(c(), 'WaymarkC')
print('ok')
