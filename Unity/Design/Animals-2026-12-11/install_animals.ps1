# Installs the six animals added on 11 Dec 2026 (kinds 7-12). The same steps as Animal-Art-2026-12-02/install_animals.py,
# in PowerShell because Pillow is not installed:  powershell -NoProfile -File install_animals.ps1 <repo root>
# Stills: SpriteCook/candidates/<pick>.png -> Assets/Resources/Sprites/animal-K.png (128 x 128, figure fitted to 124 px,
#   centred, feet on row 125), meta copied from animal-6 with a new guid.
# Clips: SpriteCook/anim/K-walk-sheet.png (6 frames) and K-attack-sheet.png (8 frames) -> Assets/Resources/Visuals/Animals
#   /animal-K-walk-NN.png and -attack-NN.png at 192 x 192, each with a new .meta.
param($root)
Add-Type -AssemblyName System.Drawing
$here=Join-Path $root 'Unity\Design\Animals-2026-12-11'; $res=Join-Path $root 'Unity\Assets\Resources'
$picks=[ordered]@{'7'='7-hyena-a';'8'='8-tiger-a';'9'='9-crocodile-b';'10'='10-aurochs-a';'11'='11-bison-b';'12'='12-deer-a'}
$meta="fileFormatVersion: 2`nguid: {0}`nTextureImporter:`n  serializedVersion: 13`n  mipmaps:`n    enableMipMap: 0`n  isReadable: 1`n  textureType: 0`n  alphaIsTransparency: 1`n  maxTextureSize: 2048`n  textureSettings:`n    serializedVersion: 2`n    filterMode: 0`n    aniso: 0`n    wrapU: 1`n    wrapV: 1`n    wrapW: 1`n  textureCompression: 0`n"
function New-Canvas($w,$h){ $b=New-Object System.Drawing.Bitmap $w,$h,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb); $g=[System.Drawing.Graphics]::FromImage($b); $g.InterpolationMode='HighQualityBicubic'; $g.PixelOffsetMode='HighQuality'; $g.CompositingQuality='HighQuality'; return $b,$g }
function Get-Box($bmp){
  $r=New-Object System.Drawing.Rectangle 0,0,$bmp.Width,$bmp.Height
  $d=$bmp.LockBits($r,'ReadOnly',[System.Drawing.Imaging.PixelFormat]::Format32bppArgb); $bytes=New-Object byte[] ($d.Stride*$bmp.Height)
  [System.Runtime.InteropServices.Marshal]::Copy($d.Scan0,$bytes,0,$bytes.Length); $bmp.UnlockBits($d)
  $x0=$bmp.Width;$y0=$bmp.Height;$x1=-1;$y1=-1
  for($y=0;$y -lt $bmp.Height;$y++){ $row=$y*$d.Stride; for($x=0;$x -lt $bmp.Width;$x++){ if($bytes[$row+$x*4+3] -gt 24){ if($x -lt $x0){$x0=$x}; if($x -gt $x1){$x1=$x}; if($y -lt $y0){$y0=$y}; if($y -gt $y1){$y1=$y} } } }
  return $x0,$y0,($x1-$x0+1),($y1-$y0+1)
}
foreach($k in $picks.Keys){
  $src=New-Object System.Drawing.Bitmap (Join-Path $here ("SpriteCook\candidates\"+$picks[$k]+".png"))
  $x,$y,$w,$h=Get-Box $src; $s=124.0/[math]::Max($w,$h); $nw=[int][math]::Max(1,[math]::Round($w*$s)); $nh=[int][math]::Max(1,[math]::Round($h*$s))
  $out,$g=New-Canvas 128 128
  $g.DrawImage($src,(New-Object System.Drawing.Rectangle ([int]((128-$nw)/2)),(125-$nh),$nw,$nh),$x,$y,$w,$h,[System.Drawing.GraphicsUnit]::Pixel)
  $name=Join-Path $res "Sprites\animal-$k.png"; $out.Save($name,[System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $out.Dispose(); $src.Dispose()
  if(-not (Test-Path "$name.meta")){ $m=[IO.File]::ReadAllText((Join-Path $res 'Sprites\animal-6.png.meta')) -replace 'guid: [0-9a-f]{32}',("guid: "+[guid]::NewGuid().ToString('N')); [IO.File]::WriteAllText("$name.meta",$m) }
  foreach($clip in @(@('walk',6),@('attack',8))){
    $sheetPath=Join-Path $here ("SpriteCook\anim\$k-"+$clip[0]+"-sheet.png"); if(-not (Test-Path $sheetPath)){ Write-Output "missing $sheetPath"; continue }
    $sheet=New-Object System.Drawing.Bitmap $sheetPath; $fw=[int]($sheet.Width/$clip[1])
    for($f=0;$f -lt $clip[1];$f++){
      $o,$gg=New-Canvas 192 192
      $gg.DrawImage($sheet,(New-Object System.Drawing.Rectangle 0,0,192,192),($f*$fw),0,$fw,$sheet.Height,[System.Drawing.GraphicsUnit]::Pixel)
      $n=Join-Path $res ("Visuals\Animals\animal-$k-"+$clip[0]+"-"+$f.ToString('00')+".png"); $o.Save($n,[System.Drawing.Imaging.ImageFormat]::Png); $gg.Dispose(); $o.Dispose()
      if(-not (Test-Path "$n.meta")){ [IO.File]::WriteAllText("$n.meta",($meta -f [guid]::NewGuid().ToString('N'))) }
    }
    $sheet.Dispose()
  }
}
# Review sheet: still beside every frame of both clips, on grass.
$rows=$picks.Count; $sheetOut,$g=New-Canvas (128*15) (128*$rows); $g.Clear([System.Drawing.Color]::FromArgb(74,96,58)); $r=0
foreach($k in $picks.Keys){
  $files=@(Join-Path $res "Sprites\animal-$k.png")+(0..5|%{Join-Path $res ("Visuals\Animals\animal-$k-walk-"+$_.ToString('00')+".png")})+(0..7|%{Join-Path $res ("Visuals\Animals\animal-$k-attack-"+$_.ToString('00')+".png")})
  $c=0; foreach($f in $files){ if(Test-Path $f){ $im=[System.Drawing.Image]::FromFile($f); $g.DrawImage($im,($c*128),($r*128),128,128); $im.Dispose() }; $c++ }; $r++
}
$sheetOut.Save((Join-Path $here 'animals-installed.png'),[System.Drawing.Imaging.ImageFormat]::Png); Write-Output 'installed'
