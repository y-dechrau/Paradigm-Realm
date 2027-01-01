using System;
using System.Linq;
namespace ParadigmRealm {
// Dormant worlds (21 Nov 2026): an undiscovered world's peoples act one turn in three with three turns' worth of yields, and wake
// when a home civilisation reaches the world.
public static class DormantChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Dormant worlds: "+what);}
 public static void Run(){
  var w=World.New(341,"Dormant",0,1,1,0,1,2,3,hex:true,peoplesPerWorld:2,rations:true);w.dormantWorlds=true;
  var natives=Enumerable.Range(1,w.civCount-1).Where(o=>w.IsNativeNation(o)).ToList();Check(natives.Count>0,"the test world has parallel-world peoples");
  int o1=natives[0];int r=CivilisationCatalog.NativeRealm(w.nations[o1].civ);
  Check(!w.RealmAwake(r)&&w.Dormant(o1),"an undiscovered world is dormant");
  int skips=Enumerable.Range(0,6).Count(k=>{w.turn=10+k;return w.DormantSkips(o1);});Check(skips==4,"a dormant people acts one turn in "+World.DormantEvery+" ("+(6-skips)+" of 6)");
  // Played: cities still grow and the people still advances.
  // One gateway open: the peoples of that world can be met, and war declared on them; those of the others cannot (1 Jan 2027).
  {var m=World.New(341,"Meet",0,1,1,0,1,2,3,hex:true,peoplesPerWorld:2,rations:true);m.dormantWorlds=true;var gate=m.HomeGates().First(t=>Enumerable.Range(1,m.civCount-1).Any(o=>m.IsNativeNation(o)&&CivilisationCatalog.NativeRealm(m.nations[o].civ)==m.GateRealm(t)));int near=m.GateRealm(gate);
   Func<int,int> realm=o=>CivilisationCatalog.NativeRealm(m.nations[o].civ);int folk=Enumerable.Range(1,m.civCount-1).First(o=>m.IsNativeNation(o)&&realm(o)==near),sealed_=Enumerable.Range(1,m.civCount-1).FirstOrDefault(o=>m.IsNativeNation(o)&&realm(o)!=near);
   m.MeetWhoIsSeen(0,0);if(!m.ShutAway(folk)||m.HasContact(0,folk))throw new Exception("Dormant worlds: a people behind a sealed gateway is out of reach");
   m.OpenGate(gate);if(m.ShutAway(folk)||sealed_>0&&!m.ShutAway(sealed_))throw new Exception("Dormant worlds: an open gateway brings its own world within reach, and no other");
   m.MeetWhoIsSeen(0,0);if(m.HasContact(0,folk))throw new Exception("Dormant worlds: nobody is met unseen");
   var one=m.units.First(u=>u.owner==folk);var step=m.TilesAround(one.x,one.y,1).First(t=>t.realm==near&&!(t.x==one.x&&t.y==one.y));m.Add(0,2,step.x,step.y);m.Reveal();m.MeetWhoIsSeen(one.x,one.y);
   if(!m.HasContact(0,folk)||m.WarReason(0,folk).Contains("First contact"))throw new Exception("Dormant worlds: a people in sight is met: "+m.WarReason(0,folk));
   // A visitor whose own world is shut away is met all the same.
   if(sealed_>0){var at=m.units.First(u=>u.owner==0);var guest=m.units.First(u=>u.owner==sealed_);guest.x=at.x;guest.y=at.y;m.MeetWhoIsSeen(at.x,at.y);if(!m.HasContact(0,sealed_))throw new Exception("Dormant worlds: a visitor in sight is met");}}
  var copy=UnityEngine.JsonUtility.FromJson<World>(UnityEngine.JsonUtility.ToJson(w));copy.dormantWorlds=false;w.turn=copy.turn=10;
  for(int k=0;k<30;k++){w.EndTurn();copy.EndTurn();}
  int popDormant=w.cities.Where(c=>natives.Contains(c.owner)).Sum(c=>c.pop),popAwake=copy.cities.Where(c=>natives.Contains(c.owner)).Sum(c=>c.pop);
  Check(popDormant*10>=popAwake*6,"dormant peoples keep growing (population "+popDormant+" against "+popAwake+" awake)");
  Check(w.Valid(),"the game stays valid");
  // A home unit in the world wakes it.
  var spot=w.tiles.First(t=>t.realm==r&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain));w.Add(0,3,spot.x,spot.y);w.turn++;
  Check(w.RealmAwake(r)&&!w.Dormant(o1),"a home unit in the world wakes it");
 }
}
}
