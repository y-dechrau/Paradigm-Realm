using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Owner order, 22 Dec 2026: "the player cannot play as a civilisation from another world until they have become dominant of that
// world. this should be an achievement. on achieving the user can then access those civilisations in the new game menu."
// Two achievements, one to a world, kept for good on this computer (PlayerPrefs "RealmWorldMastery", one bit each):
//  - Sovereign of the Fantasy Realm: leading a people that is not of that world against elf, orc and dwarf rivals, hold at
//    least three towns, more than half of all the people living in the world's towns, and half the rivals' capitals (rounded
//    up); or win that game by Conquest. It opens the elf, orc and dwarf civilisations on New Game.
//  - Sovereign of the Infernal Depths: hold at least two towns in the Depths, more than half of the people of its towns, and
//    half its demon peoples' capitals (at least one). It opens the demon civilisations, who are then led as a people settled
//    on the home world (Nation.homeBorn), as the elves, orcs and dwarves are.
// The rule is the world's (World.MasteryOf, reckoned wherever a victory is, and saved in World.masteries so a save that earned
// one says so); the keeping of it is the game's (RealmGame.MasteryWatch), which never writes during a development run.
public static class Mastery {
 public const int Fantasy=0,Depths=1,Count=2,FantasyTowns=3,DepthsTowns=2;
 public static readonly string[] Titles={"Sovereign of the Fantasy Realm","Sovereign of the Infernal Depths"};
 public static readonly string[] Opens={"The elf, orc and dwarf civilisations","The demon civilisations"};
 public static readonly string[] HowTo={
  "Lead one of the Kingdoms against elf, orc and dwarf rivals (New Game, Rivals) and become dominant in their world: hold at least "+FantasyTowns+" towns, more than half of all the people of the world's towns, and half the rivals' capitals. Winning that game by Conquest also counts.",
  "Find the way into the Infernal Depths and become dominant there: hold at least "+DepthsTowns+" towns in the Depths, more than half of all the people of its towns, and half its demon peoples' capitals."};
 // The achievement a civilisation waits for; -1 for one that is always free to lead.
 public static int Needed(int civ){if(civ<0||civ>=CivilisationCatalog.Count)return -1;if(CivilisationCatalog.InFantasyWorld(civ))return Fantasy;var p=SpeciesPeoples.Of(civ);return p!=null&&p.World==SpeciesPeoples.Demons?Depths:-1;}
 // The pages of cards on New Game after the Kingdoms: the species, and the achievement that opens each.
 public static readonly int[] PageSpecies={SpeciesPeoples.Elves,SpeciesPeoples.Orcs,SpeciesPeoples.Dwarves,SpeciesPeoples.Demons};
 public static int PageNeeds(int page){return page<=0?-1:PageSpecies[page-1]==SpeciesPeoples.Demons?Depths:Fantasy;}
}
public class MasteryState {
 public bool open,conquest;public int towns,townsNeeded,people,allPeople,capitals,capitalsNeeded,rivals;
 public bool Met{get{return open&&(conquest||towns>=townsNeeded&&people*2>allPeople&&capitals>=capitalsNeeded);}}
 public string Line(){return !open?"":"Towns "+towns+" of "+townsNeeded+" needed  ·  people "+people+" of "+allPeople+" (more than half needed)  ·  capitals "+capitals+" of "+capitalsNeeded+" needed";}
}
public partial class World {
 // Achievements this game has earned, one bit each (Mastery.Fantasy, Mastery.Depths); loads as 0 from older saves.
 public int masteries;
 public bool MasteryEarned(int which){return (masteries&(1<<which))!=0;}
 public MasteryState MasteryOf(int which)
 {
  var s=new MasteryState();if(nations==null||civCount<2||cities==null)return s;
  int realm=which==Mastery.Fantasy?0:Infernal.Realm;var rivals=new List<int>();
  if(which==Mastery.Fantasy){
   // The fantasy world, led by a people that is not its own.
   if(!fantasyRivals||!FantasyLand||Mastery.Needed(nations[0].civ)==Mastery.Fantasy)return s;
   for(int o=1;o<civCount;o++)if(!IsNativeNation(o)&&CivilisationCatalog.InFantasyWorld(nations[o].civ))rivals.Add(o);
   s.townsNeeded=Mastery.FantasyTowns;
  }else{
   if(!HasRealms||!WorldMade(Infernal.Realm)||IsNativeNation(0))return s;
   for(int o=1;o<civCount;o++)if(IsNativeNation(o)&&HomeRealm(o)==Infernal.Realm)rivals.Add(o);
   s.townsNeeded=Mastery.DepthsTowns;
  }
  if(rivals.Count==0)return s;// an empty world is nobody's to master
  s.open=true;s.rivals=rivals.Count;s.capitalsNeeded=Math.Max(1,(rivals.Count+1)/2);
  foreach(var c in cities){var t=At(c.x,c.y);if(t==null||t.realm!=realm)continue;s.allPeople+=c.pop;if(c.owner==0){s.towns++;s.people+=c.pop;}}
  foreach(int o in rivals){var cap=Capital(o);if(cap!=null&&cap.owner==0)s.capitals++;}
  s.conquest=which==Mastery.Fantasy&&ConquestAchieved(0);
  return s;
 }
 // Reckoned wherever a victory is (CheckVictory). True when one was earned just now.
 public bool MasteryCheck()
 {
  bool fresh=false;
  for(int which=0;which<Mastery.Count;which++){
   if(MasteryEarned(which)||!MasteryOf(which).Met)continue;masteries|=1<<which;fresh=true;
   Note("Achievement: "+Mastery.Titles[which]+". "+Mastery.Opens[which]+" can now be led in a new game.");}
  return fresh;
 }
}
public partial class RealmGame {
 const string MasteryPref="RealmWorldMastery";
 // Development runs never read or write the owner's record: they see every people open unless a probe says otherwise.
 static int masteryOverride=MasteryAtStart();
 // Read from the command line itself, not from devRun: that field belongs to another file of this class, and C# does not promise
 // which file's fields are set first (ChatGPT's second review, 22 Dec 2026). Keep the test in step with devRun (IdlePrompt.cs).
 static int MasteryAtStart(){return Environment.GetCommandLineArgs().Any(a=>a=="-allPeoples"||a=="-soak"||a=="-ruleChecks"||a=="-fullChecks"||a.EndsWith("Shot")||a.EndsWith("Probe")||a=="-spriteCompare"||a=="-resourceGallery")?(1<<Mastery.Count)-1:-1;}
 int masteryShow=-1;
 static int MasteryUnlocked(){if(masteryOverride>=0)return masteryOverride;try{return PlayerPrefs.GetInt(MasteryPref,0);}catch{return 0;}}
 static bool MasteryOpen(int which){return which<0||(MasteryUnlocked()&(1<<which))!=0;}
 static bool PeopleOpen(int civ){return MasteryOpen(Mastery.Needed(civ));}
 // What the game in play has earned and this computer has not yet written down.
 void MasteryWatch()
 {
  if(tutorialGame||world==null||world.masteries==0||masteryShow>=0)return;int have=MasteryUnlocked(),fresh=world.masteries&~have&((1<<Mastery.Count)-1);if(fresh==0)return;
  int which=0;while((fresh&(1<<which))==0)which++;
  if(masteryOverride>=0)masteryOverride|=1<<which;else{PlayerPrefs.SetInt(MasteryPref,have|(1<<which));PlayerPrefs.Save();}
  masteryShow=which;
 }
 bool MasteryPanelOpen(){return masteryShow>=0&&world!=null&&!turnRunning&&!mainMenu;}
 void DrawMasteryPanel()
 {
  GUI.enabled=true;Fill(FullCanvas,new Color(0,0,0,.55f));int which=masteryShow;
  var box=new Rect(330,236,620,316);GUI.Box(box,"");Fill(new Rect(box.x+3,box.y+3,box.width-6,3),GlowGold);
  var cap=new GUIStyle(small){alignment=TextAnchor.MiddleCenter};cap.normal.textColor=GlowGold;
  GUI.Label(new Rect(box.x+24,box.y+18,box.width-48,22),"ACHIEVEMENT",cap);
  var head=new GUIStyle(title){alignment=TextAnchor.MiddleCenter,fontSize=30,wordWrap=false};head.normal.textColor=GlowGold;
  while(head.fontSize>16&&head.CalcSize(new GUIContent(Mastery.Titles[which])).x>box.width-56)head.fontSize--;
  GUI.Label(new Rect(box.x+24,box.y+44,box.width-48,46),Mastery.Titles[which],head);
  GUI.Label(new Rect(box.x+40,box.y+100,box.width-80,70),which==Mastery.Fantasy?"Your people have made themselves the first power of the fantasy realm.":"Your people have made themselves the first power of the Infernal Depths.",new GUIStyle(body){wordWrap=true,alignment=TextAnchor.MiddleCenter,fontSize=17});
  GUI.Label(new Rect(box.x+40,box.y+172,box.width-80,64),Mastery.Opens[which]+" can now be led: choose them on the New Game page. This is kept for every game from now on.",new GUIStyle(small){wordWrap=true,alignment=TextAnchor.MiddleCenter});
  if(FitButton(new Rect(box.x+box.width/2-110,box.y+252,220,38),"Continue")){masteryShow=-1;GUIUtility.ExitGUI();}
 }
 // The Victory page: where each achievement stands in this game.
 void DrawMasteryStatus()
 {
  GUILayout.Space(18);GUILayout.Label("World achievements",heading);
  for(int which=0;which<Mastery.Count;which++){
   var s=world.MasteryOf(which);bool earned=world.MasteryEarned(which),kept=MasteryOpen(which);
   GUILayout.Label(Mastery.Titles[which]+" — "+(kept?"earned. "+Mastery.Opens[which]+" can be led in a new game.":earned?"earned in this game.":s.open?"not yet earned. "+s.Line()+".":"cannot be earned in this game."),new GUIStyle(body){wordWrap=true});
   if(!kept&&!earned)GUILayout.Label(Mastery.HowTo[which],new GUIStyle(small){wordWrap=true});}
 }
}
// Run with -ruleChecks; rule checks only.
public static class MasteryChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("World achievements: "+what);}
 static void Settle(World w,int o){if(w.Capital(o)!=null)return;var u=w.units.FirstOrDefault(x=>x.owner==o&&x.type==0);if(u!=null)w.Found(u);}
 public static void Run(){
  int elf=CivilisationCatalog.FantasyPeoples(SpeciesPeoples.Elves)[0],demon=CivilisationCatalog.FantasyPeoples(SpeciesPeoples.Demons)[0];
  Check(Mastery.Needed(0)==-1&&Mastery.Needed(elf)==Mastery.Fantasy&&Mastery.Needed(CivilisationCatalog.FantasyPeoples(SpeciesPeoples.Dwarves)[3])==Mastery.Fantasy&&Mastery.Needed(demon)==Mastery.Depths&&Mastery.Needed(FantasyKingdoms.First)==-1&&Mastery.Needed(-1)==-1,"kingdoms are free; elves, orcs and dwarves wait for the fantasy realm, demons for the Depths");
  // 1. The fantasy realm.
  var w=World.New(4107,"Verdant Union",0,1,1,0,1,1,5,0,hex:true,natives:false,worlds:0,fantasyRivals:true);
  var s=w.MasteryOf(Mastery.Fantasy);Check(s.open&&s.rivals==4&&s.capitalsNeeded==2&&!s.Met&&!w.MasteryOf(Mastery.Depths).open,"a kingdom against four fantasy rivals can earn the fantasy realm and not the Depths, which this game lacks");
  for(int o=0;o<w.civCount;o++){Settle(w,o);Check(w.Capital(o)!=null,"people "+o+" has its capital");}
  Check(!w.MasteryCheck()&&w.masteries==0,"one town each is not dominance");
  var mine=w.cities.First(c=>c.owner==0);mine.pop=40;Check(!w.MasteryOf(Mastery.Fantasy).Met,"people alone are not enough");
  w.Capital(1).owner=0;w.Capital(2).owner=0;s=w.MasteryOf(Mastery.Fantasy);Check(s.towns==3&&s.capitals==2&&s.people*2>s.allPeople&&s.Met,"three towns, most of the people and two of four capitals are ("+s.Line()+")");
  mine.pop=1;w.Capital(3).pop=9;Check(!w.MasteryOf(Mastery.Fantasy).Met,"without more than half the people it is not");mine.pop=40;
  int notes=w.log.Count;Check(w.MasteryCheck()&&w.MasteryEarned(Mastery.Fantasy)&&!w.MasteryEarned(Mastery.Depths)&&w.log.Count==notes+1,"it is earned once and written in the notes");
  Check(!w.MasteryCheck()&&w.log.Count==notes+1,"and not earned twice");
  var back=JsonUtility.FromJson<World>(JsonUtility.ToJson(w));Check(back.masteries==w.masteries,"a save keeps it");
  // An elf leading the same world earns nothing there; nor does a game of the kingdoms.
  var own=World.New(4107,"Elves",0,1,1,0,1,1,5,elf,hex:true,natives:false,worlds:0,fantasyRivals:true);Check(own.FantasyLand&&!own.MasteryOf(Mastery.Fantasy).open,"a fantasy people cannot earn its own world's achievement");
  var plain=World.New(4107,"Verdant Union",0,1,1,0,1,1,5,0,hex:true,natives:false,worlds:0);Check(!plain.MasteryOf(Mastery.Fantasy).open&&!plain.MasteryCheck(),"a game of the kingdoms cannot earn it");
  // 2. The Depths.
  var d=World.New(4108,"Verdant Union",0,1,1,0,1,1,3,0,hex:true,peoplesPerWorld:4,worlds:World.WorldBit(Infernal.Realm));
  var demons=Enumerable.Range(1,d.civCount-1).Where(o=>d.IsNativeNation(o)&&d.HomeRealm(o)==Infernal.Realm).ToList();
  s=d.MasteryOf(Mastery.Depths);Check(demons.Count==4&&s.open&&s.rivals==4&&s.capitalsNeeded==2&&s.townsNeeded==2&&!s.Met,"four demon peoples: two towns and two capitals are asked ("+demons.Count+")");
  foreach(int o in demons)Settle(d,o);
  var caps=demons.Select(o=>d.Capital(o)).Where(c=>c!=null).ToList();Check(caps.Count>=2&&caps.All(c=>d.At(c.x,c.y).realm==Infernal.Realm),"the demon capitals stand in the Depths ("+caps.Count+")");
  Check(!d.MasteryCheck(),"nothing is earned before the player holds anything there");
  caps[0].owner=0;Check(!d.MasteryOf(Mastery.Depths).Met,"one captured capital is not dominance");
  caps[1].owner=0;caps[0].pop=30;s=d.MasteryOf(Mastery.Depths);Check(s.Met&&s.towns==2&&s.capitals==2,"two capitals held with most of the people is ("+s.Line()+")");
  Check(d.MasteryCheck()&&d.MasteryEarned(Mastery.Depths)&&!d.MasteryEarned(Mastery.Fantasy),"the Depths' achievement is earned, and only that one");
  // A home town, however large, counts for nothing in the Depths.
  var e=World.New(4108,"Verdant Union",0,1,1,0,1,1,3,0,hex:true,peoplesPerWorld:4,worlds:World.WorldBit(Infernal.Realm));Settle(e,0);var first=e.Capital(0);Check(first!=null,"the player has a capital");first.pop=99;
  Check(e.MasteryOf(Mastery.Depths).towns==0&&e.MasteryOf(Mastery.Depths).people==0,"home towns are not counted in the Depths");
  // 3. A demon people can be led, settled on the home world.
  var led=World.New(4109,"Demons",0,1,1,0,1,1,4,demon,hex:true,peoplesPerWorld:4,worlds:World.WorldBit(Infernal.Realm));
  Check(led.nations[0].civ==demon&&led.nations[0].homeBorn&&!led.IsNativeNation(0)&&led.HomeRealm(0)==0&&!led.FantasyLand,"a demon people chosen on New Game is a home civilisation");
  Check(Enumerable.Range(1,led.civCount-1).All(o=>led.nations[o].civ!=demon),"and no rival or people of the Depths is the same civilisation");
  Check(led.units.Where(u=>u.owner==0).All(u=>led.At(u.x,u.y).realm==0)&&led.Valid(),"it starts on the home world and the save rules accept it ("+led.WhyInvalid()+")");
  Check(led.MasteryOf(Mastery.Depths).open,"it may still master the Depths");
 }
}
// The fantasy world's own creatures (FantasyCreatures.cs). Run with -ruleChecks.
public static class FantasyCreatureChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Fantasy creatures: "+what);}
 public static void Run(){
  for(int k=Fauna.FirstFantasy;k<Fauna.FirstFantasy+Fauna.FantasyKinds;k++){
   Check(Fauna.Of(k)==Fauna.Fantasy&&!World.InfernalCreature(k)&&AnimalCatalog.Attack[k]<=2&&AnimalCatalog.Defence[k]<=2,AnimalCatalog.Names[k]+" is a creature of the fantasy world, no stronger than a Warrior");
   Check(!(AnimalCatalog.Timid[k]&&(AnimalCatalog.Carnivore[k]||AnimalCatalog.Attack[k]>0)),AnimalCatalog.Names[k]+": a timid creature neither hunts nor strikes");
   Check(Fauna.Hunters.Contains(k)==AnimalCatalog.Carnivore[k]&&Fauna.Grazers.Contains(k)!=AnimalCatalog.Carnivore[k],AnimalCatalog.Names[k]+" is in the right pool");}
  Check(Fauna.Of(0)==Fauna.Home&&Fauna.Of(12)==Fauna.Home&&Fauna.Of(13)==Fauna.Depths&&Fauna.Of(19)==Fauna.Depths&&Fauna.Of(28)==Fauna.Blighted&&Fauna.Of(33)==Fauna.Home&&AnimalCatalog.Carnivore[Fauna.PackKind],"three sets, told apart by number");
  Check(Fauna.Instead.Length==13&&Fauna.Instead.All(k=>k==-1||Fauna.Of(k)==Fauna.Fantasy)&&Enumerable.Range(0,13).All(k=>Fauna.Instead[k]<0||AnimalCatalog.Carnivore[k]==AnimalCatalog.Carnivore[Fauna.Instead[k]]&&AnimalCatalog.Waterside[k]==AnimalCatalog.Waterside[Fauna.Instead[k]]),"each home animal has a counterpart of its own nature");
  // Killing a wild creature earns nothing, not even a victory towards promotion (owner, 22 Dec 2026: "Remove it").
  {var h=World.New(5300,"Verdant Union",0,1,1,0,1,1,4,0,hex:true,natives:false,wild:false,worlds:0);var s=h.units.First(x=>x.owner==0);var guard=h.Add(0,2,s.x,s.y);if(h.animals==null)h.animals=new System.Collections.Generic.List<Animal>();
   var beast=new Animal{id=h.nextId++,kind=3,x=s.x,y=s.y,hp=1};h.animals.Add(beast);h.AnimalAttacks(beast,guard);Check(beast.hp<=0&&guard.hp>0&&guard.victories==0&&guard.promotion==0,"a soldier who kills a wild creature earns no victory");}
  // Second sweep, 22 Dec 2026: no town on burning ground, and a creature that borders grew round walks out or leaves.
  {var h=World.New(5301,"Verdant Union",0,1,1,0,1,1,4,0,hex:true,natives:false,wild:false,worlds:0);var s=h.units.First(x=>x.owner==0&&x.type==0);var at=h.At(s.x,s.y);int was=at.terrain;at.terrain=17;Check(h.FoundReason(s)!="","no town is founded on burning ground");at.terrain=was;Check(h.FoundReason(s)=="","and the same place is free again without it");
   var town=h.Found(s);Check(town!=null,"the town is founded");h.wildlife=true;if(h.animals==null)h.animals=new System.Collections.Generic.List<Animal>();h.animals.Clear();
   var within=h.tiles.First(t=>t.owner==0&&!(t.x==town.x&&t.y==town.y)&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&!h.units.Any(u=>u.x==t.x&&u.y==t.y));var deer=new Animal{id=h.nextId++,kind=12,x=within.x,y=within.y,hp=10};h.animals.Add(deer);h.TickAnimalsForChecks(false);
   Check(!h.animals.Contains(deer)||h.At(deer.x,deer.y).owner<0,"a creature inside borders walks out or leaves");Check(!h.animals.Contains(deer)||h.Distance(deer.x,deer.y,within.x,within.y)<=4,"and goes no further than four tiles in a turn");}
  // A fantasy world fills with its own creatures and none of the home world's; a world of the kingdoms the other way round.
  for(int seed=1;seed<=3;seed++){
   var f=World.New(5200+seed,"Verdant Union",0,1,1,0,1,1,4,0,hex:true,natives:false,wild:true,worlds:0,fantasyRivals:true);f.wildlife=true;
   var p=World.New(5200+seed,"Verdant Union",0,1,1,0,1,1,4,0,hex:true,natives:false,wild:true,worlds:0);p.wildlife=true;
   for(int t=0;t<30;t++){f.TickAnimalsForChecks(true);p.TickAnimalsForChecks(true);}
   Check(f.animals.Count>=8&&f.animals.All(a=>Fauna.Of(a.kind)==Fauna.Fantasy),"seed "+seed+": the fantasy world holds only its own creatures ("+f.animals.Count+"; strangers "+f.animals.Count(a=>Fauna.Of(a.kind)!=Fauna.Fantasy)+")");
   Check(p.animals.Count>=8&&p.animals.All(a=>Fauna.Of(a.kind)==Fauna.Home),"seed "+seed+": a world of the kingdoms holds only the home world's animals ("+p.animals.Count+")");
   Check(f.animals.Select(a=>a.kind).Distinct().Count()>=5,"seed "+seed+": at least five kinds are abroad ("+f.animals.Select(a=>a.kind).Distinct().Count()+")");
   Check(f.animals.Where(a=>AnimalCatalog.Waterside[a.kind]).All(a=>f.WarmWaterEdge(f.At(a.x,a.y))),"seed "+seed+": the mire lurker keeps to the water's edge");
   Check(f.animals.All(a=>f.At(a.x,a.y).owner<0),"seed "+seed+": none stands inside a border");
   for(int t=0;t<40;t++)f.TickAnimalsForChecks(true);Check(f.dens.All(x=>x.kind==Fauna.PackKind)&&f.animals.All(a=>Fauna.Of(a.kind)==Fauna.Fantasy),"seed "+seed+": its dens are the barrow wolf's ("+f.dens.Count+")");
   if(seed>1)continue;
   // An older save of a fantasy game held the home world's animals.
   f.animals.Clear();var open=f.tiles.Where(t=>t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.owner<0).Take(14).ToList();
   for(int k=0;k<13;k++)f.animals.Add(new Animal{id=88000+k,kind=k,x=open[k].x,y=open[k].y});f.dens.Clear();f.dens.Add(new AnimalDen{id=88100,kind=3,x=open[13].x,y=open[13].y});
   f.SettleFauna();Check(f.animals.Count==12&&f.animals.All(a=>Fauna.Of(a.kind)==Fauna.Fantasy)&&f.dens[0].kind==Fauna.PackKind,"loading turns them into the fantasy world's own, den and all ("+f.animals.Count+")");
   p.SettleFauna();Check(p.animals.All(a=>Fauna.Of(a.kind)==Fauna.Home),"and leaves a world of the kingdoms alone");
  }
  Check(DenRules.Den(Fauna.PackKind)=="barrow-wolf den"&&DenRules.Den(3)=="wolf den"&&DenRules.Den(7)=="hyena den","dens are named for their beasts");
 }
}
}
