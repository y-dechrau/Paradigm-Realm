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
 public const int Grass=1,Savanna=2,Bog=3,Tundra=4,Steppe=5,Waste=6,Ice=7,Crag=8,Kinds=9;
 // Which painted ground a kind of land has: 0 none (the desert is SandGround's own). A river's banks are meadow.
 public static int Kind(int terrain){switch(terrain){case 0:case 7:return Grass;case 16:return Savanna;case 9:return Bog;case 8:return Tundra;case 20:return Steppe;case 10:return Waste;case 14:case 15:return Ice;case 18:return Crag;default:return 0;}}
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 static uint Mix(uint a,uint b,double t){int ar=(int)(a>>16&255),ag=(int)(a>>8&255),ab=(int)(a&255),br=(int)(b>>16&255),bg=(int)(b>>8&255),bb=(int)(b&255);return C((int)(ar+(br-ar)*t),(int)(ag+(bg-ag)*t),(int)(ab+(bb-ab)*t));}
 static uint[] Ramp(int r0,int g0,int b0,int r1,int g1,int b1){var o=new uint[7];for(int k=0;k<7;k++){double t=k/6.0;o[k]=C((int)(r0+(r1-r0)*t),(int)(g0+(g1-g0)*t),(int)(b0+(b1-b0)*t));}return o;}
 // From shade to sun, for the land itself and for the second colour that lies on it in places.
 static readonly uint[][] Main={null,Ramp(44,98,40,142,188,68),Ramp(152,130,62,226,206,120),Ramp(46,68,44,100,124,70),Ramp(108,116,96,170,176,148),Ramp(116,108,58,224,210,130),Ramp(98,90,80,168,158,140),Ramp(192,210,226,250,253,255),Ramp(62,98,52,140,170,86)};
 static readonly uint[][] Other={null,Ramp(78,118,38,166,190,72),Ramp(116,124,54,190,188,94),Ramp(64,58,40,120,112,70),Ramp(150,158,150,214,220,216),Ramp(100,112,58,180,184,102),Ramp(78,74,72,132,126,120),Ramp(168,194,220,226,240,250),Ramp(84,82,78,166,162,150)};
 public static uint Mean(int kind){return kind>=Grass&&kind<=Steppe||kind==Crag?TurfTone[kind][3]:Main[kind][3];}
 // How much of the land the second colour takes, how strong the broad light is, and how many small things stand on it.
 static readonly double[] Share={0,.34,.3,.38,.36,.3,.3,.28,.3},Swing={0,.36,.46,.44,.4,.46,.42,.5,.4},Tufts={0,0,0,0,0,0,0,0,0}/* owner, 23 Dec 2026: "i dont like those small triangular like features": no tufts on any land */,Stones={0,.02,.05,.02,.16,.06,.2,.03,.1};
 public static uint[] Paint(SandGround.Site s)
 {
  int kind=s.kind,w=SandGround.Wide(s),h=SandGround.Tallness(s);var o=new uint[w*h];double step=1/s.scale,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30,round=s.width*64;bool fine=s.scale>=.9;
  uint[] main=Main[kind],other=Other[kind];int sd=1000+kind*40;
  for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   double x=(px+.5)*step-FarmFields.Side,y=(py+.5)*step-FarmFields.High;if(Math.Abs(y)+Math.Abs(x)*10/32>21||Math.Abs(x)>33)continue;double gx=SandGround.Snap(ox+x),gy=SandGround.Snap(oy+y),weave=SandGround.Weave(gx,gy);x=gx-ox;y=gy-oy;/* pixel art: one colour to a design pixel (SandGround.Texel) */
   double wx=gx+(SandGround.Noise(gx,gy,64/5.0,10,sd+1,round)-.5)*26,wy=gy+(SandGround.Noise(gx,gy,64/4.0,11,sd+2,round)-.5)*16;
   double fade=1;if(s.room!=null||s.ends!=null){double r=Math.Min(s.room!=null?FarmFields.RoomIn(s.room,x,y):99,SandGround.ToEnd(s.ends,x,y));fade=(r-1.2)/5+(SandGround.Noise(gx,gy,64/11.0,4.5,sd+3,round)-.5)*.5;fade*=r<.5?0:r<2?(r-.5)/1.5:1;if(fade<=.04)continue;if(fade>1)fade=1;}
   if(kind==Crag){uint rock=Bedrock(gx,gy,round);if(fine)rock=Stone(rock,gx,gy,round,sd,Stones[kind],kind);o[py*w+px]=(rock&0xffffffu)|((uint)(fade*255)<<24);continue;}
   // Broad light and shade, then a closer one; the land rolls a little and no more.
   double light=.5+(SandGround.Noise(wx,wy,64,52,sd+4,round)-.5)*Swing[kind]+(SandGround.Noise(wx,wy,64/2.5,17,sd+5,round)-.5)*.3+(SandGround.Noise(wx,wy,64/7.0,6,sd+6,round)-.5)*.1;
   // Depth (owner, 23 Dec 2026: "the grass and dry steppe needs more depth"): the land has a height that rolls, lit from the upper
   // left as everything on the map is, so slopes facing the light are brighter and those facing away are in shade.
   bool deep=kind==Grass||kind==Steppe;double rise=0;
   if(deep){double e=2.4;rise=Height(wx+e,wy+e*.7,sd,round)-Height(wx-e,wy-e*.7,sd,round);light+=rise*(kind==Grass?1.5:2.6);}
   // Snow lies in long drifts, as the sand does.
   if(kind==Ice){double p=gy/31.0+gx*SandGround.Per(1/104.0,round,8)+SandGround.Noise(gx,gy,64/1.5,30,sd+7,round)*1.2,f=p-Math.Floor(p);double size=SandGround.Smooth((SandGround.Noise(wx,wy,64/1.25,26,sd+8,round)-.36)/.4);light+=size*(f<.78?.16*(f/.78)*(f/.78):-.3*Math.Sin((f-.78)/.22*Math.PI*.85+.25));}
   // The second colour in patches with a wandering edge.
   double patch=SandGround.Noise(wx,wy,64,34,sd+9,round)+(SandGround.Noise(gx,gy,64/6.0,7,sd+10,round)-.5)*.16;bool second=patch+(weave-.5)*.07<Share[kind];
   uint[] ramp=second?other:main;
   if(kind==Grass)light=.5+(light-.5)*.6;/* calmer underneath: the pixel marks carry the grass (the owner's picture) */
   light+=(weave-.5)*.13;/* tones meet through a scatter of pixels */
   int tone=(int)Math.Floor(light*7);if(kind!=Ice)tone=Speck(tone,kind,gx,gy,round,sd);tone=tone<0?0:tone>6?6:tone;uint c=ramp[tone];
   // Grassland after the owner's picture (23 Dec 2026): one green that brightens and darkens softly, the warmer grass melting into
   // it, with no hard edge between tones; then small dabs of darker and lighter grass, round ones.
   if(deep)c=Lie(c,kind,wx,wy,gx,gy,round,sd,rise,weave);
   if(kind>=Grass&&kind<=Steppe)
   {
    c=Turf(kind,gx/SandGround.Texel,gy/SandGround.Texel,round/SandGround.Texel,sd);/* its lengths are pixels of the ground, not design pixels */
    // The steppe shows its dust in ragged patches.
    if(kind==Steppe){double dust=SandGround.Noise(gx,gy,22,10,sd+95,round)*.7+SandGround.Noise(gx,gy,6,3,sd+96,round)*.3;if(dust+(weave-.5)*.05>.62)c=dust>.7&&weave<.3?C(226,206,146):C(204,184,122);}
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
  if(s.skin!=0){int land=kind==Grass?0:kind==Savanna?16:kind==Bog?9:kind==Tundra?8:kind==Steppe?20:kind==Waste?10:kind==Crag?18:14;for(int k=0;k<o.Length;k++)if((o[k]>>24)!=0)o[k]=(o[k]&0xff000000u)|(PixelArt.SkinTone(o[k],land,s.skin)&0xffffffu);}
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
  Seven(50,80,44, 64,100,48, 82,120,54, 98,136,58, 114,146,62, 144,168,78, 172,190,98)};
 static readonly double[] TurfMuch={0,1,.6,.7,.35,.5,0,0,.7};
 // The blades: each a shape two rows high in a box four wide; bit 3 is the left pixel. Top row, then the row it stands on.
 static readonly int[] BladeTop={8,4,10,4,9,0,0,8},BladeFoot={12,14,14,12,15,8,12,8};
 static uint Turf(int kind,double gx,double gy,double round,int sd)
 {
  var tone=TurfTone[kind];double much=TurfMuch[kind];int ix=(int)Math.Floor(gx),iy=(int)Math.Floor(gy),n=round>0?(int)Math.Round(round):0,hx=n>0?((ix%n)+n)%n:ix;
  double under=SandGround.Noise(gx,gy,19,9,sd+81,round)*.65+SandGround.Noise(gx,gy,8,4,sd+82,round)*.35+(SandGround.Hash(hx,iy,sd+80)-.5)*.05;
  uint c=tone[under<.3?2:under>.72?4:3];
  // Tufts: small islands, not filled, their feet darkest.
  double jit=(SandGround.Hash(hx,iy,sd+83)-.5)*.2,tuft=SandGround.Noise(gx,gy,9,4,sd+84,round)*.65+SandGround.Noise(gx,gy,4,2,sd+85,round)*.35,edge=.67+(1-much)*.05;
  if(tuft+jit>edge&&SandGround.Hash(hx,iy,sd+86)<.65)
  {
   double below=SandGround.Noise(gx,gy+1,9,4,sd+84,round)*.65+SandGround.Noise(gx,gy+1,4,2,sd+85,round)*.35;c=tone[below<=edge||SandGround.Hash(hx,iy,sd+87)<.16?0:1];
  }
  // Blades in loose gatherings: cells five wide and three high, every other row of cells set along by two.
  int row=(int)Math.Floor(iy/3.0),sx=ix+(row&1)*2,cx=(int)Math.Floor(sx/5.0),m=n>0?n/5:0,hc=m>0&&n%5==0?((cx%m)+m)%m:cx;
  double gather=SandGround.Noise(gx,gy,11,5,sd+88,round)*.6+SandGround.Noise(gx,gy,26,8,sd+89,round)*.4,chance=(gather-.4)*3.6*much;if(chance<.04*much)chance=.04*much;if(chance>.75)chance=.75;
  if(SandGround.Hash(hc,row,sd+90)<chance)
  {
   double a=SandGround.Hash(hc,row,sd+91),b=SandGround.Hash(hc,row,sd+92);int shape=(int)(a*8)&7,jx=b<.5?0:1,jy=b<.25||b>.75?0:1,lx=sx-cx*5-jx,ly=iy-row*3-jy;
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
 // The height of open land: broad swells, closer rises, and a little unevenness. Goes round the world as the noise does.
 static double Height(double x,double y,int sd,double round){return SandGround.Noise(x,y,64,46,sd+60,round)*.56+SandGround.Noise(x,y,64/2.5,17,sd+61,round)*.3+SandGround.Noise(x,y,64/6.0,7.5,sd+62,round)*.14;}
 // What lies on rolling land: where water gathers the growth is darker and lusher in winding lines; where the ground is worn the
 // earth shows. On the steppe the lines are dry gullies with a pale bank, pale dusty soil shows widely, and straw stands on the lit side.
 static uint Pick(uint c,uint to,double much,double weave){return much>weave?to:c;}
 static uint Lie(uint c,int kind,double wx,double wy,double gx,double gy,double round,int sd,double rise,double weave)
 {
  double run=SandGround.Noise(wx,wy,64/1.5,30,sd+50,round)-.5,off=Math.Abs(run),some=SandGround.Smooth((SandGround.Noise(gx,gy,64,40,sd+51,round)-.5)/.2);
  double worn=SandGround.Noise(wx,wy,64/4.0,9,sd+52,round)+(SandGround.Noise(gx,gy,64/12.0,3.2,sd+53,round)-.5)*.3,where=SandGround.Noise(gx,gy,64/1.25,36,sd+54,round);
  if(kind==Grass)
  {
   double bare=SandGround.Smooth((worn-.7)/.07)*SandGround.Smooth((where-.5)/.14);c=Pick(c,C(150,132,80),.7*bare,weave);
  }
  else
  {
   double bare=SandGround.Smooth((worn-.56)/.1)*SandGround.Smooth((where-.34)/.2);c=Pick(c,C(220,206,158),.75*bare,weave);
   if(off<.02)c=Pick(c,C(110,96,58),.9*(1-off/.02)*some,weave);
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
