using System;

namespace ParadigmRealm
{
// The sea after the owner's picture (23 Dec 2026: "is it possible to make the sea look like that?"): pale turquoise shallows that
// deepen through teal to a dark blue far from land, white lines of surf that follow the shore, a few crests and long streaks in
// open water, and mottled reef where the coral is. The sea was painted at 64 pixels to a tile and enlarged, which showed as
// squares. Here it is painted at the screen's own pixels for the zoom it is seen at, as the sand and the land are
// (SandGround.cs, LandGround.cs), over the old water, which stays underneath. The shore is the land's own wandering shore
// (PixelArt.CoastWarp is the warp the ground uses), so the two agree. It stands still: a turn can be many years.
// Every colour is worked out from the place in the world, so neighbouring tiles give the same pixels where they meet.
// No Unity types: RealmGame (SeaGroundMap.cs) says what lies round a tile. Lengths are design pixels (a tile is 64 x 40).
public static class SeaGround
{
 public const int Cols=7,Rows=5,Count=Cols*Rows,Centre=2*Cols+3;// the tiles round a tile: two rows up and down, three steps either way
 public sealed class Site
 {
  public int skin,col,row,width,mouths;// mouths: sides (E, SE, SW, W, NW, NE) where a river meets the sea; its own art shows there
  public int[] land;                   // Count terrains as the player knows them, -1 unknown; [Centre] is the tile itself
  public double scale;                 // screen pixels to a design pixel
  public int widths;                  // two bits a side: how wide the river is that comes to each mouth (PixelArt.RiverRadius)
  public bool first;                   // the sea on the map is the game's first one (PixelArt): only the river's mouth is painted, to join the two
  public int phase;                    // 0, 1, 2: the three frames the map plays round, as the first sea had (each wave a third of the way further in)
 }
 const double YS=64*0.8660254/30;// a tile is seen from above at a slant: distances up the screen count this much more
 const double Reach=28,Far=88;// Far: no land further off than this changes the depth, so that every tile sees all the land that counts (ChatGPT.s review)
 static readonly double[] CX=new double[Count],CY=new double[Count];
 static SeaGround(){for(int k=0;k<Count;k++){int di=k%Cols-3,dj=k/Cols-2;CX[k]=(di+dj*.5)*64;CY[k]=dj*30*YS;}}
 static bool Water(int t){return t==4||t==6||t==12;}
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 static uint Mix(uint a,uint b,double t){if(t<=0)return a;if(t>1)t=1;int ar=(int)(a>>16&255),ag=(int)(a>>8&255),ab=(int)(a&255),br=(int)(b>>16&255),bg=(int)(b>>8&255),bb=(int)(b&255);return C((int)(ar+(br-ar)*t),(int)(ag+(bg-ag)*t),(int)(ab+(bb-ab)*t));}
 static uint Shade(uint a,double f){int r=(int)((a>>16&255)*f),g=(int)((a>>8&255)*f),b=(int)((a&255)*f);return C(r>255?255:r,g>255?255:g,b>255?255:b);}
 static double Smooth(double t){return t<=0?0:t>=1?1:t*t*(3-2*t);}
 // From the water's edge to the deep: how far out, and the colour there.
 static readonly double[] SeaAt={0,2,7,15,27,42,60,80},LakeAt={0,2,7,16,30};
 static readonly uint[] SeaTone={C(190,228,208),C(140,214,200),C(88,200,196),C(46,168,186),C(36,132,166),C(36,104,146),C(30,78,122),C(24,56,98)},LakeTone={C(214,238,232),C(140,212,208),C(84,180,196),C(54,144,180),C(40,112,160)};
 static uint Ramp(double[] at,uint[] tone,double d){if(d<=at[0])return tone[0];for(int k=1;k<at.Length;k++)if(d<at[k])return Mix(tone[k-1],tone[k],(d-at[k-1])/(at[k]-at[k-1]));return tone[at.Length-1];}
 static readonly uint Foam=C(244,250,250),Wet=C(206,198,160),Crest=C(236,246,250);
 // Whose tile a place is, by the land's own wandering shore; edge: how far inside that tile it lies.
 static int Whose(Site s,double x,double y,double gx,double gy,out double edge)
 {
  double wx,wy;PixelArt.CoastWarp(gx,gy,out wx,out wy);double sx=x+wx,sy=(y+wy)*YS,best=1e18,next=1e18;int at=Centre;
  for(int k=0;k<Count;k++){double ex=sx-CX[k],ey=sy-CY[k],d=ex*ex+ey*ey;if(d<best){next=best;best=d;at=k;}else if(d<next)next=d;}
  edge=(Math.Sqrt(next)-Math.Sqrt(best))/2;int t=s.land[at];return t<0?s.land[Centre]:t;
 }
 // The water a place on the beach looks out on: the nearest tile of water, the same whichever tile asks.
 static int NearestWater(Site s,double x,double y,double gx,double gy)
 {
  double wx,wy;PixelArt.CoastWarp(gx,gy,out wx,out wy);double sx=x+wx,sy=(y+wy)*YS,best=1e18;int t=4;
  for(int k=0;k<Count;k++){if(!Water(s.land[k]))continue;double ex=sx-CX[k],ey=sy-CY[k],d=ex*ex+ey*ey;if(d<best){best=d;t=s.land[k];}}
  return t;
 }
 // The shore itself, for anything that must stand on it or keep off it (Shoreline.cs): is a place water, by the same wandering
 // line the sea is painted to? x, y: design pixels from the middle of the site's tile. Only the site's own 35 tiles are known.
 public static bool IsSea(Site s,double x,double y){double e,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30;return Water(Whose(s,x,y,ox+x,oy+y,out e));}
 // Takes away what a river's picture paints over the sea or a lake: on the first sea the river ends at the shore and the mouth goes on from there.
 public static void EndAtShore(int[] land,int col,int row,double scale,uint[] px,int w)
 {
  var s=new Site{col=col,row=row,land=land};for(int k=0;k<px.Length;k++)if((px[k]>>24)!=0&&IsSea(s,(k%w+.5)/scale-FarmFields.Side,(k/w+.5)/scale-FarmFields.High))px[k]=0;
 }
 public static int Wide(Site s){return Math.Max(1,(int)Math.Ceiling(2*FarmFields.Side*s.scale));}
 public static int Tallness(Site s){return Math.Max(1,(int)Math.Ceiling(2*FarmFields.High*s.scale));}
 public static uint[] Paint(Site s)
 {
  int w=Wide(s),h=Tallness(s);var o=new uint[w*h];double step=1/s.scale,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30,round=s.width*64;bool fine=s.scale>=.7;
  bool anyLand=false,anyWater=false;for(int k=0;k<Count;k++){int t=s.land[k];if(t<0)continue;if(Water(t))anyWater=true;else anyLand=true;}if(!anyWater||s.first&&s.mouths==0)return o;float[] bare=null;/* how far out to sea by the shore as it is without a mouth */
  // How far each place is from the shore, over the tile and a margin round it: out to sea, and a little way up the beach.
  double fs=s.scale<1?1:s.scale>2?2:s.scale,my=Reach/YS,x0=-FarmFields.Side-Reach,y0=-FarmFields.High-my;int fw=0,fh=0;float[] sea=null,shore=null;
  if(anyLand)
  {
   fw=(int)Math.Ceiling(2*(FarmFields.Side+Reach)*fs)+2;fh=(int)Math.Ceiling(2*(FarmFields.High+my)*fs)+2;sea=new float[fw*fh];shore=new float[fw*fh];if(s.first)bare=new float[fw*fh];
   for(int y=0;y<fh;y++)for(int x=0;x<fw;x++){double lx=x0+x/fs,ly=y0+y/fs,e;double ma;bool dry=!Water(Whose(s,lx,ly,ox+lx,oy+ly,out e)),wet=!dry||s.mouths!=0&&MouthAt(s,lx,ly,ox+lx,oy+ly,round,out ma)>0;sea[y*fw+x]=wet?999:0;shore[y*fw+x]=wet?0:999;if(bare!=null)bare[y*fw+x]=dry?0:999;}
   Spread(sea,fw,fh,fs);Spread(shore,fw,fh,fs);if(bare!=null)Spread(bare,fw,fh,fs);
  }
  for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   double x=(px+.5)*step-FarmFields.Side,y=(py+.5)*step-FarmFields.High;if(s.first){x=(Math.Floor(x*2)+.5)/2;y=(Math.Floor(y*2)+.5)/2;}/* in the first sea's own pixels */if(Math.Abs(y)+Math.Abs(x)*10/32>21||Math.Abs(x)>33)continue;double gx=ox+x,gy=oy+y,edge;
   int t=Whose(s,x,y,gx,gy,out edge);double alpha=1,u=s.phase/3.0,mouth=-99,along=0;if(s.mouths!=0)mouth=MouthAt(s,x,y,gx,gy,round,out along);
   if(s.first&&!Water(t))
   {
    // On the first sea the river itself runs to the shore (EndAtShore); its last pixel is laid over so that no bank crosses the mouth.
    // The shore wanders: where it leaves land inside the water's own tile, beyond the river's picture, the river goes on over it to the
    // water with its own banks and width (owner, 27 Dec 2026: "the river doesnt blend into the lake").
    if(Water(s.land[Centre])){if(mouth>-1.25){uint r=mouth<=-.55?RiverGround.Bank:mouth<=.05?RiverGround.Shingle:RiverGround.ToneAt(mouth);/* in the river's own colours in every world, as RiverGround paints it */o[py*w+px]=(r&0xffffffu)|0xff000000u;}continue;}
    if(mouth>1.5&&(IsSea(s,x+1.2,y)||IsSea(s,x-1.2,y)||IsSea(s,x,y+1.2)||IsSea(s,x,y-1.2))){uint r=RiverGround.ToneAt(1.6);o[py*w+px]=(r&0xffffffu)|0xff000000u;}
    continue;
   }
   // A river's mouth (MouthAt): the sea or lake reaches up into the land there, and the river's own colours meet it part of the way.
   if(mouth>0&&!Water(t)&&sea!=null){alpha=Smooth((along+MouthUp)/6);if(alpha<=.02)continue;t=NearestWater(s,x,y,gx,gy);if(t==12)t=4;}
   uint c;
   // The first sea lies under this picture and is left to show: only the funnel is filled, with that sea's own pixels, and the
   // river's colours run out into it. Where the shore's foam and sand would cross the mouth they are covered.
   if(s.first&&Water(t))
   {
    if(mouth<=0||bare==null)continue;double d0=At(bare,fw,fh,(x-x0)*fs,(y-y0)*fs),d1=At(sea,fw,fh,(x-x0)*fs,(y-y0)*fs),out2=d0<=.01?0:Smooth((d0-1)/10),run=1-out2,show=(1-Smooth((d0-6)/6))*Smooth(mouth/(1+2.5*out2));if(show*alpha<=.02)continue;
    c=Mix(PixelArt.FirstWater(t,(int)Math.Floor(gx),(int)Math.Floor(gy),d1),RiverGround.ToneAt(Math.Min(1.6,mouth+Smooth(d0/3))),run*.8);if(s.skin!=0)c=PixelArt.SkinTone(c,t,s.skin);
    o[py*w+px]=(c&0xffffffu)|((uint)(alpha*show*255)<<24);continue;
   }
   if(!Water(t))
   {
    // The first pace of the beach: foam, then wet ground, fading into the land.
    // Ice, rock and cliffs keep their own foot, and a river.s mouth its own art (ChatGPT.s review).
    if(sea==null||t==14||t==15||t==18||t==5||t==17)continue;
    double up=At(shore,fw,fh,(x-x0)*fs,(y-y0)*fs);if(up>=2.2)continue;
    double lip=.55+.4*Math.Cos(Turn*(u+SandGround.Noise(gx,gy,64/2.0,20,2114,round)));c=up<lip?Foam:Mix(Foam,Wet,(up-lip)/.8);alpha*=up<.9?1:1-(up-.9)/1.3;if(NearestWater(s,x,y,gx,gy)==6){c=Mix(Wet,Foam,.35);alpha*=.55;}/* a lake has no surf on its shore */
    if(mouth>-5){double up2=1-Smooth((along-2)/8);c=Mix(c,RiverGround.Shingle,.85*up2);alpha*=Smooth((along+MouthUp)/6);if(alpha<=.02)continue;}
   }
   else
   {
    bool lake=t==6;double d=sea==null?99:At(sea,fw,fh,(x-x0)*fs,(y-y0)*fs),near=d>26?26:d;
    // Far from the shore the depth goes by the nearest land, so that tiles with no land beside them agree with those that have.
    double far=Far;for(int k=0;k<Count;k++){int n=s.land[k];if(n<0||Water(n))continue;double ex=x-CX[k],ey=y*YS-CY[k],q=Math.Sqrt(ex*ex+ey*ey)-34;if(q<far)far=q;}
    double wgt=Smooth((near-14)/12),depth=near*(1-wgt)+Math.Max(far,near)*wgt;
    double slow=SandGround.Noise(gx,gy,64,44,2101,round),mid=SandGround.Noise(gx,gy,64/3.0,15,2102,round);
    // The shelf is wide in one place and narrow in the next, so the colours do not lie in even ribbons along the shore (owner, 23 Dec 2026: "more natural").
    double shelf=SandGround.Noise(gx,gy,64/1.3,34,2106,round);
    double deep=depth*(.55+.95*shelf)+(slow-.5)*depth*.7+(mid-.5)*depth*.3;if(deep<0)deep=0;
    if(lake){c=Ramp(LakeAt,LakeTone,Math.Min(deep,30));}
    else
    {
     c=Ramp(SeaAt,SeaTone,deep);
     // Sand shows through the shallows in places, and darker channels run between.
     if(deep<13){double sand=SandGround.Noise(gx,gy,64/3.5,11,2107,round)+(SandGround.Noise(gx,gy,64/10.0,4,2108,round)-.5)*.3,sh=1-deep/13;if(sand>.56)c=Mix(c,C(206,216,172),.4*sh*Smooth((sand-.56)/.12));else if(sand<.36)c=Mix(c,C(40,150,170),.3*sh*Smooth((.36-sand)/.12));}
     // Broad dark and light water in the deep, as a painter lays it in.
     double out2=Smooth((depth-24)/40);c=Shade(c,1+(SandGround.Noise(gx,gy,64/1.5,30,2103,round)-.5)*.3*out2+(SandGround.Noise(gx,gy,64/6.0,5,2104,round)-.5)*.08);
    }
    if(t==12&&fine)c=Reef(c,gx,gy,round,edge,depth);
    // Long light streaks where the swell runs.
    double streak=SandGround.Noise(gx+gy*.6,gy,64/2.0,2.6,2105,round);if(!lake&&streak>.74&&depth>6)c=Mix(c,depth>30?C(70,130,190):C(190,238,234),(streak-.74)*1.4*(depth>30?.8:.6));
    if(!lake&&fine&&depth>30)c=Cap(c,gx,gy,round,Smooth((depth-30)/20),u);
    if(fine&&depth>4)c=Ripple(c,gx,gy,round,u,lake,Smooth((depth-4)/8));
    // Surf: broken white lines that follow the shore, each fainter than the one inside it.
    if(d<18)
    {
     double wob=(SandGround.Noise(gx,gy,64/5.0,9,2110,round)-.5)*2.4,gate=SandGround.Noise(gx,gy,64/4.0,11,2111,round),gate2=SandGround.Noise(gx,gy,64/7.0,6,2112,round);
     double turn=SandGround.Noise(gx,gy,64/2.0,20,2114,round);
     if(lake){if(d<1.3)c=Mix(c,Foam,(.3+.12*Math.Cos(Turn*(u+turn)))*(1-d/1.3));}
     else
     {
      // Foam against the shore, thicker and thinner along it, breathing as each wave arrives.
      // It is lace, not a band: thick here, thin there, with gaps where the wet shore shows.
      double lace=Smooth((SandGround.Noise(gx,gy,64/9.0,4.2,2115,round)*.6+gate2*.4-.3)/.22),calm=Smooth((SandGround.Noise(gx,gy,64/1.2,36,2116,round)-.3)/.3);
      double thick=.5+2.6*gate2*gate2*(.4+.6*calm)+.8*Math.Cos(Turn*(u+turn));if(d<thick)c=Mix(c,Foam,(d<thick-.9?.9:.9*(thick-d)/.9)*(.35+.65*lace));
      // Waves roll in: each line moves a third of the way to the next with every frame, and has taken the next one's place when the three have played.
      // They are broken arcs, close together on one stretch of shore and far apart on the next, and a sheltered stretch has almost none.
      double gap=3.2+5.4*SandGround.Noise(gx,gy,64/2.5,17,2117,round);
      for(int j=0;j<6;j++){double at=2.4+(j-u)*gap+wob*(1.3+(j-u)*.5);if(at<1||at>17)continue;double open=gate>.42+.02*at?1:gate>.34+.02*at?.3:.06,strong=(1-at/18)*open*(.25+.75*calm),m=Line(d,at,(.95-.03*at)*(.6+.8*gate2))*strong;if(m>0)c=Mix(c,Foam,m);else if(d<at&&d>at-1.8&&open>=1)c=Mix(c,Foam,.16*strong*(1-(at-d)/1.8));}
     }
    }
   }
   if(mouth>0&&Water(t)){double fresh=1-Smooth((along+9)/9);if(fresh>0)c=Mix(c,RiverGround.ToneAt(mouth),fresh);}
   if(s.skin!=0)c=PixelArt.SkinTone(c,Water(t)?t:4,s.skin);
   o[py*w+px]=(c&0xffffffu)|((uint)(alpha*255)<<24);
  }
  return o;
 }
 internal static readonly int[] MouthX={32,16,-16,-32,-16,16},MouthY={0,15,15,0,-15,-15};
 // A river's mouth (owner, 24 Dec 2026: where a river met the sea or a lake the two looked like "distinct blocks meeting").
 // The river was painted to its tile's edge and the sea to its wandering shore, with the old enlarged mouth showing between
 // them. Here the mouth is a funnel of water through the shore: as wide as the river MouthUp pixels upstream of the middle of
 // the shared side, about twice that where it meets the open water, its banks uneven, its end (far enough out to be in the water) rounded. It counts as water
 // when the shore is measured, so depth, foam and beach follow it round, and the river's tones fade into the sea's inside it.
 // Worked out from the place in the world and the shared side alone, so the river tile and the water tile paint the same mouth.
 // Returns how far inside the funnel a place is (above 0: water); along: how far out towards the open water from the shared side.
 const double MouthUp=15,MouthOut=24;// out: the shore wanders up to 17 pixels from the side, and the funnel must reach the water (ChatGPT.s review)
 static double MouthAt(Site s,double x,double y,double gx,double gy,double round,out double along)
 {
  double best=-99;along=0;bool sea=Water(s.land[Centre]);
  for(int k=0;k<6;k++)
  {
   if((s.mouths>>k&1)==0)continue;double ex=MouthX[k],ey=MouthY[k],len=Math.Sqrt(ex*ex+ey*ey),nx=ex/len,ny=ey/len;if(sea){nx=-nx;ny=-ny;}/* out to the open water */
   double qx=x-ex,qy=y-ey,al=qx*nx+qy*ny;if(al<-MouthUp||al>MouthOut)continue;double ac=Math.Abs(qy*nx-qx*ny);if(ac>12)continue;
   double flare=Smooth((al+MouthUp)/26),half=3.2+4.2*flare+(SandGround.Noise(gx,gy,64/8.0,5,2131,round)-.5)*(1+2.6*flare);
   if(s.first){flare=Smooth((al+2)/20);half=PixelArt.RiverRadius[s.widths>>(2*k)&3]+.55+2.6*flare+(SandGround.Noise(gx,gy,64/8.0,5,2133,round)-.5)*(.6+2*flare);}/* as wide as the river that comes to it, opening a little on its way out */
   if(al>18)half-=(al-18)*(al-18)*.3;
   double f=half-ac;if(f>best){best=f;along=al;}
  }
  return best;
 }
 const double Turn=2*Math.PI,Gap=4.8;
 // The fine marks of moving water, as the game's first sea had them: short light and dark dashes, each coming and going in its own
 // time and sliding a little as it does, so that the three frames play round without a jump.
 static uint Ripple(uint c,double gx,double gy,double round,double u,bool lake,double much)
 {
  double cw=64/11.0,ch=2.4;int cy=(int)Math.Floor(gy/ch);double sx=gx+(cy&1)*cw*.5;int cx=(int)Math.Floor(sx/cw),n=round>0?(int)Math.Round(round/cw):0,hx=n>0?((cx%n)+n)%n:cx;
  double h=SandGround.Hash(hx,cy,2140);if(h>(lake?.16:.34))return c;if(SandGround.Noise(gx,gy,64/3.0,9,2141,round)<.42)return c;
  double own=SandGround.Hash(hx,cy,2142),show=Math.Cos(Turn*(u+own));if(show<=0)return c;
  double dx=sx-(cx+.5)*cw-Math.Sin(Turn*(u+own))*.9,dy=gy-(cy+.5)*ch,len=1.1+1.3*SandGround.Hash(hx,cy,2143);if(Math.Abs(dx)>len||Math.Abs(dy)>.5)return c;
  double k=show*much*(1-Math.Abs(dx)/len*.6);return h<(lake?.1:.2)?Mix(c,lake?C(206,236,236):C(170,214,236),.5*k):Shade(c,1-.2*k);
 }
 static double Line(double d,double at,double half){double q=Math.Abs(d-at)/half;return q>=1?0:1-q*q;}
 // Distances spread over the grid, there and back; a step up the screen counts for more than one across.
 static void Spread(float[] f,int w,int h,double fs)
 {
  float a=(float)(1/fs),b=(float)(YS/fs),c=(float)Math.Sqrt(a*a+b*b);
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){int p=y*w+x;float d=f[p];if(x>0)d=Math.Min(d,f[p-1]+a);if(y>0){d=Math.Min(d,f[p-w]+b);if(x>0)d=Math.Min(d,f[p-w-1]+c);if(x<w-1)d=Math.Min(d,f[p-w+1]+c);}f[p]=d;}
  for(int y=h-1;y>=0;y--)for(int x=w-1;x>=0;x--){int p=y*w+x;float d=f[p];if(x<w-1)d=Math.Min(d,f[p+1]+a);if(y<h-1){d=Math.Min(d,f[p+w]+b);if(x<w-1)d=Math.Min(d,f[p+w+1]+c);if(x>0)d=Math.Min(d,f[p+w-1]+c);}f[p]=d;}
 }
 static double At(float[] f,int w,int h,double x,double y)
 {
  if(x<0)x=0;if(y<0)y=0;if(x>w-1.001)x=w-1.001;if(y>h-1.001)y=h-1.001;int ix=(int)x,iy=(int)y;double fx=x-ix,fy=y-iy;int p=iy*w+ix;
  return (f[p]*(1-fx)+f[p+1]*fx)*(1-fy)+(f[p+w]*(1-fx)+f[p+w+1]*fx)*fy;
 }
 // One thing to a cell of a grid that goes round the world (as LandGround.Cell).
 static bool Cell(double gx,double gy,double cw,double ch,double round,int seed,double chance,out double dx,out double dy,out double a,out double b)
 {
  int cx=(int)Math.Floor(gx/cw),cy=(int)Math.Floor(gy/ch),n=round>0?(int)Math.Round(round/cw):0,hx=n>0?((cx%n)+n)%n:cx;dx=dy=a=b=0;if(SandGround.Hash(hx,cy,seed)>chance)return false;
  a=SandGround.Hash(hx,cy,seed+1);b=SandGround.Hash(hx,cy,seed+2);dx=gx-(cx+.3+.4*SandGround.Hash(hx,cy,seed+3))*cw;dy=gy-(cy+.4+.3*SandGround.Hash(hx,cy,seed+4))*ch;return true;
 }
 // A crest in open water: a short white arc with darker water under it.
 static uint Cap(uint c,double gx,double gy,double round,double much,double u)
 {
  // Crests come in patches where the wind is on the water, with wide calm between; each is its own length and leans its own way.
  double wind=Smooth((SandGround.Noise(gx,gy,64/1.1,40,2124,round)-.45)/.2);if(wind<=0)return c;
  double dx,dy,a,b;if(!Cell(gx,gy,64/3.0,10,round,2120,.2*much*wind,out dx,out dy,out a,out b))return c;double rise=.5+.5*Math.Cos(Turn*(u+b));/* a crest lifts and sinks */double len=(1.4+3.6*a*a)*(.7+.3*rise),v=dx/len;if(v<-1||v>1)return c;
  double lean=(a*7.31-Math.Floor(a*7.31)-.5)*1.2,peak=.3*(b-.5);
  double arc=-(1-(v-peak)*(v-peak))*(.3+.5*b)*(.6+.4*rise)+v*lean,thick=(1-Math.Abs(v))*(.45+.4*a)+.18,q=dy-arc;
  if(Math.Abs(q)<thick)return Mix(c,Crest,(.55+.4*(1-Math.Abs(v)))*(.35+.65*rise));if(q>=thick&&q<thick+1.1)return Shade(c,1-.14*rise);return c;
 }
 // Coral: a mottled patch of green-blue under paler water, well inside its own tile so that it never stops at a line.
 static uint Reef(uint c,double gx,double gy,double round,double edge,double depth)
 {
  double inside=Smooth((edge-3)/9);if(inside<=0)return c;
  double patch=SandGround.Noise(gx,gy,64/2.0,20,2130,round)+(SandGround.Noise(gx,gy,64/8.0,5,2131,round)-.5)*.3,much=Smooth((patch-.4)/.14)*inside;if(much<=0)return c;
  c=Mix(c,C(48,176,184),.5*much);double spot=SandGround.Noise(gx,gy,64/22.0,2.4,2132,round),blot=SandGround.Noise(gx,gy,64/14.0,3,2133,round);
  uint coral=blot>.62?C(96,196,170):blot<.36?C(22,104,116):C(44,150,146);if(spot>.72)coral=C(140,210,184);else if(spot<.26)coral=C(18,86,104);
  return Mix(c,coral,.78*Smooth((patch-.5)/.1)*inside);
 }
}
}
