# The syrups of the season (backlog 309), drawn like the berry syrup (art_berrysyrup.py): a little stoppered glass jar
# with a paper cap tied on with string and a drip down the side.
#   CitronSyrup   pale lemon-yellow syrup, cloudy, with a knobbled citron and a slice of one at the foot
#   AgaveSyrup    clear amber syrup, the light coming through it gold, with the spiked tip of an agave leaf and a
#                 wax seal on the string, since it keeps a year
#   python art_seasonsyrups.py "<mod>/Textures/OpenSeas"
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter

S = 4
OL = (28, 20, 24, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def jar(d, glass, deep, top, glint):
    d.rounded_rectangle(sc([(34, 38), (94, 112)]), radius=14 * S, fill=glass, outline=OL, width=3 * S)
    d.rounded_rectangle(sc([(40, 50), (88, 106)]), radius=10 * S, fill=deep)
    d.rounded_rectangle(sc([(40, 50), (88, 60)]), radius=4 * S, fill=top)
    d.rounded_rectangle(sc([(42, 62), (50, 100)]), radius=4 * S, fill=glint)
    d.ellipse(sc([(78, 64), (84, 74)]), fill=glint)
    d.rectangle(sc([(42, 30), (86, 40)]), fill=(196, 210, 214, 255), outline=OL, width=2 * S)
    d.polygon(sc([(36, 34), (40, 18), (64, 12), (88, 18), (92, 34), (82, 40), (64, 36), (46, 40)]), fill=(232, 220, 190, 255), outline=OL)
    d.line(sc([(44, 22), (64, 16), (84, 22)]), fill=(255, 248, 228, 255), width=2 * S)
    d.line(sc([(38, 34), (90, 34)]), fill=(150, 96, 52, 255), width=3 * S)
    d.line(sc([(88, 34), (98, 42), (96, 50)]), fill=(150, 96, 52, 255), width=2 * S)
    d.polygon(sc([(60, 40), (66, 40), (66, 56), (63, 60), (60, 56)]), fill=glass, outline=OL)
    d.ellipse(sc([(61, 43), (64, 48)]), fill=top)


def base():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(20, 104), (110, 120)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    return im


def citron(out):
    im = base(); d = ImageDraw.Draw(im)
    jar(d, (226, 200, 70, 255), (206, 176, 40, 255), (250, 232, 130, 255), (255, 252, 230, 140))
    cl = Image.new('RGBA', im.size, (0, 0, 0, 0)); cd = ImageDraw.Draw(cl)                     # cloudy
    for x, y in ((56, 80), (72, 92), (66, 70)):
        cd.ellipse(sc([(x - 8, y - 6), (x + 8, y + 6)]), fill=(255, 246, 200, 90))
    im.alpha_composite(cl.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # a knobbled citron on the left
    pts = []
    for i in range(40):
        a = 2 * math.pi * i / 40
        r = 11 + 1.2 * math.sin(a * 7)
        pts.append((22 + math.cos(a) * r, 100 + math.sin(a) * r * 0.85))
    d.polygon(sc(pts), fill=(236, 206, 50, 255), outline=OL)
    d.ellipse(sc([(15, 92), (21, 97)]), fill=(255, 244, 170, 255))
    d.line(sc([(30, 92), (36, 86)]), fill=(70, 110, 40, 255), width=2 * S)
    d.polygon(sc([(34, 88), (44, 82), (38, 92)]), fill=(90, 140, 50, 255), outline=OL)
    # a slice on the right
    d.ellipse(sc([(94, 94), (116, 112)]), fill=(246, 236, 150, 255), outline=OL, width=2 * S)
    d.ellipse(sc([(98, 97), (112, 109)]), fill=(250, 226, 90, 255))
    for k in range(8):
        a = 2 * math.pi * k / 8
        d.line(sc([(105, 103), (105 + math.cos(a) * 6.5, 103 + math.sin(a) * 5.5)]), fill=(255, 248, 210, 255), width=1 * S)
    im = im.resize((128, 128), Image.LANCZOS)
    path = os.path.join(out, 'Cooking', 'CitronSyrup.png'); im.save(path); print('wrote', path)


def agave(out):
    im = base(); d = ImageDraw.Draw(im)
    jar(d, (196, 120, 30, 255), (160, 84, 16, 255), (240, 176, 70, 255), (255, 236, 190, 150))
    gl = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(gl)                     # gold where the light comes through
    gd.ellipse(sc([(58, 70), (84, 100)]), fill=(255, 200, 90, 130))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(92, 44), (102, 54)]), fill=(170, 30, 30, 255), outline=OL)                    # a wax seal on the string
    d.ellipse(sc([(94, 46), (97, 49)]), fill=(230, 100, 90, 255))
    # the spiked tip of an agave leaf lying across the foot
    leaf = [(6, 108), (28, 96), (44, 94), (34, 104), (12, 114)]
    d.polygon(sc(leaf), fill=(110, 150, 130, 255), outline=OL)
    d.line(sc([(10, 110), (40, 96)]), fill=(170, 200, 180, 255), width=1 * S)
    d.polygon(sc([(44, 94), (52, 92), (44, 97)]), fill=(80, 60, 40, 255), outline=OL)
    for k in range(4):
        x = 14 + k * 7
        d.polygon(sc([(x, 112 - k * 3.2), (x + 1, 116 - k * 3.2), (x + 3, 111 - k * 3.2)]), fill=(80, 60, 40, 255))
    im = im.resize((128, 128), Image.LANCZOS)
    path = os.path.join(out, 'Cooking', 'AgaveSyrup.png'); im.save(path); print('wrote', path)


citron(sys.argv[1]); agave(sys.argv[1])
