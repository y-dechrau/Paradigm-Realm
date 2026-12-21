using System;
using System.Linq;
namespace ParadigmRealm {
// The owner's acceptance scenarios for national forces (20 Nov 2026), run with the other content checks.
public static class ForcesChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Forces: "+what);}
 static World Fresh(int seed){var w=World.New(seed,"Forces",0,1,1,0,1,2,3,hex:true,natives:false,rations:true);w.nationalForces=true;var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));c.pop=6;w.nations[0].gold=500;w.gold=500;return w;}
 static City Home(World w){return w.cities.First(c=>c.owner==0);}
 // Since 20 Dec 2026 unrest lowers the limit on new soldiers: a scenario about something else keeps its town content with entertainers.
 static void Calm(World w,City c){c.entertainers=0;c.entertainers=Math.Max(0,c.pop-w.ContentSlots(c));}
 static void Turn(World w,int n=1){for(int k=0;k<n&&w.result=="";k++){foreach(int o in Enumerable.Range(1,w.civCount-1))w.Relation(0,o).peaceUntil=w.turn+10;w.EndTurn();}}
 public static void Run(){
  // 1. A city builds a Granary while the nation raises infantry; both go on in the normal turn.
  {var w=Fresh(301);var c=Home(w);w.nations[0].tech[TechnologyCatalog.Index("pottery")]=true;Check(w.ChooseProject(c,7,false),"the city can start a Granary ("+w.BuildReason(c,7)+")");int units=w.units.Count(u=>u.owner==0&&u.type==2);
   Check(w.Raise(0,2,c)=="","a Warrior can be ordered at the start ("+w.RaiseReason(0,2,c)+")");Check(w.BuildReason(c,World.UnitBuild(2)).Contains("nation"),"cities no longer train soldiers");
   Check(w.BuildReason(c,World.UnitBuild(3))==""||w.BuildReason(c,World.UnitBuild(3)).StartsWith("Requires"),"Scouts stay with the cities");
   Turn(w);Check(c.buildingProduction>0,"the Granary progresses while the nation raises a Warrior");Check(w.ForceOrders(0).Count==0||w.ForceOrders(0)[0].paid>0,"the Warrior's order progresses");
   Turn(w,30);Check(w.units.Count(u=>u.owner==0&&u.type==2)==units+1,"the Warrior is raised and deployed once");Check(w.ForceOrders(0).Count==0,"the finished order leaves the programme");}
  // 2. Horse support for two mounted formations, both in service: no third, but a refit to a Knight keeps its slot and its experience.
  {var w=Fresh(302);var c=Home(w);c.pop=16;Calm(w,c);var t=Enumerable.Range(0,6).Select(k=>w.Step(c.x,c.y,World.HexDi[k],World.HexDj[k])).First(x=>x!=null&&!PixelArt.IsWater(x.terrain)&&!World.IsImpassable(x.terrain));
   t.owner=0;t.road=true;t.farm=true;t.resource=ForcesRules.HorseResource;w.ResetNetworksForChecks();foreach(var id in new[]{"horseback","chivalry"})w.nations[0].tech[TechnologyCatalog.Index(id)]=true;
   Check(w.HorseSupport(0)==ForcesRules.HorsesPerSource,"one connected pasture gives "+ForcesRules.HorsesPerSource+" horse support ("+w.HorseSupport(0)+")");
   var a=w.Add(0,8,c.x,c.y);var b=w.Add(0,8,c.x,c.y);a.victories=3;a.promotion=1;
   string why=w.RaiseReason(0,8,c);Check(why.Contains("all "+ForcesRules.HorsesPerSource+" are committed"),"a third Horseman is refused, saying why ("+why+")");
   Check(w.RaiseReason(0,2,c)=="","horse support does not block infantry");
   Check(w.RaiseReason(0,5,c).Contains("committed"),"nor can a new Knight be raised");
   Check(w.Refit(0,a)=="","a Horseman can be refitted to a Knight with every horse committed ("+w.RefitReason(0,a)+")");Check(a.refitting&&!w.Move(a,t.x,t.y),"a refitting formation cannot move");
   c.entertainers=0;Turn(w,40);Check(a.type==5&&a.victories==3&&a.promotion==1&&w.units.Contains(a)&&!a.refitting,"the refit finishes as a Knight with its experience");Check(w.HorsesCommitted(0)==2,"it still uses one horse slot");
   // Losing the pasture keeps every mounted formation; infantry can still be raised.
   t.farm=false;w.ResetNetworksForChecks();Calm(w,c);Check(w.HorseSupport(0)==0&&w.units.Contains(a)&&w.units.Contains(b),"losing the horses keeps the mounted formations");Check(w.RaiseReason(0,2,c)=="","and infantry can still be raised ("+w.RaiseReason(0,2,c)+")");}
  // 3. Enough people, little industry: delivery is slow and says so; a refit put first delays the new formation.
  {var w=Fresh(303);var c=Home(w);w.nations[0].tech[TechnologyCatalog.Index("bronze")]=true;w.nations[0].tech[TechnologyCatalog.Index("maths")]=true;var old=w.units.First(u=>u.owner==0&&u.type==2);old.x=c.x;old.y=c.y;
   w.MineBesideCapitalForChecks(0,World.CopperResource);w.nations[0].tech[TechnologyCatalog.Index("iron")]=true;w.MineBesideCapitalForChecks(0,World.IronResource);Check(w.Raise(0,7,c)=="","a Spearman can be ordered");int alone=w.OrderTurns(0)[0];Check(alone>1,"with base output a Spearman takes "+alone+" turns");
   Check(w.Refit(0,old)=="","the Warrior can be refitted ("+w.RefitReason(0,old)+")");Check(w.MoveForceOrder(0,1,-1),"the refit can be put first");
   int after=w.OrderTurns(0)[1];Check(after>alone,"putting the refit first delays the Spearman ("+alone+" to "+after+" turns)");}
  // 4. Mobilisation allows an order peacetime refused, costs shields, and demobilising over capacity is a shortfall, not a loss.
  {var w=Fresh(304);var c=Home(w);c.pop=4;int cap=w.ServiceCapacity(0);while(w.ServiceFree(0)>0)w.Add(0,2,c.x,c.y);
   Check(w.RaiseReason(0,2,c).StartsWith("Requires 1 service"),"peacetime capacity refuses another Warrior ("+w.RaiseReason(0,2,c)+")");
   int shields=w.Yield(c)[1];Check(w.SetMobilised(0,true)=="","mobilisation can be declared");Check(w.ServiceCapacity(0)>cap,"mobilisation raises capacity ("+cap+" to "+w.ServiceCapacity(0)+")");
   Check(w.Yield(c)[1]<=shields&&(shields<4||w.Yield(c)[1]<shields),"mobilisation costs shields ("+shields+" to "+w.Yield(c)[1]+")");
   Check(w.Raise(0,2,c)=="","mobilised, the Warrior can be ordered");Check(w.SetMobilised(0,false)!="","the policy cannot be dropped at once");
   while(w.ServiceFree(0)>0)w.Add(0,2,c.x,c.y);w.turn+=ForcesRules.PolicyMinTurns;int count=w.units.Count(u=>u.owner==0);Check(w.SetMobilised(0,false)=="","after the minimum the nation can stand down");
   Check(w.ServiceShortfall(0)>0&&w.units.Count(u=>u.owner==0)==count,"standing down over capacity keeps every formation and shows a shortfall");Check(w.BudgetDetail(0).forceShortfall==w.ServiceShortfall(0)*ForcesRules.ShortfallGold,"the shortfall costs gold");
   Check(w.RaiseReason(0,2,c)!="","and blocks orders that add personnel");Check(w.SetMobilised(0,true)!="","and mobilising again must wait");}
  // 5. Cancelling releases reservations exactly once; a lost deployment city holds the formation without duplicates.
  {var w=Fresh(305);var c=Home(w);int before=w.ServiceReserved(0);w.Raise(0,2,c);w.Raise(0,2,c);Check(w.ServiceReserved(0)==before+2,"two orders reserve two service");
   var first=w.ForceOrders(0)[0];Check(w.CancelForceOrder(0,first.id)&&w.ServiceReserved(0)==before+1&&!w.CancelForceOrder(0,first.id)&&w.ServiceReserved(0)==before+1,"a cancelled order releases its service exactly once");
   var o=w.ForceOrders(0)[0];o.paid=o.cost-1;c.owner=1;int mine=w.units.Count(u=>u.owner==0&&u.type==2);Turn(w);
   Check(o.held&&w.ForceOrders(0).Contains(o)&&w.units.Count(u=>u.owner==0&&u.type==2)==mine,"a finished formation with no city is held, not lost or duplicated");
   c.owner=0;var other=w.cities.First(x=>x.owner==0);Check(w.Redeploy(0,o.id,other)=="","it can be sent to another city");Turn(w);Turn(w);
   Check(w.units.Count(u=>u.owner==0&&u.type==2)==mine+1&&w.ForceOrders(0).Count==0,"it deploys exactly once");}
  // 6. A save in the middle of an order and a refit resumes with the same cost, reservations and outcome.
  {var w=Fresh(306);var c=Home(w);w.nations[0].tech[TechnologyCatalog.Index("maths")]=true;w.nations[0].tech[TechnologyCatalog.Index("iron")]=true;w.MineBesideCapitalForChecks(0,World.IronResource);var old=w.units.First(u=>u.owner==0&&u.type==2);old.x=c.x;old.y=c.y;w.Raise(0,2,c);w.Refit(0,old);Turn(w,2);
   var copy=UnityEngine.JsonUtility.FromJson<World>(UnityEngine.JsonUtility.ToJson(w));Check(copy.Valid(),"a save with orders is valid");
   Check(copy.ForceOrders(0).Count==w.ForceOrders(0).Count&&copy.ForceOrders(0).Select(x=>x.paid+"/"+x.cost+"/"+x.service).SequenceEqual(w.ForceOrders(0).Select(x=>x.paid+"/"+x.cost+"/"+x.service)),"orders survive a save");
   Check(copy.units.First(u=>u.id==old.id).refitting,"a refit survives a save");Turn(w,30);Turn(copy,30);
   Check(w.units.Count(u=>u.owner==0)==copy.units.Count(u=>u.owner==0)&&w.units.First(u=>u.id==old.id).type==copy.units.First(u=>u.id==old.id).type,"both copies end the same way");}
  // 7. An older save: a soldier on a city's line becomes a national order with its shields kept.
  {var w=World.New(307,"Old",0,1,1,0,1,2,3,hex:true,natives:false,rations:true);var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));c.build=World.UnitBuild(2);c.production=12;c.queue.Add(World.UnitBuild(2));
   w.version=43;w.UpgradeSave();Check(w.nationalForces&&w.Valid(),"an older save upgrades to national forces");Check(c.build<0||!ForcesRules.Formation(World.BuildUnit(c.build)),"its city line no longer holds a soldier");
   Check(w.ForceOrders(0).Count==1&&w.ForceOrders(0)[0].paid==12&&w.ForceOrders(0)[0].type==2,"the Warrior in training becomes an order with its 12 shields");}
  // 8. Rivals raise and deploy soldiers through the same programme; a new player keeps the starting units.
  {var w=World.New(308,"Rivals",0,1,1,0,1,2,4,hex:true,natives:false,rations:true);w.nationalForces=true;int start=w.units.Count(u=>u.owner==0);
   Check(w.units.Any(u=>u.owner==0&&u.type==2)&&w.units.Any(u=>u.owner==0&&u.type==1),"a new game keeps the starting Warrior and Worker");
   int rivalsBefore=Enumerable.Range(1,w.civCount-1).Sum(o=>w.SoldierCount(o));Turn(w,80);int rivalsAfter=Enumerable.Range(1,w.civCount-1).Sum(o=>w.SoldierCount(o));
   Check(rivalsAfter>rivalsBefore,"rivals raise soldiers through the programme ("+rivalsBefore+" to "+rivalsAfter+")");
   Check(w.cities.All(c=>c.build<0||!ForcesRules.Formation(World.BuildUnit(c.build))),"no city trains a soldier");
   Check(Enumerable.Range(1,w.civCount-1).All(o=>w.ForceOrders(o).Count<=3&&w.ForceOrders(o).All(x=>x.kind!=0||w.FormationKnown(o,x.type))),"rival programmes stay short and possible");Check(w.Valid(),"the game stays valid");}
  // 8. Towns supply the soldiers (owner order, 20 Dec 2026; Muster.cs).
  {var w=Fresh(311);var c=Home(w);c.pop=6;c.age=0;w.units.RemoveAll(u=>u.owner==0&&ForcesRules.Formation(u.type));w.nations[0].mobilised=true;
   Check(w.MusterOf(c)==4,"a new town of six supplies 1 + 3 ("+w.MusterOf(c)+")");c.age=MusterRules.EstablishedAge;Check(w.MusterOf(c)==5,"an established town supplies one more");
   c.pop=2;Check(w.MusterOf(c)==2,"never more than its size");c.pop=6;
   var first=w.Add(0,2,c.x,c.y);Check(first.homeCity==0&&w.HomeServing(c)==0,"a soldier from before the rule has no home yet");w.RehomeForChecks(0);Check(first.homeCity==c.id&&w.HomeServing(c)==1&&w.MusterFree(c)==4,"he is given the nearest town, and counts against it");
   var far=w.At(c.x+2,c.y);first.x=far.x;first.y=far.y;Check(w.HomeServing(c)==1,"wherever he marches");
   for(int k=0;k<4;k++){var u=w.Add(0,2,c.x,c.y);u.homeCity=c.id;}
   Check(w.MusterFree(c)==0&&w.ServiceRoom(0)>0&&w.RaiseReason(0,2,c).Contains("can spare"),"a town that has given all it can gives no more ("+w.RaiseReason(0,2,c)+")");
   w.nations[0].mobilised=false;Check(w.ConscriptionBorne(c)==2&&w.ConscriptionContent(c)==-2,"five service from a town of six costs it two content places ("+w.ConscriptionContent(c)+")");
   int slots=w.ContentSlots(c);w.units.Remove(first);Check(w.ConscriptionContent(c)==-1&&w.ContentSlots(c)==slots+1,"a loss lifts the pressure at once");
   w.nations[0].mobilised=true;Check(w.ConscriptionBorne(c)==3&&w.ConscriptionContent(c)==-1,"a mobilised people bears more");}
  // 9. The realm's hard limit: population, less unrest, less a treasury that cannot pay; never below the base, never a disbanding.
  {var w=Fresh(312);var c=Home(w);c.pop=20;int un=w.UnhappyCitizens(c),cap=w.ServiceCapacity(0);Check(un>=2,"a town of twenty has unhappy citizens ("+un+")");
   Check(w.ServiceMoodLoss(0)==un/2&&w.ServiceLimit(0)==Math.Max(ForcesRules.BaseService,cap-un/2-w.ServiceMoneyLoss(0))&&w.ServiceLimit(0)<cap,"every two unhappy citizens take one place off the limit ("+w.ServiceLimit(0)+" of "+cap+")");
   w.gold=0;w.nations[0].gold=0;int net=w.BudgetDetail(0).Net;Check(w.ServiceMoneyLoss(0)==Math.Max(0,-net),"an empty treasury that loses gold takes a place for each gold lost (net "+net+")");
   int count=w.units.Count(u=>u.owner==0);for(int k=0;k<12;k++)w.Add(0,2,c.x,c.y);Check(w.ServiceRoom(0)<0&&w.RaiseReason(0,2,c).StartsWith("Requires 1 service"),"over the limit nothing more is raised ("+w.RaiseReason(0,2,c)+")");
   w.ForcesTurnForChecks(0);Check(w.units.Count(u=>u.owner==0)==count+12,"and nobody already serving is sent home");
   w.units.RemoveAll(u=>u.owner==0&&ForcesRules.Formation(u.type));Check(w.EmergencyLevy(0,2)&&w.RaiseReason(0,2,c)=="","a realm with no soldier at all may always raise a Warrior ("+w.RaiseReason(0,2,c)+")");
   Check(w.Raise(0,2,c)==""&&!w.EmergencyLevy(0,2),"one, not a second");}
  // 10. Rivals keep to the same rule over forty turns: every soldier has a home town, every order a town of its own people.
  {var w=Fresh(313);Turn(w,40);
   Check(w.units.Where(u=>ForcesRules.Formation(u.type)&&w.cities.Any(c=>c.owner==u.owner)).All(u=>w.cities.Any(c=>c.id==u.homeCity&&c.owner==u.owner)),"every formation has a home town of its own people");
   Check(Enumerable.Range(1,w.civCount-1).All(o=>w.ForceOrders(o).All(x=>x.kind!=0||x.held||w.cities.Any(c=>c.id==x.city&&c.owner==o))),"every rival order is raised in one of its own towns");
   Check(Enumerable.Range(1,w.civCount-1).Any(o=>w.units.Any(u=>u.owner==o&&ForcesRules.Formation(u.type))),"rivals still field soldiers");Check(w.Valid(),"the game stays valid");}
  // 11. An automatic town's focus is steady (owner report, 20 Dec 2026: gold a turn swung between -1 and +87 every turn).
  {var w=Fresh(314);var c=Home(w);foreach(int start in new[]{0,2,4}){c.focus=start;for(int k=0;k<4;k++)c.focus=w.ManagedFocus(c,w.BudgetDetail(0).Net);int held=c.focus;c.focus=w.ManagedFocus(c,w.BudgetDetail(0).Net);Check(c.focus==held,"starting from focus "+start+" the town settles on one focus ("+held+" then "+c.focus+")");}
   c.focus=4;int with=w.BudgetDetail(0).Net;c.focus=0;int without=w.BudgetDetail(0).Net;c.focus=4;int then=w.ManagedFocus(c,with);Check(then==1||(then==4)==(without<World.CommerceMargin),"a town leaves Commerce only when the budget holds without it (focus "+then+", budget without "+without+")");}
  // 12. An older save, where one town raised every soldier: loading it shares them out once among the towns with room.
  {var w=Fresh(315);var c=Home(w);var settler=w.Add(0,0,c.x+4,c.y);var second=w.Found(settler);
   if(second!=null){c.pop=6;second.pop=6;for(int k=0;k<6;k++){var u=w.Add(0,2,c.x,c.y);u.homeCity=c.id;}Check(w.HomeServing(c)>w.MusterOf(c),"the town carries more than it can supply");
    w.version=48;var old=SaveCompaction.FromSave(UnityEngine.JsonUtility.ToJson(w));old.UpgradeSave();var a=old.cities.First(x=>x.id==c.id);var b=old.cities.First(x=>x.id==second.id);
    Check(old.version==World.SaveVersion&&old.HomeServing(a)<=old.MusterOf(a)&&old.HomeServing(b)>0&&old.units.Count(u=>u.owner==0)==w.units.Count(u=>u.owner==0)&&old.Valid(),"loading shares them out and loses nobody ("+old.HomeServing(a)+" of "+old.MusterOf(a)+" at home, "+old.HomeServing(b)+" at the second town)");
    string once=string.Join(",",old.units.Select(u=>u.homeCity.ToString()).ToArray());old.UpgradeSave();Check(once==string.Join(",",old.units.Select(u=>u.homeCity.ToString()).ToArray()),"loading twice changes nothing");}}
 }
}
public partial class World {internal void ResetNetworksForChecks(){networks=null;}}
}
