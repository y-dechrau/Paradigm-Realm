# Volcano pictures (owner, 22 Dec 2026): crops each SpriteCook picture to its content, makes every pixel solid or clear as the
# other Look pictures are, and writes the game's copies into Unity/Assets/Resources/Look as volcano-0, volcano-1.
$here=Split-Path -Parent $MyInvocation.MyCommand.Path; Add-Type -AssemblyName System.Drawing
$look=Join-Path $here '..\..\Assets\Resources\Look'; $n=0
foreach($f in 'volcano-a','volcano-b'){
 $src=New-Object System.Drawing.Bitmap (Join-Path $here "as-made\$f.png")
 $x0=$src.Width;$y0=$src.Height;$x1=0;$y1=0
 for($y=0;$y -lt $src.Height;$y++){for($x=0;$x -lt $src.Width;$x++){if($src.GetPixel($x,$y).A -ge 128){if($x -lt $x0){$x0=$x};if($x -gt $x1){$x1=$x};if($y -lt $y0){$y0=$y};if($y -gt $y1){$y1=$y}}}}
 $w=$x1-$x0+1;$h=$y1-$y0+1;$dst=New-Object System.Drawing.Bitmap $w,$h,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
 for($y=0;$y -lt $h;$y++){for($x=0;$x -lt $w;$x++){$c=$src.GetPixel($x+$x0,$y+$y0);if($c.A -ge 128){$dst.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(255,$c.R,$c.G,$c.B))}}}
 # the crater: the middle of the brightest orange in the top third
 $sx=0;$sy=0;$k=0;for($y=0;$y -lt [int]($h/3);$y++){for($x=0;$x -lt $w;$x++){$c=$dst.GetPixel($x,$y);if($c.A -gt 0 -and $c.R -gt 200 -and $c.G -gt 90 -and $c.B -lt 90){$sx+=$x;$sy+=$y;$k++}}}
 $dst.Save((Join-Path $look "volcano-$n.png"),[System.Drawing.Imaging.ImageFormat]::Png)
 "volcano-$n ${w}x$h crater $([math]::Round($sx/$k/$w,3)) $([math]::Round($sy/$k/$h,3))"; $dst.Dispose();$src.Dispose();$n++}
