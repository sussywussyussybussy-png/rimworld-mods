# Art for the cesspit (Source/Cesspit*.cs), made in a cloud session with Pillow. Run from the mod's root:
#   python3 Source/AudioGen/cloud/CesspitArt.py            (everything)
#   python3 Source/AudioGen/cloud/CesspitArt.py world      (one piece, by its function's name)
import math, random, sys
from PIL import Image, ImageDraw, ImageFilter

OUT = 'Textures/OpenSeas/Cesspit/'

def spiral(size, arms, turns, colours, width, fade=True):
    # a whirlpool seen from above: arms of foam curling in to a dark eye
    im = Image.new('RGBA', (size, size), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    c = size / 2.0
    for a in range(arms):
        base = a * 2 * math.pi / arms
        pts = []
        steps = 220
        for k in range(steps):
            t = k / float(steps - 1)
            r = c * 0.95 * (1 - t) + c * 0.06
            ang = base + t * turns * 2 * math.pi
            pts.append((c + r * math.cos(ang), c + r * math.sin(ang), t))
        for k in range(len(pts) - 1):
            x0, y0, t = pts[k]; x1, y1, _ = pts[k + 1]
            col = colours[min(len(colours) - 1, int(t * len(colours)))]
            alpha = int(255 * (0.25 + 0.75 * t)) if fade else 255
            wd = max(1, int(width * (0.4 + 0.8 * t)))
            d.line([(x0, y0), (x1, y1)], fill=col + (alpha,), width=wd)
    return im

def world():
    # the overlay on the cesspit's tile: a soft ring of clear green-blue water, white foam arms, a dark centre
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for r in range(120, 0, -2):
        t = r / 120.0
        col = (int(90 + 80 * t), int(230 - 40 * t), int(210 - 10 * t), int(170 * (1 - t) ** 0.5))
        d.ellipse([128 - r, 128 - r, 128 + r, 128 + r], fill=col)
    sp = spiral(S, 4, 1.3, [(170, 250, 235), (220, 255, 250), (255, 255, 255)], 7)
    im.alpha_composite(sp)
    d = ImageDraw.Draw(im)
    for r in range(22, 0, -1):
        t = r / 22.0
        d.ellipse([128 - r, 128 - r, 128 + r, 128 + r], fill=(int(10 + 30 * t), int(40 + 60 * t), int(50 + 60 * t), 255))
    im = im.filter(ImageFilter.GaussianBlur(0.8))
    im.save(OUT + 'World.png')

def world_icon():
    # the icon when the world map is zoomed out: the whirlpool on a round tile of crystal water, outlined
    S = 64
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([2, 2, 61, 61], fill=(18, 60, 70, 255))
    d.ellipse([5, 5, 58, 58], fill=(110, 225, 205, 255))
    sp = spiral(S, 3, 1.2, [(200, 255, 245), (255, 255, 255)], 3, fade=False)
    im.alpha_composite(sp)
    d = ImageDraw.Draw(im)
    d.ellipse([27, 27, 37, 37], fill=(14, 40, 50, 255))
    im.save(OUT + 'WorldIcon.png')

def dive_button(down):
    # the dive and surface buttons: a little whirlpool in clear green water, a white arrow through it
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for r in range(112, 0, -2):
        t = r / 112.0
        d.ellipse([128 - r, 128 - r, 128 + r, 128 + r], fill=(int(40 + 60 * t), int(150 + 70 * t), int(150 + 50 * t), 255))
    im.alpha_composite(spiral(S, 3, 1.2, [(150, 240, 225), (210, 255, 248), (255, 255, 255)], 6))
    ring = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    ImageDraw.Draw(ring).ellipse([16, 16, 240, 240], outline=(20, 60, 70, 255), width=8)
    im.alpha_composite(ring)
    a = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    ad = ImageDraw.Draw(a)
    tip, tail = (196, 60) if down else (60, 196)
    sgn = 1 if down else -1
    ad.rectangle([116, min(tip, tail) + (0 if down else 46), 140, max(tip, tail) - (46 if down else 0)], fill=(255, 255, 255, 255))
    ad.polygon([(128, tip), (128 - 50, tip - sgn * 58), (128 + 50, tip - sgn * 58)], fill=(255, 255, 255, 255))
    shadow = a.filter(ImageFilter.GaussianBlur(5))
    sh = Image.new('RGBA', (S, S), (10, 30, 40, 0)); sh.putalpha(shadow.split()[3].point(lambda v: int(v * 0.7)))
    im.alpha_composite(sh, (4, 6)); im.alpha_composite(a)
    im.resize((128, 128), Image.LANCZOS).save(OUT + ('DiveDown.png' if down else 'DiveUp.png'))

def dive_down(): dive_button(True)
def dive_up(): dive_button(False)

def hole():
    # the hole in the middle of every layer, from above: a ring of pale glassy stones round dark water that spirals down
    S = 320
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    c = S / 2.0
    for r in range(150, 0, -2):              # a soft halo of disturbed silt
        t = r / 150.0
        a = int(120 * (1 - t) ** 0.7) if t > 0.62 else 0
        if a: d.ellipse([c - r, c - r, c + r, c + r], fill=(70, 96, 104, a))
    for r in range(94, 0, -1):               # the water going down, darker to the middle
        t = r / 94.0
        d.ellipse([c - r, c - r, c + r, c + r], fill=(int(6 + 40 * t), int(18 + 70 * t), int(30 + 80 * t), 255))
    sp = spiral(188, 3, 1.6, [(60, 140, 150), (110, 200, 200), (170, 240, 235)], 4)
    im.alpha_composite(sp, (int(c - 94), int(c - 94)))
    rnd = random.Random(524)
    stones = 30
    for k in range(stones):                  # the ring of clear stones
        ang = k * 2 * math.pi / stones + rnd.uniform(-0.05, 0.05)
        rr = rnd.uniform(98, 112)
        x, y = c + rr * math.cos(ang), c + rr * math.sin(ang)
        w = rnd.uniform(10, 17)
        base = (rnd.randint(150, 190), rnd.randint(215, 240), rnd.randint(215, 235))
        d.ellipse([x - w + 2, y - w * 0.8 + 4, x + w + 2, y + w * 0.8 + 4], fill=(20, 40, 50, 150))
        d.ellipse([x - w, y - w * 0.8, x + w, y + w * 0.8], fill=base + (255,), outline=(70, 120, 130, 255), width=2)
        d.ellipse([x - w * 0.45, y - w * 0.55, x, y - w * 0.1], fill=(240, 255, 252, 220))
    im = im.resize((256, 256), Image.LANCZOS)
    im.save(OUT + 'Hole.png')

def _grey(v, a=255): return (v, v, v, a)

def _body(d, cx, top, w, light, dark, sleeves=True, bulk=1.0):
    # a suit laid flat: torso, arms out, legs apart
    tw = int(30 * bulk * w); th = int(42 * bulk)
    d.rounded_rectangle([cx - tw, top, cx + tw, top + th], 10, fill=_grey(light), outline=_grey(dark), width=3)
    if sleeves:
        for s in (-1, 1):
            d.polygon([(cx + s * tw, top + 4), (cx + s * (tw + int(26 * bulk)), top + 40), (cx + s * (tw + int(16 * bulk)), top + 48), (cx + s * (tw - 2), top + 22)], fill=_grey(light), outline=_grey(dark))
    for s in (-1, 1):
        d.rounded_rectangle([cx + (2 if s > 0 else -int(24 * bulk)), top + th - 6, cx + (int(24 * bulk) if s > 0 else -2), top + th + int(46 * bulk)], 6, fill=_grey(light), outline=_grey(dark), width=3)

def gear():
    G = OUT + 'Gear/'
    import os
    os.makedirs(G, exist_ok=True)
    def canvas(): 
        im = Image.new('RGBA', (128, 128), (0, 0, 0, 0)); return im, ImageDraw.Draw(im)
    def save(im, n):
        sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); sh.putalpha(im.split()[3].point(lambda v: int(v * 0.35)))
        out = Image.new('RGBA', im.size, (0, 0, 0, 0)); out.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2)), (2, 3)); out.alpha_composite(im)
        out.save(G + n + '.png')
    # air bladder
    im, d = canvas()
    d.ellipse([22, 34, 100, 104], fill=_grey(205), outline=_grey(70), width=4)
    for k in range(3): d.arc([34 + k * 6, 46 + k * 4, 88 - k * 6, 96 - k * 4], 200, 330, fill=_grey(235), width=2)
    d.line([(90, 48), (106, 26)], fill=_grey(90), width=6); d.rounded_rectangle([100, 14, 116, 28], 4, fill=_grey(250), outline=_grey(80), width=2)
    d.line([(30, 60), (14, 70)], fill=_grey(80), width=4)
    save(im, 'OS_PitBladder')
    # air tank
    im, d = canvas()
    d.rounded_rectangle([42, 22, 86, 112], 20, fill=_grey(215), outline=_grey(60), width=4)
    d.rectangle([56, 10, 72, 24], fill=_grey(140), outline=_grey(60), width=2); d.ellipse([52, 4, 76, 14], fill=_grey(180), outline=_grey(60), width=2)
    for y in (46, 86): d.rectangle([36, y, 92, y + 8], fill=_grey(110), outline=_grey(50), width=2)
    d.line([(48, 34), (48, 100)], fill=_grey(250), width=4)
    save(im, 'OS_PitTank')
    # pit helmet
    im, d = canvas()
    d.ellipse([18, 14, 110, 106], fill=_grey(210), outline=_grey(60), width=4)
    d.rectangle([24, 92, 104, 112], fill=_grey(170), outline=_grey(60), width=3)
    d.ellipse([40, 36, 88, 84], fill=_grey(70), outline=_grey(240), width=6)
    d.ellipse([50, 44, 64, 58], fill=_grey(200, 200))
    for a in range(8):
        ang = a * math.pi / 4; x, y = 64 + 30 * math.cos(ang), 60 + 30 * math.sin(ang)
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=_grey(250))
    save(im, 'OS_PitHelmet')
    # suits
    im, d = canvas()
    _body(d, 64, 14, 1.0, 200, 60)
    for y in (24, 40): d.line([(36, y), (92, y)], fill=_grey(120), width=4)
    for x in (44, 84): d.line([(x, 66), (x, 70)], fill=_grey(120), width=6)
    save(im, 'OS_PitSuitGarden')
    im, d = canvas()
    _body(d, 64, 12, 1.15, 185, 50, bulk=1.05)
    for y in range(20, 56, 8): d.line([(30, y), (98, y)], fill=_grey(110), width=3)
    d.ellipse([54, 26, 74, 46], fill=_grey(240), outline=_grey(60), width=3)
    save(im, 'OS_PitSuitDeep')
    im, d = canvas()
    _body(d, 64, 12, 1.1, 150, 30, bulk=1.05)
    for y in (22, 36, 50): d.rectangle([34, y, 94, y + 9], fill=_grey(120), outline=_grey(30), width=2)
    d.line([(64, 14), (64, 56)], fill=_grey(255), width=3)
    for x in (40, 88): d.line([(x, 62), (x, 104)], fill=_grey(255), width=2)
    save(im, 'OS_PitSuitAbyss')
    # liners
    for n, kind in (('OS_PitLinerHeated', 'wire'), ('OS_PitLinerCooled', 'tube')):
        im, d = canvas()
        _body(d, 64, 16, 0.85, 225, 90, bulk=0.9)
        if kind == 'wire':
            for k in range(5): d.line([(42, 22 + k * 8), (86, 26 + k * 8)], fill=_grey(110), width=2)
            d.rectangle([56, 48, 72, 58], fill=_grey(80))
        else:
            for x in (48, 64, 80): d.line([(x, 20), (x, 56)], fill=_grey(140), width=3)
            d.polygon([(64, 8), (56, 20), (72, 20)], fill=_grey(160))
        save(im, n)
    # pressure charm (its own colours: it is not tinted)
    im, d = canvas()
    d.ellipse([20, 12, 108, 100], outline=(150, 110, 70, 255), width=3)
    for k in range(14):
        ang = math.pi * 0.15 + k * math.pi * 0.7 / 13 + math.pi * 0.0
        x, y = 64 + 44 * math.cos(ang), 56 + 44 * math.sin(ang)
        d.ellipse([x - 6, y - 6, x + 6, y + 6], fill=(70, 160, 110, 255), outline=(30, 90, 60, 255))
    cols = [(150, 80, 200), (70, 190, 220), (240, 210, 90)]
    for k in range(3):
        x = 50 + k * 14; y = 104
        d.polygon([(x, y - 14), (x + 8, y), (x, y + 12), (x - 8, y)], fill=cols[k] + (255,), outline=(255, 255, 255, 255))
    save(im, 'OS_PitCharm')

# ---------------------------------------------------------------- the plants of the layers (CesspitPlants, round 530)
def _ol(d, shape, box, fill, outline=(20, 30, 34, 255), w=3):
    getattr(d, shape)(box, fill=fill, outline=outline, width=w)

def _stalk(d, x0, y0, x1, y1, bend, col, w):
    pts = []
    for k in range(21):
        t = k / 20.0
        x = x0 + (x1 - x0) * t + math.sin(t * math.pi) * bend
        y = y0 + (y1 - y0) * t
        pts.append((x, y))
    d.line(pts, fill=(20, 30, 34, 255), width=w + 4, joint='curve')
    d.line(pts, fill=col, width=w, joint='curve')
    return pts

def plant_art(kind, rnd):
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    base = S - 14
    if kind == 'BellKelp':
        for k in range(rnd.randint(3, 4)):
            x = rnd.randint(80, 176); top = rnd.randint(30, 80)
            pts = _stalk(d, x, base, x + rnd.randint(-30, 30), top, rnd.randint(-25, 25), (96, 120, 52, 255), 7)
            for t in (0.45, 0.7, 0.95):
                px, py = pts[int(t * 20)]
                _ol(d, 'pieslice', [px - 16, py - 10, px + 16, py + 22], (222, 186, 76, 255)) if False else None
                d.polygon([(px - 15, py + 14), (px - 9, py - 8), (px + 9, py - 8), (px + 15, py + 14)], fill=(226, 190, 80, 255), outline=(20, 30, 34, 255))
                d.ellipse([px - 4, py + 10, px + 4, py + 18], fill=(250, 236, 170, 255))
    elif kind == 'GlassKelp':
        for k in range(rnd.randint(4, 6)):
            x = rnd.randint(70, 186)
            pts = _stalk(d, x, base, x + rnd.randint(-40, 40), rnd.randint(20, 70), rnd.randint(-35, 35), (150, 236, 232, 190), 12)
            d.line(pts, fill=(240, 255, 255, 200), width=2)
    elif kind == 'SnowAnemone':
        _ol(d, 'rounded_rectangle', [104, 170, 152, base], (200, 206, 216, 255))
        for k in range(46):
            a = rnd.uniform(math.pi * 1.05, math.pi * 1.95); r = rnd.uniform(40, 78)
            x, y = 128 + math.cos(a) * r, 176 + math.sin(a) * r
            d.line([(128, 172), (x, y)], fill=(20, 30, 34, 255), width=9)
        for k in range(46):
            a = rnd.uniform(math.pi * 1.05, math.pi * 1.95); r = rnd.uniform(40, 78)
            x, y = 128 + math.cos(a) * r, 176 + math.sin(a) * r
            d.line([(128, 172), (x, y)], fill=(246, 250, 255, 255), width=5)
            d.ellipse([x - 5, y - 5, x + 5, y + 5], fill=(190, 228, 255, 255))
    elif kind == 'SmokeFern':
        for k in range(rnd.randint(4, 6)):
            x = rnd.randint(90, 166); tx = x + rnd.randint(-70, 70); ty = rnd.randint(30, 90)
            pts = _stalk(d, 128, base, tx, ty, rnd.randint(-20, 20), (70, 66, 66, 255), 5)
            for i in range(4, 20, 2):
                px, py = pts[i]; L = 6 + i * 1.3; sgn = 1 if i % 4 == 0 else -1
                d.line([(px, py), (px + sgn * L, py - L * 0.5)], fill=(90, 84, 82, 255), width=5)
            px, py = pts[-1]
            d.ellipse([px - 7, py - 7, px + 7, py + 7], fill=(255, 140, 50, 255), outline=(120, 40, 20, 255), width=2)
    elif kind == 'InkMoss':
        for k in range(rnd.randint(6, 9)):
            x = rnd.randint(60, 196); y = rnd.randint(170, 220); r = rnd.randint(18, 34)
            _ol(d, 'ellipse', [x - r, y - r * 0.7, x + r, y + r * 0.7], (44, 30, 70, 255))
        for k in range(40):
            x = rnd.randint(60, 196); y = rnd.randint(160, 230)
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(170, 120, 240, 255))
    elif kind == 'ChoirLily':
        for k in range(rnd.randint(3, 5)):
            x = rnd.randint(80, 176)
            pts = _stalk(d, x, base, x + rnd.randint(-40, 40), rnd.randint(40, 100), rnd.randint(-20, 20), (150, 160, 120, 255), 6)
            px, py = pts[-1]
            d.polygon([(px - 4, py + 8), (px - 22, py - 22), (px + 22, py - 22), (px + 4, py + 8)], fill=(246, 240, 222, 255), outline=(20, 30, 34, 255))
            d.ellipse([px - 22, py - 28, px + 22, py - 16], fill=(230, 220, 196, 255), outline=(20, 30, 34, 255), width=2)
            d.ellipse([px - 7, py - 25, px + 7, py - 19], fill=(120, 100, 80, 255))
    elif kind == 'MirrorPearlweed':
        for k in range(rnd.randint(4, 6)):
            x = rnd.randint(80, 176)
            pts = _stalk(d, x, base, x + rnd.randint(-50, 50), rnd.randint(30, 90), rnd.randint(-25, 25), (176, 186, 204, 255), 4)
            for i in range(6, 21, 3):
                px, py = pts[i]; r = 6 + (i % 2) * 2
                d.ellipse([px - r, py - r, px + r, py + r], fill=(240, 244, 252, 255), outline=(60, 70, 90, 255), width=2)
                d.ellipse([px - r * 0.5, py - r * 0.6, px, py - r * 0.1], fill=(255, 255, 255, 255))
    elif kind == 'DeepLantern':
        x = rnd.randint(110, 146)
        pts = _stalk(d, 128, base, x, 70, rnd.randint(-20, 20), (40, 50, 60, 255), 8)
        px, py = pts[-1]
        glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); gd = ImageDraw.Draw(glow)
        gd.ellipse([px - 60, py - 60, px + 60, py + 60], fill=(120, 255, 230, 120))
        im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(18)))
        d = ImageDraw.Draw(im)
        _ol(d, 'ellipse', [px - 28, py - 34, px + 28, py + 22], (150, 255, 236, 255))
        d.ellipse([px - 14, py - 24, px, py - 8], fill=(240, 255, 252, 255))
        for s in (-1, 1): d.line([(px, py + 18), (px + s * 30, py + 40)], fill=(40, 50, 60, 255), width=5)
    return im

PLANTS = ['BellKelp', 'GlassKelp', 'SnowAnemone', 'SmokeFern', 'InkMoss', 'ChoirLily', 'MirrorPearlweed', 'DeepLantern']

def plants():
    import os
    for kind in PLANTS:
        folder = OUT + 'Plants/' + kind + '/'
        os.makedirs(folder, exist_ok=True)
        for v in range(3):
            plant_art(kind, random.Random(sum(map(ord, kind)) + v * 77)).save(folder + kind + chr(ord('A') + v) + '.png')
        # the harvest: a little heap of what it gives
        icon = plant_art(kind, random.Random(5)).crop((40, 20, 216, 250))
        icon.thumbnail((112, 112), Image.LANCZOS)
        out = Image.new('RGBA', (128, 128), (0, 0, 0, 0)); out.alpha_composite(icon, ((128 - icon.width) // 2, (128 - icon.height) // 2))
        os.makedirs(OUT + 'Harvest/', exist_ok=True)
        out.save(OUT + 'Harvest/' + kind + '.png')

def pit_bar():
    # the pit sushi bar and counter: the old ones, re-cut in the cesspit's pale stone with teal for the red and the wood
    import colorsys
    for src, dst in (('Textures/OpenSeas/Cooking/SushiBar.png', 'PitSushiBar.png'), ('Textures/OpenSeas/Cooking/SushiCounter.png', 'PitSushiCounter.png')):
        im = Image.open(src).convert('RGBA'); px = im.load()
        for y in range(im.height):
            for x in range(im.width):
                r, g, b, a = px[x, y]
                if a == 0: continue
                h, l, sat = colorsys.rgb_to_hls(r / 255.0, g / 255.0, b / 255.0)
                if sat > 0.25 and l > 0.12:
                    h = 0.48; sat = min(1.0, sat * 0.9); l = min(0.9, l * 1.08)          # colour: teal
                else:
                    l = 0.25 + l * 0.75; sat = sat * 0.3; h = 0.5                       # wood and dark: pale stone
                rr, gg, bb = colorsys.hls_to_rgb(h, l, sat)
                px[x, y] = (int(rr * 255), int(gg * 255), int(bb * 255), a)
        sp = spiral(int(im.height * 0.2), 3, 1.2, [(90, 200, 190), (170, 250, 240), (255, 255, 255)], 2)
        im.alpha_composite(sp, (int(im.width / 2 - sp.width / 2), int(im.height * 0.86 - sp.height / 2)))
        im.save(OUT + dst)

# ---------------------------------------------------------------- the biomes' features (PitBiomes, round 532)
OUTLINE = (22, 28, 34, 255)

def _feature(kind, rnd):
    S = 200
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    if kind == 'CoralHead':
        cols = [(250, 110, 120), (255, 170, 70), (170, 110, 230), (90, 210, 190), (250, 220, 90)]
        c = rnd.choice(cols); dark = tuple(int(v * 0.65) for v in c)
        for k in range(rnd.randint(5, 8)):
            x, y = rnd.randint(50, 150), rnd.randint(60, 160); r = rnd.randint(22, 40)
            d.ellipse([x - r, y - r, x + r, y + r], fill=c + (255,), outline=OUTLINE, width=4)
            for j in range(6):
                a = rnd.uniform(0, 6.28); rr = rnd.uniform(0, r * 0.7)
                d.ellipse([x + math.cos(a) * rr - 4, y + math.sin(a) * rr - 4, x + math.cos(a) * rr + 4, y + math.sin(a) * rr + 4], fill=dark + (255,))
        for k in range(rnd.randint(2, 4)):            # branching fingers
            x = rnd.randint(60, 140); y = rnd.randint(40, 90)
            d.line([(x, y + 50), (x, y), (x - 14, y - 22)], fill=OUTLINE, width=12); d.line([(x, y + 50), (x, y), (x - 14, y - 22)], fill=c + (255,), width=7)
            d.line([(x, y + 10), (x + 16, y - 14)], fill=OUTLINE, width=12); d.line([(x, y + 10), (x + 16, y - 14)], fill=c + (255,), width=7)
    elif kind == 'KelpTrunk':
        for k in range(3):
            x = 100 + rnd.randint(-30, 30)
            pts = [(x + math.sin(t * 0.6 + k) * 10, 195 - t * 18) for t in range(11)]
            d.line(pts, fill=OUTLINE, width=24, joint='curve'); d.line(pts, fill=(150, 110, 40, 255), width=18, joint='curve')
            for t in range(2, 11, 2):
                px, py = pts[t]; sg = 1 if t % 4 else -1
                d.polygon([(px, py), (px + sg * 44, py - 20), (px + sg * 36, py + 4)], fill=(196, 150, 60, 255), outline=OUTLINE)
                d.ellipse([px - 6, py - 6, px + 6, py + 6], fill=(230, 196, 90, 255), outline=OUTLINE)
    elif kind == 'IcePillar':
        w = rnd.randint(36, 56)
        d.polygon([(100 - w, 195), (100 - w * 0.7, 10), (100 + w * 0.7, 10), (100 + w, 195)], fill=(200, 230, 250, 220), outline=(90, 140, 180, 255))
        for k in range(5):
            x = 100 + rnd.randint(-w // 2, w // 2)
            d.line([(x, 20), (x + rnd.randint(-10, 10), 180)], fill=(245, 252, 255, 200), width=3)
    elif kind == 'Column':
        h = rnd.randint(110, 180); top = 195 - h
        d.rectangle([70, top + 16, 130, 190], fill=(214, 204, 180, 255), outline=OUTLINE, width=4)
        d.rectangle([60, top, 140, top + 18], fill=(196, 186, 162, 255), outline=OUTLINE, width=4)
        d.rectangle([56, 180, 144, 196], fill=(196, 186, 162, 255), outline=OUTLINE, width=4)
        for x in (84, 100, 116): d.line([(x, top + 20), (x, 178)], fill=(170, 160, 136, 255), width=3)
        if rnd.random() < 0.5:                         # broken: a jagged top
            d.polygon([(66, top + 30), (80, top), (96, top + 24), (112, top - 4), (134, top + 28), (134, top - 10), (66, top - 10)], fill=(0, 0, 0, 0))
        for k in range(4):
            x, y = rnd.randint(70, 130), rnd.randint(top + 20, 180)
            d.ellipse([x - 8, y - 5, x + 8, y + 5], fill=(80, 130, 70, 255))
    elif kind == 'Rib':
        sg = rnd.choice((-1, 1))
        pts = [(100 + sg * (60 * math.sin(t * 0.3) - 30), 192 - t * 17) for t in range(11)]
        d.line(pts, fill=OUTLINE, width=26, joint='curve'); d.line(pts, fill=(238, 230, 210, 255), width=18, joint='curve')
        d.line(pts, fill=(255, 252, 244, 255), width=5, joint='curve')
    elif kind == 'Brinicle':
        for k in range(rnd.randint(2, 4)):
            x = rnd.randint(60, 140); w = rnd.randint(10, 22); h = rnd.randint(110, 185)
            d.polygon([(x - w, 0), (x + w, 0), (x, h)], fill=(236, 246, 250, 230), outline=(120, 160, 180, 255))
            d.line([(x - 3, 4), (x, h - 10)], fill=(255, 255, 255, 255), width=2)
        d.ellipse([40, 170, 160, 198], fill=(250, 250, 248, 200))
    elif kind == 'AmberStone':
        d.polygon([(30, 190), (40, 90), (90, 40), (150, 60), (172, 130), (160, 192)], fill=(196, 128, 46, 255), outline=OUTLINE)
        d.polygon([(60, 170), (66, 100), (100, 70), (140, 90), (150, 150), (130, 180)], fill=(236, 172, 70, 220))
        # a trapped spiral shell or a little armoured fish
        if rnd.random() < 0.5:
            for k in range(30):
                a = k * 0.45; r = 3 + k * 1.1
                d.ellipse([104 + math.cos(a) * r - 3, 126 + math.sin(a) * r - 3, 104 + math.cos(a) * r + 3, 126 + math.sin(a) * r + 3], fill=(120, 70, 30, 255))
        else:
            d.polygon([(76, 130), (100, 112), (130, 118), (150, 130), (130, 142), (100, 146)], fill=(120, 70, 30, 255))
            d.polygon([(150, 130), (166, 118), (166, 142)], fill=(120, 70, 30, 255))
    elif kind == 'AuroraCrystal':
        glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); ImageDraw.Draw(glow).ellipse([30, 50, 170, 200], fill=(90, 255, 170, 110))
        im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(20))); d = ImageDraw.Draw(im)
        for k in range(rnd.randint(3, 5)):
            x = rnd.randint(60, 140); h = rnd.randint(70, 150); w = rnd.randint(10, 18); lean = rnd.randint(-25, 25)
            d.polygon([(x - w, 192), (x + lean - w * 0.5, 192 - h + 14), (x + lean, 192 - h), (x + lean + w * 0.5, 192 - h + 14), (x + w, 192)], fill=(120, 250, 190, 235), outline=(30, 110, 80, 255))
            d.line([(x, 188), (x + lean, 196 - h)], fill=(220, 255, 240, 255), width=2)
    elif kind == 'GlassShard':
        for k in range(rnd.randint(3, 5)):
            x = rnd.randint(50, 150); h = rnd.randint(60, 150); w = rnd.randint(14, 28); lean = rnd.randint(-30, 30)
            d.polygon([(x - w, 194), (x + lean, 194 - h), (x + w, 194)], fill=(26, 20, 30, 255), outline=(255, 120, 40, 255))
            d.line([(x - 4, 190), (x + lean - 2, 200 - h)], fill=(120, 90, 140, 255), width=3)
        d.line([(30, 194), (170, 194)], fill=(255, 150, 50, 255), width=4)
    elif kind == 'SulphurChimney':
        h = rnd.randint(90, 160)
        d.polygon([(64, 196), (82, 196 - h), (118, 196 - h), (136, 196)], fill=(220, 196, 70, 255), outline=OUTLINE)
        for k in range(6):
            y = rnd.randint(196 - h + 10, 186)
            d.line([(70, y), (130, y + rnd.randint(-6, 6))], fill=(170, 140, 40, 255), width=4)
        d.ellipse([80, 186 - h, 120, 206 - h], fill=(60, 50, 20, 255), outline=OUTLINE, width=3)
        steam = Image.new('RGBA', (S, S), (0, 0, 0, 0)); sd = ImageDraw.Draw(steam)
        for k in range(4): sd.ellipse([84 + k * 6, 150 - h - k * 26, 124 + k * 6, 186 - h - k * 26], fill=(250, 246, 210, 130))
        im.alpha_composite(steam.filter(ImageFilter.GaussianBlur(4)))
    elif kind == 'TarBones':
        d.ellipse([20, 120, 180, 196], fill=(18, 16, 16, 255), outline=(60, 56, 50, 255), width=3)
        d.ellipse([50, 132, 90, 146], fill=(70, 66, 60, 140))
        for k in range(rnd.randint(2, 3)):
            x = rnd.randint(50, 150); a = rnd.uniform(-0.8, 0.8)
            x2, y2 = x + math.sin(a) * 70, 150 - math.cos(a) * 90
            d.line([(x, 160), (x2, y2)], fill=OUTLINE, width=16); d.line([(x, 160), (x2, y2)], fill=(226, 214, 190, 255), width=10)
            d.ellipse([x2 - 10, y2 - 10, x2 + 10, y2 + 10], fill=(226, 214, 190, 255), outline=OUTLINE, width=3)
    elif kind == 'Wreck':
        # broken planks of a hull, weedy, with nails
        for k in range(rnd.randint(3, 4)):
            cx, cy = rnd.randint(60, 140), rnd.randint(60, 140)
            ang = rnd.uniform(-0.9, 0.9) + (0 if k % 2 else 1.57)
            L, Wd = rnd.randint(110, 160), rnd.randint(22, 30)
            ca, sa = math.cos(ang), math.sin(ang)
            pts = []
            for (u, v) in ((-L / 2, -Wd / 2), (L / 2 - rnd.randint(0, 20), -Wd / 2), (L / 2, Wd / 2 - rnd.randint(0, 8)), (-L / 2 + rnd.randint(0, 18), Wd / 2)):
                pts.append((cx + u * ca - v * sa, cy + u * sa + v * ca))
            base = rnd.choice([(120, 88, 58), (104, 76, 50), (132, 98, 66)])
            d.polygon(pts, fill=base + (255,), outline=OUTLINE, width=4)
            for j in (-0.25, 0.25):
                d.line([(cx - L / 2 * 0.9 * ca - j * Wd * sa, cy - L / 2 * 0.9 * sa + j * Wd * ca), (cx + L / 2 * 0.8 * ca - j * Wd * sa, cy + L / 2 * 0.8 * sa + j * Wd * ca)], fill=tuple(int(v * 0.7) for v in base) + (255,), width=3)
            for j in (-0.35, 0.35):
                x, y = cx + j * L * ca, cy + j * L * sa
                d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(60, 60, 64, 255))
            for j in range(3):
                x, y = cx + rnd.uniform(-0.4, 0.4) * L * ca, cy + rnd.uniform(-0.4, 0.4) * L * sa
                d.ellipse([x - 6, y - 4, x + 6, y + 4], fill=(70, 120, 70, 200))
    elif kind == 'Siphon':
        # a living chain hung down from above: beads of violet light on a thread
        for k in range(rnd.randint(2, 3)):
            x0 = rnd.randint(60, 140); sway = rnd.uniform(8, 22); ph = rnd.uniform(0, 6)
            pts = [(x0 + sway * math.sin(ph + y / 30.0), y) for y in range(10, 196, 6)]
            d.line(pts, fill=(120, 100, 200, 200), width=3)
            for j in range(0, len(pts), 3):
                x, y = pts[j]; r = rnd.randint(5, 9)
                d.ellipse([x - r, y - r, x + r, y + r], fill=(176, 150, 255, 230), outline=OUTLINE, width=2)
                d.ellipse([x - r * 0.4, y - r * 0.5, x + r * 0.1, y], fill=(240, 230, 255, 220))
    elif kind == 'GlassSponge':
        # a tall vase of lattice, pale and see-through
        for k in range(rnd.randint(1, 2)):
            cx = 100 + (k * 50 - 25 if k else rnd.randint(-15, 15)); top = rnd.randint(18, 50); w = rnd.randint(28, 40)
            body = [(cx - w * 0.6, 190), (cx - w, 120), (cx - w * 0.8, top), (cx + w * 0.8, top), (cx + w, 120), (cx + w * 0.6, 190)]
            d.polygon(body, fill=(226, 236, 228, 170), outline=OUTLINE, width=4)
            for y in range(top + 12, 188, 14):
                d.line([(cx - w * 0.85, y), (cx + w * 0.85, y)], fill=(170, 190, 180, 200), width=2)
            for x in range(int(cx - w * 0.8), int(cx + w * 0.8), 12):
                d.line([(x, top + 4), (x + (x - cx) * 0.1, 186)], fill=(170, 190, 180, 200), width=2)
            d.ellipse([cx - w * 0.8, top - 8, cx + w * 0.8, top + 8], fill=(60, 70, 66, 255), outline=OUTLINE, width=4)
    elif kind == 'Tentacle':
        # a huge tentacle curling up out of the floor, suckers on its inside
        x0 = rnd.randint(70, 130); turn = rnd.choice((-1, 1))
        pts = []
        for i in range(40):
            t = i / 39.0
            a = -math.pi / 2 + turn * t * 3.6
            r = 70 * (1 - t) + 14
            pts.append((x0 + turn * 40 * t + math.cos(a) * r * t * 0.9, 186 - 150 * t + math.sin(a) * r * t * 0.3, 26 * (1 - t) + 5))
        for x, y, r in pts:
            d.ellipse([x - r - 4, y - r - 4, x + r + 4, y + r + 4], fill=OUTLINE)
        for x, y, r in pts:
            d.ellipse([x - r, y - r, x + r, y + r], fill=(150, 70, 90, 255))
        for i, (x, y, r) in enumerate(pts):
            if i % 3 == 0 and r > 9:
                d.ellipse([x - r * 0.35, y + r * 0.1, x + r * 0.35, y + r * 0.6], fill=(236, 190, 190, 255), outline=(90, 40, 50, 255), width=2)
    elif kind == 'Clam':
        # a giant clam, half open, a pearl inside
        cx, cy, w = 100, 120, rnd.randint(70, 84)
        d.ellipse([cx - w, cy - 40, cx + w, cy + 60], fill=(214, 206, 190, 255), outline=OUTLINE, width=5)
        for k in range(-3, 4):
            d.line([(cx + k * w / 4.0, cy + 56), (cx + k * w / 3.2, cy - 32)], fill=(170, 160, 140, 255), width=4)
        d.ellipse([cx - w * 0.8, cy - 18, cx + w * 0.8, cy + 22], fill=(90, 170, 170, 255), outline=OUTLINE, width=4)
        for k in range(10):
            x = cx - w * 0.7 + k * w * 0.155
            d.polygon([(x, cy - 10), (x + 6, cy + 6), (x + 12, cy - 10)], fill=(214, 206, 190, 255))
        if rnd.random() < 0.7:
            d.ellipse([cx - 11, cy - 6, cx + 11, cy + 16], fill=(248, 244, 236, 255), outline=OUTLINE, width=3)
            d.ellipse([cx - 6, cy - 2, cx, cy + 4], fill=(255, 255, 255, 255))
    elif kind == 'Prism':
        # clear crystals that split the light into colours
        cols = [(255, 120, 120), (255, 210, 110), (140, 240, 150), (120, 200, 255), (200, 140, 255)]
        for k in range(rnd.randint(3, 5)):
            x = rnd.randint(50, 150); h = rnd.randint(70, 160); w = rnd.randint(14, 22); lean = rnd.uniform(-0.35, 0.35)
            tip = (x + lean * h, 190 - h)
            body = [(x - w, 190), (x - w + lean * h * 0.8, 190 - h * 0.8), tip, (x + w + lean * h * 0.8, 190 - h * 0.8), (x + w, 190)]
            d.polygon(body, fill=(236, 246, 255, 200), outline=OUTLINE, width=4)
            c = cols[k % len(cols)]
            d.polygon([(x - w * 0.3, 186), (x - w * 0.3 + lean * h * 0.7, 190 - h * 0.75), (x + w * 0.4 + lean * h * 0.7, 190 - h * 0.75), (x + w * 0.4, 186)], fill=c + (150,))
    elif kind == 'Fossil':
        # a slab of stone with a coiled shell and a fish's skeleton in it
        d.polygon([(20, 150), (40, 70), (110, 50), (178, 80), (184, 160), (120, 186), (50, 182)], fill=(176, 150, 112, 255), outline=OUTLINE, width=5)
        cx, cy = rnd.randint(70, 90), rnd.randint(100, 120)
        pts = [(cx + 3 * th * math.cos(th), cy + 3 * th * math.sin(th)) for th in [i * 0.2 for i in range(60)]]
        d.line(pts, fill=(96, 74, 50, 255), width=4)
        x0, y0 = cx + 40, cy + rnd.randint(-30, 10)
        d.line([(x0, y0), (x0 + 60, y0 + 10)], fill=(240, 230, 210, 255), width=4)
        for k in range(7):
            x = x0 + 8 + k * 7
            d.line([(x, y0 - 10 + k * 0.5), (x + 2, y0 + 20 + k * 0.5)], fill=(240, 230, 210, 255), width=3)
        d.ellipse([x0 - 10, y0 - 8, x0 + 4, y0 + 8], outline=(240, 230, 210, 255), width=3)
    elif kind == 'Starstone':
        # a stone that fell from the sky a long time ago, still faintly lit
        glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
        g.ellipse([30, 50, 170, 190], fill=(255, 230, 150, 120))
        im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(14)))
        d = ImageDraw.Draw(im)
        pts = [(100 + math.cos(a) * rnd.randint(44, 62), 128 + math.sin(a) * rnd.randint(36, 50)) for a in [i * 0.7 for i in range(9)]]
        d.polygon(pts, fill=(60, 54, 70, 255), outline=OUTLINE, width=5)
        for k in range(rnd.randint(5, 8)):
            x, y = rnd.randint(70, 130), rnd.randint(100, 156)
            d.line([(x, y), (x + rnd.randint(-14, 14), y + rnd.randint(-12, 12))], fill=(255, 220, 120, 255), width=3)
        for k in range(rnd.randint(3, 5)):
            x, y = rnd.randint(72, 128), rnd.randint(104, 150)
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(255, 250, 200, 255))
    elif kind == 'Tooth':
        # a tooth bigger than a person, standing out of the floor
        x = rnd.randint(80, 120); h = rnd.randint(130, 170); w = rnd.randint(30, 40); lean = rnd.uniform(-0.25, 0.25)
        body = [(x - w, 192), (x - w * 0.8 + lean * h * 0.5, 192 - h * 0.5), (x + lean * h, 192 - h), (x + w * 0.7 + lean * h * 0.5, 192 - h * 0.5), (x + w, 192)]
        d.polygon(body, fill=(236, 226, 200, 255), outline=OUTLINE, width=5)
        d.polygon([(x - w * 0.5, 190), (x - w * 0.4 + lean * h * 0.5, 192 - h * 0.45), (x - w * 0.1 + lean * h * 0.8, 192 - h * 0.8), (x - w * 0.1, 190)], fill=(255, 250, 236, 255))
        d.line([(x - w * 0.6, 182), (x + w * 0.6, 186)], fill=(150, 130, 100, 255), width=4)
    elif kind == 'Bookshelf':
        # a toppled shelf of drowned books, and a few loose ones
        x0, y0 = rnd.randint(20, 40), rnd.randint(60, 90)
        w, h = rnd.randint(130, 150), rnd.randint(60, 70)
        d.rectangle([x0, y0, x0 + w, y0 + h], fill=(96, 66, 42, 255), outline=OUTLINE, width=5)
        d.line([(x0, y0 + h // 2), (x0 + w, y0 + h // 2)], fill=(70, 46, 28, 255), width=5)
        for row in (0, 1):
            x = x0 + 6
            while x < x0 + w - 10:
                bw = rnd.randint(7, 13)
                c = rnd.choice([(150, 50, 40), (50, 80, 120), (70, 110, 60), (170, 140, 70), (90, 60, 100), (120, 110, 100)])
                d.rectangle([x, y0 + 5 + row * (h // 2), x + bw, y0 + h // 2 - 3 + row * (h // 2)], fill=c + (255,), outline=OUTLINE, width=2)
                x += bw + 1
        for k in range(rnd.randint(2, 4)):
            bx, by = rnd.randint(30, 160), rnd.randint(140, 180)
            c = rnd.choice([(150, 50, 40), (50, 80, 120), (170, 140, 70)])
            d.polygon([(bx, by), (bx + 22, by - 6), (bx + 26, by + 10), (bx + 4, by + 16)], fill=c + (255,), outline=OUTLINE)
            d.line([(bx + 2, by + 4), (bx + 22, by - 1)], fill=(236, 226, 200, 255), width=3)
    elif kind == 'DivingBell':
        # an old brass diving bell on its side in the silt, portholes dark, a length of chain
        cx, cy = rnd.randint(90, 110), rnd.randint(95, 110)
        brass = rnd.choice([(176, 136, 62), (160, 120, 56), (140, 120, 70)])
        d.pieslice([cx - 62, cy - 70, cx + 62, cy + 54], 180, 360, fill=brass + (255,), outline=OUTLINE, width=5)
        d.rectangle([cx - 62, cy - 8, cx + 62, cy + 40], fill=brass + (255,), outline=OUTLINE, width=5)
        d.rectangle([cx - 68, cy + 34, cx + 68, cy + 46], fill=tuple(int(v * 0.75) for v in brass) + (255,), outline=OUTLINE, width=4)
        for px in (-30, 0, 30):
            d.ellipse([cx + px - 12, cy - 22, cx + px + 12, cy + 2], fill=(30, 40, 50, 255), outline=OUTLINE, width=4)
            d.ellipse([cx + px - 6, cy - 18, cx + px, cy - 12], fill=(120, 150, 170, 255))
        for k in range(10):
            a = 3.4 + k * 0.28
            d.ellipse([cx + math.cos(a) * 54 - 3, cy - 8 + math.sin(a) * 54 - 3, cx + math.cos(a) * 54 + 3, cy - 8 + math.sin(a) * 54 + 3], fill=(90, 70, 40, 255))
        for k in range(rnd.randint(4, 7)):
            d.ellipse([cx - 4 + k * 10, cy - 80 - k * 12, cx + 8 + k * 10, cy - 70 - k * 12], outline=(110, 100, 90, 255), width=4)
        d.line([(cx - 60, cy + 10), (cx - 40, cy + 30)], fill=(90, 150, 90, 255), width=4)
    elif kind == 'GlassFlower':
        # tall flowers of glass, each with a light in its cup
        for k in range(rnd.randint(3, 5)):
            x = rnd.randint(40, 160); top = rnd.randint(30, 90)
            d.line([(x, 192), (x + rnd.randint(-14, 14), top + 20)], fill=(160, 230, 220, 200), width=6)
            c = rnd.choice([(255, 170, 220), (180, 220, 255), (255, 230, 150), (200, 170, 255)])
            for j in range(5):
                a = j * 1.256 + rnd.uniform(0, 0.3)
                px, py = x + math.cos(a) * 20, top + math.sin(a) * 20
                d.polygon([(x, top), (px + math.cos(a + 0.6) * 10, py + math.sin(a + 0.6) * 10), (px, py), (px + math.cos(a - 0.6) * 10, py + math.sin(a - 0.6) * 10)], fill=c + (170,), outline=OUTLINE)
            d.ellipse([x - 7, top - 7, x + 7, top + 7], fill=(255, 255, 240, 255), outline=OUTLINE, width=2)
    elif kind == 'Statue':
        # a statue of a diver in an old suit, round helmet and porthole, worn and weedy
        x = rnd.randint(85, 115); stone = rnd.choice([(170, 168, 160), (150, 150, 146), (186, 180, 168)])
        dark = tuple(int(v * 0.7) for v in stone)
        d.rectangle([x - 40, 170, x + 40, 192], fill=dark + (255,), outline=OUTLINE, width=4)
        d.rounded_rectangle([x - 30, 90, x + 30, 172], 12, fill=stone + (255,), outline=OUTLINE, width=5)
        for ax in (x - 46, x + 28):
            d.rounded_rectangle([ax, 96, ax + 18, 150], 6, fill=stone + (255,), outline=OUTLINE, width=4)
        d.ellipse([x - 32, 36, x + 32, 100], fill=stone + (255,), outline=OUTLINE, width=5)
        d.ellipse([x - 16, 52, x + 16, 84], fill=dark + (255,), outline=OUTLINE, width=4)
        d.line([(x - 26, 120), (x + 26, 120)], fill=dark + (255,), width=4)
        for k in range(rnd.randint(2, 4)):
            wx = x + rnd.randint(-28, 28)
            d.line([(wx, 172), (wx + rnd.randint(-8, 8), 140)], fill=(80, 130, 70, 255), width=4)
    elif kind == 'EggTree':
        # a pale leafless tree, its branches hung with eggs in skins of jelly, some with something dark curled inside
        x = rnd.randint(88, 112); bark = rnd.choice([(214, 206, 192), (200, 196, 186), (222, 210, 200)])
        d.polygon([(x - 14, 194), (x - 8, 100), (x + 8, 100), (x + 14, 194)], fill=bark + (255,), outline=OUTLINE)
        tips = []
        for k in range(rnd.randint(4, 6)):
            a = -2.6 + k * (2.2 / 5) + rnd.uniform(-0.15, 0.15); L = rnd.randint(46, 76)
            bx, by = x + math.cos(a) * L, 104 + math.sin(a) * L
            d.line([(x, 106), (bx, by)], fill=OUTLINE, width=11); d.line([(x, 106), (bx, by)], fill=bark + (255,), width=7)
            tips.append((bx, by)); tips.append(((x + bx) / 2, (106 + by) / 2))
        for (bx, by) in tips:
            r = rnd.randint(7, 15); ey = by + r + 6
            d.line([(bx, by), (bx, ey - r)], fill=(190, 200, 190, 220), width=2)
            jelly = rnd.choice([(230, 240, 210), (240, 220, 200), (210, 236, 236)])
            d.ellipse([bx - r, ey - r, bx + r, ey + r * 1.15], fill=jelly + (200,), outline=OUTLINE, width=3)
            if rnd.random() < 0.6:
                d.arc([bx - r * 0.5, ey - r * 0.4, bx + r * 0.5, ey + r * 0.6], 30, 300, fill=(60, 50, 60, 255), width=3)
                d.ellipse([bx + r * 0.1, ey - r * 0.3, bx + r * 0.35, ey - r * 0.05], fill=(20, 20, 20, 255))
        for k in range(rnd.randint(2, 4)):              # a fallen egg or two in the silt
            fx = rnd.randint(30, 170); r = rnd.randint(5, 9)
            d.ellipse([fx - r, 182 - r, fx + r, 182 + r], fill=(236, 236, 214, 200), outline=OUTLINE, width=2)
    elif kind == 'Keel':
        # the bottom of a boat floating on the upside-down sea, seen from below: planked hull, keel, oars dipping
        cx, cy = rnd.randint(92, 108), rnd.randint(92, 108); L = rnd.randint(70, 86); W = rnd.randint(26, 34)
        wood = rnd.choice([(120, 84, 52), (98, 72, 50), (136, 96, 60), (70, 90, 110)])
        dark = tuple(int(v * 0.7) for v in wood)
        if rnd.random() < 0.7:
            for s_ in (-1, 1):
                ox = cx + rnd.randint(-10, 10)
                d.line([(ox, cy + s_ * W * 0.6), (ox + rnd.randint(-14, 14), cy + s_ * (W + 40))], fill=OUTLINE, width=8)
                d.line([(ox, cy + s_ * W * 0.6), (ox + rnd.randint(-14, 14), cy + s_ * (W + 40))], fill=(200, 170, 120, 255), width=4)
        hull = [(cx - L, cy)] + [(cx - L + t * 2 * L / 12.0, cy - W * math.sin(math.pi * t / 12.0) ** 0.6) for t in range(1, 12)] + [(cx + L, cy)] \
             + [(cx + L - t * 2 * L / 12.0, cy + W * math.sin(math.pi * t / 12.0) ** 0.6) for t in range(1, 12)]
        d.polygon(hull, fill=wood + (255,), outline=OUTLINE)
        for k in (-2, -1, 1, 2):
            pts = [(cx - L + t * 2 * L / 12.0, cy + k * W * 0.3 * math.sin(math.pi * t / 12.0) ** 0.6) for t in range(0, 13)]
            d.line(pts, fill=dark + (255,), width=2)
        d.line([(cx - L + 4, cy), (cx + L - 4, cy)], fill=OUTLINE, width=7); d.line([(cx - L + 6, cy), (cx + L - 6, cy)], fill=dark + (255,), width=4)
        for k in range(rnd.randint(4, 9)):          # barnacles and weed on the bottom
            bx = cx + rnd.randint(-L + 16, L - 16); by = cy + rnd.randint(-W + 10, W - 10)
            d.ellipse([bx - 3, by - 3, bx + 3, by + 3], fill=(220, 220, 200, 255), outline=OUTLINE)
        d.line([(cx + L - 20, cy + 4), (cx + L - 8, cy + 30)], fill=(80, 140, 80, 255), width=3)
    elif kind == 'Lash':
        # eyelashes as tall as a diver, black and glossy, curving up out of the floor in a fan
        base = rnd.randint(88, 112); n = rnd.randint(5, 8)
        for k in range(n):
            a0 = -2.4 + k * (1.7 / max(1, n - 1)) + rnd.uniform(-0.08, 0.08)
            L = rnd.randint(70, 104); pts = []
            for t in range(9):
                f = t / 8.0; a = a0 + f * 0.7
                pts.append((base + (k - n / 2.0) * 6 + math.cos(a) * L * f, 186 + math.sin(a) * L * f))
            d.line(pts, fill=OUTLINE, width=11); d.line(pts, fill=(26, 22, 28, 255), width=7)
            d.line(pts[2:7], fill=(110, 100, 120, 255), width=2)
        d.ellipse([base - 40, 180, base + 40, 196], fill=(120, 70, 60, 200), outline=OUTLINE, width=3)
    elif kind == 'Stove':
        # an old black iron kitchen range, big as a cart, with a fire still glowing in its box and a copper pot on top
        x0, y0 = rnd.randint(34, 46), rnd.randint(70, 84); w, h = 120, 96
        iron = rnd.choice([(46, 44, 48), (58, 52, 50), (40, 46, 52)])
        d.rectangle([x0, y0, x0 + w, y0 + h], fill=iron + (255,), outline=OUTLINE, width=5)
        d.rectangle([x0 - 6, y0 - 10, x0 + w + 6, y0 + 4], fill=tuple(v + 20 for v in iron) + (255,), outline=OUTLINE, width=4)   # the top
        fx = x0 + 14
        d.rectangle([fx, y0 + 30, fx + 44, y0 + 70], fill=(24, 20, 20, 255), outline=OUTLINE, width=4)           # fire box
        for k in range(5):
            cx = fx + 8 + k * 7; d.polygon([(cx - 5, y0 + 66), (cx, y0 + 40 + rnd.randint(0, 10)), (cx + 5, y0 + 66)], fill=(255, 140 + rnd.randint(0, 60), 40, 255))
        d.rectangle([fx + 56, y0 + 30, fx + 96, y0 + 70], fill=tuple(v + 10 for v in iron) + (255,), outline=OUTLINE, width=4)    # oven door
        d.ellipse([fx + 70, y0 + 44, fx + 82, y0 + 56], fill=(190, 170, 110, 255), outline=OUTLINE, width=2)
        px = x0 + rnd.randint(50, 80)
        copper = (196, 110, 60)
        d.rounded_rectangle([px, y0 - 44, px + 44, y0 - 8], 8, fill=copper + (255,), outline=OUTLINE, width=4)    # the pot
        d.line([(px + 44, y0 - 34), (px + 66, y0 - 38)], fill=OUTLINE, width=7); d.line([(px + 44, y0 - 34), (px + 64, y0 - 38)], fill=copper + (255,), width=3)
        for k in range(3):
            sx = px + 10 + k * 12; d.arc([sx - 6, y0 - 70, sx + 6, y0 - 48], 90, 270, fill=(230, 236, 240, 180), width=3)   # steam
    elif kind == 'RecipeShelf':
        # round 607: a tall kitchen dresser, its paint peeling green, three shelves of jars, and old recipe cards
        # tucked between them, curling in the water
        x0, y0 = rnd.randint(50, 66), rnd.randint(24, 36); w, h = rnd.randint(86, 100), 160
        paint = rnd.choice([(88, 128, 104), (120, 140, 120), (96, 112, 136)])
        d.rectangle([x0, y0, x0 + w, y0 + h], fill=paint + (255,), outline=OUTLINE, width=5)
        d.rectangle([x0 - 8, y0 - 10, x0 + w + 8, y0 + 2], fill=tuple(max(0, v - 24) for v in paint) + (255,), outline=OUTLINE, width=4)
        for k in range(3):
            sy = y0 + 46 + k * 44
            d.rectangle([x0 + 4, sy, x0 + w - 4, sy + 6], fill=(110, 80, 50, 255), outline=OUTLINE, width=2)    # a shelf
            x = x0 + 10
            while x < x0 + w - 22:
                jw = rnd.randint(14, 20); jh = rnd.randint(18, 32)
                c = rnd.choice([(200, 120, 60), (150, 60, 50), (220, 190, 90), (90, 120, 60), (160, 90, 140)])
                d.rounded_rectangle([x, sy - jh, x + jw, sy], 4, fill=(210, 230, 236, 150), outline=OUTLINE, width=2)
                d.rectangle([x + 3, sy - jh + 8, x + jw - 3, sy - 3], fill=c + (220,))
                d.rectangle([x + 1, sy - jh - 4, x + jw - 1, sy - jh + 2], fill=(170, 150, 110, 255), outline=OUTLINE, width=1)
                x += jw + rnd.randint(3, 8)
            if rnd.random() < 0.8:                                                                    # a card, curling
                cx = x0 + rnd.randint(18, w - 34); cy = sy - rnd.randint(30, 40)
                d.polygon([(cx, cy), (cx + 26, cy - 4), (cx + 28, cy + 16), (cx + 3, cy + 20)], fill=(240, 228, 196, 255), outline=(120, 90, 60, 255))
                d.line([(cx + 5, cy + 5), (cx + 22, cy + 2)], fill=(130, 80, 50, 255), width=2)
                d.line([(cx + 6, cy + 11), (cx + 20, cy + 9)], fill=(130, 80, 50, 255), width=1)
    elif kind == 'PaleCook':
        # round 608: a tall pale figure seen from behind, in a long apron and a tall white hat, stirring with a ladle;
        # a little too tall, its arms a little too long, the edges going faint into the water
        cx = rnd.randint(94, 106); top = rnd.randint(16, 26); pale = (226, 232, 236)
        fig = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(fig)
        g.rounded_rectangle([cx - 14, top, cx + 14, top + 34], 10, fill=(250, 250, 252, 255), outline=OUTLINE, width=4)   # the hat
        g.ellipse([cx - 16, top + 28, cx + 16, top + 58], fill=pale + (255,), outline=OUTLINE, width=4)                     # the back of the head
        g.polygon([(cx - 26, top + 60), (cx + 26, top + 60), (cx + 34, 196), (cx - 34, 196)], fill=(196, 204, 214, 255), outline=OUTLINE)   # the coat
        g.polygon([(cx - 22, top + 74), (cx + 22, top + 74), (cx + 28, 196), (cx - 28, 196)], fill=(244, 244, 240, 255), outline=OUTLINE)   # the apron, from behind: its strings
        g.line([(cx - 20, top + 96), (cx + 20, top + 96)], fill=(180, 180, 176, 255), width=4)
        g.line([(cx, top + 96), (cx - 8, top + 118)], fill=(180, 180, 176, 255), width=3); g.line([(cx, top + 96), (cx + 9, top + 116)], fill=(180, 180, 176, 255), width=3)
        side = rnd.choice([-1, 1])
        arm = [(cx + side * 24, top + 64), (cx + side * 46, top + 110), (cx + side * 52, top + 156)]                      # a long arm, down to the pot
        g.line(arm, fill=OUTLINE, width=13); g.line(arm, fill=(196, 204, 214, 255), width=8)
        g.line([(cx + side * 52, top + 150), (cx + side * 60, top + 186)], fill=(150, 150, 160, 255), width=4)            # the ladle
        g.ellipse([cx + side * 60 - 8, top + 180, cx + side * 60 + 8, top + 192], fill=(150, 150, 160, 255), outline=OUTLINE, width=2)
        a = fig.split()[3].point(lambda v: int(v * 0.82))
        fig.putalpha(a)
        fade = Image.new('L', (S, S), 255); fd = ImageDraw.Draw(fade)
        for k in range(30): fd.line([(0, 196 - k), (S, 196 - k)], fill=int(255 * k / 30.0))                                 # going faint at the feet
        fig.putalpha(Image.composite(fig.split()[3], Image.new('L', (S, S), 0), fade))
        im.alpha_composite(fig)
    elif kind == 'SaltPillar':
        # round 610: a pillar of rose and white rock salt, lit from inside, faceted; some worn into the shape of a person
        # looking back over their shoulder
        cx = rnd.randint(90, 110); w = rnd.randint(28, 36); top = rnd.randint(14, 30)
        rose = rnd.choice([(246, 196, 196), (250, 214, 206), (240, 180, 190)])
        glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
        g.ellipse([cx - w * 2, top + 20, cx + w * 2, 196], fill=(255, 170, 140, 50))
        im.alpha_composite(glow)
        d.polygon([(cx - w, 192), (cx - w + 4, top + 12), (cx, top), (cx + w - 4, top + 12), (cx + w, 192)], fill=rose + (255,), outline=OUTLINE, width=5)
        for k in range(5):                                                                            # facets
            y = top + 24 + k * 32
            d.line([(cx - w + 6, y), (cx + rnd.randint(-8, 8), y + 14), (cx + w - 6, y + 4)], fill=(255, 236, 232, 200), width=2)
        d.line([(cx - w * 0.4, top + 10), (cx - w * 0.5, 188)], fill=(255, 250, 248, 170), width=4)  # the light inside
        if rnd.random() < 0.67:
            # a figure worn into it: a head turned back over a shoulder
            hx = cx + rnd.choice([-1, 1]) * 4; hy = top + 34
            d.ellipse([hx - 12, hy - 14, hx + 12, hy + 12], fill=tuple(min(255, v + 10) for v in rose) + (255,), outline=(190, 130, 130, 255), width=2)
            d.arc([hx - 30, hy + 8, hx + 30, hy + 48], 200, 340, fill=(190, 130, 130, 255), width=3)  # the shoulders
            d.line([(hx + 6, hy - 2), (hx + 11, hy)], fill=(170, 110, 110, 255), width=2)             # the face, turned
        d.ellipse([cx - w - 10, 184, cx + w + 10, 198], fill=(240, 220, 220, 255), outline=OUTLINE, width=3)
    elif kind == 'WellBucket':
        # round 618: an old wooden well bucket hanging on a rope out of the dark, iron-hooped, coins glinting in it
        cx = rnd.randint(86, 114); by = rnd.randint(112, 132); sway = rnd.randint(-10, 10)
        d.line([(cx + sway, 0), (cx, by - 40)], fill=OUTLINE, width=7); d.line([(cx + sway, 0), (cx, by - 40)], fill=(150, 120, 80, 255), width=4)   # the rope
        d.arc([cx - 30, by - 52, cx + 30, by + 4], 200, 340, fill=(60, 60, 64, 255), width=4)          # the handle
        wood = rnd.choice([(130, 92, 56), (112, 80, 50), (146, 104, 62)])
        d.polygon([(cx - 30, by - 24), (cx + 30, by - 24), (cx + 24, by + 34), (cx - 24, by + 34)], fill=wood + (255,), outline=OUTLINE)
        d.line([(cx - 30, by - 24), (cx + 30, by - 24), (cx + 24, by + 34), (cx - 24, by + 34), (cx - 30, by - 24)], fill=OUTLINE, width=4)
        for y in (by - 10, by + 20): d.line([(cx - 28 + (y - by + 24) * 0.1, y), (cx + 28 - (y - by + 24) * 0.1, y)], fill=(70, 70, 76, 255), width=4)   # hoops
        for x in range(-22, 24, 8): d.line([(cx + x, by - 22), (cx + x * 0.8, by + 32)], fill=tuple(max(0, v - 24) for v in wood) + (255,), width=1)
        d.ellipse([cx - 30, by - 30, cx + 30, by - 18], fill=(40, 34, 30, 255), outline=OUTLINE, width=3)   # its mouth
        for k in range(5):
            x = cx + rnd.randint(-20, 20); d.ellipse([x - 4, by - 28, x + 4, by - 22], fill=rnd.choice([(230, 190, 80, 255), (200, 200, 210, 255), (120, 170, 130, 255)]))
        for k in range(rnd.randint(14, 22)):                                                           # coins on the floor under it
            x, y = rnd.randint(30, 170), rnd.randint(176, 196)
            d.ellipse([x - 5, y - 3, x + 5, y + 3], fill=rnd.choice([(220, 180, 70, 255), (150, 110, 60, 255), (110, 160, 130, 255), (190, 190, 200, 255)]), outline=(60, 50, 30, 255))
    elif kind == 'DryTank':
        # round 623: a tank of thick old glass on a stand, and inside it a dry little room: rug, chair, lamp, and a painted
        # town on the back wall; a brass rail in front, a label, and a crack low in the glass
        x0, y0 = rnd.randint(18, 30), rnd.randint(40, 56); w, h = 150, 110
        d.rectangle([x0, y0 + h, x0 + w, y0 + h + 22], fill=(70, 60, 50, 255), outline=OUTLINE, width=4)           # stand
        d.rectangle([x0, y0, x0 + w, y0 + h], fill=(236, 226, 200, 255), outline=OUTLINE, width=5)                 # the dry room
        sky = rnd.choice([(170, 200, 230), (230, 190, 160), (190, 210, 180)])
        d.rectangle([x0 + 6, y0 + 6, x0 + w - 6, y0 + 56], fill=sky + (255,))                                       # the painted back wall
        for k in range(5):
            hx = x0 + 14 + k * 26; hh = rnd.randint(16, 30)
            d.rectangle([hx, y0 + 56 - hh, hx + 18, y0 + 56], fill=(210, 190, 160, 255), outline=(120, 100, 80, 255))
            d.polygon([(hx - 2, y0 + 56 - hh), (hx + 9, y0 + 46 - hh), (hx + 20, y0 + 56 - hh)], fill=(170, 80, 60, 255))
        d.rectangle([x0 + 30, y0 + 90, x0 + 110, y0 + h - 6], fill=(160, 60, 60, 255))                             # rug
        cx = x0 + 50
        d.rectangle([cx, y0 + 64, cx + 20, y0 + 92], fill=(120, 80, 50, 255), outline=OUTLINE, width=2)            # chair
        lx = x0 + 112
        d.line([(lx, y0 + 66), (lx, y0 + 100)], fill=OUTLINE, width=3)
        d.polygon([(lx - 10, y0 + 70), (lx + 10, y0 + 70), (lx + 6, y0 + 58), (lx - 6, y0 + 58)], fill=(250, 220, 140, 255), outline=OUTLINE)   # lamp
        glass = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glass)
        g.rectangle([x0, y0, x0 + w, y0 + h], fill=(180, 230, 230, 60))
        g.line([(x0 + 14, y0 + 8), (x0 + 40, y0 + 34)], fill=(255, 255, 255, 120), width=4)
        im.alpha_composite(glass)
        d.line([(x0 + 100, y0 + h - 4), (x0 + 112, y0 + h - 20), (x0 + 106, y0 + h - 30)], fill=(255, 255, 255, 230), width=2)   # the crack
        d.rectangle([x0 + 8, y0 + h + 4, x0 + 40, y0 + h + 14], fill=(236, 222, 186, 255), outline=(120, 90, 60, 255))           # the label
        d.line([(x0 - 6, y0 + h - 6), (x0 + w + 6, y0 + h - 6)], fill=(200, 160, 70, 255), width=5)                              # brass rail
    elif kind == 'LostShelf':
        # round 630: tall wooden shelves, three boards, crammed with lost things: a boot, an umbrella, spectacles, a hat,
        # a red ball, a little rocking horse, each with a brown paper tag on a string
        x0, y0 = rnd.randint(30, 50), rnd.randint(14, 26); w, h = 120, 168
        wood, dark = (130, 90, 56, 255), (90, 60, 36, 255)
        d.rectangle([x0, y0, x0 + w, y0 + h], fill=(60, 44, 32, 255), outline=OUTLINE, width=5)
        for k in range(4):
            y = y0 + 8 + k * 52
            d.rectangle([x0, y, x0 + w, y + 8], fill=wood, outline=OUTLINE, width=3)
        things = ['boot', 'brolly', 'specs', 'hat', 'ball', 'horse', 'boot', 'ball', 'specs']
        rnd.shuffle(things)
        n = 0
        for k in range(3):
            base = y0 + 60 + k * 52
            x = x0 + 10
            while x < x0 + w - 30 and n < len(things):
                t = things[n]; n += 1
                if t == 'boot':
                    d.polygon([(x, base - 30), (x + 12, base - 30), (x + 12, base - 10), (x + 26, base - 8), (x + 26, base), (x, base)], fill=(70, 50, 40, 255), outline=OUTLINE)
                elif t == 'brolly':
                    d.pieslice([x - 2, base - 34, x + 28, base - 10], 180, 360, fill=(40, 60, 110, 255), outline=OUTLINE)
                    d.line([(x + 13, base - 22), (x + 13, base)], fill=OUTLINE, width=3)
                elif t == 'specs':
                    d.ellipse([x, base - 14, x + 11, base - 3], outline=OUTLINE, width=3)
                    d.ellipse([x + 14, base - 14, x + 25, base - 3], outline=OUTLINE, width=3)
                elif t == 'hat':
                    d.rectangle([x + 4, base - 26, x + 22, base - 6], fill=(40, 40, 46, 255), outline=OUTLINE, width=2)
                    d.rectangle([x - 2, base - 7, x + 28, base], fill=(40, 40, 46, 255), outline=OUTLINE, width=2)
                elif t == 'ball':
                    d.ellipse([x + 2, base - 22, x + 24, base], fill=(200, 60, 50, 255), outline=OUTLINE, width=3)
                elif t == 'horse':
                    d.arc([x - 2, base - 10, x + 28, base + 6], 200, 340, fill=dark, width=4)
                    d.rectangle([x + 4, base - 22, x + 22, base - 12], fill=(220, 200, 170, 255), outline=OUTLINE, width=2)
                    d.rectangle([x + 18, base - 32, x + 26, base - 18], fill=(220, 200, 170, 255), outline=OUTLINE, width=2)
                # the tag on its string
                d.line([(x + 12, base - 4), (x + 16, base + 6)], fill=(230, 220, 190, 255), width=1)
                d.polygon([(x + 12, base + 6), (x + 22, base + 4), (x + 24, base + 14), (x + 14, base + 16)], fill=(200, 170, 120, 255), outline=(110, 80, 50, 255))
                x += 34
        d.rectangle([x0 - 4, y0 + h - 4, x0 + w + 4, y0 + h + 6], fill=dark, outline=OUTLINE, width=3)
    elif kind == 'HotPool':
        # round 640: a round deep pool, green and white tiles round the rim, a brass rail, a plughole, hot water, steam
        cx, cy = 100 + rnd.randint(-5, 5), 102 + rnd.randint(-4, 4); r = 68
        d.ellipse([cx - r - 12, cy - r - 12, cx + r + 12, cy + r + 12], fill=(236, 240, 232, 255), outline=OUTLINE, width=5)
        for k in range(24):                                                                    # the tiled rim
            a = k * math.pi * 2 / 24
            x, y = cx + math.cos(a) * (r + 6), cy + math.sin(a) * (r + 6)
            if k % 2: d.rectangle([x - 5, y - 5, x + 5, y + 5], fill=(90, 160, 130, 255))
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(110, 190, 190, 255), outline=(60, 110, 110, 255), width=4)
        d.ellipse([cx - r + 14, cy - r + 14, cx + r - 14, cy + r - 14], fill=(140, 210, 205, 255))
        d.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=(30, 30, 34, 255), outline=(200, 160, 70, 255), width=2)     # plughole
        d.arc([cx - r - 4, cy - r - 4, cx + r + 4, cy + r + 4], 200, 250, fill=(200, 160, 70, 255), width=5)          # brass rail
        steam = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(steam)
        for k in range(4):                                                                     # steam
            x = cx - 40 + k * 26 + rnd.randint(-6, 6)
            pts = [(x + math.sin(t * 0.5) * 8, cy + 10 - t * 9) for t in range(12)]
            g.line(pts, fill=(255, 255, 255, 120), width=6)
        im.alpha_composite(steam)
    elif kind == 'Furnace':
        # round 645: a riveted iron boiler, pipes going off, a round door glowing orange
        x0, y0 = 40 + rnd.randint(-6, 6), 40 + rnd.randint(-6, 6); w, h = 120, 130
        for k, (px, py) in enumerate(((x0 - 26, y0 + 30), (x0 + w + 4, y0 + 50), (x0 + 30, y0 - 26))):    # pipes
            if k < 2: d.rectangle([px, py, px + 22, py + 14], fill=(110, 90, 70, 255), outline=OUTLINE, width=3)
            else: d.rectangle([px, py, px + 14, py + 30], fill=(110, 90, 70, 255), outline=OUTLINE, width=3)
        d.rounded_rectangle([x0, y0, x0 + w, y0 + h], 24, fill=(70, 72, 78, 255), outline=OUTLINE, width=6)
        for k in range(5):                                                                          # rivets
            for yy in (y0 + 12, y0 + h - 12):
                xx = x0 + 18 + k * 21
                d.ellipse([xx - 3, yy - 3, xx + 3, yy + 3], fill=(130, 132, 140, 255))
        cx, cy = x0 + w // 2, y0 + h // 2 + 6
        d.ellipse([cx - 34, cy - 34, cx + 34, cy + 34], fill=(40, 30, 26, 255), outline=OUTLINE, width=5)
        glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
        g.ellipse([cx - 26, cy - 26, cx + 26, cy + 26], fill=(255, 150, 60, 255))
        g.ellipse([cx - 14, cy - 14, cx + 14, cy + 14], fill=(255, 220, 120, 255))
        im.alpha_composite(glow)
        for k in range(3):                                                                          # the grate
            d.line([(cx - 24, cy - 10 + k * 10), (cx + 24, cy - 10 + k * 10)], fill=(60, 30, 20, 255), width=3)
    elif kind == 'Stage':
        # round 650: a stage of black boards, a red velvet curtain hanging at the back, gold fringe, footlights along the front
        x0, y0 = 22 + rnd.randint(-4, 4), 30 + rnd.randint(-4, 4); w, h = 156, 140
        d.rectangle([x0, y0 + 40, x0 + w, y0 + h], fill=(44, 36, 34, 255), outline=OUTLINE, width=5)                   # the boards
        for k in range(1, 7):
            xx = x0 + k * w // 7
            d.line([(xx, y0 + 44), (xx, y0 + h - 4)], fill=(30, 24, 22, 255), width=2)
        d.rectangle([x0 - 4, y0, x0 + w + 4, y0 + 52], fill=(150, 20, 36, 255), outline=OUTLINE, width=5)             # the curtain
        for k in range(9):                                                                                          # its folds
            xx = x0 + 8 + k * (w - 8) // 9
            d.line([(xx, y0 + 6), (xx + rnd.randint(-2, 2), y0 + 48)], fill=(110, 10, 26, 255), width=4)
        d.rectangle([x0 - 4, y0 + 46, x0 + w + 4, y0 + 56], fill=(220, 176, 60, 255), outline=OUTLINE, width=3)        # gold fringe
        glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
        for k in range(6):                                                                                          # footlights
            xx = x0 + 14 + k * (w - 28) // 5
            g.ellipse([xx - 14, y0 + h - 34, xx + 14, y0 + h - 6], fill=(255, 220, 140, 70))
            g.ellipse([xx - 6, y0 + h - 16, xx + 6, y0 + h - 4], fill=(255, 236, 170, 255))
        im.alpha_composite(glow)
    elif kind == 'Mainspring':
        # round 660: a great brass gear on its side, a coiled spring inside, a winding key standing up from the middle
        cx, cy, r = 100 + rnd.randint(-5, 5), 108 + rnd.randint(-4, 4), 62
        teeth = 18
        pts = []
        for k in range(teeth * 2):
            a = k * math.pi / teeth
            rr = r + (10 if k % 2 == 0 else 0)
            pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8))
        d.polygon(pts, fill=(190, 150, 60, 255), outline=OUTLINE)
        d.line(pts + [pts[0]], fill=OUTLINE, width=4)
        d.ellipse([cx - r + 10, cy - (r - 10) * 0.8, cx + r - 10, cy + (r - 10) * 0.8], fill=(120, 90, 40, 255), outline=OUTLINE, width=3)
        for k in range(5):                                                                     # the coiled spring
            rr = 44 - k * 8
            d.ellipse([cx - rr, cy - rr * 0.8, cx + rr, cy + rr * 0.8], outline=(170, 180, 190, 255), width=4)
        d.rectangle([cx - 6, cy - 70, cx + 6, cy], fill=(200, 160, 70, 255), outline=OUTLINE, width=3)     # the key's shaft
        d.ellipse([cx - 26, cy - 98, cx - 2, cy - 62], fill=(200, 160, 70, 255), outline=OUTLINE, width=4)  # its bow
        d.ellipse([cx + 2, cy - 98, cx + 26, cy - 62], fill=(200, 160, 70, 255), outline=OUTLINE, width=4)
        d.ellipse([cx - 18, cy - 88, cx - 10, cy - 72], fill=(120, 90, 40, 255))
        d.ellipse([cx + 10, cy - 88, cx + 18, cy - 72], fill=(120, 90, 40, 255))
    elif kind == 'Telescope':
        # round 670: a long brass telescope on a tripod, tilted steeply down, a small pool of starlight under its lens
        cx, cy = 96 + rnd.randint(-6, 6), 70 + rnd.randint(-4, 4)
        for fx, fy in ((cx - 50, 176), (cx + 46, 176), (cx + 6, 186)):                         # the tripod
            d.line([(cx, cy + 10), (fx, fy)], fill=(140, 110, 50, 255), width=7)
            d.line([(cx, cy + 10), (fx, fy)], fill=OUTLINE, width=2)
        glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
        lx, ly = cx + 54, cy + 86
        g.ellipse([lx - 22, ly - 10, lx + 22, ly + 10], fill=(200, 220, 255, 70))
        for k in range(5):
            g.ellipse([lx - 16 + k * 8 - 2, ly - 4 + (k % 2) * 6 - 2, lx - 16 + k * 8 + 2, ly - 4 + (k % 2) * 6 + 2], fill=(240, 246, 255, 255))
        im.alpha_composite(glow)
        tube = [(cx - 54, cy - 46), (cx - 40, cy - 60), (cx + 58, cy + 70), (cx + 44, cy + 80)]   # the tube, pointing down
        d.polygon(tube, fill=(200, 160, 70, 255))
        d.line(tube + [tube[0]], fill=OUTLINE, width=4)
        for t in (0.3, 0.6):                                                                   # brass bands
            x, y = cx - 47 + t * 98, cy - 53 + t * 128
            d.line([(x - 10, y + 8), (x + 10, y - 8)], fill=(120, 90, 40, 255), width=4)
        d.ellipse([cx + 40, cy + 66, cx + 62, cy + 86], fill=(180, 210, 240, 255), outline=OUTLINE, width=3)   # the lens
        d.ellipse([cx - 60, cy - 66, cx - 36, cy - 42], fill=(120, 90, 40, 255), outline=OUTLINE, width=3)     # the eyepiece
    elif kind == 'Pigeonholes':
        # round 690: a tall wooden rack of pigeonholes seen from the front, many of them stuffed with pale letters, a
        # few hanging half out, a brass number plate on top
        cx, top = 100 + rnd.randint(-6, 6), 22
        wood = rnd.choice([(120, 84, 54), (140, 100, 62), (104, 74, 50)]); dark = tuple(int(v * 0.6) for v in wood)
        cols, rows, cw, rh = 5, 6, 26, 24
        x0, y0 = cx - cols * cw // 2, top + 14
        d.rectangle([x0 - 8, top, x0 + cols * cw + 8, y0 + rows * rh + 8], fill=wood, outline=OUTLINE, width=4)
        d.rectangle([cx - 18, top + 2, cx + 18, top + 12], fill=(200, 160, 70, 255), outline=OUTLINE, width=2)   # number plate
        for r in range(rows):
            for c in range(cols):
                x, y = x0 + c * cw, y0 + r * rh
                d.rectangle([x + 2, y + 2, x + cw - 2, y + rh - 2], fill=dark)
                k = rnd.random()
                if k < 0.7:                                                                       # letters in it
                    paper = rnd.choice([(236, 230, 210), (226, 218, 196), (240, 236, 224)])
                    d.rectangle([x + 4, y + 8, x + cw - 4, y + rh - 3], fill=paper, outline=OUTLINE)
                    if rnd.random() < 0.4: d.rectangle([x + cw - 10, y + 10, x + cw - 6, y + 14], fill=(200, 60, 50, 255))   # a stamp
                if k < 0.12:                                                                      # one hanging out
                    d.polygon([(x + 6, y + rh - 4), (x + cw, y + rh + 6), (x + cw - 4, y + rh + 14), (x + 2, y + rh + 4)], fill=(240, 236, 224, 255), outline=OUTLINE)
    elif kind == 'Galloper':
        # round 700: a carousel horse side-on, mid-gallop, cream with a red saddle and gold trim and a flowing mane,
        # on a twisted brass pole that runs from the top of the canvas to below the hooves
        cx, cy = 100 + rnd.randint(-6, 6), 104 + rnd.randint(-4, 4)
        coat = rnd.choice([(244, 236, 220), (236, 228, 214), (246, 240, 232)])
        saddle = rnd.choice([(196, 44, 48), (60, 90, 170), (40, 120, 90)])
        mane = rnd.choice([(212, 168, 64), (120, 80, 52), (60, 52, 48)])
        gold = (222, 184, 80, 255)
        for y in range(8, 196, 12):                                                              # the twisted pole
            d.rectangle([cx - 5, y, cx + 5, y + 12], fill=gold)
            d.line([(cx - 5, y + 10), (cx + 5, y + 2)], fill=(160, 124, 50, 255), width=3)
        d.line([(cx - 6, 8), (cx - 6, 196)], fill=OUTLINE, width=2); d.line([(cx + 6, 8), (cx + 6, 196)], fill=OUTLINE, width=2)
        legs = [((cx - 38, cy + 20), (cx - 58, cy + 52)), ((cx - 26, cy + 22), (cx - 30, cy + 62)),     # back legs, kicked out
                ((cx + 34, cy + 18), (cx + 62, cy + 30)), ((cx + 26, cy + 22), (cx + 44, cy + 52))]    # front legs, raised
        for a, b in legs:
            d.line([a, b], fill=OUTLINE, width=12); d.line([a, b], fill=coat, width=8)
            d.ellipse([b[0] - 6, b[1] - 6, b[0] + 6, b[1] + 6], fill=(90, 70, 50, 255), outline=OUTLINE, width=2)
        d.ellipse([cx - 52, cy - 22, cx + 46, cy + 28], fill=coat, outline=OUTLINE, width=4)           # the body
        d.polygon([(cx - 50, cy - 6), (cx - 76, cy + 20), (cx - 66, cy + 26), (cx - 46, cy + 8)], fill=mane, outline=OUTLINE)   # the tail
        d.polygon([(cx + 28, cy - 12), (cx + 50, cy - 56), (cx + 66, cy - 52), (cx + 46, cy + 4)], fill=coat, outline=OUTLINE)  # the neck
        d.polygon([(cx + 50, cy - 60), (cx + 84, cy - 46), (cx + 82, cy - 34), (cx + 58, cy - 38)], fill=coat, outline=OUTLINE) # the head
        d.line([(cx + 50, cy - 60), (cx + 84, cy - 46), (cx + 82, cy - 34), (cx + 58, cy - 38)], fill=OUTLINE, width=3)
        d.ellipse([cx + 64, cy - 52, cx + 69, cy - 47], fill=OUTLINE)                                    # the eye
        d.polygon([(cx + 52, cy - 64), (cx + 56, cy - 74), (cx + 60, cy - 62)], fill=coat, outline=OUTLINE)   # an ear
        for k in range(5):                                                                              # the mane, flowing back
            mx, my = cx + 50 - k * 6, cy - 58 + k * 12
            d.polygon([(mx, my), (mx - 18, my + 4), (mx - 4, my + 12)], fill=mane, outline=OUTLINE)
        d.chord([cx - 20, cy - 30, cx + 22, cy + 10], 180, 360, fill=saddle + (255,), outline=OUTLINE, width=3)   # the saddle
        d.line([(cx - 20, cy - 10), (cx + 22, cy - 10)], fill=gold, width=4)
        d.line([(cx + 56, cy - 40), (cx + 10, cy - 14)], fill=gold, width=3)                            # the reins
    elif kind == 'Cage':
        # round 710: an iron cage on two big wooden wagon wheels, side-on, rusty brown bars, straw on its floor, a padlock
        # on the door, and over it a painted board with a curly name in faded letters (dashes for the letters)
        cx, cy = 100 + rnd.randint(-6, 6), 96 + rnd.randint(-4, 4)
        iron = rnd.choice([(120, 76, 50), (104, 70, 52), (90, 84, 78)]); board = rnd.choice([(196, 52, 48), (52, 90, 150), (60, 120, 80)])
        x0, x1, y0, y1 = cx - 72, cx + 72, cy - 46, cy + 42
        d.rectangle([x0, y1 - 14, x1, y1], fill=(232, 200, 110, 255))                                   # straw
        for k in range(14):
            sx = x0 + 6 + k * 10
            d.line([(sx, y1 - 2), (sx + rnd.randint(-6, 6), y1 - 14)], fill=(200, 168, 80, 255), width=2)
        for x in range(x0, x1 + 1, 16):                                                                 # the bars
            d.line([(x, y0), (x, y1)], fill=OUTLINE, width=6); d.line([(x, y0), (x, y1)], fill=iron + (255,), width=3)
        d.rectangle([x0 - 4, y0 - 6, x1 + 4, y0 + 4], fill=iron + (255,), outline=OUTLINE, width=3)    # top rail
        d.rectangle([x0 - 4, y1, x1 + 4, y1 + 10], fill=(120, 86, 56, 255), outline=OUTLINE, width=3)   # the wagon bed
        d.rectangle([cx + 20, cy - 4, cx + 32, cy + 10], fill=(110, 150, 110, 255), outline=OUTLINE, width=2)   # the padlock
        d.arc([cx + 20, cy - 12, cx + 32, cy + 2], 180, 360, fill=OUTLINE, width=3)
        for wx in (cx - 44, cx + 44):                                                                   # the wheels
            d.ellipse([wx - 24, y1 - 6, wx + 24, y1 + 42], fill=(150, 104, 64, 255), outline=OUTLINE, width=4)
            d.ellipse([wx - 6, y1 + 12, wx + 6, y1 + 24], fill=(90, 62, 40, 255), outline=OUTLINE, width=2)
            for a in range(0, 360, 45):
                import math
                d.line([(wx, y1 + 18), (wx + 20 * math.cos(math.radians(a)), y1 + 18 + 20 * math.sin(math.radians(a)))], fill=(90, 62, 40, 255), width=3)
        d.rectangle([cx - 60, y0 - 34, cx + 60, y0 - 8], fill=board + (255,), outline=OUTLINE, width=3)   # the painted board
        d.rectangle([cx - 54, y0 - 30, cx + 54, y0 - 12], outline=(222, 184, 80, 255), width=2)
        for k in range(rnd.randint(7, 11)):
            lx = cx - 46 + k * 9
            d.line([(lx, y0 - 24), (lx + 5, y0 - 18)], fill=(244, 232, 200, 255), width=3)
    elif kind == 'Departures':
        # round 720: a black departures board front-on on two iron legs, a green-iron frame, rows of little white
        # split-flap letters (dashes in blocks), one row in amber, and a small clock on top
        cx, top = 100 + rnd.randint(-6, 6), 40 + rnd.randint(-4, 4)
        iron = rnd.choice([(60, 96, 80), (70, 80, 90), (90, 70, 60)])
        for lx in (cx - 60, cx + 60):                                                                    # the legs
            d.rectangle([lx - 5, top + 70, lx + 5, 196], fill=iron + (255,), outline=OUTLINE, width=3)
        d.rectangle([cx - 80, top, cx + 80, top + 86], fill=iron + (255,), outline=OUTLINE, width=4)    # the frame
        d.rectangle([cx - 72, top + 8, cx + 72, top + 78], fill=(20, 22, 26, 255))                      # the board
        for r in range(5):
            y = top + 14 + r * 13
            col = (240, 180, 60, 255) if r == rnd.randint(0, 4) else (236, 236, 230, 255)
            x = cx - 66
            while x < cx + 60:
                w = min(rnd.randint(2, 6) * 6, (cx + 68 - x) // 6 * 6)
                if w < 6: break
                for k in range(0, w, 6):
                    d.rectangle([x + k, y, x + k + 4, y + 7], fill=col)
                x += w + 8
        d.ellipse([cx - 14, top - 26, cx + 14, top + 2], fill=(244, 240, 228, 255), outline=OUTLINE, width=3)   # the clock
        d.line([(cx, top - 12), (cx, top - 22)], fill=OUTLINE, width=2); d.line([(cx, top - 12), (cx + 7, top - 12)], fill=OUTLINE, width=2)
    elif kind == 'SpiralStair':
        # round 730: from above, a round well cut in dark rock, an iron rail round its rim, wedge-shaped steps going
        # round and down (each a little darker), a black centre, and a warm light glowing up from the very bottom
        import math
        cx, cy = 100 + rnd.randint(-5, 5), 100 + rnd.randint(-5, 5)
        R = 78
        d.ellipse([cx - R - 8, cy - R - 8, cx + R + 8, cy + R + 8], fill=(70, 72, 78, 255), outline=OUTLINE, width=4)   # the rim
        d.ellipse([cx - R, cy - R, cx + R, cy + R], fill=(20, 20, 24, 255), outline=OUTLINE, width=3)
        start = rnd.randint(0, 359)
        for k in range(16):                                                                              # the steps
            a0, a1 = start + k * 22, start + k * 22 + 20
            r = R - k * 3.2
            shade = max(30, 170 - k * 9)
            d.pieslice([cx - r, cy - r, cx + r, cy + r], a0, a1, fill=(shade, shade - 6, shade - 14, 255), outline=OUTLINE, width=1)
        d.ellipse([cx - 24, cy - 24, cx + 24, cy + 24], fill=(14, 14, 18, 255))
        for r, al in ((22, 70), (14, 130), (7, 220)):                                                     # the lamp, far down
            d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(255, 214, 120, al))
        for k in range(12):                                                                              # the rail posts
            a = math.radians(k * 30)
            x, y = cx + (R + 4) * math.cos(a), cy + (R + 4) * math.sin(a)
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(40, 40, 44, 255))
    elif kind == 'DivingBoard':
        # round 740: a diving board from above and a little to the side: a white iron frame (two uprights and cross
        # bars), a ladder up the back, and the long pale board sticking out over the edge, with a red stripe at its tip
        bx, by = 60 + rnd.randint(-5, 5), 140 + rnd.randint(-5, 5)
        frame = rnd.choice([(232, 232, 228), (220, 230, 236), (236, 226, 214)])
        for dx in (0, 34):
            d.rectangle([bx + dx - 4, by - 90, bx + dx + 4, by], fill=frame + (255,), outline=OUTLINE, width=3)
        for yy in (by - 86, by - 50, by - 14):
            d.line([(bx, yy), (bx + 34, yy)], fill=OUTLINE, width=5); d.line([(bx, yy), (bx + 34, yy)], fill=frame + (255,), width=2)
        for k in range(6):                                                                                # the ladder
            y = by - 8 - k * 14
            d.line([(bx - 18, y), (bx - 6, y)], fill=(150, 150, 156, 255), width=3)
        d.line([(bx - 18, by), (bx - 18, by - 90)], fill=OUTLINE, width=3)
        d.polygon([(bx - 6, by - 98), (bx + 130, by - 92), (bx + 130, by - 80), (bx - 6, by - 84)], fill=(236, 224, 190, 255), outline=OUTLINE)
        d.polygon([(bx + 116, by - 93), (bx + 130, by - 92), (bx + 130, by - 80), (bx + 116, by - 81)], fill=(200, 56, 50, 255))
    elif kind == 'LifeguardChair':
        # round 1449: the lifeguard's high chair, seen a little from the side: two tall white legs splayed out with cross
        # braces and a ladder rung or two, a red seat on top with a back, and a red-and-white striped sunshade over it
        cx, by = 94 + rnd.randint(-5, 5), 190 + rnd.randint(-3, 3)
        white = rnd.choice([(238, 238, 232), (226, 234, 238), (240, 230, 216)])
        red = rnd.choice([(204, 52, 46), (220, 70, 50), (190, 44, 56)])
        top = by - 84
        for lx, tx in ((cx - 40, cx - 18), (cx + 40, cx + 18)):                                          # the legs
            d.line([(lx, by), (tx, top)], fill=OUTLINE, width=11); d.line([(lx, by), (tx, top)], fill=white + (255,), width=6)
        for k, y in enumerate((by - 22, by - 46, by - 68)):                                               # rungs, braces
            f = (by - y) / 84.0
            x0, x1 = cx - 40 + 22 * f, cx + 40 - 22 * f
            d.line([(x0, y), (x1, y)], fill=OUTLINE, width=7); d.line([(x0, y), (x1, y)], fill=white + (255,), width=3)
        d.rectangle([cx - 26, top - 8, cx + 26, top + 6], fill=red + (255,), outline=OUTLINE, width=3)   # the seat
        d.rectangle([cx - 24, top - 44, cx - 14, top - 6], fill=red + (255,), outline=OUTLINE, width=3)  # its back
        d.line([(cx + 20, top - 6), (cx + 20, top - 78)], fill=OUTLINE, width=5)                          # the shade pole
        d.line([(cx + 20, top - 6), (cx + 20, top - 78)], fill=(200, 200, 196, 255), width=2)
        pts = [(cx - 40, top - 56), (cx + 20, top - 86), (cx + 80, top - 56)]                            # the sunshade
        d.polygon(pts, fill=white + (255,), outline=OUTLINE)
        for k in range(4):
            a0 = cx - 40 + k * 30
            d.polygon([(a0, top - 56), (cx + 20, top - 86), (a0 + 15, top - 56)], fill=red + (255,))
        d.line(pts + [pts[0]], fill=OUTLINE, width=3)
        d.line([(cx - 36, top - 60), (cx + 6, top - 80)], fill=(255, 255, 255, 120), width=2)             # light upper left
        d.ellipse([cx - 4, top - 2, cx + 6, top + 4], fill=(240, 220, 140, 255))                          # the whistle, left on the seat
    elif kind == 'Escalator':
        # round 750: an escalator seen from above and to the side, going down to the right: two brass-capped black
        # balustrades running diagonally, the grey ribbed steps between them, and a glow at the bottom where it goes
        x0, y0 = 34 + rnd.randint(-4, 4), 50 + rnd.randint(-4, 4)
        x1, y1 = x0 + 110, y0 + 96
        d.rectangle([x0 - 20, y0 - 22, x0 + 24, y0 + 14], fill=(110, 112, 118, 255), outline=OUTLINE, width=3)     # top landing
        d.rectangle([x1 - 10, y1 - 14, x1 + 34, y1 + 22], fill=(110, 112, 118, 255), outline=OUTLINE, width=3)     # bottom landing
        steel = rnd.choice([(150, 152, 158), (140, 144, 150), (160, 156, 150)])
        d.ellipse([x1 - 30, y1 - 12, x1 + 44, y1 + 34], fill=(240, 220, 150, 70))                                  # light below
        d.polygon([(x0, y0 + 10), (x0 + 20, y0 - 10), (x1 + 20, y1 - 10), (x1, y1 + 10)], fill=steel + (255,), outline=OUTLINE)
        for k in range(1, 14):                                                                              # the steps
            t = k / 14.0
            ax, ay = x0 + (x1 - x0) * t, y0 + 10 + (y1 - y0) * t
            d.line([(ax, ay), (ax + 20, ay - 20)], fill=(70, 72, 78, 255), width=3)
        ax, ay = x0 + 50, y0 - 30                                                                            # a brass DOWN arrow
        d.polygon([(ax + 30, ay + 32), (ax + 8, ay + 26), (ax + 16, ay + 22), (ax + 0, ay + 6), (ax + 8, ay + 0), (ax + 24, ay + 16), (ax + 28, ay + 8)], fill=(214, 180, 90, 255), outline=OUTLINE)
        for off in (-14, 26):                                                                                # the balustrades
            d.line([(x0 + off, y0 + 10 - off), (x1 + off, y1 + 10 - off)], fill=OUTLINE, width=14)
            d.line([(x0 + off, y0 + 10 - off), (x1 + off, y1 + 10 - off)], fill=(30, 30, 34, 255), width=9)
            d.line([(x0 + off, y0 + 7 - off), (x1 + off, y1 + 7 - off)], fill=(200, 170, 90, 255), width=3)
    elif kind == 'StarProjector':
        # round 760: a planetarium star projector from the side and a little above: two black iron globes studded with
        # little bright lenses at either end of a tilted barrel, on a stalk with a round foot, and a few stars it throws
        from math import cos as _cos, sin as _sin
        cx, cy = 100 + rnd.randint(-5, 5), 80 + rnd.randint(-5, 5)
        iron = rnd.choice([(40, 42, 50), (34, 36, 44), (48, 46, 54)])
        d.ellipse([cx - 40, 160, cx + 40, 184], fill=iron + (255,), outline=OUTLINE, width=4)                    # the foot
        d.rectangle([cx - 8, cy + 10, cx + 8, 172], fill=iron + (255,), outline=OUTLINE, width=3)                 # the stalk
        ax, ay, bx, by = cx - 52, cy - 20, cx + 52, cy + 20
        d.line([(ax, ay), (bx, by)], fill=OUTLINE, width=22); d.line([(ax, ay), (bx, by)], fill=iron + (255,), width=16)   # the barrel
        for (gx, gy) in ((ax, ay), (bx, by)):                                                                    # the globes
            d.ellipse([gx - 30, gy - 30, gx + 30, gy + 30], fill=iron + (255,), outline=OUTLINE, width=4)
            for k in range(14):
                ang = rnd.uniform(0, 6.283); r = rnd.uniform(6, 24)
                lx, ly = gx + _cos(ang) * r, gy + _sin(ang) * r
                d.ellipse([lx - 3, ly - 3, lx + 3, ly + 3], fill=(250, 246, 210, 255))
        for k in range(10):                                                                                      # stars thrown
            sx, sy = rnd.randint(10, 190), rnd.randint(6, 50)
            d.ellipse([sx - 2, sy - 2, sx + 2, sy + 2], fill=(240, 240, 255, 220))
    elif kind == 'Chandelier':
        # round 770: a ballroom chandelier from the side: a chain coming down from the top, a brass stem, two tiers of
        # curved brass arms each with a little flame, and cut-glass drops hanging from every arm, with a glow about it
        cx = 100 + rnd.randint(-6, 6)
        brass = rnd.choice([(196, 156, 70), (182, 140, 60), (210, 170, 84)])
        glow = Image.new('RGBA', (200, 200), (0, 0, 0, 0)); gd = ImageDraw.Draw(glow)
        for r in range(70, 10, -6):
            gd.ellipse([cx - r, 96 - r, cx + r, 96 + r], fill=(255, 230, 170, 10))
        im.alpha_composite(glow); d = ImageDraw.Draw(im)
        for y in range(0, 40, 8):                                                                          # the chain
            d.ellipse([cx - 4, y, cx + 4, y + 10], outline=OUTLINE, width=3)
        d.rectangle([cx - 5, 38, cx + 5, 150], fill=brass + (255,), outline=OUTLINE, width=3)                 # the stem
        d.ellipse([cx - 14, 140, cx + 14, 162], fill=brass + (255,), outline=OUTLINE, width=3)                # the boss
        for (ty, span) in ((76, 46), (118, 74)):                                                          # two tiers
            d.arc([cx - span, ty - 22, cx + span, ty + 22], 0, 180, fill=OUTLINE, width=9)
            d.arc([cx - span, ty - 22, cx + span, ty + 22], 0, 180, fill=brass + (255,), width=5)
            for k in range(-2, 3):
                ax = cx + k * span // 2
                ay = ty + (22 if k == 0 else (19 if abs(k) == 1 else 0))
                d.rectangle([ax - 4, ay - 14, ax + 4, ay - 2], fill=(250, 246, 232, 255), outline=OUTLINE, width=2)   # candle
                d.ellipse([ax - 4, ay - 24, ax + 4, ay - 12], fill=(255, 214, 110, 255))                      # flame
                for j in range(rnd.randint(2, 3)):                                                        # drops
                    dx = ax + rnd.randint(-6, 6); dy = ay + 4 + j * 2
                    ln = rnd.randint(10, 22)
                    d.line([(dx, dy), (dx, dy + ln)], fill=(230, 236, 244, 200), width=1)
                    d.polygon([(dx, dy + ln), (dx - 4, dy + ln + 6), (dx, dy + ln + 13), (dx + 4, dy + ln + 6)], fill=(236, 244, 255, 235), outline=(120, 140, 170, 255))
        d.polygon([(cx, 162), (cx - 7, 172), (cx, 188), (cx + 7, 172)], fill=(236, 244, 255, 240), outline=OUTLINE)    # the last drop
    elif kind == 'GiltMirror':
        # round 777: a tall gilt mirror face-on: an oval of silvery-green glass, spotted at the edge, in a thick gilt
        # frame with scrolls at top and bottom, and in the glass, faintly, two figures dancing
        cx = 100 + rnd.randint(-4, 4)
        gilt = rnd.choice([(206, 166, 70), (190, 150, 60), (220, 180, 90)])
        d.ellipse([cx - 52, 10, cx + 52, 190], fill=gilt + (255,), outline=OUTLINE, width=4)                      # the frame
        for (sy, sr) in ((14, 18), (186, 18)):                                                                  # scrolls
            d.ellipse([cx - sr, sy - sr // 2, cx + sr, sy + sr // 2], fill=gilt + (255,), outline=OUTLINE, width=3)
        d.ellipse([cx - 40, 24, cx + 40, 176], fill=(150, 176, 168, 255), outline=OUTLINE, width=3)              # the glass
        for k in range(14):                                                                                    # foxing
            ang = rnd.uniform(0, 6.283)
            from math import cos as _cos, sin as _sin
            x, y = cx + _cos(ang) * 34, 100 + _sin(ang) * 68
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(110, 130, 118, 255))
        d.polygon([(cx - 30, 40), (cx - 18, 40), (cx - 34, 120)], fill=(196, 220, 214, 200))                   # a shine
        ghost = (240, 248, 244, 150)
        layer = Image.new('RGBA', (200, 200), (0, 0, 0, 0)); gd = ImageDraw.Draw(layer)
        gd.ellipse([cx - 22, 70, cx - 8, 84], fill=ghost)                                                     # one, in a gown
        gd.polygon([(cx - 34, 152), (cx - 2, 152), (cx - 10, 86), (cx - 20, 86)], fill=ghost)
        gd.ellipse([cx + 6, 64, cx + 20, 78], fill=ghost)                                                     # one, taller
        gd.rectangle([cx + 6, 80, cx + 20, 124], fill=ghost)
        gd.line([(cx + 9, 124), (cx + 7, 156)], fill=ghost, width=5); gd.line([(cx + 17, 124), (cx + 21, 156)], fill=ghost, width=5)
        gd.line([(cx - 12, 98), (cx + 8, 94)], fill=ghost, width=4)                                           # hand in hand
        gd.line([(cx - 16, 90), (cx - 22, 72)], fill=ghost, width=3)
        im.alpha_composite(layer); d = ImageDraw.Draw(im)
    elif kind == 'WashingMachine':
        # round 780: a launderette washing machine face-on: a yellowed white enamel box, a control strip with dials
        # along the top, a round glass door like a porthole with a chrome rim, lit inside, and a sock going round
        from math import cos as _cos, sin as _sin
        cx = 100 + rnd.randint(-4, 4)
        enamel = rnd.choice([(236, 230, 210), (228, 224, 206), (240, 236, 222)])
        d.rectangle([cx - 62, 22, cx + 62, 186], fill=enamel + (255,), outline=OUTLINE, width=4)               # the box
        d.rectangle([cx - 62, 22, cx + 62, 50], fill=(200, 196, 180, 255), outline=OUTLINE, width=4)           # controls
        for k in range(3):
            d.ellipse([cx - 50 + k * 22, 28, cx - 36 + k * 22, 42], fill=(90, 90, 96, 255), outline=OUTLINE, width=2)
        d.rectangle([cx + 22, 32, cx + 52, 40], fill=(60, 60, 66, 255))                                       # coin slot
        d.ellipse([cx - 48, 64, cx + 48, 160], fill=(170, 176, 184, 255), outline=OUTLINE, width=4)            # chrome rim
        d.ellipse([cx - 38, 74, cx + 38, 150], fill=(190, 222, 240, 255), outline=OUTLINE, width=3)            # the glass
        d.ellipse([cx - 30, 82, cx + 30, 142], fill=(150, 196, 226, 255))                                      # the water
        ang = rnd.uniform(0, 6.283)                                                                            # a sock
        sx, sy = cx + _cos(ang) * 14, 112 + _sin(ang) * 14
        col = rnd.choice([(200, 60, 70), (230, 190, 60), (90, 140, 200), (200, 120, 190)])
        d.line([(sx - 10, sy - 8), (sx + 4, sy + 6)], fill=col + (255,), width=9)
        d.line([(sx + 4, sy + 6), (sx + 14, sy + 2)], fill=col + (255,), width=9)
        for k in range(6):                                                                                     # suds
            bx, by = cx + rnd.randint(-26, 26), rnd.randint(84, 100)
            d.ellipse([bx - 4, by - 4, bx + 4, by + 4], fill=(250, 252, 255, 255))
        d.arc([cx - 30, 80, cx + 10, 120], 200, 260, fill=(255, 255, 255, 255), width=3)                     # a shine
        d.rectangle([cx + 40, 104, cx + 48, 124], fill=(140, 140, 150, 255), outline=OUTLINE, width=2)         # the handle
    elif kind == 'Blackboard':
        # round 790: a school blackboard on a wooden easel, front-on: splayed legs, a pegged board gone grey-green,
        # lines of chalk handwriting, a little drawing, a chalk ledge with a board rubber and a stub of chalk
        cx = 100 + rnd.randint(-4, 4)
        wood = rnd.choice([(150, 104, 60), (136, 94, 54), (160, 116, 70)])
        for (x0, x1) in ((cx - 54, cx - 70), (cx + 54, cx + 70)):                                              # legs
            d.line([(x0, 20), (x1, 190)], fill=OUTLINE, width=10); d.line([(x0, 20), (x1, 190)], fill=wood + (255,), width=6)
        d.line([(cx, 30), (cx, 180)], fill=OUTLINE, width=9); d.line([(cx, 30), (cx, 180)], fill=wood + (255,), width=5)   # back leg
        board = rnd.choice([(46, 66, 58), (40, 58, 54), (52, 70, 60)])
        d.rectangle([cx - 76, 36, cx + 76, 136], fill=wood + (255,), outline=OUTLINE, width=4)                  # frame
        d.rectangle([cx - 68, 44, cx + 68, 128], fill=board + (255,))                                          # the board
        chalk = (236, 236, 228, 255)
        for k in range(4):                                                                                     # writing
            y = 54 + k * 14
            x = cx - 60
            while x < cx + 60 - (20 if k == 3 else 0):
                w = min(rnd.randint(6, 16), cx + 60 - x)
                d.line([(x, y), (x + w, y + rnd.randint(-1, 1))], fill=chalk, width=2)
                x += w + 5
        d.ellipse([cx + 34, 104, cx + 52, 122], outline=chalk, width=2)                                       # a drawing
        d.line([(cx + 43, 104), (cx + 43, 96)], fill=chalk, width=2)
        d.rectangle([cx - 76, 136, cx + 76, 144], fill=wood + (255,), outline=OUTLINE, width=3)                # the ledge
        d.rectangle([cx - 50, 128, cx - 26, 137], fill=(70, 60, 50, 255), outline=OUTLINE, width=2)           # rubber
        d.rectangle([cx + 10, 131, cx + 22, 136], fill=chalk)                                                  # chalk
    elif kind == 'SchoolBell':
        # round 791: a brass school bell hung from an iron wall bracket, front-on, with a clapper and a rope
        cx = 100 + rnd.randint(-4, 4)
        brass = rnd.choice([(196, 158, 70), (176, 150, 80), (160, 150, 96)])
        d.rectangle([cx - 8, 10, cx + 8, 40], fill=(60, 60, 66, 255), outline=OUTLINE, width=3)                # bracket post
        d.line([(cx, 24), (cx + 46, 24)], fill=OUTLINE, width=10); d.line([(cx, 24), (cx + 46, 24)], fill=(60, 60, 66, 255), width=6)
        d.line([(cx + 40, 24), (cx + 40, 46)], fill=(60, 60, 66, 255), width=5)                               # hanger
        bx = cx + 40
        d.polygon([(bx - 14, 50), (bx + 14, 50), (bx + 34, 132), (bx - 34, 132)], fill=brass + (255,), outline=OUTLINE)   # bell
        d.ellipse([bx - 16, 42, bx + 16, 60], fill=brass + (255,), outline=OUTLINE, width=3)
        d.ellipse([bx - 36, 124, bx + 36, 140], fill=tuple(int(v * 0.7) for v in brass) + (255,), outline=OUTLINE, width=3)  # mouth
        d.polygon([(bx - 6, 60), (bx - 22, 128), (bx - 14, 128)], fill=(240, 216, 140, 200))                  # shine
        d.ellipse([bx - 7, 134, bx + 7, 148], fill=(80, 70, 60, 255), outline=OUTLINE, width=2)               # clapper
        d.line([(bx, 148), (bx - 4, 186)], fill=(200, 180, 140, 255), width=4)                                 # rope
        d.ellipse([bx - 9, 180, bx + 1, 192], fill=(200, 180, 140, 255), outline=OUTLINE, width=2)
    elif kind == 'PottingBench':
        # round 800: a grey weathered potting bench, front-on: four legs, a slatted shelf below stacked with clay pots,
        # on top a tray of seed packets standing up, a trowel, a ball of green string, a pot with a seedling
        cx = 100 + rnd.randint(-4, 4)
        wood = rnd.choice([(150, 146, 132), (136, 130, 118), (160, 150, 130)])
        dark = tuple(int(v * 0.75) for v in wood)
        for x in (cx - 76, cx - 66, cx + 66, cx + 76):                                                        # legs
            d.line([(x, 96), (x, 190)], fill=OUTLINE, width=9); d.line([(x, 96), (x, 190)], fill=wood + (255,), width=5)
        d.rectangle([cx - 84, 88, cx + 84, 104], fill=wood + (255,), outline=OUTLINE, width=4)                # the top
        for k in range(4): d.line([(cx - 82 + k * 42, 90), (cx - 82 + k * 42, 102)], fill=dark + (255,), width=2)
        d.rectangle([cx - 80, 150, cx + 80, 160], fill=dark + (255,), outline=OUTLINE, width=3)               # the shelf
        clay = (190, 100, 64)
        for k in range(4):                                                                                     # stacked pots
            x = cx - 60 + k * 34 + rnd.randint(-3, 3)
            for j in range(rnd.randint(1, 3)):
                y = 150 - j * 8
                d.polygon([(x - 13, y - 24), (x + 13, y - 24), (x + 9, y), (x - 9, y)], fill=clay + (255,), outline=OUTLINE)
                d.rectangle([x - 15, y - 28, x + 15, y - 22], fill=tuple(int(v * 0.9) for v in clay) + (255,), outline=OUTLINE, width=2)
        d.rectangle([cx - 70, 72, cx - 10, 90], fill=(120, 96, 66, 255), outline=OUTLINE, width=3)            # seed tray
        cols = [(220, 190, 120), (200, 140, 160), (150, 190, 140), (180, 170, 210), (230, 200, 150)]
        for k in range(5):                                                                                     # packets
            x = cx - 66 + k * 11
            h = rnd.randint(22, 32)
            c = rnd.choice(cols)
            d.rectangle([x, 76 - h, x + 10, 78], fill=c + (255,), outline=OUTLINE, width=2)
            d.ellipse([x + 2, 76 - h + 5, x + 8, 76 - h + 11], fill=(120, 160, 80, 255))
        d.polygon([(cx + 4, 84), (cx + 30, 80), (cx + 34, 86), (cx + 8, 88)], fill=(170, 170, 176, 255), outline=OUTLINE)   # trowel
        d.line([(cx + 34, 83), (cx + 50, 81)], fill=(120, 80, 50, 255), width=5)
        d.ellipse([cx + 52, 74, cx + 66, 88], fill=(90, 150, 70, 255), outline=OUTLINE, width=2)               # string
        x = cx + 70
        d.polygon([(x - 10, 66), (x + 10, 66), (x + 7, 88), (x - 7, 88)], fill=clay + (255,), outline=OUTLINE)  # seedling pot
        d.line([(x, 66), (x, 44)], fill=(70, 130, 60, 255), width=3)
        d.ellipse([x - 12, 40, x, 50], fill=(100, 170, 80, 255), outline=OUTLINE, width=1)
        d.ellipse([x, 34, x + 12, 44], fill=(100, 170, 80, 255), outline=OUTLINE, width=1)
    elif kind == 'GardenShed':
        # round 801: a small tarred-black garden shed, front-on: a pent roof of mossy felt, a plank door with a latch,
        # one small cobwebbed window with a lamp glowing in it, a watering can by the door
        cx = 100 + rnd.randint(-4, 4)
        tar = rnd.choice([(40, 36, 34), (48, 42, 38), (36, 38, 40)])
        d.rectangle([cx - 70, 50, cx + 70, 186], fill=tar + (255,), outline=OUTLINE, width=4)                # the walls
        for k in range(1, 7): d.line([(cx - 70 + k * 20, 52), (cx - 70 + k * 20, 184)], fill=tuple(v + 14 for v in tar) + (255,), width=2)
        d.polygon([(cx - 84, 56), (cx + 84, 36), (cx + 84, 48), (cx - 84, 70)], fill=(70, 90, 60, 255), outline=OUTLINE)   # roof
        for k in range(10):
            x = cx - 80 + k * 17 + rnd.randint(-3, 3); y = 60 - k * 2.3
            d.ellipse([x - 5, y - 5, x + 7, y + 3], fill=(90, 130, 70, 255))                                  # moss
        d.rectangle([cx - 54, 92, cx - 6, 184], fill=(84, 70, 56, 255), outline=OUTLINE, width=3)             # the door
        for k in range(1, 4): d.line([(cx - 54 + k * 12, 94), (cx - 54 + k * 12, 182)], fill=(64, 52, 42, 255), width=2)
        d.line([(cx - 52, 112), (cx - 8, 112)], fill=(64, 52, 42, 255), width=4); d.line([(cx - 52, 164), (cx - 8, 164)], fill=(64, 52, 42, 255), width=4)
        d.rectangle([cx - 14, 132, cx - 8, 142], fill=(150, 150, 150, 255), outline=OUTLINE, width=1)         # latch
        d.rectangle([cx + 14, 84, cx + 56, 122], fill=(250, 204, 110, 255), outline=OUTLINE, width=4)         # window, lit
        d.ellipse([cx + 26, 94, cx + 44, 114], fill=(255, 240, 180, 255))
        d.line([(cx + 35, 84), (cx + 35, 122)], fill=OUTLINE, width=3); d.line([(cx + 14, 103), (cx + 56, 103)], fill=OUTLINE, width=3)
        d.line([(cx + 16, 86), (cx + 28, 98)], fill=(230, 230, 230, 160), width=1); d.line([(cx + 16, 92), (cx + 24, 86)], fill=(230, 230, 230, 160), width=1)  # cobweb
        wc = (110, 140, 120)
        d.polygon([(cx + 24, 160), (cx + 52, 160), (cx + 50, 186), (cx + 26, 186)], fill=wc + (255,), outline=OUTLINE)   # watering can
        d.line([(cx + 50, 168), (cx + 70, 150)], fill=OUTLINE, width=6); d.line([(cx + 50, 168), (cx + 70, 150)], fill=wc + (255,), width=3)
        d.arc([cx + 26, 146, cx + 50, 170], 180, 360, fill=OUTLINE, width=4)
    elif kind == 'Sunflower':
        # round 804: a tall drowned sunflower, front-on: a thick stalk with big leaves swaying, a great seed head a
        # little bowed, golden petals, one or two petals gone
        from math import cos as _cos, sin as _sin
        cx = 100 + rnd.randint(-6, 6)
        stalk = (70, 120, 50)
        sway = rnd.randint(-10, 10)
        d.line([(cx, 196), (cx + sway // 2, 120), (cx + sway, 70)], fill=OUTLINE, width=11)
        d.line([(cx, 196), (cx + sway // 2, 120), (cx + sway, 70)], fill=stalk + (255,), width=7)
        for (y, side) in ((160, -1), (130, 1), (104, -1)):                                                  # leaves
            x = cx + sway * (196 - y) // 126
            pts = [(x, y), (x + side * 26, y - 16), (x + side * 46, y - 4), (x + side * 22, y + 10)]
            d.polygon(pts, fill=(90, 150, 60, 255), outline=OUTLINE)
            d.line([(x, y), (x + side * 40, y - 5)], fill=(60, 110, 40, 255), width=2)
        hx, hy = cx + sway, 56
        petal = rnd.choice([(240, 190, 40), (230, 170, 30), (250, 200, 60)])
        missing = rnd.sample(range(18), 2)
        for i in range(18):                                                                                   # petals
            if i in missing: continue
            a = i * 6.2832 / 18
            px, py = hx + 40 * _cos(a), hy + 34 * _sin(a)
            d.polygon([(hx + 20 * _cos(a - 0.34), hy + 18 * _sin(a - 0.34)), (hx + 34 * _cos(a - 0.12), hy + 29 * _sin(a - 0.12)), (px, py), (hx + 34 * _cos(a + 0.12), hy + 29 * _sin(a + 0.12)), (hx + 20 * _cos(a + 0.34), hy + 18 * _sin(a + 0.34))], fill=petal + (255,), outline=OUTLINE)
        d.ellipse([hx - 24, hy - 21, hx + 24, hy + 21], fill=(90, 60, 30, 255), outline=OUTLINE, width=3)    # the seed head
        for k in range(40):
            a = k * 2.39996; r = 2.9 * (k ** 0.5)
            d.point((hx + r * _cos(a), hy + r * 0.88 * _sin(a)), fill=(150, 110, 50, 255))
    elif kind == 'CinemaSeats':
        # round 810: a short row of three tip-up cinema seats, front-on: red velvet backs gone dark, brass numbers,
        # worn pale arms, one seat tipped down
        cx = 100 + rnd.randint(-4, 4)
        velvet = rnd.choice([(130, 26, 36), (110, 22, 34), (140, 40, 48)])
        dark = tuple(int(v * 0.65) for v in velvet)
        down = rnd.randint(0, 2)
        for k in range(3):
            x = cx - 44 + k * 44
            d.rounded_rectangle([x - 20, 60, x + 20, 140], radius=10, fill=velvet + (255,), outline=OUTLINE, width=4)   # back
            d.line([(x - 12, 70), (x - 12, 132)], fill=dark + (255,), width=3); d.line([(x + 12, 70), (x + 12, 132)], fill=dark + (255,), width=3)
            d.rectangle([x - 7, 66, x + 7, 76], fill=(206, 170, 80, 255), outline=OUTLINE, width=2)             # number plate
            if k == down:
                d.rounded_rectangle([x - 20, 132, x + 20, 156], radius=6, fill=velvet + (255,), outline=OUTLINE, width=4)   # seat down
            else:
                d.rounded_rectangle([x - 18, 132, x + 18, 146], radius=5, fill=dark + (255,), outline=OUTLINE, width=3)     # seat up
        for k in range(4):                                                                                    # arms
            x = cx - 66 + k * 44
            d.rectangle([x - 4, 100, x + 4, 176], fill=(60, 44, 40, 255), outline=OUTLINE, width=2)
            d.rounded_rectangle([x - 7, 98, x + 7, 108], radius=3, fill=(176, 140, 110, 255), outline=OUTLINE, width=2)
        d.line([(cx - 74, 176), (cx + 74, 176)], fill=OUTLINE, width=4)
    elif kind == 'ToyShelf':
        # round 820: a wooden toyshop shelf unit, front-on, two shelves of tin toys: a tin robot, a drum, a wind-up mouse
        # with its key, a little red bus, a spinning top; the wood dark with water
        cx = 100 + rnd.randint(-4, 4)
        wood = rnd.choice([(110, 74, 44), (96, 64, 40), (124, 84, 50)])
        dk = tuple(int(v * 0.7) for v in wood)
        d.rectangle([cx - 76, 40, cx + 76, 184], fill=dk + (255,), outline=OUTLINE, width=4)                      # the back
        for y in (104, 176):                                                                                     # the shelves
            d.rectangle([cx - 80, y, cx + 80, y + 10], fill=wood + (255,), outline=OUTLINE, width=3)
        d.rectangle([cx - 80, 32, cx + 80, 42], fill=wood + (255,), outline=OUTLINE, width=3)
        tin = (196, 200, 206, 255)
        # top shelf: a robot, a drum, a mouse
        x = cx - 50
        d.rectangle([x - 14, 70, x + 14, 102], fill=tin, outline=OUTLINE, width=3)                               # robot body
        d.rectangle([x - 10, 50, x + 10, 70], fill=tin, outline=OUTLINE, width=3)                                # head
        d.ellipse([x - 7, 56, x - 1, 62], fill=(240, 60, 50, 255)); d.ellipse([x + 1, 56, x + 7, 62], fill=(240, 60, 50, 255))
        d.line([(x, 50), (x, 42)], fill=OUTLINE, width=2)
        d.rectangle([x - 8, 78, x + 8, 86], fill=(240, 200, 60, 255), outline=OUTLINE, width=1)
        x = cx + 2
        d.rectangle([x - 18, 76, x + 18, 102], fill=(200, 40, 46, 255), outline=OUTLINE, width=3)                # drum
        d.ellipse([x - 18, 70, x + 18, 82], fill=(240, 232, 214, 255), outline=OUTLINE, width=3)
        for k in range(4): d.line([(x - 18 + k * 12, 84), (x - 12 + k * 12, 100)], fill=(240, 200, 60, 255), width=2)
        x = cx + 50
        d.ellipse([x - 18, 84, x + 14, 102], fill=(150, 150, 156, 255), outline=OUTLINE, width=3)                # mouse
        d.ellipse([x + 6, 80, x + 16, 90], fill=(150, 150, 156, 255), outline=OUTLINE, width=2)
        d.line([(x - 18, 94), (x - 28, 88)], fill=OUTLINE, width=2)
        d.line([(x - 4, 84), (x - 4, 74)], fill=(214, 170, 70, 255), width=3); d.ellipse([x - 10, 66, x + 2, 76], outline=(214, 170, 70, 255), width=3)
        # bottom shelf: a bus, a spinning top
        x = cx - 30
        d.rounded_rectangle([x - 34, 140, x + 30, 170], radius=6, fill=(206, 40, 44, 255), outline=OUTLINE, width=3)
        for k in range(4): d.rectangle([x - 28 + k * 14, 146, x - 20 + k * 14, 156], fill=(200, 230, 240, 255))
        d.ellipse([x - 26, 164, x - 14, 176], fill=OUTLINE); d.ellipse([x + 12, 164, x + 24, 176], fill=OUTLINE)
        x = cx + 46
        d.polygon([(x - 20, 150), (x + 20, 150), (x, 176)], fill=(240, 200, 60, 255), outline=OUTLINE)            # top
        d.ellipse([x - 20, 142, x + 20, 158], fill=(60, 120, 210, 255), outline=OUTLINE, width=3)
        d.line([(x, 142), (x, 128)], fill=OUTLINE, width=4)
    elif kind == 'RockingHorse':
        # round 821: a dapple-grey wooden rocking horse from the side, facing right, on curved red rockers: a red saddle,
        # a dark mane and tail, a brass-studded bridle, tilted a little forward as if mid-rock
        from math import cos as _cos, sin as _sin
        cx = 100 + rnd.randint(-4, 4)
        grey = rnd.choice([(214, 214, 220), (200, 196, 190), (226, 220, 206)])
        mane = rnd.choice([(60, 44, 36), (40, 40, 44), (120, 80, 44)])
        d.arc([cx - 90, 60, cx + 90, 196], 30, 150, fill=OUTLINE, width=14)                                     # the rockers
        d.arc([cx - 90, 60, cx + 90, 196], 30, 150, fill=(190, 40, 44, 255), width=8)
        for lx in (-46, -24, 26, 48):                                                                            # the legs
            d.line([(cx + lx * 0.8, 118), (cx + lx, 174)], fill=OUTLINE, width=12)
            d.line([(cx + lx * 0.8, 118), (cx + lx, 172)], fill=grey + (255,), width=7)
        d.ellipse([cx - 58, 90, cx + 54, 132], fill=grey + (255,), outline=OUTLINE, width=4)                     # the body
        for k in range(9):
            x = cx - 44 + rnd.randint(0, 90); y = 98 + rnd.randint(0, 24)
            d.ellipse([x - 4, y - 3, x + 4, y + 3], fill=tuple(int(v * 0.78) for v in grey) + (255,))
        d.polygon([(cx + 36, 104), (cx + 54, 54), (cx + 70, 50), (cx + 58, 106)], fill=grey + (255,), outline=OUTLINE)   # neck
        d.ellipse([cx + 52, 40, cx + 92, 66], fill=grey + (255,), outline=OUTLINE, width=4)                      # head
        d.polygon([(cx + 58, 42), (cx + 62, 26), (cx + 68, 40)], fill=grey + (255,), outline=OUTLINE)            # ear
        d.ellipse([cx + 66, 46, cx + 72, 52], fill=OUTLINE)                                                      # eye
        d.line([(cx + 60, 58), (cx + 90, 58)], fill=(150, 50, 40, 255), width=3)                                 # bridle
        d.ellipse([cx + 72, 55, cx + 78, 61], fill=(220, 180, 80, 255))
        for k in range(5):                                                                                       # mane
            d.line([(cx + 50 - k * 3, 50 + k * 11), (cx + 40 - k * 3, 58 + k * 11)], fill=mane + (255,), width=6)
        for k in range(4):                                                                                       # tail
            a = 3.6 + k * 0.18
            d.line([(cx - 56, 104), (cx - 56 + 34 * _cos(a), 104 - 34 * _sin(a))], fill=mane + (255,), width=5)
        d.rounded_rectangle([cx - 20, 82, cx + 22, 96], radius=5, fill=(190, 40, 44, 255), outline=OUTLINE, width=3)   # saddle
        d.line([(cx, 96), (cx, 118)], fill=(150, 50, 40, 255), width=3)
    elif kind == 'DollsHouse':
        # round 822: a dolls' house front-on: painted walls under a pitched red roof with a chimney, a little door, four
        # windows lit warm yellow, one with a small dark figure in it
        cx = 100 + rnd.randint(-4, 4)
        wall = rnd.choice([(236, 196, 200), (220, 230, 206), (240, 226, 190)])
        d.rectangle([cx - 66, 76, cx + 66, 180], fill=wall + (255,), outline=OUTLINE, width=4)                  # the walls
        d.polygon([(cx - 78, 80), (cx, 22), (cx + 78, 80)], fill=(184, 52, 46, 255), outline=OUTLINE)            # the roof
        d.rectangle([cx + 30, 30, cx + 46, 58], fill=(150, 90, 70, 255), outline=OUTLINE, width=3)               # chimney
        d.line([(cx - 66, 128), (cx + 66, 128)], fill=tuple(int(v * 0.8) for v in wall) + (255,), width=3)
        lit = (252, 222, 110, 255)
        who = rnd.randint(0, 3)
        for k, (wx, wy) in enumerate(((cx - 42, 92), (cx + 22, 92), (cx - 42, 142), (cx + 22, 142))):
            d.rectangle([wx, wy, wx + 22, wy + 24], fill=lit, outline=OUTLINE, width=3)
            d.line([(wx + 11, wy), (wx + 11, wy + 24)], fill=OUTLINE, width=2); d.line([(wx, wy + 12), (wx + 22, wy + 12)], fill=OUTLINE, width=2)
            if k == who:
                d.ellipse([wx + 4, wy + 3, wx + 10, wy + 9], fill=(60, 44, 40, 255))
                d.rectangle([wx + 3, wy + 9, wx + 10, wy + 12], fill=(60, 44, 40, 255))
        dx = cx - 8 if who < 2 else cx - 8
        d.rectangle([dx - 2, 150, dx + 14, 180], fill=(90, 120, 170, 255), outline=OUTLINE, width=3)             # the door
        d.ellipse([dx + 8, 164, dx + 12, 168], fill=(220, 180, 80, 255))
        d.line([(cx - 72, 182), (cx + 72, 182)], fill=OUTLINE, width=4)
    elif kind == 'FortuneTeller':
        # round 827: a penny-arcade fortune machine front-on: a tall dark red cabinet with gilt trim, a glass case on top
        # with a brass octopus in it holding a card, a coin slot and a card chute below, a lit sign across the top
        cx = 100 + rnd.randint(-4, 4)
        red = rnd.choice([(120, 28, 36), (90, 30, 60), (40, 70, 60)])
        gilt, brass = (226, 186, 90, 255), (200, 160, 70, 255)
        d.rectangle([cx - 50, 108, cx + 50, 186], fill=red + (255,), outline=OUTLINE, width=4)                 # cabinet
        d.rectangle([cx - 42, 116, cx + 42, 178], outline=gilt, width=3)
        d.rectangle([cx - 8, 126, cx + 8, 132], fill=OUTLINE)                                                   # coin slot
        d.rectangle([cx - 20, 150, cx + 20, 162], fill=(40, 30, 30, 255), outline=gilt, width=2)                # card chute
        d.rectangle([cx - 54, 30, cx + 54, 110], fill=(170, 210, 220, 90), outline=OUTLINE, width=4)            # glass case
        d.line([(cx - 40, 38), (cx - 26, 64)], fill=(255, 255, 255, 140), width=4)
        d.ellipse([cx - 22, 44, cx + 22, 80], fill=brass, outline=OUTLINE, width=3)                             # the octopus
        d.ellipse([cx - 12, 56, cx - 4, 64], fill=(250, 240, 210, 255), outline=OUTLINE, width=1); d.ellipse([cx + 4, 56, cx + 12, 64], fill=(250, 240, 210, 255), outline=OUTLINE, width=1)
        d.ellipse([cx - 10, 58, cx - 6, 62], fill=OUTLINE); d.ellipse([cx + 6, 58, cx + 10, 62], fill=OUTLINE)
        for k in range(6):
            x0 = cx - 18 + k * 7
            d.arc([x0 - 8, 74, x0 + 8, 104], 90 if k % 2 else 270, 270 if k % 2 else 90, fill=brass, width=5)
        d.rectangle([cx + 22, 78, cx + 36, 96], fill=(250, 244, 226, 255), outline=OUTLINE, width=2)            # a card
        d.line([(cx + 14, 76), (cx + 24, 84)], fill=brass, width=5)
        d.rectangle([cx - 58, 14, cx + 58, 32], fill=red + (255,), outline=OUTLINE, width=4)                    # sign
        for k in range(9): d.ellipse([cx - 50 + k * 12, 19, cx - 44 + k * 12, 25], fill=(252, 226, 120, 255))
    elif kind == 'BakersOven':
        # round 830: a brick baker's oven front-on: a domed brick front, an arched iron door half open with the inside
        # glowing orange, loaves on a peel stuck in the mouth, a chimney, a little shelf of loaves below
        cx = 100 + rnd.randint(-4, 4)
        brick = rnd.choice([(170, 74, 52), (150, 70, 56), (184, 96, 64)])
        mortar = (220, 200, 176, 255)
        d.rectangle([cx + 30, 20, cx + 50, 60], fill=brick + (255,), outline=OUTLINE, width=3)                 # chimney
        d.pieslice([cx - 78, 30, cx + 78, 190], 180, 360, fill=brick + (255,), outline=OUTLINE, width=4)      # dome
        d.rectangle([cx - 78, 108, cx + 78, 178], fill=brick + (255,), outline=OUTLINE, width=4)               # base
        for y in range(42, 178, 14):                                                                           # brick courses
            hw = 74 if y >= 110 else int(78 * max(0.0, 1 - ((110 - y) / 80.0) ** 2) ** 0.5) - 4
            if hw > 4: d.line([(cx - hw, y), (cx + hw, y)], fill=mortar, width=2)
        d.pieslice([cx - 40, 74, cx + 40, 150], 180, 360, fill=(40, 30, 28, 255), outline=OUTLINE, width=4)   # mouth
        d.rectangle([cx - 40, 112, cx + 40, 132], fill=(40, 30, 28, 255))
        d.pieslice([cx - 30, 84, cx + 30, 140], 180, 360, fill=(250, 150, 50, 255))                            # glow
        d.rectangle([cx - 30, 112, cx + 30, 128], fill=(250, 150, 50, 255))
        d.ellipse([cx - 22, 100, cx + 22, 124], fill=(240, 200, 90, 200))
        d.ellipse([cx - 18, 108, cx + 10, 124], fill=(200, 130, 60, 255), outline=OUTLINE, width=2)           # a loaf inside
        d.line([(cx - 12, 112), (cx + 2, 118)], fill=(240, 200, 140, 255), width=2)
        d.rectangle([cx - 46, 132, cx + 46, 140], fill=(60, 60, 64, 255), outline=OUTLINE, width=2)            # iron sill
        d.rectangle([cx - 70, 156, cx + 70, 164], fill=(120, 84, 50, 255), outline=OUTLINE, width=2)           # shelf
        for k in range(4):
            x = cx - 54 + k * 36
            d.ellipse([x - 14, 144, x + 14, 158], fill=(206, 140, 66, 255), outline=OUTLINE, width=2)
            d.line([(x - 6, 148), (x + 6, 152)], fill=(240, 206, 150, 255), width=2)
    elif kind == 'PortraitCamera':
        # round 840: a big wooden studio camera on a wooden tripod, three-quarter view: a box at the back with a black
        # cloth draped over it, leather bellows folded out in front, a brass lens barrel with a dark glass, three legs
        cx = 100 + rnd.randint(-4, 4)
        wood = rnd.choice([(150, 96, 56), (126, 80, 48), (170, 116, 70)]); dark = tuple(int(v * 0.65) for v in wood)
        brass = (214, 172, 80, 255)
        for (x0, x1) in ((cx, cx - 52), (cx, cx + 52), (cx + 6, cx + 14)):                                     # tripod legs
            d.line([(x0, 108), (x1, 190)], fill=dark + (255,), width=9)
            d.line([(x0, 108), (x1, 190)], fill=OUTLINE, width=2)
        d.rectangle([cx - 26, 100, cx + 26, 112], fill=wood + (255,), outline=OUTLINE, width=3)                 # tripod head
        d.rectangle([cx + 4, 34, cx + 62, 104], fill=wood + (255,), outline=OUTLINE, width=4)                   # the box
        d.polygon([(cx + 2, 28), (cx + 70, 30), (cx + 74, 96), (cx + 60, 118), (cx + 40, 100), (cx + 20, 120), (cx + 2, 100)], fill=(24, 24, 28, 255), outline=OUTLINE)   # black cloth
        for k in range(3): d.line([(cx + 20 + k * 16, 34), (cx + 18 + k * 18, 108)], fill=(54, 54, 60, 255), width=2)
        for k in range(5):                                                                                      # bellows
            x = cx - 6 - k * 10; h = 30 - k * 3
            d.rectangle([x - 8, 68 - h, x + 2, 68 + h], fill=(60, 36, 30, 255) if k % 2 else (84, 50, 40, 255), outline=OUTLINE, width=2)
        d.rectangle([cx - 64, 46, cx - 54, 90], fill=wood + (255,), outline=OUTLINE, width=3)                  # lens board
        d.rectangle([cx - 82, 58, cx - 62, 78], fill=brass, outline=OUTLINE, width=3)                          # lens barrel
        d.ellipse([cx - 92, 56, cx - 74, 80], fill=brass, outline=OUTLINE, width=3)
        d.ellipse([cx - 88, 60, cx - 78, 76], fill=(30, 40, 60, 255))
        d.ellipse([cx - 86, 62, cx - 82, 66], fill=(200, 220, 255, 255))
        d.rectangle([cx - 60, 92, cx + 62, 100], fill=dark + (255,), outline=OUTLINE, width=2)                  # the rail
    elif kind == 'FrontDesk':
        # round 850: a mahogany hotel front desk front-on, a brass bell on top, an open register, and behind it a board
        # of brass room keys on hooks, a few hooks empty
        cx = 100 + rnd.randint(-4, 4)
        wood = rnd.choice([(110, 46, 30), (124, 56, 36), (96, 40, 28)]); dark = tuple(int(v * 0.7) for v in wood)
        brass = (220, 180, 80, 255)
        d.rectangle([cx - 70, 18, cx + 70, 92], fill=dark + (255,), outline=OUTLINE, width=4)                   # key board
        empty = set(rnd.sample(range(15), 4))
        for k in range(15):
            x = cx - 56 + (k % 5) * 28; y = 32 + (k // 5) * 20
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=brass, outline=OUTLINE)                                 # hook
            if k in empty: continue
            d.line([(x, y), (x, y + 8)], fill=brass, width=2)
            d.polygon([(x - 5, y + 8), (x + 5, y + 8), (x + 4, y + 16), (x - 4, y + 16)], fill=brass, outline=OUTLINE)   # fob
        d.rectangle([cx - 88, 96, cx + 88, 186], fill=wood + (255,), outline=OUTLINE, width=4)                  # the desk
        d.rectangle([cx - 92, 90, cx + 92, 102], fill=dark + (255,), outline=OUTLINE, width=3)                  # top
        for k in range(3): d.rectangle([cx - 76 + k * 54, 112, cx - 34 + k * 54, 174], outline=dark + (255,), width=4)   # panels
        d.polygon([(cx - 50, 90), (cx - 10, 84), (cx - 10, 92), (cx - 50, 96)], fill=(240, 232, 210, 255), outline=OUTLINE)   # register
        d.polygon([(cx - 10, 84), (cx + 28, 88), (cx + 28, 96), (cx - 10, 92)], fill=(232, 224, 200, 255), outline=OUTLINE)
        d.pieslice([cx + 42, 70, cx + 70, 98], 180, 360, fill=brass, outline=OUTLINE, width=3)                  # the bell
        d.rectangle([cx + 40, 84, cx + 72, 90], fill=(180, 140, 60, 255), outline=OUTLINE, width=2)
        d.ellipse([cx + 53, 64, cx + 59, 70], fill=brass, outline=OUTLINE)
    elif kind == 'SkateHire':
        # round 860: a low wooden skate-hire counter front-on with a painted sign, and behind it pigeonholes of
        # roller skates, laces trailing, a few holes empty
        cx = 100 + rnd.randint(-4, 4)
        wood = rnd.choice([(150, 110, 70), (138, 98, 60), (160, 120, 78)]); dark = tuple(int(v * 0.65) for v in wood)
        d.rectangle([cx - 76, 14, cx + 76, 98], fill=dark + (255,), outline=OUTLINE, width=4)                   # pigeonholes
        empty = set(rnd.sample(range(12), 3))
        cols = [(240, 236, 226), (196, 40, 52), (40, 40, 44), (230, 200, 210), (120, 70, 40)]
        for k in range(12):
            x = cx - 66 + (k % 4) * 34; y = 20 + (k // 4) * 26
            d.rectangle([x, y, x + 30, y + 22], fill=tuple(int(v * 0.8) for v in dark) + (255,), outline=OUTLINE, width=2)
            if k in empty: continue
            c = rnd.choice(cols) + (255,)
            d.polygon([(x + 4, y + 4), (x + 12, y + 4), (x + 12, y + 14), (x + 26, y + 14), (x + 26, y + 18), (x + 4, y + 18)], fill=c, outline=OUTLINE)   # a boot
            d.ellipse([x + 6, y + 17, x + 11, y + 22], fill=(90, 90, 96, 255), outline=OUTLINE)                   # wheels
            d.ellipse([x + 19, y + 17, x + 24, y + 22], fill=(90, 90, 96, 255), outline=OUTLINE)
            d.line([(x + 10, y + 6), (x + 14, y + 24)], fill=(250, 250, 250, 255), width=1)                       # a lace
        d.rectangle([cx - 90, 100, cx + 90, 186], fill=wood + (255,), outline=OUTLINE, width=4)                 # the counter
        d.rectangle([cx - 94, 94, cx + 94, 106], fill=dark + (255,), outline=OUTLINE, width=3)
        d.rectangle([cx - 58, 120, cx + 58, 150], fill=(232, 220, 188, 255), outline=OUTLINE, width=3)          # the sign
        d.text((cx - 28, 129), "SKATE HIRE", fill=(170, 40, 40, 255))
        for k in range(5): d.line([(cx - 86, 160 + k * 5), (cx + 86, 160 + k * 5)], fill=dark + (120,), width=1)
    elif kind == 'IceCreamCounter':
        # round 870: a long marble ice-cream counter front-on with a curved glass front, a row of tubs of ice cream
        # in colours nobody has names for, a scoop in a jug, and a stack of wafer cones
        cx = 100 + rnd.randint(-4, 4)
        marble = (232, 228, 222); vein = (190, 186, 196)
        d.rectangle([cx - 92, 96, cx + 92, 186], fill=marble + (255,), outline=OUTLINE, width=4)               # the counter
        for k in range(5):
            x = cx - 80 + rnd.randint(0, 160); d.line([(x, 100), (x + rnd.randint(-30, 30), 182)], fill=vein + (255,), width=2)
        d.rectangle([cx - 96, 90, cx + 96, 100], fill=(60, 60, 64, 255), outline=OUTLINE, width=3)
        d.chord([cx - 88, 30, cx + 88, 150], 180, 360, fill=(200, 230, 240, 90), outline=OUTLINE, width=3)    # glass
        cols = [(250, 180, 200), (190, 240, 210), (250, 240, 170), (200, 180, 250), (250, 210, 160), (170, 220, 250), (240, 160, 230), (230, 250, 200)]
        rnd.shuffle(cols)
        for k in range(6):
            x = cx - 72 + k * 25
            d.rectangle([x, 70, x + 20, 92], fill=(120, 120, 130, 255), outline=OUTLINE, width=2)               # tub
            d.ellipse([x - 1, 60, x + 21, 80], fill=cols[k] + (255,), outline=OUTLINE, width=2)                # the ice cream
        d.rectangle([cx + 66, 56, cx + 80, 90], fill=(210, 230, 240, 200), outline=OUTLINE, width=2)            # jug
        d.line([(cx + 72, 50), (cx + 76, 70)], fill=(180, 180, 190, 255), width=3); d.ellipse([cx + 68, 44, cx + 78, 54], fill=(200, 200, 210, 255), outline=OUTLINE)
        for k in range(4): d.polygon([(cx - 92, 82 - k * 6), (cx - 78, 82 - k * 6), (cx - 85, 98 - k * 6)], fill=(216, 170, 100, 255), outline=OUTLINE)   # cones
    elif kind == 'BarberChair':
        # round 880: a barber's chair of cracked red leather on a chrome pedestal with a footrest, tipped back a little,
        # and beside it a red-and-white striped pole in a glass case with a brass cap
        cx = 92 + rnd.randint(-4, 4)
        red = (176, 40, 40); chrome = (200, 206, 216)
        d.ellipse([cx - 40, 172, cx + 40, 188], fill=(150, 156, 168, 255), outline=OUTLINE, width=3)          # the base
        d.rectangle([cx - 8, 130, cx + 8, 180], fill=chrome + (255,), outline=OUTLINE, width=3)               # pedestal
        d.rounded_rectangle([cx - 44, 110, cx + 40, 138], 10, fill=red + (255,), outline=OUTLINE, width=4)    # the seat
        d.polygon([(cx + 22, 112), (cx + 50, 40), (cx + 74, 46), (cx + 46, 118)], fill=red + (255,), outline=OUTLINE)   # back, tipped
        d.rounded_rectangle([cx + 52, 26, cx + 80, 44], 6, fill=(220, 220, 214, 255), outline=OUTLINE, width=3)   # headrest
        for (ax, ay) in ((cx - 40, 100), (cx + 14, 100)):
            d.rectangle([ax, ay, ax + 26, ay + 10], fill=chrome + (255,), outline=OUTLINE, width=2)           # arms
        d.polygon([(cx - 44, 130), (cx - 76, 160), (cx - 62, 166), (cx - 34, 136)], fill=chrome + (255,), outline=OUTLINE)   # footrest
        for k in range(4):
            x = cx - 30 + rnd.randint(0, 60); d.line([(x, 114), (x + rnd.randint(-8, 8), 134)], fill=(120, 30, 30, 255), width=1)   # cracks
        px = 170
        d.rectangle([px - 10, 50, px + 10, 170], fill=(250, 250, 250, 255), outline=OUTLINE, width=3)          # the pole
        for k in range(8):
            y = 50 + k * 15; d.polygon([(px - 10, y + 10), (px + 10, y), (px + 10, y + 7), (px - 10, y + 17)], fill=(200, 40, 40, 255))
        d.rectangle([px - 10, 50, px + 10, 170], outline=OUTLINE, width=3)
        d.ellipse([px - 12, 38, px + 12, 56], fill=(214, 172, 80, 255), outline=OUTLINE, width=3)              # brass caps
        d.ellipse([px - 12, 164, px + 12, 180], fill=(214, 172, 80, 255), outline=OUTLINE, width=3)
    elif kind == 'DispensingCounter':
        # round 890: a dark wooden dispensing counter front-on, a brass bell and a white pestle and mortar on it, and
        # behind it a wall of little drawers with porcelain labels, and two carboys of coloured water at the ends
        cx = 100 + rnd.randint(-4, 4)
        wood = (92, 58, 36); dark = (60, 36, 22)
        d.rectangle([cx - 86, 20, cx + 86, 100], fill=dark + (255,), outline=OUTLINE, width=3)                 # the drawers
        for r in range(4):
            for c in range(7):
                x = cx - 80 + c * 23; y = 26 + r * 18
                d.rectangle([x, y, x + 20, y + 15], fill=wood + (255,), outline=OUTLINE, width=1)
                d.rectangle([x + 5, y + 4, x + 15, y + 9], fill=(240, 236, 226, 255))                        # label
                d.ellipse([x + 8, y + 10, x + 12, y + 14], fill=(214, 172, 80, 255))                          # knob
        d.rectangle([cx - 92, 100, cx + 92, 182], fill=wood + (255,), outline=OUTLINE, width=4)                # the counter
        d.rectangle([cx - 96, 94, cx + 96, 104], fill=dark + (255,), outline=OUTLINE, width=3)
        for k in range(3): d.rectangle([cx - 80 + k * 56, 114, cx - 36 + k * 56, 170], outline=dark + (255,), width=3)   # panels
        d.ellipse([cx - 60, 80, cx - 40, 96], fill=(214, 172, 80, 255), outline=OUTLINE, width=2)               # the bell
        d.ellipse([cx - 53, 74, cx - 47, 80], fill=(214, 172, 80, 255), outline=OUTLINE)
        d.chord([cx + 10, 74, cx + 44, 104], 0, 180, fill=(240, 238, 232, 255), outline=OUTLINE, width=2)      # mortar
        d.line([(cx + 30, 86), (cx + 46, 66)], fill=(240, 238, 232, 255), width=6); d.line([(cx + 30, 86), (cx + 46, 66)], fill=OUTLINE, width=1)
        cols = [(60, 200, 110), (210, 50, 60), (60, 100, 220)]
        rnd.shuffle(cols)
        for (bx, c) in ((cx - 92, cols[0]), (cx + 70, cols[1])):
            d.ellipse([bx, 48, bx + 24, 92], fill=c + (200,), outline=OUTLINE, width=2)                         # carboys
            d.rectangle([bx + 8, 38, bx + 16, 50], fill=c + (200,), outline=OUTLINE)
            d.ellipse([bx + 5, 56, bx + 11, 66], fill=(255, 255, 255, 160))
    elif kind == 'CuttingTable':
        # round 900: a tailor's long cutting table seen from above, a length of cloth half unrolled off its bolt across
        # it with chalk lines on the cloth, a pair of shears, a cake of tailor's chalk and a yellow tape measure curling
        wood = (176, 128, 72); dark = (120, 82, 44)
        d.rectangle([14, 50, 186, 158], fill=wood + (255,), outline=OUTLINE, width=4)
        for k in range(5): d.line([(18, 70 + k * 20), (182, 70 + k * 20)], fill=dark + (255,), width=1)          # boards
        cols = [(70, 80, 120), (120, 60, 60), (90, 100, 80), (150, 140, 120), (60, 60, 64)]
        c = rnd.choice(cols); cd = tuple(int(v * 0.7) for v in c)
        d.rectangle([24, 62, 126, 146], fill=c + (255,), outline=OUTLINE, width=3)                               # the cloth
        d.ellipse([112, 58, 140, 150], fill=cd + (255,), outline=OUTLINE, width=3)                               # the bolt
        d.ellipse([120, 96, 132, 112], fill=dark + (255,), outline=OUTLINE, width=1)
        for k in range(rnd.randint(2, 3)):
            y = rnd.randint(74, 132)
            d.line([(30, y), (106, y + rnd.randint(-8, 8))], fill=(240, 244, 250, 220), width=2)               # chalk lines
        sx = rnd.randint(140, 152)
        d.line([(sx, 66), (sx + 22, 128)], fill=(200, 206, 214, 255), width=5)                                   # the shears
        d.line([(sx + 18, 66), (sx - 2, 128)], fill=(180, 186, 196, 255), width=5)
        d.ellipse([sx + 14, 126, sx + 32, 144], outline=OUTLINE, width=4); d.ellipse([sx - 12, 126, sx + 6, 144], outline=OUTLINE, width=4)
        d.polygon([(40, 150), (58, 150), (49, 138)], fill=(130, 170, 230, 255), outline=OUTLINE)                  # chalk
        wave = [0, 6, 8, 4, -2, -7, -7, -3, 3, 7, 7, 2, -4, -8, -6, -1]
        pts = [(70 + k * 6, 152 + wave[k]) for k in range(16)]
        d.line(pts, fill=(232, 200, 60, 255), width=5)                                                           # tape measure
    elif kind == 'TailorsDummy':
        # round 904: a tailor's dummy, a headless padded torso on a turned wooden stand with three feet, wearing half a
        # jacket with the white tacking stitches still in, and a tape measure round its neck
        cx = 100 + rnd.randint(-4, 4)
        cols = [(70, 80, 120), (110, 60, 56), (84, 96, 74), (150, 138, 116), (64, 64, 70)]
        c = rnd.choice(cols); cd = tuple(int(v * 0.7) for v in c)
        wood = (150, 104, 60)
        d.line([(cx, 128), (cx, 176)], fill=wood + (255,), width=8); d.line([(cx, 128), (cx, 176)], fill=OUTLINE, width=1)
        for dx in (-30, 0, 30): d.line([(cx, 176), (cx + dx, 190)], fill=wood + (255,), width=6)               # the feet
        d.ellipse([cx - 8, 10, cx + 8, 26], fill=wood + (255,), outline=OUTLINE, width=2)                       # the knob
        d.polygon([(cx - 40, 30), (cx + 40, 30), (cx + 46, 60), (cx + 30, 92), (cx + 36, 130), (cx - 36, 130), (cx - 30, 92), (cx - 46, 60)],
                  fill=(222, 208, 176, 255), outline=OUTLINE)                                                     # the linen body
        side = rnd.choice((-1, 1))
        d.polygon([(cx, 34), (cx + side * 40, 30), (cx + side * 46, 60), (cx + side * 30, 92), (cx + side * 36, 132), (cx, 132)], fill=c + (255,), outline=OUTLINE)   # half a jacket
        d.line([(cx + side * 6, 36), (cx + side * 14, 80)], fill=cd + (255,), width=3)                            # lapel
        for k in range(8): d.line([(cx + side * 3, 40 + k * 12), (cx + side * 3, 46 + k * 12)], fill=(250, 250, 250, 255), width=2)   # tacking
        for k in range(3): d.ellipse([cx + side * 10 - 3, 92 + k * 12, cx + side * 10 + 3, 98 + k * 12], fill=(220, 200, 120, 255))
        d.line([(cx - 22, 30), (cx - 12, 70), (cx - 8, 78)], fill=(232, 200, 60, 255), width=4)                   # tape measure
        d.line([(cx + 22, 30), (cx + 12, 70), (cx + 8, 82)], fill=(232, 200, 60, 255), width=4)
    elif kind == 'Bandstand':
        # round 910: a round cast-iron bandstand front-on: a stone base with steps, slender iron columns, a striped
        # conical roof with a weathervane, and inside a music stand or two with sheet music on them
        cx = 100 + rnd.randint(-3, 3)
        stripe = rnd.choice([(196, 48, 52), (40, 96, 60), (48, 70, 140)])
        cream = (240, 232, 210); iron = (40, 60, 52)
        d.rectangle([cx - 80, 150, cx + 80, 182], fill=(196, 190, 176, 255), outline=OUTLINE, width=3)            # base
        d.rectangle([cx - 24, 176, cx + 24, 192], fill=(176, 170, 156, 255), outline=OUTLINE, width=2)            # steps
        d.line([(cx - 76, 146), (cx + 76, 146)], fill=iron + (255,), width=4)                                      # rail
        for k in range(9): d.line([(cx - 72 + k * 18, 132), (cx - 72 + k * 18, 150)], fill=iron + (255,), width=2)
        for x in (cx - 70, cx - 24, cx + 24, cx + 70): d.rectangle([x - 3, 70, x + 3, 150], fill=iron + (255,), outline=OUTLINE)   # columns
        n = 8
        for k in range(n):
            x0 = cx - 88 + k * 22; x1 = x0 + 22
            d.polygon([(cx, 18), (x0, 74), (x1, 74)], fill=(stripe if k % 2 == 0 else cream) + (255,))
        d.polygon([(cx, 18), (cx - 88, 74), (cx + 88, 74)], outline=OUTLINE)
        d.line([(cx - 88, 74), (cx + 88, 74)], fill=OUTLINE, width=3)
        for k in range(12): d.chord([cx - 88 + k * 15, 68, cx - 74 + k * 15, 82], 0, 180, fill=stripe + (255,), outline=OUTLINE)   # valance
        d.line([(cx, 4), (cx, 20)], fill=OUTLINE, width=2); d.polygon([(cx, 6), (cx + 14, 10), (cx, 14)], fill=(214, 172, 80, 255), outline=OUTLINE)   # weathervane
        for x in (cx - 40, cx + 34):
            d.line([(x, 112), (x, 144)], fill=OUTLINE, width=2)
            d.polygon([(x - 10, 100), (x + 10, 100), (x + 12, 114), (x - 12, 114)], fill=(250, 248, 240, 255), outline=OUTLINE)
            for r in range(3): d.line([(x - 9, 104 + r * 3), (x + 9, 104 + r * 3)], fill=(60, 60, 60, 255), width=1)
    elif kind == 'Switchboard':
        # round 920: a telephone switchboard front-on: a tall wooden cabinet, an upper panel of brass jacks in rows each
        # with a little lamp over it (some lit amber), a shelf below with plugs on red-brown cords looped down, a
        # headset hung on a hook, and a high stool in front
        cx = 100 + rnd.randint(-3, 3)
        wood = (110, 72, 42); dark = (70, 44, 26)
        d.rectangle([cx - 70, 14, cx + 70, 160], fill=wood + (255,), outline=OUTLINE, width=4)
        d.rectangle([cx - 60, 22, cx + 60, 96], fill=(40, 36, 30, 255), outline=OUTLINE, width=2)                # the panel
        for r in range(4):
            for c in range(9):
                x = cx - 52 + c * 13; y = 30 + r * 17
                lit = rnd.random() < 0.15
                d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=((250, 190, 60, 255) if lit else (90, 80, 60, 255)))    # lamp
                d.ellipse([x - 3, y + 4, x + 3, y + 10], fill=(200, 160, 70, 255), outline=OUTLINE)                  # jack
        d.rectangle([cx - 66, 96, cx + 66, 108], fill=dark + (255,), outline=OUTLINE, width=2)                   # the shelf
        for k in range(6):
            x = cx - 50 + k * 20
            d.ellipse([x - 3, 98, x + 3, 106], fill=(200, 160, 70, 255), outline=OUTLINE)                        # plug
            sag = rnd.randint(14, 34)
            d.arc([x - 8, 104, x + 8, 104 + sag], 0, 180, fill=(150, 64, 48, 255), width=3)                      # cord
        if rnd.random() < 0.6:
            d.arc([cx + 40, 112, cx + 64, 136], 180, 360, fill=(30, 30, 30, 255), width=4)                       # headset
            d.ellipse([cx + 36, 128, cx + 46, 140], fill=(30, 30, 30, 255)); d.ellipse([cx + 58, 128, cx + 68, 140], fill=(30, 30, 30, 255))
        d.rectangle([cx - 14, 164, cx + 14, 170], fill=dark + (255,), outline=OUTLINE, width=2)                  # the stool
        for dx in (-12, 12): d.line([(cx + dx, 170), (cx + dx * 1.4, 194)], fill=dark + (255,), width=4)
    elif kind == 'PrintingPress':
        # round 930: an iron hand press side-on: a heavy arched iron frame with a crowned head, the platen hanging in it,
        # a long bed on rails running out to the right with a forme of type, a tympan frame hinged up, the bar to pull,
        # all rusted, and an ink slab with a roller on a little table at the left
        cx = 92 + rnd.randint(-3, 3)
        iron = (54, 52, 56); rust = (140, 70, 40)
        d.rectangle([cx - 40, 172, cx + 96, 184], fill=iron + (255,), outline=OUTLINE, width=3)                    # the rails
        d.rectangle([cx - 30, 150, cx + 90, 168], fill=(70, 66, 70, 255), outline=OUTLINE, width=3)                # the bed
        d.rectangle([cx + 30, 140, cx + 80, 152], fill=(130, 130, 136, 255), outline=OUTLINE, width=2)             # forme of type
        for k in range(8): d.line([(cx + 34 + k * 6, 142), (cx + 34 + k * 6, 150)], fill=(40, 40, 44, 255), width=2)
        d.line([(cx + 30, 140), (cx + 60, 96)], fill=(200, 190, 160, 255), width=4)                                # tympan, hinged up
        d.line([(cx + 80, 140), (cx + 92, 106)], fill=(200, 190, 160, 255), width=4)
        d.line([(cx + 60, 96), (cx + 92, 106)], fill=(200, 190, 160, 255), width=4)
        d.rectangle([cx - 30, 40, cx - 16, 172], fill=iron + (255,), outline=OUTLINE, width=3)                     # the staple, two cheeks
        d.rectangle([cx + 16, 40, cx + 30, 172], fill=iron + (255,), outline=OUTLINE, width=3)
        d.chord([cx - 34, 14, cx + 34, 66], 180, 360, fill=iron + (255,), outline=OUTLINE, width=3)                # the arched head
        d.polygon([(cx - 10, 22), (cx - 6, 12), (cx, 20), (cx + 6, 12), (cx + 10, 22)], fill=(200, 160, 70, 255), outline=OUTLINE)   # crown
        d.rectangle([cx - 16, 96, cx + 16, 112], fill=(80, 76, 80, 255), outline=OUTLINE, width=2)                 # the platen
        d.line([(cx, 60), (cx, 96)], fill=iron + (255,), width=6)                                                  # the screw
        d.line([(cx + 30, 76), (cx + 70, 60)], fill=iron + (255,), width=6)                                        # the bar
        d.ellipse([cx + 64, 54, cx + 78, 68], fill=(110, 80, 50, 255), outline=OUTLINE, width=2)                   # its wooden grip
        for k in range(rnd.randint(4, 7)):
            x = cx - 26 + rnd.randint(0, 110); y = rnd.randint(30, 170)
            d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=rust + (200,))                                            # rust
        d.rectangle([cx - 80, 128, cx - 44, 136], fill=(90, 60, 36, 255), outline=OUTLINE, width=2)               # ink table
        for dx in (-76, -48): d.line([(cx + dx, 136), (cx + dx, 184)], fill=(90, 60, 36, 255), width=4)
        d.rectangle([cx - 78, 122, cx - 46, 128], fill=(20, 20, 24, 255))                                          # the ink slab
        d.rounded_rectangle([cx - 72, 112, cx - 52, 120], 4, fill=(40, 40, 44, 255), outline=OUTLINE)              # the roller
    elif kind == 'WaxFigure':
        # round 940: a wax figure on a low plinth, front-on: a standing figure in a long coat of some old colour, hands
        # at its sides, a pale wax face gone soft with drips running down it, painted hair, two glass eyes; a brass post
        # with a red velvet rope looped in front of it, and a little white card at its feet
        cx = 100 + rnd.randint(-3, 3)
        coat = rnd.choice([(60, 40, 90), (30, 60, 50), (110, 30, 30), (40, 40, 60), (120, 90, 40)])
        wax = (238, 214, 190); hair = rnd.choice([(60, 40, 24), (30, 26, 24), (180, 150, 90), (200, 200, 200)])
        d.rectangle([cx - 44, 168, cx + 44, 186], fill=(70, 60, 56, 255), outline=OUTLINE, width=3)                 # plinth
        d.polygon([(cx - 26, 70), (cx + 26, 70), (cx + 34, 168), (cx - 34, 168)], fill=coat + (255,), outline=OUTLINE)   # coat
        d.line([(cx, 74), (cx, 166)], fill=tuple(max(0, v - 30) for v in coat) + (255,), width=2)
        for k in range(3): d.ellipse([cx - 3, 92 + k * 18, cx + 3, 98 + k * 18], fill=(200, 170, 80, 255))          # buttons
        for sx in (-1, 1):
            d.polygon([(cx + sx * 26, 72), (cx + sx * 36, 76), (cx + sx * 38, 130), (cx + sx * 30, 130)], fill=coat + (255,), outline=OUTLINE)
            d.ellipse([cx + sx * 34 - 6, 126, cx + sx * 34 + 6, 140], fill=wax + (255,), outline=OUTLINE)             # hands
        d.rectangle([cx - 8, 58, cx + 8, 72], fill=wax + (255,), outline=OUTLINE, width=2)                         # neck
        d.ellipse([cx - 20, 20, cx + 20, 64], fill=wax + (255,), outline=OUTLINE, width=3)                         # face
        d.chord([cx - 21, 16, cx + 21, 50], 180, 360, fill=hair + (255,), outline=OUTLINE)                         # hair
        for ex in (-8, 8): d.ellipse([cx + ex - 4, 36, cx + ex + 4, 42], fill=(250, 250, 250, 255)); d.ellipse([cx + ex - 2, 37, cx + ex + 2, 41], fill=(60, 90, 140, 255))   # glass eyes
        for k in range(rnd.randint(2, 4)):
            x = cx - 14 + rnd.randint(0, 28); y0 = 44 + rnd.randint(0, 10)
            d.line([(x, y0), (x, y0 + rnd.randint(8, 22))], fill=(226, 198, 172, 255), width=3)                    # drips
        d.rectangle([cx - 12, 172, cx + 12, 180], fill=(236, 232, 220, 255), outline=OUTLINE)                      # the card
        px = cx + 56
        d.rectangle([px - 3, 120, px + 3, 186], fill=(200, 160, 70, 255), outline=OUTLINE)                         # brass post
        d.ellipse([px - 6, 114, px + 6, 124], fill=(210, 170, 80, 255), outline=OUTLINE)
        d.arc([px - 60, 112, px, 152], 0, 180, fill=(150, 20, 30, 255), width=5)                                   # velvet rope
    elif kind == 'FireEngine':
        # round 950: an old fire engine side-on: a long red body on four great spoked wheels, a ladder along its back
        # with its end raised, a hose reel at the side, a brass bell and a brass pump at the front gone green, and a
        # book left open on the running board
        cx = 100 + rnd.randint(-3, 3)
        red = rnd.choice([(170, 34, 30), (150, 30, 28), (180, 44, 34)])
        brass = (190, 160, 80); green = (90, 150, 120)
        d.rectangle([cx - 80, 100, cx + 70, 150], fill=red + (255,), outline=OUTLINE, width=4)                     # body
        d.rectangle([cx + 40, 76, cx + 74, 100], fill=red + (255,), outline=OUTLINE, width=3)                      # the cab
        d.rectangle([cx - 76, 106, cx + 66, 112], fill=(220, 190, 90, 255))                                       # gold lining
        d.rectangle([cx - 90, 148, cx + 80, 156], fill=(60, 50, 44, 255), outline=OUTLINE, width=2)               # running board
        d.polygon([(cx - 60, 146), (cx - 40, 146), (cx - 42, 150), (cx - 58, 150)], fill=(236, 230, 210, 255), outline=OUTLINE)   # the day book
        for wx in (cx - 54, cx + 44):
            d.ellipse([wx - 26, 134, wx + 26, 186], fill=(40, 34, 30, 255), outline=OUTLINE, width=3)            # wheel
            d.ellipse([wx - 20, 140, wx + 20, 180], fill=red + (255,))
            for k in range(8):
                a = k * 0.785
                d.line([(wx, 160), (wx + int(18 * [1, .7, 0, -.7, -1, -.7, 0, .7][k]), 160 + int(18 * [0, .7, 1, .7, 0, -.7, -1, -.7][k]))], fill=(40, 34, 30, 255), width=3)
            d.ellipse([wx - 5, 155, wx + 5, 165], fill=brass + (255,), outline=OUTLINE)
        d.line([(cx - 84, 90), (cx + 60, 62)], fill=(150, 110, 70, 255), width=5)                                 # the ladder
        d.line([(cx - 84, 98), (cx + 60, 70)], fill=(150, 110, 70, 255), width=5)
        for k in range(9):
            x = cx - 80 + k * 17; y = 90 - k * 3.4
            d.line([(x, y), (x, y + 8)], fill=(150, 110, 70, 255), width=3)
        d.ellipse([cx - 30, 112, cx + 2, 144], fill=(120, 110, 90, 255), outline=OUTLINE, width=3)                # hose reel
        d.ellipse([cx - 22, 120, cx - 6, 136], fill=(80, 70, 60, 255))
        d.rectangle([cx + 74, 96, cx + 92, 146], fill=green + (255,), outline=OUTLINE, width=3)                   # brass pump, gone green
        d.polygon([(cx + 50, 70), (cx + 62, 70), (cx + 66, 82), (cx + 46, 82)], fill=brass + (255,), outline=OUTLINE)   # the bell
        for k in range(rnd.randint(3, 6)):
            x = cx + 74 + rnd.randint(0, 16); y = 100 + rnd.randint(0, 40)
            d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(140, 200, 170, 220))                                     # verdigris
    elif kind == 'PawnCounter':
        # round 960: a pawnbroker's counter side-on: a dark wooden counter with a brass grille along its top and a little
        # arched window in the grille, the broker's ledger open on it, the three brass balls hanging over it on a bracket,
        # and behind, shelves of pledged things each with a ticket tied on
        cx = 100 + rnd.randint(-3, 3)
        wood = rnd.choice([(92, 58, 36), (80, 50, 32), (100, 64, 40)])
        brass = (200, 164, 80); green = (110, 150, 120)
        d.rectangle([cx - 86, 28, cx + 86, 112], fill=(60, 40, 28, 255), outline=OUTLINE, width=3)                # shelves behind
        for y in (54, 82):
            d.rectangle([cx - 86, y, cx + 86, y + 4], fill=(110, 76, 48, 255))
        for k in range(10):
            x = cx - 78 + k * 17 + rnd.randint(-2, 2); y = 54 if k % 2 == 0 else 82
            h = rnd.randint(10, 20); col = rnd.choice([(170, 160, 140), (140, 90, 60), (200, 170, 90), (90, 100, 120), (160, 60, 50)])
            d.rectangle([x - 6, y - h, x + 6, y], fill=col + (255,), outline=OUTLINE)                             # a pledge
            d.line([(x, y - h), (x + 5, y - h - 6)], fill=(220, 210, 190, 255), width=1)
            d.rectangle([x + 3, y - h - 10, x + 9, y - h - 4], fill=(236, 226, 196, 255), outline=OUTLINE)        # its ticket
        d.rectangle([cx - 90, 110, cx + 90, 186], fill=wood + (255,), outline=OUTLINE, width=4)                   # the counter
        d.rectangle([cx - 90, 106, cx + 90, 116], fill=(120, 82, 54, 255), outline=OUTLINE, width=2)              # its top
        for k in range(7):
            x = cx - 80 + k * 26
            d.rectangle([x - 8, 128, x + 8, 176], outline=(60, 38, 24, 255), width=2)                             # panels
        for k in range(13):
            x = cx - 84 + k * 14
            d.line([(x, 60), (x, 106)], fill=brass + (255,), width=3)                                             # the grille
        d.line([(cx - 86, 62), (cx + 86, 62)], fill=brass + (255,), width=4)
        d.rectangle([cx - 16, 84, cx + 16, 106], fill=(40, 30, 22, 255), outline=brass + (255,), width=3)         # the window
        d.polygon([(cx - 30, 104), (cx + 6, 104), (cx + 2, 110), (cx - 34, 110)], fill=(236, 230, 210, 255), outline=OUTLINE)  # ledger
        d.line([(cx - 14, 104), (cx - 16, 110)], fill=OUTLINE, width=1)
        d.line([(cx + 60, 10), (cx + 60, 22)], fill=(60, 50, 40, 255), width=4)                                   # bracket
        d.line([(cx + 44, 22), (cx + 76, 22)], fill=(60, 50, 40, 255), width=4)
        for bx, by in ((cx + 46, 34), (cx + 74, 34), (cx + 60, 48)):
            d.line([(bx, 22), (bx, by - 8)], fill=(60, 50, 40, 255), width=2)
            d.ellipse([bx - 9, by - 9, bx + 9, by + 9], fill=brass + (255,), outline=OUTLINE, width=2)           # three brass balls
            d.ellipse([bx - 5, by - 6, bx - 1, by - 2], fill=(250, 230, 160, 255))
        for k in range(rnd.randint(3, 6)):
            x = cx - 84 + rnd.randint(0, 168); y = 60 + rnd.randint(0, 44)
            d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=green + (220,))                                           # verdigris
    elif kind == 'BowlingLane':
        # round 970: the head of a bowling lane seen from above and behind, narrowing away: pale maple boards with arrows,
        # a gutter either side, ten pins in a triangle at the far end, a black ball on the near approach, and over it a
        # little scoreboard with a game chalked on it, the last frame empty
        cx = 100 + rnd.randint(-3, 3)
        maple = rnd.choice([(214, 180, 130), (204, 170, 120), (222, 190, 140)])
        d.polygon([(cx - 70, 196), (cx + 70, 196), (cx + 34, 40), (cx - 34, 40)], fill=(60, 60, 66, 255), outline=OUTLINE)   # gutters
        d.polygon([(cx - 56, 196), (cx + 56, 196), (cx + 26, 40), (cx - 26, 40)], fill=maple + (255,), outline=OUTLINE)       # the lane
        for k in range(9):
            fx = cx - 50 + k * 12.5
            d.line([(fx, 196), (cx - 24 + k * 6, 40)], fill=(190, 156, 108, 255), width=1)                     # boards
        for k in range(5):
            ax = cx - 20 + k * 10
            d.polygon([(ax, 128), (ax - 3, 136), (ax + 3, 136)], fill=(150, 60, 50, 255))                       # arrows
        pins = [(0, 0), (-5, -7), (5, -7), (-10, -14), (0, -14), (10, -14), (-15, -21), (-5, -21), (5, -21), (15, -21)]
        for (px, py) in pins:
            x = cx + px; y = 70 + py
            d.ellipse([x - 3, y - 6, x + 3, y + 4], fill=(244, 240, 232, 255), outline=OUTLINE)                  # a pin
            d.line([(x - 2, y - 3), (x + 2, y - 3)], fill=(200, 40, 34, 255), width=1)
        d.ellipse([cx - 14, 160, cx + 14, 188], fill=(26, 26, 32, 255), outline=OUTLINE, width=3)                  # the ball
        for (hx, hy) in ((-4, 168), (4, 168), (0, 176)):
            d.ellipse([cx + hx - 2, hy - 2, cx + hx + 2, hy + 2], fill=(70, 70, 80, 255))
        d.ellipse([cx - 9, 164, cx - 4, 168], fill=(120, 120, 140, 255))
        d.rectangle([cx - 46, 4, cx + 46, 30], fill=(40, 46, 44, 255), outline=(150, 110, 60, 255), width=3)      # scoreboard
        for k in range(10):
            x = cx - 42 + k * 8.4
            d.rectangle([x, 8, x + 8, 26], outline=(220, 220, 210, 255), width=1)
            if k < 9:
                d.line([(x + 2, 14), (x + 6, 14)], fill=(230, 230, 220, 255), width=1)                          # chalk
                d.line([(x + 2, 20), (x + 5, 22)], fill=(230, 230, 220, 255), width=1)
        for k in range(rnd.randint(3, 6)):
            x = cx - 50 + rnd.randint(0, 100); y = 60 + rnd.randint(0, 130)
            d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(120, 140, 120, 160))                                    # weed
    elif kind == 'Slipway':
        # round 1020: the head of a slipway seen from above: two tarred timber ways running down, cross-sleepers, a
        # launching cradle with a small clinker boat on it, chocks, and a name board on a post with a painted name
        cx = 100 + rnd.randint(-4, 4)
        tar = (52, 40, 30); wood = rnd.choice([(150, 110, 70), (140, 100, 62), (160, 120, 78)])
        for k in range(7):
            y = 40 + k * 22
            d.rectangle([cx - 54, y, cx + 54, y + 7], fill=tar + (255,), outline=OUTLINE)                       # sleepers
        for lx in (cx - 40, cx + 30):
            d.rectangle([lx, 28, lx + 10, 192], fill=(84, 64, 44, 255), outline=OUTLINE, width=2)               # the ways
        hull = rnd.choice([(40, 90, 150), (180, 50, 44), (230, 220, 200), (50, 110, 70)])
        d.polygon([(cx, 46), (cx + 26, 76), (cx + 26, 150), (cx, 172), (cx - 26, 150), (cx - 26, 76)], fill=hull + (255,), outline=OUTLINE)   # hull from above
        for k in range(3):
            o = 8 + k * 6
            d.line([(cx - 26 + o, 78), (cx - 26 + o, 148)], fill=tuple(max(0, c - 40) for c in hull) + (255,), width=1)   # clinker strakes
            d.line([(cx + 26 - o, 78), (cx + 26 - o, 148)], fill=tuple(max(0, c - 40) for c in hull) + (255,), width=1)
        d.polygon([(cx, 56), (cx + 18, 80), (cx + 18, 144), (cx, 160), (cx - 18, 144), (cx - 18, 80)], fill=wood + (255,), outline=OUTLINE)   # inside, the boards
        for y in (96, 124):
            d.rectangle([cx - 18, y, cx + 18, y + 6], fill=tuple(max(0, c - 30) for c in wood) + (255,), outline=OUTLINE)   # thwarts
        for y in (70, 160):
            d.polygon([(cx - 34, y), (cx - 26, y - 6), (cx - 26, y + 6)], fill=(200, 170, 110, 255), outline=OUTLINE)       # chocks
            d.polygon([(cx + 34, y), (cx + 26, y - 6), (cx + 26, y + 6)], fill=(200, 170, 110, 255), outline=OUTLINE)
        d.rectangle([cx - 70, 10, cx - 66, 60], fill=(84, 64, 44, 255), outline=OUTLINE)                        # post
        d.rectangle([cx - 92, 12, cx - 44, 28], fill=(236, 226, 200, 255), outline=OUTLINE, width=2)            # name board
        for k in range(5):
            d.rectangle([cx - 88 + k * 9, 17, cx - 83 + k * 9, 23], fill=hull + (255,))                         # the painted name
        for k in range(rnd.randint(3, 6)):
            x = cx - 60 + rnd.randint(0, 120); y = 20 + rnd.randint(0, 170)
            d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(120, 140, 120, 160))                                   # weed
    elif kind == 'Dovecote':
        # round 1110: a racing pigeon loft: a little wooden shed on legs with a sloping felt roof, painted, with a row of
        # nest-box openings, a landing board along the front with the trap's swinging wires above it, a couple of pigeons
        # on the board, and the racing clock in its wooden case on a shelf beside
        paint = rnd.choice([(196, 208, 196), (220, 214, 190), (180, 200, 214)])
        pd = tuple(max(0, c - 50) for c in paint)
        for x in (36, 160):
            d.rectangle([x, 150, x + 8, 190], fill=(96, 70, 48, 255), outline=OUTLINE)                          # legs
        d.rectangle([28, 70, 176, 152], fill=paint + (255,), outline=OUTLINE, width=3)                          # the loft
        for x in range(34, 176, 12):
            d.line([(x, 72), (x, 150)], fill=pd + (255,), width=1)                                              # boarding
        d.polygon([(18, 74), (100, 30), (186, 74)], fill=(54, 50, 48, 255), outline=OUTLINE)                   # felt roof
        for k in range(4):
            x = 44 + k * 34
            d.rectangle([x, 86, x + 20, 108], fill=(30, 26, 22, 255), outline=OUTLINE)                          # nest-box openings
        d.rectangle([20, 126, 184, 134], fill=(130, 96, 60, 255), outline=OUTLINE, width=2)                     # landing board
        for x in range(60, 140, 6):
            d.line([(x, 112), (x, 126)], fill=(170, 170, 176, 255), width=1)                                    # the trap's wires
        d.line([(58, 112), (142, 112)], fill=(110, 110, 116, 255), width=2)
        for k in range(rnd.randint(2, 3)):
            x = 30 + k * 52 + rnd.randint(0, 10)
            body = rnd.choice([(120, 132, 150), (90, 96, 110), (160, 120, 90), (200, 200, 204)])
            d.ellipse([x, 112, x + 18, 126], fill=body + (255,), outline=OUTLINE)                               # a pigeon
            d.ellipse([x + 13, 106, x + 22, 115], fill=body + (255,), outline=OUTLINE)                          # its head
            d.line([(x + 14, 114), (x + 18, 118)], fill=(120, 170, 130, 255), width=2)                          # neck sheen
            d.line([(x + 22, 110), (x + 26, 111)], fill=(220, 180, 120, 255), width=2)                          # beak
        d.rectangle([150, 160, 196, 166], fill=(130, 96, 60, 255), outline=OUTLINE)                             # shelf
        d.rectangle([158, 138, 190, 160], fill=(110, 70, 40, 255), outline=OUTLINE)                             # the racing clock's case
        d.ellipse([164, 142, 184, 158], fill=(236, 230, 210, 255), outline=OUTLINE)                             # its dial
        d.line([(174, 150), (174, 144)], fill=OUTLINE, width=1); d.line([(174, 150), (179, 151)], fill=OUTLINE, width=1)
    elif kind == 'LockGate':
        # round 1100: a canal lock gate seen from the towpath: two stone walls with coping, a pair of heavy timber gates
        # meeting in a shallow V in the dark water, each with a long balance beam reaching back over the towpath, painted
        # black and white at the end, the paddle gear on top with its rack and pawl, and the bow of a painted narrowboat
        # waiting in the pound behind, deep green with a red and cream band
        stone = rnd.choice([(150, 140, 126), (140, 132, 120), (160, 148, 130)])
        oak = rnd.choice([(92, 66, 44), (84, 60, 40), (100, 72, 48)])
        d.rectangle([20, 70, 180, 180], fill=(34, 58, 52, 255))                                                 # the water
        for y in range(84, 176, 14):
            d.line([(30, y), (170, y + rnd.randint(-2, 2))], fill=(54, 84, 74, 255), width=2)                   # ripples
        boat = rnd.choice([(36, 84, 56), (30, 74, 66), (110, 34, 30)])
        d.polygon([(70, 70), (130, 70), (120, 100), (100, 112), (80, 100)], fill=boat + (255,), outline=OUTLINE)   # the boat's bow
        d.line([(76, 80), (124, 80)], fill=(196, 52, 40, 255), width=4); d.line([(78, 86), (122, 86)], fill=(236, 224, 192, 255), width=3)
        d.ellipse([94, 94, 106, 104], fill=(236, 224, 192, 255), outline=OUTLINE)                               # a painted rose
        d.ellipse([97, 96, 103, 102], fill=(196, 52, 40, 255))
        d.rectangle([4, 60, 30, 190], fill=stone + (255,), outline=OUTLINE, width=3)                            # the lock walls
        d.rectangle([170, 60, 196, 190], fill=stone + (255,), outline=OUTLINE, width=3)
        d.rectangle([2, 56, 32, 66], fill=tuple(c + 30 for c in stone) + (255,), outline=OUTLINE, width=2)       # coping
        d.rectangle([168, 56, 198, 66], fill=tuple(c + 30 for c in stone) + (255,), outline=OUTLINE, width=2)
        d.polygon([(30, 112), (100, 126), (100, 176), (30, 166)], fill=oak + (255,), outline=OUTLINE)           # the gates
        d.polygon([(170, 112), (100, 126), (100, 176), (170, 166)], fill=tuple(max(0, c - 14) for c in oak) + (255,), outline=OUTLINE)
        for k in range(1, 4):
            y = 112 + k * 14
            d.line([(32, y), (98, y + 14)], fill=tuple(max(0, c - 30) for c in oak) + (255,), width=2)         # planking
            d.line([(168, y), (102, y + 14)], fill=tuple(max(0, c - 40) for c in oak) + (255,), width=2)
        for s in (-1, 1):                                                                                       # balance beams
            x0 = 100 + s * 6; x1 = 100 + s * 96
            d.line([(x0, 120), (x1, 104)], fill=(28, 28, 30, 255), width=9)
            d.line([(x1 - s * 18, 107), (x1, 104)], fill=(236, 234, 226, 255), width=7)
            d.rectangle([100 + s * 34 - 5, 98, 100 + s * 34 + 5, 116], fill=(40, 40, 44, 255), outline=OUTLINE)  # paddle gear
            d.rectangle([100 + s * 34 - 2, 88, 100 + s * 34 + 2, 100], fill=(70, 70, 76, 255))                   # its rack
        d.line([(100, 124), (100, 178)], fill=OUTLINE, width=3)                                                 # where they meet
    elif kind == 'Skep':
        # round 1090: a beekeeper's bench: a plank on two stone stands with two or three domed straw skeps on it, coiled
        # rope-on-rope of straw with a little arched entrance at the foot of each, and at the end a shelf with jars of
        # honey on it, each with a white label and a cloth cap tied on with string
        straw = rnd.choice([(206, 162, 76), (196, 150, 66), (214, 172, 86)])
        dark = tuple(max(0, c - 56) for c in straw)
        d.rectangle([20, 156, 36, 186], fill=(128, 124, 116, 255), outline=OUTLINE, width=2)                   # stone stands
        d.rectangle([126, 156, 142, 186], fill=(128, 124, 116, 255), outline=OUTLINE, width=2)
        d.rectangle([10, 146, 152, 158], fill=(132, 96, 58, 255), outline=OUTLINE, width=3)                    # the bench
        n = rnd.randint(2, 3)
        for k in range(n):
            cx = 40 + k * (84 // max(1, n - 1)) if n > 1 else 80
            w = rnd.randint(22, 26); h = rnd.randint(52, 62)
            d.pieslice([cx - w, 146 - h, cx + w, 146 + h], 180, 360, fill=straw + (255,), outline=OUTLINE, width=3)  # the dome
            for y in range(146 - h + 8, 144, 7):
                hw = int(w * (1 - ((146 - y) / float(h)) ** 2) ** 0.5) - 3
                if hw > 2: d.line([(cx - hw, y), (cx + hw, y)], fill=dark + (255,), width=2)                    # the coils of straw
            d.pieslice([cx - 7, 132, cx + 7, 150], 180, 360, fill=(30, 22, 12, 255))                             # the entrance
        for k in range(rnd.randint(2, 3)):
            x = 160 + k * 0; y = 172 - k * 30
            if y < 100: break
            d.rectangle([156, y + 22, 196, y + 26], fill=(132, 96, 58, 255), outline=OUTLINE)                  # shelf
            for j in range(2):
                jx = 160 + j * 18
                d.rectangle([jx, y, jx + 14, y + 22], fill=(220, 150, 40, 255), outline=OUTLINE)               # a jar of honey
                d.rectangle([jx + 2, y + 9, jx + 12, y + 16], fill=(250, 248, 240, 255))                      # its label
                d.polygon([(jx - 2, y + 2), (jx + 16, y + 2), (jx + 13, y - 4), (jx + 1, y - 4)], fill=(236, 230, 214, 255), outline=OUTLINE)  # cloth cap
    elif kind == 'RopeCoil':
        # round 1080: a ropewalk peg board: a long oak rail on two posts with stout pegs, and hanging from them coils of
        # new rope made to order, each a different thickness and colour of hemp or manila, each with a brown paper tag
        # tied on with twine; and on the floor beside it a tar kettle on three legs
        oak = rnd.choice([(124, 86, 50), (114, 78, 44), (134, 94, 56)])
        d.rectangle([14, 30, 24, 176], fill=oak + (255,), outline=OUTLINE, width=3)                            # posts
        d.rectangle([176, 30, 186, 176], fill=oak + (255,), outline=OUTLINE, width=3)
        d.rectangle([8, 32, 192, 46], fill=oak + (255,), outline=OUTLINE, width=3)                             # the rail
        ropes = [(200, 172, 104), (176, 146, 86), (214, 190, 132), (150, 120, 74), (188, 160, 110)]
        n = rnd.randint(3, 4)
        for k in range(n):
            x = 40 + k * (124 // max(1, n - 1)) if n > 1 else 100
            col = rnd.choice(ropes); dark = tuple(max(0, c - 50) for c in col)
            w = rnd.randint(16, 22); h = rnd.randint(54, 76); t = rnd.choice([5, 6, 8])
            d.rectangle([x - 3, 36, x + 3, 52], fill=(90, 62, 36, 255), outline=OUTLINE)                       # the peg
            for r in range(0, 3):
                d.ellipse([x - w + r * 2, 48 + r * 3, x + w - r * 2, 48 + h - r * 3], outline=OUTLINE, width=t + 2)
                d.ellipse([x - w + r * 2, 48 + r * 3, x + w - r * 2, 48 + h - r * 3], outline=col + (255,), width=t)
            for y in range(52, 48 + h, 7):
                d.line([(x - w + 2, y), (x - w + 2 + t, y + 4)], fill=dark + (255,), width=1)                  # the lay
            ty = 48 + h - 8
            d.line([(x, 52), (x + 8, ty)], fill=(120, 96, 60, 255), width=1)                                    # twine
            d.polygon([(x + 4, ty), (x + 18, ty - 2), (x + 20, ty + 10), (x + 6, ty + 12)], fill=(196, 160, 112, 255), outline=OUTLINE)  # the tag
        d.ellipse([132, 168, 178, 182], fill=(30, 26, 22, 255), outline=OUTLINE)                               # the tar kettle
        d.rectangle([134, 150, 176, 175], fill=(40, 34, 28, 255))
        d.ellipse([134, 144, 176, 158], fill=(14, 12, 10, 255), outline=OUTLINE, width=2)
        d.line([(134, 152), (134, 175)], fill=OUTLINE, width=2); d.line([(176, 152), (176, 175)], fill=OUTLINE, width=2)
        for lx in (138, 155, 172):
            d.line([(lx, 178), (lx - 2, 194)], fill=(40, 34, 28, 255), width=3)
    elif kind == 'CheesePress':
        # round 1070: a farmhouse cheese press: two oak posts and a crossbeam, an iron screw coming down through it with a
        # turning bar, a heavy board pressing on a round cheese in its cloth on the slate bed, whey running off the spout,
        # and beside it on a slate shelf a stack of cheeses wrapped in cloth with paper labels
        cx = 86 + rnd.randint(-4, 4)
        oak = rnd.choice([(128, 90, 54), (118, 82, 48), (138, 98, 60)])
        slate = (78, 84, 92, 255); cloth = (236, 228, 204, 255); iron = (60, 60, 66, 255)
        d.rectangle([cx - 54, 150, cx + 54, 166], fill=slate, outline=OUTLINE, width=3)                       # slate bed
        d.polygon([(cx + 54, 154), (cx + 70, 160), (cx + 54, 162)], fill=slate, outline=OUTLINE)               # spout
        d.line([(cx + 68, 162), (cx + 68, 190)], fill=(214, 222, 200, 200), width=3)                           # whey running off
        d.rectangle([cx - 54, 30, cx - 40, 152], fill=oak + (255,), outline=OUTLINE, width=3)                  # posts
        d.rectangle([cx + 40, 30, cx + 54, 152], fill=oak + (255,), outline=OUTLINE, width=3)
        d.rectangle([cx - 60, 22, cx + 60, 40], fill=oak + (255,), outline=OUTLINE, width=3)                   # crossbeam
        d.rectangle([cx - 4, 10, cx + 4, 104], fill=iron, outline=OUTLINE)                                     # the screw
        for y in range(44, 102, 8):
            d.line([(cx - 5, y), (cx + 5, y + 4)], fill=(120, 120, 128, 255), width=2)                         # thread
        d.rectangle([cx - 30, 8, cx + 30, 14], fill=iron, outline=OUTLINE)                                     # turning bar
        d.rectangle([cx - 36, 102, cx + 36, 114], fill=oak + (255,), outline=OUTLINE, width=2)                # follower board
        d.ellipse([cx - 32, 112, cx + 32, 126], fill=cloth, outline=OUTLINE, width=2)                          # cheese top
        d.rectangle([cx - 32, 119, cx + 32, 146], fill=cloth)                                                  # cheese in its cloth
        d.ellipse([cx - 32, 140, cx + 32, 152], fill=cloth, outline=OUTLINE, width=2)
        d.line([(cx - 32, 119), (cx - 32, 146)], fill=OUTLINE, width=2); d.line([(cx + 32, 119), (cx + 32, 146)], fill=OUTLINE, width=2)
        for k in range(rnd.randint(2, 3)):
            y = 170 - k * 26; x = cx + 76
            if x + 30 > 199: break
            d.rectangle([x, y, x + 28, y + 22], fill=cloth, outline=OUTLINE)                                    # wrapped cheeses
            d.rectangle([x + 8, y + 8, x + 20, y + 14], fill=(250, 248, 240, 255), outline=(140, 130, 110, 255))  # a paper label
    elif kind == 'Cask':
        # round 1060: a brewery cask lying on its side on a timber stillage, seen from the end and a little above: oak
        # staves, three iron hoops, the head with a brass tap knocked in low and chalk on it, a wooden bung on top, and
        # on the floor beside it a little row of pewter tankards waiting
        cx = 92 + rnd.randint(-4, 4); cy = 104
        oak = rnd.choice([(138, 92, 52), (126, 82, 46), (148, 100, 58)])
        dark = tuple(max(0, c - 44) for c in oak)
        iron = (54, 54, 60, 255)
        d.rectangle([cx - 70, 160, cx + 70, 176], fill=(96, 66, 40, 255), outline=OUTLINE, width=3)          # stillage beam
        d.polygon([(cx - 60, 160), (cx - 44, 132), (cx - 34, 160)], fill=(96, 66, 40, 255), outline=OUTLINE)  # chocks
        d.polygon([(cx + 60, 160), (cx + 44, 132), (cx + 34, 160)], fill=(96, 66, 40, 255), outline=OUTLINE)
        d.ellipse([cx - 66, cy - 66, cx + 66, cy + 66], fill=oak + (255,), outline=OUTLINE, width=3)          # the cask's end, outer
        for r in (64, 56):
            d.ellipse([cx - r, cy - r, cx + r, cy + r], outline=iron, width=4)                                  # end hoops
        d.ellipse([cx - 50, cy - 50, cx + 50, cy + 50], fill=tuple(min(255, c + 16) for c in oak) + (255,), outline=dark + (255,), width=2)   # the head
        for k in range(-3, 4):
            x = cx + k * 14
            hh = int((50 ** 2 - (k * 14) ** 2) ** 0.5)
            d.line([(x, cy - hh), (x, cy + hh)], fill=dark + (255,), width=1)                                  # head boards
        d.rectangle([cx - 6, cy + 22, cx + 6, cy + 34], fill=(200, 160, 70, 255), outline=OUTLINE)              # brass tap
        d.rectangle([cx - 3, cy + 34, cx + 3, cy + 46], fill=(200, 160, 70, 255), outline=OUTLINE)
        d.line([(cx - 10, cy + 26), (cx + 10, cy + 26)], fill=(160, 120, 50, 255), width=3)                    # tap handle
        d.line([(cx - 28, cy - 18), (cx + 4, cy - 18)], fill=(236, 236, 228, 255), width=2)                     # chalk
        d.line([(cx - 24, cy - 8), (cx + 16, cy - 8)], fill=(236, 236, 228, 255), width=2)
        d.ellipse([cx - 8, cy - 74, cx + 8, cy - 62], fill=(170, 130, 80, 255), outline=OUTLINE)                # the bung on top
        for k in range(rnd.randint(2, 4)):
            x = cx + 74 + k * 1 - 4; y = 150 - k * 22
            if x + 18 > 198: break
            d.rectangle([x, y, x + 16, y + 20], fill=(150, 156, 160, 255), outline=OUTLINE)                   # pewter tankards, stacked
            d.arc([x + 12, y + 4, x + 22, y + 14], 270, 90, fill=OUTLINE, width=2)
    elif kind == 'Anvil':
        # round 1050: an anvil on its elm block seen from the side: the horn to the left, the flat face, the heel with
        # its hardy hole, the waist and the feet, on a round sawn block with its rings; a hammer lying across the block
        # and a bunch of slates on a nail on a post, chalked
        cx = 96 + rnd.randint(-4, 4)
        iron = rnd.choice([(58, 60, 66), (50, 52, 58), (66, 68, 74)])
        bright = (170, 176, 186)
        d.rectangle([cx - 34, 120, cx + 34, 188], fill=(120, 84, 52, 255), outline=OUTLINE, width=3)          # elm block
        for y in (136, 156, 176):
            d.arc([cx - 30, y - 6, cx + 30, y + 6], 0, 180, fill=(96, 66, 40, 255), width=2)                    # rings
        d.polygon([(cx - 24, 120), (cx + 24, 120), (cx + 16, 98), (cx - 16, 98)], fill=iron + (255,), outline=OUTLINE)   # feet and waist
        d.polygon([(cx - 76, 70), (cx - 40, 64), (cx + 48, 64), (cx + 48, 98), (cx - 30, 98), (cx - 44, 84)], fill=iron + (255,), outline=OUTLINE)   # body and horn
        d.line([(cx - 40, 65), (cx + 46, 65)], fill=bright + (255,), width=3)                                   # bright face
        d.rectangle([cx + 30, 68, cx + 38, 74], fill=(20, 20, 24, 255))                                         # hardy hole
        d.line([(cx - 20, 116), (cx + 30, 104)], fill=(120, 84, 52, 255), width=4)                              # hammer handle
        d.rectangle([cx + 26, 98, cx + 40, 108], fill=iron + (255,), outline=OUTLINE)                           # hammer head
        d.rectangle([cx + 72, 20, cx + 78, 190], fill=(96, 66, 40, 255), outline=OUTLINE)                       # post
        for k in range(3):
            x = cx + 62 + k * 4; y = 40 + k * 6
            d.rectangle([x, y, x + 24, y + 30], fill=(60, 64, 70, 255), outline=OUTLINE)                        # slates
            d.line([(x + 4, y + 10), (x + 18, y + 10)], fill=(230, 230, 224, 255), width=1)                     # chalk
            d.line([(x + 4, y + 18), (x + 14, y + 18)], fill=(230, 230, 224, 255), width=1)
    elif kind == 'BottleKiln':
        # round 1040: the foot of a bottle kiln seen from the front: the swelling brick bottle with its neck going up out
        # of the picture, iron hoops round it, a bricked-up arched door, a soot-stained spy-hole, and beside it a plank
        # shelf of unfired pots, pale greenware, in a row
        cx = 92 + rnd.randint(-4, 4)
        brick = rnd.choice([(150, 70, 48), (140, 64, 44), (160, 80, 54)])
        dark = tuple(max(0, c - 40) for c in brick)
        d.polygon([(cx - 26, 0), (cx + 26, 0), (cx + 34, 40), (cx + 62, 90), (cx + 66, 186), (cx - 66, 186), (cx - 62, 90), (cx - 34, 40)], fill=brick + (255,), outline=OUTLINE)   # the bottle
        def hw(y):                                                                                              # half-width of the bottle at y
            for (y0, w0), (y1, w1) in (((0, 26), (40, 34)), ((40, 34), (90, 62)), ((90, 62), (186, 66))):
                if y0 <= y <= y1: return w0 + (w1 - w0) * (y - y0) / float(y1 - y0)
            return 66
        for y in range(14, 186, 12):
            w = hw(y) - 2
            d.line([(cx - w, y), (cx + w, y)], fill=dark + (255,), width=1)                                    # brick courses
        for y in (56, 104, 150):
            w = hw(y)
            d.line([(cx - w, y), (cx + w, y)], fill=(60, 60, 64, 255), width=4)                                # iron hoops
        d.rectangle([cx - 72, 184, cx + 72, 194], fill=(90, 80, 74, 255), outline=OUTLINE, width=2)            # plinth
        d.pieslice([cx - 24, 130, cx + 24, 178], 180, 360, fill=(110, 60, 44, 255), outline=OUTLINE)           # arched door
        d.rectangle([cx - 24, 154, cx + 24, 184], fill=(110, 60, 44, 255), outline=OUTLINE)
        for y in range(140, 184, 8):
            d.line([(cx - 22, y), (cx + 22, y)], fill=(80, 40, 30, 255), width=1)                              # bricked up
        d.ellipse([cx + 30, 118, cx + 42, 128], fill=(40, 30, 28, 255), outline=OUTLINE)                       # spy-hole
        d.ellipse([cx + 26, 108, cx + 48, 120], fill=(40, 34, 32, 120))                                         # soot
        d.rectangle([cx + 70, 150, cx + 106, 156], fill=(120, 86, 54, 255), outline=OUTLINE)                   # shelf
        for k in range(3):
            x = cx + 76 + k * 11
            d.polygon([(x - 4, 150), (x + 4, 150), (x + 6, 138), (x + 3, 132), (x - 3, 132), (x - 6, 138)], fill=(206, 190, 168, 255), outline=OUTLINE)   # greenware pots
    elif kind == 'Millstones':
        # round 1030: a pair of millstones seen from above: the grey bed stone, the runner stone on it with its dressed
        # furrows and the eye in the middle, a square wooden hopper over the eye, a trough of meal at the side, and two
        # sacks against it with paper tags on string
        import math
        cx = 96 + rnd.randint(-4, 4); cy = 104 + rnd.randint(-4, 4)
        stone = rnd.choice([(150, 148, 140), (140, 136, 128), (160, 156, 146)])
        d.ellipse([cx - 76, cy - 76, cx + 76, cy + 76], fill=(110, 108, 102, 255), outline=OUTLINE, width=3)   # bed stone
        d.ellipse([cx - 64, cy - 64, cx + 64, cy + 64], fill=stone + (255,), outline=OUTLINE, width=3)          # runner stone
        for k in range(10):
            a = math.radians(k * 36 + rnd.randint(0, 8))
            d.line([(cx + math.cos(a) * 18, cy + math.sin(a) * 18), (cx + math.cos(a + 0.35) * 60, cy + math.sin(a + 0.35) * 60)], fill=tuple(c - 40 for c in stone) + (255,), width=2)   # furrows
        d.rectangle([cx - 22, cy - 22, cx + 22, cy + 22], fill=(150, 110, 66, 255), outline=OUTLINE, width=3)  # hopper
        d.rectangle([cx - 10, cy - 10, cx + 10, cy + 10], fill=(90, 64, 38, 255), outline=OUTLINE, width=2)    # its throat
        d.rectangle([cx - 6, cy - 6, cx + 6, cy + 6], fill=(236, 220, 176, 255))                               # grain in it
        d.rectangle([cx + 62, cy + 30, cx + 96, cy + 52], fill=(120, 88, 52, 255), outline=OUTLINE, width=2)   # trough
        d.rectangle([cx + 66, cy + 34, cx + 92, cy + 48], fill=(244, 238, 224, 255))                           # meal
        for sx, sy in ((22, 168), (52, 176)):
            d.ellipse([sx - 16, sy - 20, sx + 16, sy + 20], fill=(170, 136, 88, 255), outline=OUTLINE, width=2)  # sack
            d.line([(sx - 6, sy - 18), (sx + 6, sy - 18)], fill=(90, 64, 38, 255), width=3)                    # tied neck
            d.line([(sx + 4, sy - 18), (sx + 12, sy - 6)], fill=(60, 50, 40, 255), width=1)                    # string
            d.rectangle([sx + 8, sy - 8, sx + 18, sy], fill=(246, 240, 220, 255), outline=OUTLINE)             # tag
        for k in range(rnd.randint(4, 8)):
            x = cx - 70 + rnd.randint(0, 140); y = cy - 80 + rnd.randint(0, 20)
            d.ellipse([x - 2, y - 1, x + 2, y + 1], fill=(236, 220, 176, 200))                                 # spilled grain
    elif kind == 'PetrolPump':
        # round 1010: a tall old petrol pump seen from the front: a painted body on a plinth, a round dial face, a hose
        # hung up on the side with its nozzle, a little brass card holder with a job card, and on top a glass globe
        import math
        cx = 100 + rnd.randint(-4, 4)
        paint = rnd.choice([(190, 44, 40), (44, 120, 70), (220, 200, 150), (40, 80, 150)])
        dark = tuple(max(0, int(c * 0.65)) for c in paint)
        d.rectangle([cx - 34, 176, cx + 34, 192], fill=(110, 110, 116, 255), outline=OUTLINE, width=2)          # plinth
        d.rounded_rectangle([cx - 26, 70, cx + 26, 178], 6, fill=paint + (255,), outline=OUTLINE, width=3)      # body
        d.rectangle([cx - 22, 150, cx + 22, 170], fill=dark + (255,), outline=OUTLINE, width=2)                 # kick plate
        d.ellipse([cx - 18, 82, cx + 18, 118], fill=(240, 236, 220, 255), outline=OUTLINE, width=3)            # dial face
        for k in range(8):
            a = math.radians(200 + k * 20)
            d.line([(cx + math.cos(a) * 12, 100 + math.sin(a) * 12), (cx + math.cos(a) * 15, 100 + math.sin(a) * 15)], fill=(40, 40, 50, 255), width=2)
        a = math.radians(rnd.randint(210, 330))
        d.line([(cx, 100), (cx + math.cos(a) * 13, 100 + math.sin(a) * 13)], fill=(180, 30, 30, 255), width=2)  # stopped needle
        d.rectangle([cx - 10, 124, cx + 10, 142], fill=(200, 170, 80, 255), outline=OUTLINE, width=2)           # card holder
        d.rectangle([cx - 7, 120, cx + 7, 138], fill=(240, 232, 204, 255), outline=OUTLINE)                     # job card
        d.line([(cx - 4, 126), (cx + 4, 126)], fill=(90, 90, 110, 255)); d.line([(cx - 4, 131), (cx + 4, 131)], fill=(90, 90, 110, 255))
        d.line([(cx + 26, 96), (cx + 44, 110), (cx + 46, 150), (cx + 30, 164)], fill=(30, 30, 34, 255), width=5)   # hose
        d.rectangle([cx + 26, 88, cx + 36, 100], fill=(120, 120, 126, 255), outline=OUTLINE)                    # nozzle, hung up
        d.rectangle([cx - 8, 58, cx + 8, 72], fill=dark + (255,), outline=OUTLINE, width=2)                     # neck
        d.ellipse([cx - 24, 18, cx + 24, 62], fill=(250, 244, 230, 230), outline=OUTLINE, width=3)              # glass globe
        d.rectangle([cx - 22, 34, cx + 22, 46], fill=paint + (230,))                                            # its band
        d.arc([cx - 16, 24, cx + 4, 44], 200, 280, fill=(255, 255, 255, 220), width=3)                          # shine
        for k in range(rnd.randint(3, 6)):
            x = cx - 60 + rnd.randint(0, 120); y = 20 + rnd.randint(0, 170)
            d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(120, 140, 120, 160))                                   # weed
    elif kind == 'Noticeboard':
        # round 1000: a tall oak noticeboard with a glass front and a little gabled top, green baize behind the glass,
        # notices pinned up and curling, a gold-lettered name board across the top
        cx = 100 + rnd.randint(-4, 4)
        oak = rnd.choice([(120, 82, 46), (108, 74, 42), (130, 90, 52)])
        for lx in (cx - 44, cx + 36):
            d.rectangle([lx, 150, lx + 8, 192], fill=oak + (255,), outline=OUTLINE, width=2)                   # posts
        d.polygon([(cx - 56, 40), (cx, 14), (cx + 56, 40)], fill=tuple(max(0, c - 20) for c in oak) + (255,), outline=OUTLINE)   # gable
        d.rectangle([cx - 52, 40, cx + 52, 156], fill=oak + (255,), outline=OUTLINE, width=3)                    # frame
        d.rectangle([cx - 30, 44, cx + 30, 54], fill=(50, 34, 20, 255))                                         # name board
        for k in range(6):
            d.rectangle([cx - 26 + k * 9, 47, cx - 21 + k * 9, 51], fill=(220, 180, 80, 255))                   # gold letters
        d.rectangle([cx - 44, 58, cx + 44, 148], fill=(70, 110, 70, 255), outline=OUTLINE, width=2)              # baize
        cols = [(240, 232, 204), (236, 214, 170), (220, 230, 240), (244, 220, 220), (230, 236, 200)]
        for k in range(rnd.randint(5, 8)):
            x = cx - 40 + rnd.randint(0, 60); y = 62 + rnd.randint(0, 58)
            w = rnd.randint(16, 26); h = rnd.randint(18, 28)
            c = rnd.choice(cols)
            d.polygon([(x, y), (x + w, y + rnd.randint(-2, 2)), (x + w + rnd.randint(-2, 2), y + h), (x, y + h)], fill=c + (255,), outline=OUTLINE)   # a notice
            for ln in range(2):
                d.line([(x + 3, y + 6 + ln * 6), (x + w - 4, y + 6 + ln * 6)], fill=(90, 90, 110, 255), width=1)
            d.ellipse([x + w // 2 - 2, y - 2, x + w // 2 + 2, y + 2], fill=(200, 40, 40, 255))                  # drawing pin
        d.line([(cx - 40, 62), (cx - 10, 140)], fill=(255, 255, 255, 70), width=3)                              # glass shine
        for k in range(rnd.randint(3, 6)):
            x = cx - 60 + rnd.randint(0, 120); y = 20 + rnd.randint(0, 170)
            d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(120, 140, 120, 160))                                   # weed
    elif kind == 'InstrumentScreen':
        # round 990: a white louvred instrument screen on four legs, seen from above and in front: a little pitched roof,
        # a wind vane with an arrow on top, louvres across the front, a barometer dial on its side, a page tucked in
        cx = 100 + rnd.randint(-4, 4)
        white = rnd.choice([(226, 230, 228), (214, 220, 220), (232, 232, 224)])
        leg = (150, 150, 146, 255)
        for lx in (cx - 40, cx + 32):
            d.rectangle([lx, 130, lx + 8, 190], fill=leg, outline=OUTLINE, width=2)                              # legs
        d.rectangle([cx - 46, 60, cx + 46, 136], fill=white + (255,), outline=OUTLINE, width=3)                     # the box
        for k in range(8):
            y = 68 + k * 8
            d.line([(cx - 40, y), (cx + 40, y + 3)], fill=(170, 176, 176, 255), width=2)                          # louvres
        d.polygon([(cx - 54, 62), (cx, 34), (cx + 54, 62)], fill=tuple(max(0, c - 18) for c in white) + (255,), outline=OUTLINE)   # roof
        d.line([(cx, 34), (cx, 8)], fill=(60, 60, 64, 255), width=3)                                              # vane post
        ang = rnd.uniform(0, 6.28)
        import math
        ax, ay = math.cos(ang) * 22, math.sin(ang) * 8
        d.line([(cx - ax, 14 - ay), (cx + ax, 14 + ay)], fill=(40, 40, 44, 255), width=3)                       # the vane
        d.polygon([(cx + ax, 14 + ay), (cx + ax - 7, 14 + ay - 5), (cx + ax - 7, 14 + ay + 5)], fill=(40, 40, 44, 255))
        d.polygon([(cx - ax, 14 - ay), (cx - ax - 6, 14 - ay - 7), (cx - ax + 2, 14 - ay - 2)], fill=(40, 40, 44, 255))
        d.ellipse([cx + 48, 74, cx + 76, 102], fill=(214, 172, 80, 255), outline=OUTLINE, width=2)              # barometer
        d.ellipse([cx + 52, 78, cx + 72, 98], fill=(244, 240, 226, 255))
        na = rnd.uniform(3.6, 5.8)
        d.line([(cx + 62, 88), (cx + 62 + math.cos(na) * 8, 88 + math.sin(na) * 8)], fill=(40, 40, 44, 255), width=2)
        d.polygon([(cx - 30, 112), (cx - 8, 110), (cx - 6, 134), (cx - 28, 136)], fill=(240, 232, 204, 255), outline=OUTLINE)   # the page
        d.line([(cx - 26, 118), (cx - 12, 117)], fill=(90, 90, 120, 255), width=1); d.line([(cx - 26, 124), (cx - 12, 123)], fill=(90, 90, 120, 255), width=1)
        for k in range(rnd.randint(3, 6)):
            x = cx - 60 + rnd.randint(0, 120); y = 20 + rnd.randint(0, 170)
            d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(120, 140, 120, 160))                                     # weed
    elif kind == 'WardBed':
        # round 980: an iron hospital bed seen from above: a pale painted iron frame with round knobs at the corners,
        # white sheets turned down with hospital corners, a pillow, a grey blanket, a locker beside it with a cup, and
        # at its foot a chart on a clip with a line of temperatures that stops
        cx = 100 + rnd.randint(-4, 4)
        iron = rnd.choice([(196, 214, 206), (214, 214, 220), (206, 220, 232)])
        d.rectangle([cx - 46, 26, cx + 46, 176], fill=iron + (255,), outline=OUTLINE, width=3)                    # frame
        for (kx, ky) in ((cx - 46, 26), (cx + 46, 26), (cx - 46, 176), (cx + 46, 176)):
            d.ellipse([kx - 7, ky - 7, kx + 7, ky + 7], fill=(150, 160, 160, 255), outline=OUTLINE, width=2)      # knobs
        d.rectangle([cx - 40, 32, cx + 40, 170], fill=(244, 244, 238, 255), outline=OUTLINE, width=2)            # sheet
        blank = rnd.choice([(150, 160, 170), (170, 150, 140), (140, 160, 150)])
        d.rectangle([cx - 40, 80, cx + 40, 170], fill=blank + (255,), outline=OUTLINE, width=2)                  # blanket
        d.rectangle([cx - 40, 76, cx + 40, 90], fill=(250, 250, 246, 255), outline=OUTLINE, width=2)             # turn-down
        d.rounded_rectangle([cx - 30, 38, cx + 30, 68], 10, fill=(252, 252, 250, 255), outline=OUTLINE, width=2)  # pillow
        d.line([(cx - 20, 52), (cx + 18, 54)], fill=(214, 214, 210, 255), width=2)
        if rnd.random() < 0.5:
            d.rounded_rectangle([cx - 22, 100, cx + 22, 156], 14, fill=tuple(max(0, c - 22) for c in blank) + (255,))   # somebody's shape, gone
        lx = cx + 60
        d.rectangle([lx, 36, lx + 30, 72], fill=(170, 150, 110, 255), outline=OUTLINE, width=2)                  # locker
        d.ellipse([lx + 8, 44, lx + 22, 58], fill=(236, 240, 244, 255), outline=OUTLINE, width=2)                # cup
        d.rectangle([cx - 16, 170, cx + 16, 198], fill=(236, 226, 196, 255), outline=OUTLINE, width=2)           # the chart
        d.rectangle([cx - 6, 166, cx + 6, 172], fill=(150, 150, 156, 255), outline=OUTLINE)                       # clip
        pts = [(cx - 12 + k * 4, 186 + rnd.randint(-5, 5)) for k in range(5)]
        d.line(pts, fill=(190, 40, 40, 255), width=2)                                                             # temperatures, stopping
        for k in range(rnd.randint(3, 6)):
            x = cx - 60 + rnd.randint(0, 120); y = 20 + rnd.randint(0, 170)
            d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(120, 140, 120, 160))                                     # weed
    elif kind == 'Cradle':
        # round 680: a wooden cradle on two rockers, seen from above and a little to the side, a faded blanket in it,
        # and a mobile of three little wooden fish on threads hanging over one end from a curved arm
        cx, cy = 100 + rnd.randint(-6, 6), 112 + rnd.randint(-4, 4)
        wood = rnd.choice([(150, 104, 64), (176, 132, 86), (130, 92, 60)]); dark = tuple(int(v * 0.65) for v in wood)
        blanket = rnd.choice([(170, 190, 200), (210, 180, 190), (200, 200, 160)])
        for ry in (cy + 44, cy - 44):                                                            # the rockers
            d.arc([cx - 78, ry - 20, cx + 78, ry + 14], 10, 170, fill=dark, width=8)
            d.arc([cx - 78, ry - 20, cx + 78, ry + 14], 10, 170, fill=OUTLINE, width=2)
        d.rounded_rectangle([cx - 66, cy - 42, cx + 66, cy + 42], radius=18, fill=wood, outline=OUTLINE, width=4)   # the cot
        d.rounded_rectangle([cx - 54, cy - 30, cx + 54, cy + 30], radius=12, fill=dark)
        d.rounded_rectangle([cx - 46, cy - 24, cx + 40, cy + 24], radius=10, fill=blanket, outline=OUTLINE, width=2)
        for k in range(-36, 40, 12):                                                             # the blanket's folds
            d.line([(cx + k, cy - 20), (cx + k + 4, cy + 20)], fill=tuple(int(v * 0.85) for v in blanket), width=2)
        for x in range(cx - 60, cx + 61, 12):                                                    # the bars round the edge
            d.ellipse([x - 3, cy - 45, x + 3, cy - 39], fill=dark, outline=OUTLINE)
            d.ellipse([x - 3, cy + 39, x + 3, cy + 45], fill=dark, outline=OUTLINE)
        ax, ay = cx + 56, cy - 40                                                                # the mobile's arm
        d.line([(ax, ay), (ax - 6, ay - 54), (ax - 50, ay - 66)], fill=dark, width=5)
        for k, (fx, fy) in enumerate(((ax - 50, ay - 36), (ax - 30, ay - 28), (ax - 12, ay - 40))):
            d.line([(fx, ay - 64 + k * 4), (fx, fy)], fill=(220, 220, 220, 255), width=1)
            col = [(240, 160, 120), (140, 190, 220), (240, 220, 120)][k]
            d.ellipse([fx - 8, fy - 4, fx + 6, fy + 4], fill=col, outline=OUTLINE)
            d.polygon([(fx + 6, fy), (fx + 11, fy - 4), (fx + 11, fy + 4)], fill=col, outline=OUTLINE)
    elif kind == 'DeadLetterDoor':
        # round 1336: a heavy wooden door with a frosted glass panel, DEAD LETTERS in flaking gold on it, a light on
        # behind, bundles of letters stacked dimly against the glass, a brass handle and a keyhole
        cx = 100 + rnd.randint(-3, 3)
        wood = rnd.choice([(96, 62, 40), (84, 56, 38), (108, 72, 46)])
        dk = tuple(int(v * 0.7) for v in wood)
        d.rectangle([cx - 54, 16, cx + 54, 192], fill=dk + (255,), outline=OUTLINE, width=5)                     # the frame
        d.rectangle([cx - 44, 24, cx + 44, 192], fill=wood + (255,), outline=OUTLINE, width=4)                   # the door
        d.rectangle([cx - 34, 34, cx + 34, 104], fill=(214, 220, 200, 255), outline=OUTLINE, width=4)            # frosted glass, lit
        for k in range(7):                                                                                         # bundles behind it
            x = cx - 30 + rnd.randint(0, 50); y = 60 + rnd.randint(0, 36)
            d.rectangle([x, y, x + 14, y + 8], fill=(176, 180, 160, 255))
        d.rectangle([cx - 30, 42, cx + 30, 56], fill=(214, 220, 200, 255))
        for i, ch in enumerate('DEAD'):                                                                            # the gold lettering, as marks
            x = cx - 26 + i * 13
            d.rectangle([x, 44, x + 9, 53], outline=(200, 150, 50, 255), width=2)
        d.line([(cx - 26, 58), (cx + 26, 58)], fill=(200, 150, 50, 255), width=2)
        d.rectangle([cx - 34, 116, cx + 34, 180], outline=dk + (255,), width=4)                                  # the lower panel
        d.ellipse([cx + 24, 108, cx + 36, 120], fill=(222, 176, 80, 255), outline=OUTLINE, width=2)              # the handle
        d.rectangle([cx + 28, 124, cx + 32, 132], fill=OUTLINE)                                                    # the keyhole
    elif kind == 'PostScales':
        # round 1335: the sea's post office's brass parcel scales on a little counter: a flat pan, a dial with a red
        # needle, a stack of weights, and a stamp mudskipper's round stamp stuck to the side
        import math
        cx = 100 + rnd.randint(-4, 4)
        wood = rnd.choice([(120, 82, 50), (104, 70, 44), (134, 92, 58)])
        d.rectangle([cx - 70, 130, cx + 70, 182], fill=wood + (255,), outline=OUTLINE, width=4)                  # the counter
        d.line([(cx - 66, 134), (cx + 66, 134)], fill=tuple(min(255, int(v * 1.3)) for v in wood) + (255,), width=3)
        brass, dk = (222, 176, 80), (160, 116, 40)
        d.rectangle([cx - 44, 112, cx + 20, 130], fill=brass + (255,), outline=OUTLINE, width=4)                 # the base
        d.ellipse([cx - 34, 34, cx + 22, 90], fill=(240, 232, 210, 255), outline=OUTLINE, width=4)                # the dial
        d.ellipse([cx - 38, 30, cx + 26, 94], outline=brass + (255,), width=5)
        d.ellipse([cx - 38, 30, cx + 26, 94], outline=OUTLINE, width=2)
        for k in range(9):
            a = math.pi * (0.8 + 1.4 * k / 8)
            d.line([(cx - 6 + 22 * math.cos(a), 62 + 22 * math.sin(a)), (cx - 6 + 26 * math.cos(a), 62 + 26 * math.sin(a))], fill=OUTLINE, width=2)
        na = math.pi * rnd.uniform(1.2, 1.9)
        d.line([(cx - 6, 62), (cx - 6 + 22 * math.cos(na), 62 + 22 * math.sin(na))], fill=(200, 40, 40, 255), width=3)
        d.ellipse([cx - 9, 59, cx - 3, 65], fill=OUTLINE)
        d.rectangle([cx - 10, 92, cx - 2, 112], fill=dk + (255,), outline=OUTLINE, width=2)                       # the stem
        d.polygon([(cx - 58, 104), (cx + 46, 104), (cx + 36, 114), (cx - 48, 114)], fill=brass + (255,), outline=OUTLINE)   # the pan
        d.line([(cx - 52, 106), (cx + 2, 106)], fill=(250, 224, 150, 255), width=2)
        d.rounded_rectangle([cx - 30, 84, cx + 10, 104], 3, fill=(196, 170, 124, 255), outline=OUTLINE, width=3)  # a parcel on it
        d.line([(cx - 10, 84), (cx - 10, 104)], fill=(120, 90, 60, 255), width=2); d.line([(cx - 30, 94), (cx + 10, 94)], fill=(120, 90, 60, 255), width=2)
        for k, w in enumerate((18, 14, 10)):                                                                      # the weights
            y = 124 - k * 11
            d.rounded_rectangle([cx + 44 - w // 2, y - 10, cx + 44 + w // 2, y], 2, fill=(150, 150, 156, 255), outline=OUTLINE, width=2)
        d.ellipse([cx + 36, 146, cx + 56, 166], fill=(230, 210, 120, 255), outline=OUTLINE, width=2)               # a stamp's frank on the counter
        d.ellipse([cx + 40, 150, cx + 52, 162], outline=(150, 60, 60, 255), width=2)
    elif kind == 'ShellHeap':
        # round 1185: a midden, a low mound of old shells, cockles and whelks and broken clam halves, thrown down
        # by something that ate here for a long time
        import math
        cx, cy = 100, 128
        d.ellipse([cx - 86, cy - 44, cx + 86, cy + 58], fill=(196, 186, 168, 255), outline=OUTLINE, width=5)
        d.ellipse([cx - 60, cy - 64, cx + 62, cy + 20], fill=(214, 204, 186, 255), outline=OUTLINE, width=4)
        tones = [(236, 226, 206), (226, 196, 170), (240, 214, 196), (200, 190, 176), (222, 170, 150), (180, 196, 200)]
        spots = []
        for k in range(26):
            a = rnd.uniform(0, 6.28); r = rnd.uniform(0, 1) ** 0.7
            x = cx + math.cos(a) * r * 74; y = cy - 12 + math.sin(a) * r * 46
            spots.append((y, x))
        for y, x in sorted(spots):                                                   # back to front
            c = rnd.choice(tones); dk = tuple(int(v * 0.72) for v in c)
            t = rnd.random()
            if t < 0.5:                                                              # a cockle: a fan with ribs
                w = rnd.randint(10, 15)
                d.pieslice([x - w, y - w, x + w, y + w], 180, 360, fill=c + (255,), outline=OUTLINE, width=3)
                for j in range(-2, 3):
                    d.line([(x, y), (x + j * w * 0.38, y - w * 0.85)], fill=dk + (255,), width=2)
            elif t < 0.8:                                                            # a whelk: a spiral cone
                w = rnd.randint(8, 12); sg = rnd.choice((-1, 1))
                d.polygon([(x - w, y + w * 0.5), (x + sg * w * 1.8, y - w * 0.2), (x - w, y - w * 0.8)], fill=c + (255,), outline=OUTLINE)
                d.ellipse([x - w * 1.5, y - w * 0.8, x - w * 0.3, y + w * 0.6], fill=c + (255,), outline=OUTLINE, width=2)
                d.arc([x - w * 1.3, y - w * 0.6, x - w * 0.5, y + w * 0.4], 0, 300, fill=dk + (255,), width=2)
            else:                                                                    # a broken clam half, pearly inside
                w = rnd.randint(11, 16)
                d.chord([x - w, y - w * 0.6, x + w, y + w * 0.6], 0, 200, fill=(214, 220, 226, 255), outline=OUTLINE, width=3)
                d.chord([x - w * 0.7, y - w * 0.35, x + w * 0.6, y + w * 0.35], 10, 180, fill=(236, 232, 244, 255))
    return im


def caviar():
    # round 602: two little jars of roe, black (the asphalt sturgeon's) and gold (the egg mother's)
    for name, bead, shine in (('PitCaviar', (26, 24, 30), (120, 120, 140)), ('PitGoldRoe', (232, 170, 40), (255, 240, 170))):
        S = 128
        im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
        rnd = random.Random(602)
        d.rounded_rectangle([30, 46, 98, 112], 12, fill=(210, 230, 236, 120), outline=OUTLINE, width=4)       # the jar
        for k in range(70):
            x, y = rnd.randint(38, 90), rnd.randint(58, 104); r = 5
            d.ellipse([x - r, y - r, x + r, y + r], fill=bead + (255,), outline=(0, 0, 0, 160))
            d.ellipse([x - 2, y - 3, x, y - 1], fill=shine + (255,))
        d.rounded_rectangle([26, 30, 102, 48], 6, fill=(150, 150, 156, 255) if name == 'PitCaviar' else (190, 150, 60, 255), outline=OUTLINE, width=4)   # the lid
        d.line([(34, 36), (94, 36)], fill=(230, 230, 236, 200), width=2)
        im.save(OUT + name + '.png')


def bottle():
    # round 604: a green glass bottle with a cork and a rolled note inside, washed up; round 605: empty, and a reply
    for name, note, cork in (('PitBottle', True, (176, 130, 80)), ('PitBottleEmpty', False, None), ('PitBottleReply', True, (170, 40, 40))):
        S = 128
        im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
        d.rounded_rectangle([22, 42, 86, 98], 16, fill=(70, 140, 100, 170), outline=OUTLINE, width=4)     # the body, lying down
        d.rectangle([84, 58, 108, 80], fill=(70, 140, 100, 170), outline=OUTLINE, width=4)                # the neck
        if cork:
            d.rectangle([106, 60, 118, 78], fill=cork + (255,), outline=OUTLINE, width=3)                 # the cork (sealed red, a reply)
        if note:
            d.rounded_rectangle([34, 58, 78, 82], 8, fill=(236, 222, 186, 255), outline=(120, 100, 70, 255), width=2)   # the rolled note
            d.line([(40, 66), (72, 66)], fill=(150, 130, 100, 255), width=2); d.line([(40, 73), (66, 73)], fill=(150, 130, 100, 255), width=2)
            if name == 'PitBottleReply':
                d.ellipse([50, 64, 62, 76], fill=(170, 40, 40, 255), outline=(90, 20, 20, 255))            # a wax seal on the note
        d.line([(30, 50), (60, 46)], fill=(220, 255, 230, 200), width=3)                                   # a shine on the glass
        d.ellipse([16, 92, 34, 104], fill=(230, 220, 190, 160))                                            # a little sand
        im.save(OUT + name + '.png')


def eggs():
    # a clutch of pit eggs: translucent, each with a dark curl inside
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(4242)
    for k in range(9):
        x, y, r = rnd.randint(30, 98), rnd.randint(34, 98), rnd.randint(13, 18)
        d.ellipse([x - r, y - r, x + r, y + r], fill=(236, 214, 170, 230), outline=OUTLINE, width=3)
        d.ellipse([x - r * 0.6, y - r * 0.6, x + r * 0.2, y + r * 0.2], fill=(250, 240, 214, 200))
        d.arc([x - r * 0.5, y - r * 0.3, x + r * 0.5, y + r * 0.6], 200, 520, fill=(90, 60, 50, 255), width=3)
        d.ellipse([x + r * 0.1, y - r * 0.2, x + r * 0.3, y], fill=(30, 20, 20, 255))
    im.save(OUT + 'PitEggs.png')

def dishes():
    # the three imagined dishes' plates: a slate of sashimi, a bowl of broth, a crowned platter
    import os
    os.makedirs(OUT + 'Dishes', exist_ok=True)
    for k in (1, 2, 3):
        S = 128
        im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
        if k == 1:
            d.rounded_rectangle([14, 40, 114, 92], 10, fill=(70, 78, 86, 255), outline=OUTLINE, width=4)
            for j in range(4):
                x = 26 + j * 21
                d.ellipse([x, 52, x + 20, 80], fill=(236, 150, 140, 255), outline=OUTLINE, width=3)
                d.line([(x + 5, 58), (x + 15, 74)], fill=(250, 210, 200, 255), width=3)
            d.ellipse([90, 46, 104, 58], fill=(140, 220, 160, 255), outline=OUTLINE, width=2)
        elif k == 2:
            d.ellipse([16, 30, 112, 110], fill=(232, 228, 214, 255), outline=OUTLINE, width=4)
            d.ellipse([26, 40, 102, 98], fill=(200, 150, 90, 255))
            d.ellipse([40, 54, 80, 80], fill=(240, 170, 150, 255), outline=OUTLINE, width=3)
            for j in range(5):
                x = 34 + j * 13
                d.line([(x, 46), (x + 8, 92)], fill=(90, 150, 80, 255), width=4)
            d.ellipse([70, 50, 84, 64], fill=(250, 240, 200, 255), outline=OUTLINE, width=2)
        else:
            d.ellipse([8, 56, 120, 116], fill=(40, 44, 56, 255), outline=OUTLINE, width=4)
            d.ellipse([18, 62, 110, 108], fill=(60, 66, 82, 255))
            pts = [(28, 92), (36, 56), (50, 76), (64, 44), (78, 76), (92, 56), (100, 92)]
            d.polygon(pts, fill=(240, 160, 140, 255), outline=OUTLINE, width=3)
            for x in (36, 64, 92):
                y = 56 if x != 64 else 44
                d.ellipse([x - 6, y - 6, x + 6, y + 6], fill=(250, 220, 110, 255), outline=OUTLINE, width=2)
            for j in range(6):
                x = 30 + j * 13
                d.ellipse([x, 96, x + 8, 104], fill=(250, 120, 80, 255))
            d.line([(24, 92), (104, 92)], fill=(90, 150, 80, 255), width=4)
        im.save(OUT + 'Dishes/PitDish' + str(k) + '.png')

# the checkpoint dishes: (texture, vessel, base colour, toppings [(kind, colour)], seed)
CHECKPOINT_DISHES = [
    ('PlantBellSalad', 'bowl', (226, 236, 230), [('bells', (240, 196, 70)), ('ribbons', (150, 230, 230))], 1),
    ('PlantAnemoneSorbet', 'cup', (210, 220, 236), [('scoop', (246, 250, 255)), ('fronds', (190, 220, 250))], 2),
    ('PlantFernRolls', 'slate', (70, 78, 86), [('fernrolls', (24, 22, 30))], 3),          # items round 4: black ink-moss rolls, glowing fern tips, seared
    ('PlantLilyBroth', 'bowl', (232, 228, 214), [('broth', (196, 222, 222)), ('petals', (252, 250, 242)), ('pearls', (200, 206, 218))], 4),   # items round 4: a clear broth, pale petals, silver pearls
    ('PlantLanternFritters', 'board', (176, 130, 84), [('fritters', (220, 170, 90)), ('glow', (150, 250, 200))], 5),
    ('GeneralChowder', 'bowl', (232, 228, 214), [('broth', (236, 222, 196)), ('chunks', (240, 160, 140)), ('fronds', (110, 170, 90))], 6),
    ('GeneralHandRolls', 'slate', (70, 78, 86), [('cones', (40, 44, 60)), ('dots', (240, 150, 140))], 7),
    ('GeneralLayerPlatter', 'board', (176, 130, 84), [('layers', None)], 8),
    ('GeneralHotPot', 'pot', (60, 60, 70), [('broth', (200, 90, 60)), ('chunks', (240, 180, 160)), ('fronds', (110, 170, 90))], 9),
    ('GeneralUnbottomStew', 'bowl', (50, 54, 70), [('broth', (60, 40, 90)), ('chunks', (200, 150, 220)), ('glow', (150, 250, 200))], 10),
    ('GeneralOmakase', 'slate', (40, 44, 56), [('courses', None), ('glow', (250, 220, 120))], 11),
    ('GeneralCuredFillet', 'slate', (70, 78, 86), [('fillet', (246, 170, 140)), ('fronds', (220, 236, 250))], 12),
    ('GeneralWholePit', 'platter', (40, 44, 56), [('feast', None), ('glow', (150, 250, 200))], 13),
    ('GeneralSkewers', 'board', (176, 130, 84), [('fritters', (200, 120, 70)), ('glow', (255, 150, 70))], 14),       # round 1231
    ('GeneralInkDumplings', 'bowl', (232, 228, 214), [('broth', (200, 214, 206)), ('pearls', (36, 34, 50)), ('fronds', (240, 196, 70))], 15),
    ('GeneralConsomme', 'cup', (232, 228, 214), [('broth', (236, 200, 110)), ('petals', (252, 250, 242))], 16),
    ('GeneralMirrorBento', 'slate', (40, 44, 56), [('courses', None), ('pearls', (210, 216, 228)), ('glow', (150, 250, 200))], 17),
]

def checkpoint_dishes():
    import os, random
    os.makedirs(OUT + 'Dishes', exist_ok=True)
    for tex, vessel, base, tops, seed in CHECKPOINT_DISHES:
        rnd = random.Random(seed * 7919)
        S = 128
        im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
        # the vessel, and the area food sits in
        if vessel == 'bowl':
            d.ellipse([14, 30, 114, 112], fill=base + (255,), outline=OUTLINE, width=4); area = [26, 42, 102, 100]
        elif vessel == 'cup':
            d.polygon([(34, 64), (94, 64), (84, 112), (44, 112)], fill=base + (255,), outline=OUTLINE)
            d.line([(34, 64), (94, 64), (84, 112), (44, 112), (34, 64)], fill=OUTLINE, width=4); area = [32, 22, 96, 70]
        elif vessel == 'slate':
            d.rounded_rectangle([10, 40, 118, 96], 10, fill=base + (255,), outline=OUTLINE, width=4); area = [20, 46, 108, 90]
        elif vessel == 'board':
            d.rounded_rectangle([8, 44, 120, 100], 8, fill=base + (255,), outline=OUTLINE, width=4)
            for y in (58, 74, 88): d.line([(16, y), (112, y)], fill=(150, 108, 66, 255), width=2)
            area = [18, 48, 110, 96]
        elif vessel == 'pot':
            d.rounded_rectangle([16, 46, 112, 112], 14, fill=base + (255,), outline=OUTLINE, width=4)
            d.rectangle([6, 58, 18, 68], fill=base + (255,), outline=OUTLINE, width=3); d.rectangle([110, 58, 122, 68], fill=base + (255,), outline=OUTLINE, width=3)
            d.ellipse([20, 36, 108, 64], fill=(30, 30, 36, 255), outline=OUTLINE, width=4); area = [24, 36, 104, 62]
        else:
            d.ellipse([4, 40, 124, 118], fill=base + (255,), outline=OUTLINE, width=4); area = [16, 50, 112, 108]
        x0, y0, x1, y1 = area
        for kind, col in tops:
            c = (col + (255,)) if col else None
            if kind == 'broth':
                d.ellipse(area, fill=c)
            elif kind == 'bells':
                for _ in range(6):
                    x = rnd.randint(x0 + 6, x1 - 22); y = rnd.randint(y0 + 6, y1 - 22)
                    d.pieslice([x, y, x + 18, y + 22], 180, 360, fill=c, outline=OUTLINE, width=2); d.rectangle([x, y + 10, x + 18, y + 13], fill=c, outline=OUTLINE)
            elif kind == 'ribbons':
                for _ in range(5):
                    x = rnd.randint(x0 + 4, x1 - 10); d.line([(x, y0 + 6), (x + rnd.randint(-14, 14), y1 - 6)], fill=c, width=4)
            elif kind == 'scoop':
                d.ellipse([40, 22, 88, 70], fill=c, outline=OUTLINE, width=4); d.ellipse([50, 8, 80, 38], fill=c, outline=OUTLINE, width=4)
            elif kind == 'fronds':
                for _ in range(5):
                    x = rnd.randint(x0 + 6, x1 - 6); y = rnd.randint(y0 + 4, y1 - 14)
                    d.line([(x, y), (x + rnd.randint(-8, 8), y + 12)], fill=c, width=3)
            elif kind == 'rolls':
                for j in range(4):
                    x = 24 + j * 22
                    d.ellipse([x, 54, x + 20, 80], fill=c, outline=OUTLINE, width=3); d.ellipse([x + 5, 60, x + 15, 74], fill=(120, 170, 90, 255))
            elif kind == 'fernrolls':
                for j in range(3):
                    x = 20 + j * 30
                    d.ellipse([x - 4, 48, x + 30, 86], fill=(255, 140, 50, 60))
                    d.rounded_rectangle([x, 56, x + 26, 80], 8, fill=c, outline=OUTLINE, width=3)
                    for k in range(2): d.line([(x + 6 + k * 10, 58), (x + 2 + k * 10, 78)], fill=(70, 50, 40, 255), width=2)
                    d.arc([x + 6, 46, x + 22, 62], 60, 400, fill=(240, 120, 30, 255), width=5)
                    d.ellipse([x + 12, 52, x + 17, 57], fill=(255, 220, 140, 255))
            elif kind == 'cones':
                for j in range(3):
                    x = 22 + j * 30
                    d.polygon([(x, 54), (x + 26, 54), (x + 13, 90)], fill=c, outline=OUTLINE); d.ellipse([x + 2, 46, x + 24, 60], fill=(240, 150, 140, 255), outline=OUTLINE, width=2)
            elif kind == 'dots':
                for _ in range(6):
                    x = rnd.randint(x0 + 4, x1 - 8); y = rnd.randint(y0 + 2, y1 - 8); d.ellipse([x, y, x + 6, y + 6], fill=c)
            elif kind == 'petals':
                for _ in range(5):
                    x = rnd.randint(x0 + 8, x1 - 20); y = rnd.randint(y0 + 8, y1 - 16); d.ellipse([x, y, x + 14, y + 8], fill=c, outline=OUTLINE, width=2)
            elif kind == 'pearls':
                for _ in range(4):
                    x = rnd.randint(x0 + 8, x1 - 12); y = rnd.randint(y0 + 8, y1 - 12); d.ellipse([x, y, x + 8, y + 8], fill=c, outline=OUTLINE, width=1)
            elif kind == 'fritters':
                for _ in range(5):
                    x = rnd.randint(x0 + 2, x1 - 24); y = rnd.randint(y0 + 2, y1 - 22)
                    d.ellipse([x, y, x + 22, y + 18], fill=c, outline=OUTLINE, width=3)
            elif kind == 'glow':
                for _ in range(4):
                    x = rnd.randint(x0 + 6, x1 - 10); y = rnd.randint(y0 + 4, y1 - 10)
                    d.ellipse([x - 3, y - 3, x + 9, y + 9], fill=c[:3] + (90,)); d.ellipse([x, y, x + 6, y + 6], fill=c)
            elif kind == 'chunks':
                for _ in range(5):
                    x = rnd.randint(x0 + 6, x1 - 20); y = rnd.randint(y0 + 6, y1 - 18)
                    d.rounded_rectangle([x, y, x + 16, y + 12], 4, fill=c, outline=OUTLINE, width=2)
            elif kind == 'layers':
                cols = [(240, 196, 70), (150, 230, 230), (246, 250, 255), (150, 150, 160), (60, 50, 80), (230, 170, 230), (235, 240, 250), (150, 250, 200)]
                for j in range(8):
                    x = 16 + j * 12; d.rounded_rectangle([x, 56, x + 10, 88], 3, fill=cols[j] + (255,), outline=OUTLINE, width=2)
            elif kind == 'courses':
                for j, cc in enumerate([(240, 150, 140), (250, 200, 120), (180, 140, 220), (140, 220, 170)]):
                    x = 18 + j * 24; d.ellipse([x, 54, x + 20, 82], fill=cc + (255,), outline=OUTLINE, width=3)
            elif kind == 'feast':
                d.ellipse([40, 46, 88, 80], fill=(240, 150, 140, 255), outline=OUTLINE, width=3)
                d.polygon([(86, 63), (104, 50), (104, 76)], fill=(240, 150, 140, 255), outline=OUTLINE)
                for j, cc in enumerate([(240, 196, 70), (150, 230, 230), (230, 170, 230), (250, 120, 80), (110, 170, 90)]):
                    x = 20 + j * 18; d.ellipse([x, 86, x + 14, 100], fill=cc + (255,), outline=OUTLINE, width=2)
            elif kind == 'fillet':
                d.rounded_rectangle([26, 52, 102, 84], 12, fill=c, outline=OUTLINE, width=4)
                for j in range(5): d.line([(36 + j * 14, 56), (30 + j * 14, 80)], fill=(255, 220, 210, 255), width=3)
        im.save(OUT + 'Dishes/' + tex + '.png')

def pitlog_icon():
    # the pit log's button: an open book, a fish on one page and question marks on the other
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(10, 30), (62, 38), (62, 108), (10, 100)], fill=(236, 226, 200, 255), outline=OUTLINE)
    d.polygon([(118, 30), (66, 38), (66, 108), (118, 100)], fill=(236, 226, 200, 255), outline=OUTLINE)
    d.line([(10, 30), (62, 38), (62, 108), (10, 100), (10, 30)], fill=OUTLINE, width=4)
    d.line([(118, 30), (66, 38), (66, 108), (118, 100), (118, 30)], fill=OUTLINE, width=4)
    d.rectangle([60, 36, 68, 110], fill=(120, 70, 40, 255), outline=OUTLINE)
    d.ellipse([18, 56, 48, 76], fill=(70, 150, 190, 255), outline=OUTLINE, width=3)
    d.polygon([(46, 66), (56, 58), (56, 74)], fill=(70, 150, 190, 255), outline=OUTLINE)
    d.ellipse([23, 62, 29, 68], fill=(255, 255, 255, 255))
    for y in (82, 90):
        d.line([(18, y), (54, y + 4)], fill=(150, 130, 100, 255), width=3)
    for x, y in ((80, 52), (98, 70)):
        d.arc([x, y, x + 14, y + 14], 180, 90, fill=(120, 80, 160, 255), width=4)
        d.line([(x + 7, y + 14), (x + 7, y + 19)], fill=(120, 80, 160, 255), width=4)
        d.ellipse([x + 5, y + 23, x + 9, y + 27], fill=(120, 80, 160, 255))
    im.save(OUT + 'PitLog.png')

def imagine_icon():
    # Bank's button: a thought bubble with a fish in it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([14, 14, 114, 84], fill=(236, 232, 255, 255), outline=OUTLINE, width=5)
    d.ellipse([30, 88, 48, 104], fill=(236, 232, 255, 255), outline=OUTLINE, width=4)
    d.ellipse([16, 106, 26, 116], fill=(236, 232, 255, 255), outline=OUTLINE, width=3)
    d.ellipse([38, 34, 86, 64], fill=(150, 120, 230, 255), outline=OUTLINE, width=4)
    d.polygon([(84, 49), (102, 34), (102, 64)], fill=(150, 120, 230, 255), outline=OUTLINE)
    d.ellipse([46, 42, 54, 50], fill=(255, 255, 255, 255))
    for j in range(3):
        x = 58 + j * 8
        d.arc([x, 38, x + 10, 60], 300, 60, fill=(110, 80, 190, 255), width=2)
    im.save(OUT + 'Imagine.png')

def salt():
    # round 610: a little heap of rose and white rock-salt flakes
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(610)
    d.ellipse([22, 80, 106, 112], fill=(0, 0, 0, 50))
    for k in range(46):
        x, y = rnd.randint(30, 98), rnd.randint(50, 104)
        if abs(x - 64) > (y - 40) * 0.9: continue
        r = rnd.randint(5, 10); c = rnd.choice([(252, 248, 248), (246, 200, 204), (236, 170, 176), (255, 228, 230)])
        a = rnd.uniform(0, 6.28)
        pts = [(x + math.cos(a + q * 1.57) * r, y + math.sin(a + q * 1.57) * r * 0.8) for q in range(4)]
        d.polygon(pts, fill=c + (255,), outline=OUTLINE)
        d.line([pts[0], pts[1]], fill=(255, 255, 255, 220), width=2)
    im.save(OUT + 'PitSalt.png')


def saltbake():
    # round 612: a pit creature baked whole in a crust of rose cathedral salt, on a dark platter, the crust cracked
    # open across the middle with the fish showing, and the tail sticking out of one end
    import os
    os.makedirs(OUT + 'Dishes', exist_ok=True)
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(612)
    d.ellipse([4, 44, 124, 116], fill=(40, 44, 56, 255), outline=OUTLINE, width=4)                  # the platter
    d.ellipse([18, 48, 110, 104], fill=(242, 214, 214, 255), outline=OUTLINE, width=4)              # the crust
    for k in range(40):
        x, y = rnd.randint(26, 102), rnd.randint(54, 98)
        d.point([(x, y), (x + 1, y)], fill=rnd.choice([(255, 250, 250, 255), (226, 170, 176, 255), (210, 150, 156, 255)]))
    crack = [(30, 72), (44, 66), (58, 76), (72, 64), (86, 74), (100, 68)]
    d.polygon(crack + [(98, 82), (84, 88), (70, 80), (56, 90), (42, 82), (32, 86)], fill=(236, 150, 120, 255), outline=OUTLINE)   # the fish, showing
    d.line([(40, 78), (90, 76)], fill=(250, 200, 170, 255), width=3)
    d.line(crack, fill=(120, 80, 80, 255), width=3)
    d.polygon([(108, 74), (124, 62), (122, 88)], fill=(200, 120, 100, 255), outline=OUTLINE)       # the tail
    for x in (24, 30): d.line([(x, 56), (x + 6, 50)], fill=(90, 150, 80, 255), width=3)          # a sprig
    im.save(OUT + 'Dishes/SaltBaked.png')


def wishcoin():
    # round 619: an old worn coin with a blank face, nothing scratched on it yet
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([28, 30, 104, 106], fill=(150, 110, 50, 255), outline=OUTLINE, width=4)        # the edge
    d.ellipse([34, 34, 100, 100], fill=(214, 172, 84, 255), outline=(170, 128, 60, 255), width=3)
    d.ellipse([44, 44, 90, 90], outline=(190, 148, 70, 255), width=2)                         # the worn rim of the face, blank
    d.arc([40, 40, 80, 80], 200, 280, fill=(250, 230, 170, 255), width=4)                     # shine
    im.save(OUT + 'PitWishCoin.png')


def flakes():
    # round 623: a little heap of fish flakes, red and green and brown
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(623)
    for k in range(40):
        x, y = rnd.randint(32, 96), rnd.randint(56, 100)
        if abs(x - 64) > (y - 44) * 0.9: continue
        c = rnd.choice([(200, 70, 60), (110, 160, 80), (150, 110, 70), (220, 170, 80)])
        a = rnd.uniform(0, 6.28); r = rnd.randint(6, 10)
        pts = [(x + math.cos(a + q * 2.1) * r, y + math.sin(a + q * 2.1) * r * 0.6) for q in range(3)]
        d.polygon(pts, fill=c + (255,), outline=OUTLINE)
    im.save(OUT + 'PitFlakes.png')


def curatorlabel():
    # round 625: a little brass tank label, screwed corners, engraved lines in no language
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([16, 38, 112, 90], 6, fill=(196, 156, 70, 255), outline=OUTLINE, width=4)
    d.rounded_rectangle([22, 44, 106, 84], 4, outline=(150, 112, 44, 255), width=2)
    for x, y in ((24, 46), (104, 46), (24, 82), (104, 82)):
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(120, 90, 40, 255))
    rnd = random.Random(625)
    for row, (y, w) in enumerate(((54, 56), (64, 44), (73, 50))):
        x = 34
        while x < 34 + w:
            seg = rnd.randint(3, 8)
            d.line([(x, y + rnd.randint(-1, 1)), (x + seg, y)], fill=(90, 64, 26, 255), width=2)
            x += seg + rnd.randint(2, 4)
    d.line([(26, 42), (60, 42)], fill=(250, 226, 150, 200), width=2)
    im.save(OUT + 'PitCuratorLabel.png')


def tankkey():
    # round 627: a heavy iron key, ring bow, a castle-toothed bit, bent in the middle to fit a claw
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    iron, dark = (110, 112, 118, 255), (70, 72, 78, 255)
    d.ellipse([14, 30, 50, 66], fill=iron, outline=OUTLINE, width=4)                         # the bow
    d.ellipse([24, 40, 40, 56], fill=(0, 0, 0, 0), outline=OUTLINE, width=3)
    d.line([(48, 50), (74, 56), (104, 80)], fill=OUTLINE, width=13)                            # the shank, bent
    d.line([(48, 50), (74, 56), (104, 80)], fill=iron, width=7)
    d.polygon([(92, 78), (100, 70), (108, 76), (104, 84), (112, 90), (104, 100), (96, 92), (90, 98), (84, 90)], fill=iron, outline=OUTLINE)   # the bit
    d.line([(20, 40), (32, 34)], fill=(200, 204, 210, 220), width=3)                            # shine
    d.ellipse([70, 52, 78, 60], fill=dark)                                                     # the knuckle where it bends
    im.save(OUT + 'PitTankKey.png')


def lostthing():
    # round 630: a small brown paper parcel tied with string, a tag on it, and a blue marble peeping out of the paper
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(26, 60), (70, 44), (104, 62), (60, 82)], fill=(206, 170, 118, 255), outline=OUTLINE)       # the parcel, top
    d.polygon([(26, 60), (60, 82), (60, 108), (26, 86)], fill=(176, 140, 92, 255), outline=OUTLINE)        # side
    d.polygon([(60, 82), (104, 62), (104, 88), (60, 108)], fill=(160, 126, 82, 255), outline=OUTLINE)      # side
    d.line([(48, 52), (82, 72), (82, 98)], fill=(240, 232, 210, 255), width=3)                            # string
    d.line([(43, 71), (88, 52)], fill=(240, 232, 210, 255), width=3)
    d.ellipse([60, 54, 76, 66], fill=(60, 110, 200, 255), outline=OUTLINE, width=2)                        # a marble, peeping
    d.ellipse([63, 56, 68, 60], fill=(200, 230, 255, 255))
    d.line([(82, 98), (92, 110)], fill=(240, 232, 210, 255), width=2)                                     # the tag
    d.polygon([(88, 108), (110, 102), (114, 116), (92, 122)], fill=(214, 186, 132, 255), outline=(110, 80, 50, 255))
    d.line([(95, 112), (107, 109)], fill=(110, 80, 50, 255), width=2)
    im.save(OUT + 'PitLostThing.png')


def claimticket():
    # round 631: a stiff buff card ticket, a punched hole, a stamped number
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(26, 92), (110, 80), (110, 86), (27, 98)], fill=(180, 156, 108, 255), outline=OUTLINE)       # its thickness
    d.polygon([(22, 44), (106, 34), (110, 80), (26, 92)], fill=(222, 200, 150, 255), outline=OUTLINE)
    d.ellipse([32, 58, 44, 70], fill=(40, 34, 30, 255), outline=OUTLINE, width=2)                             # the punched hole
    for k, x in enumerate(range(56, 98, 9)):                                                                   # the stamped number
        d.rectangle([x, 54 - k, x + 6, 68 - k], outline=(150, 40, 40, 255), width=2)
    d.line([(52, 78), (100, 72)], fill=(120, 96, 60, 255), width=2)
    im.save(OUT + 'PitClaimTicket.png')


def ticketstub():
    # round 635: the torn-off half of a claim ticket, a perforated edge, half a stamped number
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    pts = [(34, 46), (82, 40)]
    for k in range(9):                                                                              # the perforated edge
        pts.append((82 + (4 if k % 2 else 0), 40 + k * 5.5))
    pts += [(86, 88), (38, 94)]
    d.polygon(pts, fill=(222, 200, 150, 255), outline=OUTLINE)
    d.ellipse([42, 62, 52, 72], fill=(40, 34, 30, 255), outline=OUTLINE, width=2)                   # the punched hole
    for k, x in enumerate(range(58, 80, 9)):
        d.rectangle([x, 56 - k, x + 6, 70 - k], outline=(150, 40, 40, 255), width=2)
    im.save(OUT + 'PitTicketStub.png')


def leftbehind():
    # round 637: a striped woollen scarf, folded over, with a little numbered stub pinned to it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(24, 70), (96, 46), (104, 62), (32, 86)], fill=(170, 50, 60, 255), outline=OUTLINE)       # the fold
    d.polygon([(32, 86), (104, 62), (100, 92), (40, 108)], fill=(150, 40, 50, 255), outline=OUTLINE)
    for k in range(3):                                                                                    # stripes
        x = 46 + k * 18
        d.line([(x, 66 - k * 6), (x + 6, 100 - k * 6)], fill=(236, 220, 180, 255), width=4)
    for k in range(6):                                                                                    # fringe
        d.line([(40 + k * 11, 108 - k * 4), (38 + k * 11, 118 - k * 4)], fill=(150, 40, 50, 255), width=3)
    d.polygon([(78, 30), (100, 26), (102, 44), (80, 48)], fill=(222, 200, 150, 255), outline=OUTLINE)       # the stub
    d.line([(86, 40), (96, 38)], fill=(150, 40, 40, 255), width=2)
    im.save(OUT + 'PitLeftBehind.png')


def bathsalts():
    # round 642: a squat glass jar of pale green crystals, a cork, a few crystals spilled
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(642)
    d.rounded_rectangle([34, 44, 94, 110], 12, fill=(220, 240, 236, 150), outline=OUTLINE, width=4)        # the jar
    d.rounded_rectangle([40, 62, 88, 104], 8, fill=(170, 226, 200, 255))                                   # the salts
    for k in range(26):
        x, y = rnd.randint(42, 86), rnd.randint(64, 102)
        d.rectangle([x, y, x + 3, y + 3], fill=(236, 252, 244, 255))
    d.rectangle([46, 32, 82, 46], fill=(180, 140, 90, 255), outline=OUTLINE, width=3)                     # cork
    d.line([(40, 52), (40, 96)], fill=(255, 255, 255, 180), width=3)                                       # shine
    for x, y in ((100, 106), (106, 112), (24, 110)):
        d.rectangle([x, y, x + 4, y + 4], fill=(170, 226, 200, 255), outline=OUTLINE)
    im.save(OUT + 'PitBathSalts.png')


def hotspring():
    # round 647: a hot spring sunk in the beach: rough grey stones round a steaming turquoise pool, white crusts of
    # bath salts on the stones, a crack in the bottom where the bathhouse pipe comes up, and a brass tap sticking out
    S = 256
    rnd = random.Random(647)
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cx, cy, r = 128, 132, 88
    d.ellipse([cx - r - 22, cy - r - 18, cx + r + 22, cy + r + 18], fill=(214, 196, 150, 255))              # wet sand
    for k in range(18):                                                                                     # the stones
        a = k * math.pi * 2 / 18 + rnd.uniform(-0.08, 0.08)
        x, y = cx + math.cos(a) * (r + 6), cy + math.sin(a) * (r + 4)
        w = rnd.randint(15, 21)
        d.ellipse([x - w, y - w * 0.8, x + w, y + w * 0.8], fill=(128 + rnd.randint(-14, 14),) * 3 + (255,), outline=OUTLINE, width=4)
        if k % 3 == 0:
            d.ellipse([x - 7, y - 6, x + 5, y + 2], fill=(244, 248, 244, 255))                            # salt crust
    d.ellipse([cx - r + 6, cy - r + 6, cx + r - 6, cy + r - 6], fill=(70, 170, 175, 255), outline=(40, 90, 96, 255), width=4)
    d.ellipse([cx - r + 24, cy - r + 24, cx + r - 24, cy + r - 24], fill=(110, 205, 200, 255))
    d.line([(cx - 30, cy + 10), (cx - 10, cy + 4), (cx + 4, cy + 14), (cx + 26, cy + 8)], fill=(30, 60, 66, 255), width=5)    # the crack
    for k in range(6):                                                                                      # bubbles
        x, y = cx - 20 + rnd.randint(0, 40), cy - 6 + rnd.randint(0, 24)
        d.ellipse([x - 4, y - 4, x + 4, y + 4], outline=(230, 250, 248, 255), width=2)
    d.rectangle([cx + r - 4, cy - 34, cx + r + 22, cy - 22], fill=(200, 160, 70, 255), outline=OUTLINE, width=3)   # the brass tap
    d.rectangle([cx + r - 8, cy - 40, cx + r + 2, cy - 16], fill=(200, 160, 70, 255), outline=OUTLINE, width=3)
    steam = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(steam)
    for k in range(5):
        x = cx - 60 + k * 30 + rnd.randint(-6, 6)
        g.line([(x + math.sin(t * 0.5) * 9, cy + 20 - t * 11) for t in range(12)], fill=(255, 255, 255, 110), width=8)
    im.alpha_composite(steam)
    im.save(OUT + 'PitHotSpring.png')


def bathtoken():
    # round 649: two gold discs with brass rims, a steaming pool stamped on the top one (the matron's face is on the back)
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for k, (ox, oy) in enumerate(((22, 40), (44, 30))):                                                    # two tokens, one behind
        d.ellipse([ox, oy, ox + 62, oy + 62], fill=(196, 150, 60, 255), outline=OUTLINE, width=4)          # brass rim
        d.ellipse([ox + 8, oy + 8, ox + 54, oy + 54], fill=(240, 200, 80, 255) if k else (214, 176, 70, 255))
    cx, cy = 75, 61
    d.ellipse([cx - 14, cy + 2, cx + 14, cy + 12], outline=(150, 100, 30, 255), width=3)                   # the pool
    for k in range(3):                                                                                     # its steam
        x = cx - 8 + k * 8
        d.line([(x, cy - 2), (x + 3, cy - 8), (x, cy - 14)], fill=(150, 100, 30, 255), width=2)
    d.line([(52, 92), (70, 94)], fill=(255, 240, 180, 255), width=2)                                       # shine
    im.save(OUT + 'PitBathToken.png')


def bouquet():
    # round 651: dark red kelp roses, pale glass anemones and one glowing sprig, stems tied with gold curtain fringe
    S = 128
    rnd = random.Random(651)
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for k in range(7):                                                                                     # the stems
        d.line([(64, 112), (40 + k * 8, 60)], fill=(60, 110, 70, 255), width=4)
    d.line([(64, 112), (92, 30)], fill=(60, 110, 70, 255), width=3)                                        # the glowing sprig
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    for t in range(4):
        x, y = 88 + t * 1, 40 - t * 4
        g.ellipse([x - 7, y - 7, x + 7, y + 7], fill=(180, 255, 220, 80))
        g.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(220, 255, 240, 255))
    for k, (x, y) in enumerate(((44, 52), (62, 44), (80, 54), (52, 66), (72, 66))):
        if k % 2 == 0:                                                                                    # kelp roses
            d.ellipse([x - 13, y - 13, x + 13, y + 13], fill=(140, 20, 40, 255), outline=OUTLINE, width=3)
            d.arc([x - 8, y - 8, x + 8, y + 8], 0, 300, fill=(90, 10, 26, 255), width=3)
        else:                                                                                             # glass anemones
            d.ellipse([x - 11, y - 11, x + 11, y + 11], fill=(220, 236, 244, 210), outline=OUTLINE, width=3)
            for a in range(6):
                ang = a * math.pi / 3
                d.line([(x, y), (x + math.cos(ang) * 9, y + math.sin(ang) * 9)], fill=(160, 200, 220, 255), width=2)
    im.alpha_composite(glow)
    d.rectangle([54, 88, 74, 98], fill=(220, 176, 60, 255), outline=OUTLINE, width=3)                     # the gold fringe tie
    for k in range(4):
        d.line([(57 + k * 5, 98), (56 + k * 5, 106)], fill=(220, 176, 60, 255), width=2)
    im.save(OUT + 'PitBouquet.png')


def greasepaint():
    # round 653: a little round open tin of greasepaint, half pink and half grey, a smear on the lid, a finger-swipe
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([70, 22, 118, 56], fill=(170, 170, 178, 255), outline=OUTLINE, width=4)                     # the lid, leaning
    d.ellipse([84, 30, 104, 46], fill=(214, 150, 160, 255))                                                # a smear on it
    d.rectangle([14, 64, 98, 92], fill=(150, 150, 158, 255), outline=OUTLINE, width=4)                     # the tin's side
    d.ellipse([14, 80, 98, 108], fill=(150, 150, 158, 255), outline=OUTLINE, width=4)
    d.rectangle([18, 64, 94, 94], fill=(150, 150, 158, 255))
    d.ellipse([14, 50, 98, 78], fill=(120, 120, 128, 255), outline=OUTLINE, width=4)                       # the rim
    d.pieslice([20, 54, 92, 74], 90, 270, fill=(214, 140, 150, 255))                                       # pink half
    d.pieslice([20, 54, 92, 74], 270, 90, fill=(78, 80, 92, 255))                                       # grey half
    d.arc([36, 58, 70, 70], 200, 340, fill=(250, 220, 224, 255), width=3)                                  # a finger-swipe
    im.save(OUT + 'PitGreasepaint.png')


def programme():
    # round 655: a folded cream sheet, brown print lines, a gold mask at the top corner, a damp stain
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(24, 20), (66, 26), (66, 112), (24, 106)], fill=(232, 220, 190, 255), outline=OUTLINE)     # left leaf
    d.polygon([(66, 26), (106, 18), (106, 104), (66, 112)], fill=(244, 234, 206, 255), outline=OUTLINE)   # right leaf
    d.line([(24, 20), (66, 26), (106, 18), (106, 104), (66, 112), (24, 106), (24, 20)], fill=OUTLINE, width=4)
    d.line([(66, 26), (66, 112)], fill=(170, 150, 120, 255), width=2)
    d.ellipse([78, 28, 96, 44], fill=(220, 176, 60, 255), outline=OUTLINE, width=2)                       # the gold mask
    d.arc([82, 32, 92, 40], 20, 160, fill=OUTLINE, width=2)
    for k in range(6):                                                                                    # the print
        y = 52 + k * 8
        d.line([(74, y), (100 - (k % 3) * 4, y - 1)], fill=(120, 80, 50, 255), width=2)
        d.line([(30, 34 + k * 10), (60 - (k % 2) * 6, 35 + k * 10)], fill=(120, 80, 50, 255), width=2)
    d.ellipse([34, 80, 58, 100], fill=(200, 184, 150, 140))                                               # a damp stain
    im.save(OUT + 'PitProgramme.png')


def intervalice():
    # round 656: a little waxed-paper tub, pale green ice cream heaped over the top, a flat wooden spoon stuck in it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(30, 62), (98, 62), (90, 110), (38, 110)], fill=(236, 232, 220, 255), outline=OUTLINE)     # the tub
    d.line([(30, 62), (98, 62), (90, 110), (38, 110), (30, 62)], fill=OUTLINE, width=4)
    d.rectangle([34, 76, 94, 86], fill=(150, 20, 36, 255))                                                # a red band, gold masks
    for x in (46, 64, 82):
        d.ellipse([x - 4, 77, x + 4, 85], fill=(220, 176, 60, 255))
    d.ellipse([28, 38, 100, 76], fill=(190, 230, 200, 255), outline=OUTLINE, width=4)                     # the ice cream
    d.ellipse([44, 44, 66, 58], fill=(220, 246, 226, 255))
    d.polygon([(70, 46), (96, 14), (104, 20), (78, 52)], fill=(214, 186, 130, 255), outline=OUTLINE)      # the wooden spoon
    for k in range(5):
        x, y = 40 + k * 12, 64 + (k % 2) * 3
        d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(250, 252, 250, 255))                                # salt crystals
    im.save(OUT + 'PitIntervalIce.png')


def _footlightshell(d, cx, cy, r):
    # an amber snail shell, its whorl, glowing from inside
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(226, 160, 48, 255), outline=OUTLINE, width=4)
    for k in range(3):
        rr = r * (0.7 - k * 0.2)
        d.arc([cx - rr + k * 3, cy - rr, cx + rr + k * 3, cy + rr], 40, 320, fill=(160, 100, 30, 255), width=3)
    d.ellipse([cx - r * 0.3 + 4, cy - r * 0.3, cx + r * 0.3 + 4, cy + r * 0.3], fill=(255, 240, 160, 255))


def footlightshell():
    # round 658: an empty footlight snail shell, still glowing
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    g.ellipse([30, 30, 98, 98], fill=(255, 210, 120, 30))
    im.alpha_composite(glow)
    _footlightshell(d, 64, 66, 34)
    im.save(OUT + 'PitFootlightShell.png')


def footlight():
    # round 658: the shell on a little brass stand, a warm pool of light under it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    g.ellipse([16, 16, 112, 112], fill=(255, 210, 120, 22))
    g.ellipse([30, 24, 98, 80], fill=(255, 220, 140, 36))
    im.alpha_composite(glow)
    d.rectangle([40, 92, 88, 104], fill=(200, 160, 70, 255), outline=OUTLINE, width=3)                    # the brass base
    d.rectangle([58, 70, 70, 94], fill=(200, 160, 70, 255), outline=OUTLINE, width=3)                     # the stem
    d.ellipse([44, 64, 84, 76], fill=(200, 160, 70, 255), outline=OUTLINE, width=3)                       # the cup
    _footlightshell(d, 64, 50, 24)
    im.save(OUT + 'PitFootlight.png')


def pocketwatch():
    # round 661: an open gold hunter watch on its chain, a pale face with gold hands, a little seaweed caught in the chain
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for k in range(7):                                                                                     # the chain
        x, y = 66 + k * 7, 26 - k * 2
        d.ellipse([x - 4, y - 3, x + 4, y + 3], outline=(200, 160, 60, 255), width=2)
    d.line([(100, 16), (108, 26)], fill=(60, 120, 70, 255), width=3)                                       # a bit of seaweed
    d.ellipse([56, 22, 72, 36], fill=(210, 170, 60, 255), outline=OUTLINE, width=3)                        # the crown
    d.ellipse([22, 30, 106, 114], fill=(214, 172, 64, 255), outline=OUTLINE, width=5)                      # the case
    d.ellipse([32, 40, 96, 104], fill=(244, 238, 222, 255), outline=(150, 110, 40, 255), width=3)          # the face
    for h in range(12):                                                                                    # the hours
        a = h * math.pi / 6
        d.line([(64 + math.cos(a) * 26, 72 + math.sin(a) * 26), (64 + math.cos(a) * 30, 72 + math.sin(a) * 30)], fill=OUTLINE, width=2)
    d.line([(64, 72), (64, 50)], fill=(150, 110, 40, 255), width=3)                                        # the hands
    d.line([(64, 72), (80, 80)], fill=(150, 110, 40, 255), width=3)
    d.ellipse([61, 69, 67, 75], fill=OUTLINE)
    im.save(OUT + 'PitPocketWatch.png')


def hourglasssand():
    # round 663: a twist of waxed paper lying tilted, its end twisted shut, pale sand pouring from the open mouth
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([54, 92, 116, 114], fill=(226, 208, 160, 255), outline=(170, 150, 100, 255), width=2)       # the little heap
    d.line([(84, 58), (86, 96)], fill=(226, 208, 160, 255), width=4)                                       # the stream
    d.polygon([(14, 26), (26, 18), (34, 30)], fill=(236, 230, 210, 255), outline=OUTLINE)                 # the twisted end
    d.polygon([(28, 26), (92, 44), (82, 68), (32, 38)], fill=(236, 230, 210, 245), outline=OUTLINE)       # the paper body
    d.line([(28, 26), (92, 44), (82, 68), (32, 38), (28, 26)], fill=OUTLINE, width=4)
    d.polygon([(66, 46), (90, 48), (82, 64)], fill=(226, 208, 160, 255))                                   # sand at the mouth
    d.line([(40, 32), (72, 46)], fill=(200, 190, 160, 255), width=2)                                       # creases
    d.line([(44, 40), (70, 54)], fill=(200, 190, 160, 255), width=2)
    for x, y in ((62, 104), (100, 106), (80, 110), (92, 98)):
        d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(250, 240, 200, 255))
    im.save(OUT + 'PitHourglassSand.png')


def hourglass():
    # round 664: a tall hourglass in a brass frame, pale sand running from the top bulb into a heap in the bottom
    S = 160
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cx = 80
    d.rectangle([cx - 46, 8, cx + 46, 20], fill=(200, 160, 70, 255), outline=OUTLINE, width=4)          # top plate
    d.rectangle([cx - 46, 140, cx + 46, 152], fill=(200, 160, 70, 255), outline=OUTLINE, width=4)       # bottom plate
    for x in (cx - 40, cx + 34):                                                                         # the posts
        d.rectangle([x, 20, x + 6, 140], fill=(200, 160, 70, 255), outline=OUTLINE, width=2)
    glass = [(cx - 30, 22), (cx + 30, 22), (cx + 6, 80), (cx + 30, 138), (cx - 30, 138), (cx - 6, 80)]
    d.polygon(glass, fill=(220, 236, 240, 150))
    d.polygon([(cx - 22, 40), (cx + 22, 40), (cx + 5, 76), (cx - 5, 76)], fill=(226, 208, 160, 255))      # sand above
    d.line([(cx, 76), (cx, 120)], fill=(226, 208, 160, 255), width=3)                                    # the stream
    d.polygon([(cx - 28, 136), (cx + 28, 136), (cx + 6, 116), (cx - 6, 116)], fill=(226, 208, 160, 255))  # the heap
    d.line(glass + [glass[0]], fill=OUTLINE, width=4)
    d.line([(cx - 20, 30), (cx - 8, 60)], fill=(255, 255, 255, 200), width=3)                            # shine
    im.save(OUT + 'PitHourglass.png')


def ticktimer():
    # round 666: an empty brass crab shell on its back, a little "tick" line coming off it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([22, 40, 106, 104], fill=(192, 154, 64, 255), outline=OUTLINE, width=5)                     # the shell
    d.ellipse([34, 50, 94, 94], fill=(160, 122, 48, 255))
    for k in range(4):                                                                                    # the shell's ridges
        d.arc([30 + k * 6, 46 + k * 5, 98 - k * 6, 98 - k * 5], 200, 340, fill=(220, 186, 96, 255), width=2)
    for x in (30, 98):                                                                                    # the claw-sockets
        d.ellipse([x - 7, 64, x + 7, 78], fill=(120, 90, 40, 255), outline=OUTLINE, width=2)
    d.line([(100, 30), (110, 20)], fill=OUTLINE, width=3)                                                 # tick marks
    d.line([(106, 38), (118, 34)], fill=OUTLINE, width=3)
    d.line([(92, 26), (94, 12)], fill=OUTLINE, width=3)
    im.save(OUT + 'PitTickTimer.png')


def cog():
    # round 668: a little bright brass cog
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cx, cy, r = 64, 64, 36
    pts = []
    for k in range(24):
        a = k * math.pi / 12
        rr = r + (10 if k % 2 == 0 else 0)
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr))
    d.polygon(pts, fill=(206, 166, 70, 255))
    d.line(pts + [pts[0]], fill=OUTLINE, width=4)
    d.ellipse([cx - 14, cy - 14, cx + 14, cy + 14], fill=(0, 0, 0, 0), outline=OUTLINE, width=4)
    im2 = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    im2.alpha_composite(im)
    d2 = ImageDraw.Draw(im2)
    d2.ellipse([cx - 11, cy - 11, cx + 11, cy + 11], fill=(0, 0, 0, 0))
    d2.arc([cx - 28, cy - 28, cx + 28, cy + 28], 200, 260, fill=(250, 230, 160, 255), width=3)
    im2.save(OUT + 'PitCog.png')


def musicbox():
    # round 668: a wooden box, lid up, a brass cylinder and cogs inside, a tiny brass fish on top
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(22, 30), (106, 30), (100, 56), (28, 56)], fill=(150, 90, 50, 255), outline=OUTLINE)     # the lid, up
    d.line([(22, 30), (106, 30), (100, 56), (28, 56), (22, 30)], fill=OUTLINE, width=4)
    d.rectangle([20, 56, 108, 112], fill=(130, 76, 40, 255), outline=OUTLINE, width=4)                     # the box
    d.rectangle([28, 62, 100, 86], fill=(90, 52, 28, 255))
    d.rectangle([34, 66, 80, 80], fill=(200, 160, 70, 255), outline=OUTLINE, width=2)                      # the cylinder
    for x in range(38, 80, 6):
        d.ellipse([x - 1, 70, x + 1, 72], fill=OUTLINE)
    d.ellipse([82, 64, 98, 80], fill=(206, 166, 70, 255), outline=OUTLINE, width=2)                        # a cog
    d.line([(64, 30), (64, 18)], fill=(200, 160, 70, 255), width=3)                                        # the little fish's stand
    d.ellipse([54, 8, 74, 20], fill=(206, 166, 70, 255), outline=OUTLINE, width=2)                         # the little fish
    d.polygon([(74, 14), (82, 8), (82, 20)], fill=(206, 166, 70, 255), outline=OUTLINE)
    im.save(OUT + 'PitMusicBox.png')


def starchart():
    # round 671: a dark blue sheet, one corner curling, white stars joined up in pencil grey, a label strip beneath
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(14, 18), (112, 12), (116, 112), (18, 116)], fill=(30, 44, 96, 255), outline=OUTLINE)
    d.line([(14, 18), (112, 12), (116, 112), (18, 116), (14, 18)], fill=OUTLINE, width=4)
    d.polygon([(116, 112), (96, 113), (114, 92)], fill=(200, 196, 180, 255), outline=OUTLINE)            # the curling corner
    stars = [(34, 36), (56, 30), (74, 46), (66, 70), (88, 64), (44, 66), (96, 34)]
    for a, b in ((0, 1), (1, 2), (2, 3), (3, 5), (2, 4), (4, 6)):
        d.line([stars[a], stars[b]], fill=(150, 160, 190, 255), width=2)
    for i, (x, y) in enumerate(stars):
        r = 4 if i % 3 == 0 else 3
        d.ellipse([x - r, y - r, x + r, y + r], fill=(250, 250, 240, 255))
    for x, y in ((26, 90), (100, 80), (50, 50), (84, 92), (30, 56)):
        d.point((x, y), fill=(200, 210, 230, 255)); d.point((x + 1, y), fill=(200, 210, 230, 255))
    d.rectangle([34, 94, 86, 104], fill=(226, 220, 200, 255), outline=OUTLINE, width=2)                  # the name strip
    d.line([(40, 99), (78, 99)], fill=(90, 90, 100, 255), width=2)
    im.save(OUT + 'PitStarChart.png')


def astronomereye():
    # round 673: a great clear lens, grey at the rim, little points of light caught inside it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([14, 14, 114, 114], fill=(120, 124, 134, 255), outline=OUTLINE, width=4)                   # the grey rim
    d.ellipse([26, 26, 102, 102], fill=(196, 212, 232, 230))                                             # the clear lens
    d.ellipse([38, 38, 90, 90], fill=(170, 190, 220, 230))
    d.arc([32, 30, 80, 78], 190, 260, fill=(250, 252, 255, 255), width=5)                                # the shine
    for x, y in ((58, 64), (72, 54), (66, 78), (80, 72), (50, 80)):
        d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(255, 255, 250, 255))
    im.save(OUT + 'PitAstronomerEye.png')


def starlamp():
    # round 673: the eye on a brass stand, a little flame behind, pale blue points of light thrown above it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for x, y in ((18, 14), (40, 8), (64, 16), (90, 6), (110, 18), (28, 30), (100, 34)):
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(170, 190, 245, 255))
    d.polygon([(40, 118), (88, 118), (74, 104), (54, 104)], fill=(200, 160, 70, 255), outline=OUTLINE)  # the foot
    d.rectangle([60, 74, 68, 106], fill=(200, 160, 70, 255), outline=OUTLINE, width=2)                   # the stem
    d.arc([34, 34, 94, 94], 20, 160, fill=(200, 160, 70, 255), width=6)                                 # the cradle
    d.ellipse([38, 30, 90, 82], fill=(120, 124, 134, 255), outline=OUTLINE, width=4)                     # the eye
    d.ellipse([46, 38, 82, 74], fill=(196, 212, 232, 255))
    d.ellipse([58, 50, 70, 62], fill=(255, 214, 120, 255))                                               # the flame behind
    d.arc([46, 38, 76, 68], 190, 250, fill=(255, 255, 255, 255), width=3)
    im.save(OUT + 'PitStarLamp.png')


def moonshell():
    # round 677: a round pale snail shell, glowing, a dark shadow over one side leaving a bright waxing crescent and whorl
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([14, 14, 114, 114], fill=(200, 210, 240, 70))                                              # the glow
    d.ellipse([24, 24, 104, 104], fill=(236, 238, 226, 255), outline=OUTLINE, width=4)                   # the shell
    mask = Image.new('L', (S, S), 0); md = ImageDraw.Draw(mask)
    md.ellipse([26, 26, 102, 102], fill=255)                                                             # inside the shell
    cut = Image.new('L', (S, S), 0); ImageDraw.Draw(cut).ellipse([54, 18, 134, 110], fill=255)          # the shadow's reach
    from PIL import ImageChops
    shade = Image.new('RGBA', (S, S), (70, 74, 96, 255))
    im.paste(shade, (0, 0), ImageChops.multiply(mask, cut))                                              # the shadow, kept inside
    d = ImageDraw.Draw(im)
    d.ellipse([24, 24, 104, 104], outline=OUTLINE, width=4)
    d.arc([36, 36, 92, 92], 100, 260, fill=(200, 196, 170, 255), width=3)                                # the whorl
    d.arc([48, 48, 80, 80], 100, 260, fill=(200, 196, 170, 255), width=3)
    d.arc([40, 38, 70, 70], 150, 220, fill=(255, 255, 250, 255), width=3)                                # the shine
    im.save(OUT + 'PitMoonShell.png')


def greatstarchart():
    # round 679: a wide dark blue sheet, rolled at both ends, many little constellations pricked out in white with
    # pencil lines and tiny name strips, a gold border
    S = 128
    rnd = random.Random(679)
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([14, 22, 114, 106], fill=(28, 40, 92, 255), outline=OUTLINE, width=4)
    d.rectangle([20, 28, 108, 100], outline=(200, 160, 70, 255), width=2)                                 # the gold border
    for x in (8, 112):                                                                                    # the rolled ends
        d.rectangle([x, 18, x + 8, 110], fill=(210, 206, 190, 255), outline=OUTLINE, width=3)
    for gx in range(4):
        for gy in range(3):
            ox, oy = 25 + gx * 20, 32 + gy * 22
            pts = [(ox + rnd.randint(0, 14), oy + rnd.randint(0, 11)) for _ in range(4)]
            for a_, b_ in zip(pts, pts[1:]):
                d.line([a_, b_], fill=(150, 160, 190, 255), width=1)
            for x, y in pts:
                d.ellipse([x - 1, y - 1, x + 1, y + 1], fill=(250, 250, 240, 255))
            d.line([(ox + 2, oy + 16), (ox + 13, oy + 16)], fill=(226, 220, 200, 255), width=2)          # a name
    im.save(OUT + 'PitGreatStarChart.png')


def drownedblanket():
    # round 681: a small folded blanket, faded milky cream, a border of little stitched yellow ducks, a corner turned
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([16, 30, 112, 100], radius=10, fill=(232, 226, 206, 255), outline=OUTLINE, width=4)
    d.rounded_rectangle([24, 38, 104, 92], radius=6, outline=(196, 206, 214, 255), width=3)              # the border
    for x in range(32, 100, 16):                                                                         # stitched ducks
        for y in (42, 86):
            d.ellipse([x - 4, y - 3, x + 3, y + 3], fill=(236, 200, 90, 255))
            d.ellipse([x + 1, y - 5, x + 6, y], fill=(236, 200, 90, 255))
            d.point((x + 6, y - 3), fill=(220, 130, 60, 255))
    d.line([(20, 64), (108, 64)], fill=(214, 206, 184, 255), width=2)                                    # the fold
    d.polygon([(112, 100), (90, 100), (112, 80)], fill=(214, 208, 186, 255), outline=OUTLINE)            # the turned corner
    im.save(OUT + 'PitDrownedBlanket.png')


def nursemaidwhiskers():
    # round 683: a fan of long pale whiskers, bound at the end with a strip of faded cream blanket with a yellow stitch
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    bx, by = 34, 96
    for k in range(9):                                                                                   # the whiskers
        ang = math.radians(-78 + k * 9)
        ex, ey = bx + math.cos(ang) * 82, by + math.sin(ang) * 82
        mx, my = (bx + ex) / 2 + 4, (by + ey) / 2 + 4
        d.line([(bx, by), (mx, my), (ex, ey)], fill=OUTLINE, width=4)
        d.line([(bx, by), (mx, my), (ex, ey)], fill=(236, 236, 228, 255), width=2)
    d.polygon([(18, 92), (40, 80), (50, 100), (28, 112)], fill=(232, 226, 206, 255), outline=OUTLINE)    # the binding
    d.line([(18, 92), (40, 80), (50, 100), (28, 112), (18, 92)], fill=OUTLINE, width=3)
    d.line([(28, 90), (38, 104)], fill=(236, 200, 90, 255), width=3)                                     # a yellow stitch
    im.save(OUT + 'PitNursemaidWhiskers.png')


def nightlightshell():
    # round 684: a round warm orange snail shell glowing from inside, a soft halo, the whorl paler at the heart
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([12, 12, 116, 116], fill=(255, 190, 100, 60))                                              # the glow
    d.ellipse([26, 26, 102, 102], fill=(240, 160, 64, 255), outline=OUTLINE, width=4)                    # the shell
    d.ellipse([40, 40, 88, 88], fill=(250, 190, 96, 255))
    d.ellipse([52, 52, 76, 76], fill=(255, 226, 150, 255))                                               # the heart
    d.arc([34, 34, 94, 94], 200, 340, fill=(200, 120, 40, 255), width=3)                                 # the whorl
    d.arc([46, 46, 82, 82], 20, 160, fill=(210, 130, 50, 255), width=3)
    d.arc([36, 34, 66, 64], 190, 250, fill=(255, 250, 230, 255), width=3)                                # the shine
    im.save(OUT + 'PitNightlightShell.png')


def rattle():
    # round 686: a round lumpy pink crab shell, mottled paler, little motion lines either side as if just shaken
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([28, 28, 100, 100], fill=(240, 184, 192, 255), outline=OUTLINE, width=4)
    for x, y, r in ((50, 48, 9), (76, 56, 8), (58, 76, 10), (82, 82, 6), (42, 70, 6)):              # the lumps
        d.ellipse([x - r, y - r, x + r, y + r], fill=(248, 208, 216, 255))
    d.arc([36, 36, 92, 92], 200, 260, fill=(255, 240, 244, 255), width=3)                                # the shine
    for k in (0, 1, 2):                                                                                  # shaking lines
        d.arc([8 + k * 6, 40, 40 + k * 6, 88], 120, 240, fill=(200, 200, 210, 255), width=3)
        d.arc([88 - k * 6, 40, 120 - k * 6, 88], 300, 60, fill=(200, 200, 210, 255), width=3)
    im.save(OUT + 'PitRattle.png')


def toyboat():
    # round 689: a little wooden boat, red hull with a white top and a blue stripe, a mast and a cloth sail, side on
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    hull = [(14, 74), (114, 74), (98, 104), (30, 104)]
    d.polygon(hull, fill=(200, 60, 50, 255))
    d.polygon([(14, 74), (114, 74), (110, 82), (18, 82)], fill=(240, 236, 226, 255))                      # the white top
    d.line([(22, 90), (106, 90)], fill=(70, 110, 190, 255), width=4)                                     # the blue stripe
    d.line(hull + [hull[0]], fill=OUTLINE, width=4)
    d.line([(64, 74), (64, 16)], fill=(150, 104, 64, 255), width=5)                                       # the mast
    d.line([(64, 74), (64, 16)], fill=OUTLINE, width=1)
    d.polygon([(68, 20), (68, 68), (104, 66)], fill=(244, 240, 228, 255), outline=OUTLINE)               # the sail
    d.line([(68, 20), (68, 68), (104, 66), (68, 20)], fill=OUTLINE, width=3)
    d.polygon([(62, 16), (62, 26), (48, 21)], fill=(236, 200, 90, 255), outline=OUTLINE)                 # a little flag
    im.save(OUT + 'PitToyBoat.png')


def drownedletter():
    # round 690: a cream envelope, a little crumpled, a red wax seal, a red stamp in the corner and a looping address
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(14, 34), (114, 28), (116, 98), (12, 102)], fill=(236, 228, 206, 255), outline=OUTLINE)
    d.line([(14, 34), (114, 28), (116, 98), (12, 102), (14, 34)], fill=OUTLINE, width=4)
    d.line([(14, 34), (64, 70), (114, 28)], fill=(196, 186, 160, 255), width=3)                            # the flap
    d.ellipse([54, 60, 74, 80], fill=(168, 30, 34, 255), outline=OUTLINE, width=2)                       # the wax seal
    d.rectangle([92, 36, 108, 54], fill=(200, 58, 50, 255), outline=OUTLINE, width=2)                    # the stamp
    for y in (82, 90):                                                                                   # the address
        d.line([(30, y), (46, y - 3), (58, y + 1), (72, y - 2), (86, y)], fill=(60, 60, 80, 255), width=2)
    im.save(OUT + 'PitDrownedLetter.png')


def ownletter():
    # round 691: a crisp white envelope with a black mourning border, a dark blue wax seal and a looping address
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([14, 32, 114, 98], fill=(248, 246, 240, 255), outline=OUTLINE, width=4)
    d.rectangle([20, 38, 108, 92], outline=(30, 30, 34, 255), width=3)                                   # the black border
    d.line([(20, 38), (64, 66), (108, 38)], fill=(210, 206, 196, 255), width=2)                           # the flap
    d.ellipse([54, 56, 74, 76], fill=(40, 60, 120, 255), outline=OUTLINE, width=2)                       # the seal
    d.rectangle([90, 42, 104, 58], fill=(70, 110, 190, 255), outline=OUTLINE, width=2)                   # the stamp
    for y in (80, 87):
        d.line([(32, y), (46, y - 3), (58, y + 1), (72, y - 2), (84, y)], fill=(40, 40, 60, 255), width=2)
    im.save(OUT + 'PitOwnLetter.png')


def postmastershell():
    # round 693: a big green-brown turtle shell seen from above, pale seams across it like map folds
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([14, 20, 114, 108], fill=(74, 90, 58, 255), outline=OUTLINE, width=4)
    d.ellipse([24, 30, 104, 98], fill=(84, 102, 66, 255))
    for x in (44, 64, 84):                                                                               # the seams
        d.line([(x, 26), (x + 2, 102)], fill=(220, 214, 180, 255), width=3)
    for y in (46, 64, 82):
        d.line([(18, y), (110, y + 2)], fill=(220, 214, 180, 255), width=3)
    d.ellipse([14, 20, 114, 108], outline=OUTLINE, width=4)
    im.save(OUT + 'PitPostmasterShell.png')


def postbox():
    # round 693: the turtle shell on its side on an iron post, a slot in the top, a little door with a brass knob
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([58, 70, 70, 120], fill=(70, 74, 80, 255), outline=OUTLINE, width=3)                      # the post
    d.rectangle([44, 116, 84, 124], fill=(70, 74, 80, 255), outline=OUTLINE, width=2)
    d.ellipse([18, 12, 110, 82], fill=(74, 90, 58, 255), outline=OUTLINE, width=4)                       # the shell
    for x in (40, 64, 88):
        d.line([(x, 16), (x, 78)], fill=(220, 214, 180, 255), width=2)
    d.line([(22, 46), (106, 46)], fill=(220, 214, 180, 255), width=2)
    d.rectangle([44, 22, 84, 28], fill=(30, 30, 30, 255), outline=OUTLINE)                               # the slot
    d.rectangle([48, 50, 80, 74], fill=(110, 84, 54, 255), outline=OUTLINE, width=3)                     # the door
    d.ellipse([72, 58, 78, 64], fill=(200, 160, 70, 255), outline=OUTLINE)                               # its knob
    im.save(OUT + 'PitPostBox.png')


def mailbag():
    # round 697: a slumped grey-green canvas sack, the neck folded over under a brown leather strap with a brass buckle,
    # a patch of wet darker at the bottom, and the corner of a white envelope sticking out at the top
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(56, 30), (66, 14), (80, 16), (74, 34)], fill=(244, 240, 228, 255), outline=OUTLINE)        # the envelope
    d.line([(56, 30), (66, 14), (80, 16), (74, 34)], fill=OUTLINE, width=3)
    body = [(30, 34), (98, 34), (110, 76), (104, 110), (24, 110), (18, 76)]
    d.polygon(body, fill=(120, 136, 112, 255))
    d.polygon([(20, 88), (108, 88), (104, 110), (24, 110)], fill=(92, 106, 86, 255))                       # the wet
    for x in (40, 62, 84):                                                                                 # canvas creases
        d.line([(x, 52), (x + 4, 100)], fill=(100, 116, 94, 255), width=2)
    d.line(body + [body[0]], fill=OUTLINE, width=4)
    d.rectangle([26, 40, 102, 52], fill=(130, 84, 50, 255), outline=OUTLINE, width=3)                     # the strap
    d.rectangle([56, 37, 72, 55], fill=(222, 184, 80, 255), outline=OUTLINE, width=3)                     # the buckle
    d.line([(64, 40), (64, 52)], fill=OUTLINE, width=2)
    im.save(OUT + 'PitMailbag.png')


def stamp():
    # round 698: a postage stamp, square-on, a cream border nicked all round with perforations, a red field inside with
    # a little cream fish on it and a small cream value in the corner
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([22, 18, 106, 110], fill=(244, 236, 214, 255), outline=OUTLINE, width=3)
    for x in range(26, 106, 10):                                                                           # perforations
        for y in (18, 110):
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(0, 0, 0, 0))
    for y in range(22, 110, 10):
        for x in (22, 106):
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(0, 0, 0, 0))
    d.rectangle([32, 28, 96, 100], fill=(196, 52, 48, 255), outline=OUTLINE, width=2)
    d.ellipse([42, 54, 80, 74], fill=(244, 236, 214, 255))                                                 # the fish
    d.polygon([(78, 64), (90, 54), (90, 74)], fill=(244, 236, 214, 255))
    d.ellipse([48, 60, 53, 65], fill=(196, 52, 48, 255))
    d.rectangle([38, 86, 52, 94], fill=(244, 236, 214, 255))                                               # the value
    im.save(OUT + 'PitStamp.png')


def stampframe():
    # round 699: a dark wooden frame on a little stand, glass with a shine across it, and inside on cream a grid of
    # twelve tiny stamps in four by three, each a different colour (the twelve designs), the last one white
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(52, 100), (76, 100), (88, 122), (40, 122)], fill=(92, 58, 36, 255), outline=OUTLINE)       # the stand
    d.line([(52, 100), (76, 100), (88, 122), (40, 122), (52, 100)], fill=OUTLINE, width=3)
    d.rectangle([14, 14, 114, 104], fill=(92, 58, 36, 255), outline=OUTLINE, width=4)                     # the frame
    d.rectangle([24, 24, 104, 94], fill=(244, 236, 214, 255), outline=OUTLINE, width=2)
    cols = [(150, 90, 190), (70, 150, 80), (40, 40, 44), (60, 100, 200), (130, 130, 136), (120, 130, 60),
            (220, 180, 60), (150, 110, 70), (230, 140, 170), (60, 60, 140), (200, 50, 48), (252, 252, 252)]
    for i, c in enumerate(cols):
        x = 30 + (i % 4) * 18; y = 30 + (i // 4) * 21
        d.rectangle([x, y, x + 14, y + 16], fill=c + (255,), outline=OUTLINE, width=1)
    d.line([(30, 88), (96, 30)], fill=(255, 255, 255, 110), width=5)                                       # the shine on the glass
    im.save(OUT + 'PitStampFrame.png')


def goldfish():
    # round 701: a clear bag of water knotted at the top with a twist of string, a little orange goldfish in it, a
    # couple of bubbles, the water line near the top
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(56, 26), (72, 26), (66, 36), (62, 36)], fill=(230, 236, 240, 200), outline=OUTLINE)         # the knot
    d.line([(58, 24), (50, 14)], fill=(200, 60, 50, 255), width=3); d.line([(70, 24), (80, 14)], fill=(200, 60, 50, 255), width=3)
    d.ellipse([22, 34, 106, 120], fill=(200, 228, 244, 150), outline=OUTLINE, width=3)                   # the bag
    d.polygon([(46, 40), (82, 40), (100, 66), (28, 66)], fill=(200, 228, 244, 150))
    d.line([(46, 40), (28, 66)], fill=OUTLINE, width=3); d.line([(82, 40), (100, 66)], fill=OUTLINE, width=3)
    d.line([(46, 40), (62, 34)], fill=OUTLINE, width=3); d.line([(82, 40), (66, 34)], fill=OUTLINE, width=3)
    d.chord([24, 50, 104, 118], 0, 180, fill=(150, 200, 236, 170))                                        # the water
    d.ellipse([46, 76, 78, 96], fill=(240, 130, 40, 255), outline=OUTLINE, width=2)                       # the goldfish
    d.polygon([(76, 86), (92, 76), (90, 96)], fill=(240, 150, 60, 255), outline=OUTLINE)
    d.ellipse([52, 82, 57, 87], fill=OUTLINE)
    for bx, by, r in ((44, 70, 3), (40, 62, 2)): d.ellipse([bx - r, by - r, bx + r, by + r], outline=(255, 255, 255, 220), width=1)
    d.arc([30, 44, 60, 110], 120, 200, fill=(255, 255, 255, 200), width=3)                                # shine
    im.save(OUT + 'PitGoldfish.png')


def calliopepipe():
    # round 704: a short curved pipe of pale bone, ringed with brass at the wide end, the narrow end a mouthpiece,
    # a little musical note drifting from the bell
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(24, 100), (50, 84), (72, 60), (86, 36)], fill=OUTLINE, width=24)
    d.line([(24, 100), (50, 84), (72, 60), (86, 36)], fill=(236, 226, 204, 255), width=16)
    d.ellipse([70, 14, 108, 44], fill=(222, 184, 80, 255), outline=OUTLINE, width=4)                     # the brass-ringed bell
    d.ellipse([78, 20, 100, 38], fill=(60, 44, 36, 255))
    d.ellipse([16, 94, 32, 108], fill=(212, 200, 176, 255), outline=OUTLINE, width=3)                    # the mouthpiece
    for k in (0, 1):                                                                                      # rings along it
        x, y = 50 + k * 18, 84 - k * 22
        d.line([(x - 8, y - 8), (x + 8, y + 8)], fill=(200, 160, 70, 255), width=4)
    d.ellipse([104, 50, 114, 58], fill=OUTLINE); d.line([(113, 54), (113, 36), (120, 40)], fill=OUTLINE, width=3)   # a note
    im.save(OUT + 'PitCalliopePipe.png')


def steamorgan():
    # round 704: a fairground organ, wide, front-on: a red case with gold scrollwork, a row of brass pipes along the
    # top, two little carved figures either side with bells, and a painted panel in the middle
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    gold = (222, 184, 80, 255)
    for k in range(9):                                                                                    # the pipes
        x = 30 + k * 8; h = 30 - abs(k - 4) * 4
        d.rectangle([x, 44 - h, x + 6, 50], fill=gold, outline=OUTLINE, width=1)
    d.rectangle([14, 48, 114, 110], fill=(184, 40, 44, 255), outline=OUTLINE, width=4)                   # the case
    d.rectangle([38, 58, 90, 96], fill=(244, 232, 200, 255), outline=OUTLINE, width=3)                   # the painted panel
    d.ellipse([52, 66, 76, 86], fill=(60, 120, 170, 255), outline=OUTLINE, width=2)                      # a painted wheel on it
    for a in range(0, 360, 45):
        import math
        d.line([(64, 76), (64 + 10 * math.cos(math.radians(a)), 76 + 10 * math.sin(math.radians(a)))], fill=(244, 232, 200, 255), width=1)
    for fx in (24, 104):                                                                                  # the figures with bells
        d.ellipse([fx - 6, 58, fx + 6, 70], fill=(240, 210, 180, 255), outline=OUTLINE, width=2)
        d.rectangle([fx - 6, 70, fx + 6, 92], fill=(60, 90, 170, 255), outline=OUTLINE, width=2)
        d.ellipse([fx - 5, 96, fx + 5, 104], fill=gold, outline=OUTLINE, width=2)
    d.line([(14, 110), (114, 110)], fill=gold, width=4)
    d.rectangle([14, 110, 114, 118], fill=(120, 30, 34, 255), outline=OUTLINE, width=3)
    im.save(OUT + 'PitSteamOrgan.png')


def goldfishbowl():
    # round 706: a round glass bowl of water on a little wooden stand, a sprig of green weed and two pebbles, a bigger
    # orange goldfish, bubbles rising, the rim at the top
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(38, 104), (90, 104), (98, 120), (30, 120)], fill=(140, 96, 60, 255), outline=OUTLINE)      # the stand
    d.line([(38, 104), (90, 104), (98, 120), (30, 120), (38, 104)], fill=OUTLINE, width=3)
    d.ellipse([16, 16, 112, 110], fill=(200, 228, 244, 150), outline=OUTLINE, width=4)                     # the bowl
    d.chord([18, 28, 110, 108], 0, 180, fill=(140, 196, 234, 180))                                           # the water
    d.chord([18, 36, 110, 108], -10, 190, fill=(140, 196, 234, 120))
    d.ellipse([40, 18, 88, 30], fill=(40, 48, 56, 0), outline=OUTLINE, width=3)                            # the rim
    for x, h in ((44, 30), (52, 22)):                                                                       # weed
        d.line([(x, 102), (x - 4, 102 - h // 2), (x + 2, 102 - h)], fill=(70, 150, 70, 255), width=4)
    d.ellipse([70, 94, 82, 104], fill=(150, 140, 130, 255), outline=OUTLINE); d.ellipse([82, 96, 92, 104], fill=(190, 170, 140, 255), outline=OUTLINE)
    d.ellipse([46, 60, 86, 84], fill=(240, 130, 40, 255), outline=OUTLINE, width=2)                       # the goldfish
    d.polygon([(84, 72), (102, 60), (100, 84)], fill=(240, 150, 60, 255), outline=OUTLINE)
    d.polygon([(60, 62), (68, 52), (74, 62)], fill=(240, 150, 60, 255), outline=OUTLINE)
    d.ellipse([52, 66, 58, 72], fill=OUTLINE)
    for bx, by, r in ((44, 56, 3), (40, 46, 4), (44, 36, 2)): d.ellipse([bx - r, by - r, bx + r, by + r], outline=(255, 255, 255, 230), width=1)
    d.arc([24, 30, 64, 100], 130, 200, fill=(255, 255, 255, 200), width=3)                                  # shine
    im.save(OUT + 'PitGoldfishBowl.png')


def fairticket():
    # round 708: a small red paper ticket, notched at the ends, a cream panel with ADMIT ONE in dark marks and a number;
    # Graphic_StackCount: one ticket (_a), a little pile (_b), a fat roll of them (_c)
    def one(d, x, y, ang=0):
        d.polygon([(x, y), (x + 56, y), (x + 56, y + 8), (x + 52, y + 13), (x + 56, y + 18), (x + 56, y + 28), (x, y + 28), (x, y + 18), (x + 4, y + 13), (x, y + 8)],
                  fill=(200, 46, 44, 255), outline=OUTLINE)
        d.rectangle([x + 9, y + 5, x + 47, y + 23], fill=(244, 232, 200, 255))
        for k in range(5): d.rectangle([x + 12 + k * 6, y + 9, x + 15 + k * 6, y + 13], fill=OUTLINE)
        for k in range(3): d.rectangle([x + 18 + k * 6, y + 16, x + 21 + k * 6, y + 20], fill=(200, 46, 44, 255))
    import os
    os.makedirs(OUT + 'PitFairTicket', exist_ok=True)
    for suffix, spots in (('_a', [(36, 50)]), ('_b', [(30, 64), (40, 50), (34, 36)]), ('_c', [(26, 76), (40, 66), (30, 54), (44, 42), (34, 30), (38, 18)])):
        im = Image.new('RGBA', (128, 128), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
        for x, y in spots: one(d, x, y)
        im.save(OUT + 'PitFairTicket/PitFairTicket' + suffix + '.png')


def menagerieboard():
    # round 711: a long painted board on two short posts, red with a gold line round it, a row of cream curly letters
    # (dashes and loops), wide (drawn for a 2x1 building)
    S = 256
    im = Image.new('RGBA', (S, 128), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for x in (52, 204):
        d.rectangle([x - 6, 78, x + 6, 124], fill=(120, 86, 56, 255), outline=OUTLINE, width=3)
    d.rounded_rectangle([12, 20, 244, 86], radius=10, fill=(190, 48, 44, 255), outline=OUTLINE, width=5)
    d.rounded_rectangle([22, 28, 234, 78], radius=6, outline=(222, 184, 80, 255), width=3)
    import random
    r = random.Random(711)
    for k in range(13):
        x = 36 + k * 15
        if r.random() < 0.4: d.arc([x, 40, x + 12, 66], 0, 330, fill=(244, 232, 200, 255), width=3)
        else: d.line([(x, 64), (x + 6, 42), (x + 12, 64)], fill=(244, 232, 200, 255), width=3)
    im.save(OUT + 'PitMenagerieBoard.png')


def jumbobroom():
    # round 713: a broom laid diagonally: a short wooden stick, bound with twine at the head, and a fan of long stiff
    # grey whiskers spreading from it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(16, 112), (62, 66)], fill=OUTLINE, width=12); d.line([(16, 112), (62, 66)], fill=(150, 104, 64, 255), width=7)   # the stick
    for k in range(-5, 6):                                                                                 # the whiskers
        ex, ey = 102 + k * 6, 26 + k * 6
        d.line([(66, 62), (ex, ey)], fill=OUTLINE, width=4); d.line([(66, 62), (ex, ey)], fill=(190, 192, 196, 255), width=2)
    for k in range(3):                                                                                      # twine
        o = k * 5
        d.line([(54 + o, 66 - o), (66 + o, 78 - o)], fill=OUTLINE, width=5); d.line([(54 + o, 66 - o), (66 + o, 78 - o)], fill=(210, 180, 120, 255), width=3)
    im.save(OUT + 'PitJumboBroom.png')


def keeperkeys():
    # round 715: a big dark iron ring with five old keys hanging off it, each with a small brass tag
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([34, 10, 94, 58], outline=OUTLINE, width=8); d.ellipse([34, 10, 94, 58], outline=(90, 90, 96, 255), width=4)   # the ring
    import math
    for k in range(5):
        a = math.radians(200 + k * 35)
        x0, y0 = 64 + 30 * math.cos(a) * -1, 34 + 24 * math.sin(a) * -1
        x1, y1 = x0 + (k - 2) * 8, y0 + 56
        d.line([(x0, y0), (x1, y1)], fill=OUTLINE, width=7); d.line([(x0, y0), (x1, y1)], fill=(110, 110, 118, 255), width=4)  # the shank
        d.rectangle([x1 - 2, y1 - 10, x1 + 8, y1 - 4], fill=(110, 110, 118, 255), outline=OUTLINE)                                 # the bit
        d.ellipse([x0 - 7, y0 + 2, x0 + 7, y0 + 16], fill=(110, 110, 118, 255), outline=OUTLINE, width=2)                       # the bow
        d.rectangle([x0 + 6, y0 + 16, x0 + 14, y0 + 24], fill=(222, 184, 80, 255), outline=OUTLINE)                              # tag
    im.save(OUT + 'PitKeeperKeys.png')


def mermaidscale():
    # round 718: one big rounded scale, a fan shape, green at the base shading to silver at the rounded edge, with fine
    # ridges and an iridescent sheen (pink, blue, gold streaks)
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.pieslice([14, 14, 114, 114], 200, 340, fill=(60, 150, 120, 255), outline=OUTLINE, width=4)
    d.pieslice([24, 24, 104, 104], 205, 335, fill=(110, 186, 160, 255))
    d.pieslice([38, 38, 90, 90], 210, 330, fill=(190, 220, 214, 255))
    import math
    for a in range(212, 332, 12):                                                                          # ridges
        r = math.radians(a)
        d.line([(64, 64), (64 + 48 * math.cos(r), 64 + 48 * math.sin(r))], fill=(40, 110, 90, 200), width=1)
    for col, a in (((240, 160, 200, 170), 235), ((140, 190, 250, 170), 270), ((240, 210, 120, 170), 305)):  # the sheen
        r = math.radians(a)
        d.line([(64 + 20 * math.cos(r), 64 + 20 * math.sin(r)), (64 + 46 * math.cos(r), 64 + 46 * math.sin(r))], fill=col, width=5)
    d.arc([14, 14, 114, 114], 200, 340, fill=(230, 236, 240, 255), width=3)
    d.ellipse([58, 58, 70, 70], fill=(40, 110, 90, 255), outline=OUTLINE, width=2)
    im = im.crop((0, 8, 128, 76)).resize((128, 68)); out = Image.new('RGBA', (128, 128), (0, 0, 0, 0)); out.paste(im, (0, 30))
    out.save(OUT + 'PitMermaidScale.png')


def paradedrum():
    # round 719: a big bass drum seen three-quarter on: the red shell showing as a deep crescent on the left, laced with
    # gold rope in zigzags, a cream head on the right with a simple painted maned beast's face, a padded beater by it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    import math
    d.ellipse([6, 18, 82, 118], fill=(184, 40, 44, 255), outline=OUTLINE, width=4)                         # the back rim
    d.polygon([(44, 18), (80, 18), (80, 118), (44, 118)], fill=(184, 40, 44, 255))                          # the shell
    d.line([(44, 18), (80, 18)], fill=OUTLINE, width=4); d.line([(44, 118), (80, 118)], fill=OUTLINE, width=4)
    for k in range(6):                                                                                      # the rope zigzag on the shell
        y = 24 + k * 16
        d.line([(16 if k % 2 else 70, y), (70 if k % 2 else 16, y + 16)], fill=(222, 184, 80, 255), width=3)
    d.ellipse([38, 18, 120, 118], fill=(244, 232, 200, 255), outline=OUTLINE, width=4)                     # the head
    d.ellipse([42, 22, 116, 114], outline=(222, 184, 80, 255), width=4)                                    # the hoop
    d.ellipse([58, 46, 100, 90], fill=(222, 150, 60, 255), outline=OUTLINE, width=2)                       # the beast's mane
    d.ellipse([67, 55, 91, 81], fill=(240, 200, 110, 255), outline=OUTLINE, width=2)                       # its face
    d.ellipse([72, 62, 76, 66], fill=OUTLINE); d.ellipse([82, 62, 86, 66], fill=OUTLINE)
    d.polygon([(77, 70), (81, 70), (79, 74)], fill=OUTLINE)
    d.line([(4, 124), (24, 92)], fill=OUTLINE, width=6); d.line([(4, 124), (24, 92)], fill=(150, 104, 64, 255), width=3)   # the beater
    d.ellipse([16, 80, 32, 96], fill=(240, 236, 226, 255), outline=OUTLINE, width=2)
    im.save(OUT + 'PitParadeDrum.png')


def platformticket():
    # round 721: a stiff buff card ticket, square-cornered, a green band across the middle, dark print marks above and
    # below, and a round punch hole near one end (the guard shark punches it)
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([26, 40, 102, 88], fill=(226, 206, 160, 255), outline=OUTLINE, width=4)
    d.rectangle([28, 58, 100, 70], fill=(62, 128, 84, 255))
    for k in range(6): d.rectangle([36 + k * 8, 46, 41 + k * 8, 52], fill=OUTLINE)
    for k in range(4): d.rectangle([36 + k * 8, 76, 41 + k * 8, 81], fill=OUTLINE)
    d.ellipse([86, 74, 96, 84], fill=(0, 0, 0, 0), outline=OUTLINE, width=2)
    im.save(OUT + 'PitPlatformTicket.png')


def seasonticket():
    # round 723: a small brown leather wallet opened flat, and in its window a dark blue card with a gold edge, gold
    # print marks, and a gold crest (a little wheel) in the middle
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([16, 34, 112, 94], radius=8, fill=(120, 74, 44, 255), outline=OUTLINE, width=4)
    d.line([(64, 36), (64, 92)], fill=(84, 50, 30, 255), width=3)
    d.rectangle([70, 42, 106, 86], fill=(36, 48, 110, 255), outline=(222, 184, 80, 255), width=3)
    for k in range(3): d.rectangle([76, 48 + k * 6, 100, 50 + k * 6], fill=(222, 184, 80, 255))
    d.ellipse([80, 64, 96, 80], outline=(222, 184, 80, 255), width=2)
    for k in range(4):
        import math
        r = math.radians(k * 45)
        d.line([(88 - 7 * math.cos(r), 72 - 7 * math.sin(r)), (88 + 7 * math.cos(r), 72 + 7 * math.sin(r))], fill=(222, 184, 80, 255), width=1)
    for k in range(3): d.line([(24, 50 + k * 12), (56, 50 + k * 12)], fill=(96, 58, 34, 255), width=2)
    im.save(OUT + 'PitSeasonTicket.png')


def souvenirglobe():
    # round 724: a glass snow globe on a red-brown wooden base with a cream label band; inside, a tiny station (a grey
    # building with a green pitched roof and a lit window), snow flecks, and a white highlight on the glass
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(30, 110), (98, 110), (90, 86), (38, 86)], fill=(140, 70, 50, 255), outline=OUTLINE)
    d.rectangle([40, 94, 88, 102], fill=(244, 232, 200, 255))
    for k in range(5): d.rectangle([46 + k * 8, 97, 50 + k * 8, 99], fill=OUTLINE)
    d.ellipse([28, 18, 100, 90], fill=(180, 214, 230, 200), outline=OUTLINE, width=4)
    d.rectangle([48, 58, 80, 80], fill=(150, 150, 156, 255), outline=OUTLINE, width=2)
    d.polygon([(44, 60), (64, 44), (84, 60)], fill=(70, 130, 90, 255), outline=OUTLINE)
    d.rectangle([60, 64, 68, 72], fill=(250, 210, 110, 255))
    d.rectangle([36, 80, 92, 84], fill=(236, 240, 244, 255))
    import random
    r = random.Random(724)
    for k in range(18):
        x, y = r.randint(40, 88), r.randint(28, 76)
        if (x - 64) ** 2 + (y - 54) ** 2 < 900: d.ellipse([x - 1, y - 1, x + 1, y + 1], fill=(255, 255, 255, 255))
    d.arc([36, 26, 92, 82], 200, 250, fill=(255, 255, 255, 230), width=4)
    im.save(OUT + 'PitSouvenirGlobe.png')


def evercoal():
    # round 725: a faceted black lump of coal with glowing ember-orange cracks and a soft orange halo round it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for r, al in ((52, 40), (44, 60)): d.ellipse([64 - r, 66 - r, 64 + r, 66 + r], fill=(255, 140, 50, al))
    pts = [(34, 76), (40, 46), (62, 32), (88, 40), (98, 66), (86, 92), (54, 96)]
    d.polygon(pts, fill=(34, 32, 36, 255), outline=OUTLINE)
    d.polygon([(40, 46), (62, 32), (70, 50), (50, 60)], fill=(58, 56, 62, 255))
    d.polygon([(70, 50), (88, 40), (98, 66), (78, 70)], fill=(46, 44, 50, 255))
    for seg in (((50, 60), (60, 72), (56, 88)), ((70, 50), (78, 70), (88, 82)), ((60, 72), (78, 70))):
        d.line(seg, fill=(255, 150, 50, 255), width=4); d.line(seg, fill=(255, 226, 140, 255), width=1)
    im.save(OUT + 'PitEverCoal.png')


def losttrunk():
    # round 727: a steamer trunk three-quarter on, brown canvas body, a darker domed lid, brass corners, two leather
    # straps over it, and a brown paper label on a string at the handle
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([18, 58, 104, 108], fill=(150, 110, 70, 255), outline=OUTLINE, width=4)                   # body
    d.polygon([(104, 58), (116, 48), (116, 98), (104, 108)], fill=(118, 84, 52, 255), outline=OUTLINE)     # side
    d.chord([18, 30, 104, 86], 180, 360, fill=(110, 74, 46, 255), outline=OUTLINE, width=4)                # lid
    d.polygon([(104, 58), (116, 48), (110, 38), (98, 40)], fill=(92, 62, 38, 255), outline=OUTLINE)
    d.line([(18, 58), (104, 58)], fill=OUTLINE, width=3)
    for x in (40, 80):                                                                                   # straps
        d.rectangle([x - 5, 34, x + 5, 108], fill=(70, 44, 28, 255), outline=OUTLINE, width=2)
        d.rectangle([x - 6, 62, x + 6, 70], fill=(220, 180, 80, 255), outline=OUTLINE, width=1)
    for (x, y) in ((18, 108), (104, 108), (18, 58), (104, 58)):                                           # corners
        d.rectangle([x - 5, y - 5, x + 5, y + 5], fill=(222, 184, 80, 255), outline=OUTLINE, width=1)
    d.line([(60, 58), (60, 76)], fill=(40, 30, 20, 255), width=2)
    d.polygon([(56, 76), (70, 74), (72, 92), (58, 94)], fill=(204, 170, 120, 255), outline=OUTLINE)       # label
    for k in range(3): d.line([(60, 80 + k * 4), (68, 79 + k * 4)], fill=OUTLINE, width=1)
    im.save(OUT + 'PitLostTrunk.png')


def linemap():
    # round 729: a dark green frame on a little stand, a cream sheet with a red main line snaking across it, a blue
    # and a black branch, little white circles with dark rims for stations, tiny dash labels, and one open circle at
    # the end of the red line with no label
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(52, 104), (76, 104), (84, 120), (44, 120)], fill=(50, 80, 60, 255), outline=OUTLINE)
    d.rectangle([12, 14, 116, 106], fill=(52, 92, 66, 255), outline=OUTLINE, width=4)
    d.rectangle([22, 24, 106, 96], fill=(242, 232, 206, 255))
    red = [(28, 80), (44, 70), (56, 74), (68, 56), (84, 52), (98, 34)]
    d.line(red, fill=(200, 50, 44, 255), width=4)
    d.line([(56, 74), (64, 90), (84, 88)], fill=(60, 100, 190, 255), width=3)
    d.line([(68, 56), (52, 38), (34, 34)], fill=(40, 40, 44, 255), width=3)
    for (x, y) in red[:-1] + [(64, 90), (84, 88), (52, 38), (34, 34)]:
        d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=(255, 255, 255, 255), outline=OUTLINE, width=2)
        d.line([(x + 6, y - 6), (x + 14, y - 6)], fill=(90, 80, 70, 255), width=1)
    x, y = red[-1]
    d.ellipse([x - 5, y - 5, x + 5, y + 5], fill=(242, 232, 206, 255), outline=(200, 50, 44, 255), width=2)
    d.line([(24, 26), (104, 94)], fill=(255, 255, 255, 60), width=6)
    im.save(OUT + 'PitLineMap.png')


def keeperlog():
    # round 731: a thick closed logbook three-quarter on, dark green cloth cover, a red spine, cream page edges, a gold
    # title panel on the cover, and a ribbon marker hanging out at the bottom
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(30, 30), (96, 22), (104, 98), (38, 106)], fill=(236, 226, 196, 255), outline=OUTLINE)     # pages
    for k in range(4): d.line([(96 + 2, 30 + k * 18), (103, 30 + k * 18 + 4)], fill=(190, 178, 150, 255), width=1)
    d.polygon([(24, 32), (90, 24), (98, 100), (32, 108)], fill=(46, 90, 62, 255), outline=OUTLINE)         # cover
    d.polygon([(24, 32), (32, 30), (40, 106), (32, 108)], fill=(170, 46, 40, 255), outline=OUTLINE)        # spine
    d.polygon([(46, 44), (80, 40), (82, 58), (48, 62)], fill=(210, 176, 80, 255), outline=OUTLINE)         # title panel
    for k in range(2): d.line([(52, 49 + k * 6), (76, 46 + k * 6)], fill=(90, 66, 30, 255), width=2)
    d.polygon([(70, 102), (76, 101), (78, 120), (74, 116), (72, 121)], fill=(170, 46, 40, 255), outline=OUTLINE)   # ribbon
    im.save(OUT + 'PitKeeperLog.png')


def lensglass():
    # round 732: a curved wedge of thick clear pale-blue glass, ridged in concentric arcs, with a white glint and a
    # small rainbow band thrown off one edge
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for k, col in enumerate([(240, 80, 80, 160), (250, 180, 60, 160), (240, 240, 90, 160), (90, 210, 110, 160), (80, 150, 240, 160), (160, 100, 220, 160)]):
        d.line([(64, 76), (88 + k * 6, 120)], fill=col, width=3)
    d.pieslice([10, 20, 118, 128], 215, 325, fill=(200, 226, 240, 220), outline=OUTLINE, width=4)
    for r in (40, 30, 20):
        d.arc([64 - r - 10, 74 - r - 10, 64 + r + 10, 74 + r + 10], 218, 322, fill=(150, 190, 214, 255), width=3)
    d.arc([22, 32, 106, 116], 235, 265, fill=(255, 255, 255, 255), width=4)
    im.save(OUT + 'PitLensGlass.png')


def falselight():
    # round 733: a round glowing yellow bulb on a short curved dark stalk with a ragged base, a warm halo round the bulb
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(52, 108), (56, 84), (66, 64), (74, 52)], fill=OUTLINE, width=9)
    d.line([(52, 108), (56, 84), (66, 64), (74, 52)], fill=(40, 36, 44, 255), width=5)
    d.polygon([(40, 110), (52, 102), (64, 110), (56, 116), (48, 114)], fill=(40, 36, 44, 255), outline=OUTLINE)
    for r, al in ((34, 50), (26, 80)): d.ellipse([78 - r, 42 - r, 78 + r, 42 + r], fill=(255, 210, 110, al))
    d.ellipse([64, 28, 92, 56], fill=(255, 214, 100, 255), outline=OUTLINE, width=3)
    d.ellipse([70, 33, 80, 43], fill=(255, 246, 200, 255))
    im.save(OUT + 'PitFalseLight.png')


def lighthouselamp():
    # round 736: a little lighthouse drawn 1x2 (128x256): a stone base, a tapering tower in red and white bands, a
    # railed gallery, a glass lamp room glowing warm yellow with a halo, and a dark domed cap
    W, H = 128, 256
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for r, al in ((46, 40), (34, 70)): d.ellipse([64 - r, 62 - r, 64 + r, 62 + r], fill=(255, 220, 140, al))
    d.rectangle([30, 226, 98, 248], fill=(120, 116, 110, 255), outline=OUTLINE, width=4)
    top, bot = 96, 226
    for k in range(5):
        y0 = top + (bot - top) * k / 5; y1 = top + (bot - top) * (k + 1) / 5
        w0 = 20 + 14 * k / 5; w1 = 20 + 14 * (k + 1) / 5
        col = (200, 52, 46, 255) if k % 2 == 0 else (240, 236, 228, 255)
        d.polygon([(64 - w0, y0), (64 + w0, y0), (64 + w1, y1), (64 - w1, y1)], fill=col)
    d.polygon([(44, top), (84, top), (98, bot), (30, bot)], outline=OUTLINE)
    d.line([(44, top), (30, bot)], fill=OUTLINE, width=4); d.line([(84, top), (98, bot)], fill=OUTLINE, width=4)
    d.rectangle([34, 88, 94, 98], fill=(50, 50, 56, 255), outline=OUTLINE, width=3)                     # gallery
    for x in range(38, 92, 8): d.line([(x, 78), (x, 88)], fill=OUTLINE, width=2)
    d.line([(36, 78), (92, 78)], fill=OUTLINE, width=2)
    d.rectangle([46, 46, 82, 88], fill=(255, 226, 130, 255), outline=OUTLINE, width=4)                 # lamp room
    d.line([(64, 46), (64, 88)], fill=OUTLINE, width=2)
    d.ellipse([56, 58, 72, 74], fill=(255, 250, 220, 255))
    d.chord([42, 26, 86, 66], 180, 360, fill=(40, 40, 46, 255), outline=OUTLINE, width=4)              # cap
    d.ellipse([60, 18, 68, 26], fill=(40, 40, 46, 255), outline=OUTLINE, width=2)
    im.save(OUT + 'PitLighthouseLamp.png')


def wicklight():
    # round 737: a small curl of dark wick with a teardrop flame of warm light on top and a soft halo
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for r, al in ((34, 40), (24, 70)): d.ellipse([64 - r, 54 - r, 64 + r, 54 + r], fill=(255, 190, 90, al))
    d.arc([50, 70, 78, 104], 200, 520, fill=OUTLINE, width=8)
    d.arc([50, 70, 78, 104], 200, 520, fill=(50, 40, 36, 255), width=4)
    d.polygon([(64, 30), (76, 54), (72, 68), (56, 68), (52, 54)], fill=(255, 176, 60, 255), outline=OUTLINE)
    d.polygon([(64, 42), (70, 56), (66, 64), (60, 64), (58, 56)], fill=(255, 240, 180, 255))
    im.save(OUT + 'PitWickLight.png')


def keepertelescope():
    # round 739: a brass telescope on a wooden tripod, angled up to the right, three tapering brass sections with dark
    # rings, a lens glint at the big end, a little eyepiece at the small end
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for (x0, x1) in ((64, 34), (64, 94), (64, 66)):                                                       # tripod legs
        d.line([(64, 70), (x1, 120)], fill=OUTLINE, width=8); d.line([(64, 70), (x1, 120)], fill=(130, 90, 50, 255), width=4)
    d.ellipse([58, 64, 70, 76], fill=(110, 76, 42, 255), outline=OUTLINE, width=2)
    import math
    ang = math.radians(-28)
    ux, uy = math.cos(ang), math.sin(ang)
    px, py = -uy, ux
    def seg(t0, t1, w0, w1, col):
        cx, cy = 64, 70
        pts = [(cx + ux * t0 + px * w0, cy + uy * t0 + py * w0), (cx + ux * t1 + px * w1, cy + uy * t1 + py * w1),
               (cx + ux * t1 - px * w1, cy + uy * t1 - py * w1), (cx + ux * t0 - px * w0, cy + uy * t0 - py * w0)]
        d.polygon(pts, fill=col, outline=OUTLINE)
    seg(-44, -18, 5, 7, (200, 160, 70, 255))
    seg(-20, 14, 8, 10, (214, 176, 80, 255))
    seg(12, 50, 11, 13, (226, 190, 90, 255))
    for t in (-18, 13, 50):
        cx, cy = 64 + ux * t, 70 + uy * t
        d.line([(cx + px * 13, cy + py * 13), (cx - px * 13, cy - py * 13)], fill=(90, 66, 30, 255), width=3)
    ex, ey = 64 + ux * 50, 70 + uy * 50
    d.ellipse([ex - 6, ey - 12, ex + 6, ey + 12], fill=(190, 220, 240, 255), outline=OUTLINE, width=2)
    d.line([(ex - 2, ey - 6), (ex + 1, ey - 9)], fill=(255, 255, 255, 255), width=2)
    im.save(OUT + 'PitKeeperTelescope.png')


def lifeguardwhistle():
    # round 741: a chrome sports whistle side-on (a round chamber and a mouthpiece), a highlight, and a red cord looped
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.arc([18, 20, 86, 96], 120, 400, fill=OUTLINE, width=7); d.arc([18, 20, 86, 96], 120, 400, fill=(200, 50, 46, 255), width=4)
    d.rectangle([62, 56, 110, 72], fill=(196, 202, 210, 255), outline=OUTLINE, width=3)
    d.ellipse([40, 50, 82, 92], fill=(206, 212, 220, 255), outline=OUTLINE, width=4)
    d.ellipse([54, 60, 66, 72], fill=(30, 30, 36, 255))
    d.arc([46, 56, 76, 86], 200, 260, fill=(255, 255, 255, 255), width=3)
    d.line([(66, 60), (106, 60)], fill=(255, 255, 255, 220), width=2)
    d.ellipse([58, 54, 66, 62], fill=(170, 176, 184, 255), outline=OUTLINE, width=2)
    im.save(OUT + 'PitLifeguardWhistle.png')


def deckchair():
    # round 742: a deckchair three-quarter on: a wooden frame (two side rails slanting back, a front bar, a rear leg) and
    # a sagging canvas sling striped red and cream
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wood = (170, 120, 70, 255)
    for (a, b) in (((26, 108), (60, 26)), ((80, 112), (108, 34)), ((40, 110), (100, 78)), ((22, 84), (90, 112))):
        d.line([a, b], fill=OUTLINE, width=9); d.line([a, b], fill=wood, width=5)
    sling = [(60, 28), (106, 36), (96, 96), (44, 90)]
    d.polygon(sling, fill=(236, 222, 190, 255), outline=OUTLINE)
    for k in range(0, 5, 2):
        t0, t1 = k / 5.0, (k + 1) / 5.0
        def lerp(p, q, t): return (p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t)
        d.polygon([lerp(sling[0], sling[3], t0), lerp(sling[1], sling[2], t0), lerp(sling[1], sling[2], t1), lerp(sling[0], sling[3], t1)], fill=(200, 60, 52, 255))
    d.polygon(sling, outline=OUTLINE)
    d.line([(60, 26), (108, 34)], fill=OUTLINE, width=6); d.line([(60, 26), (108, 34)], fill=wood, width=3)
    im.save(OUT + 'PitDeckchair.png')


def galacup():
    # round 749: a two-handled silver cup on a black plinth, dented, with an engraved band and a ribbon
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    silver, shade, hi = (206, 212, 220, 255), (150, 158, 170, 255), (246, 248, 252, 255)
    d.rectangle([36, 100, 92, 120], fill=(34, 30, 34, 255), outline=OUTLINE, width=4)                   # the plinth
    d.rectangle([46, 90, 82, 102], fill=shade, outline=OUTLINE, width=3)                                # the foot
    d.rectangle([58, 72, 70, 92], fill=silver, outline=OUTLINE, width=3)                                # the stem
    for side in (-1, 1):                                                                                 # the handles
        cx = 64 + side * 34
        d.arc([cx - 14, 26, cx + 14, 62], 90 if side > 0 else 270, 270 if side > 0 else 90, fill=OUTLINE, width=9)
        d.arc([cx - 14, 26, cx + 14, 62], 90 if side > 0 else 270, 270 if side > 0 else 90, fill=silver, width=4)
    d.polygon([(34, 18), (94, 18), (86, 58), (74, 72), (54, 72), (42, 58)], fill=silver, outline=OUTLINE)   # the bowl
    d.line([(34, 18), (94, 18)], fill=OUTLINE, width=5)
    d.rectangle([40, 34, 88, 44], fill=shade)                                                            # the engraved band
    for k in range(6): d.line([(44 + k * 7, 37), (48 + k * 7, 37)], fill=(110, 116, 128, 255), width=2)
    d.polygon([(42, 24), (50, 24), (54, 60), (48, 60)], fill=hi)                                         # the shine
    d.polygon([(74, 48), (82, 50), (78, 56)], fill=shade)                                                # a dent
    d.polygon([(60, 74), (68, 74), (74, 98), (64, 92), (54, 98)], fill=(40, 110, 200, 255), outline=OUTLINE)  # a blue ribbon
    im.save(OUT + 'PitGalaCup.png')


def present():
    # round 752: a box wrapped in red paper, seen a little from above, a gold ribbon both ways and a big bow, a brown tag
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    red, dark, gold = (200, 40, 44, 255), (150, 24, 30, 255), (236, 196, 80, 255)
    d.polygon([(22, 50), (64, 34), (106, 50), (64, 66)], fill=(226, 70, 70, 255), outline=OUTLINE)       # the lid
    d.polygon([(22, 50), (64, 66), (64, 116), (22, 98)], fill=red, outline=OUTLINE)                       # left side
    d.polygon([(64, 66), (106, 50), (106, 98), (64, 116)], fill=dark, outline=OUTLINE)                    # right side
    d.line([(43, 42), (85, 58)], fill=gold, width=7); d.line([(85, 42), (43, 58)], fill=gold, width=7)     # ribbon on the lid
    d.line([(43, 58), (43, 107)], fill=gold, width=7); d.line([(85, 58), (85, 107)], fill=gold, width=7)  # ribbon down the sides
    for (cx, cy) in ((54, 40), (74, 40)):                                                                 # the bow
        d.ellipse([cx - 12, cy - 12, cx + 12, cy + 6], fill=gold, outline=OUTLINE, width=3)
    d.ellipse([58, 38, 70, 50], fill=(250, 216, 110, 255), outline=OUTLINE, width=2)
    d.line([(90, 74), (110, 86)], fill=(200, 190, 170, 255), width=2)                                     # the tag's string
    d.polygon([(106, 82), (122, 90), (118, 104), (102, 96)], fill=(214, 180, 130, 255), outline=OUTLINE)  # the tag
    im.save(OUT + 'PitPresent.png')


def floorwalkerbadge():
    # round 755: an oval brass name badge seen face-on, a darker rim, two lines of engraving and a pin behind it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(26, 52), (104, 52)], fill=(160, 160, 166, 255), width=4)                                     # the pin
    d.ellipse([18, 34, 110, 94], fill=(150, 112, 40, 255), outline=OUTLINE, width=4)                      # the rim
    d.ellipse([26, 41, 102, 87], fill=(222, 182, 82, 255))                                                # the face
    d.line([(38, 56), (90, 56)], fill=(110, 76, 24, 255), width=4)                                        # FLOORWALKER
    d.line([(46, 70), (82, 70)], fill=(110, 76, 24, 255), width=3)                                        # MAY I HELP YOU?
    d.ellipse([34, 44, 52, 52], fill=(250, 226, 150, 255))                                                # the shine
    im.save(OUT + 'PitFloorwalkerBadge.png')


def hatbox():
    # round 756: a round hatbox a little from above, banded cream and dusty pink, its lid with a rim, a cord handle
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cream, pink, rim = (240, 226, 206, 255), (210, 150, 160, 255), (196, 130, 140, 255)
    d.rectangle([22, 58, 106, 104], fill=cream)                                                         # the drum
    for k in range(3): d.rectangle([22, 64 + k * 14, 106, 70 + k * 14], fill=pink)                       # its bands
    d.ellipse([22, 92, 106, 116], fill=cream, outline=OUTLINE, width=4)                                 # the bottom edge
    d.line([(22, 58), (22, 104)], fill=OUTLINE, width=4); d.line([(106, 58), (106, 104)], fill=OUTLINE, width=4)
    for k in range(3): d.rectangle([24, 64 + k * 14, 104, 70 + k * 14], fill=pink)
    d.ellipse([16, 40, 112, 72], fill=rim, outline=OUTLINE, width=4)                                    # the lid's rim
    d.ellipse([20, 36, 108, 64], fill=cream, outline=OUTLINE, width=3)                                  # the lid's top
    d.arc([46, 14, 82, 56], 190, 350, fill=OUTLINE, width=7); d.arc([46, 14, 82, 56], 190, 350, fill=(150, 90, 100, 255), width=3)  # cord handle
    im.save(OUT + 'PitHatbox.png')


def till():
    # round 759: a brass cash register three-quarter on: a scrolled brass body, rows of round white keys, a little
    # price window on top with a number showing, and the drawer at the bottom slightly open
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass, dark, hi = (206, 164, 70, 255), (150, 112, 40, 255), (246, 216, 130, 255)
    d.rectangle([24, 92, 104, 116], fill=dark, outline=OUTLINE, width=4)                                  # the drawer
    d.rectangle([54, 100, 74, 106], fill=(240, 220, 160, 255), outline=OUTLINE, width=2)                  # its handle
    d.polygon([(20, 92), (108, 92), (98, 44), (30, 44)], fill=brass, outline=OUTLINE)                     # the body, raked
    for row in range(3):                                                                                  # the keys
        for col in range(5):
            x, y = 38 + col * 12 + row * 2, 54 + row * 12
            d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=(246, 244, 236, 255), outline=OUTLINE, width=2)
    d.rectangle([42, 16, 86, 44], fill=brass, outline=OUTLINE, width=4)                                   # the top
    d.rectangle([48, 22, 80, 36], fill=(30, 30, 34, 255))                                                 # the price window
    d.line([(52, 29), (58, 29)], fill=(240, 236, 220, 255), width=3); d.line([(64, 29), (76, 29)], fill=(240, 236, 220, 255), width=3)
    for (cx, cy) in ((36, 30), (92, 30)):                                                                 # scrolls
        d.arc([cx - 8, cy - 8, cx + 8, cy + 8], 0, 300, fill=OUTLINE, width=5); d.arc([cx - 8, cy - 8, cx + 8, cy + 8], 0, 300, fill=hi, width=2)
    d.line([(32, 50), (28, 86)], fill=hi, width=3)                                                        # the shine
    im.save(OUT + 'PitTill.png')


def neverglobe():
    # round 763: a dark blue celestial globe on a brass stand with a brass meridian ring, gold stars joined into a few
    # constellations on one side, the rest blank
    S = 128
    rnd = random.Random(763)
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass = (206, 164, 70, 255)
    d.ellipse([40, 108, 88, 120], fill=brass, outline=OUTLINE, width=3)                                   # the foot
    d.rectangle([60, 88, 68, 112], fill=brass, outline=OUTLINE, width=2)                                  # the stem
    d.ellipse([28, 18, 100, 90], fill=(26, 36, 86, 255), outline=OUTLINE, width=4)                        # the globe
    d.arc([22, 12, 106, 96], 120, 420, fill=OUTLINE, width=7); d.arc([22, 12, 106, 96], 120, 420, fill=brass, width=3)   # the ring
    for k in range(3):                                                                                    # constellations
        ox, oy = 40 + k * 10, 32 + k * 14
        pts = [(ox + rnd.randint(0, 16), oy + rnd.randint(0, 12)) for _ in range(4)]
        for a_, b_ in zip(pts, pts[1:]): d.line([a_, b_], fill=(200, 170, 90, 255), width=1)
        for x, y in pts: d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(250, 220, 120, 255))
    d.arc([36, 26, 92, 82], 200, 250, fill=(90, 110, 180, 255), width=3)                                  # the shine
    im.save(OUT + 'PitNeverGlobe.png')


def moonpiece():
    # round 765: a round pale grey-white stone, pocked with little craters, with a soft white glow round it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    g.ellipse([14, 14, 114, 114], fill=(220, 230, 255, 90)); glow = glow.filter(ImageFilter.GaussianBlur(10))
    im.alpha_composite(glow); d = ImageDraw.Draw(im)
    d.ellipse([28, 28, 100, 100], fill=(222, 222, 216, 255), outline=OUTLINE, width=4)
    for (cx, cy, r) in ((50, 48, 9), (76, 60, 6), (58, 78, 11), (82, 84, 5), (44, 70, 4), (70, 40, 4)):
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(176, 176, 172, 255))
        d.arc([cx - r, cy - r, cx + r, cy + r], 200, 340, fill=(140, 140, 136, 255), width=2)
    d.arc([34, 34, 94, 94], 200, 260, fill=(250, 250, 246, 255), width=3)
    im.save(OUT + 'PitMoonPiece.png')


def projectorlens():
    # round 767: a squat black iron stand with a round lens in a collar on top, faint stars spilling up out of it
    S = 128
    rnd = random.Random(767)
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    iron = (40, 42, 52, 255)
    d.polygon([(64, 64), (20, 6), (108, 6)], fill=(140, 160, 240, 50))                                     # the beam
    for k in range(14):
        x, y = rnd.randint(26, 102), rnd.randint(6, 46)
        d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(236, 240, 255, 230))
    d.ellipse([34, 104, 94, 120], fill=iron, outline=OUTLINE, width=3)                                    # the foot
    d.polygon([(52, 108), (76, 108), (70, 80), (58, 80)], fill=iron, outline=OUTLINE)                     # the stand
    d.ellipse([40, 54, 88, 88], fill=iron, outline=OUTLINE, width=4)                                      # the collar
    d.ellipse([48, 58, 80, 80], fill=(150, 176, 240, 255), outline=OUTLINE, width=2)                       # the lens
    d.ellipse([54, 61, 64, 68], fill=(236, 244, 255, 255))                                                # its shine
    im.save(OUT + 'PitProjectorLens.png')


def schoolreport():
    # round 794: a school report in a thin black frame, a cream card with ruled lines of handwriting,
    # a crest at the top, a column of gold stars down the right, and a red tick
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([20, 10, 108, 118], fill=(40, 34, 30, 255), outline=OUTLINE, width=2)                  # the frame
    d.rectangle([27, 17, 101, 111], fill=(246, 238, 214, 255))                                          # the card
    d.ellipse([56, 21, 72, 37], fill=(70, 110, 150, 255), outline=OUTLINE, width=2)                     # the crest
    d.line([(60, 29), (68, 29)], fill=(246, 238, 214, 255), width=2)
    for k in range(7):                                                                                   # handwriting
        y = 44 + k * 9
        d.line([(32, y + 4), (84, y + 4)], fill=(200, 190, 170, 255), width=1)
        x = 33
        while x < 80 - (k * 5) % 14:
            w = 3 + (k * 7 + x) % 6
            d.line([(x, y + 2), (x + w, y + 1)], fill=(60, 60, 110, 255), width=1)
            x += w + 2
    for k in range(5):                                                                                   # gold stars
        cx, cy = 93, 46 + k * 12
        pts = []
        for i in range(10):
            r = 5 if i % 2 == 0 else 2.2
            a = -1.5708 + i * 0.6283
            pts.append((cx + r * __import__('math').cos(a), cy + r * __import__('math').sin(a)))
        d.polygon(pts, fill=(240, 196, 40, 255), outline=(150, 110, 20, 255))
    d.line([(36, 102), (42, 108), (58, 94)], fill=(200, 40, 40, 255), width=3)                         # a red tick
    im.save(OUT + 'PitSchoolReport.png')


def laundrybasket():
    # round 789: a wicker laundry basket a little from above, woven bands, two handles, folded washing piled in it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wicker, dark = (196, 156, 96, 255), (150, 112, 64, 255)
    d.polygon([(18, 58), (110, 58), (100, 114), (28, 114)], fill=wicker, outline=OUTLINE)               # the basket
    for k in range(5):                                                                                    # weave
        y = 66 + k * 10
        d.line([(22 + k * 2, y), (106 - k * 2, y)], fill=dark, width=2)
    for x in range(30, 104, 10): d.line([(x, 60), (x - (x - 64) // 8, 112)], fill=dark, width=1)
    for (c, y0) in (((120, 170, 220, 255), 44), ((240, 236, 226, 255), 36), ((220, 110, 120, 255), 28)):  # washing
        d.rounded_rectangle([30, y0, 98, y0 + 18], radius=6, fill=c, outline=OUTLINE, width=2)
    d.arc([6, 56, 30, 80], 90, 270, fill=OUTLINE, width=5); d.arc([98, 56, 122, 80], 270, 90, fill=OUTLINE, width=5)   # handles
    d.ellipse([18, 52, 110, 66], outline=OUTLINE, width=3)                                                # the rim
    d.rectangle([84, 22, 104, 34], fill=(250, 246, 226, 255), outline=OUTLINE)                           # the card
    im.save(OUT + 'PitLaundryBasket.png')


def warmtowel():
    # round 786: a thick cream towel folded in three, a little from above, a stripe at the end, steam rising off it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cream, fold, stripe = (244, 234, 212, 255), (222, 208, 180, 255), (200, 120, 90, 255)
    for k in range(3):                                                                                    # the folds
        y = 60 + k * 14
        d.rounded_rectangle([20, y, 108, y + 22], radius=8, fill=cream if k < 2 else fold, outline=OUTLINE, width=3)
    d.rectangle([90, 62, 98, 102], fill=stripe)                                                           # a stripe
    for k in range(18):                                                                                   # fluff
        x, y = 26 + (k * 37) % 76, 64 + (k * 13) % 34
        d.point((x, y), fill=(255, 250, 238, 255))
    for x in (40, 62, 84):                                                                                # steam
        d.arc([x - 8, 20, x + 8, 44], 90, 270, fill=(240, 240, 250, 200), width=3)
        d.arc([x - 8, 34, x + 8, 56], 270, 90, fill=(240, 240, 250, 200), width=3)
    im.save(OUT + 'PitWarmTowel.png')


def sockdrawer():
    # round 784: a little white chest of three drawers a little from above, knobs, a paper label on the top drawer,
    # and a striped sock hanging out of the middle one
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    white, shade = (236, 232, 222, 255), (206, 200, 186, 255)
    d.polygon([(22, 30), (106, 30), (98, 18), (30, 18)], fill=(246, 244, 236, 255), outline=OUTLINE)     # the top
    d.rectangle([22, 30, 106, 116], fill=white, outline=OUTLINE, width=4)                                 # the chest
    for k in range(3):
        y = 36 + k * 26
        d.rectangle([28, y, 100, y + 22], fill=shade, outline=OUTLINE, width=2)                           # drawers
        d.ellipse([60, y + 8, 68, y + 16], fill=(170, 140, 90, 255), outline=OUTLINE)                     # knobs
    d.rectangle([34, 40, 54, 52], fill=(250, 246, 226, 255), outline=(120, 110, 90, 255))                # the label
    d.line([(37, 44), (51, 44)], fill=(80, 70, 60, 255), width=1); d.line([(37, 48), (47, 48)], fill=(80, 70, 60, 255), width=1)
    for k in range(4):                                                                                    # a sock
        col = (200, 60, 70, 255) if k % 2 == 0 else (240, 210, 80, 255)
        d.rectangle([82, 74 + k * 7, 92, 81 + k * 7], fill=col)
    d.polygon([(82, 102), (92, 102), (100, 110), (90, 112)], fill=(200, 60, 70, 255))
    d.rectangle([82, 74, 92, 102], outline=OUTLINE, width=2)
    im.save(OUT + 'PitSockDrawer.png')


def gramophone():
    # round 779: a gramophone a little from the side: a walnut box with a crank, a turntable with a dark record, a
    # brass tone arm going up into a big brass horn opening like a lily
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    walnut, brass, dark = (120, 74, 40, 255), (214, 170, 70, 255), (34, 30, 34, 255)
    d.rectangle([20, 78, 96, 116], fill=walnut, outline=OUTLINE, width=4)                                 # the box
    d.line([(24, 96), (92, 96)], fill=(96, 58, 30, 255), width=2)
    d.line([(96, 96), (110, 96)], fill=OUTLINE, width=4); d.ellipse([106, 90, 118, 102], fill=brass, outline=OUTLINE, width=2)  # crank
    d.ellipse([26, 66, 90, 86], fill=dark, outline=OUTLINE, width=3)                                      # the record
    d.ellipse([52, 72, 64, 80], fill=(180, 40, 50, 255))
    d.line([(78, 76), (70, 44)], fill=brass, width=6)                                                     # the tone arm
    d.polygon([(66, 48), (74, 40), (118, 6), (124, 40)], fill=brass, outline=OUTLINE)                    # the horn
    d.ellipse([108, 4, 126, 42], fill=(240, 206, 110, 255), outline=OUTLINE, width=3)                     # its mouth
    d.ellipse([113, 12, 121, 34], fill=(150, 110, 40, 255))
    im.save(OUT + 'PitGramophone.png')


def bakersroll():
    # round 831: three little round bread rolls in a heap, glossy golden-brown, one split and soft white inside, flecked
    # with seeds
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rr = random.Random(831)
    for (x, y, r) in ((40, 80, 28), (88, 80, 28), (64, 52, 28)):
        d.ellipse([x - r, y - r * 0.8, x + r, y + r * 0.8], fill=(196, 126, 54, 255), outline=OUTLINE, width=4)
        d.ellipse([x - r * 0.7, y - r * 0.6, x + r * 0.2, y - r * 0.1], fill=(232, 176, 100, 255))
        for i in range(6):
            sx = x + rr.uniform(-r * 0.6, r * 0.6); sy = y + rr.uniform(-r * 0.5, r * 0.4)
            d.ellipse([sx - 2, sy - 1, sx + 2, sy + 1], fill=(250, 240, 210, 255))
    d.pieslice([62, 58, 114, 102], 200, 340, fill=(250, 244, 226, 255), outline=OUTLINE, width=3)   # split open
    im.save(OUT + 'PitBakersRoll.png')


def drownedloaf():
    # round 830: a round crusty loaf a little from above, golden-brown, slashed across the top in a cross, dusted with
    # flour, steam curling off it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([18, 42, 110, 112], fill=(170, 100, 40, 255), outline=OUTLINE, width=4)
    d.ellipse([26, 46, 102, 100], fill=(206, 140, 66, 255))
    d.line([(44, 60), (84, 88)], fill=(246, 214, 160, 255), width=6); d.line([(84, 60), (44, 88)], fill=(246, 214, 160, 255), width=6)
    rr = random.Random(830)
    for i in range(22):
        x = rr.uniform(34, 92); y = rr.uniform(52, 92)
        d.ellipse([x, y, x + 3, y + 3], fill=(250, 246, 236, 255))
    for k in range(3):
        x = 46 + k * 18
        d.line([(x, 38), (x - 4, 28), (x + 2, 18), (x - 2, 8)], fill=(240, 240, 240, 160), width=3)
    im.save(OUT + 'PitDrownedLoaf.png')


def toyshopmusicbox():
    # round 829: a little walnut music box with the lid up, a mirror in the lid, a tiny ballerina on one toe on a velvet
    # turntable, a brass winding key at the side
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    walnut, dark, brass = (130, 80, 44, 255), (96, 58, 32, 255), (214, 170, 70, 255)
    d.polygon([(26, 26), (102, 26), (98, 66), (30, 66)], fill=walnut, outline=OUTLINE)                       # the lid, up
    d.rectangle([36, 32, 92, 60], fill=(200, 220, 230, 255), outline=OUTLINE, width=2)                       # its mirror
    d.line([(44, 36), (54, 52)], fill=(255, 255, 255, 200), width=3)
    d.rectangle([22, 66, 106, 112], fill=walnut, outline=OUTLINE, width=4)                                   # the box
    d.rectangle([22, 66, 106, 76], fill=dark, outline=OUTLINE, width=3)
    for x in (40, 64, 88): d.ellipse([x - 4, 90, x + 4, 98], fill=brass)                                      # brass studs
    d.ellipse([48, 62, 80, 72], fill=(170, 40, 60, 255), outline=OUTLINE, width=2)                           # velvet turntable
    pink = (250, 200, 210, 255)
    d.line([(64, 66), (64, 54)], fill=pink, width=3)                                                         # the ballerina
    d.line([(64, 58), (72, 50)], fill=pink, width=2)
    d.polygon([(56, 50), (72, 50), (64, 44)], fill=(255, 236, 240, 255), outline=OUTLINE)                    # tutu
    d.line([(64, 44), (64, 38)], fill=pink, width=3)
    d.line([(64, 40), (56, 32)], fill=pink, width=2); d.line([(64, 40), (72, 32)], fill=pink, width=2)
    d.ellipse([61, 32, 67, 38], fill=pink, outline=OUTLINE, width=1)
    d.line([(106, 88), (116, 88)], fill=brass, width=4)                                                      # the key
    d.ellipse([112, 78, 124, 98], outline=brass, width=4)
    im.save(OUT + 'PitToyshopMusicBox.png')


def luckymarble():
    # round 828: a big glass marble, pale clear blue, with a twist of red and yellow through the middle and a bright shine
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cx, cy, R = 64, 66, 42
    d.ellipse([cx - R, cy - R, cx + R, cy + R], fill=(190, 222, 240, 230), outline=OUTLINE, width=4)
    for k, col in enumerate(((220, 50, 50, 255), (250, 210, 60, 255), (60, 110, 220, 255))):
        pts = []
        for i in range(30):
            t = i / 29.0
            a = t * math.pi * 1.6 + k * 2.1
            pts.append((cx - 30 + 60 * t, cy + math.sin(a) * 14 * math.sin(t * math.pi)))
        d.line(pts, fill=col, width=6)
    d.ellipse([cx - 26, cy - 32, cx - 8, cy - 18], fill=(255, 255, 255, 220))
    d.ellipse([cx + 14, cy + 20, cx + 22, cy + 28], fill=(255, 255, 255, 150))
    im.save(OUT + 'PitLuckyMarble.png')


def teddy():
    # round 823: an old brown teddy bear sitting up, front-on, legs out, arms a little out, worn paler on the tummy and
    # the paw pads, two black button eyes, a stitched nose and mouth, a red ribbon bow at the neck
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    fur, pale, dark = (150, 100, 56, 255), (210, 170, 120, 255), (40, 30, 26, 255)
    d.ellipse([28, 96, 56, 120], fill=fur, outline=OUTLINE, width=3); d.ellipse([72, 96, 100, 120], fill=fur, outline=OUTLINE, width=3)   # legs
    d.ellipse([34, 102, 50, 118], fill=pale); d.ellipse([78, 102, 94, 118], fill=pale)
    d.ellipse([18, 62, 42, 92], fill=fur, outline=OUTLINE, width=3); d.ellipse([86, 62, 110, 92], fill=fur, outline=OUTLINE, width=3)   # arms
    d.ellipse([36, 56, 92, 112], fill=fur, outline=OUTLINE, width=3)                                          # body
    d.ellipse([48, 70, 80, 104], fill=pale)                                                                   # tummy
    d.ellipse([28, 10, 50, 32], fill=fur, outline=OUTLINE, width=3); d.ellipse([78, 10, 100, 32], fill=fur, outline=OUTLINE, width=3)   # ears
    d.ellipse([33, 15, 45, 27], fill=pale); d.ellipse([83, 15, 95, 27], fill=pale)
    d.ellipse([34, 14, 94, 66], fill=fur, outline=OUTLINE, width=3)                                           # head
    d.ellipse([52, 38, 76, 58], fill=pale)                                                                    # muzzle
    d.ellipse([47, 30, 55, 38], fill=dark); d.ellipse([73, 30, 81, 38], fill=dark)                            # button eyes
    d.polygon([(58, 41), (70, 41), (64, 48)], fill=dark)                                                      # nose
    d.line([(64, 48), (64, 52)], fill=dark, width=2); d.arc([58, 46, 70, 56], 20, 160, fill=dark, width=2)
    red = (200, 40, 46, 255)
    d.polygon([(64, 66), (48, 58), (48, 74)], fill=red, outline=OUTLINE); d.polygon([(64, 66), (80, 58), (80, 74)], fill=red, outline=OUTLINE)
    d.ellipse([59, 61, 69, 71], fill=red, outline=OUTLINE, width=2)
    im.save(OUT + 'PitTeddy.png')


def homeprojector():
    # round 819: an old cinema projector from the side: a dark green body on a squat stand, two silver reels on top, front
    # and back, a brass lens at the front throwing a pale beam out to the right
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    green, silver, brass = (54, 84, 64, 255), (186, 190, 196, 255), (214, 170, 70, 255)
    beam = Image.new('RGBA', (S, S), (0, 0, 0, 0)); bd = ImageDraw.Draw(beam)
    bd.polygon([(94, 70), (128, 46), (128, 100)], fill=(255, 246, 200, 90))
    im.alpha_composite(beam)
    d.polygon([(44, 92), (68, 92), (78, 120), (34, 120)], fill=(60, 60, 64, 255), outline=OUTLINE)          # the stand
    d.rounded_rectangle([20, 58, 92, 94], radius=6, fill=green, outline=OUTLINE, width=4)                     # the body
    d.line([(26, 70), (86, 70)], fill=(40, 64, 48, 255), width=2)
    d.rectangle([90, 64, 102, 78], fill=brass, outline=OUTLINE, width=3)                                      # the lens
    d.ellipse([98, 63, 108, 79], fill=(250, 240, 200, 255), outline=OUTLINE, width=2)
    for cx, cy, R in ((36, 34, 22), (78, 38, 18)):                                                             # the reels
        d.line([(cx, cy), (cx + 6, 60)], fill=OUTLINE, width=4)
        d.ellipse([cx - R, cy - R, cx + R, cy + R], fill=silver, outline=OUTLINE, width=3)
        d.ellipse([cx - R + 6, cy - R + 6, cx + R - 6, cy + R - 6], fill=(56, 50, 48, 255))
        d.ellipse([cx - 5, cy - 5, cx + 5, cy + 5], fill=silver, outline=OUTLINE, width=2)
    d.ellipse([60, 74, 70, 84], fill=(150, 154, 160, 255), outline=OUTLINE, width=2)                         # a crank boss
    im.save(OUT + 'PitHomeProjector.png')


def filmreel():
    # round 818: a dull silver film reel seen face on, five round holes round the hub, dark film wound thick on it and a
    # strip of it trailing off the bottom right with little frames and sprocket holes
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cx, cy, R = 58, 56, 44
    d.polygon([(74, 78), (122, 98), (114, 120), (64, 96)], fill=(52, 46, 44, 255), outline=OUTLINE)       # the trailing strip
    for k in range(3):
        fx = 92 + k * 9; fy = 95 + k * 3.8
        d.polygon([(fx, fy), (fx + 8, fy + 3), (fx + 5, fy + 10), (fx - 3, fy + 7)], fill=(150, 146, 136, 255))
    d.ellipse([cx - R, cy - R, cx + R, cy + R], fill=(186, 190, 196, 255), outline=OUTLINE, width=3)           # the reel
    d.ellipse([cx - 34, cy - 34, cx + 34, cy + 34], fill=(56, 50, 48, 255))                                  # wound film
    d.ellipse([cx - 16, cy - 16, cx + 16, cy + 16], fill=(186, 190, 196, 255), outline=OUTLINE, width=2)     # hub
    for k in range(5):
        a = math.radians(90 + k * 72)
        hx = cx + math.cos(a) * 25; hy = cy - math.sin(a) * 25
        d.ellipse([hx - 7, hy - 7, hx + 7, hy + 7], fill=(150, 154, 160, 255), outline=OUTLINE, width=2)
    d.rectangle([cx - 4, cy - 4, cx + 4, cy + 4], fill=OUTLINE)
    d.arc([cx - R + 6, cy - R + 6, cx + R - 6, cy + R - 6], 200, 250, fill=(240, 242, 246, 255), width=3)    # a shine
    im.save(OUT + 'PitFilmReel.png')


def icecream():
    # round 870: a wafer cone with one scoop of ice cream in a colour nobody has a name for, a drip down the side
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wafer = (216, 170, 100, 255); dark = (170, 120, 60, 255)
    d.polygon([(40, 60), (88, 60), (64, 122)], fill=wafer, outline=OUTLINE)                              # the cone
    for k in range(5):
        d.line([(44 + k * 10, 60), (60 + k * 2, 110)], fill=dark, width=2)
        d.line([(84 - k * 10, 60), (68 - k * 2, 110)], fill=dark, width=2)
    d.ellipse([34, 16, 94, 72], fill=(150, 220, 200, 255), outline=OUTLINE, width=3)                    # the scoop
    d.ellipse([46, 24, 66, 40], fill=(210, 246, 236, 255))                                               # shine
    d.ellipse([60, 40, 92, 70], fill=(170, 150, 230, 160))                                               # the other colour in it
    d.polygon([(40, 60), (88, 60), (84, 66), (44, 66)], fill=(150, 220, 200, 255), outline=OUTLINE)
    d.ellipse([78, 62, 86, 78], fill=(150, 220, 200, 255), outline=OUTLINE, width=2)                    # a drip
    im.save(OUT + 'PitIceCream.png')


def homekeys():
    # round 969: the broker's keys: a ring of old brass keys on a hook on a little dark board, with a pawn ticket on a string
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wood = (84, 54, 34, 255); brass = (212, 170, 78, 255); dbrass = (150, 112, 44, 255)
    d.rounded_rectangle([30, 6, 98, 40], 6, fill=wood, outline=OUTLINE, width=3)                          # board
    d.ellipse([38, 14, 46, 22], fill=dbrass); d.ellipse([82, 14, 90, 22], fill=dbrass)                    # screws
    d.line([(64, 26), (64, 40)], fill=(70, 70, 76, 255), width=4)                                       # hook
    d.arc([56, 34, 72, 50], 0, 180, fill=(70, 70, 76, 255), width=4)
    d.ellipse([36, 44, 92, 100], outline=brass, width=5)                                                # the ring
    for (x0, y0, x1, y1, ang) in ((44, 86, 30, 122, 0), (64, 98, 64, 126, 1), (84, 86, 98, 120, 2)):
        d.line([(x0, y0), (x1, y1)], fill=brass, width=5)                                             # shank
        d.ellipse([x0 - 7, y0 - 7, x0 + 7, y0 + 7], fill=brass, outline=OUTLINE, width=2)              # bow
        d.ellipse([x0 - 3, y0 - 3, x0 + 3, y0 + 3], fill=(0, 0, 0, 0))
        d.rectangle([x1 - 2 if ang != 2 else x1 - 8, y1 - 8, x1 + 6 if ang != 2 else x1 + 2, y1 - 2], fill=dbrass, outline=OUTLINE)   # bit
    d.line([(46, 52), (26, 66)], fill=(220, 210, 190, 255), width=2)                                    # string
    d.polygon([(10, 62), (30, 58), (34, 78), (14, 82)], fill=(236, 226, 196, 255), outline=OUTLINE)    # the ticket
    d.line([(16, 68), (28, 66)], fill=(150, 60, 50, 255), width=2); d.line([(17, 74), (29, 72)], fill=(150, 60, 50, 255), width=2)
    im.save(OUT + 'PitHomeKeys.png')


def homelockhorn():
    # round 1109: the lock-keeper's horn: a long brass horn curving from a narrow mouthpiece to a wide bell, dented,
    # worn bright along its top, hung on a loop of green-stained plaited cord
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass = (200, 160, 70, 255); dark = (140, 104, 40, 255); bright = (248, 224, 150, 255)
    cord = (120, 140, 100, 255)
    d.arc([30, 8, 98, 70], 200, 340, fill=cord, width=4)                                                   # the cord loop
    d.polygon([(14, 66), (18, 60), (82, 52), (82, 62)], fill=brass, outline=OUTLINE)                       # the tube
    d.polygon([(80, 50), (114, 28), (122, 34), (124, 82), (116, 88), (80, 64)], fill=brass, outline=OUTLINE)  # the bell
    d.ellipse([110, 28, 126, 88], fill=dark, outline=OUTLINE)                                              # the mouth
    d.ellipse([114, 36, 122, 80], fill=(70, 50, 20, 255))
    d.rectangle([6, 60, 16, 68], fill=dark, outline=OUTLINE)                                               # the mouthpiece
    d.line([(20, 61), (80, 54)], fill=bright, width=2)                                                     # worn bright
    d.line([(84, 52), (110, 36)], fill=bright, width=2)
    d.line([(32, 60), (34, 46)], fill=cord, width=3); d.line([(94, 52), (92, 40)], fill=cord, width=3)     # cord ends
    im.save(OUT + 'PitHomeLockHorn.png')


def homelittleskep():
    # round 1099: the apiary's little skep: a small straw skep of tight coils bound with bramble, a tiny arched door at
    # the bottom, a sprig of dried lime flowers tucked in at the top, on a little round board
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    straw = (214, 176, 92, 255); sdark = (160, 122, 54, 255); slight = (240, 212, 140, 255)
    d.ellipse([14, 100, 114, 122], fill=(120, 86, 50, 255), outline=OUTLINE)                               # the board
    d.pieslice([22, 22, 106, 194], 180, 360, fill=straw, outline=OUTLINE)                                 # the skep
    d.rectangle([22, 104, 106, 110], fill=straw); d.line([(22, 108), (106, 108)], fill=OUTLINE, width=2)
    d.line([(22, 104), (22, 109)], fill=OUTLINE, width=2); d.line([(106, 104), (106, 109)], fill=OUTLINE, width=2)
    for y in range(34, 106, 9):                                                                            # its coils
        hw = int(42 * (1 - ((108 - y) / 86.0) ** 2) ** 0.5)
        d.line([(64 - hw + 2, y), (64 + hw - 2, y)], fill=sdark, width=2)
        d.line([(64 - hw + 4, y + 3), (64 + hw - 4, y + 3)], fill=slight, width=1)
    for x in (40, 64, 88):                                                                                 # bramble binding
        d.line([(x, 40 if x == 64 else 52), (x + (0 if x == 64 else (-4 if x < 64 else 4)), 106)], fill=(110, 80, 40, 255), width=1)
    d.pieslice([54, 90, 74, 122], 180, 360, fill=(40, 26, 14, 255), outline=OUTLINE)                       # the little door
    d.rectangle([54, 106, 74, 108], fill=(40, 26, 14, 255))
    d.line([(64, 26), (54, 10)], fill=(110, 120, 60, 255), width=2); d.line([(64, 26), (74, 12)], fill=(110, 120, 60, 255), width=2)  # the sprig
    for (x, y) in ((52, 8), (56, 12), (74, 10), (70, 14), (62, 16)):
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(236, 220, 150, 255), outline=(150, 130, 70, 255))      # lime flowers
    im.save(OUT + 'PitHomeLittleSkep.png')


def homegatebell():
    # round 1089: the ropewalk gate bell: a little brass bell hung from a curled iron wall bracket, worn bright on its
    # shoulder, with its clapper showing under the lip and a short pull of new hemp rope hanging down, laid up hard
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    iron = (48, 48, 54, 255); brass = (196, 156, 64, 255); dark = (140, 104, 36, 255); bright = (246, 222, 140, 255)
    d.rectangle([12, 12, 22, 60], fill=iron, outline=OUTLINE)                                               # wall plate
    d.line([(22, 20), (70, 20)], fill=iron, width=6)                                                       # the bracket arm
    d.arc([10, 20, 46, 56], 270, 360, fill=iron, width=4)                                                  # its curl
    d.line([(64, 20), (64, 30)], fill=iron, width=4)                                                       # the hanger
    d.polygon([(64, 28), (46, 40), (40, 74), (30, 84), (98, 84), (88, 74), (82, 40)], fill=brass, outline=OUTLINE)  # the bell
    d.ellipse([28, 78, 100, 92], fill=dark, outline=OUTLINE)                                               # the lip
    d.ellipse([34, 80, 94, 88], fill=(70, 50, 20, 255))                                                    # inside
    d.line([(52, 38), (46, 72)], fill=bright, width=4)                                                     # worn bright
    d.ellipse([58, 84, 70, 96], fill=dark, outline=OUTLINE)                                                # the clapper
    rope = (210, 180, 116, 255); rdark = (150, 120, 70, 255)
    d.line([(64, 96), (66, 122)], fill=rope, width=6)                                                      # the pull
    for y in range(98, 122, 5):
        d.line([(61, y), (68, y + 3)], fill=rdark, width=1)                                                # its lay
    d.ellipse([60, 118, 72, 126], fill=rope, outline=OUTLINE)                                              # a knot at the end
    im.save(OUT + 'PitHomeGateBell.png')


def homecheesedome():
    # round 1079: the dairy cheese dome: a round oak board, a little pale farmhouse cheese in a cloth with a paper label,
    # and over it a clear glass dome with a knob on top, a highlight down one side
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    oak = (150, 104, 60, 255); oakdark = (104, 70, 38, 255)
    d.ellipse([10, 96, 118, 122], fill=oakdark, outline=OUTLINE)                                           # the board's edge
    d.ellipse([10, 92, 118, 116], fill=oak, outline=OUTLINE)                                               # the board
    d.rectangle([38, 70, 90, 104], fill=(236, 226, 196, 255))                                              # the cheese in its cloth
    d.ellipse([38, 96, 90, 110], fill=(236, 226, 196, 255), outline=OUTLINE)
    d.ellipse([38, 62, 90, 78], fill=(246, 238, 212, 255), outline=OUTLINE)
    d.line([(38, 70), (38, 104)], fill=OUTLINE, width=2); d.line([(90, 70), (90, 104)], fill=OUTLINE, width=2)
    d.line([(50, 72), (52, 102)], fill=(210, 198, 164, 255), width=2); d.line([(76, 72), (74, 102)], fill=(210, 198, 164, 255), width=2)  # cloth folds
    d.rectangle([56, 82, 74, 92], fill=(252, 250, 240, 255), outline=(120, 110, 90, 255))                  # the paper label
    d.line([(59, 86), (71, 86)], fill=(80, 70, 60, 255), width=1); d.line([(59, 89), (68, 89)], fill=(80, 70, 60, 255), width=1)
    glass = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glass)
    g.pieslice([18, 20, 110, 196], 180, 360, fill=(200, 226, 236, 70))                                     # the dome
    g.rectangle([18, 106, 110, 108], fill=(200, 226, 236, 0))
    im = Image.alpha_composite(im, glass); d = ImageDraw.Draw(im)
    d.arc([18, 20, 110, 196], 180, 360, fill=(150, 180, 194, 255), width=3)                               # its rim
    d.line([(18, 108), (18, 104)], fill=(150, 180, 194, 255), width=3); d.line([(110, 108), (110, 104)], fill=(150, 180, 194, 255), width=3)
    d.arc([28, 30, 100, 186], 200, 240, fill=(250, 252, 255, 255), width=4)                               # highlight
    d.ellipse([58, 12, 70, 24], fill=(190, 214, 224, 255), outline=OUTLINE)                                # the knob
    im.save(OUT + 'PitHomeCheeseDome.png')


def hometankard():
    # round 1069: the brewery tankard: a pewter pint pot with a curled handle, two incised bands, a little engraving, a
    # pale glass bottom showing as a sheen low down, and a creamy head brimming over the top
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    pewter = (150, 156, 162, 255); dark = (96, 100, 108, 255); light = (206, 212, 218, 255)
    d.arc([78, 36, 118, 92], 270, 90, fill=dark, width=10)                                                 # handle
    d.arc([82, 40, 114, 88], 270, 90, fill=pewter, width=4)
    d.polygon([(26, 30), (90, 30), (94, 116), (22, 116)], fill=pewter, outline=OUTLINE)                    # the body
    d.rectangle([20, 110, 96, 120], fill=dark, outline=OUTLINE)                                           # foot
    d.line([(26, 46), (90, 46)], fill=dark, width=2); d.line([(23, 100), (93, 100)], fill=dark, width=2)   # bands
    d.line([(34, 34), (32, 108)], fill=light, width=4)                                                    # shine
    for k in range(5):
        d.line([(44 + k * 8, 70), (48 + k * 8, 76)], fill=dark, width=2)                                   # the engraving
    d.ellipse([24, 18, 92, 40], fill=(244, 236, 214, 255), outline=OUTLINE)                                # the head
    for x, y in ((30, 22), (50, 16), (72, 18), (86, 26)):
        d.ellipse([x - 8, y - 6, x + 8, y + 6], fill=(250, 244, 226, 255), outline=(200, 190, 160, 255))   # froth
    d.polygon([(88, 34), (96, 34), (94, 52), (90, 52)], fill=(250, 244, 226, 255))                          # a drip over the side
    im.save(OUT + 'PitHomeTankard.png')


def homehorseshoe():
    # round 1059: the smithy horseshoe: a new black iron shoe hung the right way up (open end at the top) on a nail, a
    # bright worn edge, seven nail holes, little punched letters between them, and a red ribbon tied through the top nail
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    iron = (52, 52, 58, 255); bright = (150, 150, 162, 255); hole = (18, 18, 22, 255); red = (176, 40, 36, 255)
    d.ellipse([20, 22, 108, 118], fill=iron, outline=OUTLINE, width=3)                                    # the shoe
    d.ellipse([40, 42, 88, 98], fill=(0, 0, 0, 0), outline=OUTLINE, width=3)                               # the hollow
    d.rectangle([40, 8, 88, 66], fill=(0, 0, 0, 0))                                                        # open at the top
    d.rectangle([22, 42, 41, 50], fill=iron, outline=OUTLINE, width=2)                                     # heels
    d.rectangle([87, 42, 106, 50], fill=iron, outline=OUTLINE, width=2)
    d.arc([24, 26, 104, 114], 20, 160, fill=bright, width=3)                                               # the worn bright edge
    import math as _m
    for k in range(7):
        a = _m.radians(15 + k * 25)
        x = 64 + 38 * _m.cos(a); y = 70 + 38 * _m.sin(a)
        d.rectangle([x - 2, y - 3, x + 2, y + 3], fill=hole)                                               # nail holes
        if k < 6:
            b = _m.radians(27 + k * 25)
            d.point((64 + 38 * _m.cos(b), 70 + 38 * _m.sin(b)), fill=bright)                              # punched letters
    d.ellipse([60, 10, 68, 18], fill=(110, 110, 118, 255), outline=OUTLINE)                               # the nail it hangs on
    d.line([(64, 18), (31, 44)], fill=(90, 90, 96, 255), width=2); d.line([(64, 18), (97, 44)], fill=(90, 90, 96, 255), width=2)  # hanging wire
    d.polygon([(64, 14), (52, 6), (52, 22)], fill=red, outline=OUTLINE)                                    # ribbon bow
    d.polygon([(64, 14), (76, 6), (76, 22)], fill=red, outline=OUTLINE)
    d.line([(62, 18), (56, 32)], fill=red, width=3); d.line([(66, 18), (72, 32)], fill=red, width=3)
    im.save(OUT + 'PitHomeHorseshoe.png')


def homehandprintjug():
    # round 1049: the handprint jug: a round-bellied brown salt-glazed jug with a handle and a pinched lip, pale
    # handprints pressed round its belly and a little crab's claw print among them, and the orange-peel speckle of salt glaze
    import random as _r
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brown = (132, 82, 44, 255); dark = (90, 54, 28, 255); pale = (196, 150, 104, 255)
    d.arc([84, 36, 118, 92], 270, 90, fill=dark, width=8)                                                 # handle
    d.ellipse([18, 36, 106, 120], fill=brown, outline=OUTLINE, width=3)                                   # belly
    d.polygon([(40, 44), (84, 44), (80, 18), (44, 18)], fill=brown, outline=OUTLINE)                       # neck
    d.polygon([(40, 18), (84, 18), (88, 10), (36, 10)], fill=dark, outline=OUTLINE)                        # rim
    d.polygon([(36, 10), (26, 6), (36, 18)], fill=dark, outline=OUTLINE)                                   # pinched lip
    rnd = _r.Random(1049)
    for k in range(60):
        x = rnd.randint(26, 98); y = rnd.randint(46, 112)
        if (x - 62) ** 2 / 44.0 ** 2 + (y - 78) ** 2 / 42.0 ** 2 < 0.9:
            d.point((x, y), fill=(170, 110, 60, 255))                                                     # salt-glaze speckle
    for hx, hy in ((34, 70), (62, 82), (86, 68)):
        d.ellipse([hx - 7, hy - 4, hx + 7, hy + 10], fill=pale, outline=dark)                             # palm
        for f in range(4):
            d.rounded_rectangle([hx - 7 + f * 4, hy - 14, hx - 4 + f * 4, hy - 3], 1, fill=pale, outline=dark)   # fingers
    d.ellipse([56, 100, 66, 108], fill=pale, outline=dark)                                                # a crab's claw print
    d.ellipse([64, 98, 70, 104], fill=pale, outline=dark)
    d.arc([28, 44, 60, 80], 200, 260, fill=(220, 180, 140, 255), width=3)                                 # shine
    im.save(OUT + 'PitHomeHandprintJug.png')


def homecorndolly():
    # round 1039: the corn dolly: straw plaited into a tapering spiral, a loop at the top to hang it by, a red thread tied
    # round its neck in a bow, and the ears of corn fanned out at its foot
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    straw = (226, 190, 104, 255); dstraw = (176, 136, 60, 255); ear = (214, 170, 80, 255)
    d.ellipse([54, 4, 74, 26], outline=dstraw, width=5)                                                    # hanging loop
    for k in range(7):
        y = 26 + k * 11; w = 8 + k * 3
        d.ellipse([64 - w, y, 64 + w, y + 14], fill=straw, outline=OUTLINE, width=2)                      # plaited spiral
        d.line([(64 - w + 3, y + 7), (64 + w - 3, y + 4)], fill=dstraw, width=2)                          # the plait
    for k in range(-4, 5):
        x = 64 + k * 9
        d.line([(64, 100), (x, 122)], fill=dstraw, width=2)                                              # stalks
        d.ellipse([x - 4, 112, x + 4, 126], fill=ear, outline=OUTLINE)                                    # ears
    d.rectangle([52, 30, 76, 36], fill=(196, 40, 40, 255), outline=OUTLINE)                               # red thread
    d.polygon([(52, 33), (40, 26), (40, 40)], fill=(196, 40, 40, 255), outline=OUTLINE)                   # bow
    d.polygon([(76, 33), (88, 26), (88, 40)], fill=(196, 40, 40, 255), outline=OUTLINE)
    im.save(OUT + 'PitHomeCornDolly.png')


def homeshipinbottle():
    # round 1029: the ship in a bottle: a green glass bottle lying on a little wooden stand, corked, and inside it a boat
    # standing in her frames, half-built, ribs showing aft, a mast and a scrap of sail, on a painted blue sea
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wood = (120, 80, 46, 255); dwood = (84, 54, 30, 255); oak = (168, 118, 66, 255)
    d.rectangle([20, 104, 108, 114], fill=dwood, outline=OUTLINE, width=2)                               # stand base
    for x in (30, 82):
        d.polygon([(x, 104), (x + 16, 104), (x + 13, 92), (x + 3, 92)], fill=wood, outline=OUTLINE)       # cradles
    glass = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glass)
    g.rounded_rectangle([8, 40, 100, 98], 22, fill=(150, 200, 170, 90))                                   # body
    g.rectangle([98, 58, 118, 80], fill=(150, 200, 170, 90))                                              # neck
    im.alpha_composite(glass)
    d.chord([12, 70, 98, 104], 180, 360, fill=(52, 96, 150, 255))                                         # painted sea
    d.rectangle([12, 86, 98, 94], fill=(52, 96, 150, 255))
    d.polygon([(28, 80), (78, 80), (72, 90), (34, 90)], fill=oak, outline=OUTLINE)                        # hull, planked fore
    for x in range(58, 78, 5):
        d.line([(x, 80), (x - 2, 90)], fill=dwood, width=2)                                               # bare ribs aft
    d.line([(50, 80), (50, 48)], fill=dwood, width=3)                                                     # mast
    d.polygon([(52, 50), (52, 76), (70, 76)], fill=(244, 238, 222, 255), outline=OUTLINE)                 # a scrap of sail
    d.rounded_rectangle([8, 40, 100, 98], 22, outline=OUTLINE, width=3)
    d.rectangle([98, 58, 116, 80], outline=OUTLINE, width=3)
    d.rectangle([114, 60, 124, 78], fill=(176, 130, 82, 255), outline=OUTLINE, width=2)                   # cork
    d.arc([16, 44, 60, 80], 190, 260, fill=(240, 255, 248, 255), width=4)                                 # shine
    im.save(OUT + 'PitHomeShipInBottle.png')


def homepumpglobe():
    # round 1019: the pump globe: a round milk-glass globe off the top of a petrol pump, a painted red band round its
    # middle, a brass collar at its foot on a little round base, glowing softly from inside
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass = (212, 170, 78, 255); dbrass = (150, 112, 44, 255)
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    for r, a in ((60, 26), (48, 44), (38, 70)):
        g.ellipse([64 - r, 54 - r, 64 + r, 54 + r], fill=(255, 236, 196, a))
    im.alpha_composite(glow)
    d.ellipse([30, 104, 98, 122], fill=dbrass, outline=OUTLINE, width=3)                                 # base
    d.rectangle([50, 88, 78, 108], fill=brass, outline=OUTLINE, width=2)                                 # collar
    d.ellipse([22, 12, 106, 96], fill=(252, 248, 236, 255), outline=OUTLINE, width=3)                    # milk glass
    d.rectangle([24, 44, 104, 64], fill=(196, 44, 40, 255))                                              # painted band
    d.line([(24, 44), (104, 44)], fill=OUTLINE, width=2); d.line([(24, 64), (104, 64)], fill=OUTLINE, width=2)
    for k in range(5):
        d.rectangle([40 + k * 10, 50, 45 + k * 10, 58], fill=(250, 236, 200, 255))                       # lettering, worn
    d.ellipse([22, 12, 106, 96], outline=OUTLINE, width=3)
    d.arc([34, 20, 70, 56], 200, 270, fill=(255, 255, 255, 255), width=4)                                # shine
    im.save(OUT + 'PitHomePumpGlobe.png')


def hometownclock():
    # round 1009: the town hall's clock: a little brass-cased bracket clock with a carrying handle, a white enamel face
    # with its hands at twelve, and a fretwork panel over the bell below
    import math
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass = (212, 170, 78, 255); dbrass = (150, 112, 44, 255); hi = (250, 226, 150, 255); wood = (84, 54, 34, 255)
    d.arc([44, 4, 84, 34], 180, 360, fill=brass, width=5)                                                  # handle
    d.rounded_rectangle([26, 18, 102, 116], 10, fill=wood, outline=OUTLINE, width=3)                     # case
    d.rectangle([22, 110, 106, 122], fill=dbrass, outline=OUTLINE, width=2)                              # plinth
    d.ellipse([34, 26, 94, 86], fill=brass, outline=OUTLINE, width=3)                                    # bezel
    d.ellipse([40, 32, 88, 80], fill=(246, 244, 236, 255), outline=dbrass, width=2)                      # face
    for k in range(12):
        a = math.radians(k * 30 - 90)
        x0, y0 = 64 + math.cos(a) * 19, 56 + math.sin(a) * 19
        x1, y1 = 64 + math.cos(a) * 22, 56 + math.sin(a) * 22
        d.line([(x0, y0), (x1, y1)], fill=(40, 40, 50, 255), width=2)                                    # hour marks
    d.line([(64, 56), (64, 40)], fill=(30, 30, 34, 255), width=3)                                        # both hands at twelve
    d.line([(64, 56), (64, 36)], fill=(30, 30, 34, 255), width=2)
    d.ellipse([61, 53, 67, 59], fill=dbrass, outline=OUTLINE)
    d.rectangle([40, 90, 88, 108], fill=dbrass, outline=OUTLINE, width=2)                                # fretwork panel
    for x in range(46, 86, 8):
        d.arc([x, 92, x + 8, 106], 0, 360, fill=brass, width=2)
    d.line([(30, 24), (30, 104)], fill=(120, 82, 52, 255), width=2)                                       # a glint down the case
    d.arc([36, 28, 60, 52], 200, 260, fill=hi, width=2)
    im.save(OUT + 'PitHomeTownClock.png')


def homebarometer():
    # round 999: the station's barometer: a round brass barometer on a dark wooden mount, a white dial with marks, the
    # needle standing at SET FAIR
    import math
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wood = (84, 54, 34, 255); brass = (212, 170, 78, 255); dbrass = (150, 112, 44, 255)
    d.rounded_rectangle([22, 10, 106, 120], 30, fill=wood, outline=OUTLINE, width=3)                     # mount
    d.ellipse([26, 20, 102, 96], fill=brass, outline=OUTLINE, width=3)                                   # bezel
    d.ellipse([34, 28, 94, 88], fill=(244, 240, 228, 255), outline=dbrass, width=2)                      # dial
    for k in range(11):
        a = math.radians(150 + k * 24)
        x0, y0 = 64 + math.cos(a) * 24, 58 + math.sin(a) * 24
        x1, y1 = 64 + math.cos(a) * 28, 58 + math.sin(a) * 28
        d.line([(x0, y0), (x1, y1)], fill=(60, 60, 70, 255), width=2)                                    # marks
    d.arc([42, 36, 86, 80], 150, 210, fill=(70, 90, 160, 255), width=3)                                 # stormy
    d.arc([42, 36, 86, 80], 330, 30, fill=(200, 150, 40, 255), width=3)                                 # set fair
    a = math.radians(10)
    d.line([(64, 58), (64 + math.cos(a) * 24, 58 + math.sin(a) * 24)], fill=(30, 30, 34, 255), width=3) # needle at set fair
    d.ellipse([60, 54, 68, 62], fill=dbrass, outline=OUTLINE)
    d.rectangle([54, 98, 74, 112], fill=brass, outline=OUTLINE, width=2)                                 # little thermometer
    d.line([(64, 101), (64, 109)], fill=(190, 40, 40, 255), width=2)
    im.save(OUT + 'PitHomeBarometer.png')


def homenightlamp():
    # round 989: the night sister's lamp: a small brass hand lamp with a glass chimney and a carrying ring, burning low
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass = (212, 170, 78, 255); dbrass = (150, 112, 44, 255); hi = (250, 226, 150, 255)
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    for r, a in ((52, 30), (40, 50), (28, 80)):
        g.ellipse([64 - r, 58 - r, 64 + r, 58 + r], fill=(255, 214, 150, a))
    im.alpha_composite(glow)
    d.ellipse([28, 104, 100, 122], fill=dbrass, outline=OUTLINE, width=3)                                # base
    d.polygon([(40, 112), (88, 112), (80, 86), (48, 86)], fill=brass, outline=OUTLINE)                   # font
    d.line([(52, 92), (48, 108)], fill=hi, width=3)
    d.rectangle([54, 80, 74, 88], fill=dbrass, outline=OUTLINE, width=2)                                 # collar
    d.polygon([(56, 80), (72, 80), (78, 60), (72, 36), (56, 36), (50, 60)], fill=(236, 240, 236, 120), outline=OUTLINE)   # chimney
    d.ellipse([58, 52, 70, 72], fill=(255, 190, 90, 255)); d.ellipse([61, 58, 67, 70], fill=(255, 244, 200, 255))        # flame
    d.line([(60, 40), (58, 56)], fill=(255, 255, 255, 160), width=2)
    d.arc([86, 84, 112, 112], 270, 90, fill=brass, width=5)                                              # carrying ring
    d.rectangle([58, 30, 70, 36], fill=dbrass, outline=OUTLINE, width=2)                                 # cap
    im.save(OUT + 'PitHomeNightLamp.png')


def homeskittles():
    # round 979: the alley's skittles: nine little maple pins with red neck bands in a diamond on a scuffed board, and a
    # ball the size of an apple in a cup at the front
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    board = (120, 80, 48, 255); dboard = (86, 56, 32, 255); maple = (236, 214, 170, 255); red = (190, 40, 36, 255)
    d.polygon([(64, 50), (122, 84), (64, 120), (6, 84)], fill=board, outline=OUTLINE)                   # board, a diamond
    d.polygon([(6, 84), (64, 120), (64, 126), (6, 90)], fill=dboard, outline=OUTLINE)
    d.polygon([(64, 120), (122, 84), (122, 90), (64, 126)], fill=dboard, outline=OUTLINE)
    d.line([(30, 80), (52, 92)], fill=dboard, width=2); d.line([(76, 98), (100, 86)], fill=dboard, width=2)   # scuffs
    spots = []
    for r in range(3):
        for c in range(3):
            spots.append((64 + (c - r) * 16, 58 + (c + r) * 9))
    spots.sort(key=lambda t: t[1])
    for (x, y) in spots:                                                                                # the pins
        top = y - 34
        d.ellipse([x - 7, y - 16, x + 7, y + 2], fill=maple, outline=OUTLINE, width=2)                  # belly
        d.rectangle([x - 3, top + 8, x + 3, y - 12], fill=maple)                                        # neck
        d.line([(x - 4, top + 8), (x - 4, y - 14)], fill=OUTLINE, width=1); d.line([(x + 4, top + 8), (x + 4, y - 14)], fill=OUTLINE, width=1)
        d.ellipse([x - 5, top, x + 5, top + 10], fill=maple, outline=OUTLINE, width=2)                  # head
        d.rectangle([x - 4, top + 12, x + 4, top + 15], fill=red)                                       # band
    d.ellipse([48, 104, 80, 124], fill=dboard, outline=OUTLINE, width=2)                                # cup
    d.ellipse([52, 92, 76, 116], fill=(40, 36, 44, 255), outline=OUTLINE, width=2)                      # ball
    d.ellipse([57, 97, 63, 103], fill=(110, 104, 120, 255))
    im.save(OUT + 'PitHomeSkittles.png')


def homefirebell():
    # round 959: a little brass fire bell on a red wall bracket, its clapper and a short pull-rope with a tassel
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    red = (178, 38, 30, 255); dred = (120, 24, 20, 255); brass = (214, 172, 80, 255); dbrass = (150, 112, 44, 255); hi = (250, 224, 150, 255)
    d.rounded_rectangle([50, 6, 78, 40], 5, fill=red, outline=OUTLINE, width=3)                         # wall plate
    d.ellipse([58, 12, 70, 22], fill=brass, outline=OUTLINE)                                            # bolt
    d.rectangle([60, 38, 68, 50], fill=dred, outline=OUTLINE, width=2)                                  # bracket
    d.polygon([(64, 46), (40, 58), (30, 96), (24, 104), (104, 104), (98, 96), (88, 58)], fill=brass, outline=OUTLINE)   # bell
    d.ellipse([22, 98, 106, 112], fill=dbrass, outline=OUTLINE, width=3)                                # lip
    d.line([(46, 60), (38, 96)], fill=hi, width=4)                                                      # shine
    d.line([(36, 80), (92, 80)], fill=dbrass, width=2)                                                  # band
    d.ellipse([56, 104, 72, 120], fill=dbrass, outline=OUTLINE, width=2)                                # clapper
    d.line([(64, 112), (84, 120)], fill=(230, 220, 190, 255), width=3)                                  # rope
    d.ellipse([80, 114, 92, 126], fill=red, outline=OUTLINE, width=2)                                   # tassel
    im.save(OUT + 'PitHomeFireBell.png')


def homefigure():
    # round 949: the little wax figure given at the last figure, drawn as the gallery's own figures are
    im = _feature('WaxFigure', random.Random(949)).resize((128, 128), Image.LANCZOS)
    im.save(OUT + 'PitHomeFigure.png')


def homepress():
    # round 939: the little hand press given at the last edition, drawn as the works' own presses are
    im = _feature('PrintingPress', random.Random(939)).resize((128, 128), Image.LANCZOS)
    im.save(OUT + 'PitHomePress.png')


def hometelephone():
    # round 929: a candlestick telephone, black bakelite and brass: a round weighted base with a dial on its front, a
    # tall stem with the mouthpiece flared at the top, the earpiece hanging on its hook at the side on a cord
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    black = (30, 28, 30, 255); brass = (214, 172, 80, 255); shine = (110, 104, 110, 255)
    d.ellipse([30, 100, 98, 124], fill=black, outline=OUTLINE, width=3)                                 # base
    d.polygon([(40, 108), (88, 108), (76, 88), (52, 88)], fill=black, outline=OUTLINE)                  # foot
    d.ellipse([50, 98, 78, 120], fill=(240, 232, 210, 255), outline=brass, width=3)                     # dial
    d.ellipse([60, 105, 68, 113], fill=brass)
    d.rectangle([58, 30, 70, 92], fill=black, outline=OUTLINE, width=2)                                 # stem
    d.line([(61, 34), (61, 88)], fill=shine, width=2)
    d.rectangle([56, 52, 72, 58], fill=brass, outline=OUTLINE)                                          # brass band
    d.polygon([(48, 8), (80, 8), (72, 30), (56, 30)], fill=black, outline=OUTLINE)                      # mouthpiece
    d.ellipse([48, 4, 80, 14], fill=(60, 56, 60, 255), outline=OUTLINE, width=2)
    d.line([(70, 46), (92, 40)], fill=brass, width=4)                                                   # hook
    d.rounded_rectangle([86, 34, 100, 72], 6, fill=black, outline=OUTLINE, width=2)                     # earpiece
    d.ellipse([84, 64, 102, 78], fill=(60, 56, 60, 255), outline=OUTLINE, width=2)
    d.line([(93, 78), (104, 96), (98, 110), (90, 112)], fill=(120, 70, 40, 255), width=3)              # cord
    im.save(OUT + 'PitHomeTelephone.png')


def homebandstand():
    # round 919: the little bandstand given at the last tune, drawn as the park's own bandstands are
    im = _feature('Bandstand', random.Random(919)).resize((128, 128), Image.LANCZOS)
    im.save(OUT + 'PitHomeBandstand.png')


def sheetmusic():
    # round 914: a page of band music, damp and foxed, five staves with notes on them, a title at the top, a corner curling
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(914)
    d.polygon([(24, 10), (104, 10), (104, 106), (96, 118), (24, 118)], fill=(240, 232, 208, 255), outline=OUTLINE)   # the page
    d.polygon([(104, 106), (96, 118), (96, 106)], fill=(214, 204, 178, 255), outline=OUTLINE)                       # curling corner
    for (x, y, r) in ((40, 90, 8), (84, 30, 6), (70, 104, 5)): d.ellipse([x - r, y - r, x + r, y + r], fill=(222, 200, 160, 140))   # foxing
    d.line([(44, 20), (84, 20)], fill=(60, 60, 60, 255), width=3)                                                    # title
    for s in range(5):
        y0 = 32 + s * 16
        for l in range(5): d.line([(30, y0 + l * 2), (98, y0 + l * 2)], fill=(80, 80, 80, 255), width=1)            # a stave
        for n in range(6):
            x = 38 + n * 10; y = y0 + rnd.randint(0, 8)
            d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(30, 30, 30, 255)); d.line([(x + 2, y), (x + 2, y - 7)], fill=(30, 30, 30, 255), width=1)
    im.save(OUT + 'PitSheetMusic.png')


def homedummy():
    # round 909: the tailor's dummy given at the last suit, drawn as the shop's own dummies are, in a dark suit
    im = _feature('TailorsDummy', random.Random(909)).resize((128, 128), Image.LANCZOS)
    im.save(OUT + 'PitHomeDummy.png')


def carboy():
    # round 899: a chemist's carboy, a great round-bellied glass jar of green water with a tall pointed glass stopper,
    # on a little brass stand, the light coming through it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass = (214, 172, 80, 255)
    d.rectangle([40, 112, 88, 122], fill=brass, outline=OUTLINE, width=2)                               # stand
    d.ellipse([28, 44, 100, 116], fill=(60, 190, 110, 210), outline=OUTLINE, width=3)                   # the belly
    d.ellipse([44, 60, 70, 86], fill=(150, 240, 180, 150))                                               # the light in it
    d.rectangle([54, 30, 74, 48], fill=(60, 190, 110, 210), outline=OUTLINE, width=3)                   # neck
    d.polygon([(64, 2), (76, 28), (52, 28)], fill=(200, 230, 210, 200), outline=OUTLINE)                # stopper
    d.line([(40, 70), (40, 98)], fill=(255, 255, 255, 150), width=4)                                     # shine
    im.save(OUT + 'PitCarboy.png')


def remedy():
    # round 890: a little ribbed blue glass bottle with a cork, and a paper label tied round its neck with string
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    blue = (50, 90, 170, 230)
    d.rounded_rectangle([40, 46, 88, 120], 10, fill=blue, outline=OUTLINE, width=3)                       # the bottle
    for x in range(48, 84, 8): d.line([(x, 52), (x, 114)], fill=(30, 60, 130, 255), width=2)             # ribs
    d.rectangle([54, 26, 74, 48], fill=blue, outline=OUTLINE, width=3)                                    # neck
    d.rectangle([52, 10, 76, 28], fill=(190, 150, 100, 255), outline=OUTLINE, width=3)                   # cork
    d.line([(54, 38), (34, 62)], fill=(200, 190, 170, 255), width=2)                                      # string
    d.polygon([(14, 58), (40, 52), (46, 76), (20, 82)], fill=(240, 232, 210, 255), outline=OUTLINE)      # label
    for k in range(3): d.line([(20, 62 + k * 6), (38, 58 + k * 6)], fill=(120, 100, 80, 255), width=1)
    d.line([(46, 56), (46, 108)], fill=(255, 255, 255, 120), width=4)                                     # shine
    im.save(OUT + 'PitRemedy.png')


def barberpole():
    # round 889: a barber's pole on a little wall bracket turned stand: a glass cylinder striped red and white (and a thin
    # blue), with a brass ball on top and a brass cap below, on a short wooden plinth
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass = (214, 172, 80, 255)
    glass = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glass)
    g.rectangle([52, 26, 76, 98], fill=(250, 250, 250, 255))                                             # the glass
    for k in range(-2, 9):
        y = 26 + k * 10
        g.polygon([(52, y + 12), (76, y), (76, y + 5), (52, y + 17)], fill=(206, 40, 48, 255))          # red stripe
        g.polygon([(52, y + 18), (76, y + 6), (76, y + 7), (52, y + 19)], fill=(60, 90, 180, 255))      # thin blue
    im.paste(glass.crop((52, 26, 77, 99)), (52, 26))
    d.rectangle([44, 108, 84, 122], fill=(120, 80, 50, 255), outline=OUTLINE, width=2)                  # plinth
    d.rectangle([50, 98, 78, 110], fill=brass, outline=OUTLINE, width=2)                                 # cap
    d.rectangle([52, 26, 76, 98], outline=OUTLINE, width=3)
    d.line([(58, 30), (58, 94)], fill=(255, 255, 255, 150), width=3)                                     # shine
    d.rectangle([50, 18, 78, 28], fill=brass, outline=OUTLINE, width=2)
    d.ellipse([56, 4, 72, 20], fill=brass, outline=OUTLINE, width=2)                                     # ball
    im.save(OUT + 'PitBarberPole.png')


def lollipop():
    # round 880: a barber's lollipop, a flat round sweet swirled red and white on a paper stick, in a twist of cellophane
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(64, 70), (64, 122)], fill=(244, 240, 230, 255), width=7); d.line([(64, 70), (64, 122)], fill=OUTLINE, width=1)   # stick
    d.ellipse([28, 10, 100, 82], fill=(250, 250, 250, 255), outline=OUTLINE, width=3)
    for k in range(0, 360, 60):
        d.pieslice([30, 12, 98, 80], k, k + 30, fill=(214, 44, 52, 255))                                     # the swirl
    d.ellipse([28, 10, 100, 82], outline=OUTLINE, width=3)
    d.ellipse([54, 36, 74, 56], fill=(250, 250, 250, 255), outline=OUTLINE, width=2)
    d.polygon([(56, 78), (72, 78), (80, 90), (48, 90)], fill=(220, 236, 246, 140), outline=OUTLINE)           # the twist
    d.ellipse([40, 18, 56, 30], fill=(255, 255, 255, 170))                                                    # shine
    im.save(OUT + 'PitLollipop.png')


def sodafountain():
    # round 879: a little soda fountain, a marble block with a chrome tap curving out of the top and a green glass
    # syrup jar either side, and a tall glass under the tap with a scoop floating in it, fizzing
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    marble = (236, 232, 224, 255); vein = (190, 186, 178, 255); chrome = (200, 206, 216, 255)
    d.rectangle([22, 70, 106, 118], fill=marble, outline=OUTLINE, width=3)                               # the block
    for (a, b) in (((30, 80), (52, 104)), ((70, 76), (96, 110)), ((40, 112), (60, 96))):
        d.line([a, b], fill=vein, width=2)
    d.rectangle([18, 64, 110, 72], fill=(60, 60, 64, 255), outline=OUTLINE)                              # the top
    for x in (26, 90):
        d.rectangle([x, 36, x + 14, 64], fill=(90, 170, 120, 200), outline=OUTLINE, width=2)            # syrup jars
        d.rectangle([x - 2, 32, x + 16, 38], fill=chrome, outline=OUTLINE)
    d.rectangle([58, 22, 68, 64], fill=chrome, outline=OUTLINE)                                          # the column
    d.arc([58, 12, 90, 40], 180, 360, fill=OUTLINE, width=8); d.arc([60, 14, 88, 38], 180, 360, fill=chrome, width=4)   # the tap
    d.rectangle([84, 24, 90, 32], fill=chrome, outline=OUTLINE)
    d.polygon([(76, 40), (96, 40), (93, 66), (79, 66)], fill=(230, 160, 170, 200), outline=OUTLINE)     # the glass
    d.ellipse([78, 34, 94, 48], fill=(246, 238, 220, 255), outline=OUTLINE, width=2)                    # the scoop
    d.line([(90, 26), (84, 50)], fill=(220, 60, 70, 255), width=3)                                       # a straw
    for (bx, by) in ((82, 56), (88, 60), (85, 52)):
        d.ellipse([bx - 2, by - 2, bx + 2, by + 2], outline=(255, 255, 255, 255))                       # fizz
    im.save(OUT + 'PitSodaFountain.png')


def mirrorball():
    # round 869: a little mirrorball of square silver facets hanging from a brass hook on a short brass stand,
    # a few facets catching the light
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass = (214, 172, 80, 255); dark = (150, 112, 50, 255)
    d.ellipse([34, 110, 94, 122], fill=dark, outline=OUTLINE, width=2)                                 # base
    d.rectangle([60, 18, 68, 114], fill=brass, outline=OUTLINE)                                         # the post
    d.rectangle([60, 14, 98, 20], fill=brass, outline=OUTLINE)                                          # the arm
    d.line([(94, 20), (94, 34)], fill=(170, 170, 176, 255), width=2)                                    # chain
    cx, cy, r = 90, 62, 28
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(176, 182, 194, 255), outline=OUTLINE, width=3)
    rnd = random.Random(869)
    for gy in range(-r + 4, r - 2, 7):
        for gx in range(-r + 4, r - 2, 7):
            if gx * gx + gy * gy > (r - 4) ** 2: continue
            c = rnd.choice([(150, 156, 170), (196, 202, 214), (226, 230, 238), (120, 126, 140)])
            if rnd.random() < 0.08: c = (255, 255, 255)
            d.rectangle([cx + gx, cy + gy, cx + gx + 5, cy + gy + 5], fill=c + (255,))
    for (sx, sy) in ((40, 40), (30, 76), (112, 100), (20, 100)):
        d.line([(sx - 5, sy), (sx + 5, sy)], fill=(255, 250, 220, 255), width=2); d.line([(sx, sy - 5), (sx, sy + 5)], fill=(255, 250, 220, 255), width=2)   # spots of light
    im.save(OUT + 'PitMirrorball.png')


def speedbadge():
    # round 866: a little enamel badge, a red skate wheel with white spokes and silver wings, on a pin
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    silver = (214, 218, 226, 255); shade = (150, 156, 168, 255)
    for side in (-1, 1):
        for k in range(4):
            x0 = 64 + side * (24 + k * 9); y0 = 54 + k * 6
            d.polygon([(64 + side * 18, 60 + k * 4), (x0 + side * 14, y0 - 8), (x0 + side * 18, y0 + 2), (64 + side * 18, 70 + k * 3)], fill=silver if k % 2 == 0 else shade, outline=OUTLINE)   # feathers
    d.ellipse([38, 38, 90, 90], fill=(196, 40, 52, 255), outline=OUTLINE, width=3)                     # the wheel
    d.ellipse([46, 46, 82, 82], outline=(250, 240, 240, 255), width=3)
    for a in range(0, 360, 45):
        x = 64 + 16 * math.cos(math.radians(a)); y = 64 + 16 * math.sin(math.radians(a))
        d.line([(64, 64), (x, y)], fill=(250, 240, 240, 255), width=3)
    d.ellipse([58, 58, 70, 70], fill=silver, outline=OUTLINE, width=2)                                 # hub
    d.line([(40, 98), (90, 98)], fill=shade, width=3); d.ellipse([86, 95, 92, 101], fill=shade)        # the pin
    im.save(OUT + 'PitSpeedBadge.png')


def rinkskates():
    # round 860: a pair of old white leather roller skates laced together, red wheels, a red toe-stop
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for (ox, oy, c) in ((10, 26, (226, 220, 206, 255)), (40, 44, (244, 240, 230, 255))):
        d.polygon([(ox + 10, oy), (ox + 36, oy), (ox + 40, oy + 36), (ox + 74, oy + 44), (ox + 76, oy + 58), (ox + 6, oy + 58)], fill=c, outline=OUTLINE)   # the boot
        d.rectangle([ox + 4, oy + 58, ox + 78, oy + 64], fill=(120, 120, 128, 255), outline=OUTLINE)                 # the plate
        for wx in (ox + 12, ox + 30, ox + 52, ox + 70):
            d.ellipse([wx - 7, oy + 60, wx + 7, oy + 74], fill=(196, 40, 52, 255), outline=OUTLINE, width=2)        # wheels
            d.ellipse([wx - 2, oy + 65, wx + 2, oy + 69], fill=(240, 220, 220, 255))
        d.ellipse([ox + 74, oy + 50, ox + 84, oy + 62], fill=(196, 40, 52, 255), outline=OUTLINE)                   # toe-stop
        for k in range(4): d.line([(ox + 30, oy + 6 + k * 8), (ox + 40, oy + 10 + k * 8)], fill=(150, 140, 120, 255), width=2)   # eyelets
    d.line([(40, 30), (62, 14), (86, 48)], fill=(250, 250, 250, 255), width=3)                                          # the laces, tied together
    im.save(OUT + 'PitRinkSkates.png')


def servicebell():
    # round 859: a round domed brass service bell with a button on top, on a little mahogany stand with a brass plate
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wood = (104, 44, 30, 255); woodlit = (140, 66, 44, 255); brass = (222, 182, 84, 255); dark = (160, 120, 50, 255)
    d.polygon([(14, 96), (114, 96), (106, 118), (22, 118)], fill=wood, outline=OUTLINE)                 # stand
    d.rectangle([14, 88, 114, 96], fill=woodlit, outline=OUTLINE)
    d.rectangle([48, 102, 80, 112], fill=brass, outline=OUTLINE)                                         # plate
    for x in range(52, 78, 4): d.line([(x, 106), (x + 2, 106)], fill=dark, width=1)
    d.rectangle([58, 82, 70, 88], fill=dark, outline=OUTLINE)                                            # base of the bell
    d.pieslice([26, 34, 102, 130], 180, 360, fill=brass, outline=OUTLINE, width=3)                       # the dome
    d.line([(26, 82), (102, 82)], fill=OUTLINE, width=3)
    d.arc([34, 42, 94, 122], 200, 250, fill=(250, 230, 160, 255), width=5)                               # shine
    d.rectangle([60, 22, 68, 36], fill=dark, outline=OUTLINE)                                            # the stem
    d.ellipse([54, 12, 74, 26], fill=brass, outline=OUTLINE, width=2)                                    # the button
    im.save(OUT + 'PitServiceBell.png')


def pillowchocolate():
    # round 852: a little scallop-shell chocolate half out of its gold foil, on a white folded card
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(18, 84), (100, 70), (112, 96), (30, 112)], fill=(250, 248, 242, 255), outline=OUTLINE)       # card
    d.polygon([(30, 70), (98, 60), (106, 92), (40, 102)], fill=(226, 186, 70, 255), outline=OUTLINE)         # foil
    for k in range(6): d.line([(38 + k * 11, 72 - k), (44 + k * 11, 98 - k * 2)], fill=(250, 220, 120, 255), width=2)
    cx, cy = 64, 54
    d.pieslice([cx - 34, cy - 30, cx + 34, cy + 38], 200, 340, fill=(92, 52, 30, 255), outline=OUTLINE, width=3)   # the shell
    for a in range(205, 340, 15):
        x = cx + 32 * math.cos(math.radians(a)); y = cy + 4 + 32 * math.sin(math.radians(a))
        d.line([(cx, cy + 6), (x, y)], fill=(130, 80, 46, 255), width=3)
    d.polygon([(cx - 10, cy + 6), (cx + 10, cy + 6), (cx + 6, cy + 16), (cx - 6, cy + 16)], fill=(92, 52, 30, 255), outline=OUTLINE)
    d.ellipse([cx - 18, cy - 18, cx - 8, cy - 12], fill=(170, 120, 90, 200))                                     # shine
    im.save(OUT + 'PitPillowChocolate.png')


def roomkey():
    # round 850: an old hotel room key on a heavy brass teardrop fob with a stamped number, a ring through both
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass = (222, 182, 84, 255); dark = (160, 120, 50, 255)
    d.ellipse([46, 14, 70, 38], outline=(170, 170, 176, 255), width=4)                                    # the ring
    d.polygon([(40, 34), (84, 34), (96, 70), (62, 118), (28, 70)], fill=brass, outline=OUTLINE)           # fob
    d.polygon([(46, 40), (78, 40), (88, 68), (62, 106), (36, 68)], outline=dark, width=2)
    d.text((48, 56), "44", fill=(90, 60, 20, 255))
    d.ellipse([56, 80, 66, 90], fill=(60, 40, 20, 255)); d.polygon([(58, 88), (64, 88), (66, 98), (56, 98)], fill=(60, 40, 20, 255))   # keyhole
    d.line([(68, 30), (110, 64)], fill=brass, width=6); d.line([(68, 30), (110, 64)], fill=OUTLINE, width=1)          # the key
    d.ellipse([60, 22, 76, 38], fill=brass, outline=OUTLINE, width=2)
    d.rectangle([100, 60, 106, 72], fill=brass, outline=OUTLINE); d.rectangle([94, 56, 100, 66], fill=brass, outline=OUTLINE)
    im.save(OUT + 'PitRoomKey.png')


def studiocamera():
    # round 849: a small folding travelling camera of dark wood and brass on three short legs, black leather bellows
    # folded out to a brass lens, a flashbulb on a stalk with a silver reflector dish
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wood = (110, 70, 42, 255); brass = (214, 172, 80, 255)
    for (x0, x1) in ((70, 40), (70, 100), (74, 78)):
        d.line([(x0, 84), (x1, 122)], fill=(80, 52, 32, 255), width=6); d.line([(x0, 84), (x1, 122)], fill=OUTLINE, width=1)
    d.rectangle([60, 78, 84, 88], fill=brass, outline=OUTLINE, width=2)                                   # tripod head
    d.rectangle([66, 40, 104, 80], fill=wood, outline=OUTLINE, width=3)                                   # body
    for k in range(4):                                                                                    # bellows
        x = 62 - k * 8; h = 18 - k * 2
        d.rectangle([x - 6, 60 - h, x + 2, 60 + h], fill=(40, 30, 28, 255) if k % 2 else (60, 44, 40, 255), outline=OUTLINE, width=2)
    d.rectangle([26, 48, 34, 72], fill=wood, outline=OUTLINE, width=2)                                    # lens board
    d.ellipse([12, 50, 30, 70], fill=brass, outline=OUTLINE, width=3)                                     # lens
    d.ellipse([16, 54, 26, 66], fill=(30, 40, 60, 255)); d.ellipse([18, 56, 21, 59], fill=(200, 220, 255, 255))
    d.line([(96, 40), (100, 16)], fill=(160, 160, 166, 255), width=3)                                     # flash stalk
    d.pieslice([86, 0, 116, 26], 180, 360, fill=(220, 224, 230, 255), outline=OUTLINE, width=2)           # reflector
    d.ellipse([95, 6, 107, 18], fill=(255, 252, 230, 255), outline=OUTLINE, width=1)                      # bulb
    d.line([(70, 46), (100, 46)], fill=brass, width=2); d.line([(70, 74), (100, 74)], fill=brass, width=2)
    im.save(OUT + 'PitStudioCamera.png')


def framedportrait():
    # round 842: a sepia portrait in a heavy dark wooden frame with a gilt slip, on a little easel stand, seen front-on
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(64, 100), (40, 124)], fill=(90, 60, 40, 255), width=5); d.line([(64, 100), (88, 124)], fill=(90, 60, 40, 255), width=5)
    d.rectangle([18, 8, 110, 108], fill=(70, 42, 26, 255), outline=OUTLINE, width=3)                              # frame
    for k in range(3): d.rectangle([22 + k, 12 + k, 106 - k, 104 - k], outline=(96, 60, 36, 255))
    d.rectangle([28, 18, 100, 98], fill=(214, 176, 90, 255), outline=OUTLINE, width=1)                            # gilt slip
    d.rectangle([32, 22, 96, 94], fill=(186, 150, 106, 255))                                                      # the print
    d.rectangle([32, 22, 96, 56], fill=(204, 176, 134, 255))                                                      # backdrop
    for x in range(34, 96, 9): d.rectangle([x, 44, x + 3, 58], fill=(222, 198, 158, 255))
    d.rectangle([32, 58, 96, 94], fill=(156, 120, 84, 255))
    d.ellipse([54, 28, 74, 48], fill=(226, 202, 166, 255))                                                        # sitter
    d.polygon([(48, 50), (80, 50), (86, 92), (42, 92)], fill=(74, 52, 36, 255))
    d.ellipse([58, 36, 61, 39], fill=(80, 60, 40, 255)); d.ellipse([67, 36, 70, 39], fill=(80, 60, 40, 255))
    d.ellipse([20, 10, 34, 16], fill=(255, 255, 255, 90))                                                         # a shine on the frame
    im.save(OUT + 'PitFramedPortrait.png')


def photograph():
    # round 840: an old cabinet photograph on stiff cream card with a gold rule, a sepia portrait of a figure on a chair
    # in front of a painted backdrop of a balustrade, a corner a little bent
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(26, 12), (104, 12), (104, 114), (34, 114), (26, 106)], fill=(236, 226, 200, 255), outline=OUTLINE)    # card
    d.polygon([(26, 106), (34, 114), (34, 106)], fill=(200, 188, 160, 255), outline=OUTLINE)                          # bent corner
    d.rectangle([34, 20, 96, 96], fill=(176, 140, 100, 255), outline=(190, 150, 70, 255), width=2)                     # the print
    d.rectangle([36, 22, 94, 62], fill=(196, 168, 128, 255))                                                           # backdrop
    for x in range(38, 94, 8): d.rectangle([x, 50, x + 3, 64], fill=(214, 190, 150, 255))                              # balustrade
    d.line([(36, 50), (94, 50)], fill=(214, 190, 150, 255), width=2)
    d.rectangle([36, 64, 94, 94], fill=(150, 116, 80, 255))                                                            # floor
    d.rectangle([50, 66, 80, 90], fill=(110, 76, 50, 255))                                                             # chair
    d.ellipse([58, 30, 72, 46], fill=(220, 196, 160, 255))                                                             # the sitter's head
    d.polygon([(54, 48), (76, 48), (80, 84), (50, 84)], fill=(70, 50, 36, 255))                                        # dark coat
    d.line([(56, 84), (56, 94)], fill=(70, 50, 36, 255), width=5); d.line([(74, 84), (74, 94)], fill=(70, 50, 36, 255), width=5)
    d.rectangle([34, 20, 96, 96], outline=(120, 90, 60, 255), width=1)
    d.line([(46, 104), (84, 104)], fill=(190, 150, 70, 255), width=2)                                                  # gold name
    im.save(OUT + 'PitPhotograph.png')


def sourdoughcrock():
    # round 839: a heavy stoneware crock, cream above and brown-glazed below, a checked cloth tied over its mouth with
    # string, a bubble of starter pushing up the cloth and a drip of it down the side, a wooden spoon leaning against it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([26, 104, 102, 118], fill=(0, 0, 0, 60))                                                    # shadow
    d.rounded_rectangle([28, 40, 100, 112], radius=18, fill=(236, 226, 200, 255), outline=OUTLINE, width=3) # crock
    d.rounded_rectangle([28, 78, 100, 112], radius=18, fill=(140, 86, 46, 255))                            # brown glaze
    d.rectangle([30, 78, 98, 90], fill=(140, 86, 46, 255))
    for x in range(34, 96, 7): d.line([(x, 78), (x + 3, 84)], fill=(236, 226, 200, 255), width=2)          # drips of glaze
    d.rounded_rectangle([28, 40, 100, 112], radius=18, outline=OUTLINE, width=3)
    d.ellipse([24, 26, 104, 50], fill=(220, 210, 190, 255), outline=OUTLINE, width=3)                      # the rim
    d.polygon([(20, 36), (108, 36), (100, 56), (28, 56)], fill=(250, 248, 240, 255), outline=OUTLINE)    # cloth
    for x in range(24, 106, 10):
        d.line([(x, 36), (x - 2, 56)], fill=(200, 70, 70, 255), width=3)                                   # checks
    for y in (42, 50): d.line([(22, y), (106, y)], fill=(200, 70, 70, 160), width=3)
    d.ellipse([46, 20, 82, 44], fill=(250, 248, 240, 255), outline=OUTLINE, width=2)                       # bubble under cloth
    d.line([(28, 56), (100, 56)], fill=(150, 120, 80, 255), width=4)                                       # string
    d.ellipse([90, 56, 100, 62], fill=(150, 120, 80, 255))
    d.polygon([(40, 58), (46, 58), (45, 74), (41, 74)], fill=(244, 240, 222, 255), outline=OUTLINE)        # starter drip
    d.ellipse([39, 71, 47, 79], fill=(244, 240, 222, 255), outline=OUTLINE)
    d.line([(104, 108), (114, 30)], fill=(196, 150, 96, 255), width=6)                                     # spoon handle
    d.ellipse([106, 18, 122, 38], fill=(196, 150, 96, 255), outline=OUTLINE, width=2)
    d.line([(104, 108), (114, 30)], fill=OUTLINE, width=1)
    im.save(OUT + 'PitSourdoughCrock.png')


def stickybun():
    # round 836: a round sticky bun a little from above, golden brown, a cinnamon swirl in darker brown spiralling in,
    # thick white glaze drizzled over and pooling, a few pecan crumbs, a shine
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([18, 34, 110, 108], fill=(120, 70, 30, 255))                                                  # shadow side
    d.ellipse([18, 26, 110, 100], fill=(206, 140, 70, 255), outline=OUTLINE, width=3)                      # the bun
    pts = []
    for k in range(160):
        a = k * 0.12
        r = 4 + a * 2.4
        if r > 42: break
        pts.append((64 + r * math.cos(a), 63 + r * 0.8 * math.sin(a)))
    d.line(pts, fill=(120, 64, 24, 255), width=5)                                                          # the swirl
    rng = random.Random(836)
    for i in range(7):                                                                                     # glaze drizzle
        x0 = rng.uniform(30, 98); y0 = rng.uniform(36, 88)
        d.line([(x0 - 16, y0 - 6), (x0, y0 + 2), (x0 + 16, y0 - 4)], fill=(252, 250, 240, 255), width=4)
    for i in range(3):
        x = rng.uniform(40, 88); y = rng.uniform(44, 80)
        d.ellipse([x - 7, y - 5, x + 7, y + 5], fill=(252, 250, 240, 255))                                 # pools
    for i in range(6):
        x = rng.uniform(34, 94); y = rng.uniform(40, 86)
        d.polygon([(x, y - 3), (x + 4, y), (x, y + 3), (x - 4, y)], fill=(140, 84, 40, 255))               # pecan crumbs
    d.ellipse([34, 34, 52, 42], fill=(255, 255, 255, 200))                                                 # shine
    d.ellipse([18, 26, 110, 100], outline=OUTLINE, width=3)
    im.save(OUT + 'PitStickyBun.png')


def cakeslice():
    # round 833: a wedge of white wedding cake on a paper doily seen a little from the side: three sponge tiers with red
    # jam and cream between, thick white icing over the top and back, piped beads along the edge, a pink sugar rose
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([10, 84, 118, 116], fill=(248, 246, 240, 255), outline=(190, 186, 176, 255), width=2)          # the doily
    for k in range(20):
        a = k * math.pi / 10.0
        x = 64 + 54 * math.cos(a); y = 100 + 16 * math.sin(a)
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(248, 246, 240, 255), outline=(190, 186, 176, 255))
    # the cut face (a triangle wedge: point at left front, back edge at right)
    d.polygon([(22, 60), (100, 34), (100, 104), (22, 104)], fill=(246, 226, 170, 255))                    # sponge
    for y0 in (74, 88):
        d.polygon([(22, y0 - 1), (100, y0 - 27), (100, y0 - 21), (22, y0 + 5)], fill=(196, 40, 60, 255))  # jam
        d.polygon([(22, y0 + 5), (100, y0 - 21), (100, y0 - 18), (22, y0 + 8)], fill=(252, 250, 240, 255)) # cream
    d.polygon([(22, 60), (100, 34), (100, 104), (22, 104)], outline=OUTLINE, width=3)
    # icing on top and the back
    d.polygon([(22, 60), (100, 34), (112, 40), (112, 100), (100, 104), (100, 34)], fill=(252, 252, 250, 255))
    d.polygon([(22, 60), (100, 34), (112, 40), (34, 62)], fill=(255, 255, 255, 255), outline=OUTLINE)
    d.polygon([(100, 34), (112, 40), (112, 100), (100, 104)], fill=(236, 236, 240, 255), outline=OUTLINE)
    d.line([(22, 60), (34, 62)], fill=OUTLINE, width=2)
    for k in range(9):
        t = k / 8.0
        x = 34 + (112 - 34) * t; y = 62 + (40 - 62) * t
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(255, 255, 255, 255), outline=(170, 170, 180, 255))   # piped beads
    # a pink sugar rose and two green leaves
    d.polygon([(70, 46), (60, 40), (66, 52)], fill=(110, 170, 90, 255), outline=OUTLINE)
    d.polygon([(84, 44), (94, 38), (88, 50)], fill=(110, 170, 90, 255), outline=OUTLINE)
    d.ellipse([66, 32, 88, 52], fill=(240, 150, 176, 255), outline=OUTLINE, width=2)
    d.arc([70, 36, 84, 48], 0, 300, fill=(200, 90, 120, 255), width=2)
    d.arc([74, 39, 81, 45], 60, 360, fill=(200, 90, 120, 255), width=2)
    im.save(OUT + 'PitWeddingCakeSlice.png')


def popcornbox():
    # round 816: a tapered red-and-white striped paper box heaped with popcorn, pale yellow puffs piled over the brim
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    top, bot = (30, 98, 50), (40, 88, 116)
    d.polygon([(top[0], top[2]), (top[1], top[2]), (bot[1], bot[2]), (bot[0], bot[2])], fill=(246, 242, 232, 255))
    for k in range(5):
        if k % 2: continue
        x0 = top[0] + (top[1] - top[0]) * k / 5.0; x1 = top[0] + (top[1] - top[0]) * (k + 1) / 5.0
        y0 = bot[0] + (bot[1] - bot[0]) * k / 5.0; y1 = bot[0] + (bot[1] - bot[0]) * (k + 1) / 5.0
        d.polygon([(x0, top[2]), (x1, top[2]), (y1, bot[2]), (y0, bot[2])], fill=(206, 48, 52, 255))
    d.polygon([(top[0], top[2]), (top[1], top[2]), (bot[1], bot[2]), (bot[0], bot[2])], outline=OUTLINE)
    rng = random.Random(816)
    for i in range(34):
        x = rng.uniform(32, 96); y = rng.uniform(22, 56) + abs(x - 64) * 0.35
        r = rng.uniform(6, 10)
        d.ellipse([x - r, y - r, x + r, y + r], fill=(252, 240, 196, 255), outline=(150, 120, 70, 255), width=2)
        d.ellipse([x - r * 0.4, y - r * 0.5, x + r * 0.2, y], fill=(255, 250, 230, 255))
    im.save(OUT + 'PitPopcorn.png')


def icestub():
    # round 812: a little cardboard tub of ice cream a little from above, the lid off and leaning on it, pink and cream
    # inside in two halves, a flat wooden spoon stuck in
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(34, 60), (94, 60), (88, 110), (40, 110)], fill=(240, 236, 226, 255), outline=OUTLINE)     # the tub
    d.line([(36, 74), (92, 74)], fill=(80, 130, 200, 255), width=4)                                        # a blue band
    d.ellipse([34, 50, 94, 70], fill=(250, 200, 214, 255), outline=OUTLINE, width=3)                       # ice cream
    d.pieslice([34, 50, 94, 70], 90, 270, fill=(252, 244, 220, 255))
    d.ellipse([34, 50, 94, 70], outline=OUTLINE, width=3)
    d.ellipse([84, 30, 118, 52], fill=(240, 236, 226, 255), outline=OUTLINE, width=3)                     # the lid
    d.ellipse([90, 34, 112, 48], outline=(80, 130, 200, 255), width=2)
    d.polygon([(58, 58), (64, 26), (72, 26), (66, 58)], fill=(214, 184, 130, 255), outline=OUTLINE)       # the spoon
    im.save(OUT + 'PitIcesTub.png')


def wateringcan():
    # round 809: an old green watering can a little from the side, dented, a long spout with a brass rose, a high
    # handle, a drip at the rose, a few flecks of rust
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    green, dark = (86, 130, 96, 255), (60, 96, 70, 255)
    d.polygon([(26, 58), (74, 58), (78, 112), (22, 112)], fill=green, outline=OUTLINE)                     # the body
    d.ellipse([22, 104, 78, 118], fill=dark, outline=OUTLINE, width=2)
    d.ellipse([26, 52, 74, 64], fill=dark, outline=OUTLINE, width=2)                                       # the top
    d.line([(74, 96), (112, 54)], fill=OUTLINE, width=9); d.line([(74, 96), (112, 54)], fill=green, width=5)   # spout
    d.ellipse([104, 42, 122, 60], fill=(200, 160, 70, 255), outline=OUTLINE, width=2)                     # the rose
    for (x, y) in ((110, 48), (115, 50), (112, 53), (116, 46)): d.point((x, y), fill=OUTLINE)
    d.ellipse([110, 64, 116, 72], fill=(160, 200, 240, 220))                                               # a drip
    d.arc([22, 22, 78, 94], 190, 350, fill=OUTLINE, width=9); d.arc([22, 22, 78, 94], 190, 350, fill=green, width=5)   # handle
    d.line([(40, 76), (46, 84)], fill=dark, width=2)                                                       # a dent
    for (x, y) in ((32, 90), (60, 72), (66, 100)): d.ellipse([x, y, x + 4, y + 3], fill=(150, 90, 50, 255))  # rust
    im.save(OUT + 'PitWateringCan.png')


def sunflowerseeds():
    # round 805: a little heap of sunflower seeds, each a striped black and grey teardrop, on a twist of brown paper
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(805)
    d.polygon([(14, 96), (64, 70), (116, 92), (70, 118)], fill=(190, 156, 110, 255), outline=OUTLINE)      # paper
    d.line([(30, 98), (66, 82)], fill=(160, 126, 86, 255), width=2)
    from math import cos as _cos, sin as _sin
    for k in range(22):
        x = 40 + rnd.randint(0, 48); y = 70 + rnd.randint(0, 26) - abs(x - 64) // 3
        a = rnd.uniform(0, 6.28)
        # a teardrop: blunt at the back, pointed at the front, turned by a
        pts = [(x + (r_c * _cos(a)) - (r_s * _sin(a)), y + (r_c * _sin(a)) + (r_s * _cos(a))) for (r_c, r_s) in [((4.2 + 4.8 * max(0.0, _cos(j * 6.2832 / 14)) ** 1.5) * _cos(j * 6.2832 / 14), 4.0 * _sin(j * 6.2832 / 14)) for j in range(14)]]
        d.polygon(pts, fill=(40, 36, 34, 255), outline=OUTLINE)
        d.line([(x + 7 * _cos(a), y + 7 * _sin(a)), (x + 2 * _cos(a + 3.14), y + 2 * _sin(a + 3.14))], fill=(180, 176, 166, 255), width=1)
    im.save(OUT + 'PitSunflowerSeeds.png')


def seedtray():
    # round 802: a wooden seed tray a little from above, dark compost in it, rows of seedlings of different heights and
    # greens, a white label stick at one end, and one odd seedling with a pale glow
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(802)
    d.polygon([(12, 58), (116, 58), (108, 110), (20, 110)], fill=(150, 108, 66, 255), outline=OUTLINE)    # the tray
    d.polygon([(20, 62), (108, 62), (102, 98), (26, 98)], fill=(60, 44, 32, 255))                          # compost
    for k in range(6): d.line([(22 + k * 2, 102 + k), (106 - k * 2, 102 + k)], fill=(130, 92, 56, 255), width=1)
    greens = [(90, 160, 70), (120, 180, 80), (70, 140, 90), (140, 190, 100)]
    for row in range(3):
        for col in range(7):
            x = 32 + col * 11 + row * 2; y = 72 + row * 11
            h = rnd.randint(4, 16)
            g = rnd.choice(greens)
            d.line([(x, y), (x, y - h)], fill=g + (255,), width=2)
            d.ellipse([x - 5, y - h - 3, x, y - h + 2], fill=g + (255,)); d.ellipse([x, y - h - 4, x + 5, y - h + 1], fill=g + (255,))
    d.ellipse([84, 54, 100, 70], fill=(230, 250, 200, 110))                                               # the odd one
    d.line([(92, 84), (92, 62)], fill=(200, 230, 170, 255), width=2); d.ellipse([86, 56, 98, 66], fill=(240, 255, 210, 255), outline=OUTLINE)
    d.rectangle([16, 40, 22, 80], fill=(244, 244, 236, 255), outline=OUTLINE, width=2)                    # label stick
    d.line([(18, 46), (20, 60)], fill=(80, 80, 120, 255), width=1)
    im.save(OUT + 'PitSeedTray.png')


def leaversbook():
    # round 799: an autograph book lying open, pastel pages, every page scribbled over in different inks with
    # little signatures, a fin print, a crab-claw print, a chalk star, a ribbon bookmark
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(10, 36), (64, 30), (118, 36), (118, 108), (64, 102), (10, 108)], fill=(120, 60, 90, 255), outline=OUTLINE)  # cover
    d.polygon([(16, 38), (62, 33), (62, 98), (16, 102)], fill=(246, 226, 236, 255), outline=OUTLINE)           # left page
    d.polygon([(66, 33), (112, 38), (112, 102), (66, 98)], fill=(226, 240, 236, 255), outline=OUTLINE)         # right page
    inks = [(60, 60, 140, 255), (160, 50, 60, 255), (40, 120, 80, 255), (120, 60, 140, 255), (30, 30, 30, 255)]
    rnd = random.Random(799)
    for k in range(9):                                                                                   # signatures
        side = k % 2
        x0 = (22 if side == 0 else 72) + rnd.randint(0, 10); y0 = 44 + (k // 2) * 12 + rnd.randint(-2, 2)
        pts = [(x0 + i * 4, y0 + rnd.randint(-3, 3)) for i in range(5 + rnd.randint(0, 3))]
        d.line(pts, fill=inks[k % len(inks)], width=2)
    d.ellipse([28, 80, 40, 92], fill=(90, 150, 200, 255)); d.ellipse([42, 84, 48, 90], fill=(90, 150, 200, 255))   # a fin print
    d.polygon([(84, 82), (92, 76), (96, 86), (90, 84)], fill=(210, 90, 60, 255))                                  # a claw print
    d.polygon([(100, 76), (102, 82), (108, 82), (103, 86), (105, 92), (100, 88), (95, 92), (97, 86), (92, 82), (98, 82)], fill=(250, 250, 250, 255), outline=(150, 150, 150, 255))  # a chalk star
    d.line([(64, 30), (64, 102)], fill=OUTLINE, width=2)
    d.line([(60, 32), (56, 124)], fill=(220, 180, 60, 255), width=4)                                               # ribbon
    im.save(OUT + 'PitLeaversBook.png')


def rosette():
    # round 797: a sports day rosette, pleated blue ribbon round a gold centre with a red 1, two tails hanging below
    from math import cos as _cos, sin as _sin
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    blue, dark = (60, 110, 200, 255), (36, 70, 140, 255)
    d.polygon([(52, 70), (40, 120), (52, 112), (60, 122), (64, 72)], fill=blue, outline=OUTLINE)          # tails
    d.polygon([(76, 70), (88, 120), (76, 112), (68, 122), (64, 72)], fill=dark, outline=OUTLINE)
    pts = []
    for i in range(32):                                                                                    # pleats
        r = 44 if i % 2 == 0 else 36
        a = i * 6.2832 / 32
        pts.append((64 + r * _cos(a), 56 + r * _sin(a)))
    d.polygon(pts, fill=blue, outline=OUTLINE)
    for i in range(16):
        a = i * 6.2832 / 16
        d.line([(64 + 22 * _cos(a), 56 + 22 * _sin(a)), (64 + 40 * _cos(a), 56 + 40 * _sin(a))], fill=dark, width=2)
    d.ellipse([42, 34, 86, 78], fill=(236, 196, 60, 255), outline=OUTLINE, width=3)                       # the centre
    d.ellipse([48, 40, 80, 72], outline=(190, 150, 30, 255), width=2)
    d.line([(60, 46), (66, 42), (66, 70)], fill=(200, 40, 40, 255), width=5)                              # a 1
    d.line([(58, 70), (74, 70)], fill=(200, 40, 40, 255), width=4)
    im.save(OUT + 'PitRosette.png')


def wallflowercard():
    # round 776: a little folded lilac dance card, open, lines down both halves, one line filled in, a tiny pencil on
    # a cord hanging from the fold
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    lilac, line = (214, 196, 232, 255), (150, 130, 176, 255)
    d.polygon([(16, 30), (64, 38), (64, 108), (16, 100)], fill=lilac, outline=OUTLINE)                  # left leaf
    d.polygon([(64, 38), (112, 30), (112, 100), (64, 108)], fill=(228, 214, 242, 255), outline=OUTLINE)  # right leaf
    d.line([(64, 38), (64, 108)], fill=OUTLINE, width=3)
    for k in range(5):
        y = 50 + k * 11
        d.line([(24, y - 2), (56, y + 2)], fill=line, width=2)
        d.line([(72, y + 2), (104, y - 2)], fill=line, width=2)
    d.line([(74, 62), (100, 58)], fill=(70, 40, 90, 255), width=4)                                         # one name
    d.line([(64, 104), (58, 118)], fill=(180, 60, 90, 255), width=2)                                      # the cord
    d.line([(58, 118), (40, 122)], fill=(230, 200, 90, 255), width=5)                                     # the pencil
    d.polygon([(40, 119), (32, 123), (40, 125)], fill=(60, 50, 50, 255))
    d.line([(20, 28), (60, 24)], fill=(180, 60, 90, 255), width=4)                                        # a ribbon
    im.save(OUT + 'PitWallflowerCard.png')


def chandelierdrops():
    # round 774: a little heap of cut-glass drops, pale blue-white, each a faceted teardrop with a bright facet line
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(774)
    for k in range(7):
        x, y = rnd.randint(34, 94), rnd.randint(44, 96)
        a = rnd.choice([-1, 1]) * rnd.randint(0, 8)
        pts = [(x + a, y - 22), (x - 10, y), (x, y + 14), (x + 10, y)]
        d.polygon(pts, fill=(222, 236, 250, 235), outline=OUTLINE)
        d.line([(x + a, y - 22), (x, y + 14)], fill=(150, 176, 210, 255), width=2)
        d.line([(x - 10, y), (x + 10, y)], fill=(255, 255, 255, 255), width=2)
    im.save(OUT + 'PitChandelierDrops.png')


def masquerademask():
    # round 773: a gold masquerade mask face-on: two swept wings with eyeholes, dark bands across it like the cuttle's,
    # a little plume of feathers at one side and a ribbon trailing from the other
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    gold, dark = (214, 168, 66, 255), (34, 28, 40, 255)
    for k in range(3):                                                                                    # the plume
        d.polygon([(98, 52), (110 + k * 4, 14 + k * 8), (104 + k * 6, 46)], fill=(140, 30, 50, 255), outline=OUTLINE)
    d.line([(20, 64), (6, 98), (14, 112)], fill=(140, 30, 50, 255), width=4)                             # the ribbon
    pts = [(14, 54), (40, 42), (64, 50), (88, 42), (114, 54), (108, 74), (86, 84), (64, 74), (42, 84), (20, 74)]
    d.polygon(pts, fill=gold, outline=OUTLINE, width=4)                                                  # the mask
    d.line([(30, 48), (36, 80)], fill=dark, width=5); d.line([(98, 48), (92, 80)], fill=dark, width=5)   # its bands
    d.line([(64, 52), (64, 72)], fill=dark, width=5)
    d.ellipse([34, 54, 56, 70], fill=(0, 0, 0, 0), outline=OUTLINE, width=4)                              # eyeholes
    d.ellipse([72, 54, 94, 70], fill=(0, 0, 0, 0), outline=OUTLINE, width=4)
    d.ellipse([20, 56, 28, 62], fill=(250, 226, 150, 255))                                                # the shine
    im.save(OUT + 'PitMasqueradeMask.png')


def picklejar():
    # round 609: a tall sealed jar from a drowned kitchen dresser, wax on the lid, a curled pale creature in green brine,
    # and a paper label in brown ink
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([34, 28, 94, 116], 14, fill=(150, 190, 120, 200), outline=OUTLINE, width=4)        # the jar and its brine
    d.ellipse([46, 50, 84, 92], outline=(236, 226, 206, 255), width=9)                                     # something curled up
    d.polygon([(80, 52), (92, 44), (88, 60)], fill=(236, 226, 206, 255), outline=OUTLINE)                   # its tail
    d.ellipse([50, 80, 56, 86], fill=OUTLINE)                                                              # its eye
    for k in range(5):
        d.line([(40 + k * 4, 104 - k * 9), (40 + k * 4, 100 - k * 9)], fill=(220, 240, 200, 200), width=2)   # a sprig of something
    d.rectangle([40, 96, 88, 110], fill=(236, 222, 186, 255), outline=(120, 90, 60, 255), width=2)        # the label
    d.line([(46, 103), (82, 103)], fill=(120, 70, 40, 255), width=2)
    d.rounded_rectangle([30, 14, 98, 32], 6, fill=(150, 40, 40, 255), outline=OUTLINE, width=4)            # the wax over the lid
    d.ellipse([54, 16, 74, 30], fill=(190, 60, 60, 255), outline=OUTLINE, width=2)                         # its seal
    im.save(OUT + 'PitPickleJar.png')

FEATURES = ['Siphon', 'GlassSponge', 'Tentacle', 'Clam', 'Prism', 'Fossil', 'Starstone', 'Tooth', 'Wreck', 'CoralHead', 'KelpTrunk', 'IcePillar', 'Column', 'Rib', 'Brinicle', 'AmberStone', 'AuroraCrystal', 'GlassShard', 'SulphurChimney', 'TarBones', 'Bookshelf', 'DivingBell', 'GlassFlower', 'Statue', 'EggTree', 'Keel', 'Lash', 'Stove', 'RecipeShelf', 'PaleCook', 'SaltPillar', 'WellBucket', 'DryTank', 'LostShelf', 'HotPool', 'Furnace', 'Stage', 'Mainspring', 'Telescope', 'Cradle', 'Pigeonholes', 'Galloper', 'Cage', 'Departures', 'SpiralStair', 'DivingBoard', 'Escalator', 'StarProjector', 'Chandelier', 'GiltMirror', 'WashingMachine', 'Blackboard', 'SchoolBell', 'PottingBench', 'GardenShed', 'Sunflower', 'CinemaSeats', 'ToyShelf', 'RockingHorse', 'DollsHouse', 'FortuneTeller', 'BakersOven', 'PortraitCamera', 'FrontDesk', 'SkateHire', 'IceCreamCounter', 'BarberChair', 'DispensingCounter', 'CuttingTable', 'TailorsDummy', 'Bandstand', 'Switchboard', 'PrintingPress', 'WaxFigure', 'FireEngine', 'PawnCounter', 'BowlingLane', 'WardBed', 'InstrumentScreen', 'Noticeboard', 'PetrolPump', 'Slipway', 'Millstones', 'BottleKiln', 'Anvil', 'Cask', 'CheesePress', 'RopeCoil', 'Skep', 'LockGate', 'Dovecote', 'ShellHeap', 'PostScales', 'DeadLetterDoor', 'LifeguardChair']

def features():
    import os
    for kind in FEATURES:
        folder = OUT + 'Features/' + kind + '/'
        os.makedirs(folder, exist_ok=True)
        for v in range(3):
            _feature(kind, random.Random(sum(map(ord, kind)) * 7 + v * 131)).resize((128, 128), Image.LANCZOS).save(folder + kind + chr(ord('A') + v) + '.png')

# ------------------------------------------------------------------ art overhaul, items round 1 (9 Dec): look-alikes, and
# keepsakes whose creature was remade so the old picture no longer matched (these definitions replace the ones above)

def bottle():
    # round 604: a green glass bottle lying down, corked, a rolled note inside. Items round 1: the empty one now
    # stands up, clear and pale, its cork lying beside it; the reply is a squat brown bottle standing at a lean, its
    # neck sealed in dripping red wax, a scroll tied with string inside
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([22, 42, 86, 98], 16, fill=(70, 140, 100, 170), outline=OUTLINE, width=4)
    d.rectangle([84, 58, 108, 80], fill=(70, 140, 100, 170), outline=OUTLINE, width=4)
    d.rectangle([106, 60, 118, 78], fill=(176, 130, 80, 255), outline=OUTLINE, width=3)
    d.rounded_rectangle([34, 58, 78, 82], 8, fill=(236, 222, 186, 255), outline=(120, 100, 70, 255), width=2)
    d.line([(40, 66), (72, 66)], fill=(150, 130, 100, 255), width=2); d.line([(40, 73), (66, 73)], fill=(150, 130, 100, 255), width=2)
    d.line([(30, 50), (60, 46)], fill=(220, 255, 230, 200), width=3)
    d.ellipse([16, 92, 34, 104], fill=(230, 220, 190, 160))
    im.save(OUT + 'PitBottle.png')
    # the empty one: upright, tall, pale clear glass, nothing inside, the cork on the sand beside it
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([24, 104, 104, 120], fill=(230, 220, 190, 120))
    d.rounded_rectangle([40, 48, 80, 114], 12, fill=(196, 226, 214, 120), outline=OUTLINE, width=4)       # the body
    d.polygon([(46, 50), (54, 30), (66, 30), (74, 50)], fill=(196, 226, 214, 120), outline=OUTLINE)       # the shoulders
    d.rectangle([54, 12, 66, 32], fill=(196, 226, 214, 120), outline=OUTLINE, width=4)                   # the neck
    d.rectangle([52, 8, 68, 14], fill=(196, 226, 214, 160), outline=OUTLINE, width=2)                    # the lip
    d.line([(48, 58), (48, 104)], fill=(250, 255, 252, 220), width=4)                                     # shine
    d.line([(58, 18), (58, 28)], fill=(250, 255, 252, 220), width=2)
    d.polygon([(86, 104), (100, 98), (106, 108), (92, 114)], fill=(176, 130, 80, 255), outline=OUTLINE)   # the cork, kept
    im.save(OUT + 'PitBottleEmpty.png')
    # the reply: squat, brown, leaning, the neck drowned in red wax with drips, a scroll tied with string inside
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([18, 102, 110, 120], fill=(230, 220, 190, 120))
    body = [(30, 70), (62, 50), (96, 82), (88, 104), (54, 116), (26, 100)]
    d.polygon(body, fill=(120, 76, 30, 190), outline=OUTLINE)
    d.line(body + [body[0]], fill=OUTLINE, width=4)
    d.rounded_rectangle([42, 76, 80, 96], 8, fill=(244, 236, 214, 255), outline=(120, 100, 70, 255), width=2)   # the scroll
    d.line([(60, 74), (60, 98)], fill=(200, 60, 50, 255), width=3)                                        # its string
    d.polygon([(52, 54), (66, 30), (80, 38), (70, 62)], fill=(120, 76, 30, 190), outline=OUTLINE)         # the neck
    d.polygon([(62, 32), (70, 14), (88, 24), (80, 42), (76, 50), (72, 42), (66, 44)], fill=(178, 34, 38, 255), outline=OUTLINE)   # the wax
    d.ellipse([68, 18, 84, 32], fill=(206, 60, 60, 255), outline=(110, 20, 24, 255), width=2)            # the seal on top
    d.line([(36, 74), (56, 60)], fill=(240, 210, 160, 200), width=3)                                      # shine
    im.save(OUT + 'PitBottleReply.png')


def _footlightshell(d, cx, cy, r):
    # items round 1: a footlight firefly's lantern, the last few segments of its belly: a plump banded tip, pale
    # yellow, glowing brighter towards the end, the brown band of the next segment along its top
    w, h = r * 1.5, r
    for k in range(3):
        x0 = cx - w + k * w * 0.62
        d.ellipse([x0, cy - h + k * 2, x0 + w * 0.9, cy + h - k * 2], fill=(255, 226 - k * 16, 120 - k * 30, 255), outline=OUTLINE, width=3)
    d.ellipse([cx + w * 0.26, cy - h * 0.6, cx + w * 1.0, cy + h * 0.6], fill=(255, 248, 200, 255), outline=OUTLINE, width=3)
    d.chord([cx - w - 2, cy - h - 2, cx - w * 0.2, cy + h + 2], 90, 270, fill=(110, 72, 40, 255), outline=OUTLINE, width=3)
    d.arc([cx - w * 0.2, cy - h * 0.7, cx + w * 0.6, cy - h * 0.1], 200, 320, fill=(255, 255, 240, 255), width=3)


def footlightshell():
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    g.ellipse([18, 26, 110, 106], fill=(255, 220, 120, 50))
    im.alpha_composite(glow)
    d = ImageDraw.Draw(im)
    _footlightshell(d, 60, 66, 26)
    im.save(OUT + 'PitFootlightShell.png')


def moonshell():
    # items round 1: a moon abalone's shell, an ear-shaped flat shell with its row of holes along the edge, the inside
    # mother-of-pearl glowing white, a dark shadow over most of it leaving a bright crescent: the drowned moon's phase
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([10, 18, 118, 112], fill=(200, 210, 240, 60))
    ear = [(20, 62), (30, 34), (58, 22), (92, 26), (112, 48), (110, 80), (90, 102), (56, 108), (30, 94)]
    d.polygon(ear, fill=(230, 234, 244, 255))
    from PIL import ImageChops
    mask = Image.new('L', (S, S), 0); ImageDraw.Draw(mask).polygon(ear, fill=255)
    cut = Image.new('L', (S, S), 0); ImageDraw.Draw(cut).ellipse([44, 6, 150, 122], fill=255)
    im.paste(Image.new('RGBA', (S, S), (70, 74, 100, 255)), (0, 0), ImageChops.multiply(mask, cut))
    d = ImageDraw.Draw(im)
    for (a, b, c) in (((200, 180, 240, 255), 50, 70), ((170, 230, 220, 255), 40, 80)):
        d.arc([30, 34, 96, 100], b, c, fill=a, width=3)                                                  # pearly sheen
    d.line(ear + [ear[0]], fill=OUTLINE, width=4)
    for k in range(6):                                                                                    # the row of holes
        x, y = 34 + k * 14, 34 - int(6 * math.sin(k / 5.0 * math.pi))
        d.ellipse([x - 4, y + 2, x + 4, y + 10], fill=(40, 40, 52, 255), outline=OUTLINE)
    d.arc([22, 40, 70, 104], 120, 200, fill=(255, 255, 250, 255), width=4)                                # the bright crescent's shine
    im.save(OUT + 'PitMoonShell.png')


def nightlightshell():
    # items round 1: a nightlight oyster's rough warm orange shell, open on its hinge, the rough frilled outside
    # below and the smooth pearly lining above glowing like a little lamp left on
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([8, 8, 120, 120], fill=(255, 190, 100, 50))
    rough = [(18, 80), (24, 66), (40, 60), (62, 58), (88, 60), (106, 68), (112, 82), (98, 98), (70, 108), (40, 104)]
    d.polygon(rough, fill=(196, 112, 48, 255))
    for k in range(4): d.arc([24 + k * 4, 62 + k * 4, 106 - k * 4, 106 - k * 3], 10, 170, fill=(150, 80, 36, 255), width=3)   # its frills
    d.line(rough + [rough[0]], fill=OUTLINE, width=4)
    lid = [(18, 76), (22, 46), (40, 26), (66, 20), (92, 28), (108, 48), (110, 70), (64, 66)]
    d.polygon(lid, fill=(250, 208, 140, 255))
    d.ellipse([40, 34, 90, 64], fill=(255, 236, 190, 255))
    d.ellipse([54, 40, 76, 56], fill=(255, 250, 230, 255))                                                # the glow at its heart
    d.line(lid + [lid[0]], fill=OUTLINE, width=4)
    d.ellipse([14, 70, 26, 82], fill=(150, 80, 36, 255), outline=OUTLINE, width=2)                       # the hinge
    im.save(OUT + 'PitNightlightShell.png')


def ticktimer():
    # items round 1: a tick firefly's empty shell, two domed brass halves on a hinge like a locket, snapped half
    # open, and a faint blue blink between them
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([46, 52, 98, 84], fill=(120, 190, 255, 90))                                                 # the blink
    d.ellipse([52, 60, 76, 74], fill=(200, 236, 255, 200))
    d.pieslice([20, 64, 108, 120], 180, 360, fill=(196, 156, 66, 255), outline=OUTLINE, width=4)          # the lower half
    d.chord([20, 64, 108, 120], 0, 180, fill=(150, 112, 44, 255), outline=OUTLINE, width=4)
    for k in range(3): d.arc([28 + k * 8, 72 + k * 6, 100 - k * 8, 112 - k * 4], 0, 180, fill=(214, 178, 88, 255), width=2)
    top = [(22, 88), (30, 52), (52, 28), (82, 22), (104, 36), (98, 56), (74, 70), (44, 82)]               # the upper half, lifted
    d.polygon(top, fill=(210, 170, 76, 255))
    for k in range(3): d.line([(36 + k * 18, 76 - k * 10), (54 + k * 16, 34 - k * 4)], fill=(170, 130, 52, 255), width=2)
    d.line(top + [top[0]], fill=OUTLINE, width=4)
    d.ellipse([16, 82, 30, 96], fill=(120, 90, 40, 255), outline=OUTLINE, width=2)                       # the hinge
    d.arc([40, 30, 80, 60], 200, 280, fill=(255, 240, 180, 255), width=3)                                # shine
    for (a, b) in (((104, 16), (112, 6)), ((112, 28), (124, 24))): d.line([a, b], fill=(120, 190, 255, 255), width=3)   # the click
    im.save(OUT + 'PitTickTimer.png')


def postmastershell():
    # items round 1: the postmaster pelican's great pouch and bill, dried stiff as leather: the long flat pale bill
    # with its hooked tip, the brown pouch hanging under it in folds, scraps of stamps caught in the creases
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    pouch = [(16, 50), (110, 40), (98, 70), (74, 104), (44, 108), (24, 84)]
    d.polygon(pouch, fill=(170, 120, 72, 255))
    for k in range(3): d.arc([26 + k * 10, 50 + k * 6, 100 - k * 8, 112 - k * 2], 30, 150, fill=(130, 86, 50, 255), width=3)   # folds
    for (x, y, c) in ((44, 74, (200, 58, 50)), (66, 88, (60, 100, 160)), (82, 70, (220, 180, 60))):        # scraps of stamps
        d.polygon([(x, y), (x + 10, y - 2), (x + 12, y + 8), (x + 2, y + 10)], fill=c + (255,), outline=(250, 240, 220, 255))
    d.line(pouch + [pouch[0]], fill=OUTLINE, width=4)
    bill = [(8, 46), (106, 30), (122, 34), (118, 42), (110, 40), (14, 54)]
    d.polygon(bill, fill=(230, 206, 150, 255), outline=OUTLINE)
    d.line(bill + [bill[0]], fill=OUTLINE, width=4)
    d.line([(20, 48), (104, 36)], fill=(196, 168, 110, 255), width=2)
    im.save(OUT + 'PitPostmasterShell.png')


def postbox():
    # items round 1: the pouch stretched over an iron frame on an iron post, the long bill on top for a lid, a little
    # door cut in the front with a brass knob
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([58, 88, 70, 122], fill=(70, 74, 80, 255), outline=OUTLINE, width=3)                      # the post
    d.rectangle([44, 116, 84, 124], fill=(70, 74, 80, 255), outline=OUTLINE, width=2)
    d.ellipse([22, 30, 106, 96], fill=(170, 120, 72, 255), outline=OUTLINE, width=4)                      # the pouch on its frame
    d.arc([22, 30, 106, 96], 0, 360, fill=(70, 74, 80, 255), width=2)
    for k in range(2): d.arc([30 + k * 10, 40 + k * 8, 98 - k * 10, 94 - k * 4], 30, 150, fill=(130, 86, 50, 255), width=3)
    d.rounded_rectangle([50, 54, 76, 82], 4, fill=(140, 96, 56, 255), outline=OUTLINE, width=3)           # the little door
    d.ellipse([68, 64, 74, 70], fill=(220, 180, 70, 255))
    bill = [(14, 30), (104, 18), (120, 22), (116, 30), (106, 28), (20, 38)]                               # the bill, the lid
    d.polygon(bill, fill=(230, 206, 150, 255), outline=OUTLINE)
    d.line(bill + [bill[0]], fill=OUTLINE, width=4)
    im.save(OUT + 'PitPostBox.png')


def wishcoin():
    # items round 1: an old coin worn smooth and dull, bronze gone brown and green at the edges, stood on its edge so
    # its thickness shows, its blank face catching the light: unlike the bathhouse's bright gold token
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([22, 106, 106, 120], fill=(0, 0, 0, 60))
    d.ellipse([40, 22, 104, 112], fill=(96, 72, 44, 255), outline=OUTLINE, width=4)                       # the edge, thick
    d.ellipse([26, 20, 90, 110], fill=(170, 128, 76, 255), outline=OUTLINE, width=4)                      # the face
    d.ellipse([34, 30, 82, 100], outline=(140, 104, 60, 255), width=3)                                    # the worn rim
    for (x, y) in ((30, 46), (36, 92), (80, 34), (86, 84)): d.ellipse([x - 5, y - 4, x + 5, y + 4], fill=(110, 150, 120, 200))   # verdigris
    d.arc([36, 34, 72, 80], 150, 230, fill=(236, 204, 150, 255), width=4)                                 # where it catches the light
    im.save(OUT + 'PitWishCoin.png')


def ticketstub():
    # items round 1: the torn-off half of the claim ticket, upright and narrow, buff card, a ragged perforated edge
    # along the bottom, half a red number, and a fold where it was torn
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    pts = [(46, 14), (86, 20)]
    for k in range(9): pts.append((86 - k * 5, 92 + (5 if k % 2 else 0)))
    pts += [(40, 90)]
    d.polygon(pts, fill=(222, 200, 150, 255), outline=OUTLINE)
    d.line(pts + [pts[0]], fill=OUTLINE, width=3)
    d.line([(44, 30), (84, 36)], fill=(170, 140, 96, 255), width=2)                                       # printed rule
    for k, y in enumerate((44, 60)):
        d.rectangle([52 + k * 4, y, 76 + k * 4, y + 10], outline=(150, 40, 40, 255), width=2)            # half a number
    d.line([(42, 84), (88, 88)], fill=(190, 166, 118, 255), width=2)                                      # the fold
    d.ellipse([50, 100, 58, 108], fill=(222, 200, 150, 200))                                              # a scrap of the other half
    im.save(OUT + 'PitTicketStub.png')


def intervalice():
    # items round 1: a little round waxed-paper tub of ice cream with its lid on, the flat wooden spoon tucked into a
    # slot in the lid, a red band with gold theatre masks round it, beads of cold on the side
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(26, 58), (102, 58), (94, 108), (34, 108)], fill=(236, 232, 220, 255))
    d.line([(26, 58), (102, 58), (94, 108), (34, 108), (26, 58)], fill=OUTLINE, width=4)
    d.rectangle([31, 74, 97, 88], fill=(150, 20, 36, 255))
    for x in (46, 64, 82): d.ellipse([x - 5, 76, x + 5, 86], fill=(220, 176, 60, 255))
    d.ellipse([22, 44, 106, 70], fill=(214, 236, 220, 255), outline=OUTLINE, width=4)                     # the lid, pale green
    d.ellipse([34, 50, 94, 64], outline=(170, 200, 180, 255), width=2)
    d.polygon([(50, 54), (100, 30), (106, 38), (58, 60)], fill=(214, 186, 130, 255), outline=OUTLINE)     # the spoon in its slot
    for (x, y) in ((40, 96), (88, 94), (60, 100)): d.ellipse([x - 2, y - 3, x + 2, y + 3], fill=(250, 252, 255, 220))   # cold beads
    im.save(OUT + 'PitIntervalIce.png')


def drownedletter():
    # items round 1: a letter out of its envelope, one soft pale sheet folded in three and opened, swollen and
    # stained by the water, the handwriting run and blurred but still there, a blot where a tear fell or the sea did
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    sheet = [(28, 10), (100, 16), (104, 118), (24, 112)]
    d.polygon(sheet, fill=(226, 230, 222, 255))
    d.ellipse([60, 54, 104, 104], fill=(204, 212, 206, 255))                                              # the water stain
    d.line([(26, 46), (102, 50)], fill=(190, 196, 190, 255), width=2); d.line([(25, 80), (103, 84)], fill=(190, 196, 190, 255), width=2)   # folds
    for k in range(9):
        y = 22 + k * 10
        if y in (42, 82): continue
        d.line([(34, y), (48, y - 2), (60, y + 1), (74, y - 1), (90 - (k % 3) * 8, y + 1)], fill=(110, 120, 150, 200), width=2)   # run ink
    d.ellipse([46, 60, 60, 72], fill=(120, 130, 170, 150))                                                # a blot
    d.line(sheet + [sheet[0]], fill=OUTLINE, width=4)
    im.save(OUT + 'PitDrownedLetter.png')


# ------------------------------------------------------------------ art overhaul, items round 2 (9 Dec)

def caviar():
    # round 602: the asphalt sturgeon's black roe in a little tinned jar. Items round 2: the egg mother's gold roe no
    # longer copies it: a squat round glass pot with its wire-hinged lid thrown back, beads as big as fingertips heaped
    # over the rim, glowing warm, and in one of them something curled up
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(602)
    d.rounded_rectangle([30, 46, 98, 112], 12, fill=(210, 230, 236, 120), outline=OUTLINE, width=4)
    for k in range(70):
        x, y = rnd.randint(38, 90), rnd.randint(58, 104); r = 5
        d.ellipse([x - r, y - r, x + r, y + r], fill=(26, 24, 30, 255), outline=(0, 0, 0, 160))
        d.ellipse([x - 2, y - 3, x, y - 1], fill=(120, 120, 140, 255))
    d.rounded_rectangle([26, 30, 102, 48], 6, fill=(150, 150, 156, 255), outline=OUTLINE, width=4)
    d.line([(34, 36), (94, 36)], fill=(230, 230, 236, 200), width=2)
    im.save(OUT + 'PitCaviar.png')
    # the gold roe
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([10, 20, 118, 124], fill=(255, 200, 90, 40))                                                 # warm
    d.ellipse([18, 8, 72, 30], fill=(214, 236, 240, 140), outline=OUTLINE, width=3)                        # the lid, thrown back
    d.line([(44, 30), (40, 58)], fill=(150, 150, 156, 255), width=3); d.line([(60, 26), (86, 58)], fill=(150, 150, 156, 255), width=3)   # its wire
    d.pieslice([20, 30, 108, 122], 0, 180, fill=(214, 236, 240, 130), outline=OUTLINE, width=4)            # the round pot
    d.rectangle([22, 68, 106, 76], fill=(214, 236, 240, 130))
    d.line([(20, 72), (108, 72)], fill=OUTLINE, width=4)
    rnd = random.Random(603)
    beads = [(rnd.randint(30, 98), rnd.randint(78, 108)) for k in range(16)] + [(30 + k * 9 + rnd.randint(-2, 2), 62 - int(12 * math.sin(k / 7.0 * math.pi)) + rnd.randint(-2, 2)) for k in range(8)]
    for (x, y) in beads:
        d.ellipse([x - 8, y - 8, x + 8, y + 8], fill=(240, 178, 44, 255), outline=(150, 96, 20, 255), width=2)
        d.ellipse([x - 4, y - 5, x, y - 1], fill=(255, 244, 190, 255))
    x, y = beads[-4]; d.arc([x - 4, y - 3, x + 4, y + 5], 40, 320, fill=(150, 80, 30, 255), width=2)    # something curled up inside
    im.save(OUT + 'PitGoldRoe.png')


def rattle():
    # items round 2: a rattle boxfish's skin, a hard little pink box: squared off, its plates in hexagons, a small
    # mouth and the fin-holes at one end, the pebbles inside rattling (the lines)
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    front, top, side = [(26, 52), (84, 52), (84, 108), (26, 108)], [(26, 52), (44, 34), (102, 34), (84, 52)], [(84, 52), (102, 34), (102, 90), (84, 108)]
    for pts, col in ((front, (240, 160, 180, 255)), (top, (250, 196, 210, 255)), (side, (208, 124, 148, 255))):
        d.polygon(pts, fill=col)
    for (x0, y0, w) in ((32, 58, 14), (32, 78, 14)):                                                    # hexagonal plates on the front
        for k in range(3):
            cx, cy = x0 + k * 18 + (9 if (y0 // 20) % 2 else 0) * 0, y0 + 8
            d.polygon([(cx + w * 0.5 * math.cos(a * math.pi / 3), cy + w * 0.5 * math.sin(a * math.pi / 3)) for a in range(6)], outline=(196, 110, 136, 255))
    for k in range(3): d.line([(50 + k * 18, 38), (32 + k * 18, 50)], fill=(226, 150, 172, 255), width=2)
    for pts in (front, top, side): d.line(pts + [pts[0]], fill=OUTLINE, width=4)
    d.ellipse([18, 74, 28, 84], fill=(150, 70, 90, 255), outline=OUTLINE, width=2)                        # the little mouth
    for k in range(3):                                                                                    # the rattle
        d.arc([2 - k * 6, 30 - k * 6, 30 + k * 6, 66 + k * 6], 200, 250, fill=(240, 230, 230, 200), width=3)
        d.arc([96 + k * 6, 60 - k * 6, 124 + k * 6, 96 + k * 6], 290, 340, fill=(240, 230, 230, 200), width=3)
    im.save(OUT + 'PitRattle.png')


def wicklight():
    # items round 2: the end of a wick firehawk's stick: a short curl of charred wood the length of a thumb, black
    # and split, glowing red in its cracks, and a flame of warm light standing up from its tip, wet all round it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([46, 8, 114, 80], fill=(255, 200, 110, 50))
    stick = [(14, 104), (30, 90), (54, 80), (72, 66), (80, 54), (88, 52), (86, 64), (76, 78), (58, 92), (34, 104), (18, 112)]
    d.polygon(stick, fill=(40, 30, 28, 255))
    for (a, b) in (((30, 98), (50, 88)), ((56, 84), (70, 72)), ((40, 100), (52, 96))): d.line([a, b], fill=(220, 80, 30, 255), width=3)   # embers
    d.line(stick + [stick[0]], fill=OUTLINE, width=4)
    d.polygon([(84, 54), (72, 36), (80, 14), (88, 30), (96, 22), (98, 42), (90, 56)], fill=(255, 170, 60, 255), outline=OUTLINE)   # the flame
    d.polygon([(84, 50), (80, 38), (86, 26), (92, 40), (88, 52)], fill=(255, 240, 170, 255))
    for (x, y) in ((22, 120), (60, 108), (100, 74)): d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(160, 200, 230, 200))   # wet
    im.save(OUT + 'PitWickLight.png')


def greasepaint():
    # items round 2: a little round tin of stage greasepaint, the lid off and leaning against it, the paint in two
    # halves, tawny and black like the margay understudy's coat, with a dark rosette smeared across the tawny
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([68, 18, 120, 70], fill=(168, 150, 120, 255), outline=OUTLINE, width=4)                      # the lid
    d.ellipse([76, 26, 112, 62], outline=(120, 100, 70, 255), width=2)
    d.polygon([(84, 34), (94, 30), (104, 40), (96, 52), (84, 48)], fill=(150, 20, 36, 255))               # its label: a mask
    d.rectangle([14, 64, 98, 96], fill=(150, 130, 100, 255))                                               # the tin
    d.ellipse([14, 84, 98, 110], fill=(150, 130, 100, 255), outline=OUTLINE, width=4)
    d.line([(14, 64), (14, 98)], fill=OUTLINE, width=4); d.line([(98, 64), (98, 98)], fill=OUTLINE, width=4)
    d.ellipse([14, 50, 98, 78], fill=(150, 130, 100, 255), outline=OUTLINE, width=4)                       # the rim
    d.pieslice([20, 54, 92, 74], 90, 270, fill=(214, 156, 72, 255))                                        # tawny
    d.pieslice([20, 54, 92, 74], 270, 90, fill=(30, 26, 24, 255))                                          # black
    for (x, y) in ((34, 62), (46, 67), (38, 70)): d.arc([x - 5, y - 3, x + 5, y + 3], 0, 300, fill=(60, 40, 24, 255), width=2)   # rosettes
    d.line([(40, 58), (72, 58)], fill=(255, 240, 210, 160), width=2)
    im.save(OUT + 'PitGreasepaint.png')


def homegatebell():
    # items round 2: the ropewalk's gate bell, not the fire station's: a stub of weathered gatepost, a black iron
    # scroll bracket out of it, a small dark bronze bell worn bright at the lip, and a long pull of new pale rope,
    # laid up hard in a spiral, ending in a knot
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([8, 6, 30, 122], fill=(120, 104, 84, 255), outline=OUTLINE, width=4)                       # the gatepost
    for y in (30, 70, 100): d.line([(12, y), (26, y + 6)], fill=(96, 82, 64, 255), width=2)
    d.line([(30, 24), (80, 24)], fill=(30, 30, 34, 255), width=6)                                           # the iron bracket
    d.arc([30, 24, 60, 54], 180, 270, fill=(30, 30, 34, 255), width=5)
    d.arc([44, 30, 58, 44], 0, 300, fill=(30, 30, 34, 255), width=4)                                       # its scroll
    d.line([(76, 24), (76, 34)], fill=(30, 30, 34, 255), width=4)
    bell = [(64, 62), (68, 40), (76, 34), (84, 40), (88, 62), (94, 66), (58, 66)]
    d.polygon(bell, fill=(150, 116, 56, 255))
    d.line([(60, 64), (92, 64)], fill=(236, 200, 120, 255), width=3)                                       # worn bright at the lip
    d.line(bell + [bell[0]], fill=OUTLINE, width=4)
    for k in range(12):                                                                                    # the new rope, laid up
        y = 68 + k * 4.5
        d.line([(73, y), (79, y + 3)], fill=(232, 214, 170, 255), width=5)
    d.line([(72, 68), (72, 122)], fill=OUTLINE, width=1); d.line([(80, 68), (80, 122)], fill=OUTLINE, width=1)
    d.ellipse([68, 112, 84, 124], fill=(232, 214, 170, 255), outline=OUTLINE, width=2)                    # the knot
    im.save(OUT + 'PitHomeGateBell.png')


def homebarometer():
    # items round 2: the weather station's barometer, not a clock: a big round brass dial, wide-rimmed, on a dark
    # round wooden mount with a carved leaf at the top, the white face with words round it in arcs, its needle at
    # SET FAIR and a second brass set-hand beside it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([6, 10, 122, 126], fill=(84, 54, 34, 255), outline=OUTLINE, width=4)                        # the mount
    d.polygon([(52, 14), (64, 0), (76, 14)], fill=(84, 54, 34, 255), outline=OUTLINE)                       # carved top
    d.ellipse([16, 20, 112, 116], fill=(214, 170, 70, 255), outline=OUTLINE, width=4)                     # brass rim
    d.ellipse([26, 30, 102, 106], fill=(244, 240, 226, 255), outline=(150, 110, 40, 255), width=3)        # the face
    for k in range(5):                                                                                     # the words, as marks
        a = math.pi * (0.85 + k * 0.325)
        x0, y0 = 64 + 30 * math.cos(a), 68 + 30 * math.sin(a)
        d.line([(x0 - 6 * math.sin(a), y0 + 6 * math.cos(a)), (x0 + 6 * math.sin(a), y0 - 6 * math.cos(a))], fill=(60, 60, 70, 255), width=2)
    for k in range(21):
        a = math.pi * (0.8 + k * 0.07)
        d.line([(64 + 35 * math.cos(a), 68 + 35 * math.sin(a)), (64 + 38 * math.cos(a), 68 + 38 * math.sin(a))], fill=(60, 60, 70, 255), width=1)
    a = math.pi * 2.05                                                                                     # the needle at SET FAIR
    d.line([(64, 68), (64 + 30 * math.cos(a), 68 + 30 * math.sin(a))], fill=(30, 30, 40, 255), width=3)
    a = math.pi * 1.9
    d.line([(64, 68), (64 + 26 * math.cos(a), 68 + 26 * math.sin(a))], fill=(200, 150, 50, 255), width=3)  # the set-hand
    d.ellipse([59, 63, 69, 73], fill=(200, 150, 50, 255), outline=OUTLINE, width=2)
    d.arc([22, 26, 106, 110], 200, 250, fill=(255, 240, 190, 255), width=3)                               # shine
    im.save(OUT + 'PitHomeBarometer.png')


# ------------------------------------------------------------------ art overhaul, items round 3 (9 Dec): the gear
_gear_old = gear

def gear():
    # the bladder, tank, helmet and charm as before; items round 3: the three suits and two liners each get their own
    # outline from their descriptions, not one body in five tints (they are greys, tinted by the defs' colours)
    _gear_old()
    G = OUT + 'Gear/'
    def canvas():
        im = Image.new('RGBA', (128, 128), (0, 0, 0, 0)); return im, ImageDraw.Draw(im)
    def save(im, n):
        sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); sh.putalpha(im.split()[3].point(lambda v: int(v * 0.35)))
        out = Image.new('RGBA', im.size, (0, 0, 0, 0)); out.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2)), (2, 3)); out.alpha_composite(im)
        out.save(G + n + '.png')
    def poly(d, pts, v, o, w=3):
        d.polygon(pts, fill=_grey(v)); d.line(pts + [pts[0]], fill=_grey(o), width=w)
    # the garden suit: loose rubbered canvas, a wide collar ring, steel bands at elbows, wrists, knees and ankles,
    # stitched seams down the front
    im, d = canvas()
    for s in (-1, 1):
        poly(d, [(64 + s * 22, 22), (64 + s * 50, 58), (64 + s * 40, 66), (64 + s * 18, 40)], 196, 60)       # sleeves
        poly(d, [(64 + s * 2, 70), (64 + s * 26, 70), (64 + s * 30, 118), (64 + s * 8, 118)], 196, 60)       # legs
        for (x, y) in ((64 + s * 36, 46), (64 + s * 46, 60)): d.line([(x - 6, y - 4), (x + 6, y + 6)] if s > 0 else [(x + 6, y - 4), (x - 6, y + 6)], fill=_grey(110), width=5)
        for y in (92, 114): d.line([(64 + s * 6, y), (64 + s * 30, y)], fill=_grey(110), width=5)
    poly(d, [(40, 18), (88, 18), (94, 76), (34, 76)], 200, 60)
    d.ellipse([46, 8, 82, 28], fill=_grey(150), outline=_grey(60), width=3)                               # the collar ring
    d.ellipse([54, 12, 74, 24], fill=_grey(60))
    for k in range(6): d.line([(62, 32 + k * 7), (66, 34 + k * 7)], fill=_grey(120), width=2)            # stitching
    save(im, 'OS_PitSuitGarden')
    # the deep suit: built like a barrel, a round fat torso ringed with plasteel ribs, short thick arms and legs,
    # a round porthole on the chest
    im, d = canvas()
    for s in (-1, 1):
        d.ellipse([64 + s * 40 - 14, 36, 64 + s * 40 + 14, 70], fill=_grey(180), outline=_grey(50), width=3)  # thick arms
        d.ellipse([64 + s * 42 - 10, 62, 64 + s * 42 + 10, 80], fill=_grey(140), outline=_grey(50), width=3)
        d.rounded_rectangle([64 + s * 18 - 12, 84, 64 + s * 18 + 12, 120], 8, fill=_grey(180), outline=_grey(50), width=3)
    d.ellipse([28, 12, 100, 96], fill=_grey(190), outline=_grey(50), width=4)                            # the barrel
    for k in range(5):
        y = 26 + k * 13; hw = 34 * math.sqrt(max(0.0, 1 - ((y - 54) / 42.0) ** 2))
        d.line([(64 - hw, y), (64 + hw, y)], fill=_grey(110), width=4)
    d.ellipse([52, 40, 76, 64], fill=_grey(240), outline=_grey(50), width=4)
    save(im, 'OS_PitSuitDeep')
    # the abyss suit: dark overlapping plates, angular shoulders, a glowing round pump-heart in the chest with tubes
    # running from it down the limbs
    im, d = canvas()
    for s in (-1, 1):
        poly(d, [(64 + s * 20, 16), (64 + s * 46, 20), (64 + s * 48, 36), (64 + s * 24, 34)], 120, 30)       # shoulder plates
        poly(d, [(64 + s * 36, 34), (64 + s * 48, 36), (64 + s * 50, 76), (64 + s * 38, 76)], 140, 30)       # arms
        for k in range(3): poly(d, [(64 + s * 4, 76 + k * 15), (64 + s * 24, 76 + k * 15), (64 + s * 24, 90 + k * 15), (64 + s * 4, 90 + k * 15)], 150 - k * 10, 30, 2)
        d.line([(64 + s * 10, 46), (64 + s * 42, 60), (64 + s * 44, 72)], fill=_grey(230), width=2)
        d.line([(64 + s * 8, 56), (64 + s * 14, 120)], fill=_grey(230), width=2)
    for k in range(4): poly(d, [(38, 24 + k * 13), (90, 24 + k * 13), (88, 38 + k * 13), (40, 38 + k * 13)], 150 - k * 8, 30, 2)
    d.ellipse([50, 34, 78, 62], fill=_grey(255), outline=_grey(30), width=3)                             # the heart
    d.ellipse([58, 42, 70, 54], fill=_grey(200))
    save(im, 'OS_PitSuitAbyss')
    # the heated liner: a thin close knit undersuit, narrow, fine wires zigzagging over it, a little battery box
    im, d = canvas()
    for s in (-1, 1):
        poly(d, [(64 + s * 16, 16), (64 + s * 44, 54), (64 + s * 38, 60), (64 + s * 14, 32)], 224, 90, 2)
        poly(d, [(64 + s * 1, 64), (64 + s * 17, 64), (64 + s * 19, 120), (64 + s * 8, 120)], 224, 90, 2)
    poly(d, [(46, 12), (82, 12), (84, 68), (44, 68)], 228, 90, 2)
    d.arc([54, 4, 74, 20], 0, 180, fill=_grey(90), width=2)
    pts = [(48 + (k % 2) * 32, 20 + k * 6) for k in range(8)]
    d.line(pts, fill=_grey(110), width=2)
    for s in (-1, 1): d.line([(64 + s * 10, 70 + k * 7) for k in range(7)], fill=_grey(110), width=2)
    d.rectangle([56, 46, 72, 60], fill=_grey(70), outline=_grey(30), width=2)                           # the battery
    d.rectangle([62, 42, 66, 46], fill=_grey(70))
    save(im, 'OS_PitLinerHeated')
    # the cooled liner: thin like the other, threaded lengthways with fine shining tubes, and a little ribbed fin
    # standing up from the back of the shoulders
    im, d = canvas()
    for s in (-1, 1):
        poly(d, [(64 + s * 16, 22), (64 + s * 44, 60), (64 + s * 38, 66), (64 + s * 14, 38)], 224, 90, 2)
        poly(d, [(64 + s * 1, 70), (64 + s * 17, 70), (64 + s * 19, 122), (64 + s * 8, 122)], 224, 90, 2)
    poly(d, [(46, 18), (82, 18), (84, 74), (44, 74)], 228, 90, 2)
    poly(d, [(50, 20), (60, 2), (70, 2), (80, 20)], 170, 70, 2)                                          # the fin
    for x in (58, 64, 70): d.line([(x, 6), (x, 20)], fill=_grey(110), width=2)
    for x in (52, 60, 68, 76): d.line([(x, 22), (x - 2, 72)], fill=_grey(250), width=2)                  # the tubes
    for s in (-1, 1): d.line([(64 + s * 10, 76), (64 + s * 13, 120)], fill=_grey(250), width=2); d.line([(64 + s * 18, 30), (64 + s * 40, 60)], fill=_grey(250), width=2)
    save(im, 'OS_PitLinerCooled')


# ------------------------------------------------------------------ items round 3: the harvests are what each plant gives,
# a little heap of it, not the plant shrunk (they were crops of the plant drawing)
_plants_old = plants

def _harvest(kind):
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(sum(map(ord, kind)))
    d.ellipse([18, 100, 110, 120], fill=(0, 0, 0, 50))                                                    # a shadow under the heap
    if kind == 'BellKelp':
        # golden bell-shaped floats, a little heap of them, crisp, a stub of stalk on each
        for (x, y) in ((44, 86), (78, 88), (60, 70), (36, 62), (86, 64), (62, 48)):
            d.line([(x, y - 18), (x + 4, y - 26)], fill=(90, 110, 50, 255), width=3)
            d.polygon([(x - 14, y + 10), (x - 8, y - 12), (x, y - 18), (x + 8, y - 12), (x + 14, y + 10)], fill=(232, 182, 60, 255), outline=OUTLINE)
            d.line([(x - 14, y + 10), (x + 14, y + 10)], fill=OUTLINE, width=3)
            d.line([(x - 5, y - 8), (x - 7, y + 6)], fill=(255, 232, 150, 255), width=3)
    elif kind == 'GlassKelp':
        # clear ribbons, cool and slick, folded over one another
        for k in range(4):
            y0 = 40 + k * 16
            pts = [(16 + i * 12, y0 + 10 * math.sin(i * 0.9 + k)) for i in range(9)]
            up = [(x, y - 6) for (x, y) in pts]; dn = [(x, y + 6) for (x, y) in pts[::-1]]
            d.polygon(up + dn, fill=(170, 230, 226, 150))
            d.line(up, fill=(240, 255, 255, 230), width=2); d.line(dn, fill=(90, 160, 160, 255), width=2)
    elif kind == 'SnowAnemone':
        # the white heart: a soft round custardy mound, cold, a frost of tiny cut tentacle stubs round its top
        d.ellipse([26, 44, 102, 112], fill=(240, 244, 250, 255), outline=OUTLINE, width=4)
        d.ellipse([38, 54, 80, 82], fill=(255, 255, 255, 255))
        for k in range(14):
            a = math.pi * (1.05 + k * 0.07); x, y = 64 + 36 * math.cos(a), 78 + 32 * math.sin(a)
            d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=(200, 226, 246, 255), outline=(120, 160, 190, 255))
        for (x, y) in ((40, 30), (86, 34), (60, 24)): d.line([(x - 4, y), (x + 4, y)], fill=(210, 236, 255, 255), width=2); d.line([(x, y - 4), (x, y + 4)], fill=(210, 236, 255, 255), width=2)
    elif kind == 'SmokeFern':
        # glowing orange fern tips, curled like fiddleheads, a wisp of smoke over them
        for (x, y, r) in ((44, 84, 16), (78, 86, 14), (60, 64, 15), (88, 62, 11)):
            d.ellipse([x - r - 6, y - r - 6, x + r + 6, y + r + 6], fill=(255, 140, 50, 45))
            d.arc([x - r, y - r, x + r, y + r], 60, 400, fill=(240, 110, 30, 255), width=7)
            d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=(255, 210, 120, 255))
            d.line([(x + r, y), (x + r + 8, y + 18)], fill=(110, 70, 50, 255), width=4)
        for k in range(3): d.arc([40 + k * 8, 14 + k * 4, 80 + k * 8, 44 + k * 4], 200, 330, fill=(150, 150, 160, 160), width=3)
    elif kind == 'InkMoss':
        # a soft black cushion of moss, speckled violet, a stain spreading out from under it
        d.ellipse([16, 82, 112, 120], fill=(60, 30, 90, 120))
        for (x, y, r) in ((44, 80, 24), (76, 78, 26), (60, 62, 22), (90, 92, 16), (34, 96, 16)):
            d.ellipse([x - r, y - r, x + r, y + r], fill=(30, 26, 40, 255), outline=OUTLINE, width=2)
        for k in range(40):
            x, y = rnd.randint(22, 104), rnd.randint(44, 104)
            d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(170, 110, 230, 255))
    elif kind == 'ChoirLily':
        # pale starchy bulbs like chestnuts, papery skins, a root-tuft beneath and a pointed tip above
        for (x, y) in ((44, 84), (82, 86), (64, 62)):
            d.line([(x - 6, y + 22), (x - 10, y + 30)], fill=(180, 160, 120, 255), width=2); d.line([(x + 4, y + 22), (x + 6, y + 30)], fill=(180, 160, 120, 255), width=2)
            d.polygon([(x - 20, y + 4), (x - 12, y - 14), (x, y - 26), (x + 12, y - 14), (x + 20, y + 4), (x + 12, y + 22), (x - 12, y + 22)], fill=(236, 226, 196, 255), outline=OUTLINE)
            d.line([(x, y - 24), (x - 6, y + 18)], fill=(206, 190, 150, 255), width=2); d.line([(x, y - 24), (x + 8, y + 18)], fill=(206, 190, 150, 255), width=2)
    elif kind == 'MirrorPearlweed':
        # a little heap of small silver pearls, each with a bright spot, a few rolled off
        pts = [(rnd.randint(30, 98), rnd.randint(62, 104)) for k in range(26)] + [(rnd.randint(46, 82), rnd.randint(48, 66)) for k in range(8)] + [(22, 110), (106, 106)]
        for (x, y) in sorted(pts, key=lambda q: q[1]):
            d.ellipse([x - 7, y - 7, x + 7, y + 7], fill=(196, 204, 214, 255), outline=(90, 96, 110, 255), width=2)
            d.ellipse([x - 4, y - 5, x, y - 1], fill=(255, 255, 255, 255))
    elif kind == 'DeepLantern':
        # glowing teal bulbs, round and soft, with a stub of their black stalk, glowing on the plate
        for (x, y, r) in ((46, 82, 20), (82, 84, 18), (64, 58, 17)):
            d.ellipse([x - r - 12, y - r - 12, x + r + 12, y + r + 12], fill=(90, 230, 220, 40))
            d.ellipse([x - r, y - r, x + r, y + r], fill=(110, 230, 220, 255), outline=OUTLINE, width=3)
            d.ellipse([x - r // 2, y - r // 2, x + r // 3, y + r // 3], fill=(220, 255, 250, 255))
            d.line([(x, y - r), (x + 4, y - r - 10)], fill=(30, 30, 36, 255), width=4)
    im.save(OUT + 'Harvest/' + kind + '.png')

def plants():
    _plants_old()
    for kind in PLANTS: _harvest(kind)


def decompressionchamber():
    # round 1119: the decompression chamber on the beach, seen from above: a riveted teal iron cylinder with rounded
    # ends, iron hoops, a round window over the head, a brass wheel on the hatch at the foot and a pressure gauge on its
    # side; light from the upper left. North has the head at the top; south is it flipped; east is it turned head right.
    W, H = 166, 294
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    teal = (64, 150, 148, 255); light = (120, 200, 192, 255); dark = (36, 96, 98, 255)
    iron = (70, 76, 82, 255); ironl = (120, 128, 134, 255)
    x0, x1, y0, y1 = 26, 140, 14, 280
    d.rounded_rectangle([x0, y0, x1, y1], radius=56, fill=teal, outline=OUTLINE, width=4)                  # the body
    d.rounded_rectangle([x0 + 8, y0 + 18, x0 + 30, y1 - 18], radius=11, fill=light)                         # lit side
    d.rounded_rectangle([x1 - 26, y0 + 22, x1 - 8, y1 - 22], radius=9, fill=dark)                           # shaded side
    for y in (78, 150, 222):                                                                                 # iron hoops
        d.rectangle([x0 + 2, y - 6, x1 - 2, y + 6], fill=iron, outline=OUTLINE, width=2)
        d.line([(x0 + 6, y - 3), (x1 - 30, y - 3)], fill=ironl, width=2)
        for x in range(x0 + 12, x1 - 6, 16): d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(40, 44, 48, 255))
    for y in range(40, 262, 18):                                                                             # rivets down each side
        for x in (x0 + 7, x1 - 7):
            d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(30, 70, 72, 255))
    cx, cy = (x0 + x1) // 2, 46                                                                              # the window at the head
    d.ellipse([cx - 26, cy - 24, cx + 26, cy + 28], fill=iron, outline=OUTLINE, width=3)
    d.ellipse([cx - 18, cy - 16, cx + 18, cy + 20], fill=(150, 210, 230, 255), outline=OUTLINE, width=2)
    d.chord([cx - 18, cy - 16, cx + 18, cy + 20], 200, 300, fill=(230, 250, 255, 255))
    for a in range(0, 360, 45):
        import math
        rx, ry = cx + 22 * math.cos(math.radians(a)), cy + 2 + 22 * math.sin(math.radians(a))
        d.ellipse([rx - 2, ry - 2, rx + 2, ry + 2], fill=(40, 44, 48, 255))
    wx, wy = cx, 252                                                                                         # the hatch wheel at the foot
    brass = (204, 164, 74, 255); brassl = (246, 220, 140, 255)
    d.ellipse([wx - 22, wy - 18, wx + 22, wy + 18], fill=iron, outline=OUTLINE, width=3)
    d.ellipse([wx - 17, wy - 14, wx + 17, wy + 14], outline=brass, width=5)
    for a in (0, 60, 120):
        import math
        dx, dy = 17 * math.cos(math.radians(a)), 14 * math.sin(math.radians(a))
        d.line([(wx - dx, wy - dy), (wx + dx, wy + dy)], fill=brass, width=4)
    d.ellipse([wx - 5, wy - 5, wx + 5, wy + 5], fill=brassl, outline=OUTLINE)
    d.arc([wx - 17, wy - 14, wx + 17, wy + 14], 190, 260, fill=brassl, width=2)
    gx, gy = x1 - 18, 116                                                                                    # the pressure gauge
    d.line([(gx, gy), (x1 - 2, gy + 26)], fill=iron, width=4)
    d.ellipse([gx - 13, gy - 13, gx + 13, gy + 13], fill=brass, outline=OUTLINE, width=2)
    d.ellipse([gx - 9, gy - 9, gx + 9, gy + 9], fill=(244, 240, 226, 255))
    d.line([(gx, gy), (gx + 6, gy - 5)], fill=(180, 30, 30, 255), width=2)
    d.arc([gx - 9, gy - 9, gx + 9, gy + 9], 120, 60, fill=(60, 60, 60, 255), width=1)
    def shadowed(body):                                                                                      # a soft shadow down and right
        out = Image.new('RGBA', body.size, (0, 0, 0, 0))
        sh = Image.new('RGBA', body.size, (0, 0, 0, 0)); sh.putalpha(body.split()[3].point(lambda a: 60 if a > 0 else 0))
        out.alpha_composite(sh, (6, 8)); out.alpha_composite(body)
        return out
    shadowed(im).save(OUT + 'PitDecompressionChamber_north.png')
    shadowed(im.transpose(Image.FLIP_TOP_BOTTOM)).save(OUT + 'PitDecompressionChamber_south.png')
    east = im.rotate(-90, expand=True)
    shadowed(east.resize((east.width, east.height))).save(OUT + 'PitDecompressionChamber_east.png')


def pitfossil():
    # round 1164: a loose fossil from the fossil bed, a broken flake of buff stone with a ribbed ammonite coiled in it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    slab = [(18, 46), (40, 20), (78, 16), (106, 34), (112, 70), (96, 104), (60, 112), (26, 98), (14, 72)]
    d.polygon([(x + 4, y + 5) for x, y in slab], fill=(0, 0, 0, 70))                                         # shadow
    d.polygon(slab, fill=(196, 176, 138, 255))
    d.polygon([(18, 46), (40, 20), (78, 16), (72, 30), (40, 34)], fill=(220, 204, 170, 255))                # lit upper edge
    d.polygon([(96, 104), (60, 112), (26, 98), (40, 96), (88, 96)], fill=(164, 144, 108, 255))              # shaded lower edge
    d.line(slab + [slab[0]], fill=OUTLINE, width=4)
    d.line([(84, 22), (78, 40), (90, 50)], fill=(140, 120, 90, 255), width=2)                                # cracks
    d.line([(24, 84), (38, 80)], fill=(140, 120, 90, 255), width=2)
    cx, cy = 62, 64
    d.ellipse([cx - 32, cy - 32, cx + 32, cy + 32], fill=(150, 126, 88, 255))                               # the ammonite's hollow
    pts = []
    for k in range(260):                                                                                       # the coil
        t = k / 259.0
        a = t * 3.2 * 2 * math.pi
        r = 30 * math.exp(-0.55 * t * 3.2 * 1.0)
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a), r, a))
    for k in range(0, 259, 7):                                                                                 # ribs across the whorl
        x, y, r, a = pts[k]
        ri = r * 0.6
        d.line([(cx + ri * math.cos(a), cy + ri * math.sin(a)), (x, y)], fill=(112, 92, 62, 255), width=2)
    d.line([(x, y) for x, y, r, a in pts], fill=(90, 72, 46, 255), width=3)
    d.ellipse([cx - 4, cy - 4, cx + 4, cy + 4], fill=(90, 72, 46, 255))
    d.arc([cx - 30, cy - 30, cx + 30, cy + 30], 190, 260, fill=(232, 216, 182, 255), width=3)                # light on the rim
    d.ellipse([cx - 32, cy - 32, cx + 32, cy + 32], outline=OUTLINE, width=3)
    im.save(OUT + 'PitFossil.png')


def pitglass():
    # round 1171: pit glass from the glass forest's spires, three clear pale-cyan shards with bright edges
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    shards = [
        ([(30, 92), (44, 30), (62, 22), (58, 70), (46, 104)], (150, 214, 226)),
        ([(60, 100), (66, 46), (86, 26), (96, 60), (84, 106)], (176, 230, 238)),
        ([(18, 104), (30, 78), (52, 84), (48, 110)], (130, 196, 212)),
    ]
    for pts, col in shards:
        d.polygon([(x + 4, y + 5) for x, y in pts], fill=(0, 0, 0, 60))
    for pts, col in shards:
        d.polygon(pts, fill=col + (215,))
        d.line([pts[0], pts[1], pts[2]], fill=(240, 252, 255, 255), width=3)                                # light on the upper-left edges
        d.line(pts + [pts[0]], fill=OUTLINE, width=3)
    d.line([(70, 52), (80, 38)], fill=(255, 255, 255, 230), width=2)                                         # glints
    d.line([(48, 40), (54, 32)], fill=(255, 255, 255, 230), width=2)
    im.save(OUT + 'PitGlass.png')


def pitglasshelmet():
    # round 1172: the pit helmet with a wide faceplate of pit glass from the glass forest, in its own colours (not tinted)
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass, dark = (196, 156, 82, 255), (120, 88, 40, 255)
    d.ellipse([18, 14, 110, 106], fill=brass, outline=OUTLINE, width=4)
    d.arc([26, 22, 102, 98], 190, 260, fill=(236, 206, 140, 255), width=5)                                    # light, upper left
    d.rectangle([24, 92, 104, 112], fill=dark, outline=OUTLINE, width=3)                                      # the collar
    d.ellipse([32, 28, 96, 92], fill=(150, 214, 226, 235), outline=(232, 244, 248, 255), width=5)            # the pit-glass faceplate
    d.ellipse([32, 28, 96, 92], outline=OUTLINE, width=2)
    d.polygon([(44, 44), (58, 36), (52, 56)], fill=(245, 252, 255, 220))                                      # glint
    d.line([(74, 74), (84, 62)], fill=(240, 250, 255, 200), width=2)
    for a in range(10):                                                                                         # the bolts round the plate
        ang = a * math.pi / 5; x, y = 64 + 37 * math.cos(ang), 60 + 37 * math.sin(ang)
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(248, 232, 180, 255), outline=dark)
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); sh.putalpha(im.split()[3].point(lambda v: int(v * 0.35)))
    out = Image.new('RGBA', im.size, (0, 0, 0, 0)); out.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2)), (2, 3)); out.alpha_composite(im)
    out.save(OUT + 'Gear/OS_PitGlassHelmet.png')


def keeperfang():
    # round 1186: a lair keeper's fang, thick and hooked, ivory going brown at the root, light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    N = 30
    cen, nor = [], []
    for k in range(N + 1):
        t = k / float(N); a = math.pi * (0.95 - 0.62 * t)                       # a curve sweeping up and to the right
        cen.append((92 + 66 * math.cos(a), 112 - 84 * math.sin(a) * (0.6 + 0.4 * t)))
    for k in range(N + 1):
        x0, y0 = cen[max(k - 1, 0)]; x1, y1 = cen[min(k + 1, N)]
        l = math.hypot(x1 - x0, y1 - y0) or 1.0
        nor.append(((y1 - y0) / l, -(x1 - x0) / l))
    def side(sg, lo=0, hi=N):
        out = []
        for k in range(lo, hi + 1):
            t = k / float(N); w = 17 * (1 - t) ** 0.85 + 0.5
            out.append((cen[k][0] + sg * nor[k][0] * w, cen[k][1] + sg * nor[k][1] * w))
        return out
    shape = side(1) + side(-1)[::-1]
    d.polygon([(x + 4, y + 5) for x, y in shape], fill=(0, 0, 0, 70))                                           # shadow
    d.polygon(shape, fill=(234, 222, 190, 255))
    d.polygon(side(1, 0, 8) + side(-1, 0, 8)[::-1], fill=(168, 124, 82, 255))                                     # the root, stained
    up = side(1, 8, N - 3)
    d.polygon(up + [(x + (cx - x) * 0.45, y + (cy - y) * 0.45) for (x, y), (cx, cy) in zip(up[::-1], cen[8:N - 2][::-1])], fill=(252, 246, 226, 255))
    d.line(shape + [shape[0]], fill=OUTLINE, width=4)
    d.line([side(1, 8, 8)[0], side(-1, 8, 8)[0]], fill=OUTLINE, width=3)                                         # where the gum was
    im.save(OUT + 'PitKeeperFang.png')

def megtooth():
    # round 1187: a megalodon's tooth, a broad triangle as big as a hand, saw-edged, grey-white enamel over a dark root
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    tip, l, r = (66, 12), (16, 92), (112, 88)
    def edge(a, b, n, out):
        pts = []
        for k in range(n + 1):
            t = k / float(n)
            x = a[0] + (b[0] - a[0]) * t; y = a[1] + (b[1] - a[1]) * t
            if 0 < k < n and k % 2: x += out[0] * 2.5; y += out[1] * 2.5          # the serrations
            pts.append((x, y))
        return pts
    blade = edge(l, tip, 22, (-0.85, -0.5)) + edge(tip, r, 22, (0.85, -0.5))[1:]
    root = [r, (104, 112), (80, 104), (64, 116), (46, 104), (24, 112), l]
    shape = blade + root[1:]
    d.polygon([(x + 4, y + 5) for x, y in shape], fill=(0, 0, 0, 70))                                           # shadow
    d.polygon(shape, fill=(206, 208, 204, 255))
    d.polygon(edge(l, tip, 22, (-0.85, -0.5)) + [(56, 40), (40, 84)], fill=(236, 238, 234, 255))                # lit left face
    d.polygon([r, (66, 74), l] + root[1:-1][::-1], fill=(92, 74, 60, 255))                                      # the root
    d.line([l, (66, 74), r], fill=(60, 50, 44, 255), width=4)                                                    # the bourlette
    d.line(shape + [shape[0]], fill=OUTLINE, width=4)
    im.save(OUT + 'PitMegalodonTooth.png')

def _coil(d, cx, cy, R, turns, base, stripe, ribs, aperture=True):
    # a planispiral shell seen from the side: an outer whorl that grows from the centre, striped across
    pts = []
    for k in range(361):
        t = k / 360.0; a = -math.pi / 2 + t * turns * 2 * math.pi
        r = R * math.exp(-1.0 * (1 - t) * turns * 0.9)
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a), r, a))
    d.ellipse([cx - R + 4, cy - R + 6, cx + R + 4, cy + R + 6], fill=(0, 0, 0, 70))                        # shadow
    d.ellipse([cx - R, cy - R, cx + R, cy + R], fill=base, outline=OUTLINE, width=4)
    for k in range(0, 360, ribs):                                                                          # stripes across the whorl
        x, y, r, a = pts[k]
        ro = min(R - 3, r * math.exp(0.9))                                                                  # out to the next whorl
        d.line([(x, y), (cx + ro * math.cos(a), cy + ro * math.sin(a))], fill=stripe, width=4)
    d.line([(x, y) for x, y, r, a in pts[60:]], fill=OUTLINE, width=3)                                     # the suture

def nautilusshell():
    # round 1188: a pearl nautilus's shell, white with rust-brown flame stripes, the opening pearly on the right
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cx, cy, R = 62, 64, 50
    d.ellipse([cx - R + 4, cy - R + 6, cx + R + 4, cy + R + 6], fill=(0, 0, 0, 70))
    d.ellipse([cx - R, cy - R, cx + R, cy + R], fill=(244, 238, 226, 255))
    d.pieslice([cx - R, cy - R, cx + R, cy + R], 190, 260, fill=(255, 252, 244, 255))                    # light upper left
    for k in range(6):                                                                                     # flame stripes from the navel
        a = math.pi * (0.62 + k * 0.17)
        d.line([(cx + 10 * math.cos(a), cy + 10 * math.sin(a)), (cx + R * 0.55 * math.cos(a + 0.3), cy + R * 0.55 * math.sin(a + 0.3)),
                (cx + (R - 4) * math.cos(a + 0.2), cy + (R - 4) * math.sin(a + 0.2))], fill=(176, 84, 44, 255), width=6, joint='curve')
    d.chord([cx - R, cy - R, cx + R, cy + R], -62, 62, fill=(206, 214, 232, 255))                          # the aperture, nacre
    d.chord([cx - R + 8, cy - R + 8, cx + R - 6, cy + R - 8], -50, 50, fill=(236, 232, 248, 255))
    d.line([(cx + R * math.cos(math.radians(-62)), cy + R * math.sin(math.radians(-62))), (cx + R * math.cos(math.radians(62)), cy + R * math.sin(math.radians(62)))], fill=OUTLINE, width=3)
    d.ellipse([cx - 9, cy - 9, cx + 9, cy + 9], fill=(120, 70, 50, 255), outline=OUTLINE, width=3)          # the navel
    d.ellipse([cx - R, cy - R, cx + R, cy + R], outline=OUTLINE, width=4)
    im.save(OUT + 'PitNautilusShell.png')

def ammoniteshell():
    # round 1188: an amber ammonite's shell, coiled tight, ribbed, banded amber and brown
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cx, cy, R = 64, 64, 48
    _coil(d, cx, cy, R, 3.2, (226, 160, 70, 255), (130, 78, 36, 255), 9)
    d.ellipse([cx - R, cy - R, cx + R, cy + R], outline=OUTLINE, width=4)
    im.save(OUT + 'PitAmmoniteShell.png')

def orthoconeshell():
    # round 1188: an orthocone's shell, a long straight cone, rust with darker bands, the chambers showing at the break
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    a0, a1 = (18, 106), (114, 18)                                                                          # the open end and the point
    L = math.hypot(a1[0] - a0[0], a1[1] - a0[1]); ux, uy = (a1[0] - a0[0]) / L, (a1[1] - a0[1]) / L; nx, ny = -uy, ux
    def at(t, w): return (a0[0] + ux * L * t + nx * w, a0[1] + uy * L * t + ny * w)
    shape = [at(0, 15), at(1, 1.5), at(1, -1.5), at(0, -15)]
    d.polygon([(x + 4, y + 5) for x, y in shape], fill=(0, 0, 0, 70))
    d.polygon(shape, fill=(184, 96, 56, 255))
    d.polygon([at(0.02, 14), at(0.98, 1.5), at(0.98, 0), at(0.02, 4)], fill=(214, 136, 90, 255))           # lit side
    for k in range(1, 11):                                                                                 # bands
        t = k / 11.0; w = 15 * (1 - t) + 1.5
        d.line([at(t, w), at(t + 0.025, 0), at(t, -w)], fill=(120, 58, 34, 255), width=3)
    d.line(shape + [shape[0]], fill=OUTLINE, width=4)
    d.ellipse([a0[0] - 12, a0[1] - 12, a0[0] + 12, a0[1] + 12], fill=(232, 220, 206, 255), outline=OUTLINE, width=3)   # the opening
    d.ellipse([a0[0] - 6, a0[1] - 6, a0[0] + 6, a0[1] + 6], fill=(70, 40, 30, 255))
    im.save(OUT + 'PitOrthoconeShell.png')

def pitflare():
    # round 1189: a diver's flare, a red paper tube with a black striker cap, a strip of white label round it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    a0, a1 = (24, 100), (98, 30)
    L = math.hypot(a1[0] - a0[0], a1[1] - a0[1]); ux, uy = (a1[0] - a0[0]) / L, (a1[1] - a0[1]) / L; nx, ny = -uy, ux
    def at(t, w): return (a0[0] + ux * L * t + nx * w, a0[1] + uy * L * t + ny * w)
    def band(t0, t1, w, fill):
        q = [at(t0, w), at(t1, w), at(t1, -w), at(t0, -w)]
        d.polygon(q, fill=fill, outline=OUTLINE, width=3)
    shp = [at(0, 11), at(1.08, 11), at(1.08, -11), at(0, -11)]
    d.polygon([(x + 4, y + 5) for x, y in shp], fill=(0, 0, 0, 70))
    band(0.0, 0.78, 11, (204, 40, 34, 255))                                                               # the tube
    d.polygon([at(0.02, 9), at(0.76, 9), at(0.76, 4), at(0.02, 4)], fill=(236, 92, 76, 255))              # lit side
    band(0.36, 0.52, 11, (240, 236, 220, 255))                                                            # the label
    d.line([at(0.40, 6), at(0.48, 6)], fill=(60, 60, 60, 255), width=2); d.line([at(0.40, 0), at(0.48, 0)], fill=(60, 60, 60, 255), width=2)
    band(0.78, 1.0, 12, (40, 40, 44, 255))                                                                # the striker cap
    d.polygon([at(0.8, 10), at(0.98, 10), at(0.98, 6), at(0.8, 6)], fill=(90, 90, 96, 255))
    d.ellipse([at(0, 0)[0] - 10, at(0, 0)[1] - 10, at(0, 0)[0] + 10, at(0, 0)[1] + 10], fill=(150, 30, 26, 255), outline=OUTLINE, width=3)   # the end
    im.save(OUT + 'PitFlare.png')

def newthide():
    # round 1191: a lava newt's hide, folded in a square, black, cracked all over with orange that still glows
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(1191)
    hide = [(20, 40), (46, 26), (84, 22), (108, 36), (112, 70), (100, 102), (62, 110), (28, 100), (14, 70)]
    d.polygon([(x + 4, y + 5) for x, y in hide], fill=(0, 0, 0, 70))
    d.polygon(hide, fill=(40, 34, 36, 255))
    d.polygon([(20, 40), (46, 26), (84, 22), (78, 34), (44, 40), (26, 54)], fill=(70, 60, 62, 255))           # lit upper edge
    d.line([(30, 60), (98, 52)], fill=(22, 18, 20, 255), width=3)                                             # the fold
    cr = Image.new('RGBA', (S, S), (0, 0, 0, 0)); cd = ImageDraw.Draw(cr)
    for k in range(16):                                                                                       # glowing cracks
        x, y = rnd.randint(26, 100), rnd.randint(32, 98)
        pts = [(x, y)]
        for j in range(3):
            x += rnd.randint(-9, 9); y += rnd.randint(-7, 7); pts.append((x, y))
        cd.line(pts, fill=(200, 70, 20, 255), width=4)
        cd.line(pts, fill=(255, 170, 60, 255), width=2)
    mask = Image.new('L', (S, S), 0); ImageDraw.Draw(mask).polygon(hide, fill=255)                            # kept inside the hide
    im.paste(cr, (0, 0), Image.composite(cr.split()[3], Image.new('L', (S, S), 0), mask))
    d = ImageDraw.Draw(im)
    d.line(hide + [hide[0]], fill=OUTLINE, width=4)
    im.save(OUT + 'PitNewtHide.png')

def _sharktooth(d, cx, cy, h, lean=0.0, down=False):
    # a reef shark's tooth: a narrow white triangle on a little root; the base at cy, the point up (or down)
    w = h * 0.42; sg = 1 if down else -1
    tip = (cx + lean * h, cy + sg * h)
    body = [(cx - w, cy), (cx - w * 0.55 + lean * h * 0.4, cy + sg * h * 0.55), tip, (cx + w * 0.15 + lean * h * 0.5, cy + sg * h * 0.5), (cx + w, cy)]   # curved, hooked back
    d.polygon(body, fill=(244, 240, 228, 255), outline=OUTLINE, width=3)
    d.polygon([(cx - w * 0.7, cy + sg * 2), body[1], (tip[0] - 1, tip[1] - sg * 5), (cx - w * 0.15, cy + sg * 2)], fill=(255, 255, 250, 255))
    for k in range(1, 5):                                                                    # the saw edge
        t = k / 5.0; x = body[2][0] + (body[3][0] - body[2][0]) * t; y = body[2][1] + (body[3][1] - body[2][1]) * t
        d.point((x + 2, y), fill=OUTLINE)
    r0, r1 = sorted((cy, cy - sg * h * 0.22))
    d.rectangle([cx - w * 0.8, r0, cx + w * 0.8, r1], fill=(150, 120, 90, 255), outline=OUTLINE, width=3)

def prowlertooth():
    # round 1192: three of a reef prowler's teeth, loose
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for cx, cy, h, l in ((38, 90, 44, 0.35), (88, 80, 52, 0.4), (62, 114, 32, 0.3)):
        d.ellipse([cx - 16, cy + 6, cx + 20, cy + 16], fill=(0, 0, 0, 60))
        _sharktooth(d, cx, cy, h, l)
    im.save(OUT + 'PitProwlerTooth.png')

def toothnecklace():
    # round 1192: the prowler's teeth strung on a dark cord, hanging in a curve
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    pts = [(14 + k * 5, 26 + 66 * math.sin(math.pi * k / 20.0)) for k in range(21)]
    d.line(pts, fill=(70, 50, 36, 255), width=4, joint='curve')
    d.line([(14, 26), (8, 10)], fill=(70, 50, 36, 255), width=4); d.line([(114, 26), (120, 10)], fill=(70, 50, 36, 255), width=4)
    for k in (4, 7, 10, 13, 16):
        x, y = pts[k]
        _sharktooth(d, x, y + 6, 30 if k == 10 else 24, 0.0, True)                                                # hanging point down
        d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=(170, 130, 90, 255), outline=OUTLINE, width=2)               # the knot
    im.save(OUT + 'PitToothNecklace.png')

def diverlamp():
    # round 1193: a diver's lamp, a squat brass lantern with a round glass front lit warm, a cage over it, a handle
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([30, 104, 104, 120], fill=(0, 0, 0, 70))                                                        # shadow
    d.arc([42, 8, 86, 48], 180, 360, fill=OUTLINE, width=8); d.arc([42, 8, 86, 48], 180, 360, fill=(190, 150, 70, 255), width=4)   # handle
    d.rounded_rectangle([30, 26, 98, 40], 5, fill=(170, 128, 56, 255), outline=OUTLINE, width=3)              # the cap
    d.rounded_rectangle([34, 38, 94, 108], 8, fill=(196, 152, 66, 255), outline=OUTLINE, width=4)            # the brass body
    d.rectangle([38, 42, 50, 104], fill=(228, 190, 104, 255))                                                # lit side
    d.ellipse([44, 50, 84, 90], fill=(255, 236, 170, 255), outline=OUTLINE, width=4)                         # the glass, lit
    d.ellipse([54, 60, 74, 80], fill=(255, 252, 230, 255))
    for x in (56, 64, 72):                                                                                    # the cage
        d.line([(x, 48), (x, 92)], fill=(90, 70, 40, 255), width=2)
    d.line([(44, 70), (84, 70)], fill=(90, 70, 40, 255), width=2)
    d.rounded_rectangle([28, 100, 100, 112], 4, fill=(150, 110, 48, 255), outline=OUTLINE, width=3)           # the foot
    im.save(OUT + 'PitDiverLamp.png')

def baitline():
    # round 1194 (redrawn 1195): a bait line, a coil of pale line, a lead weight, and a big steel J-hook through a lump of red meat
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([10, 100, 118, 122], fill=(0, 0, 0, 60))
    for r in (22, 17, 12):                                                                                    # the coiled line
        d.ellipse([30 - r, 84 - r * 0.6, 30 + r, 84 + r * 0.6], outline=OUTLINE, width=4)
        d.ellipse([30 - r, 84 - r * 0.6, 30 + r, 84 + r * 0.6], outline=(226, 220, 200, 255), width=2)
    d.line([(50, 80), (66, 30), (74, 22)], fill=OUTLINE, width=4); d.line([(50, 80), (66, 30), (74, 22)], fill=(226, 220, 200, 255), width=2)
    d.ellipse([68, 12, 84, 28], fill=(120, 124, 132, 255), outline=OUTLINE, width=3)                         # the lead weight
    d.ellipse([71, 15, 77, 20], fill=(170, 176, 184, 255))
    hook = [(82, 26), (90, 34), (92, 84)]                                                                     # the shank
    d.line(hook, fill=OUTLINE, width=7); d.line(hook, fill=(200, 206, 214, 255), width=3)
    d.arc([68, 70, 94, 104], 0, 180, fill=OUTLINE, width=7); d.arc([68, 70, 94, 104], 0, 180, fill=(200, 206, 214, 255), width=3)   # the bend
    d.line([(68, 88), (68, 76), (74, 82)], fill=OUTLINE, width=5); d.line([(68, 88), (68, 76)], fill=(200, 206, 214, 255), width=2)   # point and barb
    meat = [(76, 46), (96, 40), (110, 52), (108, 74), (92, 80), (78, 68)]
    d.polygon(meat, fill=(196, 64, 70, 255), outline=OUTLINE, width=3)                                       # the meat, threaded on the shank
    d.polygon([(80, 50), (95, 44), (104, 52), (90, 56)], fill=(232, 120, 120, 255))
    d.line([(84, 64), (102, 62)], fill=(244, 230, 220, 255), width=3)                                        # fat
    d.line([(91, 40), (92, 80)], fill=OUTLINE, width=2)                                                       # the shank through it
    im.save(OUT + 'PitBaitLine.png')

def geyser():
    # round 1204: the geyser landmark's vent, a squat cone of sinter terraces round a dark mouth, bubbles going up
    import os, math
    folder = OUT + 'Features/Geyser/'
    os.makedirs(folder, exist_ok=True)
    for v in range(3):
        rnd = random.Random(sum(map(ord, 'Geyser')) * 7 + v * 131)
        S = 200
        im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
        cx = 100 + rnd.randint(-4, 4)
        base, top = 186, 112 + rnd.randint(-8, 8)
        tones = [(150, 96, 62), (184, 124, 78), (210, 164, 108), (230, 204, 156)]
        rings = 4
        for k in range(rings):            # terraces seen from above and in front: nested mounds, dark at the foot, pale at the lip
            f = k / float(rings - 1)
            w = 90 - k * 19 + rnd.randint(-3, 3)
            h = 44 - k * 8
            y = base - 22 - (base - 22 - top - 8) * f
            pts = []
            for j in range(40):
                a = 2 * math.pi * j / 40.0
                r = 1.0 + 0.05 * math.sin(a * (5 + v) + k * 2)
                pts.append((cx + math.cos(a) * w * r, y + math.sin(a) * h * r * 0.5 + (math.sin(a) > 0) * math.sin(a) * h * 0.25))
            d.polygon(pts, fill=tones[k] + (255,), outline=OUTLINE)
            d.line(pts + [pts[0]], fill=OUTLINE, width=3)
            for j in range(2 + k):        # little scalloped lips along the front edge of each terrace
                a = rnd.uniform(0.35, math.pi - 0.35)
                x = cx + math.cos(a) * w * 0.85; yy = y + math.sin(a) * h * 0.62
                d.arc([x - 8, yy - 10, x + 8, yy], 20, 160, fill=tuple(int(c * 0.78) for c in tones[k]) + (255,), width=3)
        mw = 26
        d.ellipse([cx - mw, top - 14, cx + mw, top + 10], fill=(232, 208, 160, 255), outline=OUTLINE, width=4)
        d.ellipse([cx - mw + 8, top - 9, cx + mw - 8, top + 5], fill=(28, 52, 70, 255), outline=OUTLINE, width=3)
        d.ellipse([cx - mw + 14, top - 6, cx + 2, top], fill=(70, 120, 150, 255))
        for j in range(4 + v):             # bubbles going up out of the mouth
            r = rnd.randint(4, 9)
            x = cx + rnd.randint(-16, 16); y = top - 20 - j * 17 - rnd.randint(0, 6)
            d.ellipse([x - r, y - r, x + r, y + r], fill=(196, 232, 244, 255), outline=OUTLINE, width=2)
            d.ellipse([x - r * 0.5, y - r * 0.6, x - r * 0.1, y - r * 0.2], fill=(255, 255, 255, 255))
        im.resize((128, 128), Image.LANCZOS).save(folder + 'Geyser' + chr(ord('A') + v) + '.png')

def tether():
    # round 1207: the tether winch on the beach, a wooden frame with a drum of tarred line and a crank, the line going off
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wood, woodd, woodl = (150, 104, 62), (108, 72, 40), (190, 142, 92)
    iron, ironl = (90, 96, 104), (150, 158, 166)
    rope, roped = (70, 56, 40), (40, 32, 24)
    # the line paid out to the lower left, over the sand
    d.line([(96, 150), (60, 196), (28, 238)], fill=OUTLINE, width=13)
    d.line([(96, 150), (60, 196), (28, 238)], fill=rope + (255,), width=7)
    # base beams
    d.rectangle([40, 196, 216, 216], fill=woodd + (255,), outline=OUTLINE, width=4)
    # two A-frame sides
    for x in (60, 196):
        d.polygon([(x - 26, 204), (x - 6, 86), (x + 6, 86), (x + 26, 204), (x + 12, 204), (x, 120), (x - 12, 204)], fill=wood + (255,), outline=OUTLINE)
        d.line([(x - 22, 200), (x - 4, 92)], fill=woodl + (255,), width=3)
    # the drum, wound with line
    d.rounded_rectangle([64, 92, 192, 148], radius=14, fill=rope + (255,), outline=OUTLINE, width=4)
    for k in range(9):
        xx = 74 + k * 14
        d.line([(xx, 96), (xx + 8, 144)], fill=roped + (255,), width=3)
    d.line([(72, 100), (184, 100)], fill=(120, 100, 76, 255), width=3)
    # drum flanges
    for x in (64, 192):
        d.ellipse([x - 12, 82, x + 12, 158], fill=iron + (255,), outline=OUTLINE, width=4)
        d.ellipse([x - 5, 114, x + 5, 126], fill=ironl + (255,), outline=OUTLINE, width=2)
    # crank on the right
    d.line([(204, 120), (232, 120), (232, 82)], fill=OUTLINE, width=12)
    d.line([(204, 120), (232, 120), (232, 82)], fill=ironl + (255,), width=6)
    d.rounded_rectangle([224, 60, 240, 88], radius=6, fill=woodl + (255,), outline=OUTLINE, width=3)
    # a brass clip on the end of the line
    d.ellipse([16, 226, 40, 250], fill=(214, 172, 70, 255), outline=OUTLINE, width=4)
    d.ellipse([23, 233, 33, 243], fill=(0, 0, 0, 0))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitTether.png')

def ropeladder():
    # round 1208: a rope ladder rolled for the pack, the hook on top and a few rungs hanging loose below
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rope, roped = (150, 118, 72), (104, 80, 46)
    wood, woodl = (172, 120, 70), (206, 160, 104)
    iron, ironl = (88, 94, 102), (150, 158, 166)
    for k in range(3):                            # loose rungs hanging below the roll
        y = 172 + k * 26
        for x in (90, 166):
            d.line([(x, y - 26), (x, y)], fill=OUTLINE, width=10); d.line([(x, y - 26), (x, y)], fill=rope + (255,), width=5)
        d.rounded_rectangle([80, y - 6, 176, y + 6], radius=4, fill=wood + (255,), outline=OUTLINE, width=3)
    d.rounded_rectangle([60, 96, 196, 150], radius=24, fill=rope + (255,), outline=OUTLINE, width=4)
    for k in range(8):
        x = 74 + k * 15
        d.line([(x, 100), (x + 6, 146)], fill=roped + (255,), width=3)
    for x in (76, 108, 140, 172):                 # rung ends showing in the roll
        d.rounded_rectangle([x, 112, x + 14, 134], radius=3, fill=woodl + (255,), outline=OUTLINE, width=2)
    d.line([(70, 104), (186, 104)], fill=(190, 158, 110, 255), width=3)
    d.arc([104, 24, 160, 80], 180, 450, fill=OUTLINE, width=14)     # the iron hook on top
    d.arc([104, 24, 160, 80], 180, 450, fill=iron + (255,), width=8)
    d.line([(132, 80), (132, 98)], fill=OUTLINE, width=14); d.line([(132, 80), (132, 98)], fill=iron + (255,), width=8)
    d.arc([110, 30, 154, 74], 200, 260, fill=ironl + (255,), width=3)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitRopeLadder.png')

def buddy():
    # round 1209: the share-air button, two diving helmets face to face with one hose looped between them, bubbles
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    brass, brassd, brassl = (204, 156, 64), (150, 108, 40), (244, 210, 120)
    glass = (70, 130, 160)
    d.arc([70, 120, 186, 236], 0, 180, fill=OUTLINE, width=16)           # the shared hose
    d.arc([70, 120, 186, 236], 0, 180, fill=(70, 74, 80, 255), width=9)
    for cx, face in ((72, 1), (184, -1)):
        d.ellipse([cx - 50, 70, cx + 50, 170], fill=brass + (255,), outline=OUTLINE, width=5)
        d.rectangle([cx - 40, 156, cx + 40, 186], fill=brassd + (255,), outline=OUTLINE, width=4)
        px = cx + face * 18
        d.ellipse([px - 24, 96, px + 24, 144], fill=glass + (255,), outline=OUTLINE, width=4)
        d.ellipse([px - 14, 102, px - 2, 114], fill=(200, 230, 240, 255))
        d.ellipse([cx - 40, 78, cx - 16, 96], fill=brassl + (255,))
        for bx in (cx - 30, cx + 30):
            d.ellipse([bx - 5, 160, bx + 5, 170], fill=brassl + (255,), outline=OUTLINE, width=2)
    for k, (x, y, r) in enumerate(((128, 60, 10), (118, 34, 7), (136, 14, 5))):
        d.ellipse([x - r, y - r, x + r, y + r], fill=(196, 232, 244, 255), outline=OUTLINE, width=3)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitBuddy.png')

def weightedboots():
    # round 1211: a pair of heavy diver's boots, dark leather, thick lead soles, brass toecaps and laces
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    leather, leatherl = (92, 62, 44), (128, 90, 62)
    lead, leadl = (84, 88, 96), (128, 134, 142)
    brass, brassl = (204, 156, 64), (244, 210, 120)
    for ox, oy in ((40, 30), (108, 58)):         # the back boot, then the front one over it
        d.rounded_rectangle([ox + 10, oy + 20, ox + 70, oy + 130], radius=10, fill=leather + (255,), outline=OUTLINE, width=4)
        d.rounded_rectangle([ox + 10, oy + 104, ox + 120, oy + 150], radius=18, fill=leather + (255,), outline=OUTLINE, width=4)
        d.rectangle([ox + 14, oy + 108, ox + 68, oy + 132], fill=leather + (255,))
        d.rounded_rectangle([ox + 4, oy + 146, ox + 128, oy + 170], radius=6, fill=lead + (255,), outline=OUTLINE, width=4)
        d.line([(ox + 12, oy + 152), (ox + 120, oy + 152)], fill=leadl + (255,), width=3)
        d.pieslice([ox + 84, oy + 104, ox + 132, oy + 152], 270, 450, fill=brass + (255,), outline=OUTLINE, width=4)
        d.arc([ox + 92, oy + 110, ox + 122, oy + 140], 280, 340, fill=brassl + (255,), width=3)
        d.rectangle([ox + 8, oy + 12, ox + 72, oy + 28], fill=brass + (255,), outline=OUTLINE, width=3)
        for k in range(4):
            y = oy + 40 + k * 18
            d.line([(ox + 30, y), (ox + 54, y + 8)], fill=(230, 220, 196, 255), width=3)
            d.line([(ox + 54, y), (ox + 30, y + 8)], fill=(230, 220, 196, 255), width=3)
        d.line([(ox + 18, oy + 32), (ox + 18, oy + 118)], fill=leatherl + (255,), width=4)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitWeightedBoots.png')

def heatedstone():
    # round 1212: a smooth dark stone, glowing cracks, half wrapped in a rag tied with string
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([46, 70, 214, 196], fill=(72, 68, 70, 255), outline=OUTLINE, width=5)
    d.ellipse([70, 84, 130, 112], fill=(108, 104, 106, 255))
    for pts in (((96, 140), (122, 130), (140, 148), (170, 136)), ((120, 170), (138, 156), (160, 166)), ((150, 104), (164, 118), (186, 112))):
        d.line(list(pts), fill=(120, 40, 20, 255), width=9)
        d.line(list(pts), fill=(255, 150, 50, 255), width=4)
    import math
    rag = []                                       # a rag wrapped round the lower half, tied at the front
    for k in range(25):
        a = math.pi * (0.08 + 0.84 * k / 24.0)
        rag.append((130 + math.cos(a) * 92, 136 + math.sin(a) * 68))
    for k in range(25):
        a = math.pi * (0.92 - 0.84 * k / 24.0)
        rag.append((130 + math.cos(a) * 86, 132 + math.sin(a) * 34))
    d.polygon(rag, fill=(208, 196, 168, 255), outline=OUTLINE)
    d.line(rag + [rag[0]], fill=OUTLINE, width=4)
    for k in range(4):
        x = 70 + k * 36
        d.line([(x, 188), (x + 10, 200)], fill=(176, 162, 132, 255), width=3)
    d.polygon([(130, 196), (112, 226), (124, 228), (130, 206), (136, 228), (148, 226)], fill=(150, 110, 70, 255), outline=OUTLINE)
    for k in range(3):                             # wavy steam
        x0 = 100 + k * 30
        pts = [(x0 + 7 * math.sin(t / 6.0), 64 - t) for t in range(0, 44, 2)]
        d.line(pts, fill=(240, 236, 226, 255), width=4)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitHeatedStone.png')

def _divebowl(name, soup, soupd, bits, bitglow, steam=True):
    # round 1220: a deep wooden bowl of soup for a dive meal
    import math
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wood, woodd, woodl = (150, 100, 58), (108, 70, 38), (190, 140, 88)
    d.pieslice([36, 66, 220, 230], 0, 180, fill=wood + (255,), outline=OUTLINE, width=5)
    d.rectangle([92, 212, 164, 228], fill=woodd + (255,), outline=OUTLINE, width=4)
    d.ellipse([36, 116, 220, 180], fill=woodd + (255,), outline=OUTLINE, width=5)
    d.ellipse([48, 122, 208, 172], fill=soup + (255,))
    d.ellipse([60, 128, 140, 150], fill=soupd + (255,))
    rnd = random.Random(sum(map(ord, name)))
    for k in range(9):
        a = rnd.uniform(0, 6.28); r = rnd.uniform(0, 0.8)
        x = 128 + math.cos(a) * 66 * r; y = 147 + math.sin(a) * 18 * r
        s = rnd.randint(4, 7)
        d.ellipse([x - s, y - s * 0.7, x + s, y + s * 0.7], fill=(bitglow if k % 3 == 0 else bits) + (255,), outline=OUTLINE, width=2)
    d.arc([50, 80, 206, 216], 135, 165, fill=woodl + (255,), width=5)
    for k in range(3 if steam else 0):
        x0 = 100 + k * 28
        pts = [(x0 + 7 * math.sin(t / 6.0), 108 - t) for t in range(0, 50, 2)]
        d.line(pts, fill=(240, 240, 236, 255), width=4)
    im.resize((128, 128), Image.LANCZOS).save(OUT + name + '.png')

def divemeals():
    _divebowl('PitAntifreezeStew', (214, 232, 240), (236, 248, 252), (240, 240, 232), (120, 200, 240), False)
    _divebowl('PitVentBroth', (52, 40, 34), (78, 62, 52), (120, 90, 60), (255, 150, 50))
    _divebowl('PitAmbushStew', (70, 58, 74), (96, 82, 100), (170, 160, 150), (230, 200, 120))      # round 1241: the hiders' stew, a statue-grey and an eye-gold

def stuffedcoelacanth():
    # round 1223: the coelacanth, stuffed and varnished, on a dark wooden board with a brass plate, for the pit bar's wall
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([14, 62, 242, 206], radius=22, fill=(92, 58, 34, 255), outline=OUTLINE, width=6)
    d.rounded_rectangle([28, 76, 228, 192], radius=14, outline=(122, 82, 50, 255), width=4)
    d.line([(34, 72), (222, 72)], fill=(130, 90, 56, 255), width=3)
    fish = Image.open(OUT.replace('Cesspit/', '') + 'FishAnimal/Fish_Pit_Coelacanth_east.png').convert('RGBA')
    bb = fish.getbbox()
    if bb: fish = fish.crop(bb)
    w = 200; h = int(fish.height * w / fish.width)
    if h > 110: h = 110; w = int(fish.width * h / fish.height)
    fish = fish.resize((w, h), Image.LANCZOS)
    im.alpha_composite(fish, (128 - w // 2, 128 - h // 2 - 6))
    d.rounded_rectangle([96, 182, 160, 200], radius=4, fill=(214, 172, 70, 255), outline=OUTLINE, width=3)
    d.line([(106, 191), (150, 191)], fill=(150, 112, 40, 255), width=2)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitStuffedCoelacanth.png')

PRISM = [(250, 110, 120), (255, 180, 80), (250, 230, 110), (120, 220, 140), (110, 190, 250), (170, 130, 240)]

def prismsand():
    # round 1224: a little heap of sand glittering every colour
    import math
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.pieslice([24, 110, 232, 250], 180, 360, fill=(226, 220, 232, 255), outline=OUTLINE, width=5)
    d.line([(28, 180), (228, 180)], fill=OUTLINE, width=5)
    rnd = random.Random(1224)
    for k in range(70):
        a = rnd.uniform(math.pi, 2 * math.pi); r = math.sqrt(rnd.uniform(0, 0.85))
        x = 128 + math.cos(a) * 98 * r; y = 180 + math.sin(a) * 66 * r
        if y > 174: continue
        c = rnd.choice(PRISM); s = rnd.randint(3, 5)
        d.polygon([(x, y - s), (x + s, y), (x, y + s), (x - s, y)], fill=c + (255,))
    for x, y in ((92, 142), (146, 126), (178, 156)):
        d.line([(x - 9, y), (x + 9, y)], fill=(255, 255, 255, 255), width=3)
        d.line([(x, y - 9), (x, y + 9)], fill=(255, 255, 255, 255), width=3)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitPrismSand.png')

def prismwindow():
    # round 1224: a steel-framed pane of leaded prism glass, every colour
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([22, 22, 234, 234], fill=(90, 96, 104, 255), outline=OUTLINE, width=6)
    rnd = random.Random(4221)
    cells = [(x, y) for x in range(4) for y in range(4)]
    for i, (x, y) in enumerate(cells):
        x0, y0 = 40 + x * 44, 40 + y * 44
        c = PRISM[(x + y * 2 + rnd.randint(0, 1)) % len(PRISM)]
        d.rectangle([x0, y0, x0 + 44, y0 + 44], fill=c + (255,), outline=(52, 56, 62, 255), width=4)
        d.line([(x0 + 8, y0 + 10), (x0 + 18, y0 + 6)], fill=(255, 255, 255, 255), width=3)
    d.rectangle([40, 40, 216, 216], outline=OUTLINE, width=4)
    d.line([(128, 40), (128, 216)], fill=(70, 74, 80, 255), width=6)
    d.line([(40, 128), (216, 128)], fill=(70, 74, 80, 255), width=6)
    d.line([(28, 30), (228, 30)], fill=(140, 148, 156, 255), width=3)
    im.save(OUT + 'PitPrismWindow.png')

def _sunglassblade(d, x0, y0, ang, ln, w, col, coll):
    import math
    ca, sa = math.cos(ang), math.sin(ang)
    tip = (x0 + ca * ln, y0 - sa * ln)
    nx, ny = sa * w, ca * w
    pts = [(x0 - nx, y0 - ny), (x0 + ca * ln * 0.6 - nx * 0.8, y0 - sa * ln * 0.6 - ny * 0.8), tip,
           (x0 + ca * ln * 0.6 + nx * 0.8, y0 - sa * ln * 0.6 + ny * 0.8), (x0 + nx, y0 + ny)]
    d.polygon(pts, fill=col + (255,), outline=OUTLINE)
    d.line([(x0, y0), (x0 + ca * ln * 0.7, y0 - sa * ln * 0.7)], fill=coll + (255,), width=3)

def sunglass():
    # round 1225: sunglass weed (three looks, its harvest) and the beach planter
    import os, math
    folder = OUT + 'Plants/SunglassWeed/'
    os.makedirs(folder, exist_ok=True)
    tones = [((214, 150, 40), (252, 214, 120)), ((196, 120, 34), (244, 190, 100)), ((230, 176, 60), (255, 232, 150))]
    for v in range(3):
        rnd = random.Random(1225 + v * 31)
        im = Image.new('RGBA', (256, 256), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
        for k in range(rnd.randint(9, 12)):
            x0 = rnd.randint(86, 170); ang = math.radians(rnd.uniform(50, 130))
            col, coll = tones[rnd.randint(0, 2)]
            _sunglassblade(d, x0, 236, ang, rnd.randint(80, 150), rnd.randint(9, 13), col, coll)
        for k in range(3):
            x, y = rnd.randint(90, 170), rnd.randint(110, 190)
            d.line([(x - 6, y), (x + 6, y)], fill=(255, 255, 240, 255), width=2); d.line([(x, y - 6), (x, y + 6)], fill=(255, 255, 240, 255), width=2)
        im.save(folder + 'SunglassWeed' + chr(ord('A') + v) + '.png')
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([18, 100, 110, 120], fill=(0, 0, 0, 50))
    rnd = random.Random(5)
    for k in range(7):
        col, coll = tones[k % 3]
        _sunglassblade(d, 30 + k * 3, 96 - k * 2, math.radians(rnd.uniform(15, 35)), 78, 7, col, coll)
    d.line([(52, 70), (60, 102)], fill=OUTLINE, width=7); d.line([(52, 70), (60, 102)], fill=(120, 150, 90, 255), width=3)
    os.makedirs(OUT + 'Harvest/', exist_ok=True)
    im.save(OUT + 'Harvest/SunglassWeed.png')
    # the planter: a long wooden trough of wet crystal sand, seen from above and in front
    W, H = 256, 128
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([8, 22, 248, 118], radius=10, fill=(140, 96, 56, 255), outline=OUTLINE, width=5)
    d.rectangle([22, 34, 234, 92], fill=(196, 226, 230, 255), outline=OUTLINE, width=4)
    rnd = random.Random(77)
    for k in range(40):
        x, y = rnd.randint(28, 228), rnd.randint(40, 86)
        d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(150, 200, 210, 255))
    for x in (60, 128, 196):
        d.line([(x, 96), (x, 116)], fill=(108, 70, 38, 255), width=4)
    d.line([(14, 28), (242, 28)], fill=(186, 138, 88, 255), width=3)
    im.save(OUT + 'PitBeachPlanter.png')

def crystalcase():
    # round 1226: a small case of thick glass full of the pit's clear water, on a steel stand
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([44, 200, 212, 236], fill=(92, 98, 106, 255), outline=OUTLINE, width=5)
    d.rectangle([56, 236, 74, 248], fill=(70, 74, 80, 255), outline=OUTLINE, width=3)
    d.rectangle([182, 236, 200, 248], fill=(70, 74, 80, 255), outline=OUTLINE, width=3)
    d.rectangle([40, 40, 216, 204], fill=(176, 226, 236, 150), outline=OUTLINE, width=6)
    d.rectangle([48, 72, 208, 198], fill=(150, 214, 230, 190))
    d.line([(48, 72), (208, 72)], fill=(236, 252, 255, 255), width=4)
    rnd = random.Random(1226)
    for k in range(9):
        x = rnd.randint(60, 196); y = rnd.randint(86, 188); r = rnd.randint(3, 7)
        d.ellipse([x - r, y - r, x + r, y + r], outline=(240, 252, 255, 230), width=2)
    for k in range(4):
        x = 70 + k * 36
        d.line([(x, 194), (x + 6, 178), (x - 2, 162)], fill=(80, 170, 150, 255), width=4)
    d.line([(60, 50), (60, 120)], fill=(255, 255, 255, 220), width=6)
    d.line([(76, 50), (76, 80)], fill=(255, 255, 255, 180), width=4)
    d.rectangle([36, 34, 220, 46], fill=(120, 128, 136, 255), outline=OUTLINE, width=4)
    im.save(OUT + 'PitCrystalCase.png')

def lumentank():
    # round 1228: a round tank of pit water on an iron foot, pale cyan with the lumenfish's lights
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(96, 206), (160, 206), (176, 246), (80, 246)], fill=(70, 74, 82, 255), outline=OUTLINE)
    d.line([(84, 244), (172, 244)], fill=OUTLINE, width=4)
    d.ellipse([34, 30, 222, 214], fill=(40, 70, 110, 235), outline=OUTLINE, width=6)
    d.ellipse([46, 60, 210, 206], fill=(60, 120, 160, 235))
    d.ellipse([60, 82, 196, 200], fill=(90, 170, 200, 235))
    rnd = random.Random(1228)
    for k in range(16):
        x = rnd.randint(64, 192); y = rnd.randint(78, 190); r = rnd.choice([2, 3, 3, 4])
        d.ellipse([x - r - 3, y - r - 3, x + r + 3, y + r + 3], fill=(150, 230, 255, 120))
        d.ellipse([x - r, y - r, x + r, y + r], fill=(220, 250, 255, 255))
    d.arc([46, 60, 210, 206], 200, 340, fill=(220, 248, 255, 255), width=4)
    d.arc([58, 44, 150, 140], 190, 250, fill=(255, 255, 255, 230), width=6)
    d.ellipse([92, 22, 164, 44], fill=(110, 116, 124, 255), outline=OUTLINE, width=4)
    im.save(OUT + 'PitLumenTank.png')

def logshelf():
    # round 1233: a driftwood shelf with a fat sealskin book on it, open, and a ribbon
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for x in (52, 196):
        d.rectangle([x - 8, 120, x + 8, 244], fill=(150, 124, 96, 255), outline=OUTLINE, width=4)
    d.rectangle([30, 150, 226, 172], fill=(176, 148, 112, 255), outline=OUTLINE, width=5)
    d.line([(36, 156), (220, 156)], fill=(206, 182, 146, 255), width=3)
    d.rectangle([30, 214, 226, 230], fill=(150, 124, 96, 255), outline=OUTLINE, width=4)
    d.polygon([(46, 150), (60, 70), (128, 84), (128, 150)], fill=(86, 92, 104, 255), outline=OUTLINE)
    d.polygon([(128, 150), (128, 84), (196, 70), (210, 150)], fill=(86, 92, 104, 255), outline=OUTLINE)
    d.polygon([(56, 144), (68, 80), (126, 92), (126, 144)], fill=(240, 232, 210, 255), outline=OUTLINE)
    d.polygon([(130, 144), (130, 92), (188, 80), (200, 144)], fill=(236, 226, 202, 255), outline=OUTLINE)
    for k in range(5):
        y = 104 + k * 8
        d.line([(76, y), (118, y + 2)], fill=(150, 150, 160, 255), width=2)
    d.ellipse([146, 96, 182, 116], fill=(90, 150, 180, 255), outline=OUTLINE, width=2)
    d.polygon([(180, 106), (192, 98), (192, 114)], fill=(90, 150, 180, 255), outline=OUTLINE)
    d.ellipse([170, 102, 174, 106], fill=OUTLINE)
    for k in range(3):
        y = 124 + k * 7
        d.line([(142, y), (190, y)], fill=(150, 150, 160, 255), width=2)
    d.line([(128, 90), (128, 150)], fill=OUTLINE, width=3)
    d.polygon([(124, 150), (132, 150), (134, 196), (128, 188), (122, 196)], fill=(190, 50, 60, 255), outline=OUTLINE)
    d.line([(62, 72), (90, 78)], fill=(130, 138, 150, 255), width=3)
    im.save(OUT + 'PitLogShelf.png')

def banknotebook():
    # round 1234: a driftwood stand with Bank's swollen notebook, a pencil, grease spots and a fish scale
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([118, 130, 138, 236], fill=(150, 124, 96, 255), outline=OUTLINE, width=4)
    d.polygon([(80, 244), (176, 244), (160, 226), (96, 226)], fill=(130, 106, 80, 255), outline=OUTLINE)
    d.polygon([(52, 140), (204, 140), (190, 112), (66, 112)], fill=(176, 148, 112, 255), outline=OUTLINE)
    d.polygon([(64, 128), (192, 128), (180, 40), (76, 40)], fill=(120, 74, 52, 255), outline=OUTLINE)
    d.polygon([(74, 120), (182, 120), (172, 48), (84, 48)], fill=(232, 222, 196, 255), outline=OUTLINE)
    d.line([(128, 48), (128, 120)], fill=OUTLINE, width=3)
    for k in range(6):
        y = 60 + k * 9
        d.line([(90, y), (122, y - 1)], fill=(110, 110, 120, 255), width=2)
        if k < 4: d.line([(134, y), (166, y + 1)], fill=(110, 110, 120, 255), width=2)
    d.ellipse([140, 96, 162, 112], fill=(214, 196, 150, 255))
    d.ellipse([96, 102, 108, 112], fill=(212, 194, 150, 255))
    d.ellipse([150, 64, 160, 72], fill=(190, 220, 230, 255), outline=(120, 150, 170, 255))
    d.line([(176, 132), (214, 100)], fill=(230, 190, 60, 255), width=7)
    d.line([(176, 132), (214, 100)], fill=OUTLINE, width=1)
    d.polygon([(172, 136), (178, 128), (182, 132)], fill=(60, 60, 60, 255))
    im.save(OUT + 'PitBankNotebook.png')

def gearbench():
    # round 1237: a long workbench with a helmet on it, seal rings, files and a box of pit glass
    W, H = 352, 192
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for x in (40, 312):
        d.rectangle([x - 10, 110, x + 10, 186], fill=(100, 104, 112, 255), outline=OUTLINE, width=4)
    d.rectangle([18, 96, 334, 122], fill=(150, 120, 88, 255), outline=OUTLINE, width=5)
    d.line([(24, 102), (328, 102)], fill=(190, 160, 120, 255), width=3)
    d.rectangle([28, 160, 324, 172], fill=(110, 114, 122, 255), outline=OUTLINE, width=3)
    d.ellipse([60, 30, 140, 100], fill=(170, 140, 70, 255), outline=OUTLINE, width=5)
    d.ellipse([80, 46, 120, 82], fill=(150, 220, 236, 255), outline=OUTLINE, width=4)
    d.arc([86, 50, 108, 70], 200, 290, fill=(255, 255, 255, 255), width=3)
    for i, x in enumerate((160, 190)):
        d.ellipse([x, 70, x + 26, 96], outline=(40, 40, 44, 255), width=6)
    d.line([(222, 90), (262, 70)], fill=(140, 146, 156, 255), width=6)
    d.line([(222, 90), (262, 70)], fill=OUTLINE, width=1)
    d.rectangle([270, 58, 326, 98], fill=(120, 90, 60, 255), outline=OUTLINE, width=4)
    for (x, y) in ((280, 62), (296, 58), (310, 64), (288, 74)):
        d.polygon([(x, y + 14), (x + 6, y), (x + 12, y + 14)], fill=(214, 236, 246, 255), outline=(120, 150, 170, 255))
    im.save(OUT + 'PitGearBench.png')

def pitink():
    # round 1239: a pot of pit ink, and the menu board written in it
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([60, 200, 196, 236], fill=(0, 0, 0, 60))
    d.rounded_rectangle([72, 96, 184, 224], radius=30, fill=(30, 32, 44, 255), outline=OUTLINE, width=6)
    d.rectangle([100, 70, 156, 100], fill=(170, 130, 90, 255), outline=OUTLINE, width=5)
    d.ellipse([90, 140, 166, 196], fill=(60, 200, 170, 120))
    d.ellipse([108, 152, 148, 184], fill=(120, 240, 210, 200))
    d.arc([82, 104, 130, 170], 190, 260, fill=(120, 130, 150, 255), width=6)
    im.save(OUT + 'PitInk.png')
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for (x0, x1) in ((70, 54), (186, 202)):
        d.line([(x0, 60), (x1, 244)], fill=OUTLINE, width=14)
        d.line([(x0, 60), (x1, 244)], fill=(150, 124, 96, 255), width=8)
    d.rectangle([44, 36, 212, 184], fill=(40, 46, 52, 255), outline=(150, 124, 96, 255), width=10)
    d.rectangle([40, 32, 216, 188], outline=OUTLINE, width=4)
    rnd = random.Random(1239)
    for k in range(5):
        y = 62 + k * 24
        x = 64
        while x < 190:
            w = rnd.randint(10, 26)
            if x + w > 192: break
            d.line([(x, y), (x + w, y)], fill=(120, 240, 210, 255), width=4)
            x += w + rnd.randint(6, 10)
    d.line([(64, 52), (120, 52)], fill=(200, 255, 236, 255), width=5)
    im.save(OUT + 'PitMenuBoard.png')

def ventpaste():
    # round 1240: a small heap of pale vent paste with a few white hairs in it
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([46, 170, 210, 220], fill=(0, 0, 0, 60))
    blobs = [(52, 140, 120, 206), (100, 124, 176, 204), (148, 146, 208, 208), (80, 112, 140, 170), (124, 118, 170, 160)]
    for bx in blobs:
        d.ellipse([bx[0] - 4, bx[1] - 4, bx[2] + 4, bx[3] + 4], fill=OUTLINE)
    for i, bx in enumerate(blobs):
        d.ellipse(bx, fill=(226, 214, 180, 255) if i < 3 else (238, 228, 200, 255))
    for bx in blobs[3:]:
        d.arc([bx[0] + 6, bx[1] + 6, bx[2] - 10, bx[3] - 10], 200, 260, fill=(255, 252, 240, 255), width=4)
    rnd = random.Random(1240)
    for k in range(7):
        x = rnd.randint(70, 186); y = rnd.randint(110, 190)
        d.line([(x, y), (x + rnd.randint(-14, 14), y - rnd.randint(8, 18))], fill=(250, 250, 246, 255), width=2)
    for k in range(5):
        x = rnd.randint(80, 176); y = rnd.randint(120, 190)
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(210, 150, 110, 255))
    im.save(OUT + 'PitVentPaste.png')

def floatlamp():
    # round 1243: the man o' war float, a bottle of lanternfish oil, and the float lamp
    S = 256
    def floatshape(d, ox, oy, sc, alpha=255):
        import math
        crest = [(ox + x * sc, oy - 30 * sc - (26 + 10 * math.sin(x / 7.0)) * sc * (1 - (x / 64.0) ** 2)) for x in range(-60, 61, 4)]
        d.polygon([(ox - 60 * sc, oy - 30 * sc)] + crest + [(ox + 60 * sc, oy - 30 * sc)], fill=(230, 120, 200, 255), outline=OUTLINE)
        d.ellipse([ox - 74 * sc, oy - 40 * sc, ox + 74 * sc, oy + 22 * sc], fill=(120, 110, 230, alpha), outline=OUTLINE, width=max(3, int(5 * sc)))
        d.ellipse([ox - 56 * sc, oy - 28 * sc, ox + 30 * sc, oy + 8 * sc], fill=(150, 140, 245, alpha))
        d.arc([ox - 60 * sc, oy - 34 * sc, ox + 0 * sc, oy + 4 * sc], 190, 250, fill=(235, 235, 255, 255), width=max(2, int(5 * sc)))
        d.ellipse([ox + 50 * sc, oy - 18 * sc, ox + 64 * sc, oy - 6 * sc], fill=(230, 120, 200, 255))
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    floatshape(d, 128, 150, 1.3)
    im.save(OUT + 'PitFloat.png')
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([86, 96, 170, 228], radius=22, fill=(190, 220, 240, 200), outline=OUTLINE, width=6)
    d.rounded_rectangle([96, 140, 160, 218], radius=14, fill=(120, 170, 250, 230))
    d.rectangle([110, 62, 146, 98], fill=(150, 120, 90, 255), outline=OUTLINE, width=5)
    d.line([(104, 110), (104, 200)], fill=(255, 255, 255, 220), width=5)
    im.save(OUT + 'PitLanternOil.png')
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(128, 236), (128, 150)], fill=OUTLINE, width=12)
    d.line([(128, 236), (128, 150)], fill=(90, 94, 104, 255), width=6)
    d.ellipse([92, 226, 164, 246], fill=(70, 74, 82, 255), outline=OUTLINE, width=4)
    d.ellipse([60, 40, 196, 160], fill=(130, 120, 255, 70))
    floatshape(d, 128, 110, 0.95)
    d.ellipse([112, 134, 144, 156], fill=(70, 74, 82, 255), outline=OUTLINE, width=4)
    d.ellipse([122, 112, 134, 138], fill=(170, 190, 255, 255))
    im.save(OUT + 'PitFloatLamp.png')

def pearledfish():
    # round 1244: a slender pearlfish curled in a crescent, all over pearl
    import math
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([50, 200, 206, 230], fill=(0, 0, 0, 60))
    pts_top, pts_bot = [], []
    for k in range(0, 41):
        t = k / 40.0
        a = math.radians(200 + 220 * t)
        r = 74
        cx, cy = 128 + r * math.cos(a), 128 + r * math.sin(a)
        w = 16 * (1 - t) ** 0.6 + 2
        nx, ny = math.cos(a), math.sin(a)
        pts_top.append((cx + nx * w, cy + ny * w)); pts_bot.append((cx - nx * w, cy - ny * w))
    d.polygon(pts_top + pts_bot[::-1], fill=(236, 230, 222, 255), outline=OUTLINE)
    for k in range(4, 38, 3):
        t = k / 40.0
        a = math.radians(200 + 220 * t)
        cx, cy = 128 + 74 * math.cos(a), 128 + 74 * math.sin(a)
        col = [(250, 214, 230), (210, 236, 250), (240, 246, 214)][k % 3]
        d.ellipse([cx - 4, cy - 4, cx + 4, cy + 4], fill=col + (255,))
    a = math.radians(200)
    hx, hy = 128 + 74 * math.cos(a), 128 + 74 * math.sin(a)
    d.ellipse([hx - 6, hy - 12, hx + 4, hy - 2], fill=(150, 150, 160, 255), outline=OUTLINE, width=2)
    d.arc([60, 60, 196, 196], 210, 260, fill=(255, 255, 255, 255), width=4)
    im.save(OUT + 'PitPearledPearlfish.png')

def trophyshelf():
    # round 1245: a long dark shelf with mounts (a horned head, a spiral shell, a sail fin) on brass plates
    W, H = 352, 192
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([14, 20, 338, 150], fill=(70, 46, 32, 255), outline=OUTLINE, width=5)
    d.rectangle([26, 32, 326, 138], fill=(92, 62, 42, 255))
    d.rectangle([10, 140, 342, 162], fill=(110, 76, 50, 255), outline=OUTLINE, width=5)
    for x in (30, 322):
        d.rectangle([x - 8, 160, x + 8, 186], fill=(70, 46, 32, 255), outline=OUTLINE, width=4)
    # a horned head
    d.ellipse([46, 56, 112, 122], fill=(120, 140, 120, 255), outline=OUTLINE, width=4)
    d.polygon([(54, 64), (34, 36), (64, 58)], fill=(230, 220, 190, 255), outline=OUTLINE)
    d.polygon([(104, 64), (124, 36), (94, 58)], fill=(230, 220, 190, 255), outline=OUTLINE)
    d.ellipse([64, 80, 74, 90], fill=(250, 210, 80, 255), outline=OUTLINE, width=2)
    d.ellipse([86, 80, 96, 90], fill=(250, 210, 80, 255), outline=OUTLINE, width=2)
    # a spiral shell
    d.ellipse([140, 54, 212, 126], fill=(240, 200, 170, 255), outline=OUTLINE, width=4)
    d.arc([152, 66, 200, 114], 0, 300, fill=(190, 120, 90, 255), width=5)
    d.arc([164, 78, 190, 104], 30, 330, fill=(190, 120, 90, 255), width=4)
    # a sail fin
    d.polygon([(240, 126), (256, 44), (300, 56), (316, 126)], fill=(90, 120, 200, 255), outline=OUTLINE)
    for x in (262, 278, 294):
        d.line([(x, 120), (x - 4, 56)], fill=(60, 80, 150, 255), width=3)
    for x in (80, 176, 278):
        d.rectangle([x - 22, 128, x + 22, 138], fill=(214, 172, 70, 255), outline=OUTLINE, width=2)
    im.save(OUT + 'PitTrophyShelf.png')

def bountyboard():
    # round 1246: a cork board on a post, a big notice with a fish drawn on it and old notices ticked around it
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([118, 170, 138, 246], fill=(150, 124, 96, 255), outline=OUTLINE, width=4)
    d.rectangle([28, 30, 228, 180], fill=(196, 150, 100, 255), outline=(120, 86, 56, 255), width=10)
    d.rectangle([24, 26, 232, 184], outline=OUTLINE, width=4)
    rnd = random.Random(1246)
    for k in range(9):
        x = rnd.randint(40, 190); y = rnd.randint(42, 140)
        d.polygon([(x, y), (x + 34, y + 2), (x + 32, y + 30), (x - 2, y + 28)], fill=(232, 222, 196, 255), outline=(120, 110, 90, 255))
        d.line([(x + 8, y + 16), (x + 14, y + 22), (x + 26, y + 8)], fill=(60, 140, 70, 255), width=3)
    d.polygon([(78, 54), (178, 50), (182, 150), (74, 154)], fill=(246, 240, 222, 255), outline=OUTLINE)
    d.ellipse([96, 82, 150, 110], outline=(60, 60, 70, 255), width=3)
    d.polygon([(150, 96), (166, 84), (166, 108)], outline=(60, 60, 70, 255))
    d.ellipse([132, 90, 138, 96], fill=(60, 60, 70, 255))
    d.line([(100, 126), (154, 126)], fill=(60, 60, 70, 255), width=3)
    d.line([(108, 136), (146, 136)], fill=(60, 60, 70, 255), width=3)
    d.ellipse([122, 48, 134, 60], fill=(200, 60, 60, 255), outline=OUTLINE, width=2)
    im.save(OUT + 'PitBountyBoard.png')

def kettleeggs():
    # round 1247: a flake of black vent stone with a clutch of empty egg cases, purple teardrops gone clear, split at the tip
    import math
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([34, 200, 222, 236], fill=(0, 0, 0, 60))
    d.polygon([(26, 196), (54, 160), (120, 148), (196, 156), (234, 186), (214, 220), (130, 228), (46, 220)],
              fill=(44, 40, 46, 255), outline=OUTLINE)
    d.line([(64, 206), (104, 194), (150, 202)], fill=(150, 70, 50, 255), width=4)
    d.line([(160, 214), (200, 196)], fill=(150, 70, 50, 255), width=3)
    def drop(cx, cy, ang, L):
        # a teardrop: round end at (cx, cy) on the stone, point up along ang (degrees, 0 = straight up), torn open at the point
        a = math.radians(ang)
        ux, uy = math.sin(a), -math.cos(a)
        vx, vy = -uy, ux
        pts = []
        for k in range(0, 37):
            t = math.radians(k * 10)
            # polar teardrop: x = sin(t) * sin(t/2)^m, y = cos(t)
            x = math.sin(t) * (math.sin(t / 2) ** 1.4) * L * 0.42
            y = math.cos(t) * L * 0.5
            px = cx + ux * (L * 0.5 + y) + vx * x
            py = cy + uy * (L * 0.5 + y) + vy * x
            pts.append((px, py))
        d.polygon(pts, fill=(190, 140, 220, 160), outline=OUTLINE)
        # the torn tip
        tx, ty = cx + ux * L, cy + uy * L
        d.polygon([(tx - vx * 7 - ux * 4, ty - vy * 7 - uy * 4), (tx + vx * 7 - ux * 4, ty + vy * 7 - uy * 4), (tx, ty)], fill=(60, 90, 100, 0))
        d.line([(tx - vx * 6 - ux * 6, ty - vy * 6 - uy * 6), (tx - vx * 2, ty - vy * 2)], fill=OUTLINE, width=2)
        d.line([(tx + vx * 6 - ux * 6, ty + vy * 6 - uy * 6), (tx + vx * 2, ty + vy * 2)], fill=OUTLINE, width=2)
        # shine
        sx, sy = cx + ux * L * 0.3 - vx * L * 0.12, cy + uy * L * 0.3 - vy * L * 0.12
        d.ellipse([sx - 4, sy - 5, sx + 3, sy + 3], fill=(255, 255, 255, 210))
        d.ellipse([cx - 5, cy - 5, cx + 5, cy + 5], fill=(120, 70, 150, 255))
    for (x, y, ang, L) in [(70, 186, -40, 60), (96, 176, -22, 72), (176, 182, 34, 64), (152, 172, 16, 78),
                           (124, 170, -4, 84), (110, 196, -12, 58), (142, 198, 10, 60), (200, 196, 48, 52), (52, 202, -56, 50)]:
        drop(x, y, ang, L)
    im.save(OUT + 'PitKettleEggCases.png')

def bookwormskin():
    # round 1248: a bookworm's pale skin cured flat like a long ragged page, the faint segment rings and lines of small words on it
    import math, random
    rnd = random.Random(1248)
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([28, 196, 228, 230], fill=(0, 0, 0, 60))
    top, bot = [], []
    for k in range(0, 21):
        x = 30 + k * 9.8
        top.append((x, 62 + 6 * math.sin(k * 0.9) + rnd.uniform(-3, 3)))
        bot.append((x, 194 + 5 * math.sin(k * 0.7 + 1) + rnd.uniform(-3, 3)))
    d.polygon(top + bot[::-1], fill=(232, 214, 196, 255), outline=OUTLINE)
    # the segment rings, faint
    for k in range(2, 20, 3):
        x = 30 + k * 9.8
        d.line([(x, top[k][1] + 4), (x + 3, bot[k][1] - 4)], fill=(212, 186, 168, 255), width=3)
    # lines of words: little dark dashes in rows, broken like words
    for row in range(9):
        y = 82 + row * 12
        x = 44
        while x < 206:
            w = rnd.randint(6, 18)
            if x + w > 206: break
            d.line([(x, y), (x + w, y)], fill=(96, 70, 80, 255), width=2)
            x += w + rnd.randint(4, 6)
    # a big first letter
    d.rectangle([40, 76, 60, 98], fill=(150, 60, 70, 255), outline=OUTLINE, width=2)
    d.line([(46, 94), (50, 80), (54, 94)], fill=(240, 220, 190, 255), width=2)
    # one corner curled over, lit from the upper left
    d.polygon([(206, 190), (226, 192), (224, 170)], fill=(246, 234, 220, 255), outline=OUTLINE)
    # light along the top edge
    d.line(top[1:12], fill=(250, 240, 228, 255), width=3)
    im.save(OUT + 'PitBookwormSkin.png')

def stonecarpstatue():
    # round 1253: the stone carp leaping off a little plinth, grey scales cut in the stone, a fleck or two of moss
    import math
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([58, 214, 198, 240], fill=(0, 0, 0, 60))
    # plinth
    d.rectangle([84, 186, 172, 224], fill=(150, 146, 140, 255), outline=OUTLINE, width=4)
    d.rectangle([76, 176, 180, 190], fill=(176, 172, 166, 255), outline=OUTLINE, width=4)
    d.line([(88, 200), (168, 200)], fill=(124, 120, 116, 255), width=2)
    # the support: a curl of water from the plinth to the belly
    d.polygon([(114, 178), (140, 178), (134, 96), (120, 96)], fill=(140, 136, 132, 255), outline=OUTLINE)
    for y in (120, 146):
        d.arc([110, y - 8, 144, y + 8], 200, 340, fill=(118, 114, 110, 255), width=2)
    # the carp, arched, head up to the upper right
    def body(t):
        # tail low on the left, arching up, head to the right
        p0, p1, p2 = (66, 150), (112, 30), (194, 104)
        u = 1 - t
        return u * u * p0[0] + 2 * u * t * p1[0] + t * t * p2[0], u * u * p0[1] + 2 * u * t * p1[1] + t * t * p2[1]
    top, bot = [], []
    for k in range(0, 31):
        t = k / 30.0
        cx, cy = body(t)
        nx, ny = body(min(1, t + 0.02)); px, py = body(max(0, t - 0.02))
        tx, ty = nx - px, ny - py; L = math.hypot(tx, ty) or 1
        vx, vy = -ty / L, tx / L
        w = 30 * math.sin(math.pi * min(1, t * 1.1)) ** 0.7 + 4
        top.append((cx + vx * w, cy + vy * w)); bot.append((cx - vx * w, cy - vy * w))
    d.polygon(top + bot[::-1], fill=(162, 160, 156, 255), outline=OUTLINE)
    # tail fan at the start (lower left)
    tx0, ty0 = body(0)
    d.polygon([(tx0 + 4, ty0 - 6), (tx0 - 34, ty0 + 2), (tx0 - 14, ty0 + 14), (tx0 - 22, ty0 + 44), (tx0 + 8, ty0 + 8)], fill=(150, 148, 144, 255), outline=OUTLINE)
    # dorsal fin along the arch
    mx, my = body(0.5)
    d.polygon([(mx - 26, my - 22), (mx - 6, my - 52), (mx + 20, my - 26)], fill=(150, 148, 144, 255), outline=OUTLINE)
    # carved scales
    for k in range(4, 26, 3):
        cx, cy = body(k / 30.0)
        for o in (-12, 0, 12):
            d.arc([cx - 8 + o * 0.3, cy - 8 + o, cx + 8 + o * 0.3, cy + 8 + o], 200, 340, fill=(118, 116, 112, 255), width=2)
    # head, eye, mouth, barbel
    hx, hy = body(1.0)
    d.ellipse([hx - 16, hy - 12, hx - 4, hy], fill=(230, 228, 222, 255), outline=OUTLINE, width=2)
    d.ellipse([hx - 12, hy - 9, hx - 7, hy - 4], fill=OUTLINE)
    d.line([(hx - 2, hy + 6), (hx + 8, hy + 20)], fill=OUTLINE, width=2)
    # moss flecks and light from the upper left
    for (x, y) in [(82, 116), (150, 70), (104, 84)]:
        d.ellipse([x - 4, y - 3, x + 4, y + 3], fill=(150, 170, 80, 255))
    d.line(top[3:16], fill=(206, 204, 198, 255), width=3)
    im.save(OUT + 'PitStoneCarpStatue.png')

def bonemound():
    # round 1254: the sextons' heap grown into a mound of bones, neatly stacked, with red feathery bone worms waving out of it
    import math, random
    rnd = random.Random(1254)
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([20, 200, 236, 240], fill=(0, 0, 0, 60))
    d.chord([24, 70, 232, 300], 180, 360, fill=(196, 186, 160, 255), outline=OUTLINE, width=5)
    d.rectangle([29, 176, 227, 220], fill=(196, 186, 160, 255))
    d.line([(26, 222), (230, 222)], fill=OUTLINE, width=5)
    d.line([(26, 184), (26, 222)], fill=OUTLINE, width=5); d.line([(230, 184), (230, 222)], fill=OUTLINE, width=5)
    def bone(x, y, L, a, col):
        dx, dy = math.cos(a) * L / 2, math.sin(a) * L / 2
        d.line([(x - dx, y - dy), (x + dx, y + dy)], fill=OUTLINE, width=9)
        d.line([(x - dx, y - dy), (x + dx, y + dy)], fill=col, width=5)
        for sx, sy in ((x - dx, y - dy), (x + dx, y + dy)):
            for o in (-1, 1):
                ox, oy = -math.sin(a) * 4 * o, math.cos(a) * 4 * o
                d.ellipse([sx + ox - 5, sy + oy - 5, sx + ox + 5, sy + oy + 5], fill=col, outline=OUTLINE, width=2)
    # stacked rows of bones, neatly, lying mostly level
    for row in range(6):
        y = 206 - row * 22
        half = 98 - row * 14
        x = 128 - half + 16
        while x < 128 + half - 14:
            L = rnd.randint(26, 40)
            col = (236, 228, 204) if rnd.random() < 0.6 else (220, 210, 184)
            bone(x + L / 2, y + rnd.uniform(-3, 3), L, rnd.uniform(-0.25, 0.25), col)
            x += L + rnd.randint(2, 8)
    # a skull on top
    d.ellipse([110, 54, 146, 86], fill=(240, 232, 210, 255), outline=OUTLINE, width=3)
    d.ellipse([117, 64, 126, 73], fill=OUTLINE); d.ellipse([130, 64, 139, 73], fill=OUTLINE)
    d.rectangle([120, 82, 136, 92], fill=(240, 232, 210, 255), outline=OUTLINE, width=2)
    # red bone worms: a stalk and a feathery plume
    for (x, y) in [(56, 176), (84, 128), (176, 120), (204, 172), (150, 160), (100, 182), (160, 84)]:
        h = rnd.randint(16, 26)
        d.line([(x, y), (x + 2, y - h)], fill=(150, 40, 40, 255), width=3)
        for k in range(5):
            a = math.radians(-150 + k * 30)
            d.line([(x + 2, y - h), (x + 2 + math.cos(a) * 10, y - h + math.sin(a) * 10)], fill=(220, 60, 60, 255), width=3)
        d.ellipse([x - 1, y - h - 3, x + 5, y - h + 3], fill=(240, 100, 90, 255))
    im.save(OUT + 'PitBoneMound.png')

def fishmount():
    # round 1263 (the user): the stuffed fish display's bare board; the fish mounted on it is drawn over it in the game
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([14, 62, 242, 206], radius=22, fill=(92, 58, 34, 255), outline=OUTLINE, width=6)
    d.rounded_rectangle([28, 76, 228, 192], radius=14, outline=(122, 82, 50, 255), width=4)
    d.line([(34, 72), (222, 72)], fill=(130, 90, 56, 255), width=3)
    for x in (60, 196):                                     # the two brass pins the fish hangs from
        d.ellipse([x - 7, 120, x + 7, 134], fill=(214, 172, 70, 255), outline=OUTLINE, width=2)
    d.rounded_rectangle([96, 182, 160, 200], radius=4, fill=(214, 172, 70, 255), outline=OUTLINE, width=3)
    d.line([(106, 191), (150, 191)], fill=(150, 112, 40, 255), width=2)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitFishMount.png')

def stingwash():
    # round 1264: a corked bottle of berry vinegar, a jellyfish drawn on its paper label
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([78, 96, 178, 232], radius=26, fill=(176, 92, 98, 255), outline=OUTLINE, width=6)      # the vinegar, berry red
    d.rectangle([106, 50, 150, 102], fill=(176, 92, 98, 255), outline=OUTLINE, width=6)                         # the neck
    d.rounded_rectangle([102, 24, 154, 58], radius=6, fill=(196, 150, 96, 255), outline=OUTLINE, width=5)       # the cork
    d.line([(112, 36), (144, 36)], fill=(160, 116, 70, 255), width=3)
    d.rounded_rectangle([90, 124, 120, 210], radius=12, fill=(214, 140, 140, 255))                              # light from the upper left
    d.rounded_rectangle([96, 138, 166, 206], radius=6, fill=(236, 226, 196, 255), outline=OUTLINE, width=4)     # the label
    d.chord([110, 148, 152, 184], 180, 360, fill=(70, 70, 80, 255))                                             # the jellyfish, in charcoal
    for x in (116, 125, 134, 143):
        d.line([(x, 166), (x - 3, 176), (x + 2, 186), (x - 2, 196)], fill=(70, 70, 80, 255), width=3)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitStingWash.png')

def shrimpsponge():
    # round 1266: Venus' flower basket, a tall white lattice vase of glass sponge, a pair of pink shrimp inside
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    body = [(104, 236), (96, 180), (92, 120), (96, 64), (110, 28), (146, 28), (160, 64), (164, 120), (160, 180), (152, 236)]
    d.polygon(body, fill=(232, 230, 220, 255), outline=OUTLINE)
    d.line(body + [body[0]], fill=OUTLINE, width=6, joint='curve')
    m = Image.new('L', (S, S), 0); ImageDraw.Draw(m).polygon(body, fill=255)
    lat = Image.new('RGBA', (S, S), (0, 0, 0, 0)); ld = ImageDraw.Draw(lat)
    for k in range(-12, 14):                                                       # the lattice, two ways
        ld.line([(60 + k * 14, 240), (200 + k * 14, 20)], fill=(176, 172, 160, 255), width=3)
        ld.line([(196 - k * 14, 240), (56 - k * 14, 20)], fill=(176, 172, 160, 255), width=3)
    for y in range(52, 236, 26):
        ld.line([(80, y), (176, y)], fill=(196, 192, 180, 255), width=2)
    for (cx, cy, f) in ((118, 120, 1), (138, 150, -1)):                            # the pair, curled, seen through the glass
        ld.arc([cx - 14, cy - 12, cx + 14, cy + 12], 200 if f > 0 else -20, 520 if f > 0 else 300, fill=(232, 132, 128, 255), width=7)
        ld.ellipse([cx + 8 * f - 3, cy - 10, cx + 8 * f + 3, cy - 4], fill=OUTLINE)
    lat.putalpha(Image.composite(lat.getchannel('A'), Image.new('L', (S, S), 0), m))
    im.alpha_composite(lat)
    d = ImageDraw.Draw(im)
    d.line(body + [body[0]], fill=OUTLINE, width=6, joint='curve')
    d.line([(102, 70), (100, 170)], fill=(255, 255, 250, 255), width=4)          # light from the upper left
    d.ellipse([110, 22, 146, 34], outline=OUTLINE, width=4, fill=(206, 202, 190, 255))       # the sieve plate on top
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitShrimpSponge.png')

def inkmark():
    # round 1272: a line of the ink squid's marks on the floor, wet black glyphs with a faint blue-green edge
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    rnd = random.Random(1272)
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    ink = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(ink)
    for row in range(3):
        y = 70 + row * 56 + rnd.randint(-6, 6)
        x = 34 + rnd.randint(0, 20)
        while x < 210:
            w = rnd.randint(14, 28)
            if x + w > 224: break
            kind = rnd.randint(0, 3)
            pts = []
            if kind == 0: pts = [(x, y + 8), (x + w // 2, y - 10), (x + w, y + 8)]
            elif kind == 1: pts = [(x, y - 8), (x + w // 3, y + 10), (x + 2 * w // 3, y - 8), (x + w, y + 10)]
            elif kind == 2: pts = [(x + w // 2, y - 12), (x + w // 2, y + 12), (x + w, y + 4)]
            else: pts = [(x, y), (x + w, y - 6), (x + w // 2, y + 10)]
            for (a, b) in zip(pts, pts[1:]):
                g.line([a, b], fill=(80, 220, 190, 110), width=14)
                d.line([a, b], fill=(20, 22, 32, 235), width=7)
            if rnd.random() < 0.35:
                d.ellipse([x + w - 4, y + 14, x + w + 4, y + 22], fill=(20, 22, 32, 220))     # a drip where it runs
            x += w + rnd.randint(8, 14)
    glow = glow.filter(ImageFilter.GaussianBlur(5))
    im.alpha_composite(glow); im.alpha_composite(ink)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitInkMark.png')

def smallfall():
    # round 1273: a whale fall in small, a picked carcass's spine and ribs lying on the floor, red bone worms on them
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    BONE, SHADE = (226, 218, 196, 255), (176, 166, 142, 255)
    d.ellipse([40, 150, 220, 200], fill=(0, 0, 0, 50))                               # the stain where it lay
    spine = [(48 + k * 15, 132 + int(10 * math.sin(k * 0.55))) for k in range(12)]
    for (x, y) in spine[2:10]:                                                       # the ribs, curving back from the spine
        for (up, col) in ((-1, BONE), (1, SHADE)):
            rib = [(x, y), (x + 4, y + up * 18), (x + 12, y + up * 30), (x + 22, y + up * 34)]
            d.line(rib, fill=OUTLINE, width=9, joint='curve')
            d.line(rib, fill=col, width=5, joint='curve')
    d.line(spine, fill=OUTLINE, width=14, joint='curve')
    d.line(spine, fill=BONE, width=8, joint='curve')
    for (x, y) in spine:                                                             # the vertebrae
        d.ellipse([x - 6, y - 6, x + 6, y + 6], fill=BONE, outline=OUTLINE, width=3)
    hx, hy = spine[-1]
    skull = [(hx, hy - 20), (hx + 34, hy - 8), (hx + 40, hy + 6), (hx + 6, hy + 20)]
    d.polygon(skull, fill=BONE)
    d.line(skull + [skull[0]], fill=OUTLINE, width=5)                                # the skull
    d.ellipse([hx + 14, hy - 8, hx + 24, hy + 2], fill=(60, 50, 50, 255))
    tx, ty = spine[0]
    for dy in (-14, 14):                                                             # the tail bones
        d.line([(tx - 6, ty), (tx - 26, ty + dy)], fill=OUTLINE, width=9)
        d.line([(tx - 6, ty), (tx - 26, ty + dy)], fill=BONE, width=4)
    rnd = random.Random(1273)
    for k in range(9):                                                               # the bone worms' plumes
        x, y = spine[rnd.randint(1, 10)]
        x += rnd.randint(-8, 8); y += rnd.randint(-10, 4)
        d.line([(x, y), (x, y - 12)], fill=(150, 40, 50, 255), width=2)
        for a in (-45, 0, 45):
            ex = x + int(8 * math.sin(math.radians(a))); ey = y - 12 - int(8 * math.cos(math.radians(a)))
            d.line([(x, y - 12), (ex, ey)], fill=(222, 70, 80, 255), width=3)
    d.line([(spine[3][0], spine[3][1] - 3), (spine[7][0], spine[7][1] - 3)], fill=(250, 246, 232, 255), width=2)   # light from the upper left
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitSmallFall.png')


def cookiescar():
    # round 1281: one cookiecutter mark, a round pale scar with a darker healed pit, drawn over big creatures
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([14, 14, 114, 114], fill=(238, 220, 206, 170))                          # the pale rim
    d.ellipse([30, 30, 98, 98], fill=(150, 96, 98, 150))                              # the healed pit
    d.ellipse([40, 38, 88, 84], fill=(176, 120, 118, 140))
    d.arc([18, 18, 110, 110], 200, 290, fill=(255, 245, 235, 230), width=6)           # light from the upper left
    d.ellipse([14, 14, 114, 114], outline=(90, 60, 60, 170), width=3)
    im.resize((64, 64), Image.LANCZOS).save(OUT + 'PitCookieScar.png')

def catchboard():
    # round 1282: today's catch, a chalk A-board on two legs, the heading painted, a fish chalked under it
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([56, 222, 200, 244], fill=(0, 0, 0, 60))
    for (x0, x1) in ((84, 66), (172, 190)):                                           # the legs
        d.line([(x0, 120), (x1, 236)], fill=OUTLINE, width=14)
        d.line([(x0, 120), (x1, 236)], fill=(150, 112, 78, 255), width=8)
    d.rounded_rectangle([50, 30, 206, 190], radius=8, fill=(150, 112, 78, 255), outline=OUTLINE, width=6)   # the frame
    d.rectangle([64, 44, 192, 176], fill=(46, 54, 52, 255))                          # the slate
    d.rectangle([64, 44, 192, 70], fill=(196, 64, 56, 255))                          # the painted heading
    for x in range(74, 186, 12):
        d.line([(x, 52), (x + 6, 52), (x + 6, 62), (x, 62)], fill=(250, 236, 200, 255), width=2)
    CH = (232, 236, 228, 255)
    d.ellipse([90, 96, 150, 128], outline=CH, width=4)                               # a fish, in chalk
    d.polygon([(150, 112), (172, 98), (172, 126)], outline=CH)
    d.line([(150, 112), (172, 98), (172, 126), (150, 112)], fill=CH, width=4)
    d.ellipse([100, 106, 108, 114], fill=CH)
    for k in range(3):                                                               # the dish's name, scrawled
        y = 140 + k * 11
        d.line([(76, y), (76 + 90 - k * 22, y)], fill=CH, width=3)
    d.line([(58, 36), (58, 140)], fill=(196, 160, 120, 255), width=3)                # light from the upper left
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitCatchBoard.png')

def choirbaton():
    # round 1286: the choirmaster angler's lure, a slender white bone baton on a stalk of dried skin, a faint glow at the tip
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); ImageDraw.Draw(glow).ellipse([168, 26, 230, 88], fill=(200, 240, 255, 120))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(10)))
    d = ImageDraw.Draw(im)
    stalk = [(40, 228), (62, 196), (90, 168), (118, 136)]                              # the dried stalk, brown and wrinkled
    d.line(stalk, fill=OUTLINE, width=16, joint='curve')
    d.line(stalk, fill=(150, 110, 86, 255), width=10, joint='curve')
    for (x, y) in stalk[1:3]:
        d.line([(x - 5, y - 4), (x + 5, y + 4)], fill=(110, 78, 60, 255), width=3)
    bone = [(116, 138), (198, 58)]                                                      # the bone, slender
    d.line(bone, fill=OUTLINE, width=18)
    d.line(bone, fill=(240, 236, 222, 255), width=11)
    for (cx, cy) in ((116, 138), (198, 58)):                                            # its knuckled ends
        d.ellipse([cx - 11, cy - 11, cx + 11, cy + 11], fill=(240, 236, 222, 255), outline=OUTLINE, width=5)
    d.line([(124, 126), (190, 62)], fill=(255, 255, 250, 255), width=3)                 # light from the upper left
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitChoirBaton.png')

def lettersbook():
    # round 1296: Letters from the Well, the bottles' notes bound into a book, open on a little stand, a green glass bottle beside it
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(84, 236), (172, 236), (160, 180), (96, 180)], fill=(96, 64, 42, 255), outline=OUTLINE, width=5)      # the stand
    d.polygon([(30, 104), (128, 124), (226, 104), (232, 178), (128, 198), (24, 178)], fill=(40, 86, 80, 255), outline=OUTLINE, width=6)   # the cover
    d.polygon([(40, 98), (126, 116), (126, 184), (36, 168)], fill=(232, 222, 196, 255), outline=OUTLINE, width=4)     # the open pages
    d.polygon([(130, 116), (216, 98), (220, 168), (130, 184)], fill=(244, 236, 214, 255), outline=OUTLINE, width=4)
    for k in range(5):                                                                                               # lines of faded ink
        d.line([(50, 116 + k * 11), (116, 130 + k * 11)], fill=(120, 110, 140, 255), width=2)
        d.line([(140, 130 + k * 11), (206, 116 + k * 11)], fill=(120, 110, 140, 255), width=2)
    d.rectangle([180, 132, 204, 156], fill=(170, 40, 40, 255), outline=OUTLINE, width=2)                             # a red seal pressed in
    d.line([(126, 116), (128, 186)], fill=OUTLINE, width=3)
    d.rounded_rectangle([196, 26, 232, 92], radius=12, fill=(90, 150, 110, 200), outline=OUTLINE, width=5)          # the bottle
    d.rectangle([206, 10, 222, 30], fill=(170, 130, 90, 255), outline=OUTLINE, width=4)
    d.line([(204, 40), (204, 80)], fill=(200, 240, 210, 255), width=4)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitLettersBook.png')

def paleladle():
    # round 1299: the pale cook's ladle, long-handled, bone-pale, worn at the lip, a wisp of steam
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    steam = Image.new('RGBA', (S, S), (0, 0, 0, 0)); sd = ImageDraw.Draw(steam)
    sd.line([(78, 150), (66, 120), (84, 96), (70, 66)], fill=(255, 255, 255, 110), width=8, joint='curve')
    im.alpha_composite(steam.filter(ImageFilter.GaussianBlur(4)))
    d = ImageDraw.Draw(im)
    handle = [(222, 30), (160, 110), (122, 160)]
    d.line(handle, fill=OUTLINE, width=18, joint='curve')
    d.line(handle, fill=(226, 222, 210, 255), width=10, joint='curve')
    d.line([(214, 34), (160, 102)], fill=(250, 250, 244, 255), width=3)
    d.ellipse([212, 18, 236, 42], fill=(226, 222, 210, 255), outline=OUTLINE, width=5)          # the hanging hole
    d.ellipse([220, 26, 228, 34], fill=OUTLINE)
    d.ellipse([34, 140, 140, 222], fill=(214, 208, 194, 255), outline=OUTLINE, width=7)         # the bowl
    d.ellipse([48, 150, 126, 196], fill=(176, 168, 150, 255))
    d.ellipse([56, 156, 104, 180], fill=(150, 112, 70, 255))                                    # a little stock in it
    d.arc([40, 144, 134, 214], 200, 260, fill=(252, 252, 246, 255), width=4)
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitPaleLadle.png')

def strangercoin():
    # round 1308: somebody else's wish, from a settlement the colony knows: a bright silver coin, not the floor's
    # brown bronze, with a hole punched through it for a string and a wish scratched across its face in a strange hand
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([22, 106, 106, 120], fill=(0, 0, 0, 60))
    d.ellipse([40, 22, 104, 112], fill=(120, 126, 134, 255), outline=OUTLINE, width=4)                    # the edge
    d.ellipse([26, 20, 90, 110], fill=(206, 212, 218, 255), outline=OUTLINE, width=4)                     # the face
    d.ellipse([34, 30, 82, 100], outline=(160, 166, 176, 255), width=3)                                   # the rim
    d.ellipse([52, 30, 62, 40], fill=(0, 0, 0, 0), outline=OUTLINE, width=3)                              # the punched hole
    d.ellipse([54, 32, 60, 38], fill=(0, 0, 0, 0))
    for k, y in enumerate((52, 64, 76, 88)):                                                              # the scratched wish
        x0 = 38 + (k % 2) * 4; pts = []
        for i in range(7):
            pts.append((x0 + i * 5, y + (3 if i % 2 else -2)))
        d.line(pts[:6 - (k == 3) * 2], fill=(110, 116, 128, 255), width=2)
    d.arc([36, 34, 72, 80], 150, 230, fill=(250, 252, 255, 255), width=4)                                 # the light on it
    im.save(OUT + 'PitStrangerCoin.png')


def lostfound():
    # round 1313: the bar's Lost & Found sign: a curator's brass label and a claim-ticket stub, screwed together onto a
    # little dark wooden board on a post: the brass on top (two engraved lines), the torn stub hanging under it on a pin
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([34, 114, 94, 124], fill=(0, 0, 0, 60))
    d.rectangle([58, 80, 70, 120], fill=(92, 62, 40, 255), outline=OUTLINE, width=3)                      # the post
    d.rounded_rectangle([16, 22, 112, 88], 6, fill=(104, 70, 46, 255), outline=OUTLINE, width=4)          # the board
    d.line([(22, 30), (22, 80)], fill=(132, 92, 60, 255), width=3)
    d.rounded_rectangle([26, 30, 102, 56], 4, fill=(214, 172, 84, 255), outline=OUTLINE, width=3)         # the brass label
    d.line([(32, 35), (96, 35)], fill=(246, 220, 150, 255), width=2)                                      # its shine
    d.line([(36, 42), (92, 42)], fill=(132, 98, 40, 255), width=3)                                        # engraved: LOST & FOUND
    d.line([(44, 49), (84, 49)], fill=(132, 98, 40, 255), width=2)
    for x in (30, 98): d.ellipse([x - 2, 41, x + 2, 45], fill=(120, 90, 40, 255))                         # screws
    stub = [(46, 60), (82, 60), (82, 82), (78, 84), (74, 82), (70, 84), (66, 82), (62, 84), (58, 82), (54, 84), (50, 82), (46, 84)]
    d.polygon(stub, fill=(236, 214, 170, 255), outline=OUTLINE)                                           # the ticket stub
    d.line(stub + [stub[0]], fill=OUTLINE, width=3)
    d.line([(52, 68), (76, 68)], fill=(170, 60, 50, 255), width=2)                                        # its red number
    d.line([(56, 74), (72, 74)], fill=(150, 130, 100, 255), width=2)
    d.ellipse([61, 58, 67, 64], fill=(200, 200, 210, 255), outline=OUTLINE, width=1)                      # the pin
    im.save(OUT + 'PitLostFoundSign.png')


def _ghostbulb(d, cx, cy, r):
    # a bare old bulb, pale glass with a coiled filament glowing white-gold, a brass screw base underneath
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(236, 240, 232, 255), outline=OUTLINE, width=3)
    d.rectangle([cx - r // 2, cy + r - 4, cx + r // 2, cy + r + r // 2], fill=(196, 160, 80, 255), outline=OUTLINE, width=3)
    for k in range(2): d.line([(cx - r // 2 + 2, cy + r + 1 + k * 5), (cx + r // 2 - 2, cy + r + 1 + k * 5)], fill=(140, 110, 50, 255), width=2)
    d.line([(cx - 4, cy + r - 4), (cx - 5, cy - 2), (cx - 2, cy - 6), (cx + 2, cy - 2), (cx + 5, cy - 6), (cx + 4, cy + r - 4)], fill=(255, 220, 140, 255), width=2)
    d.arc([cx - r + 4, cy - r + 4, cx + 2, cy + 2], 180, 260, fill=(255, 255, 255, 255), width=3)


def ghostbulb():
    # round 1315: the bare bulb the ghost-light fennec carried about the drowned theatre at night, still faintly alight
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    g.ellipse([22, 14, 106, 98], fill=(250, 246, 220, 40))
    im.alpha_composite(glow)
    d = ImageDraw.Draw(im)
    d.ellipse([36, 104, 92, 116], fill=(0, 0, 0, 50))
    _ghostbulb(d, 64, 52, 26)
    im.save(OUT + 'PitGhostBulb.png')


def ghostlight():
    # round 1315: a theatre's ghost light: the bulb in a wire cage on a tall black pole on a three-footed base, left
    # burning on an empty stage all night so nobody falls into the pit, and so the ghosts can see to perform
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    g.ellipse([20, 0, 108, 72], fill=(250, 246, 220, 34))
    im.alpha_composite(glow)
    d = ImageDraw.Draw(im)
    d.ellipse([34, 112, 94, 124], fill=(0, 0, 0, 60))
    for x in (40, 88): d.line([(64, 104), (x, 118)], fill=OUTLINE, width=6)                                # the feet
    d.line([(64, 104), (64, 120)], fill=OUTLINE, width=6)
    for x in (40, 88): d.line([(64, 104), (x, 118)], fill=(60, 60, 66, 255), width=3)
    d.rectangle([60, 48, 68, 108], fill=(54, 54, 60, 255), outline=OUTLINE, width=3)                        # the pole
    _ghostbulb(d, 64, 28, 16)
    for a in range(-14, 16, 7): d.line([(64 + a, 10), (64 + a * 1.1, 44)], fill=(90, 90, 96, 255), width=2)  # the cage
    d.arc([46, 6, 82, 30], 180, 360, fill=(90, 90, 96, 255), width=2)
    d.line([(48, 44), (80, 44)], fill=(90, 90, 96, 255), width=3)
    im.save(OUT + 'PitGhostLight.png')


def bogeytooth():
    # round 1324: a bogey shark's tooth, long and hooked, grey-green going yellow at the root, with a ragged little
    # thread tied round it where somebody once hung it on a string, as a thing to put under a pillow
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([30, 104, 98, 116], fill=(0, 0, 0, 50))
    tooth = [(44, 100), (40, 78), (44, 56), (54, 36), (70, 18), (80, 14), (76, 26), (72, 46), (74, 68), (82, 86), (84, 100)]
    d.polygon(tooth, fill=(196, 204, 176, 255))
    d.line(tooth + [tooth[0]], fill=OUTLINE, width=4)
    d.polygon([(44, 100), (42, 84), (84, 86), (84, 100)], fill=(214, 190, 120, 255))                      # the yellowed root
    d.line([(44, 100), (84, 100)], fill=OUTLINE, width=4)
    d.line([(52, 84), (82, 84)], fill=OUTLINE, width=2)
    d.line([(52, 50), (66, 26)], fill=(236, 240, 222, 255), width=3)                                      # its shine
    for k in range(3): d.line([(42 + k, 72 + k * 3), (78, 70 + k * 3)], fill=(120, 60, 60, 255), width=2)  # the thread
    d.line([(78, 72), (96, 62), (104, 70)], fill=(120, 60, 60, 255), width=2)
    im.save(OUT + 'PitBogeyTooth.png')


def lostumbrella():
    # round 1326: an old black umbrella off the lost property office's shelves, furled, with a crook handle and the
    # brown paper tag still tied round it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([20, 104, 108, 118], fill=(0, 0, 0, 50))
    # the furled canopy: a long tapering bundle from the handle end (lower left) to the tip (upper right)
    body = [(30, 92), (40, 100), (98, 30), (102, 18), (90, 24)]
    d.polygon(body, fill=(50, 52, 64, 255))
    d.polygon([(30, 92), (34, 95), (94, 26), (90, 24)], fill=(78, 80, 96, 255))       # lit side
    d.line(body + [body[0]], fill=OUTLINE, width=3)
    for t in (0.35, 0.6):                                                                # folds
        d.line([(30 + (90 - 30) * t + 4, 92 + (24 - 92) * t + 6), (40 + (98 - 40) * t, 100 + (30 - 100) * t)], fill=(28, 30, 38, 255), width=2)
    d.line([(102, 18), (110, 8)], fill=(196, 196, 204, 255), width=4)                     # the ferrule
    d.line([(64, 62), (72, 68)], fill=(40, 40, 50, 255), width=6)                        # the strap round it
    d.ellipse([66, 61, 72, 67], fill=(200, 170, 80, 255), outline=OUTLINE)
    # the crook handle, dark wood
    d.line([(35, 96), (26, 106)], fill=(70, 48, 30, 255), width=7)
    d.arc([8, 98, 30, 122], 300, 200, fill=(70, 48, 30, 255), width=7)
    d.arc([8, 98, 30, 122], 300, 200, fill=OUTLINE, width=1)
    d.arc([11, 101, 27, 119], 320, 180, fill=(120, 86, 54, 255), width=2)
    # the brown paper tag
    d.line([(52, 78), (58, 92)], fill=(210, 200, 180, 255), width=2)
    d.polygon([(52, 92), (70, 88), (74, 110), (56, 114)], fill=(196, 160, 106, 255), outline=OUTLINE)
    d.ellipse([57, 93, 62, 98], fill=(120, 96, 60, 255))
    for k in range(3): d.line([(58, 102 + 3 * k), (70, 100 + 3 * k)], fill=(120, 96, 66, 255), width=1)
    im.save(OUT + 'PitLostUmbrella.png')


def graveflowers():
    # round 1327: a small posy of white sea-pinks, tied with a twist of kelp, still wet, sand on the stems
    S = 128
    rnd = random.Random(1327)
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([24, 100, 104, 114], fill=(0, 0, 0, 45))
    heads = [(40, 46), (56, 34), (74, 38), (88, 52), (50, 58), (68, 54), (80, 68), (36, 66)]
    for (x, y) in heads:                                                                                  # the stems, down to the tie
        d.line([(62, 104), (x, y)], fill=(78, 120, 72, 255), width=3)
    for (x, y) in heads:
        r = 9
        d.ellipse([x - r - 1, y - r - 1, x + r + 1, y + r + 1], fill=OUTLINE)
        for a in range(7):                                                                                # a round head of little florets
            ang = a * 2 * math.pi / 7 + rnd.random()
            fx, fy = x + math.cos(ang) * 5, y + math.sin(ang) * 5
            d.ellipse([fx - 4, fy - 4, fx + 4, fy + 4], fill=(246, 240, 242, 255))
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(236, 196, 206, 255))                               # the pink at the heart
        d.arc([x - r, y - r, x + r, y + r], 150, 250, fill=(255, 255, 255, 255), width=2)                 # light from the upper left
    d.polygon([(52, 82), (72, 80), (76, 92), (56, 96)], fill=(70, 96, 52, 255), outline=OUTLINE)          # the kelp twist
    d.line([(56, 88), (74, 86)], fill=(110, 140, 74, 255), width=2)
    for k in range(10):                                                                                   # sand on the stems
        x, y = 58 + rnd.randint(-6, 8), 98 + rnd.randint(0, 8)
        d.point((x, y), fill=(222, 200, 150, 255)); d.point((x + 1, y), fill=(222, 200, 150, 255))
    for (x, y) in ((46, 72), (84, 78), (60, 70)):                                                        # drops of water
        d.ellipse([x - 2, y - 3, x + 2, y + 3], fill=(170, 210, 230, 230), outline=(60, 90, 110, 255))
    im.save(OUT + 'PitGraveFlowers.png')


def matronsoap():
    # round 1328: a heavy square bar of hard green soap, stamped with the matron's whiskered face, a few suds
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([18, 96, 110, 114], fill=(0, 0, 0, 50))
    top = [(22, 52), (78, 34), (108, 52), (52, 72)]
    d.polygon([(22, 52), (52, 72), (52, 100), (22, 80)], fill=(70, 128, 84, 255))       # left side, lit
    d.polygon([(52, 72), (108, 52), (108, 80), (52, 100)], fill=(46, 94, 62, 255))      # right side, shade
    d.polygon(top, fill=(108, 168, 118, 255))
    for poly in (top, [(22, 52), (52, 72), (52, 100), (22, 80)], [(52, 72), (108, 52), (108, 80), (52, 100)]):
        d.line(poly + [poly[0]], fill=OUTLINE, width=3)
    # the stamp on top: a whiskered face, pressed in
    cx, cy = 65, 53
    d.ellipse([cx - 16, cy - 10, cx + 16, cy + 10], fill=(86, 146, 98, 255), outline=(60, 112, 74, 255), width=2)
    d.ellipse([cx - 8, cy - 4, cx - 4, cy], fill=(50, 90, 60, 255)); d.ellipse([cx + 4, cy - 4, cx + 8, cy], fill=(50, 90, 60, 255))
    d.ellipse([cx - 3, cy + 1, cx + 3, cy + 5], fill=(50, 90, 60, 255))
    for s in (-1, 1):
        for k in (-2, 0, 2):
            d.line([(cx + s * 4, cy + 3), (cx + s * 15, cy + 3 + k * 2)], fill=(60, 112, 74, 255), width=1)
    d.line([(26, 54), (76, 37)], fill=(160, 210, 166, 255), width=2)                    # the lit edge
    for (x, y, r) in ((100, 44, 6), (110, 38, 4), (92, 36, 4), (30, 46, 4)):            # suds
        d.ellipse([x - r, y - r, x + r, y + r], fill=(240, 248, 250, 235), outline=(150, 180, 190, 255))
    im.save(OUT + 'PitMatronSoap.png')


def barnaclemobile():
    # round 1330: a scrap of grey driftwood hung with goose barnacles on dusky stalks, pale pink shells, closed up
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([18, 104, 110, 116], fill=(0, 0, 0, 45))
    d.line([(64, 6), (64, 26)], fill=(200, 190, 170, 255), width=2)                                     # the string it hangs by
    bar = [(14, 30), (40, 24), (88, 26), (114, 32), (112, 40), (86, 36), (42, 36), (16, 40)]
    d.polygon(bar, fill=(150, 140, 126, 255))
    d.line([(18, 31), (40, 26), (88, 28), (110, 33)], fill=(196, 188, 172, 255), width=2)               # the lit top
    d.line(bar + [bar[0]], fill=OUTLINE, width=3)
    for k, (x, y) in enumerate(((22, 82), (36, 96), (52, 76), (66, 100), (80, 80), (96, 94), (108, 74))):
        top = 38 if 24 < x < 104 else 40
        d.line([(x + (k % 2) * 3, top), (x, y - 10)], fill=(70, 54, 60, 255), width=4)                  # the dusky stalk
        d.line([(x + (k % 2) * 3, top), (x, y - 10)], fill=(110, 86, 92, 255), width=1)
        shell = [(x, y - 14), (x + 8, y - 4), (x + 5, y + 8), (x - 5, y + 8), (x - 8, y - 4)]
        d.polygon(shell, fill=(236, 196, 198, 255))
        d.polygon([(x, y - 14), (x - 8, y - 4), (x - 5, y + 8), (x, y + 6)], fill=(248, 222, 222, 255))  # lit plate
        d.line(shell + [shell[0]], fill=OUTLINE, width=2)
        d.line([(x, y - 12), (x, y + 7)], fill=(170, 120, 128, 255), width=1)
    im.save(OUT + 'PitBarnacleMobile.png')


def seahandwriting():
    # round 1332: two lines of looping blue-black cursive across the floor, leaning, as if written into the wind
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    rnd = random.Random(1332)
    d = ImageDraw.Draw(im)
    for row, (y0, x0, x1) in enumerate(((96, 30, 226), (156, 44, 190))):
        pts = []
        t = 0.0
        x = x0
        while x < x1:
            # a run of looped letters: a trochoid, loops leaning right
            r = 9 + rnd.random() * 4
            for k in range(14):
                a = t + k * (2 * math.pi / 14)
                px = x + 6 * (a - t) + r * math.sin(a) * 0.9 + (y0 - (y0 - r * math.cos(a))) * 0.35
                py = y0 - r * math.cos(a) * (1.4 if rnd.random() < 0.15 else 1.0)
                pts.append((px, py))
            x += 6 * 2 * math.pi + rnd.randint(-2, 3)
            if rnd.random() < 0.25:                                     # a gap between words
                for (a, b) in zip(pts, pts[1:]): d.line([a, b], fill=(26, 34, 70, 230), width=4)
                pts = []
                x += rnd.randint(8, 14)
        for (a, b) in zip(pts, pts[1:]): d.line([a, b], fill=(26, 34, 70, 230), width=4)
        d.line([(x0 + 4, y0 + 22), (x0 + 60, y0 + 22)], fill=(26, 34, 70, 120), width=2) if row == 1 else None
    im = im.filter(ImageFilter.GaussianBlur(0.6))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitSeaHandwriting.png')


def handmirror():
    # round 1345: a round hand mirror of a mirror sea moth's polished silver plates, in a driftwood handle
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([20, 104, 108, 116], fill=(0, 0, 0, 45))
    hd = [(70, 70), (86, 82), (108, 112), (100, 118), (94, 116), (66, 82)]                               # the handle, a flat paddle of driftwood
    d.polygon(hd, fill=(150, 128, 100, 255), outline=OUTLINE)
    d.line(hd + [hd[0]], fill=OUTLINE, width=3)
    d.line([(76, 80), (98, 108)], fill=(186, 166, 136, 255), width=2)
    d.ellipse([96, 108, 104, 116], fill=(120, 100, 76, 255), outline=OUTLINE, width=1)
    d.ellipse([14, 12, 90, 88], fill=(120, 124, 132, 255), outline=OUTLINE, width=4)                    # the rim of plates
    for k in range(10):
        a = k * 2 * math.pi / 10
        x, y = 52 + 33 * math.cos(a), 50 + 33 * math.sin(a)
        d.ellipse([x - 6, y - 5, x + 6, y + 5], fill=(170, 176, 186, 255), outline=(60, 64, 72, 255), width=1)
    d.ellipse([24, 22, 80, 78], fill=(196, 214, 226, 255), outline=OUTLINE, width=3)                    # the glass
    d.polygon([(30, 50), (48, 28), (58, 30), (36, 60)], fill=(240, 248, 252, 255))                       # the shine, upper left
    d.polygon([(42, 66), (64, 40), (68, 44), (46, 70)], fill=(226, 238, 246, 255))
    d.arc([28, 26, 76, 74], 20, 110, fill=(150, 170, 186, 255), width=3)
    im.save(OUT + 'PitHandMirror.png')


def seasonframe():
    # round 1351: the whole season behind glass, a gilt frame on a little stand, red velvet inside, and on it the
    # fourteen programmes in two rows of seven, cream sheets each with a tiny gold mask, the last a ghost-white one
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(52, 100), (76, 100), (88, 122), (40, 122)], fill=(92, 58, 36, 255), outline=OUTLINE)       # the stand
    d.line([(52, 100), (76, 100), (88, 122), (40, 122), (52, 100)], fill=OUTLINE, width=3)
    d.rectangle([6, 22, 122, 104], fill=(206, 164, 64, 255), outline=OUTLINE, width=4)                     # the gilt frame
    d.line([(10, 26), (118, 26)], fill=(246, 214, 120, 255), width=3)
    d.line([(10, 26), (10, 100)], fill=(246, 214, 120, 255), width=3)
    d.rectangle([16, 32, 112, 94], fill=(120, 22, 34, 255), outline=OUTLINE, width=2)                    # the red velvet
    for i in range(14):
        x = 20 + (i % 7) * 13; y = 37 + (i // 7) * 29
        sheet = (236, 240, 244, 255) if i == 13 else (240, 228, 196, 255)
        d.rectangle([x, y, x + 10, y + 24], fill=sheet, outline=OUTLINE, width=1)
        d.ellipse([x + 3, y + 3, x + 7, y + 7], fill=(220, 176, 60, 255))
        for k in range(3):
            d.line([(x + 2, y + 11 + k * 4), (x + 8, y + 11 + k * 4)], fill=(120, 80, 50, 255), width=1)
    d.line([(20, 56), (40, 36)], fill=(255, 255, 255, 90), width=4)                                         # a glint on the glass
    d.line([(20, 66), (50, 36)], fill=(255, 255, 255, 60), width=2)
    im.save(OUT + 'PitSeasonFrame.png')


def theatrereview():
    # round 1352: a soggy folded newspaper, grey newsprint gone wavy, a black masthead, a big headline bar, a little
    # inked picture of a figure bowing on a stage, columns of print, and a damp tide-mark across a corner
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(16, 24), (108, 16), (114, 106), (20, 114)], fill=(222, 220, 206, 255), outline=OUTLINE)   # the sheet
    d.line([(16, 24), (108, 16), (114, 106), (20, 114), (16, 24)], fill=OUTLINE, width=4)
    d.line([(62, 20), (66, 110)], fill=(176, 172, 156, 255), width=2)                                      # the fold
    d.polygon([(24, 30), (104, 23), (105, 33), (25, 40)], fill=(40, 40, 44, 255))                           # the masthead
    for x in range(30, 100, 9):
        d.line([(x, 33), (x + 5, 32)], fill=(222, 220, 206, 255), width=2)
    d.polygon([(26, 46), (102, 40), (102, 48), (26, 54)], fill=(70, 66, 64, 255))                           # the headline
    d.rectangle([28, 60, 58, 88], fill=(198, 194, 178, 255), outline=OUTLINE, width=2)                    # the picture
    d.line([(30, 84), (56, 84)], fill=OUTLINE, width=2)                                                    # the stage
    d.ellipse([39, 64, 46, 71], fill=OUTLINE)                                                              # someone bowing
    d.line([(43, 71), (47, 77), (42, 83)], fill=OUTLINE, width=3)
    d.arc([31, 60, 55, 76], 200, 340, fill=(150, 20, 36, 255), width=2)                                    # the curtain
    for k in range(7):                                                                                     # the print
        y = 60 + k * 6
        d.line([(70, y), (102 - (k % 3) * 4, y - 1)], fill=(110, 108, 104, 255), width=2)
    for k in range(3):
        d.line([(28, 94 + k * 6), (58 - (k % 2) * 5, 94 + k * 6)], fill=(110, 108, 104, 255), width=2)
    d.arc([76, 80, 118, 116], 150, 300, fill=(150, 144, 120, 200), width=3)                                # a damp tide-mark
    d.arc([84, 88, 112, 112], 160, 290, fill=(170, 164, 140, 160), width=2)
    im.save(OUT + 'PitTheatreReview.png')


def signednapkin():
    # round 1357: a white paper napkin folded in a triangle, a little red fish printed in the corner (the sushi bar's),
    # a big looping signature in black ink across it, and a soy-sauce spot
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(14, 30), (114, 30), (64, 112)], fill=(246, 244, 238, 255), outline=OUTLINE)                # the napkin
    d.line([(14, 30), (114, 30), (64, 112), (14, 30)], fill=OUTLINE, width=4)
    d.line([(20, 36), (108, 36)], fill=(214, 210, 200, 255), width=2)                                     # the fold
    d.polygon([(26, 40), (34, 40), (30, 47)], fill=(222, 214, 200, 255))                                  # a light crease
    d.ellipse([82, 40, 96, 48], fill=(196, 52, 48, 255))                                                  # the bar's little fish
    d.polygon([(95, 44), (101, 40), (101, 48)], fill=(196, 52, 48, 255))
    d.arc([28, 50, 44, 68], 100, 420, fill=(24, 24, 30, 255), width=3)                                    # the signature: a big loop,
    d.arc([42, 56, 54, 68], 180, 360, fill=(24, 24, 30, 255), width=3)                                    # and the rest in a scrawl
    d.arc([52, 56, 64, 68], 0, 180, fill=(24, 24, 30, 255), width=3)
    d.arc([62, 56, 74, 68], 180, 360, fill=(24, 24, 30, 255), width=3)
    d.line([(74, 62), (92, 56)], fill=(24, 24, 30, 255), width=3)
    d.line([(40, 74), (84, 70)], fill=(24, 24, 30, 255), width=2)                                         # its underline
    d.ellipse([56, 84, 68, 94], fill=(120, 70, 40, 200))                                                  # a soy-sauce spot
    im.save(OUT + 'PitSignedNapkin.png')


def shellheap():
    # round 1185: only the new midden heap, so the other features are not redrawn
    import os
    folder = OUT + 'Features/ShellHeap/'
    os.makedirs(folder, exist_ok=True)
    for v in range(3):
        _feature('ShellHeap', random.Random(sum(map(ord, 'ShellHeap')) * 7 + v * 131)).resize((128, 128), Image.LANCZOS).save(folder + 'ShellHeap' + chr(ord('A') + v) + '.png')


def candyflossmachine():
    # round 1405: a fairground candyfloss machine, a little from the front: a round steel drum on a red-and-white
    # striped cart with gold trim, a pink cloud being spun in the drum, a stick standing in a pot at the side
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    gold = (222, 184, 80, 255)
    d.rectangle([22, 72, 106, 112], fill=(246, 242, 232, 255), outline=OUTLINE, width=3)                 # the cart
    for k in range(6):
        if k % 2 == 0: d.rectangle([22 + k * 14, 74, 36 + k * 14, 110], fill=(206, 48, 52, 255))
    d.rectangle([22, 72, 106, 112], outline=OUTLINE, width=3)
    d.rectangle([18, 66, 110, 74], fill=gold, outline=OUTLINE, width=2)                                  # the gold rim
    d.ellipse([26, 108, 40, 122], fill=(60, 60, 70, 255), outline=OUTLINE, width=2)                      # two little wheels
    d.ellipse([88, 108, 102, 122], fill=(60, 60, 70, 255), outline=OUTLINE, width=2)
    d.ellipse([28, 40, 100, 72], fill=(190, 196, 206, 255), outline=OUTLINE, width=3)                    # the steel drum
    d.ellipse([34, 44, 94, 64], fill=(120, 126, 138, 255), outline=OUTLINE, width=2)                     # its inside
    rng = random.Random(1405)
    for i in range(22):                                                                                   # the floss, spinning up
        x = rng.uniform(44, 84); y = rng.uniform(26, 52) - abs(x - 64) * -0.2
        r = rng.uniform(7, 11)
        d.ellipse([x - r, y - r, x + r, y + r], fill=(246, 168, 200, 255))
    for i in range(10):
        x = rng.uniform(46, 80); y = rng.uniform(24, 44)
        d.ellipse([x - 4, y - 4, x + 3, y + 2], fill=(255, 214, 230, 255))                               # lit from the upper left
    d.arc([36, 14, 92, 64], 200, 340, fill=(200, 110, 150, 255), width=2)
    d.rectangle([98, 46, 110, 66], fill=(244, 232, 200, 255), outline=OUTLINE, width=2)                  # a pot of sticks
    for k in range(3): d.line([(101 + k * 3, 46), (99 + k * 4, 30)], fill=(214, 190, 140, 255), width=2)
    d.line([(64, 64), (64, 46)], fill=(60, 60, 70, 255), width=3)                                         # the spinner head
    im.save(OUT + 'PitCandyflossMachine.png')


def candyfloss():
    # round 1405: a cloud of pink candyfloss on a wooden stick, lit from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(64, 120), (62, 60)], fill=OUTLINE, width=7)
    d.line([(64, 120), (62, 60)], fill=(214, 190, 140, 255), width=4)
    rng = random.Random(14051)
    blobs = [(rng.uniform(34, 94), rng.uniform(18, 72), rng.uniform(12, 18)) for i in range(16)]
    for x, y, r in blobs: d.ellipse([x - r - 2, y - r - 2, x + r + 2, y + r + 2], fill=OUTLINE)
    for x, y, r in blobs: d.ellipse([x - r, y - r, x + r, y + r], fill=(242, 158, 194, 255))
    for x, y, r in blobs: d.ellipse([x - r * 0.8, y - r * 0.8, x + r * 0.2, y + r * 0.1], fill=(255, 200, 222, 255))
    for i in range(14):
        x = rng.uniform(40, 86); y = rng.uniform(24, 64)
        d.arc([x - 6, y - 4, x + 6, y + 4], 180, 330, fill=(214, 110, 156, 255), width=1)                # the strands
    im.save(OUT + 'PitCandyfloss.png')


def toffeeapple():
    # round 1406: a toffee apple on a stick: a round red berry-apple under a glossy dark-amber shell of toffee,
    # a puddle of toffee set round its foot, a highlight at the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(66, 10), (64, 62)], fill=OUTLINE, width=7)
    d.line([(66, 10), (64, 62)], fill=(214, 190, 140, 255), width=4)                                     # the stick
    d.ellipse([22, 92, 106, 118], fill=(150, 70, 20, 255), outline=OUTLINE, width=3)                     # the set puddle
    d.ellipse([28, 40, 100, 110], fill=(160, 40, 30, 255), outline=OUTLINE, width=4)                     # the apple
    d.ellipse([30, 42, 98, 108], fill=(178, 52, 30, 255))                                                # under the toffee
    d.ellipse([38, 48, 84, 92], fill=(206, 96, 40, 255))
    d.pieslice([28, 40, 100, 110], 20, 160, fill=(130, 34, 24, 255))                                      # its shadowed side
    d.ellipse([28, 40, 100, 110], outline=OUTLINE, width=4)
    d.ellipse([40, 50, 58, 64], fill=(255, 226, 170, 255))                                                # the shine
    d.ellipse([60, 54, 66, 60], fill=(255, 236, 200, 255))
    d.polygon([(46, 104), (52, 104), (49, 114)], fill=(196, 92, 30, 255), outline=OUTLINE)               # a drip
    im.save(OUT + 'PitToffeeApple.png')


def keeperledger():
    # round 1409: the menagerie keeper's ledger, a fat brown account book a little from above, water-stained, with a
    # brass corner, a red ribbon marker hanging out and a paper label on the front with a cage drawn on it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(26, 32), (98, 22), (108, 92), (36, 104)], fill=(236, 226, 196, 255), outline=OUTLINE)    # the page edges
    for k in range(5): d.line([(100 + k, 30 + k * 12), (106, 32 + k * 12)], fill=(190, 176, 140, 255), width=1)
    d.polygon([(20, 28), (94, 18), (104, 88), (30, 100)], fill=(112, 70, 40, 255), outline=OUTLINE)      # the cover
    d.polygon([(20, 28), (34, 26), (44, 98), (30, 100)], fill=(84, 50, 28, 255), outline=OUTLINE)        # the spine
    d.polygon([(24, 32), (30, 31), (32, 40), (26, 41)], fill=(150, 104, 66, 255))                        # lit from the upper left
    d.polygon([(52, 38), (84, 34), (88, 62), (56, 66)], fill=(240, 230, 200, 255), outline=OUTLINE)      # the label
    for k in range(5): d.line([(60 + k * 5, 42 - k * 0.6), (63 + k * 5, 60 - k * 0.6)], fill=(60, 60, 70, 255), width=2)   # a cage
    d.line([(58, 42), (84, 39)], fill=(60, 60, 70, 255), width=2)
    d.polygon([(90, 80), (104, 78), (104, 88), (94, 90)], fill=(222, 184, 80, 255), outline=OUTLINE)     # brass corner
    d.polygon([(70, 96), (76, 95), (78, 118), (73, 112), (68, 118)], fill=(190, 40, 46, 255), outline=OUTLINE)   # ribbon
    d.ellipse([40, 70, 60, 84], fill=(96, 62, 36, 200))                                                    # a water stain
    im.save(OUT + 'PitKeeperLedger.png')


def racingclock():
    # round 1416: a pigeon racing clock, a little from the front: a polished wooden case with a brass-bound round dial
    # on top, the little slot in front where the rubber rings go in, a brass key in its side, and a printed label
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    gold = (222, 184, 80, 255)
    d.rectangle([22, 58, 106, 112], fill=(120, 72, 38, 255), outline=OUTLINE, width=3)                    # the case
    d.polygon([(22, 58), (32, 48), (116, 48), (106, 58)], fill=(150, 96, 52, 255), outline=OUTLINE)      # its top
    d.polygon([(106, 58), (116, 48), (116, 102), (106, 112)], fill=(92, 54, 28, 255), outline=OUTLINE)   # its side
    d.line([(26, 62), (26, 106)], fill=(170, 118, 70, 255), width=2)                                       # lit edge
    d.ellipse([40, 14, 92, 62], fill=gold, outline=OUTLINE, width=3)                                       # the brass bezel
    d.ellipse([46, 20, 86, 56], fill=(246, 240, 222, 255), outline=OUTLINE, width=2)                      # the dial
    for k in range(12):
        a = math.radians(k * 30)
        x0 = 66 + math.sin(a) * 15; y0 = 38 - math.cos(a) * 15
        x1 = 66 + math.sin(a) * 18; y1 = 38 - math.cos(a) * 18
        d.line([(x0, y0), (x1, y1)], fill=OUTLINE, width=2)
    d.line([(66, 38), (66, 26)], fill=OUTLINE, width=3)                                                    # hands
    d.line([(66, 38), (75, 42)], fill=OUTLINE, width=2)
    d.ellipse([50, 24, 58, 30], fill=(255, 255, 255, 255))                                                # glint
    d.rectangle([48, 74, 80, 82], fill=(40, 30, 24, 255), outline=gold, width=2)                          # the ring slot
    d.rectangle([40, 90, 88, 104], fill=(240, 230, 200, 255), outline=OUTLINE, width=2)                   # the label
    d.line([(46, 97), (82, 97)], fill=(90, 80, 70, 255), width=2)
    d.rectangle([112, 70, 122, 76], fill=gold, outline=OUTLINE)                                            # the key
    d.ellipse([118, 64, 126, 82], fill=gold, outline=OUTLINE, width=2)
    im.save(OUT + 'PitRacingClock.png')


def orchardomelette():
    # round 1419: an orchard omelette, folded, golden, on a pale plate a little from above, with chives on it, and at
    # one end of the fold a crack and a tiny pink claw poking out
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([10, 30, 118, 112], fill=(234, 236, 240, 255), outline=OUTLINE, width=3)                    # the plate
    d.ellipse([20, 38, 108, 104], outline=(200, 204, 212, 255), width=2)
    d.pieslice([24, 34, 104, 114], 180, 360, fill=(240, 196, 70, 255), outline=OUTLINE, width=3)          # the fold
    d.chord([24, 60, 104, 88], 0, 180, fill=(214, 160, 50, 255), outline=OUTLINE, width=3)                # its belly
    d.arc([30, 42, 70, 80], 200, 260, fill=(255, 230, 150, 255), width=4)                                  # lit edge
    for x, y in ((44, 56), (58, 50), (70, 58), (84, 54), (52, 66), (78, 66)):
        d.line([(x, y), (x + 6, y - 3)], fill=(70, 140, 60, 255), width=3)                                 # chives
    d.line([(96, 72), (90, 66), (94, 62), (88, 56)], fill=OUTLINE, width=2)                                # a crack
    d.polygon([(96, 64), (106, 56), (110, 60), (102, 66)], fill=(240, 140, 150, 255), outline=OUTLINE)    # a tiny claw
    d.polygon([(106, 56), (112, 52), (110, 58)], fill=(240, 140, 150, 255), outline=OUTLINE)
    im.save(OUT + 'Dishes/OrchardOmelette.png')


def feedingbucket():
    # round 1421: the menagerie keeper's feeding bucket, a battered galvanised pail a little from above, with a wire
    # handle, a dent, a painted red band saying FEED 7, and a meat hook hung over the rim
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(28, 44), (100, 44), (90, 114), (38, 114)], fill=(150, 160, 168, 255), outline=OUTLINE)      # the pail
    d.polygon([(30, 46), (40, 46), (46, 112), (40, 112)], fill=(196, 204, 212, 255))                        # lit side
    d.polygon([(86, 46), (98, 46), (89, 112), (82, 112)], fill=(116, 124, 132, 255))                        # shade
    d.polygon([(28, 44), (100, 44), (90, 114), (38, 114)], outline=OUTLINE)
    d.line([(28, 44), (100, 44)], fill=OUTLINE, width=3)
    d.polygon([(33, 70), (95, 70), (93, 84), (35, 84)], fill=(190, 40, 46, 255), outline=OUTLINE)          # red band
    d.text((48, 71), "FEED 7", fill=(250, 240, 220, 255))
    d.ellipse([28, 36, 100, 54], fill=(90, 50, 44, 255), outline=OUTLINE, width=3)                         # the rim, meat in it
    d.ellipse([40, 40, 62, 50], fill=(170, 70, 70, 255))
    d.ellipse([60, 40, 84, 50], fill=(150, 56, 56, 255))
    d.arc([22, 4, 106, 76], 190, 350, fill=OUTLINE, width=4)                                               # the wire handle
    d.arc([22, 4, 106, 76], 190, 350, fill=(170, 176, 184, 255), width=2)
    d.arc([60, 96, 76, 110], 180, 360, fill=(110, 118, 126, 255), width=3)                                 # a dent
    d.line([(96, 38), (106, 30), (106, 58)], fill=OUTLINE, width=4)                                        # a meat hook
    d.line([(96, 38), (106, 30), (106, 58)], fill=(160, 160, 170, 255), width=2)
    im.save(OUT + 'PitFeedingBucket.png')


def peanuttray():
    # round 1422: the menagerie's peanut-seller's tray, a shallow wooden tray a little from above, on a frayed neck strap,
    # a striped front board with a paper label saying PEANUTS, and twists of paper bags in it, and loose nuts
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(22, 58), (40, 10), (88, 10), (106, 58)], fill=OUTLINE, width=6)                               # the strap
    d.line([(22, 58), (40, 10), (88, 10), (106, 58)], fill=(150, 110, 70, 255), width=3)
    d.polygon([(14, 56), (114, 56), (120, 96), (8, 96)], fill=(176, 124, 74, 255), outline=OUTLINE)        # tray floor
    d.polygon([(14, 56), (114, 56), (112, 62), (16, 62)], fill=(206, 156, 100, 255))                        # back lip lit
    d.polygon([(8, 96), (120, 96), (118, 116), (10, 116)], fill=(140, 92, 50, 255), outline=OUTLINE)       # front board
    for k in range(7):                                                                                     # stripes
        x = 12 + k * 15
        d.polygon([(x, 98), (x + 8, 98), (x + 8, 114), (x, 114)], fill=(200, 44, 48, 255) if k % 2 == 0 else (244, 232, 206, 255))
    d.polygon([(8, 96), (120, 96), (118, 116), (10, 116)], outline=OUTLINE)
    d.rectangle([34, 100, 94, 112], fill=(244, 232, 206, 255), outline=OUTLINE)
    d.text((42, 101), "PEANUTS", fill=(150, 30, 34, 255))
    for (x, y) in ((22, 64), (46, 62), (70, 64)):                                                          # paper twists
        d.polygon([(x, y + 26), (x + 6, y), (x + 16, y), (x + 22, y + 26)], fill=(232, 220, 186, 255), outline=OUTLINE)
        d.polygon([(x + 6, y), (x + 11, y - 6), (x + 16, y)], fill=(212, 198, 160, 255), outline=OUTLINE)
        d.line([(x + 8, y + 6), (x + 6, y + 22)], fill=(250, 244, 226, 255), width=2)
    for (x, y) in ((96, 70), (104, 78), (92, 82), (100, 88), (86, 74)):                                     # loose nuts
        d.ellipse([x - 5, y - 3, x + 5, y + 3], fill=(214, 172, 112, 255), outline=OUTLINE)
        d.line([(x, y - 2), (x, y + 2)], fill=(170, 126, 76, 255), width=1)
    im.save(OUT + 'PitPeanutTray.png')


def mermaidcomb():
    # round 1423: the mermaid's comb, a pearly shell comb seen flat and a little tilted: a fan-shaped back like a scallop,
    # cream shading to pink with fine ridges, a row of long teeth below, a pearl set in the middle and green weed caught in the teeth
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for k in range(13):                                                                                    # the teeth
        x = 22 + k * 7
        d.polygon([(x, 66), (x + 5, 66), (x + 4, 110), (x + 1, 110)], fill=(236, 220, 212, 255), outline=OUTLINE)
    d.pieslice([16, 16, 112, 116], 180, 360, fill=(240, 214, 206, 255), outline=OUTLINE, width=4)          # the scallop back
    d.pieslice([26, 26, 102, 106], 185, 355, fill=(244, 196, 196, 255))
    import math
    for a in range(192, 352, 16):                                                                          # ridges
        r = math.radians(a)
        d.line([(64, 66), (64 + 46 * math.cos(r), 66 + 48 * math.sin(r))], fill=(214, 160, 164, 255), width=2)
    d.line([(16, 66), (112, 66)], fill=OUTLINE, width=4)
    d.arc([22, 22, 106, 110], 200, 250, fill=(255, 248, 244, 255), width=3)                               # light upper left
    d.ellipse([56, 44, 72, 60], fill=(236, 240, 244, 255), outline=OUTLINE, width=2)                       # the pearl
    d.ellipse([59, 47, 64, 52], fill=(255, 255, 255, 255))
    d.line([(36, 84), (44, 100), (40, 116)], fill=(70, 150, 100, 255), width=3)                            # weed in the teeth
    d.line([(84, 80), (80, 96), (88, 112)], fill=(70, 150, 100, 255), width=3)
    im.save(OUT + 'PitMermaidComb.png')


def bumperplate():
    # round 1429: the dodgem plate, a whole dodgem porcupinefish puffed round as a ball, cherry red with chrome-silver
    # spots and its spines standing, served on a plate with a rubber bumper ring round the rim, motion lines behind it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([14, 54, 114, 116], fill=(40, 40, 44, 255), outline=OUTLINE, width=3)                       # rubber bumper rim
    d.ellipse([22, 60, 106, 110], fill=(234, 236, 240, 255), outline=OUTLINE, width=2)                    # the plate
    import math
    cx, cy, r = 64, 64, 30
    for a in range(0, 360, 24):                                                                            # spines
        t = math.radians(a)
        d.line([(cx + r * math.cos(t), cy + r * math.sin(t)), (cx + (r + 9) * math.cos(t), cy + (r + 9) * math.sin(t))], fill=OUTLINE, width=3)
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(206, 34, 44, 255), outline=OUTLINE, width=3)          # the puffed fish
    d.ellipse([cx - r + 6, cy - r + 6, cx + 4, cy + 2], fill=(236, 80, 86, 255))                           # light upper left
    for (x, y) in ((50, 72), (74, 78), (82, 58), (60, 86), (44, 56)):                                       # chrome spots
        d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=(222, 226, 232, 255), outline=(150, 156, 166, 255))
    d.ellipse([70, 46, 84, 60], fill=(255, 255, 255, 255), outline=OUTLINE, width=2)                       # big round eye
    d.ellipse([75, 50, 81, 56], fill=OUTLINE)
    d.ellipse([88, 62, 96, 70], fill=(160, 20, 30, 255), outline=OUTLINE, width=2)                         # pursed mouth
    for k in range(3):                                                                                     # bump lines
        y = 50 + k * 12
        d.line([(4, y), (18, y + 2)], fill=(250, 250, 250, 255), width=3)
    im.save(OUT + 'Dishes/BumperPlate.png')


def taillamp():
    # round 1433: the tail-lamp glowworm's lamp, the little red lantern at the end of its tail, gone hard as glass: a
    # railway tail lamp in miniature, a round red lens in a blackened brass rim, a carrying hoop on top, a soft red halo
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for r, a in ((50, 40), (40, 70), (32, 110)):                                                           # red halo
        d.ellipse([64 - r, 72 - r, 64 + r, 72 + r], fill=(240, 60, 50, a))
    d.arc([46, 10, 82, 50], 180, 360, fill=OUTLINE, width=6)                                               # carrying hoop
    d.arc([46, 10, 82, 50], 180, 360, fill=(110, 96, 70, 255), width=3)
    d.rounded_rectangle([36, 30, 92, 112], radius=12, fill=(60, 52, 44, 255), outline=OUTLINE, width=3)    # the body
    d.ellipse([40, 46, 88, 94], fill=(150, 120, 60, 255), outline=OUTLINE, width=3)                        # brass rim
    d.ellipse([46, 52, 82, 88], fill=(214, 30, 36, 255), outline=OUTLINE, width=2)                         # red lens
    d.ellipse([52, 58, 70, 74], fill=(255, 120, 110, 255))                                                 # lit upper left
    d.ellipse([55, 60, 62, 67], fill=(255, 220, 210, 255))
    d.line([(40, 104), (88, 104)], fill=(90, 80, 66, 255), width=2)
    im.save(OUT + 'PitTailLamp.png')


def fogjar():
    # round 1439: a jar of the drowned lighthouse's fog: a squat clear glass jar a little from above, a cork in it tied
    # down with string, full of thick white fog curling against the glass, a paper label with a little lighthouse on it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([28, 34, 100, 116], radius=16, fill=(200, 214, 222, 120), outline=OUTLINE, width=3)  # glass
    for (x, y, r) in ((48, 60, 16), (74, 56, 18), (60, 80, 20), (84, 86, 14), (44, 96, 14), (70, 102, 12)):   # fog
        d.ellipse([x - r, y - r, x + r, y + r], fill=(244, 246, 248, 220))
    d.arc([40, 64, 72, 92], 200, 340, fill=(214, 222, 228, 255), width=3)                                     # curls
    d.arc([62, 84, 94, 110], 20, 160, fill=(214, 222, 228, 255), width=3)
    d.rounded_rectangle([28, 34, 100, 116], radius=16, outline=OUTLINE, width=3)
    d.line([(36, 44), (36, 100)], fill=(255, 255, 255, 200), width=4)                                       # glint upper left
    d.rectangle([40, 18, 88, 36], fill=(176, 130, 80, 255), outline=OUTLINE, width=3)                        # cork
    d.line([(40, 30), (88, 30)], fill=(120, 90, 60, 255), width=2)                                           # string
    d.rectangle([48, 70, 80, 98], fill=(236, 226, 196, 255), outline=OUTLINE, width=2)                       # label
    d.polygon([(61, 94), (67, 94), (66, 78), (62, 78)], fill=(200, 50, 50, 255))                             # little lighthouse
    d.rectangle([61, 74, 67, 78], fill=(250, 220, 100, 255))
    im.save(OUT + 'PitFogJar.png')


def cafefreezer():
    # round 1451: the lido cafe's chest freezer, three-quarter on from above: a white enamel box with rounded corners,
    # the lid a little lighter, a chrome handle, a red-and-cream ICES panel on the front, frost round the lid seal
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    white, shade, lid = (226, 232, 236, 255), (178, 188, 198, 255), (242, 246, 248, 255)
    d.rounded_rectangle([14, 46, 114, 116], 8, fill=shade, outline=OUTLINE, width=4)                   # the body, front
    d.rounded_rectangle([14, 20, 114, 58], 8, fill=lid, outline=OUTLINE, width=4)                      # the lid, top
    d.line([(20, 58), (108, 58)], fill=(200, 230, 246, 255), width=3)                                  # frost at the seal
    for x in range(24, 106, 9):
        d.line([(x, 58), (x + 3, 63)], fill=(214, 238, 250, 255), width=2)
    d.rounded_rectangle([50, 52, 78, 60], 3, fill=(200, 204, 210, 255), outline=OUTLINE, width=2)     # the handle
    d.line([(53, 54), (75, 54)], fill=(250, 250, 252, 255), width=1)
    d.rectangle([30, 70, 98, 102], fill=(204, 56, 50, 255), outline=OUTLINE, width=3)                 # the ICES panel
    d.rectangle([36, 76, 92, 96], fill=(240, 226, 196, 255))
    for i, ch in enumerate('ICES'):                                                                   # blocky letters
        x0 = 40 + i * 13
        if ch == 'I': d.rectangle([x0 + 3, 79, x0 + 6, 93], fill=(204, 56, 50, 255))
        elif ch == 'C':
            d.rectangle([x0, 79, x0 + 9, 82], fill=(204, 56, 50, 255)); d.rectangle([x0, 79, x0 + 3, 93], fill=(204, 56, 50, 255)); d.rectangle([x0, 90, x0 + 9, 93], fill=(204, 56, 50, 255))
        elif ch == 'E':
            d.rectangle([x0, 79, x0 + 3, 93], fill=(204, 56, 50, 255))
            for y in (79, 85, 90): d.rectangle([x0, y, x0 + 9, y + 3], fill=(204, 56, 50, 255))
        else:
            for y in (79, 85, 90): d.rectangle([x0, y, x0 + 9, y + 3], fill=(204, 56, 50, 255))
            d.rectangle([x0, 79, x0 + 3, 87], fill=(204, 56, 50, 255)); d.rectangle([x0 + 6, 85, x0 + 9, 93], fill=(204, 56, 50, 255))
    d.line([(22, 26), (70, 26)], fill=(255, 255, 255, 255), width=3)                                  # light, upper left
    d.line([(18, 50), (18, 108)], fill=(214, 222, 230, 255), width=2)
    im.save(OUT + 'PitCafeFreezer.png')


def eelbar():
    # round 1459: a bars eel gone stiff as iron, dried straight: a long thin dark bar of a fish, laid on the slant,
    # with a blunt head and a tiny pale eye at the top end, faint rings down it like rust on a cage bar
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    a, b = (26, 106), (104, 20)
    d.polygon([(a[0] - 2, a[1] - 4), (a[0] - 14, a[1] + 4), (a[0] - 10, a[1] + 12), (a[0] + 4, a[1] + 4)], fill=(62, 66, 72, 255), outline=OUTLINE)  # the tail, a flat paddle
    d.line([a, b], fill=OUTLINE, width=17)
    d.line([a, b], fill=(62, 66, 72, 255), width=11)
    d.line([(a[0] - 2, a[1] - 4), (b[0] - 4, b[1] - 2)], fill=(120, 126, 134, 255), width=3)           # light, upper left
    for k in range(1, 9):                                                                              # rust rings
        t = k / 9.0
        x, y = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
        d.line([(x - 5, y - 4), (x + 5, y + 4)], fill=(120, 74, 44, 255), width=2)
    d.ellipse([b[0] - 9, b[1] - 9, b[0] + 9, b[1] + 9], fill=(62, 66, 72, 255), outline=OUTLINE, width=3)  # the head
    d.ellipse([b[0] - 2, b[1] - 5, b[0] + 3, b[1]], fill=(230, 226, 200, 255))                         # the eye
    im.save(OUT + 'PitEelBar.png')


def escapeink():
    # round 1460: the escapologist's ink: a little round-shouldered inkwell of dark glass, a stopper, a drip of
    # purple-black ink down one side, and on the label a tiny octopus with a padlock open in one arm
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([22, 44, 106, 118], fill=(48, 34, 66, 255), outline=OUTLINE, width=4)                     # the bottle
    d.rectangle([48, 26, 80, 52], fill=(48, 34, 66, 255), outline=OUTLINE, width=3)                     # the neck
    d.rectangle([44, 14, 84, 30], fill=(150, 104, 64, 255), outline=OUTLINE, width=3)                   # the stopper
    d.arc([30, 52, 70, 100], 150, 250, fill=(126, 104, 160, 255), width=5)                              # glint, upper left
    d.line([(80, 52), (84, 66), (82, 78)], fill=(30, 18, 44, 255), width=5)                             # the drip
    d.ellipse([78, 76, 88, 86], fill=(30, 18, 44, 255))
    d.rounded_rectangle([40, 70, 88, 102], 4, fill=(236, 226, 196, 255), outline=OUTLINE, width=2)     # the label
    d.ellipse([56, 74, 70, 86], fill=(196, 80, 90, 255))                                                # tiny octopus
    for x0 in (57, 61, 65, 69):
        d.line([(x0, 85), (x0 - 2 + (x0 % 3), 96)], fill=(196, 80, 90, 255), width=2)
    d.arc([72, 82, 82, 92], 180, 360, fill=(120, 110, 90, 255), width=2)                                # an open padlock
    d.rectangle([72, 88, 82, 96], fill=(214, 180, 90, 255))
    im.save(OUT + 'PitEscapeInk.png')


def coinbox():
    # round 1463: the turnstile's coin box: a squat iron box three-quarter on, rust-brown with orange flecks, a brass
    # coin slot on top, a little hinged door on the front hanging open, and silver coins showing inside
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    iron, rust, top = (96, 70, 56, 255), (150, 86, 48, 255), (124, 96, 78, 255)
    d.polygon([(20, 46), (72, 30), (108, 44), (56, 62)], fill=top, outline=OUTLINE)                    # the lid
    d.polygon([(20, 46), (56, 62), (56, 112), (20, 96)], fill=iron, outline=OUTLINE)                  # left face
    d.polygon([(56, 62), (108, 44), (108, 94), (56, 112)], fill=(80, 58, 46, 255), outline=OUTLINE)   # right face
    d.line([(20, 46), (56, 62), (108, 44)], fill=OUTLINE, width=3)
    d.polygon([(54, 40), (74, 34), (78, 36), (58, 42)], fill=(214, 180, 90, 255), outline=OUTLINE)    # the slot
    for (x, y) in ((28, 70), (44, 88), (34, 100), (92, 58), (100, 80), (66, 98)):                      # rust flecks
        d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=rust)
    d.polygon([(66, 70), (96, 60), (96, 86), (66, 96)], fill=(30, 24, 22, 255), outline=OUTLINE)     # the open door
    for (x, y) in ((74, 86), (82, 82), (88, 78), (78, 78)):                                             # silver inside
        d.ellipse([x - 5, y - 3, x + 5, y + 3], fill=(214, 220, 226, 255), outline=OUTLINE)
    d.polygon([(96, 60), (112, 66), (112, 92), (96, 86)], fill=iron, outline=OUTLINE)                  # the door, swung
    d.line([(24, 50), (52, 62)], fill=(170, 140, 118, 255), width=2)                                   # light, upper left
    im.save(OUT + 'PitCoinBox.png')


def galagoldcup():
    # round 1466: the second gala's cup, gold, taller, on a green marble plinth, with a lid topped by a little diving
    # figure, a red ribbon, and a seal's whisker-dent on one side (the rival team)
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    gold, shade, hi = (232, 190, 80, 255), (176, 132, 44, 255), (255, 240, 170, 255)
    d.rectangle([34, 104, 94, 122], fill=(40, 96, 70, 255), outline=OUTLINE, width=4)                    # the plinth
    d.line([(40, 110), (60, 116), (78, 108)], fill=(120, 170, 140, 255), width=2)                        # marble vein
    d.rectangle([46, 94, 82, 106], fill=shade, outline=OUTLINE, width=3)                                 # the foot
    d.rectangle([58, 78, 70, 96], fill=gold, outline=OUTLINE, width=3)                                   # the stem
    for side in (-1, 1):                                                                                  # the handles
        cx = 64 + side * 34
        d.arc([cx - 14, 34, cx + 14, 68], 90 if side > 0 else 270, 270 if side > 0 else 90, fill=OUTLINE, width=9)
        d.arc([cx - 14, 34, cx + 14, 68], 90 if side > 0 else 270, 270 if side > 0 else 90, fill=gold, width=4)
    d.polygon([(34, 28), (94, 28), (86, 64), (74, 78), (54, 78), (42, 64)], fill=gold, outline=OUTLINE)   # the bowl
    d.polygon([(38, 28), (90, 28), (80, 18), (48, 18)], fill=shade, outline=OUTLINE)                       # the lid
    d.line([(64, 18), (64, 8)], fill=OUTLINE, width=4)                                                    # the diver on top
    d.ellipse([60, 2, 68, 10], fill=gold, outline=OUTLINE, width=2)
    d.line([(58, 12), (70, 12)], fill=OUTLINE, width=3)
    d.rectangle([40, 42, 88, 52], fill=shade)                                                             # the band
    for k in range(6): d.line([(44 + k * 7, 46), (48 + k * 7, 46)], fill=(120, 90, 30, 255), width=2)
    d.polygon([(42, 32), (50, 32), (54, 66), (48, 66)], fill=hi)                                          # the shine
    d.polygon([(60, 80), (68, 80), (74, 102), (64, 96), (54, 102)], fill=(200, 50, 50, 255), outline=OUTLINE)  # a red ribbon
    im.save(OUT + 'PitGalaGoldCup.png')

if __name__ == '__main__':
    names = sys.argv[1:] or [n for n in ('world', 'world_icon', 'dive_down', 'dive_up', 'hole', 'gear', 'plants', 'pit_bar', 'features', 'eggs', 'caviar', 'bottle', 'picklejar', 'salt', 'saltbake', 'wishcoin', 'flakes', 'curatorlabel', 'tankkey', 'lostthing', 'claimticket', 'ticketstub', 'leftbehind', 'bathsalts', 'hotspring', 'bathtoken', 'bouquet', 'greasepaint', 'programme', 'starchart', 'astronomereye', 'starlamp', 'moonshell', 'greatstarchart', 'drownedblanket', 'nursemaidwhiskers', 'nightlightshell', 'rattle', 'toyboat', 'drownedletter', 'ownletter', 'postmastershell', 'postbox', 'intervalice', 'mailbag', 'stamp', 'stampframe', 'goldfish', 'calliopepipe', 'steamorgan', 'candyflossmachine', 'candyfloss', 'toffeeapple', 'goldfishbowl', 'fairticket', 'platformticket', 'seasonticket', 'souvenirglobe', 'evercoal', 'losttrunk', 'linemap', 'keeperlog', 'lensglass', 'falselight', 'lighthouselamp', 'wicklight', 'keepertelescope', 'lifeguardwhistle', 'deckchair', 'galacup', 'present', 'floorwalkerbadge', 'hatbox', 'till', 'neverglobe', 'moonpiece', 'projectorlens', 'masquerademask', 'chandelierdrops', 'wallflowercard', 'gramophone', 'sockdrawer', 'warmtowel', 'laundrybasket', 'schoolreport', 'rosette', 'leaversbook', 'seedtray', 'sunflowerseeds', 'wateringcan', 'icestub', 'popcornbox', 'filmreel', 'homeprojector', 'teddy', 'luckymarble', 'toyshopmusicbox', 'drownedloaf', 'bakersroll', 'cakeslice', 'stickybun', 'sourdoughcrock', 'photograph', 'framedportrait', 'studiocamera', 'roomkey', 'pillowchocolate', 'servicebell', 'rinkskates', 'speedbadge', 'mirrorball', 'icecream', 'sodafountain', 'lollipop', 'barberpole', 'remedy', 'carboy', 'homedummy', 'sheetmusic', 'homebandstand', 'hometelephone', 'homepress', 'homefigure', 'homefirebell', 'homekeys', 'homeskittles', 'homenightlamp', 'homebarometer', 'hometownclock', 'homepumpglobe', 'homeshipinbottle', 'homecorndolly', 'homehandprintjug', 'homehorseshoe', 'hometankard', 'homecheesedome', 'homegatebell', 'homelittleskep', 'homelockhorn', 'decompressionchamber', 'menagerieboard', 'jumbobroom', 'keeperkeys', 'keeperledger', 'racingclock', 'orchardomelette', 'feedingbucket', 'peanuttray', 'mermaidcomb', 'bumperplate', 'taillamp', 'fogjar', 'cafefreezer', 'eelbar', 'escapeink', 'coinbox', 'galagoldcup', 'mermaidscale', 'paradedrum', 'footlightshell', 'footlight', 'pocketwatch', 'hourglasssand', 'hourglass', 'ticktimer', 'cog', 'musicbox', 'pitfossil', 'pitglass', 'pitglasshelmet', 'shellheap', 'geyser', 'tether', 'ropeladder', 'buddy', 'weightedboots', 'heatedstone', 'divemeals', 'stuffedcoelacanth', 'prismsand', 'prismwindow', 'sunglass', 'crystalcase', 'lumentank', 'logshelf', 'banknotebook', 'gearbench', 'pitink', 'ventpaste', 'floatlamp', 'pearledfish', 'trophyshelf', 'bountyboard', 'kettleeggs', 'bookwormskin', 'stonecarpstatue', 'bonemound', 'fishmount', 'stingwash', 'shrimpsponge', 'inkmark', 'smallfall', 'cookiescar', 'catchboard', 'choirbaton', 'lettersbook', 'paleladle', 'strangercoin', 'lostfound', 'ghostbulb', 'ghostlight', 'bogeytooth', 'lostumbrella', 'graveflowers', 'matronsoap', 'barnaclemobile', 'seahandwriting', 'handmirror', 'seasonframe', 'theatrereview', 'signednapkin', 'keeperfang', 'megtooth', 'nautilusshell', 'ammoniteshell', 'orthoconeshell', 'pitflare', 'newthide', 'prowlertooth', 'toothnecklace', 'diverlamp', 'baitline', 'dishes', 'imagine_icon', 'checkpoint_dishes', 'pitlog_icon')]
    for n in names: globals()[n]()
