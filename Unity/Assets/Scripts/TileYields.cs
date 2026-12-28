using System;
using UnityEngine;
namespace ParadigmRealm {
// Tile yields on the map, switched on and off (owner request, 13 Dec 2026: "the player should be able to toggle the tile values on
// and off so the player can see wheres best to place a new city. loo to other games in the genre"). As in Civilization V and VI
// (the yield icons toggle beside the mini-map; Y here, and the fourth button beside the mini-map): every tile you have seen (the open ocean apart) shows
// what a citizen working it would bring, one small icon for each point of food, shields and trade, the same icons and the same
// figures (World.TileYield) as the city screen's land and the tile card. A resource you cannot yet recognise adds nothing, so the
// overlay gives nothing away; city tiles are left clear. Zoomed far out, where a tile is too small for icons, nothing is drawn.
// The choice is kept between sessions (PlayerPrefs "RealmTileYields"). Drawing only.
public partial class RealmGame {
 bool? tileYieldsPref;internal int tileYieldsDrawn;readonly Tile yieldScratch=new Tile();GUIStyle yieldDigit;
 internal bool TileYieldsOn{get{if(!tileYieldsPref.HasValue){try{tileYieldsPref=PlayerPrefs.GetInt("RealmTileYields",0)!=0;}catch{tileYieldsPref=false;}}return tileYieldsPref.Value;}
  set{tileYieldsPref=value;if(!devRun&&!tutorialGame/* a lesson never changes the saved choice */){try{PlayerPrefs.SetInt("RealmTileYields",value?1:0);}catch{}}}}
 // For test runs: shows or hides them without touching the saved choice.
 internal void TileYieldsForShots(bool on){tileYieldsPref=on;}
 void ToggleTileYields(){TileYieldsOn=!TileYieldsOn;status=TileYieldsOn?(isoWidth<48?"Tile yields are on: zoom in to see them. Press Y to hide them.":"Tile yields shown. Press Y to hide them."):"Tile yields hidden.";}
 internal int[] ShownTileYield(Tile t){var v=world.TileYield(t);if(t.resource>0&&!world.ResourceKnown(0,t.resource)){v[0]-=World.ResourceFood[t.resource];v[1]-=World.ResourceShields[t.resource];v[2]-=World.ResourceTrade[t.resource];}return v;}
 // How strongly the icons and the shade behind them are drawn (1 is solid).
 internal const float YieldFade=.74f,YieldPlate=.16f;
 static readonly string[] YieldDigits={"0","1","2","3","4","5","6","7","8","9"};
 static readonly Color[] YieldInk={new Color(.62f,.95f,.45f),new Color(1f,.7f,.38f),new Color(1f,.88f,.35f)};
 void DrawTileYields(float s)
 {
  tileYieldsDrawn=0;if(!TileYieldsOn||cityScreen||world==null||Event.current.type!=EventType.Repaint)return;
  if(yieldPips==null)DrawYieldPips(new Rect(0,0,0,0),new[]{0,0,0});// loads the icons
  if(yieldDigit==null)yieldDigit=new GUIStyle(small){fontSize=9,alignment=TextAnchor.MiddleCenter,wordWrap=false,fontStyle=FontStyle.Bold,padding=new RectOffset(0,0,0,0)};
  // Zoomed far out nothing is drawn (owner, 13 Dec 2026: a map covered in small figures is off-putting); the yields come back
  // as soon as the map is zoomed in again.
  if(s<.75f)return;
  // Smaller and fainter (owner, 14 Dec 2026: "make these symbols smaller and fainter. use civilisation as a guide"): as in
  // Civilization VI the icons are small marks low on the tile that the land shows through, on only the faintest shade (YieldPlate) so they can be read on snow and sand.
  bool icons=true;float size=Mathf.Clamp(Mathf.Round(8*s),7,13),step=Mathf.Max(3,Mathf.Round(size*.55f)),gap=Mathf.Max(2,Mathf.Round(size*.3f));var keep=GUI.color;
  foreach(var cell in isoCells)
  {
   var source=world.At((int)cell.x,(int)cell.y);if(source==null||source.realm!=viewRealm||!source.seen)continue;
   if(cell.z<-40||cell.z>MapW+40||cell.w<-30||cell.w>MapH+30)continue;
   bool visible=world.Visible(source.x,source.y);City here;
   // A town clears its tile only if the player knows of it: their own, one in sight, or one remembered (ChatGPT's review).
   if(viewCities.TryGetValue(source.y*world.Width+source.x,out here)&&(here.owner==0||visible)||!visible&&!string.IsNullOrEmpty(source.rememberedCity))continue;
   // The tile as the player knows it and as the map shows it (a gateway standing in the water is drawn, and counted, as water).
   world.CopyKnown(source,yieldScratch);var t=yieldScratch;t.realm=source.realm;t.woods=source.woods;t.x=source.x;t.y=source.y;t.terrain=world.ShownTerrain(source,t.terrain);
   if(t.terrain<0||t.terrain>20)continue;
   // The open ocean is all alike: only water beside something else is marked, so the sea does not fill with icons.
   if(t.terrain==4){bool edge=false;for(int k=0;k<6&&!edge;k++){var b=world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(b!=null&&b.seen&&world.ShownTerrain(b,IsoKnownTerrain(b))!=4)edge=true;}if(!edge)continue;}
   var v=ShownTileYield(t);if(v[0]<=0&&v[1]<=0&&v[2]<=0)continue;
   float cx=cell.z,cy=cell.w+7*s;
   // More than five of a kind would not fit a tile as icons, so such a tile is given in figures.
   float rowWidth=0;{int kinds0=0;for(int k=0;k<3;k++){int n=Math.Min(5,Math.Max(0,v[k]));if(n>0){rowWidth+=size+(n-1)*step;kinds0++;}}rowWidth+=(kinds0-1)*gap;}
   // ...and so is a tile whose row of icons would be wider than the tile itself.
   if(icons&&v[0]<=5&&v[1]<=5&&v[2]<=5&&rowWidth<=54*s)
   {
    float width=0;int kinds=0;for(int k=0;k<3;k++){int n=Math.Min(5,Math.Max(0,v[k]));if(n>0){width+=size+(n-1)*step;kinds++;}}width+=(kinds-1)*gap;
    float x=Mathf.Round(cx-width/2),y=Mathf.Round(cy-size/2);
    GUI.color=new Color(.02f,.04f,.08f,visible?YieldPlate:YieldPlate*.7f);GUI.DrawTexture(new Rect(x-2,y-1,width+4,size+2),IsoPicture(4,8,0));GUI.color=new Color(1,1,1,visible?YieldFade:YieldFade*.66f);
    for(int k=0;k<3;k++){int n=Math.Min(5,Math.Max(0,v[k]));if(n==0)continue;for(int q=0;q<n;q++){if(yieldPips[k]!=null)GUI.DrawTexture(new Rect(x+q*step,y,size,size),yieldPips[k]);else{var was=GUI.color;GUI.color=new Color(YieldInk[k].r,YieldInk[k].g,YieldInk[k].b,was.a);GUI.DrawTexture(new Rect(x+q*step,y+2,size-4,size-4),Texture2D.whiteTexture);GUI.color=was;}}x+=size+(n-1)*step+gap;}
   }
   else
   {
    float w=27;GUI.color=new Color(.02f,.04f,.08f,.3f);GUI.DrawTexture(new Rect(cx-w/2-3,cy-7,w+6,14),IsoPicture(4,8,0));
    for(int k=0;k<3;k++){var ink=YieldInk[k];ink.a=visible?.85f:.6f;GUI.color=ink;int n=Math.Min(9,Math.Max(0,v[k]));GUI.Label(new Rect(cx-w/2+k*9,cy-7,9,14),YieldDigits[n],yieldDigit);}
   }
   tileYieldsDrawn++;
  }
  GUI.color=keep;
 }
}}
