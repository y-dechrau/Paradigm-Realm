# Puts the twelve gateway pictures into each *-source.html and writes veil.html, space.html and liquid.html, which need nothing else.
cd "$(dirname "$0")"; R=../../Assets/Resources/Gates; J="{"; for n in 1 2 3 4 5 6 7 8 9 10 11 12; do J="$J$n:\"data:image/png;base64,$(base64 -w0 $R/gate-$(printf %02d $n)-active.png)\","; done; J="$J}"
printf '%s' "$J" > .art; printf 'data:image/png;base64,%s' "$(base64 -w0 grass.png)" > .grass
for P in veil space liquid; do P=$P perl -e 'local $/;open F,"<$ENV{P}-source.html";$h=<F>;open A,"<.art";$a=<A>;open G,"<.grass";$g=<G>;$i=index($h,"/*ART*/{}");substr($h,$i,9)=$a;$i=index($h,"/*GRASS*/");substr($h,$i,9)=$g;open O,">$ENV{P}.html";print O $h;'; done; rm -f .art .grass; ls -la veil.html space.html liquid.html
