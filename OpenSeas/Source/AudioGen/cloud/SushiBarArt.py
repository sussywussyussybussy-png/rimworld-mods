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

# ---- round 3c: two learned dishes and the bar's furniture
def stool():
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([110, 130, 420, 440], fill=(0, 0, 0, 70))
    for x, y in ((140, 140), (372, 140), (140, 372), (372, 372)):
        d.ellipse([x - 26, y - 26, x + 26, y + 26], fill=(60, 38, 28, 255))
    d.ellipse([110, 110, 402, 402], fill=(70, 44, 32, 255))
    d.ellipse([130, 130, 382, 382], fill=(168, 40, 40, 255))
    d.ellipse([170, 160, 300, 270], fill=(196, 62, 58, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarStool.png')

def lantern():
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([60, 60, 452, 452], fill=(255, 190, 90, 60))
    d.ellipse([110, 110, 402, 402], fill=(255, 200, 110, 70))
    d.ellipse([150, 150, 362, 362], fill=(214, 56, 44, 255))
    for k in range(5):
        r = 106 - k * 20
        d.ellipse([256 - r, 256 - r, 256 + r, 256 + r], outline=(170, 36, 30, 255), width=6)
    d.ellipse([216, 216, 296, 296], fill=(255, 232, 160, 255))
    d.ellipse([236, 236, 276, 276], fill=(40, 30, 26, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarLantern.png')

def tank():
    W, H = 1024, 580
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    rnd = random.Random(44)
    d.rounded_rectangle([34, 60, W - 26, H - 30], radius=30, fill=(0, 0, 0, 70))
    d.rounded_rectangle([24, 40, W - 36, H - 50], radius=30, fill=(70, 78, 90, 255))
    d.rounded_rectangle([54, 70, W - 66, H - 80], radius=18, fill=(46, 120, 150, 255))
    d.rounded_rectangle([74, 90, W - 86, H - 100], radius=14, fill=(70, 160, 186, 255))
    for k in range(40):
        x, y = rnd.uniform(90, W - 110), rnd.uniform(380, H - 110)
        d.ellipse([x, y, x + 30, y + 20], fill=(196, 180, 140, 255))
    for k in range(6):
        x, y = rnd.uniform(110, W - 130), rnd.uniform(300, 420)
        d.line([(x, y + 60), (x + rnd.uniform(-20, 20), y)], fill=(60, 140, 90, 255), width=10)
    for i, c in enumerate([(240, 126, 84), (226, 226, 232), (206, 46, 54), (250, 210, 90), (140, 160, 184)]):
        x, y = 150 + i * 160 + rnd.uniform(-20, 20), 150 + rnd.uniform(0, 180)
        fl = 1 if i % 2 else -1
        d.ellipse([x - 54, y - 26, x + 54, y + 26], fill=c + (255,))
        d.polygon([(x - fl * 50, y), (x - fl * 92, y - 30), (x - fl * 92, y + 30)], fill=c + (255,))
        d.ellipse([x + fl * 30 - 6, y - 12, x + fl * 30 + 6, y], fill=(20, 20, 26, 255))
    d.line([(100, 110), (W - 110, 110)], fill=(190, 230, 240, 160), width=8)
    d.rounded_rectangle([54, 70, W - 66, H - 80], radius=18, outline=(170, 200, 210, 255), width=8)
    d.rounded_rectangle([W - 150, 54, W - 70, 96], radius=10, fill=(40, 44, 52, 255))
    img.resize((W // 4, H // 4), Image.LANCZOS).save(OUT + 'FishTank.png')

def bowl(d, S, rim, well):
    d.ellipse([130, 210, S - 110, S - 110], fill=(0, 0, 0, 60))
    d.ellipse([110, 180, S - 130, S - 140], fill=rim + (255,))
    d.ellipse([160, 228, S - 180, S - 188], fill=well + (255,))

def chirashi():
    S = 1024
    rnd = random.Random(51); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    bowl(d, S, (40, 34, 40), (248, 246, 240))
    cols = [(206, 46, 54), (240, 126, 84), (244, 238, 230), (250, 210, 90), (120, 170, 80), (232, 150, 150)]
    for k in range(34):
        x, y = rnd.uniform(240, 700), rnd.uniform(300, 720)
        if (x - 470) ** 2 + (y - 510) ** 2 > 250 ** 2: continue
        w, h = rnd.uniform(50, 90), rnd.uniform(26, 44)
        l = Image.new('RGBA', (S, S), (0, 0, 0, 0)); ld = ImageDraw.Draw(l)
        ld.rounded_rectangle([x - w, y - h, x + w, y + h], radius=20, fill=cols[k % len(cols)] + (255,))
        img.alpha_composite(l.rotate(rnd.uniform(0, 180), resample=Image.BICUBIC, center=(x, y)))
    img.resize((256, 256), Image.LANCZOS).save(OUT + 'Chirashi.png')

def omakase():
    S = 1024
    rnd = random.Random(52); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([70, 250, S - 50, S - 190], radius=40, fill=(0, 0, 0, 60))
    d.rounded_rectangle([60, 230, S - 60, S - 210], radius=40, fill=(30, 28, 34, 255))
    d.rounded_rectangle([84, 254, S - 84, S - 234], radius=28, fill=(52, 48, 58, 255))
    cols = [(206, 46, 54), (240, 126, 84), (244, 238, 230), (232, 150, 150), (250, 210, 90), (170, 60, 70), (226, 226, 232), (250, 160, 110), (140, 30, 40)]
    for i, c in enumerate(cols):
        cx, cy = 190 + (i % 3) * 320, 350 + (i // 3) * 150
        d.rounded_rectangle([cx - 100, cy - 30, cx + 100, cy + 46], radius=30, fill=(250, 250, 246, 255))
        d.rounded_rectangle([cx - 110, cy - 52, cx + 110, cy + 16], radius=30, fill=c + (255,))
        d.line([(cx - 70, cy - 34), (cx + 70, cy - 10)], fill=tuple(min(255, v + 40) for v in c) + (255,), width=8)
    d.ellipse([S - 190, S - 330, S - 110, S - 250], fill=(120, 170, 80, 255))
    img.resize((256, 256), Image.LANCZOS).save(OUT + 'Omakase.png')

stool(); lantern(); tank(); chirashi(); omakase()

# ---- the Menu button (a board with four lines: a dab of colour, a name, a price)
def icon_menu():
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([96, 50, 416, 470], radius=22, fill=(52, 34, 28, 255))
    d.rounded_rectangle([118, 72, 394, 448], radius=12, fill=(244, 238, 220, 255))
    d.rectangle([150, 104, 362, 128], fill=(168, 40, 40, 255))
    for i, c in enumerate([(206, 46, 54), (240, 126, 84), (120, 170, 80), (60, 80, 120)]):
        y = 176 + i * 64
        d.ellipse([150, y, 186, y + 36], fill=c + (255,))
        d.rectangle([206, y + 6, 300, y + 16], fill=(90, 70, 60, 255)); d.rectangle([206, y + 24, 270, y + 30], fill=(150, 130, 116, 255))
        d.rectangle([326, y + 10, 362, y + 22], fill=(196, 150, 60, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarMenu.png')

icon_menu()

# ---- the critic's plaque: brass on a dark stand, a star cut into it, lines of writing
def plaque():
    import math
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([120, 380, 400, 470], fill=(0, 0, 0, 70))
    d.rounded_rectangle([226, 300, 286, 440], radius=10, fill=(52, 34, 28, 255))
    d.rounded_rectangle([170, 410, 342, 446], radius=14, fill=(70, 44, 32, 255))
    d.rounded_rectangle([110, 70, 402, 330], radius=26, fill=(120, 84, 30, 255))
    d.rounded_rectangle([126, 86, 386, 314], radius=18, fill=(226, 180, 84, 255))
    d.rounded_rectangle([126, 86, 386, 150], radius=18, fill=(244, 208, 120, 255))
    pts = []
    for k in range(10):
        r = 62 if k % 2 == 0 else 26
        a = -math.pi / 2 + k * math.pi / 5
        pts.append((256 + r * math.cos(a), 172 + r * math.sin(a)))
    d.polygon(pts, fill=(150, 100, 30, 255))
    for i, w in enumerate((180, 140, 160)):
        d.rectangle([256 - w // 2, 250 + i * 20, 256 + w // 2, 258 + i * 20], fill=(150, 104, 40, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'CriticPlaque.png')

plaque()

# ---- sake: a stoneware bottle and a cup
def sake():
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([110, 400, 420, 470], fill=(0, 0, 0, 70))
    d.rounded_rectangle([150, 190, 300, 440], radius=60, fill=(214, 220, 214, 255))
    d.rounded_rectangle([196, 80, 254, 220], radius=22, fill=(214, 220, 214, 255))
    d.rounded_rectangle([186, 66, 264, 100], radius=14, fill=(180, 190, 186, 255))
    d.rounded_rectangle([150, 280, 300, 360], radius=6, fill=(60, 84, 130, 255))
    d.ellipse([200, 296, 250, 346], fill=(232, 236, 232, 255))
    d.rounded_rectangle([166, 200, 190, 420], radius=12, fill=(240, 244, 240, 255))
    d.rounded_rectangle([320, 360, 410, 440], radius=20, fill=(196, 204, 198, 255))
    d.ellipse([320, 346, 410, 386], fill=(226, 232, 226, 255))
    d.ellipse([332, 354, 398, 380], fill=(170, 200, 214, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'Sake.png')

sake()

# ---- the Ledger button: an open book with columns of figures
def icon_ledger():
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([50, 110, 462, 420], radius=20, fill=(96, 40, 36, 255))
    d.rounded_rectangle([70, 96, 256, 396], radius=10, fill=(244, 238, 220, 255))
    d.rounded_rectangle([256, 96, 442, 396], radius=10, fill=(236, 228, 208, 255))
    d.rectangle([250, 96, 262, 400], fill=(150, 120, 96, 255))
    for i in range(6):
        y = 136 + i * 40
        d.rectangle([92, y, 190, y + 10], fill=(110, 90, 80, 255)); d.rectangle([206, y, 236, y + 10], fill=(196, 150, 60, 255))
        d.rectangle([280, y, 280 + 30 + (i * 37) % 90, y + 10], fill=(110, 90, 80, 255))
    d.polygon([(380, 96), (410, 96), (410, 190), (395, 170), (380, 190)], fill=(168, 40, 40, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarLedger.png')

icon_ledger()

# ---- order tickets: a slip of paper with a picture of what the diner wants
def tickets():
    import math
    def base():
        S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
        d.rounded_rectangle([70, 54, 450, 470], radius=40, fill=(0, 0, 0, 90))
        d.rounded_rectangle([60, 40, 440, 456], radius=40, fill=(40, 34, 36, 255))
        d.rounded_rectangle([78, 58, 422, 438], radius=28, fill=(250, 244, 226, 255))
        d.polygon([(220, 452), (280, 452), (250, 500)], fill=(40, 34, 36, 255))
        return img, d
    def out(img, name): img.resize((128, 128), Image.LANCZOS).save(OUT + 'Ticket_' + name + '.png')
    img, d = base()                                              # anything: a pair of chopsticks
    d.line([(150, 380), (330, 120)], fill=(150, 104, 62, 255), width=22)
    d.line([(210, 390), (370, 150)], fill=(150, 104, 62, 255), width=22)
    out(img, 'Any')
    img, d = base()                                              # raw: a piece of nigiri
    d.rounded_rectangle([130, 250, 370, 350], radius=44, fill=(236, 236, 230, 255))
    d.rounded_rectangle([114, 180, 386, 290], radius=50, fill=(232, 96, 70, 255))
    for k in range(4): d.line([(160 + k * 56, 196), (190 + k * 56, 274)], fill=(250, 190, 170, 255), width=12)
    out(img, 'Raw')
    img, d = base()                                              # fried: a tempura prawn
    for k in range(40):
        a = k * 2.4; r = 20 + (k * 37) % 36
        x, y = 190 + (k % 8) * 20 + math.cos(a) * 14, 180 + (k // 8) * 34 + math.sin(a) * 14
        d.ellipse([x - r, y - r, x + r, y + r], fill=(238, 190 + (k * 13) % 30, 104, 255))
    d.polygon([(330, 130), (400, 90), (392, 170)], fill=(226, 90, 60, 255))
    out(img, 'Fried')
    img, d = base()                                              # grilled: a fish with bars across it
    d.ellipse([110, 180, 350, 320], fill=(150, 160, 170, 255))
    d.polygon([(330, 250), (410, 180), (410, 320)], fill=(150, 160, 170, 255))
    for k in range(4): d.line([(160 + k * 50, 180), (140 + k * 50, 320)], fill=(60, 44, 36, 255), width=16)
    d.ellipse([140, 226, 164, 250], fill=(20, 20, 26, 255))
    out(img, 'Grilled')
    img, d = base()                                              # stew: a bowl, steaming
    d.pieslice([110, 150, 390, 430], 0, 180, fill=(60, 80, 130, 255))
    d.ellipse([110, 250, 390, 330], fill=(214, 150, 84, 255))
    for k in range(3):
        x = 190 + k * 60
        d.arc([x - 20, 110, x + 20, 170], 90, 270, fill=(150, 150, 150, 255), width=12)
        d.arc([x - 20, 170, x + 20, 230], 270, 90, fill=(150, 150, 150, 255), width=12)
    out(img, 'Stew')
    img, d = base()                                              # grand: a crown
    d.polygon([(120, 350), (120, 190), (190, 270), (250, 150), (310, 270), (380, 190), (380, 350)], fill=(226, 180, 60, 255))
    d.rectangle([120, 330, 380, 370], fill=(196, 150, 40, 255))
    d.ellipse([228, 286, 272, 330], fill=(206, 46, 54, 255))
    out(img, 'Grand')

tickets()

# ---- wasabi and soy: two plants (two looks each, seen from the side as the game's crops are), their harvests,
# and the condiment set
def condiments():
    import math, os
    def plant(folder, name, seed, soy):
        rnd = random.Random(seed); S = 512
        img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
        if soy:
            for k in range(5):
                x = 256 + (k - 2) * 46 + rnd.uniform(-10, 10); top = rnd.uniform(90, 170)
                d.line([(256 + (k - 2) * 14, 500), (x, top)], fill=(96, 130, 60, 255), width=12)
                for j in range(4):
                    y = top + j * 80 + rnd.uniform(-10, 10); side = -1 if (j + k) % 2 else 1
                    d.ellipse([x + side * 8 - 44, y - 26, x + side * 8 + 44, y + 26], fill=(88 + rnd.randint(-10, 10), 150 + rnd.randint(-14, 14), 70, 255))
                    d.rounded_rectangle([x - side * 30 - 12, y + 16, x - side * 30 + 12, y + 86], radius=12, fill=(176, 190, 96, 255))
        else:
            for k in range(7):
                a = math.radians(-150 + k * 20 + rnd.uniform(-6, 6)); r = rnd.uniform(130, 190)
                x, y = 256 + r * math.cos(a), 470 + r * math.sin(a)
                d.line([(256, 470), (x, y)], fill=(120, 160, 90, 255), width=12)
                w = rnd.uniform(46, 62)
                d.ellipse([x - w, y - w * 0.8, x + w, y + w * 0.8], fill=(60 + rnd.randint(-8, 8), 140 + rnd.randint(-14, 14), 70, 255))
                d.line([(x, y + w * 0.6), (x, y - w * 0.6)], fill=(130, 190, 110, 255), width=6)
            d.rounded_rectangle([222, 440, 290, 506], radius=24, fill=(120, 170, 90, 255))
        os.makedirs(OUT + folder, exist_ok=True)
        img.resize((128, 128), Image.LANCZOS).save(OUT + folder + '/' + name + '.png')
    plant('WasabiPlant', 'WasabiPlantA', 1, False); plant('WasabiPlant', 'WasabiPlantB', 2, False)
    plant('SoyPlant', 'SoyPlantA', 3, True); plant('SoyPlant', 'SoyPlantB', 4, True)

    S = 512; rnd = random.Random(5)                               # wasabi root: two knobbly green roots
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    for (x0, y0, x1, y1) in ((120, 330, 400, 190), (150, 400, 420, 320)):
        d.line([(x0 + 8, y0 + 12), (x1 + 8, y1 + 12)], fill=(0, 0, 0, 60), width=70)
        d.line([(x0, y0), (x1, y1)], fill=(118, 160, 84, 255), width=70)
        d.ellipse([x0 - 35, y0 - 35, x0 + 35, y0 + 35], fill=(118, 160, 84, 255))
        d.ellipse([x1 - 35, y1 - 35, x1 + 35, y1 + 35], fill=(160, 200, 120, 255))
        for k in range(7):
            t = (k + 0.5) / 7; x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t + rnd.uniform(-18, 18)
            d.ellipse([x - 12, y - 12, x + 12, y + 12], fill=(84, 124, 62, 255))
        d.line([(x1, y1), (x1 + 50, y1 - 50)], fill=(70, 140, 70, 255), width=14)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'WasabiRoot.png')

    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)   # soybeans: a heap
    for k in range(60):
        a = rnd.uniform(0, 6.283); r = rnd.uniform(0, 1) ** 0.6 * 170
        x, y = 256 + r * math.cos(a), 300 + r * math.sin(a) * 0.6 - (170 - r) * 0.3
        d.ellipse([x - 30, y - 22, x + 34, y + 26], fill=(150, 120, 70, 255))
        d.ellipse([x - 32, y - 26, x + 30, y + 20], fill=(232 + rnd.randint(-12, 8), 208 + rnd.randint(-12, 8), 140, 255))
        d.ellipse([x - 16, y - 16, x - 2, y - 6], fill=(250, 240, 200, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'Soybeans.png')

    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)   # the set: a tray, a dish of soy, a dab of wasabi
    d.rounded_rectangle([70, 170, 462, 410], radius=40, fill=(0, 0, 0, 70))
    d.rounded_rectangle([60, 150, 452, 390], radius=40, fill=(46, 44, 50, 255))
    d.rounded_rectangle([78, 168, 434, 372], radius=28, fill=(70, 66, 74, 255))
    d.ellipse([100, 190, 270, 350], fill=(236, 232, 224, 255)); d.ellipse([122, 210, 248, 330], fill=(44, 28, 22, 255))
    d.ellipse([150, 226, 200, 256], fill=(110, 76, 60, 255))
    d.ellipse([300, 220, 410, 330], fill=(110, 160, 76, 255)); d.ellipse([320, 232, 372, 276], fill=(150, 196, 110, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'CondimentSet.png')

condiments()

# ---- the banquet's two buttons: a covered dish with a tick, and with a cross
def banquet_icons():
    for name, mark in (('BanquetYes', True), ('BanquetNo', False)):
        S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
        d.ellipse([60, 330, 452, 420], fill=(60, 56, 64, 255))
        d.pieslice([90, 130, 422, 590], 180, 360, fill=(214, 220, 226, 255))
        d.pieslice([120, 160, 300, 500], 190, 260, fill=(244, 248, 250, 255))
        d.ellipse([226, 96, 286, 156], fill=(226, 180, 60, 255))
        d.rectangle([70, 352, 442, 372], fill=(226, 180, 60, 255))
        if mark:
            d.line([(300, 400), (360, 460), (470, 320)], fill=(20, 60, 20, 255), width=64, joint='curve')
            d.line([(300, 400), (360, 460), (470, 320)], fill=(110, 220, 100, 255), width=40, joint='curve')
        else:
            for a, b in (((310, 320), (460, 470)), ((460, 320), (310, 470))):
                d.line([a, b], fill=(70, 16, 16, 255), width=64)
            for a, b in (((310, 320), (460, 470)), ((460, 320), (310, 470))):
                d.line([a, b], fill=(236, 90, 80, 255), width=40)
        img.resize((128, 128), Image.LANCZOS).save(OUT + name + '.png')

banquet_icons()

# ---- leftovers: a heap of fish trimmings, and the staff meal made of them
def scraps():
    import math
    S = 512; rnd = random.Random(12)
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([90, 330, 430, 430], fill=(0, 0, 0, 60))
    cols = [(232, 120, 96), (206, 60, 62), (240, 222, 210), (150, 164, 178), (244, 160, 130)]
    for k in range(22):
        l = Image.new('RGBA', (S, S), (0, 0, 0, 0)); ld = ImageDraw.Draw(l)
        a = rnd.uniform(0, 6.283); r = rnd.uniform(0, 110)
        x, y = 256 + r * math.cos(a), 300 + r * math.sin(a) * 0.55
        w, h = rnd.uniform(40, 80), rnd.uniform(14, 26); c = cols[k % len(cols)]
        ld.rounded_rectangle([x - w, y - h, x + w, y + h], radius=int(h), fill=c + (255,))
        ld.line([(x - w * 0.6, y - h * 0.3), (x + w * 0.6, y - h * 0.3)], fill=(255, 255, 255, 110), width=5)
        img.alpha_composite(l.rotate(rnd.uniform(-70, 70), resample=Image.BICUBIC, center=(x, y)))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'FishScraps.png')

    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([70, 150, 462, 470], fill=(0, 0, 0, 60))
    d.ellipse([56, 126, 448, 446], fill=(130, 140, 150, 255)); d.ellipse([86, 152, 418, 420], fill=(96, 104, 112, 255))
    d.ellipse([110, 170, 394, 400], fill=(240, 226, 190, 255))
    for k in range(70):
        a = rnd.uniform(0, 6.283); r = rnd.uniform(0, 1) ** 0.5 * 120
        x, y = 252 + r * math.cos(a), 285 + r * math.sin(a) * 0.8
        d.ellipse([x - 9, y - 6, x + 9, y + 6], fill=(250, 244, 226, 255))
    for k in range(14):
        a = rnd.uniform(0, 6.283); r = rnd.uniform(0, 100)
        x, y = 252 + r * math.cos(a), 285 + r * math.sin(a) * 0.8
        d.rounded_rectangle([x - 22, y - 12, x + 22, y + 12], radius=10, fill=cols[k % 3] + (255,))
    for k in range(16):
        a = rnd.uniform(0, 6.283); r = rnd.uniform(0, 110)
        x, y = 252 + r * math.cos(a), 285 + r * math.sin(a) * 0.8
        d.ellipse([x - 8, y - 5, x + 8, y + 5], fill=(84, 150, 70, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'StaffMeal.png')

scraps()

# ---- the catch board: a slate on a stand with chalked fish and tallies, and its Read button
def catch_board():
    def slate(d, x0, y0, x1, y1):
        d.rounded_rectangle([x0, y0, x1, y1], radius=16, fill=(150, 104, 62, 255))
        d.rounded_rectangle([x0 + 18, y0 + 18, x1 - 18, y1 - 18], radius=8, fill=(40, 48, 50, 255))
        w = x1 - x0; h = y1 - y0
        for r in range(3):
            y = y0 + h * (0.26 + r * 0.24); x = x0 + w * 0.16
            d.ellipse([x, y - h * 0.05, x + w * 0.2, y + h * 0.05], outline=(236, 236, 226, 255), width=6)
            d.polygon([(x + w * 0.2, y), (x + w * 0.27, y - h * 0.05), (x + w * 0.27, y + h * 0.05)], outline=(236, 236, 226, 255))
            for k in range(2 + (r * 2) % 4):
                xx = x0 + w * 0.5 + k * w * 0.07
                d.line([(xx, y - h * 0.05), (xx, y + h * 0.05)], fill=([(250, 220, 120), (236, 236, 226), (150, 210, 240)][r] + (255,)), width=7)
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([120, 430, 400, 490], fill=(0, 0, 0, 70))
    d.line([(170, 380), (130, 470)], fill=(110, 76, 46, 255), width=22)
    d.line([(342, 380), (382, 470)], fill=(110, 76, 46, 255), width=22)
    slate(d, 96, 60, 416, 400)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'CatchBoard.png')
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    slate(d, 50, 60, 462, 452)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'CatchBoardRead.png')

catch_board()

# ---- the Show them the door button: an open doorway and an arrow out of it
def icon_door():
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([90, 60, 330, 460], radius=14, fill=(110, 76, 46, 255))
    d.rectangle([116, 86, 304, 460], fill=(30, 34, 44, 255))
    d.polygon([(116, 86), (236, 130), (236, 460), (116, 460)], fill=(170, 120, 70, 255))
    d.ellipse([204, 270, 226, 292], fill=(236, 200, 90, 255))
    d.line([(270, 280), (420, 280)], fill=(120, 30, 26, 255), width=60)
    d.polygon([(400, 200), (490, 280), (400, 360)], fill=(120, 30, 26, 255))
    d.line([(270, 280), (414, 280)], fill=(236, 90, 80, 255), width=36)
    d.polygon([(408, 226), (470, 280), (408, 334)], fill=(236, 90, 80, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarDoor.png')

icon_door()

# ---- tea: the bush (two looks), the dried leaves, and the pot with its cup
def tea():
    import math, os
    S = 512
    for name, seed in (('TeaPlantA', 21), ('TeaPlantB', 22)):
        rnd = random.Random(seed)
        img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
        d.line([(256, 500), (256, 380)], fill=(96, 74, 50, 255), width=26)
        for k in range(5):
            a = math.radians(-160 + k * 35); d.line([(256, 420), (256 + 150 * math.cos(a), 420 + 150 * math.sin(a))], fill=(96, 74, 50, 255), width=12)
        for k in range(70):
            a = rnd.uniform(math.pi, 2 * math.pi); r = rnd.uniform(0, 1) ** 0.5 * 190
            x, y = 256 + r * math.cos(a) * 1.05, 400 + r * math.sin(a) * 0.95
            w = rnd.uniform(26, 40); g = rnd.randint(-14, 14)
            young = y < 300 and rnd.random() < 0.4
            c = (120 + g, 190 + g, 90) if young else (38 + g // 2, 104 + g, 62)
            l = Image.new('RGBA', (S, S), (0, 0, 0, 0)); ld = ImageDraw.Draw(l)
            ld.ellipse([x - w, y - w * 0.45, x + w, y + w * 0.45], fill=c + (255,))
            ld.line([(x - w * 0.8, y), (x + w * 0.8, y)], fill=(c[0] + 30, c[1] + 30, c[2] + 20, 255), width=3)
            img.alpha_composite(l.rotate(rnd.uniform(-60, 60), resample=Image.BICUBIC, center=(x, y)))
        os.makedirs(OUT + 'TeaPlant', exist_ok=True)
        img.resize((128, 128), Image.LANCZOS).save(OUT + 'TeaPlant/' + name + '.png')

    rnd = random.Random(23)
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([110, 330, 410, 420], fill=(0, 0, 0, 60))
    for k in range(80):
        a = rnd.uniform(0, 6.283); r = rnd.uniform(0, 1) ** 0.6 * 140
        x, y = 256 + r * math.cos(a), 310 + r * math.sin(a) * 0.5 - (140 - r) * 0.35
        b = rnd.uniform(0, 3.14); g = rnd.randint(-12, 12)
        d.line([(x - 22 * math.cos(b), y - 12 * math.sin(b)), (x + 22 * math.cos(b), y + 12 * math.sin(b))], fill=(52 + g, 86 + g, 48, 255), width=12)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'TeaLeaves.png')

    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([70, 380, 440, 460], fill=(0, 0, 0, 70))
    d.polygon([(250, 250), (340, 210), (350, 240), (270, 300)], fill=(44, 46, 52, 255))            # spout
    d.ellipse([90, 220, 290, 430], fill=(52, 54, 62, 255))                                         # body
    d.ellipse([110, 236, 190, 300], fill=(92, 96, 108, 255))
    d.ellipse([130, 206, 250, 246], fill=(36, 38, 44, 255)); d.ellipse([174, 186, 206, 216], fill=(36, 38, 44, 255))
    d.arc([110, 100, 270, 300], 180, 360, fill=(110, 80, 50, 255), width=16)                       # handle
    for k in range(5): d.ellipse([112 + k * 34, 330, 130 + k * 34, 348], fill=(80, 84, 94, 255))
    d.rounded_rectangle([340, 340, 440, 430], radius=22, fill=(226, 228, 220, 255))                # cup
    d.ellipse([340, 322, 440, 366], fill=(240, 242, 234, 255)); d.ellipse([352, 330, 428, 360], fill=(150, 180, 90, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'TeaPot.png')

tea()

# ---- the Rename button: a hanging shop sign and a brush
def icon_name():
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.line([(150, 60), (150, 150)], fill=(90, 90, 96, 255), width=10); d.line([(362, 60), (362, 150)], fill=(90, 90, 96, 255), width=10)
    d.rectangle([90, 40, 422, 66], fill=(110, 76, 46, 255))
    d.rounded_rectangle([70, 150, 442, 350], radius=18, fill=(150, 104, 62, 255))
    d.rounded_rectangle([90, 170, 422, 330], radius=10, fill=(244, 232, 200, 255))
    for k, w in enumerate((70, 40, 90, 50)):
        x = 120 + sum((70, 40, 90, 50)[:k]) + k * 16
        d.line([(x, 250), (x + w, 250)], fill=(40, 34, 36, 255), width=26)
    d.line([(300, 480), (420, 330)], fill=(120, 80, 40, 255), width=24)
    d.polygon([(410, 316), (446, 344), (470, 270)], fill=(40, 34, 36, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarName.png')

icon_name()

# ---- the ice box: a wooden chest from above, lid off, packed with ice and a few fish
def ice_box():
    W, H = 1024, 560
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    rnd = random.Random(61)
    d.rounded_rectangle([34, 56, W - 26, H - 26], radius=26, fill=(0, 0, 0, 70))
    d.rounded_rectangle([24, 36, W - 36, H - 46], radius=26, fill=(120, 84, 50, 255))
    for k in range(7):
        x = 24 + k * (W - 60) / 7
        d.line([(x, 40), (x, H - 50)], fill=(96, 66, 40, 255), width=6)
    d.rounded_rectangle([64, 76, W - 76, H - 86], radius=14, fill=(206, 190, 130, 255))          # straw
    d.rounded_rectangle([84, 96, W - 96, H - 106], radius=10, fill=(196, 226, 240, 255))         # ice
    for k in range(120):
        x, y = rnd.uniform(90, W - 140), rnd.uniform(100, H - 150)
        s = rnd.uniform(26, 52); g = rnd.randint(-10, 10)
        d.polygon([(x, y), (x + s, y + rnd.uniform(-6, 6)), (x + s * 0.8, y + s * 0.7), (x + rnd.uniform(-6, 6), y + s * 0.6)], fill=(226 + g, 242 + g // 2, 250, 255))
    for i, c in enumerate([(150, 164, 180), (232, 120, 96), (176, 186, 150)]):
        x, y = 240 + i * 250, 250 + (i % 2) * 70
        d.ellipse([x - 80, y - 30, x + 80, y + 30], fill=c + (255,))
        d.polygon([(x + 70, y), (x + 124, y - 34), (x + 124, y + 34)], fill=c + (255,))
        d.ellipse([x - 58, y - 12, x - 44, y + 2], fill=(20, 20, 26, 255))
        d.arc([x - 40, y - 26, x + 60, y + 26], 200, 340, fill=(255, 255, 255, 140), width=6)
    for k in range(4):
        d.rectangle([24, 36, 60, 72] if k == 0 else [W - 72, 36, W - 36, 72] if k == 1 else [24, H - 82, 60, H - 46] if k == 2 else [W - 72, H - 82, W - 36, H - 46], fill=(70, 74, 82, 255))
    img.resize((W // 4, H // 4), Image.LANCZOS).save(OUT + 'IceBox.png')

ice_box()

# ---- the Cook to order button: an order slip on a spike and a pan
def icon_order():
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([90, 250, 370, 450], fill=(40, 42, 50, 255)); d.ellipse([116, 270, 344, 430], fill=(74, 78, 90, 255))
    d.line([(340, 300), (480, 220)], fill=(110, 76, 46, 255), width=34)
    d.ellipse([170, 310, 290, 390], fill=(240, 150, 80, 255)); d.ellipse([196, 326, 240, 356], fill=(250, 200, 140, 255))
    d.polygon([(60, 40), (250, 40), (250, 230), (220, 210), (190, 230), (160, 210), (130, 230), (100, 210), (60, 230)], fill=(250, 244, 226, 255))
    for k in range(4): d.line([(86, 76 + k * 34), (224 - (k % 2) * 50, 76 + k * 34)], fill=(60, 54, 56, 255), width=12)
    d.ellipse([140, 20, 170, 50], fill=(206, 46, 54, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarOrder.png')

icon_order()

# ---- garnishes: radish, citron and scallion, each as a plant (two looks), a harvest and a dish of garnish
def garnishes():
    import math, os
    S = 512
    def save(img, path):
        os.makedirs(os.path.dirname(OUT + path), exist_ok=True)
        img.resize((128, 128), Image.LANCZOS).save(OUT + path + '.png')
    def new(): 
        img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); return img, ImageDraw.Draw(img)
    def dish(d, fill):
        d.ellipse([86, 250, 446, 450], fill=(0, 0, 0, 60))
        d.ellipse([70, 220, 430, 420], fill=(46, 44, 50, 255)); d.ellipse([100, 240, 400, 400], fill=(66, 62, 72, 255))
    for seed, name in ((31, 'A'), (32, 'B')):
        rnd = random.Random(seed)
        img, d = new()                                             # radish: rough leaves, the white shoulder showing
        for k in range(7):
            a = math.radians(-155 + k * 22 + rnd.uniform(-6, 6)); r = rnd.uniform(150, 230)
            x, y = 256 + r * math.cos(a), 440 + r * math.sin(a)
            d.line([(256, 440), (x, y)], fill=(150, 190, 120, 255), width=14)
            for j in range(4):
                t = 0.4 + j * 0.18; px, py = 256 + (x - 256) * t, 440 + (y - 440) * t; w = 34 - j * 4
                d.ellipse([px - w, py - w * 0.7, px + w, py + w * 0.7], fill=(70 + rnd.randint(-8, 8), 150 + rnd.randint(-12, 12), 70, 255))
        d.rounded_rectangle([212, 420, 300, 508], radius=36, fill=(244, 242, 232, 255))
        save(img, 'RadishPlant/RadishPlant' + name)
        img, d = new()                                             # citron: a dark bush with yellow fruit
        d.line([(256, 500), (256, 360)], fill=(96, 74, 50, 255), width=24)
        for k in range(60):
            a = rnd.uniform(math.pi, 2 * math.pi); r = rnd.uniform(0, 1) ** 0.5 * 180
            x, y = 256 + r * math.cos(a), 390 + r * math.sin(a); w = rnd.uniform(26, 40)
            d.ellipse([x - w, y - w * 0.6, x + w, y + w * 0.6], fill=(40 + rnd.randint(-8, 8), 110 + rnd.randint(-14, 14), 56, 255))
        for k in range(7):
            a = rnd.uniform(math.pi * 1.05, math.pi * 1.95); r = rnd.uniform(40, 160)
            x, y = 256 + r * math.cos(a), 390 + r * math.sin(a)
            d.ellipse([x - 22, y - 20, x + 22, y + 20], fill=(226, 210, 80, 255)); d.ellipse([x - 12, y - 12, x - 2, y - 4], fill=(246, 236, 150, 255))
        save(img, 'CitronPlant/CitronPlant' + name)
        img, d = new()                                             # scallion: a clump of thin green blades
        for k in range(16):
            x0 = 256 + rnd.uniform(-46, 46); x1 = x0 + rnd.uniform(-110, 110); top = rnd.uniform(70, 220)
            d.line([(x0, 500), (x0 + (x1 - x0) * 0.4, 330), (x1, top)], fill=(70 + rnd.randint(-10, 10), 160 + rnd.randint(-16, 16), 80, 255), width=16, joint='curve')
        d.rounded_rectangle([200, 440, 312, 506], radius=20, fill=(236, 240, 226, 255))
        save(img, 'ScallionPlant/ScallionPlant' + name)
    rnd = random.Random(40)
    img, d = new()                                                 # radish root
    d.line([(150, 370), (360, 180)], fill=(0, 0, 0, 60), width=96)
    d.line([(140, 350), (350, 160)], fill=(244, 242, 232, 255), width=92)
    d.ellipse([94, 304, 186, 396], fill=(244, 242, 232, 255)); d.line([(110, 380), (70, 430)], fill=(236, 232, 220, 255), width=14)
    for k in range(3): d.line([(350, 160), (400 + k * 30, 80 + k * 26)], fill=(80, 160, 76, 255), width=20)
    save(img, 'RadishRaw')
    img, d = new()                                                 # citrons
    for (x, y) in ((190, 300), (320, 280), (260, 200)):
        d.ellipse([x - 78, y - 62, x + 86, y + 78], fill=(0, 0, 0, 50))
        d.ellipse([x - 80, y - 70, x + 80, y + 70], fill=(220, 206, 76, 255)); d.ellipse([x - 50, y - 46, x - 10, y - 18], fill=(244, 236, 150, 255))
        d.ellipse([x + 56, y - 8, x + 76, y + 10], fill=(110, 140, 60, 255))
    save(img, 'CitronRaw')
    img, d = new()                                                 # a bunch of scallions, tied
    for k in range(7):
        y = 180 + k * 22
        d.line([(70, y + 40), (260, y + 20)], fill=(240, 242, 228, 255), width=18)
        d.line([(260, y + 20), (450, y - 30 + k * 10)], fill=(74 + k * 4, 160, 84, 255), width=18)
    d.rectangle([230, 170, 258, 370], fill=(196, 70, 60, 255))
    save(img, 'ScallionRaw')
    img, d = new(); dish(d, None)                                  # grated radish
    for k in range(260):
        a = rnd.uniform(0, 6.283); r = rnd.uniform(0, 1) ** 0.6 * 100
        x, y = 250 + r * math.cos(a), 310 + r * math.sin(a) * 0.5 - (100 - r) * 0.5
        d.line([(x - 8, y), (x + 8, y + rnd.uniform(-4, 4))], fill=(246 + rnd.randint(-8, 4), 244, 236, 255), width=6)
    save(img, 'RadishGarnish')
    img, d = new(); dish(d, None)                                  # citron wedges
    for (x, y, a0) in ((190, 320, 200), (290, 300, 250), (250, 350, 180)):
        d.pieslice([x - 80, y - 80, x + 80, y + 80], a0, a0 + 110, fill=(220, 206, 76, 255))
        d.pieslice([x - 62, y - 62, x + 62, y + 62], a0 + 6, a0 + 104, fill=(246, 240, 170, 255))
    save(img, 'CitronGarnish')
    img, d = new(); dish(d, None)                                  # chopped scallion
    for k in range(60):
        a = rnd.uniform(0, 6.283); r = rnd.uniform(0, 1) ** 0.6 * 105
        x, y = 250 + r * math.cos(a), 315 + r * math.sin(a) * 0.5 - (105 - r) * 0.35
        g = rnd.random() < 0.3
        d.ellipse([x - 14, y - 10, x + 14, y + 10], outline=((236, 240, 226) if g else (80, 170, 86)) + (255,), width=6)
    save(img, 'ScallionGarnish')

garnishes()

# ---- bottled soy sauce: a squat dark bottle with a paper label and a red cap
def soy_sauce():
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([130, 400, 400, 470], fill=(0, 0, 0, 70))
    d.rounded_rectangle([160, 200, 350, 450], radius=50, fill=(40, 28, 24, 255))
    d.polygon([(190, 210), (224, 120), (286, 120), (320, 210)], fill=(40, 28, 24, 255))
    d.rounded_rectangle([214, 70, 296, 130], radius=14, fill=(196, 50, 46, 255))
    d.rounded_rectangle([176, 270, 334, 390], radius=8, fill=(244, 232, 200, 255))
    d.line([(200, 310), (310, 310)], fill=(40, 34, 36, 255), width=14)
    d.line([(200, 346), (270, 346)], fill=(40, 34, 36, 255), width=14)
    d.rounded_rectangle([176, 220, 196, 420], radius=10, fill=(90, 66, 56, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'SoySauce.png')

soy_sauce()


def fish_stock():
    # a dark iron pot seen a little from above, full of clear golden stock, a ladle in it
    S = 512; rnd = random.Random(35); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([80, 360, 440, 480], fill=(0, 0, 0, 70))
    d.rounded_rectangle([96, 220, 416, 440], radius=70, fill=(52, 50, 58, 255))
    d.rounded_rectangle([40, 250, 110, 290], radius=18, fill=(40, 38, 46, 255))
    d.rounded_rectangle([402, 250, 472, 290], radius=18, fill=(40, 38, 46, 255))
    d.ellipse([84, 150, 428, 310], fill=(70, 68, 78, 255))
    d.ellipse([104, 166, 408, 296], fill=(232, 186, 84, 255))
    d.ellipse([130, 180, 380, 270], fill=(244, 208, 112, 255))
    for k in range(9):
        x, y = rnd.uniform(150, 350), rnd.uniform(190, 270); r = rnd.uniform(8, 18)
        d.ellipse([x - r, y - r * 0.6, x + r, y + r * 0.6], outline=(255, 236, 170, 255), width=4)
    d.line([(300, 230), (410, 70)], fill=(150, 104, 62, 255), width=22)
    d.ellipse([262, 206, 330, 250], fill=(120, 124, 134, 255))
    d.rounded_rectangle([120, 300, 140, 410], radius=10, fill=(92, 90, 102, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'FishStock.png')

fish_stock()


def bar_sign():
    # a board hung from a bracket on a post: dark frame, pale panel left empty for the dish (drawn on it in game
    # at the panel's centre, 0.13 of a cell above the middle of the cell, 0.38 of a cell across)
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([150, 446, 362, 494], fill=(0, 0, 0, 70))
    d.rounded_rectangle([238, 30, 274, 474], radius=10, fill=(96, 66, 40, 255))
    d.rounded_rectangle([246, 30, 256, 474], radius=5, fill=(126, 90, 56, 255))
    d.rounded_rectangle([90, 30, 422, 54], radius=10, fill=(84, 58, 36, 255))
    for x in (130, 382): d.line([(x, 54), (x, 84)], fill=(60, 60, 66, 255), width=8)
    d.rounded_rectangle([86, 80, 426, 300], radius=22, fill=(110, 30, 30, 255))
    d.rounded_rectangle([100, 94, 412, 286], radius=14, fill=(150, 44, 40, 255))
    d.rounded_rectangle([118, 108, 394, 272], radius=10, fill=(244, 234, 208, 255))
    d.rounded_rectangle([118, 108, 394, 122], radius=6, fill=(255, 250, 232, 255))
    d.rounded_rectangle([200, 300, 312, 330], radius=8, fill=(84, 58, 36, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarSign.png')

bar_sign()


def fame_scroll():
    # a paper scroll hung from a rod on a stand, lines of brushwork down it and a red seal at the foot
    S = 512; rnd = random.Random(47); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([140, 448, 372, 494], fill=(0, 0, 0, 70))
    d.line([(180, 470), (256, 400), (332, 470)], fill=(96, 66, 40, 255), width=18)
    d.rounded_rectangle([246, 20, 266, 420], radius=8, fill=(96, 66, 40, 255))
    d.rounded_rectangle([110, 34, 402, 58], radius=12, fill=(60, 40, 28, 255))
    d.rectangle([134, 58, 378, 380], fill=(240, 230, 204, 255))
    d.rectangle([134, 58, 150, 380], fill=(72, 96, 120, 255)); d.rectangle([362, 58, 378, 380], fill=(72, 96, 120, 255))
    d.rectangle([134, 58, 378, 70], fill=(255, 250, 232, 255))
    for c in range(4):
        x = 190 + c * 44; y = 90
        while y < 300:
            h = rnd.uniform(14, 34)
            d.line([(x + rnd.uniform(-5, 5), y), (x + rnd.uniform(-5, 5), y + h)], fill=(40, 36, 40, 255), width=9)
            if rnd.random() < 0.5: d.line([(x - 10, y + h * 0.5), (x + 10, y + h * 0.4)], fill=(40, 36, 40, 255), width=6)
            y += h + rnd.uniform(8, 16)
    d.rounded_rectangle([318, 326, 350, 358], radius=6, fill=(196, 44, 40, 255))
    d.rounded_rectangle([122, 380, 390, 402], radius=11, fill=(60, 40, 28, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'FameScroll.png')

fame_scroll()


def tea_cup():
    # a handleless stoneware cup of green tea on a small saucer, seen a little from above
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([96, 350, 416, 460], fill=(0, 0, 0, 70))
    d.ellipse([84, 320, 428, 440], fill=(96, 70, 52, 255)); d.ellipse([104, 330, 408, 424], fill=(124, 92, 68, 255))
    d.polygon([(150, 190), (362, 190), (330, 390), (182, 390)], fill=(70, 96, 110, 255))
    d.ellipse([182, 366, 330, 414], fill=(70, 96, 110, 255))
    d.polygon([(150, 190), (196, 190), (214, 390), (182, 390)], fill=(96, 126, 142, 255))
    d.ellipse([146, 150, 366, 232], fill=(54, 76, 88, 255))
    d.ellipse([160, 160, 352, 222], fill=(150, 184, 84, 255))
    d.ellipse([186, 170, 290, 200], fill=(184, 212, 120, 255))
    d.arc([200, 60, 260, 150], 200, 340, fill=(255, 255, 255, 110), width=8)
    d.arc([250, 40, 310, 140], 200, 340, fill=(255, 255, 255, 90), width=8)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'TeaCup.png')

tea_cup()


# ---- the Call in the tabs button: a slip of paper with lines on it and coins laid on its corner
def icon_tabs():
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([110, 60, 380, 440], radius=14, fill=(244, 236, 212, 255))
    d.rounded_rectangle([110, 60, 380, 96], radius=14, fill=(196, 60, 52, 255))
    for k in range(5):
        y = 140 + k * 52
        d.line([(146, y), (280, y)], fill=(70, 62, 60, 255), width=12)
        d.line([(306, y), (346, y)], fill=(70, 62, 60, 255), width=12)
    for cx, cy in ((330, 400), (392, 372), (370, 430)):
        d.ellipse([cx - 58, cy - 44, cx + 58, cy + 44], fill=(150, 150, 160, 255))
        d.ellipse([cx - 50, cy - 40, cx + 50, cy + 32], fill=(226, 228, 236, 255))
        d.ellipse([cx - 30, cy - 26, cx + 6, cy - 8], fill=(255, 255, 255, 200))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarTabs.png')

icon_tabs()


def guest_book():
    # a thick book lying open on a low wooden stand, lines of writing on both pages, a ribbon, a brush at its side
    S = 512; rnd = random.Random(58); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([70, 400, 442, 480], fill=(0, 0, 0, 70))
    d.rounded_rectangle([120, 330, 392, 450], radius=14, fill=(84, 56, 36, 255))
    d.rounded_rectangle([96, 300, 416, 348], radius=12, fill=(124, 86, 54, 255))
    d.rounded_rectangle([96, 300, 416, 316], radius=8, fill=(150, 108, 70, 255))
    d.polygon([(52, 120), (256, 150), (460, 120), (460, 316), (256, 340), (52, 316)], fill=(120, 34, 40, 255))
    d.polygon([(68, 112), (256, 140), (256, 322), (68, 300)], fill=(246, 238, 216, 255))
    d.polygon([(444, 112), (256, 140), (256, 322), (444, 300)], fill=(236, 226, 200, 255))
    d.polygon([(68, 300), (256, 322), (256, 334), (68, 312)], fill=(204, 194, 170, 255))
    d.polygon([(444, 300), (256, 322), (256, 334), (444, 312)], fill=(196, 186, 162, 255))
    d.line([(256, 140), (256, 330)], fill=(150, 138, 116, 255), width=6)
    for side in (0, 1):
        for k in range(6):
            y = 160 + k * 24
            if side == 1 and k > 2: break
            x0 = 92 if side == 0 else 280; slope = 0.14 if side == 0 else -0.14
            w = rnd.uniform(90, 140)
            d.line([(x0, y + (x0 - 256) * -slope * 0 + (0 if side else -6)), (x0 + w, y + w * slope + (0 if side else -6))], fill=(52, 46, 52, 255), width=8)
    d.polygon([(250, 322), (264, 322), (270, 400), (257, 386), (244, 400)], fill=(206, 168, 70, 255))
    d.line([(404, 356), (470, 250)], fill=(60, 40, 28, 255), width=12)
    d.polygon([(398, 368), (410, 348), (386, 392)], fill=(30, 28, 32, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'GuestBook.png')

guest_book()


def show_tank():
    # the fish tank made half as long again, a brass frame, a lamp bar along the back edge throwing light on the water
    W, H = 1472, 580
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    rnd = random.Random(63)
    d.rounded_rectangle([34, 60, W - 26, H - 30], radius=30, fill=(0, 0, 0, 70))
    d.rounded_rectangle([24, 40, W - 36, H - 50], radius=30, fill=(150, 118, 58, 255))
    d.rounded_rectangle([34, 50, W - 46, H - 60], radius=26, fill=(196, 160, 84, 255))
    d.rounded_rectangle([54, 70, W - 66, H - 80], radius=18, fill=(40, 112, 150, 255))
    d.rounded_rectangle([74, 90, W - 86, H - 100], radius=14, fill=(72, 170, 200, 255))
    glow = Image.new('RGBA', (W, H), (0, 0, 0, 0)); gd = ImageDraw.Draw(glow)
    for k in range(5):
        gd.rounded_rectangle([90 + k * 14, 96 + k * 10, W - 102 - k * 14, 170 + k * 14], radius=12, fill=(190, 236, 246, 30 + k * 10))
    img.alpha_composite(glow); d = ImageDraw.Draw(img)
    for k in range(60):
        x, y = rnd.uniform(90, W - 110), rnd.uniform(380, H - 110)
        d.ellipse([x, y, x + 30, y + 20], fill=(204, 188, 146, 255))
    for k in range(9):
        x, y = rnd.uniform(110, W - 130), rnd.uniform(290, 420)
        d.line([(x, y + 70), (x + rnd.uniform(-22, 22), y)], fill=(56, 146, 96, 255), width=10)
    d.polygon([(660, 470), (700, 380), (760, 400), (800, 350), (850, 470)], fill=(120, 112, 110, 255))
    cols = [(240, 126, 84), (226, 226, 232), (206, 46, 54), (250, 210, 90), (140, 160, 184), (250, 150, 190), (90, 200, 170)]
    for i, c in enumerate(cols):
        x, y = 160 + i * 180 + rnd.uniform(-24, 24), 160 + rnd.uniform(0, 170)
        fl = 1 if i % 2 else -1
        d.ellipse([x - 54, y - 26, x + 54, y + 26], fill=c + (255,))
        d.polygon([(x - fl * 50, y), (x - fl * 92, y - 30), (x - fl * 92, y + 30)], fill=c + (255,))
        d.ellipse([x - 30, y - 20, x + 20, y - 8], fill=(255, 255, 255, 70))
        d.ellipse([x + fl * 30 - 6, y - 12, x + fl * 30 + 6, y], fill=(20, 20, 26, 255))
    d.rounded_rectangle([54, 70, W - 66, H - 80], radius=18, outline=(214, 236, 242, 255), width=8)
    d.rounded_rectangle([120, 44, W - 132, 84], radius=14, fill=(52, 54, 62, 255))
    d.rounded_rectangle([140, 56, W - 152, 74], radius=8, fill=(214, 244, 255, 255))
    img.resize((W // 4, H // 4), Image.LANCZOS).save(OUT + 'ShowTank.png')

show_tank()


def ice_block():
    # two sawn blocks of clear ice, one on the other, pale blue with white edges and a few cracks
    S = 512; rnd = random.Random(65); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([70, 380, 450, 470], fill=(0, 0, 0, 60))
    def block(x, y, w, h, t):
        d.polygon([(x, y), (x + w, y), (x + w + t, y - t), (x + t, y - t)], fill=(236, 248, 255, 255))
        d.polygon([(x + w, y), (x + w + t, y - t), (x + w + t, y + h - t), (x + w, y + h)], fill=(150, 196, 226, 255))
        d.rectangle([x, y, x + w, y + h], fill=(190, 226, 246, 255))
        d.rectangle([x + 10, y + 10, x + w - 10, y + 26], fill=(226, 244, 254, 255))
        for k in range(3):
            cx, cy = x + rnd.uniform(30, w - 30), y + rnd.uniform(40, h - 20)
            d.line([(cx, cy), (cx + rnd.uniform(-30, 30), cy + rnd.uniform(-34, 34))], fill=(232, 246, 255, 255), width=5)
        d.line([(x, y), (x + w, y), (x + w, y + h), (x, y + h), (x, y)], fill=(120, 170, 204, 255), width=6)
    block(80, 270, 300, 150, 50)
    block(150, 150, 220, 120, 44)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'IceBlock.png')

def ice_saw():
    # a low wooden rack seen from the front with a long toothed saw hung across it and iron tongs beside
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([60, 420, 452, 490], fill=(0, 0, 0, 70))
    for x in (110, 380):
        d.rounded_rectangle([x, 120, x + 28, 460], radius=8, fill=(110, 76, 46, 255))
        d.polygon([(x - 34, 460), (x + 62, 460), (x + 40, 428), (x - 12, 428)], fill=(92, 62, 38, 255))
    d.rounded_rectangle([96, 150, 422, 176], radius=8, fill=(134, 96, 60, 255))
    d.rounded_rectangle([96, 330, 422, 356], radius=8, fill=(134, 96, 60, 255))
    d.polygon([(70, 214), (444, 232), (444, 286), (70, 286)], fill=(196, 204, 214, 255))
    d.polygon([(70, 214), (444, 232), (444, 244), (70, 228)], fill=(232, 238, 244, 255))
    for k in range(17):
        x = 74 + k * 22
        d.polygon([(x, 286), (x + 22, 286), (x + 11, 312)], fill=(170, 178, 190, 255))
    d.rounded_rectangle([26, 196, 78, 304], radius=14, fill=(84, 54, 34, 255))
    d.rounded_rectangle([40, 214, 64, 286], radius=8, fill=(40, 28, 20, 255))
    d.line([(300, 356), (270, 440)], fill=(60, 62, 70, 255), width=12)
    d.line([(330, 356), (360, 440)], fill=(60, 62, 70, 255), width=12)
    d.arc([262, 420, 368, 480], 20, 160, fill=(60, 62, 70, 255), width=12)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'IceSaw.png')

ice_block(); ice_saw()


# ---- the Rush it button: a kitchen knife flying to the right with speed lines behind it
def icon_rush():
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    for k, (y, x0, x1) in enumerate(((150, 40, 170), (230, 20, 130), (310, 50, 180), (386, 90, 210))):
        d.rounded_rectangle([x0, y, x1, y + 22], radius=11, fill=(255, 226, 150, 255))
    d.polygon([(190, 196), (470, 236), (440, 316), (190, 316)], fill=(226, 232, 240, 255))
    d.polygon([(190, 196), (470, 236), (462, 250), (190, 216)], fill=(255, 255, 255, 255))
    d.polygon([(190, 300), (446, 300), (440, 316), (190, 316)], fill=(170, 180, 194, 255))
    d.rounded_rectangle([70, 222, 200, 300], radius=20, fill=(96, 62, 38, 255))
    d.ellipse([100, 250, 122, 272], fill=(214, 176, 90, 255)); d.ellipse([150, 250, 172, 272], fill=(214, 176, 90, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarRush.png')

icon_rush()


def waiting_bench():
    # from above: a long low wooden bench with a red cushion along it and a small folded cloth at one end
    W, H = 1024, 536
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    rnd = random.Random(68)
    d.rounded_rectangle([50, 140, W - 30, H - 96], radius=30, fill=(0, 0, 0, 70))
    for x in (90, W - 150):
        d.rounded_rectangle([x, 110, x + 60, H - 110], radius=14, fill=(84, 56, 36, 255))
    d.rounded_rectangle([40, 130, W - 40, H - 130], radius=26, fill=(134, 94, 56, 255))
    d.rounded_rectangle([40, 130, W - 40, 160], radius=14, fill=(160, 116, 72, 255))
    for k in range(5):
        y = 176 + k * 44 + rnd.uniform(-4, 4)
        d.line([(60, y), (W - 60, y + rnd.uniform(-5, 5))], fill=(118, 80, 46, 255), width=4)
    d.rounded_rectangle([110, 164, W - 250, H - 164], radius=40, fill=(150, 40, 44, 255))
    d.rounded_rectangle([122, 172, W - 262, 214], radius=20, fill=(190, 66, 66, 255))
    for k in range(4):
        x = 230 + k * 150
        d.ellipse([x - 9, 258, x + 9, 276], fill=(110, 26, 32, 255))
    d.rounded_rectangle([W - 216, 196, W - 90, H - 196], radius=12, fill=(232, 226, 206, 255))
    d.line([(W - 216, 268), (W - 90, 268)], fill=(196, 188, 164, 255), width=6)
    img.resize((W // 4, H // 4), Image.LANCZOS).save(OUT + 'WaitingBench.png')

waiting_bench()


def bar_long():
    # the bar of bar() made five places long: the same lacquer, runner, settings, bottles and end lanterns, with a
    # gold edge to the runner's ends and a small vase in the middle of the host's side
    W, H = 2560, 640
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([30, 70, W - 30, H - 50], radius=36, fill=(0, 0, 0, 70))
    d.rounded_rectangle([20, 50, W - 20, H - 70], radius=36, fill=(52, 34, 28, 255))
    d.rounded_rectangle([44, 74, W - 44, H - 94], radius=26, fill=(96, 58, 40, 255))
    rnd = random.Random(69)
    for k in range(16):
        y = 96 + k * 27 + rnd.uniform(-4, 4)
        d.line([(60, y), (W - 60, y + rnd.uniform(-6, 6))], fill=(84, 50, 34, 255), width=4)
    d.rectangle([44, 96, W - 44, 250], fill=(168, 40, 40, 255))
    d.rectangle([44, 96, W - 44, 108], fill=(226, 190, 96, 255))
    d.rectangle([44, 238, W - 44, 250], fill=(226, 190, 96, 255))
    d.rectangle([44, 96, 60, 250], fill=(226, 190, 96, 255)); d.rectangle([W - 60, 96, W - 44, 250], fill=(226, 190, 96, 255))
    for i in range(5):
        cx = 256 + i * 512
        d.ellipse([cx - 78, 104, cx + 78, 244], fill=(30, 30, 36, 255))
        d.ellipse([cx - 62, 118, cx + 62, 230], fill=(244, 242, 236, 255))
        d.line([(cx + 100, 120), (cx + 100, 236)], fill=(214, 180, 120, 255), width=8)
        d.line([(cx + 118, 120), (cx + 118, 236)], fill=(214, 180, 120, 255), width=8)
        d.ellipse([cx - 150, 150, cx - 100, 200], fill=(40, 30, 26, 255))
    for i in range(16):
        if i in (7, 8): continue
        x = 190 + i * 140
        c = [(70, 120, 90), (160, 110, 60), (230, 230, 220), (60, 80, 120)][i % 4]
        d.ellipse([x, 400, x + 70, 470], fill=(24, 22, 26, 255))
        d.ellipse([x + 10, 410, x + 60, 460], fill=c + (255,))
        d.ellipse([x + 26, 426, x + 44, 444], fill=(240, 240, 236, 255))
    cx = W // 2
    d.ellipse([cx - 56, 380, cx + 56, 492], fill=(40, 60, 96, 255)); d.ellipse([cx - 40, 396, cx + 40, 476], fill=(60, 88, 134, 255))
    for a, b in ((-30, -20), (26, -28), (0, 20), (-22, 24), (30, 14)):
        d.ellipse([cx + a - 20, 436 + b - 20, cx + a + 20, 436 + b + 20], fill=(244, 170, 190, 255))
        d.ellipse([cx + a - 7, 436 + b - 7, cx + a + 7, 436 + b + 7], fill=(250, 226, 130, 255))
    for x in (90, W - 90):
        d.ellipse([x - 60, 300, x + 60, 420], fill=(255, 190, 90, 90))
        d.ellipse([x - 40, 320, x + 40, 400], fill=(232, 70, 50, 255))
        d.ellipse([x - 18, 342, x + 18, 378], fill=(255, 226, 150, 255))
    img.resize((W // 4, H // 4), Image.LANCZOS).save(OUT + 'SushiBarLong.png')

bar_long()


def bar_planter():
    # from above: a long wooden box of dark earth in furrows, empty (the plants are drawn by the game), with a thin
    # hoop across the middle carrying a small round paper-shaded lamp
    W, H = 1024, 536
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    rnd = random.Random(70)
    d.rounded_rectangle([44, 70, W - 24, H - 40], radius=26, fill=(0, 0, 0, 70))
    d.rounded_rectangle([30, 50, W - 30, H - 60], radius=26, fill=(120, 84, 50, 255))
    d.rounded_rectangle([30, 50, W - 30, 84], radius=16, fill=(150, 108, 66, 255))
    for k in range(9):
        x = 30 + k * (W - 60) / 9
        d.line([(x, 54), (x, H - 64)], fill=(96, 66, 40, 255), width=5)
    d.rounded_rectangle([66, 90, W - 66, H - 100], radius=12, fill=(54, 40, 32, 255))
    for k in range(6):
        y = 116 + k * 54
        d.line([(84, y), (W - 84, y)], fill=(74, 56, 44, 255), width=14)
    for k in range(70):
        x, y = rnd.uniform(80, W - 90), rnd.uniform(100, H - 116)
        d.ellipse([x, y, x + 10, y + 8], fill=(92, 72, 56, 255))
    d.line([(W // 2, 40), (W // 2, H - 50)], fill=(60, 62, 70, 255), width=12)
    d.ellipse([W // 2 - 70, H // 2 - 80, W // 2 + 70, H // 2 + 60], fill=(255, 236, 190, 70))
    d.ellipse([W // 2 - 46, H // 2 - 56, W // 2 + 46, H // 2 + 36], fill=(244, 232, 200, 255))
    d.ellipse([W // 2 - 20, H // 2 - 30, W // 2 + 20, H // 2 + 10], fill=(255, 250, 226, 255))
    for x in (30, W - 66):
        for y in (50, H - 96):
            d.rectangle([x, y, x + 36, y + 36], fill=(70, 74, 82, 255))
    img.resize((W // 4, H // 4), Image.LANCZOS).save(OUT + 'BarPlanter.png')

bar_planter()


def pickles():
    # a squat brown glazed crock with its wooden lid set askew, slices of white radish and green scallion showing
    S = 512; rnd = random.Random(71); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([80, 380, 440, 480], fill=(0, 0, 0, 70))
    d.rounded_rectangle([96, 190, 416, 450], radius=70, fill=(120, 74, 46, 255))
    d.rounded_rectangle([96, 190, 180, 450], radius=60, fill=(146, 94, 60, 255))
    d.rectangle([110, 300, 402, 326], fill=(84, 50, 32, 255))
    d.ellipse([96, 130, 416, 260], fill=(92, 56, 36, 255))
    d.ellipse([120, 146, 392, 244], fill=(214, 206, 150, 255))
    for k in range(9):
        x, y = rnd.uniform(150, 330), rnd.uniform(160, 210)
        d.ellipse([x, y, x + 46, y + 28], fill=(246, 244, 232, 255)); d.ellipse([x + 8, y + 6, x + 38, y + 22], fill=(232, 228, 210, 255))
    for k in range(7):
        x, y = rnd.uniform(150, 340), rnd.uniform(160, 220)
        d.line([(x, y), (x + rnd.uniform(18, 34), y + rnd.uniform(-8, 8))], fill=(96, 164, 84, 255), width=9)
    d.pieslice([150, 70, 450, 250], 180, 360, fill=(160, 116, 70, 255))
    d.rectangle([150, 150, 450, 166], fill=(134, 94, 56, 255))
    d.rounded_rectangle([276, 44, 324, 84], radius=12, fill=(110, 76, 46, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'Pickles.png')

pickles()


def soy_cask():
    # a tall cedar cask seen from the front and a little above: pale staves, two plaited bamboo hoops, a dark lid
    # with a wooden bung, a black drip mark under the tap
    S = 512; rnd = random.Random(72); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([70, 400, 442, 490], fill=(0, 0, 0, 70))
    d.rounded_rectangle([96, 110, 416, 460], radius=40, fill=(196, 150, 96, 255))
    d.ellipse([96, 410, 416, 480], fill=(176, 130, 80, 255))
    for k in range(9):
        x = 110 + k * 36
        d.line([(x, 130), (x, 452)], fill=(168, 124, 76, 255), width=5)
    d.rounded_rectangle([96, 110, 150, 460], radius=30, fill=(212, 168, 112, 255))
    for y in (190, 360):
        d.rounded_rectangle([88, y, 424, y + 30], radius=12, fill=(122, 146, 74, 255))
        for k in range(12):
            x = 96 + k * 28
            d.line([(x, y + 4), (x + 14, y + 26)], fill=(94, 116, 54, 255), width=5)
    d.ellipse([96, 60, 416, 170], fill=(120, 84, 50, 255))
    d.ellipse([112, 70, 400, 156], fill=(92, 62, 38, 255))
    d.ellipse([226, 92, 286, 126], fill=(150, 110, 70, 255))
    d.rounded_rectangle([238, 290, 274, 330], radius=8, fill=(70, 50, 34, 255))
    d.polygon([(248, 330), (264, 330), (260, 400), (252, 400)], fill=(30, 22, 20, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'SoyCask.png')

def aged_soy():
    # the soy bottle's older cousin: a tall dark bottle with a gold paper label, a wax seal and a cord at the neck
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([130, 410, 390, 480], fill=(0, 0, 0, 70))
    d.rounded_rectangle([160, 190, 352, 460], radius=40, fill=(34, 24, 22, 255))
    d.polygon([(200, 200), (312, 200), (286, 110), (226, 110)], fill=(34, 24, 22, 255))
    d.rounded_rectangle([222, 60, 290, 126], radius=10, fill=(40, 28, 26, 255))
    d.rounded_rectangle([214, 40, 298, 84], radius=14, fill=(170, 40, 36, 255))
    d.rounded_rectangle([160, 190, 196, 460], radius=24, fill=(70, 52, 46, 255))
    d.rounded_rectangle([184, 260, 328, 400], radius=10, fill=(226, 190, 96, 255))
    d.rounded_rectangle([196, 272, 316, 388], radius=6, fill=(244, 222, 150, 255))
    for k in range(3):
        d.line([(256, 286 + k * 34), (256, 308 + k * 34)], fill=(40, 30, 30, 255), width=12)
    d.line([(214, 132), (298, 132)], fill=(214, 176, 90, 255), width=10)
    d.line([(298, 132), (318, 180)], fill=(214, 176, 90, 255), width=7)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'AgedSoy.png')

soy_cask(); aged_soy()


# ---- the Send the order button: a roped wooden crate with a bottle's neck showing and an arrow going out
def icon_export():
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([60, 200, 330, 450], radius=16, fill=(150, 108, 66, 255))
    d.rounded_rectangle([60, 200, 330, 240], radius=12, fill=(176, 130, 82, 255))
    for x in (130, 200, 268):
        d.line([(x, 206), (x, 446)], fill=(120, 84, 50, 255), width=6)
    d.line([(60, 320), (330, 320)], fill=(226, 206, 160, 255), width=12)
    d.line([(195, 200), (195, 450)], fill=(226, 206, 160, 255), width=12)
    d.rounded_rectangle([150, 110, 196, 206], radius=10, fill=(34, 24, 22, 255))
    d.rounded_rectangle([144, 90, 202, 124], radius=10, fill=(170, 40, 36, 255))
    d.rounded_rectangle([226, 130, 266, 206], radius=10, fill=(70, 120, 90, 255))
    d.line([(350, 300), (440, 300)], fill=(255, 226, 150, 255), width=30)
    d.polygon([(430, 240), (500, 300), (430, 360)], fill=(255, 226, 150, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BarExport.png')

icon_export()

# ---- bones: the frame left when a fish is cut for a dish, and the same grilled on a plate
def fish_frame():
    for name, bone, plate in (('FishFrame', (236, 230, 214), False), ('GrilledFrame', (196, 140, 78), True)):
        S = 512
        img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
        if plate:
            d.ellipse([40, 150, 472, 420], fill=(52, 58, 70, 255))
            d.ellipse([58, 162, 454, 400], fill=(232, 228, 216, 255))
            d.ellipse([84, 180, 428, 380], fill=(244, 241, 232, 255))
        else:
            d.ellipse([70, 330, 450, 410], fill=(0, 0, 0, 60))
        dark = tuple(int(c * 0.7) for c in bone)
        # backbone, ribs above and below, tail fan, head
        d.line([(170, 285), (400, 270)], fill=dark + (255,), width=16)
        d.line([(170, 283), (400, 268)], fill=bone + (255,), width=9)
        for k in range(9):
            x = 190 + k * 22; y = 283 - k
            ln = 62 - abs(k - 3) * 6
            d.line([(x, y), (x + 14, y - ln)], fill=bone + (255,), width=6)
            d.line([(x, y), (x + 14, y + ln * 0.8)], fill=bone + (255,), width=6)
        d.polygon([(396, 269), (462, 214), (446, 270), (466, 322)], fill=bone + (255,), outline=dark + (255,))
        d.polygon([(72, 290), (120, 236), (184, 250), (190, 316), (124, 334)], fill=bone + (255,), outline=dark + (255,))
        d.ellipse([112, 262, 142, 292], fill=(40, 36, 34, 255))
        d.line([(74, 292), (130, 304)], fill=dark + (255,), width=5)
        if plate:
            for k in range(6):
                x = 200 + k * 34
                d.line([(x, 250), (x + 10, 300)], fill=(70, 44, 26, 255), width=7)        # grill marks
            d.ellipse([330, 330, 378, 362], fill=(250, 226, 96, 255))        # a wedge of citron
        img.resize((128, 128), Image.LANCZOS).save(OUT + name + '.png')

fish_frame()

# ---- the cat's bowl: a glazed dish on the floor with a few trimmings and a paw print on its side
def cat_bowl():
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([86, 330, 426, 430], fill=(0, 0, 0, 70))
    d.ellipse([90, 200, 422, 400], fill=(58, 92, 128, 255))           # the body, blue glaze
    d.ellipse([90, 170, 422, 330], fill=(84, 126, 166, 255))          # the rim
    d.ellipse([118, 190, 394, 310], fill=(40, 62, 88, 255))           # the hollow
    for x, y, w, h, c in ((170, 236, 60, 20, (232, 120, 96)), (256, 226, 70, 22, (240, 222, 210)), (300, 258, 56, 18, (206, 60, 62)), (214, 266, 64, 18, (244, 160, 130))):
        d.rounded_rectangle([x - w // 2, y - h // 2, x + w // 2, y + h // 2], radius=h // 2, fill=c + (255,))
    # paw print
    d.ellipse([236, 352, 276, 384], fill=(236, 232, 220, 255))
    for px in (226, 246, 266, 286):
        d.ellipse([px - 8, 334 - (6 if px in (246, 266) else 0), px + 8, 350 - (6 if px in (246, 266) else 0)], fill=(236, 232, 220, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'CatBowl.png')

cat_bowl()

# ---- the lucky cat: a white porcelain beckoning cat on a red stand, one paw up, a gold coin on its chest
def lucky_cat():
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    white, shade, red, gold, ink = (246, 243, 236, 255), (214, 208, 198, 255), (196, 44, 40, 255), (232, 190, 70, 255), (40, 34, 32, 255)
    d.ellipse([110, 420, 402, 480], fill=(0, 0, 0, 70))
    d.rounded_rectangle([130, 400, 382, 456], radius=14, fill=red, outline=(120, 24, 24, 255), width=5)       # the stand
    d.ellipse([150, 220, 362, 430], fill=white, outline=shade, width=6)                # body
    d.polygon([(168, 130), (176, 50), (236, 104)], fill=white, outline=shade)          # ears
    d.polygon([(344, 130), (336, 50), (276, 104)], fill=white, outline=shade)
    d.polygon([(184, 112), (188, 76), (216, 100)], fill=(240, 150, 150, 255))
    d.polygon([(328, 112), (324, 76), (296, 100)], fill=(240, 150, 150, 255))
    d.ellipse([156, 80, 356, 260], fill=white, outline=shade, width=6)                 # head
    d.rounded_rectangle([352, 96, 404, 250], radius=24, fill=white, outline=shade, width=6)      # the raised paw
    d.line([(366, 112), (366, 132)], fill=shade, width=4); d.line([(390, 112), (390, 132)], fill=shade, width=4)
    d.arc([196, 150, 244, 190], 200, 340, fill=ink, width=7)                           # smiling eyes
    d.arc([268, 150, 316, 190], 200, 340, fill=ink, width=7)
    d.polygon([(246, 194), (266, 194), (256, 206)], fill=(230, 120, 120, 255))
    d.arc([232, 198, 258, 224], 20, 160, fill=ink, width=5); d.arc([254, 198, 280, 224], 20, 160, fill=ink, width=5)
    for dy in (-8, 4):
        d.line([(170, 196 + dy), (214, 202 + dy // 2)], fill=ink, width=3); d.line([(342, 196 + dy), (298, 202 + dy // 2)], fill=ink, width=3)
    d.rounded_rectangle([186, 246, 326, 268], radius=10, fill=red)                     # collar
    d.ellipse([240, 258, 272, 290], fill=gold, outline=(150, 110, 30, 255), width=4)   # bell
    d.ellipse([206, 300, 306, 400], fill=gold, outline=(150, 110, 30, 255), width=6)   # the coin
    d.rectangle([244, 330, 268, 370], outline=(150, 110, 30, 255), width=6)
    d.ellipse([150, 380, 214, 424], fill=white, outline=shade, width=5)                # feet
    d.ellipse([298, 380, 362, 424], fill=white, outline=shade, width=5)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'LuckyCat.png')

lucky_cat()

# ---- quality on the plate: a thin gold ring with a glint, drawn over masterwork dishes, and a soft golden
# light, drawn (additively) under the ring on legendary ones
def plate_marks():
    import math
    from PIL import ImageFilter
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([12, 12, 500, 500], outline=(120, 86, 20, 200), width=14)
    d.ellipse([15, 15, 497, 497], outline=(238, 196, 76, 255), width=8)
    d.arc([15, 15, 497, 497], 200, 250, fill=(255, 240, 180, 255), width=8)
    cx, cy = 426, 86                                   # the glint: a four-pointed star at the upper right
    for r, w, col in ((58, 0, (255, 246, 200, 255)),):
        d.polygon([(cx, cy - r), (cx + 9, cy - 9), (cx + r, cy), (cx + 9, cy + 9), (cx, cy + r), (cx - 9, cy + 9), (cx - r, cy), (cx - 9, cy - 9)], fill=col)
    d.ellipse([cx - 9, cy - 9, cx + 9, cy + 9], fill=(255, 255, 255, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'PlateRim.png')
    g = Image.new('RGBA', (S, S), (0, 0, 0, 255)); gd = ImageDraw.Draw(g)
    for k in range(40, 0, -1):
        r = 240 * k / 40.0; v = int(70 * (1 - k / 40.0) ** 1.5)
        gd.ellipse([256 - r, 256 - r, 256 + r, 256 + r], fill=(v, int(v * 0.8), int(v * 0.35), 255))
    g = g.filter(ImageFilter.GaussianBlur(10))
    g.resize((128, 128), Image.LANCZOS).save(OUT + 'PlateGlow.png')

plate_marks()

# ---- the noren: a split indigo curtain on a wooden rod, three panels, the house's mark (a fish) in white
def noren():
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    wood, wood2 = (150, 104, 62, 255), (104, 70, 40, 255)
    indigo, deep, pale = (38, 58, 120, 255), (24, 38, 84, 255), (240, 238, 228, 255)
    d.ellipse([40, 440, 472, 486], fill=(0, 0, 0, 50))
    d.rounded_rectangle([14, 96, 498, 128], radius=14, fill=wood, outline=wood2, width=5)      # the rod
    for k in range(3):
        x0 = 34 + k * 150; x1 = x0 + 140
        d.polygon([(x0, 118), (x1, 118), (x1 + (4 if k < 2 else 0), 400 + (k % 2) * 14), (x0 - (4 if k > 0 else 0), 408 - (k % 2) * 10)], fill=indigo, outline=deep)
        d.line([(x0 + 22, 130), (x0 + 18, 392)], fill=deep, width=5)                   # a fold
        d.line([(x1 - 26, 130), (x1 - 22, 392)], fill=(58, 82, 150, 255), width=5)     # and its light side
        for lx in (x0 + 26, x1 - 26):
            d.rectangle([lx - 9, 88, lx + 9, 136], fill=deep)                           # the loops over the rod
    # the mark, across the middle panel: a simple fish
    d.ellipse([206, 222, 300, 282], fill=pale)
    d.polygon([(296, 252), (330, 224), (330, 280)], fill=pale)
    d.ellipse([222, 240, 234, 252], fill=indigo)
    d.line([(60, 300), (150, 300)], fill=pale, width=8); d.line([(364, 300), (452, 300)], fill=pale, width=8)
    d.line([(60, 320), (150, 320)], fill=pale, width=4); d.line([(364, 320), (452, 320)], fill=pale, width=4)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'Noren.png')

noren()

# ---- the catch board's Prep list button: a slip of paper with three ticked lines, and a knife across its corner
def prep_list():
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([104, 52, 408, 468], radius=14, fill=(60, 50, 40, 90))
    d.rounded_rectangle([92, 40, 396, 456], radius=14, fill=(244, 236, 214, 255), outline=(150, 128, 96, 255), width=6)
    d.rounded_rectangle([196, 22, 292, 70], radius=12, fill=(150, 104, 62, 255))
    for r in range(3):
        y = 150 + r * 96
        d.rounded_rectangle([128, y - 26, 180, y + 26], radius=8, outline=(90, 78, 62, 255), width=7)
        if r < 2:
            d.line([(138, y), (152, y + 16), (178, y - 22)], fill=(60, 150, 80, 255), width=11, joint='curve')
        d.line([(208, y - 10), (360, y - 10)], fill=(90, 78, 62, 255), width=9)
        d.line([(208, y + 14), (310 - r * 24, y + 14)], fill=(150, 136, 112, 255), width=7)
    # the knife
    d.polygon([(300, 470), (470, 300), (490, 330), (350, 480)], fill=(214, 220, 226, 255), outline=(110, 118, 126, 255))
    d.line([(262, 500), (318, 452)], fill=(70, 50, 36, 255), width=30)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'PrepList.png')

prep_list()

# ---- the bottle shelf: a two-tier wooden shelf seen from the front, empty (the bottles are drawn on it by the
# code, one per regular with a kept bottle), and the bottle itself in pale glaze so it can be tinted
def bottle_shelf():
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    wood, dark, lite = (150, 104, 62, 255), (104, 70, 40, 255), (182, 134, 86, 255)
    d.ellipse([70, 440, 442, 492], fill=(0, 0, 0, 70))
    d.rounded_rectangle([64, 40, 448, 470], radius=14, fill=dark)                       # the back board
    d.rounded_rectangle([84, 58, 428, 232], radius=6, fill=(84, 56, 34, 255))           # upper recess
    d.rounded_rectangle([84, 262, 428, 438], radius=6, fill=(84, 56, 34, 255))          # lower recess
    for y in (232, 438):
        d.rectangle([64, y, 448, y + 30], fill=wood); d.line([(64, y + 3), (448, y + 3)], fill=lite, width=6)
        d.line([(64, y + 30), (448, y + 30)], fill=(70, 46, 28, 255), width=5)
    d.rectangle([64, 40, 84, 470], fill=wood); d.rectangle([428, 40, 448, 470], fill=wood)
    d.rectangle([64, 30, 448, 58], fill=wood); d.line([(64, 34), (448, 34)], fill=lite, width=6)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BottleShelf.png')
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    body, shade, label = (238, 238, 232, 255), (190, 190, 184, 255), (250, 246, 230, 255)
    d.rounded_rectangle([150, 190, 362, 500], radius=44, fill=body, outline=shade, width=14)
    d.polygon([(170, 220), (220, 110), (292, 110), (342, 220)], fill=body, outline=shade)
    d.rounded_rectangle([212, 30, 300, 130], radius=14, fill=body, outline=shade, width=12)
    d.rounded_rectangle([204, 14, 308, 56], radius=10, fill=(120, 90, 60, 255))
    d.rectangle([176, 290, 336, 420], fill=label, outline=(120, 110, 96, 255), width=8)
    d.line([(256, 310), (256, 400)], fill=(60, 54, 50, 255), width=16)
    d.line([(188, 220), (188, 470)], fill=(255, 255, 255, 255), width=14)
    img.resize((64, 128), Image.LANCZOS).save(OUT + 'ShelfBottle.png')

bottle_shelf()

# ---- the clean bill certificate: a framed sheet on a little stand, with a dull grey seal; and the gold seal
# that the code draws over it while the bar's last inspection was clean (same size, transparent but for the seal)
def certificate():
    import math
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    wood, dark, paper, ink = (150, 104, 62, 255), (104, 70, 40, 255), (246, 240, 222, 255), (90, 82, 72, 255)
    d.ellipse([130, 440, 382, 490], fill=(0, 0, 0, 70))
    d.line([(200, 380), (170, 468)], fill=dark, width=20); d.line([(312, 380), (342, 468)], fill=dark, width=20)
    d.rounded_rectangle([104, 60, 408, 400], radius=10, fill=wood, outline=dark, width=8)
    d.rectangle([132, 88, 380, 372], fill=paper, outline=(200, 190, 166, 255), width=4)
    d.line([(176, 124), (336, 124)], fill=ink, width=12)
    for k, w in enumerate((180, 150, 170, 120)):
        d.line([(256 - w // 2, 168 + k * 30), (256 + w // 2, 168 + k * 30)], fill=(160, 150, 136, 255), width=7)
    d.ellipse([268, 286, 340, 358], fill=(150, 150, 146, 255), outline=(110, 110, 106, 255), width=5)        # the dull seal
    d.line([(160, 330), (240, 330)], fill=ink, width=6)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'Certificate.png')
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.polygon([(286, 340), (276, 396), (300, 378), (318, 398), (316, 340)], fill=(196, 44, 40, 255))          # ribbon
    pts = []
    for k in range(24):
        a = k * math.pi / 12; r = 44 if k % 2 == 0 else 36
        pts.append((304 + r * math.cos(a), 322 + r * math.sin(a)))
    d.polygon(pts, fill=(236, 194, 70, 255), outline=(160, 118, 30, 255))
    d.ellipse([280, 298, 328, 346], fill=(250, 220, 110, 255), outline=(160, 118, 30, 255), width=4)
    d.line([(292, 322), (301, 332), (318, 310)], fill=(160, 118, 30, 255), width=7, joint='curve')
    d.line([(336, 268), (336, 296)], fill=(255, 255, 240, 255), width=6); d.line([(322, 282), (350, 282)], fill=(255, 255, 240, 255), width=6)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'CertificateSeal.png')

certificate()

# ---- the Scrub down button: a wooden bucket with suds, and a scrubbing brush leaning on it
def scrub_down():
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    wood, dark, band = (170, 122, 74, 255), (112, 76, 44, 255), (96, 104, 112, 255)
    d.ellipse([70, 410, 400, 480], fill=(0, 0, 0, 70))
    d.polygon([(96, 190), (360, 190), (330, 450), (126, 450)], fill=wood, outline=dark)
    for k in range(1, 5):
        x0 = 96 + k * 52.8; x1 = 126 + k * 40.8
        d.line([(x0, 190), (x1, 450)], fill=dark, width=5)
    d.polygon([(101, 240), (355, 240), (351, 272), (105, 272)], fill=band)
    d.polygon([(118, 380), (338, 380), (334, 412), (122, 412)], fill=band)
    d.arc([110, 60, 346, 330], 180, 360, fill=band, width=12)                         # handle
    d.ellipse([96, 160, 360, 222], fill=(210, 232, 244, 255), outline=dark, width=6)  # water
    for (x, y, r) in ((150, 176, 26), (196, 160, 32), (250, 170, 28), (300, 180, 24), (226, 196, 20)):
        d.ellipse([x - r, y - r, x + r, y + r], fill=(250, 252, 255, 255), outline=(190, 210, 226, 255), width=4)
    # the brush
    d.rounded_rectangle([330, 330, 480, 380], radius=16, fill=(196, 150, 96, 255), outline=dark, width=6)
    for k in range(9):
        x = 340 + k * 16
        d.line([(x, 380), (x - 4, 428)], fill=(236, 226, 190, 255), width=8)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'ScrubDown.png')

scrub_down()

# ---- proper fireworks: one burst in each of three colours, bright on nothing, to be drawn glowing and growing
# by the map component (BarMap.DrawBursts). Streaks from the middle, each ending in a star, and a few loose sparks.
def fireworks():
    import math
    S = 512
    for name, core, tip in (('FireworkRed', (255, 120, 90), (255, 220, 200)), ('FireworkGold', (255, 200, 80), (255, 250, 210)), ('FireworkBlue', (110, 170, 255), (220, 240, 255))):
        rnd = random.Random(len(name) * 7 + ord(name[8]))
        img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
        rays = 22
        for k in range(rays):
            a = 2 * math.pi * k / rays + rnd.uniform(-0.08, 0.08)
            r1 = rnd.uniform(170, 236); r0 = rnd.uniform(40, 70)
            steps = 14
            for j in range(steps):                          # a streak that brightens toward its end
                f0 = j / steps; f1 = (j + 1) / steps
                x0 = 256 + math.cos(a) * (r0 + (r1 - r0) * f0); y0 = 256 + math.sin(a) * (r0 + (r1 - r0) * f0)
                x1 = 256 + math.cos(a) * (r0 + (r1 - r0) * f1); y1 = 256 + math.sin(a) * (r0 + (r1 - r0) * f1)
                d.line([(x0, y0), (x1, y1)], fill=core + (int(60 + 180 * f1),), width=5)
            x = 256 + math.cos(a) * r1; y = 256 + math.sin(a) * r1
            d.ellipse([x - 11, y - 11, x + 11, y + 11], fill=core + (255,))
            d.ellipse([x - 5, y - 5, x + 5, y + 5], fill=tip + (255,))
        for k in range(40):
            a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(60, 240); x = 256 + math.cos(a) * r; y = 256 + math.sin(a) * r
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=tip + (rnd.randint(120, 230),))
        d.ellipse([236, 236, 276, 276], fill=tip + (150,))
        img.resize((256, 256), Image.LANCZOS).save(OUT + name + '.png')

fireworks()

# ---- the jade tea set: a small round pot and three cups on a dark lacquer tray, all in pale green jade
def tea_set():
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    jade, deep, lite, tray = (140, 200, 160, 255), (84, 146, 110, 255), (206, 238, 216, 255), (58, 36, 32, 255)
    d.ellipse([50, 380, 462, 470], fill=(0, 0, 0, 70))
    d.rounded_rectangle([44, 300, 468, 440], radius=40, fill=tray, outline=(30, 18, 16, 255), width=8)
    d.rounded_rectangle([64, 316, 448, 420], radius=30, outline=(150, 40, 36, 255), width=5)
    # the pot
    d.arc([300, 150, 420, 290], 260, 100, fill=deep, width=18)                         # handle
    d.polygon([(150, 210), (86, 170), (96, 150), (176, 180)], fill=jade, outline=deep) # spout
    d.ellipse([140, 130, 360, 350], fill=jade, outline=deep, width=8)
    d.ellipse([170, 150, 250, 210], fill=lite)                                         # shine
    d.ellipse([190, 106, 310, 160], fill=jade, outline=deep, width=7)                  # lid
    d.ellipse([234, 84, 266, 116], fill=deep)
    # three cups
    for x in (110, 300, 400):
        d.polygon([(x - 38, 350), (x + 38, 350), (x + 28, 408), (x - 28, 408)], fill=jade, outline=deep)
        d.ellipse([x - 38, 338, x + 38, 362], fill=(196, 150, 70, 255), outline=deep, width=5)   # tea
        d.line([(x - 26, 366), (x - 22, 398)], fill=lite, width=6)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'TeaSet.png')

tea_set()

# ---- matcha: a dark bowl heaped with bright green powder, and a bamboo whisk lying beside it
def matcha():
    S = 512
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    bowl, rim, green, pale, bamboo = (52, 46, 44, 255), (90, 80, 74, 255), (118, 176, 60, 255), (170, 214, 96, 255), (214, 188, 120, 255)
    d.ellipse([70, 400, 440, 470], fill=(0, 0, 0, 70))
    d.pieslice([70, 150, 350, 470], 0, 180, fill=bowl)
    d.ellipse([70, 262, 350, 358], fill=rim, outline=(30, 26, 24, 255), width=6)
    d.ellipse([92, 274, 328, 346], fill=green)
    d.pieslice([120, 230, 300, 380], 180, 360, fill=green)                              # the heap
    d.ellipse([160, 248, 230, 290], fill=pale)
    for (x, y) in ((250, 300), (140, 316), (212, 326), (282, 322)):
        d.ellipse([x - 7, y - 5, x + 7, y + 5], fill=pale)
    # the whisk
    d.rounded_rectangle([372, 160, 420, 300], radius=10, fill=bamboo, outline=(150, 124, 70, 255), width=5)
    d.line([(372, 250), (420, 250)], fill=(60, 50, 40, 255), width=8)
    for k in range(7):
        x = 366 + k * 10
        d.line([(396, 300), (x - 6 + k * 2, 420)], fill=bamboo, width=6)
    d.arc([352, 380, 440, 440], 0, 180, fill=(150, 124, 70, 255), width=5)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'Matcha.png')

matcha()


def swim_fish():
    # the plain picture of a swimming fish, seen from above; only shown if the fish it is has no picture of its own
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.polygon([(40, 256), (130, 170), (130, 342)], fill=(70, 96, 120, 255))                # tail
    d.ellipse([110, 176, 470, 336], fill=(96, 132, 160, 255), outline=(40, 58, 76, 255), width=8)
    d.polygon([(250, 180), (300, 120), (340, 184)], fill=(70, 96, 120, 255))               # fins
    d.polygon([(250, 332), (300, 392), (340, 328)], fill=(70, 96, 120, 255))
    d.ellipse([160, 200, 420, 262], fill=(140, 176, 200, 255))                              # the light along its back
    d.ellipse([410, 236, 436, 262], fill=(20, 26, 34, 255))                                 # eye
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'SwimFish.png')


swim_fish()


def followers_night():
    # the button for a followers' night: three heads at the bar under a gold star
    import math
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for cx, col in ((140, (196, 150, 120, 255)), (256, (224, 184, 150, 255)), (372, (170, 128, 100, 255))):
        d.ellipse([cx - 62, 300, cx + 62, 420], fill=(70, 86, 120, 255), outline=(30, 38, 56, 255), width=8)
        d.ellipse([cx - 46, 210, cx + 46, 302], fill=col, outline=(60, 38, 22, 255), width=8)
    d.rounded_rectangle([40, 380, 472, 450], radius=18, fill=(120, 78, 44, 255), outline=(60, 38, 22, 255), width=8)
    pts = []
    for i in range(10):
        r = 92 if i % 2 == 0 else 40
        a = -math.pi / 2 + i * math.pi / 5
        pts.append((256 + r * math.cos(a), 110 + r * math.sin(a)))
    d.polygon(pts, fill=(250, 204, 70, 255), outline=(150, 104, 20, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'FollowersNight.png')


followers_night()


def ambergris():
    # a grey, waxy lump with a pale bloom and a few darker veins
    S = 512
    rnd = random.Random(140)
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    pts = [(120, 300), (150, 200), (230, 140), (330, 150), (410, 220), (420, 320), (350, 390), (230, 400), (150, 370)]
    d.polygon(pts, fill=(150, 148, 138, 255), outline=(70, 68, 62, 255))
    d.line(pts + [pts[0]], fill=(70, 68, 62, 255), width=10)
    d.polygon([(170, 250), (240, 180), (330, 190), (300, 250), (220, 280)], fill=(196, 194, 180, 255))
    for i in range(7):
        x, y = rnd.randint(170, 370), rnd.randint(200, 360)
        d.line([(x, y), (x + rnd.randint(-50, 50), y + rnd.randint(-30, 30))], fill=(104, 100, 92, 255), width=6)
    for i in range(12):
        x, y = rnd.randint(170, 380), rnd.randint(190, 370)
        d.ellipse([x, y, x + 10, y + 10], fill=(222, 216, 190, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Ambergris.png')


ambergris()


def menu_stand():
    # a small wooden lectern seen from the front, a sheet of paper with brushed lines on its slope
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([150, 420, 362, 470], fill=(0, 0, 0, 60))
    d.rectangle([236, 250, 276, 440], fill=(120, 78, 44, 255), outline=(52, 32, 18, 255), width=8)
    d.rectangle([180, 430, 332, 456], fill=(104, 66, 38, 255), outline=(52, 32, 18, 255), width=8)
    d.polygon([(120, 110), (392, 110), (420, 280), (92, 280)], fill=(150, 100, 58, 255), outline=(52, 32, 18, 255))
    d.line([(120, 110), (392, 110), (420, 280), (92, 280), (120, 110)], fill=(52, 32, 18, 255), width=10)
    d.polygon([(150, 130), (362, 130), (382, 260), (130, 260)], fill=(240, 232, 208, 255))
    for i in range(5):
        y = 150 + i * 22
        d.line([(160 - i * 3, y), (330 + i * 3 - (i % 2) * 60, y)], fill=(40, 36, 34, 255), width=7)
    d.ellipse([340, 228, 366, 254], fill=(190, 40, 34, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'MenuStand.png')


menu_stand()


def herb_shelf():
    # two wooden shelves on side posts, three clay pots of green herbs on each
    S = 512
    rnd = random.Random(155)
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([110, 430, 402, 476], fill=(0, 0, 0, 60))
    for x in (110, 372):
        d.rectangle([x, 90, x + 30, 450], fill=(120, 78, 44, 255), outline=(52, 32, 18, 255), width=8)
    for y in (240, 420):
        d.rectangle([96, y, 416, y + 26], fill=(150, 100, 58, 255), outline=(52, 32, 18, 255), width=8)
        for k in range(3):
            cx = 176 + k * 80
            for i in range(9):
                gx, gy = cx + rnd.randint(-30, 30), y - 78 + rnd.randint(-34, 16)
                g = (rnd.randint(50, 90), rnd.randint(140, 190), rnd.randint(50, 80), 255)
                d.ellipse([gx - 16, gy - 12, gx + 16, gy + 12], fill=g, outline=(28, 70, 30, 255), width=4)
            d.polygon([(cx - 28, y - 60), (cx + 28, y - 60), (cx + 20, y), (cx - 20, y)], fill=(186, 96, 60, 255), outline=(84, 40, 24, 255))
            d.line([(cx - 28, y - 60), (cx + 28, y - 60)], fill=(84, 40, 24, 255), width=8)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'HerbShelf.png')


herb_shelf()


def pickled_fish():
    # a small brown crock seen from above at an angle, two silver fish in brine, a slice of something red
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([70, 130, 442, 440], fill=(112, 70, 42, 255), outline=(48, 28, 16, 255), width=12)
    d.ellipse([112, 168, 400, 396], fill=(196, 188, 140, 255), outline=(74, 46, 26, 255), width=10)
    for (x, y, r) in ((150, 230, 0), (190, 300, 1)):
        d.polygon([(x, y + 30), (x + 60, y), (x + 150, y + 10), (x + 200, y + 34), (x + 150, y + 58), (x + 60, y + 62)], fill=(176, 188, 198, 255), outline=(60, 70, 84, 255))
        d.polygon([(x + 190, y + 34), (x + 232, y + 8), (x + 232, y + 60)], fill=(150, 164, 178, 255), outline=(60, 70, 84, 255))
        d.line([(x + 50, y + 30), (x + 170, y + 34)], fill=(110, 124, 140, 255), width=6)
        d.ellipse([x + 22, y + 20, x + 36, y + 34], fill=(30, 30, 36, 255))
    d.ellipse([300, 190, 350, 240], fill=(200, 60, 50, 255), outline=(110, 26, 22, 255), width=6)
    d.ellipse([140, 330, 164, 354], fill=(236, 230, 200, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PickledFish.png')


pickled_fish()


def vintage_soy():
    # the aged soy bottle, darkened, with a gold seal on a red ribbon (made from AgedSoy.png)
    from PIL import ImageEnhance
    im = Image.open(OUT + 'AgedSoy.png').convert('RGBA')
    r, g, b, a = im.split()
    dark = ImageEnhance.Brightness(Image.merge('RGB', (r, g, b))).enhance(0.7)
    out = Image.merge('RGBA', tuple(dark.split()) + (a,))
    d = ImageDraw.Draw(out)
    w, h = out.size
    d.ellipse([w * 0.56, h * 0.50, w * 0.76, h * 0.70], fill=(222, 180, 60, 255), outline=(120, 84, 20, 255))
    d.line([(w * 0.60, h * 0.68), (w * 0.56, h * 0.82)], fill=(190, 40, 34, 255), width=max(2, w // 40))
    d.line([(w * 0.70, h * 0.68), (w * 0.74, h * 0.82)], fill=(190, 40, 34, 255), width=max(2, w // 40))
    out.save(OUT + 'VintageSoy.png')


vintage_soy()


def old_iron():
    # a harpoon standing out of the whale's back, seen from above: barbed head down (buried end), shaft, a frayed line
    S = 512
    im = Image.new('RGBA', (S // 4, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    w = S // 4
    cx = w // 2
    d.ellipse([cx - 26, 20, cx + 26, 70], fill=(40, 18, 16, 255))                      # the wound it stands in
    d.rectangle([cx - 7, 44, cx + 7, 430], fill=(92, 96, 104, 255), outline=(30, 32, 36, 255), width=3)
    for y in range(90, 420, 46):
        d.ellipse([cx - 10, y, cx + 10, y + 16], fill=(130, 74, 40, 255))              # rust
    d.rectangle([cx - 12, 400, cx + 12, 470], fill=(110, 76, 44, 255), outline=(48, 30, 16, 255), width=3)
    d.ellipse([cx - 16, 462, cx + 16, 494], outline=(60, 62, 70, 255), width=6)        # the ring
    d.line([(cx + 12, 480), (cx + 40, 440), (cx + 30, 380), (cx + 46, 330)], fill=(196, 180, 140, 255), width=5)
    im.resize((w // 4 * 2, S // 4 * 2), Image.LANCZOS).save(OUT + '../Leviathan/OldIron.png')


old_iron()


def patron_seat():
    # a round stool seen from above at an angle: dark legs, a deep red silk cushion with gold piping and a tassel
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([110, 380, 402, 450], fill=(0, 0, 0, 60))
    for x in (150, 330):
        d.rectangle([x, 300, x + 32, 430], fill=(70, 44, 26, 255), outline=(30, 18, 10, 255), width=8)
    d.ellipse([96, 200, 416, 380], fill=(104, 66, 38, 255), outline=(40, 24, 12, 255), width=10)
    d.ellipse([106, 150, 406, 330], fill=(150, 24, 34, 255), outline=(214, 170, 60, 255), width=12)
    d.ellipse([170, 180, 330, 270], fill=(182, 40, 48, 255))
    d.ellipse([240, 224, 272, 256], fill=(214, 170, 60, 255), outline=(120, 84, 20, 255), width=4)
    d.line([(390, 290), (420, 360)], fill=(214, 170, 60, 255), width=8)
    d.ellipse([408, 352, 436, 392], fill=(214, 170, 60, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PatronSeat.png')


patron_seat()


def painted_screen():
    # four folding panels, gold ground, reeds and a white heron, dark lacquer frame; 2 cells wide
    W, H = 840, 480
    rnd = random.Random(167)
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([60, 420, 780, 470], fill=(0, 0, 0, 60))
    for k in range(4):
        x0 = 60 + k * 180
        skew = 14 if k % 2 == 0 else -14
        pts = [(x0, 70 + skew), (x0 + 180, 70 - skew), (x0 + 180, 430 - skew), (x0, 430 + skew)]
        d.polygon(pts, fill=(206 - k * 6, 166 - k * 5, 70, 255), outline=(30, 18, 14, 255))
        d.line(pts + [pts[0]], fill=(30, 18, 14, 255), width=10)
        for i in range(7):
            rx = x0 + 20 + rnd.randint(0, 140)
            d.line([(rx, 420), (rx + rnd.randint(-20, 20), 250 + rnd.randint(0, 80))], fill=(70, 96, 50, 255), width=6)
    # the heron, across the middle panels
    d.ellipse([360, 220, 470, 300], fill=(244, 244, 238, 255), outline=(90, 90, 96, 255), width=4)
    d.line([(450, 240), (490, 150), (470, 120)], fill=(244, 244, 238, 255), width=16)
    d.polygon([(470, 112), (530, 124), (472, 134)], fill=(220, 150, 50, 255))
    d.line([(400, 296), (396, 400)], fill=(60, 60, 66, 255), width=6)
    d.line([(430, 296), (440, 400)], fill=(60, 60, 66, 255), width=6)
    d.ellipse([640, 100, 720, 180], fill=(200, 50, 40, 255))
    im.resize((W // 4, H // 4), Image.LANCZOS).save(OUT + 'PaintedScreen.png')


painted_screen()


def pressed_cake():
    # three tiers of pressed sushi on a board: white rice bands, a different fish on each (red, orange, silver), roe on top
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([60, 400, 452, 480], fill=(96, 62, 36, 255), outline=(44, 26, 14, 255), width=10)
    tiers = [(90, 300, 422, 430, (190, 44, 40, 255)), (140, 200, 372, 320, (236, 130, 60, 255)), (190, 110, 322, 215, (186, 196, 206, 255))]
    for (x0, y0, x1, y1, fish) in tiers:
        d.rectangle([x0, y0 + 26, x1, y1], fill=(246, 244, 232, 255), outline=(120, 116, 100, 255), width=6)
        d.rectangle([x0, y0, x1, y0 + 30], fill=fish, outline=(60, 30, 26, 255), width=6)
        for x in range(x0 + 30, x1 - 10, 44):
            d.line([(x, y0 + 4), (x - 12, y0 + 26)], fill=(255, 255, 255, 150), width=5)
    for (x, y) in ((232, 92), (256, 84), (280, 92), (256, 102)):
        d.ellipse([x - 12, y - 12, x + 12, y + 12], fill=(240, 110, 40, 255), outline=(150, 50, 20, 255), width=3)
    d.polygon([(322, 110), (366, 70), (350, 124)], fill=(70, 150, 70, 255), outline=(28, 70, 30, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PressedCake.png')


pressed_cake()


def perfume():
    # a small squat bottle of amber scent with a grey stopper
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([150, 220, 362, 440], radius=46, fill=(214, 226, 232, 255), outline=(52, 66, 78, 255), width=12)
    d.rounded_rectangle([172, 300, 340, 420], radius=30, fill=(226, 170, 70, 255))
    d.rectangle([222, 160, 290, 226], fill=(200, 212, 220, 255), outline=(52, 66, 78, 255), width=12)
    d.ellipse([196, 80, 316, 176], fill=(150, 150, 146, 255), outline=(60, 60, 58, 255), width=12)
    d.line([(190, 250), (190, 400)], fill=(255, 255, 255, 200), width=14)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Perfume.png')


perfume()


def bar_snacks():
    # a small dark bowl heaped with crisp golden fish frames
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(179)
    for k in range(16):
        x = rnd.randint(150, 330); y = rnd.randint(170, 270); a = rnd.randint(-40, 40)
        col = rnd.choice([(214, 160, 70, 255), (190, 130, 50, 255), (230, 186, 100, 255)])
        d.line([(x, y), (x + 70, y + a)], fill=(90, 54, 20, 255), width=22)
        d.line([(x, y), (x + 70, y + a)], fill=col, width=12)
    d.pieslice([90, 130, 422, 470], 0, 180, fill=(52, 44, 58, 255), outline=(20, 16, 24, 255), width=12)
    d.line([(90, 300), (422, 300)], fill=(20, 16, 24, 255), width=12)
    d.arc([130, 200, 382, 440], 20, 80, fill=(120, 110, 130, 255), width=10)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'BarSnacks.png')


bar_snacks()


def miso():
    # a round wooden tub of brown paste with a paddle in it
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rectangle([110, 220, 402, 440], fill=(196, 150, 96, 255), outline=(70, 44, 22, 255), width=12)
    for x in (184, 256, 328):
        d.line([(x, 226), (x, 434)], fill=(120, 84, 46, 255), width=6)
    d.rectangle([104, 270, 408, 296], fill=(70, 60, 54, 255))
    d.rectangle([104, 380, 408, 406], fill=(70, 60, 54, 255))
    d.ellipse([110, 170, 402, 270], fill=(140, 82, 40, 255), outline=(70, 44, 22, 255), width=12)
    d.ellipse([160, 190, 300, 240], fill=(164, 100, 52, 255))
    d.line([(300, 220), (400, 90)], fill=(70, 44, 22, 255), width=34)
    d.line([(300, 220), (400, 90)], fill=(226, 196, 140, 255), width=20)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Miso.png')


miso()


def cat_bowl():
    # a shallow blue dish seen from above with a fish trimming in it
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([96, 96, 416, 416], fill=(74, 110, 160, 255), outline=(26, 40, 66, 255), width=14)
    d.ellipse([150, 150, 362, 362], fill=(196, 214, 232, 255), outline=(40, 60, 96, 255), width=8)
    d.polygon([(200, 256), (280, 216), (320, 256), (280, 296)], fill=(226, 150, 130, 255), outline=(120, 60, 50, 255))
    d.polygon([(200, 256), (166, 226), (172, 286)], fill=(226, 150, 130, 255), outline=(120, 60, 50, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'CatBowl.png')


cat_bowl()


def old_iron_trophy():
    # a bent, rusted harpoon lying across a low wooden stand (2x1, drawn 1024x512, saved 256x128)
    im = Image.new('RGBA', (1024, 512), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for x in (260, 760):
        d.polygon([(x - 50, 430), (x + 50, 430), (x + 24, 300), (x - 24, 300)], fill=(110, 74, 44, 255), outline=(48, 30, 16, 255))
        d.rectangle([x - 70, 420, x + 70, 450], fill=(86, 56, 32, 255), outline=(48, 30, 16, 255), width=8)
    pts = [(90, 300), (360, 270), (640, 286), (880, 250)]
    d.line(pts, fill=(40, 30, 26, 255), width=34, joint='curve')
    d.line(pts, fill=(124, 92, 70, 255), width=20, joint='curve')
    rnd = random.Random(190)
    for k in range(26):
        x = rnd.randint(110, 860); y = 300 - int((x - 90) * 0.06) + rnd.randint(-8, 8)
        d.ellipse([x - 7, y - 5, x + 7, y + 5], fill=(160, 84, 40, 255))
    d.polygon([(880, 250), (850, 190), (990, 236), (872, 300)], fill=(96, 86, 84, 255), outline=(34, 28, 26, 255))
    d.polygon([(880, 250), (836, 214), (858, 250)], fill=(96, 86, 84, 255), outline=(34, 28, 26, 255))
    d.ellipse([60, 278, 110, 328], outline=(40, 30, 26, 255), width=12)
    im.resize((256, 128), Image.LANCZOS).save(OUT + '../Leviathan/OldIronTrophy.png')


old_iron_trophy()


def luck_coin():
    # a small dark wood frame, cream mount, one silver coin
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rectangle([96, 96, 416, 416], fill=(92, 58, 34, 255), outline=(40, 24, 12, 255), width=14)
    d.rectangle([140, 140, 372, 372], fill=(236, 228, 204, 255), outline=(120, 100, 70, 255), width=6)
    d.ellipse([196, 196, 316, 316], fill=(200, 206, 214, 255), outline=(90, 96, 106, 255), width=10)
    d.arc([212, 212, 300, 300], 200, 320, fill=(255, 255, 255, 255), width=8)
    d.rectangle([236, 244, 276, 268], outline=(120, 126, 136, 255), width=6)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'LuckCoin.png')


luck_coin()


def bar_dress():
    # four small ornaments for the bar's corner, one a season
    S = 512
    def new():
        im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
        return im, ImageDraw.Draw(im)
    rnd = random.Random(193)
    # spring: a branch of blossom
    im, d = new()
    d.line([(90, 440), (220, 300), (300, 200), (420, 110)], fill=(74, 46, 30, 255), width=20, joint='curve')
    d.line([(220, 300), (170, 190)], fill=(74, 46, 30, 255), width=12)
    d.line([(300, 200), (390, 230)], fill=(74, 46, 30, 255), width=12)
    for (x, y) in ((170, 190), (240, 270), (300, 190), (390, 230), (420, 110), (350, 150), (130, 390), (210, 150)):
        for k in range(5):
            import math
            a = k * 1.2566
            d.ellipse([x + 26 * math.cos(a) - 22, y + 26 * math.sin(a) - 22, x + 26 * math.cos(a) + 22, y + 26 * math.sin(a) + 22], fill=(250, 196, 214, 255), outline=(200, 120, 150, 255), width=3)
        d.ellipse([x - 10, y - 10, x + 10, y + 10], fill=(236, 110, 140, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Dress_Spring.png')
    # summer: a glass wind chime with a paper slip
    im, d = new()
    d.line([(256, 40), (256, 120)], fill=(60, 60, 70, 255), width=8)
    d.pieslice([156, 110, 356, 330], 180, 360, fill=(170, 214, 236, 220), outline=(50, 90, 120, 255), width=10)
    d.line([(156, 220), (356, 220)], fill=(50, 90, 120, 255), width=10)
    d.arc([186, 140, 300, 260], 190, 260, fill=(255, 255, 255, 255), width=10)
    d.ellipse([196, 150, 236, 190], fill=(236, 90, 80, 255))
    d.line([(256, 220), (256, 300)], fill=(60, 60, 70, 255), width=6)
    d.polygon([(226, 300), (286, 300), (296, 470), (236, 470)], fill=(246, 242, 226, 255), outline=(120, 110, 90, 255))
    d.line([(250, 330), (262, 440)], fill=(70, 110, 170, 255), width=8)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Dress_Summer.png')
    # autumn: a spray of maple leaves
    im, d = new()
    d.line([(110, 450), (250, 300), (400, 150)], fill=(74, 46, 30, 255), width=16, joint='curve')
    import math
    for (x, y, c) in ((180, 330, (214, 70, 40, 255)), (270, 250, (236, 130, 40, 255)), (350, 190, (200, 50, 36, 255)), (300, 340, (240, 170, 50, 255)), (210, 220, (226, 96, 40, 255)), (400, 130, (236, 130, 40, 255))):
        pts = []
        for k in range(14):
            a = k * math.pi / 7
            r = 62 if k % 2 == 0 else 26
            pts.append((x + r * math.cos(a), y + r * math.sin(a)))
        d.polygon(pts, fill=c, outline=(110, 34, 20, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Dress_Fall.png')
    # winter: a small iron brazier with coals
    im, d = new()
    d.polygon([(130, 250), (382, 250), (340, 400), (172, 400)], fill=(58, 56, 64, 255), outline=(22, 20, 26, 255))
    d.rectangle([180, 400, 204, 460], fill=(40, 38, 46, 255)); d.rectangle([308, 400, 332, 460], fill=(40, 38, 46, 255))
    d.ellipse([130, 215, 382, 285], fill=(40, 30, 30, 255), outline=(22, 20, 26, 255), width=8)
    for k in range(9):
        x = rnd.randint(170, 340); y = rnd.randint(232, 264)
        d.ellipse([x - 22, y - 14, x + 22, y + 14], fill=rnd.choice([(250, 120, 40, 255), (255, 180, 60, 255), (220, 70, 30, 255)]))
    d.polygon([(256, 110), (290, 200), (222, 200)], fill=(255, 200, 80, 200))
    d.polygon([(256, 150), (274, 205), (238, 205)], fill=(255, 240, 180, 230))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Dress_Winter.png')


bar_dress()
