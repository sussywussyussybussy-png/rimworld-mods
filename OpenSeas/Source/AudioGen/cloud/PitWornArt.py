# The cesspit's diving gear as worn (user request, 11 Dec): every suit, liner and helmet gets its own worn picture,
# drawn here by hand, instead of a recoloured vanilla parka, power armour, shirt or advanced helmet.
#   python3 Source/AudioGen/cloud/PitWornArt.py [name ...]
# Writes Textures/OpenSeas/Cesspit/Worn/<Name>_<Body>_<south|north|east>.png (256 px) for the five adult body types,
# and <Name>_<south|north|east>.png for the helmets. The body outline for each body type and facing is taken from
# Mother Carey's mantle as worn (it was fitted on a vanilla long coat): its back view gives the whole silhouette, used
# for the front too; its side view has its collar notch filled. Everything inside is painted here.
# The suits, liners and the brass pit helmet are painted in greys: their defs tint them (as they tint the icons), so
# light greys take the colour and darks stay dark. The glass-faced helmet has no tint and is painted in full colour.
import math, os, sys
import numpy as np
from PIL import Image, ImageDraw

MANTLE = 'Textures/OpenSeas/Carey/Mantle/CareyMantle_%s_%s.png'
OUT = 'Textures/OpenSeas/Cesspit/Worn/'
N = 256
BODIES = ['Male', 'Female', 'Thin', 'Hulk', 'Fat']
DIRS = ['south', 'north', 'east']
OUTLINE = np.array([22, 28, 34], dtype=np.float32)

# ---- masks
def shift(m, dx, dy):
    o = np.zeros_like(m)
    h, w = m.shape
    xs, xd = (0, dx) if dx >= 0 else (-dx, 0)
    ys, yd = (0, dy) if dy >= 0 else (-dy, 0)
    o[yd:h - ys if ys else h, xd:w - xs if xs else w] = m[ys:h - yd if yd else h, xs:w - xd if xd else w]
    return o

def erode(m, r):
    o = m.copy()
    for dy in range(-r, r + 1):
        for dx in range(-r, r + 1):
            if dx * dx + dy * dy <= r * r: o &= shift(m, dx, dy)
    return o

def dilate(m, r):
    o = m.copy()
    for dy in range(-r, r + 1):
        for dx in range(-r, r + 1):
            if dx * dx + dy * dy <= r * r: o |= shift(m, dx, dy)
    return o

def hull(points):
    pts = sorted(set(points))
    if len(pts) < 3: return pts
    def cross(o, a, b): return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])
    lo, hi = [], []
    for p in pts:
        while len(lo) >= 2 and cross(lo[-2], lo[-1], p) <= 0: lo.pop()
        lo.append(p)
    for p in reversed(pts):
        while len(hi) >= 2 and cross(hi[-2], hi[-1], p) <= 0: hi.pop()
        hi.append(p)
    return lo[:-1] + hi[:-1]

def hull_fill(m, y0, y1):
    # the convex hull of the rows y0..y1 (the shoulders and chest), added to the mask: closes the collar notch
    ys, xs = np.nonzero(m[y0:y1])
    h = hull([(int(x), int(y) + y0) for x, y in zip(xs, ys)])
    im = Image.fromarray((m * 255).astype(np.uint8))
    ImageDraw.Draw(im).polygon(h, fill=255)
    return np.array(im) > 127

def box(f, r):
    # a box blur of radius r, both ways
    k = 2 * r + 1
    p = np.pad(f, r, mode='edge')
    c = np.cumsum(np.cumsum(p, axis=0), axis=1)
    c = np.pad(c, ((1, 0), (1, 0)))
    return (c[k:, k:] - c[:-k, k:] - c[k:, :-k] + c[:-k, :-k]) / (k * k)

def soften(m, r):
    # round off corners: blur and threshold
    return box(m.astype(np.float32), r) > 0.5

_cache = {}
def body_mask(body, d):
    key = (body, d)
    if key in _cache: return _cache[key]
    src = 'north' if d != 'east' else 'east'
    a = np.array(Image.open(MANTLE % (body, src)).convert('RGBA'))[:, :, 3] > 60
    ys = np.nonzero(a.any(axis=1))[0]
    if d == 'east':
        a = hull_fill(a, ys[0], ys[-1] + 1)      # a bulky suit side on: the coat's hanging front edge filled out
    a = dilate(erode(a, 5), 5)          # the mantle's ragged edges smoothed away
    ys = np.nonzero(a.any(axis=1))[0]
    a[ys[-1] - 16:, :] = False          # and its feathered hem cut off straight
    a = dilate(erode(a, 3), 3)
    a = soften(a, 5)
    _cache[key] = a
    return a

def bbox(m):
    ys = np.nonzero(m.any(axis=1))[0]; xs = np.nonzero(m.any(axis=0))[0]
    return xs[0], ys[0], xs[-1], ys[-1]


# ---- painting
class Canvas:
    """A body-shaped canvas: paint greys or colours on a PIL layer, then keep only what is inside the mask."""
    def __init__(self, mask, base):
        self.m = mask.copy()
        self.x0, self.y0, self.x1, self.y1 = bbox(mask)
        self.W = self.x1 - self.x0; self.H = self.y1 - self.y0
        self.im = Image.new('RGB', (N, N), base)
        self.d = ImageDraw.Draw(self.im)

    def P(self, u, v):
        return (self.x0 + u * self.W, self.y0 + v * self.H)

    def R(self, u0, v0, u1, v1):
        a = self.P(u0, v0); b = self.P(u1, v1)
        return [a[0], a[1], b[0], b[1]]

    def front(self, v):
        # the u of the body's front edge (its rightmost pixel) at height v
        y = int(min(self.y1, max(self.y0, self.y0 + v * self.H)))
        xs = np.nonzero(self.m[y])[0]
        return ((xs[-1] if len(xs) else self.x1) - self.x0) / float(max(1, self.W))

    def back(self, v):
        y = int(min(self.y1, max(self.y0, self.y0 + v * self.H)))
        xs = np.nonzero(self.m[y])[0]
        return ((xs[0] if len(xs) else self.x0) - self.x0) / float(max(1, self.W))

    def cut_legs(self, v0=0.8, w=0.07):
        # a notch between the legs, from the bottom up to v0
        img = Image.fromarray((self.m * 255).astype(np.uint8))
        cx = self.x0 + self.W / 2.0
        ImageDraw.Draw(img).polygon([(cx - self.W * w / 2, self.y1 + 2), (cx, self.y0 + v0 * self.H), (cx + self.W * w / 2, self.y1 + 2)], fill=0)
        self.m = np.array(img) > 127

    def noise(self, amount, seed):
        rng = np.random.RandomState(seed)
        a = np.array(self.im).astype(np.float32)
        n = box(rng.uniform(-1, 1, (N, N)).astype(np.float32), 1) * amount
        a += n[:, :, None]
        self.im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)); self.d = ImageDraw.Draw(self.im)

    def finish(self, path, outline=3):
        m = self.m
        a = np.array(self.im).astype(np.float32)
        ys, xs = np.mgrid[0:N, 0:N]
        u = (xs - self.x0) / max(1, self.W); v = (ys - self.y0) / max(1, self.H)
        a *= (1.07 - 0.12 * u - 0.07 * v)[:, :, None]                      # light from the upper left
        lit = m & ~shift(m, 4, 4)                                           # the upper-left rim catches it
        dark = m & ~shift(m, -4, -4)                                        # the lower-right rim falls away
        a[lit] = a[lit] * 0.75 + 255 * 0.25
        a[dark] *= 0.72
        edge = m & ~erode(m, outline)
        a[edge] = OUTLINE
        rgba = np.zeros((N, N, 4), np.uint8)
        rgba[:, :, :3] = np.clip(a, 0, 255).astype(np.uint8)
        rgba[:, :, 3] = m * 255
        os.makedirs(OUT, exist_ok=True)
        Image.fromarray(rgba).save(path)

def line(c, pts, fill, w):
    c.d.line([c.P(u, v) for u, v in pts], fill=fill, width=w)

def band(c, v0, v1, fill, u0=-0.1, u1=1.1, edge=60):
    c.d.rectangle(c.R(u0, v0, u1, v1), fill=fill)
    line(c, [(u0, v0), (u1, v0)], (edge,) * 3, 2)
    line(c, [(u0, v1), (u1, v1)], (edge,) * 3, 2)

def disc(c, u, v, r, fill, outline=None, w=2):
    x, y = c.P(u, v); rr = r * c.W
    c.d.ellipse([x - rr, y - rr, x + rr, y + rr], fill=fill, outline=outline, width=w)

def lamp(c, u, v, r):
    disc(c, u, v, r, (52, 52, 56), (30, 30, 34), 3)
    disc(c, u, v, r * 0.68, (250, 250, 250))
    disc(c, u - r * 0.25, v - r * 0.02, r * 0.18, (255, 255, 255))
    x, y = c.P(u, v); rr = r * c.W * 0.84
    c.d.arc([x - rr, y - rr, x + rr, y + rr], 200, 290, fill=(150, 150, 150), width=2)

def bolts(c, u, v, r, n, fill=(80, 80, 84)):
    for k in range(n):
        a = 2 * math.pi * k / n
        disc(c, u + r * math.cos(a), v + r * math.sin(a) * c.W / c.H, 0.018, fill)

# ---- the pit suit: rubbered canvas, steel bands at the joints, a laced front, heavy boots
def garden(body, d):
    c = Canvas(body_mask(body, d), (214, 214, 214))
    if d != 'east': c.cut_legs()
    c.noise(7, 11)
    # canvas weave: faint diagonal stitching
    for k in range(-6, 14):
        line(c, [(k * 0.09, 0.08), (k * 0.09 - 0.25, 0.55)], (204, 204, 204), 1)
    band(c, 0.9, 1.05, (104, 104, 108), edge=40)                          # heavy boots
    band(c, 0.78, 0.83, (238, 238, 238))                                   # steel knee bands
    band(c, 0.53, 0.59, (118, 118, 122), edge=40)                          # the belt
    if d == 'south':
        disc(c, 0.5, 0.565, 0.045, (236, 236, 236), (50, 50, 54))          # buckle
        c.d.rectangle(c.R(-0.1, 0.0, 1.1, 0.04), fill=(236, 236, 236))      # the collar flange the helmet seals to
        line(c, [(0.12, 0.05), (0.88, 0.05)], (60, 60, 64), 2)
        line(c, [(0.5, 0.06), (0.5, 0.52)], (150, 150, 154), 2)             # the laced front, as on the icon
        for k in range(8):
            v = 0.1 + k * 0.053
            line(c, [(0.47, v), (0.53, v + 0.025)], (70, 70, 74), 2)
        for u in (0.14, 0.86):                                             # sleeves: a seam and a steel cuff
            line(c, [(u, 0.2), (u, 0.5)], (160, 160, 164), 2)
        band(c, 0.46, 0.5, (238, 238, 238), -0.1, 0.2); band(c, 0.46, 0.5, (238, 238, 238), 0.8, 1.1)
    elif d == 'north':
        c.d.rectangle(c.R(-0.1, 0.0, 1.1, 0.04), fill=(236, 236, 236))
        line(c, [(0.12, 0.05), (0.88, 0.05)], (60, 60, 64), 2)
        line(c, [(0.5, 0.06), (0.5, 0.88)], (150, 150, 154), 2)             # back seam
        line(c, [(0.24, 0.06), (0.42, 0.53)], (90, 90, 94), 4)             # harness straps
        line(c, [(0.76, 0.06), (0.58, 0.53)], (90, 90, 94), 4)
        disc(c, 0.5, 0.2, 0.07, (232, 232, 232), (50, 50, 54), 3)           # the air line's coupling
        disc(c, 0.5, 0.2, 0.03, (70, 70, 74))
        band(c, 0.46, 0.5, (238, 238, 238), -0.1, 0.2); band(c, 0.46, 0.5, (238, 238, 238), 0.8, 1.1)
    else:
        c.d.rectangle(c.R(0.2, 0.0, 1.1, 0.04), fill=(236, 236, 236))
        line(c, [(0.3, 0.05), (1.0, 0.05)], (60, 60, 64), 2)
        # the arm, hanging at the side
        # the sleeve: a seam from the shoulder down, a steel cuff and a dark rubber glove at the hip
        line(c, [(0.36, 0.1), (0.42, 0.3), (0.46, 0.48)], (150, 150, 154), 3)
        line(c, [(0.62, 0.12), (0.62, 0.3), (0.6, 0.48)], (150, 150, 154), 3)
        c.d.rounded_rectangle(c.R(0.43, 0.46, 0.63, 0.5), radius=3, fill=(238, 238, 238), outline=(60, 60, 64), width=2)
        c.d.rounded_rectangle(c.R(0.44, 0.5, 0.62, 0.62), radius=0.06 * c.W, fill=(96, 96, 100), outline=(40, 40, 44), width=2)
        line(c, [(0.84, 0.08), (0.84, 0.5)], (150, 150, 154), 2)             # the laced front, side on
        for k in range(7):
            v = 0.1 + k * 0.055
            line(c, [(0.81, v), (0.87, v + 0.025)], (70, 70, 74), 2)
    c.finish(OUT + 'PitSuitGarden_%s_%s.png' % (body, d))

# ---- the deep pit suit: round ribbed rubber, great shoulder pads, a lamp in the chest, an air pack on the back
def deep(body, d):
    c = Canvas(body_mask(body, d), (204, 204, 204))
    if d != 'east': c.cut_legs()
    c.noise(4, 12)
    for k in range(6):                                                     # the rubber's ribs: a groove and a lit roll under it
        v = 0.2 + k * 0.12
        line(c, [(-0.1, v), (1.1, v)], (118, 118, 122), 3)
        line(c, [(-0.1, v + 0.018), (1.1, v + 0.018)], (240, 240, 240), 3)
    band(c, 0.9, 1.05, (96, 96, 100), edge=40)                             # weighted boots
    c.d.rectangle(c.R(-0.1, 0.0, 1.1, 0.06), fill=(226, 226, 226))         # a thick collar ring
    line(c, [(-0.1, 0.06), (1.1, 0.06)], (54, 54, 58), 3)
    if d == 'south':
        for u in (0.17, 0.83):                                             # shoulder pads
            disc(c, u, 0.17, 0.13, (228, 228, 228), (40, 40, 44), 3)
            bolts(c, u, 0.17, 0.08, 6)
        lamp(c, 0.5, 0.33, 0.1)
        band(c, 0.56, 0.6, (118, 118, 122), 0.25, 0.75, 40)                # the weight belt
        for u in (0.33, 0.43, 0.57, 0.67):
            c.d.rectangle(c.R(u - 0.035, 0.555, u + 0.035, 0.605), fill=(90, 90, 94), outline=(40, 40, 44))
    elif d == 'north':
        for u in (0.17, 0.83):
            disc(c, u, 0.17, 0.13, (228, 228, 228), (40, 40, 44), 3)
            bolts(c, u, 0.17, 0.08, 6)
        c.d.rounded_rectangle(c.R(0.27, 0.1, 0.73, 0.52), radius=0.06 * c.W, fill=(176, 176, 180), outline=(40, 40, 44), width=3)   # the air pack
        for u in (0.38, 0.62):                                             # its two bottles
            c.d.rounded_rectangle(c.R(u - 0.085, 0.13, u + 0.085, 0.49), radius=0.08 * c.W, fill=(226, 226, 226), outline=(50, 50, 54), width=2)
            line(c, [(u - 0.04, 0.17), (u - 0.04, 0.44)], (250, 250, 250), 2)
        line(c, [(0.3, 0.1), (0.16, 0.03)], (60, 60, 64), 4)               # hoses up to the helmet
        line(c, [(0.7, 0.1), (0.84, 0.03)], (60, 60, 64), 4)
    else:
        c.d.rounded_rectangle(c.R(c.back(0.3) - 0.1, 0.1, c.back(0.3) + 0.2, 0.52), radius=0.05 * c.W, fill=(176, 176, 180), outline=(40, 40, 44), width=3)    # the pack, side on
        disc(c, 0.48, 0.18, 0.15, (228, 228, 228), (40, 40, 44), 3)
        bolts(c, 0.48, 0.18, 0.09, 6)
        # the lamp's lens, side on, at the front of the chest
        x, y = c.P(c.front(0.33) - 0.03, 0.33); rw, rh = 0.06 * c.W, 0.1 * c.W
        c.d.ellipse([x - rw, y - rh, x + rw, y + rh], fill=(250, 250, 250), outline=(30, 30, 34), width=3)
        band(c, 0.56, 0.6, (118, 118, 122), 0.2, 1.1, 40)
    c.finish(OUT + 'PitSuitDeep_%s_%s.png' % (body, d))

def pauldron(c, u, v, r):
    seam = (44, 44, 50)
    x, y = c.P(u, v); rr = r * c.W
    c.d.ellipse([x - rr, y - rr * 0.9, x + rr, y + rr * 0.9], fill=(220, 220, 226), outline=seam, width=3)
    for k in (0.45, 0.75):
        c.d.arc([x - rr * k, y - rr * 0.9 * k, x + rr * k, y + rr * 0.9 * k], 180, 360, fill=seam, width=2)
    c.d.ellipse([x - rr * 0.18, y - rr * 0.18, x + rr * 0.18, y + rr * 0.18], fill=(120, 120, 126), outline=seam, width=2)

# ---- the abyssal pit suit: plate armour over the rubber, square pauldrons, a lamp, white air lines down the legs
def abyss(body, d):
    c = Canvas(body_mask(body, d), (196, 196, 200))
    if d != 'east': c.cut_legs(0.78, 0.08)
    c.noise(3, 13)
    seam = (40, 40, 46); plate = (250, 250, 252); pipe = (255, 255, 255)
    c.d.rectangle(c.R(-0.1, 0.0, 1.1, 0.06), fill=(150, 150, 156))
    line(c, [(-0.1, 0.06), (1.1, 0.06)], seam, 3)
    if d in ('south', 'north'):
        c.d.rounded_rectangle(c.R(0.2, 0.1, 0.8, 0.44), radius=0.08 * c.W, fill=plate, outline=seam, width=3)     # breast or back plate
        for k in range(3):                                                 # the belly's lames
            v = 0.45 + k * 0.055
            c.d.rounded_rectangle(c.R(0.24, v, 0.76, v + 0.05), radius=0.02 * c.W, fill=(226, 226, 230), outline=seam, width=2)
        for u in (0.12, 0.88):                                             # domed pauldrons, ridged
            pauldron(c, u, 0.17, 0.17)
        for u0, u1 in ((0.04, 0.47), (0.53, 0.96)):                        # leg plates
            for v0, v1 in ((0.64, 0.76), (0.77, 0.89), (0.9, 1.05)):
                c.d.rounded_rectangle(c.R(u0, v0, u1, v1), radius=0.03 * c.W, fill=(232, 232, 236), outline=seam, width=2)
        for u in (0.25, 0.75):                                             # the white air lines down each leg
            line(c, [(u, 0.62), (u, 1.0)], pipe, 2)
        if d == 'south':
            lamp(c, 0.5, 0.27, 0.1)
            line(c, [(0.41, 0.3), (0.22, 0.44), (0.25, 0.62)], pipe, 2)     # from the lamp, as on the icon
            line(c, [(0.59, 0.3), (0.78, 0.44), (0.75, 0.62)], pipe, 2)
        else:
            disc(c, 0.5, 0.27, 0.13, (60, 60, 66), seam, 3)                 # the scrubber on the back, vented
            for k in range(-2, 3):
                line(c, [(0.5 + k * 0.035, 0.19), (0.5 + k * 0.035, 0.35)], (130, 130, 136), 2)
            line(c, [(0.5, 0.4), (0.5, 0.6)], seam, 3)                      # the spine ridge
    else:
        c.d.rounded_rectangle(c.R(0.35, 0.1, 1.1, 0.44), radius=0.08 * c.W, fill=plate, outline=seam, width=3)
        c.d.rounded_rectangle(c.R(-0.1, 0.12, 0.3, 0.42), radius=0.05 * c.W, fill=(200, 200, 206), outline=seam, width=3)   # the back plate's edge
        for k in range(3):
            v = 0.45 + k * 0.055
            c.d.rounded_rectangle(c.R(-0.1, v, 1.1, v + 0.05), radius=0.02 * c.W, fill=(226, 226, 230), outline=seam, width=2)
        pauldron(c, 0.46, 0.17, 0.2)
        for v0, v1 in ((0.64, 0.76), (0.77, 0.89), (0.9, 1.05)):
            c.d.rounded_rectangle(c.R(-0.1, v0, 1.1, v1), radius=0.03 * c.W, fill=(232, 232, 236), outline=seam, width=2)
        line(c, [(0.6, 0.62), (0.6, 1.0)], pipe, 2)
        x, y = c.P(c.front(0.27) - 0.03, 0.27); rw, rh = 0.06 * c.W, 0.1 * c.W
        c.d.ellipse([x - rw, y - rh, x + rw, y + rh], fill=(250, 250, 250), outline=(30, 30, 34), width=3)
    c.finish(OUT + 'PitSuitAbyss_%s_%s.png' % (body, d))

# ---- the liners: thin suits worn under the suits, against the skin
def liner_mask(body, d):
    return erode(body_mask(body, d), 4)

def heated(body, d):
    c = Canvas(liner_mask(body, d), (226, 226, 226))
    if d != 'east': c.cut_legs(0.8, 0.06)
    c.noise(4, 14)
    coil = (84, 84, 88)
    u0, u1 = (0.24, 0.76) if d != 'east' else (0.4, 0.86)
    for k in range(7):                                                     # the heating coil, back and forth across the chest
        v = 0.13 + k * 0.05
        line(c, [(u0, v), (u1, v)], coil, 4)
        x, y = c.P(u1 if k % 2 == 0 else u0, v + 0.025); r = 0.025 * c.H
        c.d.arc([x - r, y - r, x + r, y + r], -90 if k % 2 == 0 else 90, 90 if k % 2 == 0 else 270, fill=coil, width=4)
    for k in range(7):
        v = 0.13 + k * 0.05
        line(c, [(u0 + 0.02, v - 0.008), (u1 - 0.02, v - 0.008)], (250, 250, 250), 1)
    for u in (0.27, 0.73):                                                 # and down each leg
        line(c, [(u + (0.04 if k % 2 else -0.04), 0.62 + k * 0.045) for k in range(9)], coil, 2)
    c.d.rectangle(c.R(-0.1, 0.0, 1.1, 0.05), fill=(196, 196, 196))
    if d == 'south':
        c.d.rectangle(c.R(0.42, 0.42, 0.58, 0.52), fill=(60, 60, 64), outline=(30, 30, 34), width=2)   # its battery, as on the icon
        c.d.rectangle(c.R(0.47, 0.39, 0.53, 0.42), fill=(60, 60, 64))
        disc(c, 0.5, 0.47, 0.02, (250, 210, 120))
    elif d == 'east':
        c.d.rectangle(c.R(0.78, 0.42, 0.98, 0.52), fill=(60, 60, 64), outline=(30, 30, 34), width=2)
    c.finish(OUT + 'PitLinerHeated_%s_%s.png' % (body, d), 2)

def cooled(body, d):
    c = Canvas(liner_mask(body, d), (230, 230, 230))
    if d != 'east': c.cut_legs(0.8, 0.06)
    c.noise(4, 15)
    for k in range(-1, 13):                                                # the cooling tubes, top to toe
        u = k * 0.085
        line(c, [(u, 0.06), (u, 1.05)], (160, 160, 164), 2)
        line(c, [(u + 0.012, 0.06), (u + 0.012, 1.05)], (250, 250, 250), 1)
    c.d.rectangle(c.R(-0.1, 0.0, 1.1, 0.06), fill=(150, 150, 154))         # a hooded collar, as on the icon
    for k in range(5):
        line(c, [(0.3 + k * 0.1, 0.0), (0.3 + k * 0.1, 0.06)], (110, 110, 114), 2)
    if d == 'south':
        c.d.rounded_rectangle(c.R(0.4, 0.3, 0.6, 0.4), radius=4, fill=(120, 120, 124), outline=(40, 40, 44), width=2)   # its little pump
        disc(c, 0.5, 0.35, 0.025, (200, 230, 250))
    c.finish(OUT + 'PitLinerCooled_%s_%s.png' % (body, d), 2)


# ---- the helmets (Overhead: one picture a facing, the same for every head)
HX, HY, HR = 128, 116, 64           # the dome: over the whole head, a little larger than it

def dome_shade(im, cx, cy, r, base, hi, lo):
    # a sphere lit from the upper left: per pixel, between hi and lo
    a = np.array(im).astype(np.float32)
    ys, xs = np.mgrid[0:N, 0:N]
    d = np.sqrt((xs - cx) ** 2 + (ys - cy) ** 2)
    inside = d <= r
    lx, ly = cx - r * 0.35, cy - r * 0.4
    t = np.clip(np.sqrt((xs - lx) ** 2 + (ys - ly) ** 2) / (r * 1.5), 0, 1)
    col = np.array(hi, np.float32)[None, None, :] * (1 - t[:, :, None]) + np.array(lo, np.float32)[None, None, :] * t[:, :, None]
    a[inside, :3] = col[inside]
    a[inside, 3] = 255
    return Image.fromarray(a.astype(np.uint8))

def helmet_base(metal_hi, metal_lo, flange):
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the collar flange it seals to, under the dome
    d.rounded_rectangle([HX - 70, HY + 46, HX + 70, HY + 76], radius=12, fill=flange + (255,), outline=tuple(OUTLINE.astype(int)) + (255,), width=4)
    im = dome_shade(im, HX, HY, HR, None, metal_hi, metal_lo)
    d = ImageDraw.Draw(im)
    d.ellipse([HX - HR, HY - HR, HX + HR, HY + HR], outline=tuple(OUTLINE.astype(int)) + (255,), width=4)
    return im, d

def rivets(d, cx, cy, r, n, col, rr=4, ry=None, start=0.0):
    ry = r if ry is None else ry
    for k in range(n):
        a = start + 2 * math.pi * k / n
        x, y = cx + r * math.cos(a), cy + ry * math.sin(a)
        d.ellipse([x - rr, y - rr, x + rr, y + rr], fill=col + (255,), outline=(40, 40, 44, 255), width=1)

def port(d, cx, cy, rx, ry, rim, glass, glint, bolt):
    O = tuple(OUTLINE.astype(int)) + (255,)
    d.ellipse([cx - rx - 9, cy - ry - 9, cx + rx + 9, cy + ry + 9], fill=rim + (255,), outline=O, width=3)
    d.ellipse([cx - rx, cy - ry, cx + rx, cy + ry], fill=glass + (255,), outline=O, width=3)
    d.arc([cx - rx + 6, cy - ry + 6, cx + rx - 6, cy + ry - 6], 200, 260, fill=glint + (255,), width=4)
    d.ellipse([cx - rx * 0.5 - 4, cy - ry * 0.5 - 4, cx - rx * 0.5 + 4, cy - ry * 0.5 + 4], fill=glint + (255,))
    rivets(d, cx, cy, rx + 4.5, 8, bolt, 3, ry + 4.5, math.pi / 8)

def pit_helmet(facing):
    # greys, tinted brass by the def: a round dome, a bolted porthole in front, small side ports, a hose union at the back
    im, d = helmet_base((250, 250, 250), (150, 150, 152), (176, 176, 178))
    rivets(d, HX, HY + 61, 60, 10, (230, 230, 230), 3, 6)       # bolts round the flange
    if facing == 'south':
        port(d, HX, HY + 6, 33, 33, (236, 236, 236), (52, 54, 58), (200, 200, 204), (120, 120, 124))
        for sx in (-1, 1):                                       # the side ports, edge on
            d.ellipse([HX + sx * 52 - 7, HY - 4, HX + sx * 52 + 7, HY + 22], fill=(60, 62, 66, 255), outline=(30, 30, 34, 255), width=2)
    elif facing == 'east':
        port(d, HX + 40, HY + 6, 17, 32, (236, 236, 236), (52, 54, 58), (200, 200, 204), (120, 120, 124))   # the front port, turned away
        port(d, HX - 6, HY + 2, 18, 18, (236, 236, 236), (52, 54, 58), (200, 200, 204), (120, 120, 124))    # the side port, full on
        d.rounded_rectangle([HX - HR - 8, HY + 8, HX - HR + 14, HY + 30], radius=4, fill=(200, 200, 202, 255), outline=(30, 30, 34, 255), width=3)   # the hose union
    else:
        d.rounded_rectangle([HX - 16, HY + 2, HX + 16, HY + 30], radius=5, fill=(206, 206, 208, 255), outline=(30, 30, 34, 255), width=3)    # the hose union
        d.ellipse([HX - 8, HY + 8, HX + 8, HY + 24], fill=(70, 70, 74, 255))
        d.line([HX, HY - HR + 4, HX, HY - 2], fill=(150, 150, 152, 255), width=3)                                                           # the dome's seam
        rivets(d, HX, HY - 30, 0, 1, (230, 230, 230), 4)
    im.save(OUT + 'PitHelmet_%s.png' % facing)

def glass_helmet(facing):
    # in colour: a brass dome with one great glass face, riveted, on a dark leather collar
    im, d = helmet_base((236, 196, 112), (150, 104, 40), (96, 66, 38))
    rivets(d, HX, HY + 61, 60, 10, (226, 186, 96), 3, 6)
    if facing == 'south':
        port(d, HX, HY + 2, 46, 46, (214, 170, 80), (150, 205, 222), (240, 252, 255), (250, 220, 140))
        d.arc([HX - 40, HY - 40, HX + 40, HY + 44], 20, 160, fill=(110, 165, 185, 255), width=6)     # the glass's depth, darker below
    elif facing == 'east':
        port(d, HX + 34, HY + 2, 24, 46, (214, 170, 80), (150, 205, 222), (240, 252, 255), (250, 220, 140))
        d.rounded_rectangle([HX - HR - 8, HY + 8, HX - HR + 14, HY + 30], radius=4, fill=(206, 166, 82, 255), outline=(30, 30, 34, 255), width=3)
    else:
        d.rounded_rectangle([HX - 16, HY + 2, HX + 16, HY + 30], radius=5, fill=(214, 170, 80, 255), outline=(30, 30, 34, 255), width=3)
        d.ellipse([HX - 8, HY + 8, HX + 8, HY + 24], fill=(70, 50, 24, 255))
        d.line([HX, HY - HR + 4, HX, HY - 2], fill=(160, 116, 50, 255), width=3)
    im.save(OUT + 'PitGlassHelmet_%s.png' % facing)

def umbrella_hat(facing):
    # round 1326: an old black umbrella from the lost property office, its handle cut short and strapped on, worn as a
    # hat: a wide scalloped canopy above the head, ribs and a ferrule on top, a brown strap round the brow, and the
    # brown paper tag still tied to one rib. Full colour, no tint.
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    O = tuple(OUTLINE.astype(int)) + (255,)
    cx = HX - 6 if facing == 'east' else HX
    top, rim, half = 18, 64, 104
    # the strap round the head (drawn first, the canopy hangs over its top)
    if facing == 'east':
        d.line([(HX - 44, HY - 16), (HX + 48, HY - 2)], fill=(92, 60, 34, 255), width=9)
        d.line([(HX - 44, HY - 16), (HX + 48, HY - 2)], fill=(132, 92, 54, 255), width=4)
        d.rounded_rectangle([HX - 52, HY - 24, HX - 34, HY - 6], radius=3, fill=(200, 170, 80, 255), outline=O, width=2)   # the buckle
    else:
        d.line([(HX - 60, HY - 22), (HX + 60, HY - 22)], fill=(92, 60, 34, 255), width=10)
        d.line([(HX - 60, HY - 24), (HX + 60, HY - 24)], fill=(132, 92, 54, 255), width=4)
        if facing == 'north': d.rounded_rectangle([HX - 9, HY - 31, HX + 9, HY - 13], radius=3, fill=(200, 170, 80, 255), outline=O, width=2)
    d.line([(cx, rim - 4), (cx, HY - 30)], fill=(60, 44, 30, 255), width=7)                          # the cut-down handle
    # the canopy: a low dome with a scalloped hem
    pts = []
    for k in range(0, 41):
        t = k / 40.0
        x = cx - half + 2 * half * t
        y = rim - (rim - top) * math.sin(math.pi * t) ** 0.6
        pts.append((x, y))
    hem = []
    n = 8
    for k in range(n, 0, -1):
        x0 = cx - half + 2 * half * k / n; x1 = cx - half + 2 * half * (k - 1) / n
        for j in range(1, 7):
            u = j / 6.0
            hem.append((x0 + (x1 - x0) * u, rim + 9 * math.sin(math.pi * u)))
    d.polygon(pts + hem, fill=(44, 46, 56, 255))
    # light from the upper left: the left panels lighter
    for k in range(n):
        x0 = cx - half + 2 * half * k / n; x1 = cx - half + 2 * half * (k + 1) / n
        shade = int(30 * (1 - k / float(n - 1)))
        panel = [(x0, rim), (x1, rim), (cx + (x1 - cx) * 0.08, top + 4), (cx + (x0 - cx) * 0.08, top + 4)]
        d.polygon(panel, fill=(44 + shade, 46 + shade, 58 + shade, 255))
    d.polygon(pts + hem, outline=O)
    d.line(pts, fill=O, width=4)
    for k in range(1, n):                                                                              # the ribs
        x = cx - half + 2 * half * k / n
        d.line([(cx, top + 2), (x, rim + 4)], fill=(22, 24, 30, 255), width=2)
    for k in range(n + 1):                                                                             # rib tips
        x = cx - half + 2 * half * k / n
        d.ellipse([x - 3, rim + 1, x + 3, rim + 7], fill=(190, 190, 196, 255), outline=O, width=1)
    d.line([(cx - half * 0.55, rim - 20), (cx - half * 0.2, top + 8)], fill=(110, 112, 128, 255), width=3)   # shine
    d.line([(cx, top + 2), (cx, top - 12)], fill=(190, 190, 196, 255), width=5)                       # the ferrule
    d.line([(cx, top + 2), (cx, top - 12)], fill=O, width=1)
    # the brown paper tag, on a string from a rib tip
    tx = cx + half * (0.75 if facing != 'north' else -0.75)
    d.line([(tx, rim + 6), (tx + 4, rim + 26)], fill=(200, 190, 170, 255), width=2)
    d.polygon([(tx - 6, rim + 26), (tx + 14, rim + 24), (tx + 16, rim + 50), (tx - 4, rim + 52)], fill=(196, 160, 106, 255), outline=O)
    d.ellipse([tx + 1, rim + 28, tx + 7, rim + 34], fill=(120, 96, 60, 255))
    im.save(OUT + 'PitUmbrellaHat_%s.png' % facing)

HELMETS = {'helmet': pit_helmet, 'glasshelmet': glass_helmet, 'umbrellahat': umbrella_hat}
SUITS = {'garden': garden, 'deep': deep, 'abyss': abyss, 'heated': heated, 'cooled': cooled}

def sheet(names, path):
    sh = Image.new('RGBA', (N * 5, N * 3 * len(names)), (60, 90, 100, 255))
    for n, name in enumerate(names):
        tag = {'garden': 'PitSuitGarden', 'deep': 'PitSuitDeep', 'abyss': 'PitSuitAbyss', 'heated': 'PitLinerHeated', 'cooled': 'PitLinerCooled'}[name]
        for i, b in enumerate(BODIES):
            for j, d in enumerate(DIRS):
                sh.alpha_composite(Image.open(OUT + '%s_%s_%s.png' % (tag, b, d)), (i * N, (n * 3 + j) * N))
    sh.save(path)

if __name__ == '__main__' and len(sys.argv) > 1 and sys.argv[1] == 'masks':
    sheet = Image.new('RGBA', (N * 5, N * 3), (70, 90, 80, 255))
    for i, b in enumerate(BODIES):
        for j, d in enumerate(DIRS):
            m = body_mask(b, d)
            im = Image.fromarray((m * 255).astype(np.uint8))
            sheet.paste((230, 230, 230, 255), (i * N, j * N), im)
    sheet.save(sys.argv[2])

if __name__ == '__main__' and (len(sys.argv) == 1 or sys.argv[1] not in ('masks', 'sheet')):
    names = sys.argv[1:] or list(SUITS.keys()) + ['helmet', 'glasshelmet']
    for name in names:
        if name in SUITS:
            for b in BODIES:
                for d in DIRS: SUITS[name](b, d)
        elif name in HELMETS:
            for d in DIRS: HELMETS[name](d)

if __name__ == '__main__' and len(sys.argv) > 1 and sys.argv[1] == 'sheet':
    sheet(sys.argv[3:], sys.argv[2])
