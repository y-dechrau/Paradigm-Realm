# Lifts the five town pictures of the new look's sample (ChatGPT's review, 13 Dec 2026: the towns looked muted against the grass):
# more contrast and colour, a little brighter. Reads the pieces as cut (pieces-as-cut) and writes Unity/Assets/Resources/Look, so it
# can be run again with other numbers. Transparency is kept as it is.
param([double]$contrast=1.2,[double]$saturation=1.3,[double]$lift=0.035)
Add-Type -AssemblyName System.Drawing
$here=Split-Path -Parent $MyInvocation.MyCommand.Path
$out=Join-Path $here '..\..\Assets\Resources\Look'
foreach($name in 'walled-0','walled-1','walled-2','open-0','open-1'){
  $src=New-Object System.Drawing.Bitmap (Join-Path $here "pieces-as-cut\$name.png")
  $dst=New-Object System.Drawing.Bitmap $src.Width,$src.Height,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  for($y=0;$y -lt $src.Height;$y++){for($x=0;$x -lt $src.Width;$x++){
    $c=$src.GetPixel($x,$y); if($c.A -eq 0){$dst.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(0,$c.R,$c.G,$c.B));continue}
    $r=$c.R/255.0;$g=$c.G/255.0;$b=$c.B/255.0;$m=0.299*$r+0.587*$g+0.114*$b
    $r=$m+($r-$m)*$saturation;$g=$m+($g-$m)*$saturation;$b=$m+($b-$m)*$saturation
    $r=($r-0.5)*$contrast+0.5+$lift;$g=($g-0.5)*$contrast+0.5+$lift;$b=($b-0.5)*$contrast+0.5+$lift
    $ri=[int][Math]::Round([Math]::Max(0.0,[Math]::Min(1.0,[double]$r))*255);$gi=[int][Math]::Round([Math]::Max(0.0,[Math]::Min(1.0,[double]$g))*255);$bi=[int][Math]::Round([Math]::Max(0.0,[Math]::Min(1.0,[double]$b))*255)
    $dst.SetPixel($x,$y,[System.Drawing.Color]::FromArgb($c.A,$ri,$gi,$bi))}}
  $dst.Save((Join-Path $out "$name.png"),[System.Drawing.Imaging.ImageFormat]::Png);$src.Dispose();$dst.Dispose();"lifted $name"
}
