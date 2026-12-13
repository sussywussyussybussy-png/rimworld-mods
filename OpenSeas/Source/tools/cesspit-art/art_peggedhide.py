# Round 290 of the perfect cesspit: hides pegged out to cure on the brine lake's salt flats, three ways
# (Graphic_Random). 1x1.
#   PeggedHide/PeggedHideA.png  one hide stretched flesh side up on pegs and cords, salt rubbed into it.
#   PeggedHide/PeggedHideB.png  a hide half salted, the tanner's two-handled scraper laid by it.
#   PeggedHide/PeggedHideC.png  two smaller hides pegged side by side, a sack of salt slumped at their head.
#   python art_peggedhide.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'PeggedHide')
S = 4
OL = (36, 26, 20, 255)
HIDE, HIDE2, HIDE3 = (214, 182, 144, 255), (182, 146, 108, 255), (236, 214, 184, 255)
FUR = (120, 84, 56, 255)
SALT, SALT2 = (250, 250, 246, 255), (214, 218, 222, 255)
PEG, PEG2 = (150, 112, 70, 255), (104, 74, 44, 255)
CORD = (200, 180, 130, 255)
IRON = (110, 112, 120, 255)
SACK, SACK2 = (196, 172, 120, 255), (156, 132, 86, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def hide(d, rnd, cx, cy, w, h, salt=1.0):
    # a hide spread out: a body with four leg flaps and a neck, flesh side up, a rim of fur showing at its edge
    pts = [(-0.5, -0.6), (-0.2, -0.75), (0, -1.0), (0.2, -0.75), (0.5, -0.6), (0.95, -0.85), (0.7, -0.35),
           (0.55, 0.3), (0.9, 0.85), (0.4, 0.62), (0, 0.8), (-0.4, 0.62), (-0.9, 0.85), (-0.55, 0.3), (-0.7, -0.35), (-0.95, -0.85)]
    pts = [(cx + x * w / 2 * rnd.uniform(0.94, 1.04), cy + y * h / 2 * rnd.uniform(0.94, 1.04)) for x, y in pts]
    pegs = [pts[2], pts[5], pts[8], pts[10], pts[12], pts[15]]
    for (x, y) in pegs:
        ox, oy = x + (x - cx) * 0.18, y + (y - cy) * 0.18
        d.line(sc([(x, y), (ox, oy)]), fill=CORD, width=int(1.4 * S))
    d.polygon(sc(pts), fill=FUR, outline=OL, width=int(1.8 * S))
    inner = [(cx + (x - cx) * 0.9, cy + (y - cy) * 0.9) for x, y in pts]
    d.polygon(sc(inner), fill=HIDE)
    d.ellipse(sc([(cx - w * 0.25, cy - h * 0.3), (cx + w * 0.1, cy)]), fill=HIDE3)
    d.line(sc([(cx, cy - h * 0.4), (cx, cy + h * 0.3)]), fill=HIDE2, width=int(1.4 * S))
    for k in range(int(40 * salt)):
        x, y = cx + rnd.uniform(-w * 0.35, w * 0.35), cy + rnd.uniform(-h * 0.35, h * 0.35) - (0 if salt >= 1 else h * 0.12)
        r = rnd.uniform(0.8, 1.8)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SALT if k % 3 else SALT2)
    for (x, y) in pegs:
        ox, oy = x + (x - cx) * 0.18, y + (y - cy) * 0.18
        d.ellipse(sc([(ox - 2.6, oy - 2.6), (ox + 2.6, oy + 2.6)]), fill=PEG, outline=OL, width=int(1 * S))
        d.ellipse(sc([(ox - 1, oy - 1), (ox + 1, oy + 1)]), fill=PEG2)


def a():
    im, d = new()
    hide(d, random.Random(1), 64, 64, 84, 80)
    return im


def b():
    im, d = new()
    hide(d, random.Random(2), 56, 60, 74, 74, salt=0.5)
    # the scraper: a curved blade between two handles
    d.arc(sc([(80, 84), (118, 112)]), 200, 340, fill=OL, width=int(4.4 * S))
    d.arc(sc([(80, 84), (118, 112)]), 200, 340, fill=IRON, width=int(2.6 * S))
    for (x, y) in ((80, 96), (118, 96)):
        d.rounded_rectangle(sc([(x - 3, y - 2), (x + 3, y + 12)]), 2 * S, fill=PEG, outline=OL, width=int(1.2 * S))
    return im


def c():
    im, d = new()
    hide(d, random.Random(3), 40, 72, 48, 58)
    hide(d, random.Random(4), 90, 72, 46, 56)
    # a sack of salt slumped at their head, spilling
    d.ellipse(sc([(52, 14), (80, 40)]), fill=SACK, outline=OL, width=int(1.6 * S))
    d.polygon(sc([(60, 18), (72, 18), (68, 10), (64, 10)]), fill=SACK2, outline=OL, width=int(1.2 * S))
    d.line(sc([(60, 18), (72, 18)]), fill=CORD, width=int(1.6 * S))
    for k in range(10):
        x, y = 74 + k * 1.6, 36 + (k % 3) * 1.4
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=SALT)
    return im


save(a(), 'PeggedHideA')
save(b(), 'PeggedHideB')
save(c(), 'PeggedHideC')
print('ok')
