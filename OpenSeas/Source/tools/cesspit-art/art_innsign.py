# Round 160 of the perfect cesspit: InnSign.png, a country inn's sign on its post by the lane: a painted board hanging
# from an iron bracket, a plough and a sheaf painted on it under an arch of blocky lettering, the paint faded. 128x128.
# Also TapCasks.png: the inn's tap: two casks lying on their stillage, a brass tap in each head, a jug under one and a
# tankard on the stillage's end.
#   python art_innsign.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 30, 30, 255)
im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.ellipse((14, 112, 40, 122), fill=(60, 60, 50, 100))                                     # the post's shadow
d.rectangle((22, 10, 30, 118), fill=(110, 80, 50, 255), outline=OUT, width=2)             # the post
d.line((30, 18, 112, 18), fill=OUT, width=4)                                              # the bracket
d.line((30, 34, 50, 18), fill=OUT, width=3)
for x in (52, 104): d.line((x, 18, x, 30), fill=OUT, width=2)                             # the chains
d.rectangle((44, 30, 112, 104), fill=(46, 70, 54, 255), outline=OUT, width=3)             # the board, green
d.rectangle((49, 35, 107, 99), outline=(200, 176, 110, 255), width=2)                     # its gilt edge
for i, x in enumerate(range(54, 104, 6)):                                                 # the name, in an arch
    y = 42 + abs(i - 4) * 1
    d.rectangle((x, y, x + 3, y + 6), fill=(230, 210, 150, 255))
d.polygon([(56, 84), (92, 84), (100, 76), (96, 74), (90, 80), (60, 80)], fill=(150, 110, 70, 255), outline=OUT)   # the plough
d.line((70, 80, 64, 66), fill=OUT, width=3); d.line((64, 66, 58, 64), fill=OUT, width=3)
d.polygon([(88, 92), (96, 92), (98, 62), (86, 62)], fill=(222, 186, 90, 255), outline=OUT)   # the sheaf
d.line((84, 76, 100, 76), fill=(160, 120, 50, 255), width=2)
im.save(os.path.join(D, 'InnSign.png'))

# the tap casks
im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.ellipse((10, 104, 118, 122), fill=(40, 34, 30, 90))                                    # shadow
d.rectangle((8, 86, 120, 98), fill=(104, 74, 46, 255), outline=OUT, width=2)             # the stillage
for x in (14, 60, 106): d.rectangle((x, 98, x + 8, 112), fill=(90, 62, 38, 255), outline=OUT, width=2)
for cx in (36, 88):                                                                       # two casks, heads toward us
    d.ellipse((cx - 24, 34, cx + 24, 90), fill=(150, 104, 60, 255), outline=OUT, width=3)
    d.ellipse((cx - 17, 41, cx + 17, 83), fill=(176, 128, 78, 255), outline=(110, 74, 40, 255), width=2)
    for r in (21, 12):
        d.arc((cx - r, 62 - r - 6, cx + r, 62 + r + 6), 200, 340, fill=(70, 70, 76, 255), width=3)   # the hoops
    for y in (52, 62, 72): d.line((cx - 12, y, cx + 12, y), fill=(140, 96, 56, 255), width=1)        # the staves of the head
    d.rectangle((cx - 3, 66, cx + 3, 76), fill=(212, 170, 70, 255), outline=OUT, width=1)            # the tap
    d.line((cx - 9, 50, cx + 7, 50), fill=(236, 230, 210, 255), width=2)                              # chalked on the head
d.polygon([(30, 100), (42, 100), (44, 118), (28, 118)], fill=(190, 160, 120, 255), outline=OUT)      # the jug under the tap
d.arc((40, 104, 50, 114), 270, 90, fill=OUT, width=2)
d.rectangle((108, 76, 118, 88), fill=(160, 164, 170, 255), outline=OUT, width=2)                      # a pewter tankard
im.save(os.path.join(D, 'TapCasks.png'))
print('ok')
