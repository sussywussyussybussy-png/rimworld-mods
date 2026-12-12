# Round 162 of the perfect cesspit: two more booths for the drowned fairground, drawn like the prize stall (a striped
# awning with a dagged edge over a wooden booth, seen from the front). 128x128 each.
#   ShootingGallery.png  green and yellow awning; at the back a rail of tin ducks over a row of bullseye cards, a
#                        string of clay pipes; the counter with two air rifles chained to it and a tin of pellets.
#   CandyFlossStall.png  a little stall, pink and white awning; the copper pan of the floss machine on the counter,
#                        the floss on its sticks in a rack, a tray of toffee apples, a jar of humbugs.
# And (round 163) their night twins, ShootingGalleryLit.png and CandyFlossStallLit.png: dusked, a string of bulbs lit
# under the awning's edge, the booth lit warm from inside.
#   python art_fairstalls.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (40, 32, 30, 255)
WOOD, WOOD2 = (122, 82, 50, 255), (96, 62, 38, 255)


def awning(d, x0, x1, y0, y1, c1, c2, n):
    w = (x1 - x0) / n
    for i in range(n):
        a, b = int(x0 + i * w), int(x0 + (i + 1) * w)
        col = c1 if i % 2 == 0 else c2
        d.rectangle((a, y0, b, y1), fill=col, outline=OUT)
        d.polygon([(a, y1), (b, y1), ((a + b) // 2, y1 + 6)], fill=col, outline=OUT)


def night(im, x0, x1, y, inside):
    lit = im.copy(); px = lit.load()
    ix0, iy0, ix1, iy1 = inside
    for yy in range(128):
        for xx in range(128):
            r, g, b, a = px[xx, yy]
            if not a: continue
            if ix0 <= xx <= ix1 and iy0 <= yy <= iy1: px[xx, yy] = (min(255, int(r * 0.8 + 50)), min(255, int(g * 0.8 + 36)), min(255, int(b * 0.7 + 8)), a)
            else: px[xx, yy] = (int(r * 0.55), int(g * 0.55), int(b * 0.65), a)
    d = ImageDraw.Draw(lit)
    d.line((x0, y, x1, y), fill=(30, 26, 24, 255), width=1)
    for xx in range(x0 + 3, x1 - 1, 8):
        d.ellipse((xx - 2, y - 1, xx + 2, y + 3), fill=(255, 236, 160, 255), outline=(200, 140, 60, 255))
    return lit


# the shooting gallery
im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rectangle((14, 30, 114, 102), fill=WOOD2, outline=OUT, width=2)                      # the booth
d.rectangle((20, 40, 108, 84), fill=(40, 56, 46, 255), outline=OUT, width=2)           # the back, dark green
d.line((22, 52, 106, 52), fill=(180, 180, 186, 255), width=2)                          # the duck rail
for i, x in enumerate(range(26, 104, 12)):                                             # the ducks, one knocked down
    if i == 3:
        d.rectangle((x, 51, x + 7, 53), fill=(220, 190, 60, 255), outline=OUT)
        continue
    d.polygon([(x, 50), (x + 2, 44), (x + 6, 44), (x + 8, 46), (x + 6, 50)], fill=(226, 196, 64, 255), outline=OUT)
    d.point((x + 5, 46), fill=OUT)
for x in range(28, 104, 15):                                                           # the bullseye cards
    d.rectangle((x - 5, 60, x + 5, 72), fill=(236, 228, 210, 255), outline=OUT)
    d.ellipse((x - 4, 62, x + 4, 70), outline=(180, 40, 40, 255), width=2)
    d.point((x, 66), fill=(180, 40, 40, 255))
for x in range(26, 104, 5): d.line((x, 78, x, 82), fill=(232, 226, 214, 255), width=2)  # the clay pipes
awning(d, 10, 118, 14, 30, (60, 130, 70, 255), (226, 196, 64, 255), 7)
d.rectangle((10, 86, 118, 96), fill=WOOD, outline=OUT, width=2)                        # the counter
d.rectangle((14, 96, 114, 112), fill=WOOD2, outline=OUT, width=2)
for x0 in (30, 70):                                                                    # two rifles, chained
    d.line((x0, 90, x0 + 26, 88), fill=(60, 60, 66, 255), width=2)
    d.polygon([(x0 - 6, 88), (x0 + 2, 88), (x0 + 2, 93), (x0 - 6, 94)], fill=(150, 96, 56, 255), outline=OUT)
    d.line((x0 - 6, 94, x0 - 8, 104), fill=(150, 150, 156, 255), width=1)
d.rectangle((100, 87, 108, 93), fill=(170, 170, 176, 255), outline=OUT)                # the tin of pellets
im.save(os.path.join(D, 'ShootingGallery.png'))
night(im, 10, 118, 38, (20, 40, 108, 96)).save(os.path.join(D, 'ShootingGalleryLit.png'))

# the candy floss stall
im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.ellipse((16, 108, 112, 122), fill=(40, 34, 30, 80))
for x in (24, 100): d.rectangle((x, 30, x + 4, 112), fill=WOOD2, outline=OUT)        # the posts
awning(d, 16, 112, 14, 32, (232, 120, 170, 255), (246, 236, 240, 255), 6)
d.rectangle((18, 72, 110, 84), fill=WOOD, outline=OUT, width=2)                        # the counter
d.rectangle((22, 84, 106, 112), fill=(236, 220, 200, 255), outline=OUT, width=2)       # its front, painted cream
for x in range(26, 104, 8): d.line((x, 86, x, 110), fill=(232, 120, 170, 255), width=2)
d.ellipse((30, 58, 58, 76), fill=(196, 120, 70, 255), outline=OUT, width=2)            # the copper pan
d.ellipse((35, 61, 53, 71), fill=(250, 200, 224, 255))                                 # floss spinning in it
d.rectangle((66, 46, 82, 72), fill=WOOD2, outline=OUT)                                 # the rack of floss on sticks
for i, (x, y) in enumerate(((68, 40), (76, 36), (72, 48), (80, 46))):
    d.line((x + 4, y + 8, x + 4, y + 18), fill=(230, 220, 200, 255), width=1)
    d.ellipse((x - 2, y - 4, x + 10, y + 9), fill=(248, 180, 214, 255) if i % 2 == 0 else (190, 210, 246, 255), outline=(150, 90, 120, 255))
for i, x in enumerate(range(88, 106, 6)):                                              # toffee apples on their tray
    d.rectangle((86, 68, 106, 72), fill=(200, 200, 206, 255), outline=OUT)
    d.ellipse((x - 1, 61, x + 5, 68), fill=(170, 30, 30, 255), outline=OUT)
    d.line((x + 2, 54, x + 2, 61), fill=(230, 220, 200, 255), width=1)
d.rectangle((40, 40, 50, 54), fill=(200, 226, 230, 180), outline=OUT)                  # the jar of humbugs
for (x, y) in ((43, 46), (47, 49), (44, 51)): d.point((x, y), fill=(90, 50, 40, 255))
im.save(os.path.join(D, 'CandyFlossStall.png'))
night(im, 16, 112, 40, (28, 34, 108, 84)).save(os.path.join(D, 'CandyFlossStallLit.png'))
print('ok')
