using System.Collections;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (22 Dec 2026): "-hudShot <folder> -infernalOnly" starts a real game with the Infernal Depths in it, uncovers
// that world, photographs its biomes and creatures at two distances and the Infernal lore page.
public partial class RealmGame {
 IEnumerator InfernalShots(string folder){
  System.IO.Directory.CreateDirectory(folder);int keepWorlds=World.WorldsInPlay;World.WorldsInPlay=World.WorldBit(Infernal.Realm);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;World.WorldsInPlay=keepWorlds;yield return Frames(20);
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  Probe("infernal: a game started with the Depths has them",world.WorldMade(Infernal.Realm));
  var land=world.tiles.Where(t=>t.realm==Infernal.Realm).ToList();foreach(var t in land){t.seen=true;t.rememberedTerrain=t.terrain;t.rememberedResource=t.resource;t.rememberedOwner=t.owner;}
  world.wildlife=true;world.SpawnInfernalAnimalsForChecks(400);Probe("infernal: its creatures are there ("+world.InfernalAnimalCount()+")",world.InfernalAnimalCount()>=4);
  // The middle of the most varied neighbourhood.
  Tile best=null;int most=-1;foreach(var t in land){if(t.gateLink>0||t.y<world.RealmTop(Infernal.Realm)+5||t.y>world.RealmBottom(Infernal.Realm)-6)continue;var kinds=new System.Collections.Generic.HashSet<int>();for(int dy=-3;dy<=3;dy++)for(int dx=-4;dx<=4;dx++){var n=world.At(t.x+dx,t.y+dy);if(n!=null&&n.realm==Infernal.Realm)kinds.Add(n.terrain);}int score=kinds.Count*10-(t.terrain==Infernal.Peaks?5:0);if(score>most){most=score;best=t;}}
  // One of each creature round the middle, in sight.
  world.seeAll=true;int kind=Infernal.FirstCreature;for(int ring=1;ring<=4&&kind<Infernal.FirstCreature+Infernal.Creatures;ring++)for(int dy=-ring;dy<=ring&&kind<Infernal.FirstCreature+Infernal.Creatures;dy++)for(int dx=-ring;dx<=ring&&kind<Infernal.FirstCreature+Infernal.Creatures;dx+=2){var n=world.At(best.x+dx,best.y+dy);if(n==null||n.realm!=Infernal.Realm||n.terrain==Infernal.Peaks||n.terrain==Infernal.Magma||world.AnimalAt(n.x,n.y)!=null||(kind==18&&n.terrain!=Infernal.Fen))continue;world.animals.Add(new Animal{id=world.nextId++,kind=kind,x=n.x,y=n.y,hp=10});kind++;}
  viewRealm=Infernal.Realm;ClearIso();isoWidth=64;FocusTile(best.x,best.y);yield return Frames(40);
  Probe("infernal: looking at the Depths puts on their look",PixelArt.Skin==2);
  Probe("infernal: the tile card names the land for the Depths ("+world.LandName(best.terrain,best.x,best.y)+")",Infernal.Biomes.Select(b=>Infernal.LandName(b)).Contains(world.LandName(best.terrain,best.x,best.y)));
  yield return Shot(folder,"depths-wide.bmp",20);isoWidth=128;FocusTile(best.x,best.y);yield return Frames(40);yield return Shot(folder,"depths-near.bmp",20);
  isoWidth=32;FocusTile(best.x,best.y);yield return Frames(40);yield return Shot(folder,"depths-far.bmp",20);
  for(int k=Infernal.FirstCreature;k<Infernal.FirstCreature+Infernal.Creatures;k++)Probe("infernal: "+AnimalCatalog.Names[k]+" has its picture",SpriteSlot("animal-"+k)!=null);
  foreach(string n in new[]{"hroot-0","hcinder-0","hsulf-0","hbone-0","hglass-0","hpeak-0","hmount-0"})Probe("infernal: scenery picture "+n,LookArtOf(n)!=null);
  // The Magma fields are flat magma with a few volcanoes (owner, 1 Jan 2027).
  {var magma=land.Where(t=>t.terrain==Infernal.Magma).ToList();var cones=magma.Where(MagmaCone).ToList();int touching=cones.Count(t=>Enumerable.Range(0,6).Any(k=>MagmaCone(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]))));
   Probe("magma: a few volcanoes stand in the fields ("+cones.Count+" on "+magma.Count+" tiles)",cones.Count>0&&cones.Count*3<=magma.Count);Probe("magma: no two volcanoes stand side by side",touching==0);
   Probe("magma: every other tile is flat molten rock",magma.All(t=>GroundKindOf(t)==LandGround.Magma));Probe("magma: a volcano at home is not touched",!MagmaCone(new Tile{terrain=17,realm=0}));
   if(cones.Count>0){var at=cones.OrderByDescending(t=>MagmaBeside(t)*100-Mathf.Abs(t.x-best.x)).First();isoWidth=128;FocusTile(at.x,at.y);yield return Frames(40);yield return Shot(folder,"magma-near.bmp",20);isoWidth=64;FocusTile(at.x,at.y);yield return Frames(40);yield return Shot(folder,"magma-wide.bmp",20);}}
  // Home again: the home world's look comes back.
  world.seeAll=false;viewRealm=0;var town=world.cities.First(c=>c.owner==0);isoWidth=64;FocusTile(town.x,town.y);yield return Frames(30);Probe("infernal: back home the home world's look returns",PixelArt.Skin==0);yield return Shot(folder,"depths-home-again.bmp",10);
  // The lore page, with a town in the Depths so that it is being learned.
  var site=land.First(t=>t.terrain==Infernal.Plains&&t.gateLink==0&&world.AnimalAt(t.x,t.y)==null);world.cities.Add(new City{id=world.nextId++,owner=0,x=site.x,y=site.y,name="Cinderhold",pop=3});world.RebuildTerritory();
  world.StudyDiscovery(0,Infernal.Family,Infernal.Ashwalking);for(int k=0;k<5;k++)world.InfernalLoreTurnForChecks(0);world.StudyDiscovery(0,Infernal.Family,Infernal.BasaltMasonry);world.InfernalLoreTurnForChecks(0);
  Probe("infernal: a town there learns the lore (Ashwalking known)",world.Lore(0,Infernal.Ashwalking));
  detailsScreen="Dimensions";dimensionTab=3;yield return Frames(10);yield return Shot(folder,"depths-lore.bmp",10);
  Application.Quit();
 }
}
}
