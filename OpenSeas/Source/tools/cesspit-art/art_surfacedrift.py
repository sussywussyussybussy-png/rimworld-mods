# Round 227 of the perfect cesspit: drift on the surface, seen from beneath in the upside-down sea (Graphic_Random). 1x1.
#   SurfaceDrift/SurfaceDriftA.png  a branch of driftwood floating, barnacles under it, weed hanging down off it.
#   SurfaceDrift/SurfaceDriftB.png  a corked bottle floating neck-up, a rolled letter in it.
#   SurfaceDrift/SurfaceDriftC.png  a wooden decoy duck from below, its weight cord hanging down to a lead sinker.
#   SurfaceDrift/SurfaceDriftD.png  a red and white fishing float, the line hanging down to a hook with a worm on it.
#   python art_surfacedrift.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SurfaceDrift')
S = 4
OL = (24, 40, 50, 255)
RIPPLE = (230, 246, 250, 200)
WOOD, WOOD2, WOOD3 = (160, 140, 112, 255), (122, 104, 80, 255), (190, 176, 150, 255)
BARN = (220, 214, 196, 255)
WEED, WEED2 = (70, 140, 70, 255), (46, 104, 52, 255)
GLASS, GLASS2 = (110, 170, 120, 200), (190, 230, 200, 230)
CORK = (170, 120, 76, 255)
PAPER = (240, 228, 196, 255)
DECOY, DECOY2, DECOY3 = (130, 92, 60, 255), (96, 66, 42, 255), (60, 110, 80, 255)
LEAD = (120, 124, 134, 255)
LINE = (236, 236, 236, 255)
FRED, FWHITE = (210, 56, 50, 255), (244, 244, 240, 255)
HOOK = (176, 180, 190, 255)
WORM = (214, 120, 120, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def ripples(d, cx, cy, rx, ry):
    for k in (1.0, 1.25):
        d.ellipse(sc([(cx - rx * k, cy - ry * k), (cx + rx * k, cy + ry * k)]), outline=RIPPLE, width=int(1.2 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    ripples(d, 64, 46, 50, 16)
    # weed hanging down off it
    rnd = random.Random(3)
    for k in range(6):
        x = 30 + k * 12 + rnd.uniform(-3, 3)
        pts = [(x + math.sin(j * 0.9 + k) * 3, 50 + j * 9) for j in range(int(rnd.uniform(5, 8)))]
        d.line(sc(pts), fill=OL, width=int(4.2 * S))
        d.line(sc(pts), fill=WEED if k % 2 else WEED2, width=int(2.4 * S))
    # the branch
    d.polygon(sc([(12, 44), (60, 38), (104, 40), (118, 46), (104, 52), (60, 52), (14, 50)]), fill=WOOD, outline=OL, width=int(2 * S))
    d.polygon(sc([(72, 40), (90, 26), (96, 28), (82, 42)]), fill=WOOD, outline=OL, width=int(1.6 * S))
    d.line(sc([(20, 47), (100, 46)]), fill=WOOD2, width=int(1.4 * S))
    d.line(sc([(30, 42), (80, 41)]), fill=WOOD3, width=int(1 * S))
    for x in (36, 48, 66, 84, 96):
        d.polygon(sc([(x - 3, 52), (x + 3, 52), (x, 57)]), fill=BARN, outline=OL, width=int(1 * S))
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    ripples(d, 64, 40, 26, 10)
    # bottle hanging neck-up, mostly under: body below the surface, the neck through it
    d.rounded_rectangle(sc([(50, 46), (78, 96)]), 9 * S, fill=GLASS, outline=OL, width=int(2 * S))
    d.polygon(sc([(56, 48), (72, 48), (68, 32), (60, 32)]), fill=GLASS, outline=OL, width=int(2 * S))
    d.rectangle(sc([(59, 24), (69, 33)]), fill=CORK, outline=OL, width=int(1.6 * S))
    d.rounded_rectangle(sc([(57, 56), (71, 88)]), 3 * S, fill=PAPER, outline=OL, width=int(1.2 * S))   # the letter
    d.line(sc([(60, 62), (60, 84)]), fill=(150, 120, 100, 255), width=int(1 * S))
    d.line(sc([(54, 50), (54, 88)]), fill=GLASS2, width=int(2 * S))
    d.line(sc([(40, 40), (88, 40)]), fill=RIPPLE, width=int(1.4 * S))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    ripples(d, 64, 46, 40, 16)
    # the cord down to the sinker
    d.line(sc([(64, 54), (66, 80), (63, 100)]), fill=OL, width=int(2.4 * S))
    d.line(sc([(64, 54), (66, 80), (63, 100)]), fill=LINE, width=int(1 * S))
    d.polygon(sc([(58, 100), (68, 100), (66, 112), (60, 112)]), fill=LEAD, outline=OL, width=int(1.4 * S))
    # the decoy, seen from below: a flat-bottomed wooden hull, the head showing past the front
    d.ellipse(sc([(30, 34), (94, 58)]), fill=DECOY, outline=OL, width=int(2.2 * S))
    d.ellipse(sc([(38, 38), (86, 54)]), fill=DECOY2)
    d.line(sc([(40, 46), (84, 46)]), fill=DECOY, width=int(1.4 * S))                # the keel strip
    d.ellipse(sc([(90, 34), (108, 48)]), fill=DECOY3, outline=OL, width=int(1.8 * S))   # head, green like a drake's
    d.polygon(sc([(106, 40), (116, 42), (106, 45)]), fill=(214, 170, 60, 255), outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(61, 51), (67, 57)]), fill=LEAD, outline=OL, width=int(1 * S))     # the eye-screw
    return im


def dd():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    ripples(d, 64, 34, 20, 8)
    # the float, half under
    d.ellipse(sc([(54, 22), (74, 46)]), fill=FWHITE, outline=OL, width=int(1.8 * S))
    d.chord(sc([(54, 22), (74, 46)]), 180, 360, fill=FRED, outline=OL, width=int(1.8 * S))
    d.line(sc([(64, 14), (64, 22)]), fill=OL, width=int(2.4 * S))
    # the line, down a long way, to the hook and its worm
    d.line(sc([(64, 46), (65, 70), (63, 96)]), fill=OL, width=int(2 * S))
    d.line(sc([(64, 46), (65, 70), (63, 96)]), fill=LINE, width=int(0.9 * S))
    d.ellipse(sc([(61, 66), (67, 72)]), fill=LEAD, outline=OL, width=int(1 * S))        # split shot
    d.arc(sc([(56, 92), (70, 110)]), 0, 200, fill=OL, width=int(3 * S))
    d.arc(sc([(56, 92), (70, 110)]), 0, 200, fill=HOOK, width=int(1.4 * S))
    pts = [(68, 100), (74, 104), (70, 110), (76, 114)]
    d.line(sc(pts), fill=OL, width=int(4.4 * S))
    d.line(sc(pts), fill=WORM, width=int(2.6 * S))
    return im


save(a(), 'SurfaceDriftA')
save(b(), 'SurfaceDriftB')
save(c(), 'SurfaceDriftC')
save(dd(), 'SurfaceDriftD')
print('ok')
