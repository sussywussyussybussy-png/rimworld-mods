# The Cantor repainted (15 Dec; the user, of the bot's version: "it looks really fucking stupid"). No clip-art outlines:
# every part is a lit height field (light from the upper left), with soft contact shading and a drop shadow, bone that
# is grained and cracked, hide that is thin, grey and torn. Everything is seen from above and drawn by CantorBody
# (PitCantorBody.cs) as meshes that turn smoothly with the beast, so nothing here has a Rot4 east/north/south.
#   Cantor/CantorHead   640x400, forward = +x (right), 64 px a cell (10 x 6.25 cells): a long horse skull, the hide
#                       torn back off the snout, wide sockets with violet light down in them, fangs along the jaw, a crown
#                       of short bone pipes at the back, and the neck fading out behind (the body lies under it).
#   Cantor/CantorBody   256x256, tiles along its length (v), u across: thin grey hide over pale ribs, the spine.
#   Cantor/CantorFins   256x256, tiles along v: torn membrane with bone rays down both sides (the middle is empty).
#   Cantor/CantorPipe   64x160: one hollow bone pipe leaning back, its mouth at the top glowing.
#   Cantor/CantorTail   320x320: the fan of bone rays and torn membrane, the root at the left middle, spreading right.
#   Cantor/CantorGlow   64x64: a soft round glow for the violet lights (drawn additively, tinted in the game).
#   Cantor/CantorShotNote, CantorShotGhost (64x64), CantorShotBone (32x80, point up): the hymn's shots (PitCantorHell).
#   python art_cantor_paint.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageFilter

OUT = os.path.join(sys.argv[1], 'Cesspit', 'Cantor')
os.makedirs(OUT, exist_ok=True)
LIGHT = (-0.55, 0.62, 0.56)          # x right, y up, z toward the viewer
ln = math.sqrt(sum(c * c for c in LIGHT)); LIGHT = tuple(c / ln for c in LIGHT)

BONE = (210, 200, 172)
BONE_D = (118, 106, 86)
HIDE = (118, 116, 128)
HIDE_D = (64, 60, 74)
INNER = (34, 24, 48)
GLOW = (178, 120, 255)
GLOW_C = (240, 226, 255)


def clamp(x, a=0.0, b=1.0): return a if x < a else b if x > b else x
def lerp(a, b, t): return a + (b - a) * t
def mix(c1, c2, t): return tuple(lerp(c1[i], c2[i], t) for i in range(3))
def sstep(a, b, x):
    t = clamp((x - a) / (b - a)); return t * t * (3 - 2 * t)
def smin(a, b, k):
    h = clamp(0.5 + 0.5 * (b - a) / k); return lerp(b, a, h) - k * h * (1 - h)
def ell(x, y, rx, ry):
    d = math.hypot(x / rx, y / ry); return (d - 1.0) * min(rx, ry)


def noise(w, h, cell, seed, tile_y=False, tile_x=False):
    """smooth value noise 0..1 as a flat list, by resizing a small random picture; periodic if asked"""
    rnd = random.Random(seed)
    sw, sh = max(2, int(w / cell)), max(2, int(h / cell))
    small = Image.new('L', (sw, sh))
    small.putdata([rnd.randint(0, 255) for _ in range(sw * sh)])
    if tile_x or tile_y:
        tx, ty = (3 if tile_x else 1), (3 if tile_y else 1)
        big = Image.new('L', (sw * tx, sh * ty))
        for a in range(tx):
            for b in range(ty): big.paste(small, (a * sw, b * sh))
        big = big.resize((w * tx, h * ty), Image.BICUBIC)
        big = big.crop(((w if tile_x else 0), (h if tile_y else 0), (w if tile_x else 0) + w, (h if tile_y else 0) + h))
    else:
        big = small.resize((w, h), Image.BICUBIC)
    return [v / 255.0 for v in big.getdata()]


def fbm(w, h, cell, seed, octaves=4, tile_y=False, tile_x=False):
    out = [0.0] * (w * h); amp, tot = 1.0, 0.0
    for o in range(octaves):
        n = noise(w, h, max(1.0, cell / (2 ** o)), seed + o * 101, tile_y, tile_x)
        for i in range(w * h): out[i] += n[i] * amp
        tot += amp; amp *= 0.5
    return [v / tot for v in out]


def light(hgt, w, h, i, j, scale):
    """lambert + a little specular from the height map"""
    def H(a, b): return hgt[clamp(b, 0, h - 1) * w + clamp(a, 0, w - 1)]
    dx = (H(i + 1, j) - H(i - 1, j)) * scale
    dy = (H(i, j - 1) - H(i, j + 1)) * scale        # y up
    nx, ny, nz = -dx, -dy, 1.0
    l = math.sqrt(nx * nx + ny * ny + nz * nz); nx, ny, nz = nx / l, ny / l, nz / l
    d = nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2]
    hx, hy, hz = LIGHT[0], LIGHT[1], LIGHT[2] + 1.0
    hl = math.sqrt(hx * hx + hy * hy + hz * hz)
    sp = max(0.0, (nx * hx + ny * hy + nz * hz) / hl) ** 24
    return max(0.0, d), sp


def save(img, name):
    img.save(os.path.join(OUT, name + '.png')); print('wrote', name, img.size)


def shadowed(img, dx, dy, blur, alpha):
    a = img.split()[3]
    sh = Image.new('RGBA', img.size, (6, 4, 10, 0))
    m = a.point(lambda v: int(v * alpha))
    sh.putalpha(m)
    sh = sh.filter(ImageFilter.GaussianBlur(blur))
    base = Image.new('RGBA', img.size, (0, 0, 0, 0))
    base.paste(sh, (dx, dy), sh)
    return Image.alpha_composite(base, img)


# ---------------------------------------------------------------------------------------------- the head
def head():
    W, H, PX = 640, 400, 64.0
    grain = fbm(W, H, 6, 11, 3)
    big = fbm(W, H, 48, 12, 3)
    crack = fbm(W, H, 22, 13, 4)
    tear = fbm(W, H, 18, 14, 3)
    wrink = fbm(W, H, 10, 15, 3)
    hgt = [0.0] * (W * H)
    kind = [0] * (W * H)      # 0 none, 1 bone, 2 hide, 3 socket, 4 nasal, 5 tooth, 6 neck
    alpha = [0.0] * (W * H)
    extra = [0.0] * (W * H)   # glow amount

    def hw(x):   # the snout's half width
        t = clamp((x + 1.2) / 5.7)
        return lerp(1.5, 0.58, t ** 0.8) + 0.12 * math.exp(-((x - 4.15) / 0.35) ** 2)

    # a few long crooked fangs, not a saw: different on each side
    fangsR = [(1.15, 0.34), (1.75, 0.55), (2.2, 0.26), (2.75, 0.62), (3.3, 0.33), (3.75, 0.46)]
    fangsL = [(1.3, 0.42), (1.9, 0.28), (2.45, 0.6), (3.0, 0.3), (3.5, 0.52)]

    for j in range(H):
        y = (H / 2 - (j + 0.5)) / PX
        ay = abs(y)
        for i in range(W):
            x = (i + 0.5 - W / 2) / PX
            p = j * W + i
            cran = ell(x + 2.05, y, 1.95, 1.72)
            sn = max(ay - hw(x), -1.3 - x, x - 4.4)
            tip = ell(x - 4.32, y, 0.42, 0.68)
            orb = ell(x + 0.85, ay - 1.38, 0.72, 0.6)
            s = smin(cran, sn, 0.7); s = smin(s, tip, 0.3); s = smin(s, orb, 0.35)
            neck = max(ay - (1.3 + 0.06 * (x + 5)), x + 2.6)
            sk = s
            s = smin(s, neck, 0.5)
            # fangs along the jaw: from under the edge, outward and forward
            tooth = 9.0
            for xk, L in (fangsR if y < 0 else fangsL):
                e = hw(xk)
                ax, ayy = x - xk, ay - e + 0.12
                along = ax * 0.5 + ayy * 0.866
                if -0.05 < along < L:
                    bend = 0.35 * (along / L) ** 2 * L          # curving forward toward the tip
                    acr = -ax * 0.866 + ayy * 0.5 + bend
                    wdt = 0.1 * (1 - along / L) ** 0.8 + 0.008
                    tooth = min(tooth, abs(acr) - wdt)
            for k in range(6):   # incisors round the tip
                a = math.radians(-50 + 20 * k)
                tx, ty = 4.32 + 0.46 * math.cos(a), 0.62 * math.sin(a)
                tooth = min(tooth, ell(x - tx - 0.08 * math.cos(a), y - ty, 0.13, 0.09))
            if s > 0.02 and tooth > 0: continue
            g, b, c, wr, tr = grain[p], big[p], crack[p], wrink[p], tear[p]
            if tooth <= 0 and s > -0.05:
                kind[p] = 5; hgt[p] = 0.55 + 0.25 * clamp(-tooth / 0.08); alpha[p] = 1.0
                continue
            depth = -s
            h0 = math.sqrt(clamp(depth / 1.1)) * 1.0
            k_ = 1
            # ridges: the crest down the back of the skull, the nasal bones, the rims of the orbits
            h0 += 0.16 * math.exp(-(y / 0.16) ** 2) * sstep(-4.2, -3.2, x) * sstep(-0.4, -1.4, x)
            h0 += 0.12 * math.exp(-(y / 0.32) ** 2) * sstep(-1.2, 0.0, x) * sstep(4.3, 3.6, x)
            h0 += 0.18 * math.exp(-(orb / 0.14) ** 2)
            # the temporal hollows behind the orbits
            h0 -= 0.32 * clamp(-ell(x + 2.15, ay - 1.0, 0.75, 0.45) / 0.3)
            sock = ell(x + 0.82, ay - 1.38, 0.47, 0.36) + 0.05 * (crack[p] - 0.5)
            nas = ell(x - 2.75, ay - 0.42 - 0.05 * math.sin(x * 4), 0.7, 0.09)
            if sock < 0:
                k_ = 3; h0 -= 0.9 * clamp(-sock / 0.15)
                core = math.hypot((x + 0.92) / 0.13, (ay - 1.34) / 0.1)
                extra[p] = clamp(1 - core) ** 1.5 + 0.06 * clamp(-sock / 0.2)
            elif nas < 0 and sk < -0.1:
                k_ = 4; h0 -= 0.35 * clamp(-nas / 0.06)
            # cracks in the bone
            cr = abs(c - 0.5)
            if cr < 0.012 and k_ == 1: h0 -= 0.12 * (1 - cr / 0.012)
            # the hide: over the back of the skull and the neck, torn back raggedly; holes in it
            edge = -0.6 + 1.3 * (tr - 0.5) - 0.55 * ay + 0.25 * math.sin(y * 3.1)
            onhide = x < edge and k_ != 3 and not (ell(x + 1.7, y + 0.6, 0.35, 0.25) < 0.0 and tr > 0.45)
            if sk > 0.0: onhide = True     # the neck is all hide
            if onhide and k_ == 1:
                k_ = 2 if sk <= 0 else 6
                h0 += 0.06 + 0.05 * (wr - 0.5)
                if abs(x - edge) < 0.08: h0 += 0.05    # the torn lip of it
            h0 += 0.06 * (g - 0.5) + 0.12 * (b - 0.5)
            hgt[p] = h0; kind[p] = k_
            a = sstep(0.02, -0.06, s)
            a *= sstep(-5.0, -3.4, x)                      # the back of it fades out over the body under it
            alpha[p] = a

    hi = Image.new('L', (W, H)); hi.putdata([int(clamp(v * 120 + 60, 0, 255)) for v in hgt])
    hb = [(v - 60) / 120.0 for v in hi.filter(ImageFilter.BoxBlur(10)).getdata()]
    grime = fbm(W, H, 30, 16, 3)
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    px = img.load()
    for j in range(H):
        for i in range(W):
            p = j * W + i
            if alpha[p] <= 0: continue
            k = kind[p]
            d, sp = light(hgt, W, H, i, j, 26.0)
            ao = clamp(1.0 - 2.2 * max(0.0, hb[p] - hgt[p]), 0.35, 1.0)
            sp *= 0.5
            g, b = grain[p], big[p]
            if k in (1, 5):
                base = mix(BONE_D, BONE, 0.55 + 0.45 * g)
                base = mix(base, (96, 88, 74), 0.45 * clamp((grime[p] - 0.45) * 2.5))       # old grime
                if k == 5: base = mix(base, (236, 228, 206), 0.35)
                sh = 0.42 + 0.72 * d
                col = tuple(c * sh * ao + 255 * 0.3 * sp for c in base)
            elif k in (2, 6):
                wr = wrink[p]
                base = mix(HIDE_D, HIDE, 0.5 + 0.6 * (wr - 0.5) + 0.3 * g)
                sh = 0.4 + 0.65 * d
                col = tuple(c * sh * ao + 255 * 0.12 * sp for c in base)
            elif k == 3:
                e = extra[p]
                col = mix((8, 5, 12), GLOW, clamp(e * 1.3))
                col = mix(col, GLOW_C, clamp(e * 2.4 - 1.2))
                col = tuple(c * (0.6 + 0.4 * ao) for c in col)
            else:
                col = mix((14, 10, 18), (60, 50, 56), 0.3 * g * ao)
            # soft contact darkening near the outline instead of a drawn line
            a = alpha[p]
            col = tuple(c * (0.55 + 0.45 * a) for c in col)
            px[i, j] = (int(clamp(col[0], 0, 255)), int(clamp(col[1], 0, 255)), int(clamp(col[2], 0, 255)), int(255 * a))

    # the crown of pipes at the back of the skull, leaning back
    pipes = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    for k, yy in enumerate((-1.2, 1.2, -0.6, 0.6, 0.0)):
        bx, by = -2.7 - 0.35 * abs(yy), yy * 0.9
        L = 1.35 - 0.25 * abs(yy)
        ang = math.radians(180 - 26 * yy)
        tx, ty = bx + L * math.cos(ang), by + L * math.sin(ang)
        pipe_paint(pipes, W, H, PX, bx, by, tx, ty, 0.17, 0.1, 50 + k)
    img = Image.alpha_composite(img, pipes)
    img = shadowed(img, 14, 16, 9, 0.5)
    save(img, 'CantorHead')


def pipe_paint(img, W, H, PX, bx, by, tx, ty, r0, r1, seed):
    """a hollow bone pipe from base (bx,by) to its mouth (tx,ty), in cells, onto img (y up, centre origin)"""
    px = img.load()
    ax, ay = tx - bx, ty - by
    L = math.hypot(ax, ay); ux, uy = ax / L, ay / L
    rnd = random.Random(seed)
    xmin = int((min(bx, tx) - 0.5) * PX + W / 2); xmax = int((max(bx, tx) + 0.5) * PX + W / 2)
    ymin = int(H / 2 - (max(by, ty) + 0.5) * PX); ymax = int(H / 2 - (min(by, ty) - 0.5) * PX)
    for j in range(max(0, ymin), min(H, ymax)):
        y = (H / 2 - (j + 0.5)) / PX
        for i in range(max(0, xmin), min(W, xmax)):
            x = (i + 0.5 - W / 2) / PX
            dx, dy = x - bx, y - by
            t = dx * ux + dy * uy
            c = -dx * uy + dy * ux
            r = lerp(r0, r1, clamp(t / L))
            mouth = math.hypot((t - L) / (r * 0.55), c / r)
            if (t < 0 or t > L or abs(c) > r) and mouth > 1: continue
            if mouth <= 1:
                rim = mouth > 0.68
                if rim: col = mix(BONE_D, BONE, 0.7); a = 1.0
                else:
                    e = clamp(1 - mouth / 0.68)
                    col = mix(INNER, GLOW, e ** 0.8); col = mix(col, GLOW_C, clamp(e * 1.6 - 0.8)); a = 1.0
            else:
                q = c / r                     # across the tube, -1..1
                nz = math.sqrt(max(0.0, 1 - q * q))
                nxl = -q * uy; nyl = q * ux
                d = max(0.0, nxl * LIGHT[0] + nyl * LIGHT[1] + nz * LIGHT[2])
                ring = 0.5 + 0.5 * math.cos(t / L * math.pi * 2 * 5.5)
                base = mix(BONE_D, BONE, 0.35 + 0.18 * ring + 0.2 * rnd.random())
                col = tuple(v * (0.38 + 0.75 * d) for v in base)
                a = sstep(0.0, 0.12, t) if t < 0.12 else 1.0
                col = mix((70, 64, 78), col, sstep(0.0, 0.25, t))     # the hide's collar round its foot
            old = px[i, j]
            na = a + old[3] / 255.0 * (1 - a)
            if na <= 0: continue
            out = tuple(int((col[n] * a + old[n] * old[3] / 255.0 * (1 - a)) / na) for n in range(3))
            px[i, j] = out + (int(255 * na),)


# ---------------------------------------------------------------------------------------------- the body
def body():
    W, H = 256, 256
    grain = fbm(W, H, 8, 21, 3, tile_y=True)
    big = fbm(W, H, 64, 22, 3, tile_y=True)
    vein = fbm(W, H, 20, 23, 4, tile_y=True)
    rag = fbm(W, H, 10, 24, 3, tile_y=True)
    RIBS = 3
    thick = fbm(W, H, 40, 25, 3, tile_y=True)
    hgt = [0.0] * (W * H); rib = [0.0] * (W * H); alpha = [0.0] * (W * H)
    for j in range(H):
        v = j / H
        for i in range(W):
            u = (i + 0.5) / W * 2 - 1
            p = j * W + i
            au = abs(u)
            edge = 0.93 + 0.06 * (rag[p] - 0.5)
            if au > edge: continue
            dome = math.sqrt(max(0.0, 1 - (au / edge) ** 2))
            # ribs sweep back toward the flanks; the spine down the middle
            rr = 0.0
            for k in range(-1, RIBS + 1):
                v0 = (k + 0.5) / RIBS + 0.16 * au ** 1.6
                dv = (v - v0)
                rr = max(rr, math.exp(-(dv / (0.04 - 0.015 * au)) ** 2))
            rr *= sstep(0.9, 0.5, au) * (0.45 + 0.75 * thick[p])
            sp = math.exp(-(u / 0.09) ** 2)
            vert = (0.5 + 0.5 * math.cos((v * RIBS * 2) * math.pi * 2)) ** 2
            h0 = 0.9 * dome + 0.22 * rr + 0.25 * sp * (0.6 + 0.4 * vert) + 0.05 * (grain[p] - 0.5) + 0.1 * (big[p] - 0.5)
            hgt[p] = h0; rib[p] = max(rr, sp * (0.5 + 0.5 * vert)); alpha[p] = sstep(edge, edge - 0.06, au)
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); px = img.load()
    for j in range(H):
        for i in range(W):
            p = j * W + i
            if alpha[p] <= 0: continue
            d, sp = light_wrap(hgt, W, H, i, j, 9.0)
            u = (i + 0.5) / W * 2 - 1
            through = mix(INNER, (70, 56, 92), 0.4 + 0.4 * big[p])          # the dark inside, seen through the hide
            skin = mix(HIDE_D, HIDE, 0.5 + 0.5 * grain[p])
            base = mix(through, skin, 0.45 + 0.4 * thick[p] + 0.15 * big[p])
            base = mix(base, mix(BONE_D, BONE, 0.55), 0.7 * rib[p])
            base = mix(base, (44, 38, 52), 0.35 * math.exp(-(u / 0.3) ** 2) * (1 - rib[p]))   # a darker back
            vv = abs(vein[p] - 0.5)
            if vv < 0.015: base = mix(base, (52, 36, 70), 0.5 * (1 - vv / 0.015))
            sh = 0.42 + 0.68 * d
            col = tuple(c * sh + 255 * 0.12 * sp for c in base)
            col = tuple(c * (0.6 + 0.4 * sstep(1.0, 0.6, abs(u))) for c in col)
            px[i, j] = tuple(int(clamp(c, 0, 255)) for c in col) + (int(255 * alpha[p]),)
    save(img, 'CantorBody')


def light_wrap(hgt, w, h, i, j, scale):
    def H(a, b): return hgt[(b % h) * w + clamp(a, 0, w - 1)]
    dx = (H(i + 1, j) - H(i - 1, j)) * scale
    dy = (H(i, j - 1) - H(i, j + 1)) * scale
    nx, ny, nz = -dx, -dy, 1.0
    l = math.sqrt(nx * nx + ny * ny + nz * nz); nx, ny, nz = nx / l, ny / l, nz / l
    d = nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2]
    hx, hy, hz = LIGHT[0], LIGHT[1], LIGHT[2] + 1.0
    hl = math.sqrt(hx * hx + hy * hy + hz * hz)
    return max(0.0, d), max(0.0, (nx * hx + ny * hy + nz * hz) / hl) ** 20


def fins():
    W, H = 256, 256
    rag = fbm(W, H, 14, 31, 4, tile_y=True)
    holes = fbm(W, H, 26, 32, 3, tile_y=True)
    streak = fbm(W, H, 5, 33, 2, tile_y=True)
    RAYS = 3
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); px = img.load()
    for j in range(H):
        v = j / H
        for i in range(W):
            u = (i + 0.5) / W * 2 - 1
            p = j * W + i
            au = abs(u)
            if au < 0.5: continue
            ph = (v - 0.3 / RAYS - 0.22 * clamp((au - 0.5) / 0.5)) * RAYS
            ph -= math.floor(ph)
            edge = 0.97 - 0.2 * math.sin(ph * math.pi) ** 1.5 + 0.12 * (rag[p] - 0.5)
            if au > edge: continue
            t = (au - 0.5) / 0.5
            ray = 0.0
            for k in range(-1, RAYS + 1):
                v0 = (k + 0.3) / RAYS + 0.22 * t
                ray = max(ray, math.exp(-((v - v0) / (0.016 + 0.01 * (1 - t))) ** 2))
            ray *= sstep(edge + 0.02, edge - 0.08, au)
            hole = holes[p] > 0.66 and t > 0.35 and ray < 0.3
            if hole: continue
            a = (0.62 + 0.25 * streak[p]) * sstep(0.5, 0.58, au) * sstep(edge, edge - 0.04, au)
            col = mix((96, 88, 118), (168, 158, 186), streak[p] * 0.6 + 0.25 * t)
            if ray > 0.05:
                col = mix(col, mix(BONE_D, BONE, 0.5 + 0.5 * ray), ray)
                a = max(a, 0.95 * ray)
            px[i, j] = tuple(int(c) for c in col) + (int(255 * a),)
    save(img, 'CantorFins')


def pipe():
    W, H, PX = 64, 160, 64.0
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    # in cells: from the base at the bottom to the mouth at the top
    pipe_paint(img, W, H, PX, 0.0, -1.0, 0.0, 0.92, 0.27, 0.22, 7)
    img = shadowed(img, 5, 6, 3, 0.45)
    save(img, 'CantorPipe')


def tail():
    W, H = 320, 320
    rag = fbm(W, H, 12, 41, 4)
    holes = fbm(W, H, 22, 42, 3)
    streak = fbm(W, H, 5, 43, 2)
    rnd = random.Random(44)
    rays = []
    for k in range(9):
        a = math.radians(-44 + 11 * k + rnd.uniform(-3, 3))
        rays.append((a, 0.72 + 0.22 * rnd.random()))
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); px = img.load()
    ox, oy = 0.06 * W, 0.5 * H
    for j in range(H):
        for i in range(W):
            x, y = (i - ox) / W, (oy - j) / H
            r = math.hypot(x, y)
            if r < 0.001 or x < -0.04: continue
            ang = math.atan2(y, x)
            p = j * W + i
            # the reach of the fan at this angle: the nearest rays' lengths, ragged between them
            best, near = 0.0, 0.0
            for a, L in rays:
                w = math.exp(-((ang - a) / 0.16) ** 2)
                best = max(best, L * (0.55 + 0.45 * w))
            reach = best * (0.9 + 0.2 * (rag[p] - 0.5))
            if r > reach or abs(ang) > math.radians(56): continue
            ray = 0.0
            for a, L in rays:
                if r < L:
                    ray = max(ray, math.exp(-((ang - a) * r / (0.006 + 0.012 * (1 - r / L))) ** 2))
            if holes[p] > 0.64 and r > 0.3 and ray < 0.3: continue
            a = (0.5 + 0.2 * streak[p]) * sstep(reach, reach - 0.04, r)
            col = mix((80, 72, 102), (146, 136, 166), 0.3 + 0.5 * streak[p])
            if ray > 0.05:
                d = 0.5 + 0.5 * math.cos(ang)
                col = mix(col, mix(BONE_D, BONE, 0.4 + 0.6 * ray * d), ray)
                a = max(a, 0.95 * ray)
            # the root, where the body's hide closes over it
            hide = sstep(0.16, 0.05, r)
            col = mix(col, HIDE, hide); a = max(a, hide)
            px[i, j] = tuple(int(c) for c in col) + (int(255 * a),)
    img = shadowed(img, 6, 8, 5, 0.35)
    save(img, 'CantorTail')


def glow():
    W = 64
    img = Image.new('RGBA', (W, W), (255, 255, 255, 0)); px = img.load()
    for j in range(W):
        for i in range(W):
            r = math.hypot(i + 0.5 - W / 2, j + 0.5 - W / 2) / (W / 2)
            a = clamp(math.exp(-(r / 0.42) ** 2) - 0.02)
            px[i, j] = (255, 255, 255, int(255 * a))
    save(img, 'CantorGlow')


def shots():
    """the hymn's shots (PitCantorHell.cs): a note, a ghost's note, a bone splinter. Bright cores with a dark rim, so they
    read against any floor"""
    W = 64
    for name, body, core in (('CantorShotNote', (150, 80, 255), (250, 240, 255)), ('CantorShotGhost', (120, 190, 255), (240, 250, 255))):
        img = Image.new('RGBA', (W, W), (0, 0, 0, 0)); px = img.load()
        for j in range(W):
            for i in range(W):
                x, y = (i + 0.5 - W / 2) / (W / 2), (j + 0.5 - W / 2) / (W / 2)
                r = math.hypot(x, y)
                if name == 'CantorShotGhost':
                    r = math.hypot(x, (y - 0.12) * (1.0 if y < 0.12 else 0.75))      # a little wisp of a tail
                if r > 1.0: continue
                if r > 0.8: col, a = (20, 8, 30), sstep(1.0, 0.86, r)                   # the dark rim
                else:
                    t = r / 0.8
                    col = mix(core, body, sstep(0.15, 0.85, t))
                    col = tuple(c * (1.0 - 0.25 * t * t) for c in col)
                    a = 1.0
                px[i, j] = tuple(int(c) for c in col) + (int(255 * a),)
        save(img, name)
    W, H = 32, 80
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0)); px = img.load()
    for j in range(H):
        v = 1 - (j + 0.5) / H                    # 0 at the butt, 1 at the point (the top: the way it flies)
        half = 0.42 * (1 - v ** 2.2) * (0.6 + 0.4 * math.sin(v * math.pi) ** 0.5)
        for i in range(W):
            u = (i + 0.5) / W * 2 - 1
            if abs(u) > half + 0.12: continue
            if abs(u) > half: col, a = (24, 16, 12), 1.0
            else:
                q = u / max(half, 0.01)
                d = max(0.0, -q * 0.6 + 0.8 * math.sqrt(max(0.0, 1 - q * q)))
                col = tuple(c * (0.45 + 0.7 * d) for c in mix(BONE_D, BONE, 0.6 + 0.4 * v)); a = 1.0
            px[i, j] = tuple(int(clamp(c, 0, 255)) for c in col) + (int(255 * a),)
    save(img, 'CantorShotBone')


which = sys.argv[2:] or ['head', 'body', 'fins', 'pipe', 'tail', 'glow', 'shots']
for w in which: globals()[w]()
