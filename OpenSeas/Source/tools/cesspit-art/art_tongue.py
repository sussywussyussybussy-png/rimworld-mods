# The Tongue (PitTongue.cs), the black maw's leviathan: a tongue-biter isopod the size of a rowing boat, ivory-grey and
# plated like a woodlouse (seven overlapping bands of shell and a broad tail-shield, the edges of each band flared out
# into side-plates), pink and wet underneath, a fringe of hooked legs all down its length, two short feelers and two
# small dull eyes; its husk curled into a ball as a trophy (OS_PitTongueHusk, on a cradle of dark wood), and its two
# dishes, tongue nigiri (thick pale slices tied to rice with bands of nori, five on a long plate) and maw ramen (a white
# broth in a dark bowl, noodles, a soft egg, spring onion, a slab of the tail standing up like a tooth).
#   python art_tongue.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

SH, SHD, SHL = (214, 204, 182, 255), (150, 138, 118, 255), (240, 234, 220, 255)     # ivory plates, their shadow, their shine
GUM, GUMD = (232, 136, 140, 255), (176, 84, 92, 255)                                 # the pink wet underside
LEG = (206, 168, 150, 255)


def band_poly(cx, cy, rx, ry, a0, a1, n=24):
    return [(cx + math.cos(a0 + (a1 - a0) * k / n) * rx, cy + math.sin(a0 + (a1 - a0) * k / n) * ry) for k in range(n + 1)]


def tongue_side(rnd):
    # a long low dome, head at the right, tail-shield at the left; the belly flat and pink, the legs under it
    cx, cy, rx, ry = 112, 128, 92, 50
    back = new(); bd = ImageDraw.Draw(back)
    for k in range(14):                                                   # the fringe of hooked legs, all down its length
        x = 38 + k * 11.5
        bd.line(sc([(x, 124), (x + 3, 138), (x - 2, 148), (x - 6, 146)]), fill=LEG, width=max(1, int(2.0 * S)))
    for (a, L) in ((-0.5, 26), (-0.2, 30)):                               # its two short feelers, forward and up
        bd.line(sc(spline([(200, 116), (210 + L * 0.3, 116 - L * 0.5 + a * 10), (214 + L * 0.5, 100 + a * 20)], 6)), fill=SHD, width=max(1, int(1.6 * S)))
    for s in (-1, 1):                                                     # the two forked tail paddles, out behind
        bd.polygon(sc([(26, 124), (6, 126 + s * 6), (4, 132 + s * 7), (24, 130)]), fill=SH, outline=SHD)
    im = new()
    im.alpha_composite(outlined(back, 0.8))
    # the pink underside, a thin wet lip along the belly
    u = new(); ImageDraw.Draw(u).ellipse(sc([(cx - rx + 4, cy - 12), (cx + rx - 4, cy + 10)]), fill=GUM)
    im.alpha_composite(outlined(u, 0.8))
    # the dome of plates
    dome = band_poly(cx, cy, rx, ry, math.pi, 2 * math.pi, 40) + [(cx + rx, cy)]
    b = new(); ImageDraw.Draw(b).polygon(sc(dome), fill=SH)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.arc(sc([(cx - rx + 10, cy - ry + 6), (cx + rx - 10, cy + ry - 6)]), 200, 330, fill=SHL, width=int(9 * S))
    shd.line(sc([(cx - rx, cy - 4), (cx + rx, cy - 4)]), fill=SHD, width=int(10 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), dome))
    d = ImageDraw.Draw(im)
    # the overlapping bands: each edge a curve over the dome, a dark line and a pale lip just behind it
    edges = [52, 70, 86, 102, 118, 134, 150, 166]
    for k, x in enumerate(edges):
        t = (x - cx) / float(rx)
        ytop = cy - ry * math.sqrt(max(0.0, 1 - t * t))
        pts = spline([(x - 3, ytop + 1), (x + 2, (ytop + cy) / 2), (x - 1, cy - 2)], 8)
        d.line(sc(pts), fill=SHD, width=max(1, int(1.6 * S)))
        d.line(sc([(p[0] + 2, p[1]) for p in pts]), fill=SHL, width=max(1, int(0.9 * S)))
    # the flared side-plates along the bottom edge of every band, little points over the belly
    for k in range(len(edges) - 1):
        x0, x1 = edges[k], edges[k + 1]
        d.polygon(sc([(x0 + 1, cy - 4), (x1 - 1, cy - 4), (x1 - 3, cy + 3), (x0 + 3, cy + 1)]), fill=SH, outline=OL)
    # the head: a smaller rounded cap at the front, with a small dull eye
    d.chord(sc([(166, 98), (214, 140)]), 180, 360, fill=SH, outline=OL, width=max(1, int(1 * S)))
    d.line(sc([(168, 119), (212, 119)]), fill=SHD, width=max(1, int(1 * S)))
    d.ellipse(sc([(192, 104), (200, 112)]), fill=(46, 40, 44, 255), outline=OL)
    d.ellipse(sc([(194, 105), (196, 107)]), fill=(140, 140, 150, 255))
    # the mouthparts under the head, pink and hooked
    d.polygon(sc([(204, 120), (214, 124), (206, 130), (198, 126)]), fill=GUMD, outline=OL)
    # the tail-shield, rounded off at the back
    d.chord(sc([(18, 104), (60, 136)]), 180, 330, fill=SH, outline=OL, width=max(1, int(1 * S)))
    # wear: scratches and a few barnacle pocks on the plates
    for _ in range(14):
        x = rnd.uniform(40, 170); t = (x - cx) / float(rx)
        y = rnd.uniform(cy - ry * math.sqrt(max(0.0, 1 - t * t)) + 6, cy - 10)
        if rnd.random() < 0.5: d.line(sc([(x, y), (x + rnd.uniform(-5, 5), y + rnd.uniform(-3, 3))]), fill=SHD, width=max(1, int(0.7 * S)))
        else: d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(196, 190, 176, 255), outline=SHD)
    return im


def tongue_top(rnd):
    cx = 112
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    for s in (-1, 1):
        for k in range(7):                                                # the legs, hooked, peeping out under the side-plates
            y = 62 + k * 17
            bd.line(sc([(cx + s * 44, y), (cx + s * 56, y + 4), (cx + s * 58, y + 12)]), fill=LEG, width=max(1, int(2 * S)))
        bd.line(sc(spline([(cx + s * 10, 32), (cx + s * 24, 16), (cx + s * 34, 8)], 6)), fill=SHD, width=max(1, int(1.6 * S)))     # feelers
        bd.polygon(sc([(cx + s * 14, 196), (cx + s * 26, 220), (cx + s * 18, 222), (cx + s * 6, 200)]), fill=SH, outline=SHD)     # tail paddles
    im.alpha_composite(outlined(back, 0.8))
    body = band_poly(cx, 118, 48, 92, 0, 2 * math.pi, 48)
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=SH)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc([(cx - 8, 40), (cx - 8, 196)]), fill=SHL, width=int(12 * S))
    for s in (-1, 1): shd.line(sc(band_poly(cx, 118, 48, 92, -1.2 if s > 0 else math.pi - 1.2, 1.2 if s > 0 else math.pi + 1.2, 20)), fill=SHD, width=int(8 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    d = ImageDraw.Draw(im)
    # the head cap, set off by a curved line, with its two small dull eyes
    d.arc(sc([(cx - 40, 26), (cx + 40, 70)]), 10, 170, fill=OL, width=max(1, int(1.4 * S)))
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 20 - 4, 36), (cx + s * 20 + 4, 44)]), fill=(46, 40, 44, 255), outline=OL)
    # the bands across its back, each edge bowed back, a pale lip behind it; notched at the sides into side-plates
    for k in range(7):
        y = 66 + k * 15
        w = 48 * math.sqrt(max(0.0, 1 - ((y - 118) / 92.0) ** 2))
        d.arc(sc([(cx - w, y - 8), (cx + w, y + 8)]), 15, 165, fill=SHD, width=max(1, int(1.6 * S)))
        d.arc(sc([(cx - w + 2, y - 6), (cx + w - 2, y + 10)]), 25, 155, fill=SHL, width=max(1, int(0.9 * S)))
        for s in (-1, 1):
            d.line(sc([(cx + s * (w - 1), y + 6), (cx + s * (w + 4), y + 10)]), fill=OL, width=max(1, int(1 * S)))
    # the broad tail-shield
    d.arc(sc([(cx - 36, 160), (cx + 36, 186)]), 15, 165, fill=OL, width=max(1, int(1.4 * S)))
    for _ in range(16):                                                   # wear on the plates
        x, y = cx + rnd.uniform(-34, 34), rnd.uniform(56, 190)
        if rnd.random() < 0.5: d.line(sc([(x, y), (x + rnd.uniform(-5, 5), y + rnd.uniform(-2, 2))]), fill=SHD, width=max(1, int(0.7 * S)))
        else: d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(196, 190, 176, 255), outline=SHD)
    return im


def husk_trophy():
    rnd = random.Random(8301)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(18, 102), (110, 124)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(28, 108), (100, 108), (92, 120), (36, 120)]), fill=(58, 38, 24, 255), outline=OL)          # the low cradle
    for x in (40, 88): d.polygon(sc([(x - 10, 108), (x - 6, 92), (x + 6, 92), (x + 10, 108)]), fill=(74, 50, 32, 255), outline=OL)  #, fill=(74, 50, 32, 255), width=int(3 * S))
    # the ball: the bands curling round it in arcs, the tail-shield tucked under the head on the front
    cx, cy, r = 64, 60, 38
    b = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(b).ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=SH)
    im.alpha_composite(outlined(b, 1.0))
    ball = band_poly(cx, cy, r, r, 0, 2 * math.pi, 40)
    s2 = Image.new('RGBA', im.size, (0, 0, 0, 0)); sd = ImageDraw.Draw(s2)
    sd.ellipse(sc([(cx - r * 0.9, cy - r * 0.95), (cx + r * 0.2, cy - r * 0.1)]), fill=SHL)
    sd.ellipse(sc([(cx - r * 0.2, cy + r * 0.2), (cx + r * 1.1, cy + r * 1.1)]), fill=SHD)
    im.alpha_composite(clip_to(s2.filter(ImageFilter.GaussianBlur(6 * S)), ball))
    d = ImageDraw.Draw(im)
    for k in range(8):                                                    # the bands, curved round the ball like a woodlouse's
        a = -60 + k * 17
        w = r * math.cos(math.radians(a))
        x = cx + r * math.sin(math.radians(a))
        d.arc(sc([(x - 6, cy - w), (x + 6, cy + w)]), 270, 450, fill=SHD, width=max(1, int(1.6 * S)))
        d.arc(sc([(x - 4, cy - w + 1), (x + 8, cy + w - 1)]), 280, 440, fill=SHL, width=max(1, int(0.8 * S)))
    # the head cap and the tail-shield meeting at the front, the legs folded inside between them
    d.chord(sc([(cx + 18, cy - 20), (cx + 44, cy + 20)]), 270, 450, fill=SH, outline=OL)
    d.line(sc([(cx + 30, cy - 18), (cx + 30, cy + 18)]), fill=OL, width=max(1, int(1 * S)))
    for k in range(4): d.line(sc([(cx + 32, cy - 10 + k * 6), (cx + 37, cy - 8 + k * 6)]), fill=LEG, width=max(1, int(1.2 * S)))
    d.ellipse(sc([(cx + 34, cy - 14), (cx + 38, cy - 10)]), fill=(46, 40, 44, 255))
    for _ in range(10):
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(0, r * 0.8)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(196, 190, 176, 255), outline=SHD)
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def nigiri():
    rnd = random.Random(8302)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).polygon(sc([(10, 70), (110, 30), (124, 60), (24, 104)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(6, 66), (106, 26), (118, 52), (18, 94)]), fill=(36, 34, 40, 255), outline=OL)            # a long dark plate, at a slant
    d.line(sc([(10, 68), (106, 30)]), fill=(70, 66, 76, 255), width=max(1, int(1 * S)))
    for k in range(5):                                                    # five pieces along it
        cx, cy = 22 + k * 19, 74 - k * 7.6
        d.rounded_rectangle(sc([(cx - 7, cy - 4), (cx + 7, cy + 7)]), radius=4 * S, fill=(244, 242, 236, 255), outline=OL)   # the rice
        for _ in range(5):
            x, y = cx + rnd.uniform(-5, 5), cy + rnd.uniform(0, 5)
            d.ellipse(sc([(x - 1.2, y - 0.8), (x + 1.2, y + 0.8)]), outline=(214, 210, 200, 255))
        top = [(cx - 9, cy - 1), (cx - 5, cy - 7), (cx + 5, cy - 8), (cx + 10, cy - 3), (cx + 9, cy + 1), (cx - 8, cy + 2)]
        d.polygon(sc(top), fill=(250, 236, 228, 255), outline=OL)                                          # the thick pale slice
        d.line(sc([(cx - 6, cy - 5), (cx + 6, cy - 6)]), fill=(240, 176, 170, 255), width=max(1, int(1 * S)))   # the pink edge of the meat
        d.line(sc([(cx - 4, cy - 2), (cx + 7, cy - 3)]), fill=(255, 252, 248, 255), width=max(1, int(0.8 * S)))
        d.polygon(sc([(cx - 1.6, cy - 8.4), (cx + 2.6, cy - 8.6), (cx + 2.6, cy + 7), (cx - 1.6, cy + 7)]), fill=(28, 44, 30, 255), outline=OL)   # the band of nori
    d.ellipse(sc([(96, 44), (110, 52)]), fill=(240, 120, 110, 255), outline=OL)                            # a smear of its coral
    d.ellipse(sc([(99, 46), (104, 49)]), fill=(255, 170, 160, 255))
    dsave(im, 'SignatureTongue')


def ramen():
    rnd = random.Random(8303)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 44), (122, 124)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(10, 40), (118, 118)]), fill=(30, 22, 22, 255), outline=OL, width=int(1.2 * S))          # a dark bowl
    d.ellipse(sc([(16, 44), (112, 112)]), fill=(120, 40, 36, 255))
    d.ellipse(sc([(20, 48), (108, 108)]), fill=(244, 236, 220, 255))                                       # the thick white broth
    br = dnew(); ImageDraw.Draw(br).ellipse(sc([(30, 52), (70, 76)]), fill=(255, 252, 244, 160)); im.alpha_composite(br.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    for k in range(9):                                                    # the noodles, in loose waves
        y = 80 + k * 2.6
        pts = [(28 + t * 3, y + math.sin(t * 0.9 + k) * 2) for t in range(14)]
        d.line(sc(pts), fill=(236, 206, 132, 255), width=max(1, int(1.2 * S)))
    d.ellipse(sc([(68, 58), (88, 74)]), fill=(250, 248, 240, 255), outline=OL)                             # the soft egg, halved
    d.ellipse(sc([(73, 61), (84, 71)]), fill=(240, 150, 40, 255))
    d.ellipse(sc([(75, 63), (80, 67)]), fill=(255, 196, 90, 255))
    for _ in range(12):                                                   # spring onion
        x, y = rnd.uniform(30, 98), rnd.uniform(54, 100)
        d.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=(110, 170, 70, 255), outline=(60, 110, 40, 255))
    for _ in range(14):                                                   # beads of fat on the broth
        x, y = rnd.uniform(28, 100), rnd.uniform(52, 104)
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), outline=(214, 200, 170, 255))
    # the slab of the tail standing up out of the bowl like a tooth, its plated shell on one face
    d.polygon(sc([(88, 88), (92, 30), (104, 26), (106, 86)]), fill=(250, 238, 230, 255), outline=OL)
    d.polygon(sc([(100, 88), (104, 26), (110, 30), (110, 86)]), fill=SH, outline=OL)
    for k in range(5): d.line(sc([(104, 36 + k * 11), (110, 38 + k * 11)]), fill=SHD, width=max(1, int(1 * S)))
    d.line(sc([(92, 40), (96, 82)]), fill=(240, 180, 172, 255), width=max(1, int(1 * S)))
    dsave(im, 'SignatureTongueRamen')


save_all('Fish_Pit_Tongue', tongue_side(random.Random(8300)), tongue_top(random.Random(8300)))
husk_trophy().save(os.path.join(T, 'Cesspit', 'PitTongueHusk.png'))
nigiri()
ramen()
print('ok')
