using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (18 Dec 2026): "-hudShot <folder> -tradeOnly" photographs a town cut off from the capital, then joined by road.
public partial class RealmGame {
 System.Collections.IEnumerator TradeShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.LearnHomeWorldForShots();var capital=world.Found(world.units.First(u=>u.owner==0&&u.type==0));
  var site=world.tiles.First(t=>t.realm==0&&!World.IsImpassable(t.terrain)&&!PixelArt.IsWater(t.terrain)&&!World.Barren(t.terrain)&&t.gateLink==0&&world.Distance(t.x,t.y,capital.x,capital.y)==6&&!world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<5));
  var town=world.Found(world.Add(0,0,site.x,site.y));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();detailsScreen="";selected=-1;
  world.nations[0].tech[TechnologyCatalog.Index("wheel")]=true;world.tech=world.nations[0].tech;world.ResetLinks();
  Probe("trade: the new town is cut off and keeps half its trade",world.Isolated(town)&&!world.Isolated(capital));
  cityId=town.id;cityScreen=true;cityBuildingTab=false;cityMapScroll=Vector2.zero;yield return Frames(25);yield return Shot(folder,"trade-0-cut-off.bmp",15);
  var walker=world.Add(0,3,capital.x,capital.y);var path=world.Route(walker,town.x,town.y,true);world.units.Remove(walker);foreach(var t in path){t.road=true;t.owner=0;}world.ResetLinks();
  Probe("trade: a road joins it ("+world.JoinedBy(town)+", +"+world.JoinedGold(town)+" gold)",!world.Isolated(town)&&world.JoinedBy(town)=="road");
  yield return Frames(25);yield return Shot(folder,"trade-1-joined.bmp",15);cityId=capital.id;yield return Frames(25);yield return Shot(folder,"trade-2-capital.bmp",15);
  cityScreen=false;researchScreen=true;inspectedTech=TechnologyCatalog.Index("sailing");researchEra=0;researchScroll=Vector2.zero;yield return Frames(25);yield return Shot(folder,"trade-3-research.bmp",15);researchScreen=false;
  Application.Quit();
 }
}
}
