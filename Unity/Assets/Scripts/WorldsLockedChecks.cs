using System;
using System.Linq;
namespace ParadigmRealm {
// Checks of the worlds locked out of new games and of the elf, orc and dwarf civilisations as home rivals (owner decisions,
// 19 Dec 2026; Realms.cs, Civilisations.cs), run from ContentChecks. Run() alone throws at the first failure.
public static class WorldsLockedChecks {
 public static void Run(){Run((ok,what)=>{if(!ok)throw new Exception("failed: "+what);});}
 static World Game(int seed,int civs,int civChoice,int worlds,bool fantasy){var w=World.New(seed,"Check",0,1,1,0,2,2,civs,civChoice,hex:true,peoplesPerWorld:2,wild:true,rations:true,worlds:worlds,fantasyRivals:fantasy);w.nationalForces=true;w.dormantWorlds=true;w.EnableStatecraft();w.EnableGarrisons();w.EnableMaterials();w.EnableDimensions();return w;}
 public static void Run(Action<bool,string> check)
 {
  // The engine alone still makes every world, so older checks and probes are as they were.
  {var w=World.New(611,hex:true);check(w.RealmsHere==World.RealmCount&&Enumerable.Range(1,World.RealmCount).All(w.WorldMade)&&Enumerable.Range(0,w.civCount).Any(w.IsNativeNation),"World.New alone still makes all seven worlds and their peoples");}
  // Locked out: the home world alone.
  int elf=CivilisationCatalog.FantasyPeoples(SpeciesPeoples.Elves)[0];
  {var w=Game(612,7,elf,0,true);
   check(!w.HasRealms&&w.RealmsHere==0&&w.tiles.Length==w.Width*w.MainHeight&&w.tiles.All(t=>t.realm==0&&t.gateLink==0),"a game with every world locked out is the home world alone, with no gateway");
   check(w.civCount==7&&Enumerable.Range(0,w.civCount).All(o=>!w.IsNativeNation(o)&&w.nations[o].homeBorn),"it has no people of another world: all seven civilisations are home civilisations");
   check(w.nations[0].civ==elf&&w.civilisationName==CivilisationCatalog.Names[elf],"the player can be an elf civilisation");
   var species=Enumerable.Range(1,6).Select(o=>CivilisationCatalog.FantasySpeciesOf(w.nations[o].civ)).ToList();
   check(species.All(s=>s>0)&&CivilisationCatalog.FantasySpecies.All(s=>species.Count(x=>x==s)==2)&&Enumerable.Range(1,6).Select(o=>w.nations[o].civ).Distinct().Count()==6&&Enumerable.Range(1,6).All(o=>w.nations[o].civ!=elf),"six rivals are two elf, two orc and two dwarf civilisations, none twice and none the player's");
   check(w.SurvivingRivals().Count==6&&!w.ConquestAchieved(0)&&Enumerable.Range(1,6).All(o=>!w.SealedApart(0,o)),"they count as rivals for conquest and are not sealed apart from the player");
   check(w.Valid(),"the game is valid at the start: "+w.WhyInvalid());
   var founder=w.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(founder!=null)w.Found(founder);
   var founded=new bool[7];// a rival may fall to another before the end (one did in this game), so who founded is noted as it goes
   bool sound=true;string why="";for(int t=0;t<80&&sound;t++){w.EndTurn();foreach(var c in w.cities)if(c.owner<7)founded[c.owner]=true;if(!w.Valid()){sound=false;why="turn "+w.turn+": "+w.WhyInvalid();}}
   check(sound,"eighty turns with elf, orc and dwarf rivals stay valid "+why);
   check(Enumerable.Range(1,6).All(o=>founded[o])&&w.cities.Count(c=>c.owner!=0)>=8,"every such rival has founded a city and they have spread ("+string.Join("; ",Enumerable.Range(1,6).Select(o=>w.NationName(o)+" "+w.cities.Count(c=>c.owner==o)+" cities, "+w.units.Count(u=>u.owner==o)+" units"+(w.Survives(o)?"":", gone")))+")");
   check(w.gatesLocked&&(w.openedGates==null||w.openedGates.Count==0)&&w.units.All(u=>w.At(u.x,u.y).realm==0),"nothing opens and nobody leaves the home world");
   check(Enumerable.Range(1,6).All(o=>!w.Survives(o)||w.nations[o].tech.Count(a=>a)>=3),"they research as home rivals do ("+string.Join("; ",Enumerable.Range(1,6).Select(o=>w.NationName(o)+" "+w.nations[o].tech.Count(a=>a)+(w.Survives(o)?"":" gone")+", "+w.cities.Count(c=>c.owner==o)+" cities, science "+w.cities.Where(c=>c.owner==o).Sum(c=>w.Yield(c)[2])+", "+string.Join(" ",w.cities.Where(c=>c.owner==o).Select(c=>World.BuildName(c.buildingProject<0?36:c.buildingProject)+(w.Disorder(c)?"!":"")))))+")");
  }
  // The kingdoms as rivals when that is chosen.
  {var w=Game(613,5,0,0,false);check(!w.HasRealms&&Enumerable.Range(1,4).All(o=>CivilisationCatalog.Enabled[w.nations[o].civ]&&!CivilisationCatalog.InFantasyWorld(w.nations[o].civ)),"with the kingdoms chosen the rivals are kingdoms");}
  // One world switched back on: only that world, its gateway and its peoples.
  {var w=Game(614,3,0,World.WorldBit(1),false);var gates=w.tiles.Where(t=>t.realm==0&&t.gateLink>0).ToList();var natives=Enumerable.Range(0,w.civCount).Where(w.IsNativeNation).ToList();
   check(w.HasRealms&&w.WorldMade(1)&&Enumerable.Range(2,World.RealmCount-1).All(r=>!w.WorldMade(r)),"with one world switched on only that world is made");
   check(gates.Count+w.gateShortfall==1&&gates.All(g=>w.GateTwin(g).realm==1)&&natives.Count==2&&natives.All(o=>CivilisationCatalog.NativeRealm(w.nations[o].civ)==1),"it has one gateway and that world's peoples only");
   check(w.Valid(),"such a game is valid: "+w.WhyInvalid());var founder=w.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(founder!=null)w.Found(founder);
   bool sound=true;string why="";for(int t=0;t<30&&sound;t++){w.EndTurn();if(!w.Valid()){sound=false;why="turn "+w.turn+": "+w.WhyInvalid();}}check(sound,"and stays valid for thirty turns "+why);}
 }
 // How long turns take with every world and with none: "Measure" from the runner prints both.
 public static void Measure()
 {
  foreach(int worlds in new[]{World.AllWorlds,0}){
   var w=World.New(4242,"Measure",0,1,1,0,3,2,6,0,hex:true,peoplesPerWorld:10,wild:true,rations:true,worlds:worlds);w.nationalForces=true;w.dormantWorlds=true;w.barbarians=true;w.EnableStatecraft();w.EnableGarrisons();w.EnableMaterials();w.EnableDimensions();
   var founder=w.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(founder!=null)w.Found(founder);var clock=new System.Diagnostics.Stopwatch();
   Console.WriteLine("MEASURE "+(worlds==0?"home world alone":"all seven worlds")+": "+w.tiles.Length+" tiles, "+w.civCount+" civilisations");
   foreach(int upTo in new[]{50,100,150}){clock.Restart();int from=w.turn;while(w.turn<upTo&&w.result=="")w.EndTurn();clock.Stop();Console.WriteLine("MEASURE   turns "+from+"-"+w.turn+": "+(clock.ElapsedMilliseconds/Math.Max(1,w.turn-from))+" ms a turn, "+w.cities.Count+" cities, "+w.units.Count+" units"+(w.Valid()?"":" INVALID "+w.WhyInvalid()));}
  }
 }
}
}
