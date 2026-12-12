# Round 96 of the perfect cesspit: the ballroom's maze. A block of clipped yew, dark and dense, flat-topped, drawn to
# the edges of its cell so that the blocks run together into the maze's walls.
#   python art_mazehedge.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = sys.argv[1]
random.seed(96)
S = 128
im = Image.new('RGBA', (S, S), (30, 62, 38, 255))
d = ImageDraw.Draw(im)
for k in range(900):                                   # the leaves, small and close, lighter toward the top of the cell
    x, y = random.randint(0, S - 1), random.randint(0, S - 1)
    t = 1.0 - y / float(S)
    c = (int(40 + 40 * t + random.randint(-8, 8)), int(80 + 50 * t + random.randint(-10, 10)), int(44 + 26 * t + random.randint(-6, 6)), 255)
    r = random.choice((1, 2, 2, 3))
    d.ellipse((x - r, y - r, x + r, y + r), fill=c)
for k in range(60):                                    # the dark gaps between them
    x, y = random.randint(0, S - 1), random.randint(0, S - 1)
    d.point((x, y), fill=(14, 30, 18, 255)); d.point((x + 1, y), fill=(14, 30, 18, 255))
d.rectangle((0, 0, S - 1, 10), fill=(86, 132, 78, 255))  # the clipped top, catching the light
for x in range(0, S, 3): d.point((x, 10 + (x * 7) % 3), fill=(62, 104, 60, 255))
d.rectangle((0, S - 8, S - 1, S - 1), fill=(20, 40, 26, 255))   # the shadow at its foot
im.save(os.path.join(D, 'MazeHedge.png'))
print('ok')
