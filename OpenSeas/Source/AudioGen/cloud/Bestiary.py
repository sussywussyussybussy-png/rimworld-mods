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

def stubs(p, near, far, col, r, ang=0.0):
    # stub legs (the user, 9 Dec: "stubs are okay"): short rounded nubs, drawn before the body so it sits on top of
    # them; the far side's a shade darker. near/far: centres; r: (rx, ry); ang: a tilt, or a list of tilts
    angs = ang if isinstance(ang, (list, tuple)) else None
    for k, (x, y) in enumerate(far): p.part(ell(x, y, r[0], r[1], angs[k] if angs else ang, 32), dim(col, 0.22), rim=0.04)
    for k, (x, y) in enumerate(near): p.part(ell(x, y, r[0], r[1], (angs[len(far) + k] if angs and len(angs) > len(far) + k else 0.0) if angs else ang, 32), col, rim=0.04)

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

# ======================================================================== the redesign (Design/Redesign.md)
# The look-alikes of the themed floors are new animals now, not just new pictures: these draw what they became.

def _spots(p, d, pts, r, col):
    for x, y in pts: p.dot(x, y, r, col, d)

# ------------------------------------------------------------------ redesign 1 (9 Dec): the drowned launderette
def oddsock_cucumber(p, side):
    # a sea cucumber shaped like a lost sock: pink with big yellow spots, bent at the heel, a cuff of blue feeding
    # tentacles at its open end (the head), rows of little tube feet underneath
    skin, spot, cuff, foot = C('e889a8'), C('f6d64a'), C('7aa8f4'), C('c8647e')
    if side:
        sp = path(lambda u: (-0.62 + 1.0 * u + 0.08 * math.sin(u * math.pi), 0.12 - 0.34 * max(0.0, u - 0.55) ** 1.3 - 0.06 * math.sin(u * math.pi * 0.9)), 30)
        rr = [0.15 + 0.05 * math.sin(u * math.pi) for u in [i / 29.0 for i in range(30)]]
        for i in range(2, 26, 3):
            x, y = sp[i]
            p.part(tube([(x, y + rr[i] * 0.8), (x + 0.01, y + rr[i] + 0.06)], [0.022, 0.018]), foot, rim=0.03)
        rnd = __import__('random').Random(11)
        sp_pts = [(sp[i][0] + rnd.uniform(-0.04, 0.04), sp[i][1] + rnd.uniform(-0.09, 0.07)) for i in range(2, 27, 3)]
        p.part(tube(sp, rr), skin, lambda d, p: _spots(p, d, sp_pts, 0.045, spot))
        hx, hy = sp[-1]
        for a in (-1.1, -0.6, -0.1, 0.4, 0.9):
            ex, ey = hx + 0.17 * math.cos(a), hy + 0.17 * math.sin(a) - 0.02
            p.part(tube([(hx, hy), (ex, ey)], [0.04, 0.03]), cuff, rim=0.04)
            for b in (-0.5, 0.5):
                p.line([(ex, ey), (ex + 0.06 * math.cos(a + b), ey + 0.06 * math.sin(a + b))], lit(cuff, 0.3), 5)
        p.part(ell(hx, hy, 0.06, 0.12, 0.5), dim(cuff, 0.2), rim=0.03)
    else:
        sp = path(lambda u: (0.05 * math.sin(u * math.pi * 1.3), -0.62 + 1.12 * u), 30)
        rr = [0.17 + 0.04 * math.sin(u * math.pi) for u in [i / 29.0 for i in range(30)]]
        rnd = __import__('random').Random(12)
        sp_pts = [(sp[i][0] + rnd.uniform(-0.1, 0.1), sp[i][1]) for i in range(1, 28, 2)]
        p.part(tube(sp, rr), skin, lambda d, p: _spots(p, d, sp_pts, 0.045, spot))
        hx, hy = sp[-1]
        for a in [math.pi * 0.5 + (i - 4) * 0.33 for i in range(9)]:
            ex, ey = hx + 0.18 * math.cos(a), hy + 0.18 * math.sin(a)
            p.part(tube([(hx, hy - 0.04), (ex, ey)], [0.038, 0.028]), cuff, rim=0.04)
            p.line([(ex, ey), (ex + 0.05 * math.cos(a + 0.5), ey + 0.05 * math.sin(a + 0.5))], lit(cuff, 0.3), 5)
make('Fish_Pit_OddSockCrab', oddsock_cucumber)

def suds_salp(p, side):
    # a chain of salps: clear little barrels, each with a soap-blue band and a pale bubble of a gut, joined in a ring
    # that froths at the edges like suds
    glass, band, gut, froth = C('e8f8ff', 190), C('6ab8e8'), C('f4e2b8'), C('ffffff', 220)
    n = 9
    rnd = __import__('random').Random(21)
    if side:
        cells = [(-0.68 + i * 0.17, 0.05 * math.sin(i * 1.3), 0.0) for i in range(n)]
        rx, ry = 0.1, 0.17
    else:
        cells = [(0.5 * math.cos(2 * math.pi * i / n), 0.5 * math.sin(2 * math.pi * i / n), 2 * math.pi * i / n + math.pi / 2) for i in range(n)]
        rx, ry = 0.1, 0.17
    for x, y, a in cells:
        def deco(d, p, x=x, y=y, a=a):
            for k in (-0.5, 0.4):
                ox, oy = -k * ry * math.sin(a), k * ry * math.cos(a)
                p.line([(x + ox - rx * math.cos(a), y + oy - rx * math.sin(a)), (x + ox + rx * math.cos(a), y + oy + rx * math.sin(a))], band, 6, d)
        p.part(ell(x, y, rx, ry, a), glass, deco, rim=0.03)
        p.dot(x + 0.02, y + 0.03, 0.035, gut, ol=OL)
    for x, y, a in cells:
        for j in range(3):
            bx = x + rnd.uniform(-0.12, 0.12); by = y + rnd.uniform(-0.2, 0.2)
            p.dot(bx, by, rnd.uniform(0.018, 0.035), froth, ol=C('9fcbe0'))
make('Fish_Pit_SudsJelly', suds_salp)

def lint_mouse(p, side):
    # a sea mouse: a fat oval bristle worm all over grey felt like dryer fluff, a fringe of fine shimmering bristles
    # along its sides, a small blunt head
    felt, fluff, b1, b2 = C('9a979a'), C('c2bfc0'), C('6fe0c8'), C('f0c860')
    rnd = __import__('random').Random(31)
    if side:
        for i in range(26):
            x = -0.6 + i * 0.047
            c = b1 if i % 3 else b2
            p.line([(x, 0.12), (x - 0.07, 0.24 + 0.03 * math.sin(i))], c, 4)
        body = ell(0.0, 0.0, 0.62, 0.26, 0, 72, math.pi, 2 * math.pi) + [(0.62, 0.12), (-0.62, 0.12)]
        dots = [(rnd.uniform(-0.55, 0.55), rnd.uniform(-0.2, 0.08)) for i in range(40)]
        p.part(body, felt, lambda d, p: _spots(p, d, dots, 0.022, fluff), rim=0.04)
        p.part(ell(0.64, 0.06, 0.08, 0.07), dim(felt, 0.15), rim=0.04)
        p.dot(0.68, 0.04, 0.014, OL)
    else:
        for i in range(48):
            a = 2 * math.pi * i / 48
            c = b1 if i % 3 else b2
            p.line([(0.36 * math.cos(a), 0.6 * math.sin(a)), (0.47 * math.cos(a), 0.7 * math.sin(a))], c, 4)
        dots = [(rnd.uniform(-0.3, 0.3), rnd.uniform(-0.5, 0.5)) for i in range(50)]
        p.part(ell(0, 0, 0.37, 0.61), felt, lambda d, p: _spots(p, d, dots, 0.024, fluff), rim=0.04)
        p.part(ell(0, 0.62, 0.09, 0.07), dim(felt, 0.15), rim=0.04)
        for s in (-1, 1): p.dot(s * 0.035, 0.64, 0.013, OL)
make('Fish_Pit_LintFish', lint_mouse)

def spin_dolphin(p, side):
    # a small pale grey dolphin with a blue stripe from eye to tail, a short beak, a curved fin, flukes
    back, belly, stripe = C('8c96a2'), C('e8ecf0'), C('3c7ad0')
    B = Body(-0.7, 0.78, lambda t: (0.19 * blob(t, 0.55, 0.7) + 0.02) * (0.4 if t > 0.92 else 1) + (0.035 if 0.8 < t < 0.92 else 0),
             lambda t: 0.16 * blob(t, 0.5, 0.8) + 0.02, lambda t: 0.15 * blob(t, 0.55, 0.8) + 0.02)
    if side:
        bx = B.x(0)
        p.part([(bx + 0.05, -0.02), (bx - 0.16, -0.1), (bx - 0.2, -0.06), (bx - 0.05, 0.0), (bx - 0.2, 0.06), (bx - 0.16, 0.1), (bx + 0.05, 0.02)], back, rim=0.04)
        fx, fy = B.M(True)(0.52, -1); bx2, by2 = B.M(True)(0.36, -1)
        p.part([(fx, fy + 0.02), (fx - 0.08, fy - 0.12), (bx2 - 0.06, fy - 0.2), (bx2 - 0.02, fy - 0.12), (bx2, by2 + 0.02)], back, rim=0.04)
    else:
        by = B.x(0)
        p.part([(-0.02, by + 0.05), (-0.3, by - 0.1), (-0.26, by - 0.16), (0, by - 0.08), (0.26, by - 0.16), (0.3, by - 0.1), (0.02, by + 0.05)], back, rim=0.04)
    side_fin(p, side, B, 0.68, 0.14, dim(back, 0.1), kind='wing' if not side else 'oval', angle=0.9)
    def deco(d, p):
        M = B.M(side)
        if side:
            pts = [M(t / 20.0 * 0.85 + 0.05, 0.05 - 0.25 * math.sin(t / 20.0 * math.pi)) for t in range(21)]
            p.line(pts, stripe, 8, d)
            p.part(spindle(B.x(0.05), B.x(0.98), lambda t: -0.02, lambda t: 0.16 * blob(t, 0.5, 0.8)), belly, ol=False, shade=False) if False else None
            p.line([M(t / 20.0, 0.75) for t in range(1, 21)], belly, 18, d)
        else:
            for s in (-1, 1):
                p.line([M(0.1 + t / 20.0 * 0.78, s * 0.75) for t in range(21)], stripe, 6, d)
    p.part(B.side_pts() if side else B.top_pts(), back, deco)
    if side:
        p.eye(0.56, -0.02, 0.03)
        p.line([(0.66, 0.05), (0.77, 0.03)], OL, 3)
    else:
        for s in (-1, 1): p.eye(s * 0.11, 0.55, 0.025)
        p.dot(0, 0.28, 0.02, OL)
make('Fish_Pit_SpinSquid', spin_dolphin)

def ironing_lobster(p, side):
    # a slipper lobster flat as an iron and shaped like one: a broad pointed carapace, grey above and white at the rim,
    # little orange lights along its edges, shovel plates for feelers, short legs, a segmented tail and a fan
    shell, rim, light, leg = C('8a8e96'), C('eef0f2'), C('ff9a2a'), C('6a6e76')
    if side:
        for x in (-0.15, 0.0, 0.15, 0.3):
            p.part(tube([(x, 0.08), (x - 0.06, 0.24)], [0.03, 0.022]), leg, rim=0.03)
        p.part([(-0.75, 0.02), (-0.86, -0.08), (-0.86, 0.12), (-0.72, 0.09)], dim(shell, 0.1), rim=0.04)
        tail = [(-0.72, 0.1)] + [(-0.72 + i * 0.07, -0.02 - 0.015 * (i % 2)) for i in range(6)] + [(-0.3, 0.12)]
        p.part(tail, shell, rim=0.04)
        iron = [(-0.32, 0.14), (-0.32, -0.06), (0.1, -0.16), (0.5, -0.1), (0.78, 0.04), (0.8, 0.14)]
        p.part(iron, shell, lambda d, p: p.line([(-0.32, 0.12), (0.8, 0.12)], rim, 14, d), rim=0.04)
        for x in (-0.2, 0.05, 0.3, 0.55): p.shine(x, 0.08, 0.02, light)
        p.part([(0.6, 0.0), (0.92, 0.04), (0.9, 0.12), (0.62, 0.12)], dim(shell, 0.12), rim=0.04)
        p.dot(0.55, -0.04, 0.02, OL)
    else:
        for s in (-1, 1):
            for y in (-0.12, 0.05, 0.2, 0.34):
                p.part(tube([(s * 0.3, y), (s * 0.44, y + 0.04)], [0.03, 0.022]), leg, rim=0.03)
        p.part([(-0.22, -0.72), (0, -0.62), (0.22, -0.72), (0.18, -0.88), (0, -0.8), (-0.18, -0.88)], dim(shell, 0.1), rim=0.04)
        segs = []
        for i in range(5):
            y = -0.62 + i * 0.07
            p.part(ell(0, y + 0.03, 0.2 - i * 0.01, 0.05), shell, rim=0.04)
        iron = [(-0.36, -0.3), (0.36, -0.3), (0.36, 0.1), (0.22, 0.5), (0, 0.72), (-0.22, 0.5), (-0.36, 0.1)]
        def deco(d, p):
            p.line(iron + [iron[0]], rim, 12, d)
            p.line([(-0.24, -0.1), (0.24, -0.1)], dim(shell, 0.2), 4, d)
            p.line([(-0.2, 0.2), (0.2, 0.2)], dim(shell, 0.2), 4, d)
        p.part(iron, shell, deco, rim=0.04)
        for x, y in ((-0.33, -0.2), (0.33, -0.2), (-0.32, 0.12), (0.32, 0.12), (-0.18, 0.5), (0.18, 0.5)): p.shine(x, y, 0.022, light)
        for s in (-1, 1):
            p.part(ell(s * 0.14, 0.76, 0.12, 0.06, s * 0.4), dim(shell, 0.12), rim=0.04)
            p.dot(s * 0.07, 0.62, 0.02, OL)
make('Fish_Pit_IroningRay', ironing_lobster)

def tumble_snake(p, side):
    # a sea snake white as a sheet, banded faintly grey, with a flat paddle tail, coiling as it rolls
    skin, band, eye = C('f2f2ee'), C('c6c8cc'), C('4a5a7a')
    if side:
        sp = path(lambda u: (-0.66 + 1.32 * u, 0.18 * math.sin(u * math.pi * 2.2 + 0.4) * (1 - 0.3 * u)), 50)
        rr = [0.035 + 0.05 * math.sin(min(1.0, u * 1.3) * math.pi * 0.5) for u in [i / 49.0 for i in range(50)]]
        rr[-3:] = [0.07, 0.068, 0.06]
        tx, ty = sp[0]
        p.part([(tx + 0.06, ty - 0.03), (tx - 0.16, ty - 0.2), (tx - 0.2, ty + 0.0), (tx - 0.12, ty + 0.16), (tx + 0.06, ty + 0.04)], band, rim=0.04)
    else:
        sp = path(lambda u: (0.3 * math.sin(u * math.pi * 2.0 + 0.6) * (1 - 0.35 * u), -0.66 + 1.32 * u), 50)
        rr = [0.035 + 0.05 * math.sin(min(1.0, u * 1.3) * math.pi * 0.5) for u in [i / 49.0 for i in range(50)]]
        rr[-3:] = [0.075, 0.07, 0.06]
        tx, ty = sp[0]
        p.part(ell(tx, ty - 0.06, 0.03, 0.1), band, rim=0.04)
    def deco(d, p):
        for i in range(3, 46, 4):
            a, b = sp[i - 1], sp[i + 1]
            nx, ny = -(b[1] - a[1]), b[0] - a[0]
            m = math.hypot(nx, ny) or 1
            r = rr[i] * 1.3
            p.line([(sp[i][0] - nx / m * r, sp[i][1] - ny / m * r), (sp[i][0] + nx / m * r, sp[i][1] + ny / m * r)], band, 9, d)
    p.part(tube(sp, rr), skin, deco, rim=0.04)
    hx, hy = sp[-1]
    if side:
        p.eye(hx - 0.01, hy - 0.025, 0.02, eye)
        p.line([(hx + 0.06, hy + 0.02), (hx + 0.11, hy + 0.04), (hx + 0.13, hy + 0.02)], C('d04a6a'), 3)
    else:
        for s in (-1, 1): p.eye(hx + s * 0.04, hy, 0.018, eye)
make('Fish_Pit_TumbleShark', tumble_snake)

def merged(p, parts, col, deco=None, rim=0.04, inset=0.014):
    # several overlapping parts drawn as one body: outlined all round the outside, no lines where they join.
    # parts: functions of an inset (0 for the outline pass) giving the points of each part
    for f in parts: p.part(f(0.0), col, rim=rim)
    for i, f in enumerate(parts): p.part(f(inset), col, deco if i == 0 else None, ol=False, rim=rim)

def dryer_bear(p, side):
    # a big bear, a polar bear's build: long heavy body, a hump of muscle at the shoulders, a long neck and narrow head,
    # small round ears, a black nose; stubs for legs (the user: no legs, then stubs are okay); thick cream fur, shaggy at the belly
    fur, far, shade, nose = C('f0e6cc'), C('d4c6a4'), C('c9b892'), C('2e2622')
    shag = lambda a: 1.0 + 0.03 * math.sin(a * 19) + 0.015 * math.sin(a * 41)
    strokes = []
    rnd = __import__('random').Random(43)
    def fur_deco(pts):
        def d(dd, p):
            for x, y in pts:
                L = rnd.uniform(0.05, 0.08)
                p.line([(x, y), (x - L * 0.5, y + L * 0.25), (x - L, y + L * 0.2)], shade, 4, dd)
        return d
    if side:
        pts = [(rnd.uniform(-0.55, 0.25), rnd.uniform(-0.18, 0.08)) for i in range(16)]
        stubs(p, [(-0.52, 0.24), (0.12, 0.22)], [(-0.44, 0.21), (0.2, 0.19)], fur, (0.085, 0.11))
        merged(p, [
            lambda e: ell(-0.15, 0.0, 0.5 - e, 0.22 - e, 0.0, 120, bump=lambda a: shag(a) + (0.09 * abs(math.sin(a * 22)) if math.sin(a) > 0.35 else 0.0)),  # body, shaggy at the belly
            lambda e: ell(0.14, -0.09, 0.24 - e, 0.2 - e, -0.2, 64, bump=shag),                     # shoulder hump
            lambda e: ell(-0.5, -0.01, 0.18 - e, 0.2 - e, 0.0, 48, bump=shag),                      # rump
            lambda e: tube([(0.22, -0.03), (0.4, -0.07), (0.52, -0.07)], [0.15 - e, 0.13 - e, 0.12 - e]),  # neck
        ], fur, fur_deco(pts))
        p.part(ell(-0.67, -0.05, 0.05, 0.045, bump=shag), fur, rim=0.04)                 # stub of a tail
        merged(p, [
            lambda e: ell(0.6, -0.08, 0.14 - e, 0.12 - e, 0.1, 48, bump=shag),
            lambda e: tube([(0.62, -0.04), (0.76, -0.01), (0.84, 0.01)], [0.085 - e, 0.07 - e, 0.055 - e]),
        ], fur)
        p.part(ell(0.53, -0.19, 0.045, 0.045), fur, rim=0.04)
        p.dot(0.53, -0.19, 0.022, shade)
        p.dot(0.87, 0.005, 0.032, nose)
        p.line([(0.77, 0.045), (0.85, 0.04)], nose, 3)
        p.eye(0.66, -0.09, 0.02, nose, False)
    else:
        pts = [(rnd.uniform(-0.2, 0.2), rnd.uniform(-0.5, 0.25)) for i in range(16)]
        stubs(p, [(-0.25, -0.46), (0.25, -0.46), (-0.24, 0.14), (0.24, 0.14)], [], fur, (0.09, 0.08))
        merged(p, [
            lambda e: ell(0.0, -0.16, 0.27 - e, 0.48 - e, 0.0, 96, bump=shag),                   # body
            lambda e: ell(0.0, 0.14, 0.24 - e, 0.2 - e, 0.0, 64, bump=shag),                      # shoulders
            lambda e: tube([(0, 0.25), (0, 0.42)], [0.15 - e, 0.12 - e]),                          # neck
        ], fur, fur_deco(pts))
        p.part(ell(0, -0.66, 0.05, 0.05, bump=shag), fur, rim=0.04)
        merged(p, [
            lambda e: ell(0, 0.5, 0.13 - e, 0.13 - e, 0.0, 48, bump=shag),
            lambda e: tube([(0, 0.55), (0, 0.7)], [0.08 - e, 0.06 - e]),
        ], fur)
        for s in (-1, 1):
            p.part(ell(s * 0.11, 0.42, 0.045, 0.045), fur, rim=0.04)
            p.dot(s * 0.11, 0.42, 0.022, shade)
            p.eye(s * 0.06, 0.55, 0.018, nose, False)
        p.dot(0, 0.73, 0.03, nose)
make('Fish_Pit_DryerSeal', dryer_bear, 0.5)

# ------------------------------------------------------------------ redesign 2 (9 Dec): the fallen stars
def comet_urchin(p, side):
    # a night-blue sea urchin, its long gold-tipped spines all leaning one way like a comet's tail
    body, spine, tip, glow = C('1e2a5a'), C('2e3c78'), C('f0c850'), C('c8e6ff')
    rnd = __import__('random').Random(51)
    cx, cy, r = (0.3, 0.05, 0.24) if side else (0.0, 0.3, 0.26)
    sp = []
    for i in range(34):
        a = rnd.uniform(0, 2 * math.pi)
        L = rnd.uniform(0.35, 0.75)
        sx, sy = cx + r * 0.8 * math.cos(a), cy + r * 0.8 * math.sin(a)
        # lean back, away from the head (side: to the left; top: upward)
        if side: ex, ey = sx - L * (0.7 + 0.3 * abs(math.cos(a))), sy + L * 0.35 * math.sin(a)
        else: ex, ey = sx + L * 0.35 * math.cos(a), sy - L * (0.7 + 0.3 * abs(math.sin(a)))
        sp.append((sx, sy, ex, ey))
    sp.sort(key=lambda s: -abs(s[2] - cx) - abs(s[3] - cy))
    for sx, sy, ex, ey in sp:
        p.line([(sx, sy), (ex, ey)], OL, 9)
        p.line([(sx, sy), (ex, ey)], spine, 5)
        p.line([((sx + 3 * ex) / 4, (sy + 3 * ey) / 4), (ex, ey)], tip, 5)
    dots = [(cx + rnd.uniform(-r, r) * 0.7, cy + rnd.uniform(-r, r) * 0.7) for i in range(14)]
    p.part(ell(cx, cy, r, r * (0.8 if side else 1.0)), body, lambda d, p: [p.dot(x, y, 0.014, tip, d) for x, y in dots], rim=0.04)
    for i in range(5):
        a = i * 2 * math.pi / 5
        if not side: p.line([(cx, cy), (cx + r * 0.95 * math.cos(a), cy + r * 0.95 * math.sin(a))], lit(body, 0.25), 4)
    p.shine(cx + 0.04, cy - 0.04, 0.025, glow)
make('Fish_Pit_CometCrab', comet_urchin)

def meteor_chiton(p, side):
    # a chiton: eight overlapping plates of black pitted iron, a leathery girdle round them, glowing seams
    plate, girdle, seam = C('2c2a2a'), C('5a4a3c'), C('ffb860')
    rnd = __import__('random').Random(61)
    if side:
        p.part(spindle(-0.62, 0.62, lambda t: 0.04, lambda t: 0.06), girdle, rim=0.04)
        for i in range(8):
            x0 = -0.58 + i * 0.145
            pts = [(x0, 0.02), (x0 + 0.02, -0.14 - 0.04 * math.sin((i + 0.5) / 8 * math.pi)), (x0 + 0.15, -0.16 - 0.04 * math.sin((i + 1) / 8 * math.pi)), (x0 + 0.17, 0.02)]
            pits = [(x0 + rnd.uniform(0.03, 0.14), rnd.uniform(-0.12, -0.02)) for k in range(3)]
            p.part(pts, plate, lambda d, p, pits=pits: [p.dot(x, y, 0.012, dim(plate, 0.4), d) for x, y in pits], rim=0.04)
            if i: p.shine(x0 + 0.01, -0.06, 0.012, seam)
    else:
        def gdeco(d, p):
            for i in range(60):
                a = i * 2 * math.pi / 60
                p.dot(0.3 * math.cos(a), 0.68 * math.sin(a), 0.012, lit(girdle, 0.2), d)
        p.part(ell(0, 0, 0.33, 0.72), girdle, gdeco, rim=0.04)
        for i in range(8):
            y = -0.6 + i * 0.155
            w = 0.24 * math.sin((i + 0.6) / 8.6 * math.pi) + 0.04
            pts = [(-w, y + 0.13), (-w * 0.9, y), (0, y - 0.03), (w * 0.9, y), (w, y + 0.13), (0, y + 0.1)]
            pits = [(rnd.uniform(-w * 0.7, w * 0.7), y + rnd.uniform(0.02, 0.09)) for k in range(4)]
            p.part(pts, plate, lambda d, p, pits=pits: [p.dot(x, yy, 0.013, dim(plate, 0.4), d) for x, yy in pits], rim=0.04)
            if i: p.shine(0, y, 0.014, seam)
make('Fish_Pit_MeteorSnail', meteor_chiton)

def star_siphonophore(p, side):
    # a siphonophore: glassy swimming bells at the front, a long trailing rope of night-sky lights hung with threads
    bell, rope, light = C('cfe0ff', 150), C('283a70'), [C('ffffff'), C('a8d0ff'), C('ffd870')]
    rnd = __import__('random').Random(71)
    if side:
        sp = path(lambda u: (-0.92 + 1.5 * u, 0.12 * math.sin(u * math.pi * 2.5)), 40)
    else:
        sp = path(lambda u: (0.25 * math.sin(u * math.pi * 2.2), -0.92 + 1.5 * u), 40)
    for i in range(2, 38, 3):
        x, y = sp[i]
        for k in range(2):
            L = rnd.uniform(0.12, 0.3)
            if side: pts = path(lambda u: (x - 0.05 * u + 0.02 * k, y + L * u), 6)
            else: pts = path(lambda u: (x + (L * u if k else -L * u), y - 0.05 * u), 6)
            p.line(pts, C('9ab8f0', 170), 2)
    p.part(tube(sp, [0.035] * 40, True), rope, rim=0.04)
    for i in range(1, 38, 2):
        x, y = sp[i]
        p.shine(x, y, rnd.uniform(0.012, 0.022), light[i % 3])
    hx, hy = sp[-1]
    for k in range(4):
        if side: bx, by = hx + 0.08 + k * 0.08, hy + 0.04 * math.sin(k * 2)
        else: bx, by = hx + 0.04 * math.sin(k * 2), hy + 0.08 + k * 0.08
        p.part(ell(bx, by, 0.07, 0.06), bell, rim=0.03)
        p.dot(bx, by, 0.02, C('e8f4ff'))
make('Fish_Pit_StarWhale', star_siphonophore, 0.46)

def nebula_ribbonworm(p, side):
    # a long flat violet ribbon worm with constellation lights, its pale sticky proboscis shot out from the head
    skin, edge, prob = C('4a2a7a'), C('7a54b0'), C('f0d8e8')
    rnd = __import__('random').Random(81)
    if side:
        sp = path(lambda u: (-0.9 + 1.4 * u, 0.22 * math.sin(u * math.pi * 3.0) * (1 - 0.4 * u)), 60)
    else:
        sp = path(lambda u: (0.32 * math.sin(u * math.pi * 3.0) * (1 - 0.4 * u), -0.9 + 1.4 * u), 60)
    rr = [0.02 + 0.045 * min(1.0, u * 4) for u in [i / 59.0 for i in range(60)]]
    hx, hy = sp[-1]
    if side: tip = path(lambda u: (hx + 0.38 * u, hy + 0.12 * math.sin(u * 5)), 14)
    else: tip = path(lambda u: (hx + 0.1 * math.sin(u * 5), hy + 0.38 * u), 14)
    p.part(tube(tip, taper(14, 0.035, 0.022)), prob, rim=0.04)
    tx, ty = tip[-1]
    p.line(path(lambda u: (tx + 0.05 * math.cos(u * 6), ty + 0.05 * math.sin(u * 6)), 12), OL, 13); p.line(path(lambda u: (tx + 0.05 * math.cos(u * 6), ty + 0.05 * math.sin(u * 6)), 12), prob, 8)
    def deco(d, p):
        p.line(sp, edge, 4, d)
    p.part(tube(sp, rr), skin, deco, rim=0.04)
    for i in range(4, 58, 3):
        x, y = sp[i]
        p.shine(x + rnd.uniform(-0.02, 0.02), y + rnd.uniform(-0.02, 0.02), 0.012, C('e8e0ff'))
    if side: p.dot(hx - 0.02, hy - 0.02, 0.012, OL)
    else:
        for s in (-1, 1): p.dot(hx + s * 0.025, hy - 0.02, 0.01, OL)
make('Fish_Pit_NebulaEel', nebula_ribbonworm)

def constellation_basketstar(p, side):
    # a broad black basket star: five arms branching and branching into curling tips, a white light at each tip
    body, arm, light = C('1a1a24'), C('2a2a3a'), C('f4f4ff')
    def branch(x, y, a, L, w, depth, out):
        ex, ey = x + L * math.cos(a), y + L * math.sin(a)
        out.append(((x, y), (ex, ey), w))
        if depth == 0:
            out.append(('tip', ex, ey)); return
        for s in (-0.42, 0.42): branch(ex, ey, a + s, L * 0.72, w * 0.72, depth - 1, out)
    segs = []
    if side:
        # from the side: a low disc with arms curling up off the floor
        for k, a in enumerate((-2.6, -2.0, -1.2, -0.5)):
            branch(-0.1 + 0.15 * k, 0.05, a, 0.2, 9, 3, segs)
    else:
        for k in range(5):
            branch(0, 0, -math.pi / 2 + k * 2 * math.pi / 5, 0.2, 12, 3, segs)
    for s in segs:
        if s[0] == 'tip': continue
        a, b, w = s
        p.line([a, b], OL, w + 5)
    for s in segs:
        if s[0] == 'tip': continue
        a, b, w = s
        p.line([a, b], arm, w)
    for s in segs:
        if s[0] == 'tip':
            p.line(path(lambda u: (s[1] + 0.03 * math.sin(u * 3), s[2] - 0.03 * (1 - math.cos(u * 3))), 6), arm, 4)
            p.shine(s[1], s[2], 0.012, light)
    if side: p.part(ell(0.18, 0.08, 0.3, 0.09), body, rim=0.04)
    else:
        p.part(ell(0, 0, 0.17, 0.17, bump=lambda t: 1 + 0.12 * math.cos(5 * t + math.pi / 2)), body, rim=0.04)
        for k in range(5):
            a = -math.pi / 2 + k * 2 * math.pi / 5
            p.line([(0.04 * math.cos(a), 0.04 * math.sin(a)), (0.15 * math.cos(a), 0.15 * math.sin(a))], lit(body, 0.2), 4)
make('Fish_Pit_Constellation', constellation_basketstar, 0.5)

# ------------------------------------------------------------------ redesign 3 (9 Dec): the salt cathedral
def halite_horseshoe(p, side):
    # a horseshoe crab: a smooth domed pink shell crusted with knobs of rock salt, a hinged back plate, a long tail spike
    shell, plate, salt, spike = C('d8908c'), C('c07c78'), C('f6e6e4'), C('8a5a56')
    rnd = __import__('random').Random(91)
    if side:
        p.part(tube([(-0.3, 0.06), (-0.9, 0.12)], [0.03, 0.012]), spike, rim=0.04)
        p.part([(-0.34, 0.1), (-0.3, -0.06), (0.0, -0.1), (0.04, 0.1)], plate, rim=0.04)
        knobs = [(rnd.uniform(0.05, 0.6), rnd.uniform(-0.2, -0.06)) for i in range(12)]
        p.part(ell(0.32, 0.1, 0.36, 0.3, 0, 64, math.pi, 2 * math.pi) + [(0.68, 0.12), (-0.04, 0.12)], shell, lambda d, p: [p.dot(x, y, 0.03, salt, d) for x, y in knobs], rim=0.04)
        p.dot(0.42, -0.08, 0.018, OL)
    else:
        p.part(tube([(0, -0.25), (0, -0.92)], [0.035, 0.012]), spike, rim=0.04)
        tail = [(-0.26, 0.02), (-0.22, -0.26), (0, -0.32), (0.22, -0.26), (0.26, 0.02)]
        p.part(tail, plate, lambda d, p: [p.line([(s * 0.25, y), (s * 0.31, y - 0.02)], spike, 5, d) for s in (-1, 1) for y in (-0.05, -0.12, -0.19)], rim=0.04)
        knobs = [(rnd.uniform(-0.3, 0.3), rnd.uniform(0.05, 0.55)) for i in range(16)]
        dome = ell(0, 0.22, 0.42, 0.38, 0, 64, -0.15, math.pi + 0.15) + [(-0.4, 0.04), (0.4, 0.04)]
        dome = ell(0, 0.02, 0.42, 0.5, 0, 64, -0.05, math.pi + 0.05)
        def deco(d, p):
            for x, y in knobs:
                if x * x / 0.16 + (y - 0.05) ** 2 / 0.25 < 0.8 and y > 0.06: p.dot(x, y, 0.035, salt, d)
            p.line([(-0.16, 0.06), (-0.12, 0.5)], dim(shell, 0.2), 4, d); p.line([(0.16, 0.06), (0.12, 0.5)], dim(shell, 0.2), 4, d)
        p.part(dome, shell, deco, rim=0.04)
        for s in (-1, 1): p.dot(s * 0.2, 0.3, 0.022, OL)
make('Fish_Pit_HaliteCrab', halite_horseshoe)

def salt_seahare(p, side):
    # a sea hare: a great soft grey sea slug with two rolled ears and wing-like flaps along its back, flecked with salt
    skin, flap, fleck, ear = C('8e8a86'), C('a6a09a'), C('f4f2ee'), C('7c7874')
    rnd = __import__('random').Random(101)
    if side:
        fl = [(rnd.uniform(-0.6, 0.5), rnd.uniform(-0.15, 0.15)) for i in range(26)]
        B = spindle(-0.7, 0.66, lambda t: 0.06 + 0.26 * blob(t, 0.45, 0.9), lambda t: 0.05 + 0.16 * blob(t, 0.5, 0.8))
        p.part(B, skin, lambda d, p: [p.dot(x, y, 0.016, fleck, d) for x, y in fl], rim=0.04)
        p.part([(-0.35, -0.2), (-0.2, -0.42), (0.05, -0.44), (0.2, -0.3), (0.15, -0.22)], flap, rim=0.04)
        for x, a in ((0.52, -1.0), (0.6, -0.7)):
            p.part(tube([(x, -0.12), (x + 0.04, -0.28), (x + 0.1, -0.36)], [0.04, 0.035, 0.02]), ear, rim=0.04)
        p.part(tube([(0.62, 0.02), (0.76, 0.08)], [0.04, 0.025]), ear, rim=0.04)
        p.dot(0.55, -0.06, 0.015, OL)
    else:
        fl = [(rnd.uniform(-0.25, 0.25), rnd.uniform(-0.6, 0.5)) for i in range(30)]
        for s in (-1, 1):
            p.part([(s * 0.18, -0.3), (s * 0.42, -0.15), (s * 0.44, 0.15), (s * 0.18, 0.25)], flap, rim=0.04)
        p.part(tube(path(lambda u: (0.03 * math.sin(u * 3), -0.72 + 1.3 * u), 20), [0.06 + 0.24 * blob(u, 0.45, 0.9) for u in [i / 19.0 for i in range(20)]]), skin, lambda d, p: [p.dot(x, y, 0.016, fleck, d) for x, y in fl], rim=0.04)
        for s in (-1, 1):
            p.part(tube([(s * 0.06, 0.45), (s * 0.14, 0.58), (s * 0.18, 0.66)], [0.035, 0.03, 0.02]), ear, rim=0.04)
            p.dot(s * 0.07, 0.5, 0.014, OL)
make('Fish_Pit_SaltSunfish', salt_seahare, 0.5)

def pillar_seahorse(p, side):
    # a salt-white seahorse, as long as an arm: horse head, ridged body, a tail curled round, a little back fin
    skin, ridge, fin = C('f2efe8'), C('cfc8bc'), C('e6e0d4', 200)
    if side:
        sp = path(lambda u: (-0.05 + 0.18 * math.sin(u * math.pi * 0.9) - 0.02, -0.4 + 0.9 * u), 30)[::-1]
        # body from head (top) down to tail, then curl
        body = [(0.02 + 0.16 * math.sin(u * math.pi), -0.42 + 0.78 * u) for u in [i / 29.0 for i in range(30)]]
        rr = [0.13 * blob(u, 0.3, 0.8) + 0.03 for u in [i / 29.0 for i in range(30)]]
        cx, cy = body[-1]
        curl = [(cx - 0.12 + 0.12 * math.cos(a), cy + 0.12 * math.sin(a)) for a in [i * 0.4 for i in range(1, 14)]]
        p.part([(0.12, -0.2), (0.3, -0.12), (0.3, 0.05), (0.16, 0.05)], fin, rim=0.03)
        p.part(tube(body + curl, rr + taper(len(curl), 0.03, 0.012)), skin, lambda d, p: [p.line([(x - rr[i] * 0.6, y), (x + rr[i] * 0.6, y)], ridge, 3, d) for i, (x, y) in enumerate(body) if i % 4 == 0], rim=0.04)
        hx, hy = body[0]
        p.part(ell(hx - 0.02, hy - 0.06, 0.12, 0.09, -0.3), skin, rim=0.04)
        p.part(tube([(hx + 0.06, hy - 0.06), (hx + 0.3, hy + 0.02)], [0.05, 0.03]), skin, rim=0.04)
        p.part(ell(hx - 0.06, hy - 0.14, 0.05, 0.04), ridge, rim=0.04)
        p.eye(hx + 0.02, hy - 0.07, 0.025)
    else:
        sp = path(lambda u: (0.08 * math.sin(u * math.pi * 1.5), -0.62 + 1.1 * u), 30)
        rr = [0.11 * blob(u, 0.65, 0.8) + 0.02 for u in [i / 29.0 for i in range(30)]]
        p.part(tube(sp, rr), skin, lambda d, p: [p.line([(x - rr[i] * 0.6, y), (x + rr[i] * 0.6, y)], ridge, 3, d) for i, (x, y) in enumerate(sp) if i % 4 == 0], rim=0.04)
        hx, hy = sp[-1]
        p.part(tube([(hx, hy), (hx, hy + 0.2)], [0.06, 0.03]), skin, rim=0.04)
        for s in (-1, 1): p.eye(hx + s * 0.06, hy - 0.02, 0.022)
make('Fish_Pit_PillarEel', pillar_seahorse)

def brine_sawfish(p, side):
    # a sawfish the grey-pink of rock salt: a long flat-headed body, and in front a saw as long again, toothed with salt
    skin, belly, saw, tooth = C('b8a0a0'), C('ecdcd8'), C('a08888'), C('fbf8f4')
    B = Body(-0.62, 0.26, lambda t: 0.04 + 0.13 * blob(t, 0.6, 0.7), lambda t: 0.03 + 0.08 * blob(t, 0.6, 0.7), lambda t: 0.04 + 0.16 * blob(t, 0.7, 0.6))
    if side:
        caudal(p, True, B, 'lunate', skin, 0.65)
        dorsal(p, True, B, 0.55, 0.7, 0.16, skin, 'tri')
        dorsal(p, True, B, 0.25, 0.36, 0.12, skin, 'tri')
        p.part([(0.2, -0.04), (0.95, -0.01), (0.95, 0.02), (0.2, 0.04)], saw, rim=0.04)
        for i in range(10):
            x = 0.3 + i * 0.067
            p.line([(x, -0.015), (x + 0.01, -0.05)], tooth, 5); p.line([(x, 0.02), (x + 0.01, 0.055)], tooth, 5)
    else:
        caudal(p, False, B, 'fork', skin, 0.7)
        side_fin(p, False, B, 0.75, 0.2, skin, kind='wing')
        p.part([(-0.035, 0.15), (-0.03, 0.94), (0.03, 0.94), (0.035, 0.15)], saw, rim=0.04)
        for i in range(10):
            y = 0.26 + i * 0.07
            for s in (-1, 1): p.line([(s * 0.03, y), (s * 0.075, y + 0.01)], tooth, 5)
    rnd = __import__('random').Random(111)
    grit = [(rnd.uniform(-0.8, 0.15), rnd.uniform(-0.12, 0.08)) for i in range(30)] if side else [(rnd.uniform(-0.15, 0.15), rnd.uniform(-0.8, 0.15)) for i in range(30)]
    def deco(d, p):
        for x, y in grit: p.dot(x, y, 0.009, lit(skin, 0.35), d)
        if side: p.line([B.M(True)(t / 20.0, 0.8) for t in range(21)], belly, 10, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco, rim=0.04)
    if side: p.eye(0.08, -0.06, 0.022)
    else:
        for s in (-1, 1): p.eye(s * 0.1, 0.06, 0.02)
make('Fish_Pit_BrineShark', brine_sawfish)

def censer_pyrosome(p, side):
    # a pyrosome: a fist-sized tube of many tiny animals glowing coal-red, hanging from a slime thread, trailing smoke
    body, bump, glow, smoke = C('b8402a', 230), C('e86a40'), C('ff8a50'), C('e8d8d0', 90)
    rnd = __import__('random').Random(121)
    if side:
        p.line([(0.1, -0.95), (0.05, -0.28)], C('d8d0c8', 180), 3)
        for i in range(6): p.dot(-0.1 - i * 0.05 + rnd.uniform(-0.03, 0.03), 0.42 + i * 0.07, 0.04 + i * 0.012, smoke)
        knobs = [(rnd.uniform(-0.12, 0.12), rnd.uniform(-0.2, 0.25)) for i in range(26)]
        p.part(tube([(0.05, -0.28), (0.0, 0.32)], [0.1, 0.15]), body, lambda d, p: [p.dot(x, y, 0.02, bump, d) for x, y in knobs], rim=0.04)
        p.part(ell(0.0, 0.32, 0.15, 0.05), C('4a1a14'), rim=0.04)
        for x, y in knobs[::3]: p.shine(x, y, 0.012, glow)
    else:
        for i in range(6): p.dot(rnd.uniform(-0.2, 0.2), -0.3 - i * 0.08, 0.04 + i * 0.01, smoke)
        knobs = [(0.18 * math.cos(a) * r, 0.18 * math.sin(a) * r) for a, r in [(rnd.uniform(0, 6.3), rnd.uniform(0.5, 1)) for i in range(24)]]
        p.part(ell(0, 0, 0.2, 0.2), body, lambda d, p: [p.dot(x, y, 0.02, bump, d) for x, y in knobs], rim=0.04)
        p.part(ell(0, 0, 0.1, 0.1), C('4a1a14'), rim=0.04)
        for x, y in knobs[::3]: p.shine(x, y, 0.012, glow)
make('Fish_Pit_CenserJelly', censer_pyrosome)

def rosewindow_sanddollar(p, side):
    # a sand dollar as wide as a window, its five-petalled flower a rose window of red and gold panes in sooty leading
    rim_c, lead, panes = C('5a4a44'), C('2a2224'), [C('c83a3a', 230), C('e8b040', 230), C('3a5ab8', 220), C('d86a2a', 230)]
    if side:
        p.part(ell(0, 0.05, 0.9, 0.07), rim_c, rim=0.04)
        p.part(ell(0, 0.0, 0.84, 0.06, 0, 64, math.pi, 2 * math.pi), dim(rim_c, 0.1), rim=0.04)
        for i in range(7):
            x = -0.6 + i * 0.2
            p.dot(x, -0.02, 0.025, panes[i % 4])
        return
    p.part(ell(0, 0, 0.9, 0.9), rim_c, rim=0.03)
    p.part(ell(0, 0, 0.82, 0.82), lead, rim=0.02)
    k = 0
    for ring, (r0, r1, n) in enumerate(((0.62, 0.8, 20), (0.44, 0.6, 14))):
        for i in range(n):
            a0 = 2 * math.pi * i / n + 0.02; a1 = 2 * math.pi * (i + 1) / n - 0.02
            pts = [(r0 * math.cos(a0), r0 * math.sin(a0)), (r1 * math.cos(a0), r1 * math.sin(a0)), (r1 * math.cos((a0 + a1) / 2), r1 * math.sin((a0 + a1) / 2)), (r1 * math.cos(a1), r1 * math.sin(a1)), (r0 * math.cos(a1), r0 * math.sin(a1))]
            p.part(pts, panes[(i + ring) % 4], ol=False, rim=0.02)
    for i in range(5):
        a = -math.pi / 2 + i * 2 * math.pi / 5
        petal = ell(0.24 * math.cos(a), 0.24 * math.sin(a), 0.2, 0.08, a)
        p.part(petal, panes[i % 2], rim=0.02)
        p.line([(0.08 * math.cos(a), 0.08 * math.sin(a)), (0.42 * math.cos(a), 0.42 * math.sin(a))], lead, 5)
    p.part(ell(0, 0, 0.07, 0.07), panes[1], rim=0.02)
make('Fish_Pit_RoseRay', rosewindow_sanddollar, 0.5)

# ------------------------------------------------------------------ redesign 4 (9 Dec): the lost property office
def tag_hopper(p, side):
    # a sand hopper: a curled, segmented, see-through tag-brown body with dark punched-hole rings, two pairs of feelers
    shell, ring, feel = C('c49a62', 230), C('5a4028'), C('a07a48')
    if side:
        segs = [(-0.42 + 0.84 * u, 0.12 - 0.42 * math.sin(u * math.pi * 0.9)) for u in [i / 11.0 for i in range(12)]]
        rr = [0.1 + 0.1 * math.sin(u * math.pi * 0.85) for u in [i / 11.0 for i in range(12)]]
        hx, hy = segs[-1]
        for a, L in ((-0.5, 0.5), (-0.2, 0.36)):
            p.line(path(lambda u: (hx + L * u * math.cos(a), hy - 0.05 + L * u * math.sin(a) - 0.05 * math.sin(u * 3)), 10), feel, 5)
        for x, y in segs[:3]:
            p.part(tube([(x, y), (x - 0.12, y + 0.08)], [0.03, 0.015]), shell, rim=0.04)
        for i in range(len(segs) - 1, -1, -1):
            x, y = segs[i]
            p.part(ell(x, y, rr[i] * 0.75, rr[i]), shell, rim=0.04)
            if i % 2: p.dot(x, y, rr[i] * 0.3, ring, ol=None); p.dot(x, y, rr[i] * 0.15, shell)
        p.eye(hx + 0.02, hy - 0.02, 0.03, OL, False)
    else:
        for s in (-1, 1):
            p.line(path(lambda u: (s * (0.05 + 0.22 * u), 0.45 + 0.35 * u), 8), feel, 5)
            p.line(path(lambda u: (s * (0.03 + 0.12 * u), 0.45 + 0.3 * u), 8), feel, 4)
        for i in range(10):
            y = -0.5 + i * 0.105
            w = 0.1 + 0.08 * math.sin((i + 1) / 11.0 * math.pi)
            p.part(ell(0, y, w, 0.07), shell, rim=0.04)
            if i % 2: p.dot(0, y, 0.035, ring); p.dot(0, y, 0.017, shell)
        for s in (-1, 1): p.dot(s * 0.06, 0.48, 0.025, OL)
make('Fish_Pit_Tagfish', tag_hopper)

def oddsock_nudibranch(p, side):
    # a sea slug banded like a sock in red, yellow and blue, a crest of soft fingers (cerata) down its back, two horns
    bands, foot, cer = [C('d83a3a'), C('f0c830'), C('3a6ad8')], C('f0e6d8'), C('e86a4a')
    rnd = __import__('random').Random(131)
    if side:
        p.part(spindle(-0.65, 0.6, lambda t: 0.03, lambda t: 0.05), foot, rim=0.04)
        B = spindle(-0.6, 0.55, lambda t: 0.05 + 0.15 * blob(t, 0.45, 0.8), lambda t: 0.04)
        def deco(d, p):
            for i in range(12):
                x = -0.6 + i * 0.1
                p.line([(x, -0.3), (x, 0.1)], bands[i % 3], 26, d)
        p.part(B, bands[0], deco, rim=0.04)
        for i in range(14):
            x = -0.5 + i * 0.07
            h = 0.09 + 0.05 * math.sin(i * 1.7)
            top = -(0.05 + 0.15 * blob((x + 0.6) / 1.15, 0.45, 0.8))
            p.part(tube([(x, top + 0.02), (x - 0.03, top - h)], [0.025, 0.018]), bands[(i + 1) % 3], rim=0.04)
        for dx in (0.0, 0.05):
            p.part(tube([(0.42 + dx, -0.1), (0.5 + dx, -0.24)], [0.022, 0.014]), bands[2], rim=0.04)
    else:
        def deco(d, p):
            for i in range(14):
                y = -0.65 + i * 0.1
                p.line([(-0.3, y), (0.3, y)], bands[i % 3], 26, d)
        p.part(tube(path(lambda u: (0.03 * math.sin(u * 4), -0.62 + 1.2 * u), 20), [0.04 + 0.15 * blob(u, 0.5, 0.8) for u in [i / 19.0 for i in range(20)]]), bands[0], deco, rim=0.04)
        for i in range(12):
            y = -0.45 + i * 0.07
            for s in (-1, 1):
                p.part(tube([(s * 0.06, y), (s * 0.18, y - 0.04)], [0.025, 0.018]), bands[(i + 1) % 3], rim=0.04)
        for s in (-1, 1):
            p.part(tube([(s * 0.04, 0.5), (s * 0.1, 0.64)], [0.022, 0.014]), bands[2], rim=0.04)
make('Fish_Pit_SockEel', oddsock_nudibranch)

def clerk_pistolshrimp(p, side):
    # a neat grey pistol shrimp: one great snapping claw nearly as big as itself, one small claw, feelers, a tail fan
    shell, claw, dark = C('9aa0a8'), C('b4bac2'), C('5a6068')
    if side:
        p.part([(-0.55, 0.02), (-0.72, -0.08), (-0.74, 0.1), (-0.56, 0.08)], dim(shell, 0.1), rim=0.04)
        segs = []
        body = spindle(-0.58, 0.3, lambda t: 0.06 + 0.1 * blob(t, 0.6, 0.6), lambda t: 0.05 + 0.08 * blob(t, 0.6, 0.6))
        p.part(body, shell, lambda d, p: [p.line([(x, -0.14), (x - 0.02, 0.12)], dim(shell, 0.2), 4, d) for x in (-0.4, -0.28, -0.16, -0.04)], rim=0.04)
        p.part(tube([(0.25, 0.05), (0.42, 0.14)], [0.05, 0.06]), claw, rim=0.04)
        p.part(ell(0.6, 0.16, 0.22, 0.12, 0.1), claw, rim=0.04)
        p.part([(0.72, 0.1), (0.88, 0.12), (0.86, 0.2), (0.72, 0.22)], dim(claw, 0.1), rim=0.04)
        for a in (-0.5, -0.3):
            p.line(path(lambda u: (0.3 + 0.6 * u * math.cos(a), -0.06 + 0.6 * u * math.sin(a)), 8), dark, 3)
        p.eye(0.27, -0.06, 0.025, OL, False)
    else:
        p.part([(0, -0.55), (-0.16, -0.72), (0, -0.66), (0.16, -0.72)], dim(shell, 0.1), rim=0.04)
        p.part(tube(path(lambda u: (0, -0.58 + 0.9 * u), 12), [0.06 + 0.08 * blob(u, 0.6, 0.6) for u in [i / 11.0 for i in range(12)]]), shell, lambda d, p: [p.line([(-0.14, y), (0.14, y)], dim(shell, 0.2), 4, d) for y in (-0.4, -0.28, -0.16, -0.04)], rim=0.04)
        p.part(tube([(0.1, 0.25), (0.22, 0.38)], [0.05, 0.06]), claw, rim=0.04)
        p.part(ell(0.28, 0.58, 0.13, 0.22, 0.2), claw, rim=0.04)
        p.part(tube([(-0.08, 0.25), (-0.14, 0.42)], [0.03, 0.03]), claw, rim=0.04)
        p.part(ell(-0.15, 0.5, 0.04, 0.08), claw, rim=0.04)
        for s in (-1, 1):
            p.line(path(lambda u: (s * (0.03 + 0.25 * u), 0.32 + 0.5 * u), 8), dark, 3)
            p.dot(s * 0.05, 0.3, 0.02, OL)
make('Fish_Pit_ClerkCrab', clerk_pistolshrimp)

def moth_seabutterfly(p, side):
    # a sea butterfly: a tiny dusty grey snail-body with two broad wings grown from its foot, dusted like a moth
    body, wing, dust = C('8a8682'), C('b8b2aa', 220), C('6a6662')
    rnd = __import__('random').Random(141)
    for s in (-1, 1):
        if side:
            # two wings raised in a V over the little body, the far one a little behind and darker
            w = [(0.1, 0.02)] + ell(0.02 + 0.12 * s, -0.36, 0.26, 0.34, -0.35 + 0.25 * s, 40, math.pi * 0.35, math.pi * 2.15) + [(0.2, 0.02)]
        else:
            w = [(s * 0.04, 0.12)] + ell(s * 0.36, 0.14, 0.32, 0.26, s * -0.25, 40, (math.pi * 0.75 if s > 0 else -math.pi * 0.25), (math.pi * 2.55 if s > 0 else math.pi * 1.55)) + [(s * 0.04, 0.32)]
        spots = [(rnd.uniform(-0.6, 0.6), rnd.uniform(-0.6, 0.4)) for i in range(14)]
        p.part(w, wing if (not side or s > 0) else dim(wing, 0.15), lambda d, p, spots=spots: [p.dot(x, y, 0.03, dust, d) for x, y in spots], rim=0.03)
    if side:
        p.part(ell(0.12, 0.08, 0.2, 0.09, 0.3), body, rim=0.04)
        p.dot(0.28, 0.12, 0.018, OL)
    else:
        p.part(ell(0, 0.22, 0.07, 0.22), body, rim=0.04)
        for s in (-1, 1): p.dot(s * 0.03, 0.4, 0.015, OL)
make('Fish_Pit_MothJelly', moth_seabutterfly)

def nightporter_triggerfish(p, side):
    # a big dark triggerfish: deep diamond body, small high eye, beak teeth, a trigger spine, braid lines on its sides
    skin, braid, fin, tooth = C('2a2e3e'), C('c8c4a8'), C('3a3e52'), C('f0ead8')
    B = Body(-0.5, 0.62, lambda t: 0.06 + 0.34 * blob(t, 0.55, 0.9), lambda t: 0.05 + 0.32 * blob(t, 0.5, 0.9), lambda t: 0.04 + 0.12 * blob(t, 0.55, 0.8))
    caudal(p, side, B, 'lyre', fin, 0.75)
    if side:
        dorsal(p, True, B, 0.15, 0.42, 0.18, fin, 'flag')
        dorsal(p, True, B, 0.15, 0.42, 0.16, fin, 'flag', where='bot')
        x, y = B.M(True)(0.62, -1)
        p.part([(x - 0.06, y + 0.03), (x - 0.02, y - 0.2), (x + 0.03, y - 0.19), (x + 0.04, y + 0.03)], fin, rim=0.04)
    else:
        side_fin(p, False, B, 0.62, 0.14, fin)
    def deco(d, p):
        M = B.M(side)
        if side:
            for k, v in enumerate((-0.4, 0.0, 0.4)):
                p.line([M(0.1 + t / 16.0 * 0.6, v + 0.15 * math.sin(t / 16.0 * math.pi)) for t in range(17)], braid, 5, d)
        else:
            for s in (-1, 1):
                p.line([M(0.15 + t / 16.0 * 0.6, s * 0.7) for t in range(17)], braid, 5, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco, rim=0.04)
    if side:
        p.eye(0.4, -0.16, 0.035)
        for k in range(3): p.line([(0.6 + k * 0.01, -0.02 + k * 0.02), (0.65 + k * 0.01, -0.01 + k * 0.02)], tooth, 5)
    else:
        for s in (-1, 1): p.eye(s * 0.08, 0.4, 0.028)
make('Fish_Pit_NightPorter', nightporter_triggerfish)

def pocketwatch_scallop(p, side):
    # a scallop with a round brass shell like a watch case, fine ribs, two ears at the hinge, a row of little blue eyes
    brass, rib, eye = C('c8a040'), C('a88028'), C('3a8ae8')
    if side:
        p.part(ell(0.0, 0.0, 0.55, 0.12, 0, 64, math.pi, 2 * math.pi) + [(0.55, 0.0)], brass, rim=0.04)
        p.part(ell(0.0, 0.0, 0.55, 0.1, 0, 64, 0, math.pi), dim(brass, 0.1), rim=0.04)
        for k in range(9): p.dot(-0.45 + k * 0.11, 0.0, 0.022, eye, ol=OL)
        p.part([(-0.2, -0.1), (-0.25, -0.2), (0.25, -0.2), (0.2, -0.1)], brass, rim=0.04)
    else:
        def deco(d, p):
            for k in range(15):
                a = math.pi * 0.15 + k * math.pi * 0.7 / 14
                p.line([(0, -0.38), (0.6 * math.cos(a), -0.38 + 0.8 * math.sin(a))], rib, 5, d)
        fan = [(0, -0.38)] + [(0.58 * math.cos(a), -0.38 + 0.82 * math.sin(a)) for a in [math.pi * 0.12 + k * math.pi * 0.76 / 30 for k in range(31)]]
        p.part([(-0.3, -0.3), (-0.28, -0.48), (0.28, -0.48), (0.3, -0.3)], brass, rim=0.04)
        p.part(fan, brass, deco, rim=0.04)
        p.part(ell(0, -0.52, 0.05, 0.04), rib, rim=0.04)
make('Fish_Pit_WatchSnail', pocketwatch_scallop)

def unclaimed_walrus(p, side):
    # a vast grey walrus, wrinkled, whiskered and tusked, a pale luggage-label patch on its back; stubs of fore-flippers,
    # the body narrowing to its tail flippers
    skin, fold, label, tusk = C('8c7e78'), C('6e625e'), C('e8dcc0'), C('f4eedc')
    if side: stubs(p, [(0.18, 0.27)], [(0.27, 0.24)], skin, (0.13, 0.06), -0.35)
    else: stubs(p, [(-0.34, 0.18), (0.34, 0.18)], [], skin, (0.13, 0.065), [0.5, -0.5])
    if side:
        merged(p, [
            lambda e: ell(-0.1, 0.02, 0.58 - e, 0.27 - e, 0.0, 96),
            lambda e: ell(0.42, -0.02, 0.24 - e, 0.21 - e, 0.0, 64),
            lambda e: tube([(-0.6, 0.06), (-0.82, 0.1)], [0.12 - e, 0.06 - e]),
        ], skin, lambda d, p: [p.line(path(lambda u: (x + 0.02 * math.sin(u * 3), -0.2 + 0.4 * u), 6), fold, 4, d) for x in (-0.45, -0.3, -0.15, 0.0, 0.15)])
        p.part([(-0.86, 0.06), (-0.96, -0.02), (-0.95, 0.2), (-0.84, 0.14)], fold, rim=0.04)
        p.part([(-0.2, -0.24), (0.05, -0.26), (0.06, -0.14), (-0.18, -0.12)], label, lambda d, p: p.dot(-0.15, -0.19, 0.015, fold, d), rim=0.03)
        p.part(ell(0.6, 0.06, 0.13, 0.1), lit(skin, 0.1), rim=0.04)
        for k in range(5): p.dot(0.58 + k * 0.03, 0.06 + 0.01 * (k % 2), 0.008, OL)
        p.part(tube([(0.56, 0.12), (0.55, 0.42)], [0.03, 0.015]), tusk, rim=0.04)
        p.part(tube([(0.64, 0.12), (0.64, 0.4)], [0.028, 0.014]), tusk, rim=0.04)
        p.eye(0.5, -0.08, 0.02, OL, False)
    else:
        merged(p, [
            lambda e: ell(0, -0.12, 0.33 - e, 0.55 - e, 0.0, 96),
            lambda e: ell(0, 0.42, 0.22 - e, 0.2 - e, 0.0, 64),
            lambda e: tube([(0, -0.6), (0, -0.78)], [0.12 - e, 0.06 - e]),
        ], skin, lambda d, p: [p.line(path(lambda u: (-0.28 + 0.56 * u, y + 0.02 * math.sin(u * 3)), 6), fold, 4, d) for y in (-0.45, -0.3, -0.15, 0.0)])
        p.part([(0, -0.78), (-0.2, -0.92), (0, -0.84), (0.2, -0.92)], fold, rim=0.04)
        p.part([(-0.12, -0.3), (0.12, -0.3), (0.12, -0.12), (-0.12, -0.12)], label, rim=0.03)
        p.part(ell(0, 0.58, 0.15, 0.1), lit(skin, 0.1), rim=0.04)
        for s in (-1, 1):
            p.part(tube([(s * 0.06, 0.64), (s * 0.07, 0.92)], [0.028, 0.014]), tusk, rim=0.04)
            p.eye(s * 0.1, 0.44, 0.02, OL, False)
make('Fish_Pit_UnclaimedWhale', unclaimed_walrus, 0.5)

# ------------------------------------------------------------------ redesign 5 (9 Dec): the drowned bathhouse
def loofah_star(p, side):
    # a cushion star: puffed into a soft pentagon, pale cream, nubbled all over like a dried loofah
    skin, nub, edge = C('ecdcb4'), C('d2bc8c'), C('c8a878')
    rnd = __import__('random').Random(151)
    pent = lambda r, e: ell(0, 0, r - e, r - e, -math.pi / 2, 80, bump=lambda a: 1 + 0.13 * math.cos(5 * a))
    if side:
        nubs = [(rnd.uniform(-0.55, 0.55), rnd.uniform(-0.2, 0.04)) for i in range(50)]
        p.part(ell(0, 0.05, 0.62, 0.26, 0, 72, math.pi, 2 * math.pi) + [(0.62, 0.1), (-0.62, 0.1)], skin, lambda d, p: [p.dot(x, y, 0.016, nub, d) for x, y in nubs], rim=0.04)
        p.line([(-0.6, 0.08), (0.6, 0.08)], edge, 6)
    else:
        nubs = [(rnd.uniform(-0.6, 0.6), rnd.uniform(-0.6, 0.6)) for i in range(120)]
        def deco(d, p):
            for x, y in nubs: p.dot(x, y, 0.017, nub, d)
            for k in range(5):
                a = -math.pi / 2 + k * 2 * math.pi / 5
                p.line([(0.08 * math.cos(a), 0.08 * math.sin(a)), (0.55 * math.cos(a), 0.55 * math.sin(a))], lit(skin, 0.2), 10, d)
        p.part(pent(0.6, 0), skin, deco, rim=0.04)
        p.dot(0, 0, 0.04, edge)
make('Fish_Pit_LoofahCrab', loofah_star)

def towel_flatworm(p, side):
    # a flatworm broad and thin as a bath towel: white, thick and nubbled, ruffled at the edges, two little tentacle folds
    skin, nub, ruffle = C('f4f2ec'), C('dcd8cc'), C('e8e4da')
    rnd = __import__('random').Random(161)
    if side:
        out = [(-0.75 + 1.5 * u, -0.03 - 0.04 * math.sin(u * math.pi) + 0.03 * math.sin(u * 30)) for u in [i / 60.0 for i in range(61)]]
        out += [(0.75 - 1.5 * u, 0.04 + 0.02 * math.sin(u * 30)) for u in [i / 60.0 for i in range(61)]]
        p.part(out, skin, rim=0.04)
        p.part(tube([(0.68, -0.04), (0.74, -0.12)], [0.025, 0.015]), skin, rim=0.04)
    else:
        edge = ell(0, 0, 0.5, 0.78, 0, 140, bump=lambda a: 1 + 0.035 * math.sin(a * 13))
        nubs = [(rnd.uniform(-0.4, 0.4), rnd.uniform(-0.65, 0.65)) for i in range(90)]
        def deco(d, p):
            for x, y in nubs:
                if x * x / 0.18 + y * y / 0.5 < 0.85: p.dot(x, y, 0.014, nub, d)
            p.line(ell(0, 0, 0.44, 0.71, 0, 120, bump=lambda a: 1 + 0.035 * math.sin(a * 13)) + [(0.44, 0.0)], ruffle, 6, d)
        p.part(edge, skin, deco, rim=0.03)
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.68, 0.05, 0.07, s * 0.4), ruffle, rim=0.04)
            p.dot(s * 0.05, 0.6, 0.012, OL)
make('Fish_Pit_TowelRay', towel_flatworm)

def steam_lungfish(p, side):
    # a lungfish: long grey eel-shaped body, a long tapering tail fin fringe, four thread-thin fins, a blunt head
    skin, spot, fin, steam = C('7c8278'), C('5e6458'), C('9aa092', 200), C('f0f0f0', 70)
    rnd = __import__('random').Random(171)
    if side:
        sp = path(lambda u: (-0.85 + 1.6 * u, 0.1 * math.sin(u * math.pi * 1.6)), 40)
    else:
        sp = path(lambda u: (0.2 * math.sin(u * math.pi * 1.6), -0.85 + 1.6 * u), 40)
    rr = [0.015 + 0.08 * min(1.0, u * 2.2) * (1 - 0.15 * u) for u in [i / 39.0 for i in range(40)]]
    for i in (24, 12):
        x, y = sp[i]
        for s in ((1,) if side else (-1, 1)):
            if side: p.line(path(lambda u: (x - 0.2 * u, y + rr[i] + 0.15 * u), 6), fin, 4)
            else: p.line(path(lambda u: (x + s * (rr[i] + 0.15 * u), y - 0.2 * u), 6), fin, 4)
    p.part(tube(sp, [r + 0.03 for r in rr[:-1]] + [0.02]), fin, ol=True, rim=0.04)
    spots = [sp[i] for i in range(6, 38, 3)]
    p.part(tube(sp, rr), skin, lambda d, p: [p.dot(x + rnd.uniform(-0.02, 0.02), y + rnd.uniform(-0.02, 0.02), 0.018, spot, d) for x, y in spots], rim=0.04)
    hx, hy = sp[-1]
    if side: p.dot(hx - 0.03, hy - 0.03, 0.013, OL)
    else:
        for s in (-1, 1): p.dot(hx + s * 0.04, hy - 0.03, 0.012, OL)
    for i in range(5): p.dot(hx - 0.1 - i * 0.1 + rnd.uniform(-0.05, 0.05), hy - 0.2 - i * 0.05, 0.04 + i * 0.01, steam)
make('Fish_Pit_SteamEel', steam_lungfish)

def scald_barracuda(p, side):
    # a barracuda straight as a pipe, boiled pink-red, darker bars, an underslung jaw full of fangs, two small dorsals
    skin, bar, fin, tooth = C('e0705a'), C('b84a3c'), C('c85a48'), C('fbf6ee')
    B = Body(-0.72, 0.92, lambda t: 0.03 + 0.09 * blob(t, 0.55, 0.5), lambda t: 0.03 + 0.08 * blob(t, 0.55, 0.5), lambda t: 0.03 + 0.07 * blob(t, 0.55, 0.5))
    caudal(p, side, B, 'fork', fin, 0.7)
    dorsal(p, side, B, 0.55, 0.62, 0.1, fin, 'tri')
    dorsal(p, side, B, 0.22, 0.3, 0.08, fin, 'tri')
    dorsal(p, side, B, 0.22, 0.3, 0.07, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.7, 0.1, fin)
    def deco(d, p):
        M = B.M(side)
        for t in [0.15 + k * 0.08 for k in range(8)]:
            if side: p.line([M(t, -0.9), M(t + 0.03, 0.1)], bar, 7, d)
            else:
                for s in (-1, 1): p.line([M(t, s * 0.95), M(t + 0.03, s * 0.3)], bar, 6, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco, rim=0.04)
    if side:
        p.part([(0.78, 0.0), (0.98, 0.03), (0.78, 0.07)], skin, rim=0.04)
        for k in range(5): p.line([(0.74 + k * 0.045, 0.0), (0.745 + k * 0.045, -0.035)], tooth, 4)
        p.eye(0.76, -0.035, 0.022)
    else:
        for s in (-1, 1): p.eye(s * 0.05, 0.78, 0.018)
make('Fish_Pit_ScaldShark', scald_barracuda)

def plug_seasquirt(p, side):
    # a sea squirt: a squat black rubbery barrel the size of a bath plug, two short spouts on top, a holdfast foot
    skin, spout, rim_c = C('26242a'), C('3a3640'), C('5a5662')
    if side:
        p.part(ell(0, 0.28, 0.3, 0.06), rim_c, rim=0.04)
        p.part(tube([(0, 0.26), (0, -0.2)], [0.26, 0.22]), skin, lambda d, p: p.line([(-0.12, -0.15), (-0.1, 0.2)], lit(skin, 0.15), 8, d), rim=0.04)
        for x, a in ((-0.1, -0.2), (0.12, 0.25)):
            p.part(tube([(x, -0.3), (x + 0.4 * a, -0.48)], [0.07, 0.055]), spout, rim=0.04)
            p.part(ell(x + 0.4 * a, -0.5, 0.055, 0.025, a), C('120f14'), rim=0.02)
    else:
        p.part(ell(0, 0, 0.32, 0.32), skin, lambda d, p: p.line(ell(0, 0, 0.27, 0.27, 0, 40, 3.6, 5.2), lit(skin, 0.15), 8, d), rim=0.04)
        for x, y in ((-0.12, 0.08), (0.12, -0.08)):
            p.part(ell(x, y, 0.09, 0.09), spout, rim=0.04)
            p.part(ell(x, y, 0.05, 0.05, bump=lambda a: 1 + 0.25 * math.cos(4 * a)), C('120f14'), rim=0.02)
make('Fish_Pit_PlugSnail', plug_seasquirt)

def bath_hippo(p, side):
    # a vast old grey hippopotamus, pink about the ears, eyes and mouth, whiskered; stub legs
    skin, pink, whisk = C('8e8a96'), C('e0a0a0'), C('3a3640')
    if side: stubs(p, [(-0.5, 0.33), (0.2, 0.33)], [(-0.42, 0.3), (0.28, 0.3)], skin, (0.09, 0.1))
    else: stubs(p, [(-0.38, -0.48), (0.38, -0.48), (-0.36, 0.2), (0.36, 0.2)], [], skin, (0.09, 0.08))
    if side:
        merged(p, [
            lambda e: ell(-0.12, 0.04, 0.6 - e, 0.3 - e, 0.0, 96),
            lambda e: ell(0.46, 0.02, 0.3 - e, 0.22 - e, 0.05, 64),
            lambda e: ell(0.62, 0.1, 0.2 - e, 0.16 - e, 0.0, 48),
        ], skin, lambda d, p: p.line([(-0.6, 0.18), (0.4, 0.2)], lit(skin, 0.12), 14, d))
        p.part(ell(-0.74, 0.0, 0.05, 0.03, 0.5), skin, rim=0.04)
        p.part(ell(0.42, -0.2, 0.045, 0.04), pink, rim=0.04)
        p.part(ell(0.5, -0.14, 0.04, 0.035), lit(skin, 0.1), rim=0.04)
        p.eye(0.5, -0.15, 0.022, OL, False)
        p.part(ell(0.78, -0.02, 0.06, 0.04), lit(skin, 0.1), rim=0.04)
        p.dot(0.8, -0.03, 0.014, OL)
        p.line([(0.5, 0.2), (0.78, 0.18)], pink, 6)
        for k in range(4): p.dot(0.66 + k * 0.04, 0.1, 0.008, whisk)
    else:
        merged(p, [
            lambda e: ell(0, -0.14, 0.4 - e, 0.6 - e, 0.0, 96),
            lambda e: ell(0, 0.48, 0.25 - e, 0.2 - e, 0.0, 64),
            lambda e: ell(0, 0.66, 0.22 - e, 0.14 - e, 0.0, 48),
        ], skin)
        p.part(ell(0, -0.76, 0.03, 0.06), skin, rim=0.04)
        for s in (-1, 1):
            p.part(ell(s * 0.16, 0.36, 0.05, 0.045), pink, rim=0.04)
            p.part(ell(s * 0.1, 0.45, 0.045, 0.04), lit(skin, 0.1), rim=0.04)
            p.eye(s * 0.1, 0.45, 0.02, OL, False)
            p.dot(s * 0.08, 0.74, 0.02, OL)
            for k in range(3): p.dot(s * (0.12 + k * 0.03), 0.66, 0.008, whisk)
make('Fish_Pit_BathMatron', bath_hippo, 0.5)

# ------------------------------------------------------------------ redesign 6 (9 Dec): the drowned clockworks
def cog_limpet(p, side):
    # a limpet: a low brass cone, ribbed from the point to the rim, the rim cut into square teeth like a cog
    brass, rib, rim_c = C('c8a04a'), C('a07c30'), C('e0c070')
    cog = lambda a: 1.0 + (0.09 if math.sin(14 * a) > 0 else 0.0)
    if side:
        cone = [(-0.58, 0.12)] + path(lambda u: (-0.58 + 1.16 * u, 0.12 - 0.42 * math.sin(u * math.pi) ** 0.8 * (1 - 0.25 * u)), 40)[1:-1] + [(0.58, 0.12)]
        def deco(d, p):
            for k in range(-4, 5): p.line([(-0.12, -0.27), (k * 0.13, 0.1)], rib, 6, d)
        p.part(cone, brass, deco, rim=0.04)
        band = [(-0.62, 0.1), (0.62, 0.1), (0.62, 0.19), (-0.62, 0.19)]
        p.part(band, rim_c, lambda d, p: [p.line([(x, 0.1), (x, 0.19)], rib, 6, d) for x in [-0.55 + i * 0.1 for i in range(12)]], rim=0.04)
        p.dot(-0.12, -0.28, 0.035, lit(brass, 0.3))
    else:
        def deco(d, p):
            for k in range(18):
                a = k * 2 * math.pi / 18
                p.line([(-0.05, -0.08), (-0.05 + 0.5 * math.cos(a), -0.08 + 0.5 * math.sin(a))], rib, 6, d)
            p.line(ell(-0.03, -0.05, 0.32, 0.32, 0, 48) + [(0.29, -0.05)], rib, 4, d)
        p.part(ell(0, 0, 0.62, 0.62, 0, 140, bump=cog), rim_c, rim=0.04)
        p.part(ell(0, 0, 0.53, 0.53, 0, 80), brass, deco, rim=0.04)
        p.dot(-0.05, -0.08, 0.05, lit(brass, 0.3))
make('Fish_Pit_Cogfish', cog_limpet)

def tick_firefly(p, side):
    # a sea firefly (an ostracod): a bean of a two-halved brass shell, the hinge along the top, a notch at the front
    # where two feathery antennae row out; one dark eye inside; a blink of blue light
    shell, seam, ant, glow = C('d4ac58'), C('9c7a34'), C('8a6a3a'), C('6ad8ff', 110)
    if side:
        for r, a in ((0.42, 50), (0.3, 80)): p.dot(-0.05, 0.02, r, C('6ad8ff', a))
        for a in (-0.5, -0.2):
            sp = path(lambda u: (0.42 + 0.3 * u, 0.04 + a * 0.5 * u + 0.08 * u * u), 10)
            p.line(sp, ant, 5)
            for x, y in sp[3::2]: p.line([(x, y), (x + 0.03, y + 0.07)], ant, 3)
        shape = ell(0, 0, 0.48, 0.32, 0, 90, bump=lambda a: 1 - (0.25 * math.exp(-((a - 0.15) ** 2) / 0.02)))
        def deco(d, p):
            p.line(path(lambda u: (-0.42 + 0.8 * u, -0.25 + 0.06 * math.sin(u * math.pi)), 20), seam, 5, d)
            p.line(ell(-0.05, 0.02, 0.3, 0.2, 0, 40, 2.4, 4.0), lit(shell, 0.35), 7, d)
        p.part(shape, shell, deco, rim=0.04)
        p.dot(0.3, -0.06, 0.05, C('1a2030'))
        p.dot(0.31, -0.07, 0.015, C('bff4ff'))
    else:
        for r, a in ((0.4, 50), (0.28, 80)): p.dot(0, -0.03, r, C('6ad8ff', a))
        for s in (-1, 1):
            sp = path(lambda u: (s * (0.06 + 0.3 * u), 0.4 + 0.25 * u - 0.1 * u * u), 10)
            p.line(sp, ant, 5)
            for x, y in sp[3::2]: p.line([(x, y), (x + s * 0.06, y + 0.02)], ant, 3)
        p.part(ell(0, 0, 0.28, 0.46, 0, 80), shell, lambda d, p: p.line([(0, -0.46), (0, 0.46)], seam, 5, d), rim=0.04)
        p.dot(0, 0.3, 0.05, C('1a2030'))
make('Fish_Pit_TickCrab', tick_firefly)

def pendulum_sea_lily(p, side):
    # a sea lily (a crinoid): a small bronze cup, a long jointed stalk trailing behind it, and ten feathered arms
    # streaming out round it as it swings
    stalk, cup, arm, pin = C('8a5c30'), C('b07840'), C('c88c50'), C('e0b078')
    def feather(sp, w=5):
        # the arm as one soft feather: a pale fringe drawn as a wide tapered band, the arm down its middle
        p.part(tube(sp, taper(len(sp), 0.06, 0.02)), pin, lambda d, p: [p.line([sp[i], sp[i + 1]], lit(pin, 0.2), 2, d) for i in range(0, len(sp) - 1, 2)], rim=0.03)
        p.part(tube(sp, taper(len(sp), 0.022, 0.008)), arm, ol=False, rim=0.03)
    if side:
        st = path(lambda u: (0.25 - 1.05 * u, 0.06 * math.sin(u * math.pi * 1.5)), 30)
        p.part(tube(st, taper(30, 0.035, 0.025)), stalk, lambda d, p: [p.line([(x, y - 0.035), (x, y + 0.035)], dim(stalk, 0.3), 3, d) for x, y in st[1::2]], rim=0.04)
        for k, a in enumerate([-1.3, -0.75, -0.2, 0.35, 0.9, 1.4]):
            feather(path(lambda u: (0.32 + 0.55 * u * math.cos(a * 0.8) - 0.12 * u * u, 0.55 * u * math.sin(a * 0.8) + 0.1 * u * u * (1 if a > 0 else -0.5)), 12))
        p.part(ell(0.3, 0.0, 0.1, 0.12), cup, lambda d, p: [p.line([(0.22 + 0.04 * i, -0.1), (0.22 + 0.04 * i, 0.1)], dim(cup, 0.25), 3, d) for i in range(4)], rim=0.04)
    else:
        st = path(lambda u: (0.05 * math.sin(u * math.pi * 1.5), 0.25 - 1.05 * u), 30)
        p.part(tube(st, taper(30, 0.035, 0.025)), stalk, lambda d, p: [p.line([(x - 0.035, y), (x + 0.035, y)], dim(stalk, 0.3), 3, d) for x, y in st[1::2]], rim=0.04)
        for k in range(10):
            a = math.pi / 2 + (k - 4.5) * 0.62
            feather(path(lambda u: (0.6 * u * math.cos(a) + 0.08 * u * u * math.sin(a), 0.3 + 0.55 * u * math.sin(a) - 0.08 * u * u * math.cos(a)), 12))
        p.part(ell(0, 0.3, 0.12, 0.12, bump=lambda a: 1 + 0.12 * math.cos(5 * a)), cup, rim=0.04)
        p.dot(0, 0.3, 0.04, dim(cup, 0.3))
make('Fish_Pit_PendulumRay', pendulum_sea_lily, 0.6)

def cuckoo_toadfish(p, side):
    # a toadfish: a broad flat head with a wide frowning mouth and eyes on top, fleshy tassels round the chin, a short
    # first dorsal of three hollow spines, a long soft second dorsal and anal fin, big round pectorals, a round tail;
    # pale, barred red
    skin, bar, fin, tassel = C('ecdcc4'), C('c04838'), C('d8a088'), C('e8c0a8')
    B = Body(-0.68, 0.72, lambda t: 0.03 + 0.2 * blob(t, 0.8, 0.45, 1.3), lambda t: 0.03 + 0.17 * blob(t, 0.78, 0.45, 1.3),
             lambda t: 0.03 + 0.24 * blob(t, 0.82, 0.5, 0.9))
    caudal(p, side, B, 'round', fin, 0.75)
    dorsal(p, side, B, 0.12, 0.6, 0.11, fin, 'low', spines=dim(fin, 0.3))
    dorsal(p, side, B, 0.12, 0.5, 0.1, fin, 'low', where='bot')
    if side:
        M = B.M(True)
        for k in range(3):
            x, y = M(0.66 + k * 0.05, -1)
            p.part(tube([(x, y + 0.02), (x - 0.03, y - 0.13 + k * 0.02)], [0.02, 0.008]), C('9a3a2e'), rim=0.03)
    side_fin(p, side, B, 0.72, 0.2, fin)
    def deco(d, p):
        M = B.M(side)
        for t in (0.15, 0.32, 0.5, 0.68):
            if side: p.line([M(t, -0.95), M(t - 0.04, 0.4)], bar, 12, d)
            else:
                for s in (-1, 1): p.line([M(t, s * 0.95), M(t - 0.03, s * 0.25)], bar, 10, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco, rim=0.04)
    if side:
        p.line(path(lambda u: (0.56 + 0.17 * u, 0.04 - 0.03 * math.sin(u * math.pi)), 10), C('6a2a22'), 5)
        for k in range(4): p.part(tube([(0.5 + k * 0.06, 0.1), (0.48 + k * 0.06, 0.17)], [0.018, 0.01]), tassel, rim=0.03)
        p.eye(0.6, -0.1, 0.03)
    else:
        for s in (-1, 1):
            p.eye(s * 0.08, 0.56, 0.028)
            for k in range(3): p.part(tube([(s * (0.18 + k * 0.03), 0.6 - k * 0.07), (s * (0.26 + k * 0.03), 0.62 - k * 0.07)], [0.015, 0.008]), tassel, rim=0.03)
make('Fish_Pit_CuckooEel', cuckoo_toadfish)

class Shrunk(object):
    # draws through another picture, every point scaled toward the middle
    def __init__(self, p, k): self.p, self.k = p, k
    def _s(self, pts): return [(x * self.k, y * self.k) for x, y in pts]
    def part(self, pts, col, deco=None, **kw): return self.p.part(self._s(pts), col, deco and (lambda d, q: deco(d, Shrunk(q, self.k))), **kw)
    def line(self, pts, col, w, d=None): return self.p.line(self._s(pts), col, w, d)
    def dot(self, x, y, r, col, d=None, ol=None): return self.p.dot(x * self.k, y * self.k, r * self.k, col, d, ol)
    def eye(self, x, y, r, *a): return self.p.eye(x * self.k, y * self.k, r * self.k, *a)
    def shine(self, x, y, r, col): return self.p.shine(x * self.k, y * self.k, r * self.k, col)

def ratchet_mantis(p, side):
    # a mantis shrimp: a long banded body of overlapping plates ending in a spread tail fan, a hinged head with two eyes
    # on stalks, two clubbed forelimbs folded under the front like cocked springs; stubs of walking legs; steel-blue
    steel, band, club, eye = C('4a6c94'), C('2e4664'), C('8ab0d8'), C('3ac0a0')
    p = Shrunk(p, 0.86)
    if side:
        sp = path(lambda u: (-0.62 + 1.2 * u, 0.03 * math.sin(u * math.pi)), 30)
        rr = [0.1 + 0.03 * math.sin(u * math.pi * 0.9) for u in [i / 29.0 for i in range(30)]]
        p.part([(-0.6, -0.02), (-0.9, -0.2), (-0.95, -0.05), (-0.95, 0.08), (-0.9, 0.2), (-0.6, 0.04)], club, lambda d, p: [p.line([(-0.62, 0.01), (-0.92, y)], dim(club, 0.25), 3, d) for y in (-0.15, -0.05, 0.05, 0.15)], rim=0.04)
        stubs(p, [(x, 0.15) for x in (-0.1, 0.05, 0.2)], [(x + 0.04, 0.13) for x in (-0.1, 0.05, 0.2)], club, (0.03, 0.07), 0.25)
        p.part(tube(sp, rr), steel, lambda d, p: [p.line([(x, y - 0.14), (x + 0.02, y + 0.14)], band, 8, d) for x, y in sp[2:-6:3]], rim=0.04)
        p.part(ell(0.6, -0.01, 0.12, 0.1), steel, rim=0.04)
        for k, dx in enumerate((0.0, 0.05)):
            p.part(tube([(0.62 + dx, -0.08), (0.66 + dx, -0.22)], [0.018, 0.015]), steel, rim=0.03)
            p.part(ell(0.66 + dx, -0.25, 0.04, 0.03, 0.3), eye, rim=0.03)
            p.line([(0.65 + dx, -0.25), (0.68 + dx, -0.25)], OL, 3)
        p.part([(0.68, 0.0), (0.84, -0.05), (0.82, 0.03)], club, rim=0.03)
        p.part(tube([(0.5, 0.1), (0.36, 0.2), (0.56, 0.22)], [0.04, 0.035, 0.03]), club, rim=0.04)
        p.part(ell(0.6, 0.21, 0.05, 0.04), lit(club, 0.2), rim=0.04)
    else:
        sp = path(lambda u: (0.0, -0.62 + 1.2 * u), 30)
        rr = [0.12 + 0.03 * math.sin(u * math.pi * 0.9) for u in [i / 29.0 for i in range(30)]]
        p.part([(-0.04, -0.6), (-0.24, -0.88), (-0.08, -0.94), (0.08, -0.94), (0.24, -0.88), (0.04, -0.6)], club, lambda d, p: [p.line([(0, -0.62), (x, -0.92)], dim(club, 0.25), 3, d) for x in (-0.15, -0.05, 0.05, 0.15)], rim=0.04)
        for s in (-1, 1):
            p.part(tube([(s * 0.1, 0.42), (s * 0.22, 0.3), (s * 0.2, 0.5)], [0.04, 0.035, 0.03]), club, rim=0.04)
            p.part(ell(s * 0.2, 0.52, 0.04, 0.05), lit(club, 0.2), rim=0.04)
        stubs(p, [(s * 0.17, y) for y in (-0.05, 0.1, 0.25) for s in (-1, 1)], [], club, (0.07, 0.03))
        p.part(tube(sp, rr), steel, lambda d, p: [p.line([(x - 0.14, y), (x + 0.14, y + 0.02)], band, 8, d) for x, y in sp[2:-6:3]], rim=0.04)
        p.part(ell(0, 0.6, 0.12, 0.12), steel, rim=0.04)
        for s in (-1, 1):
            p.part(tube([(s * 0.05, 0.66), (s * 0.12, 0.78)], [0.018, 0.015]), steel, rim=0.03)
            p.part(ell(s * 0.13, 0.81, 0.035, 0.045, s * 0.3), eye, rim=0.03)
        p.part([(-0.06, 0.7), (0, 0.86), (0.06, 0.7)], club, rim=0.03)
make('Fish_Pit_RatchetShark', ratchet_mantis, 0.6)

def hourglass_peanut_worm(p, side):
    # a peanut worm: a fat pale body pinched in the middle like an hourglass, sand showing through it, a thin
    # proboscis out in front with a little crown of tentacles at its tip
    skin, sand, prob, crown = C('eadcb8', 225), C('c8a864'), C('dcc8a0'), C('f0e0c0')
    rnd = __import__('random').Random(181)
    def body(ax):
        f = (lambda x, y: (x, y)) if ax else (lambda x, y: (y, x))
        prb = [f(0.38 + 0.4 * u, 0.02 * math.sin(u * 6)) for u in [i / 11.0 for i in range(12)]]
        p.part(tube(prb, taper(12, 0.05, 0.03)), prob, lambda d, p: [p.line([(x - 0.03, y), (x + 0.03, y)] if not ax else [(x, y - 0.03), (x, y + 0.03)], dim(prob, 0.15), 3, d) for x, y in prb[1::2]], rim=0.04)
        tx, ty = prb[-1]
        for k in range(7):
            a = -1.2 + k * 0.4
            dx, dy = 0.08 * math.cos(a), 0.08 * math.sin(a)
            p.part(tube([(tx, ty), (tx + (dx if ax else dy), ty + (dy if ax else dx))], [0.012, 0.008]), crown, rim=0.025)
        grains = [f(rnd.uniform(-0.55, -0.15), rnd.uniform(-0.12, 0.16)) for i in range(40)] + [f(rnd.uniform(0.05, 0.35), rnd.uniform(0.05, 0.16)) for i in range(16)] + [f(rnd.uniform(-0.12, 0.02), rnd.uniform(-0.02, 0.05)) for i in range(5)]
        def deco(d, p):
            for x, y in grains: p.dot(x, y, 0.018, sand, d)
            for k in range(-5, 5):
                x = k * 0.09
                p.line([f(x, -0.2), f(x + 0.02, 0.2)], dim(skin, 0.08), 3, d)
        merged(p, [
            lambda e: [f(x, y) for x, y in ell(-0.35, 0.0, 0.3 - e, 0.24 - e, 0, 64)],
            lambda e: [f(x, y) for x, y in ell(0.2, 0.0, 0.22 - e, 0.19 - e, 0, 64)],
            lambda e: [f(x, y) for x, y in tube([(-0.2, 0.0), (0.05, 0.0)], [0.12 - e, 0.12 - e], False)],
        ], skin, deco)
    body(side)
make('Fish_Pit_HourglassSnail', hourglass_peanut_worm)

def grandfather_turtle(p, side):
    # a vast old turtle, the shell dark varnished wood seamed in gold like a clock face: twelve pale hour dots round
    # the rim, two gold hands from the middle; a wrinkled old head; four flippers like fins
    wood, grain, gold, hour, skin = C('5a3420'), C('46281a'), C('e0b848'), C('f4ead0'), C('8a8470')
    if side:
        p.part([(-0.3, 0.1), (-0.62, 0.22), (-0.5, 0.12)], skin, rim=0.04)
        p.part(ell(0.3, 0.18, 0.28, 0.07, 0.5), skin, rim=0.04)
        merged(p, [
            lambda e: tube([(0.45, 0.02), (0.62, -0.02), (0.72, -0.04)], [0.08 - e, 0.07 - e, 0.07 - e]),
            lambda e: ell(0.76, -0.05, 0.1 - e, 0.075 - e, 0.1),
        ], skin, lambda d, p: [p.line([(0.5 + k * 0.05, -0.04), (0.52 + k * 0.05, 0.06)], dim(skin, 0.2), 3, d) for k in range(3)])
        p.eye(0.8, -0.07, 0.018)
        p.line([(0.79, -0.01), (0.86, -0.02)], OL, 3)
        dome = [(-0.58, 0.1)] + path(lambda u: (-0.58 + 1.12 * u, 0.1 - 0.42 * math.sin(u * math.pi) ** 0.7), 40)[1:-1] + [(0.54, 0.1)]
        def deco(d, p):
            for k in range(1, 4): p.line(path(lambda u: (-0.55 + 1.06 * u, 0.1 - 0.42 * k / 4.0 * math.sin(u * math.pi) ** 0.7), 30), grain, 3, d)
            for x in (-0.3, 0.0, 0.28): p.line([(x, 0.1), (x * 0.9, -0.3)], gold, 4, d)
            for x in (-0.42, -0.15, 0.14, 0.4): p.dot(x, 0.03 - 0.22 * math.sin((x + 0.58) / 1.12 * math.pi) ** 0.7, 0.022, hour, d)
        p.part(dome, wood, deco, rim=0.04)
        p.part([(-0.6, 0.08), (0.56, 0.08), (0.56, 0.14), (-0.6, 0.14)], dim(wood, 0.2), lambda d, p: p.line([(-0.58, 0.11), (0.54, 0.11)], gold, 3, d), rim=0.04)
    else:
        for sx in (-1, 1):
            p.part(ell(sx * 0.44, 0.24, 0.26, 0.08, sx * 0.5), skin, rim=0.04)
            p.part(ell(sx * 0.36, -0.36, 0.16, 0.06, -sx * 0.6), skin, rim=0.04)
        p.part([(-0.05, -0.5), (0, -0.68), (0.05, -0.5)], skin, rim=0.04)
        merged(p, [
            lambda e: tube([(0, 0.4), (0, 0.6)], [0.08 - e, 0.07 - e]),
            lambda e: ell(0, 0.66, 0.085 - e, 0.1 - e),
        ], skin)
        for s in (-1, 1): p.eye(s * 0.05, 0.7, 0.016)
        def deco(d, p):
            for r in (0.36, 0.2): p.line(ell(0, 0, r, r * 1.15, 0, 60) + [(r, 0)], grain, 3, d)
            for k in range(12):
                a = k * math.pi / 6
                p.line([(0.13 * math.cos(a), 0.15 * math.sin(a)), (0.36 * math.cos(a), 0.41 * math.sin(a))], gold, 3, d)
                p.dot(0.42 * math.cos(a), 0.48 * math.sin(a), 0.028, hour, d)
            p.line([(0, 0), (0.0, -0.3)], gold, 9, d)
            p.line([(0, 0), (0.17, 0.08)], gold, 11, d)
            p.dot(0, 0, 0.04, gold, d)
        p.part(ell(0, 0, 0.5, 0.56, 0, 90), wood, deco, rim=0.04)
make('Fish_Pit_Grandfather', grandfather_turtle, 0.44)

# ------------------------------------------------------------------ redesign 7 (9 Dec): the drowned observatory
def lens_copepod(p, side):
    # a copepod clear as glass: a teardrop body, two great round lenses set in the front of the head like the ends of
    # a pair of field glasses, a red speck far back behind each, long feelers swept back, a little forked tail
    glass, edge, lens, red, hair = C('d8f0f4', 150), C('a8d0dc'), C('f4feff', 220), C('e03a3a'), C('b8d8e0')
    if side:
        for s in (-1, 1): p.line(path(lambda u: (0.42 - 0.9 * u, -0.12 + s * 0.02 - 0.18 * math.sin(u * 2.2) * (1 if s < 0 else 0.6)), 16), hair, 4)
        for y in (-0.05, 0.05): p.line([(-0.5, 0.02), (-0.82, y * 3)], hair, 4)
        p.part(tube(path(lambda u: (-0.55 + 0.25 * u, 0.02), 6), [0.03] * 6), glass, rim=0.04)
        p.part(ell(0.05, 0.0, 0.42, 0.2, 0, 80, bump=lambda a: 1 - 0.25 * max(0.0, -math.cos(a))), glass,
               lambda d, p: [p.line([(x, -0.17), (x, 0.17)], edge, 3, d) for x in (-0.2, -0.05, 0.1)], rim=0.03)
        p.part(ell(0.42, -0.02, 0.12, 0.12), lens, lambda d, p: p.line(ell(0.42, -0.02, 0.08, 0.08, 0, 24, 3.6, 5.0), C('ffffff'), 4, d), rim=0.03)
        p.dot(0.1, -0.04, 0.035, red)
    else:
        for s in (-1, 1):
            p.line(path(lambda u: (s * (0.1 + 0.65 * math.sin(u * 1.4)), 0.4 - 0.75 * u * u), 16), hair, 4)
            p.line([(s * 0.02, -0.55), (s * 0.12, -0.85)], hair, 4)
        p.part(tube(path(lambda u: (0, -0.42 - 0.18 * u), 6), [0.03] * 6), glass, rim=0.04)
        p.part(ell(0, 0.0, 0.2, 0.45, 0, 80, bump=lambda a: 1 - 0.25 * max(0.0, -math.sin(a))), glass,
               lambda d, p: [p.line([(-0.17, y), (0.17, y)], edge, 3, d) for y in (-0.25, -0.1, 0.05)], rim=0.03)
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.4, 0.1, 0.1), lens, lambda d, p, s=s: p.line(ell(s * 0.1, 0.4, 0.065, 0.065, 0, 24, 3.6, 5.0), C('ffffff'), 4, d), rim=0.03)
            p.dot(s * 0.07, 0.05, 0.035, red)
make('Fish_Pit_Lensfish', lens_copepod)

def orrery_brittle_star(p, side):
    # a brittle star: a round dark blue disc like a little sun, five long thin banded arms snaking out, each tipped
    # with a round coloured planet: pink, violet, yellow, blue, green
    disc, arm, band = C('243a78'), C('5a6ca4'), C('3e4e84')
    planets = [C('f08ab0'), C('a070e0'), C('f0d050'), C('58a8f0'), C('70d090')]
    if side:
        for k, (x1, h) in enumerate(((-0.78, 0.35), (-0.45, 0.5), (0.45, 0.48), (0.8, 0.32))):
            sp = path(lambda u: (x1 * u, 0.12 - h * math.sin(u * math.pi * 0.85) + 0.18 * u), 18)
            p.part(tube(sp, taper(18, 0.05, 0.022)), arm, lambda d, p, sp=sp: [p.line([(x, y - 0.03), (x, y + 0.03)], band, 3, d) for x, y in sp[2::2]], rim=0.035)
            x, y = sp[-1]
            p.part(ell(x, y, 0.06, 0.06), planets[k], rim=0.035)
            p.shine(x - 0.02, y - 0.02, 0.015, C('ffffff'))
        p.part(ell(0, 0.08, 0.24, 0.1, 0, 60, math.pi, 2 * math.pi) + [(0.24, 0.12), (-0.24, 0.12)], disc, rim=0.04)
        p.dot(0, 0.01, 0.04, lit(disc, 0.3))
    else:
        for k in range(5):
            a0 = -math.pi / 2 + k * 2 * math.pi / 5
            sp = path(lambda u: ((0.12 + 0.6 * u) * math.cos(a0 + 0.35 * math.sin(u * 3.0 + k)), (0.12 + 0.6 * u) * math.sin(a0 + 0.35 * math.sin(u * 3.0 + k))), 20)
            p.part(tube(sp, taper(20, 0.05, 0.02)), arm, lambda d, p, sp=sp: [p.line([sp[i - 1], sp[i]], band, 6, d) for i in range(2, 20, 3)], rim=0.035)
            x, y = sp[-1]
            p.part(ell(x, y, 0.065, 0.065), planets[k], rim=0.035)
            p.shine(x - 0.02, y - 0.02, 0.016, C('ffffff'))
        p.part(ell(0, 0, 0.2, 0.2, -math.pi / 2, 60, bump=lambda a: 1 + 0.1 * math.cos(5 * a)), disc,
               lambda d, p: [p.line([(0, 0), (0.15 * math.cos(-math.pi / 2 + k * 2 * math.pi / 5), 0.15 * math.sin(-math.pi / 2 + k * 2 * math.pi / 5))], lit(disc, 0.25), 6, d) for k in range(5)], rim=0.04)
        p.dot(0, 0, 0.05, C('f0d050'))
make('Fish_Pit_OrreryCrab', orrery_brittle_star)

def chart_wobbegong(p, side):
    # a wobbegong (a carpet shark): flat as a rug, a broad rounded head and wide mouth, broad pectoral and pelvic fins
    # spread flat, two small dorsals far back, a long low tail; night blue spotted with white star points
    skin, fin, star = C('1c2a54'), C('24345e'), C('f4f6ff')
    rnd = __import__('random').Random(191)
    B = Body(-0.56, 0.84, lambda t: 0.03 + 0.09 * blob(t, 0.65, 0.3), lambda t: 0.03 + 0.05 * blob(t, 0.65, 0.3),
             lambda t: 0.03 + 0.24 * blob(t, 0.85, 0.25, 0.8))
    caudal(p, side, B, 'trunc', fin, 0.6)
    dorsal(p, side, B, 0.22, 0.3, 0.09, fin, 'tri')
    dorsal(p, side, B, 0.34, 0.43, 0.1, fin, 'tri')
    pts = [(rnd.uniform(0.05, 0.95), rnd.uniform(-0.8, 0.8)) for i in range(42)]
    if side:
        side_fin(p, side, B, 0.66, 0.2, fin, angle=0.15)
    else:
        for t, sz in ((0.66, 0.24), (0.4, 0.14)):
            y = B.x(t)
            for s in (-1, 1):
                w = B.wide(t)
                p.part([(s * w * 0.8, y + 0.08), (s * (w + sz), y - sz * 0.2), (s * (w + sz * 0.8), y - sz * 0.8), (s * w * 0.8, y - sz * 0.6)], fin,
                       lambda d, p, s=s, y=y, w=w, sz=sz: [p.dot(s * (w + sz * 0.4), y - sz * 0.3, 0.012, star, d)], rim=0.04)
    def deco(d, p):
        M = B.M(side)
        for t, v in pts:
            if side and v > 0.2: continue
            p.dot(*M(t, v), r=0.008 + 0.006 * ((t * 7) % 1), col=star, d=d)
        for i in range(0, len(pts) - 1, 6):
            (t0, v0), (t1, v1) = pts[i], pts[i + 1]
            if abs(t1 - t0) < 0.2 and abs(v1 - v0) < 0.4 and not side: p.line([M(t0, v0), M(t1, v1)], C('8ea0d8', 120), 2, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco, rim=0.04)
    if side:
        p.eye(0.7, -0.05, 0.016)
        p.line([(0.7, 0.04), (0.8, 0.03)], OL, 3)
    else:
        for s in (-1, 1): p.eye(s * 0.12, 0.66, 0.016)
        p.line(ell(0, 0.72, 0.16, 0.06, 0, 20, 0.2, math.pi - 0.2), OL, 3)
make('Fish_Pit_ChartRay', chart_wobbegong, 0.6)

def comet_flying_fish(p, side):
    # a flying fish: slender and white, banded pale blue, its long pectoral fins spread like wings, a forked tail with
    # the lower lobe longer; a pale wake streaming behind like a comet's tail
    skin, band, wing, wake = C('f0f4f8'), C('7ab0e0'), C('a8d0f0', 220), C('ffffff', 50)
    B = Body(-0.55, 0.72, lambda t: 0.03 + 0.1 * blob(t, 0.62, 0.6), lambda t: 0.03 + 0.09 * blob(t, 0.6, 0.6), lambda t: 0.03 + 0.08 * blob(t, 0.62, 0.6))
    if side:
        for k in range(4): p.line([(-0.6, -0.04 + k * 0.03), (-0.98, -0.1 + k * 0.07)], wake, 10 - k * 2)
        bx, by = B.x(0), 0
        p.part([(bx + 0.06, -0.04), (bx - 0.28, -0.22), (bx - 0.18, 0.0), (bx - 0.42, 0.3), (bx + 0.06, 0.04)], wing, rim=0.04)
        p.part([(0.38, -0.02), (-0.2, -0.36), (-0.36, -0.3), (-0.1, -0.12), (0.3, 0.04)], wing,
               lambda d, p: [p.line([(0.34, 0.0), (x, -0.32 + (x + 0.3) * 0.2)], C('6a98c8'), 2, d) for x in (-0.28, -0.15, -0.02)], rim=0.04)
    else:
        for x in (-0.06, 0.0, 0.06): p.line([(x, -0.6), (x * 2.5, -0.98)], wake, 8)
        by = B.x(0)
        p.part([(-0.03, by + 0.05), (-0.16, by - 0.3), (0, by - 0.18), (0.16, by - 0.3), (0.03, by + 0.05)], wing, rim=0.04)
        for s in (-1, 1):
            p.part([(s * 0.06, 0.4), (s * 0.7, 0.12), (s * 0.74, -0.04), (s * 0.08, 0.2)], wing,
                   lambda d, p, s=s: [p.line([(s * 0.08, 0.32), (s * x, 0.1 - (x - 0.3) * 0.2)], C('6a98c8'), 2, d) for x in (0.4, 0.55, 0.68)], rim=0.04)
        for s in (-1, 1): p.part([(s * 0.05, -0.1), (s * 0.22, -0.3), (s * 0.05, -0.22)], wing, rim=0.04)
    def deco(d, p):
        M = B.M(side)
        for t in (0.2, 0.35, 0.5):
            if side: p.line([M(t, -0.95), M(t + 0.02, 0.6)], band, 8, d)
            else:
                for s in (-1, 1): p.line([M(t, s * 0.95), M(t + 0.02, s * 0.2)], band, 6, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco, rim=0.04)
    if side:
        p.eye(0.6, -0.03, 0.035)
    else:
        for s in (-1, 1): p.eye(s * 0.06, 0.58, 0.028)
make('Fish_Pit_CometEel', comet_flying_fish)

def eclipse_sea_lion(p, side):
    # a great sea lion black as the gap between stars, only its belly pale: a long sleek body on a long neck, a small
    # head with a pointed snout and a little rolled ear, whiskers; its fore flippers lie back like fins; tail flippers
    skin, belly, whisk = C('1c1c26'), C('8a8aa0'), C('c8c8d8')
    if side:
        merged(p, [
            lambda e: ell(-0.15, 0.04, 0.52 - e, 0.2 - e, 0.05, 96),
            lambda e: tube([(0.2, 0.0), (0.42, -0.12), (0.56, -0.16)], [0.15 - e, 0.11 - e, 0.09 - e]),
            lambda e: ell(0.64, -0.17, 0.12 - e, 0.08 - e, 0.08),
            lambda e: tube([(0.66, -0.15), (0.82, -0.12)], [0.06 - e, 0.035 - e]),
            lambda e: tube([(-0.6, 0.08), (-0.78, 0.12)], [0.09 - e, 0.05 - e]),
        ], skin, lambda d, p: p.line(path(lambda u: (-0.55 + 0.95 * u, 0.2 - 0.03 * math.sin(u * math.pi) - 0.14 * max(0.0, u - 0.7) / 0.3), 20), belly, 10, d))
        p.part([(-0.78, 0.1), (-0.96, -0.04), (-0.92, 0.12), (-0.98, 0.26), (-0.78, 0.15)], dim(skin, 0.0), rim=0.04)
        p.part(ell(0.08, 0.16, 0.2, 0.06, 0.5), lit(skin, 0.08), rim=0.04)
        p.part(tube([(0.56, -0.24), (0.54, -0.28)], [0.018, 0.012]), skin, rim=0.03)
        p.eye(0.66, -0.2, 0.02, C('6a6a88'))
        p.dot(0.84, -0.13, 0.014, OL)
        for k in range(3): p.line([(0.76, -0.11 + k * 0.012), (0.9, -0.14 + k * 0.03)], whisk, 2)
    else:
        merged(p, [
            lambda e: ell(0, -0.12, 0.22 - e, 0.52 - e, 0.0, 96),
            lambda e: tube([(0, 0.3), (0, 0.55)], [0.14 - e, 0.09 - e]),
            lambda e: ell(0, 0.62, 0.09 - e, 0.13 - e),
            lambda e: tube([(0, 0.7), (0, 0.82)], [0.05 - e, 0.035 - e]),
            lambda e: tube([(0, -0.6), (0, -0.74)], [0.09 - e, 0.05 - e]),
        ], skin, lambda d, p: p.line([(0, -0.5), (0, 0.4)], lit(skin, 0.06), 10, d))
        p.part([(0, -0.74), (-0.22, -0.95), (-0.05, -0.86), (0, -0.8), (0.05, -0.86), (0.22, -0.95)], skin, rim=0.04)
        for s in (-1, 1):
            p.part(ell(s * 0.3, 0.12, 0.2, 0.06, s * -0.7), lit(skin, 0.08), rim=0.04)
            p.eye(s * 0.06, 0.64, 0.02, C('6a6a88'))
            for k in range(3): p.line([(s * 0.03, 0.8), (s * (0.14 + k * 0.02), 0.78 + k * 0.03)], whisk, 2)
        p.dot(0, 0.85, 0.016, OL)
make('Fish_Pit_EclipseShark', eclipse_sea_lion, 0.55)

def moon_abalone(p, side):
    # an abalone: a round flat ear of a shell, pale as the moon, the spiral at one end, a row of holes glowing along
    # one side; a dark frilled mantle edge with little tentacles drawn partway over it (the moon waning)
    shell, ridge, hole, mantle, tent, halo = C('e8ecf4'), C('c8ccd8'), C('c8f0ff'), C('4a5a5a'), C('6a7a78'), C('e0f4ff', 50)
    if side:
        p.dot(0, -0.05, 0.62, halo)
        p.part(ell(0, 0.1, 0.62, 0.1), mantle, lambda d, p: [p.line([(x, 0.12), (x + 0.03, 0.22)], tent, 4, d) for x in [-0.55 + i * 0.1 for i in range(12)]], rim=0.04)
        dome = [(-0.56, 0.08)] + path(lambda u: (-0.56 + 1.1 * u, 0.08 - 0.26 * math.sin(u * math.pi) ** 0.6 * (1 - 0.35 * u)), 40)[1:-1] + [(0.54, 0.08)]
        p.part(dome, shell, lambda d, p: [p.line(path(lambda u, k=k: (-0.5 + 1.0 * u, 0.06 - k * 0.06 * math.sin(u * math.pi) ** 0.6 * (1 - 0.35 * u)), 20), ridge, 3, d) for k in (1, 2, 3)], rim=0.04)
        for k in range(5): p.dot(-0.3 + k * 0.14, -0.14 + 0.02 * k, 0.025, hole)
    else:
        p.dot(0, 0, 0.66, halo)
        p.part(ell(0, 0, 0.5, 0.62, 0.15, 90, bump=lambda a: 1.08 + 0.02 * math.sin(a * 30)), mantle, rim=0.04)
        for k in range(26):
            a = k * 2 * math.pi / 26
            x, y = 0.54 * math.cos(a), 0.66 * math.sin(a)
            p.line([(x, y), (x * 1.12, y * 1.12)], tent, 4)
        def deco(d, p):
            for k in range(1, 5): p.line(ell(0.1 - 0.025 * k, -0.18 + 0.05 * k, 0.1 * k, 0.12 * k, 0.15, 40, 0, 1.6 * math.pi), ridge, 3, d)
            for k in range(6): p.dot(0.34 - k * 0.04, -0.3 + k * 0.13, 0.03, hole, d)
            p.part(ell(-0.25, 0.05, 0.25, 0.48, 0.15, 60, -math.pi / 2, math.pi / 2), dim(mantle, 0.0, ), ol=False) if False else None
        p.part(ell(0, 0, 0.46, 0.58, 0.15, 90), shell, deco, rim=0.04)
        p.part(ell(-0.33, 0.04, 0.17, 0.52, 0.15, 60, math.pi / 2, 3 * math.pi / 2) , C('4a5a5a', 200), rim=0.03)
        p.dot(0.14, -0.38, 0.04, lit(shell, 0.4))
make('Fish_Pit_MoonSnail', moon_abalone)

def astronomer_narwhal(p, side):
    # a vast old narwhal, grey and mottled all over with pale spots like a night sky, glowing faintly; a rounded head,
    # a long spiralled tusk, small flippers, a ridge for a back fin, broad flukes
    skin, spot, tusk, halo = C('7c848e'), C('dce4ee'), C('f2ecd8'), C('d8f0ff', 45)
    rnd = __import__('random').Random(201)
    B = Body(-0.7, 0.42, lambda t: 0.04 + 0.17 * blob(t, 0.6, 0.22, 0.8), lambda t: 0.04 + 0.15 * blob(t, 0.6, 0.22, 0.8),
             lambda t: 0.04 + 0.16 * blob(t, 0.6, 0.22, 0.8))
    pts = [(rnd.uniform(0.08, 0.96), rnd.uniform(-0.8, 0.8)) for i in range(32)]
    if side:
        p.dot(-0.1, 0.0, 0.62, halo)
        p.part(tube(path(lambda u: (0.42 + 0.56 * u, 0.04 - 0.08 * u), 16), taper(16, 0.03, 0.006)), tusk,
               lambda d, p: [p.line([(0.46 + k * 0.06, 0.06 - 0.009 * k), (0.49 + k * 0.06, 0.0 - 0.009 * k)], dim(tusk, 0.2), 3, d) for k in range(8)], rim=0.03)
        bx = B.x(0)
        p.part([(bx + 0.06, -0.03), (bx - 0.14, -0.2), (bx - 0.24, -0.16), (bx - 0.08, 0.0), (bx - 0.24, 0.16), (bx - 0.14, 0.2), (bx + 0.06, 0.03)], skin, rim=0.04)
    else:
        p.dot(0, -0.1, 0.62, halo)
        p.part(tube(path(lambda u: (0.02, 0.42 + 0.52 * u), 16), taper(16, 0.03, 0.006)), tusk,
               lambda d, p: [p.line([(0.0, 0.46 + k * 0.06), (0.05, 0.49 + k * 0.06)], dim(tusk, 0.2), 3, d) for k in range(8)], rim=0.03)
        by = B.x(0)
        p.part([(-0.03, by + 0.06), (-0.3, by - 0.12), (-0.24, by - 0.2), (0, by - 0.1), (0.24, by - 0.2), (0.3, by - 0.12), (0.03, by + 0.06)], skin, rim=0.04)
    side_fin(p, side, B, 0.72, 0.12, skin, angle=0.8)
    def deco(d, p):
        M = B.M(side)
        for t, v in pts: p.dot(*M(t, v), r=0.012 + 0.012 * ((t * 13) % 1), col=spot, d=d)
        if side: p.line([M(t / 10.0 * 0.3 + 0.3, -0.92) for t in range(11)], dim(skin, 0.2), 4, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco, rim=0.04)
    if side:
        p.eye(0.32, 0.0, 0.025, C('a8b8c8'))
        p.line([(0.36, 0.08), (0.42, 0.07)], OL, 3)
    else:
        for s in (-1, 1): p.eye(s * 0.12, 0.3, 0.022, C('a8b8c8'))
make('Fish_Pit_Astronomer', astronomer_narwhal, 0.46)

# ------------------------------------------------------------------ redesign 8 (9 Dec): the drowned nursery
def cradle_lancelet(p, side):
    # a lancelet: a sliver of glass pointed at both ends, no eyes, no proper fins, only a low fold along the back that
    # runs round the tail; the muscle blocks show through it as a row of chevrons; a little hood of bristles at the mouth
    glass, fold, chev, hood = C('e4f0f0', 170), C('d0e4e8', 120), C('7a98a8'), C('c8dce0')
    if side:
        p.part(spindle(-0.8, 0.72, lambda t: 0.02 + 0.13 * blob(t, 0.45, 0.8, 0.7), lambda t: 0.02 + 0.1 * blob(t, 0.4, 0.8, 0.7)), fold, rim=0.03)
        def deco(d, p):
            for k in range(14):
                x = -0.55 + k * 0.085
                p.line([(x + 0.03, -0.06), (x, 0.0), (x + 0.03, 0.06)], chev, 3, d)
            p.line([(-0.7, 0.0), (0.66, 0.0)], lit(glass, 0.3), 3, d)
        p.part(spindle(-0.74, 0.8, lambda t: 0.01 + 0.08 * blob(t, 0.5, 0.7, 0.8), lambda t: 0.01 + 0.07 * blob(t, 0.5, 0.7, 0.8)), glass, deco, rim=0.03)
        for k in range(5): p.line([(0.66, 0.03), (0.72 + k * 0.012, 0.09 + k * 0.006)], hood, 2)
    else:
        p.part(tube(path(lambda u: (0.0, -0.8 + 1.6 * u), 30), [0.015 + 0.07 * blob(u, 0.45, 0.8, 0.7) for u in [i / 29.0 for i in range(30)]]), fold, rim=0.03)
        def deco(d, p):
            for k in range(14):
                y = -0.55 + k * 0.085
                p.line([(-0.04, y + 0.03), (0, y), (0.04, y + 0.03)], chev, 3, d)
        p.part(tube(path(lambda u: (0.0, -0.74 + 1.54 * u), 30), [0.01 + 0.05 * blob(u, 0.5, 0.7, 0.8) for u in [i / 29.0 for i in range(30)]]), glass, deco, rim=0.03)
        for s in (-1, 0, 1): p.line([(0.0, 0.76), (s * 0.04, 0.84)], hood, 2)
make('Fish_Pit_CradleFry', cradle_lancelet)

def rattle_boxfish(p, side):
    # a boxfish: a hard little box of six-sided plates with only its fins, tail and pouting mouth sticking out; pink,
    # mottled paler; big round eyes
    skin, plate, fin, mot = C('f0a0b0'), C('d07888'), C('f8c8d0', 230), C('fad4dc')
    rnd = __import__('random').Random(211)
    def hexes(d, p, x0, x1, y0, y1):
        for i in range(7):
            for j in range(5):
                x = x0 + (x1 - x0) * (i + 0.5 * (j % 2)) / 6.5
                y = y0 + (y1 - y0) * j / 4.0
                p.line(ell(x, y, 0.055, 0.055, 0, 7) + [(x + 0.055, y)], plate, 3, d)
        for k in range(14): p.dot(rnd.uniform(x0, x1), rnd.uniform(y0, y1), 0.025, mot, d)
    if side:
        p.part([(-0.42, -0.04), (-0.72, -0.2), (-0.78, 0.0), (-0.72, 0.2), (-0.42, 0.04)], fin, rim=0.04)
        p.part([(-0.2, -0.26), (-0.3, -0.38), (-0.1, -0.3)], fin, rim=0.04)
        p.part([(-0.2, 0.26), (-0.3, 0.38), (-0.1, 0.3)], fin, rim=0.04)
        box = [(-0.45, -0.12), (-0.3, -0.27), (0.35, -0.28), (0.52, -0.1), (0.54, 0.1), (0.38, 0.27), (-0.3, 0.27), (-0.45, 0.12)]
        p.part(box, skin, lambda d, p: hexes(d, p, -0.35, 0.4, -0.2, 0.2), rim=0.04)
        p.part(ell(0.15, 0.1, 0.1, 0.05, 0.6), fin, rim=0.03)
        p.part(ell(0.57, 0.04, 0.04, 0.035), lit(skin, 0.1), rim=0.03)
        p.eye(0.38, -0.08, 0.06)
    else:
        p.part([(-0.04, -0.42), (-0.16, -0.72), (0, -0.66), (0.16, -0.72), (0.04, -0.42)], fin, rim=0.04)
        box = [(-0.16, -0.46), (0.16, -0.46), (0.26, -0.3), (0.26, 0.36), (0.16, 0.52), (-0.16, 0.52), (-0.26, 0.36), (-0.26, -0.3)]
        p.part(box, skin, lambda d, p: hexes(d, p, -0.2, 0.2, -0.36, 0.42), rim=0.04)
        for s in (-1, 1):
            p.part(ell(s * 0.33, 0.12, 0.1, 0.05, s * 0.6), fin, rim=0.03)
            p.eye(s * 0.2, 0.36, 0.055)
        p.part(ell(0, 0.56, 0.04, 0.035), lit(skin, 0.1), rim=0.03)
make('Fish_Pit_RattleCrab', rattle_boxfish)

def barnacle_mobile(p, side):
    # a scrap of driftwood hung with goose barnacles: each a pale pink almond of plates on a long dusky stalk, a little
    # feathered fan combing out of the top; they hang and sway like the toy over a cot
    wood, grain, stalk, shell, seam, fan = C('8a6a48'), C('6a4e34'), C('5a4650'), C('f4d8d8'), C('c8a0a8'), C('e8d0b8')
    def barnacle(x0, y0, x1, y1):
        p.part(tube(path(lambda u: (x0 + (x1 - x0) * u + 0.03 * math.sin(u * 3), y0 + (y1 - y0) * u), 10), taper(10, 0.04, 0.03)), stalk, rim=0.035)
        a = math.atan2(y1 - y0, x1 - x0)
        cx, cy = x1 + 0.1 * math.cos(a), y1 + 0.1 * math.sin(a)
        tx, ty = x1 + 0.2 * math.cos(a), y1 + 0.2 * math.sin(a)
        for k in range(5):
            b = a + (k - 2) * 0.28
            p.line(path(lambda u: (tx + 0.12 * u * math.cos(b) - 0.04 * u * u * math.sin(b), ty + 0.12 * u * math.sin(b) + 0.04 * u * u * math.cos(b)), 5), fan, 3)
        p.part(ell(cx, cy, 0.11, 0.065, a), shell, lambda d, p: [p.line([(cx - 0.09 * math.cos(a), cy - 0.09 * math.sin(a)), (cx + 0.1 * math.cos(a), cy + 0.1 * math.sin(a))], seam, 3, d), p.line([(cx + 0.02 * math.sin(a), cy - 0.02 * math.cos(a)), (cx - 0.05 * math.sin(a), cy + 0.05 * math.cos(a))], seam, 3, d)], rim=0.035)
    if side:
        for x0, x1, y1 in ((-0.45, -0.55, 0.35), (-0.25, -0.22, 0.5), (-0.02, 0.05, 0.3), (0.2, 0.18, 0.55), (0.42, 0.55, 0.38)):
            barnacle(x0, -0.32, x1, y1)
        p.part(tube(path(lambda u: (-0.66 + 1.32 * u, -0.38 + 0.03 * math.sin(u * 5)), 20), [0.07] * 20), wood,
               lambda d, p: [p.line(path(lambda u, k=k: (-0.6 + 1.2 * u, -0.4 + k * 0.025 + 0.01 * math.sin(u * 9 + k)), 12), grain, 3, d) for k in (0, 1)], rim=0.04)
    else:
        for k in range(7):
            a = k * 2 * math.pi / 7 + 0.3
            barnacle(0.25 * math.cos(a) * (1.6 if abs(math.cos(a)) > 0.5 else 0.5), 0.0 + 0.1 * math.sin(a), 0.45 * math.cos(a), 0.4 * math.sin(a))
        p.part(tube(path(lambda u: (-0.55 + 1.1 * u, 0.02 * math.sin(u * 5)), 20), [0.08] * 20), wood,
               lambda d, p: [p.line(path(lambda u, k=k: (-0.5 + 1.0 * u, -0.03 + k * 0.03 + 0.01 * math.sin(u * 9 + k)), 12), grain, 3, d) for k in (0, 1, 2)], rim=0.04)
make('Fish_Pit_MobileJelly', barnacle_mobile)

def lullaby_pipefish(p, side):
    # a pipefish: long and thin as a pencil, ringed all along like a jointed reed, soft lilac with darker rings, a long
    # tube of a snout, a little fan tail and one small soft back fin
    skin, ring, fin = C('d0b8e8'), C('9a80c0'), C('e8dcf4', 220)
    if side: sp = path(lambda u: (-0.82 + 1.5 * u, 0.12 * math.sin(u * math.pi * 1.3 + 0.4)), 40)
    else: sp = path(lambda u: (0.12 * math.sin(u * math.pi * 1.3 + 0.4), -0.82 + 1.5 * u), 40)
    rr = [0.02 + 0.045 * blob(u, 0.72, 0.5, 0.6) for u in [i / 39.0 for i in range(40)]]
    tx, ty = sp[0]
    if side: p.part(ell(tx - 0.06, ty, 0.07, 0.06), fin, lambda d, p: [p.line([(tx, ty), (tx - 0.12, ty + k * 0.03)], ring, 2, d) for k in (-1, 0, 1)], rim=0.03)
    else: p.part(ell(tx, ty - 0.06, 0.05, 0.07), fin, rim=0.03)
    if side:
        x, y = sp[20]
        p.part([(x - 0.12, y - 0.03), (x - 0.06, y - 0.12), (x + 0.08, y - 0.1), (x + 0.1, y - 0.03)], fin, rim=0.03)
    p.part(tube(sp, rr), skin, lambda d, p: [p.line([(sp[i][0], sp[i][1] - rr[i]), (sp[i][0], sp[i][1] + rr[i])] if side else [(sp[i][0] - rr[i], sp[i][1]), (sp[i][0] + rr[i], sp[i][1])], ring, 4, d) for i in range(2, 33, 2)], rim=0.035)
    hx, hy = sp[-1]
    if side:
        p.part(tube([(hx - 0.02, hy), (hx + 0.2, hy + 0.01)], [0.025, 0.016]), skin, rim=0.03)
        p.eye(hx - 0.03, hy - 0.015, 0.02)
    else:
        p.part(tube([(hx, hy - 0.02), (hx + 0.01, hy + 0.2)], [0.025, 0.016]), skin, rim=0.03)
        for s in (-1, 1): p.eye(hx + s * 0.035, hy - 0.04, 0.016)
make('Fish_Pit_LullabyEel', lullaby_pipefish)

def bogey_frogfish(p, side):
    # a frogfish: a lumpy round body all warts and fringes, dark green-grey with a pale belly, a huge upturned mouth,
    # a little lure on a rod over the snout, small eyes, fan fins tucked at its sides; it creeps, it does not swim
    skin, wart, belly, fin, mouth = C('3a4a3e'), C('2a362c'), C('8e9a82'), C('4a5a4c'), C('1a1412')
    rnd = __import__('random').Random(221)
    lumpy = lambda a: 1 + 0.04 * math.sin(a * 11) + 0.025 * math.sin(a * 23 + 1)
    if side:
        p.part([(-0.45, -0.05), (-0.75, -0.22), (-0.8, 0.0), (-0.72, 0.2), (-0.45, 0.08)], fin, rim=0.04)
        p.part(path(lambda u: (-0.35 + 0.5 * u, -0.38 - 0.1 * math.sin(u * math.pi) * (1 + 0.3 * math.sin(u * 20))), 16) + [(0.15, -0.3), (-0.35, -0.3)], fin, rim=0.04)
        warts = [(rnd.uniform(-0.4, 0.4), rnd.uniform(-0.3, 0.1)) for i in range(26)]
        def deco(d, p):
            p.part(ell(0.0, 0.22, 0.4, 0.14), belly, ol=False)
            for x, y in warts: p.dot(x, y, 0.025, wart, d)
        p.part(ell(0, 0, 0.5, 0.4, 0, 120, bump=lumpy), skin, deco, rim=0.04)
        p.part(ell(0.42, -0.06, 0.15, 0.06, -0.45), mouth, rim=0.04)
        p.line(ell(0.42, -0.06, 0.15, 0.06, -0.45, 20, 0.3, math.pi - 0.3), belly, 5)
        p.part(ell(0.05, 0.3, 0.16, 0.08, -0.4, bump=lambda a: 1 + 0.15 * math.sin(a * 6)), fin, rim=0.04)
        p.line(path(lambda u: (0.32 + 0.12 * u, -0.34 - 0.12 * u + 0.08 * u * u), 6), C('8e7a62'), 4)
        p.dot(0.44, -0.38, 0.03, C('d8c070'))
        p.eye(0.26, -0.26, 0.03)
    else:
        p.part([(-0.04, -0.42), (-0.22, -0.74), (0, -0.66), (0.22, -0.74), (0.04, -0.42)], fin, rim=0.04)
        for s in (-1, 1): p.part(ell(s * 0.48, 0.1, 0.14, 0.09, s * -0.4, bump=lambda a: 1 + 0.15 * math.sin(a * 6)), fin, rim=0.04)
        warts = [(rnd.uniform(-0.35, 0.35), rnd.uniform(-0.4, 0.35)) for i in range(34)]
        p.part(ell(0, 0, 0.42, 0.5, 0, 120, bump=lumpy), skin, lambda d, p: [p.dot(x, y, 0.025, wart, d) for x, y in warts], rim=0.04)
        p.part(ell(0, 0.46, 0.28, 0.1, 0, 40, 0, math.pi), mouth, rim=0.04)
        p.line(path(lambda u: (0.0, 0.3 + 0.2 * u), 6), C('8e7a62'), 4)
        p.dot(0, 0.52, 0.03, C('d8c070'))
        for s in (-1, 1): p.eye(s * 0.15, 0.26, 0.03)
make('Fish_Pit_BogeyShark', bogey_frogfish, 0.58)

def nightlight_oyster(p, side):
    # an oyster: a rough frilly lump of a shell in uneven layers, warm orange, glowing softly from the gap between its
    # valves like the little lamp left on by a bed
    shell, layer, glow, halo = C('d8804a'), C('b0603a'), C('ffd890'), C('ffb060', 55)
    frill = lambda a: 1 + 0.06 * math.sin(a * 9) + 0.04 * math.sin(a * 17 + 2)
    if side:
        p.dot(0, 0, 0.6, halo)
        p.part(ell(0.0, 0.08, 0.55, 0.16, 0.05, 90, bump=frill), dim(shell, 0.1), rim=0.04)
        p.part([(-0.5, 0.02), (0.55, 0.0), (0.55, 0.06), (-0.5, 0.08)], glow, rim=0.02)
        p.part(ell(0.0, -0.06, 0.55, 0.18, -0.05, 90, math.pi, 2 * math.pi, bump=frill) + [(0.55, 0.0), (-0.55, 0.02)], shell,
               lambda d, p: [p.line(ell(-0.05, 0.0, 0.5 - k * 0.1, 0.16 - k * 0.03, 0, 30, math.pi + 0.2, 2 * math.pi - 0.2), layer, 3, d) for k in range(4)], rim=0.04)
    else:
        p.dot(0, 0, 0.62, halo)
        p.part(ell(0.02, 0.0, 0.42, 0.58, 0.2, 100, bump=frill), glow, rim=0.03)
        def deco(d, p):
            for k in range(1, 5): p.line(ell(-0.04 + k * 0.01, -0.12 + k * 0.03, 0.36 - k * 0.07, 0.5 - k * 0.1, 0.2, 50, bump=frill), layer, 3, d)
        p.part(ell(0.0, 0.0, 0.38, 0.54, 0.2, 100, bump=frill), shell, deco, rim=0.04)
make('Fish_Pit_NightlightSnail', nightlight_oyster)

def nursemaid_manatee(p, side):
    # a vast old manatee: a great grey wrinkled body, a round paddle of a tail, two small flippers, a round blunt muzzle
    # whiskered all over, little eyes; pale old scars across her back
    skin, fold, scar, whisk = C('8a8a84'), C('6e6e68'), C('c8c8c0'), C('e8e4d8')
    if side:
        merged(p, [
            lambda e: ell(-0.08, 0.0, 0.55 - e, 0.27 - e, 0.0, 96),
            lambda e: ell(0.46, 0.02, 0.2 - e, 0.17 - e, 0.0, 64),
            lambda e: tube([(-0.55, 0.02), (-0.7, 0.04)], [0.14 - e, 0.08 - e]),
        ], skin, lambda d, p: [[p.line(path(lambda u, x=x: (x + 0.02 * math.sin(u * 3), -0.22 + 0.44 * u), 6), fold, 3, d) for x in (-0.4, -0.25, -0.1, 0.05, 0.2)],
                                p.line([(-0.3, -0.2), (0.0, -0.24)], scar, 4, d), p.line([(-0.15, -0.14), (0.1, -0.22)], scar, 4, d)])
        p.part(ell(-0.84, 0.06, 0.18, 0.06, 0.05), fold, rim=0.04)
        p.part(ell(0.3, 0.22, 0.14, 0.05, 0.6), fold, rim=0.04)
        p.part(ell(0.64, 0.06, 0.08, 0.1), lit(skin, 0.1), lambda d, p: [p.dot(0.62 + (k % 3) * 0.03, 0.02 + (k // 3) * 0.035, 0.008, OL, d) for k in range(9)], rim=0.04)
        for k in range(4): p.line([(0.68, 0.02 + k * 0.03), (0.78, -0.02 + k * 0.05)], whisk, 2)
        p.eye(0.5, -0.06, 0.016, OL, False)
    else:
        merged(p, [
            lambda e: ell(0, -0.08, 0.3 - e, 0.55 - e, 0.0, 96),
            lambda e: ell(0, 0.46, 0.17 - e, 0.2 - e, 0.0, 64),
            lambda e: tube([(0, -0.55), (0, -0.7)], [0.14 - e, 0.08 - e]),
        ], skin, lambda d, p: [[p.line(path(lambda u, y=y: (-0.26 + 0.52 * u, y + 0.02 * math.sin(u * 3)), 6), fold, 3, d) for y in (-0.4, -0.25, -0.1, 0.05, 0.2)],
                                p.line([(-0.12, -0.3), (0.1, -0.05)], scar, 4, d), p.line([(0.02, -0.38), (0.16, -0.2)], scar, 4, d)])
        p.part(ell(0, -0.84, 0.2, 0.15), fold, rim=0.04)
        for s in (-1, 1):
            p.part(ell(s * 0.36, 0.22, 0.14, 0.05, s * -0.5), fold, rim=0.04)
            p.eye(s * 0.1, 0.5, 0.016, OL, False)
            for k in range(3): p.line([(s * 0.06, 0.66 + k * 0.02), (s * 0.18, 0.66 + k * 0.05)], whisk, 2)
        p.part(ell(0, 0.64, 0.1, 0.07), lit(skin, 0.1), rim=0.04)
make('Fish_Pit_Nursemaid', nursemaid_manatee, 0.5)

# ------------------------------------------------------------------ redesign 9 (9 Dec): the sea's post office
def stamp_mudskipper(p, side):
    # a mudskipper: a long blunt-headed body, red above and cream below like an old stamp, two bulging eyes up on top
    # of the head, a tall spotted sail of a first back fin and a long second one, fleshy pectoral fins, a round tail
    red, cream, fin, spot = C('d83a3a'), C('f4e8d0'), C('f0b0a0', 230), C('a02828')
    B = Body(-0.68, 0.72, lambda t: 0.04 + 0.13 * blob(t, 0.72, 0.35, 0.9), lambda t: 0.04 + 0.11 * blob(t, 0.7, 0.35, 0.9), lambda t: 0.04 + 0.12 * blob(t, 0.75, 0.35, 0.9))
    caudal(p, side, B, 'round', fin, 0.65)
    if side:
        M = B.M(True)
        x0, y0 = M(0.52, -1); x1, y1 = M(0.66, -1)
        p.part([(x0, y0 + 0.02)] + ell((x0 + x1) / 2, y0 - 0.12, (x1 - x0) * 0.6, 0.12, 0, 24, math.pi, 2 * math.pi) + [(x1, y1 + 0.02)], fin, lambda d, p: [p.dot(x0 + 0.05 + k * 0.03, y0 - 0.06 - (k % 2) * 0.08, 0.016, spot, d) for k in range(4)], rim=0.04)
    dorsal(p, side, B, 0.1, 0.45, 0.09, fin, 'low')
    dorsal(p, side, B, 0.12, 0.4, 0.06, fin, 'low', where='bot')
    side_fin(p, side, B, 0.7, 0.16, fin)
    def deco(d, p):
        M = B.M(side)
        if side: p.line([M(t / 20.0 * 0.95 + 0.02, 0.55) for t in range(21)], cream, 16, d)
        for k in range(8):
            t = 0.12 + k * 0.1
            if side: p.dot(*M(t, -0.4 + 0.2 * (k % 2)), r=0.016, col=spot, d=d)
            else: p.dot(*M(t, 0.3 * (1 if k % 2 else -1)), r=0.016, col=spot, d=d)
    p.part(B.side_pts() if side else B.top_pts(), red, deco, rim=0.04)
    if side:
        for dx in (0.0, 0.05):
            p.part(ell(0.56 + dx, -0.16, 0.05, 0.05), red, rim=0.03)
            p.eye(0.565 + dx, -0.175, 0.03)
        p.line([(0.6, 0.04), (0.7, 0.05)], OL, 3)
    else:
        for s in (-1, 1):
            p.part(ell(s * 0.05, 0.56, 0.05, 0.05), red, rim=0.03)
            p.eye(s * 0.05, 0.56, 0.032)
make('Fish_Pit_Stampfish', stamp_mudskipper)

def franking_paddlefish(p, side):
    # a paddlefish: a shark-shaped body, deep ink blue mottled paler, a long flat paddle of a snout with a round end
    # (dark at the tip, like a franking mark), a tail with the upper lobe longer
    ink, mot, fin, mark = C('1e2a50'), C('3a4a78'), C('2a3864'), C('0c1020')
    rnd = __import__('random').Random(231)
    B = Body(-0.72, 0.32, lambda t: 0.03 + 0.12 * blob(t, 0.55, 0.55), lambda t: 0.03 + 0.1 * blob(t, 0.55, 0.55), lambda t: 0.03 + 0.11 * blob(t, 0.55, 0.55))
    if side:
        bx = B.x(0)
        p.part([(bx + 0.06, -0.03), (bx - 0.28, -0.3), (bx - 0.18, -0.04), (bx - 0.14, 0.12), (bx + 0.06, 0.04)], fin, rim=0.04)
        p.part(tube([(0.28, 0.0), (0.6, -0.02), (0.86, -0.03)], [0.03, 0.022, 0.022]), ink, lambda d, p: p.dot(0.84, -0.03, 0.018, mark, d), rim=0.03)
    else:
        by = B.x(0)
        p.part([(-0.03, by + 0.05), (-0.14, by - 0.3), (0, by - 0.18), (0.1, by - 0.22), (0.03, by + 0.05)], fin, rim=0.04)
        p.part(tube(path(lambda u: (0.0, 0.26 + 0.62 * u), 14), [0.05 + 0.07 * min(1.0, u * 1.6) for u in [i / 13.0 for i in range(14)]]), ink,
               lambda d, p: [p.dot(0, 0.86, 0.05, mark, d), p.line([(0, 0.3), (0, 0.8)], mot, 3, d)], rim=0.03)
    dorsal(p, side, B, 0.3, 0.42, 0.12, fin, 'tri')
    dorsal(p, side, B, 0.3, 0.4, 0.07, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.7, 0.14, fin)
    mots = [(rnd.uniform(0.1, 0.9), rnd.uniform(-0.7, 0.7)) for i in range(18)]
    p.part(B.side_pts() if side else B.top_pts(), ink, lambda d, p: [p.dot(*B.M(side)(t, v), r=0.02, col=mot, d=d) for t, v in mots], rim=0.04)
    if side: p.eye(0.24, -0.03, 0.016, C('8aa0d0'))
    else:
        for s in (-1, 1): p.eye(s * 0.07, 0.24, 0.014, C('8aa0d0'))
make('Fish_Pit_FrankingCrab', franking_paddlefish)

def envelope_mussel(p, side):
    # a great mussel: a long rounded wedge of two cream shells, faint spots, growth lines; from above the two valves meet
    # down the middle and their edges fold like the flap of an envelope; a pale foot peeping out
    shell, line, spot, foot = C('ece0c4'), C('c8b894'), C('d8c8a4'), C('e8b8a0')
    rnd = __import__('random').Random(241)
    if side:
        out = path(lambda u: (-0.7 + 1.4 * u, -0.05 - 0.2 * math.sin(u * math.pi) ** 0.8 * (1 + 0.3 * u) + 0.06 * u), 30)
        out += path(lambda u: (0.7 - 1.4 * u, 0.12 + 0.03 * math.sin(u * math.pi) - 0.06 * (1 - u)), 30)
        p.part(ell(0.1, 0.14, 0.14, 0.04), foot, rim=0.03)
        spots = [(rnd.uniform(-0.5, 0.5), rnd.uniform(-0.15, 0.08)) for i in range(14)]
        def deco(d, p):
            for k in range(1, 4): p.line(path(lambda u, k=k: (-0.68 + 1.36 * u * (1 - 0.1 * k), 0.1 - k * 0.07 * math.sin(u * math.pi) ** 0.8 * (1 + 0.3 * u)), 20), line, 3, d)
            for x, y in spots: p.dot(x, y, 0.014, spot, d)
        p.part(out, shell, deco, rim=0.04)
    else:
        spots = [(rnd.uniform(-0.25, 0.25), rnd.uniform(-0.5, 0.5)) for i in range(18)]
        def deco(d, p):
            p.line([(0, -0.62), (0, 0.66)], line, 4, d)
            p.line([(-0.28, -0.3), (0, 0.15), (0.28, -0.3)], line, 4, d)
            p.line([(-0.25, 0.25), (0, 0.15), (0.25, 0.25)], line, 3, d)
            for x, y in spots: p.dot(x, y, 0.014, spot, d)
        p.part(ell(0, 0.02, 0.3, 0.66, 0, 80, bump=lambda a: 1 - 0.25 * max(0.0, math.sin(a)) ** 3), shell, deco, rim=0.04)
make('Fish_Pit_EnvelopeRay', envelope_mussel, 0.6)

def sealing_wax_fireworm(p, side):
    # a fireworm: a long flat worm of many segments, shining wax red banded darker, fringed down both sides with tufts
    # of fine white bristles that burn; a small head with a little fleshy crest
    red, band, bristle, crest = C('c41e2a'), C('8a1420'), C('f8f4f0', 230), C('f07a5a')
    if side: sp = path(lambda u: (-0.82 + 1.56 * u, 0.1 * math.sin(u * math.pi * 1.6)), 36)
    else: sp = path(lambda u: (0.14 * math.sin(u * math.pi * 1.6), -0.82 + 1.56 * u), 36)
    rr = [0.03 + 0.05 * min(1.0, u * 4) * min(1.0, (1 - u) * 5) for u in [i / 35.0 for i in range(36)]]
    for i in range(2, 34, 2):
        (x0, y0), (x1, y1) = sp[i - 1], sp[i + 1]
        dx, dy = x1 - x0, y1 - y0; m = math.hypot(dx, dy) or 1
        nx, ny = -dy / m, dx / m
        x, y = sp[i]
        for s in ((1,) if side else (-1, 1)):
            if side: s = 1
            for k in (-1, 0, 1):
                L = rr[i] + 0.09
                p.line([(x + s * nx * rr[i] * 0.8, y + s * ny * rr[i] * 0.8), (x + s * nx * L + k * dx * 0.5, y + s * ny * L + k * dy * 0.5)], bristle, 2)
                if side: p.line([(x - nx * rr[i] * 0.8, y - ny * rr[i] * 0.8), (x - nx * L + k * dx * 0.5, y - ny * L + k * dy * 0.5)], bristle, 2)
    p.part(tube(sp, rr), red, lambda d, p: [p.line([(sp[i][0] - (rr[i] if not side else 0), sp[i][1] - (rr[i] if side else 0)), (sp[i][0] + (rr[i] if not side else 0), sp[i][1] + (rr[i] if side else 0))], band, 4, d) for i in range(1, 34, 2)], rim=0.035)
    hx, hy = sp[-1]
    if side:
        p.part(ell(hx - 0.04, hy - 0.07, 0.05, 0.025, -0.2, bump=lambda a: 1 + 0.2 * math.sin(a * 7)), crest, rim=0.03)
        p.dot(hx - 0.01, hy - 0.02, 0.012, OL)
    else:
        p.part(ell(hx, hy - 0.05, 0.025, 0.06, 0, bump=lambda a: 1 + 0.2 * math.sin(a * 7)), crest, rim=0.03)
        for s in (-1, 1): p.dot(hx + s * 0.03, hy + 0.01, 0.012, OL)
make('Fish_Pit_SealingWaxEel', sealing_wax_fireworm)

def dead_letter_ray(p, side):
    # an electric ray: a round grey-blue disc, two pale kidney-shaped marks where the shock is made, a short thick tail
    # with two small back fins and a little tail fin; pale beneath
    skin, organ, fin, belly = C('5a6e88'), C('7e92ac'), C('4a5c74'), C('c8d0dc')
    if side:
        p.part([(-0.5, 0.0), (-0.85, -0.08), (-0.9, 0.06), (-0.5, 0.05)], fin, rim=0.04)
        for x in (-0.6, -0.42): p.part([(x - 0.06, -0.03), (x, -0.13), (x + 0.06, -0.03)], fin, rim=0.04)
        p.part(tube([(-0.85, 0.0), (-0.2, 0.0)], [0.05, 0.08]), skin, rim=0.04)
        p.part(ell(0.18, 0.04, 0.5, 0.1, 0, 80, math.pi, 2 * math.pi) + [(0.68, 0.06), (-0.32, 0.06)], skin, rim=0.04)
        p.part([(-0.3, 0.06), (0.66, 0.06), (0.6, 0.1), (-0.24, 0.1)], belly, rim=0.03)
        p.eye(0.42, -0.08, 0.018)
    else:
        p.part(tube([(0, -0.25), (0, -0.82)], [0.1, 0.05]), skin, rim=0.04)
        for y in (-0.5, -0.66): p.part(ell(0, y, 0.05, 0.06), fin, rim=0.04)
        p.part([(-0.04, -0.8), (-0.14, -0.96), (0.14, -0.96), (0.04, -0.8)], fin, rim=0.04)
        def deco(d, p):
            for s in (-1, 1): p.part(ell(s * 0.22, 0.12, 0.1, 0.18, s * 0.3), organ, ol=False)
            for s in (-1, 1):
                for k in range(3): p.line([(s * (0.16 + k * 0.05), 0.02), (s * (0.18 + k * 0.05), 0.22)], lit(organ, 0.2), 2, d)
        p.part(ell(0, 0.1, 0.5, 0.46), skin, deco, rim=0.04)
        for s in (-1, 1): p.eye(s * 0.08, 0.28, 0.022)
make('Fish_Pit_DeadLetterShark', dead_letter_ray, 0.58)

def inkwell_fanworm(p, side):
    # a fanworm in a squat round tube of glossy black like an inkwell, a feathered crown fanning out of the top like a
    # quill pen; a wet trail behind
    pot, shine, crown, pin, trail = C('16141c'), C('5a5868'), C('7a5aaa'), C('d0b8f0'), C('2a2a40', 140)
    if side:
        p.line(path(lambda u: (-0.75 + 0.5 * u, 0.26 + 0.05 * math.sin(u * 12)), 20), trail, 6)
        for k in range(7):
            a = -1.9 + k * 0.17
            sp = path(lambda u: (0.02 + 0.6 * u * math.cos(a) + 0.12 * u * u, -0.2 + 0.6 * u * math.sin(a)), 10)
            p.part(tube(sp, taper(10, 0.05, 0.025)), crown, lambda d, p, sp=sp: [p.line([sp[i], (sp[i][0] + 0.04, sp[i][1] + 0.03)], pin, 3, d) for i in range(2, 10)], rim=0.02)
        p.part(ell(0, 0.08, 0.3, 0.22, 0, 60, bump=lambda a: 1 - 0.18 * max(0.0, -math.sin(a)) ** 2), pot, lambda d, p: p.line(ell(-0.08, 0.04, 0.16, 0.12, 0, 20, 3.4, 4.6), shine, 6, d), rim=0.04)
        p.part(ell(0, -0.13, 0.11, 0.04), C('2a2834'), rim=0.03)
    else:
        p.line(path(lambda u: (0.04 * math.sin(u * 12), -0.75 + 0.5 * u), 20), trail, 6)
        for k in range(14):
            a = k * 2 * math.pi / 14
            sp = path(lambda u: ((0.08 + 0.45 * u) * math.cos(a + 0.4 * u), (0.08 + 0.45 * u) * math.sin(a + 0.4 * u)), 10)
            p.part(tube(sp, taper(10, 0.05, 0.022)), crown, lambda d, p, sp=sp: [p.dot(x, y, 0.016, pin, d) for x, y in sp[3::2]], rim=0.02)
        p.part(ell(0, 0, 0.12, 0.12), pot, rim=0.03)
        p.dot(0, 0, 0.05, C('2a2834'))
make('Fish_Pit_InkwellSnail', inkwell_fanworm)

def postmaster_pelican(p, side):
    # a vast old pelican: a big grey body with the wings folded, ragged at the tips, a long neck in an S, a long hooked
    # bill and a great pouch under it stuffed with letters; stub feet
    grey, wing, bill, pouch, letter, hook = C('a8a8a4'), C('7e7e7a'), C('d8b070'), C('c89868', 230), C('f4eee0'), C('a06a3a')
    feet = C('c89060')
    if side: stubs(p, [(-0.14, 0.39)], [(-0.06, 0.37)], feet, (0.07, 0.08))
    else: stubs(p, [(-0.15, -0.6), (0.15, -0.6)], [], feet, (0.07, 0.07))
    if side:
        merged(p, [
            lambda e: ell(-0.22, 0.12, 0.46 - e, 0.26 - e, -0.1, 96),
            lambda e: tube(path(lambda u: (0.12 + 0.22 * u, 0.0 - 0.38 * u + 0.12 * math.sin(u * math.pi)), 10), taper(10, 0.12 - e, 0.07 - e)),
            lambda e: ell(0.36, -0.42, 0.1 - e, 0.08 - e),
        ], grey)
        p.part([(-0.1, -0.05), (-0.75, 0.0), (-0.9, 0.1), (-0.8, 0.12), (-0.86, 0.2), (-0.7, 0.2), (-0.1, 0.22)], wing,
               lambda d, p: [p.line([(-0.2, 0.0 + k * 0.05), (-0.75, 0.08 + k * 0.03)], dim(wing, 0.25), 3, d) for k in range(4)], rim=0.04)
        p.part([(0.42, -0.36), (0.9, -0.28), (0.9, -0.24), (0.62, -0.06), (0.44, -0.3)], pouch, rim=0.04)
        for x, y in ((0.56, -0.2), (0.68, -0.18), (0.62, -0.14)):
            p.part([(x - 0.05, y - 0.03), (x + 0.05, y - 0.04), (x + 0.05, y + 0.03), (x - 0.05, y + 0.04)], letter, rim=0.02)
        p.part([(0.42, -0.46), (0.92, -0.33), (0.94, -0.29), (0.42, -0.38)], bill, rim=0.04)
        p.part([(0.9, -0.33), (0.97, -0.3), (0.93, -0.26)], hook, rim=0.03)
        p.eye(0.38, -0.45, 0.02, C('d8c070'))
    else:
        merged(p, [
            lambda e: ell(0, -0.2, 0.28 - e, 0.48 - e, 0.0, 96),
            lambda e: tube(path(lambda u: (0.04 * math.sin(u * math.pi), 0.2 + 0.24 * u), 8), taper(8, 0.12 - e, 0.07 - e)),
            lambda e: ell(0, 0.46, 0.09 - e, 0.09 - e),
        ], grey)
        for s in (-1, 1):
            p.part([(s * 0.1, 0.12), (s * 0.4, -0.1), (s * 0.44, -0.6), (s * 0.34, -0.7), (s * 0.3, -0.62), (s * 0.22, -0.74), (s * 0.12, -0.5)], wing,
                   lambda d, p, s=s: [p.line([(s * 0.18, -0.0 - k * 0.1), (s * 0.38, -0.2 - k * 0.12)], dim(wing, 0.25), 3, d) for k in range(4)], rim=0.04)
        p.part([(-0.08, 0.5), (0.08, 0.5), (0.1, 0.84), (0, 0.92), (-0.1, 0.84)], pouch, lambda d, p: [p.part([(-0.05, y), (0.05, y), (0.05, y + 0.06), (-0.05, y + 0.06)], letter, ol=False) for y in (0.6, 0.72)], rim=0.04)
        p.part([(-0.05, 0.5), (0.05, 0.5), (0.04, 0.94), (-0.04, 0.94)], bill, rim=0.04)
        p.dot(0, 0.95, 0.03, hook)
        for s in (-1, 1): p.eye(s * 0.07, 0.48, 0.018, C('d8c070'))
make('Fish_Pit_Postmaster', postmaster_pelican, 0.5)

# ------------------------------------------------------------------ redesign 10 (9 Dec): the drowned fairground
def candyfloss_coral(p, side):
    # a soft coral let go of its rock: a pale translucent trunk branching into fluffy pink puffs of polyps, like spun sugar
    trunk, puff, polyp, deep = C('f0d8e0', 200), C('f8a8c8'), C('fff0f6'), C('e07aa8')
    rnd = __import__('random').Random(251)
    fluff = lambda a: 1 + 0.08 * math.sin(a * 9) + 0.05 * math.sin(a * 17 + 1)
    if side:
        branches = [((0.0, 0.4), (-0.35, -0.15)), ((0.0, 0.4), (0.05, -0.3)), ((0.0, 0.4), (0.38, -0.1)), ((0.0, 0.25), (-0.2, 0.05)), ((0.0, 0.25), (0.25, 0.12))]
        for (x0, y0), (x1, y1) in branches: p.part(tube([(x0, y0), ((x0 + x1) / 2, (y0 + y1) / 2 + 0.03), (x1, y1)], [0.06, 0.04, 0.03]), trunk, rim=0.03)
        p.part(tube([(0.0, 0.55), (0.0, 0.25)], [0.09, 0.07]), trunk, rim=0.03)
        puffs = [(-0.35, -0.2, 0.2), (0.05, -0.36, 0.22), (0.4, -0.15, 0.2), (-0.22, 0.02, 0.15), (0.27, 0.08, 0.14)]
    else:
        puffs = [(0.0, 0.0, 0.26), (-0.32, -0.18, 0.2), (0.3, -0.22, 0.2), (-0.28, 0.26, 0.19), (0.3, 0.24, 0.2), (0.02, -0.42, 0.17), (0.0, 0.44, 0.16)]
    for x, y, r in puffs:
        dots = [(x + rnd.uniform(-r * 0.7, r * 0.7), y + rnd.uniform(-r * 0.7, r * 0.7)) for i in range(int(r * 60))]
        p.part(ell(x, y, r, r * 0.9, rnd.uniform(0, 3), 60, bump=fluff), puff, lambda d, p, dots=dots, x=x, y=y, r=r: [p.line(ell(x + 0.02, y + 0.03, r * 0.6, r * 0.5, 0, 20, 0.3, 2.8), deep, 4, d)] + [p.dot(a, b, 0.012, polyp, d) for a, b in dots], rim=0.03)
make('Fish_Pit_CandyflossJelly', candyfloss_coral)

def hoopla_penguin(p, side):
    # a small round penguin swimming: black back, white front, stiff little flippers, a red-orange beak and a crest of
    # bright tufts over the eyes like prizes on a stall; stub feet
    black, white, beak, tufts = C('22242c'), C('f4f4f0'), C('e05a2a'), [C('f0d040'), C('e83a3a'), C('4a8ae8')]
    if side:
        p.part([(-0.5, -0.02), (-0.68, -0.06), (-0.66, 0.06), (-0.5, 0.06)], black, rim=0.04)
        stubs(p, [(-0.36, 0.22)], [(-0.3, 0.2)], C('e88a7a'), (0.06, 0.07), 0.3)
        merged(p, [
            lambda e: ell(-0.05, 0.02, 0.48 - e, 0.24 - e, 0.0, 96),
            lambda e: ell(0.42, -0.04, 0.16 - e, 0.15 - e),
        ], black, lambda d, p: p.part(ell(0.0, 0.12, 0.44, 0.13, 0.02, 60, 0, math.pi) + [(-0.44, 0.12)], white, ol=False))
        p.part(ell(0.04, 0.0, 0.26, 0.07, 0.45), dim(black, 0.0), rim=0.04)
        for k, c in enumerate(tufts):
            p.part(tube([(0.4 + k * 0.03, -0.12), (0.26 + k * 0.07, -0.3 - k * 0.02)], [0.04, 0.02]), c, rim=0.02)
        p.part([(0.55, -0.06), (0.74, -0.02), (0.55, 0.0)], beak, rim=0.03)
        p.eye(0.47, -0.08, 0.022, C('c02020'))
    else:
        p.part([(-0.04, -0.5), (0, -0.66), (0.04, -0.5)], black, rim=0.04)
        for s in (-1, 1): p.part(ell(s * 0.3, 0.06, 0.26, 0.06, s * -0.6), black, rim=0.04)
        stubs(p, [(-0.1, -0.5), (0.1, -0.5)], [], C('e88a7a'), (0.06, 0.07))
        merged(p, [
            lambda e: ell(0, -0.05, 0.24 - e, 0.48 - e, 0.0, 96),
            lambda e: ell(0, 0.42, 0.15 - e, 0.16 - e),
        ], black)
        for s in (-1, 1):
            for k, c in enumerate(tufts):
                p.part(tube([(s * 0.08, 0.44 - k * 0.03), (s * (0.24 + k * 0.03), 0.34 - k * 0.07)], [0.04, 0.02]), c, rim=0.02)
            p.eye(s * 0.07, 0.48, 0.02, C('c02020'))
        p.part([(-0.04, 0.56), (0, 0.72), (0.04, 0.56)], beak, rim=0.03)
make('Fish_Pit_HooplaCrab', hoopla_penguin)

def dodgem_porcupinefish(p, side):
    # a porcupinefish puffed up round as a ball: cherry red with silver spots like chrome, spines standing up all over,
    # great round eyes, a parrot's beak of a mouth, little fins and a fan of a tail
    red, silver, spine, fin = C('d82838'), C('e8eef4'), C('f4dcc8'), C('f0a0a0', 230)
    rnd = __import__('random').Random(261)
    if side:
        p.part([(-0.4, -0.04), (-0.62, -0.16), (-0.66, 0.0), (-0.62, 0.16), (-0.4, 0.04)], fin, rim=0.04)
    else:
        p.part([(-0.04, -0.4), (-0.14, -0.62), (0, -0.58), (0.14, -0.62), (0.04, -0.4)], fin, rim=0.04)
    for k in range(34):
        a = k * 2 * math.pi / 34
        p.part([(0.4 * math.cos(a - 0.05), 0.4 * math.sin(a - 0.05)), (0.52 * math.cos(a), 0.52 * math.sin(a)), (0.4 * math.cos(a + 0.05), 0.4 * math.sin(a + 0.05))], spine, rim=0.02)
    spots = [(rnd.uniform(-0.3, 0.3), rnd.uniform(-0.3, 0.3)) for i in range(16)]
    p.part(ell(0, 0, 0.42, 0.42), red, lambda d, p: [p.dot(x, y, 0.035, silver, d) for x, y in spots if x * x + y * y < 0.1], rim=0.04)
    if side:
        p.part(ell(0.42, 0.06, 0.06, 0.05), C('f0e0c0'), lambda d, p: p.line([(0.37, 0.06), (0.47, 0.06)], OL, 3, d), rim=0.03)
        p.eye(0.22, -0.1, 0.09, C('2a6a40'))
        p.part(ell(0.0, 0.0, 0.12, 0.05, 0.6), fin, rim=0.03)
    else:
        for s in (-1, 1):
            p.eye(s * 0.18, 0.22, 0.08, C('2a6a40'))
            p.part(ell(s * 0.45, 0.0, 0.1, 0.05, s * 0.5), fin, rim=0.03)
        p.part(ell(0, 0.42, 0.06, 0.05), C('f0e0c0'), rim=0.03)
make('Fish_Pit_DodgemRay', dodgem_porcupinefish, 0.55)

def ghost_train_olm(p, side):
    # an olm: a long pale blind salamander, nearly white with a pink flush, a blunt flat snout with no eyes to speak of,
    # three feathered pink gills on each side behind the head, a flat paddle of a tail fin; its tiny legs as stubs
    skin, band, gill, fin = C('f4ece8'), C('d8ccc8'), C('f08aa0'), C('ece2de', 220)
    if side: sp = path(lambda u: (-0.84 + 1.62 * u, 0.08 * math.sin(u * math.pi * 1.4)), 40)
    else: sp = path(lambda u: (0.1 * math.sin(u * math.pi * 1.4), -0.84 + 1.62 * u), 40)
    rr = [0.02 + 0.07 * min(1.0, u * 2.5) * (1 - 0.15 * max(0.0, u - 0.85) / 0.15) for u in [i / 39.0 for i in range(40)]]
    p.part(tube(sp[:16], [r + 0.05 * (1 - i / 15.0) for i, r in enumerate(rr[:16])]), fin, rim=0.03)
    hx, hy = sp[34]
    for k in range(3):
        for s in ((-1,) if side else (-1, 1)):
            if side: tip = (hx - 0.06 - k * 0.06, hy - 0.2 - k * 0.02)
            else: tip = (hx + s * (0.22 + k * 0.02), hy - 0.03 - k * 0.07)
            g = path(lambda u: (hx + (tip[0] - hx) * u, hy + (tip[1] - hy) * u), 6)
            p.line(g, OL, 16)
            p.line(g, gill, 11)
            for x, y in g[1:]: p.line([(x - 0.035, y + 0.015), (x + 0.035, y - 0.015)], gill, 5)
    for i in (14, 30):
        x, y = sp[i]
        if side: stubs(p, [(x, y + rr[i] + 0.04)], [(x + 0.05, y + rr[i] + 0.02)], skin, (0.04, 0.07), 0.3)
        else: stubs(p, [(x - rr[i] - 0.05, y), (x + rr[i] + 0.05, y)], [], skin, (0.07, 0.04))
    p.part(tube(sp, rr), skin, lambda d, p: [p.line([(sp[i][0], sp[i][1] - rr[i]), (sp[i][0], sp[i][1] + rr[i])] if side else [(sp[i][0] - rr[i], sp[i][1]), (sp[i][0] + rr[i], sp[i][1])], band, 3, d) for i in range(6, 33, 4)], rim=0.035)
    ex, ey = sp[-3]
    if side: p.dot(ex, ey - 0.02, 0.01, C('d0a8b0'))
    else:
        for s in (-1, 1): p.dot(ex + s * 0.03, ey, 0.01, C('d0a8b0'))
make('Fish_Pit_GhostTrainEel', ghost_train_olm)

def barker_cormorant(p, side):
    # a great cormorant swimming: black with a green sheen, a long neck, a long hooked beak, a bare red throat pouch,
    # wings half open to row with, a stiff wedge of a tail; stub feet
    black, sheen, red, beak, wing = C('1c2420'), C('2e4a3c'), C('d83a2a'), C('c8b070'), C('262e2a')
    if side:
        p.part([(-0.45, -0.02), (-0.8, -0.1), (-0.82, 0.02), (-0.45, 0.06)], black, rim=0.04)
        p.part([(-0.1, -0.08), (-0.6, -0.36), (-0.66, -0.3), (-0.5, -0.22), (-0.62, -0.18), (-0.2, 0.0)], wing, lambda d, p: [p.line([(-0.15, -0.06), (-0.58 + k * 0.04, -0.3 + k * 0.05)], sheen, 3, d) for k in range(4)], rim=0.04)
        stubs(p, [(-0.42, 0.16)], [(-0.36, 0.14)], C('2a2a26'), (0.06, 0.07), 0.4)
        merged(p, [
            lambda e: ell(-0.1, 0.04, 0.42 - e, 0.17 - e, 0.0, 96),
            lambda e: tube(path(lambda u: (0.25 + 0.22 * u, 0.0 - 0.18 * u), 8), taper(8, 0.09 - e, 0.06 - e)),
            lambda e: ell(0.52, -0.2, 0.09 - e, 0.07 - e),
        ], black, lambda d, p: p.line([(-0.4, 0.0), (0.2, -0.05)], sheen, 6, d))
        p.part(ell(0.56, -0.13, 0.07, 0.04, 0.2), red, rim=0.03)
        p.part([(0.58, -0.22), (0.9, -0.2), (0.92, -0.16), (0.88, -0.17), (0.58, -0.16)], beak, rim=0.03)
        p.eye(0.53, -0.23, 0.018, C('30c070'))
    else:
        p.part([(-0.05, -0.45), (-0.1, -0.8), (0.1, -0.8), (0.05, -0.45)], black, rim=0.04)
        for s in (-1, 1):
            p.part([(s * 0.1, 0.1), (s * 0.55, -0.2), (s * 0.6, -0.36), (s * 0.42, -0.3), (s * 0.12, -0.15)], wing, rim=0.04)
        stubs(p, [(-0.1, -0.44), (0.1, -0.44)], [], C('2a2a26'), (0.06, 0.06))
        merged(p, [
            lambda e: ell(0, -0.08, 0.17 - e, 0.42 - e, 0.0, 96),
            lambda e: tube(path(lambda u: (0.0, 0.28 + 0.2 * u), 8), taper(8, 0.08 - e, 0.06 - e)),
            lambda e: ell(0, 0.52, 0.07 - e, 0.08 - e),
        ], black)
        p.part([(-0.03, 0.58), (0.03, 0.58), (0.02, 0.9), (-0.02, 0.9)], beak, rim=0.03)
        for s in (-1, 1): p.eye(s * 0.05, 0.53, 0.016, C('30c070'))
make('Fish_Pit_BarkerShark', barker_cormorant, 0.58)

def mirror_sea_moth(p, side):
    # a sea moth: a little armoured fish flat as a dish, two broad wing fins spread out, a long tubed snout, a thin tail
    # in rings; its plates polished silver like a looking glass
    silver, plate, wing, shine = C('c8d0d8'), C('8a96a4'), C('dce4ec', 220), C('ffffff')
    if side:
        p.part(tube(path(lambda u: (-0.15 - 0.6 * u, 0.02 + 0.03 * u), 10), taper(10, 0.06, 0.025)), silver, lambda d, p: [p.line([(-0.2 - k * 0.1, -0.04), (-0.2 - k * 0.1, 0.08)], plate, 3, d) for k in range(6)], rim=0.03)
        p.part([(0.0, -0.02), (-0.45, -0.2), (-0.5, -0.1), (0.05, 0.04)], wing, lambda d, p: [p.line([(0.0, 0.0), (-0.45, -0.18 + k * 0.03)], plate, 2, d) for k in range(4)], rim=0.03)
        p.part(ell(0.15, 0.02, 0.28, 0.1), silver, lambda d, p: [p.line([(0.0 + k * 0.1, -0.08), (0.0 + k * 0.1, 0.1)], plate, 3, d) for k in range(4)] + [p.line([(0.0, -0.05), (0.3, -0.06)], shine, 4, d)], rim=0.04)
        p.part(tube([(0.4, 0.0), (0.66, -0.04)], [0.04, 0.025]), silver, rim=0.03)
        p.eye(0.33, -0.04, 0.025)
    else:
        p.part(tube(path(lambda u: (0.0, -0.15 - 0.6 * u), 10), taper(10, 0.06, 0.025)), silver, lambda d, p: [p.line([(-0.06, -0.2 - k * 0.1), (0.06, -0.2 - k * 0.1)], plate, 3, d) for k in range(6)], rim=0.03)
        for s in (-1, 1):
            p.part([(s * 0.1, 0.12), (s * 0.62, 0.0), (s * 0.66, -0.22), (s * 0.12, -0.12)], wing, lambda d, p, s=s: [p.line([(s * 0.12, 0.0), (s * 0.62, 0.0 - k * 0.06)], plate, 2, d) for k in range(4)], rim=0.03)
        p.part(ell(0, 0.08, 0.17, 0.3), silver, lambda d, p: [p.line([(-0.12, -0.1 + k * 0.1), (0.12, -0.1 + k * 0.1)], plate, 3, d) for k in range(4)] + [p.line([(-0.08, -0.15), (-0.06, 0.25)], shine, 5, d)], rim=0.04)
        p.part(tube([(0.0, 0.36), (0.0, 0.62)], [0.04, 0.025]), silver, rim=0.03)
        for s in (-1, 1): p.eye(s * 0.1, 0.3, 0.022)
make('Fish_Pit_MirrorCarp', mirror_sea_moth)

def calliope_iguana(p, side):
    # a vast old marine iguana with stub legs: a long heavy body and a long flat tail, a blunt knobbled head, a crest
    # of gilt spikes all down its back; pale cream scales patched with gold like a carousel dragon's paintwork
    cream, gold, knob, spike = C('f0e4c8'), C('d8a838'), C('e0d0a8'), C('e8b840')
    rnd = __import__('random').Random(271)
    if side: sp = path(lambda u: (-0.92 + 1.7 * u, 0.06 * math.sin(u * math.pi * 1.2)), 44)
    else: sp = path(lambda u: (0.12 * math.sin(u * math.pi * 1.2), -0.92 + 1.7 * u), 44)
    rr = [0.015 + 0.15 * min(1.0, u * 1.8) ** 1.2 * (1 - 0.3 * max(0.0, u - 0.82) / 0.18) for u in [i / 43.0 for i in range(44)]]
    if side:
        for i in range(6, 40, 2):
            x, y = sp[i]
            h = 0.08 + 0.08 * min(1.0, i / 25.0)
            p.part([(x - 0.05, y - rr[i] + 0.03), (x + 0.01, y - rr[i] - h), (x + 0.05, y - rr[i] + 0.03)], spike, rim=0.02)
    else:
        for i in range(6, 40, 2):
            x, y = sp[i]
            for s2 in (-1, 1):
                p.line([(x + s2 * rr[i] * 0.8, y), (x + s2 * (rr[i] + 0.07), y + 0.03)], OL, 11)
                p.line([(x + s2 * rr[i] * 0.8, y), (x + s2 * (rr[i] + 0.065), y + 0.03)], spike, 6)
    for i in (14, 32):
        x, y = sp[i]
        if side: stubs(p, [(x, y + rr[i] + 0.03)], [(x + 0.06, y + rr[i])], cream, (0.05, 0.075), 0.3)
        else: stubs(p, [(x - rr[i] - 0.04, y), (x + rr[i] + 0.04, y)], [], cream, (0.075, 0.05))
    patches = [(sp[i][0] + rnd.uniform(-0.03, 0.03), sp[i][1] + rnd.uniform(-0.03, 0.03)) for i in range(8, 40, 3)]
    def deco(d, p):
        for x, y in patches: p.dot(x, y, 0.05, gold, d)
        for i in range(4, 42, 2): p.dot(sp[i][0], sp[i][1] + (rr[i] * 0.4 if side else 0), 0.012, knob, d)
        if not side:
            for i in range(6, 40, 2): p.dot(sp[i][0], sp[i][1], 0.022, spike, d)
    p.part(tube(sp, rr), cream, deco, rim=0.04)
    hx, hy = sp[-1]
    if side:
        p.part(ell(hx + 0.04, hy + 0.0, 0.17, 0.12, 0.1, bump=lambda a: 1 + 0.06 * math.sin(a * 8)), cream, lambda d, p: [p.dot(hx + 0.02 + k * 0.03, hy - 0.07, 0.014, knob, d) for k in range(3)], rim=0.04)
        p.eye(hx + 0.04, hy - 0.04, 0.02, C('c03020'))
        p.dot(hx + 0.12, hy - 0.02, 0.012, OL)
        p.line([(hx + 0.04, hy + 0.04), (hx + 0.13, hy + 0.03)], OL, 3)
    else:
        p.part(ell(hx, hy + 0.04, 0.14, 0.17, 0, bump=lambda a: 1 + 0.06 * math.sin(a * 8)), cream, lambda d, p: [p.dot(hx + k * 0.03, hy + 0.04, 0.014, knob, d) for k in (-1, 0, 1)], rim=0.04)
        for s in (-1, 1): p.eye(hx + s * 0.07, hy + 0.04, 0.018, C('c03020'))
make('Fish_Pit_CalliopeWhale', calliope_iguana, 0.5)

# ------------------------------------------------------------------ redesign 11 (9 Dec): the drowned railway station
def porter_jawfish(p, side):
    # a jawfish: all head and mouth, big eyes up top, a long tapering body with long soft fins above and below; maroon
    # mottled darker; carrying a lost white teacup in its jaws
    skin, mot, fin, cup = C('8a2a3a'), C('6a1e2c'), C('b05a68', 230), C('f4f0e8')
    rnd = __import__('random').Random(281)
    B = Body(-0.7, 0.55, lambda t: 0.04 + 0.1 * t + 0.14 * blob(t, 0.82, 0.25, 1.2), lambda t: 0.04 + 0.1 * t + 0.13 * blob(t, 0.82, 0.25, 1.2), lambda t: 0.04 + 0.1 * t + 0.15 * blob(t, 0.82, 0.25, 1.2))
    caudal(p, side, B, 'round', fin, 0.6)
    dorsal(p, side, B, 0.08, 0.7, 0.08, fin, 'low')
    dorsal(p, side, B, 0.08, 0.55, 0.06, fin, 'low', where='bot')
    side_fin(p, side, B, 0.7, 0.15, fin)
    mots = [(rnd.uniform(0.1, 0.95), rnd.uniform(-0.8, 0.8)) for i in range(20)]
    p.part(B.side_pts() if side else B.top_pts(), skin, lambda d, p: [p.dot(*B.M(side)(t, v), r=0.022, col=mot, d=d) for t, v in mots], rim=0.04)
    if side:
        p.part([(0.5, -0.02), (0.66, -0.08), (0.66, 0.1), (0.5, 0.08)], C('3a0e16'), rim=0.03)
        p.part([(0.56, -0.08), (0.8, -0.08), (0.77, 0.12), (0.59, 0.12)], cup, lambda d, p: p.line([(0.58, -0.04), (0.79, -0.04)], C('5a8ac0'), 4, d), rim=0.03)
        p.part(ell(0.84, 0.02, 0.05, 0.045), cup, rim=0.03)
        p.eye(0.4, -0.17, 0.055)
    else:
        p.part([(-0.08, 0.6), (0.08, 0.6), (0.08, 0.76), (-0.08, 0.76)], cup, lambda d, p: p.line([(-0.06, 0.62), (0.06, 0.62)], C('5a8ac0'), 3, d), rim=0.03)
        for s in (-1, 1): p.eye(s * 0.12, 0.4, 0.05)
make('Fish_Pit_PorterCrab', porter_jawfish)

def signal_gurnard(p, side):
    # a flying gurnard: a blunt armoured head like a buffer, a tapering body, and two great round fan fins with rays,
    # folded or spread; dark grey spotted red like signal lamps at danger
    skin, spot, fan, ray, head = C('4a4e56'), C('e02a2a'), C('5a606a', 235), C('34383e'), C('5e626c')
    B = Body(-0.65, 0.6, lambda t: 0.03 + 0.12 * blob(t, 0.75, 0.3), lambda t: 0.03 + 0.08 * blob(t, 0.75, 0.3), lambda t: 0.03 + 0.15 * blob(t, 0.8, 0.3))
    caudal(p, side, B, 'trunc', skin, 0.55)
    def fan_pts(cx, cy, a0, a1, r):
        return [(cx, cy)] + [(cx + r * math.cos(a), cy + r * math.sin(a)) for a in [a0 + (a1 - a0) * i / 16.0 for i in range(17)]]
    def fan_deco(cx, cy, a0, a1, r):
        def d(dd, p):
            for i in range(9):
                a = a0 + (a1 - a0) * i / 8.0
                p.line([(cx, cy), (cx + r * math.cos(a), cy + r * math.sin(a))], ray, 2, dd)
            for i in range(7):
                a = a0 + (a1 - a0) * (i + 0.5) / 7.0
                p.dot(cx + r * 0.7 * math.cos(a), cy + r * 0.7 * math.sin(a), 0.022, spot, dd)
        return d
    if side:
        p.part(fan_pts(0.3, 0.02, math.pi * 0.7, math.pi * 1.15, 0.6), fan, fan_deco(0.3, 0.02, math.pi * 0.7, math.pi * 1.15, 0.6), rim=0.03)
    else:
        for s in (-1, 1):
            a0, a1 = (math.pi * 0.55, math.pi * 1.25) if s < 0 else (-math.pi * 0.25, math.pi * 0.45)
            p.part(fan_pts(s * 0.08, 0.3, a0, a1, 0.62), fan, fan_deco(s * 0.08, 0.3, a0, a1, 0.62), rim=0.03)
    dorsal(p, side, B, 0.35, 0.6, 0.08, skin, 'tri')
    p.part(B.side_pts() if side else B.top_pts(), skin, lambda d, p: [p.dot(*B.M(side)(t, v), r=0.02, col=spot, d=d) for t, v in [(0.2, -0.3), (0.35, 0.2), (0.5, -0.4), (0.45, 0.5), (0.3, -0.6)]], rim=0.04)
    if side:
        p.part([(0.42, -0.12), (0.66, -0.06), (0.66, 0.06), (0.42, 0.08)], head, lambda d, p: p.line([(0.46, -0.08), (0.64, -0.03)], lit(head, 0.2), 3, d), rim=0.04)
        p.eye(0.52, -0.06, 0.03)
    else:
        p.part([(-0.15, 0.4), (0.15, 0.4), (0.13, 0.64), (-0.13, 0.64)], head, rim=0.04)
        for s in (-1, 1): p.eye(s * 0.11, 0.5, 0.028)
make('Fish_Pit_SignalRay', signal_gurnard, 0.6)

def whistle_razorfish(p, side):
    # a razorfish (a shrimpfish): flat and thin as a blade, swimming head down; brass-yellow with a dark stripe down
    # its length, a tube of a snout, a sharp edge of a belly, its tail fin pushed down under the hard back spine
    brass, stripe, edge = C('e0c050'), C('4a3a18'), C('f4e8b8')
    if side:
        out = [(-0.75, -0.04), (-0.6, -0.08)] + path(lambda u: (-0.6 + 1.25 * u, -0.08 + 0.02 * u), 10)[1:] + [(0.85, -0.015), (0.85, 0.015)] + path(lambda u: (0.65 - 1.25 * u, 0.02 + 0.22 * math.sin(u * math.pi) ** 0.8), 14) + [(-0.75, 0.02)]
        p.part(out, brass, lambda d, p: [p.line([(-0.72, 0.0), (0.82, 0.0)], stripe, 9, d), p.line(path(lambda u: (0.6 - 1.2 * u, 0.02 + 0.19 * math.sin(u * math.pi) ** 0.8), 12), edge, 3, d)], rim=0.03)
        p.part([(-0.72, -0.04), (-0.9, -0.12), (-0.86, 0.0), (-0.72, 0.0)], brass, rim=0.03)
        p.eye(0.58, -0.03, 0.022)
    else:
        p.part(tube(path(lambda u: (0.0, -0.75 + 1.6 * u), 20), [0.015 + 0.05 * blob(u, 0.6, 0.4) for u in [i / 19.0 for i in range(20)]]), brass, lambda d, p: p.line([(0, -0.72), (0, 0.8)], stripe, 6, d), rim=0.03)
        for s in (-1, 1): p.eye(s * 0.03, 0.55, 0.018)
make('Fish_Pit_WhistleFish', whistle_razorfish)

def coal_tardigrade(p, side):
    # a water bear: a squat plump barrel of a body in creased rolls, a round little mouth tube at the front, coal black
    # and dull with dust, glowing ember spots along its sides; its eight stubby legs
    coal, crease, dust, ember, glow = C('24221f'), C('111010'), C('4a4642'), C('ff8a2a'), C('ff8a2a', 60)
    if side:
        for k in range(5): p.dot(-0.4 + k * 0.2, 0.06, 0.1, glow)
        stubs(p, [(x, 0.29) for x in (-0.48, -0.18, 0.12, 0.4)], [(x + 0.08, 0.26) for x in (-0.48, -0.18, 0.12, 0.4)], dust, (0.07, 0.09))
        merged(p, [
            lambda e: ell(-0.05, 0.0, 0.62 - e, 0.3 - e, 0.0, 96, bump=lambda a: 1 + 0.04 * math.cos(a * 10)),
            lambda e: ell(0.58, 0.02, 0.14 - e, 0.13 - e),
        ], coal, lambda d, p: [[p.line(ell(x, 0.0, 0.05, 0.27, 0, 20, -1.3, 1.3), crease, 4, d) for x in (-0.45, -0.25, -0.05, 0.15, 0.35)],
                              [p.dot(-0.5 + k * 0.2, 0.12, 0.03, ember, d) for k in range(6)], [p.dot(-0.3 + k * 0.17, -0.18, 0.02, dust, d) for k in range(5)]])
        p.part(ell(0.73, 0.04, 0.05, 0.05), crease, rim=0.03)
        p.dot(0.73, 0.04, 0.02, ember)
    else:
        for k in range(5): p.dot(0.0, -0.4 + k * 0.2, 0.12, glow)
        stubs(p, [(s * 0.3, y) for y in (-0.48, -0.18, 0.12, 0.4) for s in (-1, 1)], [], dust, (0.08, 0.065))
        merged(p, [
            lambda e: ell(0, -0.05, 0.3 - e, 0.62 - e, 0.0, 96, bump=lambda a: 1 + 0.04 * math.cos(a * 10)),
            lambda e: ell(0, 0.58, 0.14 - e, 0.14 - e),
        ], coal, lambda d, p: [[p.line(ell(0.0, y, 0.27, 0.05, 0, 20, 2.0 - 0.0, 2 * math.pi + 1.1), crease, 4, d) for y in (-0.45, -0.25, -0.05, 0.15, 0.35)],
                              [p.dot(s * 0.24, -0.5 + k * 0.2, 0.03, ember, d) for k in range(6) for s in (-1, 1)]])
        p.part(ell(0, 0.72, 0.05, 0.05), crease, rim=0.03)
make('Fish_Pit_CoalEel', coal_tardigrade)

def guard_swordfish(p, side):
    # a swordfish: dark navy, pale beneath, a long flat sword as long as itself, a tall curved crescent of a back fin,
    # a great lunate tail, long sickle pectorals
    navy, belly, fin, sword = C('1c2a4e'), C('b8c4d4'), C('243466'), C('34406a')
    B = Body(-0.45, 0.4, lambda t: 0.03 + 0.14 * blob(t, 0.6, 0.5), lambda t: 0.03 + 0.12 * blob(t, 0.6, 0.5), lambda t: 0.03 + 0.12 * blob(t, 0.6, 0.5))
    caudal(p, side, B, 'lunate', fin, 0.8)
    if side:
        x0, y0 = B.M(True)(0.62, -1); x1, y1 = B.M(True)(0.76, -1)
        p.part([(x0, y0 + 0.02), (x0 - 0.06, y0 - 0.3), (x1, y1 - 0.08), (x1 + 0.02, y1 + 0.02)], fin, rim=0.04)
        p.part(tube([(0.35, 0.0), (0.65, -0.005), (0.97, -0.01)], [0.035, 0.022, 0.006]), sword, rim=0.03)
    else:
        p.part(tube([(0.0, 0.35), (0.0, 0.65), (0.0, 0.97)], [0.045, 0.03, 0.008]), sword, rim=0.03)
    side_fin(p, side, B, 0.72, 0.2, fin, kind='wing')
    p.part(B.side_pts() if side else B.top_pts(), navy, (lambda d, p: p.line([B.M(True)(t / 20.0 * 0.9 + 0.05, 0.7) for t in range(21)], belly, 12, d)) if side else None, rim=0.04)
    if side: p.eye(0.3, -0.03, 0.03, C('3a6aa0'))
    else:
        for s in (-1, 1): p.eye(s * 0.08, 0.3, 0.026, C('3a6aa0'))
make('Fish_Pit_GuardShark', guard_swordfish, 0.6)

def tail_lamp_glowworm(p, side):
    # a railroad worm (a glowworm): a long dark segmented larva, a row of little green lights down each side like lit
    # windows, and a round deep red lamp glowing at its tail; a small hard head
    skin, seg, green, red, halo, head = C('3a2e26'), C('241c16'), C('9aff7a'), C('ff2a2a'), C('ff3a3a', 60), C('5a4a3a')
    if side: sp = path(lambda u: (-0.7 + 1.4 * u, 0.06 * math.sin(u * math.pi * 1.5)), 30)
    else: sp = path(lambda u: (0.08 * math.sin(u * math.pi * 1.5), -0.7 + 1.4 * u), 30)
    tx, ty = sp[0]
    for r, a in ((0.3, 40), (0.2, 70)): p.dot(tx, ty, r, C('ff3a3a', a))
    rr = [0.07 + 0.03 * math.sin(u * math.pi) for u in [i / 29.0 for i in range(30)]]
    def deco(d, p):
        for i in range(2, 28, 2):
            x, y = sp[i]
            if side:
                p.line([(x, y - rr[i]), (x, y + rr[i])], seg, 4, d)
                p.dot(x + 0.03, y + rr[i] * 0.45, 0.02, green, d)
            else:
                p.line([(x - rr[i], y), (x + rr[i], y)], seg, 4, d)
                for s in (-1, 1): p.dot(x + s * rr[i] * 0.6, y + 0.03, 0.018, green, d)
    p.part(tube(sp, rr), skin, deco, rim=0.04)
    p.part(ell(tx, ty, 0.08, 0.08), red, lambda d, p: p.dot(tx - 0.02, ty - 0.02, 0.025, C('ffb0a0'), d), rim=0.03)
    hx, hy = sp[-1]
    p.part(ell(hx + (0.05 if side else 0), hy + (0 if side else 0.05), 0.07, 0.06), head, rim=0.03)
make('Fish_Pit_TailLampSnail', tail_lamp_glowworm)

def night_mail(p, side):
    # a chain of comb jellies like the carriages of a train at night: dark navy bells linked nose to tail, each lit
    # warm yellow inside like windows, rainbows running down their rows of combs; the front one with a pale lamp
    navy, window, comb, link, lamp = C('1e2a52', 235), C('ffd070'), [C('ff6a6a'), C('ffd060'), C('6aff9a'), C('6ab0ff')], C('2a3866'), C('fff4c0')
    n = 5
    for k in range(n):
        c = -0.66 + k * 0.32
        if side: cx, cy, rx, ry = c, 0.04 * math.sin(k), 0.17, 0.14
        else: cx, cy, rx, ry = 0.04 * math.sin(k), c, 0.13, 0.17
        if k < n - 1: p.part(tube([(cx, cy), (cx + (0.32 if side else 0), cy + (0 if side else 0.32))], [0.03, 0.03]), link, rim=0.03)
        def deco(d, p, cx=cx, cy=cy, rx=rx, ry=ry):
            for w in range(3):
                if side: p.line([(cx - 0.07 + w * 0.07, cy - 0.03), (cx - 0.07 + w * 0.07, cy + 0.03)], window, 9, d)
                else: p.line([(cx - 0.03, cy - 0.07 + w * 0.07), (cx + 0.03, cy - 0.07 + w * 0.07)], window, 9, d)
            for j, col in enumerate(comb):
                if side: p.line([(cx - rx * 0.8 + j * 0.08, cy - ry * 0.9), (cx - rx * 0.8 + j * 0.08 + 0.02, cy - ry * 0.65)], col, 5, d)
                else:
                    for s in (-1, 1): p.line([(cx + s * rx * 0.88, cy - ry * 0.6 + j * 0.08), (cx + s * rx * 0.6, cy - ry * 0.6 + j * 0.08 + 0.02)], col, 5, d)
        p.part(ell(cx, cy, rx, ry), navy, deco, rim=0.04)
    hx = -0.66 + (n - 1) * 0.32
    if side: p.dot(hx + 0.18, 0.04 * math.sin(n - 1), 0.04, lamp)
    else: p.dot(0.04 * math.sin(n - 1), hx + 0.18, 0.04, lamp)
make('Fish_Pit_NightMail', night_mail, 0.55)

# ------------------------------------------------------------------ redesign 12 (9 Dec): the drowned lido
def bathing_cap_sea_pansy(p, side):
    # a sea pansy: a round flat disc on a short stalk, pink, crowded with little white polyps like the rubber petals
    # of a flowery bathing cap; a faint green ring of glow
    pink, petal, stalk, glow, mid = C('e07aa8'), C('fbeef4'), C('c0628a'), C('8aff9a', 50), C('c85a8e')
    def petals(d, p, cx, cy, sx, sy):
        for ring, r, n, s in ((0, 0.8, 16, 0.085), (1, 0.55, 11, 0.075), (2, 0.29, 6, 0.065)):
            for k in range(n):
                a = k * 2 * math.pi / n + ring * 0.3
                x, y = cx + sx * r * math.cos(a), cy + sy * r * math.sin(a)
                p.dot(x, y, s + 0.012, lit(pink, -0.35), d)
                p.dot(x, y, s, petal, d)
                p.dot(x, y, s * 0.35, lit(pink, 0.15), d)
        p.dot(cx, cy, 0.06, mid, d)
    if side:
        p.part(tube([(0.0, 0.25), (0.03, 0.6)], [0.11, 0.09]), stalk, rim=0.04)
        p.part(ell(0.03, 0.6, 0.1, 0.05), lit(stalk, -0.1), rim=0.03)
        p.part(ell(0, 0.0, 0.72, 0.36, 0, 96, bump=lambda a: 1 + 0.04 * math.cos(a * 16)), pink, lambda d, p: petals(d, p, 0, -0.02, 0.7, 0.33), rim=0.04)
    else:
        p.dot(0, 0, 0.78, glow)
        p.part(ell(0, 0, 0.68, 0.66, 0, 96, bump=lambda a: 1 + 0.04 * math.cos(a * 16)), pink, lambda d, p: petals(d, p, 0, 0, 0.7, 0.7), rim=0.04)
make('Fish_Pit_BathingCapJelly', bathing_cap_sea_pansy)

def costume_humbug(p, side):
    # a humbug damselfish: little, deep-bodied, in broad navy and white bands like an old bathing costume; a forked tail
    white, navy, fin = C('f4f6fa'), C('1c2a5a'), C('e6eaf2', 235)
    B = Body(-0.4, 0.42, lambda t: 0.04 + 0.34 * blob(t, 0.5, 0.7), lambda t: 0.04 + 0.28 * blob(t, 0.5, 0.7), lambda t: 0.03 + 0.12 * blob(t, 0.55))
    caudal(p, side, B, 'fork', navy, 0.7)
    dorsal(p, side, B, 0.2, 0.75, 0.12, navy, 'spiny')
    dorsal(p, side, B, 0.15, 0.45, 0.1, navy, 'tri', where='bot')
    side_fin(p, side, B, 0.62, 0.14, fin)
    def bands(d, p):
        for t, w in ((0.12, 0.13), (0.45, 0.17), (0.8, 0.12)):
            a, b = B.M(side)(t, -1.2), B.M(side)(t, 1.2)
            if side: p.line([(a[0] + 0.03, a[1]), (b[0] - 0.03, b[1])], navy, int(w * 300), d)
            else: p.line([(-0.3, a[1]), (0.3, b[1])], navy, int(w * 300), d)
    p.part(B.side_pts() if side else B.top_pts(), white, bands, rim=0.04)
    if side: p.eye(0.3, -0.06, 0.04)
    else:
        for s in (-1, 1): p.eye(s * 0.09, 0.3, 0.035)
make('Fish_Pit_CostumeMullet', costume_humbug, 0.6)

def deckchair_plaice(p, side):
    # a plaice lying flat: an oval disc fringed all round with a soft fin, cream, spotted bright red-orange like faded
    # deckchair canvas, both eyes on top near the head, a little fan of a tail
    cream, spot, fringe, tail = C('e8d8b4'), C('e0502a'), C('d4c49c', 240), C('d0c098')
    def at(x, y): return (x, y) if side else (-y, -x) if False else (y, x)
    def P(pts): return [at(x, y) for x, y in pts]
    # in the side view the head is right (+x); in the top view the head is down (+y): map (x, y) -> (y, x) for top
    p.part(P([(-0.6, 0.0), (-0.86, -0.24), (-0.82, 0.0), (-0.86, 0.24)]), tail, lambda d, p: [p.line(P([(-0.62, 0.0), (-0.84, k * 0.08)]), lit(tail, -0.12), 2, d) for k in (-2, -1, 0, 1, 2)], rim=0.04)
    p.part(P(ell(-0.02, 0.0, 0.66, 0.42, 0, 96, bump=lambda a: 1 + 0.025 * math.cos(a * 30) - 0.12 * max(0.0, math.cos(a)) ** 6)), fringe, lambda d, p: [p.line(P([(math.cos(a) * 0.55, math.sin(a) * 0.32), (math.cos(a) * 0.7, math.sin(a) * 0.44)]), lit(fringe, -0.18), 3, d) for a in [i * 2 * math.pi / 60 for i in range(60)]], rim=0.04)
    rnd = __import__('random').Random(1212)
    spots = [(rnd.uniform(-0.45, 0.4), rnd.uniform(-0.25, 0.25)) for i in range(14)]
    p.part(P(ell(0.0, 0.0, 0.55, 0.33, 0, 96, bump=lambda a: 1 - 0.12 * max(0.0, math.cos(a)) ** 6)), cream, lambda d, p: [[p.dot(at(x, y)[0], at(x, y)[1], 0.055, lit(spot, -0.3), d), p.dot(at(x, y)[0], at(x, y)[1], 0.045, spot, d)] for x, y in spots], rim=0.04)
    p.line(P([(0.3, 0.06), (0.52, 0.02)]), lit(cream, -0.25), 4)
    for e in ((0.4, -0.1), (0.48, -0.02)):
        x, y = at(*e); p.eye(x, y, 0.035)
make('Fish_Pit_DeckchairCrab', deckchair_plaice, 0.58)

def turnstile_caecilian(p, side):
    # a caecilian: a legless amphibian like a great earthworm with a face, steel grey, ringed close all along with
    # brass-banded folds; a blunt rounded head, tiny sunken eyes, a little feeler by the nose; a blunt tail
    steel, ring, belly = C('6a7482'), C('b8943a'), C('8a94a2')
    if side: sp = path(lambda u: (-0.75 + 1.45 * u, 0.1 * math.sin(u * math.pi * 2.0 + 0.4)), 36)
    else: sp = path(lambda u: (0.1 * math.sin(u * math.pi * 2.0 + 0.4), -0.75 + 1.45 * u), 36)
    rr = [0.1 + 0.025 * math.sin(min(1.0, u * 1.6) * math.pi / 2) for u in [i / 35.0 for i in range(36)]]
    def deco(d, p):
        for i in range(1, 34):
            x, y = sp[i]; x2, y2 = sp[i + 1]
            dx, dy = x2 - x, y2 - y; L = math.hypot(dx, dy) or 1; nx, ny = -dy / L, dx / L
            r = rr[i] * 1.1
            p.line([(x - nx * r, y - ny * r), (x + nx * r, y + ny * r)], ring, 4, d)
        if side: p.line([(sp[k][0], sp[k][1] + rr[k] * 0.75) for k in range(2, 34)], belly, 6, d)
    p.part(tube(sp, rr), steel, deco, rim=0.04)
    hx, hy = sp[-1]
    if side:
        p.part(ell(hx + 0.06, hy, 0.12, 0.11), steel, lambda d, p: p.line([(hx, hy + 0.07), (hx + 0.15, hy + 0.05)], lit(steel, -0.3), 3, d), rim=0.04)
        p.dot(hx + 0.09, hy - 0.04, 0.016, OL)
        p.line([(hx + 0.15, hy + 0.01), (hx + 0.2, hy + 0.03)], OL, 5); p.line([(hx + 0.15, hy + 0.01), (hx + 0.2, hy + 0.03)], C('d0b8a0'), 3)
    else:
        p.part(ell(hx, hy + 0.06, 0.11, 0.12), steel, rim=0.04)
        for s in (-1, 1):
            p.dot(hx + s * 0.06, hy + 0.08, 0.014, OL)
            p.line([(hx + s * 0.06, hy + 0.15), (hx + s * 0.08, hy + 0.2)], OL, 5); p.line([(hx + s * 0.06, hy + 0.15), (hx + s * 0.08, hy + 0.2)], C('d0b8a0'), 3)
make('Fish_Pit_TurnstileEel', turnstile_caecilian)

def chlorine_goby(p, side):
    # a neon goby: a little slim cleaner fish, pale, with a stripe of glowing chlorine green nose to tail, two little
    # back fins, a round tail, big eyes set high
    pale, stripe, glow, fin, dark = C('d8e4ec'), C('6aff9a'), C('6aff9a', 55), C('c0d0dc', 230), C('2a3440')
    B = Body(-0.62, 0.62, lambda t: 0.03 + 0.12 * blob(t, 0.75, 0.5), lambda t: 0.03 + 0.11 * blob(t, 0.75, 0.5), lambda t: 0.03 + 0.11 * blob(t, 0.75, 0.5))
    if side: p.line([(-0.7, -0.02), (0.6, -0.04)], glow, 40)
    else:
        for s in (-1, 1): p.line([(s * 0.1, -0.7), (s * 0.12, 0.55)], glow, 30)
    caudal(p, side, B, 'round', fin, 0.5)
    dorsal(p, side, B, 0.5, 0.68, 0.1, fin, 'tri')
    dorsal(p, side, B, 0.15, 0.42, 0.08, fin, 'low')
    dorsal(p, side, B, 0.15, 0.42, 0.07, fin, 'low', where='bot')
    side_fin(p, side, B, 0.68, 0.12, fin)
    def deco(d, p):
        if side:
            p.line([B.M(True)(t / 20.0, -0.15) for t in range(21)], dark, 16, d)
            p.line([B.M(True)(t / 20.0, -0.15) for t in range(21)], C('3aff6a'), 12, d)
        else:
            for s in (-1, 1): p.line([B.M(False)(t / 20.0, s * 0.75) for t in range(21)], stripe, 5, d)
            p.line([B.M(False)(t / 20.0, 0) for t in range(21)], dark, 6, d)
    p.part(B.side_pts() if side else B.top_pts(), pale, deco, rim=0.04)
    if side: p.eye(0.46, -0.07, 0.04)
    else:
        for s in (-1, 1): p.eye(s * 0.06, 0.45, 0.035)
make('Fish_Pit_ChlorineRay', chlorine_goby, 0.5)

def drain_snakehead(p, side):
    # a snakehead: long and round, a long low fin down the back and another under the belly, a rounded tail, a long
    # flat snake's head with a wide toothed mouth; mottled olive and brown like a pipe gone green
    olive, mot, fin, tooth = C('5e6a3a'), C('3a3a22'), C('4a5230'), C('f0ead8')
    rnd = __import__('random').Random(1206)
    B = Body(-0.72, 0.82, lambda t: 0.04 + 0.11 * blob(t, 0.55, 0.4), lambda t: 0.04 + 0.1 * blob(t, 0.55, 0.4), lambda t: 0.04 + 0.1 * blob(t, 0.6, 0.3))
    caudal(p, side, B, 'round', fin, 0.65)
    dorsal(p, side, B, 0.08, 0.72, 0.08, fin, 'low')
    dorsal(p, side, B, 0.08, 0.5, 0.07, fin, 'low', where='bot')
    side_fin(p, side, B, 0.78, 0.13, fin)
    mots = [(rnd.uniform(0.05, 0.95), rnd.uniform(-0.8, 0.6)) for i in range(22)]
    def deco(d, p):
        for t, v in mots: p.part(ell(*B.M(side)(t, v), rx=0.04, ry=0.028), mot, None, rim=0.0) if False else p.dot(*B.M(side)(t, v), r=0.035, col=mot, d=d)
        if side: p.line([B.M(True)(t / 20.0 * 0.95, 0.8) for t in range(21)], lit(olive, 0.25), 8, d)
    p.part(B.side_pts() if side else B.top_pts(), olive, deco, rim=0.04)
    if side:
        p.line([(0.62, 0.05), (0.82, 0.02)], OL, 5)
        for k in range(4): p.line([(0.66 + k * 0.04, 0.035), (0.67 + k * 0.04, 0.065)], tooth, 4)
        p.eye(0.7, -0.05, 0.03)
    else:
        for s in (-1, 1): p.eye(s * 0.07, 0.68, 0.028)
make('Fish_Pit_DrainShark', drain_snakehead, 0.57)

def lifeguard_capybara(p, side):
    # a capybara: a heavy barrel of a body with no tail, a big blunt square-nosed head, small round ears and small eyes
    # set high, coarse red-brown fur; stub legs
    fur, dark, nose, strand = C('9a5a32'), C('6e3e20'), C('4a2a18'), C('b07040')
    if side: stubs(p, [(-0.52, 0.36), (0.16, 0.34)], [(-0.45, 0.33), (0.23, 0.31)], fur, (0.085, 0.1))
    else: stubs(p, [(-0.36, -0.5), (0.36, -0.5), (-0.33, 0.12), (0.33, 0.12)], [], fur, (0.085, 0.075))
    if side:
        merged(p, [
            lambda e: ell(-0.18, 0.06, 0.56 - e, 0.32 - e, 0.05, 96),
            lambda e: [(0.16, -0.24 + e), (0.4, -0.27 + e), (0.66, -0.17 + e), (0.84 - e, -0.04 + e), (0.85 - e, 0.14), (0.74, 0.24 - e), (0.42, 0.27 - e), (0.18, 0.28 - e)],
        ], fur, lambda d, p: [[p.line(path(lambda u, k=k: (-0.68 + 1.0 * u, -0.18 + k * 0.1 + 0.03 * math.sin(u * 3 + k)), 10), strand if k % 2 else dark, 5, d) for k in range(5)],
                             p.line([(-0.7, 0.3), (0.3, 0.28)], dark, 12, d)])
        p.part(ell(0.3, -0.29, 0.055, 0.05), dark, rim=0.04)
        p.eye(0.46, -0.15, 0.024, OL, False)
        p.line([(0.36, -0.2), (0.56, -0.17)], dark, 5)
        p.part(ell(0.8, 0.0, 0.045, 0.055), nose, rim=0.03)
        p.line([(0.7, 0.18), (0.82, 0.16)], nose, 4)
        for k in range(3): p.line([(0.76, 0.06 + k * 0.03), (0.92, 0.04 + k * 0.05)], C('2a1a10'), 2)
    else:
        merged(p, [
            lambda e: ell(0, -0.16, 0.38 - e, 0.58 - e, 0.0, 96),
            lambda e: [(-0.26 + e, 0.24), (0.26 - e, 0.24), (0.2 - e, 0.8 - e), (-0.2 + e, 0.8 - e)],
        ], fur, lambda d, p: [p.line(path(lambda u, k=k: (-0.25 + k * 0.1 + 0.03 * math.sin(u * 3 + k), -0.7 + 1.0 * u), 10), strand if k % 2 else dark, 5, d) for k in range(6)])
        for s in (-1, 1):
            p.part(ell(s * 0.25, 0.28, 0.055, 0.05), dark, rim=0.04)
            p.eye(s * 0.17, 0.42, 0.022, OL, False)
            p.dot(s * 0.07, 0.78, 0.02, OL)
make('Fish_Pit_Lifeguard', lifeguard_capybara, 0.6)

# ------------------------------------------------------------------ redesign 13 (9 Dec): the drowned department store
def mannequin_egret(p, side):
    # an egret holding a pose: plaster-white, a long S-bent neck, a long yellow dagger of a bill, lace plumes falling
    # down its back like a stole, black stub legs
    white, lace, bill, leg = C('f6f4ee'), C('e4e0d6'), C('e8c030'), C('2a2a28')
    if side:
        stubs(p, [(-0.06, 0.26)], [(0.02, 0.24)], leg, (0.04, 0.09))
        p.part([(-0.1, -0.08), (-0.6, 0.06), (-0.78, 0.2), (-0.62, 0.18), (-0.7, 0.28), (-0.5, 0.2), (-0.05, 0.12)], lace,
               lambda d, p: [p.line([(-0.12, -0.02 + k * 0.04), (-0.66 + k * 0.03, 0.16 + k * 0.03)], dim(lace, 0.12), 2, d) for k in range(4)], rim=0.04)
        neck = path(lambda u: (0.18 + 0.2 * math.sin(u * math.pi * 0.9) * (1 - u) + 0.1 * u, -0.02 - 0.5 * u), 12)
        merged(p, [
            lambda e: ell(-0.05, 0.06, 0.32 - e, 0.17 - e, -0.15, 80),
            lambda e: tube(neck, taper(12, 0.08 - e, 0.045 - e)),
            lambda e: ell(neck[-1][0] + 0.02, neck[-1][1] - 0.02, 0.07 - e, 0.055 - e),
        ], white, lambda d, p: p.line([(-0.3, 0.1), (0.15, 0.12)], dim(white, 0.06), 6, d))
        hx, hy = neck[-1]
        p.part([(hx + 0.05, hy - 0.07), (hx + 0.42, hy - 0.02), (hx + 0.05, hy + 0.03)], bill, rim=0.02)
        p.eye(hx + 0.03, hy - 0.04, 0.016, C('e8c030'))
    else:
        stubs(p, [(-0.08, -0.02), (0.08, -0.02)], [], leg, (0.05, 0.05))
        p.part([(-0.16, 0.0), (-0.24, -0.5), (-0.1, -0.68), (0, -0.6), (0.1, -0.68), (0.24, -0.5), (0.16, 0.0)], lace,
               lambda d, p: [p.line([(x * 0.5, -0.05), (x, -0.6)], dim(lace, 0.12), 2, d) for x in (-0.2, -0.1, 0.0, 0.1, 0.2)], rim=0.04)
        merged(p, [
            lambda e: ell(0, -0.05, 0.17 - e, 0.32 - e, 0.0, 80),
            lambda e: tube([(0, 0.2), (0.03, 0.35), (0, 0.48)], [0.07 - e, 0.05 - e, 0.045 - e]),
            lambda e: ell(0, 0.5, 0.06 - e, 0.07 - e),
        ], white)
        p.part([(-0.04, 0.55), (0, 0.92), (0.04, 0.55)], bill, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.045, 0.5, 0.014, C('e8c030'))
make('Fish_Pit_MannequinCrab', mannequin_egret)

def hatbox_lamp_shell(p, side):
    # a lamp shell (brachiopod): two round shells one fitting over the other like a hatbox and its lid, cream banded
    # with dusty pink, a fleshy stalk out of the hinge end
    cream, pink, stalk, seam = C('f2e8d4'), C('d8a0a4'), C('c89078'), C('a07870')
    if side:
        p.part(tube([(-0.4, 0.12), (-0.62, 0.24), (-0.7, 0.4)], [0.07, 0.06, 0.05]), stalk, rim=0.04)
        box = [(-0.5, -0.1), (-0.46, -0.28), (0.46, -0.28), (0.5, -0.1), (0.5, 0.26), (0.46, 0.32), (-0.46, 0.32), (-0.5, 0.26)]
        def deco(d, p):
            for y in (0.0, 0.14): p.line([(-0.5, y), (0.5, y)], pink, 14, d)
            p.line([(-0.5, -0.12), (0.5, -0.12)], seam, 4, d)
            p.line([(-0.2, -0.28), (-0.1, -0.36), (0.1, -0.36), (0.2, -0.28)], seam, 4, d)
        p.part(box, cream, deco, rim=0.04)
        p.part([(-0.53, -0.12), (-0.5, -0.32), (0.5, -0.32), (0.53, -0.12)], lit(cream, 0.3), lambda d, p: p.line([(-0.5, -0.2), (0.5, -0.2)], pink, 8, d), rim=0.04)
    else:
        p.part(tube([(0, -0.4), (0, -0.62), (0.04, -0.76)], [0.07, 0.06, 0.05]), stalk, rim=0.04)
        def deco(d, p):
            for r, c in ((0.48, pink), (0.38, cream), (0.3, pink), (0.2, cream)): p.dot(0, 0, r, c, d)
            p.dot(0, 0, 0.06, seam, d)
        p.part(ell(0, 0, 0.56, 0.56), lit(cream, 0.2), deco, rim=0.04)
make('Fish_Pit_HatboxSnail', hatbox_lamp_shell, 0.7)

def price_tag_butterflyfish(p, side):
    # a threadfin butterflyfish: a flat white disc of a fish like a card tag, fine slanting lines across it, a round
    # black spot near the tail like the punched hole, a black bar through the eye, yellow at the back, a long thread
    # trailing from the back fin like the tag's string; a little pointed snout
    white, lineC, black, yellow = C('f6f6f2'), C('9a9a96'), C('1a1a1a'), C('f0c830')
    B = Body(-0.45, 0.45, lambda t: 0.04 + 0.36 * blob(t, 0.5, 0.8), lambda t: 0.04 + 0.32 * blob(t, 0.5, 0.8), lambda t: 0.02 + 0.07 * blob(t, 0.55))
    if side:
        p.line(path(lambda u: (-0.2 - 0.6 * u, -0.38 + 0.25 * u + 0.06 * math.sin(u * 7)), 14), OL, 6)
        p.line(path(lambda u: (-0.2 - 0.6 * u, -0.38 + 0.25 * u + 0.06 * math.sin(u * 7)), 14), yellow, 3)
    caudal(p, side, B, 'trunc', yellow, 0.55)
    dorsal(p, side, B, 0.15, 0.7, 0.1, yellow, 'low')
    dorsal(p, side, B, 0.15, 0.55, 0.08, yellow, 'low', where='bot')
    def deco(d, p):
        if side:
            for k in range(-6, 8): p.line([(k * 0.08 - 0.2, -0.4), (k * 0.08 + 0.1, 0.4)], lineC, 2, d)
            p.dot(-0.18, -0.12, 0.09, black, d); p.dot(-0.18, -0.12, 0.05, lit(black, 0.2), d)
            p.line([(0.3, -0.36), (0.3, 0.36)], black, 14, d)
            p.line([(-0.45, -0.1), (-0.32, 0.3)], yellow, 18, d)
        else:
            p.line([(-0.1, 0.3), (0.1, 0.3)], black, 10, d)
    p.part(B.side_pts() if side else B.top_pts(), white, deco, rim=0.04)
    if side:
        p.part([(0.42, -0.03), (0.54, 0.0), (0.42, 0.03)], white, rim=0.03)
        p.eye(0.3, -0.05, 0.03)
    else:
        for s in (-1, 1): p.eye(s * 0.05, 0.3, 0.025)
make('Fish_Pit_PriceTagSquid', price_tag_butterflyfish, 0.7)

def lift_operator_spider(p, side):
    # a diving bell spider in its bell: a great silver bubble of air held in silk, and the spider at the front of it,
    # velvet maroon banded brass, a round abdomen in the bell, eight stub legs, two fangs
    maroon, brass, bell, silk, fang = C('6a1c2a'), C('c8a04a'), C('d8e8f4', 110), C('f0f4f8', 150), C('2a1014')
    bx, by = (-0.25, -0.05) if side else (0.0, -0.25)
    p.dot(bx, by, 0.6, bell)
    for k in range(6):
        a = k * math.pi / 3 + 0.3
        p.line([(bx + 0.6 * math.cos(a), by + 0.6 * math.sin(a)), (bx + 0.6 * math.cos(a + 1.6), by + 0.6 * math.sin(a + 1.6))], silk, 2)
    p.dot(bx - 0.22, by - 0.25, 0.1, C('ffffff', 150))
    if side:
        stubs(p, [(0.02 + k * 0.12, 0.17) for k in range(4)], [(0.08 + k * 0.12, 0.14) for k in range(4)], maroon, (0.035, 0.08), 0.2)
        merged(p, [lambda e: ell(-0.2, -0.02, 0.28 - e, 0.22 - e), lambda e: ell(0.3, 0.02, 0.18 - e, 0.14 - e)], maroon,
               lambda d, p: [p.line([(-0.36, -0.2), (-0.36, 0.18)], brass, 7, d), p.line([(-0.2, -0.24), (-0.2, 0.22)], brass, 7, d), p.line([(-0.04, -0.2), (-0.04, 0.18)], brass, 7, d)])
        p.part([(0.44, 0.06), (0.5, 0.18), (0.42, 0.12)], fang, rim=0.02)
        for k in range(3): p.dot(0.36 + k * 0.04, -0.06, 0.016, C('f0d070'))
    else:
        stubs(p, [(s * (0.2 + 0.02 * k), 0.1 + k * 0.08) for k in range(4) for s in (-1, 1)], [], maroon, (0.08, 0.035))
        merged(p, [lambda e: ell(0, -0.2, 0.22 - e, 0.28 - e), lambda e: ell(0, 0.25, 0.15 - e, 0.17 - e)], maroon,
               lambda d, p: [p.line([(-0.2, y), (0.2, y)], brass, 7, d) for y in (-0.36, -0.2, -0.04)])
        for s in (-1, 1):
            p.part([(s * 0.04, 0.4), (s * 0.06, 0.5), (s * 0.02, 0.45)], fang, rim=0.02)
            p.dot(s * 0.05, 0.3, 0.018, C('f0d070'))
make('Fish_Pit_LiftAngler', lift_operator_spider, 0.6)

def fur_coat_sloth(p, side):
    # a sloth: a long shaggy body like an old fur coat, grey-brown, green with weed, a small round head with a pale
    # face and dark stripes from the eyes, a little snub smile; stub limbs with long hooked claws
    fur, pale, mask, weed, claw = C('8a7a62'), C('d8ccb0'), C('3a2e22'), C('6a8a4a'), C('2e2a24')
    rnd = __import__('random').Random(1313)
    def hook(x, y, dx, dy):
        for k in (-1, 0, 1):
            pts = path(lambda u: (x + dx * u + 0.02 * k, y + dy * u * (1 - 0.6 * u) + 0.02 * k), 6)
            p.line(pts, OL, 6); p.line(pts, C('5a5246'), 3)
    if side:
        stubs(p, [(-0.45, 0.22), (0.28, 0.2)], [(-0.38, 0.2), (0.35, 0.18)], fur, (0.07, 0.1), 0.3)
        hook(-0.43, 0.3, 0.1, 0.12); hook(0.3, 0.28, 0.1, 0.12)
        strands = [(rnd.uniform(-0.65, 0.35), rnd.uniform(-0.18, 0.18)) for i in range(28)]
        merged(p, [lambda e: ell(-0.12, 0.0, 0.58 - e, 0.24 - e, 0.0, 120, bump=lambda a: 1 + 0.05 * abs(math.sin(a * 17)))], fur,
               lambda d, p: [[p.line([(x, y), (x - 0.08, y + 0.05)], dim(fur, 0.25), 4, d) for x, y in strands], [p.dot(x, y, 0.03, weed, d) for x, y in strands[:9]]])
        p.part(ell(0.52, -0.06, 0.15, 0.14, 0.0, 48, bump=lambda a: 1 + 0.04 * abs(math.sin(a * 11))), fur, rim=0.04)
        p.part(ell(0.58, -0.04, 0.09, 0.08), pale, lambda d, p: p.line([(0.52, -0.09), (0.64, -0.04)], mask, 7, d), rim=0.03)
        p.eye(0.57, -0.07, 0.016, OL, False)
        p.dot(0.66, -0.02, 0.016, OL)
        p.line([(0.6, 0.02), (0.65, 0.02)], OL, 2)
    else:
        stubs(p, [(-0.24, -0.44), (0.24, -0.44), (-0.24, 0.24), (0.24, 0.24)], [], fur, (0.09, 0.07))
        strands = [(rnd.uniform(-0.18, 0.18), rnd.uniform(-0.6, 0.3)) for i in range(28)]
        merged(p, [lambda e: ell(0, -0.12, 0.24 - e, 0.56 - e, 0.0, 120, bump=lambda a: 1 + 0.05 * abs(math.sin(a * 17)))], fur,
               lambda d, p: [[p.line([(x, y), (x + 0.04, y - 0.08)], dim(fur, 0.25), 4, d) for x, y in strands], [p.dot(x, y, 0.03, weed, d) for x, y in strands[:9]]])
        p.part(ell(0, 0.52, 0.14, 0.15), fur, rim=0.04)
        p.part(ell(0, 0.58, 0.09, 0.08), pale, lambda d, p: [p.line([(s * 0.03, 0.56), (s * 0.09, 0.6)], mask, 6, d) for s in (-1, 1)], rim=0.03)
        for s in (-1, 1): p.eye(s * 0.04, 0.57, 0.014, OL, False)
make('Fish_Pit_FurCuttle', fur_coat_sloth, 0.65)

def floorwalker_crocodile(p, side):
    # a salt-water crocodile: long and charcoal-grey, a long tapering snout with teeth showing, rows of ridged scutes
    # down the back and a tall-ridged tail, pale scales at the throat and at the joints of the tail like shirt cuffs;
    # four stub legs
    char, scute, pale, tooth = C('3a3e3c'), C('262a28'), C('c8c8b8'), C('f0ead8')
    if side: sp = path(lambda u: (-0.92 + 1.5 * u, 0.04 * math.sin(u * math.pi * 1.3)), 44)
    else: sp = path(lambda u: (0.08 * math.sin(u * math.pi * 1.3), -0.92 + 1.5 * u), 44)
    rr = [0.012 + 0.16 * min(1.0, u * 1.7) ** 1.1 for u in [i / 43.0 for i in range(44)]]
    for i in (14, 34):
        x, y = sp[i]
        if side: stubs(p, [(x, y + rr[i] + 0.04)], [(x + 0.07, y + rr[i] + 0.01)], char, (0.06, 0.08), 0.3)
        else: stubs(p, [(x - rr[i] - 0.05, y), (x + rr[i] + 0.05, y)], [], char, (0.08, 0.06))
    if side:
        for i in range(3, 38, 2):
            x, y = sp[i]; h = 0.04 + (0.05 if i < 22 else 0.02)
            p.part([(x - 0.03, y - rr[i] + 0.02), (x, y - rr[i] - h), (x + 0.03, y - rr[i] + 0.02)], scute, rim=0.02)
    def deco(d, p):
        for i in range(5, 40, 3):
            x, y = sp[i]
            if side: p.line([(x, y - rr[i]), (x, y + rr[i])], scute, 3, d)
            else:
                p.line([(x - rr[i] * 0.6, y), (x + rr[i] * 0.6, y)], scute, 3, d)
                for s in (-1, 1): p.dot(x + s * rr[i] * 0.3, y, 0.018, scute, d)
        for i in (12, 20):
            x, y = sp[i]
            if side: p.line([(x, y - rr[i]), (x, y + rr[i])], pale, 9, d)
            else: p.line([(x - rr[i], y), (x + rr[i], y)], pale, 9, d)
        if side: p.line([(sp[i][0], sp[i][1] + rr[i] * 0.75) for i in range(22, 44)], pale, 10, d)
    p.part(tube(sp, rr), char, deco, rim=0.04)
    hx, hy = sp[-1]
    if side:
        p.part([(hx - 0.05, hy - 0.12), (hx + 0.1, hy - 0.1), (hx + 0.42, hy - 0.03), (hx + 0.44, hy + 0.03), (hx + 0.1, hy + 0.08), (hx - 0.05, hy + 0.13)], char,
               lambda d, p: [p.line([(hx + 0.05, hy + 0.06), (hx + 0.4, hy + 0.02)], pale, 6, d), p.line([(hx, hy + 0.02), (hx + 0.43, hy + 0.0)], OL, 3, d)], rim=0.04)
        for k in range(6): p.line([(hx + 0.08 + k * 0.055, hy + 0.0), (hx + 0.09 + k * 0.055, hy + 0.04)], tooth, 3)
        p.part(ell(hx + 0.04, hy - 0.11, 0.04, 0.03), char, rim=0.03)
        p.eye(hx + 0.04, hy - 0.11, 0.016, C('c8b040'))
    else:
        p.part([(hx - 0.13, hy - 0.04), (hx + 0.13, hy - 0.04), (hx + 0.07, hy + 0.3), (hx + 0.03, hy + 0.4), (hx - 0.03, hy + 0.4), (hx - 0.07, hy + 0.3)], char, rim=0.04)
        for s in (-1, 1):
            p.part(ell(hx + s * 0.08, hy + 0.02, 0.035, 0.04), char, rim=0.03)
            p.eye(hx + s * 0.08, hy + 0.02, 0.014, C('c8b040'))
make('Fish_Pit_FloorwalkerShark', floorwalker_crocodile, 0.55)

def grotto_reindeer(p, side):
    # a vast old reindeer: a heavy grey-brown body, a great white ruff at the throat like a beard, a red harness with
    # little gold bells, great branching antlers hung with tinsel and paper snow; stub legs
    fur, ruff, red, gold, antler, tinsel = C('7a6650'), C('f2eee4'), C('c82a2a'), C('f0c840'), C('c8b48a'), [C('e83a5a'), C('40c0e8'), C('f0d040'), C('ffffff')]
    def tree(x, y, dx, dy, n, w, d=None):
        # a branching antler from (x, y) toward (dx, dy)
        tips = []
        def br(x0, y0, ang, L, lvl):
            x1, y1 = x0 + L * math.cos(ang), y0 + L * math.sin(ang)
            p.line([(x0, y0), (x1, y1)], OL, w + 4 - lvl * 2)
            p.line([(x0, y0), (x1, y1)], antler, w - lvl * 2)
            tips.append((x1, y1))
            if lvl < n:
                br(x1, y1, ang - 0.5, L * 0.62, lvl + 1)
                br(x1, y1, ang + 0.4, L * 0.7, lvl + 1)
        br(x, y, math.atan2(dy, dx), math.hypot(dx, dy), 0)
        for k, (tx, ty) in enumerate(tips[1:]): p.dot(tx, ty, 0.022, tinsel[k % 4])
    if side:
        stubs(p, [(-0.5, 0.28), (0.12, 0.27)], [(-0.42, 0.25), (0.2, 0.24)], fur, (0.08, 0.1))
        tree(0.5, -0.36, -0.25, -0.3, 2, 9)
        merged(p, [
            lambda e: ell(-0.18, 0.04, 0.52 - e, 0.26 - e, 0.0, 96),
            lambda e: tube([(0.2, 0.0), (0.38, -0.18), (0.5, -0.28)], [0.17 - e, 0.13 - e, 0.11 - e]),
            lambda e: tube([(0.48, -0.3), (0.66, -0.22), (0.78, -0.16)], [0.1 - e, 0.08 - e, 0.06 - e]),
        ], fur, lambda d, p: p.line([(-0.6, 0.22), (0.1, 0.24)], lit(fur, 0.25), 12, d))
        p.part(ell(0.34, 0.0, 0.14, 0.22, 0.3, 48, bump=lambda a: 1 + 0.12 * abs(math.sin(a * 9))), ruff, rim=0.04)
        p.part([(-0.02, -0.22), (0.08, -0.24), (0.14, 0.28), (0.04, 0.3)], red, lambda d, p: [p.dot(0.06 + k * 0.012, -0.12 + k * 0.12, 0.03, gold, d) for k in range(4)], rim=0.04)
        tree(0.46, -0.36, -0.1, -0.36, 2, 10)
        p.part(ell(0.42, -0.36, 0.05, 0.03, -0.5), fur, rim=0.03)
        p.eye(0.6, -0.25, 0.02, OL, False)
        p.dot(0.8, -0.16, 0.03, C('2a2220'))
    else:
        stubs(p, [(-0.3, -0.46), (0.3, -0.46), (-0.28, 0.12), (0.28, 0.12)], [], fur, (0.09, 0.08))
        merged(p, [
            lambda e: ell(0, -0.16, 0.28 - e, 0.52 - e, 0.0, 96),
            lambda e: tube([(0, 0.25), (0, 0.5), (0, 0.72)], [0.13 - e, 0.1 - e, 0.07 - e]),
        ], fur)
        p.part(ell(0, 0.3, 0.2, 0.12, 0.0, 48, bump=lambda a: 1 + 0.12 * abs(math.sin(a * 9))), ruff, rim=0.04)
        p.part([(-0.27, 0.1), (0.27, 0.1), (0.27, 0.18), (-0.27, 0.18)], red, lambda d, p: [p.dot(x, 0.14, 0.03, gold, d) for x in (-0.18, -0.06, 0.06, 0.18)], rim=0.04)
        for s in (-1, 1):
            tree(s * 0.06, 0.5, s * 0.3, -0.12, 2, 9)
            p.eye(s * 0.06, 0.58, 0.018, OL, False)
        p.dot(0, 0.76, 0.03, C('2a2220'))
make('Fish_Pit_GrottoSeal', grotto_reindeer, 0.55)

# ------------------------------------------------------------------ redesign 14 (9 Dec): the drowned planetarium
def usher_pineconefish(p, side):
    # a pineconefish: round and armoured in big gold scales edged dark like braid, a spiny back fin, a big eye, and a
    # little light on its jaw like a torch
    gold, edge, fin, lamp, glow = C('e0b040'), C('7a5418'), C('c89830', 235), C('f8f0a0'), C('f8f0a0', 70)
    B = Body(-0.5, 0.5, lambda t: 0.04 + 0.3 * blob(t, 0.55, 0.6), lambda t: 0.04 + 0.28 * blob(t, 0.55, 0.6), lambda t: 0.04 + 0.2 * blob(t, 0.55, 0.6))
    caudal(p, side, B, 'fork', fin, 0.6)
    dorsal(p, side, B, 0.4, 0.8, 0.16, fin, 'spiny')
    dorsal(p, side, B, 0.15, 0.4, 0.08, fin, 'low')
    side_fin(p, side, B, 0.7, 0.13, fin)
    def deco(d, p):
        for r in range(-4, 5):
            for c in range(-5, 7):
                x, y = (c * 0.11 + (0.055 if r % 2 else 0), r * 0.1) if side else (r * 0.08, c * 0.11 + (0.055 if r % 2 else 0))
                p.line(ell(x, y, 0.06, 0.055, 0, 12, 0.2, math.pi - 0.2) if side else ell(x, y, 0.05, 0.06, 0, 12, 0.2, math.pi - 0.2), edge, 3, d)
    p.part(B.side_pts() if side else B.top_pts(), gold, deco, rim=0.04)
    if side:
        p.part(ell(0.44, 0.1, 0.05, 0.03), lamp, rim=0.02)
        for k in range(3): p.line([(0.5, 0.1), (0.62 + k * 0.02, 0.04 + k * 0.06)], C('f8f0a0'), 2)
        p.eye(0.34, -0.06, 0.06)
    else:
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.44, 0.03, 0.05), lamp, rim=0.02)
            p.eye(s * 0.14, 0.32, 0.05)
make('Fish_Pit_UsherCrab', usher_pineconefish, 0.65)

def dome_larvacean(p, side):
    # a larvacean in its house: a vast clear blue dome of mucus with fine filter threads across it like the lines of a
    # star chart, and in the middle the little animal itself, a pale trunk and a beating tail
    house, thread, star, trunk, tail = C('5a8ad8', 95), C('a8c8f8', 160), C('f4f8ff'), C('f0e0d0'), C('e8d8c8', 220)
    pts = [(-0.4, -0.2), (-0.15, -0.38), (0.2, -0.3), (0.42, -0.05), (0.3, 0.25), (-0.05, 0.3), (-0.35, 0.15), (0.0, -0.05)]
    links = [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (6, 0), (1, 7), (7, 4), (7, 6)]
    if side:
        out = ell(0, 0.0, 0.72, 0.5, 0, 96, bump=lambda a: 1 + 0.03 * math.sin(a * 7))
        sy = lambda x, y: (x, y * 0.8)
    else:
        out = ell(0, 0, 0.66, 0.66, 0, 96, bump=lambda a: 1 + 0.03 * math.sin(a * 7))
        sy = lambda x, y: (x * 1.0, y * 1.2)
    def deco(d, p):
        for a, b in links: p.line([sy(*pts[a]), sy(*pts[b])], thread, 3, d)
        for x, y in pts: p.dot(sy(x, y)[0], sy(x, y)[1], 0.025, star, d)
        for k in range(8):
            a = k * math.pi / 4
            p.line([(0.1 * math.cos(a), 0.1 * math.sin(a)), (0.6 * math.cos(a), 0.42 * math.sin(a) if side else 0.6 * math.sin(a))], C('a8c8f8', 70), 2, d)
    p.part(out, house, deco, rim=0.03)
    p.part(ell(0.06, 0.04, 0.07, 0.06), trunk, rim=0.025)
    tl = path(lambda u: (0.0 - 0.28 * u, 0.06 + 0.06 * math.sin(u * 6)), 10) if side else path(lambda u: (0.04 * math.sin(u * 6), 0.0 - 0.28 * u), 10)
    p.line(tl, OL, 9); p.line(tl, tail, 5)
make('Fish_Pit_DomeJelly', dome_larvacean, 0.65)

def orrery_whirligig(p, side):
    # a whirligig beetle: a glossy oval blue-black shell, the wing cases split down the middle, spotted gold like
    # little planets, a short blunt head with its eyes split in two (one pair for above the water, one for below);
    # stub paddle legs
    black, sheen, gold, leg = C('1c2440'), C('4a6ab0'), C('e8c040'), C('2a2e3a')
    if side:
        stubs(p, [(-0.2, 0.16), (0.05, 0.16), (0.28, 0.15)], [(-0.12, 0.13), (0.13, 0.13), (0.34, 0.12)], leg, (0.05, 0.06), 0.4)
        dome = path(lambda u: (-0.6 + 1.2 * u, 0.12 - 0.36 * math.sin(u * math.pi) ** 0.8), 40) + [(0.6, 0.16), (-0.6, 0.16)]
        p.part(dome, black, lambda d, p: [p.line(path(lambda u: (-0.45 + 0.8 * u, -0.12 - 0.08 * math.sin(u * math.pi)), 10), sheen, 8, d),
                                         [p.dot(x, y, 0.035, gold, d) for x, y in ((-0.35, -0.02), (-0.1, -0.12), (0.18, -0.08), (0.05, 0.04), (0.35, 0.0))]], rim=0.04)
        p.part(ell(0.6, 0.04, 0.1, 0.09), black, rim=0.04)
        p.dot(0.64, -0.01, 0.022, C('8aa0c8')); p.dot(0.64, 0.09, 0.022, C('8aa0c8'))
    else:
        stubs(p, [(s * 0.38, y) for y in (-0.15, 0.05, 0.25) for s in (-1, 1)], [], leg, (0.08, 0.04))
        p.part(ell(0, -0.05, 0.38, 0.56), black, lambda d, p: [p.line([(0, -0.6), (0, 0.4)], OL, 4, d), p.line([(-0.2, -0.4), (-0.15, 0.2)], sheen, 8, d),
                                                            [p.dot(x, y, 0.04, gold, d) for x, y in ((-0.18, -0.3), (0.2, -0.2), (-0.15, 0.1), (0.18, 0.18), (0.08, -0.45))]], rim=0.04)
        p.part(ell(0, 0.55, 0.2, 0.1), black, rim=0.04)
        for s in (-1, 1): p.dot(s * 0.16, 0.56, 0.03, C('8aa0c8'))
make('Fish_Pit_OrreryFish', orrery_whirligig, 0.55)

def projector_stargazer(p, side):
    # a stargazer: a heavy fish with a great broad flat head, its eyes on top looking up and its big mouth turned up
    # too, a body tapering back to a square tail, dark blue-grey speckled with points of light like stars
    skin, belly, star, fin = C('2e3a4e'), C('8a94a6'), C('f4f8ff'), C('3e4a60', 235)
    rnd = __import__('random').Random(1414)
    B = Body(-0.72, 0.55, lambda t: 0.05 + 0.2 * min(1.0, t * 1.6) ** 0.8, lambda t: 0.05 + 0.16 * min(1.0, t * 1.5), lambda t: 0.05 + 0.3 * min(1.0, t * 1.4) ** 1.2)
    caudal(p, side, B, 'trunc', fin, 0.55)
    side_fin(p, side, B, 0.62, 0.26, fin, kind='wing')
    dorsal(p, side, B, 0.25, 0.55, 0.08, fin, 'low')
    sp = [(rnd.uniform(0.05, 0.98), rnd.uniform(-0.9, 0.7)) for i in range(30)]
    def deco(d, p):
        if side: p.line([B.M(True)(t / 20.0, 0.85) for t in range(21)], belly, 10, d)
        for t, v in sp: p.dot(*B.M(side)(t, v), r=0.012 + 0.01 * (int(t * 97) % 2), col=star, d=d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco, rim=0.04)
    if side:
        p.part([(0.5, -0.2), (0.6, -0.22), (0.6, 0.02), (0.5, -0.02)], C('1a2030'), lambda d, p: [p.line([(0.52 + k * 0.025, -0.19), (0.52 + k * 0.025, -0.05)], C('d8d0c0'), 2, d) for k in range(4)], rim=0.03)
        p.eye(0.4, -0.25, 0.05, C('c8d8f8'))
    else:
        p.part(ell(0, 0.53, 0.26, 0.05), C('1a2030'), rim=0.03)
        for s in (-1, 1): p.eye(s * 0.09, 0.4, 0.05, C('c8d8f8'))
make('Fish_Pit_ProjectorOctopus', projector_stargazer, 0.6)

def meteor_arrow_worm(p, side):
    # an arrow worm: a slender glass-clear torpedo with a streak of white down the middle, a crown of curved grasping
    # spines at the head, little side fins and a flat tail fin like the flights of an arrow; a faint trail behind
    glass, streak, spine, trail = C('d8ecf4', 150), C('ffffff'), C('f0e8c8'), C('ffffff', 50)
    if side: sp = path(lambda u: (-0.6 + 1.3 * u, 0.0), 20)
    else: sp = path(lambda u: (0.0, -0.6 + 1.3 * u), 20)
    for k in range(4):
        if side: p.line([(-1.0, 0.0), (-0.6, 0.0)], C('ffffff', 30 + k * 15), 24 - k * 5)
        else: p.line([(0.0, -1.0), (0.0, -0.6)], C('ffffff', 30 + k * 15), 24 - k * 5)
    rr = [0.02 + 0.05 * math.sin(min(1.0, u * 1.1) * math.pi) ** 0.6 for u in [i / 19.0 for i in range(20)]]
    def fins(x, y, L, W):
        if side: return [(x, y), (x - L, y - W), (x - L * 1.4, y), (x - L, y + W)]
        return [(x, y), (x - W, y - L), (x, y - L * 1.4), (x + W, y - L)]
    p.part(fins(*(sp[2] if side else sp[2]), L=0.14, W=0.1), glass, rim=0.03)
    if side: p.part([(-0.05, -0.04), (-0.25, -0.1), (-0.3, 0.0), (-0.25, 0.1), (-0.05, 0.04)], glass, rim=0.03)
    else: p.part([(-0.04, -0.05), (-0.1, -0.25), (0.0, -0.3), (0.1, -0.25), (0.04, -0.05)], glass, rim=0.03)
    p.part(tube(sp, rr), glass, lambda d, p: p.line(sp[1:-2], streak, 6, d), rim=0.03)
    hx, hy = sp[-1]
    for k in range(-3, 4):
        if side: pts = path(lambda u: (hx + 0.12 * u, hy + k * 0.012 + k * 0.03 * u - 0.02 * u * u * k), 5)
        else: pts = path(lambda u: (hx + k * 0.012 + k * 0.03 * u, hy + 0.12 * u), 5)
        p.line(pts, OL, 5); p.line(pts, spine, 3)
    if side: p.dot(hx - 0.02, hy - 0.02, 0.012, OL)
    else:
        for s in (-1, 1): p.dot(hx + s * 0.02, hy - 0.02, 0.012, OL)
make('Fish_Pit_MeteorEel', meteor_arrow_worm, 0.65)

def blackout_jaguar(p, side):
    # a black jaguar swimming: a long heavy black body, the rosettes showing faintly where starlight falls, a broad
    # head with a short muzzle and small round ears, pale eyes like the rim of an eclipse, a long thick tail; stub legs
    black, ros, pale, whisk = C('16181e'), C('343a4a'), C('d8e4f0'), C('8a90a0')
    rnd = __import__('random').Random(1415)
    if side:
        stubs(p, [(-0.46, 0.2), (0.22, 0.19)], [(-0.38, 0.17), (0.3, 0.16)], black, (0.08, 0.1))
        tl = path(lambda u: (-0.6 - 0.35 * u, -0.02 + 0.1 * math.sin(u * 3.0) - 0.05 * u), 12)
        p.part(tube(tl, taper(12, 0.07, 0.045)), black, rim=0.04)
        ros_pts = [(rnd.uniform(-0.6, 0.2), rnd.uniform(-0.12, 0.1)) for i in range(18)]
        merged(p, [lambda e: ell(-0.18, 0.02, 0.5 - e, 0.18 - e, 0.0, 96),
                   lambda e: ell(0.2, -0.04, 0.16 - e, 0.17 - e),
                   lambda e: ell(0.44, -0.06, 0.15 - e, 0.13 - e),
                   lambda e: ell(0.6, -0.01, 0.08 - e, 0.07 - e)], black,
               lambda d, p: [p.line(ell(x, y, 0.045, 0.035, 0, 14, 0.3, 2 * math.pi - 0.3), ros, 4, d) for x, y in ros_pts])
        p.part([(0.36, -0.14), (0.38, -0.25), (0.45, -0.17)], black, rim=0.03)
        p.eye(0.52, -0.1, 0.028, pale)
        p.dot(0.67, -0.03, 0.022, C('3a3a40'))
        for k in range(3): p.line([(0.6, 0.02 + k * 0.015), (0.76, -0.01 + k * 0.04)], whisk, 2)
    else:
        stubs(p, [(-0.2, -0.42), (0.2, -0.42), (-0.2, 0.15), (0.2, 0.15)], [], black, (0.09, 0.08))
        tl = path(lambda u: (0.08 * math.sin(u * 3.0), -0.6 - 0.35 * u), 12)
        p.part(tube(tl, taper(12, 0.07, 0.045)), black, rim=0.04)
        ros_pts = [(rnd.uniform(-0.12, 0.12), rnd.uniform(-0.55, 0.2)) for i in range(18)]
        merged(p, [lambda e: ell(0, -0.15, 0.18 - e, 0.48 - e, 0.0, 96), lambda e: ell(0, 0.38, 0.15 - e, 0.14 - e), lambda e: ell(0, 0.52, 0.08 - e, 0.08 - e)], black,
               lambda d, p: [p.line(ell(x, y, 0.035, 0.045, 0, 14, 0.3, 2 * math.pi - 0.3), ros, 4, d) for x, y in ros_pts])
        for s2 in (-1, 1):
            p.part([(s2 * 0.08, 0.32), (s2 * 0.17, 0.27), (s2 * 0.14, 0.38)], black, rim=0.03)
            p.eye(s2 * 0.07, 0.44, 0.026, pale)
            for k in range(3): p.line([(s2 * 0.05, 0.55), (s2 * 0.2, 0.52 + k * 0.04)], whisk, 2)
make('Fish_Pit_BlackoutShark', blackout_jaguar, 0.6)

def crater_puffer(p, side):
    # a vast pufferfish blown up round as a full moon: grey-white, pocked all over with round grey craters, short
    # spines all over, little fins and tail, a small beak of a mouth, a round eye
    moon, crater, rimc, spine, fin = C('e8e6de'), C('b8b6ae'), C('f6f4ee'), C('c8c6be'), C('d8d6ce', 230)
    rnd = __import__('random').Random(1416)
    cx = -0.05 if side else 0.0
    if side: p.part([(-0.62, 0.0), (-0.86, -0.16), (-0.82, 0.0), (-0.86, 0.16)], fin, rim=0.04)
    else: p.part([(0.0, -0.62), (-0.16, -0.86), (0.0, -0.82), (0.16, -0.86)], fin, rim=0.04)
    for k in range(40):
        a = k * 2 * math.pi / 40
        x0, y0 = cx + 0.62 * math.cos(a), 0.62 * math.sin(a)
        p.line([(x0, y0), (cx + 0.7 * math.cos(a), 0.7 * math.sin(a))], OL, 5)
        p.line([(x0, y0), (cx + 0.69 * math.cos(a), 0.69 * math.sin(a))], spine, 3)
    cr = [(rnd.uniform(-0.45, 0.4), rnd.uniform(-0.45, 0.45), rnd.uniform(0.04, 0.1)) for i in range(16)]
    def deco(d, p):
        for x, y, r in cr:
            if (x) ** 2 + y ** 2 > 0.3: continue
            p.dot(cx + x, y, r + 0.012, rimc, d); p.dot(cx + x + 0.008, y + 0.008, r, crater, d)
    p.part(ell(cx, 0, 0.64, 0.64, 0, 120), moon, deco, rim=0.04)
    if side:
        p.part(ell(0.25, 0.18, 0.1, 0.06, 0.6), fin, rim=0.03)
        p.part(ell(0.6, 0.04, 0.05, 0.045), C('a8a296'), rim=0.03)
        p.eye(0.4, -0.12, 0.05)
    else:
        for s in (-1, 1):
            p.part(ell(s * 0.6, 0.12, 0.08, 0.05, s * 0.6), fin, rim=0.03)
            p.eye(s * 0.22, 0.42, 0.05)
        p.part(ell(0, 0.63, 0.06, 0.04), C('a8a296'), rim=0.03)
make('Fish_Pit_CraterWhale', crater_puffer, 0.7)

# ------------------------------------------------------------------ redesign 15 (9 Dec): the drowned ballroom
def waltz_grebe(p, side):
    # a great crested grebe swimming: a low boat of a body, brown above and white in front, a long thin upright neck,
    # a crimson crest and a gold ruff about the face, a dagger bill; stub feet at the back
    brown, white, crest, ruff, bill = C('6a5440'), C('f2eee6'), C('c8282a'), C('e0a030'), C('c08a8a')
    if side:
        stubs(p, [(-0.5, 0.2)], [(-0.44, 0.18)], C('5a5a50'), (0.06, 0.06), 0.4)
        neck = path(lambda u: (0.28 + 0.06 * u, 0.0 - 0.42 * u), 10)
        merged(p, [lambda e: ell(-0.12, 0.06, 0.46 - e, 0.16 - e, 0.05, 80),
                   lambda e: tube(neck, taper(10, 0.1 - e, 0.06 - e)),
                   lambda e: ell(0.36, -0.46, 0.08 - e, 0.07 - e)], white,
               lambda d, p: [p.line(path(lambda u: (-0.6 + 0.85 * u, -0.07 - 0.05 * math.sin(u * math.pi)), 12), brown, 90, d),
                             p.line([(0.33, -0.05), (0.35, -0.42)], brown, 8, d)])
        p.part([(0.3, -0.5), (0.26, -0.64), (0.34, -0.54), (0.36, -0.66), (0.42, -0.5)], crest, rim=0.03)
        p.part(ell(0.33, -0.4, 0.08, 0.06, -0.3, 30, bump=lambda a: 1 + 0.15 * abs(math.sin(a * 6))), ruff, rim=0.03)
        p.part([(0.42, -0.49), (0.66, -0.45), (0.42, -0.42)], bill, rim=0.02)
        p.eye(0.39, -0.48, 0.016, C('d02020'))
    else:
        stubs(p, [(-0.1, -0.5), (0.1, -0.5)], [], C('5a5a50'), (0.06, 0.06))
        merged(p, [lambda e: ell(0, -0.1, 0.18 - e, 0.44 - e, 0.0, 80),
                   lambda e: tube([(0, 0.26), (0, 0.44)], [0.08 - e, 0.06 - e]),
                   lambda e: ell(0, 0.48, 0.07 - e, 0.08 - e)], brown, lambda d, p: p.line([(0, -0.45), (0, 0.2)], dim(brown, 0.2), 5, d))
        for s in (-1, 1): p.part(ell(s * 0.08, 0.45, 0.07, 0.05, s * 0.5, 30, bump=lambda a: 1 + 0.15 * abs(math.sin(a * 6))), ruff, rim=0.03)
        p.part([(-0.04, 0.42), (0, 0.32), (0.04, 0.42)], crest, rim=0.02)
        p.part([(-0.025, 0.55), (0, 0.78), (0.025, 0.55)], bill, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.045, 0.5, 0.015, C('d02020'))
make('Fish_Pit_WaltzCrab', waltz_grebe, 0.6)

def chandelier_gnat(p, side):
    # a cave glowworm, the larva of a fungus gnat: a little pale soft larva lit blue-green at the tail, hanging threads
    # of silk beaded with drops like the crystals of a chandelier
    larva, glow, light, thread, drop = C('e8e0d0'), C('6affd8', 60), C('9affe8'), C('dde8f0', 150), C('e8f8ff')
    if side:
        for k in range(9):
            x = -0.5 + k * 0.12
            L = 0.35 + 0.25 * math.sin(k * 1.7) ** 2
            p.line([(x, -0.32), (x, -0.32 + L)], thread, 2)
            for j in range(1, 6):
                y = -0.32 + L * j / 5.5
                p.dot(x, y, 0.022 + 0.006 * (j % 2), OL); p.dot(x, y, 0.016 + 0.006 * (j % 2), drop)
        p.line([(-0.6, -0.34), (0.6, -0.34)], thread, 3)
        p.dot(-0.32, -0.42, 0.16, glow)
        sp = path(lambda u: (-0.35 + 0.7 * u, -0.42 + 0.03 * math.sin(u * 7)), 14)
        p.part(tube(sp, [0.05 + 0.02 * math.sin(u * math.pi) for u in [i / 13.0 for i in range(14)]]), larva,
               lambda d, p: [p.line([(x, y - 0.07), (x, y + 0.07)], dim(larva, 0.12), 2, d) for x, y in sp[1:-1:2]], rim=0.03)
        p.part(ell(sp[0][0], sp[0][1], 0.06, 0.05), light, rim=0.03)
        p.dot(sp[-1][0] + 0.02, sp[-1][1], 0.03, C('7a6a5a'))
    else:
        for k in range(16):
            a = k * 2 * math.pi / 16
            for j in range(1, 4):
                r = 0.18 + 0.15 * j + 0.04 * math.sin(k * 2.1)
                p.dot(r * math.cos(a), r * math.sin(a), 0.024, OL); p.dot(r * math.cos(a), r * math.sin(a), 0.017, drop)
        p.dot(0, -0.3, 0.16, glow)
        sp = path(lambda u: (0.03 * math.sin(u * 7), -0.3 + 0.6 * u), 14)
        p.part(tube(sp, [0.05 + 0.02 * math.sin(u * math.pi) for u in [i / 13.0 for i in range(14)]]), larva, rim=0.03)
        p.part(ell(sp[0][0], sp[0][1], 0.06, 0.06), light, rim=0.03)
make('Fish_Pit_ChandelierJelly', chandelier_gnat, 0.75)

def sequin_sardine(p, side):
    # a sardine: little, slim and silver, blue-green along the back, a row of dark spots down each side like sequins,
    # a forked tail
    silver, back, spot, fin = C('dfe6ec'), C('3a7a8a'), C('2a3440'), C('c8d4dc', 230)
    B = Body(-0.6, 0.62, lambda t: 0.03 + 0.13 * blob(t, 0.55, 0.6), lambda t: 0.03 + 0.12 * blob(t, 0.55, 0.6), lambda t: 0.03 + 0.08 * blob(t, 0.55))
    caudal(p, side, B, 'fork', fin, 0.6)
    dorsal(p, side, B, 0.45, 0.6, 0.08, fin, 'tri')
    def deco(d, p):
        if side:
            p.line([B.M(True)(t / 20.0, -0.75) for t in range(21)], back, 40, d)
            for k in range(7): p.dot(*B.M(True)(0.3 + k * 0.08, -0.15), r=0.025, col=spot, d=d)
            p.line([B.M(True)(t / 20.0, 0.25) for t in range(21)], C('ffffff'), 4, d)
        else:
            p.line([(0, B.x(0.05)), (0, B.x(0.95))], back, 18, d)
            for k in range(7):
                for s in (-1, 1): p.dot(*B.M(False)(0.3 + k * 0.08, s * 0.75), r=0.02, col=spot, d=d)
    p.part(B.side_pts() if side else B.top_pts(), silver, deco, rim=0.035)
    if side: p.eye(0.48, -0.02, 0.035)
    else:
        for s in (-1, 1): p.eye(s * 0.06, 0.48, 0.03)
make('Fish_Pit_SequinFish', sequin_sardine, 0.5)

def tango_lionfish(p, side):
    # a lionfish: striped red and white, great fan fins of long striped rays spread like flounces, a crest of long
    # separate venomous spines along the back, feathery tabs over the eyes
    red, white, ray, memb = C('c8302a'), C('f4ece4'), C('a02020'), C('f0d0c8', 200)
    B = Body(-0.45, 0.5, lambda t: 0.04 + 0.2 * blob(t, 0.6, 0.6), lambda t: 0.04 + 0.18 * blob(t, 0.6, 0.6), lambda t: 0.04 + 0.14 * blob(t, 0.6, 0.6))
    caudal(p, side, B, 'round', memb, 0.6)
    def fan(cx, cy, a0, a1, r):
        pts = [(cx, cy)] + [(cx + r * math.cos(a0 + (a1 - a0) * i / 14.0) * (0.85 + 0.15 * (i % 2)), cy + r * math.sin(a0 + (a1 - a0) * i / 14.0) * (0.85 + 0.15 * (i % 2))) for i in range(15)]
        def d(dd, p):
            for i in range(0, 15, 2):
                a = a0 + (a1 - a0) * i / 14.0
                for j in range(4):
                    u0, u1 = 0.2 + j * 0.2, 0.3 + j * 0.2
                    p.line([(cx + r * u0 * math.cos(a), cy + r * u0 * math.sin(a)), (cx + r * u1 * math.cos(a), cy + r * u1 * math.sin(a))], ray, 4, dd)
        p.part(pts, memb, d, rim=0.03)
    if side:
        fan(0.25, 0.05, math.pi * 0.55, math.pi * 1.0, 0.65)
        for k in range(9):
            x0, y0 = B.M(True)(0.35 + k * 0.06, -1)
            tip = (x0 - 0.12, y0 - 0.3 - 0.1 * math.sin(k * 0.6))
            p.line([(x0, y0), tip], OL, 7); p.line([(x0, y0), tip], white, 4)
            p.line([((x0 + tip[0]) / 2, (y0 + tip[1]) / 2), ((x0 + tip[0]) / 2 + 0.01, (y0 + tip[1]) / 2 + 0.02)], red, 4)
    else:
        for s in (-1, 1): fan(s * 0.08, 0.25, (math.pi * 0.6 if s < 0 else -math.pi * 0.25), (math.pi * 1.25 if s < 0 else math.pi * 0.4), 0.62)
    def deco(d, p):
        for k in range(-6, 8):
            if side: p.line([(k * 0.07, -0.3), (k * 0.07 - 0.04, 0.3)], white if k % 2 else red, 10, d)
            else: p.line([(-0.2, k * 0.07), (0.2, k * 0.07 - 0.02)], white if k % 2 else red, 10, d)
    p.part(B.side_pts() if side else B.top_pts(), red, deco, rim=0.04)
    if side:
        p.line([(0.38, -0.14), (0.44, -0.26)], OL, 6); p.line([(0.38, -0.14), (0.44, -0.26)], memb, 3)
        p.eye(0.4, -0.08, 0.035, C('d0a020'))
    else:
        for s in (-1, 1): p.eye(s * 0.08, 0.38, 0.03, C('d0a020'))
make('Fish_Pit_TangoSquid', tango_lionfish, 0.6)

def masquerade_angelfish(p, side):
    # an emperor angelfish: round and flat, blue with gold stripes running along it, a black band across the eyes like
    # a mask edged with pale blue, a gold tail
    blue, gold, mask, edge, tailc = C('2a4ab0'), C('f0c840'), C('141820'), C('9ac8f0'), C('f0b830')
    B = Body(-0.45, 0.48, lambda t: 0.04 + 0.34 * blob(t, 0.5, 0.7), lambda t: 0.04 + 0.32 * blob(t, 0.5, 0.7), lambda t: 0.03 + 0.08 * blob(t, 0.55))
    caudal(p, side, B, 'round', tailc, 0.55)
    dorsal(p, side, B, 0.1, 0.65, 0.1, blue, 'low')
    dorsal(p, side, B, 0.1, 0.6, 0.09, blue, 'low', where='bot')
    def deco(d, p):
        if side:
            for k in range(-5, 6): p.line(path(lambda u, k=k: (-0.45 + 0.75 * u, k * 0.06 - 0.03 * u), 6), gold, 5, d)
            p.line([(0.27, -0.4), (0.3, 0.4)], edge, 110, d)
            p.line([(0.27, -0.4), (0.3, 0.4)], mask, 80, d)
        else:
            p.line([(-0.12, 0.3), (0.12, 0.3)], mask, 40, d)
    p.part(B.side_pts() if side else B.top_pts(), blue, deco, rim=0.04)
    if side: p.eye(0.29, -0.06, 0.035)
    else:
        for s in (-1, 1): p.eye(s * 0.06, 0.3, 0.028)
make('Fish_Pit_MaskCuttle', masquerade_angelfish, 0.65)

def cutting_in_frigatebird(p, side):
    # a frigatebird gliding: glossy black, long narrow angled wings, a long deeply forked tail like the tails of a
    # tailcoat, a long hooked bill, a white breast like a shirtfront, a scarlet throat pouch; tiny stub feet
    black, sheen, white, red, bill = C('16181c'), C('2e3a48'), C('f0f0ec'), C('e02a2a'), C('8a8a90')
    if side:
        p.part([(-0.3, -0.02), (-0.95, -0.14), (-0.62, 0.0), (-0.95, 0.14), (-0.3, 0.06)], black, rim=0.04)
        p.part([(-0.05, -0.04), (-0.35, -0.42), (-0.7, -0.6), (-0.38, -0.34), (-0.2, -0.06)], black, lambda d, p: p.line([(-0.1, -0.06), (-0.6, -0.54)], sheen, 4, d), rim=0.04)
        stubs(p, [(-0.06, 0.13)], [], C('3a3a40'), (0.03, 0.04))
        merged(p, [lambda e: ell(-0.05, 0.02, 0.36 - e, 0.12 - e, 0.0, 80), lambda e: ell(0.34, -0.03, 0.1 - e, 0.08 - e)], black,
               lambda d, p: p.line([(-0.08, 0.1), (0.3, 0.08)], white, 50, d))
        p.part(ell(0.3, 0.07, 0.08, 0.07), red, rim=0.03)
        p.part([(0.4, -0.06), (0.72, -0.02), (0.74, 0.03), (0.7, 0.0), (0.4, 0.0)], bill, rim=0.03)
        p.eye(0.36, -0.05, 0.016, C('4a4a50'))
    else:
        p.part([(-0.04, -0.3), (-0.16, -0.95), (0.0, -0.62), (0.16, -0.95), (0.04, -0.3)], black, rim=0.04)
        for s in (-1, 1):
            p.part([(s * 0.08, 0.05), (s * 0.5, -0.05), (s * 0.95, -0.3), (s * 0.52, -0.16), (s * 0.08, -0.12)], black, lambda d, p, s=s: p.line([(s * 0.1, -0.02), (s * 0.85, -0.26)], sheen, 4, d), rim=0.04)
        merged(p, [lambda e: ell(0, -0.05, 0.1 - e, 0.34 - e, 0.0, 80), lambda e: ell(0, 0.33, 0.07 - e, 0.09 - e)], black)
        p.part(ell(0, 0.18, 0.06, 0.08), red, rim=0.03)
        p.part([(-0.025, 0.4), (0, 0.72), (0.025, 0.4)], bill, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.045, 0.35, 0.014, C('4a4a50'))
make('Fish_Pit_CutInShark', cutting_in_frigatebird, 0.6)

def wallflower_tapir(p, side):
    # a tapir: a heavy rounded barrel of a body, pale lilac-grey, a short drooping trunk of a nose, small round
    # white-rimmed ears, small eyes looking at the floor; stub legs
    skin, dark, rimc, snout = C('a89cb4'), C('8a7e98'), C('f0ecf4'), C('8a7e98')
    if side:
        stubs(p, [(-0.46, 0.27), (0.2, 0.26)], [(-0.38, 0.24), (0.28, 0.23)], skin, (0.08, 0.1))
        merged(p, [lambda e: ell(-0.12, 0.04, 0.56 - e, 0.27 - e, 0.0, 96),
                   lambda e: ell(0.42, -0.02, 0.2 - e, 0.17 - e, -0.2),
                   lambda e: tube([(0.56, 0.0), (0.72, 0.05), (0.8, 0.14)], [0.08 - e, 0.06 - e, 0.045 - e])], skin,
               lambda d, p: p.line([(-0.6, 0.2), (0.2, 0.22)], lit(skin, 0.2), 12, d))
        p.part(ell(0.34, -0.18, 0.06, 0.07, -0.3), skin, lambda d, p: p.line(ell(0.34, -0.18, 0.06, 0.07, -0.3, 20, -0.5, 2.5), rimc, 4, d), rim=0.03)
        p.eye(0.5, -0.06, 0.018, OL, False)
        p.line([(0.46, -0.04), (0.54, -0.02)], dark, 3)
    else:
        stubs(p, [(-0.3, -0.46), (0.3, -0.46), (-0.28, 0.16), (0.28, 0.16)], [], skin, (0.09, 0.08))
        merged(p, [lambda e: ell(0, -0.12, 0.3 - e, 0.54 - e, 0.0, 96),
                   lambda e: ell(0, 0.42, 0.16 - e, 0.18 - e),
                   lambda e: tube([(0, 0.56), (0, 0.76)], [0.08 - e, 0.05 - e])], skin)
        for s in (-1, 1):
            p.part(ell(s * 0.15, 0.32, 0.06, 0.06), skin, lambda d, p, s=s: p.line(ell(s * 0.15, 0.32, 0.06, 0.06, 0, 20, 0, 2 * math.pi), rimc, 4, d), rim=0.03)
            p.eye(s * 0.08, 0.46, 0.016, OL, False)
make('Fish_Pit_WallflowerWhale', wallflower_tapir, 0.55)

# ------------------------------------------------------------------ redesign 16 (9 Dec): the drowned school
def chalk_foram(p, side):
    # a giant foraminiferan: a coiled shell of white chalk in chambers, pocked with tiny pores, a haze of fine sticky
    # threads streaming out all round it
    chalk, line, pore, thread = C('f2f0ea'), C('c8c4b8'), C('b0aca0'), C('f4f0e0', 140)
    for k in range(28):
        a = k * 2 * math.pi / 28 + 0.1 * math.sin(k)
        r1 = 0.62 + 0.25 * abs(math.sin(k * 1.3))
        pts = path(lambda u: ((0.4 + (r1 - 0.4) * u) * math.cos(a + 0.15 * u), (0.4 + (r1 - 0.4) * u) * math.sin(a + 0.15 * u) * (0.6 if side else 1.0)), 6)
        p.line(pts, thread, 2)
        p.dot(pts[-1][0], pts[-1][1], 0.012, thread)
    sy = 0.6 if side else 1.0
    def deco(d, p):
        for k in range(9):
            a0 = k * 0.75
            r = 0.08 + 0.042 * k
            p.line([(r * math.cos(a0), r * math.sin(a0) * sy), ((r + 0.12) * math.cos(a0), (r + 0.12) * math.sin(a0) * sy)], line, 12, d)
        p.line(path(lambda u: ((0.06 + 0.36 * u) * math.cos(u * 6.5), (0.06 + 0.36 * u) * math.sin(u * 6.5) * sy), 60), line, 14, d)
        rnd = __import__('random').Random(1601)
        for i in range(40):
            a, r = rnd.uniform(0, 6.3), rnd.uniform(0.05, 0.4)
            p.dot(r * math.cos(a), r * math.sin(a) * sy, 0.014, pore, d)
    p.part(ell(0, 0, 0.44, 0.44 * sy, 0, 96, bump=lambda a: 1 + 0.03 * math.sin(a * 9)), chalk, deco, rim=0.04)
make('Fish_Pit_ChalkCrab', chalk_foram, 0.7)

def pencil_fish(p, side):
    # a pencilfish: long and thin as a pencil, lead-grey along the back and yellow below like a pencil's painted side,
    # a dark line nose to tail, a sharp snout, and a pink tail like the rubber on the end
    lead, yellow, stripe, pink = C('5a5e66'), C('f0c830'), C('2a2c30'), C('f0a0a8')
    B = Body(-0.68, 0.72, lambda t: 0.03 + 0.06 * blob(t, 0.5, 0.4), lambda t: 0.03 + 0.06 * blob(t, 0.5, 0.4), lambda t: 0.03 + 0.05 * blob(t, 0.5))
    caudal(p, side, B, 'round', pink, 0.45)
    dorsal(p, side, B, 0.5, 0.62, 0.06, yellow, 'tri')
    def deco(d, p):
        if side:
            p.line([B.M(True)(t / 20.0, 0.6) for t in range(21)], yellow, 18, d)
            p.line([B.M(True)(t / 20.0, 0.0) for t in range(21)], stripe, 6, d)
        else:
            p.line([(0, B.x(0.0)), (0, B.x(1.0))], stripe, 8, d)
    p.part(B.side_pts() if side else B.top_pts(), lead, deco, rim=0.03)
    if side: p.eye(0.6, -0.01, 0.022)
    else:
        for s in (-1, 1): p.eye(s * 0.04, 0.6, 0.02)
make('Fish_Pit_PencilFish', pencil_fish, 0.5)

def hopscotch_frog(p, side):
    # a frog: a squat pear of a body widest at the back, no neck, a wide flat head with bulging eyes on top, big folded
    # hind legs as stubs, pale grey-green with darker blotches, and chalked down its back a little hopscotch ladder of
    # squares half rubbed out
    skin, belly, blot, grid, eye = C('9ab090'), C('e0e4d0'), C('7a9470'), C('f4f4ec', 200), C('e0c040')
    if side:
        stubs(p, [(-0.36, 0.14), (0.22, 0.2)], [(-0.28, 0.12), (0.3, 0.18)], skin, (0.17, 0.08), [0.3, 0.6, 0.3, 0.6])
        merged(p, [lambda e: ell(-0.1, 0.0, 0.4 - e, 0.2 - e, -0.25, 80), lambda e: ell(0.28, 0.02, 0.2 - e, 0.13 - e, 0.1)], skin,
               lambda d, p: [p.line([(-0.45, 0.16), (0.45, 0.14)], belly, 40, d)] + [p.dot(x, y, 0.04, blot, d) for x, y in ((-0.3, 0.0), (0.0, -0.08), (-0.15, 0.06))]
                            + [p.line([(-0.3 + k * 0.16, -0.2 + k * 0.04), (-0.3 + k * 0.16, -0.1 + k * 0.04)], grid, 12, d) for k in range(4)]
                            + [p.line([(-0.3, -0.2), (0.18, -0.08)], grid, 12, d), p.line([(-0.3, -0.1), (0.18, 0.02)], grid, 12, d)])
        p.part(ell(0.3, -0.1, 0.07, 0.065), skin, rim=0.03)
        p.eye(0.31, -0.11, 0.04, eye)
        p.line([(0.32, 0.07), (0.47, 0.03)], OL, 3)
    else:
        stubs(p, [(-0.3, -0.36), (0.3, -0.36), (-0.24, 0.18), (0.24, 0.18)], [], skin, (0.17, 0.08), [-0.7, 0.7, 0.5, -0.5])
        merged(p, [lambda e: ell(0, -0.08, 0.32 - e, 0.36 - e, 0.0, 80), lambda e: ell(0, 0.24, 0.27 - e, 0.2 - e)], skin,
               lambda d, p: [p.dot(x, y, 0.045, blot, d) for x, y in ((-0.2, -0.2), (0.18, -0.05), (-0.15, 0.12), (0.2, -0.3))]
                            + [p.line([(x, -0.36), (x, 0.08)], grid, 12, d) for x in (-0.07, 0.07)]
                            + [p.line([(-0.07, y), (0.07, y)], grid, 12, d) for y in (-0.36, -0.22, -0.08, 0.08)])
        for s2 in (-1, 1):
            p.part(ell(s2 * 0.15, 0.3, 0.07, 0.07), skin, rim=0.03)
            p.eye(s2 * 0.15, 0.31, 0.045, eye)
        p.line([(-0.18, 0.4), (0, 0.43), (0.18, 0.4)], OL, 3)
make('Fish_Pit_HopscotchSnail', hopscotch_frog, 0.6)

def truant_clownfish(p, side):
    # a clownfish: bright orange, three white bars edged with black (behind the eye, mid-body, at the tail), rounded
    # fins edged black
    orange, white, black, fin = C('f07a20'), C('fafaf6'), C('1a1a1a'), C('f08a30')
    B = Body(-0.5, 0.52, lambda t: 0.04 + 0.24 * blob(t, 0.55, 0.6), lambda t: 0.04 + 0.22 * blob(t, 0.55, 0.6), lambda t: 0.03 + 0.12 * blob(t, 0.55))
    caudal(p, side, B, 'round', fin, 0.55)
    dorsal(p, side, B, 0.2, 0.75, 0.12, fin, 'low')
    dorsal(p, side, B, 0.2, 0.5, 0.1, fin, 'low', where='bot')
    side_fin(p, side, B, 0.68, 0.13, fin)
    def deco(d, p):
        for t, w in ((0.08, 40), (0.45, 60), (0.78, 60)):
            a, b = B.M(side)(t, -1.3), B.M(side)(t, 1.3)
            if side:
                p.line([a, b], black, w + 24, d); p.line([a, b], white, w, d)
            else:
                p.line([(-0.2, a[1]), (0.2, a[1])], black, w + 24, d); p.line([(-0.2, a[1]), (0.2, a[1])], white, w, d)
    p.part(B.side_pts() if side else B.top_pts(), orange, deco, rim=0.04)
    if side: p.eye(0.36, -0.05, 0.04)
    else:
        for s in (-1, 1): p.eye(s * 0.07, 0.36, 0.035)
make('Fish_Pit_TruantSquid', truant_clownfish, 0.55)

def prefect_caddisfly(p, side):
    # a caddisfly larva in its case: a long tapering tube built of navy and gold pebbles and chips of slate, very neat,
    # the larva's dark hard head and stub legs out of the front, a pale soft hook at the back
    navy, gold, slate, head, soft = C('22305a'), C('d8b040'), C('4a5060'), C('3a2a1a'), C('e8dcc0')
    if side: sp = path(lambda u: (-0.65 + 1.15 * u, 0.0), 20)
    else: sp = path(lambda u: (0.0, -0.65 + 1.15 * u), 20)
    rr = [0.12 + 0.06 * (i / 19.0) for i in range(20)]
    hx, hy = sp[-1]
    if side:
        stubs(p, [(hx + 0.04 + k * 0.05, hy + 0.12) for k in range(3)], [], head, (0.025, 0.07), 0.4)
        p.part(ell(hx + 0.12, hy - 0.02, 0.11, 0.09), head, lambda d, p: p.line([(hx + 0.06, hy - 0.08), (hx + 0.18, hy - 0.06)], C('6a5030'), 4, d), rim=0.03)
        p.part(ell(sp[0][0] - 0.04, sp[0][1], 0.06, 0.05), soft, rim=0.03)
    else:
        stubs(p, [(s * 0.14, hy + 0.04 + k * 0.05) for k in range(3) for s in (-1, 1)], [], head, (0.07, 0.025))
        p.part(ell(hx, hy + 0.12, 0.09, 0.11), head, rim=0.03)
        p.part(ell(sp[0][0], sp[0][1] - 0.04, 0.05, 0.06), soft, rim=0.03)
    rnd = __import__('random').Random(1605)
    stones = [(rnd.uniform(0.02, 0.98), rnd.uniform(-0.85, 0.85), rnd.choice([navy, navy, gold, slate])) for i in range(60)]
    def deco(d, p):
        for u, v, c in stones:
            i = int(u * 19)
            x, y = sp[i]
            px, py = (x, y + v * rr[i]) if side else (x + v * rr[i], y)
            p.dot(px, py, 0.05, OL, d); p.dot(px, py, 0.042, c, d)
    p.part(tube(sp, rr), navy, deco, rim=0.04)
make('Fish_Pit_PrefectCuttle', prefect_caddisfly, 0.65)

def headmaster_marabou(p, side):
    # a marabou stork: a heavy body, back and wings black-grey like a gown, front white like a collar, a bald pink
    # head on a hunched neck, a huge long pale bill, a bare pink throat sac hanging; stub legs
    gown, white, skin, sac, bill = C('3a3e44'), C('eceae4'), C('e8b0a0'), C('e89090'), C('d8ccb0')
    if side:
        stubs(p, [(-0.1, 0.3)], [(-0.02, 0.28)], C('9a9488'), (0.05, 0.1))
        merged(p, [lambda e: ell(-0.15, 0.02, 0.44 - e, 0.26 - e, 0.1, 80), lambda e: ell(0.28, -0.12, 0.12 - e, 0.12 - e)], white,
               lambda d, p: p.line(path(lambda u: (-0.6 + 0.8 * u, -0.06 - 0.1 * math.sin(u * math.pi)), 12), gown, 120, d))
        p.part([(-0.5, -0.1), (-0.85, 0.08), (-0.55, 0.1)], gown, rim=0.04)
        p.part(ell(0.26, 0.12, 0.07, 0.12), sac, rim=0.03)
        p.part(ell(0.34, -0.22, 0.1, 0.09), skin, rim=0.03)
        p.part([(0.38, -0.28), (0.86, -0.08), (0.84, -0.04), (0.38, -0.16)], bill, lambda d, p: p.line([(0.4, -0.22), (0.84, -0.06)], dim(bill, 0.25), 3, d), rim=0.03)
        p.eye(0.36, -0.25, 0.016, C('2a2a2a'))
    else:
        stubs(p, [(-0.08, -0.05), (0.08, -0.05)], [], C('9a9488'), (0.05, 0.06))
        for s in (-1, 1): p.part([(s * 0.05, 0.25), (s * 0.34, 0.05), (s * 0.3, -0.5), (s * 0.12, -0.75), (s * 0.05, -0.4)], gown, rim=0.04)
        merged(p, [lambda e: ell(0, -0.1, 0.24 - e, 0.42 - e, 0.0, 80), lambda e: ell(0, 0.35, 0.1 - e, 0.1 - e)], gown, lambda d, p: p.line([(-0.12, 0.27), (0.12, 0.27)], white, 50, d))
        p.part(ell(0, 0.4, 0.09, 0.08), skin, rim=0.03)
        p.part([(-0.05, 0.44), (0, 0.92), (0.05, 0.44)], bill, rim=0.03)
        for s in (-1, 1): p.eye(s * 0.06, 0.4, 0.016, C('2a2a2a'))
make('Fish_Pit_HeadmasterShark', headmaster_marabou, 0.6)

def lollipop_elephant(p, side):
    # an elephant: a vast white body spotted all over bright yellow like a crossing patrol's coat, great flap ears,
    # tusks, and the trunk raised up and curled like a lollipop sign; stub legs
    white, spot, ear, tusk = C('f2f0ea'), C('f0d020'), C('e4e0d6'), C('fff8e8')
    rnd = __import__('random').Random(1607)
    if side:
        stubs(p, [(-0.48, 0.3), (0.16, 0.3)], [(-0.4, 0.27), (0.24, 0.27)], white, (0.1, 0.12))
        tr = path(lambda u: (0.58 + 0.12 * math.sin(u * 2.2), 0.0 - 0.6 * u), 14)
        sp = [(rnd.uniform(-0.6, 0.4), rnd.uniform(-0.2, 0.2)) for i in range(22)]
        merged(p, [lambda e: ell(-0.14, 0.04, 0.54 - e, 0.3 - e, 0.0, 96), lambda e: ell(0.42, -0.08, 0.2 - e, 0.2 - e),
                   lambda e: tube(tr, taper(14, 0.08 - e, 0.04 - e))], white,
               lambda d, p: [p.dot(x, y, 0.045, spot, d) for x, y in sp])
        p.part(ell(tr[-1][0] - 0.03, tr[-1][1], 0.06, 0.06), white, rim=0.03)
        p.part(ell(0.32, -0.04, 0.15, 0.2, 0.2), ear, lambda d, p: [p.dot(0.3 + rnd.uniform(-0.08, 0.08), -0.04 + rnd.uniform(-0.12, 0.12), 0.03, spot, d) for i in range(4)], rim=0.04)
        p.part(tube([(0.52, 0.06), (0.66, 0.16), (0.76, 0.12)], [0.03, 0.025, 0.012]), tusk, rim=0.03)
        p.eye(0.5, -0.12, 0.02, OL, False)
    else:
        stubs(p, [(-0.32, -0.46), (0.32, -0.46), (-0.3, 0.16), (0.3, 0.16)], [], white, (0.11, 0.1))
        for s in (-1, 1): p.part(ell(s * 0.3, 0.38, 0.2, 0.15, s * 0.3), ear, rim=0.04)
        sp = [(rnd.uniform(-0.25, 0.25), rnd.uniform(-0.6, 0.3)) for i in range(22)]
        merged(p, [lambda e: ell(0, -0.14, 0.32 - e, 0.56 - e, 0.0, 96), lambda e: ell(0, 0.42, 0.2 - e, 0.18 - e),
                   lambda e: tube([(0, 0.55), (0.04, 0.75), (0, 0.9)], [0.07 - e, 0.05 - e, 0.04 - e])], white,
               lambda d, p: [p.dot(x, y, 0.045, spot, d) for x, y in sp])
        for s in (-1, 1):
            p.part(tube([(s * 0.1, 0.52), (s * 0.14, 0.7)], [0.03, 0.015]), tusk, rim=0.03)
            p.eye(s * 0.13, 0.46, 0.018, OL, False)
make('Fish_Pit_LollipopWhale', lollipop_elephant, 0.55)

# ------------------------------------------------------------------ redesign 17 (9 Dec): the drowned greenhouse
def potting_gopher(p, side):
    # a pocket gopher: a squat tube of a body, fur the colour of a terracotta pot dusted with old soil, no neck, fat
    # cheek pouches bulging either side of the face, long orange front teeth, tiny eyes, a short bare tail; big
    # digging claws on the front stubs
    fur, dust, pouch, tooth, tail = C('b86a42'), C('8a6a50'), C('c88058'), C('f0a030'), C('d8a088')
    rnd = __import__('random').Random(1701)
    if side:
        stubs(p, [(-0.34, 0.2), (0.26, 0.2)], [(-0.26, 0.18), (0.34, 0.18)], dim(fur, 0.1), (0.08, 0.07))
        for k in range(3): p.line([(0.24 + k * 0.035, 0.24), (0.27 + k * 0.035, 0.3)], C('e8d8c0'), 4)
        p.part(tube([(-0.5, 0.06), (-0.66, 0.1), (-0.74, 0.14)], [0.04, 0.03, 0.02]), tail, rim=0.03)
        dots = [(rnd.uniform(-0.45, 0.3), rnd.uniform(-0.18, 0.1)) for i in range(26)]
        merged(p, [lambda e: ell(-0.08, 0.02, 0.46 - e, 0.21 - e, 0.0, 96), lambda e: ell(0.36, 0.0, 0.2 - e, 0.17 - e)], fur,
               lambda d, p: [p.dot(x, y, 0.018, dust, d) for x, y in dots] + [p.line([(-0.45, 0.16), (0.3, 0.16)], lit(fur, 0.15), 24, d)])
        p.part(ell(0.34, 0.08, 0.12, 0.1), pouch, lambda d, p: p.line(ell(0.34, 0.08, 0.08, 0.06, 0, 16, 3.6, 5.6), dim(pouch, 0.2), 4, d), rim=0.03)
        p.part([(0.5, 0.06), (0.53, 0.2), (0.57, 0.2), (0.56, 0.06)], tooth, rim=0.02)
        p.part(ell(0.28, -0.14, 0.04, 0.035), fur, rim=0.03)
        p.eye(0.42, -0.06, 0.016, OL, False)
        p.dot(0.56, -0.01, 0.022, C('5a3a30'))
    else:
        stubs(p, [(-0.24, -0.3), (0.24, -0.3), (-0.26, 0.24), (0.26, 0.24)], [], dim(fur, 0.1), (0.08, 0.08))
        p.part(tube([(0, -0.5), (0, -0.7), (0.03, -0.8)], [0.04, 0.03, 0.02]), tail, rim=0.03)
        dots = [(rnd.uniform(-0.18, 0.18), rnd.uniform(-0.45, 0.2)) for i in range(26)]
        for s in (-1, 1): p.part(ell(s * 0.17, 0.33, 0.1, 0.11), pouch, rim=0.03)
        merged(p, [lambda e: ell(0, -0.08, 0.24 - e, 0.44 - e, 0.0, 96), lambda e: ell(0, 0.38, 0.16 - e, 0.18 - e)], fur,
               lambda d, p: [p.dot(x, y, 0.018, dust, d) for x, y in dots])
        for s in (-1, 1): p.part(ell(s * 0.17, 0.33, 0.1, 0.11), pouch, rim=0.03)
        p.part([(-0.04, 0.54), (-0.035, 0.62), (0.035, 0.62), (0.04, 0.54)], tooth, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.08, 0.42, 0.015, OL, False)
make('Fish_Pit_PottingCrab', potting_gopher, 0.6)

def greenfly_water_flea(p, side):
    # a water flea (Daphnia): a see-through leaf-green bean of a shell with the gut and a clutch of eggs showing
    # inside, one big black eye in a round head, great branched antennae it rows with, a thin spine out behind
    shell, gut, egg, ant, eye = C('a8d870', 190), C('5a8a30'), C('d8e8a0'), C('7aa850'), C('101010')
    if side:
        p.part(tube([(-0.36, 0.08), (-0.6, 0.22), (-0.78, 0.3)], [0.03, 0.02, 0.006]), shell, rim=0.03)
        for sgn in (-1, 1):
            base = (0.3, -0.12)
            tip = (0.12, -0.12 + sgn * 0.5) if sgn > 0 else (0.0, -0.6)
            p.part(tube([base, ((base[0] + tip[0]) / 2 + 0.05, (base[1] + tip[1]) / 2), tip], [0.035, 0.03, 0.02]), ant, rim=0.03)
            for k in range(5): p.line([tip, (tip[0] - 0.22 + k * 0.03, tip[1] + sgn * (0.05 + k * 0.035))], ant, 5)
        def deco(d, p):
            p.line(path(lambda u: (0.28 - 0.62 * u, -0.04 + 0.12 * math.sin(u * 3.0)), 16), gut, 30, d)
            for x, y in ((-0.12, -0.12), (-0.02, -0.15), (-0.22, -0.08), (0.06, -0.13)): p.dot(x, y, 0.045, egg, d)
        p.part(ell(-0.04, 0.02, 0.38, 0.27, -0.2, 80), shell, deco, rim=0.04)
        p.part(ell(0.34, -0.06, 0.13, 0.12), shell, rim=0.04)
        p.dot(0.38, -0.08, 0.055, eye)
        p.dot(0.36, -0.1, 0.015, C('ffffff', 200))
    else:
        p.part(tube([(0, -0.36), (0, -0.62), (0.02, -0.8)], [0.03, 0.02, 0.006]), shell, rim=0.03)
        for s in (-1, 1):
            tip = (s * 0.6, 0.2)
            p.part(tube([(s * 0.06, 0.32), (s * 0.3, 0.3), tip], [0.035, 0.03, 0.02]), ant, rim=0.03)
            for k in range(5): p.line([tip, (tip[0] + s * (0.05 + k * 0.03), tip[1] - 0.22 + k * 0.08)], ant, 5)
        def deco(d, p):
            p.line([(0, 0.25), (0, -0.3)], gut, 30, d)
            for x, y in ((-0.1, -0.05), (0.1, -0.05), (-0.08, -0.16), (0.08, -0.16)): p.dot(x, y, 0.045, egg, d)
        p.part(ell(0, -0.04, 0.24, 0.36, 0, 80), shell, deco, rim=0.04)
        p.part(ell(0, 0.34, 0.12, 0.12), shell, rim=0.04)
        p.dot(0, 0.38, 0.055, eye)
make('Fish_Pit_GreenflyJelly', greenfly_water_flea, 0.6)

def lucky_ladybird(p, side):
    # a ladybird: a high glossy dome of red wing cases, seven round black spots, a black head and shield with two white
    # cheek patches, short clubbed feelers; six stubs underneath
    red, black, white = C('d8201c'), C('141414'), C('f4f4f0')
    if side:
        stubs(p, [(-0.24, 0.14), (0.0, 0.16), (0.22, 0.14)], [(-0.16, 0.12), (0.08, 0.13), (0.3, 0.12)], black, (0.035, 0.07), [0.3, 0.1, -0.3, 0.3, 0.1, -0.3])
        p.part(ell(0.36, 0.0, 0.14, 0.1), black, lambda d, p: p.dot(0.4, -0.02, 0.035, white, d), rim=0.03)
        p.part(ell(0.26, -0.02, 0.12, 0.12), black, lambda d, p: p.dot(0.28, -0.06, 0.05, white, d), rim=0.03)
        for k in (0, 1): p.line([(0.46, -0.02), (0.58, -0.12 + k * 0.03)], black, 4)
        dome = [(-0.42, 0.1)] + ell(-0.04, 0.1, 0.4, 0.36, 0, 60, math.pi, 2 * math.pi) + [(0.36, 0.1)]
        p.part(dome, red, lambda d, p: [p.dot(x, y, r, black, d) for x, y, r in ((-0.2, -0.04, 0.08), (0.1, -0.08, 0.08), (-0.05, -0.2, 0.07), (0.18, 0.02, 0.06))] + [p.line(ell(0.0, -0.08, 0.22, 0.12, -0.4, 16, 3.6, 4.6), C('ffb0a0', 220), 10, d)], rim=0.04)
        p.line([(-0.42, 0.1), (0.36, 0.1)], dim(red, 0.4), 6)
    else:
        stubs(p, [(s * 0.32, y) for y in (-0.15, 0.03, 0.2) for s in (-1, 1)], [], black, (0.08, 0.035), [0.4, -0.4, 0.0, 0.0, -0.4, 0.4])
        for s in (-1, 1): p.line([(s * 0.06, 0.46), (s * 0.16, 0.6)], black, 4)
        p.part(ell(0, 0.4, 0.13, 0.08), black, lambda d, p: [p.dot(s * 0.08, 0.42, 0.035, white, d) for s in (-1, 1)], rim=0.03)
        p.part(ell(0, 0.3, 0.22, 0.09), black, lambda d, p: [p.dot(s * 0.12, 0.3, 0.05, white, d) for s in (-1, 1)], rim=0.03)
        p.part(ell(0, -0.06, 0.36, 0.36, 0, 80), red, lambda d, p: [p.line([(0, 0.28), (0, -0.42)], black, 8, d)] + [p.dot(x, y, r, black, d) for x, y, r in ((0, 0.22, 0.07), (-0.17, 0.08, 0.08), (0.17, 0.08, 0.08), (-0.2, -0.18, 0.07), (0.2, -0.18, 0.07), (-0.08, -0.3, 0.05), (0.08, -0.3, 0.05))] + [p.line(ell(-0.1, 0.06, 0.16, 0.1, 0.5, 14, 3.4, 4.4), C('ffb0a0', 220), 10, d)], rim=0.04)
make('Fish_Pit_LadybirdSnail', lucky_ladybird, 0.6)

def hawkmoth_bat(p, side):
    # a nectar bat at a lamp: a small furry body dusty moth-brown, wings of thin brown skin stretched on long fingers,
    # a long narrow snout with a long tongue out for nectar, great round dark eyes, small round ears; it hovers
    fur, wing, bone, tongue, eye = C('8a7058'), C('6a5444', 220), C('4a3a30'), C('e890a0'), C('1a1410')
    if side:
        p.part([(-0.05, -0.05), (-0.25, -0.5), (-0.55, -0.72), (-0.62, -0.5), (-0.7, -0.3), (-0.45, -0.2), (-0.3, -0.02)], wing,
               lambda d, p: [p.line([(-0.08, -0.06), q], bone, 6, d) for q in ((-0.55, -0.72), (-0.62, -0.5), (-0.7, -0.3))], rim=0.03)
        merged(p, [lambda e: ell(-0.1, 0.02, 0.26 - e, 0.13 - e, 0.15, 64), lambda e: ell(0.18, -0.02, 0.12 - e, 0.11 - e),
                   lambda e: tube([(0.26, -0.01), (0.46, 0.03)], [0.06 - e, 0.035 - e])], fur,
               lambda d, p: p.line([(-0.3, 0.08), (0.1, 0.08)], lit(fur, 0.2), 20, d))
        p.part(tube([(0.46, 0.04), (0.6, 0.06), (0.7, 0.1)], [0.012, 0.01, 0.008]), tongue, rim=0.02)
        p.part(ell(0.12, -0.14, 0.05, 0.07, -0.3), fur, rim=0.03)
        p.eye(0.26, -0.05, 0.04, eye)
        stubs(p, [(-0.3, 0.12)], [], bone, (0.03, 0.04))
    else:
        for s in (-1, 1):
            p.part([(s * 0.08, 0.1), (s * 0.4, 0.28), (s * 0.8, 0.22), (s * 0.68, 0.0), (s * 0.72, -0.22), (s * 0.4, -0.12), (s * 0.08, -0.2)], wing,
                   lambda d, p, s=s: [p.line([(s * 0.1, 0.08), q], bone, 6, d) for q in ((s * 0.8, 0.22), (s * 0.68, 0.0), (s * 0.72, -0.22))], rim=0.03)
        merged(p, [lambda e: ell(0, -0.04, 0.12 - e, 0.24 - e, 0, 64), lambda e: ell(0, 0.24, 0.1 - e, 0.1 - e),
                   lambda e: tube([(0, 0.3), (0, 0.48)], [0.05 - e, 0.03 - e])], fur)
        p.part(tube([(0, 0.48), (0.01, 0.62), (0.03, 0.7)], [0.012, 0.01, 0.008]), tongue, rim=0.02)
        for s in (-1, 1):
            p.part(ell(s * 0.09, 0.3, 0.05, 0.06), fur, rim=0.03)
            p.eye(s * 0.06, 0.32, 0.035, eye)
make('Fish_Pit_HawkmothSquid', hawkmoth_bat, 0.6)

def nightshade_loris(p, side):
    # a slow loris: a small round woolly body purple-black as a nightshade berry, a pale violet stripe down the back,
    # a round face with huge round eyes in dark rings and a pale stripe between them, small round ears, gripping
    # stubby hands
    fur, stripe, face, ring, eye = C('3a2a48'), C('b098d0'), C('c8b8d8'), C('1a1220'), C('f0b030')
    if side:
        stubs(p, [(-0.24, 0.2), (0.16, 0.22)], [(-0.16, 0.18), (0.24, 0.2)], fur, (0.07, 0.08), [0.3, -0.3, 0.3, -0.3])
        merged(p, [lambda e: ell(-0.08, 0.02, 0.36 - e, 0.22 - e, 0.05, 80), lambda e: ell(0.32, -0.06, 0.18 - e, 0.17 - e)], fur,
               lambda d, p: p.line(path(lambda u: (-0.42 + 0.72 * u, -0.11 - 0.03 * math.sin(u * math.pi)), 12), stripe, 40, d))
        p.part(ell(0.22, -0.2, 0.05, 0.045), fur, rim=0.03)
        p.part(ell(0.44, -0.04, 0.08, 0.1), face, rim=0.02)
        p.dot(0.42, -0.07, 0.07, ring)
        p.eye(0.43, -0.07, 0.045, eye)
        p.dot(0.53, 0.01, 0.018, ring)
    else:
        stubs(p, [(-0.24, -0.22), (0.24, -0.22), (-0.24, 0.14), (0.24, 0.14)], [], fur, (0.08, 0.07), [-0.4, 0.4, 0.4, -0.4])
        merged(p, [lambda e: ell(0, -0.08, 0.22 - e, 0.34 - e, 0, 80), lambda e: ell(0, 0.32, 0.18 - e, 0.17 - e)], fur,
               lambda d, p: p.line([(0, 0.25), (0, -0.4)], stripe, 26, d))
        for s in (-1, 1): p.part(ell(s * 0.16, 0.36, 0.05, 0.045), fur, rim=0.03)
        p.part(ell(0, 0.4, 0.13, 0.1), face, rim=0.02)
        for s in (-1, 1):
            p.dot(s * 0.07, 0.42, 0.065, ring)
            p.eye(s * 0.07, 0.42, 0.042, eye)
        p.line([(0, 0.36), (0, 0.48)], C('f4f0f8'), 10)
make('Fish_Pit_NightshadeCuttle', nightshade_loris, 0.6)

def thorn_shrike(p, side):
    # a great grey shrike, the butcher bird: ash-grey back, white front, a black mask through the eye, black wings
    # with a white bar, a long black tail edged white, a short hooked black bill; a thorned rose stem in its feet,
    # for hanging what it prunes
    grey, white, black, stem, thorn = C('9aa0a8'), C('f0f0ec'), C('16161a'), C('3a6a30'), C('d8d0a0')
    if side:
        p.part(tube([(-0.6, 0.3), (0.3, 0.3)], [0.03, 0.03]), stem, rim=0.03)
        for x in (-0.45, -0.2, 0.1): p.part([(x - 0.03, 0.28), (x + 0.02, 0.18), (x + 0.03, 0.28)], thorn, rim=0.02)
        stubs(p, [(-0.02, 0.24)], [(0.06, 0.23)], C('2a2a2e'), (0.04, 0.06))
        p.part([(-0.38, -0.06), (-0.9, 0.06), (-0.88, 0.14), (-0.36, 0.06)], black, lambda d, p: p.line([(-0.86, 0.12), (-0.4, 0.04)], white, 8, d), rim=0.04)
        merged(p, [lambda e: ell(-0.06, 0.0, 0.36 - e, 0.2 - e, -0.1, 80), lambda e: ell(0.32, -0.12, 0.14 - e, 0.13 - e)], white,
               lambda d, p: p.line(path(lambda u: (-0.4 + 0.8 * u, -0.08 - 0.04 * math.sin(u * math.pi)), 12), grey, 110, d))
        p.part([(-0.3, -0.1), (0.14, -0.1), (0.06, 0.04), (-0.36, 0.0)], black, lambda d, p: p.line([(-0.02, -0.06), (0.06, -0.06)], white, 16, d), rim=0.04)
        p.part([(0.22, -0.16), (0.46, -0.14), (0.46, -0.08), (0.24, -0.08)], black, rim=0.02)
        p.part([(0.44, -0.15), (0.58, -0.12), (0.6, -0.06), (0.56, -0.08), (0.44, -0.08)], black, rim=0.02)
        p.line([(0.24, -0.12), (0.46, -0.12)], black, 30)
        p.eye(0.38, -0.12, 0.02, C('2a2a2a'))
    else:
        p.part([(-0.06, -0.3), (-0.08, -0.78), (0.08, -0.78), (0.06, -0.3)], black, lambda d, p: [p.line([(s * 0.07, -0.76), (s * 0.05, -0.35)], white, 8, d) for s in (-1, 1)], rim=0.04)
        for s in (-1, 1):
            p.part([(s * 0.1, 0.12), (s * 0.3, 0.0), (s * 0.28, -0.32), (s * 0.12, -0.38)], black, lambda d, p, s=s: p.line([(s * 0.16, -0.02), (s * 0.27, -0.08)], white, 16, d), rim=0.04)
        merged(p, [lambda e: ell(0, -0.06, 0.2 - e, 0.32 - e, 0, 80), lambda e: ell(0, 0.3, 0.13 - e, 0.13 - e)], grey)
        p.line([(-0.13, 0.32), (0.13, 0.32)], black, 26)
        p.part([(-0.04, 0.42), (0, 0.58), (0.04, 0.42)], black, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.08, 0.33, 0.018, C('2a2a2a'))
make('Fish_Pit_ThornShark', thorn_shrike, 0.55)

def orchid_armadillo(p, side):
    # a pink fairy armadillo grown vast: a shell of thin pale-pink bands, see-through enough that the light comes
    # through it pink, over a fringe of long silky white fur; a little pointed snout, tiny eyes, a flat spoon of a
    # tail, and great digging claws on the front stubs
    shell, band, fur, skin, claw = C('f0a8c4'), C('d880a8'), C('faf6f2'), C('f0c8d0'), C('f0e8d8')
    if side:
        stubs(p, [(-0.34, 0.24), (0.26, 0.24)], [(-0.26, 0.22), (0.34, 0.22)], skin, (0.08, 0.08))
        for k in range(3): p.line([(0.3 + k * 0.035, 0.28), (0.34 + k * 0.035, 0.36)], claw, 5)
        p.part(ell(-0.6, 0.06, 0.1, 0.09), shell, rim=0.04)
        merged(p, [lambda e: ell(-0.04, 0.1, 0.5 - e, 0.17 - e, 0, 80), lambda e: ell(0.46, 0.04, 0.12 - e, 0.11 - e),
                   lambda e: tube([(0.54, 0.05), (0.7, 0.08)], [0.06 - e, 0.025 - e])], fur,
               lambda d, p: [p.line([(-0.5 + k * 0.05, 0.16), (-0.48 + k * 0.05, 0.25)], C('e8e0dc'), 4, d) for k in range(18)])
        dome = [(-0.56, 0.08)] + ell(-0.04, 0.08, 0.52, 0.3, 0, 60, math.pi, 2 * math.pi) + [(0.48, 0.08)]
        p.part(dome, shell, lambda d, p: [p.line([(x, 0.08), (x * 1.0 + 0.02, -0.25 + abs(x + 0.04) * 0.25)], band, 12, d) for x in [-0.42 + k * 0.09 for k in range(10)]]
                                         + [p.line(ell(-0.1, -0.02, 0.3, 0.16, -0.25, 16, 3.5, 4.6), C('fff0f6', 200), 14, d)], rim=0.04)
        p.part(ell(0.44, -0.06, 0.1, 0.07, -0.2), shell, lambda d, p: p.line([(0.4, -0.12), (0.42, -0.0)], band, 8, d), rim=0.03)
        p.eye(0.5, 0.04, 0.014, OL, False)
        p.dot(0.71, 0.08, 0.02, C('c87890'))
    else:
        stubs(p, [(-0.3, -0.3), (0.3, -0.3), (-0.3, 0.24), (0.3, 0.24)], [], skin, (0.08, 0.08))
        for s in (-1, 1):
            for k in range(3): p.line([(s * (0.34 + k * 0.02), 0.3), (s * (0.38 + k * 0.02), 0.38)], claw, 5)
        for s in (-1, 1):
            for k in range(9): p.line([(s * 0.24, -0.36 + k * 0.08), (s * 0.33, -0.38 + k * 0.08)], fur, 6)
        p.part(tube([(0, -0.36), (0, -0.66)], [0.06, 0.08]), shell, rim=0.04)
        p.part([(-0.26, 0.36)] + ell(0, -0.04, 0.26, 0.4, 0, 40, 0.0, math.pi)[::-1][:0] + [(-0.28, -0.42), (0.28, -0.42), (0.26, 0.36), (0.18, 0.44), (-0.18, 0.44)], shell,
               lambda d, p: [p.line([(-0.27, y), (0.27, y)], band, 12, d) for y in [-0.34 + k * 0.08 for k in range(10)]], rim=0.04)
        merged(p, [lambda e: ell(0, 0.48, 0.12 - e, 0.1 - e), lambda e: tube([(0, 0.54), (0, 0.72)], [0.06 - e, 0.025 - e])], skin)
        for s in (-1, 1): p.eye(s * 0.06, 0.5, 0.014, OL, False)
make('Fish_Pit_OrchidWhale', orchid_armadillo, 0.6)

# ------------------------------------------------------------------ redesign 18 (9 Dec): the drowned cinema
def popcorn_earwig(p, side):
    # an earwig: a long flat segmented body, pale butter-yellow blotched white like popcorn, short wing cases at the
    # front, a small head with long feelers, and a pair of curved pincers at the tail end; six stubs
    body, blot, dark, pin = C('f0d888'), C('fff8e0'), C('b89a50'), C('8a5a28')
    rnd = __import__('random').Random(1801)
    if side:
        stubs(p, [(x, 0.1) for x in (-0.05, 0.12, 0.28)], [(x + 0.06, 0.09) for x in (-0.05, 0.12, 0.28)], dark, (0.025, 0.06), 0.3)
        p.part([(-0.5, -0.02), (-0.72, -0.1), (-0.86, -0.02), (-0.82, 0.0), (-0.72, -0.05), (-0.5, 0.04)], pin, rim=0.03)
        p.part([(-0.5, 0.02), (-0.74, 0.06), (-0.86, 0.0), (-0.84, 0.04), (-0.72, 0.1), (-0.5, 0.07)], dim(pin, 0.2), rim=0.03)
        bl = [(rnd.uniform(-0.45, 0.3), rnd.uniform(-0.06, 0.04)) for i in range(10)]
        p.part(tube([(-0.52, 0.03), (-0.1, 0.0), (0.3, 0.0)], [0.08, 0.1, 0.09]), body,
               lambda d, p: [p.line([(x, -0.09), (x, 0.09)], dark, 4, d) for x in [-0.45 + k * 0.07 for k in range(7)]] + [p.dot(x, y, 0.03, blot, d) for x, y in bl], rim=0.04)
        p.part(ell(0.16, -0.04, 0.16, 0.07), dim(body, 0.08), rim=0.03)
        p.part(ell(0.4, 0.0, 0.08, 0.065), dark, rim=0.03)
        for k in (0, 1): p.line(path(lambda u, k=k: (0.46 + 0.3 * u, -0.03 - 0.16 * u + k * 0.05 * u), 8), dark, 4)
        p.eye(0.43, -0.02, 0.014, OL, False)
    else:
        stubs(p, [(s * 0.13, y) for y in (0.0, 0.12, 0.24) for s in (-1, 1)], [], dark, (0.06, 0.025), [0.3, -0.3, 0.0, 0.0, -0.3, 0.3])
        for s in (-1, 1): p.part([(s * 0.02, -0.5), (s * 0.12, -0.7), (s * 0.06, -0.86), (s * 0.04, -0.82), (s * 0.07, -0.7), (s * 0.0, -0.55)], pin, rim=0.03)
        bl = [(rnd.uniform(-0.06, 0.06), rnd.uniform(-0.45, 0.3)) for i in range(10)]
        p.part(tube([(0, -0.52), (0, -0.1), (0, 0.3)], [0.1, 0.12, 0.1]), body,
               lambda d, p: [p.line([(-0.11, y), (0.11, y)], dark, 4, d) for y in [-0.45 + k * 0.07 for k in range(7)]] + [p.dot(x, y, 0.03, blot, d) for x, y in bl], rim=0.04)
        p.part(ell(0, 0.18, 0.11, 0.14), dim(body, 0.08), lambda d, p: p.line([(0, 0.06), (0, 0.3)], dark, 4, d), rim=0.03)
        p.part(ell(0, 0.4, 0.07, 0.08), dark, rim=0.03)
        for s in (-1, 1): p.line(path(lambda u, s=s: (s * (0.04 + 0.22 * u), 0.46 + 0.3 * u), 8), dark, 4)
make('Fish_Pit_PopcornCrab', popcorn_earwig, 0.6)

def ices_cone_worm(p, side):
    # an ice-cream-cone worm: a neat cone built of sand grains in pastel pink, mint and cream like a cornet, the worm's
    # head out of the wide end with two combs of stiff golden bristles fanned like a scoop, a soft pink tail tip
    cone, grain, pink, mint, gold, soft = C('e8c890'), C('c8a070'), C('f4b8c8'), C('b8e8cc'), C('e8b830'), C('f0c0c8')
    rnd = __import__('random').Random(1802)
    if side:
        p.part(ell(-0.6, 0.0, 0.05, 0.04), soft, rim=0.03)
        pts = [(-0.56, -0.03), (0.3, -0.24), (0.3, 0.24), (-0.56, 0.03)]
        gr = [(rnd.uniform(-0.5, 0.28), rnd.uniform(-1, 1), rnd.choice([pink, mint, C('fff4e0'), grain])) for i in range(70)]
        p.part(pts, cone, lambda d, p: [p.dot(x, v * (0.03 + 0.21 * (x + 0.56) / 0.86), 0.03, c, d) for x, v, c in gr], rim=0.04)
        p.part(ell(0.34, 0.0, 0.08, 0.22), pink, rim=0.04)
        for s in (-1, 1):
            for k in range(8):
                a = s * (0.15 + k * 0.12)
                p.line([(0.38, s * 0.06), (0.38 + 0.3 * math.cos(a), s * 0.06 + 0.3 * math.sin(a))], gold, 8)
        p.part(ell(0.42, 0.0, 0.06, 0.1), pink, rim=0.03)
    else:
        p.part(ell(0.0, -0.6, 0.04, 0.05), soft, rim=0.03)
        pts = [(-0.03, -0.56), (-0.24, 0.3), (0.24, 0.3), (0.03, -0.56)]
        gr = [(rnd.uniform(-1, 1), rnd.uniform(-0.5, 0.28), rnd.choice([pink, mint, C('fff4e0'), grain])) for i in range(70)]
        p.part(pts, cone, lambda d, p: [p.dot(v * (0.03 + 0.21 * (y + 0.56) / 0.86), y, 0.03, c, d) for v, y, c in gr], rim=0.04)
        p.part(ell(0.0, 0.34, 0.22, 0.08), pink, rim=0.04)
        for s in (-1, 1):
            for k in range(8):
                a = math.pi / 2 - s * (0.15 + k * 0.12)
                p.line([(s * 0.06, 0.38), (s * 0.06 + 0.3 * math.cos(a), 0.38 + 0.3 * math.sin(a))], gold, 8)
        p.part(ell(0.0, 0.42, 0.1, 0.06), pink, rim=0.03)
make('Fish_Pit_IcesJelly', ices_cone_worm, 0.6)

def reel_millipede(p, side):
    # a pill-backed millipede half coiled: the tail end wound tight into a flat spiral like a reel of film, the front
    # walking out of it, dark film-brown rings edged silver, a fringe of tiny stubs all along, a round head with short
    # feelers
    ring, edge, leg, head = C('3a2e2a'), C('c8ccd4'), C('6a5a50'), C('2a201c')
    spiral = path(lambda u: (-0.3 + (0.04 + 0.26 * u) * math.cos(u * 11.0), (0.04 + 0.26 * u) * math.sin(u * 11.0)), 60)
    ex = spiral[-1]
    front = path(lambda u: (ex[0] + 0.75 * u, ex[1] - 0.06 * math.sin(u * math.pi)), 16) if side else None
    def segs(pts, w):
        for i, (x, y) in enumerate(pts):
            if i % 2: p.dot(x, y, w, OL)
        for i, (x, y) in enumerate(pts):
            p.dot(x, y, w - 0.012, ring)
            if i % 2 == 0: p.dot(x, y, w * 0.45, edge)
    if not side:
        spiral = [(y, x) for x, y in spiral]
        ex = spiral[-1]
        front = path(lambda u: (ex[0] - 0.06 * math.sin(u * math.pi), ex[1] + 0.75 * u), 16)
    for (x, y) in front[1::2]:
        for s in (-1, 1):
            if side: p.dot(x, y + 0.085, 0.022, leg)
            else: p.dot(x + s * 0.085, y, 0.022, leg)
    segs(spiral[8:], 0.075)
    segs(front, 0.075)
    hx, hy = front[-1]
    if side:
        p.part(ell(hx + 0.06, hy, 0.07, 0.065), head, rim=0.03)
        for k in (0, 1): p.line([(hx + 0.1, hy - 0.02), (hx + 0.2, hy - 0.1 + k * 0.08)], leg, 4)
    else:
        p.part(ell(hx, hy + 0.06, 0.065, 0.07), head, rim=0.03)
        for s in (-1, 1): p.line([(hx + s * 0.02, hy + 0.1), (hx + s * 0.1, hy + 0.2)], leg, 4)
make('Fish_Pit_ReelSnail', reel_millipede, 0.65)

def newsreel_parrot(p, side):
    # an African grey parrot: every grey of an old film, scalloped paler at the feather edges like film grain, a bare
    # white face, a heavy black hooked beak, a short bright red tail; stub feet
    grey, pale, face, beak, red = C('8a8e94'), C('b8bcc2'), C('e8e8e4'), C('1c1c1e'), C('d82a28')
    rnd = __import__('random').Random(1804)
    if side:
        p.part([(-0.4, 0.06), (-0.72, 0.22), (-0.74, 0.3), (-0.36, 0.16)], red, rim=0.04)
        stubs(p, [(0.0, 0.3)], [(0.08, 0.29)], C('4a4a50'), (0.05, 0.05))
        sc = [(rnd.uniform(-0.35, 0.25), rnd.uniform(-0.15, 0.2)) for i in range(30)]
        merged(p, [lambda e: ell(-0.02, 0.06, 0.38 - e, 0.24 - e, -0.35, 80), lambda e: ell(0.3, -0.18, 0.17 - e, 0.16 - e)], grey,
               lambda d, p: [p.line(ell(x, y, 0.035, 0.025, 0, 10, 0.2, math.pi - 0.2), pale, 4, d) for x, y in sc])
        p.part([(-0.3, -0.02), (0.18, -0.12), (0.1, 0.16), (-0.42, 0.14)], dim(grey, 0.12), lambda d, p: [p.line([(-0.3 + k * 0.1, 0.02), (-0.36 + k * 0.1, 0.14)], pale, 4, d) for k in range(5)], rim=0.04)
        p.part(ell(0.38, -0.18, 0.08, 0.07), face, rim=0.02)
        p.part([(0.44, -0.24), (0.56, -0.22), (0.6, -0.12), (0.56, -0.06), (0.52, -0.12), (0.44, -0.12)], beak, rim=0.02)
        p.eye(0.38, -0.19, 0.025, C('f0e8c0'))
    else:
        p.part([(-0.08, -0.38), (-0.12, -0.62), (0.12, -0.62), (0.08, -0.38)], red, rim=0.04)
        stubs(p, [(-0.08, -0.12), (0.08, -0.12)], [], C('4a4a50'), (0.05, 0.05))
        sc = [(rnd.uniform(-0.18, 0.18), rnd.uniform(-0.3, 0.25)) for i in range(30)]
        merged(p, [lambda e: ell(0, -0.04, 0.24 - e, 0.38 - e, 0, 80), lambda e: ell(0, 0.34, 0.15 - e, 0.15 - e)], grey,
               lambda d, p: [p.line(ell(x, y, 0.025, 0.035, 0, 10, -0.8, 0.8 + math.pi), pale, 4, d) for x, y in sc])
        for s in (-1, 1): p.part([(s * 0.1, 0.2), (s * 0.26, 0.0), (s * 0.2, -0.4), (s * 0.08, -0.36)], dim(grey, 0.12), rim=0.04)
        p.part(ell(0, 0.44, 0.1, 0.06), face, rim=0.02)
        p.part([(-0.05, 0.46), (0, 0.6), (0.05, 0.46)], beak, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.08, 0.4, 0.022, C('f0e8c0'))
make('Fish_Pit_NewsreelSquid', newsreel_parrot, 0.6)

def usherette_lanternfly(p, side):
    # a lanternfly: a long upturned snout lit at the tip like a torch, wing cases deep red banded and spotted with gold
    # like an usherette's uniform, gold underwings, a stout body; six stubs
    red, gold, snout, lamp, body = C('a81c24'), C('e8b830'), C('c84a30'), C('ffe080'), C('3a2a28')
    if side:
        stubs(p, [(x, 0.12) for x in (-0.12, 0.04, 0.18)], [], body, (0.025, 0.06), 0.3)
        p.part(ell(0.0, 0.04, 0.32, 0.1, 0.0, 60), body, rim=0.03)
        p.part(tube([(0.28, -0.02), (0.48, -0.14), (0.62, -0.32)], [0.06, 0.045, 0.04]), snout, rim=0.03)
        p.part(ell(0.64, -0.35, 0.07, 0.07), lamp, rim=0.03)
        p.part([(0.28, -0.04), (-0.1, -0.16), (-0.62, -0.16), (-0.7, -0.06), (-0.3, 0.02), (0.22, 0.02)], red,
               lambda d, p: [p.line([(-0.6, -0.1), (0.2, -0.06)], gold, 18, d)] + [p.dot(x, -0.12, 0.03, gold, d) for x in (-0.4, -0.2, 0.0)], rim=0.04)
        p.eye(0.26, -0.04, 0.022, C('2a2020'))
    else:
        stubs(p, [(s * 0.12, y) for y in (-0.06, 0.06, 0.16) for s in (-1, 1)], [], body, (0.06, 0.025), [0.3, -0.3, 0.0, 0.0, -0.3, 0.3])
        for s in (-1, 1):
            p.part([(s * 0.04, 0.12), (s * 0.4, -0.1), (s * 0.44, -0.32), (s * 0.06, -0.2)], gold, rim=0.04)
            p.part([(s * 0.02, 0.22), (s * 0.28, 0.12), (s * 0.3, -0.5), (s * 0.04, -0.62)], red,
                   lambda d, p, s=s: [p.line([(s * 0.06, 0.1), (s * 0.24, -0.4)], gold, 16, d)] + [p.dot(s * 0.18, y, 0.03, gold, d) for y in (0.08, -0.12, -0.3)], rim=0.04)
        p.part(ell(0, 0.22, 0.1, 0.07), body, rim=0.03)
        p.part(tube([(0, 0.26), (0.02, 0.5), (0.05, 0.68)], [0.06, 0.045, 0.04]), snout, rim=0.03)
        p.part(ell(0.05, 0.72, 0.07, 0.07), lamp, rim=0.03)
        for s in (-1, 1): p.eye(s * 0.08, 0.24, 0.02, C('2a2020'))
make('Fish_Pit_UsheretteCuttle', usherette_lanternfly, 0.6)

def late_show_tarpon(p, side):
    # a tarpon: a long heavy silver fish in great round scales like sequins catching a projector's beam, a jutting
    # upturned lower jaw, a big eye, one tall dorsal fin trailing a long thread, a deep forked tail
    silver, scale, back, fin = C('d8dce4'), C('a8b0bc'), C('7a8698'), C('a0aab8')
    B = Body(-0.62, 0.74, lambda t: 0.05 + 0.2 * blob(t, 0.5, 0.7), lambda t: 0.05 + 0.18 * blob(t, 0.5, 0.7), lambda t: 0.04 + 0.14 * blob(t, 0.5))
    caudal(p, side, B, 'fork', fin, 0.9)
    dorsal(p, side, B, 0.42, 0.56, 0.18, fin, 'tri')
    dorsal(p, side, B, 0.3, 0.42, 0.1, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.7, 0.13, fin)
    def deco(d, p):
        M = B.M(side)
        for i in range(9):
            for j in range(-2, 3):
                x, y = M(0.08 + i * 0.09, j * 0.38)
                p.line(ell(x, y, 0.045, 0.045, 0, 12, -1.2, 1.2), scale, 5, d)
        if side: p.line([M(t / 14.0, -0.85) for t in range(15)], back, 40, d)
        else: p.line([(0, B.x(0.05)), (0, B.x(0.95))], back, 40, d)
    p.part(B.side_pts() if side else B.top_pts(), silver, deco, rim=0.04)
    if side:
        p.part([(0.6, 0.02), (0.82, -0.06), (0.8, 0.0), (0.62, 0.08)], silver, rim=0.03)
        p.eye(0.6, -0.04, 0.045)
    else:
        for s in (-1, 1): p.eye(s * 0.08, 0.6, 0.04)
make('Fish_Pit_LateShowShark', late_show_tarpon, 0.5)

def silver_screen_gorilla(p, side):
    # a silverback gorilla: a vast black hunched body, the broad back gone silver-white in a saddle like a screen, a
    # great head with a high crest and heavy brow, long arms on knuckle stubs
    black, silver, skin, brow = C('1e1e22'), C('d4d6dc'), C('3a3a40'), C('2a2a30')
    if side:
        stubs(p, [(-0.42, 0.32), (0.3, 0.34)], [(-0.34, 0.3), (0.38, 0.32)], black, (0.1, 0.1))
        merged(p, [lambda e: ell(-0.12, 0.02, 0.46 - e, 0.3 - e, -0.15, 96), lambda e: ell(0.32, 0.04, 0.16 - e, 0.32 - e, -0.3),
                   lambda e: ell(0.42, -0.24, 0.17 - e, 0.17 - e), lambda e: ell(0.38, -0.4, 0.08 - e, 0.06 - e)], black,
               lambda d, p: p.line(path(lambda u: (-0.5 + 0.8 * u, -0.12 - 0.12 * math.sin(u * math.pi)), 14), silver, 110, d))
        p.part(tube([(0.3, -0.06), (0.5, 0.1), (0.52, 0.3)], [0.11, 0.09, 0.08]), black, lambda d, p: p.line([(0.32, -0.04), (0.48, 0.12)], C('3a3a42'), 10, d), rim=0.04)
        p.part(ell(0.54, 0.34, 0.08, 0.06), skin, rim=0.03)
        p.part(ell(0.5, -0.2, 0.09, 0.1), skin, lambda d, p: p.line([(0.42, -0.28), (0.6, -0.26)], brow, 16, d), rim=0.03)
        p.eye(0.52, -0.24, 0.016, C('6a4a30'))
        p.dot(0.57, -0.15, 0.02, brow)
    else:
        stubs(p, [(-0.42, 0.22), (0.42, 0.22), (-0.26, -0.48), (0.26, -0.48)], [], black, (0.11, 0.1))
        for s in (-1, 1): p.part(tube([(s * 0.22, 0.2), (s * 0.4, 0.12), (s * 0.44, 0.22)], [0.12, 0.1, 0.09]), black, rim=0.04)
        merged(p, [lambda e: ell(0, -0.06, 0.36 - e, 0.48 - e, 0, 96), lambda e: ell(0, 0.42, 0.18 - e, 0.17 - e)], black,
               lambda d, p: [p.dot(x * 0.05, -0.16 + y * 0.05, 0.07, silver, d) for x in range(-5, 6) for y in range(-6, 6) if (x / 5.2) ** 2 + (y / 6.2) ** 2 < 1.0])
        p.part(ell(0, 0.5, 0.11, 0.08), skin, rim=0.03)
        p.line([(-0.12, 0.44), (0.12, 0.44)], brow, 16)
        for s in (-1, 1): p.eye(s * 0.06, 0.48, 0.016, C('6a4a30'))
make('Fish_Pit_SilverScreenWhale', silver_screen_gorilla, 0.55)

# ------------------------------------------------------------------ redesign 19 (9 Dec): the drowned toyshop
def tin_soldier_ant(p, side):
    # a soldier ant enamelled like a tin soldier: a big square red head with great mandibles, a red thorax dotted with
    # yellow buttons, a glossy blue abdomen like trousers, elbowed feelers held stiff; six stubs
    red, blue, gold, dark = C('c8241c'), C('2a4aa8'), C('f0c830'), C('1a1a22')
    if side:
        stubs(p, [(x, 0.14) for x in (-0.08, 0.06, 0.2)], [(x + 0.05, 0.12) for x in (-0.08, 0.06, 0.2)], dark, (0.025, 0.08), 0.15)
        p.part(ell(-0.36, 0.0, 0.28, 0.2, 0.2, 60), blue, lambda d, p: p.line(ell(-0.4, -0.06, 0.16, 0.1, 0.2, 14, 3.6, 4.8), lit(blue, 0.4), 12, d), rim=0.04)
        p.part(tube([(-0.1, 0.0), (0.08, -0.04), (0.24, -0.02)], [0.07, 0.09, 0.07]), red, lambda d, p: [p.dot(x, -0.02, 0.022, gold, d) for x in (-0.02, 0.08, 0.18)], rim=0.04)
        p.part(ell(0.4, -0.06, 0.15, 0.13), red, rim=0.04)
        p.part([(0.5, 0.0), (0.66, 0.04), (0.68, 0.1), (0.58, 0.06), (0.5, 0.05)], dark, rim=0.02)
        p.line([(0.42, -0.16), (0.5, -0.36), (0.66, -0.32)], dark, 5)
        p.eye(0.46, -0.08, 0.02, OL, False)
    else:
        stubs(p, [(s * 0.15, y) for y in (-0.06, 0.04, 0.14) for s in (-1, 1)], [], dark, (0.08, 0.025), [0.4, -0.4, 0.0, 0.0, -0.4, 0.4])
        p.part(ell(0, -0.36, 0.2, 0.28, 0, 60), blue, lambda d, p: p.line(ell(-0.06, -0.4, 0.1, 0.16, 0, 14, 2.2, 3.6), lit(blue, 0.4), 12, d), rim=0.04)
        p.part(tube([(0, -0.1), (0, 0.08), (0, 0.24)], [0.07, 0.09, 0.07]), red, lambda d, p: [p.dot(0, y, 0.022, gold, d) for y in (-0.02, 0.08, 0.18)], rim=0.04)
        p.part(ell(0, 0.4, 0.15, 0.14), red, rim=0.04)
        for s in (-1, 1):
            p.part([(s * 0.04, 0.5), (s * 0.12, 0.66), (s * 0.04, 0.7), (s * 0.08, 0.6), (s * 0.02, 0.52)], dark, rim=0.02)
            p.line([(s * 0.1, 0.48), (s * 0.3, 0.56), (s * 0.28, 0.72)], dark, 5)
            p.eye(s * 0.1, 0.42, 0.02, OL, False)
make('Fish_Pit_TinSoldierCrab', tin_soldier_ant, 0.6)

def marble_volvox(p, side):
    # a volvox colony: a hollow ball of pale clear blue glass made of thousands of tiny green-gold cells, each with a
    # pair of fine hairs, and inside it a few bright daughter balls, yellow, and thin red threads like a marble's twist
    glass, cell, hair, gold, red = C('b8d8f0', 200), C('8ac860'), C('d0e8f4', 160), C('f0c830'), C('d83a2a')
    rnd = __import__('random').Random(1902)
    for k in range(48):
        a = k * 2 * math.pi / 48
        p.line([(0.46 * math.cos(a), 0.46 * math.sin(a)), (0.54 * math.cos(a + 0.05), 0.54 * math.sin(a + 0.05))], hair, 3)
    def deco(d, p):
        p.line(path(lambda u: (0.3 * math.sin(u * 6.0) * (1 - u), -0.32 + 0.64 * u), 30), red, 10, d)
        p.line(path(lambda u: (-0.3 + 0.6 * u, 0.25 * math.sin(u * 5.0 + 1)), 30), red, 8, d)
        for x, y, r in ((-0.14, -0.1, 0.1), (0.16, 0.06, 0.08), (-0.02, 0.2, 0.07), (0.1, -0.2, 0.06)):
            p.dot(x, y, r + 0.012, dim(gold, 0.3), d); p.dot(x, y, r, gold, d)
        for k in range(60):
            a = k * 2 * math.pi / 60
            p.dot(0.42 * math.cos(a), 0.42 * math.sin(a), 0.018, cell, d)
        p.line(ell(-0.1, -0.12, 0.26, 0.26, 0, 20, 3.3, 4.5), C('ffffff', 200), 14, d)
    p.part(ell(0, 0, 0.46, 0.46, 0, 96), glass, deco, rim=0.03)
make('Fish_Pit_MarbleJelly', marble_volvox, 0.55)

def spinning_top_phalarope(p, side):
    # a red-necked phalarope swimming in its tight circle: a small neat bird riding high on the water, slate-grey back
    # striped with gold, a bright red band round the neck, white throat and belly, a needle-fine bill; the ring of
    # ripples it spins in; lobed stub feet
    slate, gold, red, white, bill, ripple = C('5a6270'), C('e0b040'), C('d0502a'), C('f4f4f0'), C('1a1a1e'), C('a8c8e0', 140)
    if side:
        p.line([(-0.7, 0.2), (0.6, 0.2)], ripple, 6)
        stubs(p, [(-0.02, 0.24)], [(0.06, 0.23)], C('6a7080'), (0.06, 0.03))
        merged(p, [lambda e: ell(-0.08, 0.06, 0.38 - e, 0.17 - e, 0.0, 80), lambda e: tube([(0.2, 0.0), (0.3, -0.16)], [0.08 - e, 0.07 - e]), lambda e: ell(0.34, -0.24, 0.11 - e, 0.1 - e)], slate,
               lambda d, p: [p.line([(-0.42, 0.16), (0.2, 0.16)], white, 70, d)] + [p.line([(-0.36 + k * 0.12, -0.06), (-0.3 + k * 0.12, 0.0)], gold, 12, d) for k in range(5)]
                            + [p.line([(0.2, -0.04), (0.3, -0.16)], red, 60, d), p.dot(0.38, -0.18, 0.05, white, d)])
        p.part(tube([(0.21, -0.03), (0.29, -0.15)], [0.08, 0.07]), red, rim=0.02)
        p.part(ell(0.41, -0.19, 0.04, 0.035), white, rim=0.015)
        p.part([(0.44, -0.25), (0.7, -0.23), (0.44, -0.21)], bill, rim=0.015)
        p.eye(0.37, -0.26, 0.018, C('2a2a2a'))
    else:
        for r in (0.6, 0.72): p.line(ell(0, 0, r, r, 0, 60), ripple, 5)
        merged(p, [lambda e: ell(0, -0.06, 0.17 - e, 0.36 - e, 0, 80), lambda e: ell(0, 0.32, 0.1 - e, 0.1 - e)], slate,
               lambda d, p: [p.line([(s * 0.08, -0.36), (s * 0.08, 0.1)], gold, 12, d) for s in (-1, 1)] + [p.line([(-0.12, 0.2), (0.12, 0.2)], red, 40, d)])
        p.part([(-0.02, 0.4), (0, 0.62), (0.02, 0.4)], bill, rim=0.015)
        for s in (-1, 1): p.eye(s * 0.06, 0.34, 0.016, C('2a2a2a'))
make('Fish_Pit_SpinningTopSnail', spinning_top_phalarope, 0.6)

def jack_in_the_box_meerkat(p, side):
    # a meerkat sprung bolt upright: a long sandy body standing straight up on its hind stubs, dark bands across the
    # back, a pale belly, little forepaws held up, a narrow face with dark patches round the eyes, small dark ears, a
    # thin tail for a prop
    sand, band, belly, patch = C('d8b480'), C('8a6a48'), C('f0dcb8'), C('3a2a20')
    if side:
        p.part(tube([(-0.1, 0.5), (-0.36, 0.56), (-0.5, 0.48)], [0.04, 0.03, 0.02]), sand, rim=0.03)
        stubs(p, [(0.0, 0.58)], [(0.08, 0.56)], dim(sand, 0.1), (0.1, 0.06))
        merged(p, [lambda e: ell(0.02, 0.18, 0.16 - e, 0.4 - e, 0.05, 80), lambda e: ell(0.06, -0.3, 0.11 - e, 0.12 - e), lambda e: tube([(0.12, -0.3), (0.28, -0.26)], [0.07 - e, 0.035 - e])], sand,
               lambda d, p: [p.line([(0.08, 0.0), (0.12, 0.5)], belly, 60, d)] + [p.line([(-0.14, y), (-0.06, y + 0.02)], band, 12, d) for y in (0.0, 0.12, 0.24, 0.36)])
        stubs(p, [(0.16, -0.02)], [], sand, (0.04, 0.07), 0.6)
        p.part(ell(-0.02, -0.38, 0.035, 0.03), patch, rim=0.02)
        p.dot(0.1, -0.32, 0.04, patch); p.eye(0.11, -0.32, 0.018, C('1a1a1a'))
        p.dot(0.29, -0.26, 0.018, patch)
    else:
        p.part(tube([(0, -0.5), (0.04, -0.7), (0.0, -0.84)], [0.04, 0.03, 0.02]), sand, rim=0.03)
        stubs(p, [(-0.16, -0.3), (0.16, -0.3), (-0.14, 0.12), (0.14, 0.12)], [], dim(sand, 0.1), (0.06, 0.06))
        merged(p, [lambda e: ell(0, -0.1, 0.15 - e, 0.42 - e, 0, 80), lambda e: ell(0, 0.36, 0.1 - e, 0.11 - e), lambda e: tube([(0, 0.4), (0, 0.56)], [0.06 - e, 0.03 - e])], sand,
               lambda d, p: [p.line([(-0.12, y), (0.12, y)], band, 14, d) for y in (-0.4, -0.28, -0.16, -0.04, 0.08)])
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.34, 0.03, 0.03), patch, rim=0.02)
            p.dot(s * 0.05, 0.42, 0.035, patch); p.eye(s * 0.05, 0.42, 0.016, C('1a1a1a'))
make('Fish_Pit_JackInTheBoxSquid', jack_in_the_box_meerkat, 0.6)

def puppet_chameleon(p, side):
    # a chameleon painted like a puppet's coat, rosy pink striped across in blue: a deep flat-sided body, a high helmet
    # of a casque, turret eyes that roll, a tail curled into a tight spiral, stub feet gripping, and it walks in jerks
    pink, blue, casque, eye = C('e890a8'), C('3a5ab8'), C('d07090'), C('f0e070')
    if side:
        tl = path(lambda u: (-0.36 - 0.18 * u - 0.1 * math.sin(u * 4), 0.06 + 0.24 * u - 0.12 * math.sin(u * 5.5)), 20)
        p.part(tube(tl, taper(20, 0.06, 0.02)), pink, rim=0.03)
        stubs(p, [(-0.24, 0.24), (0.18, 0.24)], [(-0.16, 0.22), (0.26, 0.22)], pink, (0.04, 0.08), [0.3, -0.3, 0.3, -0.3])
        merged(p, [lambda e: [(-0.42, 0.04)] + ell(-0.04, 0.02, 0.38 - e, 0.22 - e, 0, 60, math.pi, 2 * math.pi) + ell(-0.04, 0.02, 0.38 - e, 0.14 - e, 0, 30, 0, math.pi)[::-1][:0] + [(0.34, 0.1), (0.0, 0.18), (-0.36, 0.12)],
                   lambda e: [(0.24, -0.14), (0.42, -0.26), (0.56, -0.06), (0.52, 0.08), (0.3, 0.1)]], pink,
               lambda d, p: [p.line([(x, -0.18), (x - 0.04, 0.14)], blue, 22, d) for x in (-0.28, -0.12, 0.04, 0.18)])
        p.part(ell(0.44, -0.06, 0.07, 0.07), casque, lambda d, p: p.line(ell(0.44, -0.06, 0.04, 0.04, 0, 12), blue, 6, d), rim=0.03)
        p.eye(0.46, -0.06, 0.022, OL)
        p.line([(0.5, 0.04), (0.56, 0.02)], OL, 3)
    else:
        tl = path(lambda u: (0.12 * math.sin(u * 5.0) * u, -0.4 - 0.32 * u), 20)
        p.part(tube(tl, taper(20, 0.06, 0.02)), pink, rim=0.03)
        p.part(ell(tl[-1][0] + 0.04, tl[-1][1], 0.06, 0.06), pink, rim=0.03)
        stubs(p, [(-0.18, -0.24), (0.18, -0.24), (-0.18, 0.16), (0.18, 0.16)], [], pink, (0.08, 0.04), [-0.4, 0.4, 0.4, -0.4])
        merged(p, [lambda e: ell(0, -0.04, 0.13 - e, 0.4 - e, 0, 80), lambda e: [(0, 0.5), (-0.12, 0.34), (-0.1, 0.24), (0.1, 0.24), (0.12, 0.34)]], pink,
               lambda d, p: [p.line([(-0.13, y), (0.13, y)], blue, 22, d) for y in (-0.3, -0.14, 0.02, 0.16)])
        for s in (-1, 1):
            p.part(ell(s * 0.11, 0.36, 0.05, 0.05), casque, rim=0.03)
            p.eye(s * 0.12, 0.37, 0.02, OL)
make('Fish_Pit_PuppetCuttle', puppet_chameleon, 0.6)

def nutcracker_hyena(p, side):
    # a spotted hyena with a nutcracker's jaw: a big heavy head, a short thick muzzle with a jaw that can crack
    # anything, round ears, a high shoulder sloping down to the haunches, a short dark-tipped tail, sandy coat dark-
    # spotted, a little bristling mane; stub legs
    fur, spot, muzzle, mane = C('c8a070'), C('5a4030'), C('3a2a22'), C('7a5a40')
    rnd = __import__('random').Random(1906)
    sp = [(rnd.uniform(-0.5, 0.25), rnd.uniform(-0.12, 0.14)) for i in range(26)]
    if side:
        stubs(p, [(-0.42, 0.26), (0.18, 0.28)], [(-0.34, 0.24), (0.26, 0.26)], fur, (0.07, 0.1))
        p.part(tube([(-0.56, 0.0), (-0.7, 0.12)], [0.04, 0.05]), fur, lambda d, p: p.dot(-0.7, 0.12, 0.04, muzzle, d), rim=0.03)
        merged(p, [lambda e: [(-0.58, 0.04), (-0.5, -0.1), (0.0, -0.2), (0.28, -0.2), (0.34, 0.1), (-0.1, 0.2), (-0.56, 0.16)],
                   lambda e: ell(0.42, -0.1, 0.17 - e, 0.15 - e), lambda e: tube([(0.5, -0.06), (0.7, -0.02)], [0.1 - e, 0.08 - e])], fur,
               lambda d, p: [p.dot(x, y, 0.03, spot, d) for x, y in sp] + [p.line([(-0.2, -0.17), (0.3, -0.24)], mane, 20, d)])
        p.dot(0.7, -0.04, 0.035, muzzle)
        p.line([(0.52, 0.04), (0.7, 0.03)], OL, 4)
        p.part(ell(0.36, -0.26, 0.06, 0.07), fur, lambda d, p: p.dot(0.36, -0.26, 0.03, muzzle, d), rim=0.03)
        p.eye(0.52, -0.12, 0.02, OL, False)
    else:
        stubs(p, [(-0.24, -0.4), (0.24, -0.4), (-0.26, 0.16), (0.26, 0.16)], [], fur, (0.08, 0.08))
        p.part(tube([(0, -0.56), (0, -0.72)], [0.04, 0.05]), fur, lambda d, p: p.dot(0, -0.72, 0.04, muzzle, d), rim=0.03)
        sp2 = [(y * 0.5, x) for x, y in sp]
        merged(p, [lambda e: ell(0, -0.12, 0.2 - e, 0.44 - e, 0, 80), lambda e: ell(0, 0.36, 0.17 - e, 0.16 - e), lambda e: tube([(0, 0.46), (0, 0.66)], [0.1 - e, 0.08 - e])], fur,
               lambda d, p: [p.dot(x, y, 0.03, spot, d) for x, y in sp2] + [p.line([(0, -0.1), (0, 0.24)], mane, 20, d)])
        p.dot(0, 0.66, 0.04, muzzle)
        for s in (-1, 1):
            p.part(ell(s * 0.14, 0.3, 0.06, 0.06), fur, lambda d, p, s=s: p.dot(s * 0.14, 0.3, 0.03, muzzle, d), rim=0.03)
            p.eye(s * 0.07, 0.44, 0.02, OL, False)
make('Fish_Pit_NutcrackerShark', nutcracker_hyena, 0.6)

def teddy_koala(p, side):
    # a koala grown vast, sitting: a round soft body the warm brown of an old teddy bear, worn paler on the tummy, a
    # big round head with great fluffy round ears edged cream, a big black leathery nose, small button eyes; stub paws
    fur, worn, ear, nose = C('9a7050'), C('c8a078'), C('f0e0c8'), C('1e1a1a')
    if side:
        stubs(p, [(-0.04, 0.36), (0.26, 0.2)], [(0.04, 0.34), (0.32, 0.16)], fur, (0.1, 0.08), [0.0, -0.4, 0.0, -0.4])
        merged(p, [lambda e: ell(-0.1, 0.12, 0.38 - e, 0.32 - e, 0.0, 96), lambda e: ell(0.22, -0.24, 0.24 - e, 0.22 - e)], fur,
               lambda d, p: p.dot(0.06, 0.16, 0.18, worn, d))
        p.part(ell(0.1, -0.4, 0.14, 0.12), fur, lambda d, p: p.dot(0.1, -0.4, 0.08, ear, d), rim=0.04)
        p.part(ell(0.42, -0.2, 0.06, 0.09), nose, rim=0.03)
        p.eye(0.32, -0.28, 0.022, OL, False)
    else:
        stubs(p, [(-0.32, -0.3), (0.32, -0.3), (-0.3, 0.16), (0.3, 0.16)], [], fur, (0.1, 0.09))
        for s in (-1, 1): p.part(ell(s * 0.28, 0.42, 0.15, 0.13), fur, lambda d, p, s=s: p.dot(s * 0.28, 0.42, 0.08, ear, d), rim=0.04)
        merged(p, [lambda e: ell(0, -0.1, 0.32 - e, 0.38 - e, 0, 96), lambda e: ell(0, 0.36, 0.24 - e, 0.2 - e)], fur,
               lambda d, p: p.dot(0, -0.08, 0.18, worn, d))
        p.part(ell(0, 0.42, 0.07, 0.09), nose, rim=0.03)
        for s in (-1, 1): p.eye(s * 0.12, 0.38, 0.022, OL, False)
make('Fish_Pit_TeddySeal', teddy_koala, 0.55)

# ------------------------------------------------------------------ redesign 20 (9 Dec): the drowned bakery
def crusty_sparrow(p, side):
    # a house sparrow: a plump little bird, back crust-brown streaked dark, a grey cap, a chestnut nape, a black bib,
    # a pale belly, a stout cone of a bill, flecked all over with flour; stub feet
    brown, streak, cap, nape, bib, belly, bill = C('a87040'), C('5a3a20'), C('8a8a90'), C('8a4a28'), C('1e1a18'), C('e8dcc8'), C('3a3a3a')
    rnd = __import__('random').Random(2001)
    fl = [(rnd.uniform(-0.4, 0.3), rnd.uniform(-0.2, 0.1)) for i in range(14)]
    if side:
        p.part([(-0.36, -0.02), (-0.7, -0.1), (-0.72, -0.02), (-0.36, 0.06)], streak, rim=0.04)
        stubs(p, [(0.0, 0.26)], [(0.08, 0.25)], C('8a6a50'), (0.04, 0.05))
        merged(p, [lambda e: ell(-0.06, 0.04, 0.38 - e, 0.22 - e, -0.1, 80), lambda e: ell(0.3, -0.12, 0.18 - e, 0.17 - e)], brown,
               lambda d, p: [p.line([(-0.4, 0.16), (0.2, 0.2)], belly, 70, d)] + [p.line([(-0.36 + k * 0.1, -0.12), (-0.42 + k * 0.1, -0.02)], streak, 10, d) for k in range(6)]
                            + [p.line([(0.22, -0.26), (0.42, -0.26)], cap, 40, d), p.line([(0.18, -0.14), (0.2, -0.02)], nape, 30, d), p.dot(0.4, 0.0, 0.07, bib, d)]
                            + [p.dot(x, y, 0.015, C('fafaf4'), d) for x, y in fl])
        p.part([(0.46, -0.16), (0.6, -0.11), (0.46, -0.06)], bill, rim=0.02)
        p.eye(0.38, -0.14, 0.022, C('1a1a1a'))
    else:
        p.part([(-0.06, -0.36), (-0.1, -0.66), (0.1, -0.66), (0.06, -0.36)], streak, rim=0.04)
        merged(p, [lambda e: ell(0, -0.06, 0.22 - e, 0.36 - e, 0, 80), lambda e: ell(0, 0.3, 0.16 - e, 0.16 - e)], brown,
               lambda d, p: [p.line([(x, -0.36), (x * 1.2, 0.1)], streak, 10, d) for x in (-0.12, -0.04, 0.04, 0.12)] + [p.dot(0, 0.32, 0.1, cap, d), p.line([(-0.13, 0.22), (0.13, 0.22)], nape, 20, d)]
                            + [p.dot(y * 0.5, x, 0.015, C('fafaf4'), d) for x, y in fl])
        p.part([(-0.04, 0.44), (0, 0.56), (0.04, 0.44)], bill, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.1, 0.34, 0.02, C('1a1a1a'))
make('Fish_Pit_CrustyCrab', crusty_sparrow, 0.6)

def dough_camel(p, side):
    # a dromedary the colour of risen dough: a long pale body with one great soft rounded hump like a loaf proving, a
    # long curved neck, a heavy-lidded head with a soft drooping lip, a thin tufted tail; knobbly stub legs
    dough, crust, lid, tuft = C('f0dcb0'), C('d8b880'), C('b89868'), C('a88858')
    if side:
        stubs(p, [(-0.36, 0.3), (0.12, 0.3)], [(-0.28, 0.28), (0.2, 0.28)], dough, (0.07, 0.1))
        p.part(tube([(-0.44, 0.0), (-0.54, 0.16), (-0.52, 0.26)], [0.02, 0.018, 0.015]), crust, lambda d, p: p.dot(-0.52, 0.26, 0.03, tuft, d), rim=0.02)
        merged(p, [lambda e: ell(-0.12, 0.08, 0.36 - e, 0.2 - e, 0.0, 80), lambda e: ell(-0.12, -0.12, 0.22 - e, 0.2 - e),
                   lambda e: tube([(0.18, 0.04), (0.34, -0.1), (0.36, -0.3), (0.46, -0.38)], [0.08 - e, 0.07 - e, 0.06 - e, 0.07 - e]),
                   lambda e: ell(0.54, -0.36, 0.12 - e, 0.07 - e, 0.2)], dough,
               lambda d, p: [p.line(ell(-0.16, -0.18, 0.14, 0.1, 0, 14, 3.5, 4.6), C('fff4e0'), 20, d), p.line([(-0.44, 0.18), (0.2, 0.2)], crust, 20, d)])
        p.part(ell(0.42, -0.44, 0.03, 0.04), dough, rim=0.02)
        p.line([(0.5, -0.4), (0.56, -0.4)], lid, 6)
        p.eye(0.53, -0.39, 0.012, OL, False)
        p.line([(0.6, -0.32), (0.66, -0.31)], lid, 4)
    else:
        stubs(p, [(-0.2, -0.36), (0.2, -0.36), (-0.2, 0.14), (0.2, 0.14)], [], dough, (0.08, 0.07))
        p.part(tube([(0, -0.46), (0.02, -0.66)], [0.02, 0.015]), crust, lambda d, p: p.dot(0.02, -0.66, 0.03, tuft, d), rim=0.02)
        merged(p, [lambda e: ell(0, -0.12, 0.2 - e, 0.38 - e, 0, 80), lambda e: tube([(0, 0.2), (0, 0.5)], [0.08 - e, 0.06 - e]), lambda e: ell(0, 0.6, 0.07 - e, 0.12 - e)], dough,
               lambda d, p: [p.dot(0, -0.14, 0.15, crust, d), p.dot(-0.03, -0.12, 0.11, dough, d), p.dot(-0.05, -0.16, 0.05, C('fff4e0'), d)])
        for s in (-1, 1): p.eye(s * 0.05, 0.6, 0.012, OL, False)
make('Fish_Pit_DoughJelly', dough_camel, 0.6)

def bun_hedgehog(p, side):
    # a hedgehog curled up tight into a ball like a sticky bun: brown spines swirled round like a cinnamon roll and
    # glossed with glaze, the soft pale face and little black nose tucked in at the front, two stub feet showing
    spine, swirl, glaze, face, nose = C('8a5a30'), C('5a3418'), C('f8e0a0', 200), C('e8d0b0'), C('1a1414')
    rnd = __import__('random').Random(2003)
    marks = [(rnd.uniform(-0.36, 0.36), rnd.uniform(-0.34, 0.34)) for i in range(70)]
    def deco(d, p):
        for x, y in marks:
            if x * x + y * y < 0.13:
                p.line([(x - 0.03, y + 0.04), (x, y - 0.03), (x + 0.03, y + 0.04)], swirl, 6, d)
        p.line(ell(-0.12, -0.16, 0.2, 0.12, -0.3, 16, 3.4, 4.6), glaze, 20, d)
    for k in range(56):
        a = k * 2 * math.pi / 56
        if side and -0.6 < a - math.pi * 0.08 < 0.6: continue
        r0, r1 = 0.38, 0.47 + 0.02 * (k % 2)
        p.line([(r0 * math.cos(a), r0 * math.sin(a) * (0.9 if side else 1.0)), (r1 * math.cos(a + 0.04), r1 * math.sin(a + 0.04) * (0.9 if side else 1.0))], spine, 8)
    if side:
        stubs(p, [(-0.1, 0.36), (0.16, 0.36)], [], face, (0.05, 0.04))
        p.part(ell(0, 0, 0.42, 0.38, 0, 96), spine, deco, rim=0.04)
        p.part(ell(0.38, 0.06, 0.12, 0.13), face, rim=0.03)
        p.dot(0.5, 0.08, 0.03, nose)
        p.eye(0.4, 0.02, 0.016, OL, False)
    else:
        p.part(ell(0, 0, 0.42, 0.42, 0, 96), spine, deco, rim=0.04)
        p.part(ell(0, 0.38, 0.12, 0.1), face, rim=0.03)
        p.dot(0, 0.47, 0.03, nose)
        for s in (-1, 1): p.eye(s * 0.05, 0.4, 0.014, OL, False)
make('Fish_Pit_BunSnail', bun_hedgehog, 0.6)

def yeast_piglet(p, side):
    # a piglet the colour of a proving dough, pale beige-pink and round, a flat round snout always going, floppy ears,
    # a curly tail; stub trotters
    skin, ear, snout, tail = C('f0c8b0'), C('e0a890'), C('e8a0a0'), C('e0a890')
    if side:
        p.line(path(lambda u: (-0.42 - 0.08 * math.cos(u * 7.0) * (1 - u * 0.5), -0.02 + 0.08 * math.sin(u * 7.0)), 24), tail, 8)
        stubs(p, [(-0.24, 0.26), (0.18, 0.26)], [(-0.16, 0.24), (0.26, 0.24)], skin, (0.06, 0.08))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.4 - e, 0.25 - e, 0, 80), lambda e: ell(0.36, -0.04, 0.17 - e, 0.16 - e)], skin,
               lambda d, p: p.line([(-0.36, -0.12), (0.1, -0.18)], lit(skin, 0.3), 24, d))
        p.part(ell(0.54, 0.0, 0.05, 0.08), snout, lambda d, p: [p.dot(0.56, y, 0.012, dim(snout, 0.4), d) for y in (-0.02, 0.03)], rim=0.03)
        p.part([(0.26, -0.16), (0.36, -0.32), (0.42, -0.14)], ear, rim=0.03)
        p.eye(0.42, -0.08, 0.016, OL, False)
    else:
        p.line(path(lambda u: (0.06 * math.sin(u * 7.0), -0.44 - 0.1 * u), 20), tail, 8)
        stubs(p, [(-0.2, -0.26), (0.2, -0.26), (-0.2, 0.14), (0.2, 0.14)], [], skin, (0.07, 0.06))
        merged(p, [lambda e: ell(0, -0.06, 0.24 - e, 0.4 - e, 0, 80), lambda e: ell(0, 0.32, 0.16 - e, 0.15 - e)], skin)
        p.part(ell(0, 0.48, 0.08, 0.05), snout, lambda d, p: [p.dot(x, 0.48, 0.014, dim(snout, 0.4), d) for x in (-0.03, 0.03)], rim=0.03)
        for s in (-1, 1):
            p.part([(s * 0.08, 0.36), (s * 0.24, 0.42), (s * 0.18, 0.28)], ear, rim=0.03)
            p.eye(s * 0.07, 0.38, 0.016, OL, False)
make('Fish_Pit_YeastSquid', yeast_piglet, 0.6)

def flour_rabbit(p, side):
    # a white rabbit dusted all over with flour, sitting up: a round body, long ears laid back, pink eyes, a twitching
    # nose, a puff of a tail, and a little cloud of flour coming off it; stub feet
    white, inner, eye, cloud = C('f6f4ee'), C('f0c0c8'), C('e04a60'), C('e4e0d4')
    if side:
        for x, y, r in ((-0.5, -0.1, 0.1), (-0.6, 0.06, 0.08), (-0.42, -0.24, 0.07), (-0.66, -0.16, 0.06)): p.dot(x, y, r, cloud)
        stubs(p, [(-0.14, 0.3), (0.2, 0.3)], [(-0.06, 0.28)], white, (0.12, 0.05))
        p.part(ell(-0.4, 0.06, 0.08, 0.08), white, rim=0.03)
        merged(p, [lambda e: ell(-0.06, 0.06, 0.34 - e, 0.26 - e, -0.1, 80), lambda e: ell(0.3, -0.14, 0.15 - e, 0.13 - e)], white)
        for k, a in enumerate((-0.25, -0.1)):
            p.part(tube([(0.24, -0.24), (0.06, -0.4 - 0.04 * k), (-0.12, -0.42 - 0.06 * k)], [0.05, 0.06, 0.04]), white if k else dim(white, 0.08),
                   lambda d, p: p.line([(0.2, -0.26), (0.0, -0.4)], inner, 14, d), rim=0.03)
        p.eye(0.34, -0.16, 0.024, eye)
        p.dot(0.45, -0.1, 0.018, inner)
    else:
        for x, y, r in ((-0.2, -0.5, 0.1), (0.18, -0.55, 0.08), (0.0, -0.62, 0.07)): p.dot(x, y, r, cloud)
        stubs(p, [(-0.2, -0.24), (0.2, -0.24), (-0.14, 0.16), (0.14, 0.16)], [], white, (0.06, 0.1))
        p.part(ell(0, -0.42, 0.08, 0.08), white, rim=0.03)
        merged(p, [lambda e: ell(0, -0.06, 0.24 - e, 0.34 - e, 0, 80), lambda e: ell(0, 0.3, 0.14 - e, 0.15 - e)], white)
        for s in (-1, 1): p.part(tube([(s * 0.06, 0.24), (s * 0.12, 0.0), (s * 0.12, -0.18)], [0.05, 0.06, 0.04]), white, lambda d, p, s=s: p.line([(s * 0.07, 0.2), (s * 0.12, -0.1)], inner, 14, d), rim=0.03)
        for s in (-1, 1): p.eye(s * 0.08, 0.34, 0.022, eye)
        p.dot(0, 0.44, 0.018, inner)
make('Fish_Pit_FlourCuttle', flour_rabbit, 0.6)

def rolling_pin_rhino(p, side):
    # a rhinoceros the pale gold of an old wooden rolling pin, worn smooth: a long heavy barrel of a body in folds of
    # plated hide, a great head carried low, two horns, small eyes, tufted ears; stub legs like turned wooden handles
    wood, fold, horn, dark = C('d8b478'), C('a88450'), C('e8d8b0'), C('7a5a34')
    if side:
        stubs(p, [(-0.42, 0.3), (0.16, 0.3)], [(-0.34, 0.28), (0.24, 0.28)], wood, (0.09, 0.11))
        p.part(tube([(-0.58, -0.04), (-0.68, 0.06)], [0.02, 0.02]), dark, rim=0.02)
        merged(p, [lambda e: ell(-0.12, 0.04, 0.48 - e, 0.26 - e, 0, 96), lambda e: ell(0.44, 0.08, 0.2 - e, 0.15 - e, 0.25), lambda e: tube([(0.54, 0.12), (0.7, 0.2)], [0.09 - e, 0.07 - e])], wood,
               lambda d, p: [p.line([(x, -0.2), (x - 0.03, 0.28)], fold, 10, d) for x in (-0.36, 0.16)])
        p.part([(0.62, 0.08), (0.74, -0.18), (0.7, 0.1)], horn, rim=0.03)
        p.part([(0.5, 0.0), (0.56, -0.1), (0.58, 0.02)], horn, rim=0.03)
        p.part([(0.3, -0.06), (0.32, -0.2), (0.38, -0.08)], wood, rim=0.03)
        p.eye(0.46, 0.04, 0.014, OL, False)
    else:
        stubs(p, [(-0.26, -0.42), (0.26, -0.42), (-0.26, 0.14), (0.26, 0.14)], [], wood, (0.1, 0.1))
        p.part(tube([(0, -0.56), (0, -0.7)], [0.02, 0.02]), dark, rim=0.02)
        merged(p, [lambda e: ell(0, -0.14, 0.22 - e, 0.48 - e, 0, 96), lambda e: ell(0, 0.4, 0.13 - e, 0.2 - e), lambda e: tube([(0, 0.5), (0, 0.66)], [0.1 - e, 0.08 - e])], wood,
               lambda d, p: [p.line([(-0.22, y), (0.22, y + 0.02)], fold, 10, d) for y in (-0.36, 0.12)])
        p.part(ell(0, 0.68, 0.04, 0.1), horn, rim=0.03)
        p.part(ell(0, 0.52, 0.03, 0.06), horn, rim=0.03)
        for s in (-1, 1):
            p.part([(s * 0.08, 0.26), (s * 0.22, 0.18), (s * 0.14, 0.32)], wood, lambda d, p, s=s: p.dot(s * 0.22, 0.18, 0.02, dark, d), rim=0.03)
            p.eye(s * 0.11, 0.42, 0.014, OL, False)
make('Fish_Pit_RollingPinShark', rolling_pin_rhino, 0.55)

def wedding_cake_swan(p, side):
    # a swan grown vast, sitting: smooth white feathers laid in tiers like icing, a few pink sugar roses among them, the
    # wings raised a little over the back, a long S of a neck, an orange bill with a black knob
    white, tier, rose, leaf, bill, knob = C('fafaf6'), C('dcdcd6'), C('f0a0b8'), C('a8d0a0'), C('f08a30'), C('1a1a1a')
    if side:
        merged(p, [lambda e: [(-0.6, -0.12)] + ell(-0.08, 0.04, 0.52 - e, 0.24 - e, 0.0, 60, 0.0, math.pi)[::-1] + [(0.44, 0.04), (0.2, -0.24), (-0.2, -0.3)],
                   lambda e: tube(path(lambda u: (0.32 + 0.1 * math.sin(u * 3.0), 0.0 - 0.56 * u), 16), [0.08 - e] * 16)], white,
               lambda d, p: [p.line(ell(-0.1, 0.0 - k * 0.1, 0.44 - k * 0.08, 0.06, 0, 30, 0.0, math.pi), tier, 8, d) for k in range(3)]
                            + [p.dot(x, y, 0.035, rose, d) for x, y in ((-0.3, -0.12), (-0.05, -0.2), (0.12, -0.08), (-0.4, 0.04))] + [p.dot(x + 0.04, y + 0.03, 0.015, leaf, d) for x, y in ((-0.3, -0.12), (-0.05, -0.2), (0.12, -0.08))])
        p.part(ell(0.34, -0.58, 0.09, 0.07), white, rim=0.03)
        p.part([(0.4, -0.6), (0.58, -0.54), (0.42, -0.52)], bill, rim=0.02)
        p.dot(0.41, -0.6, 0.03, knob)
        p.eye(0.35, -0.6, 0.014, C('2a2a2a'))
    else:
        merged(p, [lambda e: ell(0, -0.1, 0.32 - e, 0.48 - e, 0, 96), lambda e: tube(path(lambda u: (0.06 * math.sin(u * 4), 0.34 + 0.24 * u), 10), [0.07 - e] * 10)], white,
               lambda d, p: [p.line(ell(0, -0.1, 0.28 - k * 0.08, 0.42 - k * 0.1, 0, 40), tier, 8, d) for k in range(3)] + [p.dot(x, y, 0.035, rose, d) for x, y in ((-0.12, -0.2), (0.14, 0.0), (0.0, -0.4), (0.1, -0.24))])
        p.part(ell(0.0, 0.62, 0.07, 0.08), white, rim=0.03)
        p.part([(-0.04, 0.66), (0, 0.8), (0.04, 0.66)], bill, rim=0.02)
        p.dot(0, 0.66, 0.025, knob)
make('Fish_Pit_WeddingCakeWhale', wedding_cake_swan, 0.55)

# ------------------------------------------------------------------ redesign 21 (9 Dec): the drowned photographer's studio
def tripod_giraffe(p, side):
    # a giraffe gone grey as a lens cap with age: a short sloping body patched dark grey on pale, a long neck held
    # stock still, a small head with two knobbed horns, big ears, a tufted tail; stub legs braced out like a tripod's
    pale, patch, mane, horn = C('d8d4cc'), C('6a6660'), C('5a5650'), C('3a3632')
    rnd = __import__('random').Random(2101)
    if side:
        stubs(p, [(-0.4, 0.4), (0.06, 0.42)], [(-0.3, 0.38), (0.16, 0.4)], pale, (0.07, 0.1), [0.3, -0.3, 0.3, -0.3])
        p.part(tube([(-0.5, 0.16), (-0.6, 0.34)], [0.02, 0.015]), pale, lambda d, p: p.dot(-0.6, 0.34, 0.035, mane, d), rim=0.02)
        pts = [(rnd.uniform(-0.5, 0.36), rnd.uniform(-0.6, 0.26)) for i in range(30)]
        merged(p, [lambda e: ell(-0.16, 0.18, 0.36 - e, 0.18 - e, -0.2, 80), lambda e: tube([(0.08, 0.06), (0.22, -0.3), (0.32, -0.6)], [0.1 - e, 0.08 - e, 0.07 - e]),
                   lambda e: ell(0.4, -0.64, 0.14 - e, 0.07 - e, 0.3)], pale,
               lambda d, p: [p.dot(x, y, 0.045, patch, d) for x, y in pts] + [p.line([(0.04, 0.02), (0.26, -0.56)], mane, 10, d)])
        for x in (0.32, 0.38): p.part(tube([(x, -0.68), (x - 0.02, -0.8)], [0.012, 0.012]), horn, lambda d, p, x=x: p.dot(x - 0.02, -0.8, 0.025, horn, d), rim=0.02)
        p.part(ell(0.26, -0.68, 0.05, 0.025, -0.4), pale, rim=0.02)
        p.eye(0.38, -0.66, 0.016, OL, False)
    else:
        stubs(p, [(-0.24, -0.34), (0.24, -0.34), (-0.24, 0.06), (0.24, 0.06)], [], pale, (0.09, 0.08), [-0.6, 0.6, 0.6, -0.6])
        p.part(tube([(0, -0.44), (0, -0.62)], [0.02, 0.015]), pale, lambda d, p: p.dot(0, -0.62, 0.035, mane, d), rim=0.02)
        pts = [(rnd.uniform(-0.16, 0.16), rnd.uniform(-0.42, 0.7)) for i in range(30)]
        merged(p, [lambda e: ell(0, -0.16, 0.18 - e, 0.3 - e, 0, 80), lambda e: tube([(0, 0.1), (0, 0.6)], [0.08 - e, 0.06 - e]), lambda e: ell(0, 0.7, 0.07 - e, 0.13 - e)], pale,
               lambda d, p: [p.dot(x, y, 0.045, patch, d) for x, y in pts] + [p.line([(0, 0.1), (0, 0.56)], mane, 10, d)])
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.64, 0.05, 0.025), pale, rim=0.02)
            p.dot(s * 0.04, 0.62, 0.025, horn)
make('Fish_Pit_TripodCrab', tripod_giraffe, 0.55)

def flashbulb_ostracod(p, side):
    # an ostracod, a seed shrimp: a round two-halved shell like a clear bean, a bright white heart inside it going off
    # in a burst of light, little feathered feelers out of the gape, the rays of the flash all round
    shell, heart, ray, feel, hinge = C('c8d8e0', 210), C('ffffff'), C('fff8d0', 200), C('a8b8c0'), C('8a9aa4')
    for k in range(16):
        a = k * 2 * math.pi / 16
        p.line([(0.42 * math.cos(a), 0.42 * math.sin(a)), (0.7 * math.cos(a), 0.7 * math.sin(a))], ray, 10 if k % 2 else 5)
    if side:
        for k in (0, 1): p.line([(0.26, 0.1), (0.46, 0.18 + k * 0.08), (0.5, 0.3 + k * 0.04)], feel, 5)
        def deco(d, p):
            p.dot(0.04, 0.0, 0.16, C('fff4c0'), d); p.dot(0.04, 0.0, 0.1, heart, d)
            p.line(ell(-0.04, -0.02, 0.3, 0.22, 0, 30, 3.5, 4.6), C('ffffff', 220), 12, d)
        p.part(ell(0, 0, 0.36, 0.28, 0.1, 80), shell, deco, rim=0.04)
        p.line([(-0.34, -0.06), (0.34, 0.02)], hinge, 6)
        p.dot(0.22, -0.08, 0.03, C('1a1a1a'))
    else:
        for s in (-1, 1): p.line([(s * 0.08, 0.3), (s * 0.2, 0.46), (s * 0.3, 0.52)], feel, 5)
        def deco(d, p):
            p.dot(0, 0.0, 0.14, C('fff4c0'), d); p.dot(0, 0.0, 0.09, heart, d)
        p.part(ell(0, 0, 0.26, 0.36, 0, 80), shell, deco, rim=0.04)
        p.line([(0, -0.34), (0, 0.34)], hinge, 6)
make('Fish_Pit_FlashbulbJelly', flashbulb_ostracod, 0.55)

def sepia_moth(p, side):
    # a moth in every shade of brown faded to cream at the edges like an old photograph: broad soft wings speckled and
    # banded, a furry body, feathery feelers; at rest its wings fold back like a tent
    wing, band, edge, body, feel = C('a8845a'), C('6a5038'), C('e8dcc0'), C('8a6a48'), C('5a4630')
    rnd = __import__('random').Random(2103)
    if side:
        stubs(p, [(0.0, 0.14), (0.14, 0.14)], [], body, (0.02, 0.05), 0.3)
        sp = [(rnd.uniform(-0.5, 0.2), rnd.uniform(-0.22, 0.06)) for i in range(16)]
        p.part([(0.26, -0.02), (0.1, -0.26), (-0.5, -0.24), (-0.62, 0.0), (-0.4, 0.1), (0.22, 0.08)], wing,
               lambda d, p: [p.line([(-0.58, 0.0), (-0.4, -0.2)], edge, 30, d), p.line([(-0.2, -0.22), (-0.24, 0.08)], band, 12, d), p.line([(0.02, -0.22), (0.0, 0.08)], band, 12, d)] + [p.dot(x, y, 0.015, band, d) for x, y in sp], rim=0.04)
        p.part(ell(0.32, 0.0, 0.09, 0.08), body, rim=0.03)
        for k in (0, 1): p.line(path(lambda u, k=k: (0.38 + 0.12 * u, -0.04 - 0.2 * u + 0.05 * k * u), 6), feel, 6)
        p.eye(0.37, 0.0, 0.016, OL, False)
    else:
        for s in (-1, 1):
            sp = [(s * rnd.uniform(0.12, 0.6), rnd.uniform(-0.3, 0.3)) for i in range(14)]
            p.part([(s * 0.06, 0.2), (s * 0.5, 0.34), (s * 0.74, 0.18), (s * 0.66, -0.06), (s * 0.06, -0.02)], wing,
                   lambda d, p, s=s, sp=sp: [p.line([(s * 0.7, 0.16), (s * 0.62, -0.04)], edge, 30, d), p.line([(s * 0.3, 0.3), (s * 0.3, -0.04)], band, 12, d)] + [p.dot(x, y, 0.015, band, d) for x, y in sp if y > -0.02], rim=0.04)
            p.part([(s * 0.06, -0.02), (s * 0.5, -0.06), (s * 0.5, -0.32), (s * 0.08, -0.22)], dim(wing, 0.08),
                   lambda d, p, s=s: p.line([(s * 0.46, -0.08), (s * 0.44, -0.3)], edge, 24, d), rim=0.04)
            p.line(path(lambda u, s=s: (s * (0.04 + 0.14 * u), 0.3 + 0.2 * u), 6), feel, 6)
        p.part(ell(0, 0.0, 0.07, 0.3), body, rim=0.03)
        p.part(ell(0, 0.28, 0.07, 0.06), body, rim=0.03)
make('Fish_Pit_SepiaSnail', sepia_moth, 0.6)

def negative_zebra(p, side):
    # a zebra in negative: black where a zebra is white and white where it is dark, stripes the wrong way round, a
    # pale mane standing up, a pale muzzle where it should be dark, white-rimmed dark eyes; stub legs
    black, white, muzz = C('1a1a1e'), C('f4f4f0'), C('d8d8d4')
    if side:
        stubs(p, [(-0.42, 0.32), (0.12, 0.32)], [(-0.34, 0.3), (0.2, 0.3)], black, (0.07, 0.1))
        p.part(tube([(-0.56, -0.02), (-0.66, 0.16)], [0.025, 0.02]), black, lambda d, p: p.dot(-0.66, 0.18, 0.04, white, d), rim=0.02)
        merged(p, [lambda e: ell(-0.14, 0.06, 0.44 - e, 0.22 - e, 0, 80), lambda e: tube([(0.18, 0.0), (0.36, -0.2)], [0.12 - e, 0.09 - e]), lambda e: tube([(0.36, -0.22), (0.64, -0.06)], [0.09 - e, 0.06 - e])], black,
               lambda d, p: [p.line([(x, -0.2), (x + 0.06, 0.3)], white, 22, d) for x in (-0.48, -0.36, -0.24, -0.12, 0.0, 0.12)] + [p.line([(0.2, 0.0 - k * 0.07), (0.34, 0.04 - k * 0.08)], white, 14, d) for k in range(3)]
                            + [p.line([(0.44, -0.2), (0.48, -0.06)], white, 10, d)])
        p.line([(0.16, -0.12), (0.34, -0.3)], white, 24)
        p.part(ell(0.62, -0.06, 0.07, 0.06), muzz, rim=0.03)
        p.part([(0.32, -0.26), (0.34, -0.38), (0.4, -0.26)], black, rim=0.02)
        p.dot(0.44, -0.16, 0.03, white); p.dot(0.44, -0.16, 0.016, black)
    else:
        stubs(p, [(-0.2, -0.36), (0.2, -0.36), (-0.2, 0.12), (0.2, 0.12)], [], black, (0.08, 0.08))
        p.part(tube([(0, -0.5), (0, -0.68)], [0.025, 0.02]), black, lambda d, p: p.dot(0, -0.7, 0.04, white, d), rim=0.02)
        merged(p, [lambda e: ell(0, -0.12, 0.2 - e, 0.42 - e, 0, 80), lambda e: tube([(0, 0.26), (0, 0.66)], [0.09 - e, 0.06 - e])], black,
               lambda d, p: [p.line([(-0.2, y), (0.2, y + 0.04)], white, 22, d) for y in (-0.44, -0.3, -0.16, -0.02, 0.12, 0.34, 0.46)] + [p.line([(0, 0.24), (0, 0.56)], white, 14, d)])
        p.part(ell(0, 0.68, 0.06, 0.05), muzz, rim=0.03)
        for s in (-1, 1): p.dot(s * 0.07, 0.52, 0.03, white); p.dot(s * 0.07, 0.52, 0.016, black)
make('Fish_Pit_NegativeSquid', negative_zebra, 0.55)

def darkroom_mole(p, side):
    # a star-nosed mole: a plump velvet-black body, great pink spade hands turned out, no eyes to speak of, a long thin
    # tail, and on the end of its nose a star of twenty-two fleshy rays, glowing safelight red
    velvet, hand, star, glow = C('2a2228'), C('e8a0a0'), C('e83a3a'), C('ff6a5a')
    if side:
        p.part(tube([(-0.38, 0.04), (-0.6, 0.1), (-0.72, 0.06)], [0.04, 0.03, 0.02]), velvet, rim=0.03)
        stubs(p, [(-0.2, 0.2)], [(-0.12, 0.19)], hand, (0.06, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.38 - e, 0.2 - e, 0, 80), lambda e: tube([(0.3, 0.02), (0.46, 0.04)], [0.12 - e, 0.06 - e])], velvet,
               lambda d, p: p.line(ell(-0.1, -0.06, 0.26, 0.1, 0, 14, 3.4, 4.6), C('4a4248'), 20, d))
        p.part(ell(0.18, 0.18, 0.12, 0.07, -0.3), hand, lambda d, p: [p.line([(0.12 + k * 0.04, 0.2), (0.14 + k * 0.04, 0.26)], dim(hand, 0.3), 4, d) for k in range(4)], rim=0.03)
        for k in range(11):
            a = -math.pi / 2 + k * math.pi / 10
            p.part(ell(0.54 + 0.08 * math.cos(a), 0.04 + 0.08 * math.sin(a), 0.06, 0.024, a, 12), star, rim=0.01)
        p.dot(0.55, 0.04, 0.045, glow)
    else:
        p.part(tube([(0, -0.38), (0.04, -0.6), (0, -0.72)], [0.04, 0.03, 0.02]), velvet, rim=0.03)
        stubs(p, [(-0.16, -0.24), (0.16, -0.24)], [], hand, (0.06, 0.05))
        for s in (-1, 1): p.part(ell(s * 0.24, 0.14, 0.13, 0.08, s * 0.5), hand, rim=0.03)
        merged(p, [lambda e: ell(0, -0.04, 0.2 - e, 0.36 - e, 0, 80), lambda e: tube([(0, 0.3), (0, 0.44)], [0.1 - e, 0.05 - e])], velvet)
        for k in range(22):
            a = k * 2 * math.pi / 22
            p.part(ell(0.085 * math.cos(a), 0.54 + 0.085 * math.sin(a), 0.06, 0.022, a, 12), star, rim=0.01)
        p.dot(0, 0.54, 0.05, glow)
make('Fish_Pit_DarkroomCuttle', darkroom_mole, 0.6)

def shutter_owl(p, side):
    # an eagle owl black-brown as a camera body: a great round head with two huge orange eyes like lenses ringed in
    # black and grey like a lens barrel, ear tufts, a hooked black beak, mottled breast, wings folded; stub talons
    body, mott, ring, lens, beak = C('3a3028'), C('6a5a48'), C('8a8a90'), C('f08a1a'), C('1a1a1a')
    rnd = __import__('random').Random(2106)
    mt = [(rnd.uniform(-0.25, 0.25), rnd.uniform(-0.1, 0.4)) for i in range(26)]
    if side:
        stubs(p, [(0.0, 0.5)], [(0.08, 0.48)], C('8a7a60'), (0.06, 0.05))
        p.part([(-0.2, 0.3), (-0.5, 0.5), (-0.4, 0.56), (-0.1, 0.42)], body, rim=0.04)
        merged(p, [lambda e: ell(-0.02, 0.18, 0.24 - e, 0.34 - e, 0, 80), lambda e: ell(0.06, -0.26, 0.24 - e, 0.22 - e)], body,
               lambda d, p: [p.line([(x, y), (x + 0.02, y + 0.04)], mott, 8, d) for x, y in mt])
        p.part(ell(-0.06, 0.18, 0.18, 0.28, 0.15, 60), dim(body, 0.15), lambda d, p: [p.line([(-0.2, y), (0.06, y + 0.03)], mott, 8, d) for y in (0.0, 0.12, 0.24)], rim=0.04)
        p.part([(-0.04, -0.4), (-0.02, -0.58), (0.06, -0.42)], body, rim=0.03)
        p.part(ell(0.22, -0.26, 0.1, 0.11), ring, rim=0.03)
        p.dot(0.24, -0.26, 0.075, lens); p.dot(0.25, -0.26, 0.035, beak); p.dot(0.22, -0.29, 0.015, C('ffffff'))
        p.part([(0.26, -0.16), (0.34, -0.12), (0.28, -0.04)], beak, rim=0.02)
    else:
        stubs(p, [(-0.1, 0.26), (0.1, 0.26)], [], C('8a7a60'), (0.05, 0.05))
        p.part([(-0.12, -0.4), (0, -0.66), (0.12, -0.4)], body, rim=0.04)
        merged(p, [lambda e: ell(0, -0.1, 0.3 - e, 0.36 - e, 0, 80), lambda e: ell(0, 0.3, 0.26 - e, 0.22 - e)], body,
               lambda d, p: [p.line([(x, y - 0.4), (x + 0.02, y - 0.36)], mott, 8, d) for x, y in mt])
        for s in (-1, 1):
            p.part(ell(s * 0.2, -0.16, 0.12, 0.3, s * 0.15, 60), dim(body, 0.15), lambda d, p, s=s: [p.line([(s * 0.12, y), (s * 0.28, y + 0.03)], mott, 8, d) for y in (-0.3, -0.16, -0.02)], rim=0.04)
            p.part([(s * 0.14, 0.46), (s * 0.2, 0.62), (s * 0.24, 0.44)], body, rim=0.03)
            p.part(ell(s * 0.12, 0.32, 0.1, 0.1), ring, rim=0.03)
            p.dot(s * 0.12, 0.32, 0.07, lens); p.dot(s * 0.12, 0.32, 0.033, beak); p.dot(s * 0.1, 0.35, 0.014, C('ffffff'))
        p.part([(-0.04, 0.24), (0, 0.16), (0.04, 0.24)], beak, rim=0.02)
make('Fish_Pit_ShutterShark', shutter_owl, 0.55)

def sepia_thylacine(p, side):
    # a thylacine, all in browns and creams like an old print: a long lean dog-shaped body, dark stripes across the
    # back and haunches, a stiff thick tail running straight out of the body, a long head with a jaw that opens very
    # wide, rounded upright ears; speckled with the grain of an old photograph; stub legs
    fur, stripe, cream, grain = C('b89a70'), C('5a4430'), C('e8dcc0'), C('8a7458')
    rnd = __import__('random').Random(2107)
    gr = [(rnd.uniform(-0.6, 0.7), rnd.uniform(-0.3, 0.3)) for i in range(40)]
    if side:
        stubs(p, [(-0.36, 0.28), (0.18, 0.28)], [(-0.28, 0.26), (0.26, 0.26)], fur, (0.07, 0.09))
        p.part(tube([(-0.5, 0.0), (-0.72, 0.06), (-0.86, 0.12)], [0.07, 0.045, 0.02]), fur, rim=0.03)
        merged(p, [lambda e: ell(-0.1, 0.04, 0.44 - e, 0.18 - e, 0, 80), lambda e: ell(0.42, -0.04, 0.16 - e, 0.12 - e), lambda e: tube([(0.5, -0.02), (0.74, 0.04)], [0.09 - e, 0.05 - e])], fur,
               lambda d, p: [p.line([(x, -0.14), (x + 0.04, 0.06)], stripe, 18, d) for x in (-0.48, -0.38, -0.28, -0.18, -0.08)] + [p.line([(-0.4, 0.16), (0.3, 0.16)], cream, 40, d), p.line([(0.5, 0.06), (0.74, 0.08)], cream, 20, d)]
                            + [p.dot(x, y, 0.01, grain, d) for x, y in gr])
        p.part(ell(0.38, -0.18, 0.045, 0.07), fur, rim=0.03)
        p.line([(0.52, 0.04), (0.74, 0.06)], OL, 4)
        p.eye(0.5, -0.06, 0.018, OL, False)
        p.dot(0.75, 0.04, 0.02, stripe)
    else:
        stubs(p, [(-0.2, -0.3), (0.2, -0.3), (-0.2, 0.18), (0.2, 0.18)], [], fur, (0.08, 0.07))
        p.part(tube([(0, -0.5), (0, -0.7), (0, -0.86)], [0.07, 0.045, 0.02]), fur, rim=0.03)
        merged(p, [lambda e: ell(0, -0.08, 0.17 - e, 0.44 - e, 0, 80), lambda e: ell(0, 0.42, 0.12 - e, 0.14 - e), lambda e: tube([(0, 0.5), (0, 0.72)], [0.08 - e, 0.05 - e])], fur,
               lambda d, p: [p.line([(-0.17, y), (0.17, y + 0.03)], stripe, 18, d) for y in (-0.48, -0.38, -0.28, -0.18, -0.08)] + [p.dot(y * 0.25, x * 0.7, 0.01, grain, d) for x, y in gr])
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.34, 0.04, 0.06), fur, rim=0.03)
            p.eye(s * 0.06, 0.46, 0.016, OL, False)
make('Fish_Pit_SepiaWhale', sepia_thylacine, 0.55)

# ------------------------------------------------------------------ redesign 22 (9 Dec): the drowned grand hotel
def bellhop_raccoon(p, side):
    # a raccoon: grizzled grey, a black bandit's mask over the eyes, a pale muzzle, round ears edged white, a thick tail
    # ringed black, a red patch on the crown like a bellhop's pillbox cap; nimble black hands as stubs
    grey, mask, pale, ring, cap = C('9a968e'), C('1e1e20'), C('eeeae2'), C('3a3836'), C('d02a24')
    if side:
        tl = path(lambda u: (-0.42 - 0.34 * u, 0.0 + 0.12 * u), 10)
        p.part(tube(tl, taper(10, 0.1, 0.07)), grey, lambda d, p: [p.line([(x, -0.1 + (x + 0.42) * -0.35), (x - 0.03, 0.14 + (x + 0.42) * -0.35)], ring, 22, d) for x in (-0.5, -0.62, -0.74)], rim=0.04)
        stubs(p, [(-0.28, 0.26), (0.2, 0.26)], [(-0.2, 0.24), (0.28, 0.24)], ring, (0.06, 0.08))
        merged(p, [lambda e: ell(-0.04, 0.06, 0.38 - e, 0.22 - e, 0, 80), lambda e: ell(0.38, -0.06, 0.17 - e, 0.15 - e), lambda e: tube([(0.48, -0.02), (0.64, 0.02)], [0.08 - e, 0.035 - e])], grey,
               lambda d, p: [p.line([(0.34, -0.1), (0.52, -0.06)], mask, 50, d), p.line([(0.48, 0.02), (0.62, 0.03)], pale, 20, d)])
        p.part(ell(0.3, -0.22, 0.06, 0.06), grey, lambda d, p: p.line(ell(0.3, -0.22, 0.06, 0.06, 0, 16, 3.6, 5.8), pale, 6, d), rim=0.03)
        p.part(ell(0.38, -0.2, 0.07, 0.03), cap, rim=0.02)
        p.part(ell(0.46, -0.08, 0.09, 0.045, 0.15), mask, rim=0.01)
        p.eye(0.46, -0.08, 0.018, C('f0e8d0'))
        p.dot(0.65, 0.02, 0.022, mask)
    else:
        tl = path(lambda u: (0.04 * math.sin(u * 3), -0.42 - 0.36 * u), 10)
        p.part(tube(tl, taper(10, 0.1, 0.07)), grey, lambda d, p: [p.line([(-0.12, y), (0.12, y)], ring, 22, d) for y in (-0.52, -0.64, -0.76)], rim=0.04)
        stubs(p, [(-0.2, -0.24), (0.2, -0.24), (-0.2, 0.16), (0.2, 0.16)], [], ring, (0.07, 0.06))
        merged(p, [lambda e: ell(0, -0.06, 0.22 - e, 0.38 - e, 0, 80), lambda e: ell(0, 0.36, 0.17 - e, 0.15 - e), lambda e: tube([(0, 0.46), (0, 0.6)], [0.08 - e, 0.035 - e])], grey,
               lambda d, p: [p.line([(-0.15, 0.4), (0.15, 0.4)], mask, 50, d)])
        p.part(ell(0, 0.3, 0.08, 0.05), cap, rim=0.02)
        p.part(ell(0, 0.41, 0.15, 0.04), mask, rim=0.01)
        for s in (-1, 1):
            p.part(ell(s * 0.13, 0.26, 0.05, 0.05), grey, lambda d, p, s=s: p.dot(s * 0.13, 0.26, 0.025, pale, d), rim=0.03)
            p.eye(s * 0.07, 0.41, 0.016, C('f0e8d0'))
        p.dot(0, 0.61, 0.02, mask)
make('Fish_Pit_BellhopCrab', bellhop_raccoon, 0.55)

def room_service_pangolin(p, side):
    # a pangolin curled half up like a silver dome on a tray: overlapping silver-grey scales from head to the end of
    # its thick tail, a small pointed face peeping out, little dark eyes, a pale soft belly; stub claws
    scale, edge, belly, face = C('b8bcc4'), C('7a7e88'), C('e8dcd0'), C('c8b0a0')
    if side:
        stubs(p, [(-0.16, 0.3), (0.18, 0.3)], [(-0.08, 0.28), (0.26, 0.28)], face, (0.05, 0.06))
        p.part([(-0.42, 0.26), (0.42, 0.26), (0.46, 0.32), (-0.46, 0.32)], C('d8d8dc'), rim=0.03)
        dome = [(-0.44, 0.26)] + ell(-0.02, 0.26, 0.44, 0.46, 0, 60, math.pi, 2 * math.pi) + [(0.42, 0.26)]
        def deco(d, p):
            for row in range(5):
                r = 0.08 + row * 0.08
                for k in range(3 + row * 2):
                    a = math.pi + (k + 0.5) * math.pi / (3 + row * 2)
                    x, y = -0.02 + (0.44 - r * 0.9) * math.cos(a) * 1.0, 0.26 + (0.46 - r * 0.9) * math.sin(a)
                    p.line(ell(x, y, 0.05, 0.04, 0, 10, 0.0, math.pi), edge, 6, d)
            p.line(ell(-0.12, -0.02, 0.2, 0.12, 0, 14, 3.6, 4.6), C('f0f2f6'), 16, d)
        p.part(dome, scale, deco, rim=0.04)
        p.part(ell(0.42, 0.14, 0.1, 0.07, -0.2), face, rim=0.03)
        p.eye(0.44, 0.12, 0.014, OL, False)
        p.part(ell(0.46, -0.02, 0.05, 0.03), C('ffffff'), rim=0.02)
    else:
        tl = path(lambda u: (0.44 * math.cos(-1.2 - u * 2.6), 0.44 * math.sin(-1.2 - u * 2.6)), 20)
        p.part(tube(tl, taper(20, 0.14, 0.06)), scale, lambda d, p: [p.line([(x * 0.9, y * 0.9), (x * 1.1, y * 1.1)], edge, 6, d) for x, y in tl[::2]], rim=0.04)
        def deco(d, p):
            for ring_i in range(4):
                r = 0.1 + ring_i * 0.09
                for k in range(6 + ring_i * 4):
                    a = (k + 0.5 * (ring_i % 2)) * 2 * math.pi / (6 + ring_i * 4)
                    p.line(ell(r * math.cos(a), r * math.sin(a), 0.045, 0.045, a, 10, -0.9, 0.9), edge, 6, d)
            p.line(ell(-0.1, -0.1, 0.2, 0.2, 0, 14, 3.6, 4.6), C('f0f2f6'), 16, d)
        p.part(ell(0, 0, 0.44, 0.44, 0, 80), scale, deco, rim=0.04)
        p.part(ell(0, 0.44, 0.08, 0.07), face, rim=0.03)
        for s in (-1, 1): p.eye(s * 0.035, 0.44, 0.012, OL, False)
make('Fish_Pit_RoomServiceJelly', room_service_pangolin, 0.6)

def doorman_peacock(p, side):
    # a peacock standing at a door in its finery: a deep green and blue body braided with gold, a long train of
    # green-gold feathers with eyes in them held down behind like a greatcoat's tails, a little crest like a cap
    # badge, a white face mark; stub feet
    blue, green, gold, eyec, white = C('1a4aa8'), C('1e7a5a'), C('e0b030'), C('2a2a80'), C('f4f4f0')
    if side:
        p.part([(-0.2, 0.0), (-0.9, 0.24), (-0.86, 0.36), (-0.2, 0.2)], green,
               lambda d, p: [p.dot(x, 0.2 + (x + 0.2) * -0.2, 0.04, gold, d) for x in (-0.4, -0.55, -0.7, -0.82)] + [p.dot(x, 0.2 + (x + 0.2) * -0.2, 0.02, eyec, d) for x in (-0.4, -0.55, -0.7, -0.82)], rim=0.04)
        stubs(p, [(0.0, 0.36)], [(0.08, 0.35)], C('8a8a8a'), (0.04, 0.06))
        merged(p, [lambda e: ell(0.0, 0.1, 0.26 - e, 0.2 - e, 0.1, 80), lambda e: tube([(0.16, 0.0), (0.26, -0.24), (0.3, -0.38)], [0.09 - e, 0.07 - e, 0.07 - e])], blue,
               lambda d, p: [p.line([(-0.2, 0.0 + k * 0.08), (0.2, 0.04 + k * 0.08)], gold, 8, d) for k in range(3)] + [p.line([(-0.22, 0.06), (0.1, 0.24)], green, 50, d)])
        for k in range(4): p.line([(0.28, -0.42), (0.22 + k * 0.03, -0.56)], C('3a5ab8'), 4)
        for k in range(4): p.dot(0.22 + k * 0.03, -0.56, 0.02, blue)
        p.line([(0.3, -0.36), (0.36, -0.38)], white, 10)
        p.part([(0.36, -0.37), (0.46, -0.34), (0.36, -0.32)], C('8a8a8a'), rim=0.015)
        p.eye(0.32, -0.38, 0.014, C('1a1a1a'))
    else:
        p.part([(-0.1, -0.2), (-0.3, -0.86), (0.3, -0.86), (0.1, -0.2)], green,
               lambda d, p: [p.dot(x, y, 0.045, gold, d) for x in (-0.15, 0.0, 0.15) for y in (-0.45, -0.62, -0.78)] + [p.dot(x, y, 0.022, eyec, d) for x in (-0.15, 0.0, 0.15) for y in (-0.45, -0.62, -0.78)], rim=0.04)
        merged(p, [lambda e: ell(0, -0.02, 0.18 - e, 0.28 - e, 0, 80), lambda e: tube([(0, 0.2), (0, 0.44)], [0.08 - e, 0.06 - e])], blue,
               lambda d, p: [p.line([(-0.18, y), (0.18, y)], gold, 8, d) for y in (-0.12, 0.0, 0.12)])
        for k in range(5): p.line([(0, 0.46), (-0.08 + k * 0.04, 0.58)], C('3a5ab8'), 4)
        p.part([(-0.03, 0.48), (0, 0.56), (0.03, 0.48)], C('8a8a8a'), rim=0.015)
        for s in (-1, 1): p.eye(s * 0.05, 0.42, 0.012, C('1a1a1a'))
make('Fish_Pit_DoormanSnail', doorman_peacock, 0.55)

def sleepwalker_sifaka(p, side):
    # a sifaka: a white woolly lemur with a dark bare face and round orange faraway eyes, long arms held out in front
    # of it like a sleepwalker's as it goes sideways, a long white tail; stub feet
    white, face, eye, crown = C('f2f0ea'), C('2a2420'), C('f0a030'), C('c8a080')
    if side:
        p.part(tube([(-0.2, 0.2), (-0.5, 0.4), (-0.7, 0.36)], [0.06, 0.05, 0.04]), white, rim=0.04)
        stubs(p, [(-0.06, 0.48)], [(0.04, 0.46)], white, (0.08, 0.06))
        merged(p, [lambda e: ell(-0.04, 0.12, 0.2 - e, 0.32 - e, 0.1, 80), lambda e: ell(0.06, -0.32, 0.15 - e, 0.14 - e)], white,
               lambda d, p: p.dot(0.02, -0.4, 0.07, crown, d))
        for k, y in enumerate((-0.12, -0.04)):
            p.part(tube([(0.08, y), (0.36, y - 0.06), (0.62, y - 0.08)], [0.05, 0.045, 0.04]), white if k else dim(white, 0.08), rim=0.04)
            p.part(ell(0.64, y - 0.08, 0.04, 0.035), face, rim=0.02)
        p.part(ell(0.16, -0.3, 0.08, 0.08), face, rim=0.02)
        p.dot(0.18, -0.32, 0.03, eye); p.dot(0.19, -0.32, 0.012, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.3), (0.06, -0.56), (0.0, -0.8)], [0.06, 0.05, 0.04]), white, rim=0.04)
        stubs(p, [(-0.12, -0.3), (0.12, -0.3)], [], white, (0.07, 0.07))
        for s in (-1, 1):
            p.part(tube([(s * 0.12, 0.12), (s * 0.16, 0.4), (s * 0.12, 0.66)], [0.05, 0.045, 0.04]), white, rim=0.04)
            p.part(ell(s * 0.12, 0.7, 0.04, 0.04), face, rim=0.02)
        merged(p, [lambda e: ell(0, -0.04, 0.18 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.3, 0.14 - e, 0.14 - e)], white, lambda d, p: p.dot(0, 0.26, 0.07, crown, d))
        p.part(ell(0, 0.38, 0.08, 0.07), face, rim=0.02)
        for s in (-1, 1): p.dot(s * 0.035, 0.37, 0.025, eye)
make('Fish_Pit_SleepwalkerSquid', sleepwalker_sifaka, 0.6)

def chambermaid_magpie(p, side):
    # a magpie neat as a chambermaid: black head, breast and back like a black dress, white belly and shoulder patches
    # like an apron, wings and a long tail glossed blue-green; a gold-foil chocolate in its bill; stub feet
    black, white, gloss, foil = C('16161a'), C('f4f4f0'), C('2a5a6a'), C('e8c030')
    if side:
        p.part([(-0.3, 0.0), (-0.9, -0.08), (-0.9, 0.02), (-0.3, 0.1)], black, lambda d, p: p.line([(-0.36, 0.04), (-0.86, -0.04)], gloss, 16, d), rim=0.04)
        stubs(p, [(0.0, 0.26)], [(0.08, 0.25)], C('2a2a2e'), (0.04, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.32 - e, 0.18 - e, -0.1, 80), lambda e: ell(0.28, -0.12, 0.13 - e, 0.12 - e)], black,
               lambda d, p: [p.line([(-0.24, 0.14), (0.1, 0.16)], white, 50, d)])
        p.part(ell(-0.06, -0.02, 0.2, 0.1, -0.1), black, lambda d, p: [p.line([(-0.12, -0.04), (0.06, -0.06)], white, 30, d), p.line([(-0.24, 0.02), (-0.06, 0.04)], gloss, 14, d)], rim=0.04)
        p.part([(0.38, -0.15), (0.54, -0.12), (0.38, -0.08)], black, rim=0.02)
        p.part(ell(0.56, -0.1, 0.05, 0.035), foil, rim=0.02)
        p.eye(0.31, -0.14, 0.018, C('3a3a3a'))
    else:
        p.part([(-0.06, -0.3), (-0.08, -0.86), (0.08, -0.86), (0.06, -0.3)], black, lambda d, p: p.line([(0, -0.34), (0, -0.82)], gloss, 14, d), rim=0.04)
        merged(p, [lambda e: ell(0, -0.04, 0.18 - e, 0.32 - e, 0, 80), lambda e: ell(0, 0.3, 0.12 - e, 0.12 - e)], black)
        for s in (-1, 1): p.part(ell(s * 0.14, -0.06, 0.07, 0.24, s * 0.1), black, lambda d, p, s=s: [p.line([(s * 0.15, 0.1), (s * 0.15, -0.02)], white, 30, d), p.line([(s * 0.14, -0.06), (s * 0.13, -0.26)], gloss, 12, d)], rim=0.04)
        p.part([(-0.03, 0.4), (0, 0.52), (0.03, 0.4)], black, rim=0.02)
        p.part(ell(0, 0.55, 0.045, 0.035), foil, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.06, 0.33, 0.015, C('3a3a3a'))
make('Fish_Pit_ChambermaidCuttle', chambermaid_magpie, 0.55)

def do_not_disturb_cassowary(p, side):
    # a cassowary: a heavy shaggy black body like a coat of hair, a long bare neck bright blue, two red wattles
    # hanging like a sign on a door handle, a tall horny grey casque, a sharp beak, a fierce eye; great stub feet
    black, blue, red, casque, beak = C('16161a'), C('2a7ad8'), C('d82a2a'), C('8a8478'), C('2a2a2a')
    rnd = __import__('random').Random(2206)
    if side:
        stubs(p, [(-0.1, 0.42), (0.12, 0.42)], [(0.0, 0.4)], C('6a6a5a'), (0.08, 0.08))
        hair = [(rnd.uniform(-0.5, 0.2), rnd.uniform(-0.12, 0.3)) for i in range(40)]
        p.part(ell(-0.14, 0.1, 0.4, 0.3, -0.15, 80), black, lambda d, p: [p.line([(x, y), (x - 0.04, y + 0.1)], C('3a3a40'), 6, d) for x, y in hair], rim=0.04)
        p.part(tube([(0.12, -0.04), (0.26, -0.28), (0.3, -0.5)], [0.08, 0.06, 0.06]), blue, rim=0.03)
        p.part(ell(0.24, -0.06, 0.04, 0.09), red, rim=0.03)
        p.part(ell(0.3, -0.04, 0.035, 0.08), red, rim=0.03)
        p.part(ell(0.3, -0.52, 0.09, 0.07), blue, rim=0.03)
        p.part([(0.22, -0.56), (0.28, -0.76), (0.36, -0.58)], casque, rim=0.03)
        p.part([(0.36, -0.54), (0.52, -0.5), (0.36, -0.46)], beak, rim=0.02)
        p.eye(0.32, -0.54, 0.018, C('d8a020'))
    else:
        stubs(p, [(-0.14, 0.0), (0.14, 0.0)], [], C('6a6a5a'), (0.09, 0.09))
        hair = [(rnd.uniform(-0.28, 0.28), rnd.uniform(-0.5, 0.1)) for i in range(40)]
        p.part(ell(0, -0.14, 0.32, 0.42, 0, 80), black, lambda d, p: [p.line([(x, y), (x, y - 0.1)], C('3a3a40'), 6, d) for x, y in hair], rim=0.04)
        for s in (-1, 1): p.part(ell(s * 0.06, 0.22, 0.035, 0.07), red, rim=0.03)
        p.part(tube([(0, 0.2), (0, 0.5)], [0.07, 0.06]), blue, rim=0.03)
        p.part(ell(0, 0.54, 0.08, 0.08), blue, rim=0.03)
        p.part(ell(0, 0.52, 0.035, 0.09), casque, rim=0.03)
        p.part([(-0.03, 0.6), (0, 0.72), (0.03, 0.6)], beak, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.06, 0.56, 0.016, C('d8a020'))
make('Fish_Pit_DoNotDisturbShark', do_not_disturb_cassowary, 0.55)

def honeymoon_axolotl(p, side):
    # an axolotl grown vast: soft satin pink, a broad flat head with a wide contented smile and little dark eyes, three
    # feathery deep-pink gill frills each side like a bride's corsage, a fin along the back to the tail; stub legs
    pink, frill, fin, cheek = C('f6c4cc'), C('e0607a'), C('fadce0'), C('f0a8b4')
    if side:
        p.part([(-0.3, -0.1), (-0.8, -0.04), (-0.86, 0.04), (-0.3, 0.1)], fin, rim=0.03)
        stubs(p, [(-0.24, 0.22), (0.18, 0.22)], [(-0.16, 0.2), (0.26, 0.2)], pink, (0.05, 0.07), [0.4, 0.4, 0.4, 0.4])
        for k in range(3):
            a = -0.9 - k * 0.4
            x0, y0 = 0.22, -0.1 + k * 0.06
            p.line([(x0, y0), (x0 + 0.24 * math.cos(a) - 0.04, y0 + 0.24 * math.sin(a))], frill, 22)
            for j in range(4):
                t = 0.3 + j * 0.2
                bx, by = x0 + t * 0.24 * math.cos(a) - 0.01 * j, y0 + t * 0.24 * math.sin(a)
                p.line([(bx, by), (bx - 0.06, by - 0.02)], frill, 10)
        merged(p, [lambda e: ell(-0.12, 0.04, 0.42 - e, 0.17 - e, 0, 80), lambda e: ell(0.34, 0.0, 0.2 - e, 0.16 - e)], pink,
               lambda d, p: [p.dot(0.4, 0.06, 0.04, cheek, d)])
        p.line(path(lambda u: (0.4 + 0.12 * u, 0.06 + 0.02 * math.sin(u * math.pi)), 8), C('8a4050'), 4)
        p.eye(0.42, -0.04, 0.018, OL, False)
    else:
        p.part([(-0.06, -0.4), (0, -0.88), (0.06, -0.4)], fin, rim=0.03)
        stubs(p, [(-0.2, -0.24), (0.2, -0.24), (-0.2, 0.14), (0.2, 0.14)], [], pink, (0.08, 0.05), [-0.4, 0.4, 0.4, -0.4])
        for s in (-1, 1):
            for k in range(3):
                a = math.pi / 2 - s * (0.9 + k * 0.4)
                x0, y0 = s * 0.18, 0.34 - k * 0.05
                p.line([(x0, y0), (x0 + 0.26 * math.cos(a), y0 + 0.26 * math.sin(a))], frill, 22)
        merged(p, [lambda e: ell(0, -0.08, 0.17 - e, 0.42 - e, 0, 80), lambda e: ell(0, 0.36, 0.22 - e, 0.16 - e)], pink)
        p.line(path(lambda u: (-0.12 + 0.24 * u, 0.48 + 0.03 * math.sin(u * math.pi)), 8), C('8a4050'), 4)
        for s in (-1, 1): p.eye(s * 0.12, 0.4, 0.016, OL, False)
make('Fish_Pit_HoneymoonWhale', honeymoon_axolotl, 0.55)

# ------------------------------------------------------------------ redesign 23 (9 Dec): the drowned roller rink
def roller_stoat(p, side):
    # a stoat: long, low and slinky, cherry red with a white front like a skating dress, a black tip to its tail like
    # a pompom, small round ears, a quick bright eye; little stub legs, so low it seems on wheels
    red, white, black = C('c42a34'), C('f6f2ee'), C('1a1a1e')
    if side:
        p.part(tube([(-0.44, 0.06), (-0.62, 0.0), (-0.74, -0.06)], [0.05, 0.045, 0.04]), red, rim=0.03)
        p.part(ell(-0.78, -0.08, 0.07, 0.06), black, rim=0.03)
        stubs(p, [(-0.32, 0.16), (0.22, 0.16)], [(-0.24, 0.15), (0.3, 0.15)], red, (0.05, 0.05))
        merged(p, [lambda e: ell(-0.06, 0.06, 0.42 - e, 0.11 - e, 0, 80), lambda e: ell(0.4, -0.02, 0.13 - e, 0.1 - e), lambda e: tube([(0.48, 0.0), (0.6, 0.03)], [0.06 - e, 0.03 - e])], red)
        p.part(ell(0.12, 0.12, 0.3, 0.05, 0.03), white, rim=0.01)
        p.part(ell(0.46, 0.06, 0.1, 0.04, 0.1), white, rim=0.01)
        p.part(ell(0.34, -0.12, 0.045, 0.045), red, lambda d, p: p.dot(0.34, -0.12, 0.02, white, d), rim=0.03)
        p.eye(0.44, -0.04, 0.018, C('1a1a1a'))
        p.dot(0.61, 0.03, 0.018, black)
    else:
        p.part(tube([(0, -0.46), (0.06, -0.64), (0.02, -0.76)], [0.05, 0.045, 0.04]), red, rim=0.03)
        p.part(ell(0.02, -0.8, 0.06, 0.07), black, rim=0.03)
        stubs(p, [(-0.12, -0.3), (0.12, -0.3), (-0.12, 0.2), (0.12, 0.2)], [], red, (0.06, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.12 - e, 0.44 - e, 0, 80), lambda e: ell(0, 0.42, 0.1 - e, 0.12 - e), lambda e: tube([(0, 0.5), (0, 0.6)], [0.06 - e, 0.03 - e])], red)
        for s in (-1, 1):
            p.part(ell(s * 0.09, 0.36, 0.04, 0.04), red, lambda d, p, s=s: p.dot(s * 0.09, 0.36, 0.018, white, d), rim=0.03)
            p.eye(s * 0.05, 0.46, 0.014, C('1a1a1a'))
        p.dot(0, 0.61, 0.016, black)
make('Fish_Pit_RollerCrab', roller_stoat, 0.55)

def disco_ball_dragonfly(p, side):
    # a dragonfly: four long wings scaled in tiny silver mirrors, a body like a string of glass beads in blue and
    # silver, big round shining eyes; seen hovering
    wing, mirror, bead, bead2, eyec = C('c8d4e0', 215), C('ffffff'), C('3a8ad8'), C('d0dce8'), C('2a5ab0')
    rnd = __import__('random').Random(2302)
    def wingdeco(cx, cy, rx, ry, a):
        def d_(d, p):
            for i in range(14):
                u, v = rnd.uniform(-0.8, 0.8), rnd.uniform(-0.6, 0.6)
                x, y = cx + rx * u * math.cos(a) - ry * v * math.sin(a), cy + rx * u * math.sin(a) + ry * v * math.cos(a)
                p.dot(x, y, 0.018, mirror, d)
        return d_
    if side:
        for k, (dx, a) in enumerate(((0.06, -0.5), (-0.1, -0.35))):
            cx, cy = dx - 0.02, -0.24
            p.part(ell(cx, cy, 0.34, 0.08, a + 1.2), wing, wingdeco(cx, cy, 0.34, 0.08, a + 1.2), rim=0.03)
        pts = [(0.3 - i * 0.1, 0.02 + i * 0.012) for i in range(10)]
        for i, (x, y) in enumerate(pts):
            p.part(ell(x, y, 0.055 if i < 2 else 0.04, 0.05 if i < 2 else 0.035), bead if i % 2 else bead2, rim=0.02)
        p.part(ell(0.4, 0.0, 0.08, 0.08), eyec, lambda d, p: p.dot(0.38, -0.03, 0.025, mirror, d), rim=0.03)
        stubs(p, [(0.26, 0.08)], [(0.2, 0.08)], C('2a2a3a'), (0.025, 0.04))
    else:
        for s in (-1, 1):
            for k, (y, a) in enumerate(((0.12, 0.15), (-0.06, -0.15))):
                cx, cy = s * 0.4, y
                p.part(ell(cx, cy, 0.38, 0.08, s * a), wing, wingdeco(cx, cy, 0.38, 0.08, s * a), rim=0.03)
        for i in range(10):
            y = 0.18 - i * 0.09
            p.part(ell(0, y, 0.055 if i < 2 else 0.04, 0.05 if i < 2 else 0.04), bead if i % 2 else bead2, rim=0.02)
        for s in (-1, 1): p.part(ell(s * 0.06, 0.3, 0.06, 0.06), eyec, lambda d, p, s=s: p.dot(s * 0.05, 0.32, 0.02, mirror, d), rim=0.03)
make('Fish_Pit_DiscoBallJelly', disco_ball_dragonfly, 0.6)

def organist_lyrebird(p, side):
    # a lyrebird: a plain brown hen-sized bird with a tail that is not plain at all, two long curved outer plumes
    # banded rust and a fan of lacy silver-white plumes between them spread over its back like organ pipes; stub feet
    brown, pale, lyre, band, lace = C('7a5a3e'), C('c8b090'), C('a0602e'), C('e8d8b8'), C('f0f0ec')
    if side:
        for k in range(7):
            x = -0.36 + k * 0.06
            p.line([(-0.18, 0.06), (x, -0.62 + abs(k - 3) * 0.05)], lace, 14)
        for s in (-1, 1):
            pts = path(lambda u: (-0.2 + s * 0.06 - 0.24 * math.sin(u * 2.4) * (1 if s < 0 else 0.5), 0.06 - 0.74 * u), 14)
            p.part(tube(pts, taper(14, 0.04, 0.03)), lyre, lambda d, p, pts=pts: [p.dot(x, y, 0.02, band, d) for x, y in pts[2::3]], rim=0.03)
        stubs(p, [(0.02, 0.36)], [(0.1, 0.35)], C('5a4a3a'), (0.04, 0.06))
        merged(p, [lambda e: ell(0.0, 0.12, 0.24 - e, 0.2 - e, 0.2, 80), lambda e: ell(0.24, -0.1, 0.1 - e, 0.1 - e)], brown,
               lambda d, p: p.line([(-0.12, 0.2), (0.14, 0.22)], pale, 30, d))
        p.part([(0.32, -0.12), (0.44, -0.08), (0.32, -0.06)], C('3a2a20'), rim=0.015)
        p.eye(0.27, -0.12, 0.016, C('1a1a1a'))
    else:
        for k in range(9):
            a = math.pi / 2 + (k - 4) * 0.16
            p.line([(0, -0.1), (0.62 * math.cos(a), -0.1 - 0.62 * math.sin(a))], lace, 14)
        for s in (-1, 1):
            pts = path(lambda u: (s * (0.06 + 0.3 * math.sin(u * 2.6)), -0.1 - 0.72 * u), 14)
            p.part(tube(pts, taper(14, 0.04, 0.03)), lyre, lambda d, p, pts=pts: [p.dot(x, y, 0.02, band, d) for x, y in pts[2::3]], rim=0.03)
        merged(p, [lambda e: ell(0, 0.04, 0.17 - e, 0.24 - e, 0, 80), lambda e: ell(0, 0.3, 0.1 - e, 0.1 - e)], brown)
        p.part([(-0.03, 0.38), (0, 0.48), (0.03, 0.38)], C('3a2a20'), rim=0.015)
        for s in (-1, 1): p.eye(s * 0.05, 0.32, 0.014, C('1a1a1a'))
make('Fish_Pit_OrganistSnail', organist_lyrebird, 0.55)

def couples_skate_sugar_glider(p, side):
    # a sugar glider: a little lilac-grey marsupial, a dark stripe from nose to tail, huge round dark eyes, round pink
    # ears, a pale belly, the gliding skin spread between wrist and ankle like a skating skirt, a long bushy tail with a
    # dark end; stub feet at the corners of the skin
    grey, skin, stripe, belly, ear = C('a49ab4'), C('b8aec8'), C('3a3448'), C('f0ece8'), C('e8b8c4')
    if side:
        p.part(tube([(-0.3, 0.04), (-0.56, 0.1), (-0.8, 0.06)], [0.06, 0.07, 0.05]), grey, lambda d, p: p.line([(-0.68, 0.08), (-0.8, 0.06)], stripe, 50, d), rim=0.03)
        p.part([(-0.32, 0.06), (0.24, 0.02), (0.22, 0.16), (-0.3, 0.22)], skin, rim=0.03)
        stubs(p, [(-0.3, 0.22), (0.22, 0.16)], [], grey, (0.04, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.28 - e, 0.12 - e, 0, 80), lambda e: ell(0.3, -0.04, 0.13 - e, 0.11 - e)], grey,
               lambda d, p: [p.line([(-0.3, -0.06), (0.38, -0.12)], stripe, 24, d), p.line([(-0.2, 0.12), (0.12, 0.12)], belly, 24, d)])
        p.part(ell(0.24, -0.16, 0.05, 0.07, -0.3), ear, rim=0.03)
        p.part(ell(0.34, -0.06, 0.05, 0.05), C('101014'), lambda d, p: p.dot(0.33, -0.08, 0.015, C('ffffff'), d), rim=0.02)
        p.dot(0.43, -0.01, 0.016, C('e08090'))
    else:
        p.part(tube([(0, -0.24), (0.06, -0.5), (0.0, -0.8)], [0.06, 0.07, 0.05]), grey, lambda d, p: p.line([(0.03, -0.66), (0, -0.8)], stripe, 50, d), rim=0.03)
        p.part([(-0.14, 0.2), (-0.5, 0.18), (-0.46, -0.24), (-0.14, -0.2), (0.14, -0.2), (0.46, -0.24), (0.5, 0.18), (0.14, 0.2)], skin, rim=0.03)
        stubs(p, [(-0.5, 0.18), (0.5, 0.18), (-0.46, -0.24), (0.46, -0.24)], [], grey, (0.045, 0.045))
        merged(p, [lambda e: ell(0, -0.02, 0.15 - e, 0.28 - e, 0, 80), lambda e: ell(0, 0.3, 0.13 - e, 0.12 - e)], grey,
               lambda d, p: p.line([(0, -0.28), (0, 0.4)], stripe, 24, d))
        for s in (-1, 1):
            p.part(ell(s * 0.13, 0.34, 0.06, 0.05), ear, rim=0.03)
            p.part(ell(s * 0.06, 0.36, 0.045, 0.045), C('101014'), lambda d, p, s=s: p.dot(s * 0.055, 0.375, 0.014, C('ffffff'), d), rim=0.02)
        p.dot(0, 0.42, 0.016, C('e08090'))
make('Fish_Pit_CouplesSkateSquid', couples_skate_sugar_glider, 0.55)

def skate_key_cricket(p, side):
    # a cricket: steel grey banded in silver like an old skate key, folded wings over the back, two long thin feelers,
    # a round head with shining eyes, two tail prongs, a key-bow shape on its back; stub legs
    steel, silver, dark = C('6a7480'), C('c8d0d8'), C('9aa4b0')
    if side:
        p.line(path(lambda u: (0.36 + 0.4 * u, -0.06 - 0.36 * math.sin(u * 1.6)), 10), dark, 14)
        p.line(path(lambda u: (0.36 + 0.3 * u, -0.04 - 0.24 * math.sin(u * 1.8)), 10), dark, 14)
        for x in (-0.46, -0.44): p.line([(x + 0.04, 0.02), (x - 0.18, -0.02 + (x + 0.46) * 3)], dark, 16)
        stubs(p, [(-0.14, 0.16), (0.08, 0.16), (0.24, 0.14)], [(-0.06, 0.15), (0.16, 0.15)], steel, (0.04, 0.05))
        p.part(ell(-0.22, 0.12, 0.16, 0.06, 0.4), steel, rim=0.03)
        merged(p, [lambda e: ell(-0.06, 0.02, 0.4 - e, 0.12 - e, 0, 80), lambda e: ell(0.32, -0.02, 0.1 - e, 0.11 - e)], steel,
               lambda d, p: [p.line([(x, -0.1), (x + 0.02, 0.12)], silver, 18, d) for x in (-0.3, -0.16, -0.02, 0.12)])
        p.part(ell(-0.08, -0.06, 0.36, 0.06, -0.02), dim(steel, 0.12), lambda d, p: p.line([(-0.4, -0.06), (0.24, -0.08)], silver, 6, d), rim=0.03)
        p.part(ell(-0.04, 0.12, 0.2, 0.07, 0.25), steel, lambda d, p: p.line([(-0.2, 0.08), (0.12, 0.16)], silver, 14, d), rim=0.03)
        p.eye(0.36, -0.04, 0.026, C('d8e0e8'))
    else:
        for s in (-1, 1):
            p.line(path(lambda u: (s * (0.06 + 0.3 * u), 0.46 + 0.36 * math.sin(u * 1.4)), 10), dark, 14)
            p.line([(s * 0.04, -0.4), (s * 0.12, -0.66)], dark, 16)
        stubs(p, [(-0.14, -0.2), (0.14, -0.2), (-0.14, 0.0), (0.14, 0.0), (-0.14, 0.2), (0.14, 0.2)], [], steel, (0.06, 0.04))
        merged(p, [lambda e: ell(0, -0.04, 0.13 - e, 0.38 - e, 0, 80), lambda e: ell(0, 0.38, 0.11 - e, 0.1 - e)], steel)
        p.part([(-0.13, 0.22), (0.13, 0.22), (0.06, -0.42), (-0.06, -0.42)], dim(steel, 0.12),
               lambda d, p: [p.line([(-0.12, y), (0.12, y)], silver, 18, d) for y in (0.12, -0.02, -0.16, -0.3)] + [p.line([(0, 0.2), (0, -0.4)], silver, 5, d)], rim=0.03)
        for s in (-1, 1): p.eye(s * 0.07, 0.42, 0.02, C('d8e0e8'))
make('Fish_Pit_SkateKeyCuttle', skate_key_cricket, 0.55)

def speed_skate_wolf(p, side):
    # a wolf, long and lean and low, black all over, yellow eyes, yellow tips to its pointed ears and its long tail like
    # the trim on a racing suit, a yellow stripe down its flank; stub legs stretched as it runs
    black, yellow, sheen = C('16161c'), C('f0c818'), C('3a3a48')
    if side:
        p.part(tube([(-0.46, -0.04), (-0.68, -0.02), (-0.86, 0.02)], [0.07, 0.06, 0.035]), black, lambda d, p: p.line([(-0.76, 0.0), (-0.86, 0.02)], yellow, 40, d), rim=0.03)
        stubs(p, [(-0.36, 0.2), (0.2, 0.2)], [(-0.26, 0.19), (0.3, 0.18)], black, (0.06, 0.06), [0.5, -0.5, 0.5, -0.5])
        merged(p, [lambda e: ell(-0.1, 0.02, 0.42 - e, 0.15 - e, 0, 80), lambda e: ell(0.38, -0.06, 0.13 - e, 0.11 - e), lambda e: tube([(0.46, -0.04), (0.68, 0.0)], [0.08 - e, 0.04 - e])], black,
               lambda d, p: [p.line([(-0.4, -0.06), (0.24, -0.1)], sheen, 30, d)])
        p.line([(-0.44, 0.06), (0.22, 0.02)], yellow, 10)
        p.part([(0.28, -0.12), (0.32, -0.3), (0.4, -0.14)], sheen, rim=0.02)
        p.dot(0.33, -0.24, 0.022, yellow)
        p.eye(0.44, -0.09, 0.02, yellow)
        p.dot(0.69, 0.0, 0.02, C('000000'))
    else:
        p.part(tube([(0, -0.46), (0.04, -0.66), (0, -0.86)], [0.07, 0.06, 0.035]), black, rim=0.03)
        p.dot(0, -0.84, 0.035, yellow)
        stubs(p, [(-0.14, -0.3), (0.14, -0.3), (-0.14, 0.18), (0.14, 0.18)], [], black, (0.06, 0.06))
        merged(p, [lambda e: ell(0, -0.06, 0.15 - e, 0.44 - e, 0, 80), lambda e: ell(0, 0.4, 0.12 - e, 0.13 - e), lambda e: tube([(0, 0.48), (0, 0.68)], [0.08 - e, 0.04 - e])], black,
               lambda d, p: p.line([(0, -0.44), (0, 0.3)], sheen, 30, d))
        for s in (-1, 1):
            p.line([(s * 0.12, -0.4), (s * 0.13, 0.26)], yellow, 8)
            p.part([(s * 0.05, 0.36), (s * 0.13, 0.24), (s * 0.12, 0.4)], sheen, rim=0.02)
            p.dot(s * 0.125, 0.27, 0.022, yellow)
            p.eye(s * 0.055, 0.46, 0.016, yellow)
        p.dot(0, 0.69, 0.018, C('000000'))
make('Fish_Pit_SpeedSkateShark', speed_skate_wolf, 0.55)

def mirrorball_arapaima(p, side):
    # an arapaima: a long heavy river giant, olive-silver in front, great round scales each a little mirror rimmed in
    # red toward the tail, a flat bony head with an upturned mouth, dorsal and anal fins set far back by the tail
    silver, rim_, red, mirror, olive = C('a8b4b8'), C('c83a30'), C('b83028'), C('ffffff'), C('6a7a60')
    if side:
        p.part([(-0.38, -0.16), (-0.6, -0.22), (-0.66, -0.12)], olive, rim=0.03)
        p.part([(-0.38, 0.16), (-0.6, 0.22), (-0.66, 0.12)], olive, rim=0.03)
        p.part([(-0.62, 0.0), (-0.86, -0.18), (-0.86, 0.18)], red, rim=0.03)
        def deco(d, p):
            for i in range(9):
                for j in range(3):
                    x, y = 0.24 - i * 0.1, -0.1 + j * 0.1
                    if abs(y) > 0.16 - max(0, -x - 0.3) * 0.3: continue
                    p.dot(x, y, 0.04, red if x < -0.3 else C('d8dee0'), d)
                    p.dot(x + 0.01, y - 0.01, 0.022, mirror, d)
            p.line([(0.3, 0.12), (0.58, 0.06)], C('e8ecee'), 20, d)
        p.part(ell(0.0, 0.0, 0.64, 0.17, 0, 100), silver, deco, rim=0.04)
        p.part(ell(0.5, -0.01, 0.15, 0.11), C('8a9a88'), lambda d, p: p.line([(0.4, 0.06), (0.62, 0.02)], C('c8d0cc'), 20, d), rim=0.03)
        p.line([(0.58, 0.02), (0.66, -0.04)], OL, 5)
        p.eye(0.54, -0.06, 0.02, C('e8e0b0'))
    else:
        p.part([(0, -0.6), (-0.18, -0.86), (0.18, -0.86)], red, rim=0.03)
        def deco(d, p):
            for i in range(10):
                for s in (-1, 0, 1):
                    y = 0.3 - i * 0.1
                    x = s * 0.09
                    p.dot(x, y, 0.04, red if y < -0.3 else C('d8dee0'), d)
                    p.dot(x, y + 0.01, 0.022, mirror, d)
        p.part(ell(0, -0.02, 0.16, 0.64, 0, 100), silver, deco, rim=0.04)
        p.part(ell(0, 0.52, 0.12, 0.14), C('8a9a88'), rim=0.03)
        for s in (-1, 1):
            p.part([(s * 0.14, 0.24), (s * 0.3, 0.12), (s * 0.14, 0.14)], olive, rim=0.03)
            p.eye(s * 0.08, 0.54, 0.016, C('e8e0b0'))
make('Fish_Pit_MirrorballWhale', mirrorball_arapaima, 0.55)

# ------------------------------------------------------------------ redesign 24 (9 Dec): the drowned ice-cream parlour
def sundae_guinea_pig(p, side):
    # a guinea pig round as a scoop, patched strawberry pink, cream and chocolate brown like a sundae, a tuft of
    # cherry-red hair on its crown like the cherry on the top, little petal ears, no tail; tiny stub feet
    cream, pink, choc, cherry = C('f4ead8'), C('f0a0b0'), C('6a3a24'), C('d8202c')
    if side:
        stubs(p, [(-0.2, 0.26), (0.16, 0.26)], [(-0.12, 0.25), (0.24, 0.25)], C('e0b8a8'), (0.045, 0.045))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.36 - e, 0.24 - e, 0, 80), lambda e: ell(0.28, 0.0, 0.16 - e, 0.15 - e)], cream,
               lambda d, p: [p.dot(-0.24, 0.0, 0.15, choc, d), p.dot(0.0, -0.06, 0.13, pink, d), p.dot(-0.06, 0.14, 0.09, pink, d)])
        p.part(ell(0.22, -0.13, 0.05, 0.035, -0.4), C('e0a0a8'), rim=0.02)
        for k in range(5): p.line([(0.3, -0.13), (0.24 + k * 0.03, -0.24)], cherry, 14)
        p.dot(0.3, -0.2, 0.04, cherry)
        p.eye(0.34, -0.04, 0.02, C('1a1a1a'))
        p.dot(0.44, 0.02, 0.016, C('c87080'))
    else:
        stubs(p, [(-0.2, -0.2), (0.2, -0.2), (-0.2, 0.16), (0.2, 0.16)], [], C('e0b8a8'), (0.045, 0.045))
        merged(p, [lambda e: ell(0, -0.04, 0.24 - e, 0.34 - e, 0, 80), lambda e: ell(0, 0.28, 0.15 - e, 0.15 - e)], cream,
               lambda d, p: [p.dot(0.0, -0.22, 0.15, choc, d), p.dot(-0.08, 0.02, 0.12, pink, d), p.dot(0.1, 0.06, 0.09, pink, d)])
        for s in (-1, 1):
            p.part(ell(s * 0.13, 0.3, 0.05, 0.035, s * 0.5), C('e0a0a8'), rim=0.02)
            p.eye(s * 0.08, 0.36, 0.016, C('1a1a1a'))
        for k in range(5): p.line([(0, 0.24), (-0.06 + k * 0.03, 0.14)], cherry, 14)
        p.dot(0, 0.2, 0.045, cherry)
make('Fish_Pit_SundaeCrab', sundae_guinea_pig, 0.6)

def wafer_sea_pen(p, side):
    # a sea pen: a feather of crisp gold leaves ribbed criss-cross like a wafer, on a bare pale stalk ending in a
    # bulb; drifting, so drawn lying along its length
    gold, rib, stalk, bulb = C('e0b460'), C('a87830'), C('f0e0c0'), C('d8c098')
    def leaves(along, across):
        for k in range(8):
            t = 0.1 + k * 0.08
            for s in (-1, 1):
                pts = [along(t, 0.02 * s), along(t + 0.1, 0.24 * s), along(t + 0.02, 0.3 * s), along(t - 0.06, 0.06 * s)]
                p.part(pts, gold, lambda d, p, t=t, s=s: [p.line([along(t + 0.02 * j, 0.04 * s), along(t + 0.06 + 0.02 * j, 0.26 * s)], rib, 5, d) for j in range(3)] + [p.line([along(t - 0.03, (0.08 + 0.07 * j) * s), along(t + 0.08, (0.1 + 0.07 * j) * s)], rib, 5, d) for j in range(3)], rim=0.02)
    if side:
        along = lambda t, w: (-0.8 + t * 1.4, w * 0.9)
    else:
        along = lambda t, w: (w * 0.9, -0.8 + t * 1.4)
    p.part(tube([along(0.0, 0), along(0.3, 0), along(1.0, 0)], [0.05, 0.04, 0.03]), stalk, rim=0.03)
    p.part(ell(along(0.0, 0)[0], along(0.0, 0)[1], 0.08, 0.08), bulb, rim=0.03)
    leaves(along, None)
make('Fish_Pit_WaferJelly', wafer_sea_pen, 0.6)

def sprinkle_starling(p, side):
    # a starling: glossy black with a purple-green sheen, every feather tipped in pink, yellow, blue and white like
    # hundreds and thousands, a sharp yellow bill, a short square tail; stub feet
    black, sheen, bill = C('1a1a22'), C('3a2a5a'), C('f0c830')
    cols = [C('f080a8'), C('f8e050'), C('60b0f0'), C('ffffff'), C('70d070')]
    rnd = __import__('random').Random(2403)
    if side:
        p.part([(-0.26, 0.0), (-0.6, -0.02), (-0.6, 0.08), (-0.26, 0.1)], black, rim=0.03)
        stubs(p, [(0.0, 0.26)], [(0.08, 0.25)], C('c87868'), (0.035, 0.05))
        sp = [(rnd.uniform(-0.3, 0.3), rnd.uniform(-0.12, 0.16)) for i in range(40)]
        merged(p, [lambda e: ell(-0.02, 0.04, 0.3 - e, 0.17 - e, -0.05, 80), lambda e: ell(0.26, -0.1, 0.12 - e, 0.11 - e)], black,
               lambda d, p: [p.line([(-0.2, -0.04), (0.2, -0.1)], sheen, 30, d)])
        for i, (x, y) in enumerate(sp): p.dot(x, y, 0.016, cols[i % 5])
        for i in range(10): p.dot(rnd.uniform(0.18, 0.34), rnd.uniform(-0.18, -0.04), 0.012, cols[i % 5])
        p.part([(0.34, -0.13), (0.52, -0.1), (0.34, -0.07)], bill, rim=0.015)
        p.eye(0.28, -0.12, 0.016, C('2a2a2a'))
    else:
        p.part([(-0.08, -0.26), (-0.1, -0.58), (0.1, -0.58), (0.08, -0.26)], black, rim=0.03)
        merged(p, [lambda e: ell(0, -0.02, 0.17 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.28, 0.11 - e, 0.11 - e)], black,
               lambda d, p: p.line([(0, -0.24), (0, 0.2)], sheen, 30, d))
        for i in range(44): p.dot(rnd.uniform(-0.14, 0.14), rnd.uniform(-0.28, 0.3), 0.016, cols[i % 5])
        p.part([(-0.03, 0.37), (0, 0.5), (0.03, 0.37)], bill, rim=0.015)
        for s in (-1, 1): p.eye(s * 0.055, 0.3, 0.014, C('2a2a2a'))
make('Fish_Pit_SprinkleSnail', sprinkle_starling, 0.55)

def brain_freeze_arctic_fox(p, side):
    # an arctic fox: small, round and white as a scoop of vanilla, thick fur, short rounded ears, a short muzzle, a
    # great bushy tail, pale ice-blue eyes, a black nose; frost on its fur; stub legs
    white, shade, ice, frost = C('f6f8fa'), C('c8d8e4'), C('70d0f0'), C('a8e0f4')
    if side:
        p.part(tube([(-0.32, 0.04), (-0.56, 0.0), (-0.74, -0.08)], [0.1, 0.13, 0.08]), white, lambda d, p: p.line([(-0.5, 0.06), (-0.72, -0.02)], shade, 24, d), rim=0.04)
        stubs(p, [(-0.2, 0.26), (0.16, 0.26)], [(-0.12, 0.25), (0.24, 0.25)], white, (0.05, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.06, 0.32 - e, 0.2 - e, 0, 80), lambda e: ell(0.3, -0.04, 0.16 - e, 0.15 - e), lambda e: tube([(0.4, 0.0), (0.54, 0.03)], [0.08 - e, 0.04 - e])], white,
               lambda d, p: [p.line([(-0.3, 0.2), (0.14, 0.22)], shade, 24, d)])
        p.part(ell(0.24, -0.19, 0.05, 0.05), white, lambda d, p: p.dot(0.24, -0.19, 0.022, shade, d), rim=0.03)
        p.part(ell(0.38, -0.06, 0.035, 0.03), ice, rim=0.015)
        p.dot(0.39, -0.06, 0.014, C('1a2a3a'))
        p.dot(0.55, 0.03, 0.02, C('1a1a1a'))
        for x, y in ((-0.2, -0.12), (0.0, -0.14), (0.12, -0.1), (-0.6, -0.1)): p.dot(x, y, 0.018, frost)
    else:
        p.part(tube([(0, -0.3), (0.06, -0.54), (0.0, -0.76)], [0.1, 0.13, 0.08]), white, lambda d, p: p.line([(0.03, -0.5), (0, -0.74)], shade, 24, d), rim=0.04)
        stubs(p, [(-0.18, -0.2), (0.18, -0.2), (-0.18, 0.12), (0.18, 0.12)], [], white, (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.2 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.3, 0.16 - e, 0.15 - e), lambda e: tube([(0, 0.4), (0, 0.52)], [0.08 - e, 0.04 - e])], white)
        for s in (-1, 1):
            p.part(ell(s * 0.12, 0.34, 0.05, 0.05), white, lambda d, p, s=s: p.dot(s * 0.12, 0.34, 0.022, shade, d), rim=0.03)
            p.part(ell(s * 0.06, 0.4, 0.03, 0.03), ice, rim=0.015)
            p.dot(s * 0.06, 0.4, 0.012, C('1a2a3a'))
        p.dot(0, 0.53, 0.02, C('1a1a1a'))
        for x, y in ((-0.1, -0.1), (0.08, 0.06), (0.1, -0.2)): p.dot(x, y, 0.018, frost)
make('Fish_Pit_BrainFreezeSquid', brain_freeze_arctic_fox, 0.55)

def scoop_beaver(p, side):
    # a beaver: sleek chocolate brown, a blunt head with big orange front teeth and small round ears, a broad flat tail
    # silver-grey and scaled like the bowl of an ice-cream scoop; stub feet
    brown, dark, tailc, scale, teeth = C('6a3e24'), C('4a2a18'), C('9aa0a8'), C('6a7078'), C('f08a20')
    if side:
        p.part(ell(-0.58, 0.14, 0.2, 0.06, -0.15), tailc, lambda d, p: [p.line([(x, 0.08 + (x + 0.58) * 0.15), (x, 0.2 + (x + 0.58) * 0.15)], scale, 6, d) for x in (-0.7, -0.62, -0.54, -0.46)], rim=0.03)
        stubs(p, [(-0.2, 0.28), (0.18, 0.28)], [(-0.12, 0.27), (0.26, 0.27)], dark, (0.05, 0.05))
        merged(p, [lambda e: ell(-0.06, 0.06, 0.34 - e, 0.22 - e, 0, 80), lambda e: ell(0.3, -0.02, 0.15 - e, 0.14 - e)], brown,
               lambda d, p: [p.line([(-0.3, -0.08), (0.1, -0.12)], C('8a5a3a'), 24, d)])
        p.part(ell(0.24, -0.15, 0.035, 0.035), dark, rim=0.02)
        p.part([(0.38, 0.06), (0.42, 0.06), (0.42, 0.14), (0.38, 0.14)], teeth, rim=0.012)
        p.eye(0.34, -0.06, 0.016, C('1a1a1a'))
        p.dot(0.45, -0.01, 0.022, C('1a1a1a'))
    else:
        p.part(ell(0, -0.56, 0.14, 0.24), tailc, lambda d, p: [p.line([(-0.12, y), (0.12, y)], scale, 6, d) for y in (-0.42, -0.5, -0.58, -0.66)] + [p.line([(0, -0.34), (0, -0.78)], scale, 6, d)], rim=0.03)
        stubs(p, [(-0.2, -0.2), (0.2, -0.2), (-0.2, 0.14), (0.2, 0.14)], [], dark, (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.22 - e, 0.32 - e, 0, 80), lambda e: ell(0, 0.3, 0.14 - e, 0.14 - e)], brown)
        for s in (-1, 1):
            p.part(ell(s * 0.12, 0.34, 0.035, 0.035), dark, rim=0.02)
            p.eye(s * 0.07, 0.36, 0.014, C('1a1a1a'))
        p.part([(-0.04, 0.44), (0.04, 0.44), (0.04, 0.5), (-0.04, 0.5)], teeth, rim=0.012)
make('Fish_Pit_ScoopCuttle', scoop_beaver, 0.6)

def knickerbocker_badger(p, side):
    # a honey badger: low, heavy and broad, loose-skinned, chocolate brown underneath and layered over the back in cream
    # and strawberry pink like a knickerbocker glory, a blunt head, small ears, a short tail; stub legs with claws
    choc, cream, pink, cherry = C('3a2018'), C('f4ead0'), C('f090a8'), C('d8202c')
    if side:
        p.part(tube([(-0.44, -0.02), (-0.6, -0.06)], [0.06, 0.035]), choc, rim=0.03)
        stubs(p, [(-0.28, 0.22), (0.2, 0.22)], [(-0.2, 0.21), (0.28, 0.21)], choc, (0.07, 0.06))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.44 - e, 0.2 - e, 0, 80), lambda e: ell(0.42, 0.02, 0.14 - e, 0.12 - e), lambda e: tube([(0.5, 0.04), (0.6, 0.06)], [0.07 - e, 0.04 - e])], choc)
        p.part([(-0.44, -0.04), (-0.3, -0.15), (0.1, -0.17), (0.4, -0.08), (0.48, -0.02), (0.1, -0.06), (-0.3, -0.02)], cream,
               lambda d, p: p.line([(-0.36, -0.06), (0.0, -0.12), (0.4, -0.06)], pink, 40, d), rim=0.02)
        p.dot(0.0, -0.17, 0.04, cherry)
        p.eye(0.46, 0.0, 0.016, C('1a1a1a'))
        p.dot(0.61, 0.06, 0.02, C('000000'))
    else:
        p.part(tube([(0, -0.44), (0, -0.6)], [0.06, 0.035]), choc, rim=0.03)
        stubs(p, [(-0.24, -0.24), (0.24, -0.24), (-0.24, 0.16), (0.24, 0.16)], [], choc, (0.07, 0.07))
        merged(p, [lambda e: ell(0, -0.04, 0.25 - e, 0.44 - e, 0, 80), lambda e: ell(0, 0.42, 0.13 - e, 0.13 - e)], choc)
        p.part(ell(0, -0.02, 0.17, 0.42, 0, 60), cream, lambda d, p: [p.line([(-0.06, -0.38), (-0.08, 0.36)], pink, 30, d), p.line([(0.06, -0.38), (0.08, 0.36)], pink, 30, d)], rim=0.02)
        p.dot(0, 0.0, 0.045, cherry)
        for s in (-1, 1): p.eye(s * 0.06, 0.46, 0.014, C('1a1a1a'))
        p.dot(0, 0.55, 0.02, C('000000'))
make('Fish_Pit_KnickerbockerShark', knickerbocker_badger, 0.55)

def neapolitan_caterpillar(p, side):
    # a caterpillar grown vast: soft plump segments banded strawberry pink, vanilla cream and chocolate brown over and
    # over like a block of neapolitan, a round chocolate head with small dark eyes and little mandibles; a row of
    # stub feet under every segment
    cols = [C('f4a0b4'), C('f6ecd6'), C('6a3a24')]
    n = 11
    if side:
        for i in range(n):
            x = -0.74 + i * 0.13
            y = 0.04 * math.sin(i * 0.9)
            stubs(p, [(x, y + 0.15)], [(x + 0.03, y + 0.14)], cols[2] if i % 3 != 2 else dim(cols[2], 0.2), (0.035, 0.04))
        for i in range(n):
            x = -0.74 + i * 0.13
            y = 0.04 * math.sin(i * 0.9)
            p.part(ell(x, y, 0.13, 0.17), cols[i % 3], lambda d, p, x=x, y=y: p.dot(x - 0.02, y - 0.08, 0.025, lit(cols[i % 3], 0.4), d), rim=0.03)
        hx, hy = -0.74 + n * 0.13 - 0.02, 0.04 * math.sin(n * 0.9) - 0.02
        p.part(ell(hx, hy, 0.12, 0.13), cols[2], rim=0.03)
        p.eye(hx + 0.05, hy - 0.04, 0.016, C('f6ecd6'))
        p.line([(hx + 0.1, hy + 0.06), (hx + 0.14, hy + 0.1)], C('2a1a10'), 10)
    else:
        for i in range(n):
            y = -0.74 + i * 0.13
            x = 0.04 * math.sin(i * 0.9)
            stubs(p, [(x - 0.15, y), (x + 0.15, y)], [], cols[2], (0.04, 0.035))
            p.part(ell(x, y, 0.17, 0.13), cols[i % 3], rim=0.03)
        hy, hx = -0.74 + n * 0.13 - 0.02, 0.04 * math.sin(n * 0.9)
        p.part(ell(hx, hy, 0.12, 0.11), cols[2], rim=0.03)
        for s in (-1, 1):
            p.eye(hx + s * 0.06, hy + 0.04, 0.014, C('f6ecd6'))
            p.line([(hx + s * 0.04, hy + 0.1), (hx + s * 0.02, hy + 0.15)], C('2a1a10'), 10)
make('Fish_Pit_NeapolitanWhale', neapolitan_caterpillar, 0.55)

# ------------------------------------------------------------------ redesign 25 (9 Dec): the drowned barber's shop
def lather_froghopper(p, side):
    # a froghopper: a small stout bug, pale green with a blunt face and big eyes, wings folded like a roof, half
    # hidden under a heap of its own white froth like lather on a shaving brush; stub legs
    green, wing, froth, eyec = C('a8c878'), C('7a9a58'), C('f8fafc'), C('c84a3a')
    rnd = __import__('random').Random(2501)
    bub = [(rnd.uniform(-0.6, 0.1), rnd.uniform(-0.34, 0.1), rnd.uniform(0.05, 0.11)) for i in range(26)]
    tint = [C('f0f4ff'), C('fff0f8'), C('f0fff4'), froth]
    if side:
        stubs(p, [(-0.1, 0.2), (0.16, 0.2)], [(-0.02, 0.19), (0.24, 0.19)], wing, (0.04, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.36 - e, 0.16 - e, 0, 80), lambda e: ell(0.34, 0.04, 0.12 - e, 0.12 - e)], green)
        p.part([(-0.38, 0.06), (-0.1, -0.16), (0.26, -0.08), (0.2, 0.04)], wing, rim=0.03)
        p.eye(0.4, 0.0, 0.035, eyec)
        for i, (x, y, r) in enumerate(bub):
            p.part(ell(x, y, r, r), tint[i % 4], lambda d, p, x=x, y=y, r=r: p.dot(x - r * 0.35, y - r * 0.35, r * 0.25, C('ffffff'), d), rim=0.015)
    else:
        stubs(p, [(-0.16, -0.06), (0.16, -0.06), (-0.16, 0.14), (0.16, 0.14)], [], wing, (0.05, 0.04))
        merged(p, [lambda e: ell(0, -0.04, 0.17 - e, 0.36 - e, 0, 80), lambda e: ell(0, 0.34, 0.14 - e, 0.1 - e)], green)
        p.part([(0, 0.24), (-0.17, -0.3), (0, -0.4), (0.17, -0.3)], wing, lambda d, p: p.line([(0, 0.22), (0, -0.38)], dim(wing, 0.3), 8, d), rim=0.03)
        for s in (-1, 1): p.eye(s * 0.1, 0.38, 0.035, eyec)
        for i, (x, y, r) in enumerate(bub):
            xx, yy = y * 0.9, x * 0.9 - 0.04
            p.part(ell(xx, yy, r, r), tint[i % 4], lambda d, p, xx=xx, yy=yy, r=r: p.dot(xx - r * 0.35, yy - r * 0.35, r * 0.25, C('ffffff'), d), rim=0.015)
make('Fish_Pit_LatherCrab', lather_froghopper, 0.6)

def pole_red_panda(p, side):
    # a red panda: fox-red fur, a round white-masked face with red tear marks, white-edged ears, dark legs and belly,
    # a long bushy tail ringed red and white like a barber's pole; stub legs
    red, dark, white, ring = C('c8501e'), C('2a1a14'), C('f6f0e6'), C('f4ece0')
    if side:
        tl = path(lambda u: (-0.4 - 0.4 * u, 0.0 - 0.1 * math.sin(u * 2.4)), 12)
        p.part(tube(tl, taper(12, 0.1, 0.08)), red, lambda d, p: [p.line([(x, -0.2), (x - 0.02, 0.14)], ring, 26, d) for x in (-0.5, -0.62, -0.74)], rim=0.04)
        stubs(p, [(-0.26, 0.24), (0.18, 0.24)], [(-0.18, 0.23), (0.26, 0.23)], dark, (0.05, 0.06))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.34 - e, 0.18 - e, 0, 80), lambda e: ell(0.32, -0.04, 0.16 - e, 0.15 - e)], red,
               lambda d, p: p.line([(-0.24, 0.18), (0.16, 0.2)], dark, 30, d))
        for x in (0.24, 0.36): p.part(ell(x, -0.18, 0.05, 0.05), red, lambda d, p, x=x: p.dot(x, -0.18, 0.024, white, d), rim=0.03)
        p.part(ell(0.4, -0.01, 0.1, 0.08), white, rim=0.02)
        p.line([(0.38, -0.02), (0.36, 0.08)], red, 16)
        p.eye(0.4, -0.05, 0.018, C('1a1a1a'))
        p.dot(0.5, 0.01, 0.02, C('1a1a1a'))
    else:
        tl = path(lambda u: (0.08 * math.sin(u * 3), -0.36 - 0.44 * u), 12)
        p.part(tube(tl, taper(12, 0.1, 0.08)), red, lambda d, p: [p.line([(-0.12, y), (0.12, y)], ring, 26, d) for y in (-0.48, -0.6, -0.72)], rim=0.04)
        stubs(p, [(-0.18, -0.2), (0.18, -0.2), (-0.18, 0.14), (0.18, 0.14)], [], dark, (0.06, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.19 - e, 0.32 - e, 0, 80), lambda e: ell(0, 0.32, 0.16 - e, 0.15 - e)], red)
        for s in (-1, 1): p.part(ell(s * 0.13, 0.4, 0.05, 0.05), red, lambda d, p, s=s: p.dot(s * 0.13, 0.4, 0.024, white, d), rim=0.03)
        p.part(ell(0, 0.4, 0.1, 0.08), white, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.05, 0.4, 0.015, C('1a1a1a'))
        p.dot(0, 0.47, 0.018, C('1a1a1a'))
make('Fish_Pit_PoleJelly', pole_red_panda, 0.55)

def moustache_wax_bumblebee(p, side):
    # a bumblebee: round and furry, banded black and glossy amber like the lid of a tin of moustache wax, clear
    # smoky wings, lumps of pale wax on its hind legs, a round black head; stub legs
    black, amber, wing, wax = C('1e1a16'), C('e0a020'), C('d8e0f0', 170), C('f8eab0')
    if side:
        for k, a in enumerate((-0.5, -0.8)): p.part(ell(-0.02 - k * 0.08, -0.26, 0.26, 0.09, a), wing, rim=0.02)
        stubs(p, [(-0.12, 0.28), (0.12, 0.28)], [(0.0, 0.27)], black, (0.04, 0.05))
        p.part(ell(-0.18, 0.3, 0.07, 0.05), wax, rim=0.02)
        merged(p, [lambda e: ell(-0.06, 0.04, 0.34 - e, 0.26 - e, 0, 80), lambda e: ell(0.32, 0.02, 0.14 - e, 0.13 - e)], black,
               lambda d, p: [p.line([(x, -0.24), (x, 0.3)], amber, 50, d) for x in (-0.24, 0.08)] + [p.line([(-0.36, -0.2), (-0.36, 0.2)], C('f8f0e0'), 30, d)])
        p.line([(0.36, -0.08), (0.44, -0.24)], black, 10)
        p.eye(0.38, 0.0, 0.03, C('3a3a40'))
    else:
        for s in (-1, 1):
            for k, a in enumerate((0.3, 0.6)): p.part(ell(s * 0.26, 0.02 - k * 0.1, 0.24, 0.09, s * a), wing, rim=0.02)
        for s in (-1, 1): p.part(ell(s * 0.2, -0.18, 0.06, 0.07), wax, rim=0.02)
        merged(p, [lambda e: ell(0, -0.06, 0.24 - e, 0.34 - e, 0, 80), lambda e: ell(0, 0.3, 0.13 - e, 0.12 - e)], black,
               lambda d, p: [p.line([(-0.26, y), (0.26, y)], amber, 50, d) for y in (-0.24, 0.08)] + [p.line([(-0.16, -0.38), (0.16, -0.38)], C('f8f0e0'), 30, d)])
        for s in (-1, 1):
            p.line([(s * 0.05, 0.38), (s * 0.14, 0.52)], black, 10)
            p.eye(s * 0.08, 0.34, 0.03, C('3a3a40'))
make('Fish_Pit_WaxSnail', moustache_wax_bumblebee, 0.55)

def strop_colugo(p, side):
    # a colugo spread to glide: a wide skin from chin to toes to the tip of its tail, brown and smooth as an old leather
    # razor strop with a sheen down the middle, mottled at the edges, a small round head with big dark eyes; stub feet
    # at the corners of the skin
    leather, sheen, edge, face = C('8a5a34'), C('b07a4a'), C('5a3a22'), C('a8784e')
    if side:
        p.part([(-0.7, 0.0), (-0.4, 0.18), (0.3, 0.16), (0.4, 0.04), (-0.4, -0.02)], leather, lambda d, p: p.line([(-0.6, 0.06), (0.3, 0.1)], sheen, 30, d), rim=0.03)
        stubs(p, [(-0.42, 0.18), (0.28, 0.16)], [], edge, (0.04, 0.04))
        merged(p, [lambda e: ell(-0.1, 0.0, 0.34 - e, 0.11 - e, 0, 80), lambda e: ell(0.34, -0.04, 0.12 - e, 0.11 - e)], leather)
        p.eye(0.4, -0.06, 0.035, C('101010'))
        p.dot(0.39, -0.075, 0.012, C('ffffff'))
    else:
        skin = [(0, 0.36), (0.22, 0.32), (0.56, 0.22), (0.52, -0.3), (0.22, -0.46), (0, -0.76), (-0.22, -0.46), (-0.52, -0.3), (-0.56, 0.22), (-0.22, 0.32)]
        p.part(skin, leather, lambda d, p: [p.line([(0, -0.7), (0, 0.3)], sheen, 40, d)] + [p.dot(x, y, 0.03, edge, d) for x, y in ((0.44, 0.1), (0.42, -0.2), (-0.44, 0.1), (-0.42, -0.2), (0.12, -0.5), (-0.12, -0.5))], rim=0.03)
        stubs(p, [(-0.56, 0.22), (0.56, 0.22), (-0.52, -0.3), (0.52, -0.3)], [], edge, (0.045, 0.045))
        merged(p, [lambda e: ell(0, -0.06, 0.14 - e, 0.32 - e, 0, 80), lambda e: ell(0, 0.34, 0.12 - e, 0.11 - e)], face)
        for s in (-1, 1):
            p.eye(s * 0.06, 0.38, 0.03, C('101010'))
make('Fish_Pit_StropSquid', strop_colugo, 0.55)

def quiff_hoopoe(p, side):
    # a hoopoe: cinnamon-pink, wings and tail barred black and white, a long thin down-curved bill, a great crest of
    # cinnamon feathers tipped black swept up and back like a quiff; stub feet
    cinn, black, white = C('e0a070'), C('1a1a1a'), C('f6f2ea')
    if side:
        p.part([(-0.26, 0.0), (-0.62, -0.02), (-0.62, 0.1), (-0.26, 0.12)], black, lambda d, p: p.line([(-0.5, -0.02), (-0.5, 0.12)], white, 18, d), rim=0.03)
        stubs(p, [(0.0, 0.26)], [(0.08, 0.25)], C('4a4a4a'), (0.035, 0.05))
        merged(p, [lambda e: ell(-0.02, 0.06, 0.28 - e, 0.17 - e, -0.05, 80), lambda e: ell(0.26, -0.1, 0.11 - e, 0.11 - e)], cinn)
        p.part(ell(-0.08, 0.04, 0.22, 0.1, -0.1), black, lambda d, p: [p.line([(x, -0.04), (x + 0.02, 0.12)], white, 18, d) for x in (-0.2, -0.08, 0.04)], rim=0.03)
        for k in range(6):
            a = -1.9 + k * 0.22
            x0, y0 = 0.24, -0.18
            x1, y1 = x0 + 0.26 * math.cos(a), y0 + 0.26 * math.sin(a)
            p.line([(x0, y0), (x1, y1)], cinn, 22)
            p.dot(x1, y1, 0.025, black)
        p.line(path(lambda u: (0.34 + 0.24 * u, -0.1 + 0.06 * u * u), 8), C('8a8078'), 14)
        p.eye(0.28, -0.12, 0.016, C('1a1a1a'))
    else:
        p.part([(-0.08, -0.26), (-0.1, -0.6), (0.1, -0.6), (0.08, -0.26)], black, lambda d, p: p.line([(-0.1, -0.46), (0.1, -0.46)], white, 18, d), rim=0.03)
        merged(p, [lambda e: ell(0, -0.02, 0.17 - e, 0.28 - e, 0, 80), lambda e: ell(0, 0.28, 0.1 - e, 0.1 - e)], cinn)
        for s in (-1, 1): p.part(ell(s * 0.13, -0.06, 0.07, 0.22, s * 0.1), black, lambda d, p, s=s: [p.line([(s * 0.08, y), (s * 0.19, y - 0.02)], white, 18, d) for y in (0.04, -0.08, -0.2)], rim=0.03)
        for k in range(5):
            x = -0.08 + k * 0.04
            p.line([(x * 0.4, 0.3), (x, 0.1)], cinn, 20)
            p.dot(x, 0.1, 0.022, black)
        p.line([(0, 0.36), (0, 0.62)], C('8a8078'), 14)
        for s in (-1, 1): p.eye(s * 0.06, 0.3, 0.014, C('1a1a1a'))
make('Fish_Pit_QuiffCuttle', quiff_hoopoe, 0.55)

def cut_throat_trout(p, side):
    # a trout as long as a man: steel grey along the back, silver below, spotted black all over, a soft pink stripe
    # down the flank, and a bright red slash under its jaw like a razor nick; a square tail, a little fatty fin
    back, silver, spot, pink, slash, fin = C('5a6a6e'), C('d8dee0'), C('1a1a1a'), C('e8a8a8'), C('e02020'), C('7a8a88')
    rnd = __import__('random').Random(2506)
    if side:
        p.part([(-0.56, 0.0), (-0.82, -0.18), (-0.78, 0.0), (-0.82, 0.18)], fin, lambda d, p: [p.dot(-0.74 + rnd.uniform(-0.04, 0.04), rnd.uniform(-0.1, 0.1), 0.012, spot, d) for i in range(5)], rim=0.03)
        p.part([(-0.06, -0.14), (0.04, -0.28), (0.14, -0.14)], fin, rim=0.03)
        p.part([(-0.4, -0.1), (-0.36, -0.18), (-0.3, -0.1)], fin, rim=0.02)
        p.part([(-0.3, 0.12), (-0.24, 0.22), (-0.16, 0.12)], fin, rim=0.02)
        sp = [(rnd.uniform(-0.56, 0.5), rnd.uniform(-0.14, 0.04)) for i in range(34)]
        p.part(ell(0.0, 0.0, 0.62, 0.16, 0, 100), silver,
               lambda d, p: [p.line([(-0.6, -0.08), (0.56, -0.08)], back, 60, d), p.line([(-0.56, 0.02), (0.5, 0.02)], pink, 26, d)] + [p.dot(x, y, 0.016, spot, d) for x, y in sp], rim=0.04)
        p.part([(0.14, 0.04), (0.24, 0.14), (0.34, 0.06)], fin, rim=0.02)
        p.line([(0.42, 0.1), (0.6, 0.08)], slash, 20)
        p.line([(0.52, 0.0), (0.64, 0.02)], OL, 5)
        p.eye(0.5, -0.05, 0.022, C('e8d090'))
    else:
        p.part([(0, -0.56), (-0.18, -0.82), (0, -0.78), (0.18, -0.82)], fin, rim=0.03)
        for s in (-1, 1): p.part([(s * 0.12, 0.2), (s * 0.3, 0.08), (s * 0.14, 0.08)], fin, rim=0.02)
        sp = [(rnd.uniform(-0.08, 0.08), rnd.uniform(-0.56, 0.5)) for i in range(30)]
        p.part(ell(0, 0.0, 0.15, 0.62, 0, 100), back, lambda d, p: [p.dot(x, y, 0.016, spot, d) for x, y in sp], rim=0.04)
        for s in (-1, 1):
            p.line([(s * 0.12, 0.36), (s * 0.08, 0.5)], slash, 16)
            p.eye(s * 0.08, 0.46, 0.018, C('e8d090'))
make('Fish_Pit_CutThroatShark', cut_throat_trout, 0.55)

def hot_towel_yak(p, side):
    # a yak as big as a cart: a long shaggy white coat hanging to the floor like the nap on a fluffy towel, a high
    # shoulder hump, a broad warm face, short curved horns, steam rising off it in wisps; stub hooves under the fringe
    white, shade, nap, horn, nose, steam = C('f4f2ee'), C('d8d4cc'), C('e4e0d8'), C('c8bca0'), C('8a7a70'), C('e8f0f8', 150)
    if side:
        stubs(p, [(-0.32, 0.34), (0.2, 0.34)], [(-0.24, 0.33), (0.28, 0.33)], C('4a4a48'), (0.06, 0.05))
        merged(p, [lambda e: ell(-0.06, 0.04, 0.48 - e, 0.26 - e, 0, 80), lambda e: ell(0.1, -0.1, 0.26 - e, 0.2 - e), lambda e: ell(0.46, 0.04, 0.16 - e, 0.15 - e)], white)
        p.part([(-0.52, 0.06), (-0.5, 0.32), (0.32, 0.32), (0.4, 0.14), (0.0, 0.2)], white,
               lambda d, p: [p.line([(x, 0.12), (x + 0.02, 0.3)], nap, 10, d) for x in [-0.46 + k * 0.08 for k in range(11)]], rim=0.03)
        p.line([(-0.4, -0.14), (0.2, -0.26)], shade, 20)
        p.part(ell(0.56, 0.08, 0.07, 0.06), nose, rim=0.02)
        p.part(tube([(0.42, -0.08), (0.48, -0.2), (0.4, -0.26)], [0.03, 0.025, 0.012]), horn, rim=0.02)
        p.eye(0.5, 0.0, 0.016, C('1a1a1a'))
        for x in (-0.3, 0.0, 0.26):
            p.line(path(lambda u: (x + 0.04 * math.sin(u * 6), -0.3 - 0.22 * u), 10), steam, 14)
    else:
        stubs(p, [(-0.24, -0.26), (0.24, -0.26), (-0.24, 0.18), (0.24, 0.18)], [], C('4a4a48'), (0.06, 0.06))
        merged(p, [lambda e: ell(0, -0.04, 0.32 - e, 0.48 - e, 0, 80), lambda e: ell(0, 0.46, 0.16 - e, 0.15 - e)], white,
               lambda d, p: [p.line([(x, -0.44), (x, 0.3)], nap, 10, d) for x in (-0.2, -0.1, 0.0, 0.1, 0.2)])
        for s in (-1, 1): p.part(tube([(s * 0.12, 0.48), (s * 0.24, 0.5), (s * 0.26, 0.6)], [0.03, 0.025, 0.012]), horn, rim=0.02)
        p.part(ell(0, 0.58, 0.07, 0.05), nose, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.07, 0.5, 0.015, C('1a1a1a'))
        for x, y in ((-0.12, -0.2), (0.14, 0.06), (0.0, -0.36)):
            p.line(path(lambda u: (x + 0.1 * u, y + 0.04 * math.sin(u * 6)), 10), steam, 14)
make('Fish_Pit_HotTowelWhale', hot_towel_yak, 0.55)

# ------------------------------------------------------------------ redesign 26 (9 Dec): the drowned chemist's shop
def pill_hamster(p, side):
    # a hamster: plump and golden with a white front, cheek pouches stuffed so full of little pills its face is twice as
    # wide as the rest of it, small round ears, bright black eyes, a stub of a tail; stub feet
    gold, white, pink = C('e0a050'), C('f8f2e8'), C('f0b0b8')
    pills = [C('f080a0'), C('ffffff'), C('f8e060'), C('80c0f0')]
    if side:
        stubs(p, [(-0.16, 0.24), (0.14, 0.24)], [(-0.08, 0.23), (0.22, 0.23)], pink, (0.04, 0.04))
        merged(p, [lambda e: ell(-0.06, 0.04, 0.3 - e, 0.22 - e, 0, 80), lambda e: ell(0.24, 0.02, 0.2 - e, 0.2 - e)], gold,
               lambda d, p: [p.line([(-0.2, 0.18), (0.2, 0.18)], white, 40, d)])
        p.part(ell(0.26, 0.08, 0.13, 0.12), lit(gold, 0.15), lambda d, p: [p.dot(0.2 + 0.06 * (k % 3), 0.04 + 0.05 * (k // 3), 0.026, pills[k % 4], d) for k in range(6)], rim=0.03)
        p.part(ell(0.18, -0.18, 0.05, 0.05), gold, lambda d, p: p.dot(0.18, -0.18, 0.025, pink, d), rim=0.03)
        p.eye(0.32, -0.06, 0.022, C('1a1a1a'))
        p.dot(0.44, 0.0, 0.016, C('d07080'))
    else:
        stubs(p, [(-0.18, -0.16), (0.18, -0.16), (-0.18, 0.12), (0.18, 0.12)], [], pink, (0.04, 0.04))
        merged(p, [lambda e: ell(0, -0.06, 0.22 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.26, 0.15 - e, 0.14 - e)], gold)
        for s in (-1, 1):
            p.part(ell(s * 0.16, 0.24, 0.11, 0.1), lit(gold, 0.15), lambda d, p, s=s: [p.dot(s * (0.12 + 0.05 * (k % 2)), 0.2 + 0.05 * (k // 2), 0.025, pills[k % 4], d) for k in range(4)], rim=0.03)
            p.part(ell(s * 0.1, 0.36, 0.045, 0.045), gold, lambda d, p, s=s: p.dot(s * 0.1, 0.36, 0.022, pink, d), rim=0.03)
            p.eye(s * 0.06, 0.32, 0.018, C('1a1a1a'))
        p.dot(0, 0.41, 0.016, C('d07080'))
make('Fish_Pit_PillCrab', pill_hamster, 0.6)

def carboy_lacewing(p, side):
    # a lacewing: a slender pale green body, four great wings of clear green glass veined like lace, folded like a
    # roof at rest or spread, round golden eyes, long fine feelers
    body, wing, vein, eyec = C('a8e090'), C('90e0a0', 160), C('e0fff0'), C('f0c030')
    if side:
        p.part([(0.24, -0.02), (-0.7, -0.22), (-0.66, 0.0), (0.2, 0.04)], wing, lambda d, p: [p.line([(0.2, 0.0), (-0.66, -0.1 + k * 0.04)], vein, 4, d) for k in range(-2, 3)] + [p.line([(x, -0.2 + (x + 0.7) * 0.2), (x, 0.0)], vein, 4, d) for x in (-0.5, -0.3, -0.1, 0.1)], rim=0.02)
        stubs(p, [(0.1, 0.1), (0.24, 0.1)], [(0.18, 0.1)], body, (0.025, 0.04))
        p.part(tube([(-0.5, 0.04), (0.0, 0.04), (0.28, 0.02)], [0.04, 0.06, 0.05]), body, rim=0.02)
        p.part(ell(0.34, 0.0, 0.06, 0.06), body, rim=0.02)
        p.dot(0.37, -0.01, 0.035, eyec)
        p.line(path(lambda u: (0.38 + 0.36 * u, -0.04 - 0.3 * math.sin(u * 1.4)), 10), body, 8)
    else:
        p.part(tube([(0, -0.5), (0, 0.0), (0, 0.24)], [0.04, 0.06, 0.05]), body, rim=0.02)
        for s in (-1, 1):
            for k in range(2):
                cx = s * (0.07 + k * 0.05)
                p.part(ell(cx, -0.26, 0.11, 0.5, s * 0.06), wing, lambda d, p, cx=cx: [p.line([(cx, 0.2), (cx + s * 0.02, -0.72)], vein, 4, d)] + [p.line([(cx - 0.09, yy), (cx + 0.09, yy - 0.02)], vein, 4, d) for yy in (0.08, -0.12, -0.32, -0.52)], rim=0.02)
        p.part(ell(0, 0.3, 0.07, 0.06), body, rim=0.02)
        for s in (-1, 1):
            p.dot(s * 0.06, 0.32, 0.035, eyec)
            p.line(path(lambda u: (s * (0.04 + 0.26 * u), 0.36 + 0.36 * math.sin(u * 1.3)), 10), body, 8)
make('Fish_Pit_CarboyJelly', carboy_lacewing, 0.6)

def cough_drop_dormouse(p, side):
    # a hazel dormouse curled asleep: amber-gold all over like a honey-and-lemon cough drop, a cream throat, a furry
    # tail wrapped round it, small round ears, closed sleepy eyes; tiny stub feet tucked in
    amber, cream, tail, shine = C('e8a030'), C('f8e8c0'), C('d08a28'), C('fff0c0')
    if side:
        p.part(tube(path(lambda u: (-0.2 + 0.4 * math.cos(math.pi * (0.9 + u * 0.9)), 0.12 + 0.22 * math.sin(math.pi * (0.9 + u * 0.9))), 14), taper(14, 0.09, 0.07)), tail, rim=0.03)
        stubs(p, [(0.0, 0.26)], [(0.1, 0.26)], C('f0c8b0'), (0.035, 0.035))
        merged(p, [lambda e: ell(-0.06, 0.02, 0.3 - e, 0.24 - e, 0, 80), lambda e: ell(0.24, 0.02, 0.15 - e, 0.14 - e)], amber,
               lambda d, p: [p.line([(-0.2, -0.12), (0.06, -0.18)], shine, 24, d)])
        p.part(ell(0.18, -0.12, 0.05, 0.05), amber, rim=0.03)
        p.line(ell(0.32, -0.02, 0.035, 0.02, 0, 10, 0.0, math.pi), C('3a2010'), 8)
        p.dot(0.4, 0.04, 0.014, C('8a4a30'))
    else:
        p.part(tube(path(lambda u: (0.3 * math.cos(-0.5 - u * 2.8), -0.06 + 0.32 * math.sin(-0.5 - u * 2.8)), 16), taper(16, 0.09, 0.07)), tail, rim=0.03)
        merged(p, [lambda e: ell(0, -0.04, 0.24 - e, 0.28 - e, 0, 80), lambda e: ell(0, 0.24, 0.14 - e, 0.13 - e)], amber,
               lambda d, p: p.line([(-0.1, -0.2), (0.06, 0.0)], shine, 24, d))
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.3, 0.045, 0.045), amber, rim=0.03)
            p.line(ell(s * 0.06, 0.3, 0.03, 0.018, 0, 10, 0.0, math.pi), C('3a2010'), 8)
        p.dot(0, 0.37, 0.014, C('8a4a30'))
make('Fish_Pit_CoughDropSnail', cough_drop_dormouse, 0.6)

def leech_mongoose(p, side):
    # a mongoose: long, low and quick, dark olive brown grizzled with grey, a pointed face, small round ears, bright
    # red-brown eyes, a long tapering tail; stub legs
    olive, grizz, dark, eyec = C('6a6448'), C('a8a488'), C('3a3628'), C('d0602a')
    rnd = __import__('random').Random(2604)
    gr = [(rnd.uniform(-0.4, 0.3), rnd.uniform(-0.1, 0.08)) for i in range(30)]
    if side:
        p.part(tube([(-0.4, 0.02), (-0.62, 0.06), (-0.84, 0.0)], [0.07, 0.05, 0.02]), olive, rim=0.03)
        stubs(p, [(-0.28, 0.16), (0.18, 0.16)], [(-0.2, 0.15), (0.26, 0.15)], dark, (0.045, 0.05))
        merged(p, [lambda e: ell(-0.06, 0.02, 0.38 - e, 0.13 - e, 0, 80), lambda e: ell(0.34, -0.03, 0.12 - e, 0.1 - e), lambda e: tube([(0.42, -0.02), (0.6, 0.02)], [0.07 - e, 0.025 - e])], olive,
               lambda d, p: [p.line([(x, y), (x + 0.03, y + 0.02)], grizz, 6, d) for x, y in gr])
        p.part(ell(0.28, -0.12, 0.04, 0.035), olive, rim=0.02)
        p.eye(0.4, -0.06, 0.018, eyec)
        p.dot(0.61, 0.02, 0.016, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.4), (0.06, -0.62), (0.0, -0.84)], [0.07, 0.05, 0.02]), olive, rim=0.03)
        stubs(p, [(-0.12, -0.26), (0.12, -0.26), (-0.12, 0.16), (0.12, 0.16)], [], dark, (0.05, 0.045))
        merged(p, [lambda e: ell(0, -0.06, 0.13 - e, 0.38 - e, 0, 80), lambda e: ell(0, 0.34, 0.1 - e, 0.12 - e), lambda e: tube([(0, 0.42), (0, 0.6)], [0.07 - e, 0.025 - e])], olive,
               lambda d, p: [p.line([(y * 0.3, x), (y * 0.3 + 0.02, x + 0.03)], grizz, 6, d) for x, y in gr])
        for s in (-1, 1):
            p.part(ell(s * 0.09, 0.32, 0.035, 0.035), olive, rim=0.02)
            p.eye(s * 0.05, 0.42, 0.015, eyec)
        p.dot(0, 0.61, 0.015, C('1a1a1a'))
make('Fish_Pit_LeechSquid', leech_mongoose, 0.55)

def pestle_kiwi(p, side):
    # a kiwi: round as a mortar and shaggy with brown hair-like feathers, no wings to speak of, a long pale curved bill
    # like a pestle with whiskers at its root, small dark eyes; big stub feet
    brown, streak, bill = C('8a6a4a'), C('5a4430'), C('e8dcc0')
    rnd = __import__('random').Random(2605)
    if side:
        stubs(p, [(-0.06, 0.32), (0.12, 0.32)], [(0.04, 0.31)], C('a89a80'), (0.06, 0.06))
        hair = [(rnd.uniform(-0.4, 0.2), rnd.uniform(-0.18, 0.24)) for i in range(40)]
        merged(p, [lambda e: ell(-0.08, 0.06, 0.34 - e, 0.28 - e, 0, 80), lambda e: ell(0.22, -0.1, 0.12 - e, 0.11 - e)], brown,
               lambda d, p: [p.line([(x, y), (x - 0.05, y + 0.05)], streak, 8, d) for x, y in hair])
        p.line(path(lambda u: (0.32 + 0.4 * u, -0.08 + 0.12 * u * u), 10), bill, 24)
        p.line([(0.3, -0.1), (0.4, -0.18)], C('3a3020'), 4); p.line([(0.3, -0.08), (0.42, -0.12)], C('3a3020'), 4)
        p.eye(0.26, -0.12, 0.014, C('1a1a1a'))
    else:
        stubs(p, [(-0.14, -0.02), (0.14, -0.02)], [], C('a89a80'), (0.07, 0.07))
        hair = [(rnd.uniform(-0.24, 0.24), rnd.uniform(-0.38, 0.2)) for i in range(40)]
        merged(p, [lambda e: ell(0, -0.08, 0.28 - e, 0.34 - e, 0, 80), lambda e: ell(0, 0.24, 0.11 - e, 0.11 - e)], brown,
               lambda d, p: [p.line([(x, y), (x, y - 0.06)], streak, 8, d) for x, y in hair])
        p.line([(0, 0.32), (0, 0.74)], bill, 24)
        for s in (-1, 1): p.eye(s * 0.06, 0.28, 0.013, C('1a1a1a'))
make('Fish_Pit_PestleCuttle', pestle_kiwi, 0.55)

def poison_komodo(p, side):
    # a komodo dragon: a monitor lizard as long as a boat, heavy and sprawling, scales bottle green mottled purple
    # like a poison bottle, a long flat head, a yellow forked tongue, a thick tapering tail; stub legs splayed
    green, purple, belly, tongue = C('2a5a3a'), C('6a3a7a'), C('6a8a5a'), C('f0d020')
    rnd = __import__('random').Random(2606)
    if side:
        p.part(tube([(-0.36, 0.06), (-0.6, 0.1), (-0.86, 0.04)], [0.11, 0.07, 0.02]), green, lambda d, p: [p.dot(x, 0.08, 0.025, purple, d) for x in (-0.5, -0.64, -0.76)], rim=0.03)
        stubs(p, [(-0.26, 0.2), (0.16, 0.2)], [(-0.18, 0.19), (0.24, 0.19)], green, (0.07, 0.05))
        mot = [(rnd.uniform(-0.36, 0.3), rnd.uniform(-0.1, 0.06)) for i in range(16)]
        merged(p, [lambda e: ell(-0.06, 0.04, 0.38 - e, 0.15 - e, 0, 80), lambda e: tube([(0.28, 0.0), (0.48, -0.02), (0.64, 0.02)], [0.1 - e, 0.08 - e, 0.05 - e])], green,
               lambda d, p: [p.dot(x, y, 0.03, purple, d) for x, y in mot] + [p.line([(-0.36, 0.14), (0.4, 0.1)], belly, 24, d)])
        p.line([(0.48, 0.04), (0.66, 0.04)], OL, 4)
        p.line([(0.66, 0.04), (0.78, 0.06), (0.84, 0.03)], tongue, 8); p.line([(0.78, 0.06), (0.84, 0.09)], tongue, 8)
        p.eye(0.5, -0.04, 0.016, C('d8a020'))
    else:
        p.part(tube([(0, -0.36), (0.08, -0.6), (0.0, -0.86)], [0.11, 0.07, 0.02]), green, rim=0.03)
        stubs(p, [(-0.2, -0.22), (0.2, -0.22), (-0.2, 0.16), (0.2, 0.16)], [], green, (0.08, 0.05), [0.6, -0.6, -0.6, 0.6])
        mot = [(rnd.uniform(-0.1, 0.1), rnd.uniform(-0.4, 0.3)) for i in range(18)]
        merged(p, [lambda e: ell(0, -0.04, 0.15 - e, 0.38 - e, 0, 80), lambda e: tube([(0, 0.28), (0, 0.5), (0, 0.64)], [0.1 - e, 0.08 - e, 0.05 - e])], green,
               lambda d, p: [p.dot(x, y, 0.03, purple, d) for x, y in mot])
        p.line([(0, 0.66), (0, 0.76)], tongue, 8)
        for s in (-1, 1):
            p.line([(0, 0.76), (s * 0.04, 0.84)], tongue, 8)
            p.eye(s * 0.06, 0.48, 0.014, C('d8a020'))
make('Fish_Pit_PoisonShark', poison_komodo, 0.55)

def apothecary_anteater(p, side):
    # a giant anteater: shaggy grey, a broad black band edged white across the shoulders like an apothecary's apron,
    # a long tapering nose, small ears and eyes, a great brush of a tail; stub legs, the front ones pale
    grey, black, white, brush = C('9a9488'), C('1e1e20'), C('f0ece4'), C('6a645a')
    if side:
        p.part([(-0.38, -0.06), (-0.86, -0.3), (-0.9, -0.12), (-0.86, 0.06), (-0.4, 0.14)], brush,
               lambda d, p: [p.line([(-0.42, y), (-0.86, y * 1.6 - 0.1)], dim(brush, 0.2), 8, d) for y in (-0.04, 0.02, 0.08)], rim=0.03)
        stubs(p, [(-0.24, 0.24), (0.14, 0.24)], [(-0.16, 0.23), (0.22, 0.23)], white, (0.06, 0.06))
        merged(p, [lambda e: ell(-0.1, 0.04, 0.34 - e, 0.2 - e, 0, 80), lambda e: tube([(0.2, -0.02), (0.46, 0.04), (0.76, 0.1)], [0.11 - e, 0.06 - e, 0.025 - e])], grey)
        p.part([(0.24, -0.12), (0.04, 0.18), (-0.06, 0.18), (0.14, -0.14)], black, lambda d, p: p.line([(0.22, -0.12), (0.03, 0.18)], white, 14, d), rim=0.01)
        p.part(ell(0.26, -0.1, 0.035, 0.03), grey, rim=0.02)
        p.eye(0.36, 0.0, 0.012, C('1a1a1a'))
    else:
        p.part([(-0.12, -0.36), (-0.3, -0.86), (0.3, -0.86), (0.12, -0.36)], brush,
               lambda d, p: [p.line([(x * 0.3, -0.4), (x, -0.84)], dim(brush, 0.2), 8, d) for x in (-0.2, 0.0, 0.2)], rim=0.03)
        stubs(p, [(-0.2, -0.22), (0.2, -0.22), (-0.2, 0.12), (0.2, 0.12)], [], white, (0.06, 0.06))
        merged(p, [lambda e: ell(0, -0.08, 0.2 - e, 0.34 - e, 0, 80), lambda e: tube([(0, 0.22), (0, 0.48), (0, 0.78)], [0.11 - e, 0.06 - e, 0.025 - e])], grey)
        for s in (-1, 1):
            p.part([(s * 0.04, 0.24), (s * 0.2, -0.04), (s * 0.18, -0.12), (s * 0.02, 0.16)], black, lambda d, p, s=s: p.line([(s * 0.06, 0.24), (s * 0.21, -0.06)], white, 14, d), rim=0.01)
            p.part(ell(s * 0.08, 0.26, 0.03, 0.03), grey, rim=0.02)
            p.eye(s * 0.04, 0.34, 0.011, C('1a1a1a'))
make('Fish_Pit_ApothecaryWhale', apothecary_anteater, 0.55)

# ------------------------------------------------------------------ redesign 27 (9 Dec): the drowned tailor's shop
def pin_tenrec(p, side):
    # a streaked tenrec: a little shrew-faced body striped black and yellow, bristling with fine quills tipped white,
    # pink, blue and gold like the heads of pins in a pincushion, a long pointed snout; stub feet
    black, yellow, quill = C('2a2622'), C('e8c030'), C('d8d0c0')
    heads = [C('ffffff'), C('f080a0'), C('60a0f0'), C('f0c020')]
    rnd = __import__('random').Random(2701)
    if side:
        stubs(p, [(-0.16, 0.22), (0.14, 0.22)], [(-0.08, 0.21), (0.22, 0.21)], C('c8a090'), (0.04, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.3 - e, 0.18 - e, 0, 80), lambda e: tube([(0.2, 0.0), (0.4, 0.02), (0.54, 0.06)], [0.12 - e, 0.07 - e, 0.025 - e])], black,
               lambda d, p: [p.line([(-0.3, y), (0.3, y - 0.04)], yellow, 18, d) for y in (-0.06, 0.04)])
        for i in range(26):
            a = math.pi + 0.15 + i * (math.pi * 0.85) / 26
            x0, y0 = -0.04 + 0.26 * math.cos(a), 0.04 + 0.15 * math.sin(a)
            x1, y1 = -0.04 + 0.42 * math.cos(a), 0.04 + 0.3 * math.sin(a)
            p.line([(x0, y0), (x1, y1)], quill, 6)
            p.dot(x1, y1, 0.022, heads[i % 4])
        p.eye(0.36, -0.02, 0.014, C('1a1a1a'))
        p.dot(0.55, 0.06, 0.016, C('d07080'))
    else:
        stubs(p, [(-0.16, -0.16), (0.16, -0.16), (-0.16, 0.12), (0.16, 0.12)], [], C('c8a090'), (0.04, 0.04))
        merged(p, [lambda e: ell(0, -0.06, 0.18 - e, 0.3 - e, 0, 80), lambda e: tube([(0, 0.2), (0, 0.4), (0, 0.54)], [0.12 - e, 0.07 - e, 0.025 - e])], black,
               lambda d, p: [p.line([(x, -0.32), (x, 0.24)], yellow, 18, d) for x in (-0.06, 0.06)])
        for i in range(30):
            a = rnd.uniform(0, 2 * math.pi)
            if math.sin(a) > 0.7: continue
            x0, y0 = 0.14 * math.cos(a), -0.06 + 0.24 * math.sin(a)
            x1, y1 = 0.3 * math.cos(a), -0.06 + 0.4 * math.sin(a)
            p.line([(x0, y0), (x1, y1)], quill, 6)
            p.dot(x1, y1, 0.022, heads[i % 4])
        for s in (-1, 1): p.eye(s * 0.05, 0.3, 0.013, C('1a1a1a'))
        p.dot(0, 0.55, 0.016, C('d07080'))
make('Fish_Pit_PinCrab', pin_tenrec, 0.55)

def tape_measure_bird_of_paradise(p, side):
    # a bird-of-paradise: small and velvety black with a mustard-yellow cape and an emerald throat, two tail feathers
    # far longer than the bird, fine pale ribbons barred along their length like a tailor's tape; stub feet
    black, cape, throat, tape, mark = C('1a1418'), C('e0b030'), C('30b070'), C('f0e4c0'), C('3a3028')
    if side:
        for k in range(2):
            pts = path(lambda u: (-0.2 - 0.56 * u, 0.04 + 0.2 * math.sin(u * 3.0 + k * 0.6) * u + k * 0.06), 16)
            p.line(pts, tape, 18)
            for x, y in pts[1::2]: p.line([(x, y - 0.02), (x, y + 0.02)], mark, 5)
        stubs(p, [(0.0, 0.22)], [(0.08, 0.21)], C('4a4a4a'), (0.03, 0.045))
        merged(p, [lambda e: ell(-0.02, 0.04, 0.24 - e, 0.15 - e, -0.05, 80), lambda e: ell(0.22, -0.08, 0.1 - e, 0.1 - e)], black)
        p.part([(0.16, -0.14), (-0.22, -0.04), (-0.1, 0.06), (0.18, -0.02)], cape, rim=0.02)
        p.part(ell(0.26, 0.0, 0.06, 0.05), throat, rim=0.02)
        p.part([(0.3, -0.1), (0.42, -0.08), (0.3, -0.05)], C('8a8a8a'), rim=0.015)
        p.eye(0.25, -0.1, 0.014, C('e0e0e0'))
    else:
        for s in (-1, 1):
            pts = path(lambda u: (s * (0.03 + 0.22 * math.sin(u * 2.6) * u), -0.2 - 0.66 * u), 16)
            p.line(pts, tape, 18)
            for x, y in pts[1::2]: p.line([(x - 0.02, y), (x + 0.02, y)], mark, 5)
        merged(p, [lambda e: ell(0, 0.0, 0.15 - e, 0.24 - e, 0, 80), lambda e: ell(0, 0.24, 0.09 - e, 0.09 - e)], black)
        p.part([(-0.17, 0.12), (0.17, 0.12), (0.12, -0.16), (-0.12, -0.16)], cape, rim=0.02)
        p.part([(-0.02, 0.32), (0, 0.42), (0.02, 0.32)], C('8a8a8a'), rim=0.015)
        for s in (-1, 1): p.eye(s * 0.05, 0.27, 0.012, C('e0e0e0'))
make('Fish_Pit_TapeJelly', tape_measure_bird_of_paradise, 0.6)

def thimble_chinchilla(p, side):
    # a chinchilla: round and very soft, silver-grey with a pale belly, great round ears, long whiskers, a bushy tail
    # curled up behind, bright black eyes; a silver thimble or two tucked in its fur; stub feet
    grey, pale, ear, thim, dimple = C('a8acb4'), C('eceef0'), C('c8b8c0'), C('d0d4da'), C('8a8e96')
    def thimble(x, y, d=None):
        p.part([(x - 0.045, y + 0.04), (x - 0.035, y - 0.04), (x + 0.035, y - 0.04), (x + 0.045, y + 0.04)], thim,
               lambda dd, p: [p.dot(x + i * 0.02, y + j * 0.025, 0.007, dimple, dd) for i in (-1, 0, 1) for j in (-1, 0, 1)], rim=0.015)
    if side:
        p.part(tube(path(lambda u: (-0.3 - 0.2 * math.sin(u * 2.2), 0.06 - 0.3 * u), 10), taper(10, 0.07, 0.09)), grey, rim=0.03)
        stubs(p, [(-0.12, 0.24), (0.12, 0.24)], [(-0.04, 0.23), (0.2, 0.23)], C('c8b8b0'), (0.035, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.28 - e, 0.22 - e, 0, 80), lambda e: ell(0.24, -0.04, 0.15 - e, 0.14 - e)], grey,
               lambda d, p: p.line([(-0.18, 0.18), (0.16, 0.18)], pale, 30, d))
        p.part(ell(0.18, -0.24, 0.08, 0.1, 0.2), grey, lambda d, p: p.dot(0.18, -0.24, 0.05, ear, d), rim=0.03)
        for k in range(3): p.line([(0.36, 0.0), (0.54, -0.06 + k * 0.05)], C('eeeeee'), 3)
        p.eye(0.3, -0.06, 0.024, C('101010'))
        thimble(-0.12, -0.12)
    else:
        p.part(tube(path(lambda u: (0.1 * math.sin(u * 3), -0.24 - 0.34 * u), 10), taper(10, 0.07, 0.09)), grey, rim=0.03)
        stubs(p, [(-0.16, -0.12), (0.16, -0.12), (-0.16, 0.12), (0.16, 0.12)], [], C('c8b8b0'), (0.04, 0.035))
        merged(p, [lambda e: ell(0, -0.02, 0.22 - e, 0.26 - e, 0, 80), lambda e: ell(0, 0.24, 0.14 - e, 0.13 - e)], grey)
        for s in (-1, 1):
            p.part(ell(s * 0.14, 0.32, 0.08, 0.09, -s * 0.3), grey, lambda d, p, s=s: p.dot(s * 0.14, 0.32, 0.05, ear, d), rim=0.03)
            for k in range(3): p.line([(s * 0.04, 0.36), (s * 0.24, 0.34 + k * 0.04)], C('eeeeee'), 3)
            p.eye(s * 0.07, 0.3, 0.02, C('101010'))
        thimble(0.06, -0.06)
make('Fish_Pit_ThimbleSnail', thimble_chinchilla, 0.6)

def shears_tailorbird(p, side):
    # a tailorbird: a little olive-green bird with a rust-red cap, a pale throat, a tail cocked straight up, and a long
    # fine bill that opens like a pair of shears; a white thread trailing from it; stub feet
    olive, cap, throat, bill, thread = C('7a9a40'), C('c85a28'), C('f0ece0'), C('6a6050'), C('f8f8f8')
    if side:
        p.part([(-0.24, -0.02), (-0.34, -0.5), (-0.24, -0.52), (-0.16, -0.04)], olive, rim=0.03)
        stubs(p, [(0.0, 0.24)], [(0.08, 0.23)], C('c8a888'), (0.03, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.24 - e, 0.16 - e, -0.1, 80), lambda e: ell(0.2, -0.08, 0.11 - e, 0.1 - e)], olive,
               lambda d, p: p.line([(-0.1, 0.12), (0.2, 0.06)], throat, 30, d))
        p.part(ell(0.2, -0.16, 0.08, 0.04, -0.1), cap, rim=0.02)
        p.line([(0.3, -0.1), (0.56, -0.14)], bill, 10); p.line([(0.3, -0.07), (0.54, -0.04)], bill, 10)
        p.line(path(lambda u: (0.56 - 0.1 * u, -0.14 + 0.36 * u + 0.05 * math.sin(u * 8)), 12), thread, 4)
        p.eye(0.23, -0.1, 0.014, C('1a1a1a'))
    else:
        p.part([(-0.05, -0.2), (-0.06, -0.58), (0.06, -0.58), (0.05, -0.2)], olive, rim=0.03)
        merged(p, [lambda e: ell(0, -0.02, 0.15 - e, 0.24 - e, 0, 80), lambda e: ell(0, 0.24, 0.09 - e, 0.09 - e)], olive)
        p.part(ell(0, 0.26, 0.05, 0.07), cap, rim=0.02)
        for s in (-1, 1): p.line([(s * 0.01, 0.32), (s * 0.05, 0.6)], bill, 10)
        p.line(path(lambda u: (0.05 + 0.3 * u, 0.6 - 0.3 * u + 0.04 * math.sin(u * 8)), 12), thread, 4)
        for s in (-1, 1): p.eye(s * 0.05, 0.26, 0.012, C('1a1a1a'))
make('Fish_Pit_ShearsSquid', shears_tailorbird, 0.55)

def chalk_platypus(p, side):
    # a platypus: pale chalk-grey with a cream belly, a flat broad paddle tail, a flat wedge of a bill like a piece of
    # tailor's chalk, blue-grey and dusty at the edge, small eyes; webbed stub feet; a chalk line trailing behind
    fur, belly, bill, dust, line = C('b8b0a8'), C('eee4d4'), C('7a8a9a'), C('c8d4e0'), C('f4f6f8')
    if side:
        p.line([(-0.86, 0.26), (0.5, 0.26)], line, 12)
        p.part(ell(-0.5, 0.08, 0.2, 0.06, 0.1), fur, rim=0.03)
        stubs(p, [(-0.2, 0.2), (0.16, 0.2)], [(-0.12, 0.19), (0.24, 0.19)], C('5a5a5a'), (0.06, 0.035))
        merged(p, [lambda e: ell(-0.06, 0.04, 0.34 - e, 0.15 - e, 0, 80), lambda e: ell(0.3, 0.02, 0.12 - e, 0.11 - e)], fur,
               lambda d, p: p.line([(-0.3, 0.14), (0.2, 0.14)], belly, 24, d))
        p.part([(0.38, -0.02), (0.68, 0.02), (0.7, 0.1), (0.38, 0.1)], bill, lambda d, p: p.line([(0.66, 0.0), (0.68, 0.1)], dust, 12, d), rim=0.02)
        p.eye(0.34, -0.02, 0.014, C('1a1a1a'))
    else:
        p.line([(0.0, -0.86), (0.0, 0.0)], line, 12)
        p.part(ell(0, -0.52, 0.13, 0.2), fur, rim=0.03)
        stubs(p, [(-0.2, -0.18), (0.2, -0.18), (-0.2, 0.14), (0.2, 0.14)], [], C('5a5a5a'), (0.06, 0.045))
        merged(p, [lambda e: ell(0, -0.04, 0.18 - e, 0.32 - e, 0, 80), lambda e: ell(0, 0.3, 0.12 - e, 0.11 - e)], fur)
        p.part([(-0.08, 0.38), (-0.12, 0.66), (0.12, 0.66), (0.08, 0.38)], bill, lambda d, p: p.line([(-0.11, 0.64), (0.11, 0.64)], dust, 12, d), rim=0.02)
        for s in (-1, 1): p.eye(s * 0.07, 0.32, 0.012, C('1a1a1a'))
make('Fish_Pit_ChalkCuttle', chalk_platypus, 0.55)

def needle_hornet(p, side):
    # a hornet as big as a dog: body banded silver and thread-red, smoky wings, great dark eyes, strong jaws, and a
    # sting drawn out long and fine as a darning needle with an eye at its root; stub legs
    silver, red, wing, eyec, needle = C('c0c8d0'), C('b02a2a'), C('a8b0c0', 150), C('2a1a1a'), C('e8ecf0')
    if side:
        for k, a in enumerate((-0.4, -0.7)): p.part(ell(-0.08 - k * 0.1, -0.24, 0.3, 0.08, a), wing, rim=0.02)
        p.line([(-0.6, 0.12), (-0.88, 0.2)], needle, 8)
        p.part(ell(-0.6, 0.12, 0.025, 0.018), C('1a1a1a'), rim=0.0)
        stubs(p, [(-0.02, 0.14), (0.14, 0.14), (0.24, 0.12)], [(0.06, 0.13)], red, (0.03, 0.05))
        p.part(ell(-0.34, 0.06, 0.28, 0.14, 0.15), silver, lambda d, p: [p.line([(x, -0.08), (x - 0.04, 0.2)], red, 30, d) for x in (-0.46, -0.3, -0.14)], rim=0.03)
        p.part(ell(0.08, 0.0, 0.12, 0.1), red, rim=0.03)
        p.part(ell(0.28, -0.02, 0.1, 0.1), silver, rim=0.03)
        p.part(ell(0.3, -0.04, 0.05, 0.07), eyec, rim=0.01)
        p.line([(0.36, 0.06), (0.42, 0.1)], C('3a2a20'), 10)
        p.line([(0.3, -0.12), (0.44, -0.28)], C('3a3a3a'), 6)
    else:
        for s in (-1, 1):
            for k, a in enumerate((0.3, 0.55)): p.part(ell(s * 0.26, 0.04 - k * 0.12, 0.26, 0.08, s * a), wing, rim=0.02)
        p.line([(0, -0.56), (0, -0.86)], needle, 8)
        stubs(p, [(-0.12, 0.02), (0.12, 0.02), (-0.12, 0.14), (0.12, 0.14)], [], red, (0.05, 0.03))
        p.part(ell(0, -0.3, 0.14, 0.28), silver, lambda d, p: [p.line([(-0.14, y), (0.14, y)], red, 30, d) for y in (-0.44, -0.3, -0.16)], rim=0.03)
        p.part(ell(0, 0.08, 0.1, 0.12), red, rim=0.03)
        p.part(ell(0, 0.28, 0.1, 0.09), silver, rim=0.03)
        for s in (-1, 1):
            p.part(ell(s * 0.07, 0.3, 0.04, 0.06), eyec, rim=0.01)
            p.line([(s * 0.04, 0.36), (s * 0.14, 0.52)], C('3a3a3a'), 6)
make('Fish_Pit_NeedleShark', needle_hornet, 0.55)

def bolt_merino(p, side):
    # a merino ram as big as a hay cart: a fleece so deep it hangs off it in folds like a bolt of cloth, brown tweed
    # with a faint herringbone, a length of it unrolling off the back onto the floor, a pale face, great curling
    # horns; stub legs
    tweed, fold, herring, face, horn = C('8a6a48'), C('6a5038'), C('a8886a'), C('ece4d4'), C('c8b898')
    if side:
        p.part([(-0.42, 0.06), (-0.88, 0.3), (-0.62, 0.34), (-0.3, 0.2)], tweed, lambda d, p: [p.line([(-0.8 + k * 0.08, 0.3), (-0.76 + k * 0.08, 0.24)], herring, 5, d) for k in range(6)], rim=0.03)
        stubs(p, [(-0.24, 0.3), (0.16, 0.3)], [(-0.16, 0.29), (0.24, 0.29)], C('3a3430'), (0.05, 0.05))
        def deco(d, p):
            for k in range(6): p.line([(-0.42, -0.12 + k * 0.07), (0.24, -0.12 + k * 0.07)], fold, 8, d)
            for x in [-0.4 + k * 0.08 for k in range(9)]:
                for y in (-0.08, 0.06, 0.18): p.line([(x, y), (x + 0.03, y - 0.03)], herring, 4, d)
        merged(p, [lambda e: ell(-0.08, 0.04, 0.4 - e, 0.28 - e, 0, 80)], tweed, deco)
        p.part(ell(0.38, -0.06, 0.12, 0.1, 0.2), face, rim=0.03)
        p.part(tube(path(lambda u: (0.32 + 0.12 * math.cos(u * 5.2), -0.12 + 0.1 * math.sin(u * 5.2) * (1 - u * 0.4)), 16), taper(16, 0.05, 0.025)), horn, rim=0.02)
        p.eye(0.42, -0.08, 0.014, C('1a1a1a'))
    else:
        p.part([(-0.1, -0.4), (-0.24, -0.88), (0.24, -0.88), (0.1, -0.4)], tweed, lambda d, p: [p.line([(-0.2, y), (0.2, y)], herring, 5, d) for y in (-0.5, -0.62, -0.74, -0.84)], rim=0.03)
        stubs(p, [(-0.24, -0.2), (0.24, -0.2), (-0.24, 0.16), (0.24, 0.16)], [], C('3a3430'), (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.3 - e, 0.42 - e, 0, 80)], tweed,
               lambda d, p: [p.line([(x, -0.4), (x, 0.3)], fold, 8, d) for x in (-0.2, -0.1, 0.0, 0.1, 0.2)])
        p.part(ell(0, 0.44, 0.1, 0.12), face, rim=0.03)
        for s in (-1, 1):
            p.part(tube(path(lambda u: (s * (0.12 + 0.1 * math.sin(u * 4.6)), 0.4 + 0.12 * math.cos(u * 4.6)), 14), taper(14, 0.05, 0.025)), horn, rim=0.02)
            p.eye(s * 0.05, 0.48, 0.012, C('1a1a1a'))
make('Fish_Pit_BoltWhale', bolt_merino, 0.55)

# ------------------------------------------------------------------ redesign 28 (9 Dec): the drowned park
def cornet_goose(p, side):
    # a park goose: grey-brown body barred paler, a long black neck with a white chin strap, a black head, a bill of
    # shining brass flared at the end like the bell of a cornet, a white rump under a dark tail; stub feet
    body, bar, black, white, brass = C('8a7c6a'), C('b0a490'), C('1e1c1a'), C('f4f2ee'), C('e8b830')
    if side:
        p.part([(-0.3, 0.0), (-0.5, -0.04), (-0.48, 0.1), (-0.3, 0.12)], black, rim=0.03)
        stubs(p, [(-0.04, 0.28)], [(0.04, 0.27)], C('2a2a2a'), (0.04, 0.05))
        merged(p, [lambda e: ell(-0.06, 0.08, 0.3 - e, 0.18 - e, 0, 80)], body,
               lambda d, p: [p.line([(x, -0.04), (x - 0.06, 0.2)], bar, 12, d) for x in (-0.24, -0.12, 0.0, 0.12)] + [p.line([(-0.3, 0.2), (0.1, 0.22)], white, 24, d)])
        p.part(tube([(0.18, 0.0), (0.26, -0.24), (0.3, -0.42)], [0.06, 0.045, 0.045]), black, rim=0.03)
        p.part(ell(0.33, -0.46, 0.08, 0.06), black, rim=0.03)
        p.part(ell(0.3, -0.4, 0.04, 0.03, 0.4), white, rim=0.0)
        p.part([(0.39, -0.48), (0.5, -0.47), (0.56, -0.52), (0.56, -0.4), (0.5, -0.45), (0.39, -0.44)], brass, rim=0.015)
        p.eye(0.35, -0.48, 0.012, C('f0f0f0'))
    else:
        p.part([(-0.08, -0.28), (-0.12, -0.46), (0.12, -0.46), (0.08, -0.28)], black, rim=0.03)
        merged(p, [lambda e: ell(0, -0.02, 0.18 - e, 0.3 - e, 0, 80)], body,
               lambda d, p: [p.line([(-0.18, y), (0.18, y)], bar, 12, d) for y in (-0.18, -0.06, 0.06)])
        p.part(tube([(0, 0.2), (0, 0.44)], [0.05, 0.045]), black, rim=0.03)
        p.part(ell(0, 0.48, 0.06, 0.07), black, lambda d, p: p.line([(-0.05, 0.44), (0.05, 0.44)], white, 16, d), rim=0.03)
        p.part([(-0.025, 0.54), (-0.03, 0.62), (-0.06, 0.68), (0.06, 0.68), (0.03, 0.62), (0.025, 0.54)], brass, rim=0.015)
        for s in (-1, 1): p.eye(s * 0.04, 0.5, 0.011, C('f0f0f0'))
make('Fish_Pit_CornetCrab', cornet_goose, 0.55)

def sheet_music_butterfly(p, side):
    # a paper kite butterfly: broad thin rice-paper wings, cream-white, ruled with fine dark veins like the lines of a
    # stave and spotted with round dark spots on the lines like notes; a slim dark body, long clubbed antennae
    paper, line, note, body = C('f6f0e0'), C('4a4038'), C('1a1614'), C('2a2420')
    def wing(cx, cy, rx, ry, a):
        def d_(d, p):
            ca, sa = math.cos(a), math.sin(a)
            for j in range(-2, 3):
                v = j * ry * 0.3
                p.line([(cx - rx * 0.8 * ca - v * sa, cy - rx * 0.8 * sa + v * ca), (cx + rx * 0.8 * ca - v * sa, cy + rx * 0.8 * sa + v * ca)], line, 4, d)
            for k, (u, j) in enumerate(((-0.5, -2), (-0.2, 1), (0.1, -1), (0.4, 2), (0.6, 0), (-0.3, 0))):
                v = j * ry * 0.3
                p.dot(cx + rx * u * ca - v * sa, cy + rx * u * sa + v * ca, 0.024, note, d)
        p.part(ell(cx, cy, rx, ry, a), paper, d_, rim=0.02)
    if side:
        wing(-0.04, -0.3, 0.34, 0.2, -1.3); wing(-0.16, -0.18, 0.24, 0.14, -1.0)
        p.part(tube([(-0.3, 0.04), (0.0, 0.02), (0.18, 0.0)], [0.025, 0.04, 0.04]), body, rim=0.02)
        p.dot(0.22, -0.01, 0.04, body)
        p.line(path(lambda u: (0.24 + 0.24 * u, -0.04 - 0.24 * u), 6), body, 5); p.dot(0.48, -0.28, 0.02, body)
        stubs(p, [(0.04, 0.06), (0.12, 0.06)], [], body, (0.015, 0.03))
    else:
        for s in (-1, 1):
            wing(s * 0.34, 0.12, 0.36, 0.22, s * 0.25)
            wing(s * 0.26, -0.26, 0.26, 0.16, -s * 0.3)
        p.part(tube([(0, -0.4), (0, 0.0), (0, 0.24)], [0.025, 0.04, 0.04]), body, rim=0.02)
        p.dot(0, 0.28, 0.04, body)
        for s in (-1, 1):
            p.line([(s * 0.02, 0.3), (s * 0.16, 0.56)], body, 5); p.dot(s * 0.16, 0.56, 0.02, body)
make('Fish_Pit_SheetMusicJelly', sheet_music_butterfly, 0.6)

def park_bench_wombat(p, side):
    # a wombat: broad, square and very slow, coarse brown fur with a green tinge lying in long straight lines like the
    # slats of a park bench, a flat hard rump with a little brass plaque on it, a big blunt head with a bare nose and
    # small rounded ears; stub legs
    fur, slat, dark, brass, nose = C('6a5a40'), C('8a7a58'), C('3a3020'), C('e0b840'), C('2a2420')
    rnd = __import__('random').Random(2803)
    if side:
        stubs(p, [(-0.28, 0.26), (0.16, 0.26)], [(-0.2, 0.25), (0.24, 0.25)], dark, (0.06, 0.05))
        merged(p, [lambda e: ell(-0.08, 0.06, 0.38 - e, 0.21 - e, 0, 80), lambda e: ell(0.34, 0.0, 0.19 - e, 0.17 - e)], fur,
               lambda d, p: [p.line([(-0.42, y), (0.18, y + 0.01)], slat, 10, d) for y in (-0.08, 0.0, 0.08)] + [p.line([(x, 0.18), (x - 0.03, 0.24)], dark, 5, d) for x in (-0.3, -0.1, 0.1)])
        p.part([(-0.47, -0.02), (-0.4, -0.03), (-0.4, 0.07), (-0.47, 0.07)], brass, rim=0.012)
        p.part(ell(0.28, -0.17, 0.05, 0.045), fur, lambda d, p: p.dot(0.28, -0.17, 0.02, dark, d), rim=0.02)
        p.part(ell(0.52, 0.04, 0.06, 0.06), nose, rim=0.02)
        p.eye(0.4, -0.04, 0.015, C('1a1a1a'))
    else:
        stubs(p, [(-0.24, -0.22), (0.24, -0.22), (-0.24, 0.14), (0.24, 0.14)], [], dark, (0.06, 0.05))
        merged(p, [lambda e: ell(0, -0.08, 0.24 - e, 0.36 - e, 0, 80), lambda e: ell(0, 0.32, 0.18 - e, 0.16 - e)], fur,
               lambda d, p: [p.line([(x, -0.38), (x, 0.18)], slat, 10, d) for x in (-0.12, -0.04, 0.04, 0.12)])
        p.part([(-0.07, -0.42), (0.07, -0.42), (0.07, -0.36), (-0.07, -0.36)], brass, rim=0.012)
        for s in (-1, 1):
            p.part(ell(s * 0.14, 0.4, 0.045, 0.04), fur, lambda d, p, s=s: p.dot(s * 0.14, 0.4, 0.02, dark, d), rim=0.02)
            p.eye(s * 0.07, 0.4, 0.014, C('1a1a1a'))
        p.part(ell(0, 0.5, 0.07, 0.045), nose, rim=0.02)
make('Fish_Pit_BenchSnail', park_bench_wombat, 0.55)

def baton_mantis(p, side):
    # a praying mantis: slender and black as a conductor's tails, a long thorax rising up, a small triangular head
    # with big pale eyes, two long white forelegs held up in front like batons; wings folded along the back; stub legs
    black, sheen, white, eyec = C('1e1e22'), C('3a3a48'), C('f4f2ee'), C('c8d8a0')
    if side:
        p.part(ell(-0.3, 0.08, 0.32, 0.08, 0.05), black, lambda d, p: p.line([(-0.56, 0.06), (-0.06, 0.06)], sheen, 20, d), rim=0.03)
        stubs(p, [(-0.24, 0.16), (-0.06, 0.16)], [(-0.16, 0.16)], black, (0.025, 0.05))
        p.part(tube([(-0.02, 0.06), (0.14, -0.12), (0.22, -0.3)], [0.045, 0.035, 0.03]), black, rim=0.03)
        p.part([(0.18, -0.34), (0.3, -0.4), (0.3, -0.28)], black, rim=0.02)
        p.dot(0.26, -0.36, 0.03, eyec)
        for k in range(2):
            p.line([(0.16, -0.16 + k * 0.03), (0.3 + k * 0.04, -0.06 + k * 0.02), (0.52 + k * 0.04, -0.3 + k * 0.04)], white, 14)
    else:
        p.part(ell(0, -0.34, 0.1, 0.32), black, lambda d, p: p.line([(0, -0.6), (0, -0.08)], sheen, 20, d), rim=0.03)
        stubs(p, [(-0.1, -0.2), (0.1, -0.2), (-0.1, -0.04), (0.1, -0.04)], [], black, (0.05, 0.025))
        p.part(tube([(0, -0.02), (0, 0.26)], [0.04, 0.03]), black, rim=0.03)
        p.part([(-0.1, 0.3), (0.1, 0.3), (0, 0.4)], black, rim=0.02)
        for s in (-1, 1):
            p.dot(s * 0.07, 0.31, 0.03, eyec)
            p.line([(s * 0.03, 0.2), (s * 0.18, 0.32), (s * 0.12, 0.62)], white, 14)
make('Fish_Pit_BatonSquid', baton_mantis, 0.55)

def cymbal_cicada(p, side):
    # a cicada: stout and gold, broad head with wide-set dark eyes, clear wings veined in gold folded like a roof, and on
    # each side of the body a round shining plate like a little cymbal; stub legs
    gold, dark, wing, vein, plate, shine = C('c89a30'), C('5a4418'), C('e8f0f0', 140), C('e0b840'), C('f0c840'), C('fff0b0')
    if side:
        p.part([(0.1, -0.08), (-0.62, -0.02), (-0.56, 0.06), (0.1, 0.0)], wing, lambda d, p: [p.line([(0.06, -0.06), (-0.56, -0.02 + k * 0.02)], vein, 4, d) for k in range(3)], rim=0.02)
        stubs(p, [(-0.06, 0.14), (0.08, 0.14), (0.2, 0.12)], [], dark, (0.025, 0.04))
        merged(p, [lambda e: ell(-0.12, 0.04, 0.3 - e, 0.12 - e, 0, 80), lambda e: ell(0.24, 0.0, 0.12 - e, 0.12 - e)], gold,
               lambda d, p: [p.line([(x, -0.06), (x, 0.14)], dark, 6, d) for x in (-0.36, -0.28, -0.2, -0.12)])
        p.part(ell(0.02, 0.04, 0.08, 0.08), plate, lambda d, p: [p.dot(0.0, 0.02, 0.03, shine, d), p.line(ell(0.02, 0.04, 0.05, 0.05, 0, 14), C('a07820'), 4, d)], rim=0.02)
        p.dot(0.3, -0.04, 0.035, dark)
    else:
        for s in (-1, 1):
            p.part(ell(s * 0.12, -0.26, 0.1, 0.4, -s * 0.12), wing, lambda d, p, s=s: [p.line([(s * 0.1, 0.1), (s * 0.16, -0.62)], vein, 4, d), p.line([(s * 0.05, 0.06), (s * 0.08, -0.6)], vein, 4, d)], rim=0.02)
        stubs(p, [(-0.14, -0.04), (0.14, -0.04), (-0.14, 0.08), (0.14, 0.08)], [], dark, (0.04, 0.025))
        merged(p, [lambda e: ell(0, -0.06, 0.13 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.26, 0.16 - e, 0.1 - e)], gold)
        for s in (-1, 1):
            p.part(ell(s * 0.15, 0.0, 0.07, 0.07), plate, lambda d, p, s=s: p.dot(s * 0.14, 0.02, 0.026, shine, d), rim=0.02)
            p.dot(s * 0.13, 0.28, 0.035, dark)
make('Fish_Pit_CymbalCuttle', cymbal_cicada, 0.55)

def tuba_lion(p, side):
    # a lion: big and heavy, brass-gold, with a great dark mane whorled round the head and shoulders like the coiled
    # tubing of a tuba, a tufted tail, a broad muzzle; stub legs
    gold, mane, coil, muzzle, tuft = C('d8a040'), C('6a3a18'), C('8a5226'), C('f0d8a0'), C('4a2810')
    if side:
        p.part(tube([(-0.44, 0.0), (-0.64, 0.06), (-0.8, -0.04)], [0.04, 0.03, 0.025]), gold, rim=0.03)
        p.part(ell(-0.82, -0.06, 0.05, 0.05), tuft, rim=0.02)
        stubs(p, [(-0.3, 0.22), (0.16, 0.22)], [(-0.22, 0.21), (0.24, 0.21)], gold, (0.06, 0.06))
        merged(p, [lambda e: ell(-0.1, 0.04, 0.38 - e, 0.17 - e, 0, 80)], gold)
        p.part(ell(0.28, -0.04, 0.22, 0.22), mane, lambda d, p: [p.line(ell(0.28, -0.04, r, r, 0, 24, 0.0, 5.2), coil, 10, d) for r in (0.08, 0.14, 0.19)], rim=0.03)
        p.part(ell(0.4, 0.0, 0.11, 0.1), gold, rim=0.03)
        p.part(ell(0.48, 0.04, 0.06, 0.045), muzzle, rim=0.02)
        p.eye(0.42, -0.04, 0.015, C('2a2010'))
        p.dot(0.53, 0.02, 0.016, C('3a2010'))
    else:
        p.part(tube([(0, -0.44), (0.06, -0.66), (0, -0.82)], [0.04, 0.03, 0.025]), gold, rim=0.03)
        p.part(ell(0, -0.84, 0.05, 0.05), tuft, rim=0.02)
        stubs(p, [(-0.18, -0.28), (0.18, -0.28), (-0.18, 0.1), (0.18, 0.1)], [], gold, (0.06, 0.06))
        merged(p, [lambda e: ell(0, -0.08, 0.17 - e, 0.38 - e, 0, 80)], gold)
        p.part(ell(0, 0.26, 0.24, 0.22), mane, lambda d, p: [p.line(ell(0, 0.26, r, r * 0.9, 0, 24, 0.3, 5.6), coil, 10, d) for r in (0.1, 0.16, 0.21)], rim=0.03)
        p.part(ell(0, 0.34, 0.11, 0.11), gold, rim=0.03)
        p.part(ell(0, 0.42, 0.06, 0.045), muzzle, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.05, 0.36, 0.013, C('2a2010'))
make('Fish_Pit_TubaShark', tuba_lion, 0.55)

def euphonium_parasaurolophus(p, side):
    # a parasaurolophus: a duck-billed dinosaur, silver-grey dappled with soft light like a polished euphonium, a long
    # hollow crest curving back from the head like brass tubing, a broad flat beak, a deep tail; stub legs
    silver, dapple, crest, beak, belly = C('a8b0b8'), C('d8e0e8'), C('c8a050'), C('7a7060'), C('d0d4d8')
    rnd = __import__('random').Random(2807)
    if side:
        p.part(tube([(-0.3, 0.02), (-0.6, 0.0), (-0.86, -0.06)], [0.13, 0.08, 0.02]), silver, rim=0.03)
        stubs(p, [(-0.2, 0.24), (0.1, 0.24)], [(-0.12, 0.23), (0.18, 0.23)], C('6a7078'), (0.06, 0.06))
        dp = [(rnd.uniform(-0.4, 0.2), rnd.uniform(-0.12, 0.1)) for i in range(16)]
        merged(p, [lambda e: ell(-0.1, 0.04, 0.34 - e, 0.2 - e, 0, 80), lambda e: tube([(0.16, -0.04), (0.32, -0.22), (0.42, -0.36)], [0.1 - e, 0.07 - e, 0.06 - e])], silver,
               lambda d, p: [p.dot(x, y, 0.025, dapple, d) for x, y in dp] + [p.line([(-0.36, 0.18), (0.14, 0.16)], belly, 24, d)])
        p.part(ell(0.46, -0.38, 0.09, 0.07), silver, rim=0.03)
        p.part([(0.52, -0.4), (0.66, -0.36), (0.66, -0.3), (0.52, -0.34)], beak, rim=0.02)
        p.part(tube([(0.44, -0.44), (0.3, -0.56), (0.12, -0.62)], [0.035, 0.03, 0.025]), crest, lambda d, p: p.line([(0.4, -0.48), (0.16, -0.6)], C('f0d890'), 8, d), rim=0.02)
        p.eye(0.47, -0.4, 0.014, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.3), (0.06, -0.6), (0, -0.86)], [0.13, 0.08, 0.02]), silver, rim=0.03)
        stubs(p, [(-0.2, -0.16), (0.2, -0.16), (-0.16, 0.12), (0.16, 0.12)], [], C('6a7078'), (0.06, 0.06))
        dp = [(rnd.uniform(-0.14, 0.14), rnd.uniform(-0.36, 0.14)) for i in range(16)]
        merged(p, [lambda e: ell(0, -0.08, 0.2 - e, 0.32 - e, 0, 80), lambda e: tube([(0, 0.2), (0, 0.44)], [0.09 - e, 0.06 - e])], silver,
               lambda d, p: [p.dot(x, y, 0.025, dapple, d) for x, y in dp])
        p.part(tube([(0, 0.52), (0, 0.3), (0, 0.12)], [0.035, 0.03, 0.025]), crest, rim=0.02)
        p.part(ell(0, 0.5, 0.08, 0.08), silver, rim=0.03)
        p.part([(-0.06, 0.56), (0.06, 0.56), (0.07, 0.66), (-0.07, 0.66)], beak, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.06, 0.52, 0.012, C('1a1a1a'))
make('Fish_Pit_EuphoniumWhale', euphonium_parasaurolophus, 0.55)

# ------------------------------------------------------------------ redesign 29 (9 Dec): the drowned telephone exchange
def jack_woodpecker(p, side):
    # a woodpecker: clinging upright, barred black and white on the back, a brass-yellow crown, a pale face with a
    # black stripe, and a long straight bill tipped like a jack plug; a stiff black tail it props itself on; stub feet
    black, white, brass, face, bill, tip = C('1c1c1e'), C('f0eee8'), C('e8b830'), C('e8e2d4'), C('5a5a60'), C('d8b040')
    if side:
        p.part([(-0.06, 0.2), (-0.16, 0.52), (-0.06, 0.54), (0.02, 0.24)], black, rim=0.03)
        stubs(p, [(0.08, 0.2)], [(0.14, 0.16)], C('3a3a3a'), (0.035, 0.04))
        merged(p, [lambda e: ell(0.02, 0.0, 0.13 - e, 0.28 - e, 0.25, 80)], black,
               lambda d, p: [p.line([(-0.1, y), (0.06, y + 0.03)], white, 12, d) for y in (-0.12, -0.02, 0.08, 0.18)])
        p.part(ell(0.1, -0.32, 0.12, 0.11), face, lambda d, p: p.line([(0.02, -0.3), (0.2, -0.28)], black, 10, d), rim=0.03)
        p.part(ell(0.06, -0.42, 0.1, 0.05, 0.2), brass, rim=0.02)
        p.part([(0.2, -0.34), (0.5, -0.33), (0.5, -0.3), (0.2, -0.29)], bill, rim=0.012)
        p.part(ell(0.52, -0.315, 0.03, 0.022), tip, rim=0.01)
        p.eye(0.13, -0.35, 0.016, C('1a1a1a'))
    else:
        p.part([(-0.06, -0.3), (-0.08, -0.56), (0.08, -0.56), (0.06, -0.3)], black, rim=0.03)
        stubs(p, [(-0.12, -0.08), (0.12, -0.08)], [], C('3a3a3a'), (0.04, 0.035))
        merged(p, [lambda e: ell(0, -0.04, 0.15 - e, 0.28 - e, 0, 80)], black,
               lambda d, p: [p.line([(-0.13, y), (0.13, y)], white, 12, d) for y in (-0.18, -0.08, 0.02, 0.12)])
        p.part(ell(0, 0.3, 0.11, 0.11), face, lambda d, p: [p.line([(s * 0.04, 0.24), (s * 0.1, 0.34)], black, 9, d) for s in (-1, 1)], rim=0.03)
        p.part(ell(0, 0.3, 0.07, 0.09), brass, rim=0.02)
        p.part([(-0.02, 0.4), (-0.02, 0.66), (0.02, 0.66), (0.02, 0.4)], bill, rim=0.012)
        p.part(ell(0, 0.68, 0.025, 0.03), tip, rim=0.01)
        for s in (-1, 1): p.eye(s * 0.08, 0.32, 0.014, C('1a1a1a'))
make('Fish_Pit_JackCrab', jack_woodpecker, 0.55)

def cord_velvet_worm(p, side):
    # a velvet worm: long, soft and velvety, dark brown ringed paler like a coiled telephone cord, rows of little stub
    # legs, two feelers, and two pale sticky cords looping out from beside its mouth
    body, ring, legc, cord, feel = C('4a3428'), C('7a5a44'), C('5e4434'), C('e8e0c8', 220), C('6a4c3a')
    if side:
        p.line(path(lambda u: (0.36 + 0.2 * u, 0.06 + 0.12 * math.sin(u * 7) + 0.1 * u), 20), cord, 7)
        p.line(path(lambda u: (0.36 + 0.16 * u, 0.04 - 0.18 * u + 0.06 * math.sin(u * 8)), 20), cord, 7)
        stubs(p, [(x, 0.12) for x in (-0.4, -0.28, -0.16, -0.04, 0.08, 0.2)], [(x + 0.06, 0.1) for x in (-0.4, -0.28, -0.16, -0.04, 0.08)], legc, (0.025, 0.035))
        merged(p, [lambda e: tube([(-0.5, 0.04), (-0.2, 0.0), (0.1, 0.02), (0.34, 0.0)], [0.05 - e, 0.08 - e, 0.08 - e, 0.06 - e])], body,
               lambda d, p: [p.line([(x, -0.07), (x, 0.09)], ring, 6, d) for x in [-0.46 + 0.06 * k for k in range(13)]])
        p.line([(0.34, -0.04), (0.46, -0.14)], feel, 7); p.line([(0.32, -0.05), (0.42, -0.18)], feel, 6)
        p.eye(0.33, -0.02, 0.01, C('101010'))
    else:
        for s in (-1, 1):
            p.line(path(lambda u, s=s: (s * (0.04 + 0.22 * u + 0.05 * math.sin(u * 9)), 0.42 + 0.22 * u), 20), cord, 7)
        stubs(p, [(s * 0.09, y) for y in (-0.42, -0.28, -0.14, 0.0, 0.14, 0.28) for s in (-1, 1)], [], legc, (0.035, 0.022))
        merged(p, [lambda e: tube([(0, -0.56), (0.02, -0.2), (-0.02, 0.14), (0, 0.4)], [0.05 - e, 0.08 - e, 0.08 - e, 0.06 - e])], body,
               lambda d, p: [p.line([(-0.08, y), (0.08, y)], ring, 6, d) for y in [-0.5 + 0.07 * k for k in range(13)]])
        for s in (-1, 1): p.line([(s * 0.03, 0.42), (s * 0.12, 0.54)], feel, 7)
make('Fish_Pit_CordJelly', cord_velvet_worm, 0.55)

def bakelite_jerboa(p, side):
    # a jerboa: a small glossy-black body like bakelite, a sandy-pale belly, huge round-tipped ears like the two ends
    # of a receiver, big eyes, a very long thin tail with a black-and-white tuft; big hind stubs
    black, gloss, belly, ear, tuft = C('1a1a1c'), C('4a4a52'), C('d8c8a8'), C('2a2a2e'), C('f0eee8')
    if side:
        p.line(path(lambda u: (-0.18 - 0.52 * u, 0.1 - 0.12 * math.sin(u * 2.5)), 16), black, 9)
        p.part(ell(-0.74, 0.02, 0.06, 0.04, 0.3), tuft, lambda d, p: p.dot(-0.72, 0.02, 0.025, black, d), rim=0.015)
        stubs(p, [(-0.08, 0.26)], [(0.0, 0.24)], black, (0.08, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.08, 0.2 - e, 0.17 - e, 0, 80), lambda e: ell(0.18, -0.06, 0.11 - e, 0.1 - e)], black,
               lambda d, p: [p.line(ell(-0.06, 0.04, 0.12, 0.08, 0, 16, 3.6, 5.0), gloss, 12, d), p.part(ell(0.0, 0.2, 0.12, 0.05), belly, None, 0.0)])
        for k, a in ((0, -1.9), (1, -1.35)):
            p.part(ell(0.1 + k * 0.08, -0.28, 0.16, 0.06, a), ear, lambda d, p, k=k, a=a: p.dot(0.1 + k * 0.08 + 0.05 * math.cos(a), -0.28 + 0.05 * math.sin(a), 0.03, C('8a6a6a'), d), rim=0.02)
        p.eye(0.22, -0.08, 0.026, C('0a0a0a'))
        p.dot(0.29, -0.03, 0.012, C('c08080'))
    else:
        p.line(path(lambda u: (0.08 * math.sin(u * 4), -0.2 - 0.48 * u), 16), black, 9)
        p.part(ell(0.0, -0.72, 0.04, 0.06), tuft, rim=0.015)
        stubs(p, [(-0.14, -0.1), (0.14, -0.1)], [], black, (0.04, 0.08))
        merged(p, [lambda e: ell(0, -0.02, 0.15 - e, 0.2 - e, 0, 80), lambda e: ell(0, 0.22, 0.11 - e, 0.11 - e)], black,
               lambda d, p: p.line(ell(0, -0.02, 0.09, 0.12, 0, 16, 1.0, 2.6), gloss, 12, d))
        for s in (-1, 1):
            p.part(ell(s * 0.12, 0.4, 0.06, 0.17, -s * 0.35), ear, lambda d, p, s=s: p.dot(s * 0.14, 0.44, 0.03, C('8a6a6a'), d), rim=0.02)
            p.eye(s * 0.07, 0.26, 0.022, C('0a0a0a'))
make('Fish_Pit_BakeliteSnail', bakelite_jerboa, 0.55)

def dial_kinkajou(p, side):
    # a kinkajou: honey-gold and soft, hanging by a long gripping tail curled over a cord, a round flat face with a
    # ring of darker spots round it like the finger holes of a dial, small round ears, short stub limbs
    gold, dark, ring, face, cordc = C('c89048'), C('8a5a28'), C('5a3818'), C('e0b070'), C('2a2a2a')
    if side:
        p.line([(-0.6, -0.56), (0.5, -0.56)], cordc, 10)
        p.part(tube([(-0.26, -0.02), (-0.4, -0.3), (-0.3, -0.5), (-0.18, -0.54)], [0.05, 0.04, 0.03, 0.025]), gold, rim=0.03)
        stubs(p, [(-0.14, 0.16), (0.12, 0.16)], [(-0.06, 0.15), (0.2, 0.14)], dark, (0.04, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.26 - e, 0.14 - e, 0, 80)], gold)
        p.part(ell(0.3, 0.0, 0.16, 0.16), gold, lambda d, p: [p.dot(0.3 + 0.12 * math.cos(a), 0.12 * math.sin(a), 0.022, ring, d) for a in [0.9 + 0.5 * k for k in range(10)]] + [p.part(ell(0.3, 0.0, 0.08, 0.08), face, None, 0.0)], rim=0.03)
        p.part(ell(0.24, -0.15, 0.04, 0.035), dark, rim=0.02)
        p.eye(0.33, -0.02, 0.018, C('1a1008'))
        p.dot(0.38, 0.04, 0.016, C('2a1a10'))
    else:
        p.part(tube([(0, -0.2), (0.08, -0.46), (-0.04, -0.66)], [0.05, 0.04, 0.03]), gold, rim=0.03)
        stubs(p, [(-0.15, -0.12), (0.15, -0.12), (-0.15, 0.08), (0.15, 0.08)], [], dark, (0.05, 0.04))
        merged(p, [lambda e: ell(0, -0.02, 0.15 - e, 0.24 - e, 0, 80)], gold)
        p.part(ell(0, 0.3, 0.16, 0.16), gold, lambda d, p: [p.dot(0.12 * math.cos(a), 0.3 + 0.12 * math.sin(a), 0.022, ring, d) for a in [-0.6 + 0.5 * k for k in range(10)]] + [p.part(ell(0, 0.3, 0.08, 0.08), face, None, 0.0)], rim=0.03)
        for s in (-1, 1):
            p.part(ell(s * 0.15, 0.42, 0.04, 0.035), dark, rim=0.02)
            p.eye(s * 0.04, 0.32, 0.016, C('1a1008'))
make('Fish_Pit_DialSquid', dial_kinkajou, 0.55)

def lamp_nightjar(p, side):
    # a nightjar: flat and soft, mottled grey and brown like old linoleum, long pointed wings and tail, a tiny bill on a
    # wide flat head, and great round eyes that shine amber like switchboard lamps; tiny stub feet
    body, mott, dark, amber, glow = C('7a7062'), C('a89c88'), C('4a4238'), C('f0a020'), C('ffe080')
    rnd = __import__('random').Random(2905)
    def mottle(d, p, x0, x1, y0, y1):
        for _ in range(14): p.dot(rnd.uniform(x0, x1), rnd.uniform(y0, y1), rnd.uniform(0.012, 0.024), mott if rnd.random() < 0.6 else dark, d)
    if side:
        p.part([(-0.2, 0.0), (-0.5, 0.0), (-0.52, 0.08), (-0.2, 0.08)], dark, rim=0.02)
        stubs(p, [(0.0, 0.14)], [(0.06, 0.13)], dark, (0.02, 0.025))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.26 - e, 0.11 - e, 0, 80), lambda e: ell(0.24, -0.02, 0.12 - e, 0.1 - e)], body,
               lambda d, p: mottle(d, p, -0.26, 0.3, -0.08, 0.1))
        p.part([(0.08, -0.08), (-0.2, -0.1), (-0.42, -0.04), (-0.4, 0.02), (0.06, 0.02)], C('6a6254'), lambda d, p: mottle(d, p, -0.36, 0.04, -0.06, 0.0), rim=0.02)
        p.dot(0.27, -0.05, 0.05, amber); p.dot(0.28, -0.06, 0.026, glow)
        p.part([(0.34, -0.01), (0.39, 0.0), (0.34, 0.02)], dark, rim=0.01)
    else:
        for s in (-1, 1):
            p.part([(s * 0.08, 0.14), (s * 0.3, 0.06), (s * 0.48, -0.16), (s * 0.44, -0.24), (s * 0.24, -0.12), (s * 0.08, -0.1)], C('6a6254'), lambda d, p, s=s: mottle(d, p, min(s * 0.1, s * 0.5), max(s * 0.1, s * 0.5), -0.12, 0.06), rim=0.02)
        p.part([(-0.08, -0.22), (-0.1, -0.5), (0.1, -0.5), (0.08, -0.22)], dark, rim=0.02)
        merged(p, [lambda e: ell(0, -0.04, 0.12 - e, 0.24 - e, 0, 80), lambda e: ell(0, 0.24, 0.14 - e, 0.1 - e)], body,
               lambda d, p: mottle(d, p, -0.1, 0.1, -0.24, 0.3))
        for s in (-1, 1): p.dot(s * 0.09, 0.26, 0.045, amber); p.dot(s * 0.09, 0.27, 0.022, glow)
        p.part([(-0.02, 0.33), (0, 0.37), (0.02, 0.33)], dark, rim=0.01)
make('Fish_Pit_LampCuttle', lamp_nightjar, 0.55)

def party_line_serval(p, side):
    # a serval: tall and slender, gold with rows of black spots and stripes, a small head and enormous round ears with
    # a white spot on the back of each, a short black-ringed tail; long stub legs
    gold, spot, white, muzzle = C('d8a850'), C('1e1a14'), C('f4f0e4'), C('f0dcb0')
    rnd = __import__('random').Random(2906)
    if side:
        p.part(tube([(-0.36, -0.02), (-0.54, 0.06)], [0.04, 0.035]), gold, lambda d, p: [p.line([(x, -0.02), (x, 0.08)], spot, 8, d) for x in (-0.44, -0.5)], rim=0.03)
        stubs(p, [(-0.28, 0.24), (0.14, 0.24)], [(-0.2, 0.23), (0.22, 0.23)], gold, (0.045, 0.1))
        merged(p, [lambda e: ell(-0.08, 0.04, 0.3 - e, 0.13 - e, 0, 80)], gold,
               lambda d, p: [p.line([(-0.2 + k * 0.1, -0.08), (-0.18 + k * 0.1, -0.02)], spot, 8, d) for k in range(4)] + [p.dot(rnd.uniform(-0.34, 0.16), rnd.uniform(0.0, 0.12), 0.022, spot, d) for _ in range(12)])
        p.part(tube([(0.18, -0.02), (0.3, -0.16)], [0.07, 0.06]), gold, rim=0.03)
        p.part(ell(0.36, -0.2, 0.1, 0.08), gold, rim=0.03)
        for k in (0, 1):
            p.part(ell(0.3 + k * 0.08, -0.32, 0.07, 0.12, -0.1 + k * 0.2), gold, lambda d, p, k=k: [p.line(ell(0.3 + k * 0.08, -0.32, 0.07, 0.12, -0.1 + k * 0.2, 18), spot, 8, d), p.dot(0.29 + k * 0.08, -0.34, 0.024, white, d)], rim=0.03)
        p.part(ell(0.45, -0.17, 0.05, 0.035), muzzle, rim=0.02)
        p.eye(0.4, -0.22, 0.015, C('c8a020'))
        p.dot(0.5, -0.18, 0.012, C('2a1a10'))
    else:
        p.part(tube([(0, -0.36), (0.03, -0.56)], [0.04, 0.035]), gold, lambda d, p: [p.line([(-0.04, y), (0.06, y)], spot, 8, d) for y in (-0.46, -0.52)], rim=0.03)
        stubs(p, [(-0.14, -0.24), (0.14, -0.24), (-0.14, 0.14), (0.14, 0.14)], [], gold, (0.05, 0.06))
        merged(p, [lambda e: ell(0, -0.04, 0.13 - e, 0.3 - e, 0, 80)], gold,
               lambda d, p: [p.line([(x, -0.3), (x, 0.2)], spot, 7, d) for x in (-0.04, 0.04)] + [p.dot(rnd.uniform(-0.11, 0.11), rnd.uniform(-0.3, 0.2), 0.02, spot, d) for _ in range(10)])
        p.part(ell(0, 0.32, 0.1, 0.1), gold, rim=0.03)
        for s in (-1, 1):
            p.part(ell(s * 0.16, 0.46, 0.09, 0.13, s * 0.3), gold, lambda d, p, s=s: [p.line(ell(s * 0.16, 0.46, 0.09, 0.13, s * 0.3, 18), spot, 8, d), p.dot(s * 0.17, 0.46, 0.03, white, d)], rim=0.03)
            p.eye(s * 0.04, 0.34, 0.014, C('c8a020'))
        p.part(ell(0, 0.41, 0.045, 0.035), muzzle, rim=0.02)
make('Fish_Pit_PartyLineShark', party_line_serval, 0.55)

def trunk_call_macrauchenia(p, side):
    # a macrauchenia: big-bodied and long-necked like a camel, shaggy grey-brown banded faintly paler like a coil of
    # cable, a small head with a short drooping trunk; heavy stub legs
    body, band, dark, trunk = C('7a6a58'), C('988a74'), C('4a3e32'), C('6a5a4a')
    if side:
        p.part(tube([(-0.42, -0.02), (-0.52, 0.12)], [0.035, 0.025]), dark, rim=0.03)
        stubs(p, [(-0.3, 0.26), (0.14, 0.26)], [(-0.22, 0.25), (0.22, 0.25)], dark, (0.07, 0.08))
        merged(p, [lambda e: ell(-0.08, 0.06, 0.36 - e, 0.2 - e, 0, 80), lambda e: tube([(0.18, 0.0), (0.32, -0.26), (0.36, -0.46)], [0.1 - e, 0.07 - e, 0.06 - e])], body,
               lambda d, p: [p.line([(x, -0.12), (x - 0.04, 0.24)], band, 12, d) for x in (-0.3, -0.18, -0.06, 0.06)] + [p.line([(0.22 + k * 0.03, -0.06 - k * 0.1), (0.36 + k * 0.01, -0.08 - k * 0.1)], band, 9, d) for k in range(4)])
        p.part(ell(0.42, -0.5, 0.1, 0.07, 0.1), body, rim=0.03)
        p.part(tube([(0.5, -0.5), (0.6, -0.46), (0.62, -0.36)], [0.035, 0.028, 0.022]), trunk, rim=0.02)
        p.part(ell(0.38, -0.58, 0.03, 0.04), dark, rim=0.02)
        p.eye(0.44, -0.53, 0.013, C('1a1410'))
    else:
        p.part(tube([(0, -0.4), (0.03, -0.54)], [0.035, 0.025]), dark, rim=0.03)
        stubs(p, [(-0.2, -0.26), (0.2, -0.26), (-0.2, 0.12), (0.2, 0.12)], [], dark, (0.08, 0.07))
        merged(p, [lambda e: ell(0, -0.06, 0.2 - e, 0.36 - e, 0, 80), lambda e: tube([(0, 0.2), (0, 0.46)], [0.09 - e, 0.06 - e])], body,
               lambda d, p: [p.line([(-0.2, y), (0.2, y)], band, 12, d) for y in (-0.26, -0.14, -0.02, 0.1)])
        p.part(ell(0, 0.52, 0.08, 0.09), body, rim=0.03)
        p.part(tube([(0, 0.58), (0.02, 0.7), (0.06, 0.76)], [0.035, 0.028, 0.022]), trunk, rim=0.02)
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.48, 0.03, 0.04), dark, rim=0.02)
            p.eye(s * 0.05, 0.54, 0.012, C('1a1410'))
make('Fish_Pit_TrunkCallWhale', trunk_call_macrauchenia, 0.6)

# ------------------------------------------------------------------ redesign 30 (9 Dec): the drowned printing works
def type_packrat(p, side):
    # a packrat (woodrat): soft grey-brown, pale below, big round ears, big dark eyes, a long furry tail, and a little
    # block of lead type held in its teeth; stub feet
    fur, belly, ear, lead, face = C('8a7a68'), C('d8d0c0'), C('b89a8a'), C('9aa0a8'), C('3a3430')
    if side:
        p.part(tube([(-0.2, 0.06), (-0.42, 0.12), (-0.62, 0.06)], [0.04, 0.035, 0.03]), fur, rim=0.03)
        stubs(p, [(-0.1, 0.18), (0.12, 0.18)], [(-0.04, 0.17), (0.18, 0.17)], C('c8b8a8'), (0.035, 0.035))
        merged(p, [lambda e: ell(-0.02, 0.06, 0.22 - e, 0.13 - e, 0, 80), lambda e: ell(0.22, 0.0, 0.11 - e, 0.09 - e, 0.2)], fur,
               lambda d, p: p.line([(-0.18, 0.16), (0.2, 0.08)], belly, 14, d))
        p.part(ell(0.17, -0.11, 0.065, 0.07), fur, lambda d, p: p.dot(0.17, -0.11, 0.04, ear, d), rim=0.02)
        p.part([(0.34, 0.03), (0.42, 0.03), (0.42, 0.11), (0.34, 0.11)], lead, lambda d, p: p.line([(0.36, 0.05), (0.38, 0.09), (0.4, 0.05)], face, 5, d), rim=0.012)
        p.eye(0.25, -0.02, 0.022, C('0a0a0a'))
        p.dot(0.33, 0.02, 0.012, C('c08080'))
    else:
        p.part(tube([(0, -0.2), (0.06, -0.42), (0, -0.62)], [0.04, 0.035, 0.03]), fur, rim=0.03)
        stubs(p, [(-0.13, -0.1), (0.13, -0.1), (-0.13, 0.1), (0.13, 0.1)], [], C('c8b8a8'), (0.035, 0.035))
        merged(p, [lambda e: ell(0, -0.02, 0.13 - e, 0.22 - e, 0, 80), lambda e: ell(0, 0.24, 0.09 - e, 0.11 - e)], fur)
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.24, 0.06, 0.06), fur, lambda d, p, s=s: p.dot(s * 0.1, 0.24, 0.035, ear, d), rim=0.02)
            p.eye(s * 0.05, 0.3, 0.02, C('0a0a0a'))
        p.part([(-0.04, 0.36), (0.04, 0.36), (0.04, 0.44), (-0.04, 0.44)], lead, lambda d, p: p.line([(-0.02, 0.38), (0, 0.42), (0.02, 0.38)], face, 5, d), rim=0.012)
make('Fish_Pit_TypeCrab', type_packrat, 0.55)

def ink_skunk(p, side):
    # a skunk: glossy black, two white stripes down the back like the margins of a column, a white blaze on the face, a
    # great plumed black-and-white tail held up; stub legs
    black, white, sheen = C('18181c'), C('f2f0ea'), C('3a3a44')
    if side:
        p.part(tube([(-0.26, 0.0), (-0.4, -0.2), (-0.34, -0.4)], [0.08, 0.11, 0.09]), black, lambda d, p: p.line([(-0.3, -0.04), (-0.4, -0.22), (-0.34, -0.42)], white, 18, d), rim=0.03)
        stubs(p, [(-0.14, 0.2), (0.14, 0.2)], [(-0.06, 0.19), (0.2, 0.19)], black, (0.04, 0.04))
        merged(p, [lambda e: ell(0.0, 0.06, 0.28 - e, 0.15 - e, 0, 80), lambda e: ell(0.3, 0.06, 0.1 - e, 0.09 - e)], black,
               lambda d, p: [p.line([(-0.24, -0.04), (0.1, -0.07), (0.3, -0.02)], white, 14, d), p.line([(0.3, -0.02), (0.4, 0.06)], white, 7, d)])
        p.part(ell(0.25, -0.03, 0.035, 0.03), black, rim=0.02)
        p.eye(0.33, 0.03, 0.013, C('404040'))
        p.dot(0.41, 0.08, 0.014, C('2a2a2a'))
    else:
        p.part(tube([(0, -0.2), (0.0, -0.42), (0.06, -0.62)], [0.1, 0.13, 0.08]), black, lambda d, p: [p.line([(s * 0.05, -0.24), (s * 0.06, -0.58)], white, 12, d) for s in (-1, 1)], rim=0.03)
        stubs(p, [(-0.15, -0.12), (0.15, -0.12), (-0.15, 0.12), (0.15, 0.12)], [], black, (0.04, 0.04))
        merged(p, [lambda e: ell(0, 0.0, 0.15 - e, 0.26 - e, 0, 80), lambda e: ell(0, 0.28, 0.09 - e, 0.1 - e)], black,
               lambda d, p: [p.line([(s * 0.06, -0.22), (s * 0.06, 0.2)], white, 13, d) for s in (-1, 1)] + [p.line([(0, 0.22), (0, 0.36)], white, 9, d)])
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.32, 0.03, 0.03), black, rim=0.02)
            p.eye(s * 0.05, 0.3, 0.012, C('404040'))
make('Fish_Pit_InkJelly', ink_skunk, 0.55)

def galley_surinam_toad(p, side):
    # a Surinam toad: very flat and squarish, brown-grey, a small triangular head, thin arms with star-tipped fingers,
    # broad webbed hind feet, and a back pitted in neat rows of little square cells each holding a grey piece of type
    body, cell, metal, dark, web = C('7a6a54'), C('4a3e30'), C('b8bec4'), C('3a3028'), C('6a5a46')
    if side:
        stubs(p, [(-0.22, 0.08), (0.16, 0.08)], [], dark, (0.06, 0.025))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.36 - e, 0.07 - e, 0, 80), lambda e: [(0.26, -0.03 + e), (0.46 - e, 0.03), (0.26, 0.07 - e)]], body,
               lambda d, p: [p.line([(x, -0.04), (x + 0.035, -0.04)], metal, 9, d) for x in (-0.32, -0.22, -0.12, -0.02, 0.08, 0.18)])
        p.eye(0.33, 0.0, 0.01, C('1a1a1a'))
    else:
        for s in (-1, 1):
            p.line([(s * 0.24, 0.12), (s * 0.4, 0.24), (s * 0.44, 0.36)], dark, 10)
            for k in (-1, 0, 1): p.line([(s * 0.44, 0.36), (s * (0.44 + 0.05 * k), 0.42)], dark, 4)
            p.part([(s * 0.24, -0.22), (s * 0.4, -0.34), (s * 0.5, -0.5), (s * 0.34, -0.5), (s * 0.24, -0.32)], web, rim=0.02)
        def cells(d, p):
            for i in range(5):
                for j in range(4):
                    x, y = -0.18 + j * 0.12, -0.26 + i * 0.1
                    p.dot(x, y, 0.04, cell, d)
                    p.line([(x - 0.018, y), (x + 0.018, y)], metal, 14, d)
        merged(p, [lambda e: [((0.3 - e) * math.copysign(abs(math.cos(t)) ** 0.35, math.cos(t)), -0.04 + (0.3 - e) * math.copysign(abs(math.sin(t)) ** 0.35, math.sin(t))) for t in [k * 2 * math.pi / 80 for k in range(80)]], lambda e: [(-0.16, 0.2), (0, 0.44 - e), (0.16, 0.2)]], body, cells)
        for s in (-1, 1): p.eye(s * 0.04, 0.34, 0.01, C('1a1a1a'))
make('Fish_Pit_GalleySnail', galley_surinam_toad, 0.55)

def press_gibbon(p, side):
    # a gibbon: small, grey and shaggy, a black face ringed white, and very long arms flung up and out as it swings,
    # dark hands at the ends; stub feet
    fur, dark, face, ring, hand = C('8a8a88'), C('5a5a5a'), C('1e1e20'), C('e8e8e4'), C('3a3a3a')
    if side:
        p.part(tube([(-0.02, -0.08), (-0.22, -0.34), (-0.3, -0.6)], [0.04, 0.035, 0.03]), dark, rim=0.03)
        p.part(ell(-0.31, -0.63, 0.04, 0.035), hand, rim=0.02)
        stubs(p, [(-0.04, 0.26)], [(0.06, 0.25)], dark, (0.04, 0.04))
        merged(p, [lambda e: ell(0.0, 0.06, 0.14 - e, 0.2 - e, -0.15, 80), lambda e: ell(0.08, -0.2, 0.1 - e, 0.1 - e)], fur)
        p.part(tube([(0.06, -0.1), (0.26, -0.3), (0.42, -0.5)], [0.045, 0.04, 0.035]), fur, rim=0.03)
        p.part(ell(0.44, -0.53, 0.045, 0.04), hand, rim=0.02)
        p.part(ell(0.14, -0.2, 0.06, 0.065), ring, rim=0.0)
        p.part(ell(0.15, -0.2, 0.045, 0.05), face, rim=0.0)
        p.eye(0.17, -0.22, 0.012, C('c8a060'))
    else:
        for s in (-1, 1):
            p.part(tube([(s * 0.12, 0.06), (s * 0.34, 0.22), (s * 0.56, 0.42)], [0.045, 0.04, 0.035]), fur, rim=0.03)
            p.part(ell(s * 0.58, 0.45, 0.045, 0.045), hand, rim=0.02)
        stubs(p, [(-0.1, -0.24), (0.1, -0.24)], [], dark, (0.04, 0.04))
        merged(p, [lambda e: ell(0, -0.06, 0.14 - e, 0.2 - e, 0, 80), lambda e: ell(0, 0.16, 0.1 - e, 0.1 - e)], fur)
        p.part(ell(0, 0.17, 0.075, 0.075), ring, rim=0.0)
        p.part(ell(0, 0.17, 0.055, 0.055), face, rim=0.0)
        for s in (-1, 1): p.eye(s * 0.025, 0.19, 0.011, C('c8a060'))
make('Fish_Pit_PressSquid', press_gibbon, 0.55)

def proof_leaf_insect(p, side):
    # a leaf insect: broad, flat and page-shaped, pale newsprint-green, ruled across with straight veins like lines of
    # print down a midrib, flat leafy flanges on the stub legs, a small head with short feelers
    leaf, vein, rib, edge = C('c8d8a0'), C('8a9a6a'), C('6a7a4a'), C('a8b880')
    if side:
        stubs(p, [(-0.14, 0.06), (0.04, 0.06), (0.18, 0.05)], [], edge, (0.05, 0.03))
        p.part([(-0.5, 0.0), (-0.3, -0.06), (0.2, -0.06), (0.3, -0.02), (0.2, 0.03), (-0.3, 0.04)], leaf,
               lambda d, p: [p.line([(x, -0.05), (x + 0.03, 0.03)], vein, 4, d) for x in (-0.36, -0.26, -0.16, -0.06, 0.04, 0.14)] + [p.line([(-0.46, 0.0), (0.26, -0.02)], rib, 5, d)], rim=0.02)
        p.part(ell(0.34, -0.03, 0.05, 0.035), leaf, rim=0.02)
        p.line([(0.38, -0.05), (0.48, -0.1)], rib, 4)
        p.eye(0.36, -0.04, 0.01, C('3a3a20'))
    else:
        for s in (-1, 1):
            for y in (-0.12, 0.06, 0.2):
                p.part(ell(s * 0.3, y, 0.07, 0.035, s * 0.3), edge, rim=0.015)
        def lines(d, p):
            p.line([(0, -0.5), (0, 0.24)], rib, 6, d)
            for y in [-0.42 + 0.07 * k for k in range(10)]:
                w = 0.26 * math.sin(math.pi * (y + 0.52) / 0.78)
                p.line([(-w + 0.03, y), (-0.03, y + 0.02)], vein, 4, d); p.line([(0.03, y + 0.02), (w - 0.03, y)], vein, 4, d)
        p.part([(0, -0.54), (-0.16, -0.42), (-0.28, -0.14), (-0.26, 0.1), (-0.1, 0.26), (0.1, 0.26), (0.26, 0.1), (0.28, -0.14), (0.16, -0.42)], leaf, lines, rim=0.02)
        p.part(ell(0, 0.32, 0.05, 0.06), leaf, rim=0.02)
        for s in (-1, 1): p.line([(s * 0.02, 0.37), (s * 0.08, 0.48)], rib, 4); p.eye(s * 0.035, 0.33, 0.01, C('3a3a20'))
make('Fish_Pit_ProofCuttle', proof_leaf_insect, 0.55)

def guillotine_falcon(p, side):
    # a falcon: slate-blue-grey back, pale breast barred fine dark, a black hood and moustache, a hooked notched
    # yellow-based beak, long pointed wings folded to a blade past the tail; yellow stub feet
    slate, pale, bar, hood, yellow, beak = C('5a6a7a'), C('e8e4d8'), C('4a4a50'), C('1e2228'), C('e8c030'), C('2a2a30')
    if side:
        p.part([(-0.1, -0.02), (-0.56, 0.06), (-0.52, 0.12), (-0.1, 0.1)], slate, lambda d, p: p.line([(-0.12, 0.04), (-0.52, 0.09)], C('3a4a5a'), 6, d), rim=0.02)
        stubs(p, [(0.04, 0.24)], [(0.1, 0.23)], yellow, (0.03, 0.04))
        merged(p, [lambda e: ell(0.02, 0.06, 0.24 - e, 0.15 - e, -0.15, 80), lambda e: ell(0.24, -0.1, 0.1 - e, 0.09 - e)], slate,
               lambda d, p: p.part(ell(0.1, 0.12, 0.13, 0.08, -0.4), pale, lambda d2, p2: [p2.line([(x, 0.06), (x + 0.04, 0.08)], bar, 4, d2) for x in (0.02, 0.08, 0.14, 0.2)], 0.0))
        p.part(ell(0.24, -0.12, 0.09, 0.07), hood, rim=0.02)
        p.line([(0.27, -0.08), (0.25, 0.02)], hood, 10)
        p.part([(0.32, -0.12), (0.4, -0.1), (0.38, -0.04), (0.33, -0.07)], beak, rim=0.01)
        p.dot(0.32, -0.1, 0.018, yellow)
        p.eye(0.28, -0.13, 0.016, C('0a0a0a'))
    else:
        for s in (-1, 1):
            p.part([(s * 0.06, 0.1), (s * 0.18, 0.06), (s * 0.12, -0.54), (s * 0.04, -0.3)], slate, rim=0.02)
        p.part([(-0.08, -0.28), (-0.1, -0.5), (0.1, -0.5), (0.08, -0.28)], C('4a5a6a'), lambda d, p: [p.line([(-0.09, y), (0.09, y)], hood, 4, d) for y in (-0.36, -0.44)], rim=0.02)
        merged(p, [lambda e: ell(0, -0.04, 0.12 - e, 0.24 - e, 0, 80), lambda e: ell(0, 0.24, 0.09 - e, 0.09 - e)], slate)
        p.part(ell(0, 0.25, 0.08, 0.08), hood, rim=0.02)
        p.part([(-0.03, 0.32), (0.03, 0.32), (0, 0.4)], beak, rim=0.01)
        for s in (-1, 1): p.eye(s * 0.05, 0.28, 0.014, C('e8c030'))
make('Fish_Pit_GuillotineShark', guillotine_falcon, 0.55)

def broadsheet_quetzalcoatlus(p, side):
    # a quetzalcoatlus: a giant pterosaur, a long stiff neck, a great spear of a beak with a crest, and huge wings of
    # thin cream skin like newsprint, ruled in columns of fine grey veins; stub feet
    skin, wing, vein, dark, beak = C('a89a88'), C('ece4d0', 230), C('9a9488'), C('5a5048'), C('c8b080')
    def columns(d, p, x0, x1, y0, y1, n):
        for k in range(1, n): 
            x = x0 + (x1 - x0) * k / n
            p.line([(x, y0), (x, y1)], vein, 4, d)
    if side:
        p.part([(0.1, -0.06), (-0.2, -0.56), (-0.66, -0.4), (-0.4, -0.1), (-0.1, 0.04)], wing, lambda d, p: columns(d, p, -0.58, 0.0, -0.5, -0.02, 7), rim=0.02)
        stubs(p, [(-0.06, 0.2)], [(0.04, 0.19)], dark, (0.03, 0.05))
        merged(p, [lambda e: ell(-0.02, 0.06, 0.18 - e, 0.12 - e, 0, 80), lambda e: tube([(0.12, 0.0), (0.26, -0.24), (0.32, -0.44)], [0.06 - e, 0.045 - e, 0.04 - e])], skin)
        p.part(ell(0.34, -0.48, 0.07, 0.05), skin, rim=0.02)
        p.part([(0.3, -0.5), (0.24, -0.62), (0.36, -0.52)], C('c86040'), rim=0.015)
        p.part([(0.38, -0.5), (0.66, -0.4), (0.38, -0.44)], beak, rim=0.015)
        p.eye(0.35, -0.5, 0.012, C('1a1a1a'))
    else:
        for s in (-1, 1):
            p.part([(s * 0.08, 0.1), (s * 0.4, 0.14), (s * 0.68, 0.0), (s * 0.5, -0.12), (s * 0.08, -0.16)], wing,
                   lambda d, p, s=s: columns(d, p, s * 0.12, s * 0.62, -0.1, 0.1, 6), rim=0.02)
        stubs(p, [(-0.07, -0.2), (0.07, -0.2)], [], dark, (0.03, 0.04))
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.18 - e, 0, 80), lambda e: tube([(0, 0.12), (0, 0.4)], [0.05 - e, 0.04 - e])], skin)
        p.part(ell(0, 0.44, 0.05, 0.06), skin, rim=0.02)
        p.part([(-0.02, 0.4), (0, 0.32), (0.02, 0.4)], C('c86040'), rim=0.015)
        p.part([(-0.03, 0.48), (0, 0.72), (0.03, 0.48)], beak, rim=0.015)
        for s in (-1, 1): p.eye(s * 0.035, 0.45, 0.011, C('1a1a1a'))
make('Fish_Pit_BroadsheetWhale', broadsheet_quetzalcoatlus, 0.6)

# ------------------------------------------------------------------ redesign 31 (9 Dec): the drowned waxworks
def wick_candlefish(p, side):
    # a candlefish (eulachon): a slim little smelt, silver on the flanks and tallow-cream on the back, with a little
    # candle flame burning on its back fin like a wick, and a warm glow round it
    silver, tallow, dark, flame, core, glow = C('c8ccd0'), C('e8dcb8'), C('6a6a70'), C('f09020'), C('fff0a0'), C('f8c050', 60)
    if side:
        p.part([(-0.42, 0.0), (-0.56, -0.08), (-0.54, 0.0), (-0.56, 0.08)], dark, rim=0.02)
        merged(p, [lambda e: [(-0.44 + e, 0.0), (-0.2, -0.07 + e), (0.2, -0.08 + e), (0.4 - e, 0.0), (0.2, 0.07 - e), (-0.2, 0.06 - e)]], silver,
               lambda d, p: [p.line([(-0.36, -0.03), (0.3, -0.05)], tallow, 12, d), p.line([(-0.3, 0.02), (0.26, 0.02)], C('e8eef0'), 5, d)])
        p.part([(-0.08, -0.07), (-0.04, -0.12), (0.02, -0.07)], tallow, rim=0.012)
        p.line([(-0.04, -0.12), (-0.04, -0.16)], C('2a2a2a'), 4)
        p.part([(-0.04, -0.15), (-0.08, -0.22), (-0.04, -0.34), (0.0, -0.22)], flame, lambda d, p: p.dot(-0.04, -0.21, 0.018, core, d), rim=0.01)
        p.eye(0.3, -0.02, 0.016, C('1a1a1a'))
    else:
        p.part([(0, -0.42), (-0.08, -0.56), (0, -0.52), (0.08, -0.56)], dark, rim=0.02)
        merged(p, [lambda e: ell(0, 0.0, 0.07 - e, 0.42 - e, 0, 80)], silver, lambda d, p: p.line([(0, -0.36), (0, 0.34)], tallow, 14, d))
        p.part([(-0.05, -0.04), (0, -0.2), (0.05, -0.04), (0, 0.12)], flame, lambda d, p: p.dot(0, 0.0, 0.022, core, d), rim=0.01)
        for s in (-1, 1): p.eye(s * 0.045, 0.3, 0.013, C('1a1a1a'))
make('Fish_Pit_WickCrab', wick_candlefish, 0.5)

def drip_mealybug(p, side):
    # a mealybug: a soft oval bug powdered white with wax, ridged across, fringed all round with short waxy threads
    # and two longer tail threads, like a drop of candle wax run and set; tiny stub legs
    wax, ridge, thread, leg = C('f4f0e4'), C('d8d0c0'), C('ece6d8'), C('8a7a6a')
    if side:
        stubs(p, [(-0.12, 0.1), (0.0, 0.1), (0.12, 0.1)], [], leg, (0.02, 0.025))
        for x in [-0.3 + 0.08 * k for k in range(8)]: p.line([(x, 0.06), (x - 0.03, 0.14)], thread, 7)
        p.line([(-0.3, 0.02), (-0.56, 0.08)], thread, 7); p.line([(-0.3, 0.0), (-0.54, -0.02)], thread, 7)
        merged(p, [lambda e: ell(0, -0.02, 0.32 - e, 0.12 - e, 0, 80)], wax,
               lambda d, p: [p.line(ell(x, -0.02, 0.02, 0.1, 0, 10, 3.6, 5.9), ridge, 6, d) for x in (-0.2, -0.1, 0.0, 0.1, 0.2)])
        p.line([(0.3, -0.04), (0.44, -0.12)], C('a89a88'), 4)
    else:
        for k in range(14):
            y = -0.3 + 0.046 * k
            for s in (-1, 1): p.line([(s * 0.16, y), (s * 0.24, y - 0.02)], thread, 8)
        for s in (-1, 1): p.line([(s * 0.06, -0.3), (s * 0.12, -0.58)], thread, 8)
        merged(p, [lambda e: ell(0, 0.0, 0.18 - e, 0.34 - e, 0, 80)], wax,
               lambda d, p: [p.line([(-0.15, y), (0.15, y)], ridge, 6, d) for y in (-0.22, -0.12, -0.02, 0.08, 0.18)])
        for s in (-1, 1): p.line([(s * 0.04, 0.32), (s * 0.12, 0.46)], C('a89a88'), 4)
make('Fish_Pit_DripJelly', drip_mealybug, 0.45)

def seal_hyrax(p, side):
    # a hyrax: small, round and tailless, warm brown grizzled paler, a sleepy face with short round ears and a dark
    # nose, a cream patch on the back, and soft bare pink foot pads on its stubs
    fur, grizzle, dark, ear, pad = C('8a6a48'), C('a8906a'), C('3a2a1c'), C('6a5038'), C('d89080')
    rnd = __import__('random').Random(3103)
    if side:
        stubs(p, [(-0.16, 0.2), (0.14, 0.2)], [(-0.08, 0.19), (0.2, 0.19)], pad, (0.045, 0.035))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.28 - e, 0.17 - e, 0, 80), lambda e: ell(0.26, -0.02, 0.12 - e, 0.11 - e)], fur,
               lambda d, p: [p.dot(rnd.uniform(-0.28, 0.2), rnd.uniform(-0.1, 0.16), 0.014, grizzle, d) for _ in range(30)] + [p.dot(-0.06, -0.08, 0.035, C('e0c890'), d)])
        p.part(ell(0.2, -0.13, 0.04, 0.035), ear, rim=0.02)
        p.dot(0.38, 0.0, 0.02, dark)
        p.eye(0.3, -0.05, 0.014, C('1a1008'))
    else:
        stubs(p, [(-0.17, -0.14), (0.17, -0.14), (-0.17, 0.1), (0.17, 0.1)], [], pad, (0.045, 0.04))
        merged(p, [lambda e: ell(0, -0.04, 0.17 - e, 0.27 - e, 0, 80), lambda e: ell(0, 0.24, 0.11 - e, 0.11 - e)], fur,
               lambda d, p: [p.dot(rnd.uniform(-0.15, 0.15), rnd.uniform(-0.28, 0.32), 0.014, grizzle, d) for _ in range(30)] + [p.dot(0, -0.08, 0.04, C('e0c890'), d)])
        for s in (-1, 1):
            p.part(ell(s * 0.09, 0.3, 0.04, 0.035), ear, rim=0.02)
            p.eye(s * 0.05, 0.3, 0.013, C('1a1008'))
        p.dot(0, 0.36, 0.02, dark)
make('Fish_Pit_SealSnail', seal_hyrax, 0.5)

def mould_house_martin(p, side):
    # a house martin: a small swallow, glossy blue-black above, snow-white below and on the rump, a short forked tail,
    # long pointed wings, a tiny black bill with a dab of wet white plaster on it; white-feathered stub feet
    black, sheen, white, plaster = C('1c2230'), C('34405a'), C('f6f6f2'), C('e0dcd0')
    if side:
        p.part([(-0.22, 0.0), (-0.5, -0.06), (-0.42, 0.0), (-0.5, 0.06), (-0.22, 0.06)], black, rim=0.02)
        stubs(p, [(0.0, 0.16)], [], white, (0.03, 0.03))
        merged(p, [lambda e: ell(-0.02, 0.04, 0.22 - e, 0.11 - e, 0, 80), lambda e: ell(0.2, -0.01, 0.08 - e, 0.08 - e)], black,
               lambda d, p: [p.part(ell(0.02, 0.1, 0.2, 0.06), white, None, 0.0), p.line([(-0.2, 0.02), (-0.14, 0.02)], white, 16, d)])
        p.part([(0.12, -0.02), (-0.44, -0.1), (-0.36, -0.03), (0.12, 0.04)], sheen, rim=0.02)
        p.part([(0.27, -0.02), (0.33, 0.0), (0.27, 0.02)], black, rim=0.01)
        p.dot(0.33, 0.0, 0.018, plaster)
        p.eye(0.22, -0.03, 0.013, C('0a0a0a'))
    else:
        for s in (-1, 1):
            p.part([(s * 0.06, 0.12), (s * 0.5, -0.08), (s * 0.56, -0.16), (s * 0.08, -0.02)], sheen, rim=0.02)
        p.part([(-0.07, -0.24), (-0.14, -0.48), (0, -0.36), (0.14, -0.48), (0.07, -0.24)], black, rim=0.02)
        merged(p, [lambda e: ell(0, -0.04, 0.09 - e, 0.22 - e, 0, 80), lambda e: ell(0, 0.2, 0.08 - e, 0.08 - e)], black,
               lambda d, p: p.line([(-0.07, -0.2), (0.07, -0.2)], white, 14, d))
        p.part([(-0.02, 0.27), (0, 0.32), (0.02, 0.27)], black, rim=0.01)
        p.dot(0, 0.32, 0.018, plaster)
        for s in (-1, 1): p.eye(s * 0.04, 0.22, 0.012, C('0a0a0a'))
make('Fish_Pit_MouldSquid', mould_house_martin, 0.5)

def likeness_shield_bug(p, side):
    # a shield bug: broad, flat and shield-shaped, the warm pink of a wax face, and on its back a pattern like a
    # face: two dark eye-spots, a nose and a mouth; a small head with feelers, six stub legs
    pink, rim_, mark, head = C('e8b8a0'), C('c88a70'), C('5a3428'), C('a86a50')
    if side:
        stubs(p, [(-0.14, 0.08), (0.0, 0.08), (0.14, 0.08)], [], head, (0.02, 0.035))
        p.part([(-0.36, 0.04), (-0.3, -0.06), (0.1, -0.1), (0.26, -0.04), (0.3, 0.04)], pink, lambda d, p: [p.line([(-0.3, 0.02), (0.28, 0.02)], rim_, 6, d), p.dot(-0.02, -0.05, 0.02, mark, d)], rim=0.02)
        p.part(ell(0.34, 0.01, 0.05, 0.035), head, rim=0.02)
        p.line([(0.37, -0.01), (0.5, -0.1)], head, 4)
    else:
        stubs(p, [(s * 0.24, y) for y in (-0.06, 0.06, 0.18) for s in (-1, 1)], [], head, (0.04, 0.02))
        def face(d, p):
            for s in (-1, 1): p.dot(s * 0.09, 0.08, 0.035, mark, d); p.dot(s * 0.09, 0.08, 0.012, C('f0e0d0'), d)
            p.line([(0, 0.06), (-0.02, -0.06), (0.02, -0.06)], mark, 5, d)
            p.line(ell(0, -0.12, 0.08, 0.04, 0, 12, 0.2, 2.9), mark, 6, d)
            p.line(ell(0, -0.02, 0.24, 0.34, 0, 30), rim_, 5, d)
        p.part([(0, -0.44), (-0.24, -0.2), (-0.28, 0.18), (-0.2, 0.26), (0.2, 0.26), (0.28, 0.18), (0.24, -0.2)], pink, face, rim=0.02)
        p.part(ell(0, 0.32, 0.07, 0.06), head, rim=0.02)
        for s in (-1, 1): p.line([(s * 0.03, 0.36), (s * 0.12, 0.5)], head, 4)
make('Fish_Pit_LikenessCuttle', likeness_shield_bug, 0.5)

def curtain_tasmanian_devil(p, side):
    # a Tasmanian devil: thickset and black, a white band across the chest, a big broad head with heavy jaws, small
    # round ears flushed red inside, a short thick tail; stub legs
    black, sheen, white, ear, mouth = C('1a1818'), C('3a3434'), C('f0ece4'), C('d05048'), C('e88a8a')
    if side:
        p.part(tube([(-0.3, 0.02), (-0.46, 0.08)], [0.06, 0.04]), black, rim=0.03)
        stubs(p, [(-0.22, 0.22), (0.14, 0.22)], [(-0.14, 0.21), (0.22, 0.21)], black, (0.05, 0.05))
        merged(p, [lambda e: ell(-0.06, 0.06, 0.28 - e, 0.17 - e, 0, 80), lambda e: ell(0.28, 0.0, 0.16 - e, 0.14 - e)], black,
               lambda d, p: [p.line([(0.1, -0.04), (0.14, 0.2)], white, 16, d), p.line([(-0.24, -0.06), (0.04, -0.08)], sheen, 14, d)])
        p.part(ell(0.24, -0.14, 0.05, 0.05), black, lambda d, p: p.dot(0.24, -0.14, 0.03, ear, d), rim=0.02)
        p.line([(0.32, 0.06), (0.44, 0.04)], mouth, 6)
        p.dot(0.44, -0.02, 0.022, C('3a2a2a'))
        p.eye(0.34, -0.05, 0.016, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.3), (0, -0.46)], [0.06, 0.04]), black, rim=0.03)
        stubs(p, [(-0.17, -0.18), (0.17, -0.18), (-0.17, 0.12), (0.17, 0.12)], [], black, (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.17 - e, 0.28 - e, 0, 80), lambda e: ell(0, 0.28, 0.15 - e, 0.13 - e)], black,
               lambda d, p: [p.line([(-0.15, 0.12), (0.15, 0.12)], white, 16, d), p.line([(0, -0.26), (0, 0.04)], sheen, 14, d)])
        for s in (-1, 1):
            p.part(ell(s * 0.12, 0.36, 0.05, 0.05), black, lambda d, p, s=s: p.dot(s * 0.12, 0.36, 0.03, ear, d), rim=0.02)
            p.eye(s * 0.06, 0.32, 0.014, C('0a0a0a'))
        p.dot(0, 0.41, 0.02, C('3a2a2a'))
make('Fish_Pit_CurtainShark', curtain_tasmanian_devil, 0.55)

def effigy_moa(p, side):
    # a moa: a giant wingless bird standing tall and upright, pale as old wax, its long hair-like feathers hanging in a
    # shaggy mantle down to its thighs, a thick neck held forward, a small flat head with a short stout bill, and
    # great heavy stub legs
    wax, shag, dark, bill = C('e8dcc0'), C('c8b898'), C('8a7a60'), C('a89870')
    if side:
        stubs(p, [(-0.1, 0.4)], [(0.04, 0.39)], dark, (0.07, 0.14))
        merged(p, [lambda e: [(-0.36 + e, 0.0), (-0.3, -0.2 + e), (-0.08, -0.3 + e), (0.12, -0.3 + e), (0.22 - e, -0.18), (0.2 - e, 0.08), (0.06, 0.3 - e), (-0.2, 0.32 - e), (-0.34 + e, 0.2)],
                   lambda e: tube([(0.1, -0.24), (0.2, -0.44), (0.3, -0.56)], [0.09 - e, 0.07 - e, 0.06 - e])], wax,
               lambda d, p: [p.line([(x, -0.24), (x - 0.03, 0.3)], shag, 6, d) for x in (-0.28, -0.2, -0.12, -0.04, 0.04, 0.12)] + [p.line([(x - 0.02, 0.24), (x, 0.32)], dark, 5, d) for x in (-0.24, -0.12, 0.0, 0.1)])
        p.part(ell(0.34, -0.6, 0.08, 0.05, 0.2), wax, rim=0.02)
        p.part([(0.4, -0.62), (0.5, -0.56), (0.4, -0.55)], bill, rim=0.012)
        p.eye(0.35, -0.62, 0.012, C('1a1a1a'))
    else:
        stubs(p, [(-0.12, -0.04), (0.12, -0.04)], [], dark, (0.08, 0.07))
        merged(p, [lambda e: ell(0, -0.04, 0.24 - e, 0.3 - e, 0, 80), lambda e: tube([(0, 0.2), (0, 0.44)], [0.08 - e, 0.06 - e])], wax,
               lambda d, p: [p.line([(x, 0.2), (x * 1.2, -0.32)], shag, 6, d) for x in (-0.16, -0.08, 0.0, 0.08, 0.16)])
        p.part(ell(0, 0.5, 0.07, 0.08), wax, rim=0.02)
        p.part([(-0.03, 0.57), (0, 0.65), (0.03, 0.57)], bill, rim=0.012)
        for s in (-1, 1): p.eye(s * 0.04, 0.51, 0.011, C('1a1a1a'))
make('Fish_Pit_EffigyWhale', effigy_moa, 0.6)

# ------------------------------------------------------------------ redesign 32 (9 Dec): the drowned fire station
def hydrant_barrel_sponge(p, side):
    # a barrel sponge: a squat rough pillar, pillar-box red, pitted all over with pores, a rounded cap on top with a
    # dark opening, and two stubby spouts low on either side, like a street hydrant
    red, dark, pore, cap, hole = C('c83028'), C('8a1a18'), C('a02420'), C('d84a38'), C('3a0a0a')
    rnd = __import__('random').Random(3201)
    if side:
        for s in (-1, 1): p.part(tube([(s * 0.14, 0.12), (s * 0.26, 0.12)], [0.05, 0.05]), red, lambda d, p, s=s: p.dot(s * 0.26, 0.12, 0.03, hole, d), rim=0.02)
        merged(p, [lambda e: [(-0.16 + e, 0.34 - e), (-0.18 + e, -0.12), (-0.14 + e, -0.22 + e), (0.14 - e, -0.22 + e), (0.18 - e, -0.12), (0.16 - e, 0.34 - e)]], red,
               lambda d, p: [p.dot(rnd.uniform(-0.13, 0.13), rnd.uniform(-0.16, 0.3), 0.014, pore, d) for _ in range(26)] + [p.line([(-0.17, 0.3), (0.17, 0.3)], dark, 10, d)])
        p.part(ell(0, -0.24, 0.16, 0.08), cap, lambda d, p: p.dot(0, -0.3, 0.035, dark, d), rim=0.02)
        p.part(ell(0, -0.32, 0.05, 0.04), cap, rim=0.015)
    else:
        for s in (-1, 1): p.part(tube([(s * 0.18, 0), (s * 0.3, 0)], [0.05, 0.05]), red, lambda d, p, s=s: p.dot(s * 0.3, 0, 0.03, hole, d), rim=0.02)
        merged(p, [lambda e: ell(0, 0, 0.2 - e, 0.2 - e, 0, 80)], red, lambda d, p: [p.dot(0.15 * math.cos(a), 0.15 * math.sin(a), 0.016, pore, d) for a in [k * 0.52 for k in range(12)]])
        p.part(ell(0, 0, 0.12, 0.12), cap, lambda d, p: p.dot(0, 0, 0.045, hole, d), rim=0.02)
make('Fish_Pit_HydrantCrab', hydrant_barrel_sponge, 0.5)

def helmet_hornbill(p, side):
    # a hornbill: black body, white belly and a long white-banded tail, bare red throat, a great curved pale bill
    # topped by a solid casque the colour of polished brass like a fireman's helmet; stub feet
    black, white, red, billc, brass, shine = C('1c1c1e'), C('f0eee8'), C('c83030'), C('e8dcb0'), C('d8a030'), C('f8e090')
    if side:
        p.part([(-0.2, 0.0), (-0.6, 0.04), (-0.6, 0.12), (-0.2, 0.1)], black, lambda d, p: p.line([(-0.48, 0.02), (-0.48, 0.12)], white, 14, d), rim=0.02)
        stubs(p, [(-0.02, 0.2)], [(0.04, 0.19)], C('3a3a3a'), (0.03, 0.035))
        merged(p, [lambda e: ell(-0.04, 0.06, 0.22 - e, 0.13 - e, -0.1, 80), lambda e: ell(0.18, -0.08, 0.09 - e, 0.09 - e)], black,
               lambda d, p: p.part(ell(0.0, 0.15, 0.14, 0.05), white, None, 0.0))
        p.part(ell(0.2, 0.0, 0.035, 0.03), red, rim=0.01)
        p.part([(0.24, -0.06), (0.42, 0.0), (0.56, 0.1), (0.4, 0.04), (0.24, -0.02)], billc, rim=0.015)
        p.part([(0.22, -0.1), (0.26, -0.2), (0.44, -0.16), (0.48, -0.06), (0.26, -0.06)], brass, lambda d, p: p.line([(0.28, -0.16), (0.42, -0.13)], shine, 7, d), rim=0.015)
        p.eye(0.2, -0.1, 0.014, C('c8a020'))
    else:
        p.part([(-0.08, -0.2), (-0.1, -0.6), (0.1, -0.6), (0.08, -0.2)], black, lambda d, p: p.line([(-0.09, -0.5), (0.09, -0.5)], white, 14, d), rim=0.02)
        merged(p, [lambda e: ell(0, -0.04, 0.13 - e, 0.22 - e, 0, 80), lambda e: ell(0, 0.2, 0.09 - e, 0.09 - e)], black)
        for s in (-1, 1): p.part(ell(s * 0.12, -0.04, 0.05, 0.2, s * 0.05), C('2a2a2c'), rim=0.02)
        p.part([(-0.035, 0.26), (0, 0.56), (0.035, 0.26)], billc, rim=0.015)
        p.part([(-0.05, 0.24), (-0.04, 0.44), (0.04, 0.44), (0.05, 0.24)], brass, lambda d, p: p.line([(0, 0.26), (0, 0.42)], shine, 7, d), rim=0.015)
        for s in (-1, 1): p.eye(s * 0.07, 0.22, 0.013, C('c8a020'))
make('Fish_Pit_HelmetJelly', helmet_hornbill, 0.5)

def bucket_quokka(p, side):
    # a quokka: a little round wallaby, soft brown, small round ears, a dark nose and a mouth that turns up in a smile,
    # a short tail, big hind stubs
    fur, pale, dark, ear = C('8a6a48'), C('b89a78'), C('2a1c14'), C('6a5038')
    if side:
        p.part(tube([(-0.2, 0.12), (-0.4, 0.2)], [0.05, 0.03]), fur, rim=0.03)
        stubs(p, [(-0.08, 0.26)], [(0.02, 0.25)], ear, (0.08, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.08, 0.2 - e, 0.18 - e, 0, 80), lambda e: ell(0.2, -0.08, 0.12 - e, 0.1 - e)], fur,
               lambda d, p: p.part(ell(0.02, 0.14, 0.1, 0.09), pale, None, 0.0))
        p.part(ell(0.14, -0.2, 0.05, 0.045), fur, lambda d, p: p.dot(0.14, -0.2, 0.025, ear, d), rim=0.02)
        p.dot(0.32, -0.08, 0.02, dark)
        p.line(ell(0.28, -0.05, 0.035, 0.025, 0, 8, 0.2, 2.6), dark, 4)
        p.eye(0.24, -0.11, 0.016, C('0a0a0a'))
        stubs(p, [(0.12, 0.08)], [], ear, (0.025, 0.04))
    else:
        p.part(tube([(0, -0.24), (0, -0.42)], [0.05, 0.03]), fur, rim=0.03)
        stubs(p, [(-0.15, -0.14), (0.15, -0.14), (-0.1, 0.12), (0.1, 0.12)], [], ear, (0.04, 0.06))
        merged(p, [lambda e: ell(0, -0.04, 0.17 - e, 0.22 - e, 0, 80), lambda e: ell(0, 0.22, 0.12 - e, 0.11 - e)], fur)
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.3, 0.05, 0.045), fur, lambda d, p, s=s: p.dot(s * 0.1, 0.3, 0.025, ear, d), rim=0.02)
            p.eye(s * 0.05, 0.26, 0.015, C('0a0a0a'))
        p.dot(0, 0.32, 0.02, dark)
make('Fish_Pit_BucketSnail', bucket_quokka, 0.5)

def hose_spitting_cobra(p, side):
    # a spitting cobra: long and slender, coiled like a hose on its reel, banded red and black like a fire hose and its
    # couplings, the head reared up with the hood spread
    red, black, hood, belly, brass = C('c03028'), C('1e1a1a'), C('a82820'), C('e8c8a0'), C('c89a30')
    if side:
        for k, r in enumerate((0.26, 0.2, 0.14)):
            p.part(ell(-0.1, 0.16, r, r * 0.32, 0, 40), red if k % 2 == 0 else black, rim=0.02)
        p.part(tube([(0.12, 0.14), (0.2, -0.06), (0.22, -0.3)], [0.045, 0.04, 0.04]), red, lambda d, p: [p.line([(0.13, 0.08), (0.2, 0.1)], black, 8, d), p.line([(0.18, -0.12), (0.25, -0.1)], black, 8, d)], rim=0.02)
        p.part(ell(0.22, -0.36, 0.06, 0.13), hood, lambda d, p: p.line([(0.22, -0.46), (0.22, -0.26)], belly, 8, d), rim=0.02)
        p.part(ell(0.28, -0.5, 0.06, 0.035), red, rim=0.02)
        p.eye(0.29, -0.51, 0.011, C('0a0a0a'))
    else:
        spiral = lambda u: ((0.06 + 0.16 * u) * math.cos(u * 11), -0.06 + (0.06 + 0.16 * u) * math.sin(u * 11))
        p.line(path(spiral, 60), black, 30)
        for k in range(10):
            p.line([spiral(k / 10.0 + 0.012 * j) for j in range(7)], red, 22)
        p.part(tube([(0.2, -0.02), (0.1, 0.16), (0, 0.28)], [0.04, 0.04, 0.04]), red, rim=0.02)
        p.part(ell(0, 0.34, 0.13, 0.08), hood, lambda d, p: p.dot(0, 0.32, 0.03, black, d), rim=0.02)
        p.part(ell(0, 0.44, 0.05, 0.06), red, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.03, 0.46, 0.01, C('0a0a0a'))
make('Fish_Pit_HoseSquid', hose_spitting_cobra, 0.55)

def ember_binturong(p, side):
    # a binturong: long, low and shaggy black, a long thick gripping tail, tufted ears, long white whiskers, and the
    # tips of its fur glowing orange like coals
    black, sheen, ember, core, white = C('1e1a18'), C('3a302a'), C('e87020'), C('ffc060'), C('e8e4dc')
    rnd = __import__('random').Random(3205)
    if side:
        p.part(tube([(-0.3, 0.04), (-0.5, 0.14), (-0.66, 0.06), (-0.62, -0.04)], [0.07, 0.06, 0.05, 0.04]), black,
               lambda d, p: [p.dot(rnd.uniform(-0.62, -0.34), rnd.uniform(0.0, 0.16), 0.013, ember, d) for _ in range(8)], rim=0.03)
        stubs(p, [(-0.2, 0.22), (0.12, 0.22)], [(-0.12, 0.21), (0.2, 0.21)], black, (0.05, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.06, 0.3 - e, 0.16 - e, 0, 80), lambda e: ell(0.3, 0.0, 0.11 - e, 0.1 - e)], black,
               lambda d, p: [p.dot(rnd.uniform(-0.3, 0.28), rnd.uniform(-0.08, 0.16), rnd.uniform(0.012, 0.02), ember if rnd.random() < 0.7 else core, d) for _ in range(26)])
        p.part([(0.24, -0.08), (0.26, -0.2), (0.3, -0.08)], black, lambda d, p: p.dot(0.26, -0.17, 0.012, ember, d), rim=0.015)
        for k in range(3): p.line([(0.38, 0.02 + k * 0.015), (0.5, -0.01 + k * 0.04)], white, 3)
        p.dot(0.41, 0.01, 0.016, C('3a2a2a'))
        p.eye(0.33, -0.03, 0.014, C('c87020'))
    else:
        p.part(tube([(0, -0.3), (0.08, -0.5), (0, -0.68)], [0.07, 0.06, 0.04]), black,
               lambda d, p: [p.dot(rnd.uniform(-0.04, 0.08), rnd.uniform(-0.64, -0.34), 0.013, ember, d) for _ in range(8)], rim=0.03)
        stubs(p, [(-0.16, -0.18), (0.16, -0.18), (-0.16, 0.12), (0.16, 0.12)], [], black, (0.04, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.15 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.3, 0.1 - e, 0.11 - e)], black,
               lambda d, p: [p.dot(rnd.uniform(-0.13, 0.13), rnd.uniform(-0.3, 0.26), rnd.uniform(0.012, 0.02), ember if rnd.random() < 0.7 else core, d) for _ in range(26)])
        for s in (-1, 1):
            p.part([(s * 0.06, 0.36), (s * 0.12, 0.48), (s * 0.12, 0.34)], black, rim=0.015)
            p.line([(s * 0.06, 0.38), (s * 0.18, 0.46)], white, 3)
            p.eye(s * 0.045, 0.34, 0.013, C('c87020'))
make('Fish_Pit_EmberCuttle', ember_binturong, 0.55)

def alarm_terror_bird(p, side):
    # a terror bird: a tall flightless hunting bird, grey-brown with a shaggy grey mane, tiny wings, a short tail,
    # a huge hooked beak the red of a fire engine; long heavy stub legs
    body, mane, dark, beak, tip = C('7a6a58'), C('a8a098'), C('4a3e32'), C('c82820'), C('f0d8b0')
    if side:
        stubs(p, [(-0.06, 0.3)], [(0.06, 0.29)], C('c8a050'), (0.05, 0.14))
        p.part([(-0.32, -0.02), (-0.5, -0.08), (-0.48, 0.04), (-0.3, 0.06)], dark, rim=0.02)
        merged(p, [lambda e: ell(-0.06, 0.02, 0.28 - e, 0.18 - e, -0.2, 80), lambda e: tube([(0.12, -0.06), (0.2, -0.28)], [0.09 - e, 0.08 - e])], body)
        p.part(ell(-0.04, 0.0, 0.1, 0.06, -0.3), dark, rim=0.02)
        p.part(ell(0.2, -0.22, 0.1, 0.12), mane, rim=0.02)
        p.part(ell(0.26, -0.36, 0.1, 0.08), body, rim=0.02)
        p.part([(0.3, -0.42), (0.5, -0.42), (0.6, -0.34), (0.56, -0.24), (0.52, -0.3), (0.3, -0.3)], beak, lambda d, p: p.line([(0.32, -0.33), (0.52, -0.33)], C('8a1a18'), 5, d), rim=0.015)
        p.dot(0.56, -0.26, 0.016, tip)
        p.eye(0.28, -0.39, 0.016, C('e8c030'))
    else:
        stubs(p, [(-0.12, -0.02), (0.12, -0.02)], [], C('c8a050'), (0.06, 0.07))
        p.part([(-0.1, -0.26), (0, -0.48), (0.1, -0.26)], dark, rim=0.02)
        merged(p, [lambda e: ell(0, -0.04, 0.18 - e, 0.28 - e, 0, 80), lambda e: tube([(0, 0.2), (0, 0.32)], [0.09 - e, 0.08 - e])], body)
        for s in (-1, 1): p.part(ell(s * 0.17, -0.02, 0.04, 0.1), dark, rim=0.02)
        p.part(ell(0, 0.24, 0.12, 0.1), mane, rim=0.02)
        p.part(ell(0, 0.36, 0.09, 0.09), body, rim=0.02)
        p.part([(-0.06, 0.4), (-0.05, 0.62), (0, 0.68), (0.05, 0.62), (0.06, 0.4)], beak, rim=0.015)
        for s in (-1, 1): p.eye(s * 0.07, 0.38, 0.014, C('e8c030'))
make('Fish_Pit_AlarmShark', alarm_terror_bird, 0.55)

def engine_stegosaurus(p, side):
    # a stegosaurus: a great heavy body, fire-engine red banded with old brass, a small head held low, two rows of tall
    # plates up the arched back like the rungs of a ladder, four spikes on the tail; heavy stub legs
    red, band, plate, prim, spike, dark = C('b82a22'), C('8a6a30'), C('c8a040'), C('a07a20'), C('e8dcc0'), C('5a1a14')
    if side:
        for k, x in enumerate([-0.38, -0.26, -0.13, 0.0, 0.13, 0.24]):
            h = 0.12 + 0.06 * math.sin(math.pi * (k + 0.5) / 6)
            p.part([(x - 0.06, -0.1 - 0.06 * math.sin(math.pi * (k + 0.5) / 6)), (x, -0.16 - h), (x + 0.06, -0.1 - 0.06 * math.sin(math.pi * (k + 0.5) / 6))], plate, lambda d, p, x=x: p.line([(x, -0.12), (x, -0.22)], prim, 5, d), rim=0.015)
        p.part(tube([(-0.4, 0.0), (-0.6, 0.06), (-0.78, 0.04)], [0.08, 0.05, 0.03]), red, rim=0.03)
        for x, a in ((-0.66, -1), (-0.72, 1), (-0.74, -1), (-0.8, 1)):
            p.part([(x - 0.015, 0.04), (x + 0.04 * a, 0.04 - 0.12), (x + 0.015, 0.04)], spike, rim=0.01)
        stubs(p, [(-0.28, 0.24), (0.14, 0.24)], [(-0.2, 0.23), (0.22, 0.23)], dark, (0.07, 0.09))
        merged(p, [lambda e: ell(-0.1, 0.04, 0.36 - e, 0.2 - e, 0, 80), lambda e: tube([(0.2, 0.06), (0.36, 0.14)], [0.08 - e, 0.06 - e])], red,
               lambda d, p: [p.line([(x, -0.12), (x - 0.02, 0.22)], band, 10, d) for x in (-0.32, -0.16, 0.0, 0.14)])
        p.part(ell(0.42, 0.16, 0.08, 0.05), red, rim=0.02)
        p.eye(0.44, 0.14, 0.011, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.36), (0, -0.62), (0, -0.78)], [0.08, 0.05, 0.03]), red, rim=0.03)
        for s in (-1, 1):
            for y in (-0.68, -0.76): p.part([(0, y - 0.015), (s * 0.12, y), (0, y + 0.015)], spike, rim=0.01)
        stubs(p, [(-0.22, -0.2), (0.22, -0.2), (-0.2, 0.14), (0.2, 0.14)], [], dark, (0.08, 0.07))
        merged(p, [lambda e: ell(0, -0.06, 0.2 - e, 0.36 - e, 0, 80), lambda e: tube([(0, 0.26), (0, 0.42)], [0.07 - e, 0.05 - e])], red,
               lambda d, p: [p.line([(-0.18, y), (0.18, y)], band, 10, d) for y in (-0.24, -0.08, 0.08)])
        for k, y in enumerate([-0.32, -0.2, -0.08, 0.04, 0.16]):
            for s in (-1, 1): p.part([(s * 0.01, y - 0.05), (s * 0.08, y), (s * 0.01, y + 0.05)], plate, rim=0.012)
        p.part(ell(0, 0.48, 0.06, 0.08), red, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.035, 0.5, 0.011, C('1a1a1a'))
make('Fish_Pit_EngineWhale', engine_stegosaurus, 0.6)

# ------------------------------------------------------------------ redesign 33 (9 Dec): the drowned pawnshop
def ticket_tick(p, side):
    # a tick: a flat oval body as buff as a pawn ticket, with a darker shield near the front stamped with a dark spot
    # like a number, a tiny head with mouthparts, eight stub legs
    buff, shield, num, leg = C('d8c090'), C('a08050'), C('3a2a1a'), C('6a5030')
    if side:
        stubs(p, [(-0.14, 0.05), (-0.05, 0.05), (0.04, 0.05), (0.13, 0.05)], [], leg, (0.02, 0.035))
        p.part(ell(0, 0.0, 0.26, 0.06), buff, lambda d, p: p.line([(-0.22, 0.0), (0.22, 0.0)], C('c0a878'), 4, d), rim=0.02)
        p.part(ell(0.18, -0.03, 0.08, 0.035), shield, rim=0.015)
        p.part([(0.26, -0.02), (0.34, 0.0), (0.26, 0.02)], leg, rim=0.01)
    else:
        for s in (-1, 1):
            for k, y in enumerate((0.16, 0.06, -0.04, -0.14)):
                p.line([(s * 0.18, y), (s * 0.3, y + 0.04 - 0.03 * k)], leg, 9)
        p.part(ell(0, -0.04, 0.22, 0.3), buff, lambda d, p: [p.line([(-0.16, y), (0.16, y)], C('c0a878'), 4, d) for y in (-0.22, -0.14, -0.06)], rim=0.02)
        p.part(ell(0, 0.14, 0.13, 0.12), shield, lambda d, p: p.dot(0, 0.14, 0.04, num, d), rim=0.015)
        p.part([(-0.04, 0.26), (0, 0.36), (0.04, 0.26)], leg, rim=0.01)
make('Fish_Pit_TicketCrab', ticket_tick, 0.4)

def ledger_antlion(p, side):
    # an antlion larva (doodlebug): a fat round grey body bristled all over, a small flat head and a great pair of
    # curved sickle jaws held open in front; short stub legs
    body, bristle, dark, jaw = C('8a8478'), C('5a564c'), C('3a362e'), C('a08060')
    rnd = __import__('random').Random(3302)
    if side:
        stubs(p, [(-0.06, 0.12), (0.06, 0.12), (0.16, 0.1)], [], dark, (0.02, 0.035))
        merged(p, [lambda e: ell(-0.06, 0.0, 0.24 - e, 0.14 - e, 0, 80), lambda e: ell(0.2, 0.02, 0.07 - e, 0.05 - e)], body,
               lambda d, p: [p.line([(x, y), (x - 0.02, y - 0.03)], bristle, 3, d) for x, y in [(rnd.uniform(-0.28, 0.16), rnd.uniform(-0.12, 0.1)) for _ in range(24)]])
        p.line([(0.24, 0.0), (0.4, -0.04), (0.44, 0.04)], jaw, 9)
        p.dot(0.22, -0.01, 0.012, C('1a1a1a'))
    else:
        stubs(p, [(s * 0.2, y) for y in (0.04, 0.12, 0.2) for s in (-1, 1)], [], dark, (0.04, 0.02))
        merged(p, [lambda e: ell(0, -0.06, 0.22 - e, 0.26 - e, 0, 80), lambda e: ell(0, 0.24, 0.09 - e, 0.07 - e)], body,
               lambda d, p: [p.line([(x, y), (x * 1.1, y - 0.03)], bristle, 3, d) for x, y in [(rnd.uniform(-0.18, 0.18), rnd.uniform(-0.28, 0.16)) for _ in range(30)]])
        for s in (-1, 1):
            p.line([(s * 0.04, 0.3), (s * 0.14, 0.44), (s * 0.06, 0.56)], jaw, 10)
            p.dot(s * 0.05, 0.27, 0.012, C('1a1a1a'))
make('Fish_Pit_LedgerSnail', ledger_antlion, 0.45)

def three_ball_golden_lion_tamarin(p, side):
    # a golden lion tamarin: a little bright-gold monkey with a great gold mane round a small dark face, a long tail,
    # small stub hands and feet
    gold, mane, face, dark = C('f0a020'), C('f8c040'), C('4a2a18'), C('c87818')
    if side:
        p.part(tube([(-0.18, 0.06), (-0.38, 0.14), (-0.56, 0.06), (-0.62, -0.06)], [0.035, 0.03, 0.025, 0.02]), gold, rim=0.03)
        stubs(p, [(-0.1, 0.18), (0.1, 0.18)], [(-0.04, 0.17), (0.16, 0.17)], dark, (0.03, 0.04))
        merged(p, [lambda e: ell(-0.02, 0.06, 0.18 - e, 0.13 - e, 0, 80)], gold)
        p.part(ell(0.17, -0.1, 0.13, 0.12, 0.6), mane, rim=0.03)
        p.part(ell(0.26, -0.04, 0.07, 0.075), face, rim=0.02)
        p.eye(0.27, -0.07, 0.013, C('e8c070'))
    else:
        p.part(tube([(0, -0.16), (0.08, -0.38), (-0.02, -0.58)], [0.035, 0.03, 0.02]), gold, rim=0.03)
        stubs(p, [(-0.12, -0.08), (0.12, -0.08), (-0.12, 0.1), (0.12, 0.1)], [], dark, (0.035, 0.035))
        merged(p, [lambda e: ell(0, -0.02, 0.12 - e, 0.17 - e, 0, 80)], gold)
        p.part(ell(0, 0.2, 0.15, 0.13), mane, rim=0.03)
        p.part(ell(0, 0.27, 0.065, 0.07), face, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.025, 0.25, 0.012, C('e8c070'))
make('Fish_Pit_ThreeBallJelly', three_ball_golden_lion_tamarin, 0.45)

def grille_bongo(p, side):
    # a bongo: a chestnut-red forest antelope, a dark face with a white chevron between the eyes, big ears, long
    # spiralled horns swept back, and thin straight white stripes down its flanks like the bars of a grille; stub legs
    red, white, dark, horn = C('a8481c'), C('f0ece0'), C('3a2014'), C('d8c8a0')
    if side:
        p.part(tube([(-0.36, -0.02), (-0.46, 0.1)], [0.03, 0.02]), dark, rim=0.02)
        stubs(p, [(-0.26, 0.26), (0.14, 0.26)], [(-0.18, 0.25), (0.22, 0.25)], dark, (0.045, 0.12))
        merged(p, [lambda e: ell(-0.06, 0.04, 0.32 - e, 0.17 - e, 0, 80), lambda e: tube([(0.2, -0.02), (0.32, -0.18)], [0.08 - e, 0.06 - e])], red,
               lambda d, p: [p.line([(x, -0.11), (x, 0.17)], white, 5, d) for x in (-0.28, -0.2, -0.12, -0.04, 0.04, 0.12)])
        p.part(ell(0.38, -0.2, 0.1, 0.065, 0.3), dark, lambda d, p: p.line([(0.36, -0.24), (0.42, -0.2)], white, 6, d), rim=0.02)
        p.part(ell(0.28, -0.26, 0.06, 0.03, -0.5), red, rim=0.015)
        p.line(path(lambda u: (0.34 - 0.22 * u + 0.012 * math.sin(u * 14), -0.26 - 0.12 * u + 0.012 * math.cos(u * 14)), 24), horn, 11)
        p.eye(0.37, -0.22, 0.013, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.36), (0, -0.48)], [0.03, 0.02]), dark, rim=0.02)
        stubs(p, [(-0.17, -0.22), (0.17, -0.22), (-0.17, 0.14), (0.17, 0.14)], [], dark, (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.17 - e, 0.34 - e, 0, 80), lambda e: tube([(0, 0.24), (0, 0.38)], [0.07 - e, 0.06 - e])], red,
               lambda d, p: [p.line([(-0.16, y), (0.16, y)], white, 5, d) for y in (-0.26, -0.18, -0.1, -0.02, 0.06, 0.14)])
        p.part(ell(0, 0.44, 0.07, 0.09), dark, lambda d, p: p.line([(-0.04, 0.46), (0, 0.42), (0.04, 0.46)], white, 6, d), rim=0.02)
        for s in (-1, 1):
            p.part(ell(s * 0.11, 0.42, 0.06, 0.03, s * 0.3), red, rim=0.015)
            p.line(path(lambda u, s=s: (s * (0.04 + 0.05 * u + 0.01 * math.sin(u * 14)), 0.42 - 0.16 * u), 20), horn, 11)
make('Fish_Pit_GrilleEel', grille_bongo, 0.55)

def tallow_midshipman(p, side):
    # a midshipman (a toadfish): a broad flat head with a wide mouth and big eyes on top, a tapering body, brown above
    # and tallow-pale below, long low fins, and rows of little round glowing lights like brass buttons
    brown, pale, fin, light, core = C('7a6448'), C('e8d8b0'), C('8a7458'), C('f8d060'), C('fff4c0')
    if side:
        p.part([(-0.1, 0.0), (-0.4, 0.0), (-0.52, -0.06), (-0.52, 0.08), (-0.4, 0.06), (-0.1, 0.08)], fin, rim=0.02)
        merged(p, [lambda e: [(-0.46 + e, 0.02), (-0.2, -0.08 + e), (0.2, -0.12 + e), (0.36 - e, -0.06), (0.38 - e, 0.04), (0.2, 0.1 - e), (-0.2, 0.08 - e)]], brown,
               lambda d, p: [p.line([(-0.4, 0.05), (0.3, 0.06)], pale, 14, d)] + [p.dot(x, 0.07, 0.012, light, d) for x in [-0.34 + 0.06 * k for k in range(11)]] + [p.dot(x, 0.02, 0.01, light, d) for x in [-0.28 + 0.07 * k for k in range(8)]])
        p.line([(0.36, 0.02), (0.24, 0.03)], C('3a2a1a'), 4)
        p.eye(0.24, -0.08, 0.022, C('d8a020'))
    else:
        p.part([(-0.06, -0.3), (-0.14, -0.5), (0.14, -0.5), (0.06, -0.3)], fin, rim=0.02)
        for s in (-1, 1): p.part(ell(s * 0.2, 0.1, 0.12, 0.06, s * 0.5), fin, rim=0.02)
        merged(p, [lambda e: [(-0.06 + e, -0.42), (-0.14 + e, -0.1), (-0.2 + e, 0.2), (-0.16 + e, 0.36 - e), (0.16 - e, 0.36 - e), (0.2 - e, 0.2), (0.14 - e, -0.1), (0.06 - e, -0.42)]], brown,
               lambda d, p: [p.dot(s * 0.12, y, 0.012, light, d) for s in (-1, 1) for y in [-0.24 + 0.06 * k for k in range(9)]])
        for s in (-1, 1): p.eye(s * 0.08, 0.24, 0.026, C('d8a020'))
make('Fish_Pit_TallowCuttle', tallow_midshipman, 0.5)

def broker_skua(p, side):
    # a skua: a big heavy dark-brown seabird, white flashes at the base of the long angled wings, a hooked black beak,
    # a cold dark eye; stub feet
    brown, dark, white, beak = C('5a4632'), C('3a2c20'), C('f0ece0'), C('1a1614')
    if side:
        p.part([(-0.2, 0.0), (-0.48, 0.02), (-0.46, 0.1), (-0.2, 0.1)], dark, rim=0.02)
        stubs(p, [(0.02, 0.2)], [(0.08, 0.19)], C('1a1a1a'), (0.03, 0.035))
        merged(p, [lambda e: ell(-0.02, 0.06, 0.26 - e, 0.14 - e, -0.08, 80), lambda e: ell(0.24, -0.06, 0.11 - e, 0.1 - e)], brown)
        p.part([(0.14, -0.02), (-0.5, -0.06), (-0.4, 0.04), (0.12, 0.06)], dark, lambda d, p: p.line([(-0.02, -0.02), (-0.12, -0.02)], white, 12, d), rim=0.02)
        p.part([(0.33, -0.08), (0.44, -0.06), (0.47, 0.0), (0.42, -0.02), (0.33, -0.02)], beak, rim=0.012)
        p.eye(0.28, -0.09, 0.014, C('0a0a0a'))
    else:
        for s in (-1, 1):
            p.part([(s * 0.08, 0.14), (s * 0.4, 0.0), (s * 0.6, -0.2), (s * 0.4, -0.12), (s * 0.08, -0.06)], dark,
                   lambda d, p, s=s: p.line([(s * 0.36, -0.02), (s * 0.44, -0.08)], white, 12, d), rim=0.02)
        p.part([(-0.08, -0.22), (-0.1, -0.44), (0.1, -0.44), (0.08, -0.22)], dark, rim=0.02)
        merged(p, [lambda e: ell(0, -0.02, 0.12 - e, 0.24 - e, 0, 80), lambda e: ell(0, 0.24, 0.1 - e, 0.1 - e)], brown)
        p.part([(-0.03, 0.32), (0, 0.44), (0.03, 0.32)], beak, rim=0.012)
        for s in (-1, 1): p.eye(s * 0.05, 0.27, 0.013, C('0a0a0a'))
make('Fish_Pit_BrokerShark', broker_skua, 0.55)

def pledge_brachiosaurus(p, side):
    # a brachiosaurus: a huge body, front legs longer than the hind so the back slopes down, a very long neck held high,
    # a small head, a short tail; ledger-green spotted with gold like coins; heavy stub legs
    green, dark, gold, shine = C('4a7a5a'), C('2a4a38'), C('d8b040'), C('f8e090')
    rnd = __import__('random').Random(3307)
    if side:
        p.part(tube([(-0.36, 0.08), (-0.56, 0.16), (-0.68, 0.2)], [0.07, 0.04, 0.02]), green, rim=0.03)
        stubs(p, [(-0.26, 0.3), (0.12, 0.3)], [(-0.18, 0.29), (0.2, 0.29)], dark, (0.07, 0.1))
        merged(p, [lambda e: [(-0.4 + e, 0.1), (-0.3, -0.04 + e), (0.0, -0.12 + e), (0.22 - e, -0.14 + e), (0.28 - e, 0.06), (0.2, 0.24 - e), (-0.3, 0.24 - e)],
                   lambda e: tube([(0.16, -0.06), (0.28, -0.36), (0.34, -0.66)], [0.09 - e, 0.06 - e, 0.045 - e])], green,
               lambda d, p: [p.dot(rnd.uniform(-0.32, 0.22), rnd.uniform(-0.08, 0.2), rnd.uniform(0.018, 0.03), gold, d) for _ in range(16)] + [p.dot(rnd.uniform(0.2, 0.32), rnd.uniform(-0.5, -0.1), 0.016, gold, d) for _ in range(5)])
        p.part(ell(0.4, -0.7, 0.08, 0.05, 0.2), green, rim=0.02)
        p.eye(0.4, -0.72, 0.011, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.34), (0.04, -0.54), (0, -0.68)], [0.07, 0.04, 0.02]), green, rim=0.03)
        stubs(p, [(-0.2, -0.2), (0.2, -0.2), (-0.2, 0.14), (0.2, 0.14)], [], dark, (0.08, 0.07))
        merged(p, [lambda e: ell(0, -0.04, 0.2 - e, 0.32 - e, 0, 80), lambda e: tube([(0, 0.24), (0, 0.6)], [0.08 - e, 0.05 - e])], green,
               lambda d, p: [p.dot(rnd.uniform(-0.16, 0.16), rnd.uniform(-0.3, 0.22), rnd.uniform(0.018, 0.03), gold, d) for _ in range(16)])
        p.part(ell(0, 0.64, 0.05, 0.07), green, rim=0.02)
        for s in (-1, 1): p.eye(s * 0.03, 0.66, 0.01, C('1a1a1a'))
make('Fish_Pit_PledgeWhale', pledge_brachiosaurus, 0.6)

# ------------------------------------------------------------------ redesign 34 (9 Dec): the drowned bowling alley
def tenpin_crane(p, side):
    # a red-crowned crane: tall, upright and snow-white, a long neck with a black throat and a black band low on it like
    # a tenpin's stripe, a red crown, a long pale bill, black tail plumes; long stub legs
    white, black, red, billc, leg = C('f6f6f2'), C('1e1e20'), C('d02828'), C('c8c0a0'), C('3a3a3a')
    if side:
        stubs(p, [(-0.04, 0.36)], [(0.04, 0.35)], leg, (0.03, 0.16))
        p.part([(-0.24, 0.04), (-0.4, 0.12), (-0.36, 0.0), (-0.22, -0.04)], black, rim=0.02)
        merged(p, [lambda e: ell(-0.04, 0.06, 0.22 - e, 0.14 - e, -0.2, 80), lambda e: tube([(0.12, -0.02), (0.16, -0.3), (0.2, -0.5)], [0.06 - e, 0.04 - e, 0.035 - e])], white,
               lambda d, p: p.line([(0.13, -0.16), (0.17, -0.2)], black, 18, d))
        p.part(ell(0.22, -0.54, 0.06, 0.045), black, rim=0.02)
        p.part(ell(0.21, -0.58, 0.035, 0.02), red, rim=0.01)
        p.part([(0.27, -0.56), (0.44, -0.52), (0.27, -0.51)], billc, rim=0.012)
        p.eye(0.23, -0.55, 0.011, C('e8e8e8'))
    else:
        stubs(p, [(-0.08, 0.0), (0.08, 0.0)], [], leg, (0.03, 0.04))
        p.part([(-0.1, -0.2), (0, -0.4), (0.1, -0.2)], black, rim=0.02)
        merged(p, [lambda e: ell(0, -0.04, 0.15 - e, 0.22 - e, 0, 80), lambda e: tube([(0, 0.16), (0, 0.36)], [0.05 - e, 0.04 - e])], white,
               lambda d, p: p.line([(-0.05, 0.24), (0.05, 0.24)], black, 16, d))
        p.part(ell(0, 0.4, 0.05, 0.06), black, lambda d, p: p.dot(0, 0.41, 0.025, red, d), rim=0.02)
        p.part([(-0.015, 0.45), (0, 0.6), (0.015, 0.45)], billc, rim=0.012)
make('Fish_Pit_TenpinCrab', tenpin_crane, 0.55)

def ball_dung_beetle(p, side):
    # a dung beetle: a round glossy black scarab with a flat toothed shovel head and spiny stub legs, rolling a dark
    # ball bigger than itself
    black, sheen, ball, ballhi, leg = C('16161a'), C('4a4a58'), C('5a4430'), C('7a6248'), C('2a2a2e')
    if side:
        p.part(ell(-0.28, 0.0, 0.2, 0.2), ball, lambda d, p: p.line(ell(-0.3, -0.04, 0.12, 0.1, 0, 14, 3.4, 4.6), ballhi, 8, d), rim=0.03)
        stubs(p, [(-0.02, 0.14), (0.12, 0.14)], [(0.2, 0.12)], leg, (0.02, 0.04))
        merged(p, [lambda e: ell(0.08, 0.04, 0.16 - e, 0.11 - e, 0, 80), lambda e: [(0.2, -0.02 + e), (0.34 - e, 0.04), (0.2, 0.1 - e)]], black,
               lambda d, p: p.line(ell(0.06, 0.02, 0.1, 0.06, 0, 14, 3.5, 4.8), sheen, 10, d))
        p.line([(-0.06, 0.08), (-0.1, 0.04)], leg, 8)
    else:
        p.part(ell(0, -0.32, 0.18, 0.18), ball, lambda d, p: p.line(ell(-0.03, -0.35, 0.1, 0.1, 0, 14, 2.0, 3.4), ballhi, 8, d), rim=0.03)
        stubs(p, [(s * 0.15, y) for y in (-0.06, 0.06) for s in (-1, 1)], [], leg, (0.04, 0.02))
        for s in (-1, 1): p.line([(s * 0.1, -0.12), (s * 0.12, -0.2)], leg, 8)
        merged(p, [lambda e: ell(0, 0.0, 0.14 - e, 0.17 - e, 0, 80), lambda e: [(-0.12 + e, 0.12), (0, 0.3 - e), (0.12 - e, 0.12)]], black,
               lambda d, p: [p.line([(0, -0.15), (0, 0.12)], sheen, 4, d), p.line(ell(-0.05, -0.02, 0.06, 0.1, 0, 12, 1.8, 3.4), sheen, 8, d)])
        for k in (-1, 0, 1): p.line([(k * 0.06, 0.26), (k * 0.07, 0.3)], leg, 6)
make('Fish_Pit_BallSnail', ball_dung_beetle, 0.45)

def shoe_shrew(p, side):
    # a shrew: tiny and busy, red-brown above and cream below like a hired bowling shoe, a long pointed whiskery nose,
    # tiny eyes and ears, a thin tail; stub feet
    red, cream, dark, nose = C('a84a2a'), C('f0e4c8'), C('3a1a10'), C('d89080')
    if side:
        p.part(tube([(-0.2, 0.04), (-0.4, 0.06)], [0.025, 0.015]), red, rim=0.02)
        stubs(p, [(-0.1, 0.12), (0.08, 0.12)], [], cream, (0.03, 0.025))
        merged(p, [lambda e: ell(-0.02, 0.02, 0.2 - e, 0.1 - e, 0, 80), lambda e: [(0.14, -0.06 + e), (0.36 - e, 0.02), (0.14, 0.08 - e)]], red,
               lambda d, p: [p.part(ell(0.0, 0.08, 0.16, 0.04), cream, None, 0.0), p.line([(-0.16, 0.06), (0.24, 0.06)], cream, 10, d)])
        p.dot(0.36, 0.02, 0.014, nose)
        for k in range(2): p.line([(0.32, 0.02), (0.42, -0.02 + 0.04 * k)], cream, 2)
        p.eye(0.18, -0.02, 0.01, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.2), (0, -0.42)], [0.025, 0.015]), red, rim=0.02)
        stubs(p, [(-0.1, -0.08), (0.1, -0.08), (-0.1, 0.08), (0.1, 0.08)], [], cream, (0.025, 0.03))
        merged(p, [lambda e: ell(0, -0.02, 0.11 - e, 0.2 - e, 0, 80), lambda e: [(-0.07 + e, 0.14), (0, 0.36 - e), (0.07 - e, 0.14)]], red,
               lambda d, p: p.line([(0, -0.18), (0, 0.16)], cream, 10, d))
        p.dot(0, 0.36, 0.014, nose)
        for s in (-1, 1): p.eye(s * 0.04, 0.18, 0.01, C('0a0a0a'))
make('Fish_Pit_ShoeJelly', shoe_shrew, 0.4)

def gutter_coypu(p, side):
    # a coypu: a big brown water rodent, a blunt head with white whiskers and big bright orange front teeth, small ears,
    # a long round scaly tail; webbed stub feet
    brown, dark, tail, orange, white = C('6a5038'), C('4a3424'), C('8a7a6a'), C('f08020'), C('ece8e0')
    if side:
        p.part(tube([(-0.3, 0.08), (-0.52, 0.14), (-0.7, 0.12)], [0.04, 0.03, 0.015]), tail, lambda d, p: [p.line([(x, 0.08), (x, 0.17)], dark, 3, d) for x in (-0.4, -0.48, -0.56, -0.64)], rim=0.02)
        stubs(p, [(-0.18, 0.2), (0.12, 0.2)], [(-0.1, 0.19), (0.18, 0.19)], dark, (0.05, 0.035))
        merged(p, [lambda e: ell(-0.04, 0.06, 0.3 - e, 0.16 - e, 0, 80), lambda e: ell(0.28, 0.02, 0.13 - e, 0.11 - e)], brown)
        p.part(ell(0.22, -0.08, 0.035, 0.03), dark, rim=0.015)
        p.part([(0.38, 0.06), (0.42, 0.06), (0.42, 0.13), (0.38, 0.13)], orange, rim=0.01)
        for k in range(3): p.line([(0.38, 0.03), (0.52, -0.02 + 0.04 * k)], white, 3)
        p.dot(0.41, 0.0, 0.016, C('2a1a10'))
        p.eye(0.32, -0.03, 0.014, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.3), (0.04, -0.52), (0, -0.7)], [0.04, 0.03, 0.015]), tail, rim=0.02)
        stubs(p, [(-0.17, -0.16), (0.17, -0.16), (-0.17, 0.1), (0.17, 0.1)], [], dark, (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.17 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.3, 0.12 - e, 0.12 - e)], brown)
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.36, 0.03, 0.03), dark, rim=0.015)
            p.eye(s * 0.06, 0.34, 0.013, C('0a0a0a'))
            p.line([(s * 0.04, 0.42), (s * 0.16, 0.46)], white, 3)
        p.part([(-0.03, 0.42), (0.03, 0.42), (0.03, 0.47), (-0.03, 0.47)], orange, rim=0.01)
make('Fish_Pit_GutterEel', gutter_coypu, 0.5)

def score_numbat(p, side):
    # a numbat: small and slender, grey at the front going to rust at the back, a pointed nose with a dark stripe through
    # the eye, a row of white stripes across the back like chalk tally marks, a bushy tail; stub legs
    grey, rust, white, dark = C('a0644a'), C('b05a30'), C('f4f0e8'), C('2a1a14')
    if side:
        p.part(tube([(-0.24, 0.0), (-0.42, -0.1), (-0.52, -0.22)], [0.05, 0.07, 0.06]), grey, lambda d, p: p.line([(-0.3, -0.04), (-0.5, -0.2)], C('6a5a50'), 12, d), rim=0.03)
        stubs(p, [(-0.14, 0.16), (0.1, 0.16)], [(-0.06, 0.15), (0.16, 0.15)], dark, (0.03, 0.04))
        merged(p, [lambda e: ell(-0.02, 0.04, 0.24 - e, 0.12 - e, 0, 80), lambda e: [(0.18, -0.06 + e), (0.4 - e, 0.04), (0.18, 0.1 - e)]], grey,
               lambda d, p: [p.part(ell(-0.12, 0.04, 0.14, 0.1), rust, None, 0.0)] + [p.line([(x, -0.07), (x - 0.01, 0.06)], white, 6, d) for x in (-0.22, -0.16, -0.1, -0.04, 0.02)])
        p.line([(0.16, 0.0), (0.34, 0.02)], dark, 5)
        p.eye(0.24, 0.0, 0.012, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.24), (0.04, -0.44), (0, -0.58)], [0.05, 0.07, 0.05]), grey, rim=0.03)
        stubs(p, [(-0.14, -0.12), (0.14, -0.12), (-0.14, 0.1), (0.14, 0.1)], [], dark, (0.04, 0.03))
        merged(p, [lambda e: ell(0, -0.02, 0.12 - e, 0.24 - e, 0, 80), lambda e: [(-0.08 + e, 0.18), (0, 0.42 - e), (0.08 - e, 0.18)]], grey,
               lambda d, p: [p.part(ell(0, -0.12, 0.1, 0.13), rust, None, 0.0)] + [p.line([(-0.11, y), (0.11, y)], white, 6, d) for y in (-0.2, -0.14, -0.08, -0.02, 0.04)])
        for s in (-1, 1): p.line([(s * 0.03, 0.18), (s * 0.06, 0.32)], dark, 4); p.eye(s * 0.045, 0.24, 0.011, C('0a0a0a'))
make('Fish_Pit_ScoreCuttle', score_numbat, 0.5)

def strike_cape_buffalo(p, side):
    # a Cape buffalo: massive, black and round in the body like a bowling ball, great horns meeting in a boss across the
    # forehead and sweeping down and up, drooping ears; heavy stub legs
    black, sheen, horn, boss = C('1e1c1c'), C('3e3a3a'), C('6a6258'), C('8a8070')
    if side:
        p.part(tube([(-0.36, -0.02), (-0.46, 0.14)], [0.03, 0.02]), black, rim=0.02)
        stubs(p, [(-0.26, 0.26), (0.12, 0.26)], [(-0.18, 0.25), (0.2, 0.25)], black, (0.06, 0.08))
        merged(p, [lambda e: ell(-0.06, 0.04, 0.34 - e, 0.22 - e, 0, 80), lambda e: ell(0.32, 0.06, 0.12 - e, 0.12 - e)], black,
               lambda d, p: p.line(ell(-0.08, 0.0, 0.24, 0.14, 0, 18, 3.6, 5.2), sheen, 14, d))
        p.part([(0.22, -0.08), (0.36, -0.1), (0.44, -0.02), (0.48, -0.12), (0.4, -0.16), (0.24, -0.14)], horn, rim=0.02)
        p.part(ell(0.3, -0.1, 0.06, 0.04), boss, rim=0.015)
        p.part(ell(0.24, 0.0, 0.05, 0.025, 0.5), black, rim=0.015)
        p.eye(0.36, 0.02, 0.014, C('8a2a1a'))
        p.dot(0.43, 0.12, 0.02, sheen)
    else:
        p.part(tube([(0, -0.38), (0, -0.52)], [0.03, 0.02]), black, rim=0.02)
        stubs(p, [(-0.22, -0.2), (0.22, -0.2), (-0.22, 0.14), (0.22, 0.14)], [], black, (0.07, 0.07))
        merged(p, [lambda e: ell(0, -0.04, 0.24 - e, 0.36 - e, 0, 80), lambda e: ell(0, 0.36, 0.11 - e, 0.12 - e)], black,
               lambda d, p: p.line([(0, -0.3), (0, 0.2)], sheen, 16, d))
        p.part([(-0.24, 0.4), (-0.3, 0.28), (-0.2, 0.32), (0, 0.4), (0.2, 0.32), (0.3, 0.28), (0.24, 0.4), (0, 0.46)], horn, rim=0.02)
        p.part(ell(0, 0.42, 0.1, 0.04), boss, rim=0.015)
        for s in (-1, 1): p.eye(s * 0.06, 0.36, 0.013, C('8a2a1a'))
make('Fish_Pit_StrikeShark', strike_cape_buffalo, 0.6)

def perfect_game_uintatherium(p, side):
    # a uintatherium: a huge heavy body like a rhino's, maple-pale spotted red like an old ball, a long head with three
    # pairs of blunt knobs along the top, short downward sabre tusks; heavy stub legs
    maple, spot, dark, knob, tusk = C('e0c8a0'), C('b83a28'), C('8a7050'), C('c8a878'), C('f4f0e0')
    rnd = __import__('random').Random(3407)
    if side:
        p.part(tube([(-0.4, 0.0), (-0.5, 0.12)], [0.03, 0.02]), dark, rim=0.02)
        stubs(p, [(-0.28, 0.28), (0.14, 0.28)], [(-0.2, 0.27), (0.22, 0.27)], dark, (0.07, 0.09))
        merged(p, [lambda e: ell(-0.06, 0.06, 0.38 - e, 0.22 - e, 0, 80), lambda e: [(0.22, -0.08 + e), (0.5 - e, -0.02 + e), (0.54 - e, 0.1), (0.3, 0.16 - e)]], maple,
               lambda d, p: [p.dot(rnd.uniform(-0.38, 0.24), rnd.uniform(-0.1, 0.22), rnd.uniform(0.02, 0.035), spot, d) for _ in range(14)])
        for x, h in ((0.28, 0.08), (0.38, 0.06), (0.48, 0.05)):
            p.part(ell(x, -0.06 - h * 0.5, 0.025, h), knob, rim=0.012)
        p.part([(0.46, 0.1), (0.44, 0.24), (0.42, 0.11)], tusk, rim=0.01)
        p.eye(0.4, 0.02, 0.012, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.38), (0, -0.5)], [0.03, 0.02]), dark, rim=0.02)
        stubs(p, [(-0.24, -0.2), (0.24, -0.2), (-0.24, 0.14), (0.24, 0.14)], [], dark, (0.08, 0.07))
        merged(p, [lambda e: ell(0, -0.04, 0.24 - e, 0.38 - e, 0, 80), lambda e: [(-0.1 + e, 0.3), (-0.08 + e, 0.6 - e), (0.08 - e, 0.6 - e), (0.1 - e, 0.3)]], maple,
               lambda d, p: [p.dot(rnd.uniform(-0.2, 0.2), rnd.uniform(-0.34, 0.24), rnd.uniform(0.02, 0.035), spot, d) for _ in range(14)])
        for s in (-1, 1):
            for y in (0.36, 0.46, 0.56): p.dot(s * 0.06, y, 0.03, knob)
            p.eye(s * 0.09, 0.42, 0.011, C('1a1a1a'))
make('Fish_Pit_PerfectGameWhale', perfect_game_uintatherium, 0.6)

# ------------------------------------------------------------------ redesign 35 (9 Dec): the drowned cottage hospital
def bedpan_spoonbill(p, side):
    # a spoonbill: a tall rose-pink wading bird, a bare black face, a little crest at the back of the head, and a long flat
    # bill ending in a broad round spoon, white enamel rimmed with blue like a bedpan; long dark stub legs
    white, black, enamel, rim_, leg = C('f0b0c0'), C('2a2a2c'), C('f4f6f8'), C('3a6ab0'), C('a03a4a')
    if side:
        stubs(p, [(-0.04, 0.34)], [(0.04, 0.33)], leg, (0.025, 0.14))
        merged(p, [lambda e: ell(-0.06, 0.06, 0.24 - e, 0.13 - e, -0.15, 80), lambda e: tube([(0.12, 0.0), (0.18, -0.24), (0.22, -0.4)], [0.05 - e, 0.04 - e, 0.035 - e])], white)
        p.part([(0.16, -0.42), (0.06, -0.46), (0.16, -0.38)], white, rim=0.015)
        p.part(ell(0.24, -0.42, 0.05, 0.04), white, lambda d, p: p.dot(0.26, -0.42, 0.025, black, d), rim=0.02)
        p.part([(0.28, -0.44), (0.46, -0.4), (0.46, -0.38), (0.28, -0.4)], C('5a5a5a'), rim=0.01)
        p.part(ell(0.5, -0.39, 0.05, 0.03), enamel, lambda d, p: p.line(ell(0.5, -0.39, 0.045, 0.026, 0, 16), rim_, 5, d), rim=0.012)
        p.eye(0.25, -0.43, 0.01, C('c82020'))
    else:
        stubs(p, [(-0.08, 0.0), (0.08, 0.0)], [], leg, (0.03, 0.04))
        p.part([(-0.1, -0.2), (0, -0.36), (0.1, -0.2)], white, rim=0.02)
        merged(p, [lambda e: ell(0, -0.04, 0.14 - e, 0.22 - e, 0, 80), lambda e: tube([(0, 0.16), (0, 0.32)], [0.045 - e, 0.035 - e])], white)
        p.part(ell(0, 0.36, 0.05, 0.06), white, lambda d, p: p.dot(0, 0.38, 0.03, black, d), rim=0.02)
        p.part([(-0.015, 0.42), (-0.015, 0.56), (0.015, 0.56), (0.015, 0.42)], C('5a5a5a'), rim=0.01)
        p.part(ell(0, 0.6, 0.05, 0.05), enamel, lambda d, p: p.line(ell(0, 0.6, 0.045, 0.045, 0, 16), rim_, 5, d), rim=0.012)
make('Fish_Pit_BedpanCrab', bedpan_spoonbill, 0.55)

def thermometer_tarsier(p, side):
    # a tarsier: tiny and brown, enormous round amber eyes, big thin ears, long thin fingers with round pads, long hind
    # legs folded (stubs here), and a long thin bare tail with a tuft at the end, a fine red line down it like mercury
    fur, pale, ear, eye, red = C('9a7a58'), C('c8b090'), C('b89a80'), C('d89a30'), C('c83030')
    if side:
        p.line(path(lambda u: (-0.14 - 0.1 * u, 0.12 + 0.4 * u), 12), C('8a6a50'), 6)
        p.line(path(lambda u: (-0.14 - 0.1 * u, 0.12 + 0.36 * u), 10), red, 2)
        p.part(ell(-0.24, 0.54, 0.03, 0.05), fur, rim=0.015)
        stubs(p, [(-0.04, 0.2)], [(0.04, 0.2)], pale, (0.06, 0.03))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.12 - e, 0.17 - e, 0.2, 80), lambda e: ell(0.08, -0.18, 0.11 - e, 0.1 - e)], fur)
        p.part(ell(0.02, -0.3, 0.04, 0.06, -0.3), ear, rim=0.015)
        p.dot(0.14, -0.18, 0.05, eye); p.dot(0.15, -0.18, 0.025, C('0a0a0a'))
        p.line([(0.08, 0.0), (0.18, -0.02), (0.22, 0.02)], pale, 5)
    else:
        p.line(path(lambda u: (0.04 * math.sin(u * 3), -0.16 - 0.44 * u), 12), C('8a6a50'), 6)
        p.part(ell(0, -0.62, 0.03, 0.05), fur, rim=0.015)
        stubs(p, [(-0.12, -0.08), (0.12, -0.08), (-0.1, 0.1), (0.1, 0.1)], [], pale, (0.04, 0.04))
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.16 - e, 0, 80), lambda e: ell(0, 0.2, 0.12 - e, 0.1 - e)], fur)
        for s in (-1, 1):
            p.part(ell(s * 0.12, 0.26, 0.04, 0.06, s * 0.4), ear, rim=0.015)
            p.dot(s * 0.05, 0.22, 0.045, eye); p.dot(s * 0.05, 0.22, 0.022, C('0a0a0a'))
make('Fish_Pit_ThermometerSnail', thermometer_tarsier, 0.45)

def bandage_webspinner(p, side):
    # a webspinner: a tiny slender pale insect, swollen silk-spinning front feet, a strand of pale silk wound behind it,
    # short feelers; stub legs
    body, feet, silk, dark = C('d8c8b0'), C('f0e8d8'), C('f8f4ec', 220), C('8a7a68')
    if side:
        p.line(path(lambda u: (-0.5 + 0.3 * u, 0.06 + 0.04 * math.sin(u * 20)), 30), silk, 5)
        stubs(p, [(-0.06, 0.06), (0.06, 0.06)], [], dark, (0.02, 0.03))
        merged(p, [lambda e: tube([(-0.26, 0.02), (0.0, 0.0), (0.18, -0.01)], [0.04 - e, 0.05 - e, 0.04 - e])], body,
               lambda d, p: [p.line([(x, -0.04), (x, 0.04)], dark, 3, d) for x in (-0.2, -0.14, -0.08, -0.02)])
        p.part(ell(0.18, 0.06, 0.05, 0.035), feet, rim=0.015)
        p.line([(0.2, -0.03), (0.34, -0.1)], dark, 4)
        p.eye(0.21, -0.02, 0.01, C('1a1a1a'))
    else:
        p.line(path(lambda u: (0.04 * math.sin(u * 20), -0.6 + 0.3 * u), 30), silk, 5)
        stubs(p, [(s * 0.07, y) for y in (-0.06, 0.04) for s in (-1, 1)], [], dark, (0.03, 0.02))
        merged(p, [lambda e: tube([(0, -0.3), (0, 0.0), (0, 0.22)], [0.04 - e, 0.05 - e, 0.04 - e])], body,
               lambda d, p: [p.line([(-0.04, y), (0.04, y)], dark, 3, d) for y in (-0.22, -0.15, -0.08)])
        for s in (-1, 1):
            p.part(ell(s * 0.09, 0.16, 0.045, 0.04), feet, rim=0.015)
            p.line([(s * 0.02, 0.26), (s * 0.1, 0.4)], dark, 4)
make('Fish_Pit_BandageJelly', bandage_webspinner, 0.4)

def drip_mosquito(p, side):
    # a mosquito: a big pale one, a slender banded body, narrow clear wings, long banded stub legs, a fine needle of a
    # proboscis, feathery feelers
    body, band, wing, leg, needle = C('c8c0b0'), C('5a5048'), C('dce6ec', 230), C('8a8070'), C('3a3430')
    if side:
        p.part([(-0.02, -0.06), (-0.4, -0.22), (-0.42, -0.16), (-0.02, -0.02)], wing, rim=0.012)
        for x in (-0.08, 0.02, 0.1): p.line([(x, 0.02), (x - 0.06, 0.2), (x - 0.1, 0.36)], leg, 5)
        p.part(tube([(-0.38, 0.06), (-0.16, 0.02), (0.06, -0.02)], [0.03, 0.04, 0.05]), body, lambda d, p: [p.line([(x, -0.02), (x, 0.08)], band, 5, d) for x in (-0.32, -0.26, -0.2)], rim=0.015)
        p.part(ell(0.12, -0.04, 0.05, 0.045), body, rim=0.015)
        p.line([(0.16, -0.03), (0.42, 0.06)], needle, 3)
        p.line([(0.15, -0.07), (0.26, -0.16)], C('a89a88'), 4)
    else:
        for s in (-1, 1):
            p.part([(s * 0.03, 0.06), (s * 0.18, -0.28), (s * 0.12, -0.3), (s * 0.02, 0.0)], wing, rim=0.012)
            for y, a in ((0.08, 0.3), (0.02, 0.0), (-0.04, -0.3)): p.line([(s * 0.03, y), (s * 0.22, y + a * 0.3), (s * 0.34, y + a * 0.6)], leg, 5)
        p.part(tube([(0, -0.34), (0, -0.06), (0, 0.1)], [0.03, 0.04, 0.05]), body, lambda d, p: [p.line([(-0.03, y), (0.03, y)], band, 5, d) for y in (-0.28, -0.22, -0.16)], rim=0.015)
        p.part(ell(0, 0.16, 0.045, 0.045), body, rim=0.015)
        p.line([(0, 0.2), (0, 0.46)], needle, 3)
        for s in (-1, 1): p.line([(s * 0.02, 0.2), (s * 0.1, 0.3)], C('a89a88'), 4)
make('Fish_Pit_DripEel', drip_mosquito, 0.45)

def starch_mountain_goat(p, side):
    # a mountain goat: white and shaggy, crisp as starch, a hump of shoulder, a long white beard like a starched bib,
    # short black dagger horns, black eyes and nose; black hoofed stubs
    white, shade, black = C('f4f2ec'), C('d8d4c8'), C('1e1e20')
    if side:
        p.part(tube([(-0.32, -0.02), (-0.38, 0.06)], [0.03, 0.025]), white, rim=0.02)
        stubs(p, [(-0.24, 0.26), (0.12, 0.26)], [(-0.16, 0.25), (0.2, 0.25)], black, (0.045, 0.09))
        merged(p, [lambda e: [(-0.34 + e, 0.0), (-0.2, -0.1 + e), (0.08, -0.16 + e), (0.22 - e, -0.08), (0.24 - e, 0.12), (0.1, 0.2 - e), (-0.3, 0.18 - e)],
                   lambda e: ell(0.3, -0.12, 0.1 - e, 0.08 - e, 0.3)], white,
               lambda d, p: [p.line([(x, 0.06), (x - 0.02, 0.2)], shade, 6, d) for x in (-0.24, -0.14, -0.04, 0.06, 0.16)])
        p.part([(0.3, -0.06), (0.34, 0.1), (0.38, -0.04)], white, rim=0.015)
        p.part([(0.26, -0.18), (0.22, -0.32), (0.28, -0.2)], black, rim=0.012)
        p.dot(0.4, -0.06, 0.014, black)
        p.eye(0.31, -0.14, 0.012, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.34), (0, -0.42)], [0.03, 0.025]), white, rim=0.02)
        stubs(p, [(-0.15, -0.2), (0.15, -0.2), (-0.15, 0.12), (0.15, 0.12)], [], black, (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.17 - e, 0.32 - e, 0, 80), lambda e: ell(0, 0.34, 0.08 - e, 0.11 - e)], white,
               lambda d, p: [p.line([(x, -0.3), (x, 0.2)], shade, 6, d) for x in (-0.1, 0.0, 0.1)])
        for s in (-1, 1):
            p.part([(s * 0.03, 0.34), (s * 0.06, 0.22), (s * 0.06, 0.34)], black, rim=0.012)
            p.eye(s * 0.055, 0.38, 0.012, C('0a0a0a'))
        p.dot(0, 0.45, 0.014, black)
make('Fish_Pit_StarchCuttle', starch_mountain_goat, 0.55)

def night_sister_fossa(p, side):
    # a fossa: long, sleek and low, russet-brown, paler beneath, a small round head with round ears, a long tail as long
    # as its body; stub legs
    russet, pale, dark = C('9a5a30'), C('c89a70'), C('4a2a18')
    if side:
        p.part(tube([(-0.3, 0.04), (-0.56, 0.1), (-0.78, 0.04)], [0.04, 0.035, 0.025]), russet, rim=0.03)
        stubs(p, [(-0.2, 0.18), (0.12, 0.18)], [(-0.12, 0.17), (0.2, 0.17)], dark, (0.035, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.3 - e, 0.11 - e, 0, 80), lambda e: ell(0.3, -0.02, 0.1 - e, 0.08 - e)], russet,
               lambda d, p: p.line([(-0.28, 0.1), (0.26, 0.06)], pale, 10, d))
        p.part(ell(0.26, -0.1, 0.035, 0.035), russet, lambda d, p: p.dot(0.26, -0.1, 0.018, dark, d), rim=0.015)
        p.dot(0.4, 0.0, 0.016, dark)
        p.eye(0.32, -0.04, 0.014, C('c89020'))
    else:
        p.part(tube([(0, -0.3), (0.06, -0.56), (0, -0.78)], [0.04, 0.035, 0.025]), russet, rim=0.03)
        stubs(p, [(-0.12, -0.18), (0.12, -0.18), (-0.12, 0.12), (0.12, 0.12)], [], dark, (0.04, 0.04))
        merged(p, [lambda e: ell(0, -0.02, 0.11 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.32, 0.09 - e, 0.1 - e)], russet)
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.38, 0.035, 0.035), russet, lambda d, p, s=s: p.dot(s * 0.08, 0.38, 0.018, dark, d), rim=0.015)
            p.eye(s * 0.04, 0.35, 0.013, C('c89020'))
        p.dot(0, 0.42, 0.014, dark)
make('Fish_Pit_NightSisterShark', night_sister_fossa, 0.55)

def linen_chalicothere(p, side):
    # a chalicothere: a long horse-like head, high shoulders and a back sloping down to the hips, long front legs with
    # great hooked claws curled under (knuckle-walking), white all over as a starched sheet; heavy stub legs
    white, shade, claw, dark = C('f2efe6'), C('d4cfc0'), C('5a5048'), C('8a8070')
    if side:
        p.part(tube([(-0.38, 0.1), (-0.48, 0.18)], [0.03, 0.02]), white, rim=0.02)
        stubs(p, [(-0.28, 0.3)], [(-0.2, 0.29)], dark, (0.06, 0.07))
        stubs(p, [(0.12, 0.3)], [(0.2, 0.29)], dark, (0.06, 0.12))
        for x in (0.14, 0.22): p.line([(x - 0.03, 0.38), (x + 0.03, 0.42), (x + 0.06, 0.36)], claw, 7)
        merged(p, [lambda e: [(-0.4 + e, 0.12), (-0.3, 0.0 + e), (0.0, -0.16 + e), (0.2 - e, -0.2 + e), (0.28 - e, -0.04), (0.2, 0.22 - e), (-0.32, 0.22 - e)],
                   lambda e: tube([(0.2, -0.12), (0.36, -0.22), (0.5, -0.18)], [0.08 - e, 0.06 - e, 0.05 - e])], white,
               lambda d, p: [p.line([(x, -0.08), (x - 0.04, 0.18)], shade, 8, d) for x in (-0.2, -0.06, 0.08)])
        p.part(ell(0.38, -0.3, 0.03, 0.05, -0.3), white, rim=0.015)
        p.dot(0.54, -0.16, 0.016, dark)
        p.eye(0.42, -0.24, 0.012, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.36), (0.04, -0.48)], [0.03, 0.02]), white, rim=0.02)
        stubs(p, [(-0.2, -0.22), (0.2, -0.22), (-0.22, 0.16), (0.22, 0.16)], [], dark, (0.07, 0.07))
        for s in (-1, 1): p.line([(s * 0.26, 0.2), (s * 0.3, 0.26), (s * 0.26, 0.3)], claw, 7)
        merged(p, [lambda e: ell(0, -0.04, 0.22 - e, 0.34 - e, 0, 80), lambda e: tube([(0, 0.28), (0, 0.56)], [0.08 - e, 0.06 - e])], white,
               lambda d, p: [p.line([(-0.2, y), (0.2, y)], shade, 8, d) for y in (-0.2, -0.06, 0.08)])
        for s in (-1, 1):
            p.part(ell(s * 0.07, 0.42, 0.03, 0.045), white, rim=0.015)
            p.eye(s * 0.05, 0.48, 0.011, C('1a1a1a'))
make('Fish_Pit_LinenWhale', linen_chalicothere, 0.6)

# ------------------------------------------------------------------ redesign 36 (9 Dec): the drowned weather station
def barometer_groundhog(p, side):
    # a groundhog: a fat brown burrowing marmot, grizzled on the back, a short flat dark tail, small round ears, a blunt
    # pale muzzle with big yellow front teeth; black stubby paws
    fur, grizzle, pale, dark, tooth = C('8a6440'), C('b8946a'), C('c8b08a'), C('2a2018'), C('e8c840')
    if side:
        p.part(tube([(-0.26, 0.02), (-0.4, 0.0)], [0.045, 0.035]), C('4a3626'), rim=0.02)
        stubs(p, [(-0.14, 0.18), (0.12, 0.18)], [(-0.08, 0.17), (0.18, 0.17)], dark, (0.045, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.26 - e, 0.16 - e, 0, 80), lambda e: ell(0.24, -0.02, 0.1 - e, 0.09 - e)], fur,
               lambda d, p: [p.line([(x, -0.08), (x + 0.04, 0.0)], grizzle, 4, d) for x in (-0.2, -0.12, -0.04, 0.04, 0.12)])
        p.part(ell(0.32, 0.02, 0.05, 0.04), pale, rim=0.015)
        p.part([(0.33, 0.05), (0.36, 0.05), (0.355, 0.1), (0.335, 0.1)], tooth, rim=0.008)
        p.part(ell(0.18, -0.1, 0.03, 0.025), fur, lambda d, p: p.dot(0.18, -0.1, 0.014, dark, d), rim=0.012)
        p.dot(0.37, -0.0, 0.015, dark)
        p.eye(0.27, -0.05, 0.013, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.24), (0, -0.38)], [0.045, 0.035]), C('4a3626'), rim=0.02)
        stubs(p, [(-0.15, -0.14), (0.15, -0.14), (-0.14, 0.1), (0.14, 0.1)], [], dark, (0.05, 0.045))
        merged(p, [lambda e: ell(0, -0.02, 0.17 - e, 0.24 - e, 0, 80), lambda e: ell(0, 0.24, 0.1 - e, 0.1 - e)], fur,
               lambda d, p: [p.line([(-0.1, y), (0.1, y + 0.02)], grizzle, 4, d) for y in (-0.16, -0.08, 0.0, 0.08)])
        p.part(ell(0, 0.33, 0.05, 0.04), pale, rim=0.015)
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.26, 0.025, 0.02), fur, lambda d, p, s=s: p.dot(s * 0.08, 0.26, 0.012, dark, d), rim=0.012)
            p.eye(s * 0.05, 0.29, 0.012, C('0a0a0a'))
        p.dot(0, 0.37, 0.014, dark)
make('Fish_Pit_BarometerCrab', barometer_groundhog, 0.45)

def raingauge_water_strider(p, side):
    # a water strider: a slim dark body, short front legs, and long fine middle and hind legs set far apart, each foot
    # dimpling the still water in a little ring; a pale line down the back
    body, back, leg, dimple = C('3a3630'), C('8a8070'), C('4a4438'), C('b8d4e0')
    if side:
        for x in (-0.5, 0.06, 0.42): p.line(ell(x, 0.16, 0.06, 0.015, 0, 16), dimple, 3)
        p.line([(-0.04, 0.02), (-0.24, -0.08), (-0.5, 0.15)], leg, 3)
        p.line([(0.02, 0.02), (0.06, -0.1), (0.06, 0.15)], leg, 3)
        p.line([(0.12, 0.02), (0.3, -0.04), (0.42, 0.15)], leg, 3)
        p.part(tube([(-0.2, 0.0), (0.0, -0.01), (0.18, -0.01)], [0.03, 0.04, 0.03]), body, lambda d, p: p.line([(-0.16, -0.02), (0.12, -0.03)], back, 3, d), rim=0.012)
        p.part(ell(0.22, -0.02, 0.035, 0.028), body, rim=0.012)
        p.line([(0.24, -0.04), (0.34, -0.1)], leg, 2)
        p.eye(0.23, -0.03, 0.01, C('8a6a40'))
    else:
        for x, y in ((-0.46, -0.5), (0.46, -0.5), (-0.5, 0.06), (0.5, 0.06), (-0.16, 0.36), (0.16, 0.36)): p.line(ell(x, y, 0.045, 0.045, 0, 16), dimple, 3)
        for s in (-1, 1):
            p.line([(s * 0.02, -0.06), (s * 0.2, -0.18), (s * 0.46, -0.5)], leg, 3)
            p.line([(s * 0.02, 0.02), (s * 0.24, 0.02), (s * 0.5, 0.06)], leg, 3)
            p.line([(s * 0.02, 0.16), (s * 0.1, 0.26), (s * 0.16, 0.36)], leg, 3)
        p.part(tube([(0, -0.28), (0, 0.0), (0, 0.18)], [0.03, 0.04, 0.03]), body, lambda d, p: p.line([(0, -0.24), (0, 0.14)], back, 3, d), rim=0.012)
        p.part(ell(0, 0.22, 0.03, 0.035), body, rim=0.012)
        for s in (-1, 1): p.line([(s * 0.01, 0.25), (s * 0.08, 0.34)], leg, 2)
make('Fish_Pit_RainGaugeSnail', raingauge_water_strider, 0.4)

def windsock_betta(p, side):
    # a betta: a small bright orange fighting fish, its long flowing tail and fins streaming out behind longer than the
    # fish, with fine paler rays and darker edges like a windsock's bands
    orange, fin, ray, edge = C('e86a1a'), C('f08a30', 235), C('f8c080'), C('c8401a')
    if side:
        p.part([(-0.1, -0.03), (-0.1, 0.05)] + ell(-0.12, 0.02, 0.52, 0.34, 0, 30, 2.5, 3.8)[::-1], fin,
               lambda d, p: [p.line([(-0.12, 0.02), (-0.12 + 0.48 * math.cos(a), 0.02 + 0.3 * math.sin(a))], ray, 2, d) for a in (2.65, 2.9, 3.15, 3.4, 3.65)] + [p.line(ell(-0.12, 0.02, 0.5, 0.32, 0, 20, 2.55, 3.75), edge, 5, d)], rim=0.012)
        p.part([(-0.06, -0.07), (0.06, -0.08), (-0.14, -0.2), (-0.34, -0.22), (-0.2, -0.1)], fin, lambda d, p: [p.line([(x, -0.08), (x - 0.16, -0.2)], ray, 2, d) for x in (0.0, -0.08)], rim=0.012)
        p.part([(-0.08, 0.07), (0.08, 0.07), (-0.08, 0.22), (-0.34, 0.3), (-0.2, 0.12)], fin, lambda d, p: [p.line([(x, 0.08), (x - 0.18, 0.24)], ray, 2, d) for x in (0.02, -0.08)], rim=0.012)
        p.part(ell(0.04, 0.0, 0.18, 0.085), orange, rim=0.015)
        p.part([(0.08, 0.04), (0.02, 0.16), (0.06, 0.17), (0.12, 0.06)], fin, rim=0.01)
        p.eye(0.16, -0.02, 0.018, C('1a1a1a'))
    else:
        for s in (-1, 1):
            p.part([(s * 0.04, -0.08), (s * 0.24, -0.4), (s * 0.12, -0.62), (s * 0.02, -0.2)], fin,
                   lambda d, p, s=s: p.line([(s * 0.04, -0.1), (s * 0.18, -0.5)], ray, 2, d), rim=0.012)
            p.part([(s * 0.05, 0.04), (s * 0.16, -0.06), (s * 0.12, 0.08)], fin, rim=0.01)
        p.part([(-0.04, -0.14), (0.04, -0.14), (0.06, -0.7), (-0.06, -0.7)], fin, lambda d, p: p.line([(0, -0.16), (0, -0.66)], ray, 2, d), rim=0.012)
        p.part(ell(0, 0.0, 0.06, 0.18), orange, rim=0.015)
        for s in (-1, 1): p.eye(s * 0.04, 0.12, 0.014, C('1a1a1a'))
make('Fish_Pit_WindsockJelly', windsock_betta, 0.4)

def isobar_orb_weaver(p, side):
    # an orb-weaver: a round pale grey abdomen with fine white curving lines on it like a weather chart, a small dark
    # cephalothorax, short bent legs; seen from above, its web laid flat under it in curving rings, drawn tight round a low
    grey, line_, head, leg, silk = C('9a9ca0'), C('f4f4f0'), C('4a4a50'), C('5a5a60'), C('dcdcd8')
    if side:
        p.line([(-0.3, -0.08), (-0.4, -0.08), (-0.56, -0.4)], C('dcdcd8'), 2)
        for x, s in ((0.06, 1), (0.12, 1), (0.04, -1), (0.1, -1)):
            p.line([(x, 0.02), (x + s * 0.12, -0.1), (x + s * 0.22, 0.14)], leg, 5)
        p.part(ell(-0.14, -0.06, 0.18, 0.16), grey,
               lambda d, p: [p.line(ell(-0.12, -0.04, r, r * 0.8, 0.3, 24, -2.4, 1.0), line_, 3, d) for r in (0.05, 0.09, 0.13)], rim=0.015)
        p.part(ell(0.1, 0.0, 0.09, 0.07), head, rim=0.015)
        p.line([(0.18, 0.02), (0.22, 0.08)], head, 4)
        p.eye(0.16, -0.03, 0.01, C('1a1a1a'))
    else:
        for r in (0.18, 0.3, 0.42, 0.54): p.line(ell(0.06, 0.02, r, r * 0.86, 0.2, 40), silk, 2)
        for a in range(8): p.line([(0.06, 0.02), (0.06 + 0.56 * math.cos(a * 0.785), 0.02 + 0.48 * math.sin(a * 0.785))], silk, 2)
        for s in (-1, 1):
            for y, a in ((0.14, 0.5), (0.06, 0.15), (-0.02, -0.15), (-0.1, -0.5)):
                p.line([(s * 0.05, y), (s * 0.18, y + a * 0.2), (s * 0.26, y + a * 0.5)], leg, 5)
        p.part(ell(0, -0.12, 0.15, 0.18), grey,
               lambda d, p: [p.line(ell(0.02, -0.1, r, r * 1.1, 0, 24), line_, 3, d) for r in (0.04, 0.08, 0.12)], rim=0.015)
        p.part(ell(0, 0.12, 0.08, 0.09), head, rim=0.015)
        for s in (-1, 1): p.eye(s * 0.03, 0.18, 0.01, C('1a1a1a'))
make('Fish_Pit_IsobarEel', isobar_orb_weaver, 0.45)

def cloud_alpaca(p, side):
    # an alpaca: all white and fleecy, a body so round with wool it is a cumulus cloud of puffs, a long woolly neck, a
    # small head with a topknot and two banana ears, a dark nose; short dark stubs; its breath a little white mist
    wool, shade, face, dark, mist = C('f8f8f6'), C('dcdcd8'), C('ecebe6'), C('3a3430'), C('f0f4f8', 230)
    if side:
        stubs(p, [(-0.18, 0.26), (0.12, 0.26)], [(-0.12, 0.25), (0.18, 0.25)], dark, (0.035, 0.07))
        merged(p, [lambda e, x=x, y=y, r=r: ell(x, y, r - e, r - e) for x, y, r in
                   ((-0.22, 0.06, 0.13), (-0.08, -0.02, 0.15), (0.08, 0.0, 0.14), (0.18, 0.08, 0.1), (-0.1, 0.14, 0.12), (0.06, 0.14, 0.12))] +
                  [lambda e: tube([(0.2, -0.02), (0.28, -0.22), (0.3, -0.36)], [0.07 - e, 0.06 - e, 0.055 - e])], wool,
               lambda d, p: [p.line(ell(x, y, 0.06, 0.05, 0, 14, 0.2, 2.6), shade, 4, d) for x, y in ((-0.2, 0.08), (-0.04, 0.02), (0.1, 0.06), (-0.08, 0.16))])
        p.part(ell(0.36, -0.38, 0.08, 0.05, 0.2), face, rim=0.015)
        p.part(ell(0.28, -0.46, 0.05, 0.05), wool, rim=0.015)
        p.part(ell(0.28, -0.5, 0.018, 0.045, 0.2), wool, rim=0.012)
        p.dot(0.43, -0.37, 0.014, dark)
        p.eye(0.34, -0.41, 0.013, C('1a1a1a'))
        p.part(ell(0.52, -0.36, 0.06, 0.03), mist, rim=0.01)
    else:
        stubs(p, [(-0.14, -0.16), (0.14, -0.16), (-0.14, 0.12), (0.14, 0.12)], [], dark, (0.045, 0.045))
        merged(p, [lambda e, x=x, y=y, r=r: ell(x, y, r - e, r - e) for x, y, r in
                   ((0, -0.2, 0.14), (-0.08, -0.04, 0.14), (0.08, -0.04, 0.14), (0, 0.1, 0.14))] +
                  [lambda e: tube([(0, 0.16), (0, 0.36)], [0.07 - e, 0.06 - e])], wool,
               lambda d, p: [p.line(ell(x, y, 0.06, 0.05, 0, 14, 0.2, 2.6), shade, 4, d) for x, y in ((-0.08, -0.16), (0.06, -0.06), (-0.04, 0.06))])
        p.part(ell(0, 0.4, 0.07, 0.09), wool, rim=0.015)
        for s in (-1, 1):
            p.part(ell(s * 0.07, 0.4, 0.02, 0.05, s * 0.4), wool, rim=0.012)
        p.part(ell(0, 0.48, 0.05, 0.05), face, lambda d, p: p.dot(0, 0.51, 0.014, dark, d), rim=0.015)
        for s in (-1, 1): p.eye(s * 0.045, 0.44, 0.012, C('1a1a1a'))
make('Fish_Pit_CloudCuttle', cloud_alpaca, 0.55)

def squall_harpy_eagle(p, side):
    # a harpy eagle: slate-grey back and wings like a squall cloud, a white breast crossed by a black band, a pale grey
    # face, a double crest of dark feathers raised, a hooked black beak, and thick yellow legs as stubs with black talons
    slate, white, band, face, crest, gold = C('4a5058'), C('ecece8'), C('1a1a1e'), C('a8acb0'), C('2a2c30'), C('e0b030')
    if side:
        p.part([(-0.18, -0.06), (-0.5, -0.06), (-0.54, 0.06), (-0.5, 0.14), (-0.18, 0.08)], slate, lambda d, p: [p.line([(-0.24, y), (-0.5, y)], C('7a8088'), 5, d) for y in (-0.02, 0.06)], rim=0.02)
        stubs(p, [(0.02, 0.26)], [(0.1, 0.25)], gold, (0.04, 0.08))
        for x in (0.0, 0.08, 0.14): p.line([(x - 0.02, 0.32), (x + 0.03, 0.36)], band, 5)
        merged(p, [lambda e: ell(0.0, 0.02, 0.26 - e, 0.18 - e, -0.2, 80), lambda e: ell(0.26, -0.16, 0.1 - e, 0.1 - e)], white,
               lambda d, p: p.line([(0.04, -0.1), (0.18, -0.04)], band, 10, d))
        p.part(ell(-0.06, -0.02, 0.24, 0.12, -0.15, 60), slate, lambda d, p: [p.line([(x, -0.06), (x - 0.1, 0.08)], C('6a7078'), 4, d) for x in (-0.16, -0.06, 0.04)], rim=0.015)
        p.part(ell(0.26, -0.16, 0.08, 0.08), face, rim=0.015)
        for a in (-0.3, 0.1): p.part([(0.2, -0.22), (0.12 + a * 0.1, -0.34), (0.18, -0.2)], crest, rim=0.01)
        p.part([(0.32, -0.18), (0.4, -0.15), (0.38, -0.08), (0.33, -0.12)], band, rim=0.01)
        p.eye(0.29, -0.18, 0.014, C('1a1a1a'))
    else:
        stubs(p, [(-0.08, -0.06), (0.08, -0.06)], [], gold, (0.04, 0.04))
        p.part([(-0.08, -0.26), (0, -0.56), (0.08, -0.26)], slate, rim=0.02)
        for s in (-1, 1):
            p.part([(s * 0.06, 0.2), (s * 0.26, 0.06), (s * 0.24, -0.26), (s * 0.08, -0.34)], slate,
                   lambda d, p, s=s: [p.line([(s * 0.12, y), (s * 0.22, y - 0.06)], C('6a7078'), 4, d) for y in (0.02, -0.1, -0.22)], rim=0.015)
        merged(p, [lambda e: ell(0, -0.04, 0.14 - e, 0.26 - e, 0, 80)], slate)
        p.part(ell(0, 0.24, 0.09, 0.09), face, rim=0.015)
        for s in (-1, 1): p.part([(s * 0.03, 0.2), (s * 0.1, 0.12), (s * 0.06, 0.22)], crest, rim=0.01)
        p.part([(-0.025, 0.32), (0, 0.38), (0.025, 0.32)], band, rim=0.01)
        for s in (-1, 1): p.eye(s * 0.04, 0.27, 0.013, C('1a1a1a'))
make('Fish_Pit_SquallShark', squall_harpy_eagle, 0.6)

def rainbow_megatherium(p, side):
    # a megatherium: a giant ground sloth as big as an elephant, heavy at the front with a thick neck and a small blunt
    # head, a heavy tail, a long shaggy pale coat hanging in a fringe, banded very faintly across its back in red,
    # orange, yellow, green, blue and violet; great curved claws on its front stubs
    coat, shag, dark, claw = C('ece4d4'), C('d0c6b2'), C('6a6058'), C('4a4038')
    bands = [C('e8a0a0'), C('ecbc90'), C('ece09a'), C('b0d8a0'), C('a0c0e0'), C('c0a8dc')]
    if side:
        p.part(tube([(-0.3, 0.06), (-0.48, 0.2), (-0.56, 0.3)], [0.1, 0.08, 0.05]), coat, rim=0.02)
        stubs(p, [(-0.22, 0.3)], [(-0.14, 0.29)], dark, (0.07, 0.08))
        stubs(p, [(0.14, 0.3)], [(0.22, 0.29)], dark, (0.06, 0.08))
        for x in (0.14, 0.22): p.line([(x, 0.36), (x + 0.06, 0.42), (x + 0.1, 0.38)], claw, 7)
        merged(p, [lambda e: tube([(-0.3, 0.08), (-0.06, 0.02), (0.16, -0.04)], [0.17 - e, 0.2 - e, 0.2 - e]),
                   lambda e: tube([(0.16, -0.06), (0.32, -0.16), (0.42, -0.16)], [0.12 - e, 0.09 - e, 0.07 - e]),
                   lambda e: [(-0.36 + e, 0.18), (0.3 - e, 0.12), (0.26, 0.26 - e), (0.16, 0.22 - e), (0.06, 0.28 - e), (-0.04, 0.22 - e), (-0.14, 0.28 - e), (-0.24, 0.22 - e), (-0.34, 0.26 - e)]], coat,
               lambda d, p: [p.line([(-0.26 + i * 0.075, -0.1 - 0.02 * i), (-0.26 + i * 0.075 + 0.02, 0.06)], bands[i], 9, d) for i in range(6)] +
                            [p.line([(x, 0.12), (x - 0.02, 0.24)], shag, 5, d) for x in (-0.24, -0.12, 0.0, 0.12, 0.22)])
        p.dot(0.49, -0.16, 0.016, dark)
        p.eye(0.4, -0.2, 0.013, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.3), (0.04, -0.5), (0, -0.64)], [0.1, 0.08, 0.05]), coat, rim=0.02)
        stubs(p, [(-0.2, -0.18), (0.2, -0.18), (-0.25, 0.16), (0.25, 0.16)], [], dark, (0.08, 0.08))
        for s in (-1, 1): p.line([(s * 0.31, 0.2), (s * 0.35, 0.28), (s * 0.31, 0.32)], claw, 7)
        merged(p, [lambda e: tube([(0, -0.3), (0, -0.02), (0, 0.22)], [0.17 - e, 0.21 - e, 0.24 - e]),
                   lambda e: tube([(0, 0.26), (0, 0.42)], [0.12 - e, 0.08 - e])], coat,
               lambda d, p: [p.line([(-0.18, -0.26 + i * 0.08), (0.18, -0.26 + i * 0.08)], bands[i], 9, d) for i in range(6)] +
                            [p.line([(s * 0.18, y), (s * 0.26, y + 0.03)], shag, 5, d) for s in (-1, 1) for y in (-0.2, -0.06, 0.08)])
        for s in (-1, 1): p.eye(s * 0.04, 0.42, 0.012, C('1a1a1a'))
        p.dot(0, 0.48, 0.015, dark)
make('Fish_Pit_RainbowWhale', rainbow_megatherium, 0.6)

# ------------------------------------------------------------------ redesign 37 (9 Dec): the drowned town hall
def stamp_peccary(p, side):
    # a peccary: a small bristly wild pig, grizzled grey-black, a pale band round the neck like a collar, short straight
    # tusks, and a round flat disc of a snout stained red at the rim like a rubber stamp; black hoofed stubs
    grey, bristle, collar, snout, red, dark = C('4a4a48'), C('7a7a74'), C('d8d4c4'), C('8a7a70'), C('c82828'), C('1e1e1c')
    if side:
        stubs(p, [(-0.2, 0.2), (0.1, 0.2)], [(-0.14, 0.19), (0.16, 0.19)], dark, (0.035, 0.07))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.26 - e, 0.16 - e, 0, 80), lambda e: [(0.14, -0.12 + e), (0.36 - e, 0.0), (0.36 - e, 0.08), (0.14, 0.14 - e)]], grey,
               lambda d, p: [p.line([(x, -0.14), (x + 0.02, -0.06)], bristle, 4, d) for x in (-0.24, -0.16, -0.08, 0.0, 0.08)] + [p.line([(0.12, -0.12), (0.14, 0.14)], collar, 9, d)])
        p.part(ell(0.38, 0.04, 0.025, 0.05), snout, lambda d, p: p.line(ell(0.38, 0.04, 0.022, 0.046, 0, 16), red, 4, d), rim=0.012)
        p.part([(0.3, 0.06), (0.34, 0.1), (0.29, 0.09)], C('f0ece0'), rim=0.008)
        p.part(ell(0.18, -0.14, 0.03, 0.04, -0.3), grey, rim=0.012)
        p.eye(0.26, -0.04, 0.012, C('0a0a0a'))
    else:
        stubs(p, [(-0.13, -0.14), (0.13, -0.14), (-0.13, 0.1), (0.13, 0.1)], [], dark, (0.045, 0.045))
        p.part(tube([(0, -0.26), (0, -0.32)], [0.02, 0.015]), grey, rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.15 - e, 0.26 - e, 0, 80), lambda e: [(-0.1 + e, 0.18), (0.1 - e, 0.18), (0.05 - e, 0.38), (-0.05 + e, 0.38)]], grey,
               lambda d, p: [p.line([(0, -0.22), (0, 0.12)], bristle, 6, d), p.line([(-0.13, 0.17), (0.13, 0.17)], collar, 9, d)])
        p.part(ell(0, 0.4, 0.05, 0.03), snout, lambda d, p: p.line(ell(0, 0.4, 0.046, 0.026, 0, 16), red, 4, d), rim=0.012)
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.2, 0.03, 0.04, s * 0.4), grey, rim=0.012)
            p.eye(s * 0.045, 0.28, 0.011, C('0a0a0a'))
make('Fish_Pit_StampCrab', stamp_peccary, 0.5)

def ballot_wild_dog(p, side):
    # an African wild dog: lean, blotched all over in black, tan, yellow and white, great round ears, a dark muzzle, a
    # bushy tail with a white tip; dark stubs
    tan, black, yellow, white, dark = C('b8884a'), C('2a2420'), C('d8b850'), C('ece4d0'), C('3a302a')
    blots = [(-0.2, -0.02, black), (-0.08, 0.06, yellow), (0.02, -0.04, black), (0.12, 0.04, white), (-0.14, 0.08, white), (0.08, -0.06, yellow)]
    if side:
        p.part(tube([(-0.26, -0.02), (-0.4, 0.06), (-0.46, 0.16)], [0.035, 0.035, 0.03]), tan, lambda d, p: p.dot(-0.46, 0.16, 0.035, white, d), rim=0.02)
        stubs(p, [(-0.18, 0.18), (0.12, 0.18)], [(-0.12, 0.17), (0.18, 0.17)], dark, (0.03, 0.08))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.24 - e, 0.11 - e, 0, 80), lambda e: ell(0.26, -0.08, 0.08 - e, 0.07 - e), lambda e: tube([(0.3, -0.06), (0.4, -0.04)], [0.04 - e, 0.03 - e])], tan,
               lambda d, p: [p.dot(x, y, 0.04, c, d) for x, y, c in blots] + [p.line([(0.32, -0.04), (0.42, -0.03)], black, 8, d)])
        p.part(ell(0.2, -0.2, 0.07, 0.08, -0.2), black, lambda d, p: p.dot(0.2, -0.19, 0.045, tan, d), rim=0.015)
        p.eye(0.29, -0.1, 0.012, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.24), (0.04, -0.4), (0.02, -0.5)], [0.035, 0.035, 0.03]), tan, lambda d, p: p.dot(0.02, -0.5, 0.035, white, d), rim=0.02)
        stubs(p, [(-0.1, -0.14), (0.1, -0.14), (-0.1, 0.12), (0.1, 0.12)], [], dark, (0.035, 0.035))
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.24 - e, 0, 80), lambda e: ell(0, 0.26, 0.07 - e, 0.08 - e), lambda e: tube([(0, 0.3), (0, 0.4)], [0.035 - e, 0.025 - e])], tan,
               lambda d, p: [p.dot(y * 0.6, x, 0.04, c, d) for x, y, c in blots] + [p.line([(0, 0.32), (0, 0.41)], black, 8, d)])
        for s in (-1, 1):
            p.part(ell(s * 0.11, 0.24, 0.07, 0.07), black, lambda d, p, s=s: p.dot(s * 0.11, 0.24, 0.045, tan, d), rim=0.015)
            p.eye(s * 0.035, 0.3, 0.011, C('0a0a0a'))
make('Fish_Pit_BallotSnail', ballot_wild_dog, 0.5)

def bunting_bee_eater(p, side):
    # a carmine bee-eater: slim, carmine-red, a turquoise-blue crown and rump, a black mask, a long thin curved black
    # bill, and two long streamers in the tail; little dark stubs
    red, blue, black = C('d03a50'), C('40b0c8'), C('1a1a1a')
    if side:
        p.line([(-0.2, 0.04), (-0.56, 0.14)], red, 5); p.line([(-0.2, 0.06), (-0.54, 0.18)], red, 5)
        p.part([(-0.08, 0.0), (-0.34, 0.06), (-0.36, 0.12), (-0.08, 0.08)], red, rim=0.012)
        stubs(p, [(0.02, 0.1)], [], black, (0.02, 0.025))
        merged(p, [lambda e: ell(0.02, 0.02, 0.14 - e, 0.08 - e, -0.15, 60), lambda e: ell(0.16, -0.04, 0.06 - e, 0.055 - e)], red,
               lambda d, p: [p.line([(-0.12, 0.02), (-0.06, 0.04)], blue, 8, d), p.line([(0.12, -0.09), (0.2, -0.08)], blue, 6, d), p.line([(0.12, -0.04), (0.22, -0.04)], black, 4, d)])
        p.part(ell(0.0, 0.0, 0.11, 0.05, -0.2), C('b02a40'), rim=0.012)
        p.line([(0.21, -0.04), (0.3, -0.02), (0.38, 0.03)], black, 4)
        p.eye(0.18, -0.05, 0.01, C('c83030'))
    else:
        for s in (-1, 1): p.line([(s * 0.01, -0.16), (s * 0.03, -0.56)], red, 5)
        for s in (-1, 1): p.part([(s * 0.02, 0.1), (s * 0.12, 0.02), (s * 0.1, -0.2), (s * 0.03, -0.12)], C('b02a40'), rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.06 - e, 0.16 - e, 0, 60), lambda e: ell(0, 0.16, 0.05 - e, 0.055 - e)], red,
               lambda d, p: [p.line([(0, -0.16), (0, -0.1)], blue, 8, d), p.dot(0, 0.17, 0.03, blue, d)])
        p.line([(0, 0.21), (0.0, 0.36)], black, 4)
        for s in (-1, 1): p.eye(s * 0.035, 0.18, 0.009, C('c83030'))
make('Fish_Pit_BuntingJelly', bunting_bee_eater, 0.45)

def ribbon_coati(p, side):
    # a coati: long-bodied, reddish-brown, a long pointed mobile nose, a white mask round the eyes, small round ears, and a
    # very long tail held up, ringed red-brown and cream from end to end like a ceremonial ribbon; dark stubs
    fur, cream, mask, dark = C('a0583a'), C('ecdcc0'), C('f4f0e8'), C('3a2418')
    rings = lambda pts: (lambda d, p: [p.line([(x - 0.03, y), (x + 0.03, y)], cream, 7, d) for x, y in pts])
    if side:
        tail = [(-0.26, -0.02), (-0.36, -0.2), (-0.4, -0.4), (-0.38, -0.56)]
        p.part(tube(tail, [0.04, 0.035, 0.03, 0.02]), fur, lambda d, p: [p.line([(-0.33 - 0.05 * k, -0.12 - 0.11 * k), (-0.39 - 0.05 * k + 0.02 * k, -0.12 - 0.11 * k)], cream, 8, d) for k in range(4)], rim=0.02)
        stubs(p, [(-0.16, 0.16), (0.1, 0.16)], [(-0.1, 0.15), (0.16, 0.15)], dark, (0.03, 0.06))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.24 - e, 0.1 - e, 0, 80), lambda e: tube([(0.2, -0.04), (0.32, -0.02), (0.44, 0.02)], [0.07 - e, 0.045 - e, 0.015 - e])], fur,
               lambda d, p: p.line([(-0.24, 0.08), (0.18, 0.08)], C('c8906a'), 6, d))
        p.part(ell(0.3, -0.05, 0.035, 0.025), mask, rim=0.008)
        p.part(ell(0.22, -0.1, 0.025, 0.025), fur, rim=0.012)
        p.dot(0.45, 0.02, 0.012, dark)
        p.eye(0.3, -0.05, 0.011, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.22), (0.06, -0.4), (0.02, -0.58), (-0.04, -0.7)], [0.04, 0.035, 0.03, 0.02]), fur,
               lambda d, p: [p.line([(-0.03 + 0.01 * k, -0.3 - 0.11 * k), (0.07 - 0.01 * k, -0.3 - 0.11 * k)], cream, 8, d) for k in range(4)], rim=0.02)
        stubs(p, [(-0.1, -0.12), (0.1, -0.12), (-0.1, 0.1), (0.1, 0.1)], [], dark, (0.035, 0.035))
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.22 - e, 0, 80), lambda e: tube([(0, 0.18), (0, 0.3), (0, 0.44)], [0.07 - e, 0.045 - e, 0.015 - e])], fur)
        for s in (-1, 1):
            p.part(ell(s * 0.035, 0.28, 0.025, 0.02), mask, rim=0.008)
            p.part(ell(s * 0.06, 0.2, 0.025, 0.025), fur, rim=0.012)
            p.eye(s * 0.035, 0.28, 0.01, C('0a0a0a'))
        p.dot(0, 0.45, 0.012, dark)
make('Fish_Pit_RibbonEel', ribbon_coati, 0.5)

def minute_secretary_bird(p, side):
    # a secretary bird: tall and pale grey, black flight feathers and black feathered trousers, a bare orange face, a
    # hooked beak, and a crest of long black quills sticking out behind its head like pens behind an ear; long grey stubs
    grey, black, orange, leg = C('b8bcc0'), C('222226'), C('e8802a'), C('d8c8a0')
    if side:
        p.part([(-0.16, 0.0), (-0.56, 0.06), (-0.56, 0.1), (-0.16, 0.08)], grey, lambda d, p: p.line([(-0.5, 0.08), (-0.56, 0.08)], black, 6, d), rim=0.012)
        stubs(p, [(-0.02, 0.34)], [(0.06, 0.33)], leg, (0.025, 0.12))
        merged(p, [lambda e: ell(-0.02, 0.06, 0.2 - e, 0.12 - e, -0.2, 70), lambda e: tube([(0.12, 0.0), (0.2, -0.2), (0.22, -0.3)], [0.05 - e, 0.04 - e, 0.035 - e])], grey)
        p.part(ell(-0.08, 0.06, 0.16, 0.08, -0.1, 50), black, rim=0.012)
        p.part([(-0.08, 0.14), (0.08, 0.14), (0.06, 0.26), (-0.04, 0.26)], black, rim=0.012)
        for a in range(5): p.line([(0.18, -0.34), (0.06 - 0.02 * a, -0.42 + 0.04 * a)], black, 5)
        p.part(ell(0.22, -0.34, 0.06, 0.05), grey, rim=0.015)
        p.part(ell(0.25, -0.34, 0.035, 0.025), orange, rim=0.008)
        p.part([(0.27, -0.37), (0.34, -0.34), (0.32, -0.3), (0.28, -0.32)], C('5a5a60'), rim=0.01)
        p.eye(0.25, -0.35, 0.01, C('3a2a10'))
    else:
        stubs(p, [(-0.06, 0.0), (0.06, 0.0)], [], leg, (0.03, 0.03))
        p.part([(-0.05, -0.2), (0, -0.6), (0.05, -0.2)], grey, rim=0.015)
        for s in (-1, 1): p.part([(s * 0.04, 0.14), (s * 0.15, 0.0), (s * 0.12, -0.24), (s * 0.04, -0.2)], black, rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.2 - e, 0, 60), lambda e: tube([(0, 0.14), (0, 0.28)], [0.045 - e, 0.035 - e])], grey)
        for s in (-1, 1):
            for a in range(3): p.line([(s * 0.02, 0.3), (s * (0.08 + 0.04 * a), 0.2 - 0.03 * a)], black, 5)
        p.part(ell(0, 0.32, 0.05, 0.05), grey, lambda d, p: [p.dot(s * 0.03, 0.33, 0.02, orange, d) for s in (-1, 1)], rim=0.015)
        p.part([(-0.02, 0.36), (0, 0.42), (0.02, 0.36)], C('5a5a60'), rim=0.01)
make('Fish_Pit_MinuteCuttle', minute_secretary_bird, 0.5)

def mayor_mandrill(p, side):
    # a mandrill: a big heavy monkey, olive-brown, darkening to plum-purple over the shoulders like a robe, a long bright
    # face scarlet down the nose and ridged blue either side, a golden beard, a stumpy tail; dark stubby hands and feet
    olive, plum, red, blue, gold, dark = C('6a6040'), C('5a3a5a'), C('d02828'), C('4a7ad0'), C('d8b040'), C('2a2420')
    if side:
        p.part(tube([(-0.28, -0.02), (-0.34, -0.06)], [0.03, 0.02]), olive, rim=0.02)
        stubs(p, [(-0.2, 0.22), (0.12, 0.22)], [(-0.14, 0.21), (0.18, 0.21)], dark, (0.045, 0.07))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.27 - e, 0.17 - e, -0.15, 80)], olive)
        p.part(ell(0.1, -0.04, 0.16, 0.15, 0.3, 60), plum, rim=0.015)
        p.part(ell(0.28, -0.08, 0.1, 0.1), olive, rim=0.015)
        p.part(ell(0.26, 0.02, 0.08, 0.05), gold, rim=0.012)
        p.part(ell(0.4, -0.06, 0.1, 0.05, 0.15, 40), blue, lambda d, p: [p.line([(0.32, -0.08), (0.49, -0.04)], red, 10, d)] + [p.line([(x, -0.06), (x - 0.01, 0.0)], C('3a5aa8'), 3, d) for x in (0.36, 0.4, 0.44)], rim=0.012)
        p.dot(0.49, -0.04, 0.022, red)
        p.part(ell(0.24, -0.16, 0.025, 0.025), olive, rim=0.012)
        p.eye(0.31, -0.12, 0.013, C('c89020'))
    else:
        p.part(tube([(0, -0.28), (0, -0.34)], [0.03, 0.02]), olive, rim=0.02)
        stubs(p, [(-0.16, -0.16), (0.16, -0.16), (-0.16, 0.14), (0.16, 0.14)], [], dark, (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.02, 0.17 - e, 0.28 - e, 0, 80), lambda e: ell(0, 0.28, 0.1 - e, 0.1 - e)], olive,
               lambda d, p: p.line([(-0.12, 0.12), (0.12, 0.12)], plum, 20, d))
        for s in (-1, 1): p.part(ell(s * 0.09, 0.28, 0.04, 0.05), gold, rim=0.012)
        p.part([(-0.045, 0.3), (0.045, 0.3), (0.035, 0.48), (-0.035, 0.48)], blue, lambda d, p: p.line([(0, 0.31), (0, 0.47)], red, 9, d), rim=0.012)
        for s in (-1, 1): p.eye(s * 0.04, 0.3, 0.012, C('c89020'))
make('Fish_Pit_MayorShark', mayor_mandrill, 0.55)

def chain_of_office_deinotherium(p, side):
    # a deinotherium: an elephant of the old world, dark grey, big flapping ears, a short trunk, two tusks curving down and
    # back from the lower jaw like hooks, and round its shoulders a band of pale gold patches link by link like a chain
    # of office; heavy stubs
    grey, shade, tusk, gold, dark = C('5a5a5e'), C('4a4a4e'), C('ece4cc'), C('e0bc50'), C('3a3a3e')
    if side:
        p.part(tube([(-0.36, -0.02), (-0.44, 0.1)], [0.025, 0.015]), grey, rim=0.02)
        stubs(p, [(-0.24, 0.3), (0.12, 0.3)], [(-0.16, 0.29), (0.2, 0.29)], dark, (0.07, 0.1))
        merged(p, [lambda e: ell(-0.06, 0.02, 0.32 - e, 0.24 - e, 0, 80), lambda e: ell(0.3, -0.06, 0.13 - e, 0.13 - e),
                   lambda e: tube([(0.38, -0.02), (0.46, 0.08), (0.46, 0.16)], [0.05 - e, 0.035 - e, 0.025 - e])], grey,
               lambda d, p: [p.dot(0.1 + 0.1 * math.cos(a), 0.02 + 0.18 * math.sin(a), 0.032, gold, d) for a in (-1.2, -0.7, -0.2, 0.3, 0.8, 1.3)])
        p.part(ell(0.24, -0.1, 0.07, 0.09, 0.1), shade, rim=0.015)
        p.part(tube([(0.36, 0.04), (0.38, 0.18), (0.3, 0.3)], [0.03, 0.025, 0.015]), tusk, rim=0.012)
        p.eye(0.34, -0.1, 0.014, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.34), (0.02, -0.44)], [0.025, 0.015]), grey, rim=0.02)
        stubs(p, [(-0.22, -0.2), (0.22, -0.2), (-0.22, 0.16), (0.22, 0.16)], [], dark, (0.08, 0.08))
        for s in (-1, 1): p.part(ell(s * 0.2, 0.26, 0.1, 0.12, s * 0.3), shade, rim=0.015)
        merged(p, [lambda e: ell(0, -0.02, 0.24 - e, 0.34 - e, 0, 80), lambda e: ell(0, 0.32, 0.13 - e, 0.12 - e),
                   lambda e: tube([(0, 0.4), (0, 0.52)], [0.045 - e, 0.03 - e])], grey,
               lambda d, p: [p.dot(0.2 * math.cos(a), 0.18 + 0.08 * math.sin(a), 0.028, gold, d) for a in (-2.6, -2.0, -1.4, -0.8, -0.2, 0.4, 3.14 - 0.4)])
        for s in (-1, 1):
            p.part(tube([(s * 0.06, 0.4), (s * 0.08, 0.48), (s * 0.06, 0.54)], [0.02, 0.017, 0.012]), tusk, rim=0.012)
            p.eye(s * 0.07, 0.34, 0.012, C('1a1a1a'))
make('Fish_Pit_ChainOfOfficeWhale', chain_of_office_deinotherium, 0.6)

# ------------------------------------------------------------------ redesign 38 (9 Dec): the drowned motor garage
def spanner_kea(p, side):
    # a kea: a big olive-green mountain parrot, every feather edged in black (scaled lines), a long grey hooked beak, a
    # flash of fiery orange under the wings, a short tail; grey stubs
    olive, edge, orange, beak, leg = C('6a7a3a'), C('3a4420'), C('e8702a'), C('6a6a6a'), C('7a7a70')
    if side:
        p.part([(-0.12, 0.02), (-0.36, 0.1), (-0.36, 0.16), (-0.12, 0.1)], olive, lambda d, p: p.line([(-0.3, 0.12), (-0.36, 0.13)], edge, 5, d), rim=0.012)
        stubs(p, [(0.0, 0.16)], [(0.06, 0.15)], leg, (0.025, 0.04))
        merged(p, [lambda e: ell(-0.0, 0.04, 0.16 - e, 0.11 - e, -0.25, 60), lambda e: ell(0.14, -0.08, 0.08 - e, 0.075 - e)], olive)
        p.part(ell(-0.04, 0.04, 0.14, 0.08, -0.25, 50), C('5a6a30'), lambda d, p: [p.line(ell(x, y, 0.03, 0.02, 0, 10, 0.3, 2.8), edge, 3, d) for x, y in ((-0.12, 0.06), (-0.06, 0.02), (0.0, 0.06), (0.04, 0.0), (-0.08, 0.1))] + [p.line([(-0.16, 0.1), (0.04, 0.1)], orange, 5, d)], rim=0.012)
        p.part([(0.2, -0.12), (0.3, -0.1), (0.3, -0.0), (0.26, 0.02), (0.24, -0.04)], beak, rim=0.012)
        p.eye(0.16, -0.1, 0.012, C('1a1a1a'))
    else:
        stubs(p, [(-0.05, 0.0), (0.05, 0.0)], [], leg, (0.03, 0.03))
        p.part([(-0.05, -0.12), (0, -0.4), (0.05, -0.12)], olive, rim=0.012)
        for s in (-1, 1): p.part([(s * 0.04, 0.12), (s * 0.13, 0.0), (s * 0.1, -0.2), (s * 0.03, -0.14)], C('5a6a30'),
                                 lambda d, p, s=s: [p.line([(s * 0.06, y), (s * 0.11, y - 0.02)], edge, 3, d) for y in (0.04, -0.04, -0.12)] + [p.line([(s * 0.12, 0.0), (s * 0.1, -0.16)], orange, 4, d)], rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.08 - e, 0.16 - e, 0, 60), lambda e: ell(0, 0.17, 0.07 - e, 0.07 - e)], olive)
        p.part([(-0.025, 0.22), (0, 0.33), (0.025, 0.22)], beak, rim=0.01)
        for s in (-1, 1): p.eye(s * 0.04, 0.19, 0.01, C('1a1a1a'))
make('Fish_Pit_SpannerCrab', spanner_kea, 0.45)

def sump_oilbird(p, side):
    # an oilbird: a dark rufous-brown bird freckled with white, a strong hooked bill with long whiskers, great dark eyes,
    # long wings, a long tail; a black oily drip under it
    brown, freckle, bill, oil = C('7a4a2a'), C('ece4d0'), C('d8c8a0'), C('181818', 230)
    if side:
        p.part(ell(0.0, 0.2, 0.22, 0.03), oil, rim=0.008)
        p.part([(-0.12, 0.0), (-0.46, 0.04), (-0.46, 0.12), (-0.12, 0.08)], brown, rim=0.012)
        stubs(p, [(0.02, 0.14)], [], C('5a3a20'), (0.02, 0.03))
        merged(p, [lambda e: ell(0.0, 0.04, 0.16 - e, 0.1 - e, -0.1, 60), lambda e: ell(0.16, -0.04, 0.08 - e, 0.07 - e)], brown,
               lambda d, p: [p.dot(x, y, 0.01, freckle, d) for x, y in ((-0.1, 0.0), (-0.04, 0.06), (0.04, 0.02), (0.08, -0.06), (0.14, -0.08), (-0.08, 0.08))])
        p.part(ell(-0.06, 0.02, 0.16, 0.07, -0.05, 50), C('6a3a20'), lambda d, p: [p.dot(x, 0.02, 0.012, freckle, d) for x in (-0.16, -0.08, 0.0)], rim=0.012)
        p.part([(0.22, -0.06), (0.3, -0.04), (0.28, 0.02), (0.23, 0.0)], bill, rim=0.01)
        for a in (-0.1, 0.05): p.line([(0.24, -0.04), (0.34, -0.08 + a)], C('3a2a1a'), 2)
        p.dot(0.18, -0.06, 0.025, C('0a0a0a')); p.dot(0.185, -0.065, 0.007, C('f0f0f0'))
    else:
        p.part(ell(0, 0.0, 0.05, 0.22), oil, rim=0.008)
        p.part([(-0.04, -0.12), (0, -0.46), (0.04, -0.12)], brown, rim=0.012)
        for s in (-1, 1): p.part([(s * 0.04, 0.1), (s * 0.18, 0.0), (s * 0.14, -0.3), (s * 0.04, -0.16)], C('6a3a20'),
                                 lambda d, p, s=s: [p.dot(s * 0.1, y, 0.012, freckle, d) for y in (-0.16, -0.06, 0.02)], rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.08 - e, 0.16 - e, 0, 60), lambda e: ell(0, 0.16, 0.07 - e, 0.07 - e)], brown)
        p.part([(-0.025, 0.21), (0, 0.29), (0.025, 0.21)], bill, rim=0.01)
        for s in (-1, 1): p.dot(s * 0.045, 0.18, 0.022, C('0a0a0a'))
make('Fish_Pit_SumpSnail', sump_oilbird, 0.45)

def inner_tube_moose(p, side):
    # a moose: tall at the shoulder, dark brown-black with a hump, a long drooping nose, a dewlap under the throat, broad
    # flat shovel antlers, paler grey-brown on the legs (stubs here)
    dark, coat, nose, antler, leg = C('2e2620'), C('3e3228'), C('4a3c30'), C('c8b090'), C('8a7a68')
    if side:
        p.part(tube([(-0.32, -0.02), (-0.36, 0.04)], [0.025, 0.02]), coat, rim=0.02)
        stubs(p, [(-0.24, 0.28), (0.12, 0.28)], [(-0.16, 0.27), (0.2, 0.27)], leg, (0.04, 0.12))
        merged(p, [lambda e: ell(-0.06, 0.02, 0.3 - e, 0.15 - e, 0, 80), lambda e: ell(0.1, -0.1, 0.14 - e, 0.12 - e),
                   lambda e: tube([(0.2, -0.12), (0.34, -0.2), (0.48, -0.1)], [0.07 - e, 0.07 - e, 0.06 - e])], coat)
        p.part([(0.3, -0.12), (0.34, 0.04), (0.38, -0.12)], dark, rim=0.012)
        p.part(ell(0.48, -0.08, 0.06, 0.06), nose, rim=0.015)
        p.part([(0.3, -0.22), (0.12, -0.3), (0.08, -0.4), (0.13, -0.38), (0.15, -0.46), (0.19, -0.4), (0.23, -0.48), (0.27, -0.41), (0.31, -0.48), (0.34, -0.38), (0.36, -0.26)], antler, rim=0.015)
        p.part(ell(0.28, -0.24, 0.025, 0.04, -0.4), coat, rim=0.012)
        p.dot(0.53, -0.06, 0.013, C('0a0a0a'))
        p.eye(0.38, -0.18, 0.013, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.32), (0, -0.38)], [0.025, 0.02]), coat, rim=0.02)
        stubs(p, [(-0.15, -0.2), (0.15, -0.2), (-0.15, 0.14), (0.15, 0.14)], [], leg, (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.04, 0.17 - e, 0.32 - e, 0, 80), lambda e: tube([(0, 0.24), (0, 0.42), (0, 0.54)], [0.08 - e, 0.07 - e, 0.06 - e])], coat,
               lambda d, p: p.line([(0, -0.3), (0, 0.2)], dark, 10, d))
        for s in (-1, 1):
            p.part([(s * 0.04, 0.36), (s * 0.2, 0.24), (s * 0.26, 0.2), (s * 0.27, 0.27), (s * 0.34, 0.26), (s * 0.32, 0.33), (s * 0.4, 0.35), (s * 0.34, 0.4), (s * 0.38, 0.46), (s * 0.28, 0.45), (s * 0.08, 0.42)], antler, rim=0.015)
            p.eye(s * 0.05, 0.42, 0.012, C('0a0a0a'))
        p.part(ell(0, 0.56, 0.065, 0.05), nose, rim=0.015)
make('Fish_Pit_InnerTubeJelly', inner_tube_moose, 0.6)

def dipstick_echidna(p, side):
    # an echidna: a round low body covered in yellow-and-black-tipped spines over brown fur, a long thin bare beak of a
    # snout, small eyes; short clawed stubs
    fur, spine, tip, snout, dark = C('5a4030'), C('e8d090'), C('2a2420'), C('3a302a'), C('2a201a')
    if side:
        stubs(p, [(-0.12, 0.16), (0.1, 0.16)], [(-0.06, 0.15), (0.16, 0.15)], dark, (0.035, 0.04))
        merged(p, [lambda e: ell(0.0, 0.02, 0.22 - e, 0.15 - e, 0, 80), lambda e: ell(0.2, 0.04, 0.07 - e, 0.06 - e)], fur)
        for k in range(14):
            a = 3.4 + 2.6 * k / 13.0
            x, y = 0.0 + 0.2 * math.cos(a), 0.02 + 0.13 * math.sin(a)
            p.line([(x, y), (x + 0.08 * math.cos(a), y + 0.08 * math.sin(a))], spine, 5)
            p.dot(x + 0.08 * math.cos(a), y + 0.08 * math.sin(a), 0.01, tip)
        p.part(tube([(0.24, 0.04), (0.36, 0.06), (0.46, 0.09)], [0.03, 0.018, 0.012]), snout, rim=0.01)
        p.eye(0.23, 0.01, 0.01, C('0a0a0a'))
    else:
        stubs(p, [(-0.14, -0.1), (0.14, -0.1), (-0.14, 0.1), (0.14, 0.1)], [], dark, (0.04, 0.035))
        merged(p, [lambda e: ell(0, 0.0, 0.17 - e, 0.22 - e, 0, 80), lambda e: ell(0, 0.22, 0.06 - e, 0.06 - e)], fur)
        for k in range(18):
            a = 2 * math.pi * k / 18.0
            if math.sin(a) > 0.85: continue
            x, y = 0.12 * math.cos(a), 0.15 * math.sin(a)
            p.line([(x * 0.5, y * 0.5), (x * 1.35, y * 1.3)], spine, 5)
            p.dot(x * 1.35, y * 1.3, 0.01, tip)
        p.part(tube([(0, 0.26), (0, 0.38), (0, 0.48)], [0.03, 0.018, 0.012]), snout, rim=0.01)
        for s in (-1, 1): p.eye(s * 0.035, 0.24, 0.01, C('0a0a0a'))
make('Fish_Pit_DipstickEel', dipstick_echidna, 0.45)

def goggle_tree_frog(p, side):
    # a red-eyed tree frog: small and bright leaf-green, blue-and-yellow barred flanks, orange toe pads, and great
    # bulging red eyes ringed in gold like brass goggles; folded legs as stubs with round orange pads
    green, blue, yellow, orange, red, gold = C('4ac040'), C('3a6ad0'), C('e8d040'), C('f08a2a'), C('d82020'), C('d8b040')
    if side:
        stubs(p, [(-0.1, 0.14), (0.1, 0.14)], [], green, (0.05, 0.04))
        for x in (-0.14, 0.16): p.dot(x, 0.18, 0.025, orange)
        merged(p, [lambda e: ell(-0.02, 0.04, 0.2 - e, 0.11 - e, 0.1, 70), lambda e: ell(0.16, -0.0, 0.09 - e, 0.08 - e)], green,
               lambda d, p: [p.line([(x, 0.06), (x - 0.02, 0.12)], blue, 6, d) for x in (-0.14, -0.08, -0.02)] + [p.line([(x, 0.06), (x - 0.02, 0.12)], yellow, 3, d) for x in (-0.11, -0.05)])
        p.part(ell(0.17, -0.08, 0.06, 0.06), gold, lambda d, p: [p.dot(0.17, -0.08, 0.045, red, d), p.line([(0.17, -0.11), (0.17, -0.05)], C('0a0a0a'), 5, d)], rim=0.012)
        p.line([(0.22, 0.03), (0.26, 0.02)], C('2a8030'), 3)
    else:
        for s in (-1, 1):
            stubs(p, [(s * 0.12, -0.12), (s * 0.12, 0.1)], [], green, (0.04, 0.04))
            for y in (-0.16, 0.14): p.dot(s * 0.16, y, 0.025, orange)
        merged(p, [lambda e: ell(0, -0.02, 0.11 - e, 0.17 - e, 0, 70), lambda e: ell(0, 0.14, 0.1 - e, 0.08 - e)], green,
               lambda d, p: [p.line([(s * 0.1, -0.12), (s * 0.1, 0.04)], blue, 5, d) for s in (-1, 1)])
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.17, 0.05, 0.05), gold, lambda d, p, s=s: [p.dot(s * 0.08, 0.17, 0.037, red, d), p.line([(s * 0.08, 0.15), (s * 0.08, 0.19)], C('0a0a0a'), 5, d)], rim=0.012)
make('Fish_Pit_GoggleCuttle', goggle_tree_frog, 0.45)

def tow_truck_leopard(p, side):
    # a leopard: low, heavy-shouldered, golden-yellow spotted with black rosettes, paler beneath, a long tail with a
    # white tip, a broad head, small round ears; dark stubs
    gold, pale, ros, dark = C('d8a440'), C('f0dcb0'), C('2a2018'), C('4a3420')
    rosettes = lambda pts: (lambda d, p: [q for x, y in pts for q in (p.dot(x, y, 0.024, ros, d), p.dot(x + 0.003, y, 0.013, C('b07a28'), d))])
    if side:
        p.part(tube([(-0.3, 0.02), (-0.52, 0.12), (-0.7, 0.06)], [0.045, 0.04, 0.035]), gold,
               lambda d, p: [p.dot(x, y, 0.012, ros, d) for x, y in ((-0.38, 0.06), (-0.46, 0.1), (-0.56, 0.11))] + [p.dot(-0.7, 0.06, 0.025, pale, d)], rim=0.02)
        stubs(p, [(-0.2, 0.18), (0.12, 0.18)], [(-0.14, 0.17), (0.18, 0.17)], dark, (0.04, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.3 - e, 0.12 - e, 0, 80), lambda e: ell(0.3, -0.02, 0.1 - e, 0.09 - e)], gold,
               lambda d, p: [p.line([(-0.26, 0.12), (0.2, 0.1)], pale, 8, d)] + rosettes([(-0.24, -0.02), (-0.14, 0.02), (-0.04, -0.04), (0.06, 0.0), (0.14, -0.06), (-0.2, 0.06), (0.0, 0.06), (0.16, 0.04)])(d, p) +
                            [p.dot(x, y, 0.01, ros, d) for x, y in ((0.3, -0.06), (0.26, 0.0), (0.34, -0.02))])
        p.part(ell(0.26, -0.11, 0.03, 0.03), gold, lambda d, p: p.dot(0.26, -0.11, 0.015, ros, d), rim=0.012)
        p.dot(0.4, 0.0, 0.016, C('6a3a2a'))
        p.eye(0.33, -0.05, 0.013, C('a8c040'))
    else:
        p.part(tube([(0, -0.3), (0.08, -0.54), (0.02, -0.76)], [0.045, 0.04, 0.035]), gold, lambda d, p: p.dot(0.02, -0.76, 0.025, pale, d), rim=0.02)
        stubs(p, [(-0.12, -0.18), (0.12, -0.18), (-0.12, 0.12), (0.12, 0.12)], [], dark, (0.045, 0.045))
        merged(p, [lambda e: ell(0, -0.02, 0.13 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.32, 0.1 - e, 0.1 - e)], gold,
               rosettes([(-0.06, -0.22), (0.05, -0.16), (-0.05, -0.06), (0.06, 0.02), (-0.04, 0.12), (0.05, 0.2), (0.0, -0.3), (0.0, 0.06)]))
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.38, 0.03, 0.03), gold, lambda d, p, s=s: p.dot(s * 0.08, 0.38, 0.015, ros, d), rim=0.012)
            p.eye(s * 0.04, 0.35, 0.012, C('a8c040'))
        p.dot(0, 0.42, 0.014, C('6a3a2a'))
make('Fish_Pit_TowTruckShark', tow_truck_leopard, 0.6)

def charabanc_paraceratherium(p, side):
    # a paraceratherium: a hornless rhinoceros, the biggest land beast, very tall at the shoulder with a long neck and a
    # long heavy head, a long body; its hide cream along the top and bottle green below like a motor coach's livery,
    # with a pale line between like the coach's beading; heavy stubs
    cream, green, bead, dark = C('ece0c0'), C('2e5a3a'), C('d8c070'), C('23402a')
    if side:
        p.part(tube([(-0.4, 0.0), (-0.48, 0.12)], [0.02, 0.012]), green, rim=0.02)
        stubs(p, [(-0.3, 0.3), (0.1, 0.3)], [(-0.22, 0.29), (0.18, 0.29)], dark, (0.06, 0.12))
        merged(p, [lambda e: ell(-0.1, 0.02, 0.32 - e, 0.17 - e, -0.05, 80), lambda e: ell(0.12, -0.06, 0.13 - e, 0.14 - e),
                   lambda e: tube([(0.16, -0.08), (0.28, -0.16), (0.34, -0.2)], [0.12 - e, 0.1 - e, 0.09 - e]),
                   lambda e: tube([(0.32, -0.2), (0.46, -0.16), (0.56, -0.08)], [0.085 - e, 0.075 - e, 0.055 - e])], green,
               lambda d, p: [p.line([(-0.4, -0.06), (0.22, -0.08)], cream, 22, d), p.line([(0.2, -0.14), (0.32, -0.24)], cream, 16, d), p.line([(0.34, -0.25), (0.54, -0.14)], cream, 10, d),
                             p.line([(-0.4, 0.02), (0.22, 0.0)], bead, 3, d), p.line([(0.22, -0.06), (0.32, -0.14)], bead, 3, d)])
        p.part(ell(0.34, -0.3, 0.025, 0.045, -0.3), green, rim=0.012)
        p.dot(0.57, -0.08, 0.015, C('0a0a0a'))
        p.eye(0.43, -0.2, 0.013, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.38), (0, -0.48)], [0.02, 0.012]), green, rim=0.02)
        stubs(p, [(-0.2, -0.24), (0.2, -0.24), (-0.2, 0.14), (0.2, 0.14)], [], dark, (0.07, 0.07))
        merged(p, [lambda e: ell(0, -0.06, 0.2 - e, 0.36 - e, 0, 80), lambda e: tube([(0, 0.24), (0, 0.38), (0, 0.52)], [0.11 - e, 0.08 - e, 0.06 - e])], green,
               lambda d, p: [p.line([(0, -0.38), (0, 0.52)], cream, 18, d)] + [p.line([(s * 0.06, -0.36), (s * 0.06, 0.26)], bead, 3, d) for s in (-1, 1)])
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.36, 0.025, 0.04), green, rim=0.012)
            p.eye(s * 0.06, 0.44, 0.012, C('0a0a0a'))
make('Fish_Pit_CharabancWhale', charabanc_paraceratherium, 0.6)

# ------------------------------------------------------------------ redesign 39 (9 Dec): the drowned boatyard
def caulking_termite(p, side):
    # a soldier termite: a pale soft cream body in segments, a great hard tar-brown head with mandibles like a caulking
    # iron, short feelers; little stub legs
    body, seg, head, jaw = C('ece0c8'), C('c8b89a'), C('6a3a1a'), C('2a1a10')
    if side:
        stubs(p, [(-0.12, 0.1), (0.0, 0.1), (0.1, 0.1)], [], C('c8b090'), (0.02, 0.04))
        p.part(tube([(-0.36, 0.02), (-0.14, 0.0), (0.06, -0.01)], [0.07, 0.08, 0.06]), body,
               lambda d, p: [p.line([(x, -0.07), (x, 0.08)], seg, 3, d) for x in (-0.3, -0.22, -0.14, -0.06)], rim=0.015)
        p.part(ell(0.18, -0.02, 0.12, 0.07), head, rim=0.015)
        p.line([(0.28, 0.0), (0.4, -0.02), (0.44, 0.04)], jaw, 6)
        p.line([(0.22, -0.08), (0.3, -0.18)], C('8a6a4a'), 3)
    else:
        stubs(p, [(s * 0.08, y) for y in (-0.06, 0.02, 0.1) for s in (-1, 1)], [], C('c8b090'), (0.03, 0.02))
        p.part(tube([(0, -0.38), (0, -0.14), (0, 0.06)], [0.07, 0.08, 0.06]), body,
               lambda d, p: [p.line([(-0.07, y), (0.07, y)], seg, 3, d) for y in (-0.32, -0.24, -0.16, -0.08)], rim=0.015)
        p.part(ell(0, 0.2, 0.07, 0.12), head, rim=0.015)
        for s in (-1, 1):
            p.line([(s * 0.03, 0.3), (s * 0.05, 0.42), (s * 0.0, 0.48)], jaw, 6)
            p.line([(s * 0.05, 0.26), (s * 0.14, 0.34)], C('8a6a4a'), 3)
make('Fish_Pit_CaulkingCrab', caulking_termite, 0.35)

def tar_stingless_bee(p, side):
    # a stingless bee: small, glossy tar-black and hairless, smoky wings, pale resin on its hind legs (a lump of pitch)
    black, gloss, wing, resin = C('1e1c1a'), C('5a5650'), C('b8b4ac', 230), C('b07a28')
    if side:
        p.part(ell(-0.16, -0.14, 0.16, 0.06, 0.45, 30), wing, rim=0.01)
        stubs(p, [(-0.04, 0.08), (0.06, 0.08)], [], black, (0.02, 0.04))
        p.dot(-0.1, 0.1, 0.035, resin)
        p.part(ell(-0.16, 0.02, 0.12, 0.08), black, lambda d, p: p.line([(-0.22, -0.02), (-0.1, -0.04)], gloss, 4, d), rim=0.015)
        p.part(ell(0.02, -0.01, 0.07, 0.06), black, rim=0.015)
        p.part(ell(0.13, 0.0, 0.05, 0.05), black, rim=0.015)
        p.line([(0.16, -0.04), (0.24, -0.14)], black, 3)
        p.eye(0.14, -0.01, 0.01, C('4a4440'))
    else:
        for s in (-1, 1):
            p.part(ell(s * 0.13, -0.08, 0.15, 0.06, s * -0.5, 30), wing, rim=0.01)
            p.dot(s * 0.08, -0.08, 0.035, resin)
        p.part(ell(0, -0.12, 0.08, 0.12), black, lambda d, p: p.line([(-0.03, -0.18), (-0.03, -0.06)], gloss, 4, d), rim=0.015)
        p.part(ell(0, 0.04, 0.06, 0.06), black, rim=0.015)
        p.part(ell(0, 0.14, 0.05, 0.045), black, rim=0.015)
        for s in (-1, 1): p.line([(s * 0.02, 0.17), (s * 0.08, 0.26)], black, 3)
make('Fish_Pit_TarSnail', tar_stingless_bee, 0.4)

def canvas_sailfish(p, side):
    # a sailfish: slim, steel-blue above and silver below, a long spear of a bill, and a great dorsal fin raised like a
    # canvas sail, blue spotted dark; a deep forked tail
    blue, silver, sail, spot, dark = C('2a4a8a'), C('d8dce4'), C('3a6ac0', 240), C('1a2a5a'), C('1a2a4a')
    if side:
        p.part([(-0.3, -0.04), (-0.5, -0.2), (-0.46, 0.0), (-0.5, 0.2), (-0.3, 0.04)], blue, rim=0.012)
        p.part([(-0.22, -0.06)] + [(x, -0.06 - 0.34 * math.sin(math.pi * (x + 0.22) / 0.48) ** 0.7) for x in (-0.2, -0.14, -0.06, 0.02, 0.1, 0.16)] + [(0.24, -0.06)], sail,
               lambda d, p: [p.line([(x, -0.06), (x - 0.03, -0.3)], C('8ab0e8'), 2, d) for x in (-0.14, -0.06, 0.02, 0.1)] + [p.dot(x, y, 0.014, spot, d) for x, y in ((-0.1, -0.18), (0.0, -0.22), (0.08, -0.16), (-0.04, -0.12))], rim=0.012)
        merged(p, [lambda e: tube([(-0.32, 0.0), (-0.06, -0.01), (0.2, 0.0), (0.3, 0.01)], [0.03 - e, 0.07 - e, 0.06 - e, 0.04 - e])], silver,
               lambda d, p: p.line([(-0.3, -0.02), (0.28, -0.03)], blue, 12, d))
        p.line([(0.3, 0.0), (0.56, -0.01)], dark, 4)
        p.eye(0.25, -0.01, 0.013, C('0a0a0a'))
    else:
        p.part([(-0.04, -0.3), (-0.18, -0.5), (0, -0.44), (0.18, -0.5), (0.04, -0.3)], blue, rim=0.012)
        for s in (-1, 1): p.part([(s * 0.04, 0.06), (s * 0.12, -0.04), (s * 0.04, -0.0)], blue, rim=0.01)
        merged(p, [lambda e: tube([(0, -0.32), (0, -0.06), (0, 0.2), (0, 0.3)], [0.03 - e, 0.07 - e, 0.06 - e, 0.04 - e])], blue,
               lambda d, p: p.line([(0, -0.26), (0, 0.18)], sail, 7, d))
        p.line([(0, 0.3), (0, 0.56)], dark, 4)
        for s in (-1, 1): p.eye(s * 0.04, 0.24, 0.012, C('0a0a0a'))
make('Fish_Pit_SailJelly', canvas_sailfish, 0.55)

def keel_bittern(p, side):
    # a bittern frozen: a stocky heron streaked oak-brown and buff like the grain of a plank, standing dead straight with
    # its dagger bill pointed at the sky, yellow eyes; green-yellow stubs
    buff, streak, dark, bill, leg = C('c8a070'), C('7a5430'), C('3a2a1a'), C('c8b040'), C('a8b050')
    grain = lambda xs, y0, y1: (lambda d, p: [p.line([(x, y0), (x + 0.01, y1)], streak, 4, d) for x in xs])
    if side:
        stubs(p, [(0.0, 0.3)], [(0.06, 0.29)], leg, (0.025, 0.08))
        merged(p, [lambda e: ell(0.02, 0.06, 0.11 - e, 0.24 - e, 0, 70), lambda e: ell(0.04, -0.22, 0.06 - e, 0.08 - e)], buff,
               grain((-0.06, -0.02, 0.02, 0.06, 0.1), -0.24, 0.24))
        p.part([(-0.06, 0.1), (-0.12, 0.34), (-0.04, 0.3)], C('a07a48'), rim=0.012)
        p.part([(0.02, -0.28), (0.04, -0.52), (0.08, -0.28)], bill, rim=0.01)
        p.line([(0.0, -0.24), (0.1, -0.24)], dark, 3)
        p.eye(0.07, -0.25, 0.012, C('e8d020'))
    else:
        stubs(p, [(-0.05, 0.0), (0.05, 0.0)], [], leg, (0.03, 0.03))
        p.part([(-0.05, -0.16), (0, -0.32), (0.05, -0.16)], C('a07a48'), rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.12 - e, 0.16 - e, 0, 70), lambda e: ell(0, 0.14, 0.06 - e, 0.06 - e)], buff,
               grain((-0.08, -0.04, 0.0, 0.04, 0.08), -0.14, 0.1))
        p.part([(-0.02, 0.18), (0, 0.4), (0.02, 0.18)], bill, rim=0.01)
        for s in (-1, 1): p.eye(s * 0.035, 0.15, 0.011, C('e8d020'))
make('Fish_Pit_KeelEel', keel_bittern, 0.5)

def plumb_line_bagworm(p, side):
    # a bagworm: a heavy lead-grey case of silk, grit and shavings, pointed at the bottom like a plumb bob, hanging dead
    # straight down on a single silk line; the little dark head and front legs peeping out at the top
    case, grit, shaving, head, silk = C('6a6e74'), C('9a9ca0'), C('c8a878'), C('3a2a1a'), C('e8e8e4')
    for s_ in (0,):
        p.line([(0.0, -0.62), (0.0, -0.24)] if side else [(0.0, 0.6), (0.0, 0.26)], silk, 2)
    y = 1 if not side else -1
    p.part([(0.0, -0.22 * y), (0.09, -0.16 * y), (0.11, 0.0), (0.08, 0.16 * y), (0.0, 0.3 * y), (-0.08, 0.16 * y), (-0.11, 0.0), (-0.09, -0.16 * y)], case,
           lambda d, p: [p.dot(x, yy * y, 0.012, grit, d) for x, yy in ((-0.05, -0.08), (0.04, -0.02), (-0.02, 0.06), (0.05, 0.12), (-0.04, 0.18), (0.02, -0.14))] +
                        [p.line([(x, yy * y), (x + 0.05, (yy + 0.03) * y)], shaving, 4, d) for x, yy in ((-0.07, 0.0), (0.0, 0.14), (-0.02, -0.1))], rim=0.015)
    p.part(ell(0.0, -0.24 * y, 0.04, 0.03), head, rim=0.01)
    for s in (-1, 1): p.line([(s * 0.02, -0.24 * y), (s * 0.06, -0.28 * y)], head, 3)
make('Fish_Pit_PlumbLineCuttle', plumb_line_bagworm, 0.4)

def adze_wolverine(p, side):
    # a wolverine: thickset, low and shaggy, dark brown, a broad pale buff band down each side from shoulder to tail, a
    # pale brow, a bushy tail, and long curved pale claws like an adze's blade on its stubs
    brown, band, brow, claw, dark = C('3a2a1e'), C('b08a5a'), C('8a7058'), C('e8dcc0'), C('20160e')
    if side:
        p.part(tube([(-0.28, 0.0), (-0.42, 0.04)], [0.06, 0.05]), brown, rim=0.02)
        stubs(p, [(-0.18, 0.2), (0.12, 0.2)], [(-0.12, 0.19), (0.18, 0.19)], dark, (0.045, 0.05))
        for x in (0.12, 0.18): p.line([(x, 0.24), (x + 0.06, 0.28), (x + 0.1, 0.24)], claw, 5)
        merged(p, [lambda e: ell(-0.04, 0.04, 0.27 - e, 0.15 - e, 0, 80), lambda e: ell(0.26, 0.0, 0.1 - e, 0.09 - e)], brown,
               lambda d, p: [p.line(path(lambda u: (-0.3 + 0.5 * u, 0.06 - 0.1 * math.sin(u * math.pi)), 16), band, 12, d), p.line([(0.22, -0.06), (0.3, -0.08)], brow, 8, d)])
        p.part(ell(0.22, -0.1, 0.025, 0.025), brown, rim=0.012)
        p.dot(0.36, 0.02, 0.016, dark)
        p.eye(0.29, -0.03, 0.012, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.28), (0, -0.42)], [0.06, 0.05]), brown, rim=0.02)
        stubs(p, [(-0.15, -0.16), (0.15, -0.16), (-0.15, 0.12), (0.15, 0.12)], [], dark, (0.05, 0.05))
        for s in (-1, 1): p.line([(s * 0.18, 0.16), (s * 0.2, 0.22), (s * 0.17, 0.25)], claw, 5)
        merged(p, [lambda e: ell(0, -0.02, 0.17 - e, 0.27 - e, 0, 80), lambda e: ell(0, 0.28, 0.1 - e, 0.1 - e)], brown,
               lambda d, p: [p.line([(s * 0.12, -0.24), (s * 0.13, 0.16)], band, 10, d) for s in (-1, 1)] + [p.line([(-0.06, 0.3), (0.06, 0.3)], brow, 8, d)])
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.32, 0.025, 0.025), brown, rim=0.012)
            p.eye(s * 0.04, 0.34, 0.011, C('0a0a0a'))
        p.dot(0, 0.38, 0.015, dark)
make('Fish_Pit_AdzeShark', adze_wolverine, 0.55)

def figurehead_thylacoleo(p, side):
    # a thylacoleo, the marsupial lion: a short heavy head with a blunt muzzle, powerful forequarters, a long heavy tail,
    # navy-dark all over flecked with gilt like a ship's carved figurehead lion, gilded thumb-claws; heavy stubs
    navy, gilt, dark, claw = C('1e2a4a'), C('d8b040'), C('141c34'), C('e0c060')
    flecks = lambda pts: (lambda d, p: [p.dot(x, y, 0.014, gilt, d) for x, y in pts])
    if side:
        p.part(tube([(-0.3, 0.02), (-0.5, 0.1), (-0.62, 0.22)], [0.07, 0.05, 0.035]), navy, flecks([(-0.42, 0.06), (-0.54, 0.14)]), rim=0.02)
        stubs(p, [(-0.2, 0.24), (0.12, 0.24)], [(-0.14, 0.23), (0.18, 0.23)], dark, (0.06, 0.07))
        for x in (0.14, 0.2): p.line([(x, 0.3), (x + 0.05, 0.34)], claw, 6)
        merged(p, [lambda e: ell(-0.06, 0.04, 0.28 - e, 0.17 - e, 0, 80), lambda e: ell(0.14, -0.02, 0.16 - e, 0.17 - e), lambda e: ell(0.32, -0.08, 0.12 - e, 0.1 - e)], navy,
               flecks([(-0.24, 0.0), (-0.14, 0.08), (-0.04, -0.06), (0.06, 0.04), (0.12, -0.1), (0.2, 0.06), (-0.2, 0.12), (0.3, -0.12), (0.36, -0.04)]))
        p.part(ell(0.42, -0.04, 0.05, 0.05), navy, rim=0.012)
        p.part(ell(0.26, -0.18, 0.03, 0.03), navy, lambda d, p: p.dot(0.26, -0.18, 0.015, gilt, d), rim=0.012)
        p.dot(0.46, -0.05, 0.016, gilt)
        p.eye(0.36, -0.11, 0.014, gilt)
    else:
        p.part(tube([(0, -0.3), (0.04, -0.52), (0, -0.66)], [0.07, 0.05, 0.035]), navy, flecks([(0.02, -0.44), (0.02, -0.58)]), rim=0.02)
        stubs(p, [(-0.17, -0.18), (0.17, -0.18), (-0.2, 0.12), (0.2, 0.12)], [], dark, (0.06, 0.06))
        for s in (-1, 1): p.line([(s * 0.24, 0.16), (s * 0.27, 0.22)], claw, 6)
        merged(p, [lambda e: ell(0, -0.04, 0.18 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.14, 0.2 - e, 0.14 - e), lambda e: ell(0, 0.32, 0.12 - e, 0.11 - e)], navy,
               flecks([(-0.08, -0.24), (0.06, -0.16), (-0.04, -0.04), (0.1, 0.06), (-0.12, 0.12), (0.04, 0.2), (-0.04, 0.34), (0.06, 0.32)]))
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.36, 0.03, 0.03), navy, lambda d, p, s=s: p.dot(s * 0.1, 0.36, 0.015, gilt, d), rim=0.012)
            p.eye(s * 0.05, 0.38, 0.013, gilt)
        p.dot(0, 0.44, 0.016, gilt)
make('Fish_Pit_FigureheadWhale', figurehead_thylacoleo, 0.6)

# ------------------------------------------------------------------ redesign 40 (9 Dec): the drowned watermill
def millstone_harvest_mouse(p, side):
    # a harvest mouse: tiny, russet-gold above and white below, a blunt nose, small round furry ears, black bead eyes, and
    # a long bare tail curled round at the end as if round a stalk; pink stubs
    russet, white, ear, tail = C('c8843a'), C('f4ece0'), C('d89a5a'), C('d8a088')
    if side:
        p.line(path(lambda u: (-0.16 - 0.3 * u, 0.06 + 0.04 * math.sin(u * 3)), 16) + ell(-0.5, 0.0, 0.05, 0.05, 0, 14, 0.5, 5.5), tail, 4)
        stubs(p, [(-0.08, 0.12), (0.08, 0.12)], [], C('e8b0a0'), (0.02, 0.025))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.14 - e, 0.09 - e, 0, 60), lambda e: ell(0.12, 0.0, 0.07 - e, 0.06 - e)], russet,
               lambda d, p: p.line([(-0.14, 0.1), (0.14, 0.06)], white, 7, d))
        p.part(ell(0.08, -0.07, 0.03, 0.03), ear, rim=0.01)
        p.dot(0.19, 0.01, 0.01, C('5a3a2a'))
        p.eye(0.14, -0.02, 0.012, C('0a0a0a'))
    else:
        p.line(path(lambda u: (0.06 * math.sin(u * 3), -0.14 - 0.3 * u), 16) + ell(0.04, -0.48, 0.05, 0.05, 0, 14, 0.5, 5.5), tail, 4)
        stubs(p, [(-0.07, -0.06), (0.07, -0.06), (-0.06, 0.06), (0.06, 0.06)], [], C('e8b0a0'), (0.02, 0.02))
        merged(p, [lambda e: ell(0, -0.02, 0.08 - e, 0.13 - e, 0, 60), lambda e: ell(0, 0.13, 0.06 - e, 0.06 - e)], russet)
        for s in (-1, 1):
            p.part(ell(s * 0.05, 0.12, 0.025, 0.025), ear, rim=0.01)
            p.eye(s * 0.03, 0.16, 0.01, C('0a0a0a'))
make('Fish_Pit_MillstoneCrab', millstone_harvest_mouse, 0.36)

def sack_aardvark(p, side):
    # an aardvark: heavy and humped, thin bristly hide the colour of hessian, a long tubular pig-like snout, long upright
    # donkey ears, a thick tapering tail; spade-clawed stubs; an old paper tag stuck to its back
    hide, bristle, ear, snout, dark, tag = C('b8956a'), C('8a6a48'), C('c8a080'), C('d8b090'), C('5a4030'), C('ece4cc')
    if side:
        p.part(tube([(-0.28, 0.04), (-0.44, 0.12), (-0.54, 0.16)], [0.08, 0.05, 0.02]), hide, rim=0.02)
        stubs(p, [(-0.18, 0.22), (0.1, 0.22)], [(-0.12, 0.21), (0.16, 0.21)], dark, (0.05, 0.06))
        merged(p, [lambda e: [(-0.32 + e, 0.06), (-0.22, -0.14 + e), (-0.04, -0.18 + e), (0.12, -0.08 + e), (0.18 - e, 0.06), (0.1, 0.18 - e), (-0.28, 0.18 - e)],
                   lambda e: tube([(0.14, -0.02), (0.28, 0.02), (0.44, 0.08)], [0.08 - e, 0.05 - e, 0.03 - e])], hide,
               lambda d, p: [p.line([(x, -0.12), (x + 0.03, 0.12)], bristle, 3, d) for x in (-0.24, -0.16, -0.08, 0.0, 0.08)])
        p.part(ell(0.46, 0.08, 0.025, 0.03), snout, rim=0.01)
        p.part(ell(0.17, -0.14, 0.03, 0.09, -0.3), ear, rim=0.012)
        p.part([(-0.12, -0.16), (-0.02, -0.18), (0.0, -0.1), (-0.1, -0.08)], tag, lambda d, p: p.line([(-0.09, -0.14), (-0.03, -0.15)], C('3a3a6a'), 3, d), rim=0.008)
        p.eye(0.22, -0.03, 0.011, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.28), (0.02, -0.44), (0, -0.56)], [0.08, 0.05, 0.02]), hide, rim=0.02)
        stubs(p, [(-0.14, -0.16), (0.14, -0.16), (-0.14, 0.12), (0.14, 0.12)], [], dark, (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.02, 0.16 - e, 0.28 - e, 0, 80), lambda e: tube([(0, 0.24), (0, 0.38), (0, 0.52)], [0.08 - e, 0.05 - e, 0.03 - e])], hide,
               lambda d, p: [p.line([(-0.12, y), (0.12, y)], bristle, 3, d) for y in (-0.2, -0.1, 0.0, 0.1)])
        p.part(ell(0, 0.54, 0.03, 0.025), snout, rim=0.01)
        for s in (-1, 1):
            p.part(ell(s * 0.07, 0.24, 0.03, 0.09, s * 0.3), ear, rim=0.012)
            p.eye(s * 0.045, 0.32, 0.01, C('0a0a0a'))
        p.part([(-0.04, -0.12), (0.05, -0.12), (0.05, -0.02), (-0.04, -0.02)], tag, lambda d, p: p.line([(-0.02, -0.08), (0.03, -0.08)], C('3a3a6a'), 3, d), rim=0.008)
make('Fish_Pit_SackSnail', sack_aardvark, 0.55)

def chaff_quelea(p, side):
    # a quelea: a little sparrow-sized weaver, straw-buff streaked brown, a dark mask, a stout red bill; tiny stubs
    straw, streak, mask, red = C('d8c088'), C('8a6a3a'), C('3a2a1a'), C('d83a2a')
    if side:
        p.part([(-0.1, 0.0), (-0.3, 0.04), (-0.3, 0.1), (-0.1, 0.08)], C('a08a58'), rim=0.012)
        stubs(p, [(0.0, 0.12)], [], C('c89a7a'), (0.02, 0.025))
        merged(p, [lambda e: ell(0.0, 0.04, 0.13 - e, 0.09 - e, -0.15, 60), lambda e: ell(0.12, -0.04, 0.07 - e, 0.065 - e)], straw)
        p.part(ell(-0.04, 0.03, 0.11, 0.06, -0.15, 40), C('c0a470'), lambda d, p: [p.line([(x, 0.0), (x - 0.04, 0.06)], streak, 3, d) for x in (-0.1, -0.04, 0.02)], rim=0.012)
        p.part(ell(0.15, -0.03, 0.04, 0.035), mask, rim=0.008)
        p.part([(0.18, -0.05), (0.25, -0.03), (0.18, 0.0)], red, rim=0.01)
        p.eye(0.15, -0.04, 0.01, C('d8b040'))
    else:
        stubs(p, [(-0.04, 0.0), (0.04, 0.0)], [], C('c89a7a'), (0.025, 0.025))
        p.part([(-0.04, -0.1), (0, -0.28), (0.04, -0.1)], C('a08a58'), rim=0.012)
        for s in (-1, 1): p.part([(s * 0.03, 0.08), (s * 0.12, 0.0), (s * 0.09, -0.16), (s * 0.03, -0.1)], C('c0a470'),
                                 lambda d, p, s=s: [p.line([(s * 0.05, y), (s * 0.09, y - 0.03)], streak, 3, d) for y in (0.0, -0.07)], rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.07 - e, 0.13 - e, 0, 60), lambda e: ell(0, 0.13, 0.06 - e, 0.06 - e)], straw,
               lambda d, p: p.dot(0, 0.15, 0.04, mask, d))
        p.part([(-0.025, 0.18), (0, 0.25), (0.025, 0.18)], red, rim=0.01)
make('Fish_Pit_ChaffJelly', chaff_quelea, 0.35)

def millrace_pronghorn(p, side):
    # a pronghorn: slender and deer-like, tan above and white below, white bands across the throat, a black mask, short
    # forked black horns, a white rump; slim stubs
    tan, white, black = C('c8884a'), C('f4f0e8'), C('1e1a16')
    if side:
        p.part(ell(-0.3, 0.0, 0.06, 0.07), white, rim=0.015)
        stubs(p, [(-0.2, 0.24), (0.12, 0.24)], [(-0.14, 0.23), (0.18, 0.23)], C('a07040'), (0.025, 0.1))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.26 - e, 0.12 - e, 0, 80), lambda e: tube([(0.18, -0.02), (0.28, -0.18), (0.36, -0.24)], [0.06 - e, 0.05 - e, 0.045 - e]),
                   lambda e: tube([(0.34, -0.26), (0.48, -0.2)], [0.05 - e, 0.03 - e])], tan,
               lambda d, p: [p.line([(-0.26, 0.1), (0.2, 0.08)], white, 9, d), p.line([(0.24, -0.08), (0.3, -0.04)], white, 6, d), p.line([(0.27, -0.14), (0.33, -0.1)], white, 6, d)])
        p.line([(0.4, -0.24), (0.48, -0.2)], black, 6)
        p.line([(0.33, -0.3), (0.32, -0.42), (0.28, -0.46)], black, 5); p.line([(0.325, -0.36), (0.36, -0.38)], black, 4)
        p.part(ell(0.28, -0.32, 0.02, 0.04, -0.3), tan, rim=0.01)
        p.eye(0.38, -0.26, 0.012, C('0a0a0a'))
    else:
        p.part(ell(0, -0.26, 0.08, 0.06), white, rim=0.015)
        stubs(p, [(-0.1, -0.16), (0.1, -0.16), (-0.1, 0.12), (0.1, 0.12)], [], C('a07040'), (0.035, 0.035))
        merged(p, [lambda e: ell(0, -0.02, 0.11 - e, 0.26 - e, 0, 80), lambda e: tube([(0, 0.22), (0, 0.4)], [0.055 - e, 0.04 - e])], tan,
               lambda d, p: [p.line([(-0.04, 0.26), (0.04, 0.26)], white, 6, d), p.line([(0, 0.34), (0, 0.42)], black, 6, d)])
        for s in (-1, 1):
            p.line([(s * 0.03, 0.32), (s * 0.06, 0.24), (s * 0.08, 0.22)], black, 5)
            p.part(ell(s * 0.07, 0.3, 0.02, 0.035, s * 0.5), tan, rim=0.01)
make('Fish_Pit_MillraceEel', millrace_pronghorn, 0.55)

def hopper_flying_fox(p, side):
    # a flying fox hanging upside down wrapped in its wings: a dark leathery bundle broad at the top and narrow at the
    # bottom like a wooden hopper, a golden ruff, and a fox's face with big dark eyes peering out at the bottom; feet on
    # top gripping a beam (stubs)
    wing, ridge, ruff, face, dark = C('3a2a24'), C('5a443a'), C('d8a040'), C('8a5a30'), C('1a1410')
    stubs(p, [(-0.05, -0.32), (0.05, -0.32)], [], dark, (0.02, 0.03))
    p.line([(-0.2, -0.36), (0.2, -0.36)], C('6a5040'), 6)
    p.part([(-0.18, -0.3), (0.18, -0.3), (0.12, 0.08), (0.0, 0.16), (-0.12, 0.08)], wing,
           lambda d, p: [p.line([(x, -0.28), (x * 0.4, 0.1)], ridge, 4, d) for x in (-0.12, -0.04, 0.04, 0.12)], rim=0.015)
    p.part(ell(0.0, 0.14, 0.09, 0.05), ruff, rim=0.012)
    p.part([(-0.06, 0.16), (0.06, 0.16), (0.02, 0.3), (-0.02, 0.3)], face, rim=0.012)
    for s in (-1, 1):
        p.part(ell(s * 0.06, 0.13, 0.02, 0.035), face, rim=0.008)
        p.eye(s * 0.03, 0.2, 0.014, C('0a0a0a'))
    p.dot(0, 0.3, 0.012, dark)
make('Fish_Pit_HopperCuttle', hopper_flying_fox, 0.5)

def sluice_wels_catfish(p, side):
    # a wels catfish: long, mottled green-grey and olive like weed on a mill wall, pale belly, a broad flat head with a
    # mouth as wide as a sluice gate, tiny eyes, six long barbels, a long trailing fin under the tail half
    olive, mottle, belly, dark = C('5a6a4a'), C('3a4a32'), C('c8c8a8'), C('2a2a22')
    blots = lambda pts: (lambda d, p: [p.dot(x, y, 0.03, mottle, d) for x, y in pts])
    if side:
        p.part([(-0.06, 0.06), (-0.6, 0.02), (-0.62, 0.06), (-0.4, 0.12), (-0.06, 0.12)], olive, rim=0.012)
        merged(p, [lambda e: tube([(-0.64, 0.0), (-0.3, 0.0), (0.06, -0.01), (0.3, 0.0)], [0.02 - e, 0.08 - e, 0.1 - e, 0.09 - e])], olive,
               lambda d, p: [p.line([(-0.5, 0.06), (0.3, 0.08)], belly, 10, d)] + blots([(-0.4, -0.02), (-0.24, -0.04), (-0.1, 0.0), (0.04, -0.05), (0.16, -0.02)])(d, p))
        p.part([(0.0, -0.1), (0.08, -0.18), (0.12, -0.1)], olive, rim=0.01)
        p.line([(0.3, 0.04), (0.4, 0.03)], dark, 6)
        for a, l in ((-0.3, 0.3), (0.2, 0.22), (0.5, 0.18)): p.line([(0.36, 0.0), (0.36 + l * math.cos(a), l * math.sin(a))], C('a8b890'), 3)
        p.eye(0.28, -0.05, 0.01, C('d8c040'))
    else:
        merged(p, [lambda e: tube([(0, -0.66), (0, -0.3), (0, 0.06), (0, 0.3)], [0.02 - e, 0.08 - e, 0.12 - e, 0.12 - e])], olive,
               blots([(-0.04, -0.4), (0.03, -0.24), (-0.05, -0.08), (0.05, 0.06), (-0.03, 0.18)]))
        for s in (-1, 1):
            p.part([(s * 0.08, 0.08), (s * 0.2, -0.02), (s * 0.1, 0.0)], olive, rim=0.01)
            p.line([(s * 0.1, 0.3), (s * 0.3, 0.46)], C('a8b890'), 3)
            p.line([(s * 0.04, 0.33), (s * 0.08, 0.44)], C('a8b890'), 3)
            p.eye(s * 0.07, 0.24, 0.01, C('d8c040'))
        p.line([(-0.1, 0.32), (0.1, 0.32)], dark, 6)
make('Fish_Pit_SluiceShark', sluice_wels_catfish, 0.6)

def waterwheel_arsinoitherium(p, side):
    # an arsinoitherium: a heavy rhinoceros-like beast, dark and mottled like wet oak, with two huge hollow horns side by
    # side over its nose, sweeping up and forward like a pair of wheel paddles, and two small knobs behind; heavy stubs
    oak, mottle, horn, dark = C('4a3a2a'), C('6a5440'), C('8a7a60'), C('2a2018')
    blots = lambda pts: (lambda d, p: [p.dot(x, y, 0.04, mottle, d) for x, y in pts])
    if side:
        p.part(tube([(-0.38, 0.0), (-0.46, 0.1)], [0.03, 0.02]), oak, rim=0.02)
        stubs(p, [(-0.26, 0.28), (0.1, 0.28)], [(-0.18, 0.27), (0.18, 0.27)], dark, (0.07, 0.09))
        merged(p, [lambda e: ell(-0.06, 0.04, 0.34 - e, 0.21 - e, 0, 80), lambda e: ell(0.3, 0.0, 0.14 - e, 0.12 - e), lambda e: ell(0.42, 0.04, 0.08 - e, 0.07 - e)], oak,
               blots([(-0.26, -0.02), (-0.12, 0.08), (0.0, -0.06), (0.12, 0.06), (-0.2, 0.14), (0.22, -0.04)]))
        p.part([(0.3, -0.08), (0.34, -0.32), (0.41, -0.36), (0.42, -0.08)], C('6a5c48'), rim=0.015)
        p.part([(0.36, -0.08), (0.42, -0.36), (0.5, -0.4), (0.48, -0.08)], horn, rim=0.015)
        p.part(ell(0.3, -0.12, 0.03, 0.03), horn, rim=0.01)
        p.dot(0.49, 0.06, 0.014, C('0a0a0a'))
        p.eye(0.35, -0.04, 0.013, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.36), (0, -0.46)], [0.03, 0.02]), oak, rim=0.02)
        stubs(p, [(-0.22, -0.2), (0.22, -0.2), (-0.22, 0.14), (0.22, 0.14)], [], dark, (0.08, 0.08))
        merged(p, [lambda e: ell(0, -0.02, 0.24 - e, 0.34 - e, 0, 80), lambda e: ell(0, 0.34, 0.13 - e, 0.13 - e), lambda e: ell(0, 0.46, 0.08 - e, 0.07 - e)], oak,
               blots([(-0.1, -0.22), (0.08, -0.12), (-0.12, 0.02), (0.1, 0.1), (0.0, 0.22)]))
        for s in (-1, 1):
            p.part([(s * 0.03, 0.4), (s * 0.1, 0.42), (s * 0.12, 0.62), (s * 0.06, 0.64)], horn, rim=0.015)
            p.eye(s * 0.09, 0.38, 0.012, C('0a0a0a'))
make('Fish_Pit_WaterwheelWhale', waterwheel_arsinoitherium, 0.6)

# ------------------------------------------------------------------ redesign 41 (9 Dec): the drowned pottery
def clay_potter_wasp(p, side):
    # a potter wasp: slim, black banded clay-yellow, a waist as thin as a thread, smoky wings; beside it one of its tiny
    # round clay pots with a flared neck
    black, yellow, wing, clay = C('1e1c1a'), C('d8b040'), C('a8a4a0', 220), C('b8703a')
    if side:
        p.part(ell(-0.36, 0.1, 0.07, 0.06), clay, lambda d, p: p.line([(-0.4, 0.04), (-0.32, 0.04)], C('8a5028'), 5, d), rim=0.012)
        p.part([(-0.39, 0.05), (-0.4, 0.02), (-0.32, 0.02), (-0.33, 0.05)], clay, rim=0.01)
        p.part(ell(-0.02, -0.12, 0.16, 0.04, 0.35, 30), wing, rim=0.01)
        stubs(p, [(0.02, 0.08), (0.1, 0.08)], [], black, (0.015, 0.04))
        p.part(ell(-0.16, 0.04, 0.1, 0.06, 0.2), black, lambda d, p: [p.line([(x, -0.02), (x - 0.01, 0.1)], yellow, 5, d) for x in (-0.2, -0.13)], rim=0.012)
        p.line([(-0.07, 0.02), (0.0, 0.0)], black, 3)
        p.part(ell(0.06, -0.01, 0.06, 0.045), black, lambda d, p: p.line([(0.03, -0.04), (0.09, -0.04)], yellow, 4, d), rim=0.012)
        p.part(ell(0.15, 0.0, 0.04, 0.04), black, rim=0.012)
        p.line([(0.17, -0.03), (0.24, -0.1)], black, 3)
        p.eye(0.16, -0.01, 0.01, C('5a4a20'))
    else:
        p.part(ell(0.0, -0.44, 0.07, 0.07), clay, lambda d, p: p.dot(0, -0.44, 0.025, C('5a3018'), d), rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.1, 0.0, 0.14, 0.04, s * -0.5, 30), wing, rim=0.01)
        p.part(ell(0, -0.2, 0.06, 0.1), black, lambda d, p: [p.line([(-0.06, y), (0.06, y)], yellow, 5, d) for y in (-0.24, -0.16)], rim=0.012)
        p.line([(0, -0.1), (0, -0.04)], black, 3)
        p.part(ell(0, 0.02, 0.045, 0.06), black, lambda d, p: p.line([(-0.04, 0.0), (0.04, 0.0)], yellow, 4, d), rim=0.012)
        p.part(ell(0, 0.11, 0.04, 0.035), black, rim=0.012)
        for s in (-1, 1): p.line([(s * 0.02, 0.14), (s * 0.08, 0.24)], black, 3)
make('Fish_Pit_ClayCrab', clay_potter_wasp, 0.4)

def glaze_silverfish(p, side):
    # a silverfish: a little carrot-shaped wingless insect covered in tiny shining scales, here blue-green like a glaze,
    # long feelers in front and three long bristles behind; a trail of shed shining scales
    glaze, shine, dark = C('3aa0a0'), C('a8e8e0'), C('1a4a4a')
    if side:
        for k in range(6): p.dot(-0.36 - 0.06 * k, 0.06 + 0.01 * (k % 2), 0.012, shine)
        stubs(p, [(-0.04, 0.05), (0.06, 0.05)], [], dark, (0.015, 0.025))
        p.part(tube([(-0.26, 0.02), (-0.06, 0.0), (0.12, -0.01)], [0.01, 0.04, 0.05]), glaze,
               lambda d, p: [p.line([(x, -0.03), (x, 0.04)], shine, 2, d) for x in (-0.18, -0.12, -0.06, 0.0, 0.06)], rim=0.012)
        for a in (-0.1, 0.0, 0.1): p.line([(-0.26, 0.02), (-0.44, 0.02 + a)], dark, 2)
        p.line([(0.14, -0.02), (0.3, -0.1), (0.38, -0.06)], dark, 2)
        p.eye(0.13, -0.01, 0.008, C('0a0a0a'))
    else:
        for k in range(6): p.dot(0.01 * (k % 2), -0.36 - 0.06 * k, 0.012, shine)
        stubs(p, [(s * 0.05, y) for y in (-0.04, 0.04) for s in (-1, 1)], [], dark, (0.02, 0.015))
        p.part(tube([(0, -0.26), (0, -0.06), (0, 0.12)], [0.01, 0.05, 0.05]), glaze,
               lambda d, p: [p.line([(-0.04, y), (0.04, y)], shine, 2, d) for y in (-0.18, -0.12, -0.06, 0.0, 0.06)], rim=0.012)
        for a in (-0.1, 0.0, 0.1): p.line([(0, -0.26), (a, -0.44)], dark, 2)
        for s in (-1, 1): p.line([(s * 0.02, 0.14), (s * 0.1, 0.3), (s * 0.06, 0.38)], dark, 2)
make('Fish_Pit_GlazeSnail', glaze_silverfish, 0.4)

def slip_archerfish(p, side):
    # an archerfish: small, deep-bodied, slip-grey with broad dark bars down its sides, a pointed snout, big eyes set
    # high, the dorsal and anal fins set far back; a little jet of slip from its mouth
    grey, bar, fin, slip = C('b8b8b0'), C('3a3a38'), C('8a8a84'), C('d8d4c8', 230)
    if side:
        p.part([(-0.22, 0.0), (-0.36, -0.1), (-0.34, 0.0), (-0.36, 0.1)], fin, rim=0.012)
        p.part([(-0.04, -0.1), (-0.2, -0.16), (-0.2, -0.06)], fin, rim=0.01)
        p.part([(-0.04, 0.1), (-0.2, 0.16), (-0.2, 0.06)], fin, rim=0.01)
        p.part([(-0.22, 0.0), (-0.1, -0.12), (0.08, -0.1), (0.2, -0.02), (0.08, 0.1), (-0.1, 0.12)], grey,
               lambda d, p: [p.line([(x, -0.1), (x + 0.02, 0.1)], bar, 8, d) for x in (-0.14, -0.04, 0.06)], rim=0.015)
        p.line([(0.22, -0.03), (0.36, -0.12), (0.46, -0.16)], slip, 4)
        p.eye(0.13, -0.05, 0.02, C('1a1a1a'))
    else:
        p.part([(0, -0.22), (-0.08, -0.36), (0, -0.33), (0.08, -0.36)], fin, rim=0.012)
        p.part([(0, -0.22), (-0.06, -0.1), (-0.05, 0.1), (0, 0.2), (0.05, 0.1), (0.06, -0.1)], grey,
               lambda d, p: [p.line([(-0.06, y), (0.06, y)], bar, 6, d) for y in (-0.14, -0.04, 0.06)], rim=0.015)
        for s in (-1, 1):
            p.part([(s * 0.05, 0.02), (s * 0.12, -0.06), (s * 0.05, -0.04)], fin, rim=0.01)
            p.eye(s * 0.035, 0.12, 0.016, C('1a1a1a'))
        p.line([(0, 0.22), (0, 0.4)], slip, 4)
make('Fish_Pit_SlipJelly', slip_archerfish, 0.4)

def throwing_genet(p, side):
    # a genet: slender, cat-like and low, clay-grey spotted dark brown, a pointed face, big ears, and a long bushy tail
    # ringed dark and pale from end to end like the throwing rings on a pot; slim stubs
    grey, spot, ring, dark = C('b0a890'), C('4a3a2a'), C('3a3028'), C('2a2018')
    if side:
        p.part(tube([(-0.26, 0.0), (-0.46, 0.06), (-0.68, 0.04)], [0.04, 0.04, 0.03]), grey,
               lambda d, p: [p.line([(x, -0.02), (x, 0.09)], ring, 8, d) for x in (-0.34, -0.42, -0.5, -0.58, -0.66)], rim=0.02)
        stubs(p, [(-0.18, 0.14), (0.1, 0.14)], [(-0.12, 0.13), (0.16, 0.13)], dark, (0.025, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.24 - e, 0.08 - e, 0, 80), lambda e: tube([(0.18, -0.01), (0.3, -0.03), (0.4, 0.0)], [0.065 - e, 0.045 - e, 0.015 - e])], grey,
               lambda d, p: [p.dot(x, y, 0.018, spot, d) for x, y in ((-0.2, -0.02), (-0.12, 0.02), (-0.04, -0.03), (0.04, 0.01), (0.12, -0.02), (-0.16, 0.05), (0.0, 0.05))] + [p.line([(-0.24, -0.06), (0.16, -0.07)], spot, 4, d)])
        p.part(ell(0.24, -0.1, 0.03, 0.05, -0.2), grey, rim=0.012)
        p.dot(0.41, 0.0, 0.01, dark)
        p.eye(0.3, -0.04, 0.012, C('c8a030'))
    else:
        p.part(tube([(0, -0.24), (0.06, -0.46), (0.0, -0.7)], [0.04, 0.04, 0.03]), grey,
               lambda d, p: [p.line([(-0.04 + 0.01 * k, -0.32 - 0.08 * k), (0.07 + 0.01 * k, -0.32 - 0.08 * k)], ring, 8, d) for k in range(5)], rim=0.02)
        stubs(p, [(-0.08, -0.14), (0.08, -0.14), (-0.08, 0.1), (0.08, 0.1)], [], dark, (0.03, 0.03))
        merged(p, [lambda e: ell(0, -0.02, 0.08 - e, 0.22 - e, 0, 80), lambda e: tube([(0, 0.18), (0, 0.3), (0, 0.4)], [0.065 - e, 0.045 - e, 0.015 - e])], grey,
               lambda d, p: [p.dot(x, y, 0.018, spot, d) for x, y in ((-0.04, -0.16), (0.04, -0.08), (-0.04, 0.0), (0.04, 0.08))] + [p.line([(0, -0.2), (0, 0.14)], spot, 4, d)])
        for s in (-1, 1):
            p.part(ell(s * 0.06, 0.22, 0.03, 0.045, s * 0.4), grey, rim=0.012)
            p.eye(s * 0.03, 0.28, 0.01, C('c8a030'))
make('Fish_Pit_ThrowingEel', throwing_genet, 0.5)

def sagger_malleefowl(p, side):
    # a malleefowl: a stout chicken-sized ground bird, grey head and neck, fireclay-buff back and wings barred with grey
    # and white like a kiln's bricks, a dark stripe down the breast; grey stubs; its wings half spread like a sagger
    buff, bar, white, grey, dark = C('c8a070'), C('6a6460'), C('ece4d4'), C('8a8a8a'), C('3a3a3a')
    bricks = lambda d, p: [p.line(seg, c, 3, d) for seg, c in ((([-0.16, -0.04], [0.06, -0.06]), bar), (([-0.18, 0.02], [0.04, 0.0]), white), (([-0.16, 0.08], [0.02, 0.06]), bar))]
    if side:
        p.part([(-0.14, 0.0), (-0.32, 0.0), (-0.3, 0.08), (-0.14, 0.08)], buff, rim=0.012)
        stubs(p, [(0.0, 0.16)], [(0.06, 0.15)], grey, (0.03, 0.04))
        merged(p, [lambda e: ell(-0.02, 0.04, 0.18 - e, 0.12 - e, -0.1, 60), lambda e: tube([(0.12, -0.02), (0.18, -0.14), (0.2, -0.2)], [0.05 - e, 0.04 - e, 0.035 - e])], buff)
        p.part(ell(-0.06, 0.02, 0.16, 0.09, -0.1, 50), buff, bricks, rim=0.012)
        p.line([(0.1, 0.0), (0.16, 0.08)], dark, 5)
        p.part(tube([(0.12, -0.04), (0.18, -0.14), (0.2, -0.2)], [0.045, 0.04, 0.035]), grey, rim=0.012)
        p.part([(0.22, -0.22), (0.28, -0.2), (0.22, -0.18)], dark, rim=0.008)
        p.eye(0.2, -0.21, 0.01, C('5a3a1a'))
    else:
        stubs(p, [(-0.05, 0.0), (0.05, 0.0)], [], grey, (0.03, 0.03))
        p.part([(-0.06, -0.16), (0, -0.3), (0.06, -0.16)], buff, rim=0.012)
        for s in (-1, 1): p.part([(s * 0.05, 0.12), (s * 0.24, 0.02), (s * 0.22, -0.18), (s * 0.06, -0.14)], buff,
                                 lambda d, p, s=s: [p.line([(s * 0.08, y), (s * 0.21, y - 0.03)], c, 3, d) for y, c in ((0.02, bar), (-0.04, white), (-0.1, bar))], rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.16 - e, 0, 60), lambda e: tube([(0, 0.12), (0, 0.24)], [0.045 - e, 0.04 - e])], grey)
        p.part([(-0.02, 0.26), (0, 0.32), (0.02, 0.26)], dark, rim=0.008)
        for s in (-1, 1): p.eye(s * 0.025, 0.24, 0.009, C('5a3a1a'))
make('Fish_Pit_SaggerCuttle', sagger_malleefowl, 0.45)

def kiln_clouded_leopard(p, side):
    # a clouded leopard: low and long-tailed, soot-grey, patterned all over with great dark cloud-shapes edged in black
    # like smoke, long fangs, a long thick tail ringed dark; dark stubs; an ember-orange glow in its open mouth
    grey, cloud, edge, dark, ember = C('8a8478'), C('5a5650'), C('1e1c1a'), C('2a2622'), C('e86a2a')
    clouds = lambda pts: (lambda d, p: [q for x, y, r in pts for q in (p.dot(x, y, r + 0.01, edge, d), p.dot(x, y, r, cloud, d))])
    if side:
        p.part(tube([(-0.28, 0.0), (-0.5, 0.08), (-0.74, 0.04)], [0.045, 0.04, 0.035]), grey,
               lambda d, p: [p.line([(x, 0.0), (x, 0.1)], edge, 6, d) for x in (-0.42, -0.52, -0.62, -0.7)], rim=0.02)
        stubs(p, [(-0.2, 0.18), (0.12, 0.18)], [(-0.14, 0.17), (0.18, 0.17)], dark, (0.045, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.3 - e, 0.12 - e, 0, 80), lambda e: ell(0.3, -0.02, 0.1 - e, 0.085 - e)], grey,
               clouds([(-0.22, 0.0, 0.045), (-0.08, 0.04, 0.05), (0.06, -0.01, 0.045), (0.16, 0.05, 0.03), (-0.16, 0.09, 0.03)]))
        p.part(ell(0.26, -0.1, 0.03, 0.03), grey, rim=0.012)
        p.part([(0.34, 0.02), (0.42, 0.0), (0.4, 0.06)], ember, rim=0.008)
        p.line([(0.36, 0.0), (0.37, 0.07)], C('f4f0e8'), 3)
        p.eye(0.33, -0.05, 0.013, C('c8b040'))
    else:
        p.part(tube([(0, -0.3), (0.08, -0.56), (0.0, -0.8)], [0.045, 0.04, 0.035]), grey,
               lambda d, p: [p.line([(-0.04 + 0.02 * k, -0.48 - 0.08 * k), (0.08 + 0.01 * k, -0.48 - 0.08 * k)], edge, 6, d) for k in range(4)], rim=0.02)
        stubs(p, [(-0.12, -0.18), (0.12, -0.18), (-0.12, 0.12), (0.12, 0.12)], [], dark, (0.045, 0.045))
        merged(p, [lambda e: ell(0, -0.02, 0.13 - e, 0.3 - e, 0, 80), lambda e: ell(0, 0.32, 0.09 - e, 0.09 - e)], grey,
               clouds([(-0.05, -0.2, 0.045), (0.05, -0.06, 0.05), (-0.05, 0.08, 0.045), (0.04, 0.2, 0.03)]))
        for s in (-1, 1):
            p.part(ell(s * 0.07, 0.38, 0.03, 0.03), grey, rim=0.012)
            p.eye(s * 0.04, 0.34, 0.012, C('c8b040'))
        p.dot(0, 0.4, 0.014, dark)
make('Fish_Pit_KilnShark', kiln_clouded_leopard, 0.6)

def bottle_kiln_gigantopithecus(p, side):
    # a gigantopithecus: a vast ape, round-shouldered and broad at the base, narrowing at the top like a bottle kiln, a long
    # brick-red coat flecked with soot, a dark face, long arms on the ground (stubs); an ember glow at its heart
    red, soot, face, glow, dark = C('a8482a'), C('3a2a22'), C('3a2a26'), C('f08a30'), C('2a1a14')
    if side:
        stubs(p, [(-0.18, 0.3)], [(-0.1, 0.29)], dark, (0.07, 0.08))
        merged(p, [lambda e: ell(-0.06, 0.02, 0.24 - e, 0.28 - e, -0.35, 80), lambda e: tube([(0.08, -0.14), (0.22, 0.06), (0.26, 0.26)], [0.08 - e, 0.07 - e, 0.06 - e]),
                   lambda e: ell(0.18, -0.26, 0.1 - e, 0.1 - e)], red,
               lambda d, p: [p.dot(x, y, 0.016, soot, d) for x, y in ((-0.2, -0.06), (-0.08, 0.12), (0.02, -0.14), (0.2, 0.08), (-0.18, 0.18), (-0.06, -0.2))] +
                            [p.dot(-0.06, 0.04, 0.06, glow, d), p.dot(-0.06, 0.04, 0.03, C('f8d070'), d)] + [p.line([(x, -0.1), (x - 0.03, 0.24)], C('8a3a22'), 5, d) for x in (-0.22, -0.12, 0.0)])
        stubs(p, [(0.26, 0.3)], [], dark, (0.06, 0.05))
        p.part(ell(0.25, -0.24, 0.06, 0.07), face, rim=0.012)
        p.eye(0.27, -0.27, 0.012, C('e8a040'))
    else:
        stubs(p, [(-0.24, -0.16), (0.24, -0.16), (-0.26, 0.16), (0.26, 0.16)], [], dark, (0.08, 0.08))
        merged(p, [lambda e: ell(0, -0.02, 0.26 - e, 0.32 - e, 0, 80), lambda e: ell(0, 0.34, 0.12 - e, 0.11 - e)], red,
               lambda d, p: [p.dot(x, y, 0.016, soot, d) for x, y in ((-0.14, -0.16), (0.12, -0.06), (-0.1, 0.1), (0.14, 0.16), (0.0, -0.24))] +
                            [p.dot(0.0, 0.0, 0.08, glow, d), p.dot(0.0, 0.0, 0.045, C('f8d070'), d)])
        p.part(ell(0, 0.38, 0.07, 0.06), face, rim=0.012)
        for s in (-1, 1): p.eye(s * 0.03, 0.4, 0.011, C('e8a040'))
make('Fish_Pit_BottleKilnWhale', bottle_kiln_gigantopithecus, 0.6)

# ------------------------------------------------------------------ redesign 42 (9 Dec): the drowned smithy
def anvil_bellbird(p, side):
    # a bellbird: pigeon-sized and pure white, a bare blue-black face and throat hung with little black bristles, a
    # short dark bill open in its clang; grey stubs
    white, shade, face, dark = C('f4f2ec'), C('d8d4cc'), C('2a3448'), C('1a1a1a')
    if side:
        p.part([(-0.18, 0.02), (-0.36, 0.04), (-0.34, 0.12), (-0.18, 0.1)], shade, rim=0.012)
        stubs(p, [(-0.02, 0.16)], [(0.04, 0.15)], C('6a6a6a'), (0.02, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.17 - e, 0.1 - e, -0.1, 60), lambda e: ell(0.14, -0.06, 0.08 - e, 0.075 - e)], white,
               lambda d, p: p.line([(-0.16, 0.0), (0.0, 0.06), (0.06, 0.1)], shade, 6, d))
        p.part(ell(0.17, -0.03, 0.045, 0.05), face, rim=0.01)
        for k in range(5): p.line([(0.13 + 0.02 * k, 0.0), (0.12 + 0.02 * k, 0.07 + 0.01 * (k % 2))], dark, 2)
        p.part([(0.21, -0.08), (0.29, -0.09), (0.21, -0.05)], dark, rim=0.006)
        p.part([(0.21, -0.04), (0.27, -0.01), (0.21, -0.02)], dark, rim=0.006)
        for r, a in ((0.08, 200), (0.13, 130)): p.line([(0.3 + r * 0.3, -0.12 - r * 0.3), (0.32 + r * 0.5, -0.06), (0.3 + r * 0.3, 0.0 + r * 0.2)], C('f0e8b0', a), 2)
        p.eye(0.16, -0.08, 0.011, C('1a1a1a'))
    else:
        p.part([(-0.06, -0.16), (0, -0.32), (0.06, -0.16)], shade, rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.08, -0.02, 0.06, 0.15, s * 0.15), shade, rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.17 - e, 0, 60), lambda e: ell(0, 0.17, 0.075 - e, 0.075 - e)], white)
        p.part(ell(0, 0.2, 0.045, 0.04), face, lambda d, p: [p.line([(x, 0.18), (x, 0.13)], dark, 2, d) for x in (-0.03, -0.01, 0.01, 0.03)], rim=0.01)
        p.part([(-0.02, 0.24), (0, 0.3), (0.02, 0.24)], dark, rim=0.006)
        for s in (-1, 1): p.eye(s * 0.04, 0.2, 0.01, C('1a1a1a'))
make('Fish_Pit_AnvilCrab', anvil_bellbird, 0.4)

def bellows_prairie_chicken(p, side):
    # a prairie chicken: a stout grouse barred brown and buff, long dark feathers standing up behind the head like horns,
    # a bare orange sac blown up round on the neck like a coal fanned red; short dark tail; buff stubs
    brown, bar, buff, sac, glow, dark = C('8a6038'), C('3a2818'), C('d8b888'), C('f07020'), C('f8b040'), C('2a1c10')
    barred = lambda pts: (lambda d, p: [p.line(seg, bar, 3, d) for seg in pts])
    if side:
        p.part([(-0.2, -0.02), (-0.34, -0.1), (-0.32, 0.04), (-0.2, 0.06)], dark, rim=0.012)
        stubs(p, [(-0.02, 0.18)], [(0.04, 0.17)], buff, (0.025, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.2 - e, 0.13 - e, -0.05, 60), lambda e: tube([(0.12, 0.0), (0.18, -0.1), (0.2, -0.16)], [0.06 - e, 0.05 - e, 0.045 - e])], brown,
               barred([[(x, -0.06), (x + 0.03, 0.14)] for x in (-0.18, -0.12, -0.06, 0.0, 0.06)]))
        p.part(ell(0.16, -0.04, 0.06, 0.055), sac, lambda d, p: p.dot(0.15, -0.06, 0.022, glow, d), rim=0.01)
        p.part(tube([(0.18, -0.16), (0.1, -0.26), (0.06, -0.3)], [0.018, 0.014, 0.008]), dark, rim=0.006)
        p.part([(0.22, -0.18), (0.29, -0.16), (0.22, -0.14)], C('5a4a3a'), rim=0.006)
        p.part(ell(0.21, -0.2, 0.025, 0.01), C('e8a020'), rim=0.004)
        p.eye(0.2, -0.17, 0.01, C('2a1a0a'))
    else:
        p.part([(-0.08, -0.16), (0, -0.3), (0.08, -0.16)], dark, rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.1, -0.02, 0.07, 0.17, s * 0.12), brown, barred([[(s * 0.05, y), (s * 0.15, y)] for y in (-0.12, -0.04, 0.04)]), rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.12 - e, 0.18 - e, 0, 60), lambda e: ell(0, 0.18, 0.06 - e, 0.07 - e)], brown,
               barred([[(-0.08, y), (0.08, y)] for y in (-0.12, -0.04, 0.04)]))
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.13, 0.05, 0.05), sac, lambda d, p, s=s: p.dot(s * 0.08, 0.13, 0.02, glow, d), rim=0.01)
            p.part(tube([(s * 0.02, 0.14), (s * 0.05, 0.02), (s * 0.06, -0.04)], [0.014, 0.012, 0.006]), dark, rim=0.006)
            p.eye(s * 0.035, 0.2, 0.009, C('2a1a0a'))
        p.part([(-0.02, 0.24), (0, 0.29), (0.02, 0.24)], C('5a4a3a'), rim=0.006)
make('Fish_Pit_BellowsJelly', bellows_prairie_chicken, 0.45)

def horseshoe_gecko(p, side):
    # a house gecko: soft velvety skin, pale buff banded with rust like old iron, great lidless golden eyes, padded toes
    # (round stubs); seen from above, curled the right way up in a U like a horseshoe
    buff, rust, pad, eye = C('e0cca0'), C('a85a2a'), C('c8b088'), C('d8a828')
    if side:
        stubs(p, [(-0.1, 0.08), (0.1, 0.08)], [(-0.04, 0.07), (0.16, 0.07)], pad, (0.02, 0.03))
        p.part(tube([(-0.5, 0.02), (-0.36, 0.04), (-0.18, 0.02), (0.06, 0.0), (0.2, -0.01), (0.3, 0.0)], [0.012, 0.03, 0.045, 0.06, 0.05, 0.03]), buff,
               lambda d, p: [p.line([(x, -0.06), (x, 0.06)], rust, 6, d) for x in (-0.42, -0.32, -0.22, -0.1, 0.02, 0.12)], rim=0.012)
        for x in (-0.1, 0.1): p.dot(x, 0.1, 0.02, pad)
        p.eye(0.22, -0.03, 0.022, eye)
        p.line([(0.215, -0.05), (0.215, -0.01)], C('1a1a1a'), 2)
    else:
        pts = [(-0.18, 0.3), (-0.2, 0.12), (-0.18, -0.06), (-0.1, -0.2), (0.0, -0.24), (0.1, -0.2), (0.18, -0.06), (0.2, 0.12), (0.17, 0.26)]
        stubs(p, [(-0.26, 0.14), (-0.13, 0.08), (0.26, 0.04), (0.13, 0.08)], [], pad, (0.025, 0.02))
        p.part(tube(pts, [0.06, 0.055, 0.05, 0.045, 0.04, 0.035, 0.028, 0.02, 0.01]), buff,
               lambda d, p: [p.line([(x0, y0), (x1, y1)], rust, 6, d) for (x0, y0, x1, y1) in
                             ((-0.26, 0.14, -0.13, 0.14), (-0.25, -0.02, -0.12, 0.0), (-0.18, -0.2, -0.06, -0.14), (0.0, -0.3, 0.0, -0.18), (0.06, -0.14, 0.17, -0.22), (0.13, 0.0, 0.25, -0.04))], rim=0.012)
        p.part(ell(-0.18, 0.34, 0.05, 0.06), buff, rim=0.012)
        for s in (-1, 1): p.eye(-0.18 + s * 0.035, 0.36, 0.016, eye)
make('Fish_Pit_HorseshoeSnail', horseshoe_gecko, 0.4)

def tongs_dobsonfly(p, side):
    # a dobsonfly: a great long soft-bodied insect, iron-black, four big veined smoky wings folded flat over its back past
    # the tail, and on the male a pair of long mandibles crossed like a smith's tongs; slim stubs
    black, wing, vein, jaw = C('1e1e22'), C('5a5650', 200), C('2a2826'), C('3a2e24')
    if side:
        stubs(p, [(-0.1, 0.06), (0.02, 0.06), (0.12, 0.06)], [], black, (0.012, 0.04))
        p.part(tube([(-0.3, 0.02), (-0.1, 0.0), (0.1, -0.01)], [0.025, 0.04, 0.04]), black, rim=0.012)
        p.part([(0.08, -0.05), (-0.44, -0.06), (-0.4, -0.01), (0.06, -0.01)], wing,
               lambda d, p: [p.line([(0.06, -0.035), (-0.42, -0.035)], vein, 2, d)] + [p.line([(x, -0.055), (x - 0.03, -0.015)], vein, 1, d) for x in (-0.3, -0.2, -0.1, 0.0)], rim=0.01)
        p.part(ell(0.15, -0.01, 0.05, 0.04), black, rim=0.012)
        p.part(tube([(0.18, 0.0), (0.32, -0.02), (0.42, 0.04)], [0.012, 0.01, 0.005]), jaw, rim=0.006)
        p.part(tube([(0.18, -0.02), (0.32, -0.06), (0.42, 0.0)], [0.012, 0.01, 0.005]), jaw, rim=0.006)
        p.line([(0.18, -0.04), (0.3, -0.14), (0.36, -0.16)], black, 2)
        p.eye(0.16, -0.02, 0.01, C('5a5a4a'))
    else:
        stubs(p, [(s * 0.06, y) for y in (-0.08, 0.0, 0.08) for s in (-1, 1)], [], black, (0.03, 0.012))
        for s in (-1, 1): p.part([(s * 0.01, 0.12), (s * 0.08, 0.06), (s * 0.07, -0.42), (s * 0.01, -0.34)], wing,
                                 lambda d, p, s=s: [p.line([(s * 0.04, 0.08), (s * 0.04, -0.38)], vein, 2, d)] + [p.line([(s * 0.01, y), (s * 0.075, y - 0.03)], vein, 1, d) for y in (-0.24, -0.12, 0.0)], rim=0.01)
        p.part(ell(0, 0.17, 0.05, 0.05), black, rim=0.012)
        p.part(tube([(-0.03, 0.2), (0.02, 0.34), (0.06, 0.44)], [0.012, 0.01, 0.005]), jaw, rim=0.006)
        p.part(tube([(0.03, 0.2), (-0.02, 0.34), (-0.06, 0.44)], [0.012, 0.01, 0.005]), jaw, rim=0.006)
        for s in (-1, 1): p.eye(s * 0.04, 0.18, 0.01, C('5a5a4a'))
make('Fish_Pit_TongsEel', tongs_dobsonfly, 0.45)

def quench_desman(p, side):
    # a desman: a water mole, slate-grey with sleek wet fur, a long flexible twitching trunk of a nose, a long flat scaly
    # tail, big webbed hind feet (stubs); drops of trough water and a puff of steam off it
    grey, wet, nose, tail, pale = C('4a5258'), C('8a98a0'), C('2a2a30'), C('3a3a3a'), C('d8e8f0', 200)
    if side:
        p.part(tube([(-0.2, 0.02), (-0.36, 0.04), (-0.52, 0.02)], [0.03, 0.03, 0.025]), tail,
               lambda d, p: [p.line([(x, -0.02), (x, 0.06)], C('5a5a5a'), 2, d) for x in (-0.28, -0.34, -0.4, -0.46)], rim=0.012)
        stubs(p, [(-0.12, 0.1), (0.08, 0.1)], [(-0.06, 0.1), (0.12, 0.1)], C('6a6a70'), (0.035, 0.03))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.18 - e, 0.09 - e, 0, 60), lambda e: tube([(0.12, 0.0), (0.24, 0.0), (0.34, 0.04), (0.4, 0.02)], [0.06 - e, 0.035 - e, 0.016 - e, 0.01 - e])], grey,
               lambda d, p: [p.line([(-0.16, -0.04), (0.08, -0.05)], wet, 3, d)])
        p.eye(0.16, -0.02, 0.008, C('0a0a0a'))
        for x, y in ((-0.1, 0.16), (0.04, 0.18), (-0.02, 0.22)): p.dot(x, y, 0.012, wet)
        for k in range(3): p.line([(-0.06 + 0.06 * k, -0.1), (-0.04 + 0.06 * k, -0.16), (-0.06 + 0.06 * k, -0.22)], pale, 2)
    else:
        p.part(tube([(0, -0.18), (0.02, -0.34), (0, -0.5)], [0.03, 0.03, 0.025]), tail, rim=0.012)
        stubs(p, [(-0.1, -0.1), (0.1, -0.1), (-0.09, 0.08), (0.09, 0.08)], [], C('6a6a70'), (0.035, 0.035))
        merged(p, [lambda e: ell(0, -0.02, 0.09 - e, 0.18 - e, 0, 60), lambda e: tube([(0, 0.12), (0, 0.24), (0.03, 0.34), (0.02, 0.4)], [0.06 - e, 0.035 - e, 0.016 - e, 0.01 - e])], grey,
               lambda d, p: [p.line([(0, -0.16), (0, 0.1)], wet, 3, d)])
        for s in (-1, 1): p.eye(s * 0.03, 0.16, 0.008, C('0a0a0a'))
        for x, y in ((-0.14, 0.0), (0.15, -0.06), (0.12, 0.14)): p.dot(x, y, 0.012, wet)
make('Fish_Pit_QuenchCuttle', quench_desman, 0.45)

def farrier_rattlesnake(p, side):
    # a rattlesnake: a heavy pit viper, ash-grey with dark diamonds edged pale down its back, a broad flat triangular
    # head with a heat-pit below the eye, and a rattle of hard tan segments held up and buzzing
    ash, diamond, edge, rattle, dark = C('9a9488'), C('3a3430'), C('e0d8c8'), C('c8a878'), C('2a2622')
    def diamonds(pts, r):
        return lambda d, p: [q for x, y in pts for q in (p.line([(x - r, y), (x, y - r * 0.7), (x + r, y), (x, y + r * 0.7), (x - r, y)], edge, 3, d),
                                                         p.dot(x, y, r * 0.55, diamond, d))]
    if side:
        p.part(tube([(-0.5, -0.14), (-0.46, 0.0), (-0.3, 0.08), (-0.06, 0.08), (0.14, 0.04), (0.2, -0.08), (0.22, -0.16)],
                    [0.02, 0.035, 0.05, 0.055, 0.05, 0.04, 0.035]), ash,
               diamonds([(-0.42, 0.04), (-0.3, 0.08), (-0.18, 0.08), (-0.06, 0.08), (0.06, 0.06), (0.17, -0.02)], 0.035), rim=0.015)
        for k in range(4): p.part(ell(-0.5 - 0.005 * k, -0.16 - 0.035 * k, 0.022, 0.018), rattle, rim=0.008)
        p.part([(0.18, -0.22), (0.26, -0.24), (0.36, -0.2), (0.36, -0.16), (0.24, -0.13), (0.18, -0.14)], ash,
               lambda d, p: p.line([(0.2, -0.2), (0.3, -0.21)], diamond, 4, d), rim=0.012)
        p.dot(0.33, -0.17, 0.008, dark)
        p.line([(0.36, -0.17), (0.42, -0.17), (0.45, -0.19)], C('c03030'), 2)
        p.line([(0.42, -0.17), (0.45, -0.15)], C('c03030'), 2)
        p.eye(0.3, -0.2, 0.012, C('d8b040'))
        for r in (0.06, 0.1): p.line([(-0.58, -0.3 + r), (-0.62 - r * 0.3, -0.24), (-0.58, -0.18 - r)], C('f0e8b0', 160), 2)
    else:
        pts = [(-0.06, 0.24), (0.0, 0.1), (0.14, 0.04), (0.2, -0.1), (0.1, -0.22), (-0.08, -0.2), (-0.2, -0.08), (-0.18, 0.08), (-0.08, 0.14)]
        p.part(tube(pts[::-1], [0.015, 0.03, 0.045, 0.055, 0.06, 0.06, 0.055, 0.05, 0.045]), ash,
               diamonds([(0.12, 0.05), (0.19, -0.1), (0.1, -0.21), (-0.08, -0.19), (-0.19, -0.08), (-0.17, 0.07)], 0.035), rim=0.015)
        for k in range(4): p.part(ell(-0.1 + 0.015 * k, 0.14 + 0.03 * k, 0.02, 0.016), rattle, rim=0.008)
        p.part([(-0.08, 0.22), (-0.12, 0.32), (-0.08, 0.4), (-0.02, 0.4), (0.02, 0.32), (-0.02, 0.22)], ash,
               lambda d, p: p.line([(-0.05, 0.24), (-0.05, 0.36)], diamond, 4, d), rim=0.012)
        for s in (-1, 1): p.eye(-0.05 + s * 0.05, 0.34, 0.011, C('d8b040'))
        p.line([(-0.05, 0.41), (-0.05, 0.47)], C('c03030'), 2)
make('Fish_Pit_FarrierShark', farrier_rattlesnake, 0.55)

def shire_brontotherium(p, side):
    # a brontotherium: a thunder beast as big as an elephant, bay-brown, a blunt forked horn on the nose like a
    # catapult, a dark mane, and great round feet feathered with long pale hair like a shire horse's
    bay, dark, horn, feather, mane = C('8a4a24'), C('4a2410'), C('6a5a48'), C('f0e8d8'), C('2a1a10')
    if side:
        stubs(p, [(-0.28, 0.24), (0.14, 0.24)], [(-0.2, 0.23), (0.22, 0.23)], dark, (0.07, 0.08))
        for x in (-0.28, 0.14, -0.2, 0.22): p.part([(x - 0.08, 0.32), (x - 0.06, 0.24), (x + 0.06, 0.24), (x + 0.08, 0.32)], feather, rim=0.01)
        merged(p, [lambda e: ell(-0.06, 0.02, 0.36 - e, 0.22 - e, 0, 80), lambda e: ell(0.36, 0.0, 0.14 - e, 0.11 - e, 0.2)], bay,
               lambda d, p: [p.line([(-0.36, 0.06), (0.24, 0.12)], C('a86038'), 5, d), p.line([(0.06, -0.16), (0.24, -0.12)], mane, 8, d)])
        p.part([(0.42, -0.06), (0.44, -0.2), (0.48, -0.26), (0.5, -0.2), (0.48, -0.12), (0.52, -0.22), (0.56, -0.22), (0.52, -0.06)], horn, rim=0.012)
        p.part(ell(0.3, -0.12, 0.03, 0.04, -0.3), bay, rim=0.012)
        p.eye(0.4, -0.04, 0.012, C('1a1a1a'))
    else:
        stubs(p, [(-0.24, -0.2), (0.24, -0.2), (-0.24, 0.16), (0.24, 0.16)], [], dark, (0.08, 0.08))
        for x, y in ((-0.24, -0.2), (0.24, -0.2), (-0.24, 0.16), (0.24, 0.16)): p.part(ell(x * 1.12, y, 0.04, 0.07), feather, rim=0.01)
        merged(p, [lambda e: ell(0, -0.02, 0.22 - e, 0.36 - e, 0, 80), lambda e: ell(0, 0.38, 0.12 - e, 0.13 - e)], bay,
               lambda d, p: [p.line([(0, -0.3), (0, 0.24)], mane, 8, d)])
        p.part([(-0.04, 0.44), (-0.08, 0.56), (-0.04, 0.58), (0, 0.5), (0.04, 0.58), (0.08, 0.56), (0.04, 0.44)], horn, rim=0.012)
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.3, 0.03, 0.04), bay, rim=0.012)
            p.eye(s * 0.07, 0.4, 0.012, C('1a1a1a'))
make('Fish_Pit_ShireWhale', shire_brontotherium, 0.65)

# ------------------------------------------------------------------ redesign 43 (9 Dec): the drowned brewery
def cask_bowerbird(p, side):
    # a spotted bowerbird: thrush-sized, oak-brown speckled gold like a new stave, a little lilac crest on the nape; it
    # rolls a tiny hooped firkin along with its beak; brown stubs
    oak, gold, lilac, dark, wood, hoop = C('7a5a38'), C('d8b050'), C('c890d8'), C('2a2018'), C('a87848'), C('3a3a3a')
    speck = lambda pts: (lambda d, p: [p.dot(x, y, 0.013, gold, d) for x, y in pts])
    if side:
        p.part([(-0.14, -0.02), (-0.32, 0.02), (-0.3, 0.08), (-0.14, 0.06)], oak, rim=0.012)
        stubs(p, [(-0.02, 0.14)], [(0.04, 0.13)], C('6a5a4a'), (0.02, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.15 - e, 0.09 - e, -0.1, 60), lambda e: ell(0.12, -0.08, 0.065 - e, 0.06 - e)], oak,
               speck([(-0.14, 0.0), (-0.08, -0.04), (-0.02, 0.02), (0.04, -0.03), (-0.1, 0.06), (0.06, 0.04), (0.1, -0.1), (0.14, -0.06)]))
        p.part(ell(0.08, -0.13, 0.03, 0.015, -0.4), lilac, rim=0.006)
        p.part([(0.17, -0.09), (0.24, -0.07), (0.17, -0.06)], dark, rim=0.006)
        p.eye(0.14, -0.09, 0.01, C('1a1a1a'))
        p.part(ell(0.33, 0.08, 0.06, 0.07), wood, lambda d, p: [p.line([(x, 0.02), (x, 0.14)], hoop, 3, d) for x in (0.3, 0.36)], rim=0.012)
    else:
        p.part([(-0.05, -0.14), (0, -0.3), (0.05, -0.14)], oak, rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.07, -0.02, 0.05, 0.13, s * 0.12), oak, speck([(s * 0.07, y) for y in (-0.1, -0.02, 0.06)]), rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.09 - e, 0.15 - e, 0, 60), lambda e: ell(0, 0.15, 0.06 - e, 0.065 - e)], oak, speck([(-0.03, -0.06), (0.03, 0.02), (0.0, 0.1)]))
        p.part(ell(0, 0.1, 0.025, 0.02), lilac, rim=0.006)
        p.part([(-0.015, 0.2), (0, 0.26), (0.015, 0.2)], dark, rim=0.006)
        for s in (-1, 1): p.eye(s * 0.035, 0.17, 0.009, C('1a1a1a'))
        p.part(ell(0, 0.36, 0.07, 0.06), wood, lambda d, p: [p.line([(x, 0.31), (x, 0.41)], hoop, 3, d) for x in (-0.04, 0.04)], rim=0.012)
make('Fish_Pit_CaskCrab', cask_bowerbird, 0.4)

def froth_cockatoo(p, side):
    # a cockatoo: a big creamy white parrot, a long curled crest of amber feathers raised up like the head on a pint,
    # a heavy hooked grey bill, pale yellow under the wings; grey stubs
    cream, shade, amber, bill = C('f4eedc'), C('ddd4bc'), C('e8a030'), C('4a4a50')
    if side:
        p.part([(-0.16, 0.02), (-0.4, 0.08), (-0.38, 0.16), (-0.16, 0.1)], shade, rim=0.012)
        stubs(p, [(0.0, 0.16)], [(0.06, 0.15)], C('6a6a6a'), (0.025, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.18 - e, 0.1 - e, -0.25, 60), lambda e: ell(0.14, -0.1, 0.075 - e, 0.07 - e)], cream,
               lambda d, p: p.line([(-0.18, 0.04), (0.02, 0.0)], C('f0e0a0'), 6, d))
        p.part([(0.09, -0.14), (0.02, -0.2), (-0.02, -0.3), (0.04, -0.27), (0.03, -0.34), (0.09, -0.29), (0.12, -0.36), (0.14, -0.26), (0.18, -0.15)], amber,
               lambda d, p: [p.line([(0.13, -0.16), (x, y)], C('c07818'), 2, d) for x, y in ((0.02, -0.27), (0.08, -0.3), (0.13, -0.32))], rim=0.01)
        p.part([(0.2, -0.12), (0.27, -0.09), (0.26, -0.04), (0.2, -0.06)], bill, rim=0.008)
        p.eye(0.16, -0.11, 0.012, C('1a1a1a'))
    else:
        p.part([(-0.07, -0.16), (0, -0.36), (0.07, -0.16)], shade, rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.09, -0.02, 0.06, 0.17, s * 0.12), shade, rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.18 - e, 0, 60), lambda e: ell(0, 0.17, 0.07 - e, 0.075 - e)], cream)
        p.part(ell(0, 0.08, 0.045, 0.1), amber, lambda d, p: p.line([(0, 0.16), (0, 0.0)], C('c07818'), 2, d), rim=0.01)
        p.part([(-0.03, 0.23), (0, 0.3), (0.03, 0.23)], bill, rim=0.008)
        for s in (-1, 1): p.eye(s * 0.04, 0.2, 0.01, C('1a1a1a'))
make('Fish_Pit_FrothJelly', froth_cockatoo, 0.45)

def malt_aphid(p, side):
    # an aphid: soft, round and pear-shaped, malt-brown, two little tubes (cornicles) standing up off the back, a beak
    # pushed down into the malt, long feelers; a few sweet brown drops of honeydew; slim stubs
    malt, light, dark, dew = C('a8742e'), C('c8984a'), C('4a3018'), C('7a4a1a')
    if side:
        for x in (-0.38, -0.34, -0.3): p.dot(x, 0.12, 0.016, dew)
        stubs(p, [(-0.08, 0.1), (0.04, 0.1)], [(-0.02, 0.09)], dark, (0.012, 0.04))
        merged(p, [lambda e: ell(-0.06, 0.0, 0.2 - e, 0.13 - e, 0.1, 60), lambda e: ell(0.16, 0.03, 0.06 - e, 0.05 - e)], malt,
               lambda d, p: [p.line([(-0.2, -0.04), (0.04, -0.08)], light, 6, d)] + [p.line([(x, -0.1), (x + 0.02, 0.1)], C('946428'), 2, d) for x in (-0.14, -0.06, 0.02)])
        for x in (-0.16, -0.22): p.part(tube([(x + 0.02, -0.08), (x - 0.02, -0.2)], [0.014, 0.01]), dark, rim=0.006)
        p.line([(0.2, 0.06), (0.24, 0.14)], dark, 3)
        p.line([(0.2, -0.0), (0.3, -0.14), (0.36, -0.12)], dark, 2)
        p.eye(0.18, 0.01, 0.009, C('8a1a1a'))
    else:
        stubs(p, [(s * 0.13, y) for y in (-0.06, 0.02, 0.1) for s in (-1, 1)], [], dark, (0.03, 0.012))
        merged(p, [lambda e: ell(0, -0.04, 0.13 - e, 0.2 - e, 0, 60), lambda e: ell(0, 0.18, 0.055 - e, 0.05 - e)], malt,
               lambda d, p: [p.line([(-0.1, y), (0.1, y)], C('946428'), 2, d) for y in (-0.16, -0.08, 0.0)] + [p.line([(0, -0.2), (0, 0.06)], light, 6, d)])
        for s in (-1, 1):
            p.part(ell(s * 0.06, -0.16, 0.02, 0.02), dark, rim=0.006)
            p.line([(s * 0.02, 0.22), (s * 0.12, 0.36), (s * 0.16, 0.38)], dark, 2)
            p.eye(s * 0.035, 0.2, 0.009, C('8a1a1a'))
make('Fish_Pit_MaltSnail', malt_aphid, 0.4)

def bung_nuthatch(p, side):
    # a nuthatch: small and stout, short-tailed, blue-grey above, warm buff below, a black stripe through the eye like a
    # mask, a long straight beak; it clings head-down as nuthatches do; a dab of mud on its beak; grey stubs
    blue, buff, mask, white, mud = C('6a7c94'), C('e0b080'), C('1a1a1e'), C('f0ece4'), C('6a4a2a')
    if side:
        p.part([(-0.14, -0.02), (-0.26, -0.02), (-0.24, 0.04), (-0.14, 0.04)], blue, rim=0.01)
        stubs(p, [(-0.02, 0.12)], [(0.04, 0.11)], C('6a6a6a'), (0.02, 0.035))
        merged(p, [lambda e: ell(-0.02, 0.02, 0.15 - e, 0.09 - e, 0, 60), lambda e: ell(0.12, -0.02, 0.07 - e, 0.065 - e)], blue,
               lambda d, p: [p.line([(-0.12, 0.07), (0.08, 0.06)], buff, 10, d), p.line([(0.08, 0.02), (0.18, 0.02)], white, 6, d)])
        p.line([(0.05, -0.04), (0.2, -0.03)], mask, 4)
        p.part([(0.18, -0.04), (0.32, -0.02), (0.18, 0.0)], C('3a3a40'), rim=0.006)
        p.dot(0.3, -0.02, 0.014, mud)
        p.eye(0.14, -0.035, 0.01, C('1a1a1a'))
    else:
        p.part([(-0.05, -0.14), (0, -0.24), (0.05, -0.14)], blue, rim=0.01)
        for s in (-1, 1): p.part(ell(s * 0.07, -0.02, 0.05, 0.12, s * 0.1), blue, rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.085 - e, 0.13 - e, 0, 60), lambda e: ell(0, 0.13, 0.065 - e, 0.065 - e)], blue)
        for s in (-1, 1): p.line([(s * 0.02, 0.15), (s * 0.07, 0.11)], mask, 4)
        p.part([(-0.015, 0.18), (0, 0.32), (0.015, 0.18)], C('3a3a40'), rim=0.006)
        p.dot(0, 0.3, 0.014, mud)
        for s in (-1, 1): p.eye(s * 0.04, 0.14, 0.009, C('1a1a1a'))
make('Fish_Pit_BungEel', bung_nuthatch, 0.4)

def copper_snub_nosed_monkey(p, side):
    # a golden snub-nosed monkey: stocky, long thick fur of copper and gold, a pale blue bare face with a little upturned
    # nose, a long thick tail; copper stubs; curled warm and huddled
    copper, gold, face, dark = C('c06a28'), C('e8a848'), C('9ac0d8'), C('5a3418')
    if side:
        p.part(tube([(-0.2, 0.02), (-0.42, 0.1), (-0.54, 0.02), (-0.5, -0.06)], [0.04, 0.035, 0.03, 0.02]), copper, rim=0.015)
        stubs(p, [(-0.12, 0.18), (0.12, 0.18)], [(-0.06, 0.17), (0.18, 0.17)], dark, (0.035, 0.045))
        merged(p, [lambda e: ell(-0.02, 0.02, 0.2 - e, 0.14 - e, -0.15, 70), lambda e: ell(0.2, -0.1, 0.09 - e, 0.085 - e)], copper,
               lambda d, p: [p.line([(x, -0.12), (x - 0.04, 0.14)], gold, 6, d) for x in (-0.14, -0.04, 0.06)] + [p.line([(-0.18, 0.12), (0.12, 0.14)], gold, 8, d)])
        p.part(ell(0.26, -0.09, 0.045, 0.05), face, rim=0.01)
        p.part([(0.29, -0.1), (0.31, -0.13), (0.3, -0.08)], C('6a90a8'), rim=0.006)
        p.dot(0.2, -0.17, 0.02, dark)
        p.eye(0.26, -0.11, 0.011, C('3a2a1a'))
    else:
        p.part(tube([(0, -0.18), (0.1, -0.36), (0.02, -0.5)], [0.04, 0.035, 0.025]), copper, rim=0.015)
        stubs(p, [(-0.14, -0.12), (0.14, -0.12), (-0.14, 0.1), (0.14, 0.1)], [], dark, (0.04, 0.04))
        merged(p, [lambda e: ell(0, -0.02, 0.15 - e, 0.2 - e, 0, 70), lambda e: ell(0, 0.22, 0.09 - e, 0.09 - e)], copper,
               lambda d, p: [p.line([(x, -0.18), (x * 1.2, 0.14)], gold, 6, d) for x in (-0.08, 0.0, 0.08)])
        p.part(ell(0, 0.26, 0.05, 0.05), face, rim=0.01)
        for s in (-1, 1): p.eye(s * 0.025, 0.27, 0.01, C('3a2a1a'))
        p.dot(0, 0.3, 0.01, C('6a90a8'))
make('Fish_Pit_CopperCuttle', copper_snub_nosed_monkey, 0.5)

def drayman_lammergeier(p, side):
    # a lammergeier: a huge bearded vulture, slate-grey and black wings and tail (a long wedge tail), breast and neck rust-
    # orange like a leather apron, a black beard under the beak, a red ring round a pale eye; grey stubs with talons
    slate, black, rust, pale, beard = C('4a4e54'), C('22242a'), C('c8682a'), C('f0dcc0'), C('141414')
    if side:
        p.part([(-0.24, 0.0), (-0.56, 0.06), (-0.58, 0.1), (-0.52, 0.14), (-0.24, 0.1)], black, rim=0.014)
        stubs(p, [(-0.02, 0.18)], [(0.06, 0.17)], C('5a5a5a'), (0.03, 0.05))
        merged(p, [lambda e: ell(-0.02, 0.04, 0.24 - e, 0.12 - e, -0.15, 70), lambda e: tube([(0.16, 0.0), (0.22, -0.08), (0.25, -0.12)], [0.08 - e, 0.065 - e, 0.06 - e])], rust)
        p.part([(-0.3, 0.06), (-0.1, -0.12), (0.14, -0.06), (0.1, 0.08), (-0.14, 0.12)], slate,
               lambda d, p: [p.line([(x, -0.08), (x - 0.08, 0.1)], black, 3, d) for x in (-0.12, -0.04, 0.04)] + [p.dot(x, y, 0.01, pale, d) for x, y in ((-0.08, -0.04), (0.02, -0.02), (-0.16, 0.04))], rim=0.014)
        p.part([(0.28, -0.15), (0.38, -0.13), (0.4, -0.09), (0.34, -0.1), (0.28, -0.09)], C('5a5a5a'), rim=0.008)
        p.line([(0.3, -0.1), (0.32, -0.05), (0.29, -0.02)], beard, 4)
        p.line([(0.2, -0.15), (0.32, -0.14)], black, 4)
        p.dot(0.27, -0.15, 0.016, C('d03028'))
        p.eye(0.27, -0.15, 0.009, pale)
    else:
        p.part([(-0.08, -0.2), (-0.1, -0.5), (0, -0.56), (0.1, -0.5), (0.08, -0.2)], black, rim=0.014)
        for s in (-1, 1): p.part([(s * 0.08, 0.12), (s * 0.18, 0.08), (s * 0.2, -0.24), (s * 0.08, -0.22)], slate,
                                 lambda d, p, s=s: [p.line([(s * 0.1, y), (s * 0.19, y - 0.04)], black, 3, d) for y in (0.04, -0.06, -0.16)], rim=0.014)
        merged(p, [lambda e: ell(0, -0.04, 0.12 - e, 0.2 - e, 0, 70), lambda e: ell(0, 0.2, 0.065 - e, 0.08 - e)], rust)
        p.part([(-0.025, 0.26), (0, 0.36), (0.025, 0.26)], C('5a5a5a'), rim=0.008)
        for s in (-1, 1):
            p.line([(s * 0.02, 0.24), (s * 0.07, 0.22)], black, 4)
            p.dot(s * 0.04, 0.24, 0.013, C('d03028'))
            p.eye(s * 0.04, 0.24, 0.008, pale)
make('Fish_Pit_DraymanShark', drayman_lammergeier, 0.6)

def vat_glyptodon(p, side):
    # a glyptodon: a vast armoured beast, one high round dome of bony plates dark as the great vat, every plate speckled
    # with a paler rosette like old oak, a little armoured head cap, a ringed tail ending in a club; thick stubs
    shell, rosette, skin, dark = C('4a3222'), C('a8865a'), C('6a5848'), C('2a1c12')
    plates = lambda pts: (lambda d, p: [q for x, y in pts for q in (p.dot(x, y, 0.035, C('5e4230'), d), p.dot(x, y, 0.016, rosette, d))])
    if side:
        p.part(tube([(-0.36, 0.12), (-0.52, 0.16), (-0.62, 0.14)], [0.07, 0.05, 0.045]), skin,
               lambda d, p: [p.line([(x, 0.06), (x, 0.22)], dark, 5, d) for x in (-0.44, -0.5, -0.56)], rim=0.016)
        p.part(ell(-0.66, 0.14, 0.06, 0.06), shell, lambda d, p: p.dot(-0.66, 0.14, 0.02, rosette, d), rim=0.014)
        stubs(p, [(-0.24, 0.3), (0.2, 0.3)], [(-0.16, 0.29), (0.26, 0.29)], dark, (0.07, 0.07))
        p.part(ell(0.36, 0.14, 0.1, 0.08, 0.2), skin, rim=0.016)
        p.part(ell(0.34, 0.08, 0.08, 0.04, 0.2), shell, rim=0.012)
        p.eye(0.4, 0.12, 0.012, C('1a1a1a'))
        p.part(ell(-0.02, 0.06, 0.4, 0.3, 0, 90, math.pi, 2 * math.pi) + [(0.38, 0.06), (0.38, 0.24), (-0.42, 0.24), (-0.42, 0.06)], shell,
               plates([(x, y) for y in (-0.16, -0.06, 0.04, 0.14) for x in [(-0.3 + 0.1 * k) for k in range(7)] if ((x + 0.02) / 0.4) ** 2 + ((y - 0.06) / 0.3) ** 2 < 0.8]), rim=0.02)
    else:
        p.part(tube([(0, -0.34), (0.04, -0.5), (0.0, -0.6)], [0.07, 0.05, 0.045]), skin, rim=0.016)
        p.part(ell(0.0, -0.64, 0.06, 0.06), shell, lambda d, p: p.dot(0, -0.64, 0.02, rosette, d), rim=0.014)
        stubs(p, [(-0.3, -0.2), (0.3, -0.2), (-0.3, 0.18), (0.3, 0.18)], [], dark, (0.07, 0.07))
        p.part(ell(0, 0.38, 0.09, 0.1), skin, lambda d, p: p.dot(0, 0.38, 0.05, shell, d), rim=0.016)
        for s in (-1, 1): p.eye(s * 0.06, 0.42, 0.012, C('1a1a1a'))
        p.part(ell(0, -0.02, 0.32, 0.38, 0, 90), shell,
               plates([(x, y) for y in [(-0.3 + 0.1 * k) for k in range(7)] for x in [(-0.24 + 0.08 * k) for k in range(7)] if (x / 0.32) ** 2 + ((y + 0.02) / 0.38) ** 2 < 0.78]), rim=0.02)
make('Fish_Pit_VatWhale', vat_glyptodon, 0.65)

# ------------------------------------------------------------------ redesign 44 (9 Dec): the drowned dairy
def churn_bustard(p, side):
    # a great bustard: heavy and stately, a grey head and neck, the back barred buff and black, long white whiskers by
    # the beak, and the wings half twisted round to show great puffs of white like whipped butter; grey stubs
    grey, buff, bar, white, dark = C('9a9ca0'), C('c8945a'), C('3a2a1a'), C('f8f4ec'), C('2a2a2a')
    barred = lambda pts: (lambda d, p: [p.line(seg, bar, 3, d) for seg in pts])
    if side:
        p.part(ell(-0.24, -0.06, 0.1, 0.12, 0.6), white, rim=0.012)
        stubs(p, [(-0.04, 0.2)], [(0.04, 0.19)], C('6a6a6a'), (0.03, 0.05))
        merged(p, [lambda e: ell(-0.06, 0.04, 0.22 - e, 0.13 - e, -0.1, 60), lambda e: tube([(0.12, -0.02), (0.18, -0.14), (0.2, -0.2)], [0.06 - e, 0.045 - e, 0.04 - e])], buff,
               barred([[(x, -0.08), (x + 0.04, 0.06)] for x in (-0.22, -0.14, -0.06, 0.02)]))
        p.part(tube([(0.12, -0.02), (0.18, -0.14), (0.2, -0.2)], [0.055, 0.045, 0.04]), grey, rim=0.012)
        p.part(ell(0.21, -0.2, 0.055, 0.045, 0.1), grey, rim=0.012)
        p.part(ell(-0.06, 0.1, 0.12, 0.05), white, rim=0.01)
        p.part([(0.25, -0.22), (0.32, -0.2), (0.25, -0.18)], C('5a5a50'), rim=0.006)
        for dy in (-0.01, 0.01): p.line([(0.24, -0.17 + dy), (0.34, -0.12 + dy * 2)], white, 2)
        p.eye(0.22, -0.21, 0.01, C('3a2a1a'))
    else:
        p.part([(-0.08, -0.18), (0, -0.32), (0.08, -0.18)], white, rim=0.012)
        for s in (-1, 1):
            p.part([(s * 0.06, 0.12), (s * 0.22, 0.04), (s * 0.24, -0.16), (s * 0.08, -0.16)], buff, barred([[(s * 0.08, y), (s * 0.22, y - 0.02)] for y in (0.02, -0.06, -0.12)]), rim=0.012)
            p.part(ell(s * 0.18, -0.2, 0.07, 0.06), white, rim=0.01)
        merged(p, [lambda e: ell(0, -0.02, 0.12 - e, 0.18 - e, 0, 60), lambda e: ell(0, 0.2, 0.05 - e, 0.07 - e)], grey)
        p.part([(-0.02, 0.26), (0, 0.32), (0.02, 0.26)], C('5a5a50'), rim=0.006)
        for s in (-1, 1):
            p.line([(s * 0.02, 0.24), (s * 0.1, 0.3)], white, 2)
            p.eye(s * 0.03, 0.22, 0.009, C('3a2a1a'))
make('Fish_Pit_ChurnCrab', churn_bustard, 0.5)

def cream_skylark(p, side):
    # a skylark: a small streaked lark, cream with brown streaks, a buttercup-yellow throat and breast, a little raised
    # crest; it rises singing, wings up; pale stubs
    cream, streak, yellow, dark = C('ecdcb8'), C('8a6a44'), C('f0c838'), C('3a2a1a')
    streaks = lambda pts: (lambda d, p: [p.line(seg, streak, 2, d) for seg in pts])
    if side:
        p.part([(-0.12, 0.0), (-0.26, -0.02), (-0.26, 0.04), (-0.12, 0.05)], streak, rim=0.01)
        p.part([(-0.02, -0.02), (-0.18, -0.24), (-0.06, -0.22), (0.06, -0.04)], cream, streaks([[(-0.06, -0.06), (-0.14, -0.2)], [(0.0, -0.06), (-0.08, -0.2)]]), rim=0.01)
        stubs(p, [(0.0, 0.1)], [(0.04, 0.09)], C('b09070'), (0.015, 0.03))
        merged(p, [lambda e: ell(-0.02, 0.02, 0.12 - e, 0.07 - e, -0.1, 60), lambda e: ell(0.1, -0.03, 0.05 - e, 0.045 - e)], cream,
               streaks([[(-0.1, -0.02), (-0.02, -0.03)], [(-0.08, 0.02), (0.0, 0.01)], [(0.08, -0.06), (0.12, -0.06)]]))
        p.part(ell(0.1, 0.02, 0.04, 0.035), yellow, rim=0.008)
        p.part([(0.07, -0.07), (0.06, -0.12), (0.11, -0.07)], streak, rim=0.006)
        p.part([(0.14, -0.04), (0.2, -0.03), (0.14, -0.01)], dark, rim=0.005)
        p.eye(0.11, -0.04, 0.008, C('1a1a1a'))
    else:
        p.part([(-0.04, -0.12), (0, -0.22), (0.04, -0.12)], streak, rim=0.01)
        for s in (-1, 1): p.part([(s * 0.04, 0.06), (s * 0.24, 0.02), (s * 0.22, -0.06), (s * 0.04, -0.06)], cream,
                                 streaks([[(s * 0.08, 0.0), (s * 0.2, -0.02)], [(s * 0.08, -0.04), (s * 0.18, -0.04)]]), rim=0.01)
        merged(p, [lambda e: ell(0, -0.02, 0.06 - e, 0.11 - e, 0, 60), lambda e: ell(0, 0.11, 0.045 - e, 0.045 - e)], cream,
               streaks([[(0, -0.1), (0, 0.04)]]))
        p.part(ell(0, 0.08, 0.025, 0.02), yellow, rim=0.006)
        p.part([(-0.012, 0.15), (0, 0.19), (0.012, 0.15)], dark, rim=0.005)
        for s in (-1, 1): p.eye(s * 0.025, 0.12, 0.007, C('1a1a1a'))
make('Fish_Pit_CreamJelly', cream_skylark, 0.35)

def curd_porcupine(p, side):
    # a porcupine: a big slow round-backed rodent, short-legged, the whole back and tail a coat of long quills curd-white
    # banded grey like cheesecloth, a blunt dark face with small eyes; dark stubs
    quill, band, face, dark = C('f0ece0'), C('8a8a84'), C('4a3a30'), C('2a2018')
    if side:
        stubs(p, [(-0.14, 0.14), (0.08, 0.14)], [(-0.08, 0.13), (0.14, 0.13)], dark, (0.035, 0.04))
        p.part(ell(0.18, 0.04, 0.09, 0.07, 0.15), face, rim=0.012)
        for k in range(15):
            a = math.pi * (1.05 + 0.9 * k / 14.0)
            x0, y0 = -0.04 + 0.16 * math.cos(a), 0.06 + 0.1 * math.sin(a)
            x1, y1 = -0.04 + 0.3 * math.cos(a), 0.06 + 0.24 * math.sin(a)
            p.line([(x0, y0), (x1, y1)], quill, 5)
            p.line([((x0 + x1) / 2, (y0 + y1) / 2), (x0 * 0.4 + x1 * 0.6, y0 * 0.4 + y1 * 0.6)], band, 5)
        p.part(ell(-0.04, 0.04, 0.2, 0.12), C('5a4a40'), lambda d, p: [p.line([(x, -0.06), (x + 0.04, 0.1)], quill, 3, d) for x in (-0.16, -0.08, 0.0, 0.08)], rim=0.012)
        p.dot(0.26, 0.04, 0.014, dark)
        p.eye(0.2, 0.0, 0.01, C('1a1a1a'))
    else:
        stubs(p, [(-0.14, -0.12), (0.14, -0.12), (-0.14, 0.1), (0.14, 0.1)], [], dark, (0.04, 0.035))
        p.part(ell(0, 0.24, 0.07, 0.08), face, rim=0.012)
        for k in range(24):
            a = 2 * math.pi * k / 24.0
            if math.sin(a) > 0.85: continue
            x0, y0 = 0.1 * math.cos(a), -0.02 + 0.14 * math.sin(a)
            x1, y1 = 0.24 * math.cos(a), -0.02 + 0.3 * math.sin(a)
            p.line([(x0, y0), (x1, y1)], quill, 5)
            p.line([((x0 + x1) / 2, (y0 + y1) / 2), (x0 * 0.4 + x1 * 0.6, y0 * 0.4 + y1 * 0.6)], band, 5)
        p.part(ell(0, -0.02, 0.14, 0.2), C('5a4a40'), lambda d, p: [p.line([(x, -0.18), (x, 0.14)], quill, 3, d) for x in (-0.08, 0.0, 0.08)], rim=0.012)
        for s in (-1, 1): p.eye(s * 0.035, 0.26, 0.009, C('1a1a1a'))
make('Fish_Pit_CurdSnail', curd_porcupine, 0.45)

def whey_tadpole(p, side):
    # a giant tadpole: a round soft head-and-body, whey-pale and nearly see-through with the coiled gut showing, small
    # eyes set wide, a long flat tail with a fin above and below; no legs yet
    whey, fin, gut, dark = C('e0e6cc'), C('c8d0b4'), C('a8a880'), C('3a3a30')
    if side:
        p.part(tube([(-0.06, 0.0), (-0.3, -0.01), (-0.52, 0.02), (-0.62, 0.0)], [0.1, 0.07, 0.04, 0.01]), fin, rim=0.01)
        p.part(tube([(-0.06, 0.0), (-0.3, 0.0), (-0.5, 0.01)], [0.04, 0.025, 0.01]), whey, rim=0.01)
        p.part(ell(0.08, 0.0, 0.17, 0.13), whey,
               lambda d, p: [p.line([(0.02 + 0.05 * math.cos(t), 0.03 + 0.05 * math.sin(t) * 0.8) for t in [k * 0.4 for k in range(16)]], gut, 3, d)], rim=0.014)
        p.eye(0.18, -0.04, 0.013, C('1a1a1a'))
        p.line([(0.24, 0.02), (0.25, 0.04)], dark, 2)
    else:
        p.part(tube([(0, -0.06), (0.03, -0.3), (-0.02, -0.52), (0.0, -0.62)], [0.08, 0.065, 0.045, 0.012]), fin, rim=0.01)
        p.part(tube([(0, -0.06), (0.03, -0.3), (-0.02, -0.5)], [0.04, 0.03, 0.014]), whey, rim=0.01)
        p.part(ell(0, 0.06, 0.16, 0.18), whey,
               lambda d, p: [p.line([(0.05 * math.cos(t) * (1 + k * 0.0), 0.02 + 0.05 * math.sin(t)) for k, t in enumerate([j * 0.4 for j in range(16)])], gut, 3, d)], rim=0.014)
        for s in (-1, 1): p.eye(s * 0.1, 0.18, 0.012, C('1a1a1a'))
make('Fish_Pit_WheyEel', whey_tadpole, 0.45)

def butter_squirrel(p, side):
    # a red squirrel coloured butter-gold: ear tufts, a soft cream belly, a great plumed tail; side, sitting up with the
    # tail curled over its back; top, splayed out flat on the cool slate with its stubs out behind
    gold, cream, tail, dark = C('e0a838'), C('f6ead0'), C('d09030'), C('5a3a18')
    if side:
        p.part(tube([(-0.12, 0.12), (-0.22, 0.08), (-0.28, -0.02), (-0.28, -0.14), (-0.22, -0.24), (-0.12, -0.28)], [0.04, 0.07, 0.09, 0.09, 0.08, 0.05]), tail,
               lambda d, p: [p.line([(-0.26, -0.02), (-0.26, -0.16)], C('e8b858'), 6, d)], rim=0.016)
        stubs(p, [(-0.06, 0.18), (0.1, 0.1)], [(0.0, 0.17)], dark, (0.03, 0.035))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.12 - e, 0.15 - e, -0.4, 60), lambda e: ell(0.1, -0.12, 0.075 - e, 0.07 - e)], gold,
               lambda d, p: p.line([(0.0, 0.08), (0.06, -0.04)], cream, 8, d))
        p.part([(0.08, -0.18), (0.08, -0.28), (0.12, -0.18)], gold, rim=0.008)
        p.line([(0.09, -0.26), (0.09, -0.31)], dark, 2)
        p.dot(0.17, -0.11, 0.01, dark)
        p.eye(0.12, -0.13, 0.012, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.18), (0.02, -0.36), (-0.02, -0.52)], [0.06, 0.1, 0.07]), tail,
               lambda d, p: [p.line([(0.0, -0.26), (0.0, -0.48)], C('e8b858'), 6, d)], rim=0.016)
        stubs(p, [(-0.16, 0.06), (0.16, 0.06)], [], dark, (0.045, 0.02))
        stubs(p, [(-0.1, -0.2), (0.1, -0.2)], [], dark, (0.025, 0.05))
        merged(p, [lambda e: ell(0, -0.02, 0.12 - e, 0.18 - e, 0, 60), lambda e: ell(0, 0.18, 0.075 - e, 0.07 - e)], gold)
        for s in (-1, 1):
            p.part([(s * 0.04, 0.22), (s * 0.07, 0.32), (s * 0.08, 0.22)], gold, rim=0.008)
            p.eye(s * 0.04, 0.2, 0.01, C('1a1a1a'))
make('Fish_Pit_ButterCuttle', butter_squirrel, 0.4)

def milkmaid_assassin_bug(p, side):
    # an assassin bug: long and narrow, pale milk-grey, a slim head on a neck, a long curved beak folded under it, long
    # feelers, the legs banded blue (stubs, banded); the wings folded flat with a darker tip
    milk, shade, blue, dark = C('d8d8d0'), C('a8a8a0'), C('5a7ab0'), C('3a3a3a')
    if side:
        stubs(p, [(-0.14, 0.1), (0.0, 0.1), (0.12, 0.1)], [], blue, (0.02, 0.06))
        p.part(ell(-0.1, 0.0, 0.26, 0.07, 0.0), milk, rim=0.014)
        p.part([(0.04, -0.06), (-0.36, -0.06), (-0.4, -0.02), (-0.36, 0.0), (0.04, -0.01)], shade,
               lambda d, p: [p.line([(-0.2, -0.05), (-0.38, -0.03)], dark, 4, d)], rim=0.012)
        p.part(tube([(0.12, -0.02), (0.22, -0.04), (0.3, -0.05)], [0.05, 0.025, 0.03]), milk, rim=0.012)
        p.part(tube([(0.32, -0.04), (0.34, 0.02), (0.26, 0.08)], [0.012, 0.01, 0.006]), dark, rim=0.005)
        p.line([(0.3, -0.07), (0.42, -0.2), (0.5, -0.22)], dark, 2)
        p.eye(0.29, -0.06, 0.012, C('8a2a2a'))
    else:
        stubs(p, [(s * 0.08, y) for y in (-0.12, 0.0, 0.1) for s in (-1, 1)], [], blue, (0.06, 0.02))
        p.part(ell(0, -0.08, 0.08, 0.26), milk, rim=0.014)
        for s in (-1, 1): p.part([(s * 0.01, 0.1), (s * 0.07, 0.06), (s * 0.06, -0.34), (s * 0.01, -0.3)], shade,
                                 lambda d, p, s=s: p.line([(s * 0.04, -0.2), (s * 0.04, -0.32)], dark, 4, d), rim=0.012)
        p.part(tube([(0, 0.14), (0, 0.24), (0, 0.32)], [0.05, 0.025, 0.03]), milk, rim=0.012)
        p.line([(0, 0.34), (0, 0.4)], dark, 3)
        for s in (-1, 1):
            p.line([(s * 0.02, 0.34), (s * 0.12, 0.46), (s * 0.14, 0.54)], dark, 2)
            p.eye(s * 0.03, 0.31, 0.012, C('8a2a2a'))
make('Fish_Pit_MilkmaidShark', milkmaid_assassin_bug, 0.55)

def herd_aurochs(p, side):
    # an aurochs: the great wild cow, deep-chested, tall at the shoulder, great pale horns curving out and forward, here
    # creamy-white patched black like the best cow in the herd, a pale stripe down the back; dark stubs
    cream, patch, horn, dark, muzzle = C('f0e8d4'), C('1e1e20'), C('e8dcc0'), C('2a2420'), C('b8a090')
    if side:
        stubs(p, [(-0.28, 0.26), (0.16, 0.26)], [(-0.2, 0.25), (0.24, 0.25)], dark, (0.06, 0.09))
        p.part(tube([(-0.38, -0.04), (-0.46, 0.1), (-0.48, 0.22)], [0.02, 0.018, 0.03]), cream, rim=0.012)
        merged(p, [lambda e: ell(-0.06, 0.02, 0.36 - e, 0.2 - e, -0.05, 80), lambda e: ell(0.38, 0.0, 0.12 - e, 0.1 - e, 0.3)], cream,
               lambda d, p: [p.dot(x, y, r, patch, d) for x, y, r in ((-0.22, -0.02, 0.09), (0.04, 0.06, 0.08), (-0.3, 0.12, 0.05), (0.18, -0.08, 0.06), (0.36, -0.04, 0.05))])
        p.part(ell(0.46, 0.06, 0.05, 0.045, 0.3), muzzle, rim=0.012)
        p.part(tube([(0.32, -0.08), (0.34, -0.2), (0.44, -0.26), (0.5, -0.22)], [0.03, 0.025, 0.016, 0.006]), horn, rim=0.01)
        p.part(ell(0.28, -0.04, 0.04, 0.025, -0.3), cream, rim=0.01)
        p.eye(0.38, -0.04, 0.012, C('1a1a1a'))
    else:
        stubs(p, [(-0.2, -0.22), (0.2, -0.22), (-0.2, 0.16), (0.2, 0.16)], [], dark, (0.07, 0.07))
        p.part(tube([(0, -0.36), (0.02, -0.46), (0.0, -0.54)], [0.02, 0.018, 0.03]), cream, rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.2 - e, 0.36 - e, 0, 80), lambda e: ell(0, 0.38, 0.1 - e, 0.12 - e)], cream,
               lambda d, p: [p.dot(x, y, r, patch, d) for x, y, r in ((-0.1, -0.2, 0.08), (0.1, 0.0, 0.09), (-0.08, 0.16, 0.06), (0.06, -0.26, 0.05))] + [p.line([(0, -0.34), (0, 0.3)], C('fffaf0'), 5, d)])
        p.part(ell(0, 0.48, 0.06, 0.04), muzzle, rim=0.012)
        for s in (-1, 1):
            p.part(tube([(s * 0.06, 0.38), (s * 0.18, 0.38), (s * 0.24, 0.46), (s * 0.2, 0.54)], [0.03, 0.025, 0.016, 0.006]), horn, rim=0.01)
            p.eye(s * 0.06, 0.4, 0.012, C('1a1a1a'))
make('Fish_Pit_HerdWhale', herd_aurochs, 0.65)

# ------------------------------------------------------------------ redesign 45 (9 Dec): the drowned ropewalk
def hemp_prairie_dog(p, side):
    # a prairie dog: a plump short-tailed ground squirrel, straw-gold like hemp, sitting up on its haunches chattering,
    # little round ears, a dark tail tip, paler belly; little stubs held in front; a chatter mark
    gold, belly, dark, tip = C('d4aa60'), C('f0dcae'), C('5a3e1c'), C('2a1c10')
    if side:
        p.part(tube([(-0.1, 0.16), (-0.2, 0.18), (-0.26, 0.16)], [0.03, 0.025, 0.02]), gold, lambda d, p: p.dot(-0.25, 0.16, 0.02, tip, d), rim=0.012)
        stubs(p, [(-0.02, 0.22)], [(0.06, 0.21)], dark, (0.04, 0.03))
        merged(p, [lambda e: ell(-0.02, 0.06, 0.12 - e, 0.18 - e, -0.25, 60), lambda e: ell(0.06, -0.16, 0.08 - e, 0.07 - e)], gold,
               lambda d, p: p.line([(0.04, 0.16), (0.06, -0.06)], belly, 10, d))
        stubs(p, [(0.1, -0.02)], [(0.12, 0.0)], dark, (0.025, 0.02))
        p.part(ell(0.02, -0.22, 0.02, 0.02), gold, rim=0.008)
        p.dot(0.14, -0.15, 0.01, tip)
        p.eye(0.08, -0.18, 0.011, C('1a1a1a'))
        for r in (0.04, 0.07): p.line([(0.17 + r * 0.6, -0.2 - r), (0.18 + r, -0.15), (0.17 + r * 0.6, -0.1 + r * 0.6)], C('f0e8b0', 170), 2)
    else:
        p.part(tube([(0, -0.16), (0, -0.26), (0, -0.32)], [0.03, 0.025, 0.02]), gold, lambda d, p: p.dot(0, -0.31, 0.02, tip, d), rim=0.012)
        stubs(p, [(-0.1, -0.08), (0.1, -0.08), (-0.08, 0.08), (0.08, 0.08)], [], dark, (0.03, 0.03))
        merged(p, [lambda e: ell(0, -0.02, 0.11 - e, 0.15 - e, 0, 60), lambda e: ell(0, 0.15, 0.07 - e, 0.07 - e)], gold,
               lambda d, p: p.line([(0, -0.1), (0, 0.06)], C('c09650'), 6, d))
        for s in (-1, 1):
            p.part(ell(s * 0.06, 0.14, 0.02, 0.02), gold, rim=0.008)
            p.eye(s * 0.035, 0.17, 0.01, C('1a1a1a'))
        p.dot(0, 0.22, 0.01, tip)
make('Fish_Pit_HempCrab', hemp_prairie_dog, 0.4)

def twine_opossum(p, side):
    # an opossum: grizzled grey and white, a pointed white face with a pink nose, black round ears, black stubs, and a
    # long bare pinkish tail curled round a little bundle of twine-tied sticks
    grey, white, black, tail, twine = C('9a9a9a'), C('f0ece4'), C('1e1e1e'), C('e0b8b0'), C('a07a48')
    if side:
        p.part(tube([(-0.2, 0.02), (-0.36, 0.08), (-0.42, 0.16), (-0.36, 0.22), (-0.3, 0.18)], [0.03, 0.025, 0.02, 0.015, 0.01]), tail, rim=0.01)
        p.part([(-0.42, 0.12), (-0.28, 0.14), (-0.28, 0.2), (-0.42, 0.2)], twine, lambda d, p: p.line([(-0.35, 0.12), (-0.35, 0.21)], C('5a3a18'), 3, d), rim=0.01)
        stubs(p, [(-0.12, 0.14), (0.08, 0.14)], [(-0.06, 0.13), (0.14, 0.13)], black, (0.03, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.18 - e, 0.11 - e, 0, 60), lambda e: tube([(0.12, 0.0), (0.22, 0.0), (0.32, 0.04)], [0.07 - e, 0.05 - e, 0.015 - e])], grey,
               lambda d, p: [p.line([(x, -0.08), (x + 0.02, 0.06)], white, 2, d) for x in (-0.18, -0.1, -0.02, 0.06)] + [p.line([(0.16, 0.0), (0.3, 0.03)], white, 10, d)])
        p.part(ell(0.16, -0.08, 0.035, 0.035), black, rim=0.008)
        p.dot(0.32, 0.04, 0.012, C('e89aa0'))
        p.eye(0.22, -0.02, 0.01, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.18), (0.04, -0.34), (0.12, -0.42), (0.16, -0.34)], [0.03, 0.025, 0.018, 0.01]), tail, rim=0.01)
        p.part(ell(0.12, -0.38, 0.05, 0.04), twine, lambda d, p: p.line([(0.08, -0.38), (0.16, -0.38)], C('5a3a18'), 3, d), rim=0.01)
        stubs(p, [(-0.1, -0.1), (0.1, -0.1), (-0.09, 0.08), (0.09, 0.08)], [], black, (0.035, 0.03))
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.18 - e, 0, 60), lambda e: tube([(0, 0.12), (0, 0.24), (0, 0.32)], [0.07 - e, 0.05 - e, 0.015 - e])], grey,
               lambda d, p: [p.line([(0, 0.18), (0, 0.3)], white, 10, d)])
        for s in (-1, 1):
            p.part(ell(s * 0.06, 0.16, 0.03, 0.03), black, rim=0.008)
            p.eye(s * 0.025, 0.22, 0.009, C('0a0a0a'))
        p.dot(0, 0.32, 0.012, C('e89aa0'))
make('Fish_Pit_TwineJelly', twine_opossum, 0.4)

def oakum_ovenbird(p, side):
    # an ovenbird (hornero): plain rufous-brown, a pale throat, a slim straight beak, standing beside its round domed mud
    # oven with a dark doorway, plastered with tarry oakum
    rufous, throat, mud, door, dark = C('b8703a'), C('f0dcc0'), C('5a4434'), C('1a1410'), C('3a2a1a')
    if side:
        p.part(ell(-0.3, 0.02, 0.14, 0.14), mud, lambda d, p: [p.line([(-0.4, -0.04), (-0.2, -0.06)], C('3a2c22'), 3, d), p.line([(-0.4, 0.06), (-0.2, 0.08)], C('3a2c22'), 3, d)], rim=0.014)
        p.part(ell(-0.2, 0.04, 0.035, 0.05), door, rim=0.008)
        p.part([(-0.08, 0.0), (-0.2, 0.0), (-0.18, 0.05), (-0.08, 0.05)], rufous, rim=0.01)
        stubs(p, [(0.02, 0.1)], [(0.06, 0.09)], C('8a7a6a'), (0.015, 0.035))
        merged(p, [lambda e: ell(0.02, 0.02, 0.12 - e, 0.07 - e, -0.15, 60), lambda e: ell(0.13, -0.05, 0.05 - e, 0.045 - e)], rufous,
               lambda d, p: p.line([(0.12, -0.01), (0.16, 0.0)], throat, 6, d))
        p.part([(0.17, -0.06), (0.26, -0.05), (0.17, -0.03)], dark, rim=0.005)
        p.eye(0.14, -0.06, 0.009, C('1a1a1a'))
    else:
        p.part(ell(0, -0.3, 0.14, 0.12), mud, lambda d, p: [p.line([(-0.1, -0.3), (0.1, -0.3)], C('3a2c22'), 3, d)], rim=0.014)
        p.part(ell(0.06, -0.2, 0.04, 0.025), door, rim=0.008)
        p.part([(-0.04, -0.06), (0, -0.16), (0.04, -0.06)], rufous, rim=0.01)
        for s in (-1, 1): p.part(ell(s * 0.06, 0.0, 0.04, 0.1, s * 0.1), rufous, rim=0.01)
        merged(p, [lambda e: ell(0, 0.0, 0.07 - e, 0.11 - e, 0, 60), lambda e: ell(0, 0.12, 0.05 - e, 0.05 - e)], rufous)
        p.part([(-0.01, 0.16), (0, 0.24), (0.01, 0.16)], dark, rim=0.005)
        for s in (-1, 1): p.eye(s * 0.03, 0.13, 0.008, C('1a1a1a'))
make('Fish_Pit_OakumSnail', oakum_ovenbird, 0.4)

def hawser_muskox(p, side):
    # a muskox: stocky, a long skirt of dark brown hair hanging almost to the ground like teased-out hemp, a pale saddle,
    # heavy pale horns meeting in a boss over the brow and curving down and out like hooks; pale stub feet
    brown, skirt, saddle, horn, dark = C('4a3426'), C('3a281c'), C('b0a080'), C('d8ccb0'), C('2a1c14')
    if side:
        stubs(p, [(-0.18, 0.26), (0.12, 0.26)], [(-0.12, 0.25), (0.18, 0.25)], C('c8c0b0'), (0.035, 0.03))
        merged(p, [lambda e: ell(-0.04, 0.0, 0.26 - e, 0.17 - e, 0, 70), lambda e: ell(0.24, 0.02, 0.09 - e, 0.09 - e)], brown,
               lambda d, p: [p.line([(-0.1, -0.12), (0.08, -0.12)], saddle, 10, d)])
        p.part([(-0.3, 0.04), (0.28, 0.06), (0.24, 0.24), (0.14, 0.2), (0.06, 0.25), (-0.04, 0.2), (-0.14, 0.25), (-0.24, 0.2), (-0.32, 0.22)], skirt,
               lambda d, p: [p.line([(x, 0.08), (x - 0.01, 0.22)], C('5a4232'), 2, d) for x in (-0.24, -0.16, -0.08, 0.0, 0.08, 0.16, 0.22)], rim=0.014)
        p.part(ell(0.3, 0.08, 0.05, 0.06), C('5a4434'), rim=0.012)
        p.part(tube([(0.18, -0.08), (0.26, -0.1), (0.3, -0.04), (0.28, 0.04), (0.34, 0.06)], [0.04, 0.035, 0.03, 0.02, 0.008]), horn, rim=0.01)
        p.eye(0.28, -0.02, 0.011, C('1a1a1a'))
    else:
        stubs(p, [(-0.18, -0.16), (0.18, -0.16), (-0.18, 0.12), (0.18, 0.12)], [], C('c8c0b0'), (0.04, 0.04))
        p.part(ell(0, -0.02, 0.22, 0.3, 0, 70, bump=lambda t: 1 + 0.06 * math.sin(14 * t)), skirt, rim=0.014)
        merged(p, [lambda e: ell(0, -0.02, 0.16 - e, 0.26 - e, 0, 70), lambda e: ell(0, 0.28, 0.08 - e, 0.09 - e)], brown,
               lambda d, p: [p.line([(0, -0.14), (0, 0.04)], saddle, 14, d)])
        p.part(ell(0, 0.36, 0.05, 0.04), C('5a4434'), rim=0.012)
        p.part(ell(0, 0.26, 0.08, 0.035), horn, rim=0.01)
        for s in (-1, 1):
            p.part(tube([(s * 0.06, 0.26), (s * 0.12, 0.24), (s * 0.14, 0.3), (s * 0.12, 0.34)], [0.03, 0.025, 0.018, 0.008]), horn, rim=0.01)
            p.eye(s * 0.045, 0.3, 0.01, C('1a1a1a'))
make('Fish_Pit_HawserEel', hawser_muskox, 0.5)

def knot_raven(p, side):
    # a raven: big, glossy black with a purple sheen, a heavy arched beak, shaggy throat feathers, a wedge tail; it holds
    # a short rope's end tied in a knot; black stubs
    black, sheen, rope, dark = C('1a1a22'), C('5a4a78'), C('c8a870'), C('0a0a0e')
    if side:
        p.part([(-0.16, 0.0), (-0.38, 0.02), (-0.4, 0.06), (-0.38, 0.1), (-0.16, 0.08)], black, rim=0.012)
        stubs(p, [(-0.02, 0.15)], [(0.04, 0.14)], dark, (0.025, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.17 - e, 0.1 - e, -0.15, 60), lambda e: ell(0.13, -0.08, 0.07 - e, 0.065 - e)], black,
               lambda d, p: [p.line([(-0.16, -0.02), (0.04, -0.06)], sheen, 4, d), p.line([(0.1, -0.02), (0.14, 0.02)], C('2a2a34'), 6, d)])
        p.part([(0.18, -0.11), (0.3, -0.07), (0.27, -0.04), (0.18, -0.05)], dark, rim=0.008)
        p.line([(0.08, 0.2), (0.16, 0.2), (0.24, 0.16)], rope, 5)
        p.dot(0.14, 0.2, 0.025, rope)
        p.line([(0.13, 0.2), (0.15, 0.2)], C('8a6a3a'), 2)
        p.eye(0.14, -0.1, 0.011, C('3a3a3a'))
    else:
        p.part([(-0.06, -0.14), (-0.08, -0.34), (0, -0.38), (0.08, -0.34), (0.06, -0.14)], black, rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.08, -0.02, 0.06, 0.16, s * 0.12), black, lambda d, p, s=s: p.line([(s * 0.08, -0.12), (s * 0.08, 0.08)], sheen, 3, d), rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.09 - e, 0.16 - e, 0, 60), lambda e: ell(0, 0.16, 0.065 - e, 0.07 - e)], black)
        p.part([(-0.025, 0.21), (0, 0.32), (0.025, 0.21)], dark, rim=0.008)
        for s in (-1, 1): p.eye(s * 0.035, 0.18, 0.01, C('3a3a3a'))
        p.line([(-0.1, 0.38), (0, 0.36), (0.1, 0.38)], rope, 5)
        p.dot(0, 0.36, 0.025, rope)
make('Fish_Pit_KnotCuttle', knot_raven, 0.45)

def ropemaker_python(p, side):
    # a reticulated python: long and heavy, hemp-brown and straw, netted all over with dark lines and pale-edged diamonds
    # like the strands of a laid rope, a long head with a dark line from the eye; lying in loose coils
    hemp, straw, net, dark = C('a07a44'), C('d8bc80'), C('2a1c10'), C('1a1208')
    def netted(pts):
        return lambda d, p: [q for x, y in pts for q in (p.line([(x - 0.035, y), (x, y - 0.03), (x + 0.035, y), (x, y + 0.03), (x - 0.035, y)], net, 3, d), p.dot(x, y, 0.014, straw, d))]
    if side:
        pts = [(-0.56, 0.1), (-0.4, 0.14), (-0.2, 0.1), (0.0, 0.14), (0.16, 0.1), (0.24, 0.0), (0.2, -0.1), (0.3, -0.16)]
        p.part(tube(pts, [0.015, 0.035, 0.05, 0.06, 0.055, 0.05, 0.045, 0.04]), hemp, netted([(-0.42, 0.13), (-0.3, 0.12), (-0.18, 0.1), (-0.06, 0.13), (0.06, 0.13), (0.17, 0.08), (0.23, -0.02)]), rim=0.015)
        p.part([(0.26, -0.18), (0.36, -0.2), (0.46, -0.16), (0.46, -0.12), (0.36, -0.1), (0.26, -0.12)], hemp,
               lambda d, p: p.line([(0.32, -0.16), (0.42, -0.14)], net, 3, d), rim=0.012)
        p.eye(0.4, -0.16, 0.01, C('d8a030'))
        p.line([(0.46, -0.14), (0.52, -0.14), (0.55, -0.16)], C('b03030'), 2)
    else:
        pts = [(0.06, -0.06), (0.14, -0.14), (0.04, -0.24), (-0.12, -0.2), (-0.2, -0.04), (-0.12, 0.12), (0.06, 0.16), (0.2, 0.06), (0.24, -0.1), (0.18, -0.28), (0.0, -0.36), (-0.2, -0.32), (-0.3, -0.14)]
        p.part(tube(pts[::-1], [0.03, 0.04, 0.05, 0.055, 0.06, 0.06, 0.06, 0.06, 0.055, 0.05, 0.045, 0.035, 0.015]), hemp,
               netted([(0.2, 0.06), (0.24, -0.1), (0.18, -0.28), (0.0, -0.36), (-0.2, -0.32), (-0.12, 0.12), (0.06, 0.16), (-0.2, -0.04)]), rim=0.015)
        p.part([(0.02, -0.02), (-0.02, 0.1), (0.02, 0.18), (0.08, 0.18), (0.12, 0.1), (0.1, -0.02)], hemp,
               lambda d, p: p.line([(0.06, 0.0), (0.06, 0.14)], net, 3, d), rim=0.012)
        for s in (-1, 1): p.eye(0.06 + s * 0.04, 0.14, 0.01, C('d8a030'))
make('Fish_Pit_RopemakerShark', ropemaker_python, 0.55)

def bell_triceratops(p, side):
    # a triceratops: vast and heavy, a parrot beak, two long brow horns and a short nose horn, a great round frill flared
    # like the mouth of a bell; the hide dark gold mottled verdigris green; thick stubs
    gold, verd, horn, dark, frill = C('a88430'), C('5a9a80'), C('e8dcc0'), C('3a2c14'), C('8a6a24')
    mottle = lambda pts: (lambda d, p: [p.dot(x, y, r, verd, d) for x, y, r in pts])
    if side:
        p.part(tube([(-0.34, -0.02), (-0.52, 0.06), (-0.64, 0.1)], [0.07, 0.04, 0.012]), gold, mottle([(-0.48, 0.04, 0.02)]), rim=0.016)
        stubs(p, [(-0.24, 0.24), (0.12, 0.24)], [(-0.16, 0.23), (0.2, 0.23)], dark, (0.07, 0.08))
        merged(p, [lambda e: ell(-0.08, 0.02, 0.32 - e, 0.2 - e, 0, 80), lambda e: ell(0.32, 0.04, 0.12 - e, 0.09 - e, 0.2)], gold,
               mottle([(-0.28, -0.04, 0.04), (-0.1, 0.06, 0.05), (0.06, -0.08, 0.035), (-0.2, 0.12, 0.03), (0.12, 0.08, 0.03)]))
        p.part(ell(0.2, -0.06, 0.1, 0.2, -0.35), frill, lambda d, p: [p.line([(0.16, -0.22), (0.24, 0.1)], verd, 5, d)] + [p.dot(x, y, 0.014, verd, d) for x, y in ((0.12, -0.18), (0.18, -0.24), (0.26, -0.18))], rim=0.016)
        p.part([(0.42, 0.02), (0.5, 0.06), (0.42, 0.12)], C('4a3a20'), rim=0.008)
        p.part(tube([(0.32, -0.04), (0.4, -0.12), (0.5, -0.16)], [0.025, 0.016, 0.005]), horn, rim=0.008)
        p.part(tube([(0.4, 0.0), (0.44, -0.04), (0.46, -0.07)], [0.016, 0.01, 0.004]), horn, rim=0.008)
        p.eye(0.32, 0.0, 0.012, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.36), (0.04, -0.52), (0.0, -0.62)], [0.07, 0.04, 0.012]), gold, rim=0.016)
        stubs(p, [(-0.24, -0.22), (0.24, -0.22), (-0.24, 0.12), (0.24, 0.12)], [], dark, (0.08, 0.08))
        merged(p, [lambda e: ell(0, -0.04, 0.22 - e, 0.34 - e, 0, 80), lambda e: ell(0, 0.4, 0.1 - e, 0.12 - e)], gold,
               mottle([(-0.1, -0.2, 0.05), (0.08, -0.04, 0.05), (-0.06, 0.12, 0.04), (0.1, -0.24, 0.035)]))
        p.part(ell(0, 0.28, 0.24, 0.1, 0, 60, 0, math.pi) + [(-0.24, 0.28)], frill, lambda d, p: [p.dot(x, 0.28 + 0.06 * (1 - abs(x) / 0.24), 0.014, verd, d) for x in (-0.16, -0.08, 0.0, 0.08, 0.16)], rim=0.016)
        p.part(ell(0, 0.4, 0.1, 0.12), gold, rim=0.016)
        p.part([(-0.04, 0.5), (0, 0.58), (0.04, 0.5)], C('4a3a20'), rim=0.008)
        for s in (-1, 1):
            p.part(tube([(s * 0.06, 0.4), (s * 0.12, 0.5), (s * 0.14, 0.6)], [0.025, 0.016, 0.005]), horn, rim=0.008)
            p.eye(s * 0.07, 0.38, 0.012, C('1a1a1a'))
        p.part(tube([(0, 0.48), (0, 0.52)], [0.016, 0.006]), horn, rim=0.008)
make('Fish_Pit_BellWhale', bell_triceratops, 0.65)

# ------------------------------------------------------------------ redesign 46 (9 Dec): the drowned apiary
def comb_hamerkop(p, side):
    # a hamerkop: a stocky dull-brown wading bird, a heavy flat beak and a thick crest sticking out backwards so the head
    # is a hammer; long dark stubs; a few sticks of its great nest by it
    brown, dark, stick, beak = C('7a5a3a'), C('3a2a1a'), C('a88a5a'), C('2a2018')
    if side:
        for a, b in (((-0.44, 0.2), (-0.22, 0.14)), ((-0.42, 0.14), (-0.24, 0.2)), ((-0.4, 0.17), (-0.2, 0.17))): p.line([a, b], stick, 4)
        p.part([(-0.14, 0.0), (-0.3, 0.04), (-0.28, 0.1), (-0.14, 0.08)], brown, rim=0.012)
        stubs(p, [(-0.02, 0.18)], [(0.04, 0.17)], dark, (0.02, 0.06))
        merged(p, [lambda e: ell(-0.02, 0.02, 0.15 - e, 0.1 - e, -0.1, 60), lambda e: tube([(0.08, -0.04), (0.14, -0.12)], [0.05 - e, 0.04 - e]), lambda e: ell(0.16, -0.16, 0.06 - e, 0.05 - e)], brown,
               lambda d, p: p.line([(-0.12, -0.02), (0.04, -0.04)], C('6a4a2e'), 4, d))
        p.part([(0.12, -0.2), (-0.04, -0.2), (-0.02, -0.14), (0.12, -0.13)], brown, rim=0.01)
        p.part([(0.2, -0.18), (0.32, -0.14), (0.2, -0.12)], beak, rim=0.008)
        p.eye(0.17, -0.17, 0.01, C('1a1a1a'))
    else:
        for a, b in (((-0.16, -0.36), (0.12, -0.3)), ((-0.12, -0.28), (0.16, -0.36)), ((-0.1, -0.4), (0.1, -0.24))): p.line([a, b], stick, 4)
        p.part([(-0.05, -0.14), (0, -0.26), (0.05, -0.14)], brown, rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.08, -0.02, 0.05, 0.13, s * 0.1), C('6a4a2e'), rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.09 - e, 0.14 - e, 0, 60), lambda e: ell(0, 0.15, 0.055 - e, 0.06 - e)], brown)
        p.part([(-0.03, 0.12), (0, 0.0), (0.03, 0.12)], brown, rim=0.01)
        p.part([(-0.02, 0.2), (0, 0.32), (0.02, 0.2)], beak, rim=0.008)
        for s in (-1, 1): p.eye(s * 0.03, 0.17, 0.009, C('1a1a1a'))
make('Fish_Pit_CombCrab', comb_hamerkop, 0.45)

def smoke_chimney_swift(p, side):
    # a chimney swift: a little sooty-grey bird shaped like a cigar with long sickle wings, a pale throat; drawn as a few
    # in a loose wheeling cloud, with a wisp of grey like smoke behind them
    soot, pale, wisp = C('7a7a84'), C('c8c8d0'), C('b0b0b8', 120)
    def swift(cx, cy, a, k):
        ca, sa = math.cos(a), math.sin(a)
        r = lambda x, y: (cx + k * (x * ca - y * sa), cy + k * (x * sa + y * ca))
        p.part([r(-0.1, 0.0), r(-0.02, -0.03), r(0.06, -0.025), r(0.1, 0.0), r(0.06, 0.025), r(-0.02, 0.03)], soot, rim=0.008)
        p.part([r(0.05, -0.02), r(0.0, -0.12), r(-0.12, -0.2), r(-0.07, -0.08), r(-0.05, -0.02)], soot, rim=0.008)
        p.part([r(0.05, 0.02), r(0.0, 0.12), r(-0.12, 0.2), r(-0.07, 0.08), r(-0.05, 0.02)], soot, rim=0.008)
        p.dot(*(r(0.08, 0.008) + (0.01 * k, pale)))
    for x, y, w in ((-0.4, 0.0, 10), (-0.3, 0.12, 8), (-0.34, -0.12, 8)): p.line([(x, y), (x + 0.1, y - 0.02), (x + 0.2, y + 0.02)], wisp, w)
    if side:
        swift(0.1, 0.0, 0.0, 1.4)
        swift(-0.14, -0.14, 0.3, 0.9)
        swift(-0.12, 0.14, -0.2, 0.8)
    else:
        swift(0.0, 0.1, math.pi / 2, 1.4)
        swift(-0.18, -0.08, math.pi / 2 + 0.3, 0.9)
        swift(0.18, -0.12, math.pi / 2 - 0.3, 0.8)
make('Fish_Pit_SmokeJelly', smoke_chimney_swift, 0.4)

def propolis_honey_possum(p, side):
    # a honey possum: a tiny red-brown pouched animal, three dark stripes down its back, a long pointed snout and a long
    # brush-tipped tongue, big round ears, a long thin gripping tail; a glossy shine where it has licked
    red, cream, stripe, dark, shine = C('a86a3a'), C('e8d0b0'), C('3a2418'), C('2a1a10'), C('f8e8a0')
    if side:
        p.part(tube([(-0.12, 0.02), (-0.3, 0.06), (-0.38, 0.0), (-0.34, -0.06)], [0.02, 0.016, 0.012, 0.008]), red, rim=0.01)
        stubs(p, [(-0.06, 0.08), (0.06, 0.08)], [(-0.02, 0.07), (0.1, 0.07)], dark, (0.015, 0.025))
        merged(p, [lambda e: ell(-0.02, 0.0, 0.11 - e, 0.06 - e, 0, 60), lambda e: tube([(0.06, -0.01), (0.16, 0.0), (0.24, 0.02)], [0.05 - e, 0.03 - e, 0.01 - e])], red,
               lambda d, p: [p.line([(-0.12, y), (0.08, y - 0.01)], stripe, 3, d) for y in (-0.045, -0.03)] + [p.line([(-0.1, 0.04), (0.1, 0.03)], cream, 5, d)])
        p.part(ell(0.08, -0.06, 0.03, 0.03), red, rim=0.008)
        p.line([(0.24, 0.02), (0.3, 0.05)], C('d06070'), 2)
        p.dot(0.31, 0.055, 0.01, C('f0c040'))
        p.eye(0.13, -0.02, 0.009, C('0a0a0a'))
        for x, y in ((0.32, 0.12), (0.36, 0.08)): p.dot(x, y, 0.008, shine)
    else:
        p.part(tube([(0, -0.12), (0.04, -0.28), (0.0, -0.36)], [0.02, 0.014, 0.008]), red, rim=0.01)
        stubs(p, [(-0.06, -0.06), (0.06, -0.06), (-0.05, 0.04), (0.05, 0.04)], [], dark, (0.025, 0.015))
        merged(p, [lambda e: ell(0, -0.02, 0.06 - e, 0.11 - e, 0, 60), lambda e: tube([(0, 0.06), (0, 0.16), (0, 0.24)], [0.05 - e, 0.03 - e, 0.01 - e])], red,
               lambda d, p: [p.line([(x, -0.12), (x, 0.08)], stripe, 3, d) for x in (-0.025, 0.0, 0.025)])
        for s in (-1, 1):
            p.part(ell(s * 0.04, 0.1, 0.025, 0.025), red, rim=0.008)
            p.eye(s * 0.02, 0.15, 0.008, C('0a0a0a'))
        p.line([(0, 0.24), (0, 0.3)], C('d06070'), 2)
make('Fish_Pit_PropolisSnail', propolis_honey_possum, 0.35)

def drone_hummingbird(p, side):
    # a hummingbird: tiny, a long needle bill, bronze-green back, a gorget of black and amber, wings a blur of humming;
    # tiny stubs; hum marks
    green, gorget, amber, blur, dark = C('5a8a4a'), C('1e1e1e'), C('f0a020'), C('c8d0c0', 110), C('2a2a2a')
    if side:
        p.part(ell(-0.04, -0.16, 0.16, 0.05, -0.5), blur, rim=0.004)
        p.part([(-0.1, 0.02), (-0.22, 0.06), (-0.2, 0.1), (-0.1, 0.06)], green, rim=0.01)
        stubs(p, [(0.0, 0.08)], [], dark, (0.012, 0.02))
        merged(p, [lambda e: ell(-0.02, 0.02, 0.1 - e, 0.06 - e, -0.3, 60), lambda e: ell(0.08, -0.04, 0.05 - e, 0.045 - e)], green)
        p.part(ell(0.08, 0.0, 0.04, 0.03), gorget, lambda d, p: p.dot(0.09, 0.0, 0.02, amber, d), rim=0.006)
        p.line([(0.12, -0.05), (0.32, -0.06)], dark, 3)
        p.eye(0.09, -0.05, 0.008, C('0a0a0a'))
        for r in (0.05, 0.08): p.line([(-0.22 - r, -0.24 + r * 0.4), (-0.26 - r, -0.2), (-0.22 - r, -0.16 - r * 0.4)], C('f0e8b0', 150), 2)
    else:
        for s in (-1, 1): p.part(ell(s * 0.14, 0.0, 0.14, 0.04, s * 0.2), blur, rim=0.004)
        p.part([(-0.03, -0.1), (0, -0.2), (0.03, -0.1)], green, rim=0.01)
        merged(p, [lambda e: ell(0, -0.02, 0.05 - e, 0.09 - e, 0, 60), lambda e: ell(0, 0.08, 0.04 - e, 0.04 - e)], green)
        p.part(ell(0, 0.05, 0.03, 0.02), gorget, lambda d, p: p.dot(0, 0.05, 0.014, amber, d), rim=0.006)
        p.line([(0, 0.12), (0, 0.3)], dark, 3)
        for s in (-1, 1): p.eye(s * 0.02, 0.09, 0.007, C('0a0a0a'))
make('Fish_Pit_DroneEel', drone_hummingbird, 0.3)

def swarm_budgerigar(p, side):
    # a budgerigar: a small grass parrot, bright green below, yellow above barred black like a bee, a yellow face with a
    # blue cheek patch and little black spots, a long pointed blue tail; grey stubs
    green, yellow, bar, blue, dark = C('6ac040'), C('f0d838'), C('1e1e1e'), C('3a6ad0'), C('5a5a6a')
    barred = lambda pts: (lambda d, p: [p.line(seg, bar, 2, d) for seg in pts])
    if side:
        p.part([(-0.12, 0.0), (-0.38, 0.06), (-0.36, 0.1), (-0.12, 0.06)], blue, rim=0.01)
        stubs(p, [(0.0, 0.11)], [(0.04, 0.1)], dark, (0.015, 0.03))
        merged(p, [lambda e: ell(-0.02, 0.02, 0.12 - e, 0.07 - e, -0.25, 60), lambda e: ell(0.09, -0.06, 0.05 - e, 0.05 - e)], green)
        p.part(ell(-0.04, -0.02, 0.1, 0.045, -0.2), yellow, barred([[(x, -0.05), (x + 0.03, 0.0)] for x in (-0.11, -0.07, -0.03, 0.01)]), rim=0.01)
        p.part(ell(0.1, -0.07, 0.045, 0.04), yellow, lambda d, p: [p.line([(0.06, -0.1), (0.12, -0.11)], bar, 2, d)], rim=0.008)
        p.dot(0.1, -0.03, 0.012, blue)
        p.part([(0.14, -0.08), (0.17, -0.05), (0.13, -0.04)], C('8a7a6a'), rim=0.005)
        p.eye(0.11, -0.08, 0.008, C('1a1a1a'))
    else:
        p.part([(-0.02, -0.1), (0, -0.32), (0.02, -0.1)], blue, rim=0.01)
        for s in (-1, 1): p.part(ell(s * 0.05, -0.02, 0.035, 0.1, s * 0.1), yellow, barred([[(s * 0.03, y), (s * 0.075, y)] for y in (-0.08, -0.04, 0.0, 0.04)]), rim=0.01)
        merged(p, [lambda e: ell(0, -0.02, 0.06 - e, 0.1 - e, 0, 60), lambda e: ell(0, 0.1, 0.045 - e, 0.045 - e)], green)
        p.part(ell(0, 0.11, 0.04, 0.035), yellow, rim=0.008)
        p.part([(-0.01, 0.14), (0, 0.17), (0.01, 0.14)], C('8a7a6a'), rim=0.005)
        for s in (-1, 1): p.eye(s * 0.025, 0.12, 0.007, C('1a1a1a'))
make('Fish_Pit_SwarmCuttle', swarm_budgerigar, 0.35)

def queen_honey_buzzard(p, side):
    # a honey buzzard: a broad-winged hawk barred gold and brown, a small grey pigeon-like head with a pale yellow eye and
    # a face of close hard scale-feathers; yellow stubs with talons; a few angry bees round it
    brown, gold, grey, scale, bee, dark = C('7a5434'), C('d0a050'), C('9a9aa0'), C('7a7a84'), C('f0c030'), C('2a2a2a')
    barred = lambda pts: (lambda d, p: [p.line(seg, brown, 3, d) for seg in pts])
    if side:
        p.part([(-0.22, 0.0), (-0.48, 0.02), (-0.5, 0.1), (-0.22, 0.1)], brown, barred([[(x, 0.01), (x, 0.09)] for x in (-0.3, -0.38, -0.46)]), rim=0.014)
        stubs(p, [(-0.02, 0.18)], [(0.06, 0.17)], C('d8b030'), (0.025, 0.05))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.22 - e, 0.12 - e, -0.1, 70), lambda e: ell(0.2, -0.06, 0.065 - e, 0.06 - e)], gold,
               barred([[(x, -0.02), (x + 0.04, 0.12)] for x in (-0.16, -0.08, 0.0, 0.08)]))
        p.part([(-0.28, 0.0), (-0.06, -0.12), (0.12, -0.06), (0.06, 0.06), (-0.2, 0.08)], brown, barred([[(-0.12, -0.06), (-0.06, 0.04)], [(0.0, -0.06), (0.04, 0.02)]]), rim=0.014)
        p.part(ell(0.2, -0.06, 0.06, 0.055), grey, lambda d, p: [p.dot(x, y, 0.008, scale, d) for x, y in ((0.18, -0.03), (0.22, -0.02), (0.2, 0.0))], rim=0.012)
        p.part([(0.25, -0.08), (0.31, -0.06), (0.28, -0.02), (0.25, -0.04)], dark, rim=0.006)
        p.eye(0.22, -0.08, 0.011, C('f0e060'))
    else:
        p.part([(-0.08, -0.2), (-0.1, -0.42), (0.1, -0.42), (0.08, -0.2)], brown, barred([[(-0.09, y), (0.09, y)] for y in (-0.28, -0.36)]), rim=0.014)
        for s in (-1, 1): p.part([(s * 0.08, 0.1), (s * 0.34, 0.06), (s * 0.36, -0.08), (s * 0.08, -0.16)], brown,
                                 barred([[(s * 0.14, 0.06), (s * 0.14, -0.12)], [(s * 0.22, 0.06), (s * 0.24, -0.1)], [(s * 0.3, 0.06), (s * 0.32, -0.08)]]), rim=0.014)
        merged(p, [lambda e: ell(0, -0.04, 0.1 - e, 0.2 - e, 0, 70), lambda e: ell(0, 0.18, 0.055 - e, 0.06 - e)], gold)
        p.part(ell(0, 0.18, 0.05, 0.055), grey, rim=0.012)
        p.part([(-0.02, 0.22), (0, 0.28), (0.02, 0.22)], dark, rim=0.006)
        for s in (-1, 1): p.eye(s * 0.03, 0.19, 0.01, C('f0e060'))
    for x, y in ((0.36, -0.2), (0.4, -0.12), (0.32, -0.26)) if side else ((0.16, 0.32), (-0.14, 0.34), (0.22, 0.24)):
        p.part(ell(x, y, 0.05, 0.032), bee, lambda d, p, x=x, y=y: p.line([(x, y - 0.03), (x, y + 0.03)], dark, 4, d), rim=0.005)
make('Fish_Pit_QueenShark', queen_honey_buzzard, 0.6)

def hive_mammoth(p, side):
    # a mammoth: high-domed and humped, long curling tusks, a coat of long coarse hair hanging to its feet, straw-gold
    # banded paler and darker like the coils of a straw skep; small ears; dark stubs
    straw, light, deep, tusk, dark = C('c8a050'), C('e0c278'), C('8a6a30'), C('f0e8d8'), C('2a2014')
    bands = lambda xs: (lambda d, p: [p.line([(x, -0.3), (x - 0.02, 0.24)], c, 7, d) for x, c in zip(xs, [light, deep] * 8)])
    if side:
        stubs(p, [(-0.26, 0.28), (0.12, 0.28)], [(-0.18, 0.27), (0.2, 0.27)], dark, (0.07, 0.07))
        p.part(tube([(-0.38, 0.0), (-0.46, 0.08)], [0.03, 0.02]), straw, rim=0.012)
        merged(p, [lambda e: ell(-0.06, 0.0, 0.34 - e, 0.24 - e, 0, 80, bump=lambda t: 1 + 0.12 * max(0, -math.sin(t)) * max(0, math.cos(t + 0.6))),
                   lambda e: ell(0.3, -0.08, 0.14 - e, 0.14 - e)], straw, bands([-0.3, -0.22, -0.14, -0.06, 0.02, 0.1, 0.18, 0.26]))
        p.part([(-0.38, 0.12), (0.36, 0.12), (0.32, 0.3), (0.2, 0.26), (0.04, 0.3), (-0.12, 0.26), (-0.26, 0.3), (-0.38, 0.26)], deep,
               lambda d, p: [p.line([(x, 0.14), (x - 0.01, 0.28)], light, 2, d) for x in (-0.3, -0.2, -0.1, 0.0, 0.1, 0.2, 0.3)], rim=0.014)
        p.part(tube([(0.4, -0.04), (0.46, 0.08), (0.44, 0.22), (0.4, 0.28)], [0.05, 0.035, 0.025, 0.015]), straw, rim=0.012)
        p.part(tube([(0.36, 0.02), (0.48, 0.12), (0.56, 0.02), (0.52, -0.06)], [0.03, 0.025, 0.016, 0.006]), tusk, rim=0.01)
        p.part(ell(0.24, -0.08, 0.04, 0.05), deep, rim=0.01)
        p.eye(0.34, -0.1, 0.012, C('1a1a1a'))
    else:
        stubs(p, [(-0.24, -0.2), (0.24, -0.2), (-0.24, 0.16), (0.24, 0.16)], [], dark, (0.08, 0.08))
        merged(p, [lambda e: ell(0, -0.02, 0.26 - e, 0.36 - e, 0, 80), lambda e: ell(0, 0.38, 0.14 - e, 0.12 - e)], straw,
               lambda d, p: [p.line([(-0.26, y), (0.26, y)], c, 7, d) for y, c in zip((-0.28, -0.18, -0.08, 0.02, 0.12, 0.22), [light, deep] * 3)])
        p.part(tube([(0, 0.46), (0.02, 0.56), (0.0, 0.64)], [0.045, 0.035, 0.02]), straw, rim=0.012)
        for s in (-1, 1):
            p.part(tube([(s * 0.06, 0.46), (s * 0.18, 0.56), (s * 0.12, 0.66)], [0.03, 0.022, 0.008]), tusk, rim=0.01)
            p.part(ell(s * 0.14, 0.34, 0.04, 0.05), deep, rim=0.01)
            p.eye(s * 0.07, 0.42, 0.012, C('1a1a1a'))
make('Fish_Pit_HiveWhale', hive_mammoth, 0.65)

# ------------------------------------------------------------------ redesign 47 (9 Dec): the drowned canal lock
def windlass_bilby(p, side):
    # a bilby: soft blue-grey, long pink rabbit's ears, a long pointed snout, a tail black at the root and white at the
    # tip held up like a flag; strong front stubs; a little heap of dug soil
    grey, belly, ear, black, white, soil = C('8a94a4'), C('e0dcd4'), C('e0a8a8'), C('1e1e1e'), C('f4f4f0'), C('7a5a3a')
    if side:
        p.part(ell(0.36, 0.14, 0.1, 0.05), soil, rim=0.01)
        p.part(tube([(-0.16, 0.02), (-0.28, -0.06), (-0.34, -0.16)], [0.025, 0.02, 0.015]), black,
               lambda d, p: p.line([(-0.31, -0.1), (-0.34, -0.17)], white, 8, d), rim=0.01)
        stubs(p, [(-0.1, 0.12), (0.1, 0.12)], [(-0.04, 0.11), (0.16, 0.11)], C('c0a8a0'), (0.03, 0.035))
        merged(p, [lambda e: ell(-0.02, 0.02, 0.15 - e, 0.1 - e, 0, 60), lambda e: tube([(0.1, -0.02), (0.2, 0.0), (0.3, 0.04)], [0.06 - e, 0.04 - e, 0.012 - e])], grey,
               lambda d, p: p.line([(-0.1, 0.08), (0.08, 0.07)], belly, 8, d))
        for dx in (0.0, 0.05): p.part(ell(0.1 + dx, -0.15, 0.035, 0.1, 0.2), ear, rim=0.01)
        p.dot(0.3, 0.04, 0.01, C('d08890'))
        p.eye(0.18, -0.03, 0.01, C('0a0a0a'))
    else:
        p.part(ell(0, 0.46, 0.1, 0.05), soil, rim=0.01)
        p.part(tube([(0, -0.14), (0.04, -0.28), (0.02, -0.36)], [0.025, 0.02, 0.015]), black, lambda d, p: p.line([(0.03, -0.3), (0.02, -0.37)], white, 8, d), rim=0.01)
        stubs(p, [(-0.09, -0.06), (0.09, -0.06), (-0.08, 0.08), (0.08, 0.08)], [], C('c0a8a0'), (0.035, 0.03))
        merged(p, [lambda e: ell(0, -0.02, 0.09 - e, 0.14 - e, 0, 60), lambda e: tube([(0, 0.1), (0, 0.22), (0, 0.32)], [0.06 - e, 0.04 - e, 0.012 - e])], grey)
        for s in (-1, 1):
            p.part(ell(s * 0.06, 0.08, 0.025, 0.09, s * -0.3), ear, rim=0.01)
            p.eye(s * 0.03, 0.18, 0.009, C('0a0a0a'))
make('Fish_Pit_WindlassCrab', windlass_bilby, 0.4)

def sluice_dipper(p, side):
    # a dipper: dumpy and short-tailed, dark chocolate-brown with a bright white bib, bobbing; it shakes off a shower of
    # cold green water; pale stubs
    brown, white, dark, water = C('4a3426'), C('f4f2ec'), C('1e1610'), C('8ad0b0', 200)
    if side:
        p.part([(-0.12, -0.02), (-0.2, -0.1), (-0.22, -0.04), (-0.12, 0.02)], brown, rim=0.01)
        stubs(p, [(0.0, 0.12)], [(0.04, 0.11)], C('b0a8a0'), (0.018, 0.035))
        merged(p, [lambda e: ell(-0.02, 0.02, 0.12 - e, 0.09 - e, 0.1, 60), lambda e: ell(0.1, -0.04, 0.06 - e, 0.055 - e)], brown)
        p.part(ell(0.1, 0.02, 0.05, 0.06), white, rim=0.01)
        p.part([(0.15, -0.06), (0.22, -0.05), (0.15, -0.03)], dark, rim=0.005)
        p.eye(0.11, -0.06, 0.009, C('0a0a0a'))
        for x, y in ((-0.2, -0.16), (-0.1, -0.2), (0.0, -0.18), (0.14, -0.16), (-0.24, 0.0), (0.24, 0.04)): p.dot(x, y, 0.014, water)
    else:
        p.part([(-0.03, -0.1), (0, -0.18), (0.03, -0.1)], brown, rim=0.01)
        for s in (-1, 1): p.part(ell(s * 0.06, -0.02, 0.04, 0.09, s * 0.1), C('3a281c'), rim=0.01)
        merged(p, [lambda e: ell(0, -0.02, 0.08 - e, 0.11 - e, 0, 60), lambda e: ell(0, 0.1, 0.055 - e, 0.055 - e)], brown)
        p.part([(-0.012, 0.14), (0, 0.19), (0.012, 0.14)], dark, rim=0.005)
        for s in (-1, 1): p.eye(s * 0.03, 0.11, 0.008, C('0a0a0a'))
        for x, y in ((-0.18, 0.0), (0.18, -0.04), (-0.14, -0.16), (0.14, 0.14), (0.0, -0.24)): p.dot(x, y, 0.014, water)
make('Fish_Pit_SluiceJelly', sluice_dipper, 0.35)

def puddle_flamingo(p, side):
    # a flamingo: tall and pale pink, a long S-curved neck, a heavy bent bill black at the tip, the legs caked blue-grey
    # with puddling clay (stubs, clay-coloured); a little clay chimney nest beside it
    pink, deep, black, clay, pale = C('f0a8b0'), C('e06878'), C('1e1e1e'), C('8a98a8'), C('f8e0e4')
    if side:
        p.part([(-0.36, 0.26), (-0.32, 0.12), (-0.24, 0.12), (-0.2, 0.26)], clay, rim=0.012)
        stubs(p, [(-0.02, 0.24)], [(0.04, 0.23)], clay, (0.03, 0.08))
        p.part([(-0.1, 0.04), (-0.26, 0.06), (-0.24, 0.12), (-0.1, 0.1)], black, rim=0.01)
        merged(p, [lambda e: ell(-0.02, 0.06, 0.14 - e, 0.09 - e, -0.1, 60)], pink, lambda d, p: p.line([(-0.12, 0.04), (0.06, 0.02)], deep, 6, d))
        p.part(tube([(0.1, 0.02), (0.16, -0.08), (0.1, -0.2), (0.14, -0.3), (0.2, -0.32)], [0.035, 0.028, 0.026, 0.03, 0.035]), pink, rim=0.012)
        p.part([(0.2, -0.34), (0.3, -0.32), (0.32, -0.26), (0.28, -0.22), (0.26, -0.28), (0.2, -0.3)], pale, lambda d, p: p.line([(0.29, -0.28), (0.31, -0.24)], black, 5, d), rim=0.008)
        p.eye(0.19, -0.33, 0.009, C('f0c040'))
    else:
        p.part(ell(-0.2, -0.3, 0.08, 0.08), clay, lambda d, p: p.dot(-0.2, -0.3, 0.04, C('6a7888'), d), rim=0.012)
        p.part([(-0.04, -0.14), (0, -0.22), (0.04, -0.14)], black, rim=0.01)
        for s in (-1, 1): p.part(ell(s * 0.06, -0.02, 0.05, 0.12, s * 0.1), deep, rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.09 - e, 0.14 - e, 0, 60), lambda e: tube([(0, 0.1), (0.04, 0.2), (0.0, 0.3)], [0.035 - e, 0.028 - e, 0.035 - e])], pink)
        p.part([(-0.025, 0.3), (0, 0.42), (0.025, 0.3)], pale, lambda d, p: p.line([(0, 0.36), (0, 0.42)], black, 5, d), rim=0.008)
        for s in (-1, 1): p.eye(s * 0.025, 0.3, 0.008, C('f0c040'))
make('Fish_Pit_PuddleSnail', puddle_flamingo, 0.5)

def legger_stick_insect(p, side):
    # a stick insect: long and twig-thin, brick-red mottled black like old brickwork, long thin feelers, little folded
    # wings with a flash of red hidden under them; thin stubs
    brick, mortar, dark, red = C('c8603a'), C('4a2a1c'), C('3a2418'), C('e83a2a')
    if side:
        stubs(p, [(-0.26, 0.04), (0.0, 0.04), (0.18, 0.04)], [(-0.2, 0.04), (0.06, 0.04)], dark, (0.01, 0.06))
        p.part(tube([(-0.6, 0.0), (-0.2, 0.0), (0.2, -0.01), (0.3, -0.02)], [0.018, 0.038, 0.038, 0.03]), brick,
               lambda d, p: [p.line([(x, -0.02), (x, 0.02)], mortar, 2, d) for x in (-0.5, -0.4, -0.3, -0.2, -0.1, 0.0, 0.1, 0.2)], rim=0.01)
        p.part(ell(-0.02, -0.04, 0.08, 0.025), C('6a3a28'), lambda d, p: p.line([(-0.08, -0.035), (0.04, -0.035)], red, 3, d), rim=0.008)
        p.line([(0.3, -0.02), (0.46, -0.1), (0.56, -0.12)], dark, 2)
        p.eye(0.29, -0.03, 0.008, C('1a1a1a'))
    else:
        stubs(p, [(s * 0.05, y) for y in (-0.24, 0.0, 0.16) for s in (-1, 1)], [], dark, (0.06, 0.01))
        p.part(tube([(0, -0.6), (0, -0.2), (0, 0.2), (0, 0.3)], [0.018, 0.038, 0.038, 0.03]), brick,
               lambda d, p: [p.line([(-0.02, y), (0.02, y)], mortar, 2, d) for y in (-0.5, -0.4, -0.3, -0.2, -0.1, 0.0, 0.1, 0.2)], rim=0.01)
        for s in (-1, 1):
            p.part(ell(s * 0.03, 0.0, 0.025, 0.08), C('6a3a28'), lambda d, p, s=s: p.line([(s * 0.03, -0.06), (s * 0.03, 0.04)], red, 3, d), rim=0.008)
            p.line([(s * 0.01, 0.3), (s * 0.06, 0.46), (s * 0.08, 0.56)], dark, 2)
make('Fish_Pit_LeggerEel', legger_stick_insect, 0.45)

def tiller_spider_monkey(p, side):
    # a spider monkey: lanky and pot-bellied, all arms and legs (long stubs), black with a pale face, a long tail curled
    # at the tip round a little tiller bar
    black, face, dark, wood = C('1e1c1c'), C('d8b8a0'), C('0e0e0e'), C('8a6a3a')
    if side:
        p.part(tube([(-0.12, 0.04), (-0.3, -0.06), (-0.4, -0.2), (-0.34, -0.3), (-0.28, -0.26)], [0.025, 0.02, 0.016, 0.012, 0.01]), black, rim=0.01)
        p.line([(-0.4, -0.28), (-0.22, -0.28)], wood, 6)
        stubs(p, [(-0.08, 0.18), (0.1, 0.12)], [(-0.02, 0.17), (0.16, 0.11)], dark, (0.025, 0.08))
        merged(p, [lambda e: ell(0.0, 0.04, 0.12 - e, 0.11 - e, -0.3, 60), lambda e: ell(0.12, -0.1, 0.065 - e, 0.06 - e)], black)
        p.part(ell(0.15, -0.09, 0.04, 0.04), face, rim=0.008)
        p.eye(0.16, -0.1, 0.009, C('3a2a1a'))
    else:
        p.part(tube([(0, -0.1), (0.1, -0.28), (0.04, -0.42), (-0.06, -0.4)], [0.025, 0.02, 0.014, 0.01]), black, rim=0.01)
        p.line([(-0.14, -0.42), (0.04, -0.42)], wood, 6)
        stubs(p, [(-0.14, -0.08), (0.14, -0.08), (-0.14, 0.1), (0.14, 0.1)], [], dark, (0.08, 0.025))
        merged(p, [lambda e: ell(0, -0.0, 0.1 - e, 0.14 - e, 0, 60), lambda e: ell(0, 0.18, 0.065 - e, 0.065 - e)], black)
        p.part(ell(0, 0.21, 0.04, 0.035), face, rim=0.008)
        for s in (-1, 1): p.eye(s * 0.02, 0.2, 0.008, C('3a2a1a'))
make('Fish_Pit_TillerCuttle', tiller_spider_monkey, 0.45)

def paddle_shoebill(p, side):
    # a shoebill: a huge slate-grey stork, a pale staring eye, a vast clog-shaped bill hooked at the tip, a little tuft at
    # the back of the head; long dark stubs, standing stock-still
    slate, dark, bill, tuft = C('7a8490'), C('2a2e34'), C('c8b088'), C('5a6470')
    if side:
        stubs(p, [(-0.04, 0.24)], [(0.04, 0.23)], dark, (0.03, 0.12))
        p.part([(-0.14, -0.02), (-0.32, 0.04), (-0.3, 0.1), (-0.14, 0.08)], tuft, rim=0.012)
        merged(p, [lambda e: ell(-0.04, 0.02, 0.17 - e, 0.13 - e, -0.3, 60), lambda e: tube([(0.08, -0.06), (0.12, -0.16)], [0.06 - e, 0.06 - e]), lambda e: ell(0.14, -0.22, 0.09 - e, 0.08 - e)], slate,
               lambda d, p: [p.line([(-0.14, -0.04), (0.02, 0.06)], tuft, 4, d), p.line([(-0.1, -0.08), (0.04, 0.02)], tuft, 4, d)])
        p.part([(0.06, -0.3), (0.02, -0.34), (0.06, -0.28)], tuft, rim=0.006)
        p.part([(0.2, -0.28), (0.36, -0.26), (0.4, -0.2), (0.36, -0.14), (0.2, -0.16)], bill, lambda d, p: p.line([(0.22, -0.21), (0.38, -0.2)], C('8a7050'), 2, d), rim=0.012)
        p.part([(0.38, -0.2), (0.42, -0.16), (0.37, -0.15)], dark, rim=0.006)
        p.eye(0.17, -0.24, 0.014, C('e8e8d0'))
    else:
        p.part([(-0.07, -0.16), (0, -0.3), (0.07, -0.16)], tuft, rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.1, -0.02, 0.07, 0.16, s * 0.1), tuft, rim=0.012)
        merged(p, [lambda e: ell(0, -0.02, 0.12 - e, 0.18 - e, 0, 60), lambda e: ell(0, 0.2, 0.085 - e, 0.08 - e)], slate)
        p.part([(-0.06, 0.24), (-0.07, 0.4), (0, 0.44), (0.07, 0.4), (0.06, 0.24)], bill, lambda d, p: p.line([(0, 0.26), (0, 0.42)], C('8a7050'), 2, d), rim=0.012)
        for s in (-1, 1): p.eye(s * 0.05, 0.2, 0.013, C('e8e8d0'))
make('Fish_Pit_PaddleShark', paddle_shoebill, 0.55)

def painted_iguanodon(p, side):
    # an iguanodon: a great plant-eater, heavy-bodied with a long heavy tail, a horse's beak and a spike on each thumb,
    # deep green and cream like a narrowboat, dotted with painted roses and diamonds; thick stubs
    green, cream, rose, leaf, spike, dark = C('2a5a3a'), C('f0e4c0'), C('d03a4a'), C('5aa050'), C('e8dcc0'), C('1a2a1a')
    roses = lambda pts: (lambda d, p: [q for x, y in pts for q in (p.dot(x + 0.03, y, 0.014, leaf, d), p.dot(x, y, 0.022, rose, d), p.dot(x, y, 0.008, C('f8d0d0'), d))])
    if side:
        p.part(tube([(-0.28, 0.0), (-0.5, 0.04), (-0.72, 0.1)], [0.11, 0.07, 0.015]), green, roses([(-0.46, 0.03)]), rim=0.016)
        stubs(p, [(-0.2, 0.24), (0.14, 0.2)], [(-0.12, 0.23), (0.2, 0.19)], dark, (0.07, 0.08))
        merged(p, [lambda e: ell(-0.06, 0.02, 0.3 - e, 0.17 - e, -0.05, 80), lambda e: tube([(0.2, -0.04), (0.32, -0.14), (0.42, -0.16)], [0.09 - e, 0.07 - e, 0.06 - e])], green,
               lambda d, p: [p.line([(-0.3, 0.12), (0.24, 0.1)], cream, 12, d)] + roses([(-0.2, -0.04), (-0.04, 0.0), (0.1, -0.06), (0.32, -0.14)])(d, p))
        p.part([(0.44, -0.2), (0.54, -0.14), (0.44, -0.1)], cream, rim=0.01)
        p.part([(0.16, 0.14), (0.22, 0.06), (0.2, 0.16)], spike, rim=0.008)
        p.eye(0.4, -0.18, 0.012, C('1a1a1a'))
    else:
        p.part(tube([(0, -0.3), (0.04, -0.5), (0.0, -0.74)], [0.11, 0.07, 0.015]), green, roses([(0.02, -0.46)]), rim=0.016)
        stubs(p, [(-0.2, -0.18), (0.2, -0.18), (-0.18, 0.14), (0.18, 0.14)], [], dark, (0.08, 0.07))
        merged(p, [lambda e: ell(0, -0.04, 0.18 - e, 0.32 - e, 0, 80), lambda e: tube([(0, 0.24), (0, 0.38), (0, 0.48)], [0.09 - e, 0.07 - e, 0.06 - e])], green,
               lambda d, p: [p.line([(-0.15, y), (0.15, y)], cream, 6, d) for y in (-0.2, 0.08)] + roses([(-0.06, -0.08), (0.06, 0.02), (-0.04, 0.18), (0.04, -0.28)])(d, p))
        p.part([(-0.05, 0.5), (0, 0.58), (0.05, 0.5)], cream, rim=0.01)
        for s in (-1, 1):
            p.part([(s * 0.22, 0.2), (s * 0.3, 0.24), (s * 0.22, 0.24)], spike, rim=0.008)
            p.eye(s * 0.05, 0.42, 0.012, C('1a1a1a'))
make('Fish_Pit_PaintedWhale', painted_iguanodon, 0.65)

# ------------------------------------------------------------------ redesign 48 (9 Dec): the drowned pigeon loft
def grit_hawfinch(p, side):
    # a hawfinch: chunky and short-tailed, cinnamon and russet, a grey nape, a black bib, white bars on blue-black wings,
    # and a huge steel-grey cone of a beak; pink stubs; a few grains of grit
    cinna, grey, black, white, beak, grit = C('c08050'), C('9a9aa0'), C('1e1e24'), C('f0f0ec'), C('8a96a4'), C('b0a080')
    if side:
        for x in (0.3, 0.34, 0.38): p.dot(x, 0.12, 0.01, grit)
        p.part([(-0.1, 0.0), (-0.2, 0.0), (-0.2, 0.05), (-0.1, 0.05)], C('6a4a30'), rim=0.01)
        stubs(p, [(0.0, 0.1)], [(0.04, 0.09)], C('d8a8a0'), (0.015, 0.03))
        merged(p, [lambda e: ell(-0.02, 0.02, 0.12 - e, 0.08 - e, -0.1, 60), lambda e: ell(0.1, -0.04, 0.07 - e, 0.065 - e)], cinna)
        p.part(ell(-0.04, 0.0, 0.09, 0.05, -0.1), black, lambda d, p: p.line([(-0.1, 0.0), (0.02, -0.01)], white, 5, d), rim=0.01)
        p.part(ell(0.06, -0.08, 0.05, 0.03, -0.3), grey, rim=0.008)
        p.part([(0.15, -0.06), (0.24, -0.03), (0.15, 0.02)], beak, rim=0.008)
        p.dot(0.15, 0.03, 0.015, black)
        p.eye(0.12, -0.05, 0.009, C('1a1a1a'))
    else:
        p.part([(-0.03, -0.1), (0, -0.18), (0.03, -0.1)], C('6a4a30'), rim=0.01)
        for s in (-1, 1): p.part(ell(s * 0.06, -0.02, 0.04, 0.09, s * 0.1), black, lambda d, p, s=s: p.line([(s * 0.06, -0.06), (s * 0.06, 0.02)], white, 4, d), rim=0.01)
        merged(p, [lambda e: ell(0, -0.02, 0.08 - e, 0.11 - e, 0, 60), lambda e: ell(0, 0.1, 0.07 - e, 0.065 - e)], cinna)
        p.part(ell(0, 0.06, 0.05, 0.025), grey, rim=0.008)
        p.part([(-0.04, 0.15), (0, 0.24), (0.04, 0.15)], beak, rim=0.008)
        for s in (-1, 1): p.eye(s * 0.04, 0.12, 0.009, C('1a1a1a'))
make('Fish_Pit_GritCrab', grit_hawfinch, 0.35)

def down_eider(p, side):
    # an eider drake: a big heavy sea duck, white above and black below, a black cap, a pale green nape, a breast blushed
    # rosy pink, a long sloping wedge of a bill; a few wisps of down; dark stubs
    white, black, green, rosy, bill, down = C('f4f2ec'), C('1e1e22'), C('b8d8a0'), C('f0c8b8'), C('9aa088'), C('f8f4f0', 200)
    if side:
        stubs(p, [(-0.02, 0.16)], [(0.04, 0.15)], C('6a6a5a'), (0.03, 0.03))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.22 - e, 0.12 - e, 0, 60), lambda e: ell(0.18, -0.06, 0.075 - e, 0.07 - e)], white,
               lambda d, p: [p.line([(-0.24, 0.1), (0.1, 0.12)], black, 16, d), p.line([(0.08, 0.02), (0.14, 0.06)], rosy, 10, d)])
        p.part([(-0.22, 0.02), (-0.32, -0.02), (-0.3, 0.06)], black, rim=0.01)
        p.part(ell(0.18, -0.1, 0.06, 0.025), black, rim=0.008)
        p.part(ell(0.16, -0.02, 0.04, 0.025, 0.3), green, rim=0.008)
        p.part([(0.24, -0.08), (0.34, -0.02), (0.3, 0.0), (0.22, -0.02)], bill, rim=0.008)
        p.eye(0.21, -0.07, 0.009, C('1a1a1a'))
    else:
        p.part([(-0.06, -0.18), (0, -0.28), (0.06, -0.18)], black, rim=0.01)
        merged(p, [lambda e: ell(0, -0.02, 0.12 - e, 0.2 - e, 0, 60), lambda e: ell(0, 0.18, 0.07 - e, 0.07 - e)], white,
               lambda d, p: [p.line([(-0.1, -0.12), (-0.1, 0.06)], black, 6, d), p.line([(0.1, -0.12), (0.1, 0.06)], black, 6, d)])
        p.part(ell(0, 0.2, 0.04, 0.05), black, rim=0.008)
        for s in (-1, 1): p.part(ell(s * 0.05, 0.14, 0.025, 0.03), green, rim=0.006)
        p.part([(-0.035, 0.24), (-0.03, 0.34), (0.03, 0.34), (0.035, 0.24)], bill, rim=0.008)
        for s in (-1, 1): p.eye(s * 0.045, 0.2, 0.009, C('1a1a1a'))
make('Fish_Pit_DownJelly', down_eider, 0.45)

def ring_tailed_lemur(p, side):
    # a ring-tailed lemur: cat-sized, soft grey, a white face with a black mask and pointed muzzle, great amber eyes, and
    # a long tail held up in a curve, ringed black and white all the way; dark stubs
    grey, white, black, eye = C('a0a0a4'), C('f4f2ee'), C('1e1e1e'), C('f0a020')
    rings = lambda d, p, pts: [p.line(seg, black, 8, d) for seg in pts]
    if side:
        p.part(tube([(-0.14, 0.0), (-0.3, -0.06), (-0.4, -0.2), (-0.38, -0.36), (-0.3, -0.44)], [0.035, 0.035, 0.032, 0.03, 0.025]), white,
               lambda d, p: rings(d, p, [[(-0.32, -0.1), (-0.26, -0.02)], [(-0.42, -0.16), (-0.34, -0.14)], [(-0.44, -0.26), (-0.36, -0.26)], [(-0.42, -0.36), (-0.34, -0.38)], [(-0.32, -0.46), (-0.28, -0.4)]]), rim=0.012)
        stubs(p, [(-0.08, 0.14), (0.1, 0.12)], [(-0.02, 0.13), (0.16, 0.11)], black, (0.025, 0.05))
        merged(p, [lambda e: ell(0.0, 0.02, 0.15 - e, 0.09 - e, -0.1, 60), lambda e: ell(0.17, -0.06, 0.06 - e, 0.06 - e)], grey)
        p.part([(0.17, -0.1), (0.3, -0.06), (0.17, 0.0)], white, lambda d, p: p.line([(0.24, -0.05), (0.3, -0.06)], black, 4, d), rim=0.008)
        p.part(ell(0.15, -0.12, 0.02, 0.025), grey, rim=0.006)
        p.part(ell(0.2, -0.07, 0.025, 0.02), black, rim=0.004)
        p.eye(0.2, -0.07, 0.013, eye)
    else:
        p.part(tube([(0, -0.14), (0.04, -0.3), (0.0, -0.46), (-0.06, -0.56)], [0.035, 0.035, 0.03, 0.025]), white,
               lambda d, p: rings(d, p, [[(-0.03, -0.2), (0.05, -0.2)], [(-0.01, -0.3), (0.07, -0.3)], [(-0.04, -0.4), (0.04, -0.4)], [(-0.08, -0.5), (0.0, -0.5)]]), rim=0.012)
        stubs(p, [(-0.1, -0.08), (0.1, -0.08), (-0.09, 0.08), (0.09, 0.08)], [], black, (0.04, 0.025))
        merged(p, [lambda e: ell(0, -0.0, 0.09 - e, 0.15 - e, 0, 60), lambda e: ell(0, 0.18, 0.06 - e, 0.06 - e)], grey)
        p.part([(-0.04, 0.2), (0, 0.3), (0.04, 0.2)], white, lambda d, p: p.line([(0, 0.26), (0, 0.3)], black, 4, d), rim=0.008)
        for s in (-1, 1):
            p.part(ell(s * 0.05, 0.16, 0.02, 0.025), grey, rim=0.006)
            p.part(ell(s * 0.025, 0.21, 0.02, 0.018), black, rim=0.004)
            p.eye(s * 0.025, 0.21, 0.011, eye)
make('Fish_Pit_RingSnail', ring_tailed_lemur, 0.45)

def cooing_loon(p, side):
    # a loon (great northern diver): low-slung, a dagger bill, the back chequered black and white like a pigeon's wing,
    # the head and neck glossy dark green with a striped collar, a red eye; dark stubs set far back
    black, white, green, dark = C('1a1c1e'), C('f4f2ee'), C('1e3a30'), C('0e0e0e')
    chequer = lambda xs, ys: (lambda d, p: [p.dot(x, y, 0.012, white, d) for x in xs for y in ys])
    if side:
        stubs(p, [(-0.16, 0.12)], [(-0.1, 0.11)], dark, (0.025, 0.03))
        merged(p, [lambda e: ell(-0.04, 0.04, 0.24 - e, 0.09 - e, 0, 60), lambda e: tube([(0.16, 0.0), (0.22, -0.08), (0.24, -0.12)], [0.055 - e, 0.045 - e, 0.045 - e])], black,
               chequer([-0.22, -0.16, -0.1, -0.04, 0.02, 0.08], [-0.02, 0.02]))
        p.line([(-0.2, 0.1), (0.14, 0.1)], white, 6)
        p.part(tube([(0.16, 0.0), (0.22, -0.08), (0.24, -0.12)], [0.05, 0.045, 0.045]), green,
               lambda d, p: [p.line([(0.17, -0.04), (0.21, -0.06)], white, 2, d), p.line([(0.18, -0.02), (0.22, -0.04)], white, 2, d)], rim=0.01)
        p.part(ell(0.26, -0.14, 0.06, 0.045), green, rim=0.01)
        p.part([(0.3, -0.16), (0.44, -0.13), (0.3, -0.11)], dark, rim=0.006)
        p.eye(0.28, -0.15, 0.01, C('d02020'))
    else:
        stubs(p, [(-0.06, -0.2), (0.06, -0.2)], [], dark, (0.03, 0.03))
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.24 - e, 0, 60), lambda e: tube([(0, 0.18), (0, 0.28)], [0.05 - e, 0.05 - e])], black,
               chequer([-0.06, -0.02, 0.02, 0.06], [-0.18, -0.12, -0.06, 0.0, 0.06, 0.12]))
        p.part(tube([(0, 0.18), (0, 0.28)], [0.045, 0.045]), green, lambda d, p: p.line([(-0.04, 0.22), (0.04, 0.22)], white, 2, d), rim=0.01)
        p.part(ell(0, 0.32, 0.05, 0.06), green, rim=0.01)
        p.part([(-0.015, 0.37), (0, 0.5), (0.015, 0.37)], dark, rim=0.006)
        for s in (-1, 1): p.eye(s * 0.035, 0.33, 0.01, C('d02020'))
make('Fish_Pit_CooingEel', cooing_loon, 0.5)

def basket_pika(p, side):
    # a pika: small and round, tailless, short round ears, a wicker-brown coat, its mouth full of hay; beside it a neat
    # little heap of gathered hay and corn like a packed basket; short stubs
    wicker, pale, dark, hay, corn = C('a8885a'), C('d8c8a8'), C('3a2a1a'), C('c8b060'), C('e8c040')
    if side:
        p.part(ell(-0.28, 0.08, 0.12, 0.07), hay, lambda d, p: [p.line([(x, 0.02), (x + 0.04, 0.12)], C('a08a40'), 2, d) for x in (-0.36, -0.3, -0.24)] + [p.dot(x, 0.04, 0.012, corn, d) for x in (-0.32, -0.22)], rim=0.012)
        stubs(p, [(-0.04, 0.1), (0.08, 0.1)], [(0.0, 0.09)], dark, (0.02, 0.025))
        merged(p, [lambda e: ell(0.0, 0.02, 0.13 - e, 0.09 - e, 0, 60), lambda e: ell(0.12, -0.02, 0.07 - e, 0.065 - e)], wicker,
               lambda d, p: p.line([(-0.08, 0.08), (0.08, 0.08)], pale, 6, d))
        p.part(ell(0.08, -0.1, 0.035, 0.035), wicker, lambda d, p: p.dot(0.08, -0.1, 0.015, pale, d), rim=0.01)
        for a in (-0.3, 0.0, 0.3): p.line([(0.18, 0.0), (0.26, 0.0 + a * 0.1)], hay, 3)
        p.eye(0.14, -0.04, 0.01, C('0a0a0a'))
    else:
        p.part(ell(0, -0.3, 0.1, 0.08), hay, lambda d, p: [p.dot(x, -0.3, 0.012, corn, d) for x in (-0.04, 0.04)], rim=0.012)
        stubs(p, [(-0.08, -0.04), (0.08, -0.04), (-0.07, 0.08), (0.07, 0.08)], [], dark, (0.025, 0.02))
        merged(p, [lambda e: ell(0, 0.0, 0.1 - e, 0.12 - e, 0, 60), lambda e: ell(0, 0.13, 0.07 - e, 0.065 - e)], wicker)
        for s in (-1, 1):
            p.part(ell(s * 0.06, 0.12, 0.03, 0.03), wicker, lambda d, p, s=s: p.dot(s * 0.06, 0.12, 0.013, pale, d), rim=0.01)
            p.eye(s * 0.035, 0.16, 0.009, C('0a0a0a'))
        for a in (-0.04, 0.0, 0.04): p.line([(0, 0.19), (a, 0.28)], hay, 3)
make('Fish_Pit_BasketCuttle', basket_pika, 0.35)

def peregrine_pine_marten(p, side):
    # a pine marten: lithe and long-bodied, chestnut-brown, a creamy-orange bib on the throat, small round ears edged
    # pale, a long bushy tail; dark stubs
    chest, bib, dark, pale = C('6a3a1e'), C('f0b868'), C('2a160a'), C('e8d8b8')
    if side:
        p.part(tube([(-0.24, 0.02), (-0.44, 0.0), (-0.6, 0.04)], [0.045, 0.06, 0.045]), chest, lambda d, p: p.line([(-0.36, -0.02), (-0.56, 0.02)], C('7a4a28'), 4, d), rim=0.016)
        stubs(p, [(-0.16, 0.12), (0.1, 0.12)], [(-0.1, 0.11), (0.16, 0.11)], dark, (0.03, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.22 - e, 0.08 - e, 0, 60), lambda e: tube([(0.16, -0.02), (0.26, -0.04), (0.36, -0.02)], [0.06 - e, 0.05 - e, 0.015 - e])], chest,
               lambda d, p: p.line([(0.14, 0.04), (0.22, 0.02)], bib, 10, d))
        p.part(ell(0.22, -0.1, 0.03, 0.03), chest, lambda d, p: p.dot(0.22, -0.1, 0.015, pale, d), rim=0.01)
        p.dot(0.36, -0.02, 0.012, dark)
        p.eye(0.28, -0.05, 0.011, C('0a0a0a'))
    else:
        p.part(tube([(0, -0.2), (0.04, -0.4), (0.0, -0.58)], [0.045, 0.06, 0.045]), chest, rim=0.016)
        stubs(p, [(-0.09, -0.12), (0.09, -0.12), (-0.08, 0.1), (0.08, 0.1)], [], dark, (0.035, 0.03))
        merged(p, [lambda e: ell(0, -0.0, 0.08 - e, 0.2 - e, 0, 60), lambda e: tube([(0, 0.16), (0, 0.28), (0, 0.36)], [0.06 - e, 0.05 - e, 0.015 - e])], chest,
               lambda d, p: p.line([(0, 0.12), (0, 0.18)], bib, 10, d))
        for s in (-1, 1):
            p.part(ell(s * 0.05, 0.22, 0.025, 0.025), chest, lambda d, p, s=s: p.dot(s * 0.05, 0.22, 0.012, pale, d), rim=0.01)
            p.eye(s * 0.025, 0.28, 0.01, C('0a0a0a'))
        p.dot(0, 0.36, 0.012, dark)
make('Fish_Pit_PeregrineShark', peregrine_pine_marten, 0.5)

def homing_dodo(p, side):
    # a dodo: the great flightless pigeon, round and heavy, a great hooked beak, little stubby wings, a curl of tail
    # feathers; blue-grey flecked like a racing pigeon, a ring on its leg; yellow stubs
    grey, fleck, beak, hook, wing, ring = C('8a96a8'), C('5a6678'), C('c8c098'), C('3a3a2a'), C('aab4c4'), C('d03a2a')
    flecks = lambda pts: (lambda d, p: [p.dot(x, y, 0.016, fleck, d) for x, y in pts])
    if side:
        p.part(tube([(-0.28, -0.06), (-0.4, -0.16), (-0.36, -0.26), (-0.3, -0.22)], [0.03, 0.025, 0.02, 0.01]), C('e8e4dc'), rim=0.01)
        stubs(p, [(-0.06, 0.28)], [(0.04, 0.27)], C('d8c050'), (0.05, 0.06))
        p.dot(-0.06, 0.24, 0.03, ring)
        merged(p, [lambda e: ell(-0.04, 0.04, 0.28 - e, 0.26 - e, 0, 80), lambda e: tube([(0.16, -0.08), (0.24, -0.2)], [0.1 - e, 0.08 - e]), lambda e: ell(0.26, -0.26, 0.1 - e, 0.09 - e)], grey,
               flecks([(-0.2, -0.04), (-0.1, 0.1), (0.04, -0.08), (-0.16, 0.16), (0.1, 0.1), (0.0, 0.2), (-0.24, 0.06)]))
        p.part(ell(-0.06, -0.02, 0.1, 0.06, 0.3), wing, rim=0.012)
        p.part([(0.32, -0.32), (0.5, -0.28), (0.54, -0.22), (0.5, -0.18), (0.32, -0.2)], beak, rim=0.012)
        p.part([(0.5, -0.24), (0.56, -0.2), (0.5, -0.16)], hook, rim=0.008)
        p.eye(0.28, -0.28, 0.014, C('f0e060'))
    else:
        p.part(tube([(0, -0.26), (0.06, -0.38), (0.0, -0.44)], [0.04, 0.03, 0.015]), C('e8e4dc'), rim=0.01)
        stubs(p, [(-0.1, -0.04), (0.1, -0.04)], [], C('d8c050'), (0.05, 0.05))
        merged(p, [lambda e: ell(0, -0.02, 0.24 - e, 0.28 - e, 0, 80), lambda e: ell(0, 0.3, 0.1 - e, 0.1 - e)], grey,
               flecks([(-0.14, -0.14), (0.12, -0.06), (-0.06, 0.08), (0.1, 0.16), (0.0, -0.2)]))
        for s in (-1, 1): p.part(ell(s * 0.2, 0.0, 0.05, 0.1, s * 0.3), wing, rim=0.012)
        p.part([(-0.06, 0.36), (-0.05, 0.52), (0, 0.56), (0.05, 0.52), (0.06, 0.36)], beak, lambda d, p: p.dot(0, 0.54, 0.02, hook, d), rim=0.012)
        for s in (-1, 1): p.eye(s * 0.06, 0.32, 0.013, C('f0e060'))
make('Fish_Pit_HomingWhale', homing_dodo, 0.6)

# ------------------------------------------------------------------ redesign 50 (9 Dec): the glass forest
def ghost_glass_lizard(p, side):
    # a glass lizard: a legless lizard, long and stiff, frosted pale like the spires, faint grey-green bands, a groove
    # along each side, a lizard's head (eyelid, ear hole), and a long tail ringed where it breaks
    glass, band, fold, tip = C('c4d6da'), C('97aeb4'), C('6e868c'), C('dfeaec')
    def bands(pts, ws):
        return lambda d, p: [p.line([(x, y - w * 0.9), (x + 0.012, y + w * 0.9)], band, 3, d) for (x, y), w in zip(pts, ws)]
    if side:
        pts = [(-0.62, 0.06), (-0.44, 0.08), (-0.24, 0.05), (-0.04, 0.02), (0.14, 0.03), (0.3, 0.01)]
        wid = [0.03, 0.055, 0.075, 0.09, 0.095, 0.085]
        p.part(tube(pts, wid), glass,
               lambda d, p: (p.line([(-0.3, 0.06), (-0.1, 0.035), (0.12, 0.04), (0.28, 0.025)], fold, 2, d),
                             bands([(-0.5, 0.075), (-0.42, 0.078), (-0.34, 0.07), (-0.2, 0.045), (-0.06, 0.025), (0.08, 0.025), (0.2, 0.025)],
                                   [0.04, 0.045, 0.055, 0.07, 0.08, 0.085, 0.085])(d, p),
                             [p.line([(x, 0.035), (x, 0.11)], tip, 3, d) for x in (-0.56, -0.5)]), rim=0.014)
        p.part([(0.24, -0.07), (0.36, -0.09), (0.48, -0.07), (0.54, -0.01), (0.48, 0.05), (0.36, 0.08), (0.24, 0.08)], glass,
               lambda d, p: (p.line([(0.38, 0.03), (0.52, 0.0)], fold, 2, d), p.dot(0.33, 0.0, 0.012, fold, d)), rim=0.013)
        p.eye(0.44, -0.03, 0.016, C('c89030'))
        p.line([(0.41, -0.05), (0.47, -0.05)], fold, 2)
    else:
        pts = [(0.12, -0.6), (0.18, -0.46), (0.12, -0.3), (-0.02, -0.16), (-0.08, 0.0), (-0.02, 0.16), (0.04, 0.3)]
        wid = [0.03, 0.05, 0.065, 0.08, 0.09, 0.095, 0.088]
        p.part(tube(pts, wid), glass,
               bands([(0.17, -0.5), (0.16, -0.4), (0.1, -0.3), (0.0, -0.18), (-0.07, -0.04), (-0.05, 0.1), (0.0, 0.22)],
                     [0.04, 0.045, 0.055, 0.065, 0.075, 0.08, 0.08]), rim=0.014)
        p.part([(-0.04, 0.26), (-0.08, 0.36), (-0.04, 0.48), (0.04, 0.53), (0.12, 0.48), (0.16, 0.36), (0.12, 0.26)], glass,
               lambda d, p: p.line([(0.04, 0.32), (0.04, 0.46)], fold, 2, d), rim=0.013)
        for s in (-1, 1): p.eye(0.04 + s * 0.07, 0.42, 0.015, C('c89030'))
make('Fish_Pit_GhostShrimp', ghost_glass_lizard, 0.6)

# ------------------------------------------------------------------ redesign 51 (9 Dec): the sunken city
def cobble_guineafowl(p, side):
    # a helmeted guineafowl: a round hunched body, slate-grey dotted all over with white like worn paving, a drooping
    # short tail, a small bare blue face, a bony grey-brown casque like a helmet on its crown, red wattles; grey stubs
    slate, spot, face, casque, wattle, bill = C('6a6e74'), C('e8e8e4'), C('7ab0d0'), C('a08a6a'), C('c83a30'), C('c8b8a0')
    def spots(pts):
        return lambda d, p: [p.dot(x, y, 0.014, spot, d) for x, y in pts]
    if side:
        stubs(p, [(-0.02, 0.15)], [(0.05, 0.14)], C('5a5e64'), (0.025, 0.035))
        p.part(ell(-0.24, 0.02, 0.07, 0.05, 0.5), slate, spots([(-0.26, 0.03), (-0.22, 0.0)]), rim=0.012)
        p.part(ell(-0.02, 0.0, 0.22, 0.15, -0.05, 70), slate,
               spots([(x + (0.03 if k % 2 else 0), y) for k, y in enumerate((-0.09, -0.04, 0.01, 0.06, 0.11)) for x in (-0.18, -0.12, -0.06, 0.0, 0.06, 0.12)
                      if ((x + (0.03 if k % 2 else 0)) / 0.2) ** 2 + (y / 0.13) ** 2 < 0.8]), rim=0.016)
        p.part(tube([(0.12, -0.04), (0.18, -0.1), (0.22, -0.14)], [0.07, 0.055, 0.045]), slate, rim=0.014)
        p.part(ell(0.25, -0.16, 0.055, 0.045), face, rim=0.012)
        p.part([(0.2, -0.19), (0.23, -0.29), (0.29, -0.19)], casque, rim=0.01)
        p.part([(0.29, -0.18), (0.37, -0.15), (0.29, -0.12)], bill, rim=0.008)
        p.part(ell(0.27, -0.1, 0.022, 0.032), wattle, rim=0.008)
        p.eye(0.26, -0.17, 0.012, C('1a1a1a'))
    else:
        stubs(p, [(-0.08, 0.0), (0.08, 0.0)], [], C('5a5e64'), (0.035, 0.03))
        p.part(ell(0, -0.22, 0.06, 0.07), slate, spots([(0, -0.24)]), rim=0.012)
        p.part(ell(0, -0.02, 0.15, 0.2, 0, 70), slate,
               spots([(x + (0.025 if k % 2 else 0), y) for k, y in enumerate((-0.15, -0.1, -0.05, 0.0, 0.05, 0.1)) for x in (-0.12, -0.07, -0.02, 0.03, 0.08)
                      if ((x + (0.025 if k % 2 else 0)) / 0.13) ** 2 + (y / 0.18) ** 2 < 0.8]), rim=0.016)
        p.part(ell(0, 0.21, 0.055, 0.06), face, rim=0.012)
        p.part(ell(0, 0.2, 0.025, 0.035), casque, rim=0.01)
        p.part([(-0.025, 0.26), (0, 0.32), (0.025, 0.26)], bill, rim=0.008)
        for s in (-1, 1):
            p.part(ell(s * 0.05, 0.25, 0.016, 0.02), wattle, rim=0.006)
            p.eye(s * 0.035, 0.23, 0.01, C('1a1a1a'))
make('Fish_Pit_CobbleCrab', cobble_guineafowl, 0.5)

def gargoyle_flying_dragon(p, side):
    # a flying dragon (draco): a slender stone-grey lizard with a wing of skin on long ribs each side, banded darker and
    # dotted amber, two little horn scales over the eyes like a carving's, a yellow throat flag, a long thin tail; stubs
    stone, wing, band, amber, flag, dark = C('8a867c'), C('b0aa9c'), C('6a6458'), C('e0a040'), C('e8c840'), C('3a3630')
    if side:
        stubs(p, [(-0.08, 0.07), (0.12, 0.07)], [(-0.04, 0.06), (0.16, 0.06)], C('6e6a60'), (0.02, 0.025))
        p.part(tube([(-0.16, 0.02), (-0.36, 0.04), (-0.56, 0.06), (-0.66, 0.06)], [0.03, 0.02, 0.012, 0.008]), stone,
               lambda d, p: [p.line([(x, 0.02), (x, 0.06)], band, 3, d) for x in (-0.3, -0.42, -0.54)], rim=0.012)
        p.part(ell(0.0, -0.04, 0.17, 0.07, -0.04, 50), wing,
               lambda d, p: ([p.line([(x, -0.01), (x - 0.03, -0.1)], band, 2, d) for x in (-0.1, -0.04, 0.02, 0.08, 0.13)],
                             [p.dot(x, -0.06, 0.013, amber, d) for x in (-0.08, 0.0, 0.08)]), rim=0.012)
        p.part(ell(0.0, 0.02, 0.18, 0.05), stone, lambda d, p: p.line([(-0.14, 0.0), (0.16, 0.0)], band, 3, d), rim=0.014)
        p.part([(0.24, 0.04), (0.3, 0.12), (0.34, 0.05)], flag, rim=0.008)
        p.part([(0.16, -0.02), (0.26, -0.04), (0.36, -0.01), (0.38, 0.02), (0.3, 0.05), (0.18, 0.05)], stone, rim=0.012)
        p.part([(0.27, -0.035), (0.29, -0.08), (0.31, -0.03)], dark, rim=0.006)
        p.eye(0.3, -0.01, 0.011, C('d89030'))
    else:
        stubs(p, [(-0.09, 0.12), (0.09, 0.12), (-0.08, -0.13), (0.08, -0.13)], [], C('6e6a60'), (0.025, 0.02))
        p.part(tube([(0, -0.16), (0.02, -0.34), (-0.02, -0.52), (0.0, -0.64)], [0.03, 0.02, 0.012, 0.008]), stone,
               lambda d, p: [p.line([(-0.02, y), (0.02, y)], band, 3, d) for y in (-0.3, -0.42, -0.54)], rim=0.012)
        for s in (-1, 1):
            p.part([(s * 0.04, 0.08), (s * 0.2, 0.1), (s * 0.3, 0.02), (s * 0.3, -0.06), (s * 0.2, -0.12), (s * 0.04, -0.1)], wing,
                   lambda d, p, s=s: ([p.line([(s * 0.04, y0), (s * x, y)], band, 2, d) for y0, x, y in ((0.06, 0.2, 0.09), (0.02, 0.29, 0.02), (-0.03, 0.29, -0.05), (-0.08, 0.2, -0.11))],
                                      [p.dot(s * x, y, 0.013, amber, d) for x, y in ((0.18, 0.04), (0.22, -0.05), (0.12, -0.06))]), rim=0.012)
        p.part(ell(0, -0.02, 0.05, 0.17), stone, lambda d, p: p.line([(0, -0.14), (0, 0.12)], band, 3, d), rim=0.014)
        p.part([(-0.04, 0.14), (-0.05, 0.22), (0, 0.3), (0.05, 0.22), (0.04, 0.14)], stone, rim=0.012)
        for s in (-1, 1):
            p.part([(s * 0.02, 0.24), (s * 0.05, 0.27), (s * 0.04, 0.22)], dark, rim=0.006)
            p.eye(s * 0.035, 0.22, 0.01, C('d89030'))
make('Fish_Pit_GargoyleRay', gargoyle_flying_dragon, 0.5)

# ------------------------------------------------------------------ redesign 53 (9 Dec): the aurora shelf
def glimmer_mayfly(p, side):
    # a mayfly: a slender curved body, pale gold-green, the end of it turned up, three long tail threads, big eyes, and
    # two tall clear forewings held up together over the back, veined and shining green to blue to violet; stubs
    body, wingc, green, blue, violet, dark = C('c8c890'), C('d8e8f0', 200), C('60e0a0'), C('4878f0'), C('a060e8'), C('8a8a60')
    def veins(lines):
        cols = (green, blue, violet)
        return lambda d, p: [p.line(l, cols[k % 3], 3, d) for k, l in enumerate(lines)]
    if side:
        stubs(p, [(0.08, 0.06), (0.16, 0.06)], [(0.12, 0.055), (0.2, 0.055)], C('a0a070'), (0.012, 0.03))
        for k, dy in enumerate((-0.04, 0.0, 0.04)):
            p.line([(-0.3, -0.06), (-0.44, -0.12 + dy), (-0.6, -0.22 + dy * 2)], C('c8c8a8'), 3)
        p.part([(0.02, -0.04), (-0.14, -0.42), (0.02, -0.5), (0.26, -0.06)], wingc,
               veins([[(0.04, -0.06), (-0.1, -0.4)], [(0.09, -0.06), (-0.02, -0.46)], [(0.15, -0.07), (0.06, -0.4)], [(0.2, -0.07), (0.12, -0.26)]]), rim=0.012)
        p.part(tube([(0.26, 0.0), (0.1, 0.02), (-0.08, 0.02), (-0.22, -0.01), (-0.3, -0.06)], [0.08, 0.08, 0.065, 0.045, 0.028]), body,
               lambda d, p: [p.line([(x, -0.01), (x, 0.04)], dark, 2, d) for x in (-0.18, -0.1, -0.02, 0.06)], rim=0.012)
        p.part(ell(0.3, -0.01, 0.07, 0.065), body, rim=0.012)
        p.eye(0.32, -0.02, 0.03, C('3a3a50'))
    else:
        stubs(p, [(-0.06, 0.1), (0.06, 0.1), (-0.06, 0.02), (0.06, 0.02)], [], C('a0a070'), (0.03, 0.012))
        for dx in (-0.06, 0.0, 0.06):
            p.line([(0, -0.3), (dx * 1.5, -0.46), (dx * 3, -0.62)], C('c8c8a8'), 3)
        for s in (-1, 1):
            p.part([(s * 0.03, 0.16), (s * 0.36, 0.3), (s * 0.44, 0.14), (s * 0.04, -0.02)], wingc,
                   veins([[(s * 0.04, 0.12), (s * 0.34, 0.26)], [(s * 0.04, 0.08), (s * 0.4, 0.2)], [(s * 0.04, 0.03), (s * 0.4, 0.14)]]), rim=0.012)
            p.part([(s * 0.03, 0.0), (s * 0.2, -0.02), (s * 0.18, -0.08), (s * 0.03, -0.06)], wingc, rim=0.01)
        p.part(tube([(0, 0.2), (0, 0.05), (0, -0.15), (0, -0.3)], [0.075, 0.075, 0.055, 0.028]), body,
               lambda d, p: [p.line([(-0.03, y), (0.03, y)], dark, 2, d) for y in (-0.2, -0.12, -0.04)], rim=0.012)
        p.part(ell(0, 0.25, 0.07, 0.06), body, rim=0.012)
        for s in (-1, 1): p.eye(s * 0.045, 0.27, 0.026, C('3a3a50'))
make('Fish_Pit_GlimmerSquid', glimmer_mayfly, 0.45)

# ------------------------------------------------------------------ redesign 54 (9 Dec): the lava gardens
def cinder_bombardier(p, side):
    # a bombardier beetle: a rounded oblong of a beetle, its wing cases black blotched with glowing orange like coals not
    # quite out, an orange-red head and neck shield, long feelers, short stubs; a wisp of hot spray at its tail end
    black, coal, red, dark, spray = C('1e1c1c'), C('ff8a30'), C('d05028'), C('3a2a26'), C('f0e0c0', 160)
    def blotches(pts):
        return lambda d, p: [p.dot(x, y, r, coal, d) for x, y, r in pts]
    if side:
        stubs(p, [(-0.1, 0.1), (0.04, 0.1), (0.16, 0.09)], [(-0.06, 0.09), (0.08, 0.09), (0.2, 0.08)], C('2a2424'), (0.02, 0.035))
        p.part(ell(-0.32, 0.0, 0.05, 0.03), spray, rim=0.0)
        p.part(ell(-0.04, -0.01, 0.24, 0.15, 0, 60, a0=math.pi, a1=2 * math.pi) + [(0.2, 0.06), (-0.28, 0.06)], black,
               lambda d, p: (p.line([(-0.26, -0.01), (0.18, -0.03)], dark, 2, d),
                             blotches([(-0.18, -0.06, 0.03), (-0.06, -0.08, 0.035), (0.08, -0.07, 0.03), (-0.12, 0.02, 0.025), (0.04, 0.02, 0.025)])(d, p)), rim=0.016)
        p.part(ell(0.25, -0.01, 0.07, 0.06), red, rim=0.014)
        p.part(ell(0.34, 0.0, 0.045, 0.04), red, rim=0.012)
        p.line([(0.36, -0.03), (0.46, -0.14), (0.54, -0.18)], C('9a7060'), 3)
        p.eye(0.36, -0.01, 0.012, C('1a1a1a'))
    else:
        stubs(p, [(-0.16, 0.1), (0.16, 0.1), (-0.17, -0.02), (0.17, -0.02), (-0.16, -0.14), (0.16, -0.14)], [], C('2a2424'), (0.04, 0.02))
        p.part(ell(0, -0.32, 0.04, 0.05), spray, rim=0.0)
        p.part(ell(0, -0.06, 0.15, 0.24, 0, 60), black,
               lambda d, p: (p.line([(0, 0.16), (0, -0.28)], dark, 2, d),
                             blotches([(-0.07, 0.06, 0.035), (0.07, 0.06, 0.035), (-0.08, -0.08, 0.04), (0.08, -0.08, 0.04), (-0.05, -0.2, 0.03), (0.05, -0.2, 0.03)])(d, p)), rim=0.016)
        p.part(ell(0, 0.22, 0.1, 0.06), red, rim=0.014)
        p.part(ell(0, 0.31, 0.06, 0.045), red, rim=0.012)
        for s in (-1, 1):
            p.line([(s * 0.03, 0.34), (s * 0.12, 0.46), (s * 0.18, 0.54)], C('9a7060'), 3)
            p.eye(s * 0.045, 0.33, 0.012, C('1a1a1a'))
make('Fish_Pit_CinderCrab', cinder_bombardier, 0.5)

def magma_centipede(p, side):
    # a giant centipede: long, flat and many-jointed, banded black and glowing red, a pair of stubs at every joint, a
    # flat red head with feelers and curved venom claws, two long trailing hind legs at the tail
    black, red, glow, head, leg = C('241c1a'), C('c83020'), C('ff7a30'), C('a02818'), C('e06030')
    n = 11
    if side:
        xs = [-0.5 + k * 0.088 for k in range(n)]
        stubs(p, [(x, 0.06) for x in xs], [(x + 0.03, 0.055) for x in xs], leg, (0.016, 0.03))
        p.part(tube([(-0.52, 0.0), (-0.62, 0.06), (-0.7, 0.1)], [0.016, 0.012, 0.008]), leg, rim=0.008)
        p.part(tube([(x, 0.0) for x in xs] + [(0.44, -0.005)], [0.04] + [0.055] * (n - 1) + [0.05]), black,
               lambda d, p: [p.line([(x + 0.044, -0.045), (x + 0.044, 0.045)], red, 9, d) for x in xs[:-1]] + [p.line([(x + 0.044, -0.045), (x + 0.044, -0.02)], glow, 5, d) for x in xs[:-1]], rim=0.014)
        p.part([(0.42, -0.05), (0.54, -0.04), (0.58, 0.0), (0.54, 0.04), (0.42, 0.05)], head, rim=0.012)
        p.part(tube([(0.54, 0.03), (0.6, 0.06), (0.58, 0.09)], [0.014, 0.01, 0.006]), C('2a1a16'), rim=0.006)
        p.line([(0.56, -0.03), (0.64, -0.1), (0.7, -0.12)], C('d88050'), 3)
        p.eye(0.5, -0.02, 0.009, C('1a1a1a'))
    else:
        pts = [(0.04 * math.sin(k * 0.7), -0.5 + k * 0.085) for k in range(n)]
        stubs(p, [(x + s * 0.08, y) for x, y in pts for s in (-1, 1)], [], leg, (0.03, 0.014))
        for s in (-1, 1): p.part(tube([(pts[0][0], -0.52), (s * 0.06, -0.62), (s * 0.1, -0.7)], [0.016, 0.012, 0.008]), leg, rim=0.008)
        p.part(tube(pts + [(0.0, 0.42)], [0.04] + [0.06] * (n - 1) + [0.055]), black,
               lambda d, p: [p.line([(x - 0.055, y + 0.042), (x + 0.055, y + 0.042)], red, 9, d) for x, y in pts[:-1]] + [p.dot(x, y + 0.042, 0.018, glow, d) for x, y in pts[:-1]], rim=0.014)
        p.part([(-0.06, 0.4), (-0.07, 0.48), (0, 0.54), (0.07, 0.48), (0.06, 0.4)], head, rim=0.012)
        for s in (-1, 1):
            p.part(tube([(s * 0.04, 0.52), (s * 0.06, 0.58), (s * 0.02, 0.6)], [0.014, 0.01, 0.006]), C('2a1a16'), rim=0.006)
            p.line([(s * 0.03, 0.53), (s * 0.12, 0.64), (s * 0.16, 0.7)], C('d88050'), 3)
make('Fish_Pit_MagmaWyrm', magma_centipede, 0.7)

# ------------------------------------------------------------------ redesign 55 (9 Dec): the sulphur springs
def brimstone_alkali_fly(p, side):
    # an alkali fly: a small stout fly, olive dusted sulphur-yellow, big red-brown eyes, clear wings folded flat over its
    # back, stubs; crawling under the water inside a silver bubble of air
    bubble, body, dust, eye, wingc = C('d8e8f0', 90), C('7a7a3a'), C('e8d040'), C('a04030'), C('e8f0f0', 170)
    if side:
        p.part(ell(0.0, -0.01, 0.32, 0.15), bubble, rim=0.0)
        stubs(p, [(-0.06, 0.09), (0.04, 0.09), (0.13, 0.085)], [(-0.02, 0.085), (0.08, 0.085), (0.17, 0.08)], C('5a5a2a'), (0.016, 0.03))
        p.part(ell(-0.1, 0.0, 0.14, 0.08), body, lambda d, p: [p.line([(x, -0.06), (x, 0.06)], dust, 4, d) for x in (-0.18, -0.12, -0.06)], rim=0.014)
        p.part(ell(0.08, -0.01, 0.08, 0.075), body, lambda d, p: p.dot(0.08, -0.04, 0.025, dust, d), rim=0.014)
        p.part([(0.04, -0.07), (-0.26, -0.09), (-0.28, -0.05), (0.04, -0.04)], wingc, rim=0.01)
        p.part(ell(0.19, 0.0, 0.055, 0.055), body, rim=0.012)
        p.part(ell(0.21, -0.01, 0.04, 0.045), eye, rim=0.01)
    else:
        p.part(ell(0.0, -0.02, 0.19, 0.32), bubble, rim=0.0)
        stubs(p, [(-0.1, 0.08), (0.1, 0.08), (-0.11, 0.0), (0.11, 0.0), (-0.1, -0.08), (0.1, -0.08)], [], C('5a5a2a'), (0.03, 0.014))
        p.part(ell(0, -0.1, 0.1, 0.15), body, lambda d, p: [p.line([(-0.06, y), (0.06, y)], dust, 4, d) for y in (-0.18, -0.12, -0.06)], rim=0.014)
        for s in (-1, 1): p.part([(s * 0.02, 0.06), (s * 0.1, -0.24), (s * 0.04, -0.26), (0, 0.04)], wingc, rim=0.01)
        p.part(ell(0, 0.06, 0.08, 0.08), body, lambda d, p: p.dot(0, 0.06, 0.03, dust, d), rim=0.014)
        p.part(ell(0, 0.17, 0.07, 0.05), body, rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.05, 0.18, 0.035, 0.04), eye, rim=0.01)
make('Fish_Pit_BrimstoneShrimp', brimstone_alkali_fly, 0.5)

def sulphur_fire_beetle(p, side):
    # a fire beetle (a click beetle that glows): long and narrow, dull brown, a neck shield with pointed back corners and
    # two round lamps on it shining sulphur yellow-green, another glow under its belly, short feelers, stubs
    brown, dark, lamp, halo = C('6a4a30'), C('4a3220'), C('e8f060'), C('e8f060', 90)
    if side:
        stubs(p, [(-0.06, 0.08), (0.06, 0.08), (0.16, 0.075)], [(-0.02, 0.075), (0.1, 0.075), (0.2, 0.07)], C('4a3422'), (0.016, 0.03))
        p.part(ell(-0.12, 0.08, 0.16, 0.04), halo, rim=0.0)
        p.part(ell(-0.1, 0.0, 0.24, 0.075), brown, lambda d, p: p.line([(-0.32, -0.02), (0.12, -0.03)], dark, 2, d), rim=0.014)
        p.part([(0.12, -0.06), (0.28, -0.07), (0.32, 0.0), (0.28, 0.06), (0.12, 0.06), (0.1, 0.0)], brown,
               lambda d, p: (p.dot(0.22, -0.04, 0.045, halo, d), p.dot(0.22, -0.04, 0.026, lamp, d)), rim=0.014)
        p.part(ell(0.36, 0.0, 0.05, 0.045), dark, rim=0.012)
        p.line([(0.39, -0.03), (0.46, -0.08), (0.52, -0.09)], C('9a7a5a'), 3)
        p.eye(0.38, -0.01, 0.01, C('1a1a1a'))
    else:
        stubs(p, [(-0.1, 0.1), (0.1, 0.1), (-0.1, -0.02), (0.1, -0.02), (-0.1, -0.14), (0.1, -0.14)], [], C('4a3422'), (0.035, 0.014))
        p.part(ell(0, -0.12, 0.09, 0.26), brown, lambda d, p: p.line([(0, 0.12), (0, -0.36)], dark, 2, d), rim=0.014)
        p.part([(-0.1, 0.12), (-0.11, 0.2), (-0.07, 0.28), (0.07, 0.28), (0.11, 0.2), (0.1, 0.12)], brown,
               lambda d, p: [q for s in (-1, 1) for q in (p.dot(s * 0.06, 0.2, 0.05, halo, d), p.dot(s * 0.06, 0.2, 0.03, lamp, d))], rim=0.014)
        p.part(ell(0, 0.32, 0.05, 0.045), dark, rim=0.012)
        for s in (-1, 1):
            p.line([(s * 0.03, 0.35), (s * 0.08, 0.44), (s * 0.1, 0.5)], C('9a7a5a'), 3)
            p.eye(s * 0.035, 0.33, 0.01, C('1a1a1a'))
make('Fish_Pit_SulphurBell', sulphur_fire_beetle, 0.55)

# ------------------------------------------------------------------ redesign 56 (9 Dec): the bone choir
def choir_tuatara(p, side):
    # a tuatara: a stout, lizard-like reptile of the oldest line, bone-ivory mottled grey, a big blunt head, a crest of
    # soft pale spines down its neck and back, a thick tapering tail; dark round eyes; stubs
    bone, mottle, crest, dark = C('d8d0bc'), C('9a9488'), C('f0ece0'), C('6a645a')
    def mott(pts):
        return lambda d, p: [p.dot(x, y, r, mottle, d) for x, y, r in pts]
    if side:
        stubs(p, [(-0.14, 0.1), (0.12, 0.1)], [(-0.08, 0.09), (0.18, 0.09)], C('b0a898'), (0.03, 0.035))
        merged(p, [lambda e: ell(-0.02, 0.0, 0.24 - e, 0.09 - e, 0, 60),
                   lambda e: tube([(-0.22, 0.01), (-0.4, 0.04), (-0.58, 0.06), (-0.68, 0.06)], [0.07 - e, 0.05 - e, 0.03 - e, 0.012]),
                   lambda e: ell(0.27, -0.01, 0.1 - e, 0.07 - e, -0.05)], bone,
               mott([(-0.12, -0.02, 0.02), (0.0, 0.02, 0.025), (0.1, -0.03, 0.02), (-0.3, 0.03, 0.018), (-0.46, 0.05, 0.014), (-0.2, 0.04, 0.015)]))
        zz = []
        for k in range(10):
            x = 0.22 - k * 0.055
            zz += [(x, -0.085 + 0.006 * k), (x - 0.027, -0.05 + 0.006 * k)]
        p.line(zz, C('7a7468'), 3)
        p.line([(0.3, 0.03), (0.37, 0.02)], dark, 2)
        p.eye(0.29, -0.03, 0.017, C('1a1a1a'))
    else:
        stubs(p, [(-0.1, 0.12), (0.1, 0.12), (-0.1, -0.12), (0.1, -0.12)], [], C('b0a898'), (0.045, 0.035))
        merged(p, [lambda e: ell(0, 0.0, 0.11 - e, 0.22 - e, 0, 60),
                   lambda e: tube([(0, -0.2), (0.03, -0.38), (-0.02, -0.56), (0.0, -0.66)], [0.07 - e, 0.05 - e, 0.03 - e, 0.012]),
                   lambda e: ell(0, 0.28, 0.08 - e, 0.1 - e)], bone,
               mott([(-0.05, 0.05, 0.02), (0.05, -0.04, 0.025), (-0.04, -0.12, 0.02), (0.03, -0.3, 0.016), (0.05, 0.12, 0.018)]))
        zz = []
        for k in range(10):
            y = 0.2 - k * 0.055
            zz += [(-0.025, y), (0.025, y - 0.027)]
        p.line(zz, C('7a7468'), 3)
        for s in (-1, 1): p.eye(s * 0.05, 0.3, 0.016, C('1a1a1a'))
make('Fish_Pit_ChoirSpider', choir_tuatara, 0.55)

# ------------------------------------------------------------------ redesign 57 (9 Dec): the mirror floor
def mirror_urchin(p, side):
    # a sea urchin, flattened, silver as the floor, bumpy with white, with short, thick silver spines all over and a
    # faint shine across it; the mouth underneath. Short spines, unlike the comet urchin's long streaming ones
    silver, spine, bump, shine, dark = C('b8c0c8'), C('d8e0e8'), C('f4f6f8'), C('ffffff', 150), C('6a7480')
    if side:
        for k in range(15):
            a = math.pi + k * math.pi / 14
            x, y = 0.26 * math.cos(a), 0.15 * math.sin(a)
            p.line([(x * 0.9, y * 0.9), (x * 1.3, y * 1.3 - 0.01)], C('9aa4ae'), 7)
            p.line([(x * 0.9, y * 0.9), (x * 1.28, y * 1.28 - 0.01)], spine, 4)
        p.part(ell(0, 0.0, 0.26, 0.15, 0, 60, a0=math.pi, a1=2 * math.pi) + [(0.26, 0.04), (-0.26, 0.04)], silver,
               lambda d, p: ([p.dot(x, y, 0.016, bump, d) for x, y in ((-0.16, -0.04), (-0.08, -0.1), (0.02, -0.12), (0.12, -0.08), (0.18, -0.02), (-0.02, -0.04), (0.08, -0.02))],
                             p.line([(-0.14, -0.1), (-0.04, -0.13)], shine, 5, d)), rim=0.016)
    else:
        for k in range(24):
            a = k * 2 * math.pi / 24
            p.line([(0.2 * math.cos(a), 0.2 * math.sin(a)), (0.31 * math.cos(a + 0.05), 0.31 * math.sin(a + 0.05))], C('9aa4ae'), 7)
            p.line([(0.2 * math.cos(a), 0.2 * math.sin(a)), (0.3 * math.cos(a + 0.05), 0.3 * math.sin(a + 0.05))], spine, 4)
        p.part(ell(0, 0, 0.23, 0.23, 0, 60), silver,
               lambda d, p: ([p.dot(r * math.cos(a), r * math.sin(a), 0.016, bump, d) for r in (0.08, 0.16) for a in [k * math.pi / 5 + (0.3 if r > 0.1 else 0) for k in range(10)]],
                             [p.line([(0, 0), (0.2 * math.cos(k * 2 * math.pi / 5), 0.2 * math.sin(k * 2 * math.pi / 5))], dark, 2, d) for k in range(5)],
                             p.line([(-0.12, 0.08), (-0.02, 0.14)], shine, 6, d)), rim=0.016)
make('Fish_Pit_MirrorStar', mirror_urchin, 0.4)

def reflection_horned_frog(p, side):
    # a horned frog: a broad, flat, round frog that is mostly mouth, its skin silvered like the mirror floor with a
    # streak of shine across it, a pointed horn of eyelid over each eye; buried, only the eyes show; stubs
    silver, belly, shine, horn, line = C('a8b2bc'), C('d0d8de'), C('ffffff', 140), C('8a949e'), C('3a4048')
    if side:
        stubs(p, [(-0.16, 0.1), (0.12, 0.1)], [(-0.1, 0.09), (0.18, 0.09)], C('8a949e'), (0.04, 0.035))
        p.part(ell(0.0, 0.0, 0.3, 0.13, 0, 60, a0=math.pi, a1=2 * math.pi) + [(0.3, 0.03), (0.2, 0.09), (-0.2, 0.09), (-0.3, 0.03)], silver,
               lambda d, p: (p.line([(0.3, 0.02), (0.12, 0.04), (0.02, 0.03)], line, 3, d),
                             p.line([(-0.2, -0.06), (-0.04, -0.11)], shine, 6, d),
                             p.part([(0.04, 0.05), (0.26, 0.05), (0.18, 0.085), (-0.1, 0.085)], belly, rim=0.0)), rim=0.016)
        p.part(ell(0.15, -0.12, 0.05, 0.04), silver, rim=0.012)
        p.part([(0.11, -0.14), (0.14, -0.21), (0.18, -0.14)], horn, rim=0.008)
        p.eye(0.16, -0.12, 0.02, C('c89030'))
    else:
        stubs(p, [(-0.24, 0.1), (0.24, 0.1), (-0.22, -0.16), (0.22, -0.16)], [], C('8a949e'), (0.05, 0.04))
        p.part(ell(0, -0.02, 0.27, 0.27, 0, 60), silver,
               lambda d, p: (p.line([(-0.24, 0.12), (0, 0.24), (0.24, 0.12)], line, 3, d),
                             p.line([(-0.16, -0.06), (-0.02, 0.04)], shine, 7, d)), rim=0.016)
        for s in (-1, 1):
            p.part(ell(s * 0.11, 0.1, 0.06, 0.055), silver, rim=0.012)
            p.part([(s * 0.06, 0.12), (s * 0.13, 0.22), (s * 0.16, 0.12)], horn, rim=0.008)
            p.eye(s * 0.11, 0.09, 0.024, C('c89030'))
make('Fish_Pit_Reflection', reflection_horned_frog, 0.6)

# ------------------------------------------------------------------ redesign 58 (9 Dec): the unbottom
def unbottom_gorgonopsid(p, side):
    # a gorgonopsid: the sabre-toothed hunter from before the dinosaurs, long and low, a long deep-skulled head with two
    # great sabre teeth hanging below the jaw, a stiff tail; black, a pale violet crest down the back and a row of
    # violet lights along each side; heavy stubs
    black, crest, light, tooth, dark = C('3a3446'), C('b8a0e0'), C('c8a8ff'), C('ece4d0'), C('242030')
    if side:
        stubs(p, [(-0.24, 0.16), (0.14, 0.16)], [(-0.18, 0.15), (0.2, 0.15)], dark, (0.05, 0.06))
        merged(p, [lambda e: ell(-0.06, 0.02, 0.3 - e, 0.13 - e, 0, 80),
                   lambda e: tube([(-0.32, 0.02), (-0.5, 0.06), (-0.66, 0.1)], [0.07 - e, 0.045 - e, 0.015]),
                   lambda e: [(0.2, -0.08), (0.38, -0.1), (0.5, -0.06), (0.52, 0.02), (0.4, 0.06), (0.22, 0.08)] if e == 0 else
                             [(0.21, -0.07), (0.38, -0.09), (0.49, -0.05), (0.51, 0.01), (0.4, 0.05), (0.23, 0.07)]], black,
               lambda d, p: ([p.dot(x, 0.03 + 0.0 * x, 0.016, light, d) for x in (-0.28, -0.18, -0.08, 0.02, 0.12)],
                             p.line([(0.3, 0.02), (0.5, 0.0)], dark, 3, d)), rim=0.02)
        p.line([(0.3, -0.085), (0.16, -0.1), (0.0, -0.105), (-0.16, -0.1), (-0.3, -0.07), (-0.42, -0.02)], crest, 7)
        p.part([(0.38, 0.03), (0.42, 0.19), (0.47, 0.03)], tooth, rim=0.01)
        p.eye(0.4, -0.05, 0.016, light)
    else:
        stubs(p, [(-0.14, -0.18), (0.14, -0.18), (-0.14, 0.12), (0.14, 0.12)], [], dark, (0.045, 0.035))
        merged(p, [lambda e: ell(0, -0.04, 0.14 - e, 0.3 - e, 0, 80),
                   lambda e: tube([(0, -0.3), (0.03, -0.5), (0.0, -0.66)], [0.07 - e, 0.045 - e, 0.015]),
                   lambda e: ell(0, 0.34, 0.08 - e, 0.17 - e)], black,
               lambda d, p: [p.dot(s * 0.11, y, 0.016, light, d) for s in (-1, 1) for y in (-0.22, -0.12, -0.02, 0.08)], rim=0.02)
        p.line([(0, 0.2), (0, -0.04), (0.01, -0.28), (0.02, -0.46)], crest, 7)
        for s in (-1, 1):
            p.part([(s * 0.02, 0.44), (s * 0.05, 0.58), (s * 0.08, 0.44)], tooth, rim=0.01)
            p.eye(s * 0.045, 0.36, 0.016, light)
make('Fish_Pit_UnbottomWyrm', unbottom_gorgonopsid, 0.75)

# ------------------------------------------------------------------ redesign 59 (9 Dec): the glowing curtain
def veil_gossamer_worm(p, side):
    # a gossamer worm (Tomopteris): a clear, flat, ribbon of a swimming worm with a row of leaf-like paddles down each
    # side, each tipped with a violet light, two long swept-back feelers at the head and a thin tail
    clear, paddle, light, feel = C('c8c0e8', 210), C('b8a8e8', 200), C('d8b8ff'), C('a898d8')
    if side:
        xs = [-0.32 + k * 0.07 for k in range(9)]
        for x in xs:
            p.part([(x - 0.035, 0.0), (x - 0.03, 0.15), (x + 0.04, 0.15), (x + 0.035, 0.0)], paddle, lambda d, p, x=x: p.dot(x + 0.005, 0.12, 0.024, light, d), rim=0.006)
        p.part(tube([(-0.56, 0.02), (-0.4, 0.01), (-0.1, 0.0), (0.3, 0.0)], [0.012, 0.035, 0.06, 0.06]), clear, rim=0.01)
        p.part(ell(0.33, -0.005, 0.06, 0.05), clear, rim=0.01)
        for dy in (-0.02, 0.02):
            p.line([(0.34, dy), (0.2, dy * 4 - 0.06), (-0.1, dy * 6 - 0.12)], feel, 3)
    else:
        ys = [-0.28 + k * 0.065 for k in range(9)]
        for y in ys:
            for s in (-1, 1):
                p.part([(s * 0.03, y - 0.03), (s * 0.17, y - 0.03), (s * 0.18, y + 0.03), (s * 0.03, y + 0.03)], paddle,
                       lambda d, p, s=s, y=y: p.dot(s * 0.14, y, 0.024, light, d), rim=0.006)
        p.part(tube([(0, -0.52), (0, -0.36), (0, -0.06), (0, 0.3)], [0.012, 0.035, 0.06, 0.06]), clear, rim=0.01)
        p.part(ell(0, 0.33, 0.055, 0.06), clear, rim=0.01)
        for s in (-1, 1):
            p.line([(s * 0.02, 0.35), (s * 0.18, 0.24), (s * 0.3, 0.0)], feel, 3)
make('Fish_Pit_VeilJelly', veil_gossamer_worm, 0.5)

def cloak_spectral_bat(p, side):
    # a spectral bat: a big hunting bat, blood-red, with broad dark wings it folds round itself like a cloak, huge ears,
    # a leaf of skin on its nose and small fierce eyes; drawn with the cloak open, as it drops on what drifts close
    fur, wingc, vein, ear, dark = C('8a2a24'), C('4a1a1c'), C('6a2a2a'), C('a03a30'), C('1a0a0a')
    if side:
        p.part([(-0.04, -0.04), (-0.18, -0.36), (-0.3, -0.3), (-0.42, -0.34), (-0.46, -0.16), (-0.36, -0.04), (-0.12, 0.04)], wingc,
               lambda d, p: [p.line([(-0.06, -0.02), (x, y)], vein, 3, d) for x, y in ((-0.18, -0.34), (-0.3, -0.29), (-0.44, -0.2))], rim=0.014)
        merged(p, [lambda e: ell(-0.02, 0.02, 0.16 - e, 0.08 - e, 0, 60), lambda e: ell(0.16, -0.01, 0.07 - e, 0.06 - e)], fur)
        p.part([(0.12, -0.05), (0.12, -0.16), (0.18, -0.07)], ear, rim=0.01)
        p.part([(0.21, -0.04), (0.24, -0.1), (0.25, -0.03)], ear, rim=0.008)
        p.eye(0.19, -0.02, 0.011, C('e0a020'))
        p.dot(0.23, 0.02, 0.01, dark)
    else:
        for s in (-1, 1):
            p.part([(s * 0.06, 0.1), (s * 0.3, 0.2), (s * 0.48, 0.12), (s * 0.44, -0.02), (s * 0.36, -0.12), (s * 0.22, -0.06), (s * 0.12, -0.16), (s * 0.05, -0.12)], wingc,
                   lambda d, p, s=s: [p.line([(s * 0.06, 0.06), (s * x, y)], vein, 3, d) for x, y in ((0.3, 0.19), (0.46, 0.1), (0.36, -0.1))], rim=0.014)
        merged(p, [lambda e: ell(0, -0.02, 0.08 - e, 0.15 - e, 0, 60), lambda e: ell(0, 0.15, 0.06 - e, 0.06 - e)], fur)
        for s in (-1, 1):
            p.part([(s * 0.02, 0.18), (s * 0.08, 0.3), (s * 0.08, 0.18)], ear, rim=0.01)
            p.eye(s * 0.025, 0.17, 0.01, C('e0a020'))
        p.part([(-0.015, 0.2), (0, 0.25), (0.015, 0.2)], ear, rim=0.006)
make('Fish_Pit_CloakSquid', cloak_spectral_bat, 0.55)

# ------------------------------------------------------------------ redesign 60 (9 Dec): the brine lake
def brine_fire_ant(p, side):
    # a fire ant: a red-brown head and body, a darker swollen hind end with a sting, a narrow waist with two little
    # knots, elbowed feelers; stubs. (They float on the brine in rafts of thousands, legs locked.)
    red, gaster, dark, feel = C('b04a28'), C('6a2418'), C('3a140c'), C('d07050')
    if side:
        stubs(p, [(-0.02, 0.07), (0.06, 0.07), (0.14, 0.07)], [(0.02, 0.065), (0.1, 0.065), (0.18, 0.065)], C('8a3a20'), (0.014, 0.035))
        p.part(ell(-0.2, 0.0, 0.13, 0.09, 0.1), gaster, lambda d, p: [p.line([(x, -0.07), (x, 0.07)], dark, 3, d) for x in (-0.24, -0.16)], rim=0.014)
        p.part([(-0.33, 0.04), (-0.38, 0.08), (-0.33, 0.06)], dark, rim=0.006)
        for x in (-0.06, -0.01): p.part(ell(x, -0.01, 0.025, 0.035), red, rim=0.01)
        p.part(ell(0.09, -0.01, 0.08, 0.05, -0.1), red, rim=0.012)
        p.part(ell(0.24, -0.02, 0.07, 0.065), red, rim=0.012)
        p.line([(0.27, -0.06), (0.32, -0.16), (0.42, -0.14)], feel, 3)
        p.part([(0.3, 0.0), (0.35, 0.03), (0.3, 0.04)], dark, rim=0.006)
        p.eye(0.27, -0.03, 0.012, C('1a1a1a'))
    else:
        stubs(p, [(-0.08, 0.08), (0.08, 0.08), (-0.09, 0.02), (0.09, 0.02), (-0.08, -0.04), (0.08, -0.04)], [], C('8a3a20'), (0.035, 0.014))
        p.part(ell(0, -0.22, 0.1, 0.13), gaster, lambda d, p: [p.line([(-0.08, y), (0.08, y)], dark, 3, d) for y in (-0.26, -0.18)], rim=0.014)
        for y in (-0.08, -0.03): p.part(ell(0, y, 0.03, 0.025), red, rim=0.01)
        p.part(ell(0, 0.05, 0.05, 0.08), red, rim=0.012)
        p.part(ell(0, 0.19, 0.07, 0.07), red, rim=0.012)
        for s in (-1, 1):
            p.line([(s * 0.04, 0.24), (s * 0.12, 0.32), (s * 0.1, 0.42)], feel, 3)
            p.eye(s * 0.05, 0.21, 0.012, C('1a1a1a'))
make('Fish_Pit_BrineShrimp', brine_fire_ant, 0.35)

def brine_sanderling(p, side):
    # a sanderling: a small round shorebird, pale grey above, white below blushed brine-pink, a black patch at the bend of
    # the wing, a short straight black bill, black eye; dark stubs
    grey, white, pink, black = C('a8a8a4'), C('f4f0ee'), C('f0d4d0'), C('1e1e1e')
    if side:
        stubs(p, [(0.0, 0.11)], [(0.05, 0.105)], C('3a3a3a'), (0.018, 0.04))
        merged(p, [lambda e: ell(-0.02, 0.0, 0.17 - e, 0.1 - e, -0.08, 60), lambda e: ell(0.15, -0.06, 0.07 - e, 0.065 - e)], pink,
               lambda d, p: p.line([(-0.1, 0.05), (0.08, 0.05)], white, 10, d))
        p.part([(0.0, -0.09), (-0.28, -0.05), (-0.1, 0.02), (0.08, -0.02)], grey, rim=0.01)
        p.part(ell(0.15, -0.09, 0.06, 0.035), grey, rim=0.0)
        p.part(ell(0.05, -0.03, 0.03, 0.022), black, rim=0.006)
        p.part([(0.21, -0.07), (0.34, -0.06), (0.21, -0.045)], black, rim=0.006)
        p.eye(0.17, -0.08, 0.011, C('0a0a0a'))
    else:
        stubs(p, [(-0.05, 0.0), (0.05, 0.0)], [], C('3a3a3a'), (0.025, 0.025))
        p.part([(-0.04, -0.14), (0, -0.25), (0.04, -0.14)], grey, rim=0.01)
        p.part(ell(0, -0.02, 0.1, 0.16), grey, rim=0.014)
        for s2 in (-1, 1): p.part(ell(s2 * 0.075, 0.05, 0.02, 0.02), black, rim=0.0)
        p.part(ell(0, 0.15, 0.065, 0.065), grey, rim=0.012)
        p.part([(-0.012, 0.2), (0, 0.33), (0.012, 0.2)], black, rim=0.006)
        for s2 in (-1, 1): p.eye(s2 * 0.04, 0.16, 0.01, C('0a0a0a'))
make('Fish_Pit_BrineCrab', brine_sanderling, 0.5)

def brine_basilisk(p, side):
    # a basilisk lizard: slender, grey-green salted white, a tall crest on the back of its head, a sail down its back and
    # another on its long tail, big hind stubs it runs across the water on; a pale stripe down the side
    body, crest, stripe, dark = C('7a8a78'), C('9aaa94'), C('dce0d0'), C('3a4438')
    if side:
        stubs(p, [(-0.14, 0.08), (0.12, 0.07)], [(-0.08, 0.075), (0.16, 0.065)], C('5a6a58'), (0.03, 0.04))
        p.part([(-0.2, -0.04), (-0.32, -0.16), (-0.46, -0.08), (-0.56, 0.0), (-0.3, 0.0)], crest, rim=0.01)
        p.part([(-0.12, -0.04), (-0.06, -0.18), (0.04, -0.2), (0.12, -0.06)], crest, rim=0.01)
        merged(p, [lambda e: ell(-0.02, 0.0, 0.17 - e, 0.06 - e), lambda e: tube([(-0.16, 0.0), (-0.4, 0.02), (-0.7, 0.05)], [0.05 - e, 0.03 - e, 0.01]),
                   lambda e: ell(0.2, -0.02, 0.07 - e, 0.045 - e)], body,
               lambda d, p: p.line([(-0.12, 0.02), (0.16, 0.01)], stripe, 4, d))
        p.part([(0.17, -0.05), (0.13, -0.16), (0.21, -0.06)], crest, rim=0.008)
        p.eye(0.22, -0.03, 0.012, C('c8a020'))
    else:
        stubs(p, [(-0.09, -0.12), (0.09, -0.12), (-0.08, 0.1), (0.08, 0.1)], [], C('5a6a58'), (0.04, 0.03))
        merged(p, [lambda e: ell(0, 0.0, 0.065 - e, 0.17 - e), lambda e: tube([(0, -0.16), (0.03, -0.4), (0.0, -0.68)], [0.05 - e, 0.03 - e, 0.01]),
                   lambda e: ell(0, 0.22, 0.05 - e, 0.07 - e)], body,
               lambda d, p: (p.line([(0, 0.12), (0, -0.14)], crest, 7, d), p.line([(0.0, -0.2), (0.02, -0.42)], crest, 5, d)))
        p.line([(0, 0.2), (0, 0.27)], crest, 6)
        for s in (-1, 1): p.eye(s * 0.035, 0.24, 0.012, C('c8a020'))
make('Fish_Pit_BrineSkater', brine_basilisk, 0.55)

# ------------------------------------------------------------------ redesign 61 (9 Dec): the sponge cathedral
def lattice_carrier_shell(p, side):
    # a carrier shell (Xenophora): a sea snail with a low cone of a shell that it cements things onto as it grows; this
    # one wears broken pieces of glass sponge, pale lattice sticking out all round the rim; a pale foot, a long snout
    shell, latt, grid, foot, dark = C('b8a890'), C('e8ecec'), C('a8b4b8'), C('e0c8b8'), C('6a5a48')
    if side:
        p.part(ell(0.0, 0.07, 0.24, 0.04), foot, rim=0.012)
        p.part(tube([(0.18, 0.06), (0.3, 0.05), (0.36, 0.06)], [0.025, 0.02, 0.016]), foot, rim=0.01)
        p.line([(0.2, 0.04), (0.26, -0.04)], foot, 4)
        for x0, y0, a in ((-0.3, 0.0, 0.3), (-0.2, -0.1, 0.6), (0.18, -0.08, -0.5), (0.28, 0.0, -0.25), (-0.04, -0.2, 0.0)):
            ca, sa = math.cos(a), math.sin(a)
            pts = [(x0 + u * ca - v * sa, y0 + u * sa + v * ca) for u, v in ((-0.1, -0.055), (0.1, -0.055), (0.1, 0.055), (-0.1, 0.055))]
            p.part(pts, latt, lambda d, p, x0=x0, y0=y0, ca=ca, sa=sa: [p.line([(x0 + u * ca - v * sa, y0 + u * sa + v * ca) for u, v in seg], grid, 2, d)
                                                                       for seg in (((-0.05, -0.055), (-0.05, 0.055)), ((0.0, -0.055), (0.0, 0.055)), ((0.05, -0.055), (0.05, 0.055)), ((-0.1, 0.0), (0.1, 0.0)))], rim=0.008)
        p.part([(-0.26, 0.05), (-0.16, -0.06), (-0.04, -0.16), (0.04, -0.17), (0.14, -0.08), (0.24, 0.05)], shell,
               lambda d, p: [p.line([(-0.2 + k * 0.05, 0.03 - k * 0.04), (0.2 - k * 0.05, 0.03 - k * 0.04)], dark, 2, d) for k in range(3)], rim=0.014)
        p.eye(0.27, -0.03, 0.01, C('1a1a1a'))
    else:
        p.part(tube([(0, 0.2), (0, 0.32), (0.02, 0.38)], [0.03, 0.022, 0.016]), foot, rim=0.01)
        for s in (-1, 1): p.line([(s * 0.04, 0.2), (s * 0.12, 0.3)], foot, 4)
        for k in range(8):
            a = k * 2 * math.pi / 8 + 0.2
            cx, cy = 0.27 * math.cos(a), 0.27 * math.sin(a)
            ca, sa = math.cos(a), math.sin(a)
            pts = [(cx + u * ca - v * sa, cy + u * sa + v * ca) for u, v in ((-0.1, -0.06), (0.1, -0.06), (0.1, 0.06), (-0.1, 0.06))]
            p.part(pts, latt, lambda d, p, cx=cx, cy=cy, ca=ca, sa=sa: [p.line([(cx + u * ca - v * sa, cy + u * sa + v * ca) for u, v in seg], grid, 2, d)
                                                                       for seg in (((-0.05, -0.06), (-0.05, 0.06)), ((0.0, -0.06), (0.0, 0.06)), ((0.05, -0.06), (0.05, 0.06)), ((-0.1, 0.0), (0.1, 0.0)))], rim=0.008)
        p.part(ell(0, 0, 0.22, 0.22, 0, 60), shell,
               lambda d, p: ([p.line(ell(0, 0, r, r, 0, 30), dark, 2, d) for r in (0.08, 0.15)],
                             [p.part([(x - 0.04, y - 0.025), (x + 0.04, y - 0.025), (x + 0.04, y + 0.025), (x - 0.04, y + 0.025)], latt, rim=0.006) for x, y in ((0.05, 0.1), (-0.1, -0.04), (0.08, -0.12))]), rim=0.014)
make('Fish_Pit_LatticeCrab', lattice_carrier_shell, 0.62)

# ------------------------------------------------------------------ redesign 62 (9 Dec): the ship graveyard
def barnacle_desmostylus(p, side):
    # a desmostylus: a heavy, hippo-like grazer of the shallows, all barrel and head, with a long low snout, short tusks
    # pointing forward and down from both jaws, little eyes and ears high up; dull grey-brown, crusted with pale barnacles
    # and weed on the back; stubs
    hide, belly, tusk, barn, weed, dark = C('6e665c'), C('8a8278'), C('ece4cc'), C('d8d4c4'), C('5a7040'), C('3a342e')
    if side:
        stubs(p, [(-0.2, 0.15), (0.12, 0.15)], [(-0.14, 0.14), (0.18, 0.14)], dark, (0.045, 0.05))
        merged(p, [lambda e: ell(-0.06, 0.0, 0.3 - e, 0.16 - e, 0, 60), lambda e: ell(0.28, 0.02, 0.13 - e, 0.09 - e, 0.15),
                   lambda e: ell(0.4, 0.06, 0.07 - e, 0.06 - e)], hide,
               lambda d, p: (p.line([(-0.28, 0.1), (0.2, 0.1)], belly, 10, d), p.line([(-0.25, -0.12), (-0.05, -0.15), (0.1, -0.12)], weed, 5, d)))
        for x, y, r in ((-0.2, -0.1, 0.028), (-0.1, -0.13, 0.024), (0.02, -0.12, 0.03), (0.12, -0.08, 0.022), (-0.28, -0.03, 0.02), (0.26, -0.04, 0.018)):
            p.dot(x, y, r * 1.2, barn)
            p.dot(x, y - r * 0.2, r * 0.4, C('8a8270'))
        p.line([(0.4, 0.07), (0.49, 0.13)], tusk, 7)
        p.line([(0.42, 0.1), (0.5, 0.17)], tusk, 7)
        p.part(ell(0.23, -0.07, 0.02, 0.028), hide, rim=0.006)
        p.eye(0.3, -0.03, 0.013, C('1a1410'))
    else:
        stubs(p, [(-0.15, -0.14), (0.15, -0.14), (-0.15, 0.1), (0.15, 0.1)], [], dark, (0.05, 0.04))
        merged(p, [lambda e: ell(0, -0.04, 0.17 - e, 0.28 - e, 0, 60), lambda e: ell(0, 0.27, 0.1 - e, 0.12 - e),
                   lambda e: ell(0, 0.38, 0.07 - e, 0.06 - e)], hide,
               lambda d, p: p.line([(-0.06, -0.2), (0.0, 0.0), (0.06, 0.12)], weed, 6, d))
        for x, y, r in ((-0.08, -0.16, 0.03), (0.07, -0.08, 0.028), (-0.05, 0.04, 0.026), (0.09, 0.1, 0.022), (0.02, -0.24, 0.022), (-0.1, -0.02, 0.02)):
            p.dot(x, y, r * 1.2, barn)
            p.dot(x, y, r * 0.4, C('8a8270'))
        for s in (-1, 1):
            p.line([(s * 0.035, 0.4), (s * 0.06, 0.49)], tusk, 7)
            p.part(ell(s * 0.08, 0.22, 0.025, 0.02), hide, rim=0.006)
            p.eye(s * 0.06, 0.3, 0.012, C('1a1410'))
make('Fish_Pit_BarnacleTurtle', barnacle_desmostylus, 0.85)

def wreck_potoo(p, side):
    # a potoo: a night bird, ash-grey mottled like old wood, with a big flat head, a tiny bill over an enormous gape,
    # huge round eyes that shine cold blue, long broad wings and a long tail; drawn sailing, wings out
    wood, light, dark, eyec = C('8a8478'), C('b4ae9e'), C('4a463e'), C('a8d8f0')
    if side:
        p.part([(-0.12, -0.02), (-0.42, -0.04), (-0.46, 0.06), (-0.12, 0.06)], wood, lambda d, p: p.line([(-0.18, 0.02), (-0.4, 0.01)], dark, 3, d), rim=0.01)
        merged(p, [lambda e: ell(-0.02, 0.0, 0.16 - e, 0.08 - e, -0.05), lambda e: ell(0.15, -0.03, 0.08 - e, 0.075 - e)], wood,
               lambda d, p: [p.line([(x, -0.04), (x + 0.03, 0.04)], dark, 3, d) for x in (-0.12, -0.06, 0.0, 0.06)])
        p.part([(0.04, -0.03), (-0.06, -0.3), (-0.18, -0.36), (-0.14, -0.2), (-0.1, -0.02)], light,
               lambda d, p: [p.line([(0.0, -0.04), (-0.12 + k * 0.04, -0.32 + k * 0.02)], dark, 2, d) for k in range(3)], rim=0.01)
        p.part([(0.2, -0.01), (0.24, 0.0), (0.21, 0.02)], dark, rim=0.004)
        p.line([(0.12, 0.02), (0.22, 0.01)], dark, 3)
        p.part(ell(0.16, -0.05, 0.035, 0.035), eyec, rim=0.008)
        p.dot(0.165, -0.05, 0.015, C('101820'))
        p.dot(0.155, -0.06, 0.007, C('ffffff'))
    else:
        p.part([(-0.05, -0.12), (-0.07, -0.42), (0.07, -0.42), (0.05, -0.12)], wood,
               lambda d, p: [p.line([(-0.05, y), (0.05, y)], dark, 3, d) for y in (-0.2, -0.28, -0.36)], rim=0.01)
        for s in (-1, 1):
            p.part([(s * 0.06, 0.06), (s * 0.3, 0.1), (s * 0.48, 0.02), (s * 0.44, -0.04), (s * 0.24, -0.04), (s * 0.06, -0.08)], light,
                   lambda d, p, s=s: [p.line([(s * 0.1, 0.02), (s * (0.24 + k * 0.08), 0.06 - k * 0.04)], dark, 2, d) for k in range(3)], rim=0.01)
        merged(p, [lambda e: ell(0, -0.02, 0.08 - e, 0.15 - e), lambda e: ell(0, 0.15, 0.085 - e, 0.07 - e)], wood,
               lambda d, p: p.line([(0, 0.08), (0, -0.14)], dark, 3, d))
        for s in (-1, 1):
            p.part(ell(s * 0.05, 0.17, 0.032, 0.032), eyec, rim=0.008)
            p.dot(s * 0.05, 0.17, 0.014, C('101820'))
        p.part([(-0.012, 0.21), (0, 0.24), (0.012, 0.21)], dark, rim=0.004)
make('Fish_Pit_WreckWraith', wreck_potoo, 0.7)

# ------------------------------------------------------------------ redesign 64 (9 Dec): the pearl beds
def pearl_oystercatcher(p, side):
    # an oystercatcher: a stocky black-and-white shorebird with a long straight blade of an orange-red bill for prising
    # clams open, a red eye ringed orange, a white wing bar, pink stubs; this one's white is pearly
    black, white, bill, legs, bar = C('1e1e22'), C('f2eee8'), C('e8582a'), C('e0a0a0'), C('e8e4dc')
    if side:
        stubs(p, [(-0.02, 0.12)], [(0.04, 0.115)], legs, (0.022, 0.045))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.19 - e, 0.1 - e, -0.05, 60), lambda e: ell(0.16, -0.06, 0.075 - e, 0.07 - e)], white,
               lambda d, p: None)
        p.part([(0.22, -0.1), (0.1, -0.13), (-0.1, -0.08), (-0.34, -0.03), (-0.22, 0.03), (0.0, 0.0), (0.1, 0.0), (0.22, -0.02)], black, rim=0.01)
        p.line([(-0.2, -0.02), (0.0, -0.04)], bar, 5)
        p.part([(0.2, -0.095), (0.46, -0.055), (0.46, -0.03), (0.2, -0.035)], bill, rim=0.0)
        p.part(ell(0.17, -0.08, 0.02, 0.02), bill, rim=0.004)
        p.dot(0.17, -0.08, 0.011, C('c01818'))
    else:
        stubs(p, [(-0.05, 0.0), (0.05, 0.0)], [], legs, (0.025, 0.025))
        p.part([(-0.05, -0.16), (0, -0.3), (0.05, -0.16)], black, rim=0.01)
        p.part(ell(0, -0.02, 0.11, 0.17), black, lambda d, p: [p.line([(s * 0.07, -0.1), (s * 0.08, 0.06)], bar, 5, d) for s in (-1, 1)], rim=0.014)
        p.part(ell(0, 0.16, 0.07, 0.07), black, rim=0.012)
        p.part([(-0.03, 0.2), (-0.012, 0.46), (0.012, 0.46), (0.03, 0.2)], bill, rim=0.0)
        for s2 in (-1, 1):
            p.dot(s2 * 0.045, 0.17, 0.016, bill)
            p.dot(s2 * 0.045, 0.17, 0.009, C('c01818'))
make('Fish_Pit_PearlStar', pearl_oystercatcher, 0.7)

# ------------------------------------------------------------------ redesign 65 (9 Dec): the prism caves
def glass_springhare(p, side):
    # a springhare: a rodent built like a little kangaroo, big haunches and hind stubs, tiny fore stubs, long ears,
    # huge dark eyes, a long bushy tail tipped black; this one's fur is so pale it looks spun from glass, and glows pink
    fur, glow, inner, tip, dark = C('ece4ec'), C('f4b8d8'), C('f0c0d0'), C('2a2228'), C('8a7a88')
    if side:
        stubs(p, [(-0.1, 0.14), (0.12, 0.08)], [(-0.04, 0.14)], dark, (0.06, 0.03))
        p.part(tube([(-0.18, 0.02), (-0.36, 0.0), (-0.5, -0.04)], [0.06, 0.065, 0.06]), fur, rim=0.01)
        p.part(ell(-0.36, 0.0, 0.1, 0.03), glow, rim=0.0)
        p.part(ell(-0.53, -0.05, 0.07, 0.055), tip, rim=0.008)
        merged(p, [lambda e: ell(-0.06, 0.02, 0.16 - e, 0.12 - e, -0.2, 60), lambda e: ell(-0.1, 0.06, 0.1 - e, 0.09 - e),
                   lambda e: ell(0.13, -0.08, 0.08 - e, 0.07 - e)], fur,
               None)
        p.part(ell(-0.08, 0.03, 0.12, 0.05, -0.25), glow, rim=0.0)
        p.part([(0.07, -0.12), (-0.02, -0.3), (0.08, -0.32), (0.15, -0.13)], fur, rim=0.008)
        p.dot(0.21, -0.07, 0.012, C('c08898'))
        p.eye(0.15, -0.09, 0.022, C('140c10'))
    else:
        stubs(p, [(-0.1, -0.08), (0.1, -0.08)], [], dark, (0.035, 0.06))
        p.part(tube([(0, -0.14), (0.02, -0.34), (0.0, -0.5)], [0.06, 0.065, 0.06]), fur, rim=0.01)
        p.part(ell(0.01, -0.33, 0.03, 0.1), glow, rim=0.0)
        p.part(ell(0, -0.53, 0.055, 0.07), tip, rim=0.008)
        merged(p, [lambda e: ell(0, -0.02, 0.12 - e, 0.16 - e, 0, 60), lambda e: ell(0, 0.17, 0.075 - e, 0.08 - e)], fur,
               None)
        p.part(ell(0, -0.03, 0.06, 0.11), glow, rim=0.0)
        for s in (-1, 1):
            p.part([(s * 0.02, 0.18), (s * 0.08, 0.36), (s * 0.16, 0.33), (s * 0.08, 0.15)], fur, rim=0.008)
            p.eye(s * 0.05, 0.2, 0.02, C('140c10'))
make('Fish_Pit_GlassSquid', glass_springhare, 0.6)

# ------------------------------------------------------------------ redesign 67 (9 Dec): the leviathan's road
def bone_giant_petrel(p, side):
    # a giant petrel (the pale form): a big heavy seabird, bone-white flecked grey, long narrow wings folded along its
    # back, a massive pale horn-coloured hooked bill with a tube nostril along the top, a dark eye; grey stubs
    white, fleck, wing, bill, tube_c, legs = C('e8e4da'), C('a8a498'), C('c8c4b8'), C('e0cc98'), C('c8b480'), C('8a8478')
    if side:
        stubs(p, [(-0.02, 0.13)], [(0.05, 0.125)], legs, (0.03, 0.04))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.22 - e, 0.12 - e, -0.05, 60), lambda e: ell(0.2, -0.06, 0.09 - e, 0.08 - e)], white,
               lambda d, p: [p.dot(x, y, 0.012, fleck, d) for x, y in ((-0.14, 0.04), (-0.06, 0.07), (0.04, 0.05), (0.12, 0.0), (0.2, -0.1), (-0.2, 0.0))])
        p.part([(0.12, -0.06), (-0.04, -0.1), (-0.3, -0.07), (-0.46, -0.02), (-0.28, 0.02), (0.06, 0.0)], wing,
               lambda d, p: [p.line([(0.0, -0.06 + k * 0.02), (-0.36, -0.03 + k * 0.012)], fleck, 2, d) for k in range(3)], rim=0.01)
        p.part([(0.26, -0.11), (0.42, -0.08), (0.46, -0.04), (0.42, -0.02), (0.4, -0.04), (0.26, -0.02)], bill, rim=0.008)
        p.part([(0.27, -0.11), (0.36, -0.1), (0.36, -0.075), (0.27, -0.08)], tube_c, rim=0.0)
        p.eye(0.22, -0.09, 0.013, C('201c18'))
    else:
        stubs(p, [(-0.06, -0.02), (0.06, -0.02)], [], legs, (0.03, 0.03))
        for s in (-1, 1):
            p.part([(s * 0.08, 0.1), (s * 0.16, 0.02), (s * 0.14, -0.2), (s * 0.04, -0.42), (s * 0.02, -0.2)], wing, rim=0.01)
        merged(p, [lambda e: ell(0, -0.02, 0.13 - e, 0.2 - e), lambda e: ell(0, 0.2, 0.08 - e, 0.08 - e)], white,
               lambda d, p: [p.dot(x, y, 0.012, fleck, d) for x, y in ((-0.06, 0.08), (0.05, 0.02), (-0.03, -0.1), (0.07, -0.14))])
        p.part([(-0.035, 0.26), (-0.025, 0.42), (0, 0.45), (0.025, 0.42), (0.035, 0.26)], bill, rim=0.0)
        p.part([(-0.015, 0.27), (-0.012, 0.36), (0.012, 0.36), (0.015, 0.27)], tube_c, rim=0.0)
        for s in (-1, 1): p.eye(s * 0.05, 0.22, 0.012, C('201c18'))
make('Fish_Pit_BoneScorpion', bone_giant_petrel, 0.75)

# ------------------------------------------------------------------ redesign 68 (9 Dec): the hollow moon
def silver_moonrat(p, side):
    # a moonrat (a gymnure, a hedgehog without spines): rat-shaped, a long pointed white face and forequarters, a silver-
    # grey body, small round bare ears, little dark eyes, a long naked scaly tail; stubs
    grey, white, tail, ear, dark = C('9a9aa0'), C('eeeeec'), C('c8b4b0'), C('d8c4c4'), C('5a5a60')
    if side:
        stubs(p, [(-0.12, 0.1), (0.1, 0.1)], [(-0.06, 0.095), (0.15, 0.095)], dark, (0.03, 0.03))
        p.part(tube([(-0.22, 0.04), (-0.42, 0.06), (-0.62, 0.02)], [0.035, 0.022, 0.008]), tail,
               lambda d, p: [p.line([(x, 0.03), (x, 0.07)], C('a08c88'), 2, d) for x in (-0.28, -0.36, -0.44, -0.52)], rim=0.008)
        merged(p, [lambda e: ell(-0.04, 0.0, 0.2 - e, 0.1 - e), lambda e: ell(0.17, -0.02, 0.09 - e, 0.07 - e),
                   lambda e: tube([(0.2, -0.01), (0.34, 0.01)], [0.05 - e, 0.02 - e])], grey, None)
        p.part([(0.02, -0.09), (0.14, -0.09), (0.25, -0.04), (0.35, 0.01), (0.22, 0.05), (0.04, 0.09), (0.08, 0.0)], white, rim=0.0)
        p.part(ell(0.13, -0.1, 0.03, 0.03), ear, rim=0.006)
        p.dot(0.35, 0.01, 0.012, C('3a3030'))
        p.eye(0.2, -0.04, 0.011, C('101010'))
    else:
        stubs(p, [(-0.09, -0.1), (0.09, -0.1), (-0.09, 0.08), (0.09, 0.08)], [], dark, (0.035, 0.03))
        p.part(tube([(0, -0.18), (0.03, -0.4), (0.0, -0.62)], [0.035, 0.022, 0.008]), tail, rim=0.008)
        merged(p, [lambda e: ell(0, -0.02, 0.1 - e, 0.19 - e), lambda e: ell(0, 0.17, 0.07 - e, 0.09 - e),
                   lambda e: tube([(0, 0.2), (0, 0.34)], [0.045 - e, 0.015 - e])], grey, None)
        p.part([(-0.08, 0.06), (-0.06, 0.2), (-0.015, 0.34), (0.015, 0.34), (0.06, 0.2), (0.08, 0.06)], white, rim=0.0)
        for s in (-1, 1):
            p.part(ell(s * 0.07, 0.16, 0.03, 0.03), ear, rim=0.006)
            p.eye(s * 0.035, 0.22, 0.01, C('101010'))
        p.dot(0, 0.34, 0.012, C('3a3030'))
make('Fish_Pit_MoonSpider', silver_moonrat, 0.65)

def crater_lugworm(p, side):
    # a lugworm: a fat soft worm, thick and sandy-pink at the head end, a middle ringed and tufted each side with red
    # feathery gills, a thin sand-filled tail; dusted moon-grey
    head, mid, tailc, gill, ring = C('b8a098'), C('a88c88'), C('a8a098'), C('c83a3a'), C('8a7470')
    if side:
        p.part(tube([(-0.08, 0.02), (-0.28, 0.04), (-0.46, 0.02)], [0.06, 0.045, 0.035]), tailc,
               lambda d, p: [p.line([(x, 0.0), (x, 0.07)], ring, 2, d) for x in (-0.2, -0.28, -0.36, -0.42)], rim=0.01)
        p.part(tube([(0.3, 0.0), (0.1, -0.02), (-0.1, 0.02)], [0.085, 0.09, 0.07]), head,
               lambda d, p: [p.line([(x, -0.07), (x, 0.08)], ring, 2, d) for x in (0.2, 0.12, 0.04, -0.04)], rim=0.012)
        for x in (0.14, 0.08, 0.02, -0.04, -0.1):
            p.dot(x, -0.08, 0.022, gill)
        p.part(ell(0.33, 0.0, 0.035, 0.04), C('c8aaa0'), rim=0.008)
    else:
        p.part(tube([(0.0, -0.08), (0.02, -0.28), (0.0, -0.46)], [0.06, 0.045, 0.035]), tailc,
               lambda d, p: [p.line([(-0.05, y), (0.05, y)], ring, 2, d) for y in (-0.2, -0.28, -0.36, -0.42)], rim=0.01)
        for y in (0.14, 0.08, 0.02, -0.04, -0.1):
            for s in (-1, 1): p.dot(s * 0.1, y, 0.022, gill)
        p.part(tube([(0, 0.3), (0, 0.1), (0, -0.1)], [0.085, 0.09, 0.07]), head,
               lambda d, p: [p.line([(-0.08, y), (0.08, y)], ring, 2, d) for y in (0.2, 0.12, 0.04, -0.04)], rim=0.012)
        p.part(ell(0, 0.33, 0.04, 0.035), C('c8aaa0'), rim=0.008)
make('Fish_Pit_CraterCrab', crater_lugworm, 0.55)

# ------------------------------------------------------------------ redesign 69 (9 Dec): the black maw
def maw_solifuge(p, side):
    # a solifuge (a camel spider): not a spider; a hairy pale-tan body in two parts, a fat ribbed hind end and a round
    # head, with two enormous forward jaws, each a pair of pincers stacked, and two long thick palps held out in front
    # like arms; red marks on the jaws and back; stubs
    tan, hind, jaw, red, palp, dark = C('d8c49c'), C('c8b088'), C('e8d8b8'), C('b03a2a'), C('d0bc94'), C('6a5a40')
    if side:
        stubs(p, [(-0.14, 0.08), (-0.02, 0.08), (0.08, 0.08)], [(-0.08, 0.075), (0.03, 0.075), (0.12, 0.075)], dark, (0.025, 0.035))
        p.part(ell(-0.2, 0.0, 0.18, 0.09, 0.05, 50), hind,
               lambda d, p: [p.line([(x, -0.07), (x + 0.01, 0.08)], dark, 2, d) for x in (-0.32, -0.26, -0.2, -0.14, -0.08)], rim=0.012)
        p.part(ell(0.04, -0.01, 0.1, 0.08), tan, lambda d, p: p.line([(-0.02, -0.07), (0.08, -0.07)], red, 5, d), rim=0.012)
        p.part(tube([(0.08, 0.03), (0.28, 0.06), (0.42, 0.1)], [0.04, 0.035, 0.03]), palp, rim=0.008)
        p.part([(0.1, -0.06), (0.3, -0.07), (0.36, -0.04), (0.28, -0.03), (0.3, 0.0), (0.24, 0.02), (0.1, 0.03)], jaw,
               lambda d, p: p.line([(0.14, -0.04), (0.26, -0.05)], red, 4, d), rim=0.01)
        p.eye(0.07, -0.08, 0.01, C('101010'))
    else:
        stubs(p, [(-0.12, -0.02), (0.12, -0.02), (-0.13, -0.1), (0.13, -0.1), (-0.12, 0.06), (0.12, 0.06)], [], dark, (0.04, 0.02))
        p.part(ell(0, -0.2, 0.12, 0.18, 0, 50), hind,
               lambda d, p: [p.line([(-0.1, y), (0.1, y)], dark, 2, d) for y in (-0.08, -0.14, -0.2, -0.26, -0.32)], rim=0.012)
        p.part(ell(0, 0.04, 0.1, 0.09), tan, lambda d, p: p.line([(0, -0.02), (0, 0.08)], red, 5, d), rim=0.012)
        for s in (-1, 1):
            p.part(tube([(s * 0.08, 0.06), (s * 0.14, 0.24), (s * 0.15, 0.4)], [0.04, 0.035, 0.03]), palp, rim=0.008)
            p.part([(s * 0.0, 0.1), (s * 0.08, 0.1), (s * 0.08, 0.3), (s * 0.045, 0.38), (s * 0.02, 0.3), (s * 0.0, 0.12)], jaw, rim=0.01)
            p.line([(s * 0.04, 0.14), (s * 0.04, 0.26)], red, 4)
        for s in (-1, 1): p.dot(s * 0.02, 0.07, 0.01, C('101010'))
make('Fish_Pit_MawNewt', maw_solifuge, 0.75)

def tooth_fangblenny(p, side):
    # a fangblenny: a slim blunt-headed little fish, blue-black with a pale stripe down each side, a long low fin along
    # the whole back, big eyes high on the head, and two long fangs in the lower jaw
    body, stripe, fin, fang = C('3e4c6c'), C('dce8f4'), C('5a6c8c'), C('f4f0e4')
    if side:
        p.part([(-0.3, -0.02), (-0.42, -0.08), (-0.42, 0.06)], fin, rim=0.008)
        p.part([(-0.26, -0.03), (-0.2, -0.09), (0.12, -0.09), (0.16, -0.05)], fin, rim=0.008)
        p.part(tube([(0.2, 0.0), (0.0, 0.0), (-0.3, 0.0)], [0.06, 0.055, 0.025]), body,
               lambda d, p: p.line([(0.16, -0.005), (-0.26, -0.005)], stripe, 8, d), rim=0.01)
        p.line([(0.22, 0.03), (0.24, 0.07)], fang, 4)
        p.eye(0.17, -0.025, 0.016, C('e8c040'))
    else:
        p.part([(-0.02, -0.3), (-0.06, -0.42), (0.06, -0.42), (0.02, -0.3)], fin, rim=0.008)
        for s in (-1, 1): p.part([(s * 0.04, 0.06), (s * 0.12, 0.02), (s * 0.1, -0.04), (s * 0.04, 0.0)], fin, rim=0.006)
        p.part(tube([(0, 0.2), (0, 0.0), (0, -0.3)], [0.06, 0.055, 0.025]), body,
               lambda d, p: p.line([(0, 0.14), (0, -0.26)], fin, 4, d), rim=0.01)
        for s in (-1, 1): p.eye(s * 0.035, 0.17, 0.014, C('e8c040'))
make('Fish_Pit_ToothHermit', tooth_fangblenny, 0.7)

# ------------------------------------------------------------------ redesign 70 (9 Dec): the drowned sky
def sky_flying_snake(p, side):
    # a flying snake: a slender snake that flattens its whole body into a ribbon and glides, rippling side to side;
    # sky-blue, dotted with white like little clouds, pale beneath; drawn gliding
    blue, cloud, belly = C('7ab0e0'), C('f4f8fc'), C('d8e8f4')
    pts = [(0.4, 0.0), (0.28, -0.06), (0.14, 0.04), (0.0, 0.1), (-0.14, 0.02), (-0.28, -0.08), (-0.42, -0.04), (-0.56, 0.04)]
    if side:
        p.part(tube([(0.36, -0.01), (0.1, 0.0), (-0.2, 0.0), (-0.56, 0.01)], [0.05, 0.045, 0.035, 0.008]), blue,
               lambda d, p: (p.line([(0.3, 0.012), (-0.5, 0.012)], belly, 4, d), [p.dot(x, -0.01, 0.01, cloud, d) for x in (0.24, 0.12, 0.0, -0.12, -0.24, -0.36)]), rim=0.008)
        p.part(ell(0.38, -0.01, 0.05, 0.035), blue, rim=0.008)
        p.eye(0.4, -0.02, 0.01, C('1a2030'))
    else:
        tp = [(y, x) for x, y in pts]
        tp = [(-x, y) for x, y in tp]
        p.part(tube([(x, y) for x, y in tp], [0.06, 0.07, 0.075, 0.075, 0.07, 0.06, 0.04, 0.01]), blue,
               lambda d, p: [p.dot(x, y, 0.016, cloud, d) for x, y in tp[1:-1]], rim=0.01)
        p.part(ell(0.0, 0.43, 0.045, 0.06), blue, rim=0.008)
        for s in (-1, 1): p.eye(s * 0.025, 0.45, 0.009, C('1a2030'))
make('Fish_Pit_SkyRay', sky_flying_snake, 0.7)

def cloud_ankylosaurus(p, side):
    # an ankylosaurus: a low, broad armoured dinosaur, its back a pavement of plates and knobs, rows of spikes down the
    # sides, a small beaked head with horns at the back corners, a stiff tail ending in a heavy bony club; this one white
    # and soft-grey, its knobs like the tops of clouds; stubs
    white, grey, knob, dark = C('eceef2'), C('c8ccd4'), C('fafcff'), C('8a909c')
    if side:
        stubs(p, [(-0.2, 0.12), (0.16, 0.12)], [(-0.12, 0.115), (0.22, 0.115)], dark, (0.05, 0.05))
        p.part(tube([(-0.3, 0.02), (-0.42, 0.04), (-0.5, 0.05)], [0.07, 0.045, 0.035]), grey, rim=0.01)
        p.part(ell(-0.52, 0.05, 0.08, 0.065), white, rim=0.012)
        p.part(ell(-0.02, 0.0, 0.34, 0.14, 0, 60, a0=math.pi, a1=2 * math.pi) + [(0.32, 0.08), (-0.36, 0.08)], white,
               lambda d, p: p.line([(-0.32, 0.06), (0.3, 0.06)], grey, 8, d), rim=0.014)
        for x, y in ((-0.24, -0.08), (-0.12, -0.12), (0.0, -0.13), (0.12, -0.11), (0.22, -0.07), (-0.18, -0.02), (-0.04, -0.05), (0.1, -0.04)):
            p.dot(x, y, 0.035, knob)
            p.dot(x + 0.008, y + 0.01, 0.02, grey)
        p.part(ell(0.36, 0.02, 0.08, 0.06), grey, rim=0.01)
        p.part([(0.3, -0.04), (0.26, -0.09), (0.33, -0.05)], white, rim=0.006)
        p.eye(0.37, 0.0, 0.01, C('20242c'))
    else:
        stubs(p, [(-0.2, -0.2), (0.2, -0.2), (-0.2, 0.18), (0.2, 0.18)], [], dark, (0.05, 0.05))
        p.part(tube([(0, -0.3), (0, -0.42), (0, -0.5)], [0.07, 0.045, 0.035]), grey, rim=0.01)
        p.part(ell(0, -0.52, 0.11, 0.065), white, rim=0.012)
        p.part(ell(0, -0.02, 0.2, 0.36, 0, 60), white, rim=0.014)
        for x in (-0.11, 0.0, 0.11):
            for y in (-0.22, -0.1, 0.02, 0.14):
                p.dot(x, y, 0.04, knob)
                p.dot(x, y, 0.022, grey)
        for s in (-1, 1):
            for y in (-0.2, -0.04, 0.12):
                p.part([(s * 0.18, y - 0.04), (s * 0.32, y), (s * 0.18, y + 0.04)], grey, rim=0.006)
        p.part(ell(0, 0.38, 0.09, 0.08), grey, rim=0.01)
        for s in (-1, 1):
            p.part([(s * 0.06, 0.34), (s * 0.12, 0.31), (s * 0.08, 0.37)], white, rim=0.006)
            p.eye(s * 0.05, 0.4, 0.01, C('20242c'))
make('Fish_Pit_CloudWhale', cloud_ankylosaurus, 0.85)

def storm_deinonychus(p, side):
    # a deinonychus: a lean feathered hunting dinosaur held level, a long stiff tail, a long toothy head, feathered arms
    # folded like small wings, a raised sickle claw on each hind stub; storm-black barred with jagged yellow
    black, bar, wingc, claw, dark = C('24242c'), C('e8c838'), C('34343e'), C('e8e0c8'), C('18181e')
    if side:
        stubs(p, [(-0.06, 0.12)], [(0.02, 0.12)], dark, (0.04, 0.05))
        p.part([(0.0, 0.13), (0.03, 0.07), (0.05, 0.13)], claw, rim=0.0)
        merged(p, [lambda e: ell(-0.04, 0.0, 0.18 - e, 0.09 - e), lambda e: tube([(-0.16, 0.0), (-0.4, -0.02), (-0.66, -0.03)], [0.06 - e, 0.035 - e, 0.012]),
                   lambda e: tube([(0.12, -0.03), (0.22, -0.1)], [0.045 - e, 0.035 - e]), lambda e: ell(0.3, -0.11, 0.1 - e, 0.045 - e, -0.1)], black,
               lambda d, p: [p.line([(x, -0.06), (x + 0.03, -0.01), (x - 0.01, 0.0), (x + 0.02, 0.05)], bar, 4, d) for x in (-0.14, -0.04, 0.06)] +
                            [p.line([(x, -0.04), (x + 0.02, 0.0)], bar, 3, d) for x in (-0.3, -0.42, -0.54)])
        p.part([(0.12, 0.0), (0.2, 0.04), (0.16, 0.08), (0.04, 0.07)], wingc, rim=0.008)
        p.line([(0.24, -0.09), (0.38, -0.1)], claw, 2)
        p.eye(0.3, -0.13, 0.012, C('e8a020'))
    else:
        stubs(p, [(-0.09, -0.04), (0.09, -0.04)], [], dark, (0.035, 0.06))
        merged(p, [lambda e: ell(0, -0.02, 0.09 - e, 0.18 - e), lambda e: tube([(0, -0.16), (0.02, -0.42), (0, -0.68)], [0.06 - e, 0.035 - e, 0.012]),
                   lambda e: tube([(0, 0.14), (0, 0.24)], [0.045 - e, 0.035 - e]), lambda e: ell(0, 0.33, 0.05 - e, 0.1 - e)], black,
               lambda d, p: [p.line([(-0.07, y), (-0.02, y + 0.03), (0.02, y - 0.01), (0.07, y + 0.02)], bar, 4, d) for y in (-0.12, -0.02, 0.08)] +
                            [p.line([(-0.025, y), (0.025, y + 0.02)], bar, 3, d) for y in (-0.3, -0.42, -0.54)])
        for s in (-1, 1): p.part([(s * 0.07, 0.1), (s * 0.16, 0.06), (s * 0.15, -0.02), (s * 0.08, 0.02)], wingc, rim=0.008)
        for s in (-1, 1): p.eye(s * 0.035, 0.34, 0.011, C('e8a020'))
make('Fish_Pit_StormEel', storm_deinonychus, 0.85)

def rain_pitohui(p, side):
    # a pitohui: a jay-sized songbird whose feathers and skin are poison; a black hood and wings and a rain-grey body with
    # a pale blue sheen, a stout black bill, red eye; dark stubs
    grey, hood, sheen, bill = C('8c98a8'), C('1c1c22'), C('b8d0ec'), C('101014')
    if side:
        stubs(p, [(-0.02, 0.12)], [(0.04, 0.115)], C('2a2a30'), (0.02, 0.04))
        p.part([(-0.14, -0.02), (-0.4, 0.0), (-0.42, 0.06), (-0.14, 0.05)], hood, rim=0.008)
        merged(p, [lambda e: ell(-0.02, 0.02, 0.17 - e, 0.1 - e, -0.05, 60), lambda e: ell(0.15, -0.06, 0.075 - e, 0.07 - e)], grey,
               lambda d, p: p.line([(-0.12, 0.06), (0.06, 0.06)], sheen, 8, d))
        p.part(ell(0.15, -0.07, 0.08, 0.07, 0, 30, a0=math.pi, a1=2.2 * math.pi), hood, rim=0.008)
        p.part([(0.0, -0.08), (-0.26, -0.03), (-0.04, 0.03), (0.1, -0.02)], hood, rim=0.01)
        p.part([(0.21, -0.08), (0.3, -0.06), (0.21, -0.04)], bill, rim=0.0)
        p.dot(0.17, -0.075, 0.012, C('c02020'))
    else:
        stubs(p, [(-0.05, 0.0), (0.05, 0.0)], [], C('2a2a30'), (0.025, 0.025))
        p.part([(-0.05, -0.16), (-0.06, -0.38), (0.06, -0.38), (0.05, -0.16)], hood, rim=0.008)
        p.part(ell(0, -0.02, 0.11, 0.17), grey, lambda d, p: p.line([(0, -0.12), (0, 0.06)], sheen, 8, d), rim=0.012)
        for s in (-1, 1): p.part([(s * 0.04, 0.08), (s * 0.12, 0.02), (s * 0.1, -0.16), (s * 0.05, -0.2)], hood, rim=0.008)
        p.part(ell(0, 0.15, 0.075, 0.075), hood, rim=0.012)
        p.part([(-0.02, 0.21), (0, 0.29), (0.02, 0.21)], bill, rim=0.0)
        for s in (-1, 1): p.dot(s * 0.045, 0.16, 0.012, C('c02020'))
make('Fish_Pit_RainJelly', rain_pitohui, 0.7)

# ------------------------------------------------------------------ redesign 71 (9 Dec): the beating heart
def pulse_flea(p, side):
    # a flea, thumb-sized: a glossy red-brown body flattened from side to side, plated in overlapping bands, a small head
    # with the mouthparts pointing down, and big hind stubs it leaps with
    shell, band, shine, dark = C('8a3020'), C('5a1c14'), C('c86a50'), C('3a120c')
    if side:
        stubs(p, [(-0.1, 0.12), (0.04, 0.1)], [(-0.04, 0.12), (0.1, 0.1)], dark, (0.035, 0.05))
        p.part(ell(-0.02, 0.0, 0.2, 0.13, 0.15, 60), shell,
               lambda d, p: ([p.line([(x, -0.12), (x - 0.02, 0.12)], band, 3, d) for x in (-0.12, -0.05, 0.02, 0.09)],
                             p.line([(-0.12, -0.08), (0.06, -0.1)], shine, 5, d)), rim=0.012)
        p.part(ell(0.18, 0.02, 0.06, 0.05), shell, rim=0.01)
        p.line([(0.2, 0.06), (0.22, 0.12)], dark, 3)
        p.eye(0.19, 0.0, 0.01, C('100404'))
    else:
        stubs(p, [(-0.06, -0.08), (0.06, -0.08), (-0.05, 0.04), (0.05, 0.04)], [], dark, (0.03, 0.04))
        p.part(ell(0, -0.02, 0.07, 0.2), shell,
               lambda d, p: ([p.line([(-0.06, y), (0.06, y)], band, 3, d) for y in (-0.12, -0.05, 0.02, 0.09)], p.line([(0, -0.16), (0, 0.1)], shine, 4, d)), rim=0.012)
        p.part(ell(0, 0.2, 0.045, 0.05), shell, rim=0.01)
        for s in (-1, 1): p.dot(s * 0.025, 0.21, 0.01, C('100404'))
make('Fish_Pit_PulseCrab', pulse_flea, 0.55)

def corpuscle_water_penny(p, side):
    # a water penny: the larva of a riffle beetle, a flat round copper-red disc made of overlapping plates with a fringed
    # rim, that clings flat to whatever it is on; the legs and head are all hidden underneath
    copper, plate, rim_c, dark = C('b8482c'), C('8c3220'), C('e0866a'), C('5a1c10')
    if side:
        p.part([(-0.22, 0.04), (-0.18, -0.02), (-0.08, -0.06), (0.08, -0.06), (0.18, -0.02), (0.22, 0.04)], copper,
               lambda d, p: [p.line([(x, -0.05), (x, 0.03)], plate, 2, d) for x in (-0.12, -0.06, 0.0, 0.06, 0.12)], rim=0.01)
        p.line([(-0.22, 0.045), (0.22, 0.045)], rim_c, 4)
    else:
        p.part(ell(0, 0, 0.22, 0.24, 0, 60), rim_c, rim=0.01)
        p.part(ell(0, 0, 0.19, 0.21, 0, 60), copper,
               lambda d, p: ([p.line([(-0.18, y), (0.18, y)], plate, 2, d) for y in (-0.12, -0.06, 0.0, 0.06, 0.12)], p.line([(0, -0.19), (0, 0.19)], plate, 2, d)), rim=0.0)
        p.part(ell(0, 0.16, 0.08, 0.04), plate, rim=0.0)
make('Fish_Pit_Corpuscle', corpuscle_water_penny, 0.4)

def bleeding_heart_dove(p, side):
    # a bleeding-heart dove: a plump ground dove, grey-blue above with a sheen, white beneath, and on the white breast a
    # bright red splash like a wound; a short dark bill, a small round head; pink stubs
    back, breast, red, wingc, bill, legs = C('7a8aa0'), C('f2eee8'), C('d02028'), C('6a7488'), C('2a2a30'), C('d89090')
    if side:
        stubs(p, [(0.0, 0.12)], [(0.05, 0.115)], legs, (0.022, 0.035))
        merged(p, [lambda e: ell(-0.04, 0.02, 0.18 - e, 0.11 - e, -0.05, 60), lambda e: ell(0.14, -0.06, 0.07 - e, 0.07 - e)], breast, None)
        p.part([(0.16, -0.12), (0.06, -0.1), (-0.12, -0.06), (-0.36, -0.02), (-0.34, 0.03), (-0.1, 0.02), (0.08, -0.02), (0.2, -0.06)], back, rim=0.01)
        p.part([(0.04, -0.06), (-0.22, -0.02), (-0.04, 0.04), (0.06, 0.0)], wingc, rim=0.008)
        p.part(ell(0.1, 0.04, 0.045, 0.05), red, rim=0.0)
        p.part([(0.2, -0.07), (0.26, -0.06), (0.2, -0.05)], bill, rim=0.0)
        p.eye(0.16, -0.08, 0.011, C('101010'))
    else:
        stubs(p, [(-0.05, 0.0), (0.05, 0.0)], [], legs, (0.025, 0.025))
        p.part([(-0.05, -0.16), (-0.07, -0.36), (0.07, -0.36), (0.05, -0.16)], back, rim=0.008)
        p.part(ell(0, -0.02, 0.13, 0.18), back, rim=0.012)
        for s in (-1, 1): p.part([(s * 0.05, 0.08), (s * 0.13, 0.02), (s * 0.11, -0.16), (s * 0.05, -0.18)], wingc, rim=0.008)
        p.part(ell(0, 0.15, 0.07, 0.07), back, rim=0.012)
        p.part([(-0.015, 0.21), (0, 0.26), (0.015, 0.21)], bill, rim=0.0)
        for s in (-1, 1): p.eye(s * 0.04, 0.16, 0.01, C('101010'))
make('Fish_Pit_HeartJelly', bleeding_heart_dove, 0.6)

def vein_gila_monster(p, side):
    # a Gila monster: a heavy, slow, beaded lizard with a broad blunt head and a short fat tail (where it keeps its fat),
    # its skin all small round beads, blue-black blotched and banded with red; a venomous bite that holds; stubs
    black, red, bead, dark = C('2a2838'), C('c83a3a'), C('4a4860'), C('1a1824')
    def beads(xs, ys, d, p):
        for x in xs:
            for y in ys: p.dot(x, y, 0.008, bead, d)
    if side:
        stubs(p, [(-0.16, 0.1), (0.14, 0.1)], [(-0.1, 0.095), (0.2, 0.095)], dark, (0.045, 0.04))
        merged(p, [lambda e: ell(-0.02, 0.0, 0.22 - e, 0.09 - e), lambda e: tube([(-0.2, 0.0), (-0.38, 0.02), (-0.5, 0.03)], [0.075 - e, 0.06 - e, 0.02]),
                   lambda e: ell(0.26, -0.01, 0.1 - e, 0.065 - e)], black,
               lambda d, p: beads((-0.3, -0.13, 0.0, 0.14), (-0.04, 0.02), d, p))
        for x, w in ((-0.36, 0.035), (-0.2, 0.05), (-0.06, 0.05), (0.08, 0.045)):
            p.part([(x - w, -0.07), (x + w * 0.6, -0.08), (x + w, -0.02), (x + w * 0.5, 0.06), (x - w * 0.8, 0.05), (x - w * 0.4, -0.01)], red, rim=0.0)
        p.part(ell(0.2, -0.02, 0.03, 0.02), red, rim=0.0)
        p.eye(0.28, -0.03, 0.011, C('0a0a0a'))
    else:
        stubs(p, [(-0.13, -0.12), (0.13, -0.12), (-0.13, 0.12), (0.13, 0.12)], [], dark, (0.05, 0.04))
        merged(p, [lambda e: ell(0, 0.0, 0.11 - e, 0.22 - e), lambda e: tube([(0, -0.2), (0.01, -0.38), (0, -0.5)], [0.075 - e, 0.06 - e, 0.02]),
                   lambda e: ell(0, 0.27, 0.075 - e, 0.1 - e)], black,
               lambda d, p: beads((-0.05, 0.05), (-0.28, -0.12, 0.0, 0.14), d, p))
        for y, w in ((-0.36, 0.035), (-0.2, 0.05), (-0.06, 0.05), (0.08, 0.045)):
            hw = 0.05 if y < -0.3 else 0.085
            p.part([(-hw, y - w * 0.6), (-hw * 0.2, y - w), (hw * 0.7, y - w * 0.7), (hw, y + w * 0.4), (hw * 0.1, y + w), (-hw * 0.8, y + w * 0.6)], red, rim=0.0)
        for s in (-1, 1): p.eye(s * 0.045, 0.3, 0.011, C('0a0a0a'))
make('Fish_Pit_VeinEel', vein_gila_monster, 0.75)

# ------------------------------------------------------------------ redesign 72 (9 Dec): the drowned hall
def marble_fairy_tern(p, side):
    # a fairy tern: a small, pure white tern with long pointed wings, a forked tail, a big black eye in a black ring and a
    # black bill blue at the base; pale stubs
    white, shade, black, blue = C('f8f8f6'), C('d8dce0'), C('16161a'), C('3a5a9a')
    if side:
        stubs(p, [(0.0, 0.1)], [(0.04, 0.095)], C('a8a8a0'), (0.016, 0.025))
        p.part([(-0.12, -0.01), (-0.42, -0.04), (-0.34, 0.0), (-0.44, 0.03), (-0.12, 0.04)], shade, rim=0.008)
        merged(p, [lambda e: ell(-0.02, 0.01, 0.16 - e, 0.08 - e, -0.05, 60), lambda e: ell(0.14, -0.04, 0.065 - e, 0.06 - e)], white, None)
        p.part([(0.04, -0.04), (-0.08, -0.06), (-0.36, -0.05), (-0.1, 0.0), (0.06, 0.0)], shade, rim=0.008)
        p.part([(0.19, -0.055), (0.34, -0.04), (0.19, -0.03)], black, rim=0.0)
        p.part([(0.19, -0.055), (0.24, -0.05), (0.24, -0.035), (0.19, -0.03)], blue, rim=0.0)
        p.dot(0.15, -0.05, 0.02, black)
        p.dot(0.153, -0.054, 0.006, C('ffffff'))
    else:
        stubs(p, [(-0.04, 0.0), (0.04, 0.0)], [], C('a8a8a0'), (0.02, 0.02))
        p.part([(0, -0.14), (-0.08, -0.4), (0, -0.32), (0.08, -0.4)], shade, rim=0.008)
        for s in (-1, 1): p.part([(s * 0.04, 0.06), (s * 0.3, 0.0), (s * 0.48, -0.08), (s * 0.28, -0.06), (s * 0.04, -0.06)], white, rim=0.01)
        p.part(ell(0, -0.02, 0.07, 0.15), white, rim=0.012)
        p.part(ell(0, 0.13, 0.055, 0.06), white, rim=0.01)
        p.part([(-0.015, 0.18), (0, 0.3), (0.015, 0.18)], black, rim=0.0)
        for s in (-1, 1): p.dot(s * 0.035, 0.14, 0.016, black)
make('Fish_Pit_MarbleCrab', marble_fairy_tern, 0.65)

def mosaic_quail(p, side):
    # a quail: a small round ground bird with a little plume on its head; this one's feathers are patterned in small
    # squares of rust, cream, slate and ochre like the tesserae of a mosaic; short stubs
    tiles = (C('b05a30'), C('ece0c4'), C('5a6a7a'), C('c8a040'))
    base, dark, plume = C('8a6a4a'), C('3a2a1a'), C('2a2018')
    def tess(xs, ys, d, p, r):
        k = 0
        for x in xs:
            for y in ys:
                p.dot(x, y, r, tiles[k % 4], d)
                k += 1
    if side:
        stubs(p, [(0.0, 0.11)], [(0.04, 0.105)], C('c89070'), (0.018, 0.025))
        merged(p, [lambda e: ell(-0.02, 0.01, 0.17 - e, 0.11 - e, 0, 60), lambda e: ell(0.14, -0.06, 0.07 - e, 0.065 - e)], base,
               lambda d, p: tess((-0.14, -0.08, -0.02, 0.04, 0.1), (-0.06, 0.0, 0.06), d, p, 0.024))
        p.line([(0.13, -0.12), (0.17, -0.18), (0.2, -0.17)], plume, 4)
        p.part([(0.2, -0.06), (0.25, -0.05), (0.2, -0.04)], dark, rim=0.0)
        p.eye(0.16, -0.07, 0.01, C('101010'))
    else:
        stubs(p, [(-0.05, 0.0), (0.05, 0.0)], [], C('c89070'), (0.022, 0.022))
        p.part(ell(0, -0.02, 0.13, 0.17), base, lambda d, p: tess((-0.08, -0.02, 0.04, 0.1), (-0.12, -0.06, 0.0, 0.06), d, p, 0.024), rim=0.012)
        p.part(ell(0, 0.15, 0.065, 0.065), base, lambda d, p: p.dot(0, 0.15, 0.025, tiles[1], d), rim=0.01)
        p.line([(0, 0.17), (0.0, 0.24)], plume, 4)
        p.part([(-0.015, 0.2), (0, 0.24), (0.015, 0.2)], dark, rim=0.0)
        for s in (-1, 1): p.eye(s * 0.035, 0.16, 0.009, C('101010'))
make('Fish_Pit_MosaicFish', mosaic_quail, 0.65)

def hall_entelodont(p, side):
    # an entelodont: a huge pig-like beast of the old world, a hump over the shoulders, slim legs, a short tail, and an
    # enormous long head with bony knobs on the cheeks and under the jaw and a mouth full of heavy teeth; stone-grey,
    # streaked like weathered statue stone; stubs
    stone, light, dark, tooth = C('8a8a84'), C('aaaaa2'), C('4a4a46'), C('e8e0c8')
    if side:
        stubs(p, [(-0.24, 0.14), (0.1, 0.14)], [(-0.18, 0.135), (0.16, 0.135)], dark, (0.035, 0.06))
        p.line([(-0.34, -0.02), (-0.44, 0.06)], dark, 4)
        merged(p, [lambda e: ell(-0.1, 0.0, 0.26 - e, 0.13 - e), lambda e: ell(0.06, -0.06, 0.14 - e, 0.12 - e),
                   lambda e: tube([(0.16, -0.02), (0.34, 0.02), (0.48, 0.05)], [0.1 - e, 0.08 - e, 0.06 - e])], stone,
               lambda d, p: [p.line([(x, -0.12), (x + 0.04, 0.08)], light, 3, d) for x in (-0.26, -0.14, -0.02, 0.1)])
        p.part(ell(0.28, 0.08, 0.04, 0.035), light, rim=0.008)
        p.part(ell(0.42, 0.11, 0.035, 0.03), light, rim=0.008)
        for x in (0.36, 0.42, 0.47): p.line([(x, 0.06), (x, 0.09)], tooth, 3)
        p.eye(0.24, -0.04, 0.012, C('101010'))
    else:
        stubs(p, [(-0.14, -0.22), (0.14, -0.22), (-0.14, 0.06), (0.14, 0.06)], [], dark, (0.04, 0.04))
        p.line([(0, -0.36), (0.02, -0.46)], dark, 4)
        merged(p, [lambda e: ell(0, -0.12, 0.14 - e, 0.26 - e), lambda e: ell(0, 0.06, 0.15 - e, 0.14 - e),
                   lambda e: tube([(0, 0.16), (0, 0.34), (0, 0.48)], [0.1 - e, 0.08 - e, 0.06 - e])], stone,
               lambda d, p: [p.line([(-0.12, y), (0.12, y + 0.03)], light, 3, d) for y in (-0.28, -0.16, -0.04, 0.08)])
        for s in (-1, 1):
            p.part(ell(s * 0.1, 0.28, 0.035, 0.04), light, rim=0.008)
            p.eye(s * 0.07, 0.22, 0.011, C('101010'))
make('Fish_Pit_HallWarden', hall_entelodont, 0.9)

def plinth_baboon(p, side):
    # a hamadryas baboon: a big silver-grey monkey with a heavy cape of mane over the shoulders, a long bare pink-grey dog-
    # like muzzle, close-set eyes under a heavy brow, a pink rump and a tail that arches up and droops; stubs
    fur, mane, face, rump, dark = C('a8a8a4'), C('c8c8c0'), C('d0a0a0'), C('e08888'), C('5a5a56')
    if side:
        stubs(p, [(-0.14, 0.13), (0.1, 0.13)], [(-0.08, 0.125), (0.15, 0.125)], dark, (0.035, 0.06))
        p.part(tube([(-0.2, -0.02), (-0.32, -0.12), (-0.4, -0.06), (-0.42, 0.04)], [0.045, 0.04, 0.035, 0.03]), fur, rim=0.008)
        merged(p, [lambda e: ell(-0.08, 0.02, 0.2 - e, 0.1 - e)], fur, None)
        p.part(ell(-0.2, 0.04, 0.04, 0.05), rump, rim=0.008)
        p.part(ell(0.05, -0.03, 0.13, 0.11, 0.2), mane, rim=0.012)
        p.part(ell(0.17, -0.06, 0.06, 0.06), mane, rim=0.01)
        p.part(tube([(0.18, -0.05), (0.32, -0.03)], [0.045, 0.035]), face, rim=0.01)
        p.dot(0.33, -0.03, 0.012, C('7a5050'))
        p.eye(0.2, -0.08, 0.011, C('3a2a10'))
    else:
        stubs(p, [(-0.1, -0.12), (0.1, -0.12), (-0.11, 0.08), (0.11, 0.08)], [], dark, (0.045, 0.035))
        p.part(tube([(0, -0.2), (0.06, -0.34), (0.03, -0.46)], [0.045, 0.04, 0.032]), fur, rim=0.008)
        p.part(ell(0, -0.06, 0.1, 0.17), fur, rim=0.012)
        p.part(ell(0, -0.2, 0.05, 0.035), rump, rim=0.008)
        p.part(ell(0, 0.08, 0.15, 0.12), mane, rim=0.012)
        p.part(ell(0, 0.17, 0.06, 0.06), mane, rim=0.01)
        p.part(tube([(0, 0.2), (0, 0.33)], [0.045, 0.035]), face, rim=0.01)
        for s in (-1, 1): p.eye(s * 0.025, 0.21, 0.01, C('3a2a10'))
make('Fish_Pit_PlinthOctopus', plinth_baboon, 0.8)

def sexton_naked_mole_rat(p, side):
    # a naked mole-rat, dog-sized: a hairless, wrinkled, pale pink sausage of a body, loose skin in folds, tiny eyes all
    # but useless, no ears to speak of, and four great yellow front teeth outside its lips; a thin tail; short stubs
    skin, fold, tooth, dark = C('e8bcb0'), C('c89888'), C('e8c860'), C('a87868')
    if side:
        stubs(p, [(-0.16, 0.08), (0.12, 0.08)], [(-0.1, 0.075), (0.17, 0.075)], dark, (0.03, 0.03))
        p.line([(-0.28, 0.02), (-0.4, 0.04)], skin, 4)
        merged(p, [lambda e: ell(-0.04, 0.0, 0.26 - e, 0.08 - e), lambda e: ell(0.24, 0.0, 0.07 - e, 0.06 - e)], skin,
               lambda d, p: [p.line([(x, -0.07), (x + 0.015, 0.07)], fold, 2, d) for x in (-0.22, -0.14, -0.06, 0.02, 0.1)])
        p.part([(0.29, 0.0), (0.34, 0.02), (0.33, 0.05), (0.29, 0.04)], tooth, rim=0.0)
        p.dot(0.25, -0.03, 0.006, C('3a2020'))
    else:
        stubs(p, [(-0.08, -0.14), (0.08, -0.14), (-0.08, 0.1), (0.08, 0.1)], [], dark, (0.03, 0.03))
        p.line([(0, -0.28), (0.01, -0.4)], skin, 4)
        merged(p, [lambda e: ell(0, -0.02, 0.08 - e, 0.26 - e), lambda e: ell(0, 0.24, 0.06 - e, 0.07 - e)], skin,
               lambda d, p: [p.line([(-0.07, y), (0.07, y + 0.015)], fold, 2, d) for y in (-0.2, -0.12, -0.04, 0.04, 0.12)])
        p.part([(-0.025, 0.29), (0.025, 0.29), (0.02, 0.34), (-0.02, 0.34)], tooth, rim=0.0)
        for s in (-1, 1): p.dot(s * 0.03, 0.26, 0.006, C('3a2020'))
make('Fish_Pit_Sexton', sexton_naked_mole_rat, 0.75)

# ------------------------------------------------------------------ redesign 73 (9 Dec): the drowned library
def page_cockroach(p, side):
    # a cockroach, arm-long: a flat oval body, a broad head-shield hiding the head, glossy wing-cases meeting down the
    # middle, long whipping feelers and two short tail-feelers; silver-brown like old paper and leather; stubs
    shell, shield, seam, feel, dark = C('9a7a58'), C('b89a74'), C('5a4430'), C('6a5038'), C('3a2a1c')
    if side:
        stubs(p, [(-0.1, 0.06), (0.02, 0.06), (0.12, 0.06)], [(-0.05, 0.055), (0.07, 0.055), (0.16, 0.055)], dark, (0.02, 0.03))
        p.part([(-0.28, 0.04), (-0.24, -0.04), (-0.06, -0.08), (0.12, -0.06), (0.18, 0.04)], shell, lambda d, p: p.line([(-0.24, 0.0), (0.12, -0.04)], C('c0a07a'), 4, d), rim=0.01)
        p.part(ell(0.2, 0.0, 0.06, 0.05), shield, rim=0.01)
        p.line([(0.24, -0.02), (0.36, -0.1), (0.46, -0.08)], feel, 2)
        p.line([(-0.28, 0.02), (-0.36, -0.02)], feel, 2)
    else:
        stubs(p, [(-0.11, -0.08), (0.11, -0.08), (-0.12, 0.0), (0.12, 0.0), (-0.11, 0.08), (0.11, 0.08)], [], dark, (0.04, 0.018))
        for s in (-1, 1): p.line([(s * 0.02, -0.24), (s * 0.06, -0.34)], feel, 2)
        p.part(ell(0, -0.04, 0.11, 0.21), shell, lambda d, p: (p.line([(0, 0.08), (0, -0.24)], seam, 2, d), [p.line([(s * 0.05, 0.0), (s * 0.06, -0.18)], C('c0a07a'), 3, d) for s in (-1, 1)]), rim=0.012)
        p.part(ell(0, 0.14, 0.1, 0.07), shield, rim=0.01)
        for s in (-1, 1): p.line([(s * 0.03, 0.2), (s * 0.12, 0.36), (s * 0.16, 0.46)], feel, 2)
make('Fish_Pit_PageLouse', page_cockroach, 0.7)

# (the archivist was a giant anteater in redesign 73, a repeat of the apothecary anteater; an orangutan since redesign 76)

def shelf_book_scorpion(p, side):
    # a book scorpion (a pseudoscorpion): no tail and no sting; a pear-shaped, banded hind body, a small head-shield, and
    # two long arms held out in front ending in big pincers, venom in their tips; paper-coloured, the pincers darker; stubs
    paper, band, arm, claw, dark = C('d8c8a0'), C('a8946c'), C('c0a878'), C('7a5a3a'), C('5a4a30')
    if side:
        stubs(p, [(-0.1, 0.07), (0.0, 0.07), (0.08, 0.07)], [(-0.05, 0.065), (0.04, 0.065), (0.12, 0.065)], dark, (0.02, 0.03))
        p.part(ell(-0.12, 0.0, 0.17, 0.08, 0.05, 50), paper, lambda d, p: [p.line([(x, -0.07), (x + 0.01, 0.07)], band, 3, d) for x in (-0.24, -0.17, -0.1, -0.03)], rim=0.01)
        p.part(ell(0.08, -0.01, 0.07, 0.06), paper, rim=0.01)
        p.part(tube([(0.1, -0.02), (0.24, -0.08), (0.36, -0.06)], [0.045, 0.04, 0.035]), arm, rim=0.008)
        p.part([(0.34, -0.1), (0.48, -0.1), (0.5, -0.07), (0.42, -0.06), (0.48, -0.03), (0.36, -0.02)], claw, rim=0.008)
        p.dot(0.1, -0.05, 0.008, C('101010'))
    else:
        stubs(p, [(-0.1, -0.02), (0.1, -0.02), (-0.11, 0.04), (0.11, 0.04), (-0.1, 0.1), (0.1, 0.1)], [], dark, (0.04, 0.016))
        p.part(ell(0, -0.16, 0.12, 0.2, 0, 50), paper, lambda d, p: [p.line([(-0.11, y), (0.11, y)], band, 3, d) for y in (-0.06, -0.12, -0.18, -0.24, -0.3)], rim=0.01)
        p.part(ell(0, 0.08, 0.08, 0.08), paper, rim=0.01)
        for s in (-1, 1):
            p.part(tube([(s * 0.06, 0.1), (s * 0.2, 0.2), (s * 0.18, 0.34)], [0.045, 0.04, 0.035]), arm, rim=0.008)
            p.part([(s * 0.12, 0.32), (s * 0.16, 0.48), (s * 0.2, 0.5), (s * 0.22, 0.42), (s * 0.26, 0.48), (s * 0.25, 0.34)], claw, rim=0.008)
        for s in (-1, 1): p.dot(s * 0.03, 0.12, 0.008, C('101010'))
make('Fish_Pit_ShelfMoray', shelf_book_scorpion, 0.7)

def candle_honeyguide(p, side):
    # a honeyguide: a small plain olive-brown bird with a pale throat, a short stout bill, white in the outer tail, and a
    # little yellow patch at the shoulder like a candle flame; it eats wax
    olive, pale, flame, white, bill = C('7a7058'), C('d8d0b8'), C('f0c040'), C('f4f2ec'), C('3a3428')
    if side:
        stubs(p, [(0.0, 0.1)], [(0.04, 0.095)], C('5a5448'), (0.016, 0.025))
        p.part([(-0.12, -0.01), (-0.34, -0.02), (-0.34, 0.04), (-0.12, 0.04)], olive, lambda d, p: p.line([(-0.16, 0.03), (-0.32, 0.03)], white, 4, d), rim=0.008)
        merged(p, [lambda e: ell(-0.02, 0.01, 0.15 - e, 0.09 - e, -0.05, 60), lambda e: ell(0.13, -0.05, 0.065 - e, 0.06 - e)], olive,
               lambda d, p: p.line([(0.1, 0.0), (0.16, -0.02)], pale, 8, d))
        p.part([(0.02, -0.06), (-0.2, -0.02), (-0.02, 0.03), (0.08, -0.01)], C('6a6048'), rim=0.008)
        p.part(ell(0.03, -0.04, 0.03, 0.022), flame, rim=0.0)
        p.part([(0.18, -0.06), (0.24, -0.05), (0.18, -0.035)], bill, rim=0.0)
        p.eye(0.14, -0.06, 0.009, C('101010'))
    else:
        stubs(p, [(-0.04, 0.0), (0.04, 0.0)], [], C('5a5448'), (0.02, 0.02))
        p.part([(-0.05, -0.14), (-0.06, -0.32), (0.06, -0.32), (0.05, -0.14)], olive, lambda d, p: [p.line([(s * 0.05, -0.16), (s * 0.055, -0.3)], white, 3, d) for s in (-1, 1)], rim=0.008)
        p.part(ell(0, -0.02, 0.1, 0.15), olive, rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.07, 0.04, 0.025, 0.022), flame, rim=0.0)
        p.part(ell(0, 0.13, 0.06, 0.06), olive, rim=0.01)
        p.part([(-0.015, 0.18), (0, 0.23), (0.015, 0.18)], bill, rim=0.0)
        for s in (-1, 1): p.eye(s * 0.03, 0.14, 0.008, C('101010'))
make('Fish_Pit_CandleJelly', candle_honeyguide, 0.7)

# ------------------------------------------------------------------ redesign 74 (9 Dec): the glass garden
def glass_kakapo(p, side):
    # a kakapo: a fat, flightless, ground-walking parrot, bottle-green like old glass and finely barred with black and
    # yellow, a pale owl-like disc of whiskery feathers round the face, a big pale bill, a short worn tail; stubs
    green, bar, disc, billc, dark = C('5a8a3a'), C('2a3a1a'), C('c8c088'), C('e0d8c0'), C('6a5a40')
    hi = C('a8d080')
    if side:
        stubs(p, [(-0.06, 0.14), (0.06, 0.14)], [(-0.02, 0.135), (0.1, 0.135)], dark, (0.03, 0.04))
        p.part([(-0.2, -0.02), (-0.36, 0.02), (-0.34, 0.08), (-0.2, 0.06)], green, rim=0.008)
        p.part(ell(-0.04, 0.02, 0.2, 0.14), green,
               lambda d, p: [p.line([(x, -0.1), (x - 0.04, 0.1)], bar, 2, d) for x in (-0.16, -0.1, -0.04, 0.02, 0.08)], rim=0.012)
        p.part([(-0.16, -0.06), (0.04, -0.1), (0.02, -0.06), (-0.14, -0.03)], hi, rim=0.0)
        p.part(ell(0.17, -0.06, 0.1, 0.1), disc, lambda d, p: [p.line([(0.2, -0.06), (0.26 + k * 0.01, -0.12 + k * 0.06)], C('a8a070'), 2, d) for k in range(3)], rim=0.01)
        p.part([(0.24, -0.06), (0.32, -0.03), (0.28, 0.02), (0.23, -0.01)], billc, rim=0.0)
        p.eye(0.2, -0.09, 0.012, C('101010'))
    else:
        stubs(p, [(-0.08, -0.02), (0.08, -0.02)], [], dark, (0.035, 0.03))
        p.part([(-0.06, -0.18), (-0.07, -0.34), (0.07, -0.34), (0.06, -0.18)], green, rim=0.008)
        p.part(ell(0, -0.02, 0.16, 0.2), green,
               lambda d, p: [p.line([(-0.15, y), (0.15, y + 0.03)], bar, 2, d) for y in (-0.16, -0.1, -0.04, 0.02, 0.08)], rim=0.012)
        p.part([(-0.05, -0.12), (-0.02, 0.08), (0.02, 0.06), (-0.01, -0.12)], hi, rim=0.0)
        p.part(ell(0, 0.2, 0.1, 0.09), disc, rim=0.01)
        p.part([(-0.03, 0.26), (0, 0.32), (0.03, 0.26)], billc, rim=0.0)
        for s in (-1, 1): p.eye(s * 0.045, 0.22, 0.012, C('101010'))
make('Fish_Pit_GlassSnail', glass_kakapo, 0.75)

def jewel_treehopper(p, side):
    # a treehopper, finger-long: a small wedge of a body under a great shining helmet (the back of its thorax) that
    # arches up and back over it in a horn and a point, metallic green shot with gold; clear wings beneath; stubs
    helm, gold, wing, body, dark = C('3aa060'), C('e8c040'), C('d8eef0'), C('2a5a3a'), C('1e3a28')
    if side:
        stubs(p, [(-0.04, 0.08), (0.06, 0.08)], [(0.0, 0.075), (0.1, 0.075)], dark, (0.016, 0.025))
        p.part([(-0.04, 0.02), (-0.36, 0.06), (-0.04, 0.07)], wing, rim=0.006)
        p.part(ell(0.02, 0.04, 0.14, 0.05), body, rim=0.008)
        p.part([(0.18, 0.02), (0.16, -0.06), (0.06, -0.2), (0.02, -0.34), (-0.02, -0.18), (-0.14, -0.06), (-0.38, 0.02), (-0.1, 0.02)], helm,
               lambda d, p: (p.line([(0.12, -0.04), (0.02, -0.28)], gold, 5, d), p.line([(0.0, -0.08), (-0.3, 0.0)], gold, 4, d)), rim=0.01)
        p.part(ell(0.2, 0.04, 0.04, 0.04), body, rim=0.008)
        p.dot(0.22, 0.02, 0.014, C('c03030'))
    else:
        stubs(p, [(-0.09, -0.02), (0.09, -0.02), (-0.1, 0.06), (0.1, 0.06)], [], dark, (0.03, 0.016))
        for s in (-1, 1): p.part([(s * 0.03, -0.1), (s * 0.13, -0.3), (s * 0.04, -0.34)], wing, rim=0.006)
        p.part([(-0.12, 0.12), (-0.14, 0.02), (-0.04, -0.3), (0.0, -0.42), (0.04, -0.3), (0.14, 0.02), (0.12, 0.12)], helm,
               lambda d, p: (p.line([(0, 0.08), (0, -0.36)], gold, 5, d), [p.line([(s * 0.1, 0.06), (s * 0.03, -0.24)], gold, 3, d) for s in (-1, 1)]), rim=0.01)
        p.part(ell(0, 0.16, 0.09, 0.05), body, rim=0.008)
        for s in (-1, 1): p.dot(s * 0.075, 0.17, 0.018, C('c03030'))
make('Fish_Pit_Jewelfish', jewel_treehopper, 0.6)

def light_eater_aye_aye(p, side):
    # an aye-aye: a cat-sized, shaggy black-brown animal with a pale face, great round black eyes, huge bare leathery
    # ears, rodent-like front teeth, a big bushy tail, and one long, bare, thin, bony middle finger it taps with; stubs
    fur, face, ear, inner, eye, dark = C('2e2824'), C('8a8070'), C('3a302a'), C('6a5048'), C('050505'), C('1a1614')
    if side:
        stubs(p, [(-0.12, 0.12), (0.1, 0.12)], [(-0.07, 0.115), (0.14, 0.115)], dark, (0.03, 0.04))
        p.part([(-0.16, 0.04), (-0.34, 0.0), (-0.5, -0.14), (-0.54, -0.3), (-0.42, -0.38), (-0.3, -0.24), (-0.16, -0.08)], fur,
               lambda d, p: [p.line([(-0.24, -0.06), (-0.48, -0.26 + k * 0.03)], C('4a403a'), 2, d) for k in (-1, 0, 1)], rim=0.01)
        p.part(ell(-0.02, 0.02, 0.2, 0.11), fur, lambda d, p: [p.line([(x, -0.1), (x - 0.03, -0.14)], C('5a5048'), 2, d) for x in (-0.14, -0.06, 0.02)], rim=0.012)
        p.part(ell(0.07, -0.18, 0.08, 0.1, 0.4), ear, rim=0.01)
        p.part(ell(0.07, -0.17, 0.05, 0.07, 0.4), inner, rim=0.0)
        p.part(ell(0.2, -0.04, 0.09, 0.08), face, rim=0.01)
        p.dot(0.22, -0.06, 0.03, C('d8d0b8'))
        p.dot(0.225, -0.06, 0.024, eye)
        p.line([(0.14, 0.08), (0.2, 0.1), (0.3, 0.06), (0.38, 0.05)], C('6a5a4e'), 2)
    else:
        stubs(p, [(-0.11, -0.12), (0.11, -0.12), (-0.11, 0.08), (0.11, 0.08)], [], dark, (0.04, 0.03))
        p.part([(-0.05, -0.16), (-0.15, -0.3), (-0.12, -0.46), (0.0, -0.54), (0.12, -0.46), (0.15, -0.3), (0.05, -0.16)], fur, rim=0.01)
        p.part(ell(0, -0.02, 0.12, 0.2), fur, rim=0.012)
        for s in (-1, 1):
            p.part(ell(s * 0.13, 0.2, 0.08, 0.1, s * 0.5), ear, rim=0.01)
            p.part(ell(s * 0.125, 0.2, 0.05, 0.07, s * 0.5), inner, rim=0.0)
            p.line([(s * 0.1, 0.1), (s * 0.18, 0.24), (s * 0.2, 0.36)], C('6a5a4e'), 2)
        p.part(ell(0, 0.2, 0.09, 0.09), face, rim=0.01)
        for s in (-1, 1):
            p.dot(s * 0.04, 0.22, 0.03, C('d8d0b8'))
            p.dot(s * 0.04, 0.22, 0.024, eye)
make('Fish_Pit_Lighteater', light_eater_aye_aye, 0.75)

# ------------------------------------------------------------------ redesign 75 (9 Dec): the field of bells
def brass_ostrich(p, side):
    # an ostrich: a great round black body with loose white plumes at the wings and tail, a long bare pinkish-grey neck,
    # a small flat head with big eyes and a broad flat bill; it swallows brass (a lump shows in its neck); stubs
    black, plume, neck, billc, brass, dark = C('2a2624'), C('f2eee6'), C('c8a8a0'), C('d8b890'), C('c89a40'), C('8a7068')
    if side:
        stubs(p, [(-0.08, 0.16), (0.06, 0.16)], [(-0.03, 0.155), (0.1, 0.155)], dark, (0.04, 0.05))
        p.part(ell(-0.04, 0.06, 0.24, 0.13), black, rim=0.012)
        for k, (x, y) in enumerate(((-0.28, 0.02), (-0.24, 0.1), (-0.14, 0.12))):
            p.part(ell(x, y, 0.07, 0.04, 0.3 * k), plume, rim=0.006)
        p.part(tube([(0.14, 0.0), (0.2, -0.14), (0.22, -0.3), (0.26, -0.42)], [0.05, 0.03, 0.025, 0.025]), neck, rim=0.008)
        p.part(ell(0.205, -0.17, 0.035, 0.03), brass, rim=0.0)
        p.part(ell(0.28, -0.44, 0.05, 0.035), neck, rim=0.008)
        p.part([(0.31, -0.45), (0.39, -0.43), (0.31, -0.41)], billc, rim=0.0)
        p.eye(0.285, -0.455, 0.012, C('101010'))
    else:
        stubs(p, [(-0.08, 0.0), (0.08, 0.0)], [], dark, (0.04, 0.04))
        p.part(ell(0, -0.04, 0.16, 0.24), black, rim=0.012)
        for s in (-1, 1): p.part(ell(s * 0.15, -0.06, 0.06, 0.13), plume, rim=0.006)
        p.part(ell(0, -0.28, 0.1, 0.06), plume, rim=0.006)
        p.part(tube([(0, 0.18), (0, 0.32), (0, 0.42)], [0.04, 0.025, 0.025]), neck, rim=0.008)
        p.part(ell(0, 0.27, 0.035, 0.03), brass, rim=0.0)
        p.part(ell(0, 0.44, 0.045, 0.05), neck, rim=0.008)
        p.part([(-0.025, 0.47), (0, 0.53), (0.025, 0.47)], billc, rim=0.0)
        for s in (-1, 1): p.eye(s * 0.03, 0.44, 0.01, C('101010'))
make('Fish_Pit_BrassCrab', brass_ostrich, 0.9)

def rust_okapi(p, side):
    # an okapi: a deep red-brown body like rust, the hind quarters and the tops of the legs striped white like a zebra's,
    # a pale face, big ears, two short furred horns, and a long blue-grey tongue it licks the rust off with; stubs
    rust, stripe, face, ear, tongue, dark = C('6a2e1c'), C('f0e8dc'), C('d8c8b0'), C('5a2a1a'), C('6a7a9a'), C('3a1e14')
    if side:
        stubs(p, [(-0.2, 0.14), (0.14, 0.14)], [(-0.15, 0.135), (0.19, 0.135)], dark, (0.035, 0.05))
        p.line([(-0.28, 0.0), (-0.34, 0.06)], dark, 3)
        merged(p, [lambda e: ell(-0.04, 0.03, 0.25 - e, 0.12 - e), lambda e: tube([(0.16, 0.0), (0.24, -0.14), (0.3, -0.2)], [0.07 - e, 0.05 - e, 0.045 - e])], rust, None)
        for x in (-0.26, -0.21, -0.16):
            p.part([(x - 0.015, -0.04), (x + 0.015, -0.05), (x + 0.02, 0.13), (x - 0.01, 0.13)], stripe, rim=0.0)
        p.part(ell(0.35, -0.2, 0.08, 0.045, 0.3), face, rim=0.008)
        p.part(ell(0.27, -0.3, 0.025, 0.05, -0.3), ear, rim=0.006)
        p.line([(0.32, -0.25), (0.33, -0.31)], dark, 3)
        p.line([(0.42, -0.17), (0.47, -0.12), (0.46, -0.07)], tongue, 4)
        p.eye(0.34, -0.23, 0.01, C('101010'))
    else:
        stubs(p, [(-0.11, -0.18), (0.11, -0.18), (-0.11, 0.12), (0.11, 0.12)], [], dark, (0.04, 0.035))
        merged(p, [lambda e: ell(0, -0.04, 0.12 - e, 0.26 - e), lambda e: tube([(0, 0.18), (0, 0.32)], [0.06 - e, 0.05 - e])], rust, None)
        for y in (-0.26, -0.2, -0.14):
            p.part([(-0.12, y - 0.015), (0.12, y - 0.015), (0.12, y + 0.015), (-0.12, y + 0.015)], stripe, rim=0.0)
        p.part(ell(0, 0.38, 0.06, 0.09), face, rim=0.008)
        for s in (-1, 1):
            p.part(ell(s * 0.08, 0.32, 0.05, 0.025, s * 0.3), ear, rim=0.006)
            p.eye(s * 0.04, 0.38, 0.01, C('101010'))
        p.line([(0, 0.46), (0.02, 0.52)], tongue, 4)
make('Fish_Pit_RustStar', rust_okapi, 0.9)

def clapper_oropendola(p, side):
    # an oropendola: a crow-sized bird, black at the front and deep chestnut behind, a long tail bright yellow at the
    # sides, a long pale pointed bill swelling into a shield on the forehead, a blue cheek patch
    black, chest, yellow, billc, cheek, dark = C('1e1a18'), C('6a2a18'), C('f0c830'), C('e8dcc0'), C('7ab0d8'), C('3a3028')
    if side:
        stubs(p, [(0.0, 0.11)], [(0.04, 0.105)], dark, (0.016, 0.025))
        p.part([(-0.12, -0.01), (-0.4, 0.0), (-0.4, 0.06), (-0.12, 0.05)], yellow, lambda d, p: p.line([(-0.16, 0.03), (-0.38, 0.03)], chest, 4, d), rim=0.008)
        merged(p, [lambda e: ell(-0.02, 0.02, 0.16 - e, 0.09 - e, -0.05, 60), lambda e: ell(0.13, -0.05, 0.06 - e, 0.055 - e)], chest, None)
        p.part([(0.0, -0.07), (0.16, -0.1), (0.19, -0.01), (0.06, 0.06), (0.0, 0.02)], black, rim=0.0)
        p.part(ell(0.15, -0.03, 0.02, 0.018), cheek, rim=0.0)
        p.part([(0.16, -0.1), (0.36, -0.05), (0.17, -0.02)], billc, rim=0.0)
        p.eye(0.14, -0.07, 0.009, C('101010'))
    else:
        stubs(p, [(-0.04, 0.0), (0.04, 0.0)], [], dark, (0.02, 0.02))
        p.part([(-0.06, -0.14), (-0.07, -0.4), (0.07, -0.4), (0.06, -0.14)], yellow, lambda d, p: p.line([(0, -0.16), (0, -0.38)], chest, 5, d), rim=0.008)
        p.part(ell(0, -0.04, 0.1, 0.15), chest, rim=0.012)
        p.part(ell(0, 0.06, 0.09, 0.08), black, rim=0.0)
        p.part(ell(0, 0.13, 0.06, 0.06), black, rim=0.01)
        for s in (-1, 1): p.part(ell(s * 0.045, 0.14, 0.018, 0.016), cheek, rim=0.0)
        p.part([(-0.02, 0.17), (0, 0.32), (0.02, 0.17)], billc, rim=0.0)
        for s in (-1, 1): p.eye(s * 0.03, 0.15, 0.008, C('101010'))
make('Fish_Pit_Clapper', clapper_oropendola, 0.75)

def helmet_giant_water_bug(p, side):
    # a giant water bug (a toe-biter): a broad flat oval brown bug, the wing-cases crossed in an X behind, a small head
    # with a short stabbing beak, two thick hooked forelegs held folded in front to grab, a short breathing strap behind;
    # brass-brown, banded darker at the edges; stubs
    brown, edge, xline, arm, dark = C('7a5a30'), C('4a3418'), C('5a4020'), C('6a4a24'), C('2a1e10')
    if side:
        stubs(p, [(-0.06, 0.06), (0.08, 0.06)], [(-0.02, 0.055), (0.12, 0.055)], dark, (0.02, 0.03))
        p.part([(-0.32, 0.02), (-0.24, -0.06), (0.06, -0.08), (0.2, -0.04), (0.22, 0.04), (-0.28, 0.06)], brown,
               lambda d, p: p.line([(-0.3, 0.03), (0.2, 0.03)], edge, 4, d), rim=0.01)
        p.part(ell(0.25, 0.0, 0.05, 0.035), brown, rim=0.008)
        p.line([(0.29, 0.02), (0.34, 0.05)], dark, 3)
        p.part(tube([(0.18, 0.04), (0.28, 0.1), (0.36, 0.06)], [0.04, 0.035, 0.02]), arm, rim=0.008)
        p.dot(0.26, -0.015, 0.012, C('1a1008'))
    else:
        stubs(p, [(-0.15, -0.04), (0.15, -0.04), (-0.15, -0.14), (0.15, -0.14)], [], dark, (0.05, 0.018))
        p.part(ell(0, -0.06, 0.16, 0.26), brown,
               lambda d, p: (p.line([(-0.12, -0.04), (0.1, -0.28)], xline, 3, d), p.line([(0.12, -0.04), (-0.1, -0.28)], xline, 3, d)), rim=0.012)
        p.part([(-0.15, 0.06), (0.15, 0.06), (0.15, 0.1), (-0.15, 0.1)], edge, rim=0.0)
        p.part(ell(0, 0.22, 0.07, 0.05), brown, rim=0.01)
        p.line([(0, 0.26), (0, 0.32)], dark, 3)
        for s in (-1, 1):
            p.part(tube([(s * 0.12, 0.14), (s * 0.22, 0.24), (s * 0.12, 0.36)], [0.045, 0.04, 0.025]), arm, rim=0.008)
            p.dot(s * 0.05, 0.24, 0.014, C('1a1008'))
        p.line([(0, -0.32), (0, -0.4)], dark, 3)
make('Fish_Pit_HelmetEel', helmet_giant_water_bug, 0.85)

def porthole_jumping_spider(p, side):
    # a jumping spider: a compact furry body, a big square head with two huge round front eyes like portholes, smaller
    # eyes beside them, a round hind body striped in brass and black, two short furry palps in front; stubs
    black, brass, eye, rim_c, palp, dark = C('1e1a16'), C('c8963a'), C('0a0a0a'), C('8a7a5a'), C('e8d8b0'), C('3a3028')
    if side:
        stubs(p, [(-0.04, 0.09), (0.06, 0.09), (0.14, 0.09)], [(0.0, 0.085), (0.1, 0.085), (0.18, 0.085)], dark, (0.02, 0.03))
        p.part(ell(-0.16, 0.0, 0.15, 0.11), black, lambda d, p: [p.line([(x, -0.1), (x - 0.02, 0.1)], brass, 5, d) for x in (-0.24, -0.16, -0.08)], rim=0.012)
        p.part(ell(0.1, -0.02, 0.13, 0.1), black, rim=0.012)
        p.dot(0.2, -0.03, 0.05, rim_c)
        p.dot(0.205, -0.03, 0.04, eye)
        p.dot(0.19, -0.05, 0.012, C('f0f0e8'))
        p.part(ell(0.24, 0.07, 0.03, 0.025), palp, rim=0.0)
    else:
        stubs(p, [(-0.13, 0.0), (0.13, 0.0), (-0.13, 0.08), (0.13, 0.08), (-0.12, -0.08), (0.12, -0.08)], [], dark, (0.04, 0.016))
        p.part(ell(0, -0.2, 0.12, 0.15), black, lambda d, p: [p.line([(-0.11, y), (0.11, y)], brass, 5, d) for y in (-0.28, -0.2, -0.12)], rim=0.012)
        p.part(ell(0, 0.08, 0.14, 0.13), black, rim=0.012)
        for s in (-1, 1):
            p.dot(s * 0.05, 0.19, 0.045, rim_c)
            p.dot(s * 0.05, 0.19, 0.036, eye)
            p.dot(s * 0.04, 0.2, 0.01, C('f0f0e8'))
            p.dot(s * 0.115, 0.15, 0.018, eye)
            p.part(ell(s * 0.06, 0.26, 0.025, 0.03), palp, rim=0.0)
make('Fish_Pit_PortholeOctopus', porthole_jumping_spider, 0.7)

# ------------------------------------------------------------------ redesign 76 (9 Dec): the egg orchard
def pruner_crossbill(p, side):
    # a crossbill: a stocky finch, the male brick-red with dark brown wings and two white wing-bars, a short forked tail,
    # and a heavy bill whose tips cross over each other like a pair of shears
    red, wing, bar, billc, dark = C('c04a30'), C('4a3028'), C('f0ece4'), C('5a4a40'), C('3a2a22')
    if side:
        stubs(p, [(0.0, 0.11)], [(0.04, 0.105)], dark, (0.016, 0.025))
        p.part([(-0.12, 0.0), (-0.3, -0.02), (-0.26, 0.02), (-0.3, 0.05), (-0.12, 0.05)], wing, rim=0.008)
        merged(p, [lambda e: ell(-0.01, 0.02, 0.15 - e, 0.1 - e, -0.05, 60), lambda e: ell(0.13, -0.05, 0.07 - e, 0.065 - e)], red, None)
        p.part([(0.04, -0.05), (-0.2, 0.0), (-0.02, 0.06), (0.08, 0.02)], wing, rim=0.008)
        for k in (0, 1): p.part([(-0.02 - k * 0.07, -0.03 + k * 0.01), (0.0 - k * 0.07, -0.02 + k * 0.01), (-0.03 - k * 0.07, 0.04), (-0.05 - k * 0.07, 0.035)], bar, rim=0.0)
        p.part([(0.18, -0.08), (0.27, -0.03), (0.24, 0.0), (0.2, -0.04)], billc, rim=0.0)
        p.part([(0.18, -0.02), (0.26, -0.07), (0.25, -0.03), (0.19, 0.0)], billc, rim=0.0)
        p.eye(0.15, -0.07, 0.01, C('101010'))
    else:
        stubs(p, [(-0.04, 0.0), (0.04, 0.0)], [], dark, (0.02, 0.02))
        p.part([(-0.05, -0.14), (-0.07, -0.3), (0.0, -0.26), (0.07, -0.3), (0.05, -0.14)], wing, rim=0.008)
        p.part(ell(0, -0.02, 0.11, 0.16), red, rim=0.012)
        for sd in (-1, 1):
            p.part([(sd * 0.04, 0.06), (sd * 0.12, 0.02), (sd * 0.1, -0.18), (sd * 0.05, -0.16)], wing, rim=0.0)
            p.part([(sd * 0.06, -0.02), (sd * 0.115, -0.03), (sd * 0.11, -0.06), (sd * 0.06, -0.05)], bar, rim=0.0)
        p.part(ell(0, 0.13, 0.07, 0.07), red, rim=0.01)
        p.part([(-0.03, 0.18), (0.02, 0.27), (0.01, 0.19)], billc, rim=0.0)
        p.part([(0.03, 0.18), (-0.02, 0.26), (-0.01, 0.19)], billc, rim=0.0)
        for sd in (-1, 1): p.eye(sd * 0.035, 0.15, 0.009, C('101010'))
make('Fish_Pit_PrunerCrab', pruner_crossbill, 0.7)

def brood_oviraptor(p, side):
    # an oviraptor, as big as a man lying down: a feathered dinosaur with a short deep head, a toothless parrot-like
    # beak and a tall rounded crest, a long neck, feathered arms it spreads over its nest like wings, a fan of tail
    # feathers; pale cream barred with rust red, the crest blue-grey; stubs
    cream, barc, crest, beak, dark = C('e0d0b0'), C('a8482c'), C('6a7a90'), C('3a3028'), C('6a5a48')
    if side:
        stubs(p, [(-0.04, 0.14), (0.08, 0.14)], [(0.0, 0.135), (0.12, 0.135)], dark, (0.035, 0.045))
        p.part([(-0.16, 0.0), (-0.44, -0.08), (-0.46, 0.02), (-0.4, 0.08), (-0.16, 0.06)], cream,
               lambda d, p: [p.line([(-0.24 - k * 0.07, -0.03 - k * 0.015), (-0.24 - k * 0.07, 0.07)], barc, 3, d) for k in range(3)], rim=0.01)
        p.part(ell(0.0, 0.04, 0.2, 0.12), cream, lambda d, p: [p.line([(x, -0.07), (x - 0.03, 0.13)], barc, 3, d) for x in (-0.12, -0.05, 0.02, 0.09)], rim=0.012)
        p.part([(0.08, -0.02), (-0.06, 0.0), (-0.2, 0.06), (-0.02, 0.1), (0.12, 0.06)], C('c8b490'),
               lambda d, p: [p.line([(-0.16 + k * 0.06, 0.06), (-0.14 + k * 0.06, 0.1)], barc, 3, d) for k in range(4)], rim=0.008)
        p.part(tube([(0.14, -0.04), (0.22, -0.16), (0.26, -0.26)], [0.055, 0.04, 0.035]), cream, rim=0.008)
        p.part(ell(0.3, -0.3, 0.06, 0.05), cream, rim=0.008)
        p.part([(0.24, -0.33), (0.28, -0.44), (0.34, -0.42), (0.35, -0.33)], crest, rim=0.006)
        p.part([(0.34, -0.31), (0.4, -0.28), (0.35, -0.24)], beak, rim=0.0)
        p.eye(0.31, -0.31, 0.011, C('101010'))
    else:
        stubs(p, [(-0.09, -0.02), (0.09, -0.02)], [], dark, (0.035, 0.04))
        p.part([(-0.06, -0.18), (-0.12, -0.42), (0.0, -0.48), (0.12, -0.42), (0.06, -0.18)], cream,
               lambda d, p: [p.line([(-0.1, y), (0.1, y)], barc, 3, d) for y in (-0.26, -0.34, -0.42)], rim=0.01)
        for sd in (-1, 1):
            p.part([(sd * 0.06, 0.1), (sd * 0.3, 0.04), (sd * 0.32, -0.08), (sd * 0.1, -0.12)], C('c8b490'),
                   lambda d, p, sd=sd: [p.line([(sd * (0.14 + k * 0.05), 0.08), (sd * (0.15 + k * 0.05), -0.1)], barc, 3, d) for k in range(3)], rim=0.008)
        p.part(ell(0, -0.02, 0.12, 0.18), cream, lambda d, p: [p.line([(-0.11, y), (0.11, y)], barc, 3, d) for y in (-0.12, -0.04, 0.04)], rim=0.012)
        p.part(tube([(0, 0.14), (0, 0.28)], [0.05, 0.035]), cream, rim=0.008)
        p.part(ell(0, 0.33, 0.05, 0.06), cream, rim=0.008)
        p.part(ell(0, 0.31, 0.02, 0.05), crest, rim=0.0)
        p.part([(-0.025, 0.38), (0, 0.43), (0.025, 0.38)], beak, rim=0.0)
        for sd in (-1, 1): p.eye(sd * 0.035, 0.35, 0.009, C('101010'))
make('Fish_Pit_BroodEel', brood_oviraptor, 0.9)

def egg_warden_bush_dog(p, side):
    # a bush dog: a low, stocky, short-legged wild dog, dark red-brown shading to near black below and behind, a short
    # blunt muzzle, small round ears, a short bushy tail; they hunt in packs, whistling; stubs
    red, darkc, face, ear, dark = C('8a4a24'), C('3a2418'), C('a86a3a'), C('6a3a1c'), C('241810')
    if side:
        stubs(p, [(-0.16, 0.1), (0.14, 0.1)], [(-0.11, 0.095), (0.19, 0.095)], dark, (0.035, 0.035))
        p.part([(-0.26, -0.02), (-0.38, 0.02), (-0.34, 0.06), (-0.24, 0.04)], darkc, rim=0.008)
        merged(p, [lambda e: ell(-0.02, 0.0, 0.26 - e, 0.1 - e), lambda e: ell(0.28, -0.04, 0.08 - e, 0.07 - e)], red, None)
        p.part([(-0.27, 0.0), (0.1, 0.05), (0.22, 0.06), (0.2, 0.09), (-0.22, 0.09)], darkc, rim=0.0)
        p.part(ell(0.36, -0.02, 0.04, 0.035), face, rim=0.006)
        p.part(ell(0.24, -0.11, 0.03, 0.03), ear, rim=0.006)
        p.dot(0.4, -0.03, 0.012, C('101010'))
        p.eye(0.31, -0.06, 0.01, C('101010'))
    else:
        stubs(p, [(-0.11, -0.16), (0.11, -0.16), (-0.11, 0.14), (0.11, 0.14)], [], dark, (0.04, 0.035))
        p.part([(-0.04, -0.24), (-0.05, -0.38), (0.05, -0.38), (0.04, -0.24)], darkc, rim=0.008)
        p.part(ell(0, -0.02, 0.12, 0.26), red, lambda d, p: p.line([(0, 0.12), (0, -0.22)], C('6a3a1c'), 6, d), rim=0.012)
        p.part(ell(0, 0.28, 0.08, 0.08), red, rim=0.01)
        for sd in (-1, 1): p.part(ell(sd * 0.07, 0.28, 0.03, 0.03), ear, rim=0.006)
        p.part(ell(0, 0.36, 0.04, 0.04), face, rim=0.006)
        p.dot(0, 0.39, 0.012, C('101010'))
        for sd in (-1, 1): p.eye(sd * 0.035, 0.31, 0.01, C('101010'))
make('Fish_Pit_EggWarden', egg_warden_bush_dog, 0.85)

def archivist_orangutan(p, side):
    # an orangutan, an old male: long shaggy orange-red hair, great flat cheek pads round a dark bare face, a throat
    # sac, very long arms (held folded, a book in them), short stubs below; it carries fallen books about the library
    hair, face, pad, arm, book, dark = C('b4521e'), C('4a3428'), C('6a4a38'), C('9a4418'), C('2a4a6a'), C('5a2a10')
    if side:
        stubs(p, [(-0.08, 0.16)], [(-0.02, 0.155)], dark, (0.04, 0.04))
        p.part(ell(-0.06, 0.04, 0.18, 0.15), hair,
               lambda d, p: [p.line([(x, 0.0), (x - 0.03, 0.18)], C('8a3a14'), 3, d) for x in (-0.18, -0.1, -0.02, 0.06)], rim=0.012)
        p.part(ell(0.12, -0.14, 0.1, 0.1), hair, rim=0.01)
        p.part(ell(0.18, -0.13, 0.05, 0.1), pad, rim=0.008)
        p.part(ell(0.2, -0.12, 0.035, 0.05), face, rim=0.0)
        p.part(ell(0.15, -0.04, 0.05, 0.04), pad, rim=0.006)
        p.part([(0.1, 0.06), (0.24, 0.04), (0.24, 0.12), (0.1, 0.14)], book, rim=0.006)
        p.part(tube([(0.0, -0.02), (0.14, 0.02), (0.26, 0.08)], [0.05, 0.045, 0.04]), arm, rim=0.008)
        p.eye(0.21, -0.14, 0.009, C('101010'))
    else:
        stubs(p, [(-0.1, -0.16), (0.1, -0.16)], [], dark, (0.045, 0.04))
        p.part(ell(0, -0.04, 0.17, 0.2), hair,
               lambda d, p: [p.line([(x, -0.2), (x * 1.1, 0.12)], C('8a3a14'), 3, d) for x in (-0.12, -0.04, 0.04, 0.12)], rim=0.012)
        p.part([(-0.12, 0.12), (0.12, 0.12), (0.12, 0.2), (-0.12, 0.2)], book, rim=0.006)
        for sd in (-1, 1): p.part(tube([(sd * 0.16, 0.0), (sd * 0.2, 0.12), (sd * 0.1, 0.2)], [0.05, 0.045, 0.04]), arm, rim=0.008)
        p.part(ell(0, 0.26, 0.09, 0.08), hair, rim=0.01)
        p.part(ell(0, 0.29, 0.14, 0.06), pad, rim=0.008)
        p.part(ell(0, 0.3, 0.05, 0.05), face, rim=0.0)
        for sd in (-1, 1): p.eye(sd * 0.025, 0.31, 0.008, C('101010'))
make('Fish_Pit_Archivist', archivist_orangutan, 0.85)

# ------------------------------------------------------------------ redesign 77 (9 Dec): the upside-down sea
def keel_ogre_faced_spider(p, side):
    # an ogre-faced (net-casting) spider: a long thin stick of a body, grey-brown like a twig, a long narrow hind body
    # with two small humps, a small head-part with two enormous round black eyes staring forward, and held out in front
    # a square of white woolly silk, the net it throws over its prey; stubs
    twig, hump, eye, rimc, net, dark = C('8a7a62'), C('6a5a46'), C('050505'), C('5a4a3a'), C('eeeee8'), C('4a3e30')
    if side:
        stubs(p, [(-0.04, 0.05), (0.06, 0.05)], [(0.0, 0.045), (0.1, 0.045)], dark, (0.016, 0.03))
        p.part(ell(-0.2, 0.0, 0.2, 0.045), twig, lambda d, p: p.line([(-0.38, 0.0), (-0.04, -0.005)], hump, 3, d), rim=0.01)
        for x in (-0.26, -0.16): p.part(ell(x, -0.045, 0.025, 0.02), hump, rim=0.006)
        p.part(ell(0.08, -0.005, 0.09, 0.045), twig, rim=0.01)
        p.dot(0.16, -0.02, 0.04, rimc)
        p.dot(0.165, -0.02, 0.033, eye)
        p.dot(0.155, -0.035, 0.009, C('f0f0e8'))
        p.line([(0.14, 0.02), (0.24, 0.06)], twig, 5)
        p.part([(0.22, 0.0), (0.36, 0.0), (0.36, 0.14), (0.22, 0.14)], net,
               lambda d, p: ([p.line([(x, 0.0), (x, 0.14)], C('b8b8b0'), 1, d) for x in (0.255, 0.29, 0.325)],
                             [p.line([(0.22, y), (0.36, y)], C('b8b8b0'), 1, d) for y in (0.035, 0.07, 0.105)]), rim=0.004)
    else:
        stubs(p, [(-0.07, 0.06), (0.07, 0.06), (-0.07, 0.0), (0.07, 0.0)], [], dark, (0.035, 0.014))
        p.part(ell(0, -0.24, 0.05, 0.22), twig, lambda d, p: p.line([(0, -0.44), (0, -0.04)], hump, 3, d), rim=0.01)
        for sd in (-1, 1): p.part(ell(sd * 0.04, -0.2, 0.02, 0.025), hump, rim=0.006)
        p.part(ell(0, 0.06, 0.06, 0.1), twig, rim=0.01)
        for sd in (-1, 1):
            p.dot(sd * 0.03, 0.15, 0.035, rimc)
            p.dot(sd * 0.03, 0.15, 0.028, eye)
            p.dot(sd * 0.025, 0.16, 0.008, C('f0f0e8'))
            p.line([(sd * 0.04, 0.12), (sd * 0.09, 0.24)], twig, 5)
        p.part([(-0.1, 0.22), (0.1, 0.22), (0.1, 0.36), (-0.1, 0.36)], net,
               lambda d, p: ([p.line([(x, 0.22), (x, 0.36)], C('b8b8b0'), 1, d) for x in (-0.05, 0.0, 0.05)],
                             [p.line([(-0.1, y), (0.1, y)], C('b8b8b0'), 1, d) for y in (0.255, 0.29, 0.325)]), rim=0.004)
make('Fish_Pit_KeelShark', keel_ogre_faced_spider, 1.05)

# ------------------------------------------------------------------ redesign 78 (9 Dec): the drowned kitchen
def pot_vinegaroon(p, side):
    # a vinegaroon (a whip scorpion): a flat, dark, glossy body, a pair of short thick pincer-arms held in front, two
    # long thin feelers (its first legs), and a long thin whip of a tail; it sprays vinegar from the tail's base; stubs
    body, arm, whip, dark, sheen = C('2a2420'), C('5a3424'), C('8a7a68'), C('140e0a'), C('6a5a50')
    if side:
        stubs(p, [(-0.08, 0.05), (0.02, 0.05), (0.1, 0.05)], [(-0.04, 0.045), (0.06, 0.045), (0.14, 0.045)], dark, (0.02, 0.025))
        p.line([(-0.24, 0.0), (-0.36, -0.06), (-0.48, -0.08)], whip, 3)
        p.part(ell(-0.08, 0.0, 0.17, 0.055), body, lambda d, p: [p.line([(x, -0.05), (x, 0.05)], sheen, 2, d) for x in (-0.2, -0.14, -0.08, -0.02)], rim=0.01)
        p.part(ell(0.13, -0.005, 0.07, 0.045), body, rim=0.01)
        p.part(tube([(0.15, 0.01), (0.25, -0.02), (0.3, 0.02)], [0.04, 0.035, 0.03]), arm, rim=0.008)
        p.line([(0.18, -0.02), (0.32, -0.1), (0.44, -0.08)], whip, 2)
        p.dot(0.17, -0.035, 0.008, C('8a8070'))
    else:
        stubs(p, [(-0.12, -0.06), (0.12, -0.06), (-0.12, 0.0), (0.12, 0.0), (-0.11, 0.06), (0.11, 0.06)], [], dark, (0.04, 0.015))
        p.line([(0, -0.26), (0.02, -0.4), (-0.02, -0.52)], whip, 3)
        p.part(ell(0, -0.08, 0.1, 0.18), body, lambda d, p: [p.line([(-0.09, y), (0.09, y)], sheen, 2, d) for y in (-0.18, -0.12, -0.06, 0.0)], rim=0.01)
        p.part(ell(0, 0.14, 0.08, 0.07), body, rim=0.01)
        for sd in (-1, 1):
            p.part(tube([(sd * 0.05, 0.18), (sd * 0.14, 0.24), (sd * 0.08, 0.32)], [0.045, 0.04, 0.035]), arm, rim=0.008)
            p.line([(sd * 0.07, 0.14), (sd * 0.2, 0.3), (sd * 0.24, 0.46)], whip, 2)
        p.dot(0, 0.17, 0.01, C('8a8070'))
make('Fish_Pit_PotHermit', pot_vinegaroon, 0.85)

def ladle_shoveler(p, side):
    # a shoveler (a duck), the drake: a glossy green head, a white breast, chestnut flanks, a pale blue shoulder patch,
    # and a huge long flat black bill widening at the tip like a ladle, that it sieves the water with; golden eye
    green, white, chest, blue, billc, back = C('1e5a3a'), C('f0eee8'), C('a0502a'), C('8ab0d8'), C('1e1e22'), C('3a3a36')
    if side:
        stubs(p, [(0.0, 0.11)], [(0.04, 0.105)], C('d88a3a'), (0.018, 0.025))
        p.part([(-0.16, -0.02), (-0.3, -0.04), (-0.28, 0.04), (-0.16, 0.04)], back, rim=0.008)
        merged(p, [lambda e: ell(-0.02, 0.02, 0.18 - e, 0.09 - e), lambda e: ell(0.15, -0.06, 0.065 - e, 0.06 - e)], white, None)
        p.part(ell(-0.04, 0.04, 0.1, 0.05), chest, rim=0.0)
        p.part([(-0.16, -0.04), (0.06, -0.07), (0.02, -0.02), (-0.16, 0.0)], back, rim=0.0)
        p.part([(-0.04, -0.06), (0.02, -0.065), (0.0, -0.035), (-0.05, -0.035)], blue, rim=0.0)
        p.part(ell(0.15, -0.07, 0.065, 0.06), green, rim=0.008)
        p.part([(0.2, -0.08), (0.34, -0.07), (0.38, -0.04), (0.34, -0.02), (0.2, -0.05)], billc, rim=0.0)
        p.dot(0.16, -0.085, 0.011, C('e8c030'))
        p.dot(0.162, -0.085, 0.005, C('101010'))
    else:
        stubs(p, [(-0.05, 0.0), (0.05, 0.0)], [], C('d88a3a'), (0.02, 0.02))
        p.part([(-0.05, -0.16), (-0.06, -0.28), (0.06, -0.28), (0.05, -0.16)], back, rim=0.008)
        p.part(ell(0, -0.02, 0.12, 0.18), white, rim=0.012)
        for sd in (-1, 1): p.part(ell(sd * 0.08, -0.02, 0.04, 0.12), chest, rim=0.0)
        p.part(ell(0, -0.04, 0.05, 0.14), back, rim=0.0)
        p.part(ell(0, 0.17, 0.06, 0.065), green, rim=0.008)
        p.part([(-0.03, 0.21), (-0.055, 0.34), (0.055, 0.34), (0.03, 0.21)], billc, rim=0.0)
        for sd in (-1, 1): p.dot(sd * 0.045, 0.18, 0.01, C('e8c030'))
make('Fish_Pit_LadleEel', ladle_shoveler, 0.75)

def steam_luna_moth(p, side):
    # a luna moth: broad pale green-white wings, each with a round eyespot, the hind wings drawn out into two long
    # curling tails, a thick white furry body, feathery feelers, a purple-brown edge to the fore wings
    wing, edge, spot, body, feel = C('cfe8c0'), C('8a5a6a'), C('d8b048'), C('f4f2ec'), C('a8a060')
    if side:
        p.part([(0.0, 0.0), (-0.12, -0.3), (0.06, -0.34), (0.08, -0.04)], wing,
               lambda d, p: p.line([(-0.12, -0.3), (0.06, -0.34)], edge, 4, d), rim=0.008)
        p.part([(-0.04, 0.0), (-0.2, -0.16), (-0.3, -0.04), (-0.44, 0.06), (-0.3, 0.02), (-0.12, 0.04)], wing, rim=0.008)
        p.dot(-0.01, -0.2, 0.025, spot)
        p.part(ell(-0.02, 0.02, 0.13, 0.04), body, rim=0.008)
        p.part(ell(0.12, 0.01, 0.035, 0.03), body, rim=0.006)
        p.line([(0.14, -0.01), (0.22, -0.08)], feel, 4)
        p.dot(0.135, 0.0, 0.008, C('101010'))
    else:
        for sd in (-1, 1):
            p.part([(sd * 0.03, 0.1), (sd * 0.3, 0.22), (sd * 0.36, 0.08), (sd * 0.2, -0.02), (sd * 0.03, 0.0)], wing,
                   lambda d, p, sd=sd: p.line([(sd * 0.03, 0.1), (sd * 0.3, 0.22)], edge, 4, d), rim=0.008)
            p.part([(sd * 0.03, -0.02), (sd * 0.24, -0.06), (sd * 0.22, -0.2), (sd * 0.14, -0.42), (sd * 0.1, -0.24), (sd * 0.03, -0.16)], wing, rim=0.008)
            p.dot(sd * 0.2, 0.09, 0.03, spot)
            p.dot(sd * 0.15, -0.1, 0.025, spot)
            p.line([(sd * 0.02, 0.18), (sd * 0.1, 0.3)], feel, 4)
        p.part(ell(0, 0.0, 0.04, 0.16), body, rim=0.008)
        p.part(ell(0, 0.17, 0.035, 0.035), body, rim=0.006)
make('Fish_Pit_SteamJelly', steam_luna_moth, 0.75)

# ------------------------------------------------------------------ redesign 79 (9 Dec): the wishing floor
def penny_gharial(p, side):
    # a gharial: a long low crocodilian, olive-grey-green like verdigris, with a very long, very thin snout full of
    # small teeth ending in a round knob, a long flattened tail with a ridge of scutes; its stomach full of coins; stubs
    green, scute, belly, tooth, dark = C('5a7a62'), C('3a5a44'), C('b8c0a0'), C('f0ead8'), C('2a3a2c')
    if side:
        stubs(p, [(-0.14, 0.06), (0.06, 0.06)], [(-0.1, 0.055), (0.1, 0.055)], dark, (0.03, 0.03))
        p.part([(-0.16, -0.04), (-0.5, 0.0), (-0.16, 0.05)], green, lambda d, p: [p.line([(x, -0.03 + (x + 0.16) * 0.1), (x - 0.02, -0.06 + (x + 0.16) * 0.1)], scute, 3, d) for x in (-0.2, -0.28, -0.36)], rim=0.008)
        p.part(ell(-0.04, 0.0, 0.16, 0.06), green, lambda d, p: p.line([(-0.18, 0.04), (0.1, 0.04)], belly, 5, d), rim=0.01)
        p.part(ell(0.15, -0.01, 0.06, 0.045), green, rim=0.008)
        p.part([(0.19, -0.02), (0.46, -0.01), (0.46, 0.01), (0.19, 0.02)], green, rim=0.006)
        p.dot(0.47, 0.0, 0.018, green)
        for x in (0.24, 0.3, 0.36, 0.42): p.dot(x, 0.015, 0.004, tooth)
        p.eye(0.15, -0.045, 0.01, C('c8a030'))
    else:
        stubs(p, [(-0.08, -0.1), (0.08, -0.1), (-0.08, 0.08), (0.08, 0.08)], [], dark, (0.035, 0.025))
        p.part([(-0.05, -0.16), (0.0, -0.54), (0.05, -0.16)], green, lambda d, p: [p.line([(-0.02, y), (0.02, y)], scute, 3, d) for y in (-0.22, -0.3, -0.38)], rim=0.008)
        p.part(ell(0, 0.0, 0.08, 0.17), green, lambda d, p: [p.line([(-0.05, y), (0.05, y)], scute, 3, d) for y in (-0.1, -0.04, 0.02, 0.08)], rim=0.01)
        p.part(ell(0, 0.18, 0.05, 0.05), green, rim=0.008)
        p.part([(-0.015, 0.22), (-0.012, 0.5), (0.012, 0.5), (0.015, 0.22)], green, rim=0.006)
        p.dot(0, 0.51, 0.022, green)
        for sd in (-1, 1): p.eye(sd * 0.03, 0.19, 0.01, C('c8a030'))
make('Fish_Pit_PennyShark', penny_gharial, 1.0)

def bucket_sandgrouse(p, side):
    # a sandgrouse: a plump pigeon-shaped ground bird, sandy buff finely barred, an orange face, a black-and-white band
    # across the breast, a pointed tail, short feathered stubs; its belly feathers soak up water to carry home
    sand, barc, face, band, white, dark = C('c8a874'), C('8a6a44'), C('d8903a'), C('2a2420'), C('f0ece0'), C('8a7a5a')
    if side:
        stubs(p, [(0.0, 0.1)], [(0.04, 0.095)], dark, (0.02, 0.02))
        p.part([(-0.14, -0.01), (-0.34, 0.02), (-0.14, 0.05)], sand, rim=0.008)
        merged(p, [lambda e: ell(-0.02, 0.02, 0.15 - e, 0.09 - e), lambda e: ell(0.13, -0.05, 0.06 - e, 0.055 - e)], sand,
               lambda d, p: [p.line([(x, -0.06), (x - 0.03, 0.08)], barc, 2, d) for x in (-0.12, -0.06, 0.0)])
        p.part([(0.08, -0.02), (0.13, -0.02), (0.1, 0.08), (0.05, 0.08)], white, rim=0.0)
        p.part([(0.1, -0.02), (0.13, -0.02), (0.1, 0.07), (0.07, 0.07)], band, rim=0.0)
        p.part(ell(0.15, -0.05, 0.04, 0.035), face, rim=0.0)
        p.part([(0.19, -0.06), (0.23, -0.05), (0.19, -0.035)], C('6a6a6a'), rim=0.0)
        p.eye(0.15, -0.06, 0.009, C('101010'))
    else:
        stubs(p, [(-0.04, 0.0), (0.04, 0.0)], [], dark, (0.02, 0.02))
        p.part([(-0.04, -0.14), (0.0, -0.34), (0.04, -0.14)], sand, rim=0.008)
        p.part(ell(0, -0.02, 0.11, 0.15), sand, lambda d, p: [p.line([(-0.1, y), (0.1, y)], barc, 2, d) for y in (-0.12, -0.06, 0.0)], rim=0.012)
        p.part([(-0.1, 0.07), (0.1, 0.07), (0.09, 0.1), (-0.09, 0.1)], band, rim=0.0)
        p.part(ell(0, 0.14, 0.06, 0.06), face, rim=0.01)
        p.part([(-0.015, 0.19), (0, 0.23), (0.015, 0.19)], C('6a6a6a'), rim=0.0)
        for sd in (-1, 1): p.eye(sd * 0.035, 0.15, 0.008, C('101010'))
make('Fish_Pit_BucketCrab', bucket_sandgrouse, 0.7)

def rope_gordian_worm(p, side):
    # a gordian (horsehair) worm, as long as a rope: a smooth brown cord as thick as a thumb, looped and knotted on
    # itself, the tail end split in two; it hangs down out of the dark like an old well rope
    brown, dark, hi = C('8a6a40'), C('4a3420'), C('b8986a')
    pts = []
    for i in range(240):
        t = i / 239.0
        x = -0.36 + 0.72 * t + 0.1 * math.sin(t * 17.0)
        y = 0.12 * math.sin(t * 11.0) + 0.05 * math.cos(t * 23.0)
        pts.append((x, y) if side else (-y, x))
    for (x, y) in pts: p.dot(x, y, 0.03, dark)
    for (x, y) in pts: p.dot(x, y, 0.022, brown)
    for (x, y) in pts[10:230:2]: p.dot(x - 0.006, y - 0.008, 0.007, hi)
    (ax, ay) = pts[0]
    for dy in (-1, 1):
        q = [(ax - 0.06 * k / 6.0, ay + dy * 0.05 * k / 6.0) for k in range(7)] if side else [(ax + dy * 0.05 * k / 6.0, ay - 0.06 * k / 6.0) for k in range(7)]
        for (x, y) in q: p.dot(x, y, 0.016, brown)
make('Fish_Pit_RopeEel', rope_gordian_worm, 1.1)

def wish_puffin(p, side):
    # a puffin: a small round black-and-white seabird, a white face, a huge triangular bill striped red, yellow and
    # blue-grey, orange stubs; it carries a row of coins crosswise in its bill
    black, white, red, yellow, grey, coin = C('1e1c1c'), C('f2f0ec'), C('d8502a'), C('e8c040'), C('6a7a8a'), C('d8b050')
    if side:
        stubs(p, [(0.0, 0.12)], [(0.04, 0.115)], C('e87a2a'), (0.02, 0.02))
        p.part([(-0.12, 0.0), (-0.24, 0.02), (-0.12, 0.05)], black, rim=0.008)
        merged(p, [lambda e: ell(-0.02, 0.02, 0.14 - e, 0.1 - e), lambda e: ell(0.12, -0.06, 0.07 - e, 0.065 - e)], black, None)
        p.part(ell(0.0, 0.05, 0.1, 0.06), white, rim=0.0)
        p.part(ell(0.13, -0.06, 0.05, 0.045), white, rim=0.0)
        p.part([(0.17, -0.1), (0.27, -0.05), (0.17, -0.0)], red, lambda d, p: p.line([(0.18, -0.09), (0.18, -0.01)], grey, 4, d), rim=0.0)
        p.part([(0.17, -0.07), (0.21, -0.06), (0.21, -0.03), (0.17, -0.03)], yellow, rim=0.0)
        for k in range(3): p.dot(0.22 + k * 0.012, 0.0 + k * 0.005, 0.02, coin)
        p.eye(0.13, -0.07, 0.009, C('101010'))
    else:
        stubs(p, [(-0.04, 0.0), (0.04, 0.0)], [], C('e87a2a'), (0.02, 0.02))
        p.part([(-0.04, -0.12), (0.0, -0.22), (0.04, -0.12)], black, rim=0.008)
        p.part(ell(0, -0.01, 0.11, 0.13), black, rim=0.012)
        p.part(ell(0, 0.13, 0.065, 0.06), white, rim=0.01)
        p.part([(-0.035, 0.17), (0, 0.26), (0.035, 0.17)], red, rim=0.0)
        for sd in (-1, 1):
            for k in range(2): p.dot(sd * (0.05 + k * 0.035), 0.21, 0.02, coin)
            p.eye(sd * 0.03, 0.14, 0.008, C('101010'))
make('Fish_Pit_WishJelly', wish_puffin, 0.7)

def coin_sengi(p, side):
    # a sengi (an elephant shrew): a small round brown-and-grey body, a long thin twitching trunk of a nose, big dark
    # eyes ringed white, large round ears, a long thin tail; stubs
    fur, belly, nose, ring, ear, dark = C('8a6a4a'), C('d8c8a8'), C('6a4a3a'), C('f0ece0'), C('9a7a5a'), C('4a3a2a')
    if side:
        stubs(p, [(-0.06, 0.08), (0.06, 0.08)], [(-0.03, 0.075), (0.09, 0.075)], dark, (0.02, 0.03))
        p.line([(-0.16, 0.02), (-0.3, 0.06), (-0.42, 0.04)], nose, 3)
        p.part(ell(-0.02, 0.0, 0.15, 0.08), fur, lambda d, p: p.line([(-0.12, 0.06), (0.1, 0.06)], belly, 5, d), rim=0.01)
        p.part(ell(0.15, -0.03, 0.06, 0.05), fur, rim=0.008)
        p.part(ell(0.12, -0.09, 0.03, 0.035), ear, rim=0.006)
        p.part(tube([(0.2, -0.02), (0.3, 0.0), (0.36, 0.03)], [0.022, 0.014, 0.01]), nose, rim=0.006)
        p.dot(0.16, -0.04, 0.016, ring)
        p.dot(0.162, -0.04, 0.011, C('101010'))
    else:
        stubs(p, [(-0.07, -0.08), (0.07, -0.08), (-0.07, 0.06), (0.07, 0.06)], [], dark, (0.03, 0.02))
        p.line([(0, -0.14), (0.03, -0.3), (0.0, -0.42)], nose, 3)
        p.part(ell(0, -0.02, 0.08, 0.14), fur, rim=0.01)
        p.part(ell(0, 0.14, 0.05, 0.06), fur, rim=0.008)
        for sd in (-1, 1):
            p.part(ell(sd * 0.05, 0.12, 0.03, 0.025), ear, rim=0.006)
            p.dot(sd * 0.035, 0.16, 0.014, ring)
            p.dot(sd * 0.035, 0.16, 0.009, C('101010'))
        p.part(tube([(0, 0.19), (0, 0.28), (0.02, 0.36)], [0.022, 0.014, 0.01]), nose, rim=0.006)
make('Fish_Pit_Grubber', coin_sengi, 0.7)

# ------------------------------------------------------------------ redesign 80 (9 Dec): the upturned aquarium
def turnkey_dimetrodon(p, side):
    # a dimetrodon (a sail-backed hunter from before the dinosaurs, nearer to us than to lizards): a long low body, a
    # tall sail of skin on long spines along the back like the bars of a cell door, a big deep head with two sizes of
    # teeth, a long tail; iron-grey, the sail rust; an iron key in its jaws; stubs
    grey, sail, spine, tooth, key, dark = C('5a5a5e'), C('8a4a32'), C('3a2a24'), C('f0ead8'), C('8a8a90'), C('2a2a2e')
    if side:
        stubs(p, [(-0.14, 0.08), (0.08, 0.08)], [(-0.1, 0.075), (0.12, 0.075)], dark, (0.035, 0.035))
        p.part([(-0.2, -0.04), (-0.12, -0.32), (0.0, -0.38), (0.1, -0.3), (0.14, -0.05)], sail,
               lambda d, p: [p.line([(x, -0.04), (x, -0.36 + abs(x) * 0.5)], spine, 3, d) for x in (-0.16, -0.1, -0.04, 0.02, 0.08)], rim=0.01)
        p.part([(-0.2, -0.02), (-0.52, 0.04), (-0.2, 0.06)], grey, rim=0.008)
        p.part(ell(-0.03, 0.01, 0.2, 0.07), grey, rim=0.01)
        p.part([(0.14, -0.06), (0.3, -0.05), (0.36, 0.0), (0.3, 0.05), (0.16, 0.05)], grey, rim=0.01)
        for x in (0.22, 0.27, 0.32): p.part([(x, 0.0), (x + 0.012, 0.025), (x + 0.024, 0.0)], tooth, rim=0.0)
        p.line([(0.3, 0.02), (0.42, 0.03)], key, 4)
        p.dot(0.44, 0.03, 0.02, key)
        p.dot(0.44, 0.03, 0.009, dark)
        p.eye(0.24, -0.03, 0.01, C('c8a030'))
    else:
        stubs(p, [(-0.1, -0.1), (0.1, -0.1), (-0.1, 0.12), (0.1, 0.12)], [], dark, (0.04, 0.03))
        p.part([(-0.04, -0.2), (0.0, -0.54), (0.04, -0.2)], grey, rim=0.008)
        p.part(ell(0, 0.0, 0.08, 0.22), grey, rim=0.01)
        p.part([(-0.025, -0.2), (0.025, -0.2), (0.025, 0.16), (-0.025, 0.16)], sail,
               lambda d, p: [p.line([(-0.025, y), (0.025, y)], spine, 3, d) for y in (-0.14, -0.06, 0.02, 0.1)], rim=0.006)
        p.part([(-0.06, 0.2), (-0.05, 0.38), (0.0, 0.42), (0.05, 0.38), (0.06, 0.2)], grey, rim=0.01)
        p.line([(0.0, 0.4), (0.08, 0.48)], key, 4)
        p.dot(0.09, 0.49, 0.02, key)
        p.dot(0.09, 0.49, 0.009, dark)
        for sd in (-1, 1): p.eye(sd * 0.04, 0.3, 0.01, C('c8a030'))
make('Fish_Pit_Turnkey', turnkey_dimetrodon, 1.0)

def tank_barn_owl(p, side):
    # a barn owl: a pale heart-shaped white face with small dark eyes, golden-buff back and wings speckled grey, white
    # underneath, long feathered stubs, silent soft wings
    buff, face, rimc, grey, white, dark = C('d8a860'), C('f6f2ea'), C('c89a60'), C('8a8478'), C('f2eee4'), C('d8d0c0')
    if side:
        stubs(p, [(0.02, 0.13)], [(0.06, 0.125)], dark, (0.02, 0.03))
        p.part([(-0.1, -0.02), (-0.26, 0.06), (-0.1, 0.06)], buff, rim=0.008)
        merged(p, [lambda e: ell(-0.01, 0.02, 0.13 - e, 0.12 - e), lambda e: ell(0.1, -0.1, 0.08 - e, 0.08 - e)], white, None)
        p.part(ell(-0.04, -0.01, 0.12, 0.075, -0.15), buff,
               lambda d, p: [p.dot(x, y, 0.006, grey, d) for (x, y) in ((-0.08, -0.04), (-0.02, -0.02), (-0.06, 0.03), (0.0, 0.04))], rim=0.008)
        p.part(ell(0.13, -0.1, 0.05, 0.075), face, rim=0.0)
        p.part([(0.17, -0.08), (0.19, -0.06), (0.17, -0.05)], C('c8b8a0'), rim=0.0)
        p.eye(0.15, -0.11, 0.011, C('101010'))
    else:
        stubs(p, [(-0.04, 0.02), (0.04, 0.02)], [], dark, (0.02, 0.02))
        p.part([(-0.05, -0.14), (0.0, -0.24), (0.05, -0.14)], buff, rim=0.008)
        p.part(ell(0, -0.02, 0.13, 0.16), buff,
               lambda d, p: [p.dot(x, y, 0.007, grey, d) for (x, y) in ((-0.06, -0.08), (0.05, -0.06), (-0.03, 0.0), (0.06, 0.03), (0.0, -0.12))], rim=0.012)
        p.part([(0.0, 0.1), (-0.1, 0.12), (-0.11, 0.2), (-0.05, 0.25), (0.0, 0.22), (0.05, 0.25), (0.11, 0.2), (0.1, 0.12)], rimc, rim=0.008)
        p.part([(0.0, 0.11), (-0.085, 0.13), (-0.095, 0.195), (-0.045, 0.235), (0.0, 0.21), (0.045, 0.235), (0.095, 0.195), (0.085, 0.13)], face, rim=0.0)
        for sd in (-1, 1): p.eye(sd * 0.04, 0.19, 0.012, C('101010'))
        p.part([(-0.012, 0.16), (0, 0.13), (0.012, 0.16)], C('c8b8a0'), rim=0.0)
make('Fish_Pit_TankJelly', tank_barn_owl, 0.85)

# ------------------------------------------------------------------ redesign 81 (9 Dec): the drowned theatre
def curtain_golden_pheasant(p, side):
    # a golden pheasant, the cock: scarlet below, a golden crest, an orange-gold cape over the neck barred in black,
    # a green back, and a very long cinnamon tail barred dark, hanging like a curtain; stubs
    red, gold, cape, bar, green, tail, dark = C('c82a20'), C('f0c830'), C('e89a2a'), C('2a1e14'), C('2a6a3a'), C('b87a3a'), C('8a6a4a')
    if side:
        stubs(p, [(0.02, 0.1)], [(0.06, 0.095)], dark, (0.02, 0.03))
        p.part([(-0.1, -0.02), (-0.52, 0.0), (-0.52, 0.04), (-0.1, 0.04)], tail,
               lambda d, p: [p.line([(x, 0.0), (x - 0.02, 0.04)], bar, 3, d) for x in (-0.18, -0.26, -0.34, -0.42)], rim=0.008)
        merged(p, [lambda e: ell(0.0, 0.02, 0.14 - e, 0.08 - e), lambda e: ell(0.14, -0.08, 0.05 - e, 0.05 - e)], red, None)
        p.part([(-0.08, -0.05), (0.06, -0.07), (0.04, -0.02), (-0.1, 0.0)], green, rim=0.0)
        p.part([(0.08, -0.12), (0.16, -0.1), (0.14, 0.0), (0.04, -0.02)], cape,
               lambda d, p: [p.line([(0.06 + k * 0.025, -0.1 + k * 0.01), (0.04 + k * 0.025, -0.02)], bar, 2, d) for k in range(4)], rim=0.006)
        p.part([(0.1, -0.12), (0.04, -0.16), (0.16, -0.13)], gold, rim=0.0)
        p.part([(0.18, -0.09), (0.22, -0.08), (0.18, -0.07)], C('d8c8a0'), rim=0.0)
        p.eye(0.16, -0.095, 0.008, C('101010'))
    else:
        stubs(p, [(-0.04, 0.02), (0.04, 0.02)], [], dark, (0.02, 0.02))
        p.part([(-0.03, -0.12), (-0.04, -0.52), (0.04, -0.52), (0.03, -0.12)], tail,
               lambda d, p: [p.line([(-0.035, y), (0.035, y)], bar, 3, d) for y in (-0.2, -0.28, -0.36, -0.44)], rim=0.008)
        p.part(ell(0, -0.02, 0.09, 0.14), red, rim=0.012)
        p.part(ell(0, -0.04, 0.05, 0.1), green, rim=0.0)
        p.part(ell(0, 0.1, 0.09, 0.06), cape, lambda d, p: [p.line([(-0.08, y), (0.08, y)], bar, 2, d) for y in (0.08, 0.11)], rim=0.006)
        p.part(ell(0, 0.17, 0.04, 0.05), gold, rim=0.006)
        p.part([(-0.012, 0.21), (0, 0.24), (0.012, 0.21)], C('d8c8a0'), rim=0.0)
        for sd in (-1, 1): p.eye(sd * 0.025, 0.18, 0.007, C('101010'))
make('Fish_Pit_CurtainJelly', curtain_golden_pheasant, 0.8)

def prompt_mockingbird(p, side):
    # a mockingbird: a slim grey songbird, paler below, dark wings with a broad white patch, a long dark tail edged in
    # white, a thin dark bill; it repeats everything it hears
    grey, pale, wing, white, billc, dark = C('8a8a88'), C('e0deda'), C('4a4a4a'), C('f4f4f0'), C('2a2a2a'), C('4a4440')
    if side:
        stubs(p, [(0.0, 0.1)], [(0.04, 0.095)], dark, (0.016, 0.025))
        p.part([(-0.12, -0.01), (-0.38, 0.0), (-0.38, 0.04), (-0.12, 0.04)], wing, lambda d, p: p.line([(-0.16, 0.035), (-0.36, 0.035)], white, 3, d), rim=0.008)
        merged(p, [lambda e: ell(-0.01, 0.02, 0.14 - e, 0.08 - e), lambda e: ell(0.13, -0.05, 0.055 - e, 0.05 - e)], grey, lambda d, p: p.line([(-0.08, 0.06), (0.12, 0.04)], pale, 8, d))
        p.part([(0.04, -0.05), (-0.16, -0.01), (-0.02, 0.04), (0.08, 0.0)], wing, lambda d, p: p.line([(-0.04, -0.02), (0.02, -0.03)], white, 5, d), rim=0.008)
        p.part([(0.18, -0.06), (0.26, -0.05), (0.18, -0.04)], billc, rim=0.0)
        p.eye(0.14, -0.06, 0.008, C('d8a830'))
    else:
        stubs(p, [(-0.04, 0.0), (0.04, 0.0)], [], dark, (0.02, 0.02))
        p.part([(-0.04, -0.12), (-0.05, -0.38), (0.05, -0.38), (0.04, -0.12)], wing, lambda d, p: [p.line([(sd * 0.045, -0.14), (sd * 0.045, -0.36)], white, 3, d) for sd in (-1, 1)], rim=0.008)
        p.part(ell(0, -0.01, 0.09, 0.14), grey, rim=0.012)
        for sd in (-1, 1): p.part([(sd * 0.04, 0.06), (sd * 0.1, 0.02), (sd * 0.08, -0.14), (sd * 0.04, -0.12)], wing, lambda d, p, sd=sd: p.line([(sd * 0.07, 0.0), (sd * 0.08, -0.04)], white, 5, d), rim=0.0)
        p.part(ell(0, 0.12, 0.05, 0.055), grey, rim=0.01)
        p.part([(-0.01, 0.17), (0, 0.24), (0.01, 0.17)], billc, rim=0.0)
        for sd in (-1, 1): p.eye(sd * 0.025, 0.13, 0.007, C('d8a830'))
make('Fish_Pit_PromptCrab', prompt_mockingbird, 0.65)

def ghost_light_fennec(p, side):
    # a fennec: a tiny cream fox with enormous ears, a short sharp face, a black-tipped bushy tail, and eyes that throw
    # back the light like two lamps; stubs
    cream, inner, tip, eyeshine, dark = C('ecd8b0'), C('e8b8a0'), C('2a2420'), C('f8f4c8'), C('b89a70')
    if side:
        stubs(p, [(-0.1, 0.09), (0.06, 0.09)], [(-0.06, 0.085), (0.1, 0.085)], dark, (0.025, 0.035))
        p.part([(-0.14, -0.01), (-0.3, -0.06), (-0.4, -0.02), (-0.3, 0.04), (-0.14, 0.04)], cream, rim=0.008)
        p.part(ell(-0.37, -0.02, 0.04, 0.035), tip, rim=0.0)
        p.part(ell(-0.03, 0.02, 0.14, 0.07), cream, rim=0.01)
        p.part(ell(0.14, -0.03, 0.06, 0.05), cream, rim=0.008)
        p.part([(0.06, -0.06), (0.0, -0.3), (0.08, -0.26), (0.16, -0.08)], cream, rim=0.0)
        p.part([(0.08, -0.09), (0.04, -0.25), (0.08, -0.23), (0.13, -0.09)], inner, rim=0.0)
        p.part([(0.18, -0.04), (0.25, -0.02), (0.18, 0.0)], cream, rim=0.006)
        p.dot(0.25, -0.02, 0.01, tip)
        p.dot(0.16, -0.045, 0.016, eyeshine)
    else:
        stubs(p, [(-0.07, -0.08), (0.07, -0.08), (-0.07, 0.08), (0.07, 0.08)], [], dark, (0.03, 0.025))
        p.part([(-0.05, -0.14), (-0.07, -0.34), (0.0, -0.4), (0.07, -0.34), (0.05, -0.14)], cream, rim=0.008)
        p.part(ell(0, -0.38, 0.04, 0.035), tip, rim=0.0)
        p.part(ell(0, -0.01, 0.08, 0.15), cream, rim=0.01)
        for sd in (-1, 1):
            p.part([(sd * 0.02, 0.14), (sd * 0.2, 0.22), (sd * 0.24, 0.3), (sd * 0.04, 0.24)], cream, rim=0.0)
            p.part([(sd * 0.05, 0.17), (sd * 0.18, 0.23), (sd * 0.2, 0.27), (sd * 0.06, 0.22)], inner, rim=0.0)
        p.part(ell(0, 0.17, 0.05, 0.06), cream, rim=0.008)
        p.part([(-0.02, 0.21), (0, 0.27), (0.02, 0.21)], cream, rim=0.006)
        p.dot(0, 0.27, 0.01, tip)
        for sd in (-1, 1): p.dot(sd * 0.025, 0.19, 0.014, eyeshine)
make('Fish_Pit_GhostLightJelly', ghost_light_fennec, 0.85)

def understudy_margay(p, side):
    # a margay: a small slender spotted cat, tawny with long black-ringed rosettes, huge dark eyes, a long ringed tail;
    # it mimics the calls of other animals; stubs
    tawny, spot, pale, eye, dark = C('c8904a'), C('2a1e14'), C('ecdcc0'), C('1a1a10'), C('6a4a2a')
    if side:
        stubs(p, [(-0.14, 0.09), (0.1, 0.09)], [(-0.1, 0.085), (0.14, 0.085)], dark, (0.025, 0.035))
        p.part(tube([(-0.2, 0.0), (-0.34, -0.04), (-0.48, -0.02)], [0.03, 0.025, 0.022]), tawny,
               lambda d, p: [p.line([(x, -0.05), (x, 0.02)], spot, 3, d) for x in (-0.28, -0.36, -0.44)], rim=0.008)
        p.part(ell(-0.03, 0.01, 0.2, 0.075), tawny,
               lambda d, p: ([p.dot(x, y, 0.016, spot, d) for (x, y) in ((-0.16, -0.02), (-0.08, -0.04), (0.0, -0.02), (0.08, -0.03), (-0.12, 0.03), (-0.02, 0.03), (0.06, 0.03))],
                             p.line([(-0.16, 0.06), (0.12, 0.06)], pale, 5, d)), rim=0.01)
        p.part(ell(0.2, -0.04, 0.065, 0.055), tawny, rim=0.008)
        p.part([(0.17, -0.08), (0.19, -0.13), (0.22, -0.08)], tawny, rim=0.006)
        p.part(ell(0.25, -0.02, 0.03, 0.025), pale, rim=0.0)
        p.dot(0.22, -0.05, 0.016, eye)
    else:
        stubs(p, [(-0.08, -0.12), (0.08, -0.12), (-0.08, 0.1), (0.08, 0.1)], [], dark, (0.03, 0.025))
        p.part(tube([(0, -0.18), (0.03, -0.34), (0.0, -0.5)], [0.03, 0.025, 0.022]), tawny,
               lambda d, p: [p.line([(-0.03, y), (0.03, y)], spot, 3, d) for y in (-0.26, -0.34, -0.42)], rim=0.008)
        p.part(ell(0, -0.01, 0.08, 0.2), tawny,
               lambda d, p: [p.dot(x, y, 0.016, spot, d) for (x, y) in ((-0.04, -0.12), (0.04, -0.08), (-0.04, -0.02), (0.04, 0.03), (-0.03, 0.09), (0.03, -0.15))], rim=0.01)
        p.part(ell(0, 0.24, 0.065, 0.06), tawny, rim=0.008)
        for sd in (-1, 1):
            p.part([(sd * 0.03, 0.27), (sd * 0.07, 0.33), (sd * 0.07, 0.25)], tawny, rim=0.006)
            p.dot(sd * 0.03, 0.26, 0.016, eye)
make('Fish_Pit_Understudy', understudy_margay, 0.9)

def footlight_firefly(p, side):
    # a firefly: a long soft dark beetle, its wing-cases edged in pale yellow, a rosy shield over the head with a dark
    # spot, and the last segments of its belly a lantern that glows warm amber from beneath; stubs
    dark, edge, shield, spot, lamp, glow = C('2a2622'), C('d8c870'), C('e89a8a'), C('2a1e1e'), C('f8d860'), C('f8e8a0')
    if side:
        stubs(p, [(-0.02, 0.05), (0.06, 0.05)], [(0.02, 0.045), (0.1, 0.045)], C('4a3e30'), (0.016, 0.025))
        p.part(ell(-0.22, 0.03, 0.08, 0.04), lamp, rim=0.006)
        p.dot(-0.22, 0.05, 0.03, glow)
        p.part(ell(-0.06, -0.01, 0.17, 0.05), dark, lambda d, p: p.line([(-0.22, 0.03), (0.1, 0.02)], edge, 3, d), rim=0.01)
        p.part(ell(0.13, -0.01, 0.05, 0.035), shield, lambda d, p: p.dot(0.13, -0.01, 0.014, spot, d), rim=0.006)
        p.line([(0.17, 0.0), (0.26, -0.06), (0.32, -0.04)], C('6a5a4a'), 2)
    else:
        stubs(p, [(-0.08, 0.02), (0.08, 0.02), (-0.08, 0.08), (0.08, 0.08)], [], C('4a3e30'), (0.03, 0.014))
        p.part(ell(0, -0.24, 0.06, 0.07), lamp, rim=0.006)
        p.dot(0, -0.24, 0.04, glow)
        p.part(ell(0, -0.04, 0.08, 0.18), dark, lambda d, p: (p.line([(0, 0.12), (0, -0.2)], C('4a4440'), 2, d), [p.line([(sd * 0.075, 0.1), (sd * 0.07, -0.18)], edge, 3, d) for sd in (-1, 1)]), rim=0.01)
        p.part(ell(0, 0.15, 0.06, 0.05), shield, lambda d, p: p.dot(0, 0.15, 0.016, spot, d), rim=0.006)
        for sd in (-1, 1): p.line([(sd * 0.02, 0.2), (sd * 0.06, 0.3), (sd * 0.05, 0.38)], C('6a5a4a'), 2)
make('Fish_Pit_FootlightSnail', footlight_firefly, 0.7)

# ------------------------------------------------------------------ redesign 82 (9 Dec): the drowned menagerie
def escapologist_spiny_mouse(p, side):
    # a spiny mouse: a small sandy-grey mouse whose back is a mat of stiff pale spines, big round ears, a white belly,
    # a short tail; its skin tears away when it is caught and it runs off without it, and the skin grows back; stubs
    sand, spine, belly, ear, eye, dark = C('a8906a'), C('d8ccb0'), C('ece4d4'), C('d8a8a0'), C('141010'), C('6a5a48')
    if side:
        stubs(p, [(-0.1, 0.08), (0.1, 0.08)], [(-0.06, 0.075), (0.14, 0.075)], dark, (0.022, 0.03))
        p.part(tube([(-0.2, 0.04), (-0.32, 0.06), (-0.4, 0.04)], [0.02, 0.016, 0.012]), C('c8a898'), rim=0.006)
        p.part(ell(0.0, 0.03, 0.2, 0.06), belly, rim=0.008)
        p.part(ell(-0.02, -0.01, 0.2, 0.08), sand,
               lambda d, p: [p.dot(x, y, 0.014, spine, d) for x in (-0.16, -0.11, -0.06, -0.01, 0.04, 0.09) for y in (-0.06, -0.03)], rim=0.01)
        p.part(ell(0.21, 0.0, 0.08, 0.055, a=0.15), sand, rim=0.008)
        p.part(ell(0.16, -0.08, 0.045, 0.05), ear, rim=0.006)
        p.dot(0.22, -0.02, 0.018, eye)
        p.dot(0.29, 0.02, 0.01, C('c87878'))
        for sd in (-1, 1): p.line([(0.27, 0.01), (0.36, 0.01 + sd * 0.035)], C('e8e0d0'), 1)
    else:
        stubs(p, [(-0.09, -0.1), (0.09, -0.1), (-0.09, 0.08), (0.09, 0.08)], [], dark, (0.03, 0.022))
        p.part(tube([(0, -0.18), (0.02, -0.3), (0.0, -0.38)], [0.02, 0.016, 0.012]), C('c8a898'), rim=0.006)
        p.part(ell(0, -0.02, 0.1, 0.19), sand,
               lambda d, p: [p.dot(x, y, 0.014, spine, d) for y in (-0.13, -0.08, -0.03, 0.02, 0.07, 0.12) for x in (-0.05, 0.0, 0.05)], rim=0.01)
        p.part(ell(0, 0.22, 0.07, 0.08), sand, rim=0.008)
        for sd in (-1, 1):
            p.part(ell(sd * 0.075, 0.2, 0.045, 0.045), ear, rim=0.006)
            p.dot(sd * 0.035, 0.25, 0.016, eye)
make('Fish_Pit_Escapologist', escapologist_spiny_mouse, 0.9)

def maneater_dhole(p, side):
    # a dhole: a lean rust-red wild dog with a white throat and belly, short rounded ears, and a heavy bushy black tail;
    # it whistles to its pair in the dark, and it was the menagerie's man-eater; stubs
    rust, pale, black, eye, dark, nose = C('b8582a'), C('ecdcc4'), C('241a16'), C('f0c040'), C('6a3a1e'), C('1a1210')
    if side:
        stubs(p, [(-0.2, 0.1), (0.14, 0.1)], [(-0.15, 0.095), (0.19, 0.095)], dark, (0.03, 0.045))
        p.part(tube([(-0.28, -0.02), (-0.38, 0.01), (-0.46, 0.07)], [0.035, 0.05, 0.04]), rust, rim=0.01)
        p.part(ell(-0.45, 0.06, 0.055, 0.045, a=0.6), black, rim=0.006)
        p.part(ell(-0.04, 0.0, 0.27, 0.09), rust, lambda d, p: p.part(ell(0.0, 0.065, 0.2, 0.03), pale, rim=0.0), rim=0.012)
        p.part(ell(0.25, -0.06, 0.08, 0.07), rust, lambda d, p: p.part(ell(0.25, -0.02, 0.06, 0.03), pale, rim=0.0), rim=0.01)
        p.part([(0.29, -0.09), (0.37, -0.065), (0.38, -0.035), (0.3, -0.02)], rust, rim=0.008)
        p.dot(0.375, -0.055, 0.016, nose)
        p.part(ell(0.21, -0.14, 0.035, 0.04), rust, lambda d, p: p.dot(0.21, -0.14, 0.018, pale, d), rim=0.006)
        p.dot(0.29, -0.08, 0.016, eye)
        p.dot(0.29, -0.08, 0.008, nose)
    else:
        stubs(p, [(-0.11, -0.16), (0.11, -0.16), (-0.11, 0.14), (0.11, 0.14)], [], dark, (0.035, 0.03))
        p.part(tube([(0, -0.26), (0.03, -0.38), (0.0, -0.48)], [0.035, 0.05, 0.04]), rust, rim=0.01)
        p.part(ell(0.0, -0.47, 0.045, 0.055), black, rim=0.006)
        p.part(ell(0, -0.02, 0.1, 0.27), rust, lambda d, p: p.line([(0, 0.2), (0, -0.2)], C('8a3e1c'), 4, d), rim=0.012)
        p.part(ell(0, 0.27, 0.075, 0.075), rust, rim=0.01)
        p.part(ell(0, 0.35, 0.04, 0.05), rust, lambda d, p: p.dot(0, 0.39, 0.016, nose, d), rim=0.008)
        for sd in (-1, 1):
            p.part(ell(sd * 0.075, 0.26, 0.035, 0.035), rust, lambda d, p, sd=sd: p.dot(sd * 0.075, 0.26, 0.018, pale, d), rim=0.006)
            p.dot(sd * 0.035, 0.31, 0.014, eye)
make('Fish_Pit_TigerShark', maneater_dhole, 1.0)

# ------------------------------------------------------------------ redesign 83 (9 Dec): the drowned lighthouse
def stair_wallcreeper(p, side):
    # a wallcreeper: a small soft-grey bird with a black throat, a long fine down-curved bill, a short dark tail, and
    # broad rounded wings of crimson with white spots on the black tips, always flicking open as it goes; stubs
    grey, black, crimson, spot, eye, bill = C('a8b0b4'), C('22242a'), C('d83a48'), C('f4f0ec'), C('101010'), C('9a9aa4')
    if side:
        stubs(p, [(0.0, 0.1)], [(0.04, 0.095)], C('3a3a3a'), (0.02, 0.03))
        p.part([(-0.16, 0.0), (-0.3, 0.02), (-0.3, 0.06), (-0.14, 0.05)], black, rim=0.006)
        p.part(ell(-0.02, 0.02, 0.17, 0.08), grey, rim=0.01)
        p.part(ell(-0.04, -0.01, 0.13, 0.065, a=-0.15), crimson,
               lambda d, p: (p.part(ell(-0.15, 0.01, 0.05, 0.04), black, rim=0.0), [p.dot(x, y, 0.012, spot, d) for (x, y) in ((-0.15, 0.0), (-0.12, 0.025))]), rim=0.008)
        p.part(ell(0.15, -0.03, 0.065, 0.06), grey, lambda d, p: p.part(ell(0.17, 0.0, 0.04, 0.03), black, rim=0.0), rim=0.008)
        p.line([(0.2, -0.03), (0.3, -0.01), (0.38, 0.04)], bill, 4)
        p.dot(0.17, -0.045, 0.014, eye)
    else:
        stubs(p, [(-0.05, 0.0), (0.05, 0.0)], [], C('3a3a3a'), (0.02, 0.02))
        p.part([(-0.04, -0.14), (-0.06, -0.28), (0.06, -0.28), (0.04, -0.14)], black, rim=0.006)
        for sd in (-1, 1):
            p.part(ell(sd * 0.17, -0.02, 0.15, 0.09, a=sd * 0.25), crimson,
                   lambda d, p, sd=sd: (p.part(ell(sd * 0.28, -0.05, 0.05, 0.05), black, rim=0.0), [p.dot(sd * x, y, 0.012, spot, d) for (x, y) in ((0.27, -0.05), (0.3, -0.03), (0.25, -0.07))]), rim=0.008)
        p.part(ell(0, 0.0, 0.075, 0.15), grey, rim=0.01)
        p.part(ell(0, 0.17, 0.055, 0.06), grey, rim=0.008)
        p.line([(0, 0.22), (0.01, 0.32), (0.03, 0.4)], bill, 4)
        for sd in (-1, 1): p.dot(sd * 0.035, 0.18, 0.012, eye)
make('Fish_Pit_StairEel', stair_wallcreeper, 0.9)

def wick_firehawk(p, side):
    # a black kite, a firehawk: a dark brown hawk with a pale streaked head, a yellow-based bill and a forked tail, that
    # carries a stick from a fire in its talons, its tip still alight, and drops it where it means a fire to start; stubs
    brown, dark, head, cere, eye, stick, ember, glow = C('6a4a32'), C('3a2a20'), C('b8a088'), C('f0c840'), C('f4d860'), C('b08a60'), C('f08030'), C('f8d070')
    if side:
        p.part([(-0.2, 0.0), (-0.42, -0.02), (-0.36, 0.02), (-0.44, 0.06), (-0.2, 0.05)], dark, rim=0.008)
        p.part(ell(-0.02, 0.02, 0.2, 0.08), brown, rim=0.01)
        p.part(ell(-0.08, -0.01, 0.2, 0.06, a=-0.1), dark, lambda d, p: [p.line([(x, -0.03), (x - 0.04, 0.03)], brown, 2, d) for x in (-0.2, -0.12, -0.04, 0.04)], rim=0.008)
        p.part(ell(0.19, -0.04, 0.07, 0.06), head, lambda d, p: [p.line([(x, -0.07), (x + 0.02, -0.02)], brown, 2, d) for x in (0.15, 0.19)], rim=0.008)
        p.part([(0.25, -0.06), (0.31, -0.04), (0.3, -0.01), (0.26, -0.02)], cere, rim=0.006)
        p.dot(0.21, -0.055, 0.016, eye)
        p.dot(0.21, -0.055, 0.008, dark)
        stubs(p, [(0.06, 0.1)], [(0.1, 0.095)], cere, (0.02, 0.03))
        p.line([(-0.04, 0.13), (0.24, 0.12)], stick, 5)
        p.dot(0.26, 0.12, 0.03, ember)
        p.dot(0.26, 0.12, 0.016, glow)
    else:
        p.part([(-0.05, -0.16), (-0.1, -0.38), (0.0, -0.32), (0.1, -0.38), (0.05, -0.16)], dark, rim=0.008)
        for sd in (-1, 1):
            p.part([(sd * 0.05, 0.06), (sd * 0.3, 0.1), (sd * 0.5, 0.02), (sd * 0.44, -0.04), (sd * 0.2, -0.06), (sd * 0.05, -0.08)], brown,
                   lambda d, p, sd=sd: [p.line([(sd * x, 0.04), (sd * (x + 0.02), -0.04)], dark, 2, d) for x in (0.16, 0.26, 0.36)], rim=0.008)
        p.part(ell(0, -0.02, 0.07, 0.17), brown, rim=0.01)
        p.part(ell(0, 0.17, 0.055, 0.06), head, rim=0.008)
        p.part([(-0.02, 0.22), (0.0, 0.28), (0.02, 0.22)], cere, rim=0.006)
        for sd in (-1, 1): p.dot(sd * 0.035, 0.18, 0.014, eye)
        p.line([(-0.1, -0.02), (0.14, -0.02)], stick, 5)
        p.dot(0.16, -0.02, 0.03, ember)
        p.dot(0.16, -0.02, 0.016, glow)
make('Fish_Pit_Wickfish', wick_firehawk, 0.9)

# ------------------------------------------------------------------ redesign 84 (9 Dec): the open eye
def cataract_slime_mould(p, side):
    # a slime mould: no animal and no plant, one great single cell, a milky-white film that creeps over things as a fan of
    # branching veins, thick at the middle and fine at the spreading edge, pulsing slowly as it goes; no legs, no face
    film, vein, edge, core = C('aaa488'), C('f6eec4'), C('d8d0a8'), C('e8dca0')
    def veins(cx, cy, sx, sy, n, d=None):
        for k in range(n):
            a = -0.9 + 1.8 * k / max(1, n - 1)
            pts = [(cx + sx * 0.4 * t * math.sin(a), cy + sy * 0.4 * t * math.cos(a)) for t in (0.1, 0.22, 0.34, 0.46, 0.58, 0.7, 0.82, 0.94)]
            for (x, y) in pts: p.dot(x, y, 0.016, vein, d)
            for sgn in (-1, 1):
                bx, by = pts[5]
                p.dot(bx + sgn * 0.035, by + sy * 0.03, 0.01, vein, d)
                p.dot(bx + sgn * 0.06, by + sy * 0.055, 0.008, vein, d)
    if side:
        p.part(ell(0.0, 0.04, 0.42, 0.06), film, lambda d, p: [p.dot(x, 0.03, 0.012, vein, d) for x in (-0.32, -0.24, -0.16, -0.08, 0.0, 0.08, 0.16, 0.24, 0.32)], rim=0.006)
        p.part(ell(-0.04, 0.02, 0.12, 0.04), core, rim=0.0)
        for x in (0.42, 0.46, 0.5): p.dot(x, 0.05, 0.014, edge)
    else:
        p.part(ell(0, 0.08, 0.36, 0.34, bump=lambda t: 1 + 0.08 * math.sin(7 * t)), film, lambda d, p: veins(0, -0.12, 1.0, 1.25, 7, d), rim=0.006)
        p.part(ell(0, -0.14, 0.08, 0.06), core, rim=0.0)
        for k in range(9):
            a = -1.0 + 2.0 * k / 8
            p.dot(0.38 * math.sin(a), 0.08 + 0.36 * math.cos(a), 0.016, edge)
make('Fish_Pit_CataractJelly', cataract_slime_mould, 0.9)

# ------------------------------------------------------------------ art overhaul, art-only round 1 (9 Dec): bony fish
def pilotfish(p, side):
    # a small torpedo-shaped fish, pale blue-grey with six broad dark bands round it, and a forked tail tipped white
    skin, band, fin = C('b8c8d0'), C('2a3440'), C('3a4450')
    B = Body(-0.62, 0.7, lambda t: 0.15 * blob(t, 0.55) + 0.03, lambda t: 0.15 * blob(t, 0.5) + 0.03, lambda t: 0.12 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.8)
    dorsal(p, side, B, 0.2, 0.42, 0.1, fin, 'tri')
    dorsal(p, side, B, 0.2, 0.38, 0.08, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.66, 0.12, fin)
    def deco(d, p):
        M = B.M(side)
        for t in (0.12, 0.28, 0.44, 0.6, 0.76, 0.9):
            d.polygon(p.Q([M(t - 0.045, -1), M(t + 0.045, -1), M(t + 0.045, 1), M(t - 0.045, 1)]), fill=band)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    fisheye(p, side, B, 0.9, -0.2, 0.035)
make('Fish_Pit_Pilotfish', pilotfish)

def moonfish(p, side):
    # an opah: a big round flat disc of a fish, silver-blue blushing pink, speckled all over with white spots, every fin
    # bright red, a tall sickle fin on its back and long sickle fins at its sides, and red lips
    skin, red, spot = C('8aa0c0'), C('e8302a'), C('f4f4f8')
    B = Body(-0.5, 0.62, lambda t: 0.42 * blob(t, 0.55, 0.7) + 0.04, lambda t: 0.4 * blob(t, 0.5, 0.7) + 0.04, lambda t: 0.1 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'lunate', red, 0.85)
    if side:
        x, y = B.M(True)(0.72, -1)
        p.part([(x - 0.1, y + 0.04), (x - 0.02, y - 0.34), (x + 0.1, y + 0.02)], red, rim=0.05)
        dorsal(p, side, B, 0.1, 0.6, 0.06, red, 'low')
        dorsal(p, side, B, 0.1, 0.5, 0.05, red, 'low', where='bot')
    side_fin(p, side, B, 0.62, 0.22, red, angle=0.1, kind='wing')
    def deco(d, p):
        M = B.M(side)
        if side: d.polygon(p.Q(spindle(B.x0, B.x1, lambda t: 0.05, lambda t: B.bot(t) - 0.02)), fill=C('c898b0'))
        import random
        r = random.Random(5)
        for i in range(40):
            x, y = M(r.uniform(0.1, 0.92), r.uniform(-0.85, 0.85))
            p.dot(x, y, r.uniform(0.012, 0.022), spot, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side: p.part(ell(0.6, 0.02, 0.04, 0.03), red, rim=0.03)
    fisheye(p, side, B, 0.84, -0.3, 0.06, C('d8b040'))
make('Fish_Pit_Moonfish', moonfish)

def viperfish(p, side):
    # a long slender black fish with a big head and a gaping jaw of fangs too long to shut, curving out past its own
    # face, a long ray trailing from its first fin, and a row of blue lights down its belly
    skin, fin, fang, light = C('1e2026'), C('2e3038'), C('eef0f0'), C('5ac8ff')
    B = Body(-0.78, 0.66, lambda t: 0.1 * blob(t, 0.75) + 0.03, lambda t: 0.12 * blob(t, 0.72) + 0.03, lambda t: 0.08 * blob(t, 0.75) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.55)
    dorsal(p, side, B, 0.05, 0.14, 0.08, fin, 'tri', where='bot')
    if side:
        x, y = B.M(True)(0.72, -1)
        p.line([(x, y), (x - 0.05, y - 0.2), (x - 0.22, y - 0.3), (x - 0.36, y - 0.26)], C('8a8e9a'), 3)
    side_fin(p, side, B, 0.7, 0.1, fin)
    def deco(d, p):
        M = B.M(side)
        if side:
            for i in range(16): x, y = M(0.08 + i * 0.052, 0.72); p.dot(x, y, 0.013, light, d)
        else:
            for i in range(12):
                for s in (-0.7, 0.7): x, y = M(0.1 + i * 0.065, s); p.dot(x, y, 0.011, light, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.48, 0.02), (0.68, -0.02), (0.66, 0.1), (0.48, 0.12)], C('3a1a22'), rim=0.02)
        for (x0, y0, x1, y1) in ((0.6, 0.0, 0.66, -0.14), (0.52, 0.0, 0.56, -0.12), (0.64, 0.1, 0.72, 0.24), (0.56, 0.1, 0.6, 0.22)):
            p.line([(x0, y0), (x1, y1)], fang, 4)
    else:
        for s in (-1, 1): p.line([(s * 0.03, 0.62), (s * 0.06, 0.78)], fang, 4)
    fisheye(p, side, B, 0.84, -0.4, 0.035, C('6a8aa0'))
make('Fish_Pit_Viperfish', viperfish)

def featherfin(p, side):
    # a flying fish: slim, sky-blue above and white below, with pectoral fins as long as its body spread like wings,
    # small pelvic wings behind them, and a forked tail whose lower lobe is the longer
    skin, belly, wing = C('4aa0e8'), C('f4f8fc'), C('a8d8f8', 220)
    B = Body(-0.56, 0.6, lambda t: 0.1 * blob(t, 0.6) + 0.03, lambda t: 0.1 * blob(t, 0.55) + 0.03, lambda t: 0.09 * blob(t, 0.6) + 0.02)
    if side:
        bx = B.x(0)
        p.part([(bx + 0.06, -0.04), (bx - 0.22, -0.22), (bx - 0.12, 0.0), (bx - 0.36, 0.3), (bx + 0.06, 0.05)], skin, rim=0.05)
        p.part([(0.36, -0.02), (-0.1, -0.36), (-0.4, -0.3), (-0.04, -0.06)], wing, lambda d, p: [p.line([(0.34, -0.02), (x, y)], C('4a90d0'), 2, d) for (x, y) in ((-0.1, -0.35), (-0.25, -0.33), (-0.38, -0.29))], rim=0.04)
    else:
        caudal(p, side, B, 'fork', skin, 0.8)
        for s in (-1, 1):
            p.part([(s * 0.06, 0.38), (s * 0.62, 0.2), (s * 0.66, -0.06), (s * 0.08, 0.16)], wing, lambda d, p, s=s: [p.line([(s * 0.07, 0.34), (s * x, y)], C('4a90d0'), 2, d) for (x, y) in ((0.6, 0.18), (0.64, 0.06), (0.6, -0.04))], rim=0.04)
            p.part([(s * 0.05, -0.1), (s * 0.28, -0.2), (s * 0.26, -0.3), (s * 0.05, -0.22)], wing, rim=0.04)
    def deco(d, p):
        if side: d.polygon(p.Q(spindle(B.x0, B.x1, lambda t: 0.0, lambda t: B.bot(t) - 0.01)), fill=belly)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side: p.part([(-0.02, 0.06), (-0.26, 0.18), (-0.2, 0.08)], wing, rim=0.04)
    fisheye(p, side, B, 0.86, -0.1, 0.045)
make('Fish_Pit_Featherfin', featherfin)

def quillfish(p, side):
    # a needle-thin dark fish, long as a ruler, with a long straight beak shaped like a pen's nib, split at the end and
    # black at the tip, and its fins set far back near a small tail
    skin, fin, nib, tip = C('3a3448'), C('4a4258'), C('c8b888'), C('141414')
    B = Body(-0.7, 0.44, lambda t: 0.06 * blob(t, 0.5) + 0.02, lambda t: 0.07 * blob(t, 0.5) + 0.02, lambda t: 0.05 * blob(t, 0.5) + 0.015)
    caudal(p, side, B, 'fork', fin, 0.5)
    dorsal(p, side, B, 0.06, 0.2, 0.08, fin, 'tri')
    dorsal(p, side, B, 0.06, 0.2, 0.08, fin, 'tri', where='bot')
    def deco(d, p):
        M = B.M(side)
        p.line([M(0.05, 0.0), M(0.95, 0.0)], C('8a86a8'), 3, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.42, -0.03), (0.78, -0.005), (0.78, 0.005), (0.42, 0.04)], nib, rim=0.03)
        p.part([(0.7, -0.012), (0.86, 0.0), (0.7, 0.014)], tip, rim=0.0)
        p.line([(0.6, 0.0), (0.86, 0.0)], C('7a6a4a'), 2)
    else:
        p.part([(-0.035, 0.42), (0, 0.8), (0.035, 0.42)], nib, rim=0.03)
        p.part([(-0.014, 0.7), (0, 0.84), (0.014, 0.7)], tip, rim=0.0)
    fisheye(p, side, B, 0.9, -0.3, 0.028)
make('Fish_Pit_Quillfish', quillfish)

def bell_ringer(p, side):
    # a huge bronze-green grouper with a broad flat bony forehead like the face of a hammer, a heavy jaw, small eyes set
    # high, a spiny fin along its back, and verdigris blotches like old bronze
    skin, fin, verd, brow = C('6a7a3a'), C('4a5a2a'), C('6ab8a0'), C('8a8a4a')
    B = Body(-0.6, 0.66, lambda t: 0.3 * blob(t, 0.62, 0.3) + 0.05, lambda t: 0.26 * blob(t, 0.5, 0.5) + 0.05, lambda t: 0.24 * blob(t, 0.7, 0.2) + 0.04)
    caudal(p, side, B, 'trunc', fin, 0.85)
    dorsal(p, side, B, 0.2, 0.68, 0.1, fin, 'spiny', spines=dim(fin, 0.35))
    dorsal(p, side, B, 0.15, 0.32, 0.1, fin, 'sail', where='bot')
    side_fin(p, side, B, 0.6, 0.18, fin)
    def deco(d, p):
        M = B.M(side)
        import random
        r = random.Random(17)
        for i in range(12):
            x, y = M(r.uniform(0.1, 0.85), r.uniform(-0.8, 0.8))
            p.dot(x, y, r.uniform(0.025, 0.05), verd, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.6, -0.26), (0.67, -0.24), (0.68, 0.04), (0.63, 0.06)], brow, rim=0.03)
        p.line([(0.6, 0.12), (0.74, 0.1)], OL, 5)
    else:
        p.part([(-0.26, 0.6), (0.26, 0.6), (0.24, 0.72), (-0.24, 0.72)], brow, rim=0.05)
    fisheye(p, side, B, 0.82, -0.6, 0.03)
make('Fish_Pit_BellRinger', bell_ringer, 0.5)

def hatchetfish(p, side):
    # a little fish shaped like a hatchet's blade: a deep sharp-keeled chest, a thin handle of a tail, mirror-silver,
    # big eyes turned upward, a tiny upturned mouth, and two rows of blue lights along the bottom of its keel
    silver, back, fin, light = C('d8dce4'), C('5a6a80'), C('b8c4d0', 200), C('6ad0ff')
    B = Body(-0.56, 0.4, lambda t: 0.16 * blob(t, 0.75, 0.3) + 0.03, lambda t: 0.48 * blob(t, 0.68, 0.4, 2.2) + 0.03, lambda t: 0.05 * blob(t, 0.7) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.6)
    dorsal(p, side, B, 0.45, 0.6, 0.1, fin, 'tri')
    def deco(d, p):
        M = B.M(side)
        if side:
            d.polygon(p.Q(spindle(B.x0, B.x1, lambda t: -B.top(t) + 0.005, lambda t: -B.top(t) + 0.06)), fill=back)
            for i in range(12): x, y = M(0.35 + i * 0.05, 0.9); p.dot(x, y, 0.014, light, d)
            for t in (0.5, 0.65, 0.8): p.line([M(t, -0.4), M(t - 0.05, 0.6)], C('f8fcff'), 3, d)
        else:
            d.polygon(p.Q([M(0.1, -0.3), M(0.9, -0.3), M(0.9, 0.3), M(0.1, 0.3)]), fill=back)
    p.part(B.side_pts() if side else B.top_pts(), silver, deco)
    if side:
        p.eye(0.26, -0.08, 0.07, (10, 10, 14, 255), True)
        p.line([(0.38, -0.12), (0.42, -0.18)], OL, 3)
    else:
        for s in (-1, 1): p.eye(s * 0.05, 0.26, 0.05)
make('Fish_Pit_Hatchetfish', hatchetfish)

def fangtooth(p, side):
    # a small black fish that is mostly head: a huge blunt skull, a gaping underslung jaw with two great fangs below
    # and a row of long ones above, tiny eyes, a short body tapering away behind, and ragged little fins
    skin, fin, fang, gum = C('22201e'), C('302c2a'), C('f0ece0'), C('4a1e20')
    B = Body(-0.5, 0.6, lambda t: 0.38 * blob(t, 0.72, 0.3, 1.6) + 0.03, lambda t: 0.42 * blob(t, 0.7, 0.3, 1.6) + 0.03, lambda t: 0.3 * blob(t, 0.72, 0.3, 1.6) + 0.03)
    caudal(p, side, B, 'trunc', fin, 0.55)
    dorsal(p, side, B, 0.12, 0.34, 0.07, fin, 'low')
    side_fin(p, side, B, 0.5, 0.12, fin)
    def deco(d, p):
        M = B.M(side)
        for t in (0.5, 0.58):
            p.line([M(t, -0.6), M(t + 0.04, 0.6)], C('3a3430'), 3, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.28, 0.06), (0.58, -0.02), (0.56, 0.24), (0.3, 0.26)], gum, rim=0.02)
        for x in (0.34, 0.4, 0.46, 0.52): p.line([(x, 0.03 - (x - 0.3) * 0.2), (x + 0.01, 0.11)], fang, 4)
        p.line([(0.42, 0.26), (0.44, 0.04)], fang, 7)
        p.line([(0.52, 0.24), (0.54, 0.02)], fang, 7)
        p.dot(0.42, -0.2, 0.02, C('8a9aa0'), ol=OL)
    else:
        p.part(ell(0, 0.5, 0.22, 0.1), gum, rim=0.02)
        for x in (-0.15, -0.08, 0.0, 0.08, 0.15): p.line([(x, 0.48), (x, 0.6)], fang, 5)
        for s in (-1, 1): p.dot(s * 0.16, 0.3, 0.02, C('8a9aa0'), ol=OL)
make('Fish_Pit_Fangtooth', fangtooth)

def dragonfish(p, side):
    # a long scaleless black fish like a dark ribbon, its back and belly fins set far back by the tail, a long barbel
    # from its chin ending in a glowing bulb, a red light under each eye, and a mouth of fine fangs
    skin, fin, red, lure = C('16141a'), C('26222c'), C('ff3a2a'), C('c8f0ff')
    B = Body(-0.82, 0.62, lambda t: 0.07 * blob(t, 0.8, 0.4) + 0.025, lambda t: 0.08 * blob(t, 0.8, 0.4) + 0.025, lambda t: 0.06 * blob(t, 0.8) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.45)
    dorsal(p, side, B, 0.04, 0.16, 0.08, fin, 'tri')
    dorsal(p, side, B, 0.04, 0.16, 0.08, fin, 'tri', where='bot')
    def deco(d, p):
        M = B.M(side)
        for i in range(12): x, y = M(0.15 + i * 0.06, 0.6 if side else 0.0); p.dot(x, y, 0.008, C('4a5a8a'), d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.line([(0.46, 0.04), (0.62, 0.0)], C('6a6a7a'), 2)
        for x in (0.5, 0.55, 0.6): p.line([(x, 0.01), (x, 0.05)], C('f0f0f0'), 3)
        bar = path(lambda u: (0.5 - 0.1 * u + 0.08 * math.sin(u * 3), 0.08 + 0.34 * u), 16)
        p.line(bar, C('8a8a9a'), 3)
        p.part(ell(bar[-1][0], bar[-1][1] + 0.02, 0.03, 0.035), lure, rim=0.03); p.shine(bar[-1][0], bar[-1][1] + 0.02, 0.025, lure)
        p.part(ell(0.5, 0.0, 0.03, 0.015), red, rim=0.0); p.shine(0.5, 0.0, 0.02, red)
    else:
        bar = path(lambda u: (0.08 * math.sin(u * 3), 0.6 + 0.3 * u), 16)
        p.line(bar, C('8a8a9a'), 3)
        p.shine(bar[-1][0], bar[-1][1], 0.03, lure)
        for s in (-1, 1): p.shine(s * 0.05, 0.5, 0.02, red)
    fisheye(p, side, B, 0.9, -0.3, 0.03, C('5a2a2a'))
make('Fish_Pit_Dragonfish', dragonfish)

def lookdown(p, side):
    # a lookdown: a very tall, very thin mirror-silver fish, nearly a diamond, with a forehead so steep it is a cliff,
    # a mouth low at the bottom of it, and long trailing streamers off the front of its back and belly fins
    silver, fin, sheen = C('d4dce4'), C('c0ccd8', 200), C('f4faff')
    B = Body(-0.5, 0.42, lambda t: 0.4 * blob(t, 0.65, 0.12, 1.4) + 0.03, lambda t: 0.4 * blob(t, 0.6, 0.6, 1.4) + 0.03, lambda t: 0.05 * blob(t, 0.6) + 0.015)
    caudal(p, side, B, 'fork', fin, 0.75)
    if side:
        x, y = B.M(True)(0.6, -1)
        p.line(path(lambda u: (x - 0.5 * u, y - 0.12 * math.sin(u * 2.2)), 14), C('d8e0e8'), 3)
        x, y = B.M(True)(0.55, 1)
        p.line(path(lambda u: (x - 0.46 * u, y + 0.1 * math.sin(u * 2.2)), 14), C('d8e0e8'), 3)
        dorsal(p, side, B, 0.1, 0.55, 0.05, fin, 'low')
        dorsal(p, side, B, 0.1, 0.5, 0.05, fin, 'low', where='bot')
    side_fin(p, side, B, 0.55, 0.15, fin, kind='wing')
    def deco(d, p):
        M = B.M(side)
        if side:
            d.polygon(p.Q([M(0.3, -0.7), M(0.6, -0.7), M(0.5, 0.3), M(0.2, 0.3)]), fill=sheen)
            p.line([M(0.05, 0.0), M(0.5, 0.1)], C('a8b8c8'), 3, d)
    p.part(B.side_pts() if side else B.top_pts(), silver, deco)
    if side: p.line([(0.36, 0.3), (0.42, 0.28)], OL, 3)
    fisheye(p, side, B, 0.78, -0.1, 0.05)
make('Fish_Pit_Lookdown', lookdown)

def flashlightfish(p, side):
    # a small round black fish with a big bean-shaped light under each eye, glowing white-green, half covered by a lid
    # of black skin it can draw up over it, and a small forked tail
    skin, fin, light, lid = C('1e1e24'), C('2c2c36'), C('d8ffe8'), C('0e0e12')
    B = Body(-0.5, 0.52, lambda t: 0.24 * blob(t, 0.55, 0.5) + 0.03, lambda t: 0.26 * blob(t, 0.5, 0.5) + 0.03, lambda t: 0.14 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.7)
    dorsal(p, side, B, 0.15, 0.4, 0.1, fin, 'tri')
    dorsal(p, side, B, 0.45, 0.6, 0.06, fin, 'spiny', spines=C('4a4a54'))
    dorsal(p, side, B, 0.15, 0.36, 0.09, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.62, 0.12, fin)
    p.part(B.side_pts() if side else B.top_pts(), skin)
    if side:
        p.part(ell(0.38, 0.03, 0.08, 0.045, 0.2), light, rim=0.03); p.shine(0.38, 0.03, 0.05, C('a0ffc8'))
        p.part([(0.3, 0.02), (0.46, 0.0), (0.44, 0.07), (0.3, 0.06)], lid, rim=0.0)
    else:
        for s in (-1, 1):
            p.part(ell(s * 0.15, 0.36, 0.04, 0.07), light, rim=0.03); p.shine(s * 0.15, 0.36, 0.035, C('a0ffc8'))
    fisheye(p, side, B, 0.82, -0.3, 0.05, C('3a3a3a'))
make('Fish_Pit_Flashlightfish', flashlightfish)

def clown_trigger(p, side):
    # a clown triggerfish: a deep oval black body, big round white spots over the belly, a yellow mesh pattern across the
    # back like netting, a white band over the snout, a bright orange mouth, and a trigger spine on its back
    skin, spot, mesh, mouth, fin = C('16161a'), C('f8f8f4'), C('e8c830'), C('f08a2a'), C('26262c')
    B = Body(-0.52, 0.6, lambda t: 0.34 * blob(t, 0.5, 0.6) + 0.04, lambda t: 0.34 * blob(t, 0.5, 0.6) + 0.04, lambda t: 0.12 * blob(t, 0.5) + 0.02)
    caudal(p, side, B, 'trunc', fin, 0.7)
    if side:
        x, y = B.M(True)(0.62, -1)
        p.part([(x - 0.03, y + 0.02), (x, y - 0.12), (x + 0.03, y + 0.02)], fin, rim=0.04)
        dorsal(p, side, B, 0.12, 0.38, 0.12, fin, 'tri')
        dorsal(p, side, B, 0.12, 0.36, 0.11, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.6, 0.1, mesh)
    def deco(d, p):
        M = B.M(side)
        for i in range(5):
            p.line([M(0.3 + i * 0.1, -0.95), M(0.4 + i * 0.1, -0.35)], mesh, 3, d)
            p.line([M(0.4 + i * 0.1, -0.95), M(0.3 + i * 0.1, -0.35)], mesh, 3, d)
        for (t, v) in ((0.3, 0.4), (0.45, 0.5), (0.6, 0.45), (0.38, 0.85), (0.55, 0.85), (0.22, 0.6), (0.7, 0.75)):
            x, y = M(t, v); p.dot(x, y, 0.045, spot, d)
        p.line([M(0.86, -0.9), M(0.86, 0.6)], spot, 7, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side: p.part(ell(0.6, 0.04, 0.05, 0.035), mouth, rim=0.04)
    else: p.part(ell(0, 0.6, 0.04, 0.035), mouth, rim=0.04)
    fisheye(p, side, B, 0.78, -0.5, 0.035)
make('Fish_Pit_ClownTrigger', clown_trigger)

def sergeant_major(p, side):
    # a sergeant major: a little deep oval damselfish, yellow across the back, silver-white below, with five black bars
    # down its sides like a soldier's stripes, and a forked tail
    silver, yellow, bar, fin = C('e8ecf0'), C('f0d840'), C('1a1a1e'), C('d8dce4')
    B = Body(-0.5, 0.54, lambda t: 0.3 * blob(t, 0.5, 0.6) + 0.04, lambda t: 0.28 * blob(t, 0.5, 0.6) + 0.04, lambda t: 0.11 * blob(t, 0.5) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.7)
    dorsal(p, side, B, 0.15, 0.7, 0.1, yellow, 'spiny', spines=C('b8a020'))
    dorsal(p, side, B, 0.12, 0.38, 0.1, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.6, 0.12, fin)
    def deco(d, p):
        M = B.M(side)
        d.polygon(p.Q([M(i / 20.0, -1) for i in range(21)] + [M(1 - i / 20.0, -0.2) for i in range(21)]), fill=yellow)
        for t in (0.2, 0.36, 0.52, 0.68, 0.84):
            d.polygon(p.Q([M(t - 0.035, -1), M(t + 0.035, -1), M(t + 0.02, 0.85), M(t - 0.05, 0.85)]), fill=bar)
    p.part(B.side_pts() if side else B.top_pts(), silver, deco)
    fisheye(p, side, B, 0.86, -0.2, 0.045)
make('Fish_Pit_SergeantMajor', sergeant_major)

def pumice_puffer(p, side):
    # a pumice puffer: a round fat puffer the light grey of pumice, rough all over and pitted with little dark holes,
    # with a small beak mouth, two stubby side fins, small fins set far back and a short round tail
    skin, pit, fin = C('a8a49c'), C('5a5650'), C('8a867e')
    B = Body(-0.42, 0.5, lambda t: 0.36 * blob(t, 0.55, 0.5) + 0.04, lambda t: 0.36 * blob(t, 0.5, 0.5) + 0.04, lambda t: 0.34 * blob(t, 0.55, 0.5) + 0.04)
    caudal(p, side, B, 'round', fin, 0.5)
    dorsal(p, side, B, 0.08, 0.2, 0.1, fin, 'tri')
    dorsal(p, side, B, 0.08, 0.2, 0.08, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.66, 0.1, fin)
    def deco(d, p):
        M = B.M(side)
        import random
        r = random.Random(23)
        for i in range(34):
            x, y = M(r.uniform(0.1, 0.92), r.uniform(-0.85, 0.85))
            p.dot(x, y, r.uniform(0.012, 0.026), pit, d)
        for i in range(30):
            x, y = M(r.uniform(0.1, 0.92), r.uniform(-0.85, 0.85))
            p.dot(x, y, 0.008, C('d0ccc2'), d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side: p.part(ell(0.5, 0.04, 0.035, 0.03), C('e8e0d0'), rim=0.04)
    else: p.part(ell(0, 0.5, 0.04, 0.03), C('e8e0d0'), rim=0.04)
    fisheye(p, side, B, 0.8, -0.4, 0.04, C('c87a2a'))
make('Fish_Pit_PumiceFish', pumice_puffer)

# ------------------------------------------------------------------ art overhaul, art-only round 2 (9 Dec): bony fish
def _rnd_dots(p, d, M, n, seed, r0, r1, col, t0=0.1, t1=0.9, v=0.85):
    import random
    r = random.Random(seed)
    for i in range(n):
        x, y = M(r.uniform(t0, t1), r.uniform(-v, v))
        p.dot(x, y, r.uniform(r0, r1), col, d)

def garibaldi(p, side):
    # a garibaldi: a deep, solid damselfish of pure bright orange all over, fins and all, nothing else on it, with a
    # round-lobed tail and a sharp little face
    skin, fin = C('f87a18'), C('f06a10')
    B = Body(-0.5, 0.56, lambda t: 0.3 * blob(t, 0.5, 0.6) + 0.04, lambda t: 0.28 * blob(t, 0.5, 0.6) + 0.04, lambda t: 0.12 * blob(t, 0.5) + 0.02)
    caudal(p, side, B, 'lyre', fin, 0.75)
    dorsal(p, side, B, 0.12, 0.72, 0.12, fin, 'spiny', spines=C('d85a0a'))
    dorsal(p, side, B, 0.12, 0.4, 0.12, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.62, 0.14, fin)
    def deco(d, p):
        if side: d.polygon(p.Q(spindle(B.x0, B.x1, lambda t: -B.top(t) + 0.02, lambda t: -0.08)), fill=lit(skin, 0.12))
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    fisheye(p, side, B, 0.86, -0.25, 0.045)
make('Fish_Pit_Garibaldi', garibaldi)

def spike_salmon(p, side):
    # a spike-toothed salmon: a long heavy salmon, silver-green on the back with a red-flushed flank, a hooked jaw and
    # two long spike teeth sticking straight out of the front of the upper jaw like tusks
    skin, back, flush, fin, tusk = C('c8d0c8'), C('5a7a6a'), C('c85a4a'), C('4a6a5a'), C('f4ecd8')
    B = Body(-0.68, 0.7, lambda t: 0.17 * blob(t, 0.55, 0.7) + 0.04, lambda t: 0.17 * blob(t, 0.5, 0.7) + 0.04, lambda t: 0.12 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'trunc', fin, 0.8)
    dorsal(p, side, B, 0.42, 0.58, 0.12, fin, 'tri')
    dorsal(p, side, B, 0.15, 0.2, 0.05, fin, 'low')
    dorsal(p, side, B, 0.18, 0.32, 0.08, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.7, 0.12, fin)
    def deco(d, p):
        M = B.M(side)
        if side:
            d.polygon(p.Q([M(i / 20.0, -1) for i in range(21)] + [M(1 - i / 20.0, -0.3) for i in range(21)]), fill=back)
            d.polygon(p.Q([M(0.15 + i * 0.035, -0.2) for i in range(21)] + [M(0.85 - i * 0.035, 0.45) for i in range(21)]), fill=flush)
        _rnd_dots(p, d, M, 16, 31, 0.008, 0.014, C('2a3a30'), v=0.9 if not side else 0.6)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.line([(0.6, 0.06), (0.72, 0.04), (0.74, 0.08)], OL, 4)
        p.part([(0.64, 0.0), (0.8, 0.02), (0.64, 0.04)], tusk, rim=0.03)
    else:
        for s in (-1, 1): p.part([(s * 0.02, 0.66), (s * 0.03, 0.84), (s * 0.05, 0.66)], tusk, rim=0.03)
    fisheye(p, side, B, 0.88, -0.3, 0.035)
make('Fish_Pit_SpikeSalmon', spike_salmon)

def crocodile_icefish(p, side):
    # a crocodile icefish: a long pale see-through fish, whitish-clear, with a long flat crocodile snout, big dark eyes
    # high on its head, wide fan-like pectoral fins, and white blood that shows the bones through it
    skin, fin, bone = C('d8e4ec', 200), C('c8d8e8', 170), C('a8b8c8')
    B = Body(-0.66, 0.74, lambda t: 0.1 * blob(t, 0.45, 0.4) + 0.03, lambda t: 0.11 * blob(t, 0.45, 0.4) + 0.03, lambda t: 0.1 * blob(t, 0.45, 0.4) + 0.02)
    caudal(p, side, B, 'trunc', fin, 0.6)
    dorsal(p, side, B, 0.08, 0.4, 0.08, fin, 'low')
    dorsal(p, side, B, 0.08, 0.4, 0.07, fin, 'low', where='bot')
    dorsal(p, side, B, 0.5, 0.62, 0.12, fin, 'tri')
    side_fin(p, side, B, 0.58, 0.2, fin, kind='wing')
    def deco(d, p):
        M = B.M(side)
        p.line([M(0.05, 0.0), M(0.85, 0.0)], bone, 3, d)
        for i in range(14):
            t = 0.1 + i * 0.05
            p.line([M(t, -0.7), M(t + 0.02, 0.0), M(t, 0.7)], bone, 1, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.6, -0.06), (0.88, -0.02), (0.88, 0.02), (0.6, 0.06)], skin, rim=0.03)
        p.line([(0.62, 0.02), (0.88, 0.0)], OL, 2)
    else:
        p.part([(-0.07, 0.7), (-0.04, 0.9), (0.04, 0.9), (0.07, 0.7)], skin, rim=0.03)
    fisheye(p, side, B, 0.84, -0.75, 0.04)
make('Fish_Pit_Icefish', crocodile_icefish)

def rattail(p, side):
    # a rattail (a grenadier): a grey fish with a big head, big eyes, a little chin barbel and a body that tapers away
    # behind to a long thread of a tail with no tail fin, a tall first fin on its back and a long low fringe below
    skin, fin = C('8a8a90'), C('6a6a74')
    B = Body(-0.86, 0.5, lambda t: 0.2 * blob(t, 0.8, 0.3, 1.8) + 0.008, lambda t: 0.2 * blob(t, 0.8, 0.3, 1.8) + 0.008, lambda t: 0.14 * blob(t, 0.8, 0.3, 1.8) + 0.006)
    if side:
        x, y = B.M(True)(0.72, -1)
        p.part([(x - 0.06, y + 0.02), (x - 0.02, y - 0.2), (x + 0.05, y + 0.02)], fin, rim=0.04)
        dorsal(p, side, B, 0.02, 0.6, 0.05, fin, 'low', where='bot')
        dorsal(p, side, B, 0.02, 0.55, 0.04, fin, 'low')
    side_fin(p, side, B, 0.78, 0.12, fin)
    def deco(d, p):
        M = B.M(side)
        for t in (0.55, 0.65, 0.75): p.line([M(t, -0.7), M(t + 0.04, 0.7)], dim(skin, 0.2), 2, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.line([(0.44, 0.12), (0.42, 0.2)], C('b8b8c0'), 3)
        p.line([(0.4, 0.08), (0.48, 0.06)], OL, 3)
    fisheye(p, side, B, 0.88, -0.3, 0.06, C('5a6a7a'))
make('Fish_Pit_Rattail', rattail)

def lanternfish(p, side):
    # a lanternfish: a small blunt-headed silver fish with big eyes, its sides and belly set with rows of round blue-
    # green lights in a pattern of its own, a little fatty fin on its back near the tail, and a forked tail
    skin, back, fin, light = C('c0c8d4'), C('4a5a72'), C('a8b4c4', 200), C('7af0e0')
    B = Body(-0.6, 0.56, lambda t: 0.15 * blob(t, 0.62, 0.3) + 0.03, lambda t: 0.15 * blob(t, 0.62, 0.3) + 0.03, lambda t: 0.1 * blob(t, 0.62) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.65)
    dorsal(p, side, B, 0.42, 0.58, 0.1, fin, 'tri')
    dorsal(p, side, B, 0.12, 0.18, 0.05, back, 'low')
    side_fin(p, side, B, 0.68, 0.1, fin)
    def deco(d, p):
        M = B.M(side)
        if side:
            d.polygon(p.Q([M(i / 20.0, -1) for i in range(21)] + [M(1 - i / 20.0, -0.4) for i in range(21)]), fill=back)
            for row, v in enumerate((0.2, 0.55, 0.85)):
                for i in range(9 - row * 2): x, y = M(0.15 + i * (0.08 + row * 0.02) + row * 0.03, v); p.dot(x, y, 0.016, light, d)
        else:
            d.polygon(p.Q([M(0.05, -0.4), M(0.95, -0.4), M(0.95, 0.4), M(0.05, 0.4)]), fill=back)
            for i in range(8):
                for s in (-0.8, 0.8): x, y = M(0.15 + i * 0.09, s); p.dot(x, y, 0.014, light, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    fisheye(p, side, B, 0.86, -0.2, 0.06)
make('Fish_Pit_Lanternfish', lanternfish)

def loosejaw(p, side):
    # a stoplight loosejaw: a long black fish whose lower jaw is a bare frame of bone with no floor, hanging open far
    # wider than its head, a red light under its eye and a small green one behind it, its fins set far back
    skin, fin, bone, red, grn = C('141418'), C('24242c'), C('d8d0c8'), C('ff3a30'), C('7af0a0')
    B = Body(-0.76, 0.48, lambda t: 0.1 * blob(t, 0.78, 0.4) + 0.025, lambda t: 0.1 * blob(t, 0.78, 0.4) + 0.025, lambda t: 0.07 * blob(t, 0.78) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.45)
    dorsal(p, side, B, 0.04, 0.16, 0.09, fin, 'tri')
    dorsal(p, side, B, 0.04, 0.16, 0.09, fin, 'tri', where='bot')
    p.part(B.side_pts() if side else B.top_pts(), skin)
    if side:
        p.line([(0.3, 0.06), (0.62, 0.34), (0.74, 0.3)], bone, 4)
        p.line([(0.3, 0.06), (0.36, 0.02)], bone, 4)
        for x in (0.5, 0.58, 0.66): p.line([(x, 0.25 + (x - 0.5) * 0.4), (x + 0.01, 0.18 + (x - 0.5) * 0.4)], C('f4f4f0'), 3)
        for x in (0.38, 0.44): p.line([(x, 0.02), (x + 0.01, 0.07)], C('f4f4f0'), 3)
        p.part(ell(0.42, -0.02, 0.035, 0.018), red, rim=0.0); p.shine(0.42, -0.02, 0.025, red)
        p.shine(0.34, -0.03, 0.014, grn)
    else:
        for s in (-1, 1):
            p.line([(s * 0.05, 0.3), (s * 0.12, 0.62), (s * 0.03, 0.72)], bone, 4)
            p.shine(s * 0.06, 0.38, 0.02, red)
    fisheye(p, side, B, 0.9, -0.3, 0.03, C('4a2a2a'))
make('Fish_Pit_Loosejaw', loosejaw)

def glass_rockfish(p, side):
    # a glass rockfish: a heavy spiny red-orange rockfish, mottled darker, with a bony ridged head crowned with short
    # spines, big eyes, a tall spiny fin along its back with the membrane notched between, and a square tail
    skin, fin, mottle = C('e06a3a'), C('c8502a'), C('a83a22')
    B = Body(-0.58, 0.66, lambda t: 0.24 * blob(t, 0.55, 0.5) + 0.04, lambda t: 0.22 * blob(t, 0.5, 0.5) + 0.04, lambda t: 0.16 * blob(t, 0.55) + 0.03)
    caudal(p, side, B, 'trunc', fin, 0.8)
    dorsal(p, side, B, 0.4, 0.78, 0.16, fin, 'spiny', spines=C('f4d8c0'))
    dorsal(p, side, B, 0.15, 0.38, 0.12, fin, 'sail')
    dorsal(p, side, B, 0.15, 0.3, 0.12, fin, 'tri', where='bot', spines=C('f4d8c0'))
    side_fin(p, side, B, 0.62, 0.18, fin, kind='wing')
    def deco(d, p):
        _rnd_dots(p, d, B.M(side), 16, 41, 0.025, 0.045, mottle)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        for (x, y) in ((0.62, -0.18), (0.68, -0.15), (0.56, -0.2)): p.line([(x, y), (x + 0.02, y - 0.06)], C('f4d8c0'), 3)
        p.line([(0.6, 0.06), (0.72, 0.04)], OL, 4)
    fisheye(p, side, B, 0.84, -0.35, 0.055, C('3a1a10'))
make('Fish_Pit_Rockfish', glass_rockfish)

def mandarinfish(p, side):
    # a mandarinfish: a little round-headed blunt fish painted all over in wavy swirls of electric blue and orange,
    # with big frilled blue-edged fins and big pale eyes on top of its head
    blue, orange, fin, edge = C('2a6ae8'), C('f08a2a'), C('2a5ad0'), C('4ae0f0')
    B = Body(-0.5, 0.5, lambda t: 0.2 * blob(t, 0.55, 0.4) + 0.04, lambda t: 0.18 * blob(t, 0.5, 0.4) + 0.04, lambda t: 0.16 * blob(t, 0.55) + 0.03)
    caudal(p, side, B, 'round', fin, 0.65)
    dorsal(p, side, B, 0.1, 0.5, 0.14, fin, 'sail')
    dorsal(p, side, B, 0.55, 0.65, 0.14, orange, 'tri')
    dorsal(p, side, B, 0.1, 0.45, 0.1, fin, 'low', where='bot')
    side_fin(p, side, B, 0.62, 0.15, C('f0a040'), kind='wing')
    def deco(d, p):
        M = B.M(side)
        for k in range(7):
            pts = [M(0.08 + i * 0.045, -0.9 + k * 0.28 + 0.12 * math.sin(i * 1.3 + k)) for i in range(20)]
            p.line(pts, orange, 6, d)
    p.part(B.side_pts() if side else B.top_pts(), blue, deco)
    if side:
        x, y = B.M(True)(0.3, -1)
        p.line([(x - 0.2, y - 0.12), (x + 0.2, y - 0.13)], edge, 3)
    fisheye(p, side, B, 0.82, -0.75, 0.05, C('1a2a3a'))
make('Fish_Pit_Mandarinfish', mandarinfish)

def leedsichthys(p, side):
    # leedsichthys: the biggest fish there has ever been, a vast pale grey-blue body like a whale's, a huge gaping
    # mouth with the comb of its gill-rakers showing inside, tiny eyes, long scythe-shaped side fins and a tall tail
    skin, belly, fin, rake = C('8a9aa8'), C('d4dce0'), C('6a7a88'), C('c8b8a0')
    B = Body(-0.68, 0.78, lambda t: 0.2 * blob(t, 0.62, 0.4) + 0.04, lambda t: 0.22 * blob(t, 0.62, 0.3) + 0.04, lambda t: 0.18 * blob(t, 0.62, 0.4) + 0.03)
    caudal(p, side, B, 'lunate', fin, 0.9)
    dorsal(p, side, B, 0.45, 0.6, 0.14, fin, 'tri')
    dorsal(p, side, B, 0.25, 0.35, 0.08, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.66, 0.24, fin, kind='wing')
    def deco(d, p):
        M = B.M(side)
        if side: d.polygon(p.Q(spindle(B.x0, B.x1, lambda t: 0.02, lambda t: B.bot(t) - 0.02)), fill=belly)
        for t in (0.68, 0.72, 0.76): p.line([M(t, -0.6), M(t, 0.7)], dim(skin, 0.2), 3, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.56, -0.02), (0.8, -0.1), (0.8, 0.2), (0.56, 0.16)], C('3a2a2e'), rim=0.03)
        for i in range(7): p.line([(0.6 + i * 0.03, -0.0), (0.6 + i * 0.03, 0.14)], rake, 2)
    else:
        p.part(ell(0, 0.74, 0.16, 0.06), C('3a2a2e'), rim=0.03)
    fisheye(p, side, B, 0.92, -0.55, 0.025)
make('Fish_Pit_Leedsichthys', leedsichthys, 0.4)

def remora(p, side):
    # a remora: a slim grey fish, darker along a stripe down its side, with a flat oval sucking disc on top of its head
    # ridged across like the sole of a shoe, an underslung jaw jutting forward, and long low fins above and below
    skin, stripe, fin, disc, ridge = C('9aa0a8'), C('4a4e58'), C('6a707a'), C('c8c0b0'), C('7a7060')
    B = Body(-0.64, 0.68, lambda t: 0.1 * blob(t, 0.6) + 0.03, lambda t: 0.12 * blob(t, 0.55) + 0.03, lambda t: 0.11 * blob(t, 0.6) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.6)
    dorsal(p, side, B, 0.1, 0.45, 0.07, fin, 'low')
    dorsal(p, side, B, 0.1, 0.45, 0.07, fin, 'low', where='bot')
    side_fin(p, side, B, 0.66, 0.1, fin)
    def deco(d, p):
        M = B.M(side)
        if side: d.polygon(p.Q([M(i / 20.0, -0.15) for i in range(21)] + [M(1 - i / 20.0, 0.2) for i in range(21)]), fill=stripe)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part(ell(0.5, -0.14, 0.18, 0.035), disc, lambda d, p: [p.line([(x, -0.17), (x, -0.11)], ridge, 2, d) for x in (0.38, 0.42, 0.46, 0.5, 0.54, 0.58, 0.62)], rim=0.03)
        p.line([(0.6, 0.06), (0.72, 0.03)], OL, 3)
    else:
        p.part(ell(0, 0.5, 0.075, 0.18), disc, lambda d, p: [p.line([(-0.06, y), (0.06, y)], ridge, 2, d) for y in (0.38, 0.42, 0.46, 0.5, 0.54, 0.58, 0.62)], rim=0.03)
    fisheye(p, side, B, 0.88, -0.1, 0.035)
make('Fish_Pit_Remora', remora)

def black_swallower(p, side):
    # a black swallower: a small long black fish with a big mouth of hooked teeth and, slung under its belly, a vast
    # stretched pale stomach as round as a ball with the fish it has swallowed curled up inside
    skin, fin, gut, prey = C('1a1a1e'), C('2a2a30'), C('d8d0c8', 220), C('a8a0a0')
    B = Body(-0.66, 0.6, lambda t: 0.08 * blob(t, 0.75) + 0.03, lambda t: 0.08 * blob(t, 0.75) + 0.03, lambda t: 0.07 * blob(t, 0.75) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.45)
    dorsal(p, side, B, 0.08, 0.4, 0.06, fin, 'low')
    dorsal(p, side, B, 0.08, 0.35, 0.06, fin, 'low', where='bot')
    if side:
        p.part(ell(0.06, 0.2, 0.26, 0.2), gut, lambda d, p: (p.part(ell(0.06, 0.2, 0.18, 0.08, 0.3), prey, rim=0.0), p.dot(0.2, 0.25, 0.015, C('2a2a2a'), d)), rim=0.03)
    else:
        p.part(ell(0, 0.06, 0.24, 0.26), gut, lambda d, p: p.part(ell(0, 0.06, 0.08, 0.18), prey, rim=0.0), rim=0.03)
    p.part(B.side_pts() if side else B.top_pts(), skin)
    if side:
        p.line([(0.44, 0.04), (0.62, 0.0)], C('3a2a2e'), 4)
        for x in (0.48, 0.53, 0.58): p.line([(x, 0.02), (x + 0.01, 0.05)], C('f0f0f0'), 3)
    fisheye(p, side, B, 0.88, -0.3, 0.03, C('3a3a40'))
make('Fish_Pit_BlackSwallower', black_swallower)

def earthshine_fish(p, side):
    # an earthshine fish: a round, almost disc-shaped fish that glows a soft blue and white all over, in swirls like the
    # clouds and seas of the earth seen from the moon, with clear fins and a ring of pale light round its edge
    blue, white, green, fin = C('4a8ae0'), C('f0f6ff'), C('5ab070'), C('b8d8f8', 150)
    B = Body(-0.44, 0.5, lambda t: 0.36 * blob(t, 0.5, 0.8) + 0.04, lambda t: 0.36 * blob(t, 0.5, 0.8) + 0.04, lambda t: 0.1 * blob(t, 0.5) + 0.02)
    caudal(p, side, B, 'round', fin, 0.6)
    dorsal(p, side, B, 0.12, 0.6, 0.06, fin, 'low')
    dorsal(p, side, B, 0.12, 0.55, 0.06, fin, 'low', where='bot')
    side_fin(p, side, B, 0.6, 0.12, fin)
    def deco(d, p):
        M = B.M(side)
        for (t, v, r, c) in ((0.4, -0.3, 0.09, green), (0.6, 0.4, 0.07, green), (0.3, 0.5, 0.05, green)):
            x, y = M(t, v); p.dot(x, y, r, c, d)
        for k in range(4):
            pts = [M(0.1 + i * 0.045, -0.7 + k * 0.45 + 0.15 * math.sin(i * 0.8 + k * 2)) for i in range(18)]
            p.line(pts, white, 5, d)
    p.part(B.side_pts() if side else B.top_pts(), blue, deco)
    fisheye(p, side, B, 0.84, -0.25, 0.045, C('2a3a6a'))
make('Fish_Pit_Earthshine', earthshine_fish)

def owlfish(p, side):
    # an owlfish: a soft brown fish with a flat face like an owl's, ringed with a disc of paler scales, two huge round
    # eyes set forward in it, a little hooked mouth, and soft fringed fins edged with fine fringe
    skin, fin, disc, fringe = C('7a5a3a'), C('6a4a2e'), C('b89870'), C('c8b090')
    B = Body(-0.56, 0.54, lambda t: 0.22 * blob(t, 0.7, 0.2) + 0.04, lambda t: 0.22 * blob(t, 0.7, 0.2) + 0.04, lambda t: 0.2 * blob(t, 0.75, 0.2) + 0.03)
    caudal(p, side, B, 'fan', fin, 0.7)
    dorsal(p, side, B, 0.1, 0.62, 0.1, fin, 'low', spines=fringe)
    dorsal(p, side, B, 0.1, 0.55, 0.09, fin, 'low', where='bot', spines=fringe)
    side_fin(p, side, B, 0.6, 0.16, fin, kind='wing')
    def deco(d, p):
        _rnd_dots(p, d, B.M(side), 20, 53, 0.012, 0.022, C('5a3e26'))
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part(ell(0.44, -0.04, 0.1, 0.16), disc, rim=0.03)
        p.eye(0.46, -0.06, 0.075, (20, 14, 8, 255), True)
        p.line([(0.53, 0.08), (0.56, 0.12)], OL, 3)
    else:
        p.part(ell(0, 0.42, 0.2, 0.12), disc, rim=0.03)
        for s in (-1, 1): p.eye(s * 0.09, 0.44, 0.07, (20, 14, 8, 255), True)
make('Fish_Pit_Owlfish', owlfish)

def phoenix_fish(p, side):
    # a phoenix fish: a long fish of red shading to gold, with tall flowing fins along back and belly and a long
    # streaming tail whose edges burn orange and yellow like flames
    red, gold, flame, tip = C('d8301e'), C('f0b028'), C('f87a1a'), C('f8e050')
    B = Body(-0.62, 0.66, lambda t: 0.13 * blob(t, 0.6) + 0.03, lambda t: 0.13 * blob(t, 0.55) + 0.03, lambda t: 0.1 * blob(t, 0.6) + 0.02)
    def fl(d, p, pts):
        for i in range(0, len(pts) - 1, 2): p.dot(pts[i][0], pts[i][1], 0.022, tip, d)
    if side:
        bx = B.x(0)
        tail = [(bx + 0.06, -0.05)] + [(bx - 0.3 - 0.06 * math.sin(k * 1.7), -0.36 + k * 0.08) for k in range(10)] + [(bx + 0.06, 0.05)]
        p.part(tail, flame, lambda d, p: fl(d, p, tail[1:-1]), rim=0.04)
    else:
        caudal(p, side, B, 'fork', flame, 0.9)
    for (t0, t1, h, w) in ((0.15, 0.75, 0.2, 'top'), (0.15, 0.5, 0.16, 'bot')):
        dorsal(p, side, B, t0, t1, h, flame, 'spiny', where=w, spines=tip)
    side_fin(p, side, B, 0.68, 0.14, flame, kind='wing')
    def deco(d, p):
        M = B.M(side)
        if side: d.polygon(p.Q([M(i / 20.0, 0.1) for i in range(21)] + [M(1 - i / 20.0, 1) for i in range(21)]), fill=gold)
        else: d.polygon(p.Q([M(0.1, -0.3), M(0.9, -0.3), M(0.9, 0.3), M(0.1, 0.3)]), fill=gold)
    p.part(B.side_pts() if side else B.top_pts(), red, deco)
    fisheye(p, side, B, 0.88, -0.25, 0.04, C('f8c040'))
make('Fish_Pit_PhoenixFish', phoenix_fish)

# ------------------------------------------------------------------ art overhaul, art-only round 3 (9 Dec): bony fish
def titanichthys(p, side):
    # titanichthys: a huge placoderm, its head and shoulders cased in plates of bone with seams between, a long jaw hanging
    # open with no teeth at all, a small eye in the armour, and a long soft body behind with a shark-like tail
    skin, plate, seam, fin = C('5a6a6a'), C('a8a490'), C('6a6450'), C('4a5858')
    B = Body(-0.7, 0.7, lambda t: 0.18 * blob(t, 0.68, 0.4) + 0.04, lambda t: 0.18 * blob(t, 0.62, 0.4) + 0.04, lambda t: 0.16 * blob(t, 0.68) + 0.03)
    if side:
        bx = B.x(0)
        p.part([(bx + 0.06, -0.04), (bx - 0.24, -0.32), (bx - 0.14, -0.02), (bx - 0.2, 0.18), (bx + 0.06, 0.05)], fin, rim=0.05)
    else: caudal(p, side, B, 'fork', fin, 0.8)
    dorsal(p, side, B, 0.4, 0.55, 0.14, fin, 'tri')
    side_fin(p, side, B, 0.55, 0.16, fin)
    p.part(B.side_pts() if side else B.top_pts(), skin)
    M = B.M(side)
    if side:
        p.part([M(0.62, -1), M(0.98, -0.95), M(1.0, -0.1), M(0.62, 0.4), M(0.58, -0.3)], plate,
               lambda d, p: (p.line([M(0.78, -1), M(0.8, -0.1)], seam, 3, d), p.line([M(0.62, -0.4), M(0.98, -0.5)], seam, 3, d)), rim=0.03)
        p.part([(0.4, 0.06), (0.74, 0.04), (0.6, 0.3), (0.38, 0.18)], plate, rim=0.03)
        p.part([(0.44, 0.08), (0.72, 0.05), (0.6, 0.24), (0.42, 0.16)], C('3a2a2a'), rim=0.0)
        p.dot(0.6, -0.1, 0.025, C('f0e0a0'), ol=OL)
    else:
        p.part([M(0.62, -1), M(1.0, -0.8), M(1.0, 0.8), M(0.62, 1)], plate, lambda d, p: (p.line([M(0.62, 0), M(1.0, 0)], seam, 3, d), p.line([M(0.8, -0.9), M(0.8, 0.9)], seam, 3, d)), rim=0.03)
        for s in (-1, 1): p.dot(s * 0.1, 0.56, 0.022, C('f0e0a0'), ol=OL)
make('Fish_Pit_Titanichthys', titanichthys, 0.4)

def asphalt_sturgeon(p, side):
    # an asphalt sturgeon: a long heavy black sturgeon with rows of bony diamond plates (scutes) down its back and sides,
    # a long pointed shovel snout with four barbels under it, and a shark-like tail with the top lobe the longer; pitch-glossed
    skin, scute, fin, barb = C('1e1c1a'), C('5a5048'), C('2a2622'), C('8a7a6a')
    B = Body(-0.72, 0.62, lambda t: 0.13 * blob(t, 0.55, 0.6) + 0.03, lambda t: 0.13 * blob(t, 0.5, 0.6) + 0.03, lambda t: 0.12 * blob(t, 0.55) + 0.02)
    if side:
        bx = B.x(0)
        p.part([(bx + 0.06, -0.04), (bx - 0.24, -0.26), (bx - 0.12, 0.0), (bx - 0.14, 0.12), (bx + 0.06, 0.05)], fin, rim=0.05)
    else: caudal(p, side, B, 'fork', fin, 0.75)
    dorsal(p, side, B, 0.16, 0.26, 0.09, fin, 'tri')
    dorsal(p, side, B, 0.16, 0.26, 0.08, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.7, 0.14, fin)
    def deco(d, p):
        M = B.M(side)
        rows = (-0.95, -0.3, 0.4) if side else (-0.6, 0.0, 0.6)
        for v in rows:
            for i in range(10):
                x, y = M(0.12 + i * 0.08, v)
                d.polygon(p.Q([(x - 0.025, y), (x, y - 0.018), (x + 0.025, y), (x, y + 0.018)]), fill=scute)
        if side: p.line([M(0.1, -0.5), M(0.9, -0.6)], C('5a5a6a'), 2, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.56, -0.08), (0.84, 0.02), (0.56, 0.08)], skin, rim=0.04)
        for x in (0.66, 0.7, 0.74, 0.78): p.line([(x, 0.03), (x - 0.01, 0.09)], barb, 2)
    else:
        p.part([(-0.07, 0.6), (0, 0.86), (0.07, 0.6)], skin, rim=0.04)
    fisheye(p, side, B, 0.86, -0.4, 0.025, C('6a5a3a'))
make('Fish_Pit_AsphaltSturgeon', asphalt_sturgeon, 0.42)

def choirmaster_angler(p, side):
    # a choirmaster angler: a big pale bone-white anglerfish, broad and round, with a wide toothy smile, and its lure a
    # little white bone held up on a long stiff rod like a conductor's baton
    skin, fin, bone, gum = C('d8d0c4'), C('b8b0a4'), C('f8f4ea'), C('8a5a5a')
    B = Body(-0.5, 0.6, lambda t: 0.3 * blob(t, 0.62, 0.5) + 0.04, lambda t: 0.3 * blob(t, 0.6, 0.4) + 0.04, lambda t: 0.3 * blob(t, 0.62, 0.4) + 0.04)
    caudal(p, side, B, 'round', fin, 0.6)
    dorsal(p, side, B, 0.12, 0.35, 0.1, fin, 'low')
    side_fin(p, side, B, 0.45, 0.16, fin, kind='wing')
    def deco(d, p):
        _rnd_dots(p, d, B.M(side), 14, 61, 0.012, 0.02, C('a89a8a'))
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.36, 0.04), (0.64, -0.02), (0.6, 0.12), (0.38, 0.16)], gum, rim=0.03)
        for x in (0.42, 0.48, 0.54): p.line([(x, 0.06), (x, 0.12)], bone, 3)
        p.line([(0.4, -0.3), (0.5, -0.56), (0.66, -0.66)], C('8a8070'), 4)
        p.part(tube([(0.62, -0.66), (0.74, -0.72)], [0.016, 0.016]), bone, rim=0.03)
        for (x, y) in ((0.62, -0.66), (0.74, -0.72)): p.dot(x, y, 0.022, bone, ol=OL)
        p.dot(0.42, -0.14, 0.022, C('3a3a3a'), ol=OL)
    else:
        p.part(ell(0, 0.56, 0.22, 0.08), gum, rim=0.03)
        p.line([(0, 0.3), (0.02, 0.66), (0, 0.8)], C('8a8070'), 4)
        p.part(tube([(-0.06, 0.82), (0.06, 0.82)], [0.016, 0.016]), bone, rim=0.03)
        for s in (-1, 1): p.dot(s * 0.15, 0.36, 0.022, C('3a3a3a'), ol=OL)
make('Fish_Pit_ChoirmasterAngler', choirmaster_angler, 0.5)

def tooth_fairy(p, side):
    # a tooth fairy: a little white fish with great pectoral fins like lace wings, veined and holed in a lace pattern, a
    # forked tail, and in its mouth a white tooth bigger than its own head
    skin, lace, vein, tooth = C('f4f2f0'), C('eef2fa'), C('9aaccc'), C('fffcf0')
    B = Body(-0.42, 0.44, lambda t: 0.1 * blob(t, 0.6) + 0.03, lambda t: 0.1 * blob(t, 0.55) + 0.03, lambda t: 0.08 * blob(t, 0.6) + 0.02)
    caudal(p, side, B, 'fork', lace, 0.6)
    def lacefin(s, top):
        pts = [(0.1, 0.0), (-0.2, -0.38), (-0.4, -0.3), (-0.3, -0.12), (-0.05, 0.02)] if top else [(s * 0.06, 0.2), (s * 0.5, 0.34), (s * 0.62, 0.1), (s * 0.46, -0.04), (s * 0.06, 0.04)]
        cx = sum(x for x, y in pts) / len(pts); cy = sum(y for x, y in pts) / len(pts)
        p.part(pts, lace, lambda d, p: ([p.line([pts[0], q], vein, 2, d) for q in pts[1:4]], [p.dot(cx + dx, cy + dy, 0.022, C('b8c8e0'), d) for (dx, dy) in ((-0.05, -0.03), (0.04, 0.02), (0.0, 0.06), (-0.08, 0.04))]), rim=0.03)
    if side: lacefin(1, True)
    else:
        for s in (-1, 1): lacefin(s, False)
    p.part(B.side_pts() if side else B.top_pts(), skin)
    if side: p.part([(0.42, -0.03), (0.56, -0.06), (0.6, 0.02), (0.54, 0.1), (0.48, 0.04), (0.42, 0.06)], tooth, rim=0.03)
    else: p.part([(-0.04, 0.42), (-0.05, 0.56), (0.0, 0.6), (0.05, 0.56), (0.04, 0.42)], tooth, rim=0.03)
    fisheye(p, side, B, 0.82, -0.2, 0.035, C('5a7aa0'))
make('Fish_Pit_ToothFairy', tooth_fairy)

def stone_carp(p, side):
    # a stone carp: a statue of a carp, grey stone, the scales carved as a lattice of arches, chipped at the edges, patched
    # with yellow and green lichen, with a carp's barbels carved stiff and blank stone eyes
    stone, carve, chip, lich1, lich2 = C('9a9890'), C('6a6860'), C('c8c6bc'), C('c8c050'), C('8aa060')
    B = Body(-0.6, 0.62, lambda t: 0.24 * blob(t, 0.55, 0.5) + 0.04, lambda t: 0.2 * blob(t, 0.5, 0.5) + 0.04, lambda t: 0.16 * blob(t, 0.55) + 0.03)
    caudal(p, side, B, 'fork', stone, 0.8)
    dorsal(p, side, B, 0.3, 0.6, 0.12, stone, 'flag')
    dorsal(p, side, B, 0.18, 0.3, 0.08, stone, 'tri', where='bot')
    side_fin(p, side, B, 0.66, 0.14, stone)
    def deco(d, p):
        M = B.M(side)
        for i in range(10):
            for j in range(-3, 4):
                x, y = M(0.12 + i * 0.075 + (j % 2) * 0.035, j / 4.0)
                cx, cy = p.P(x, y); rr = p.px(0.035)
                d.arc([cx - rr, cy - rr, cx + rr, cy + rr], 100, 260, fill=carve, width=3)
        for (t, v, r, c) in ((0.3, -0.6, 0.05, lich1), (0.55, 0.5, 0.04, lich2), (0.75, -0.3, 0.035, lich1), (0.2, 0.4, 0.03, lich2)):
            x, y = M(t, v); p.dot(x, y, r, c, d)
        x, y = M(0.45, -0.95); p.dot(x, y, 0.03, chip, d)
    p.part(B.side_pts() if side else B.top_pts(), stone, deco)
    if side:
        p.line([(0.6, 0.06), (0.7, 0.14)], carve, 4)
        p.dot(0.52, -0.08, 0.03, chip, ol=OL)
    else:
        for s in (-1, 1): p.line([(s * 0.04, 0.6), (s * 0.1, 0.7)], carve, 4); p.dot(s * 0.1, 0.48, 0.025, chip, ol=OL)
make('Fish_Pit_StoneCarp', stone_carp)

def hummingfish(p, side):
    # a hummingfish: a tiny emerald fish with a needle beak, a ruby throat, and its side fins a blur of motion either side,
    # drawn as soft fans of afterimages
    skin, throat, beak, blur = C('2ab868'), C('e8304a'), C('6a6a6a'), C('b8f4d4')
    B = Body(-0.36, 0.36, lambda t: 0.12 * blob(t, 0.6) + 0.03, lambda t: 0.12 * blob(t, 0.55) + 0.03, lambda t: 0.1 * blob(t, 0.6) + 0.02)
    caudal(p, side, B, 'fork', C('1a8a4a'), 0.5)
    if side:
        for k in range(3): p.part(ell(0.0, -0.14, 0.05, 0.18, 0.5 - k * 0.5), dim(blur, 0.1 * k), rim=0.02)
    else:
        for s in (-1, 1):
            for k in range(3): p.part(ell(s * 0.18, 0.06, 0.16, 0.045, s * (0.4 - k * 0.4)), dim(blur, 0.1 * k), rim=0.02)
    def deco(d, p):
        M = B.M(side)
        if side: d.polygon(p.Q([M(0.7, 0.2), M(0.95, 0.2), M(0.95, 1), M(0.7, 1)]), fill=throat)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side: p.line([(0.36, 0.0), (0.62, 0.02)], beak, 4)
    else: p.line([(0, 0.36), (0, 0.62)], beak, 4)
    fisheye(p, side, B, 0.84, -0.3, 0.03)
make('Fish_Pit_Hummingfish', hummingfish)

def egg_thief(p, side):
    # an egg thief: a small slim yellow wrasse with a black collar band behind its head like a robber's scarf, a black
    # mask through the eye, and a pointed snout
    skin, black, fin = C('f0d030'), C('1a1a1a'), C('e0b820')
    B = Body(-0.5, 0.56, lambda t: 0.12 * blob(t, 0.55) + 0.03, lambda t: 0.12 * blob(t, 0.5) + 0.03, lambda t: 0.09 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'round', fin, 0.55)
    dorsal(p, side, B, 0.1, 0.68, 0.07, fin, 'low')
    dorsal(p, side, B, 0.1, 0.45, 0.06, fin, 'low', where='bot')
    side_fin(p, side, B, 0.66, 0.1, fin)
    def deco(d, p):
        M = B.M(side)
        d.polygon(p.Q([M(0.66, -1), M(0.74, -1), M(0.74, 1), M(0.66, 1)]), fill=black)
        if side: d.polygon(p.Q([M(0.8, -0.55), M(1.0, -0.3), M(1.0, -0.05), M(0.8, -0.1)]), fill=black)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    fisheye(p, side, B, 0.88, -0.3, 0.03, C('f0d030'))
make('Fish_Pit_EggThief', egg_thief)

def hatchling(p, side):
    # a hatchling: a tiny pale blue nearly see-through fry, mostly eyes, two big black eyes and a round yellow yolk sac
    # hanging under its belly, a soft fin fold all round its tail instead of fins
    skin, fold, yolk = C('b8d8f0', 200), C('d0e8f8', 140), C('f8d040')
    B = Body(-0.4, 0.36, lambda t: 0.09 * blob(t, 0.75, 0.4) + 0.02, lambda t: 0.09 * blob(t, 0.75, 0.4) + 0.02, lambda t: 0.08 * blob(t, 0.75) + 0.015)
    if side:
        p.part(ell(-0.12, 0.0, 0.32, 0.1), fold, rim=0.0)
        p.part(ell(0.12, 0.12, 0.1, 0.08), yolk, rim=0.03)
    else:
        p.part(ell(0.0, -0.12, 0.1, 0.32), fold, rim=0.0)
        p.part(ell(0.0, 0.08, 0.08, 0.1), yolk, rim=0.03)
    p.part(B.side_pts() if side else B.top_pts(), skin)
    if side: p.eye(0.26, -0.02, 0.06, (10, 10, 14, 255), False)
    else:
        for s in (-1, 1): p.eye(s * 0.07, 0.24, 0.05, (10, 10, 14, 255), False)
make('Fish_Pit_Hatchling', hatchling)

def upside_down_catfish(p, side):
    # an upside-down catfish: a small brown catfish with dark spots, swimming belly-up: its belly (dark, for it is the side
    # turned to the light) is on top, its back fin points down, and its whiskers trail from below its upturned mouth
    skin, belly, spot, fin, whisk = C('a88a60'), C('3a2e22'), C('4a3626'), C('8a6e48'), C('d8c8a8')
    B = Body(-0.5, 0.56, lambda t: 0.16 * blob(t, 0.6, 0.4) + 0.03, lambda t: 0.16 * blob(t, 0.6, 0.4) + 0.03, lambda t: 0.14 * blob(t, 0.62) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.6)
    dorsal(p, side, B, 0.55, 0.68, 0.14, fin, 'tri', where='bot')
    dorsal(p, side, B, 0.15, 0.22, 0.06, fin, 'low', where='bot')
    dorsal(p, side, B, 0.12, 0.4, 0.08, fin, 'low')
    side_fin(p, side, B, 0.68, 0.12, fin)
    def deco(d, p):
        M = B.M(side)
        if side: d.polygon(p.Q([M(i / 20.0, -1) for i in range(21)] + [M(1 - i / 20.0, -0.4) for i in range(21)]), fill=belly)
        _rnd_dots(p, d, M, 16, 71, 0.015, 0.028, spot, v=0.85 if not side else 0.7)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        for (dx, dy) in ((0.18, -0.06), (0.16, -0.14), (0.12, 0.08)): p.line([(0.56, -0.04), (0.56 + dx, -0.04 + dy)], whisk, 2)
    else:
        for s in (-1, 1): p.line([(s * 0.04, 0.56), (s * 0.16, 0.72)], whisk, 2)
    fisheye(p, side, B, 0.86, 0.3, 0.03)
make('Fish_Pit_UpsideDownCatfish', upside_down_catfish)

def moon_gazer(p, side):
    # a moon-gazer: a silver fish hanging head-down, with a broad flat head and two great round eyes on top of it turned
    # up (here, down), a wide upturned mouth, and a little ring of pale light in each eye like a moon reflected
    skin, back, fin = C('c8d0d8'), C('7a8898'), C('a8b4c0')
    B = Body(-0.56, 0.56, lambda t: 0.16 * blob(t, 0.75, 0.3) + 0.03, lambda t: 0.14 * blob(t, 0.7, 0.4) + 0.03, lambda t: 0.16 * blob(t, 0.78, 0.3) + 0.02)
    caudal(p, side, B, 'trunc', fin, 0.6)
    dorsal(p, side, B, 0.15, 0.5, 0.07, fin, 'low')
    dorsal(p, side, B, 0.15, 0.5, 0.07, fin, 'low', where='bot')
    side_fin(p, side, B, 0.66, 0.16, fin, kind='wing')
    def deco(d, p):
        M = B.M(side)
        if side: d.polygon(p.Q([M(i / 20.0, -1) for i in range(21)] + [M(1 - i / 20.0, -0.4) for i in range(21)]), fill=back)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.eye(0.44, -0.16, 0.065, (16, 20, 40, 255), True); p.shine(0.44, -0.16, 0.02, C('f8f4d8'))
        p.line([(0.5, 0.0), (0.56, -0.06)], OL, 4)
    else:
        for s in (-1, 1): p.eye(s * 0.08, 0.44, 0.06, (16, 20, 40, 255), True); p.shine(s * 0.08, 0.44, 0.018, C('f8f4d8'))
make('Fish_Pit_MoonGazer', moon_gazer)

def tearfish(p, side):
    # a tearfish: a fish as clear as a drop of water and shaped like one, round in front and drawn out to a point behind,
    # with a bright highlight, the faint ghost of a spine inside, and a tiny clear tail
    skin, edge, hi = C('cce8fa'), C('9ac8ea'), C('ffffff')
    B = Body(-0.46, 0.4, lambda t: 0.26 * blob(t, 0.75, 0.25, 2.2) + 0.01, lambda t: 0.26 * blob(t, 0.75, 0.25, 2.2) + 0.01, lambda t: 0.24 * blob(t, 0.75, 0.25, 2.2) + 0.01)
    caudal(p, side, B, 'round', edge, 0.35)
    def deco(d, p):
        M = B.M(side)
        p.line([M(0.1, 0.0), M(0.8, 0.0)], C('a8c8e0'), 2, d)
        x, y = M(0.78, -0.55); p.dot(x, y, 0.05, hi, d)
        x, y = M(0.6, -0.7); p.dot(x, y, 0.02, hi, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco, rim=0.05)
    fisheye(p, side, B, 0.9, -0.2, 0.03, C('5a8ab0'))
make('Fish_Pit_Tearfish', tearfish)

def sandmonger(p, side):
    # a sandmonger: a small soft grey fish with a big round puffed cheek pouch full of grit, sleepy half-lidded eyes,
    # and a sprinkle of grey grit trailing behind it
    skin, pouch, fin, grit, lid = C('8a8a92'), C('a8a8b0'), C('6a6a74'), C('c8c4b8'), C('5a5a64')
    B = Body(-0.46, 0.5, lambda t: 0.13 * blob(t, 0.6) + 0.03, lambda t: 0.13 * blob(t, 0.55) + 0.03, lambda t: 0.11 * blob(t, 0.6) + 0.02)
    caudal(p, side, B, 'trunc', fin, 0.55)
    dorsal(p, side, B, 0.2, 0.5, 0.07, fin, 'low')
    side_fin(p, side, B, 0.55, 0.1, fin)
    if side:
        for (x, y) in ((-0.62, 0.1), (-0.7, 0.16), (-0.66, 0.22), (-0.76, 0.12)): p.dot(x, y, 0.012, grit)
    p.part(B.side_pts() if side else B.top_pts(), skin)
    if side:
        p.part(ell(0.3, 0.08, 0.11, 0.09), pouch, lambda d, p: [p.dot(x, y, 0.01, grit, d) for (x, y) in ((0.26, 0.08), (0.32, 0.12), (0.34, 0.05))], rim=0.03)
        p.eye(0.4, -0.06, 0.03, (10, 10, 14, 255), True)
        p.part([(0.37, -0.1), (0.43, -0.1), (0.43, -0.06), (0.37, -0.06)], lid, rim=0.0)
    else:
        for s in (-1, 1): p.part(ell(s * 0.12, 0.3, 0.07, 0.09), pouch, rim=0.03)
        for s in (-1, 1): p.eye(s * 0.06, 0.4, 0.025, (10, 10, 14, 255), True)
make('Fish_Pit_Sandmonger', sandmonger)

def sugarfish(p, side):
    # a sugarfish: a plump pink fish shaped like a sugared almond, smooth and round-ended, speckled all over with white
    # sugar, with small pale fins and a little round tail
    skin, sugar, fin = C('f0a8c0'), C('fff8fc'), C('f8c8d8')
    B = Body(-0.46, 0.46, lambda t: 0.2 * blob(t, 0.5, 0.5, 0.6) + 0.04, lambda t: 0.2 * blob(t, 0.5, 0.5, 0.6) + 0.04, lambda t: 0.16 * blob(t, 0.5, 0.5, 0.6) + 0.03)
    caudal(p, side, B, 'round', fin, 0.5)
    dorsal(p, side, B, 0.3, 0.55, 0.07, fin, 'low')
    side_fin(p, side, B, 0.62, 0.1, fin)
    def deco(d, p):
        M = B.M(side)
        _rnd_dots(p, d, M, 40, 83, 0.008, 0.016, sugar)
        if side: d.polygon(p.Q(spindle(B.x0 + 0.05, B.x1 - 0.05, lambda t: -B.top(t) + 0.04, lambda t: -B.top(t) + 0.08)), fill=lit(skin, 0.25))
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    fisheye(p, side, B, 0.86, -0.25, 0.035)
make('Fish_Pit_Sugarfish', sugarfish)

def scullion(p, side):
    # a scullion: a thin quick grey fish like a little rat, with long whiskers fanning from its snout, a pointed face,
    # nervous wide eyes, and a long thin tail fin
    skin, belly, fin, whisk = C('7a7a82'), C('b8b8c0'), C('5a5a64'), C('e0e0e8')
    B = Body(-0.58, 0.54, lambda t: 0.08 * blob(t, 0.6) + 0.025, lambda t: 0.08 * blob(t, 0.55) + 0.025, lambda t: 0.07 * blob(t, 0.6) + 0.02)
    caudal(p, side, B, 'point', fin, 0.8)
    dorsal(p, side, B, 0.15, 0.5, 0.05, fin, 'low')
    dorsal(p, side, B, 0.15, 0.4, 0.04, fin, 'low', where='bot')
    def deco(d, p):
        if side: d.polygon(p.Q(spindle(B.x0, B.x1, lambda t: 0.02, lambda t: B.bot(t) - 0.01)), fill=belly)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        for (dx, dy) in ((0.2, -0.08), (0.22, -0.02), (0.2, 0.05), (0.16, 0.1)): p.line([(0.52, 0.0), (0.52 + dx, dy)], whisk, 2)
    else:
        for s in (-1, 1):
            for (dx, dy) in ((0.16, 0.12), (0.2, 0.04), (0.14, 0.18)): p.line([(s * 0.02, 0.52), (s * dx, 0.52 + dy)], whisk, 2)
    fisheye(p, side, B, 0.88, -0.3, 0.035)
make('Fish_Pit_Scullion', scullion)

# ------------------------------------------------------------------ art overhaul, art-only round 4 (9 Dec): the last bony fish
def saltfin(p, side):
    # a saltfin: a small white fish crusted all over with salt crystals, little cubes and points standing off its back and
    # sides so its outline glitters, with pale clear fins
    skin, salt, fin, glint = C('e8e8e4'), C('fcfcf8'), C('d8dce0'), C('c8d8f0')
    B = Body(-0.5, 0.52, lambda t: 0.13 * blob(t, 0.55) + 0.03, lambda t: 0.13 * blob(t, 0.5) + 0.03, lambda t: 0.1 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.6)
    dorsal(p, side, B, 0.35, 0.6, 0.08, fin, 'tri')
    M = B.M(side)
    for i in range(12):
        t = 0.1 + i * 0.07
        for v in ((-1, 1) if side else (-1, 1)):
            x, y = M(t, v); dy = -0.025 if (v < 0 and side) else 0.025
            if not side: x, y = x + (0.02 if v > 0 else -0.02), y
            p.part([(x - 0.018, y), (x - 0.012, y + dy), (x + 0.012, y + dy), (x + 0.018, y)], salt, rim=0.02)
    def deco(d, p):
        import random
        r = random.Random(97)
        for i in range(30):
            x, y = M(r.uniform(0.08, 0.92), r.uniform(-0.85, 0.85))
            q = r.uniform(0.01, 0.018)
            d.polygon(p.Q([(x - q, y - q), (x + q, y - q), (x + q, y + q), (x - q, y + q)]), fill=salt if i % 3 else glint)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    fisheye(p, side, B, 0.86, -0.25, 0.035, C('5a6a8a'))
make('Fish_Pit_Saltfin', saltfin)

def coinfish(p, side):
    # a coinfish: a slim flat fish as golden as a new coin, round-sided like a coin seen side on, flecked paler with rings
    # as if stamped, with a milled edge of fine fins all round
    gold, pale, fin, ring = C('e8b830'), C('f8e8a0'), C('d8a020'), C('b88a18')
    B = Body(-0.46, 0.5, lambda t: 0.22 * blob(t, 0.5, 0.8) + 0.03, lambda t: 0.22 * blob(t, 0.5, 0.8) + 0.03, lambda t: 0.05 * blob(t, 0.5) + 0.015)
    caudal(p, side, B, 'fork', fin, 0.6)
    dorsal(p, side, B, 0.1, 0.8, 0.05, fin, 'spiny', spines=ring)
    dorsal(p, side, B, 0.1, 0.75, 0.05, fin, 'spiny', where='bot', spines=ring)
    def deco(d, p):
        M = B.M(side)
        if side:
            cx, cy = M(0.5, 0.0)
            for r in (0.12, 0.08):
                a, b = p.P(cx - r, cy - r), p.P(cx + r, cy + r)
                d.ellipse([a[0], a[1], b[0], b[1]], outline=ring, width=3)
            x, y = M(0.5, 0.0); p.dot(x, y, 0.03, pale, d)
        _rnd_dots(p, d, M, 14, 101, 0.008, 0.014, pale)
    p.part(B.side_pts() if side else B.top_pts(), gold, deco)
    fisheye(p, side, B, 0.86, -0.25, 0.035)
make('Fish_Pit_Coinfish', coinfish)

def gawper(p, side):
    # a gawper: a plain silver fish with enormous round dark staring eyes, far too big for its head, and a little round
    # open mouth, as if it is always surprised
    skin, back, fin = C('c8ccd4'), C('8a94a4'), C('b0b8c4')
    B = Body(-0.5, 0.5, lambda t: 0.15 * blob(t, 0.6) + 0.03, lambda t: 0.15 * blob(t, 0.55) + 0.03, lambda t: 0.13 * blob(t, 0.62) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.6)
    dorsal(p, side, B, 0.3, 0.55, 0.08, fin, 'tri')
    side_fin(p, side, B, 0.62, 0.1, fin)
    def deco(d, p):
        M = B.M(side)
        if side: d.polygon(p.Q([M(i / 20.0, -1) for i in range(21)] + [M(1 - i / 20.0, -0.5) for i in range(21)]), fill=back)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.eye(0.36, -0.04, 0.085, (12, 12, 18, 255), True)
        p.dot(0.49, 0.04, 0.02, C('3a2a2a'), ol=OL)
    else:
        for s in (-1, 1): p.eye(s * 0.1, 0.36, 0.075, (12, 12, 18, 255), True)
make('Fish_Pit_Gawper', gawper)

def glass_licker(p, side):
    # a glass-licker: a speckled brown armoured catfish (a pleco), flat-bellied, with a round sucker-disc mouth under its
    # head, rows of rough plates, a tall sail fin on its back and a forked tail with a longer lower lobe
    skin, spot, fin, lip = C('6a5236'), C('d8c098'), C('5a4430'), C('b8946a')
    B = Body(-0.56, 0.52, lambda t: 0.16 * blob(t, 0.7, 0.4) + 0.03, lambda t: 0.08 * blob(t, 0.6) + 0.03, lambda t: 0.18 * blob(t, 0.72, 0.4) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.6)
    dorsal(p, side, B, 0.5, 0.75, 0.2, fin, 'flag', spines=C('8a6a4a'))
    side_fin(p, side, B, 0.68, 0.16, fin, kind='wing')
    def deco(d, p):
        M = B.M(side)
        _rnd_dots(p, d, M, 40, 107, 0.01, 0.018, spot)
        for t in (0.25, 0.4, 0.55): p.line([M(t, -0.8), M(t + 0.03, 0.8)], C('4a3a26'), 2, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side: p.part(ell(0.46, 0.08, 0.05, 0.035), lip, lambda d, p: p.dot(0.46, 0.09, 0.02, C('3a2a1e'), d), rim=0.03)
    else: p.part(ell(0, 0.48, 0.08, 0.05), lip, rim=0.03)
    fisheye(p, side, B, 0.86, -0.7, 0.03, C('b8946a'))
make('Fish_Pit_GlassLicker', glass_licker)

def docent(p, side):
    # a docent: a long solemn fish, slate-blue above and white below, with a thin dark line down the middle of its back
    # like the ribbon of a badge, a long straight face, and long even fins
    slate, white, line, fin = C('4a6080'), C('eef0f2'), C('141a24'), C('3a5070')
    B = Body(-0.66, 0.62, lambda t: 0.12 * blob(t, 0.5, 0.6) + 0.03, lambda t: 0.12 * blob(t, 0.5, 0.6) + 0.03, lambda t: 0.09 * blob(t, 0.5) + 0.02)
    caudal(p, side, B, 'trunc', fin, 0.65)
    dorsal(p, side, B, 0.15, 0.6, 0.07, fin, 'low')
    dorsal(p, side, B, 0.15, 0.5, 0.06, fin, 'low', where='bot')
    side_fin(p, side, B, 0.66, 0.1, fin)
    def deco(d, p):
        M = B.M(side)
        if side:
            d.polygon(p.Q([M(i / 20.0, 0.0) for i in range(21)] + [M(1 - i / 20.0, 1) for i in range(21)]), fill=white)
            p.line([M(0.05, -0.85), M(0.95, -0.85)], line, 3, d)
        else:
            p.line([M(0.05, 0.0), M(0.95, 0.0)], line, 4, d)
    p.part(B.side_pts() if side else B.top_pts(), slate, deco)
    fisheye(p, side, B, 0.88, -0.25, 0.035, C('3a3a3a'))
make('Fish_Pit_Docent', docent)

def snorer(p, side):
    # a snorer: a fat speckled brown-and-cream grouper, round as a sack, asleep: its eyes shut in two curved lines, its big
    # mouth hanging open, and its gill cover lifted mid-snore
    skin, spot, fin, belly, mouth = C('a07a50'), C('5a3e26'), C('8a6440'), C('e8d8b8'), C('4a2a2a')
    B = Body(-0.54, 0.6, lambda t: 0.3 * blob(t, 0.5, 0.5) + 0.04, lambda t: 0.32 * blob(t, 0.5, 0.5) + 0.04, lambda t: 0.28 * blob(t, 0.5, 0.5) + 0.04)
    caudal(p, side, B, 'round', fin, 0.7)
    dorsal(p, side, B, 0.2, 0.65, 0.1, fin, 'spiny', spines=dim(fin, 0.3))
    dorsal(p, side, B, 0.15, 0.32, 0.1, fin, 'sail', where='bot')
    side_fin(p, side, B, 0.6, 0.16, fin)
    def deco(d, p):
        M = B.M(side)
        if side: d.polygon(p.Q(spindle(B.x0, B.x1, lambda t: 0.08, lambda t: B.bot(t) - 0.02)), fill=belly)
        _rnd_dots(p, d, M, 34, 113, 0.012, 0.022, spot)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.46, 0.04), (0.62, 0.0), (0.6, 0.16), (0.46, 0.14)], mouth, rim=0.03)
        p.line([(0.4, -0.18), (0.44, -0.15), (0.48, -0.18)], OL, 4)
        p.line([(0.3, -0.16), (0.36, 0.0), (0.3, 0.16)], dim(skin, 0.35), 5)
    else:
        p.part(ell(0, 0.6, 0.12, 0.05), mouth, rim=0.03)
        for s in (-1, 1): p.line([(s * 0.18, 0.42), (s * 0.15, 0.45), (s * 0.12, 0.42)], OL, 4)
make('Fish_Pit_Snorer', snorer)

def soapfish(p, side):
    # a soapfish: a small brown fish with pale spots, a pointed head and a jutting lower jaw, half wrapped in a froth of
    # white lather bubbles along its back and sides
    skin, spot, fin, suds = C('7a4a30'), C('e8d0b0'), C('6a3e28'), C('f8f8fc')
    B = Body(-0.5, 0.56, lambda t: 0.15 * blob(t, 0.55) + 0.03, lambda t: 0.15 * blob(t, 0.5) + 0.03, lambda t: 0.11 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'round', fin, 0.6)
    dorsal(p, side, B, 0.15, 0.6, 0.08, fin, 'spiny', spines=dim(fin, 0.3))
    side_fin(p, side, B, 0.62, 0.1, fin)
    def deco(d, p):
        _rnd_dots(p, d, B.M(side), 16, 127, 0.014, 0.022, spot)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    M = B.M(side)
    import random
    r = random.Random(131)
    for i in range(16):
        t = r.uniform(0.12, 0.6); v = r.choice((-1, 1)) * r.uniform(0.7, 1.0)
        x, y = M(t, v)
        p.dot(x + r.uniform(-0.02, 0.02), y + r.uniform(-0.03, 0.03), r.uniform(0.02, 0.035), suds, ol=C('c8ccd8'))
    if side: p.line([(0.52, 0.06), (0.6, 0.03)], OL, 3)
    fisheye(p, side, B, 0.86, -0.3, 0.035)
make('Fish_Pit_Soapfish', soapfish)

def usherfish(p, side):
    # an usherfish: a slim crimson fish with a row of round brass buttons down each side like a uniform, a dark band like a
    # collar behind the head, and neat squared fins
    crimson, brass, collar, fin = C('b81e30'), C('e0b040'), C('3a1018'), C('981828')
    B = Body(-0.56, 0.56, lambda t: 0.13 * blob(t, 0.55) + 0.03, lambda t: 0.13 * blob(t, 0.5) + 0.03, lambda t: 0.1 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'trunc', fin, 0.6)
    dorsal(p, side, B, 0.2, 0.62, 0.07, fin, 'low')
    dorsal(p, side, B, 0.2, 0.45, 0.06, fin, 'low', where='bot')
    side_fin(p, side, B, 0.66, 0.1, fin)
    def deco(d, p):
        M = B.M(side)
        d.polygon(p.Q([M(0.74, -1), M(0.8, -1), M(0.8, 1), M(0.74, 1)]), fill=collar)
        for i in range(6):
            x, y = M(0.18 + i * 0.09, 0.15 if side else 0.6); p.dot(x, y, 0.02, brass, d)
            if not side: x, y = M(0.18 + i * 0.09, -0.6); p.dot(x, y, 0.02, brass, d)
    p.part(B.side_pts() if side else B.top_pts(), crimson, deco)
    fisheye(p, side, B, 0.88, -0.25, 0.035)
make('Fish_Pit_Usherfish', usherfish)

def keeper_wrasse(p, side):
    # a keeper wrasse: a small slim cleaner wrasse, bright blue, paler beneath, with one black stripe from snout to tail
    # that widens toward the tail, and a pointed little face for picking
    blue, pale, black, fin = C('3a8ae8'), C('c8e0f8'), C('101418'), C('2a70d0')
    B = Body(-0.5, 0.56, lambda t: 0.09 * blob(t, 0.55) + 0.025, lambda t: 0.09 * blob(t, 0.5) + 0.025, lambda t: 0.07 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'round', fin, 0.5)
    dorsal(p, side, B, 0.15, 0.68, 0.05, fin, 'low')
    dorsal(p, side, B, 0.15, 0.45, 0.045, fin, 'low', where='bot')
    def deco(d, p):
        M = B.M(side)
        if side:
            d.polygon(p.Q([M(i / 20.0, 0.25) for i in range(21)] + [M(1 - i / 20.0, 1) for i in range(21)]), fill=pale)
            d.polygon(p.Q([M(i / 20.0, -0.3 - 0.25 * (1 - i / 20.0)) for i in range(21)] + [M(1 - i / 20.0, 0.1 + 0.25 * (i / 20.0)) for i in range(21)]), fill=black)
        else:
            p.line([M(0.05, 0.0), M(0.95, 0.0)], black, 5, d)
    p.part(B.side_pts() if side else B.top_pts(), blue, deco)
    fisheye(p, side, B, 0.88, -0.45, 0.028, C('3a8ae8'))
make('Fish_Pit_KeeperWrasse', keeper_wrasse)

def foghorn_cod(p, side):
    # a foghorn cod: a fat grey cod with a great deep chest like a barrel, dark-spotted, a pale lateral line, a chin
    # barbel, three fins along its back, and its mouth rounded open as if lowing
    skin, spot, line, fin, belly = C('7a8088'), C('3a3e44'), C('d8dce0'), C('5a6068'), C('c8ccd0')
    B = Body(-0.6, 0.6, lambda t: 0.22 * blob(t, 0.68, 0.5) + 0.04, lambda t: 0.3 * blob(t, 0.68, 0.4) + 0.04, lambda t: 0.2 * blob(t, 0.68) + 0.03)
    caudal(p, side, B, 'trunc', fin, 0.65)
    for (a, b) in ((0.15, 0.3), (0.35, 0.5), (0.55, 0.72)): dorsal(p, side, B, a, b, 0.09, fin, 'low')
    for (a, b) in ((0.15, 0.3), (0.35, 0.52)): dorsal(p, side, B, a, b, 0.08, fin, 'low', where='bot')
    side_fin(p, side, B, 0.66, 0.14, fin)
    def deco(d, p):
        M = B.M(side)
        if side:
            d.polygon(p.Q(spindle(B.x0, B.x1, lambda t: 0.06, lambda t: B.bot(t) - 0.02)), fill=belly)
            p.line([M(0.05, -0.2), M(0.5, -0.4), M(0.9, -0.3)], line, 3, d)
        _rnd_dots(p, d, M, 24, 137, 0.012, 0.022, spot, v=0.6 if side else 0.85)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part(ell(0.58, 0.06, 0.04, 0.05), C('3a2a2e'), rim=0.03)
        p.line([(0.52, 0.2), (0.5, 0.3)], C('a8acb0'), 3)
    fisheye(p, side, B, 0.84, -0.4, 0.035)
make('Fish_Pit_FoghornCod', foghorn_cod)

def wrecker_angler(p, side):
    # a wrecker angler: a long black angler, low and lean (not round), a wide flat head and a jaw full of needle teeth, and
    # off its head a long thin line ending in a warm yellow light like a lit window, held out far in front
    skin, fin, tooth, lamp, frame = C('1a1a1c'), C('2a2a2e'), C('f4f2ea'), C('f8c850'), C('5a4a2a')
    B = Body(-0.68, 0.5, lambda t: 0.12 * blob(t, 0.75, 0.4) + 0.03, lambda t: 0.12 * blob(t, 0.7, 0.4) + 0.03, lambda t: 0.16 * blob(t, 0.78, 0.4) + 0.02)
    caudal(p, side, B, 'round', fin, 0.55)
    dorsal(p, side, B, 0.1, 0.3, 0.07, fin, 'low')
    dorsal(p, side, B, 0.1, 0.28, 0.06, fin, 'low', where='bot')
    side_fin(p, side, B, 0.62, 0.12, fin)
    p.part(B.side_pts() if side else B.top_pts(), skin)
    if side:
        for i in range(7):
            x = 0.32 + i * 0.03
            p.line([(x, 0.02), (x + 0.005, 0.08)], tooth, 3)
        rod = path(lambda u: (0.34 + 0.5 * u, -0.12 - 0.3 * math.sin(u * 1.8)), 20)
        p.line(rod, C('5a5a5e'), 3)
        x, y = rod[-1]
        p.part([(x - 0.04, y + 0.02), (x + 0.04, y + 0.02), (x + 0.04, y + 0.1), (x - 0.04, y + 0.1)], lamp, lambda d, p: (p.line([(x, y + 0.02), (x, y + 0.1)], frame, 2, d), p.line([(x - 0.04, y + 0.06), (x + 0.04, y + 0.06)], frame, 2, d)), rim=0.03)
        p.shine(x, y + 0.06, 0.05, lamp)
        p.dot(0.34, -0.06, 0.016, C('c8c860'), ol=OL)
    else:
        for i in range(7): p.line([(-0.12 + i * 0.04, 0.48), (-0.12 + i * 0.04, 0.54)], tooth, 3)
        p.line([(0, 0.3), (0.0, 0.84)], C('5a5a5e'), 3)
        p.part([(-0.04, 0.84), (0.04, 0.84), (0.04, 0.92), (-0.04, 0.92)], lamp, rim=0.03); p.shine(0, 0.88, 0.05, lamp)
        for s in (-1, 1): p.dot(s * 0.1, 0.36, 0.016, C('c8c860'), ol=OL)
make('Fish_Pit_WreckerAngler', wrecker_angler)

def lightkeeper(p, side):
    # the lightkeeper: an enormous old grouper, yellow-brown like an oilskin coat, heavy thick lips, dark spots all over,
    # small patient eyes, a broad tail, and a pale scar or two; it carries its age
    skin, spot, fin, lip, scar = C('c8a040'), C('5a4420'), C('a8842e'), C('a07a30'), C('e8d8a8')
    B = Body(-0.6, 0.74, lambda t: 0.26 * blob(t, 0.55, 0.5) + 0.05, lambda t: 0.28 * blob(t, 0.5, 0.45) + 0.05, lambda t: 0.24 * blob(t, 0.6, 0.45) + 0.04)
    caudal(p, side, B, 'fan', fin, 0.85)
    dorsal(p, side, B, 0.15, 0.32, 0.12, fin, 'sail')
    dorsal(p, side, B, 0.32, 0.6, 0.08, fin, 'spiny', spines=dim(fin, 0.3))
    dorsal(p, side, B, 0.12, 0.3, 0.11, fin, 'sail', where='bot')
    side_fin(p, side, B, 0.58, 0.2, fin)
    def deco(d, p):
        M = B.M(side)
        if side: d.polygon(p.Q(spindle(B.x0, B.x1, lambda t: 0.1, lambda t: B.bot(t) - 0.02)), fill=lit(skin, 0.15))
        _rnd_dots(p, d, M, 40, 149, 0.016, 0.03, spot)
        p.line([M(0.35, -0.5), M(0.45, -0.2)], scar, 4, d)
    p.part(B.side_pts() if side else B.top_pts(), skin, deco)
    if side:
        p.part([(0.62, 0.0), (0.78, 0.02), (0.78, 0.08), (0.62, 0.1)], lip, rim=0.05)
        p.part([(0.6, 0.1), (0.76, 0.08), (0.74, 0.16), (0.6, 0.18)], lip, rim=0.05)
    else:
        p.part(ell(0, B.x1 - 0.02, 0.1, 0.05), lip, rim=0.05)
    fisheye(p, side, B, 0.86, -0.4, 0.028, C('3a2a10'))
make('Fish_Pit_Lightkeeper', lightkeeper, 0.5)

# ------------------------------------------------------------------ art overhaul, art-only round 5 (9 Dec): jellies
# Jellies: from the side the bell leads (to +x, as a fish's head does) and the tentacles trail behind it to -x; from
# above, the bell is a round disc and the tentacles show past its rim.
def _bell_side(x, rx, ry, flat=0.0):
    # a jelly's bell from the side, its dome to +x and its open mouth to -x
    pts = [(x + rx * math.cos(a) * (1 - flat * (1 - abs(math.cos(a)))), ry * math.sin(a)) for a in [-math.pi / 2 + i * math.pi / 30 for i in range(31)]]
    return pts + [(x - rx * 0.12, ry * 0.85), (x - rx * 0.2, 0.0), (x - rx * 0.12, -ry * 0.85)]

def _trail(p, x0, y0, L, amp, freq, phase, col, w0, w1=None, n=24):
    w1 = w0 * 0.35 if w1 is None else w1
    pts = path(lambda u: (x0 - L * u, y0 + amp * math.sin(u * freq + phase) * u), n)
    if w0 < 0.03: p.line(pts, col, max(2, int(w0 * 160)))
    else: p.part(tube(pts, taper(n, w0, w1)), col, ol=False, rim=0.0)

def _dotline(p, pts, r, col):
    for (x, y) in pts: p.dot(x, y, r, col)

def comb_jelly(p, side):
    # a comb jelly: a clear egg-shaped body with no tentacles, and eight rows of tiny beating combs running from end to
    # end that flash every colour of the rainbow
    body, rows = C('d4e8f4'), [C('ff5050'), C('ffa030'), C('f8e840'), C('60e060'), C('40c8f8'), C('6070ff'), C('c060f0'), C('ff60c0')]
    if side:
        p.part(ell(0.0, 0.0, 0.5, 0.32), body, rim=0.03)
        for k, v in enumerate((-0.8, -0.45, 0.0, 0.45, 0.8)):
            for i in range(11):
                a = -1.2 + i * 0.24
                p.dot(0.46 * math.sin(a), 0.3 * v * math.cos(a * 0.6), 0.02, rows[(i + k) % 8])
        p.dot(0.44, 0.0, 0.03, C('f0f8ff'), ol=OL)
    else:
        p.part(ell(0.0, 0.0, 0.34, 0.34), body, rim=0.03)
        for k in range(8):
            a = k * math.pi / 4
            for i in range(5):
                r = 0.08 + i * 0.055
                p.dot(r * math.cos(a), r * math.sin(a), 0.02, rows[(i + k) % 8])
make('Fish_Pit_CombJelly', comb_jelly)

def moon_jelly(p, side):
    # a moon jelly: a wide, flat, pale white saucer with four violet horseshoe rings showing through it, a fine fringe of
    # short tentacles round the rim, and four short frilled arms hanging from the middle
    bell, ring, fringe, arm = C('eceef6'), C('a878d8'), C('e0e4f0'), C('d8d8ec')
    if side:
        for y in (-0.06, 0.06): _trail(p, 0.1, y, 0.36, 0.04, 6, y * 20, arm, 0.03)
        for i in range(12): p.line([(0.08, -0.36 + i * 0.065), (-0.02, -0.38 + i * 0.07)], fringe, 2)
        p.part(_bell_side(0.1, 0.2, 0.4, 0.4), bell, rim=0.03)
        for y in (-0.2, -0.07, 0.07, 0.2): p.part(ell(0.17, y, 0.035, 0.06), ring, ol=False, rim=0.0)
    else:
        p.part(ell(0, 0, 0.42, 0.42, bump=lambda t: 1 + 0.02 * math.sin(16 * t)), bell, rim=0.03)
        for a in (0.785, 2.356, 3.927, 5.498):
            cx, cy = 0.15 * math.cos(a), 0.15 * math.sin(a)
            for k in range(9):
                b = a + math.pi * 0.25 + k * math.pi * 1.5 / 8
                p.dot(cx + 0.07 * math.cos(b), cy + 0.07 * math.sin(b), 0.022, ring)
        for i in range(32):
            a = i * math.pi / 16
            p.line([(0.42 * math.cos(a), 0.42 * math.sin(a)), (0.47 * math.cos(a), 0.47 * math.sin(a))], fringe, 2)
make('Fish_Pit_MoonJelly', moon_jelly)

def lions_mane(p, side):
    # a lion's mane: the biggest jelly, a broad red-gold bell, lobed at the rim, with a mane of hundreds of long hair-fine
    # tentacles in red, orange and yellow streaming far behind and heavy folded crimson mouth-curtains in the middle
    bell, cols, curtain = C('d86a2a'), [C('e8502a'), C('f0902a'), C('f8c850'), C('c83a2a')], C('a8282a')
    if side:
        for i in range(18):
            y = -0.34 + i * 0.04
            _trail(p, 0.0, y, 0.78 + 0.05 * math.sin(i), 0.06, 4, i, cols[i % 4], 0.008, 0.004)
        for y in (-0.08, 0.08): _trail(p, 0.0, y, 0.5, 0.08, 5, y * 10, curtain, 0.05)
        p.part(_bell_side(0.14, 0.24, 0.4, 0.3), bell, lambda d, p: [p.line([(0.32, 0.0), (0.06, y)], C('a84a1a'), 3, d) for y in (-0.3, -0.15, 0.0, 0.15, 0.3)], rim=0.03)
    else:
        for i in range(36):
            a = i * math.pi / 18
            p.line([(0.4 * math.cos(a), 0.4 * math.sin(a)), (0.6 * math.cos(a + 0.1), 0.6 * math.sin(a + 0.1))], cols[i % 4], 3)
        p.part(ell(0, 0, 0.44, 0.44, bump=lambda t: 1 + 0.05 * abs(math.sin(4 * t))), bell,
               lambda d, p: ([p.line([(0, 0), (0.42 * math.cos(a), 0.42 * math.sin(a))], C('a84a1a'), 3, d) for a in [k * math.pi / 4 for k in range(8)]], p.part(ell(0, 0, 0.14, 0.14), curtain, rim=0.0)), rim=0.03)
make('Fish_Pit_LionsMane', lions_mane, 0.38)

def box_jelly(p, side):
    # a box jelly: a small square-sided bell clear as glass, nearly invisible, with a cluster of dark eyes on each of its
    # four sides and a long pale tentacle from each of its four corners
    bell, eye, tent = C('cfe2ee'), C('1a1a20'), C('c8dce8')
    if side:
        for y in (-0.18, 0.18): _trail(p, 0.0, y, 0.7, 0.05, 5, y * 9, tent, 0.012, 0.006)
        p.part([(0.0, -0.22), (0.34, -0.2), (0.4, -0.12), (0.4, 0.12), (0.34, 0.2), (0.0, 0.22), (0.04, 0.0)], bell, rim=0.03)
        for y in (-0.14, 0.14): p.dot(0.06, y, 0.022, eye); p.dot(0.1, y + 0.03, 0.012, eye)
    else:
        for (x, y) in ((-0.2, -0.2), (0.2, -0.2), (0.2, 0.2), (-0.2, 0.2)):
            p.line(path(lambda u, x=x, y=y: (x * (1 + 1.2 * u) + 0.03 * math.sin(u * 6), y * (1 + 1.2 * u)), 16), tent, 3)
        p.part([(-0.24, -0.2), (-0.2, -0.24), (0.2, -0.24), (0.24, -0.2), (0.24, 0.2), (0.2, 0.24), (-0.2, 0.24), (-0.24, 0.2)], bell, rim=0.03)
        for (x, y) in ((0, -0.19), (0.19, 0), (0, 0.19), (-0.19, 0)): p.dot(x, y, 0.022, eye)
make('Fish_Pit_BoxJelly', box_jelly)

def man_o_war(p, side):
    # a man o' war: a gas-filled float of blue-purple, like a blown glass bag, with a pink-edged crest along its top like a
    # sail; under it a tangle of blue polyps and long trailing blue fishing threads
    float_, crest, poly, thread = C('9ab0f0'), C('d878c8'), C('4a5ad0'), C('4a7ae8')
    if side:
        for i in range(6): _trail(p, 0.1 + i * 0.04, 0.1, 0.7, 0.06, 4, i, thread, 0.012, 0.005)
        for i in range(5): p.dot(0.0 + i * 0.07, 0.14, 0.035, poly, ol=OL)
        p.part([(-0.3, 0.06), (-0.26, -0.1), (0.0, -0.18), (0.3, -0.12), (0.4, -0.02), (0.34, 0.08), (0.0, 0.12)], float_, rim=0.03)
        p.part([(-0.24, -0.08), (-0.18, -0.3), (0.06, -0.36), (0.24, -0.22), (0.3, -0.1)], crest, lambda d, p: [p.line([(x, -0.1), (x + 0.02, -0.3)], C('b858a8'), 2, d) for x in (-0.14, -0.06, 0.02, 0.1, 0.18)], rim=0.03)
    else:
        for i in range(8):
            a = math.pi * 0.5 + (i - 3.5) * 0.25
            p.line(path(lambda u, a=a: (0.12 * math.cos(a) + 0.3 * u * math.cos(a), -0.12 - 0.4 * u + 0.03 * math.sin(u * 7)), 14), thread, 3)
        p.part(ell(0, 0.0, 0.16, 0.36), float_, lambda d, p: p.line([(0, -0.32), (0, 0.32)], crest, 6, d), rim=0.03)
make('Fish_Pit_ManOWar', man_o_war)

def ghost_net(p, side):
    # a ghost net: a grey-green jelly drawn out flat and ragged like a lost fishing net, a mesh of knotted strands with
    # holes between, a few torn ends trailing, and a drowned float or two caught in it
    mesh, knot, floatc = C('8aa890'), C('b8d0b8'), C('d8a040')
    def net(cx, cy, w, h, n):
        for i in range(n + 1):
            y = cy - h + 2 * h * i / n
            p.line(path(lambda u, y=y: (cx - w + 2 * w * u, y + 0.03 * math.sin(u * 9 + i)), 18), mesh, 3)
            x = cx - w + 2 * w * i / n
            p.line(path(lambda u, x=x: (x + 0.03 * math.sin(u * 9 + i), cy - h + 2 * h * u), 18), mesh, 3)
        for i in range(n + 1):
            for j in range(n + 1): p.dot(cx - w + 2 * w * i / n, cy - h + 2 * h * j / n, 0.014, knot)
    if side:
        net(0.0, 0.0, 0.5, 0.36, 7)
        for y in (-0.2, 0.1, 0.3): _trail(p, -0.5, y, 0.25, 0.05, 6, y, mesh, 0.01, 0.006)
    else:
        net(0.0, 0.0, 0.44, 0.44, 7)
    p.dot(0.3, -0.36 if side else 0.44, 0.05, floatc, ol=OL)
    p.dot(-0.2, -0.36 if side else -0.44, 0.04, floatc, ol=OL)
make('Fish_Pit_GhostNet', ghost_net)

def crystal_jelly(p, side):
    # a crystal jelly: a clear, glassy, dome-shaped bell with a hundred fine radial canals like spokes, a bright ring of
    # green light round its rim, and a fringe of fine long tentacles
    bell, canal, glow, tent = C('d0e8f2'), C('a8c8dc'), C('6aff9a'), C('c8e4f0')
    if side:
        for i in range(14): p.line(path(lambda u, i=i: (-0.02 - 0.5 * u, -0.34 + i * 0.05 + 0.03 * math.sin(u * 7 + i)), 14), tent, 1)
        p.part(_bell_side(0.1, 0.28, 0.38, 0.1), bell, lambda d, p: [p.line([(0.36, 0.0), (0.0, y)], canal, 2, d) for y in [-0.34 + k * 0.068 for k in range(11)]], rim=0.03)
        for i in range(11): p.shine(0.0, -0.34 + i * 0.068, 0.02, glow)
    else:
        for i in range(40):
            a = i * math.pi / 20
            p.line([(0.4 * math.cos(a), 0.4 * math.sin(a)), (0.5 * math.cos(a), 0.5 * math.sin(a))], tent, 1)
        p.part(ell(0, 0, 0.4, 0.4), bell, lambda d, p: [p.line([(0.06 * math.cos(a), 0.06 * math.sin(a)), (0.38 * math.cos(a), 0.38 * math.sin(a))], canal, 2, d) for a in [k * math.pi / 14 for k in range(28)]], rim=0.03)
        for i in range(28):
            a = i * math.pi / 14
            p.shine(0.39 * math.cos(a), 0.39 * math.sin(a), 0.018, glow)
make('Fish_Pit_CrystalJelly', crystal_jelly)

def white_cell(p, side):
    # a white cell: a pale soft shapeless thing like a great white blood cell, lumpy-edged and reaching out in blunt
    # lobes, full of fine granules, with a dark many-lobed nucleus inside it
    cyto, gran, nuc = C('e8e4f0'), C('c0b8d0'), C('8a6aa8')
    lobes = lambda t: 1 + 0.12 * math.sin(3 * t) + 0.08 * math.sin(5 * t + 1)
    def deco(d, p):
        import random
        r = random.Random(151)
        for i in range(40):
            a = r.uniform(0, 2 * math.pi); rr = r.uniform(0, 0.32)
            p.dot(rr * math.cos(a), rr * math.sin(a) * (0.75 if side else 1), 0.01, gran, d)
        for (x, y) in ((-0.06, 0.0), (0.04, -0.05), (0.08, 0.05)): p.dot(x, y, 0.07, nuc, d)
    p.part(ell(0, 0, 0.42, 0.3 if side else 0.4, bump=lobes), cyto, deco, rim=0.03)
make('Fish_Pit_WhiteCell', white_cell)

def immortal_jelly(p, side):
    # an immortal jelly: a tiny clear bell no bigger than a fingernail with a bright red heart at its middle, four red
    # canals reaching out from it like a cross, and a fringe of short white tentacles
    bell, heart, tent = C('d8ecf6'), C('e02a3a'), C('f0f4f8')
    if side:
        for i in range(10): p.line(path(lambda u, i=i: (-0.02 - 0.18 * u, -0.18 + i * 0.04 + 0.02 * math.sin(u * 6)), 10), tent, 2)
        p.part(_bell_side(0.06, 0.18, 0.2, 0.2), bell, lambda d, p: (p.part(ell(0.08, 0.0, 0.07, 0.06), heart, rim=0.0), p.line([(0.08, -0.16), (0.08, 0.16)], heart, 3, d)), rim=0.03)
    else:
        for i in range(24):
            a = i * math.pi / 12
            p.line([(0.2 * math.cos(a), 0.2 * math.sin(a)), (0.26 * math.cos(a), 0.26 * math.sin(a))], tent, 2)
        p.part(ell(0, 0, 0.2, 0.2), bell, lambda d, p: (p.line([(-0.18, 0), (0.18, 0)], heart, 3, d), p.line([(0, -0.18), (0, 0.18)], heart, 3, d), p.part(ell(0, 0, 0.06, 0.06), heart, rim=0.0)), rim=0.03)
make('Fish_Pit_ImmortalJelly', immortal_jelly, 0.3)

def phantom_jelly(p, side):
    # a phantom jelly: a great dark red bell as big as a cart, deep and smooth, and four long broad arms like curtains,
    # folded and wavy, trailing far behind it, with no stinging threads at all
    bell, arm, sheen = C('6a1420'), C('881a2a'), C('a83a4a')
    if side:
        for y in (-0.18, -0.06, 0.06, 0.18): _trail(p, 0.0, y, 0.84, 0.1, 3.5, y * 8, arm, 0.05, 0.03)
        p.part(_bell_side(0.18, 0.32, 0.36, 0.0), bell, lambda d, p: p.line(path(lambda u: (0.44 * math.cos(-1.2 + 2.4 * u) * 0.9 + 0.08, 0.3 * math.sin(-1.2 + 2.4 * u)), 16), sheen, 4, d), rim=0.03)
    else:
        for a in (0.785, 2.356, 3.927, 5.498):
            p.part(tube(path(lambda u, a=a: ((0.2 + 0.5 * u) * math.cos(a) + 0.06 * math.sin(u * 6), (0.2 + 0.5 * u) * math.sin(a)), 18), taper(18, 0.05, 0.03)), arm, ol=False, rim=0.0)
        p.part(ell(0, 0, 0.38, 0.38), bell, lambda d, p: p.part(ell(-0.1, -0.1, 0.12, 0.08, 0.6), sheen, rim=0.0), rim=0.03)
make('Fish_Pit_PhantomJelly', phantom_jelly, 0.4)

def drifting_eye(p, side):
    # a drifting eye: a single great eyeball, white, wet, threaded with red veins, a pale iris round a black pupil, and
    # thin pale threads trailing under it
    white, vein, iris, pupil, thread = C('f4f0ea'), C('d83a3a'), C('8aa8a0'), C('0a0a0c'), C('d8c8c0')
    def veins(d, p, cx, cy, r):
        for k in range(7):
            a = k * 0.9 + 0.3
            pts = path(lambda u, a=a: (cx + r * (0.95 - 0.5 * u) * math.cos(a + 0.2 * math.sin(u * 5)), cy + r * (0.95 - 0.5 * u) * math.sin(a + 0.2 * math.sin(u * 5))), 10)
            p.line(pts, vein, 2, d)
    if side:
        for y in (-0.12, 0.0, 0.12): _trail(p, -0.3, y, 0.5, 0.06, 5, y * 7, thread, 0.012, 0.005)
        p.part(ell(0, 0, 0.36, 0.36), white, lambda d, p: veins(d, p, 0, 0, 0.36), rim=0.03)
        p.part(ell(0.22, 0.0, 0.1, 0.16), iris, lambda d, p: p.part(ell(0.25, 0.0, 0.05, 0.09), pupil, rim=0.0), rim=0.02)
    else:
        for x in (-0.12, 0.0, 0.12): _trail(p, x, -0.3, 0.0, 0, 0, 0, thread, 0.012)
        for x in (-0.12, 0.0, 0.12): p.line([(x, -0.3), (x + 0.04, -0.6)], thread, 3)
        p.part(ell(0, 0, 0.36, 0.36), white, lambda d, p: veins(d, p, 0, 0, 0.36), rim=0.03)
        p.part(ell(0, 0.12, 0.14, 0.12), iris, lambda d, p: p.part(ell(0, 0.13, 0.07, 0.06), pupil, rim=0.0), rim=0.02)
make('Fish_Pit_DriftingEye', drifting_eye, 0.42)

def pacemaker_jelly(p, side):
    # a pacemaker jelly: a big red barrel-shaped bell that throbs with light in slow rings, bright at the middle and
    # fading out, like a heartbeat, with short thick red tentacles in a ring
    bell, ring, core, tent = C('c82a3a'), C('f06a6a'), C('ffd0c0'), C('a81e2e')
    if side:
        for i in range(8): _trail(p, -0.02, -0.28 + i * 0.08, 0.32, 0.04, 5, i, tent, 0.025, 0.012)
        p.part(_bell_side(0.12, 0.3, 0.36, 0.0), bell, lambda d, p: [p.part(ell(0.18, 0.0, r * 0.7, r), ring if k % 2 == 0 else bell, rim=0.0) for k, r in enumerate((0.28, 0.2, 0.13))], rim=0.03)
        p.shine(0.18, 0.0, 0.07, core)
    else:
        for i in range(16):
            a = i * math.pi / 8
            p.part(tube([(0.36 * math.cos(a), 0.36 * math.sin(a)), (0.48 * math.cos(a), 0.48 * math.sin(a))], [0.025, 0.012]), tent, ol=False, rim=0.0)
        p.part(ell(0, 0, 0.38, 0.38), bell, lambda d, p: [p.part(ell(0, 0, r, r), ring if k % 2 == 0 else bell, rim=0.0) for k, r in enumerate((0.3, 0.21, 0.13))], rim=0.03)
        p.shine(0, 0, 0.08, core)
make('Fish_Pit_PacemakerJelly', pacemaker_jelly, 0.42)

def blue_button(p, side):
    # a blue button: a flat round golden-brown disc like a coin with fine rings and spokes, and round it a fringe of bright
    # blue tentacles, each beaded with little blue-white knobs
    disc, ring, tent, knob = C('c8a860'), C('8a7040'), C('3a7ae8'), C('c8e8ff')
    if side:
        for i in range(9):
            y = -0.3 + i * 0.075
            pts = path(lambda u, y=y: (0.0 - 0.3 * u, y + 0.04 * math.sin(u * 5 + i)), 12)
            p.line(pts, tent, 4)
            for (x, yy) in pts[3::3]: p.dot(x, yy, 0.016, knob)
        p.part([(0.0, -0.34), (0.08, -0.32), (0.08, 0.32), (0.0, 0.34)], disc, lambda d, p: [p.line([(0.04, y), (0.04, y + 0.06)], ring, 2, d) for y in (-0.26, -0.1, 0.06, 0.2)], rim=0.03)
    else:
        for i in range(20):
            a = i * math.pi / 10
            pts = [(r * math.cos(a), r * math.sin(a)) for r in (0.26, 0.33, 0.4, 0.47)]
            p.line(pts, tent, 4)
            for (x, y) in pts[1:]: p.dot(x, y, 0.014, knob)
        p.part(ell(0, 0, 0.28, 0.28), disc, lambda d, p: ([p.line([(0, 0), (0.27 * math.cos(a), 0.27 * math.sin(a))], ring, 2, d) for a in [k * math.pi / 8 for k in range(16)]], [d.ellipse([p.P(-r, -r)[0], p.P(-r, -r)[1], p.P(r, r)[0], p.P(r, r)[1]], outline=ring, width=2) for r in (0.1, 0.18)]), rim=0.03)
make('Fish_Pit_BlueButton', blue_button)

def upside_down_jelly(p, side):
    # an upside-down jelly (Cassiopea): it lies on its back, a flat pale bell underneath pulsing, and eight thick frilled
    # arms held up above it, olive-green and brown with white-blue frills like little cauliflowers
    bell, arm, frill, dot = C('c8c098'), C('7a8a4a'), C('d8e8f0'), C('5ab0c8')
    if side:
        p.part(ell(0, 0.22, 0.44, 0.08), bell, lambda d, p: [p.line([(x, 0.16), (x, 0.28)], C('a8a078'), 2, d) for x in (-0.3, -0.15, 0.0, 0.15, 0.3)], rim=0.03)
        for k, x in enumerate((-0.3, -0.18, -0.06, 0.06, 0.18, 0.3)):
            p.part(tube([(x * 0.6, 0.16), (x, -0.06), (x * 1.1, -0.2)], [0.03, 0.03, 0.025]), arm, ol=False, rim=0.0)
            for (dx, dy) in ((-0.03, -0.22), (0.03, -0.24), (0.0, -0.28), (0.04, -0.14), (-0.04, -0.1)):
                p.dot(x * 1.1 + dx, dy, 0.025, frill if (k + int(dx * 100)) % 2 else dot, ol=C('8aa0a8'))
    else:
        p.part(ell(0, 0, 0.42, 0.42, bump=lambda t: 1 + 0.03 * math.sin(16 * t)), bell, rim=0.03)
        for k in range(8):
            a = k * math.pi / 4
            p.part(tube([(0.05 * math.cos(a), 0.05 * math.sin(a)), (0.3 * math.cos(a), 0.3 * math.sin(a))], [0.04, 0.03]), arm, ol=False, rim=0.0)
            for (r, da) in ((0.2, 0.25), (0.28, -0.2), (0.34, 0.1), (0.14, -0.3)):
                p.dot(r * math.cos(a + da), r * math.sin(a + da), 0.03, frill if k % 2 else dot, ol=C('8aa0a8'))
make('Fish_Pit_CassiopeaJelly', upside_down_jelly)

# ------------------------------------------------------------------ art overhaul, art-only round 6 (9 Dec): the first of each kind
def lens_jelly(p, side):
    # a lens jelly: a round glassy grey-blue bell ridged in rings like a lighthouse's Fresnel lens, a bright warm lamp at
    # its middle, and fine curling threads all round it
    bell, ridge, lamp, thread = C('9ab0c4'), C('c8d8e8'), C('f8d070'), C('b8c8d8')
    if side:
        for i in range(9): p.line(path(lambda u, i=i: (-0.04 - 0.36 * u, -0.3 + i * 0.075 + 0.06 * math.sin(u * 8 + i) * u), 16), thread, 2)
        p.part(_bell_side(0.1, 0.3, 0.36, 0.0), bell, rim=0.03)
        for r in (0.3, 0.22, 0.14): p.line(path(lambda u, r=r: (0.1 + r * 0.85 * math.cos(-1.4 + 2.8 * u), r * math.sin(-1.4 + 2.8 * u)), 16), ridge, 3)
        p.shine(0.16, 0.0, 0.09, lamp); p.dot(0.16, 0.0, 0.035, C('fff4d0'))
    else:
        for i in range(24):
            a = i * math.pi / 12
            p.line(path(lambda u, a=a: ((0.38 + 0.14 * u) * math.cos(a + 0.4 * u), (0.38 + 0.14 * u) * math.sin(a + 0.4 * u)), 8), thread, 2)
        p.part(ell(0, 0, 0.38, 0.38), bell, rim=0.03)
        for r in (0.3, 0.22, 0.14):
            q = r; a0 = p.P(-q, -q); a1 = p.P(q, q)
            p.line(path(lambda u, r=r: (r * math.cos(u * 2 * math.pi), r * math.sin(u * 2 * math.pi)), 30), ridge, 3)
        p.shine(0, 0, 0.1, lamp); p.dot(0, 0, 0.04, C('fff4d0'))
make('Fish_Pit_LensJelly', lens_jelly)

def coralback_crab(p, side):
    # a coral-backed crab: a broad red crab with a little living reef on its back, knobs and branches of pink, violet and
    # yellow coral; two heavy claws held in front; stub legs
    shell, claw, tip, cols = C('c83a2a'), C('b8321e'), C('2a1a1a'), [C('f080b0'), C('9a6ae0'), C('f0d040'), C('f8a0c0')]
    if side:
        stubs(p, [(-0.2, 0.16), (0.0, 0.18), (0.18, 0.16)], [(-0.12, 0.15), (0.08, 0.16)], dim(shell, 0.1), (0.04, 0.05))
        p.part(ell(0.0, 0.04, 0.34, 0.16), shell, rim=0.03)
        for k, (x, y, r) in enumerate(((-0.2, -0.14, 0.05), (-0.08, -0.18, 0.06), (0.06, -0.16, 0.05), (0.16, -0.12, 0.04), (-0.02, -0.24, 0.04))):
            p.part(ell(x, y, r, r * 1.2), cols[k % 4], lambda d, p, x=x, y=y: p.dot(x, y - 0.01, 0.012, C('fff0f8'), d), rim=0.03)
        p.part(ell(0.36, 0.08, 0.1, 0.07, 0.2), claw, rim=0.03)
        p.part([(0.42, 0.04), (0.54, 0.02), (0.5, 0.08)], tip, rim=0.0)
        p.dot(0.3, -0.06, 0.02, C('1a1a1a'), ol=OL)
    else:
        stubs(p, [(sx * 0.34, y) for sx in (-1, 1) for y in (-0.12, 0.0, 0.12)], [], dim(shell, 0.1), (0.06, 0.035))
        p.part(ell(0, 0, 0.34, 0.26), shell, rim=0.03)
        for k, (x, y, r) in enumerate(((-0.12, -0.06, 0.06), (0.1, -0.08, 0.05), (0.0, 0.06, 0.07), (-0.16, 0.1, 0.04), (0.16, 0.08, 0.045), (0.02, -0.14, 0.04))):
            p.part(ell(x, y, r, r), cols[k % 4], lambda d, p, x=x, y=y: p.dot(x, y, 0.014, C('fff0f8'), d), rim=0.03)
        for s in (-1, 1):
            p.part(ell(s * 0.2, 0.34, 0.1, 0.08), claw, rim=0.03)
            p.part([(s * 0.16, 0.4), (s * 0.2, 0.5), (s * 0.24, 0.4)], tip, rim=0.0)
            p.dot(s * 0.06, 0.26, 0.02, C('1a1a1a'), ol=OL)
make('Fish_Pit_CoralbackCrab', coralback_crab)

def lamplighter_octopus(p, side):
    # a lamplighter octopus: a teal octopus with a rounded mantle, big gold eyes, and eight curling arms each lit along its
    # length with little warm yellow lights
    skin, light, eye = C('2a9a98'), C('f8e070'), C('f0c040')
    if side:
        for k in range(5):
            y0 = -0.06 + k * 0.05
            pts = path(lambda u, k=k: (0.0 - 0.6 * u, y0 + 0.14 * math.sin(u * 4 + k) * u), 20)
            p.part(tube(pts, taper(20, 0.05, 0.012)), dim(skin, 0.06 * (k % 2)), ol=False, rim=0.0)
            for (x, y) in pts[3::4]: p.dot(x, y, 0.016, light)
        p.part(ell(0.2, -0.04, 0.24, 0.18, -0.25), skin, rim=0.03)
        p.dot(0.1, 0.06, 0.04, eye, ol=OL); p.dot(0.1, 0.06, 0.018, C('1a1a1a'))
    else:
        for k in range(8):
            a = k * math.pi / 4 + 0.2
            pts = path(lambda u, a=a: ((0.16 + 0.5 * u) * math.cos(a + 0.6 * u), (0.16 + 0.5 * u) * math.sin(a + 0.6 * u)), 18)
            p.part(tube(pts, taper(18, 0.05, 0.012)), skin, ol=False, rim=0.0)
            for (x, y) in pts[3::4]: p.dot(x, y, 0.016, light)
        p.part(ell(0, 0, 0.2, 0.22), skin, rim=0.03)
        for s in (-1, 1): p.dot(s * 0.12, 0.12, 0.04, eye, ol=OL); p.dot(s * 0.12, 0.12, 0.018, C('1a1a1a'))
make('Fish_Pit_LamplighterOctopus', lamplighter_octopus)

def lantern_jelly(p, side):
    # a lantern jelly: a tall pink bell like a paper lantern, ribbed down its sides, with a warm golden light inside, a
    # skirt of frilly pink mouth-arms and long fine stinging threads
    bell, rib, light, arm, thread = C('f08ab0'), C('d86a98'), C('ffd890'), C('f8a8c8'), C('f8c8d8')
    if side:
        for i in range(7): p.line(path(lambda u, i=i: (-0.04 - 0.6 * u, -0.24 + i * 0.08 + 0.06 * math.sin(u * 6 + i) * u), 16), thread, 2)
        for y in (-0.06, 0.06): _trail(p, 0.0, y, 0.32, 0.06, 6, y * 20, arm, 0.035, 0.015)
        p.part([(0.0, -0.3), (0.3, -0.26), (0.42, -0.12), (0.44, 0.0), (0.42, 0.12), (0.3, 0.26), (0.0, 0.3), (0.04, 0.0)], bell,
               lambda d, p: [p.line([(0.02, y), (0.42, y * 0.4)], rib, 3, d) for y in (-0.2, -0.1, 0.0, 0.1, 0.2)], rim=0.03)
        p.shine(0.22, 0.0, 0.1, light)
    else:
        for i in range(16):
            a = i * math.pi / 8
            p.line([(0.34 * math.cos(a), 0.34 * math.sin(a)), (0.46 * math.cos(a + 0.2), 0.46 * math.sin(a + 0.2))], thread, 2)
        p.part(ell(0, 0, 0.34, 0.34, bump=lambda t: 1 + 0.04 * math.sin(8 * t)), bell, lambda d, p: [p.line([(0, 0), (0.33 * math.cos(a), 0.33 * math.sin(a))], rib, 3, d) for a in [k * math.pi / 4 for k in range(8)]], rim=0.03)
        p.shine(0, 0, 0.12, light)
make('Fish_Pit_LanternJelly', lantern_jelly)

def frostshell_turtle(p, side):
    # a frostshell turtle: a great sea turtle with a domed shell like old blue ice, its plates traced in white, a pale
    # grey-blue head and long front flippers
    shell, trace, skin, flip = C('6a9ac8'), C('eef6ff'), C('a8b8c4'), C('8a9cac')
    if side:
        p.part([(0.1, 0.06), (-0.04, 0.26), (-0.26, 0.3), (-0.08, 0.1)], flip, rim=0.03)
        p.part(ell(-0.3, 0.12, 0.08, 0.04, 0.3), flip, rim=0.03)
        p.part(ell(0.0, 0.0, 0.42, 0.22, bump=lambda t: 1.0 if math.sin(t) < 0 else 0.55), shell,
               lambda d, p: ([p.line([(x, -0.2), (x + 0.04, 0.08)], trace, 3, d) for x in (-0.26, -0.1, 0.06, 0.22)], p.line([(-0.38, -0.02), (0.38, -0.04)], trace, 3, d)), rim=0.03)
        p.part(ell(0.46, -0.02, 0.1, 0.07), skin, rim=0.03)
        p.dot(0.5, -0.04, 0.016, C('1a1a1a'))
    else:
        for s in (-1, 1):
            p.part([(s * 0.24, 0.14), (s * 0.6, 0.04), (s * 0.62, -0.02), (s * 0.26, 0.02)], flip, rim=0.03)
            p.part(ell(s * 0.22, -0.3, 0.1, 0.05, s * 0.5), flip, rim=0.03)
        p.part(ell(0, 0, 0.3, 0.38), shell, lambda d, p: ([p.line([(-0.28, y), (0.28, y)], trace, 3, d) for y in (-0.16, 0.0, 0.16)], p.line([(0, -0.36), (0, 0.36)], trace, 3, d), [p.line([(x, -0.32), (x, 0.32)], trace, 2, d) for x in (-0.15, 0.15)]), rim=0.03)
        p.part(ell(0, 0.46, 0.08, 0.1), skin, rim=0.03)
        for s in (-1, 1): p.dot(s * 0.05, 0.5, 0.014, C('1a1a1a'))
make('Fish_Pit_FrostshellTurtle', frostshell_turtle, 0.42)

def kelp_seal(p, side):
    # a kelp seal: a sleek gold-brown seal spotted dark, with big dark curious eyes, whiskers, front flippers, and its
    # hind flippers trailing together like a tail
    fur, spot, flip, whisk = C('b8904a'), C('6a4a22'), C('8a6a38'), C('f0e8d0')
    if side:
        p.part([(-0.42, 0.0), (-0.62, -0.1), (-0.6, 0.12)], flip, rim=0.03)
        p.part(ell(-0.04, 0.02, 0.42, 0.15, bump=lambda t: 1.0), fur, lambda d, p: [p.dot(x, y, 0.02, spot, d) for (x, y) in ((-0.3, -0.04), (-0.18, 0.04), (-0.06, -0.06), (0.06, 0.02), (0.16, -0.06), (-0.24, 0.08), (0.0, 0.08))], rim=0.03)
        p.part([(0.12, 0.08), (0.02, 0.24), (0.12, 0.22)], flip, rim=0.03)
        p.part(ell(0.42, -0.04, 0.12, 0.1), fur, rim=0.03)
        p.dot(0.46, -0.07, 0.026, C('1a1410'), ol=OL)
        for dy in (-0.01, 0.02): p.line([(0.52, 0.0), (0.64, dy)], whisk, 2)
    else:
        for s in (-1, 1):
            p.part([(s * 0.1, 0.14), (s * 0.3, 0.02), (s * 0.12, 0.04)], flip, rim=0.03)
            p.part([(0, -0.42), (s * 0.12, -0.62), (s * 0.02, -0.46)], flip, rim=0.03)
        p.part(ell(0, -0.02, 0.15, 0.42), fur, lambda d, p: [p.dot(x, y, 0.02, spot, d) for (x, y) in ((-0.06, -0.3), (0.05, -0.18), (-0.04, -0.06), (0.06, 0.06), (-0.05, 0.16))], rim=0.03)
        p.part(ell(0, 0.42, 0.11, 0.12), fur, rim=0.03)
        for s in (-1, 1): p.dot(s * 0.05, 0.46, 0.024, C('1a1410'), ol=OL)
make('Fish_Pit_KelpSeal', kelp_seal)

def rime_serpent(p, side):
    # a rime serpent: a long frost-white sea serpent banded dark grey, with a pale ragged crest down its neck, a narrow
    # head with red eyes, and its body in waves
    white, band, crest, eye = C('e8eef4'), C('4a5260'), C('c8d8e8'), C('e83a3a')
    spine = path(lambda u: (-0.8 + 1.4 * u, 0.12 * math.sin(u * 9)), 40) if side else path(lambda u: (0.14 * math.sin(u * 9), -0.8 + 1.4 * u), 40)
    rr = [0.02 + 0.06 * math.sin(min(1, u / 0.85) * math.pi * 0.9) for u in [i / 39.0 for i in range(40)]]
    def deco(d, p):
        for i in range(4, 36, 4): 
            (x, y) = spine[i]
            if side: p.line([(x, y - rr[i]), (x - 0.02, y + rr[i])], band, 5, d)
            else: p.line([(x - rr[i], y), (x + rr[i], y - 0.02)], band, 5, d)
    if side:
        for i in range(20, 36, 2):
            (x, y) = spine[i]; p.part([(x - 0.03, y - rr[i] + 0.01), (x - 0.01, y - rr[i] - 0.06), (x + 0.02, y - rr[i] + 0.01)], crest, rim=0.02)
    p.part(tube(spine, rr), white, deco, rim=0.03)
    hx, hy = spine[-1]
    if side:
        p.part(ell(hx + 0.06, hy, 0.1, 0.05), white, rim=0.03); p.dot(hx + 0.08, hy - 0.02, 0.016, eye, ol=OL)
    else:
        p.part(ell(hx, hy + 0.06, 0.05, 0.1), white, rim=0.03)
        for s in (-1, 1): p.dot(hx + s * 0.03, hy + 0.08, 0.014, eye, ol=OL)
make('Fish_Pit_RimeSerpent', rime_serpent)

def amber_ammonite(p, side):
    # an amber ammonite: a tight coiled shell striped in amber and brown, ribbed across, with a soft grey many-armed animal
    # looking out of the opening with one big eye
    shell, stripe, soft, eye = C('e0a040'), C('7a4a1a'), C('a89890'), C('1a1a1a')
    def coil(cx, cy, R):
        def deco(d, p):
            pts = path(lambda u: (cx + R * (1 - 0.85 * u) * math.cos(u * 4 * math.pi), cy + R * (1 - 0.85 * u) * math.sin(u * 4 * math.pi)), 80)
            p.line(pts, stripe, 4, d)
            for k in range(16):
                a = k * math.pi / 8
                p.line([(cx + R * 0.55 * math.cos(a), cy + R * 0.55 * math.sin(a)), (cx + R * 0.98 * math.cos(a), cy + R * 0.98 * math.sin(a))], stripe, 2, d)
        p.part(ell(cx, cy, R, R), shell, deco, rim=0.03)
    if side:
        for k in range(6): _trail(p, 0.36, 0.08 + k * 0.03, -0.24, 0.04, 5, k, soft, 0.02)
        coil(-0.06, 0.0, 0.36)
        p.part(ell(0.32, 0.12, 0.1, 0.1), soft, rim=0.03); p.dot(0.34, 0.08, 0.03, eye, ol=C('e0e0d0'))
    else:
        p.part(ell(0, 0.0, 0.12, 0.38), shell, lambda d, p: [p.line([(-0.11, y), (0.11, y)], stripe, 3, d) for y in (-0.28, -0.16, -0.04, 0.08, 0.2)], rim=0.03)
        p.part(ell(0, 0.42, 0.1, 0.08), soft, rim=0.03)
        for s in (-1, 1): p.dot(s * 0.06, 0.4, 0.022, eye, ol=C('e0e0d0'))
        for k in range(5): p.line([(-0.06 + k * 0.03, 0.48), (-0.08 + k * 0.04, 0.62)], soft, 4)
make('Fish_Pit_AmberAmmonite', amber_ammonite)

def ironclaw_scorpion(p, side):
    # an ironclaw sea scorpion (a eurypterid): a long flat body plated in segments like old rusted iron, two long claws
    # lined with teeth held out in front, a pair of broad paddles, a tail ending in a spike; stub legs
    iron, seam, rust, tooth = C('5a5a5e'), C('2a2a2e'), C('9a5a3a'), C('d8d0c0')
    if side:
        stubs(p, [(-0.06, 0.1), (0.1, 0.1)], [(0.02, 0.09), (0.18, 0.09)], dim(iron, 0.1), (0.03, 0.04))
        p.part(tube([(-0.3, 0.0), (-0.52, -0.04), (-0.7, -0.12)], [0.06, 0.04, 0.02]), iron, rim=0.03)
        p.part([(-0.7, -0.12), (-0.84, -0.2), (-0.72, -0.08)], rust, rim=0.02)
        p.part(ell(0.0, 0.0, 0.34, 0.1), iron, lambda d, p: [p.line([(x, -0.09), (x, 0.09)], seam, 3, d) for x in (-0.24, -0.14, -0.04, 0.06, 0.16)], rim=0.03)
        for x in (-0.2, 0.0): p.dot(x, -0.04, 0.025, rust)
        p.part([(0.2, 0.06), (0.04, 0.2), (-0.14, 0.22), (0.06, 0.1)], iron, rim=0.03)
        for y in (-0.04, 0.04):
            p.part(tube([(0.3, y), (0.5, y - 0.04), (0.7, y - 0.02)], [0.025, 0.022, 0.018]), iron, rim=0.02)
            for k in range(5): p.line([(0.5 + k * 0.04, y - 0.03), (0.51 + k * 0.04, y + 0.01)], tooth, 2)
        p.dot(0.28, -0.06, 0.016, C('d8c040'), ol=OL)
    else:
        stubs(p, [(sx * 0.18, y) for sx in (-1, 1) for y in (0.0, 0.12)], [], dim(iron, 0.1), (0.05, 0.03))
        p.part(tube([(0, -0.3), (0, -0.55), (0, -0.74)], [0.06, 0.04, 0.02]), iron, rim=0.03)
        p.part([(-0.03, -0.74), (0, -0.88), (0.03, -0.74)], rust, rim=0.02)
        for s in (-1, 1):
            p.part([(s * 0.12, -0.08), (s * 0.4, -0.16), (s * 0.42, -0.26), (s * 0.14, -0.18)], iron, rim=0.03)
            p.part(tube([(s * 0.08, 0.3), (s * 0.12, 0.52), (s * 0.08, 0.72)], [0.025, 0.022, 0.018]), iron, rim=0.02)
            for k in range(5): p.line([(s * 0.1, 0.5 + k * 0.04), (s * 0.06, 0.51 + k * 0.04)], tooth, 2)
        p.part(ell(0, 0, 0.16, 0.34), iron, lambda d, p: [p.line([(-0.15, y), (0.15, y)], seam, 3, d) for y in (-0.22, -0.12, -0.02, 0.08, 0.18)], rim=0.03)
        for s in (-1, 1): p.dot(s * 0.08, 0.26, 0.016, C('d8c040'), ol=OL)
make('Fish_Pit_IronclawScorpion', ironclaw_scorpion)

def aurora_longneck(p, side):
    # an aurora longneck (a plesiosaur): a broad body with four long paddle flippers, a long thin neck and a small head,
    # a short tail, dark slate with stripes along its back that glow green and violet
    skin, belly, green, violet, flip = C('3a4a5a'), C('8a9aa8'), C('6af0a0'), C('b07af0'), C('2e3c4a')
    if side:
        p.part([(-0.1, 0.06), (-0.28, 0.26), (-0.4, 0.26), (-0.22, 0.08)], flip, rim=0.03)
        p.part([(0.18, 0.06), (0.04, 0.28), (-0.08, 0.28), (0.06, 0.08)], flip, rim=0.03)
        p.part(tube([(-0.3, 0.0), (-0.5, 0.02), (-0.64, 0.06)], [0.08, 0.04, 0.01]), skin, rim=0.03)
        neck = path(lambda u: (0.24 + 0.46 * u, -0.04 - 0.24 * math.sin(u * 1.6)), 16)
        p.part(tube(neck, taper(16, 0.07, 0.03)), skin, lambda d, p: p.line(neck[2:], green, 3, d), rim=0.03)
        p.part(ell(0.0, 0.0, 0.3, 0.13), skin, lambda d, p: (p.part(ell(0.0, 0.07, 0.26, 0.04), belly, ol=False, rim=0.0), p.line(path(lambda u: (-0.28 + 0.56 * u, -0.08 - 0.03 * math.sin(u * math.pi)), 12), green, 4, d), p.line(path(lambda u: (-0.26 + 0.52 * u, -0.03 - 0.02 * math.sin(u * math.pi)), 12), violet, 3, d)), rim=0.03)
        hx, hy = neck[-1]
        p.part(ell(hx + 0.04, hy, 0.08, 0.04), skin, rim=0.03); p.dot(hx + 0.06, hy - 0.01, 0.012, C('f0f0a0'))
    else:
        for s in (-1, 1):
            p.part([(s * 0.12, 0.14), (s * 0.5, 0.02), (s * 0.52, -0.04), (s * 0.14, 0.04)], flip, rim=0.03)
            p.part([(s * 0.12, -0.14), (s * 0.44, -0.3), (s * 0.44, -0.36), (s * 0.12, -0.22)], flip, rim=0.03)
        p.part(tube([(0, -0.28), (0, -0.5), (0, -0.62)], [0.07, 0.04, 0.01]), skin, rim=0.03)
        p.part(tube([(0, 0.24), (0.02, 0.5), (0, 0.7)], [0.07, 0.05, 0.03]), skin, lambda d, p: p.line([(0, 0.26), (0.01, 0.68)], green, 3, d), rim=0.03)
        p.part(ell(0, 0, 0.18, 0.3), skin, lambda d, p: (p.line([(-0.06, -0.26), (-0.06, 0.26)], green, 4, d), p.line([(0.06, -0.26), (0.06, 0.26)], violet, 4, d)), rim=0.03)
        p.part(ell(0, 0.76, 0.04, 0.07), skin, rim=0.03)
make('Fish_Pit_AuroraLongneck', aurora_longneck, 0.42)

def moon_cuttle(p, side):
    # a moon cuttlefish: an oval silver-violet body edged all round with a thin rippling frilled fin, dark bands passing
    # over it, a W-shaped eye, and short arms and two long hunting tentacles in front
    skin, band, frill, arm = C('b8a8d8'), C('6a5a8a'), C('d8d0f0'), C('a898c8')
    if side:
        for k in range(4): p.part(tube(path(lambda u, k=k: (0.3 + 0.2 * u, 0.0 + (k - 1.5) * 0.03 + 0.02 * math.sin(u * 5)), 10), taper(10, 0.03, 0.01)), arm, ol=False, rim=0.0)
        p.part(ell(-0.04, 0.0, 0.38, 0.17), frill, rim=0.02)
        p.part(ell(-0.04, 0.0, 0.34, 0.13), skin, lambda d, p: [p.line([(x, -0.12), (x - 0.04, 0.12)], band, 5, d) for x in (-0.28, -0.16, -0.04, 0.08)], rim=0.03)
        p.dot(0.22, -0.04, 0.035, C('f0f0f8'), ol=OL); p.line([(0.2, -0.05), (0.22, -0.03), (0.24, -0.05)], C('1a1a1a'), 3)
    else:
        for k in range(6):
            x = -0.08 + k * 0.032
            p.part(tube([(x, 0.3), (x * 1.3, 0.48)], [0.025, 0.01]), arm, ol=False, rim=0.0)
        p.part(ell(0, 0, 0.2, 0.36), frill, rim=0.02)
        p.part(ell(0, 0, 0.16, 0.32), skin, lambda d, p: [p.line([(-0.15, y), (0.15, y - 0.04)], band, 5, d) for y in (-0.22, -0.1, 0.02, 0.14)], rim=0.03)
        for s in (-1, 1): p.dot(s * 0.13, 0.24, 0.03, C('f0f0f8'), ol=OL)
make('Fish_Pit_MoonCuttle', moon_cuttle)

def kelp_dragon(p, side):
    # a kelp dragon (a leafy sea dragon): a golden sea-horse-like body held level, a long tube snout, and leaf-shaped fronds
    # of gold and olive branching off it everywhere, so it looks like a drifting piece of kelp
    gold, leaf, leaf2, stripe = C('d8a840'), C('8aa040'), C('c8b850'), C('8a6a2a')
    spine = path(lambda u: (-0.6 + 1.2 * u, 0.08 * math.sin(u * 4) - 0.1 * u), 30)
    rr = [0.02 + 0.06 * math.sin(u * math.pi) ** 0.6 for u in [i / 29.0 for i in range(30)]]
    if not side: spine = [(y * 0.5, x) for (x, y) in spine]
    for i in range(3, 27, 4):
        x, y = spine[i]
        for sg in (-1, 1):
            dx, dy = (0.0, sg * 0.2) if side else (sg * 0.2, 0.0)
            p.line([(x, y), (x + dx, y + dy)], gold, 5)
            for (f, sz) in ((0.5, 0.08), (1.0, 0.11)):
                p.part(ell(x + dx * f + (0.03 if side else 0.0), y + dy * f + (0.0 if side else 0.03), sz, sz * 0.5, (1.2 if side else 0.3) * sg), leaf if (i // 4 + int(f)) % 2 else leaf2, rim=0.03)
    p.part(tube(spine, rr), gold, lambda d, p: [p.line([spine[i], spine[i + 1]], stripe, 2, d) for i in range(2, 27, 3)], rim=0.03)
    hx, hy = spine[-1]
    if side:
        p.part(tube([(hx, hy), (hx + 0.24, hy + 0.04)], [0.03, 0.012]), gold, rim=0.02)
        p.dot(hx - 0.01, hy - 0.01, 0.016, C('1a1a1a'))
    else:
        p.part(tube([(hx, hy), (hx, hy + 0.24)], [0.03, 0.012]), gold, rim=0.02)
make('Fish_Pit_KelpDragon', kelp_dragon)

def frost_krill(p, side):
    # a frost krill: a little pink shrimp-like krill, segmented, with big black eyes, long feelers, a fringe of feathery
    # swimming legs below, and a row of blue lights along its back
    shell, seg, light, feel = C('f0a0a8'), C('d07a84'), C('6ad8ff'), C('f8c8d0')
    if side:
        for k in range(6): p.line([(0.1 - k * 0.07, 0.06), (0.08 - k * 0.07, 0.14)], feel, 3)
        p.part(tube(path(lambda u: (-0.5 + 0.9 * u, 0.06 * math.sin(u * math.pi) - 0.04 * u), 20), taper(20, 0.03, 0.08, 0.5)), shell,
               lambda d, p: [p.line([(x, -0.06), (x - 0.01, 0.06)], seg, 2, d) for x in (-0.3, -0.2, -0.1, 0.0, 0.1)], rim=0.03)
        p.part([(-0.5, 0.0), (-0.62, -0.06), (-0.6, 0.06)], shell, rim=0.02)
        for x in (-0.3, -0.18, -0.06, 0.06, 0.18): p.shine(x, -0.04, 0.02, light)
        p.dot(0.36, -0.04, 0.03, C('101010'))
        for dy in (-0.04, 0.0): p.line([(0.4, -0.02), (0.7, -0.14 + dy * 3)], feel, 2)
    else:
        for k in range(6):
            for s in (-1, 1): p.line([(s * 0.05, 0.1 - k * 0.07), (s * 0.12, 0.08 - k * 0.07)], feel, 3)
        p.part(tube([(0, -0.5), (0, 0.0), (0, 0.38)], [0.03, 0.07, 0.07]), shell, lambda d, p: [p.line([(-0.06, y), (0.06, y)], seg, 2, d) for y in (-0.3, -0.2, -0.1, 0.0, 0.1)], rim=0.03)
        for y in (-0.3, -0.18, -0.06, 0.06, 0.18): p.shine(0, y, 0.02, light)
        for s in (-1, 1): p.dot(s * 0.06, 0.36, 0.028, C('101010')); p.line([(s * 0.02, 0.42), (s * 0.12, 0.72)], feel, 2)
make('Fish_Pit_FrostKrill', frost_krill)

def aurora_starfish(p, side):
    # an aurora starfish: a dark green five-armed starfish, its arms broad at the base and tapering, dotted all over with
    # little glowing green lights
    skin, edge, glow = C('2a5a3a'), C('1a3a26'), C('7affa8')
    if side:
        p.part([(-0.46, 0.06), (-0.3, -0.06), (0.0, -0.1), (0.3, -0.06), (0.46, 0.06), (0.0, 0.08)], skin, lambda d, p: [p.dot(x, -0.02, 0.016, glow, d) for x in (-0.3, -0.18, -0.06, 0.06, 0.18, 0.3)], rim=0.03)
        for x in (-0.3, -0.06, 0.18): p.shine(x, -0.02, 0.025, glow)
    else:
        pts = []
        for k in range(10):
            a = -math.pi / 2 + k * math.pi / 5
            r = 0.46 if k % 2 == 0 else 0.16
            pts.append((r * math.cos(a), -r * math.sin(a)))
        pts2 = []
        for i in range(10):
            a, b = pts[i], pts[(i + 1) % 10]
            for t in (0.0, 0.5): pts2.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
        def deco(d, p):
            for k in range(5):
                a = -math.pi / 2 + k * 2 * math.pi / 5
                for rr in (0.1, 0.2, 0.3, 0.38): p.dot(rr * math.cos(a), -rr * math.sin(a), 0.018, glow, d)
        p.part(pts2, skin, deco, rim=0.03)
        for k in range(5):
            a = -math.pi / 2 + k * 2 * math.pi / 5
            p.shine(0.3 * math.cos(a), -0.3 * math.sin(a), 0.03, glow)
make('Fish_Pit_AuroraStar', aurora_starfish)

# ------------------------------------------------------------------ art overhaul, art-only round 7 (9 Dec): the first of each kind
def _octopus(p, side, skin, mantle=(0.24, 0.18), reach=0.6, curl=0.6, w=0.05, arm_deco=None, mantle_deco=None, eye=None, arm_col=None, rim=0.03):
    # an octopus: from the side its mantle leads up and forward and its arms trail behind; from above the arms spread in
    # a ring. arm_deco(pts) draws on each arm (lights, suckers); eye=(col, r)
    ac = arm_col or skin
    if side:
        for k in range(5):
            y0 = -0.06 + k * 0.05
            pts = path(lambda u, k=k: (0.0 - reach * u, y0 + 0.14 * math.sin(u * 4 + k) * u), 20)
            p.part(tube(pts, taper(20, w, w * 0.25)), dim(ac, 0.06 * (k % 2)), ol=False, rim=0.0)
            if arm_deco: arm_deco(pts)
        p.part(ell(0.2, -0.04, mantle[0], mantle[1], -0.25), skin, mantle_deco, rim=rim)
        if eye: p.dot(0.1, 0.06, eye[1], eye[0], ol=OL); p.dot(0.1, 0.06, eye[1] * 0.45, C('1a1a1a'))
    else:
        for k in range(8):
            a = k * math.pi / 4 + 0.2
            pts = path(lambda u, a=a: ((0.16 + reach * 0.85 * u) * math.cos(a + curl * u), (0.16 + reach * 0.85 * u) * math.sin(a + curl * u)), 18)
            p.part(tube(pts, taper(18, w, w * 0.25)), ac, ol=False, rim=0.0)
            if arm_deco: arm_deco(pts)
        p.part(ell(0, 0, mantle[1] + 0.02, mantle[0] - 0.02), skin, mantle_deco, rim=rim)
        if eye:
            for s in (-1, 1): p.dot(s * 0.12, 0.12, eye[1], eye[0], ol=OL); p.dot(s * 0.12, 0.12, eye[1] * 0.45, C('1a1a1a'))

def lava_newt(p, side):
    # a lava newt: a long black newt as long as a dog, its skin cracked all over with glowing orange, a flattened tail with
    # a crest, frilly red feathery gills fanning from either side of its head; stub legs
    skin, crack, gill = C('1e1a1a'), C('f8801e'), C('e83a2a')
    def cracks(d, p, pts):
        import random
        r = random.Random(163)
        for i in range(20):
            x, y = r.choice(pts); dx, dy = r.uniform(-0.05, 0.05), r.uniform(-0.04, 0.04)
            p.line([(x * 0.85, y * 0.6), (x * 0.85 + dx, y * 0.6 + dy), (x * 0.85 + dx * 1.6, y * 0.6 - dy * 0.5)], crack, 3, d)
    if side:
        stubs(p, [(-0.1, 0.1), (0.22, 0.1)], [(-0.05, 0.09), (0.27, 0.09)], skin, (0.035, 0.05))
        tail = path(lambda u: (-0.2 - 0.6 * u, 0.02 - 0.05 * math.sin(u * 3)), 16)
        p.part(tube(tail, taper(16, 0.08, 0.02)), skin, lambda d, p: cracks(d, p, [(x / 0.85, y / 0.6) for (x, y) in tail]), rim=0.03)
        body = ell(0.06, 0.0, 0.3, 0.09)
        p.part(body, skin, lambda d, p: cracks(d, p, body), rim=0.03)
        for k in range(3): p.part(tube([(0.36, -0.04), (0.32 - k * 0.04, -0.16 - k * 0.02)], [0.02, 0.012]), gill, ol=False, rim=0.0)
        p.part(ell(0.42, -0.01, 0.1, 0.07), skin, rim=0.03)
        p.dot(0.46, -0.04, 0.016, crack, ol=OL)
    else:
        stubs(p, [(sx * 0.14, y) for sx in (-1, 1) for y in (-0.16, 0.18)], [], skin, (0.06, 0.035))
        p.part(tube([(0, -0.24), (0.03, -0.5), (0, -0.82)], [0.07, 0.05, 0.015]), skin, lambda d, p: cracks(d, p, [(0, -0.3 / 0.6), (0, -0.6 / 0.6)]), rim=0.03)
        body = ell(0, 0.04, 0.11, 0.3)
        p.part(body, skin, lambda d, p: cracks(d, p, [(x / 0.85, y / 0.6) for (x, y) in body]), rim=0.03)
        for s in (-1, 1):
            for k in range(3): p.part(tube([(s * 0.08, 0.34), (s * (0.2 + k * 0.03), 0.38 - k * 0.06)], [0.02, 0.012]), gill, ol=False, rim=0.0)
        p.part(ell(0, 0.4, 0.1, 0.1), skin, rim=0.03)
        for s in (-1, 1): p.dot(s * 0.06, 0.44, 0.016, crack, ol=OL)
make('Fish_Pit_LavaNewt', lava_newt)

def tar_beetle(p, side):
    # a tar diving beetle: a smooth glossy blue-black oval beetle with a pale yellow rim round its wing cases, and two long
    # flat hairy oar-legs at the back it rows with; the rest of its legs stubs
    shell, rim_, oar, hair, hi = C('1a2030'), C('d8c060'), C('2a3040'), C('8a90a0'), C('6a80b0')
    if side:
        stubs(p, [(0.1, 0.12), (0.22, 0.12)], [(0.16, 0.11)], shell, (0.025, 0.035))
        p.part(tube([(-0.12, 0.1), (-0.36, 0.2), (-0.5, 0.18)], [0.02, 0.03, 0.02]), oar, lambda d, p: [p.line([(x, 0.2), (x - 0.02, 0.26)], hair, 2, d) for x in (-0.3, -0.36, -0.42, -0.48)], rim=0.02)
        p.part(ell(0.0, 0.0, 0.34, 0.14, bump=lambda t: 1.0 if math.sin(t) < 0 else 0.6), shell, lambda d, p: (p.line([(-0.32, 0.03), (0.3, 0.03)], rim_, 3, d), p.line([(-0.2, -0.1), (0.1, -0.12)], hi, 4, d)), rim=0.03)
        p.part(ell(0.36, 0.02, 0.07, 0.06), shell, rim=0.03)
        p.dot(0.38, 0.0, 0.014, C('4a4030'))
    else:
        stubs(p, [(sx * 0.2, y) for sx in (-1, 1) for y in (0.16, 0.28)], [], shell, (0.05, 0.025))
        for s in (-1, 1):
            p.part(tube([(s * 0.16, -0.06), (s * 0.4, -0.2), (s * 0.52, -0.34)], [0.02, 0.035, 0.025]), oar, lambda d, p, s=s: [p.line([(s * x, -0.2 - (x - 0.4) * 0.9), (s * (x + 0.05), -0.24 - (x - 0.4) * 0.9)], hair, 2, d) for x in (0.36, 0.42, 0.48)], rim=0.02)
        p.part(ell(0, -0.04, 0.2, 0.34), shell, lambda d, p: (p.line([(0, -0.36), (0, 0.22)], C('0e1018'), 3, d), p.line([(-0.1, -0.2), (-0.12, 0.1)], hi, 5, d)), rim=0.03)
        p.line(path(lambda u: (0.2 * math.cos(u * 2 * math.pi), -0.04 + 0.34 * math.sin(u * 2 * math.pi)), 40), rim_, 3)
        p.part(ell(0, 0.34, 0.1, 0.07), shell, rim=0.03)
make('Fish_Pit_TarBeetle', tar_beetle)

def tar_crocodile(p, side):
    # a tar crocodile (a sea crocodile of long ago, a metriorhynchid): a sleek pitch-black crocodile with long narrow toothed
    # jaws, four paddle flippers instead of legs, and a shark-like fin at the end of its tail; tar drips glossy on its back
    skin, belly, gloss, tooth = C('1e1c1a'), C('4a4238'), C('5a5a68'), C('e8e0d0')
    if side:
        p.part([(-0.62, 0.0), (-0.84, -0.18), (-0.78, 0.02), (-0.84, 0.16)], skin, rim=0.03)
        p.part(tube([(-0.62, 0.0), (-0.3, 0.0)], [0.02, 0.08]), skin, rim=0.03)
        for (x, y) in ((-0.2, 0.08), (0.14, 0.08)): p.part([(x, y), (x - 0.16, y + 0.12), (x - 0.22, y + 0.1), (x - 0.06, y)], skin, rim=0.03)
        p.part(ell(-0.04, 0.0, 0.32, 0.1), skin, lambda d, p: (p.part(ell(-0.04, 0.06, 0.28, 0.035), belly, ol=False, rim=0.0), p.line([(-0.3, -0.07), (0.2, -0.08)], gloss, 3, d)), rim=0.03)
        p.part([(0.24, -0.06), (0.72, -0.02), (0.74, 0.02), (0.24, 0.06)], skin, rim=0.03)
        for k in range(8): p.line([(0.34 + k * 0.05, 0.01), (0.345 + k * 0.05, 0.04)], tooth, 2)
        p.dot(0.32, -0.06, 0.02, C('d8b040'), ol=OL)
    else:
        p.part([(0, -0.62), (-0.16, -0.82), (0, -0.76), (0.16, -0.82)], skin, rim=0.03)
        p.part(tube([(0, -0.62), (0, -0.3)], [0.02, 0.08]), skin, rim=0.03)
        for s in (-1, 1):
            for y in (-0.16, 0.14): p.part([(s * 0.08, y), (s * 0.3, y - 0.1), (s * 0.32, y - 0.14), (s * 0.08, y - 0.06)], skin, rim=0.03)
        p.part(ell(0, -0.02, 0.11, 0.32), skin, lambda d, p: p.line([(0, -0.3), (0, 0.26)], gloss, 3, d), rim=0.03)
        p.part([(-0.05, 0.28), (-0.025, 0.74), (0.025, 0.74), (0.05, 0.28)], skin, rim=0.03)
        for s in (-1, 1): p.dot(s * 0.05, 0.3, 0.02, C('d8b040'), ol=OL)
make('Fish_Pit_TarCroc', tar_crocodile)

def glass_octopus(p, side):
    # a glass octopus: an octopus so clear it is barely there, only its outline faintly blue-white, its two silver eyes
    # and a small dark spindle of gut showing inside the mantle
    skin, eye, gut = C('d4e6f2'), C('e8eef4'), C('5a4a5a')
    _octopus(p, side, skin, mantle=(0.24, 0.16), reach=0.6, w=0.04, eye=(eye, 0.04),
             mantle_deco=lambda d, p: p.part(ell(0.24 if side else 0.0, -0.04 if side else -0.02, 0.07, 0.03, -0.25) if side else ell(0, -0.02, 0.03, 0.07), gut, ol=False, rim=0.0))
make('Fish_Pit_GlassOctopus', glass_octopus)

def krakenling(p, side):
    # a krakenling: a small red octopus, knobbly, with pale suckers along its arms and big gold eyes, exactly like a very
    # small kraken (everyone hopes it is not)
    skin, sucker, eye = C('c8322a'), C('f8c8b0'), C('f0c040')
    def suckers(pts):
        for (x, y) in pts[2:16:3]: p.dot(x, y, 0.012, sucker)
    _octopus(p, side, skin, mantle=(0.2, 0.15), reach=0.48, w=0.04, eye=(eye, 0.04), arm_deco=suckers,
             mantle_deco=lambda d, p: [p.dot(x, y, 0.018, dim(skin, 0.25), d) for (x, y) in ((0.18, -0.12), (0.26, -0.06), (0.12, -0.04))] if side else [p.dot(x, y, 0.018, dim(skin, 0.25), d) for (x, y) in ((-0.06, -0.1), (0.06, -0.04), (0.0, 0.06))])
make('Fish_Pit_Krakenling', krakenling)

def kraken(p, side):
    # the kraken: an octopus bigger than a boat, dark red, heavy-mantled, with rows of gold lights along every arm and a
    # huge cold gold eye
    skin, light, eye = C('6a1418'), C('f8c040'), C('f0b020')
    def lights(pts):
        for (x, y) in pts[2:17:2]: p.dot(x, y, 0.016, light)
    _octopus(p, side, skin, mantle=(0.3, 0.22), reach=0.62, w=0.07, eye=(eye, 0.06), arm_deco=lights,
             mantle_deco=lambda d, p: [p.line([(x, -0.18), (x + 0.02, 0.1)], dim(skin, 0.3), 3, d) for x in (0.12, 0.22, 0.32)] if side else None)
make('Fish_Pit_Kraken', kraken, 0.36)

def trilobite(p, side):
    # a trilobite: an oval ridged brown shell in three lobes running head to tail, a half-moon head shield with crescent
    # eyes and long cheek spines sweeping back, and a fringed tail plate
    shell, ridge, eye, spine = C('8a6a4a'), C('5a4430'), C('2a2a30'), C('7a5a3a')
    if side:
        p.part(ell(0.0, 0.04, 0.42, 0.12, bump=lambda t: 1.0 if math.sin(t) < 0 else 0.35), shell, lambda d, p: [p.line([(x, -0.06), (x, 0.06)], ridge, 3, d) for x in (-0.3, -0.22, -0.14, -0.06, 0.02, 0.1, 0.18)], rim=0.03)
        p.part([(0.28, 0.06), (0.0, 0.08), (-0.3, 0.1), (0.0, 0.1)], spine, rim=0.02)
        p.part(ell(0.3, -0.02, 0.04, 0.05), eye, rim=0.02)
    else:
        for s in (-1, 1): p.part([(s * 0.22, 0.24), (s * 0.3, -0.06), (s * 0.24, 0.2)], spine, rim=0.02)
        def deco(d, p):
            for x in (-0.08, 0.08): p.line([(x, -0.36), (x, 0.18)], ridge, 3, d)
            for y in [-0.3 + k * 0.06 for k in range(9)]: p.line([(-0.2, y), (0.2, y)], ridge, 2, d)
        p.part(ell(0, -0.06, 0.22, 0.34), shell, deco, rim=0.03)
        p.part(ell(0, 0.26, 0.24, 0.13, a0=0.0, a1=math.pi) + [(-0.24, 0.26)], shell, lambda d, p: p.line([(0, 0.26), (0, 0.36)], ridge, 3, d), rim=0.03)
        for s in (-1, 1): p.part(ell(s * 0.1, 0.3, 0.035, 0.02, s * 0.5), eye, rim=0.02)
make('Fish_Pit_Trilobite', trilobite)

def mimic_octopus(p, side):
    # a mimic octopus: a slender sand-coloured octopus banded in brown and white along its long thin arms, here spread
    # out flat like a lionfish's fins, with its eyes up on little stalks
    skin, band, eye = C('d8c09a'), C('6a4a2a'), C('2a2a2a')
    def bands(pts):
        for i in range(2, len(pts) - 2, 3): p.dot(pts[i][0], pts[i][1], 0.022, band)
    _octopus(p, side, skin, mantle=(0.18, 0.12), reach=0.72, curl=0.15, w=0.035, eye=(C('e8d8b8'), 0.03), arm_deco=bands,
             mantle_deco=lambda d, p: [p.dot(x, y, 0.02, band, d) for (x, y) in ((0.16, -0.1), (0.24, -0.02), (0.1, 0.0))] if side else [p.dot(x, y, 0.02, band, d) for (x, y) in ((-0.05, -0.08), (0.05, 0.0), (0.0, 0.08))])
make('Fish_Pit_MimicOctopus', mimic_octopus)

def ocean_sunfish(p, side):
    # an ocean sunfish (a mola): a huge flat grey disc of a fish that is all head and no tail, with a tall fin above and
    # below like two blades, a short scalloped clavus where the tail should be, a small mouth and a small eye
    skin, belly, fin, clav = C('8a949c'), C('c8ccd0'), C('6a747c'), C('7a848c')
    if side:
        p.part([(0.06, -0.24), (-0.06, -0.62), (-0.2, -0.62), (-0.18, -0.24)], fin, rim=0.03)
        p.part([(0.06, 0.24), (-0.06, 0.62), (-0.2, 0.62), (-0.18, 0.24)], fin, rim=0.03)
        p.part(ell(-0.36, 0.0, 0.08, 0.3, bump=lambda t: 1 + 0.08 * math.sin(10 * t)), clav, rim=0.03)
        p.part(ell(0.0, 0.0, 0.42, 0.36), skin, lambda d, p: (p.part(ell(0.04, 0.12, 0.34, 0.18), belly, ol=False, rim=0.0), [p.dot(x, y, 0.018, C('a8b0b8'), d) for (x, y) in ((-0.2, -0.1), (-0.1, -0.2), (0.0, -0.1), (0.1, -0.22))]), rim=0.03)
        p.dot(0.32, -0.04, 0.03, C('1a1a1a'), ol=OL)
        p.dot(0.41, 0.04, 0.02, C('3a2a2a'))
        p.part(ell(0.18, 0.04, 0.05, 0.03, 0.4), fin, rim=0.02)
    else:
        p.part(ell(0, -0.34, 0.08, 0.06), clav, rim=0.03)
        p.part(ell(0, 0.0, 0.1, 0.38), skin, rim=0.03)
        for s in (-1, 1): p.part(ell(s * 0.12, 0.1, 0.05, 0.03, s * 0.4), fin, rim=0.02); p.dot(s * 0.07, 0.28, 0.022, C('1a1a1a'), ol=OL)
make('Fish_Pit_Mola', ocean_sunfish, 0.42)

def anomalocaris(p, side):
    # anomalocaris: a long red segmented body edged with rippling swimming flaps down both sides, a fan tail of long
    # blades, big stalked eyes, and two spiked curling grasping arms in front of a round toothed mouth
    skin, flap, spike, eye = C('c84a3a'), C('e8806a'), C('f0d0b0'), C('1a1a1a')
    def arm(pts):
        p.part(tube(pts, taper(len(pts), 0.03, 0.018)), skin, rim=0.02)
        for (x, y) in pts[1::2]: p.line([(x, y), (x + 0.0, y + 0.05)], spike, 3)
    if side:
        for k in range(3): p.part([(-0.4, 0.0), (-0.62, -0.12 + k * 0.1), (-0.58, -0.06 + k * 0.1)], flap, rim=0.02)
        for i in range(9): p.part(ell(-0.32 + i * 0.075, 0.07, 0.045, 0.03, 0.4), flap, rim=0.02)
        p.part(ell(0.0, 0.0, 0.42, 0.08), skin, lambda d, p: [p.line([(x, -0.07), (x, 0.07)], dim(skin, 0.25), 2, d) for x in [-0.32 + k * 0.075 for k in range(9)]], rim=0.03)
        p.part(tube([(0.3, -0.04), (0.38, -0.12)], [0.012, 0.012]), skin, rim=0.02); p.dot(0.39, -0.13, 0.03, eye, ol=C('e0e0d0'))
        arm(path(lambda u: (0.42 + 0.18 * math.sin(u * 2.2), 0.04 + 0.16 * (1 - math.cos(u * 2.2))), 10))
    else:
        for k in range(3): p.part([(0.0, -0.4), (-0.12 + k * 0.12, -0.64), (-0.06 + k * 0.12, -0.6)], flap, rim=0.02)
        for s in (-1, 1):
            for i in range(9): p.part(ell(s * 0.13, -0.32 + i * 0.075, 0.07, 0.035, s * 0.3), flap, rim=0.02)
        p.part(ell(0, 0, 0.09, 0.42), skin, lambda d, p: [p.line([(-0.08, y), (0.08, y)], dim(skin, 0.25), 2, d) for y in [-0.32 + k * 0.075 for k in range(9)]], rim=0.03)
        for s in (-1, 1):
            p.part(tube([(s * 0.06, 0.32), (s * 0.18, 0.38)], [0.012, 0.012]), skin, rim=0.02); p.dot(s * 0.19, 0.39, 0.03, eye, ol=C('e0e0d0'))
            arm(path(lambda u, s=s: (s * (0.04 + 0.12 * math.sin(u * 2.2)), 0.42 + 0.14 * (1 - math.cos(u * 2.2))), 10))
make('Fish_Pit_Anomalocaris', anomalocaris)

def chain_siphon(p, side):
    # a chain siphon (a siphonophore): hundreds of little clear bells strung along one long thread, each with a violet
    # light at its heart and short stinging threads hanging from it
    thread, bell, light, sting = C('d8c8e8'), C('dce8f4'), C('a870f0'), C('c8b8e0')
    spine = path(lambda u: (-0.82 + 1.64 * u, 0.1 * math.sin(u * 7)), 40) if side else path(lambda u: (0.1 * math.sin(u * 7), -0.82 + 1.64 * u), 40)
    p.line(spine, thread, 3)
    for i in range(2, 40, 3):
        x, y = spine[i]
        if side:
            for dy in (0.04, 0.07): p.line([(x, y + 0.03), (x - 0.02, y + 0.1 + dy)], sting, 1)
        else:
            for dx in (0.04, 0.07): p.line([(x + 0.03, y), (x + 0.1 + dx, y - 0.02)], sting, 1)
        p.part(ell(x, y, 0.035, 0.035), bell, rim=0.02)
        p.dot(x, y, 0.014, light)
    x, y = spine[-1]
    p.part(ell(x, y, 0.06, 0.05), bell, rim=0.02); p.shine(x, y, 0.03, light)
make('Fish_Pit_ChainSiphon', chain_siphon)

def sea_pig(p, side):
    # a sea pig: a plump translucent-pink sea cucumber the size of a loaf, with soft fleshy horns waving on its back, a
    # ring of little feeding tentacles at its front, and fat little tube-feet stubs below
    skin, horn, tent = C('f0a0b0'), C('f8c0cc'), C('e88098')
    if side:
        stubs(p, [(-0.24, 0.16), (-0.08, 0.17), (0.08, 0.17), (0.24, 0.16)], [(-0.16, 0.15), (0.0, 0.15), (0.16, 0.15)], dim(skin, 0.06), (0.03, 0.045))
        for (x, a) in ((0.06, 0.2), (0.14, -0.1), (0.22, 0.3)): p.part(tube([(x, -0.1), (x + 0.04 * math.sin(a * 5), -0.24), (x + 0.06, -0.3)], [0.04, 0.03, 0.02]), horn, ol=False, rim=0.0)
        p.part(ell(0.0, 0.02, 0.36, 0.15, bump=lambda t: 1.0 if math.sin(t) < 0 else 0.85), skin, lambda d, p: p.part(ell(-0.04, -0.04, 0.22, 0.05), lit(skin, 0.15), ol=False, rim=0.0), rim=0.03)
        for k in range(4): p.dot(0.38, -0.03 + k * 0.03, 0.02, tent)
    else:
        stubs(p, [(sx * 0.17, y) for sx in (-1, 1) for y in (-0.22, -0.07, 0.08, 0.22)], [], dim(skin, 0.06), (0.06, 0.045))
        p.part(ell(0, 0, 0.16, 0.36), skin, rim=0.03)
        for (x, y) in ((-0.06, 0.16), (0.06, 0.08), (0.0, 0.0), (-0.05, -0.08)): p.part(ell(x, y, 0.035, 0.035), horn, rim=0.02)
        for k in range(6):
            a = math.pi * 0.2 + k * math.pi * 0.12
            p.dot(0.1 * math.cos(a), 0.36 + 0.06 * math.sin(a), 0.022, tent)
make('Fish_Pit_SeaPig', sea_pig)

def sea_angel(p, side):
    # a sea angel: a tiny clear creature like a candle flame, pointed at the tail and round at the head, with two clear
    # wings it beats to fly through the water and a glowing orange heart showing through it
    body, wing, heart, edge = C('dceef8'), C('c8e0f0'), C('f88a2a'), C('a8c8e0')
    if side:
        p.part([(0.0, -0.06), (-0.04, -0.36), (0.12, -0.3), (0.06, -0.06)], wing, lambda d, p: p.line([(0.02, -0.08), (0.04, -0.3)], edge, 2, d), rim=0.02)
        p.part(ell(-0.04, 0.0, 0.32, 0.1, bump=lambda t: 1.0) if False else [(0.28, 0.0), (0.22, -0.08), (0.1, -0.1), (-0.1, -0.06), (-0.36, 0.0), (-0.1, 0.06), (0.1, 0.1), (0.22, 0.08)], body, rim=0.03)
        p.shine(0.06, 0.0, 0.05, heart); p.dot(0.06, 0.0, 0.025, heart)
        p.part([(0.0, 0.06), (-0.04, 0.32), (0.12, 0.28), (0.06, 0.06)], wing, rim=0.02)
    else:
        for s in (-1, 1): p.part([(s * 0.06, 0.06), (s * 0.4, 0.16), (s * 0.36, -0.04), (s * 0.06, -0.02)], wing, lambda d, p, s=s: p.line([(s * 0.08, 0.02), (s * 0.36, 0.08)], edge, 2, d), rim=0.02)
        p.part([(0.0, 0.3), (-0.08, 0.22), (-0.1, 0.08), (-0.06, -0.12), (0.0, -0.38), (0.06, -0.12), (0.1, 0.08), (0.08, 0.22)], body, rim=0.03)
        p.shine(0, 0.06, 0.05, heart); p.dot(0, 0.06, 0.025, heart)
make('Fish_Pit_SeaAngel', sea_angel)

def dust_bear(p, side):
    # a dust bear: a giant tardigrade, a plump pale segmented barrel the size of a sheep with a round sucking mouth at the
    # front and eight stubby clawed legs, four pairs, in a row underneath; wrinkled and soft
    skin, fold, claw, mouth = C('e0d4c0'), C('b8a890'), C('6a5a48'), C('8a6a5a')
    if side:
        stubs(p, [(-0.3, 0.16), (-0.1, 0.18), (0.1, 0.18), (0.28, 0.16)], [(-0.22, 0.15), (-0.02, 0.16), (0.18, 0.16), (0.34, 0.14)], skin, (0.045, 0.06))
        for x in (-0.3, -0.1, 0.1, 0.28): p.line([(x - 0.02, 0.24), (x + 0.03, 0.26)], claw, 3)
        p.part(ell(0.0, 0.0, 0.42, 0.18), skin, lambda d, p: [p.line(path(lambda u, x=x: (x + 0.02 * math.sin(u * 3), -0.17 + 0.34 * u), 8), fold, 3, d) for x in (-0.26, -0.12, 0.02, 0.16, 0.3)], rim=0.03)
        p.part(ell(0.42, 0.02, 0.06, 0.06), skin, lambda d, p: p.dot(0.45, 0.02, 0.025, mouth, d), rim=0.03)
        p.dot(0.34, -0.06, 0.012, C('3a2a2a'))
    else:
        stubs(p, [(sx * 0.2, y) for sx in (-1, 1) for y in (-0.26, -0.09, 0.08, 0.24)], [], skin, (0.05, 0.04))
        p.part(ell(0, 0, 0.2, 0.42), skin, lambda d, p: [p.line([(-0.19, y), (0.19, y)], fold, 3, d) for y in (-0.26, -0.12, 0.02, 0.16, 0.3)], rim=0.03)
        p.part(ell(0, 0.44, 0.07, 0.05), skin, lambda d, p: p.dot(0, 0.46, 0.025, mouth, d), rim=0.03)
make('Fish_Pit_DustBear', dust_bear)

# ------------------------------------------------------------------ art overhaul, art-only round 9 (9 Dec): the last of the first of each kind
def _hairs(p, pts, col, L, w=2, up=True):
    # a fringe of short hairs along a line of points
    for i, (x, y) in enumerate(pts): p.line([(x, y), (x + 0.012 * ((i % 3) - 1), y + (-L if up else L))], col, w)

def yeti_crab(p, side):
    # a yeti crab: a blind white crab whose two long front arms are thick with pale yellow hair, where it farms the
    # bacteria it eats; stub legs
    shell, arm, hair = C('eeeae0'), C('e0dccc'), C('e8d48a')
    if side:
        stubs(p, [(-0.2, 0.15), (-0.04, 0.17), (0.12, 0.16)], [(-0.12, 0.14), (0.04, 0.15)], dim(shell, 0.08), (0.035, 0.05))
        arm_pts = path(lambda u: (0.2 + 0.5 * u, 0.04 - 0.12 * math.sin(u * 2.4)), 14)
        p.part(tube(arm_pts, taper(14, 0.045, 0.03)), arm, ol=False, rim=0.0)
        _hairs(p, arm_pts[2:], hair, 0.07); _hairs(p, arm_pts[2:], hair, 0.06, up=False)
        p.part(ell(-0.02, 0.02, 0.3, 0.15, bump=lambda t: 1.0 if math.sin(t) < 0 else 0.7), shell, lambda d, p: p.line([(-0.26, -0.02), (0.22, -0.04)], C('d0ccc0'), 2, d), rim=0.03)
    else:
        stubs(p, [(sx * 0.26, y) for sx in (-1, 1) for y in (-0.16, -0.04, 0.08)], [], dim(shell, 0.08), (0.06, 0.035))
        for s in (-1, 1):
            arm_pts = path(lambda u, s=s: (s * (0.12 + 0.3 * math.sin(u * 1.6)), 0.14 + 0.5 * u), 14)
            p.part(tube(arm_pts, taper(14, 0.045, 0.03)), arm, ol=False, rim=0.0)
            for (x, y) in arm_pts[2:]:
                for a in (-1, 1): p.line([(x, y), (x + a * 0.07, y + 0.01)], hair, 2)
        p.part(ell(0, -0.04, 0.24, 0.3), shell, lambda d, p: p.line([(0, -0.3), (0, 0.22)], C('d0ccc0'), 2, d), rim=0.03)
make('Fish_Pit_YetiCrab', yeti_crab)

def leatherback(p, side):
    # a leatherback: the biggest sea turtle, with no hard shell but a long black leather back in seven ridges running nose
    # to tail, spotted white, tapering to a point; huge front flippers
    skin, ridge, spot, flip = C('2a2c30'), C('4a4e56'), C('e8eaee'), C('34363c')
    if side:
        p.part([(0.12, 0.06), (-0.02, 0.32), (-0.3, 0.4), (-0.06, 0.1)], flip, lambda d, p: [p.dot(x, y, 0.012, spot, d) for (x, y) in ((-0.06, 0.2), (-0.16, 0.3))], rim=0.03)
        back = [(0.36, -0.02), (0.2, -0.2), (-0.1, -0.22), (-0.4, -0.08), (-0.6, 0.02), (-0.36, 0.1), (0.0, 0.14), (0.3, 0.1)]
        p.part(ell(-0.1, -0.02, 0.48, 0.17, bump=lambda t: 1.0 if math.sin(t) < 0 else 0.7), skin,
               lambda d, p: ([p.line(path(lambda u, v=v: (-0.54 + 0.86 * u, v - 0.08 * math.sin(u * math.pi)), 12), ridge, 3, d) for v in (-0.12, -0.04, 0.04)],
                             _rnd_dots(p, d, lambda t, v: (-0.52 + 0.84 * t, -0.15 + 0.24 * (v + 1) / 2.0), 22, 51, 0.008, 0.016, spot, 0.0, 1.0, 1.0)), rim=0.03)
        p.part([(-0.5, 0.0), (-0.72, 0.04), (-0.5, 0.06)], skin, rim=0.02)
        p.part(ell(0.44, 0.0, 0.11, 0.08), skin, lambda d, p: [p.dot(x, y, 0.01, spot, d) for (x, y) in ((0.4, -0.04), (0.46, 0.02), (0.38, 0.04))], rim=0.03)
        p.dot(0.49, -0.02, 0.016, C('0a0a0a'), ol=C('8a8a90'))
    else:
        for s in (-1, 1):
            p.part([(s * 0.22, 0.2), (s * 0.72, 0.04), (s * 0.74, -0.04), (s * 0.24, 0.06)], flip, lambda d, p, s=s: p.dot(s * 0.5, 0.06, 0.012, spot, d), rim=0.03)
            p.part(ell(s * 0.18, -0.36, 0.09, 0.05, s * 0.6), flip, rim=0.03)
        shell = [(0.0, 0.34), (0.2, 0.26), (0.26, 0.0), (0.18, -0.36), (0.0, -0.66), (-0.18, -0.36), (-0.26, 0.0), (-0.2, 0.26)]
        p.part(shell, skin, lambda d, p: ([p.line([(x, 0.3 - abs(x)), (x * 0.25, -0.62 + abs(x))], ridge, 3, d) for x in (-0.2, -0.12, -0.05, 0.0, 0.05, 0.12, 0.2)],
                                         _rnd_dots(p, d, lambda t, v: (0.2 * v * (1 - 0.6 * (1 - t)), -0.56 + 0.86 * t), 26, 52, 0.008, 0.016, spot, 0.0, 1.0, 1.0)), rim=0.03)
        p.part(ell(0, 0.44, 0.1, 0.11), skin, lambda d, p: [p.dot(x, y, 0.01, spot, d) for (x, y) in ((-0.04, 0.44), (0.04, 0.48), (0.0, 0.4))], rim=0.03)
make('Fish_Pit_Leatherback', leatherback, 0.4)

def snow_crab(p, side):
    # a snow crab: a round pale orange crab, cream underneath, with small neat claws; its long thin legs are stubs here
    shell, belly, claw = C('e89a6a'), C('f4e0c8'), C('d8885a')
    if side:
        stubs(p, [(-0.24, 0.16), (-0.08, 0.18), (0.08, 0.18), (0.22, 0.16)], [(-0.16, 0.15), (0.0, 0.16), (0.16, 0.15)], claw, (0.03, 0.07), [0.3, 0.1, -0.1, 0.3, 0.1, -0.1, -0.3])
        p.part(ell(0.0, 0.02, 0.3, 0.16), shell, lambda d, p: (p.part(ell(0.0, 0.11, 0.26, 0.05), belly, ol=False, rim=0.0), [p.dot(x, y, 0.014, lit(shell, 0.2), d) for (x, y) in ((-0.12, -0.08), (0.02, -0.1), (0.14, -0.06))]), rim=0.03)
        p.part(ell(0.32, 0.08, 0.07, 0.05, 0.3), claw, rim=0.03)
        for x in (0.24, 0.28): p.line([(x, -0.1), (x + 0.02, -0.16)], claw, 3); p.dot(x + 0.02, -0.17, 0.014, C('1a1a1a'))
    else:
        stubs(p, [(sx * (0.3 + 0.03 * k), -0.18 + k * 0.1) for sx in (-1, 1) for k in range(4)], [], claw, (0.08, 0.03), [0.3 - 0.2 * k for k in range(4)] + [-0.3 + 0.2 * k for k in range(4)])
        p.part(ell(0, 0, 0.3, 0.27), shell, lambda d, p: [p.dot(x, y, 0.016, lit(shell, 0.2), d) for (x, y) in ((-0.1, -0.06), (0.1, -0.06), (0.0, 0.06), (-0.14, 0.1), (0.14, 0.1))], rim=0.03)
        for s in (-1, 1):
            p.part(ell(s * 0.14, 0.32, 0.07, 0.05, s * 0.3), claw, rim=0.03)
            p.dot(s * 0.05, 0.27, 0.016, C('1a1a1a'), ol=OL)
make('Fish_Pit_SnowCrab', snow_crab)

def giant_sea_spider(p, side):
    # a giant sea spider: a thin pale body hardly thicker than its legs (stubs here, long and knobbed, with its gut running
    # down into them), a tall eye-bump on its back, and a long fat drinking-straw mouth held out in front
    skin, knob, gut = C('e8d8c8'), C('c8b098'), C('d8907a')
    leg_pos = [(-0.18, 0.12), (-0.06, 0.14), (0.06, 0.14), (0.18, 0.12)]
    if side:
        stubs(p, leg_pos, [(x + 0.05, y - 0.01) for (x, y) in leg_pos], skin, (0.03, 0.1), [0.3, 0.1, -0.1, -0.3, 0.3, 0.1, -0.1, -0.3])
        for (x, y) in leg_pos: p.dot(x, y + 0.04, 0.018, knob); p.line([(x, y - 0.06), (x, y + 0.02)], gut, 2)
        p.part(tube([(-0.3, 0.0), (-0.1, 0.0), (0.2, -0.01)], [0.03, 0.05, 0.05]), skin, rim=0.02)
        p.part(tube([(0.0, -0.03), (0.0, -0.12)], [0.025, 0.02]), skin, ol=False, rim=0.0); p.dot(0.0, -0.13, 0.016, C('3a2a2a'))
        p.part(tube([(0.22, 0.0), (0.42, 0.05), (0.56, 0.08)], [0.05, 0.045, 0.03]), lit(skin, 0.05), rim=0.02)
        p.dot(0.57, 0.08, 0.016, C('6a4a3a'))
    else:
        stubs(p, [(sx * 0.12, y) for sx in (-1, 1) for y in (-0.18, -0.06, 0.06, 0.18)], [], skin, (0.11, 0.03), [0.25, 0.08, -0.08, -0.25, -0.25, -0.08, 0.08, 0.25])
        for sx in (-1, 1):
            for y in (-0.18, -0.06, 0.06, 0.18): p.dot(sx * 0.2, y, 0.02, knob); p.line([(sx * 0.06, y), (sx * 0.18, y)], gut, 2)
        p.part(tube([(0, -0.34), (0, -0.1), (0, 0.22)], [0.03, 0.06, 0.06]), skin, lambda d, p: p.line([(0, -0.3), (0, 0.18)], gut, 2, d), rim=0.02)
        p.dot(0, 0.16, 0.02, C('3a2a2a'), ol=skin)
        p.part(tube([(0, 0.24), (0, 0.42), (0, 0.6)], [0.05, 0.045, 0.03]), lit(skin, 0.05), rim=0.02)
make('Fish_Pit_GiantSeaSpider', giant_sea_spider)

def squat_lobster(p, side):
    # a squat lobster: a small white crayfish-shape with its tail folded up under it, so it looks squashed, and two very
    # long slender claws held out wide, set with fine spines; pink at the claw tips
    shell, tip, spine = C('f0ece4'), C('f0a8a0'), C('d8d0c4')
    def claw(pts):
        p.part(tube(pts, taper(len(pts), 0.05, 0.035)), shell, ol=False, rim=0.0)
        for (x, y) in pts[2:-2]: p.dot(x, y - 0.04, 0.012, spine)
        x, y = pts[-1]; x0, y0 = pts[-3]
        p.part([(x0, y0 - 0.02), (x + (x - x0) * 0.6, y + (y - y0) * 0.6 - 0.02), (x, y + 0.02)], tip, rim=0.02)
    if side:
        stubs(p, [(-0.06, 0.14), (0.06, 0.15)], [(0.0, 0.13)], dim(shell, 0.08), (0.03, 0.05))
        p.part(ell(-0.18, 0.1, 0.1, 0.07, -0.4), dim(shell, 0.06), rim=0.03)
        p.part(ell(0.0, 0.0, 0.22, 0.12), shell, lambda d, p: [p.line([(x, -0.1), (x + 0.03, -0.14)], spine, 2, d) for x in (-0.12, -0.04, 0.04, 0.12)], rim=0.03)
        claw(path(lambda u: (0.18 + 0.55 * u, 0.04 - 0.06 * math.sin(u * 3)), 12))
        p.dot(0.2, -0.06, 0.02, C('1a1a1a'), ol=OL)
    else:
        stubs(p, [(sx * 0.18, y) for sx in (-1, 1) for y in (-0.12, 0.0)], [], dim(shell, 0.08), (0.05, 0.03))
        p.part(ell(0, -0.22, 0.12, 0.06), dim(shell, 0.06), rim=0.03)
        p.part(ell(0, 0, 0.16, 0.22), shell, lambda d, p: [p.line([(-0.14, y), (0.14, y)], spine, 2, d) for y in (-0.08, 0.02, 0.12)], rim=0.03)
        for s in (-1, 1): claw(path(lambda u, s=s: (s * (0.1 + 0.42 * u), 0.16 + 0.42 * math.sin(u * 1.4)), 12))
        for s in (-1, 1): p.dot(s * 0.06, 0.22, 0.018, C('1a1a1a'), ol=OL)
make('Fish_Pit_SquatLobster', squat_lobster)

def sulphur_octopus(p, side):
    # a sulphur octopus (the vent octopus): a small soft octopus white as a boiled egg, with no colour at all, short
    # webbed arms, and tiny dim eyes, as it is almost blind
    skin, web = C('f2eee6'), C('e4ddd0')
    _octopus(p, side, skin, mantle=(0.24, 0.2), reach=0.42, curl=0.3, w=0.06, eye=(C('c8c0b8'), 0.016),
             mantle_deco=lambda d, p: p.part(ell(0.22, -0.1, 0.12, 0.06, -0.25) if side else ell(0, -0.04, 0.1, 0.12), lit(skin, 0.4), ol=False, rim=0.0))
    if not side:
        for k in range(8):
            a = k * math.pi / 4 + 0.2 + 0.39
            p.part(ell(0.24 * math.cos(a), 0.24 * math.sin(a), 0.06, 0.05, a), web, ol=False, rim=0.0)
make('Fish_Pit_VentOctopus', sulphur_octopus)

def tongue_biter(p, side):
    # a tongue-biter: a pale cream louse the size of a hand, an oval of overlapping plates with a fan at its tail, two
    # black eyes at its blunt front, and little hooked stubs beneath it to hold on with
    shell, seam, eye = C('ecdcc0'), C('c8b498'), C('1a1a1a')
    if side:
        stubs(p, [(x, 0.1) for x in (-0.2, -0.08, 0.04, 0.16)], [(x + 0.05, 0.09) for x in (-0.2, -0.08, 0.04)], dim(shell, 0.1), (0.025, 0.04))
        p.part(ell(0.0, 0.0, 0.34, 0.12, bump=lambda t: 1.0 if math.sin(t) < 0 else 0.4), shell, lambda d, p: [p.line([(x, -0.11), (x + 0.02, 0.04)], seam, 3, d) for x in (-0.24, -0.15, -0.06, 0.03, 0.12, 0.21)], rim=0.03)
        p.part(ell(-0.36, 0.02, 0.06, 0.04), shell, rim=0.02)
        p.dot(0.28, -0.02, 0.022, eye)
    else:
        stubs(p, [(sx * 0.2, y) for sx in (-1, 1) for y in (-0.16, -0.04, 0.08, 0.2)], [], dim(shell, 0.1), (0.05, 0.025))
        p.part(ell(0, -0.42, 0.14, 0.07), shell, lambda d, p: [p.line([(0, -0.42), (x, -0.48)], seam, 2, d) for x in (-0.1, -0.05, 0.0, 0.05, 0.1)], rim=0.03)
        p.part(ell(0, 0, 0.22, 0.38), shell, lambda d, p: [p.line(path(lambda u, y=y: (-0.21 + 0.42 * u, y + 0.04 * math.sin(u * math.pi)), 10), seam, 3, d) for y in (-0.28, -0.18, -0.08, 0.02, 0.12, 0.22)], rim=0.03)
        for s in (-1, 1): p.dot(s * 0.1, 0.3, 0.03, eye)
make('Fish_Pit_TongueBiter', tongue_biter)

def crowned_crab(p, side):
    # a crowned crab: an old dark red crab, scarred and worn, with a ring of gold lumps standing up along the front of its
    # shell like a crown, and more gold warts across its back; heavy claws
    shell, gold, claw, tip = C('9a2a1e'), C('e8b830'), C('8a2418'), C('2a1a1a')
    if side:
        stubs(p, [(-0.2, 0.16), (0.0, 0.18), (0.18, 0.16)], [(-0.12, 0.15), (0.08, 0.16)], dim(shell, 0.1), (0.04, 0.05))
        p.part(ell(0.0, 0.04, 0.34, 0.16), shell, lambda d, p: p.line([(-0.2, -0.04), (-0.08, 0.02)], dim(shell, 0.3), 2, d), rim=0.03)
        for k, x in enumerate((0.08, 0.14, 0.2, 0.26)): p.part(ell(x, -0.12 + 0.03 * k, 0.025, 0.04), gold, rim=0.02)
        for (x, y) in ((-0.2, -0.08), (-0.08, -0.11), (-0.26, 0.0)): p.dot(x, y, 0.02, gold, ol=OL)
        p.part(ell(0.38, 0.1, 0.12, 0.08, 0.2), claw, rim=0.03)
        p.part([(0.45, 0.06), (0.58, 0.04), (0.53, 0.1)], tip, rim=0.0)
        p.dot(0.3, -0.03, 0.02, C('1a1a1a'), ol=OL)
    else:
        stubs(p, [(sx * 0.34, y) for sx in (-1, 1) for y in (-0.12, 0.0, 0.12)], [], dim(shell, 0.1), (0.06, 0.035))
        p.part(ell(0, 0, 0.34, 0.26), shell, lambda d, p: p.line([(-0.16, -0.12), (-0.04, -0.02)], dim(shell, 0.3), 2, d), rim=0.03)
        for k in range(7):
            a = math.pi * (0.2 + 0.1 * k)
            p.part(ell(0.3 * math.cos(a), 0.22 * math.sin(a), 0.035, 0.035), gold, rim=0.02)
        for (x, y) in ((-0.12, -0.06), (0.1, -0.1), (0.0, 0.0), (0.16, 0.04), (-0.18, 0.06)): p.dot(x, y, 0.022, gold, ol=OL)
        for s in (-1, 1):
            p.part(ell(s * 0.22, 0.36, 0.11, 0.09), claw, rim=0.03)
            p.part([(s * 0.18, 0.42), (s * 0.22, 0.54), (s * 0.26, 0.42)], tip, rim=0.0)
            p.dot(s * 0.06, 0.28, 0.02, C('1a1a1a'), ol=OL)
make('Fish_Pit_CrownedCrab', crowned_crab)

def glass_stag(p, side):
    # a glass stag crab: a tall pale crab, its shell high and rounded, with a pair of clear glass antlers branching up off
    # the front of it, catching the light at the tips; stub legs
    shell, glass, glint = C('e8dccc'), C('b8e8f4'), C('f4feff')
    def antler(x0, y0, sx, sy, scale):
        # a branching antler from (x0, y0); sx, sy: which way it grows across and up
        main = [(x0, y0), (x0 + sx * 0.06 * scale, y0 + sy * 0.2 * scale), (x0 + sx * 0.04 * scale, y0 + sy * 0.4 * scale), (x0 + sx * 0.1 * scale, y0 + sy * 0.56 * scale)]
        p.line(main, glass, 6)
        for i, (bx, by) in enumerate(main[1:3]):
            e = (bx + sx * (0.12 + 0.04 * i) * scale, by + sy * 0.08 * scale)
            p.line([(bx, by), e], glass, 5); p.dot(e[0], e[1], 0.014, glint)
        p.dot(main[-1][0], main[-1][1], 0.016, glint)
    if side:
        stubs(p, [(-0.18, 0.2), (0.0, 0.22), (0.16, 0.2)], [(-0.1, 0.19), (0.08, 0.2)], dim(shell, 0.1), (0.035, 0.06))
        antler(0.16, -0.18, -1, -1, 1.0); antler(0.22, -0.16, 1, -1, 0.9)
        p.part(ell(0.0, 0.02, 0.28, 0.22, bump=lambda t: 1.0 if math.sin(t) < 0 else 0.6), shell, lambda d, p: p.line([(-0.16, -0.12), (0.1, -0.16)], lit(shell, 0.3), 3, d), rim=0.03)
        p.part(ell(0.3, 0.1, 0.08, 0.05, 0.3), shell, rim=0.03)
        p.dot(0.22, -0.06, 0.02, C('1a1a1a'), ol=OL)
    else:
        stubs(p, [(sx * 0.28, y) for sx in (-1, 1) for y in (-0.14, 0.0, 0.14)], [], dim(shell, 0.1), (0.06, 0.035))
        p.part(ell(0, 0, 0.28, 0.3), shell, lambda d, p: p.part(ell(-0.06, -0.06, 0.12, 0.14), lit(shell, 0.3), ol=False, rim=0.0), rim=0.03)
        for s in (-1, 1):
            antler(s * 0.08, 0.24, s, 1, 0.9)
            p.part(ell(s * 0.2, 0.32, 0.07, 0.05, s * 0.3), shell, rim=0.03)
            p.dot(s * 0.05, 0.27, 0.018, C('1a1a1a'), ol=OL)
make('Fish_Pit_GlassStag', glass_stag)

def brinicle_rotifer(p, side):
    # a brinicle rotifer (redesign 85; was the white water bear): a soft pale blue body in rings that slide into one
    # another like a telescope, a forked toe at the back, and at the front a double crown of beating hairs like two wheels
    skin, ring, crown, hair, mouth = C('a8d0e8'), C('7aa8c8'), C('d8eef8'), C('f4fcff'), C('5a7890')
    rings = [(-0.5, 0.05), (-0.4, 0.07), (-0.28, 0.1), (-0.12, 0.13), (0.06, 0.15), (0.22, 0.13)]
    def wheel(x, y):
        for k in range(16):
            a = k * math.pi / 8
            p.line([(x + 0.08 * math.cos(a), y + 0.08 * math.sin(a)), (x + 0.12 * math.cos(a + 0.25), y + 0.12 * math.sin(a + 0.25))], hair, 2)
        p.part(ell(x, y, 0.085, 0.085), crown, lambda d, p: [p.line([(x, y), (x + 0.07 * math.cos(k * math.pi / 3), y + 0.07 * math.sin(k * math.pi / 3))], ring, 2, d) for k in range(6)], rim=0.03)
    if side:
        for s in (-1, 1): p.part(tube([(-0.54, 0.0), (-0.64, s * 0.05), (-0.72, s * 0.07)], [0.025, 0.018, 0.008]), skin, ol=False, rim=0.0)
        for (x, r) in rings: p.part(ell(x, 0.0, r * 1.1, r), skin, lambda d, p, x=x, r=r: p.line([(x - r * 0.9, -r * 0.4), (x - r * 0.9, r * 0.4)], ring, 3, d), rim=0.03)
        p.part(ell(0.34, 0.0, 0.08, 0.11), skin, rim=0.03)
        wheel(0.42, -0.1); wheel(0.42, 0.1)
        p.dot(0.46, 0.0, 0.03, mouth)
        p.dot(0.3, -0.06, 0.012, C('c83a3a'))
    else:
        for s in (-1, 1): p.part(tube([(0.0, -0.54), (s * 0.05, -0.64), (s * 0.07, -0.72)], [0.025, 0.018, 0.008]), skin, ol=False, rim=0.0)
        for (y, r) in rings: p.part(ell(0.0, y, r, r * 1.1), skin, lambda d, p, y=y, r=r: p.line([(-r * 0.4, y - r * 0.9), (r * 0.4, y - r * 0.9)], ring, 3, d), rim=0.03)
        p.part(ell(0.0, 0.34, 0.11, 0.08), skin, rim=0.03)
        wheel(-0.1, 0.42); wheel(0.1, 0.42)
        p.dot(0.0, 0.46, 0.03, mouth)
        for s in (-1, 1): p.dot(s * 0.04, 0.3, 0.012, C('c83a3a'))
make('Fish_Pit_WhiteWaterBear', brinicle_rotifer)

def kettle_octopus(p, side):
    # a kettle octopus: a great deep purple octopus wrapped round a clutch of pale eggs it broods, the eggs hanging in
    # strings like grapes under its arms
    skin, egg, eggd = C('6a2a7a'), C('f4ecd0'), C('d8ccb0')
    if side:
        for i in range(5):
            for j in range(4): p.dot(-0.06 - i * 0.07 + 0.02 * (j % 2), 0.16 + j * 0.05, 0.03, egg, ol=eggd)
    _octopus(p, side, skin, mantle=(0.3, 0.22), reach=0.62, curl=0.8, w=0.065, eye=(C('e8c060'), 0.03),
             mantle_deco=lambda d, p: [p.dot(x, y, 0.016, lit(skin, 0.25), d) for (x, y) in (((0.14, -0.16), (0.26, -0.1), (0.2, 0.02), (0.32, -0.02)) if side else ((-0.08, -0.08), (0.08, -0.04), (0.0, 0.06), (-0.04, 0.16)))])
    if not side:
        for k in range(8):
            a = k * math.pi / 4 + 0.2 + 0.39
            for j in range(3): p.dot((0.3 + j * 0.06) * math.cos(a), (0.3 + j * 0.06) * math.sin(a), 0.028, egg, ol=eggd)
make('Fish_Pit_KettleOctopus', kettle_octopus)

def sponge_hermit(p, side):
    # a sponge hermit: a hermit crab living in a tall white glass sponge instead of a shell, a lacework vase it carries
    # upright, with its orange claws and two eyes on long stalks poking out of the bottom
    sponge, lace, claw, eye = C('e8eef0'), C('a8bcc8'), C('d8703a'), C('1a1a1a')
    def lattice(d, p, x0, x1, y0, y1):
        for k in range(7):
            x = x0 + (x1 - x0) * k / 6.0
            p.line([(x, y0), (x + 0.08, y1)], lace, 2, d); p.line([(x, y0), (x - 0.08, y1)], lace, 2, d)
    if side:
        stubs(p, [(0.14, 0.26), (0.26, 0.26)], [(0.2, 0.25)], claw, (0.03, 0.04))
        vase = [(-0.24, 0.24), (-0.3, 0.0), (-0.34, -0.36), (-0.28, -0.62), (-0.04, -0.62), (0.02, -0.36), (0.06, 0.0), (0.06, 0.24)]
        p.part(vase, sponge, lambda d, p: lattice(d, p, -0.3, 0.02, -0.58, 0.2), rim=0.03)
        p.part(ell(-0.16, -0.62, 0.12, 0.03), C('7a8a94'), rim=0.02)
        p.part(ell(0.14, 0.16, 0.1, 0.08), claw, rim=0.03)
        p.part(ell(0.3, 0.18, 0.1, 0.06, 0.2), claw, lambda d, p: p.part([(0.36, 0.16), (0.44, 0.15), (0.4, 0.2)], C('2a1a1a'), ol=False, rim=0.0), rim=0.03)
        for (x, a) in ((0.16, -0.12), (0.22, -0.1)): p.line([(x, 0.1), (x + 0.04, a)], claw, 3); p.dot(x + 0.04, a, 0.02, eye, ol=OL)
    else:
        stubs(p, [(sx * 0.16, 0.24) for sx in (-1, 1)], [], claw, (0.05, 0.03))
        p.part(ell(0, -0.1, 0.32, 0.32), sponge, lambda d, p: [p.line([(0.14 * math.cos(k * math.pi / 8), -0.1 + 0.14 * math.sin(k * math.pi / 8)), (0.31 * math.cos(k * math.pi / 8), -0.1 + 0.31 * math.sin(k * math.pi / 8))], lace, 2, d) for k in range(16)], rim=0.03)
        p.part(ell(0, -0.1, 0.14, 0.14), C('7a8a94'), rim=0.02)
        p.part(ell(0, 0.26, 0.12, 0.08), claw, rim=0.03)
        for s in (-1, 1):
            p.part(ell(s * 0.12, 0.38, 0.08, 0.07), claw, rim=0.03)
            p.line([(s * 0.03, 0.3), (s * 0.05, 0.44)], claw, 3); p.dot(s * 0.05, 0.45, 0.02, eye, ol=OL)
make('Fish_Pit_SpongeHermit', sponge_hermit)

def _eel(p, side, pts, radii, skin, fin=None, deco=None):
    # a long eel body along pts (tail first), with a fin as a darker rim round it if fin is given
    if fin: p.part(tube(pts, [r + 0.025 for r in radii]), fin, ol=False, rim=0.0)
    p.part(tube(pts, radii), skin, deco, rim=0.03)

def night_moray(p, side):
    # a night moray: a long dark green moray spotted all over in yellow, a fin running the length of its back, a big
    # blunt head with its jaws a little open, and pale eyes
    skin, spot, fin, eye = C('2a5a3a'), C('e8d040'), C('1e4430'), C('d8e8a0')
    n = 24
    if side:
        pts = path(lambda u: (-0.82 + 1.2 * u, 0.1 * math.sin(u * 7.0) * (1 - u)), n)
        _eel(p, side, pts, taper(n, 0.02, 0.1), skin, fin, lambda d, p: [p.dot(x + 0.01 * (i % 3), y + (0.03 if i % 2 else -0.03), 0.016, spot, d) for i, (x, y) in enumerate(pts[3:-2])])
        p.part(ell(0.44, 0.0, 0.14, 0.09), skin, lambda d, p: ([p.dot(x, y, 0.014, spot, d) for (x, y) in ((0.38, -0.04), (0.44, 0.04), (0.32, 0.02))], p.line([(0.38, 0.04), (0.58, 0.02)], C('0a1a10'), 3, d)), rim=0.03)
        p.dot(0.48, -0.04, 0.02, eye, ol=OL); p.dot(0.48, -0.04, 0.009, C('0a0a0a'))
    else:
        pts = path(lambda u: (0.12 * math.sin(u * 7.0) * (1 - u), -0.82 + 1.2 * u), n)
        _eel(p, side, pts, taper(n, 0.02, 0.08), skin, None, lambda d, p: [p.dot(x + (0.025 if i % 2 else -0.025), y, 0.016, spot, d) for i, (x, y) in enumerate(pts[3:-2])])
        p.part(ell(0.0, 0.44, 0.09, 0.14), skin, lambda d, p: [p.dot(x, y, 0.014, spot, d) for (x, y) in ((-0.04, 0.38), (0.04, 0.44))], rim=0.03)
        for s in (-1, 1): p.dot(s * 0.06, 0.5, 0.018, eye, ol=OL)
make('Fish_Pit_NightMoray', night_moray)

def grave_hag(p, side):
    # a grave hagfish: a long soft pink hagfish spotted darker, slimy, with a paddle of a tail, tiny dim eyes, and short
    # feelers round its slit of a mouth; strings of white slime trail off it
    skin, spot, slime, feel = C('e8a0a0'), C('b86a70'), C('f4f4f0'), C('f0c8c0')
    n = 22
    if side:
        pts = path(lambda u: (-0.7 + 1.24 * u, 0.06 * math.sin(u * 5.0)), n)
        p.part(ell(-0.72, 0.0, 0.12, 0.08), dim(skin, 0.1), rim=0.03)
        for k in range(3):
            for (x, y) in path(lambda u, k=k: (-0.4 + k * 0.3 - 0.1 * u, 0.12 + 0.16 * u), 5): p.dot(x, y, 0.022, slime)
        _eel(p, side, pts, taper(n, 0.06, 0.08), skin, None, lambda d, p: _rnd_dots(p, d, lambda t, v: (-0.66 + 1.16 * t, 0.06 * math.sin(t * 5.0) + 0.05 * v), 18, 91, 0.01, 0.018, spot, 0.0, 1.0, 1.0))
        for a in (-0.06, 0.0, 0.06): p.line([(0.6, 0.06), (0.68, 0.06 + a)], feel, 3)
        p.dot(0.52, 0.02, 0.01, C('c88890'))
    else:
        pts = path(lambda u: (0.06 * math.sin(u * 5.0), -0.7 + 1.24 * u), n)
        p.part(ell(0.0, -0.72, 0.06, 0.1), dim(skin, 0.1), rim=0.03)
        for k in range(3):
            for (x, y) in path(lambda u, k=k: (0.1 + 0.16 * u, -0.4 + k * 0.3 - 0.1 * u), 5): p.dot(x, y, 0.022, slime)
        _eel(p, side, pts, taper(n, 0.05, 0.07), skin, None, lambda d, p: _rnd_dots(p, d, lambda t, v: (0.06 * math.sin(t * 5.0) + 0.04 * v, -0.66 + 1.16 * t), 18, 92, 0.01, 0.018, spot, 0.0, 1.0, 1.0))
        for a in (-0.06, -0.02, 0.02, 0.06): p.line([(a * 0.5, 0.6), (a, 0.68)], feel, 3)
make('Fish_Pit_GraveHag', grave_hag)

# ------------------------------------------------------------------ art overhaul, art-only round 10 (9 Dec): long bodies
def _ax(side):
    # along/across to picture coordinates: from the side along is x (head at +x), from above along is y (head at +y)
    return (lambda a, o: (a, o)) if side else (lambda a, o: (o, a))

def _rings(p, pts, radii, col, step=2, w=2, f=0.9, d=None, i0=1):
    # lines across a tube, every step points, as rings or segments
    for i in range(i0, len(pts) - 1, step):
        (x0, y0), (x1, y1) = pts[i - 1], pts[i + 1]
        L = math.hypot(x1 - x0, y1 - y0) or 1.0
        nx, ny = -(y1 - y0) / L, (x1 - x0) / L
        x, y = pts[i]; r = radii[i] * f
        p.line([(x - nx * r, y - ny * r), (x + nx * r, y + ny * r)], col, w, d)

def _off(pts, radii, i, f):
    # a point f of the way out from the middle line of a tube at point i (f < 0: the other side)
    (x0, y0), (x1, y1) = pts[max(0, i - 1)], pts[min(len(pts) - 1, i + 1)]
    L = math.hypot(x1 - x0, y1 - y0) or 1.0
    return (pts[i][0] - (y1 - y0) / L * radii[i] * f, pts[i][1] + (x1 - x0) / L * radii[i] * f)

def brine_leech(p, side):
    # a brine leech: a flat dark red leech as long as an arm, ringed all along, a big round sucker at its tail end and a
    # small one at its head; from the side it is arched up mid-step, inching along
    skin, ring, sucker = C('7a1a22'), C('9a3038'), C('5a1018')
    n = 22
    if side:
        pts = path(lambda u: (-0.5 + 1.0 * u, 0.12 - 0.34 * math.sin(u * math.pi)), n)
        rad = [0.05 + 0.03 * math.sin(i / float(n - 1) * math.pi) for i in range(n)]
    else:
        pts = path(lambda u: (0.06 * math.sin(u * 4), -0.56 + 1.08 * u), n)
        rad = [0.08 + 0.06 * math.sin(i / float(n - 1) * math.pi * 0.9 + 0.2) for i in range(n)]
    p.part(tube(pts, rad), skin, lambda d, p: (_rings(p, pts, rad, ring, 1, 2, 0.9, d), [p.dot(pts[i][0], pts[i][1], 0.012, C('c8a020'), d) for i in range(3, n - 3, 3)]), rim=0.03)
    t0, t1 = pts[0], pts[-1]
    p.part(ell(t0[0], t0[1] + (0.04 if side else 0.0), 0.08 if side else 0.11, 0.035 if side else 0.11), sucker, rim=0.03)
    p.part(ell(t1[0] + (0.03 if side else 0.0), t1[1] + (0.02 if side else 0.03), 0.05, 0.04), sucker, rim=0.03)
    for k in (-1, 1): p.dot(t1[0] + (0.0 if side else k * 0.025), t1[1] - (0.02 if side else 0.0), 0.008, C('1a1a1a'))
make('Fish_Pit_BrineLeech', brine_leech)

def wreck_conger(p, side):
    # a wreck conger: a thick grey conger eel, pale underneath, with a heavy head, a big eye, thick lips and one long fin
    # running round its back and tail
    skin, belly, fin, eye = C('6a7078'), C('c8ccd0'), C('4a5058'), C('d8d8c8')
    A = _ax(side); n = 24
    pts = [A(*q) for q in path(lambda u: (-0.82 + 1.18 * u, 0.1 * math.sin(u * 6.0) * (1 - u)), n)]
    rad = taper(n, 0.03, 0.12)
    p.part(tube(pts, [r + 0.03 for r in rad]), fin, ol=False, rim=0.0)
    p.part(tube(pts, rad), skin, lambda d, p: p.line([_off(pts, rad, i, 0.55) for i in range(3, n)], belly, 4, d) if side else None, rim=0.03)
    hx, hy = A(0.44, 0.0)
    p.part(ell(hx, hy, 0.16 if side else 0.11, 0.11 if side else 0.16), skin, lambda d, p: p.line([A(0.42, 0.06), A(0.6, 0.04)], C('2a2e34'), 3, d) if side else None, rim=0.03)
    if side:
        p.dot(0.48, -0.04, 0.03, eye, ol=OL); p.dot(0.49, -0.04, 0.014, C('0a0a0a'))
        p.part(ell(0.3, 0.06, 0.05, 0.03, 0.4), fin, rim=0.02)
    else:
        for s in (-1, 1): p.dot(s * 0.08, 0.5, 0.025, eye, ol=OL); p.part(ell(s * 0.14, 0.32, 0.05, 0.03, s * 0.4), fin, rim=0.02)
make('Fish_Pit_WreckConger', wreck_conger)

def leviathan(p, side):
    # the leviathan: a sea serpent too long to see the end of, black with a gold belly-stripe and a row of gold lights
    # down its whole length, a long armoured head with gold eyes; here its coils wind out of the picture
    skin, gold, light, eye = C('1a1a22'), C('c8a040'), C('ffe890'), C('ffd040')
    A = _ax(side); n = 40
    pts = [A(*q) for q in path(lambda u: (-0.95 + 1.45 * u, 0.3 * math.sin(u * 7.5) * (1 - 0.7 * u)), n)]
    rad = [0.06 + 0.05 * (i / float(n - 1)) for i in range(n)]
    p.part(tube(pts, rad), skin, lambda d, p: (p.line([_off(pts, rad, i, 0.6) for i in range(n)], gold, 4, d),
                                              [p.shine(*(_off(pts, rad, i, -0.2) + (0.025, light))) for i in range(2, n - 2, 3)]), rim=0.03)
    for i in range(2, n - 2, 3): x, y = _off(pts, rad, i, -0.2); p.dot(x, y, 0.014, light)
    hx, hy = A(0.56, 0.0)
    head = [A(0.46, -0.1), A(0.62, -0.08), A(0.76, -0.02), A(0.76, 0.03), A(0.6, 0.08), A(0.46, 0.1)] if side else \
           [A(0.46, -0.13), A(0.66, -0.1), A(0.78, -0.03), A(0.78, 0.03), A(0.66, 0.1), A(0.46, 0.13)]
    p.part(head, skin, lambda d, p: p.line([A(0.5, 0.05 if side else -0.08), A(0.72, 0.02 if side else -0.02)], gold, 3, d), rim=0.03)
    for s in ((1,) if side else (-1, 1)):
        x, y = A(0.6, -0.04 if side else s * 0.07)
        p.shine(x, y, 0.04, eye); p.dot(x, y, 0.02, eye, ol=OL)
make('Fish_Pit_Leviathan', leviathan, 0.36)

def black_gulper(p, side):
    # a black gulper: a black eel that is mostly mouth, a huge loose pouch of a jaw hanging open, tiny eyes at the very
    # front, a long whip of a tail, and red lights along its body and at the tail's tip
    skin, inside, red = C('16161c'), C('3a1a24'), C('f83a3a')
    A = _ax(side); n = 22
    pts = [A(*q) for q in path(lambda u: (-0.84 + 0.96 * u, 0.12 * math.sin(u * 8.0) * (1 - u)), n)]
    rad = taper(n, 0.008, 0.05)
    p.part(tube(pts, rad), skin, rim=0.02)
    for i in range(6, n - 1, 4): p.dot(pts[i][0], pts[i][1], 0.012, red)
    p.shine(pts[0][0], pts[0][1], 0.04, red); p.dot(pts[0][0], pts[0][1], 0.016, red)
    if side:
        p.part([(0.08, -0.04), (0.56, -0.24), (0.6, -0.18), (0.18, 0.0), (0.62, 0.2), (0.56, 0.3), (0.08, 0.06)], skin, lambda d, p: p.part([(0.16, -0.01), (0.52, -0.16), (0.5, 0.2), (0.16, 0.02)], inside, ol=False, rim=0.0), rim=0.03)
        p.dot(0.58, -0.2, 0.012, C('c8c8d0'))
    else:
        p.part([(-0.05, 0.1), (-0.3, 0.56), (-0.24, 0.62), (0.0, 0.42), (0.24, 0.62), (0.3, 0.56), (0.05, 0.1)], skin, lambda d, p: p.part([(0.0, 0.18), (-0.22, 0.52), (0.22, 0.52)], inside, ol=False, rim=0.0), rim=0.03)
        for s in (-1, 1): p.dot(s * 0.26, 0.58, 0.012, C('c8c8d0'))
make('Fish_Pit_Gulper', black_gulper)

def wolf_eel(p, side):
    # a wolf eel: a long grey eel spotted dark, with a heavy grumpy face (big lips, a lumpy brow, a jutting chin) and a
    # long fin down its back
    skin, spot, fin, lip = C('8a8e90'), C('3a3e44'), C('6a6e72'), C('a8a49a')
    A = _ax(side); n = 24
    pts = [A(*q) for q in path(lambda u: (-0.8 + 1.14 * u, 0.08 * math.sin(u * 5.0 + 1)), n)]
    rad = taper(n, 0.02, 0.1)
    if side: p.part(tube([_off(pts, rad, i, -0.5) for i in range(n)], [r * 0.9 for r in rad]), fin, ol=False, rim=0.0)
    p.part(tube(pts, rad), skin, lambda d, p: [p.dot(*(_off(pts, rad, i, f) + (0.016 + 0.006 * (i % 2), spot, d))) for i in range(3, n - 1, 2) for f in ((-0.4, 0.3) if i % 4 == 1 else (0.0,))], rim=0.03)
    if side:
        p.part(ell(0.42, 0.0, 0.14, 0.11), skin, lambda d, p: [p.dot(x, y, 0.018, spot, d) for (x, y) in ((0.36, -0.06), (0.42, 0.06))], rim=0.03)
        p.part(ell(0.42, -0.1, 0.08, 0.03, -0.2), dim(skin, 0.15), rim=0.02)
        p.part(ell(0.54, 0.05, 0.06, 0.04, 0.3), lip, rim=0.02); p.part(ell(0.54, -0.01, 0.05, 0.03, -0.1), lip, rim=0.02)
        p.dot(0.46, -0.05, 0.02, C('d8d0a0'), ol=OL); p.dot(0.465, -0.05, 0.009, C('0a0a0a'))
    else:
        p.part(ell(0.0, 0.42, 0.12, 0.14), skin, lambda d, p: p.dot(0.0, 0.38, 0.018, spot, d), rim=0.03)
        p.part(ell(0.0, 0.56, 0.08, 0.04), lip, rim=0.02)
        for s in (-1, 1): p.part(ell(s * 0.07, 0.46, 0.04, 0.025, s * 0.4), dim(skin, 0.15), rim=0.02); p.dot(s * 0.09, 0.44, 0.016, C('d8d0a0'), ol=OL)
make('Fish_Pit_WolfEel', wolf_eel)

def basilosaurus(p, side):
    # a basilosaurus: an early whale as long and thin as a serpent, brown-grey and paler beneath, with small front
    # flippers, two tiny stub back legs far down its body, a small fluke, and a long jaw of white teeth
    skin, belly, tooth = C('6a6458'), C('b8b0a0'), C('f4f0e4')
    A = _ax(side); n = 30
    pts = [A(*q) for q in path(lambda u: (-0.8 + 1.2 * u, 0.05 * math.sin(u * 4.0)), n)]
    rad = [0.03 + 0.07 * math.sin(min(1.0, i / float(n - 1) * 1.3) * math.pi / 2) for i in range(n)]
    if side:
        stubs(p, [(-0.3, 0.09)], [(-0.26, 0.08)], skin, (0.02, 0.035))
    else:
        stubs(p, [(s * 0.08, -0.3) for s in (-1, 1)], [], skin, (0.035, 0.02))
    t = pts[0]
    p.part([A(-0.8, 0.0), A(-0.92, -0.1 if side else -0.14), A(-0.88, 0.0), A(-0.92, 0.1 if side else 0.14)] if True else None, skin, rim=0.02)
    p.part(tube(pts, rad), skin, lambda d, p: p.line([_off(pts, rad, i, 0.5) for i in range(4, n)], belly, 4, d) if side else None, rim=0.03)
    if side:
        p.part(ell(0.22, 0.1, 0.07, 0.03, 0.6), skin, rim=0.02)
        p.part([(0.36, -0.06), (0.7, -0.01), (0.7, 0.01), (0.38, 0.04)], skin, rim=0.03)
        p.part([(0.38, 0.04), (0.66, 0.03), (0.38, 0.08)], skin, rim=0.03)
        for k in range(6): x = 0.42 + k * 0.045; p.part([(x, 0.02), (x + 0.012, 0.045), (x + 0.024, 0.02)], tooth, ol=False, rim=0.0)
        p.dot(0.42, -0.03, 0.016, C('1a1a1a'))
    else:
        for s in (-1, 1): p.part(ell(s * 0.12, 0.22, 0.07, 0.03, s * -0.5), skin, rim=0.02)
        p.part([(-0.07, 0.36), (-0.02, 0.72), (0.02, 0.72), (0.07, 0.36)], skin, lambda d, p: [p.dot(s * 0.035, 0.46 + k * 0.05, 0.008, tooth, d) for s in (-1, 1) for k in range(5)], rim=0.03)
        for s in (-1, 1): p.dot(s * 0.07, 0.4, 0.014, C('1a1a1a'))
make('Fish_Pit_Basilosaurus', basilosaurus, 0.38)

def oarfish(p, side):
    # an oarfish: a long flat silver ribbon of a fish, with a red crest running its whole back and long red plumes
    # streaming up off its head; it hangs upright in the water, so the side view stands it on its tail
    silver, sheen, red = C('d8dce4'), C('aab4c4'), C('e8384a')
    n = 30
    if side:
        pts = path(lambda u: (0.08 * math.sin(u * 6.0), 0.82 - 1.5 * u), n)       # tail at the bottom, head at the top
        rad = taper(n, 0.025, 0.06)
        for i in range(2, n - 1): x, y = _off(pts, rad, i, 1.0); p.line([(x, y), (x + 0.05, y - 0.01)], red, 3)
        p.part(tube(pts, rad), silver, ol=False, rim=0.0)
        for i in range(2, n, 2): p.dot(*(_off(pts, rad, i, -0.2) + (0.01, sheen)))
        hx, hy = pts[-1]
        for k in range(4): p.line(path(lambda u, k=k: (hx + 0.02 + 0.08 * u + 0.03 * k, hy - 0.02 - 0.12 * u - 0.03 * k * u), 6), red, 4)
        p.dot(hx - 0.01, hy + 0.04, 0.018, C('1a1a1a'), ol=OL)
    else:
        pts = path(lambda u: (0.1 * math.sin(u * 6.0), -0.82 + 1.5 * u), n)
        rad = taper(n, 0.018, 0.05)
        p.part(tube(pts, rad), silver, ol=False, rim=0.0)
        p.line(pts[2:], red, 4)
        hx, hy = pts[-1]
        for k in (-1, 0, 1): p.line([(hx, hy), (hx + k * 0.06, hy + 0.14)], red, 4)
make('Fish_Pit_Oarfish', oarfish, 0.38)

def bloodworm(p, side):
    # a bloodworm: a fat soft red worm in rings, sliding in and out of the floor, so its tail end is lost in it; at its
    # front a pale bulb of a mouth with four black hooked jaws
    skin, ring, mouth, jaw, floor = C('c82a3a'), C('e05a66'), C('f0b0b0'), C('1a1a1a'), C('5a2a30')
    A = _ax(side); n = 26
    pts = [A(*q) for q in path(lambda u: (-0.7 + 1.1 * u, 0.22 * math.sin(u * 5.5 + 0.6)), n)]
    rad = taper(n, 0.07, 0.09)
    p.part(tube(pts, rad), skin, lambda d, p: _rings(p, pts, rad, ring, 1, 2, 0.95, d), rim=0.03)
    x, y = pts[0]
    p.part(ell(x, y, 0.14 if side else 0.11, 0.05 if side else 0.11), floor, rim=0.02)
    hx, hy = A(0.48, 0.0)
    p.part(ell(hx, hy, 0.07, 0.07), mouth, rim=0.03)
    for k in range(4):
        a = k * math.pi / 2 + 0.6
        p.line([(hx + 0.04 * math.cos(a), hy + 0.04 * math.sin(a)), (hx + 0.08 * math.cos(a + 0.3), hy + 0.08 * math.sin(a + 0.3))], jaw, 3)
make('Fish_Pit_Bloodworm', bloodworm)

def pompeii_worm(p, side):
    # a pompeii worm: a grey papery tube stuck to the side of a vent, a pale worm in it with a fleecy grey back, and a
    # bright red feathery plume opening out of the top
    tube_c, fleece, red, worm = C('8a8680'), C('b8b4ac'), C('e8303a'), C('f0dcd0')
    if side:
        p.part([(-0.12, 0.6), (-0.1, -0.1), (0.1, -0.1), (0.12, 0.6)], tube_c, lambda d, p: [p.line([(-0.11, y), (0.11, y + 0.02)], dim(tube_c, 0.2), 2, d) for y in (0.0, 0.14, 0.28, 0.42, 0.56)], rim=0.03)
        p.part(ell(0.0, -0.16, 0.08, 0.08), worm, lambda d, p: [p.dot(x, -0.2, 0.016, fleece, d) for x in (-0.04, 0.0, 0.04)], rim=0.03)
        for k in range(9):
            a = math.pi * (0.15 + 0.7 * k / 8.0)
            pts = path(lambda u, a=a: (0.36 * u * -math.cos(a), -0.2 - 0.36 * u * math.sin(a)), 8)
            p.line(pts, red, 4)
            for (x, y) in pts[2::2]: p.line([(x, y), (x + 0.03 * math.cos(a + 1.2), y - 0.03 * math.sin(a + 1.2))], red, 2)
    else:
        p.part(ell(0, 0, 0.16, 0.16), tube_c, rim=0.03)
        for k in range(12):
            a = k * math.pi / 6
            pts = path(lambda u, a=a: (0.4 * u * math.cos(a), 0.4 * u * math.sin(a)), 8)
            p.line(pts, red, 4)
            for (x, y) in pts[2::2]: p.line([(x, y), (x + 0.03 * math.cos(a + 1.2), y + 0.03 * math.sin(a + 1.2))], red, 2)
        p.part(ell(0, 0, 0.08, 0.08), worm, lambda d, p: [p.dot(x, y, 0.016, fleece, d) for (x, y) in ((-0.03, 0.0), (0.03, 0.02), (0.0, -0.03))], rim=0.03)
make('Fish_Pit_PompeiiWorm', pompeii_worm)

def bobbit_worm(p, side):
    # a bobbit worm: a very long worm, rainbow-sheened brown and violet in many segments with fringed sides, its tail
    # lost in a mound of pink sand, and at its head scissor jaws and five short feelers standing up like weeds
    skin, sheen, fringe, sand, jaw, feel = C('6a4a5a'), C('a880c8'), C('c89a60'), C('f0b8b8'), C('e8d8b0'), C('d8a050')
    A = _ax(side); n = 30
    pts = [A(*q) for q in path(lambda u: (-0.72 + 1.18 * u, 0.2 * math.sin(u * 6.5)), n)]
    rad = taper(n, 0.04, 0.06)
    for i in range(1, n - 1):
        for f in (1.4, -1.4): x, y = _off(pts, rad, i, f); p.dot(x, y, 0.014, fringe)
    p.part(tube(pts, rad), skin, lambda d, p: (_rings(p, pts, rad, sheen, 1, 2, 0.8, d), p.line([_off(pts, rad, i, -0.35) for i in range(n)], lit(sheen, 0.3), 2, d)), rim=0.03)
    x, y = pts[0]
    p.part(ell(x, y + (0.04 if side else 0.0), 0.18 if side else 0.15, 0.08 if side else 0.15), sand, lambda d, p: [p.dot(x + dx, y + dy, 0.01, dim(sand, 0.2), d) for (dx, dy) in ((-0.08, 0.02), (0.04, 0.05), (0.08, -0.02))], rim=0.03)
    hx, hy = pts[-1]
    for k in range(5):
        a = -math.pi / 2 + (k - 2) * 0.35 if side else math.pi / 2 + (k - 2) * 0.35
        p.line([(hx, hy), (hx + 0.14 * math.cos(a), hy + 0.14 * math.sin(a))], feel, 3)
    for s in (-1, 1):
        q0 = A(0.0, 0.0)
        a0, a1 = A(0.04, s * 0.04), A(0.12, s * 0.015)
        p.part([(hx + a0[0] * 0.3, hy + a0[1] * 0.3), (hx + a1[0], hy + a1[1]), (hx + a0[0], hy + a0[1])], jaw, rim=0.02)
make('Fish_Pit_BobbitWorm', bobbit_worm)

def pitch_lamprey(p, side):
    # a pitch lamprey: a glossy black eel-shape with no jaws, only a round sucker of a mouth ringed in pale teeth, a row
    # of seven round gill holes behind its eye, and two low fins on its back
    skin, sheen, tooth, mouth = C('2a2a34'), C('5a5a6a'), C('e8e0c8'), C('6a2a2a')
    A = _ax(side); n = 24
    pts = [A(*q) for q in path(lambda u: (-0.8 + 1.2 * u, 0.1 * math.sin(u * 5.0)), n)]
    rad = taper(n, 0.02, 0.07)
    if side:
        for (i0, i1) in ((6, 11), (13, 18)): p.part(tube([_off(pts, rad, i, -0.8) for i in range(i0, i1)], [0.03] * (i1 - i0)), skin, rim=0.02)
    p.part(tube(pts, rad), skin, lambda d, p: p.line([_off(pts, rad, i, -0.4) for i in range(2, n)], sheen, 3, d), rim=0.03)
    if side:
        for k in range(7): p.dot(0.22 + k * 0.025, 0.0, 0.008, C('8a8a96'))
        p.dot(0.32 + 0.0, -0.03, 0.012, C('c8c8d0'))
        p.part(ell(0.46, 0.02, 0.04, 0.08), skin, lambda d, p: (p.part(ell(0.47, 0.02, 0.025, 0.06), mouth, ol=False, rim=0.0), [p.dot(0.47, 0.02 + k * 0.022, 0.008, tooth, d) for k in (-2, -1, 0, 1, 2)]), rim=0.03)
    else:
        for s in (-1, 1):
            for k in range(7): p.dot(s * 0.05, 0.26 - k * 0.025, 0.007, C('8a8a96'))
        hx, hy = pts[-1]
        p.part(ell(hx, hy + 0.04, 0.08, 0.08), skin, lambda d, p: (p.part(ell(hx, hy + 0.04, 0.055, 0.055), mouth, ol=False, rim=0.0), [p.dot(hx + 0.04 * math.cos(k * math.pi / 5), hy + 0.04 + 0.04 * math.sin(k * math.pi / 5), 0.008, tooth, d) for k in range(10)]), rim=0.03)
make('Fish_Pit_PitchLamprey', pitch_lamprey)

def eelpout(p, side):
    # an eelpout: a soft pink fish like an eel with a frog's face, a broad flat head and a wide mouth, small eyes high
    # up, round fan fins behind the head, and one soft fin running round its tapering back end
    skin, fin, belly, eye = C('e8a8a0'), C('d8908a'), C('f4d4cc'), C('2a1a1a')
    A = _ax(side); n = 20
    pts = [A(*q) for q in path(lambda u: (-0.72 + 1.0 * u, 0.06 * math.sin(u * 4.0)), n)]
    rad = taper(n, 0.02, 0.11)
    if side:
        p.part(tube(pts, [r + 0.03 for r in rad]), fin, ol=False, rim=0.0)
    p.part(tube(pts, rad), skin, lambda d, p: p.line([_off(pts, rad, i, 0.55) for i in range(4, n)], belly, 4, d) if side else None, rim=0.03)
    if side:
        p.part(ell(0.38, 0.0, 0.16, 0.12, bump=lambda t: 1.0 if math.sin(t) > 0 else 0.85), skin, lambda d, p: (p.part(ell(0.4, 0.07, 0.12, 0.04), belly, ol=False, rim=0.0), p.line([(0.4, 0.04), (0.54, 0.02)], C('8a4a4a'), 3, d)), rim=0.03)
        p.part(ell(0.2, 0.06, 0.07, 0.06), fin, rim=0.02)
        p.dot(0.44, -0.08, 0.02, eye, ol=C('f4e8a0'))
    else:
        for s in (-1, 1): p.part(ell(s * 0.16, 0.18, 0.08, 0.06), fin, rim=0.02)
        p.part(ell(0.0, 0.38, 0.16, 0.14), skin, rim=0.03)
        for s in (-1, 1): p.dot(s * 0.07, 0.42, 0.018, eye, ol=C('f4e8a0'))
make('Fish_Pit_Eelpout', eelpout)

def shipworm(p, side):
    # a shipworm: not a worm but a clam, a long soft pale grey-pink body with a pair of small white ridged shells at its
    # head that it bores with, and at the tail two little siphons and two hard feathery pallets that close its hole
    skin, shell, ridge, pallet = C('e8d4cc'), C('f4f0e8'), C('c8c0b4'), C('a8968a')
    A = _ax(side); n = 22
    pts = [A(*q) for q in path(lambda u: (-0.66 + 1.0 * u, 0.12 * math.sin(u * 4.5 + 0.5)), n)]
    rad = taper(n, 0.035, 0.06)
    p.part(tube(pts, rad), skin, lambda d, p: p.line([_off(pts, rad, i, 0.0) for i in range(n)], dim(skin, 0.12), 3, d), rim=0.03)
    x, y = pts[0]
    for s in (-1, 1):
        e = A(-0.8, s * 0.06)
        p.line([(x, y), (e[0], e[1])], skin, 5)
        p.part(ell(e[0], e[1], 0.025, 0.025), pallet, rim=0.02)
    hx, hy = A(0.4, 0.0)
    for s in (-1, 1):
        c = A(0.42, s * 0.05)
        p.part(ell(c[0], c[1], 0.07, 0.07), shell, lambda d, p, c=c: [p.line([(c[0], c[1]), (c[0] + 0.06 * math.cos(a), c[1] + 0.06 * math.sin(a))], ridge, 2, d) for a in [k * math.pi / 4 for k in range(8)]], rim=0.03)
make('Fish_Pit_Shipworm', shipworm)

def pearlfish(p, side):
    # a pearlfish: a thin clear fish like a glass eel, pointed at the tail, its silver gut showing through it near the
    # front; this one has half its tail coated in pearl from a clam that closed on it
    glass, gut, pearl, eye = C('d8e8ec'), C('a8b8c8'), C('f8f0f4'), C('2a2a30')
    A = _ax(side); n = 22
    pts = [A(*q) for q in path(lambda u: (-0.66 + 1.1 * u, 0.08 * math.sin(u * 5.0)), n)]
    rad = taper(n, 0.006, 0.06)
    p.part(tube(pts, rad), glass, lambda d, p: p.line([_off(pts, rad, i, 0.2) for i in range(n - 9, n - 2)], gut, 5, d), rim=0.03)
    for i in range(0, 7): x, y = pts[i]; p.dot(x, y, rad[i] + 0.016, pearl, ol=C('c8b8c0'))
    x, y = pts[3]; p.dot(x - 0.008, y - 0.008, 0.008, C('ffffff'))
    hx, hy = pts[-1]
    if side: p.dot(hx - 0.02, hy - 0.02, 0.018, eye)
    else:
        for s in (-1, 1): p.dot(hx + s * 0.03, hy - 0.02, 0.014, eye)
make('Fish_Pit_Pearlfish', pearlfish)

# ------------------------------------------------------------------ art overhaul, art-only round 11 (9 Dec): long bodies, crabs, snails
def glass_eel(p, side):
    # a glass eel: a young eel so clear only its black eyes and its spine show, a little shoal of them slipping past
    clear, spine, eye = C('cfe0e6'), C('8aa0b0'), C('0a0a0a')
    A = _ax(side)
    for k, (da, do, L) in enumerate(((0.0, 0.0, 1.0), (-0.24, 0.24, 0.8), (0.14, -0.26, 0.75))):
        n = 16
        pts = [A(*q) for q in path(lambda u, k=k: (da - 0.55 * L + 1.0 * L * u, do + 0.05 * math.sin(u * 7 + k)), n)]
        rad = taper(n, 0.008, 0.03 * L + 0.006)
        p.part(tube(pts, rad), clear, ol=False, rim=0.0)
        p.line(pts[1:-1], spine, 2)
        x, y = pts[-1]; p.dot(x, y, 0.016 * L + 0.004, eye)
make('Fish_Pit_GlassEel', glass_eel)

def pearl_dragon(p, side):
    # a pearl dragon: a slender little sea dragon with scales of mother-of-pearl, pink and blue and white, a long tube
    # snout, a curled tail, little clear fins, and a round crop bulging with pearls
    pearl, pink, blue, fin, crop = C('ece4ec'), C('f0b8cc'), C('a8c8f0'), C('dceef4'), C('f8f4f0')
    A = _ax(side); n = 24
    pts = [A(*q) for q in path(lambda u: (-0.2 + 0.62 * u if u > 0.3 else -0.2 - 0.16 * math.sin((0.3 - u) / 0.3 * math.pi * 1.2), (0.12 * (1 - math.cos((0.3 - u) / 0.3 * math.pi * 1.2)) if u < 0.3 else 0.0) + 0.06 * math.sin(u * 3)), n)]
    rad = [0.015 + 0.05 * math.sin(min(1.0, i / float(n - 1)) * math.pi) ** 0.7 for i in range(n)]
    for i in (12, 17): x, y = _off(pts, rad, i, -1.3); p.part(ell(x, y, 0.04, 0.03, 0.4), fin, ol=False, rim=0.0)
    p.part(tube(pts, rad), pearl, lambda d, p: [p.dot(*(_off(pts, rad, i, f) + (0.014, (pink, blue)[(i + int(f * 4)) % 2], d))) for i in range(4, n - 2) for f in (-0.4, 0.4)], rim=0.03)
    x, y = _off(pts, rad, 16, 0.9)
    p.part(ell(x, y, 0.06, 0.06), crop, lambda d, p: [p.dot(x + dx, y + dy, 0.016, C('f4e8f0'), d, ol=C('c8b8c8')) for (dx, dy) in ((-0.02, -0.01), (0.02, 0.01), (0.0, 0.025))], rim=0.03)
    hx, hy = pts[-1]
    a = A(0.0, 0.0)
    p.part(tube([(hx, hy), A(0.56, 0.0), A(0.66, 0.0)], [0.03, 0.022, 0.02]), pearl, ol=False, rim=0.0)
    p.part(ell(hx, hy, 0.05, 0.045), pearl, rim=0.03)
    if side: p.dot(hx + 0.01, hy - 0.015, 0.014, C('1a1a2a'))
    else:
        for s in (-1, 1): p.dot(hx + s * 0.035, hy, 0.012, C('1a1a2a'))
make('Fish_Pit_PearlDragon', pearl_dragon)

def leviathan_calf(p, side):
    # a leviathan calf: a young leviathan only as long as a boat, chubbier than its mother, black banded in bright gold
    # rings, a short round head with big bright eyes, and little fin-frills behind its head
    skin, gold, eye, frill = C('22222c'), C('e8c050'), C('ffd860'), C('c8a040')
    A = _ax(side); n = 26
    pts = [A(*q) for q in path(lambda u: (-0.66 + 1.0 * u, 0.18 * math.sin(u * 5.0) * (1 - 0.6 * u)), n)]
    rad = [0.03 + 0.07 * (i / float(n - 1)) ** 0.7 for i in range(n)]
    for s in (-1, 1): x, y = _off(pts, rad, n - 3, s * 1.3); p.part(ell(x, y, 0.045, 0.03, 0.5 * s), frill, rim=0.02)
    p.part(tube(pts, rad), skin, lambda d, p: _rings(p, pts, rad, gold, 3, 5, 0.95, d, 2), rim=0.03)
    hx, hy = A(0.4, 0.0)
    p.part(ell(hx, hy, 0.13, 0.12), skin, lambda d, p: p.line([A(0.34, 0.08 if side else -0.1), A(0.34, -0.08 if side else 0.1)], gold, 5, d), rim=0.03)
    for s in ((1,) if side else (-1, 1)):
        x, y = A(0.44, -0.04 if side else s * 0.06)
        p.dot(x, y, 0.035, eye, ol=OL); p.dot(x + 0.006, y, 0.016, C('1a1a1a')); p.dot(x + 0.012, y - 0.012, 0.007, C('ffffff'))
make('Fish_Pit_LeviathanCalf', leviathan_calf)

def bookworm(p, side):
    # a bookworm: a pale cream worm as long as a person, ringed, with lines of dark ink words showing through its skin,
    # and a little round head with a mouth for paper
    skin, ink, ring = C('f0e6cc'), C('3a3040'), C('d8ccb0')
    A = _ax(side); n = 24
    pts = [A(*q) for q in path(lambda u: (-0.64 + 1.06 * u, 0.16 * math.sin(u * 4.5 + 0.4)), n)]
    rad = taper(n, 0.05, 0.08)
    def words(d, p):
        _rings(p, pts, rad, ring, 3, 2, 0.95, d, 2)
        for f in (-0.45, 0.0, 0.45):
            for i in range(2, n - 2):
                if (i * 7 + int(f * 10)) % 5 == 0: continue
                a, b = _off(pts, rad, i, f), _off(pts, rad, i + 1, f)
                p.line([a, ((a[0] + b[0]) / 2.0 * 1.0 + 0.3 * (b[0] - a[0]) * 0, (a[1] + b[1]) / 2.0)], ink, 2, d)
    p.part(tube(pts, rad), skin, words, rim=0.03)
    hx, hy = A(0.46, 0.0)
    p.part(ell(hx, hy, 0.07, 0.07), lit(skin, 0.1), lambda d, p: p.dot(*(A(0.51, 0.0) + (0.018, C('6a5040'), d))), rim=0.03)
make('Fish_Pit_Bookworm', bookworm)

def floater(p, side):
    # a floater: a pale see-through thread of a thing, eel-long, with little clear knots along it, like the squiggles
    # that drift across your sight against a bright sky
    thread, knot, rim_ = C('d8e4ea'), C('eef4f8'), C('a8bcc8')
    A = _ax(side); n = 30
    pts = [A(*q) for q in path(lambda u: (-0.7 + 1.4 * u, 0.2 * math.sin(u * 6.0) + 0.06 * math.sin(u * 17)), n)]
    p.line(pts, rim_, 7); p.line(pts, thread, 4)
    for i in (4, 9, 13, 19, 24, 27):
        x, y = pts[i]; r = 0.03 + 0.012 * (i % 3)
        p.dot(x, y, r, knot, ol=rim_); p.dot(x - r * 0.3, y - r * 0.3, r * 0.3, C('ffffff'))
make('Fish_Pit_Floater', floater)

def bars_eel(p, side):
    # a bars eel: a long thin straight eel banded black and dull silver like a cage bar, lying stiff and still, with
    # a narrow head and a small pale eye
    silver, black, eye = C('9aa0a8'), C('1e2026'), C('d8d8c8')
    A = _ax(side); n = 22
    pts = [A(*q) for q in path(lambda u: (-0.78 + 1.4 * u, 0.012 * math.sin(u * 3)), n)]
    rad = [0.05 if i < n - 3 else 0.055 for i in range(n)]; rad[0] = 0.02; rad[1] = 0.04
    p.part(tube(pts, rad), silver, rim=0.03)
    for i in range(1, n - 3, 3): p.part(tube(pts[i:i + 2], [rad[i] * 0.85, rad[i + 1] * 0.85]), black, ol=False, rim=0.0)
    hx, hy = A(0.64, 0.0)
    p.part(ell(hx, hy, 0.08 if side else 0.055, 0.055 if side else 0.08), silver, rim=0.03)
    for s in ((1,) if side else (-1, 1)): x, y = A(0.65, -0.015 if side else s * 0.02); p.dot(x, y, 0.012, eye, ol=OL)
make('Fish_Pit_BarsEel', bars_eel)

def lid_crab(p, side):
    # a lid crab: an eyelid-pink crab blotched red like a sore eye, the front of its shell a curved lid with a fringe of
    # dark lashes along its edge, drawn half-closed over its eyes; heavy pink claws
    shell, blot, lash, claw = C('f0a8a0'), C('d84a4a'), C('2a1a1a'), C('e89088')
    if side:
        stubs(p, [(-0.18, 0.16), (0.0, 0.18), (0.16, 0.16)], [(-0.1, 0.15), (0.08, 0.16)], dim(shell, 0.1), (0.04, 0.05))
        p.part(ell(0.0, 0.04, 0.32, 0.16), shell, lambda d, p: [p.dot(x, y, r, blot, d) for (x, y, r) in ((-0.16, -0.02, 0.04), (0.0, -0.06, 0.03), (-0.04, 0.06, 0.025))], rim=0.03)
        p.part(ell(0.26, -0.02, 0.1, 0.09, 0.0, 32, -math.pi / 2, math.pi / 2), shell, rim=0.03)
        for k in range(5): a = -1.3 + k * 0.6; x, y = 0.26 + 0.1 * math.cos(a), -0.02 + 0.09 * math.sin(a); p.line([(x, y), (x + 0.04 * math.cos(a), y + 0.04 * math.sin(a) + 0.02)], lash, 2)
        p.part(ell(0.38, 0.1, 0.1, 0.07, 0.2), claw, rim=0.03)
    else:
        stubs(p, [(sx * 0.32, y) for sx in (-1, 1) for y in (-0.12, 0.0, 0.12)], [], dim(shell, 0.1), (0.06, 0.035))
        p.part(ell(0, 0, 0.32, 0.26), shell, lambda d, p: [p.dot(x, y, r, blot, d) for (x, y, r) in ((-0.12, -0.06, 0.05), (0.1, -0.1, 0.04), (0.08, 0.04, 0.03), (-0.16, 0.08, 0.03))], rim=0.03)
        p.part(ell(0, 0.2, 0.22, 0.1, 0.0, 40, 0.0, math.pi) + [(-0.22, 0.2)], lit(shell, 0.1), rim=0.03)
        for k in range(9): a = 0.25 + k * 0.33; x, y = 0.22 * math.cos(a), 0.2 + 0.1 * math.sin(a); p.line([(x, y), (x * 1.12, y + 0.04)], lash, 2)
        for s in (-1, 1): p.part(ell(s * 0.22, 0.38, 0.1, 0.08), claw, rim=0.03)
make('Fish_Pit_LidCrab', lid_crab)

def peanut_crab(p, side):
    # a peanut crab: a little pale tan crab, its shell knobbly and pinched in the middle like a monkey nut, crusted
    # with tiny bobbles of pink, yellow and blue like sugared peanuts
    shell, net, bob = C('d8b888'), C('b89868'), [C('f0a0c0'), C('f0e070'), C('a0c8f0'), C('f8f0e8')]
    def deco(d, p, pts):
        import random
        r = random.Random(77)
        for i in range(14): x, y = r.choice(pts); p.dot(x * 0.75, y * 0.75 + (0.04 * 0.25 if side else 0.0), 0.016, bob[i % 4], d)
    if side:
        stubs(p, [(-0.16, 0.14), (0.0, 0.15), (0.14, 0.14)], [(-0.08, 0.13), (0.07, 0.14)], dim(shell, 0.1), (0.035, 0.045))
        body = ell(-0.13, 0.02, 0.16, 0.12) ; body2 = ell(0.12, 0.02, 0.16, 0.12)
        p.part(body, shell, lambda d, p: deco(d, p, body), rim=0.03); p.part(body2, shell, lambda d, p: deco(d, p, body2), rim=0.03)
        p.part(ell(0.3, 0.08, 0.06, 0.05), shell, rim=0.03); p.dot(0.2, -0.08, 0.016, C('1a1a1a'), ol=OL)
    else:
        stubs(p, [(sx * 0.22, y) for sx in (-1, 1) for y in (-0.12, 0.0, 0.12)], [], dim(shell, 0.1), (0.05, 0.03))
        b1 = ell(0, -0.12, 0.2, 0.15); b2 = ell(0, 0.12, 0.2, 0.15)
        p.part(b1, shell, lambda d, p: deco(d, p, b1), rim=0.03); p.part(b2, shell, lambda d, p: deco(d, p, b2), rim=0.03)
        for s in (-1, 1): p.part(ell(s * 0.12, 0.32, 0.06, 0.05), shell, rim=0.03); p.dot(s * 0.05, 0.26, 0.015, C('1a1a1a'), ol=OL)
make('Fish_Pit_PeanutCrab', peanut_crab)

def _snail(p, side, shell, foot, kind='coil', spiral=None, shell_deco=None, foot_deco=None, tent=None, size=1.0, foot_len=0.42):
    # a sea snail: a foot along the floor with two feelers at the front, and the shell on top of it.
    # kind: 'coil' (a round whorled shell), 'cone' (a tall spired conch), 'dome' (a smooth cowrie dome)
    sp = spiral or dim(shell, 0.25); tc = tent or foot; s = size
    if side:
        p.part(ell(0.0, 0.14, foot_len, 0.06), foot, foot_deco, rim=0.03)
        for a in (-0.5, -0.9): p.part(tube([(foot_len - 0.04, 0.1), (foot_len + 0.1 * math.cos(a), 0.1 + 0.16 * math.sin(a))], [0.016, 0.008]), tc, ol=False, rim=0.0)
        if kind == 'coil':
            pts = ell(-0.04, -0.06, 0.26 * s, 0.22 * s)
            p.part(pts, shell, lambda d, p: (p.line(path(lambda u: (-0.04 + 0.22 * s * (1 - u) * math.cos(u * 12.5), -0.06 + 0.19 * s * (1 - u) * math.sin(u * 12.5)), 50), sp, 3, d), shell_deco and shell_deco(d, p)), rim=0.03)
        elif kind == 'cone':
            pts = [(0.24, 0.1), (0.2, -0.12), (0.0, -0.2), (-0.26, -0.24 * s), (-0.5 * s, -0.36 * s), (-0.3, -0.04), (-0.18, 0.1)]
            p.part(pts, shell, lambda d, p: ([p.line([(x, -0.22 + 0.1 * k * 0), (x + 0.1, 0.08)], sp, 3, d) for k, x in enumerate((-0.4, -0.26, -0.1, 0.06))], shell_deco and shell_deco(d, p)), rim=0.03)
        else:
            p.part(ell(-0.02, 0.0, 0.32 * s, 0.18 * s, 0.0, 40, math.pi, 2 * math.pi) + [(0.3 * s, 0.1), (-0.34 * s, 0.1)], shell, lambda d, p: shell_deco and shell_deco(d, p), rim=0.03)
    else:
        p.part(ell(0, 0.0, 0.16, foot_len), foot, foot_deco, rim=0.03)
        for k in (-1, 1): p.part(tube([(k * 0.04, foot_len - 0.04), (k * 0.1, foot_len + 0.1)], [0.016, 0.008]), tc, ol=False, rim=0.0)
        if kind == 'coil':
            p.part(ell(0, -0.04, 0.22 * s, 0.24 * s), shell, lambda d, p: (p.line(path(lambda u: (0.2 * s * (1 - u) * math.cos(u * 12.5), -0.04 + 0.22 * s * (1 - u) * math.sin(u * 12.5)), 50), sp, 3, d), shell_deco and shell_deco(d, p)), rim=0.03)
        elif kind == 'cone':
            p.part([(0.0, 0.28), (0.2, 0.08), (0.14, -0.2), (0.0, -0.5 * s), (-0.14, -0.2), (-0.2, 0.08)], shell, lambda d, p: ([p.line([(-0.16 + k * 0.02, y), (0.16 - k * 0.02, y)], sp, 3, d) for k, y in enumerate((0.1, -0.06, -0.2, -0.32))], shell_deco and shell_deco(d, p)), rim=0.03)
        else:
            p.part(ell(0, -0.02, 0.2 * s, 0.34 * s), shell, lambda d, p: shell_deco and shell_deco(d, p), rim=0.03)

def pitch_conch(p, side):
    # a pitch conch: a sea snail with a tall spired shell as black and glossy as tar, a white gloss along it, and a
    # bright orange foot that slides over the tar without sticking
    shell, gloss, foot = C('1a1a1e'), C('6a6a78'), C('f08a2a')
    _snail(p, side, shell, foot, 'cone', spiral=C('3a3a44'), shell_deco=lambda d, p: p.line([(-0.36, -0.22), (0.1, -0.14)] if side else [(-0.08, -0.36), (-0.1, 0.16)], gloss, 5, d))
make('Fish_Pit_PitchConch', pitch_conch)

def scaly_foot(p, side):
    # a scaly-foot snail: a round shell plated in dark iron, rusty at its seams, and a red foot armoured all over with
    # overlapping black iron scales
    shell, rust, foot, scale = C('3a3c42'), C('a8582a'), C('c82a2a'), C('2a2a30')
    def scales(d, p):
        for k in range(14):
            x, y = ((-0.36 + k * 0.055, 0.15) if side else ((-0.08 if k % 2 else 0.08), -0.36 + k * 0.055))
            p.part(ell(x, y, 0.03, 0.025), scale, lambda dd, pp: None, rim=0.015)
    _snail(p, side, shell, foot, 'coil', spiral=rust, foot_deco=scales, shell_deco=lambda d, p: [p.dot(x, y, 0.012, C('8a8c94'), d) for (x, y) in (((-0.2, -0.14), (0.08, -0.16), (-0.1, 0.04), (0.1, 0.0)) if side else ((-0.12, -0.12), (0.1, -0.14), (0.12, 0.08), (-0.1, 0.1)))])
make('Fish_Pit_ScalyFoot', scaly_foot)

def money_cowrie(p, side):
    # a money cowrie: a smooth glossy shell the pale cream of old ivory, with its soft brown mantle spreading up over the
    # sides of it from below, dotted with little feelers; from above, the shell's slit shows down the middle
    shell, mantle, gloss, foot = C('f0e4c4'), C('8a5a3a'), C('fffaf0'), C('a87050')
    def deco(d, p):
        if side:
            p.part([(-0.32, 0.06), (-0.2, -0.04), (0.0, -0.02), (0.2, -0.06), (0.3, 0.06)], mantle, ol=False, rim=0.0)
            for x in (-0.22, -0.1, 0.04, 0.16): p.dot(x, 0.0, 0.01, C('d8b890'), d)
            p.line([(-0.16, -0.12), (0.1, -0.14)], gloss, 4, d)
        else:
            for s in (-1, 1): p.part(ell(s * 0.18, -0.02, 0.06, 0.3), mantle, ol=False, rim=0.0)
            p.line([(0.0, -0.3), (0.0, 0.28)], C('a89070'), 3, d)
            for k in range(9): p.line([(-0.025, -0.24 + k * 0.06), (0.025, -0.24 + k * 0.06)], C('a89070'), 2, d)
            p.line([(-0.1, -0.16), (-0.08, 0.14)], gloss, 4, d)
    _snail(p, side, shell, foot, 'dome', shell_deco=deco, foot_len=0.36)
make('Fish_Pit_Cowrie', money_cowrie)

def paper_argonaut(p, side):
    # a paper argonaut: a small soft octopus riding in the round white shell she makes herself, ribbed and fine as paper,
    # with a keel of little knobs along its edge, her eggs inside it and her arms folded out over the rim
    paper, rib, knob, skin, egg = C('f8f4ec'), C('d8d0c0'), C('e8dcc8'), C('d88a8a'), C('f4e8b8')
    if side:
        for k in range(4): p.part(tube(path(lambda u, k=k: (0.18 + 0.28 * u, -0.08 + k * 0.05 + 0.04 * math.sin(u * 4 + k)), 10), taper(10, 0.03, 0.008)), skin, ol=False, rim=0.0)
        p.part(ell(-0.06, 0.0, 0.3, 0.26), paper, lambda d, p: ([p.line(path(lambda u, a=a: (-0.06 + 0.28 * math.cos(a) * (1 - 0.6 * u), 0.24 * math.sin(a) * (1 - 0.6 * u)), 8), rib, 3, d) for a in [k * math.pi / 7 + 0.2 for k in range(14)]],
                                                       p.part(ell(-0.12, 0.02, 0.09, 0.08), C('ece4d4'), ol=False, rim=0.0)), rim=0.03)
        for k in range(9): a = math.pi * (1.1 + k * 0.1); p.dot(-0.06 + 0.3 * math.cos(a), 0.26 * math.sin(a), 0.016, knob, ol=OL)
        p.part(ell(0.18, -0.04, 0.1, 0.09), skin, rim=0.03)
        p.dot(0.2, -0.06, 0.018, C('1a1a1a'), ol=C('f0d8a0'))
    else:
        for s in (-1, 1): p.part(tube([(s * 0.06, 0.24), (s * 0.18, 0.42)], [0.03, 0.01]), skin, ol=False, rim=0.0)
        p.part(ell(0, -0.04, 0.16, 0.34), paper, lambda d, p: [p.line([(-0.15, y), (0.15, y)], rib, 2, d) for y in [-0.3 + k * 0.06 for k in range(10)]], rim=0.03)
        for y in [-0.32 + k * 0.06 for k in range(10)]: p.dot(0.0, y, 0.014, knob, ol=OL)
        for (x, y) in ((-0.06, 0.1), (0.05, 0.12), (0.0, 0.06)): p.dot(x, y, 0.02, egg)
        p.part(ell(0, 0.24, 0.1, 0.08), skin, rim=0.03)
        for s in (-1, 1): p.dot(s * 0.06, 0.26, 0.016, C('1a1a1a'), ol=C('f0d8a0'))
make('Fish_Pit_PaperArgonaut', paper_argonaut)

def clockwork_snail(p, side):
    # a clockwork snail: a big sea snail whose round shell has turned to polished brass, ringed with clock marks like a
    # dial, with a toothed gear edge and two hands; a grey-green foot
    brass, dark, hi, foot = C('d8a840'), C('8a6420'), C('fff0b0'), C('8a9a88')
    def dial(d, p, cx, cy, r):
        for k in range(12):
            a = k * math.pi / 6
            p.line([(cx + r * 0.78 * math.cos(a), cy + r * 0.78 * math.sin(a)), (cx + r * 0.92 * math.cos(a), cy + r * 0.92 * math.sin(a))], dark, 3, d)
        p.line([(cx, cy), (cx, cy - r * 0.55)], dark, 4, d); p.line([(cx, cy), (cx + r * 0.4, cy + r * 0.12)], dark, 4, d)
        p.dot(cx - r * 0.35, cy - r * 0.35, r * 0.12, hi, d)
    cx, cy, r = (-0.04, -0.06, 0.24) if side else (0.0, -0.04, 0.24)
    for k in range(16):
        a = k * math.pi / 8
        p.part(ell(cx + (r + 0.02) * math.cos(a), cy + (r + 0.02) * math.sin(a), 0.03, 0.03), dark, rim=0.015)
    _snail(p, side, brass, foot, 'coil', spiral=brass, shell_deco=lambda d, p: dial(d, p, cx, cy, r))
make('Fish_Pit_ClockworkSnail', clockwork_snail)

def flamboyant_cuttle(p, side):
    # a flamboyant cuttlefish: a small dark cuttlefish that walks on its arms, flashing in waves of purple, yellow and
    # white, with bright yellow-tipped arms and frilled fin edges
    skin, purple, yellow, white, arm = C('4a2a3a'), C('b048c8'), C('f8d040'), C('f8f0f0'), C('e86a5a')
    if side:
        for k in range(3): p.part(tube([(0.2 + k * 0.04, 0.06), (0.28 + k * 0.05, 0.22), (0.3 + k * 0.06, 0.26)], [0.03, 0.02, 0.014]), arm, ol=False, rim=0.0); p.dot(0.3 + k * 0.06, 0.26, 0.014, yellow)
        p.part(ell(-0.04, 0.0, 0.32, 0.15), yellow, rim=0.02)
        p.part(ell(-0.04, 0.0, 0.28, 0.12), skin, lambda d, p: ([p.line(path(lambda u, x=x: (x + 0.03 * math.sin(u * 6), -0.11 + 0.22 * u), 8), c, 6, d) for x, c in ((-0.22, purple), (-0.12, white), (-0.02, purple), (0.08, white))]), rim=0.03)
        p.dot(0.18, -0.04, 0.03, C('f8e8a0'), ol=OL); p.dot(0.185, -0.04, 0.012, C('1a1a1a'))
    else:
        for k in range(6):
            x = -0.1 + k * 0.04
            p.part(tube([(x, 0.28), (x * 1.5, 0.46)], [0.025, 0.012]), arm, ol=False, rim=0.0); p.dot(x * 1.5, 0.46, 0.014, yellow)
        p.part(ell(0, 0, 0.17, 0.33), yellow, rim=0.02)
        p.part(ell(0, 0, 0.14, 0.3), skin, lambda d, p: [p.line(path(lambda u, y=y: (-0.13 + 0.26 * u, y + 0.03 * math.sin(u * 6)), 8), c, 6, d) for y, c in ((-0.2, purple), (-0.08, white), (0.04, purple), (0.16, white))], rim=0.03)
        for s in (-1, 1): p.dot(s * 0.11, 0.22, 0.026, C('f8e8a0'), ol=OL)
make('Fish_Pit_FlamboyantCuttle', flamboyant_cuttle)
