# Lesser mountains (owner, 19 Dec 2026: "Paint a new one", after asking for "something inbetween a hill and the current
# mountain sprite"). Halves the two 1024 sheets to the scale of the game's peaks, cuts all three sheets into pieces by
# connected shape and writes the game's copies, exactly as cut, into Unity/Assets/Resources/Look.
$here=Split-Path -Parent $MyInvocation.MyCommand.Path
. (Join-Path $here '..\New-Look-Sample-2026-12-13\slice.ps1')
Add-Type -AssemblyName System.Drawing
$sheets=Join-Path $here 'sheets'; $cut=Join-Path $here 'pieces-as-cut'; $look=Join-Path $here '..\..\Assets\Resources\Look'
foreach($n in 'mounts-snow','mounts-dry'){
 $src=[System.Drawing.Bitmap]::FromFile((Join-Path $sheets "$n-1024.png"));$w=[int]($src.Width/2);$h=[int]($src.Height/2)
 $dst=New-Object System.Drawing.Bitmap $w,$h,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
 $g=[System.Drawing.Graphics]::FromImage($dst);$g.InterpolationMode='HighQualityBicubic';$g.PixelOffsetMode='HighQuality';$g.CompositingMode='SourceCopy'
 $ia=New-Object System.Drawing.Imaging.ImageAttributes;$ia.SetWrapMode('TileFlipXY')
 $g.DrawImage($src,(New-Object System.Drawing.Rectangle 0,0,$w,$h),0,0,$src.Width,$src.Height,'Pixel',$ia);$g.Dispose();$src.Dispose()
 # Hard edge, as the other pictures have: a pixel is there or it is not.
 for($y=0;$y -lt $h;$y++){for($x=0;$x -lt $w;$x++){$c=$dst.GetPixel($x,$y);if($c.A -lt 128){$dst.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(0,0,0,0))}elseif($c.A -lt 255){$dst.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(255,$c.R,$c.G,$c.B))}}}
 $dst.Save((Join-Path $sheets "$n.png"),[System.Drawing.Imaging.ImageFormat]::Png);$dst.Dispose()}
foreach($pair in @(@('mounts-snow','mount-'),@('mounts-dry','mountdry-'),@('mounts-pine','mountpine-'))){$n=[Slicer]::Run((Join-Path $sheets ($pair[0]+'.png')),(Join-Path $cut $pair[1]),6,300);"$($pair[0]): $n"}
foreach($f in Get-ChildItem $cut -Filter *.png){Copy-Item -Force $f.FullName (Join-Path $look $f.Name)}
Get-ChildItem $cut -Filter *.png | ForEach-Object { $i=[System.Drawing.Image]::FromFile($_.FullName); "$($_.Name) $($i.Width)x$($i.Height)"; $i.Dispose() }
