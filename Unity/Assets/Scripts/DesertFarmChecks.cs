using System;
using System.Linq;
namespace ParadigmRealm {
// Desert is farmed only once Engineering can bring water to it (WorldContent.cs: Desert, DesertFarmMissing; owner order, 29 Dec 2026).
public static class DesertFarmChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Desert farms: "+what);}
 static int K(string id){return TechnologyCatalog.Index(id);}
 public static void Run(){
  Check(TechnologyCatalog.Eras[K(World.DesertFarmTech)]>TechnologyCatalog.Eras[K("agriculture")]+1,"the technology belongs to a later age than farming itself");
  Check(World.ActiveTechBenefits(K(World.DesertFarmTech)).Any(b=>b.Contains("farms")&&b.Contains(World.TerrainNames[3].ToLower())||b.Contains("farms")&&b.Contains(World.FantasyTerrainNames[3].ToLower())),"its card says so");
  foreach(bool fantasy in new[]{false,true}){
   var w=World.New(971,"Verdant Union",0,1,1,0,2,1,5,0,hex:true,natives:false,rations:true,worlds:World.WorldsInPlay,fantasyRivals:fantasy);var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));w.RebuildTerritory();
   foreach(var o in w.units.Where(u=>u.owner==0&&u.type==1).ToList())w.units.Remove(o);if(w.animals!=null)w.animals.Clear();
   var land=w.Workable(c).Where(t=>!World.WetForChecks(t.terrain)&&!World.IsImpassable(t.terrain)&&t.oldSite==0&&t.gateLink==0).ToList();var sand=land[0];foreach(var t in land){t.terrain=t==sand?3:8;t.woods=0;t.resource=0;t.farm=t!=sand;t.mine=false;t.road=true;t.cleared=true;}
   var worker=w.Add(0,1,sand.x,sand.y);Action rest=()=>{worker.moves=w.MaxMoves(worker);worker.job=0;};var me=w.nations[0];for(int k=0;k<me.tech.Length;k++)me.tech[k]=false;
   rest();Check(w.JobReason(worker,2).Contains(TechnologyCatalog.Called("agriculture")),"farming itself comes first: "+w.JobReason(worker,2));me.tech[K("agriculture")]=true;me.tech[K("wheel")]=true;
   string why=w.JobReason(worker,2);Check(why.Contains(TechnologyCatalog.Called(World.DesertFarmTech))&&why.Contains(w.LandName(3).ToLower())&&!w.StartJob(worker,2)&&w.JobTechMissing(0,2,sand)==why,"desert is refused and the reason names what is missing: "+why);
   Check(w.JobTechMissing(0,2,land[1])==""&&w.JobTechMissing(0,3,sand)==w.JobTechMissing(0,3),"other land and other work are as they were");
   me.tech[K(World.DesertFarmTech)]=true;rest();Check(w.JobReason(worker,2)==""&&w.JobTechMissing(0,2,sand)=="","and allowed once it is known: "+w.JobReason(worker,2));
   int food=w.TileYield(sand)[0];Check(w.StartJob(worker,2),"the work begins");for(int k=0;k<8&&!sand.farm;k++)w.EndTurn();Check(sand.farm&&w.TileYield(sand)[0]==food+2,"the farm is built and feeds as any other");rest();Check(w.JobReason(worker,2)!="","and only once");
   sand.resource=ResourceRegistry.All.ToList().FindIndex(r=>r.name=="Dates")+1;Check(w.ResourceDeveloped(c,sand),"dates in the desert are worked by it");sand.farm=false;sand.resource=0;
   // A Worker that manages by itself, as every rival's does, keeps off the desert until then and farms it afterwards.
   foreach(bool known in new[]{false,true}){me.tech[K(World.DesertFarmTech)]=known;rest();w.CancelActivity(worker);worker.x=sand.x;worker.y=sand.y;worker.autoWork=true;for(int k=0;k<12&&!sand.farm;k++)w.EndTurn();Check(sand.farm==known,"a Worker on auto "+(known?"farms the desert once it can":"leaves the desert alone"));}
   sand.farm=false;sand.realm=Infernal.Realm;rest();Check(!World.Desert(sand),"the Depths' brimstone is no desert");sand.realm=0;Check(w.Valid(),"the game stays valid"+w.WhyInvalid());
  }
 }
}
}
