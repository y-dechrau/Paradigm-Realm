using System;
using System.Linq;
namespace ParadigmRealm {
// The fields' own checks (FarmFields.cs), run from ContentChecks.
public static class FarmFieldsChecks {
 // Owner, 29 Dec 2026: "Smooth it". The city screen's shade: a city's own tiles are clear and far land is dark, in one piece, and its edge is a
 // curve: from one row of pixels to the next it moves a few pixels, where the hexagons' edge jumped half a tile.
 static void CityShade(Action<bool,string> check)
 {
  foreach(double scale in new[]{.5,1,2.4})
  {
   int wide=(int)(620*scale),high=(int)(400*scale);var a=new BorderGround.Area{col=9,row=12,width=60,di=-12,dj=-10,cols=25,rows=21,scale=scale,left=-wide/2,top=-high/2,wide=wide,high=high,bright=new bool[25*21]};
   for(int j=0;j<21;j++)for(int i=0;i<25;i++){int di=i-12,dj=j-10;a.bright[j*25+i]=Math.Max(Math.Max(Math.Abs(di),Math.Abs(dj)),Math.Abs(di+dj))<=3;}
   var o=BorderGround.Shade(a);bool right=true,whole=true;int jump=0,last=-1;
   for(int dj=-5;dj<=5;dj++)for(int di=-6;di<=6;di++){int d=Math.Max(Math.Max(Math.Abs(di),Math.Abs(dj)),Math.Abs(di+dj)),x=(int)((di+dj*.5)*64*scale)-a.left,y=(int)(dj*30*scale)-a.top;if(d==4||x<0||y<0||x>=wide||y>=high)continue;if(o[y*wide+x]!=(d<=3?0:255))right=false;}
   for(int y=0;y<high;y++){int turns=0,first=-1;for(int x=1;x<wide;x++)if(o[y*wide+x]<128!=o[y*wide+x-1]<128){turns++;if(first<0)first=x;}double up=Math.Abs((y+a.top)/scale);if(up<70&&turns!=2||up>150&&turns!=0)whole=false;/* between, the wavering edge itself may cross a row again */if(first>=0&&up<70){if(last>=0)jump=Math.Max(jump,Math.Abs(first-last));last=first;}}
   check(right,"the city screen shades far land and not the city's own (zoom "+scale+")");check(whole,"the bright land is one piece (zoom "+scale+")");check(jump<=5,"the bright land ends in a curve, not in tiles (zoom "+scale+", "+jump+" pixels)");
  }
 }
 public static void Run(Action<bool,string> check)
 {
  CityShade(check);
  Func<int,int,int,FarmFields.Site> all=(tc,tr,round)=>new FarmFields.Site{col=tc,row=tr,width=round,scale=2,farm=Enumerable.Repeat(true,7).ToArray()};
  // Two neighbours paint the same pixels where their pictures overlap: a tile is 64 x 2 = 128 pixels wide, a picture 132.
  var a=FarmFields.Paint(all(4,6,40));var b=FarmFields.Paint(all(5,6,40));int w=FarmFields.Wide(all(4,6,40)),h=FarmFields.Tallness(all(4,6,40)),same=0,other=0;
  for(int y=0;y<h;y++)for(int x=128;x<w;x++){uint p=a[y*w+x],q=b[y*w+x-128];if(p==0||q==0)continue;if(p==q)same++;else other++;}
  check(same>60&&other==0,"fields run on across a tile's edge without a seam ("+same+" pixels alike, "+other+" not)");
  // And across the slanting sides, where a hedgerow tree and its shadow may stand on the edge: the tiles below are 64 across and 60 down.
  var below=FarmFields.Paint(all(4,7,40));var left=FarmFields.Paint(all(3,7,40));int slantSame=0,slantOther=0;
  for(int y=60;y<h;y++)for(int x=0;x<w;x++){uint p=a[y*w+x];if(p==0)continue;if(x>=64){uint q=below[(y-60)*w+x-64];if(q!=0){if(p==q)slantSame++;else slantOther++;}}if(x<w-64){uint q=left[(y-60)*w+x+64];if(q!=0){if(p==q)slantSame++;else slantOther++;}}}
  check(slantSame>200&&slantOther==0,"and across its slanting sides ("+slantSame+" pixels alike, "+slantOther+" not)");
  check(a.Count(p=>p==0xff162424u)>60,"hedges and trees carry the painted trees' own dark line");
  // 20 Dec 2026, night: tones come from short ramps and are dithered, never blended, as the painted trees and ground are.
  {int tones=a.Where(p=>(p>>24)==255).Distinct().Count();check(tones<=90,"a field picture is made of a short list of tones, not blends ("+tones+")");}
  // The same where only some tiles are farmed and roads run through others (trees keep off a road's hedges): where two pictures overlap, painted and clear pixels alike agree.
  int[] e0={1,0,-1,-1,-1,0},e1={1,1,0,-1,0,1},er={0,1,1,0,-1,-1};
  Func<int,int,FarmFields.Site> some=(tc,tr)=>{var s=all(tc,tr,0);for(int i=0;i<7;i++){int cc=i<6?tc+((tr&1)!=0?e1[i]:e0[i]):tc,rr=i<6?tr+er[i]:tr;s.farm[i]=(cc*3+rr*5)%4!=0;s.road[i]=(cc+rr*2)%3==0;}return s;};
  Func<int,int,bool> inside=(px,py)=>Math.Abs((py+.5)/2-21)+Math.Abs((px+.5)/2-33)*10/32<=21;int mixSame=0,mixOther=0;
  for(int r=2;r<8;r++)for(int c=2;c<8;c++){var here=FarmFields.Paint(some(c,r));var next=FarmFields.Paint(some(c+1,r));var under=FarmFields.Paint(some(c+((r&1)!=0?1:0),r+1));
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){if(!inside(x,y))continue;if(x>=128&&inside(x-128,y)){if(here[y*w+x]==next[y*w+x-128])mixSame++;else mixOther++;}if(x>=64&&y>=60&&inside(x-64,y-60)){if(here[y*w+x]==under[(y-60)*w+x-64])mixSame++;else mixOther++;}}}
  check(mixSame>4000&&mixOther==0,"and where farmland ends or a road runs through ("+mixSame+" pixels alike, "+mixOther+" not)");
  var west=FarmFields.Paint(all(0,6,40));var east=FarmFields.Paint(all(40,6,40));int apart=0;for(int i=0;i<west.Length;i++)if(west[i]!=east[i])apart++;check(apart*500<west.Length,"and where a round world meets itself ("+apart+" pixels differ)");
  var none=all(4,6,40);none.farm=new bool[7];check(FarmFields.Paint(none).All(p=>p==0),"nothing is painted where nothing is farmed");
  var shore=all(4,6,40);shore.room=new float[FarmFields.RW*FarmFields.RH];check(FarmFields.Paint(shore).All(p=>p==0),"no field lies on water");
  check(a.Distinct().Count()>12&&a.Count(p=>p>>24==255)>w*h/2,"a farmed tile is covered with fields");
  // At every zoom the fields lie on every pixel the ground is painted on (29 Dec 2026: it showed through in dots where tiles meet), and in
  // the same whole tones: no zoom blends them. Nor do they lie over the end of a neighbour's road.
  var whole=new System.Collections.Generic.HashSet<uint>();for(int c=2;c<9;c++)for(int r=3;r<9;r++)foreach(double size in new[]{1.5,2,4}){var f=all(c,r,40);f.scale=size;foreach(uint p in FarmFields.Paint(f))whole.Add(p);}
  check(whole.Count<160,"the fields are painted in whole tones, never blends ("+whole.Count+" colours)");
  foreach(double zoom in new[]{.75,1,1.413,2.016,3.14}){var f=all(4,6,40);f.scale=zoom;var fp=FarmFields.Paint(f);var gp=SandGround.Paint(new SandGround.Site{kind=1,col=4,row=6,width=40,scale=zoom});int bare=0,mixed=0;for(int i=0;i<fp.Length;i++){if(gp[i]!=0&&fp[i]==0)bare++;if(!whole.Contains(fp[i]))mixed++;}
   check(fp.Length==gp.Length&&bare==0,"no ground shows through the fields at zoom "+zoom+" ("+bare+" pixels)");check(mixed*200<fp.Length,"and they are in whole tones there ("+mixed+" pixels are not)");
   f=all(4,6,40);f.scale=zoom;f.road=Enumerable.Repeat(true,7).ToArray();fp=FarmFields.Paint(f);int over=0;for(int i=0;i<fp.Length;i++)if(fp[i]!=0&&gp[i]==0)over++;check(over==0,"nor do they cover a neighbour's road at zoom "+zoom+" ("+over+" pixels)");}
  RiverShapesTogether(check);
  // A tile keeps the colours of the world it was asked for in, whichever world is on screen by the time it is painted.
  int shown=PixelArt.Skin;try{
   Func<int,uint[][]> tiles=now=>{PixelArt.Skin=now;return new[]{LandGround.Paint(new SandGround.Site{kind=1,skin=1,col=4,row=6,width=40,scale=2}),SandGround.Paint(new SandGround.Site{skin=1,col=4,row=6,width=40,scale=2}),SeaGround.Paint(new SeaGround.Site{skin=1,col=4,row=6,width=40,scale=2,land=Enumerable.Repeat(4,SeaGround.Count).ToArray()})};};
   var one=tiles(1);var two=tiles(2);for(int k=0;k<3;k++)check(one[k].Any(p=>p!=0)&&one[k].SequenceEqual(two[k]),"a tile keeps its own world's colours when the world on screen changes ("+k+")");
  }finally{PixelArt.Skin=shown;}
 }
 // The ground's painters ask for river shapes on several threads at once (26 Dec 2026: the shared list of shapes was damaged by it). Eight
 // threads here ask for the same six hundred new shapes in step; every one must be given, and be the one shape the map keeps.
 static void RiverShapesTogether(Action<bool,string> check)
 {
  const int Threads=8,Shapes=600;int from=shapeRound++*Shapes;/* new shapes at every run, or a second run would only read the list (ChatGPT's review) */var got=new PixelCanvas[Threads][];var bad=new Exception[Threads];int ready=0;var all=new System.Threading.Thread[Threads];
  for(int t=0;t<Threads;t++){int me=t;got[me]=new PixelCanvas[Shapes];all[me]=new System.Threading.Thread(()=>{try{System.Threading.Interlocked.Increment(ref ready);while(System.Threading.Volatile.Read(ref ready)<Threads)System.Threading.Thread.SpinWait(20);for(int i=0;i<Shapes;i++)got[me][i]=PixelArt.RiverShape(true,ShapeOf(from+i),i%3);}catch(Exception e){bad[me]=e;}});all[me].IsBackground=true;all[me].Start();}
  bool done=true;var clock=System.Diagnostics.Stopwatch.StartNew();foreach(var thread in all)done&=thread.Join((int)Math.Max(1,20000-clock.ElapsedMilliseconds));var first=bad.FirstOrDefault(e=>e!=null);int lost=0,wrong=0;
  if(done&&first==null)for(int i=0;i<Shapes;i++){var kept=PixelArt.RiverShape(true,ShapeOf(from+i),i%3);if(kept==null||kept.p.All(p=>p==0))lost++;for(int t=0;t<Threads;t++)if(!ReferenceEquals(got[t][i],kept))wrong++;}
  check(done&&first==null&&lost==0&&wrong==0,"rivers' shapes can be asked for on several threads at once ("+(first!=null?first.Message:!done?"a thread never finished":lost+" lost, "+wrong+" not the one kept")+")");
 }
 static int shapeRound;static int ShapeOf(int i){int down=i%6;return 63|(down+1)<<PixelArt.RiverDownShift|i*2655%4096<<PixelArt.RiverWidthShift;}
}
}
