# Art for the sushi bar (Source/SushiBar.cs) and its two buttons. Made in a cloud session with Pillow, as
# CookingArt.py is. Run from the mod's root:  python3 Source/AudioGen/cloud/SushiBarArt.py
import random
from PIL import Image, ImageDraw

OUT = 'Textures/OpenSeas/Cooking/'

def bar():
    # from above: a dark lacquered bar, a red runner along the diners' edge (the top), three place settings, a
    # lantern at each end; the host's side (the bottom) has a rail of bottles
    W, H = 1536, 640
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([30, 70, W - 30, H - 50], radius=36, fill=(0, 0, 0, 70))
    d.rounded_rectangle([20, 50, W - 20, H - 70], radius=36, fill=(52, 34, 28, 255))
    d.rounded_rectangle([44, 74, W - 44, H - 94], radius=26, fill=(96, 58, 40, 255))
    rnd = random.Random(31)
    for k in range(16):
        y = 96 + k * 27 + rnd.uniform(-4, 4)
        d.line([(60, y), (W - 60, y + rnd.uniform(-6, 6))], fill=(84, 50, 34, 255), width=4)
    d.rectangle([44, 96, W - 44, 250], fill=(168, 40, 40, 255))                                    # the runner
    d.rectangle([44, 96, W - 44, 108], fill=(226, 190, 96, 255))
    d.rectangle([44, 238, W - 44, 250], fill=(226, 190, 96, 255))
    for i in range(3):                                                                              # the settings
        cx = 256 + i * 512
        d.ellipse([cx - 78, 104, cx + 78, 244], fill=(30, 30, 36, 255))
        d.ellipse([cx - 62, 118, cx + 62, 230], fill=(244, 242, 236, 255))
        d.line([(cx + 100, 120), (cx + 100, 236)], fill=(214, 180, 120, 255), width=8)             # chopsticks
        d.line([(cx + 118, 120), (cx + 118, 236)], fill=(214, 180, 120, 255), width=8)
        d.ellipse([cx - 150, 150, cx - 100, 200], fill=(40, 30, 26, 255))                           # soy
    for i in range(9):                                                                              # the bottles
        x = 190 + i * 140
        c = [(70, 120, 90), (160, 110, 60), (230, 230, 220), (60, 80, 120)][i % 4]
        d.ellipse([x, 400, x + 70, 470], fill=(24, 22, 26, 255))
        d.ellipse([x + 10, 410, x + 60, 460], fill=c + (255,))
        d.ellipse([x + 26, 426, x + 44, 444], fill=(240, 240, 236, 255))
    for x in (90, W - 90):                                                                          # the lanterns
        d.ellipse([x - 60, 300, x + 60, 420], fill=(255, 190, 90, 90))
        d.ellipse([x - 40, 320, x + 40, 400], fill=(232, 70, 50, 255))
        d.ellipse([x - 18, 342, x + 18, 378], fill=(255, 226, 150, 255))
    img.resize((W // 4, H // 4), Image.LANCZOS).save(OUT + 'SushiBar.png')

def icon_open():
    # a short curtain over a doorway, with a fish on it
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([40, 70, S - 40, 110], radius=14, fill=(96, 58, 40, 255))
    for i in range(3):
        x = 64 + i * 132
        d.polygon([(x, 110), (x + 120, 110), (x + 120, 380), (x + 60, 420), (x, 380)], fill=(36, 70, 120, 255))
    d.ellipse([170, 200, 330, 290], fill=(244, 242, 236, 255))
    d.polygon([(320, 245), (384, 200), (384, 290)], fill=(244, 242, 236, 255))
    d.ellipse([200, 228, 220, 248], fill=(36, 70, 120, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarOpen.png')

def icon_host():
    # a head with a cook's band, and a plate held up
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([110, 90, 290, 270], fill=(232, 196, 160, 255))
    d.rectangle([104, 118, 296, 162], fill=(244, 242, 236, 255))
    d.ellipse([186, 126, 214, 154], fill=(206, 46, 54, 255))
    d.pieslice([60, 270, 340, 600], 180, 360, fill=(36, 70, 120, 255))
    d.ellipse([300, 250, 480, 320], fill=(30, 30, 36, 255))
    d.ellipse([318, 256, 462, 306], fill=(244, 242, 236, 255))
    d.rounded_rectangle([350, 236, 430, 276], radius=18, fill=(240, 126, 84, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarHost.png')

bar(); icon_open(); icon_host()
