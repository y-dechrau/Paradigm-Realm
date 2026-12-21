param($root,$outDir)
Add-Type -AssemblyName System.Drawing
$S=Split-Path $PSCommandPath
$ids=@(Get-Content "$S\..\ficons.txt" | ForEach-Object { ($_ -split '\|')[0] })
$people=@{}; Get-Content "$S\..\ftech.txt" | ForEach-Object { $p=$_ -split '\|'; $people[$p[0]]=$p[2] }
$over=@{ 'm_magistrates'=@(7,5); 'm_scholastic'=@(7,6); 'flight'=@(7,8) }
$frameSrc=New-Object System.Drawing.Bitmap "$root\Unity\Assets\Resources\UI\Tech\tech-bronze.png"
$tone=@{ 'E'=@(22,92,80); 'D'=@(112,66,22); 'O'=@(120,34,30); 'A'=@(70,44,120) }
New-Item -ItemType Directory -Force $outDir | Out-Null
$sheets=@{}
function Sheet($n){ if(-not $sheets.ContainsKey($n)){ $sheets[$n]=New-Object System.Drawing.Bitmap "$S\sheets\sheet$n.png" }; $sheets[$n] }
$compsOf=@{}
function Comps($sn){
  if($compsOf.ContainsKey($sn)){ return ,$compsOf[$sn] }
  $bmp=Sheet $sn; $w=$bmp.Width; $h=$bmp.Height
  $d=$bmp.LockBits((New-Object System.Drawing.Rectangle 0,0,$w,$h),'ReadOnly','Format32bppArgb'); $buf=New-Object byte[] ($d.Stride*$h)
  [Runtime.InteropServices.Marshal]::Copy($d.Scan0,$buf,0,$buf.Length); $st=$d.Stride; $bmp.UnlockBits($d)
  $q=4; $gw=[int]($w/$q); $gh=[int]($h/$q); $lab=New-Object int[] ($gw*$gh)
  for($y=0;$y -lt $gh;$y++){ $o=$y*$q*$st+3; $r=$y*$gw; for($x=0;$x -lt $gw;$x++){ if($buf[$o+$x*$q*4] -gt 40){ $lab[$r+$x]=-1 } } }
  $list=New-Object System.Collections.ArrayList; $n=0; $stack=New-Object System.Collections.Generic.Stack[int]
  for($s=0;$s -lt $lab.Length;$s++){ if($lab[$s] -ne -1){continue}
    $n++; $lab[$s]=$n; $stack.Push($s); $area=0; $sx=0;$sy=0; $minx=$gw;$maxx=-1;$miny=$gh;$maxy=-1
    while($stack.Count){ $p=$stack.Pop(); $area++; $px=$p%$gw; $py=($p-$px)/$gw; $sx+=$px; $sy+=$py
      if($px -lt $minx){$minx=$px}; if($px -gt $maxx){$maxx=$px}; if($py -lt $miny){$miny=$py}; if($py -gt $maxy){$maxy=$py}
      if($px -gt 0){ $t=$p-1; if($lab[$t] -eq -1){$lab[$t]=$n;$stack.Push($t)} }
      if($px -lt $gw-1){ $t=$p+1; if($lab[$t] -eq -1){$lab[$t]=$n;$stack.Push($t)} }
      if($py -gt 0){ $t=$p-$gw; if($lab[$t] -eq -1){$lab[$t]=$n;$stack.Push($t)} }
      if($py -lt $gh-1){ $t=$p+$gw; if($lab[$t] -eq -1){$lab[$t]=$n;$stack.Push($t)} } }
    if($area -ge 3){ [void]$list.Add(@($area,($minx*$q),($maxx*$q+$q),($miny*$q),($maxy*$q+$q),($sx/$area*$q),($sy/$area*$q))) } }
  $compsOf[$sn]=$list; return ,$list
}
function Box($sn,$id,$x0,$y0,$w,$h){
  $minx=99999;$maxx=-1;$miny=99999;$maxy=-1
  foreach($c in (Comps $sn)){ $cx=$c[5]; $cy=$c[6]
    if($cx -lt $x0 -or $cx -ge $x0+$w -or $cy -lt $y0 -or $cy -ge $y0+$h){continue}
    if($id -eq "rifling" -and $cx -gt $x0+$w*0.6 -and $cy -gt $y0+$h*0.7){ $script:skip=$c; continue }
    if($c[1] -lt $minx){$minx=$c[1]}; if($c[2] -gt $maxx){$maxx=$c[2]}; if($c[3] -lt $miny){$miny=$c[3]}; if($c[4] -gt $maxy){$maxy=$c[4]} }
  New-Object System.Drawing.Rectangle $minx,$miny,($maxx-$minx),($maxy-$miny)
}
$manifest=@()
for($i=0;$i -lt $ids.Count;$i++){
  $id=$ids[$i]
  if($over.ContainsKey($id)){ $sn=$over[$id][0]; $cell=$over[$id][1] }
  elseif($i -lt 96){ $sn=[int][math]::Floor($i/16)+1; $cell=$i%16 } else { $sn=7; $cell=$i-96 }
  $n=if($sn -eq 7){3}else{4}
  $bmp=Sheet $sn; $cw=[int][math]::Floor($bmp.Width/$n); $ch=[int][math]::Floor($bmp.Height/$n)
  $box=Box $sn $id (($cell%$n)*$cw) ([int][math]::Floor($cell/$n)*$ch) $cw $ch
  $o=New-Object System.Drawing.Bitmap 128,128,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $g=[System.Drawing.Graphics]::FromImage($o); $g.SmoothingMode='AntiAlias'; $g.InterpolationMode='HighQualityBicubic'; $g.PixelOffsetMode='HighQuality'
  $g.DrawImage($frameSrc,0,0,128,128)
  $t=$tone[$people[$id]]
  $g.FillRectangle((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255,8,14,28))),5,5,118,118)
  $path=New-Object System.Drawing.Drawing2D.GraphicsPath; $path.AddEllipse(-22,-22,172,172)
  $pg=New-Object System.Drawing.Drawing2D.PathGradientBrush $path
  $pg.CenterColor=[System.Drawing.Color]::FromArgb(255,$t[0],$t[1],$t[2]); $pg.SurroundColors=@([System.Drawing.Color]::FromArgb(255,8,14,28))
  $pg.CenterPoint=New-Object System.Drawing.PointF 64,60
  $g.SetClip((New-Object System.Drawing.Rectangle 5,5,118,118)); $g.FillPath($pg,$path)
  $max=98.0; $sc=[math]::Min($max/$box.Width,$max/$box.Height); $dw=$box.Width*$sc; $dh=$box.Height*$sc
  $dst=New-Object System.Drawing.RectangleF ([single](64-$dw/2)),([single](64-$dh/2)),([single]$dw),([single]$dh)
  $src=$bmp; $sr=New-Object System.Drawing.RectangleF $box.X,$box.Y,$box.Width,$box.Height
  $cx0=($cell%$n)*$cw; $cy0=[int][math]::Floor($cell/$n)*$ch; $others=New-Object System.Collections.ArrayList; foreach($_c in (Comps $sn)){ $_=$_c; if(($_[5] -lt $cx0 -or $_[5] -ge $cx0+$cw -or $_[6] -lt $cy0 -or $_[6] -ge $cy0+$ch) -and $_[1] -lt $box.Right -and $_[2] -gt $box.X -and $_[3] -lt $box.Bottom -and $_[4] -gt $box.Y){ [void]$others.Add($_c) } }
  if($others.Count){ "${id}: cleared $($others.Count)"; $src=$bmp.Clone($box,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb); $tg=[System.Drawing.Graphics]::FromImage($src); $tg.CompositingMode="SourceCopy"; foreach($k in $others){ $tg.FillRectangle([System.Drawing.Brushes]::Transparent,($k[1]-$box.X-8),($k[3]-$box.Y-8),($k[2]-$k[1]+16),($k[4]-$k[3]+16)) }; $tg.Dispose(); $sr=New-Object System.Drawing.RectangleF 0,0,$box.Width,$box.Height }
  $g.DrawImage($src,$dst,$sr,"Pixel")
  $g.Dispose(); $o.Save("$outDir\tech-$id.png",[System.Drawing.Imaging.ImageFormat]::Png); $o.Dispose()
  $manifest+="$id|sheet$sn|cell$cell|$($people[$id])"
}
$manifest | Set-Content "$S\manifest.txt"
# contact sheet
$cs=New-Object System.Drawing.Bitmap 1408,1280; $g=[System.Drawing.Graphics]::FromImage($cs); $g.Clear([System.Drawing.Color]::Black)
for($i=0;$i -lt $ids.Count;$i++){ $b=New-Object System.Drawing.Bitmap "$outDir\tech-$($ids[$i]).png"; $g.DrawImage($b,($i%11)*128,[int][math]::Floor($i/11)*128,128,128); $b.Dispose() }
$g.Dispose(); $cs.Save("$S\contact.jpg",[System.Drawing.Imaging.ImageFormat]::Jpeg); $cs.Dispose()
"done $($ids.Count)"
