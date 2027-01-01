using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (1 Jan 2027): "-hudShot <folder> -newUnitsOnly" photographs the new Priest, Medic, Warrior and Dawn Age Worker
// standing, walking, striking, on guard and at work (NewUnits.cs); then the screen that asks which town raises soldiers, with who
// protects each (TownGuard.cs); then a settlement beyond a gateway, which must be in sight and open when it is clicked (ColonySight.cs).
public partial class RealmGame {
 System.Collections.IEnumerator NewUnitsShots(string folder){
  System.IO.Directory.CreateDirectory(folder);seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;openingStory=false;yield return Frames(20);
  System.Action quiet=()=>{for(int k=0;k<world.met.Length;k++)world.met[k]=true;while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();world.buildPrompts.Clear();world.researchPrompts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();if(world.buildNotices!=null)world.buildNotices.Clear();};quiet();
  foreach(var p in new[]{"new-warrior:walk:8","new-warrior:attack:8","new-warrior:guard:8","new-medic:walk:8","new-priest:walk:8","new-worker:walk:8","new-worker:dig:8","new-worker:chop:8","new-worker:mine:8"}){var a=p.Split(':');var set=NewClip(a[0],a[1]);Probe("new units: "+a[0]+" "+a[1]+" ("+(set==null?0:set.Length)+" frames)",set!=null&&set.Length==int.Parse(a[2]));}
  foreach(int t in new[]{2,10,15})Probe("new units: "+World.UnitNames[t]+" has the new picture",people[t].width>128&&unitSprites[t]!=null);
  var founder=world.units.First(u=>u.owner==0&&u.type==0);var town=world.Found(founder);int cx=town.x,cy=town.y;quiet();
  Probe("new units: a Worker of the Dawn Age has stone tools",DawnWorks(0)&&UnitCardArt(1)==Art(DawnWorker));lookAgeTest="classic-";Probe("new units: and later the steel spade",!DawnWorks(0)&&UnitCardArt(1)==people[1]);lookAgeTest=null;
  foreach(var n in world.TilesAround(cx,cy,7)){n.terrain=n.rememberedTerrain=0;n.woods=0;n.resource=n.rememberedResource=0;n.village=false;n.farm=n.mine=n.road=false;n.oldSite=n.oldWay=0;n.seen=true;if(n.gateLink>0)n.gateLink=0;}
  world.units.RemoveAll(u=>world.Distance(u.x,u.y,cx,cy)<=7);if(world.animals!=null)world.animals.Clear();world.seeAll=true;world.RebuildTerritory();world.Reveal();ClearIso();
  var made=new List<Unit>();int i=0;foreach(int t in new[]{15,10,2,1,2,1,1,1})made.Add(world.Add(0,t,cx-5+(i%4)*3,cy-3+(i++/4)*3));
  made[4].fortified=true;made[5].job=2;made[6].job=5;made[7].job=3;foreach(var u in made){u.jobTurns=9;u.moves=4;}
  selected=-1;cityId=-1;cityScreen=false;detailsScreen="";isoWidth=128;
  for(int shot=0;shot<6;shot++){float until=Time.realtimeSinceStartup+.33f;while(Time.realtimeSinceStartup<until){FocusTile(cx,cy-1);quiet();detailsScreen="";strikes.Clear();
    if(shot>0){for(int k=0;k<4;k++){if(shot>=4&&k==2)continue;var g=new Glide();g.path.Add(new Vector2Int(made[k].x,made[k].y));g.path.Add(new Vector2Int(made[k].x+1,made[k].y));g.t=.1f;g.walk=shot*.3f;unitGlides[made[k].id]=g;}}
    if(shot>=2)strikes[made[2].id]=new Strike{from=new Vector2Int(made[2].x,made[2].y),target=new Vector2Int(made[2].x+1,made[2].y),t=(shot-1)*.2f};if(shot>=2)unitGlides.Remove(made[2].id);yield return null;}
   yield return Shot(folder,"units-"+shot+".bmp",1);}
  unitGlides.Clear();strikes.Clear();selected=made[5].id;yield return Frames(6);yield return Shot(folder,"card-worker.bmp",4);selected=made[0].id;yield return Frames(6);yield return Shot(folder,"card-priest.bmp",4);selected=-1;
  // Who protects each town.
  var second=world.TilesAround(cx,cy,6).First(n=>world.Distance(n.x,n.y,cx,cy)==6&&n.terrain==0);var b=world.Found(world.Add(0,0,second.x,second.y));if(b==null){var s=world.units.Last();world.units.Remove(s);}
  world.Add(0,2,cx,cy);world.Add(0,2,cx,cy);world.Add(0,4,cx,cy);world.Add(0,2,cx+1,cy);string told=world.TownGuardText(town);Probe("town guard: "+told,world.TownGuards(town)==3&&told.Contains("3 units")&&told.Contains("1 close by"));{var away=world.Add(0,2,second.x,second.y);if(b!=null)Probe("town guard: a guard is inside",world.TownGuardText(b).StartsWith("Protected by 1 unit:"));world.units.Remove(away);}if(b!=null)Probe("town guard: "+b.name+": "+world.TownGuardText(b),world.TownGuards(b)==0);
  detailsScreen="Military";militaryTab=0;yield return Frames(6);forcesTownPick=-1;yield return Frames(6);yield return Shot(folder,"town-guard.bmp",10);forcesTownPick=0;detailsScreen="";
  // A settlement beyond a gateway.
  world.seeAll=false;var gate=world.HomeGates().FirstOrDefault(g=>world.GateRealm(g)==5)??world.HomeGates().First();world.StudyOfForShot(0,gate);world.OpenGate(gate);quiet();var far=world.GateTwin(gate);var site=world.ColonySites(0,far.realm).First();var settler=world.Add(0,0,site.x,site.y);settler.moves=4;world.Found(settler,"Lower Walk");
  var c=world.ColonyAt(site.x,site.y);Probe("colony: founded",c!=null);world.EndVisibilityCache();Probe("colony: its own land stays in sight with nobody there",world.Visible(site.x,site.y)&&world.TilesAround(site.x,site.y,2).Count(n=>world.Visible(n.x,n.y))>=12);
  world.BeginVisibilityCache();Probe("colony: and is drawn so",world.Visible(site.x,site.y));world.EndVisibilityCache();Click(site.x,site.y);Probe("colony: a click opens its page",detailsScreen=="Dimensions"&&dimensionTab==2&&colonyShown==c.id);yield return Frames(6);yield return Shot(folder,"colony-page.bmp",6);
  detailsScreen="";isoWidth=128;FocusTile(site.x,site.y);yield return Frames(40);quiet();yield return Shot(folder,"colony-map.bmp",6);Application.Quit();
 }
}
}
