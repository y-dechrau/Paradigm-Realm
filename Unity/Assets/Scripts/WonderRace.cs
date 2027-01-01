using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The race for a wonder (owner, 1 Jan 2027: "when building a wonder only one city from each civ can attempt to build it, whichever
// civilisation builds it first all other civs building the same will end and it will be converted into materials").
//  - One town of each people builds a given wonder; the others read who does (BuildReason). Rivals keep the same rule.
//  - When it is finished anywhere, all other work on it stops: the gold paid and the timber and stone laid come back whole, and half the work
//    done becomes timber and stone in the shares that wonder is built of. In games from before building materials it is gold, as it was.
public partial class World {
 // The town of this people at work on a wonder, or with it in its queue; null when none has it.
 public City WonderTown(int owner,int b){City best=null,waits=null;foreach(var c in cities){if(c.owner!=owner)continue;if(c.buildingProject==b){if(best==null||c.buildingProduction>best.buildingProduction)best=c;}else if(waits==null&&c.buildingQueue!=null&&c.buildingQueue.Contains(b))waits=c;}return best??waits;}
 string WonderElsewhere(City c,int b){var at=WonderTown(c.owner,b);return at==null||at==c?"":at.buildingProject==b?at.name+" is already building it":at.name+" has it in its queue";}
 // Ends the work on a wonder in this town; what came back, in words.
 string EndWonderWork(City c,int b){
  int work=c.buildingProduction,gold0=0,t=0,s=0;var n=nations[c.owner];c.buildingProduction=0;c.waitingGold=false;c.buildingProject=c.buildingQueue.Count>0?c.buildingQueue[0]:-1;if(c.buildingQueue.Count>0)c.buildingQueue.RemoveAt(0);
  if(!buildingMaterials){gold0=work/2;n.gold+=gold0;if(c.owner==0)gold=n.gold;return gold0+" gold";}
  if(c.paidFor==b){gold0=c.paidGold;t=c.paidTimber;s=c.paidStone;RefundBuilding(c);}
  int made=work/2,wood=MaterialRules.Timber(b,made);n.timber+=wood;n.stone+=made-wood;t+=wood;s+=made-wood;
  return MatText(t,s)+(gold0>0?", and the "+gold0+" gold paid":"");}
 void CancelWonderRivals(City winner,int id){
  foreach(var c in cities){c.buildingQueue.RemoveAll(b=>b==id);if(c==winner||c.buildingProject!=id)continue;string back=EndWonderWork(c,id);
   if(c.owner==0)Note((winner.owner==0?winner.name:Known(winner.owner)?NationName(winner.owner):"Another people")+" finished the "+BuildName(id)+" first. Your work on it in "+c.name+" ends, and comes back to your stores as "+back+".");}}
 // A game from before this rule may have two towns on one wonder: the one furthest on keeps it.
 void OneTownPerWonder(int owner){
  foreach(int b in BuildingIds){if(!IsWonder(b))continue;City keep=null;foreach(var c in cities.Where(c=>c.owner==owner&&(c.buildingProject==b||c.buildingQueue.Contains(b))).ToList()){if(keep==null)keep=WonderTown(owner,b);if(c==keep)continue;c.buildingQueue.RemoveAll(x=>x==b);if(c.buildingProject!=b)continue;string back=EndWonderWork(c,b);if(owner==0)Note("Only one town may build the "+BuildName(b)+", and "+keep.name+" is further on. The work in "+c.name+" comes back to your stores as "+back+".");}}}
}
public static class WonderRaceChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Wonder race: "+what);}
 public static void Run(){
  var w=World.New(341,"Race",0,1,1,0,1,2,3,hex:true,rations:true);w.EnableMaterials();var c=w.cities.FirstOrDefault(x=>x.owner==0)??w.Found(w.units.First(u=>u.owner==0&&u.type==0));
  var far=w.tiles.First(t=>t.realm==0&&!World.IsImpassable(t.terrain)&&w.cities.All(k=>w.Distance(k.x,k.y,t.x,t.y)>5));var d=new City{id=w.nextId++,owner=0,x=far.x,y=far.y,name="Second"};w.cities.Add(d);var r=w.cities.First(x=>x.owner==1);int b=60;
  for(int o=0;o<2;o++){w.nations[o].tech[World.BuildingTech[Array.IndexOf(World.BuildingIds,b)]]=true;w.nations[o].gold=900;}w.gold=900;w.met[1]=true;
  Check(w.ChooseProject(c,b,false),"a town may begin a wonder ("+w.BuildReason(c,b)+")");Check(!w.ChooseProject(d,b,false)&&!w.ChooseProject(d,b,true)&&w.BuildReason(d,b).Contains(c.name),"a second town of the same people may not, and reads who does ("+w.BuildReason(d,b)+")");
  Check(w.ChooseProject(r,b,false),"another people may race for it");w.SettleBuilding(c);Check(c.paidFor==b,"the wonder is paid for");int paid=c.paidGold;c.paidTimber=4;c.paidStone=6;c.buildingProduction=60;c.buildingQueue.Clear();c.buildingQueue.Add(7);
  int g=w.nations[0].gold,t=w.nations[0].timber,s=w.nations[0].stone;r.buildingProduction=w.CostFor(r,b);w.CompleteBuildingForChecks(r);
  Check(w.HasBuilding(r,b)&&c.buildingProject==7&&c.buildingProduction==0,"the winner has it and the loser goes on to its next work");
  Check(w.nations[0].gold==g+paid&&w.gold==w.nations[0].gold,"the gold paid comes back");Check(w.nations[0].timber==t+4+10&&w.nations[0].stone==s+6+20,"what was laid comes back, and half the work as timber and stone ("+(w.nations[0].timber-t)+", "+(w.nations[0].stone-s)+")");
  Check(w.BuildReason(c,b)=="Wonder already completed","nobody begins it again");Check(w.log.Any(l=>l.Contains("finished the")&&l.Contains("timber")),"and the player is told");
  // Two towns on one wonder in an older game.
  b=61;w.nations[0].tech[World.BuildingTech[Array.IndexOf(World.BuildingIds,b)]]=true;c.buildingQueue.Clear();c.buildingProject=d.buildingProject=b;c.buildingProduction=10;d.buildingProduction=30;w.OneTownForChecks(0);Check(d.buildingProject==b&&d.buildingProduction==30&&c.buildingProject==-1,"the town furthest on keeps it");
 }
}
public partial class World {internal void CompleteBuildingForChecks(City c){CompleteBuilding(c);}internal void OneTownForChecks(int o){OneTownPerWonder(o);}}
}
