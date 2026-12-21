using System;
using System.Linq;
namespace ParadigmRealm {
// "Learned from others" (21 Dec 2026): a people learns another race's soldier by fighting it, by taking a town, or by a
// defensive pact, and raises a weaker copy. Run with -ruleChecks; rule checks only, not a played game.
public static class ForeignArmsChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Foreign arms: "+what);}
 // The player a kingdom, rival 1 an elf people of the home map.
 static World Fresh(int seed,int rivalRace){var w=World.New(seed,"Arms",0,2,1,0,1,2,3,civChoice:-2,hex:true,natives:false,rations:true);w.nationalForces=true;
  w.nations[1].civ=CivilisationCatalog.FantasyPeoples(rivalRace).First();w.nations[1].homeBorn=true;
  var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));c.pop=12;c.entertainers=Math.Max(0,c.pop-w.ContentSlots(c));w.nations[0].gold=500;w.gold=500;return w;}
 static void Know(World w,int o,params string[] ids){foreach(var id in ids)w.nations[o].tech[TechnologyCatalog.Index(id)]=true;}
 public static void Run(){
  Check(World.LearnableOf(SpeciesPeoples.Elves).SequenceEqual(new[]{24,25})&&World.LearnableOf(SpeciesPeoples.Orcs).SequenceEqual(new[]{28,29,31})&&World.LearnableOf(SpeciesPeoples.Dwarves).SequenceEqual(new[]{33,34,35,36})&&!World.Learnable(26)&&!World.Learnable(30)&&!World.Learnable(27)&&!World.Learnable(4),"what can be learned: each race's formations, not its elites, healers or the common soldiers");
  // 1. By fighting.
  {var w=Fresh(551,SpeciesPeoples.Elves);var c=w.cities.First(x=>x.owner==0);Know(w,0,"archery");Check(w.RaceOf(1)==SpeciesPeoples.Elves&&w.RaceOf(0)==0,"the rival is an elf people");
   var mine=w.Add(0,2,c.x,c.y);var bow=w.Add(1,24,c.x,c.y);
   Check(w.Barred(0,24)&&w.RaiseReason(0,24,c).StartsWith("Only the elves")&&w.RaiseReason(0,24,c).Contains("It can be learned"),"before, the kingdom is refused and told how it could learn ("+w.RaiseReason(0,24,c)+")");
   for(int k=1;k<World.FightsToLearn;k++){w.StudyFight(mine,bow);Check(w.Studied(0,24)==k&&!w.Learned(0,24),"fight "+k+" is counted");}
   Check(w.ForeignArmsLine(0).Contains("Greenwood Bow "+(World.FightsToLearn-1)+"/"+World.FightsToLearn)&&w.RaiseReason(0,24,c).Contains((World.FightsToLearn-1)+" so far"),"the Forces page shows the count ("+w.ForeignArmsLine(0)+")");
   w.StudyFight(bow,mine);Check(w.Learned(0,24)&&!w.Barred(0,24)&&w.Studied(0,24)==0,"the fifth fight, attacking or defending, teaches it");
   Check(!w.Learned(1,2)&&w.ArmsNationForChecks(1).studiedUnits.Count==0,"the elves learn nothing from a Warrior");
   string why=w.RaiseReason(0,24,c);Check(why==""||why.Contains("woodland"),"it is raised like any soldier, the town's woods included ("+why+")");
   Check(w.FormationKnown(0,24)&&w.ForeignArmsLine(0).Contains("learned Greenwood Bow"),"it is on the raise list and the page says so");
   var copy=w.Add(0,24,c.x,c.y);var real=w.Add(1,24,c.x,c.y);copy.homeWord=real.homeWord=World.WordNone;
   Check(w.IsCopy(copy)&&!w.IsCopy(real)&&w.RaceStrength(copy,null,false)==w.RaceStrength(real,null,false)-World.CopyAttackLoss&&w.RaceStrength(copy,null,true)==w.RaceStrength(real,null,true)&&w.Strength(copy,null,false)<=w.Strength(real,null,false),"the copy has 1 attack less than the elves' own and the same defence");
   // Copies teach nobody.
   var u=Fresh(552,SpeciesPeoples.Orcs);var a=u.Add(0,24,0,0);var b=u.Add(1,28,0,0);u.StudyFight(a,b);Check(u.Studied(1,24)==0&&u.Studied(0,28)==1,"a kingdom's copy teaches the orcs nothing, while the kingdom studies their Warband");
   Check(!w.Barred(0,25)==false&&w.Barred(0,28),"learning one soldier opens no other");
   w.nationalForces=false;Check(!w.Learn(0,25,"x"),"nothing is learned in a game without national forces");}
  // A real attack on the map counts.
  {var w=Fresh(553,SpeciesPeoples.Orcs);var c=w.cities.First(x=>x.owner==0);w.DeclareWar(0,1);var spot=w.Workable(c).First(t=>!World.WetForChecks(t.terrain)&&(t.x!=c.x||t.y!=c.y)&&w.Distance(t.x,t.y,c.x,c.y)==1);
   foreach(var x in w.units.Where(x=>x.x==spot.x&&x.y==spot.y).ToList())w.units.Remove(x);
   var band=w.Add(1,28,spot.x,spot.y);var mine=w.Add(0,World.SwordsmanUnit,c.x,c.y);if(!w.AtWar(0,1)){w.met[1]=true;w.war[1]=true;}mine.moves=World.Moves[mine.type];bool war=w.AtWar(0,1);bool fought=war&&w.Move(mine,spot.x,spot.y);
   Check(fought&&(w.Studied(0,28)==1||w.Learned(0,28)),"an attack on a Warband is counted by the game itself (war "+war+", fought "+fought+", moves "+mine.moves+", "+w.Studied(0,28)+")");}
  // 2. By taking a town.
  {var w=Fresh(554,SpeciesPeoples.Dwarves);var mine=w.cities.First(x=>x.owner==0);var theirs=w.cities.FirstOrDefault(x=>x.owner==1);if(theirs==null)theirs=w.Found(w.units.First(x=>x.owner==1&&x.type==0));
   w.StudyCapture(theirs,1,0,false);Check(w.ArmsNationForChecks(0).learnedUnits.Count==0,"a town with no Barracks that is not the capital teaches nothing");
   theirs.buildings.Add(32);w.StudyCapture(theirs,1,0,false);Check(w.Learned(0,33)&&w.ArmsNationForChecks(0).learnedUnits.Count==1,"a town with a Barracks teaches the first dwarf soldier, the Hearthguard");
   w.StudyCapture(theirs,1,0,true);Check(!w.Learned(0,34),"the same town teaches nothing a second time");int keep=theirs.id;theirs.id=9001;theirs.buildings.Remove(32);w.StudyCapture(theirs,1,0,true);theirs.id=keep;Check(w.Learned(0,34),"their capital teaches the next, the Sapper");
   w.StudyCapture(mine,0,1,true);Check(w.ArmsNationForChecks(1).learnedUnits.Count==0,"a kingdom's town teaches the dwarves no soldier: the kingdoms have none of their own");}
  // 3. By a defensive pact.
  {var w=Fresh(555,SpeciesPeoples.Orcs);var c=w.cities.First(x=>x.owner==0);if(!w.cities.Any(x=>x.owner==1))w.Found(w.units.First(x=>x.owner==1&&x.type==0));w.met[1]=true;
   for(int k=0;k<World.MissionTurns+2;k++)w.ForeignArmsTurn(0);Check(w.ArmsNationForChecks(0).learnedUnits.Count==0&&w.MissionLeft(0,SpeciesPeoples.Orcs)<0,"without a pact no instructors come");
   w.SetPactForChecks(0,1,Pacts.Defensive);Check(w.Allied(0,1),"a defensive pact stands");
   for(int k=1;k<World.MissionTurns;k++)w.ForeignArmsTurn(0);Check(!w.Learned(0,28)&&w.MissionLeft(0,SpeciesPeoples.Orcs)==1&&w.ForeignArmsLine(0).Contains("instructors of the orcs in 1 turn"),"the page counts the turns down ("+w.ForeignArmsLine(0)+")");
   w.ForeignArmsTurn(0);Check(w.Learned(0,28),"after "+World.MissionTurns+" turns the Warband is learned");
   for(int k=0;k<World.MissionTurns;k++)w.ForeignArmsTurn(0);Check(w.Learned(0,29),"and the Wolf Rider after as many again");
   Check(w.BuildReason(c,World.KennelBuilding)==""||!w.BuildReason(c,World.KennelBuilding).StartsWith("Only the orc"),"a people that has learned the Wolf Rider may build the Kennel it needs ("+w.BuildReason(c,World.KennelBuilding)+")");
   Check(!w.WantsKennel(c),"without the technology no Kennel is wanted");Know(w,0,"horseback");Check(w.WantsKennel(c),"a people that has learned the Wolf Rider wants one Kennel");c.buildingQueue.Add(World.KennelBuilding);Check(!w.WantsKennel(c),"and not a second");c.buildingQueue.Remove(World.KennelBuilding);{var k=Fresh(557,SpeciesPeoples.Elves);Know(k,0,"horseback");Check(!k.WantsKennel(k.cities.First(x=>x.owner==0)),"a people that has not learned it wants none");}
   Check(w.RaiseReason(0,29,c).Contains("Kennel"),"and is told the town needs one ("+w.RaiseReason(0,29,c)+")");}
  // Saving keeps it.
  {var w=Fresh(556,SpeciesPeoples.Elves);w.Learn(0,24,"x");var a=w.Add(0,2,0,0);var b=w.Add(1,25,0,0);w.StudyFight(a,b);
   var back=UnityEngine.JsonUtility.FromJson<Nation>(UnityEngine.JsonUtility.ToJson(w.nations[0]));Check(back.learnedUnits.SequenceEqual(new[]{24})&&back.studiedUnits.SequenceEqual(new[]{25})&&back.studiedCount.SequenceEqual(new[]{1}),"what is learned and studied is written to a save and read back");
   var old=UnityEngine.JsonUtility.FromJson<Nation>("{}");Check(old.learnedUnits!=null&&old.learnedUnits.Count==0,"an older save loads with nothing learned");}
 }
}
}
