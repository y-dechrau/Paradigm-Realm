# The fantasy world's eight creatures (owner, 22 Dec 2026). Cuts the SpriteCook sheet (4 x 2) by its grid, makes the edge hard,
# and fits each beast to 128 x 128 as the other animals are (figure fitted to 124 px, centred, feet on row 125) into
# Assets/Resources/Sprites/animal-20..27.
$here=Split-Path -Parent $MyInvocation.MyCommand.Path
Add-Type -AssemblyName System.Drawing
$sheets=Join-Path $here 'sheets'; $cut=Join-Path $here 'pieces-as-cut'; $spr=Join-Path $here '..\..\Assets\Resources\Sprites'
function Hard($bmp){$w=$bmp.Width;$h=$bmp.Height;$rect=New-Object System.Drawing.Rectangle 0,0,$w,$h;$bd=$bmp.LockBits($rect,'ReadWrite','Format32bppArgb');$buf=New-Object byte[] ($w*$h*4);[Runtime.InteropServices.Marshal]::Copy($bd.Scan0,$buf,0,$buf.Length)
 for($i=3;$i -lt $buf.Length;$i+=4){if($buf[$i] -lt 128){$buf[$i]=0;$buf[$i-1]=0;$buf[$i-2]=0;$buf[$i-3]=0}else{$buf[$i]=255}}
 [Runtime.InteropServices.Marshal]::Copy($buf,0,$bd.Scan0,$buf.Length);$bmp.UnlockBits($bd)}
function Box($src,$ox,$oy,$cw,$ch){$x0=$cw;$y0=$ch;$x1=-1;$y1=-1
 for($y=0;$y -lt $ch;$y++){for($x=0;$x -lt $cw;$x++){if($src.GetPixel($ox+$x,$oy+$y).A -gt 0){if($x -lt $x0){$x0=$x};if($x -gt $x1){$x1=$x};if($y -lt $y0){$y0=$y};if($y -gt $y1){$y1=$y}}}}
 return $x0,$y0,$x1,$y1}
$src=New-Object System.Drawing.Bitmap (Join-Path $sheets 'creatures-1376.png');Hard $src;$cw=[int]($src.Width/4);$ch=[int]($src.Height/2)
for($k=0;$k -lt 8;$k++){$ox=($k%4)*$cw;$oy=[int][math]::Floor($k/4)*$ch;$x0,$y0,$x1,$y1=Box $src $ox $oy $cw $ch;$bw=$x1-$x0+1;$bh=$y1-$y0+1
 $s=124.0/[math]::Max($bw,$bh);$nw=[int][math]::Round($bw*$s);$nh=[int][math]::Round($bh*$s)
 $out=New-Object System.Drawing.Bitmap 128,128,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb);$g=[System.Drawing.Graphics]::FromImage($out);$g.InterpolationMode='HighQualityBicubic';$g.PixelOffsetMode='HighQuality'
 $g.DrawImage($src,(New-Object System.Drawing.Rectangle ([int]((128-$nw)/2)),(125-$nh),$nw,$nh),($ox+$x0),($oy+$y0),$bw,$bh,[System.Drawing.GraphicsUnit]::Pixel);$g.Dispose()
 $name="animal-$(20+$k).png";$out.Save((Join-Path $cut $name),[System.Drawing.Imaging.ImageFormat]::Png);Copy-Item -Force (Join-Path $cut $name) (Join-Path $spr $name);"$name from ${bw}x$bh";$out.Dispose()}
$src.Dispose()
$files=Get-ChildItem $cut -Filter *.png | Sort-Object Name;$sheet=New-Object System.Drawing.Bitmap 1080,140;$g=[System.Drawing.Graphics]::FromImage($sheet);$g.Clear([System.Drawing.Color]::FromArgb(96,120,96));$x=4
foreach($f in $files){$im=[System.Drawing.Image]::FromFile($f.FullName);$g.DrawImage($im,$x,6,128,128);$x+=134;$im.Dispose()}
$g.Dispose();$sheet.Save((Join-Path $here 'pieces-review.png'),[System.Drawing.Imaging.ImageFormat]::Png)
