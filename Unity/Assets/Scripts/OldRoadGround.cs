using System;
namespace ParadigmRealm {
// How a highway of the old world is painted (OldRoads.cs). Redrawn on 29 Dec 2026 (owner: "please improve the look of the ancient road,
// look to chat gpt for inspiration") after ChatGPT's design: two broad ribbons of weathered concrete with nature taking back the
// strip between them, dead straight and about twice as wide as before, so that it reads as one great work and not as rows of
// bricks. Large slabs close in tone, their joints a broken line one pixel wide and set off from one carriageway to the other; a
// forked crack now and then; a kerb in pieces; nine tenths of it still there, the losses mostly along the edges and never on both
// sides at once; and each carriageway breaking off at its own place, in steps, with loose pieces beyond. What grows in the joints and
// on the middle strip is of the land it crosses. No painted lines: paint would not last a thousand years. Pixel art in whole tones
// at the ground's own pixel size, as sand and grass are. What is not road is left clear, so the land itself shows. The land is seen
// from above at a slant (a tile's rows lie 30 pixels apart and not 55), so widths are measured on the ground as it lies and not on
// the picture. No Unity types; pixels are ARGB, rows from the top, clear where nothing is painted. Everything is worked out from the
// place in the world, so that neighbouring tiles agree.
public static class OldRoadGround {
 public sealed class Site
 {
  public int col,row,width;   // width: tiles round the world, 0 if it does not wrap
  public int axes;            // Tile.oldWay
  public int arms;            // which of the six ways (World.HexDi) it goes on to the next tile
  public int terrain;public double scale;
  public int[] land;          // what the player knows round the tile (SeaGround.Site.land) where water lies beside it: the road ends at the shore
  public double reach=34;     // how far along its line from the middle it is asked for (OldBridge.cs asks further)
 }
 // Half the whole width, where the kerb and the concrete end, half the middle strip, and the length of a slab: three to a tile, so
 // that the joints of neighbouring tiles fall together.
 internal const double Slant=1.848,Level=1.45;/* a road running level across the picture lies flattest: painted a little wider, or it is two thin rows of blocks */const double Half=14.2,Kerb=12.9,Lane=11.8,Strip=2.1,Long=64/3.0;
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 // What a place can be; from Recess to Break it is concrete.
 const int None=0,Fissure=1,Recess=2,Stones=3,Worn=4,Plain=5,Pale=6,Break=7,Under=8,Growth=9,GrowthLit=10,Earth=11;
 static readonly uint[] Concrete={0,C(74,67,55),C(100,91,75),C(121,112,94),C(147,139,119),C(161,153,132),C(174,166,144),C(198,189,163)};
 static bool Solid(int k){return k>=Fissure&&k<=Break;}
 static readonly double[] Ax={1,.5,-.5},Ay={0,.8660254,.8660254};
 // The land's own tones: the shadow at a broken edge, what grows in the joints, the same in the light, and trodden earth.
 static uint[] Land(int terrain){return terrain==3?new[]{C(170,116,66),C(150,128,84),C(236,196,132),C(206,158,98)}
  :terrain==8?new[]{C(92,98,82),C(112,122,92),C(188,192,170),C(128,128,106)}
  :terrain==10?new[]{C(62,58,54),C(84,78,70),C(128,120,106),C(94,88,80)}
  :terrain==16||terrain==20?new[]{C(108,98,48),C(150,132,60),C(208,182,92),C(146,128,72)}
  :new[]{C(48,80,38),C(62,112,44),C(110,160,62),C(104,110,60)};}
 static uint Ink(int kind,uint[] land){return kind<=Break?Concrete[kind]:land[kind-Under];}
 public static uint[] Paint(Site s)
 {
  var g=new SandGround.Site{scale=s.scale};int w=SandGround.Wide(g),h=SandGround.Tallness(g);var o=new uint[w*h];double step=1/s.scale,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30,round=s.width*64;var land=Land(s.terrain);var sea=s.land==null?null:new SeaGround.Site{col=s.col,row=s.row,width=s.width,land=s.land,scale=1};
  for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   double x=(px+.5)*step-FarmFields.Side,y=(py+.5)*step-FarmFields.High;if(Math.Abs(y)+Math.Abs(x)*10/32>21||Math.Abs(x)>33)continue;double gx=SandGround.Snap(ox+x),gy=SandGround.Snap(oy+y);
   for(int a=0;a<3;a++)
   {
    if((s.axes>>a&1)==0)continue;int k=Kind(s,a,gx,gy,ox,oy,round);
    // The light is from the upper left: a broken edge turned to it is bright in places, and the ground beyond the other edge is dark.
    if(!Solid(k)){if(k==None||k==Earth)if(Solid(Kind(s,a,gx-.5,gy-.5,ox,oy,round))&&SandGround.Noise(gx,gy,64/9.0,3,1541,round)>.36)k=Under;}
    else if(k>=Worn&&!Solid(Kind(s,a,gx-.5,gy-.5,ox,oy,round))&&SandGround.Noise(gx,gy,64/8.0,3,1543,round)>(a==0?.58:.42))k=Break;
    if(k!=None){if(sea==null||!Washed(sea,x,y))o[py*w+px]=Ink(k,land);break;}
   }
  }
  return o;
 }
 internal static uint Tones(int kind){return Concrete[kind];}
 // Water, or so near it that a wave would wash over the road: the beach stays clear too. The painted shore is the measure, not the tile.
 static bool Washed(SeaGround.Site sea,double x,double y)
 {
  double far=3.4+SandGround.Noise(x+sea.col*64,y+sea.row*30,6,4,1547,0)*2.6;for(int k=0;k<8;k++)if(SeaGround.IsSea(sea,x+Round8X[k]*far,y+Round8Y[k]*far*.62))return true;return SeaGround.IsSea(sea,x,y);
 }
 static readonly double[] Round8X={1,.7071,0,-.7071,-1,-.7071,0,.7071},Round8Y={0,.7071,1,.7071,0,-.7071,-1,-.7071};
 internal static int Kind(Site s,int a,double gx,double gy,double ox,double oy,double round)
 {
  double slant=a==0?Level:Slant,x=gx-ox,y=(gy-oy)*slant,u=x*Ax[a]+y*Ay[a],v=-x*Ay[a]+y*Ax[a],wide=Math.Abs(v);if(wide>Half||Math.Abs(u)>s.reach)return None;int side=v<0?0:1;
  bool sand=s.terrain==3;/* hardly anything grows in the desert: the sand itself lies in the gaps */double fine=SandGround.Noise(gx,gy,64/23.0,1.7,1521,round),patch=SandGround.Noise(gx,gy,64/9.0,4,1523,round),speck=SandGround.Hash((int)Math.Round((round>0?((gx%round)+round)%round:gx)*2),(int)Math.Round(gy*2),1525);
  // Where it ends, each carriageway breaks off at its own place, in steps, and loose pieces lie on for a way.
  int way=u>=0?a:a+3;double past=-9;
  if((s.arms>>way&1)==0)
  {
   double stop=5+side*7*(SandGround.Hash(s.col,s.row*8+way,1527)<.5?1:-1)*.5+SandGround.Hash(s.col*2+side,s.row*8+way,1529)*7;int stair=(int)Math.Floor(wide/2.6);stop+=(SandGround.Hash(stair+s.col*16,s.row*16+way*2+side,1531)-.5)*5;past=Math.Abs(u)-stop;
   if(past>0)
   {
    if(wide<Strip||wide>Kerb||past>15)return None;double lump=SandGround.Noise(gx,gy,64/16.0,2.3,1533,round);
    return lump>.6+past*.021?lump>.74?Pale:Worn:None;
   }
  }
  // The strip in the middle: the land, with tufts and a little rubble.
  if(wide<Strip+(patch-.5)*1.5)return fine>(sand?.8:.64)?speck<.45?GrowthLit:Growth:fine<.2?Stones:None;
  // How much has gone. Which side may lose a piece is settled for both together, along the line down the middle.
  double cx=ox+u*Ax[a],cy=oy+u*Ay[a]/slant,turn=SandGround.Noise(cx,cy,64/2.0,17,1535,round);bool mayLose=side==0?turn>.53:turn<.47;
  double edge=Math.Min(wide-Strip,Lane-wide),gone=SandGround.Noise(gx,gy,64/8.0,4.6,1537,round)*.5+patch*.25+fine*.25,least=(mayLose?.57:.7)+Math.Min(1,Math.Max(0,edge)/3.2)*.09;if(past>-6)least-=(past+6)*.012;
  // The verge outside: trodden earth and chips, uneven.
  if(wide>Kerb){double thin=(wide-Kerb)/(Half-Kerb);return patch<.62-thin*.34?speck<.1?Stones:Earth:None;}
  if(wide>Lane)
  {
   double run=SandGround.Noise(cx,cy,64/7.0,3,1539+side,round);if(run<.36||gone>least+.02)return patch<.5?Earth:None;/* the kerb has gone here */
   return side==0?run>.56?Break:Pale:run>.6?Stones:Worn;
  }
  if(gone>least)return !sand&&fine>.7?Growth:fine<.13?Stones:None;
  if(gone>least-.03)return Stones;/* the crumbling rim of a hole */
  // Which slab: numbered by where its middle lies in the world, so that the next tile calls it the same.
  double along=u/Long+(side==0?0:.5);int i=(int)Math.Floor(along);double part=(along-i)*Long,mid=(i+.5-(side==0?0:.5))*Long;int hx=(int)Math.Round((ox+mid*Ax[a])*2),hy=(int)Math.Round((oy+mid*Ay[a]/slant)*2)*2+side,n=(int)Math.Round(round*2);if(n>0)hx=((hx%n)+n)%n;
  double hair=a==0?.5:.8;
  // The joint across, broken off here and there and grown in elsewhere, and a fainter one along the middle of the carriageway.
  if(part<hair&&patch>.3)return fine>.6?Growth:SandGround.Hash(hx,hy,1505)<(a==0?.3:.5)?Recess:Stones;
  double centre=(Lane+Strip)/2;if(Math.Abs(wide-centre)<(a==0?.46:.3)&&patch>.46)return Worn;
  // A forked crack in some slabs: a crooked line from edge to edge, and an arm from its middle.
  double own=SandGround.Hash(hx,hy,1513);
  if(own<.46)
  {
   double from=Long*(.3+.4*own/.46),at=wide-Strip;int knot=(int)Math.Floor(at/2.4);double f=at/2.4-knot,p=SandGround.Hash(hx+knot*7,hy,1515),q=SandGround.Hash(hx+(knot+1)*7,hy,1515),line=from+(p+(q-p)*f-.5)*6.5;
   if(Math.Abs(part-line)<hair*.62)return fine>.6?Growth:Fissure;
   double arm=(at-4.6)*(own<.23?1:-1);if(arm>0&&arm<4.6){double branch=from+(own*37-Math.Floor(own*37)<.5?1:-1)*(1+arm*1.25);if(Math.Abs(part-branch)<hair*.75)return Fissure;}
   if(Math.Abs(part-line)<hair*1.7&&patch>.6)return Stones;
  }
  double slab=SandGround.Hash(hx,hy,1503),stain=SandGround.Noise(gx,gy,64/7.0,4.5,1519,round);int tone=slab<.24?Worn:slab<.8?Plain:Pale;
  if(stain>.68)tone=Math.Max(Worn,tone-1);else if(stain<.3)tone=Math.Min(Pale,tone+1);
  return tone;
 }
}
}
