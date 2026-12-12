#!/bin/sh
# A real compile of OpenSeas for a cloud session with no game installed (Linux, mono's mcs, C# 5): against the
# RimWorld 1.7 reference assemblies (NuGet Krafs.Rimworld.Ref), the .NET 10 reference pack and Harmony. It only
# checks that the code compiles; the DLL it writes is thrown away (build.sh makes the real one on Windows).
# Usage: sh cloud-build.sh    (prints errors only; "Compilation succeeded" at the end when clean)
REF="${REF:-/tmp/os-ref}"
mkdir -p "$REF"
get() {     # package version folder
    if [ ! -d "$REF/$3" ]; then
        curl -sSL -o "$REF/$3.nupkg" "https://api.nuget.org/v3-flatcontainer/$1/$2/$1.$2.nupkg" && mkdir -p "$REF/$3" && (cd "$REF/$3" && unzip -qo "../$3.nupkg")
    fi
}
get krafs.rimworld.ref 1.7.5028 rw
get microsoft.netcore.app.ref 10.0.15 nc
get lib.harmony 2.4.1 h
R=""
for f in "$REF"/nc/ref/net10.0/*.dll; do R="$R -r:$f"; done
for a in Assembly-CSharp UnityStubs Waylith; do [ -f "$REF/rw/ref/net10.0/$a.dll" ] && R="$R -r:$REF/rw/ref/net10.0/$a.dll"; done
cd "$(dirname "$0")"
mcs -nostdlib -noconfig -langversion:5 -target:library -nowarn:1701,1702,0618,0414,0169,0649,0219,0108,0114,0162,0168,0067,0472 \
    -out:"${OUT:-$REF/OpenSeas-check.dll}" $R -r:"$REF/h/lib/net8.0/0Harmony.dll" *.cs 2>&1 | grep -v "warning CS"
