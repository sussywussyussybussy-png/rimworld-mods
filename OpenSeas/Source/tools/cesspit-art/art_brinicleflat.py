# Round 444 of the perfect cesspit: the brinicle field's open flat and white ice (PitPlacesG.cs, the end of BrinicleLayout).
#   PancakeIce A/B/C    on the salt flat, where slush froze in the swell before the flat set: round plates of pancake
#                       ice jostled together, each with a raised white rim where it knocked against its neighbours,
#                       grey slush frozen in the gaps
#   SealHoles A/B/C     on the white ice, a seal's breathing hole kept open all winter by sawing at the ice with its
#                       teeth: a round of black water in a scraped cone of ice, the tooth grooves all round the rim,
#                       frozen spray; in one a whiskered nose is up in it, breathing
#   128x128 each, drawn at 4x and brought down.
#   python art_brinicleflat.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (28, 26, 24, 255)
def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blurred(im, fn, r):
    lay = new(); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def shadow(im, cx, cy, rx, ry, a=110):
    blurred(im, lambda d: d.ellipse(sc([(cx - rx + 2, cy - ry + 3), (cx + rx + 2, cy + ry + 3)]), fill=(30, 26, 18, a)), 2)


def spline(ps, n=10):
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out


def ribbon(pts, w0, w1):
    top, bot = [], []
    n = len(pts)
    for i in range(n):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        t = i / max(1, n - 1); w = (w0 + (w1 - w0) * t) / 2
        top.append((pts[i][0] - nx * w, pts[i][1] - ny * w)); bot.append((pts[i][0] + nx * w, pts[i][1] + ny * w))
    return top + bot[::-1]





def blurred_on(im, fn, r, bg):
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))



INK = (30, 24, 24, 255)


def plate(im, cx, cy, r, rng, tint):
    # one pancake: a slightly lumpy round with a raised rim and a grey-white face
    pts = []
    for k in range(28):
        a = k / 28 * 2 * math.pi
        rr = r * (1 + 0.06 * math.sin(a * 3 + rng.uniform(0, 6)) + rng.uniform(-0.03, 0.03))
        pts.append((cx + rr * math.cos(a), cy + rr * 0.92 * math.sin(a)))
    shadow(im, cx, cy, r, r * 0.92, 70)
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(pts), fill=(236, 242, 246, 255))
    inner = [(cx + (x - cx) * 0.8, cy + (y - cy) * 0.8) for x, y in pts]
    face = new(); ImageDraw.Draw(face).polygon(sc(inner), fill=tint + (255,))
    lay.alpha_composite(face.filter(ImageFilter.GaussianBlur(1.2 * S)))
    # slush streaks on the face
    for _ in range(0):
        a = rng.uniform(0, 6.28); rr = rng.uniform(0, r * 0.5)
        x, y = cx + rr * math.cos(a), cy + rr * math.sin(a)
        d2 = ImageDraw.Draw(lay)
        d2.ellipse(sc([(x - 1.6, y - 1.0), (x + 1.6, y + 1.0)]), fill=(214, 222, 230, 110))
    # rim: lit edge on the top left, shade bottom right
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    ring = ImageChops.subtract(m, m.filter(ImageFilter.MinFilter(int(1.6 * S) * 2 + 1)))
    hl = new(); ImageDraw.Draw(hl).rectangle([0, 0, W, W], fill=(255, 255, 255, 255)); hl.putalpha(ImageChops.multiply(ring, Image.new('L', (W, W), 200)))
    lay.alpha_composite(hl)
    out = Image.new('L', (W, W), 0); ImageDraw.Draw(out).polygon(sc(pts), outline=255, width=int(0.8 * S))
    ol = new(); ImageDraw.Draw(ol).rectangle([0, 0, W, W], fill=(110, 124, 136, 255)); ol.putalpha(out)
    lay.alpha_composite(ol)
    lay.putalpha(ImageChops.multiply(lay.getchannel('A'), m))
    im.alpha_composite(lay)


def pancakes(seed):
    rng = random.Random(seed)
    im = new()
    # the frozen slush the plates sit in
    blurred(im, lambda d: [d.ellipse(sc([(64 + rng.uniform(-22, 22) - 22, 64 + rng.uniform(-22, 22) - 18), (64 + rng.uniform(-22, 22) + 22, 64 + rng.uniform(-22, 22) + 18)]), fill=(178, 190, 198, 150)) for _ in range(5)], 3)
    placed = []
    for t in range(200):
        if len(placed) >= 9: break
        r = rng.uniform(9, 14)
        x, y = rng.uniform(30, 98), rng.uniform(32, 96)
        if any(math.hypot(x - a, y - b) < (r + c) * 0.8 for a, b, c in placed): continue
        placed.append((x, y, r))
    placed.sort(key=lambda q: q[1])
    for x, y, r in placed:
        plate(im, x, y, r, rng, lerp((214, 224, 232), (196, 210, 222), rng.random()))
    return im


def blob(cx, cy, r, ry, rng, n=24, j=0.18):
    pts = []
    ph = [rng.uniform(0, 6.28) for _ in range(3)]
    for k in range(n):
        a = k / n * 2 * math.pi
        rr = 1 + j * (0.5 * math.sin(a * 2 + ph[0]) + 0.3 * math.sin(a * 3 + ph[1]) + 0.2 * math.sin(a * 5 + ph[2]))
        pts.append((cx + r * rr * math.cos(a), cy + ry * rr * math.sin(a)))
    return pts


def sealhole(seed, nose):
    rng = random.Random(seed)
    im = new()
    cx, cy = 60 + rng.uniform(-4, 4), 62 + rng.uniform(-4, 4)
    ang = rng.uniform(0, 6.28)
    # the seal's slide: a smooth worn groove out from the hole across the ice, where it hauls out
    tr = [(cx + math.cos(ang) * t + math.sin(t * 0.08) * 3 * -math.sin(ang), cy + math.sin(ang) * t + math.sin(t * 0.08) * 3 * math.cos(ang)) for t in range(6, 58, 4)]
    # (no slide drawn: at this size it read as a handle) pressure cracks out from the mound instead
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(6):
        a = k / 6 * 2 * math.pi + rng.uniform(-0.3, 0.3); x, y = cx + 18 * math.cos(a), cy + 15 * math.sin(a)
        pts = [(x, y)]
        for _ in range(4):
            a += rng.uniform(-0.5, 0.5); x += 3.5 * math.cos(a); y += 3.5 * math.sin(a); pts.append((x, y))
        d.line(sc(pts), fill=(140, 160, 178, 150), width=int(0.6 * S))
    im.alpha_composite(lay)
    # the uneven mound of chipped ice round the hole
    mound = blob(cx, cy, 20, 17, rng, j=0.22)
    shadow(im, cx, cy, 20, 17, 55)
    blurred(im, lambda d: d.polygon(sc(mound), fill=(226, 236, 244, 235)), 1.2)
    # broken chunks the seal sawed off, lying about
    lay = new(); d = ImageDraw.Draw(lay)
    for _ in range(11):
        a = rng.uniform(0, 6.28); rr = rng.uniform(12, 24)
        x, y = cx + rr * math.cos(a), cy + rr * 0.85 * math.sin(a)
        ch = blob(x, y, rng.uniform(1.6, 3.4), rng.uniform(1.2, 2.6), rng, n=7, j=0.4)
        d.polygon(sc([(px + 0.6, py + 0.8) for px, py in ch]), fill=(120, 140, 156, 170))
        d.polygon(sc(ch), fill=(246, 250, 253, 255), outline=(150, 172, 190, 255))
    im.alpha_composite(lay)
    # the hole: an uneven round of black-blue water, its rim scored with tooth marks on one side
    hole = blob(cx, cy, 9, 7.5, rng, n=20, j=0.25)
    rim = [(cx + (x - cx) * 1.22, cy + (y - cy) * 1.22) for x, y in hole]
    d = ImageDraw.Draw(im)
    d.polygon(sc(rim), fill=(170, 196, 216, 255))
    lay = new(); dd = ImageDraw.Draw(lay)
    for k in range(9):
        a = ang + math.pi + rng.uniform(-1.0, 1.0)
        dd.line(sc([(cx + 8 * math.cos(a), cy + 7 * math.sin(a)), (cx + 12 * math.cos(a), cy + 10 * math.sin(a))]), fill=(120, 150, 176, 200), width=int(0.6 * S))
    im.alpha_composite(lay)
    d.polygon(sc(hole), fill=(14, 30, 48, 255))
    d.arc(sc([(cx - 6, cy - 4), (cx + 4, cy + 3)]), 200, 290, fill=(80, 130, 170, 200), width=int(0.6 * S))
    if nose:
        # a Weddell seal's head up in the hole, snout toward the slide: grey, whiskered, a puff of breath
        hx, hy = cx + math.cos(ang) * 1.5, cy + math.sin(ang) * 1.5
        d.ellipse(sc([(hx - 6.5, hy - 6), (hx + 6.5, hy + 6)]), fill=(84, 88, 96, 255))
        sx, sy = hx + math.cos(ang) * 4.5, hy + math.sin(ang) * 4.5
        d.ellipse(sc([(sx - 3.4, sy - 3), (sx + 3.4, sy + 3)]), fill=(106, 108, 114, 255))
        for e in (-1, 1):
            ex, ey = hx - math.sin(ang) * 2.6 * e, hy + math.cos(ang) * 2.6 * e
            d.ellipse(sc([(ex - 1, ey - 1), (ex + 1, ey + 1)]), fill=(12, 12, 16, 255))
        for k in range(4):
            for e in (-1, 1):
                b = ang + e * (0.9 + k * 0.25)
                d.line(sc([(sx, sy), (sx + math.cos(b) * 7, sy + math.sin(b) * 7)]), fill=(238, 236, 228, 220), width=max(1, int(0.3 * S)))
        bx, by = sx + math.cos(ang) * 8, sy + math.sin(ang) * 8
        blurred(im, lambda q: q.ellipse(sc([(bx - 6, by - 5), (bx + 6, by + 5)]), fill=(255, 255, 255, 130)), 2.2)
    return im


for n, sd in zip('ABC', (4441, 4442, 4443)):
    save(pancakes(sd), 'PancakeIce', 'PancakeIce' + n)
for n, sd, nose in zip('ABC', (4447, 4448, 4449), (False, False, True)):
    save(sealhole(sd, nose), 'SealHoles', 'SealHoles' + n)
print('ok')
