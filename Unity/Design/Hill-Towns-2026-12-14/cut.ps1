# Hill towns and wooded hills (owner, 14 Dec 2026: "if a player/ai builds a city on a hill the hill should remain and the city
# should adapt to the hill"; "integrate woodland onto suitable hill designs"). Cuts the sheets in 'sheets' into pieces by
# connected shape ('pieces-as-cut'), and writes the game's copies into Unity/Assets/Resources/Look:
#  - the summit ("crown") design's towns for the three ages, lifted a little as the other towns are: hilltown-<age><kind>;
#  - the four wooded hills exactly as cut: hillwood-, hillsnowwood-, hilljungle-, downwood-.
# The terraced and ring designs are cut into 'options' for the owner to choose from; they are not in the game.
$here=Split-Path -Parent $MyInvocation.MyCommand.Path
. (Join-Path $here '..\New-Look-Sample-2026-12-13\slice.ps1')
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
public static class HillLift{
 public static void Lift(string file,string outFile,double contrast,double saturation,double lift){var src=new Bitmap(file);int w=src.Width,h=src.Height;var bmp=new Bitmap(w,h,PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(bmp)){g.CompositingMode=System.Drawing.Drawing2D.CompositingMode.SourceCopy;g.DrawImage(src,new Rectangle(0,0,w,h));}src.Dispose();
  var d=bmp.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);var px=new int[w*h];Marshal.Copy(d.Scan0,px,0,px.Length);
  for(int i=0;i<px.Length;i++){int a=(px[i]>>24)&255;if(a==0)continue;double r=((px[i]>>16)&255)/255.0,g=((px[i]>>8)&255)/255.0,b=(px[i]&255)/255.0,m=.299*r+.587*g+.114*b;
   r=m+(r-m)*saturation;g=m+(g-m)*saturation;b=m+(b-m)*saturation;r=(r-.5)*contrast+.5+lift;g=(g-.5)*contrast+.5+lift;b=(b-.5)*contrast+.5+lift;
   int ri=(int)Math.Round(Math.Max(0.0,Math.Min(1.0,r))*255),gi=(int)Math.Round(Math.Max(0.0,Math.Min(1.0,g))*255),bi=(int)Math.Round(Math.Max(0.0,Math.Min(1.0,b))*255);px[i]=(a<<24)|(ri<<16)|(gi<<8)|bi;}
  Marshal.Copy(px,0,d.Scan0,px.Length);bmp.UnlockBits(d);bmp.Save(outFile,ImageFormat.Png);bmp.Dispose();}
}
'@
$sheets=Join-Path $here 'sheets'; $cut=Join-Path $here 'pieces-as-cut'; $opt=Join-Path $here 'options'; $look=Join-Path $here '..\..\Assets\Resources\Look'
New-Item -ItemType Directory -Force $cut,$opt | Out-Null
Get-ChildItem $cut -Filter *.png | Remove-Item; Get-ChildItem $opt -Filter *.png | Remove-Item
$five='open-0','open-1','walled-0','walled-1','walled-2'; $six='open-0','open-1','open-2','walled-0','walled-1','walled-2'
function Cut-Towns($sheet,$folder,$prefix,$names){
  # Towns that stand close on their sheet are joined over fewer pixels, until the count is right.
  $tmp=Join-Path $folder '_t-'; $n=0
  foreach($join in 6,4,3,2,1){Get-ChildItem $folder -Filter '_t-*.png' | Remove-Item; $n=[Slicer]::Run((Join-Path $sheets $sheet),$tmp,$join,300); if($n -eq $names.Count){"${sheet}: joined over $join"; break}}
  if($n -ne $names.Count){throw "$sheet cut into $n pieces, expected $($names.Count)"}
  for($i=0;$i -lt $n;$i++){Move-Item -Force "$tmp$i.png" (Join-Path $folder "$prefix$($names[$i]).png")}}
# The crown design redrawn on ONE hill (owner, 14 Dec 2026: "it doesnt make sense that as the city grows so does the hill"): the
# medieval sheet is a time-lapse of a single hill, and the classical and dawn sheets are edits of it with only the buildings
# changed, so all eighteen pieces share the same hill. The first crown sheets, where the hill grew, stay in 'sheets' unused.
Cut-Towns '..\sheets-same-hill\dawn-crown.png' $cut 'hilltown-dawn-' $six
Cut-Towns '..\sheets-same-hill\classic-crown.png' $cut 'hilltown-classic-' $six
Cut-Towns '..\sheets-same-hill\medieval-crown.png' $cut 'hilltown-' $six
# Late ages (owner, 14 Dec 2026: "what would a late game city look like?"): Industrial and Modern towns, on the same hill
# (edits of the medieval same-hill sheet) and on level ground.
Cut-Towns '..\sheets-late-ages\industrial-hill.png' $cut 'hilltown-industrial-' $six
Cut-Towns '..\sheets-late-ages\modern-hill.png' $cut 'hilltown-modern-' $six
Cut-Towns '..\sheets-late-ages\industrial-level.png' $cut 'industrial-' $six
# modern-level.png is modern-level-2048.png (drawn full size; SpriteCook's pixel mode kept returning it too small) scaled to 560.
Cut-Towns '..\sheets-late-ages\modern-level.png' $cut 'modern-' $six
Cut-Towns 'dawn-terraced.png' $opt 'terraced-dawn-' $five
Cut-Towns 'classic-terraced.png' $opt 'terraced-classic-' $five
Cut-Towns 'medieval-terraced.png' $opt 'terraced-' $six
Cut-Towns 'medieval-ring.png' $opt 'ring-' $six
foreach($pair in @(@('hills-wooded','hillwood-'),@('hills-snow-wooded','hillsnowwood-'),@('hills-jungle','hilljungle-'),@('downs-wooded','downwood-'))){
  $n=[Slicer]::Run((Join-Path $sheets ($pair[0]+'.png')),(Join-Path $cut $pair[1]),4,300); if($n -ne 6){throw "$($pair[0]) cut into $n pieces, expected 6"}}
foreach($f in Get-ChildItem $cut -Filter *.png){
  if($f.Name -match '^(hilltown|industrial|modern)-'){[HillLift]::Lift($f.FullName,(Join-Path $look $f.Name),1.1,1.12,0.02)}else{Copy-Item -Force $f.FullName (Join-Path $look $f.Name)}}
# Contact sheets to judge by eye.
[Slicer]::Sheet(((Get-ChildItem $cut -Filter 'hilltown-*.png' | Sort-Object Name).FullName),(Join-Path $here 'overview-crown.png'),220)
[Slicer]::Sheet(((Get-ChildItem $cut -Filter 'industrial-*.png' | Sort-Object Name).FullName + (Get-ChildItem $cut -Filter 'modern-*.png' | Sort-Object Name).FullName),(Join-Path $here 'overview-late-level.png'),220)
[Slicer]::Sheet(((Get-ChildItem $opt -Filter 'terraced-*.png' | Sort-Object Name).FullName),(Join-Path $here 'overview-terraced.png'),220)
[Slicer]::Sheet(((Get-ChildItem $opt -Filter 'ring-*.png' | Sort-Object Name).FullName),(Join-Path $here 'overview-ring.png'),220)
[Slicer]::Sheet(((Get-ChildItem $cut -Filter '*wood-*.png' | Sort-Object Name).FullName + (Get-ChildItem $cut -Filter 'hilljungle-*.png' | Sort-Object Name).FullName),(Join-Path $here 'overview-wooded-hills.png'),150)
Add-Type -AssemblyName System.Drawing
Get-ChildItem $cut -Filter *.png | ForEach-Object { $i=[System.Drawing.Image]::FromFile($_.FullName); "$($_.Name) $($i.Width)x$($i.Height)"; $i.Dispose() }
