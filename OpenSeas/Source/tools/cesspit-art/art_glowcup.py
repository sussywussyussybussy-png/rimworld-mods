# The glow cup (BarGlowCup.cs, backlog 377).
#   Cooking/GlowSyrup.png        a little stoppered jar like the berry syrup's, but the syrup in it is blue-violet and
#                                lit from inside, a soft blue halo round the jar, and two frosted sloes by it
#   Cesspit/PitMoonSloes.png     a handful of blue-black sloes with the pale bloom on them, faintly glowing, on a thorny
#                                twig
#   128x128 each, drawn at 4x and brought down.
#   python art_glowcup.py "<mod>/Textures/OpenSeas" "<staged Textures>/OpenSeas"
import sys, os, random
from PIL import Image, ImageDraw, ImageFilter

S = 4
OL = (22, 20, 34, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def glow(im, fn, r, col):
    lay = Image.new('RGBA', im.size, col[:3] + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def sloe(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(52, 44, 96, 255), outline=OL, width=2 * S)
    d.ellipse(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.6, y + r * 0.5)]), fill=(110, 116, 170, 255))      # the bloom
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.05, y - r * 0.2)]), fill=(200, 216, 255, 255))
    d.ellipse(sc([(x + r * 0.2, y + r * 0.3), (x + r * 0.5, y + r * 0.6)]), fill=(40, 34, 80, 255))


def syrup(out):
    im = new()
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(26, 104), (104, 120)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    glow(im, lambda d: d.rounded_rectangle(sc([(24, 30), (104, 118)]), radius=22 * S, fill=(120, 170, 255, 150)), 8, (120, 170, 255))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(34, 38), (94, 112)]), radius=14 * S, fill=(70, 60, 170, 255), outline=OL, width=3 * S)
    d.rounded_rectangle(sc([(40, 50), (88, 106)]), radius=10 * S, fill=(50, 40, 140, 255))
    glow(im, lambda dd: dd.ellipse(sc([(46, 60), (82, 100)]), fill=(150, 200, 255, 210)), 6, (150, 200, 255))      # lit from inside
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(40, 50), (88, 60)]), radius=4 * S, fill=(150, 190, 255, 255))
    d.rounded_rectangle(sc([(42, 62), (50, 100)]), radius=4 * S, fill=(235, 245, 255, 120))
    rnd = random.Random(377)
    for k in range(9):                                                                                      # motes in it
        x, y = rnd.uniform(48, 84), rnd.uniform(64, 102)
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(230, 245, 255, 230))
    d.rectangle(sc([(42, 30), (86, 40)]), fill=(196, 210, 214, 255), outline=OL, width=2 * S)
    d.polygon(sc([(36, 34), (40, 18), (64, 12), (88, 18), (92, 34), (82, 40), (64, 36), (46, 40)]), fill=(214, 220, 236, 255), outline=OL)
    d.line(sc([(44, 22), (64, 16), (84, 22)]), fill=(248, 250, 255, 255), width=2 * S)
    d.line(sc([(38, 34), (90, 34)]), fill=(90, 100, 150, 255), width=3 * S)
    d.line(sc([(88, 34), (98, 42), (96, 50)]), fill=(90, 100, 150, 255), width=2 * S)
    for x, y in ((22, 104), (106, 102)): sloe(d, x, y, 8)
    im = im.resize((128, 128), Image.LANCZOS)
    p = os.path.join(out, 'Cooking', 'GlowSyrup.png'); im.save(p); print('wrote', p)


def sloes(out):
    im = new()
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(18, 92), (112, 116)]), fill=(0, 0, 0, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    twig = [(14, 40), (40, 50), (70, 46), (100, 58), (116, 54)]                                              # the thorny twig
    d.line(sc(twig), fill=OL, width=6 * S)
    d.line(sc(twig), fill=(120, 110, 104, 255), width=4 * S)
    for (x, y, dx, dy) in ((30, 46, -4, -9), (56, 48, 3, -10), (84, 52, -3, 9), (104, 57, 5, -8)):
        d.line(sc([(x, y), (x + dx, y + dy)]), fill=OL, width=3 * S)
        d.line(sc([(x, y), (x + dx * 0.9, y + dy * 0.9)]), fill=(196, 190, 184, 255), width=1 * S)
    glow(im, lambda dd: dd.ellipse(sc([(20, 56), (110, 112)]), fill=(140, 180, 255, 130)), 7, (140, 180, 255))
    d = ImageDraw.Draw(im)
    for (x, y, r) in ((36, 74, 11), (60, 70, 12), (86, 76, 11), (48, 92, 11), (74, 94, 12), (98, 94, 10), (28, 96, 9)):
        sloe(d, x, y, r)
    im = im.resize((128, 128), Image.LANCZOS)
    p = os.path.join(out, 'Cesspit', 'PitMoonSloes.png'); im.save(p); print('wrote', p)


syrup(sys.argv[1])
sloes(sys.argv[2])
