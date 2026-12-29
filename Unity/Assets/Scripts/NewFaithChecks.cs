using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The faiths of a world that began again, the names a saved game keeps, and the fantasy map's share of them (Religion.cs,
// OlderFaiths.cs; owner order, 29 Dec 2026). Run with -ruleChecks.
public static class NewFaithChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("New faiths: "+what);}
 static World Menu(int seed,bool fantasy=false){return World.New(seed,"Verdant Union",0,1,1,0,2,1,5,0,hex:true,natives:false,rations:true,worlds:World.WorldsInPlay,fantasyRivals:fantasy);}
 static City Ready(World w){var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));for(int k=0;k<w.nations[0].tech.Length;k++)w.nations[0].tech[k]=true;c.buildings.Add(36);w.nations[0].faith=5000;Check(w.ChoosePantheon(0,0),"a pantheon can be chosen");return c;}
 public static void Run(){
  var all=Enumerable.Range(0,ReligionCatalog.FoundableCount).ToList();
  // What they say.
  Check(all.Count==23&&all.Select(ReligionCatalog.Name).Distinct().Count()==23&&OlderFaithNames.Names.Length==23,"twenty-three faiths, each with its own name, for the twenty-three there were");
  string said=string.Join("\n",all.Select(r=>ReligionCatalog.Name(r)+" "+ReligionCatalog.History(r)+" "+ReligionCatalog.TenetName(r)).Concat(ReligionCatalog.PantheonNames).Concat(ReligionCatalog.PantheonText).ToArray());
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
  Check(w.SiteCheckText(22),"its summary reads as one");
  int branch=w.Schism(22);Check(branch>=23&&w.TheFaith(branch).StartsWith("the ")&&w.TheFaith(branch).Contains("Long Road")&&!w.OlderFaith(branch)&&w.FaithGift(branch)==ReligionCatalog.GiftTexts[2],"a branch takes its parent's name and gift: "+w.TheFaith(branch));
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
public partial class World {
 internal bool SiteCheckText(int r){string line=FaithSummary(r);return line.Contains(TheFaith(r))&&line.Contains("is followed in ");}
}
}
