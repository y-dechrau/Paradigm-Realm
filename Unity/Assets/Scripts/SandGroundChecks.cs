using System;
using System.Linq;
namespace ParadigmRealm {
// The desert sand's own checks (SandGround.cs), run from ContentChecks.
public static class SandGroundChecks {
 public static void Run(Action<bool,string> check)
 {
  Func<int,int,SandGround.Site> at=(c,r)=>new SandGround.Site{col=c,row=r,width=40,scale=2};
  var a=SandGround.Paint(at(4,6));var b=SandGround.Paint(at(5,6));int w=SandGround.Wide(at(4,6)),h=SandGround.Tallness(at(4,6)),same=0,other=0;
  for(int y=0;y<h;y++)for(int x=128;x<w;x++){uint p=a[y*w+x],q=b[y*w+x-128];if(p==0||q==0)continue;if(p==q)same++;else other++;}
  check(same>60&&other==0,"desert sand runs on across a tile's edge without a seam ("+same+" pixels alike, "+other+" not)");
  // Grains are laid by the screen's pixel, so a few may differ; the swells and ripples may not.
  int apart=0;for(int r=0;r<6;r++){var west=SandGround.Paint(at(0,r));var east=SandGround.Paint(at(40,r));for(int i=0;i<west.Length;i++)if(west[i]!=east[i])apart++;}
  check(apart*40<a.Length*6,"and where a round world meets itself ("+apart+" of "+a.Length*6+" pixels differ)");
  var edge=at(4,6);edge.room=Enumerable.Repeat(99f,FarmFields.RW*FarmFields.RH).ToArray();edge.ends=new bool[6];edge.ends[0]=true;var cut=SandGround.Paint(edge);check(Enumerable.Range(h/2-12,24).All(y=>cut[y*w+w-5]>>24<90)&&cut[h/2*w+10]>>24==255,"the swells are gone at a side that faces other land, and only there");
  var shore=at(4,6);shore.room=new float[FarmFields.RW*FarmFields.RH];check(SandGround.Paint(shore).All(p=>p==0),"no sand is painted on water or other land");
  check(a.Count(p=>p>>24==255)>w*h/2,"a desert tile is covered with sand");
 }
}
}
