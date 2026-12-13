using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// Farms through the ages (owner's art pack, 26 Nov 2026: "Paradigm-Realm-Farm-Art", six sheets of six farms, originals in
// Design/Farm-Art-2026-11-26). Each farm was then redrawn in SpriteCook from the owner's picture (owner request, 26 Nov 2026: the
// round island bases did not flow with the map): flat on the ground, ragged earth edges, the map's chunky pixel palette, using the
// old field pictures as the style; 36 redraws at 12 credits, kept in Design/Farm-Art-2026-11-26/SpriteCook. As Sprites/farm-<age>-<n>:
// age 0 Dawn (the Ancient sheet), 1 Classical, 2 Medieval (the Medieval and Renaissance sheets, twelve designs), 3 Industrial,
// 4 Modern, which the Dimensional Age also uses. A farm is drawn in its owner's age, so a people's farms change as it advances;
// unowned farms use your age. Picture only: the farm's yield, cost and rules are unchanged. Farms on river tiles keep the
// patchwork cut round the river (RiverQuilt). Without the pictures the earlier field pictures are drawn.
// Owner request 2 Dec 2026: all 36 redrawn again in the map's own front-facing view (not the 45-degree diamond), on flat hexagonal
// ground, from the same designs; raw pictures, picks and the cutter in Design/Improvement-Art-2026-12-02/SpriteCook/farms, the
// 26 Nov pictures in its originals folder.
public partial class RealmGame {
 public static readonly int[] FarmDesigns={6,6,12,6,6};
 int farmEraFrame=-1;readonly Dictionary<int,int> farmEraMemo=new Dictionary<int,int>();
 int FarmAge(int owner){if(farmAgeForShots>=0)return farmAgeForShots;if(Time.frameCount!=farmEraFrame){farmEraMemo.Clear();farmEraFrame=Time.frameCount;}if(owner<0)owner=0;int e;if(!farmEraMemo.TryGetValue(owner,out e)){e=Mathf.Clamp(world.Era(owner),0,FarmDesigns.Length-1);farmEraMemo[owner]=e;}return e;}
 Texture2D FarmPicture(Tile t){int age=FarmAge(t.owner);int n=FarmDesigns[age];int pick;unchecked{pick=((t.x*92821)^(t.y*68917)^(t.x*t.y*131))&0x7fffffff;}return SpriteSlot("farm-"+age+"-"+(pick%n));}
 // The pictures are reshaped to the map's hexagon (owner request, 26 Nov 2026: conform to the hex grid): the flat ground of each
 // farm was warped from its diamond onto a 64 x 40 hexagon at the foot of the picture, buildings rising above. So the picture is drawn
 // exactly as wide as the tile, its lowest point on the tile's lowest point, and its ground fills the tile's hexagon.
 // Set into its land (owner report, 12 Dec 2026: tile developments did not blend with the map): the picture's own olive lawn and
 // the dark line round it are cut and faded, and what lawn is left takes the colour of the land the farm stands on (FarmGround).
 // One copy per picture and kind of land, made the first time it is needed, at most one a frame (the plain picture is drawn
 // until then). "-oldFarmLand" shows the pictures as they were.
 static readonly bool OldFarmLand=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-oldFarmLand")>=0;
 sealed class FarmCut{public uint[] px;public byte[] lawn;public int w,h;}
 readonly Dictionary<string,FarmCut> farmCuts=new Dictionary<string,FarmCut>();readonly Dictionary<string,Texture2D> farmOnLand=new Dictionary<string,Texture2D>();
 readonly Dictionary<int,uint> landColours=new Dictionary<int,uint>();int farmMadeFrame=-1;public int farmsSetInLand;
 uint LandColour(int land){uint c;if(!landColours.TryGetValue(land,out c)){c=land==21?PixelArt.FarmlandTone:PixelArt.GroundAverage(land);landColours[land]=c;}return c;}
 Texture2D FarmOnLand(Tile t,Texture2D plain){
  if(OldFarmLand||plain==null)return plain;int land=t.terrain;if(land<0||land>20||PixelArt.IsWater(land))land=0;
  // On the new look's farmland (PixelArt.Farmland) the picture stands on fields, not on the land's grass: its leftover lawn takes
  // the fields' tone. Not on a river tile, which keeps its own patchwork.
  if(world!=null&&world.Hex&&land!=7)land=21;
  string key=plain.name+"/"+land;Texture2D made;if(farmOnLand.TryGetValue(key,out made))return made??plain;
  if(farmMadeFrame==Time.frameCount)return plain;farmMadeFrame=Time.frameCount;
  try{
   FarmCut cut;if(!farmCuts.TryGetValue(plain.name,out cut)){cut=new FarmCut{w=plain.width,h=plain.height};cut.px=FarmGround.Blend(ReadArtPixels(plain),cut.w,cut.h,out cut.lawn);farmCuts[plain.name]=cut;}
   uint c=LandColour(land);var cv=new PixelCanvas(cut.w,cut.h);System.Array.Copy(FarmGround.Tint(cut.px,cut.lawn,(int)(c>>16&255),(int)(c>>8&255),(int)(c&255)),cv.p,cv.p.Length);
   made=new Texture2D(cut.w,cut.h,TextureFormat.RGBA32,true){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,name=key};FillTexture(made,PixelArt.Bleed(cv),true,false);farmsSetInLand++;
  }catch(System.Exception e){Debug.LogWarning("Farm picture "+key+" could not be set into its land: "+e.Message);made=null;}
  farmOnLand[key]=made;return made??plain;}
 // To the game's scale (owner's play report, 13 Dec 2026, night: the farms "seem out of scale with the style of the game"; a
 // barn stood as large as a town): the picture is drawn at about three fifths of the tile's width in the middle of the tile's
 // farmland (PixelArt.Farmland), a hill farm at half width beside its hill. FarmKeepOff (FarmRoads.cs) places it the same way.
 public const float FarmScale=.62f,HillFarmScale=.5f,HillFarmShift=6f,HillFarmLift=.14f;
 Rect FarmRect(Tile t,Rect ground,float s){bool hill=t.terrain==2;float w=ground.width*(hill?HillFarmScale:FarmScale),bottom=ground.yMax-ground.height*(hill?HillFarmLift:(1-FarmScale)*.5f);return new Rect(ground.center.x-w/2+(hill?HillFarmShift*s:0),bottom-1,w,1);}
 bool DrawFarmPicture(Tile t,Rect ground){var pic=FarmOnLand(t,FarmPicture(t));if(pic==null)return false;float w=ground.width,h=w*pic.height/Mathf.Max(1,pic.width);
  GUI.DrawTexture(new Rect(ground.center.x-w/2,ground.yMax-h,w,h),pic,ScaleMode.StretchToFill,true);return true;}
}
}
