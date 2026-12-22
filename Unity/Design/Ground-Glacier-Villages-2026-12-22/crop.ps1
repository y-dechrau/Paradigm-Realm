# Glacier pictures (owner, 22 Dec 2026): crops each SpriteCook picture to its content, brings it to 256 pixels wide, makes every
# pixel solid or clear as the other Look pictures are, and writes the game's copies into Unity/Assets/Resources/Look.
$here=Split-Path -Parent $MyInvocation.MyCommand.Path; Add-Type -AssemblyName System.Drawing
$look=Join-Path $here '..\..\Assets\Resources\Look'; $n=0
foreach($f in 'glacier-a','glacier-b'){
 $src=New-Object System.Drawing.Bitmap (Join-Path $here "as-made\$f.png")
 $r=New-Object System.Drawing.Rectangle 0,0,$src.Width,$src.Height
 $d=$src.LockBits($r,[System.Drawing.Imaging.ImageLockMode]::ReadOnly,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
 $b=New-Object byte[] ($d.Stride*$src.Height);[System.Runtime.InteropServices.Marshal]::Copy($d.Scan0,$b,0,$b.Length);$src.UnlockBits($d)
 $x0=$src.Width;$y0=$src.Height;$x1=0;$y1=0
 for($y=0;$y -lt $src.Height;$y++){$o=$y*$d.Stride;for($x=0;$x -lt $src.Width;$x++){if($b[$o+$x*4+3] -ge 128){if($x -lt $x0){$x0=$x};if($x -gt $x1){$x1=$x};if($y -lt $y0){$y0=$y};if($y -gt $y1){$y1=$y}}}}
 $w=$x1-$x0+1;$h=$y1-$y0+1;$tw=256;$th=[int]($h*$tw/$w)
 $dst=New-Object System.Drawing.Bitmap $tw,$th,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb);$g=[System.Drawing.Graphics]::FromImage($dst)
 $g.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic;$g.DrawImage($src,(New-Object System.Drawing.Rectangle 0,0,$tw,$th),$x0,$y0,$w,$h,[System.Drawing.GraphicsUnit]::Pixel);$g.Dispose()
 for($y=0;$y -lt $th;$y++){for($x=0;$x -lt $tw;$x++){$c=$dst.GetPixel($x,$y);if($c.A -ge 128){$dst.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(255,$c.R,$c.G,$c.B))}else{$dst.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(0,0,0,0))}}}
 $dst.Save((Join-Path $look "glacier-$n.png"),[System.Drawing.Imaging.ImageFormat]::Png);"glacier-$n ${tw}x$th";$dst.Dispose();$src.Dispose();$n++}
