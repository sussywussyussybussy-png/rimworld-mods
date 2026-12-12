#!/bin/sh
# usage: rsweep2.sh SIMDIR OUTFILE LISTFILE [size seed]
cd "$1" || exit 1
: > "$2"
for k in $(cat "$3"); do
  r=$(timeout 400 python run.py $k --size ${4:-160} --seed ${5:-5} 2>&1 | grep -o "connectCut=[0-9]*\|SHUT IN: [0-9]* cells.\{0,50\}\|rror.\{0,80\}" | tr '\n' ' ')
  echo "$k $r" >> "$2"
done
echo DONE >> "$2"
