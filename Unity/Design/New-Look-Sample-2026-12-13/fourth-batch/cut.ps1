# Fourth batch of the new look's art (owner, 13 Dec 2026: "there should be multiple sprite styles for tiles i.e. hills,
# deserts, mountains, steppes"): cuts the sheets in 'sheets' into pieces by connected shape and writes the game's copies,
# exactly as cut, into Unity/Assets/Resources/Look.
# The pine mountains sheet came back from SpriteCook's pixel step as a 32 x 32 smudge; its untouched 2048 x 2048 original was
# The pine mountains and the dunes stand close on their sheets: joined over 2 pixels only.
# reduced here to 512 x 512 instead (-shrink -raw <file>; the reduced sheet is kept in 'sheets', the original is not).
param([switch]$shrink,[string]$raw)
$here=Split-Path -Parent $MyInvocation.MyCommand.Path
. (Join-Path $here '..\slice.ps1')
$sheets=Join-Path $here 'sheets'; $cut=Join-Path $here 'pieces-as-cut'; $look=Join-Path $here '..\..\..\Assets\Resources\Look'
if($shrink){
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
public static class Batch4{
 public static void Shrink(string file,string outFile,int by){var src=new Bitmap(file);int w=src.Width,h=src.Height;var bmp=new Bitmap(w,h,PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(bmp)){g.CompositingMode=System.Drawing.Drawing2D.CompositingMode.SourceCopy;g.DrawImage(src,new Rectangle(0,0,w,h));}src.Dispose();
  var d=bmp.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var px=new int[w*h];Marshal.Copy(d.Scan0,px,0,px.Length);bmp.UnlockBits(d);bmp.Dispose();
  int ow=w/by,oh=h/by;var o=new int[ow*oh];
  for(int y=0;y<oh;y++)for(int x=0;x<ow;x++){int solid=0;for(int dy=0;dy<by;dy++)for(int dx=0;dx<by;dx++)if(((px[(y*by+dy)*w+x*by+dx]>>24)&255)>128)solid++;
   int c=px[(y*by+by/2)*w+x*by+by/2];o[y*ow+x]=solid*2>by*by?(c|unchecked((int)0xff000000)):0;}
  var ob=new Bitmap(ow,oh,PixelFormat.Format32bppArgb);var od=ob.LockBits(new Rectangle(0,0,ow,oh),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);Marshal.Copy(o,0,od.Scan0,o.Length);ob.UnlockBits(od);ob.Save(outFile,ImageFormat.Png);ob.Dispose();}}
'@
[Batch4]::Shrink($raw,(Join-Path $sheets 'peaks-pine.png'),4);'shrunk';return}
foreach($pair in @(@('hills-dry','hilldry-'),@('hills-snow','hillsnow-'),@('hills-downs','down-'),@('peaks-dry','peakdry-'),@('peaks-pine','peakpine-',2),@('dunes','dune-',2),@('desert-rock','mesa-'),@('steppe','steppe-'))){$n=[Slicer]::Run((Join-Path $sheets ($pair[0]+'.png')),(Join-Path $cut $pair[1]),$(if($pair.Count -gt 2){$pair[2]}else{6}),300);"$($pair[0]): $n"}
foreach($f in Get-ChildItem $cut -Filter *.png){Copy-Item -Force $f.FullName (Join-Path $look $f.Name)}
Add-Type -AssemblyName System.Drawing
Get-ChildItem $cut -Filter *.png | ForEach-Object { $i=[System.Drawing.Image]::FromFile($_.FullName); "$($_.Name) $($i.Width)x$($i.Height)"; $i.Dispose() }
