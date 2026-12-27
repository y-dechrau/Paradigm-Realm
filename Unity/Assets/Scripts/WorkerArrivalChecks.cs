using System;
using System.Linq;
namespace ParadigmRealm {
// Checks that a rival worker begins the job it was sent for on arrival (BeginSentJobs, InfrastructureAI.cs), run from ContentChecks.
public static class WorkerArrivalChecks {
 public static void Run(Action<bool,string> check)
 {
  var w=World.New(343,"Arrival",0,1,1,0,1,2,3,hex:true,natives:false,rations:true);
  if(!w.cities.Any(c=>c.owner==1))w.Found(w.units.First(u=>u.owner==1&&u.type==0));w.RebuildTerritory();var home=w.cities.First(c=>c.owner==1);int hx=home.x,hy=home.y;w.nations[1].tech[TechnologyCatalog.Index("agriculture")]=true;
  Tile field=null;foreach(var t in w.tiles.Where(t=>t.owner==1&&(t.x!=hx||t.y!=hy))){t.terrain=0;t.resource=0;t.woods=0;if(field==null&&w.JobReason(new Unit{owner=1,type=1,x=t.x,y=t.y,moves=1},2)=="")field=t;}
  check(field!=null,"the arrival checks have a field to farm");if(field==null)return;
  if(w.animals!=null)w.animals.Clear();int cell=field.y*w.Width+field.x;
  var u=w.Add(1,1,field.x,field.y);Action send=()=>{u.job=0;u.jobTurns=0;u.hasOrder=false;u.flee=0;u.moves=w.MaxMoves(u);u.sentJob=2;u.sentCell=cell;};
  send();w.BeginSentJobs(1);check(u.job==2&&u.sentJob==0,"a rival worker begins its farm on arrival");
  send();u.sentCell=cell+1;w.BeginSentJobs(1);check(u.job==0,"but not on a tile it was not sent to");
  send();u.hasOrder=true;w.BeginSentJobs(1);check(u.job==0,"nor while it is still on its way");
  send();var soldier=w.Add(0,2,field.x,field.y);soldier.x=hx;soldier.y=hy;foreach(int d in new[]{1,-1}){var by=w.Step(field.x,field.y,d,0);if(by!=null){soldier.x=by.x;soldier.y=by.y;break;}}
  w.war[1]=true;w.Reveal();foreach(var g in w.units.Where(g=>g.owner==1&&World.Power[g.type]>0).ToList()){g.x=hx;g.y=hy;}w.BeginSentJobs(1);check(u.job==0,"nor with an enemy soldier beside it");w.war[1]=false;w.units.Remove(soldier);
  send();field.farm=true;w.BeginSentJobs(1);check(u.job==0,"nor where the farm already stands");field.farm=false;
  Borders(check);
  u.owner=0;send();w.BeginSentJobs(0);check(u.job==0,"and your own workers are left to you");
 }
 // Workers and wild animals inside borders (owner, 27 Dec 2026): no running inside anybody's land, and one that ran in from outside goes on with its work.
 static void Borders(Action<bool,string> check)
 {
  var g=World.New(265,"Borders",0,1,1,0,1,2,4,hex:true,natives:false,wild:true,rations:true);var c=g.Found(g.units.First(x=>x.owner==0&&x.type==0));if(!g.cities.Any(x=>x.owner==1))g.Found(g.units.First(x=>x.owner==1&&x.type==0));g.RebuildTerritory();g.Reveal();foreach(var x in g.units.Where(x=>x.owner==0).ToList())g.units.Remove(x);g.animals.Clear();
  Func<Tile,bool> dry=t=>t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain);
  var hand=g.Add(0,1,c.x,c.y);var lion=new Animal{id=9901,kind=0};g.animals.Add(lion);
  Action<Tile> beside=t=>{var by=g.tiles.First(n=>n!=t&&dry(n)&&g.Distance(n.x,n.y,t.x,t.y)==1);lion.x=by.x;lion.y=by.y;/* the list by place is made anew when the number of animals changes */if(g.animals.Count>1)g.animals.RemoveAt(1);else g.animals.Add(new Animal{id=9902,kind=0,hp=0});};
  Action<Tile,bool> put=(t,auto)=>{hand.x=t.x;hand.y=t.y;hand.flee=0;hand.fleeEnemy=false;hand.job=0;hand.jobTurns=0;hand.hasOrder=false;hand.autoWork=auto;hand.moves=g.MaxMoves(hand);beside(t);};
  foreach(int owner in new[]{0,1})
  {
   var land=g.tiles.FirstOrDefault(t=>dry(t)&&t.owner==owner&&!g.cities.Any(x=>x.x==t.x&&x.y==t.y));if(land==null){check(false,"the border checks have land of "+owner);continue;}string whose=owner==0?"its own":"another civilisation's";
   put(land,false);hand.job=2;hand.jobTurns=3;g.WorkersFlee(0);check(hand.flee==0&&hand.job==2&&hand.jobTurns==3,"a worker at work inside "+whose+" borders does not notice an animal beside it");
   put(land,true);g.WorkersFlee(0);check(hand.flee==0&&hand.autoWork,"nor does one on auto inside "+whose+" borders");
   // It ran in from outside and the animal is still about.
   var wild=g.tiles.Where(t=>dry(t)&&t.owner<0).OrderBy(t=>g.Distance(t.x,t.y,land.x,land.y)).First(t=>g.Distance(t.x,t.y,land.x,land.y)>=2);
   put(land,false);hand.flee=1;hand.fleeAuto=true;hand.fleeX=wild.x;hand.fleeY=wild.y;hand.fleeJob=0;hand.fleeOrder=false;hand.fleeRoad=false;g.WorkersFlee(0);check(hand.flee==0&&hand.autoWork,"an auto worker that ran into "+whose+" borders goes on working at once");
   put(land,false);hand.flee=1;hand.fleeAuto=false;hand.fleeJob=2;hand.fleeJobTurns=3;hand.fleeOrder=false;hand.fleeRoad=false;hand.fleeX=land.x;hand.fleeY=land.y;g.WorkersFlee(0);check(hand.flee==0&&hand.job==2&&hand.jobTurns==3,"a task inside "+whose+" borders is taken up with the animal still there");
   var next=g.tiles.FirstOrDefault(t=>dry(t)&&t.owner==owner&&t!=land&&g.Distance(t.x,t.y,land.x,land.y)==1);if(next==null){check(false,"the border checks have two fields of "+owner);continue;}
   put(land,false);hand.flee=1;hand.fleeAuto=false;hand.fleeJob=0;hand.fleeJobTurns=0;hand.fleeOrder=true;hand.fleeNext=2;hand.fleeDX=next.x;hand.fleeDY=next.y;hand.fleeX=wild.x;hand.fleeY=wild.y;g.WorkersFlee(0);check(hand.flee==0&&hand.hasOrder&&hand.destinationX==next.x&&hand.destinationY==next.y&&hand.nextJob==2,"a worker bound for a place inside "+whose+" borders goes on there, and what it was to do there is kept");
   put(land,false);hand.flee=1;hand.fleeOrder=true;hand.fleeNext=0;hand.fleeDX=wild.x;hand.fleeDY=wild.y;hand.fleeX=wild.x;hand.fleeY=wild.y;beside(wild);for(int turns=0;turns<3;turns++)g.WorkersFlee(0);check(hand.flee==1&&!hand.hasOrder,"but it does not run in and out of "+whose+" borders while an animal is on its way");
   put(land,false);hand.flee=2;hand.fleeOrder=false;hand.fleeJob=4;hand.fleeJobTurns=1;hand.fleeX=wild.x;hand.fleeY=wild.y;g.WorkersFlee(0);check(hand.flee==0&&hand.job==0,"a worker that cannot get back does not finish its job on another tile");hand.fleeOrder=false;
   put(land,false);hand.flee=1;hand.fleeAuto=false;hand.fleeRoad=false;hand.fleeOrder=false;hand.fleeJob=0;hand.fleeJobTurns=0;hand.fleeNext=0;hand.fleeX=wild.x;hand.fleeY=wild.y;beside(wild);g.WorkersFlee(0);check(hand.flee==0&&hand.job==0&&!hand.hasOrder,"a worker with no task that ran inside "+whose+" borders is free there at once");

   put(land,false);hand.flee=1;hand.fleeAuto=false;hand.fleeJob=2;hand.fleeJobTurns=3;hand.fleeX=wild.x;hand.fleeY=wild.y;beside(wild);g.WorkersFlee(0);check(hand.flee==1&&hand.x==land.x&&hand.y==land.y&&!hand.hasOrder,"a task outside waits while an animal is beside the place, and the worker runs no further from "+whose+" land");
  }
 }
}
}
