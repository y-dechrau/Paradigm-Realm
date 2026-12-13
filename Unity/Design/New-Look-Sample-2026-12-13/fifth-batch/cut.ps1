# Fifth batch of the new look's art (owner, 13 Dec 2026: "wasteland and dead trees not inkeeping with new art style"): cuts the
# sheet in 'sheets' into pieces by connected shape and writes the game's copies, exactly as cut, into Unity/Assets/Resources/Look.
$here=Split-Path -Parent $MyInvocation.MyCommand.Path
. (Join-Path $here '..\slice.ps1')
$sheets=Join-Path $here 'sheets'; $cut=Join-Path $here 'pieces-as-cut'; $look=Join-Path $here '..\..\..\Assets\Resources\Look'
$n=[Slicer]::Run((Join-Path $sheets 'wasteland.png'),(Join-Path $cut 'waste-'),6,300);"wasteland: $n"
foreach($f in Get-ChildItem $cut -Filter *.png){Copy-Item -Force $f.FullName (Join-Path $look $f.Name)}
Add-Type -AssemblyName System.Drawing
Get-ChildItem $cut -Filter *.png | ForEach-Object { $i=[System.Drawing.Image]::FromFile($_.FullName); "$($_.Name) $($i.Width)x$($i.Height)"; $i.Dispose() }
