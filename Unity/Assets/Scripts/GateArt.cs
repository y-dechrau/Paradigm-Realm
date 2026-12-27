using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// Drawing the twelve gateway designs (owner request, 1 Dec 2026; rules in GateSites.cs). Each design has three sprites cut from the
// same box of the owner's dormant and active panels (Resources/Gates/gate-NN-dormant, -active, -glow): the box and its ground point
// are identical in both states, so opening a gate never moves or enlarges it. The glow layer is the active picture only where it
// differs from the dormant one, so the light breathes inside the opening and nowhere else; masonry, bars, rims and the cube stay
// solid. The site's ground point stands at the tile's centre; the four designs that face a neighbour lean towards it (onto the
// mountain face, out over the water, down to the river) and are mirrored when the shore or river lies on the far side. A tile out
// of sight shows the remembered picture, dimmed, with no glow. A gate whose recorded design no longer fits its ground (only an
// unresolved old save or a development scene can do that) is drawn as the plain fallback gateway, never as the wrong design.
public partial class RealmGame {
 // Panel pixels per map unit at the normal zoom: about a warrior's height for the arch, the larger sites a little over a tile.
 static readonly float[] GateArtScale={0,.32f,.29f,.30f,.32f,.32f,.30f,.29f,.23f,.26f,.27f,.26f,.29f};
 // The ground point of each cut (pixels from its top left), written by the cutting script (Design/Gateways-2026-12-01/gate_meta.json).
 static readonly int[] GateAnchorX={0,95,145,90,92,87,105,138,198,168,165,155,132},GateAnchorY={0,127,155,215,167,148,70,165,225,135,180,120,220};
 readonly Dictionary<string,Texture2D> gateArt=new Dictionary<string,Texture2D>();
 Texture2D GateTex(int design,string part){string key=design+part;Texture2D t;if(!gateArt.TryGetValue(key,out t)){if(GateTrim.Trims(design)&&(part=="active"||part=="glow"||part=="front"||part=="panel-active"))t=TrimmedGate(design,part);else t=Resources.Load<Texture2D>("Gates/gate-"+design.ToString("00")+"-"+part);if(t!=null){t.filterMode=FilterMode.Bilinear;t.wrapMode=TextureWrapMode.Clamp;}gateArt[key]=t;}return t;}
 // The whole panel, for the discovery screen and the gate panels.
 public Texture2D GatePanelArt(Tile gate,bool open){var site=world.ShownSite(gate);return site!=null?open?LiquidPanel(site.design):GateTex(site.design,"panel-dormant"):null;}
 // Screen step to each hex neighbour at the normal zoom: E, SE, SW, W, NW, NE.
 static readonly Vector2[] HexStepOnScreen={new Vector2(64,0),new Vector2(32,PixelArt.HR),new Vector2(-32,PixelArt.HR),new Vector2(-64,0),new Vector2(-32,-PixelArt.HR),new Vector2(32,-PixelArt.HR)};
 // Where a gate's picture goes: its rectangle (drawn mirrored when mirror is set) for a tile centred at sx, gy.
 bool GateSiteRect(Tile source,float sx,float gy,float s,out Rect r,out bool mirror,out GateSite site){
  r=default(Rect);mirror=false;site=world.ShownSite(source);if(site==null)return false;site=new GateSite{cell=site.cell,design=site.design,facing=site.facing,sea=site.sea};
  var tex=GateTex(site.design,"dormant");if(tex==null){site=null;return false;}int d=site.design;float k=GateArtScale[d]*s;
  Vector2 lean=site.facing>=0&&world.Hex?HexStepOnScreen[site.facing]*GateDesigns.Lean(d)*s:Vector2.zero;mirror=site.facing>=0&&GateDesigns.Mirrored(d,site.facing);
  float gx=sx+lean.x,ground=gy+lean.y+TileHalf()*s*.2f,w=tex.width*k,h=tex.height*k,ax=GateAnchorX[d]*k;
  r=new Rect(mirror?gx-(w-ax):gx-ax,ground-GateAnchorY[d]*k,w,h);return true;}
 void DrawGateLayer(Texture2D tex,Rect r,bool mirror){if(tex==null)return;GUI.DrawTextureWithTexCoords(r,tex,mirror?new Rect(1,0,-1,1):new Rect(0,0,1,1),true);}
 // Draws the gate on its tile; false when there is no fitting design (the caller then draws the plain fallback gateway).
 bool DrawGateSite(Tile source,bool open,bool visible,float sx,float gy,float s){
  Rect r;bool mirror;GateSite site;if(!GateSiteRect(source,sx,gy,s,out r,out mirror,out site))return false;
  var keep=GUI.color;
  // A soft contact shade under the ground point, as under units and the old gateways.
  GUI.color=new Color(keep.r,keep.g,keep.b,keep.a*.35f);float sw=r.width*.5f;var ground=new Vector2(mirror?r.xMax-GateAnchorX[site.design]*GateArtScale[site.design]*s:r.x+GateAnchorX[site.design]*GateArtScale[site.design]*s,r.y+GateAnchorY[site.design]*GateArtScale[site.design]*s);
  if((!GateDesigns.Directional(site.design)||site.design==3||site.design==12)&&site.design!=6)GUI.DrawTexture(new Rect(ground.x-sw/2,ground.y-sw*.14f,sw,sw*.28f),IsoPicture(4,8,0));
  GUI.color=keep;DrawGateLayer(GateTex(site.design,open?"active":"dormant"),r,mirror);
  // The opening breathes: brighter and dimmer over a few seconds, each gate on its own beat. Only in sight.
  if(open&&visible){float beat=.5f+.5f*Mathf.Sin(Time.realtimeSinceStartup*1.3f+source.x*.7f+source.y*1.3f);GUI.color=new Color(keep.r,keep.g,keep.b,keep.a*(.18f+.32f*beat));DrawGateLayer(GateTex(site.design,"glow"),r,mirror);GUI.color=keep;}
  // Black liquid fills the opening (owner, 27 Dec 2026; BlackLiquid.cs), over the painted view of the world beyond. It flows in sight only.
  if(open)DrawLiquid(site.design,r,GateTex(site.design,"dormant").width,mirror,visible);
  return true;}
 // A waking gateway (your people opening it) shows its opening faintly, in the same place.
 bool DrawGateWaking(Tile source,float sx,float gy,float s,float alpha){Rect r;bool mirror;GateSite site;if(!GateSiteRect(source,sx,gy,s,out r,out mirror,out site))return false;
  var keep=GUI.color;GUI.color=new Color(1,1,1,alpha);DrawGateLayer(GateTex(site.design,"glow"),r,mirror);GUI.color=Color.white;DrawLiquid(site.design,r,GateTex(site.design,"dormant").width,mirror,true,alpha*1.6f);GUI.color=keep;return true;}
 // Designs that lean out over a neighbour drawn after it (the shore and river ones) wait until the land of the view is laid.
 struct LateGate{public Tile tile;public bool visible;public Vector2 at;public Color tint;}
 readonly List<LateGate> lateGates=new List<LateGate>();
 void DrawLateGates(float s){var keep=GUI.color;foreach(var g in lateGates){GUI.color=g.tint;DrawGateSite(g.tile,world.GateOpen(g.tile),g.visible,g.at.x,g.at.y,s);}GUI.color=keep;}
 bool GateDrawsLate(Tile source){var site=world.ShownSite(source);return site!=null&&site.facing>=0&&GateDesigns.Directional(site.design);}
 // A gateway in woodland stands among the tile's own trees (owner report, 2 Dec 2026: "gates must blend into the map, not be at odds
 // with the environment"; a jungle gate stood on a bare round lawn). The tile keeps its woodland picture with only a small, ragged
 // clearing cut round the gate's foot: trees behind and beside it stay, and the trees whose roots stood in the clearing go with
 // their crowns. Forest, jungle, snowy forest and mangrove; other land keeps its own ground as before. The same day the painted
 // grass, sand and gravel round eight designs (1, 2, 4, 5, 7, 8, 9, 11) were cut out of their pictures, so the map's own land shows
 // round the stonework (Design/Gateways-2026-12-01/gate_ground_cut.ps1; the earlier cuts in its before-ground-cut folder). The
 // mountain, shore, river and cave designs (3, 6, 10, 12) keep their ground, which is the rock face, water or pit they stand in.
 public static bool GateWoodland(int terrain){return terrain==1||terrain==11||terrain==13||terrain==19;}
 readonly Dictionary<Texture2D,Texture2D> gateWoods=new Dictionary<Texture2D,Texture2D>();
 Texture2D GateWoods(Texture2D trees){
  Texture2D cut;if(gateWoods.TryGetValue(trees,out cut))return cut;
  try{
   int w=trees.width,h=trees.height;var cv=new PixelCanvas(w,h);var px=ReadArtPixels(trees);float k=w/64f;
   // The gate's ground point in the picture's 64-unit frame (GateSiteRect: the tile's centre, a fifth of half a tile lower).
   float gx=PixelArt.AX,gy=PixelArt.AY+TileHalf()*.2f;int seed=w*7+h;
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){
    uint c=px[y*w+x];float u=x/k,v=y/k;
    // Wide and low on the ground, narrowing upward so the crowns of the cleared trees go too.
    float up=Mathf.Clamp01((gy-v)/16f),rx=Mathf.Lerp(12f,6f,up),dx=(u-gx)/rx,dy=v>=gy?(v-gy)/5f:(gy-v)/16f;
    float d=Mathf.Sqrt(dx*dx+dy*dy)+(Mathf.PerlinNoise(u*.22f+seed,v*.22f)-.5f)*.45f;
    float keep=Mathf.Clamp01((d-.8f)/.3f);keep=keep*keep*(3-2*keep);
    uint a=(uint)Mathf.RoundToInt((c>>24)*keep);if(a<24)a=0;cv.p[y*w+x]=(a<<24)|(c&0xFFFFFFu);}
   cut=SoftTexture(cv);
  }catch(System.Exception){cut=null;}
  gateWoods[trees]=cut;return cut;}
 // A town in woodland stands in a clearing among the tile's own trees (owner request, 4 Dec 2026), as a gateway does, but the
 // clearing is wider for the houses: trees whose roots stood where the town is go, the trees behind and to the sides stay.
 readonly Dictionary<Texture2D,Texture2D> townWoods=new Dictionary<Texture2D,Texture2D>();
 Texture2D TownWoods(Texture2D trees){
  Texture2D cut;if(townWoods.TryGetValue(trees,out cut))return cut;
  try{
   int w=trees.width,h=trees.height;var cv=new PixelCanvas(w,h);var px=ReadArtPixels(trees);float k=w/64f;
   // The town's ground point in the picture's 64-unit frame: the middle of the base of its picture (SettlementRect).
   float gx=PixelArt.AX,gy=PixelArt.AY+TileHalf()-54f*.27f;int seed=w*11+h;
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){
    uint c=px[y*w+x];float u=x/k,v=y/k;
    float up=Mathf.Clamp01((gy-v)/20f),rx=Mathf.Lerp(20f,11f,up),dx=(u-gx)/rx,dy=v>=gy?(v-gy)/8f:(gy-v)/19f;
    float d=Mathf.Sqrt(dx*dx+dy*dy)+(Mathf.PerlinNoise(u*.2f+seed,v*.2f)-.5f)*.5f;
    float keep=Mathf.Clamp01((d-.8f)/.32f);keep=keep*keep*(3-2*keep);
    uint a=(uint)Mathf.RoundToInt((c>>24)*keep);if(a<24)a=0;cv.p[y*w+x]=(a<<24)|(c&0xFFFFFFu);}
   cut=SoftTexture(cv);
  }catch(System.Exception){cut=null;}
  townWoods[trees]=cut;return cut;}
}
}
