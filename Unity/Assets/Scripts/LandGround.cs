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
 public const int Grass=1,Savanna=2,Bog=3,Tundra=4,Steppe=5,Waste=6,Ice=7,Crag=8,Wood=9,Jungle=10,Snowwood=11,Mangrove=12,Downs=13,Peak=14,Magma=15/* the Depths' Magma fields (MagmaFields.cs, 1 Jan 2027) */,HushWood=16,HushGrass=17,HushStreets=18/* the Hushed Land's three (HushedMap.cs) */,HushDead=19,Kinds=20;/* 9 to 14 since 29 Dec 2026: the floor of the woods, and hill and mountain land in the other worlds; no land is left on the old soft ground */
 // Which painted ground a kind of land has: 0 none (the desert is SandGround's own). A river's banks are meadow.
 public static int Kind(int terrain){switch(terrain){case 0:case 7:return Grass;case 16:return Savanna;case 9:return Bog;case 8:return Tundra;case 20:return Steppe;case 10:return Waste;case 14:case 15:return Ice;case 18:return Crag;case 1:return Wood;case 11:return Jungle;case 13:return Snowwood;case 19:return Mangrove;default:return 0;}}
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 static uint Mix(uint a,uint b,double t){int ar=(int)(a>>16&255),ag=(int)(a>>8&255),ab=(int)(a&255),br=(int)(b>>16&255),bg=(int)(b>>8&255),bb=(int)(b&255);return C((int)(ar+(br-ar)*t),(int)(ag+(bg-ag)*t),(int)(ab+(bb-ab)*t));}
 static uint[] Ramp(int r0,int g0,int b0,int r1,int g1,int b1){var o=new uint[7];for(int k=0;k<7;k++){double t=k/6.0;o[k]=C((int)(r0+(r1-r0)*t),(int)(g0+(g1-g0)*t),(int)(b0+(b1-b0)*t));}return o;}
 // From shade to sun, for the land itself and for the second colour that lies on it in places.
 static readonly uint[][] Main={null,Ramp(44,98,40,142,188,68),Ramp(152,130,62,226,206,120),Ramp(46,68,44,100,124,70),Ramp(108,116,96,170,176,148),Ramp(116,108,58,224,210,130),Ramp(98,90,80,168,158,140),Ramp(192,210,226,250,253,255),Ramp(62,98,52,140,170,86)};
 static readonly uint[][] Other={null,Ramp(78,118,38,166,190,72),Ramp(116,124,54,190,188,94),Ramp(64,58,40,120,112,70),Ramp(150,158,150,214,220,216),Ramp(100,112,58,180,184,102),Ramp(78,74,72,132,126,120),Ramp(168,194,220,226,240,250),Ramp(84,82,78,166,162,150)};
 // Ground with growth on it, drawn by Turf; the others are bare.
 public static bool Turfy(int kind){return kind>=Grass&&kind<=Steppe||kind>=Crag&&kind!=Magma&&kind!=HushDead;}
 public static uint Mean(int kind){return kind==Magma?MagmaGround.Mean:kind==HushDead?HushedGround.Mean[3]:Turfy(kind)?TurfTone[kind][3]:Main[kind][3];}
 // How much of the land the second colour takes, how strong the broad light is, and how many small things stand on it.
 static readonly double[] Share={0,.34,.3,.38,.36,.3,.3,.28,.3},Swing={0,.36,.46,.44,.4,.46,.42,.5,.4},Stones={0,.02,.05,.02,.16,.06,.2,.03,.1,.03,.02,.05,.02,.04,.12,0,.03,.02,.06};
 public static uint[] Paint(SandGround.Site s){return SandGround.Paint(s);}
 // The shade at the foot of growth, on the bare lands.
 internal static uint Foot(int kind){return kind==Magma?MagmaGround.Bank:kind==HushDead?HushedGround.Foot:Main[kind][1];}
 // One pixel of a land, from its place in the world.
 internal static uint Tone(int kind,double gx,double gy,double round,bool fine)
 {
  if(kind==Magma)return MagmaGround.Tone(gx,gy,round);if(kind==HushDead)return HushedGround.Dead(gx,gy,round,fine);int sd=1000+kind*40;uint c;
  if(kind==Crag){c=Bedrock(gx,gy,round);return fine?Stone(c,gx,gy,round,sd,Stones[kind],kind):c;}
  if(Turfy(kind))
  {
   c=Turf(kind,gx/SandGround.Texel,gy/SandGround.Texel,round/SandGround.Texel,sd);/* its lengths are pixels of the ground, not design pixels */
   // The steppe shows its dust in ragged patches, a little paler in their middle.
   if(kind==Steppe){double dust=SandGround.Noise(gx,gy,22,10,sd+95,round)*.7+SandGround.Noise(gx,gy,6,3,sd+96,round)*.3+(SandGround.Ragged(gx,gy,round)-.5)*.06;if(dust>.62)c=dust>.74?C(214,195,134):C(204,184,122);}
   if(kind==HushStreets)return HushedGround.Streets(c,gx,gy,round);
   if(!fine)return c;
   if(kind==Bog)c=Pool(c,gx,gy,round,sd);if(Stones[kind]>0)c=Stone(c,gx,gy,round,sd,Stones[kind],kind);return kind==Grass?Flower(c,gx,gy,round,sd):c;
  }
  // Wasteland and ice: broad light and shade, then a closer one; the land rolls a little and no more.
  double wx=gx+(SandGround.Noise(gx,gy,64/5.0,10,sd+1,round)-.5)*26,wy=gy+(SandGround.Noise(gx,gy,64/4.0,11,sd+2,round)-.5)*16,ragged=SandGround.Ragged(gx,gy,round)-.5;
  double light=.5+(SandGround.Noise(wx,wy,64,52,sd+4,round)-.5)*Swing[kind]+(SandGround.Noise(wx,wy,64/2.5,17,sd+5,round)-.5)*.3+(SandGround.Noise(wx,wy,64/7.0,6,sd+6,round)-.5)*.1;
  // Snow lies in long drifts, as the sand does.
  if(kind==Ice){double p=gy/31.0+gx*SandGround.Per(1/104.0,round,8)+SandGround.Noise(gx,gy,64/1.5,30,sd+7,round)*1.2,f=p-Math.Floor(p);double size=SandGround.Smooth((SandGround.Noise(wx,wy,64/1.25,26,sd+8,round)-.36)/.4);light+=size*(f<.78?.16*(f/.78)*(f/.78):-.3*Math.Sin((f-.78)/.22*Math.PI*.85+.25));}
  // The second colour in patches with a wandering edge.
  double patch=SandGround.Noise(wx,wy,64,34,sd+9,round)+(SandGround.Noise(gx,gy,64/6.0,7,sd+10,round)-.5)*.16;uint[] ramp=patch+ragged*.07<Share[kind]?Other[kind]:Main[kind];
  int tone=(int)Math.Floor((light+ragged*.05)*7);if(kind!=Ice)tone=Speck(tone,kind,gx,gy,round,sd);tone=tone<0?0:tone>6?6:tone;c=ramp[tone];if(!fine)return c;
  if(kind==Waste)c=Crack(c,ramp,tone,gx,gy,round,sd);return Stones[kind]>0?Stone(c,gx,gy,round,sd,Stones[kind],kind):c;
 }
 // One thing to a cell of a grid that goes round the world: where it stands in the cell and its own numbers.
 static bool Cell(double gx,double gy,double cw,double ch,double round,int seed,double chance,out double dx,out double dy,out double a,out double b,double low=.3,double span=.45)
 {
  int cx=(int)Math.Floor(gx/cw),cy=(int)Math.Floor(gy/ch),n=round>0?(int)Math.Round(round/cw):0,hx=n>0?((cx%n)+n)%n:cx;dx=dy=a=b=0;if(SandGround.Hash(hx,cy,seed)>chance)return false;
  a=SandGround.Hash(hx,cy,seed+1);b=SandGround.Hash(hx,cy,seed+2);dx=gx-(cx+.22+.56*SandGround.Hash(hx,cy,seed+3))*cw;dy=gy-(cy+low+span*SandGround.Hash(hx,cy,seed+4))*ch;/* low, span: where in its cell it stands, so that nothing is cut by the cell */return true;
 }
 // Open ground exactly after the owner's picture (23 Dec 2026, "please design it like the picture"; ChatGPT, who drew the picture,
 // set out its colours and shapes): flat pixel art in seven tones. Quiet ground in the three middle tones; small broken tufts of
 // darker growth, darkest at their feet; and the mark that makes it grass: little gatherings of upright blades, two pixels high,
 // light with here and there a brighter tip, thick in one place and absent in the next. No shading and no blending.
 static uint[] Seven(params int[] v){var o=new uint[7];for(int k=0;k<7;k++){double t=k==3?0:k>=5?.25:.4;/* drawn in towards the middle tone: calmer, less patchy (owner) */o[k]=C((int)(v[k*3]+(v[9]-v[k*3])*t),(int)(v[k*3+1]+(v[10]-v[k*3+1])*t),(int)(v[k*3+2]+(v[11]-v[k*3+2])*t));}return o;}
 static readonly uint[][] TurfTone={null,
  Seven(43,87,40, 59,110,42, 76,128,44, 94,145,47, 112,157,49, 148,177,60, 184,199,80),
  Seven(120,104,52, 146,124,58, 176,152,74, 198,172,90, 214,190,106, 232,208,124, 246,228,152),
  Seven(30,52,42, 46,73,53, 60,90,58, 75,106,64, 92,122,70, 139,157,80, 168,182,100),
  Seven(74,92,82, 93,110,95, 113,127,106, 133,143,116, 152,160,126, 181,181,139, 216,216,192),
  Seven(84,92,44, 105,113,51, 134,134,60, 158,153,68, 180,170,84, 221,193,105, 238,214,138),null,null,
  Seven(50,80,44, 64,100,48, 82,120,54, 98,136,58, 114,146,62, 144,168,78, 172,190,98),
  Seven(26,58,34, 36,74,40, 48,90,44, 60,106,48, 74,122,52, 104,146,60, 138,170,76),
  Seven(20,62,34, 28,80,38, 38,98,42, 50,116,46, 64,132,50, 96,156,58, 130,180,72),
  Seven(118,132,130, 146,160,158, 172,184,184, 196,206,208, 214,222,224, 228,234,236, 244,248,250),
  Seven(24,52,38, 34,66,42, 44,80,46, 56,94,50, 70,108,54, 98,130,62, 126,152,78),
  Seven(43,87,40, 59,110,42, 76,128,44, 94,145,47, 112,157,49, 148,177,60, 184,199,80),
  Seven(66,82,58, 82,100,64, 98,116,70, 114,132,76, 130,146,84, 156,168,100, 182,190,122),null,
  Seven(26,44,48, 34,55,58, 45,68,66, 56,80,74, 68,92,78, 116,121,62, 178,155,67),
  Seven(110,108,66, 134,130,82, 172,165,120, 198,192,154, 213,208,177, 234,229,208, 248,243,226),
  Seven(26,44,44, 36,58,54, 52,76,62, 70,94,68, 88,110,72, 128,136,72, 156,160,92)};
 static readonly double[] TurfMuch={0,1,.6,.7,.35,.5,0,0,.7,.8,.9,.35,.7,1,.8,0,.75,1,.7};
 // The blades: each a shape two rows high in a box four wide; bit 3 is the left pixel. Top row, then the row it stands on.
 static readonly int[] BladeTop={8,4,10,4,9,0,0,8},BladeFoot={12,14,14,12,15,8,12,8};
 static uint Turf(int kind,double gx,double gy,double round,int sd)
 {
  var tone=TurfTone[kind];double much=TurfMuch[kind];int ix=(int)Math.Floor(gx),iy=(int)Math.Floor(gy),n=round>0?(int)Math.Round(round):0,hx=n>0?((ix%n)+n)%n:ix;
  double under=SandGround.Noise(gx,gy,19,9,sd+81,round)*.65+SandGround.Noise(gx,gy,8,4,sd+82,round)*.35+(SandGround.Noise(gx,gy,4,2.5,sd+80,round)-.5)*.08;/* no lone pixels: see SandGround.Ragged */
  uint c=tone[under<.3?2:under>.72?4:3];
  // Tufts: small islands, not filled, their feet darkest.
  double jit=(SandGround.Hash(hx,iy,sd+83)-.5)*.2,tuft=SandGround.Noise(gx,gy,9,4,sd+84,round)*.65+SandGround.Noise(gx,gy,4,2,sd+85,round)*.35,edge=.67+(1-much)*.05;
  if(tuft+jit>edge&&SandGround.Hash(hx,iy,sd+86)<.65)
  {
   double below=SandGround.Noise(gx,gy+1,9,4,sd+84,round)*.65+SandGround.Noise(gx,gy+1,4,2,sd+85,round)*.35;c=tone[below<=edge||SandGround.Hash(hx,iy,sd+87)<.16?0:1];
  }
  // Blades in loose gatherings: cells five wide and three high, every other row of cells set along by two.
  int row=(int)Math.Floor(iy/3.0),sx=ix+(row&1)*2,m=n>0?n/5:0;double wide=m>0?(double)n/m:5;/* a whole number of cells round the world, whatever its width */int cx=(int)Math.Floor(sx/wide),hc=m>0?((cx%m)+m)%m:cx;
  double gather=SandGround.Noise(gx,gy,11,5,sd+88,round)*.6+SandGround.Noise(gx,gy,26,8,sd+89,round)*.4,chance=(gather-.4)*3.6*much;if(chance<.04*much)chance=.04*much;if(chance>.75)chance=.75;
  if(SandGround.Hash(hc,row,sd+90)<chance)
  {
   double a=SandGround.Hash(hc,row,sd+91),b=SandGround.Hash(hc,row,sd+92);int shape=(int)(a*8)&7,jx=b<.5?0:1,jy=b<.25||b>.75?0:1,lx=sx-(int)Math.Ceiling(cx*wide-1e-6)-jx,ly=iy-row*3-jy;
   if(lx>=0&&lx<4&&ly>=0&&ly<2){int bits=ly==0?BladeTop[shape]:BladeFoot[shape];if((bits>>(3-lx)&1)!=0)c=tone[ly==0&&SandGround.Hash(hc,row,sd+93)<.25?6:5];}
  }
  return c;
 }
 // The rocky coast (owner, 26 Dec 2026: "heavily pixelated in the background, please apply the same method as you have for the grass
 // and desert"): salt turf with the bedrock showing through it in low jointed slabs. The land is divided into uneven cells; where
 // the rock comes to the surface the cells are slabs, close together with dark joints between them, and turf grows over their
 // outer edges. Each slab is one grey, a paler edge to the upper left and a dark foot to the lower right, now and then lichen.
 static readonly uint[] RockTone={C(83,81,69),C(103,99,86),C(120,116,101),C(132,127,111),C(143,138,121),C(160,154,134)};static readonly uint LichenA=C(122,126,90),LichenB=C(146,146,108);
 const double SlabW=64/5.0,SlabH=6.5;
 // Which slab lies at a place, false for turf. joint: an open crack between two slabs (about one meeting in three; the others have
 // grown together, or the rock would look like paving); id gives the slab its own numbers.
 static bool Slab(double gx,double gy,double round,out bool joint,out double id)
 {
  double x=gx+(SandGround.Noise(gx,gy,8,5,1401,round)-.5)*7+(SandGround.Noise(gx,gy,2,1.5,1402,round)-.5)*2,y=gy+(SandGround.Noise(gx,gy,8,5,1403,round)-.5)*4+(SandGround.Noise(gx,gy,2,1.5,1404,round)-.5)*1.4;
  int cx=(int)Math.Floor(x/SlabW),cy=(int)Math.Floor(y/SlabH),n=round>0?(int)Math.Round(round/SlabW):0;double d1=99,d2=99,i2=0;bool r1=false,r2=false;id=0;
  for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++)
  {
   int ix=cx+i,iy=cy+j,hx=n>0?((ix%n)+n)%n:ix;double px=(ix+.5+((iy&1)==0?.25:-.25)+(SandGround.Hash(hx,iy,1405)-.5)*.8)*SlabW,py=(iy+.5+(SandGround.Hash(hx,iy,1406)-.5)*.8)*SlabH,ex=(x-px)/SlabW,ey=(y-py)/SlabH,d=Math.Sqrt(ex*ex+ey*ey);
   if(d>=d2)continue;double bare=SandGround.Noise(px,py,32,15,1407,round)*.8+SandGround.Hash(hx,iy,1408)*.2;bool rock=bare>.5;double own=SandGround.Hash(hx,iy,1409);
   if(d<d1){d2=d1;r2=r1;i2=id;d1=d;r1=rock;id=own;}else{d2=d;r2=rock;i2=own;}
  }
  double gap=(d2-d1)*SlabH,pair=id+i2;pair=pair*7-Math.Floor(pair*7);joint=r1&&r2&&pair<.36&&gap<.6;return r1&&(r2||gap>1.2);
 }
 // One pixel of that ground, from its place in the world. Also what lies under it and beyond its edge (PixelArt.LookBase), so that no other rim shows.
 public static uint Bedrock(double gx,double gy,double round)
 {
  bool joint,j2;double id,i2;
  if(!Slab(gx,gy,round,out joint,out id))
  {
   if(Slab(gx-.5,gy-1,round,out j2,out i2))return TurfTone[Crag][0];/* the slab's shadow on the grass */
   return Turf(Crag,gx/SandGround.Texel,gy/SandGround.Texel,round/SandGround.Texel,1000+Crag*40);
  }
  // Grass has taken hold in the rock's hollows.
  double qx=gx+(SandGround.Noise(gx,gy,2,1.3,1417,round)-.5)*5+(gy-Math.Floor(gy/3)*3)*.6,qy=gy+(SandGround.Noise(gx,gy,2,1.3,1418,round)-.5)*3;/* pushed about, so that no patch is square */
  if(SandGround.Noise(qx,qy,4,2,1413,round)*.6+SandGround.Noise(gx,gy,16,7,1414,round)*.4>.7)return TurfTone[Crag][SandGround.Noise(gx,gy,2,1,1415,round)>.5?3:1];
  if(joint)return RockTone[1];
  int tone=id<.25?2:id<.8?3:4;double face=SandGround.Noise(gx,gy,8,3.5,1410,round)*.7+SandGround.Noise(gx,gy,3.2,1.5,1416,round)*.3;if(face>.64)tone++;else if(face<.34)tone--;
  bool up=Slab(gx-.5,gy-.5,round,out j2,out i2)&&!j2,down=Slab(gx+.5,gy+1,round,out j2,out i2),low=Slab(gx,gy+.5,round,out j2,out i2);
  if(!low)return RockTone[0];if(!down)return RockTone[1];if(!up&&face>.4)tone=5;
  double moss=SandGround.Noise(qx,qy,3.2,1.8,1411,round)*.5+SandGround.Noise(gx,gy,32,14,1412,round)*.5;
  if(moss>.64){int hx=(int)Math.Floor(gx/SandGround.Texel),n=round>0?(int)Math.Round(round/SandGround.Texel):0;if(n>0)hx=((hx%n)+n)%n;double fleck=SandGround.Hash(hx,(int)Math.Floor(gy/SandGround.Texel),1419);if(fleck<(moss-.62)*5)return fleck<.12?LichenB:LichenA;}
  return RockTone[tone];
 }
 // The low face of rock where that coast meets the water, below pixels above it: whole tones in broad blocks, lightest at the lip.
 public static uint CliffTone(double gx,double gy,int below)
 {
  double block=SandGround.Noise(gx,gy,9,40,1421,0)*.7+SandGround.Noise(gx,gy,3.5,9,1422,0)*.3;int tone=below>=5?4:below>=3?3:below==2?2:1;if(below>1&&below<6){if(block>.62)tone++;else if(block<.38)tone--;}
  return RockTone[tone<0?0:tone>5?5:tone];
 }
 // The small marks of growth, pixel by pixel (the owner's picture): short light dashes where the growth is fresh, ragged dark
 // clumps where it is thick, and a stray lighter or darker pixel here and there. Returns the tone to use.
 static int Speck(int tone,int kind,double gx,double gy,double round,int sd)
 {
  int ix=(int)Math.Floor(gx/2),iy=(int)Math.Floor(gy),n=round>0?(int)Math.Round(round/2):0;if(n>0)ix=((ix%n)+n)%n;double h=SandGround.Hash(ix,iy,sd+70),much=kind==Grass?1:kind==Waste?.4:.7;
  double dark=SandGround.Noise(gx,gy,64/7.0,5.5,sd+72,round)*.6+SandGround.Noise(gx,gy,64/2.5,16,sd+73,round)*.4,lit=SandGround.Noise(gx,gy,64/8.0,4.5,sd+71,round)*.6+SandGround.Noise(gx,gy,64/2.0,20,sd+74,round)*.4;
  if(dark>.57&&h<(dark-.55)*11*much)return tone-(dark>.64?3:2);
  if(lit>.55&&h>1-(lit-.53)*3.2*much)return tone+(h>.93?3:2);
  if(h>.955)return tone+1;if(h<.04)return tone-1;return tone;
 }
 static uint Flower(uint c,double gx,double gy,double round,int sd)
 {
  double dx,dy,a,b;if(!Cell(gx,gy,64/5.0,9,round,sd+26,.025,out dx,out dy,out a,out b))return c;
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
