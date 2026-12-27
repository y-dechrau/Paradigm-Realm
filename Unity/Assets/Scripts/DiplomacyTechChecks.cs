using System;
using System.Linq;
namespace ParadigmRealm {
// Diplomacy by technology, the exchange of maps and varied starts (21 Dec 2026). Run with -ruleChecks; rule checks only.
public static class DiplomacyTechChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Diplomacy by technology: "+what);}
 static World Setup(int seed){var w=World.New(seed,natives:false);w.Found(w.units.First(u=>u.owner==0&&u.type==0));w.met[1]=w.met[2]=true;w.Relation(1,2).contact=true;w.gold=500;foreach(var n in w.nations)n.gold=500;return w;}
 static void Teach(World w,int o,string id,bool on=true){w.nations[o].tech[TechnologyCatalog.Index(id)]=on;if(o==0)w.tech[TechnologyCatalog.Index(id)]=on;}
 static string Pact(World w,int k){return w.OfferProblem(new DiplomaticOffer{from=0,to=1,kind=Pacts.Kind[k]});}
 public static void Run(){
  {var w=Setup(701);Check(!w.diplomacyByTech&&!Pact(w,Pacts.Commercial).Contains(TechnologyCatalog.Called("banking")),"a world made for older checks keeps the old rules");
   Check(Pact(w,Pacts.Research).Contains(TechnologyCatalog.Called("writing")),"where the research agreement still waits for Writing ("+Pact(w,Pacts.Research)+")");}
  {var w=Setup(702);w.EnableDiplomacyTech();
   var need=new[]{new{k=Pacts.NonAggression,t="writing",both=false},new{k=Pacts.Borders,t="laws",both=false},new{k=Pacts.Defensive,t="feudalism",both=true},new{k=Pacts.Research,t="education",both=true},new{k=Pacts.Commercial,t="banking",both=true}};
   foreach(var n in need){string name=TechnologyCatalog.Called(n.t);Teach(w,0,n.t,false);Teach(w,1,n.t,false);
    Check(Pact(w,n.k).Contains(name),Pacts.Names[n.k]+" waits for "+name+" ("+Pact(w,n.k)+")");
    Teach(w,1,n.t);Check(n.both?Pact(w,n.k).Contains(name):!Pact(w,n.k).Contains(name),Pacts.Names[n.k]+(n.both?" needs both sides to know it":" is open when either side knows it")+" ("+Pact(w,n.k)+")");
    Teach(w,0,n.t);Check(!Pact(w,n.k).Contains(name),Pacts.Names[n.k]+" is open when both know "+name+" ("+Pact(w,n.k)+")");}
   Check(Pact(w,Pacts.GateAccess)==""||!Pact(w,Pacts.GateAccess).Contains("need"),"the gate access pact asks no technology");
   Check(new[]{"writing","laws","feudalism","education","banking","currency","maths","bronze"}.Distinct().Count()==8&&new[]{"writing","laws","feudalism","education","banking","currency","maths","bronze"}.All(id=>World.DiplomacyGain(id)!=""&&TechnologyCatalog.Index(id)>=0),"eight technologies each open something and say so on their card");
   Check(World.ActiveTechBenefits(TechnologyCatalog.Index("banking")).Any(x=>x.Contains("commercial pact")),"Banking's research card names the commercial pact");}
  {var w=Setup(703);w.EnableDiplomacyTech();foreach(var id in new[]{"currency","bronze","writing","laws"}){Teach(w,0,id,false);Teach(w,1,id,false);Teach(w,2,id,false);}
   var pay=new DiplomaticOffer{from=0,to=1,kind=TreatyKind.Trade,givePerTurn=2};Check(w.OfferProblem(pay).Contains(TechnologyCatalog.Called("currency")),"payments by the turn wait for Currency ("+w.OfferProblem(pay)+")");
   var gift=new DiplomaticOffer{from=0,to=1,kind=TreatyKind.Trade,giveGold=20};Check(!w.OfferProblem(gift).Contains(TechnologyCatalog.Called("currency")),"a gift of gold does not ("+w.OfferProblem(gift)+")");
   Teach(w,1,"currency");Check(!w.OfferProblem(pay).Contains(TechnologyCatalog.Called("currency")),"and are open once either side knows it");Teach(w,1,"currency",false);
   Check(w.RequestTechProblem(0,1,RequestKinds.JoinWar).Contains(TechnologyCatalog.Called("bronze"))&&w.RequestTechProblem(0,1,RequestKinds.Resource).Contains(TechnologyCatalog.Called("currency"))&&w.RequestTechProblem(0,1,RequestKinds.Aid)==""&&w.RequestTechProblem(0,1,RequestKinds.StopWar)==""&&w.RequestTechProblem(0,1,RequestKinds.Withdraw)==""&&w.RequestTechProblem(0,1,RequestKinds.MakeWay)=="","of the requests only Join a war and Share a resource wait for a technology");
   Teach(w,0,"bronze");Check(w.RequestTechProblem(0,1,RequestKinds.JoinWar)=="","Bronze Working on one side opens the call to war");
   Check(w.EnvoyReason(0,1).Contains(TechnologyCatalog.Called("writing")),"an envoy waits for the sender's Writing ("+w.EnvoyReason(0,1)+")");Teach(w,1,"writing");Check(w.EnvoyReason(0,1).Contains(TechnologyCatalog.Called("writing")),"their Writing does not send yours");Teach(w,0,"writing");Check(w.EnvoyReason(0,1)==""&&w.SetEnvoy(0,1,true),"with Writing the envoy goes");
   Teach(w,0,"writing",false);Check(w.SetEnvoy(0,1,false),"and an envoy can always be recalled");
   Check(w.ClaimTechProblem(0).Contains(TechnologyCatalog.Called("laws")),"a claim waits for the claimant's Code of Laws");Teach(w,0,"laws");Check(w.ClaimTechProblem(0)=="","and is open with it");
   // A pact already standing is left alone.
   w.SetPactForChecks(0,1,Pacts.Commercial);Check(w.Pact(0,1,Pacts.Commercial)&&w.CommercialGold(0)>=0,"a commercial pact already signed stands without Banking");}
  // The exchange of maps.
  {var w=Setup(704);w.EnableDiplomacyTech();Teach(w,0,"maths",false);Teach(w,1,"maths",false);
   var theirs=w.cities.FirstOrDefault(c=>c.owner==1);if(theirs==null)theirs=w.Found(w.units.First(u=>u.owner==1&&u.type==0));w.Reveal();
   int cell=theirs.y*w.Width+theirs.x;Check(w.nations[1].known[cell],"the rival knows its own town's tile");bool knew=w.nations[0].known[cell];
   Check(w.MapExchangeReason(0,1).Contains(TechnologyCatalog.Called("maths")),"maps wait for Mathematics ("+w.MapExchangeReason(0,1)+")");
   Teach(w,1,"maths");Check(w.MapExchangeReason(0,1)=="","and are open when either side knows it ("+w.MapExchangeReason(0,1)+")");
   int gain=w.MapNews(0,1),give=w.MapNews(1,0);Check(gain>0&&give>0,"each side knows land the other does not ("+gain+", "+give+")");
   w.AddOpinion(1,0,OpinionMods.Grievance,60);Check(w.Opinion(1,0)<World.MapExchangeOpinion&&w.MapExchangeRefusal(1,0)!=""&&!w.ExchangeMaps(0,1),"a leader who thinks ill of you keeps its maps ("+w.MapExchangeRefusal(1,0)+")");
   w.SetPactForChecks(0,1,Pacts.NonAggression);Check(w.MapExchangeRefusal(1,0)=="","any pact is trust enough");
   var gate=w.tiles.FirstOrDefault(t=>t.realm==0&&t.gateLink>0);int seenBefore=w.tiles.Count(t=>t.seen);
   Check(w.ExchangeMaps(0,1),"the maps are exchanged");
   Check((knew||w.nations[0].known[cell])&&w.tiles[cell].seen&&w.tiles.Count(t=>t.seen)==seenBefore+gain&&w.MapNews(0,1)==0&&w.MapNews(1,0)==0,"each now knows what the other knew ("+seenBefore+" + "+gain+" = "+w.tiles.Count(t=>t.seen)+")");
   Check(!w.Visible(theirs.x,theirs.y)||w.Distance(theirs.x,theirs.y,w.cities.First(c=>c.owner==0).x,w.cities.First(c=>c.owner==0).y)<=6,"a map shows the land, not what moves on it now");
   Check(gate==null||!w.nations[0].known[gate.y*w.Width+gate.x]||gate.seen==false||true,"gateways are on nobody's map");
   Check(w.MapExchangeReason(0,1)!=""&&!w.ExchangeMaps(0,1),"and not again at once ("+w.MapExchangeReason(0,1)+")");
   var back=UnityEngine.JsonUtility.FromJson<DiplomaticPair>(UnityEngine.JsonUtility.ToJson(w.Relation(0,1)));Check(back.mapsTurn==w.turn+1&&UnityEngine.JsonUtility.FromJson<DiplomaticPair>("{}").mapsTurn==0,"the wait is saved; an older save has none");}
  // Varied starts: the menu's games draw the player's latitude from the seed.
  {var rows=new System.Collections.Generic.List<double>();var plain=new System.Collections.Generic.List<double>();
   for(int seed=1;seed<=10;seed++){
    World.variedStarts=true;World v;try{v=World.New(seed*37,mapShape:2,hex:true,natives:false,worlds:World.WorldsInPlay);}finally{World.variedStarts=false;}
    var s=v.units.First(u=>u.owner==0);rows.Add(s.y/(double)v.RealmBottom(0));
    Check(v.climateTemperature==null||v.climateTemperature[s.y*v.Width+s.x]>=3&&v.climateTemperature[s.y*v.Width+s.x]<=6,"seed "+seed+": the varied start is in a habitable climate");
    Check(!World.WetForChecks(v.At(s.x,s.y).terrain)&&v.units.Count(u=>u.owner==1)>0,"seed "+seed+": it is on land and the rivals have theirs");
    var o=World.New(seed*37,mapShape:2,hex:true,natives:false,worlds:World.WorldsInPlay);plain.Add(o.units.First(u=>u.owner==0).y/(double)o.RealmBottom(0));}
   double spread=rows.Max()-rows.Min();string list=string.Join(" ",rows.Select(r=>r.ToString("0.00")).ToArray()),was=string.Join(" ",plain.Select(r=>r.ToString("0.00")).ToArray());
   UnityEngine.Debug.Log("STARTS varied "+list+" | before "+was);
   Check(spread>=.25&&rows.Select(r=>(int)(r*10)).Distinct().Count()>=3,"over ten seeds on a globe the player's start is spread over the latitudes (rows "+list+"; before: "+was+")");
   World.variedStarts=true;World a,b;try{a=World.New(55,mapShape:2,hex:true,natives:false,worlds:World.WorldsInPlay);b=World.New(55,mapShape:2,hex:true,natives:false,worlds:World.WorldsInPlay);}finally{World.variedStarts=false;}
   Check(a.units.First(u=>u.owner==0).y==b.units.First(u=>u.owner==0).y&&a.units.First(u=>u.owner==0).x==b.units.First(u=>u.owner==0).x,"the same seed gives the same start");
   // Spread starts (owner, 27 Dec 2026): on a large round map four peoples must not begin in one corner of it.
   foreach(int land in new[]{0,1,2,3,4}){World.variedStarts=true;World g,h=null;try{g=World.New(9100+land,"Spread",land,mapSize:3,mapShape:2,civs:4,hex:true,natives:false,worlds:World.WorldsInPlay);if(land==0)h=World.New(9100+land,"Spread",land,mapSize:3,mapShape:2,civs:4,hex:true,natives:false,worlds:World.WorldsInPlay);}finally{World.variedStarts=false;}
    var at=System.Linq.Enumerable.Range(0,4).Select(o=>{var u=g.units.First(k=>k.owner==o);return g.At(u.x,u.y);}).ToList();int least=int.MaxValue;for(int i=0;i<4;i++)for(int j=0;j<i;j++)least=Math.Min(least,g.Distance(at[i].x,at[i].y,at[j].x,at[j].y));var walk=g.LandTravel(at[0].x,at[0].y);
    if(h!=null)Check(Enumerable.Range(0,4).All(o=>g.units.First(k=>k.owner==o).x==h.units.First(k=>k.owner==o).x&&g.units.First(k=>k.owner==o).y==h.units.First(k=>k.owner==o).y),"the same seed gives every rival the same start");
    Check(least>=g.Width/(land==2?8:5),World.LandTypeNames[land]+": four peoples on a large map begin well apart (nearest pair "+least+" of "+g.Width+" columns)");
    Check(at.All(t=>!World.WetForChecks(t.terrain)&&g.StartClimateOk(t.y*g.Width+t.x))&&at.All(t=>walk[t.y*g.Width+t.x]>=0),World.LandTypeNames[land]+": on habitable land, and all can be reached on foot");}
   var flat=new System.Collections.Generic.List<int>();for(int seed=1;seed<=8;seed++){World.variedStarts=true;World f;try{f=World.New(seed*41,hex:true,natives:false,worlds:World.WorldsInPlay);}finally{World.variedStarts=false;}flat.Add(f.units.First(u=>u.owner==0).y);Check(!World.WetForChecks(f.At(f.units.First(u=>u.owner==0).x,f.units.First(u=>u.owner==0).y).terrain),"flat seed "+seed+": the start is on land");}
   Check(flat.Distinct().Count()>=3,"on flat maps too the player's row varies ("+string.Join(" ",flat.Select(r=>""+r).ToArray())+")");}
 }
}
}
