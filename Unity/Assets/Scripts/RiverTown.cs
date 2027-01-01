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
 readonly Dictionary<int,List<LookPiece>> riverTownDrawn=new Dictionary<int,List<LookPiece>>();/* the houses of each town drawn so, for what is laid over a cart (TownOverCart) */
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
 // The town's own ground on a river tile (the owner's go-ahead to extend the prototype, 23 Dec 2026: "Yes, extend it"): trodden
 // streets between its houses, a timber quay where they come down to the water, a jetty or two, one bridge between the banks,
 // and, for a walled town, a wall round the houses that stops at the river. One picture for each river shape, age, size and
 // wall, painted once at two pixels to a design pixel in whole tones and laid under the houses.
 readonly Dictionary<long,Texture2D> riverTownGrounds=new Dictionary<long,Texture2D>();
 static uint Tone(uint c,float f){int r=Mathf.Min(255,(int)((c>>16&255)*f)),g=Mathf.Min(255,(int)((c>>8&255)*f)),b=Mathf.Min(255,(int)((c&255)*f));return 0xff000000u|(uint)r<<16|(uint)g<<8|(uint)b;}
 Texture2D RiverTownGround(Tile t,List<Vector3> sites,int used,string age,bool walls)
 {
  int mask=RiverMaskOf(t),variant=(t.x*7+t.y*3)%3;long key=(((long)mask<<2|(long)variant)*31+used)*8+(walls?4:0)+(age=="dawn"?0:age=="classic"?1:age=="medieval"?2:3);Texture2D tex;if(riverTownGrounds.TryGetValue(key,out tex)&&tex!=null)return tex;
  if(riverTownGrounds.Count>120){foreach(var old in riverTownGrounds.Values)if(old!=null)Destroy(old);riverTownGrounds.Clear();}
  int w,h;var d=PixelArt.RiverBanks(true,mask,variant,out w,out h);const int F=2;var cv=new PixelCanvas(w*F,h*F);
  Func<float,float,double> at=(x,y)=>{int ix=(int)x,iy=(int)y;return ix<0||iy<0||ix>=w||iy>=h?-1:d[iy*w+ix];};
  uint street=ReliefStreet(age),plank=0xff8a643eu,stone=age=="dawn"?0xff86603au:0xff9a968cu;
  var px=new float[used];var py=new float[used];float mx=0,my=0;for(int i=0;i<used;i++){px[i]=sites[i].x*w;py[i]=sites[i].y*h;mx+=px[i];my+=py[i];}mx/=used;my/=used;
  // Streets and the quay.
  for(int Y=0;Y<h*F;Y++)for(int X=0;X<w*F;X++)
  {
   float x=(X+.5f)/F,y=(Y+.5f)/F;double r=at(x,y);if(r<=0)continue;float near=99;for(int i=0;i<used;i++){float dx=x-px[i],dy=(y-py[i])*1.4f,q=Mathf.Sqrt(dx*dx+dy*dy);if(q<near)near=q;}
   float luck=(LookHash(X>>1,Y>>1,71)%100)/100f;
   if(r<=1.5&&near<8)cv.Set(X,Y,Tone(plank,(X/3&1)==0?1f:.84f));
   else if(near<4.6f+luck*1.8f)cv.Set(X,Y,Tone(street,luck<.16f?.86f:luck>.86f?1.1f:1f));
  }
  // One bridge: the shortest way between two houses on opposite banks.
  int ba=-1,bb=-1;float bl=26;for(int i=0;i<used;i++)for(int j=i+1;j<used;j++){float dx=px[j]-px[i],dy=py[j]-py[i],len=Mathf.Sqrt(dx*dx+dy*dy);if(len>=bl||len<6)continue;bool wet=false;for(int k=1;k<12&&!wet;k++)wet=at(px[i]+dx*k/12f,py[i]+dy*k/12f)==0;if(wet){bl=len;ba=i;bb=j;}}
  if(ba>=0)
  {
   float dx=px[bb]-px[ba],dy=py[bb]-py[ba],len=Mathf.Sqrt(dx*dx+dy*dy),t0=1,t1=0;for(int k=0;k<=60;k++){float u=k/60f;if(at(px[ba]+dx*u,py[ba]+dy*u)==0){if(u<t0)t0=u;if(u>t1)t1=u;}}
   t0=Mathf.Max(0,t0-2.2f/len);t1=Mathf.Min(1,t1+2.2f/len);float nx=-dy/len,ny=dx/len;
   for(int k=0;k<=(int)((t1-t0)*len*F*2);k++){float u=t0+k/(len*F*2f);for(int e=-3;e<=3;e++){float x=px[ba]+dx*u+nx*e*.5f,y=py[ba]+dy*u+ny*e*.5f;cv.Set((int)(x*F),(int)(y*F),Mathf.Abs(e)==3?0xff4a3420u:Tone(plank,((int)(u*len*1.5f)&1)==0?1.12f:.95f));}}
  }
  // Jetties from the houses nearest the water.
  int jetties=0;for(int i=1;i<used&&jetties<2;i++)
  {
   if(i==ba||i==bb||sites[i].z>5.2f)continue;float best=99,wx=0,wy=0;for(int yy=-8;yy<=8;yy++)for(int xx=-8;xx<=8;xx++){if(at(px[i]+xx,py[i]+yy)!=0)continue;float q=xx*xx+yy*yy;if(q<best){best=q;wx=px[i]+xx;wy=py[i]+yy;}}
   if(best>90)continue;float dx=wx-px[i],dy=wy-py[i],len=Mathf.Sqrt(dx*dx+dy*dy);if(len<1)continue;dx/=len;dy/=len;jetties++;
   for(int k=0;k<(int)(4.2f*F);k++){float x=wx-dx*1.2f+dx*k/F,y=wy-dy*1.2f+dy*k/F;for(int e=0;e<2;e++)cv.Set((int)(x*F)+(Mathf.Abs(dx)<.7f?e:0),(int)(y*F)+(Mathf.Abs(dx)<.7f?0:e),Tone(plank,(k&1)==0?1.1f:.9f));}
  }
  // The wall: a ring round the houses, standing a few pixels high, open where the river runs through.
  if(walls)
  {
   float rx=6,ry=5;for(int i=0;i<used;i++){rx=Mathf.Max(rx,Mathf.Abs(px[i]-mx)+6.5f);ry=Mathf.Max(ry,Mathf.Abs(py[i]-my)+5.5f);}rx=Mathf.Min(rx,w/2f-3);ry=Mathf.Min(ry,h/2f-3);
   for(int Y=0;Y<h*F;Y++)for(int X=0;X<w*F;X++)
   {
    float x=(X+.5f)/F,y=(Y+.5f)/F,ex=(x-mx)/rx,ey=(y-my)/ry,e=Mathf.Sqrt(ex*ex+ey*ey);if(Mathf.Abs(e-1)>.55f/Mathf.Min(rx,ry))continue;double r=at(x,y);if(r>=0&&r<1.6)continue;
    bool tower=((int)(Mathf.Atan2(ey,ex)*5.1f+40)&3)==0;int tall=tower?7:5;
    for(int up=0;up<=tall;up++)cv.Set(X,Y-up,up==0?Tone(stone,.5f):up==tall?Tone(stone,1.16f):Tone(stone,(X%5==0||up==2&&X%3==0)?.78f:.94f));
   }
  }
  tex=SoftTexture(cv);tex.filterMode=FilterMode.Point;riverTownGrounds[key]=tex;return tex;
 }
 bool DrawRiverTown(City c,Tile t,float sx,float gy,float s,Rect ground)
 {
  riverTownDrawn.Remove(c.id);if(!LookOnMap||!world.Hex||!ReliefOn)return false;string age="build-"+ReliefAge(c.owner)+"-";var first=LookArt(age+"0");if(first==null||LookArt(age+"1")==null||LookArt(age+"2")==null||LookArt(age+"3")==null)return false;
  var sites=RiverTownSites(t);if(sites.Count<3)return false;
  bool few=s<1.4f;float unit=(s<=.5f?18f:s<=.75f?17f:s<1.4f?15.6f:12.8f)/Mathf.Max(1,(first.width+LookArt(age+"1").width+LookArt(age+"2").width+LookArt(age+"3").width)/4f);
  int size=ReliefTownSize(c),put=0;riverHouses.Clear();
  {var under=RiverTownGround(t,sites,Mathf.Min(size,sites.Count),ReliefAge(c.owner),c.walls);if(under!=null)GUI.DrawTexture(ground,under);}
  for(int i=0;i<sites.Count&&put<size;i++)
  {
   var at=sites[i];int h=LookHash(t.x*32+i,t.y,57),kind=i==0?(c.pop<=3?5:c.pop<=7?6:7):c.pop>7&&put==3?6:c.pop>7&&put==7||c.pop>3&&put==4?5:put%5==2&&c.pop>3?4:h%4;
   var art=Dressed(age+HouseKind(c.owner,kind),c.owner);if(art==null)continue;put++;if(few&&put>4&&put%4==2)continue;
   // A large house needs room: by the water's edge it is a small one.
   float fit=i==0?Mathf.Clamp(at.z/8f,.7f,1f):kind>=4&&at.z<5?.8f:1f,w=art.width*unit*fit*(kind==7?1.08f:kind>=5?.92f:.94f+(h>>6)%3*.05f),high=w*art.height/art.width;
   float fx=sx+(at.x-.5f)*ground.width,fy=gy+(at.y-.5f)*ground.height;
   riverHouses.Add(new LookPiece{r=new Rect(fx-w*s/2,fy-high*s+w*s*.2f,w*s,high*s),tex=art,feet=fy});
  }
  if(riverHouses.Count==0)return false;riverHouses.Sort(LookByFeet);var keep=GUI.color;
  foreach(var p in riverHouses){GUI.color=new Color(0,0,0,.42f*keep.a);GUI.DrawTexture(new Rect(p.r.x+p.r.width*.06f,p.r.yMax-p.r.width*.44f,p.r.width*1.12f,p.r.width*.5f),IsoPicture(4,8,0));GUI.color=keep;DrawSharp(p.r,p.tex);}
  lookSprites+=riverHouses.Count;riverTownDrawn[c.id]=new List<LookPiece>(riverHouses);return true;
 }
}}
