using System;
using System.Linq;
namespace ParadigmRealm {
// The fields' own checks (FarmFields.cs), run from ContentChecks.
public static class FarmFieldsChecks {
 public static void Run(Action<bool,string> check)
 {
  Func<int,int,int,FarmFields.Site> all=(c,r,w)=>new FarmFields.Site{col=c,row=r,width=w,scale=2,farm=Enumerable.Repeat(true,7).ToArray()};
  // Two neighbours paint the same pixels where their pictures overlap: a tile is 64 x 2 = 128 pixels wide, a picture 132.
  var a=FarmFields.Paint(all(4,6,40));var b=FarmFields.Paint(all(5,6,40));int w=FarmFields.Wide(all(4,6,40)),h=FarmFields.Tallness(all(4,6,40)),same=0,other=0;
  for(int y=0;y<h;y++)for(int x=128;x<w;x++){uint p=a[y*w+x],q=b[y*w+x-128];if(p==0||q==0)continue;if(p==q)same++;else other++;}
  check(same>60&&other==0,"fields run on across a tile's edge without a seam ("+same+" pixels alike, "+other+" not)");
  var west=FarmFields.Paint(all(0,6,40));var east=FarmFields.Paint(all(40,6,40));int apart=0;for(int i=0;i<west.Length;i++)if(west[i]!=east[i])apart++;check(apart*500<west.Length,"and where a round world meets itself ("+apart+" pixels differ)");
  var none=all(4,6,40);none.farm=new bool[7];check(FarmFields.Paint(none).All(p=>p==0),"nothing is painted where nothing is farmed");
  var shore=all(4,6,40);shore.room=new float[FarmFields.RW*FarmFields.RH];check(FarmFields.Paint(shore).All(p=>p==0),"no field lies on water");
  check(a.Distinct().Count()>40&&a.Count(p=>p>>24==255)>w*h/2,"a farmed tile is covered with fields");
 }
}
}
