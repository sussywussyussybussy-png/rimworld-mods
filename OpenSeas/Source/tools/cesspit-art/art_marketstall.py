# Round 132 of the perfect cesspit: MarketStall.png, a greengrocer's stall in a town's market square, top-down: the
# green and white striped awning over the back half, the trestle in front heaped in boxes of apples, cabbages, potatoes
# and oranges, a hand scale hung at the corner, the price cards stuck in. 256x128 for a 2x1 thing, in the cesspit
# features' flat style (dark outline, flat fills).
#   python art_marketstall.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = sys.argv[1]
random.seed(132)
OUT = (34, 30, 30, 255)
im = Image.new('RGBA', (256, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
# the trestle, under it all
d.rectangle((14, 30, 242, 116), fill=(150, 108, 66, 255), outline=OUT, width=3)
# boxes of produce along the front
kinds = [((200, 50, 50), (150, 30, 30)), ((90, 150, 70), (60, 110, 50)), ((170, 130, 80), (130, 95, 55)), ((235, 140, 40), (190, 100, 20))]
for k in range(8):
    x0 = 20 + k * 28
    d.rectangle((x0, 70, x0 + 25, 110), fill=(120, 84, 50, 255), outline=OUT, width=2)
    fill, dark = kinds[k % 4]
    for i in range(7):
        cx, cy = x0 + 5 + (i % 3) * 7 + random.randint(-1, 1), 76 + (i // 3) * 10 + random.randint(-1, 1)
        r = 5 if k % 4 != 1 else 6
        d.ellipse((cx - r + 2, cy - r + 2, cx + r, cy + r), fill=fill + (255,), outline=dark + (255,))
    d.rectangle((x0 + 7, 64, x0 + 19, 72), fill=(245, 240, 225, 255), outline=OUT, width=1)   # the price card
    d.line((x0 + 10, 68, x0 + 16, 68), fill=(60, 60, 60, 255), width=1)
# the awning, striped, over the back half
for k in range(12):
    x0 = 8 + k * 20
    d.rectangle((x0, 8, x0 + 20, 60), fill=((60, 130, 80, 255) if k % 2 == 0 else (238, 236, 225, 255)))
d.rectangle((8, 8, 248, 60), outline=OUT, width=3)
for k in range(12):                                                                            # the scalloped edge
    x0 = 8 + k * 20
    d.pieslice((x0, 52, x0 + 20, 68), 0, 180, fill=((60, 130, 80, 255) if k % 2 == 0 else (238, 236, 225, 255)), outline=OUT)
# the hand scale at the corner
d.line((232, 64, 232, 80), fill=OUT, width=2)
d.ellipse((224, 80, 240, 88), fill=(200, 170, 80, 255), outline=OUT, width=2)
im.save(os.path.join(D, 'MarketStall.png'))
print('ok')
