#!/usr/bin/env python3
# MARINIFY: give the cesspit's land-animal designs the fish parts they never had (the user, 14 Dec: "they're literal
# land animals without anything that makes them appear as aquatic despite being underwater ... Hybridize them with
# fish features visually / that goes for the entire roster").
#
# For each creature named, this takes its east and north pictures AS THEY WERE AT BASE (so a rerun starts over rather
# than piling fins on fins), finds the body (the picture opened by a few pixels, which drops legs, tails, whiskers and
# feelers) and draws onto it:
#   east  - a caudal fin at the tail tip, a dorsal fin along the back, an anal fin under the rump (all behind), and on
#           top a pectoral fin at the shoulder, gill slits behind the head, a lateral line and scales over the rear
#   north - the caudal fin spread at the tail tip, pectoral and pelvic fins out at the sides (behind), a dorsal ridge
#           down the spine, gill slits at the neck and scales over the rear (on top)
# then refits the picture to its canvas if the fins ran off it, writes east, north, south (north flipped) and the
# 128 icon, and rewrites the creature's row in FishFillData.cs.
#
#   python3 marinify.py [--dry OUTDIR] NAME...      (NAME without the Fish_ prefix is fine: Pit_Sexton)
#
# Per-creature settings are in CFG below; anything not given takes the defaults in DEF.
import os, sys, re, math, subprocess, io
from collections import deque
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, '..', '..', '..', '..'))
T = os.path.join(REPO, 'OpenSeas', 'Textures', 'OpenSeas')
FILL = os.path.join(REPO, 'OpenSeas', 'Source', 'FishFillData.cs')
BASE = '3a5e3f8e'          # the commit whose pictures are the land animals before any fins
W = 224            # the pictures' size
CW = 420           # the canvas the fins are drawn on, so they never run off it
SS = 4
OL = (12, 12, 16)

DEF = dict(
    fin=None,          # fin colour; None: the body's own colour, a little lighter
    rim=None,          # colour of the fins' outer edge; None: fin colour lightened
    caudal='fork',     # fork, lunate, round, fan, none
    csize=1.0,         # caudal fin size, times the body height
    dorsal=1.0,        # dorsal fin height, 0 for none
    dspan=(0.30, 0.70),# where along the body (tail end 0, head end 1) the dorsal fin runs
    pect=1.0,          # pectoral fin size, 0 for none
    anal=1.0,          # anal / pelvic fin size, 0 for none
    gills=3,           # gill slits
    gillx=0.80,        # where the gills sit along the body
    scales=1.0,        # strength of the scales, 0 for none
    sreach=0.62,       # how far forward the scales reach along the body
    lateral=True,      # a lateral line
    open=None,         # opening radius for finding the body (pixels); None: from the picture
    tail=None,         # (x, y) of the tail tip in the east picture, if the finder gets it wrong
    ntail=None,        # the same for the north picture
    thin=0,            # cut threads this thin off the animal before looking for its tail
    east=True,         # False: leave the east picture as it is (a pose the fins cannot go on)
    box=None,          # (x0, y0, x1, y1) in the east picture: look for the body only in there (wings raised over it)
    rot=0,             # turn the east picture this many degrees first (-90: an upright animal laid belly-down, swimming)
    north=True,        # the same for the north picture
)

# Settings per creature. The fin colours keep each animal's own palette.
CFG = {
    'Fish_Pit_PressSquid': dict(rot=-90),          # the gibbon hangs by its arms: laid down swimming
    'Fish_Pit_ThermometerSnail': dict(rot=-90),    # the tarsier clings upright: laid down swimming
    'Fish_Pit_SnowballSunfish': dict(fin=(196, 214, 226), caudal='round', csize=0.9, dorsal=0.8),
    'Fish_Pit_WishingStar':     dict(fin=(214, 170, 96), rim=(255, 236, 160), caudal='lunate', thin=2),
    'Fish_Pit_Tuskwhale':       dict(fin=(128, 92, 64), caudal='fork', csize=0.8),
    'Fish_Pit_MoonSpider':      dict(fin=(170, 172, 186), caudal='fork', csize=1.1),
    'Fish_Pit_GhostLightJelly': dict(fin=(236, 214, 170), rim=(255, 248, 220), caudal='lunate'),
    'Fish_Pit_Sexton':          dict(fin=(226, 168, 160), caudal='round', dorsal=0.7),
    'Fish_Pit_Diva':            dict(rot=-90),           # clings upright in its side view
    'Fish_Pit_HopperCuttle':    dict(rot=90),               # hangs upside down: laid head-first
    'Fish_Pit_CloakSquid':      dict(csize=0.55, pect=0, dorsal=0.5, anal=0.6),   # bats: the wings are their fins
    'Fish_Pit_HawkmothSquid':   dict(csize=0.55, pect=0, dorsal=0.5, anal=0.6),
    'Fish_Pit_HorseshoeSnail':  dict(csize=0.6, pect=0.6, dorsal=0.6),            # curled up
    'Fish_Pit_EffigyWhale':     dict(rot=-90),           # upright birds, laid belly-down, swimming
    'Fish_Pit_PickledPlesiosaur': dict(rot=-90),
    'Fish_Pit_ShutterShark':    dict(rot=-90),
    'Fish_Pit_BallSnail':       dict(box=(105, 70, 215, 135), north=False),   # its ball is bigger than it is
    'Fish_Pit_BrimstoneShrimp': dict(box=(75, 98, 140, 118)),                 # in its bubble
    'Fish_Pit_SheetMusicJelly': dict(box=(40, 100, 150, 124)),                # raised wings: the body is under them
    'Fish_Pit_SteamJelly':      dict(box=(80, 104, 128, 124)),
    'Fish_Pit_TillerCuttle':    dict(east=False),           # stands upright; laid down, its limbs go everywhere
    'Fish_Pit_BroadsheetWhale': dict(box=(80, 100, 140, 140)),                # its wing is bigger than its body
    'Fish_Pit_DiscoBallJelly':  dict(east=False),           # its body is a string of separate beads
    'Fish_Pit_JackCrab':        dict(rot=-90),
    'Fish_Pit_JackInTheBoxSquid': dict(rot=-90),
    'Fish_Pit_PulseCrab':       dict(thin=4),               # its legs reach further back than its tail
    'Fish_Pit_Turnkey':         dict(dorsal=0),             # its own sail is its dorsal fin
    'Fish_Pit_InnerTubeJelly':  dict(csize=0.75, pect=0.7),
    'Fish_Pit_ChainOfOfficeWhale': dict(pect=0.75),
}


def cfg_of(name):
    c = dict(DEF)
    c.update(CFG.get(name, {}))
    return c


# ---------------------------------------------------------------- reading

def from_base(path):
    rel = os.path.relpath(path, REPO)
    try:
        data = subprocess.check_output(['git', '-C', REPO, 'show', BASE + ':' + rel], stderr=subprocess.DEVNULL)
    except subprocess.CalledProcessError:
        return Image.open(path).convert('RGBA')
    return Image.open(io.BytesIO(data)).convert('RGBA')


# ---------------------------------------------------------------- masks

def shift(m, dy, dx):
    out = np.zeros_like(m)
    h, w = m.shape
    ys, yd = (slice(0, h - dy), slice(dy, h)) if dy >= 0 else (slice(-dy, h), slice(0, h + dy))
    xs, xd = (slice(0, w - dx), slice(dx, w)) if dx >= 0 else (slice(-dx, w), slice(0, w + dx))
    out[yd, xd] = m[ys, xs]
    return out


def erode(m, r):
    for _ in range(r):
        m = m & shift(m, 1, 0) & shift(m, -1, 0) & shift(m, 0, 1) & shift(m, 0, -1)
    return m


def dilate(m, r):
    for _ in range(r):
        m = m | shift(m, 1, 0) | shift(m, -1, 0) | shift(m, 0, 1) | shift(m, 0, -1)
    return m


def largest(m):
    h, w = m.shape
    seen = np.zeros_like(m)
    best, bestn = None, 0
    ys, xs = np.nonzero(m)
    for y0, x0 in zip(ys, xs):
        if seen[y0, x0]:
            continue
        comp = []
        q = deque([(y0, x0)])
        seen[y0, x0] = True
        while q:
            y, x = q.popleft()
            comp.append((y, x))
            for yy, xx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                if 0 <= yy < h and 0 <= xx < w and m[yy, xx] and not seen[yy, xx]:
                    seen[yy, xx] = True
                    q.append((yy, xx))
        if len(comp) > bestn:
            best, bestn = comp, len(comp)
    out = np.zeros_like(m)
    if best:
        a = np.array(best)
        out[a[:, 0], a[:, 1]] = True
    return out


def main_of(arr, c):
    # the animal itself: solid pixels only (glows and halos are see-through), its biggest piece, with threads thinner
    # than c['thin'] pixels (a constellation's lines, a lure's string) cut away
    m = arr[:, :, 3] > 150
    if c['thin']:
        m = dilate(largest(erode(m, c['thin'])), c['thin']) & m
    return largest(m)


def body_of(m, r=None, axis=0):
    # axis 0: measure thickness down columns (east view); 1: across rows (north view)
    if r is None:
        cnt = m.sum(axis)
        cnt = cnt[cnt > 0]
        typ = np.percentile(cnt, 75) if len(cnt) else 10
        r = int(min(9, max(2, round(0.22 * typ))))
    b = largest(erode(m, r))
    if b.sum() < 20:
        return largest(m)
    return dilate(b, r) & m


# ---------------------------------------------------------------- colour

def lerp(a, b, t):
    return tuple(int(round(a[k] + (b[k] - a[k]) * t)) for k in range(3))


def body_colour(arr, m):
    px = arr[m & (arr[:, :, 3] > 200)][:, :3].astype(float)
    if len(px) == 0:
        return (150, 150, 150)
    lum = px @ np.array([0.3, 0.59, 0.11])
    keep = px[(lum > 55) & (lum < 245)]
    if len(keep) < 10:
        keep = px
    return tuple(int(v) for v in np.median(keep, axis=0))


# ---------------------------------------------------------------- curves

def bez(p0, p1, p2, p3, n=16):
    out = []
    for i in range(n + 1):
        t = i / n
        u = 1 - t
        out.append((u * u * u * p0[0] + 3 * u * u * t * p1[0] + 3 * u * t * t * p2[0] + t * t * t * p3[0],
                    u * u * u * p0[1] + 3 * u * u * t * p1[1] + 3 * u * t * t * p2[1] + t * t * t * p3[1]))
    return out


def resample(pts, n):
    # n+1 points spaced evenly along a polyline
    d = [0.0]
    for i in range(1, len(pts)):
        d.append(d[-1] + math.hypot(pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1]))
    L = d[-1] or 1.0
    out, j = [], 0
    for i in range(n + 1):
        s = L * i / n
        while j < len(d) - 2 and d[j + 1] < s:
            j += 1
        seg = (d[j + 1] - d[j]) or 1.0
        t = (s - d[j]) / seg
        out.append((pts[j][0] + (pts[j + 1][0] - pts[j][0]) * t, pts[j][1] + (pts[j + 1][1] - pts[j][1]) * t))
    return out


def S(pts):
    return [(x * SS, y * SS) for x, y in pts]


# ---------------------------------------------------------------- a fin

def fin(layer, base, edge, col, rim, rays=None):
    # base and edge both run the same way round; the membrane is the polygon between them, its outer part in the rim
    # colour, with rays from base to edge
    d = ImageDraw.Draw(layer)
    n = 24
    B = resample(base, n)
    E = resample(edge, n)
    d.polygon(S(B + E[::-1]), fill=rim + (255,))
    inner = [lerp_pt(E[i], B[i], 0.2) for i in range(n + 1)]
    d.polygon(S(B + inner[::-1]), fill=col + (255,))
    rc = lerp(col, OL, 0.5)
    k = rays or max(4, int(math.hypot(E[0][0] - E[-1][0], E[0][1] - E[-1][1]) / 3.2))
    for i in range(1, k):
        t = i / k
        j = t * n
        a = int(j)
        f = j - a
        b2 = min(a + 1, n)
        bp = lerp_pt(B[a], B[b2], f)
        ep = lerp_pt(E[a], E[b2], f)
        ep = lerp_pt(ep, bp, 0.06)
        d.line(S([bp, ep]), fill=rc + (190,), width=max(1, int(0.55 * SS)))


def lerp_pt(a, b, t):
    return (a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t)


def fan(layer, o, th, length, spread, col, rim, w0=None, shape=1.0):
    # a fan fin rooted at o, pointing at angle th (degrees, screen coordinates), spread degrees either side
    w0 = w0 if w0 is not None else length * 0.16
    nx, ny = -math.sin(math.radians(th)), math.cos(math.radians(th))
    base = [(o[0] - nx * w0, o[1] - ny * w0), (o[0] + nx * w0, o[1] + ny * w0)]
    edge = []
    for i in range(17):
        t = i / 16
        a = math.radians(th - spread + 2 * spread * t)
        # the leading rays a little longer, the edge rounded
        L = length * (0.78 + 0.22 * max(0.0, math.sin(math.pi * t)) ** 0.6) * (1.0 + 0.12 * shape * (1 - t))
        edge.append((o[0] + math.cos(a) * L, o[1] + math.sin(a) * L))
    fin(layer, base, edge, col, rim)


def outline(layer, w=1.3):
    a = layer.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * SS) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k))
    out = Image.new('RGBA', layer.size, OL + (255,))
    out.putalpha(grown)
    out.alpha_composite(layer)
    return out


def down(layer):
    return layer.resize((CW, CW), Image.LANCZOS)


def clip(layer, m):
    a = np.array(layer)
    a[:, :, 3] = (a[:, :, 3].astype(int) * m).astype(np.uint8)
    return Image.fromarray(a)


# ---------------------------------------------------------------- views

def caudal_edge(tx, ty, H, L, kind, dirx=-1, vertical=True):
    # the caudal fin's outer edge, from its upper root round to its lower; for the north view the same shape turned
    # to point down
    def P(u, v):
        # u along the fin (away from the body), v across it
        return (tx + dirx * u, ty + v) if vertical else (tx + v, ty + u)
    h = H / 2
    if kind == 'fork':
        e = bez(P(0, -h * 0.25), P(L * 0.45, -h * 0.55), P(L * 0.8, -h * 0.85), P(L, -h))
        e += bez(P(L, -h), P(L * 0.8, -h * 0.5), P(L * 0.55, -h * 0.15), P(L * 0.55, 0))[1:]
        e += bez(P(L * 0.55, 0), P(L * 0.55, h * 0.15), P(L * 0.8, h * 0.5), P(L, h))[1:]
        e += bez(P(L, h), P(L * 0.8, h * 0.85), P(L * 0.45, h * 0.55), P(0, h * 0.25))[1:]
    elif kind == 'lunate':
        e = bez(P(0, -h * 0.2), P(L * 0.4, -h * 0.4), P(L * 0.75, -h * 0.8), P(L * 1.05, -h * 1.05))
        e += bez(P(L * 1.05, -h * 1.05), P(L * 0.7, -h * 0.4), P(L * 0.7, h * 0.4), P(L * 1.05, h * 1.05))[1:]
        e += bez(P(L * 1.05, h * 1.05), P(L * 0.75, h * 0.8), P(L * 0.4, h * 0.4), P(0, h * 0.2))[1:]
    elif kind == 'fan':
        e = bez(P(0, -h * 0.3), P(L * 0.3, -h * 0.7), P(L * 0.8, -h * 1.0), P(L, -h * 0.75))
        e += bez(P(L, -h * 0.75), P(L * 1.08, -h * 0.25), P(L * 1.08, h * 0.25), P(L, h * 0.75))[1:]
        e += bez(P(L, h * 0.75), P(L * 0.8, h * 1.0), P(L * 0.3, h * 0.7), P(0, h * 0.3))[1:]
    else:  # round
        e = bez(P(0, -h * 0.3), P(L * 0.25, -h * 0.75), P(L * 0.75, -h * 0.85), P(L, -h * 0.35))
        e += bez(P(L, -h * 0.35), P(L * 1.12, -h * 0.1), P(L * 1.12, h * 0.1), P(L, h * 0.35))[1:]
        e += bez(P(L, h * 0.35), P(L * 0.75, h * 0.85), P(L * 0.25, h * 0.75), P(0, h * 0.3))[1:]
    base = [P(-1.5, -h * 0.25 if kind != 'round' else -h * 0.3), P(-1.5, h * 0.25 if kind != 'round' else h * 0.3)]
    return base, e


def scales_layer(m, region, size, convex, fade):
    # a light-and-dark scale pattern inside m over region; convex: 'left' (east) or 'down' (north)
    lay = Image.new('L', (CW * SS, CW * SS), 0)
    hi = Image.new('L', (CW * SS, CW * SS), 0)
    d = ImageDraw.Draw(lay)
    dh = ImageDraw.Draw(hi)
    ys, xs = np.nonzero(region)
    if len(ys) == 0:
        return None, None
    s = size
    row = 0
    y = ys.min() - s
    while y < ys.max() + s:
        off = (s * 0.5) if row % 2 else 0
        x = xs.min() - s + off
        while x < xs.max() + s:
            r = s * 0.62
            if convex == 'left':
                box = [(x - r) * SS, (y - r) * SS, (x + r) * SS, (y + r) * SS]
                d.arc(box, 100, 260, fill=255, width=max(1, int(0.5 * SS)))
                box2 = [(x - r + 0.7) * SS, (y - r) * SS, (x + r + 0.7) * SS, (y + r) * SS]
                dh.arc(box2, 110, 250, fill=255, width=max(1, int(0.4 * SS)))
            else:
                box = [(x - r) * SS, (y - r) * SS, (x + r) * SS, (y + r) * SS]
                d.arc(box, 10, 170, fill=255, width=max(1, int(0.5 * SS)))
                box2 = [(x - r) * SS, (y - r - 0.7) * SS, (x + r) * SS, (y + r - 0.7) * SS]
                dh.arc(box2, 20, 160, fill=255, width=max(1, int(0.4 * SS)))
            x += s
        y += s * 0.62
        row += 1
    a = np.array(lay.resize((CW, CW), Image.LANCZOS)).astype(float) / 255
    b = np.array(hi.resize((CW, CW), Image.LANCZOS)).astype(float) / 255
    return a * region * fade, b * region * fade


def apply_scales(arr, dark, light, k):
    rgb = arr[:, :, :3].astype(float)
    rgb = rgb * (1 - 0.38 * k * dark[:, :, None])
    rgb = rgb + (255 - rgb) * (0.16 * k * light[:, :, None])
    arr[:, :, :3] = np.clip(rgb, 0, 255).astype(np.uint8)


def east_view(im, c):
    arr = np.array(im)
    main = main_of(arr, c)
    if c['box']:
        x0, y0, x1, y1 = c['box']
        inbox = np.zeros_like(main)
        inbox[int(y0):int(y1) + 1, int(x0):int(x1) + 1] = True
        main = largest(main & inbox)
    body = body_of(main, c['open'], 0)
    ys, xs = np.nonzero(body)
    bx0, bx1, by0, by1 = xs.min(), xs.max(), ys.min(), ys.max()
    span = bx1 - bx0
    bh = by1 - by0
    top = np.full(CW, -1)
    bot = np.full(CW, -1)
    for x in range(bx0, bx1 + 1):
        col = np.nonzero(body[:, x])[0]
        if len(col):
            top[x], bot[x] = col.min(), col.max()
    for x in range(bx0, bx1 + 1):   # fill gaps
        if top[x] < 0:
            top[x], bot[x] = top[x - 1], bot[x - 1]
    cy = (top + bot) / 2.0
    bc = body_colour(arr, body)
    fc = tuple(c['fin']) if c['fin'] else lerp(bc, (255, 255, 255), 0.12)
    rc = tuple(c['rim']) if c['rim'] else lerp(fc, (255, 255, 255), 0.35)
    rc_d = lerp(fc, OL, 0.25)

    def X(t):
        return int(round(bx0 + span * t))

    back = Image.new('RGBA', (CW * SS, CW * SS), (0, 0, 0, 0))
    front = Image.new('RGBA', (CW * SS, CW * SS), (0, 0, 0, 0))

    # tail tip: the leftmost point of the whole animal if a tail sticks out past the body, else the body's end
    if c['tail']:
        tx, ty = c['tail']
    else:
        mys, mxs = np.nonzero(main)
        xm = mxs.min()
        if xm < bx0 - 3:
            sel = mxs <= xm + 2
            tx, ty = xm + 1, float(np.mean(mys[sel]))
        else:
            tx, ty = bx0 + 2, cy[bx0 + 2]
    # caudal
    if c['caudal'] != 'none':
        H = min(bh, span * 0.55) * 0.92 * c['csize']
        L = H * (0.62 if c['caudal'] in ('fork', 'lunate') else 0.55)
        b, e = caudal_edge(tx, ty, H, L, c['caudal'])
        fin(back, b, e, fc, rc)
    # dorsal
    if c['dorsal'] > 0:
        a, bb = X(c['dspan'][0]), X(c['dspan'][1])
        w = bb - a
        dep = max(1.5, bh * 0.14)
        ymin = top[a:bb + 1].min()
        Hd = bh * 0.36 * c['dorsal']
        base = [(x, top[x] + dep) for x in range(a, bb + 1, max(1, w // 12))] + [(bb, top[bb] + dep)]
        pk = (a + w * 0.28, ymin - Hd)
        edge = bez((a, top[a] + dep), (a + w * 0.06, top[a] - Hd * 0.45), (a + w * 0.12, ymin - Hd), pk, 10)
        edge += bez(pk, (a + w * 0.48, ymin - Hd * 0.98), (bb - w * 0.18, top[bb] - Hd * 0.4), (bb, top[bb] + dep), 14)[1:]
        fin(back, base, edge, fc, rc)
    # anal fin under the rump
    if c['anal'] > 0:
        x = X(0.16)
        La = bh * 0.42 * c['anal']
        fan(back, (x + La * 0.25, bot[x] - bh * 0.08), 150, La, 22, fc, rc)
    back = outline(back)
    # pectoral fin at the shoulder
    if c['pect'] > 0:
        x = X(0.66)
        Lp = min(bh, span * 0.55) * 0.46 * c['pect']
        fan(front, (x, cy[x] + bh * 0.18), 158, Lp, 24, fc, rc)
        front = outline(front, 1.0)
    backd = down(back)
    frontd = down(front)

    # marks on the body itself: scales, lateral line, gills
    inner = erode(body, 2)
    if c['scales'] > 0:
        xsr = np.arange(CW)[None, :].repeat(CW, 0)
        reach = bx0 + span * c['sreach']
        fade = np.clip((reach - xsr) / (span * 0.22), 0, 1)
        region = inner & (xsr < reach)
        dk, lt = scales_layer(inner, region, max(3.2, bh * 0.15), 'left', fade)
        if dk is not None:
            apply_scales(arr, dk, lt, c['scales'])
    marks = Image.new('RGBA', (CW * SS, CW * SS), (0, 0, 0, 0))
    d = ImageDraw.Draw(marks)
    if c['lateral']:
        pts = [(x, cy[x] - bh * 0.06) for x in range(bx0 + 2, X(c['gillx']) - 2, 2)]
        for i in range(0, len(pts) - 1, 2):
            d.line(S([pts[i], pts[i + 1]]), fill=lerp(bc, (255, 255, 255), 0.55) + (150,), width=max(1, int(0.6 * SS)))
    gx = X(c['gillx'])
    for i in range(c['gills']):
        x = gx - i * max(2.2, bh * 0.09)
        h = (bot[int(x)] - top[int(x)]) * 0.36
        y = cy[int(x)]
        r = h * 1.1
        box = [(x - r * 0.35) * SS, (y - r) * SS, (x + r * 1.65) * SS, (y + r) * SS]
        d.arc(box, 152, 208, fill=OL + (215,), width=max(1, int(0.75 * SS)))
        box = [(x - r * 0.35 + 0.9) * SS, (y - r) * SS, (x + r * 1.65 + 0.9) * SS, (y + r) * SS]
        d.arc(box, 155, 205, fill=lerp(bc, (255, 255, 255), 0.4) + (110,), width=max(1, int(0.45 * SS)))
    marksd = clip(down(marks), inner)

    out = Image.new('RGBA', (CW, CW), (0, 0, 0, 0))
    out.alpha_composite(backd)
    out.alpha_composite(Image.fromarray(arr))
    out.alpha_composite(marksd)
    out.alpha_composite(frontd)
    return out


def north_view(im, c):
    arr = np.array(im)
    main = main_of(arr, c)
    body = body_of(main, c['open'], 1)
    ys, xs = np.nonzero(body)
    bx0, bx1, by0, by1 = xs.min(), xs.max(), ys.min(), ys.max()
    ln = by1 - by0
    lef = np.full(CW, -1)
    rig = np.full(CW, -1)
    for y in range(by0, by1 + 1):
        row = np.nonzero(body[y, :])[0]
        if len(row):
            lef[y], rig[y] = row.min(), row.max()
    for y in range(by0, by1 + 1):
        if lef[y] < 0:
            lef[y], rig[y] = lef[y - 1], rig[y - 1]
    sx = (lef + rig) / 2.0
    wid = rig - lef
    bw = float(np.median(wid[by0 + ln // 4: by1 - ln // 4 + 1])) if ln > 8 else float(wid.max())
    bc = body_colour(arr, body)
    fc = tuple(c['fin']) if c['fin'] else lerp(bc, (255, 255, 255), 0.12)
    rc = tuple(c['rim']) if c['rim'] else lerp(fc, (255, 255, 255), 0.35)

    def Y(t):
        return int(round(by0 + ln * t))

    back = Image.new('RGBA', (CW * SS, CW * SS), (0, 0, 0, 0))
    front = Image.new('RGBA', (CW * SS, CW * SS), (0, 0, 0, 0))
    if c['ntail']:
        tx, ty = c['ntail']
    else:
        mys, mxs = np.nonzero(main)
        ym = mys.max()
        if ym > by1 + 3:
            sel = mys >= ym - 2
            tx, ty = float(np.mean(mxs[sel])), ym - 1
        else:
            tx, ty = sx[by1 - 2], by1 - 2
    if c['caudal'] != 'none':
        H = bw * 1.2 * c['csize']
        L = H * 0.55
        b, e = caudal_edge(tx, ty, H, L, c['caudal'], vertical=False)
        fin(back, b, e, fc, rc)
    if c['pect'] > 0:
        y = Y(1 - 0.66)
        Lp = bw * 0.62 * c['pect']
        fan(back, (lef[y] + 2, y), 145, Lp, 24, fc, rc)
        fan(back, (rig[y] - 2, y), 35, Lp, 24, fc, rc)
    if c['anal'] > 0:
        y = Y(1 - 0.2)
        La = bw * 0.38 * c['anal']
        fan(back, (lef[y] + 2, y), 120, La, 20, fc, rc)
        fan(back, (rig[y] - 2, y), 60, La, 20, fc, rc)
    back = outline(back)
    if c['dorsal'] > 0:
        y0, y1 = Y(1 - c['dspan'][1]), Y(1 - c['dspan'][0])
        hw = max(1.2, bw * 0.06 * min(1.4, c['dorsal']))
        left = [(sx[y] - hw * max(0.0, math.sin(math.pi * (y - y0) / max(1, y1 - y0))) ** 0.7, y) for y in range(y0, y1 + 1)]
        right = [(sx[y] + hw * max(0.0, math.sin(math.pi * (y - y0) / max(1, y1 - y0))) ** 0.7, y) for y in range(y0, y1 + 1)]
        d = ImageDraw.Draw(front)
        d.polygon(S(left + right[::-1]), fill=fc + (255,))
        d.line(S([(sx[y], y) for y in range(y0, y1 + 1)]), fill=lerp(fc, OL, 0.35) + (255,), width=max(1, int(0.7 * SS)))
        for y in range(y0 + 2, y1 - 1, 3):
            d.line(S([(sx[y] - hw * 0.8, y + 1.2), (sx[y], y), (sx[y] + hw * 0.8, y + 1.2)]), fill=lerp(fc, OL, 0.45) + (200,), width=max(1, int(0.4 * SS)))
        front = outline(front, 0.9)
    backd = down(back)
    frontd = down(front)

    inner = erode(body, 2)
    if c['scales'] > 0:
        ysr = np.arange(CW)[:, None].repeat(CW, 1)
        reach = by1 - ln * c['sreach']
        fade = np.clip((ysr - reach) / (ln * 0.22), 0, 1)
        region = inner & (ysr > reach)
        dk, lt = scales_layer(inner, region, max(3.2, bw * 0.2), 'down', fade)
        if dk is not None:
            apply_scales(arr, dk, lt, c['scales'])
    marks = Image.new('RGBA', (CW * SS, CW * SS), (0, 0, 0, 0))
    d = ImageDraw.Draw(marks)
    gy = Y(1 - c['gillx'])
    for i in range(c['gills']):
        y = int(round(gy + i * max(2.0, bw * 0.1)))
        for side in (-1, 1):
            xe = lef[y] if side < 0 else rig[y]
            d.line(S([(xe - side * 0.5, y - 1.0), (xe - side * bw * 0.16, y + 1.4)]), fill=OL + (210,), width=max(1, int(0.7 * SS)))
    marksd = clip(down(marks), inner)

    out = Image.new('RGBA', (CW, CW), (0, 0, 0, 0))
    out.alpha_composite(backd)
    out.alpha_composite(Image.fromarray(arr))
    out.alpha_composite(marksd)
    out.alpha_composite(frontd)
    return out


# ---------------------------------------------------------------- writing

def fitted(big, pad=5):
    bb = big.getbbox()
    x0, y0, x1, y1 = bb
    w, h = x1 - x0, y1 - y0
    room = W - 2 * pad
    crop = big.crop(bb)
    if w > room or h > room:
        k = room / max(w, h)
        crop = crop.resize((max(1, int(round(w * k))), max(1, int(round(h * k)))), Image.LANCZOS)
        w, h = crop.size
    out = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    out.alpha_composite(crop, ((W - w) // 2, (W - h) // 2))
    return out


def view_big(im, fn, c):
    # run the view on a bigger canvas with the picture in its middle, so fins past the old edge survive; then fit the
    # result back to the picture's size (shrinking it only if it no longer fits). Tail overrides are given in the
    # original picture's coordinates.
    off = (CW - W) // 2
    pad = Image.new('RGBA', (CW, CW), (0, 0, 0, 0))
    pad.alpha_composite(im, (off, off))
    c = dict(c)
    for k in ('tail', 'ntail'):
        if c[k]:
            c[k] = (c[k][0] + off, c[k][1] + off)
    if c['box']:
        c['box'] = tuple(v + off for v in c['box'])
    return fitted(fn(pad, c))


def extent(im):
    a = np.array(im)[:, :, 3] > 40
    ys, xs = np.nonzero(a)
    return (xs.max() - xs.min() + 1) / W, (ys.max() - ys.min() + 1) / W


def fill_row(name, e, n):
    ew, eh = extent(e)
    nw, nh = extent(n)
    return '            { "%s", new[] { %.3ff, %.3ff, %.3ff, %.3ff, %.3ff } },' % (name, max(ew, eh, nw, nh), ew, eh, nw, nh)


def main():
    args = sys.argv[1:]
    dry = None
    if args and args[0] == '--dry':
        dry = args[1]
        args = args[2:]
        os.makedirs(dry, exist_ok=True)
    rows = {}
    for raw in args:
        name = raw if raw.startswith('Fish_') else 'Fish_' + raw
        c = cfg_of(name)
        fa = os.path.join(T, 'FishAnimal', name)
        e0 = from_base(fa + '_east.png')
        n0 = from_base(fa + '_north.png')
        if c['rot']:
            e0 = e0.rotate(c['rot'], resample=Image.BICUBIC, expand=False)
        e = view_big(e0, east_view, c) if c['east'] else e0
        n = view_big(n0, north_view, c) if c['north'] else n0
        if dry:
            e.save(os.path.join(dry, name + '_east.png'))
            n.save(os.path.join(dry, name + '_north.png'))
        else:
            e.save(fa + '_east.png')
            n.save(fa + '_north.png')
            n.transpose(Image.FLIP_TOP_BOTTOM).save(fa + '_south.png')
            e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))
        rows[name] = fill_row(name, e, n)
        print(rows[name].strip())
    if not dry and rows:
        src = open(FILL).read()
        for name, row in rows.items():
            pat = re.compile(r'^ *\{ "%s", new\[\] \{[^}]*\} \},$' % re.escape(name), re.M)
            if pat.search(src):
                src = pat.sub(row, src)
            else:
                print('no FishFillData row for', name)
        open(FILL, 'w').write(src)


if __name__ == '__main__':
    main()
