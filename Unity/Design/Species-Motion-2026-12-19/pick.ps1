param([string]$in,[string]$out,[string]$frames)
Add-Type -AssemblyName System.Drawing
$a=[System.Drawing.Image]::FromFile($in);$c=$a.Height;$ix=$frames.Split(',')|%{[int]$_}
$b=New-Object System.Drawing.Bitmap ($c*$ix.Count),$c,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g=[System.Drawing.Graphics]::FromImage($b);$g.CompositingMode='SourceCopy';$g.InterpolationMode='NearestNeighbor';$g.PixelOffsetMode='Half'
for($i=0;$i -lt $ix.Count;$i++){$g.DrawImage($a,(New-Object System.Drawing.Rectangle ($i*$c),0,$c,$c),(($ix[$i]-1)*$c),0,$c,$c,'Pixel')}
$g.Dispose();$a.Dispose();$b.Save($out,[System.Drawing.Imaging.ImageFormat]::Png);$b.Dispose()
