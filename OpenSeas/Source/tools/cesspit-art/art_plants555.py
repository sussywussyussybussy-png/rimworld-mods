# Plants round 555 (14 Dec): three more cesspit plants, each its biome's own instead of the plant it shared: brine
# samphire (the brine lake, was mirror pearlweed), sulphur caps (the sulphur springs, was smoke fern) and moon cress (the
# hollow moon, was mirror pearlweed); three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME,
# 128).
#   python art_plants555.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


# ---------------- brine samphire: jointed glassy green stems, branching like little candelabra, red where the salt is
#                  thickest, a crust of salt crystals at every joint
def samphire_stem(d, rnd, base, ang, L, depth, segs):
    x, y = base
    seg = L / segs
    for i in range(segs):
        a = ang + rnd.uniform(-0.08, 0.08)
        nx, ny = x + math.cos(a) * seg, y + math.sin(a) * seg
        w = 9.5 - i * 0.7 - depth * 1.8
        t = (i + depth * 2) / (segs + 4)
        col = (int(96 + 120 * t * t), int(150 - 40 * t), int(70 - 10 * t), 255)
        d.line(sc([(x, y), (nx, ny)]), fill=OL, width=int((w + 1.6) * S))
        d.line(sc([(x, y), (nx, ny)]), fill=col, width=int(w * S))
        d.line(sc([(x - w * 0.25, y), (nx - w * 0.25, ny)]), fill=(min(255, col[0] + 50), min(255, col[1] + 50), min(255, col[2] + 40), 200), width=max(1, int(w * 0.3 * S)))   # the glassy shine
        d.ellipse(sc([(nx - w * 0.6, ny - w * 0.35), (nx + w * 0.6, ny + w * 0.35)]), fill=(70, 100, 50, 255), outline=OL)   # the joint
        for k in range(rnd.randint(1, 3)):                                 # salt crystals on it
            cx, cy = nx + rnd.uniform(-w * 0.7, w * 0.7), ny + rnd.uniform(-1.4, 1.4)
            s = rnd.uniform(1.2, 2.2)
            d.polygon(sc([(cx, cy - s), (cx + s, cy), (cx, cy + s), (cx - s, cy)]), fill=(244, 246, 244, 255), outline=OL)
        if depth < 2 and i in (1, 3) and rnd.random() < 0.8:
            samphire_stem(d, rnd, (nx, ny), a + rnd.choice((-1, 1)) * rnd.uniform(0.4, 0.6), L * 0.45, depth + 1, max(2, segs - 3))
        x, y = nx, ny


def samphire(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (60, 222, 196, 248))
    d = ImageDraw.Draw(im)
    for k in range(18):                                                    # a crust of salt round its foot
        x, y = 128 + rnd.uniform(-40, 40), 234 + rnd.uniform(-4, 6)
        s = rnd.uniform(2, 4)
        d.polygon(sc([(x - s, y), (x - s * 0.4, y - s), (x + s * 0.6, y - s * 0.8), (x + s, y)]), fill=(232, 236, 234, 255), outline=OL)
    n = rnd.randint(4, 5)
    for k in range(n):
        ang = -math.pi / 2 + (k - (n - 1) / 2) * 0.3 + rnd.uniform(-0.06, 0.06)
        samphire_stem(d, rnd, (128 + (k - (n - 1) / 2) * 10, 232), ang, rnd.uniform(110, 150), 0, 6)
    bubbles(d, rnd, 3, (70, 30, 186, 110))
    return im


def samphire_harvest():
    rnd = random.Random(5551)
    im = new(128)
    shadow(im, (12, 86, 116, 114), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(5):                                                     # a little heap of loose sprigs, snapped off at the joints
        samphire_stem(d, rnd, (18 + k * 6, 98 - k * 7), -0.2 + k * 0.04 + rnd.uniform(-0.05, 0.05), 80, 1, 4)
    return im


# ---------------- sulphur caps: clusters of yellow-crusted toadstools on pale stalks, puffing yellow spores
def sulphurcap(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (56, 222, 200, 248))
    caps = []
    for k in range(rnd.randint(5, 8)):
        x = 128 + rnd.uniform(-60, 60)
        h = rnd.uniform(40, 130) * (1 - abs(x - 128) / 120)
        r = rnd.uniform(16, 28) * (0.6 + h / 160)
        caps.append((x, 232 - h, r, h))
    caps.sort(key=lambda c: c[1])
    d = ImageDraw.Draw(im)
    for (x, y, r, h) in caps:                                              # the stalks, pale and a little twisted
        s = spline([(x + rnd.uniform(-6, 6), 234), (x + rnd.uniform(-5, 5), (234 + y) / 2), (x, y)], 8)
        d.line(sc(s), fill=OL, width=int((r * 0.42 + 1.6) * S))
        d.line(sc(s), fill=(232, 220, 170, 255), width=int(r * 0.42 * S))
        d.line(sc([(p[0] - r * 0.1, p[1]) for p in s]), fill=(250, 244, 210, 255), width=max(1, int(r * 0.1 * S)))
    for (x, y, r, h) in caps:
        d.pieslice(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), 180, 360, fill=(226, 192, 40, 255), outline=OL)   # the cap
        d.ellipse(sc([(x - r, y - r * 0.18), (x + r, y + r * 0.18)]), fill=(180, 146, 40, 255), outline=OL)              # its gills' rim
        for j in range(int(r * 0.8)):                                      # the crust of yellow crystals on top
            a = rnd.uniform(math.pi * 1.1, math.pi * 1.9)
            rr = rnd.uniform(0.2, 0.9)
            cx, cy = x + math.cos(a) * r * rr, y + math.sin(a) * r * 0.8 * rr
            s = rnd.uniform(1.2, 2.4)
            d.polygon(sc([(cx, cy - s), (cx + s, cy), (cx, cy + s * 0.6), (cx - s, cy)]), fill=(250, 232, 90, 255))
        d.arc(sc([(x - r * 0.7, y - r * 0.62), (x + r * 0.2, y + r * 0.2)]), 200, 260, fill=(255, 246, 170, 255), width=max(1, int(1.2 * S)))
    sp = new(256); sd = ImageDraw.Draw(sp)                                   # the spores, puffing up in a yellow haze
    for k in range(40):
        x, y = 128 + rnd.gauss(0, 30), rnd.uniform(30, 150)
        r = rnd.uniform(1, 2.6)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(250, 230, 90, 170))
    im.alpha_composite(sp.filter(ImageFilter.GaussianBlur(0.8 * S)))
    return im


def sulphurcap_harvest():
    rnd = random.Random(5552)
    im = new(128)
    shadow(im, (14, 88, 114, 112), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for (x, y, r) in ((40, 74, 18), (78, 66, 20), (60, 92, 16), (94, 92, 14)):
        d.rectangle(sc([(x - r * 0.22, y), (x + r * 0.22, y + r * 0.9)]), fill=(232, 220, 170, 255), outline=OL)
        d.pieslice(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), 180, 360, fill=(226, 192, 40, 255), outline=OL)
        d.ellipse(sc([(x - r, y - r * 0.18), (x + r, y + r * 0.18)]), fill=(180, 146, 40, 255), outline=OL)
        for j in range(8):
            a = rnd.uniform(math.pi * 1.1, math.pi * 1.9); rr = rnd.uniform(0.2, 0.85)
            cx, cy = x + math.cos(a) * r * rr, y + math.sin(a) * r * 0.8 * rr
            d.polygon(sc([(cx, cy - 1.8), (cx + 1.8, cy), (cx, cy + 1.2), (cx - 1.8, cy)]), fill=(250, 232, 90, 255))
    return im


# ---------------- moon cress: low silvery rosettes of round leaves, each leaf shaded like a phase of the moon, in a
#                  ring as if round a little crater
def moonleaf(d, x, y, r, phase, rnd):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(196, 206, 214, 255), outline=OL)
    # the dark part of the phase: a crescent of shadow over one side
    if phase < 0.5:
        k = 1 - phase * 4                                                  # 1 new .. -1 full
        d.chord(sc([(x - r, y - r), (x + r, y + r)]), 90, 270, fill=(84, 92, 110, 255))
        w = abs(k) * r
        d.ellipse(sc([(x - w, y - r), (x + w, y + r)]), fill=(84, 92, 110, 255) if k > 0 else (196, 206, 214, 255))
    else:
        k = (phase - 0.5) * 4 - 1
        d.chord(sc([(x - r, y - r), (x + r, y + r)]), 270, 450, fill=(84, 92, 110, 255))
        w = abs(k) * r
        d.ellipse(sc([(x - w, y - r), (x + w, y + r)]), fill=(84, 92, 110, 255) if k < 0 else (196, 206, 214, 255))
    for j in range(2):                                                     # little craters on the lit side
        cx, cy = x + rnd.uniform(-r * 0.4, r * 0.4), y + rnd.uniform(-r * 0.4, r * 0.4)
        cr = r * rnd.uniform(0.12, 0.2)
        d.ellipse(sc([(cx - cr, cy - cr), (cx + cr, cy + cr)]), outline=(150, 160, 170, 255), width=max(1, int(0.6 * S)))
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=OL, width=max(1, int(0.9 * S)))


def mooncress(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (36, 150, 220, 246), a=70)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(70, 176), (186, 222)]), fill=(70, 74, 86, 255), outline=OL)       # the little crater it rings
    d.ellipse(sc([(80, 182), (176, 216)]), fill=(46, 50, 60, 255))
    n = rnd.randint(7, 9)
    for k in range(n):                                                     # rosettes round the rim
        a = math.pi + k * 2 * math.pi / n + rnd.uniform(-0.15, 0.15)
        cx, cy = 128 + math.cos(a) * 62, 199 + math.sin(a) * 26
        stems = []
        for j in range(5):
            b = -math.pi / 2 + (j - 2) * 0.55 + rnd.uniform(-0.1, 0.1)
            L = rnd.uniform(18, 34)
            tip = (cx + math.cos(b) * L, cy + math.sin(b) * L * 0.9)
            d.line(sc([(cx, cy), tip]), fill=OL, width=int(2.6 * S))
            d.line(sc([(cx, cy), tip]), fill=(150, 170, 160, 255), width=int(1.4 * S))
            stems.append(tip)
        for (j, tip) in enumerate(stems):
            moonleaf(d, tip[0], tip[1], rnd.uniform(6, 9), ((k * 5 + j) / (n * 5)) % 1.0, rnd)
    glow = new(256); ImageDraw.Draw(glow).ellipse(sc([(60, 120), (196, 230)]), fill=(200, 220, 255, 40))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(10 * S)))
    return im


def mooncress_harvest():
    rnd = random.Random(5553)
    im = new(128)
    shadow(im, (14, 88, 114, 112), 128, 90, 2)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(16, 70), (112, 110)]), fill=(214, 222, 228, 255), outline=OL)     # a little dish
    d.ellipse(sc([(22, 72), (106, 102)]), fill=(236, 240, 244, 255))
    for k in range(8):                                                     # the round leaves, a whole month of moons
        x, y = 34 + (k % 4) * 20 + (6 if k >= 4 else 0), 80 + (k // 4) * 12
        moonleaf(d, x, y, 7.4, k / 8, rnd)
    return im


for i, L in enumerate('ABC'):
    save_plant(samphire(5554 + i), 'BrineSamphire', L)
    save_plant(sulphurcap(5557 + i), 'SulphurCap', L)
    save_plant(mooncress(5560 + i), 'MoonCress', L)
save_harvest(samphire_harvest(), 'BrineSamphire')
save_harvest(sulphurcap_harvest(), 'SulphurCap')
save_harvest(mooncress_harvest(), 'MoonCress')
print('ok')
