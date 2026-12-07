# THE SLICK (Leviathan.cs): the pale sheen ambergris perfume leaves on the sea. Run from the mod's folder:
#   python3 Source/AudioGen/cloud/SlickArt.py
# A soft-edged, uneven oval of pale gold and pearl, mostly transparent, with a few brighter streaks.
import math
import random
from PIL import Image, ImageFilter

random.seed(260)
S = 256
im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
px = im.load()
lobes = [(random.uniform(0, 6.283), random.uniform(0.04, 0.10), random.randint(2, 6)) for _ in range(5)]
for y in range(S):
    for x in range(S):
        dx, dy = (x - S / 2) / (S / 2), (y - S / 2) / (S / 2)
        r = math.hypot(dx, dy)
        a = math.atan2(dy, dx)
        edge = 0.80 + sum(amp * math.sin(k * a + ph) for (ph, amp, k) in lobes)
        if r >= edge:
            continue
        fall = 1.0 - (r / edge) ** 2.2
        swirl = 0.5 + 0.5 * math.sin(9.0 * r + 3.0 * a + 2.0 * math.sin(4.0 * a))
        alpha = int(255 * 0.34 * fall * (0.55 + 0.45 * swirl))
        t = 0.5 + 0.5 * math.sin(5.0 * a + 7.0 * r)
        col = (int(250 - 14 * t), int(238 - 6 * t), int(198 + 40 * t))
        px[x, y] = (col[0], col[1], col[2], alpha)
im = im.filter(ImageFilter.GaussianBlur(2.0))
im.save('Textures/OpenSeas/Leviathan/Slick.png')
