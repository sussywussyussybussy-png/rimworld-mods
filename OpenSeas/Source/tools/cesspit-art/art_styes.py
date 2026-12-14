# Round 387 of the perfect cesspit: styes on the open eye's lids (Graphic_Random, 128x128).
#   LidStyes/LidStyes{A,B,C}.png  red swollen lumps on the bare skin of the lids, each with a flush of angry red
#                                 round it, a shine on the dome and a yellow head of pus come up at the top; one with
#                                 a little one beside it, one burst and crusted over.
#   python art_styes.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S


def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def flush(im, cx, cy, r):
    # the angry red round it, fading out into the skin
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(lay)
    for k in range(12, 0, -1):
        rr = r * (1 + k * 0.09)
        a = int(14 + (12 - k) * 6)
        d.ellipse([(cx - rr) * S, (cy - rr * 0.86) * S, (cx + rr) * S, (cy + rr * 0.86) * S], fill=(196, 58, 52, a))
    lay = lay.filter(ImageFilter.GaussianBlur(3 * S))
    im.alpha_composite(lay)


def dome(im, cx, cy, r, head=True, burst=False, seed=0):
    rnd = random.Random(seed)
    px = im.load()
    # shadow under it, to the lower right
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse([(cx - r + 2) * S, (cy - r * 0.8 + 4) * S, (cx + r + 4) * S, (cy + r * 0.8 + 5) * S], fill=(70, 20, 20, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    px = im.load()
    base = (214, 96, 84)
    top = (236, 150, 128)
    edge = (206, 128, 110)
    hx, hy = cx - r * 0.12, cy - r * 0.2          # where the head comes up
    for y in range(int((cy - r) * S), int((cy + r) * S) + 1):
        for x in range(int((cx - r) * S), int((cx + r) * S) + 1):
            dx = (x / S - cx) / r
            dy = (y / S - cy) / (r * 0.84)
            q = dx * dx + dy * dy
            if q > 1: continue
            z = math.sqrt(1 - q)
            # light from the upper left
            lit = max(0.0, (-dx * 0.5 - dy * 0.6 + z * 0.62))
            c = lerp(edge, base, z * 2.2 - 0.25)
            c = lerp(c, top, lit - 0.25)
            a = 255 if q < 0.9 else int(255 * (1 - q) / 0.1)
            # a few pores and the tight shine of stretched skin
            if rnd.random() < 0.0012 * S: c = lerp(c, (120, 40, 40), 0.6)
            sd = math.hypot(dx + 0.42, dy + 0.5)
            if sd < 0.22: c = lerp(c, (255, 240, 232), (0.22 - sd) * 7)
            hd = math.hypot((x / S - hx) / (r * 0.36), (y / S - hy) / (r * 0.32))
            if head and not burst and hd < 1:
                # the head: yellow-white, with a darker yellow ring and its own little shine
                c = lerp((250, 236, 170), (218, 176, 74), hd ** 2)
                if hd < 0.35 and (x / S - hx) < 0 and (y / S - hy) < 0: c = lerp(c, (255, 252, 236), 0.8)
            if burst and hd < 1.15:
                # burst: a crater, crusted yellow-brown, a weep of clear stuff gone tacky
                if hd < 0.75:
                    c = lerp((150, 98, 40), (206, 160, 70), (1 - hd) * 1.2)
                    if rnd.random() < 0.08: c = lerp(c, (120, 70, 30), 0.7)
                else:
                    c = lerp(c, (128, 40, 36), (1.15 - hd) * 2.2)
            o = px[x, y]
            na = a / 255.0
            px[x, y] = (int(o[0] * (1 - na) + c[0] * na), int(o[1] * (1 - na) + c[1] * na), int(o[2] * (1 - na) + c[2] * na), max(o[3], a))


def hairs(d, rnd, cx, cy, r, n):
    # fine lid hairs round it, flattened by the swelling
    for i in range(n):
        ang = rnd.uniform(0, 6.283)
        rr = r * rnd.uniform(1.05, 1.5)
        x, y = cx + math.cos(ang) * rr, cy + math.sin(ang) * rr * 0.86
        h = ang + rnd.uniform(-0.5, 0.5)
        L = rnd.uniform(3, 6)
        d.line([(x * S, y * S), ((x + math.cos(h) * L) * S, (y + math.sin(h) * L) * S)], fill=(92, 56, 46, 170), width=int(0.9 * S))


def stye(name, specs, seed):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    for (cx, cy, r, head, burst) in specs: flush(im, cx, cy, r)
    d = ImageDraw.Draw(im)
    for (cx, cy, r, head, burst) in specs: hairs(d, rnd, cx, cy, r, int(r * 0.9))
    for i, (cx, cy, r, head, burst) in enumerate(specs): dome(im, cx, cy, r, head, burst, seed + i)
    if any(s[4] for s in specs):
        # the weep run down from the burst one, dried to a glaze, and flakes of crust round the crater
        cx, cy, r, h, b = [s for s in specs if s[4]][0]
        lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
        d = ImageDraw.Draw(lay)
        pts = [(cx - 3, cy + r * 0.2), (cx + 4, cy + r * 0.2), (cx + 6, cy + r + 4), (cx + 8, cy + r + 10),
               (cx + 4, cy + r + 13), (cx + 1, cy + r + 9), (cx - 1, cy + r + 2)]
        d.polygon([(x * S, y * S) for x, y in pts], fill=(226, 190, 100, 150))
        d.line([((cx + 3) * S, (cy + r) * S), ((cx + 5) * S, (cy + r + 9) * S)], fill=(255, 244, 200, 170), width=int(1.2 * S))
        im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.6 * S)))
        d = ImageDraw.Draw(im)
        for i in range(9):
            ang = rnd.uniform(0, 6.283); rr = r * rnd.uniform(0.3, 0.55)
            x, y = cx - r * 0.12 + math.cos(ang) * rr, cy - r * 0.2 + math.sin(ang) * rr * 0.8
            q = rnd.uniform(1.2, 2.4)
            d.polygon([((x - q) * S, y * S), (x * S, (y - q) * S), ((x + q) * S, (y + q * 0.4) * S)], fill=(176, 120, 52, 230))
    save(im, 'LidStyes', name)


stye('LidStyesA', [(64, 62, 26, True, False)], 3)
stye('LidStyesB', [(56, 58, 22, True, False), (90, 84, 11, True, False), (34, 92, 7, False, False)], 8)
stye('LidStyesC', [(66, 58, 23, False, True), (36, 86, 9, True, False)], 15)
