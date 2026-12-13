# The acacias stand close on their sheet: joined over 2 pixels only, or two of them are cut as one.
# Third batch of the new look's art (owner's play report, 13 Dec 2026: "mangrove and grassland dont match the same aesthetic",
# "savanah does not match the new aesthetic"): cuts the two sheets in 'sheets' into pieces by connected shape and writes the
# game's copies, exactly as cut, into Unity/Assets/Resources/Look as savanna-0..5 and mangrove-0..5.
$here=Split-Path -Parent $MyInvocation.MyCommand.Path
. (Join-Path $here '..\slice.ps1')
$sheets=Join-Path $here 'sheets'; $cut=Join-Path $here 'pieces-as-cut'; $look=Join-Path $here '..\..\..\Assets\Resources\Look'
foreach($pair in @(@('savanna','savanna-',2),@('mangrove','mangrove-'))){[void][Slicer]::Run((Join-Path $sheets ($pair[0]+'.png')),(Join-Path $cut $pair[1]),$(if($pair.Count -gt 2){$pair[2]}else{6}),300)}
foreach($f in Get-ChildItem $cut -Filter *.png){Copy-Item -Force $f.FullName (Join-Path $look $f.Name)}
Get-ChildItem $cut -Filter *.png | ForEach-Object { Add-Type -AssemblyName System.Drawing; $i=[System.Drawing.Image]::FromFile($_.FullName); "$($_.Name) $($i.Width)x$($i.Height)"; $i.Dispose() }
