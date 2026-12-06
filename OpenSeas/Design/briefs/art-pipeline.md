# Brief: the art pipeline (procedural creature and building sprites, no image editor)

Scope: how every PNG for the 21 aquatic anomalies, their containment buildings, codex entries and icons gets made on
this machine (no image generator, no editor, no Python: PowerShell 5.1 + System.Drawing only), in a style that sits
next to vanilla Anomaly art. Everything below was RUN and LOOKED AT; the proof is in `Design\art-samples\`.

Files:

| File | What |
|---|---|
| `Source\Art\Toolkit.ps1` | the painting API (dot-source it). ~70 functions `Art-*` / `P-*` |
| `Source\Art\ArtEngine.cs` | per-pixel engine, compiled IN MEMORY by `Add-Type` when Toolkit.ps1 is dot-sourced (namespace `OsArt`). Not part of the mod DLL: `build.sh` compiles only `Source\*.cs`, never subfolders. Must stay C# 5 |
| `Source\Art\Samples.ps1` | the proof: 3 horrors (Graphic_Multi sets), 1 containment building, 1 UI icon, 20 primitive swatches. Each `Paint-*` function is a template to copy |
| `Design\art-samples\` | output of Samples.ps1 (regenerate any time: `powershell -NoProfile -ExecutionPolicy Bypass -File Source\Art\Samples.ps1`, 9 seconds) |

Look first at: `Design\art-samples\_sheet_full.png` (the three creatures, 3 facings each, full size),
`_sheet_zoom.png` (the same at in-game zoom), `_sheet_primitives.png` (every primitive), `_sheet_building.png`,
`_sheet_derived.png` (codex icon, silhouette, dessicated, menu icon), `_sheet_swimming_icon.png`.

---------------------------------------------------------------------------------------------------------------

## 0. Honest verdict

- It works and it is fast: a 256 px sprite at 3x supersampling paints in about 1 second; the whole sample set
  (9 creature sprites + 9 dessicated + 6 swimming + 6 codex files + building + icon + 20 swatches + 6 sheets) in 9 s.
- Quality: clearly above "programmer art". Put next to Devourer / Noctol / Gorehulk / Bulbfreak on one sheet the
  samples read as the same family: same near-black contour weight, same muted palette, same soft top-left
  lighting, same scale. They are NOT identical to vanilla: vanilla is flatter and simpler (a handful of big
  hand-drawn shapes); ours carry more small detail (barnacles, pores, spots, wet highlights) and look a little more
  "rendered". For horror that is acceptable, even useful, but restraint helps: fewer, bigger features read better.
- The three samples are genuinely unsettling at sprite size: a ring-toothed sucker with a crown of dead eyes, a
  screaming face inside a glass bell, a barnacled lump with bloodshot human eyes and human teeth. All stay readable
  at in-game zoom (112 px wide on the zoom sheet).
- Alpha edges are clean (checked on magenta at 4x and through a Cutout preview): no GDI+ colour fringe, because GDI+
  only ever rasterises black-and-white coverage masks; all colour is composited in premultiplied float by the engine.
- Weak spots: (1) every shape is a blob, tube, ellipse or polygon you place with numbers, so anatomy that needs
  drawing skill (hands, a believable human body, a 3/4 face) is hard; lean on eyes, teeth, mouths, faces seen
  front-on, tentacles, masses. (2) North (back) views are the dullest; accept that, vanilla's are too. (3) Composition
  is done blind: you MUST look at the PNG and iterate (3 rounds is normal). (4) Nothing was seen in the running game;
  the Cutout / Transparent behaviour on the Waylith engine is inferred from the def defaults (see 8).

---------------------------------------------------------------------------------------------------------------

## 1. Style rules extracted from vanilla Anomaly

Measured on the loose PNGs of workshop mod 3538584455 ("[CF] Anomaly Upscaled 2x": every file is exactly 2x the
native size) and the defs in `Data\Anomaly\Defs`.

| Thing | Native size (2x mod size) | drawSize | px per tile |
|---|---|---|---|
| Noctol, Sightstealer, Gorehulk, Chimera, Metalhorror, Fingerspike, Trispike | 128 (256) | 2 | 64 |
| Devourer | 128 (256) | 3.2 | 40 |
| Bulbfreak | 192 (384) | 3 | 64 |
| Dreadmeld | 256 (512) | 4 | 64 |
| Revenant | 192 (384) | 2 | 96 |
| Metalhorror larva | 64 (128) | - | - |
| HoldingPlatform (3x3 building) | 192 (384) | (3,3) | 64 |
| Codex icon and `_Silhouette` (other mods' loose files) | 128 | - | - |
| `<Name>_MenuIcon` | 128 (256) | - | - |

- Canvas is always square, the creature is centred and fills 65-85 % of it; the CENTRE OF THE CANVAS IS THE PAWN
  POSITION (the sprite is drawn centred on the cell, scaled to drawSize tiles).
- Contour: one continuous near-black line (measured RGB 2,2,2 to 12,12,13) around the whole silhouette, 3 px at
  64 px per tile = **0.047 tile**. Inner parts (jaw, limbs, eyes) get the same or a slightly thinner line.
  `Art-New -DrawSize d` derives the line weight from this rule (256 px canvas: drawSize 2 -> 6 px, 3 -> 4 px, 4 -> 3 px).
- Shading: flat fills with a soft gradient, light from the UPPER LEFT, lower-right side darker; no hard cast
  shadows; form is explained by a few darker "crease" shapes and by overlapping plates of slightly different value,
  not by texture. Almost no specular highlights.
- Palette: desaturated. Bodies are dark neutral greys (#2e3338 .. #5f6266), flesh is dusty rose (#8a5a62 ..
  #b9777d), bone / teeth are warm off-white (#ddd5bd), the only saturated accent is the red-pink inside a mouth.
  Gorehulk (cream #f3dcae with navy spines) is the one bright exception.
- Facings: `_south` = the creature faces the camera (face / mouth visible, head low in the picture, body receding
  upward); `_north` = the back (no face, usually the simplest picture); `_east` = side profile facing right.
  There is NO `_west` file anywhere in vanilla Anomaly: the game mirrors `_east`.
- Dessicated variants: the same drawing in pale greys (body ~#a8a8a8, contour kept), simplified.
- Codex icon: 128 x 128, the south sprite scaled down with a margin. `_Silhouette`: the same outline filled flat dark
  grey (~#3b3b3c) with a near-black contour and a faint grain. Both are loaded with `reportFailure = true`
  (verified in IL: `EntityCodexEntryDef` PostLoad gets `uiIconPath` and `uiIconPath + "_Silhouette"`).
- `<Name>_MenuIcon` (Revenant, fleshbeasts): a normal coloured sprite on a 128 canvas, used by
  `silhouetteGraphicData` (`Graphic_Single`).
- Holding platform: flat mid-grey steel (#7b8084), thick contour, octagonal outline with bolted corners, lighter
  inner panel, faint scratches, small rivets along seams. Chains: `HoldingPlatform_ChainsUntethered` is a
  transparent 3x3 overlay with four loose chains (drawn while the holder is empty), `..._EntityChain` is a 54 x 61
  tiling link strip, `..._ChainFastener` a 64 px shackle.

What "horrifying" means at sprite size (lessons from the samples):
1. Human parts where they do not belong beat any amount of tentacles: a HUMAN eye (white sclera, coloured iris,
   bloodshot) or HUMAN teeth read instantly at 30 px; fish eyes and fangs read as "animal".
2. Too many, mismatched, looking in different directions (`-Look` differs per eye; one half-lidded).
3. Wrong scale: one eye three times the size of the others; a mouth as wide as the head.
4. A dark body with a pale, wet, red-ringed opening is the strongest value contrast you can get; put it where the
   player looks (south sprite: lower middle).
5. Light inside a dark thing (lure, marginal lights, glowing eyes under water) reads at any zoom.

---------------------------------------------------------------------------------------------------------------

## 2. The files the game needs (exact names and sizes)

All under `Mods\OpenSeas\Textures\`; a def path has no extension and uses forward slashes. Naming follows
`briefs\anomaly-entities.md` (defNames `OS_*`, pawn art under `Things/Pawn/OS_Anomaly/<Name>/`).

| Purpose | Def field | Files | Size | Made by |
|---|---|---|---|---|
| Pawn body, 3 facings | `bodyGraphicData` (`Graphic_Multi`, `texPath` = `Things/Pawn/OS_Anomaly/<Name>/<Name>`) | `<Name>_south.png`, `<Name>_north.png`, `<Name>_east.png` | 256 (drawSize up to ~3.5), 384 (to ~5), 512 (bigger) | `Art-SaveSet` |
| West facing | same | `<Name>_west.png` ONLY if the creature is asymmetric (a lure on one side, a wound that must not flip). Otherwise omit: `Graphic_Multi.Init` sets `westFlipped` and mirrors east (verified in IL; missing north falls back to south) | same | `Art-SaveSet -West` (mirrors east for you to then repaint) |
| Variants | `alternateGraphics` (li `texPath`, optional `dessicatedTexPath`) | another full set, e.g. `<Name>_B_south.png` ... | same | call `Art-SaveSet` again with `-Name <Name>_B -Seed n` |
| Rotted corpse | `dessicatedBodyGraphicData` (`Graphic_Multi`) | `Dessicated_<Name>_south/north/east.png` | same as body | `Art-SaveSet -Dessicated` |
| Swimming (Odyssey) | `swimmingGraphicData` (`Graphic_Multi`); used when the pawn stands in water | `Swimming_<Name>_south/north/east.png` | same as body, NOT re-centred | `Art-SaveSet -Swimming -Waterline 0.6` |
| Reveal silhouette | `silhouetteGraphicData` (`Graphic_Single`) | `<Name>_MenuIcon.png` | 128 | `Art-SaveSet -MenuIcon` |
| Codex | `EntityCodexEntryDef.uiIconPath` = `UI/CodexEntries/OS_<Name>` | `OS_<Name>.png` AND `OS_<Name>_Silhouette.png` (both mandatory) | 128 x 128 | `Art-SaveSet -CodexDir d -CodexName OS_<Name>` or `Art-MakeCodex` |
| Single-facing thing (sessile entity, egg, item) | `graphicData` (`Graphic_Single`) | `<Name>.png` | 128 per tile is plenty (64 is vanilla) | `Art-New` ... `Art-Save` |
| Building 1x1 / 2x2 / 3x3 | `graphicData` (`Graphic_Single`, `drawSize (n,n)`) | `OS_<Thing>.png` | 128 / 256 / 384 (vanilla: 64 px per tile) | `Art-New -Size 384 -DrawSize 3` |
| Rotatable building | `Graphic_Multi` | `_north`, `_east`, `_south` (+ `_west` if not mirror-symmetric) | as above | `Art-SaveSet` |
| 3x3 entity holder | as building + `CompProperties_EntityHolderPlatform` | `OS_<Thing>.png` (384) and `OS_<Thing>_Empty.png` = the `untetheredGraphicTexPath` overlay, SAME canvas size as the building because it is drawn with the building's drawSize (transparent except loose chains / ropes / a floating net). The chain strip and fasteners can reuse vanilla `Things/Building/HoldingPlatform/HoldingPlatform_EntityChain_StrongOutline`, `..._ChainFastener`, `..._ChainFastener_StrongOutline` | 384 | `Paint-TidePen` in Samples.ps1 is the template |
| Build-menu icon | `uiIconPath` (optional; default = the graphic) | `OS_<Thing>_MenuIcon.png` | 64 or 128 | `Art-MakeIcon` |
| Ability / gizmo / hediff icon | `iconPath` etc. | `UI/OpenSeas/<Name>.png` (existing ability icons live in `Textures/OpenSeas/Abilities/`) | 128 | `Art-New -Size 128`, `Art-IconBack`, glyph, `Art-Save` |

Attach points (`attachPoints` in the body / dessicated graphic data: where holding-platform chains grab the pawn)
are offsets in TILES from the pawn centre. From a design pixel (px, py) on a W px canvas drawn at drawSize d:
`x = (px - W/2) / W * d`, `z = (W/2 - py) / W * d` (y down in the picture = -z). Pick 4 points on thick parts
(`PlatformRestraint0..3`). `$Art.Rail.Off(t, side, along)` gives you such pixels on a tentacle.

Shaders: `GraphicData.shaderType` defaults to `Cutout` (verified in IL: `ShaderTypeDefOf.Cutout`). Cutout discards
soft alpha, so:
- Opaque creatures (eel, choir): leave the default. Their only semi-transparent pixels are the 1 px anti-aliased edge.
- Translucent creatures (jelly) and anything with a glow halo outside the body: `<shaderType>Transparent</shaderType>`
  in the graphic data. `Art-Jelly` keeps the dome alpha at 0.7 by default so that it still shows (as an opaque dome)
  if the shader stays Cutout; glow halos (`Art-Glow` without `-Atop`) simply vanish under Cutout.
- Preview both: `Art-Sheet -Cutout` renders the sheet through an alpha-test at 0.5.

---------------------------------------------------------------------------------------------------------------

## 3. How the toolkit works

```powershell
. "$PSScriptRoot\Toolkit.ps1"           # compiles ArtEngine.cs in memory (0.4 s), defines Art-* / P-*
Art-New -Size 256 -SS 3 -DrawSize 3     # transparent canvas; -SS = supersampling (3 is right; 2 for 384+ px)
...paint back to front...
Art-Save 'D:\...\Thing.png'             # box-filter downsample, straight-alpha PNG, edge colour bled into alpha 0
```

- Coordinates are FINAL pixels (x right, y down), colours are `'#rrggbb'`, angles are degrees clockwise (0 = right,
  90 = down). The light comes from the upper left (`Art-Light x y z` changes it).
- `P-*` functions RETURN a `GraphicsPath` (a shape). `Art-*` functions PAINT and return nothing.
- The one real primitive is **`Art-Fill <paths> ...`**: GDI+ rasterises the paths into a coverage mask, the engine
  blurs that mask into a height field, derives normals, and shades it as a soft 3D form (light / shadow colour,
  optional contour, rim light, specular, mottle, inner darkening, soft cast shadow), then composites it. Every
  other `Art-*` function is a recipe made of `Art-Fill` calls. Passing several paths to ONE `Art-Fill` fuses them
  into one silhouette with one contour (that is how lobed masses and rib cages are made).
- Painter's algorithm: later calls cover earlier ones. `-Blend Behind` slips something underneath what is already
  there; `-Atop` paints only where something already is; `-Clip name` restricts to a remembered shape.
- **Named masks**: `-As body` remembers the shape just painted. Then `-Clip body` / `Art-Clip body { ... }`
  (everything inside is clipped), `Art-Scatter -In body`, `Art-Gloss -In body`, `Art-Scales -In body`,
  `Art-Net -In body`, `Art-MaskOp -In body -Grow -3 -As inner`.
- **Rails**: `Art-Tentacle` leaves its centre line in `$Art.Rail`. `$Art.Rail.Off(t, side, along)` returns the
  pixel at fraction t (0 = first point) pushed `side` px to the LEFT of travel (negative = right) and `along` px
  forward; `.At(t)` returns x, y, tx, ty, nx, ny; `.AngleDeg(t)`. Use it to put eyes, gills, spines, attach points
  on a body. Travelling right, "left" is up; travelling left, "left" is down.
- **Symmetry**: `Art-Symmetry` (axis = canvas centre, or `-X n`) makes every following fill also paint its mirror
  image; `Art-Symmetry -Off` ends it. Paint the left half of a south / north sprite, get both. Eye catch-lights and
  scatter are exempt on purpose (a mirrored highlight looks wrong).
- Seeds: `Art-New -Seed n` and every `-Seed` make results reproducible; omitted seeds count up from the canvas seed,
  so inserting a call shifts the randomness of the calls after it. Give `-Seed` to anything whose look you tuned.

### 3.1 API reference (defaults in brackets)

Canvas and helpers
- `Art-New [-Size 256] [-Width] [-Height] [-SS 3] [-Seed 1] [-DrawSize 3] [-Line]`
- `Art-Light [x -0.45] [y -0.65] [z 0.62]`, `Art-Symmetry [-X] [-Off]`
- `Art-Mix a b [t 0.5]`, `Art-Tone colour mul` (<1 darker, >1 lighter), `Art-Shift colour -Hue -Sat -Val` -> colour strings
- `Art-Clip <mask> { ... }`, `Art-Mask name`, `Art-MaskOp -In m [-As] [-Grow px] [-Blur px] [-Union m] [-Intersect m] [-Subtract m] [-Ragged a] [-RaggedScale 6]`

Shapes (return paths)
- `P-Ellipse x y rx [ry] [rot]`, `P-Blob x y rx [ry] [rot] [wobble 0.12] [lobes 5] [seed]`, `P-Poly pts`, `P-Curve pts [tension 0.5]` (smooth closed),
  `P-Line pts` (open; use with `Art-Fill -Stroke w`), `P-Arc x y rx ry start sweep [rot]`, `P-Ring x y ro ri`, `P-Almond x y rx ry [lower 0.85] [rot]`,
  `P-RoundRect x y w h [rad 2] [rot]` (x, y = CENTRE), `P-Fang x y angle len width [curve]` (base at x, y), `P-Drop x y len width [angle 90]`,
  `P-Tube pts [widths]` (tapered tube, width keys head..tail), `Art-Rail pts` (centre line object)

`Art-Fill <paths | -Mask m>`
- colour: `-Color`, `-Opacity 1`, `-Shadow c`, `-Light c` (explicit shadow / lit colours), `-LightMix 0.36`, `-ShadowMul 0.38`,
  `-Grad 0..1 -GradAngle 90 -Grad2 c` (linear blend), `-Mottle 0..0.3 -MottleScale 10` (blotches)
- form: `-Shade 0.5` (0 = flat), `-Round 6` (px the edge keeps curving: small = flat plate with a bevel, large = ball),
  `-Dome 0.35` (extra big-scale roundness), `-Bulge 1`, `-Cel n` (band the shading), `-InnerDark 0..1` (darker toward the contour)
- line: `-Outline -1` (canvas weight) `| 0 | px`, `-OutlineColor`, `-OutlineOpacity`
- light: `-Rim a -RimColor c` (cold back light), `-Spec a -SpecPower 30` (wet highlight), `-Cast a -CastDist 3 -CastBlur 3` (soft shadow onto what is below)
- edge: `-Feather px` (soft patch / glow), `-Stroke w` (stroke instead of fill), `-Ragged a -RaggedScale 6` (rotten / torn contour), `-Fresnel 0..1` (clear centre)
- compositing: `-Blend Normal|Multiply|Add|Behind|Erase`, `-Atop`, `-Clip m`, `-NoMirror`, `-As name`, `-Mode Full|Spec|Rim|Edge`

Masses and limbs
- `Art-Blob -X -Y -Rx [-Ry] [-Rot] [-Wobble] [-Lobes] [-Color] [-Outline -1] [-As] [-Style @{any Art-Fill parameter}]`
- `Art-Lobes -X -Y -R [-Count 6] [-Spread 0.6] [-LobeSize 0.5] [-Jitter] [-SquashY 1] [-Seed] [-Color] [-As] [-Style]` tumorous fused mass
- `Art-Tentacle -Points p [-Width 14,9,3] [-Color] [-Belly c -BellySide -1] [-Suckers n -SuckerSide -1 -SuckerRange 0.15,0.95 -SuckerColor]
  [-Segments n -SegmentBow 2] [-Fin h -FinSide 1 -FinRange 0.2,0.9 -FinSpines 7 -FinRag 0.35 -FinColor] [-Spec 0.25] [-As] [-Style]` eels, worms, arms; sets `$Art.Rail`
- `Art-Crease -Points p [-Width 0.5,2.5,0.5] [-Opacity 0.6] [-Clip] [-Light]` fold line (the vanilla way to show form)

Eyes, mouths, faces
- `Art-Eye -X -Y [-R 8] [-Kind Human|Fish|Slit|Goat|Compound|Blind|Glow|Hollow] [-Iris c] [-Sclera] [-Look x,y (-1..1)] [-Pupil 1] [-Angle] [-Lid 0..1 -LidColor] [-Bloodshot n] [-Glow a]`
- `Art-Mouth -X -Y [-Rx 20] [-Ry] [-Angle] [-Kind Lamprey|Maw|Human|Slit] [-Teeth 14] [-Rings 3] [-ToothLen] [-ToothColor] [-Lip c] [-Throat c] [-As]`
  (Lamprey = concentric tooth rings; give `-Rx` < `-Ry` and `-Angle` for a disc seen three-quarter on)
- `Art-TeethRing -X -Y -Rx [-Ry] [-Count 12] [-Len 8] [-Width 4] [-From 0 -To 360] [-Angle] [-Outward] [-Curve] [-Clip]`
- `Art-TeethRow -X1 -Y1 -X2 -Y2 [-Count 6] [-Height 6] [-Sag] [-Side 1|-1] [-Needle [-Curve]] [-Clip]` blunt human teeth, or needle fangs with `-Needle`
- `Art-Face -X -Y [-W 40] [-H] [-Skin c] [-Angle] [-Expression Scream|Slack|Sleep|Hollow|Smile|Back] [-Outline 0] [-Opacity 1]` a drowned human face (`Back` = back of the head with wet hair)

Surface
- `Art-Scatter -In m [-Kind Barnacle|Pore|Pustule|Spot|Bump|Sucker|Eye] [-Count 20] [-Size 3,6] [-MinDist] [-Margin] [-Color] [-Opacity] [-Seed] [-EyeKind -Iris]`
- `Art-Veins -From x,y,... [-Angle 90] [-Spread 40] [-Len 40] [-Width 1.6] [-Depth 2] [-Wiggle 0.55] [-Branch 0.22] [-Color] [-Opacity] [-Clip] [-NoAtop]` (`-Wiggle 1.4` = cracks, `0.35` = hair)
- `Art-Scales -In m [-Size 7] [-Opacity 0.4] [-Angle]`, `Art-Net -In m [-Cell 9] [-Angle 30] [-Color] [-Warp]`
- `Art-Gloss -In m [-Amount 0.6] [-Power 22] [-Round 5]` wet sheen from the form, `Art-Highlight -X -Y [-Rx 6 -Ry 2 -Angle -30 -Opacity 0.6] [-Clip]` one hand-placed streak

Jelly, light, slime
- `Art-Jelly <paths> [-Color] [-Deep c] [-Opacity 0.7] [-Round 14] [-Film 0.6] [-Spec 0.7] [-Rim c] [-As] -Inner { painted inside, clipped to the dome }`
- `Art-Glow -X -Y [-R 14] [-Ry] [-Color] [-Intensity 0.7] [-Core 0.35] [-Atop] [-Clip] [-Behind]`, `Art-Lure -Points p [-Bulb 6] [-Color] [-Stalk c] [-Glow 0.75]`
- `Art-Slime -X1 -Y1 -X2 -Y2 [-Sag 8] [-Width 2.4] [-Bead]`, `Art-Drip -At x,y,... [-Len 6,14] [-Width 3.2] [-Color] [-Angle 90]`

Flotsam and bone
- `Art-Strip -Points p [-Width 4,8,6,2] [-Kind Kelp|Cloth|Rope] [-Color] [-Ragged]`, `Art-Bone -X1 -Y1 -X2 -Y2 [-Width 5]`,
  `Art-Ribs -Spine p [-Count 6] [-Len 26] [-Curve 0.45] [-Width 3.4] [-Range 0.15,0.85] [-OneSide]`

Hard surfaces (containment buildings)
- `Art-Plate -X -Y [-W 60 -H 60 -Rad 3 -Rot] | -Path p  [-Color] [-Bevel 2.5] [-Scratches n] [-As] [-Clip]`
- `Art-Rivets -At x,y,... [-R 2.2] [-Bolt]`, `Art-Planks -X -Y -W -H [-Count 5] [-Vertical] [-Color]`, `Art-Chain -Points p [-Link 8] [-Thick 2.2]`,
  `Art-Grate -X -Y -W -H [-Count 6] [-Bar 4] [-Vertical] [-Cross] [-Clip]`, `Art-Water <paths> [-Color] [-Deep] [-Ripples 6] [-Opacity] [-As]`

Whole-sprite passes (run last, in this order)
- `Art-Outline [-Width]` contour behind everything painted so far (for shapes drawn with `-Outline 0`)
- `Art-AO [-Amount 0.35] [-Round 6]` darken toward the silhouette edge, `Art-RimLight [-Amount 0.5] [-Color '#8fc6d6']` cold light on the lower-right edge
- `Art-Grade [-Hue deg] [-Sat 1] [-Bright 1] [-Contrast 1] [-Tint c -TintAmount]`, `Art-Grain [-Amount 0.05]` (0.02 is enough)

Output and derived files
- `Art-Save path` (prints size, bbox, coverage, % semi-transparent and a WARNING when the picture touches the canvas edge)
- `Art-SaveSet -Dir d -Name n -Painter { param($facing) ... } [-Size 256] [-SS 3] [-DrawSize 3] [-Facings south,north,east] [-West] [-Dessicated]
  [-Swimming -Waterline 0.6] [-CodexDir dir [-CodexName OS_X]] [-MenuIcon] [-Seed]`
- `Art-MakeCodex -Source south.png -OutDir d -Name OS_X` (icon + `_Silhouette`), `Art-MakeSilhouette`, `Art-MakeDessicated -Source -Out [-Lift 0.12] [-Contrast 0.75]`,
  `Art-MakeSwimming -Source -Out [-Waterline 0.6] [-Wave 2] [-Ripple c] [-RippleAlpha 0.6]`, `Art-MakeIcon -Source -Out [-Size 128] [-Margin 6]`, `Art-FlipFile`
- `Art-IconBack` (the round teal backdrop of the existing Open Seas ability icons)
- `Art-Sheet -Files f1,f2,... -Out sheet.png [-Bg '#33505c'] [-Cell 256] [-Cols 3] [-Cutout]` contact sheet for LOOKING

### 3.2 Examples

A lamprey head seen three-quarter on, with eyes placed along the body:

```powershell
Art-New -Size 256 -SS 3 -DrawSize 3
$pts = 204,112, 172,82, 132,92, 104,138, 70,170, 36,158, 20,118, 32,82, 52,64      # head first
Art-Tentacle -Points $pts -Width 54,57,53,46,36,25,14,6,2 -Color '#313b41' -Belly '#9c9082' -BellySide 1 `
    -Fin 18 -FinSide -1 -FinRange 0.13,0.985 -FinSpines 16 -As body
$rail = $Art.Rail
Art-Scatter -In body -Kind Spot -Count 30 -Size 2,5.5 -Color '#0e1216'
Art-Mouth -X 215 -Y 121 -Rx 17 -Ry 29 -Angle 43 -Kind Lamprey -Teeth 16 -Lip '#7a4d57' -Throat '#8c2f3c'
foreach ($t in 0.085, 0.14, 0.19) { $p = $rail.Off($t, -12, 0); Art-Eye -X $p[0] -Y $p[1] -R 7 -Kind Fish -Iris '#e4dfc4' -Pupil 0.4 }
Art-AO; Art-RimLight -Amount 0.3; Art-Grain -Amount 0.02
Art-Save "$out\Eel_east.png"
```

A translucent dome with a face inside:

```powershell
$bell = P-Curve @(30,112, 38,64, 80,30, 128,22, 176,30, 218,64, 226,112, 210,142, 188,128, 160,148, 128,134, 96,148, 68,128, 46,142)
Art-Jelly $bell -Color '#7fb6c2' -Opacity 0.72 -Round 20 -As bell -Inner {
    Art-Face -X 128 -Y 84 -W 72 -H 94 -Skin '#cfd2ba' -Expression Scream -Outline 1.6
}
Art-Glow -X 128 -Y 131 -R 8 -Color '#bdfbe6' -Atop
```

A mass with a human eye in a puffy socket:

```powershell
Art-Lobes -X 128 -Y 122 -R 86 -Count 8 -SquashY 0.84 -Color '#414e52' -As mass -Style @{ Mottle = 0.12; Dome = 0.55 }
Art-Scatter -In mass -Kind Barnacle -Count 30 -Size 3.5,8.5 -MinDist 11
Art-Fill (P-Ellipse 116 100 32 24) -Color '#6a5a62' -Round 10 -Outline 1.6 -Clip mass
Art-Eye -X 116 -Y 100 -R 25 -Kind Human -Iris '#6d8f8a' -Look 0.3,0.2 -Bloodshot 6
Art-Mouth -X 136 -Y 176 -Rx 34 -Ry 15 -Kind Human -Teeth 14
```

A whole Graphic_Multi set with corpse, swimming, codex and menu icon:

```powershell
Art-SaveSet -Dir "$tex\Things\Pawn\OS_Anomaly\GulletEel" -Name 'GulletEel' -Size 256 -DrawSize 3 `
    -Painter { param($facing) Paint-Eel $facing } -Dessicated -Swimming -Waterline 0.62 `
    -CodexDir "$tex\UI\CodexEntries" -CodexName 'OS_GulletEel' -MenuIcon
```

---------------------------------------------------------------------------------------------------------------

## 4. Recipe: how to paint one anomaly

1. Write the creature down in ONE sentence that names its 2-3 readable features ("a black eel whose head is a ring
   of teeth, with a row of dead white eyes"). If a feature does not survive being 20 px wide, drop it.
2. Pick drawSize (body length in tiles) and canvas: 256 for drawSize <= 3.5, 384 up to 5, 512 above. The def's
   drawSize and `Art-New -DrawSize` must agree or the contour weight is wrong.
3. Copy the closest `Paint-*` from `Source\Art\Samples.ps1` into `Source\Art\Creatures\<Name>.ps1`
   (`param([string]$Tex)`; dot-source `..\Toolkit.ps1`). Write one painter function taking `$facing`.
4. Palette: choose 4 colours and keep them in variables: body (dark, desaturated), belly / secondary (paler),
   flesh accent (dusty red), bone (off-white). Derive the rest with `Art-Tone` / `Art-Mix`.
5. South first (it is also the codex icon). Order: things behind the body (far limbs, trailing tentacles) ->
   body (`-As body`) -> surface (`Art-Scatter`, `Art-Crease`, `Art-Gloss`) -> things on the body (mouth, eyes) ->
   things in front (drips, slime, lure) -> passes (`Art-AO`, `Art-RimLight`, `Art-Grain 0.02`).
6. East: the same creature in profile facing RIGHT, head on the right. North: the back, no face; reuse the body
   code and leave the face out.
7. Run it, then LOOK: `Art-Sheet` at `-Cell 256` on sea blue `#2f4d5a` and at `-Cell 112` (in-game zoom), plus
   `-Cutout` if the creature is opaque. Read the sheet PNG with the Read tool. Check: does it fill 65-85 % of the
   canvas (the `Art-Save` line prints the bbox and warns when it touches the edge)? Is the horrible part readable at
   112 px? Is anything white-ish and noisy (lower `-Mottle`, `-Spec`, `Art-Gloss -Amount`)? Do the three facings
   look like the same animal (same colours, same size)?
8. Fix and re-run. Expect 3 rounds. Typical fixes: bigger shapes, darker body, fewer scattered features, larger eyes.
9. Derived files: add `-Dessicated` (if the kind has a corpse), `-Swimming` (if it can stand in water: pick
   `-Waterline` so the recognisable part stays above), `-MenuIcon`, and the codex pair with the `OS_` name.
10. Write the output straight into `Mods\OpenSeas\Textures\...` only when the feature is implemented; until then keep
    it under `Design\`. PNGs can be replaced while the game runs, but RimWorld only reloads textures on restart.

Buildings: `Art-New -Size (128 * tiles) -SS 2 -DrawSize tiles`, a collar / base with `Art-Plate` or `Art-Planks`,
contents (`Art-Water`, `Art-Grate`), fixtures (`Art-Rivets -Bolt`, `Art-Chain`), then a little sea
(`Art-Scatter -Kind Barnacle`, `Art-Strip -Kind Kelp`). No `Art-AO` / `Art-RimLight` on buildings (they are flat).
Leave the middle of an entity holder calm and dark: the held creature is drawn on top of it.

---------------------------------------------------------------------------------------------------------------

## 5. Performance

- All per-pixel work is in `ArtEngine.cs` (C# compiled by `Add-Type`), never in PowerShell loops. A PowerShell loop
  over 256 x 256 pixels takes tens of seconds; the same loop in the engine takes milliseconds. If you need a new
  per-pixel effect, add a method to `OsArt.Canvas` (C# 5 syntax) and a one-line `Art-*` wrapper.
- `Add-Type` compiles once per PowerShell process (0.4 s). After editing `ArtEngine.cs` start a NEW process
  (`powershell -File ...`), an open session keeps the old types.
- Cost scales with supersampled area and with `-Round` (blur radius). 256 px at SS 3 = 768 x 768 work pixels: fine.
  384 px: use `-SS 2`. 512 px: `-SS 2`.
- Many shapes in ONE `Art-Fill` call (array of paths) cost one pass; a PowerShell loop calling `Art-Fill` per shape
  costs one pass each. `Art-Scatter`, `Art-TeethRing`, `Art-Scales` already batch.
- `Art-Eye` is ~8 fills: 30 scattered eyes take about a second. Fine, but do not scatter hundreds.

---------------------------------------------------------------------------------------------------------------

## 6. Pitfalls (all hit while building this)

1. **PowerShell 5.1 scoping**: inside any script block (`Art-Clip name { }`, `Art-Jelly -Inner { }`, the
   `-Painter { }`), `$arr += x` starts from an EMPTY variable instead of the outer one. Build arrays before the
   block or use `New-Object 'System.Collections.Generic.List[object]'` and `.Add(...)`. Reading outer variables is fine.
2. Untyped script-block parameters turn `-0.16` into the STRING "-0.16" (and `"-0.16" * 39` repeats the string).
   Always write `param([double]$u, [double]$v)`.
3. A value passed to a `[string]` .NET parameter from `$null` arrives as `""`. Test with `IsNullOrEmpty` in the engine.
4. `continue` / `break` inside a script block that is not itself a loop unwinds into the caller. Use `return`.
5. `P-RoundRect`, `Art-Plate`, `Art-Planks`, `Art-Grate` take the CENTRE, not the top-left corner.
6. `Art-Tentacle` widths run from the FIRST point; the first point is the head. Left / right of travel flips when the
   body runs right-to-left (see Rails above): if the belly or fin comes out on the wrong side, negate the side.
7. Anything semi-transparent (glow halo, jelly, feathered shadow outside the body) is deleted by the default Cutout
   shader. Use `-Atop` for lights on an opaque creature, or set `shaderType` Transparent.
8. The canvas centre is the pawn. Do not re-centre or auto-fit the three facings separately: they must share scale and
   pivot. `Art-MakeIcon` / `Art-MakeCodex` DO re-fit, which is right for icons only.
9. Keep 4+ px clear at the canvas edge (contour + rim). `Art-Save` warns "touches the canvas edge".
10. Do not paint a ground shadow into the sprite: the game draws the pawn shadow from the race def.
11. `-Outline` on an `-Atop` or clipped fill is clipped too (good for inner parts). A part that must stick OUT of the
    silhouette with its own contour has to be painted before the body or without `-Clip`.
12. `Art-Grain` above 0.03 and `-Mottle` above 0.15 look dirty next to vanilla. Default lit colours are deliberately
    mild (`-LightMix 0.36`); a pale, chalky look means too much `Art-Gloss` / `-Spec`.
13. Additive `Art-Glow` near the canvas edge is cut off square. Keep lights 3 radii away from the edge.
14. Text: there is no text primitive (and the Read tool cannot verify small text). Do not put lettering on sprites.
15. Compiled EXEs are not allowed here; `Add-Type` in-memory compilation is. Do not `-OutputAssembly`.
16. Do not copy or trace vanilla PNGs into the mod; they are a style reference only. Vanilla textures may be
    REFERENCED by path from our defs (chains, fasteners).

---------------------------------------------------------------------------------------------------------------

## 7. What is in Design\art-samples

- `Things\Pawn\GulletEel\` : `GulletEel_south/north/east.png` (256, drawSize 3, opaque), `Dessicated_*`, `Swimming_*`, `GulletEel_MenuIcon.png`
- `Things\Pawn\DrownedBell\` : translucent jelly with a human face (needs Transparent), `Swimming_*`, menu icon
- `Things\Pawn\BarnacleChoir\` : barnacled mass with human eyes and teeth, `Dessicated_*`, menu icon
- `UI\CodexEntries\` : `<Name>.png` + `<Name>_Silhouette.png` for the three (128)
- `Things\Building\TidePen\TidePen.png` (384, a 3x3 flooded holding tank with bars) + `TidePen_MenuIcon.png` (64)
- `UI\Icons\SampleLureIcon.png` (128, ability-icon style)
- `primitives\01..20_*.png` and `_sheet_primitives.png`, row by row: blob + lobes(cel) | tentacle (suckers, belly /
  segments, fin) | eyes Human, Fish, Slit, Goat | eyes Compound, Blind, lidded Human, Glow, Hollow | mouths Lamprey,
  Maw, Human, Slit || teeth ring-outward, blunt row, needle row | faces Scream, Slack, Sleep, Hollow, Smile | scatter
  Barnacle, Pore, Pustule, Spot | scatter Bump, Sucker, Eye | veins, cracks on a plate || scales, net | jelly with
  organs | glow + lure | gloss, highlight, slime, drips | strips Kelp, Cloth, Rope || bone, ribs | symmetry | plate
  + bolts, planks | water + grate + chain | ragged edge, mottle + grade
- These are SAMPLES to prove the toolkit, not designs for the 21 anomalies. Reuse the code freely.

## 8. Open questions

- Not seen in the running game (the game must not be launched from this workflow). Assumed from def defaults:
  Cutout for pawn bodies, `Transparent` available as a `shaderType` for `bodyGraphicData`. On the Waylith engine the
  exact alpha-test threshold and whether Transparent pawn graphics sort correctly against water / other pawns are
  unverified. First in-game test: the Drowned Bell with `<shaderType>Transparent</shaderType>`.
- How vanilla's own `Swimming_*` sprites look (they are inside the asset bundles, no loose copy on this machine).
  `Art-MakeSwimming` imitates a workshop mod's (3472275628) convention: upper part + pale ripple disc.
- Whether the RimWorld: Waves mod draws its own waterline effect over swimmers (then the ripple disc should be
  turned off: `-RippleAlpha 0`).
- Mask textures (`_m` / `_northm` for `CutoutComplex` two-colour tinting) are not produced by the toolkit; not
  needed unless a def wants player-tintable parts.
