# Round 578 of the perfect cesspit: the prism caves' great prisms, their spectrum and the surveyors' tripods
# (PitPlacesH.cs, PrismLayout).
#   GreatPrism     a tall three-sided crystal, clear and straight, white light in at one face, colours out at the other
#                  (drawn 3x3)
#   SpectrumRed/Gold/Green/Blue  a soft patch of coloured light on the floor with a few bright motes (drawn glow-shaded)
#   SurveyTripod   a brass tripod, legs weighted with stones, a lens in a collar on top and a notebook tied to one leg
#   128x128 each, drawn at 4x and brought down.
#   python art_prism578.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (18, 20, 30, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def blurred(draw_fn, blur):
    g = new(); draw_fn(ImageDraw.Draw(g))
    return g.filter(ImageFilter.GaussianBlur(blur * S))


def poly(d, pts, fill, outline=True, w=1.6):
    if outline: d.polygon(sc(pts), fill=OL); d.line(sc(pts + [pts[0]]), fill=OL, width=lw(w * 2))
    d.polygon(sc(pts), fill=fill)


def great_prism():
    rnd = random.Random(5781)
    im = new()
    # the fan of colour leaving its lower right face, under it
    cols = [(255, 80, 70), (255, 210, 70), (90, 240, 120), (90, 120, 255)]
    for k, c in enumerate(cols):
        a0 = math.radians(-4 + k * 11); a1 = math.radians(-4 + (k + 1) * 11)
        fan = [(84, 74), (84 + math.cos(a0) * 40, 74 + math.sin(a0) * 40), (84 + math.cos(a1) * 40, 74 + math.sin(a1) * 40)]
        im.alpha_composite(blurred(lambda d, fan=fan, c=c: d.polygon(sc(fan), fill=c + (200,)), 2.2))
    # the white beam coming in from the upper left
    im.alpha_composite(blurred(lambda d: d.line(sc([(0, 40), (52, 70)]), fill=(240, 248, 255, 150), width=lw(7)), 3))
    # ground glow
    im.alpha_composite(blurred(lambda d: d.ellipse(sc([(26, 92), (102, 120)]), fill=(200, 230, 255, 110)), 6))
    d = ImageDraw.Draw(im)
    # a tall three-sided crystal seen from a little above: two visible faces and a sloped top facet
    apex = (66, 2)
    L, M, R = (42, 32), (62, 40), (86, 30)
    bL, bM, bR = (40, 104), (62, 113), (88, 101)
    poly(d, [apex, L, M], (226, 240, 255, 235), w=1.4)
    poly(d, [apex, M, R], (196, 222, 250, 235), w=1.4)
    poly(d, [L, M, bM, bL], (168, 206, 244, 215))
    poly(d, [M, R, bR, bM], (130, 178, 232, 215))
    # inner light: refraction streaks running down the faces, coloured on the right face
    for k in range(5):
        x = 41 + k * 4.5
        d.line(sc([(x, 34 + k), (x + 3, 100 + k)]), fill=(250, 252, 255, 150), width=lw(1.2))
    for k, c in enumerate(cols):
        x = 68 + k * 5
        d.line(sc([(x, 36 - k), (x + 1, 104 - k * 0.5)]), fill=c + (170,), width=lw(1.6))
    # facet edges, bright
    d.line(sc([apex, M, bM]), fill=(255, 255, 255, 255), width=lw(1.2))
    d.line(sc([L, M, R]), fill=(244, 250, 255, 230), width=lw(0.9))
    # glints
    for k in range(9):
        x, y = rnd.uniform(40, 88), rnd.uniform(20, 100)
        r = rnd.uniform(0.8, 1.8)
        d.line(sc([(x - r * 2, y), (x + r * 2, y)]), fill=(255, 255, 255, 230), width=lw(0.5))
        d.line(sc([(x, y - r * 2), (x, y + r * 2)]), fill=(255, 255, 255, 230), width=lw(0.5))
    # a few broken crystals at its foot
    for x, y, h in [(30, 108, 9), (98, 106, 11), (80, 116, 6)]:
        poly(d, [(x - 3, y), (x, y - h), (x + 3, y)], (190, 220, 250, 230), w=1.0)
    save(im, 'GreatPrism')


def spectrum(name, col, seed):
    rnd = random.Random(seed)
    im = new()
    im.alpha_composite(blurred(lambda d: d.ellipse(sc([(14, 30), (114, 98)]), fill=col + (120,)), 12))
    im.alpha_composite(blurred(lambda d: d.ellipse(sc([(36, 46), (92, 82)]), fill=col + (150,)), 7))
    # a streak through it, lying with the fan
    im.alpha_composite(blurred(lambda d: d.line(sc([(22, 72), (106, 56)]), fill=tuple(min(255, c + 60) for c in col) + (150,), width=lw(6)), 4))
    d = ImageDraw.Draw(im)
    for k in range(10):
        x, y = rnd.uniform(28, 100), rnd.uniform(40, 88)
        r = rnd.uniform(0.6, 1.4)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=tuple(min(255, c + 90) for c in col) + (220,))
    save(im, name)


def tripod():
    im = new()
    im.alpha_composite(blurred(lambda d: d.ellipse(sc([(26, 98), (104, 116)]), fill=(0, 0, 0, 90)), 4))
    d = ImageDraw.Draw(im)
    BR, BRL, BRD = (196, 150, 70), (236, 200, 120), (120, 86, 36)
    head = (64, 40)
    feet = [(34, 106), (94, 104), (66, 114)]
    # stones on the feet
    for fx, fy in feet:
        d.ellipse(sc([(fx - 7, fy - 4), (fx + 7, fy + 5)]), fill=OL)
        d.ellipse(sc([(fx - 6, fy - 3), (fx + 6, fy + 4)]), fill=(120, 118, 128, 255))
        d.ellipse(sc([(fx - 4, fy - 3), (fx + 1, fy)]), fill=(160, 158, 170, 255))
    for fx, fy in feet:
        d.line(sc([head, (fx, fy - 2)]), fill=OL, width=lw(4.4))
    for fx, fy in feet:
        d.line(sc([head, (fx, fy - 2)]), fill=BR + (255,), width=lw(2.6))
        d.line(sc([(head[0] - 0.6, head[1]), (fx - 0.6, fy - 2)]), fill=BRL + (255,), width=lw(0.8))
    # the notebook in oilcloth tied to the right leg
    nb = [(80, 70), (90, 72), (88, 84), (78, 82)]
    d.polygon(sc(nb), fill=OL)
    d.polygon(sc([(81, 71), (89, 73), (87, 83), (79, 81)]), fill=(70, 82, 60, 255))
    d.line(sc([(78, 76), (90, 78)]), fill=(210, 200, 170, 255), width=lw(0.8))
    # the head plate and the lens in its collar, pointing up and right at the crystal
    d.ellipse(sc([(52, 34), (76, 46)]), fill=OL)
    d.ellipse(sc([(54, 35), (74, 45)]), fill=BRD + (255,))
    tube = [(58, 36), (82, 18), (90, 28), (66, 44)]
    d.polygon(sc(tube), fill=OL)
    d.polygon(sc([(59, 37), (82, 20), (88, 28), (66, 42)]), fill=BR + (255,))
    d.line(sc([(62, 37), (83, 21)]), fill=BRL + (255,), width=lw(1.0))
    # the lens at its end, catching the colours
    d.ellipse(sc([(80, 15), (94, 31)]), fill=OL)
    d.ellipse(sc([(82, 17), (92, 29)]), fill=(170, 210, 240, 255))
    for k, c in enumerate([(255, 90, 80), (255, 210, 80), (100, 240, 130), (100, 130, 255)]):
        d.line(sc([(83 + k * 2.2, 19), (84 + k * 2.2, 27)]), fill=c + (200,), width=lw(1.0))
    d.ellipse(sc([(83, 18), (86, 21)]), fill=(255, 255, 255, 255))
    save(im, 'SurveyTripod')


great_prism()
spectrum('SpectrumRed', (255, 80, 70), 1)
spectrum('SpectrumGold', (255, 210, 70), 2)
spectrum('SpectrumGreen', (90, 240, 120), 3)
spectrum('SpectrumBlue', (90, 120, 255), 4)
tripod()
