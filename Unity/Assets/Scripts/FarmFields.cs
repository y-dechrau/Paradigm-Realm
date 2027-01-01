using System;

namespace ParadigmRealm
{
// Farmland as a patchwork of fields (owner, 17 Dec 2026: the farm pictures "contrast greatly with the surrounding farmland hatching.
// i prefer the farm hatching more ... sharpen up the farmland hatching"). The fields are the farm: no picture stands on them.
// Whole plots of wheat, green crops, plough, stubble, orchard and pasture, with hedges between them, laid out over the world, so
// plots run on across tile edges and neighbouring farms are one stretch of country. A plot belongs to the tile its middle lies in,
// so farmland ends at a hedge, not in a blur. Painted at the screen's own pixels for the zoom it is seen at (the older hatching,
// PixelArt.Farmland of 13 Dec, was painted at 64 pixels to a tile and enlarged). ChatGPT reviewed the plan.
// Owner, 20 Dec 2026: "the farms need more definition like the rest of the map. look at aerial photos and use these as a template
// but design the aesthetic like the rest of the game." From the air the country is drawn by its hedges and their trees, not by the
// crops: so the hedges are thick, lit from the upper left with a dark line round them as the map's trees are, trees stand along
// them and throw shadows, fields are four-sided and of different sizes with a headland round each, and the rows are quieter.
// ChatGPT advised that plan too.
// No Unity types: RealmGame (FarmFieldsMap.cs) says what stands round the tile. Lengths are design pixels (a tile is 64 x 40).
public static class FarmFields
{
 public const int Room=10,RW=64+2*Room,RH=40+2*Room;// the grid that says how far the nearest water, hill or river is
 public const double Rim=22;// how far a tile's fields reach: past the stepped edge of its own old ground, which the row before would show in dots (29 Dec 2026)
 public const double Side=33,High=21;// a picture reaches a pixel past its tile, under its neighbours'
 public sealed class Site
 {
  public int col,row,width;         // width: tiles round the world, 0 if it does not wrap
  public bool[] farm=new bool[7];   // 0-5 the neighbours E, SE, SW, W, NW, NE, 6 the tile itself
  public bool[] road=new bool[7];   // the same seven: a road is known there, and no tree stands on its hedges for it to cut through
  public float[] room;              // RW x RH, distance from ground that can hold no field; null where there is none
  public byte[] bank,side;public bool[][] keep;// the rivers near it: see PixelArt.FieldLand (FarmBanks.cs); null where there is none
  public double scale;              // screen pixels to a design pixel
  internal object laid;             // its plots and trees, worked out once
 }
 static readonly double[] EX={64,32,-32,-64,-32,32,0},EY={0,30,30,0,-30,-30,0};
 const double CW=64/3.0,CH=13.5,Tall=1.5;// the plots' grid: three to a tile's width, so it meets at the world's seam
 const double TW=6.4,TH=4.4;// the grid trees are dealt from: ten to a tile's width, for the same reason
 static double Hash(int x,int y,int s){unchecked{uint h=(uint)(x*374761393+y*668265263+s*1442695041);h=(h^(h>>13))*1274126177u;h^=h>>16;return h/4294967295.0;}}
 // Slow variation, sx by sy units a step. round: the world's width in units (0 if it has edges), where it must meet itself.
 static double Noise(double gx,double gy,double sx,double sy,int s,double round)
 {
  double x=gx/sx,y=gy/sy;int ix=(int)Math.Floor(x),iy=(int)Math.Floor(y),i1=ix+1;double fx=x-ix,fy=y-iy;if(round>0){int n=(int)Math.Round(round/sx);ix=((ix%n)+n)%n;i1=((i1%n)+n)%n;}fx=fx*fx*(3-2*fx);fy=fy*fy*(3-2*fy);double a=Hash(ix,iy,s),b=Hash(i1,iy,s),c=Hash(ix,iy+1,s),d=Hash(i1,iy+1,s);return (a+(b-a)*fx)*(1-fy)+(c+(d-c)*fx)*fy;
 }
 struct Plot{public double x,y,mx,my,turnX,turnY,tone,dye;public int kind,id;public bool farm;public byte bank;/* the side of the river it lies on, 0 where there is no river */}
 struct Tree{public double x,y,r,turn;}// a hedgerow tree, or one alone in a field: where its foot stands and how wide its crown is
 sealed class Layout{public Plot[] plots;public Tree[] trees;public double ox,oy;public Site s;}
 static int Round(int c,Site s,int per){if(s.width<=0)return c;int n=s.width*per;return ((c%n)+n)%n;}
 // Which of the seven tiles a point lies in.
 static int Tile(double x,double y){double best=1e9;int own=6;for(int k=0;k<7;k++){double dx=x-EX[k],dy=(y-EY[k])*Slant,d=dx*dx+dy*dy;if(d<best-1e-6){best=d;own=k;}}return own;}
 const double Slant=1.8475;// makes the nearest middle the tile whose hexagon the point is in (its slanting sides run from 0,20 to 32,10)
 static bool RoadBy(Site s,double x,double y){return s.road[Tile(x,y)]||s.road[Tile(x-4,y-5)]||s.road[Tile(x+4,y-5)]||s.road[Tile(x-4,y+1)]||s.road[Tile(x+4,y+1)];}// a road in a tile the crown would reach
 static Layout Lay(Site s)
 {
  var l=new Layout{s=s,ox=s.col*64+((s.row&1)!=0?32:0),oy=s.row*30};int c0=(int)Math.Floor((l.ox-Side)/CW)-2,c1=(int)Math.Floor((l.ox+Side)/CW)+2,r0=(int)Math.Floor((l.oy-High)/CH)-2,r1=(int)Math.Floor((l.oy+High)/CH)+2;l.plots=new Plot[(c1-c0+1)*(r1-r0+1)];int n=0;
  for(int r=r0;r<=r1;r++)for(int c=c0;c<=c1;c++)
  {
   int h=Round(c,s,3);var p=new Plot();p.x=(c+.15+.7*Hash(h,r,961))*CW-l.ox;p.y=(r+.15+.7*Hash(h,r,963))*CH-l.oy;
   // Fields differ in size as real ones do: some plots are one field with the plot to their east, and take everything from it.
   int mc=c,m=h;if(((h+r)&1)==0&&Hash(h,r,975)<.42){mc=c+1;m=Round(mc,s,3);}p.mx=(mc+.15+.7*Hash(m,r,961))*CW-l.ox;p.my=(r+.15+.7*Hash(m,r,963))*CH-l.oy;p.id=m*7919+r*104729;
   {int on=Tile(p.x,p.y);p.farm=s.farm[on];// whose land the plot is: the tile's its own middle lies in
    // By a river, only the plots of the tile's own bank are its fields; one whose middle is in the water counts with that bank.
    if(p.farm&&s.bank!=null){var keep=s.keep[on];if(keep!=null){p.bank=s.side[on];int kx=(int)Math.Floor(p.x-EX[on]+32),ky=(int)Math.Floor(p.y-EY[on]+20);if(kx>=0&&ky>=0&&kx<64&&ky<40&&!keep[ky*64+kx]&&!KeepNear(keep,kx,ky))p.farm=false;}else p.bank=BankAt(s,p.x,p.y);}}
   double kind=Hash(m,r,969);p.kind=kind<.32?0:kind<.55?1:kind<.71?2:kind<.81?3:kind<.89?4:5;
   // Rows run along one side of the field or the other, a little off, and never quite level or upright on the screen's own grid.
   double a=Lean+(Hash(m,r,971)<.6?0:Math.PI/2)+(Hash(m,r,977)-.5)*.16;p.turnX=Math.Cos(a);p.turnY=Math.Sin(a);p.tone=.98+.04*Hash(m,r,973);p.dye=Hash(m,r,974);l.plots[n++]=p;
  }
  // Trees: dealt over the world, kept where one falls on a hedge (more along some hedges than others) or, rarely, out in a field.
  int i0=(int)Math.Floor((l.ox-Side-9)/TW),i1=(int)Math.Floor((l.ox+Side+9)/TW),j0=(int)Math.Floor((l.oy-High-9)/TH),j1=(int)Math.Floor((l.oy+High+9)/TH);var trees=new System.Collections.Generic.List<Tree>();double round=s.width*64;
  for(int j=j0;j<=j1;j++)for(int i=i0;i<=i1;i++)
  {
   int h=Round(i,s,10);double tx=(i+.2+.6*Hash(h,j,993))*TW-l.ox,ty=(j+.2+.6*Hash(h,j,995))*TH-l.oy,gx=l.ox+tx,gy=l.oy+ty,deal=Hash(h,j,991);int a,b;double line,nx,ny;At(l,tx,ty,out a,out b,out line,out nx,out ny);var p=Here(l,a,tx,ty);var q=Here(l,b,tx,ty);
   bool hedge=line<.9&&(p.farm||q.farm)&&deal<.12+.51*Noise(gx,gy,12.8,10,979,round),alone=!hedge&&deal>.972&&p.farm&&line>5.5&&(p.kind==0||p.kind==3||p.kind==5);if(!hedge&&!alone)continue;
   if(RoomAt(s,tx,ty)<3.4||hedge&&RoadBy(s,tx,ty))continue;// not on a bank, and not where a road keeps to the hedge
   if(hedge&&p.farm&&q.farm&&Noise(gx,gy,64/13.0,4,Pair(p,q),round)>.84)continue;// nor in a gateway
   trees.Add(new Tree{x=tx,y=ty,r=alone?3.6+1.2*Hash(h,j,997):2.8+1.7*Hash(h,j,997),turn=Hash(h,j,999)*6.283});
  }
  l.trees=trees.ToArray();return l;
 }
 // Which side of the rivers a point is on, and a plot as it is seen from a point: no farmland across a river from its own bank.
 static byte BankAt(Site s,double x,double y){int i=(int)Math.Floor(x+32+Room),j=(int)Math.Floor(y+20+Room);i=i<0?0:i>=RW?RW-1:i;j=j<0?0:j>=RH?RH-1:j;return s.bank[j*RW+i];}
 static bool KeepNear(bool[] keep,int x,int y){for(int j=-3;j<=3;j++)for(int i=-3;i<=3;i++){int u=x+i,v=y+j;if(u>=0&&v>=0&&u<64&&v<40&&keep[v*64+u])return true;}return false;}
 static Plot Here(Layout l,int i,double x,double y){var p=l.plots[i];if(p.farm&&p.bank!=0&&l.s.bank!=null&&BankAt(l.s,x,y)!=p.bank)p.farm=false;return p;}
 static int Pair(Plot p,Plot q){return unchecked(p.id*31^q.id*31)&1023;}
 // Fields are four-sided more often than not: nearness is measured so that a plot's reach is squarish, in a frame that leans a little.
 const double Lean=-.21;static readonly double LeanX=Math.Cos(Lean),LeanY=Math.Sin(Lean);
 // The field a point lies in (one of its plots), the nearest plot of another field, how far the line between the two fields is
 // (measured on level ground), and which way it lies from here.
 static void At(Layout l,double x,double y,out int one,out int two,out double line,out double nx,out double ny)
 {
  double gx=l.ox+x,gy=l.oy+y;x+=(Noise(gx,gy,8,6,981,l.s.width*64)-.5)*1.2;y+=(Noise(gx,gy,8,6,983,l.s.width*64)-.5)*.8;double d1=1e30,d2=1e30,u1=0,v1=0,u2=0,v2=0;one=two=0;var q=l.plots;
  for(int i=0;i<q.Length;i++){double dx=x-q[i].x,dy=(y-q[i].y)*Tall,u=dx*LeanX+dy*LeanY,v=dy*LeanX-dx*LeanY,d=u*u*u*u+v*v*v*v;if(d<d1){d1=d;one=i;u1=u;v1=v;}}
  int id=q[one].id;bool farm=q[one].farm;
  for(int i=0;i<q.Length;i++){if(q[i].id==id&&q[i].farm==farm)continue;double dx=x-q[i].x,dy=(y-q[i].y)*Tall,u=dx*LeanX+dy*LeanY,v=dy*LeanX-dx*LeanY,d=u*u*u*u+v*v*v*v;if(d<d2){d2=d;two=i;u2=u;v2=v;}}
  double D1=Math.Sqrt(Math.Sqrt(d1)),D2=Math.Sqrt(Math.Sqrt(d2)),a1=D1<1e-6?0:1/(D1*D1*D1),a2=D2<1e-6?0:1/(D2*D2*D2),gu=u2*u2*u2*a2-u1*u1*u1*a1,gv=v2*v2*v2*a2-v1*v1*v1*a1,gl=Math.Sqrt(gu*gu+gv*gv)+1e-9;
  line=(D2-D1)/gl;nx=(gv*LeanY-gu*LeanX)/gl;ny=(-gu*LeanY-gv*LeanX)/gl;
 }
 static bool UnderTree(Layout l,double x,double y){var t=l.trees;for(int i=0;i<t.Length;i++){double dx=x-t[i].x,dy=y-t[i].y+t[i].r*.6;if(dx*dx+dy*dy<t[i].r*t[i].r*1.5)return true;}return false;}
 static float RoomAt(Site s,double x,double y){return s.room==null?99:RoomIn(s.room,x,y);}
 public static float RoomIn(float[] r,double x,double y){double u=x+32+Room-.5,v=y+20+Room-.5;int i=(int)Math.Floor(u),j=(int)Math.Floor(v);i=i<0?0:i>RW-2?RW-2:i;j=j<0?0:j>RH-2?RH-2:j;u-=i;v-=j;u=u<0?0:u>1?1:u;v=v<0?0:v>1?1:v;return (float)((r[j*RW+i]*(1-u)+r[j*RW+i+1]*u)*(1-v)+(r[(j+1)*RW+i]*(1-u)+r[(j+1)*RW+i+1]*u)*v);}
 // What grows at a point of the tile: 0 wheat, 1 a green crop, 2 anything else; -1 where no field lies, on a hedge or its headland, or under a tree.
 public static int Grows(Site s,double x,double y){var l=s.laid as Layout;if(l==null)s.laid=l=Lay(s);int a,b;double line,nx,ny;At(l,x,y,out a,out b,out line,out nx,out ny);var p=Here(l,a,x,y);return !p.farm||line<3.4||RoomAt(s,x,y)<3.5||UnderTree(l,x,y)?-1:p.kind<2?p.kind:2;}
 // Where a road would have to cross a crop: the inside of a plot, not the hedge line round it or open land (FarmKeepOff).
 public static bool[] Crops(Site s){var l=Lay(s);var o=new bool[64*40];for(int y=0;y<40;y++)for(int x=0;x<64;x++){int a,b;double line,nx,ny;At(l,x+.5-32,y+.5-20,out a,out b,out line,out nx,out ny);o[y*64+x]=Here(l,a,x+.5-32,y+.5-20).farm&&line>1.3&&RoomAt(s,x+.5-32,y+.5-20)>2;}return o;}
 // ---------- paint ----------
 static uint C(int r,int g,int b){return 0xff000000u|(uint)(r<<16|g<<8|b);}
 static uint Lit(uint c,double f){int r=(int)((c>>16&255)*f),g=(int)((c>>8&255)*f),b=(int)((c&255)*f);return (c&0xff000000u)|(uint)(Math.Min(255,r)<<16|Math.Min(255,g)<<8|Math.Min(255,b));}
 // The palette is taken from the map's own painted art (owner, 20 Dec 2026, night: "the style of the farms is still not the same,
 // compare the textures, the lines to the trees"). Measured from wood-0, tree-0 and savanna-0: the trees' line is a near-black
 // teal (24,40,40), their leaves run from (40,72,56) up to (88,136,72), and the open ground is olive and ochre. The fields had
 // been brighter and purer than anything else on the map, shaded smoothly, with fine grey-green lines. Now every colour comes
 // from a short ramp of four tones (light, middle, dark, deep) and a tone is never blended: where light changes, the next tone
 // of the ramp is dithered in, pixel by pixel, as the painted trees and ground are; hedges and trees use the trees' own ramp and
 // line; and the picture is painted at the art's own two pixels to a design pixel at every zoom, not at the screen's.
 // Owner, 29 Dec 2026: "i think the farm sprites need to sharpen up as well". The picture had been painted at two pixels to a design pixel
 // and stretched or shrunk to the zoom, which smeared it and let the grass through in dotted lines where two tiles meet. It is painted at
 // the screen's own pixels now, each taking the whole tone of the half design pixel it lies on, as the ground is (SandGround.Snap). The
 // drawing is crisper too, on ChatGPT's advice: closer, unbroken furrows with hardly any dither, slimmer hedges with one dark side, and
 // crowns made of clumps of leaves.
 // Owner, 1 Jan 2027, of a farm beside the mountains: "need to make the farms have more definition, look at the difference in the resolution
 // between the mountains and the farm". The mountains are painted at about four pixels to a design pixel and the fields were at two, with
 // lines two and three screen pixels thick round everything. They are drawn at four now, near at hand every pixel of the screen for itself:
 // lines one pixel thick and only on the side away from the light, hedges made of bushes, each crop with its own plants (ears on the wheat,
 // heads of green on brown earth, clods on the plough, tufts in the grass), and five tones to a colour where there were four.
 public const double Texel=4;// texels to a design pixel
 public const double OnHills=2;// and where the fields lie on a hill, which is painted at that (HillRelief.Fine)
 static uint Deep(uint c){return C((int)((c>>16&255)*.56+12),(int)((c>>8&255)*.56+20),(int)((c&255)*.56+20));}
 static readonly uint WheatA=C(214,184,100),WheatB=C(184,148,72),WheatC=C(140,104,52),LeafA=C(140,160,78),LeafB=C(108,132,62),LeafC=C(72,98,48),SoilA=C(158,118,78),SoilB=C(126,90,60),SoilC=C(88,62,44),StubA=C(196,172,110),StubB=C(170,144,90),StubC=C(128,100,58),GrassA=C(128,146,70),GrassB=C(104,124,58),GrassC=C(76,98,48),
  TreeHi=C(104,146,74),TreeA=C(72,120,72),TreeB=C(44,88,62),TreeC=C(34,64,52),HedgeA=C(88,136,72),HedgeB=C(56,104,68),HedgeC=C(38,72,54),Ink=C(22,36,36),Track=C(172,144,98),TrackB=C(136,108,74);
 static readonly uint[] WheatR={C(240,214,132),WheatA,WheatB,WheatC,Deep(WheatC)},LeafR={C(172,190,96),LeafA,LeafB,LeafC,Deep(LeafC)},SoilR={C(184,144,100),SoilA,SoilB,SoilC,Deep(SoilC)},StubR={C(222,202,142),StubA,StubB,StubC,Deep(StubC)},GrassR={C(152,168,84),GrassA,GrassB,GrassC,Deep(GrassC)},
  TreeR={C(136,176,88),TreeHi,TreeA,TreeB,TreeC,Ink},HedgeR={C(124,164,84),HedgeA,HedgeB,HedgeC,Ink};
 // One tone of a ramp, whole: level 0 is its lightest. Shade moves it on, and where two tones meet they are dithered pixel by pixel.
 static uint Tone(uint[] r,double level,double shade,double gx,double gy,double round)
 {
  double v=level+(1-shade)*3.3+(Grain(gx,gy,971,round)-.5)*.5;int q=(int)Math.Floor(v+.5);return r[q<0?0:q>=r.Length?r.Length-1:q];
 }
 static double Grain(double gx,double gy,int s,double round){int tx=(int)Math.Floor(gx*Texel),ty=(int)Math.Floor(gy*Texel);if(round>0){int n=(int)(round*Texel);tx=((tx%n)+n)%n;}return Hash(tx,ty,s);}
 // The clump of leaves or grass a point lies in, each cw by ch: where in it, from its middle, and how far from the joint with the next.
 static double Clump(double gx,double gy,double cw,double ch,int s,double round,out double dx,out double dy)
 {
  double u=gx/cw,v=gy/ch,best=1e9,next=1e9;int ix=(int)Math.Floor(u),iy=(int)Math.Floor(v),n=round>0?(int)Math.Round(round/cw):0;dx=dy=0;
  for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){int c=ix+i,h=n>0?((c%n)+n)%n:c;double a=u-(c+.5+(Hash(h,iy+j,s)-.5)*.7),b=v-(iy+j+.5+(Hash(h,iy+j,s+1)-.5)*.7),d=a*a+b*b;if(d<best){next=best;best=d;dx=a;dy=b;}else if(d<next)next=d;}
  return Math.Sqrt(next)-Math.Sqrt(best);
 }
 const uint Shadow=0x5c0c1406u;// what a hedge or tree throws on ground that is not a field
 // Whether a pixel of the screen is this tile's to paint: as far as the ground is painted (SandGround.Paint) to the very pixel, or that shows
 // in dots along the edge; and a little further over a neighbour, but never over the end of its road.
 static bool Mine(Site s,double x,double y){double far=Math.Abs(y)+Math.Abs(x)*10/32;if(far>Rim||Math.Abs(x)>33)return false;if(far<=21)return true;int on=Tile(x,y);return on==6||!s.road[on];}
 static double Snap(double v){return (Math.Floor(v*2)+.5)/2;}// seen from afar: a tile's middle lies on a whole design pixel, so neighbours snap alike
 public static int Wide(Site s){return Math.Max(1,(int)Math.Ceiling(2*Side*s.scale));}
 public static int Tallness(Site s){return Math.Max(1,(int)Math.Ceiling(2*High*s.scale));}
 public static uint[] Paint(Site s,bool past=false)// past: a little past its edge, for a picture that is cut to the screen's pixels afterwards
 {
  int w=Wide(s),h=Tallness(s);var o=new uint[w*h];double k=s.scale,step=1/k;
  var l=Lay(s);
  var near=new uint[4];for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   double x=(px+.5)*step-Side,y=(py+.5)*step-High;if(past?Math.Abs(y)+Math.Abs(x)*10/32>Rim+1:!Mine(s,x,y))continue;
   if(k>=1.5){o[py*w+px]=Sample(l,x,y,k);continue;}// every pixel for itself: a line a pixel wide is then never missed
   // Further off a pixel covers several texels: it takes the one of them that is likest to them all, a whole tone still and never a blend.
   int a=0,r=0,g=0,b=0;for(int i=0;i<4;i++){uint q=near[i]=Sample(l,Snap(x+((i&1)-.5)*step*.5),Snap(y+((i>>1)-.5)*step*.5),k);int qa=(int)(q>>24);a+=qa;r+=(int)(q>>16&255)*qa;g+=(int)(q>>8&255)*qa;b+=(int)(q&255)*qa;}
   int best=0;long least=long.MaxValue;for(int i=0;i<4;i++){uint q=near[i];long qa=q>>24,da=qa*4-a,dr=(q>>16&255)*qa*4-r,dg=(q>>8&255)*qa*4-g,db=(q&255)*qa*4-b,d=da*da*20000+dr*dr+dg*dg+db*db;if(d<least){least=d;best=i;}}o[py*w+px]=near[best];
  }
  return o;
 }
 // Light comes from the upper left, as on the rest of the map: hedges and trees have a lit side, a dark side and a line round them,
 // and throw a shadow to the lower right.
 static uint Sample(Layout l,double x,double y,double k)
 {
  double room=RoomAt(l.s,x,y);if(room<1.1)return 0;double gx=l.ox+x,gy=l.oy+y,round=l.s.width*64,least=.55/k;
  // Trees stand over everything; the one whose foot is lowest is in front. dim: a tree's shadow lies here.
  var ts=l.trees;int top=-1;double td=0,tdx=0,tdy=0;bool dim=false;
  for(int i=0;i<ts.Length;i++)
  {
   double ax=x-ts[i].x,ay=y-ts[i].y,r=ts[i].r;if(ax<-r*1.3||ax>r*2.1||ay<-r*1.8||ay>r*.8)continue;
   double sx=(ax-r*.85)/(r*1.1),sy=(ay-r*.1)/(r*.55);if(sx*sx+sy*sy<1)dim=true;
   double dx=ax/r,dy=(ay+r*.6)/(r*.84),d=dx*dx+dy*dy;if(d>1.45)continue;double ang=Math.Atan2(dy,dx);d=Math.Sqrt(d)/(1+.12*Math.Sin(ang*3+ts[i].turn)+.07*Math.Sin(ang*5+ts[i].turn*2.3));
   if(d<1&&(top<0||ts[i].y>ts[top].y)){top=i;td=d;tdx=dx;tdy=dy;}
  }
  if(top>=0)
  {
   double rim=Math.Max(.08,1.05/(k*ts[top].r)),light=-tdx*.6-tdy*.8,leaf=Noise(gx,gy,1.6,1.28,1001,round);if(rim>.6)return light>.3?TreeA:TreeB;
   // The crown is three clumps of leaves, the lowest in front, each with its own lit top and dark foot.
   if(k>1.2)for(int i=2;i>=0;i--){double turn=ts[top].turn+i*2.1,qx=(tdx-(i==2?.02:i==1?.36:-.36))/.62,qy=(tdy-(i==2?.34:i==1?-.12:-.2)-.1*Math.Sin(turn))/.6,q2=qx*qx+qy*qy;if(q2<1||i==0){light=q2>.72&&qy>.1?-.75:light*.35-qx*.45-qy*.75;break;}}
   if(td>1-rim){double sun=-tdx*.6-tdy*.8;return sun>.2?leaf>.45?TreeHi:TreeB:Ink;}// the line is on the dark side; sunlit leaves stand against the field
   if(k>=1.9){double lx,ly,joint=Clump(gx,gy,64/56.0,.92,1005,round,out lx,out ly);light+=-lx*.5-ly*.75-(joint<.14?.3:0);return Tone(TreeR,2.1-light*2,1,gx,gy,round);}
   light+=(leaf-.5)*.35;return light>.5?TreeHi:light>.08?TreeA:light>-.42?TreeB:TreeC;
  }
  int a,b;double line,nx,ny;At(l,x,y,out a,out b,out line,out nx,out ny);var p=Here(l,a,x,y);var q=Here(l,b,x,y);
  // Which way the nearest line lies: to the upper left of here, its hedge's shadow falls on this ground.
  double toward=-nx*.55-ny*.83,bush=Noise(gx,gy,3.2,2.4,985,round);
  if(!p.farm)
  {
   // Open land beside a field: the outer half of the hedge round the farmland, and its shadow.
   if(q.farm){double outer=Math.Max(least,.8+(bush-.35)*.7);if(line<outer)return Hedge(line,outer,toward,bush,k,dim,gx,gy,round);if(toward>.1&&line<outer+2)return Shadow;}
   return dim?Shadow:0;
  }
  bool edge=!q.farm;double thick=Math.Max(least,(edge?1.6:1.25)+(bush-.35)*.7);
  if(room<2.4){line=Math.Min(line,(room-1.1)*.8);edge=true;thick=Math.Max(least,1);toward=.3;}
  if(line<thick)
  {
   if(!edge&&Noise(gx,gy,64/13.0,4,Pair(p,q),round)>.9)return Lit(line>thick-Math.Max(.3,.9/k)?TrackB:Track,dim?.72:1);// a gate, and the trodden way through it
   return Hedge(line,thick,toward,bush,k,dim,gx,gy,round);
  }
  // The field itself. Its tone drifts a little; the hedge to its upper left throws a shadow on it; a headland runs round it,
  // where nothing is sown in rows.
  double inside=line-thick,shade=p.tone*(.97+.06*Noise(gx,gy,64/3.0,15,987,round));bool head=inside<1.5;
  if(toward>.1&&inside<1.6)shade*=.68;if(dim)shade*=.68;
  // Rows: so many units apart, but never closer than three pixels of the screen; counted from the field's middle, so every tile agrees.
  double ux=x-p.mx,uy=y-p.my,u=ux*p.turnX+uy*Tall*p.turnY,v=-ux*p.turnY+uy*Tall*p.turnX,least3=3.1*Math.Sqrt(p.turnX*p.turnX+Tall*Tall*p.turnY*p.turnY)/k;/* rows are never closer than three pixels of the screen, whichever way they run */
  bool fine=k>=1.9;double level;uint[] ramp;uint c;
  if(p.kind==0)
  {
   // Wheat: each row a bank of ears, bright toward the light, with the dark of the stalks between it and the next.
   double gap=Math.Max(2.9,least3),f=Part(u/gap);int row=(int)Math.Floor(u/gap);ramp=WheatR;level=head?2.2:f<.12?1.6:f<.55?.9:f<.78?1.9:3.2;
   if(fine&&!head){double at=v/.95+Hash(row,p.id,1011)*3;int ear=(int)Math.Floor(at);double luck=Hash(ear,row*31+p.id,1013);at-=ear;if(f<.78)level+=at<.3?.9:luck>.45&&f<.6?-.8:0;else if(luck>.8)level-=1.1;}
  }
  else if(p.kind==1)
  {
   // A green crop: heads of leaves in rows on brown earth, each with a lit side and its own shadow.
   double gap=Math.Max(3.1,least3),f=Part(u/gap);int row=(int)Math.Floor(u/gap);
   if(!fine){ramp=LeafR;level=head?2:f<.24?3:f<.62?1:2;}
   else if(head){ramp=LeafR;level=2.3;}
   else
   {
    double step=2.05,at=v/step+((row&1)!=0?.5:0);int plant=(int)Math.Floor(at);double m=(f-.5)*gap,n=(at-plant-.5)*step,r=1.02+.28*Hash(plant,row*31+p.id,1017),ex=m*p.turnX-n*p.turnY,ey=m*p.turnY+n*p.turnX,d=Math.Sqrt(ex*ex+ey*ey)/r,sx=ex-.55,sy=ey-.6;
    if(d<1){ramp=LeafR;level=1.5+(ex*.55+ey*.83)/r*1.9+(d<.28?-.5:0);}
    else{ramp=SoilR;level=sx*sx+sy*sy<r*r?3.7:2.4;}
   }
  }
  else if(p.kind==2)
  {
   // Plough: the turned crest in the light, the furrow dark, and clods lying about.
   double gap=Math.Max(2.7,least3),f=Part(u/gap);int row=(int)Math.Floor(u/gap);ramp=SoilR;level=head?2.2:f<.34?.9:f<.6?1.8:f<.8?2.7:3.8;
   if(fine&&!head){double luck=Hash((int)Math.Floor(v/.55+row*.37),(int)Math.Floor(u/.62)+p.id,1019);level+=luck<.13?-1:luck>.87?1:0;}
  }
  else if(p.kind==3)
  {
   double gap=Math.Max(1.9,least3),f=Part(u/gap);ramp=StubR;level=f<.72||head||k<1.2?1.2:2.1;if(fine&&!head&&f>=.72&&Hash((int)Math.Floor(v/.7),(int)Math.Floor(u/gap)*31+p.id,1021)>.55)level=3;
   double m=Part(u/7.5)-.5,n=Part(v/8.5)-.5,d=m*m*56+n*n*72,ex=m*p.turnX-n*p.turnY,ey=m*p.turnY+n*p.turnX,lit=-ex*.55-ey*.83;// stooks, and the shadow each throws
   if(inside>2.6){if(d<2.6){ramp=WheatR;level=fine&&d>2&&lit<.02?4:1.5-lit*11+(fine&&Part((ex*2+ey)*7)<.34?.9:0);}else if(d<5&&lit<-.03)level=3;}
  }
  else if(p.kind==4)
  {
   // An orchard: rows of small round trees, each lit, lined and shadowed as the hedgerow trees are.
   double m=(Part(u/5.8)-.5)*5.8,n=(Part(v/5.8)-.5)*5.8,ex=m*p.turnX-n*p.turnY,ey=m*p.turnY+n*p.turnX,d=Math.Sqrt(ex*ex+ey*ey),lit=(-ex*.55-ey*.83)/2,sx=ex-1.3,sy=(ey-.9)*1.5;ramp=GrassR;level=bush>.7?1:2;
   if(inside>1.6)
   {
    if(d<2.2)
    {
     double rim=1.05/k;if(d>2.2-rim&&k>1.6)return lit>.3?TreeHi:Ink;double lx,ly,joint=fine?Clump(gx,gy,1,.8,1007,round,out lx,out ly):Zero(out lx,out ly);
     if(fine&&p.dye>.5&&Hash((int)Math.Floor(u/.55),(int)Math.Floor(v/.55)+p.id,1023)>.93)return Lit(C(206,92,58),dim?.7:1);// fruit
     return Tone(TreeR,2.3-lit*2.4+(fine?(lx*.5+ly*.75)*1.2+(joint<.14?.6:0):0),dim?.75:1,gx,gy,round);
    }
    if(sx*sx+sy*sy<3.8)level=3.2;
   }
  }
  else
  {
   // Pasture: tufts, each with its bright tips, and here and there a flower.
   double t=Noise(gx,gy,2.56,1.8,989,round);ramp=GrassR;level=t>.8?3:t<.3?1:2;
   if(fine){double lx,ly,joint=Clump(gx,gy,64/40.0,1.1,1009,round,out lx,out ly);level=1.9+(Noise(gx,gy,64/8.0,5,991,round)-.5)*1.6+(lx*.3+ly*1.3)+(joint<.12?.7:0);if(Hash((int)Math.Floor(u/.5),(int)Math.Floor(v/.5)+p.id,1025)>.988)return Lit(C(232,222,160),dim?.7:1);}
  }
  c=Tone(ramp,level,shade,gx,gy,round);return p.dye<.34?Lit(c,.94):p.dye>.67?Lit(c,1.05):c;// one field is a little darker than the next, all over
 }
 static double Zero(out double a,out double b){a=b=0;return 1;}
 // A hedge, seen across: a row of bushes, each bright on top and dark at its foot, with a thin dark line on the side away from the light.
 static uint Hedge(double line,double thick,double toward,double bush,double k,bool dim,double gx,double gy,double round)
 {
  double across=line/thick,rim=1.05/(k*thick),light=-toward*across;
  if(k<1.9){light+=(bush-.5)*.8;uint c=thick*k>1.6&&across>1-rim&&toward>-.05?Ink:light>.3?HedgeA:light>-.2?HedgeB:HedgeC;return dim?Lit(c,.74):c;}
  double lx,ly,joint=Clump(gx,gy,64/38.0,1.3,1003,round,out lx,out ly);
  if(across>1-rim&&toward>.1)return Ink;
  return Tone(HedgeR,1.7-light*1.1+lx*.9+ly*1.5+(joint<.13?.8:0),dim?.75:1,gx,gy,round);
 }
 static double Part(double v){return v-Math.Floor(v);}
}
}
