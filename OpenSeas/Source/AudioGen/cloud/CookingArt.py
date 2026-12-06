# Item art for the dishes and the sushi counter. Made in a cloud session with Pillow, as SashimiArt.py is
# (paint at 4x, save small). Run from the mod's root:  python3 Source/AudioGen/cloud/CookingArt.py
import math, random
from PIL import Image, ImageDraw

S = 1024
OUT = 'Textures/OpenSeas/Cooking/'

def plate(d, rim=(236, 232, 224), well=(250, 248, 242), square=False, dark=False):
    if dark: rim, well = (46, 44, 50), (62, 60, 68)
    if square:
        d.rounded_rectangle([110, 250, 914, 830], radius=60, fill=(0, 0, 0, 60))
        d.rounded_rectangle([100, 230, 904, 810], radius=60, fill=rim + (255,))
        d.rounded_rectangle([140, 268, 864, 772], radius=40, fill=well + (255,))
    else:
        d.ellipse([110, 250, 934, 860], fill=(0, 0, 0, 60))
        d.ellipse([90, 220, 914, 830], fill=rim + (255,))
        d.ellipse([160, 270, 844, 780], fill=well + (255,))

def nigiri_piece(img, cx, cy, top, stripe, rnd):
    l = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(l)
    d.rounded_rectangle([cx - 120, cy - 20, cx + 120, cy + 70], radius=44, fill=(252, 252, 248, 255))      # rice
    for k in range(26):
        x, y = cx + rnd.uniform(-105, 105), cy + rnd.uniform(10, 60)
        d.ellipse([x, y, x + 14, y + 8], fill=(232, 232, 224, 255))
    d.rounded_rectangle([cx - 140, cy - 62, cx + 140, cy + 20], radius=40, fill=top + (255,))               # fish
    for k in range(5):
        x = cx - 110 + k * 55
        d.line([(x - 14, cy + 16), (x + 14, cy - 58)], fill=stripe + (230,), width=9)
    d.rounded_rectangle([cx - 110, cy - 54, cx + 110, cy - 38], radius=8, fill=(255, 255, 255, 90))
    img.alpha_composite(l.rotate(rnd.uniform(-8, 8), resample=Image.BICUBIC, center=(cx, cy)))

def save(img, name, size=256):
    img.resize((size, size), Image.LANCZOS).save(OUT + name + '.png')

def nigiri():
    rnd = random.Random(1); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    plate(d, square=True, dark=True)
    nigiri_piece(img, 330, 420, (236, 110, 84), (250, 214, 200), rnd)
    nigiri_piece(img, 680, 420, (196, 40, 52), (238, 176, 170), rnd)
    nigiri_piece(img, 500, 640, (244, 236, 226), (255, 255, 255), rnd)
    d = ImageDraw.Draw(img); d.ellipse([760, 600, 850, 690], fill=(120, 170, 80, 255))                      # wasabi
    save(img, 'Nigiri')

def platter():
    rnd = random.Random(2); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    plate(d)
    cols = [((204, 44, 52), (240, 190, 184)), ((240, 120, 80), (252, 220, 200)), ((246, 240, 232), (255, 255, 255))]
    for row in range(3):
        f, s = cols[row]
        for k in range(5):
            cx, cy = 300 + k * 104 + row * 20, 400 + row * 120
            d.rounded_rectangle([cx - 60, cy - 46, cx + 60, cy + 46], radius=26, fill=f + (255,))
            d.line([(cx - 30, cy + 40), (cx + 10, cy - 40)], fill=s + (230,), width=9)
            d.line([(cx + 5, cy + 40), (cx + 45, cy - 40)], fill=s + (230,), width=9)
    for k in range(14):                                                                                  # shredded radish
        x, y = 240 + rnd.uniform(0, 80), 600 + rnd.uniform(0, 110)
        d.arc([x, y, x + 90, y + 50], rnd.uniform(0, 180), rnd.uniform(200, 360), fill=(255, 255, 255, 255), width=7)
    save(img, 'SashimiPlatter')

def grilled():
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    plate(d, rim=(92, 66, 46), well=(120, 88, 60), square=True)
    body = [(210, 520), (330, 400), (560, 370), (720, 440), (780, 520), (720, 600), (560, 670), (330, 640)]
    d.polygon(body, fill=(196, 134, 62, 255))
    d.polygon([(770, 520), (900, 410), (870, 520), (900, 630)], fill=(170, 108, 50, 255))
    for k in range(5):
        x = 330 + k * 85
        d.line([(x - 40, 630), (x + 40, 410)], fill=(70, 40, 22, 255), width=16)
    d.ellipse([262, 478, 306, 522], fill=(250, 250, 240, 255)); d.ellipse([276, 492, 296, 512], fill=(20, 20, 20, 255))
    d.pieslice([640, 620, 800, 780], 200, 340, fill=(246, 222, 80, 255))                                 # lemon
    save(img, 'GrilledFish')

def stew():
    rnd = random.Random(4); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([130, 270, 914, 850], fill=(0, 0, 0, 60))
    d.ellipse([110, 240, 894, 820], fill=(70, 52, 44, 255)); d.ellipse([160, 280, 844, 770], fill=(206, 150, 84, 255))
    for k in range(9):
        x, y = 260 + rnd.uniform(0, 420), 360 + rnd.uniform(0, 300)
        d.rounded_rectangle([x, y, x + 110, y + 70], radius=22, fill=(248, 240, 226, 255))
    for k in range(8):
        x, y = 250 + rnd.uniform(0, 460), 350 + rnd.uniform(0, 330)
        d.ellipse([x, y, x + 60, y + 60], fill=(232, 120, 50, 255))
    for k in range(14):
        x, y = 240 + rnd.uniform(0, 500), 340 + rnd.uniform(0, 360)
        d.ellipse([x, y, x + 26, y + 16], fill=(80, 150, 70, 255))
    save(img, 'FishStew')

def tempura():
    rnd = random.Random(5); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    plate(d, rim=(232, 226, 210), well=(246, 242, 230))
    for k in range(5):
        l = Image.new('RGBA', (S, S), (0, 0, 0, 0)); ld = ImageDraw.Draw(l)
        cx, cy = 330 + k * 90, 520
        for j in range(26):
            x, y = cx + rnd.uniform(-46, 46), cy + rnd.uniform(-170, 150)
            r = rnd.uniform(20, 38)
            ld.ellipse([x - r, y - r, x + r, y + r], fill=(238, 196 + rnd.randint(-14, 14), 110, 255))
        ld.polygon([(cx - 26, cy - 170), (cx, cy - 250), (cx + 26, cy - 170)], fill=(226, 90, 60, 255))  # the tail
        img.alpha_composite(l.rotate(-28 + k * 14, resample=Image.BICUBIC, center=(cx, cy + 100)))
    save(img, 'Tempura')

def signature(name, flesh, stripe, sauce, gem, seed):
    # a leviathan dish: a black lacquer plate, a fan of the creature's flesh, a line of sauce and one bright thing
    rnd = random.Random(seed); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    plate(d, dark=True)
    d.ellipse([160, 270, 844, 780], outline=(212, 176, 90, 255), width=10)
    d.arc([230, 330, 790, 760], 200, 330, fill=sauce + (255,), width=26)
    for k in range(7):
        l = Image.new('RGBA', (S, S), (0, 0, 0, 0)); ld = ImageDraw.Draw(l)
        ld.rounded_rectangle([452, 330, 552, 560], radius=44, fill=flesh + (255,))
        ld.line([(470, 540), (500, 350)], fill=stripe + (230,), width=10); ld.line([(505, 540), (535, 350)], fill=stripe + (230,), width=10)
        ld.rounded_rectangle([466, 344, 484, 440], radius=8, fill=(255, 255, 255, 80))
        img.alpha_composite(l.rotate(54 - k * 18, resample=Image.BICUBIC, center=(502, 640)))
    d = ImageDraw.Draw(img)
    d.ellipse([452, 590, 552, 690], fill=gem + (255,)); d.ellipse([470, 604, 506, 636], fill=(255, 255, 255, 150))
    save(img, 'Signature' + name)

def counter():
    # from above: a long cypress counter, a glass case of fish on ice at one end, a board and knife, bowls
    W, H = 1536, 640
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([30, 70, W - 30, H - 50], radius=36, fill=(0, 0, 0, 70))
    d.rounded_rectangle([20, 50, W - 20, H - 70], radius=36, fill=(150, 104, 62, 255))
    d.rounded_rectangle([44, 74, W - 44, H - 94], radius=26, fill=(222, 184, 128, 255))
    rnd = random.Random(9)
    for k in range(18):
        y = 90 + k * 25 + rnd.uniform(-4, 4)
        d.line([(60, y), (W - 60, y + rnd.uniform(-6, 6))], fill=(204, 164, 108, 255), width=4)
    d.rounded_rectangle([80, 110, 600, 430], radius=22, fill=(196, 226, 240, 255))                         # the case, ice
    for k in range(60):
        x, y = 100 + rnd.uniform(0, 470), 126 + rnd.uniform(0, 280)
        d.ellipse([x, y, x + 34, y + 26], fill=(232, 246, 252, 255))
    for i, c in enumerate([(206, 46, 54), (240, 126, 84), (244, 238, 230), (140, 160, 184)]):
        d.rounded_rectangle([110 + i * 120, 170, 200 + i * 120, 380], radius=30, fill=c + (255,))
    d.rounded_rectangle([80, 110, 600, 430], radius=22, outline=(120, 150, 170, 255), width=10)
    d.rounded_rectangle([700, 150, 1100, 410], radius=16, fill=(236, 214, 170, 255))                       # the board
    d.polygon([(760, 360), (1040, 210), (1060, 240), (790, 380)], fill=(226, 232, 238, 255))               # the knife
    d.polygon([(1040, 200), (1120, 160), (1136, 190), (1060, 240)], fill=(70, 48, 36, 255))
    for i, c in enumerate([(40, 30, 26), (120, 170, 80), (250, 250, 246)]):                                # soy, wasabi, rice
        x = 1190 + i * 100
        d.ellipse([x, 190 + (i % 2) * 120, x + 110, 300 + (i % 2) * 120], fill=(46, 44, 50, 255))
        d.ellipse([x + 16, 206 + (i % 2) * 120, x + 94, 284 + (i % 2) * 120], fill=c + (255,))
    img.resize((W // 4, H // 4), Image.LANCZOS).save(OUT + 'SushiCounter.png')

nigiri(); platter(); grilled(); stew(); tempura(); counter()
signature('Whale',   (176, 34, 44),   (238, 196, 190), (120, 20, 30),  (255, 90, 90), 21)
signature('Feeder',  (122, 44, 86),   (226, 200, 214), (240, 120, 40), (255, 170, 60), 22)
signature('Driller', (196, 176, 132), (236, 226, 196), (92, 150, 120), (255, 190, 70), 23)
signature('Envoy',   (232, 238, 246), (255, 255, 255), (214, 40, 48),  (230, 240, 255), 24)
signature('Crab',    (246, 240, 232), (236, 120, 70),  (236, 150, 60), (255, 120, 50), 25)
signature('God',     (238, 206, 122), (255, 244, 204), (250, 230, 150), (255, 250, 210), 26)
signature('Gull',    (206, 150, 140), (240, 220, 210), (90, 110, 150), (240, 240, 250), 27)
