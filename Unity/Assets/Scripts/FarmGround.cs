using System;
using System.Collections.Generic;
namespace ParadigmRealm {
// Farms set into their land (owner report, 12 Dec 2026: "the tile developments do not blend in well enough with the map"). Every
// farm picture stands on its own olive meadow lawn with a dark line round it, so on savanna, steppe or sand a farm was a green
// hexagon pasted on yellow ground. Towns, gateways and camps were set into their land before (SceneryArt.SettledFoot, CampFoot);
// farms are hexagonal, not diamonds, and their crops are green too, so they get their own treatment, made when a picture is first
// used on a kind of land:
//  - The lawn is found from the picture itself: the commonest olive green just inside its edge, and whatever of that colour can be
//    reached from the edge without crossing an outline. Crops, trees, walls, paths and roofs are other colours or are walled off
//    by their outlines, and keep every pixel.
//  - The dark line round the old base goes wherever it ran beside lawn.
//  - The lawn dissolves raggedly toward the edge of the picture, over about a fifth of its width, so the tile's own ground shows
//    through more and more and no outline of the old base is left. Bare earth at the edge fades over a few pixels.
//  - What lawn is left is tinted most of the way to the colour of the land the farm stands on (Tint), keeping its light and dark
//    flecks, so a farm on savanna stands on savanna-coloured ground and one in the jungle on jungle green.
// Pixels are 0xAARRGGBB with row 0 at the top, as in SceneryArt. Nothing in the rules reads this.
public static class FarmGround {
 static int R(uint p){return (int)(p>>16&255);}static int G(uint p){return (int)(p>>8&255);}static int B(uint p){return (int)(p&255);}static int A(uint p){return (int)(p>>24);}
 static int Bright(uint p){return R(p)+G(p)+B(p);}
 // Olive to yellow-green meadow: red and green close together and well above blue; never the bright yellow of wheat (red well
 // above green) nor the deep greens of trees and vines (green well above red, or dark).
 static bool Meadow(uint p){return A(p)>=40&&Math.Abs(R(p)-G(p))<=30&&G(p)>=B(p)+40&&Bright(p)>=190&&Bright(p)<=440;}
 static bool Earthy(uint p){return A(p)>=40&&R(p)>G(p)&&G(p)>=B(p)+10&&Bright(p)>=150&&Bright(p)<=560;}
 public static bool IsFarm(string slot){return slot!=null&&slot.StartsWith("farm-");}
 // What the last Blend found (for checks): lawn pixels, and how many of them were made fully clear.
 public static int LastLawn,LastCleared;
 public const float LawnBand=.2f,TintStrength=.72f;public const int LawnDensity=72;
 // The cut picture, and in lawn (same length) how much each pixel is lawn: 0 not lawn, 255 lawn.
 public static uint[] Blend(uint[] src,int w,int h,out byte[] lawn){
  var px=(uint[])src.Clone();int n=w*h;LastLawn=0;LastCleared=0;lawn=new byte[n];
  // How far each solid pixel is from the open air round the picture (4-neighbour steps), up to a limit.
  int far=Math.Max(24,w/3);var depth=new int[n];var queue=new Queue<int>();
  for(int i=0;i<n;i++)depth[i]=A(px[i])>=40?far:0;
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){int k=y*w+x;if(depth[k]==0)continue;
   bool edge=x==0||y==0||x==w-1||y==h-1||depth[k-1]==0||depth[k+1]==0||depth[k-w]==0||depth[k+w]==0;if(edge){depth[k]=1;queue.Enqueue(k);}}
  while(queue.Count>0){int k=queue.Dequeue(),x=k%w,y=k/w,d=depth[k]+1;if(d>=far)continue;
   if(x>0&&depth[k-1]>d){depth[k-1]=d;queue.Enqueue(k-1);}if(x<w-1&&depth[k+1]>d){depth[k+1]=d;queue.Enqueue(k+1);}
   if(y>0&&depth[k-w]>d){depth[k-w]=d;queue.Enqueue(k-w);}if(y<h-1&&depth[k+w]>d){depth[k+w]=d;queue.Enqueue(k+w);}}
  // The lawn's own colour: the meadow pixels in a band just inside the edge of the lower two thirds (the base, not the treetops).
  long sr=0,sg=0,sb=0;int greens=0,band=0;
  for(int y=h/3;y<h;y++)for(int x=0;x<w;x++){int k=y*w+x;if(depth[k]<2||depth[k]>10)continue;band++;uint p=px[k];if(!Meadow(p))continue;sr+=R(p);sg+=G(p);sb+=B(p);greens++;}
  if(band==0||greens*100<band*15)return px;   // no lawn round this one: it is left as drawn
  int lr=(int)(sr/greens),lg=(int)(sg/greens),lb=(int)(sb/greens);
  Func<uint,bool> isLawn=p=>Meadow(p)&&Math.Abs(R(p)-lr)+Math.Abs(G(p)-lg)+Math.Abs(B(p)-lb)<=110;
  // The flood runs from the edge only through lawn that is lawn on every side, so it cannot slip through a one-pixel gap in the
  // outline of a tree or bush whose leaves are the lawn's colour; what it reached then grows two pixels to take the lawn's fringe.
  var open=new bool[n];var like=new bool[n];for(int k=0;k<n;k++)like[k]=depth[k]>0&&isLawn(px[k]);
  var core=new bool[n];for(int y=1;y<h-1;y++)for(int x=1;x<w-1;x++){int k=y*w+x;core[k]=like[k]&&like[k-1]&&like[k+1]&&like[k-w]&&like[k+w];}
  for(int k=0;k<n;k++)if(like[k]&&depth[k]<=5&&k/w>=h/4){open[k]=true;queue.Enqueue(k);}
  while(queue.Count>0){int k=queue.Dequeue(),x=k%w,y=k/w;
   for(int d=0;d<4;d++){int nx=x+(d==0?1:d==1?-1:0),ny=y+(d==2?1:d==3?-1:0);if(nx<0||ny<0||nx>=w||ny>=h)continue;int q=ny*w+nx;if(open[q]||!core[q])continue;open[q]=true;queue.Enqueue(q);}}
  for(int pass=0;pass<2;pass++){var grow=new List<int>();
   for(int y=1;y<h-1;y++)for(int x=1;x<w-1;x++){int k=y*w+x;if(open[k]||!like[k])continue;if(open[k-1]||open[k+1]||open[k-w]||open[k+w])grow.Add(k);}
   foreach(int k in grow)open[k]=true;}
  // The dark line round the base and the shaded strip of its side: dark pixels at the very edge, below the treetops, with lawn
  // beside them. They are cleared outright.
  var rim=new List<int>();
  for(int y=h/4;y<h;y++)for(int x=0;x<w;x++){int k=y*w+x;if(open[k]||depth[k]<1||depth[k]>3)continue;uint p=px[k];if(Bright(p)>=330)continue;
   bool beside=false;for(int dy=-2;dy<=2&&!beside;dy++)for(int dx=-2;dx<=2;dx++){int nx=x+dx,ny=y+dy;if(nx<0||ny<0||nx>=w||ny>=h)continue;if(open[ny*w+nx]){beside=true;break;}}
   if(beside)rim.Add(k);}
  // Lawn is a flat sweep of that colour. The lit leaves of trees, palms and vines are the same colour in small patches among
  // darker greens, so a pixel counts as lawn only where most of the solid pixels round it are lawn (or the rim) too.
  var isRim=new bool[n];foreach(int k in rim)isRim[k]=true;var keep=new bool[n];
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){int k=y*w+x;if(!open[k])continue;int solid=0,same=0;
   for(int dy=-3;dy<=3;dy++)for(int dx=-3;dx<=3;dx++){int nx=x+dx,ny=y+dy;if(nx<0||ny<0||nx>=w||ny>=h)continue;int q=ny*w+nx;if(depth[q]==0)continue;solid++;if(open[q]||isRim[q])same++;}
   keep[k]=same*100>=solid*LawnDensity;}
  open=keep;
  foreach(int k in rim){bool beside=false;int x=k%w,y=k/w;for(int dy=-2;dy<=2&&!beside;dy++)for(int dx=-2;dx<=2;dx++){int nx=x+dx,ny=y+dy;if(nx<0||ny<0||nx>=w||ny>=h)continue;if(open[ny*w+nx]){beside=true;break;}}
   if(beside){px[k]&=0xFFFFFFu;LastCleared++;}}
  for(int k=0;k<n;k++)if(open[k]){lawn[k]=255;LastLawn++;}
  // The lawn dissolves toward the edge: nothing at the edge, whole a fifth of the picture's width inside, raggedly.
  float reach=Math.Max(8f,w*LawnBand);
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){int k=y*w+x;if(!open[k])continue;uint p=px[k];
   float jitter=(((x*73856093)^(y*19349663))&15)/15f*2f-1f,wave=(float)(Math.Sin(x*.21+y*.13)+Math.Sin(x*.09-y*.17))*.5f;
   float f=(depth[k]-1.5f+jitter*2.6f+wave*3.2f)/reach;if(f>=1)continue;if(f<=0){px[k]=p&0xFFFFFFu;LastCleared++;continue;}
   f=f*f*(3-2*f);px[k]=((uint)(A(p)*f)<<24)|(p&0xFFFFFFu);}
  // Bare earth and paths that ran to the edge fade out over a few pixels instead of ending in a cut.
  for(int y=h/4;y<h;y++)for(int x=0;x<w;x++){int k=y*w+x;if(open[k]||depth[k]<1||depth[k]>4)continue;uint p=px[k];if(A(p)<40||!Earthy(p))continue;
   float jitter=(((x*73856093)^(y*19349663))&7)/7f;float f=(depth[k]-1+jitter)/4f;if(f>=1)continue;f=f*f*(3-2*f);px[k]=((uint)(A(p)*f)<<24)|(p&0xFFFFFFu);}
  // Loose specks left where the rim ran: tiny islands of solid pixels with nothing round them.
  var seen=new bool[n];var island=new List<int>();
  for(int k=0;k<n;k++){if(seen[k]||A(px[k])<40)continue;island.Clear();queue.Clear();seen[k]=true;queue.Enqueue(k);
   while(queue.Count>0){int c=queue.Dequeue();island.Add(c);int x=c%w,y=c/w;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int nx=x+dx,ny=y+dy;if(nx<0||ny<0||nx>=w||ny>=h)continue;int q=ny*w+nx;if(seen[q]||A(px[q])<40)continue;seen[q]=true;queue.Enqueue(q);}}
   if(island.Count<=5)foreach(int c in island)px[c]&=0xFFFFFFu;}
  return px;
 }
 // The cut picture with its lawn tinted toward the colour of the land it stands on (red, green and blue 0-255). Each lawn pixel
 // keeps its own lightness against the lawn's average, so the flecks and shading of the meadow stay.
 public static uint[] Tint(uint[] cut,byte[] lawn,int r,int g,int b,float strength=TintStrength){
  var px=(uint[])cut.Clone();long sum=0;int count=0;for(int k=0;k<px.Length;k++)if(lawn[k]!=0){sum+=Bright(px[k]);count++;}
  if(count==0)return px;float mean=Math.Max(1f,sum/(float)count),land=Math.Max(1f,r+g+b);
  for(int k=0;k<px.Length;k++){if(lawn[k]==0)continue;uint p=px[k];
   // The land's colour at this pixel's lightness (kept within a moderate range, so sand does not glare nor jungle go black).
   float light=Bright(p)/mean;if(light<.6f)light=.6f;else if(light>1.5f)light=1.5f;
   float tr=r*light,tg=g*light,tb=b*light;
   int nr=(int)(R(p)+(tr-R(p))*strength),ng=(int)(G(p)+(tg-G(p))*strength),nb=(int)(B(p)+(tb-B(p))*strength);
   nr=nr<0?0:nr>255?255:nr;ng=ng<0?0:ng>255?255:ng;nb=nb<0?0:nb>255?255:nb;
   px[k]=(p&0xFF000000u)|((uint)nr<<16)|((uint)ng<<8)|(uint)nb;}
  return px;
 }
}
// The usual colour of a kind of land as the map paints it: the average of its ground painter over a patch.
public static partial class PixelArt {
 public static uint GroundAverage(int land){long r=0,g=0,b=0;int n=0;
  for(int y=0;y<24;y++)for(int x=0;x<24;x++){uint p=Ground(land,x*7+3,y*5+2,0);r+=p>>16&255;g+=p>>8&255;b+=p&255;n++;}
  return (uint)((r/n)<<16|(g/n)<<8|(b/n));}
}
}
