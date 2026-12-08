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
    # CLEAR GLASS: no painted fish (the real ones are drawn swimming by the bar's map component); a faint
    # ripple of light on the water instead
    rip = Image.new('RGBA', (W, H), (0, 0, 0, 0)); rd = ImageDraw.Draw(rip)
    for k in range(9):
        x, y = rnd.uniform(110, W - 330), rnd.uniform(120, 340)
        w = rnd.uniform(120, 220)
        rd.arc([x, y, x + w, y + w * 0.36], 200, 340, fill=(214, 244, 250, 70), width=7)
        rd.arc([x + 30, y + 26, x + w - 20, y + 26 + w * 0.3], 20, 150, fill=(214, 244, 250, 44), width=5)
    img.alpha_composite(rip); d = ImageDraw.Draw(img)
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
    # CLEAR GLASS: no painted fish (the real ones are drawn swimming by the bar's map component); a faint
    # ripple of light on the water instead
    rip = Image.new('RGBA', (W, H), (0, 0, 0, 0)); rd = ImageDraw.Draw(rip)
    for k in range(13):
        x, y = rnd.uniform(110, W - 330), rnd.uniform(120, 340)
        w = rnd.uniform(120, 220)
        rd.arc([x, y, x + w, y + w * 0.36], 200, 340, fill=(226, 248, 252, 84), width=7)
        rd.arc([x + 30, y + 26, x + w - 20, y + 26 + w * 0.3], 20, 150, fill=(214, 244, 250, 44), width=5)
    img.alpha_composite(rip); d = ImageDraw.Draw(img)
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


def display_case():
    # a glass box on a dark wooden stand, seen from the front and a little above
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rectangle([84, 330, 428, 470], fill=(96, 62, 36, 255), outline=(44, 26, 14, 255), width=12)
    d.rectangle([70, 306, 442, 340], fill=(130, 86, 50, 255), outline=(44, 26, 14, 255), width=10)
    d.line([(130, 380), (382, 380)], fill=(70, 44, 24, 255), width=6)
    d.rectangle([96, 70, 416, 310], fill=(190, 226, 236, 70), outline=(60, 70, 80, 255), width=12)
    d.rectangle([96, 70, 416, 96], fill=(210, 236, 244, 120))
    d.line([(130, 290), (210, 100)], fill=(255, 255, 255, 110), width=16)
    d.line([(176, 290), (236, 150)], fill=(255, 255, 255, 80), width=8)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'DisplayCase.png')


display_case()


def dinner_bell():
    # a brass hand bell with a dark wooden handle, standing on a small round mat
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([110, 380, 402, 460], fill=(96, 62, 36, 255), outline=(44, 26, 14, 255), width=10)
    d.rectangle([236, 70, 276, 200], fill=(70, 44, 24, 255), outline=(30, 18, 10, 255), width=8)
    d.ellipse([226, 50, 286, 100], fill=(90, 58, 32, 255), outline=(30, 18, 10, 255), width=8)
    d.polygon([(220, 190), (292, 190), (350, 360), (380, 420), (132, 420), (162, 360)], fill=(214, 168, 62, 255), outline=(96, 66, 14, 255))
    d.line([(220, 190), (292, 190), (350, 360), (380, 420), (132, 420), (162, 360), (220, 190)], fill=(96, 66, 14, 255), width=10)
    d.line([(236, 220), (200, 380)], fill=(250, 226, 150, 255), width=18)
    d.line([(150, 396), (362, 396)], fill=(150, 108, 30, 255), width=8)
    d.ellipse([236, 410, 276, 450], fill=(120, 84, 22, 255), outline=(60, 40, 10, 255), width=6)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'DinnerBell.png')


dinner_bell()


def shamisen():
    # a shamisen leaning on a low wooden stand: square pale body, long dark neck, three pegs, three strings
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.polygon([(120, 470), (392, 470), (360, 430), (152, 430)], fill=(96, 62, 36, 255), outline=(44, 26, 14, 255))
    d.line([(170, 432), (150, 340)], fill=(70, 44, 24, 255), width=16)
    d.line([(342, 432), (362, 340)], fill=(70, 44, 24, 255), width=16)
    d.line([(214, 330), (372, 60)], fill=(40, 24, 14, 255), width=30)
    d.line([(214, 330), (372, 60)], fill=(92, 56, 30, 255), width=18)
    for k, (px, py) in enumerate([(344, 96), (358, 74), (372, 52)]):
        d.line([(px - 30, py - 16), (px + 30, py + 16)], fill=(226, 214, 190, 255), width=10)
    d.rounded_rectangle([110, 280, 290, 440], radius=26, fill=(236, 226, 204, 255), outline=(70, 44, 24, 255), width=14)
    d.rectangle([180, 380, 220, 396], fill=(70, 44, 24, 255))
    for off in (-8, 0, 8):
        d.line([(200 + off, 388), (364 + off * 0.6, 70)], fill=(250, 246, 230, 255), width=3)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Shamisen.png')


shamisen()


def closed_sign():
    # a small wooden board on a foot, with a dark brushed bar and two short strokes: "closed"
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.polygon([(200, 430), (312, 430), (290, 380), (222, 380)], fill=(96, 62, 36, 255), outline=(44, 26, 14, 255))
    d.rounded_rectangle([96, 130, 416, 390], radius=22, fill=(222, 190, 140, 255), outline=(70, 44, 24, 255), width=14)
    for yy in (190, 250, 310):
        d.line([(116, yy), (396, yy + 6)], fill=(204, 170, 120, 255), width=4)
    d.line([(150, 210), (362, 210)], fill=(30, 22, 18, 255), width=26)
    d.line([(256, 170), (256, 350)], fill=(30, 22, 18, 255), width=24)
    d.line([(180, 280), (150, 340)], fill=(30, 22, 18, 255), width=20)
    d.line([(332, 280), (362, 340)], fill=(30, 22, 18, 255), width=20)
    d.ellipse([240, 96, 272, 128], fill=(150, 30, 30, 255), outline=(70, 10, 10, 255), width=4)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'ClosedSign.png')


closed_sign()


def staff_outing():
    # the button: two crossed fishing rods over a strip of water, a float on each line
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([40, 340, 472, 470], radius=30, fill=(70, 130, 180, 255), outline=(26, 50, 80, 255), width=10)
    for x in (90, 210, 330):
        d.arc([x, 380, x + 90, 430], 200, 340, fill=(190, 220, 240, 255), width=8)
    d.line([(90, 330), (400, 60)], fill=(60, 38, 20, 255), width=22)
    d.line([(90, 330), (400, 60)], fill=(170, 120, 66, 255), width=12)
    d.line([(422, 330), (112, 60)], fill=(60, 38, 20, 255), width=22)
    d.line([(422, 330), (112, 60)], fill=(170, 120, 66, 255), width=12)
    d.line([(400, 60), (430, 372)], fill=(240, 240, 240, 255), width=4)
    d.line([(112, 60), (82, 372)], fill=(240, 240, 240, 255), width=4)
    for x in (430, 82):
        d.ellipse([x - 18, 354, x + 18, 390], fill=(220, 50, 40, 255), outline=(90, 16, 12, 255), width=5)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'StaffOuting.png')


staff_outing()


def rice_porridge():
    # a dark lacquer bowl of pale porridge seen from above, a red pickle in the middle and a little green
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([70, 70, 442, 442], fill=(60, 24, 20, 255), outline=(24, 10, 8, 255), width=14)
    d.ellipse([104, 104, 408, 408], fill=(150, 40, 30, 255))
    d.ellipse([122, 122, 390, 390], fill=(244, 238, 220, 255), outline=(206, 196, 170, 255), width=8)
    rnd = random.Random(7)
    for k in range(60):
        x = rnd.randint(150, 362); y = rnd.randint(150, 362)
        if (x - 256) ** 2 + (y - 256) ** 2 < 118 ** 2:
            d.ellipse([x - 7, y - 4, x + 7, y + 4], fill=(232, 224, 200, 255))
    d.ellipse([226, 226, 286, 286], fill=(200, 40, 60, 255), outline=(110, 14, 30, 255), width=6)
    d.ellipse([240, 238, 258, 254], fill=(240, 120, 130, 255))
    for (x, y) in ((190, 200), (320, 300), (300, 190)):
        d.line([(x - 12, y - 6), (x + 12, y + 6)], fill=(70, 140, 60, 255), width=8)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'RicePorridge.png')


rice_porridge()


def karaage():
    # a dark plate with a heap of golden fried bites, a wedge of citron and a leaf
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([56, 96, 456, 436], fill=(52, 58, 70, 255), outline=(22, 26, 34, 255), width=14)
    d.ellipse([96, 132, 416, 400], fill=(70, 78, 92, 255))
    d.polygon([(110, 300), (190, 240), (230, 330), (150, 370)], fill=(70, 150, 70, 255), outline=(30, 80, 30, 255))
    rnd = random.Random(12)
    for (x, y) in ((220, 230), (290, 215), (345, 260), (250, 290), (320, 320), (270, 250), (300, 275)):
        r = rnd.randint(40, 52)
        d.ellipse([x - r, y - r + 6, x + r, y + r - 6], fill=(206, 138, 50, 255), outline=(120, 70, 20, 255), width=6)
        for k in range(5):
            xx = x + rnd.randint(-r + 14, r - 14); yy = y + rnd.randint(-r + 18, r - 18)
            d.ellipse([xx - 6, yy - 6, xx + 6, yy + 6], fill=(236, 180, 90, 255))
    d.pieslice([330, 300, 430, 400], 200, 340, fill=(240, 220, 80, 255), outline=(150, 130, 30, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Karaage.png')


karaage()


def hotpot():
    # an iron pot seen from above: brown broth, pieces of fish, greens, a square of tofu-white, two handles
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rectangle([20, 226, 80, 286], fill=(40, 40, 46, 255), outline=(16, 16, 20, 255), width=8)
    d.rectangle([432, 226, 492, 286], fill=(40, 40, 46, 255), outline=(16, 16, 20, 255), width=8)
    d.ellipse([60, 60, 452, 452], fill=(46, 46, 54, 255), outline=(16, 16, 20, 255), width=16)
    d.ellipse([100, 100, 412, 412], fill=(176, 120, 60, 255), outline=(110, 70, 30, 255), width=8)
    for (x, y, w, h) in ((150, 170, 90, 50), (270, 150, 90, 50), (300, 280, 100, 54), (160, 290, 90, 50)):
        d.rounded_rectangle([x, y, x + w, y + h], radius=16, fill=(244, 196, 180, 255), outline=(170, 100, 90, 255), width=6)
        d.line([(x + 14, y + h // 2), (x + w - 14, y + h // 2)], fill=(250, 230, 220, 255), width=6)
    d.rectangle([226, 222, 286, 282], fill=(248, 244, 232, 255), outline=(190, 180, 160, 255), width=6)
    for (x, y) in ((130, 240), (360, 230), (250, 350), (220, 130)):
        d.ellipse([x - 26, y - 16, x + 26, y + 16], fill=(70, 150, 70, 255), outline=(30, 90, 30, 255), width=5)
    for (x, y) in ((200, 250), (320, 210), (290, 340)):
        d.ellipse([x - 8, y - 8, x + 8, y + 8], fill=(220, 170, 110, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Hotpot.png')


hotpot()


def founding_plaque():
    # a brass plate on a dark wooden back, four rivets, lines of engraving and a small fish cut at the top
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([70, 110, 442, 410], radius=24, fill=(70, 44, 24, 255), outline=(30, 18, 10, 255), width=12)
    d.rounded_rectangle([100, 140, 412, 380], radius=14, fill=(214, 172, 70, 255), outline=(110, 80, 20, 255), width=10)
    d.line([(120, 160), (392, 160)], fill=(246, 220, 140, 255), width=6)
    for (x, y) in ((122, 182), (390, 182), (122, 358), (390, 358)):
        d.ellipse([x - 10, y - 10, x + 10, y + 10], fill=(150, 110, 30, 255), outline=(90, 60, 10, 255), width=4)
    d.ellipse([216, 186, 290, 222], outline=(110, 80, 20, 255), width=7)
    d.polygon([(290, 204), (316, 186), (316, 222)], outline=(110, 80, 20, 255))
    for (y, a0, b0) in ((256, 160, 352), (290, 180, 332), (324, 200, 312)):
        d.line([(a0, y), (b0, y)], fill=(110, 80, 20, 255), width=9)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'FoundingPlaque.png')


founding_plaque()


def house_crest():
    # a white round crest (tinted in the game): a ring, and inside it a simple fish, with a thin dark edge
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([60, 60, 452, 452], fill=(255, 255, 255, 255), outline=(40, 40, 40, 255), width=22)
    d.ellipse([112, 112, 400, 400], outline=(120, 120, 120, 255), width=16)
    d.ellipse([170, 206, 330, 306], fill=(90, 90, 90, 255))
    d.polygon([(320, 256), (372, 212), (372, 300)], fill=(90, 90, 90, 255))
    d.ellipse([200, 236, 220, 256], fill=(255, 255, 255, 255))
    im.resize((64, 64), Image.LANCZOS).save(OUT + 'HouseCrest.png')


house_crest()


def certificate_gilt():
    # TEN CLEAN BILLS: a gilt frame laid over the certificate's wooden one. Read off Certificate.png: every
    # opaque frame pixel of the rectangle (the dark wood round the paper) turns to gold, lit from the top left.
    src = Image.open(OUT + 'Certificate.png').convert('RGBA')
    w, h = src.size
    rows = [y for y in range(h) if sum(1 for x in range(w) if src.getpixel((x, y))[3] > 128) > w // 3]
    y0, y1 = rows[0], rows[-1]
    cols = [x for x in range(w) if src.getpixel((x, (y0 + y1) // 2))[3] > 128]
    x0, x1 = cols[0], cols[-1]
    im = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            r, g, b, a = src.getpixel((x, y))
            edge = min(x - x0, x1 - x, y - y0, y1 - y)
            wood = a > 128 and r < 190 and r > b + 25
            if edge > 7 or not (wood or edge <= 2):
                continue
            lit = (x - x0) + (y - y0) < (x1 - x) + (y1 - y)
            shade = 1.0 if lit else 0.78
            if edge == 0:
                col = (120, 86, 18)
            elif edge % 3 == 1:
                col = (255, 226, 120)
            else:
                col = (226, 180, 62)
            im.putpixel((x, y), (int(col[0] * shade), int(col[1] * shade), int(col[2] * shade), 255))
    im.save(OUT + 'CertificateGilt.png')


certificate_gilt()


def mop_bucket():
    # MOP AND BUCKET: a wooden bucket with two iron hoops and grey water, a mop standing in it, head down
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([120, 400, 400, 470], fill=(0, 0, 0, 60))
    d.polygon([(130, 230), (382, 230), (352, 440), (160, 440)], fill=(150, 104, 60, 255), outline=(52, 32, 16, 255))
    d.line([(130, 230), (382, 230), (352, 440), (160, 440), (130, 230)], fill=(52, 32, 16, 255), width=12)
    for x in (190, 256, 322):
        d.line([(x, 250), (x - (256 - x) // -8, 432)], fill=(110, 74, 40, 255), width=6)
    d.line([(138, 290), (374, 290)], fill=(84, 88, 96, 255), width=18)
    d.line([(152, 390), (360, 390)], fill=(84, 88, 96, 255), width=18)
    d.ellipse([130, 196, 382, 264], fill=(120, 140, 150, 255), outline=(52, 32, 16, 255), width=12)
    d.ellipse([170, 212, 300, 240], fill=(160, 180, 188, 255))
    d.line([(300, 232), (410, 50)], fill=(196, 160, 104, 255), width=24)
    d.line([(300, 232), (410, 50)], fill=(120, 90, 50, 255), width=6)
    d.ellipse([396, 34, 426, 64], fill=(196, 160, 104, 255), outline=(90, 64, 34, 255), width=6)
    for k in range(7):
        x = 250 + k * 14
        d.line([(296, 226), (x, 262 + (k % 2) * 8)], fill=(232, 228, 214, 255), width=12)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'MopBucket.png')


mop_bucket()


def firework_white():
    # FIREWORKS FOR A WEDDING: the gold burst with its colour taken out and lifted toward white
    src = Image.open(OUT + 'FireworkGold.png').convert('RGBA')
    px = src.load()
    for y in range(src.size[1]):
        for x in range(src.size[0]):
            r, g, b, a = px[x, y]
            v = max(r, g, b)
            v = int(v + (255 - v) * 0.5)
            px[x, y] = (v, v, min(255, v + 6), a)
    src.save(OUT + 'FireworkWhite.png')


firework_white()


def festival_stall():
    # FESTIVAL STALL: a small wooden counter under a red and white striped awning on two posts, a lantern at one end
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([70, 420, 442, 490], fill=(0, 0, 0, 60))
    for x in (96, 392):
        d.rectangle([x, 150, x + 24, 460], fill=(110, 74, 40, 255), outline=(44, 26, 14, 255), width=6)
    d.rectangle([84, 300, 428, 450], fill=(160, 112, 64, 255), outline=(52, 32, 16, 255), width=10)
    for x in (170, 256, 342):
        d.line([(x, 310), (x, 442)], fill=(120, 82, 44, 255), width=6)
    d.rectangle([70, 280, 442, 312], fill=(190, 140, 84, 255), outline=(52, 32, 16, 255), width=8)
    for (x, c) in ((150, (236, 150, 110, 255)), (230, (250, 236, 200, 255)), (310, (236, 150, 110, 255))):
        d.ellipse([x, 252, x + 56, 290], fill=(244, 240, 230, 255), outline=(90, 80, 70, 255), width=5)
        d.ellipse([x + 14, 258, x + 42, 280], fill=c)
    n = 8
    w = (452 - 60) / float(n)
    for k in range(n):
        col = (204, 44, 40, 255) if k % 2 == 0 else (248, 244, 236, 255)
        x0 = 60 + k * w
        d.polygon([(x0 + 14, 70), (x0 + w + 14 if k < n - 1 else x0 + w - 14, 70), (x0 + w, 190), (x0, 190)], fill=col)
        d.pieslice([x0, 164, x0 + w, 216], 0, 180, fill=col)
    d.line([(74, 70), (438, 70)], fill=(52, 32, 16, 255), width=10)
    d.line([(74, 70), (60, 190)], fill=(52, 32, 16, 255), width=8)
    d.line([(438, 70), (452, 190)], fill=(52, 32, 16, 255), width=8)
    d.line([(420, 200), (420, 226)], fill=(52, 32, 16, 255), width=5)
    d.ellipse([398, 224, 442, 280], fill=(250, 190, 80, 255), outline=(150, 60, 30, 255), width=6)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'FestivalStall.png')


festival_stall()


def festival_glow():
    # SPRING AND AUTUMN: one paper light, white so the game can tint it: a bright core, a soft round body, a faint halo
    import math
    S = 64
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    px = im.load()
    for y in range(S):
        for x in range(S):
            r = math.hypot(x - S / 2 + 0.5, y - S / 2 + 0.5) / (S / 2)
            if r >= 1.0:
                continue
            body = 1.0 if r < 0.42 else max(0.0, 1.0 - (r - 0.42) / 0.58) ** 2 * 0.55
            core = max(0.0, 1.0 - r / 0.3)
            v = int(200 + 55 * core)
            px[x, y] = (v, v, v, int(255 * min(1.0, body)))
    im.save(OUT + 'FestivalGlow.png')


festival_glow()


def matcha_sweet():
    # MATCHA SWEETS: three small green rounds dusted darker, on a little dark lacquer dish
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([70, 250, 442, 440], fill=(0, 0, 0, 50))
    d.ellipse([60, 210, 452, 420], fill=(46, 30, 28, 255), outline=(20, 12, 10, 255), width=12)
    d.ellipse([92, 232, 420, 392], fill=(74, 42, 38, 255))
    for (cx, cy) in ((180, 290), (332, 290), (256, 220)):
        d.ellipse([cx - 70, cy - 58, cx + 70, cy + 58], fill=(126, 170, 84, 255), outline=(60, 96, 40, 255), width=10)
        d.ellipse([cx - 44, cy - 42, cx + 20, cy - 2], fill=(160, 200, 112, 255))
        random.seed(cx)
        for _ in range(26):
            x = cx + random.randint(-52, 52)
            y = cy + random.randint(-40, 40)
            d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=(82, 124, 52, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'MatchaSweet.png')


matcha_sweet()


def shell_horn():
    # ANSWERING THE SONG: a big spiral sea shell cut for blowing, pale with brown bands, a cord tied round it
    import math
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([90, 380, 430, 450], fill=(0, 0, 0, 50))
    d.polygon([(70, 300), (190, 180), (330, 150), (440, 210), (460, 300), (400, 390), (250, 410), (140, 380)], fill=(236, 218, 190, 255), outline=(96, 66, 44, 255))
    d.line([(70, 300), (190, 180), (330, 150), (440, 210), (460, 300), (400, 390), (250, 410), (140, 380), (70, 300)], fill=(96, 66, 44, 255), width=12)
    for k in range(5):
        x = 200 + k * 52
        d.arc([x - 60, 150, x + 40, 410], 250, 110, fill=(170, 112, 70, 255), width=12)
    cx, cy = 150, 290
    for k in range(3):
        r = 56 - k * 18
        d.ellipse([cx - r, cy - r, cx + r, cy + r], outline=(120, 80, 52, 255), width=9)
    d.ellipse([408, 232, 470, 330], fill=(252, 196, 180, 255), outline=(96, 66, 44, 255), width=10)
    d.ellipse([52, 284, 84, 316], fill=(60, 40, 28, 255))
    d.line([(300, 150), (290, 100), (360, 80), (400, 130), (380, 200)], fill=(150, 40, 36, 255), width=10)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'ShellHorn.png')


shell_horn()


def shaved_ice():
    # SHAVED ICE: a small blue-rimmed cup heaped with white ice, a yellow wash of citron over the top
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([130, 400, 382, 460], fill=(0, 0, 0, 50))
    d.polygon([(140, 250), (372, 250), (330, 440), (182, 440)], fill=(226, 236, 244, 255), outline=(60, 90, 130, 255))
    d.line([(140, 250), (372, 250), (330, 440), (182, 440), (140, 250)], fill=(60, 90, 130, 255), width=12)
    d.line([(150, 290), (362, 290)], fill=(70, 120, 190, 255), width=14)
    d.pieslice([120, 70, 392, 400], 180, 360, fill=(246, 250, 255, 255), outline=(150, 176, 204, 255), width=10)
    d.ellipse([124, 218, 388, 282], fill=(246, 250, 255, 255), outline=(150, 176, 204, 255), width=8)
    d.pieslice([170, 76, 342, 250], 190, 350, fill=(250, 226, 110, 255))
    d.polygon([(190, 150), (210, 230), (236, 160)], fill=(250, 226, 110, 255))
    d.polygon([(270, 150), (296, 240), (322, 156)], fill=(250, 226, 110, 255))
    random.seed(272)
    for _ in range(40):
        x = random.randint(150, 362); y = random.randint(120, 250)
        d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=(255, 255, 255, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'ShavedIce.png')


shaved_ice()


def brass_plate():
    # THE GOLD CARD'S SEAT: a small brass name plate, two screws, three engraved lines
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([70, 190, 442, 330], radius=22, fill=(92, 66, 22, 255))
    d.rounded_rectangle([82, 200, 430, 318], radius=16, fill=(214, 172, 74, 255))
    d.rounded_rectangle([82, 200, 430, 240], radius=16, fill=(238, 204, 112, 255))
    for x in (112, 400):
        d.ellipse([x - 12, 248, x + 12, 272], fill=(120, 88, 30, 255))
        d.line([(x - 7, 253), (x + 7, 267)], fill=(70, 50, 16, 255), width=4)
    d.line([(150, 246), (362, 246)], fill=(110, 80, 26, 255), width=10)
    d.line([(170, 272), (342, 272)], fill=(110, 80, 26, 255), width=8)
    d.line([(200, 294), (312, 294)], fill=(110, 80, 26, 255), width=6)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'BrassPlate.png')


brass_plate()


def trophy_board():
    # THE TROPHY BOARD: a dark oval board on a short post, a brass label at the foot; and the fish that goes on it,
    # drawn in near-white so the game can tint it to the specimen's look
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([150, 440, 362, 486], fill=(0, 0, 0, 55))
    d.rectangle([236, 330, 276, 464], fill=(84, 58, 36, 255), outline=(40, 26, 14, 255), width=6)
    d.ellipse([40, 90, 472, 370], fill=(60, 38, 22, 255))
    d.ellipse([58, 106, 454, 354], fill=(122, 82, 46, 255))
    d.ellipse([78, 122, 434, 338], fill=(104, 68, 38, 255))
    random.seed(283)
    for _ in range(26):
        y = random.randint(140, 320); x = random.randint(110, 330)
        d.line([(x, y), (x + random.randint(30, 80), y + random.randint(-3, 3))], fill=(92, 60, 32, 255), width=3)
    d.rounded_rectangle([196, 300, 316, 334], radius=8, fill=(214, 172, 74, 255), outline=(92, 66, 22, 255), width=4)
    d.line([(214, 317), (298, 317)], fill=(110, 80, 26, 255), width=5)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'TrophyBoard.png')
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    out = (70, 70, 74, 255)
    d.polygon([(372, 216), (446, 150), (432, 222), (446, 290)], fill=(232, 232, 236, 255), outline=out)
    d.ellipse([100, 150, 390, 290], fill=(244, 244, 246, 255), outline=out, width=8)
    d.polygon([(210, 156), (270, 110), (310, 160)], fill=(226, 226, 232, 255), outline=out)
    d.polygon([(230, 284), (262, 318), (290, 282)], fill=(226, 226, 232, 255), outline=out)
    d.arc([150, 170, 230, 270], 290, 70, fill=out, width=6)
    d.ellipse([136, 196, 160, 220], fill=(40, 40, 44, 255))
    for x in range(230, 360, 30):
        d.arc([x, 190, x + 40, 250], 100, 260, fill=(190, 190, 198, 255), width=5)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'TrophyFish.png')


trophy_board()


def painted_star():
    # A PAINTED STAR: a small gold star, whole and half (the right half left as a pale outline), for under a bar's name
    import math
    S = 256
    def pts(cx, cy, r1, r2):
        out = []
        for i in range(10):
            a = -math.pi / 2 + i * math.pi / 5
            r = r1 if i % 2 == 0 else r2
            out.append((cx + r * math.cos(a), cy + r * math.sin(a)))
        return out
    for name, half in (('StarGold', False), ('StarHalf', True)):
        im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
        d = ImageDraw.Draw(im)
        d.polygon(pts(128, 134, 122, 52), fill=(60, 40, 8, 255))
        d.polygon(pts(128, 134, 104, 42), fill=(250, 200, 70, 255))
        d.polygon(pts(128, 128, 60, 24), fill=(255, 228, 130, 255))
        if half:
            px = im.load()
            for y in range(S):
                for x in range(128, S):
                    r, g, b, a = px[x, y]
                    if a > 0 and r > 200: px[x, y] = (96, 84, 60, 200)
        im.resize((32, 32), Image.LANCZOS).save(OUT + name + '.png')


painted_star()


def ticket_knife():
    # THE KNIFE ON THE TICKET: a small kitchen knife, blade up and to the right, to sit on the corner of an order ticket
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.polygon([(96, 150), (214, 34), (226, 60), (124, 172)], fill=(40, 44, 52, 255))
    d.polygon([(104, 150), (208, 46), (216, 62), (124, 164)], fill=(226, 232, 240, 255))
    d.line([(112, 150), (206, 54)], fill=(255, 255, 255, 255), width=4)
    d.polygon([(30, 214), (92, 146), (126, 176), (60, 240)], fill=(40, 26, 14, 255))
    d.polygon([(40, 214), (94, 158), (114, 176), (60, 230)], fill=(132, 86, 46, 255))
    d.ellipse([58, 196, 72, 210], fill=(214, 172, 74, 255))
    d.ellipse([80, 174, 94, 188], fill=(214, 172, 74, 255))
    im.resize((64, 64), Image.LANCZOS).save(OUT + 'Ticket_Knife.png')


ticket_knife()


def spoken_tag():
    # RESERVED IN THE TANK: a small paper tag on a loop of string, a red tick on it
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.arc([40, 20, 120, 110], 150, 400, fill=(120, 90, 60, 255), width=8)
    d.polygon([(70, 96), (120, 60), (226, 110), (226, 206), (70, 206)], fill=(70, 52, 30, 255))
    d.polygon([(82, 102), (122, 74), (214, 118), (214, 194), (82, 194)], fill=(244, 232, 200, 255))
    d.ellipse([98, 100, 122, 124], fill=(70, 52, 30, 255))
    d.line([(112, 152), (140, 180), (196, 124)], fill=(196, 44, 36, 255), width=16, joint='curve')
    im.resize((64, 64), Image.LANCZOS).save(OUT + 'SpokenTag.png')


spoken_tag()


def tank_bubble():
    # THE TANK AT FEEDING TIME: one bubble, a pale ring with a glint
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([28, 28, 228, 228], fill=(220, 244, 250, 60), outline=(236, 250, 254, 220), width=18)
    d.ellipse([70, 64, 116, 104], fill=(255, 255, 255, 230))
    im.resize((32, 32), Image.LANCZOS).save(OUT + 'TankBubble.png')


tank_bubble()


def pickling_crock():
    # THE CROCK: from above and a little to the front, a brown stoneware crock with a wooden lid and a stone on it
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([70, 330, 442, 480], fill=(0, 0, 0, 70))
    d.rounded_rectangle([86, 170, 426, 450], radius=90, fill=(110, 72, 48, 255))
    d.rounded_rectangle([100, 180, 412, 440], radius=80, fill=(146, 98, 62, 255))
    d.rectangle([100, 250, 412, 292], fill=(98, 62, 44, 255))                      # a dark glaze band
    d.line([(120, 330), (392, 330)], fill=(128, 84, 54, 255), width=6)
    d.ellipse([78, 96, 434, 250], fill=(92, 60, 42, 255))                           # the rim
    d.ellipse([98, 108, 414, 236], fill=(176, 136, 88, 255))                        # the lid
    for k in range(5):
        x = 150 + k * 54
        d.line([(x, 118), (x, 226)], fill=(150, 112, 70, 255), width=5)
    d.ellipse([196, 128, 316, 212], fill=(104, 104, 110, 255))                      # the stone
    d.ellipse([212, 136, 290, 186], fill=(140, 140, 146, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PicklingCrock.png')


pickling_crock()


def export_crate():
    # THE CRATE: a slatted wooden crate from above and a little to the front, tied with cord, a red seal on top
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([70, 150, 450, 450], radius=14, fill=(0, 0, 0, 70))
    d.rounded_rectangle([60, 250, 440, 430], radius=10, fill=(120, 84, 50, 255))    # the front
    for k in range(4):
        y = 262 + k * 42
        d.rectangle([68, y, 432, y + 30], fill=(160, 116, 70, 255))
    d.polygon([(60, 250), (100, 110), (400, 110), (440, 250)], fill=(176, 132, 82, 255))   # the lid
    for k in range(5):
        x0 = 112 + k * 60
        d.line([(x0, 114), (x0 - 30 + k * 15, 248)], fill=(150, 108, 64, 255), width=5)
    d.line([(250, 110), (250, 430)], fill=(232, 220, 190, 255), width=12)           # the cord
    d.line([(80, 180), (420, 180)], fill=(232, 220, 190, 255), width=10)
    d.ellipse([222, 152, 278, 208], fill=(178, 40, 36, 255))                         # the seal
    d.ellipse([236, 166, 264, 194], fill=(214, 70, 60, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'ExportCrate.png')


export_crate()


def teachers_knife():
    # TEACHER'S KNIFE: a long single-edged fish knife lying corner to corner, dark wooden handle, pale collar
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.polygon([(70, 420), (96, 446), (360, 196), (372, 150), (330, 166)], fill=(0, 0, 0, 60))            # shadow
    d.polygon([(64, 404), (92, 432), (366, 172), (392, 96), (322, 148)], fill=(206, 212, 220, 255))        # the blade
    d.polygon([(64, 404), (322, 148), (392, 96), (340, 142), (78, 418)], fill=(236, 240, 244, 255))        # its edge, lighter
    d.line([(96, 420), (360, 168)], fill=(170, 178, 188, 255), width=4)
    d.polygon([(322, 148), (366, 172), (386, 152), (342, 128)], fill=(226, 214, 190, 255))                 # the collar
    d.polygon([(342, 128), (386, 152), (462, 80), (430, 44)], fill=(74, 48, 34, 255))                      # the handle
    d.line([(360, 132), (444, 62)], fill=(104, 70, 48, 255), width=8)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'TeachersKnife.png')


teachers_knife()


def cake_stand():
    # CAKE STAND: from above and a little to the front, a footed glass stand under a glass dome, empty
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([110, 380, 402, 470], fill=(0, 0, 0, 70))
    d.ellipse([176, 392, 336, 446], fill=(150, 170, 180, 255))                      # the foot
    d.rectangle([236, 320, 276, 420], fill=(170, 190, 200, 255))                    # the stem
    d.ellipse([70, 270, 442, 380], fill=(120, 140, 152, 255))                       # the plate's edge
    d.ellipse([84, 276, 428, 366], fill=(214, 228, 234, 255))                       # the plate
    d.pieslice([100, 70, 412, 560], 180, 360, fill=(200, 226, 236, 110))            # the dome
    d.arc([100, 70, 412, 560], 180, 360, fill=(236, 246, 250, 230), width=8)
    d.arc([140, 110, 372, 520], 200, 250, fill=(255, 255, 255, 200), width=10)      # a shine
    d.ellipse([100, 290, 412, 344], outline=(236, 246, 250, 230), width=6)
    d.ellipse([232, 46, 280, 94], fill=(226, 190, 96, 255))                         # the knob
    d.ellipse([242, 54, 262, 72], fill=(250, 226, 150, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'CakeStand.png')


cake_stand()


def standby_stool():
    # STANDBY STOOL: a folding stool, folded flat and leaning: two crossed pairs of legs and a canvas seat rolled between
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([120, 400, 392, 460], fill=(0, 0, 0, 70))
    d.line([(170, 110), (330, 430)], fill=(96, 62, 38, 255), width=30)              # the far legs
    d.line([(342, 110), (182, 430)], fill=(96, 62, 38, 255), width=30)
    d.line([(184, 110), (344, 430)], fill=(150, 104, 62, 255), width=22)            # the near legs
    d.line([(328, 110), (168, 430)], fill=(150, 104, 62, 255), width=22)
    d.ellipse([240, 254, 272, 286], fill=(70, 70, 76, 255))                         # the pivot
    d.rounded_rectangle([150, 84, 362, 140], radius=18, fill=(122, 44, 40, 255))    # the canvas seat, slack
    d.rounded_rectangle([160, 92, 352, 124], radius=12, fill=(168, 62, 54, 255))
    d.line([(170, 132), (342, 132)], fill=(226, 190, 96, 255), width=5)
    d.line([(160, 430), (204, 430)], fill=(70, 46, 30, 255), width=14)              # the feet
    d.line([(308, 430), (352, 430)], fill=(70, 46, 30, 255), width=14)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'StandbyStool.png')


standby_stool()


def reminder_card():
    # REMINDER CARDS: three thin wooden cards fanned, the top one with a burnt mark and a ruled line
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.polygon([(96, 210), (330, 130), (392, 310), (158, 390)], fill=(0, 0, 0, 60))
    d.polygon([(80, 190), (314, 110), (376, 290), (142, 370)], fill=(150, 108, 66, 255))
    d.polygon([(110, 170), (352, 130), (384, 318), (142, 358)], fill=(176, 132, 82, 255))
    d.rounded_rectangle([130, 150, 380, 340], radius=10, fill=(206, 166, 110, 255))
    d.rounded_rectangle([130, 150, 380, 340], radius=10, outline=(120, 82, 48, 255), width=6)
    d.ellipse([160, 180, 230, 250], outline=(70, 40, 26, 255), width=10)             # the burnt mark
    d.line([(180, 215), (210, 215)], fill=(70, 40, 26, 255), width=8)
    d.line([(250, 200), (352, 200)], fill=(110, 72, 44, 255), width=7)
    d.line([(250, 232), (332, 232)], fill=(110, 72, 44, 255), width=7)
    d.line([(160, 296), (352, 296)], fill=(110, 72, 44, 255), width=5)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'ReminderCard.png')


reminder_card()


def rota_board():
    # ROTA ON THE DOOR: a small wooden board on a post, five pegs in a row with two colours of tag hung on them
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([190, 430, 322, 476], fill=(0, 0, 0, 70))
    d.rectangle([240, 300, 272, 456], fill=(96, 62, 38, 255))                       # the post
    d.rounded_rectangle([70, 90, 442, 320], radius=16, fill=(96, 62, 38, 255))     # the board
    d.rounded_rectangle([86, 106, 426, 304], radius=10, fill=(176, 132, 82, 255))
    d.line([(100, 150), (412, 150)], fill=(120, 82, 48, 255), width=6)
    tags = [(168, 62, 54), (60, 104, 150), (168, 62, 54), (168, 62, 54), (60, 104, 150)]
    for k in range(5):
        x = 124 + k * 66
        d.ellipse([x - 9, 168, x + 9, 186], fill=(70, 46, 30, 255))                 # the peg
        d.rounded_rectangle([x - 22, 186, x + 22, 272], radius=8, fill=tags[k] + (255,))
        d.ellipse([x - 6, 194, x + 6, 206], fill=(240, 226, 190, 255))
    d.line([(110, 128), (200, 128)], fill=(70, 46, 30, 255), width=7)               # a painted heading
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'RotaBoard.png')


rota_board()


def corner_cushion():
    # CORNER CUSHION: from above, a flat square indigo cushion with a stitched centre and a tassel at each corner
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([96, 106, 432, 442], radius=60, fill=(0, 0, 0, 60))
    for (x, y) in [(96, 96), (416, 96), (96, 416), (416, 416)]:
        d.ellipse([x - 26, y - 26, x + 26, y + 26], fill=(226, 190, 96, 255))       # the tassels
        d.ellipse([x - 12, y - 12, x + 12, y + 12], fill=(250, 226, 150, 255))
    d.rounded_rectangle([86, 86, 426, 426], radius=64, fill=(36, 52, 110, 255))
    d.rounded_rectangle([104, 104, 408, 408], radius=52, fill=(52, 74, 146, 255))
    d.rounded_rectangle([150, 150, 362, 362], radius=30, outline=(96, 120, 190, 255), width=8)
    d.line([(150, 150), (362, 362)], fill=(44, 62, 128, 255), width=6)
    d.line([(362, 150), (150, 362)], fill=(44, 62, 128, 255), width=6)
    d.ellipse([236, 236, 276, 276], fill=(226, 190, 96, 255))                       # the button
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'CornerCushion.png')


corner_cushion()


def snack_bowl():
    # SNACK BOWL: from above and a little to the front, a wide dark red lacquered bowl of mixed snacks on a low stand
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(86)
    d.ellipse([80, 330, 432, 450], fill=(0, 0, 0, 70))
    d.rounded_rectangle([170, 330, 342, 410], radius=20, fill=(52, 34, 28, 255))    # the stand
    d.ellipse([60, 120, 452, 380], fill=(110, 26, 26, 255))                         # the bowl
    d.ellipse([78, 132, 434, 350], fill=(150, 38, 34, 255))
    d.ellipse([100, 148, 412, 322], fill=(40, 24, 22, 255))                         # the inside
    cols = [(226, 190, 96), (196, 150, 84), (120, 150, 70), (236, 226, 200), (170, 96, 50)]
    for k in range(70):
        x = rnd.uniform(130, 382); y = rnd.uniform(170, 300)
        if ((x - 256) / 150.0) ** 2 + ((y - 235) / 78.0) ** 2 > 1: continue
        r = rnd.uniform(9, 16)
        d.ellipse([x - r, y - r * 0.7, x + r, y + r * 0.7], fill=cols[k % 5] + (255,))
    d.arc([78, 132, 434, 350], 200, 250, fill=(226, 120, 110, 255), width=7)        # a shine on the rim
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'SnackBowl.png')


snack_bowl()


def miso_crock():
    # MISO CROCK: from above and a little to the front, a squat near-black crock with a pale cedar lid and a rope round it
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([60, 340, 452, 480], fill=(0, 0, 0, 70))
    d.rounded_rectangle([70, 200, 442, 450], radius=100, fill=(40, 32, 30, 255))
    d.rounded_rectangle([86, 210, 426, 438], radius=90, fill=(62, 48, 42, 255))
    d.line([(96, 300), (416, 300)], fill=(190, 160, 110, 255), width=12)            # the rope
    d.line([(96, 314), (416, 314)], fill=(140, 112, 72, 255), width=5)
    d.ellipse([66, 110, 446, 270], fill=(34, 26, 24, 255))                          # the rim
    d.ellipse([88, 122, 424, 254], fill=(214, 178, 124, 255))                       # the cedar lid
    for k in range(6):
        x = 132 + k * 50
        d.line([(x, 132), (x, 244)], fill=(184, 146, 96, 255), width=5)
    d.rounded_rectangle([206, 172, 306, 204], radius=10, fill=(150, 108, 66, 255))  # the handle
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'MisoCrock.png')


def aged_miso():
    # AGED MISO: a small wooden tub of dark red-brown paste, a paper band round it
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([110, 350, 402, 450], fill=(0, 0, 0, 70))
    d.rounded_rectangle([120, 190, 392, 420], radius=40, fill=(150, 108, 66, 255))  # the tub
    d.rectangle([120, 280, 392, 330], fill=(236, 226, 200, 255))                    # the paper band
    d.line([(150, 305), (362, 305)], fill=(120, 40, 34, 255), width=8)
    d.ellipse([112, 130, 400, 256], fill=(120, 82, 48, 255))                        # the rim
    d.ellipse([130, 142, 382, 244], fill=(84, 40, 26, 255))                         # the paste, dark
    d.ellipse([170, 160, 300, 212], fill=(110, 54, 32, 255))
    d.arc([150, 150, 362, 236], 200, 260, fill=(150, 84, 50, 255), width=6)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'AgedMiso.png')


miso_crock()
aged_miso()


def bar_clock():
    # COURSE PACING: from above and a little to the front, a round clock face on a short dark post
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([150, 400, 362, 470], fill=(0, 0, 0, 70))
    d.rectangle([236, 300, 276, 440], fill=(70, 46, 30, 255))                       # the post
    d.rectangle([196, 420, 316, 450], fill=(56, 36, 24, 255))                       # its foot
    d.ellipse([110, 70, 402, 362], fill=(120, 80, 44, 255))                         # the wooden rim
    d.ellipse([132, 92, 380, 340], fill=(240, 232, 210, 255))                       # the face
    import math
    for k in range(12):
        a = k * math.pi / 6
        r1, r2 = 104, (88 if k % 3 == 0 else 96)
        d.line([(256 + r1 * math.sin(a), 216 - r1 * math.cos(a)), (256 + r2 * math.sin(a), 216 - r2 * math.cos(a))], fill=(40, 30, 24, 255), width=8 if k % 3 == 0 else 4)
    d.line([(256, 216), (256, 140)], fill=(30, 24, 20, 255), width=10)               # the minute hand
    d.line([(256, 216), (306, 246)], fill=(30, 24, 20, 255), width=12)               # the hour hand
    d.ellipse([244, 204, 268, 228], fill=(180, 40, 34, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'BarClock.png')


bar_clock()


def sake_rack():
    # THE GOOD BOTTLE: from above, a low cedar rack with four dark bottles lying in it, their necks to the front
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([50, 400, 462, 480], fill=(0, 0, 0, 70))
    d.rectangle([60, 120, 452, 440], fill=(170, 130, 84, 255))                      # the frame
    d.rectangle([80, 140, 432, 420], fill=(60, 40, 28, 255))                        # the dark inside
    for k in range(4):
        x = 100 + k * 84
        d.rounded_rectangle([x, 170, x + 64, 380], radius=28, fill=(70, 60, 54, 255))       # a bottle
        d.rounded_rectangle([x + 20, 370, x + 44, 410], radius=6, fill=(70, 60, 54, 255))   # its neck
        d.rectangle([x + 8, 240, x + 56, 290], fill=(236, 226, 200, 255))                    # the label
        d.line([(x + 32, 250), (x + 32, 282)], fill=(150, 40, 34, 255), width=5)
    for y in (160, 400):
        d.rectangle([60, y - 8, 452, y + 8], fill=(196, 156, 104, 255))             # the slats
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'SakeRack.png')


def aged_sake():
    # THE GOOD BOTTLE: a squat stoneware bottle, darker than the plain sake, with an amber label and a cord at the neck
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([150, 420, 362, 480], fill=(0, 0, 0, 70))
    d.rounded_rectangle([156, 190, 356, 460], radius=80, fill=(74, 52, 40, 255))    # the body
    d.rounded_rectangle([220, 90, 292, 210], radius=20, fill=(74, 52, 40, 255))     # the neck
    d.rectangle([214, 80, 298, 104], fill=(196, 150, 80, 255))                      # the stopper's wrap
    d.line([(214, 150), (298, 150)], fill=(180, 40, 34, 255), width=10)             # the cord
    d.rectangle([196, 270, 316, 380], fill=(214, 160, 70, 255))                     # the amber label
    d.line([(256, 286), (256, 364)], fill=(60, 30, 20, 255), width=8)
    d.arc([176, 210, 250, 300], 190, 260, fill=(120, 96, 80, 255), width=8)         # a shine
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'AgedSake.png')


sake_rack()
aged_sake()


def swallowed_ring():
    # SWALLOWED WHOLE: a worn gold band, pitted, a little green at one side, lying a touch tilted
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([140, 330, 372, 380], fill=(0, 0, 0, 60))
    d.ellipse([130, 170, 382, 350], fill=(206, 164, 70, 255))                       # the band
    d.ellipse([172, 206, 340, 316], fill=(0, 0, 0, 0))                              # the hole
    d.arc([138, 176, 374, 344], 200, 300, fill=(250, 220, 140, 255), width=10)      # the shine
    d.arc([138, 176, 374, 344], 20, 80, fill=(110, 150, 110, 255), width=14)        # green with the sea
    for (x, y) in [(160, 250), (350, 230), (300, 330), (200, 190)]:
        d.ellipse([x - 5, y - 5, x + 5, y + 5], fill=(150, 110, 40, 255))            # pits
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'SwallowedRing.png')


swallowed_ring()


def sea_coin():
    # PEARLS FOR SILVER: sea glass (frosted pebbles of green, brown, blue), a tide shell with a worn hole, a pearl
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for (x, y, c) in [(170, 250, (120, 180, 140)), (280, 210, (150, 110, 70)), (320, 310, (110, 160, 200)), (200, 340, (130, 190, 150)), (250, 280, (170, 210, 190))]:
        d.rounded_rectangle([x - 50, y - 36, x + 50, y + 36], radius=30, fill=c + (235,))
        d.ellipse([x - 30, y - 24, x - 6, y - 8], fill=(240, 250, 245, 150))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'SeaGlass.png')
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.pieslice([116, 120, 396, 400], 200, 340, fill=(236, 214, 190, 255))           # the fan of the shell
    d.polygon([(220, 380), (292, 380), (256, 300)], fill=(220, 196, 170, 255))      # its hinge
    for k in range(7):
        a = 205 + k * 21
        import math
        d.line([(256, 300), (256 + 140 * math.cos(math.radians(a)), 260 + 140 * math.sin(math.radians(a)))], fill=(196, 160, 130, 255), width=6)
    d.ellipse([240, 180, 272, 212], fill=(0, 0, 0, 0))                              # the worn hole
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'TideShell.png')
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([170, 330, 342, 370], fill=(0, 0, 0, 60))
    d.ellipse([166, 160, 346, 340], fill=(236, 232, 226, 255))                      # the pearl
    d.ellipse([196, 186, 300, 290], fill=(248, 246, 244, 255))
    d.ellipse([214, 200, 254, 236], fill=(255, 255, 255, 255))                      # the lustre
    d.arc([170, 164, 342, 336], 20, 110, fill=(214, 200, 220, 255), width=10)       # a pink edge
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'SeaPearl.png')


sea_coin()


def squid_ink():
    # INK: a small round clay pot, stoppered with cork, a black drip running down its side
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([150, 400, 362, 460], fill=(0, 0, 0, 70))
    d.ellipse([140, 200, 372, 440], fill=(150, 110, 84, 255))                       # the pot
    d.rounded_rectangle([210, 150, 302, 230], radius=16, fill=(150, 110, 84, 255))  # its neck
    d.rounded_rectangle([216, 120, 296, 168], radius=12, fill=(196, 160, 110, 255)) # the cork
    d.line([(280, 220), (286, 330)], fill=(12, 12, 18, 255), width=18)              # a black drip
    d.ellipse([272, 318, 302, 348], fill=(12, 12, 18, 255))
    d.arc([160, 220, 260, 330], 200, 260, fill=(190, 150, 120, 255), width=10)      # a shine
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'SquidInk.png')


squid_ink()


def strongbox():
    # THE STRONGBOX: from above and a little to the front, a squat iron box with rivets, a slot and a brass lock
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([90, 400, 422, 470], fill=(0, 0, 0, 70))
    d.rectangle([100, 220, 412, 430], fill=(70, 74, 80, 255))                       # the front
    d.polygon([(100, 220), (412, 220), (380, 140), (132, 140)], fill=(96, 100, 108, 255))   # the lid
    d.rectangle([206, 168, 306, 186], fill=(20, 20, 24, 255))                       # the slot
    for x in (118, 394):
        for y in (240, 410):
            d.ellipse([x - 8, y - 8, x + 8, y + 8], fill=(130, 134, 140, 255))      # rivets
    d.rectangle([100, 300, 412, 316], fill=(56, 58, 64, 255))                       # a band
    d.rounded_rectangle([226, 280, 286, 350], radius=10, fill=(200, 160, 70, 255))  # the brass lock
    d.ellipse([248, 300, 264, 316], fill=(30, 26, 20, 255))
    d.rectangle([253, 312, 259, 332], fill=(30, 26, 20, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'Strongbox.png')


strongbox()


def dead_rat():
    # A PRESENT FROM THE CAT: from above, a grey rat on its side, legs up, tail curled out behind
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([150, 300, 370, 350], fill=(0, 0, 0, 60))
    d.line([(160, 300), (110, 280), (90, 240), (110, 210)], fill=(190, 150, 150, 255), width=10)   # the tail
    d.ellipse([150, 220, 340, 320], fill=(112, 108, 104, 255))                                    # body
    d.ellipse([310, 235, 390, 300], fill=(120, 116, 112, 255))                                    # head
    d.polygon([(385, 255), (420, 268), (385, 282)], fill=(130, 124, 118, 255))                    # snout
    d.ellipse([414, 262, 424, 272], fill=(200, 130, 140, 255))                                    # nose
    d.ellipse([320, 215, 350, 245], fill=(180, 140, 140, 255))                                    # ear
    d.line([(352, 258), (366, 266)], fill=(30, 30, 30, 255), width=5)                             # closed eye, an x
    d.line([(352, 268), (366, 256)], fill=(30, 30, 30, 255), width=5)
    for x in (200, 240, 280, 310):
        d.line([(x, 225), (x - 6, 185)], fill=(190, 150, 150, 255), width=8)                      # legs in the air
    d.ellipse([200, 260, 300, 310], fill=(150, 146, 140, 255))                                    # pale belly
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'DeadRat.png')


dead_rat()


def framed_first():
    # WALL OF FIRSTS: a dark wooden frame with a cream paper in it, lines of print and a red seal
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rectangle([120, 90, 392, 430], fill=(84, 52, 30, 255))
    d.rectangle([140, 110, 372, 410], fill=(60, 36, 20, 255))
    d.rectangle([152, 122, 360, 398], fill=(238, 228, 204, 255))
    d.rectangle([172, 142, 340, 164], fill=(60, 56, 50, 255))           # headline
    for y in range(186, 330, 18):
        d.line([(172, y), (340 - (y % 36), y)], fill=(130, 124, 112, 255), width=6)
    for k in range(5):                                                    # five stars, as dots
        d.ellipse([178 + k * 30, 340, 196 + k * 30, 358], fill=(200, 160, 60, 255))
    d.ellipse([300, 344, 344, 388], fill=(170, 40, 40, 255))             # the seal
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'FramedFirst.png')


framed_first()

def sea_salt():
    # a shallow unglazed clay dish heaped with grey-white crystals of boiled sea salt, a few spilled beside it
    S = 512; rnd = random.Random(442); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([70, 330, 450, 450], fill=(0, 0, 0, 70))
    d.ellipse([70, 250, 442, 420], fill=(150, 92, 60, 255))
    d.ellipse([88, 240, 424, 380], fill=(176, 112, 74, 255))
    d.ellipse([110, 252, 402, 362], fill=(120, 74, 50, 255))
    d.pieslice([118, 150, 394, 370], 180, 360, fill=(226, 228, 230, 255))
    d.ellipse([112, 250, 400, 352], fill=(222, 224, 228, 255))
    for k in range(260):
        x, y = rnd.uniform(140, 372), rnd.uniform(170, 340)
        if ((x - 256) / 125.0) ** 2 + ((y - 280) / 100.0) ** 2 > 1: continue
        r = rnd.uniform(4, 10); c = rnd.choice([(246, 248, 250), (206, 210, 216), (236, 238, 242), (188, 194, 202)])
        d.polygon([(x, y - r), (x + r, y), (x, y + r), (x - r, y)], fill=c + (255,))
    for k in range(14):
        x, y = rnd.uniform(380, 470), rnd.uniform(380, 440); r = rnd.uniform(4, 8)
        d.polygon([(x, y - r), (x + r, y), (x, y + r), (x - r, y)], fill=(236, 238, 242, 255))
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'SeaSalt.png')

sea_salt()

def broom():
    # a straw broom leaning to the right against nothing, its bound head on the floor; Broom_Shut is the same, mirrored
    S = 512; rnd = random.Random(444); img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.ellipse([150, 430, 330, 470], fill=(0, 0, 0, 60))
    d.line([(350, 40), (240, 340)], fill=(120, 78, 44, 255), width=20)
    d.line([(346, 44), (240, 330)], fill=(156, 106, 64, 255), width=7)
    for k in range(70):
        x0 = rnd.uniform(214, 266); x1 = x0 + rnd.uniform(-90, 50); y1 = rnd.uniform(430, 456)
        c = rnd.choice([(214, 180, 96), (196, 160, 80), (230, 200, 118), (176, 140, 66)])
        d.line([(x0, 330), (x1, y1)], fill=c + (255,), width=5)
    d.rounded_rectangle([206, 318, 280, 352], radius=8, fill=(150, 46, 40, 255))
    d.line([(206, 335), (280, 335)], fill=(110, 30, 28, 255), width=4)
    small = img.resize((128, 128), Image.LANCZOS)
    small.save(OUT + 'Broom.png')
    small.transpose(Image.FLIP_LEFT_RIGHT).save(OUT + 'Broom_Shut.png')

broom()

def back_in_five():
    # a little hanging slate on a string: a chalk clock face with its hand at five past, and five chalk ticks under it
    import math
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.line([(256, 30), (150, 120)], fill=(170, 140, 100, 255), width=6)
    d.line([(256, 30), (362, 120)], fill=(170, 140, 100, 255), width=6)
    d.ellipse([244, 18, 268, 42], fill=(120, 100, 80, 255))
    d.rounded_rectangle([96, 110, 416, 440], radius=22, fill=(140, 96, 56, 255))
    d.rounded_rectangle([116, 130, 396, 420], radius=14, fill=(46, 52, 50, 255))
    chalk = (232, 232, 222, 255)
    d.ellipse([176, 150, 336, 310], outline=chalk, width=9)
    for k in range(12):
        a = math.radians(k * 30)
        x0, y0 = 256 + 66 * math.sin(a), 230 - 66 * math.cos(a)
        x1, y1 = 256 + 76 * math.sin(a), 230 - 76 * math.cos(a)
        d.line([(x0, y0), (x1, y1)], fill=chalk, width=5)
    d.line([(256, 230), (256, 175)], fill=chalk, width=9)
    a = math.radians(30)
    d.line([(256, 230), (256 + 60 * math.sin(a), 230 - 60 * math.cos(a))], fill=chalk, width=6)
    for k in range(4): d.line([(176 + k * 34, 340), (176 + k * 34, 395)], fill=chalk, width=8)
    d.line([(164, 385), (296, 345)], fill=chalk, width=8)
    d.line([(330, 335), (360, 395)], fill=(230, 200, 120, 255), width=8)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'BackInFive.png')

back_in_five()

def noren_folded():
    # CURTAIN FOLDED. Noren_In: the noren's own rod with nothing hanging from it but the stubs of its loops (cut from
    # Noren.png, so they match). NorenBundle: the curtain folded in three, indigo with its white stripes and a corner
    # of the fish showing, lying on the counter (drawn small over the bar).
    src = Image.open(OUT + 'Noren.png').convert('RGBA')
    rod = Image.new('RGBA', src.size, (0, 0, 0, 0))
    rod.paste(src.crop((0, 0, src.size[0], 35)), (0, 0))
    d = ImageDraw.Draw(rod)
    d.ellipse([18, 112, 110, 122], fill=(0, 0, 0, 40))
    rod.save(OUT + 'Noren_In.png')
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    d.rounded_rectangle([70, 200, 450, 380], radius=24, fill=(0, 0, 0, 70))
    for k, (dy, shade) in enumerate([(0, 0), (-34, 10), (-68, 20)]):
        c = (38 + shade, 58 + shade, 120 + shade, 255)
        d.rounded_rectangle([60, 170 + dy, 440, 330 + dy], radius=22, fill=c, outline=(24, 36, 84, 255), width=6)
    top = 102
    d.line([(90, top + 150), (410, top + 150)], fill=(236, 236, 236, 255), width=10)
    d.line([(90, top + 176), (410, top + 176)], fill=(236, 236, 236, 255), width=10)
    d.ellipse([280, top + 40, 380, top + 110], fill=(244, 244, 240, 255))
    d.polygon([(380, top + 75), (420, top + 45), (420, top + 105)], fill=(244, 244, 240, 255))
    d.ellipse([300, top + 64, 314, top + 78], fill=(30, 40, 80, 255))
    d.line([(60, top + 200), (440, top + 200)], fill=(24, 36, 84, 255), width=4)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'NorenBundle.png')

def livery_apron():
    # LIVERY. A plain apron seen from the front, near-white so the house colour tints it (drawn over the host and the
    # apprentice): a bib with a neck strap, a wider skirt below a waist band, the band's ties hanging at the sides,
    # and a pocket. Livery_Apron.png.
    S = 512; img = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(img)
    edge = (150, 150, 150, 255); cloth = (246, 246, 246, 255); shade = (222, 222, 222, 255)
    d.line([(200, 120), (256, 40), (312, 120)], fill=edge, width=14)
    d.polygon([(196, 110), (316, 110), (330, 236), (182, 236)], fill=cloth, outline=edge)
    d.polygon([(150, 250), (362, 250), (392, 470), (120, 470)], fill=cloth, outline=edge)
    d.rectangle([140, 230, 372, 262], fill=shade, outline=edge)
    d.line([(140, 246), (100, 330)], fill=edge, width=10)
    d.line([(372, 246), (412, 330)], fill=edge, width=10)
    d.rounded_rectangle([206, 320, 306, 400], radius=8, fill=shade, outline=edge, width=4)
    d.line([(128, 452), (384, 452)], fill=shade, width=12)
    img.resize((128, 128), Image.LANCZOS).save(OUT + 'Livery_Apron.png')


def net_torn():
    # MENDING THE NETS (leviathan round 490): the coiled net, greyed and stained, with ragged holes bitten out of it
    random.seed(490)
    src = Image.open('Textures/OpenSeas/Fishing/NetCoiled.png').convert('RGBA')
    im = src.copy()
    px = im.load()
    W, H = im.size
    for y in range(H):
        for x in range(W):
            r, g, b, a = px[x, y]
            if a == 0: continue
            grey = (r + g + b) // 3
            px[x, y] = ((r + grey * 2) // 3 - 6, (g + grey * 2) // 3 - 14, (b + grey * 2) // 3 - 16, a)
    d = ImageDraw.Draw(im)
    for k in range(5):      # holes: the teeth went through
        cx, cy = random.randint(28, 100), random.randint(28, 100)
        pts = [(cx + random.randint(-14, 14), cy + random.randint(-12, 12)) for _ in range(7)]
        d.polygon(pts, fill=(0, 0, 0, 0))
    for k in range(9):      # loose strands hanging out of the holes
        x0, y0 = random.randint(24, 104), random.randint(24, 104)
        d.line([(x0, y0), (x0 + random.randint(-16, 16), y0 + random.randint(6, 20))], fill=(150, 130, 105, 255), width=2)
    for k in range(3):      # the dark of the whale on it
        cx, cy = random.randint(36, 92), random.randint(36, 92)
        for y in range(cy - 10, cy + 10):
            for x in range(cx - 14, cx + 14):
                if 0 <= x < W and 0 <= y < H and ((x - cx) / 14.0) ** 2 + ((y - cy) / 10.0) ** 2 < 1:
                    r, g, b, a = px[x, y]
                    if a: px[x, y] = (r * 2 // 3, g * 2 // 3, b * 3 // 4, a)
    im.save('Textures/OpenSeas/Fishing/NetTorn.png')


def net_mended():
    # MENDING THE NETS: the coiled net with pale new cord knotted across where the whale tore it, and a black tooth tied on
    random.seed(4901)
    im = Image.open('Textures/OpenSeas/Fishing/NetCoiled.png').convert('RGBA')
    d = ImageDraw.Draw(im)
    for k in range(5):
        cx, cy = random.randint(30, 98), random.randint(30, 98)
        for j in range(-2, 3):
            d.line([(cx - 12, cy + j * 5), (cx + 12, cy + j * 5 + random.randint(-2, 2))], fill=(236, 226, 196, 255), width=2)
            d.line([(cx + j * 5, cy - 10), (cx + j * 5 + random.randint(-2, 2), cy + 10)], fill=(226, 214, 180, 255), width=2)
        for j in range(-2, 3):
            d.ellipse([cx + j * 5 - 2, cy + j * 5 - 2, cx + j * 5 + 2, cy + j * 5 + 2], fill=(200, 180, 140, 255))
    d.polygon([(92, 22), (104, 24), (96, 48)], fill=(30, 28, 36, 255), outline=(90, 90, 100, 255))     # the tooth
    d.line([(98, 24), (90, 14)], fill=(236, 226, 196, 255), width=2)
    im.save('Textures/OpenSeas/Fishing/NetMended.png')


def cook_portrait():
    # TWO MONTHS RUNNING (round 494): a small framed portrait of a cook in a white cap, on a little easel foot
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.line([(64, 100), (48, 122)], fill=(92, 62, 36, 255), width=4)        # easel legs
    d.line([(64, 100), (80, 122)], fill=(92, 62, 36, 255), width=4)
    d.rectangle([30, 14, 98, 104], fill=(150, 108, 44, 255), outline=(96, 66, 26, 255), width=3)     # gilt frame
    d.rectangle([38, 22, 90, 96], fill=(58, 74, 96, 255))                  # the painted ground
    d.rectangle([40, 24, 88, 94], outline=(196, 160, 80, 255))
    d.chord([44, 78, 84, 118], 180, 360, fill=(236, 236, 230, 255))        # white coat shoulders, inside the frame
    d.rectangle([38, 97, 90, 104], fill=(150, 108, 44, 255))
    d.ellipse([52, 48, 76, 76], fill=(222, 178, 140, 255))                  # face
    d.ellipse([57, 58, 60, 61], fill=(40, 30, 30, 255)); d.ellipse([67, 58, 70, 61], fill=(40, 30, 30, 255))
    d.arc([58, 62, 70, 70], 20, 160, fill=(120, 60, 50, 255), width=2)      # a proud little smile
    d.rectangle([52, 40, 76, 50], fill=(248, 248, 244, 255))                # the cook's cap
    d.ellipse([48, 26, 80, 46], fill=(248, 248, 244, 255))
    d.ellipse([60, 8, 68, 16], fill=(214, 172, 66, 255))                    # a gold star on the frame's top
    im.save(OUT + 'CookPortrait.png')


def trophy_ladle():
    # THE TROPHY LADLE (round 497): a silver ladle hung on a little wooden stand, an engraved brass plate under it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rectangle([30, 108, 98, 120], fill=(110, 72, 40, 255), outline=(70, 44, 24, 255))     # the base
    d.rectangle([60, 18, 68, 110], fill=(124, 82, 46, 255), outline=(80, 52, 28, 255))      # the post
    d.rectangle([44, 14, 84, 22], fill=(124, 82, 46, 255), outline=(80, 52, 28, 255))       # the arm
    d.ellipse([70, 20, 76, 26], fill=(150, 150, 150, 255))                                  # the hook
    d.line([(73, 24), (82, 74)], fill=(200, 204, 210, 255), width=5)                         # the handle
    d.line([(74, 24), (83, 74)], fill=(240, 242, 246, 255), width=1)
    d.ellipse([66, 70, 100, 96], fill=(196, 200, 208, 255), outline=(130, 134, 142, 255), width=2)   # the bowl
    d.ellipse([72, 74, 86, 82], fill=(250, 252, 255, 255))                                  # its shine
    d.rectangle([36, 94, 60, 106], fill=(204, 160, 64, 255), outline=(150, 110, 40, 255))   # the engraved plate
    for y in (98, 102):
        d.line([(40, y), (56, y)], fill=(130, 92, 30, 255), width=1)
    d.polygon([(44, 40), (47, 48), (56, 48), (49, 53), (52, 61), (44, 56), (36, 61), (39, 53), (32, 48), (41, 48)], fill=(220, 176, 60, 255))     # a star on the post
    im.save(OUT + 'TrophyLadle.png')


def whale_oil():
    # THE WHALE-OIL LAMP (leviathan round 500): a stoppered clay jar of pale gold oil, a blue-green gleam on its shoulder
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([30, 40, 98, 116], fill=(150, 104, 66, 255), outline=(96, 62, 36, 255), width=3)     # the jar's belly
    d.rectangle([50, 24, 78, 48], fill=(150, 104, 66, 255), outline=(96, 62, 36, 255), width=3)    # its neck
    d.rectangle([52, 12, 76, 26], fill=(180, 140, 92, 255), outline=(110, 80, 46, 255), width=2)   # the cork
    d.ellipse([40, 62, 88, 106], fill=(214, 186, 96, 255))                                        # the oil seen through a glaze window
    d.ellipse([48, 70, 64, 82], fill=(120, 240, 210, 200))                                        # the cold gleam
    d.arc([36, 44, 92, 112], 200, 260, fill=(120, 240, 210, 255), width=3)
    d.line([(44, 36), (84, 36)], fill=(96, 62, 36, 255), width=2)                                 # the cord round the neck
    d.polygon([(84, 36), (94, 50), (88, 52)], fill=(96, 62, 36, 255))
    im.save(OUT + 'WhaleOil.png')


def scroll_seal():
    # SIGNED IN GOLD (round 501): a red wax seal with a gold rim and a fish pressed into it, for the scroll's paper
    S = 64
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    random.seed(501)
    pts = []
    import math
    for k in range(18):
        a = k / 18.0 * 2 * math.pi
        r = 28 + random.randint(-3, 2)
        pts.append((32 + r * math.cos(a), 32 + r * math.sin(a)))
    d.polygon(pts, fill=(160, 24, 28, 255))                              # the spill of wax
    d.ellipse([10, 10, 54, 54], fill=(186, 34, 36, 255), outline=(216, 176, 74, 255), width=3)     # the gold rim
    d.ellipse([16, 16, 48, 48], outline=(130, 16, 20, 255), width=2)
    d.ellipse([22, 26, 40, 38], fill=(120, 14, 18, 255))                 # a fish pressed in
    d.polygon([(40, 32), (47, 26), (47, 38)], fill=(120, 14, 18, 255))
    d.ellipse([25, 29, 28, 32], fill=(216, 176, 74, 255))
    im.save(OUT + 'ScrollSeal.png')


def scarred_scale():
    # THE WHALE'S PLATE, RETURNED (leviathan round 510): a broad grey-blue shard of scale, ridged, with an old
    # pale scar across it and a wet gleam at the top edge
    import math
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    random.seed(510)
    pts = []
    for k in range(14):
        a = math.pi * (0.95 + k / 13.0 * 1.1)                  # a fan-shaped shard, round on top, broken below
        r = 52 + random.randint(-3, 3)
        pts.append((64 + r * math.cos(a) * 1.05, 84 + r * math.sin(a)))
    pts += [(112, 92), (94, 104), (82, 98), (66, 112), (50, 100), (34, 108), (16, 92)]
    d.polygon(pts, fill=(78, 102, 122, 255), outline=(40, 54, 70, 255))
    for k in range(5):                                       # the growth ridges
        r = 12 + k * 9
        d.arc([64 - r * 1.05, 84 - r, 64 + r * 1.05, 84 + r], 200, 340, fill=(54, 74, 92, 255), width=3)
    d.line([(30, 56), (52, 66), (70, 60), (96, 76)], fill=(206, 214, 214, 255), width=4)   # the old scar
    d.line([(30, 56), (52, 66), (70, 60), (96, 76)], fill=(150, 160, 166, 255), width=1)
    d.arc([22, 34, 106, 120], 215, 250, fill=(150, 236, 220, 220), width=4)                # the wet gleam
    im.save(OUT + 'ScarredScale.png')


def birthday_candle():
    # CANDLES IN STOCK (round 511): a short fat cream candle with a red spiral, a black wick and a small flame
    S = 64
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([18, 50, 46, 58], fill=(0, 0, 0, 60))                                   # shadow
    d.rectangle([22, 24, 42, 54], fill=(240, 228, 196, 255), outline=(150, 126, 90, 255), width=2)
    d.ellipse([22, 20, 42, 28], fill=(250, 240, 214, 255), outline=(150, 126, 90, 255), width=2)
    for k in range(4):                                                                 # the red spiral
        y = 28 + k * 7
        d.line([(23, y + 5), (41, y)], fill=(196, 48, 48, 255), width=3)
    d.line([(32, 24), (32, 16)], fill=(30, 26, 24, 255), width=2)                      # the wick
    d.ellipse([28, 4, 36, 17], fill=(255, 200, 80, 255))                               # the flame
    d.ellipse([30, 9, 34, 16], fill=(255, 246, 200, 255))
    im.save(OUT + 'BirthdayCandle.png')


def bar_tally():
    # TALLY ON THE COUNTER (round 517): one notch cut into the bar's lacquer, a dark groove with a pale worn edge
    W, H = 16, 64
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.polygon([(4, 3), (12, 3), (10, 61), (6, 61)], fill=(26, 16, 12, 255))          # the groove
    d.line([(4, 3), (6, 61)], fill=(222, 196, 140, 255), width=2)                    # the cut edge, catching light
    d.line([(12, 3), (10, 61)], fill=(120, 80, 52, 255), width=1)
    im.save(OUT + 'BarTally.png')


def whale_relics():
    # THE TOOTH ON THE NET (leviathan round 520): three things the whale-mended net brings up that are not fish, each
    # mounted on a dark board to hang behind the counter: a shed tooth, a scrap of scarred hide, a giant barnacle
    import math
    def board(d):
        d.rounded_rectangle([14, 14, 114, 114], radius=10, fill=(52, 36, 28, 255), outline=(30, 20, 14, 255), width=3)
        for x, y in ((22, 22), (106, 22), (22, 106), (106, 106)):
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(170, 150, 110, 255))
    # the tooth: a long curved ivory cone, root dark, tip worn
    im = Image.new('RGBA', (128, 128), (0, 0, 0, 0)); d = ImageDraw.Draw(im); board(d)
    pts = []
    for k in range(21):
        t = k / 20.0
        cx = 40 + 50 * t + 14 * math.sin(t * math.pi)
        cy = 96 - 70 * t
        w = 14 * (1 - t) + 1.5
        pts.append((cx, cy, w))
    left = [(x - w, y) for x, y, w in pts]; right = [(x + w, y) for x, y, w in pts][::-1]
    d.polygon(left + right, fill=(232, 222, 196, 255), outline=(150, 136, 104, 255))
    d.polygon([(26, 96), (54, 96), (50, 106), (30, 106)], fill=(140, 104, 76, 255))          # the root
    for k in range(4, 18, 4):
        x, y, w = pts[k]; d.line([(x - w + 2, y), (x + w - 2, y - 2)], fill=(196, 184, 150, 255), width=1)
    im.save(OUT + 'WhaleTooth.png')
    # the hide: a ragged grey-blue patch with a pale scar, nailed on
    im = Image.new('RGBA', (128, 128), (0, 0, 0, 0)); d = ImageDraw.Draw(im); board(d)
    random.seed(520)
    pts = []
    for k in range(16):
        a = k / 16.0 * 2 * math.pi
        r = 38 + random.randint(-7, 5)
        pts.append((64 + r * math.cos(a), 64 + r * 0.85 * math.sin(a)))
    d.polygon(pts, fill=(70, 88, 104, 255), outline=(36, 46, 58, 255))
    for k in range(9):
        x = random.randint(36, 92); y = random.randint(40, 88)
        d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(92, 112, 128, 255))
    d.line([(38, 50), (60, 66), (74, 60), (94, 80)], fill=(214, 206, 196, 255), width=5)
    d.line([(38, 50), (60, 66), (74, 60), (94, 80)], fill=(160, 150, 144, 255), width=1)
    for x, y in pts[::4]:
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(120, 120, 126, 255))                   # the nails
    im.save(OUT + 'WhaleHide.png')
    # the barnacle: a rough white-grey volcano of plates with a dark mouth
    im = Image.new('RGBA', (128, 128), (0, 0, 0, 0)); d = ImageDraw.Draw(im); board(d)
    d.ellipse([24, 30, 104, 108], fill=(176, 172, 160, 255), outline=(110, 104, 96, 255), width=3)
    for k in range(6):
        a = k / 6.0 * 2 * math.pi
        x = 64 + 26 * math.cos(a); y = 69 + 24 * math.sin(a)
        d.polygon([(64, 69), (x - 10 * math.sin(a), y + 10 * math.cos(a)), (x + 10 * math.sin(a), y - 10 * math.cos(a))], fill=(206, 202, 190, 255), outline=(130, 124, 114, 255))
    d.ellipse([52, 58, 76, 80], fill=(40, 34, 36, 255))
    d.ellipse([56, 62, 72, 76], fill=(70, 30, 40, 255))
    im.save(OUT + 'WhaleBarnacle.png')
