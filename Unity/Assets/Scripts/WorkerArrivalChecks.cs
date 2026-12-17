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
  u.owner=0;send();w.BeginSentJobs(0);check(u.job==0,"and your own workers are left to you");
 }
}
}
