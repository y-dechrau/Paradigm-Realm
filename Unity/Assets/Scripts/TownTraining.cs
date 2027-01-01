using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Where soldiers are trained (owner, 1 Jan 2027: "if you raise units in different settlements then each of those units gets trained at the
// same time, if you choose for three to be built in one city then they will be trained one at a time"). Before, the whole realm had one
// list and its arms went down it, so a unit in one town waited for a unit in another.
//  - Every town with an order is a line of its own; within a town the orders are worked one after another, in the list's order. A refit or
//    replacement counts to the town the soldier stands in.
//  - A line has the smiths' base (ForcesRules.BaseArms), what its own town makes (levies, workshop, factory, barracks, military
//    priority) and an equal share of what the towns with nothing to train make; Iron adds its part to all. One town alone is exactly as
//    fast as before. ArmsOutput is the sum of the lines, so nothing is made twice.
public partial class World {
 public class ArmsPlan {public Dictionary<int,int> own=new Dictionary<int,int>();public int total;public bool iron;}
 public ArmsPlan PlanArms(int owner){var p=new ArmsPlan{iron=HasResource(owner,2)};
  foreach(var c in cities){if(c.owner!=owner||Disorder(c))continue;int a=ForcesRules.CityArms+(HasBuilding(c,30)?ForcesRules.WorkshopArms:0)+(HasBuilding(c,40)?ForcesRules.FactoryArms:0)+(HasBuilding(c,32)?ForcesRules.BarracksArms:0)+ArmyBudget(c);p.own[c.id]=a;p.total+=a;}
  return p;}
 // The town whose line an order is worked in; -1 for one that only waits for room.
 public int TrainingTown(int owner,ForceOrder o){if(o.held)return -1;/* a town that is lost trains nobody: its orders join the capital's line */if(o.kind==0)return cities.Any(c=>c.id==o.city&&c.owner==owner)?o.city:nations[owner].capital;var u=units.Find(x=>x.id==o.unit);var c=u!=null?CityUnder(u):null;return c!=null?c.id:nations[owner].capital;}
 public List<int> TrainingLines(int owner){var l=new List<int>();foreach(var o in Orders(owner)){int t=TrainingTown(owner,o);if(t!=-1&&!l.Contains(t))l.Add(t);}return l;}
 public bool TownTraining(City c){return c!=null&&Orders(c.owner).Any(o=>TrainingTown(c.owner,o)==c.id);}
 // Arms a turn for each line.
 public static int[] LineArms(ArmsPlan p,List<int> lines){
  int n=lines.Count;var give=new int[n];if(n==0)return give;int idle=p.total;for(int i=0;i<n;i++){int own;p.own.TryGetValue(lines[i],out own);give[i]=ForcesRules.BaseArms+own;idle-=own;}
  for(int i=0;i<n;i++)give[i]+=idle/n+(i<idle%n?1:0);
  if(p.iron){int more=(ForcesRules.BaseArms*n+p.total)*ForcesRules.IronPercent/100;for(int i=0;i<n;i++)give[i]+=more/n+(i<more%n?1:0);}
  return give;}
 // Turns until each order is done, worked out as ForcesTurn works. next: one more order, put last, for the card's promise.
 public List<int> OrderTurns(int owner){return OrderTurns(owner,PlanArms(owner),null);}
 public List<int> OrderTurns(int owner,ArmsPlan plan,ForceOrder next){
  var list=Orders(owner).ToList();if(next!=null)list.Add(next);var town=list.Select(o=>TrainingTown(owner,o)).ToList();var left=list.Select(o=>Math.Max(0,o.cost-o.paid)).ToList();var turns=list.Select(o=>o.held?0:-1).ToList();
  List<int> lines=null;int[] arms=null;
  for(int t=1;t<=999&&turns.Contains(-1);t++){
   if(lines==null){lines=new List<int>();for(int i=0;i<list.Count;i++)if(turns[i]==-1&&!lines.Contains(town[i]))lines.Add(town[i]);arms=LineArms(plan,lines);}
   var a=(int[])arms.Clone();bool done=false;for(int i=0;i<list.Count;i++){if(turns[i]!=-1)continue;int k=lines.IndexOf(town[i]),give=Math.Min(a[k],left[i]);left[i]-=give;a[k]-=give;if(left[i]==0){turns[i]=t;done=true;}}
   if(done)lines=null;}
  return turns;}
 // Turns a new formation ordered in this town now would take.
 public int TurnsIfRaised(int owner,ArmsPlan plan,City at,int type,int cost){if(at==null)return -1;return OrderTurns(owner,plan,new ForceOrder{kind=0,type=type,city=at.id,cost=Math.Max(1,cost)}).Last();}
 // Moves an order before or after the next one of the same town: what other towns train does not stand in its way.
 public int SameTownOrder(int owner,int index,int dir){var list=Orders(owner);if(index<0||index>=list.Count||list[index].held)return -1;int t=TrainingTown(owner,list[index]);for(int j=index+dir;j>=0&&j<list.Count;j+=dir)if(TrainingTown(owner,list[j])==t)return j;return -1;}
 public bool MoveForceOrder(int owner,int index,int dir){int j=SameTownOrder(owner,index,dir);if(j<0)return false;var list=Orders(owner);var k=list[index];list[index]=list[j];list[j]=k;return true;}
}
public static class TownTrainingChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Training: "+what);}
 public static void Run(){
  var w=World.New(321,"Training",0,1,1,0,1,2,3,hex:true,natives:false,rations:true);w.nationalForces=true;var a=w.Found(w.units.First(u=>u.owner==0&&u.type==0));
  Func<string,City> town=name=>{var t=w.tiles.First(x=>x.realm==0&&!PixelArt.IsWater(x.terrain)&&!World.IsImpassable(x.terrain)&&w.cities.All(k=>w.Distance(k.x,k.y,x.x,x.y)>4)&&!w.units.Any(u=>u.x==x.x&&u.y==x.y));var c=new City{id=w.nextId++,owner=0,x=t.x,y=t.y,name=name,pop=8,age=40};w.cities.Add(c);return c;};
  var b=town("Second");var d=town("Third");a.pop=8;a.age=40;foreach(var c in w.cities.Where(c=>c.owner==0))c.entertainers=Math.Max(0,c.pop-w.ContentSlots(c));w.units.RemoveAll(u=>u.owner==0&&ForcesRules.Formation(u.type));w.gold=w.nations[0].gold=900;
  Action<City> raise=c=>{string why=w.Raise(0,2,c);Check(why=="","a Warrior can be ordered in "+c.name+" ("+why+")");};
  int alone=w.ArmsOutput(0);
  raise(a);raise(b);raise(d);var turns=w.OrderTurns(0);Check(turns.Max()-turns.Min()<=1,"three towns train at the same time ("+string.Join(", ",turns.Select(t=>t.ToString()).ToArray())+" turns)");
  Check(World.LineArms(w.PlanArms(0),w.TrainingLines(0)).Sum()==w.ArmsOutput(0),"the lines add up to the realm's arms");
  w.ForcesTurnForChecks(0);Check(w.ForceOrders(0).Count(o=>o.paid>0)==3,"all three are worked on in the same turn");
  w.ForceOrders(0).ToList().ForEach(o=>w.CancelForceOrder(0,o.id));raise(a);int one=w.OrderTurns(0)[0];raise(a);raise(a);turns=w.OrderTurns(0);
  Check(w.ArmsOutput(0)==alone&&turns[0]==one&&turns[1]>turns[0]&&turns[2]>turns[1],"three in one town are trained one after another, the first as fast as ever ("+string.Join(", ",turns.Select(t=>t.ToString()).ToArray())+" turns)");
  w.ForcesTurnForChecks(0);Check(w.ForceOrders(0)[0].paid>0&&w.ForceOrders(0)[1].paid==0&&w.ForceOrders(0)[2].paid==0,"only the first is worked on");
  int later=w.TurnsIfRaised(0,w.PlanArms(0),a,2,20),sooner=w.TurnsIfRaised(0,w.PlanArms(0),b,2,20);Check(sooner<later,"a card promises the free town sooner ("+sooner+" against "+later+")");
  Check(!w.MoveForceOrder(0,0,-1)&&w.MoveForceOrder(0,1,-1),"orders change places within their town");
  // A town that is lost stops training; its order goes on in the capital.
  w.ForceOrders(0).ToList().ForEach(o=>w.CancelForceOrder(0,o.id));raise(a);raise(b);int both=w.TrainingLines(0).Count;b.owner=1;Check(both==2&&w.TrainingLines(0).Count==1&&w.OrderTurns(0)[1]>w.OrderTurns(0)[0],"a captured town trains nobody for its old owner");b.owner=0;
  // What is promised is what happens.
  w.ForceOrders(0).ToList().ForEach(o=>w.CancelForceOrder(0,o.id));raise(a);raise(b);raise(a);turns=w.OrderTurns(0);var ids=w.ForceOrders(0).Select(o=>o.id).ToList();var real=new int[3];
  for(int t=1;t<=60&&w.ForceOrders(0).Count>0;t++){w.ForcesTurnForChecks(0);for(int i=0;i<3;i++)if(real[i]==0&&!w.ForceOrders(0).Any(o=>o.id==ids[i]))real[i]=t;}
  Check(real.SequenceEqual(turns),"each is ready on the turn the list says ("+string.Join(", ",turns.Select(t=>t.ToString()).ToArray())+" / "+string.Join(", ",real.Select(t=>t.ToString()).ToArray())+")");
 }
}
}
