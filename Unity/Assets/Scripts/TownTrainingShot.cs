using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (1 Jan 2027): "-hudShot <folder> -trainOnly": three towns train at once and one of them has a second order waiting
// (TownTraining.cs); pictures of the Military screen and of the town picker.
public partial class RealmGame {
 System.Collections.IEnumerator TrainShots(string folder){
  System.IO.Directory.CreateDirectory(folder);seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;openingStory=false;yield return Frames(20);
  world.nationalForces=true;var a=world.Found(world.units.First(u=>u.owner==0&&u.type==0));
  for(int k=0;k<2;k++){var t=world.tiles.First(x=>x.realm==0&&!PixelArt.IsWater(x.terrain)&&!World.IsImpassable(x.terrain)&&world.cities.All(c=>world.Distance(c.x,c.y,x.x,x.y)>4)&&!world.units.Any(u=>u.x==x.x&&u.y==x.y));var c2=new City{id=world.nextId++,owner=0,x=t.x,y=t.y,name=k==0?"Rivers End":"Foxhollow"};world.cities.Add(c2);}
  foreach(var c in world.cities.Where(c=>c.owner==0)){c.pop=8;c.age=40;c.entertainers=System.Math.Max(0,c.pop-world.ContentSlots(c));}world.nations[0].tech[TechnologyCatalog.Index("bronze")]=true;world.nations[0].tech[TechnologyCatalog.Index("archery")]=true;world.gold=world.nations[0].gold=900;
  foreach(var c in world.cities.Where(c=>c.owner==0).ToList())Probe("training: a Warrior ordered in "+c.name+" ("+world.RaiseReason(0,2,c)+")",world.Raise(0,2,c)=="");Probe("training: a second in the first town",world.Raise(0,2,a)=="");
  world.ForcesTurnForChecks(0);var turns=world.OrderTurns(0);Probe("training: three at once, the fourth after ("+string.Join(", ",turns.Select(t=>t.ToString()).ToArray())+")",world.ForceOrders(0).Count(o=>o.paid>0)==3&&turns[3]>turns[0]);
  if(world.buildNotices!=null)world.buildNotices.Clear();detailsScreen="Military";militaryTab=0;yield return Frames(20);yield return Shot(folder,"train-screen.bmp");forcesTownPick=-1;yield return Frames(10);yield return Shot(folder,"train-towns.bmp");forcesTownPick=0;Application.Quit();}
}
}
