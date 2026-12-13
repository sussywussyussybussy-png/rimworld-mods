# The sake warming pot (OS_SakeWarmingPot, backlog 51): a three-legged iron stand with a little wood fire in its belly,
# a copper bowl of hot water on top with two sake flasks standing in it to their necks, steaming. 128x128, drawn at 4x.
#   python art_sakewarmingpot.py "<mod>/Textures/OpenSeas"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

S = 4
OL = (24, 20, 18, 255)
IRON, IROND, IRONL = (70, 68, 66, 255), (40, 38, 36, 255), (120, 116, 110, 255)
COPPER, COPPERD, COPPERL = (184, 102, 56, 255), (124, 62, 32, 255), (232, 160, 110, 255)
CLAY, CLAYD = (226, 218, 198, 255), (170, 160, 138, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def main(out):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(24, 104), (104, 122)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the three legs
    for x0, x1 in ((40, 30), (88, 98), (64, 64)):
        d.line(sc([(x0, 80), (x1, 114)]), fill=OL, width=int(6 * S)); d.line(sc([(x0, 80), (x1, 114)]), fill=IRON, width=int(4 * S))
    # the belly with the fire showing through its grate
    d.ellipse(sc([(34, 66), (94, 98)]), fill=IRON, outline=OL, width=int(2 * S))
    glow = Image.new('RGBA', im.size, (255, 140, 40, 0))
    ImageDraw.Draw(glow).ellipse(sc([(44, 76), (84, 96)]), fill=(255, 140, 40, 200))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(46, 80), (82, 92)]), fill=(255, 170, 60, 255), outline=OL)
    for x in range(50, 82, 6): d.line(sc([(x, 80), (x, 92)]), fill=IROND, width=int(2 * S))
    d.ellipse(sc([(56, 84), (64, 90)]), fill=(255, 236, 160, 255))
    # the copper bowl on top, the water in it, the two flasks standing in the water
    d.chord(sc([(26, 46), (102, 84)]), 0, 180, fill=COPPER, outline=OL, width=int(2 * S))
    d.ellipse(sc([(26, 54), (102, 72)]), fill=COPPERD, outline=OL, width=int(2 * S))
    d.ellipse(sc([(30, 56), (98, 70)]), fill=(160, 190, 196, 255))
    d.arc(sc([(30, 56), (98, 82)]), 200, 340, fill=COPPERL, width=int(1.4 * S))
    for cx in (50, 76):
        d.polygon(sc([(cx - 9, 64), (cx - 11, 46), (cx - 5, 34), (cx - 3, 22), (cx + 3, 22), (cx + 5, 34), (cx + 11, 46), (cx + 9, 64)]), fill=CLAY, outline=OL)
        d.line(sc([(cx - 8, 52), (cx + 8, 52)]), fill=(60, 70, 120, 255), width=int(2 * S))           # an indigo band round it
        d.rectangle(sc([(cx - 4, 18), (cx + 4, 23)]), fill=CLAYD, outline=OL)
        d.line(sc([(cx - 8, 40), (cx - 7, 58)]), fill=(255, 255, 255, 200), width=int(1.4 * S))
    d.ellipse(sc([(30, 60), (98, 70)]), outline=(200, 220, 224, 255), width=int(1 * S))
    # the steam
    st = Image.new('RGBA', im.size, (255, 255, 255, 0)); sd = ImageDraw.Draw(st)
    for x, y in ((40, 40), (62, 30), (90, 36), (64, 12)):
        sd.ellipse(sc([(x - 7, y - 5), (x + 7, y + 5)]), fill=(255, 255, 255, 110))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(2.5 * S)))
    im = im.resize((128, 128), Image.LANCZOS)
    path = os.path.join(out, 'Cooking', 'SakeWarmingPot.png')
    im.save(path); print('wrote', path)


main(sys.argv[1])
