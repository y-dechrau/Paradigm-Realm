# Cuts the four SpriteCook sheets (4 x 2 icons each) into 128 x 128 icons named by building id.
param($sheets,$out)
Add-Type -AssemblyName System.Drawing
$ids=@(@(7,8,9,30,31,32,33,34),@(35,36,37,38,39,40,41,42),@(43,44,45,46,47,60,61,62),@(63,64,70,71,72,65,66,0))
for($s=0;$s -lt 4;$s++){
 $bmp=New-Object System.Drawing.Bitmap (Join-Path $sheets ("sheet"+($s+1)+".png"))
 $rect=New-Object System.Drawing.Rectangle 0,0,$bmp.Width,$bmp.Height
 $data=$bmp.LockBits($rect,'ReadOnly','Format32bppArgb');$bytes=New-Object byte[] ($data.Stride*$bmp.Height)
 [System.Runtime.InteropServices.Marshal]::Copy($data.Scan0,$bytes,0,$bytes.Length);$stride=$data.Stride;$bmp.UnlockBits($data)
 $cw=[int]($bmp.Width/4);$ch=[int]($bmp.Height/2)
 for($k=0;$k -lt 8;$k++){ $id=$ids[$s][$k]; if($id -eq 0){continue}
  $x0=($k%4)*$cw;$y0=[int][math]::Floor($k/4)*$ch;$minX=99999;$minY=99999;$maxX=-1;$maxY=-1
  for($y=$y0;$y -lt $y0+$ch;$y+=2){$row=$y*$stride;for($x=$x0;$x -lt $x0+$cw;$x+=2){if($bytes[$row+$x*4+3] -gt 40){if($x -lt $minX){$minX=$x};if($x -gt $maxX){$maxX=$x};if($y -lt $minY){$minY=$y};if($y -gt $maxY){$maxY=$y}}}}
  $w=$maxX-$minX+2;$h=$maxY-$minY+2;$scale=[math]::Min(120.0/$w,120.0/$h);$dw=$w*$scale;$dh=$h*$scale
  $o=New-Object System.Drawing.Bitmap 128,128,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $g=[System.Drawing.Graphics]::FromImage($o);$g.InterpolationMode='HighQualityBicubic';$g.PixelOffsetMode='HighQuality'
  $g.DrawImage($bmp,(New-Object System.Drawing.RectangleF ((128-$dw)/2),((128-$dh)/2),$dw,$dh),(New-Object System.Drawing.RectangleF $minX,$minY,$w,$h),'Pixel')
  $g.Dispose();$o.Save((Join-Path $out ("icon-"+$id+".png")));$o.Dispose();"icon-$id  $w x $h" }
 $bmp.Dispose() }
