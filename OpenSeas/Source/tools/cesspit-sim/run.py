# The offline cesspit layout harness: compiles the real PitLayouts.cs and PitPlaces*.cs against stubs of Verse and
# RimWorld (Stubs.cs), runs one layout on an empty map of a given size and seed, and draws it.
#   python run.py KEY [KEY...] [--seed N] [--size N]      -> out/<KEY>.png, a summary line printed per key
# KEY is the place's key as in PitBiomes.cs (Hotel, Fair, Dairy ...). Needs a C# compiler: on Windows the .NET
# Framework csc; elsewhere mono's mcs and mono (set SIM_CSC to override), plus System.Drawing (libgdiplus on Linux).
# See README.md.
import sys, os, re, subprocess, glob
HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.environ.get('SIM_SRC') or os.path.normpath(os.path.join(HERE, '..', '..'))          # OpenSeas/Source
DEFS = [os.path.normpath(os.path.join(SRC, '..', 'Defs')), SRC + '/staged/files/Defs', SRC + '/CesspitDive.cs']
# --mine FILE[,FILE]: compile only PitLayouts.cs, PitPlaces.cs, PitPlaces2.cs and these (paths absolute or under Source), so
# another agent's half-written PitPlaces file can't break this build. Without it: every PitPlaces*.cs in Source.
_a = sys.argv[1:]
MINE = None
if '--mine' in _a: MINE = _a[_a.index('--mine') + 1].split(',')
if MINE is None: LAYOUT_FILES = ['PitLayouts.cs', 'PitPlaces.cs'] + [os.path.basename(f) for f in glob.glob(SRC + '/PitPlaces*.cs') if os.path.basename(f) != 'PitPlaces.cs']
else: LAYOUT_FILES = ['PitLayouts.cs', 'PitPlaces.cs', 'PitPlaces2.cs'] + [m for m in MINE if os.path.basename(m) not in ('PitPlaces.cs', 'PitPlaces2.cs')]
def _src(f): return f if os.path.isabs(f) else SRC + '/' + f
_WINCSC = r'C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe'
CSC = os.environ.get('SIM_CSC') or (_WINCSC if os.path.exists(_WINCSC) else 'mcs')
RUN = [] if os.name == 'nt' else ['mono']
EXTRA = {'PitLoot': ['public static bool Items(PitPlan p, string w, int a, int b, Verse.IntVec3 c) { return false; }', 'public static bool Wreck(PitPlan p, Verse.IntVec3 c, Verse.Rot4 r) { return false; }'], 'Building_PitCinemaScreen': ['public int film = -1;', 'public void Show(int f) { film = f; }'], 'PitCinema': ['public static readonly string[] Films = new string[] { "a", "b", "c", "d", "e", "f" };']}

def consts():
    code = ''.join(open(_src(f), encoding='utf-8').read() for f in LAYOUT_FILES)
    classes = sorted(set(re.findall(r'\b(Pit[A-Z]\w+|Cesspit\w*|Building_Pit\w+)\.[A-Z]\w*', code)) - {'PitLayouts', 'PitPlan'})
    out = ['namespace OpenSeas {']
    for cl in classes:
        path = None
        for f in glob.glob(SRC + '/*.cs'):
            t = open(f, encoding='utf-8', errors='replace').read()
            if re.search(r'\bclass ' + cl + r'\b', t): path = f; break
        body = list(EXTRA.get(cl, []))
        if path:
            t = open(path, encoding='utf-8', errors='replace').read()
            m = re.search(r'\bclass ' + cl + r'\b[^{]*\{', t)
            seg = t[m.end():]
            for line in seg.split('\n'):
                s = line.strip()
                if re.match(r'(public |internal )?const (string|int|float|bool|double|long) ', s) and s.endswith(';'):
                    names = re.findall(r'(\w+)\s*=', s)
                    if any(re.search(r'\b' + n + r'\s*=', b) for n in names for b in body): continue      # a nested class's const of the same name
                    body.append(s if s.startswith(('public', 'internal')) else 'public ' + s)
        out.append(('public class %s : Verse.Building { %s }' if cl.startswith('Building_') else 'public static class %s { %s }') % (cl, '\n'.join(body)))
    out.append('}')
    open(os.path.join(HERE, 'Consts.cs'), 'w', encoding='utf-8').write('\n'.join(out))

def build():
    consts()
    srcs = [os.path.join(HERE, f) for f in ('Stubs.cs', 'Main.cs', 'Consts.cs')] + [os.path.normpath(_src(f)) for f in LAYOUT_FILES]
    r = subprocess.run([CSC, '-nologo', '-nowarn:0162,0168,0219,0414,0649,0169', '-r:System.Drawing.dll', '-r:System.Core.dll', '-out:' + os.path.join(HERE, 'sim.exe')] + srcs, capture_output=True, text=True)
    errs = [l for l in (r.stdout + r.stderr).splitlines() if 'error' in l]
    if errs: print('\n'.join(errs[:40])); sys.exit(1)

args = sys.argv[1:]; seed = '1'; size = '250'
if '--mine' in args: i = args.index('--mine'); del args[i:i + 2]
env = dict(os.environ)
if '--nofeatures' in args: args.remove('--nofeatures'); env['SIM_NOFEAT'] = '1'      # as if the layer's <features> were 0
if '--seed' in args: i = args.index('--seed'); seed = args[i + 1]; del args[i:i + 2]
if '--size' in args: i = args.index('--size'); size = args[i + 1]; del args[i:i + 2]
build()
os.makedirs(os.path.join(HERE, 'out'), exist_ok=True)
# A spring layer of the first eight (Garden, Glass, Twilight, Vents, Dark, Bone, Mirror, Unbottom) has no genstep of its
# own: it is made by the layer's plain one, OS_CesspitLayerN (PitBiome.GeneratorName). Find those from PitBiomes.cs.
BASE = {}
for m in re.finditer(r'new PitBiome\((\d+),\s*(-?\d+),\s*"(\w+)"', open(SRC + '/PitBiomes.cs', encoding='utf-8').read()):
    if int(m.group(2)) <= 0 and int(m.group(1)) <= 8: BASE[m.group(3)] = 'OS_CesspitLayer' + m.group(1)
for k in args:
    kenv = dict(env)
    if k in BASE and 'GENSTEP' not in env: kenv['GENSTEP'] = BASE[k]
    r = subprocess.run(RUN + [os.path.join(HERE, 'sim.exe'), k, seed, size, os.path.join(HERE, 'out', k + '.png')] + DEFS, capture_output=True, text=True, env=kenv)
    print(r.stdout.strip()); print('\n'.join(r.stderr.strip().splitlines()[:6]))
