param($dir,$out,[int]$z,$names)
Add-Type -A System.Drawing;$names=$names.Split(',');$im=$names|%{[Drawing.Bitmap]::FromFile("$dir\$_.png")};$w=0;$h=0;foreach($b in $im){$w=[math]::Max($w,$b.Width*$z);$h+=$b.Height*$z}
$o=New-Object Drawing.Bitmap $w,$h;$g=[Drawing.Graphics]::FromImage($o);$g.Clear([Drawing.Color]::FromArgb(118,140,92));$g.InterpolationMode='NearestNeighbor';$g.PixelOffsetMode='Half';$y=0;foreach($b in $im){$g.DrawImage($b,0,$y,$b.Width*$z,$b.Height*$z);$y+=$b.Height*$z};$o.Save($out);"$w x $h"
