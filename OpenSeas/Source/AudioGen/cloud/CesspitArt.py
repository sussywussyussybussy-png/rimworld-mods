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

if __name__ == '__main__':
    names = sys.argv[1:] or [n for n in ('world', 'world_icon', 'dive_down', 'dive_up', 'hole', 'gear', 'plants', 'pit_bar')]
    for n in names: globals()[n]()
