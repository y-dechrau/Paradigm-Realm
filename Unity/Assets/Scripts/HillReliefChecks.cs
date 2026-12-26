using System;
using System.Linq;
namespace ParadigmRealm
{
// The land of hills (HillRelief.cs; owner, 17 Dec 2026): two hill tiles side by side must work out the same height along the side
// they share, or a seam or step would show; a town, wall, farm or road must not change the height anywhere; and a hill runs out to
// level ground at its foot.
public static class HillReliefChecks
{
 static HillRelief.Site SiteOf(World w,Tile t)
 {
  var s=new HillRelief.Site{width=w.Sphere?w.Width:0};
  for(int k=0;k<7;k++){var n=k==6?t:w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);if(n==null)continue;s.what[k]=n.terrain==2?HillRelief.Hill:HillRelief.None;if(k<6&&(n.terrain==5||n.terrain==17))s.peak|=1<<k;/* as the map says it (HillReliefMap.cs) */s.col[k]=n.x;s.row[k]=n.y;s.cover[k]=0xff62903cu;s.kind[k]=(n.x/3+n.y/3)&3;if(PixelArt.IsWater(n.terrain))s.wet|=1<<k;}
  return s;
 }
 public static void Run(Action<bool,string> check)
 {
  var w=World.New(331,"Relief",0,1,1,0,2,2,3,hex:true,natives:false);int[] ex={64,32,-32,-64,-32,32},ey={0,30,30,0,-30,-30};double worst=0,foot=0;int points=0,off=0,pairs=0,alone=0;string where="";
  foreach(var t in w.tiles.Where(t=>t.terrain==2))
  {
   var s=SiteOf(w,t);var g=HillRelief.Survey(s);
   for(int k=0;k<3;k++){if(s.what[k]!=HillRelief.Hill)continue;var n=w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);var sn=SiteOf(w,n);var h=HillRelief.Survey(sn);pairs++;
    for(int i=-3;i<=3;i++){float len=(float)Math.Sqrt(ex[k]*ex[k]+ey[k]*1.6*ey[k]*1.6),px=-ey[k]*1.6f/len,py=ex[k]/len/1.6f,x=ex[k]/2f+px*i*5,y=ey[k]/2f+py*i*5;double gap=Math.Abs(g.At(x,y)-h.At(x-ex[k],y-ey[k]));points++;if(gap>.75)off++;if(gap>worst){worst=gap;where=t.x+","+t.y+" side "+k;}}}
   if(Enumerable.Range(0,6).All(k=>s.what[k]==HillRelief.None)){alone++;for(int a=0;a<12;a++)foot=Math.Max(foot,g.At((float)(52*Math.Cos(a*.5236)),(float)(52/1.6*Math.Sin(a*.5236))));}
  }
  // Two hills on the south side of one mountain, and one beside only one of them.
  {
   int beside=0;double high=-99;foreach(var m in w.tiles.Where(m=>m.terrain==5))foreach(int k in new[]{1,2}){var n=w.Step(m.x,m.y,World.HexDi[k],World.HexDj[k]);if(n==null||n.terrain!=2)continue;beside++;var g=HillRelief.Survey(SiteOf(w,n));
     for(float y=-30;y<6;y+=2)for(float x=-22;x<=22;x+=4){float h=g.At(x-ex[k],y);if(h>1.5f)high=Math.Max(high,h-y-ey[k]);}}
   check(beside>0&&high<=-13,"no hill in front of a mountain comes up over the mountain's foot ("+beside+" looked at, nearest "+(-high).ToString("0.0")+" below its middle)");
  }
  UnityEngine.Debug.Log("PROBE relief joins: "+off+" of "+points+" points over .75, worst "+worst.ToString("0.00")+" at "+where+", "+pairs+" pairs");
  check(pairs>20&&off*200<points&&worst<6,"hills side by side share one height along their border ("+off+" of "+points+" points differ by over three quarters of a pixel, worst gap "+worst.ToString("0.00")+" pixels at "+where+", "+pairs+" pairs)");
  check(alone==0||foot<.01,"a hill on its own runs out to level ground ("+alone+" looked at, "+foot.ToString("0.00")+")");
  var hill=w.tiles.First(t=>t.terrain==2);var bare=SiteOf(w,hill);var town=SiteOf(w,hill);town.wall=2;town.wallAt=21;town.townAt=24;town.street=0xff9a8a6eu;var farmed=SiteOf(w,hill);farmed.farm=true;
  var a1=HillRelief.Survey(bare);var a2=HillRelief.Survey(town);bool same=true;for(int y=-24;y<=24;y+=3)for(int x=-32;x<=32;x+=4)if(a1.At(x,y)!=a2.At(x,y))same=false;check(same,"a town and its wall leave the hill exactly as it was");
  var p=HillRelief.Paint(bare);var q=HillRelief.Paint(farmed);bool shape=true;for(int i=0;i<p.Length;i++)if((p[i]>>24)!=(q[i]>>24)){shape=false;break;}check(shape,"farming a hill changes its colours, not its shape");
 }
}
}
