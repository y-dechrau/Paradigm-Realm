using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The faiths of a world that began again, the names a saved game keeps, and the fantasy map's share of them (Religion.cs,
// OlderFaiths.cs; owner order, 29 Dec 2026). Run with -ruleChecks.
public static class NewFaithChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("New faiths: "+what);}
 static World Menu(int seed,bool fantasy=false){return World.New(seed,"Verdant Union",0,1,1,0,2,1,5,0,hex:true,natives:false,rations:true,worlds:World.WorldsInPlay,fantasyRivals:fantasy);}
 static City Ready(World w){var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));for(int k=0;k<w.nations[0].tech.Length;k++)w.nations[0].tech[k]=true;c.buildings.Add(36);w.nations[0].faith=w.FaithCost(0);return c;}
 // The rules themselves (SimpleFaith.cs; owner order, 30 Dec 2026).
 static City Town(World w,int owner,City near,int apart,string name){var t=w.tiles.First(a=>a.realm==0&&w.Distance(a.x,a.y,near.x,near.y)==apart&&!PixelArt.IsWater(a.terrain)&&!w.cities.Any(c=>w.Distance(c.x,c.y,a.x,a.y)<3));var c2=new City{id=w.nextId++,owner=owner,x=t.x,y=t.y,name=name,pop=3};w.cities.Add(c2);if(w.nations[owner].capital<0)w.nations[owner].capital=c2.id;w.RebuildTerritory();return c2;}
 static void Fill(World w,int o){w.nations[o].faith=Math.Max(w.nations[o].faith,w.FaithCost(o));}
 static int TurnsToTurn(World w,City c,int r){int k=0;while(c.religion!=r&&k<200){w.UpdateReligion();k++;}return k;}
 public static void Rules(){
  // Four choices, each dearer, and what is over stays in the bar.
  var w=Menu(961);var home=w.Found(w.units.First(u=>u.owner==0&&u.type==0));var me=w.nations[0];foreach(var x in w.nations)x.civ=x==me?-1:x.civ;
  Check(w.FaithChoices(0)==0&&w.OwnFaith(0)==-1&&Enumerable.Range(1,3).All(k=>Teachings.Costs[k]>Teachings.Costs[k-1]),"no choice at the start, and each is dearer than the last");
  me.faith=w.FaithCost(0)-1;Check(!w.FaithReady(0)&&!w.FoundReligion(0,12),"nothing before the bar is full");Fill(w,0);Check(w.FaithReady(0)&&!w.Teach(0,0),"a full bar is all it takes, and no teaching without a faith");
  var three=w.SuggestedFaiths(0);Check(three.Count==3&&three.Distinct().Count()==3&&three.Select(ReligionCatalog.Tenet).Distinct().Count()==3&&three.All(r=>w.FoundingReason(0,r)==""),"the land suggests three faiths with three different gifts");
  Check(!w.FoundReligion(0,ReligionCatalog.FoundableCount),"a branch cannot be founded");me.faith=w.FaithCost(0)+7;Check(w.FoundReligion(0,12)&&me.faith==7&&w.FaithChoices(0)==1&&home.religion==12&&w.StateReligion(0)==12,"the first choice founds a faith in the capital");
  Check(!w.Teach(0,0),"the next teaching waits for the bar");
  int f0=w.Yield(home)[0],p0=w.Yield(home)[1];Fill(w,0);Check(w.Teach(0,0)&&w.Teaching(0,0)==0&&w.Yield(home)[0]==f0,"Shared Bread needs a Shrine");home.buildings.Add(World.ShrineBuilding);Check(w.Yield(home)[0]==f0+1&&w.Yield(home)[1]==p0,"and then gives 1 food");
  int s0=w.Yield(home)[2];Fill(w,0);Check(w.Teach(0,0)&&w.Teaching(0,1)==0,"the second teaching");home.buildings.Add(36);Check(w.Yield(home)[2]>s0,"Keepers of Knowledge gives science with a Temple");
  var abroad=Town(w,1,home,8,"Outward");int g0=w.Yield(home)[3];Fill(w,0);Check(w.Teach(0,0)&&w.Teaching(0,2)==0&&w.FaithChoices(0)==4&&w.FaithCost(0)==0&&!w.FaithReady(0)&&!w.Teach(0,1),"four choices in a game and no more");
  World.Grow(abroad);abroad.faithPressure[12]=500;w.UpdateMajorityForChecks(abroad);Check(w.FollowersAbroad(0)==1&&w.Yield(home)[3]==g0+1,"the Golden Road gives 1 gold for a foreign city that follows");
  int pool=me.faith;w.UpdateReligion();Check(me.faith==pool&&w.SpreadBonus(0)>0&&w.SpreadBonus(0)<=Teachings.SpreadMost,"after the fourth choice faith helps it spread instead of filling the bar");
  Check(w.Valid(),"the game stays valid"+w.WhyInvalid());
  var back=SaveCompaction.FromSave(JsonUtility.ToJson(w));back.UpgradeSave();Check(back.Valid()&&back.Teaching(0,0)==0&&back.Teaching(0,2)==0&&back.FaithChoices(0)==4&&back.OwnFaith(0)==12,"the choices are saved");
  // Spreading: sooner from a Temple, later into a city with a Temple of another faith, and faster at home for a people that keeps to its own.
  Func<bool,bool,bool,int> spread=(temple,held,keep)=>{var v=Menu(962);var h=v.Found(v.units.First(u=>u.owner==0&&u.type==0));v.nations[0].civ=-1;v.nations[0].tech[TechnologyCatalog.Index("mysticism")]=true;Fill(v,0);v.FoundReligion(0,12);if(temple)h.buildings.Add(36);v.nations[0].keepOwn=keep;
   var t=Town(v,keep?0:1,h,5,"Yonder");if(held){World.Grow(t);t.faithPressure[4]=300;v.UpdateMajorityForChecks(t);t.buildings.Add(36);t.religionSince=-200;v.nations[1].civ=-1;}return TurnsToTurn(v,t,12);};
  int plain=spread(false,false,false),strong=spread(true,false,false),kept=spread(false,false,true),resisted=spread(true,true,false);
  Check(plain>5&&plain<80&&strong<plain&&kept<plain&&resisted>strong,"faith spreads by itself in "+plain+" turns to a city five tiles off, in "+strong+" with a Temple, in "+kept+" at home when kept to, and in "+resisted+" against another faith with a Temple");
  // Joining: a people that takes another's faith has its gift and teachings, but not its victory.
  var j=Menu(963);var a=j.Found(j.units.First(u=>u.owner==0&&u.type==0));var b=Town(j,1,a,8,"Elders");foreach(var o in new[]{0,1}){j.nations[o].tech[TechnologyCatalog.Index("mysticism")]=true;j.nations[o].civ=-1;Fill(j,o);}
  Check(j.FoundReligion(1,16)&&j.JoinReason(0,16)!="","a faith must live in your cities before you join it");World.Grow(a);a.faithPressure[16]=80;j.UpdateMajorityForChecks(a);Check(j.JoinFaith(0,16)&&j.OwnFaith(0)==16&&j.nations[0].founded==-1&&j.FounderOf(16)==1,"then you may");
  string line;Check(j.ReligiousProgress(0,out line)==0f&&line.Contains("another people founded"),"only its founders can win by it");Check(j.OpinionLines(1,0).Any(l=>l.Key.StartsWith("Shares our faith")&&l.Value==5),"sharing a faith warms its founders");
  Fill(j,0);j.Teach(0,0);Fill(j,0);j.Teach(0,0);Fill(j,0);j.Teach(0,2);Check(j.OpinionLines(1,0).Any(l=>l.Key=="Common Brotherhood"&&l.Value==10),"and Common Brotherhood more");Check(j.Valid(),"a joined faith is valid"+j.WhyInvalid());
  // Points from ChatGPT's review: a capital full of another faith, a people with units and no city, a captured capital, the faintest neighbour.
  {var v=Menu(965);var h=v.Found(v.units.First(u=>u.owner==0&&u.type==0));World.Grow(h);h.faithPressure[4]=World.PressureMost;v.UpdateMajorityForChecks(h);v.nations[0].civ=-1;Fill(v,0);Check(v.FoundReligion(0,12)&&h.religion==12&&v.Valid(),"a new faith takes hold even in a capital full of another");
   v.cities.RemoveAll(x=>x.owner>0);var b1=Town(v,1,h,9,"Lone");v.ReligiousProgress(0,out line);Check(v.nations.Count(n=>n!=null)>2&&line.Contains("of 1 rival capitals needed"),"rivals without a city are not counted as capitals to win ("+line+")");
   int far=TurnsToTurn(v,b1,12);Check(far<200,"even the faintest neighbour turns in the end ("+far+" turns)");
   v.nations[0].teachA=v.nations[0].teachB=v.nations[0].teachC=1;v.nations[0].faithChoices=4;int was=v.Yield(h)[3];v.nations[0].capital=99999;Check(v.Yield(h)[3]==was,"the Golden Road reaches the capital a people has now");}
  // The switch.
  Check(j.OpennessReason(0)==""&&j.SetKeepOwn(0,true)&&j.KeepsToOwn(0)&&!j.SetKeepOwn(0,true)&&j.SetKeepOwn(0,false),"the switch can be changed at any time");
  var guest=Town(j,0,a,5,"Guesthouse");World.Grow(guest);guest.faithPressure[4]=300;j.UpdateMajorityForChecks(guest);int calm=j.ReligionContent(guest);j.SetKeepOwn(0,true);Check(calm==1&&j.ReligionContent(guest)==(ReligionCatalog.Tenet(4)==4?1:0),"welcoming other faiths keeps their cities content");
  // An older save: the founder keeps its faith, others take their capital's, the bar keeps what was gathered.
  var old=SaveCompaction.FromSave(JsonUtility.ToJson(j));old.version=52;foreach(var n in old.nations){n.joinedFaith=0;n.faithChoices=n.teachA=n.teachB=n.teachC=0;}old.nations[0].faith=900;old.cities.First(c=>c.owner==0).buildings.Add(World.CathedralBuilding);old.UpgradeSave();
  Check(old.version==World.SaveVersion&&old.Valid()&&old.nations[1].founded==16&&old.FaithChoices(1)==1&&old.OwnFaith(0)==16&&old.FaithChoices(0)==1&&old.nations[0].faith==900&&old.FaithReady(0),"an older save keeps its faiths and its gathered faith"+old.WhyInvalid());
  Check(old.Teach(0,1)&&old.Teach(0,0)&&old.Teach(0,1)==(900-Teachings.Costs[1]-Teachings.Costs[2]>=Teachings.Costs[3]),"which pays for its first teachings at once");
  // Rivals play by the same rules.
  var g=Menu(964);foreach(var u in g.units.Where(u=>u.type==0).ToList())g.Found(u);for(int o=1;o<g.civCount;o++){g.nations[o].tech[TechnologyCatalog.Index("mysticism")]=true;Fill(g,o);}g.UpdateReligion();
  Check(Enumerable.Range(1,g.civCount-1).Where(o=>g.cities.Any(c=>c.owner==o)&&g.nations[o].civ!=31).All(o=>g.OwnFaith(o)>=0&&g.FaithChoices(o)==1),"a rival with a full bar chooses a faith");
  for(int k=0;k<3;k++){for(int o=1;o<g.civCount;o++)Fill(g,o);g.UpdateReligion();}Check(Enumerable.Range(1,g.civCount-1).Where(o=>g.OwnFaith(o)>=0).All(o=>g.FaithChoices(o)==4)&&g.Valid(),"and then its three teachings"+g.WhyInvalid());
  // Thirteen peoples and eleven faiths: nobody is left without a way.
  Check(Enumerable.Range(0,ReligionCatalog.Count).All(r=>g.JoinReason(0,r)!=""),"nothing to join while new faiths remain and none lives here");
 }
 public static void Run(){
  Rules();
  var all=Enumerable.Range(0,ReligionCatalog.FoundableCount).ToList();
  // What they say.
  Check(all.Count==23&&all.Select(ReligionCatalog.Name).Distinct().Count()==23&&OlderFaithNames.Names.Length==23,"twenty-three faiths, each with its own name, for the twenty-three there were");
  string said=string.Join("\n",all.Select(r=>ReligionCatalog.Name(r)+" "+ReligionCatalog.History(r)+" "+ReligionCatalog.TenetName(r)).Concat(Teachings.Names.SelectMany(n=>n)).Concat(Teachings.Texts.SelectMany(n=>n)).ToArray());
  foreach(var real in OlderFaithNames.Names)Check(said.IndexOf(real,StringComparison.OrdinalIgnoreCase)<0,"no text names "+real);
  foreach(var word in new[]{"Demeter","Isis","Hephaestus","Ptah","Hermes","Mercury","Delphi","Siwa","elevator","space","station","power","machine","highway","gateway","portal"})Check(said.IndexOf(word,StringComparison.OrdinalIgnoreCase)<0,"no text says "+word);
  Check(all.All(r=>!ReligionCatalog.Name(r).StartsWith("The ")&&ReligionCatalog.Name(r).Length<=17&&ReligionCatalog.History(r).Length>=60),"names are short, without their \"the\", and each says what its people believe");
  // The two families that know nothing of the old world never speak of it, and serve the fantasy map: enough for every founder, every gift.
  var plain=all.Where(r=>!ReligionCatalog.HomeOnly(r)).ToList();Check(plain.Count==11&&all.Count(ReligionCatalog.HomeOnly)==12,"eleven faiths belong to any world and twelve to the home world");
  foreach(int r in plain)foreach(var word in new[]{"old world","old people","tower","fell","Stump","Kettles","Star","Door"})Check((ReligionCatalog.Name(r)+" "+ReligionCatalog.History(r)).IndexOf(word,StringComparison.Ordinal)<0,"the "+ReligionCatalog.Name(r)+" does not speak of the old world ("+word+")");
  Check(plain.Select(ReligionCatalog.Tenet).Distinct().Count()==7,"the fantasy map has every kind of gift");
  // The home world: every one can be founded by a people that knows enough, and the notes say "the".
  var w=Menu(951);Check(!w.FantasyLand&&w.olderFaiths.Count==0,"a new game has no older faiths");var c=Ready(w);Check(all.All(r=>w.FoundingReason(0,r)==""),"all twenty-three can be founded on the home world");
  Check(w.FoundReligion(0,22)&&w.FaithName(22)=="Long Road"&&w.TheFaith(22)=="the Long Road"&&w.log.Any(l=>l.Contains("founded the Long Road")),"founding is told in a sentence");
  int branch=23;w.faithRecords.Add(new FaithRecord{religion=branch,founder=-1,turn=1,parent=22,tenet=2,name="Reformed Long Road"});Check(branch>=23&&w.TheFaith(branch).StartsWith("the ")&&w.TheFaith(branch).Contains("Long Road")&&!w.OlderFaith(branch)&&w.FaithGift(branch)==ReligionCatalog.GiftTexts[2],"a branch of an older save keeps its name and gift: "+w.TheFaith(branch));
  Check(w.Valid(),"the game stays valid"+w.WhyInvalid());
  // A save from before: what was founded keeps its name, its branches too; the rest are the new ones; loading twice changes nothing.
  var old=SaveCompaction.FromSave(JsonUtility.ToJson(w));foreach(var f in old.faithRecords)if(f.religion>=23)f.name="Reformed Canaanite Religion";old.version=51;old.UpgradeSave();
  Check(old.version==World.SaveVersion&&old.Valid(),"an older save loads"+old.WhyInvalid());Check(old.FaithName(22)==OlderFaithNames.Names[22]&&old.TheFaith(22)==OlderFaithNames.Names[22]&&old.TheFaith(branch)=="Reformed Canaanite Religion"&&old.FaithTenet(22)==2,"a faith already founded keeps its name and gift");
  Check(old.FaithName(12)=="Raised Stone"&&!old.OlderFaith(12)&&old.FoundingReason(0,22)!="","one not yet founded is new");
  var again=SaveCompaction.FromSave(JsonUtility.ToJson(old));again.UpgradeSave();Check(again.olderFaiths.SequenceEqual(old.olderFaiths)&&again.FaithName(22)==old.FaithName(22),"and stays so in its next save");
  // The fantasy map.
  var g=Menu(952,true);Check(g.FantasyLand,"a fantasy world");Ready(g);foreach(int r in all)Check((g.FoundingReason(0,r)=="")==plain.Contains(r),"the fantasy map offers "+(plain.Contains(r)?"":"not ")+"the "+ReligionCatalog.Name(r));Check(!g.FoundReligion(0,22)&&g.FoundReligion(0,12),"and founds only its own");
  // The peoples: who leans where, and nothing standing before the first year.
  for(int civ=0;civ<CivilisationCatalog.Count;civ++){var e=CivLore.Of(civ);if(e==null||CivilisationCatalog.IsReal(civ)||CivilisationCatalog.NativeRealm(civ)!=0)continue;string who=CivilisationCatalog.Names[civ];
   Check(e.Faiths.Distinct().Count()==e.Faiths.Length&&e.Faiths.All(all.Contains),who+" leans towards faiths there are");
   foreach(var word in new[]{"church","bishop","mosque","cathedral","empire","library","libraries","universit","legion"})Check(e.History.IndexOf(word,StringComparison.OrdinalIgnoreCase)<0,who+"'s story has no "+word+" before the first year");}
 }
}
}
