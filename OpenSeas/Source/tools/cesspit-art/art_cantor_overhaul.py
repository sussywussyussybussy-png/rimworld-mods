# The Cantor overhauled (16 Dec; the user: "redesigned to look ghastly and scary", "huge and more akin to the feeder").
# Everything is drawn from above, so the head (the framework's pawn) and the body CantorBody draws behind it match.
#   FishAnimal/Fish_Pit_Cantor_{east,north,south}  the head and neck from above, ten cells across (its drawSize), the
#                       pawn's centre at the middle: a long horse-like skull, the grey hide on it torn away from the
#                       snout so the bone and the teeth show, wide sockets with a cold violet light down in them, a
#                       crown of short bone pipes at the back of the skull, and the neck going off the back edge
#                       NeckOff (3.4) cells behind the centre, where CantorBody's first segment lies under it.
#   Cesspit/Fish/Fish_Pit_Cantor.png  the icon: the head with a few coils of the body behind it.
#   Cesspit/Cantor/CantorSegA, CantorSegB  one length of the body from above, forward = +x (CantorBody turns them):
#                       translucent grey hide with the ribs showing, the spine, a pair of hollow bone pipes standing up
#                       with violet light down in them, torn fins with bone rays either side. The back end fades out,
#                       because the segment behind lies under it.
#   Cesspit/Cantor/CantorTail   the last of it: tapering to a ragged fan of bone rays.
#   Cesspit/Cantor/ChoirGhost_{south,north,east}  a ghost of the choir, seated, hooded, thin as smoke: hollow face,
#                       two pale points of eyes, a dark open mouth that does not sing.
#   (staged) Features/ChoirPages/ChoirPages{A,B,C}  loose sheets of music, one note over and over.
#   python art_cantor_overhaul.py "<mod>/Textures/OpenSeas" "<mod>/Source/staged/files/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
TS = sys.argv[2]
S = 4
OL = (12, 10, 16, 255)
BONE, BONED, BONEL = (226, 218, 196, 255), (150, 140, 118, 255), (248, 242, 226, 255)
HIDE, HIDED = (150, 148, 150, 235), (96, 92, 100, 240)
GLOW, GLOWC = (170, 110, 255, 255), (236, 220, 255, 255)
VOID = (18, 12, 26, 255)
FIN = (120, 110, 140, 140)


def sc(pts): return [(x * S, y * S) for x, y in pts]
def lw(w): return max(1, int(w * S))


def canvas(w, h): return Image.new('RGBA', (w * S, h * S), (0, 0, 0, 0))


def outlined(im, w=1.4):
    a = im.split()[3].point(lambda v: 255 if v > 60 else 0)
    k = int(w * S) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k))
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(ImageChops.multiply(grown, Image.new('L', im.size, 230)))
    out.alpha_composite(im)
    return out


def blob(cx, cy, rx, ry, n=60, rnd=None, wob=0.0):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        f = 1 + (rnd.uniform(-wob, wob) if rnd else 0)
        pts.append((cx + math.cos(a) * rx * f, cy + math.sin(a) * ry * f))
    return pts


def glow(im, cx, cy, r, col=GLOW, k=1.0):
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    m = Image.new('L', im.size, 0)
    ImageDraw.Draw(m).ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=int(200 * k))
    m = m.filter(ImageFilter.GaussianBlur(r * S * 0.45))
    g.putalpha(m)
    im.alpha_composite(g)


def bone_line(d, pts, w, col=BONE):
    d.line(sc(pts), fill=OL, width=lw(w + 1.4), joint='curve')
    d.line(sc(pts), fill=col, width=lw(w), joint='curve')


def pipe_top(im, d, cx, cy, r):
    # a hollow bone pipe standing up, from above: a ring of bone, dark inside, the light down in it
    d.ellipse(sc([(cx - r - 1, cy - r - 1), (cx + r + 1, cy + r + 1)]), fill=OL)
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=BONE)
    d.arc(sc([(cx - r, cy - r), (cx + r, cy + r)]), 200, 340, fill=BONEL, width=lw(1.0))
    d.arc(sc([(cx - r, cy - r), (cx + r, cy + r)]), 20, 160, fill=BONED, width=lw(1.2))
    ri = r * 0.6
    d.ellipse(sc([(cx - ri, cy - ri), (cx + ri, cy + ri)]), fill=VOID)
    glow(im, cx, cy, ri * 1.6, GLOW, 1.0)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - ri * 0.35, cy - ri * 0.35), (cx + ri * 0.35, cy + ri * 0.35)]), fill=GLOWC)
    for k in range(3):     # rings round the pipe, like a reed's
        a0 = 30 + k * 110
        d.arc(sc([(cx - r * 0.82, cy - r * 0.82), (cx + r * 0.82, cy + r * 0.82)]), a0, a0 + 40, fill=BONED, width=lw(0.7))
    return d


def torn_fin(d, root0, root1, out, rnd, rays=5):
    # a fin of thin membrane between bone rays, torn ragged and holed
    pts = [root0]
    tips = []
    for k in range(rays):
        t = k / float(rays - 1)
        bx = root0[0] + (root1[0] - root0[0]) * t
        by = root0[1] + (root1[1] - root0[1]) * t
        tx = bx + out[0] * rnd.uniform(0.8, 1.1) - 6 * t
        ty = by + out[1] * rnd.uniform(0.75, 1.05)
        tips.append(((bx, by), (tx, ty)))
        pts.append((tx, ty))
        if k < rays - 1:   # a tear between the rays
            nx = root0[0] + (root1[0] - root0[0]) * (t + 0.5 / (rays - 1))
            ny = root0[1] + (root1[1] - root0[1]) * (t + 0.5 / (rays - 1))
            f = rnd.uniform(0.25, 0.7)
            pts.append((nx + out[0] * f, ny + out[1] * f))
    pts.append(root1)
    d.polygon(sc(pts), fill=FIN)
    for (b, t) in tips:
        bone_line(d, [b, ((b[0] + t[0]) / 2 + 1, (b[1] + t[1]) / 2), t], 1.0)


# ------------------------------------------------------------------------------------------------ the body
def segment(seed, big):
    W, H = 160, 280
    rnd = random.Random(seed)
    im = canvas(W, H); d = ImageDraw.Draw(im)
    cy = H / 2
    half = 66
    # torn fins out of both sides
    for s in (-1, 1):
        torn_fin(d, (128, cy + s * (half - 6)), (40, cy + s * (half - 4)), (-14, s * 62), rnd, 5)
    # the hide: a band the length of the segment, a little wider in the middle
    # rounded at both ends, like a length of tube, so it lies over its neighbours on a bend without corners
    cap = 34
    top = [(x, cy - half * (0.94 + 0.06 * math.sin(math.pi * x / W)) + rnd.uniform(-1.5, 1.5)) for x in range(cap, W - cap + 1, 8)]
    bot = [(x, cy + half * (0.94 + 0.06 * math.sin(math.pi * x / W)) + rnd.uniform(-1.5, 1.5)) for x in range(W - cap, cap - 1, -8)]
    front = [(W - cap + cap * math.sin(math.radians(a)), cy - half * math.cos(math.radians(a))) for a in range(10, 171, 10)]
    back = [(cap - cap * math.sin(math.radians(a)), cy + half * math.cos(math.radians(a))) for a in range(10, 171, 10)]
    d.polygon(sc(top + front + bot + back), fill=HIDE)
    # the ribs showing through, curving back from the spine
    for k in range(4):
        x = 22 + k * 36
        for s in (-1, 1):
            d.line(sc([(x, cy + s * 8), (x - 6, cy + s * 30), (x - 16, cy + s * 52), (x - 22, cy + s * (half - 4))]), fill=(200, 196, 186, 200), width=lw(4.2), joint='curve')
            d.line(sc([(x + 3, cy + s * 10), (x - 3, cy + s * 30), (x - 13, cy + s * 50)]), fill=(70, 66, 80, 150), width=lw(1.6), joint='curve')
    # tears in the hide, the dark showing through, and blotches
    for k in range(4 if big else 3):
        x = rnd.uniform(20, 140); y = cy + rnd.choice((-1, 1)) * rnd.uniform(30, 56)
        t = blob(x, y, rnd.uniform(5, 10), rnd.uniform(3, 6), 14, rnd, 0.4)
        d.polygon(sc(t), fill=(40, 34, 50, 220))
        d.line(sc(t + [t[0]]), fill=HIDED, width=lw(1.0))
    for k in range(10):
        x = rnd.uniform(5, 155); y = cy + rnd.uniform(-60, 60)
        r = rnd.uniform(2, 5)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(118, 114, 124, 120))
    # the spine
    for k in range(5):
        x = 12 + k * 34
        d.ellipse(sc([(x - 9, cy - 7), (x + 9, cy + 7)]), fill=BONE, outline=OL, width=lw(0.9))
        d.line(sc([(x - 4, cy - 3), (x + 4, cy - 3)]), fill=BONEL, width=lw(1.0))
    # a pair of hollow bone pipes standing up out of the back
    r = 15 if big else 11
    x = 86 if big else 70
    for s in (-1, 1):
        d = pipe_top(im, d, x + (0 if big else 10 * s), cy + s * (30 if big else 26), r)
    # the back end fades out (the segment behind lies under it)
    a = im.split()[3]
    fade = Image.new('L', im.size, 255)
    fd = ImageDraw.Draw(fade)
    for i in range(30 * S):
        fd.line([(i, 0), (i, H * S)], fill=int(255 * (i / (30.0 * S)) ** 1.2))
    im.putalpha(ImageChops.multiply(a, fade))
    return im


def tail():
    W, H = 200, 200
    rnd = random.Random(16310)
    im = canvas(W, H); d = ImageDraw.Draw(im)
    cy = H / 2
    # the bone fan, splayed back (to -x), torn membrane between
    root = (96, cy)
    tips = []
    for k in range(9):
        a = math.radians(180 - 62 + k * 15.5)
        L = rnd.uniform(78, 94)
        tips.append((root[0] + math.cos(a) * L, cy + math.sin(a) * L))
    mem = [root]
    for i, t in enumerate(tips):
        mem.append(t)
        if i < len(tips) - 1:
            u = tips[i + 1]
            f = rnd.uniform(0.35, 0.75)
            mem.append((root[0] + ((t[0] + u[0]) / 2 - root[0]) * f, cy + ((t[1] + u[1]) / 2 - cy) * f))
    d.polygon(sc(mem), fill=FIN)
    for t in tips:
        bone_line(d, [root, ((root[0] + t[0]) / 2, (root[1] + t[1]) / 2 + rnd.uniform(-2, 2)), t], 3.0)
        d.ellipse(sc([(t[0] - 2.4, t[1] - 2.4), (t[0] + 2.4, t[1] + 2.4)]), fill=BONE, outline=OL)
    # the last of the body, tapering into the fan
    body = [(200, cy - 46), (160, cy - 40), (126, cy - 26), (100, cy - 10), (92, cy), (100, cy + 10), (126, cy + 26), (160, cy + 40), (200, cy + 46)]
    d.polygon(sc(body), fill=HIDE)
    for k in range(3):
        x = 176 - k * 26
        for s in (-1, 1):
            d.line(sc([(x, cy + s * 4), (x - 8, cy + s * (34 - k * 9))]), fill=(200, 196, 186, 200), width=lw(3.4))
    for k in range(5):
        x = 190 - k * 21
        r = 8 - k * 1.1
        d.ellipse(sc([(x - r, cy - r * 0.8), (x + r, cy + r * 0.8)]), fill=BONE, outline=OL, width=lw(0.9))
    d = pipe_top(im, d, 172, cy - 18, 8)
    d = pipe_top(im, d, 172, cy + 18, 8)
    a = im.split()[3]
    fade = Image.new('L', im.size, 255)
    fd = ImageDraw.Draw(fade)
    for i in range(36 * S):
        x = W * S - 1 - i
        fd.line([(x, 0), (x, H * S)], fill=255)
    # the tail's front end is under the segment before it: fade the front edge a little so the joint does not show
    for i in range(24 * S):
        x = W * S - 1 - i
        fd.line([(x, 0), (x, H * S)], fill=int(255 * (i / (24.0 * S)) ** 0.8))
    im.putalpha(ImageChops.multiply(a, fade))
    return im


# ------------------------------------------------------------------------------------------------ the head, from above
def head_east():
    # 224 units = ten cells; the pawn's centre is (112, 112); forward is +x; the neck leaves at x < 36
    rnd = random.Random(16301)
    im = canvas(224, 224); d = ImageDraw.Draw(im)
    cy = 112
    # the neck, back off the edge: hide over vertebrae, two small pipes
    neck_top = [(0, cy - 36), (24, cy - 34), (48, cy - 32), (70, cy - 36)]
    neck_bot = [(70, cy + 36), (48, cy + 32), (24, cy + 34), (0, cy + 36)]
    for s in (-1, 1):
        torn_fin(d, (60, cy + s * 30), (6, cy + s * 32), (-10, s * 30), rnd, 4)
    d.polygon(sc(neck_top + neck_bot), fill=HIDE)
    for k in range(3):
        x = 14 + k * 20
        for s in (-1, 1):
            d.line(sc([(x, cy + s * 6), (x - 6, cy + s * 20), (x - 12, cy + s * 32)]), fill=(200, 196, 186, 200), width=lw(3.4), joint='curve')
    for k in range(4):
        x = 6 + k * 18
        d.ellipse(sc([(x - 7, cy - 6), (x + 7, cy + 6)]), fill=BONE, outline=OL, width=lw(0.9))
    # the crown: short bone pipes standing out round the back of the skull, pointing back and out
    for i, a in enumerate((-150, -128, -106, 106, 128, 150)):
        ar = math.radians(a)
        bx, by = 84 + math.cos(ar) * 26, cy + math.sin(ar) * 34
        L = 26 + (i % 3) * 8
        tx, ty = bx + math.cos(ar) * L, by + math.sin(ar) * L
        bone_line(d, [(bx, by), (tx, ty)], 8.0)
        d.ellipse(sc([(tx - 4, ty - 4), (tx + 4, ty + 4)]), fill=OL)
        d.ellipse(sc([(tx - 2.6, ty - 2.6), (tx + 2.6, ty + 2.6)]), fill=VOID)
        glow(im, tx, ty, 5, GLOW, 0.8)
        d = ImageDraw.Draw(im)
    # the skull: a wide braincase narrowing to a long snout
    skull = [(66, cy - 30), (80, cy - 44), (102, cy - 46), (122, cy - 38), (150, cy - 24), (184, cy - 20), (206, cy - 18), (218, cy - 10),
             (220, cy), (218, cy + 10), (206, cy + 18), (184, cy + 20), (150, cy + 24), (122, cy + 38), (102, cy + 46), (80, cy + 44), (66, cy + 30)]
    d.polygon(sc(skull), fill=OL)
    d.polygon(sc([(x + (1.5 if x < 112 else -1.5), y + (1.5 if y < cy else -1.5)) for x, y in skull]), fill=BONE)
    # teeth: an overbite, long and uneven, out over both edges of the snout
    for s in (-1, 1):
        for k in range(8):
            x = 146 + k * 9 + rnd.uniform(-1, 1)
            y0 = cy + s * (24 - k * 0.7)
            L = rnd.uniform(5, 10) if k % 3 else rnd.uniform(10, 15)
            d.polygon(sc([(x - 2.4, y0), (x + 2.4, y0), (x + 0.6, y0 + s * L)]), fill=BONEL, outline=OL)
    # the bone's shape: the ridge down the middle, the nostril holes at the tip, cracks
    d.line(sc([(96, cy), (150, cy - 1), (204, cy)]), fill=BONED, width=lw(2.2))
    for s in (-1, 1):
        d.ellipse(sc([(200, cy + s * 7 - 4), (212, cy + s * 7 + 4)]), fill=VOID, outline=OL)
        d.line(sc([(134, cy + s * 14), (170, cy + s * 12), (196, cy + s * 10)]), fill=BONED, width=lw(1.0))
    for k in range(5):
        x, y = rnd.uniform(130, 196), cy + rnd.uniform(-14, 14)
        d.line(sc([(x, y), (x + rnd.uniform(4, 9), y + rnd.uniform(-4, 4)), (x + rnd.uniform(9, 14), y + rnd.uniform(-5, 5))]), fill=(110, 100, 86, 255), width=lw(0.8))
    # the hide, grey and torn, still on the braincase and torn back off the snout in rags
    hide = [(62, cy - 32), (78, cy - 46), (102, cy - 48), (124, cy - 40), (136, cy - 30), (128, cy - 20), (140, cy - 12), (126, cy - 4),
            (138, cy + 6), (124, cy + 14), (134, cy + 26), (124, cy + 40), (102, cy + 48), (78, cy + 46), (62, cy + 32)]
    d.polygon(sc(hide), fill=HIDE)
    for k in range(6):        # rags of it hanging loose forward
        y = cy + rnd.uniform(-34, 34)
        x = 126 + rnd.uniform(-4, 8)
        d.polygon(sc([(x, y - 3), (x + rnd.uniform(12, 22), y + rnd.uniform(-2, 2)), (x, y + 3)]), fill=HIDED)
    for k in range(5):
        x, y = rnd.uniform(70, 118), cy + rnd.uniform(-36, 36)
        t = blob(x, y, rnd.uniform(3, 7), rnd.uniform(2, 5), 12, rnd, 0.4)
        d.polygon(sc(t), fill=(40, 34, 50, 230))
    # the sockets, wide at the sides, empty but for the light down in them
    for s in (-1, 1):
        ex, ey = 112, cy + s * 34
        so = blob(ex, ey, 15, 10, 30, rnd, 0.08)
        d.polygon(sc(so), fill=OL)
        d.polygon(sc(blob(ex, ey, 13, 8.5, 30)), fill=VOID)
        glow(im, ex + 2, ey, 14, GLOW, 1.2)
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(ex - 2.6, ey - 2.6), (ex + 4.6, ey + 2.6)]), fill=GLOWC)
        d.arc(sc([(ex - 15, ey - 10), (ex + 15, ey + 10)]), 180 if s < 0 else 0, 360 if s < 0 else 180, fill=BONEL, width=lw(1.4))
    return outlined(im, 1.2)


def save_head(e):
    e = e.resize((224, 224), Image.LANCZOS)
    e.save(os.path.join(T, 'FishAnimal', 'Fish_Pit_Cantor_east.png'))
    e.rotate(90).save(os.path.join(T, 'FishAnimal', 'Fish_Pit_Cantor_north.png'))
    e.rotate(-90).save(os.path.join(T, 'FishAnimal', 'Fish_Pit_Cantor_south.png'))


def scene(head, segA, segB, tl, trail, px, size, bg=None):
    # the body laid along a trail of cell positions (neck first) the way CantorBody.Lay does, and the head over it;
    # px pixels a cell; returns the picture (for the icon, and for a preview of it on the floor)
    Segs, SegGap, WidthHead, WidthTail = 18, 2.1, 6.4, 2.2
    im = Image.new('RGBA', (size, size), bg or (0, 0, 0, 0))
    pos, dirs = [], []
    i, along, want = 0, 0.0, SegGap * 0.5
    a, b = trail[0], trail[1]
    seg = math.hypot(b[0] - a[0], b[1] - a[1])
    for k in range(Segs):
        while along + seg < want:
            along += seg; i += 1
            if i + 1 >= len(trail): break
            a, b = trail[i], trail[i + 1]; seg = math.hypot(b[0] - a[0], b[1] - a[1])
        if i + 1 >= len(trail): break
        t = (want - along) / seg if seg > 1e-4 else 0
        pos.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
        dx, dy = a[0] - b[0], a[1] - b[1]; L = math.hypot(dx, dy) or 1
        dirs.append((dx / L, dy / L))
        want += SegGap
    for k in range(len(pos) - 1, -1, -1):
        t = k / float(Segs - 1)
        w = WidthHead + (WidthTail - WidthHead) * t
        last = k == Segs - 1
        L = w * 1.6 if last else SegGap * 1.75
        x, y = pos[k]
        if last: x -= dirs[k][0] * L * 0.3; y -= dirs[k][1] * L * 0.3
        src = tl if last else (segA if k % 2 == 0 else segB)
        tex = src.resize((max(2, int(L * px)), max(2, int((w * 1.5 if last else w) * px))), Image.LANCZOS)
        ang = math.degrees(math.atan2(-dirs[k][1], dirs[k][0]))
        tex = tex.rotate(ang, expand=True, resample=Image.BICUBIC)
        im.alpha_composite(tex, (int(x * px - tex.width / 2), int(y * px - tex.height / 2)))
    # the head: its centre NeckOff ahead of the neck (trail[0]), facing along the first step
    dx, dy = trail[0][0] - trail[1][0], trail[0][1] - trail[1][1]; L = math.hypot(dx, dy)
    cx, cy = trail[0][0] + dx / L * 3.4, trail[0][1] + dy / L * 3.4
    h = head.resize((int(10 * px), int(10 * px)), Image.LANCZOS).rotate(math.degrees(math.atan2(-dy, dx)), expand=True, resample=Image.BICUBIC)
    im.alpha_composite(h, (int(cx * px - h.width / 2), int(cy * px - h.height / 2)))
    return im


def coil_trail(cx, cy, a0, turns=1.2, r0=7.0, r1=13.0):
    pts = []
    n = 400
    for i in range(n):
        f = i / float(n - 1)
        a = math.radians(a0 + f * 360 * turns)
        r = r0 + (r1 - r0) * f
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
    return pts


def icon(head, segA, segB, tl):
    px = 10
    tr = coil_trail(30, 30, -90, 0.95, 8.0, 15.0)
    im = scene(head, segA, segB, tl, tr, px, 60 * px)
    bb = im.getbbox(); im = im.crop(bb)
    side = max(im.size) + 12
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im, ((side - im.width) // 2, (side - im.height) // 2))
    out.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', 'Fish_Pit_Cantor.png'))
    return out


# ------------------------------------------------------------------------------------------------ the ghosts
GH = (196, 214, 236)


def ghost(view):
    W = 128
    im = canvas(W, W); d = ImageDraw.Draw(im)
    cx = 64
    # the robe, seated: wide at the bottom, gathered at the shoulders, frayed into smoke at the hem
    robe = [(cx - 20, 44), (cx - 30, 66), (cx - 40, 96), (cx - 44, 116), (cx - 30, 112), (cx - 18, 118), (cx - 4, 112), (cx + 8, 119), (cx + 22, 112), (cx + 34, 117), (cx + 44, 116), (cx + 40, 96), (cx + 30, 66), (cx + 20, 44)]
    if view == 'east':
        robe = [(cx - 14, 44), (cx - 26, 70), (cx - 34, 100), (cx - 36, 116), (cx - 22, 112), (cx - 8, 118), (cx + 6, 112), (cx + 20, 118), (cx + 34, 114), (cx + 36, 100), (cx + 24, 80), (cx + 18, 60), (cx + 16, 44)]
    d.polygon(sc(robe), fill=GH + (150,))
    # folds
    for k in (-1, 0, 1):
        x = cx + k * 14 + (4 if view == 'east' else 0)
        d.line(sc([(x, 60), (x + k * 6, 88), (x + k * 9, 112)]), fill=(150, 168, 196, 150), width=lw(1.6))
    # the hood
    if view == 'east':
        hood = blob(cx + 4, 36, 18, 22, 40)
        d.polygon(sc(hood), fill=GH + (190,))
        d.chord(sc([(cx + 2, 20), (cx + 28, 54)]), 290, 70, fill=(16, 18, 32, 235))                    # the face, side on, in the hood
        d.ellipse(sc([(cx + 17, 31), (cx + 21.4, 35.4)]), fill=(232, 242, 255, 255))
        d.ellipse(sc([(cx + 18, 40), (cx + 22.4, 47)]), fill=(2, 2, 8, 255))
        d.line(sc([(cx - 6, 16), (cx - 10, 40), (cx - 6, 56)]), fill=(150, 168, 196, 160), width=lw(1.4))
    elif view == 'south':
        hood = blob(cx, 36, 22, 24, 40)
        d.polygon(sc(hood), fill=GH + (190,))
        face = blob(cx, 40, 13, 16, 30)
        d.polygon(sc(face), fill=(16, 18, 32, 235))
        for s in (-1, 1):
            d.ellipse(sc([(cx + s * 6 - 2.4, 34), (cx + s * 6 + 2.4, 38.6)]), fill=(232, 242, 255, 255))
        d.ellipse(sc([(cx - 3.4, 44), (cx + 3.4, 53)]), fill=(2, 2, 8, 255))      # the mouth, open, silent
    else:
        hood = blob(cx, 36, 22, 24, 40)
        d.polygon(sc(hood), fill=GH + (200,))
        d.line(sc([(cx, 16), (cx, 58)]), fill=(150, 168, 196, 170), width=lw(1.4))
    # soft: a cold glow round it, and the hem going to smoke
    a = im.split()[3]
    halo = a.filter(ImageFilter.GaussianBlur(6 * S)).point(lambda v: int(v * 0.6))
    g = Image.new('RGBA', im.size, (170, 200, 255, 0))
    g.putalpha(halo)
    out = Image.new('RGBA', im.size, (0, 0, 0, 0))
    out.alpha_composite(g)
    out.alpha_composite(im)
    fade = Image.new('L', im.size, 255)
    fd = ImageDraw.Draw(fade)
    for i in range(30 * S):
        y = W * S - 1 - i
        fd.line([(0, y), (W * S, y)], fill=int(255 * (i / (30.0 * S))))
    out.putalpha(ImageChops.multiply(out.split()[3], fade))
    return out.resize((128, 128), Image.LANCZOS)


# ------------------------------------------------------------------------------------------------ the pages
def page(seed):
    rnd = random.Random(seed)
    W = 64
    im = canvas(W, W); d = ImageDraw.Draw(im)
    a = math.radians(rnd.uniform(-25, 25))
    c, s = math.cos(a), math.sin(a)
    def rot(p):
        x, y = p[0] - 32, p[1] - 32
        return (32 + x * c - y * s, 32 + x * s + y * c)
    sheet = [(10, 8), (54, 10), (56, 54), (12, 56)]
    sheet = [rot((x + rnd.uniform(-1.5, 1.5), y + rnd.uniform(-1.5, 1.5))) for x, y in sheet]
    d.polygon(sc(sheet), fill=(214, 204, 176, 255), outline=OL)
    corner = rnd.randrange(4)
    p = sheet[corner]
    d.polygon(sc([p, rot((10 + (8 if corner in (0, 3) else 36), 8 + (8 if corner < 2 else 40)))]), fill=(180, 168, 140, 255))
    for k in range(3):
        y0 = 16 + k * 13
        for j in range(5):
            d.line(sc([rot((14, y0 + j * 1.6)), rot((52, y0 + j * 1.6))]), fill=(90, 80, 70, 255), width=lw(0.35))
        for n in range(6):    # the one note, over and over
            x = 18 + n * 6
            q = rot((x, y0 + 4))
            d.ellipse(sc([(q[0] - 1.6, q[1] - 1.2), (q[0] + 1.6, q[1] + 1.2)]), fill=(30, 24, 22, 255))
            r = rot((x + 1.5, y0 - 2.5))
            d.line(sc([(q[0] + 1.4, q[1]), r]), fill=(30, 24, 22, 255), width=lw(0.5))
    st = Image.new('RGBA', im.size, (0, 0, 0, 0)); sd = ImageDraw.Draw(st)
    for k in range(4):        # water stains, laid over (not punched through)
        x, y = rnd.uniform(16, 48), rnd.uniform(14, 50)
        rr = rnd.uniform(3, 7)
        sd.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(150, 126, 90, 60))
    st.putalpha(ImageChops.multiply(st.split()[3], im.split()[3]))
    im.alpha_composite(st)
    return outlined(im, 0.6).resize((64, 64), Image.LANCZOS)


def save(im, *parts):
    p = os.path.join(*parts)
    os.makedirs(os.path.dirname(p), exist_ok=True)
    im.save(p)


A = segment(16302, True)
B = segment(16303, False)
TL = tail()
save(A.resize((160, 280), Image.LANCZOS), T, 'Cesspit', 'Cantor', 'CantorSegA.png')
save(B.resize((160, 280), Image.LANCZOS), T, 'Cesspit', 'Cantor', 'CantorSegB.png')
save(TL.resize((200, 200), Image.LANCZOS), T, 'Cesspit', 'Cantor', 'CantorTail.png')
H = head_east()
save_head(H)
icon(H, A, B, TL)
if len(sys.argv) > 3:          # a preview on the floor, at the game's size (sys.argv[3]: where to put it)
    px = 16
    tr = [(46 - 0.25 * i, 24 + 9 * math.sin(i * 0.035)) for i in range(0, 200)]
    scene(H, A.resize((160, 280)), B.resize((160, 280)), TL.resize((200, 200)), tr, px, 64 * px, (88, 80, 70, 255)).save(sys.argv[3])
for v in ('south', 'north', 'east'):
    save(ghost(v), T, 'Cesspit', 'Cantor', 'ChoirGhost_' + v + '.png')
for i, k in enumerate('ABC'):
    save(page(16320 + i), TS, 'Cesspit', 'Features', 'ChoirPages', 'ChoirPages' + k + '.png')
