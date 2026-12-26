using System;

namespace ParadigmRealm
{
// Hills as one continuous piece of land (owner, 17 Dec 2026: "the hills dont synergise together ... they look like a print of
// something straight on the map", and a hill must not change when a town is founded on it).
// Until now every hill tile was stamped with a cut-out picture that had its own outline, boulders and flat base, so neighbours
// could only overlap. Here the land itself rises: one height for every point of the map, worked out from the hill tiles round it,
// and each hill tile paints its own share of that surface, every point lifted straight up by its height. Two neighbours work out
// the same height where they meet, so a group of hills is one range with no joins.
//  - The skeleton: each hill tile has a summit a little off its middle, and ridges run to the hills beside it. A region has a
//    dominant direction: ridges along it are high, those across it are low spurs or passes (ChatGPT's review: summits joined
//    evenly to every neighbour would show the hexagons). (Ridges climbed towards mountains until 26 Dec 2026; now the land runs down before them: Site.peak.)
//  - The form: the fall of the ground is bent by noise and cut by gullies; rock country breaks into crags, sandstone into ledges,
//    downs stay smooth. Height runs out to nothing at the foot and the picture fades into the ground there: no outline.
//  - The light comes from the north-west, as everywhere on the map; rock shows only where the ground is steep.
// No Unity types, no world: the caller (HillReliefMap.cs) says what stands round the tile. Lengths are design pixels (a tile is
// 64 x 40); the picture is painted at twice that.
public static class HillRelief
{
 public const int Fine=2,Left=54,Top=62,Below=30,W=2*Left*Fine,H=(Top+Below)*Fine;// the tile's middle is at (Left,Top)
 public const int None=0,Hill=1,Mountain=2;
 public const int Rock=0,Downs=1,Dry=2,Snow=3;
 public const double Lift=19;// a full summit, in design pixels; mountains stand 90 to 100
 public const int RoadAcross=22;// ground samples (half design pixels): a run of road no deeper than this is a road crossing the slope
 // What the painter is told. Entry 6 is the tile itself, 0 to 5 its neighbours E, SE, SW, W, NW, NE (World.HexDi order).
 public sealed class Site
 {
  public int[] what=new int[7],kind=new int[7],col=new int[7],row=new int[7];public uint[] cover=new uint[7];
  public int width;                 // tiles round the world (0: it does not wrap), so the noise joins at the seam
  public int wet;                   // bit k: the neighbour on side k is water, and the land runs down to it
  public int peak;                  // bit k: a painted mountain stands on side k, and the land runs down before its foot, so that no hill is drawn over the trees there (owner, 26 Dec 2026)
  public bool farm;public Func<double,double,uint> field;/* field: the colour of the farm's fields at a ground point (0 none) */public Func<double,double,uint> road;// road: the colour at a ground point of the tile (0 none)
  public int wall;public double wallAt; // 0 none, 1 palisade, 2 stone; how far from the town's middle it runs
  public bool mine;public double mineX,mineY;// a mine on the hill and the ground point it stands at: the painter digs it in (colour only, never height)
  public uint street;public double townAt;// the trodden earth or paving between a town's buildings, and how far it reaches
  public uint wash;                 // the owner's colour, laid on as faintly as on level ground
 }
 static readonly double[] EX={64,32,-32,-64,-32,32},EY={0,48,48,0,-48,-48};// neighbours' middles on level ground (rows are drawn at 30 of 48)
 const double Flat=1.6;// level ground to the drawn map: 1.6 down the page is 1

 // ---------- noise that joins at the world's seam ----------
 static double Hash(int x,int y,int s){unchecked{int h=x*374761393+y*668265263+s*1274126177;h=(h^(h>>13))*1274126177;h^=h>>16;return (h&0x7fffffff)/2147483647.0;}}
 [ThreadStatic] static int wrap;// one for each painting thread; design pixels round the world, 0 none
 static double Noise(double x,double y,double cell,int s)
 {
  double fx=x/cell,fy=y/cell;int ix=(int)Math.Floor(fx),iy=(int)Math.Floor(fy);fx-=ix;fy-=iy;fx=fx*fx*(3-2*fx);fy=fy*fy*(3-2*fy);
  int x1=ix+1;if(wrap>0){int n=Math.Max(1,(int)Math.Round(wrap/cell));ix=((ix%n)+n)%n;x1=((x1%n)+n)%n;}
  double a=Hash(ix,iy,s),b=Hash(x1,iy,s),c=Hash(ix,iy+1,s),d=Hash(x1,iy+1,s);return a+(b-a)*fx+(c-a)*fy+(a-b-c+d)*fx*fy;
 }
 static double Smooth(double a,double b,double v){v=(v-a)/(b-a);v=v<0?0:v>1?1:v;return v*v*(3-2*v);}

 // ---------- the skeleton ----------
 struct Bone{public double ax,ay,bx,by,ah,bh,sag;}
 static void Summit(int col,int row,double cx,double cy,out double x,out double y,out double h)
 {
  x=cx+(Hash(col,row,11)-.5)*18;y=cy+(Hash(col,row,12)-.5)*18;double k=Hash(col,row,13);h=k<.22?.62+k*.5:.78+.22*Hash(col,row,14);
 }
 // The lie of the ranges here: an angle that turns slowly across the map.
 static double Strike(double x,double y){return Noise(x,y,512,21)*Math.PI*1.6;}
 static double Along(double ax,double ay,double bx,double by,double wx,double wy){double a=Math.Atan2(by-ay,bx-ax),d=Math.Cos(a-Strike(wx,wy));return d*d;}
 sealed class Frame{public Bone[] bones=new Bone[24];public int n;public double[] sx=new double[7],sy=new double[7],sh=new double[7];public double ox,oy;public Site s;}
 static Frame Build(Site s)
 {
  var f=new Frame();f.s=s;wrap=s.width>0?s.width*64:0;f.ox=s.col[6]*64+((s.row[6]&1)!=0?32:0);f.oy=s.row[6]*48;
  for(int k=0;k<7;k++)
  {
   double cx=k==6?0:EX[k],cy=k==6?0:EY[k];if(s.what[k]==None)continue;Summit(s.col[k],s.row[k],cx,cy,out f.sx[k],out f.sy[k],out f.sh[k]);
   if(s.what[k]==Mountain){f.sx[k]=cx;f.sy[k]=cy;f.sh[k]=1.45;continue;}
   f.bones[f.n++]=new Bone{ax=f.sx[k],ay=f.sy[k],bx=f.sx[k],by=f.sy[k],ah=f.sh[k],bh=f.sh[k]};
  }
  for(int k=0;k<6;k++){Join(f,6,k);Join(f,k,(k+1)%6);}
  return f;
 }
 static void Join(Frame f,int a,int b)
 {
  var s=f.s;if(s.what[a]==None||s.what[b]==None||s.what[a]==Mountain&&s.what[b]==Mountain)return;
  // Both tiles must settle the ridge alike, so it is judged from the pair in a fixed order.
  bool swap=s.row[b]<s.row[a]||s.row[b]==s.row[a]&&(b==3||a==0||(a!=6&&b!=6&&EX[b]<EX[a]));int p=swap?b:a,q=swap?a:b;
  double mx=f.ox+((p==6?0:EX[p])+(q==6?0:EX[q]))/2,my=f.oy+((p==6?0:EY[p])+(q==6?0:EY[q]))/2;
  if(wrap>0){mx%=wrap;if(mx<0)mx+=wrap;}
  double along=Along(f.sx[p],f.sy[p],f.sx[q],f.sy[q],mx,my),luck=Hash(s.col[p]*7+s.row[p]*3,s.col[q]*5+s.row[q]*11,31);
  double sag=s.what[p]==Mountain||s.what[q]==Mountain?.06:along>.6?.08+.16*luck:along>.25?.24+.3*luck:.5+.34*luck;
  f.bones[f.n++]=new Bone{ax=f.sx[p],ay=f.sy[p],bx=f.sx[q],by=f.sy[q],ah=f.sh[p],bh=f.sh[q],sag=sag};
 }
 // Where a point belongs among the tiles' kinds: shares that fade over about a third of a tile.
 static double Share(Frame f,double x,double y,int kind)
 {
  double sum=0,got=0;for(int k=0;k<7;k++){if(f.s.what[k]!=Hill)continue;double cx=k==6?0:EX[k],cy=k==6?0:EY[k],d=((x-cx)*(x-cx)+(y-cy)*(y-cy))/1500.0,w=Math.Exp(-d*1.7);sum+=w;if(f.s.kind[k]==kind)got+=w;}
  return sum<=0?0:got/sum;
 }
 const double Reach=33;
 // How far from a mountain's middle a hill begins, and where it has its whole height (the middle of the next tile is 58 to 64 away; not over 61, or a hill two tiles off would have to know of the mountain for the two to agree at their corner).
 // Behind it (up the page) the land may rise that much nearer: it is drawn before the mountain and covers nothing, and the mountain does not stand in a bowl.
 const double PeakClear=38,PeakFull=61,PeakBehind=24;
 // The height of the ground at a point (level-ground units from the tile's middle), 0 to about 1.2.
 static double Height(Frame f,double x,double y)
 {
  double wx=f.ox+x,wy=f.oy+y;
  double ux=x+(Noise(wx,wy,32,41)-.5)*17+(Noise(wx,wy,16,42)-.5)*8,uy=y+(Noise(wx,wy,32,43)-.5)*17+(Noise(wx,wy,16,44)-.5)*8;
  double best=0,second=0,qx=0,qy=0,far=0;
  for(int i=0;i<f.n;i++)
  {
   var b=f.bones[i];double vx=b.bx-b.ax,vy=b.by-b.ay,len=vx*vx+vy*vy,t=len<=0?0:((ux-b.ax)*vx+(uy-b.ay)*vy)/len;t=t<0?0:t>1?1:t;
   double dx=ux-b.ax-vx*t,dy=uy-b.ay-vy*t,d=(dx*dx+dy*dy)/(Reach*Reach);if(d>=1)continue;
   double crest=(b.ah+(b.bh-b.ah)*t)*(1-b.sag*Math.Sin(Math.PI*t)),fall=1-d;double h=crest*fall*Math.Sqrt(fall);if(h>best){second=best;best=h;double dd=Math.Sqrt(dx*dx+dy*dy)+.01;far=dd/Reach;qx=b.ax+vx*t+dx/dd*15;qy=b.ay+vy*t+dy/dd*15;}else if(h>second)second=h;
  }
  if(best<=0)return 0;
  // Where two ridges meet the valley floor is rounded, not a crease.
  double near=best-second;if(near<.08)best+=(.08-near)*(.08-near)*1.6;
  // Spurs and gullies run straight down from the crest: the cut depends only on which way a point lies from the ridge above it,
  // deepest half way down, none on the crest or at the foot.
  double run=Noise(f.ox+qx,f.oy+qy,8,51)*.62+Noise(f.ox+qx,f.oy+qy,16,52)*.38;best*=1+(run-.52)*1.15*4*far*(1-far)*Math.Min(1,far*1.6);
  best*=.94+.12*Noise(wx,wy,16,53);
  // The land runs down to open water, by the distance from the water tile's middle so that two hills beside one bay agree.
  if(f.s.wet!=0)for(int k=0;k<6;k++)if((f.s.wet&(1<<k))!=0){double dx=x-EX[k],dy=y-EY[k];best*=Smooth(36,52,Math.Sqrt(dx*dx+dy*dy));}
  // No hill's foot runs far into the level tiles round it.
  {double near2=1e9;for(int k=0;k<7;k++)if(f.s.what[k]!=None){double cx=k==6?0:EX[k],cy=k==6?0:EY[k];near2=Math.Min(near2,(x-cx)*(x-cx)+(y-cy)*(y-cy));}best*=1-Smooth(38,51,Math.Sqrt(near2));}
  // Crags and ledges.
  double rock=Share(f,x,y,Rock)+Share(f,x,y,Snow),dry=Share(f,x,y,Dry);
  if(rock>.02){double edge=.3+.3*Noise(wx,wy,32,61),crag=Smooth(.36,.62,Noise(wx,wy,32,63)*.6+Noise(wx,wy,16,64)*.4),step=best<edge?best*.66:edge*.66+Smooth(edge,edge+.15,best)*.3+(best-edge)*.62;best+=(step-best)*rock*crag;}
  if(dry>.02){/* ledges here and there and at their own levels, or a hill alone is a stepped pyramid */double at=best*3.1+1.3*Noise(wx,wy,32,62),i=Math.Floor(at),r=at-i,step=(i+Smooth(.5,.92,r))/3.1;best+=(step*.95-best)*dry*.55*Smooth(.38,.62,Noise(wx,wy,16,65)*.5+Noise(wx,wy,32,66)*.5)*Smooth(.1,.3,best);}
  if(f.s.peak!=0)for(int k=0;k<6;k++)if((f.s.peak&(1<<k))!=0){double dx=x-EX[k],dy=y-EY[k],d=Math.Sqrt(dx*dx+dy*dy);if(dy<0&&d>0)d-=dy/d*PeakBehind;best*=Smooth(PeakClear,PeakFull,d);}/* last, so that no ledge lifts it again */
  return best;
 }

 // ---------- paint ----------
 static uint C(int r,int g,int b){return 0xff000000u|(uint)(r<<16|g<<8|b);}
 static uint Mix(uint a,uint b,double t){if(t<=0)return a;if(t>=1)return b;int ar=(int)(a>>16&255),ag=(int)(a>>8&255),ab=(int)(a&255),br=(int)(b>>16&255),bg=(int)(b>>8&255),bb=(int)(b&255);return C((int)(ar+(br-ar)*t),(int)(ag+(bg-ag)*t),(int)(ab+(bb-ab)*t));}
 static uint Lit(uint c,double f){int r=(int)((c>>16&255)*f),g=(int)((c>>8&255)*f),b=(int)((c&255)*f);return C(Math.Min(255,r),Math.Min(255,g),Math.Min(255,b));}
 static uint Pick(uint[] ramp,double v){int i=(int)(v*ramp.Length);return ramp[i<0?0:i>=ramp.Length?ramp.Length-1:i];}
 static readonly uint[] Grey={C(52,46,46),C(78,70,66),C(106,97,89),C(136,126,113),C(166,156,138)},Sandstone={C(112,66,46),C(146,92,60),C(174,118,76),C(196,144,94),C(214,170,116)},Cold={C(62,66,80),C(88,92,106),C(116,120,132),C(146,150,160),C(178,182,190)};
 // Broken rock: upright blocks, each with its own tone, a lit edge to the north-west and a dark crack to the south-east.
 static double Blocks(double x,double y)
 {
  double cw=6.5,ch=8,u=x/cw,v=y/ch;int iu=(int)Math.Floor(u),iv=(int)Math.Floor(v);double best=9,next=9,tone=0,bx=0,by=0;
  for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){int a=iu+i,b=iv+j,ha=a;if(wrap>0){int n=Math.Max(1,(int)Math.Round(wrap/cw));ha=((a%n)+n)%n;}double px=a+.15+.7*Hash(ha,b,71),py=b+.15+.7*Hash(ha,b,72),dx=u-px,dy=(v-py)*.8,d=dx*dx+dy*dy;if(d<best){next=best;best=d;tone=Hash(ha,b,73);bx=dx;by=dy;}else if(d<next)next=d;}
  double crack=Math.Sqrt(next)-Math.Sqrt(best);double t=.36+.34*tone-(bx+by)*.42;if(crack<.1)t-=.34;return t;
 }
 // The tile's share of the surface. Returns W x H pixels (0 = nothing there), row 0 at the top.
 // surface, when given, is filled with the height in design pixels at each level-ground point asked for (the buildings' footings).
 public static uint[] Paint(Site s)
 {
  var f=Build(s);var px=new uint[W*H];int gw=W/Fine+3,gh=Below+Below+22;double gy0=-(Below+10);
  var hs=new double[gw*gh];for(int j=0;j<gh;j++)for(int i=0;i<gw;i++)hs[j*gw+i]=Height(f,i-1-Left,(gy0+j)*Flat);
  Func<double,double,double> at=(x,y)=>{double u=x+Left+1,v=y-gy0;int i=(int)Math.Floor(u),j=(int)Math.Floor(v);i=i<0?0:i>gw-2?gw-2:i;j=j<0?0:j>gh-2?gh-2:j;u-=i;v-=j;double a=hs[j*gw+i],b=hs[j*gw+i+1],c=hs[(j+1)*gw+i],d=hs[(j+1)*gw+i+1];return a+(b-a)*u+(c-a)*v+(a-b-c+d)*u*v;};
  // A road keeps its own width on a slope (owner, 20 Dec 2026: "roads and other tile improvements shouldn't be stretched on
  // hills"). The ground of a face that looks toward us is drawn several rows deep for each row of level ground, and the road
  // lying on it was drawn that deep too: a path a few pixels wide became a broad grey smear down the hillside. Where a road
  // crosses such a face it is now painted only as many rows deep as it is wide, in the middle of the face; the rest of the
  // face is the hill's own ground. A road running straight up or down the slope is as long as the slope and is left alone.
  int rowsN=(gh-3)*Fine;var roadless=new bool[H];var topOf=new int[Math.Max(1,rowsN)];
  for(int xi=0;xi<W;xi++)
  {
   double x=(xi+.5)/Fine-Left;int last=int.MinValue;
   if(s.road!=null){Array.Clear(roadless,0,H);int run=-1;
    for(int yi=0;yi<=rowsN;yi++){bool on=false;if(yi<rowsN){double y=gy0+1+(yi+.5)/Fine;topOf[yi]=(int)Math.Round((Top+y-at(x,y)*Lift)*Fine);on=(s.road(x,y)>>24)>40;}
     if(on){if(run<0)run=yi;continue;}if(run<0)continue;
     int n=yi-run,lo=run>0?Math.Min(topOf[run],topOf[run-1]+1):topOf[run],hi=topOf[yi-1];
     if(n<=RoadAcross&&hi-lo+1>n+1){int mid=(lo+hi)/2,a=mid-n/2,b=a+n-1;for(int r=lo;r<=hi;r++)if((r<a||r>b)&&r>=0&&r<H)roadless[r]=true;}
     run=-1;}}
   for(int yi=0;yi<(gh-3)*Fine;yi++)
   {
    double y=gy0+1+(yi+.5)/Fine,ly=y*Flat;
    double h=at(x,y);double skirt=Skirt(s,x,ly);if(h<=.012&&skirt<=0){last=int.MinValue;continue;}
    int top=(int)Math.Round((Top+y-h*Lift)*Fine),from=last==int.MinValue||top<=last?top:last+1;last=top;// a steep face is drawn down to the sample before it, whoever's that was
    // Whose ground this is: the nearest of the hills and mountains round it.
    double mine=x*x+ly*ly;bool own=true;for(int k=0;k<6&&own;k++)if(s.what[k]!=None){double dx=x-EX[k],dy=ly-EY[k];if(dx*dx+dy*dy<mine-110)own=false;}// each picture runs a pixel under its neighbour's, so smoothing leaves no line
    if(!own)continue;
    double wy=f.oy/Flat+y,wx=f.ox+x;uint c=Colour(f,at,x,y,wx,wy,h,f.oy/Flat+top/(double)Fine,skirt,top<0||top>=H||!roadless[top]);
    for(int r=from;r<=top;r++)if(r>=0&&r<H)px[r*W+xi]=from==top?c:Colour(f,at,x,y-(top-r)*.5/Math.Max(1,top-from+1),wx,wy,h,f.oy/Flat+r/(double)Fine,skirt,!roadless[r]);
    // A town's wall stands on the land as it finds it: the land itself is never changed by a town.
    if(s.wall>0){double up,side;bool gate;if(WallOver(f,x,ly,out up,out side,out gate)){int head=top-(int)Math.Round(up*Fine);for(int r=head;r<=top;r++)if(r>=0&&r<H)px[r*W+xi]=WallColour(s.wall,x,r-head,top-r,side,gate,(int)Math.Round(f.oy/Flat*Fine)+r);}}
   }
  }
  return px;
 }
 // Two hills side by side may stand on different ground (sand against grass). Along the side they share the picture stays solid down
 // to level ground, so the one colour runs into the other instead of ending at the tile's edge. 0 to 1.
 static double Skirt(Site s,double x,double ly)
 {
  double best=0;for(int k=0;k<6;k++){if(s.what[k]!=Hill||s.cover[k]==s.cover[6])continue;double p=32-(x*EX[k]+ly*EY[k])/64;if(p>=15)continue;double a=1-Smooth(3,15,Math.Abs(p));
   for(int j=0;j<6;j++)if(s.what[j]!=Hill){double q=32-(x*EX[j]+ly*EY[j])/64;a*=Smooth(-2,11,q);}if(a>best)best=a;}
  return best;
 }
 static uint Colour(Frame f,Func<double,double,double> at,double x,double y,double wx,double wy,double h,double page,double skirt,bool road=true)
 {
  var s=f.s;double hx=(at(x+1,y)-at(x-1,y))*Lift/2,hy=(at(x,y+.8)-at(x,y-.8))*Lift/(1.6*Flat);
  double steep=Math.Sqrt(hx*hx+hy*hy),ly=y*Flat;
  // Light from the north-west, and a little from the open sky.
  double n=1/Math.Sqrt(1+hx*hx+hy*hy),light=(hx*.50+hy*.42+.76)*n;
  double hollow=(at(x-5,y)+at(x+5,y)+at(x,y-3)+at(x,y+3))/4-h;// in a hollow there is less sky
  light-=Math.Max(-.1,Math.Min(.16,hollow*1.1));
  double grain=Noise(wx,wy*Flat,4,81)*.6+Noise(wx,wy*Flat,2,82)*.4;
  double band=light+(grain-.5)*.17;band=Math.Floor(band*9+.5)/9;
  double rock=Share(f,x,ly,Rock),dry=Share(f,x,ly,Dry),snow=Share(f,x,ly,Snow);
  // The cover: the land's own ground, each tile's colour fading into the next.
  double cr=0,cg=0,cb=0,sum=0;for(int k=0;k<7;k++){if(s.what[k]!=Hill)continue;double cx=k==6?0:EX[k],cy=k==6?0:EY[k],w=Math.Exp(-((x-cx)*(x-cx)+(ly-cy)*(ly-cy))/900.0);uint q=s.cover[k];cr+=w*(q>>16&255);cg+=w*(q>>8&255);cb+=w*(q&255);sum+=w;}
  uint cover=C((int)(cr/sum),(int)(cg/sum),(int)(cb/sum));
  double tone=.62*Noise(wx,wy*Flat,64,91)+.38*Noise(wx,wy*Flat,16,92);cover=Lit(cover,.93+.14*tone);
  /* higher ground is drier and paler, as on a relief map */if(snow<.5)cover=Mix(cover,C(176,172,92),Smooth(.35,1.1,h)*.26);uint c=Lit(cover,.44+.74*band);if(band>.9)c=Mix(c,snow>.5?C(255,255,255):C(214,208,110),(band-.9)*.7);else if(band<.62)c=Mix(c,snow>.5?C(120,142,190):C(44,74,50),(.62-band)*.6);
  // Tufts and stones a pixel or two across, so a slope is drawn as finely as the trees on it.
  if(snow<.5){int gx=(int)Math.Floor(wx*Fine),gy=(int)Math.Floor(wy*Fine);if(wrap>0){int round=wrap*Fine;gx=((gx%round)+round)%round;}double tuft=Hash(gx>>1,gy,97),patch=Noise(wx,wy*Flat,8,98);if(tuft<.05+.12*patch)c=Lit(c,.86);else if(tuft>.965-.05*patch)c=Lit(c,1.13);}
  if(s.townAt>0){double tx=x-f.sx[6]*.5,ty=ly-f.sy[6]*.5,d=Math.Sqrt(tx*tx+ty*ty);c=Mix(c,Lit(s.street,.5+.62*band),.82*(1-Smooth(s.townAt-5,s.townAt+3,d+(grain-.5)*9)));}
  // Bare rock on the steep faces.
  double bare=steep+(Noise(wx,wy*Flat,8,83)-.5)*.5,limit=rock+snow>.5?.95:dry>.5?.84:1.5;
  if(bare>limit)
  {
   uint[] ramp=snow>.5?Cold:dry>.5?Sandstone:Grey;double v;
   if(dry>.5){double z=page+Noise(wx,wy,16,84)*7;v=Blocks(wx,page*1.5)*.62+.2+.07*Math.Sin(z*1.1)+(Noise(wx,wy,8,85)-.5)*.2;}else v=Blocks(wx,page);
   uint r=Pick(ramp,v*.6+light*.44+.06);c=Mix(c,r,(dry>.5?.8:1)*(.45+.55*Smooth(limit,limit+.22,bare)));
  }
  // Fields on a farmed hill follow the contours: ledges of crops with a dark bank below each.
  // Owner, 23 Dec 2026: "farmland on hills should not stretch, they should maintain the same aesthetic as farmland on flatter
  // ground": where the caller hands over the level land's own fields (FarmFields) they are laid over the hill as they are, hedges
  // and all, lit by the slope and left off the bare rock; the ledges below stay only for a caller that has none.
  if(s.farm&&s.field!=null){if(bare<=limit){uint q=s.field(x,y);if((q>>24)>0)c=Mix(c,Lit(q|0xff000000u,.78+.3*light),(q>>24)/255.0);}}
  else if(s.farm&&h>.1){double inX=x/27,inY=ly/30;if(inX*inX+inY*inY<.9+(grain-.5)*.2){double lv=h*5.2+.2*Noise(wx,wy*Flat,32,95),i=Math.Floor(lv),r=lv-i;int crop=(int)(Hash((int)i,(int)(Math.Floor((x+40+i*9)/30)),s.col[6]*13+s.row[6])*4);uint[] crops={C(190,170,78),C(120,150,60),C(146,134,72),C(164,168,76)};uint q=Lit(crops[crop],.6+.5*band);if(((int)Math.Floor(ly*.9+x*.15)&1)==0)q=Lit(q,.93);c=r<.16?Lit(q,.62):q;}}
  // A mine is dug into its hill (owner, 23 Dec 2026: improvements "paste" onto the land "rather than conform to it"; a prototype):
  // a ledge of trodden earth cut level where the works stand, the dark face of the cut above it, and a tip of pale spoil
  // spilling down the slope below. Whole tones, pixel by pixel; the height of the land is not touched.
  if(s.mine)
  {
   double mx=x-s.mineX,my=y-s.mineY,ax=Math.Abs(mx),rag=(Noise(wx,wy*Flat,3,131)-.5)*3;int gx=(int)Math.Floor(wx*Fine),gy2=(int)Math.Floor(wy*Fine);double luck=Hash(gx>>1,gy2>>1,133);/* stones two pixels across, not a speckle */
   if(my>-7+rag*.6&&my<=-1.5&&ax<13-(-my-1.5)*.9+rag)c=Lit(luck<.25?C(70,62,58):luck>.8?C(124,112,100):C(96,86,78),.8+.3*light);
   else if(my>-1.5&&my<3.2+rag*.4&&ax<15+rag)c=Lit(luck<.2?C(128,104,72):luck>.85?C(184,160,118):C(158,132,94),.86+.22*light);
   else{double tx=mx-5-my*.25,spread=4+(my-3)*.75;if(my>=3&&my<11.5+rag&&Math.Abs(tx)<spread+rag*.7)c=Lit(luck<.14?C(116,106,94):luck>.8?C(182,170,150):C(150,138,120),.84+.26*light);}
  }
  if(road&&s.road!=null){uint q=s.road(x,y);if((q>>24)>0)c=Mix(c,Lit(q|0xff000000u,.7+.36*light),(q>>24)/255.0);}
  if(s.wash!=0)c=Mix(c,s.wash|0xff000000u,.13);
  // At the foot the picture fades into the ground it rises from.
  double a=Math.Max(skirt,Smooth(.012,.15,h+(grain-.5)*.05));return (c&0xffffffu)|(uint)(a*255)<<24;
 }
 // The ring of a town's wall round its middle, with a round tower at every seventh of the way and a gate in front.
 static bool WallOver(Frame f,double x,double ly,out double up,out double side,out bool gate)
 {
  up=0;side=0;gate=false;double tx=x-f.sx[6]*.5,ty=ly-f.sy[6]*.5,d=Math.Sqrt(tx*tx+ty*ty),R=f.s.wallAt;if(d<R-4||d>R+4)return false;double a=Math.Atan2(ty,tx);
  for(int k=0;k<7;k++){double b=Math.PI/2+(k+.5)*Math.PI*2/7,ox=tx-Math.Cos(b)*R,oy=ty-Math.Sin(b)*R;double r=f.s.wall==2?2.7:1.5;if(ox*ox+oy*oy<r*r){up=f.s.wall==2?7.5:5.2;side=ox/r;return true;}}
  if(Math.Abs(d-R)>(f.s.wall==2?1.15:.8))return false;up=f.s.wall==2?4.6:3.4;side=Math.Cos(a)*.55;gate=ty>0&&Math.Abs(tx)<2.1;return true;
 }
 static uint WallColour(int wall,double x,int down,int above,double side,bool gate,int row)
 {
  int px=(int)Math.Floor(x*Fine);if(gate&&down>=3)return C(52,36,26);
  if(wall==1){uint w=(px&1)==0?C(142,102,62):C(112,78,46);return Lit(down==0?C(166,126,80):w,1-.28*side);}
  uint c=down==0?C(186,174,150):down==1?C(164,152,130):(row%4==0||(px+(row/4&1)*3)%6==0)?C(118,108,94):C(142,131,113);// courses of stone under a pale walk
  if(down==0&&((px>>1)&1)==0&&Math.Abs(side)<.36)c=C(112,104,92);// battlements, where the wall faces us
  return Lit(above==0?C(84,78,70):c,1-.26*side);
 }
 // The height, in design pixels, of the ground at a point of the tile (drawn-map units from its middle).
 public sealed class Ground{readonly Frame f;internal Ground(Site s){f=Build(s);}public float At(float x,float y){wrap=f.s.width>0?f.s.width*64:0;return (float)(Height(f,x,y*Flat)*Lift);}
  /* the summit, and the middle of a town built round it, in drawn-map units from the tile's middle */public float SummitX{get{return (float)f.sx[6];}}public float SummitY{get{return (float)(f.sy[6]/Flat);}}}
 public static Ground Survey(Site s){return new Ground(s);}
}
}
