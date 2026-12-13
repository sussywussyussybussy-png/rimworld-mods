# Berry syrup (OS_BerrySyrup, backlog 53): a little stoppered glass jar of dark red syrup with a paper cap tied on
# with string, a drip down the side, and two berries by it. 128x128, drawn at 4x and brought down.
#   python art_berrysyrup.py "<mod>/Textures/OpenSeas"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

S = 4
OL = (28, 20, 24, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def main(out):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(26, 104), (104, 120)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the jar: glass with the syrup showing dark red through it, lighter where the glass is thin at the edge
    d.rounded_rectangle(sc([(34, 38), (94, 112)]), radius=14 * S, fill=(150, 20, 36, 255), outline=OL, width=3 * S)
    d.rounded_rectangle(sc([(40, 50), (88, 106)]), radius=10 * S, fill=(112, 10, 26, 255))
    d.rounded_rectangle(sc([(40, 50), (88, 60)]), radius=4 * S, fill=(196, 44, 60, 255))         # the top of the syrup, catching the light
    d.rounded_rectangle(sc([(42, 62), (50, 100)]), radius=4 * S, fill=(255, 236, 240, 120))       # the glint down the glass
    d.ellipse(sc([(78, 64), (84, 74)]), fill=(255, 236, 240, 90))
    # the neck and the paper cap tied on with string
    d.rectangle(sc([(42, 30), (86, 40)]), fill=(196, 210, 214, 255), outline=OL, width=2 * S)
    d.polygon(sc([(36, 34), (40, 18), (64, 12), (88, 18), (92, 34), (82, 40), (64, 36), (46, 40)]), fill=(232, 220, 190, 255), outline=OL)
    d.line(sc([(44, 22), (64, 16), (84, 22)]), fill=(255, 248, 228, 255), width=2 * S)
    d.line(sc([(38, 34), (90, 34)]), fill=(150, 96, 52, 255), width=3 * S)
    d.line(sc([(88, 34), (98, 42), (96, 50)]), fill=(150, 96, 52, 255), width=2 * S)
    # a drip from the lip down the side
    d.polygon(sc([(60, 40), (66, 40), (66, 56), (63, 60), (60, 56)]), fill=(150, 20, 36, 255), outline=OL)
    d.ellipse(sc([(61, 43), (64, 48)]), fill=(230, 110, 120, 255))
    # two berries at the foot
    for x, y in ((24, 102), (104, 100)):
        d.ellipse(sc([(x - 8, y - 8), (x + 8, y + 8)]), fill=(120, 16, 60, 255), outline=OL, width=2 * S)
        d.ellipse(sc([(x - 4, y - 5), (x - 1, y - 2)]), fill=(240, 160, 190, 255))
        d.line(sc([(x, y - 8), (x + 3, y - 13)]), fill=(70, 110, 40, 255), width=2 * S)
    im = im.resize((128, 128), Image.LANCZOS)
    path = os.path.join(out, 'Cooking', 'BerrySyrup.png')
    im.save(path); print('wrote', path)


main(sys.argv[1])
