# Round 149 of the perfect cesspit: WatchmansHut.png and WatchmansHutLit.png, the night watchman's hut in a warehouse
# yard, top-down from a little to the front: a narrow canvas-and-board shelter, a stool in its mouth, and in front of it
# his fire bucket, a pierced iron devil on legs. By day the devil is cold and grey; at night (the twin) its coke is
# glowing through every hole and the inside of the hut is lit. 128x128, in the cesspit features' flat style.
#   python art_watchmanshut.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 30, 30, 255)

def draw(lit):
    im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the hut: a board back, canvas sides, a pitched tarpaulin top
    d.rectangle((24, 14, 104, 70), fill=(110, 96, 70, 255), outline=OUT, width=3)
    d.polygon([(20, 18), (64, 4), (108, 18), (64, 30)], fill=(84, 90, 70, 255), outline=OUT)
    d.line((64, 4, 64, 30), fill=(60, 66, 50, 255), width=2)
    d.rectangle((40, 30, 88, 70), fill=(232, 190, 110, 255) if lit else (52, 44, 36, 255), outline=OUT, width=2)   # its mouth
    # the stool, and a coat on a nail
    d.rectangle((54, 52, 74, 58), fill=(140, 100, 60, 255), outline=OUT)
    d.line((57, 58, 57, 68), fill=OUT, width=2); d.line((71, 58, 71, 68), fill=OUT, width=2)
    d.polygon([(80, 34), (86, 34), (88, 50), (78, 50)], fill=(60, 58, 70, 255), outline=OUT)
    # the fire devil in front: a pierced bucket on three legs
    for lx in (50, 64, 78): d.line((lx, 104, lx + (64 - lx) // 4, 122), fill=OUT, width=3)
    d.ellipse((44, 76, 84, 88), fill=(70, 64, 60, 255), outline=OUT, width=2)
    d.rectangle((44, 82, 84, 108), fill=(70, 64, 60, 255), outline=OUT, width=2)
    d.ellipse((44, 102, 84, 112), fill=(70, 64, 60, 255), outline=OUT, width=2)
    for i, (hx, hy) in enumerate([(50, 90), (58, 96), (66, 90), (74, 96), (80, 90), (54, 102), (70, 102)]):
        d.ellipse((hx - 2, hy - 2, hx + 2, hy + 2), fill=(255, 150, 40, 255) if lit else (40, 36, 34, 255))
    d.ellipse((48, 78, 80, 86), fill=(255, 190, 70, 255) if lit else (120, 116, 110, 255))                     # the coke
    if lit:
        d.ellipse((56, 79, 72, 85), fill=(255, 240, 180, 255))
        d.polygon([(58, 80), (64, 66), (70, 80)], fill=(255, 170, 50, 200))                                    # a flame
    return im

draw(False).save(os.path.join(D, 'WatchmansHut.png'))
draw(True).save(os.path.join(D, 'WatchmansHutLit.png'))
print('ok')
