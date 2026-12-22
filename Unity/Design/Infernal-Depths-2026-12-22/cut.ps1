# The Infernal Depths' scenery and creatures (owner, 22 Dec 2026). Halves each 1024 SpriteCook scenery sheet to the scale of
# the game's other scenery, cuts it by its grid, trims each piece and writes the game's copies into Assets/Resources/Look.
# The creature sheet (4 x 2) is cut the same way at full size and each beast fitted to 128 x 128 as the other animals are
# (figure fitted to 124 px, centred, feet on row 125) into Assets/Resources/Sprites/animal-13..19.
$here=Split-Path -Parent $MyInvocation.MyCommand.Path
Add-Type -AssemblyName System.Drawing
$sheets=Join-Path $here 'sheets'; $cut=Join-Path $here 'pieces-as-cut'; $look=Join-Path $here '..\..\Assets\Resources\Look'; $spr=Join-Path $here '..\..\Assets\Resources\Sprites'
New-Item -ItemType Directory -Force $cut | Out-Null
function Hard($bmp){$w=$bmp.Width;$h=$bmp.Height;$rect=New-Object System.Drawing.Rectangle 0,0,$w,$h;$bd=$bmp.LockBits($rect,'ReadWrite','Format32bppArgb');$buf=New-Object byte[] ($w*$h*4);[Runtime.InteropServices.Marshal]::Copy($bd.Scan0,$buf,0,$buf.Length)
 for($i=3;$i -lt $buf.Length;$i+=4){if($buf[$i] -lt 128){$buf[$i]=0;$buf[$i-1]=0;$buf[$i-2]=0;$buf[$i-3]=0}else{$buf[$i]=255}}
 [Runtime.InteropServices.Marshal]::Copy($buf,0,$bd.Scan0,$buf.Length);$bmp.UnlockBits($bd)}
function Box($src,$ox,$oy,$cw,$ch){$x0=$cw;$y0=$ch;$x1=-1;$y1=-1
 for($y=0;$y -lt $ch;$y++){for($x=0;$x -lt $cw;$x++){if($src.GetPixel($ox+$x,$oy+$y).A -gt 0){if($x -lt $x0){$x0=$x};if($x -gt $x1){$x1=$x};if($y -lt $y0){$y0=$y};if($y -gt $y1){$y1=$y}}}}
 return $x0,$y0,$x1,$y1}
$sets=@(@('hroot',2,3),@('hcinder',3,3),@('hbrim',0,0),@('hfen',3,3),@('hglass',2,2),@('hpeak',2,2),@('hmount',2,2))
foreach($set in $sets){$n=$set[0];$cols=$set[1];$rows=$set[2]
 $src=[System.Drawing.Bitmap]::FromFile((Join-Path $sheets "$n-1024.png"));$w=[int]($src.Width/2);$h=[int]($src.Height/2)
 $dst=New-Object System.Drawing.Bitmap $w,$h,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
 $g=[System.Drawing.Graphics]::FromImage($dst);$g.InterpolationMode='HighQualityBicubic';$g.PixelOffsetMode='HighQuality';$g.CompositingMode='SourceCopy'
 $ia=New-Object System.Drawing.Imaging.ImageAttributes;$ia.SetWrapMode('TileFlipXY')
 $g.DrawImage($src,(New-Object System.Drawing.Rectangle 0,0,$w,$h),0,0,$src.Width,$src.Height,'Pixel',$ia);$g.Dispose();$src.Dispose()
 Hard $dst;$dst.Save((Join-Path $sheets "$n.png"),[System.Drawing.Imaging.ImageFormat]::Png)
 # Cells: a plain grid, of which the first six are kept; the brimstone sheet came as two rows of two and one of three.
 $cells=@();if($cols -eq 0){$cells=@(@(0,0,256,170),@(256,0,256,170),@(0,170,256,170),@(0,340,170,172),@(170,340,170,172),@(340,340,172,172))}else{$cw=[int][math]::Floor($w/$cols);$ch=[int][math]::Floor($h/$rows);for($i=0;$i -lt [math]::Min(6,$cols*$rows);$i++){$cx=($i%$cols)*$cw;$cy=[int][math]::Floor($i/$cols)*$ch;$cells+=,@($cx,$cy,$cw,$ch)}}
 for($k=0;$k -lt $cells.Count;$k++){$ox=$cells[$k][0];$oy=$cells[$k][1];$cw=$cells[$k][2];$ch=$cells[$k][3];$x0,$y0,$x1,$y1=Box $dst $ox $oy $cw $ch;if($x1 -lt 0){continue}
  $piece=$dst.Clone((New-Object System.Drawing.Rectangle ($ox+$x0),($oy+$y0),($x1-$x0+1),($y1-$y0+1)),$dst.PixelFormat);$piece.Save((Join-Path $cut "$n-$k.png"),[System.Drawing.Imaging.ImageFormat]::Png);"$n-$k $($piece.Width)x$($piece.Height)";$piece.Dispose()}
 $dst.Dispose()}
foreach($f in Get-ChildItem $cut -Filter h*.png){Copy-Item -Force $f.FullName (Join-Path $look $f.Name)}
# Creatures: cells left to right, top row then bottom; the eighth (a second hare) is not used.
$src=New-Object System.Drawing.Bitmap (Join-Path $sheets 'creatures-1376.png');Hard $src;$cw=[int]($src.Width/4);$ch=[int]($src.Height/2)
for($k=0;$k -lt 7;$k++){$ox=($k%4)*$cw;$oy=[int][math]::Floor($k/4)*$ch;$x0,$y0,$x1,$y1=Box $src $ox $oy $cw $ch;$bw=$x1-$x0+1;$bh=$y1-$y0+1
 $s=124.0/[math]::Max($bw,$bh);$nw=[int][math]::Round($bw*$s);$nh=[int][math]::Round($bh*$s)
 $out=New-Object System.Drawing.Bitmap 128,128,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb);$g=[System.Drawing.Graphics]::FromImage($out);$g.InterpolationMode='HighQualityBicubic';$g.PixelOffsetMode='HighQuality'
 $g.DrawImage($src,(New-Object System.Drawing.Rectangle ([int]((128-$nw)/2)),(125-$nh),$nw,$nh),($ox+$x0),($oy+$y0),$bw,$bh,[System.Drawing.GraphicsUnit]::Pixel);$g.Dispose()
 $name="animal-$(13+$k).png";$out.Save((Join-Path $cut $name),[System.Drawing.Imaging.ImageFormat]::Png);Copy-Item -Force (Join-Path $cut $name) (Join-Path $spr $name);"$name from ${bw}x$bh";$out.Dispose()}
$src.Dispose()
# Review sheet on the Depths' charcoal ground.
$files=Get-ChildItem $cut -Filter *.png | Sort-Object Name;$sheet=New-Object System.Drawing.Bitmap 1500,1000;$g=[System.Drawing.Graphics]::FromImage($sheet);$g.Clear([System.Drawing.Color]::FromArgb(58,50,52));$x=4;$y=4;$rowH=0
foreach($f in $files){$im=[System.Drawing.Image]::FromFile($f.FullName);if($x+$im.Width -gt 1496){$x=4;$y+=$rowH+6;$rowH=0};$g.DrawImage($im,$x,$y,$im.Width,$im.Height);$x+=$im.Width+6;if($im.Height -gt $rowH){$rowH=$im.Height};$im.Dispose()}
$g.Dispose();$sheet.Save((Join-Path $here 'pieces-review.png'),[System.Drawing.Imaging.ImageFormat]::Png);"pieces: $($files.Count)"
