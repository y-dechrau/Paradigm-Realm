using System;

namespace ParadigmRealm
{
// Farmland as a patchwork of fields (owner, 17 Dec 2026: the farm pictures "contrast greatly with the surrounding farmland hatching.
// i prefer the farm hatching more ... sharpen up the farmland hatching"). The fields are the farm: no picture stands on them.
// Whole plots of wheat, green crops, plough, stubble, orchard and pasture, with hedges between them, laid out over the world, so
// plots run on across tile edges and neighbouring farms are one stretch of country. A plot belongs to the tile its middle lies in,
// so farmland ends at a hedge, not in a blur. Painted at the screen's own pixels for the zoom it is seen at (the older hatching,
// PixelArt.Farmland of 13 Dec, was painted at 64 pixels to a tile and enlarged). ChatGPT reviewed the plan.
// No Unity types: RealmGame (FarmFieldsMap.cs) says what stands round the tile. Lengths are design pixels (a tile is 64 x 40).
public static class FarmFields
{
 public const int Room=7,RW=64+2*Room,RH=40+2*Room;// the grid that says how far the nearest water, hill or river is
 public const double Side=33,High=21;// a picture reaches a pixel past its tile, under its neighbours'
 public sealed class Site
 {
  public int col,row,width;         // width: tiles round the world, 0 if it does not wrap
  public bool[] farm=new bool[7];   // 0-5 the neighbours E, SE, SW, W, NW, NE, 6 the tile itself
  public float[] room;              // RW x RH, distance from ground that can hold no field; null where there is none
  public double scale;              // screen pixels to a design pixel
  internal object laid;             // its plots, worked out once
 }
 static readonly double[] EX={64,32,-32,-64,-32,32,0},EY={0,30,30,0,-30,-30,0};
 const double CW=64/3.0,CH=13.5,Tall=1.5;// the plots' grid: three to a tile's width, so it meets at the world's seam
 static double Hash(int x,int y,int s){unchecked{uint h=(uint)(x*374761393+y*668265263+s*1442695041);h=(h^(h>>13))*1274126177u;h^=h>>16;return h/4294967295.0;}}
 // Slow variation, sx by sy units a step. round: the world's width in units (0 if it has edges), where it must meet itself.
 static double Noise(double gx,double gy,double sx,double sy,int s,double round)
 {
  double x=gx/sx,y=gy/sy;int ix=(int)Math.Floor(x),iy=(int)Math.Floor(y),i1=ix+1;double fx=x-ix,fy=y-iy;if(round>0){int n=(int)Math.Round(round/sx);ix=((ix%n)+n)%n;i1=((i1%n)+n)%n;}fx=fx*fx*(3-2*fx);fy=fy*fy*(3-2*fy);double a=Hash(ix,iy,s),b=Hash(i1,iy,s),c=Hash(ix,iy+1,s),d=Hash(i1,iy+1,s);return (a+(b-a)*fx)*(1-fy)+(c+(d-c)*fx)*fy;
 }
 struct Plot{public double x,y,turnX,turnY,tone;public int kind,id;public bool farm;}
 sealed class Layout{public Plot[] plots;public double ox,oy;public Site s;}
 static Layout Lay(Site s)
 {
  var l=new Layout{s=s,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30};int c0=(int)Math.Floor((l.ox-Side)/CW)-2,c1=(int)Math.Floor((l.ox+Side)/CW)+2,r0=(int)Math.Floor((l.oy-High)/CH)-2,r1=(int)Math.Floor((l.oy+High)/CH)+2;l.plots=new Plot[(c1-c0+1)*(r1-r0+1)];int n=0;
  for(int r=r0;r<=r1;r++)for(int c=c0;c<=c1;c++)
  {
   int h=c;if(s.width>0){int round=s.width*3;h=((c%round)+round)%round;}var p=new Plot();p.x=(c+.15+.7*Hash(h,r,961))*CW-l.ox;p.y=(r+.15+.7*Hash(h,r,963))*CH-l.oy;p.id=h*7919+r*104729;
   // Whose land the plot is: the nearest tile's.
   double best=1e9;int own=6;for(int k=0;k<7;k++){double dx=p.x-EX[k],dy=(p.y-EY[k])*1.6,d=dx*dx+dy*dy;if(d<best-1e-6){best=d;own=k;}}p.farm=s.farm[own];
   double kind=Hash(h,r,969);p.kind=kind<.32?0:kind<.55?1:kind<.71?2:kind<.81?3:kind<.89?4:5;
   // Rows lie in one of six ways, none quite level or upright, so they stay clean on the screen's own grid.
   double a=(.5+(int)(Hash(h,r,971)*6))*Math.PI/6;p.turnX=Math.Cos(a);p.turnY=Math.Sin(a);p.tone=.94+.12*Hash(h,r,973);l.plots[n++]=p;
  }
  return l;
 }
 // The plot a point lies in, the next one, and how far the line between them is (measured on level ground).
 static void At(Layout l,double x,double y,out int one,out int two,out double line)
 {
  double gx=l.ox+x,gy=l.oy+y;x+=(Noise(gx,gy,8,6,981,l.s.width*64)-.5)*2.2;y+=(Noise(gx,gy,8,6,983,l.s.width*64)-.5)*1.5;double d1=1e18,d2=1e18;one=two=0;var q=l.plots;
  for(int i=0;i<q.Length;i++){double dx=x-q[i].x,dy=(y-q[i].y)*Tall,d=dx*dx+dy*dy;if(d<d1){d2=d1;two=one;d1=d;one=i;}else if(d<d2){d2=d;two=i;}}
  double ax=q[one].x-q[two].x,ay=(q[one].y-q[two].y)*Tall;line=(d2-d1)/(2*Math.Sqrt(ax*ax+ay*ay)+1e-9);
 }
 static float RoomAt(Site s,double x,double y){return s.room==null?99:RoomIn(s.room,x,y);}
 public static float RoomIn(float[] r,double x,double y){double u=x+32+Room-.5,v=y+20+Room-.5;int i=(int)Math.Floor(u),j=(int)Math.Floor(v);i=i<0?0:i>RW-2?RW-2:i;j=j<0?0:j>RH-2?RH-2:j;u-=i;v-=j;u=u<0?0:u>1?1:u;v=v<0?0:v>1?1:v;return (float)((r[j*RW+i]*(1-u)+r[j*RW+i+1]*u)*(1-v)+(r[(j+1)*RW+i]*(1-u)+r[(j+1)*RW+i+1]*u)*v);}
 // What grows at a point of the tile: 0 wheat, 1 a green crop, 2 anything else; -1 where no field lies or on a hedge.
 public static int Grows(Site s,double x,double y){var l=s.laid as Layout;if(l==null)s.laid=l=Lay(s);int a,b;double line;At(l,x,y,out a,out b,out line);var p=l.plots[a];return !p.farm||line<1.8||RoomAt(s,x,y)<3.5?-1:p.kind<2?p.kind:2;}
 // Where a road would have to cross a crop: the inside of a plot, not the hedge line round it or open land (FarmKeepOff).
 public static bool[] Crops(Site s){var l=Lay(s);var o=new bool[64*40];for(int y=0;y<40;y++)for(int x=0;x<64;x++){int a,b;double line;At(l,x+.5-32,y+.5-20,out a,out b,out line);o[y*64+x]=l.plots[a].farm&&line>1.3&&RoomAt(s,x+.5-32,y+.5-20)>2;}return o;}
 // ---------- paint ----------
 static uint C(int r,int g,int b){return 0xff000000u|(uint)(r<<16|g<<8|b);}
 static uint Lit(uint c,double f){int r=(int)((c>>16&255)*f),g=(int)((c>>8&255)*f),b=(int)((c&255)*f);return (c&0xff000000u)|(uint)(Math.Min(255,r)<<16|Math.Min(255,g)<<8|Math.Min(255,b));}
 static readonly uint WheatA=C(240,206,98),WheatB=C(220,178,72),WheatC=C(176,130,48),LeafA=C(150,192,80),LeafB=C(106,150,56),LeafC=C(70,106,44),SoilA=C(160,116,74),SoilB=C(130,90,56),SoilC=C(98,66,42),StubA=C(214,190,120),StubB=C(190,162,94),StubC=C(150,120,62),GrassA=C(134,166,74),GrassB=C(120,152,66),GrassC=C(94,126,52),TreeA=C(112,152,58),TreeB=C(70,110,42),TreeC=C(38,66,32),HedgeA=C(100,136,56),HedgeB=C(62,94,42),HedgeC=C(36,60,32),Track=C(172,144,94);
 public static int Wide(Site s){return Math.Max(1,(int)Math.Ceiling(2*Side*s.scale));}
 public static int Tallness(Site s){return Math.Max(1,(int)Math.Ceiling(2*High*s.scale));}
 public static uint[] Paint(Site s)
 {
  var l=Lay(s);int w=Wide(s),h=Tallness(s);var o=new uint[w*h];double k=s.scale,step=1/k;
  for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   double x=(px+.5)*step-Side,y=(py+.5)*step-High;if(Math.Abs(y)+Math.Abs(x)*10/32>21||Math.Abs(x)>33)continue;
   bool soft;uint c=Sample(l,x,y,k,out soft);
   // Crops keep their hard pixels; only lines between plots are smoothed, and everything when a tile is very small.
   if(soft||k<1.1){int a=0,r=0,g=0,b=0;bool no;for(int i=0;i<4;i++){uint q=Sample(l,x+((i&1)-.5)*step*.5,y+((i>>1)-.5)*step*.5,k,out no);int qa=(int)(q>>24);a+=qa;r+=(int)(q>>16&255)*qa;g+=(int)(q>>8&255)*qa;b+=(int)(q&255)*qa;}if(a==0)continue;c=(uint)(a/4)<<24|(uint)(r/a)<<16|(uint)(g/a)<<8|(uint)(b/a);}
   o[py*w+px]=c;
  }
  return o;
 }
 static uint Sample(Layout l,double x,double y,double k,out bool soft)
 {
  soft=false;double room=RoomAt(l.s,x,y);if(room<1.1)return 0;int a,b;double line;At(l,x,y,out a,out b,out line);var p=l.plots[a];var q=l.plots[b];double gx=l.ox+x,gy=l.oy+y,round=l.s.width*64,least=.55/k;
  // Which way the nearest line lies: to the north-west of here, its hedge's shadow falls on this ground.
  double nx=q.x-p.x,ny=(q.y-p.y)*Tall,nl=Math.Sqrt(nx*nx+ny*ny)+1e-9,toward=(-nx*.55-ny*.83)/nl;
  if(!p.farm){if(q.farm&&toward>.15&&line<1.5){soft=true;return 0x50101806u;}return 0;}
  bool edge=!q.farm;double bush=Noise(gx,gy,3.2,2.4,985,round),thick=Math.Max(least,(edge?1.35:.72)+(bush-.35)*.9);
  if(room<2.4){soft=true;line=Math.Min(line,(room-1.1)*.8);edge=true;thick=Math.Max(least,1);toward=.3;}
  soft|=line<thick+1.2/k;
  if(line<thick)
  {
   int pair=unchecked(p.id*31^q.id*31);if(!edge&&Noise(gx,gy,64/13.0,4,pair&1023,round)>.82)return Track;// a gate, and the trodden way through it
   return bush>.62?HedgeA:bush>.36||toward<-.2&&bush>.28?HedgeB:HedgeC;
  }
  double shade=p.tone*(.95+.1*Noise(gx,gy,64/3.0,15,987,round));if(toward>.15&&line<thick+1.5)shade*=.76;
  // Rows: so many units apart, but never closer than three pixels of the screen; counted from the plot's middle, so every tile agrees.
  double ux=x-p.x,uy=y-p.y,u=ux*p.turnX+uy*Tall*p.turnY,v=-ux*p.turnY+uy*Tall*p.turnX,grain=Hash((int)Math.Floor(ux*k*.5),(int)Math.Floor(uy*k*.5),965);uint c;
  if(p.kind==0){double f=Part(u/Math.Max(3,3.2/k));c=f<.42?WheatA:f<.74?WheatB:WheatC;if(f<.42&&grain>.8)c=WheatB;}
  else if(p.kind==1){double f=Part(u/Math.Max(3.5,3.6/k)),g=Part(v/Math.Max(2.6,3/k));c=f<.62?(g<.3?LeafB:f<.3?LeafA:LeafB):LeafC;}
  else if(p.kind==2){double f=Part(u/Math.Max(2.9,3.2/k));c=f<.36?SoilA:f<.7?SoilB:SoilC;if(grain>.93)c=SoilA;}
  else if(p.kind==3)
  {
   double f=Part(u/Math.Max(3.4,3.2/k));c=f<.7?StubA:StubB;double m=Part(u/7.5)-.5,n=Part(v/8.5)-.5,d=m*m*56+n*n*72;// stooks, and the shadow each throws
   if(d<2.3)c=m*p.turnX-n*p.turnY<0?WheatA:WheatC;else if(d<4.4&&m*p.turnX-n*p.turnY>0)c=StubC;
  }
  else if(p.kind==4){double m=Part(u/5.4)-.5,n=Part(v/5.4)-.5,d=(m*m+n*n)*29,lit=(m*p.turnX-n*p.turnY)+(m*p.turnY+n*p.turnX);c=d<2.9?(lit<-.1?TreeA:TreeB):d<5&&lit>0?TreeC:GrassB;}
  else{double t=Noise(gx,gy,2.56,1.8,989,round);c=t>.8?GrassC:t<.3?GrassA:GrassB;}
  return Lit(c,shade);
 }
 static double Part(double v){return v-Math.Floor(v);}
}
}
