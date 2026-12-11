using System;
using System.Linq;
namespace ParadigmRealm {
// The garrison rules (Garrison.cs) and the 7 Dec 2026 naming of the gateway study, held to what they say.
public static class GarrisonChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Garrisons: "+what);}
 public static void Run(){
  var w=World.New(5521,"Garrisons",civs:2,natives:false);var settler=w.units.First(u=>u.owner==0&&u.type==0);w.Found(settler);var c=w.cities.First(k=>k.owner==0);
  w.units.RemoveAll(u=>u.owner==0&&World.Power[u.type]>0);
  w.nations[0].government=0;c.pop=7;int plain=w.ContentSlots(c);Check(w.GarrisonContent(c)==0,"switched off, nothing changes");
  w.EnableGarrisons();
  Check(w.FearContent(c)==-1&&w.ContentSlots(c)==plain-1,"a city of 7 with no soldier near loses a content place");
  c.pop=5;Check(w.FearContent(c)==0,"a small city is not uneasy");c.pop=13;Check(w.FearContent(c)==-2,"a great city loses two");c.pop=7;
  Check(w.MoodReasons(c).Sum(r=>r.Value)==w.ContentSlots(c),"the mood reasons still add up");
  // A soldier two tiles off reassures it but keeps nobody quiet.
  var near=w.tiles.First(t=>t.realm==0&&w.Distance(t.x,t.y,c.x,c.y)==2&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain));
  var guard=w.Add(0,2,near.x,near.y);Check(w.Guarded(c)&&w.FearContent(c)==0&&w.MartialContent(c)==0&&w.ContentSlots(c)==plain,"a soldier within two tiles reassures the city and no more");
  // In the city: tribal rule counts two soldiers.
  guard.x=c.x;guard.y=c.y;w.garrisonEpoch++;w.nations[0].government=0;
  Check(w.GarrisonSoldiers(c)==1&&w.MartialContent(c)==1&&w.ContentSlots(c)==plain+1,"one soldier in the city keeps one citizen content");
  w.Add(0,2,c.x,c.y);w.Add(0,2,c.x,c.y);Check(w.GarrisonSoldiers(c)==3&&w.MartialContent(c)==2,"tribal rule counts two soldiers, not three");
  w.nations[0].government=1;Check(w.MartialContent(c)==3,"monarchy counts three");
  w.nations[0].government=2;Check(w.MartialContent(c)==0,"a republic's garrison keeps nobody quiet");w.nations[0].government=3;Check(w.MartialContent(c)==0,"nor a democracy's");w.nations[0].government=1;
  c.pop=3;Check(w.MartialContent(c)==2,"never more than half the city");c.pop=7;
  Check(w.MoodReasons(c).Sum(r=>r.Value)==w.ContentSlots(c),"the mood reasons add up with a garrison");
  // A captured city: two of its three lost places come back under any government.
  w.nations[0].government=2;c.occupation=3;Check(w.OccupationRelief(c)==2&&w.MartialContent(c)==0,"soldiers hold a captured city under any government");
  w.nations[0].government=1;Check(w.OccupationRelief(c)==2&&w.MartialContent(c)==1,"and only the soldiers left over keep order");c.occupation=0;w.nations[0].government=0;
  // A garrison never makes anyone happy: with nobody unhappy the mood is unchanged.
  c.pop=2;int mood=w.Happiness(c);w.garrisonRules=false;Check(w.Happiness(c)==mood,"with nobody unhappy a garrison changes nothing");w.garrisonRules=true;
  // Hunters of different kinds: two tiles apart one moves away; side by side neither does (they fight instead).
  {var home=w.tiles.FirstOrDefault(t=>t.realm==0&&w.Distance(t.x,t.y,c.x,c.y)>8&&w.tiles.Where(n=>n.realm==0&&w.Distance(n.x,n.y,t.x,t.y)<=3).All(n=>n.owner<0&&!PixelArt.IsWater(n.terrain)&&!World.IsImpassable(n.terrain)&&!w.units.Any(u=>u.x==n.x&&u.y==n.y)&&!w.cities.Any(k=>k.x==n.x&&k.y==n.y)));
   if(home!=null){w.wildlife=true;w.animals=new System.Collections.Generic.List<Animal>();var other=w.tiles.First(t=>t.realm==0&&w.Distance(t.x,t.y,home.x,home.y)==2);
    var lion=new Animal{id=1,kind=0,x=home.x,y=home.y};var wolf=new Animal{id=2,kind=3,x=other.x,y=other.y};w.animals.Add(lion);w.animals.Add(wolf);
    Check(w.ShunRivalForChecks(lion)&&w.Distance(lion.x,lion.y,wolf.x,wolf.y)>2,"a hunter two tiles from another kind moves away");
    var beside=w.tiles.First(t=>t.realm==0&&w.Distance(t.x,t.y,wolf.x,wolf.y)==1);lion.x=beside.x;lion.y=beside.y;Check(!w.ShunRivalForChecks(lion),"side by side it stands and fights");
    wolf.kind=0;var two=w.tiles.First(t=>t.realm==0&&w.Distance(t.x,t.y,wolf.x,wolf.y)==2);lion.x=two.x;lion.y=two.y;Check(!w.ShunRivalForChecks(lion),"its own kind is not shunned");w.animals.Clear();}}
  // The study project is named after the landmark and never as a gateway.
  Check(!World.BuildName(World.InvestigateProject).Contains("Gateway")&&!World.BuildingEffect(World.InvestigateProject).Contains("Writing")&&!World.BuildingEffect(World.InvestigateProject).ToLower().Contains("gateway"),"the study project names no gateway and no technology");
  Check(!w.StudyMethodLine(0).Contains("Writing")&&!w.StudyMethodLine(0).Contains("Printing")&&!w.StudyMethodLine(0).Contains("Comput"),"its method names nothing unlearned");
 }
}
}
