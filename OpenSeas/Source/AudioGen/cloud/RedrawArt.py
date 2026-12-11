# Hand-drawn animal pictures for the 46 fish items from other mods (Biomes! Caverns, Dead Man's Switch / Alpha mods,
# VCE Fishing, Odyssey fishing) that had no proper animal picture: until now they showed a guessed fish or the item
# icon. Each is drawn here by hand after its own item picture (Design/fish-redraw/items/<defName>.png), in the look of
# the cesspit creatures (CreatureArt.py / Bestiary.py: flat colour, dark outline, light from the upper left).
# Writes Textures/OpenSeas/FishAnimal/<def>_east/_south/_north.png (224 px) only; the other mods' item pictures are
# never touched. Run from the mod's root:
#   python Source/AudioGen/cloud/RedrawArt.py                      (every creature)
#   python Source/AudioGen/cloud/RedrawArt.py BMT_Rocktooth ...    (some of them)
#   python Source/AudioGen/cloud/RedrawArt.py sheet out.png [...]  (also a sheet: reference, east, south, north)
#   python Source/AudioGen/cloud/RedrawArt.py fill [...]           (prints FishFillData.cs lines for them)
import math, os, sys, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from PIL import Image, ImageDraw, ImageOps
from CreatureArt import C, lit, dim, ell, tube, path, taper, spindle, turn, move, flipx, swapxy, hump, Pic, OL, W
from Bestiary import Body, blob, caudal, dorsal, side_fin, fisheye, teeth, mix

ANIMAL = 'Textures/OpenSeas/FishAnimal/'
REF = 'Design/fish-redraw/items/'
ART = {}

def reg(name, draw, scale=0.46, flat=False):
    # draw(p, side): side True = from the side, head right (east); False = from above, head down (south).
    # flat: seen from above in every view (rays, flatfish, crabs): east is the top view turned head right.
    ART[name] = (draw, scale, flat)

def body(p, side, B, skin, deco=None, rim=0.1):
    p.part(B.side_pts() if side else B.top_pts(), skin, deco, rim=rim)

def belly(d, p, B, side, col, v0=0.15, t0=0.0, t1=1.0):
    # a paler belly: the lower part of the side view
    if not side: return
    M = B.M(True)
    n = 30
    vf = v0 if callable(v0) else (lambda t: v0)
    up = [M(t0 + (t1 - t0) * i / float(n - 1), vf(t0 + (t1 - t0) * i / float(n - 1))) for i in range(n)]
    dn = [M(t0 + (t1 - t0) * i / float(n - 1), 1.2) for i in range(n)]
    d.polygon(p.Q(up + dn[::-1]), fill=col)

def back(d, p, B, side, col, v1=-0.2, t0=0.0, t1=1.0):
    # a darker back: the upper part of the side view, the middle band from above
    M = B.M(side)
    n = 30
    if side:
        up = [M(t0 + (t1 - t0) * i / float(n - 1), -1.2) for i in range(n)]
        dn = [M(t0 + (t1 - t0) * i / float(n - 1), v1) for i in range(n)]
    else:
        up = [M(t0 + (t1 - t0) * i / float(n - 1), -0.55) for i in range(n)]
        dn = [M(t0 + (t1 - t0) * i / float(n - 1), 0.55) for i in range(n)]
    d.polygon(p.Q(up + dn[::-1]), fill=col)

def scatter(d, p, B, side, seed, n, rr, col, t=(0.08, 0.92), v=(-0.8, 0.8)):
    M = B.M(side)
    r = random.Random(seed)
    for i in range(n):
        x, y = M(r.uniform(*t), r.uniform(*v))
        p.dot(x, y, r.uniform(*rr), col, d)

def blind_eye(p, x, y, r, col):
    # a blind cave fish's eye: a pale, milky scar with no pupil
    p.dot(x, y, r, col, ol=dim(col, 0.45))

# ======================================================================== shared body plans (each creature tunes its own)
def shrimp(p, side, shell, dark, R=0.38, span=0.75, eye=(12, 12, 16, 255), feeler=None, leg=None, gut=None, fan=None, stripes=None):
    # a shrimp or prawn: a carapace with a spike over the eyes, the tail curled under in an arc of shell rings, a fan at
    # its end, thin legs, long feelers swept back
    feeler = feeler or dim(shell, 0.15)
    leg = leg or dim(shell, 0.12)
    fan = fan or shell
    if side:
        cx, cy = 0.02, -0.06 + R
        n = 6
        segs = []
        for k in range(n + 1):
            a = -math.pi / 2 - math.pi * span * k / float(n)
            segs.append((cx + R * 1.05 * math.cos(a), cy + R * math.sin(a), 0.15 - 0.075 * k / float(n), a))
        for i in range(2):
            p.line(path(lambda u, i=i: (0.58 - 1.45 * u, -0.06 - 0.42 * math.sin(u * 2.2) - i * 0.06), 24), feeler, 4)
        for k in range(5):
            x = 0.46 - k * 0.08
            p.line([(x, 0.06), (x - 0.03, 0.22), (x - 0.07, 0.3)], leg, 5)
        for k in range(1, n):
            x, y, r, a = segs[k]
            p.line([(x, y), (x + 0.12 * math.cos(a + math.pi / 2) * 0.6, y + 0.12 * math.sin(a + math.pi / 2) * 0.6)], leg, 4)
        x, y, r, a = segs[-1]
        ta = a - math.pi / 2
        for da in (-0.45, 0.0, 0.45):
            q = ta + da
            p.part(ell(x + 0.12 * math.cos(q), y + 0.12 * math.sin(q), 0.13, 0.045, q, 32), fan, rim=0.04)
        for k in range(n, -1, -1):
            x, y, r, a = segs[k]
            def dk(d, p, k=k, x=x, y=y, r=r):
                if stripes and k % 2 == 0: p.dot(x, y, r * 0.55, stripes, d)
            p.part(ell(x, y, r * 0.85, r, a, 40), shell, dk, rim=0.05)
        def dc(d, p):
            if gut: p.line([(0.08, 0.0), (0.46, 0.02)], gut, 9, d)
            p.line([(0.12, -0.13), (0.1, 0.1)], dark, 4, d)
        p.part(spindle(0.0, 0.6, lambda t: 0.15 * hump(t, 0.35, 0.7) + 0.02, lambda t: 0.11 * hump(t, 0.35, 0.7) + 0.02), shell, dc, rim=0.05)
        p.part([(0.48, -0.08), (0.84, -0.13), (0.5, -0.02)], dim(shell, 0.08), rim=0.04)
        p.line([(0.5, -0.05), (0.56, -0.1)], OL, 5)
        p.dot(0.565, -0.105, 0.034, eye, ol=OL)
        p.dot(0.555, -0.115, 0.01, (255, 255, 255, 230))
    else:
        for s in (-1, 1):
            p.line(path(lambda u, s=s: (s * (0.05 + 0.5 * u), 0.62 + 0.34 * u - 0.12 * u * u), 20), feeler, 4)
            for k in range(5):
                y = 0.42 - k * 0.09
                p.line([(s * 0.08, y), (s * 0.24, y + 0.05), (s * 0.3, y + 0.1)], leg, 5)
        for a in (-0.55, 0.0, 0.55):
            p.part(ell(a * 0.2, -0.78, 0.07, 0.17, a * 0.7, 32), fan, rim=0.04)
        for k in range(6):
            y = -0.64 + k * 0.11
            def dk(d, p, k=k, y=y):
                if stripes and k % 2 == 0: p.dot(0, y, 0.04, stripes, d)
            p.part(ell(0, y, 0.08 + k * 0.014, 0.075, 0, 40), shell, dk, rim=0.05)
        def dc(d, p):
            if gut: p.line([(0, 0.06), (0, 0.48)], gut, 9, d)
        p.part(ell(0, 0.3, 0.16, 0.3), shell, dc, rim=0.05)
        p.part([(-0.04, 0.56), (0, 0.84), (0.04, 0.56)], dim(shell, 0.08), rim=0.04)
        for s in (-1, 1):
            p.dot(s * 0.11, 0.56, 0.036, eye, ol=OL)

def crab(p, shell, leg, claw=None, rx=0.42, ry=0.31, claw_k=1.0, deco=None, eye=(12, 12, 16, 255), bumps=None):
    # a crab from above, claws toward the bottom (its front)
    claw = claw or shell
    for s in (-1, 1):
        for i in range(4):
            ry0 = -0.16 + i * 0.1
            knee = (s * (rx + 0.24 + 0.04 * i), ry0 - 0.12 + i * 0.05)
            tip = (s * (rx + 0.46 - 0.03 * i), ry0 + 0.08 + i * 0.07)
            sp = [(s * rx * 0.7, ry0), ((s * rx * 0.7 + knee[0]) / 2, (ry0 + knee[1]) / 2 - 0.02), knee, ((knee[0] + tip[0]) / 2 + s * 0.02, (knee[1] + tip[1]) / 2), tip]
            p.part(tube(sp, [0.05, 0.048, 0.042, 0.03, 0.014]), leg, rim=0.05)
    for s in (-1, 1):
        k = claw_k
        p.part(tube([(s * 0.2, ry * 0.6), (s * 0.34, ry + 0.02), (s * 0.33, ry + 0.1)], [0.07, 0.065, 0.07]), leg, rim=0.05)
        cx, cy = s * 0.3, ry + 0.2
        p.part(tube([(cx + s * 0.06 * k, cy + 0.08 * k), (s * 0.44, cy + 0.2 * k), (s * 0.36, cy + 0.33 * k)], taper(3, 0.065 * k, 0.016)), claw, rim=0.06)
        p.part(tube([(cx - s * 0.04 * k, cy + 0.08 * k), (s * 0.2, cy + 0.2 * k), (s * 0.22, cy + 0.3 * k)], taper(3, 0.055 * k, 0.014)), claw, rim=0.06)
        p.part(ell(cx, cy, 0.16 * k, 0.13 * k, s * 0.5), claw)
        p.dot(cx - 0.04 * s, cy - 0.03, 0.025, lit(claw, 0.3))
    for s in (-1, 1):
        p.line([(s * 0.09, ry - 0.04), (s * 0.12, ry + 0.07)], OL, W * 1.6)
        p.dot(s * 0.12, ry + 0.08, 0.035, eye, ol=OL)
        p.dot(s * 0.13, ry + 0.07, 0.01, (255, 255, 255, 255))
    p.part(ell(0, 0, rx, ry, bump=bumps), shell, deco)

def lobster(p, side, shell, leg, claw=None, dark=None, claw_k=1.0, feeler=None, fan=None, deco=None, eye=(12, 12, 16, 255), lw=1.0):
    # a lobster or crayfish: big claws in front, a carapace, a ringed tail and its fan, long feelers
    claw = claw or shell
    dark = dark or dim(shell, 0.25)
    feeler = feeler or dim(shell, 0.1)
    fan = fan or shell
    k = claw_k
    if side:
        for i in range(2):
            p.line(path(lambda u, i=i: (0.5 + 0.48 * u, -0.08 - 0.5 * math.sin(u * 1.6) * (1 - 0.3 * i) - 0.02 * i), 20), feeler, 4)
        for x in (0.06, 0.16, 0.26, 0.36):
            p.part(tube([(x, 0.08), (x + 0.03, 0.2), (x - 0.02, 0.3)], [0.026, 0.02, 0.012]), leg, rim=0.03)
        p.part([(-0.62, -0.02), (-0.86, -0.12), (-0.9, 0.06), (-0.84, 0.2), (-0.6, 0.1)], fan, rim=0.04)
        def dt(d, p):
            for i in range(5):
                x = -0.5 + i * 0.1
                p.line([(x, -0.14), (x - 0.03, 0.1)], dark, 5, d)
        p.part(spindle(-0.66, 0.06, lambda t: 0.08 + 0.06 * t, lambda t: 0.06 + 0.04 * t), shell, dt, rim=0.05)
        p.part(spindle(-0.02, 0.6, lambda t: 0.16 * hump(t, 0.4, 0.6) + 0.02, lambda t: 0.1 * hump(t, 0.4, 0.6) + 0.04), shell, deco, rim=0.05)
        p.part([(0.5, -0.06), (0.72, -0.08), (0.52, 0.0)], dim(shell, 0.08), rim=0.04)
        p.part(tube([(0.42, 0.06), (0.52, 0.16), (0.62, 0.14)], [0.045 * k, 0.045 * k, 0.05 * k]), claw, rim=0.05)
        p.part([(0.78, 0.12), (0.97, 0.06), (0.95, 0.12), (0.8, 0.17)], dim(claw, 0.12), rim=0.04)
        p.part([(0.78, 0.18), (0.95, 0.2), (0.93, 0.25), (0.78, 0.24)], dim(claw, 0.12), rim=0.04)
        p.part(ell(0.72, 0.17, 0.12 * k, 0.07 * k, 0.0), claw, rim=0.05)
        p.line([(0.5, -0.04), (0.54, -0.1)], OL, 5)
        p.dot(0.545, -0.11, 0.03, eye, ol=OL)
    else:
        for s in (-1, 1):
            p.line(path(lambda u, s=s: (s * (0.06 + 0.55 * u * u + 0.12 * u), 0.5 + 0.48 * u), 20), feeler, 4)
            for y in (0.0, 0.1, 0.2, 0.3):
                p.part(tube([(s * 0.12, y), (s * 0.3, y + 0.04), (s * 0.36, y + 0.12)], [0.03, 0.024, 0.012]), leg, rim=0.03)
        for a in (-0.7, -0.35, 0.0, 0.35, 0.7):
            p.part(ell(a * 0.24, -0.84 + abs(a) * 0.05, 0.08, 0.14, a * 0.6, 32), fan, rim=0.04)
        def dt(d, p):
            for i in range(5):
                y = -0.6 + i * 0.11
                p.line([(-0.2, y), (0.2, y)], dark, 5, d)
        p.part(spindle(-0.74, 0.0, lambda t: 0.1 + 0.06 * t, lambda t: 0.1 + 0.06 * t) and swapxy(spindle(-0.74, 0.0, lambda t: 0.1 + 0.06 * t, lambda t: 0.1 + 0.06 * t)), shell, dt, rim=0.05)
        for s in (-1, 1):
            p.part(tube([(s * 0.1, 0.42), (s * 0.26, 0.5), (s * 0.3, 0.6)], [0.045 * k, 0.045 * k, 0.05 * k]), claw, rim=0.05)
            p.part(ell(s * 0.3, 0.78, 0.1 * k, 0.17 * k, s * -0.15), claw, rim=0.05)
            p.part(tube([(s * 0.26, 0.86), (s * 0.24, 0.98)], [0.04 * k, 0.012]), dim(claw, 0.15), rim=0.04)
            p.part(tube([(s * 0.35, 0.86), (s * 0.36, 0.97)], [0.035 * k, 0.012]), dim(claw, 0.15), rim=0.04)
        p.part(ell(0, 0.24, 0.17, 0.32), shell, deco, rim=0.05)
        p.part([(-0.04, 0.5), (0, 0.66), (0.04, 0.5)], dim(shell, 0.08), rim=0.04)
        for s in (-1, 1):
            p.dot(s * 0.09, 0.52, 0.032, eye, ol=OL)

def eel(p, side, skin, fin, n=60, length=1.7, amp=0.12, waves=1.3, r0=0.1, deco=None, finw=0.05, head=None):
    # a long body along a gentle wave, a low fin running round its back half; head right (side) or down (top)
    sp = path(lambda u: (-0.86 + length * u, amp * math.sin(u * math.pi * waves * 2 + 0.6) * (1 - 0.6 * u)), n)
    rr = [r0 * (0.25 + 0.75 * blob(i / float(n - 1), 0.75, 0.5, 0.6)) for i in range(n)]
    if not side:
        sp = [(y, x) for x, y in sp]
    if finw:
        p.part(tube(sp[: int(n * 0.85)], [r + finw * (1 - i / float(n * 0.85)) ** 0.5 for i, r in enumerate(rr[: int(n * 0.85)])]), fin, rim=0.04)
    p.part(tube(sp, rr), skin, deco and (lambda d, p: deco(d, p, sp, rr)), rim=0.06)
    return sp, rr

# ======================================================================== Biomes! Caverns
def blind_catfish(p, side):
    # a heavy, pale-grey cave catfish, blunt-headed and smooth-skinned, with a round paddle tail, whiskers and no eyes
    skin, fin = C('80848a'), C('6c7076')
    B = Body(-0.62, 0.82, lambda t: 0.19 * blob(t, 0.62, 0.3) + 0.05, lambda t: 0.21 * blob(t, 0.55, 0.35) + 0.05,
             lambda t: 0.22 * blob(t, 0.66, 0.3) + 0.05)
    caudal(p, side, B, 'round', fin, 0.85)
    dorsal(p, side, B, 0.5, 0.64, 0.11, fin, 'tri')
    dorsal(p, side, B, 0.08, 0.44, 0.06, fin, 'low', where='bot')
    side_fin(p, side, B, 0.68, 0.16, fin)
    def deco(d, p):
        belly(d, p, B, side, lit(skin, 0.22), 0.25)
        scatter(d, p, B, side, 5, 16, (0.012, 0.022), dim(skin, 0.12))
    body(p, side, B, skin, deco)
    wh = dim(skin, 0.3)
    if side:
        for a, L in ((0.5, 0.3), (0.9, 0.26), (1.3, 0.2)):
            p.line(path(lambda u, a=a, L=L: (0.8 - L * u * 0.6, 0.06 + L * u * math.sin(a) * 0.8 + 0.06 * u * u), 10), wh, 4)
        p.line([(0.66, 0.08), (0.8, 0.07)], OL, 4)
        blind_eye(p, 0.7, -0.07, 0.022, lit(skin, 0.35))
    else:
        for s in (-1, 1):
            for a in (0.4, 0.9):
                p.line(path(lambda u, s=s, a=a: (s * (0.1 + 0.26 * u), 0.82 + 0.12 * u * a - 0.04 * u), 10), wh, 4)
            blind_eye(p, s * 0.13, 0.7, 0.02, lit(skin, 0.35))
reg('BMT_BlindCatfish', blind_catfish)

def blind_tetra(p, side):
    # a small, deep-bodied cave tetra, pinkish white and so pale its spine and ribs show through, eyeless, fork-tailed
    skin, fin, bone = C('f2e8e6'), C('e6d8d6', 225), C('d4bcbc')
    B = Body(-0.55, 0.62, lambda t: 0.29 * blob(t, 0.55, 0.5) + 0.04, lambda t: 0.29 * blob(t, 0.5, 0.5) + 0.04,
             lambda t: 0.12 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.85)
    dorsal(p, side, B, 0.44, 0.6, 0.16, fin, 'tri')
    dorsal(p, side, B, 0.14, 0.4, 0.1, fin, 'sail', where='bot')
    side_fin(p, side, B, 0.68, 0.14, fin)
    def deco(d, p):
        M = B.M(side)
        if side:
            spine = [M(0.04 + 0.84 * i / 19.0, -0.05) for i in range(20)]
            p.line(spine, bone, 7, d)
            for t in [0.3 + 0.06 * i for i in range(8)]:
                x0, y0 = M(t, -0.05)
                x1, y1 = M(t - 0.08, 0.75)
                p.line([(x0, y0), ((x0 + x1) / 2 - 0.01, (y0 + y1) / 2), (x1, y1)], bone, 4, d)
            p.line([M(0.84, -0.6), M(0.88, 0.0), M(0.84, 0.6)], bone, 4, d)
        else:
            p.line([M(0.04, 0), M(0.88, 0)], bone, 7, d)
            for t in [0.3 + 0.07 * i for i in range(7)]:
                p.line([M(t, -0.7), M(t + 0.03, 0), M(t, 0.7)], bone, 3, d)
    body(p, side, B, skin, deco)
    if side:
        p.line([(0.56, 0.08), (0.64, 0.06)], dim(skin, 0.4), 4)
        blind_eye(p, 0.5, -0.05, 0.03, C('ead8d8'))
    else:
        for s in (-1, 1): blind_eye(p, s * 0.07, 0.48, 0.026, C('ead8d8'))
reg('BMT_BlindTetra', blind_tetra)

def boneblade(p, side):
    # a long slate-grey hunter with a sharp blade of a snout and a crescent tail, its pale belly so thin the ribs show
    skin, fin, pale, bone = C('4c515c'), C('3c4049'), C('d8cbb0'), C('8a7c66')
    B = Body(-0.66, 0.92, lambda t: 0.17 * blob(t, 0.5, 0.5) + 0.02, lambda t: 0.19 * blob(t, 0.45, 0.55) + 0.02,
             lambda t: 0.12 * blob(t, 0.5, 0.5) + 0.02)
    caudal(p, side, B, 'lunate', fin, 1.0)
    dorsal(p, side, B, 0.4, 0.58, 0.22, fin, 'tri')
    dorsal(p, side, B, 0.16, 0.3, 0.1, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.62, 0.17, fin, kind='wing')
    def deco(d, p):
        M = B.M(side)
        if side:
            belly(d, p, B, side, pale, lambda t: 0.9 - 1.5 * min(1.0, (t - 0.1) / 0.35) if t < 0.45 else -0.6 + 0.9 * max(0.0, (t - 0.75) / 0.25), 0.1, 1.0)
            for t in [0.3 + 0.05 * i for i in range(9)]:
                p.line([M(t, -0.1), M(t - 0.04, 0.85)], bone, 4, d)
            p.line([M(0.26, 0.1), M(0.76, -0.1)], bone, 5, d)
        else:
            p.line([M(0.1, 0), M(0.88, 0)], dim(skin, 0.25), 6, d)
    body(p, side, B, skin, deco)
    if side: p.line([(0.74, 0.04), (0.92, 0.01)], OL, 3)
    fisheye(p, side, B, 0.82, -0.3, 0.04, C('c8d0a0'))
reg('BMT_Boneblade', boneblade)

def cave_angelfish(p, side):
    # a slender cave fish, deep wine-red above and white below, its fins long, white-edged and trailing like veils
    skin, pale, fin, edge = C('7a1e2a'), C('f2eeec'), C('8e2834'), C('f6f0ee', 230)
    B = Body(-0.56, 0.8, lambda t: 0.15 * blob(t, 0.55, 0.5) + 0.03, lambda t: 0.15 * blob(t, 0.5, 0.5) + 0.03,
             lambda t: 0.1 * blob(t, 0.55) + 0.02)
    if side:
        bx = B.x(0)
        for dy, c in ((-1, fin), (1, edge)):
            p.part(tube(path(lambda u, dy=dy: (bx + 0.04 - 0.42 * u, dy * (0.04 + 0.26 * u) + 0.03 * math.sin(u * 4)), 16), taper(16, 0.05, 0.03)), c, rim=0.04)
        p.part(tube(path(lambda u: (0.26 - 0.5 * u, 0.12 + 0.24 * u + 0.03 * math.sin(u * 5)), 18), taper(18, 0.06, 0.025)), edge, rim=0.04)
    else:
        caudal(p, side, B, 'lyre', fin, 1.0)
        for s in (-1, 1):
            p.part(tube(path(lambda u, s=s: (s * (0.08 + 0.16 * u), 0.3 - 0.36 * u), 14), taper(14, 0.05, 0.022)), edge, rim=0.04)
    dorsal(p, side, B, 0.18, 0.66, 0.16, fin, 'flag')
    side_fin(p, side, B, 0.66, 0.14, edge)
    def deco(d, p):
        belly(d, p, B, side, pale, 0.1)
        if not side:
            for s in (-1, 1): p.line([B.M(False)(0.1, s * 0.85), B.M(False)(0.9, s * 0.7)], pale, 6, d)
    body(p, side, B, skin, deco)
    fisheye(p, side, B, 0.84, -0.3, 0.042)
reg('BMT_CaveAngelFish', cave_angelfish)

def devils_pupfish(p, side):
    # a tiny, round, bright-blue pupfish with a dark-edged square tail and a big dark eye
    skin, fin = C('3c5ee0'), C('2a44b0')
    B = Body(-0.5, 0.6, lambda t: 0.27 * blob(t, 0.55, 0.45) + 0.05, lambda t: 0.26 * blob(t, 0.5, 0.5) + 0.05,
             lambda t: 0.16 * blob(t, 0.55, 0.5) + 0.03)
    caudal(p, side, B, 'trunc', fin, 0.9)
    dorsal(p, side, B, 0.36, 0.62, 0.12, fin, 'sail')
    dorsal(p, side, B, 0.16, 0.36, 0.09, fin, 'sail', where='bot')
    side_fin(p, side, B, 0.66, 0.15, lit(fin, 0.2))
    def deco(d, p):
        belly(d, p, B, side, lit(skin, 0.3), 0.3)
        M = B.M(side)
        if side:
            for t in (0.3, 0.45, 0.6): p.line([M(t, -0.85), M(t - 0.03, 0.2)], dim(skin, 0.2), 6, d)
    body(p, side, B, skin, deco)
    if side: p.line([(0.5, 0.06), (0.6, 0.02)], OL, 4)
    fisheye(p, side, B, 0.82, -0.25, 0.06)
reg('BMT_DevilsPupfish', devils_pupfish)

def ghost_shrimp(p, side):
    # a long, glassy, blue-white cave shrimp, faintly arched, with long pale feelers, a wide tail fan and no colour at all
    shell = C('e4ecf2', 238)
    shrimp(p, side, shell, C('a8b8c8', 200), R=0.62, span=0.38, eye=C('3a4450'), feeler=C('c8d4de', 200), leg=C('c4d0da', 190), gut=C('b8c4d0', 160))
reg('BMT_GhostShrimp', ghost_shrimp)

def giant_cave_crab(p, side):
    # a big charcoal-grey cave crab, its round shell smooth with one pale worn patch, its claws heavy and blunt
    shell, leg = C('55575c'), C('45474c')
    def deco(d, p):
        p.dot(0.12, -0.08, 0.1, lit(shell, 0.35), d)
        p.dot(0.15, -0.1, 0.05, lit(shell, 0.55), d)
        for a in (2.2, 2.6, 3.0): p.line([(0.4 * math.cos(a) * 0.6, 0.3 * math.sin(a) * 0.6 - 0.05), (0.4 * math.cos(a) * 0.9, 0.3 * math.sin(a) * 0.9 - 0.05)], dim(shell, 0.2), 4, d)
    crab(p, shell, leg, C('5d5f64'), 0.42, 0.32, 1.25, deco, eye=C('1a1a1e'))
reg('BMT_GiantCaveCrab', giant_cave_crab, flat=True)

def glow_cuttlefish(p, side):
    # a deep-blue cuttlefish with a frilled fin all round its mantle, a row of white lights down its back, short arms
    skin, fin, light = C('263a8a'), C('3a52aa', 220), C('eef6ff')
    if side:
        for i in range(5):
            a = 0.12 - i * 0.06
            p.part(tube(path(lambda u, a=a, i=i: (0.4 + 0.36 * u, 0.06 + a * u * 2.0 + 0.03 * math.sin(u * 4 + i)), 12), taper(12, 0.07, 0.025)), dim(skin, 0.1 + 0.04 * (i % 2)), rim=0.04)
        mantle = spindle(-0.82, 0.42, lambda t: 0.2 * hump(t, 0.6, 0.5) + 0.02, lambda t: 0.18 * hump(t, 0.6, 0.5) + 0.02)
        p.part(spindle(-0.86, 0.4, lambda t: 0.27 * hump(t, 0.6, 0.5) + 0.01, lambda t: 0.25 * hump(t, 0.6, 0.5) + 0.01), fin, rim=0.03)
        p.part(mantle, skin, lambda d, p: p.line([(-0.6, -0.08), (0.3, -0.12)], lit(skin, 0.12), 8, d))
        p.part(ell(0.42, 0.03, 0.12, 0.12), skin, rim=0.05)
        p.part(ell(0.42, -0.03, 0.05, 0.04), C('e8d890'), rim=0.05)
        p.line([(0.39, -0.03), (0.42, -0.0), (0.45, -0.03)], OL, 4)
        for k in range(5): p.shine(-0.55 + k * 0.2, -0.1 - 0.02 * math.sin(k), 0.035, light)
    else:
        for i in range(6):
            a = -0.5 + i * (1.0 / 5)
            p.part(tube(path(lambda u, a=a: (a * (0.14 + 0.26 * u), 0.52 + 0.34 * u), 12), taper(12, 0.065, 0.025)), dim(skin, 0.1 + 0.04 * (i % 2)), rim=0.04)
        p.part(ell(0, -0.18, 0.36, 0.72), fin, rim=0.03)
        p.part(ell(0, -0.2, 0.26, 0.66), skin, lambda d, p: p.line([(0, -0.7), (0, 0.3)], lit(skin, 0.12), 8, d))
        p.part(ell(0, 0.5, 0.16, 0.1), skin, rim=0.05)
        for s in (-1, 1):
            p.part(ell(s * 0.14, 0.48, 0.04, 0.05), C('e8d890'), rim=0.05)
        for k in range(5): p.shine(0.0, -0.7 + k * 0.24, 0.035, light)
reg('BMT_GlowCuttlefish', glow_cuttlefish)

def lumineel(p, side):
    # a slim, dark-indigo eel strung with round white lights down its flank, a low fin along its back half
    skin, fin, light = C('241e52'), C('342c6e'), C('f4f6ff')
    def deco(d, p, sp, rr):
        n = len(sp)
        for i in range(4, n - 4, 2):
            a = sp[i - 1]; b = sp[i + 1]
            m = math.hypot(b[0] - a[0], b[1] - a[1]) or 1
            nx, ny = -(b[1] - a[1]) / m, (b[0] - a[0]) / m
            p.line([(sp[i][0] - nx * rr[i] * 0.6, sp[i][1] - ny * rr[i] * 0.6), (sp[i + 1][0] - nx * rr[i] * 0.6, sp[i + 1][1] - ny * rr[i] * 0.6)], lit(skin, 0.1), 6, d)
    sp, rr = eel(p, side, skin, fin, length=1.72, amp=0.14, r0=0.095, deco=deco)
    for i in range(12, len(sp) - 6, 8):
        p.shine(sp[i][0], sp[i][1], 0.03, light)
    hx, hy = sp[-4]
    if side: p.eye(hx, hy - 0.025, 0.026, C('c0c8ff'))
    else:
        for s in (-1, 1): p.eye(hx + s * 0.05, hy, 0.022, C('c0c8ff'))
reg('BMT_Lumineel', lumineel)

def rock_lobster(p, side):
    # a stocky lobster the colour of wet slate and mud, rough-shelled, with heavy claws and a broad tail fan
    shell, leg = C('5c564e'), C('4a453f')
    def deco(d, p):
        r = random.Random(4)
        for i in range(10):
            x, y = (r.uniform(0.05, 0.55), r.uniform(-0.12, 0.06)) if side else (r.uniform(-0.12, 0.12), r.uniform(0.0, 0.5))
            p.dot(x, y, r.uniform(0.012, 0.022), dim(shell, 0.22), d)
    lobster(p, side, shell, leg, C('645d54'), claw_k=1.3, feeler=C('6a6258'), fan=C('6a6359'), deco=deco)
reg('BMT_RockLobster', rock_lobster)

def rocktooth(p, side):
    # a deep-bodied cave piranha, stone-grey above and rust-orange below, with a jutting jaw of square teeth
    skin, fin, under = C('7c7872'), C('66625c'), C('d4643c')
    B = Body(-0.55, 0.7, lambda t: 0.3 * blob(t, 0.5, 0.55) + 0.04, lambda t: 0.33 * blob(t, 0.55, 0.4) + 0.04,
             lambda t: 0.15 * blob(t, 0.55) + 0.03)
    caudal(p, side, B, 'fork', fin, 0.85)
    dorsal(p, side, B, 0.4, 0.56, 0.16, fin, 'tri')
    dorsal(p, side, B, 0.16, 0.36, 0.12, under, 'sail', where='bot')
    side_fin(p, side, B, 0.66, 0.15, dim(under, 0.05))
    def deco(d, p):
        belly(d, p, B, side, under, 0.25)
        scatter(d, p, B, side, 9, 18, (0.01, 0.018), dim(skin, 0.18), v=(-0.8, 0.1) if side else (-0.8, 0.8))
    body(p, side, B, skin, deco)
    if side:
        p.part([(0.46, 0.08)] + ell(0.6, 0.1, 0.16, 0.08, -0.15, 24, -0.2, math.pi * 0.95)[::-1] + [(0.46, 0.2)], under, rim=0.05)
        for i in range(5):
            x = 0.54 + i * 0.04
            p.part([(x, 0.06), (x + 0.03, 0.06), (x + 0.015, 0.0)], (244, 240, 226, 255), rim=0.02)
        p.line([(0.4, -0.24), (0.46, 0.0), (0.42, 0.24)], dim(skin, 0.3), 5)
    fisheye(p, side, B, 0.82, -0.28, 0.045, C('c03020'))
reg('BMT_Rocktooth', rocktooth)

def stone_salamander(p, side):
    # a squat salamander grey as a riverstone, its back lumpy with darker warts, four splayed legs, a paler tail tip
    skin, wart, tip, under = C('4c4c50'), C('2e2e32'), C('9c9ca0'), C('6a6a6e')
    if side:
        for x, far in ((-0.24, True), (0.28, True), (-0.16, False), (0.36, False)):
            c = dim(skin, 0.25) if far else skin
            p.part(tube([(x, 0.08), (x - 0.05, 0.22), (x + 0.04, 0.3)], [0.06, 0.05, 0.035]), c, rim=0.04)
            for k in (-1, 0, 1): p.line([(x + 0.04, 0.3), (x + 0.1 + 0.04 * k, 0.33)], c, 6)
        tail = tube(path(lambda u: (-0.3 - 0.58 * u, 0.02 - 0.14 * u + 0.1 * u * u), 20), taper(20, 0.13, 0.025))
        p.part(tail, skin, lambda d, p: d.polygon(p.Q([(-0.74, -0.2), (-1.0, -0.2), (-1.0, 0.2), (-0.74, 0.2)]), fill=tip))
        def deco(d, p):
            d.polygon(p.Q(spindle(-0.36, 0.72, lambda t: -0.02, lambda t: 0.2)), fill=under)
            r = random.Random(2)
            for i in range(14): p.dot(r.uniform(-0.3, 0.55), r.uniform(-0.15, -0.02), r.uniform(0.015, 0.03), wart, d)
        p.part(spindle(-0.36, 0.72, lambda t: 0.17 * blob(t, 0.45, 0.4) + 0.04, lambda t: 0.13 * blob(t, 0.45, 0.4) + 0.05), skin, deco)
        p.line([(0.56, 0.04), (0.7, 0.03)], OL, 4)
        p.eye(0.56, -0.06, 0.03, C('b8a040'))
    else:
        for s in (-1, 1):
            for y, a in ((0.22, 0.4), (-0.22, -0.4)):
                pts = [(s * 0.12, y), (s * 0.3, y + 0.06 * (1 if a > 0 else -1)), (s * 0.36, y + 0.16 * (1 if a > 0 else -1))]
                p.part(tube(pts, [0.05, 0.04, 0.03]), skin, rim=0.04)
                fx, fy = pts[-1]
                for k in (-1, 0, 1): p.line([(fx, fy), (fx + s * 0.05 + 0.02 * k, fy + 0.04 * k + 0.03 * (1 if a > 0 else -1))], skin, 5)
        tail = tube(path(lambda u: (0.1 * math.sin(u * 3), -0.28 - 0.62 * u), 20), taper(20, 0.1, 0.02))
        p.part(tail, skin, lambda d, p: d.polygon(p.Q(tube(path(lambda u: (0.1 * math.sin((0.7 + 0.3 * u) * 3), -0.71 - 0.18 * u), 8), taper(8, 0.05, 0.02))), fill=tip))
        def deco(d, p):
            r = random.Random(2)
            for i in range(18): p.dot(r.uniform(-0.1, 0.1), r.uniform(-0.3, 0.5), r.uniform(0.015, 0.03), wart, d)
        p.part(ell(0, 0.12, 0.17, 0.5), skin, deco)
        p.part(ell(0, 0.62, 0.14, 0.12), skin, rim=0.05)
        for s in (-1, 1): p.eye(s * 0.1, 0.6, 0.03, C('b8a040'))
reg('BMT_StoneSalamander', stone_salamander)

# ======================================================================== Dead Man's Switch / Odyssey fishing
def snapping_tadpole(p, side):
    # a fat, muddy-brown tadpole as big as a fist, tan-lipped and yellow-spotted underneath, with a broad finned tail
    skin, pale, spot, fin = C('6a5232'), C('c4a45c'), C('e8c840'), C('8a7046', 230)
    if side:
        tail = path(lambda u: (-0.08 - 0.84 * u, 0.02 - 0.06 * math.sin(u * 3.4)), 24)
        p.part(tube(tail, [0.2 * (1 - u) ** 0.8 + 0.01 for u in [i / 23.0 for i in range(24)]]), fin, rim=0.04)
        p.part(tube(tail, [0.09 * (1 - u) ** 0.9 + 0.008 for u in [i / 23.0 for i in range(24)]]), skin, rim=0.05)
        def deco(d, p):
            d.polygon(p.Q(spindle(-0.3, 0.78, lambda t: -0.06, lambda t: 0.3)), fill=pale)
            for x, y in ((-0.1, 0.18), (0.1, 0.2), (0.3, 0.17), (0.0, 0.1), (0.2, 0.1), (0.42, 0.1)):
                p.dot(x, y, 0.028, spot, d)
        p.part(spindle(-0.3, 0.78, lambda t: 0.24 * blob(t, 0.45, 0.45) + 0.03, lambda t: 0.25 * blob(t, 0.45, 0.4) + 0.03), skin, deco)
        p.part([(0.6, 0.04), (0.8, 0.02), (0.76, 0.1), (0.6, 0.12)], pale, rim=0.04)
        p.line([(0.62, 0.07), (0.78, 0.06)], OL, 4)
        p.eye(0.56, -0.08, 0.035, C('d0b040'))
    else:
        tail = path(lambda u: (0.08 * math.sin(u * 3.4), -0.14 - 0.82 * u), 24)
        p.part(tube(tail, [0.12 * (1 - u) ** 0.8 + 0.01 for u in [i / 23.0 for i in range(24)]]), fin, rim=0.04)
        p.part(tube(tail, [0.07 * (1 - u) ** 0.9 + 0.008 for u in [i / 23.0 for i in range(24)]]), skin, rim=0.05)
        def deco(d, p):
            for s in (-1, 1): p.line([(s * 0.26, 0.0), (s * 0.24, 0.4)], pale, 12, d)
        p.part(ell(0, 0.24, 0.29, 0.44), skin, deco)
        for s in (-1, 1): p.eye(s * 0.16, 0.5, 0.035, C('d0b040'))
reg('DA_Fish_SnappingTadpole', snapping_tadpole)

def decacrab(p, side):
    # an olive, armoured woodlouse of the sea: an oval of overlapping plates, ten short legs under its rim, two feelers
    shell, leg, seam = C('9a9658'), C('7a7640'), C('6a6636')
    if side:
        for k in range(10):
            x = -0.55 + k * 0.12
            p.part(tube([(x, 0.08), (x + 0.03, 0.2), (x - 0.02, 0.27)], [0.025, 0.02, 0.012]), dim(leg, 0.15 * (k % 2)), rim=0.03)
        p.line(path(lambda u: (0.7 + 0.2 * u, 0.0 - 0.2 * u), 8), leg, 5)
        def deco(d, p):
            for k in range(8):
                x = -0.52 + k * 0.14
                p.line([(x, -0.26), (x - 0.04, 0.1)], seam, 5, d)
            d.polygon(p.Q(spindle(-0.7, 0.72, lambda t: -0.04, lambda t: 0.2)), fill=dim(shell, 0.12))
        p.part(spindle(-0.72, 0.74, lambda t: 0.26 * blob(t, 0.5, 0.5, 0.5) + 0.02, lambda t: 0.1 * blob(t, 0.5, 0.5, 0.5) + 0.02), shell, deco)
        p.dot(0.64, -0.04, 0.022, OL)
    else:
        for s in (-1, 1):
            for k in range(5):
                y = -0.4 + k * 0.2
                p.part(tube([(s * 0.3, y), (s * 0.44, y + 0.03), (s * 0.48, y + 0.1)], [0.03, 0.025, 0.012]), leg, rim=0.03)
            p.line(path(lambda u, s=s: (s * (0.08 + 0.2 * u), 0.68 + 0.2 * u), 8), leg, 5)
        def deco(d, p):
            for k in range(9):
                y = -0.6 + k * 0.14
                w = 0.4 * math.sqrt(max(0.0, 1 - (y / 0.72) ** 2))
                p.line([(-w, y), (0, y + 0.04), (w, y)], seam, 5, d)
            p.line([(0, -0.66), (0, 0.66)], lit(shell, 0.15), 6, d)
        p.part(ell(0, 0.0, 0.4, 0.72), shell, deco)
        for s in (-1, 1): p.dot(s * 0.14, 0.6, 0.022, OL)
reg('Fish_Decacrab', decacrab)

def glass_gazer(p, side):
    # a glassy, pale-blue fish you can see straight through: its white bones and coiled gut inside, and two big
    # bubble eyes bulging from the front of its head
    skin, fin, bone, gut = C('b4cad8', 215), C('a6bccc', 200), C('f4f8fa'), C('e0eef4')
    B = Body(-0.6, 0.72, lambda t: 0.25 * blob(t, 0.6, 0.45) + 0.04, lambda t: 0.22 * blob(t, 0.55, 0.5) + 0.04,
             lambda t: 0.16 * blob(t, 0.6, 0.45) + 0.03)
    caudal(p, side, B, 'fork', fin, 0.95)
    dorsal(p, side, B, 0.3, 0.55, 0.14, fin, 'tri')
    dorsal(p, side, B, 0.12, 0.32, 0.1, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.62, 0.16, fin)
    def deco(d, p):
        M = B.M(side)
        p.line([M(0.04, -0.2), M(0.7, -0.25)], bone, 7, d)
        for t in [0.2 + 0.08 * i for i in range(6)]:
            p.line([M(t, -0.85), M(t + 0.03, -0.2), M(t, 0.4)], bone, 3, d)
        if side:
            pts = path(lambda u: (B.x(0.45 + 0.2 * u) + 0.05 * math.sin(u * 9), 0.06 + 0.05 * math.cos(u * 9)), 30)
            p.line(pts, gut, 9, d)
            p.dot(B.x(0.72), -0.05, 0.08, gut, d)
    body(p, side, B, skin, deco, rim=0.06)
    if side:
        for dx, dy in ((0.0, 0.0), (0.06, 0.1)):
            p.part(ell(0.68 + dx, -0.12 + dy, 0.09, 0.09), C('7ab0e0', 200), rim=0.05)
            p.dot(0.66 + dx, -0.15 + dy, 0.025, (255, 255, 255, 230))
        p.line([(0.7, 0.1), (0.78, 0.08)], dim(skin, 0.4), 4)
    else:
        for s in (-1, 1):
            p.part(ell(s * 0.12, 0.62, 0.09, 0.09), C('7ab0e0', 200), rim=0.05)
            p.dot(s * 0.12 - 0.02, 0.6, 0.025, (255, 255, 255, 230))
reg('Fish_GGazer', glass_gazer)

def gutfish(p, side):
    # a deep-red rockfish with ragged orange see-through fins and a pale, swollen belly
    skin, fin, pale = C('a8282c'), C('f08a3a', 205), C('e08070')
    B = Body(-0.58, 0.74, lambda t: 0.26 * blob(t, 0.5, 0.55) + 0.04, lambda t: 0.27 * blob(t, 0.5, 0.45) + 0.04,
             lambda t: 0.15 * blob(t, 0.55) + 0.03)
    caudal(p, side, B, 'trunc', fin, 0.95)
    dorsal(p, side, B, 0.3, 0.68, 0.2, fin, 'spiny', spines=C('c06020'))
    dorsal(p, side, B, 0.12, 0.34, 0.16, fin, 'sail', where='bot')
    side_fin(p, side, B, 0.6, 0.2, fin)
    def deco(d, p):
        belly(d, p, B, side, pale, 0.35, 0.2, 0.8)
        scatter(d, p, B, side, 21, 10, (0.02, 0.035), dim(skin, 0.18), v=(-0.8, 0.2) if side else (-0.7, 0.7))
    body(p, side, B, skin, deco)
    if side:
        p.line([(0.4, -0.22), (0.46, 0.0), (0.42, 0.2)], dim(skin, 0.3), 5)
        p.line([(0.62, 0.08), (0.74, 0.05)], OL, 4)
    fisheye(p, side, B, 0.84, -0.3, 0.048, C('f0a040'))
reg('Fish_Gutfish', gutfish)

def lumiox(p, side):
    # a big-headed, wide-mouthed purple fish with mustard-yellow fins and a sprinkle of yellow lights down its flank
    skin, fin, light = C('4c3c7c'), C('b4a234'), C('f0d850')
    B = Body(-0.6, 0.8, lambda t: 0.24 * blob(t, 0.62, 0.35) + 0.04, lambda t: 0.25 * blob(t, 0.55, 0.3) + 0.05,
             lambda t: 0.2 * blob(t, 0.65, 0.35) + 0.03)
    caudal(p, side, B, 'round', fin, 0.9)
    dorsal(p, side, B, 0.2, 0.6, 0.12, fin, 'low')
    dorsal(p, side, B, 0.12, 0.38, 0.1, fin, 'low', where='bot')
    side_fin(p, side, B, 0.62, 0.2, fin)
    def deco(d, p):
        belly(d, p, B, side, lit(skin, 0.15), 0.3)
        scatter(d, p, B, side, 13, 14, (0.03, 0.06), dim(skin, 0.15))
    body(p, side, B, skin, deco)
    M = B.M(side)
    r = random.Random(8)
    for i in range(8):
        x, y = M(r.uniform(0.15, 0.75), r.uniform(-0.3, 0.5) if side else r.uniform(-0.6, 0.6))
        p.shine(x, y, 0.022, light)
    if side:
        p.part([(0.56, 0.06)] + ell(0.72, 0.1, 0.17, 0.07, -0.12, 24, -0.3, math.pi * 0.95)[::-1] + [(0.56, 0.18)], dim(skin, 0.22), rim=0.04)
    fisheye(p, side, B, 0.86, -0.42, 0.04, C('f0d850'))
reg('Fish_Lumiox', lumiox)

def marsh_grabber(p, side):
    # a pale-pink marsh squid: a soft pointed mantle, a dark eye ringed in mauve, and long trailing grabbing arms
    skin, arm, eye = C('ecbcc4'), C('e0a4b0'), C('4a2a3a')
    if side:
        for i in range(5):
            a = 0.16 - i * 0.08
            L = 0.66 if i in (1, 3) else 0.5
            p.part(tube(path(lambda u, a=a, i=i, L=L: (0.24 + L * u, 0.04 + a * u * 1.6 + 0.07 * math.sin(u * 6 + i * 1.3)), 20), taper(20, 0.065, 0.024)), dim(arm, 0.1 * (i % 2)), rim=0.04)
        p.part([(-0.86, 0.0), (-0.62, -0.18), (-0.56, 0.0), (-0.62, 0.18)], dim(skin, 0.05), rim=0.04)
        p.part(spindle(-0.8, 0.3, lambda t: 0.16 * blob(t, 0.7, 0.4, 0.7) + 0.01, lambda t: 0.16 * blob(t, 0.7, 0.4, 0.7) + 0.01), skin,
               lambda d, p: [p.dot(x, y, 0.018, dim(skin, 0.15), d) for x, y in ((-0.4, -0.05), (-0.2, 0.06), (0.0, -0.08), (-0.55, 0.04))])
        p.part(ell(0.28, 0.02, 0.09, 0.1), skin, rim=0.05)
        p.dot(0.3, -0.01, 0.045, C('a070a0'), ol=OL)
        p.dot(0.31, -0.01, 0.025, eye)
    else:
        for i in range(5):
            a = -0.5 + i * 0.25
            L = 0.62 if i in (1, 3) else 0.46
            p.part(tube(path(lambda u, a=a, L=L, i=i: (a * (0.14 + 0.44 * u) + 0.05 * math.sin(u * 6 + i * 1.3), 0.3 + L * u), 20), taper(20, 0.06, 0.024)), dim(arm, 0.1 * (i % 2)), rim=0.04)
        p.part([(0, -0.86), (-0.2, -0.62), (0, -0.56), (0.2, -0.62)], dim(skin, 0.05), rim=0.04)
        p.part(ell(0, -0.3, 0.17, 0.52), skin)
        p.part(ell(0, 0.26, 0.13, 0.1), skin, rim=0.05)
        for s in (-1, 1):
            p.dot(s * 0.12, 0.26, 0.04, C('a070a0'), ol=OL)
            p.dot(s * 0.13, 0.26, 0.022, eye)
reg('Fish_MarshGrabber', marsh_grabber)

def mudreg(p, side):
    # a heavy mud-dweller, brown with a near-black back and a ragged, spiny fin along it, tan below, small-eyed
    skin, back_c, pale, fin = C('7a5a38'), C('2a2420'), C('c4a272'), C('3a302a')
    B = Body(-0.64, 0.78, lambda t: 0.2 * blob(t, 0.6, 0.35) + 0.05, lambda t: 0.22 * blob(t, 0.55, 0.35) + 0.05,
             lambda t: 0.18 * blob(t, 0.6, 0.35) + 0.04)
    caudal(p, side, B, 'round', fin, 0.8)
    dorsal(p, side, B, 0.05, 0.62, 0.17, fin, 'spiny', spines=dim(fin, 0.4))
    dorsal(p, side, B, 0.08, 0.36, 0.08, dim(skin, 0.2), 'low', where='bot')
    side_fin(p, side, B, 0.64, 0.16, dim(skin, 0.15))
    def deco(d, p):
        belly(d, p, B, side, pale, 0.3)
        back(d, p, B, side, back_c, -0.25)
    body(p, side, B, skin, deco)
    if side: p.line([(0.66, 0.1), (0.78, 0.08)], OL, 4)
    fisheye(p, side, B, 0.86, -0.15, 0.028, C('d0a040'))
reg('Fish_Mudreg', mudreg)

def nightcod(p, side):
    # a sleek cod pale as moonlight, lavender-white with grey fins and a deeply forked tail
    skin, fin = C('dcd4ea'), C('8c8a9c')
    B = Body(-0.62, 0.8, lambda t: 0.19 * blob(t, 0.55, 0.5) + 0.03, lambda t: 0.18 * blob(t, 0.5, 0.5) + 0.03,
             lambda t: 0.12 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'fork', fin, 1.0)
    dorsal(p, side, B, 0.48, 0.64, 0.14, fin, 'tri')
    dorsal(p, side, B, 0.26, 0.42, 0.1, fin, 'tri')
    dorsal(p, side, B, 0.14, 0.34, 0.08, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.66, 0.16, fin)
    def deco(d, p):
        belly(d, p, B, side, lit(skin, 0.4), 0.2)
        M = B.M(side)
        if side: p.line([M(0.04, -0.2), M(0.4, -0.35), M(0.74, -0.3)], dim(skin, 0.15), 4, d)
    body(p, side, B, skin, deco)
    if side: p.line([(0.42, -0.2), (0.48, 0.0), (0.44, 0.18)], dim(skin, 0.22), 4)
    fisheye(p, side, B, 0.86, -0.25, 0.042, C('6a5a9a'))
reg('Fish_Nightcod', nightcod)

# ======================================================================== VCE Fishing
def abyssal_eel(p, side):
    # a navy deep-sea eel wrapped in broad teal sail fins above and below, a glowing lure hanging under its chin
    skin, fin, light = C('203466'), C('2a9a98'), C('6ad8e8')
    if side:
        sp0 = path(lambda u: (-0.86 + 1.6 * u, 0.1 * math.sin(u * math.pi * 2.2 + 0.6) * (1 - 0.6 * u)), 60)
        for i0, i1, up, h in ((6, 46, -1, 0.36), (12, 42, 1, 0.3)):
            edge = []
            for i in range(i0, i1 + 1):
                u = (i - i0) / float(i1 - i0)
                x, y = sp0[i]
                edge.append((x - 0.04 * math.sin(u * 7), y + up * (0.06 + h * math.sin(u * math.pi) ** 0.7 * (0.8 + 0.2 * math.sin(u * 9)))))
            p.part([sp0[i0]] + edge + [sp0[i1]], fin, rim=0.04)
    sp, rr = eel(p, side, skin, fin, length=1.6, amp=0.1, waves=1.1, r0=0.1, finw=0.04 if side else 0.11)
    hx, hy = sp[-5]
    if side:
        pts = [(hx + 0.02, hy + 0.08), (hx + 0.06, hy + 0.24), (hx + 0.02, hy + 0.36)]
        p.line(pts, dim(skin, 0.1), 5)
        p.shine(pts[-1][0], pts[-1][1] + 0.04, 0.05, light)
        p.eye(hx + 0.02, hy - 0.04, 0.028, C('80e0f0'))
        p.line([(sp[-2][0] - 0.02, sp[-2][1] + 0.03), (sp[-1][0] + 0.06, sp[-1][1] + 0.02)], OL, 4)
    else:
        p.line([(hx, hy + 0.05), (hx + 0.1, hy + 0.18)], dim(skin, 0.1), 5)
        p.shine(hx + 0.12, hy + 0.2, 0.035, light)
        for s in (-1, 1): p.eye(hx + s * 0.06, hy, 0.024, C('80e0f0'))
reg('VCEF_AbyssalEel', abyssal_eel)

def arapaima(p, side):
    # a huge, long river fish with a flat bony head, olive-brown in front and blushing red along its rear scales,
    # its dorsal and anal fins set far back by the round tail
    skin, red, fin = C('5e5a3c'), C('b0605c'), C('8c4a44')
    B = Body(-0.7, 0.86, lambda t: 0.15 * blob(t, 0.5, 0.45) + 0.04, lambda t: 0.15 * blob(t, 0.45, 0.45) + 0.04,
             lambda t: 0.14 * blob(t, 0.55, 0.4) + 0.03)
    caudal(p, side, B, 'round', fin, 0.85)
    dorsal(p, side, B, 0.04, 0.28, 0.14, fin, 'sail')
    dorsal(p, side, B, 0.04, 0.26, 0.13, fin, 'sail', where='bot')
    side_fin(p, side, B, 0.7, 0.15, dim(skin, 0.1))
    def deco(d, p):
        M = B.M(side)
        n = 30
        up = [M(0.0 + 0.4 * i / float(n - 1), -1.2) for i in range(n)]
        dn = [M(0.0 + 0.4 * i / float(n - 1), 1.2) for i in range(n)]
        d.polygon(p.Q(up + dn[::-1]), fill=mix(skin, red, 0.45))
        up = [M(0.0 + 0.28 * i / float(n - 1), -1.2) for i in range(n)]
        dn = [M(0.0 + 0.28 * i / float(n - 1), 1.2) for i in range(n)]
        d.polygon(p.Q(up + dn[::-1]), fill=red)
        if side:
            for t in [0.3 + 0.03 * i for i in range(5)]:
                for v in (-0.6, -0.2, 0.2, 0.6): p.dot(B.M(True)(t, v)[0], B.M(True)(t, v)[1], 0.022, red, d)
        belly(d, p, B, side, lit(skin, 0.18), 0.35, 0.4)
        if side:
            for t in [0.42 + 0.06 * i for i in range(6)]:
                for v in (-0.5, 0.0, 0.5): p.dot(B.M(True)(t, v)[0], B.M(True)(t, v)[1], 0.018, dim(skin, 0.15), d)
    body(p, side, B, skin, deco)
    if side:
        p.line([(0.68, 0.04), (0.86, 0.0)], OL, 4)
        p.line([(0.6, -0.15), (0.64, 0.0), (0.6, 0.15)], dim(skin, 0.3), 5)
    fisheye(p, side, B, 0.88, -0.3, 0.032)
reg('VCEF_ArapaimaItem', arapaima)

def blood_leech(p, side):
    # a fat, blood-red leech freckled black, its sucker mouth ringed in yellow at the front, its tail drawn out into a
    # thin dark whip
    skin, spot, lip, whip = C('a81e22'), C('3a0c10'), C('e8c040'), C('3a1418')
    if side:
        p.part(tube(path(lambda u: (-0.3 - 0.6 * u, 0.02 - 0.18 * math.sin(u * 3.0)), 20), taper(20, 0.06, 0.012)), whip, rim=0.04)
        def deco(d, p):
            r = random.Random(6)
            for i in range(30): p.dot(r.uniform(-0.3, 0.62), r.uniform(-0.18, 0.18), r.uniform(0.014, 0.026), spot, d)
            for k in range(7): p.line([(-0.24 + k * 0.13, -0.24), (-0.26 + k * 0.13, 0.22)], dim(skin, 0.15), 3, d)
        p.part(spindle(-0.36, 0.76, lambda t: 0.22 * blob(t, 0.55, 0.6) + 0.04, lambda t: 0.2 * blob(t, 0.55, 0.6) + 0.04), skin, deco)
        p.part(ell(0.72, 0.02, 0.06, 0.1), lip, rim=0.05)
        p.part(ell(0.74, 0.02, 0.03, 0.06), C('2a0a0c'), rim=0.05)
    else:
        p.part(tube(path(lambda u: (0.18 * math.sin(u * 3.0), -0.3 - 0.6 * u), 20), taper(20, 0.06, 0.012)), whip, rim=0.04)
        def deco(d, p):
            r = random.Random(6)
            for i in range(30): p.dot(r.uniform(-0.2, 0.2), r.uniform(-0.3, 0.62), r.uniform(0.014, 0.026), spot, d)
            for k in range(7): p.line([(-0.26, -0.24 + k * 0.13), (0.26, -0.24 + k * 0.13)], dim(skin, 0.15), 3, d)
        p.part(swapxy(spindle(-0.36, 0.76, lambda t: 0.24 * blob(t, 0.55, 0.6) + 0.04, lambda t: 0.24 * blob(t, 0.55, 0.6) + 0.04)), skin, deco)
        p.part(ell(0, 0.72, 0.11, 0.07), lip, rim=0.05)
        p.part(ell(0, 0.73, 0.06, 0.035), C('2a0a0c'), rim=0.05)
reg('VCEF_BloodLeech', blood_leech)

def boreal_sardine(p, side):
    # a slim, silver-white northern sardine washed with cold blue along its back and in faint bands down its sides
    skin, blue, fin = C('eef2f8'), C('7aa0d8'), C('9ab4dc')
    B = Body(-0.62, 0.8, lambda t: 0.16 * blob(t, 0.55, 0.55) + 0.03, lambda t: 0.16 * blob(t, 0.5, 0.55) + 0.03,
             lambda t: 0.1 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.95)
    dorsal(p, side, B, 0.42, 0.56, 0.12, fin, 'tri')
    dorsal(p, side, B, 0.12, 0.24, 0.07, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.68, 0.13, fin)
    def deco(d, p):
        back(d, p, B, side, blue, -0.45)
        M = B.M(side)
        if side:
            for t in (0.25, 0.42, 0.58):
                p.line([M(t, -0.5), M(t - 0.05, 0.3)], C('b4c8ec'), 9, d)
    body(p, side, B, skin, deco)
    if side: p.line([(0.48, -0.18), (0.54, 0.0), (0.5, 0.16)], C('b4c8ec'), 4)
    fisheye(p, side, B, 0.86, -0.2, 0.042)
reg('VCEF_BorealSardine', boreal_sardine)

def butterfish(p, side):
    # a round, flat, silver-blue butterfish with a short blunt face and a deep fork of a tail
    skin, fin = C('a8b4c8'), C('94a2b8')
    B = Body(-0.5, 0.62, lambda t: 0.36 * blob(t, 0.5, 0.45) + 0.04, lambda t: 0.36 * blob(t, 0.5, 0.45) + 0.04,
             lambda t: 0.1 * blob(t, 0.5) + 0.02)
    caudal(p, side, B, 'fork', fin, 1.05)
    dorsal(p, side, B, 0.14, 0.6, 0.12, fin, 'flag')
    dorsal(p, side, B, 0.12, 0.5, 0.11, fin, 'flag', where='bot')
    side_fin(p, side, B, 0.66, 0.16, lit(fin, 0.15))
    def deco(d, p):
        belly(d, p, B, side, lit(skin, 0.3), 0.2)
        scatter(d, p, B, side, 31, 14, (0.012, 0.02), lit(skin, 0.45), v=(-0.8, 0.2) if side else (-0.6, 0.6))
    body(p, side, B, skin, deco)
    if side:
        p.line([(0.42, -0.22), (0.47, 0.0), (0.43, 0.2)], dim(skin, 0.2), 4)
        p.line([(0.56, 0.06), (0.62, 0.04)], OL, 4)
    fisheye(p, side, B, 0.86, -0.15, 0.045)
reg('VCEF_ButterFishItem', butterfish)

def crayfish(p, side):
    # a bright red-orange crayfish with a pair of strong claws and feelers longer than itself
    shell, leg = C('e04a26'), C('c43a1c')
    def deco(d, p):
        if side: p.line([(0.06, -0.06), (0.5, -0.08)], lit(shell, 0.22), 6, d)
        else: p.line([(0, 0.0), (0, 0.5)], lit(shell, 0.22), 6, d)
    lobster(p, side, shell, leg, C('e8542c'), claw_k=1.1, feeler=C('f4a080'), fan=C('e85a32'), deco=deco)
reg('VCEF_CrayfishItem', crayfish)

def dusky_sprat(p, side):
    # a little slate-purple sprat, dusky above and pale grey below, with a dark-edged fork tail
    skin, pale, fin = C('4a4252'), C('968ea0'), C('3a3442')
    B = Body(-0.6, 0.76, lambda t: 0.16 * blob(t, 0.55, 0.5) + 0.03, lambda t: 0.17 * blob(t, 0.5, 0.5) + 0.03,
             lambda t: 0.1 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'fork', fin, 0.95)
    dorsal(p, side, B, 0.44, 0.58, 0.12, fin, 'tri')
    dorsal(p, side, B, 0.16, 0.28, 0.07, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.68, 0.13, fin)
    def deco(d, p):
        belly(d, p, B, side, pale, 0.2)
        if side: p.line([B.M(True)(0.05, 0.05), B.M(True)(0.75, 0.05)], lit(skin, 0.3), 4, d)
    body(p, side, B, skin, deco)
    fisheye(p, side, B, 0.86, -0.2, 0.042, C('6a5a7a'))
reg('VCEF_DuskySprat', dusky_sprat)

def flying_fish(p, side):
    # a sky-blue flying fish, darker blue along its back, with two great violet wing fins and a long-lobed tail
    skin, top, wing, fin = C('8ccaf0'), C('4a86d6'), C('8c88e8', 225), C('6aa4e4')
    B = Body(-0.6, 0.78, lambda t: 0.13 * blob(t, 0.55, 0.5) + 0.03, lambda t: 0.13 * blob(t, 0.5, 0.5) + 0.03,
             lambda t: 0.11 * blob(t, 0.55) + 0.02)
    if side:
        bx = B.x(0)
        p.part([(bx + 0.06, -0.04), (bx - 0.26, -0.28), (bx - 0.14, 0.0), (bx - 0.36, 0.34), (bx + 0.06, 0.05)], fin, rim=0.05)
        p.part([(0.38, -0.04), (-0.02, -0.5), (-0.28, -0.56), (-0.2, -0.36), (0.3, 0.04)], wing, lambda d, p: [p.line([(0.34, -0.02), (x, y)], dim(wing, 0.2), 3, d) for x, y in ((-0.2, -0.52), (-0.1, -0.44), (0.02, -0.34))], rim=0.04)
    else:
        caudal(p, side, B, 'fork', fin, 1.0)
        for s in (-1, 1):
            p.part([(s * 0.08, 0.34), (s * 0.7, 0.02), (s * 0.9, -0.2), (s * 0.6, -0.12), (s * 0.08, 0.1)], wing,
                   lambda d, p, s=s: [p.line([(s * 0.1, 0.24), (s * x, y)], dim(wing, 0.2), 3, d) for x, y in ((0.84, -0.16), (0.7, -0.06), (0.5, 0.06))], rim=0.04)
    dorsal(p, side, B, 0.14, 0.3, 0.08, fin, 'tri')
    def deco(d, p):
        back(d, p, B, side, top, -0.3)
        belly(d, p, B, side, lit(skin, 0.4), 0.4)
    body(p, side, B, skin, deco)
    fisheye(p, side, B, 0.86, -0.2, 0.05)
reg('VCEF_FlyingFishItem', flying_fish)

def forsaken_anglerfish(p, side):
    # a long, ragged, ink-purple anglerfish that has wasted away, its fins in tatters and its lure reaching out ahead
    # of it on a long hooked rod with a pale glowing tip
    skin, fin, light = C('2c2a4a'), C('3c3a5e'), C('b0a4e8')
    B = Body(-0.6, 0.5, lambda t: 0.17 * blob(t, 0.62, 0.4) + 0.05, lambda t: 0.2 * blob(t, 0.58, 0.35) + 0.05,
             lambda t: 0.14 * blob(t, 0.6, 0.4) + 0.04)
    caudal(p, side, B, 'fan', fin, 0.8)
    dorsal(p, side, B, 0.06, 0.5, 0.12, fin, 'spiny')
    dorsal(p, side, B, 0.05, 0.45, 0.14, fin, 'spiny', where='bot')
    side_fin(p, side, B, 0.56, 0.14, fin)
    def deco(d, p):
        scatter(d, p, B, side, 17, 16, (0.02, 0.04), dim(skin, 0.25))
    body(p, side, B, skin, deco)
    if side:
        pts = path(lambda u: (0.42 + 0.5 * u, -0.18 - 0.3 * math.sin(u * 2.2) + 0.2 * u * u), 24)
        p.line(pts, C('4a4670'), 6)
        p.part(ell(pts[-1][0] - 0.02, pts[-1][1] + 0.06, 0.05, 0.08, 0.4), C('8a7ab8'), rim=0.05)
        p.shine(pts[-1][0] - 0.02, pts[-1][1] + 0.08, 0.035, light)
        p.part([(0.38, 0.04), (0.56, -0.02), (0.54, 0.18), (0.38, 0.2)], C('1c1a30'), rim=0.03)
        for i in range(5):
            x = 0.4 + i * 0.03
            p.line([(x, 0.06), (x + 0.008, 0.13)], (230, 226, 240, 255), 3)
    else:
        p.line([(0, 0.4), (0.03, 0.66), (0.0, 0.9)], C('4a4670'), 6)
        p.shine(0, 0.92, 0.04, light)
    fisheye(p, side, B, 0.82, -0.35, 0.03, light)
reg('VCEF_ForsakenAnglerfish', forsaken_anglerfish)

def freshwater_stingray(p, side):
    # a round, flat river stingray, grey-green and mottled darker, with a long whip of a tail and a barb near its root
    skin, spot = C('5e746a'), C('42544c')
    tail = path(lambda u: (0.24 * math.sin(u * 2.6), -0.2 - 0.8 * u), 26)
    p.part(tube(tail, taper(26, 0.08, 0.012)), dim(skin, 0.08), rim=0.05)
    p.part([(0.12, -0.44), (0.26, -0.56), (0.15, -0.54)], C('c8c0a8'), rim=0.05)
    for s in (-1, 1):
        p.part(ell(s * 0.09, -0.26, 0.07, 0.05, s * 0.4), dim(skin, 0.1), rim=0.05)
    def deco(d, p):
        r = random.Random(12)
        for i in range(22):
            a = r.uniform(0, 2 * math.pi); rr = r.uniform(0.1, 0.5)
            p.dot(rr * 0.85 * math.cos(a), 0.3 + rr * 0.8 * math.sin(a), r.uniform(0.025, 0.05), spot, d)
        p.line([(0, 0.66), (0, -0.04)], dim(skin, 0.15), 6, d)
    p.part(ell(0, 0.3, 0.54, 0.46), skin, deco, rim=0.06)
    for s in (-1, 1):
        p.eye(s * 0.12, 0.54, 0.036, white=False)
reg('VCEF_FreshwaterStingrayItem', freshwater_stingray, flat=True)

def frigid_swimmer(p, side):
    # a snow-white swimmer streaked with ice blue and lavender underneath, its thick body bending up and over itself
    # into a great hooked tail that ends in a broad fan, two small dark eyes in its blunt face
    skin, streak, under = C('eef2f6'), C('a4c0e4'), C('c4c4e4')
    if side:
        ctrl = [(0.62, 0.08), (-0.1, 0.22), (-0.76, 0.1), (-0.66, -0.66), (-0.12, -0.7)]
        def bez(u):
            pts = list(ctrl)
            while len(pts) > 1:
                pts = [(a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u) for a, b in zip(pts, pts[1:])]
            return pts[0]
        sp = path(bez, 40)
        rr = [0.22 * (1 - 0.55 * u) + 0.02 for u in [i / 39.0 for i in range(40)]]
        ex, ey = sp[-1]
        tx, ty = ex - sp[-3][0], ey - sp[-3][1]
        m = math.hypot(tx, ty); tx, ty = tx / m, ty / m
        nx, ny = -ty, tx
        p.part([(ex - tx * 0.04 + nx * 0.08, ey - ty * 0.04 + ny * 0.08), (ex + tx * 0.24 + nx * 0.26, ey + ty * 0.24 + ny * 0.26), (ex + tx * 0.14, ey + ty * 0.14),
                (ex + tx * 0.24 - nx * 0.26, ey + ty * 0.24 - ny * 0.26), (ex - tx * 0.04 - nx * 0.08, ey - ty * 0.04 - ny * 0.08)], lit(streak, 0.3), rim=0.05)
        def deco(d, p):
            low = []
            for i in range(0, 30):
                a = sp[max(0, i - 1)]; b = sp[min(len(sp) - 1, i + 1)]
                m = math.hypot(b[0] - a[0], b[1] - a[1]) or 1.0
                nx, ny = -(b[1] - a[1]) / m, (b[0] - a[0]) / m
                low.append((sp[i][0] - nx * rr[i] * 1.3, sp[i][1] - ny * rr[i] * 1.3))
            mid = [(sp[i][0], sp[i][1]) for i in range(0, 30)]
            d.polygon(p.Q(mid + low[::-1]), fill=under)
            for k in range(3):
                q = [(x, y - (rr[i] * (0.5 - 0.3 * k))) for i, (x, y) in enumerate(sp) if 8 <= i <= 34]
                p.line(q, streak, 6, d)
        p.part(tube(sp, rr), skin, deco)
        for x in (0.66, 0.74): p.dot(x, 0.02, 0.026, C('3a4048'))
        p.line([(0.74, 0.14), (0.82, 0.12)], dim(skin, 0.45), 4)
    else:
        sp = path(lambda u: (0.0, 0.66 - 1.4 * u), 30)
        rr = [0.2 * (1 - 0.5 * u) + 0.02 for u in [i / 29.0 for i in range(30)]]
        ex, ey = sp[-1]
        p.part([(0, ey + 0.08), (-0.26, ey - 0.16), (0, ey - 0.08), (0.26, ey - 0.16)], lit(streak, 0.3), rim=0.05)
        for s in (-1, 1): p.part(ell(s * 0.24, 0.3, 0.12, 0.05, s * -0.6), lit(streak, 0.3), rim=0.05)
        def deco(d, p):
            for k in (-1, 1):
                p.line([(k * 0.08, 0.5), (k * 0.06, -0.6)], streak, 6, d)
        p.part(tube(sp, rr), skin, deco)
        for s in (-1, 1): p.dot(s * 0.08, 0.66, 0.026, C('3a4048'))
reg('VCEF_FrigidSwimmer', frigid_swimmer)

def giant_polar_prawn(p, side):
    # a big salmon-pink cold-water prawn, curled tight, banded paler, with a red eye and long pink feelers
    shell = C('f49282')
    shrimp(p, side, shell, dim(shell, 0.25), R=0.36, span=0.85, eye=C('c81c1c'), feeler=C('f4b0a4'), leg=C('e47868'), stripes=lit(shell, 0.3))
reg('VCEF_GiantPolarPrawn', giant_polar_prawn)

def habdak_longfin(p, side):
    # a long grey-green fish with pale blotches, its body drawn out into a tapering tail and its fins long and
    # trailing, the lowest of them sweeping back almost to the tail
    skin, fin, spot = C('5a6e6a'), C('4a5c58'), C('a4beb6')
    B = Body(-0.86, 0.82, lambda t: 0.15 * blob(t, 0.66, 0.4, 1.6) + 0.02, lambda t: 0.16 * blob(t, 0.62, 0.4, 1.6) + 0.02,
             lambda t: 0.11 * blob(t, 0.66, 0.4, 1.6) + 0.02)
    caudal(p, side, B, 'point', fin, 0.5)
    dorsal(p, side, B, 0.32, 0.6, 0.1, fin, 'low')
    if side:
        x, y = B.M(True)(0.62, 0.6)
        p.part(tube(path(lambda u: (x - 0.78 * u, y + 0.1 * math.sin(u * math.pi) + 0.06 * u), 20), taper(20, 0.07, 0.02)), fin, rim=0.04)
    else:
        for s in (-1, 1):
            p.part(tube(path(lambda u, s=s: (s * (0.12 + 0.24 * u), 0.3 - 0.6 * u), 18), taper(18, 0.06, 0.02)), fin, rim=0.04)
    side_fin(p, side, B, 0.72, 0.15, fin)
    def deco(d, p):
        belly(d, p, B, side, lit(skin, 0.15), 0.4)
        M = B.M(side)
        for t, v, r in ((0.3, -0.3, 0.05), (0.45, 0.1, 0.06), (0.6, -0.4, 0.05), (0.72, 0.2, 0.045), (0.18, 0.0, 0.035), (0.52, -0.2, 0.03)):
            x, y = M(t, v)
            d.ellipse(p.Q([(x - r * 1.4, y - r * 0.7), (x + r * 1.4, y + r * 0.7)]), fill=spot)
    body(p, side, B, skin, deco)
    fisheye(p, side, B, 0.88, -0.25, 0.034)
reg('VCEF_HabdakLongfin', habdak_longfin)

def jellyfungus(p, side):
    # half jelly, half toadstool: a frilled charcoal cap splashed with white, a teal-green stalk under it, and teal
    # ribbons trailing behind
    cap, white, stalk, ribbon = C('4a5056'), C('eef0f0'), C('2a8a72'), C('3aa088', 220)
    if side:
        for k in range(4):
            y0 = -0.1 + k * 0.07
            p.part(tube(path(lambda u, y0=y0, k=k: (0.0 - 0.86 * u, y0 + 0.08 * math.sin(u * 6 + k)), 20), taper(20, 0.04, 0.014)), ribbon, rim=0.04)
        p.part(tube([(0.3, 0.0), (0.02, 0.02), (-0.18, 0.0)], [0.08, 0.07, 0.05]), stalk, rim=0.05)
        def deco(d, p):
            for x, y, r in ((0.55, -0.22, 0.07), (0.38, 0.12, 0.06), (0.62, 0.18, 0.05), (0.46, -0.02, 0.04)):
                p.dot(x, y, r, white, d)
        p.part(ell(0.5, 0.0, 0.2, 0.36, bump=lambda t: 1 + (0.06 * math.cos(9 * t) if math.cos(t) < -0.2 else 0)), cap, deco, rim=0.08)
        p.part(ell(0.32, 0.0, 0.05, 0.3), dim(cap, 0.3), rim=0.03)
    else:
        for k in range(5):
            a = k * 2 * math.pi / 5 + 0.3
            p.part(tube(path(lambda u, a=a: ((0.24 + 0.46 * u) * math.cos(a + 0.35 * math.sin(u * 4)), (0.24 + 0.46 * u) * math.sin(a + 0.35 * math.sin(u * 4))), 18), taper(18, 0.065, 0.025)), lit(ribbon, 0.1), rim=0.04)
        def deco(d, p):
            for i in range(14):
                a = i * 2 * math.pi / 14
                p.line([(0.08 * math.cos(a), 0.08 * math.sin(a)), (0.4 * math.cos(a), 0.4 * math.sin(a))], dim(cap, 0.2), 4, d)
            for x, y, r in ((-0.2, -0.18, 0.08), (0.18, 0.1, 0.07), (-0.05, 0.28, 0.06), (0.25, -0.2, 0.05), (-0.28, 0.12, 0.045)):
                p.dot(x, y, r, white, d)
        p.part(ell(0, 0, 0.44, 0.44, bump=lambda t: 1 + 0.05 * math.cos(12 * t)), cap, deco)
        p.part(ell(0, 0, 0.08, 0.08), stalk, rim=0.05)
reg('VCEF_Jellyfungus', jellyfungus)

def mud_splasher_carp(p, side):
    # a stout golden-tan carp with olive-green fins, big scales, a pale belly and short whiskers at its mouth
    skin, fin, pale = C('dcb46c'), C('6a9440'), C('f0dca8')
    B = Body(-0.6, 0.76, lambda t: 0.22 * blob(t, 0.55, 0.45) + 0.04, lambda t: 0.2 * blob(t, 0.5, 0.5) + 0.04,
             lambda t: 0.14 * blob(t, 0.55) + 0.03)
    caudal(p, side, B, 'fork', fin, 0.9)
    dorsal(p, side, B, 0.3, 0.6, 0.12, fin, 'flag')
    dorsal(p, side, B, 0.14, 0.28, 0.09, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.66, 0.15, fin)
    def deco(d, p):
        belly(d, p, B, side, pale, 0.3)
        M = B.M(side)
        for t in [0.18 + 0.08 * i for i in range(8)]:
            for v in ((-0.6, -0.2, 0.2, 0.6) if side else (-0.5, 0.0, 0.5)):
                x, y = M(t, v)
                d.arc(p.Q([(x - 0.035, y - 0.04), (x + 0.035, y + 0.04)]), 270, 90, fill=dim(skin, 0.18), width=4)
    body(p, side, B, skin, deco)
    if side:
        p.line([(0.74, 0.08), (0.8, 0.16)], dim(skin, 0.4), 4)
        p.line([(0.42, -0.2), (0.48, 0.0), (0.44, 0.18)], dim(skin, 0.25), 4)
    fisheye(p, side, B, 0.86, -0.25, 0.04)
reg('VCEF_MudSplasherCarp', mud_splasher_carp)

def mutant_flatfish(p, side):
    # a lopsided flatfish the colour of raw liver, blotched darker, with a frilled fin all round and both eyes, of
    # different sizes, crowded onto one side of its head
    skin, spot, fin = C('8a2428'), C('5a1418'), C('7a1e22')
    p.part([(0.0, -0.56), (-0.22, -0.84), (0.02, -0.76), (0.24, -0.86)], fin, rim=0.05)
    body_pts = ell(0.0, 0.0, 0.44, 0.62, bump=lambda t: 1 + 0.06 * math.cos(3 * t + 1) + 0.03 * math.sin(5 * t))
    p.part([(x * 1.16, y * 1.08) for x, y in body_pts], fin, rim=0.03)
    def deco(d, p):
        r = random.Random(14)
        for i in range(16): p.dot(r.uniform(-0.3, 0.3), r.uniform(-0.45, 0.45), r.uniform(0.03, 0.07), spot, d)
        p.line([(0.02, -0.5), (-0.04, 0.5)], dim(skin, 0.15), 5, d)
    p.part(body_pts, skin, deco)
    p.eye(0.12, 0.42, 0.07, C('d0a040'))
    p.eye(-0.06, 0.3, 0.045, C('d0a040'))
    p.line([(-0.12, 0.56), (0.02, 0.6)], OL, 4)
reg('VCEF_MutantFlatfish', mutant_flatfish, flat=True)

def ocular_fish(p, side):
    # a mud-brown fish whose whole head is one great glowing yellow eye, ringed by a ruff of red spines
    skin, fin, spine, eye = C('8a6838'), C('a88a48'), C('e02424'), C('f4f040')
    B = Body(-0.62, 0.56, lambda t: 0.2 * blob(t, 0.7, 0.3) + 0.04, lambda t: 0.2 * blob(t, 0.66, 0.3) + 0.04,
             lambda t: 0.15 * blob(t, 0.7, 0.3) + 0.03)
    caudal(p, side, B, 'fork', fin, 0.95)
    dorsal(p, side, B, 0.12, 0.4, 0.08, fin, 'low')
    def deco(d, p):
        scatter(d, p, B, side, 41, 14, (0.015, 0.03), dim(skin, 0.2))
        M = B.M(side)
        for t in (0.25, 0.4): p.line([M(t, -0.8), M(t, 0.8)], dim(skin, 0.15), 4, d)
    body(p, side, B, skin, deco)
    if side:
        for k in range(9):
            a = math.pi * (0.5 + 1.0 * k / 8.0)
            L = 0.4 + 0.1 * (k % 2)
            p.part([(0.46 + 0.13 * math.cos(a + 0.32), 0.13 * math.sin(a + 0.32)), (0.46 + L * math.cos(a), L * math.sin(a)), (0.46 + 0.13 * math.cos(a - 0.32), 0.13 * math.sin(a - 0.32))], spine, shade=False)
        p.part(ell(0.5, 0.0, 0.11, 0.13), eye, rim=0.05)
        p.shine(0.5, 0.0, 0.05, eye)
        p.dot(0.53, 0.0, 0.035, (30, 20, 10, 255))
        p.dot(0.48, -0.05, 0.02, (255, 255, 255, 230))
    else:
        for k in range(9):
            a = math.pi * (1.0 + 1.0 * k / 8.0)
            L = 0.3 + 0.06 * (k % 2)
            p.part([(0.13 * math.cos(a + 0.32), 0.46 - 0.13 * math.sin(a + 0.32)), (L * math.cos(a), 0.46 - L * math.sin(a) * 0.7), (0.13 * math.cos(a - 0.32), 0.46 - 0.13 * math.sin(a - 0.32))], spine, shade=False)
        p.part(ell(0, 0.5, 0.13, 0.1), eye, rim=0.05)
        p.shine(0, 0.52, 0.05, eye)
        p.dot(0, 0.55, 0.035, (30, 20, 10, 255))
reg('VCEF_OcularFish', ocular_fish)

def pink_blobfish(p, side):
    # a soft pink blobfish: a great sagging head with a drooping nose and a sulky mouth, little dark eyes, faint dark
    # freckles, and a body that dwindles to a small tail
    skin, spot, fin = C('f07ca4'), C('a84a68'), C('e8689a')
    if side:
        p.part([(-0.62, 0.02), (-0.86, -0.16), (-0.82, 0.04), (-0.86, 0.2)], fin, rim=0.05)
        def deco(d, p):
            for x, y in ((0.1, -0.18), (0.24, -0.1), (-0.06, -0.12), (0.34, -0.22)): p.dot(x, y, 0.022, spot, d)
            d.polygon(p.Q(spindle(-0.66, 0.6, lambda t: -0.06, lambda t: 0.4)), fill=lit(skin, 0.15))
        p.part(spindle(-0.68, 0.62, lambda t: 0.34 * blob(t, 0.68, 0.5, 1.3) + 0.04, lambda t: 0.3 * blob(t, 0.62, 0.4, 1.3) + 0.04), skin, deco)
        p.part(ell(0.6, 0.1, 0.16, 0.15), skin, rim=0.06)
        p.line(path(lambda u: (0.36 + 0.24 * u, 0.26 - 0.03 * math.sin(u * math.pi)), 10), dim(skin, 0.45), 6)
        p.dot(0.36, -0.12, 0.028, (30, 20, 26, 255))
        p.dot(0.355, -0.13, 0.008, (255, 255, 255, 220))
    else:
        p.part([(0, -0.62), (-0.16, -0.86), (0.0, -0.8), (0.16, -0.86)], fin, rim=0.05)
        for s in (-1, 1): p.part(ell(s * 0.36, 0.1, 0.12, 0.06, s * -0.6), fin, rim=0.05)
        def deco(d, p):
            for x, y in ((-0.12, 0.0), (0.14, -0.1), (0.0, 0.2), (-0.18, -0.24), (0.16, 0.28)): p.dot(x, y, 0.022, spot, d)
        p.part(swapxy(spindle(-0.66, 0.56, lambda t: 0.36 * blob(t, 0.66, 0.5, 1.3) + 0.04, lambda t: 0.36 * blob(t, 0.66, 0.5, 1.3) + 0.04)), skin, deco)
        p.part(ell(0, 0.58, 0.14, 0.14), skin, rim=0.06)
        for s in (-1, 1): p.dot(s * 0.16, 0.38, 0.026, (30, 20, 26, 255))
reg('VCEF_PinkBlobfish', pink_blobfish)

def propane_bag(p, side):
    # a floating bag of gas: a round, tight, blue-teal bladder speckled paler, trailing a feathery white plume
    skin, speck, plume = C('4a86b4'), C('6ab0b0'), C('eef4f8', 235)
    if side:
        for k, (y0, c) in enumerate(((-0.08, C('c8dcf0', 235)), (0.06, plume), (-0.02, plume))):
            p.part(tube(path(lambda u, y0=y0, k=k: (-0.14 - 0.66 * u, y0 - 0.22 * math.sin(u * 2.6 + k) * u), 18), [0.06 + 0.12 * math.sin(u * math.pi * 0.85) for u in [i / 17.0 for i in range(18)]]), c, rim=0.04)
        def deco(d, p):
            r = random.Random(19)
            for i in range(16): p.dot(r.uniform(-0.1, 0.6), r.uniform(-0.3, 0.3), r.uniform(0.02, 0.04), speck, d)
        p.part(ell(0.25, 0.0, 0.42, 0.4), skin, deco)
        p.part(ell(-0.18, 0.0, 0.08, 0.1), dim(skin, 0.15), rim=0.05)
        p.dot(0.54, -0.08, 0.026, (16, 20, 30, 255))
    else:
        for k, (x0, c) in enumerate(((-0.08, C('c8dcf0', 235)), (0.06, plume), (-0.02, plume))):
            p.part(tube(path(lambda u, x0=x0, k=k: (x0 - 0.22 * math.sin(u * 2.6 + k) * u, -0.14 - 0.66 * u), 18), [0.06 + 0.12 * math.sin(u * math.pi * 0.85) for u in [i / 17.0 for i in range(18)]]), c, rim=0.04)
        def deco(d, p):
            r = random.Random(19)
            for i in range(16): p.dot(r.uniform(-0.3, 0.3), r.uniform(-0.1, 0.6), r.uniform(0.02, 0.04), speck, d)
        p.part(ell(0, 0.25, 0.4, 0.42), skin, deco)
        for s in (-1, 1): p.dot(s * 0.14, 0.56, 0.024, (16, 20, 30, 255))
reg('VCEF_PropaneBag', propane_bag)

def raw_lobster(p, side):
    # a great orange-brown lobster with heavy, rounded claws and a rust-red tail fan
    shell, leg = C('d4783c'), C('b0602c')
    def deco(d, p):
        if side: p.line([(0.06, -0.08), (0.5, -0.09)], lit(shell, 0.2), 7, d)
        else: p.line([(0, -0.02), (0, 0.5)], lit(shell, 0.2), 7, d)
    lobster(p, side, shell, leg, C('dc8040'), claw_k=1.4, feeler=C('a85a2c'), fan=C('c25a30'), deco=deco)
reg('VCEF_RawLobster', raw_lobster)

def shadow_fry(p, side):
    # a newly hatched shadow: a round, plum-dark head and a short wriggling tail, a sheen of violet on top
    skin, sheen = C('4a2c6c'), C('7a5aa8')
    if side:
        p.part(tube(path(lambda u: (-0.1 - 0.7 * u, 0.06 + 0.1 * math.sin(u * 4)), 20), taper(20, 0.16, 0.03)), skin, rim=0.06)
        p.part(ell(0.25, -0.02, 0.4, 0.34), skin, lambda d, p: d.ellipse(p.Q([(0.0, -0.3), (0.4, -0.12)]), fill=sheen))
        p.eye(0.46, -0.06, 0.04, C('c0a0f0'), white=False)
    else:
        p.part(tube(path(lambda u: (0.1 * math.sin(u * 4), -0.1 - 0.7 * u), 20), taper(20, 0.12, 0.03)), skin, rim=0.06)
        p.part(ell(0, 0.25, 0.32, 0.4), skin, lambda d, p: d.ellipse(p.Q([(-0.15, 0.0), (0.15, 0.4)]), fill=sheen))
        for s in (-1, 1): p.eye(s * 0.16, 0.48, 0.035, C('c0a0f0'), white=False)
reg('VCEF_ShadowFry', shadow_fry)

def shortfin_mako(p, side):
    # a sleek shortfin mako: steel-blue above and snow-white below, a sharp cone of a snout, a big black eye, ragged
    # teeth showing, long pectoral fins and a tall crescent tail
    skin, pale, fin = C('3c5c9c'), C('eef2f6'), C('344f86')
    B = Body(-0.66, 0.92, lambda t: 0.15 * blob(t, 0.5, 0.65) + 0.03, lambda t: 0.14 * blob(t, 0.45, 0.65) + 0.03,
             lambda t: 0.13 * blob(t, 0.5, 0.65) + 0.03)
    if side:
        bx = B.x(0)
        p.part([(bx + 0.08, -0.04), (bx - 0.24, -0.46), (bx - 0.12, -0.04), (bx - 0.2, 0.3), (bx + 0.08, 0.04)], fin, rim=0.05)
    else:
        caudal(p, side, B, 'fork', fin, 0.9)
    dorsal(p, side, B, 0.44, 0.62, 0.24, fin, 'tri')
    dorsal(p, side, B, 0.08, 0.14, 0.05, fin, 'tri')
    dorsal(p, side, B, 0.08, 0.14, 0.05, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.66, 0.24, fin, kind='wing')
    def deco(d, p):
        belly(d, p, B, side, pale, 0.15)
        if side:
            for k in range(5):
                x = 0.48 + k * 0.035
                p.line([(x, -0.08), (x - 0.02, 0.06)], dim(skin, 0.3), 3, d)
    body(p, side, B, skin, deco)
    if side:
        p.line([(0.66, 0.08), (0.86, 0.06)], OL, 4)
        for i in range(5): p.part([(0.68 + i * 0.035, 0.08), (0.7 + i * 0.035, 0.12), (0.715 + i * 0.035, 0.08)], pale, rim=0.02)
    fisheye(p, side, B, 0.84, -0.15, 0.04, white=False)
reg('VCEF_ShortfinMakoSharkItem', shortfin_mako)

def slimefish(p, side):
    # a lumpy, slime-yellow fish dotted darker, its head spread sideways into two soft lobes like a hammer
    skin, spot = C('aaa63a'), C('d8d060')
    if side:
        p.part([(-0.56, 0.0), (-0.82, -0.2), (-0.76, 0.02), (-0.84, 0.22)], dim(skin, 0.1), rim=0.05)
        def deco(d, p):
            r = random.Random(23)
            for i in range(14): p.dot(r.uniform(-0.45, 0.6), r.uniform(-0.18, 0.16), r.uniform(0.015, 0.03), spot, d)
        p.part(spindle(-0.6, 0.7, lambda t: 0.2 * blob(t, 0.6, 0.4) + 0.03 + 0.03 * math.sin(t * 17), lambda t: 0.18 * blob(t, 0.55, 0.4) + 0.03 + 0.03 * math.cos(t * 13)), skin, deco)
        p.part(ell(0.66, -0.04, 0.1, 0.16), skin, rim=0.05)
        p.eye(0.66, -0.1, 0.03, C('606020'))
        for x in (-0.2, 0.15): p.part(ell(x, 0.24, 0.08, 0.05, 0.5), dim(skin, 0.1), rim=0.05)
    else:
        p.part([(0, -0.56), (-0.2, -0.82), (0.0, -0.76), (0.2, -0.84)], dim(skin, 0.1), rim=0.05)
        for s in (-1, 1):
            for y in (-0.15, 0.2): p.part(ell(s * 0.26, y, 0.1, 0.06, s * -0.4), dim(skin, 0.1), rim=0.05)
        def deco(d, p):
            r = random.Random(23)
            for i in range(14): p.dot(r.uniform(-0.15, 0.15), r.uniform(-0.45, 0.55), r.uniform(0.015, 0.03), spot, d)
        p.part(swapxy(spindle(-0.6, 0.6, lambda t: 0.2 * blob(t, 0.6, 0.4) + 0.03 + 0.025 * math.sin(t * 17), lambda t: 0.2 * blob(t, 0.6, 0.4) + 0.03 + 0.025 * math.cos(t * 13))), skin, deco)
        p.part(ell(0, 0.62, 0.42, 0.11, bump=lambda t: 1 + 0.08 * math.cos(4 * t)), skin, rim=0.06)
        for s in (-1, 1): p.eye(s * 0.34, 0.6, 0.032, C('606020'))
reg('VCEF_Slimefish', slimefish)

def spiderfish(p, side):
    # a spined, ink-grey deep fish that stands on the sea floor on three long pale fin rays like stilts, a streamer of
    # a tail behind, little yellow lights round its face and long spines along its back
    skin, leg, light = C('3a3448'), C('c4d4dc'), C('e8d84a')
    B = Body(-0.5, 0.66, lambda t: 0.13 * blob(t, 0.55, 0.5) + 0.03, lambda t: 0.12 * blob(t, 0.5, 0.5) + 0.03,
             lambda t: 0.1 * blob(t, 0.55) + 0.02)
    if side:
        for x0, x1 in ((0.3, 0.42), (0.18, 0.06), (-0.3, -0.4)):
            pts = [(x0, 0.06), ((x0 + x1) / 2 + 0.02, 0.36), (x1, 0.62)]
            p.line(pts, OL, 14); p.line(pts, leg, 7)
        pts = path(lambda u: (-0.46 - 0.48 * u, 0.0 - 0.08 * math.sin(u * 4)), 16)
        p.line(pts, OL, 13); p.line(pts, leg, 6)
        for k in range(7):
            x = -0.3 + k * 0.12
            p.part([(x - 0.03, -0.08), (x - 0.12 - 0.02 * k, -0.36 - 0.04 * (k % 2)), (x + 0.03, -0.08)], dim(skin, 0.15), rim=0.04)
    else:
        for s in (-1, 1):
            for y0, a in ((0.3, 0.6), (0.1, 0.1), (-0.3, -0.4)):
                pts = [(s * 0.06, y0), (s * 0.36, y0 + 0.1 * a), (s * 0.62, y0 + 0.2 * a)]
                p.line(pts, OL, 14); p.line(pts, leg, 7)
        pts = path(lambda u: (0.06 * math.sin(u * 4), -0.46 - 0.48 * u), 16)
        p.line(pts, OL, 13); p.line(pts, leg, 6)
    body(p, side, B, skin, lambda d, p: scatter(d, p, B, side, 29, 10, (0.012, 0.022), dim(skin, 0.3)))
    M = B.M(side)
    for t, v in ((0.88, 0.3), (0.84, 0.6), (0.92, 0.0), (0.8, -0.4)):
        x, y = M(t, v if side else v * 0.8)
        p.shine(x, y, 0.016, light)
    fisheye(p, side, B, 0.9, -0.3, 0.026, light, white=False)
reg('VCEF_Spiderfish', spiderfish)

def spinyfish(p, side):
    # a long, dark-green fish with a tall sail of a back fin striped acid yellow-green, short stubby fins beneath it
    # like little legs, and a paler belly
    skin, sail, stripe, pale = C('357846'), C('2a6a3a'), C('c8dc40'), C('7aae6a')
    B = Body(-0.66, 0.78, lambda t: 0.14 * blob(t, 0.55, 0.5) + 0.03, lambda t: 0.14 * blob(t, 0.5, 0.5) + 0.03,
             lambda t: 0.11 * blob(t, 0.55) + 0.02)
    caudal(p, side, B, 'fork', sail, 0.85)
    if side:
        M = B.M(True)
        pts = [M(0.2, -1)]
        for k in range(7):
            t = 0.22 + k * 0.07
            x, y = M(t, -1)
            h = 0.36 * math.sin(math.pi * (k + 0.5) / 7.0) + 0.08
            pts += [(x - 0.04, y - h), (x + 0.02, y - h * 0.55)]
        pts.append(M(0.72, -1))
        def sd(d, p):
            for k in range(7):
                t = 0.22 + k * 0.07
                x, y = M(t, -1)
                h = 0.36 * math.sin(math.pi * (k + 0.5) / 7.0) + 0.08
                p.line([(x, y), (x - 0.04, y - h)], stripe, 7, d)
        p.part(pts, sail, sd, rim=0.04)
        for t in (0.25, 0.42, 0.6):
            x, y = M(t, 1)
            p.part(tube([(x, y - 0.02), (x - 0.03, y + 0.1)], [0.035, 0.04]), dim(skin, 0.1), rim=0.04)
    else:
        p.part(tube(path(lambda u: (0.0, -0.3 + 0.62 * u), 12), [0.05] * 12), stripe, rim=0.04)
        for s in (-1, 1):
            for y in (-0.2, 0.1, 0.36): p.part(ell(s * 0.15, y, 0.06, 0.035, s * -0.4), dim(skin, 0.1), rim=0.04)
    def deco(d, p):
        belly(d, p, B, side, pale, 0.3)
    body(p, side, B, skin, deco)
    if not side: p.part(tube(path(lambda u: (0.0, -0.3 + 0.62 * u), 12), [0.035] * 12), stripe, rim=0.04)
    fisheye(p, side, B, 0.88, -0.25, 0.036)
reg('VCEF_Spinyfish', spinyfish)

def sturgeon(p, side):
    # an old, long sturgeon, grey-brown and paler above, a row of bony white plates down its back and along its
    # flanks, a pointed shovel snout with whiskers under it, and a shark-like tail
    skin, pale, plate, fin = C('8a7a68'), C('b4a892'), C('e4dccc'), C('6e6052')
    B = Body(-0.7, 0.94, lambda t: 0.13 * blob(t, 0.45, 0.8) + 0.02, lambda t: 0.12 * blob(t, 0.45, 0.8) + 0.02,
             lambda t: 0.13 * blob(t, 0.45, 0.8) + 0.02)
    if side:
        bx = B.x(0)
        p.part([(bx + 0.08, -0.03), (bx - 0.26, -0.3), (bx - 0.14, -0.02), (bx - 0.1, 0.14), (bx + 0.08, 0.04)], fin, rim=0.05)
    else:
        caudal(p, side, B, 'fork', fin, 0.8)
    dorsal(p, side, B, 0.06, 0.16, 0.09, fin, 'tri')
    dorsal(p, side, B, 0.06, 0.16, 0.07, fin, 'tri', where='bot')
    side_fin(p, side, B, 0.66, 0.15, fin)
    def deco(d, p):
        back(d, p, B, side, pale, -0.45, 0.05, 0.85)
        M = B.M(side)
        rows = (-0.95, 0.2) if side else (0.0, -0.75, 0.75)
        for v in rows:
            for k in range(12):
                x, y = M(0.12 + k * 0.06, v)
                d.polygon(p.Q([(x - 0.025, y), (x, y - 0.025), (x + 0.025, y), (x, y + 0.025)]), fill=plate)
    body(p, side, B, skin, deco)
    if side:
        for x in (0.8, 0.84):
            p.line([(x, 0.05), (x - 0.01, 0.12)], dim(skin, 0.35), 3)
    fisheye(p, side, B, 0.8, -0.35, 0.028)
reg('VCEF_Sturgeon', sturgeon)

# ======================================================================== rendering
def render(name):
    draw, k, flat = ART[name]
    p = Pic(k); draw(p, False); south = p.done()
    if flat:
        east = south.rotate(90)
    else:
        p = Pic(k); draw(p, True); east = p.done()
    north = ImageOps.flip(south)
    for v, im in (('east', east), ('south', south), ('north', north)):
        im.save(ANIMAL + name + '_' + v + '.png')
    return east, south, north

def extent(im):
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    b = a.getbbox()
    if b is None: return 0.0, 0.0
    return (b[2] - b[0]) / 224.0, (b[3] - b[1]) / 224.0

def fill_line(name):
    east = Image.open(ANIMAL + name + '_east.png'); north = Image.open(ANIMAL + name + '_north.png')
    ew, eh = extent(east); nw, nh = extent(north)
    return '            { "%s", new[] { %.3ff, %.3ff, %.3ff, %.3ff, %.3ff } },' % (name, max(ew, eh, nw, nh), ew, eh, nw, nh)

def sheet(names, out):
    s = Image.new('RGBA', (224 * 4, 224 * len(names)), (58, 70, 82, 255))
    d = ImageDraw.Draw(s)
    for i, n in enumerate(names):
        views = render(n)
        try:
            ref = Image.open(REF + n + '.png').convert('RGBA').resize((200, 200), Image.LANCZOS)
            s.alpha_composite(ref, (12, 224 * i + 12))
        except IOError:
            pass
        for j, im in enumerate(views):
            s.alpha_composite(im, (224 * (j + 1), 224 * i))
        d.text((4, 224 * i + 2), n, fill=(255, 255, 255, 255))
    s.save(out)

if __name__ == '__main__':
    args = sys.argv[1:]
    if args and args[0] == 'fill':
        for n in (args[1:] or list(ART)): print(fill_line(n))
    elif args and args[0] == 'sheet':
        out = args[1]; names = args[2:] or list(ART)
        sheet(names, out)
    else:
        for n in (args or list(ART)): render(n)
