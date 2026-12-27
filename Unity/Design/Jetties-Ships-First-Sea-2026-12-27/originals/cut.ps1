param($dir)
Add-Type -AssemblyName System.Drawing
function Trim($b,$x0,$x1){$t=$b.Height;$m=-1;$l=$b.Width;$r=-1;for($y=0;$y -lt $b.Height;$y++){for($x=$x0;$x -lt $x1;$x++){if($b.GetPixel($x,$y).A -gt 100){if($y -lt $t){$t=$y};if($y -gt $m){$m=$y};if($x -lt $l){$l=$x};if($x -gt $r){$r=$x}}}};,@($l,$t,($r-$l+1),($m-$t+1))}
$s=New-Object Drawing.Bitmap "$dir\fine.png";$runs=@();$in=$false
for($x=0;$x -le $s.Width;$x++){$any=$false;if($x -lt $s.Width){for($y=0;$y -lt $s.Height;$y++){if($s.GetPixel($x,$y).A -gt 100){$any=$true;break}}};if($any -and !$in){$st=$x;$in=$true}elseif(!$any -and $in){$in=$false;if($x-$st -gt 20){$runs+=,@($st,$x)}}}
$names='cropped','classic','medieval','industrial','modern'
$o=New-Object Drawing.Bitmap 1500,1300;$g=[Drawing.Graphics]::FromImage($o);$g.Clear([Drawing.Color]::FromArgb(60,140,165));$g.InterpolationMode='NearestNeighbor';$g.PixelOffsetMode='Half';$pen=New-Object Drawing.Pen ([Drawing.Color]::FromArgb(90,255,255,255));$f=New-Object Drawing.Font 'Arial',9
$pos=0
function Show($b,$n){$px=($script:pos%2)*750;$py=[int][Math]::Floor($script:pos/2)*430;$k=6;if($b.Width -gt 110){$k=5};$script:g.DrawImage($b,$px,$py,$b.Width*$k,$b.Height*$k);for($i=0;$i -lt $b.Width;$i+=10){$script:g.DrawLine($script:pen,$px+$i*$k,$py,$px+$i*$k,$py+$b.Height*$k);$script:g.DrawString("$i",$script:f,[Drawing.Brushes]::White,$px+$i*$k,$py)};for($i=0;$i -lt $b.Height;$i+=10){$script:g.DrawLine($script:pen,$px,$py+$i*$k,$px+$b.Width*$k,$py+$i*$k);$script:g.DrawString("$i",$script:f,[Drawing.Brushes]::Yellow,$px,$py+$i*$k)};"$n $($b.Width)x$($b.Height)";$script:pos++}
$d=New-Object Drawing.Bitmap "$dir\dawn.png";$q=Trim $d 0 $d.Width;$c=$d.Clone((New-Object Drawing.Rectangle $q[0],$q[1],$q[2],$q[3]),$d.PixelFormat);$c.Save("$dir\cut-dawn.png");Show $c 'dawn'
for($i=0;$i -lt $runs.Count;$i++){if($runs[$i][0] -le 1){continue};$q=Trim $s $runs[$i][0] $runs[$i][1];$c=$s.Clone((New-Object Drawing.Rectangle $q[0],$q[1],$q[2],$q[3]),$s.PixelFormat);$c.Save("$dir\cut-$($names[$i]).png");Show $c $names[$i]}
$o.Save("$dir\cuts.png")
