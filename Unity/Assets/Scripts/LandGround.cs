using System;

namespace ParadigmRealm
{
// The ground of the other open lands in the manner of the desert sand (owner, 22 Dec 2026, night: "all main backgrounds i.e.
// grassland, bogs, savanna their art style needs to be changed to suit the style that we are now adopting. you have already made
// the change with the desert tile"). The old ground was noise at one pixel's grain: speckled grass, grey static for tundra, hard
// blue squares in a bog. Here each land is calm ground in a few clean tones: broad soft patches of light and shade, a second
// colour in places (drier grass, bare earth, peat, lichen), and a few small things lit from the north-west like everything else:
// tufts, flowers, stones, pools, cracks. Painted at the screen's own pixels by SandGroundMap.cs, exactly as the sand is, with the
// sand's helpers; lengths are design pixels (a tile is 64 x 40). No Unity types.
public static class LandGround
{
 public const int Grass=1,Savanna=2,Bog=3,Tundra=4,Steppe=5,Waste=6,Ice=7,Kinds=8;
 // Which painted ground a kind of land has: 0 none (the desert is SandGround's own). A river's banks are meadow.
 public static int Kind(int terrain){switch(terrain){case 0:case 7:return Grass;case 16:return Savanna;case 9:return Bog;case 8:return Tundra;case 20:return Steppe;case 10:return Waste;case 14:case 15:return Ice;default:return 0;}}
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 static uint Mix(uint a,uint b,double t){int ar=(int)(a>>16&255),ag=(int)(a>>8&255),ab=(int)(a&255),br=(int)(b>>16&255),bg=(int)(b>>8&255),bb=(int)(b&255);return C((int)(ar+(br-ar)*t),(int)(ag+(bg-ag)*t),(int)(ab+(bb-ab)*t));}
 static uint[] Ramp(int r0,int g0,int b0,int r1,int g1,int b1){var o=new uint[7];for(int k=0;k<7;k++){double t=k/6.0;o[k]=C((int)(r0+(r1-r0)*t),(int)(g0+(g1-g0)*t),(int)(b0+(b1-b0)*t));}return o;}
 // From shade to sun, for the land itself and for the second colour that lies on it in places.
 static readonly uint[][] Main={null,Ramp(44,98,40,142,188,68),Ramp(152,130,62,226,206,120),Ramp(46,68,44,100,124,70),Ramp(108,116,96,170,176,148),Ramp(116,108,58,224,210,130),Ramp(98,90,80,168,158,140),Ramp(192,210,226,250,253,255)};
 static readonly uint[][] Other={null,Ramp(78,118,38,166,190,72),Ramp(116,124,54,190,188,94),Ramp(64,58,40,120,112,70),Ramp(150,158,150,214,220,216),Ramp(100,112,58,180,184,102),Ramp(78,74,72,132,126,120),Ramp(168,194,220,226,240,250)};
 public static uint Mean(int kind){return Main[kind][3];}
 // How much of the land the second colour takes, how strong the broad light is, and how many small things stand on it.
 static readonly double[] Share={0,.34,.3,.38,.36,.3,.3,.28},Swing={0,.5,.46,.44,.4,.46,.42,.5},Tufts={0,0,0,0,0,0,0,0}/* owner, 23 Dec 2026: "i dont like those small triangular like features": no tufts on any land */,Stones={0,.02,.05,.02,.16,.06,.2,.03};
 public static uint[] Paint(SandGround.Site s)
 {
  int kind=s.kind,w=SandGround.Wide(s),h=SandGround.Tallness(s);var o=new uint[w*h];double step=1/s.scale,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30,round=s.width*64;bool fine=s.scale>=.9;
  uint[] main=Main[kind],other=Other[kind];int sd=1000+kind*40;
  for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   double x=(px+.5)*step-FarmFields.Side,y=(py+.5)*step-FarmFields.High;if(Math.Abs(y)+Math.Abs(x)*10/32>21||Math.Abs(x)>33)continue;double gx=ox+x,gy=oy+y;
   double wx=gx+(SandGround.Noise(gx,gy,64/5.0,10,sd+1,round)-.5)*26,wy=gy+(SandGround.Noise(gx,gy,64/4.0,11,sd+2,round)-.5)*16;
   double fade=1;if(s.room!=null||s.ends!=null){double r=Math.Min(s.room!=null?FarmFields.RoomIn(s.room,x,y):99,SandGround.ToEnd(s.ends,x,y));fade=(r-1.2)/5+(SandGround.Noise(gx,gy,64/11.0,4.5,sd+3,round)-.5)*.5;fade*=r<.5?0:r<2?(r-.5)/1.5:1;if(fade<=.04)continue;if(fade>1)fade=1;}
   // Broad light and shade, then a closer one; the land rolls a little and no more.
   double light=.5+(SandGround.Noise(wx,wy,64,52,sd+4,round)-.5)*Swing[kind]+(SandGround.Noise(wx,wy,64/2.5,17,sd+5,round)-.5)*.3+(SandGround.Noise(wx,wy,64/7.0,6,sd+6,round)-.5)*.1;
   // Depth (owner, 23 Dec 2026: "the grass and dry steppe needs more depth"): the land has a height that rolls, lit from the upper
   // left as everything on the map is, so slopes facing the light are brighter and those facing away are in shade.
   bool deep=kind==Grass||kind==Steppe;double rise=0;
   if(deep){double e=2.4;rise=Height(wx+e,wy+e*.7,sd,round)-Height(wx-e,wy-e*.7,sd,round);light+=rise*(kind==Grass?3.0:3.6);}
   // Snow lies in long drifts, as the sand does.
   if(kind==Ice){double p=gy/31.0+gx*SandGround.Per(1/104.0,round,8)+SandGround.Noise(gx,gy,64/1.5,30,sd+7,round)*1.2,f=p-Math.Floor(p);double size=SandGround.Smooth((SandGround.Noise(wx,wy,64/1.25,26,sd+8,round)-.36)/.4);light+=size*(f<.78?.16*(f/.78)*(f/.78):-.3*Math.Sin((f-.78)/.22*Math.PI*.85+.25));}
   // The second colour in patches with a wandering edge.
   double patch=SandGround.Noise(wx,wy,64,34,sd+9,round)+(SandGround.Noise(gx,gy,64/6.0,7,sd+10,round)-.5)*.16;bool second=patch<Share[kind];
   uint[] ramp=second?other:main;
   double grain=SandGround.Hash((int)Math.Floor(gx*s.scale*.5),(int)Math.Floor(gy*s.scale*.5),sd+11);if(grain>.988)light+=.09;else if(grain<.01)light-=.09;
   int tone=(int)Math.Floor(light*7);tone=tone<0?0:tone>6?6:tone;uint c=ramp[tone];
   // Grassland after the owner's picture (23 Dec 2026): one green that brightens and darkens softly, the warmer grass melting into
   // it, with no hard edge between tones; then small dabs of darker and lighter grass, round ones.
   if(deep)
   {
    double v=light*7-.5;int t0=(int)Math.Floor(v);t0=t0<0?0:t0>6?6:t0;int t1=t0<6?t0+1:6;double f=SandGround.Smooth((v-t0-.2)/.6),warm=SandGround.Smooth((Share[kind]-patch)/.1+.5);
    c=Mix(Mix(main[t0],main[t1],f),Mix(other[t0],other[t1],f),warm);
    c=Lie(c,kind,wx,wy,gx,gy,round,sd,rise);
    if(fine){c=Mass(c,kind,gx,gy,round,sd);if(kind==Grass)c=Dab(c,gx,gy,round,sd);}
   }
   if(fine)
   {
    if(kind==Bog)c=Pool(c,gx,gy,round,sd);
    if(kind==Waste)c=Crack(c,ramp,tone,gx,gy,round,sd);
    if(Stones[kind]>0)c=Stone(c,gx,gy,round,sd,Stones[kind],kind);
    if(Tufts[kind]>0)c=Tuft(c,ramp,tone,gx,gy,round,sd,Tufts[kind],kind);
    if(kind==Grass)c=Flower(c,gx,gy,round,sd);
   }
   o[py*w+px]=(c&0xffffffu)|((uint)(fade*255)<<24);
  }
  if(s.skin!=0){int land=kind==Grass?0:kind==Savanna?16:kind==Bog?9:kind==Tundra?8:kind==Steppe?20:kind==Waste?10:14;for(int k=0;k<o.Length;k++)if((o[k]>>24)!=0)o[k]=(o[k]&0xff000000u)|(PixelArt.SkinTone(o[k],land)&0xffffffu);}
  return o;
 }
 // One thing to a cell of a grid that goes round the world: where it stands in the cell and its own numbers.
 static bool Cell(double gx,double gy,double cw,double ch,double round,int seed,double chance,out double dx,out double dy,out double a,out double b,double low=.3,double span=.45)
 {
  int cx=(int)Math.Floor(gx/cw),cy=(int)Math.Floor(gy/ch),n=round>0?(int)Math.Round(round/cw):0,hx=n>0?((cx%n)+n)%n:cx;dx=dy=a=b=0;if(SandGround.Hash(hx,cy,seed)>chance)return false;
  a=SandGround.Hash(hx,cy,seed+1);b=SandGround.Hash(hx,cy,seed+2);dx=gx-(cx+.22+.56*SandGround.Hash(hx,cy,seed+3))*cw;dy=gy-(cy+low+span*SandGround.Hash(hx,cy,seed+4))*ch;/* low, span: where in its cell it stands, so that nothing is cut by the cell */return true;
 }
 // A tuft: a few blades in a fan, light on the left, dark on the right, with a little shade at its foot.
 static uint Tuft(uint c,uint[] ramp,int tone,double gx,double gy,double round,int sd,double chance,int kind)
 {
  double dx,dy,a,b;if(!Cell(gx,gy,64/7.0,7,round,sd+20,chance,out dx,out dy,out a,out b,.56,.3))return c;double tall=1.7+1.5*a,half=.9+.9*b;
  if(dy<=.3&&dy>=-tall){double wide=(1-(-dy)/tall)*half+.3;if(Math.Abs(dx)<=wide){bool dry=kind==Savanna||kind==Steppe||kind==Bog&&b>.5;uint lit=dry?C(226,204,120):ramp[Math.Min(6,tone+2)],dark=dry?C(150,122,58):ramp[Math.Max(0,tone-3)];if(kind==Bog&&!dry){lit=C(120,140,70);dark=C(40,58,36);}return dx<-.15?lit:dark;}}
  dx-=half*.9;dy-=.5;return dx*dx*.5+dy*dy*2.2<half*half*.6?ramp[Math.Max(0,tone-2)]:c;
 }
 // The height of open land: broad swells, closer rises, and a little unevenness. Goes round the world as the noise does.
 static double Height(double x,double y,int sd,double round){return SandGround.Noise(x,y,64,46,sd+60,round)*.56+SandGround.Noise(x,y,64/2.5,17,sd+61,round)*.3+SandGround.Noise(x,y,64/6.0,7.5,sd+62,round)*.14;}
 // What lies on rolling land: where water gathers the growth is darker and lusher in winding lines; where the ground is worn the
 // earth shows. On the steppe the lines are dry gullies with a pale bank, pale dusty soil shows widely, and straw stands on the lit side.
 static uint Lie(uint c,int kind,double wx,double wy,double gx,double gy,double round,int sd,double rise)
 {
  double run=SandGround.Noise(wx,wy,64/1.5,30,sd+50,round)-.5,off=Math.Abs(run),some=SandGround.Smooth((SandGround.Noise(gx,gy,64,40,sd+51,round)-.5)/.2);
  double worn=SandGround.Noise(wx,wy,64/4.0,9,sd+52,round)+(SandGround.Noise(gx,gy,64/12.0,3.2,sd+53,round)-.5)*.3,where=SandGround.Noise(gx,gy,64/1.25,36,sd+54,round);
  if(kind==Grass)
  {
   if(off<.055){double k=1-off/.055;c=Mix(c,C(34,90,46),.26*k*k*some);}
   double bare=SandGround.Smooth((worn-.7)/.07)*SandGround.Smooth((where-.5)/.14);if(bare>0)c=Mix(c,C(150,132,80),.46*bare);
   if(rise>.02)c=Mix(c,C(186,206,92),Math.Min(.3,(rise-.02)*3));
  }
  else
  {
   double bare=SandGround.Smooth((worn-.56)/.1)*SandGround.Smooth((where-.34)/.2);if(bare>0)c=Mix(c,C(220,206,158),.5*bare);
   if(rise>.015)c=Mix(c,C(236,214,128),Math.Min(.36,(rise-.015)*4));
   if(off<.022)c=Mix(c,C(110,96,58),.4*(1-off/.022)*some);else if(run<0&&off<.05)c=Mix(c,C(232,220,170),.24*(1-(off-.022)/.028)*some);
  }
  return c;
 }
 // A mass of growth: a low rounded clump, lit on its upper left edge, with its shadow on the ground to the lower right. Never a pointed shape.
 static uint Mass(uint c,int kind,double gx,double gy,double round,int sd)
 {
  double dx,dy,a,b;if(!Cell(gx,gy,64/5.0,8,round,sd+56,kind==Grass?.6:.42,out dx,out dy,out a,out b,.34,.3))return c;if(SandGround.Noise(gx,gy,64/1.6,26,sd+57,round)<(kind==Grass?.4:.5))return c;
  double rx=1.5+1.2*a,ry=.85+.6*b,q=dx*dx/(rx*rx)+dy*dy/(ry*ry);
  if(q<1){double lit=-(dx/rx+dy/ry*1.2);uint body=kind==Grass?C(38,92,40):C(124,122,62),top=kind==Grass?C(168,206,88):C(232,214,132);c=Mix(c,body,.34*(1-q*q));if(lit>.35)c=Mix(c,top,Math.Min(.5,(lit-.35)*.6)*(1-q*.5));return c;}
  double sx=dx-.9,sy=dy-.7,qs=sx*sx/(rx*rx)+sy*sy/(ry*ry);if(qs<1)c=Mix(c,kind==Grass?C(24,62,36):C(88,80,50),.34*(1-qs));return c;
 }
 // A dab of grass: a small round touch a little darker than the ground, or now and then lighter. Never a pointed shape.
 static uint Dab(uint c,double gx,double gy,double round,int sd)
 {
  double dx,dy,a,b;if(!Cell(gx,gy,64/10.0,4.5,round,sd+44,.5,out dx,out dy,out a,out b))return c;if(SandGround.Noise(gx,gy,64/2.0,18,sd+45,round)<.38)return c;
  double rx=.8+.9*a,ry=.45+.3*b,q=dx*dx/(rx*rx)+dy*dy/(ry*ry);if(q>=1)return c;return b>.8?Mix(c,C(170,200,84),.42*(1-q)):Mix(c,C(40,84,36),.36*(1-q*q));
 }
 static uint Flower(uint c,double gx,double gy,double round,int sd)
 {
  double dx,dy,a,b;if(!Cell(gx,gy,64/5.0,9,round,sd+26,.07,out dx,out dy,out a,out b))return c;
  return dx*dx+dy*dy<.42?(a<.4?C(244,240,214):a<.75?C(240,212,96):C(214,150,180)):c;
 }
 static uint Stone(uint c,double gx,double gy,double round,int sd,double chance,int kind)
 {
  double dx,dy,a,b;if(!Cell(gx,gy,64/4.0,12,round,sd+30,chance,out dx,out dy,out a,out b))return c;double r=.7+.9*a;dy*=1.35;
  uint lit=kind==Ice?C(214,226,238):C(176,172,164),dark=kind==Ice?C(150,172,198):C(118,112,106),shade=kind==Ice?C(170,192,216):C(70,74,62);
  if(dx*dx+dy*dy<r*r)return dx+dy<-.1*r?lit:dark;dx-=r*.8;dy-=r*.5;return dx*dx*.6+dy*dy*1.6<r*r*.8?Mix(c,shade,.6):c;
 }
 // A bog's pools: dark still water with a pale edge to the north-west, where the sky shows in it.
 static uint Pool(uint c,double gx,double gy,double round,int sd)
 {
  double dx,dy,a,b;if(!Cell(gx,gy,64/2.0,15,round,sd+34,.55,out dx,out dy,out a,out b,.38,.24))return c;double rx=2.5+3.5*a,ry=1.4+1.5*b;
  double wob=(SandGround.Noise(gx,gy,64/13.0,3.5,sd+35,round)-.5)*.5,d=dx*dx/(rx*rx)+dy*dy/(ry*ry)+wob;if(d>=1.25)return c;if(d>=1)return Mix(c,C(34,48,36),.55);
  double e=(dx+.6)*(dx+.6)/(rx*rx)+(dy+.5)*(dy+.5)/(ry*ry)+wob;return e>.92?C(96,132,134):d<.45?C(30,58,72):C(40,72,84);
 }
 // Dry ground split into plates: a thin dark line where two cells of a wandering grid meet.
 static uint Crack(uint c,uint[] ramp,int tone,double gx,double gy,double round,int sd)
 {
  if(SandGround.Noise(gx,gy,64,30,sd+38,round)<.5)return c;
  double qx=gx+(SandGround.Noise(gx,gy,64/7.0,6,sd+39,round)-.5)*7,qy=gy+(SandGround.Noise(gx,gy,8,7,sd+40,round)-.5)*5,cw=64/6.0,ch=7.5,fx=qx/cw,fy=qy/ch;fx-=Math.Floor(fx);fy-=Math.Floor(fy);
  return Math.Min(fx,1-fx)*cw<.45||Math.Min(fy,1-fy)*ch<.4?ramp[Math.Max(0,tone-3)]:c;
 }
}
}
