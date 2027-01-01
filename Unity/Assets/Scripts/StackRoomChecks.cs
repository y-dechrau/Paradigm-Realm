using System;
using System.Linq;
namespace ParadigmRealm {
// How many soldiers a tile holds, and a town stormed from several sides (owner, 1 Jan 2027).
public static class StackRoomChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Stacks: "+what);}
 public static void Run(){
  var w=World.New(433,"Stacks",0,1,1,0,1,2,3,hex:true,natives:false,rations:true);var home=w.Found(w.units.First(u=>u.owner==0&&u.type==0));var theirs=w.cities.First(c=>c.owner==1);w.units.Clear();if(w.animals!=null)w.animals.Clear();
  foreach(var c in new[]{home,theirs})foreach(var t in w.TilesAround(c.x,c.y,3)){t.terrain=0;t.woods=0;t.resource=0;t.fort=false;t.ruin=false;t.oldSite=0;t.gateLink=0;t.village=false;}w.RebuildTerritory();
  var ring=w.TilesAround(home.x,home.y,1).Where(t=>w.Distance(t.x,t.y,home.x,home.y)==1).ToList();var open=ring[0];var fort=ring.First(t=>t!=open&&w.Distance(t.x,t.y,open.x,open.y)==1);fort.fort=true;
  Check(w.SoldierRoom(0,open.x,open.y)==3&&w.SoldierRoom(0,fort.x,fort.y)==4&&w.SoldierRoom(0,home.x,home.y)==5&&w.SoldierRoom(1,home.x,home.y)==3,"three on open ground, four in a fort, five in a town of one's own");
  Action<Tile,int,string> fill=(to,room,name)=>{for(int k=0;k<=room;k++){var from=to==open?fort:open;var u=w.Add(0,2,home.x,home.y);if(to.x==home.x&&to.y==home.y){u.x=open.x;u.y=open.y;}u.moves=9;bool moved=w.Move(u,to.x,to.y);Check(moved==(k<room),name+" holds "+room+" ("+(k+1)+" "+(moved?"entered":"kept out: "+w.MoveProblem(u,to.x,to.y))+")");if(k==room)Check(w.MoveProblem(u,to.x,to.y).Contains("holds "+room+" soldiers"),"and says so");}w.units.Clear();};
  fill(open,3,"open ground");fill(fort,4,"a fort");fill(w.At(home.x,home.y),5,"a town");
  // A town's full garrison sets out: three go, two stay, and nobody is lost. An older game's crowd of six is valid and may leave.
  for(int k=0;k<5;k++)w.Add(0,2,home.x,home.y);var lead=w.units[0];foreach(var u in w.units)u.moves=4;w.JoinStack(lead);Check(w.Move(lead,open.x,open.y)&&w.units.Count(u=>u.x==open.x&&u.y==open.y)==3&&w.units.Count(u=>u.x==home.x&&u.y==home.y)==2,"three of five leave the town together and two stay");
  w.units.Clear();for(int k=0;k<6;k++)w.Add(0,2,open.x,open.y).moves=4;Check(w.Valid(),"six on a tile in an older game stay where they are");Check(w.Move(w.units[0],home.x,home.y)&&w.units.Count==6,"and can walk away");
  // A stack goes round a tile that has no room for all of it.
  w.units.Clear();var far=w.TilesAround(home.x,home.y,3).First(t=>w.Distance(t.x,t.y,home.x,home.y)==3);
  {var a=w.Add(0,2,home.x,home.y);var b=w.Add(0,2,home.x,home.y);var c=w.Add(0,2,home.x,home.y);w.JoinStack(a);w.Reveal();var way=w.Route(a,far.x,far.y);Check(way.Count>0,"a stack finds its way");var inWay=w.Add(0,2,way[0].x,way[0].y);var round=w.Route(a,far.x,far.y);Check(round.Count>0&&!round.Take(round.Count-1).Any(t=>t.x==inWay.x&&t.y==inWay.y),"and goes round a soldier in the way instead of leaving one of its own behind");}
  {w.units.Clear();var s=w.Add(0,0,home.x,home.y);for(int k=0;k<3;k++)w.Add(0,2,home.x,home.y);w.JoinStack(s);w.Reveal();var way=w.Route(s,far.x,far.y);var inWay=w.Add(0,2,way[0].x,way[0].y);var round=w.Route(s,far.x,far.y);Check(round.Count>0&&!round.Take(round.Count-1).Any(t=>t.x==inWay.x&&t.y==inWay.y),"a settler leading its escort goes round him too");}
  // Storming: two stacks beside a town strike together; a soldier alone, one dug in and one without moves are left out.
  w.units.Clear();w.met[1]=true;w.SetWar(1,true);var at=w.TilesAround(theirs.x,theirs.y,1).Where(t=>w.Distance(t.x,t.y,theirs.x,theirs.y)==1).ToList();var guard=w.Add(1,2,theirs.x,theirs.y);guard.fortified=true;w.Reveal();
  Func<int,int,Unit[]> stack=(owner,side)=>{var three=Enumerable.Range(0,3).Select(k=>w.Add(owner,2,at[side].x,at[side].y)).ToArray();foreach(var u in three)u.moves=4;if(owner==0)w.JoinStack(three[0]);return three;};
  var one=stack(0,0);int dealt1,dealt2,taken;w.Exchange(one[0],guard,out dealt1,out taken);Check(w.AttackGroup(one[0],theirs.x,theirs.y).Count==3,"one stack of three strikes as three");
  var two=stack(0,2);w.Exchange(one[0],guard,out dealt2,out taken);Check(w.AttackGroup(one[0],theirs.x,theirs.y).Count==6&&dealt2>=dealt1&&w.SiegeNote(one[0],theirs.x,theirs.y).Contains("6 soldiers on 2 sides"),"two stacks strike as six, and the preview says so ("+w.SiegeNote(one[0],theirs.x,theirs.y)+")");
  Check(w.AttackGroup(one[0]).Count==3,"against a unit in the open a stack fights alone");
  two[0].fortified=true;two[1].moves=0;Check(w.AttackGroup(one[0],theirs.x,theirs.y).Count==4,"one dug in or spent takes no part");two[0].fortified=false;two[1].moves=4;w.LeaveStack(two[0]);Check(w.AttackGroup(one[0],theirs.x,theirs.y).Count==3,"nor do soldiers in no stack");
  w.JoinStack(two[0]);int hp=one.Concat(two).Sum(u=>u.hp);int dealt,hurt;w.Exchange(one[0],guard,out dealt,out hurt);w.Move(one[0],theirs.x,theirs.y);Check(one.Concat(two).All(u=>!w.units.Contains(u)||u.moves==0)&&hp-one.Concat(two).Sum(u=>Math.Max(0,u.hp))<=hurt,"all six spend their move and share the damage once");
  // Four in a fort strike as four, as the preview said, and a town they take has a town's room for them.
  {w.units.Clear();var near=at[0];near.fort=true;var weak=w.Add(1,2,theirs.x,theirs.y);weak.hp=1;var four=Enumerable.Range(0,4).Select(k=>w.Add(0,2,near.x,near.y)).ToArray();foreach(var u in four)u.moves=4;w.JoinStack(four[0]);w.Reveal();Check(w.AttackGroup(four[0],theirs.x,theirs.y).Count==4,"four in a fort strike as four");
   w.Move(four[0],theirs.x,theirs.y);Check(theirs.owner==0&&four.All(u=>u.moves==0)&&four.Count(u=>w.units.Contains(u)&&u.x==theirs.x&&u.y==theirs.y)==four.Count(u=>w.units.Contains(u)),"all of them fight, and all walk into the town they took ("+four.Count(u=>u.x==theirs.x&&u.y==theirs.y)+")");theirs.owner=1;near.fort=false;w.RebuildTerritory();}
  // A rival does the same, and its plan keeps to three on a side.
  w.units.Clear();var foeAt=w.TilesAround(home.x,home.y,1).Where(t=>w.Distance(t.x,t.y,home.x,home.y)==1).ToList();w.Add(0,2,home.x,home.y);for(int s=0;s<2;s++)for(int k=0;k<3;k++)w.Add(1,2,foeAt[s*2].x,foeAt[s*2].y).moves=4;Check(w.AttackGroup(w.units.First(u=>u.owner==1),home.x,home.y).Count==6,"a rival's soldiers on two sides storm together");
  Check(w.Valid(),"the game stays valid");}
}
}
