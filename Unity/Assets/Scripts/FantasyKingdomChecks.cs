using System;
using System.Linq;
namespace ParadigmRealm {
// The Zarevan Crown (owner request, 18 Nov 2026): a fantasy kingdom numbered after everyone else, so nothing else moves.
public static class FantasyKingdomChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Fantasy kingdoms: "+what);}
 // The First Peoples (29 Dec 2026): their own page, never among the kingdoms, each other's rivals.
 static void FirstPeoplesChecks(){
  Check(FirstPeoples.First==FantasyKingdoms.First+1&&FantasyKingdoms.People.Count==1+FirstPeoples.Count&&CivilisationCatalog.Count==FirstPeoples.First+FirstPeoples.Count,"the First Peoples are 160 to 169");
  var on=Enumerable.Range(FirstPeoples.First,FirstPeoples.Count).ToList();var was=on.Select(i=>CivilisationCatalog.Enabled[i]).ToList();foreach(int i in on)CivilisationCatalog.Enabled[i]=true;
  try{
   Check(!CivilisationCatalog.Offered().Any(FirstPeoples.Is)&&FirstPeoples.All().Count()==FirstPeoples.Count,"they have a page of their own");Check(on.Select(i=>CivLore.Of(i).Agenda).Distinct().Count()==CivLore.AgendaNames.Length,"between them they want every kind of thing of their neighbours");
   Check(on.SelectMany(i=>SealedPeoples.Of(i).Cities).Distinct().Count()==FirstPeoples.Count*16,"every town has its own name");
   foreach(int i in on){var e=CivLore.Of(i);Check(e.History.Length>=500&&CivilisationCatalog.NativeRealm(i)==0&&!CivilisationCatalog.IsNative(i),CivilisationCatalog.Names[i]+" are people of this world with a story");
    foreach(var word in new[]{" king "," queen "," knight","castle"," sword"," iron ","throne"," silk"})Check((e.History+e.Background+CivilisationCatalog.Greetings[i]).IndexOf(word,StringComparison.OrdinalIgnoreCase)<0,CivilisationCatalog.Names[i]+": nothing medieval in it ("+word+")");
    var w=World.New(300+i,CivilisationCatalog.Names[i],0,1,1,0,2,2,8,civChoice:i,hex:true,natives:false);Check(w.nations[0].civ==i&&Enumerable.Range(1,7).All(o=>FirstPeoples.Is(w.nations[o].civ))&&w.nations.Take(8).Select(n=>n.civ).Distinct().Count()==8&&w.Valid(),CivilisationCatalog.Names[i]+" meet other First Peoples only");
    var town=w.Found(w.units.First(u=>u.owner==0&&u.type==0));Check(town!=null&&town.name==SealedPeoples.Of(i).Cities[0],"and found "+SealedPeoples.Of(i).Cities[0]);}
   var k=World.New(321,"Azure Crown",0,1,1,0,2,2,8,civChoice:0,hex:true,natives:false);Check(!Enumerable.Range(1,7).Any(o=>FirstPeoples.Is(k.nations[o].civ)),"a kingdom meets kingdoms");
   // A people of your own making with one of their faces (30 Dec 2026) starts among them, and nobody else wears that face.
   foreach(int face in new[]{160,164,167}){var m=World.New(330+face,"Hearth of Ours",0,1,1,0,2,2,8,civChoice:-1,leader:"Anwe",portrait:face,traitA:2,traitB:8,hex:true,natives:false);
    Check(m.nations[0].civ==-1&&m.nations[0].portrait==face&&m.nations[0].leader=="Anwe"&&m.HasTrait(0,2)&&m.HasTrait(0,8)&&m.Valid(),"a people of your own keep their name, leader, face and traits ("+face+")");
    Check(Enumerable.Range(1,7).All(o=>FirstPeoples.Is(m.nations[o].civ)&&m.nations[o].portrait!=face),"they meet First Peoples only and nobody has their face ("+face+")");
    var first=m.Found(m.units.First(u=>u.owner==0&&u.type==0));Check(first!=null&&first.name==FirstPeoples.OwnTowns[0],"their first town is "+FirstPeoples.OwnTowns[0]);}
   Check(FirstPeoples.OwnTowns.Distinct().Count()==FirstPeoples.OwnTowns.Length&&!on.SelectMany(i=>SealedPeoples.Of(i).Cities).Intersect(FirstPeoples.OwnTowns).Any(),"their town names are nobody else's");
   var o2=World.New(340,"My civilisation",0,1,1,0,2,2,8,civChoice:-1,leader:"",portrait:7,traitA:2,traitB:8,hex:true,natives:false);Check(!Enumerable.Range(1,7).Any(o=>FirstPeoples.Is(o2.nations[o].civ)),"a custom kingdom still meets kingdoms");
  }finally{for(int k=0;k<on.Count;k++)CivilisationCatalog.Enabled[on[k]]=was[k];}
 }
 public static void Run(){
  int z=FantasyKingdoms.First;Check(CivilisationCatalog.Count==z+FantasyKingdoms.People.Count&&CivilisationCatalog.Names[z]=="Zarevan Crown"&&CivilisationCatalog.Leaders[z]=="Sovereign Hamzah","the Zarevan Crown is civilisation "+z);
  Check(CivilisationCatalog.Names[84]==SpeciesPeoples.People[0].Name&&CivilisationCatalog.Names[17]=="China"&&CivilisationCatalog.Names[39]==SealedPeoples.People[0].Name,"no other civilisation changed number");
  Check(!CivilisationCatalog.IsReal(z)&&!CivilisationCatalog.IsNative(z)&&CivilisationCatalog.NativeRealm(z)==0,"it is a home-world fantasy kingdom");
  Check(CivilisationCatalog.Portraits[z]==z&&CivilisationCatalog.PortraitTitles[z]=="Sovereign of the Sun Throne"&&CivilisationCatalog.Greetings[z].Contains("Sun Throne"),"portrait, title and greeting");
  var e=CivLore.Of(z);Check(e!=null&&e.Unit=="Lion Guard"&&e.UnitBase==7&&e.Building=="Paradise Garden"&&e.BuildingBase==33&&e.Agenda==3&&e.History.Length>200,"full lore with its unique unit, building and agenda");
  Check(CivilisationCatalog.Traits[z].SequenceEqual(new[]{4,1}),"Monumental and Mercantile");
  FirstPeoplesChecks();
  // Played: its rules apply and its cities take its names.
  bool was=CivilisationCatalog.Enabled[z];CivilisationCatalog.Enabled[z]=true;
  try{
  var w=World.New(191,"Zarevan Crown",0,1,1,0,1,2,3,civChoice:z,hex:true,natives:false);
  Check(w.nations[0].civ==z&&w.civilisationName=="Zarevan Crown","a game can be started as the Zarevan Crown");
  var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));Check(c!=null&&c.name=="Zarevan","its capital is Zarevan");
  Check(w.CivContent(c)==1,"Paradise Gardens: +1 content");
  Check(Enumerable.Range(1,w.civCount-1).All(o=>w.nations[o].civ!=z),"no rival is a second Zarevan Crown");
  }finally{CivilisationCatalog.Enabled[z]=was;}
 }
}
}
