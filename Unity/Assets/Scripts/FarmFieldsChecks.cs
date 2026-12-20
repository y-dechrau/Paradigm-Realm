using System;
using System.Linq;
namespace ParadigmRealm {
// The fields' own checks (FarmFields.cs), run from ContentChecks.
public static class FarmFieldsChecks {
 public static void Run(Action<bool,string> check)
 {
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
 }
}
}
