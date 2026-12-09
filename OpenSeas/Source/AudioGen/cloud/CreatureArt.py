# Pictures of the cesspit's creatures that are not fish (crab, octopus, jellyfish, turtle, seal, whale, serpent,
# ammonite, sea scorpion, long-necked reptile), made in a cloud session with Pillow, in the same look as the fish
# (FishArt.cs): flat colour, a dark outline, light from the upper left. Run from the mod's root:
#   python3 Source/AudioGen/cloud/CreatureArt.py                 (every creature)
#   python3 Source/AudioGen/cloud/CreatureArt.py Fish_Pit_X ...  (some of them, by defName)
#   python3 Source/AudioGen/cloud/CreatureArt.py sheet           (also a contact sheet in the scratch folder given)
# Each creature is drawn from above, head down (the south view), and, for the long-bodied ones, from the side, head
# right (the east view); the north view is the south one turned over, and a creature with no side view shows its
# top view turned head right. Writes Textures/OpenSeas/FishAnimal/<def>_east/_south/_north.png (224 px) and the
# item's picture, Textures/OpenSeas/Cesspit/Fish/<def>.png (128 px, the east view).
import math, os, sys
from PIL import Image, ImageDraw, ImageFilter, ImageOps

N = 896                       # drawn at four times the size, then made smaller
OL = (22, 20, 28, 255)
W = 10
ANIMAL = 'Textures/OpenSeas/FishAnimal/'
ITEM = 'Textures/OpenSeas/Cesspit/Fish/'

def C(h, a=255):
    h = h.lstrip('#')
    return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)

def lit(c, k): return tuple(int(c[i] + (255 - c[i]) * k) for i in range(3)) + (c[3],)
def dim(c, k): return tuple(int(c[i] * (1 - k)) for i in range(3)) + (c[3],)

# ---- shapes, in units: x and y from -1 to 1, y down
def ell(cx, cy, rx, ry, a=0.0, n=64, a0=0.0, a1=2 * math.pi, bump=None):
    pts = []
    ca, sa = math.cos(a), math.sin(a)
    for i in range(n):
        t = a0 + (a1 - a0) * i / float(n if a1 - a0 >= 2 * math.pi - 1e-6 else n - 1)
        k = 1.0 if bump is None else bump(t)
        x, y = rx * math.cos(t) * k, ry * math.sin(t) * k
        pts.append((cx + x * ca - y * sa, cy + x * sa + y * ca))
    return pts

def tube(spine, radii, caps=True):
    # an outline round a line of points, as thick as radii says at each
    L, R = [], []
    n = len(spine)
    for i in range(n):
        a = spine[max(0, i - 1)]; b = spine[min(n - 1, i + 1)]
        tx, ty = b[0] - a[0], b[1] - a[1]
        m = math.hypot(tx, ty) or 1.0
        nx, ny = -ty / m, tx / m
        r = radii[i]
        L.append((spine[i][0] + nx * r, spine[i][1] + ny * r))
        R.append((spine[i][0] - nx * r, spine[i][1] - ny * r))
    out = list(L)
    if caps:
        out += cap(spine[-1], spine[-2], radii[-1])
    out += R[::-1]
    if caps:
        out += cap(spine[0], spine[1], radii[0])
    return out

def cap(p, q, r):
    # a half circle round p, facing away from q
    a = math.atan2(p[1] - q[1], p[0] - q[0])
    return [(p[0] + r * math.cos(a + math.pi / 2 - math.pi * i / 8.0), p[1] + r * math.sin(a + math.pi / 2 - math.pi * i / 8.0)) for i in range(1, 8)]

def path(f, n=40):
    return [f(i / float(n - 1)) for i in range(n)]

def taper(n, r0, r1, p=1.0):
    return [r0 + (r1 - r0) * (i / float(n - 1)) ** p for i in range(n)]

def spindle(x0, x1, top, bot, n=60):
    # a body along x: top(t) and bot(t) give how far above and below the middle line it goes, t from 0 (x0) to 1
    up = [(x0 + (x1 - x0) * i / float(n - 1), -top(i / float(n - 1))) for i in range(n)]
    dn = [(x0 + (x1 - x0) * i / float(n - 1), bot(i / float(n - 1))) for i in range(n)]
    return up + dn[::-1]

def turn(pts, a, cx=0.0, cy=0.0):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]

def move(pts, dx, dy): return [(x + dx, y + dy) for x, y in pts]
def flipx(pts): return [(-x, y) for x, y in pts]
def swapxy(pts): return [(y, x) for x, y in pts]

def hump(t, peak=0.45, blunt=0.6):
    # 0 at both ends, 1 at peak; blunt rounds the front end
    if t < peak:
        u = t / peak
        return math.pow(max(0.0, math.sin(u * math.pi / 2)), blunt)
    u = (t - peak) / (1 - peak)
    return math.cos(u * math.pi / 2)

class Pic:
    def __init__(self, k=0.46):
        self.k = k
        self.im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
        self.glow = Image.new('RGBA', (N, N), (0, 0, 0, 0))

    def P(self, x, y): return (N / 2.0 + x * N * self.k, N / 2.0 + y * N * self.k)
    def Q(self, pts): return [self.P(x, y) for x, y in pts]
    def px(self, u): return u * N * self.k

    def part(self, pts, col, deco=None, ol=True, shade=True, rim=0.1):
        # one part of a body: its colour, shaded from the upper left, its markings kept inside it, and an outline
        q = self.Q(pts)
        mask = Image.new('L', (N, N), 0)
        ImageDraw.Draw(mask).polygon(q, fill=255)
        box = mask.getbbox()
        if box is None: return
        layer = Image.new('RGBA', (N, N), (0, 0, 0, 0))
        d = ImageDraw.Draw(layer)
        size = min(box[2] - box[0], box[3] - box[1])
        if shade:
            d.polygon(q, fill=dim(col, 0.28))
            s = size * rim
            d.polygon([(x - s * 0.6, y - s) for x, y in q], fill=col)
            cx, cy = (box[0] + box[2]) / 2.0, (box[1] + box[3]) / 2.0
            k = 0.55
            d.polygon([(cx + (x - cx) * k - size * 0.12, cy + (y - cy) * k - size * 0.16) for x, y in q], fill=lit(col, 0.16))
        else:
            d.polygon(q, fill=col)
        if deco: deco(d, self)
        a = layer.split()[3]
        layer.putalpha(Image.composite(a, Image.new('L', (N, N), 0), mask))
        if col[3] < 255:
            layer.putalpha(layer.split()[3].point(lambda v: v * col[3] // 255))
        self.im = Image.alpha_composite(self.im, layer)
        if ol:
            ImageDraw.Draw(self.im).polygon(q, outline=OL, width=W)

    def line(self, pts, col, w, d=None):
        (d or ImageDraw.Draw(self.im)).line(self.Q(pts), fill=col, width=int(w), joint='curve')

    def dot(self, x, y, r, col, d=None, ol=None):
        cx, cy = self.P(x, y); rr = self.px(r)
        (d or ImageDraw.Draw(self.im)).ellipse([cx - rr, cy - rr, cx + rr, cy + rr], fill=col, outline=ol, width=W // 2 if ol else 0)

    def eye(self, x, y, r, iris=(10, 10, 14, 255), white=True):
        if white:
            self.dot(x, y, r, (245, 245, 240, 255), ol=OL)
            self.dot(x + r * 0.15, y + r * 0.1, r * 0.55, iris)
        else:
            self.dot(x, y, r, iris, ol=OL)
        self.dot(x - r * 0.25, y - r * 0.3, r * 0.22, (255, 255, 255, 230))

    def shine(self, x, y, r, col):
        # something that gives off light: drawn now, with a soft glow over it at the end
        self.dot(x, y, r, col)
        cx, cy = self.P(x, y); rr = self.px(r) * 2.6
        ImageDraw.Draw(self.glow).ellipse([cx - rr, cy - rr, cx + rr, cy + rr], fill=col[:3] + (150,))

    def done(self):
        g = self.glow.filter(ImageFilter.GaussianBlur(N / 60.0))
        g.putalpha(g.split()[3].point(lambda v: v * 6 // 10))
        im = Image.alpha_composite(self.im, g)
        return im.resize((224, 224), Image.LANCZOS)

# ======================================================================== the creatures

def coralback_top(p, shell=None, leg=None, knobbed=True, mottle=None):
    # the coral-backed crab, from above, claws down (and others of the crab's shape, in their own colours)
    shell, leg = shell or C('d9543a'), leg or C('b23f2b')
    for s in (-1, 1):
        for i in range(4):
            ry = -0.16 + i * 0.1
            knee = (s * (0.66 + 0.04 * i), ry - 0.12 + i * 0.05)
            tip = (s * (0.88 - 0.03 * i), ry + 0.08 + i * 0.07)
            sp = [(s * 0.3, ry), ((s * 0.3 + knee[0]) / 2, (ry + knee[1]) / 2 - 0.02), knee, ((knee[0] + tip[0]) / 2 + s * 0.02, (knee[1] + tip[1]) / 2), tip]
            p.part(tube(sp, [0.05, 0.048, 0.042, 0.03, 0.014]), leg, rim=0.05)
    for s in (-1, 1):
        big = 1.25 if s > 0 else 1.0
        p.part(tube([(s * 0.22, 0.2), (s * 0.42, 0.36), (s * 0.4, 0.52)], [0.06, 0.055, 0.06]), leg, rim=0.05)
        cx, cy = s * 0.36, 0.62
        p.part(tube([(cx + s * 0.06, cy + 0.08), (s * 0.43, 0.82), (s * 0.36, 0.95)], taper(3, 0.06 * big, 0.016)), shell, rim=0.06)
        p.part(tube([(cx - s * 0.04, cy + 0.08), (s * 0.2, 0.82), (s * 0.22, 0.92)], taper(3, 0.05 * big, 0.014)), shell, rim=0.06)
        p.part(ell(cx, cy, 0.15 * big, 0.12 * big, s * 0.5), shell)
        p.dot(cx - 0.04 * s, cy - 0.03, 0.025, lit(shell, 0.35))
    for s in (-1, 1):
        p.line([(s * 0.09, 0.27), (s * 0.12, 0.38)], OL, W * 1.6)
        p.dot(s * 0.12, 0.39, 0.035, (12, 12, 16, 255), ol=OL)
        p.dot(s * 0.13, 0.38, 0.01, (255, 255, 255, 255))
    knobs = [(-0.2, -0.12, 0.06, 'f07ab8'), (0.05, -0.18, 0.07, 'b06ad8'), (0.22, -0.05, 0.05, 'ffd066'), (-0.05, 0.02, 0.05, 'f07ab8'),
             (0.18, 0.12, 0.04, '7fd8d0'), (-0.25, 0.08, 0.045, 'ffd066'), (0.3, -0.16, 0.035, '7fd8d0'), (-0.32, -0.04, 0.03, 'b06ad8')]
    def deco(d, p):
        if mottle:
            for x, y, r in ((-0.2, -0.1, 0.09), (0.12, -0.15, 0.07), (0.24, 0.05, 0.08), (-0.05, 0.08, 0.06), (-0.3, 0.1, 0.05), (0.02, -0.02, 0.05)):
                p.dot(x, y, r, mottle, d)
        if not knobbed: return
        for x, y, r, c in knobs:
            p.dot(x, y, r, dim(C(c), 0.25), d)
            p.dot(x - r * 0.25, y - r * 0.25, r * 0.6, C(c), d)
            p.dot(x - r * 0.4, y - r * 0.45, r * 0.22, (255, 255, 255, 200), d)
    p.part(ell(0, 0, 0.43, 0.31, bump=lambda t: 1 + (0.05 * math.cos(9 * t) if math.sin(t) > 0.2 else 0)), shell, deco)

def lamplighter_top(p, skin=None, light=None, glow=True):
    # the lamplighter octopus, from above: mantle at the back, eight arms curling forward, lights along them
    skin = skin or C('22707a')
    light = light or C('ffe27a')
    spots = []
    angles = [-150, -120, -80, -45, 45, 80, 120, 150]
    for k, a in enumerate(angles):
        base = math.radians(90 + a * 0.62)
        curl = (1 if a > 0 else -1) * (0.9 + 0.15 * (k % 3))
        def f(t, base=base, curl=curl):
            ang = base + curl * t * t * 1.4
            r = 0.12 + 0.66 * t
            return (math.cos(ang) * r * 0.95, 0.16 + math.sin(ang) * r * 0.85)
        sp = path(f, 26)
        p.part(tube(sp, taper(26, 0.105, 0.016, 0.9)), skin, rim=0.04)
        for j in (8, 14, 19, 23):
            spots.append(sp[j] + (0.022 - j * 0.0006,))
    p.part(ell(0, 0.13, 0.25, 0.19), skin)
    def deco(d, p):
        for x, y, r in ((-0.1, -0.3, 0.035), (0.08, -0.42, 0.03), (0.12, -0.18, 0.028), (-0.06, -0.55, 0.025), (0.0, -0.08, 0.03)):
            p.dot(x, y, r * 1.6, dim(skin, 0.3), d)
    p.part(ell(0, -0.3, 0.27, 0.42, bump=lambda t: 1 + 0.06 * math.cos(2 * t)), skin, deco)
    for s in (-1, 1):
        p.eye(s * 0.17, 0.12, 0.065, iris=lit(light, 0.1))
    for x, y, r in spots:
        if glow: p.shine(x, y, r, light)
        else: p.dot(x, y, r, light)
    for x, y in ((-0.1, -0.3), (0.08, -0.42), (0.12, -0.18), (-0.06, -0.55), (0.0, -0.08)):
        if glow: p.shine(x, y, 0.025, lit(light, 0.4))
        else: p.dot(x, y, 0.025, lit(light, 0.4))

JELLY = dict(bell=C('ffa6d6', 205), thread=(255, 170, 215, 150), arm=C('e861a8', 200), canal=(255, 210, 235, 200), gonad=(214, 70, 170, 220), core=C('fff0b0'))
SULPHUR_BELL = dict(bell=C('e8e070', 190), thread=(230, 230, 120, 150), arm=C('b8c040', 200), canal=(250, 250, 200, 200), gonad=(150, 170, 40, 220), core=C('f4ff9a'))

def lanternjelly_top(p, bell=None, thread=None, arm=None, canal=None, gonad=None, core=None):
    # the lantern jelly, from above: a pink bell with a light inside, frilled rim, threads spread round it
    bell = bell or JELLY['bell']; thread = thread or JELLY['thread']; canal = canal or JELLY['canal']; gonad = gonad or JELLY['gonad']; core = core or JELLY['core']
    d = ImageDraw.Draw(p.im)
    for i in range(20):
        a = i * 2 * math.pi / 20 + 0.1
        sp = path(lambda t, a=a: ((0.5 + 0.42 * t) * math.cos(a + 0.25 * math.sin(t * 7)), (0.5 + 0.42 * t) * math.sin(a + 0.25 * math.sin(t * 7))), 16)
        p.line(sp, thread, 5)
    def deco(dd, p):
        for i in range(8):
            a = i * math.pi / 4
            p.line([(0.12 * math.cos(a), 0.12 * math.sin(a)), (0.5 * math.cos(a), 0.5 * math.sin(a))], canal, 6, dd)
        for i in range(4):
            a = i * math.pi / 2 + math.pi / 4
            dd.polygon(p.Q(ell(0.2 * math.cos(a), 0.2 * math.sin(a), 0.1, 0.06, a + math.pi / 2)), fill=gonad)
    p.part(ell(0, 0, 0.58, 0.58, bump=lambda t: 1 + 0.035 * math.cos(16 * t)), bell, deco)
    p.shine(0, 0, 0.1, core)

def lanternjelly_side(p, bell=None, thread=None, arm=None, canal=None, gonad=None, core=None):
    # from the side, drifting right: the bell in front, the threads and frilled arms trailing behind it
    bell = bell or JELLY['bell']; thread = thread or JELLY['thread']; arm = arm or JELLY['arm']; canal = canal or JELLY['canal']; core = core or JELLY['core']
    for i in range(9):
        y0 = -0.32 + i * 0.08
        sp = path(lambda t, y0=y0, i=i: (0.02 - 0.98 * t, y0 * (1 + 0.3 * t) + 0.06 * math.sin(t * 9 + i)), 30)
        p.line(sp, thread, 5)
    for k in range(3):
        y0 = -0.12 + k * 0.12
        sp = path(lambda t, y0=y0, k=k: (0.05 - 0.7 * t, y0 + 0.08 * math.sin(t * 6 + k * 2)), 24)
        p.part(tube(sp, taper(24, 0.06, 0.02)), arm, rim=0.05)
    def deco(d, p):
        for i in range(5):
            y = -0.36 + i * 0.18
            p.line([(0.08, y * 0.9), (0.3, y * 0.5), (0.52, 0.0)], canal, 6, d)
    top = lambda t: 0.48 * math.pow(math.sin(math.pi * (0.5 * t + 0.5)), 0.6) if t < 0.999 else 0.0
    pts = ell(0.06, 0, 0.5, 0.48, a0=-math.pi / 2, a1=math.pi / 2, n=48, bump=lambda t: 1 + 0.03 * math.cos(10 * t))
    pts += [(0.02 + 0.04 * math.sin(i), 0.48 - i * 0.96 / 11.0) for i in range(12)]
    p.part(pts, bell, deco)
    p.shine(0.26, 0, 0.09, core)

def frostshell_top(p, shell=None, skin=None, seam=(228, 244, 252, 255), spot=(240, 250, 255, 200)):
    # the frostshell turtle, from above: a pale blue shell of plates, wide front flippers, head down
    shell, skin = shell or C('9fc6d8'), skin or C('5f8494')
    for s in (-1, 1):
        p.part(tube(path(lambda t, s=s: (s * (0.28 + 0.6 * t), 0.22 + 0.1 * t - 0.42 * t * t), 18), [0.1 * math.sin(math.pi * (0.15 + 0.85 * i / 17.0)) + 0.02 for i in range(18)]), skin, rim=0.06,
               deco=lambda d, p, s=s: [p.dot(s * (0.4 + 0.1 * k), 0.2 - 0.05 * k, 0.018, lit(skin, 0.4), d) for k in range(4)])
        p.part(tube([(s * 0.24, -0.44), (s * 0.36, -0.56), (s * 0.44, -0.66)], [0.07, 0.07, 0.03]), skin, rim=0.06)
    p.part(tube([(0, -0.5), (0, -0.66), (0.02, -0.74)], [0.06, 0.04, 0.01]), skin)
    p.part(tube([(0, 0.4), (0, 0.55), (0, 0.66)], [0.1, 0.12, 0.1]), skin)
    for s in (-1, 1):
        p.eye(s * 0.085, 0.62, 0.035, white=False)
    def deco(d, p):
        lines = [[(-0.14, -0.38), (-0.14, 0.38)], [(0.14, -0.38), (0.14, 0.38)], [(-0.14, -0.13), (0.14, -0.13)], [(-0.14, 0.13), (0.14, 0.13)],
                 [(-0.14, -0.13), (-0.4, -0.1)], [(0.14, -0.13), (0.4, -0.1)], [(-0.14, 0.13), (-0.38, 0.18)], [(0.14, 0.13), (0.38, 0.18)]]
        for l in lines:
            p.line(l, seam, 9, d)
        for x, y, r in ((-0.25, -0.3, 0.05), (0.27, 0.0, 0.04), (0.02, 0.0, 0.05), (-0.28, 0.28, 0.035), (0.22, -0.32, 0.03), (0.05, 0.3, 0.03)):
            p.dot(x, y, r, spot, d)
    p.part(ell(0, -0.04, 0.42, 0.5, bump=lambda t: 1 + 0.02 * math.cos(12 * t)), shell, deco)

def kelpseal_side(p, fur=None, belly=None, spot=None):
    # the kelp seal, from the side, swimming right
    fur, belly = fur or C('8a6a45'), belly or C('dcc58f')
    p.part(tube([(0.18, 0.14), (0.06, 0.3), (-0.06, 0.42)], [0.07, 0.06, 0.03]), dim(fur, 0.15), rim=0.05)
    for s in (-1, 1):
        p.part([(-0.72, 0.03), (-1.0, 0.03 + s * 0.2), (-0.93, 0.03 + s * 0.05), (-0.98, 0.03), (-0.93, 0.03 - s * 0.0)], dim(fur, 0.1), rim=0.05)
    body = spindle(-0.8, 0.8, lambda t: 0.27 * hump(t, 0.55, 0.9) + 0.01, lambda t: 0.25 * hump(t, 0.5, 0.9) + 0.01)
    def deco(d, p):
        d.polygon(p.Q(spindle(-0.75, 0.75, lambda t: -0.06 - 0.02 * t, lambda t: 0.3 * hump(t, 0.5, 0.9))), fill=belly)
        for x, y, r in ((-0.4, -0.12, 0.035), (-0.15, -0.18, 0.03), (0.1, -0.15, 0.03), (-0.55, -0.05, 0.025), (-0.25, -0.02, 0.025), (0.25, -0.1, 0.022)):
            p.dot(x, y, r, spot or dim(fur, 0.35), d)
    p.part(body, fur, deco)
    p.part(tube([(0.3, 0.1), (0.2, 0.3), (0.1, 0.42)], [0.08, 0.07, 0.03]), fur, rim=0.05)
    p.eye(0.56, -0.07, 0.05, white=False)
    p.dot(0.79, 0.0, 0.025, OL)
    for k in range(4):
        p.line([(0.72, 0.04 + k * 0.012), (0.9, -0.02 + k * 0.05)], (240, 236, 220, 230), 4)

def kelpseal_top(p, fur=None, belly=None, spot=None):
    fur, belly = fur or C('8a6a45'), belly or C('dcc58f')
    for s in (-1, 1):
        p.part([(s * 0.04, -0.72), (s * 0.24, -1.0), (s * 0.08, -0.92), (s * 0.02, -0.98)], dim(fur, 0.1), rim=0.05)
        p.part(tube([(s * 0.16, 0.24), (s * 0.32, 0.12), (s * 0.44, -0.02)], [0.07, 0.06, 0.03]), fur, rim=0.05)
    body = swapxy(spindle(-0.8, 0.82, lambda t: 0.22 * hump(t, 0.5, 0.8) + 0.01, lambda t: 0.22 * hump(t, 0.5, 0.8) + 0.01))
    def deco(d, p):
        for x, y, r in ((-0.08, -0.3, 0.03), (0.07, -0.1, 0.03), (-0.05, 0.1, 0.025), (0.05, -0.45, 0.025), (0.0, 0.3, 0.02)):
            p.dot(x, y, r, spot or dim(fur, 0.35), d)
    p.part(body, fur, deco)
    for s in (-1, 1):
        p.eye(s * 0.08, 0.6, 0.04, white=False)
        p.line([(s * 0.04, 0.74), (s * 0.18, 0.8)], (240, 236, 220, 230), 4)
        p.line([(s * 0.04, 0.76), (s * 0.16, 0.86)], (240, 236, 220, 230), 4)

def mourningwhale_side(p, skin=None, belly=None, stars=None, tusk=None, mottle=None, plain=False, patch=None, dorsal=False, scars=None):
    # the mourning whale, from the side: slate and white, a long white fin, pale streaks from its eye like tears
    skin, belly = skin or C('3f4a5a'), belly or C('c9d0d8')
    p.part([(-0.76, -0.02), (-0.98, -0.16), (-0.93, -0.03), (-0.99, 0.08), (-0.76, 0.03)], skin, rim=0.05)
    body = spindle(-0.82, 0.9, lambda t: 0.27 * hump(t, 0.62, 0.45) + 0.012, lambda t: 0.3 * hump(t, 0.6, 0.5) + 0.012)
    def deco(d, p):
        d.polygon(p.Q(spindle(-0.6, 0.88, lambda t: -0.08, lambda t: 0.33 * hump(t, 0.6, 0.5))), fill=belly)
        if patch:
            p.part(ell(0.44, -0.1, 0.12, 0.05, -0.15), patch, ol=False, shade=False)
            d.polygon(p.Q(ell(0.44, -0.1, 0.12, 0.05, -0.15)), fill=patch)
        if plain: return
        for k in range(8):
            x = 0.38 + k * 0.06
            p.line([(x, 0.13 + k * 0.004), (x - 0.25, 0.22)], dim(belly, 0.25), 5, d)
        for k in range(3):
            p.line([(0.52 - k * 0.02, -0.0), (0.4 - k * 0.04, 0.1 + k * 0.02), (0.2 - k * 0.05, 0.14 + k * 0.02)], (215, 225, 235, 200), 6, d)
        for x, y in ((0.74, -0.12), (0.8, -0.08), (0.7, -0.17), (0.66, -0.1), (-0.3, -0.18)):
            p.dot(x, y, 0.02, (205, 205, 195, 255), d)
        p.dot(-0.05, -0.2, 0.045, lit(skin, 0.2), d)
    p.part(body, skin, deco)
    p.part(tube(path(lambda t: (0.32 - 0.36 * t, 0.16 + 0.42 * t - 0.05 * t * t), 20), [0.07 * math.sin(math.pi * (0.2 + 0.8 * i / 19.0)) + 0.012 for i in range(20)]), belly, rim=0.05)
    if scars:
        for x, y in ((0.6, -0.14), (0.7, -0.06), (0.46, -0.2), (0.3, -0.18), (0.78, 0.0)):
            p.dot(x, y, 0.03, scars, ol=None)
            p.dot(x, y, 0.018, skin)
        for x, y in ((0.0, -0.18), (-0.25, -0.14), (0.2, -0.2)):
            p.line([(x, y), (x + 0.14, y + 0.05)], scars, 4)
    if dorsal:
        p.part([(-0.16, -0.22), (-0.06, -0.7), (0.06, -0.24)], skin, rim=0.05)
    elif not plain:
        p.part([(-0.05, -0.23), (-0.16, -0.36), (-0.2, -0.25)], skin, rim=0.05)
    p.eye(0.53, 0.02, 0.028, white=False)
    if stars:
        for x, y in ((-0.5, -0.08), (-0.3, -0.16), (-0.1, -0.2), (0.1, -0.18), (0.3, -0.12), (-0.2, -0.05), (0.0, -0.1), (0.2, -0.04), (-0.6, 0.0)):
            p.shine(x, y, 0.014, stars)
    if mottle:
        for x, y, r in ((-0.5, -0.1, 0.03), (-0.3, -0.18, 0.025), (-0.05, -0.2, 0.03), (0.15, -0.16, 0.025), (0.35, -0.1, 0.02), (-0.2, -0.06, 0.02), (0.05, -0.08, 0.02)):
            p.dot(x, y, r, mottle)
    if tusk:
        p.part(tube(path(lambda t: (0.86 + 0.66 * t, 0.03 - 0.06 * t), 20), [0.05 - 0.04 * i / 19.0 for i in range(20)]), tusk, rim=0.05)
        for k in range(9):
            x = 0.92 + k * 0.065
            p.line([(x, -0.02 - 0.006 * k), (x + 0.03, 0.06 - 0.006 * k)], dim(tusk, 0.35), 5)

def mourningwhale_top(p, skin=None, belly=None, stars=None, tusk=None, mottle=None, plain=False, patch=None, dorsal=False, scars=None):
    skin, belly = skin or C('3f4a5a'), belly or C('c9d0d8')
    p.part([(0, -0.74), (-0.36, -0.98), (-0.1, -0.9), (0, -0.82), (0.1, -0.9), (0.36, -0.98)], skin, rim=0.05)
    for s in (-1, 1):
        p.part(tube(path(lambda t, s=s: (s * (0.16 + 0.58 * t), 0.22 - 0.32 * t), 20), [0.055 * math.sin(math.pi * (0.2 + 0.8 * i / 19.0)) + 0.012 for i in range(20)]), belly, rim=0.05)
    body = swapxy(spindle(-0.82, 0.92, lambda t: 0.2 * hump(t, 0.6, 0.45) + 0.01, lambda t: 0.2 * hump(t, 0.6, 0.45) + 0.01))
    def deco(d, p):
        if patch:
            for s in (-1, 1):
                d.polygon(p.Q(ell(s * 0.12, 0.5, 0.05, 0.1)), fill=patch)
        if not plain:
            for x, y in ((0.03, 0.7), (-0.04, 0.74), (0.06, 0.62), (-0.08, 0.66), (0.0, 0.8)):
                p.dot(x, y, 0.02, (205, 205, 195, 255), d)
        p.line([(0, -0.3), (0, 0.2)], lit(skin, 0.12), 8, d)
        p.dot(0, 0.5, 0.025, dim(skin, 0.5), d)
    p.part(body, skin, deco)
    if dorsal:
        p.part(ell(0, -0.05, 0.04, 0.2), dim(skin, 0.2), rim=0.05)
    if scars:
        for x, y in ((0.05, 0.6), (-0.06, 0.7), (0.07, 0.45), (-0.05, 0.3)):
            p.dot(x, y, 0.028, scars)
            p.dot(x, y, 0.016, skin)
    for s in (-1, 1):
        if not plain: p.line([(s * 0.13, 0.55), (s * 0.15, 0.4), (s * 0.17, 0.2)], (215, 225, 235, 200), 6)
    if stars:
        for x, y in ((-0.06, -0.5), (0.05, -0.3), (-0.08, -0.1), (0.07, 0.05), (-0.03, 0.2), (0.04, -0.62), (0.0, 0.35), (-0.1, -0.35)):
            p.shine(x, y, 0.014, stars)
    if mottle:
        for x, y, r in ((-0.06, -0.45, 0.025), (0.06, -0.25, 0.03), (-0.07, -0.05, 0.025), (0.05, 0.12, 0.02), (-0.03, 0.3, 0.02)):
            p.dot(x, y, r, mottle)
    if tusk:
        p.part(tube(path(lambda t: (0.02, 0.9 + 0.64 * t), 20), [0.05 - 0.04 * i / 19.0 for i in range(20)]), tusk, rim=0.05)

def rimeserpent(p, side, body=None, band=None, crest=None, iris=None, spots=False, glow=None):
    # the rime serpent: long and frost-white, dark bands, a pale crest, red eyes; it bites (and others of its shape)
    body, band, crest = body or C('cfe6f2'), band or C('2c4d6b'), crest or C('7fd3ff')
    iris = iris or C('ff3a3a')
    if side:
        sp = path(lambda t: (0.72 - 1.68 * t, 0.26 * math.sin(t * 2.4 * math.pi) * (0.4 + 0.6 * t)), 70)
    else:
        sp = path(lambda t: (0.34 * math.sin(t * 2.3 * math.pi) * (0.35 + 0.65 * t), 0.72 - 1.68 * t), 70)
    rad = [0.1 * (1 - math.pow(i / 69.0, 1.6)) + 0.012 for i in range(70)]
    def deco(d, p):
        if spots:
            for i in range(4, 66, 3):
                p.dot(sp[i][0] + 0.03 * math.sin(i * 1.7) * rad[i] * 8, sp[i][1] + 0.03 * math.cos(i * 2.3) * rad[i] * 8, rad[i] * 0.35, band, d)
            return
        for i in range(6, 66, 6):
            a, b = sp[i - 1], sp[i + 1]
            tx, ty = b[0] - a[0], b[1] - a[1]
            m = math.hypot(tx, ty)
            nx, ny = -ty / m, tx / m
            r = rad[i] * 1.3
            p.line([(sp[i][0] - nx * r, sp[i][1] - ny * r), (sp[i][0] + nx * r, sp[i][1] + ny * r)], band, 16, d)
        p.line(sp[3:60], crest, 9, d)
    p.part(tube(sp, rad), body, deco)
    for i in range(8, 60, 7):
        a, b = sp[i - 1], sp[i + 1]
        tx, ty = b[0] - a[0], b[1] - a[1]
        m = math.hypot(tx, ty)
        nx, ny = -ty / m, tx / m
        if side:
            if ny > 0: nx, ny = -nx, -ny
            r = rad[i]
            p.part([(sp[i][0] + nx * r * 0.8 - tx / m * 0.03, sp[i][1] + ny * r * 0.8 - ty / m * 0.03), (sp[i][0] + nx * (r + 0.07), sp[i][1] + ny * (r + 0.07)), (sp[i][0] + nx * r * 0.8 + tx / m * 0.03, sp[i][1] + ny * r * 0.8 + ty / m * 0.03)], crest, shade=False)
    hx, hy = sp[0]
    if side:
        p.part(ell(hx + 0.05, hy, 0.17, 0.1, 0.1), body)
        for k in range(3):
            p.part([(hx + 0.1 + k * 0.035, hy + 0.05), (hx + 0.115 + k * 0.035, hy + 0.11), (hx + 0.13 + k * 0.035, hy + 0.05)], (250, 250, 245, 255), shade=False)
        p.line([(hx - 0.02, hy + 0.03), (hx + 0.2, hy + 0.04)], OL, 7)
        p.eye(hx + 0.1, hy - 0.035, 0.03, iris=iris, white=False)
    else:
        p.part(ell(hx, hy + 0.05, 0.12, 0.17), body)
        for s in (-1, 1):
            p.part([(hx + s * 0.04, hy + 0.17), (hx + s * 0.03, hy + 0.27), (hx + s * 0.07, hy + 0.17)], (250, 250, 245, 255), shade=False)
            p.eye(hx + s * 0.075, hy + 0.1, 0.03, iris=iris, white=False)

    if glow:
        for i in range(10, 64, 9):
            p.shine(sp[i][0], sp[i][1], rad[i] * 0.3, glow)

def rimeserpent_top(p): rimeserpent(p, False)
def rimeserpent_side(p): rimeserpent(p, True)
WYRM = dict(body=C('1c1a26'), band=C('3a2f5c'), crest=C('8a5cff'), iris=C('d8b0ff'), glow=C('b48cff'))
MORAY = dict(body=C('5b7a2e'), band=C('e8d35a'), crest=C('7c9a3a'), iris=C('f2e070'), spots=True)
HAG = dict(body=C('d99aa0'), band=C('b8737c'), crest=C('e8b4b8'), iris=C('3a2a2a'), spots=True)

def cobble_top(p): coralback_top(p, C('8c8a84'), C('6c6a66'), False, C('a9a59a'))

# ---- the moon cuttlefish: an oval body in a frilled fin, ten short arms, zebra bands that move
def cuttle_top(p, body=C('b9b6d8'), band=C('6a5c9a'), fin=C('e6e2f6', 210)):
    p.part(ell(0, -0.12, 0.36, 0.62, bump=lambda t: 1 + 0.04 * math.cos(14 * t)), fin, shade=False)
    for k in range(10):
        a = math.radians(90 + (k - 4.5) * 9)
        ln = 0.42 if k in (3, 6) else 0.26
        sp = path(lambda t, a=a, ln=ln: (math.cos(a) * (0.05 + ln * t) * 1.4, 0.48 + math.sin(a) * ln * t), 12)
        p.part(tube(sp, taper(12, 0.06, 0.02)), body, rim=0.05)
    def deco(d, p):
        for k in range(9):
            y = -0.58 + k * 0.12
            p.line([(-0.3, y), (-0.1, y + 0.04 * math.sin(k)), (0.1, y - 0.03), (0.3, y + 0.02)], band, 12, d)
    p.part(ell(0, -0.1, 0.27, 0.55), body, deco)
    p.part(ell(0, 0.43, 0.2, 0.12), body)
    for s in (-1, 1):
        p.dot(s * 0.17, 0.4, 0.055, (240, 238, 228, 255), ol=OL)
        p.part(ell(s * 0.17, 0.41, 0.04, 0.018, 0.0, bump=lambda t: 1 - 0.4 * max(0, math.sin(t))), (14, 12, 18, 255), shade=False, ol=False)

def cuttle_side(p, body=C('b9b6d8'), band=C('6a5c9a'), fin=C('e6e2f6', 210)):
    p.part(spindle(-0.72, 0.42, lambda t: 0.25 * hump(t, 0.5, 0.7) + 0.03, lambda t: 0.25 * hump(t, 0.5, 0.7) + 0.03), fin, shade=False)
    for k in range(5):
        y = -0.04 + k * 0.025
        ln = 0.5 if k == 2 else 0.32
        sp = path(lambda t, y=y, ln=ln, k=k: (0.45 + ln * t, y + (k - 2) * 0.035 * t + 0.03 * math.sin(t * 5)), 12)
        p.part(tube(sp, taper(12, 0.055, 0.02)), body, rim=0.05)
    def deco(d, p):
        for k in range(8):
            x = -0.6 + k * 0.13
            p.line([(x, -0.2), (x + 0.04, 0.0), (x - 0.02, 0.2)], band, 12, d)
    p.part(spindle(-0.7, 0.4, lambda t: 0.2 * hump(t, 0.6, 0.6) + 0.01, lambda t: 0.2 * hump(t, 0.6, 0.6) + 0.01), body, deco)
    p.part(ell(0.42, 0.0, 0.12, 0.13), body)
    p.dot(0.42, -0.02, 0.055, (240, 238, 228, 255), ol=OL)
    p.part(ell(0.42, -0.01, 0.04, 0.018, 0.0, bump=lambda t: 1 - 0.4 * max(0, math.sin(t))), (14, 12, 18, 255), shade=False, ol=False)

# ---- shrimp: a curled clear body of segments, a fan tail, long feelers
def shrimp_side(p, body=C('e8f2f4', 150), gut=C('f0a080'), glow=None):
    segs = []
    for k in range(7):
        t = k / 6.0
        a = -0.2 + t * 2.1
        segs.append((0.25 - 0.55 * math.sin(a) * 0.9 + 0.1, -0.05 + 0.45 * (1 - math.cos(a)) * 0.6, 0.16 - 0.08 * t))
    for k in range(5):
        x = 0.42 - k * 0.12
        p.line([(x, 0.08), (x - 0.03, 0.26), (x - 0.06, 0.32)], dim(body, 0.2)[:3] + (220,), 6)
    for i in range(3):
        p.line(path(lambda t, i=i: (0.62 - 1.5 * t, -0.12 - 0.25 * math.sin(t * 2.5) - i * 0.04), 20), (230, 220, 210, 200), 4)
    tx, ty, tr = segs[-1]
    for a in (-0.5, 0.0, 0.5):
        p.part(ell(tx - 0.12, ty + 0.08 + a * 0.1, 0.13, 0.05, 2.3 + a), body, shade=False)
    for k in range(len(segs) - 1, -1, -1):
        x, y, r = segs[k]
        p.part(ell(x, y, r * 0.9, r), body, shade=False)
    p.part(spindle(0.2, 0.72, lambda t: 0.14 * hump(t, 0.3, 0.8) + 0.01, lambda t: 0.12 * hump(t, 0.3, 0.8) + 0.01), body, shade=False,
           deco=lambda d, p: p.line([(0.25, 0.0), (0.6, 0.0)], gut, 10, d))
    p.line([(0.6, -0.03), (0.72, -0.08)], OL, 6)
    p.dot(0.72, -0.09, 0.035, (12, 12, 16, 255), ol=OL)
    if glow:
        for x, y, r in segs[::2]:
            p.shine(x, y + r * 0.5, 0.02, glow)

def shrimp_top(p, body=C('e8f2f4', 150), gut=C('f0a080'), glow=None):
    for i in (-1, 1):
        p.line(path(lambda t, i=i: (i * (0.05 + 0.55 * t), 0.6 + 0.35 * t - 0.2 * t * t), 20), (230, 220, 210, 200), 4)
        for k in range(5):
            y = 0.35 - k * 0.1
            p.line([(i * 0.1, y), (i * 0.26, y + 0.06)], (230, 230, 225, 200), 5)
    for a in (-0.6, 0.0, 0.6):
        p.part(ell(a * 0.18, -0.82, 0.07, 0.16, a * 0.6), body, shade=False)
    for k in range(6):
        y = -0.68 + k * 0.11
        p.part(ell(0, y, 0.08 + k * 0.012, 0.07), body, shade=False)
    p.part(ell(0, 0.32, 0.17, 0.34), body, shade=False, deco=lambda d, p: p.line([(0, 0.05), (0, 0.55)], gut, 10, d))
    for i in (-1, 1):
        p.dot(i * 0.1, 0.62, 0.035, (12, 12, 16, 255), ol=OL)
    if glow:
        for k in range(0, 6, 2):
            p.shine(0, -0.68 + k * 0.11, 0.02, glow)

def ghostshrimp_side(p): shrimp_side(p)
def ghostshrimp_top(p): shrimp_top(p)
def krill_side(p): shrimp_side(p, C('f4c8d4', 170), C('ff7070'), C('8fe8ff'))
def krill_top(p): shrimp_top(p, C('f4c8d4', 170), C('ff7070'), C('8fe8ff'))

# ---- the choir sea spider: a thin body and eight very long jointed legs
def seaspider_top(p, body=C('e8e0cc'), joint=C('a89878'), thick=1.0):
    for s in (-1, 1):
        for k in range(4):
            y = 0.18 - k * 0.12
            a = math.radians(-35 + k * 28) if s > 0 else math.pi - math.radians(-35 + k * 28)
            knee = (s * 0.08 + math.cos(a) * 0.45, y + math.sin(a) * 0.45 - 0.18)
            foot = (knee[0] + math.cos(a) * 0.38, knee[1] + 0.42)
            p.part(tube([(s * 0.06, y), knee], [0.026 * thick, 0.022 * thick]), body, rim=0.05)
            p.part(tube([knee, ((knee[0] + foot[0]) / 2, (knee[1] + foot[1]) / 2 - 0.04), foot], [0.022 * thick, 0.018 * thick, 0.008 * thick]), body, rim=0.05)
            p.dot(knee[0], knee[1], 0.03, joint, ol=OL)
    for k in range(4):
        p.part(ell(0, 0.18 - k * 0.12, 0.07, 0.07), body)
    p.part(tube([(0, -0.3), (0, -0.42)], [0.04, 0.02]), body)
    p.part(tube([(0, 0.25), (0, 0.42), (0, 0.5)], [0.06, 0.05, 0.03]), joint)
    p.dot(-0.03, 0.2, 0.018, (20, 16, 16, 255)); p.dot(0.03, 0.2, 0.018, (20, 16, 16, 255))

# ---- starfish: five arms, bumpy, from above only
def star_top(p, body=C('d8dde4'), bump=C('f4f6f8'), glow=None):
    def deco(d, p):
        for k in range(5):
            a = -math.pi / 2 + k * 2 * math.pi / 5
            for j in range(1, 6):
                r = j * 0.13
                p.dot(math.cos(a) * r, math.sin(a) * r, 0.03 - j * 0.003, bump, d)
        p.dot(0, 0, 0.06, dim(body, 0.2), d)
    p.part(ell(0, 0, 0.85, 0.85, -math.pi / 2, n=200, bump=lambda t: 0.32 + 0.68 * math.pow(abs(math.cos(2.5 * t)), 2.2)), body, deco)
    if glow:
        for k in range(5):
            a = -math.pi / 2 + k * 2 * math.pi / 5
            p.shine(math.cos(a) * 0.55, math.sin(a) * 0.55, 0.03, glow)
        p.shine(0, 0, 0.04, glow)

def mirrorstar_top(p): star_top(p)
def aurorastar_top(p): star_top(p, C('2f5f55'), C('6dffb0'), C('6dffb0'))

# ---- the kelp dragon: a sea horse hung with leaves, from the side
def kelpdragon_side(p, body=C('c8a040'), leaf=C('8aa83a')):
    spine = path(lambda t: (0.3 - 0.25 * math.sin(t * math.pi * 0.9) - 0.1 * t, -0.55 + 1.2 * t), 30)
    curl = path(lambda t: (spine[-1][0] - 0.12 * math.sin(t * math.pi * 1.6), spine[-1][1] + 0.1 * math.sin(t * math.pi * 0.9)), 14)
    for i in range(3, 28, 4):
        x, y = spine[i]
        for s in (-1, 1):
            p.part(ell(x + s * 0.14, y + 0.02, 0.1, 0.035, s * 0.6 + 0.3), leaf, rim=0.08)
    p.part(tube(curl, taper(14, 0.05, 0.015)), body, rim=0.05)
    p.part(tube(spine, [0.09 + 0.06 * math.sin(math.pi * i / 29.0) for i in range(30)]), body, rim=0.06,
           deco=lambda d, p: [p.line([(spine[i][0] - 0.12, spine[i][1]), (spine[i][0] + 0.12, spine[i][1] + 0.02)], dim(body, 0.2), 6, d) for i in range(4, 30, 3)])
    hx, hy = spine[0]
    p.part(tube([(hx, hy), (hx + 0.2, hy - 0.04), (hx + 0.38, hy - 0.02)], [0.1, 0.045, 0.03]), body, rim=0.06)
    p.part(ell(hx - 0.06, hy - 0.08, 0.09, 0.035, -0.8), leaf, rim=0.08)
    p.eye(hx + 0.04, hy - 0.02, 0.035)

def ammonite_side(p, shell=None, stripe=None, flesh=None):
    # the amber ammonite, from the side: a coiled striped shell, the animal looking out of its mouth to the right
    shell, stripe, flesh = shell or C('d99a3b'), stripe or C('8a4f1d'), flesh or C('c86b5a')
    cx, cy, R = -0.18, 0.0, 0.62
    for k in range(7):
        a = 0.35 - k * 0.11
        sp = path(lambda t, a=a: (0.3 + 0.62 * t, 0.1 + a * t + 0.05 * math.sin(t * 6 + k)), 18)
        p.part(tube(sp, taper(18, 0.035, 0.01)), flesh, rim=0.04)
    def deco(d, p):
        b = 0.22
        th0 = 4 * math.pi
        spiral = []
        for i in range(160):
            th = th0 * i / 159.0
            r = R * math.exp(-b * (th0 - th))
            spiral.append((cx + r * math.cos(th), cy + r * math.sin(th)))
        for i in range(0, 160, 5):
            th = th0 * i / 159.0
            r = R * math.exp(-b * (th0 - th))
            r2 = R * math.exp(-b * (th0 - th + 2 * math.pi))
            p.line([(cx + r * math.cos(th), cy + r * math.sin(th)), (cx + r2 * math.cos(th), cy + r2 * math.sin(th))], stripe if (i // 5) % 2 == 0 else dim(shell, 0.12), 13, d)
        p.line(spiral, OL, 9, d)
        p.dot(cx, cy, 0.05, dim(stripe, 0.3), d)
    p.part(ell(cx, cy, R, R), shell, deco)
    p.part(ell(0.38, 0.06, 0.16, 0.2, 0.2), flesh)
    p.part(ell(0.34, -0.1, 0.17, 0.08, -0.25), dim(flesh, 0.25))
    p.eye(0.42, -0.01, 0.045, iris=C('2a1a10'))

def ammonite_top(p, shell=None, stripe=None, flesh=None):
    shell, stripe, flesh = shell or C('d99a3b'), stripe or C('8a4f1d'), flesh or C('c86b5a')
    for k in range(7):
        x0 = -0.12 + k * 0.04
        sp = path(lambda t, x0=x0: (x0 * (1 + 2.2 * t) + 0.04 * math.sin(t * 5 + k), 0.42 + 0.5 * t), 18)
        p.part(tube(sp, taper(18, 0.035, 0.01)), flesh, rim=0.04)
    p.part(ell(0, 0.38, 0.17, 0.12), flesh)
    for s in (-1, 1):
        p.eye(s * 0.13, 0.4, 0.04, iris=C('2a1a10'))
    def deco(d, p):
        for k in range(14):
            y = -0.66 + k * 0.1
            p.line([(-0.22, y + 0.03), (0, y - 0.02), (0.22, y + 0.03)], stripe if k % 2 == 0 else dim(shell, 0.12), 12, d)
        p.line([(0, -0.7), (0, 0.42)], lit(shell, 0.3), 8, d)
    p.part(ell(0, -0.12, 0.22, 0.56), shell, deco)

def seascorpion_top(p, plate=None, leg=None):
    # the ironclaw sea scorpion, from above: plated, tapering to a spike, paddles behind, long toothed claws in front
    plate, leg = plate or C('7a5a48'), leg or C('5e4436')
    for s in (-1, 1):
        for k in range(3):
            y = 0.44 - k * 0.07
            p.part(tube([(s * 0.14, y), (s * (0.34 + 0.03 * k), y + 0.08 - k * 0.02), (s * (0.46 + 0.02 * k), y + 0.2 - k * 0.07)], [0.03, 0.026, 0.012]), leg, rim=0.05)
        p.part(tube([(s * 0.16, 0.3), (s * 0.4, 0.18), (s * 0.55, 0.02)], [0.04, 0.038, 0.035]), leg, rim=0.05)
        p.part(ell(s * 0.6, -0.08, 0.1, 0.15, s * 0.4), leg)
    p.part(tube([(0, -0.5), (0, -0.78), (0, -0.98)], [0.05, 0.03, 0.006]), dim(plate, 0.1))
    segs = 11
    for k in range(segs, -1, -1):
        y = 0.28 - k * 0.075
        w = 0.28 - 0.017 * k if k > 2 else 0.24 + 0.02 * k
        def deco(d, p, y=y, w=w):
            p.line([(-w * 0.9, y + 0.03), (w * 0.9, y + 0.03)], lit(plate, 0.25), 7, d)
        p.part(ell(0, y, w, 0.065), plate, deco, rim=0.06)
    for s in (-1, 1):
        big = 1.1 if s > 0 else 1.0
        sp = [(s * 0.1, 0.6), (s * 0.2, 0.72), (s * 0.24, 0.84)]
        p.part(tube(sp, [0.035, 0.035 * big, 0.04 * big]), leg, rim=0.05)
        p.part(tube([(s * 0.22, 0.84), (s * 0.27, 0.93), (s * 0.24, 0.99)], [0.04 * big, 0.03, 0.01]), plate, rim=0.05,
               deco=lambda d, p, s=s: [p.dot(s * 0.205, 0.87 + 0.03 * j, 0.008, (235, 225, 210, 255), d) for j in range(3)])
        p.part(tube([(s * 0.2, 0.84), (s * 0.16, 0.92), (s * 0.18, 0.98)], [0.03, 0.022, 0.008]), plate, rim=0.05)
    def deco(d, p):
        for s in (-1, 1):
            d.polygon(p.Q(ell(s * 0.13, 0.5, 0.06, 0.035, s * 0.4)), fill=(18, 16, 20, 255))
            p.dot(s * 0.115, 0.49, 0.01, (255, 255, 255, 220), d)
        p.line([(-0.15, 0.42), (0.15, 0.42)], lit(plate, 0.25), 7, d)
    p.part(ell(0, 0.48, 0.25, 0.16, bump=lambda t: 1 - 0.08 * max(0, math.sin(t))), plate, deco)

def aurora_colours(): return C('2f4b45'), C('b7cdbf'), C('6dffb0'), C('a58cff')

def longneck_side(p, cols=None):
    # the aurora longneck, from the side: a long neck, four flippers, glowing stripes along its back (cols: others of its shape)
    skin, belly, g1, g2 = cols or aurora_colours()
    far = dim(skin, 0.3)
    p.part(tube(path(lambda t: (0.12 - 0.2 * t, 0.2 + 0.32 * t), 14), [0.06 * math.sin(math.pi * (0.2 + 0.8 * i / 13.0)) + 0.012 for i in range(14)]), far, rim=0.05)
    p.part(tube(path(lambda t: (-0.38 - 0.16 * t, 0.22 + 0.28 * t), 14), [0.05 * math.sin(math.pi * (0.2 + 0.8 * i / 13.0)) + 0.012 for i in range(14)]), far, rim=0.05)
    p.part(tube(path(lambda t: (-0.4 - 0.5 * t, 0.1 + 0.08 * t), 16), taper(16, 0.1, 0.01)), skin, rim=0.05)
    neck = path(lambda t: (0.12 + 0.55 * t, 0.02 - 0.5 * math.sin(t * math.pi / 2) + 0.06 * t * t), 30)
    p.part(tube(neck, taper(30, 0.11, 0.05)), skin, rim=0.05,
           deco=lambda d, p: [p.dot(neck[i][0] - 0.02, neck[i][1] - 0.035, 0.018, g1 if i % 2 else g2, d) for i in range(3, 28, 4)])
    def deco(d, p):
        d.polygon(p.Q(ell(-0.12, 0.22, 0.36, 0.1)), fill=belly)
        for k in range(6):
            x = -0.42 + k * 0.1
            p.line([(x, -0.05 + 0.002 * k), (x + 0.03, -0.14)], g1 if k % 2 else g2, 9, d)
    p.part(ell(-0.12, 0.08, 0.4, 0.2), skin, deco)
    p.part(tube(path(lambda t: (0.06 + 0.22 * t, 0.2 + 0.3 * t), 14), [0.065 * math.sin(math.pi * (0.2 + 0.8 * i / 13.0)) + 0.012 for i in range(14)]), skin, rim=0.05)
    p.part(tube(path(lambda t: (-0.32 + 0.14 * t, 0.22 + 0.28 * t), 14), [0.055 * math.sin(math.pi * (0.2 + 0.8 * i / 13.0)) + 0.012 for i in range(14)]), skin, rim=0.05)
    hx, hy = neck[-1]
    p.part(ell(hx + 0.07, hy + 0.01, 0.12, 0.065, 0.12), skin)
    for k in range(4):
        p.part([(hx + 0.06 + k * 0.03, hy + 0.035), (hx + 0.07 + k * 0.03, hy + 0.075), (hx + 0.08 + k * 0.03, hy + 0.035)], (245, 245, 238, 255), shade=False)
    p.line([(hx + 0.02, hy + 0.03), (hx + 0.18, hy + 0.035)], OL, 6)
    p.eye(hx + 0.06, hy - 0.015, 0.025, iris=g1, white=False)
    for k in range(3, 28, 8):
        p.shine(neck[k][0] - 0.02, neck[k][1] - 0.035, 0.012, g1)

def longneck_top(p, cols=None):
    skin, belly, g1, g2 = cols or aurora_colours()
    for s in (-1, 1):
        p.part(tube(path(lambda t, s=s: (s * (0.18 + 0.5 * t), 0.08 - 0.12 * t - 0.15 * t * t), 14), [0.07 * math.sin(math.pi * (0.2 + 0.8 * i / 13.0)) + 0.012 for i in range(14)]), skin, rim=0.05)
        p.part(tube(path(lambda t, s=s: (s * (0.16 + 0.42 * t), -0.38 - 0.08 * t - 0.12 * t * t), 14), [0.06 * math.sin(math.pi * (0.2 + 0.8 * i / 13.0)) + 0.012 for i in range(14)]), skin, rim=0.05)
    p.part(tube(path(lambda t: (0.03 * math.sin(t * 3), -0.5 - 0.45 * t), 16), taper(16, 0.1, 0.01)), skin, rim=0.05)
    neck = path(lambda t: (0.08 * math.sin(t * 2.2), 0.2 + 0.6 * t), 26)
    p.part(tube(neck, taper(26, 0.11, 0.05)), skin, rim=0.05,
           deco=lambda d, p: [p.dot(neck[i][0], neck[i][1], 0.02, g1 if i % 2 else g2, d) for i in range(3, 25, 4)])
    def deco(d, p):
        for k in range(7):
            y = -0.45 + k * 0.1
            p.line([(-0.18, y), (0, y - 0.03), (0.18, y)], g1 if k % 2 else g2, 9, d)
    p.part(ell(0, -0.12, 0.26, 0.42), skin, deco)
    hx, hy = neck[-1]
    p.part(ell(hx, hy + 0.06, 0.07, 0.12), skin)
    for s in (-1, 1):
        p.eye(hx + s * 0.045, hy + 0.06, 0.022, iris=g1, white=False)
    for k in range(3, 25, 8):
        p.shine(neck[k][0], neck[k][1], 0.013, g1)

# ---- a newt of the lava: black, cracked with glowing orange, feathery gills
def newt_top(p, skin=C('2a1c18'), glow=C('ff7a2a'), gill=C('ff5a3a')):
    for s in (-1, 1):
        p.part(tube([(s * 0.12, 0.2), (s * 0.3, 0.26), (s * 0.36, 0.38)], [0.05, 0.04, 0.03]), skin, rim=0.05)
        p.part(tube([(s * 0.12, -0.25), (s * 0.3, -0.3), (s * 0.36, -0.18)], [0.055, 0.045, 0.03]), skin, rim=0.05)
    tail = path(lambda t: (0.12 * math.sin(t * 4), -0.4 - 0.58 * t), 24)
    p.part(tube(tail, taper(24, 0.1, 0.01)), skin, rim=0.05)
    def deco(d, p):
        for x, y, r in ((-0.05, 0.25, 0.025), (0.06, 0.05, 0.03), (-0.07, -0.12, 0.025), (0.04, -0.3, 0.02), (0.0, 0.42, 0.02)):
            p.line([(x - r * 2, y - r), (x, y + r), (x + r * 2, y - r * 0.5)], glow, 9, d)
    p.part(swapxy(spindle(-0.45, 0.66, lambda t: 0.16 * hump(t, 0.5, 0.6) + 0.02, lambda t: 0.16 * hump(t, 0.5, 0.6) + 0.02)), skin, deco)
    for s in (-1, 1):
        for k in range(3):
            a = math.radians(-40 + k * 35)
            p.part(tube([(s * 0.1, 0.46 - k * 0.04), (s * (0.12 + 0.2 * math.cos(a)), 0.46 - k * 0.04 + 0.12 * math.sin(a))], [0.028, 0.012]), gill, rim=0.05)
    for s in (-1, 1):
        p.eye(s * 0.09, 0.55, 0.035, iris=glow, white=False)
    for i in range(3, 22, 5):
        p.shine(tail[i][0], tail[i][1], 0.015, glow)
    p.shine(0.06, 0.05, 0.02, glow)

def newt_side(p, skin=C('2a1c18'), glow=C('ff7a2a'), gill=C('ff5a3a')):
    p.part(tube([(0.32, 0.1), (0.28, 0.24), (0.36, 0.3)], [0.045, 0.035, 0.025]), dim(skin, 0.3), rim=0.05)
    p.part(tube([(-0.28, 0.1), (-0.34, 0.24), (-0.26, 0.3)], [0.05, 0.04, 0.025]), dim(skin, 0.3), rim=0.05)
    tail = path(lambda t: (-0.4 - 0.56 * t, 0.02 + 0.06 * math.sin(t * 5)), 24)
    p.part(tube(tail, taper(24, 0.13, 0.015)), skin, rim=0.05,
           deco=lambda d, p: p.line(tail[2:20], glow, 7, d))
    def deco(d, p):
        for k in range(6):
            x = -0.35 + k * 0.15
            p.line([(x, -0.08), (x + 0.04, 0.0), (x + 0.0, 0.06)], glow, 9, d)
    p.part(spindle(-0.48, 0.7, lambda t: 0.15 * hump(t, 0.55, 0.6) + 0.02, lambda t: 0.12 * hump(t, 0.5, 0.6) + 0.02), skin, deco)
    for k in range(3):
        p.part(tube([(0.42, -0.04 + k * 0.05), (0.36 - k * 0.02, -0.18 + k * 0.08 - 0.02)], [0.025, 0.012]), gill, rim=0.05)
    p.part(tube([(0.22, 0.1), (0.26, 0.24), (0.34, 0.3)], [0.045, 0.035, 0.025]), skin, rim=0.05)
    p.part(tube([(-0.32, 0.1), (-0.3, 0.24), (-0.2, 0.3)], [0.05, 0.04, 0.025]), skin, rim=0.05)
    p.eye(0.57, -0.04, 0.035, iris=glow, white=False)
    for k in range(0, 6, 2):
        p.shine(-0.35 + k * 0.15 + 0.03, -0.02, 0.015, glow)

# ---- a diving beetle of the tar: glossy black, a hairy hind pair of legs for oars, from above
def beetle_top(p, shell=C('1d2230'), leg=C('2b2a30'), sheen=C('5a6a9a')):
    for s in (-1, 1):
        p.part(tube([(s * 0.16, 0.3), (s * 0.36, 0.4), (s * 0.42, 0.56)], [0.03, 0.025, 0.015]), leg, rim=0.05)
        p.part(tube([(s * 0.2, 0.12), (s * 0.44, 0.12), (s * 0.56, 0.28)], [0.032, 0.026, 0.015]), leg, rim=0.05)
        oar = [(s * 0.2, -0.1), (s * 0.5, -0.3), (s * 0.78, -0.5)]
        p.part(tube(oar, [0.04, 0.045, 0.02]), leg, rim=0.05,
               deco=lambda d, p, s=s: [p.line([(s * (0.35 + 0.08 * k), -0.2 - 0.06 * k), (s * (0.38 + 0.08 * k), -0.12 - 0.06 * k)], (90, 90, 100, 255), 4, d) for k in range(5)])
        p.line([(s * 0.06, 0.62), (s * 0.16, 0.76), (s * 0.2, 0.9)], OL, 6)
    def deco(d, p):
        p.line([(0, -0.62), (0, 0.18)], OL, 7, d)
        for s in (-1, 1):
            d.polygon(p.Q(ell(s * 0.14, -0.15, 0.06, 0.3, s * 0.08)), fill=sheen)
            p.line([(s * 0.1, -0.5), (s * 0.12, 0.1)], dim(shell, 0.4), 5, d)
    p.part(ell(0, -0.2, 0.3, 0.44), shell, deco)
    p.part(ell(0, 0.3, 0.24, 0.12), shell, lambda d, p: d.polygon(p.Q(ell(-0.06, 0.28, 0.1, 0.04)), fill=sheen))
    p.part(ell(0, 0.5, 0.14, 0.1), shell)
    for s in (-1, 1):
        p.dot(s * 0.11, 0.54, 0.035, (120, 40, 30, 255), ol=OL)

# ---- a sea crocodile from older seas: long jaws, paddle legs and a fin on its tail
def croc_top(p, skin=C('3b3226'), belly=C('8a7a5a'), scute=C('594a36')):
    for s in (-1, 1):
        p.part(tube(path(lambda t, s=s: (s * (0.12 + 0.3 * t), 0.3 - 0.1 * t), 10), [0.06 * math.sin(math.pi * (0.2 + 0.8 * i / 9.0)) + 0.015 for i in range(10)]), skin, rim=0.05)
        p.part(tube(path(lambda t, s=s: (s * (0.1 + 0.26 * t), -0.22 - 0.12 * t), 10), [0.05 * math.sin(math.pi * (0.2 + 0.8 * i / 9.0)) + 0.015 for i in range(10)]), skin, rim=0.05)
    tail = path(lambda t: (0.1 * math.sin(t * 3.5), -0.3 - 0.58 * t), 24)
    p.part([(tail[-1][0], tail[-1][1] - 0.02), (tail[-1][0] - 0.16, tail[-1][1] - 0.12), (tail[-1][0] + 0.02, tail[-6][1]), (tail[-1][0] + 0.16, tail[-1][1] - 0.12)], skin, rim=0.05)
    p.part(tube(tail, taper(24, 0.1, 0.02)), skin, rim=0.05,
           deco=lambda d, p: [p.dot(tail[i][0], tail[i][1], 0.02, scute, d) for i in range(1, 20, 2)])
    def deco(d, p):
        for k in range(8):
            y = -0.32 + k * 0.1
            for s in (-1, 1):
                p.dot(s * 0.06, y, 0.025, scute, d)
    p.part(swapxy(spindle(-0.38, 0.95, lambda t: (0.15 * hump(t, 0.35, 0.7) + 0.02) if t < 0.6 else (0.06 + 0.04 * (1 - t)), lambda t: (0.15 * hump(t, 0.35, 0.7) + 0.02) if t < 0.6 else (0.06 + 0.04 * (1 - t)))), skin, deco)
    for s in (-1, 1):
        p.eye(s * 0.07, 0.48, 0.03, iris=C('d8c040'), white=False)
        for k in range(4):
            p.part([(s * 0.05, 0.6 + k * 0.08), (s * 0.085, 0.62 + k * 0.08), (s * 0.05, 0.64 + k * 0.08)], (240, 235, 220, 255), shade=False, ol=False)

def croc_side(p, skin=C('3b3226'), belly=C('8a7a5a'), scute=C('594a36')):
    p.part(tube(path(lambda t: (0.2 - 0.12 * t, 0.12 + 0.24 * t), 10), [0.05 * math.sin(math.pi * (0.2 + 0.8 * i / 9.0)) + 0.015 for i in range(10)]), dim(skin, 0.3), rim=0.05)
    tail = path(lambda t: (-0.32 - 0.6 * t, 0.02 + 0.05 * math.sin(t * 4)), 24)
    p.part([(tail[-1][0] + 0.06, tail[-1][1]), (tail[-1][0] - 0.06, tail[-1][1] - 0.2), (tail[-1][0] - 0.02, tail[-1][1]), (tail[-1][0] - 0.08, tail[-1][1] + 0.14)], skin, rim=0.05)
    p.part(tube(tail, taper(24, 0.1, 0.02)), skin, rim=0.05)
    def deco(d, p):
        d.polygon(p.Q(spindle(-0.4, 0.5, lambda t: -0.04, lambda t: 0.16 * hump(t, 0.4, 0.7))), fill=belly)
        for k in range(10):
            p.dot(-0.36 + k * 0.08, -0.12 * hump((k + 0.5) / 10.0, 0.4, 0.7) - 0.03, 0.025, scute, d)
    p.part(spindle(-0.4, 0.55, lambda t: 0.15 * hump(t, 0.4, 0.7) + 0.02, lambda t: 0.14 * hump(t, 0.4, 0.7) + 0.02), skin, deco)
    p.part(spindle(0.45, 0.98, lambda t: 0.07 * (1 - t) + 0.02, lambda t: 0.06 * (1 - t) + 0.02), skin)
    for k in range(6):
        p.part([(0.55 + k * 0.07, 0.005), (0.57 + k * 0.07, 0.05), (0.59 + k * 0.07, 0.005)], (240, 235, 220, 255), shade=False, ol=False)
    p.line([(0.5, 0.0), (0.97, 0.0)], OL, 6)
    p.eye(0.5, -0.06, 0.03, iris=C('d8c040'), white=False)
    p.part(tube(path(lambda t: (0.28 - 0.14 * t, 0.12 + 0.26 * t), 10), [0.055 * math.sin(math.pi * (0.2 + 0.8 * i / 9.0)) + 0.015 for i in range(10)]), skin, rim=0.05)
    p.part(tube(path(lambda t: (-0.26 + 0.06 * t, 0.12 + 0.24 * t), 10), [0.05 * math.sin(math.pi * (0.2 + 0.8 * i / 9.0)) + 0.015 for i in range(10)]), skin, rim=0.05)

def cinder_top(p): coralback_top(p, C('2a2422'), C('1e1a18'), False, C('ff6a20'))
BRIMSTONE = dict(body=C('f2e27a', 190), gut=C('c06020'), glow=C('fff0a0'))

# ---- variants for the deep biomes (round 540)
VEIL = dict(bell=C('b8a0ff', 170), thread=(190, 170, 255, 150), arm=C('8a6ae0', 190), canal=(230, 220, 255, 200), gonad=(120, 80, 220, 220), core=C('e8dcff'))
CLOAK = dict(body=C('5a1a24'), band=C('2a0a10'), fin=C('7a2a34', 220))
BRINE = dict(body=C('f07a6a', 180), gut=C('7a2a20'))
LEECH = dict(body=C('4a1a1e'), band=C('7a2a30'), crest=C('6a2228'), iris=C('ffb070'), spots=True)
CONGER = dict(body=C('6a6e72'), band=C('4a4e52'), crest=C('8a8e92'), iris=C('d8d8b0'), spots=True)
def lattice_top(p): coralback_top(p, C('d8d4c4'), C('a8a090'), True, None)
def glassoct_top(p): lamplighter_top(p, C('d8ecf4', 150), C('f8f8ff'), False)
def barnacle_top(p): frostshell_top(p, C('7a6a4a'), C('5a5040'), (60, 52, 40, 255), (230, 226, 210, 255))
def krakenling_top(p): lamplighter_top(p, C('b83a3a'), C('f0c0a0'), False)
def kraken_top(p): lamplighter_top(p, C('6a1424'), C('ffcf80'), True)
def pearlstar_top(p): star_top(p, C('f0c8d0'), C('fff4f6'))
NAUTILUS = dict(shell=C('f2ead8'), stripe=C('a0522d'), flesh=C('d89a80'))

# ---- a trilobite: a head shield with crescent eyes and long cheek spines, a ridged body in three lobes
def trilobite_top(p, shell=C('8a7458'), rib=C('5e4c38'), eye=C('2a2420')):
    for s in (-1, 1):
        p.part(tube([(s * 0.34, 0.34), (s * 0.42, 0.05), (s * 0.4, -0.3)], [0.04, 0.028, 0.008]), shell, rim=0.05)
    def head(d, p):
        p.dot(0, 0.42, 0.1, lit(shell, 0.12), d)
        for s in (-1, 1):
            p.line([(s * 0.1, 0.5), (s * 0.13, 0.32)], rib, 6, d)
    p.part(ell(0, 0.36, 0.42, 0.22), shell, head)
    def deco(d, p):
        for k in range(11):
            y = 0.18 - k * 0.07
            w = 0.34 - k * 0.016
            p.line([(-w, y + 0.02), (-0.1, y), (0.1, y), (w, y + 0.02)], rib, 7, d)
        for s in (-1, 1):
            p.line([(s * 0.11, 0.22), (s * 0.06, -0.62)], rib, 6, d)
    p.part(ell(0, -0.2, 0.35, 0.46), shell, deco)
    for s in (-1, 1):
        p.part(ell(s * 0.21, 0.4, 0.065, 0.035, s * 0.6), eye, shade=False)
        p.dot(s * 0.2, 0.39, 0.012, (220, 220, 200, 255))

# ---- variants for the deepest biomes (round 541)
MANTIS = dict(body=C('6ad0a0', 230), gut=C('ff5a7a'), glow=C('ffe066'))
COMB = dict(bell=C('e8f4ff', 140), thread=(200, 230, 255, 140), arm=C('c8e8ff', 150), canal=(255, 120, 200, 230), gonad=(120, 220, 255, 220), core=C('ffffff'))
MOON = dict(bell=C('eef0f4', 150), thread=(230, 234, 240, 130), arm=C('dde0ea', 160), canal=(240, 244, 255, 200), gonad=(190, 170, 230, 230), core=C('f4f4ff'))
MOSA = dict(skin=C('3e5a5e'), belly=C('b8c8b8'), scute=C('5e7a7e'))
LEVIATHAN = dict(body=C('1e1a16'), band=C('8a6a20'), crest=C('c8a040'), iris=C('ffd060'), glow=C('ffc040'))
GULPER = dict(body=C('14141a'), band=C('24242e'), crest=C('2a2a36'), iris=C('ff5050'), glow=C('ff7090'))
def comet_top(p): coralback_top(p, C('2a2840'), C('1e1c2e'), False, C('e8c860'))
def starwhale_side(p): mourningwhale_side(p, C('1a2448'), C('3a4a78'), C('fff0b0'))
def starwhale_top(p): mourningwhale_top(p, C('1a2448'), C('3a4a78'), C('fff0b0'))
def bonescorp_top(p): seascorpion_top(p, C('d8ccb0'), C('a89878'))
def moonspider_top(p): seaspider_top(p, C('c8ccd8'), C('8a90a8'), 2.0)
def mawnewt_top(p): newt_top(p, C('e8d8d0'), C('c02a2a'), C('e05a6a'))
def mawnewt_side(p): newt_side(p, C('e8d8d0'), C('c02a2a'), C('e05a6a'))

# ---- a shark, from the side and above (round 544): the reef prowler, and the prehistoric helicoprion (a whorl of teeth
# in its lower jaw) and dunkleosteus (bone plates over its head, shearing blades for teeth)
def shark_side(p, skin=C('7a8490'), belly=C('e6e8ea'), tips=None, whorl=False, armour=None, scars=None, snout=False):
    p.part([(-0.7, -0.02), (-1.02, -0.44), (-0.88, -0.03), (-0.98, 0.24), (-0.7, 0.05)], skin, rim=0.05)
    p.part([(-0.42, 0.12), (-0.5, 0.3), (-0.3, 0.14)], dim(skin, 0.1), rim=0.05)
    p.part([(-0.46, -0.12), (-0.56, -0.26), (-0.36, -0.13)], skin, rim=0.05)
    body = spindle(-0.78, 0.86, lambda t: 0.2 * hump(t, 0.6, 0.6) + 0.02, lambda t: 0.17 * hump(t, 0.62, 0.6) + 0.02)
    def deco(d, p):
        d.polygon(p.Q(spindle(-0.74, 0.84, lambda t: -0.04, lambda t: 0.2 * hump(t, 0.62, 0.6))), fill=belly)
        for k in range(5):
            x = 0.36 + k * 0.035
            p.line([(x, -0.06), (x - 0.02, 0.08)], dim(skin, 0.35), 4, d)
        if scars:
            for x, y in ((-0.3, -0.1), (-0.05, -0.12), (0.2, -0.08), (-0.45, 0.02)):
                p.line([(x, y), (x + 0.1, y + 0.05)], scars, 4, d)
        if armour:
            d.polygon(p.Q([(0.3, -0.2), (0.62, -0.17), (0.86, -0.02), (0.86, 0.06), (0.62, 0.16), (0.32, 0.17), (0.4, 0.0)]), fill=armour)
            for x, y in ((0.45, -0.08), (0.6, 0.05), (0.5, 0.1), (0.7, -0.05)):
                p.dot(x, y, 0.018, dim(armour, 0.3), d)
            p.line([(0.32, -0.19), (0.4, 0.0), (0.32, 0.17)], dim(armour, 0.4), 5, d)
    p.part(body, skin, deco)
    dorsal = [(-0.08, -0.18), (0.08, -0.56), (0.24, -0.17)]
    p.part(dorsal, skin, rim=0.05)
    p.part([(0.24, 0.12), (0.02, 0.44), (0.36, 0.14)], dim(skin, 0.08), rim=0.05)
    if tips:
        p.part([(0.04, -0.46), (0.08, -0.56), (0.12, -0.46)], tips, ol=False, shade=False)
        p.part([(0.07, 0.36), (0.02, 0.44), (0.11, 0.38)], tips, ol=False, shade=False)
        p.part([(-0.95, -0.34), (-1.02, -0.44), (-0.92, -0.38)], tips, ol=False, shade=False)
    if armour:
        p.part([(0.62, 0.08), (0.9, 0.05), (0.84, 0.12), (0.62, 0.14)], lit(armour, 0.4), rim=0.05)
    else:
        p.line([(0.56, 0.11), (0.8, 0.06)], OL, 5)
        for k in range(5):
            x = 0.6 + k * 0.045
            p.line([(x, 0.1 - 0.01 * k), (x + 0.012, 0.13 - 0.01 * k)], (250, 250, 245, 255), 3)
    if whorl:
        cx, cy = 0.6, 0.24
        p.dot(cx, cy, 0.15, dim(skin, 0.3), ol=OL)
        for k in range(14):
            a = k * 0.62
            r = 0.025 + 0.009 * k
            x, y = cx + r * math.cos(a), cy + r * math.sin(a)
            p.part([(x, y), (x + 0.045 * math.cos(a + 1.3), y + 0.045 * math.sin(a + 1.3)), (x + 0.03 * math.cos(a), y + 0.03 * math.sin(a))], (246, 240, 226, 255), ol=False, shade=False)
    if snout:
        p.part(tube([(0.78, 0.02), (0.96, 0.04), (1.12, 0.05)], [0.06, 0.035, 0.014]), skin, rim=0.05)
        for k in range(6):
            x = 0.84 + k * 0.045
            p.line([(x, 0.04), (x + 0.006, 0.065)], (250, 250, 245, 255), 3)
        p.eye(0.64, -0.06, 0.055)
    else:
        p.eye(0.66, -0.06, 0.028, white=False)

def shark_top(p, skin=C('7a8490'), belly=C('e6e8ea'), tips=None, whorl=False, armour=None, scars=None, snout=False):
    p.part([(0, -0.7), (-0.06, -1.0), (0.04, -0.96), (0.03, -0.72)], skin, rim=0.05)
    for s in (-1, 1):
        p.part([(s * 0.1, 0.16), (s * 0.58, -0.1), (s * 0.52, 0.04), (s * 0.12, 0.36)], dim(skin, 0.08), rim=0.05)
        p.part([(s * 0.06, -0.42), (s * 0.18, -0.56), (s * 0.06, -0.5)], dim(skin, 0.08), rim=0.05)
        if tips:
            p.part([(s * 0.5, -0.05), (s * 0.58, -0.1), (s * 0.55, -0.01)], tips, ol=False, shade=False)
    body = swapxy(spindle(-0.78, 0.86, lambda t: 0.21 * hump(t, 0.6, 0.6) + 0.01, lambda t: 0.21 * hump(t, 0.6, 0.6) + 0.01))
    def deco(d, p):
        p.line([(0, -0.6), (0, 0.6)], dim(skin, 0.2), 6, d)
        if armour:
            d.polygon(p.Q([(-0.16, 0.36), (0.16, 0.36), (0.12, 0.72), (0, 0.86), (-0.12, 0.72)]), fill=armour)
            for x, y in ((-0.06, 0.5), (0.06, 0.6), (0.0, 0.7)):
                p.dot(x, y, 0.018, dim(armour, 0.3), d)
    p.part(body, skin, deco)
    p.part(ell(0, 0.0, 0.035, 0.17), dim(skin, 0.25), rim=0.05)
    if snout:
        p.part(tube([(0, 0.8), (0, 0.98), (0, 1.12)], [0.06, 0.035, 0.014]), skin, rim=0.05)
    for s in (-1, 1):
        p.eye(s * 0.09, 0.64, 0.026, white=False)

REEF_PROWLER = dict(skin=C('6e7884'), belly=C('e8eaec'), tips=C('fafafa'))
HELICOPRION = dict(skin=C('5a6a58'), belly=C('c8ccb8'), whorl=True)
DUNKLEOSTEUS = dict(skin=C('4a5260'), belly=C('9aa0a8'), armour=C('8a7a60'))
WOLFEEL = dict(body=C('6a7a8a'), band=C('4a5a6a'), crest=C('8a9aaa'), iris=C('e0e0c0'), spots=True)
TUSKWHALE = dict(skin=C('8a9098'), belly=C('dfe2e6'), tusk=C('f2ead6'), mottle=C('5a6068'))
def mimic_top(p): lamplighter_top(p, C('d4b890'), C('4a2a18'), False)

SCALE = {'Fish_Pit_Tuskwhale': 0.34, 'Fish_Pit_Ichthyosaur': 0.4, 'Fish_Pit_GoblinShark': 0.4, 'Fish_Pit_DeepAngler': 0.42}

# ---- a ray, from above (round 545): wide wings, a whip of a tail; from the side it is the view from above, turned
def ray_top(p, skin=C('8a8678'), belly=C('e4e0d4'), spot=None, horns=None, glow=None):
    p.part(tube([(0, -0.42), (0, -0.7), (0.03, -1.0)], [0.05, 0.025, 0.006]), dim(skin, 0.1), rim=0.05)
    for s in (-1, 1):
        p.part([(s * 0.05, -0.36), (s * 0.18, -0.5), (s * 0.06, -0.52)], dim(skin, 0.1), rim=0.05)
    wing = [(0, 0.64), (0.3, 0.42), (0.92, 0.02), (0.6, -0.16), (0.16, -0.44), (0, -0.46), (-0.16, -0.44), (-0.6, -0.16), (-0.92, 0.02), (-0.3, 0.42)]
    def deco(d, p):
        p.line([(0, 0.56), (0, -0.4)], dim(skin, 0.18), 6, d)
        if spot:
            for x, y, r in ((-0.4, 0.02, 0.04), (0.42, 0.05, 0.04), (-0.2, -0.18, 0.035), (0.22, -0.2, 0.035), (-0.6, -0.04, 0.03), (0.6, -0.02, 0.03), (0.0, 0.2, 0.03), (-0.18, 0.28, 0.025), (0.18, 0.26, 0.025)):
                p.dot(x, y, r, spot, d)
    p.part(wing, skin, deco)
    if horns:
        for s in (-1, 1):
            p.part(tube([(s * 0.12, 0.54), (s * 0.2, 0.72), (s * 0.14, 0.86)], [0.05, 0.035, 0.008]), horns, rim=0.05)
    for s in (-1, 1):
        p.eye(s * 0.12, 0.4, 0.034, white=False)
    if glow:
        for x, y in ((-0.7, -0.02), (0.7, -0.02), (-0.45, 0.14), (0.45, 0.14), (0, -0.3)):
            p.shine(x, y, 0.016, glow)

GARGOYLE_RAY = dict(skin=C('6e6c68'), belly=C('b8b4ac'), spot=C('4a4844'), horns=C('5a5854'), glow=C('ffb060'))
FROST_RAY = dict(skin=C('b8d4e4'), belly=C('eef6fa'), spot=C('e8f4fa'))
ARCHELON = dict(shell=C('6e5c3c'), skin=C('8a8a6a'), seam=(90, 72, 44, 255), spot=(150, 130, 90, 220))
SLEEPER = dict(skin=C('4e4238'), belly=C('6e6052'))
MEGALODON = dict(skin=C('4e5a68'), belly=C('eceef0'), scars=C('c8ccd0'))
LEOPARD_SEAL = dict(fur=C('70747a'), belly=C('cdd0d4'), spot=C('2e3034'))

# ---- an ocean sunfish (round 546): a tall disc that is all head, a fin up and a fin down, and a frilled edge for a tail
def mola_side(p, skin=C('a8a8a0'), belly=C('dcdcd4'), spot=C('8a8a84')):
    p.part(tube([(-0.22, -0.4), (-0.3, -0.7), (-0.36, -0.98)], [0.13, 0.1, 0.03]), skin, rim=0.05)
    p.part(tube([(-0.22, 0.4), (-0.3, 0.7), (-0.36, 0.98)], [0.13, 0.1, 0.03]), dim(skin, 0.08), rim=0.05)
    edge = [(-0.56 - 0.06 * (1 + math.cos(k * 1.3)), -0.42 + 0.84 * k / 10.0) for k in range(11)]
    p.part([(-0.4, -0.44)] + edge + [(-0.4, 0.44)], dim(skin, 0.1), rim=0.05)
    def deco(d, p):
        d.polygon(p.Q(ell(0.06, 0.22, 0.56, 0.28)), fill=belly)
        for x, y, r in ((-0.2, -0.2, 0.04), (0.05, -0.3, 0.035), (0.25, -0.18, 0.03), (-0.3, 0.05, 0.03), (0.0, -0.05, 0.03)):
            p.dot(x, y, r, spot, d)
    p.part(ell(0.04, 0, 0.62, 0.5), skin, deco)
    p.part(ell(0.28, 0.04, 0.08, 0.04, 0.6), dim(skin, 0.15), rim=0.05)
    p.eye(0.46, -0.1, 0.04, white=False)
    p.dot(0.66, 0.02, 0.025, OL)

def mola_top(p, skin=C('a8a8a0'), belly=C('dcdcd4'), spot=C('8a8a84')):
    p.part([(0, -0.52), (-0.1, -0.7), (0.1, -0.7)], dim(skin, 0.1), rim=0.05)
    for s in (-1, 1):
        p.part(ell(s * 0.16, 0.24, 0.06, 0.04, s * 0.6), dim(skin, 0.15), rim=0.05)
    p.part(ell(0, 0, 0.16, 0.62), skin)
    p.part(ell(0, -0.25, 0.04, 0.22), dim(skin, 0.15), rim=0.05)
    for s in (-1, 1):
        p.eye(s * 0.1, 0.42, 0.03, white=False)

# ---- an anomalocaris (round 546): the hunter of the first seas, flaps down both sides, a fan tail, two spiked arms
def anomalocaris_top(p, shell=C('b0684a'), flap=C('d48a64'), arm=C('7a3a2a'), eye=C('1e1a1a')):
    for k in range(3):
        a = -0.6 + k * 0.6
        p.part([(0, -0.56), (0.32 * math.sin(a), -0.56 - 0.36 * math.cos(a)), (0.1 * math.sin(a + 0.3), -0.6)], flap, rim=0.05)
    for k in range(11):
        y = 0.38 - k * 0.088
        w = 0.24 - 0.012 * abs(k - 3)
        for s in (-1, 1):
            p.part(ell(s * (0.12 + w * 0.6), y, w * 0.7, 0.05, s * -0.25), flap, rim=0.05)
    def deco(d, p):
        for k in range(10):
            y = 0.36 - k * 0.088
            p.line([(-0.12, y - 0.04), (0.12, y - 0.04)], dim(shell, 0.3), 5, d)
    p.part(ell(0, -0.08, 0.14, 0.5), shell, deco)
    p.part(ell(0, 0.48, 0.16, 0.12), shell)
    for s in (-1, 1):
        pts = path(lambda t, s=s: (s * (0.08 + 0.18 * math.sin(t * 2.2)), 0.56 + 0.34 * t), 16)
        p.part(tube(pts, [0.05 - 0.035 * i / 15.0 for i in range(16)]), arm, rim=0.05)
        for i in range(2, 15, 3):
            x, y = pts[i]
            p.line([(x, y), (x - s * 0.06, y + 0.02)], lit(arm, 0.5), 4)
        p.line([(s * 0.12, 0.5), (s * 0.26, 0.56)], dim(shell, 0.3), 6)
        p.eye(s * 0.28, 0.57, 0.045, iris=eye, white=False)

LIONS_MANE = dict(bell=C('d0602a', 210), thread=(230, 120, 60, 160), arm=C('b03a1a', 210), canal=(255, 200, 150, 200), gonad=(150, 30, 20, 220), core=C('ffd0a0'))
BOX_JELLY = dict(bell=C('d8f0ff', 110), thread=(200, 230, 255, 130), arm=C('c0e4ff', 120), canal=(150, 220, 255, 210), gonad=(90, 170, 230, 210), core=C('eaffff'))
ICHTHYOSAUR = dict(skin=C('5a6e8a'), belly=C('d8dce4'), snout=True)
BELUGA = dict(skin=C('e8eef2'), belly=C('f6f8fa'), plain=True)
AURORA_ORCA = dict(skin=C('141820'), belly=C('e8f0ec'), plain=True, patch=C('c8ffe0'), dorsal=True, stars=C('6dffb0'))

# ---- a giant isopod, from above (round 547): a plated oval, seven pairs of short legs, a fan of a tail, long feelers
def isopod_top(p, shell=C('c8b8a0'), leg=C('a89880'), seam=None, glow=None):
    seam = seam or dim(shell, 0.3)
    for k in range(7):
        y = 0.4 - k * 0.13
        for s in (-1, 1):
            p.part(tube([(s * 0.26, y), (s * 0.42, y - 0.04), (s * 0.48, y - 0.1)], [0.03, 0.025, 0.012]), leg, rim=0.05)
    for s in (-1, 1):
        p.part(ell(s * 0.12, -0.76, 0.09, 0.05, s * 0.5), dim(shell, 0.1), rim=0.05)
        p.line([(s * 0.1, 0.72), (s * 0.24, 0.86), (s * 0.36, 0.98)], leg, 5)
    def deco(d, p):
        for k in range(9):
            y = 0.5 - k * 0.13
            p.line([(-0.36, y), (-0.2, y + 0.03), (0.2, y + 0.03), (0.36, y)], seam, 6, d)
    p.part(ell(0, -0.04, 0.37, 0.7), shell, deco)
    p.part(ell(0, 0.66, 0.24, 0.1), lit(shell, 0.08))
    for s in (-1, 1):
        p.part(ell(s * 0.17, 0.64, 0.05, 0.03), C('1a1a1e'), shade=False)
    if glow:
        for k in range(9):
            y = 0.5 - k * 0.13
            for s in (-1, 1):
                p.shine(s * 0.33, y, 0.014, glow)

# ---- a sea slug, from above (round 547): a soft body edged in colour, rows of finger-like gills along the back
def nudibranch_top(p, body=C('f2d84a'), cerata=C('f08a2a'), tip=C('fff4c0'), edge=C('ffffff')):
    for s in (-1, 1):
        p.part(tube([(s * 0.06, 0.66), (s * 0.08, 0.78), (s * 0.1, 0.88)], [0.035, 0.03, 0.02]), dim(cerata, 0.1), rim=0.05)
    def deco(d, p):
        d.polygon(p.Q(ell(0, 0, 0.22, 0.72)), outline=edge, width=8)
    p.part(ell(0, 0, 0.24, 0.74), body, deco)
    for k in range(8):
        y = 0.46 - k * 0.12
        for s in (-1, 1):
            for j in range(2):
                x = s * (0.06 + j * 0.08)
                p.part(ell(x, y, 0.04, 0.07, s * 0.3), cerata, rim=0.05)
                p.dot(x, y + 0.05, 0.018, tip)
    for k in range(5):
        a = -0.8 + k * 0.4
        p.line([(0, -0.62), (0.12 * math.sin(a), -0.62 - 0.14 * math.cos(a))], tip, 5)

# ---- a sea snail (round 547): a coiled shell on a long foot, two feelers; a scaled foot for the one that wears iron
def snail_side(p, shell=C('2a2622'), foot=C('d8702a'), band=None, scales=None):
    foot_pts = spindle(-0.78, 0.78, lambda t: 0.08 * hump(t, 0.7, 0.6) + 0.01, lambda t: 0.1 * hump(t, 0.6, 0.6) + 0.01)
    p.part(move(foot_pts, 0, 0.42), foot)
    for s in (0.0, 0.05):
        p.part(tube([(0.62, 0.36), (0.72 + s, 0.16), (0.78 + s, 0.04)], [0.03, 0.022, 0.014]), dim(foot, 0.1), rim=0.05)
        p.dot(0.78 + s, 0.03, 0.02, OL)
    if scales:
        for k in range(10):
            x = -0.62 + k * 0.12
            p.part(ell(x, 0.4, 0.06, 0.05), scales, rim=0.05)
    def deco(d, p):
        pts = [(-0.05 + 0.42 * (1 - t) * math.cos(t * 12.0), -0.05 + 0.42 * (1 - t) * math.sin(t * 12.0)) for t in [i / 80.0 for i in range(81)]]
        p.line(pts, lit(shell, 0.25), 7, d)
        if band:
            p.line([(-0.46, 0.05), (-0.2, -0.3), (0.2, -0.38), (0.36, -0.1)], band, 10, d)
    p.part(ell(-0.05, -0.05, 0.46, 0.44), shell, deco)

def snail_top(p, shell=C('2a2622'), foot=C('d8702a'), band=None, scales=None):
    p.part(ell(0, 0.05, 0.22, 0.78), foot)
    for s in (-1, 1):
        p.part(tube([(s * 0.06, 0.74), (s * 0.12, 0.88), (s * 0.16, 0.98)], [0.03, 0.022, 0.014]), dim(foot, 0.1), rim=0.05)
        if scales:
            for k in range(8):
                p.part(ell(s * 0.2, 0.5 - k * 0.14, 0.05, 0.06), scales, rim=0.05)
    def deco(d, p):
        pts = [(0.42 * (1 - t) * math.cos(t * 12.0), -0.1 + 0.42 * (1 - t) * math.sin(t * 12.0)) for t in [i / 80.0 for i in range(81)]]
        p.line(pts, lit(shell, 0.25), 7, d)
        if band:
            p.line([(-0.3, -0.42), (0.0, -0.5), (0.3, -0.42)], band, 10, d)
    p.part(ell(0, -0.1, 0.46, 0.46), shell, deco)

EMBER_ISOPOD = dict(shell=C('3a2a26'), leg=C('2a1e1a'), seam=C('ff6a20'), glow=C('ffa040'))
MAGMA_WYRM = dict(body=C('2a1a14'), band=C('c8401a'), crest=C('ff7a2a'), iris=C('ffe070'), glow=C('ff8a30'))
PITCH_CONCH = dict(shell=C('1a1816'), foot=C('c8682a'), band=C('4a3a2a'))
BASILOSAURUS = dict(body=C('6a6050'), band=C('4e4638'), crest=C('8a7e6a'), iris=C('e8d8a0'), spots=False)
SULPHUR_SLUG = dict(body=C('f4dc3a'), cerata=C('f07a1a'), tip=C('fff6c8'), edge=C('ffffff'))
SCALY_FOOT = dict(shell=C('5a5a62'), foot=C('c8301e'), band=C('8a8a94'), scales=C('3a3a42'))

# ---- a bony fish (round 548), for the cesspit's odder fish: lobed fins (the coelacanth), a lure and a mouth of
# needles (the angler), a clear dome over its head (the barreleye)
def bonyfish_side(p, skin=C('2a3a5a'), belly=None, fin=None, spots=None, lobes=False, lure=None, jaws=False, dome=None, eye=None, stripes=None, beak=None, lights=None):
    belly, fin = belly or lit(skin, 0.3), fin or dim(skin, 0.1)
    p.part([(-0.62, 0.0), (-0.98, -0.34), (-0.88, 0.0), (-0.98, 0.34)], fin, rim=0.05)
    if lobes:
        p.part(tube([(-0.7, 0.0), (-0.84, 0.0), (-0.94, 0.0)], [0.05, 0.06, 0.03]), fin, rim=0.05)
    p.part([(-0.42, -0.22), (-0.1, -0.44), (0.1, -0.26)], fin, rim=0.05)
    p.part([(-0.5, 0.18), (-0.36, 0.38), (-0.24, 0.2)], fin, rim=0.05)
    if lobes:
        for x0, y0, x1, y1 in ((0.2, 0.2, 0.1, 0.44), (-0.1, 0.22, -0.2, 0.46), (-0.36, -0.2, -0.46, -0.42)):
            p.part(tube([(x0, y0), ((x0 + x1) / 2, (y0 + y1) / 2), (x1, y1)], [0.045, 0.05, 0.03]), fin, rim=0.05)
    body = spindle(-0.72, 0.82, lambda t: 0.28 * hump(t, 0.55, 0.6) + 0.02, lambda t: 0.26 * hump(t, 0.5, 0.6) + 0.02)
    def deco(d, p):
        if stripes:
            for k, c in enumerate(stripes):
                x = -0.62 + k * (1.3 / len(stripes))
                d.polygon(p.Q([(x, -0.4), (x + 1.3 / len(stripes), -0.4), (x + 1.3 / len(stripes), 0.4), (x, 0.4)]), fill=c)
        d.polygon(p.Q(spindle(-0.7, 0.8, lambda t: -0.05, lambda t: 0.3 * hump(t, 0.5, 0.6))), fill=belly)
        p.line([(0.4, -0.2), (0.46, 0.0), (0.4, 0.2)], dim(skin, 0.3), 5, d)
        if spots:
            for x, y, r in ((-0.4, -0.08, 0.04), (-0.15, -0.16, 0.035), (0.05, -0.06, 0.04), (-0.3, 0.1, 0.03), (0.2, -0.16, 0.03), (-0.55, 0.02, 0.025), (0.0, 0.14, 0.03)):
                p.dot(x, y, r, spots, d)
    p.part(body, skin, deco)
    p.part(ell(0.28, 0.1, 0.1, 0.05, 0.5), fin, rim=0.05)
    if beak:
        p.part([(0.74, -0.06), (0.9, 0.0), (0.74, 0.08)], beak, rim=0.05)
        p.line([(0.76, 0.01), (0.88, 0.0)], OL, 3)
    if jaws:
        p.part([(0.6, 0.02), (0.98, 0.16), (0.9, 0.24), (0.58, 0.2)], dim(skin, 0.2), rim=0.05)
        for k in range(6):
            x = 0.64 + k * 0.055
            p.line([(x, 0.06 + k * 0.022), (x + 0.02, -0.02 + k * 0.022)], (246, 244, 232, 255), 4)
            p.line([(x, 0.2 + k * 0.008), (x + 0.015, 0.12 + k * 0.012)], (246, 244, 232, 255), 3)
    if lure:
        pts = path(lambda t: (0.5 + 0.5 * t, -0.26 - 0.34 * math.sin(t * 2.4)), 20)
        p.line(pts, dim(skin, 0.1), 5)
        p.shine(pts[-1][0], pts[-1][1], 0.04, lure)
    if lights:
        for k in range(9):
            p.shine(-0.6 + k * 0.15, 0.2 - 0.04 * abs(k - 4) * 0.5, 0.014, lights)
    if dome:
        p.part(ell(0.5, -0.18, 0.26, 0.2), dome, rim=0.05)
        for x in (0.44, 0.58):
            p.part(ell(x, -0.2, 0.035, 0.08), eye or C('6aff9a'), rim=0.05)
        p.dot(0.76, 0.02, 0.018, OL)
    else:
        p.eye(0.58, -0.08, 0.05, iris=eye or (10, 10, 14, 255))

def bonyfish_top(p, skin=C('2a3a5a'), belly=None, fin=None, spots=None, lobes=False, lure=None, jaws=False, dome=None, eye=None, stripes=None, beak=None, lights=None):
    fin = fin or dim(skin, 0.1)
    p.part([(0, -0.62), (-0.24, -0.98), (0, -0.88), (0.24, -0.98)], fin, rim=0.05)
    for s in (-1, 1):
        if lobes:
            p.part(tube([(s * 0.14, 0.24), (s * 0.3, 0.12), (s * 0.42, 0.04)], [0.05, 0.05, 0.03]), fin, rim=0.05)
            p.part(tube([(s * 0.12, -0.12), (s * 0.26, -0.24), (s * 0.36, -0.3)], [0.045, 0.045, 0.025]), fin, rim=0.05)
        else:
            p.part(ell(s * 0.2, 0.22, 0.1, 0.05, s * -0.5), fin, rim=0.05)
    body = swapxy(spindle(-0.72, 0.82, lambda t: 0.17 * hump(t, 0.55, 0.6) + 0.01, lambda t: 0.17 * hump(t, 0.55, 0.6) + 0.01))
    def deco(d, p):
        if stripes:
            for k, c in enumerate(stripes):
                y = -0.62 + k * (1.3 / len(stripes))
                d.polygon(p.Q([(-0.3, y), (0.3, y), (0.3, y + 1.3 / len(stripes)), (-0.3, y + 1.3 / len(stripes))]), fill=c)
        p.line([(0, -0.5), (0, 0.4)], dim(skin, 0.2), 6, d)
        if spots:
            for x, y, r in ((-0.06, -0.3, 0.03), (0.07, -0.05, 0.03), (-0.05, 0.2, 0.025), (0.04, -0.45, 0.02)):
                p.dot(x, y, r, spots, d)
    p.part(body, skin, deco)
    if dome:
        p.part(ell(0, 0.56, 0.14, 0.2), dome, rim=0.05)
        for s in (-1, 1):
            p.part(ell(s * 0.05, 0.56, 0.03, 0.06), eye or C('6aff9a'), rim=0.05)
    else:
        for s in (-1, 1):
            p.eye(s * 0.1, 0.6, 0.04, iris=eye or (10, 10, 14, 255))
    if lure:
        p.line([(0, 0.66), (0.04, 0.84), (0, 1.0)], dim(skin, 0.1), 5)
        p.shine(0, 1.0, 0.04, lure)

# ---- a siphonophore (round 548): a chain of little clear bells, each with its light and its threads, longer than a ship
def chain_top(p, bell=C('c8b0ff', 120), light=C('d8a0ff'), thread=(210, 190, 255, 120)):
    pts = path(lambda t: (0.22 * math.sin(t * 7.0), 0.92 - 1.84 * t), 40)
    p.line(pts, (220, 210, 255, 160), 5)
    for i in range(1, 40, 3):
        x, y = pts[i]
        for k in (-1, 1):
            p.line([(x, y), (x + k * 0.16, y - 0.06), (x + k * 0.22, y - 0.18)], thread, 2)
    p.part(ell(pts[0][0], pts[0][1], 0.06, 0.09), lit(bell, 0.2), rim=0.05)
    for i in range(2, 40, 3):
        x, y = pts[i]
        p.part(ell(x, y, 0.07, 0.05), bell, rim=0.05)
        p.shine(x, y, 0.014, light)

# ---- a sea pig (round 548): a pink sea cucumber that walks the floor on fat tube feet, with a few soft horns on its back
def seapig_side(p, body=C('f0b8c4', 220), foot=C('e098a8', 230), horn=C('f4c8d0', 220)):
    for k in range(6):
        x = 0.5 - k * 0.2
        p.part(tube([(x, 0.22), (x - 0.02, 0.36), (x - 0.04, 0.46)], [0.05, 0.045, 0.035]), foot, rim=0.05)
    def deco(d, p):
        for x, y in ((-0.3, -0.05), (0.0, -0.12), (0.3, -0.05), (-0.5, 0.05), (0.15, 0.08)):
            p.dot(x, y, 0.03, dim(body, 0.12), d)
    p.part(ell(0, 0.05, 0.72, 0.26), body, deco)
    for x0, x1 in ((0.4, 0.62), (0.28, 0.44), (0.14, 0.2)):
        p.part(tube(path(lambda t, x0=x0, x1=x1: (x0 + (x1 - x0) * t, -0.15 - 0.42 * t + 0.1 * t * t), 12), [0.045 - 0.025 * i / 11.0 for i in range(12)]), horn, rim=0.05)
    for k in range(5):
        a = -0.6 + k * 0.3
        p.line([(0.7, 0.12), (0.7 + 0.12 * math.cos(a), 0.12 + 0.12 * math.sin(a))], dim(body, 0.15), 5)
    p.dot(0.56, -0.02, 0.02, (60, 30, 40, 255))

COELACANTH = dict(skin=C('2e3e62'), belly=C('3e5078'), spots=C('d8dce8'), lobes=True)
BARRELEYE = dict(skin=C('2a2a30'), belly=C('4a4a52'), dome=C('d8f4ff', 90), eye=C('6aff9a'))
ANGLER = dict(skin=C('1e1a1e'), belly=C('2e2830'), lure=C('a0ffe0'), jaws=True, eye=C('d0d0ff'))
GOBLIN_SHARK = dict(skin=C('d8a0a0'), belly=C('ecc8c8'), snout=True)

# ---- a squid (round 549): a long mantle with fins at its point, an eye like a plate, eight arms and two longer
# tentacles with clubs, all trailing forward
def squid_side(p, mantle=C('a8302a'), arm=C('8a2420'), eye=C('f0f0d0'), hooks=None, glow=None):
    for k in range(4):
        y0 = 0.0 + (k - 1.5) * 0.04
        pts = path(lambda t, k=k, y0=y0: (0.32 + 0.6 * t, y0 + (k - 1.5) * 0.06 * t + 0.05 * math.sin(t * 6 + k)), 16)
        p.part(tube(pts, [0.05 - 0.04 * i / 15.0 for i in range(16)]), dim(arm, 0.08 * (k % 2)), rim=0.05)
    for k in (-1, 1):
        pts = path(lambda t, k=k: (0.32 + 0.74 * t, k * (0.06 + 0.14 * t) + 0.04 * math.sin(t * 5)), 20)
        p.part(tube(pts, [0.025] * 18 + [0.06, 0.03]), arm, rim=0.05)
        if hooks:
            x, y = pts[-2]
            for j in range(3):
                p.line([(x - 0.06 + j * 0.04, y - 0.03), (x - 0.05 + j * 0.04, y + 0.03)], hooks, 3)
    p.part([(-0.62, 0.0), (-0.98, -0.24), (-1.0, 0.0), (-0.98, 0.24)], dim(mantle, 0.1), rim=0.05)
    def deco(d, p):
        for x, y in ((-0.5, -0.04), (-0.3, -0.1), (-0.1, -0.06), (-0.2, 0.06), (0.05, 0.04), (-0.6, 0.06)):
            p.dot(x, y, 0.03, lit(mantle, 0.2), d)
    p.part(spindle(-0.96, 0.2, lambda t: 0.17 * hump(t, 0.7, 0.6) + 0.01, lambda t: 0.17 * hump(t, 0.7, 0.6) + 0.01), mantle, deco)
    p.part(ell(0.26, 0.0, 0.13, 0.15), dim(mantle, 0.05))
    p.eye(0.26, -0.03, 0.09, iris=(20, 20, 40, 255))
    if glow:
        for x in (-0.7, -0.45, -0.2, 0.05):
            p.shine(x, 0.0, 0.02, glow)

def squid_top(p, mantle=C('a8302a'), arm=C('8a2420'), eye=C('f0f0d0'), hooks=None, glow=None):
    for k in range(8):
        a = (k - 3.5) * 0.11
        pts = path(lambda t, a=a: (math.sin(a) * (0.1 + 0.5 * t) + 0.03 * math.sin(t * 6 + a * 10), 0.36 + 0.5 * t), 14)
        p.part(tube(pts, [0.045 - 0.035 * i / 13.0 for i in range(14)]), dim(arm, 0.08 * (k % 2)), rim=0.05)
    for k in (-1, 1):
        pts = path(lambda t, k=k: (k * (0.04 + 0.1 * t), 0.36 + 0.66 * t), 18)
        p.part(tube(pts, [0.022] * 16 + [0.05, 0.025]), arm, rim=0.05)
    for s in (-1, 1):
        p.part([(0, -0.98), (s * 0.3, -0.72), (0, -0.56)], dim(mantle, 0.1), rim=0.05)
    def deco(d, p):
        for x, y in ((-0.05, -0.5), (0.06, -0.3), (-0.06, -0.1), (0.05, 0.1)):
            p.dot(x, y, 0.03, lit(mantle, 0.2), d)
    p.part(swapxy(spindle(-0.96, 0.3, lambda t: 0.16 * hump(t, 0.7, 0.6) + 0.01, lambda t: 0.16 * hump(t, 0.7, 0.6) + 0.01)), mantle, deco)
    for s in (-1, 1):
        p.eye(s * 0.13, 0.34, 0.06, iris=(20, 20, 40, 255))
    if glow:
        for y in (-0.7, -0.45, -0.2, 0.05):
            p.shine(0, y, 0.02, glow)

GOLIATH = dict(skin=C('6a5a3e'), belly=C('9a8a66'), spots=C('3e3426'))
WRAITH = dict(skin=C('d8e8f0', 120), belly=C('f0f8ff', 100), spot=C('f8ffff', 140), glow=C('a0e0ff'))
SPERM_WHALE = dict(skin=C('4a4a50'), belly=C('6a6a72'), plain=True, scars=C('d8d4cc'))
COLOSSAL = dict(mantle=C('a8302a'), arm=C('8a2420'), hooks=C('f4f0e0'))
SEA_OTTER = dict(fur=C('5a3e2a'), belly=C('c8b090'), spot=C('4a3220'))
OARFISH = dict(body=C('d8dce4'), band=C('a8aeb8'), crest=C('e83a3a'), iris=C('202020'), spots=False)

# ---- a feather star (round 550): a small cup with ten feathered arms that it rows through the water with
def featherstar_top(p, arm=C('e0b040'), pinnule=C('f4d880'), cup=C('a07020')):
    for k in range(10):
        a = k * math.pi / 5 + 0.15
        pts = path(lambda t, a=a: (math.cos(a + 0.5 * t) * (0.12 + 0.8 * t), math.sin(a + 0.5 * t) * (0.12 + 0.8 * t)), 18)
        for i in range(2, 17, 2):
            x, y = pts[i]
            nx, ny = -math.sin(a + 0.5 * i / 17.0), math.cos(a + 0.5 * i / 17.0)
            for sgn in (-1, 1):
                p.line([(x, y), (x + sgn * nx * 0.09, y + sgn * ny * 0.09)], pinnule, 5)
        p.part(tube(pts, [0.055 - 0.035 * i / 17.0 for i in range(18)]), arm, rim=0.05)
    p.part(ell(0, 0, 0.16, 0.16), cup)
    for k in range(5):
        a = k * 2 * math.pi / 5
        p.dot(0.08 * math.cos(a), 0.08 * math.sin(a), 0.025, lit(cup, 0.3))

# ---- a sea angel (round 550): a clear little body like a candle flame with two beating wings and an orange heart
def seaangel_side(p, body=C('e8f4ff', 140), gut=C('ff7a3a'), wing=C('d8ecff', 150)):
    for s in (-1, 1):
        p.part([(0.3, 0.0), (0.2 + 0.1 * s, -0.58 * s), (0.04, -0.5 * s), (0.12, -0.04 * s)], wing, rim=0.05)
    p.part(spindle(-0.8, 0.62, lambda t: 0.2 * hump(t, 0.7, 0.8) + 0.01, lambda t: 0.2 * hump(t, 0.7, 0.8) + 0.01), body, rim=0.05)
    p.part(ell(0.0, 0.0, 0.2, 0.1), gut, rim=0.05)
    p.shine(0.0, 0.0, 0.04, gut)
    p.part(ell(0.5, 0.0, 0.1, 0.12), lit(body, 0.3), rim=0.05)

PARROTFISH = dict(skin=C('3ac0b0'), belly=C('f0c0e0'), fin=C('f07ab0'), stripes=[C('3ac0b0'), C('70e070'), C('f0e060'), C('f09a40'), C('e060a0'), C('8a70e0')], beak=C('f4f0e0'))
GLASS_SQUID = dict(mantle=C('d8f0ff', 120), arm=C('c0e0ff', 130), glow=C('ff80e0'))
FEATHERSTAR = dict(arm=C('c86a2a'), pinnule=C('f0b070'), cup=C('8a4018'))
XIPHACTINUS = dict(skin=C('8a98a8'), belly=C('e0e4ea'), fin=C('6a7888'), jaws=True)
NEBULA_EEL = dict(body=C('1a1438'), band=C('4a2a7a'), crest=C('8a5ad8'), iris=C('fff0b0'), glow=C('fff0b0'))

# ---- a spider crab (round 551): a small knobbed body on eight legs longer than a person, and two thin claws
def spidercrab_top(p, shell=C('d8762a'), leg=C('c8682a'), spot=C('f4e8d8')):
    for k in range(4):
        for s in (-1, 1):
            a = -0.5 + k * 0.36
            knee = (s * (0.2 + 0.42 * math.cos(a)), 0.05 - 0.42 * math.sin(a) - 0.1)
            foot = (s * (0.22 + 0.76 * math.cos(a - 0.25)), 0.05 - 0.82 * math.sin(a - 0.25) + 0.04)
            p.part(tube([(s * 0.14, -0.02 + k * 0.0), knee], [0.045, 0.04]), leg, rim=0.05)
            p.part(tube([knee, foot], [0.04, 0.022]), leg, rim=0.05)
            p.dot(knee[0], knee[1], 0.03, spot)
    for s in (-1, 1):
        p.part(tube([(s * 0.1, 0.2), (s * 0.2, 0.46), (s * 0.16, 0.7)], [0.03, 0.026, 0.02]), leg, rim=0.05)
        p.part(ell(s * 0.16, 0.74, 0.035, 0.06), lit(leg, 0.2), rim=0.05)
    def deco(d, p):
        for x, y in ((-0.08, -0.06), (0.08, -0.04), (0.0, 0.08), (-0.1, 0.1), (0.1, 0.12), (0.0, -0.14)):
            p.dot(x, y, 0.022, spot, d)
    p.part(ell(0, 0.0, 0.2, 0.22, bump=lambda t: 1 + 0.05 * math.cos(9 * t)), shell, deco)
    for s in (-1, 1):
        p.eye(s * 0.06, 0.22, 0.022, white=False)

# ---- a tardigrade grown huge (round 551): a plump barrel in four folds on eight stubby clawed legs, a round mouth
def tardigrade_side(p, body=C('e0cca8', 230), claw=C('4a3a2a')):
    for k in range(4):
        x = 0.42 - k * 0.3
        p.part(tube([(x, 0.18), (x - 0.02, 0.36), (x - 0.04, 0.44)], [0.07, 0.065, 0.05]), dim(body, 0.08), rim=0.05)
        for j in (-1, 0, 1):
            p.line([(x - 0.04, 0.46), (x - 0.04 + j * 0.05, 0.54)], claw, 4)
    def deco(d, p):
        for k in range(3):
            x = 0.26 - k * 0.3
            p.line([(x, -0.32), (x + 0.03, 0.0), (x, 0.3)], dim(body, 0.2), 5, d)
        for x, y in ((0.3, -0.1), (0.0, -0.18), (-0.3, -0.12), (-0.5, 0.0), (0.1, 0.1)):
            p.dot(x, y, 0.03, lit(body, 0.3), d)
    p.part(ell(-0.04, 0.0, 0.66, 0.34), body, deco)
    p.part(ell(0.66, -0.02, 0.1, 0.12), lit(body, 0.1), rim=0.05)
    p.dot(0.74, 0.0, 0.04, dim(body, 0.5), ol=OL)
    p.dot(0.6, -0.1, 0.018, OL)

def tardigrade_top(p, body=C('e0cca8', 230), claw=C('4a3a2a')):
    for k in range(4):
        y = 0.4 - k * 0.28
        for s in (-1, 1):
            p.part(tube([(s * 0.26, y), (s * 0.4, y - 0.02), (s * 0.46, y - 0.04)], [0.06, 0.055, 0.045]), dim(body, 0.08), rim=0.05)
            for j in (-1, 0, 1):
                p.line([(s * 0.48, y - 0.04), (s * 0.54, y - 0.04 + j * 0.04)], claw, 4)
    def deco(d, p):
        for k in range(3):
            y = 0.26 - k * 0.28
            p.line([(-0.3, y), (0, y + 0.03), (0.3, y)], dim(body, 0.2), 5, d)
    p.part(ell(0, -0.02, 0.32, 0.66), body, deco)
    p.part(ell(0, 0.66, 0.12, 0.1), lit(body, 0.1), rim=0.05)
    p.dot(0, 0.72, 0.04, dim(body, 0.5), ol=OL)
    for s in (-1, 1):
        p.dot(s * 0.08, 0.58, 0.018, OL)

PILOTFISH = dict(skin=C('8a98b0'), belly=C('d8e0ea'), fin=C('5a6880'), stripes=[C('8a98b0'), C('2a3448'), C('8a98b0'), C('2a3448'), C('8a98b0'), C('2a3448'), C('8a98b0')])
SPIDER_CRAB = dict(shell=C('d8762a'), leg=C('c8682a'), spot=C('f4e8d8'))
MOONFISH = dict(skin=C('b8b0c0'), belly=C('e0c8d0'), fin=C('e0302a'), spots=C('f4f4f8'))
CLEANER = dict(body=C('f4f0ea', 230), gut=C('e0302a'), glow=None)
VIPERFISH = dict(skin=C('1a2028'), belly=C('2a3440'), fin=C('2a3038'), jaws=True, lights=C('80c0ff'), eye=C('d0e0ff'))

# ---- below the unbottom (round 554)
SKY_RAY = dict(skin=C('8ec8f0'), belly=C('f4faff'), spot=C('ffffff'))
STORM_EEL = dict(body=C('2a2e3a'), band=C('f0e040'), crest=C('ffe060'), iris=C('ffffff'), glow=C('fff070'))
BLOODWORM = dict(body=C('c83a4a'), band=C('e86a7a'), crest=C('a02a3a'), iris=C('200a0a'), spots=True)
HEART_JELLY = dict(bell=C('c01a2a', 200), thread=(220, 60, 80, 150), arm=C('8a0a1a', 200), canal=(255, 140, 150, 200), gonad=(120, 0, 20, 220), core=C('ff6070'))
HALL_WARDEN = dict(skin=C('8a8680'), belly=C('c8c4bc'), scute=C('6a6660'))
def marblecrab_top(p): coralback_top(p, C('e8e4dc'), C('b8b4ac'), False, C('a8a4a0'))

# ---- more strata (round 555)
INK_SQUID = dict(mantle=C('2a2232'), arm=C('3a3044'))
PETAL_ANGEL = dict(body=C('ffe0f0', 160), gut=C('ffd040'), wing=C('ffc0e0', 180))
SHARD_MANTIS = dict(body=C('e0f4ff', 150), gut=C('80e0ff'), glow=C('c0f0ff'))
HELMET_EEL = dict(body=C('4a6a4a'), band=C('b08840'), crest=C('8aa070'), iris=C('ffe0a0'), spots=True)
def pagelouse_top(p): isopod_top(p, C('d8d4c8'), C('b8b4a8'), C('9a968a'), None)
def brasscrab_top(p): coralback_top(p, C('b08840'), C('8a6a30'), True, C('d8b060'))

# ---- thirds for the strata (round 556)
FEATHERFIN = dict(skin=C('6ab4e8'), belly=C('f4faff'), fin=C('e0f0ff', 200), lobes=True)
RAIN_JELLY = dict(bell=C('8a94a8', 170), thread=(190, 220, 255, 170), arm=C('6a7488', 190), canal=(220, 235, 255, 200), gonad=(90, 100, 130, 200), core=C('d8f0ff'))
VEIN_EEL = dict(body=C('1e2440'), band=C('c02a3a'), crest=C('3a4470'), iris=C('ff6070'))
MOSAIC_FISH = dict(skin=C('2a5a8a'), belly=C('e8d8b0'), fin=C('c0602a'), stripes=[C('2a5a8a'), C('d8a840'), C('c0602a'), C('2a5a8a'), C('d8a840'), C('c0602a'), C('2a5a8a')])
def pulsecrab_top(p): coralback_top(p, C('c83a4a'), C('8a1a2a'), False, C('f07a8a'))
def plinthoct_top(p): lamplighter_top(p, C('9a968e'), C('c8c4bc'), False)

# ---- thirds for the strata, part two (round 557)
QUILLFISH = dict(skin=C('2a2e3e'), belly=C('d8d0b8'), fin=C('4a4e5e'), beak=C('d8c890'))
SHELF_MORAY = dict(body=C('d8ccaa'), band=C('a07a4a'), crest=C('b8a884'), iris=C('302010'), spots=True)
GLASS_SNAIL = dict(shell=C('e0f4ff', 150), foot=C('f4c0d0'), band=C('ffffff', 180))
LIGHTEATER = dict(body=C('2a2430'), cerata=C('e0b040'), tip=C('fff0b0'), edge=C('6a5a7a'))
RUST_STAR = dict(body=C('b0542a'), bump=C('e08a4a'))
BELL_RINGER = dict(skin=C('4a5a3a'), belly=C('8a8a5a'), spots=C('b08840'))

# ---- thirds for the spring layers (round 558)
HATCHETFISH = dict(skin=C('c8d4e0'), belly=C('f4f8ff'), fin=C('a8b8c8', 200), lights=C('80c8ff'))
SIXGILL = dict(skin=C('6a5e50'), belly=C('a89a88'), tips=None)
POMPEII_WORM = dict(body=C('e8d8c8'), band=C('a8a098'), crest=C('e03030'), iris=C('302020'), spots=True)
def yeticrab_top(p): coralback_top(p, C('f0ece0'), C('e4dccc'), False, C('d8d0c0'))
FANGTOOTH = dict(skin=C('1e1a1c'), belly=C('2e2a2c'), jaws=True, eye=C('c0c8d0'))
DRAGONFISH = dict(skin=C('141218'), belly=C('22202a'), lure=C('a0e0ff'), jaws=True, eye=C('ff3030'), lights=C('ff4040'))

# ---- thirds for the spring layers, part two (round 559)
BONE_WORM = dict(body=C('f0e8dc'), cerata=C('d83040'), tip=C('ff8a90'), edge=C('ffffff'))
CHIMAERA = dict(skin=C('c8c4d0'), belly=C('e8e4ec'), tips=None)
LOOKDOWN = dict(skin=C('d8e0e8'), belly=C('f8fbff'), fin=C('b8c4d0', 200), dome=None)
REFLECTION = dict(skin=C('c8d0d8'), belly=C('f0f4f8'), spot=C('ffffff'))
COOKIECUTTER = dict(skin=C('6a5a48'), belly=C('a8c8a0'), tips=None)
VAMPIRE_SQUID = dict(mantle=C('5a1a24'), arm=C('3a1018'), eye=C('a0c8ff'), glow=C('80c0ff'))

# ---- night thirds for the shallow layers (round 562)
FIREFLY_SQUID = dict(mantle=C('3a4a8a'), arm=C('2a3a7a'), eye=C('e0f0ff'), glow=C('60b0ff'))
FLASHLIGHTFISH = dict(skin=C('1a1c24'), belly=C('2a2c34'), eye=C('d0ffe8'), lights=C('a0fff0'))
CLOWN_TRIGGER = dict(skin=C('1a1a1e'), belly=C('f4f4f0'), fin=C('f0c830'), spots=C('f4f4f0'), beak=C('f07a2a'))
BOBBIT_WORM = dict(body=C('8a5a3a'), band=C('c8a040'), crest=C('a0703a'), iris=C('101010'), spots=True)

# ---- thirds for the summer layers (round 563)
SERGEANT_MAJOR = dict(skin=C('e8d040'), belly=C('e8ecf0'), fin=C('c8b040'), stripes=[C('e8d040'), C('1a1a1e'), C('e8d040'), C('1a1a1e'), C('e8d040'), C('1a1a1e'), C('e8d040')])
SPANISH_DANCER = dict(body=C('d82a3a'), cerata=C('f05060'), tip=C('ffffff'), edge=C('ffffff'))
MAN_O_WAR = dict(bell=C('8a70e8', 190), thread=(80, 120, 255, 170), arm=C('5a4ac8', 200), canal=(200, 160, 255, 200), gonad=(255, 120, 200, 200), core=C('c0a0ff'))
def leatherback_top(p): frostshell_top(p, C('2a2c30'), C('3a3c42'), (90, 94, 100, 255), (230, 230, 235, 220))
PUMICE_FISH = dict(skin=C('a8a49c'), belly=C('d8d4cc'), fin=C('8a8680'), spots=C('6a665e'))
OBSIDIAN_RAY = dict(skin=C('1a1a20'), belly=C('2a2a30'), spot=C('ff8a2a'), glow=C('ff7a1a'))

# ---- thirds for the autumn layers (round 565)
GARIBALDI = dict(skin=C('f07a1a'), belly=C('f49a3a'), fin=C('e86a10'))
HORN_SHARK = dict(skin=C('8a6a48'), belly=C('c8b090'), tips=None, scars=None)
ORTHOCONE = dict(mantle=C('c87a4a'), arm=C('8a5a3a'), eye=C('f0e0c0'), hooks=None)
LIOPLEURODON = dict(skin=C('3a4a5a'), belly=C('a8b0b8'), scute=C('2a3440'))
SPIKE_SALMON = dict(skin=C('6a7a8a'), belly=C('e8a0a0'), fin=C('5a6a7a'), spots=C('2a3038'), jaws=True)
PITCH_LAMPREY = dict(body=C('1e1a16'), band=C('3a2e22'), crest=C('2a2218'), iris=C('d8a040'), spots=True)

# ---- thirds for the winter layers (round 567)
HARP_SEAL = dict(fur=C('b8bcc4'), belly=C('e8eaee'), spot=C('1e2024'))
def snowcrab_top(p): coralback_top(p, C('e8a070'), C('e0905a'), False, C('f4c8a0'))
ICEFISH = dict(skin=C('dce8f0', 200), belly=C('f4f8fc', 220), fin=C('e8f4ff', 160), jaws=True)
def giantseaspider_top(p): seaspider_top(p, C('f0e4d0'), C('c8a888'), 2.4)
BOWHEAD = dict(skin=C('1e2228'), belly=C('3a3e46'), plain=True)
GLIMMER_SQUID = dict(mantle=C('c8f0e8', 120), arm=C('b0e0e0', 130), glow=C('60ffb0'))

# ---- thirds for the whale fall, the sulphur springs and the glowing curtain (round 569)
def squatlobster_top(p): coralback_top(p, C('f0ece8'), C('e0d4cc'), False, C('d8c8c0'))
RATTAIL = dict(skin=C('8a8a90'), belly=C('b8b8c0'), fin=C('6a6a70'), eye=C('e0e8ff'))
def ventoctopus_top(p): lamplighter_top(p, C('f0ece4'), C('fffcf4'), False)
EELPOUT = dict(body=C('e8a8b0'), band=C('d890a0'), crest=C('f0c0c8'), iris=C('302020'))
LANTERNFISH = dict(skin=C('8a98b0'), belly=C('d8e0ec'), fin=C('6a7890'), lights=C('80d0ff'))
LOOSEJAW = dict(skin=C('141218'), belly=C('1e1c24'), jaws=True, eye=C('ff2a2a'), lights=C('ff3030'))

# ---- thirds for the deep seasons, part one (round 571)
def brinecrab_top(p): coralback_top(p, C('f0c0c0'), C('e0a8a8'), False, C('f8dcdc'))
BRINE_SKATER = dict(skin=C('8a9098'), belly=C('d8dce0'), spot=C('b8c0c8'))
BASKET_SHRIMP = dict(body=C('f0f4ff', 150), gut=C('ffb0a0'), glow=None)
ROCKFISH = dict(skin=C('d8602a'), belly=C('f0a070'), fin=C('c04a20'), spots=C('f0d0b0'))
SHIPWORM = dict(body=C('f0e8d8'), band=C('e0d4c0'), crest=C('d8c8a8'), iris=C('202020'))
GHOST_NET = dict(bell=C('8a9a80', 170), thread=(170, 190, 160, 170), arm=C('6a7a60', 190), canal=(200, 215, 190, 200), gonad=(120, 140, 110, 200), core=C('c8d8b8'))

# ---- thirds for the deep seasons, part two (round 573)
FLAMBOYANT = dict(body=C('8a3ab0'), band=C('f0d040'), fin=C('f4f0ff', 210))
HUMBOLDT = dict(mantle=C('c8302a'), arm=C('a8241e'), eye=C('f0f0d0'), hooks=C('f4f4f4'))
PEARLFISH = dict(body=C('e4eef4'), band=C('f4f8fc'), crest=C('f8fbff'), iris=C('202020'))
COWRIE = dict(shell=C('f0e8d8'), foot=C('6a5040'), band=None, scales=C('3a2a1e'))
MANDARIN = dict(skin=C('2a6ae0'), belly=C('f08a2a'), fin=C('f07a1a'), stripes=[C('2a6ae0'), C('f08a2a'), C('2a6ae0'), C('3ac0a0'), C('2a6ae0'), C('f08a2a'), C('2a6ae0')])
CRYSTAL_JELLY = dict(bell=C('e8f4ff', 110), thread=(220, 240, 255, 130), arm=C('d8ecf8', 130), canal=(120, 255, 150, 220), gonad=(90, 240, 130, 220), core=C('a0ffc0'))

# ---- thirds for the deep seasons, part three (round 574)
CLADOSELACHE = dict(skin=C('6a7480'), belly=C('c8ccd2'), tips=None, armour=None)
LEEDSICHTHYS = dict(skin=C('a8b0b8'), belly=C('e8ecf0'), fin=C('8a929a'), spots=C('c8ced4'), jaws=False)
METEOR_SNAIL = dict(shell=C('2a2a2e'), foot=C('8a8a90'), band=C('6a8aff'), scales=None)
CONSTELLATION = dict(skin=C('14141c'), belly=C('2a2a34'), spot=C('f4f4ff'), glow=C('c0d0ff'))
REMORA = dict(skin=C('6a6e74'), belly=C('9a9ea4'), fin=C('5a5e64'), stripes=[C('6a6e74'), C('3a3e44'), C('6a6e74')])
BLACK_SWALLOWER = dict(skin=C('141418'), belly=C('e8d8d0'), jaws=True)

# ---- thirds for the hollow moon and the black maw (round 575)
def cratercrab_top(p): coralback_top(p, C('a8a8a4'), C('8a8a86'), False, C('7a7a76'))
EARTHSHINE = dict(skin=C('4a8ad8'), belly=C('e8f4ff'), fin=C('8ac0f0', 200), lights=C('c0e8ff'), spots=C('f0f8ff'))
def tonguebiter_top(p): isopod_top(p, C('f0e4dc'), C('d8c8bc'), C('c8b4a8'), None)
def toothhermit_top(p): coralback_top(p, C('f4f0e4'), C('c8603a'), False, C('e0d8c4'))

# ---- thirds for the strata, part three (round 576)
CLOUD_WHALE = dict(skin=C('f0f4f8'), belly=C('ffffff'), plain=True)
OWLFISH = dict(skin=C('7a5a3a'), belly=C('c8a878'), fin=C('a07a50', 210), eye=C('f0d040'), spots=C('5a3e24'))
CORPUSCLE = dict(skin=C('c8202a'), belly=C('e8404a'), spot=C('8a1018'))
WHITE_CELL = dict(bell=C('f0f0ea', 180), thread=(240, 240, 230, 150), arm=C('e0e0d8', 190), canal=(220, 220, 200, 200), gonad=(200, 200, 180, 210), core=C('ffffff'))
BATFISH = dict(skin=C('9a7458'), belly=C('d8b090'), spot=C('e02a3a'), horns=C('e02a3a'))
def sexton_top(p): coralback_top(p, C('e8e4dc'), C('c8c0b4'), False, C('b8b0a4'))

# ---- thirds for the strata, part four (round 577)
def archivist_top(p): frostshell_top(p, C('7a5a3a'), C('8a6a4a'), (60, 44, 28, 255), (200, 180, 150, 200))
CANDLE_JELLY = dict(bell=C('f0e0c0', 170), thread=(255, 230, 180, 150), arm=C('e0c8a0', 190), canal=(255, 210, 120, 220), gonad=(255, 180, 80, 220), core=C('ffd060'))
JEWELFISH = dict(skin=C('2ab070'), belly=C('e8d040'), fin=C('1a9060'), spots=C('f0e070'))
GLASS_EEL = dict(body=C('e8f0f4'), band=C('d8e4ec'), crest=C('f0f6fa'), iris=C('101010'))
CLAPPER = dict(skin=C('b08840'), belly=C('d8b060'), spot=C('8a6a30'))
def portholeoct_top(p): lamplighter_top(p, C('c08a50'), C('f0d0a0'), False)

# ---- rare visitors (round 578)
BLOOMBACK = dict(fur=C('7a8a8a'), belly=C('c0c8c4'), spot=C('f0a0c0'))
GOLDEN_MANTA = dict(skin=C('c89a30'), belly=C('f4e4b0'), spot=C('f0d070'), horns=C('a07820'))
SNOWBALL = dict(skin=C('d8eef8'), belly=C('f6fbff'), spot=C('a8d0e8'))
def crownedcrab_top(p): coralback_top(p, C('b83a28'), C('9a3020'), False, C('e8c040'))
GHOST_WHALE = dict(skin=C('e4eef6', 190), belly=C('f6fafd', 200), plain=True)
IMMORTAL_JELLY = dict(bell=C('f0f4f8', 110), thread=(240, 240, 250, 130), arm=C('e8ecf0', 130), canal=(230, 60, 60, 220), gonad=(200, 30, 40, 230), core=C('e03030'))
PHOENIX = dict(skin=C('c83018'), belly=C('f0a030'), fin=C('ffd040'), spots=C('ff7020'))
PHANTOM_JELLY = dict(bell=C('6a1a20', 220), thread=(120, 30, 40, 120), arm=C('5a1218', 230), canal=(160, 50, 60, 200), gonad=(90, 10, 20, 230), core=C('a03040'))
SCALE['Fish_Pit_GhostWhale'] = 0.34

# ---- rare visitors, part two (round 579)
STELLER = dict(fur=C('4a3e34'), belly=C('6a5c50'), spot=C('3a3028'))
def glassstag_top(p):
    coralback_top(p, C('dce6ec', 235), C('c4d0d8', 235), False, C('eef6fb', 220))
    glass = C('bfe8ff')
    for s in (-1, 1):
        p.part(tube([(s * 0.08, 0.3), (s * 0.26, 0.44), (s * 0.55, 0.58), (s * 0.82, 0.64)], [0.075, 0.065, 0.05, 0.025]), glass, rim=0.05)
        p.part(tube([(s * 0.3, 0.46), (s * 0.42, 0.34), (s * 0.48, 0.22)], [0.05, 0.035, 0.018]), glass, rim=0.05)
        p.part(tube([(s * 0.55, 0.58), (s * 0.62, 0.74), (s * 0.6, 0.86)], [0.045, 0.032, 0.016]), glass, rim=0.05)
        p.part(tube([(s * 0.68, 0.61), (s * 0.78, 0.48)], [0.035, 0.016]), glass, rim=0.05)
def whitewaterbear_top(p): tardigrade_top(p, C('cfe6f4', 235), C('6a8aa0'))
def whitewaterbear_side(p): tardigrade_side(p, C('cfe6f4', 235), C('6a8aa0'))
BLUE_WHALE = dict(skin=C('5a7890'), belly=C('9ab0c0'), mottle=C('8aa4b8'), plain=True)
TITANICHTHYS = dict(skin=C('6a6a5a'), belly=C('b0aa94'), fin=C('5a5a4a'), dome=C('8a826a'))
AURORA_SIREN = dict(fur=C('dfe8e4'), belly=C('f2f6f4'), spot=C('60ffb0'))
def kettleoct_top(p): lamplighter_top(p, C('7a3a8a'), C('c080d0'), False)
ASPHALT_STURGEON = dict(skin=C('1e1e22'), belly=C('4a4a50'), fin=C('2a2a30'), spots=C('5a5a64'))
SCALE['Fish_Pit_BlueWhale'] = 0.3
SCALE['Fish_Pit_StellerSeaCow'] = 0.38

# ---- rare visitors, part three (round 580)
HELLBENDER = dict(skin=C('a88a28'), glow=C('1e1a10'), gill=C('d0b030'))
CHOIRMASTER = dict(skin=C('ddd4c0'), belly=C('f2ecdc'), fin=C('c8bea8'), lure=C('ffffff'), jaws=True)
LOOKING_GLASS = dict(skin=C('c4ccd4'), belly=C('eef2f6'), spot=C('ffffff'))
DRIFTING_EYE = dict(bell=C('f4f0ea', 240), thread=(230, 210, 210, 150), arm=C('e8d8d8', 180), canal=(200, 40, 40, 230), gonad=(214, 120, 70, 230), core=C('101014'))
LANTERN_WHALESHARK = dict(skin=C('2a3a58'), belly=C('c8d4e0'), scars=C('80d8ff'))
PICKLED = (C('d4ccaa'), C('ece6cc'), C('b4b08a'), C('c4be98'))
def spongehermit_top(p): coralback_top(p, C('e8e2cc'), C('c87a40'), False, C('f8f4e4'))
BARNACLE_SHARK = dict(skin=C('5c625a'), belly=C('d8dad4'), scars=C('d4ceb8'))
SCALE['Fish_Pit_LanternWhaleShark'] = 0.36

# ---- rare visitors, part four (round 581): every layer place has one now
ARGONAUT = dict(shell=C('f4f0e6'), foot=C('d89a8a'), band=C('e4dcc8'))
PEARL_DRAGON = dict(body=C('ece6e8'), band=C('b8c8e8'), crest=C('f4c8dc'), iris=C('e060a0'), spots=True)
PRISM_CUTTLE = dict(body=C('a0e0d0'), band=C('e070c0'), fin=C('f0f070', 220))
HALLUCIGENIA = dict(body=C('e0a890'), joint=C('a86850'), thick=1.6)
WISHING_STAR = dict(body=C('f0b040'), bump=C('fff0b0'), glow=C('ffd060'))
LEVIATHAN_CALF = dict(body=C('4a3e30'), band=C('d0a030'), crest=C('f0c860'), iris=C('fff0a0'), glow=C('ffd060'))
MOON_HARE = dict(body=C('c8c8cc'), cerata=C('a8a8b0'), tip=C('ececf0'), edge=C('ffffff'))
TOOTH_FAIRY = dict(skin=C('f4f4f0'), belly=C('ffffff'), fin=C('e8eef8', 200), lobes=True)

# ---- rare visitors for the strata (round 582)
THUNDER_RAY = dict(skin=C('1e2028'), belly=C('5a5e6a'), spot=C('f0f8ff'), glow=C('b0e0ff'))
PACEMAKER = dict(bell=C('d02838', 200), thread=(240, 90, 100, 150), arm=C('b01828', 200), canal=(255, 160, 160, 220), gonad=(255, 60, 70, 230), core=C('ff7080'))
STONE_CARP = dict(skin=C('8a8a84'), belly=C('b4b2aa'), fin=C('76766e'), spots=C('a0b080'))
BOOKWORM = dict(body=C('ece4d0'), band=C('2a2a30'), crest=C('e0d6bc'), iris=C('202020'))
HUMMINGFISH = dict(skin=C('20b070'), belly=C('a0f0c0'), fin=C('e0f8f0', 160), spots=C('40e0a0'))
CLOCKWORK = dict(shell=C('c09040'), foot=C('d8a070'), band=C('8a6020'))

# ---- the egg orchard (round 595)
EGG_THIEF = dict(skin=C('f0c828'), belly=C('fff0a0'), fin=C('e0a020'), stripes=[C('f0c828'), C('f0c828'), C('f0c828'), C('1a1a1a'), C('f0c828')])
NURSEMAID = dict(body=C('f4a8b8', 190), gut=C('e06080'))
PRUNER = dict(shell=C('e4dccc'), leg=C('d0c6b2'), spot=C('8a7a6a'))
HATCHLING = dict(skin=C('d4ecee', 200), belly=C('f8c838'), fin=C('ffffff', 90), eye=C('101010'))
BROOD_EEL = dict(body=C('ece0d8'), band=C('c04848'), crest=C('e0c8c0'), iris=C('302020'))
EGG_WARDEN = dict(skin=C('6a6e72'), belly=C('d8dadc'), whorl=True)
SCALE['Fish_Pit_EggMother'] = 0.36
EGG_MOTHER = dict(skin=C('e4dccc'), belly=C('f6f2ea'), spot=C('c0a468'))

# ---- the upside-down sea (round 597)
UPSIDE_CATFISH = dict(skin=C('6a5034'), belly=C('2a2018'), fin=C('5a4430'), spots=C('2a2018'))
BLUE_DRAGON = dict(body=C('c8d8e8'), cerata=C('2050c0'), tip=C('80b0ff'), edge=C('1a2a60'))
BLUE_BUTTON = dict(bell=C('2a70e0', 220), thread=(80, 160, 255, 170), arm=C('3a90f0', 200), canal=(200, 230, 255, 220), gonad=(40, 80, 200, 230), core=C('e0f0ff'))
CASSIOPEA = dict(bell=C('c0a880', 210), thread=(140, 200, 160, 150), arm=C('6a9a70', 220), canal=(220, 240, 200, 200), gonad=(90, 150, 210, 220), core=C('f0f0e0'))
KEEL_SHARK = dict(skin=C('e8ecf0'), belly=C('2a3440'))
MOON_GAZER = dict(skin=C('b8c4cc'), belly=C('e8eef2'), fin=C('98a4ac'), dome=C('e0f4ff', 120), eye=C('f8f0b0'))
EVENING_RAY = dict(skin=C('e08068'), belly=C('8a5aa0'), spot=C('f8c860'), glow=C('ffb060'))

# ---- the open eye (round 601)
LASH_MITE = dict(shell=C('e8dcd0'), leg=C('d0c0b0'), spot=C('b09080'))
TEARFISH = dict(skin=C('cce8fa', 215), belly=C('eef8ff', 225), fin=C('ffffff', 80), eye=C('4080c0'))
FLOATER = dict(body=C('e0eef4', 215), band=C('b0c8d4', 220), crest=C('eef4f8', 180), iris=C('a0b0b8'))
CATARACT = dict(bell=C('f0f0ec', 200), thread=(230, 230, 220, 150), arm=C('e0e0d8', 200), canal=(250, 250, 245, 210), gonad=(210, 210, 200, 220), core=C('ffffff'))
LID_CRAB = dict(shell=C('c08870'), leg=C('a06a58'), knobbed=False, mottle=C('d02838'))
SANDMONGER = dict(skin=C('8a8a90'), belly=C('b8b8bc'), fin=C('76767c'), spots=C('c8c0a8'))

# ---- the drowned kitchen (round 606)
POT_HERMIT = dict(shell=C('c46e3c'), leg=C('d88a5a'), knobbed=False, mottle=C('e8a070'))
SUGARFISH = dict(skin=C('f0a0b8'), belly=C('ffe0ea'), fin=C('e888a4'), spots=C('ffffff'))
LADLE_EEL = dict(body=C('e0dcd0'), band=C('c0b8a8'), crest=C('d8d0c0'), iris=C('302820'))
SCULLION = dict(skin=C('6a6c70'), belly=C('9a9ca0'), fin=C('5a5c60'))
CLEAVER = dict(body=C('8a9098', 230), gut=C('5a6068'))
STEAM_JELLY = dict(bell=C('f4f6f8', 190), thread=(240, 244, 248, 140), arm=C('e8ecf0', 180), canal=(255, 255, 255, 200), gonad=(220, 226, 232, 200), core=C('ffffff'))
STOCKPOT = dict(shell=C('2a2826'), skin=C('6a7a5a'), seam=(150, 110, 70, 255), spot=(220, 160, 80, 220))

# ---- the salt cathedral (round 610)
SALTFIN = dict(skin=C('f4eeee'), belly=C('ffffff'), fin=C('e8d8dc'), spots=C('ffd8e0'))
HALITE_CRAB = dict(shell=C('e8a8b0'), leg=C('d89aa0'), spot=C('fff0f2'))
SALT_SUNFISH = dict(skin=C('8a8690'), belly=C('b8b4bc'), spot=C('e8d8dc'))
PILLAR_EEL = dict(body=C('f4f0ec'), band=C('e0d8d4'), crest=C('ece4e0'), iris=C('302828'))
BRINE_SHARK = dict(skin=C('c8a0a0'), belly=C('f0e0e0'), scars=C('f8f0f0'))
CENSER_JELLY = dict(bell=C('e88060', 200), thread=(220, 200, 190, 160), arm=C('d87050', 190), canal=(255, 200, 120, 220), gonad=(255, 140, 80, 220), core=C('ff6030'))
ROSE_RAY = dict(skin=C('3a3a5a'), belly=C('d8d0e0'), spot=C('e04050'), glow=C('f0c050'))
SCALE['Fish_Pit_RoseRay'] = 0.42

# ---- the wishing floor (round 618)
COINFISH = dict(skin=C('e8b840'), belly=C('f8e090'), fin=C('d8a030'), spots=C('fff0b0'))
BUCKET_CRAB = dict(shell=C('8a6a44'), leg=C('c8804a'), knobbed=False, mottle=C('5a5a5a'))
ROPE_EEL = dict(body=C('8a6a44'), band=C('6a5034'), crest=C('a08058'), iris=C('201810'))
WISH_JELLY = dict(bell=C('e8f0f4', 150), thread=(230, 236, 240, 130), arm=C('e0e8ee', 150), canal=(255, 230, 150, 200), gonad=(240, 200, 80, 255), core=C('f0c040'))
PENNY_SHARK = dict(skin=C('5a9a84'), belly=C('a8d0c0'), scars=C('c88a50'))
GRUBBER = dict(shell=C('8a8a90'), leg=C('a0a0a8'), spot=C('e8c050'))
PENNY_TURTLE = dict(shell=C('b07a3a'), skin=C('6a7a5a'), seam=(240, 200, 90, 255), spot=(250, 220, 120, 230))

# ---- the upturned aquarium (round 623)
GAWPER = dict(skin=C('c8ccd4'), belly=C('eef0f4'), fin=C('a8b0bc'), eye=C('101418'))
GLASS_LICKER = dict(skin=C('7a5a3a'), belly=C('a88a64'), fin=C('5a4028'), spots=C('3a2818'))
DOCENT = dict(skin=C('5a7090'), belly=C('a8b8cc'), fin=C('4a5c78'), stripes=[C('e8ecf0')])
TANK_JELLY = dict(bell=C('e4f0f8', 130), thread=(230, 240, 248, 120), arm=C('dceaf4', 140), canal=(200, 230, 255, 180), gonad=(210, 230, 250, 180), core=C('f4fbff'))
TURNKEY = dict(shell=C('5a5e66'), leg=C('70747c'), spot=C('a8a090'))
SNORER = dict(skin=C('8a7a5a'), belly=C('c8b890'), fin=C('6a5a40'), spots=C('4a3c28'))
CURATOR = dict(skin=C('d8d4cc'), belly=C('f4f0e8'), spot=C('a8a090'), horns=C('8a8478'))
SCALE['Fish_Pit_CuratorRay'] = 0.4

# ---- the lost property office (round 630)
TAGFISH = dict(skin=C('b8945e'), belly=C('dcc49a'), fin=C('a07c48'), spots=C('3a2a18'))
SOCK_EEL = dict(body=C('d04a4a'), band=C('f0e6d0'), crest=C('3a6ab0'), iris=C('201810'))
CLERK_CRAB = dict(shell=C('7a7e86'), leg=C('9a9ea6'), knobbed=False, mottle=C('5a5e66'))
MOTH_JELLY = dict(bell=C('a8a49c', 150), thread=(170, 166, 158, 130), arm=C('b0aca4', 150), canal=(130, 124, 116, 200), gonad=(120, 114, 106, 255), core=C('8a8478'))
NIGHT_PORTER = dict(skin=C('2a2e3a'), belly=C('6a7080'), scars=C('d8c890'))
WATCH_SNAIL = dict(shell=C('c8a04a'), foot=C('b8a890'), band=C('f4ecd0'))
UNCLAIMED = dict(skin=C('6a7078'), belly=C('c4c8cc'), patch=C('d8c098'))
SCALE['Fish_Pit_UnclaimedWhale'] = 0.45

# ---- the drowned bathhouse (round 640)
SOAPFISH = dict(skin=C('8a6a4a'), belly=C('d8c8a8'), fin=C('6a5034'), spots=C('f4f0e4'))
LOOFAH_CRAB = dict(shell=C('e4d8a8'), leg=C('e8c8b8'), knobbed=False, mottle=C('b8a870'))
TOWEL_RAY = dict(skin=C('f0ece4'), belly=C('ffffff'), spot=C('d8d4cc'))
STEAM_EEL = dict(body=C('a8acb0'), band=C('8a8e94'), crest=C('dce0e4'), iris=C('302830'))
SCALD_SHARK = dict(skin=C('d87060'), belly=C('f4c0b0'))
PLUG_SNAIL = dict(shell=C('1e1e22'), foot=C('b8a090'), band=C('3a3a40'))
BATH_MATRON = dict(fur=C('8a8a8a'), belly=C('e4e0d8'), spot=C('6a6a6a'))
SCALE['Fish_Pit_BathMatron'] = 0.42

# ---- the drowned theatre (round 650)
USHERFISH = dict(skin=C('b02030'), belly=C('e8a0a0'), fin=C('801820'), spots=C('e0b040'))
CURTAIN_JELLY = dict(bell=C('9a1424', 220), thread=(220, 180, 60, 200), arm=C('7a1020', 210), canal=(200, 60, 60, 220), gonad=(230, 180, 60, 255), core=C('e8c050'))
PROMPT_CRAB = dict(shell=C('3a3238'), leg=C('5a4a50'), knobbed=False, mottle=C('6a5a60'))
GHOST_LIGHT_JELLY = dict(bell=C('e8ecf0', 140), thread=(230, 236, 240, 120), arm=C('dfe4ea', 130), canal=(240, 244, 255, 200), gonad=(255, 255, 255, 255), core=C('ffffff'))
UNDERSTUDY = dict(skin=C('7c7c84'), belly=C('dcd8d4'), scars=C('d0a0a8'))
FOOTLIGHT_SNAIL = dict(shell=C('e0a030'), foot=C('c8b8a0'), band=C('fff0a0'))
DIVA = dict(skin=C('d8d4d0'), belly=C('fbfaf6'), patch=C('f4f0e8'))
SCALE['Fish_Pit_Diva'] = 0.46

# ---- the drowned clockworks (round 660)
COGFISH = dict(skin=C('b08a3a'), belly=C('e8d090'), fin=C('8a6a2a'), spots=C('4a3a1a'))
TICK_CRAB = dict(shell=C('c09a40'), leg=C('a07a30'), knobbed=False, mottle=C('8a6a28'))
PENDULUM_RAY = dict(skin=C('9a6a3a'), belly=C('e0c8a0'), spot=C('c89050'))
CUCKOO_EEL = dict(body=C('e8d8b0'), band=C('c8a870'), crest=C('d02828'), iris=C('302010'))
RATCHET_SHARK = dict(skin=C('4a6a8a'), belly=C('d8e0e8'), scars=C('b8c8d8'))
HOURGLASS_SNAIL = dict(shell=C('dcc89a'), foot=C('b8a890'), band=C('8a6a3a'))
GRANDFATHER = dict(shell=C('4a2e1a'), skin=C('7a7a5a'), seam=(220, 180, 70, 255), spot=(240, 236, 220, 240))
SCALE['Fish_Pit_Grandfather'] = 0.44

# ---- the drowned observatory (round 670)
LENSFISH = dict(skin=C('d8e4e8', 200), belly=C('f4f8fa'), fin=C('b8c8d0', 180))
ORRERY_CRAB = dict(shell=C('2a3a6a'), leg=C('3a4a7a'), knobbed=True, mottle=C('4a5a8a'))
CHART_RAY = dict(skin=C('1e2a4a'), belly=C('c8d0e0'), spot=C('f4f8ff'))
COMET_EEL = dict(body=C('f4f6fa'), band=C('a8c8f0'), crest=C('d0e4ff'), iris=C('203050'))
ECLIPSE_SHARK = dict(skin=C('141418'), belly=C('c8c8cc'))
MOON_SNAIL = dict(shell=C('e8e8e0'), foot=C('b8b0a8'), band=C('c8c8c0'))
ASTRONOMER = dict(mantle=C('8a8a90'), arm=C('6a6a72'), eye=C('f0f0e0'), glow=C('c0d0ff'))
SCALE['Fish_Pit_Astronomer'] = 0.46

# ---- the drowned nursery (round 680)
CRADLE_FRY = dict(skin=C('c8d0d8'), belly=C('f0f4f8'), fin=C('a8b8c8', 180))
RATTLE_CRAB = dict(shell=C('f0b8c0'), leg=C('d898a0'), knobbed=False, mottle=C('f8d0d8'))
MOBILE_JELLY = dict(bell=C('f8c8d8', 200), thread=C('f0d8e8', 160), arm=C('f8e0ea', 180), canal=C('e8a8c0'), gonad=C('f8b0c8'), core=C('fff0f4'))
LULLABY_EEL = dict(body=C('c8b8e0'), band=C('9a88c0'), crest=C('e0d4f4'), iris=C('302848'))
BOGEY_SHARK = dict(skin=C('3a4a40'), belly=C('c8ccc0'))
NIGHTLIGHT_SNAIL = dict(shell=C('f0a040'), foot=C('d8b8a0'), band=C('ffd080'))
NURSEMAID = dict(fur=C('8a9090'), belly=C('d0d4d0'), spot=C('c0c8c8'))
SCALE['Fish_Pit_Nursemaid'] = 0.44

# ---- the sea's post office (round 690)
STAMPFISH = dict(skin=C('c83a32'), belly=C('f0e8d8'), fin=C('f4ece0', 220))
FRANKING_CRAB = dict(shell=C('1e2438'), leg=C('2a3248'), knobbed=False, mottle=C('3a4460'))
ENVELOPE_RAY = dict(skin=C('e4d8bc'), belly=C('f4ecdc'), spot=C('c8b898'))
SEALING_WAX_EEL = dict(body=C('a81e22'), band=C('6a1014'), crest=C('c8383a'), iris=C('201010'))
DEAD_LETTER_SHARK = dict(skin=C('5a6a7a'), belly=C('d8dce0'))
INKWELL_SNAIL = dict(shell=C('16161c'), foot=C('6a6a74'), band=C('34343e'))
POSTMASTER = dict(shell=C('4a5a3a'), skin=C('7a7058'), seam=(220, 214, 180, 255), spot=(200, 196, 160, 200))
SCALE['Fish_Pit_Postmaster'] = 0.46

# ---- the drowned fairground (round 700)
CANDYFLOSS_JELLY = dict(bell=C('f8b8d8', 210), thread=C('f8d0e4', 170), arm=C('fcd8ea', 190), canal=C('f090b8'), gonad=C('f8a8cc'), core=C('fff4f8'))
HOOPLA_CRAB = dict(shell=C('c83a2a'), leg=C('a82e22'), knobbed=True, mottle=C('f0c040'))
DODGEM_RAY = dict(skin=C('b8202a'), belly=C('f0d8d8'), spot=C('d8dce4'))
GHOST_TRAIN_EEL = dict(body=C('e8ecf0'), band=C('b8c0c8'), crest=C('f8fcff'), iris=C('20242a'), glow=C('c8e8ff'))
BARKER_SHARK = dict(skin=C('a8282a'), belly=C('f0e4cc'))
MIRROR_CARP = dict(skin=C('c8ccd4'), belly=C('eef0f4'), fin=C('dce0e8', 220), lights=C('ffffff'))
CALLIOPE_WHALE = dict(skin=C('e8dcc0'), belly=C('faf4e4'), patch=C('d8a838'))
SCALE['Fish_Pit_CalliopeWhale'] = 0.48

# ---- the drowned menagerie (round 710)
KEEPER_WRASSE = dict(skin=C('2a7ad8'), belly=C('8ac0f0'), fin=C('5aa0e8', 220), stripes=C('101418'))
PEANUT_CRAB = dict(shell=C('c8a878'), leg=C('a88a60'), knobbed=True, mottle=C('e0c898'))
SAWDUST_FLOUNDER = dict(skin=C('b89a70'), belly=C('e8dcc4'), spot=C('8a7050'))
ESCAPOLOGIST = dict(skin=C('c88a54'), light=C('f0c8a0'), glow=False)
TIGER_SHARK = dict(skin=C('6a6458'), belly=C('dcd8cc'))
BARS_EEL = dict(body=C('8a9098'), band=C('16181c'), crest=C('a8b0b8'), iris=C('101214'))
SEA_ELEPHANT = dict(fur=C('7a7a78'), belly=C('a8a8a4'), spot=C('5a5a58'))
SCALE['Fish_Pit_SeaElephant'] = 0.46

# ---- the drowned railway station (round 720)
PORTER_CRAB = dict(shell=C('6a2230'), leg=C('521a26'), knobbed=False, mottle=C('8a3a48'))
SIGNAL_RAY = dict(skin=C('3a3e44'), belly=C('c8ccd0'), spot=C('d83a32'))
WHISTLE_FISH = dict(skin=C('c8a040'), belly=C('f0dc98'), fin=C('d8b860', 220))
COAL_EEL = dict(body=C('1c1c1e'), band=C('101012'), crest=C('2a2a2c'), iris=C('ff8a2a'), glow=C('ff8a2a'))
GUARD_SHARK = dict(skin=C('1e2a48'), belly=C('d0d4dc'))
TAIL_LAMP_SNAIL = dict(shell=C('c8201e'), foot=C('6a5a54'), band=C('ff6a5a'))
NIGHT_MAIL = dict(skin=C('1a2240'), belly=C('34406a'), stars=C('ffd870'))
SCALE['Fish_Pit_NightMail'] = 0.5

# ---- the drowned lighthouse (round 730)
LENS_JELLY = dict(bell=C('c8e8f0', 150), thread=C('e0f0f8', 160), arm=C('d8ecf4', 170), canal=C('f0a0d0', 200), gonad=C('a0d8ff', 200), core=C('fff4c0', 230))
FOGHORN_COD = dict(skin=C('7a8088'), belly=C('d4d8dc'), fin=C('5a6068'), spots=C('3a4048'), lobes=True)
STAIR_EEL = dict(body=C('f0ece4'), band=C('c8302a'), crest=C('d8d0c4'), iris=C('202020'))
WRECKER_ANGLER = dict(skin=C('16161a'), belly=C('2a2a30'), fin=C('101014'), lure=C('ffd060'), jaws=True)
WICKFISH = dict(skin=C('2a2420'), light=C('ffb040'))
BEAM_RAY = dict(skin=C('22262e'), belly=C('9098a4'), glow=C('f4f8ff'))
LIGHTKEEPER = dict(skin=C('b08c3a'), belly=C('e8dcb0'), fin=C('8a6a28'), spots=C('6a5020'))
SCALE['Fish_Pit_Lightkeeper'] = 0.5

# ---- the drowned lido (round 740)
BATHING_CAP_JELLY = dict(bell=C('f0a0c0', 200), thread=C('f8d8e4', 170), arm=C('f4c0d4', 190), canal=C('ffffff', 220), gonad=C('e06090', 210), core=C('fff0f4', 230))
COSTUME_MULLET = dict(skin=C('c8ccd4'), belly=C('eef0f4'), fin=C('8a90a0'), stripes=C('1e2a5a'))
DECKCHAIR_CRAB = dict(shell=C('c8483a'), leg=C('a83a30'), knobbed=False, mottle=C('ecdcb8'))
TURNSTILE_EEL = dict(body=C('7a8088'), band=C('c8a040'), crest=C('5a6068'), iris=C('f0e0a0'))
CHLORINE_RAY = dict(skin=C('b8d0c8'), belly=C('e8f4f0'), glow=C('60f0a0'))
DRAIN_SHARK = dict(skin=C('5a7468'), belly=C('dce4e0'))
LIFEGUARD = dict(fur=C('8a3a24'), belly=C('ecd8b8'), spot=C('4a2014'))
SCALE['Fish_Pit_Lifeguard'] = 0.55

# ---- the drowned department store (round 750)
MANNEQUIN_CRAB = dict(shell=C('e8dcc8'), leg=C('d8ccb8'), spot=C('f8f0e4'))
HATBOX_SNAIL = dict(shell=C('ecdcc8'), foot=C('d8a0a0'), band=C('c88a98'))
PRICE_TAG_SQUID = dict(mantle=C('f2f0ea'), arm=C('e0dcd4'), eye=C('202020'))
LIFT_ANGLER = dict(skin=C('5a1a24'), belly=C('7a2a34'), fin=C('c8a040'), lure=C('ffd880'), jaws=True)
FUR_CUTTLE = dict(body=C('7a5434'), band=C('4a301c'), fin=C('a07850', 220))
FLOORWALKER_SHARK = dict(skin=C('2e3034'), belly=C('9a9ca0'), tips=C('8a8c92'))
GROTTO_SEAL = dict(fur=C('8a2a20'), belly=C('f4f0ea'), spot=C('f4f0ea'))
SCALE['Fish_Pit_GrottoSeal'] = 0.55

# ---- the drowned planetarium (round 760)
USHER_CRAB = dict(shell=C('1e2a5a'), leg=C('16204a'), knobbed=False, mottle=C('d8b040'))
DOME_JELLY = dict(bell=C('243a8a', 200), thread=C('f4f4ff', 190), arm=C('3a52a0', 190), canal=C('ffffff', 220), gonad=C('8aa0e0', 210), core=C('e8ecff', 230))
ORRERY_FISH = dict(skin=C('1a2448'), belly=C('2e3a68'), fin=C('3a4a80'), spots=C('e0c890'))
PROJECTOR_OCTOPUS = dict(skin=C('24203a'), light=C('fff4c8'))
METEOR_EEL = dict(body=C('20222e'), band=C('e8ecf4'), crest=C('2e3040'), iris=C('fff0c0'))
BLACKOUT_SHARK = dict(skin=C('0c0c10'), belly=C('1a1a22'), tips=C('e8ecff'))
CRATER_WHALE = dict(skin=C('d8d8d4'), belly=C('ecece8'), mottle=C('9a9a96'))
SCALE['Fish_Pit_CraterWhale'] = 0.6

# ---- the drowned ballroom (round 770)
WALTZ_CRAB = dict(shell=C('9a1a2a'), leg=C('7a1420'), knobbed=False, mottle=C('e0b850'))
CHANDELIER_JELLY = dict(bell=C('e8f0f8', 150), thread=C('fffef0', 230), arm=C('d8e4f0', 160), canal=C('ffffff', 220), gonad=C('f8f0c8', 200), core=C('ffffff', 240))
SEQUIN_FISH = dict(skin=C('a8b0bc'), belly=C('e8ecf0'), fin=C('c8ccd8'), spots=C('fff8d8'))
TANGO_SQUID = dict(mantle=C('8a1020'), arm=C('3a0a12'), eye=C('f0e0a0'))
MASK_CUTTLE = dict(body=C('c8a040'), band=C('1e1a24'), fin=C('e8d090', 220))
CUT_IN_SHARK = dict(skin=C('121216'), belly=C('f4f4f0'), tips=C('f4f4f0'))
WALLFLOWER_WHALE = dict(skin=C('c8b4d8'), belly=C('ece4f4'), mottle=C('a890c0'))
SCALE['Fish_Pit_WallflowerWhale'] = 0.6

# ---- the drowned launderette (round 780)
ODD_SOCK_CRAB = dict(shell=C('c84a6a'), leg=C('3a6ab0'), knobbed=False, mottle=C('f0d040'))
SUDS_JELLY = dict(bell=C('d8ecf8', 190), thread=C('ffffff', 220), arm=C('b8d8f0', 190), canal=C('ffffff', 230), gonad=C('a0c8f0', 210), core=C('ffffff', 240))
LINT_FISH = dict(skin=C('8a8a90'), belly=C('b4b4ba'), fin=C('9a9aa2'), spots=C('d4d4da'))
SPIN_SQUID = dict(mantle=C('e4e8f0'), arm=C('5a88c8'), eye=C('203050'))
IRONING_RAY = dict(skin=C('7a7e88'), belly=C('f0f0f4'), glow=C('ff9a50'))
TUMBLE_SHARK = dict(skin=C('e8e8ec'), belly=C('ffffff'), tips=C('9a9aa4'))
DRYER_SEAL = dict(fur=C('f0e4cc'), belly=C('fff8ec'), spot=C('e0cca8'))
SCALE['Fish_Pit_DryerSeal'] = 0.6

# ---- the drowned school (round 790)
CHALK_CRAB = dict(shell=C('d4d4cc'), leg=C('b4b4ac'), knobbed=False, mottle=C('ffffff'))
PENCIL_FISH = dict(skin=C('e8c030'), belly=C('f4dc80'), fin=C('c8a020'), stripes=C('3a3020'))
HOPSCOTCH_SNAIL = dict(shell=C('d8d0b8'), foot=C('a8a090'), band=C('5a5048'))
TRUANT_SQUID = dict(mantle=C('2a5a3a'), arm=C('1e4028'), eye=C('f0e0a0'))
PREFECT_CUTTLE = dict(body=C('1e2a5a'), band=C('d8b040'), fin=C('3a4a80', 220))
HEADMASTER_SHARK = dict(skin=C('141418'), belly=C('6a6a74'), tips=C('2a2a30'))
LOLLIPOP_WHALE = dict(skin=C('f4f2ea'), belly=C('ffffff'), mottle=C('f0c020'))
SCALE['Fish_Pit_LollipopWhale'] = 0.6

# ---- the drowned greenhouse (round 800)
POTTING_CRAB = dict(shell=C('c06a40'), leg=C('9a5634'), knobbed=False, mottle=C('6a4a30'))
GREENFLY_JELLY = dict(bell=C('b8e890', 170), thread=C('98c870', 150), arm=C('a8d880', 160), canal=C('78b058'), gonad=C('90c868'), core=C('e0ffc0'))
LADYBIRD_SNAIL = dict(shell=C('d02a20'), foot=C('3a3028'), band=C('141010'))
HAWKMOTH_SQUID = dict(mantle=C('8a7258'), arm=C('6a5640'), eye=C('f0d080'))
NIGHTSHADE_CUTTLE = dict(body=C('2a1838'), band=C('b8a0d8'), fin=C('4a3060', 220))
THORN_SHARK = dict(skin=C('2a4a2a'), belly=C('8aa880'), tips=C('d8d8b0'))
ORCHID_WHALE = dict(skin=C('f0d0e4'), belly=C('fff0f8'), mottle=C('b070b0'))
SCALE['Fish_Pit_OrchidWhale'] = 0.6

# ---- the drowned cinema (round 810)
POPCORN_CRAB = dict(shell=C('f4e8b8'), leg=C('d8c890'), knobbed=False, mottle=C('fffff0'))
ICES_JELLY = dict(bell=C('f8c8d8', 190), thread=C('c8f0d8', 150), arm=C('f8f0d8', 170), canal=C('f0a0b8'), gonad=C('a8e0c0'), core=C('fff8f0'))
REEL_SNAIL = dict(shell=C('2a2a2e'), foot=C('8a8a90'), band=C('a8a8b0'))
NEWSREEL_SQUID = dict(mantle=C('8a8a8a'), arm=C('4a4a4a'), eye=C('f0f0f0'))
USHERETTE_CUTTLE = dict(body=C('8a1a24'), band=C('d8b040'), fin=C('a8303a', 220))
LATE_SHOW_SHARK = dict(skin=C('9a9ca4'), belly=C('dcdee4'), tips=C('6a6c74'))
SILVER_SCREEN_WHALE = dict(skin=C('e4e6ea'), belly=C('fafafc'), mottle=C('8a8c92'))
SCALE['Fish_Pit_SilverScreenWhale'] = 0.6

# ---- the drowned toyshop (round 820)
TIN_SOLDIER_CRAB = dict(shell=C('c8282c'), leg=C('2a4a9a'), knobbed=False, mottle=C('e8c050'))
MARBLE_JELLY = dict(bell=C('d8eef8', 150), thread=C('a8d8f0', 120), arm=C('c8e8f8', 140), canal=C('e04040'), gonad=C('3070e0'), core=C('f8f040'))
SPINNING_TOP_SNAIL = dict(shell=C('e8402c'), foot=C('e8c8a0'), band=C('f8d830'))
JACK_SQUID = dict(mantle=C('d82a2a'), arm=C('f0c020'), eye=C('ffffff'))
PUPPET_CUTTLE = dict(body=C('f0a8a0'), band=C('2a4ab0'), fin=C('f8d0c8', 220))
NUTCRACKER_SHARK = dict(skin=C('b8202a'), belly=C('f4f0e8'), tips=C('1a1a1e'))
TEDDY_SEAL = dict(fur=C('9a6a3a'), belly=C('c8986a'), spot=C('7a5028'))
SCALE['Fish_Pit_TeddySeal'] = 0.6

# ---- the drowned bakery (round 830)
CRUSTY_CRAB = dict(shell=C('c88a3a'), leg=C('a86a2a'), knobbed=False, mottle=C('f0e0c0'))
DOUGH_JELLY = dict(bell=C('f4e6cc', 200), thread=C('e8d6b4', 150), arm=C('f8eedc', 170), canal=C('d8c098'), gonad=C('e0c8a0'), core=C('fff8ea'))
BUN_SNAIL = dict(shell=C('9a5a28'), foot=C('e8c8a0'), band=C('d89a50'))
YEAST_SQUID = dict(mantle=C('e0caa0'), arm=C('c8b088'), eye=C('3a2a1a'))
FLOUR_CUTTLE = dict(body=C('f4f2ee'), band=C('d8d4cc'), fin=C('ffffff', 220))
ROLLING_PIN_SHARK = dict(skin=C('d8b478'), belly=C('f0dcb0'), tips=C('a8844a'))
WEDDING_CAKE_WHALE = dict(skin=C('f8f6f2'), belly=C('ffffff'), mottle=C('f4b8c8'))
SCALE['Fish_Pit_WeddingCakeWhale'] = 0.6

# ---- the drowned photographer's studio (round 840)
TRIPOD_CRAB = dict(shell=C('6a6e72'), leg=C('3a3e42'), knobbed=False, mottle=C('9aa0a6'))
FLASHBULB_JELLY = dict(bell=C('eef6ff', 170), thread=C('d8e8f8', 140), arm=C('f4faff', 160), canal=C('c8d8e8'), gonad=C('ffffff'), core=C('ffffff'))
SEPIA_SNAIL = dict(shell=C('8a6a4a'), foot=C('d8c4a4'), band=C('b89a74'))
NEGATIVE_SQUID = dict(mantle=C('1a1a1e'), arm=C('2a2a30'), eye=C('f4f4f4'))
DARKROOM_CUTTLE = dict(body=C('a01818'), band=C('d03030'), fin=C('ff5050', 200))
SHUTTER_SHARK = dict(skin=C('1e2024'), belly=C('3a3e44'), tips=C('0c0c0e'))
SEPIA_WHALE = dict(skin=C('9a7a56'), belly=C('e8d8bc'), mottle=C('c8aa84'))
SCALE['Fish_Pit_SepiaWhale'] = 0.6

# ---- the drowned grand hotel (round 850)
BELLHOP_CRAB = dict(shell=C('c82828'), leg=C('8a1a1a'), knobbed=False, mottle=C('e8c050'))
ROOM_SERVICE_JELLY = dict(bell=C('d8dce4', 200), thread=C('c0c6d0', 150), arm=C('e8ecf2', 170), canal=C('a8b0bc'), gonad=C('c8ccd4'), core=C('ffffff'))
DOORMAN_SNAIL = dict(shell=C('1e4a32'), foot=C('d8c8a8'), band=C('d8b048'))
SLEEPWALKER_SQUID = dict(mantle=C('b8bcc4'), arm=C('a0a4ac'), eye=C('6a6e76'))
CHAMBERMAID_CUTTLE = dict(body=C('1a1a1e'), band=C('f4f4f4'), fin=C('ffffff', 220))
DO_NOT_DISTURB_SHARK = dict(skin=C('6a7078'), belly=C('c8ccd2'), tips=C('b82020'))
HONEYMOON_WHALE = dict(skin=C('f0c0c8'), belly=C('fff0f2'), mottle=C('e8a0b0'))
SCALE['Fish_Pit_HoneymoonWhale'] = 0.6

# ---- the drowned roller rink (round 860)
ROLLER_CRAB = dict(shell=C('c41e3a'), leg=C('7a1020'), knobbed=False, mottle=C('f4f4f4'))
DISCO_BALL_JELLY = dict(bell=C('d0d4dc', 210), thread=C('b8c0cc', 150), arm=C('eef2f8', 170), canal=C('9aa4b4'), gonad=C('f8f8ff'), core=C('ffffff'))
ORGANIST_SNAIL = dict(shell=C('a8743c'), foot=C('e8dcc0'), band=C('f0e4c8'))
COUPLES_SKATE_SQUID = dict(mantle=C('c8b0dc'), arm=C('b098c8'), eye=C('5a4a6a'))
SKATE_KEY_CUTTLE = dict(body=C('5a6068'), band=C('c8ccd4'), fin=C('e0e4ea', 220))
SPEED_SKATE_SHARK = dict(skin=C('1e1e24'), belly=C('3a3a44'), tips=C('f0c828'))
MIRRORBALL_WHALE = dict(skin=C('b8c0cc'), belly=C('eef2f8'), mottle=C('ffffff'))
SCALE['Fish_Pit_MirrorballWhale'] = 0.6

# ---- the drowned ice-cream parlour (round 870)
SUNDAE_CRAB = dict(shell=C('f0d8d0'), leg=C('c89890'), knobbed=True, mottle=C('d8203a'))
WAFER_JELLY = dict(bell=C('e8c880', 210), thread=C('d8b870', 150), arm=C('f4e0b0', 170), canal=C('c8a050'), gonad=C('f8e8c0'), core=C('fff4d8'))
SPRINKLE_SNAIL = dict(shell=C('f4f0ea'), foot=C('e0c8b8'), band=C('e84a8a'))
BRAIN_FREEZE_SQUID = dict(mantle=C('b8e0f4'), arm=C('9ccce8'), eye=C('3a6a8a'))
SCOOP_CUTTLE = dict(body=C('9aa0aa'), band=C('d8dce4'), fin=C('e8ecf0', 220))
KNICKERBOCKER_SHARK = dict(skin=C('e88a9a'), belly=C('f4ecdc'), tips=C('5a3424'))
NEAPOLITAN_WHALE = dict(skin=C('e8a0b0'), belly=C('f8f0e0'), mottle=C('7a4a30'))
SCALE['Fish_Pit_NeapolitanWhale'] = 0.6

# ---- the drowned barber's shop (round 880)
LATHER_CRAB = dict(shell=C('f4f4f0'), leg=C('c8c8c0'), knobbed=True, mottle=C('ffffff'))
POLE_JELLY = dict(bell=C('d83030', 210), thread=C('ffffff', 170), arm=C('f4f0f0', 170), canal=C('a01818'), gonad=C('ffffff'), core=C('fff0f0'))
WAX_SNAIL = dict(shell=C('c08a3a'), foot=C('d8c0a0'), band=C('3a2414'))
STROP_SQUID = dict(mantle=C('7a4a2a'), arm=C('6a3e22'), eye=C('e8d8b0'))
QUIFF_CUTTLE = dict(body=C('24242a'), band=C('6a6a80'), fin=C('9090a8', 220))
CUT_THROAT_SHARK = dict(skin=C('9aa0aa'), belly=C('f0f0f0'), tips=C('8a1a1a'))
HOT_TOWEL_WHALE = dict(skin=C('f0ece4'), belly=C('ffffff'), mottle=C('dcd4c4'))
SCALE['Fish_Pit_HotTowelWhale'] = 0.6

# ---- the drowned chemist's shop (round 890)
PILL_CRAB = dict(shell=C('f4f4f0'), leg=C('c8c8c0'), knobbed=True, mottle=C('e84a4a'))
CARBOY_JELLY = dict(bell=C('40c070', 200), thread=C('80e0a0', 150), arm=C('a0f0c0', 170), canal=C('208a4a'), gonad=C('c0ffd8'), core=C('e8fff0'))
COUGH_DROP_SNAIL = dict(shell=C('a83a2a'), foot=C('e0c8b0'), band=C('f0b040'))
LEECH_SQUID = dict(mantle=C('3a4a2a'), arm=C('2a3a1a'), eye=C('e8d080'))
PESTLE_CUTTLE = dict(body=C('e8e4dc'), band=C('9a9488'), fin=C('f4f0e8', 220))
POISON_SHARK = dict(skin=C('2a6a3a'), belly=C('d8f0c8'), tips=C('8a20a0'))
APOTHECARY_WHALE = dict(skin=C('30508a'), belly=C('e8eef4'), mottle=C('d8dce4'))
SCALE['Fish_Pit_ApothecaryWhale'] = 0.6

# ---- the drowned tailor's shop (round 900)
PIN_CRAB = dict(shell=C('c8343a'), leg=C('a82a30'), knobbed=True, mottle=C('e8eaf0'))
TAPE_JELLY = dict(bell=C('e8c840', 200), thread=C('f4e8a0', 170), arm=C('f8f0c0', 180), canal=C('8a6a10'), gonad=C('fff4c0'), core=C('fffae0'))
THIMBLE_SNAIL = dict(shell=C('b4b8c0'), foot=C('e4d4c4'), band=C('82868e'))
SHEARS_SQUID = dict(mantle=C('6a7078'), arm=C('4a5058'), eye=C('e0b840'))
CHALK_CUTTLE = dict(body=C('eef2f6'), band=C('6a8ac0'), fin=C('f8fafc', 220))
NEEDLE_SHARK = dict(skin=C('a0a6ae'), belly=C('f0f2f4'), tips=C('c02028'), snout=True)
BOLT_WHALE = dict(skin=C('6a5a48'), belly=C('d8ccb8'), mottle=C('8a7a62'))
SCALE['Fish_Pit_BoltWhale'] = 0.6

# ---- the drowned bandstand (round 910)
CORNET_CRAB = dict(shell=C('d4a83c'), leg=C('a07a28'), knobbed=False, mottle=None)
SHEET_MUSIC_JELLY = dict(bell=C('f4f0e4', 200), thread=C('3a3a3a', 150), arm=C('f8f6ee', 180), canal=C('2a2a2a'), gonad=C('4a4a4a'), core=C('ffffff'))
BENCH_SNAIL = dict(shell=C('2e5a34'), foot=C('d8c8b0'), band=C('a07040'))
BATON_SQUID = dict(mantle=C('1e1e22'), arm=C('f4f4f0'), eye=C('e8c040'))
CYMBAL_CUTTLE = dict(body=C('e0b84a'), band=C('b08a2a'), fin=C('f4dc8a', 220))
TUBA_SHARK = dict(skin=C('b8902e'), belly=C('f0e0b0'), tips=C('6a4a14'), whorl=True)
EUPHONIUM_WHALE = dict(skin=C('a8b0b8'), belly=C('eef0f2'), mottle=C('d0d6dc'))
SCALE['Fish_Pit_EuphoniumWhale'] = 0.6

# ---- the drowned telephone exchange (round 920)
JACK_CRAB = dict(shell=C('c8a040'), leg=C('3a3a3a'), knobbed=False, mottle=None)
CORD_JELLY = dict(bell=C('8a2a2a', 200), thread=C('b04a3a', 170), arm=C('c86a5a', 180), canal=C('5a1a1a'), gonad=C('e8c080'), core=C('f8e0c0'))
BAKELITE_SNAIL = dict(shell=C('1a1a1c'), foot=C('d8c8b0'), band=C('4a3a2a'))
DIAL_SQUID = dict(mantle=C('efe6d0'), arm=C('c8bca0'), eye=C('202020'))
LAMP_CUTTLE = dict(body=C('2a2e2a'), band=C('f0c040'), fin=C('3a3e3a', 220))
PARTY_LINE_SHARK = dict(skin=C('b86a40'), belly=C('f0e0d0'), tips=C('2a2a2a'))
TRUNK_CALL_WHALE = dict(skin=C('2a2a30'), belly=C('e8e4dc'), mottle=C('c8a040'))
SCALE['Fish_Pit_TrunkCallWhale'] = 0.6

# ---- the drowned printing works (round 930)
TYPE_CRAB = dict(shell=C('7a7c84'), leg=C('3a3a40'), knobbed=False, mottle=None)
INK_JELLY = dict(bell=C('1a1a22', 210), thread=C('101018', 180), arm=C('2a2a36', 190), canal=C('000000'), gonad=C('5a5a70'), core=C('8a8aa0'))
GALLEY_SNAIL = dict(shell=C('8a8c90'), foot=C('d8ccb8'), band=C('4a4c50'))
PRESS_SQUID = dict(mantle=C('5a5c62'), arm=C('46484e'), eye=C('d8c060'))
PROOF_CUTTLE = dict(body=C('e8e2d4'), band=C('1a1a1a'), fin=C('d8d0c0', 220))
GUILLOTINE_SHARK = dict(skin=C('7c8490'), belly=C('eceae4'), tips=C('3a3e46'))
BROADSHEET_WHALE = dict(skin=C('e4ded0'), belly=C('f6f2ea'), mottle=C('8a8a8a'))
SCALE['Fish_Pit_BroadsheetWhale'] = 0.6

# ---- the drowned waxworks (round 940)
WICK_CRAB = dict(shell=C('efe4c8'), leg=C('c8b898'), knobbed=False, mottle=None)
DRIP_JELLY = dict(bell=C('f4ead4', 200), thread=C('e8dcc0', 170), arm=C('f0e4cc', 180), canal=C('d8c8a8'), gonad=C('f8c880'), core=C('fff4e0'))
SEAL_SNAIL = dict(shell=C('a01e1e'), foot=C('d8c8b0'), band=C('701010'))
MOULD_SQUID = dict(mantle=C('eeeae2'), arm=C('d8d4ca'), eye=C('3a3a3a'))
LIKENESS_CUTTLE = dict(body=C('e8c0a8'), band=C('c89880'), fin=C('f0d0bc', 220))
CURTAIN_SHARK = dict(skin=C('6a1020'), belly=C('e8d0b0'), tips=C('c8a040'))
EFFIGY_WHALE = dict(skin=C('ece2cc'), belly=C('faf4e8'), mottle=C('d8a090'))
SCALE['Fish_Pit_EffigyWhale'] = 0.6

# ---- the drowned fire station (round 950)
HYDRANT_CRAB = dict(shell=C('c8302a'), leg=C('8a2020'), knobbed=False, mottle=None)
HELMET_JELLY = dict(bell=C('c8a040', 210), thread=C('b08a30', 170), arm=C('d8b860', 180), canal=C('8a6a20'), gonad=C('f0d080'), core=C('fff0c0'))
BUCKET_SNAIL = dict(shell=C('9aa0a8'), foot=C('d8c8b0'), band=C('70767e'))
HOSE_SQUID = dict(mantle=C('c8b080'), arm=C('b09868'), eye=C('2a2a2a'))
EMBER_CUTTLE = dict(body=C('2a1a14'), band=C('f07030'), fin=C('3a2418', 220))
ALARM_SHARK = dict(skin=C('b82a20'), belly=C('f0e4d0'), tips=C('c8a040'))
ENGINE_WHALE = dict(skin=C('a82020'), belly=C('f0e0d0'), mottle=C('d8a840'))
SCALE['Fish_Pit_EngineWhale'] = 0.6

# ---- the drowned pawnshop (round 960)
TICKET_CRAB = dict(shell=C('d8c49a'), leg=C('a89068'), knobbed=False, mottle=None)
LEDGER_SNAIL = dict(shell=C('2a5a3a'), foot=C('d8c8b0'), band=C('c8c0a0'))
THREEBALL_JELLY = dict(bell=C('d8b040', 210), thread=C('b08a30', 170), arm=C('e0c060', 180), canal=C('8a6a20'), gonad=C('f8e090'), core=C('fff4c8'))
GRILLE_EEL = dict(body=C('b8964a'), band=C('3a2e1a'), crest=C('8a6e30'), iris=C('202020'))
TALLOW_CUTTLE = dict(body=C('e8dca0'), band=C('ffb040'), fin=C('d8c88a', 220))
BROKER_SHARK = dict(skin=C('6a6e74'), belly=C('e8e4dc'), tips=C('d0a840'))
PLEDGE_WHALE = dict(skin=C('2a4a34'), belly=C('e8e0d0'), mottle=C('d8b040'))
SCALE['Fish_Pit_PledgeWhale'] = 0.6

# ---- the drowned bowling alley (round 970)
TENPIN_CRAB = dict(shell=C('f0ece4'), leg=C('c83028'), knobbed=False, mottle=None)
BALL_SNAIL = dict(shell=C('1e1e24'), foot=C('d8c8b0'), band=C('4a4a58'))
SHOE_JELLY = dict(bell=C('c83a30', 200), thread=C('f0e4cc', 170), arm=C('f0e4cc', 180), canal=C('8a2020'), gonad=C('f8e0c0'), core=C('fff4e0'))
GUTTER_EEL = dict(body=C('2a2a30'), band=C('c8c4bc'), crest=C('3a3a44'), iris=C('e0d8a0'))
SCORE_CUTTLE = dict(body=C('4a5058'), band=C('f0f0ec'), fin=C('3a4048', 220))
STRIKE_SHARK = dict(skin=C('1e1e22'), belly=C('c83028'), tips=C('e0e0e0'))
PERFECTGAME_WHALE = dict(skin=C('d8b888'), belly=C('f4ecdc'), mottle=C('c83028'))
SCALE['Fish_Pit_PerfectGameWhale'] = 0.6

# ---- the drowned cottage hospital (round 980)
BEDPAN_CRAB = dict(shell=C('eceef0'), leg=C('3a5a9a'), knobbed=False, mottle=None)
THERMOMETER_SNAIL = dict(shell=C('d8e4e8'), foot=C('c8b8a8'), band=C('c82828'))
BANDAGE_JELLY = dict(bell=C('f0e8d4', 200), thread=C('f4eee0', 170), arm=C('f4eee0', 190), canal=C('c8b898'), gonad=C('fff8ec'), core=C('fffaf0'))
DRIP_EEL = dict(body=C('a8c8d0'), band=C('f4faff'), crest=C('88a8b4'), iris=C('e0f0ff'))
STARCH_CUTTLE = dict(body=C('f4f4f0'), band=C('d4d8dc'), fin=C('e8ecf0', 220))
NIGHTSISTER_SHARK = dict(skin=C('24305a'), belly=C('f0f0f0'), tips=C('c82828'))
LINEN_WHALE = dict(skin=C('f2f0ea'), belly=C('ffffff'), mottle=C('d8d4cc'))
SCALE['Fish_Pit_LinenWhale'] = 0.6

# ---- the drowned weather station (round 990)
BAROMETER_CRAB = dict(shell=C('f0eadc'), leg=C('b48a3a'), knobbed=False, mottle=None)
RAINGAUGE_SNAIL = dict(shell=C('d4e8ee'), foot=C('c8b8a8'), band=C('5a8aa8'))
WINDSOCK_JELLY = dict(bell=C('f07a28', 200), thread=C('f4f0e8', 170), arm=C('f07a28', 180), canal=C('c85a18'), gonad=C('fff0e0'), core=C('fff8f0'))
ISOBAR_EEL = dict(body=C('6a7078'), band=C('e4e8ec'), crest=C('545a62'), iris=C('e0e4c0'))
CLOUD_CUTTLE = dict(body=C('e8ecf0'), band=C('a8b0b8'), fin=C('d0d6dc', 220))
SQUALL_SHARK = dict(skin=C('3a4250'), belly=C('eef0f2'), tips=C('8a96a6'))
RAINBOW_WHALE = dict(skin=C('e4e0e8'), belly=C('f8f6f8'), mottle=C('e8a0a0'))
SCALE['Fish_Pit_RainbowWhale'] = 0.6

# ---- the drowned town hall (round 1000)
STAMP_CRAB = dict(shell=C('7a2a2a'), leg=C('3a2020'), knobbed=False, mottle=None)
BALLOT_SNAIL = dict(shell=C('6a4a2a'), foot=C('c8b8a0'), band=C('f0e8d0'))
BUNTING_JELLY = dict(bell=C('3a6ac8', 200), thread=C('e83a3a', 170), arm=C('f0f0f0', 190), canal=C('2a4a98'), gonad=C('f8e0a0'), core=C('fff8e8'))
RIBBON_EEL = dict(body=C('b82a2a'), band=C('f0e8d0'), crest=C('8a1a1a'), iris=C('f0e0a0'))
MINUTE_CUTTLE = dict(body=C('ece4d0'), band=C('3a3a48'), fin=C('d8d0bc', 220))
MAYOR_SHARK = dict(skin=C('2a1a3a'), belly=C('d8b860'), tips=C('d8b860'))
CHAINOFOFFICE_WHALE = dict(skin=C('2a2a3a'), belly=C('4a4a5a'), mottle=C('d8b040'))
SCALE['Fish_Pit_ChainOfOfficeWhale'] = 0.6

# ---- the drowned motor garage (round 1010)
SPANNER_CRAB = dict(shell=C('7a8490'), leg=C('4a525a'), knobbed=False, mottle=C('a8b0b8'))
SUMP_SNAIL = dict(shell=C('1c1c22'), foot=C('4a4a52'), band=C('6a4a9a'))
INNERTUBE_JELLY = dict(bell=C('3a3a3e', 210), thread=C('8a8a8e', 160), arm=C('5a5a5e', 180), canal=C('1e1e22'), gonad=C('c8a040'), core=C('e8e8e8'))
DIPSTICK_EEL = dict(body=C('c8ccd0'), band=C('3a3020'), crest=C('8a8a90'), iris=C('f0d060'))
GOGGLE_CUTTLE = dict(body=C('8a5a3a'), band=C('c8a050'), fin=C('b88a5a', 220))
TOWTRUCK_SHARK = dict(skin=C('d8a42a'), belly=C('2a2a2a'), tips=C('2a2a2a'))
CHARABANC_WHALE = dict(skin=C('2a5a3a'), belly=C('e8dcc0'), mottle=C('e8dcc0'))
SCALE['Fish_Pit_CharabancWhale'] = 0.6

# ---- the drowned boatyard (round 1020)
CAULKING_CRAB = dict(shell=C('3a2a1a'), leg=C('2a1e14'), knobbed=False, mottle=C('d8c8a0'))
TAR_SNAIL = dict(shell=C('2a1e14'), foot=C('8a6a4a'), band=C('d8a040'))
SAIL_JELLY = dict(bell=C('f0e8d8', 200), thread=C('a08060', 170), arm=C('e8dcc8', 190), canal=C('c8b8a0'), gonad=C('c83a2a'), core=C('fff8ec'))
KEEL_EEL = dict(body=C('7a5a34'), band=C('b08a5a'), crest=C('4a3420'), iris=C('f0d060'))
PLUMBLINE_CUTTLE = dict(body=C('8a8e94'), band=C('2a2a30'), fin=C('b8bcc4', 220))
ADZE_SHARK = dict(skin=C('4a5a6a'), belly=C('d8d0c0'), tips=C('c8d0d8'))
FIGUREHEAD_WHALE = dict(skin=C('1a3a6a'), belly=C('e8dcc0'), mottle=C('d8b040'))
SCALE['Fish_Pit_FigureheadWhale'] = 0.6

# ---- the drowned watermill (round 1030)
MILLSTONE_CRAB = dict(shell=C('8a8a84'), leg=C('5a5a56'), knobbed=False, mottle=C('c8c4b8'))
SACK_SNAIL = dict(shell=C('9a7a4e'), foot=C('8a6a4a'), band=C('5a4428'))
CHAFF_JELLY = dict(bell=C('f0dca0', 190), thread=C('c8a860', 170), arm=C('f4e4b4', 180), canal=C('d8c088'), gonad=C('e0a830'), core=C('fff4d8'))
MILLRACE_EEL = dict(body=C('2a5a4e'), band=C('6a9a8a'), crest=C('1a3a32'), iris=C('e0e8a0'))
HOPPER_CUTTLE = dict(body=C('8a6440'), band=C('4a3420'), fin=C('b89068', 220))
SLUICE_SHARK = dict(skin=C('4a5e52'), belly=C('d8d4c4'), tips=C('a8502c'))
WATERWHEEL_WHALE = dict(skin=C('3a2a1c'), belly=C('c8b89a'), mottle=C('6a8a4a'))
SCALE['Fish_Pit_WaterwheelWhale'] = 0.6

# ---- the drowned pottery (round 1040)
CLAY_CRAB = dict(shell=C('9a5a3a'), leg=C('6a3a24'), knobbed=False, mottle=C('c89a7a'))
GLAZE_SNAIL = dict(shell=C('2a6a6a'), foot=C('8a7a6a'), band=C('7ab8a8'))
SLIP_JELLY = dict(bell=C('ece0c8', 200), thread=C('c8b090', 170), arm=C('f0e8d4', 190), canal=C('d8c4a0'), gonad=C('c8883a'), core=C('fff6e4'))
THROWING_EEL = dict(body=C('7a6a5a'), band=C('b0a08a'), crest=C('4a3e32'), iris=C('e8c860'))
SAGGER_CUTTLE = dict(body=C('c8a878'), band=C('7a5a3a'), fin=C('e0c8a0', 220))
KILN_SHARK = dict(skin=C('2e2a28'), belly=C('d0c8bc'), tips=C('e8702a'))
BOTTLEKILN_WHALE = dict(skin=C('8a3a24'), belly=C('d8c0a0'), mottle=C('1e1a18'))
SCALE['Fish_Pit_BottleKilnWhale'] = 0.6

# ---- the drowned smithy (round 1050)
ANVIL_CRAB = dict(shell=C('3a3c40'), leg=C('26282c'), knobbed=False, mottle=C('8a8e94'))
BELLOWS_JELLY = dict(bell=C('8a5a3a', 200), thread=C('6a4428', 170), arm=C('a87850', 190), canal=C('7a4e30'), gonad=C('f07a2a'), core=C('ffd08a'))
HORSESHOE_SNAIL = dict(shell=C('8a4a2a'), foot=C('7a6a5a'), band=C('4a2a18'))
TONGS_EEL = dict(body=C('2a2a2e'), band=C('8a8e96'), crest=C('16161a'), iris=C('f08030'))
QUENCH_CUTTLE = dict(body=C('4a6a8a'), band=C('2a3e54'), fin=C('8aa8c4', 220))
FARRIER_SHARK = dict(skin=C('5a5e64'), belly=C('d8d4cc'), tips=C('f07a2a'))
SHIRE_WHALE = dict(skin=C('5a3420'), belly=C('e0d4c0'), mottle=C('f0e8d8'))
SCALE['Fish_Pit_ShireWhale'] = 0.6

# ---- the drowned brewery (round 1060)
CASK_CRAB = dict(shell=C('8a5e34'), leg=C('5a3a1e'), knobbed=False, mottle=C('2e2620'))
FROTH_JELLY = dict(bell=C('f4ecd8', 200), thread=C('e0d4b4', 170), arm=C('fff8e8', 190), canal=C('c89a4a'), gonad=C('d08a2a'), core=C('f0b04a'))
MALT_SNAIL = dict(shell=C('7a4a22'), foot=C('b89a6a'), band=C('d4b07a'))
BUNG_EEL = dict(body=C('c4a47a'), band=C('9a7a50'), crest=C('7a5a34'), iris=C('2a1a10'))
COPPER_CUTTLE = dict(body=C('b8643a'), band=C('4a7a5a'), fin=C('e8a070', 220))
DRAYMAN_SHARK = dict(skin=C('4a3424'), belly=C('d8ccb4'), tips=C('8a6a44'))
VAT_WHALE = dict(skin=C('3a2618'), belly=C('c8b498'), mottle=C('9a9488'))
SCALE['Fish_Pit_VatWhale'] = 0.6

# ---- the drowned dairy (round 1070)
CHURN_CRAB = dict(shell=C('d8c8a4'), leg=C('a8946a'), knobbed=False, mottle=C('8a7450'))
CREAM_JELLY = dict(bell=C('f6f0dc', 200), thread=C('e8dcb8', 170), arm=C('fffaea', 190), canal=C('e8c858'), gonad=C('f0c838'), core=C('fff0a0'))
CURD_SNAIL = dict(shell=C('f2ecda'), foot=C('d8ccb0'), band=C('e8d88a'))
WHEY_EEL = dict(body=C('d8e0c8'), band=C('eef2e2'), crest=C('a8b498'), iris=C('3a4a3a'))
BUTTER_CUTTLE = dict(body=C('f0d468'), band=C('f8eab0'), fin=C('fff4c8', 220))
MILKMAID_SHARK = dict(skin=C('9aa0a6'), belly=C('f4f4f0'), tips=C('4a78c0'))
HERD_WHALE = dict(skin=C('f0ece4'), belly=C('f8f6f0'), mottle=C('1a1a1c'))
SCALE['Fish_Pit_HerdWhale'] = 0.6

# ---- the drowned ropewalk (round 1080)
HEMP_CRAB = dict(shell=C('c8b070'), leg=C('9a8450'), knobbed=False, mottle=C('7a6438'))
TWINE_JELLY = dict(bell=C('e0d0b0', 200), thread=C('8a6a40', 200), arm=C('a07a48', 200), canal=C('c8a878'), gonad=C('b08a58'), core=C('f0e0c0'))
OAKUM_SNAIL = dict(shell=C('3a2c20'), foot=C('6a5a48'), band=C('c8b48a'))
HAWSER_EEL = dict(body=C('7a6e5e'), band=C('a89a84'), crest=C('5a5044'), iris=C('2a2a22'))
KNOT_CUTTLE = dict(body=C('d8b878'), band=C('a8864a'), fin=C('f0dca8', 220))
ROPEMAKER_SHARK = dict(skin=C('7a6c5c'), belly=C('d8ccb8'), tips=C('3a3028'))
BELL_WHALE = dict(skin=C('8a6a30'), belly=C('d8c088'), mottle=C('5a8a6a'))
SCALE['Fish_Pit_BellWhale'] = 0.6

# ---- the drowned apiary (round 1090)
COMB_CRAB = dict(shell=C('d8a030'), leg=C('a87420'), knobbed=False, mottle=C('8a5a14'))
SMOKE_JELLY = dict(bell=C('c8c8c4', 190), thread=C('a8a8a4', 160), arm=C('e0e0dc', 170), canal=C('d89850'), gonad=C('e8a050'), core=C('ffd080'))
PROPOLIS_SNAIL = dict(shell=C('6a2a18'), foot=C('8a6a50'), band=C('f0d070'))
DRONE_EEL = dict(body=C('2a2418'), band=C('d8a030'), crest=C('4a3a20'), iris=C('d8a030'))
SWARM_CUTTLE = dict(body=C('e0a838'), band=C('a87020'), fin=C('f8dc98', 220))
QUEEN_SHARK = dict(skin=C('c89028'), belly=C('f0e4c0'), tips=C('1e1a14'))
HIVE_WHALE = dict(skin=C('c8a050'), belly=C('f0e0b0'), mottle=C('8a6a2a'))
SCALE['Fish_Pit_HiveWhale'] = 0.6

# ---- the drowned canal lock (round 1100)
WINDLASS_CRAB = dict(shell=C('2a2a2e'), leg=C('4a4a50'), knobbed=False, mottle=C('8a8a90'))
SLUICE_JELLY = dict(bell=C('7ab89a', 170), thread=C('c8e4d4', 160), arm=C('a8d8c0', 160), canal=C('4a8a6a'), gonad=C('5a9a7a'), core=C('d8f0e4'))
PUDDLE_SNAIL = dict(shell=C('6a7480'), foot=C('8a8478'), band=C('a8b0b8'))
LEGGER_EEL = dict(body=C('1e1c1c'), band=C('8a3a2a'), crest=C('3a2a24'), iris=C('c87a4a'))
TILLER_CUTTLE = dict(body=C('2a5a3a'), band=C('b83a2a'), fin=C('ece0c0', 220))
PADDLE_SHARK = dict(skin=C('24342c'), belly=C('d8d8cc'), tips=C('9a4a24'))
PAINTED_WHALE = dict(skin=C('2a5a3a'), belly=C('ece0c0'), mottle=C('c83a3a'))
SCALE['Fish_Pit_PaintedWhale'] = 0.6

# ---- the drowned pigeon loft (round 1110)
GRIT_CRAB = dict(shell=C('7a7068'), leg=C('5a524a'), knobbed=False, mottle=C('a8582a'))
DOWN_JELLY = dict(bell=C('f0ecec', 190), thread=C('e8d8dc', 160), arm=C('f8f0f4', 170), canal=C('d8a8b8'), gonad=C('e0b0c0'), core=C('fff0f4'))
RING_SNAIL = dict(shell=C('7a8898'), foot=C('9a9088'), band=C('c8ccd0'))
COOING_EEL = dict(body=C('5a6a80'), band=C('1e1e24'), crest=C('3a4658'), iris=C('d8702a'))
BASKET_CUTTLE = dict(body=C('b08850'), band=C('6a5030'), fin=C('e0c898', 220))
PEREGRINE_SHARK = dict(skin=C('3a4048'), belly=C('e0dcd0'), tips=C('141418'))
HOMING_WHALE = dict(skin=C('7a8898'), belly=C('d8dce0'), mottle=C('3a4250'))
SCALE['Fish_Pit_HomingWhale'] = 0.6

# defName: (top view, side view or None)
ALL = {
    'Fish_Pit_CoralbackCrab': (coralback_top, None),
    'Fish_Pit_LamplighterOctopus': (lamplighter_top, None),
    'Fish_Pit_LanternJelly': (lanternjelly_top, lanternjelly_side),
    'Fish_Pit_FrostshellTurtle': (frostshell_top, None),
    'Fish_Pit_KelpSeal': (kelpseal_top, kelpseal_side),
    'Fish_Pit_MourningWhale': (mourningwhale_top, mourningwhale_side),
    'Fish_Pit_RimeSerpent': (rimeserpent_top, rimeserpent_side),
    'Fish_Pit_AmberAmmonite': (ammonite_top, ammonite_side),
    'Fish_Pit_IronclawScorpion': (seascorpion_top, None),
    'Fish_Pit_AuroraLongneck': (longneck_top, longneck_side),
    'Fish_Pit_MoonCuttle': (cuttle_top, cuttle_side),
    'Fish_Pit_GhostShrimp': (ghostshrimp_top, ghostshrimp_side),
    'Fish_Pit_ChoirSpider': (seaspider_top, None),
    'Fish_Pit_MirrorStar': (mirrorstar_top, None),
    'Fish_Pit_UnbottomWyrm': (lambda p: rimeserpent(p, False, **WYRM), lambda p: rimeserpent(p, True, **WYRM)),
    'Fish_Pit_NightMoray': (lambda p: rimeserpent(p, False, **MORAY), lambda p: rimeserpent(p, True, **MORAY)),
    'Fish_Pit_KelpDragon': (None, kelpdragon_side),
    'Fish_Pit_FrostKrill': (krill_top, krill_side),
    'Fish_Pit_CobbleCrab': (cobble_top, None),
    'Fish_Pit_GraveHag': (lambda p: rimeserpent(p, False, **HAG), lambda p: rimeserpent(p, True, **HAG)),
    'Fish_Pit_AuroraStar': (aurorastar_top, None),
    'Fish_Pit_CinderCrab': (cinder_top, None),
    'Fish_Pit_LavaNewt': (newt_top, newt_side),
    'Fish_Pit_TarBeetle': (beetle_top, None),
    'Fish_Pit_TarCroc': (croc_top, croc_side),
    'Fish_Pit_BrimstoneShrimp': (lambda p: shrimp_top(p, **BRIMSTONE), lambda p: shrimp_side(p, **BRIMSTONE)),
    'Fish_Pit_SulphurBell': (lambda p: lanternjelly_top(p, **SULPHUR_BELL), lambda p: lanternjelly_side(p, **SULPHUR_BELL)),
    'Fish_Pit_VeilJelly': (lambda p: lanternjelly_top(p, **VEIL), lambda p: lanternjelly_side(p, **VEIL)),
    'Fish_Pit_CloakSquid': (lambda p: cuttle_top(p, **CLOAK), lambda p: cuttle_side(p, **CLOAK)),
    'Fish_Pit_BrineShrimp': (lambda p: shrimp_top(p, **BRINE), lambda p: shrimp_side(p, **BRINE)),
    'Fish_Pit_BrineLeech': (lambda p: rimeserpent(p, False, **LEECH), lambda p: rimeserpent(p, True, **LEECH)),
    'Fish_Pit_LatticeCrab': (lattice_top, None),
    'Fish_Pit_GlassOctopus': (glassoct_top, None),
    'Fish_Pit_BarnacleTurtle': (barnacle_top, None),
    'Fish_Pit_WreckConger': (lambda p: rimeserpent(p, False, **CONGER), lambda p: rimeserpent(p, True, **CONGER)),
    'Fish_Pit_Krakenling': (krakenling_top, None),
    'Fish_Pit_Kraken': (kraken_top, None),
    'Fish_Pit_PearlStar': (pearlstar_top, None),
    'Fish_Pit_Nautilus': (lambda p: ammonite_top(p, **NAUTILUS), lambda p: ammonite_side(p, **NAUTILUS)),
    'Fish_Pit_MantisShrimp': (lambda p: shrimp_top(p, **MANTIS), lambda p: shrimp_side(p, **MANTIS)),
    'Fish_Pit_CombJelly': (lambda p: lanternjelly_top(p, **COMB), lambda p: lanternjelly_side(p, **COMB)),
    'Fish_Pit_Trilobite': (trilobite_top, None),
    'Fish_Pit_Mosasaur': (lambda p: croc_top(p, **MOSA), lambda p: croc_side(p, **MOSA)),
    'Fish_Pit_CometCrab': (comet_top, None),
    'Fish_Pit_StarWhale': (starwhale_top, starwhale_side),
    'Fish_Pit_BoneScorpion': (bonescorp_top, None),
    'Fish_Pit_Leviathan': (lambda p: rimeserpent(p, False, **LEVIATHAN), lambda p: rimeserpent(p, True, **LEVIATHAN)),
    'Fish_Pit_MoonSpider': (moonspider_top, None),
    'Fish_Pit_MoonJelly': (lambda p: lanternjelly_top(p, **MOON), lambda p: lanternjelly_side(p, **MOON)),
    'Fish_Pit_MawNewt': (mawnewt_top, mawnewt_side),
    'Fish_Pit_Gulper': (lambda p: rimeserpent(p, False, **GULPER), lambda p: rimeserpent(p, True, **GULPER)),
    'Fish_Pit_MimicOctopus': (mimic_top, None),
    'Fish_Pit_ReefProwler': (lambda p: shark_top(p, **REEF_PROWLER), lambda p: shark_side(p, **REEF_PROWLER)),
    'Fish_Pit_Helicoprion': (lambda p: shark_top(p, **HELICOPRION), lambda p: shark_side(p, **HELICOPRION)),
    'Fish_Pit_WolfEel': (lambda p: rimeserpent(p, False, **WOLFEEL), lambda p: rimeserpent(p, True, **WOLFEEL)),
    'Fish_Pit_Tuskwhale': (lambda p: mourningwhale_top(p, **TUSKWHALE), lambda p: mourningwhale_side(p, **TUSKWHALE)),
    'Fish_Pit_Dunkleosteus': (lambda p: shark_top(p, **DUNKLEOSTEUS), lambda p: shark_side(p, **DUNKLEOSTEUS)),
    'Fish_Pit_Archelon': (lambda p: frostshell_top(p, **ARCHELON), None),
    'Fish_Pit_GargoyleRay': (lambda p: ray_top(p, **GARGOYLE_RAY), None),
    'Fish_Pit_SleeperShark': (lambda p: shark_top(p, **SLEEPER), lambda p: shark_side(p, **SLEEPER)),
    'Fish_Pit_Megalodon': (lambda p: shark_top(p, **MEGALODON), lambda p: shark_side(p, **MEGALODON)),
    'Fish_Pit_FrostRay': (lambda p: ray_top(p, **FROST_RAY), None),
    'Fish_Pit_LeopardSeal': (lambda p: kelpseal_top(p, **LEOPARD_SEAL), lambda p: kelpseal_side(p, **LEOPARD_SEAL)),
    'Fish_Pit_Mola': (mola_top, mola_side),
    'Fish_Pit_LionsMane': (lambda p: lanternjelly_top(p, **LIONS_MANE), lambda p: lanternjelly_side(p, **LIONS_MANE)),
    'Fish_Pit_BoxJelly': (lambda p: lanternjelly_top(p, **BOX_JELLY), lambda p: lanternjelly_side(p, **BOX_JELLY)),
    'Fish_Pit_Anomalocaris': (anomalocaris_top, None),
    'Fish_Pit_Ichthyosaur': (lambda p: shark_top(p, **ICHTHYOSAUR), lambda p: shark_side(p, **ICHTHYOSAUR)),
    'Fish_Pit_Beluga': (lambda p: mourningwhale_top(p, **BELUGA), lambda p: mourningwhale_side(p, **BELUGA)),
    'Fish_Pit_AuroraOrca': (lambda p: mourningwhale_top(p, **AURORA_ORCA), lambda p: mourningwhale_side(p, **AURORA_ORCA)),
    'Fish_Pit_EmberIsopod': (lambda p: isopod_top(p, **EMBER_ISOPOD), None),
    'Fish_Pit_MagmaWyrm': (lambda p: rimeserpent(p, False, **MAGMA_WYRM), lambda p: rimeserpent(p, True, **MAGMA_WYRM)),
    'Fish_Pit_PitchConch': (lambda p: snail_top(p, **PITCH_CONCH), lambda p: snail_side(p, **PITCH_CONCH)),
    'Fish_Pit_Basilosaurus': (lambda p: rimeserpent(p, False, **BASILOSAURUS), lambda p: rimeserpent(p, True, **BASILOSAURUS)),
    'Fish_Pit_SulphurSlug': (lambda p: nudibranch_top(p, **SULPHUR_SLUG), None),
    'Fish_Pit_ScalyFoot': (lambda p: snail_top(p, **SCALY_FOOT), lambda p: snail_side(p, **SCALY_FOOT)),
    'Fish_Pit_ChainSiphon': (chain_top, None),
    'Fish_Pit_Barreleye': (lambda p: bonyfish_top(p, **BARRELEYE), lambda p: bonyfish_side(p, **BARRELEYE)),
    'Fish_Pit_Coelacanth': (lambda p: bonyfish_top(p, **COELACANTH), lambda p: bonyfish_side(p, **COELACANTH)),
    'Fish_Pit_GoblinShark': (lambda p: shark_top(p, **GOBLIN_SHARK), lambda p: shark_side(p, **GOBLIN_SHARK)),
    'Fish_Pit_SeaPig': (None, seapig_side),
    'Fish_Pit_DeepAngler': (lambda p: bonyfish_top(p, **ANGLER), lambda p: bonyfish_side(p, **ANGLER)),
    'Fish_Pit_GoliathGrouper': (lambda p: bonyfish_top(p, **GOLIATH), lambda p: bonyfish_side(p, **GOLIATH)),
    'Fish_Pit_WreckWraith': (lambda p: ray_top(p, **WRAITH), None),
    'Fish_Pit_SpermWhale': (lambda p: mourningwhale_top(p, **SPERM_WHALE), lambda p: mourningwhale_side(p, **SPERM_WHALE)),
    'Fish_Pit_ColossalSquid': (lambda p: squid_top(p, **COLOSSAL), lambda p: squid_side(p, **COLOSSAL)),
    'Fish_Pit_SeaOtter': (lambda p: kelpseal_top(p, **SEA_OTTER), lambda p: kelpseal_side(p, **SEA_OTTER)),
    'Fish_Pit_Oarfish': (lambda p: rimeserpent(p, False, **OARFISH), lambda p: rimeserpent(p, True, **OARFISH)),
    'Fish_Pit_Parrotfish': (lambda p: bonyfish_top(p, **PARROTFISH), lambda p: bonyfish_side(p, **PARROTFISH)),
    'Fish_Pit_GlassSquid': (lambda p: squid_top(p, **GLASS_SQUID), lambda p: squid_side(p, **GLASS_SQUID)),
    'Fish_Pit_FeatherStar': (lambda p: featherstar_top(p, **FEATHERSTAR), None),
    'Fish_Pit_Xiphactinus': (lambda p: bonyfish_top(p, **XIPHACTINUS), lambda p: bonyfish_side(p, **XIPHACTINUS)),
    'Fish_Pit_SeaAngel': (None, seaangel_side),
    'Fish_Pit_NebulaEel': (lambda p: rimeserpent(p, False, **NEBULA_EEL), lambda p: rimeserpent(p, True, **NEBULA_EEL)),
    'Fish_Pit_Pilotfish': (lambda p: bonyfish_top(p, **PILOTFISH), lambda p: bonyfish_side(p, **PILOTFISH)),
    'Fish_Pit_SpiderCrab': (lambda p: spidercrab_top(p, **SPIDER_CRAB), None),
    'Fish_Pit_DustBear': (tardigrade_top, tardigrade_side),
    'Fish_Pit_Moonfish': (lambda p: bonyfish_top(p, **MOONFISH), lambda p: bonyfish_side(p, **MOONFISH)),
    'Fish_Pit_ToothCleaner': (lambda p: shrimp_top(p, **CLEANER), lambda p: shrimp_side(p, **CLEANER)),
    'Fish_Pit_Viperfish': (lambda p: bonyfish_top(p, **VIPERFISH), lambda p: bonyfish_side(p, **VIPERFISH)),
    'Fish_Pit_SkyRay': (lambda p: ray_top(p, **SKY_RAY), None),
    'Fish_Pit_StormEel': (lambda p: rimeserpent(p, False, **STORM_EEL), lambda p: rimeserpent(p, True, **STORM_EEL)),
    'Fish_Pit_Bloodworm': (lambda p: rimeserpent(p, False, **BLOODWORM), lambda p: rimeserpent(p, True, **BLOODWORM)),
    'Fish_Pit_HeartJelly': (lambda p: lanternjelly_top(p, **HEART_JELLY), lambda p: lanternjelly_side(p, **HEART_JELLY)),
    'Fish_Pit_MarbleCrab': (marblecrab_top, None),
    'Fish_Pit_HallWarden': (lambda p: croc_top(p, **HALL_WARDEN), lambda p: croc_side(p, **HALL_WARDEN)),
    'Fish_Pit_PageLouse': (pagelouse_top, None),
    'Fish_Pit_InkSquid': (lambda p: squid_top(p, **INK_SQUID), lambda p: squid_side(p, **INK_SQUID)),
    'Fish_Pit_PetalAngel': (None, lambda p: seaangel_side(p, **PETAL_ANGEL)),
    'Fish_Pit_ShardMantis': (lambda p: shrimp_top(p, **SHARD_MANTIS), lambda p: shrimp_side(p, **SHARD_MANTIS)),
    'Fish_Pit_BrassCrab': (brasscrab_top, None),
    'Fish_Pit_HelmetEel': (lambda p: rimeserpent(p, False, **HELMET_EEL), lambda p: rimeserpent(p, True, **HELMET_EEL)),
    'Fish_Pit_Featherfin': (lambda p: bonyfish_top(p, **FEATHERFIN), lambda p: bonyfish_side(p, **FEATHERFIN)),
    'Fish_Pit_RainJelly': (lambda p: lanternjelly_top(p, **RAIN_JELLY), lambda p: lanternjelly_side(p, **RAIN_JELLY)),
    'Fish_Pit_PulseCrab': (pulsecrab_top, None),
    'Fish_Pit_VeinEel': (lambda p: rimeserpent(p, False, **VEIN_EEL), lambda p: rimeserpent(p, True, **VEIN_EEL)),
    'Fish_Pit_MosaicFish': (lambda p: bonyfish_top(p, **MOSAIC_FISH), lambda p: bonyfish_side(p, **MOSAIC_FISH)),
    'Fish_Pit_PlinthOctopus': (plinthoct_top, None),
    'Fish_Pit_Quillfish': (lambda p: bonyfish_top(p, **QUILLFISH), lambda p: bonyfish_side(p, **QUILLFISH)),
    'Fish_Pit_ShelfMoray': (lambda p: rimeserpent(p, False, **SHELF_MORAY), lambda p: rimeserpent(p, True, **SHELF_MORAY)),
    'Fish_Pit_GlassSnail': (lambda p: snail_top(p, **GLASS_SNAIL), lambda p: snail_side(p, **GLASS_SNAIL)),
    'Fish_Pit_Lighteater': (lambda p: nudibranch_top(p, **LIGHTEATER), None),
    'Fish_Pit_RustStar': (lambda p: star_top(p, **RUST_STAR), None),
    'Fish_Pit_BellRinger': (lambda p: bonyfish_top(p, **BELL_RINGER), lambda p: bonyfish_side(p, **BELL_RINGER)),
    'Fish_Pit_Hatchetfish': (lambda p: bonyfish_top(p, **HATCHETFISH), lambda p: bonyfish_side(p, **HATCHETFISH)),
    'Fish_Pit_SixgillShark': (lambda p: shark_top(p, **SIXGILL), lambda p: shark_side(p, **SIXGILL)),
    'Fish_Pit_PompeiiWorm': (lambda p: rimeserpent(p, False, **POMPEII_WORM), lambda p: rimeserpent(p, True, **POMPEII_WORM)),
    'Fish_Pit_YetiCrab': (yeticrab_top, None),
    'Fish_Pit_Fangtooth': (lambda p: bonyfish_top(p, **FANGTOOTH), lambda p: bonyfish_side(p, **FANGTOOTH)),
    'Fish_Pit_Dragonfish': (lambda p: bonyfish_top(p, **DRAGONFISH), lambda p: bonyfish_side(p, **DRAGONFISH)),
    'Fish_Pit_BoneWorm': (lambda p: nudibranch_top(p, **BONE_WORM), None),
    'Fish_Pit_Chimaera': (lambda p: shark_top(p, **CHIMAERA), lambda p: shark_side(p, **CHIMAERA)),
    'Fish_Pit_Lookdown': (lambda p: bonyfish_top(p, **LOOKDOWN), lambda p: bonyfish_side(p, **LOOKDOWN)),
    'Fish_Pit_Reflection': (lambda p: ray_top(p, **REFLECTION), None),
    'Fish_Pit_Cookiecutter': (lambda p: shark_top(p, **COOKIECUTTER), lambda p: shark_side(p, **COOKIECUTTER)),
    'Fish_Pit_VampireSquid': (lambda p: squid_top(p, **VAMPIRE_SQUID), lambda p: squid_side(p, **VAMPIRE_SQUID)),
    'Fish_Pit_FireflySquid': (lambda p: squid_top(p, **FIREFLY_SQUID), lambda p: squid_side(p, **FIREFLY_SQUID)),
    'Fish_Pit_Flashlightfish': (lambda p: bonyfish_top(p, **FLASHLIGHTFISH), lambda p: bonyfish_side(p, **FLASHLIGHTFISH)),
    'Fish_Pit_ClownTrigger': (lambda p: bonyfish_top(p, **CLOWN_TRIGGER), lambda p: bonyfish_side(p, **CLOWN_TRIGGER)),
    'Fish_Pit_BobbitWorm': (lambda p: rimeserpent(p, False, **BOBBIT_WORM), lambda p: rimeserpent(p, True, **BOBBIT_WORM)),
    'Fish_Pit_SergeantMajor': (lambda p: bonyfish_top(p, **SERGEANT_MAJOR), lambda p: bonyfish_side(p, **SERGEANT_MAJOR)),
    'Fish_Pit_SpanishDancer': (lambda p: nudibranch_top(p, **SPANISH_DANCER), None),
    'Fish_Pit_ManOWar': (lambda p: lanternjelly_top(p, **MAN_O_WAR), lambda p: lanternjelly_side(p, **MAN_O_WAR)),
    'Fish_Pit_Leatherback': (leatherback_top, None),
    'Fish_Pit_PumiceFish': (lambda p: bonyfish_top(p, **PUMICE_FISH), lambda p: bonyfish_side(p, **PUMICE_FISH)),
    'Fish_Pit_ObsidianRay': (lambda p: ray_top(p, **OBSIDIAN_RAY), None),
    'Fish_Pit_Garibaldi': (lambda p: bonyfish_top(p, **GARIBALDI), lambda p: bonyfish_side(p, **GARIBALDI)),
    'Fish_Pit_HornShark': (lambda p: shark_top(p, **HORN_SHARK), lambda p: shark_side(p, **HORN_SHARK)),
    'Fish_Pit_Orthocone': (lambda p: squid_top(p, **ORTHOCONE), lambda p: squid_side(p, **ORTHOCONE)),
    'Fish_Pit_Liopleurodon': (lambda p: croc_top(p, **LIOPLEURODON), lambda p: croc_side(p, **LIOPLEURODON)),
    'Fish_Pit_SpikeSalmon': (lambda p: bonyfish_top(p, **SPIKE_SALMON), lambda p: bonyfish_side(p, **SPIKE_SALMON)),
    'Fish_Pit_PitchLamprey': (lambda p: rimeserpent(p, False, **PITCH_LAMPREY), lambda p: rimeserpent(p, True, **PITCH_LAMPREY)),
    'Fish_Pit_HarpSeal': (lambda p: kelpseal_top(p, **HARP_SEAL), lambda p: kelpseal_side(p, **HARP_SEAL)),
    'Fish_Pit_SnowCrab': (snowcrab_top, None),
    'Fish_Pit_Icefish': (lambda p: bonyfish_top(p, **ICEFISH), lambda p: bonyfish_side(p, **ICEFISH)),
    'Fish_Pit_GiantSeaSpider': (giantseaspider_top, None),
    'Fish_Pit_Bowhead': (lambda p: mourningwhale_top(p, **BOWHEAD), lambda p: mourningwhale_side(p, **BOWHEAD)),
    'Fish_Pit_GlimmerSquid': (lambda p: squid_top(p, **GLIMMER_SQUID), lambda p: squid_side(p, **GLIMMER_SQUID)),
    'Fish_Pit_SquatLobster': (squatlobster_top, None),
    'Fish_Pit_Rattail': (lambda p: bonyfish_top(p, **RATTAIL), lambda p: bonyfish_side(p, **RATTAIL)),
    'Fish_Pit_VentOctopus': (ventoctopus_top, None),
    'Fish_Pit_Eelpout': (lambda p: rimeserpent(p, False, **EELPOUT), lambda p: rimeserpent(p, True, **EELPOUT)),
    'Fish_Pit_Lanternfish': (lambda p: bonyfish_top(p, **LANTERNFISH), lambda p: bonyfish_side(p, **LANTERNFISH)),
    'Fish_Pit_Loosejaw': (lambda p: bonyfish_top(p, **LOOSEJAW), lambda p: bonyfish_side(p, **LOOSEJAW)),
    'Fish_Pit_BrineCrab': (brinecrab_top, None),
    'Fish_Pit_BrineSkater': (lambda p: ray_top(p, **BRINE_SKATER), None),
    'Fish_Pit_BasketShrimp': (lambda p: shrimp_top(p, **BASKET_SHRIMP), lambda p: shrimp_side(p, **BASKET_SHRIMP)),
    'Fish_Pit_Rockfish': (lambda p: bonyfish_top(p, **ROCKFISH), lambda p: bonyfish_side(p, **ROCKFISH)),
    'Fish_Pit_Shipworm': (lambda p: rimeserpent(p, False, **SHIPWORM), lambda p: rimeserpent(p, True, **SHIPWORM)),
    'Fish_Pit_GhostNet': (lambda p: lanternjelly_top(p, **GHOST_NET), lambda p: lanternjelly_side(p, **GHOST_NET)),
    'Fish_Pit_FlamboyantCuttle': (lambda p: cuttle_top(p, **FLAMBOYANT), lambda p: cuttle_side(p, **FLAMBOYANT)),
    'Fish_Pit_HumboldtSquid': (lambda p: squid_top(p, **HUMBOLDT), lambda p: squid_side(p, **HUMBOLDT)),
    'Fish_Pit_Pearlfish': (lambda p: rimeserpent(p, False, **PEARLFISH), lambda p: rimeserpent(p, True, **PEARLFISH)),
    'Fish_Pit_Cowrie': (lambda p: snail_top(p, **COWRIE), lambda p: snail_side(p, **COWRIE)),
    'Fish_Pit_Mandarinfish': (lambda p: bonyfish_top(p, **MANDARIN), lambda p: bonyfish_side(p, **MANDARIN)),
    'Fish_Pit_CrystalJelly': (lambda p: lanternjelly_top(p, **CRYSTAL_JELLY), lambda p: lanternjelly_side(p, **CRYSTAL_JELLY)),
    'Fish_Pit_Cladoselache': (lambda p: shark_top(p, **CLADOSELACHE), lambda p: shark_side(p, **CLADOSELACHE)),
    'Fish_Pit_Leedsichthys': (lambda p: bonyfish_top(p, **LEEDSICHTHYS), lambda p: bonyfish_side(p, **LEEDSICHTHYS)),
    'Fish_Pit_MeteorSnail': (lambda p: snail_top(p, **METEOR_SNAIL), lambda p: snail_side(p, **METEOR_SNAIL)),
    'Fish_Pit_Constellation': (lambda p: ray_top(p, **CONSTELLATION), None),
    'Fish_Pit_Remora': (lambda p: bonyfish_top(p, **REMORA), lambda p: bonyfish_side(p, **REMORA)),
    'Fish_Pit_BlackSwallower': (lambda p: bonyfish_top(p, **BLACK_SWALLOWER), lambda p: bonyfish_side(p, **BLACK_SWALLOWER)),
    'Fish_Pit_CraterCrab': (cratercrab_top, None),
    'Fish_Pit_Earthshine': (lambda p: bonyfish_top(p, **EARTHSHINE), lambda p: bonyfish_side(p, **EARTHSHINE)),
    'Fish_Pit_TongueBiter': (tonguebiter_top, None),
    'Fish_Pit_ToothHermit': (toothhermit_top, None),
    'Fish_Pit_CloudWhale': (lambda p: mourningwhale_top(p, **CLOUD_WHALE), lambda p: mourningwhale_side(p, **CLOUD_WHALE)),
    'Fish_Pit_Owlfish': (lambda p: bonyfish_top(p, **OWLFISH), lambda p: bonyfish_side(p, **OWLFISH)),
    'Fish_Pit_Corpuscle': (lambda p: mola_top(p, **CORPUSCLE), lambda p: mola_side(p, **CORPUSCLE)),
    'Fish_Pit_WhiteCell': (lambda p: lanternjelly_top(p, **WHITE_CELL), lambda p: lanternjelly_side(p, **WHITE_CELL)),
    'Fish_Pit_Batfish': (lambda p: ray_top(p, **BATFISH), None),
    'Fish_Pit_Sexton': (sexton_top, None),
    'Fish_Pit_Archivist': (archivist_top, None),
    'Fish_Pit_CandleJelly': (lambda p: lanternjelly_top(p, **CANDLE_JELLY), lambda p: lanternjelly_side(p, **CANDLE_JELLY)),
    'Fish_Pit_Jewelfish': (lambda p: bonyfish_top(p, **JEWELFISH), lambda p: bonyfish_side(p, **JEWELFISH)),
    'Fish_Pit_GlassEel': (lambda p: rimeserpent(p, False, **GLASS_EEL), lambda p: rimeserpent(p, True, **GLASS_EEL)),
    'Fish_Pit_Clapper': (lambda p: mola_top(p, **CLAPPER), lambda p: mola_side(p, **CLAPPER)),
    'Fish_Pit_PortholeOctopus': (portholeoct_top, None),
    'Fish_Pit_BloombackDugong': (lambda p: kelpseal_top(p, **BLOOMBACK), lambda p: kelpseal_side(p, **BLOOMBACK)),
    'Fish_Pit_GoldenManta': (lambda p: ray_top(p, **GOLDEN_MANTA), None),
    'Fish_Pit_SnowballSunfish': (lambda p: mola_top(p, **SNOWBALL), lambda p: mola_side(p, **SNOWBALL)),
    'Fish_Pit_CrownedCrab': (crownedcrab_top, None),
    'Fish_Pit_GhostWhale': (lambda p: mourningwhale_top(p, **GHOST_WHALE), lambda p: mourningwhale_side(p, **GHOST_WHALE)),
    'Fish_Pit_ImmortalJelly': (lambda p: lanternjelly_top(p, **IMMORTAL_JELLY), lambda p: lanternjelly_side(p, **IMMORTAL_JELLY)),
    'Fish_Pit_PhoenixFish': (lambda p: bonyfish_top(p, **PHOENIX), lambda p: bonyfish_side(p, **PHOENIX)),
    'Fish_Pit_PhantomJelly': (lambda p: lanternjelly_top(p, **PHANTOM_JELLY), lambda p: lanternjelly_side(p, **PHANTOM_JELLY)),
    'Fish_Pit_StellerSeaCow': (lambda p: kelpseal_top(p, **STELLER), lambda p: kelpseal_side(p, **STELLER)),
    'Fish_Pit_GlassStag': (glassstag_top, None),
    'Fish_Pit_WhiteWaterBear': (whitewaterbear_top, whitewaterbear_side),
    'Fish_Pit_BlueWhale': (lambda p: mourningwhale_top(p, **BLUE_WHALE), lambda p: mourningwhale_side(p, **BLUE_WHALE)),
    'Fish_Pit_Titanichthys': (lambda p: bonyfish_top(p, **TITANICHTHYS), lambda p: bonyfish_side(p, **TITANICHTHYS)),
    'Fish_Pit_AuroraSiren': (lambda p: kelpseal_top(p, **AURORA_SIREN), lambda p: kelpseal_side(p, **AURORA_SIREN)),
    'Fish_Pit_KettleOctopus': (kettleoct_top, None),
    'Fish_Pit_AsphaltSturgeon': (lambda p: bonyfish_top(p, **ASPHALT_STURGEON), lambda p: bonyfish_side(p, **ASPHALT_STURGEON)),
    'Fish_Pit_BrimstoneHellbender': (lambda p: newt_top(p, **HELLBENDER), lambda p: newt_side(p, **HELLBENDER)),
    'Fish_Pit_ChoirmasterAngler': (lambda p: bonyfish_top(p, **CHOIRMASTER), lambda p: bonyfish_side(p, **CHOIRMASTER)),
    'Fish_Pit_LookingGlassRay': (lambda p: ray_top(p, **LOOKING_GLASS), None),
    'Fish_Pit_DriftingEye': (lambda p: lanternjelly_top(p, **DRIFTING_EYE), lambda p: lanternjelly_side(p, **DRIFTING_EYE)),
    'Fish_Pit_LanternWhaleShark': (lambda p: shark_top(p, **LANTERN_WHALESHARK), lambda p: shark_side(p, **LANTERN_WHALESHARK)),
    'Fish_Pit_PickledPlesiosaur': (lambda p: longneck_top(p, PICKLED), lambda p: longneck_side(p, PICKLED)),
    'Fish_Pit_SpongeHermit': (spongehermit_top, None),
    'Fish_Pit_BarnacleShark': (lambda p: shark_top(p, **BARNACLE_SHARK), lambda p: shark_side(p, **BARNACLE_SHARK)),
    'Fish_Pit_PaperArgonaut': (lambda p: snail_top(p, **ARGONAUT), lambda p: snail_side(p, **ARGONAUT)),
    'Fish_Pit_PearlDragon': (lambda p: rimeserpent(p, False, **PEARL_DRAGON), lambda p: rimeserpent(p, True, **PEARL_DRAGON)),
    'Fish_Pit_PrismCuttle': (lambda p: cuttle_top(p, **PRISM_CUTTLE), lambda p: cuttle_side(p, **PRISM_CUTTLE)),
    'Fish_Pit_Hallucigenia': (lambda p: seaspider_top(p, **HALLUCIGENIA), None),
    'Fish_Pit_WishingStar': (lambda p: star_top(p, **WISHING_STAR), None),
    'Fish_Pit_LeviathanCalf': (lambda p: rimeserpent(p, False, **LEVIATHAN_CALF), lambda p: rimeserpent(p, True, **LEVIATHAN_CALF)),
    'Fish_Pit_MoonHare': (lambda p: nudibranch_top(p, **MOON_HARE), None),
    'Fish_Pit_ToothFairy': (lambda p: bonyfish_top(p, **TOOTH_FAIRY), lambda p: bonyfish_side(p, **TOOTH_FAIRY)),
    'Fish_Pit_ThunderRay': (lambda p: ray_top(p, **THUNDER_RAY), None),
    'Fish_Pit_PacemakerJelly': (lambda p: lanternjelly_top(p, **PACEMAKER), lambda p: lanternjelly_side(p, **PACEMAKER)),
    'Fish_Pit_StoneCarp': (lambda p: bonyfish_top(p, **STONE_CARP), lambda p: bonyfish_side(p, **STONE_CARP)),
    'Fish_Pit_Bookworm': (lambda p: rimeserpent(p, False, **BOOKWORM), lambda p: rimeserpent(p, True, **BOOKWORM)),
    'Fish_Pit_Hummingfish': (lambda p: bonyfish_top(p, **HUMMINGFISH), lambda p: bonyfish_side(p, **HUMMINGFISH)),
    'Fish_Pit_ClockworkSnail': (lambda p: snail_top(p, **CLOCKWORK), lambda p: snail_side(p, **CLOCKWORK)),
    'Fish_Pit_EggThief': (lambda p: bonyfish_top(p, **EGG_THIEF), lambda p: bonyfish_side(p, **EGG_THIEF)),
    'Fish_Pit_NursemaidShrimp': (lambda p: shrimp_top(p, **NURSEMAID), lambda p: shrimp_side(p, **NURSEMAID)),
    'Fish_Pit_PrunerCrab': (lambda p: spidercrab_top(p, **PRUNER), None),
    'Fish_Pit_Hatchling': (lambda p: bonyfish_top(p, **HATCHLING), lambda p: bonyfish_side(p, **HATCHLING)),
    'Fish_Pit_BroodEel': (lambda p: rimeserpent(p, False, **BROOD_EEL), lambda p: rimeserpent(p, True, **BROOD_EEL)),
    'Fish_Pit_EggWarden': (lambda p: shark_top(p, **EGG_WARDEN), lambda p: shark_side(p, **EGG_WARDEN)),
    'Fish_Pit_EggMother': (lambda p: mola_top(p, **EGG_MOTHER), lambda p: mola_side(p, **EGG_MOTHER)),
    'Fish_Pit_UpsideDownCatfish': (lambda p: bonyfish_top(p, **UPSIDE_CATFISH), lambda p: bonyfish_side(p, **UPSIDE_CATFISH)),
    'Fish_Pit_BlueDragon': (lambda p: nudibranch_top(p, **BLUE_DRAGON), None),
    'Fish_Pit_BlueButton': (lambda p: lanternjelly_top(p, **BLUE_BUTTON), lambda p: lanternjelly_side(p, **BLUE_BUTTON)),
    'Fish_Pit_CassiopeaJelly': (lambda p: lanternjelly_top(p, **CASSIOPEA), lambda p: lanternjelly_side(p, **CASSIOPEA)),
    'Fish_Pit_KeelShark': (lambda p: shark_top(p, **KEEL_SHARK), lambda p: shark_side(p, **KEEL_SHARK)),
    'Fish_Pit_MoonGazer': (lambda p: bonyfish_top(p, **MOON_GAZER), lambda p: bonyfish_side(p, **MOON_GAZER)),
    'Fish_Pit_EveningRay': (lambda p: ray_top(p, **EVENING_RAY), None),
    'Fish_Pit_LashMite': (lambda p: spidercrab_top(p, **LASH_MITE), None),
    'Fish_Pit_Tearfish': (lambda p: bonyfish_top(p, **TEARFISH), lambda p: bonyfish_side(p, **TEARFISH)),
    'Fish_Pit_Floater': (lambda p: rimeserpent(p, False, **FLOATER), lambda p: rimeserpent(p, True, **FLOATER)),
    'Fish_Pit_CataractJelly': (lambda p: lanternjelly_top(p, **CATARACT), lambda p: lanternjelly_side(p, **CATARACT)),
    'Fish_Pit_LidCrab': (lambda p: coralback_top(p, **LID_CRAB), None),
    'Fish_Pit_Sandmonger': (lambda p: bonyfish_top(p, **SANDMONGER), lambda p: bonyfish_side(p, **SANDMONGER)),
    'Fish_Pit_PotHermit': (lambda p: coralback_top(p, **POT_HERMIT), None),
    'Fish_Pit_Sugarfish': (lambda p: bonyfish_top(p, **SUGARFISH), lambda p: bonyfish_side(p, **SUGARFISH)),
    'Fish_Pit_LadleEel': (lambda p: rimeserpent(p, False, **LADLE_EEL), lambda p: rimeserpent(p, True, **LADLE_EEL)),
    'Fish_Pit_Scullion': (lambda p: bonyfish_top(p, **SCULLION), lambda p: bonyfish_side(p, **SCULLION)),
    'Fish_Pit_CleaverPrawn': (lambda p: shrimp_top(p, **CLEAVER), lambda p: shrimp_side(p, **CLEAVER)),
    'Fish_Pit_SteamJelly': (lambda p: lanternjelly_top(p, **STEAM_JELLY), lambda p: lanternjelly_side(p, **STEAM_JELLY)),
    'Fish_Pit_StockpotTurtle': (lambda p: frostshell_top(p, **STOCKPOT), None),
    'Fish_Pit_Saltfin': (lambda p: bonyfish_top(p, **SALTFIN), lambda p: bonyfish_side(p, **SALTFIN)),
    'Fish_Pit_HaliteCrab': (lambda p: spidercrab_top(p, **HALITE_CRAB), None),
    'Fish_Pit_SaltSunfish': (lambda p: mola_top(p, **SALT_SUNFISH), lambda p: mola_side(p, **SALT_SUNFISH)),
    'Fish_Pit_PillarEel': (lambda p: rimeserpent(p, False, **PILLAR_EEL), lambda p: rimeserpent(p, True, **PILLAR_EEL)),
    'Fish_Pit_BrineShark': (lambda p: shark_top(p, **BRINE_SHARK), lambda p: shark_side(p, **BRINE_SHARK)),
    'Fish_Pit_CenserJelly': (lambda p: lanternjelly_top(p, **CENSER_JELLY), lambda p: lanternjelly_side(p, **CENSER_JELLY)),
    'Fish_Pit_RoseRay': (lambda p: ray_top(p, **ROSE_RAY), None),
    'Fish_Pit_Coinfish': (lambda p: bonyfish_top(p, **COINFISH), lambda p: bonyfish_side(p, **COINFISH)),
    'Fish_Pit_BucketCrab': (lambda p: coralback_top(p, **BUCKET_CRAB), None),
    'Fish_Pit_RopeEel': (lambda p: rimeserpent(p, False, **ROPE_EEL), lambda p: rimeserpent(p, True, **ROPE_EEL)),
    'Fish_Pit_WishJelly': (lambda p: lanternjelly_top(p, **WISH_JELLY), lambda p: lanternjelly_side(p, **WISH_JELLY)),
    'Fish_Pit_PennyShark': (lambda p: shark_top(p, **PENNY_SHARK), lambda p: shark_side(p, **PENNY_SHARK)),
    'Fish_Pit_Grubber': (lambda p: spidercrab_top(p, **GRUBBER), None),
    'Fish_Pit_PennyTurtle': (lambda p: frostshell_top(p, **PENNY_TURTLE), None),
    'Fish_Pit_Gawper': (lambda p: bonyfish_top(p, **GAWPER), lambda p: bonyfish_side(p, **GAWPER)),
    'Fish_Pit_GlassLicker': (lambda p: bonyfish_top(p, **GLASS_LICKER), lambda p: bonyfish_side(p, **GLASS_LICKER)),
    'Fish_Pit_Docent': (lambda p: bonyfish_top(p, **DOCENT), lambda p: bonyfish_side(p, **DOCENT)),
    'Fish_Pit_TankJelly': (lambda p: lanternjelly_top(p, **TANK_JELLY), lambda p: lanternjelly_side(p, **TANK_JELLY)),
    'Fish_Pit_Turnkey': (lambda p: spidercrab_top(p, **TURNKEY), None),
    'Fish_Pit_Snorer': (lambda p: bonyfish_top(p, **SNORER), lambda p: bonyfish_side(p, **SNORER)),
    'Fish_Pit_CuratorRay': (lambda p: ray_top(p, **CURATOR), None),
    'Fish_Pit_Tagfish': (lambda p: bonyfish_top(p, **TAGFISH), lambda p: bonyfish_side(p, **TAGFISH)),
    'Fish_Pit_SockEel': (lambda p: rimeserpent(p, False, **SOCK_EEL), lambda p: rimeserpent(p, True, **SOCK_EEL)),
    'Fish_Pit_ClerkCrab': (lambda p: coralback_top(p, **CLERK_CRAB), None),
    'Fish_Pit_MothJelly': (lambda p: lanternjelly_top(p, **MOTH_JELLY), lambda p: lanternjelly_side(p, **MOTH_JELLY)),
    'Fish_Pit_NightPorter': (lambda p: shark_top(p, **NIGHT_PORTER), lambda p: shark_side(p, **NIGHT_PORTER)),
    'Fish_Pit_WatchSnail': (lambda p: snail_top(p, **WATCH_SNAIL), None),
    'Fish_Pit_UnclaimedWhale': (lambda p: mourningwhale_top(p, **UNCLAIMED), lambda p: mourningwhale_side(p, **UNCLAIMED)),
    'Fish_Pit_Soapfish': (lambda p: bonyfish_top(p, **SOAPFISH), lambda p: bonyfish_side(p, **SOAPFISH)),
    'Fish_Pit_LoofahCrab': (lambda p: coralback_top(p, **LOOFAH_CRAB), None),
    'Fish_Pit_TowelRay': (lambda p: ray_top(p, **TOWEL_RAY), None),
    'Fish_Pit_SteamEel': (lambda p: rimeserpent(p, False, **STEAM_EEL), lambda p: rimeserpent(p, True, **STEAM_EEL)),
    'Fish_Pit_ScaldShark': (lambda p: shark_top(p, **SCALD_SHARK), lambda p: shark_side(p, **SCALD_SHARK)),
    'Fish_Pit_PlugSnail': (lambda p: snail_top(p, **PLUG_SNAIL), None),
    'Fish_Pit_BathMatron': (lambda p: kelpseal_top(p, **BATH_MATRON), lambda p: kelpseal_side(p, **BATH_MATRON)),
    'Fish_Pit_Usherfish': (lambda p: bonyfish_top(p, **USHERFISH), lambda p: bonyfish_side(p, **USHERFISH)),
    'Fish_Pit_CurtainJelly': (lambda p: lanternjelly_top(p, **CURTAIN_JELLY), lambda p: lanternjelly_side(p, **CURTAIN_JELLY)),
    'Fish_Pit_PromptCrab': (lambda p: coralback_top(p, **PROMPT_CRAB), None),
    'Fish_Pit_GhostLightJelly': (lambda p: lanternjelly_top(p, **GHOST_LIGHT_JELLY), lambda p: lanternjelly_side(p, **GHOST_LIGHT_JELLY)),
    'Fish_Pit_Understudy': (lambda p: shark_top(p, **UNDERSTUDY), lambda p: shark_side(p, **UNDERSTUDY)),
    'Fish_Pit_FootlightSnail': (lambda p: snail_top(p, **FOOTLIGHT_SNAIL), None),
    'Fish_Pit_Diva': (lambda p: mourningwhale_top(p, **DIVA), lambda p: mourningwhale_side(p, **DIVA)),
    'Fish_Pit_Cogfish': (lambda p: bonyfish_top(p, **COGFISH), lambda p: bonyfish_side(p, **COGFISH)),
    'Fish_Pit_TickCrab': (lambda p: coralback_top(p, **TICK_CRAB), None),
    'Fish_Pit_PendulumRay': (lambda p: ray_top(p, **PENDULUM_RAY), None),
    'Fish_Pit_CuckooEel': (lambda p: rimeserpent(p, False, **CUCKOO_EEL), lambda p: rimeserpent(p, True, **CUCKOO_EEL)),
    'Fish_Pit_RatchetShark': (lambda p: shark_top(p, **RATCHET_SHARK), lambda p: shark_side(p, **RATCHET_SHARK)),
    'Fish_Pit_HourglassSnail': (lambda p: snail_top(p, **HOURGLASS_SNAIL), None),
    'Fish_Pit_Grandfather': (lambda p: frostshell_top(p, **GRANDFATHER), None),
    'Fish_Pit_Lensfish': (lambda p: bonyfish_top(p, **LENSFISH), lambda p: bonyfish_side(p, **LENSFISH)),
    'Fish_Pit_OrreryCrab': (lambda p: coralback_top(p, **ORRERY_CRAB), None),
    'Fish_Pit_ChartRay': (lambda p: ray_top(p, **CHART_RAY), None),
    'Fish_Pit_CometEel': (lambda p: rimeserpent(p, False, **COMET_EEL), lambda p: rimeserpent(p, True, **COMET_EEL)),
    'Fish_Pit_EclipseShark': (lambda p: shark_top(p, **ECLIPSE_SHARK), lambda p: shark_side(p, **ECLIPSE_SHARK)),
    'Fish_Pit_MoonSnail': (lambda p: snail_top(p, **MOON_SNAIL), None),
    'Fish_Pit_Astronomer': (lambda p: squid_top(p, **ASTRONOMER), lambda p: squid_side(p, **ASTRONOMER)),
    'Fish_Pit_CradleFry': (lambda p: bonyfish_top(p, **CRADLE_FRY), lambda p: bonyfish_side(p, **CRADLE_FRY)),
    'Fish_Pit_RattleCrab': (lambda p: coralback_top(p, **RATTLE_CRAB), None),
    'Fish_Pit_MobileJelly': (lambda p: lanternjelly_top(p, **MOBILE_JELLY), lambda p: lanternjelly_side(p, **MOBILE_JELLY)),
    'Fish_Pit_LullabyEel': (lambda p: rimeserpent(p, False, **LULLABY_EEL), lambda p: rimeserpent(p, True, **LULLABY_EEL)),
    'Fish_Pit_BogeyShark': (lambda p: shark_top(p, **BOGEY_SHARK), lambda p: shark_side(p, **BOGEY_SHARK)),
    'Fish_Pit_NightlightSnail': (lambda p: snail_top(p, **NIGHTLIGHT_SNAIL), None),
    'Fish_Pit_Nursemaid': (lambda p: kelpseal_top(p, **NURSEMAID), lambda p: kelpseal_side(p, **NURSEMAID)),
    'Fish_Pit_Stampfish': (lambda p: bonyfish_top(p, **STAMPFISH), lambda p: bonyfish_side(p, **STAMPFISH)),
    'Fish_Pit_FrankingCrab': (lambda p: coralback_top(p, **FRANKING_CRAB), None),
    'Fish_Pit_EnvelopeRay': (lambda p: ray_top(p, **ENVELOPE_RAY), None),
    'Fish_Pit_SealingWaxEel': (lambda p: rimeserpent(p, False, **SEALING_WAX_EEL), lambda p: rimeserpent(p, True, **SEALING_WAX_EEL)),
    'Fish_Pit_DeadLetterShark': (lambda p: shark_top(p, **DEAD_LETTER_SHARK), lambda p: shark_side(p, **DEAD_LETTER_SHARK)),
    'Fish_Pit_InkwellSnail': (lambda p: snail_top(p, **INKWELL_SNAIL), None),
    'Fish_Pit_Postmaster': (lambda p: frostshell_top(p, **POSTMASTER), None),
    'Fish_Pit_CandyflossJelly': (lambda p: lanternjelly_top(p, **CANDYFLOSS_JELLY), lambda p: lanternjelly_side(p, **CANDYFLOSS_JELLY)),
    'Fish_Pit_HooplaCrab': (lambda p: coralback_top(p, **HOOPLA_CRAB), None),
    'Fish_Pit_DodgemRay': (lambda p: ray_top(p, **DODGEM_RAY), None),
    'Fish_Pit_GhostTrainEel': (lambda p: rimeserpent(p, False, **GHOST_TRAIN_EEL), lambda p: rimeserpent(p, True, **GHOST_TRAIN_EEL)),
    'Fish_Pit_BarkerShark': (lambda p: shark_top(p, **BARKER_SHARK), lambda p: shark_side(p, **BARKER_SHARK)),
    'Fish_Pit_MirrorCarp': (lambda p: bonyfish_top(p, **MIRROR_CARP), lambda p: bonyfish_side(p, **MIRROR_CARP)),
    'Fish_Pit_CalliopeWhale': (lambda p: mourningwhale_top(p, **CALLIOPE_WHALE), lambda p: mourningwhale_side(p, **CALLIOPE_WHALE)),
    'Fish_Pit_KeeperWrasse': (lambda p: bonyfish_top(p, **KEEPER_WRASSE), lambda p: bonyfish_side(p, **KEEPER_WRASSE)),
    'Fish_Pit_PeanutCrab': (lambda p: coralback_top(p, **PEANUT_CRAB), None),
    'Fish_Pit_SawdustFlounder': (lambda p: ray_top(p, **SAWDUST_FLOUNDER), None),
    'Fish_Pit_Escapologist': (lambda p: lamplighter_top(p, **ESCAPOLOGIST), None),
    'Fish_Pit_TigerShark': (lambda p: shark_top(p, **TIGER_SHARK), lambda p: shark_side(p, **TIGER_SHARK)),
    'Fish_Pit_BarsEel': (lambda p: rimeserpent(p, False, **BARS_EEL), lambda p: rimeserpent(p, True, **BARS_EEL)),
    'Fish_Pit_SeaElephant': (lambda p: kelpseal_top(p, **SEA_ELEPHANT), lambda p: kelpseal_side(p, **SEA_ELEPHANT)),
    'Fish_Pit_PorterCrab': (lambda p: coralback_top(p, **PORTER_CRAB), None),
    'Fish_Pit_SignalRay': (lambda p: ray_top(p, **SIGNAL_RAY), None),
    'Fish_Pit_WhistleFish': (lambda p: bonyfish_top(p, **WHISTLE_FISH), lambda p: bonyfish_side(p, **WHISTLE_FISH)),
    'Fish_Pit_CoalEel': (lambda p: rimeserpent(p, False, **COAL_EEL), lambda p: rimeserpent(p, True, **COAL_EEL)),
    'Fish_Pit_GuardShark': (lambda p: shark_top(p, **GUARD_SHARK), lambda p: shark_side(p, **GUARD_SHARK)),
    'Fish_Pit_TailLampSnail': (lambda p: snail_top(p, **TAIL_LAMP_SNAIL), None),
    'Fish_Pit_NightMail': (lambda p: mourningwhale_top(p, **NIGHT_MAIL), lambda p: mourningwhale_side(p, **NIGHT_MAIL)),
    'Fish_Pit_LensJelly': (lambda p: lanternjelly_top(p, **LENS_JELLY), lambda p: lanternjelly_side(p, **LENS_JELLY)),
    'Fish_Pit_FoghornCod': (lambda p: bonyfish_top(p, **FOGHORN_COD), lambda p: bonyfish_side(p, **FOGHORN_COD)),
    'Fish_Pit_StairEel': (lambda p: rimeserpent(p, False, **STAIR_EEL), lambda p: rimeserpent(p, True, **STAIR_EEL)),
    'Fish_Pit_WreckerAngler': (lambda p: bonyfish_top(p, **WRECKER_ANGLER), lambda p: bonyfish_side(p, **WRECKER_ANGLER)),
    'Fish_Pit_Wickfish': (lambda p: lamplighter_top(p, **WICKFISH), None),
    'Fish_Pit_BeamRay': (lambda p: ray_top(p, **BEAM_RAY), None),
    'Fish_Pit_Lightkeeper': (lambda p: bonyfish_top(p, **LIGHTKEEPER), lambda p: bonyfish_side(p, **LIGHTKEEPER)),
    'Fish_Pit_BathingCapJelly': (lambda p: lanternjelly_top(p, **BATHING_CAP_JELLY), lambda p: lanternjelly_side(p, **BATHING_CAP_JELLY)),
    'Fish_Pit_CostumeMullet': (lambda p: bonyfish_top(p, **COSTUME_MULLET), lambda p: bonyfish_side(p, **COSTUME_MULLET)),
    'Fish_Pit_DeckchairCrab': (lambda p: coralback_top(p, **DECKCHAIR_CRAB), None),
    'Fish_Pit_TurnstileEel': (lambda p: rimeserpent(p, False, **TURNSTILE_EEL), lambda p: rimeserpent(p, True, **TURNSTILE_EEL)),
    'Fish_Pit_ChlorineRay': (lambda p: ray_top(p, **CHLORINE_RAY), None),
    'Fish_Pit_DrainShark': (lambda p: shark_top(p, **DRAIN_SHARK), lambda p: shark_side(p, **DRAIN_SHARK)),
    'Fish_Pit_Lifeguard': (lambda p: kelpseal_top(p, **LIFEGUARD), lambda p: kelpseal_side(p, **LIFEGUARD)),
    'Fish_Pit_MannequinCrab': (lambda p: spidercrab_top(p, **MANNEQUIN_CRAB), None),
    'Fish_Pit_HatboxSnail': (lambda p: snail_top(p, **HATBOX_SNAIL), lambda p: snail_side(p, **HATBOX_SNAIL)),
    'Fish_Pit_PriceTagSquid': (lambda p: squid_top(p, **PRICE_TAG_SQUID), lambda p: squid_side(p, **PRICE_TAG_SQUID)),
    'Fish_Pit_LiftAngler': (lambda p: bonyfish_top(p, **LIFT_ANGLER), lambda p: bonyfish_side(p, **LIFT_ANGLER)),
    'Fish_Pit_FurCuttle': (lambda p: cuttle_top(p, **FUR_CUTTLE), lambda p: cuttle_side(p, **FUR_CUTTLE)),
    'Fish_Pit_FloorwalkerShark': (lambda p: shark_top(p, **FLOORWALKER_SHARK), lambda p: shark_side(p, **FLOORWALKER_SHARK)),
    'Fish_Pit_GrottoSeal': (lambda p: kelpseal_top(p, **GROTTO_SEAL), lambda p: kelpseal_side(p, **GROTTO_SEAL)),
    'Fish_Pit_UsherCrab': (lambda p: coralback_top(p, **USHER_CRAB), None),
    'Fish_Pit_DomeJelly': (lambda p: lanternjelly_top(p, **DOME_JELLY), lambda p: lanternjelly_side(p, **DOME_JELLY)),
    'Fish_Pit_OrreryFish': (lambda p: bonyfish_top(p, **ORRERY_FISH), lambda p: bonyfish_side(p, **ORRERY_FISH)),
    'Fish_Pit_ProjectorOctopus': (lambda p: lamplighter_top(p, **PROJECTOR_OCTOPUS), None),
    'Fish_Pit_MeteorEel': (lambda p: rimeserpent(p, False, **METEOR_EEL), lambda p: rimeserpent(p, True, **METEOR_EEL)),
    'Fish_Pit_BlackoutShark': (lambda p: shark_top(p, **BLACKOUT_SHARK), lambda p: shark_side(p, **BLACKOUT_SHARK)),
    'Fish_Pit_CraterWhale': (lambda p: mourningwhale_top(p, **CRATER_WHALE), lambda p: mourningwhale_side(p, **CRATER_WHALE)),
    'Fish_Pit_WaltzCrab': (lambda p: coralback_top(p, **WALTZ_CRAB), None),
    'Fish_Pit_ChandelierJelly': (lambda p: lanternjelly_top(p, **CHANDELIER_JELLY), lambda p: lanternjelly_side(p, **CHANDELIER_JELLY)),
    'Fish_Pit_SequinFish': (lambda p: bonyfish_top(p, **SEQUIN_FISH), lambda p: bonyfish_side(p, **SEQUIN_FISH)),
    'Fish_Pit_TangoSquid': (lambda p: squid_top(p, **TANGO_SQUID), lambda p: squid_side(p, **TANGO_SQUID)),
    'Fish_Pit_MaskCuttle': (lambda p: cuttle_top(p, **MASK_CUTTLE), lambda p: cuttle_side(p, **MASK_CUTTLE)),
    'Fish_Pit_CutInShark': (lambda p: shark_top(p, **CUT_IN_SHARK), lambda p: shark_side(p, **CUT_IN_SHARK)),
    'Fish_Pit_WallflowerWhale': (lambda p: mourningwhale_top(p, **WALLFLOWER_WHALE), lambda p: mourningwhale_side(p, **WALLFLOWER_WHALE)),
    'Fish_Pit_OddSockCrab': (lambda p: coralback_top(p, **ODD_SOCK_CRAB), None),
    'Fish_Pit_SudsJelly': (lambda p: lanternjelly_top(p, **SUDS_JELLY), lambda p: lanternjelly_side(p, **SUDS_JELLY)),
    'Fish_Pit_LintFish': (lambda p: bonyfish_top(p, **LINT_FISH), lambda p: bonyfish_side(p, **LINT_FISH)),
    'Fish_Pit_SpinSquid': (lambda p: squid_top(p, **SPIN_SQUID), lambda p: squid_side(p, **SPIN_SQUID)),
    'Fish_Pit_IroningRay': (lambda p: ray_top(p, **IRONING_RAY), None),
    'Fish_Pit_TumbleShark': (lambda p: shark_top(p, **TUMBLE_SHARK), lambda p: shark_side(p, **TUMBLE_SHARK)),
    'Fish_Pit_DryerSeal': (lambda p: kelpseal_top(p, **DRYER_SEAL), lambda p: kelpseal_side(p, **DRYER_SEAL)),
    'Fish_Pit_ChalkCrab': (lambda p: coralback_top(p, **CHALK_CRAB), None),
    'Fish_Pit_PencilFish': (lambda p: bonyfish_top(p, **PENCIL_FISH), lambda p: bonyfish_side(p, **PENCIL_FISH)),
    'Fish_Pit_HopscotchSnail': (lambda p: snail_top(p, **HOPSCOTCH_SNAIL), lambda p: snail_side(p, **HOPSCOTCH_SNAIL)),
    'Fish_Pit_TruantSquid': (lambda p: squid_top(p, **TRUANT_SQUID), lambda p: squid_side(p, **TRUANT_SQUID)),
    'Fish_Pit_PrefectCuttle': (lambda p: cuttle_top(p, **PREFECT_CUTTLE), lambda p: cuttle_side(p, **PREFECT_CUTTLE)),
    'Fish_Pit_HeadmasterShark': (lambda p: shark_top(p, **HEADMASTER_SHARK), lambda p: shark_side(p, **HEADMASTER_SHARK)),
    'Fish_Pit_LollipopWhale': (lambda p: mourningwhale_top(p, **LOLLIPOP_WHALE), lambda p: mourningwhale_side(p, **LOLLIPOP_WHALE)),
    'Fish_Pit_PottingCrab': (lambda p: coralback_top(p, **POTTING_CRAB), None),
    'Fish_Pit_GreenflyJelly': (lambda p: lanternjelly_top(p, **GREENFLY_JELLY), lambda p: lanternjelly_side(p, **GREENFLY_JELLY)),
    'Fish_Pit_LadybirdSnail': (lambda p: snail_top(p, **LADYBIRD_SNAIL), lambda p: snail_side(p, **LADYBIRD_SNAIL)),
    'Fish_Pit_HawkmothSquid': (lambda p: squid_top(p, **HAWKMOTH_SQUID), lambda p: squid_side(p, **HAWKMOTH_SQUID)),
    'Fish_Pit_NightshadeCuttle': (lambda p: cuttle_top(p, **NIGHTSHADE_CUTTLE), lambda p: cuttle_side(p, **NIGHTSHADE_CUTTLE)),
    'Fish_Pit_ThornShark': (lambda p: shark_top(p, **THORN_SHARK), lambda p: shark_side(p, **THORN_SHARK)),
    'Fish_Pit_OrchidWhale': (lambda p: mourningwhale_top(p, **ORCHID_WHALE), lambda p: mourningwhale_side(p, **ORCHID_WHALE)),
    'Fish_Pit_PopcornCrab': (lambda p: coralback_top(p, **POPCORN_CRAB), None),
    'Fish_Pit_IcesJelly': (lambda p: lanternjelly_top(p, **ICES_JELLY), lambda p: lanternjelly_side(p, **ICES_JELLY)),
    'Fish_Pit_ReelSnail': (lambda p: snail_top(p, **REEL_SNAIL), lambda p: snail_side(p, **REEL_SNAIL)),
    'Fish_Pit_NewsreelSquid': (lambda p: squid_top(p, **NEWSREEL_SQUID), lambda p: squid_side(p, **NEWSREEL_SQUID)),
    'Fish_Pit_UsheretteCuttle': (lambda p: cuttle_top(p, **USHERETTE_CUTTLE), lambda p: cuttle_side(p, **USHERETTE_CUTTLE)),
    'Fish_Pit_LateShowShark': (lambda p: shark_top(p, **LATE_SHOW_SHARK), lambda p: shark_side(p, **LATE_SHOW_SHARK)),
    'Fish_Pit_SilverScreenWhale': (lambda p: mourningwhale_top(p, **SILVER_SCREEN_WHALE), lambda p: mourningwhale_side(p, **SILVER_SCREEN_WHALE)),
    'Fish_Pit_TinSoldierCrab': (lambda p: coralback_top(p, **TIN_SOLDIER_CRAB), None),
    'Fish_Pit_MarbleJelly': (lambda p: lanternjelly_top(p, **MARBLE_JELLY), lambda p: lanternjelly_side(p, **MARBLE_JELLY)),
    'Fish_Pit_SpinningTopSnail': (lambda p: snail_top(p, **SPINNING_TOP_SNAIL), lambda p: snail_side(p, **SPINNING_TOP_SNAIL)),
    'Fish_Pit_JackInTheBoxSquid': (lambda p: squid_top(p, **JACK_SQUID), lambda p: squid_side(p, **JACK_SQUID)),
    'Fish_Pit_PuppetCuttle': (lambda p: cuttle_top(p, **PUPPET_CUTTLE), lambda p: cuttle_side(p, **PUPPET_CUTTLE)),
    'Fish_Pit_NutcrackerShark': (lambda p: shark_top(p, **NUTCRACKER_SHARK), lambda p: shark_side(p, **NUTCRACKER_SHARK)),
    'Fish_Pit_TeddySeal': (lambda p: kelpseal_top(p, **TEDDY_SEAL), lambda p: kelpseal_side(p, **TEDDY_SEAL)),
    'Fish_Pit_CrustyCrab': (lambda p: coralback_top(p, **CRUSTY_CRAB), None),
    'Fish_Pit_DoughJelly': (lambda p: lanternjelly_top(p, **DOUGH_JELLY), lambda p: lanternjelly_side(p, **DOUGH_JELLY)),
    'Fish_Pit_BunSnail': (lambda p: snail_top(p, **BUN_SNAIL), lambda p: snail_side(p, **BUN_SNAIL)),
    'Fish_Pit_YeastSquid': (lambda p: squid_top(p, **YEAST_SQUID), lambda p: squid_side(p, **YEAST_SQUID)),
    'Fish_Pit_FlourCuttle': (lambda p: cuttle_top(p, **FLOUR_CUTTLE), lambda p: cuttle_side(p, **FLOUR_CUTTLE)),
    'Fish_Pit_RollingPinShark': (lambda p: shark_top(p, **ROLLING_PIN_SHARK), lambda p: shark_side(p, **ROLLING_PIN_SHARK)),
    'Fish_Pit_WeddingCakeWhale': (lambda p: mourningwhale_top(p, **WEDDING_CAKE_WHALE), lambda p: mourningwhale_side(p, **WEDDING_CAKE_WHALE)),
    'Fish_Pit_TripodCrab': (lambda p: coralback_top(p, **TRIPOD_CRAB), None),
    'Fish_Pit_FlashbulbJelly': (lambda p: lanternjelly_top(p, **FLASHBULB_JELLY), lambda p: lanternjelly_side(p, **FLASHBULB_JELLY)),
    'Fish_Pit_SepiaSnail': (lambda p: snail_top(p, **SEPIA_SNAIL), lambda p: snail_side(p, **SEPIA_SNAIL)),
    'Fish_Pit_NegativeSquid': (lambda p: squid_top(p, **NEGATIVE_SQUID), lambda p: squid_side(p, **NEGATIVE_SQUID)),
    'Fish_Pit_DarkroomCuttle': (lambda p: cuttle_top(p, **DARKROOM_CUTTLE), lambda p: cuttle_side(p, **DARKROOM_CUTTLE)),
    'Fish_Pit_ShutterShark': (lambda p: shark_top(p, **SHUTTER_SHARK), lambda p: shark_side(p, **SHUTTER_SHARK)),
    'Fish_Pit_SepiaWhale': (lambda p: mourningwhale_top(p, **SEPIA_WHALE), lambda p: mourningwhale_side(p, **SEPIA_WHALE)),
    'Fish_Pit_BellhopCrab': (lambda p: coralback_top(p, **BELLHOP_CRAB), None),
    'Fish_Pit_RoomServiceJelly': (lambda p: lanternjelly_top(p, **ROOM_SERVICE_JELLY), lambda p: lanternjelly_side(p, **ROOM_SERVICE_JELLY)),
    'Fish_Pit_DoormanSnail': (lambda p: snail_top(p, **DOORMAN_SNAIL), lambda p: snail_side(p, **DOORMAN_SNAIL)),
    'Fish_Pit_SleepwalkerSquid': (lambda p: squid_top(p, **SLEEPWALKER_SQUID), lambda p: squid_side(p, **SLEEPWALKER_SQUID)),
    'Fish_Pit_ChambermaidCuttle': (lambda p: cuttle_top(p, **CHAMBERMAID_CUTTLE), lambda p: cuttle_side(p, **CHAMBERMAID_CUTTLE)),
    'Fish_Pit_DoNotDisturbShark': (lambda p: shark_top(p, **DO_NOT_DISTURB_SHARK), lambda p: shark_side(p, **DO_NOT_DISTURB_SHARK)),
    'Fish_Pit_HoneymoonWhale': (lambda p: mourningwhale_top(p, **HONEYMOON_WHALE), lambda p: mourningwhale_side(p, **HONEYMOON_WHALE)),
    'Fish_Pit_RollerCrab': (lambda p: coralback_top(p, **ROLLER_CRAB), None),
    'Fish_Pit_DiscoBallJelly': (lambda p: lanternjelly_top(p, **DISCO_BALL_JELLY), lambda p: lanternjelly_side(p, **DISCO_BALL_JELLY)),
    'Fish_Pit_OrganistSnail': (lambda p: snail_top(p, **ORGANIST_SNAIL), lambda p: snail_side(p, **ORGANIST_SNAIL)),
    'Fish_Pit_CouplesSkateSquid': (lambda p: squid_top(p, **COUPLES_SKATE_SQUID), lambda p: squid_side(p, **COUPLES_SKATE_SQUID)),
    'Fish_Pit_SkateKeyCuttle': (lambda p: cuttle_top(p, **SKATE_KEY_CUTTLE), lambda p: cuttle_side(p, **SKATE_KEY_CUTTLE)),
    'Fish_Pit_SpeedSkateShark': (lambda p: shark_top(p, **SPEED_SKATE_SHARK), lambda p: shark_side(p, **SPEED_SKATE_SHARK)),
    'Fish_Pit_MirrorballWhale': (lambda p: mourningwhale_top(p, **MIRRORBALL_WHALE), lambda p: mourningwhale_side(p, **MIRRORBALL_WHALE)),
    'Fish_Pit_SundaeCrab': (lambda p: coralback_top(p, **SUNDAE_CRAB), None),
    'Fish_Pit_WaferJelly': (lambda p: lanternjelly_top(p, **WAFER_JELLY), lambda p: lanternjelly_side(p, **WAFER_JELLY)),
    'Fish_Pit_SprinkleSnail': (lambda p: snail_top(p, **SPRINKLE_SNAIL), lambda p: snail_side(p, **SPRINKLE_SNAIL)),
    'Fish_Pit_BrainFreezeSquid': (lambda p: squid_top(p, **BRAIN_FREEZE_SQUID), lambda p: squid_side(p, **BRAIN_FREEZE_SQUID)),
    'Fish_Pit_ScoopCuttle': (lambda p: cuttle_top(p, **SCOOP_CUTTLE), lambda p: cuttle_side(p, **SCOOP_CUTTLE)),
    'Fish_Pit_KnickerbockerShark': (lambda p: shark_top(p, **KNICKERBOCKER_SHARK), lambda p: shark_side(p, **KNICKERBOCKER_SHARK)),
    'Fish_Pit_NeapolitanWhale': (lambda p: mourningwhale_top(p, **NEAPOLITAN_WHALE), lambda p: mourningwhale_side(p, **NEAPOLITAN_WHALE)),
    'Fish_Pit_LatherCrab': (lambda p: coralback_top(p, **LATHER_CRAB), None),
    'Fish_Pit_PoleJelly': (lambda p: lanternjelly_top(p, **POLE_JELLY), lambda p: lanternjelly_side(p, **POLE_JELLY)),
    'Fish_Pit_WaxSnail': (lambda p: snail_top(p, **WAX_SNAIL), lambda p: snail_side(p, **WAX_SNAIL)),
    'Fish_Pit_StropSquid': (lambda p: squid_top(p, **STROP_SQUID), lambda p: squid_side(p, **STROP_SQUID)),
    'Fish_Pit_QuiffCuttle': (lambda p: cuttle_top(p, **QUIFF_CUTTLE), lambda p: cuttle_side(p, **QUIFF_CUTTLE)),
    'Fish_Pit_CutThroatShark': (lambda p: shark_top(p, **CUT_THROAT_SHARK), lambda p: shark_side(p, **CUT_THROAT_SHARK)),
    'Fish_Pit_HotTowelWhale': (lambda p: mourningwhale_top(p, **HOT_TOWEL_WHALE), lambda p: mourningwhale_side(p, **HOT_TOWEL_WHALE)),
    'Fish_Pit_PillCrab': (lambda p: coralback_top(p, **PILL_CRAB), None),
    'Fish_Pit_CarboyJelly': (lambda p: lanternjelly_top(p, **CARBOY_JELLY), lambda p: lanternjelly_side(p, **CARBOY_JELLY)),
    'Fish_Pit_CoughDropSnail': (lambda p: snail_top(p, **COUGH_DROP_SNAIL), lambda p: snail_side(p, **COUGH_DROP_SNAIL)),
    'Fish_Pit_LeechSquid': (lambda p: squid_top(p, **LEECH_SQUID), lambda p: squid_side(p, **LEECH_SQUID)),
    'Fish_Pit_PestleCuttle': (lambda p: cuttle_top(p, **PESTLE_CUTTLE), lambda p: cuttle_side(p, **PESTLE_CUTTLE)),
    'Fish_Pit_PoisonShark': (lambda p: shark_top(p, **POISON_SHARK), lambda p: shark_side(p, **POISON_SHARK)),
    'Fish_Pit_ApothecaryWhale': (lambda p: mourningwhale_top(p, **APOTHECARY_WHALE), lambda p: mourningwhale_side(p, **APOTHECARY_WHALE)),
    'Fish_Pit_PinCrab': (lambda p: coralback_top(p, **PIN_CRAB), None),
    'Fish_Pit_TapeJelly': (lambda p: lanternjelly_top(p, **TAPE_JELLY), lambda p: lanternjelly_side(p, **TAPE_JELLY)),
    'Fish_Pit_ThimbleSnail': (lambda p: snail_top(p, **THIMBLE_SNAIL), lambda p: snail_side(p, **THIMBLE_SNAIL)),
    'Fish_Pit_ShearsSquid': (lambda p: squid_top(p, **SHEARS_SQUID), lambda p: squid_side(p, **SHEARS_SQUID)),
    'Fish_Pit_ChalkCuttle': (lambda p: cuttle_top(p, **CHALK_CUTTLE), lambda p: cuttle_side(p, **CHALK_CUTTLE)),
    'Fish_Pit_NeedleShark': (lambda p: shark_top(p, **NEEDLE_SHARK), lambda p: shark_side(p, **NEEDLE_SHARK)),
    'Fish_Pit_BoltWhale': (lambda p: mourningwhale_top(p, **BOLT_WHALE), lambda p: mourningwhale_side(p, **BOLT_WHALE)),
    'Fish_Pit_CornetCrab': (lambda p: coralback_top(p, **CORNET_CRAB), None),
    'Fish_Pit_SheetMusicJelly': (lambda p: lanternjelly_top(p, **SHEET_MUSIC_JELLY), lambda p: lanternjelly_side(p, **SHEET_MUSIC_JELLY)),
    'Fish_Pit_BenchSnail': (lambda p: snail_top(p, **BENCH_SNAIL), lambda p: snail_side(p, **BENCH_SNAIL)),
    'Fish_Pit_BatonSquid': (lambda p: squid_top(p, **BATON_SQUID), lambda p: squid_side(p, **BATON_SQUID)),
    'Fish_Pit_CymbalCuttle': (lambda p: cuttle_top(p, **CYMBAL_CUTTLE), lambda p: cuttle_side(p, **CYMBAL_CUTTLE)),
    'Fish_Pit_TubaShark': (lambda p: shark_top(p, **TUBA_SHARK), lambda p: shark_side(p, **TUBA_SHARK)),
    'Fish_Pit_EuphoniumWhale': (lambda p: mourningwhale_top(p, **EUPHONIUM_WHALE), lambda p: mourningwhale_side(p, **EUPHONIUM_WHALE)),
    'Fish_Pit_JackCrab': (lambda p: coralback_top(p, **JACK_CRAB), None),
    'Fish_Pit_CordJelly': (lambda p: lanternjelly_top(p, **CORD_JELLY), lambda p: lanternjelly_side(p, **CORD_JELLY)),
    'Fish_Pit_BakeliteSnail': (lambda p: snail_top(p, **BAKELITE_SNAIL), lambda p: snail_side(p, **BAKELITE_SNAIL)),
    'Fish_Pit_DialSquid': (lambda p: squid_top(p, **DIAL_SQUID), lambda p: squid_side(p, **DIAL_SQUID)),
    'Fish_Pit_LampCuttle': (lambda p: cuttle_top(p, **LAMP_CUTTLE), lambda p: cuttle_side(p, **LAMP_CUTTLE)),
    'Fish_Pit_PartyLineShark': (lambda p: shark_top(p, **PARTY_LINE_SHARK), lambda p: shark_side(p, **PARTY_LINE_SHARK)),
    'Fish_Pit_TrunkCallWhale': (lambda p: mourningwhale_top(p, **TRUNK_CALL_WHALE), lambda p: mourningwhale_side(p, **TRUNK_CALL_WHALE)),
    'Fish_Pit_TypeCrab': (lambda p: coralback_top(p, **TYPE_CRAB), None),
    'Fish_Pit_InkJelly': (lambda p: lanternjelly_top(p, **INK_JELLY), lambda p: lanternjelly_side(p, **INK_JELLY)),
    'Fish_Pit_GalleySnail': (lambda p: snail_top(p, **GALLEY_SNAIL), lambda p: snail_side(p, **GALLEY_SNAIL)),
    'Fish_Pit_PressSquid': (lambda p: squid_top(p, **PRESS_SQUID), lambda p: squid_side(p, **PRESS_SQUID)),
    'Fish_Pit_ProofCuttle': (lambda p: cuttle_top(p, **PROOF_CUTTLE), lambda p: cuttle_side(p, **PROOF_CUTTLE)),
    'Fish_Pit_GuillotineShark': (lambda p: shark_top(p, **GUILLOTINE_SHARK), lambda p: shark_side(p, **GUILLOTINE_SHARK)),
    'Fish_Pit_BroadsheetWhale': (lambda p: mourningwhale_top(p, **BROADSHEET_WHALE), lambda p: mourningwhale_side(p, **BROADSHEET_WHALE)),
    'Fish_Pit_WickCrab': (lambda p: coralback_top(p, **WICK_CRAB), None),
    'Fish_Pit_DripJelly': (lambda p: lanternjelly_top(p, **DRIP_JELLY), lambda p: lanternjelly_side(p, **DRIP_JELLY)),
    'Fish_Pit_SealSnail': (lambda p: snail_top(p, **SEAL_SNAIL), lambda p: snail_side(p, **SEAL_SNAIL)),
    'Fish_Pit_MouldSquid': (lambda p: squid_top(p, **MOULD_SQUID), lambda p: squid_side(p, **MOULD_SQUID)),
    'Fish_Pit_LikenessCuttle': (lambda p: cuttle_top(p, **LIKENESS_CUTTLE), lambda p: cuttle_side(p, **LIKENESS_CUTTLE)),
    'Fish_Pit_CurtainShark': (lambda p: shark_top(p, **CURTAIN_SHARK), lambda p: shark_side(p, **CURTAIN_SHARK)),
    'Fish_Pit_EffigyWhale': (lambda p: mourningwhale_top(p, **EFFIGY_WHALE), lambda p: mourningwhale_side(p, **EFFIGY_WHALE)),
    'Fish_Pit_HydrantCrab': (lambda p: coralback_top(p, **HYDRANT_CRAB), None),
    'Fish_Pit_HelmetJelly': (lambda p: lanternjelly_top(p, **HELMET_JELLY), lambda p: lanternjelly_side(p, **HELMET_JELLY)),
    'Fish_Pit_BucketSnail': (lambda p: snail_top(p, **BUCKET_SNAIL), lambda p: snail_side(p, **BUCKET_SNAIL)),
    'Fish_Pit_HoseSquid': (lambda p: squid_top(p, **HOSE_SQUID), lambda p: squid_side(p, **HOSE_SQUID)),
    'Fish_Pit_EmberCuttle': (lambda p: cuttle_top(p, **EMBER_CUTTLE), lambda p: cuttle_side(p, **EMBER_CUTTLE)),
    'Fish_Pit_AlarmShark': (lambda p: shark_top(p, **ALARM_SHARK), lambda p: shark_side(p, **ALARM_SHARK)),
    'Fish_Pit_EngineWhale': (lambda p: mourningwhale_top(p, **ENGINE_WHALE), lambda p: mourningwhale_side(p, **ENGINE_WHALE)),
    'Fish_Pit_TicketCrab': (lambda p: coralback_top(p, **TICKET_CRAB), None),
    'Fish_Pit_LedgerSnail': (lambda p: snail_top(p, **LEDGER_SNAIL), lambda p: snail_side(p, **LEDGER_SNAIL)),
    'Fish_Pit_ThreeBallJelly': (lambda p: lanternjelly_top(p, **THREEBALL_JELLY), lambda p: lanternjelly_side(p, **THREEBALL_JELLY)),
    'Fish_Pit_GrilleEel': (lambda p: rimeserpent(p, False, **GRILLE_EEL), lambda p: rimeserpent(p, True, **GRILLE_EEL)),
    'Fish_Pit_TallowCuttle': (lambda p: cuttle_top(p, **TALLOW_CUTTLE), lambda p: cuttle_side(p, **TALLOW_CUTTLE)),
    'Fish_Pit_BrokerShark': (lambda p: shark_top(p, **BROKER_SHARK), lambda p: shark_side(p, **BROKER_SHARK)),
    'Fish_Pit_PledgeWhale': (lambda p: mourningwhale_top(p, **PLEDGE_WHALE), lambda p: mourningwhale_side(p, **PLEDGE_WHALE)),
    'Fish_Pit_TenpinCrab': (lambda p: coralback_top(p, **TENPIN_CRAB), None),
    'Fish_Pit_BallSnail': (lambda p: snail_top(p, **BALL_SNAIL), lambda p: snail_side(p, **BALL_SNAIL)),
    'Fish_Pit_ShoeJelly': (lambda p: lanternjelly_top(p, **SHOE_JELLY), lambda p: lanternjelly_side(p, **SHOE_JELLY)),
    'Fish_Pit_GutterEel': (lambda p: rimeserpent(p, False, **GUTTER_EEL), lambda p: rimeserpent(p, True, **GUTTER_EEL)),
    'Fish_Pit_ScoreCuttle': (lambda p: cuttle_top(p, **SCORE_CUTTLE), lambda p: cuttle_side(p, **SCORE_CUTTLE)),
    'Fish_Pit_StrikeShark': (lambda p: shark_top(p, **STRIKE_SHARK), lambda p: shark_side(p, **STRIKE_SHARK)),
    'Fish_Pit_PerfectGameWhale': (lambda p: mourningwhale_top(p, **PERFECTGAME_WHALE), lambda p: mourningwhale_side(p, **PERFECTGAME_WHALE)),
    'Fish_Pit_BedpanCrab': (lambda p: coralback_top(p, **BEDPAN_CRAB), None),
    'Fish_Pit_ThermometerSnail': (lambda p: snail_top(p, **THERMOMETER_SNAIL), lambda p: snail_side(p, **THERMOMETER_SNAIL)),
    'Fish_Pit_BandageJelly': (lambda p: lanternjelly_top(p, **BANDAGE_JELLY), lambda p: lanternjelly_side(p, **BANDAGE_JELLY)),
    'Fish_Pit_DripEel': (lambda p: rimeserpent(p, False, **DRIP_EEL), lambda p: rimeserpent(p, True, **DRIP_EEL)),
    'Fish_Pit_StarchCuttle': (lambda p: cuttle_top(p, **STARCH_CUTTLE), lambda p: cuttle_side(p, **STARCH_CUTTLE)),
    'Fish_Pit_NightSisterShark': (lambda p: shark_top(p, **NIGHTSISTER_SHARK), lambda p: shark_side(p, **NIGHTSISTER_SHARK)),
    'Fish_Pit_LinenWhale': (lambda p: mourningwhale_top(p, **LINEN_WHALE), lambda p: mourningwhale_side(p, **LINEN_WHALE)),
    'Fish_Pit_BarometerCrab': (lambda p: coralback_top(p, **BAROMETER_CRAB), None),
    'Fish_Pit_RainGaugeSnail': (lambda p: snail_top(p, **RAINGAUGE_SNAIL), lambda p: snail_side(p, **RAINGAUGE_SNAIL)),
    'Fish_Pit_WindsockJelly': (lambda p: lanternjelly_top(p, **WINDSOCK_JELLY), lambda p: lanternjelly_side(p, **WINDSOCK_JELLY)),
    'Fish_Pit_IsobarEel': (lambda p: rimeserpent(p, False, **ISOBAR_EEL), lambda p: rimeserpent(p, True, **ISOBAR_EEL)),
    'Fish_Pit_CloudCuttle': (lambda p: cuttle_top(p, **CLOUD_CUTTLE), lambda p: cuttle_side(p, **CLOUD_CUTTLE)),
    'Fish_Pit_SquallShark': (lambda p: shark_top(p, **SQUALL_SHARK), lambda p: shark_side(p, **SQUALL_SHARK)),
    'Fish_Pit_RainbowWhale': (lambda p: mourningwhale_top(p, **RAINBOW_WHALE), lambda p: mourningwhale_side(p, **RAINBOW_WHALE)),
    'Fish_Pit_StampCrab': (lambda p: coralback_top(p, **STAMP_CRAB), None),
    'Fish_Pit_BallotSnail': (lambda p: snail_top(p, **BALLOT_SNAIL), lambda p: snail_side(p, **BALLOT_SNAIL)),
    'Fish_Pit_BuntingJelly': (lambda p: lanternjelly_top(p, **BUNTING_JELLY), lambda p: lanternjelly_side(p, **BUNTING_JELLY)),
    'Fish_Pit_RibbonEel': (lambda p: rimeserpent(p, False, **RIBBON_EEL), lambda p: rimeserpent(p, True, **RIBBON_EEL)),
    'Fish_Pit_MinuteCuttle': (lambda p: cuttle_top(p, **MINUTE_CUTTLE), lambda p: cuttle_side(p, **MINUTE_CUTTLE)),
    'Fish_Pit_MayorShark': (lambda p: shark_top(p, **MAYOR_SHARK), lambda p: shark_side(p, **MAYOR_SHARK)),
    'Fish_Pit_ChainOfOfficeWhale': (lambda p: mourningwhale_top(p, **CHAINOFOFFICE_WHALE), lambda p: mourningwhale_side(p, **CHAINOFOFFICE_WHALE)),
    'Fish_Pit_SpannerCrab': (lambda p: coralback_top(p, **SPANNER_CRAB), None),
    'Fish_Pit_SumpSnail': (lambda p: snail_top(p, **SUMP_SNAIL), lambda p: snail_side(p, **SUMP_SNAIL)),
    'Fish_Pit_InnerTubeJelly': (lambda p: lanternjelly_top(p, **INNERTUBE_JELLY), lambda p: lanternjelly_side(p, **INNERTUBE_JELLY)),
    'Fish_Pit_DipstickEel': (lambda p: rimeserpent(p, False, **DIPSTICK_EEL), lambda p: rimeserpent(p, True, **DIPSTICK_EEL)),
    'Fish_Pit_GoggleCuttle': (lambda p: cuttle_top(p, **GOGGLE_CUTTLE), lambda p: cuttle_side(p, **GOGGLE_CUTTLE)),
    'Fish_Pit_TowTruckShark': (lambda p: shark_top(p, **TOWTRUCK_SHARK), lambda p: shark_side(p, **TOWTRUCK_SHARK)),
    'Fish_Pit_CharabancWhale': (lambda p: mourningwhale_top(p, **CHARABANC_WHALE), lambda p: mourningwhale_side(p, **CHARABANC_WHALE)),
    'Fish_Pit_CaulkingCrab': (lambda p: coralback_top(p, **CAULKING_CRAB), None),
    'Fish_Pit_TarSnail': (lambda p: snail_top(p, **TAR_SNAIL), lambda p: snail_side(p, **TAR_SNAIL)),
    'Fish_Pit_SailJelly': (lambda p: lanternjelly_top(p, **SAIL_JELLY), lambda p: lanternjelly_side(p, **SAIL_JELLY)),
    'Fish_Pit_KeelEel': (lambda p: rimeserpent(p, False, **KEEL_EEL), lambda p: rimeserpent(p, True, **KEEL_EEL)),
    'Fish_Pit_PlumbLineCuttle': (lambda p: cuttle_top(p, **PLUMBLINE_CUTTLE), lambda p: cuttle_side(p, **PLUMBLINE_CUTTLE)),
    'Fish_Pit_AdzeShark': (lambda p: shark_top(p, **ADZE_SHARK), lambda p: shark_side(p, **ADZE_SHARK)),
    'Fish_Pit_FigureheadWhale': (lambda p: mourningwhale_top(p, **FIGUREHEAD_WHALE), lambda p: mourningwhale_side(p, **FIGUREHEAD_WHALE)),
    'Fish_Pit_MillstoneCrab': (lambda p: coralback_top(p, **MILLSTONE_CRAB), None),
    'Fish_Pit_SackSnail': (lambda p: snail_top(p, **SACK_SNAIL), lambda p: snail_side(p, **SACK_SNAIL)),
    'Fish_Pit_ChaffJelly': (lambda p: lanternjelly_top(p, **CHAFF_JELLY), lambda p: lanternjelly_side(p, **CHAFF_JELLY)),
    'Fish_Pit_MillraceEel': (lambda p: rimeserpent(p, False, **MILLRACE_EEL), lambda p: rimeserpent(p, True, **MILLRACE_EEL)),
    'Fish_Pit_HopperCuttle': (lambda p: cuttle_top(p, **HOPPER_CUTTLE), lambda p: cuttle_side(p, **HOPPER_CUTTLE)),
    'Fish_Pit_SluiceShark': (lambda p: shark_top(p, **SLUICE_SHARK), lambda p: shark_side(p, **SLUICE_SHARK)),
    'Fish_Pit_WaterwheelWhale': (lambda p: mourningwhale_top(p, **WATERWHEEL_WHALE), lambda p: mourningwhale_side(p, **WATERWHEEL_WHALE)),
    'Fish_Pit_ClayCrab': (lambda p: coralback_top(p, **CLAY_CRAB), None),
    'Fish_Pit_GlazeSnail': (lambda p: snail_top(p, **GLAZE_SNAIL), lambda p: snail_side(p, **GLAZE_SNAIL)),
    'Fish_Pit_SlipJelly': (lambda p: lanternjelly_top(p, **SLIP_JELLY), lambda p: lanternjelly_side(p, **SLIP_JELLY)),
    'Fish_Pit_ThrowingEel': (lambda p: rimeserpent(p, False, **THROWING_EEL), lambda p: rimeserpent(p, True, **THROWING_EEL)),
    'Fish_Pit_SaggerCuttle': (lambda p: cuttle_top(p, **SAGGER_CUTTLE), lambda p: cuttle_side(p, **SAGGER_CUTTLE)),
    'Fish_Pit_KilnShark': (lambda p: shark_top(p, **KILN_SHARK), lambda p: shark_side(p, **KILN_SHARK)),
    'Fish_Pit_BottleKilnWhale': (lambda p: mourningwhale_top(p, **BOTTLEKILN_WHALE), lambda p: mourningwhale_side(p, **BOTTLEKILN_WHALE)),
    'Fish_Pit_AnvilCrab': (lambda p: coralback_top(p, **ANVIL_CRAB), None),
    'Fish_Pit_BellowsJelly': (lambda p: lanternjelly_top(p, **BELLOWS_JELLY), lambda p: lanternjelly_side(p, **BELLOWS_JELLY)),
    'Fish_Pit_HorseshoeSnail': (lambda p: snail_top(p, **HORSESHOE_SNAIL), lambda p: snail_side(p, **HORSESHOE_SNAIL)),
    'Fish_Pit_TongsEel': (lambda p: rimeserpent(p, False, **TONGS_EEL), lambda p: rimeserpent(p, True, **TONGS_EEL)),
    'Fish_Pit_QuenchCuttle': (lambda p: cuttle_top(p, **QUENCH_CUTTLE), lambda p: cuttle_side(p, **QUENCH_CUTTLE)),
    'Fish_Pit_FarrierShark': (lambda p: shark_top(p, **FARRIER_SHARK), lambda p: shark_side(p, **FARRIER_SHARK)),
    'Fish_Pit_ShireWhale': (lambda p: mourningwhale_top(p, **SHIRE_WHALE), lambda p: mourningwhale_side(p, **SHIRE_WHALE)),
    'Fish_Pit_CaskCrab': (lambda p: coralback_top(p, **CASK_CRAB), None),
    'Fish_Pit_FrothJelly': (lambda p: lanternjelly_top(p, **FROTH_JELLY), lambda p: lanternjelly_side(p, **FROTH_JELLY)),
    'Fish_Pit_MaltSnail': (lambda p: snail_top(p, **MALT_SNAIL), lambda p: snail_side(p, **MALT_SNAIL)),
    'Fish_Pit_BungEel': (lambda p: rimeserpent(p, False, **BUNG_EEL), lambda p: rimeserpent(p, True, **BUNG_EEL)),
    'Fish_Pit_CopperCuttle': (lambda p: cuttle_top(p, **COPPER_CUTTLE), lambda p: cuttle_side(p, **COPPER_CUTTLE)),
    'Fish_Pit_DraymanShark': (lambda p: shark_top(p, **DRAYMAN_SHARK), lambda p: shark_side(p, **DRAYMAN_SHARK)),
    'Fish_Pit_VatWhale': (lambda p: mourningwhale_top(p, **VAT_WHALE), lambda p: mourningwhale_side(p, **VAT_WHALE)),
    'Fish_Pit_ChurnCrab': (lambda p: coralback_top(p, **CHURN_CRAB), None),
    'Fish_Pit_CreamJelly': (lambda p: lanternjelly_top(p, **CREAM_JELLY), lambda p: lanternjelly_side(p, **CREAM_JELLY)),
    'Fish_Pit_CurdSnail': (lambda p: snail_top(p, **CURD_SNAIL), lambda p: snail_side(p, **CURD_SNAIL)),
    'Fish_Pit_WheyEel': (lambda p: rimeserpent(p, False, **WHEY_EEL), lambda p: rimeserpent(p, True, **WHEY_EEL)),
    'Fish_Pit_ButterCuttle': (lambda p: cuttle_top(p, **BUTTER_CUTTLE), lambda p: cuttle_side(p, **BUTTER_CUTTLE)),
    'Fish_Pit_MilkmaidShark': (lambda p: shark_top(p, **MILKMAID_SHARK), lambda p: shark_side(p, **MILKMAID_SHARK)),
    'Fish_Pit_HerdWhale': (lambda p: mourningwhale_top(p, **HERD_WHALE), lambda p: mourningwhale_side(p, **HERD_WHALE)),
    'Fish_Pit_HempCrab': (lambda p: coralback_top(p, **HEMP_CRAB), None),
    'Fish_Pit_TwineJelly': (lambda p: lanternjelly_top(p, **TWINE_JELLY), lambda p: lanternjelly_side(p, **TWINE_JELLY)),
    'Fish_Pit_OakumSnail': (lambda p: snail_top(p, **OAKUM_SNAIL), lambda p: snail_side(p, **OAKUM_SNAIL)),
    'Fish_Pit_HawserEel': (lambda p: rimeserpent(p, False, **HAWSER_EEL), lambda p: rimeserpent(p, True, **HAWSER_EEL)),
    'Fish_Pit_KnotCuttle': (lambda p: cuttle_top(p, **KNOT_CUTTLE), lambda p: cuttle_side(p, **KNOT_CUTTLE)),
    'Fish_Pit_RopemakerShark': (lambda p: shark_top(p, **ROPEMAKER_SHARK), lambda p: shark_side(p, **ROPEMAKER_SHARK)),
    'Fish_Pit_BellWhale': (lambda p: mourningwhale_top(p, **BELL_WHALE), lambda p: mourningwhale_side(p, **BELL_WHALE)),
    'Fish_Pit_CombCrab': (lambda p: coralback_top(p, **COMB_CRAB), None),
    'Fish_Pit_SmokeJelly': (lambda p: lanternjelly_top(p, **SMOKE_JELLY), lambda p: lanternjelly_side(p, **SMOKE_JELLY)),
    'Fish_Pit_PropolisSnail': (lambda p: snail_top(p, **PROPOLIS_SNAIL), lambda p: snail_side(p, **PROPOLIS_SNAIL)),
    'Fish_Pit_DroneEel': (lambda p: rimeserpent(p, False, **DRONE_EEL), lambda p: rimeserpent(p, True, **DRONE_EEL)),
    'Fish_Pit_SwarmCuttle': (lambda p: cuttle_top(p, **SWARM_CUTTLE), lambda p: cuttle_side(p, **SWARM_CUTTLE)),
    'Fish_Pit_QueenShark': (lambda p: shark_top(p, **QUEEN_SHARK), lambda p: shark_side(p, **QUEEN_SHARK)),
    'Fish_Pit_HiveWhale': (lambda p: mourningwhale_top(p, **HIVE_WHALE), lambda p: mourningwhale_side(p, **HIVE_WHALE)),
    'Fish_Pit_WindlassCrab': (lambda p: coralback_top(p, **WINDLASS_CRAB), None),
    'Fish_Pit_SluiceJelly': (lambda p: lanternjelly_top(p, **SLUICE_JELLY), lambda p: lanternjelly_side(p, **SLUICE_JELLY)),
    'Fish_Pit_PuddleSnail': (lambda p: snail_top(p, **PUDDLE_SNAIL), lambda p: snail_side(p, **PUDDLE_SNAIL)),
    'Fish_Pit_LeggerEel': (lambda p: rimeserpent(p, False, **LEGGER_EEL), lambda p: rimeserpent(p, True, **LEGGER_EEL)),
    'Fish_Pit_TillerCuttle': (lambda p: cuttle_top(p, **TILLER_CUTTLE), lambda p: cuttle_side(p, **TILLER_CUTTLE)),
    'Fish_Pit_PaddleShark': (lambda p: shark_top(p, **PADDLE_SHARK), lambda p: shark_side(p, **PADDLE_SHARK)),
    'Fish_Pit_PaintedWhale': (lambda p: mourningwhale_top(p, **PAINTED_WHALE), lambda p: mourningwhale_side(p, **PAINTED_WHALE)),
    'Fish_Pit_GritCrab': (lambda p: coralback_top(p, **GRIT_CRAB), None),
    'Fish_Pit_DownJelly': (lambda p: lanternjelly_top(p, **DOWN_JELLY), lambda p: lanternjelly_side(p, **DOWN_JELLY)),
    'Fish_Pit_RingSnail': (lambda p: snail_top(p, **RING_SNAIL), lambda p: snail_side(p, **RING_SNAIL)),
    'Fish_Pit_CooingEel': (lambda p: rimeserpent(p, False, **COOING_EEL), lambda p: rimeserpent(p, True, **COOING_EEL)),
    'Fish_Pit_BasketCuttle': (lambda p: cuttle_top(p, **BASKET_CUTTLE), lambda p: cuttle_side(p, **BASKET_CUTTLE)),
    'Fish_Pit_PeregrineShark': (lambda p: shark_top(p, **PEREGRINE_SHARK), lambda p: shark_side(p, **PEREGRINE_SHARK)),
    'Fish_Pit_HomingWhale': (lambda p: mourningwhale_top(p, **HOMING_WHALE), lambda p: mourningwhale_side(p, **HOMING_WHALE)),
}

_BEST = []
def bestiary():
    # the art overhaul (Bestiary.py): a creature drawn there wins over its old drawing here
    if not _BEST:
        try:
            import Bestiary
            _BEST.append(Bestiary)
        except ImportError:
            _BEST.append(None)
    return _BEST[0]

def render(name):
    b = bestiary()
    if b is not None and name in b.UNIQUE:
        top, side = b.UNIQUE[name]
        k = b.SCALE.get(name, SCALE.get(name, 0.46))
    else:
        top, side = ALL[name]
        k = SCALE.get(name, 0.46)
    if side is not None:
        p = Pic(k); side(p); east = p.done()
    if top is not None:
        p = Pic(k); top(p); south = p.done()
    else:
        south = east.rotate(-90)         # no view from above: the side view, head down
    if side is None:
        east = south.rotate(90)
    north = ImageOps.flip(south)
    for v, im in (('east', east), ('south', south), ('north', north)):
        im.save(ANIMAL + name + '_' + v + '.png')
    east.resize((128, 128), Image.LANCZOS).save(ITEM + name + '.png')
    return east, south, north

def sheet(names, out):
    s = Image.new('RGBA', (224 * 3, 224 * len(names)), (38, 52, 62, 255))
    for i, n in enumerate(names):
        for j, im in enumerate(render(n)):
            s.alpha_composite(im, (224 * j, 224 * i))
    s.save(out)

if __name__ == '__main__':
    args = sys.argv[1:]
    out = None
    if args and args[0] == 'sheet':
        out = args[1]; args = args[2:]
    names = args or list(ALL)
    if out: sheet(names, out)
    else:
        for n in names: render(n)
