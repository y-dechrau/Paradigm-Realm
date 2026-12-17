# The separate buildings that stand on a hill (owner, 17 Dec 2026): cuts the five sheets (4 across, 2 down) by connected shape
# into Assets/Resources/Look/build-<age>-0..7. 0-3 houses, 4 a larger house, 5-6 lesser civic buildings, 7 the great building.
# modern.png is modern-raw.png (drawn full size; pixel mode returned it too small) scaled to 500.
$here=Split-Path -Parent $MyInvocation.MyCommand.Path; $d=Join-Path $here 'sheets'; $look=(Resolve-Path (Join-Path $here '..\..\Assets\Resources\Look')).Path
. (Join-Path $here '..\New-Look-Sample-2026-12-13\slice.ps1')
foreach($k in 'dawn','classic','medieval','industrial','modern'){
 $tmp=Join-Path $here '_b-'; $n=0
 foreach($join in 4,3,2,6,8){Get-ChildItem $here -Filter '_b-*.png' | Remove-Item; $n=[Slicer]::Run("$d\$k.png",$tmp,$join,300); if($n -eq 8){break}}
 if($n -ne 8){throw "$k cut into $n pieces, expected 8"}
 $said=$k; for($i=0;$i -lt 8;$i++){Move-Item -Force "$tmp$i.png" "$look\build-$k-$i.png"; $q=[System.Drawing.Image]::FromFile("$look\build-$k-$i.png"); $said+=" $($q.Width)x$($q.Height)"; $q.Dispose()}; $said}
