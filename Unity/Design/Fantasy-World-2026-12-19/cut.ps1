# The fantasy world's scenery (owner, 19 Dec 2026). Halves each 1024 SpriteCook sheet to the scale of the game's other
# scenery, cuts it into pieces by connected shape and writes the game's copies, exactly as cut, into Assets/Resources/Look.
$here=Split-Path -Parent $MyInvocation.MyCommand.Path
. (Join-Path $here '..\New-Look-Sample-2026-12-13\slice.ps1')
Add-Type -AssemblyName System.Drawing
$sheets=Join-Path $here 'sheets'; $cut=Join-Path $here 'pieces-as-cut'; $look=Join-Path $here '..\..\Assets\Resources\Look'
New-Item -ItemType Directory -Force $cut | Out-Null
$sets=@(@('fbell',6),@('fpara',6),@('flace',6),@('fglass',6),@('ffrost',6),@('fmire',6),@('fstilt',6),@('ffan',6),@('fheath',6),@('fdune',6),@('fmesa',6),@('fshard',6),@('fpeak',4),@('fmount',4),@('ftree',12))
foreach($set in $sets){$n=$set[0]
 $src=[System.Drawing.Bitmap]::FromFile((Join-Path $sheets "$n-1024.png"));$w=[int]($src.Width/2);$h=[int]($src.Height/2)
 $dst=New-Object System.Drawing.Bitmap $w,$h,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
 $g=[System.Drawing.Graphics]::FromImage($dst);$g.InterpolationMode='HighQualityBicubic';$g.PixelOffsetMode='HighQuality';$g.CompositingMode='SourceCopy'
 $ia=New-Object System.Drawing.Imaging.ImageAttributes;$ia.SetWrapMode('TileFlipXY')
 $g.DrawImage($src,(New-Object System.Drawing.Rectangle 0,0,$w,$h),0,0,$src.Width,$src.Height,'Pixel',$ia);$g.Dispose();$src.Dispose()
 # Hard edge, as the other pictures have: a pixel is there or it is not.
 $rect=New-Object System.Drawing.Rectangle 0,0,$w,$h;$bd=$dst.LockBits($rect,'ReadWrite','Format32bppArgb');$buf=New-Object byte[] ($w*$h*4);[Runtime.InteropServices.Marshal]::Copy($bd.Scan0,$buf,0,$buf.Length)
 for($i=3;$i -lt $buf.Length;$i+=4){if($buf[$i] -lt 128){$buf[$i]=0;$buf[$i-1]=0;$buf[$i-2]=0;$buf[$i-3]=0}else{$buf[$i]=255}}
 [Runtime.InteropServices.Marshal]::Copy($buf,0,$bd.Scan0,$buf.Length);$dst.UnlockBits($bd)
 $dst.Save((Join-Path $sheets "$n.png"),[System.Drawing.Imaging.ImageFormat]::Png);$dst.Dispose()
 $k=[Slicer]::Run((Join-Path $sheets "$n.png"),(Join-Path $cut "$n-"),$set[1],300);"$n : $k"}
Get-ChildItem $cut -Filter *.png | ForEach-Object { $i=[System.Drawing.Image]::FromFile($_.FullName); "$($_.Name) $($i.Width)x$($i.Height)"; $i.Dispose() }
# Four sheets have pieces that touch, so the cutter by shape joins them: these are cut by their grid and trimmed.
function Cut-Grid($name,$cols,$rows,$names){
 $src=New-Object System.Drawing.Bitmap (Join-Path $sheets "$name.png");$cw=[int]($src.Width/$cols);$ch=[int]($src.Height/$rows)
 for($n=0;$n -lt $cols*$rows;$n++){$ox=($n%$cols)*$cw;$oy=[int][math]::Floor($n/$cols)*$ch;$x0=$cw;$y0=$ch;$x1=-1;$y1=-1
  for($y=0;$y -lt $ch;$y++){for($x=0;$x -lt $cw;$x++){if($src.GetPixel($ox+$x,$oy+$y).A -gt 0){if($x -lt $x0){$x0=$x};if($x -gt $x1){$x1=$x};if($y -lt $y0){$y0=$y};if($y -gt $y1){$y1=$y}}}}
  if($x1 -lt 0){continue}
  $piece=$src.Clone((New-Object System.Drawing.Rectangle ($ox+$x0),($oy+$y0),($x1-$x0+1),($y1-$y0+1)),$src.PixelFormat);$piece.Save((Join-Path $cut ($names[$n]+'.png')),[System.Drawing.Imaging.ImageFormat]::Png);"$($names[$n]) $($piece.Width)x$($piece.Height)";$piece.Dispose()}
 $src.Dispose()}
Remove-Item (Join-Path $cut 'flace-*.png'),(Join-Path $cut 'ffrost-*.png'),(Join-Path $cut 'fheath-*.png'),(Join-Path $cut 'ftree-*.png')
Cut-Grid 'flace' 3 2 @('flace-0','flace-1','flace-2','flace-3','flace-4','flace-5')
Cut-Grid 'ffrost' 3 2 @('ffrost-0','ffrost-1','ffrost-2','ffrost-3','ffrost-4','ffrost-5')
Cut-Grid 'fheath' 3 2 @('fheath-0','fheath-1','fheath-2','fheath-3','fheath-4','fheath-5')
Cut-Grid 'ftree' 4 3 @('ftree-0','ftree-1','ftree-2','ftree-3','ftree-4','ftree-5','ftree-6','ftree-7','ffoot-0','ffoot-1','ffoot-2','ffoot-3')
foreach($f in Get-ChildItem $cut -Filter *.png){Copy-Item -Force $f.FullName (Join-Path $look $f.Name)}
"pieces: $((Get-ChildItem $cut -Filter *.png).Count)"
