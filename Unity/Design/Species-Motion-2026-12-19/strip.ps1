param([string]$in,[string]$out,[int]$cell=160)
Add-Type -AssemblyName System.Drawing
$a=[System.Drawing.Image]::FromFile($in);$n=[int]($a.Width/$a.Height)
$b=New-Object System.Drawing.Bitmap ($cell*$n),$cell,([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g=[System.Drawing.Graphics]::FromImage($b);$g.InterpolationMode='HighQualityBicubic';$g.PixelOffsetMode='HighQuality';$g.CompositingMode='SourceCopy'
$ia=New-Object System.Drawing.Imaging.ImageAttributes;$ia.SetWrapMode('TileFlipXY')
for($i=0;$i -lt $n;$i++){$g.DrawImage($a,(New-Object System.Drawing.Rectangle ($i*$cell),0,$cell,$cell),($i*$a.Height),0,$a.Height,$a.Height,'Pixel',$ia)}
$g.Dispose();$b.Save($out,[System.Drawing.Imaging.ImageFormat]::Png);$b.Dispose();$a.Dispose();"$n frames"
