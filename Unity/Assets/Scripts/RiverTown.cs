using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
public partial class RealmGame {
 // A town on a river follows its river (owner, 23 Dec 2026: objects "paste" onto the land "rather than conform to it"; a
 // prototype for the owner to judge). Until now the whole town picture was shrunk onto the tile's driest spot with a hamlet on
 // the far bank. Here the town is separate buildings, as a hill town is (the same `build-<age>-N` pictures), each standing on
 // dry ground of the tile's own river picture: the great house on the driest spot, the rest strung along both banks, nearest
 // the water and the middle first, never on the water. Drawing only; walls are not drawn yet.
 readonly Dictionary<long,List<Vector3>> riverTownSites=new Dictionary<long,List<Vector3>>();
 readonly List<LookPiece> riverHouses=new List<LookPiece>();
 // Places for buildings on a river tile, best first: x and y as shares of the tile picture (0..1), z the room to the water.
 List<Vector3> RiverTownSites(Tile t)
 {
  int mask=RiverMaskOf(t),variant=(t.x*7+t.y*3)%3;long key=(long)mask<<2|(long)variant;List<Vector3> sites;if(riverTownSites.TryGetValue(key,out sites))return sites;
  if(riverTownSites.Count>300)riverTownSites.Clear();sites=new List<Vector3>();int w,h;var d=PixelArt.RiverBanks(true,mask,variant,out w,out h);
  double dfx,dfy,room;PixelArt.DrySpot(true,mask,variant,out dfx,out dfy,out room);sites.Add(new Vector3((float)dfx,(float)dfy,(float)room));
  var cand=new List<Vector3>();
  for(int y=0;y<h;y++)for(int x=0;x<w;x++)
  {
   double r=d[y*w+x];if(r<3.4)continue;double cx=(x+.5-w/2.0)/w,cy=(y+.5-h/2.0)/h;
   // Near the water, near the middle, and a little by chance so the rows are not ruled.
   float score=(float)(-Math.Abs(r-4.6)*.9-Math.Sqrt(cx*cx+cy*cy)*13+(LookHash(x,y,mask&1023)%100)/100.0*1.6);cand.Add(new Vector3(x,y,score));
  }
  cand.Sort((a,b)=>b.z.CompareTo(a.z));
  foreach(var c in cand)
  {
   if(sites.Count>=22)break;float fx=(c.x+.5f)/w,fy=(c.y+.5f)/h;bool free=true;
   for(int i=0;i<sites.Count&&free;i++){float dx=(fx-sites[i].x)*w,dy=(fy-sites[i].y)*h*1.5f,need=i==0?10.5f:7.2f;if(dx*dx+dy*dy<need*need)free=false;}
   if(free)sites.Add(new Vector3(fx,fy,(float)d[(int)c.y*w+(int)c.x]));
  }
  riverTownSites[key]=sites;return sites;
 }
 bool DrawRiverTown(City c,Tile t,float sx,float gy,float s,Rect ground)
 {
  if(!LookOnMap||!world.Hex||!ReliefOn)return false;string age="build-"+ReliefAge(c.owner)+"-";var first=LookArt(age+"0");if(first==null||LookArt(age+"1")==null||LookArt(age+"2")==null||LookArt(age+"3")==null)return false;
  var sites=RiverTownSites(t);if(sites.Count<3)return false;
  bool few=s<1.4f;float unit=(s<=.5f?18f:s<=.75f?17f:s<1.4f?15.6f:12.8f)/Mathf.Max(1,(first.width+LookArt(age+"1").width+LookArt(age+"2").width+LookArt(age+"3").width)/4f);
  int size=ReliefTownSize(c),put=0;riverHouses.Clear();
  for(int i=0;i<sites.Count&&put<size;i++)
  {
   var at=sites[i];int h=LookHash(t.x*32+i,t.y,57),kind=i==0?(c.pop<=3?5:c.pop<=7?6:7):c.pop>7&&put==3?6:c.pop>7&&put==7||c.pop>3&&put==4?5:put%5==2&&c.pop>3?4:h%4;
   var art=LookArt(age+kind);if(art==null)continue;put++;if(few&&put>4&&put%4==2)continue;
   // A large house needs room: by the water's edge it is a small one.
   float fit=i==0?Mathf.Clamp(at.z/8f,.7f,1f):kind>=4&&at.z<5?.8f:1f,w=art.width*unit*fit*(kind==7?1.08f:kind>=5?.92f:.94f+(h>>6)%3*.05f),high=w*art.height/art.width;
   float fx=sx+(at.x-.5f)*ground.width,fy=gy+(at.y-.5f)*ground.height;
   riverHouses.Add(new LookPiece{r=new Rect(fx-w*s/2,fy-high*s+w*s*.2f,w*s,high*s),tex=art,feet=fy});
  }
  if(riverHouses.Count==0)return false;riverHouses.Sort(LookByFeet);var keep=GUI.color;
  foreach(var p in riverHouses){GUI.color=new Color(0,0,0,.42f*keep.a);GUI.DrawTexture(new Rect(p.r.x+p.r.width*.06f,p.r.yMax-p.r.width*.44f,p.r.width*1.12f,p.r.width*.5f),IsoPicture(4,8,0));GUI.color=keep;DrawSharp(p.r,p.tex);}
  lookSprites+=riverHouses.Count;return true;
 }
}}
