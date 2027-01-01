# Cuts the Hushed Land's pieces and creatures out of their sheets (whole connected shapes, by the cell that holds their middle), scaled
# down with a box filter, every pixel solid or clear. Creatures go on 128 x 128 with their feet on the bottom edge.
param([string]$in,[string]$out)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
public static class HushCut{
 static int W,H;static byte[] p;static List<int[]> box;static int[] lab;
 public static void Load(string f){using(var b=new Bitmap(f)){W=b.Width;H=b.Height;var d=b.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);p=new byte[d.Stride*H];Marshal.Copy(d.Scan0,p,0,p.Length);b.UnlockBits(d);}
  lab=new int[W*H];box=new List<int[]>{null};for(int i=0;i<W*H;i++){if(lab[i]!=0||p[i*4+3]<100)continue;int id=box.Count;var q=new List<int>{i};lab[i]=id;int x0=W,x1=0,y0=H,y1=0;for(int k=0;k<q.Count;k++){int c=q[k],x=c%W,y=c/W;if(x<x0)x0=x;if(x>x1)x1=x;if(y<y0)y0=y;if(y>y1)y1=y;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int a=x+dx,o=y+dy;if(a<0||o<0||a>=W||o>=H)continue;int m=o*W+a;if(lab[m]==0&&p[m*4+3]>=100){lab[m]=id;q.Add(m);}}}box.Add(new[]{x0,y0,x1,y1,q.Count});}}
 // The shapes whose middle lies in the cell, wide pixels across; square: on a picture so large, feet down.
 public static string Cut(double cx0,double cy0,double cx1,double cy1,int wide,int square,string file){var use=new HashSet<int>();int x0=W,x1=-1,y0=H,y1=-1;for(int i=1;i<box.Count;i++){var b=box[i];if(b[4]<40)continue;double mx=(b[0]+b[2])/2.0/W,my=(b[1]+b[3])/2.0/H;if(mx<cx0||mx>=cx1||my<cy0||my>=cy1)continue;use.Add(i);x0=Math.Min(x0,b[0]);y0=Math.Min(y0,b[1]);x1=Math.Max(x1,b[2]);y1=Math.Max(y1,b[3]);}
  if(use.Count==0)return "EMPTY "+file;int rw=x1-x0+1,rh=y1-y0+1;double k=wide/(double)rw;if(square>0)k=Math.Min(k,(square-4)/(double)rh);int nw=Math.Max(1,(int)Math.Round(rw*k)),nh=Math.Max(1,(int)Math.Round(rh*k)),ow=square>0?square:nw,oh=square>0?square:nh,ox=(ow-nw)/2,oy=oh-nh;
  using(var o=new Bitmap(ow,oh,PixelFormat.Format32bppArgb)){for(int y=0;y<nh;y++)for(int x=0;x<nw;x++){double R=0,G=0,B=0,al=0,tot=0,sx0=x0+x*(double)rw/nw,sx1=x0+(x+1)*(double)rw/nw,sy0=y0+y*(double)rh/nh,sy1=y0+(y+1)*(double)rh/nh;
   for(int yy=(int)sy0;yy<sy1&&yy<H;yy++)for(int xx=(int)sx0;xx<sx1&&xx<W;xx++){double cov=(Math.Min(sx1,xx+1)-Math.Max(sx0,xx))*(Math.Min(sy1,yy+1)-Math.Max(sy0,yy));int i=yy*W+xx;tot+=cov;if(!use.Contains(lab[i]))continue;double a=p[i*4+3]/255.0*cov;al+=a;B+=p[i*4]*a;G+=p[i*4+1]*a;R+=p[i*4+2]*a;}
   if(al>=tot*.38)o.SetPixel(ox+x,oy+y,Color.FromArgb(255,(int)(R/al),(int)(G/al),(int)(B/al)));}o.Save(file,ImageFormat.Png);}return System.IO.Path.GetFileNameWithoutExtension(file)+" "+ow+"x"+oh;}
}
'@
function Grid($sheet,$names,$wide){[HushCut]::Load("$in\$sheet.png");for($i=0;$i -lt 8;$i++){$c=$i%4;$r=[Math]::Floor($i/4);[HushCut]::Cut($c/4,$r*.47,($c+1)/4,$(if($r -eq 0){.47}else{1}),$wide[$i],0,"$out\$($names[$i]).png")}}
Grid 'combwood-pieces' @('hush-comb-0','hush-comb-1','hush-comb-2','hush-comb-3','hush-comb-4','hush-comb-5','hush-needle-0','hush-needle-1') @(132,184,152,176,128,96,140,140)
Grid 'white-sea-pieces' @('hush-grass-0','hush-seed-0','hush-seed-1','hush-grass-1','hush-broad-0','hush-broad-1','hush-strangler-0','hush-strangler-1') @(150,104,74,160,170,150,136,176)
Grid 'drowned-streets-pieces' @('hush-stilt-0','hush-stilt-1','hush-stilt-2','hush-stilt-3','hush-slab-0','hush-slab-1','hush-slab-2','hush-ring-0') @(152,120,156,110,148,120,128,184)
[HushCut]::Load("$in\rattlejaw-heavy-sand.png");[HushCut]::Cut(0,0,.55,1,124,128,"$out\animal-31.png");[HushCut]::Cut(.55,0,1,1,76,77,"$out\res-128.png")
[HushCut]::Load("$in\hushed-creatures.png");[HushCut]::Cut(0,0,.32,.47,124,128,"$out\animal-28.png");[HushCut]::Cut(.32,.2,.68,.5,124,128,"$out\animal-29.png");[HushCut]::Cut(.68,0,1,.47,124,128,"$out\animal-30.png");[HushCut]::Cut(.5,.5,1,1,124,128,"$out\animal-32.png")
