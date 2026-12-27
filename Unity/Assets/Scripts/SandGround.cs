using System;

namespace ParadigmRealm
{
// Desert sand in the style of the new tiles (owner, 17 Dec 2026: "change the sand aesthetic to the same aesthetic as all the new tile
// style"). Calm, sunlit sand in a few clean tones: long low swells with a soft lee side, fine wind ripples in patches between them
// and a few stones. Painted at the screen's own pixels for the zoom it is seen at, as the fields are (FarmFields.cs), by the same
// light as the dune pictures (from the north-west) and in their colours. It was painted at 64 pixels to a tile and enlarged.
// No Unity types: RealmGame (SandGroundMap.cs) says where sand lies. Lengths are design pixels (a tile is 64 x 40).
public static class SandGround
{
 public sealed class Site
 {
  public int skin,kind,river;/* kind: 0 desert sand, else a LandGround kind; river: the tile's own river, for its room */// 1: the fantasy world's Opal sands (FantasyLand.cs); carried here because sand is painted off the main thread
  public int col,row,width;// width: tiles round the world, 0 if it does not wrap
  public float[] room;     // FarmFields.RW x RH, how far inside the sand each point is; null where all is sand
  public bool[] ends;      // 0-5 the neighbours E, SE, SW, W, NW, NE that are not sand; null where all are
  public double scale;     // screen pixels to a design pixel
 }
internal static double Hash(int x,int y,int s){unchecked{uint h=(uint)(x*374761393+y*668265263+s*1442695041);h=(h^(h>>13))*1274126177u;h^=h>>16;return h/4294967295.0;}}
internal static double Noise(double gx,double gy,double sx,double sy,int s,double round)
 {
  if(round>0)sx=round/Math.Max(1,Math.Round(round/sx));/* a whole number of steps round the world, so that its two ends meet */double x=gx/sx,y=gy/sy;int ix=(int)Math.Floor(x),iy=(int)Math.Floor(y),i1=ix+1;double fx=x-ix,fy=y-iy;if(round>0){int n=(int)Math.Round(round/sx);ix=((ix%n)+n)%n;i1=((i1%n)+n)%n;}
  fx=fx*fx*(3-2*fx);fy=fy*fy*(3-2*fy);double a=Hash(ix,iy,s),b=Hash(i1,iy,s),c=Hash(ix,iy+1,s),d=Hash(i1,iy+1,s);return (a+(b-a)*fx)*(1-fy)+(c+(d-c)*fx)*fy;
 }
internal static uint C(int r,int g,int b){return 0xff000000u|(uint)(r<<16|g<<8|b);}
 // The ground is pixel art, as the trees and soldiers are (owner, 23 Dec 2026, with a picture: the painted ground "ended up looking
 // too oil painting like"): colour is decided once for each design pixel (Texel), in whole tones, and one tone gives way to the
 // next through a pattern of pixels (Weave), never through a blend.
 public const double Texel=.5;/* half a design pixel: at a whole one the owner found the ground "too patchy and pixelated" */
 static readonly int[] Bayer={0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5};
internal static double Snap(double g){return (Math.Floor(g/Texel)+.5)*Texel;}
internal static double Weave(double gx,double gy){int ix=(int)Math.Floor(gx/Texel)&3,iy=(int)Math.Floor(gy/Texel)&3;return (Bayer[iy*4+ix]+.5)/16;}
 // From the shade under a crest to sun on its back.
 static readonly uint[] Tones={C(164,103,55),C(193,134,76),C(218,162,98),C(237,185,119),C(248,204,139),C(255,222,159),C(255,237,183)};
 public static readonly uint Mean=C(237,185,119);
 static readonly uint StoneA=C(206,156,110),StoneB=C(164,108,74),StoneC=C(150,104,66);
 public static int Wide(Site s){return Math.Max(1,(int)Math.Ceiling(2*FarmFields.Side*s.scale));}
 public static int Tallness(Site s){return Math.Max(1,(int)Math.Ceiling(2*FarmFields.High*s.scale));}
 // A count of waves that goes round the world a whole number of times.
internal static double Per(double waves,double round,int by=1){return round>0?Math.Max(1,Math.Round(round*waves/by))*by/round:waves;}
 public static uint[] Paint(Site s)
 {
  int w=Wide(s),h=Tallness(s);var o=new uint[w*h];double step=1/s.scale,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30,round=s.width*64;
  double swellX=Per(1/92.0,round,8),rippleX=Per(.35/9.5,round),bandX=Per(1/150.0,round),gap=Math.Max(3.1,4.2/s.scale);bool fine=s.scale>=.9;
  for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   double x=(px+.5)*step-FarmFields.Side,y=(py+.5)*step-FarmFields.High;if(Math.Abs(y)+Math.Abs(x)*10/32>21||Math.Abs(x)>33)continue;double gx=Snap(ox+x),gy=Snap(oy+y),weave=Weave(gx,gy);x=gx-ox;y=gy-oy;double wx=gx+(Noise(gx,gy,64/5.0,10,945,round)-.5)*30,wy=gy+(Noise(gx,gy,64/4.0,11,947,round)-.5)*18;// wx, wy: the place, pushed about, so no tone ends in a straight line
   double fade=1;if(s.room!=null){double r=Math.Min(FarmFields.RoomIn(s.room,x,y),ToEnd(s.ends,x,y));fade=(r-1.2)/5+(Noise(gx,gy,64/11.0,4.5,951,round)-.5)*.5;fade*=r<.5?0:r<2?(r-.5)/1.5:1;if(fade<=.04)continue;if(fade>1)fade=1;}
   // Dunes after the owner's picture (23 Dec 2026; ChatGPT set out its colours and shapes): sweeping, broken bands across the
   // sand, each a long gently lit back, a stepped golden rise, a narrow pale crest and a short dark lee; stretches of a crest fade out.
   double p=gy/10.0+gx*bandX+.8*Noise(gx,gy,32,18,931,round)+.22*Noise(gx,gy,10,6,933,round),f=p-Math.Floor(p);
   double shape=f<.55?.5+.1*(f/.55):f<.75?.68:f<.83?.86:.3,size=Smooth((Noise(wx,wy,40,22,935,round)-.3)/.3);
   double light=.56+(shape-.56)*size+(Noise(wx,wy,64,44,937,round)-.5)*.1;
   double grain=Hash((int)Math.Floor(gx/Texel),(int)Math.Floor(gy/Texel),943);if(grain>.985)light+=.12;else if(grain<.012)light-=.12;
   light+=(weave-.5)*.1;
   int tone=(int)Math.Floor(light*Tones.Length);tone=tone<0?0:tone>=Tones.Length?Tones.Length-1:tone;uint c=Tones[tone];
   // Pebbles: a few short brown runs lying along the sand.
   {int by=(int)Math.Floor(gy/7),bx=(int)Math.Floor((gx+(by&1)*8)/16),nb=round>0?(int)Math.Round(round/16):0,hb=nb>0?((bx%nb)+nb)%nb:bx;if(Hash(hb,by,965)<.1){int lx=(int)Math.Floor(gx+(by&1)*8)-bx*16-(int)(Hash(hb,by,967)*9),ly=(int)Math.Floor(gy)-by*7-(int)(Hash(hb,by,969)*5),len=2+(int)(Hash(hb,by,971)*4);if(ly==0&&lx>=0&&lx<len)c=Tones[lx==0?1:0];}}
   if(fine)c=Stone(c,gx,gy,round);
   o[py*w+px]=(c&0xffffffu)|((uint)(fade*255)<<24);
  }
  if(s.skin!=0)for(int k=0;k<o.Length;k++)if((o[k]>>24)!=0)o[k]=(o[k]&0xff000000u)|(PixelArt.SkinTone(o[k],3,s.skin)&0xffffffu);
  return o;
 }
 // How far inside the tile a point is from the sides that face other land: the painted swells must be gone there, because the plain
 // sand that wanders over the line is the neighbour's to draw.
internal static double ToEnd(bool[] ends,double x,double y)
 {
  if(ends==null)return 99;double d=99,side=28*(1-Math.Abs(x)/32),slope=28*(1-(10*Math.Abs(x)+32*Math.Abs(y))/640);
  if(ends[x>=0?0:3])d=side;if(ends[y>=0?(x>=0?1:2):(x>=0?5:4)])d=Math.Min(d,slope);
  // The sides just round the corner, for a point near the middle line.
  double far=28*(1-(32*Math.Abs(y)-10*Math.Abs(x))/640);if(ends[y>=0?(x>=0?2:1):(x>=0?4:5)])d=Math.Min(d,far);return d+.5;
 }
 // A few small stones, lit from the north-west, each with its shadow.
 static uint Stone(uint c,double gx,double gy,double round)
 {
  const double CX=64/4.0,CY=13;int cx=(int)Math.Floor(gx/CX),cy=(int)Math.Floor(gy/CY),n=round>0?(int)Math.Round(round/CX):0,h=n>0?((cx%n)+n)%n:cx;if(Hash(h,cy,951)>.13)return c;
  double r=.7+.7*Hash(h,cy,953),dx=gx-(cx+.2+.6*Hash(h,cy,955))*CX,dy=(gy-(cy+.25+.5*Hash(h,cy,957))*CY)*1.35;
  if(dx*dx+dy*dy<r*r)return dx+dy<-.1*r?StoneA:StoneB;dx-=r*.8;dy-=r*.5;return dx*dx*.6+dy*dy*1.6<r*r*.8?StoneC:c;
 }
internal static double Smooth(double v){v=v<0?0:v>1?1:v;return v*v*(3-2*v);}
}
}
