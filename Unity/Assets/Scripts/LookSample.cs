using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// A sample of the owner's target look (owner request, 13 Dec 2026: "how hard would it be to change the game graphical look to look like
// the attached?", then "ok please build a sample, work with chatgpt"). The target is a dense pixel-art world map: forests as one mass of
// canopy, mountains as connected snowy ranges, walled blue-roofed towns larger than a tile, deep blue sea with wide turquoise shallows.
// Everything here runs only when the game is started with "-newLook" (NewLook.On, in PixelArt.cs), on hexagon maps, on the map view
// (the city screen keeps the pictures it has). Without the switch the map is drawn exactly as before and none of this is touched.
// Nothing in the rules reads any of it, no existing picture file is changed, and saves are the same either way.
//  - Ground: PixelArt.LookGrade (light and dark patches, forest floor in shade, quiet rock under the peaks, the sea).
//  - Draw order (LookRows): a tile used to be drawn whole before the next, so anything leaning off its tile was painted over by the
//    neighbour's ground. Here the ground of the row in front is drawn before the upper part of a row, so scenery may overhang its
//    neighbours to the sides and a little below and is still covered by the rows in front. Within a row all the new scenery is
//    gathered and drawn from the back by where its feet stand (ChatGPT's review), then each tile's improvements, town and units.
//    Unexplored tiles are blacked out again afterwards, so nothing leaning over the edge of the known world shows under the mist.
//    Arctic forest keeps its snowy pines (no snowy trees were made for the sample).
//  - Art: Resources/Look (SpriteCook, with the owner's picture as the style reference): tree-0..5, wood-0..5, massif-0..3, ridge-0..3,
//    foot-0..5, walled-0..2, open-0..1. A town is shown walled only when it has walls (ChatGPT's review: painted walls would mislead).
//  - Knowingly different from earlier owner requests, inside the sample only: towns overhang their tile (9 Nov: "fit inside its own
//    tile") and ignore the age; the wind does not sway the new trees.
// Test: "-hudShot <folder> -lookOnly" with and without "-newLook" (LookShot.cs).
public partial class RealmGame {
 bool LookOnMap{get{return NewLook.On&&!cityScreen&&world!=null&&world.Hex;}}
 bool LookRows{get{return LookOnMap&&world.Rows;}}
 internal double mapDrawMs;internal int mapDrawCount,lookSprites,lookBlackedOut;
 readonly Dictionary<string,Texture2D> lookArt=new Dictionary<string,Texture2D>();
 Texture2D LookArt(string name){Texture2D t;if(!lookArt.TryGetValue(name,out t)){t=Resources.Load<Texture2D>("Look/"+name);if(t!=null){t.filterMode=FilterMode.Bilinear;t.wrapMode=TextureWrapMode.Clamp;t.mipMapBias=-.7f;/* drawn small, the pictures keep their edges */}lookArt[name]=t;}return t;}
 static int LookHash(int x,int y,int salt){unchecked{int h=x*73856093^y*19349663^salt*83492791;h^=h>>13;h*=1274126177;h^=h>>16;return h&0x7fffffff;}}

 // ---------- drawing by rows ----------
 struct LookCell{public Tile source,t;public bool visible;public int i,j;public float sx,sy;}
 struct LookPiece{public Rect r;public Texture2D tex;public float feet;public Color ink;}
 readonly List<LookCell> lookRowA=new List<LookCell>(),lookRowB=new List<LookCell>();readonly List<Vector2> lookUnseen=new List<Vector2>();
 readonly List<LookPiece> lookPieces=new List<LookPiece>(),lookShades=new List<LookPiece>(),lookBorders=new List<LookPiece>();
 static readonly Comparison<LookPiece> LookByFeet=(a,b)=>a.feet.CompareTo(b.feet);
 // 0 the usual drawing; 1 while a row's new scenery is being gathered (DrawTileUpper stops after choosing the tile's scenery).
 int lookPhase;
 void DrawLookRows(float s,int frame,ref int pooled)
 {
  lookUnseen.Clear();lookBorders.Clear();lookSprites=0;int n=isoCells.Count,at=0;var cur=lookRowA;var next=lookRowB;cur.Clear();next.Clear();
  at=LookGroundRow(at,cur,s,frame,ref pooled);
  while(cur.Count>0||at<n)
  {
   next.Clear();if(at<n)at=LookGroundRow(at,next,s,frame,ref pooled);
   if(cur.Count>0)
   {
    foreach(var c in cur)DrawTileLife(c.source,c.t,c.visible,c.i,c.j,c.sx,c.sy,s);
    lookPieces.Clear();lookShades.Clear();lookPhase=1;
    try{foreach(var c in cur)DrawTileUpper(c.source,c.t,c.visible,c.i,c.j,c.sx,c.sy,s);}finally{lookPhase=0;}
    var keep=GUI.color;
    foreach(var p in lookShades){GUI.color=p.ink;GUI.DrawTexture(p.r,p.tex);}
    lookPieces.Sort(LookByFeet);foreach(var p in lookPieces){GUI.color=p.ink;GUI.DrawTexture(p.r,p.tex);}lookSprites+=lookPieces.Count;
    GUI.color=keep;
    foreach(var c in cur){DrawTileUpper(c.source,c.t,c.visible,c.i,c.j,c.sx,c.sy,s);DrawTileFolk(c.source,c.t,c.visible,c.sx,c.sy,s);}
    FlushAmbientRow(cur[0].j);
   }
   var swap=cur;cur=next;next=swap;
  }
  // A border running through woodland is drawn again, fainter, over the crowns, so it reads as one line (ChatGPT's review:
  // pieces of it showed between the trees like something missing).
  var inked=GUI.color;foreach(var p in lookBorders){GUI.color=p.ink;GUI.DrawTexture(p.r,p.tex);}GUI.color=inked;
  // Scenery may lean over the edge of the known world: unexplored tiles are blacked out again before the mist goes on.
  var before=GUI.color;GUI.color=MistDeep;foreach(var u in lookUnseen)GUI.DrawTexture(TileRect(u.x,u.y,s),IsoPicture(4,5,0));GUI.color=before;lookBlackedOut=lookUnseen.Count;
 }
 // The ground of one row of isoCells, starting at entry 'at'; the tiles that are known are noted in 'row' for their upper part.
 int LookGroundRow(int at,List<LookCell> row,float s,int frame,ref int pooled)
 {
  int n=isoCells.Count;if(at>=n)return at;int j=(int)isoCells[at].y;
  for(;at<n&&(int)isoCells[at].y==j;at++)
  {
   var cellAt=isoCells[at];int i=(int)cellAt.x;float sx=cellAt.z,sy=cellAt.w;
   var source=world.At(i,j);if(source==null||source.realm!=viewRealm)continue;
   bool visible=world.Visible(source.x,source.y);Tile t=source;
   if(source.seen&&!visible){if(pooled==knownPool.Count)knownPool.Add(new Tile());t=knownPool[pooled++];world.CopyKnown(source,t);}
   if(!source.seen){var keep=GUI.color;GUI.color=MistDeep;GUI.DrawTexture(TileRect(sx,sy,s),IsoPicture(4,5,0));GUI.color=keep;isoFog.Add(new Vector3(sx,sy,(i*7+j*13)&3));lookUnseen.Add(new Vector2(sx,sy));continue;}
   if(!visible)isoMist.Add(new Vector3(sx,sy,(i*5+j*11)&3));
   DrawTileGround(source,t,visible,i,j,sx,sy,s,frame,false);
   if(t.owner>=0&&t.owner<nations.Length)for(int k=0;k<6;k++)
   {
    var beside=world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(beside!=null&&beside.seen&&world.KnownOwner(beside)==t.owner)continue;
    if(t.terrain!=1&&IsoKnownTerrain(beside)!=1)continue;
    Color ink=nations[t.owner];ink.a=visible?.5f:.36f;lookBorders.Add(new LookPiece{r=TileRect(sx,sy,s),tex=IsoPicture(10,k,0),ink=ink});
   }
   row.Add(new LookCell{source=source,t=t,visible=visible,i=i,j=j,sx=sx,sy=sy});
  }
  return at;
 }
 void LookPut(Texture2D tex,float cx,float feet,float w,float sink=.05f){if(tex==null)return;float h=w*tex.height/Mathf.Max(1,tex.width);lookPieces.Add(new LookPiece{r=new Rect(cx-w/2,feet-h+h*sink,w,h),tex=tex,feet=feet,ink=GUI.color});}
 void LookShade(float cx,float cy,float w,float h,float strength){var k=GUI.color;lookShades.Add(new LookPiece{r=new Rect(cx-w/2,cy-h/2,w,h),tex=IsoPicture(4,8,0),ink=new Color(0,0,0,strength*k.a)});}

 // ---------- scenery ----------
 // Whether this tile's own scenery is the new look's (woodland, mountains, groves on grassland). While a row is gathered the pieces
 // are queued; in the usual phase the tile's falling leaves, birds and snow plumes are added, as DrawScenery does.
 bool LookScenery(Tile source,Tile t,int i,int j,float sx,float gy,float s,bool visible)
 {
  if(source.gateLink>0||viewCities.ContainsKey(t.y*world.Width+t.x)||LookArt("wood-0")==null)return false;
  bool wood=t.terrain==1,peak=t.terrain==5,grove=t.terrain==0&&GroveVariant(t.x,t.y)<4;
  if(!wood&&!peak&&!grove)return false;
  if(lookPhase==1){if(wood)LookForest(t,sx,gy,s);else if(peak)LookPeak(t,sx,gy,s);else LookGrove(t,sx,gy,s);return true;}
  if(visible&&t.seen&&ambientPass&&!grove)DrawAirLife(peak?LookPeakRect(t,sx,gy,s):new Rect(sx-32*s,gy-40*s,64*s,64*s),t,i,j,s);
  return true;
 }
 // Six places on a tile for a clump of trees, back to front, and the middle of each of the six edges (E, SE, SW, W, NW, NE).
 static readonly float[] LookSlotX={-17,15,-1,-19,14,1},LookSlotY={-9,-10,-2,6,7,12};
 static readonly int[] LookEdgeX={32,16,-16,-32,-16,16},LookEdgeY={0,15,15,0,-15,-15};
 static readonly int[][] LookSlots={new[]{0,1,5},new[]{0,1,3,4},new[]{0,1,2,3,4},new[]{0,1,2,3,4,5}};
 static readonly string[] LookConifer={"wood-0","wood-2","tree-0","tree-1","wood-0","wood-1"},LookLeafy={"wood-3","wood-4","tree-3","tree-4","wood-3","wood-1"},LookMixed={"wood-1","wood-3","wood-0","tree-2","wood-4","wood-2","tree-5","wood-1"};
 readonly bool[] lookOpen=new bool[6];
 // Woodland as a canopy: three to six clumps a tile (fewer when zoomed out), leaning over the tile's edge where the neighbour is
 // woodland too and drawn in from an open edge, so the wood's outline is ragged. Whole stretches are conifer, leafy or mixed.
 void LookForest(Tile t,float sx,float gy,float s)
 {
  int[] slots=LookSlots[s>=1.5f?3:s>=1f?2:s>=.75f?1:0];float mood=Mathf.PerlinNoise(t.x*.11f+3.7f,t.y*.11f+9.1f),grow=slots.Length==3?1.16f:1f;
  string[] set=mood<.38f?LookConifer:mood>.6f?LookLeafy:LookMixed;
  for(int k=0;k<6;k++){int nt=IsoKnownTerrain(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]));lookOpen[k]=!(nt==1||nt==13);}
  // Not a carpet (ChatGPT's review): here and there a glade, where a tile keeps about half its clumps, and one tile in four
  // loses a clump; clumps differ in size by a third.
  bool glade=Mathf.PerlinNoise(t.x*.41f+11.3f,t.y*.41f+5.9f)>.62f;int tileHash=LookHash(t.x,t.y,31),drop=slots.Length>3&&tileHash%4==0?slots[(tileHash>>3)%slots.Length]:-1;
  foreach(int q in slots)
  {
   if(t.road&&(q==2||q==5))continue;// the trail stays in sight down the middle
   int h=LookHash(t.x,t.y,q);if(q==drop||glade&&(h>>9)%2==0)continue;float px=LookSlotX[q]+(h%9-4)*.9f,py=LookSlotY[q]+((h>>4)%7-3)*.8f;
   int edge=0;float best=-1e9f;for(int k=0;k<6;k++){float d=px*LookEdgeX[k]+py*1.6f*LookEdgeY[k];if(d>best){best=d;edge=k;}}
   if(lookOpen[edge]){if(q!=2&&(h>>8)%2==0)continue;px*=.7f;py*=.7f;}
   string name=set[(h>>11)%set.Length];if(set!=LookConifer&&(h>>16)%13==0)name="wood-5";
   float w=(name[0]=='w'?43f:27f)*s*grow*(.82f+((h>>20)%34)/100f);
   LookPut(LookArt(name),sx+px*s,gy+py*s,w);
  }
 }
 // The lone trees of grassland, as two small clumps of the same trees.
 void LookGrove(Tile t,float sx,float gy,float s)
 {
  int h=LookHash(t.x,t.y,7);string[] kinds={"tree-3","tree-4","tree-2","tree-5","tree-3","tree-0"};
  LookPut(LookArt(kinds[h%6]),sx+(-10+(h>>4)%7)*s,gy+(-4+(h>>8)%5)*s,(21+(h>>12)%5)*s);
  if((h>>16)%3!=0)LookPut(LookArt(kinds[(h>>18)%6]),sx+(8+(h>>21)%7)*s,gy+(5+(h>>24)%5)*s,(19+(h>>27)%5)*s);
 }
 // Mountains as a range: the picture follows how many of the six neighbours are mountain too. In the heart of a range a tall snowy
 // massif a tile and a half wide; along its flanks lower rock; a lone mountain a single peak. Foothill rocks where open land lies to
 // the south, and a soft shadow to the south-east (the light is from the north-west everywhere).
 int LookPeakKin(Tile t){int m=0;for(int k=0;k<6;k++)if(IsoKnownTerrain(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]))==5)m++;return m;}
 void LookPeakPlan(Tile t,float s,out string name,out float w,out float dx,out float dy)
 {
  int m=LookPeakKin(t),h=LookHash(t.x,t.y,11);bool tall=m>=3||m==0||(h&1)==0||s<=.5f;// zoomed out, snowy peaks read better than low rock
  name=(tall?"massif-":"ridge-")+((h>>3)&3);
  w=64*s*(tall?(m>=4?1.5f:m==0?1.16f:1.32f):1.36f)*(.94f+((h>>6)%13)/100f)*(s<=.5f?1.1f:1f);dx=((h>>10)%7-3)*s;dy=(15+(h>>14)%4)*s;
 }
 Rect LookPeakRect(Tile t,float sx,float gy,float s){string name;float w,dx,dy;LookPeakPlan(t,s,out name,out w,out dx,out dy);var tex=LookArt(name);float h=tex==null?w:w*tex.height/tex.width;return new Rect(sx+dx-w/2,gy+dy-h,w,h);}
 void LookPeak(Tile t,float sx,float gy,float s)
 {
  string name;float w,dx,dy;LookPeakPlan(t,s,out name,out w,out dx,out dy);
  LookShade(sx+dx+w*.1f,gy+dy-w*.06f,w*1.02f,w*.36f,.5f);
  LookPut(LookArt(name),sx+dx,gy+dy,w,.02f);
  int h=LookHash(t.x,t.y,13);
  for(int side=0;side<2;side++)
  {
   int k=side==0?1:2,nt=IsoKnownTerrain(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]));
   if(nt<0||nt==5||nt==17||PixelArt.IsWater(nt)||(h>>(side*5))%3==0)continue;
   LookPut(LookArt("foot-"+((h>>(8+side*4))%6)),sx+(side==0?19:-19)*s+((h>>(16+side*3))%5-2)*s,gy+(19+(h>>(22+side*2))%3)*s,(25+(h>>(26+side))%5)*s);
  }
 }

 // ---------- towns ----------
 // A walled picture only for a town that has walls: a wooden palisade and tower to size 3, a walled town to 7, a castle city above.
 Texture2D LookTownArt(City c){return LookArt(c.walls?(c.pop<=3?"walled-0":c.pop<=7?"walled-1":"walled-2"):(c.pop<=7?"open-0":"open-1"));}
 static float LookTownWidth(City c){return c.walls?(c.pop<=3?.92f:c.pop<=7?1.22f:1.5f):(c.pop<=3?.86f:c.pop<=7?1.22f:1.5f);}
 // A little larger when zoomed out, so a town stays readable.
 Rect LookTownRect(City c,float sx,float gy,float s){var art=LookTownArt(c);if(art==null)return SettlementRect(sx,gy,s);float w=64*s*LookTownWidth(c)*(s<=.5f?1.22f:s<=.75f?1.1f:1f),h=w*art.height/art.width,bottom=gy+Mathf.Min(w*.27f,30*s);return new Rect(sx-w/2,bottom-h,w,h);}
 Rect TownRect(City c,float sx,float gy,float s){return LookOnMap?LookTownRect(c,sx,gy,s):SettlementRect(sx,gy,s);}
 // The name plate hangs 24 units below this height; under a larger town it moves down with the town's foot.
 float TownPlateY(City c,float sx,float gy,float s){return LookOnMap?Mathf.Max(gy,LookTownRect(c,sx,gy,s).yMax-21*s):gy;}
 // The new town picture on a soft shadow, in the rectangle the caller chose. False when the look is off or the art is missing.
 bool DrawLookTown(City c,Rect r)
 {
  if(!LookOnMap)return false;var art=LookTownArt(c);if(art==null)return false;
  var keep=GUI.color;GUI.color=new Color(0,0,0,.55f*keep.a);GUI.DrawTexture(new Rect(r.x+r.width*.02f,r.yMax-r.width*.4f,r.width*1.08f,r.width*.44f),IsoPicture(4,8,0));GUI.color=keep;
  GUI.DrawTexture(r,art,ScaleMode.ScaleToFit,true);lookSprites++;return true;
 }
}}
