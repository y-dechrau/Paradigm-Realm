# Second batch of the new look's art (owner's review of the sample, 13 Dec 2026): cuts the sheets in 'sheets' into pieces
# ('pieces-as-cut'), then writes the game's copies into Unity/Assets/Resources/Look:
#  - trees, marsh plants, hills and peaks exactly as cut;
#  - towns lifted a little (contrast, colour), as the first batch's towns were;
#  - the first batch's three walled medieval towns with the open ground inside their walls filled with cobbles or earth
#    (owner: "it doesnt make sense that there should be grass in between the buildings within the city").
# The Stone Age sheet came back from SpriteCook's pixel step as a 34 x 34 smudge; its untouched 2048 x 2048 original was
# reduced here to 512 x 512 instead ('dawn-raw.png' is needed for -shrink; the reduced sheet is kept in 'sheets').
param([switch]$shrink,[string]$raw)
$here=Split-Path -Parent $MyInvocation.MyCommand.Path
. (Join-Path $here '..\slice.ps1')
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
public static class Batch2{
 static int[] Read(string file,out int w,out int h){var src=new Bitmap(file);w=src.Width;h=src.Height;var bmp=new Bitmap(w,h,PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(bmp)){g.CompositingMode=System.Drawing.Drawing2D.CompositingMode.SourceCopy;g.DrawImage(src,new Rectangle(0,0,w,h));}src.Dispose();
  var d=bmp.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var px=new int[w*h];Marshal.Copy(d.Scan0,px,0,px.Length);bmp.UnlockBits(d);bmp.Dispose();return px;}
 static void Write(string file,int[] px,int w,int h){var ob=new Bitmap(w,h,PixelFormat.Format32bppArgb);var od=ob.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);Marshal.Copy(px,0,od.Scan0,px.Length);ob.UnlockBits(od);ob.Save(file,ImageFormat.Png);ob.Dispose();}
 // One pixel in every 'by' each way (the sheet is drawn on a grid of that size), see-through where the original is.
 public static void Shrink(string file,string outFile,int by){int w,h;var px=Read(file,out w,out h);int ow=w/by,oh=h/by;var o=new int[ow*oh];
  for(int y=0;y<oh;y++)for(int x=0;x<ow;x++){int solid=0;for(int dy=0;dy<by;dy++)for(int dx=0;dx<by;dx++)if(((px[(y*by+dy)*w+x*by+dx]>>24)&255)>128)solid++;
   int c=px[(y*by+by/2)*w+x*by+by/2];o[y*ow+x]=solid*2>by*by?(c|unchecked((int)0xff000000)):0;}
  Write(outFile,o,ow,oh);}
 static uint Hash(int x,int y){unchecked{uint h=(uint)(x*73856093)^(uint)(y*19349663);h^=h>>13;h*=1274126177;h^=h>>16;return h;}}
 // Fills the see-through ground enclosed by a town's walls and houses. Gaps up to 2*r wide (a gate) do not let the outside in.
 public static int FillYards(string file,string outFile,int r,int[] tones){int w,h;var px=Read(file,out w,out h);var solid=new bool[w*h];for(int i=0;i<px.Length;i++)solid[i]=((px[i]>>24)&255)>24;
  var fat=new bool[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++){if(!solid[y*w+x])continue;for(int dy=-r;dy<=r;dy++)for(int dx=-r;dx<=r;dx++){if(dx*dx+dy*dy>r*r)continue;int qx=x+dx,qy=y+dy;if(qx>=0&&qy>=0&&qx<w&&qy<h)fat[qy*w+qx]=true;}}
  var seen=new bool[w*h];var stack=new Stack<int>();Action<int,int> push=(x,y)=>{int p=y*w+x;if(!fat[p]&&!seen[p]){seen[p]=true;stack.Push(p);}};
  for(int x=0;x<w;x++){push(x,0);push(x,h-1);}for(int y=0;y<h;y++){push(0,y);push(w-1,y);}
  while(stack.Count>0){int p=stack.Pop(),x=p%w,y=p/w;if(x>0)push(x-1,y);if(x<w-1)push(x+1,y);if(y>0)push(x,y-1);if(y<h-1)push(x,y+1);}
  var outside=new bool[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++){if(!seen[y*w+x])continue;for(int dy=-r;dy<=r;dy++)for(int dx=-r;dx<=r;dx++){if(dx*dx+dy*dy>r*r)continue;int qx=x+dx,qy=y+dy;if(qx>=0&&qy>=0&&qx<w&&qy<h)outside[qy*w+qx]=true;}}
  // The picture's own margin counts as outside too.
  int filled=0;for(int y=0;y<h;y++)for(int x=0;x<w;x++){int p=y*w+x;if(solid[p]||outside[p]||x<2||y<2||x>=w-2||y>=h-2)continue;
   int tone=tones[Hash(x>>1,y>>1)%(uint)tones.Length];int rr=(tone>>16)&255,gg=(tone>>8)&255,bb=tone&255;
   // In the shadow of whatever stands just above or to the left.
   bool shade=false;for(int k=1;k<=2&&!shade;k++){if(y-k>=0&&solid[(y-k)*w+x])shade=true;if(x-k>=0&&solid[y*w+x-k])shade=true;}
   if(shade){rr=rr*72/100;gg=gg*72/100;bb=bb*76/100;}
   px[p]=unchecked((int)0xff000000)|(rr<<16)|(gg<<8)|bb;filled++;}
  Write(outFile,px,w,h);return filled;}
 public static void Lift(string file,string outFile,double contrast,double saturation,double lift){int w,h;var px=Read(file,out w,out h);
  for(int i=0;i<px.Length;i++){int a=(px[i]>>24)&255;if(a==0)continue;double r=((px[i]>>16)&255)/255.0,g=((px[i]>>8)&255)/255.0,b=(px[i]&255)/255.0,m=.299*r+.587*g+.114*b;
   r=m+(r-m)*saturation;g=m+(g-m)*saturation;b=m+(b-m)*saturation;r=(r-.5)*contrast+.5+lift;g=(g-.5)*contrast+.5+lift;b=(b-.5)*contrast+.5+lift;
   int ri=(int)Math.Round(Math.Max(0.0,Math.Min(1.0,r))*255),gi=(int)Math.Round(Math.Max(0.0,Math.Min(1.0,g))*255),bi=(int)Math.Round(Math.Max(0.0,Math.Min(1.0,b))*255);px[i]=(a<<24)|(ri<<16)|(gi<<8)|bi;}
  Write(outFile,px,w,h);}
}
'@
$sheets=Join-Path $here 'sheets'; $cut=Join-Path $here 'pieces-as-cut'; $look=Join-Path $here '..\..\..\Assets\Resources\Look'
if($shrink){[Batch2]::Shrink($raw,(Join-Path $sheets 'dawn.png'),4);'shrunk';return}
# The snowy woods stand close on their sheet: joined over 2 pixels only, or two of them are cut as one.
foreach($pair in @(@('snow','snow-',2),@('marsh','marsh-'),@('hills','hill-'),@('peaks','peak-'),@('jungle','jungle-'),@('dawn','dawn-'),@('classical','classic-'),@('medieval-open','open-'))){
  [void][Slicer]::Run((Join-Path $sheets ($pair[0]+'.png')),(Join-Path $cut $pair[1]),$(if($pair.Count -gt 2){$pair[2]}else{6}),300)}
# The two ages' sheets hold, in order: small open, large open, small walled, walled town, walled city.
foreach($age in 'dawn','classic'){$names='open-0','open-1','walled-0','walled-1','walled-2'
  for($i=0;$i -lt 5;$i++){Move-Item -Force (Join-Path $cut "$age-$i.png") (Join-Path $cut "$age-tmp-$i.png")}
  for($i=0;$i -lt 5;$i++){Move-Item -Force (Join-Path $cut "$age-tmp-$i.png") (Join-Path $cut "$age-$($names[$i]).png")}}
foreach($f in Get-ChildItem $cut -Filter *.png){
  if($f.Name -match '^(dawn|classic)-|^open-'){[Batch2]::Lift($f.FullName,(Join-Path $look $f.Name),1.14,1.2,0.03)}else{Copy-Item -Force $f.FullName (Join-Path $look $f.Name)}}
# The first batch's walled medieval towns: yards filled, then lifted as before.
$first=Join-Path $here '..\pieces-as-cut'; $tmp=Join-Path $env:TEMP 'look-yard.png'
$earth=0x7c603e,0x8a6c46,0x6e5638,0x846844; $cobble=0x7a746a,0x8a8478,0x6c665e,0x827a6c,0x948c7e
foreach($t in @(@('walled-0',$earth),@('walled-1',$cobble),@('walled-2',$cobble))){
  $n=[Batch2]::FillYards((Join-Path $first ($t[0]+'.png')),$tmp,5,[int[]]$t[1]);[Batch2]::Lift($tmp,(Join-Path $look ($t[0]+'.png')),1.2,1.3,0.035);"$($t[0]): $n pixels of yard filled"}
Remove-Item $tmp
