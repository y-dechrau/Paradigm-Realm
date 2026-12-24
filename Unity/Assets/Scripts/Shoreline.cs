using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
public partial class RealmGame {
 // Where the shore really is (owner, 23 Dec 2026: objects "paste" onto the land "rather than conform to it"; "Build the
 // shoreline"). The sea is painted to a wandering line that is not the tiles' edges (SeaGround.Whose), and until now nothing
 // else could ask where it runs: a pier aimed at a tile's edge missed the water. ShoreNear answers from the same rule the sea
 // is painted by, from the land the player knows: the nearest place on the shore to a tile's middle and the way out to sea
 // there. Kept per tile until what is known round it changes.
 sealed class ShoreSpot{public long known;public bool found;public Vector2 at,out_;public float room;}
 readonly Dictionary<int,ShoreSpot> shoreSpots=new Dictionary<int,ShoreSpot>();
 // at: design pixels from the tile's middle to the waterline; seaward: a unit step out to sea; room: open water along that way.
 bool ShoreNear(Tile source,out Vector2 at,out Vector2 seaward,out float room)
 {
  at=seaward=Vector2.zero;room=0;int cell=source.y*world.Width+source.x;SeaShown e;if(!seas.TryGetValue(cell,out e)||e.land==null)return false;
  ShoreSpot hit;if(!shoreSpots.TryGetValue(cell,out hit)||hit.known!=e.known)
  {
   if(shoreSpots.Count>600)shoreSpots.Clear();hit=new ShoreSpot{known=e.known};shoreSpots[cell]=hit;
   var s=new SeaGround.Site{col=source.x,row=source.y,width=world.Sphere?world.Width:0,land=e.land,scale=1};float best=1e9f;
   if(!SeaGround.IsSea(s,0,0))for(int k=0;k<32;k++)
   {
    float a=k*Mathf.PI/16,dx=Mathf.Cos(a),dy=Mathf.Sin(a)*.62f/* the map is seen at a slant */,len=Mathf.Sqrt(dx*dx+dy*dy);dx/=len;dy/=len;
    for(float r=6;r<=46;r+=.75f)
    {
     if(!SeaGround.IsSea(s,dx*r,dy*r))continue;
     // Open water for a pier: the next stretch along the same way must be water too.
     float open=0;while(open<16&&SeaGround.IsSea(s,dx*(r+open+1),dy*(r+open+1)))open++;
     // The nearest shore wins, a little in favour of one in front of the town (down the page), where it is seen.
     float score=r-dy*7-open*.7f-(open>=9?0:(9-open)*3);if(open>=5&&score<best){best=score;hit.found=true;hit.at=new Vector2(dx*r,dy*r);hit.out_=new Vector2(dx,dy);hit.room=open;}
     break;
    }
   }
  }
  at=hit.at;seaward=hit.out_;room=hit.room;return hit.found;
 }
 // A town beside the sea or a lake has a pier at its real waterline: planks on posts from the beach out over the water, and a
 // boat tied up at its end. Drawing only.
 // A town by the water keeps to its land: where the shore runs closer to the tile's middle than the town's picture reaches,
 // the picture is moved back from it and, if that is not enough, drawn a little smaller, so no street lies on the sea.
 Rect ShoreTownRect(City c,Tile source,Rect r,float s)
 {
  Vector2 at,sea;float room;if(!LookOnMap||!world.Hex||!ShoreNear(source,out at,out sea,out room))return r;
  float reach=Mathf.Lerp(r.width*.41f,r.height*.6f,Mathf.Abs(sea.y))/s,shore=at.magnitude,over=reach+3-shore;if(over<=0)return r;
  float move=Mathf.Min(over,9),small=Mathf.Clamp01((over-move)/reach)*.9f;var mid=r.center-sea*move*s;float w=r.width*(1-Mathf.Min(.34f,small)),h=r.height*(1-Mathf.Min(.34f,small));
  return new Rect(mid.x-w/2,mid.y-h/2+(r.height-h)*.25f,w,h);
 }
 Texture2D townPier,townBoat;
 void DrawTownPier(City c,Tile source,float sx,float gy,float s)
 {
  if(!LookOnMap||!world.Hex)return;Vector2 at,sea;float room;if(!ShoreNear(source,out at,out sea,out room))return;
  if(townPier==null)
  {
   var cv=new PixelCanvas(48,10);for(int y=1;y<9;y++)for(int x=0;x<48;x++)cv.Set(x,y,y==1||y==8?0xff4a3420u:Tone(0xff94703eu,(x/3&1)==0?1.12f:.9f));
   for(int x=4;x<48;x+=9)for(int e=0;e<2;e++){cv.Set(x+e,0,0xff332210u);cv.Set(x+e,9,0xff332210u);}townPier=SoftTexture(cv);townPier.filterMode=FilterMode.Point;
   var b=new PixelCanvas(18,8);for(int y=0;y<8;y++)for(int x=0;x<18;x++){int inset=y<2?0:y<5?y-1:y;if(x<inset||x>=18-inset||y>6)continue;b.Set(x,y,y==0?0xff5a3a1eu:y<3?0xff7a5230u:0xff4a2e18u);}
   for(int x=3;x<15;x++)b.Set(x,1,0xffa88a5cu);townBoat=SoftTexture(b);townBoat.filterMode=FilterMode.Point;
  }
  float reach=Mathf.Min(13,room-1),back=4;var from=new Vector2(sx+(at.x-sea.x*back)*s,gy+(at.y-sea.y*back)*s);var keepInk=GUI.color;
  // Laid plank by plank along its way (no turned picture: a turned one lost its place under the map's own scaling).
  int planks=Mathf.CeilToInt((reach+back)/1.1f);float wide=3.4f*s;var across=new Vector2(-sea.y,sea.x);
  for(int k=0;k<planks;k++){var p=from+sea*(k*1.1f*s);bool post=k%5==2;if(post)for(int e=-1;e<=1;e+=2)Fill(new Rect(p.x+across.x*e*wide*.62f-.7f*s,p.y+across.y*e*wide*.62f-.7f*s+.6f*s,1.4f*s,1.9f*s),new Color(.2f,.13f,.07f));Fill(new Rect(p.x-wide/2,p.y-wide*.36f,wide,wide*.72f),(k&1)==0?new Color(.64f,.48f,.28f):new Color(.52f,.38f,.21f));}GUI.color=keepInk;
  // The boat lies beside the pier's end, level on the water whichever way the pier runs.
  var end=new Vector2(sx+(at.x+sea.x*(reach-1))*s,gy+(at.y+sea.y*(reach-1))*s);float side=sea.x>=0?-1:1;GUI.DrawTexture(new Rect(end.x-3.5f*s+side*(2.5f+Mathf.Abs(sea.y)*4f)*s,end.y-1.2f*s+Mathf.Abs(sea.x)*2.6f*s,7.5f*s,3.3f*s),townBoat);
 }
}}
