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
 // The jetty of a town (owner, 27 Dec 2026: "the artwork is very blocky rather than matching the same style of each city era"):
 // one picture for each age of town, with that age's boat afloat beside it (pictures Look/pier-<age> and pierboat-<age>). The
 // pictures run from the lower left up to the right at the slant of the towns' streets; mirrored, and with the land at either
 // end, they serve four ways out to sea. Until then planks were laid as plain rectangles, the same in every age.
 sealed class PierSpot{public long known;public bool found,mirror,behind;public Vector2 corner/* of the picture, from the tile's middle */,boat;/* the boat's middle at the water */}
 readonly Dictionary<int,PierSpot> pierSpots=new Dictionary<int,PierSpot>();
 internal const float PierWide=22f;const float PierHigh=PierWide*.9f;
 // The two ends of the deck where they meet the ground or the water, as shares of the picture.
 static readonly Vector2 PierNear=new Vector2(.17f,.80f),PierFar=new Vector2(.90f,.42f);
 PierSpot PierPlace(City c,Tile source)
 {
  int cell=source.y*world.Width+source.x;SeaShown e;if(!seas.TryGetValue(cell,out e)||e.land==null)return null;
  PierSpot hit;if(pierSpots.TryGetValue(cell,out hit)&&hit.known==e.known)return hit.found?hit:null;
  if(pierSpots.Count>600)pierSpots.Clear();hit=new PierSpot{known=e.known};pierSpots[cell]=hit;
  var s=new SeaGround.Site{col=source.x,row=source.y,width=world.Sphere?world.Width:0,land=e.land,scale=1};if(SeaGround.IsSea(s,0,0))return null;float best=0;
  Vector2 deck=new Vector2((PierFar.x-PierNear.x)*PierWide,(PierFar.y-PierNear.y)*PierHigh);
  for(int k=0;k<32;k++)
  {
   float a=k*Mathf.PI/16,dx=Mathf.Cos(a),dy=Mathf.Sin(a)*.62f,len=Mathf.Sqrt(dx*dx+dy*dy);dx/=len;dy/=len;float r=6;while(r<=46&&!SeaGround.IsSea(s,dx*r,dy*r))r+=.75f;if(r>46)continue;var shore=new Vector2(dx*r,dy*r);
   for(int way=0;way<4;way++)
   {
    bool mirror=(way&1)!=0,back=(way&2)!=0;var run=new Vector2(mirror?-deck.x:deck.x,deck.y);if(back)run=-run;// from the land out to sea
    var land=shore-run.normalized*3.5f;int wet=0;for(int n=1;n<=5;n++)if(SeaGround.IsSea(s,land.x+run.x*(.2f+n*.17f),land.y+run.y*(.2f+n*.17f)))wet++;
    if(wet<4||SeaGround.IsSea(s,land.x-run.normalized.x*2,land.y-run.normalized.y*2))continue;
    // The boat lies beside the jetty, before it or behind it, wherever there is water all round it.
    Vector2 side=new Vector2(-run.y,run.x).normalized;bool berth=false;Vector2 at=Vector2.zero;
    for(int n=0;n<6&&!berth;n++){float e2=(n&1)==0?1:-1;var off=side*e2;if(off.y<0==((n&1)==0))off=-off;/* before it first */float along=n<2?.62f:n<4?.8f:.95f;at=land+run*along+new Vector2(off.x*8.5f,off.y*7.5f);berth=true;for(int p=0;p<8&&berth;p++)berth=SeaGround.IsSea(s,at.x+Mathf.Cos(p*Mathf.PI/4)*5.5f,at.y+Mathf.Sin(p*Mathf.PI/4)*3f);}
    float score=60-r+wet*4+dy*8+(berth?14:0)+Vector2.Dot(run.normalized,new Vector2(dx,dy))*8;if(score<=best)continue;
    best=score;hit.found=true;hit.mirror=mirror;hit.boat=berth?at:new Vector2(float.NaN,0);hit.behind=land.y<-3;
    // The land end is the near end of the picture unless the jetty runs back down the page.
    var end=back?PierFar:PierNear;hit.corner=land-new Vector2((mirror?1-end.x:end.x)*PierWide,end.y*PierHigh);
   }
  }
  return hit.found?hit:null;
 }
 string PierAge(int owner){string age=LookAgeName(owner);return age==""?"medieval":age.TrimEnd('-');}
 // behind: the town is about to be drawn, so only a jetty on the far shore of its tile goes in now; the rest follow the town.
 void DrawTownPier(City c,Tile source,float sx,float gy,float s,bool behind)
 {
  if(!LookOnMap||!world.Hex)return;var spot=PierPlace(c,source);if(spot==null||spot.behind!=behind)return;
  string age=PierAge(c.owner);var pier=LookArt("pier-"+age);if(pier==null)return;var art=LookArt("pierboat-"+age);
  bool berth=!float.IsNaN(spot.boat.x)&&art!=null;float foot=(spot.corner.y+PierHigh)*s;var box=new Rect(sx+spot.corner.x*s,gy+spot.corner.y*s,PierWide*s,PierWide*s*pier.height/pier.width);box.y+=PierHigh*s-box.height;
  bool boatFirst=berth&&spot.boat.y<spot.corner.y+PierHigh*.61f;if(boatFirst)DrawPierBoat(art,spot,sx,gy-(art.height<26?3.5f*s:0)/* a small boat would be hidden behind the deck */,s,pier.width,c.id);
  DrawPierPicture(pier,box,spot.mirror);if(berth&&!boatFirst)DrawPierBoat(art,spot,sx,gy,s,pier.width,c.id);
 }
 void DrawPierPicture(Texture2D pier,Rect box,bool mirror)
 {
  Texture2D own=pier;if(mirror&&!pierMirrored.TryGetValue(pier,out own)||own==null){var px=ReadArtPixels(pier);var cv=new PixelCanvas(pier.width,pier.height);for(int y=0;y<cv.h;y++)for(int x=0;x<cv.w;x++)cv.p[y*cv.w+x]=px[y*cv.w+cv.w-1-x];own=PixelTexture(cv);themeTextures.Add(own);pierMirrored[pier]=own;}
  DrawSharp(box,own);
 }
 readonly Dictionary<Texture2D,Texture2D> pierMirrored=new Dictionary<Texture2D,Texture2D>();
 void DrawPierBoat(Texture2D art,PierSpot spot,float sx,float gy,float s,int pierPixels,int id)
 {
  var a=Afloat(art,3,false);if(a==null)return;float w=art.width*PierWide/pierPixels*s,h=w*art.height/art.width;float mid=spot.mirror?1-a.midX:a.midX;
  DrawAfloat(a,new Rect(sx+spot.boat.x*s-w*mid,gy+spot.boat.y*s-h*a.midY,w,h),spot.mirror,.012f,.02f,id*2.3f);
 }
}}
