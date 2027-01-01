using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// A sample of the owner's target look (owner request, 13 Dec 2026: "how hard would it be to change the game graphical look to look like
// the attached?", then "ok please build a sample, work with chatgpt"). The target is a dense pixel-art world map: forests as one mass of
// canopy, mountains as connected snowy ranges, walled blue-roofed towns larger than a tile, deep blue sea with wide turquoise shallows.
// It began as a sample behind "-newLook"; from version 0.29 it is the game's look, with no switch (the owner, 13 Dec 2026: "merge the
// two but keep the new appearence"). It runs on hexagon maps, on the map view; the city screen's land view and older square-map saves
// keep the pictures they had, as does land it has no pictures for. Nothing in the rules reads any of it, and saves are unchanged.
//  - Ground: PixelArt.LookGrade (light and dark patches, forest floor in shade, quiet rock under the peaks, the sea).
//  - Draw order (LookRows): a tile used to be drawn whole before the next, so anything leaning off its tile was painted over by the
//    neighbour's ground. Here the ground of the row in front is drawn before the upper part of a row, so scenery may overhang its
//    neighbours to the sides and a little below and is still covered by the rows in front. Within a row all the new scenery is
//    gathered and drawn from the back by where its feet stand (ChatGPT's review), then each tile's improvements, town and units.
//    Unexplored tiles are blacked out again afterwards, so nothing leaning over the edge of the known world shows under the mist.
//  - Art: Resources/Look (SpriteCook, with the owner's picture as the style reference): tree-0..5, wood-0..5, massif-0..3, ridge-0..3,
//    foot-0..5, walled-0..2, open-0..2. A town is shown walled only when it has walls (ChatGPT's review: painted walls would mislead).
//  - Second batch (owner's review of the sample, 13 Dec 2026: "i like the new design, but this look isnt suitable for the prehistoric
//    ancient times ... it doesnt make sense that there should be grass in between the buildings ... the snowy trees and marsh need to
//    have the same style as the green trees ... the hills art style is different to the mountains ... the mountains should be
//    taller"): snow-0..5 (arctic forest), marsh-0..5 (bog), jungle-0..5, hill-0..5, peak-0..3 (tall peaks), and towns by the owner's
//    age, each on its own earth or paving: dawn-open-0..1, dawn-walled-0..2 (hide tents, thatched huts, log palisades),
//    classic-open-0..1, classic-walled-0..2 (mud brick, tiled roofs, temples), and the medieval ones from the Middle Ages on.
//  - Knowingly different from earlier owner requests: towns overhang their tile (9 Nov: "fit inside its own
//    tile"); the wind does not sway the new trees.
// Test: "-hudShot <folder> -lookOnly" (LookShot.cs).
public partial class RealmGame {
 bool LookOnMap{get{return NewLook.On&&world!=null&&world.Hex;}}
 bool LookRows{get{return LookOnMap&&world.Rows;}}
 internal double mapDrawMs;internal int mapDrawCount,lookSprites,lookBlackedOut;
 readonly Dictionary<string,Texture2D> lookArt=new Dictionary<string,Texture2D>();
 // A picture the build was not made with (19 Dec 2026: Unity's licence had lapsed, so the lesser mountains could not be built in)
 // is read from a `Look` folder inside the game's data folder; a build made by the editor has every picture and never looks there.
 static Texture2D LooseLook(string name){try{string file=System.IO.Path.Combine(Application.dataPath,"Look",name+".png");if(!System.IO.File.Exists(file))file=System.IO.Path.ChangeExtension(file,".jpg");if(!System.IO.File.Exists(file))return null;var t=new Texture2D(2,2,TextureFormat.RGBA32,true);if(!t.LoadImage(System.IO.File.ReadAllBytes(file),true)){UnityEngine.Object.Destroy(t);return null;}t.name=name;return t;}catch(System.Exception){return null;}}
 // The fantasy world (FantasyLand.cs): every Earth picture has its fantasy one, asked for at this one door. A picture not yet
 // painted falls back to the Earth one. Town pictures are the peoples' own and are not changed.
 static string FantasyLook(string n){
  int d=n.LastIndexOf('-');int k;if(d<=0||!int.TryParse(n.Substring(d+1),out k))return n;
  switch(n.Substring(0,d)){
   case "tree":return "ftree-"+k%8;case "wood":return "fbell-"+k%6;case "snow":return "ffrost-"+k%6;case "jungle":return "fglass-"+k%6;case "marsh":return "fmire-"+k%6;
   case "mangrove":return "fstilt-"+k%6;case "savanna":return "ffan-"+k%6;case "steppe":return "fheath-"+k%6;case "dune":return "fdune-"+k%6;case "mesa":return "fmesa-"+k%6;
   case "waste":return "fshard-"+k%6;case "foot":return "ffoot-"+k%4;case "peak":case "peakdry":case "peakpine":case "massif":case "ridge":return "fpeak-"+k%4;
   case "mount":case "mountdry":case "mountpine":return "fmount-"+k%4;default:return n;}}
 // The Infernal Depths (InfernalDepths.cs): its own picture for each kind of scenery, asked for at the same door. One not yet
 // painted falls back to the Earth's.
 static string HellLook(string n){
  int d=n.LastIndexOf('-');int k;if(d<=0||!int.TryParse(n.Substring(d+1),out k))return n;
  switch(n.Substring(0,d)){
   case "tree":case "wood":case "jungle":case "snow":return "hroot-"+k%6;case "steppe":case "savanna":return "hcinder-"+k%6;case "waste":case "dune":case "mesa":return "hsulf-"+k%6;case "foot":return "hcinder-3";case "marsh":case "mangrove":return "hbone-"+k%6;/* hbrim and hfen in the hellscape's colours (1 Jan 2027) */
   case "hill":case "hilldry":case "hillsnow":case "down":return "hglass-"+k%4;case "peak":case "peakdry":case "peakpine":case "massif":case "ridge":return "hpeak-"+k%4;
   case "mount":case "mountdry":case "mountpine":return "hmount-"+k%4;default:return n;}}
 Texture2D LookArt(string name){if(PixelArt.Skin==2){string h=HellLook(name);if(h!=name){var own=LookArtOf(h);if(own!=null)return own;}}else if(PixelArt.Skin!=0){string f=FantasyLook(name);if(f!=name){var own=LookArtOf(f);if(own!=null)return own;}
   else if(name[0]=='f'){var own=LookArtOf(name);if(own!=null)return own;int d=name.LastIndexOf('-'),k;if(d>0&&int.TryParse(name.Substring(d+1),out k))return LookArtOf((name.StartsWith("ftree")?"tree-":"wood-")+k%6);}}// a fantasy wood not yet painted: Earth's
  return LookArtOf(name);}
 Texture2D LookArtOf(string name){Texture2D t;if(!lookArt.TryGetValue(name,out t)){t=Resources.Load<Texture2D>("Look/"+name);if(t==null)t=LooseLook(name);if(t!=null){t.filterMode=FilterMode.Bilinear;t.wrapMode=TextureWrapMode.Clamp;t.mipMapBias=-.7f;/* drawn small, the pictures keep their edges */}lookArt[name]=t;}return t;}
 static int LookHash(int x,int y,int salt){unchecked{int h=x*73856093^y*19349663^salt*83492791;h^=h>>13;h*=1274126177;h^=h>>16;return h&0x7fffffff;}}

 // ---------- drawing by rows ----------
 struct LookCell{public Tile source,t;public bool visible;public int i,j;public float sx,sy;}
 struct LookPiece{public Rect r;public Texture2D tex;public float feet;public Color ink;}
 readonly List<LookCell> lookRowA=new List<LookCell>(),lookRowB=new List<LookCell>();readonly List<Vector2> lookUnseen=new List<Vector2>();
 readonly List<LookPiece> lookPieces=new List<LookPiece>(),lookShades=new List<LookPiece>(),lookBorders=new List<LookPiece>();readonly List<LookCell> lookBorderCells=new List<LookCell>();
 static readonly Comparison<LookPiece> LookByFeet=(a,b)=>a.feet.CompareTo(b.feet);
 // 0 the usual drawing; 1 while a row's new scenery is being gathered (DrawTileUpper stops after choosing the tile's scenery).
 int lookPhase;
 void DrawLookRows(float s,int frame,ref int pooled)
 {
  lookUnseen.Clear();lookBorders.Clear();lookBorderCells.Clear();bordersDue.Clear();lookSprites=0;int n=isoCells.Count,at=0;var cur=lookRowA;var next=lookRowB;cur.Clear();next.Clear();
  Lap.To(2);at=LookGroundRow(at,cur,s,frame,ref pooled);
  while(cur.Count>0||at<n)
  {
   Lap.To(2);next.Clear();if(at<n)at=LookGroundRow(at,next,s,frame,ref pooled);
   if(cur.Count>0)
   {
    Lap.To(3);foreach(var c in cur)DrawTileRoad(c.source,c.t,c.visible,TileRect(c.sx,c.sy,s));/* so may the ends of its roads */ Lap.To(16);foreach(var c in cur)DrawBorder(c.source,c.t,c.visible,TileRect(c.sx,c.sy,s),1f);Lap.To(17);/* the ground of the row below is down, so the line may lie over it */
    foreach(var c in cur)DrawOldBridge(c.source,c.t,c.sx,c.sy,s);/* what is left of the great bridges (OldBridge.cs) */
    Lap.To(4);foreach(var c in cur)DrawTileLife(c.source,c.t,c.visible,c.i,c.j,c.sx,c.sy,s);
    Lap.To(5);lookPieces.Clear();lookShades.Clear();lookPhase=1;
    try{foreach(var c in cur)DrawTileUpper(c.source,c.t,c.visible,c.i,c.j,c.sx,c.sy,s);}finally{lookPhase=0;}
    Lap.To(6);var keep=GUI.color;
    foreach(var p in lookShades){GUI.color=p.ink;GUI.DrawTexture(p.r,p.tex);}
    lookPieces.Sort(LookByFeet);foreach(var p in lookPieces){GUI.color=p.ink;GUI.DrawTexture(p.r,p.tex);}lookSprites+=lookPieces.Count;
    GUI.color=keep;Lap.To(7);
    foreach(var c in cur){DrawTileUpper(c.source,c.t,c.visible,c.i,c.j,c.sx,c.sy,s);DrawTileFolk(c.source,c.t,c.visible,c.sx,c.sy,s);}
    Lap.To(8);FlushAmbientRow(cur[0].j);
   }
   var swap=cur;cur=next;next=swap;
  }
  // A border running through woodland is drawn again, fainter, over the crowns, so it reads as one line (ChatGPT's review:
  // pieces of it showed between the trees like something missing).
  Lap.To(16);foreach(var c in lookBorderCells)DrawBorder(c.source,c.t,c.visible,TileRect(c.sx,c.sy,s),.5f);bordersDue.Clear();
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
   DrawTileGround(source,t,visible,i,j,sx,sy,s,frame,false,false);
   int high=0;if(t.owner>=0&&t.owner<nations.Length)for(int k=0;k<6;k++)
   {
    var beside=world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(beside!=null&&beside.seen&&world.KnownOwner(beside)==t.owner)continue;
    int bt=IsoKnownTerrain(beside);if(t.terrain!=1&&bt!=1&&t.terrain!=2&&bt!=2)continue;
    high|=1<<k;
   }
   if(high!=0)lookBorderCells.Add(new LookCell{source=source,t=t,visible=visible,i=i,j=j,sx=sx,sy=sy});
   row.Add(new LookCell{source=source,t=t,visible=visible,i=i,j=j,sx=sx,sy=sy});
  }
  return at;
 }
 // The tile whose scenery is being laid (LookBegin): its place, which of its sides the player knows to be water, and the towns
 // known on the tiles round it. Owner's play report, 13 Dec 2026, night: trees stood in the sea where a wood met the coast (the
 // coast wanders into the land tile), and the trees of the tiles round a town stood among its houses (a town is wider than its
 // tile). A piece keeps LookShoreRoom design pixels inside every watery side, and one that would stand in a town is left out.
 float lookAtX,lookAtY,lookAtS;int lookWet,lookTowns;readonly float[] lookTownX=new float[6],lookTownY=new float[6],lookTownRx=new float[6],lookTownRy=new float[6];
 const float LookShoreRoom=13f;internal int lookShoreMoves,lookTownDrops;ShoreMask lookSea;/* desert pieces other than dunes ask it (DuneRoom.cs) */
 // Whether the player knows a town or colony to stand on this tile: their own, one in sight, or one remembered under the mist.
 // Never from a town they have not seen (ChatGPT's review).
 bool LookTownKnown(Tile n,bool visible){if(n==null)return false;int cell=n.y*world.Width+n.x;City here;Colony settled;return viewCities.TryGetValue(cell,out here)&&(here.owner==0||visible)||!visible&&n.seen&&!string.IsNullOrEmpty(n.rememberedCity)||viewColonies.TryGetValue(cell,out settled)&&(settled.owner==0||visible);}
 void LookBegin(Tile source,Tile t,float sx,float gy,float s)
 {
  lookAtX=sx;lookAtY=gy;lookAtS=s;lookWet=0;lookTowns=0;
  for(int k=0;k<6;k++)
  {
   var n=world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(n==null)continue;int nt=IsoKnownTerrain(n);if(nt>=0&&PixelArt.IsWater(nt)&&t.terrain!=19)lookWet|=1<<k;
   bool vis=world.Visible(n.x,n.y);if(!LookTownKnown(n,vis))continue;float nx=sx+2*LookEdgeX[k]*s,ny=gy+2*LookEdgeY[k]*s;City c;
   Rect r=viewCities.TryGetValue(n.y*world.Width+n.x,out c)&&(c.owner==0||vis)&&nt!=7?LookTownRect(c,nx,ny,s):new Rect(nx-30*s,ny-36*s,60*s,52*s);
   lookTownX[lookTowns]=r.center.x;lookTownY[lookTowns]=r.yMax-r.width*.27f;lookTownRx[lookTowns]=r.width*.47f;lookTownRy[lookTowns]=r.width*.29f;lookTowns++;
  }
 }
 // The city screen's land view (owner's play report, 13 Dec 2026, night: it "still shows the old artwork"): its tiles are drawn
 // by rows as the map's are. The caller draws all the ground and notes its tiles (LookCityCell); then LookCityLand lays the roads,
 // the shade over land outside the city's own, and the scenery row by row.
 readonly List<LookCell> lookCityA=new List<LookCell>(),lookCityB=new List<LookCell>();
 void LookCityCell(Tile source,Tile t,bool visible,int i,int j,float sx,float sy){lookCityB.Add(new LookCell{source=source,t=t,visible=visible,i=i,j=j,sx=sx,sy=sy});}
 void LookCityLand(City c,float s,float cx,float cy,Rect view,int around)
 {
  foreach(var g in lookCityB)DrawTileRoad(g.source,g.t,g.visible,TileRect(g.sx,g.sy,s));foreach(var g in lookCityB)DrawTileLife(g.source,g.t,g.visible,g.i,g.j,g.sx,g.sy,s);/* the mill stands on its road */DrawCityShade(c,s,cx,cy,view,around);lookCityA.Clear();
  for(int n=0;n<=lookCityB.Count;n++)
  {
   if(lookCityA.Count>0&&(n==lookCityB.Count||lookCityB[n].j!=lookCityA[0].j))
   {
    lookPieces.Clear();lookShades.Clear();lookPhase=1;
    try{foreach(var g in lookCityA)DrawTileUpper(g.source,g.t,g.visible,g.i,g.j,g.sx,g.sy,s);}finally{lookPhase=0;}
    var keep=GUI.color;foreach(var p in lookShades){GUI.color=p.ink;GUI.DrawTexture(p.r,p.tex);}
    lookPieces.Sort(LookByFeet);foreach(var p in lookPieces){GUI.color=p.ink;GUI.DrawTexture(p.r,p.tex);}GUI.color=keep;
    foreach(var g in lookCityA)DrawTileUpper(g.source,g.t,g.visible,g.i,g.j,g.sx,g.sy,s);lookCityA.Clear();
   }
   if(n<lookCityB.Count)lookCityA.Add(lookCityB[n]);else lookCityB.Clear();
  }
 }
 /* lift: how far up the page the ground is raised there (a hill) */bool LookPut(Texture2D tex,float cx,float feet,float w,float sink=.05f,float lift=0){if(tex==null)return false;float h=w*tex.height/Mathf.Max(1,tex.width);
  if(lookAtS>0&&w<=70*lookAtS)
  {
   if(lookWet!=0){float dx=(cx-lookAtX)/lookAtS,dy=(feet-lookAtY)/lookAtS;for(int k=0;k<6;k++){if((lookWet&(1<<k))==0)continue;float ex=LookEdgeX[k],ey=LookEdgeY[k],len=Mathf.Sqrt(ex*ex+ey*ey),p=(dx*ex+dy*ey)/len,most=len-LookShoreRoom;if(p>most){dx-=(p-most)*ex/len;dy-=(p-most)*ey/len;lookShoreMoves++;}}cx=lookAtX+dx*lookAtS;feet=lookAtY+dy*lookAtS;}
   if(lookSea!=null){float dx=(cx-lookAtX)/lookAtS,dy=(feet-lookAtY)/lookAtS,dw=w/lookAtS,dh=h/lookAtS;if(lookSea.Wet(dx-dw*.42f,dy-dh*.6f,dx+dw*.42f,dy+dh*sink+2)){duneShoreDrops++;return false;}}
   for(int n=0;n<lookTowns;n++){float ax=(cx-lookTownX[n])/lookTownRx[n],ay=(feet-lookTownY[n])/lookTownRy[n],by=(feet-h*.45f-lookTownY[n])/lookTownRy[n];if(ax*ax+ay*ay<1||ax*ax+by*by<1){lookTownDrops++;return false;}}
  }
  lookPieces.Add(new LookPiece{r=new Rect(cx-w/2,feet-h+h*sink-lift,w,h),tex=tex,feet=feet,ink=GUI.color});return true;}
 void LookShade(float cx,float cy,float w,float h,float strength){var k=GUI.color;lookShades.Add(new LookPiece{r=new Rect(cx-w/2,cy-h/2,w,h),tex=IsoPicture(4,8,0),ink=new Color(0,0,0,strength*k.a)});}

 // ---------- scenery ----------
 // Whether this tile's own scenery is the new look's (woodland, mountains, groves on grassland). While a row is gathered the pieces
 // are queued; in the usual phase the tile's falling leaves, birds and snow plumes are added, as DrawScenery does.
 bool LookScenery(Tile source,Tile t,int i,int j,float sx,float gy,float s,bool visible)
 {
  if(LookArt("wood-0")==null)return false;
  if(HushScenery(t)){if(!LookTownKnown(source,visible)&&lookPhase==1){LookBegin(source,t,sx,gy,s);try{LookHushed(source,t,sx,gy,s);}finally{lookAtS=0;lookTowns=0;lookWet=0;lookSea=null;}}return true;}// HushedMap.cs
  bool wood=LookWooded(t.terrain),bog=t.terrain==9,hill=t.terrain==2,crag=t.terrain==18,peak=t.terrain==5,grove=t.terrain==0&&GroveVariant(t.x,t.y)<4,dry=t.terrain==16,sand=t.terrain==3,steppe=t.terrain==20,waste=t.terrain==10&&LookArt("waste-0")!=null,volcano=LookVolcanoHere(source,t),glacier=LookGlacierHere(t);
  // A gateway in woodland keeps the wood behind it, in the new trees (owner's play report, 13 Dec 2026, night: the old cut-out
  // trees round a gateway were in the old style); on other land it stands on its own ground as before.
  bool gate=source.gateLink>0;if(gate&&!wood)return false;
  if(volcano&&source.realm==Infernal.Realm&&!MagmaCone(source)){if(lookPhase!=1&&visible&&t.seen&&ambientPass&&!LookTownKnown(source,visible))MagmaLife(t,sx,gy,s);return true;}/* flat magma (MagmaFields.cs) */
  if(!wood&&!bog&&!hill&&!crag&&!peak&&!grove&&!dry&&!sand&&!steppe&&!waste&&!volcano&&!glacier)return false;
  // Nothing grows on a town's tile (owner, the same report: "trees should not be able to occupy a city tile").
  // A hill keeps standing under a town (owner, 14 Dec 2026: "the hill should remain and the city should adapt to the hill"): a
  // town in sight, or the player's own, is drawn as a hill town, hill and all (LookTownArt); under a town only remembered
  // through the mist, which has no such picture, the hill itself is drawn.
  if(LookTownKnown(source,visible))return true;/* a hill under a town is drawn all the same, by ReliefPiece */
  if(lookPhase==1)
  {
   LookBegin(source,t,sx,gy,s);
   try{if(volcano)LookVolcano(t,sx,gy,s);else if(glacier)LookGlacier(t,sx,gy,s);else if(wood)LookForest(t,sx,gy,s,gate);else if(bog)LookMarsh(t,sx,gy,s);else if(hill)LookHill(source,t,sx,gy,s);else if(crag)LookCrag(t,sx,gy,s);else if(peak)LookPeak(t,sx,gy,s);else if(dry)LookSavanna(t,sx,gy,s);else if(sand){if(t.oldWay==0||(t.x*7+t.y*3&3)==0)LookDesert(t,sx,gy,s);/* most dunes keep off an old highway, or it could not be followed (OldRoads.cs) */}else if(steppe)LookSteppe(t,sx,gy,s);else if(waste)LookWaste(t,sx,gy,s);else LookGrove(t,sx,gy,s);}
   finally{lookAtS=0;lookTowns=0;lookWet=0;lookSea=null;}
   return true;
  }
  if(visible&&t.seen&&ambientPass&&!grove&&!hill&&!crag&&!gate&&!dry&&!sand&&!steppe&&!waste){lookBarePeak=peak&&LookPeakStyle(t)==1;DrawAirLife(peak?LookPeakRect(t,sx,gy,s):volcano?LookVolcanoRect(t,sx,gy,s):new Rect(sx-32*s,gy-40*s,64*s,64*s),t,i,j,s);lookBarePeak=false;}
  return true;
 }
 // ---------- styles (fourth batch) ----------
 // Owner, 13 Dec 2026: "there should be multiple sprite styles for tiles i.e. hills, deserts, mountains, steppes". A style is
 // chosen by climate first and by region second, so a whole range or stretch of desert shares one and styles never mix tile by
 // tile. Climate is read from the land the player knows round the tile (never from land not yet seen, ChatGPT's review): dry
 // beside desert, savanna, dry steppe or wasteland; cold beside tundra, arctic forest or ice, which wins a tie; in the heart
 // of a range, where every neighbour is mountain, the ring beyond is asked. The Ashen Waste and the Infernal Depths are dry.
 internal HashSet<string> lookStyleLog;internal bool lookBarePeak;
 void LookStyle(string kind){if(lookStyleLog!=null)lookStyleLog.Add(kind);}
 static int LookClimateVote(int nt){return nt==3||nt==16||nt==20||nt==10?1:nt==8||nt==13||nt==14||nt==15?2:0;}
 // The world a tile is in, from the map itself: the copy drawn for land under the mist does not carry it.
 int LookRealm(Tile t){var at=world.At(t.x,t.y);return at==null?0:at.realm;}
 int LookClimate(Tile t)
 {
  if(LookRealm(t)==3&&PixelArt.Skin==2)return 0;/* the Depths in their own look: black glass and basalt, not desert sandstone */if(LookRealm(t)==2||LookRealm(t)==3)return 1;int dry=0,cold=0,land=0;
  // Owner report, 22 Dec 2026: one dry tile beside a hill no longer makes it desert sandstone; half the land beside it must be dry.
  for(int k=0;k<6;k++){int nt=IsoKnownTerrain(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]));if(nt>=0&&nt!=5&&nt!=2&&!World.WetForChecks(nt))land++;int v=LookClimateVote(nt);if(v==1)dry++;else if(v==2)cold++;}
  if(land==0&&dry==0&&cold==0)for(int k=0;k<6;k++){var a=world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);if(a==null)continue;
   for(int e=0;e<2;e++){int d=(k+e)%6,nt=IsoKnownTerrain(world.Step(a.x,a.y,World.HexDi[d],World.HexDj[d])),v=LookClimateVote(nt);if(nt>=0&&nt!=5&&nt!=2&&!World.WetForChecks(nt))land++;if(v==1)dry++;else if(v==2)cold++;}}
  return cold>0&&cold>=dry?2:dry>0&&dry*2>=land?1:0;
 }
 // A slow value of the place, the same for tiles near each other: which of a climate's styles a region has.
 static float LookMood(Tile t,float ox,float oy){return Mathf.PerlinNoise(t.x*.09f+ox,t.y*.09f+oy);}
 // Hills: snowy in the cold, ochre sandstone in dry country; elsewhere gentle grassy downs in some regions and the mountains'
 // grey rock under grass in others (always the rock in the Stonehold Deeps).
 string LookHillKind(Tile t){int c=LookClimate(t);return c==2?"hillsnow-":c==1?"hilldry-":LookRealm(t)!=7&&LookMood(t,21.3f,5.9f)>.52f?"down-":"hill-";}
 // Mountains: 0 grey rock and snow, 1 bare red desert rock with no snow, 2 grey with pines on the lower slopes.
 // Owner report, 22 Dec 2026: a red mountain stood beside a grey one in green country, because one dry tile beside a peak
 // was enough to make it desert rock. A whole range (up to LookRangeMost peaks joined together) now has one rock, chosen by
 // the land the player knows round all of it: red only where most of that land is dry, snow-grey where cold land is at least
 // a third of it and no less than the dry. A longer range is judged peak by peak over the land within two tiles.
 const int LookRangeMost=30;readonly Dictionary<int,int> lookRangeRock=new Dictionary<int,int>();int lookRangeTurn=-1,lookRangeFrame=-1000;
 internal void LookRangesForget(){lookRangeRock.Clear();}
 // 0 temperate, 1 dry, 2 cold, for the range this mountain belongs to.
 internal int LookRangeClimate(Tile t)
 {
  if(LookRealm(t)==3&&PixelArt.Skin==2)return 0;if(LookRealm(t)==2||LookRealm(t)==3)return 1;
  if(world.turn!=lookRangeTurn||Time.frameCount-lookRangeFrame>90||Time.frameCount<lookRangeFrame){lookRangeRock.Clear();lookRangeTurn=world.turn;lookRangeFrame=Time.frameCount;}
  int key=t.y*world.Width+t.x,got;if(lookRangeRock.TryGetValue(key,out got))return got;
  var range=new List<Tile>{t};var inRange=new HashSet<int>{key};bool whole=true;
  for(int n=0;n<range.Count&&whole;n++)for(int k=0;k<6;k++){var a=world.Step(range[n].x,range[n].y,World.HexDi[k],World.HexDj[k]);if(a==null||IsoKnownTerrain(a)!=5)continue;int c=a.y*world.Width+a.x;if(!inRange.Add(c))continue;if(range.Count>=LookRangeMost){whole=false;break;}range.Add(a);}
  int dry=0,cold=0,land=0;var asked=new HashSet<int>();
  if(whole){foreach(var m in range)for(int k=0;k<6;k++)LookRangeVote(world.Step(m.x,m.y,World.HexDi[k],World.HexDj[k]),inRange,asked,ref dry,ref cold,ref land);
   // A range ringed by water or by land not yet known: ask one ring further out.
   if(land==0)foreach(int c in new List<int>(asked)){var b=world.tiles[c];for(int k=0;k<6;k++)LookRangeVote(world.Step(b.x,b.y,World.HexDi[k],World.HexDj[k]),inRange,asked,ref dry,ref cold,ref land);}}
  else for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++)LookRangeVote(world.StepIn(t.x,t.y,dx,dy,2),null,asked,ref dry,ref cold,ref land);
  int rock=land==0?0:cold>=dry&&cold*3>=land?2:dry*2>land?1:0;
  if(whole)foreach(int c in inRange)lookRangeRock[c]=rock;else lookRangeRock[key]=rock;
  return rock;
 }
 void LookRangeVote(Tile a,HashSet<int> inRange,HashSet<int> asked,ref int dry,ref int cold,ref int land)
 {
  if(a==null)return;int c=a.y*world.Width+a.x;if(inRange!=null&&inRange.Contains(c)||!asked.Add(c))return;int nt=IsoKnownTerrain(a);
  if(nt<0||nt==5||World.WetForChecks(nt))return;land++;int v=LookClimateVote(nt);if(v==1)dry++;else if(v==2)cold++;
 }
 int LookPeakStyle(Tile t){int c=LookRangeClimate(t);return c==1?1:c==2||LookRealm(t)==7?0:LookMood(t,63.9f,27.5f)>.56f?2:0;}
 // Desert: a sand sea of dunes in some regions, mesas, buttes and arches in others, and between them open desert with thin
 // scrub, stones and the odd low dune. No cacti (the owner ruled them out) and no oasis (the rules give no water there). Nothing
 // grows in the Ashen Waste, so its scrub is left out.
 void LookDesert(Tile t,float sx,float gy,float s)
 {
  int h=LookHash(t.x,t.y,29);float mood=LookMood(t,47.1f,13.3f);bool barren=LookRealm(t)==2;
  if(mood<.42f||lookAllDunes/* "-lookDunes": every desert of a test picture is the sand sea */)
  {
   // Each dune in its own part of the tile and on dry land (DuneRoom.cs; owner, 24 Dec 2026).
   LookStyle("dunes");LookDunes(t,sx,gy,s);
   return;
  }
  lookSea=ShoreMaskOf(t);/* mesas, stones and scrub are left out where they would stand on the water (LookPut) */
  if(mood>.62f)
  {
   LookStyle("mesas");
   if(h%3!=0&&!t.road){float w=(34+(h>>15)%7)*s,dx=((h>>7)%7-3)*s,dy=(11+(h>>11)%4)*s;if(LookPut(LookArt("mesa-"+((h>>4)%3)),sx+dx,gy+dy,w,.03f))LookShade(sx+dx+w*.08f,gy+dy-w*.06f,w*.9f,w*.3f,.34f);/* no shadow of a mesa left out at the shore (ChatGPT's review) */}
   else LookPut(LookArt((h>>4)%2==0?"mesa-3":"mesa-5"),sx+(-10+(h>>7)%5)*s,gy+(7+(h>>11)%4)*s,26*s);
   if((h>>19)%3==0)LookPut(LookArt(barren?"mesa-3":"mesa-4"),sx+14*s,gy+12*s,19*s);
   return;
  }
  LookStyle("open desert");if(h%4==0)return;int pieces=h%4==3&&s>=.75f?2:1;
  for(int n=0;n<pieces;n++){int q=(h/4+n*3)%6;if(t.road&&(q==2||q==5))continue;int hh=LookHash(t.x,t.y,36+q);int pick=(hh>>5)%5;string name=pick<2?(barren?"mesa-3":"mesa-4"):pick==2?"dune-5":pick==3?"mesa-5":"mesa-3";
   // The picture keeps inside its own tile from side to side, so it cannot lie over the next tile's (ChatGPT's review).
   float pw=(name=="dune-5"?30f:22f)*(.88f+((hh>>20)%25)/100f),pxAt=Mathf.Clamp(LookSlotX[q]+(hh%9-4)*.9f,-31+pw/2,31-pw/2);
   LookPut(LookArt(name),sx+pxAt*s,gy+(LookSlotY[q]+((hh>>9)%7-3)*.8f)*s,pw*s);}
 }
 // Dry steppe: feather grass in some regions, low shrubs and flowers in others, stony ground with a rare wind-bent tree in the
 // rest; two or three pieces to a tile, like savanna, so it stays open country. The Hive Expanse keeps to golden grass.
 static readonly string[] LookGrassy={"steppe-0","steppe-1","steppe-0","steppe-5","steppe-0","steppe-1"},LookShrubby={"steppe-2","steppe-5","steppe-1","steppe-2","steppe-5","steppe-0"},LookStony={"steppe-3","steppe-0","steppe-3","steppe-4","steppe-5","steppe-3","steppe-0"};
 void LookSteppe(Tile t,float sx,float gy,float s)
 {
  float mood=LookMood(t,71.7f,33.1f);var set=LookRealm(t)==6||mood<.42f?LookGrassy:mood>.62f?LookStony:LookShrubby;LookStyle(set==LookGrassy?"feather grass":set==LookStony?"stony steppe":"shrub steppe");
  int count=s>=1f?3:2,h0=LookHash(t.x,t.y,83);
  for(int n=0;n<count;n++)
  {
   int q=(h0+n*2)%6;if(t.road&&(q==2||q==5))continue;int h=LookHash(t.x,t.y,90+q);string name=set[(h>>5)%set.Length];
   LookPut(LookArt(name),sx+(LookSlotX[q]+(h%9-4)*.9f)*s,gy+(LookSlotY[q]+((h>>9)%7-3)*.8f)*s,(name=="steppe-4"?19f:name=="steppe-3"?20f:24f)*s*(count==2?1.15f:1f)*(.85f+((h>>20)%30)/100f));
  }
 }
 // The kinds of wood drawn as a canopy: woodland, arctic forest, jungle and (third batch) mangrove.
 static bool LookWooded(int terrain){return terrain==1||terrain==13||terrain==11||terrain==19;}
 // Six places on a tile for a clump of trees, back to front, and the middle of each of the six edges (E, SE, SW, W, NW, NE).
 static readonly float[] LookSlotX={-17,15,-1,-19,14,1},LookSlotY={-9,-10,-2,6,7,12};
 static readonly int[] LookEdgeX={32,16,-16,-32,-16,16},LookEdgeY={0,15,15,0,-15,-15};
 static readonly int[][] LookSlots={new[]{0,1,5},new[]{0,1,3,4},new[]{0,1,2,3,4},new[]{0,1,2,3,4,5}};
 static readonly string[] LookConifer={"wood-0","wood-2","tree-0","tree-1","wood-0","wood-1"},LookLeafy={"wood-3","wood-4","tree-3","tree-4","wood-3","wood-1"},LookMixed={"wood-1","wood-3","wood-0","tree-2","wood-4","wood-2","tree-5","wood-1"};
 static readonly string[] LookSnowy={"snow-0","snow-1","snow-2","snow-4","snow-0","snow-2","snow-3","snow-1","snow-5"},LookJungle={"jungle-0","jungle-1","jungle-4","jungle-0","jungle-3","jungle-4","jungle-2","jungle-1","jungle-5"};
 static readonly string[] LookMangrove={"mangrove-0","mangrove-1","mangrove-3","mangrove-2","mangrove-4","mangrove-1","mangrove-5","mangrove-3"};
 // Savanna (third batch): mostly lone acacias and dry grass, here and there a clump or a baobab.
 static readonly string[] LookDry={"savanna-0","savanna-4","savanna-1","savanna-3","savanna-0","savanna-4","savanna-5","savanna-0","savanna-3","savanna-2","savanna-4"};
 static readonly string[] LookBog={"marsh-2","marsh-4","marsh-0","marsh-2","marsh-5","marsh-4","marsh-1","marsh-3","marsh-2","marsh-4"};
 // Arctic forest is snowy spruce, jungle its own trees; in woodland whole stretches are conifer, leafy or mixed.
 static readonly string[] LookBell={"fbell-0","fbell-1","fbell-2","ftree-0","fbell-3","fbell-4","fbell-5","ftree-5"},LookParasol={"fpara-0","fpara-1","ftree-1","fpara-2","fpara-3","fpara-4","ftree-6","fpara-5"},LookLace={"flace-0","flace-1","flace-2","ftree-2","flace-3","flace-4","flace-5","ftree-7"};
 static string[] LookWoodSet(int terrain,int x,int y){if(PixelArt.Skin==1&&terrain==1){int kind=World.FantasyWoodAt(x,y);return kind==0?LookBell:kind==1?LookParasol:LookLace;}if(terrain==13)return LookSnowy;if(terrain==11)return LookJungle;if(terrain==19)return LookMangrove;float mood=Mathf.PerlinNoise(x*.11f+3.7f,y*.11f+9.1f);return mood<.38f?LookConifer:mood>.6f?LookLeafy:LookMixed;}
 static bool LookSmallClump(string name){return name[0]=='t'||name.StartsWith("ftree")||name=="snow-5"||name=="jungle-5"||name=="mangrove-5";}
 readonly bool[] lookOpen=new bool[6];readonly int[] lookNear=new int[6];
 // Woodland as a canopy: three to six clumps a tile (fewer when zoomed out), leaning over the tile's edge where the neighbour is
 // woodland too and drawn in from an open edge, so the wood's outline is ragged. Whole stretches are conifer, leafy or mixed.
 void LookForest(Tile t,float sx,float gy,float s,bool town)
 {
  int[] slots=LookSlots[s>=1.5f?3:s>=1f?2:s>=.75f?1:0];float grow=slots.Length==3?1.16f:1f;
  string[] set=LookWoodSet(t.terrain,t.x,t.y);
  for(int k=0;k<6;k++){int nt=IsoKnownTerrain(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]));lookNear[k]=nt;lookOpen[k]=!LookWooded(nt);}
  // Not a carpet (ChatGPT's review): here and there a glade, where a tile keeps about half its clumps, and one tile in four
  // loses a clump; clumps differ in size by a third.
  bool glade=Mathf.PerlinNoise(t.x*.41f+11.3f,t.y*.41f+5.9f)>.62f;int tileHash=LookHash(t.x,t.y,31),drop=slots.Length>3&&tileHash%4==0?slots[(tileHash>>3)%slots.Length]:-1;
  foreach(int q in slots)
  {
   if(town&&q>1)continue;// behind the town only
   if(t.road&&(q==2||q==5))continue;// the trail stays in sight down the middle
   int h=LookHash(t.x,t.y,q);if(!town&&(q==drop||glade&&(h>>9)%2==0))continue;float px=LookSlotX[q]+(h%9-4)*.9f,py=LookSlotY[q]+((h>>4)%7-3)*.8f;
   int edge=0;float best=-1e9f;for(int k=0;k<6;k++){float d=px*LookEdgeX[k]+py*1.6f*LookEdgeY[k];if(d>best){best=d;edge=k;}}
   if(town){px*=1.25f;py-=4;}
   else if(lookOpen[edge]){if(q!=2&&(h>>8)%2==0)continue;px*=.7f;py*=.7f;}
   // Where two kinds of wood meet, each lends the other some of its trees, so the line between them is not a tile's edge.
   var use=set;if(!lookOpen[edge]&&lookNear[edge]!=t.terrain&&(h>>13)%5<2)use=LookWoodSet(lookNear[edge],t.x,t.y);
   string name=use[(h>>11)%use.Length];if((use==LookLeafy||use==LookMixed)&&(h>>16)%13==0)name="wood-5";
   float w=(LookSmallClump(name)?27f:use==LookJungle?46f:43f)*s*grow*(.82f+((h>>20)%34)/100f);
   LookPut(LookArt(name),sx+px*s,gy+py*s,w);
  }
 }
 // Wasteland (fifth batch; owner: "wasteland and dead trees not inkeeping with new art style"): dead and charred trees, ash-grey
 // boulders, cracked earth, bones and rock spires, two or three to a tile and well apart, so it stays open, dead country.
 static readonly string[] LookAsh={"waste-0","waste-3","waste-2","waste-1","waste-3","waste-5","waste-0","waste-4","waste-2"};
 void LookWaste(Tile t,float sx,float gy,float s)
 {
  int count=s>=1f?3:2,h0=LookHash(t.x,t.y,97);
  for(int n=0;n<count;n++)
  {
   int q=(h0+n*2)%6;if(t.road&&(q==2||q==5))continue;int h=LookHash(t.x,t.y,104+q);string name=LookAsh[(h>>5)%LookAsh.Length];
   float w=name=="waste-0"||name=="waste-1"?27f:name=="waste-5"?19f:name=="waste-4"?17f:23f;
   LookPut(LookArt(name),sx+(LookSlotX[q]+(h%9-4)*.9f)*s,gy+(LookSlotY[q]+((h>>9)%7-3)*.8f)*s,w*s*(count==2?1.15f:1f)*(.85f+((h>>20)%30)/100f));
  }
 }
 // The lone trees of grassland, as two small clumps of the same trees.
 void LookGrove(Tile t,float sx,float gy,float s)
 {
  int h=LookHash(t.x,t.y,7);string[] kinds={"tree-3","tree-4","tree-2","tree-5","tree-3","tree-0"};
  LookPut(LookArt(kinds[h%6]),sx+(-10+(h>>4)%7)*s,gy+(-4+(h>>8)%5)*s,(21+(h>>12)%5)*s);
  if((h>>16)%3!=0)LookPut(LookArt(kinds[(h>>18)%6]),sx+(8+(h>>21)%7)*s,gy+(5+(h>>24)%5)*s,(19+(h>>27)%5)*s);
 }
 // Savanna (owner, 13 Dec 2026: "savanah does not match the new aesthetic"): two or three acacias, thorn and dry grass to a
 // tile, well apart, so it reads as open country with trees and never as a wood.
 void LookSavanna(Tile t,float sx,float gy,float s)
 {
  int count=s>=1f?3:2,h0=LookHash(t.x,t.y,61);
  for(int n=0;n<count;n++)
  {
   int q=(h0+n*2)%6;if(t.road&&(q==2||q==5))continue;int h=LookHash(t.x,t.y,70+q);string name=LookDry[(h>>5)%LookDry.Length];
   float w=name=="savanna-4"?24f:name=="savanna-0"?27f:name=="savanna-2"?26f:30f;
   LookPut(LookArt(name),sx+(LookSlotX[q]+(h%9-4)*.9f)*s,gy+(LookSlotY[q]+((h>>4)%7-3)*.8f)*s,w*s*(count==2?1.15f:1f)*(.85f+((h>>20)%30)/100f));
  }
 }
 // Bog: willows, swamp trees, reeds and rushes, thinner than a wood so the wet ground shows between them.
 void LookMarsh(Tile t,float sx,float gy,float s)
 {
  int count=s>=1f?4:s>=.75f?3:2,h0=LookHash(t.x,t.y,41);
  for(int n=0;n<count;n++)
  {
   int q=(h0+n*5)%6;if(t.road&&(q==2||q==5))continue;int h=LookHash(t.x,t.y,50+q);string name=LookBog[(h>>5)%LookBog.Length];
   bool tree=name=="marsh-0"||name=="marsh-1"||name=="marsh-3"||name=="marsh-5";
   LookPut(LookArt(name),sx+(LookSlotX[q]+(h%9-4)*.9f)*s,gy+(LookSlotY[q]+((h>>4)%7-3)*.8f)*s,(tree?31f:23f)*s*(count==2?1.15f:1f)*(.85f+((h>>20)%30)/100f));
  }
 }
 // The rocky coastline: two or three outcrops of the foothills' rock (its old stone stacks were in the old style).
 void LookCrag(Tile t,float sx,float gy,float s)
 {
  int h=LookHash(t.x,t.y,23);float[] px={-13,12,-1},py={-5,2,10};
  for(int k=0;k<3;k++){if(k==2&&(h&1)==0)continue;LookPut(LookArt("foot-"+((h>>(3+k*4))%6)),sx+(px[k]+(h>>(15+k*3))%5-2)*s,gy+(py[k]+(h>>(24+k))%3)*s,(k==2?24:29)*s*(s<=.5f?1.15f:1f));}
 }
 // Hills are raised land, not pictures (owner, 17 Dec 2026): HillRelief.cs and HillReliefMap.cs, with LookHill.
 // Mountains as a range: the picture follows how many of the six neighbours are mountain too. In the heart of a range a towering
 // snowy peak; along its flanks peaks, massifs and here and there lower rock; a lone mountain a single peak. Foothill rocks where
 // open land lies to the south, and a soft shadow to the south-east (the light is from the north-west everywhere).
 // Taller since the owner's review (13 Dec 2026: "the mountains should be taller"): the peak pictures stand about as high as they
 // are wide, where the massifs of the first batch are three quarters as high.
 internal const float LesserPeakAlone=.96f,LesserPeakEnd=1.08f;/* tile widths; a full peak is 1.4 to 1.62, a hill about 1 and low */
 internal const float MountAlone=1.26f,MountEnd=1.36f;/* the painted lesser mountains are low and broad: about 1.8 wide to 1 high, so about .7 of a tile high */
 int LookPeakKin(Tile t){int m=0;for(int k=0;k<6;k++)if(IsoKnownTerrain(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]))==5)m++;return m;}
 void LookPeakPlan(Tile t,float s,out string name,out float w,out float dx,out float dy)
 {
  int m=LookPeakKin(t),h=LookHash(t.x,t.y,11);bool far=s<=.5f;
  // 2 a towering peak, 1 a massif, 0 low rock (one flank tile in four; never zoomed out, where snowy peaks read better).
  // A lesser mountain (owner, 19 Dec 2026: "something inbetween a hill and the current mountain"): a mountain standing alone, or
  // the last one at the end of a range, is the peak picture at about three quarters of the size, so a range rises from its ends
  // and a lone mountain no longer towers over the hill beside it. Drawing only: it is a mountain in every rule.
  bool lesser=m<=1;
  int kind=m>=3||lesser?2:(h&3)==0&&!far?0:(h&4)==0?2:1;
  // The style (fourth batch): desert mountains are bare red rock at every size; pine-clad ones keep the low grey rock.
  int style=LookPeakStyle(t),pick=(h>>3)&3;
  // Owner, 23 Dec 2026: "a small snow topped mountain surrounded by green lush hills doesnt make any sense". A lesser mountain is
  // too low for snow where the land round it is not cold: there it is bare grey rock with pines on its ledges.
  if(lesser&&style==0&&LookRangeClimate(t)!=2&&LookRealm(t)!=7)style=2;
  float tall=m>=4?1.62f:m==3?1.5f:m==0?LesserPeakAlone:m==1?LesserPeakEnd:1.4f;
  name=style==1?"peakdry-"+pick:style==2&&kind!=0?"peakpine-"+pick:(kind==2?"peak-":kind==1?"massif-":"ridge-")+pick;
  w=64*s*(style==1?(kind==2?tall*.94f:kind==1?1.3f:1.14f):style==2&&kind!=0?(kind==2?tall:1.34f):kind==2?tall:kind==1?1.56f:1.36f)*(.94f+((h>>6)%13)/100f)*(far?1.1f:1f);dx=((h>>10)%7-3)*s;dy=(15+(h>>14)%4)*s;
  // Its own pictures since the owner said "Paint a new one" (19 Dec 2026): low, broad mountains in the three styles (`mount-`,
  // `mountdry-`, `mountpine-`). Without the picture (an older build's art) the smaller peak above stands in.
  if(lesser){string mount=(style==1?"mountdry-":style==2?"mountpine-":"mount-")+pick;if(LookArt(mount)!=null){name=mount;w=64*s*(m==0?MountAlone:MountEnd)*(.95f+((h>>6)%11)/100f)*(far?1.1f:1f);dy=(17+(h>>14)%3)*s;}}
 }
 Rect LookPeakRect(Tile t,float sx,float gy,float s){string name;float w,dx,dy;LookPeakPlan(t,s,out name,out w,out dx,out dy);var tex=LookArt(name);float h=tex==null?w:w*tex.height/tex.width;return new Rect(sx+dx-w/2,gy+dy-h,w,h);}
 void LookPeak(Tile t,float sx,float gy,float s)
 {
  string name;float w,dx,dy;LookPeakPlan(t,s,out name,out w,out dx,out dy);
  LookShade(sx+dx+w*.1f,gy+dy-w*.06f,w*1.02f,w*.36f,.5f);
  LookPut(SoftFoot(LookArt(name)),sx+dx,gy+dy,w,.07f);/* its foot thins out into the ground (MountainFoot.cs) */
  int h=LookHash(t.x,t.y,13);bool bare=name.StartsWith("peakdry")||name.StartsWith("mountdry");LookStyle(bare?"peakdry-":name.StartsWith("peakpine")||name.StartsWith("mountpine")?"peakpine-":"peak-");
  for(int side=0;side<2;side++)
  {
   int k=side==0?1:2,nt=IsoKnownTerrain(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]));
   if(nt<0||nt==5||nt==17||PixelArt.IsWater(nt)||LookPeakKin(t)>1&&(h>>(side*5))%3==0)continue;/* a lesser mountain always has rocks at both ends of its foot */
   LookPut(LookArt(bare?"mesa-3":"foot-"+((h>>(8+side*4))%6)),sx+(side==0?19:-19)*s+((h>>(16+side*3))%5-2)*s,gy+(19+(h>>(22+side*2))%3)*s,(25+(h>>(26+side))%5)*s*(LookPeakKin(t)<=1?.8f:1f));
  }
 }

 // ---------- towns ----------
 // A town's picture follows its owner's age, as the old town pictures do (CityVisualEra: before bronze a camp of hide tents or
 // a village of thatched huts; from bronze to iron mud brick, tiled roofs and temples; from feudalism the blue-roofed towns of the
 // first batch). Owner's review, 13 Dec 2026: "this look isnt suitable for the prehistoric ancient times. its more suited for the
 // medieval times". Later ages have no pictures of their own yet and keep the medieval ones.
 // A walled picture only for a town that has walls: a palisade to size 3, a walled town to 7, a great walled city above.
 // Every town picture has its own earth, paving or cobbles between the buildings (owner: no grass between them).
 // Late ages (owner, 14 Dec 2026: "what would a late game city look like?"): from the Industrial Age a town is brick terraces,
 // mills and chimneys; from the Modern Age (and in the Dimensional Age) concrete, glass towers and asphalt. The age is the
 // owner's completed ages (World.Era), remembered for the turn; lookLateTest is for the screen tests only.
 [System.NonSerialized] internal int lookLateTest=-1;int[] lookLateOf;int lookLateTurn=-1;World lookLateWorld;
 int LookLateAge(int owner){if(lookLateTest>=0)return lookLateTest;if(owner<0||owner>=world.civCount)return 0;if(lookLateOf==null||lookLateWorld!=world||lookLateOf.Length!=world.civCount||lookLateTurn!=world.turn){lookLateWorld=world;lookLateOf=new int[world.civCount];for(int o=0;o<lookLateOf.Length;o++)lookLateOf[o]=-1;lookLateTurn=world.turn;}
  if(lookLateOf[owner]<0){int e=world.Era(owner);lookLateOf[owner]=e>=4?2:e>=3?1:0;}return lookLateOf[owner];}
 internal static string lookAgeTest;/* screen tests: one age for every town */string LookAgeName(int owner){if(lookAgeTest!=null)return lookAgeTest;int era=CityVisualEra(owner),late=LookLateAge(owner);return late==2&&LookArt("modern-open-0")!=null?"modern-":late>=1&&LookArt("industrial-open-0")!=null?"industrial-":era<=0?"dawn-":era<=2?"classic-":"";}
 internal string LookTownName(City c){string own=LookAgeName(c.owner),age=TownFormAge(c.owner,own),head=TownHead(c.owner,own);if(head!="")return head+own+(c.walls?"walled-":"open-")+(c.pop<=3?0:c.pop<=7?1:2);bool early=age=="dawn-"||age=="classic-"||own=="classic-";if(age==""&&own=="classic-"&&c.walls)return "walled-0";/* the north's Classical towns: timber houses behind a palisade, never the medieval castle */
  if(c.walls)return age+(c.pop<=3?"walled-0":c.pop<=7?"walled-1":"walled-2");return age+(c.pop<=3?"open-0":c.pop<=7||early?"open-1":"open-2");}
 // A town on a hill is separate buildings standing on the hill as it is (DrawHillTown in HillReliefMap.cs; owner, 17 Dec 2026:
 // "is doesnt make sense that when creating a city on a hill, why the hill gets larger"). It used to be one picture of a town on a
 // crag of its own (hilltown-*, 14 Dec), which was larger than the hill it replaced. LookHillTownName only names the town's look.
 internal string LookHillTownName(City c){return "hilltown-"+LookTownName(c);}
 internal bool LookHillTown(City c){if(c==null||!ReliefOn)return false;var at=world.At(c.x,c.y);return at!=null&&at.terrain==2;}
 Texture2D LookTownArt(City c){return Dressed(LookTownName(c),c.owner);}
 // A town is never wider than its own tile (owner, 20 Dec 2026: "the scale of the cities sprite are too big ... the size of the
 // sprite is greater than the area of a map tile"). Until then a large walled town was drawn 1.5 tiles wide, and 1.83 when
 // zoomed out. The three sizes still read as small, middling and large; roofs and towers may stand above the tile, the ground
 // the town covers may not leave it.
 float LookTownWidth(City c){return c.walls?(c.pop<=3?.66f:c.pop<=7?.80f:.92f):(c.pop<=3?.60f:c.pop<=7?.76f:.88f);}
 // The same share of its tile at every zoom. A hill town keeps to its own tile, which never changes size.
 Rect LookTownRect(City c,float sx,float gy,float s){if(LookHillTown(c))return new Rect(sx-30*s,gy-42*s,60*s,60*s);var art=LookTownArt(c);if(art==null)return SettlementRect(sx,gy,s);float w=64*s*LookTownWidth(c),h=w*art.height/art.width,bottom=gy+Mathf.Min(w*.27f,30*s);return new Rect(sx-w/2,bottom-h,w,h);}
 Rect TownRect(City c,float sx,float gy,float s){return LookOnMap?LookTownRect(c,sx,gy,s):SettlementRect(sx,gy,s);}
 // The name plate hangs 24 units below this height; under a larger town it moves down with the town's foot.
 float TownPlateY(City c,float sx,float gy,float s){return LookOnMap?Mathf.Max(gy,LookTownRect(c,sx,gy,s).yMax-21*s):gy;}
 // The new town picture on a soft shadow, in the rectangle the caller chose. False when the look is off or the art is missing.
 bool DrawLookTown(City c,Rect r)
 {
  if(!LookOnMap)return false;var art=LookTownArt(c);if(art==null)return false;
  var keep=GUI.color;GUI.color=new Color(0,0,0,.55f*keep.a);GUI.DrawTexture(new Rect(r.x+r.width*.02f,r.yMax-r.width*.4f,r.width*1.08f,r.width*.44f),IsoPicture(4,8,0));GUI.color=keep;
  DrawSharp(r,art);lookSprites++;return true;
 }
}}
namespace ParadigmRealm{
 // The volcano as a painted picture (owner, 22 Dec 2026: "it looks like two different art styles ... the hill is obscuring a
 // volcano"). Mountains had pictures in the new look and the volcano did not: it was still the cone painted into the ground, so
 // the raised hills beside it (HillRelief.cs counts it as high ground) were painted over it. It now stands on its tile as a lone
 // mountain does, in the row order, so only land in front of it can cover it; the ground under it is plain rock
 // (PixelArt.VolcanoPainted). The Depths' Magma fields share the terrain number: flat magma, and the same picture on a few of their tiles (MagmaFields.cs, 1 Jan 2027).
 public partial class RealmGame{
  internal const float VolcanoWide=1.22f;/* tile widths: a little under a lone mountain (MountAlone 1.26) */
  int lookVolcanoArt=-1;
  bool LookVolcanoReady(){if(lookVolcanoArt<0){lookVolcanoArt=LookArt("volcano-0")!=null?1:0;PixelArt.VolcanoPainted=lookVolcanoArt==1;}return lookVolcanoArt==1;}
  bool LookVolcanoHere(Tile source,Tile t){return t.terrain==17&&LookOnMap&&LookVolcanoReady();}
  void LookVolcanoPlan(Tile t,float s,out Texture2D tex,out float w,out float dx,out float dy){int h=LookHash(t.x,t.y,17);tex=LookArt("volcano-"+(h&1))??LookArt("volcano-0");w=64*s*VolcanoWide*(.95f+((h>>6)%11)/100f)*(s<=.5f?1.1f:1f);dx=((h>>10)%5-2)*s;dy=(17+(h>>14)%3)*s;}
  Rect LookVolcanoRect(Tile t,float sx,float gy,float s){Texture2D tex;float w,dx,dy;LookVolcanoPlan(t,s,out tex,out w,out dx,out dy);float h=tex==null?w:w*tex.height/tex.width;return new Rect(sx+dx-w/2,gy+dy-h+h*.02f,w,h);}
  void LookVolcano(Tile t,float sx,float gy,float s){Texture2D tex;float w,dx,dy;LookVolcanoPlan(t,s,out tex,out w,out dx,out dy);LookShade(sx+dx+w*.1f,gy+dy-w*.06f,w*1.02f,w*.36f,.5f);LookPut(tex,sx+dx,gy+dy,w,.02f);}
  // The glacier as a painted picture (owner, 22 Dec 2026: "glacier art style need changing as well"): an ice tongue between snowy
  // rock shoulders in the lesser mountains' style (Look/glacier-0..1), low and broad, on the ice sheet's painted snow (LandGround).
  bool LookGlacierHere(Tile t){return t.terrain==15&&LookOnMap&&PixelArt.Skin==0&&LookArt("glacier-0")!=null;}
  void LookGlacier(Tile t,float sx,float gy,float s){int h=LookHash(t.x,t.y,15);var tex=LookArt("glacier-"+(h&1))??LookArt("glacier-0");float w=64*s*1.16f*(.95f+((h>>6)%11)/100f),dx=((h>>10)%5-2)*s,dy=(15+(h>>14)%3)*s;LookShade(sx+dx+w*.08f,gy+dy-w*.04f,w,w*.3f,.35f);LookPut(tex,sx+dx,gy+dy,w,.02f);}
 }
}
