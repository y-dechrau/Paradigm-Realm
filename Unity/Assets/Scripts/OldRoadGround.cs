using System;
namespace ParadigmRealm {
// How a highway of the old world is painted (OldRoads.cs): pixel art in whole tones at the ground's own pixel size, as sand and grass
// are. Two carriageways of pale slabs with a strip of ground between them and a narrow shoulder outside, dead straight; whole slabs
// are gone, others are cracked across, and only here and there is a dash of the old paint left. What is not slab is left clear, so
// the land itself grows through it. The land is seen from above at a slant (a tile's rows lie 30 pixels apart and not 55), so widths
// are measured on the ground as it lies and not on the picture. No Unity types; pixels are ARGB, rows from the top, clear where
// nothing is painted. Everything is worked out from the place in the world, so that neighbouring tiles agree.
public static class OldRoadGround {
 public sealed class Site
 {
  public int col,row,width;   // width: tiles round the world, 0 if it does not wrap
  public int axes;            // Tile.oldWay
  public int arms;            // which of the six ways (World.HexDi) it goes on to the next tile
  public int terrain;public double scale;
 }
 const double Slant=1.848,Half=8.4,Strip=1.1,Long=8;/* half the whole width, half the strip in the middle, the length of a slab */
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 static readonly uint[] Slab={C(134,128,106),C(147,140,116),C(158,151,127),C(171,163,138)};static readonly uint Sun=C(190,181,154),Crack=C(92,87,72),Paint0=C(212,203,170);
 static readonly double[] Ax={1,.5,-.5},Ay={0,.8660254,.8660254};
 // The shadow at its lower edge, in the land's own dark.
 static uint Shade(int terrain){return terrain==3?C(140,92,54):terrain==8?C(92,98,82):terrain==10?C(74,70,64):terrain==16||terrain==20?C(112,102,50):C(52,84,40);}
 public static uint[] Paint(Site s)
 {
  var g=new SandGround.Site{scale=s.scale};int w=SandGround.Wide(g),h=SandGround.Tallness(g);var o=new uint[w*h];double step=1/s.scale,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30,round=s.width*64;uint shade=Shade(s.terrain);
  for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   double x=(px+.5)*step-FarmFields.Side,y=(py+.5)*step-FarmFields.High;if(Math.Abs(y)+Math.Abs(x)*10/32>21||Math.Abs(x)>33)continue;double gx=SandGround.Snap(ox+x),gy=SandGround.Snap(oy+y);
   for(int a=0;a<3;a++){if((s.axes>>a&1)==0)continue;uint c=Tone(s,a,gx,gy,ox,oy,round);if(c==0&&Tone(s,a,gx-.5,gy-.5,ox,oy,round)!=0)c=shade;if(c!=0){o[py*w+px]=c;break;}}
  }
  return o;
 }
 // The slab at a place of the world, 0 where there is none.
 static uint Tone(Site s,int a,double gx,double gy,double ox,double oy,double round)
 {
  double x=gx-ox,y=(gy-oy)*Slant,u=x*Ax[a]+y*Ay[a],v=-x*Ay[a]+y*Ax[a],wide=Math.Abs(v);if(wide>Half||wide<Strip||Math.Abs(u)>33.5)return 0;int side=v<0?0:1;
  // Which slab: numbered by where its middle lies in the world, so that the next tile calls it the same.
  int i=(int)Math.Floor(u/Long);double part=u/Long-i,mid=(i+.5)*Long,mx=ox+mid*Ax[a],my=oy+mid*Ay[a]/Slant;int hx=(int)Math.Round(mx*2),hy=(int)Math.Round(my*2)*2+side,n=(int)Math.Round(round*2);if(n>0)hx=((hx%n)+n)%n;
  double keep=.66;/* how much is left: less towards an end, one carriageway sooner than the other */
  int way=u>=0?a:a+3;if((s.arms>>way&1)==0){double far=Math.Abs(u)-(SandGround.Hash(hx/64,s.row*2+side,1501)*10+4);if(far>0)keep-=far/16;}
  double slab=SandGround.Hash(hx,hy,1503),broken=SandGround.Noise(gx,gy,64/7.0,5,1505,round)*.55+SandGround.Noise(gx,gy,64/20.0,2,1507,round)*.45;
  double hold=keep+(slab-.5)*.34+(SandGround.Noise(gx,gy,64,40,1509+side*2,round)-.5)*.3;
  if(slab>.9||broken>hold)return 0;
  if(wide>Half-1.1)return broken>hold-.12?0:Slab[0];/* the shoulder */
  // The joint between two slabs, and a crack now and then.
  if(part*Long<.75&&SandGround.Hash(hx,hy,1511)<.75)return Crack;
  double own=SandGround.Hash(hx,hy,1513);if(own<.3){double across=(part-.5)*Long+(own/.3-.5)*4+(wide-4.2)*((own*20-Math.Floor(own*20))-.5)*2.2+(SandGround.Noise(gx,gy,64/20.0,2,1515,round)-.5)*2;if(Math.Abs(across)<.42)return Crack;}
  if(broken>hold-.05)return Slab[0];/* the worn edge of a hole */
  // What is left of the paint: dashes along the middle of a carriageway.
  if(Math.Abs(wide-4.2)<.5&&part>.25&&part<.7&&SandGround.Hash(hx,hy,1517)<.3)return Paint0;
  int tone=slab<.25?1:slab<.62?2:3;double grain=SandGround.Noise(gx,gy,64/14.0,2.6,1519,round);if(grain>.72)tone=Math.Min(3,tone+1);else if(grain<.26)tone=Math.Max(0,tone-1);
  if(v<0&&wide>Half-1.8||v>0&&wide<Strip+.7)return tone>1?Sun:Slab[3];/* the edge towards the light */
  return Slab[tone];
 }
}
}
