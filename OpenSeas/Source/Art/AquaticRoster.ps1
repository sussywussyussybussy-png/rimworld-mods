param([string]$ModRoot = (Resolve-Path "$PSScriptRoot/../..").Path, [string]$ToolkitRoot = $PSScriptRoot, [string]$Samples = "$ModRoot/Design/art-samples")
. "$ToolkitRoot/Toolkit.ps1"
$ErrorActionPreference = 'Stop'
$root = "$ModRoot/Aquatic/Textures/OpenSeas/Tides"
$portraits = "$root/Codex"
$names = 'Underfoot','MarrowChoir','NinthBell','GoodNeighbour','Shipmates','ExtraHand','Heralds','Hail','Gorge','Hammerjaw','Table','Slick','Nacre','Log','PatientGuest','Again','Swallow','Sounding','Crew','Witnessed'
$groups = [ordered]@{Littoral=@('Underfoot','GoodNeighbour','Shipmates','ExtraHand','Heralds','Hail'); Feeding=@('Hammerjaw','Table','Slick','Nacre','Log','PatientGuest'); Abyss=@('Again','Swallow','Sounding','Crew','Witnessed')}
New-Item -ItemType Directory -Force $root | Out-Null
Art-New -Size 256 -SS 1 -Seed 7 -DrawSize 2
foreach($group in $groups.Keys) {
    $sheet = [Drawing.Bitmap]::FromFile("$ModRoot/Design/TideAtlases/$group.png")
    try {
        if ($sheet.GetPixel(0,0).A -ne 0) { throw "Atlas is not transparent: $group" }
        $cellW=[int]($sheet.Width/3); $cellH=[int]($sheet.Height/2)
        for ($i=0; $i -lt 6; $i++) {
            $key=$groups[$group][$i]
            $box=New-Object Drawing.Rectangle (($i%3)*$cellW),([int][Math]::Floor($i/3)*$cellH),$cellW,$cellH
            $sprite=$sheet.Clone($box,[Drawing.Imaging.PixelFormat]::Format32bppArgb)
            try { $sprite.Save("$root/$key.png",[Drawing.Imaging.ImageFormat]::Png) } finally { $sprite.Dispose() }
        }
    } finally { $sheet.Dispose() }
}
$proof = @{MarrowChoir='BarnacleChoir';NinthBell='DrownedBell';Gorge='GulletEel'}
foreach ($n in $proof.Keys) {
    $old=$proof[$n]; $dir="$Samples/Things/Pawn/$old"
    New-Item -Type Directory -Force "$root/$n" | Out-Null
    Copy-Item "$dir/${old}_south.png" "$root/$n.png"
    foreach($face in 'south','north','east') {
        Copy-Item "$dir/${old}_$face.png" "$root/$n/Body_$face.png"
        if(Test-Path "$dir/Swimming_${old}_$face.png"){ Copy-Item "$dir/Swimming_${old}_$face.png" "$root/$n/Swimming_$face.png" }
    }
}
$files = foreach($n in $names) {
    Art-MakeCodex -Source "$root/$n.png" -OutDir $portraits -Name $n
    "$root/$n.png"
}


Copy-Item "$Samples/Things/Building/TidePen/TidePen.png" "$root/Vault.png"
foreach($name in 'BellFrame','Feeder','BlackBasin','LedgerDesk','ParleyRail','ColdCradle') {
    Art-New -Size 256 -SS 2 -Seed 55 -DrawSize 2
    Art-Planks -X 128 -Y 140 -W 176 -H 128 -Count 5 -Color '#695b4d'
    switch($name) {
        BellFrame {Art-Plate -X 62 -Y 124 -W 15 -H 134 -Color '#697171'; Art-Plate -X 191 -Y 124 -W 15 -H 134; Art-Plate -X 127 -Y 57 -W 148 -H 15; Art-Fill (P-Curve @(91,151,100,124,105,85,126,73,149,84,157,123,168,151,131,158)) -Color '#a08761' -Round 10 -Outline 4; Art-Blob -X 129 -Y 156 -Rx 8 -Ry 10 -Color '#6c6558'}
        Feeder {Art-Water (P-RoundRect 125 137 141 83 10); Art-Fill (P-Almond 131 134 36 12) -Color '#a6aa9c' -Outline 2.4; Art-Eye -X 153 -Y 131 -R 4 -Kind Fish; Art-Grate -X 94 -Y 137 -W 60 -H 88 -Count 3 -Bar 5}
        BlackBasin {Art-Plate -X 127 -Y 135 -W 150 -H 104 -Color '#383f46' -Bevel 7;Art-Water (P-Ellipse 125 134 59 38) -Deep '#111921' -Color '#26343d' -Ripples 2; Art-Chain -Points 57,98,93,110,106,143}
        LedgerDesk {Art-Plate -X 124 -Y 135 -W 112 -H 80 -Rot -6 -Color '#b2a692'; foreach($i in 0..4){Art-Fill (P-Line @(81,(115+$i*9),148,(109+$i*9))) -Color '#52504c' -Stroke 2}; Art-Bone 142 161 179 89 4}
        ParleyRail {Art-Plate -X 63 -Y 139 -W 14 -H 111;Art-Plate -X 191 -Y 139 -W 14 -H 111;Art-Chain -Points 63,93,124,129,191,93 -Link 11 -Thick 4;Art-Plate -X 131 -Y 152 -W 53 -H 39 -Color '#8c735a' -Rot -11}
        ColdCradle {Art-Plate -X 127 -Y 138 -W 146 -H 106 -Bevel 6;Art-Water (P-RoundRect 127 137 119 79 7) -Color '#9baeb3';Art-Grate -X 127 -Y 137 -W 123 -H 83 -Count 4 -Bar 7;Art-Rivets -At 64,96,189,96,64,180,189,180 -R 5 -Bolt}
    }
    Art-Grain -Amount 0.02; Art-Save "$root/$name.png" -Quiet
}
$preview = "$ModRoot/Design/Aquatic-roster.png"
New-Item -Force -ItemType Directory "$ModRoot/Design" | Out-Null
Art-Sheet -Files $files -Out $preview -Cell 144 -Cols 7 -Bg '#304c58'
