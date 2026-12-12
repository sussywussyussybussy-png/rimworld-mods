# Round 155 of the perfect cesspit: the shut-up house's two pieces, 128x128 each, in the cesspit features' flat style.
#   BoardedDoor.png  the front door of a house shut up: green paint flaking, planks nailed across it, the knocker still
#                    on, a bill pasted over the letterbox (blocky strokes for lettering nobody can read now).
#   BoardedDoorLit.png (round 159) the same door at night, a light showing in the house behind it: a line of it under
#                    the door, a gleam through the cracks between the boards, the bill lit from behind.
#   DustSheets.png   furniture under dust sheets: the hump of an armchair, a little table, a standard lamp's shade
#                    poking up, all of it in grey-white cloth gone slack, its folds shadowed.
#   python art_shutuphouse.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 30, 30, 255)

im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rectangle((26, 8, 102, 122), fill=(120, 110, 96, 255), outline=OUT, width=4)            # the frame
d.rectangle((34, 16, 94, 118), fill=(62, 96, 72, 255), outline=OUT, width=2)              # the door, green
for (x, y) in ((40, 30), (70, 50), (46, 80), (80, 96), (60, 104)):                      # flaking
    d.ellipse((x, y, x + 7, y + 4), fill=(150, 140, 120, 255))
for (y0, y1) in ((24, 96), (96, 24)):                                                      # the planks, crossed
    d.polygon([(30, y0 - 6), (30, y0 + 6), (98, y1 + 6), (98, y1 - 6)], fill=(168, 132, 86, 255), outline=OUT)
d.rectangle((28, 54, 100, 66), fill=(158, 124, 80, 255), outline=OUT)                      # and one straight across
for (x, y) in ((33, 24), (95, 96), (33, 96), (95, 24), (32, 60), (96, 60)):                # the nails
    d.ellipse((x - 2, y - 2, x + 2, y + 2), fill=(70, 70, 76, 255))
d.ellipse((58, 28, 70, 40), outline=(200, 170, 70, 255), width=3)                          # the knocker
d.rectangle((48, 72, 80, 92), fill=(236, 226, 196, 255), outline=(90, 80, 70, 255))        # the bill
for i, y in enumerate((76, 81, 86)):
    d.line((52, y, 76 - i * 6, y), fill=(160, 50, 40, 255) if i == 0 else (80, 70, 60, 255), width=2)
im.save(os.path.join(D, 'BoardedDoor.png'))

# (round 159) the night twin: everything in the dusk, and lamplight from inside showing round the door
lit = im.copy()
px = lit.load()
for y in range(128):
    for x in range(128):
        r, g, b, a = px[x, y]
        if a: px[x, y] = (int(r * 0.6), int(g * 0.6), int(b * 0.7), a)
d = ImageDraw.Draw(lit)
d.rectangle((34, 114, 94, 118), fill=(255, 214, 140, 255))                                   # the light under the door
for (x0, y0, x1, y1) in ((35, 17, 36, 113), (92, 17, 93, 113)):                             # and down its edges
    d.rectangle((x0, y0, x1, y1), fill=(240, 190, 110, 255))
d.rectangle((48, 72, 80, 92), fill=(250, 226, 170, 255), outline=(120, 90, 60, 255))         # the bill, lit from behind
for i, y in enumerate((76, 81, 86)):
    d.line((52, y, 76 - i * 6, y), fill=(150, 60, 40, 255) if i == 0 else (110, 90, 70, 255), width=2)
lit.save(os.path.join(D, 'BoardedDoorLit.png'))

im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
SH, SH2, SH3 = (222, 220, 212, 255), (196, 194, 186, 255), (168, 166, 160, 255)
d.ellipse((14, 104, 116, 122), fill=(60, 60, 60, 90))                                      # the shadow under it all
d.polygon([(12, 112), (16, 60), (30, 40), (58, 36), (70, 52), (72, 112)], fill=SH, outline=OUT)   # the armchair
d.line((24, 62, 22, 108), fill=SH3, width=3); d.line((44, 46, 48, 108), fill=SH2, width=3)
d.polygon([(16, 60), (30, 74), (58, 70), (70, 52)], fill=SH2)
d.line((16, 60, 30, 74), fill=SH3, width=2)
d.polygon([(76, 112), (78, 78), (110, 76), (114, 112)], fill=SH, outline=OUT)              # the little table
d.line((92, 80, 96, 112), fill=SH3, width=2)
d.line((96, 76, 96, 20), fill=OUT, width=3)                                                # the standard lamp, its shade
d.polygon([(84, 34), (108, 34), (102, 16), (90, 16)], fill=SH2, outline=OUT)
d.line((96, 16, 99, 34), fill=SH3, width=2)
im.save(os.path.join(D, 'DustSheets.png'))
print('ok')
