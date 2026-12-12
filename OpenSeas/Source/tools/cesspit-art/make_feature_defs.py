# Appends simple cesspit feature ThingDefs (OS_PitFeature_<Name>) before </Defs> in Source/staged/files/Defs/Cesspit.xml,
# and optionally sets a layer GenStep's <features> count. Edit ITEMS, LAYERS_TO_ZERO, then:
#   python make_feature_defs.py "D:/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Source/staged/files/Defs/Cesspit.xml"
# Each item: (Name, label, one-paragraph flavour description, fillPercent, passability or None, glow color "(r,g,b,0)" or None
#             [, drawSize "(x,z)" [, size "(x,z)"]])  -- a feature bigger than one cell takes size (place it with PutBig)
# The texture must exist at Source/staged/files/Textures/OpenSeas/Cesspit/Features/<Name>.png
import sys, xml.dom.minidom
# A batch file can instead set ITEMS and LAYERS_TO_ZERO and run this with runpy.run_path(..., init_globals=...).
if 'ITEMS' not in globals(): ITEMS = [
    # ("Forge", "forge", "The drowned smithy's forge, ...", 0.7, None, None),
]
if 'LAYERS_TO_ZERO' not in globals(): LAYERS_TO_ZERO = []      # e.g. ["OS_CesspitLayer9_Kitchen"]: the layout places the place's own feature itself, so no random ones
import os
p = sys.argv[1]
if not os.path.exists(p):      # a defs file of its own (e.g. CesspitPlacesC.xml): RimWorld loads every xml under Defs
    open(p, 'w', encoding='utf-8', newline='').write('<?xml version="1.0" encoding="utf-8"?>\r\n<Defs>\r\n</Defs>\r\n')
t = open(p, encoding='utf-8', newline='').read()
NL = '\r\n' if '\r\n' in t else '\n'
out = []
for it in ITEMS:
    name, label, desc, fill, passab, glow = it[:6]
    draw = it[6] if len(it) > 6 else '(1.4,1.4)'; size = it[7] if len(it) > 7 else None
    if '<defName>OS_PitFeature_%s</defName>' % name in t: print('exists, skipped:', name); continue
    out += ['  <ThingDef ParentName="OS_PitFeatureBase">', '    <defName>OS_PitFeature_%s</defName>' % name, '    <label>%s</label>' % label,
            '    <description>%s</description>' % desc, '    <graphicData>', '      <texPath>OpenSeas/Cesspit/Features/%s</texPath>' % name,
            '      <graphicClass>Graphic_Single</graphicClass>', '      <drawSize>%s</drawSize>' % draw, '    </graphicData>', '    <fillPercent>%s</fillPercent>' % fill]
    if size: out.append('    <size>%s</size>' % size)
    if passab: out.append('    <passability>%s</passability>' % passab)
    if glow: out += ['    <comps>', '      <li Class="CompProperties_Glower">', '        <glowRadius>4</glowRadius>', '        <glowColor>%s</glowColor>' % glow, '      </li>', '    </comps>']
    out.append('  </ThingDef>')
if out:
    k = t.rindex('</Defs>'); t = t[:k] + NL.join(out) + NL + t[k:]
for g in LAYERS_TO_ZERO:
    i = t.index('<defName>%s</defName>' % g); j = t.index('<features>', i); e = t.index('</features>', j)
    t = t[:j] + '<features>0</features>' + t[e + len('</features>'):]
open(p, 'w', encoding='utf-8', newline='').write(t)
xml.dom.minidom.parse(p); print('xml ok')
