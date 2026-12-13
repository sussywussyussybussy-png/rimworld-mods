# Round 337 of the perfect cesspit: moonwort on the bright rims of the hollow moon's craters, three ways (Graphic_Random). 1x1.
#   Moonwort/MoonwortA.png  two plants: each a frond of paired half-moon leaflets and a golden spike of spore beads.
#   Moonwort/MoonwortB.png  a little colony of four, the tallest with its spike gone over brown.
#   Moonwort/MoonwortC.png  one standing, one pulled up and laid on the dust, its short root and the moon on its leaves.
#   python art_moonwort.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Moonwort')
S = 4
OL = (24, 30, 30, 255)
LF, LFH, LFD = (128, 162, 140, 255), (176, 206, 182, 255), (96, 126, 108, 255)
STEM = (112, 140, 112, 255)
SP, SPH, SPD = (214, 170, 72, 255), (244, 214, 128, 255), (156, 112, 52, 255)
OLDSP = (150, 112, 70, 255)
ROOT = (190, 170, 130, 255)
SH = (0, 0, 0, 55)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def halfmoon(cx, cy, ang, r):
    """a fan-shaped leaflet: a broad half moon reaching out from the rachis, its straight edge along it"""
    pts = [(cx - math.cos(ang + math.pi / 2) * r * 0.35, cy - math.sin(ang + math.pi / 2) * r * 0.35),
           (cx + math.cos(ang + math.pi / 2) * r * 0.35, cy + math.sin(ang + math.pi / 2) * r * 0.35)]
    for k in range(13):
        a = math.pi / 2 - math.pi * k / 12          # sweeps from one side round the outer edge to the other
        u, v = math.sin(a) * r * 0.8, math.cos(a) * r * 1.25 * (1.0 + 0.06 * math.sin(k * 2.3))
        # u along the rachis, v out from it along ang
        pts.append((cx + math.cos(ang) * max(0.0, v) + math.cos(ang + math.pi / 2) * u,
                    cy + math.sin(ang) * max(0.0, v) * 0.9 + math.sin(ang + math.pi / 2) * u))
    return pts


def plant(d, x, y, h, lean=0.0, spike=SP, leaflets=5, scale=1.0, stage=None):
    """a moonwort plant standing at (x, y) h tall: the common stalk, the frond about halfway, the spike above it"""
    fork = (x + lean * h * 0.45, y - h * 0.45)
    tip_f = (fork[0] - h * 0.36 + lean * 6, fork[1] - h * 0.34)            # the frond goes up and out to the left
    tip_s = (fork[0] + 5 * scale + lean * 10, y - h)                        # the spike straight up
    stages = (0, 1) if stage is None else (stage,)
    for st in stages:
        col = OL if st == 0 else STEM
        w = (3.0 if st == 0 else 1.3) * scale
        d.line(sc([(x, y), fork]), fill=col, width=int(w * S))
        d.line(sc([fork, tip_f]), fill=col, width=int(w * 0.9 * S))
        d.line(sc([fork, tip_s]), fill=col, width=int(w * 0.9 * S))
        # the leaflets in pairs up the frond's rachis, biggest at the bottom
        for i in range(leaflets):
            t = 0.12 + 0.86 * i / leaflets
            px, py = fork[0] + (tip_f[0] - fork[0]) * t, fork[1] + (tip_f[1] - fork[1]) * t
            ra = math.atan2(tip_f[1] - fork[1], tip_f[0] - fork[0])
            flen = math.hypot(tip_f[0] - fork[0], tip_f[1] - fork[1])
            r = flen / leaflets * (0.62 - i * 0.05)
            for sd in (-1, 1):
                a = ra + sd * math.pi / 2
                pts = halfmoon(px, py, a, r)
                if st == 1:
                    d.polygon(sc(pts), fill=OL)
                    d.line(sc(pts + [pts[0]]), fill=OL, width=int(1.6 * S))
                    inner = [(q[0] * 0.86 + px * 0.14, q[1] * 0.86 + py * 0.14) for q in pts]
                    d.polygon(sc(inner), fill=LF if sd < 0 else LFD)
                    d.line(sc(inner[4:11]), fill=LFH, width=int(0.8 * S))
        if st == 1:
            d.ellipse(sc([(tip_f[0] - 2.4 * scale, tip_f[1] - 2.4 * scale), (tip_f[0] + 2.4 * scale, tip_f[1] + 2.4 * scale)]), fill=LF)
        # the spike: a narrow bunch of spore beads, widest low down, on its own short stalk
        sx0, sy0 = fork[0] + (tip_s[0] - fork[0]) * 0.4, fork[1] + (tip_s[1] - fork[1]) * 0.4
        L = math.hypot(tip_s[0] - sx0, tip_s[1] - sy0)
        br = 1.7 * scale
        rows = max(4, int(L / (br * 1.7)))
        beads = []
        for i in range(rows):
            t = i / (rows - 1)
            bx, by = sx0 + (tip_s[0] - sx0) * t, sy0 + (tip_s[1] - sy0) * t
            wide = (math.sin(math.pi * (0.25 + 0.75 * (1 - t))) * 3.2 + 0.4) * scale
            k = int(wide / (br * 1.6)) + 1
            for j in range(-k, k + 1):
                if (i + j) % 2: continue
                beads.append((bx + j * br * 1.05, by))
        for (ex, ey) in beads:
            if st == 0:
                d.ellipse(sc([(ex - br - 0.9, ey - br - 0.9), (ex + br + 0.9, ey + br + 0.9)]), fill=OL)
        if st == 1:
            for (ex, ey) in beads:
                d.ellipse(sc([(ex - br, ey - br), (ex + br, ey + br)]), fill=spike)
                if spike == SP:
                    d.ellipse(sc([(ex - br * 0.6, ey - br * 0.7), (ex, ey - br * 0.1)]), fill=SPH)


def shadow(d, x, y, w):
    d.ellipse(sc([(x - w, y - 3), (x + w, y + 4)]), fill=SH)


def a():
    im, d = new()
    shadow(d, 70, 101, 34)
    for st in (0, 1):
        plant(d, 90, 100, 80, 0.06, stage=st)
        plant(d, 58, 104, 64, -0.08, scale=0.85, stage=st)
    return im


def b():
    im, d = new()
    shadow(d, 72, 99, 38)
    for st in (0, 1):
        plant(d, 76, 94, 80, 0.05, spike=OLDSP, stage=st)
        plant(d, 48, 96, 54, -0.12, scale=0.8, leaflets=4, stage=st)
        plant(d, 102, 100, 48, 0.1, scale=0.75, leaflets=4, stage=st)
        plant(d, 66, 104, 36, 0.0, scale=0.6, leaflets=3, stage=st)
    return im


def c():
    im, d = new()
    shadow(d, 92, 86, 20)
    for st in (0, 1):
        plant(d, 94, 86, 72, 0.05, stage=st)
    # the pulled one, laid flat: draw it upright on its own layer and turn it over onto its side
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); ld = ImageDraw.Draw(lay)
    for st in (0, 1):
        plant(ld, 64, 100, 56, 0.0, scale=0.85, stage=st)
    for st in (0, 1):
        pts = [(64, 100), (60, 104), (66, 107), (62, 110)]
        ld.line(sc(pts), fill=OL if st == 0 else ROOT, width=int((3.4 if st == 0 else 1.6) * S), joint='curve')
    lay = lay.rotate(-78, center=(64 * S, 100 * S), resample=Image.BICUBIC)
    lay = lay.transform(lay.size, Image.AFFINE, (1, 0, 34 * S, 0, 1, 0), resample=Image.BICUBIC)
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(20, 98), (78, 110)]), fill=SH)
    im.alpha_composite(sh)
    im.alpha_composite(lay)
    return im


save(a(), 'MoonwortA')
save(b(), 'MoonwortB')
save(c(), 'MoonwortC')
print('ok')
