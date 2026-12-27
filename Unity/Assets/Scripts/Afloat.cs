using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// Boats sit in the water (owner, 27 Dec 2026: "the boat animation needs to be smoother and the boat should sit in the water").
// A ship's picture stood on the sea like a figure on a floor, its keel and all, with its ring under it like a plate; sailing, it
// went through six drawings that did not quite agree, hopped at every tile like a walker and stopped at each one. Now the picture
// is cut once at a waterline that follows its hull: what lies under it fades into the sea, and broken foam lies along the line.
// The hull rides up and down and its mast sways a little, both without steps, and it sails its whole way in one curve.
// The arithmetic alone: no Unity types, so it can be checked by itself.
public static class Waterline
{
 // px: rows from the top, 0xAARRGGBB. depth: how many rows of the hull lie under water. painted: the picture has sea painted under
 // its hull, which goes altogether. body: what is drawn; foamA, foamB: two broken lines of foam that take turns; returns the
 // middle of the waterline in x and its row in y, or false for a picture with nothing in it.
 public static bool Cut(uint[] px,int w,int h,int depth,bool painted,uint[] body,uint[] foamA,uint[] foamB,out float midX,out float midY,out float wide)
 {
  midX=midY=wide=0;var foot=new int[w];int low=-1,lowX=0;
  for(int x=0;x<w;x++){foot[x]=-1;for(int y=h-1;y>=0;y--)if((px[y*w+x]>>24)>100){foot[x]=y;break;}if(foot[x]>low){low=foot[x];lowX=x;}}
  if(low<0)return false;
  // Only what comes down to the hull's own slant is at the water: a sail, a flag or a bowsprit beyond it stays dry.
  var line=new float[w];int first=-1,last=-1;for(int x=0;x<w;x++){bool wet=foot[x]>=0&&foot[x]>=low-.62f*Math.Abs(x-lowX)-h*.07f;line[x]=wet?foot[x]-depth:-1;if(wet){if(first<0)first=x;last=x;}}
  // The line runs smoothly along the hull; an oar reaching out to the water keeps a line of its own.
  for(int pass=0;pass<3;pass++){var old=(float[])line.Clone();for(int x=0;x<w;x++){if(old[x]<0)continue;float sum=0,n=0;for(int i=-2;i<=2;i++){int u=x+i;if(u<0||u>=w||old[u]<0||Math.Abs(old[u]-old[x])>3)continue;sum+=old[u];n++;}line[x]=sum/n;}}
  for(int x=0;x<w;x++)for(int y=0;y<h;y++)
  {
   uint c=px[y*w+x];float under=line[x]<0?-99:y-line[x];if(under<=-2||(c>>24)==0){body[y*w+x]=c;continue;}
   if(under<=0){body[y*w+x]=Mix(c,0xff17394fu,.3f,1);continue;}// the wet planks just above the water
   body[y*w+x]=painted?0:Mix(c,0xff2b6f8cu,.35f+.05f*under,Math.Max(0,.5f-.085f*under));
  }
  for(int x=0;x<w;x++)
  {
   if(line[x]<0)continue;midY+=line[x];wide++;
   Foam(foamA,w,h,x,line[x],0);Foam(foamB,w,h,x,line[x],1);
  }
  midY/=Math.Max(1,wide);midX=(first+last)/2f;wide=last-first+1;return true;
 }
 static void Foam(uint[] to,int w,int h,int x,float at,int turn)
 {
  int y=(int)Math.Round(at);double a=Math.Sin(x*.9+turn*2.6)+Math.Sin(x*.37+turn*4.1)*.8;
  if(a>-.55){Put(to,w,h,x,y,a>.5?.95f:.7f);if(a>.75)Put(to,w,h,x,y+1,.6f);}
  double b=Math.Sin(x*.55+turn*3.3+1)+Math.Sin(x*.21+turn)*.7;if(b>.35)Put(to,w,h,x,y+3,b>1?.42f:.26f);
 }
 static void Put(uint[] to,int w,int h,int x,int y,float a){if(x<0||y<0||x>=w||y>=h)return;to[y*w+x]=((uint)(a*255)<<24)|0xdff3f4u;}
 static uint Mix(uint c,uint to,float k,float alpha)
 {
  k=Math.Min(1,k);uint a=(uint)((c>>24)*alpha),r=0;for(int s=0;s<24;s+=8)r|=(uint)(((c>>s)&255)*(1-k)+((to>>s)&255)*k)<<s;return (a<<24)|r;
 }
 // Sailing from a to b in one curve with the steps before and after: t runs 0 to 1. A way begins and ends at rest.
 public static float Curve(float before,float a,float b,float after,bool hasBefore,bool hasAfter,float t)
 {
  float m0=hasBefore?(b-before)*.5f:0,m1=hasAfter?(after-a)*.5f:0,q=t*t,c=q*t;return (2*c-3*q+1)*a+(c-2*q+t)*m0+(-2*c+3*q)*b+(c-q)*m1;
 }
}
public partial class RealmGame {
 sealed class AfloatArt{public Texture2D body,foamA,foamB;public float midX,midY,wide;/* of the picture, 0 to 1 */}
 readonly Dictionary<Texture2D,AfloatArt> afloatArt=new Dictionary<Texture2D,AfloatArt>();
 // Cut once for each picture. Null when a picture cannot be cut: the caller draws it as it is.
 AfloatArt Afloat(Texture2D art,int depth,bool painted)
 {
  AfloatArt made;if(art==null)return null;if(afloatArt.TryGetValue(art,out made)&&(made==null||made.body!=null))return made;
  try
  {
   int w=art.width,h=art.height;var body=new PixelCanvas(w,h);var fa=new PixelCanvas(w,h);var fb=new PixelCanvas(w,h);float mx,my,wide;
   if(!Waterline.Cut(ReadArtPixels(art),w,h,depth,painted,body.p,fa.p,fb.p,out mx,out my,out wide))made=null;
   else{made=new AfloatArt{body=SoftTexture(body),foamA=SoftTexture(fa),foamB=SoftTexture(fb),midX=(mx+.5f)/w,midY=(my+.5f)/h,wide=wide/w};themeTextures.Add(made.body);themeTextures.Add(made.foamA);themeTextures.Add(made.foamB);}
  }
  catch(Exception){made=null;}
  afloatArt[art]=made;return made;
 }
 // Draws a cut picture in r (the picture's whole box at rest), mirrored or not. ride: how far the hull rises and falls, and sway:
 // how far the top leans, both in the picture's own size; beat keeps boats out of step with each other.
 void DrawAfloat(AfloatArt a,Rect r,bool flip,float ride,float sway,float beat)
 {
  if(Event.current.type!=EventType.Repaint)return;
  float now=Time.realtimeSinceStartup,up=(Mathf.Sin(now*1.25f+beat)+.35f*Mathf.Sin(now*2.1f+beat*1.7f))*ride*r.height,lean=Mathf.Sin(now*.9f+beat*1.3f)*sway*r.width;
  // The lean is laid in strips, each moved a hair further than the one under it (a turned picture loses its place under the map's own
  // scaling). The screen puts the edges of what it draws on whole pixels, each by itself, so strips given at fractions leave gaps with
  // the sea showing through. So every edge lies on a whole pixel here, and the picture moves smoothly inside the strips.
  DrawOnPixels(a.body,new Rect(r.x,r.y+up,r.width,r.height),flip,lean,a.midY,Mathf.Clamp(Mathf.CeilToInt(r.width*sway*3),1,10));
  // The foam stays with the sea, not the hull: two lines of it take turns.
  var keep=GUI.color;float turn=.5f+.5f*Mathf.Sin(now*.8f+beat);
  GUI.color=new Color(keep.r,keep.g,keep.b,keep.a*turn);DrawOnPixels(a.foamA,r,flip,0,0,1);GUI.color=new Color(keep.r,keep.g,keep.b,keep.a*(1-turn));DrawOnPixels(a.foamB,r,flip,0,0,1);GUI.color=keep;
 }
 // A picture laid at a fraction of a pixel: its box on whole pixels, the fraction taken up in the picture's own measure.
 void DrawOnPixels(Texture2D t,Rect r,bool flip,float lean,float still,int strips)
 {
  Vector2 p=ToPixels(r.min),q=ToPixels(r.max);float w=q.x-p.x,h=q.y-p.y;if(w<1||h<1)return;float side=lean*w/r.width;
  float x0=Mathf.Floor(p.x-Mathf.Abs(side))-1,x1=Mathf.Ceil(q.x+Mathf.Abs(side))+1,y0=Mathf.Floor(p.y),y1=Mathf.Ceil(q.y);
  for(int k=0;k<strips;k++)
  {
   float a=Mathf.Round(Mathf.Lerp(y0,y1,k/(float)strips)),b=Mathf.Round(Mathf.Lerp(y0,y1,(k+1)/(float)strips));if(b<=a)continue;
   float off=side*(still-((a+b)/2-p.y)/h),u0=(x0-p.x-off)/w,u1=(x1-p.x-off)/w,v0=1-(b-p.y)/h,v1=1-(a-p.y)/h;Vector2 c=FromPixels(new Vector2(x0,a)),d=FromPixels(new Vector2(x1,b));
   GUI.DrawTextureWithTexCoords(Rect.MinMaxRect(c.x,c.y,d.x,d.y),t,flip?new Rect(1-u0,v0,u0-u1,v1-v0):new Rect(u0,v0,u1-u0,v1-v0),true);
  }
 }
 // ---------- ships ----------
 Glide shipGlide;// the way of the ship being drawn, while it sails (DrawGlides)
 // The boat, the galley and the war galley are drawn with their bows to the left; every other picture looks right.
 static bool ShipLooksLeft(int type){return type>=World.BoatUnit&&type<=World.WarGalleyUnit;}
 static int ShipDepth(int type){return type==World.IroncladUnit||type==World.BattleshipUnit?13:type==World.FrigateUnit?9:8;}
 bool ShipOnWater(Unit u)
 {
  if(!World.IsNaval(u.type))return false;var g=shipGlide;int x=u.x,y=u.y;if(g!=null&&g.path.Count>1){/* afloat the whole step if either end is water, so that nothing changes half-way out of a harbour */var to=world.At(g.path[1].x,g.path[1].y);if(to!=null&&PixelArt.IsWater(to.terrain))return true;x=g.path[0].x;y=g.path[0].y;}
  var t=world.At(x,y);return t!=null&&PixelArt.IsWater(t.terrain);// in a harbour town the ship stands on the town's tile: no sea under it
 }
 AfloatArt AfloatShip(int type,Texture2D art){return art==null?null:Afloat(art,Mathf.Max(2,Mathf.RoundToInt(ShipDepth(type)*art.height/128f)),type==World.IroncladUnit||type==World.BattleshipUnit);}
 // The ship, its owner's ring on the water round it, and its wake. False when it cannot be drawn afloat.
 bool DrawShip(Unit u,Texture2D art,Vector2 feet,float size,bool flip)
 {
  int depth=ShipDepth(u.type);var a=AfloatShip(u.type,art);if(a==null)return false;
  var r=new Rect(feet.x-size/2,feet.y-size*62f/64f+size*depth/128f,size,size);float mid=r.x+r.width*(flip?1-a.midX:a.midX),line=r.y+r.height*a.midY;
  Vector2 go=Vector2.zero;float speed=0;if(shipGlide!=null&&shipGlide.path.Count>1&&shipGlide.way.sqrMagnitude>.01f){go=shipGlide.way.normalized;speed=Mathf.Clamp01(shipGlide.way.magnitude/(size*.9f));}
  if(speed>.02f)DrawWake(new Vector2(mid,line+size*.05f),go,size,speed);
  // The ring lies on the water with the hull standing in it: its far side is behind the ship, its near side before it.
  float rw=Mathf.Clamp(a.wide*1.08f,.62f,1.06f)*size,rh=rw*.36f;var ring=new Rect(mid-rw/2,line-size*.035f-rh/2,rw,rh);var keep=GUI.color;
  GUI.color=nations[u.owner];GUI.DrawTexture(ring,IsoPicture(4,7,0));GUI.color=keep;
  DrawAfloat(a,r,flip,.0085f+.004f*speed,.03f,u.id*1.7f);return true;
 }
 Texture2D foamFleck;
 // Two arms of foam opening behind a sailing ship, fading as they fall back.
 void DrawWake(Vector2 at,Vector2 go,float size,float speed)
 {
  if(Event.current.type!=EventType.Repaint)return;
  if(foamFleck==null){var cv=new PixelCanvas(24,10);for(int y=0;y<10;y++)for(int x=0;x<24;x++){float dx=(x-11.5f)/11.5f,dy=(y-4.5f)/4.5f,d=dx*dx+dy*dy;if(d<1)cv.Set(x,y,((uint)(255*Mathf.Pow(1-d,.8f))<<24)|0xdff3f4u);}foamFleck=SoftTexture(cv);themeTextures.Add(foamFleck);}
  var keep=GUI.color;var side=new Vector2(-go.y,go.x*.62f);const int flecks=9;float drift=Mathf.Repeat(Time.realtimeSinceStartup*1.6f,1);
  for(int k=0;k<flecks;k++){float far=(k+drift)/flecks,a=speed*Mathf.Sin(far*Mathf.PI)*(1-far*.5f)*.75f;
   for(int e=-1;e<=1;e+=2){var p=at-go*size*(.12f+far*.62f)+side*(e*size*(.05f+far*.15f));float w=size*(.09f+far*.09f),h=w*.36f;GUI.color=new Color(keep.r,keep.g,keep.b,keep.a*a);GUI.DrawTexture(new Rect(p.x-w/2,p.y-h/2,w,h),foamFleck);}}
  GUI.color=keep;
 }
 // Where a sailing ship is on its way from tile to tile: one curve through its whole course, without the walkers' hop.
 bool ShipPoint(Glide g,float tw,float s,out Vector2 at)
 {
  at=Vector2.zero;if(g.path.Count<2)return false;
  // What lies before and after a step is settled as the step begins, so a course drawn longer under way never jerks the ship.
  if(!g.set){g.set=true;g.hasNext=g.path.Count>2;if(g.hasNext)g.next=g.path[2];}
  Vector2 a=TileScreen(g.path[0].x,g.path[0].y,tw),b=TileScreen(g.path[1].x,g.path[1].y,tw);if((a-b).sqrMagnitude>tw*tw*9){g.t=1;g.way=Vector2.zero;g.hasPrev=false;return false;}
  Vector2 p=g.hasPrev?TileScreen(g.prev.x,g.prev.y,tw):a,n=g.hasNext?TileScreen(g.next.x,g.next.y,tw):b;bool hp=g.hasPrev&&(p-a).sqrMagnitude<=tw*tw*9,hn=g.hasNext&&(n-b).sqrMagnitude<=tw*tw*9;
  at=new Vector2(Waterline.Curve(p.x,a.x,b.x,n.x,hp,hn,g.t),Waterline.Curve(p.y,a.y,b.y,n.y,hp,hn,g.t));
  float t2=Mathf.Min(1,g.t+.02f),t1=t2-.04f;if(t1<0)t1=0;g.way=new Vector2(Waterline.Curve(p.x,a.x,b.x,n.x,hp,hn,t2)-Waterline.Curve(p.x,a.x,b.x,n.x,hp,hn,t1),Waterline.Curve(p.y,a.y,b.y,n.y,hp,hn,t2)-Waterline.Curve(p.y,a.y,b.y,n.y,hp,hn,t1))/Mathf.Max(.001f,t2-t1);
  return true;
 }
}}
