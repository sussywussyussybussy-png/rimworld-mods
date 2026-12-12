# Appends simple cesspit feature ThingDefs (OS_PitFeature_<Name>) before </Defs> in Source/staged/files/Defs/Cesspit.xml,
# and optionally sets a layer GenStep's <features> count. Edit ITEMS, LAYERS_TO_ZERO, then:
#   python make_feature_defs.py "D:/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Source/staged/files/Defs/Cesspit.xml"
# Each item: (Name, label, one-paragraph flavour description, fillPercent, passability or None, glow color "(r,g,b,0)" or None)
# The texture must exist at Source/staged/files/Textures/OpenSeas/Cesspit/Features/<Name>.png
import sys, xml.dom.minidom
ITEMS = [
    # ("Forge", "forge", "The drowned smithy's forge, ...", 0.7, None, None),
]
LAYERS_TO_ZERO = []      # e.g. ["OS_CesspitLayer9_Kitchen"]: the layout places the place's own feature itself, so no random ones
p = sys.argv[1]; t = open(p, encoding='utf-8', newline='').read()
NL = '\r\n' if '\r\n' in t else '\n'
out = []
for name, label, desc, fill, passab, glow in ITEMS:
    if '<defName>OS_PitFeature_%s</defName>' % name in t: print('exists, skipped:', name); continue
    out += ['  <ThingDef ParentName="OS_PitFeatureBase">', '    <defName>OS_PitFeature_%s</defName>' % name, '    <label>%s</label>' % label,
            '    <description>%s</description>' % desc, '    <graphicData>', '      <texPath>OpenSeas/Cesspit/Features/%s</texPath>' % name,
            '      <graphicClass>Graphic_Single</graphicClass>', '      <drawSize>(1.4,1.4)</drawSize>', '    </graphicData>', '    <fillPercent>%s</fillPercent>' % fill]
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
