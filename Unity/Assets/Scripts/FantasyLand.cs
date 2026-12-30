using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// The fantasy world (owner, 19 Dec 2026: "the world that the elves, dwarves and orcs live in need to have completely
// fantastically different biomes from the earthworld ... just like earth the biomes need to feel alive, subtle movements").
// A game whose rivals are the elf, orc and dwarf civilisations, or whose player leads one of them, is played on that world:
// World.FantasyLand. Its land is the same twenty-one kinds in every RULE (yields, movement, defence, how the map is made), but
// each kind is another biome there, with its own name (LandName), ground colours (PixelArt.Skinned), scenery pictures
// (RealmGame.LookArt maps each Earth picture to its fantasy one, Resources/Look/f*), movement (AmbientFantasy.cs) and, in new
// games, the resources designed for those peoples' worlds (PlaceFantasyResources). The designs come from the owner's tile pack
// of 27 Nov 2026 (Unity/Design/Tile-Art-2026-11-27: Fantasy and Dwarven sets, Woodlands sheet).
// Read Unity/Design/Fantasy-World-2026-12-19/README.md before changing any of it.
public partial class World {
 // Worked out from facts already saved, so older saves of such a game show the fantasy world too.
 public bool FantasyLand{get{return fantasyRivals||(nations!=null&&nations.Length>0&&nations[0]!=null&&nations[0].homeBorn&&CivilisationCatalog.InFantasyWorld(nations[0].civ));}}
 public static readonly string[] FantasyTerrainNames={"Glimmer meadow","Bellcap wood","Heather downs","Opal sands","Starlit deep","Crystal peaks","Moon lake","Silverrun vale","Frost heath","Mirror mire","Shardfields","Glasscap hollow","Glow reef","Frostlace wood","Mirror ice","Skyglass glacier","Amber fanveld","Ember vent","Shard coast","Stiltroot shallows","Lavender heath"};
 // The three woods of the fantasy world, by region (the same slow value the map's pictures use: RealmGame.LookMood).
 public static readonly string[] FantasyWoodNames={"Bellcap wood","Silver parasol grove","Lavender lacewood"};
 public static int FantasyWoodAt(int x,int y){float m=Mathf.PerlinNoise(x*.11f+31.7f,y*.11f+12.3f);return m<.4f?0:m<.62f?1:2;}
 // What a kind of land is called in this game. (x,y) names the wood of that region; leave it out for the kind in general.
 public string LandName(int terrain,int x=-1,int y=-1){
  if(terrain<0||terrain>=TerrainNames.Length)return "";if(x>=0&&HasRealms&&RealmOf(x,y)==Infernal.Realm)return Infernal.LandName(terrain);if(!FantasyLand)return TerrainNames[terrain];
  if(terrain==1&&x>=0)return FantasyWoodNames[FantasyWoodAt(x,y)];return FantasyTerrainNames[terrain];}
}
public static partial class PixelArt {
 // 0 the Earth, 1 the fantasy world. Set by RealmGame.SyncLandSkin when the world on show changes, with every cache of painted
 // ground cleared, so no painter ever sees it change under a picture it is making.
 // A painter on a worker thread keeps the look its job was begun with, whatever world the player turns to meanwhile (PaintAside).
 static int skinNow;[ThreadStatic] internal static int skinOfJob;/* the look plus one; 0: not a painter */
 public static int Skin{get{int j=skinOfJob;return j>0?j-1:skinNow;}set{skinNow=value;}}
 // dark, middle and light of each biome's ground, and how far a pixel is carried to them (its own light and grain stay).
 static readonly int[][] SkinTones={
  /*0 meadow*/new[]{18,80,82, 44,138,118, 150,216,172, 78},
  /*1 wood floor*/new[]{30,24,62, 60,48,100, 110,88,146, 70},
  /*2 downs*/new[]{18,80,82, 44,138,118, 150,216,172, 78},
  /*3 sands (also SandGround, through Site.skin)*/new[]{168,128,150, 226,194,190, 252,238,232, 85},
  /*4 deep*/new[]{14,12,66, 38,34,128, 120,140,236, 62},
  /*5 peaks*/new[]{58,54,92, 100,96,144, 172,170,214, 48},
  /*6 lake*/new[]{26,36,108, 58,88,170, 150,190,240, 60},
  /*7 river land*/new[]{18,80,82, 44,138,118, 150,216,172, 78},
  /*8 frost heath*/new[]{116,136,162, 160,180,200, 216,228,240, 60},
  /*9 mire*/new[]{18,58,70, 30,96,102, 72,152,142, 70},
  /*10 shardfields*/new[]{88,88,122, 140,144,178, 202,208,232, 70},
  /*11 glasscap*/new[]{8,48,60, 16,90,98, 62,162,152, 75},
  /*12 reef*/new[]{18,86,120, 40,168,172, 170,240,222, 60},
  /*13 frostlace*/new[]{146,166,210, 194,208,236, 240,244,255, 60},
  /*14*/null,/*15*/null,
  /*16 fanveld*/new[]{150,88,40, 206,140,60, 240,196,110, 70},
  /*17*/null,
  /*18 crag*/new[]{70,64,96, 112,106,140, 176,172,206, 30},
  /*19 stiltroot*/new[]{40,70,62, 72,112,82, 152,162,92, 60},
  /*20 heath*/new[]{94,68,120, 150,112,172, 208,178,216, 75}};
 // 2: the Infernal Depths (InfernalDepths.cs). Charcoal ash, crimson wood floor, sulphur yellow, black glass, turquoise fen.
 static readonly int[][] HellTones={
  /*0*/new[]{20,16,18, 54,42,44, 118,82,72, 82},
  /*1 bloodroot floor*/new[]{30,8,12, 76,22,28, 142,58,54, 78},
  /*2 obsidian ridges*/new[]{12,12,20, 38,38,56, 112,106,146, 95},
  /*3*/new[]{92,78,18, 172,150,42, 230,212,108, 80},
  /*4*/null,
  /*5 hellspire peaks*/new[]{24,18,22, 60,44,48, 132,96,90, 64},
  /*6*/null,/*7*/null,/*8*/null,
  /*9 soulfen*/new[]{6,44,50, 18,106,110, 108,214,200, 80},
  /*10 brimstone flats*/new[]{92,78,18, 172,150,42, 230,212,108, 80},
  /*11*/new[]{30,8,12, 76,22,28, 142,58,54, 78},
  /*12*/null,
  /*13*/new[]{30,8,12, 76,22,28, 142,58,54, 78},
  /*14*/null,/*15*/null,
  /*16*/new[]{20,16,18, 54,42,44, 118,82,72, 82},
  /*17 magma keeps its own fire*/null,
  /*18*/null,
  /*19*/new[]{6,44,50, 18,106,110, 108,214,200, 80},
  /*20 cinder plains*/new[]{20,16,18, 54,42,44, 118,82,72, 82}};
 // Ember cracks across the Cinder plains: thin red seams where two slow values cross.
 static uint Embers(uint c,int gx,int gy){double n=VNoise(gx/19.0,gy/13.0,611),m=VNoise(gx/5.0,gy/4.0,613);double seam=Math.Abs(n-.5);return seam<.012&&m>.42?MixC(c,Rgb(232,84,30),.7):seam<.03&&m>.5?MixC(c,Rgb(150,40,24),.35):c;}
 static uint SkinTo(uint c,int t){return SkinTo(c,t,Skin);}
 static uint SkinTo(uint c,int t,int skin){
  var table=skin==2?HellTones:SkinTones;var s=t>=0&&t<table.Length?table[t]:null;if(s==null)return c;
  double l=(R(c)*.3+G(c)*.59+B(c)*.11)/255.0;uint to=l<.5?MixC(Rgb(s[0],s[1],s[2]),Rgb(s[3],s[4],s[5]),l*2):MixC(Rgb(s[3],s[4],s[5]),Rgb(s[6],s[7],s[8]),l*2-1);
  return MixC(c,to,s[9]/100.0);}
 // One ground pixel of the fantasy world. Meadows and downs carry drifts of violet flowers; hills and mountains in dry or cold
 // country keep that country's ground (lookDryPart, lookColdPart), as on the Earth.
 public static uint Skinned(uint c,int t,int gx,int gy){
  if(Skin==0||t<0)return c;if(Skin==2){c=SkinTo(c,t);return t==20||t==0||t==16?Embers(c,gx,gy):c;}
  if(t==2||t==5){double dry=lookDryPart,cold=lookColdPart,toned=Math.Min(1,dry+cold);uint own=t==2?Drift(SkinTo(c,2),gx,gy):SkinTo(c,5);if(toned<.01)return own;
   uint other=MixC(SkinTo(c,20),SkinTo(c,8),cold/(dry+cold));return MixC(own,other,toned*(t==5?.5:1));}
  c=SkinTo(c,t);return t==0||t==7?Drift(c,gx,gy):c;}
 static uint Drift(uint c,int gx,int gy){double n=.7*VNoise(gx/27.0,gy/18.0,977)+.3*VNoise(gx/7.0,gy/5.0,979);return n>.56?MixC(c,Rgb(164,118,204),Math.Min(.55,(n-.56)*2.6)):c;}
 // For the painters on worker threads: the skin is the one their tile was asked for in, never the one on screen now (27 Dec 2026).
 public static uint SkinTone(uint c,int t,int skin){return SkinTo(c,t,skin);}
 // A flat colour (mini-map, hill cover) in the fantasy world.
 public static uint SkinFlat(uint c,int t){return Skin==0?c:SkinTo(c,t);}
}
public partial class RealmGame {
 // Called once a pass: the ground painters know no world, so the world on show tells them which they are painting.
 void SyncLandSkin(){World.ViewerRace=world!=null?world.RaceOf(0):0;World.ViewerLearned=world!=null&&world.nations!=null&&world.nations.Length>0&&world.nations[0]!=null?world.nations[0].learnedUnits:null;
  int want=world!=null&&world.FantasyLand?1:0;TechnologyCatalog.UseSkin(want);if(world!=null&&viewRealm==Infernal.Realm&&world.WorldMade(Infernal.Realm))want=2;/* the Depths wear their own look whoever visits (InfernalDepths.cs) */if(want==PixelArt.Skin)return;
  PixelArt.Skin=want;ClearTerrainComposites();ClearSands();ClearSeas();
  for(int k=0;k<atlasColourReady.Length;k++)atlasColourReady[k]=false;atlasWorld=null;
 }
}
}
