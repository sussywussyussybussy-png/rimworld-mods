# THE SLOP PAIL (Building_SlopPail, SushiBar.cs): a dented tin pail on a wire handle by the bar's back door, with the
# ring's food going off tipped into it: grey-brown slop, a fish head and a spine of bones sticking up out of it, a rice
# crust on the rim. SlopPail.png, and SlopPailEmpty.png with nothing in it but a wet shine at the bottom.
#   python SlopPailArt.py "<mod>/Textures/OpenSeas/Cooking/"
import sys, math
from PIL import Image, ImageDraw

OUT = sys.argv[1]
S = 512
OL = (40, 38, 36, 255)


def pail(full):
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([110, 410, 410, 480], fill=(0, 0, 0, 60))
    # the tin body, a little dented on the left
    body = [(128, 214), (384, 214), (356, 446), (164, 446), (150, 360), (140, 330), (150, 300)]
    d.polygon(body, fill=(150, 156, 160, 255))
    d.polygon([(300, 214), (384, 214), (356, 446), (320, 446)], fill=(120, 126, 132, 255))
    d.polygon([(150, 300), (140, 330), (150, 360), (166, 340)], fill=(112, 118, 124, 255))
    d.line(body + [body[0]], fill=OL, width=12)
    for y in (280, 380):
        x0 = 128 + (y - 214) * 28 / 232 + 6; x1 = 384 - (y - 214) * 28 / 232 - 6
        d.line([(x0, y), (x1, y)], fill=(104, 108, 114, 255), width=10)
        d.line([(x0, y - 6), (x1, y - 6)], fill=(196, 202, 206, 255), width=4)
    # rust streaks
    for x, l in ((210, 60), (262, 90), (330, 50)):
        d.line([(x, 222), (x - 4, 222 + l)], fill=(150, 96, 60, 160), width=6)
    # the mouth
    d.ellipse([128, 184, 384, 244], fill=(80, 74, 66, 255), outline=OL, width=12)
    if full:
        d.ellipse([144, 194, 368, 236], fill=(122, 104, 78, 255))
        d.ellipse([170, 200, 300, 224], fill=(146, 128, 96, 255))
        # rice grains and a curl of seaweed on the slop
        import random
        rnd = random.Random(19)
        for k in range(14):
            x = rnd.uniform(160, 350); y = rnd.uniform(200, 230)
            d.ellipse([x - 7, y - 4, x + 7, y + 4], fill=(240, 236, 220, 255), outline=(150, 140, 120, 255), width=2)
        d.arc([280, 200, 330, 228], 180, 360, fill=(40, 70, 40, 255), width=8)
        # a fish spine standing up out of it
        d.line([(250, 214), (222, 96)], fill=(236, 230, 210, 255), width=10)
        for k in range(7):
            y = 196 - k * 14; x = 246 - k * 3.4
            d.line([(x - 22, y + 8), (x, y), (x + 20, y + 10)], fill=(236, 230, 210, 255), width=5)
        d.polygon([(214, 100), (222, 70), (240, 92)], fill=(200, 190, 170, 255), outline=OL)
        # a fish head on its side over the rim, mouth open
        d.polygon([(300, 210), (360, 168), (404, 176), (418, 204), (392, 236), (330, 236)], fill=(176, 186, 196, 255), outline=OL, width=8)
        d.polygon([(404, 176), (430, 188), (418, 204)], fill=(120, 60, 60, 255), outline=OL)
        d.ellipse([360, 184, 384, 208], fill=(240, 236, 220, 255), outline=OL, width=5)
        d.ellipse([368, 192, 378, 202], fill=(30, 30, 30, 255))
        d.line([(334, 186), (330, 234)], fill=(120, 130, 140, 255), width=6)
        # flies over it
        for x, y in ((180, 120), (300, 100), (152, 150)):
            d.ellipse([x - 7, y - 5, x + 7, y + 5], fill=(30, 30, 34, 255))
            d.ellipse([x - 14, y - 14, x - 2, y - 4], fill=(220, 230, 240, 160))
            d.ellipse([x + 2, y - 14, x + 14, y - 4], fill=(220, 230, 240, 160))
    else:
        d.ellipse([170, 206, 300, 226], fill=(104, 96, 86, 255))
        d.ellipse([196, 210, 250, 220], fill=(150, 146, 140, 200))
    # the wire handle, down at the back
    d.arc([118, 120, 394, 310], 200, 340, fill=(70, 72, 76, 255), width=10)
    return im.resize((128, 128), Image.LANCZOS)


pail(True).save(OUT + 'SlopPail.png')
pail(False).save(OUT + 'SlopPailEmpty.png')
print('ok')
