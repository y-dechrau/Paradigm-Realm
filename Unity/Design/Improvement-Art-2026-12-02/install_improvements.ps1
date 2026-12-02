# Installs the front-facing improvement art (owner request, 2 Dec 2026). Run: powershell -File install_improvements.ps1
# Each pick in SpriteCook/candidates is cropped to its opaque pixels and saved over Assets/Resources/Sprites/<slot>.png.
# Existing .meta files stay as they are; new slots get one. The pictures they replace are kept in originals/.
$here=$PSScriptRoot;$sprites=Join-Path $here "..\..\Assets\Resources\Sprites"
Add-Type -AssemblyName System.Drawing
$picks=[ordered]@{"improve-mine"="mine-b";"improve-fort"="fort-b";"improve-camp-timber"="timber-b";"improve-camp-stone"="stone-b"}
foreach($slot in $picks.Keys){
 $b=New-Object Drawing.Bitmap (Join-Path $here ("SpriteCook\candidates\"+$picks[$slot]+".png"))
 $x0=$b.Width;$y0=$b.Height;$x1=-1;$y1=-1
 for($y=0;$y -lt $b.Height;$y++){for($x=0;$x -lt $b.Width;$x++){if($b.GetPixel($x,$y).A -gt 24){if($x -lt $x0){$x0=$x};if($x -gt $x1){$x1=$x};if($y -lt $y0){$y0=$y};if($y -gt $y1){$y1=$y}}}}
 $c=$b.Clone((New-Object Drawing.Rectangle $x0,$y0,($x1-$x0+1),($y1-$y0+1)),[Drawing.Imaging.PixelFormat]::Format32bppArgb);$b.Dispose()
 $c.Save((Join-Path $sprites "$slot.png"),[Drawing.Imaging.ImageFormat]::Png);"$slot $($c.Width)x$($c.Height)";$c.Dispose()
 # A new slot gets a .meta made from the mine's, with its own guid.
 $meta=Join-Path $sprites "$slot.png.meta";if(-not (Test-Path $meta)){$m=[IO.File]::ReadAllText((Join-Path $sprites "improve-mine.png.meta")) -replace "guid: [0-9a-f]{32}",("guid: "+[guid]::NewGuid().ToString("N"));[IO.File]::WriteAllText($meta,$m)}}
