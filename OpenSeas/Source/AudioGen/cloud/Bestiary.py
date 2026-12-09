# The art overhaul (from 9 Dec): every creature its own drawing, not a recolour of a shared body. CreatureArt.render
# looks here first: UNIQUE[defName] = (top, side) like ALL, and anything not in UNIQUE still uses the old drawing.
# Same look as before (flat colour, dark outline, light from the upper left), same views (side = head right, east;
# top = head down, south). Design/ArtOverhaul.md says which creatures are done and which are next.
#
# The builders here are general, but every creature below has its own shape: its own body outline, fins, tail,
# mouth, eyes and markings, taken from its description. Patterns are drawn in body coordinates with M(t, v): t from 0
# (tail end) to 1 (snout), v from -1 (back, or left side from above) to 1 (belly, or right side), so the same
# pattern code works in both views.
import math
from CreatureArt import C, lit, dim, ell, tube, path, taper, spindle, turn, move, flipx, swapxy, hump, Pic, OL, W

UNIQUE = {}
SCALE = {}

def reg(name, top, side, scale=None):
    UNIQUE[name] = (top, side)
    if scale: SCALE[name] = scale

def mix(a, b, k):
    return tuple(int(a[i] + (b[i] - a[i]) * k) for i in range(3)) + (a[3],)

# ======================================================================== bony fish
class Body:
    # the outline of a fish's body: x0 (tail end) to x1 (snout); top(t) and bot(t) how far above and below the middle
    # line (side view), wide(t) how far to each side (top view); t = 0 at the tail end, 1 at the snout
    def __init__(self, x0, x1, top, bot, wide, dy=None):
        self.x0, self.x1, self.top, self.bot, self.wide = x0, x1, top, bot, wide
        self.dy = dy or (lambda t: 0.0)
    def x(self, t): return self.x0 + (self.x1 - self.x0) * t
    def side_pts(self, n=70):
        up = [(self.x(i / float(n - 1)), self.dy(i / float(n - 1)) - self.top(i / float(n - 1))) for i in range(n)]
        dn = [(self.x(i / float(n - 1)), self.dy(i / float(n - 1)) + self.bot(i / float(n - 1))) for i in range(n)]
        return up + dn[::-1]
    def top_pts(self, n=70):
        l = [(-self.wide(i / float(n - 1)), self.x(i / float(n - 1))) for i in range(n)]
        r = [(self.wide(i / float(n - 1)), self.x(i / float(n - 1))) for i in range(n)]
        return l + r[::-1]
    def M(self, side):
        # body coordinates to picture coordinates
        if side:
            def f(t, v):
                t = min(1.0, max(0.0, t))
                a, b = -self.top(t), self.bot(t)
                return (self.x(t), self.dy(t) + a + (b - a) * (v + 1) / 2.0)
        else:
            def f(t, v):
                t = min(1.0, max(0.0, t))
                return (self.wide(t) * v, self.x(t))
        return f
    def edge(self, side, t, which):
        # a point on the back ('top'), belly ('bot') or, from above, left/right edge
        M = self.M(side)
        return M(t, -1 if which in ('top', 'left') else 1)

def blob(t, peak=0.55, front=0.6, back=1.0):
    # a smooth 0..1 profile with its fullest point at peak
    if t < peak: return math.sin((t / peak) * math.pi / 2) ** back
    return math.cos(((t - peak) / (1 - peak)) * math.pi / 2) ** front

def caudal(p, side, B, kind, col, size=1.0, rim=0.05):
    # the tail fin at the tail end of the body (t = 0)
    if side:
        bx, by = B.x(0.0), B.dy(0.0)
        h = 0.34 * size; L = 0.34 * size
        x = bx + 0.06
        if kind == 'fork':
            pts = [(x, by - 0.05), (bx - L, by - h), (bx - L * 0.55, by), (bx - L, by + h), (x, by + 0.05)]
        elif kind == 'lunate':
            pts = [(x, by - 0.04)] + [(bx - L * 0.9 - 0.12 * math.sin(a), by - h * math.cos(a)) for a in [i * math.pi / 10 for i in range(0, 11)]] + [(x, by + 0.04)]
            pts = [(x, by - 0.04), (bx - L, by - h * 1.1), (bx - L * 0.7, by - h * 0.4), (bx - L * 0.62, by), (bx - L * 0.7, by + h * 0.4), (bx - L, by + h * 1.1), (x, by + 0.04)]
        elif kind == 'round':
            pts = [(x, by - 0.05)] + ell(bx - L * 0.45, by, L * 0.55, h * 0.75, 0, 24, math.pi * 0.55, math.pi * 1.45) + [(x, by + 0.05)]
        elif kind == 'fan':
            pts = [(x, by - 0.04)] + [(bx - L * 0.95 * math.cos(a), by + h * 1.1 * math.sin(a)) for a in [-1.0 + i * 0.1 for i in range(21)]] + [(x, by + 0.04)]
        elif kind == 'trunc':
            pts = [(x, by - 0.05), (bx - L * 0.7, by - h * 0.8), (bx - L * 0.75, by + h * 0.8), (x, by + 0.05)]
        elif kind == 'point':
            pts = [(x, by - 0.06), (bx - L * 1.1, by), (x, by + 0.06)]
        elif kind == 'thread':
            p.part(tube(path(lambda u: (bx + 0.02 - L * 1.5 * u, by + 0.04 * math.sin(u * 5)), 20), taper(20, 0.03, 0.006)), col, rim=0.05)
            return
        elif kind == 'lyre':
            pts = [(x, by - 0.05), (bx - L * 1.2, by - h * 1.3), (bx - L * 0.6, by - h * 0.3), (bx - L * 0.4, by), (bx - L * 0.6, by + h * 0.3), (bx - L * 1.2, by + h * 1.3), (x, by + 0.05)]
        else:
            pts = [(x, by - 0.05), (bx - L, by - h), (bx - L * 0.55, by), (bx - L, by + h), (x, by + 0.05)]
        p.part(pts, col, rim=rim)
    else:
        by = B.x(0.0)
        w = 0.1 * size; L = 0.3 * size
        if kind == 'thread':
            p.part(tube(path(lambda u: (0.02 * math.sin(u * 5), by + 0.02 - L * 1.5 * u), 20), taper(20, 0.025, 0.006)), col, rim=0.05)
            return
        if kind in ('round', 'fan'):
            pts = [(-0.03, by + 0.05)] + [(w * 1.3 * math.sin(a), by - L * 0.9 * math.cos(a)) for a in [-1.2 + i * 0.12 for i in range(21)]] + [(0.03, by + 0.05)]
        elif kind == 'point':
            pts = [(-0.04, by + 0.05), (0, by - L), (0.04, by + 0.05)]
        else:
            pts = [(-0.03, by + 0.05), (-w * 1.5, by - L), (0, by - L * 0.7), (w * 1.5, by - L), (0.03, by + 0.05)]
        p.part(pts, col, rim=rim)

def dorsal(p, side, B, t0, t1, h, col, kind='sail', where='top', spines=None, rim=0.05):
    # a fin along the back (or belly, where='bot') from t0 to t1, h high; kinds: sail, tri, spiny, low, flag
    if not side: return
    M = B.M(True)
    v = -1 if where == 'top' else 1
    a, b = M(t0, v), M(t1, v)
    up = -1 if where == 'top' else 1
    n = 16
    out = []
    for i in range(n + 1):
        u = i / float(n)
        x, y = M(t0 + (t1 - t0) * u, v)
        if kind == 'tri': k = (u / 0.35) if u < 0.35 else (1 - u) / 0.65
        elif kind == 'flag': k = 1.0 if u < 0.15 else max(0.0, 1 - (u - 0.15) / 0.85) ** 0.5
        elif kind == 'low': k = 0.5 + 0.5 * math.sin(u * math.pi)
        elif kind == 'spiny': k = (0.55 + 0.45 * abs(math.sin(u * math.pi * 4))) * math.sin(u * math.pi) ** 0.3
        else: k = math.sin(u * math.pi) ** 0.6
        out.append((x - 0.04 * h * k * (1 if where == 'top' else -1) * 0, y + up * h * k))
    pts = [a] + out + [b]
    p.part(pts, col, rim=rim)
    if spines:
        for i in range(1, n, 2):
            u = i / float(n)
            x, y = M(t0 + (t1 - t0) * u, v)
            yy = out[i][1]
            p.line([(x, y), (x - 0.01, yy)], spines, 3)

def side_fin(p, side, B, t, size, col, angle=0.5, kind='oval', rim=0.05):
    # a pectoral fin: from the side a fin lying back along the flank, from above a pair spread to the sides
    if side:
        M = B.M(True)
        x, y = M(t, 0.15)
        if kind == 'wing':
            pts = [(x, y - 0.03), (x - size * 1.6, y - size * 0.5), (x - size * 1.9, y + size * 0.1), (x - size * 0.4, y + 0.03)]
        elif kind == 'stalk':
            p.part(tube([(x, y), (x - size * 0.4, y + size * 0.5)], [0.03, 0.025]), col, rim=rim)
            p.part(ell(x - size * 0.55, y + size * 0.75, size * 0.25, size * 0.14, 1.0), col, rim=rim)
            return
        else:
            pts = ell(x - size * 0.6, y + size * 0.15, size * 0.7, size * 0.3, angle)
        p.part(pts, col, rim=rim)
    else:
        y = B.x(t)
        for s in (-1, 1):
            w = B.wide(t)
            if kind == 'wing':
                pts = [(s * w * 0.8, y + 0.05), (s * (w + size * 1.1), y - size * 0.3), (s * (w + size * 1.25), y - size * 0.9), (s * (w + size * 0.5), y - size * 0.75), (s * w * 0.8, y - 0.08)]
            elif kind == 'stalk':
                p.part(tube([(s * w, y), (s * (w + size * 0.6), y - size * 0.2)], [0.03, 0.025]), col, rim=rim)
                p.part(ell(s * (w + size * 0.8), y - size * 0.35, size * 0.22, size * 0.14, s * 0.6), col, rim=rim)
                continue
            else:
                pts = ell(s * (w + size * 0.45), y - size * 0.25, size * 0.55, size * 0.22, s * -0.6)
            p.part(pts, col, rim=rim)

def fisheye(p, side, B, t, v, r, iris=(10, 10, 14, 255), white=True, glow=None):
    if side:
        x, y = B.M(True)(t, v)
        p.eye(x, y, r, iris, white)
        if glow: p.shine(x, y, r * 0.5, glow)
    else:
        y = B.x(t)
        for s in (-1, 1):
            w = B.wide(t)
            p.eye(s * w * 0.75, y, r * 0.85, iris, white)
            if glow: p.shine(s * w * 0.75, y, r * 0.4, glow)

def teeth(p, B, t0, t1, v, n, length, col=(246, 244, 232, 255), up=True, w=4):
    M = B.M(True)
    for i in range(n):
        x, y = M(t0 + (t1 - t0) * (i + 0.5) / n, v)
        p.line([(x, y), (x + 0.005, y + (-length if up else length))], col, w)

def make(name, draw, scale=None):
    # draw(p, side) makes both views
    reg(name, lambda p: draw(p, False), lambda p: draw(p, True), scale)

# ------------------------------------------------------------------ round A (9 Dec): the first bony fish
def barreleye(p, side):
    # a dark, deep-bodied little fish with a big clear dome over its head, two green tube eyes inside it looking up,
    # big wing-like pectoral fins and a small fork tail
    skin, fin = C('2a2a34'), C('3a3a48')
    B = Body(-0.64, 0.66, lambda t: 0.2 * blob(t, 0.45) + 0.03, lambda t: 0.24 * blob(t, 0.5) + 0.03,
             lambda t: 0.15 * blob(t, 0.5) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.8)
    dorsal(p, side, B, 0.1, 0.24, 0.12, fin, 'tri')
    dorsal(p, side, B, 0.12, 0.3, 0.1, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.55, 0.22, fin, kind='wing')
    def deco(d, p):
        M = B.M(side)
        for t in (0.25, 0.4, 0.55):
            p.line([M(t, -0.6), M(t, 0.6)], dim(skin, 0.25), 4, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part(ell(0.46, -0.24, 0.26, 0.2), C('c8f0ec', 90), rim=0.02)
        for x in (0.4, 0.54):
            p.part(tube([(x, -0.12), (x + 0.01, -0.3)], [0.04, 0.05]), C('48d878'), rim=0.05)
            p.shine(x + 0.01, -0.32, 0.03, C('9affb0'))
        p.line(path(lambda u: (0.24 + 0.46 * u, -0.24 - 0.2 * math.sin(u * math.pi)), 20), C('f0ffff', 200), 3)
        p.dot(0.66, 0.06, 0.02, OL)
    else:
        p.part(ell(0, 0.48, 0.15, 0.22), C('c8f0ec', 90), rim=0.02)
        for s in (-1, 1):
            p.part(ell(s * 0.05, 0.46, 0.035, 0.05), C('48d878'), rim=0.05)
            p.shine(s * 0.05, 0.46, 0.022, C('9affb0'))
make('Fish_Pit_Barreleye', barreleye)

def coelacanth(p, side):
    # a heavy steel-blue fish dotted white, with lobed fins on fleshy stalks like little legs and a three-lobed tail
    # with a little extra tuft in the middle
    skin, fin = C('3a5a7a'), C('2e4a66')
    B = Body(-0.6, 0.8, lambda t: 0.2 * blob(t, 0.5, 0.8) + 0.04, lambda t: 0.22 * blob(t, 0.5, 0.8) + 0.04,
             lambda t: 0.16 * blob(t, 0.5) + 0.03)
    if side:
        bx = B.x(0)
        p.part([(bx + 0.06, -0.06), (bx - 0.2, -0.3), (bx - 0.24, -0.02), (bx - 0.2, 0.3), (bx + 0.06, 0.06)], fin, rim=0.05)
        p.part(tube([(bx, 0), (bx - 0.32, 0)], [0.04, 0.03]), fin, rim=0.05)
        p.part(ell(bx - 0.36, 0, 0.06, 0.05), fin, rim=0.05)
        for t, v in ((0.25, -1), (0.42, -1), (0.2, 1), (0.6, 1)):
            x, y = B.M(True)(t, v)
            d = -1 if v < 0 else 1
            p.part(tube([(x, y), (x - 0.06, y + d * 0.14)], [0.035, 0.03]), fin, rim=0.05)
            p.part(ell(x - 0.12, y + d * 0.2, 0.08, 0.045, -0.5 * d), fin, rim=0.05)
        side_fin(p, side, B, 0.7, 0.22, fin, kind='stalk')
    else:
        caudal(p, side, B, 'fan', fin, 0.9)
        side_fin(p, side, B, 0.68, 0.2, fin, kind='stalk')
        side_fin(p, side, B, 0.4, 0.16, fin, kind='stalk')
    def deco(d, p):
        M = B.M(side)
        import random
        r = random.Random(7)
        for i in range(26):
            x, y = M(r.uniform(0.08, 0.92), r.uniform(-0.8, 0.8))
            p.dot(x, y, r.uniform(0.012, 0.026), (236, 240, 240, 255), d)
        for t in (0.3, 0.5, 0.7):
            pts = [M(t + 0.04 * math.sin(v * 3), v) for v in [i / 6.0 - 1 for i in range(13)]]
            p.line(pts, dim(skin, 0.22), 3, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.line([(0.62, -0.18), (0.66, 0.0), (0.6, 0.2)], dim(skin, 0.35), 5)
        p.line([(0.72, 0.08), (0.84, 0.06)], OL, 4)
    fisheye(p, side, B, 0.86, -0.25, 0.05, C('d0e070'))
make('Fish_Pit_Coelacanth', coelacanth)

def deepangler(p, side):
    # a black, round, nearly all-mouth anglerfish: a huge upturned jaw of needle teeth, a tiny eye, little ragged
    # fins, and a rod with a glowing bulb over its head
    skin, fin = C('1a1618'), C('2a2224')
    B = Body(-0.5, 0.62, lambda t: 0.36 * blob(t, 0.6, 0.5) + 0.03, lambda t: 0.4 * blob(t, 0.55, 0.4) + 0.03,
             lambda t: 0.3 * blob(t, 0.6, 0.5) + 0.03)
    caudal(p, side, B, 'round', fin, 0.65)
    dorsal(p, side, B, 0.08, 0.3, 0.1, fin, 'low')
    side_fin(p, side, B, 0.42, 0.14, fin)
    def deco(d, p):
        M = B.M(side)
        import random
        r = random.Random(3)
        for i in range(14):
            x, y = M(r.uniform(0.1, 0.85), r.uniform(-0.8, 0.8))
            p.dot(x, y, 0.01, (60, 50, 56, 255), d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.3, 0.04), (0.66, -0.08), (0.62, 0.36), (0.3, 0.3)], C('3a1418'), rim=0.02)
        for i in range(8):
            x = 0.34 + i * 0.04
            p.line([(x, 0.3 - i * 0.012), (x + 0.01, 0.16 - i * 0.012)], (246, 244, 232, 255), 4)
            p.line([(x + 0.02, -0.04 - i * 0.004), (x + 0.03, 0.08 - i * 0.004)], (246, 244, 232, 255), 3)
        pts = path(lambda u: (0.2 + 0.5 * u, -0.36 - 0.36 * math.sin(u * 2.6)), 24)
        p.line(pts, C('3a3034'), 5)
        p.part(ell(pts[-1][0], pts[-1][1] + 0.05, 0.05, 0.06), C('a0ffe0', 220), rim=0.05)
        p.shine(pts[-1][0], pts[-1][1] + 0.05, 0.04, C('a0ffe0'))
        p.dot(0.22, -0.16, 0.022, C('c0d0c0'), ol=OL)
    else:
        p.part(ell(0, 0.5, 0.24, 0.12), C('3a1418'), rim=0.02)
        for i in range(9):
            x = -0.2 + i * 0.05
            p.line([(x, 0.5), (x * 1.05, 0.6)], (246, 244, 232, 255), 4)
        p.line([(0, 0.3), (0.02, 0.62), (0, 0.84)], C('3a3034'), 5)
        p.shine(0, 0.86, 0.045, C('a0ffe0'))
        for s in (-1, 1): p.dot(s * 0.12, 0.3, 0.02, C('c0d0c0'), ol=OL)
make('Fish_Pit_DeepAngler', deepangler, 0.5)

def goliathgrouper(p, side):
    # a vast, heavy, brown-mottled grouper: a broad head with thick lips and a sullen down-turned mouth, small eyes,
    # rounded fins and a round tail, all mottled with dark blotches
    skin, fin = C('7a6448'), C('5a4630')
    B = Body(-0.6, 0.8, lambda t: 0.27 * blob(t, 0.55, 0.5) + 0.05, lambda t: 0.3 * blob(t, 0.5, 0.4) + 0.05,
             lambda t: 0.24 * blob(t, 0.6, 0.4) + 0.04)
    caudal(p, side, B, 'round', fin, 0.95)
    dorsal(p, side, B, 0.15, 0.32, 0.14, fin, 'sail')
    dorsal(p, side, B, 0.32, 0.62, 0.08, fin, 'spiny', spines=dim(fin, 0.3))
    dorsal(p, side, B, 0.12, 0.3, 0.12, fin, 'sail', where='bot')
    side_fin(p, side, B, 0.58, 0.2, fin)
    def deco(d, p):
        M = B.M(side)
        import random
        r = random.Random(11)
        for i in range(18):
            x, y = M(r.uniform(0.08, 0.9), r.uniform(-0.85, 0.85))
            rr = r.uniform(0.04, 0.08)
            d.ellipse([p.P(x - rr, y - rr * 0.7)[0], p.P(x - rr, y - rr * 0.7)[1], p.P(x + rr, y + rr * 0.7)[0], p.P(x + rr, y + rr * 0.7)[1]], fill=dim(skin, 0.3))
        if side:
            d.polygon(p.Q(spindle(B.x0, B.x1, lambda t: -0.08, lambda t: B.bot(t) - 0.02)), fill=lit(skin, 0.18))
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.6, 0.02), (0.84, 0.04), (0.82, 0.12), (0.6, 0.16)], dim(skin, 0.15), rim=0.05)
        p.line([(0.62, 0.1), (0.82, 0.08)], OL, 5)
        p.line([(0.4, -0.22), (0.46, 0.0), (0.4, 0.22)], dim(skin, 0.35), 6)
    fisheye(p, side, B, 0.86, -0.4, 0.035)
make('Fish_Pit_GoliathGrouper', goliathgrouper, 0.5)

def parrotfish(p, side):
    # a deep, blunt-headed parrotfish in broad diagonal bands of every prism colour, with big scales outlined darker,
    # a white beak of fused teeth, and a lyre tail with long streaming points
    cols = [C('e84a5a'), C('f49a3a'), C('f4e04a'), C('5ad06a'), C('3ab0e0'), C('7a5ae0')]
    fin = C('f08aa8')
    B = Body(-0.66, 0.74, lambda t: 0.26 * blob(t, 0.6, 0.35) + 0.04, lambda t: 0.24 * blob(t, 0.55, 0.5) + 0.04,
             lambda t: 0.16 * blob(t, 0.6) + 0.03)
    caudal(p, side, B, 'lyre', fin, 0.9)
    dorsal(p, side, B, 0.12, 0.7, 0.08, fin, 'low')
    dorsal(p, side, B, 0.1, 0.4, 0.07, fin, 'low', where='bot')
    side_fin(p, side, B, 0.62, 0.17, cols[4])
    def deco(d, p):
        M = B.M(side)
        n = len(cols)
        for k, c in enumerate(cols):
            t0, t1 = k / float(n), (k + 1) / float(n)
            d.polygon(p.Q([M(t0 - 0.08, -1), M(t1 - 0.08, -1), M(t1 + 0.08, 1), M(t0 + 0.08, 1)]), fill=c)
        for i in range(3, 16):
            for j in range(-3, 4):
                x, y = M(i / 18.0 + (j % 2) * 0.025, j / 4.0)
                cx, cy = p.P(x, y); rr = p.px(0.03)
                d.arc([cx - rr, cy - rr, cx + rr, cy + rr], 200, 340, fill=(0, 0, 0, 60), width=3)
    p.part(B.side_pts() if side else B.top_pts(), cols[0], deco)
    if side:
        p.part([(0.68, -0.08), (0.86, -0.02), (0.86, 0.04), (0.68, 0.1)], C('f4f2ea'), rim=0.05)
        p.line([(0.7, 0.01), (0.86, 0.01)], OL, 3)
    else:
        p.part(ell(0, B.x1 - 0.02, 0.08, 0.06), C('f4f2ea'), rim=0.05)
    fisheye(p, side, B, 0.82, -0.35, 0.045)
make('Fish_Pit_Parrotfish', parrotfish)

def xiphactinus(p, side):
    # a huge, long silver predator with an upturned bulldog jaw full of fangs, a high swept-back dorsal, long
    # sickle pectorals and a big deep-forked tail
    skin, fin = C('a8b4c0'), C('7a8a9a')
    B = Body(-0.62, 0.88, lambda t: 0.15 * blob(t, 0.6, 0.5) + 0.04, lambda t: 0.17 * blob(t, 0.6, 0.5) + 0.04,
             lambda t: 0.11 * blob(t, 0.6) + 0.03)
    caudal(p, side, B, 'fork', fin, 1.1)
    dorsal(p, side, B, 0.34, 0.5, 0.2, fin, 'flag')
    dorsal(p, side, B, 0.14, 0.26, 0.1, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.72, 0.2, fin, kind='wing')
    def deco(d, p):
        M = B.M(side)
        if side:
            d.polygon(p.Q([M(t / 20.0, -1) for t in range(21)] + [M(1 - t / 20.0, -0.3) for t in range(21)]), fill=C('46566a'))
            d.polygon(p.Q([M(t / 20.0, 0.35) for t in range(21)] + [M(1 - t / 20.0, 1) for t in range(21)]), fill=C('e6eaee'))
        else:
            p.line([M(0.05, 0), M(0.95, 0)], C('46566a'), 14, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.7, 0.02), (0.98, -0.1), (0.94, 0.14), (0.7, 0.16)], dim(skin, 0.2), rim=0.05)
        for i in range(6):
            x = 0.73 + i * 0.04
            p.line([(x, 0.13 - i * 0.012), (x + 0.01, 0.0 - i * 0.015)], (246, 244, 232, 255), 4)
        p.line([(0.58, -0.14), (0.62, 0.0), (0.56, 0.14)], dim(skin, 0.35), 5)
    fisheye(p, side, B, 0.86, -0.4, 0.04)
make('Fish_Pit_Xiphactinus', xiphactinus, 0.5)
