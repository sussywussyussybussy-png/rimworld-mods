# Round 598 of the perfect cesspit: what the jellyfish bloom feeds (PitPlacesG.cs, the end of BloomLayout).
#   SunkJellyNet      a hoop net lying flat, its mesh heaped with cloudy jellyfish bells and their threads, the hoop bent,
#                     the pole snapped
#   LeatherbackShell  a leatherback's shell from above: a dark tapering teardrop with seven long ridged keels, pale
#                     spots, the edge ragged where the hide has gone
#   SunfishBones      an ocean sunfish's skeleton flat on the silt: a round disc of chalk bone ribs, the beak of fused
#                     teeth, the two long fin-bones up and down, the scalloped clavus frill round the back
#   128x128 each, drawn at 4x and brought down.
#   python art_bloom598.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])
from PIL import ImageChops

BONE, BONED, BONEL = (230, 224, 206, 255), (160, 150, 128, 255), (250, 248, 238, 255)
HIDE, HIDED, HIDEL = (54, 60, 68, 255), (26, 28, 34, 255), (96, 104, 116, 255)
JEL, JELD = (210, 200, 226, 150), (150, 130, 170, 220)
CORD, CORDD = (186, 160, 112, 255), (110, 86, 52, 255)


def shadow(im, pts, blur=4, a=110):
    sh = new(); ImageDraw.Draw(sh).polygon(sc(pts), fill=(10, 10, 14, a))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(blur * S)))


def clipped(im, layer, pts):
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    layer.putalpha(ImageChops.multiply(layer.split()[3], m))
    im.alpha_composite(layer)


def blob(cx, cy, rx, ry, n=20, rnd=None, j=0.1):
    out = []
    for k in range(n):
        a = k * 2 * math.pi / n
        f = 1 + (rnd.uniform(-j, j) if rnd else 0)
        out.append((cx + math.cos(a) * rx * f, cy + math.sin(a) * ry * f))
    return out


def spline(pts, n):
    out = []
    for i in range(len(pts) - 1):
        p0 = pts[i - 1] if i > 0 else pts[i]; p1 = pts[i]; p2 = pts[i + 1]; p3 = pts[i + 2] if i + 2 < len(pts) else pts[i + 1]
        for k in range(n):
            t = k / float(n)
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t * t * t) for j in range(2)))
    out.append(pts[-1])
    return out


def net():
    rnd = random.Random(5981)
    im = new()
    hoop = blob(60, 62, 44, 34, 30, rnd, 0.06)
    shadow(im, [(x + 3, y + 4) for x, y in hoop])
    d = ImageDraw.Draw(im)
    # the mesh: a pale cord grid inside the hoop
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(-8, 9):
        gd.line(sc([(20 + k * 6, 20), (100 + k * 6, 108)]), fill=CORD, width=lw(0.9))
        gd.line(sc([(100 + k * 6, 20), (20 + k * 6, 108)]), fill=CORD, width=lw(0.9))
    gg = new(); ImageDraw.Draw(gg).polygon(sc(hoop), fill=(80, 70, 66, 120))
    clipped(im, gg, hoop)
    clipped(im, g, hoop)
    # the jellies heaped in it: cloudy bells, some with a pink ring of gonads, threads trailing out through the mesh
    for k in range(13):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(0, 1) ** 0.6
        x, y = 60 + math.cos(a) * 32 * r, 62 + math.sin(a) * 24 * r
        rr = rnd.uniform(7, 11)
        g = new(); gd = ImageDraw.Draw(g)
        bell = blob(x, y, rr, rr * 0.85, 16, rnd, 0.12)
        gd.polygon(sc(bell), fill=JEL, outline=JELD)
        gd.ellipse(sc([(x - rr * 0.6, y - rr * 0.5), (x + rr * 0.6, y + rr * 0.5)]), outline=(220, 210, 236, 200), width=lw(1))
        if rnd.random() < 0.5:
            for q in range(4):
                b = q * math.pi / 2 + 0.4
                gd.arc(sc([(x + math.cos(b) * rr * 0.3 - 2.5, y + math.sin(b) * rr * 0.3 - 2.5), (x + math.cos(b) * rr * 0.3 + 2.5, y + math.sin(b) * rr * 0.3 + 2.5)]), 0, 300, fill=(236, 150, 180, 230), width=lw(1.2))
        gd.ellipse(sc([(x - rr * 0.5, y - rr * 0.6), (x - rr * 0.1, y - rr * 0.3)]), fill=(255, 255, 255, 150))
        im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    for k in range(9):
        a = rnd.uniform(0, 2 * math.pi)
        x0, y0 = 60 + math.cos(a) * 36, 62 + math.sin(a) * 28
        pts = [(x0, y0)]
        for q in range(4):
            a += rnd.uniform(-0.5, 0.5); x0 += math.cos(a) * 6; y0 += math.sin(a) * 6; pts.append((x0, y0))
        d.line(sc(spline(pts, 5)), fill=(200, 170, 210, 200), width=lw(0.8))
    # the hoop, bent at one side, and the snapped pole
    bent = [(x + (6 if x > 96 else 0), y + (3 if x > 96 else 0)) for x, y in hoop]
    d.line(sc(bent + [bent[0]]), fill=CORDD, width=lw(3.2), joint='curve')
    d.line(sc(bent + [bent[0]]), fill=(150, 124, 80, 255), width=lw(1.6), joint='curve')
    d.line(sc([(16, 66), (2, 74)]), fill=(120, 90, 56, 255), width=lw(3.6))
    d.line(sc([(16, 66), (2, 74)]), fill=OL, width=lw(0.6))
    d.polygon(sc([(2, 74), (6, 70), (4, 77), (8, 74), (3, 79)]), fill=(170, 130, 80, 255))
    d.line(sc([(30, 112), (10, 120)]), fill=(120, 90, 56, 255), width=lw(3.4))
    save(im, 'SunkJellyNet')


def shell():
    rnd = random.Random(5982)
    im = new()
    # a long teardrop, wide at the front, tapering to a point behind; seen from above, laid diagonal
    pts = []
    for k in range(40):
        t = k / 40.0 * 2 * math.pi
        u = (math.cos(t) + 1) / 2          # 1 at the front, 0 at the back
        hw = 30 * math.sin(t) * (0.35 + 0.65 * u ** 0.6)
        L = 48
        x = 64 + (u - 0.45) * 2 * L * 0.9
        pts.append((x, hw))
    ang = math.radians(-32)
    def R(x, y): return (64 + (x - 64) * math.cos(ang) - y * math.sin(ang), 64 + (x - 64) * math.sin(ang) + y * math.cos(ang))
    body = [R(x, y) for x, y in pts]
    rag = [(x + rnd.uniform(-1.2, 1.2), y + rnd.uniform(-1.2, 1.2)) for x, y in body]
    shadow(im, [(x + 3, y + 4) for x, y in rag])
    d = ImageDraw.Draw(im)
    d.polygon(sc(rag), fill=HIDE, outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([R(70, -24), R(118, 10)]), fill=HIDEL[:3] + (120,))
    clipped(im, g.filter(ImageFilter.GaussianBlur(5 * S)), rag)
    kl = new(); d = ImageDraw.Draw(kl)
    # seven keels, end to end, converging at the tail
    for k in range(7):
        off = (k - 3) / 3.0
        line = []
        for q in range(21):
            u = q / 20.0
            hw = 30 * (0.35 + 0.65 * u ** 0.6) * 0.85
            x = 64 + (u - 0.45) * 2 * 48 * 0.9
            line.append(R(x, off * hw))
        d.line(sc(line), fill=HIDED, width=lw(2.6), joint='curve')
        d.line(sc([(x - 0.6, y - 0.6) for x, y in line]), fill=HIDEL, width=lw(0.9), joint='curve')
    clipped(im, kl, [(64 + (x - 64) * 0.97, 64 + (y - 64) * 0.97) for x, y in rag])
    d = ImageDraw.Draw(im)
    # pale spots of the living hide still on it
    for _ in range(26):
        x = rnd.uniform(-30, 40); y = rnd.uniform(-1, 1) * 22 * (0.4 + 0.6 * (x + 40) / 86.0)
        px, py = R(64 + x, y)
        d.ellipse(sc([(px - 1.2, py - 1), (px + 1.2, py + 1)]), fill=(200, 206, 214, 255))
    # where the hide has gone at the front edge: the small bones under it showing as a lattice
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(7):
        a, b = R(104 + k * 1.2, -22 + k * 6), R(112, -20 + k * 6)
        gd.line(sc([a, b]), fill=BONED, width=lw(1.2))
    gd.line(sc([R(100, -24), R(108, 18)]), fill=BONE, width=lw(1.0))
    clipped(im, g, rag)
    d = ImageDraw.Draw(im)
    d.line(sc(rag + [rag[0]]), fill=OL, width=lw(1.2))
    save(im, 'LeatherbackShell')


def sunfish():
    rnd = random.Random(5983)
    im = new()
    cx, cy = 62, 64
    disc = blob(cx, cy, 34, 30, 30, rnd, 0.03)
    shadow(im, [(x + 2, y + 3) for x, y in disc], 3, 70)
    d = ImageDraw.Draw(im)
    # the long fin-bones up and down, like stopped clock hands
    for s in (-1, 1):
        fin = [(cx - 6, cy + s * 22), (cx - 2, cy + s * 58), (cx + 6, cy + s * 60), (cx + 8, cy + s * 22)]
        d.polygon(sc(fin), fill=BONE, outline=BONED)
        for k in range(6):
            d.line(sc([(cx - 4 + k * 2, cy + s * 24), (cx - 2 + k * 1.4, cy + s * 56)]), fill=BONED, width=lw(0.8))
    # the clavus: the scalloped frill round the back (left)
    for k in range(11):
        a = math.radians(110 + k * 14)
        x, y = cx + math.cos(a) * 34, cy + math.sin(a) * 30
        lobe = blob(x + math.cos(a) * 5, y + math.sin(a) * 5, 6, 6, 12)
        d.polygon(sc(lobe), fill=BONEL, outline=BONED)
        d.line(sc([(cx + math.cos(a) * 20, cy + math.sin(a) * 18), (x + math.cos(a) * 8, y + math.sin(a) * 8)]), fill=BONED, width=lw(1.0))
    # the disc: ribs and a spine running back from the skull, pale silt showing between
    d.polygon(sc(disc), fill=(212, 182, 176, 120))
    d.line(sc(disc + [disc[0]]), fill=BONED, width=lw(1.2))
    d.line(sc([(cx + 26, cy), (cx - 30, cy)]), fill=BONE, width=lw(3.2))
    d.line(sc([(cx + 26, cy), (cx - 30, cy)]), fill=BONED, width=lw(0.8))
    for k in range(12):
        x = cx + 18 - k * 4.4
        for s in (-1, 1):
            hh = math.sqrt(max(0, 1 - ((x - cx) / 34.0) ** 2)) * 28
            d.line(sc(spline([(x, cy), (x - 2, cy + s * hh * 0.5), (x - 5, cy + s * hh * 0.95)], 4)), fill=BONE, width=lw(1.6))
    # the skull at the front, with the eye socket, the beak of fused teeth
    sk = blob(cx + 24, cy, 12, 13, 16)
    d.polygon(sc(sk), fill=BONE, outline=BONED)
    d.ellipse(sc([(cx + 20, cy - 8), (cx + 28, cy - 1)]), fill=(70, 60, 56, 255), outline=BONED)
    d.polygon(sc([(cx + 34, cy - 4), (cx + 42, cy - 1), (cx + 42, cy + 2), (cx + 34, cy + 5)]), fill=BONEL, outline=OL)
    d.line(sc([(cx + 35, cy + 0.5), (cx + 42, cy + 0.5)]), fill=BONED, width=lw(0.8))
    d.line(sc([(cx + 18, cy + 4), (cx + 30, cy + 8)]), fill=BONED, width=lw(1))
    # silt drifted over part of it
    g = new(); ImageDraw.Draw(g).ellipse(sc([(cx - 38, cy + 6), (cx - 4, cy + 40)]), fill=(200, 160, 160, 150))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(5 * S)))
    save(im, 'SunfishBones')


net(); shell(); sunfish()
