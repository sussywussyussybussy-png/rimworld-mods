# Art for the cesspit's own sea, the crystal shallows (Source/PitRainbow.cs), in the style of CesspitArt.py. Run from
# the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_Surface3.py rainbow      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def rainbow():
    # round 1660: the rainbow after the rain, drawn flat over the map from a foot on the beach to the whirlpool. A half
    # ring whose base runs along the bottom edge: seven soft bands, red outside to violet inside, the sky inside the
    # bow a shade brighter than outside it, and a faint second bow outside with its colours the other way round. No
    # outline: it is light. The feet thin out a little where they come down, as rainbows do.
    W, H = 512, 256
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    px = im.load()
    cx, cy = W / 2.0 - 0.5, H - 0.5
    bands = [(236, 64, 60), (246, 146, 52), (250, 226, 70), (96, 206, 92), (70, 160, 236), (92, 92, 210), (164, 96, 214)]
    outer, inner = 222.0, 184.0            # the main bow, outside to inside
    i2, o2 = 234.0, 252.0                  # the faint second bow, further out
    for y in range(H):
        for x in range(W):
            dx, dy = x - cx, cy - y
            r = math.sqrt(dx * dx + dy * dy)
            ang = math.atan2(dy, dx)                                    # 0 at the right foot, pi at the left
            lift = min(1.0, math.sin(max(0.0, ang)) * 3.2)            # the feet thin out where they come down
            col, a = (0, 0, 0), 0.0
            if inner - 6 <= r <= outer + 6:
                t = (outer - r) / (outer - inner)                       # 0 outside edge, 1 inside edge
                tt = min(max(t, 0.0), 1.0) * (len(bands) - 1)
                k = int(tt); f = tt - k
                c0 = bands[k]; c1 = bands[min(k + 1, len(bands) - 1)]
                col = tuple(c0[j] * (1 - f) + c1[j] * f for j in range(3))
                edge = min(1.0, (r - (inner - 6)) / 10.0, ((outer + 6) - r) / 10.0)
                a = 0.75 * max(0.0, edge) * (0.45 + 0.55 * lift)
            elif r < inner - 6:
                # the brighter sky inside the bow, strongest just inside it
                g = max(0.0, 1.0 - (inner - 6 - r) / 70.0)
                col, a = (255, 252, 240), 0.10 * g * g * (0.4 + 0.6 * lift)
            if i2 <= r <= o2:
                # the faint second bow, its colours the other way round: red inside, violet outside
                t2 = (r - i2) / (o2 - i2)
                tt = t2 * (len(bands) - 1)
                k = int(tt); f = tt - k
                c0 = bands[k]; c1 = bands[min(k + 1, len(bands) - 1)]
                col = tuple(c0[j] * (1 - f) + c1[j] * f for j in range(3))
                a = 0.2 * math.sin(t2 * math.pi) * (0.4 + 0.6 * lift)
            if a <= 0.004: continue
            px[x, y] = (int(col[0]), int(col[1]), int(col[2]), int(255 * min(1.0, a)))
    im = im.filter(ImageFilter.GaussianBlur(1.6))
    im.save(OUT + 'PitRainbow.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['rainbow']
    for n in names:
        globals()[n]()
        print('made', n)
