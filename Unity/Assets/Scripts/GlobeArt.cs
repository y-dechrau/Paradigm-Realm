using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The Known World globe, sharp (owner report, 12 Dec 2026: "higher resolution of globe needed, similar to the mini map"). The globe
// was a 420 x 420 picture read from an atlas of one pixel a tile, so every tile was a block several pixels across.
//  - Its source is now painted by the mini-map's own painter (MiniMapArt.cs: PaintMiniRow, EdgeMiniRows) on the terrain colours:
//    several pixels a tile, rounded coasts and borders, each civilisation's land edged in its colour, with your gateways and the
//    cities you have seen as dots. It is painted when the globe is first shown and again only when the turn or what you know changes.
//  - The sphere is drawn at the size it has on the screen (up to 1000 pixels across), with the limb darkened and its edge smoothed.
//    While it is being turned it is drawn at half that size, which keeps the drag quick, and it sharpens the moment it rests.
//  - The pixel buffers are kept and reused, so turning the globe allocates nothing.
// Where a click lands is worked out from the angles alone (EmpireUI.cs), so it is the same at every size.
public partial class RealmGame {
 static readonly Color GlobeUnknown=new Color(.025f,.04f,.06f);
 Color32[] globeSrc;int globeSrcW,globeSrcH,globeSrcVersion;World globeSrcWorld;long globeSrcSig=long.MinValue;float globeSrcAt=-99;
 // Painted afresh for another world or turn, or (at most once a second) when your units have moved and may have seen more.
 void EnsureGlobeSource(){
  long sig=MiniSignature();
  if(globeSrc!=null&&globeSrcWorld==world&&(sig==globeSrcSig||Time.realtimeSinceStartup-globeSrcAt<1f))return;
  int W=world.Width,H=ViewRows,top=ViewTop;float share=MiniRowShare();int scale=Mathf.Clamp(1600/Math.Max(1,W),3,8);int tw=W*scale,th=Mathf.Max(8,Mathf.RoundToInt(H*scale*share));
  var key=new int[W*H];var ink=new Color32[W*H];
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){int at=y*W+x,cell=(y+top)*W+x;var t=world.KnownTileInto(world.tiles[cell],miniScratch);if(!t.seen){key[at]=0;ink[at]=GlobeUnknown;continue;}
   int shown=world.ShownTerrain(world.tiles[cell],t.terrain);bool water=PixelArt.IsWater(shown)&&shown!=7;key[at]=t.owner>=0?10+t.owner:water?1:2;
   Color c=water?Color.Lerp(AtlasColour(shown),MiniSea,.18f):AtlasColour(t.terrain);if(t.owner>=0)c=Color.Lerp(c,NationInk(t.owner),.3f);c.a=1;ink[at]=c;}
  // Unknown land keeps the globe's own dark, not the mini-map's.
  int[] keys;var ground=new MiniPainter.Ground{W=W,H=H,top=top,wrap=world.Sphere,rows=world.Rows,share=share,key=key,ink=ink,unknown=GlobeUnknown,border=Enumerable.Range(0,world.civCount).Select(BorderInk).ToArray()};
  var made=MiniPainter.Picture(ground,tw,th,scale,scale*share,0,0,world.Sphere,out keys);
  // Gateways you have found, in gold; cities you have seen, pale, your capital larger.
  float rowPixels=scale*share;
  Action<int,int,float,Color32> dot=(tx,ty,radius,colour)=>{float cx=(tx+.5f+MiniShift(ty))*scale,cy=(ty-top+.5f)*rowPixels;int r=Mathf.CeilToInt(radius)+1;
   for(int dy=-r;dy<=r;dy++)for(int dx=-r;dx<=r;dx++){float d=Mathf.Sqrt(dx*dx+dy*dy);if(d>radius+1)continue;int px=Mathf.RoundToInt(cx)+dx,py=Mathf.RoundToInt(cy)+dy;if(py<0||py>=th)continue;if(px<0||px>=tw){if(!world.Sphere)continue;px=(px%tw+tw)%tw;}
    made[(th-1-py)*tw+px]=d<=radius?colour:new Color32(10,12,18,255);}};
  if(world.gatesFound!=null)foreach(int cell in world.gatesFound){var g=world.tiles[cell];if(g.realm==0)dot(g.x,g.y,Mathf.Max(2f,scale*.7f),new Color32(255,209,64,255));}
  int capital=world.nations[0].capital;
  foreach(var c in world.cities){var t=world.At(c.x,c.y);if(t==null||t.realm!=0||!world.KnownTile(t).seen)continue;dot(c.x,c.y,Mathf.Max(1.5f,scale*(c.owner==0&&c.id==capital?.62f:.42f)),new Color32(255,246,224,255));}
  globeSrc=made;globeSrcW=tw;globeSrcH=th;globeSrcWorld=world;globeSrcSig=sig;globeSrcAt=Time.realtimeSinceStartup;globeSrcVersion++;
  if(devRun)Debug.Log("PROBEINFO globe source "+tw+"x"+th+" ("+scale+" pixels a tile)");
 }
 // The sphere's own shape for a picture D pixels across, worked out once: where each pixel lies on the ball (z below 0 is off it)
 // and how much of the pixel the ball covers at its edge.
 sealed class GlobeShape{public float[] nx,ny,nz;public byte[] cover;}
 readonly Dictionary<int,GlobeShape> globeShapes=new Dictionary<int,GlobeShape>();
 GlobeShape ShapeOfGlobe(int D){
  GlobeShape s;if(globeShapes.TryGetValue(D,out s))return s;s=new GlobeShape{nx=new float[D*D],ny=new float[D*D],nz=new float[D*D],cover=new byte[D*D]};float R=D/2f;
  for(int py=0;py<D;py++)for(int qx=0;qx<D;qx++){int i=py*D+qx;float x=(qx+.5f-R)/R,y=(py+.5f-R)/R,r=Mathf.Sqrt(x*x+y*y);
   float a=Mathf.Clamp01((1-r)*R+.5f);if(a<=0){s.nz[i]=-1;continue;}
   if(r>.9999f){x/=r/.9999f;y/=r/.9999f;r=.9999f;}s.nx[i]=x;s.ny[i]=y;s.nz[i]=Mathf.Sqrt(Mathf.Max(0,1-r*r));s.cover[i]=(byte)Mathf.RoundToInt(a*255);}
  globeShapes[D]=s;return s;}
 // One picture of the globe at a size, kept with what it shows so it is only painted again when that changes.
 sealed class GlobePicture{public Texture2D tex;public Color32[] px;public float lon=-99,lat=-99;public int version=-1;}
 readonly Dictionary<int,GlobePicture> globePictures=new Dictionary<int,GlobePicture>();
 internal int globePaints;
 Texture2D GlobePictureAt(int D){
  GlobePicture p;if(!globePictures.TryGetValue(D,out p)){
   // Only the two newest sizes are kept (a resized window would otherwise leave old ones behind).
   if(globePictures.Count>=4){foreach(var old in globePictures.Values)if(old.tex!=null)Destroy(old.tex);globePictures.Clear();}
   p=new GlobePicture{tex=new Texture2D(D,D,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp},px=new Color32[D*D]};globePictures[D]=p;}
  if(p.lon==globeLon&&p.lat==globeLat&&p.version==globeSrcVersion)return p.tex;
  var s=ShapeOfGlobe(D);var px=p.px;var src=globeSrc;int tw=globeSrcW,th=globeSrcH;float sinT=Mathf.Sin(globeLat),cosT=Mathf.Cos(globeLat);const float TwoPi=Mathf.PI*2;
  for(int i=0;i<px.Length;i++){
   float nz=s.nz[i];if(nz<0){px[i]=new Color32(0,0,0,0);continue;}float nx=s.nx[i],ny=s.ny[i];
   // Tilt about the horizontal axis, then spin about the polar axis. Texture rows count up from the bottom, so north is at the top.
   float y2=ny*cosT+nz*sinT,z2=nz*cosT-ny*sinT;
   float lat=Mathf.Asin(y2<-1?-1:y2>1?1:y2),lon=Mathf.Atan2(nx,z2)+globeLon;
   float u=lon/TwoPi+.5f;u-=Mathf.Floor(u);int sx=(int)(u*tw);if(sx>=tw)sx=tw-1;int sy=(int)((.5f-lat/Mathf.PI)*th);if(sy<0)sy=0;else if(sy>=th)sy=th-1;
   var c=src[(th-1-sy)*tw+sx];
   // Lit from the front and darker toward the limb, with a thin haze of air at the very edge.
   float shade=.4f+.6f*nz,haze=(1-nz);haze=haze*haze*haze*.3f;
   px[i]=new Color32((byte)(c.r*shade*(1-haze)+70*haze),(byte)(c.g*shade*(1-haze)+120*haze),(byte)(c.b*shade*(1-haze)+200*haze),s.cover[i]);}
  p.tex.SetPixels32(px);p.tex.Apply(false);p.lon=globeLon;p.lat=globeLat;p.version=globeSrcVersion;globePaints++;return p.tex;}
 // The size to paint at: the globe's size on this screen, and half of it while it turns.
 float globeTurnedAt=-99,globeSeenLon=-99,globeSeenLat=-99;
 internal int GlobeFineSize(Rect area){float scale=Mathf.Abs(GUI.matrix.m00);int d=Mathf.Clamp(Mathf.RoundToInt(area.width*scale),320,1000);return d&~1;}
 void DrawGlobePicture(Rect area){
  if(Event.current.type!=EventType.Repaint)return;float now=Time.realtimeSinceStartup;
  if(globeLon!=globeSeenLon||globeLat!=globeSeenLat){if(globeSeenLon>-90)globeTurnedAt=now;globeSeenLon=globeLon;globeSeenLat=globeLat;}
  int fine=GlobeFineSize(area);bool turning=now-globeTurnedAt<.15f;
  GUI.DrawTexture(area,GlobePictureAt(turning?Mathf.Max(160,fine/2)&~1:fine),ScaleMode.StretchToFill,true);}
}
}
