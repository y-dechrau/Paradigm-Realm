using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Religion (owner request, 31 Oct 2026; save version 22). Twenty-three faiths invented for a world that began again (owner order,
// 29 Dec 2026; Design/New-Faiths-2026-12-29/README.md): none is a real faith or a memory of one, and none says what a work of the old
// world truly was. They stand in the places of the real faiths the game had before, with the same gifts and technologies, so nothing
// else changed; what a saved game founded under the earlier names keeps its name (OlderFaiths.cs). The mechanic follows the genre
// (Civilization V and VI, Old World): faith builds up, a pantheon of folk beliefs comes first, a faith is founded in a city with a
// Temple (its holy city), cities press their majority faith on cities within ten tiles, and faith buys missionaries.
public static class ReligionCatalog {
 // name (every name takes "the" in a sentence: World.TheFaith) | family | what its people believe | technology needed to found | gift
 // kind | what the gift is called. Families: "The old works" and "The great loss" belong to the home world, whose people live among
 // the remains; "Ancestors" and "Land and life" know nothing of them and are the only ones on the fantasy map (HomeOnly).
 // Gift kinds: 0 +1 food, 1 +1 production, 2 +2 gold, 3 +2 science, 4 +1 content, 5 +2 faith, 6 spreads half again as fast
 // (all in the cities that follow the faith, whoever owns them).
 static readonly string[][] Table={
  new[]{"Found Kin","Ancestors","All people were one family once, before the paths parted. Every stranger is a cousin who has not been found yet.","engineering","6","The Search"},
  new[]{"Fair Scale","The great loss","The old world took and never gave back. Whatever is taken from the land must be weighed against what is returned to it.","education","2","What Is Owed"},
  new[]{"Story Circle","Ancestors","The world is held together by the telling of it. Nobody is truly dead while their story is told at the fire.","laws","4","Evening Tellings"},
  new[]{"Empty Chair","Ancestors","Every house keeps a chair for those who are gone. They sit with us, and we behave as if they are watching.","philosophy","4","Remembered Guests"},
  new[]{"Healing Leaf","Land and life","For every sickness the earth has grown a cure, and it is our work to find it.","laws","3","Herb Lore"},
  new[]{"Saved Seed","Land and life","Part of every harvest belongs to people not yet born. A people that eats its seed sees one more winter and no more.","printing","0","Seed Houses"},
  new[]{"Skyroot","The old works","A tree once held up the sky, and greed cut it down to the Great Stump. Its root still lives, and every tree planted helps it grow back.","philosophy","0","Planting Days"},
  new[]{"Unbroken Tally","The great loss","Someone has cut a notch for every year since the towers went dark. As long as we count, we have not forgotten.","philosophy","3","Tally Houses"},
  new[]{"Answering Echo","Ancestors","Call into the hills and somebody answers. Those who went before are still listening.","feudalism","5","High Places"},
  new[]{"Slow River","Land and life","The river never hurries and it always arrives. Most quarrels are only haste.","philosophy","4","Patience"},
  new[]{"Closed Door","The old works","Whoever shut the Door in the Stone had a reason. Some things are kept safe by waiting.","maths","5","Long Vigil"},
  new[]{"Open Letter","The great loss","We know now that we fell. What was learned must be told to everyone, and never again be kept in one place.","industrialisation","6","Letter Carriers"},
  new[]{"Raised Stone","Ancestors","A name spoken is soon gone, but a stone stands. Each generation raises one for those before it.","mysticism","1","Stone Raisers"},
  new[]{"Giants' Table","The old works","Giants once cooked for the whole world in the Giants' Kettles. Nobody ate alone, so nobody should eat alone now.","mysticism","0","Common Table"},
  new[]{"Drowned Harbour","The old works","The sea took the Drowned Towers, and the sea still feeds us. Every crew pours the first cup over the side in thanks.","sailing","4","Harbour Feasts"},
  new[]{"Hearth Oath","Ancestors","One fire kept our first mothers alive, and every hearth was lit from it. An oath sworn at a hearth binds the whole house.","feudalism","1","Forge and Hearth"},
  new[]{"Shared Salt","Land and life","Those who have eaten salt together cannot cheat each other. Every bargain begins with a meal.","engineering","2","Salt Bond"},
  new[]{"Working Hand","The great loss","The old people let others do everything for them, until their hands forgot. What you need, learn to make.","engineering","1","Every Hand Skilled"},
  new[]{"Great Herd","Land and life","The herds were here before us and will be here after. We travel with them for a while, and then we join them.","feudalism","5","Following the Herd"},
  new[]{"Mended Earth","The old works","The Shattered Earth and the Great Hollow are wounds. The land will not be whole until people fill, dig and build it better.","banking","1","Mending Work"},
  new[]{"Kept Garden","The old works","In the Sacred Garden the world is still as it should be. Every field is a small copy of it.","banking","0","Garden Plots"},
  new[]{"Star Keepers","The old works","The Fallen Star was a light that lost its place. They watch the others every night and write down where each one stands.","maths","3","Night Watch"},
  new[]{"Long Road","The old works","The straight roads were laid before anyone's grandmother, and they must lead somewhere good. To keep a road open is a prayer.","currency","2","Road Tolls"},
  // Eight slots for branches born of schisms (FaithWorld.cs); their names and tenets come from the world, never founded directly.
  new[]{"Branch","Branch","A branch that broke away from an older faith.","mysticism","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","mysticism","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","mysticism","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","mysticism","4","Inherited rites"},
  new[]{"Branch","Branch","A branch that broke away from an older faith.","mysticism","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","mysticism","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","mysticism","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","mysticism","4","Inherited rites"}
 };
 public static readonly int Count=Table.Length,FoundableCount=Table.Length-FaithCatalog.BranchSlots;
 public static string Name(int r){return r>=0&&r<Count?Table[r][0]:"None";}
 public static string Tradition(int r){return Table[r][1];}
 public static string History(int r){return Table[r][2];}
 public static string Tech(int r){return Table[r][3];}
 public static int Tenet(int r){return r>=0&&r<Count?int.Parse(Table[r][4]):-1;}
 public static string TenetName(int r){return Table[r][5];}
 public static readonly string[] GiftTexts={"+1 food in the cities that follow it.","+1 production in the cities that follow it.","+2 gold in the cities that follow it.","+2 science in the cities that follow it.","+1 content citizen in the cities that follow it.","+2 faith in the cities that follow it.","It spreads half again as fast."};
 public static string TenetText(int r){return GiftTexts[Tenet(r)];}
 public static bool HomeOnly(int r){return Table[r][1]=="The old works"||Table[r][1]=="The great loss";}
 // Pantheons: folk beliefs a civilisation adopts first, applying in every city it owns (the capital only for Festival Gods).
 public static readonly string[] PantheonNames={"Harvest Mother","Forge God","God of Trade","Oracle","Ancestor Spirits","Festival Gods"};
 public static readonly string[] PantheonText={"Rites for the fields and the newborn: +1 food in every city.","Smiths and builders work in his name: +1 production in every city.","Every market opens with his blessing: +2 gold in every city.","Seers who are asked before every great choice: +1 science in every city.","Honouring the dead at household shrines: +1 faith in every city.","Feast days for the gods: +2 content citizens in the capital."};
}
public partial class World {
 public const int PantheonCost=25,MissionCost=40;
 public int FoundingCost(){return 60+20*nations.Count(n=>n.founded>=0);}
 public int MaxReligions(){return Math.Min(8,Math.Max(3,civCount));}
 public bool IsHolyCity(City c){return nations.Any(n=>n.holyCity==c.id&&n.founded>=0)||faithRecords!=null&&faithRecords.Any(f=>f.holyCity==c.id);}
 public int FaithYield(City c){if(Disorder(c))return 0;int f=BaseFaith(c);int extra=MinorFaith(c.owner);return extra>0?f+f*extra/100:f;}
 int BaseFaith(City c){var n=nations[c.owner];int f=(n.capital==c.id||modernRules?1:0)+PilgrimFaith(c)+ShrineFaith(c);if(HasBuilding(c,36))f+=2;if(IsHolyCity(c))f+=3;if(n.pantheon==4)f++;if(FaithTenet(c.religion)==5)f+=2;f+=BeliefFaith(c);return Math.Max(0,f+CivFaith(c)+AgeFaith(c));}
 public int FaithPerTurn(int owner){return cities.Where(c=>c.owner==owner).Sum(FaithYield);}
 // Tenets help the cities that follow the faith; the pantheon helps every city of its civilisation.
 void ApplyReligionYields(City c,ref int f,ref int p,ref int s,ref int g){WayYields(c,ref f,ref p,ref s,ref g);GodYields(c,ref f,ref p,ref s,ref g);int pan=nations[c.owner].pantheon;if(pan==0)f++;else if(pan==1)p++;else if(pan==2)g+=2;else if(pan==3)s++;BeliefYields(c,ref f,ref p,ref s,ref g);switch(FaithTenet(c.religion)){case 0:f++;break;case 1:p++;break;case 2:g+=2;break;case 3:s+=2;break;}}
 public int ReligionContent(City c){var n=nations[c.owner];return (FaithTenet(c.religion)==4?1:0)+(n.pantheon==5&&n.capital==c.id?2:0)+(c.religion>=0&&c.religion==n.founded?1:0)+BeliefContent(c)+GodContent(c);}
 // The founder's tithe: +1 gold for every two cities in the world that follow its faith.
 public int ReligionTithe(int owner){int r=nations[owner].founded;return r<0?0:cities.Count(c=>c.religion==r)/2*TitheMultiplier(owner);}
 public int Followers(int religion){return cities.Count(c=>c.religion==religion);}
 public string ReligionFounder(int religion){for(int o=0;o<civCount;o++)if(nations[o].founded==religion)return NationName(o);var f=Record(religion);return f!=null?"(its founders are gone)":"";}
 public string PantheonReason(int owner){var n=nations[owner];if(n.pantheon>=0)return "A pantheon is already chosen.";return n.faith<PantheonCost?"Needs "+PantheonCost+" faith ("+n.faith+" so far).":"";}
 public bool ChoosePantheon(int owner,int p){if(p<0||p>=ReligionCatalog.PantheonNames.Length||PantheonReason(owner)!="")return false;var n=nations[owner];n.faith-=PantheonCost;n.pantheon=p;if(owner==0)Note("Pantheon adopted: "+ReligionCatalog.PantheonNames[p]+".");return true;}
 public City HolyCityCandidate(int owner){return cities.Where(c=>c.owner==owner&&HasBuilding(c,36)&&!IsHolyCity(c)).OrderByDescending(c=>c.pop).ThenBy(c=>c.id).FirstOrDefault();}
 public bool ReligionTaken(int r){return nations.Any(n=>n.founded==r);}
 public string FoundingReason(int owner,int r){var n=nations[owner];if(IsBranchSlot(r))return "Branches are born of schisms, not founded.";if(n.founded>=0)return "You have already founded a faith.";if(n.pantheon<0)return "Adopt a pantheon first.";if(nations.Count(a=>a.founded>=0)>=MaxReligions())return "Every faith this world can hold has been founded.";if(!HasTech(owner,"mysticism"))return "Requires "+TechnologyCatalog.Called("mysticism")+".";if(r>=0){if(ReligionTaken(r))return "Already founded: "+TheFaith(r)+".";if(!FaithFits(r))return "The peoples of this world never knew what that faith remembers.";if(!HasTech(owner,ReligionCatalog.Tech(r)))return "Requires "+TechNames[TechnologyCatalog.Index(ReligionCatalog.Tech(r))]+".";}if(HolyCityCandidate(owner)==null)return "Needs a city with a Temple to be the holy city.";return n.faith<FoundingCost()?"Needs "+FoundingCost()+" faith ("+n.faith+" so far).":"";}
 [NonSerialized] bool choosingBeliefs;
 public bool FoundReligion(int owner,int r){if(r<0||r>=ReligionCatalog.FoundableCount||FoundingReason(owner,r)!="")return false;olderFaiths.Remove(r);/* founded now, so by its own name */var n=nations[owner];var holy=HolyCityCandidate(owner);n.faith-=FoundingCost();n.founded=r;n.holyCity=holy.id;holy.faithPressure[r]+=300;holy.religion=r;AddEraScore(owner,3,"Founded "+TheFaith(r));if(!choosingBeliefs)DefaultBeliefs(owner,r);
  if(owner==0)Note("Your people founded "+TheFaith(r)+". The holy city is "+holy.name+".");else if(KnowsNation(owner))Note(NationName(owner)+" founded "+TheFaith(r)+".");return true;}
 bool KnowsNation(int owner){return met!=null&&owner<met.Length&&met[owner];}
 // Missionaries carry the founder's faith to a city within 12 tiles of one of its following cities (+150 pressure).
 public string MissionReason(int owner,City target){var n=nations[owner];if(n.founded<0)return "Found a faith first.";if(target==null)return "No city chosen.";if(owner==0&&!At(target.x,target.y).seen)return "That city is unknown.";int range=MissionRange(owner);if(!cities.Any(c=>c.owner==owner&&c.religion==n.founded&&Distance(c.x,c.y,target.x,target.y)<=range&&FaithCanPass(c.x,c.y,target.x,target.y)))return "Too far from your faithful cities ("+range+" tiles).";if(target.owner!=owner&&Policy(target.owner)>=1)return NationName(target.owner)+" bars foreign missionaries.";if(target.owner!=owner&&FaithTreaty(owner,target.owner))return "Your religious treaty forbids it.";int price=MissionPrice(owner);return n.faith<price?"Needs "+price+" faith.":"";}
 public bool SendMissionaries(int owner,City target){if(MissionReason(owner,target)!="")return false;var n=nations[owner];n.faith-=MissionPrice(owner);target.faithPressure[n.founded]+=150;UpdateMajority(target,owner==0);if(target.owner==0&&owner!=0)Note(NationName(owner)+" sent missionaries of "+TheFaith(n.founded)+" to "+target.name+".");return true;}
 void UpdateMajority(City c,bool tell){if(c.faithPressure==null||c.faithPressure.Length!=ReligionCatalog.Count)c.faithPressure=Grow(c.faithPressure??new int[0],ReligionCatalog.Count);int best=-1,top=59;for(int r=0;r<ReligionCatalog.Count;r++)if(c.faithPressure[r]>top){top=c.faithPressure[r];best=r;}if(best!=c.religion){if(c.owner==0&&(tell||best>=0))Note(c.name+(best>=0?" now follows "+TheFaith(best)+".":" no longer has a majority faith."));c.religion=best;c.religionSince=turn;if(best>=0)for(int o=0;o<civCount;o++)if(nations[o].founded==best&&!(nations[o].holyCity==c.id))AddEraScore(o,2,c.name+" converted to "+TheFaith(best));}}
 // Once a turn: faith is gathered, rivals act, then every city presses its majority faith on cities within ten tiles.
 public void UpdateReligion(){foreach(int part in UpdateReligionSteps()){}}
 // In steps (owner report, 15 Nov 2026: the end of a turn stuttered): a few nations, then a few dozen cities, at a time.
 public IEnumerable<int> UpdateReligionSteps(){
  if(modernRules){int gathered=0;foreach(var c in cities){c.faith=Math.Min(CityFaithCap,Math.Max(0,c.faith)+FaithYield(c));if(++gathered%8==0)yield return 1;}}yield return 1;FaithTurn();yield return 2;
  for(int o=0;o<civCount;o++){nations[o].faith+=FaithPerTurn(o);AdvanceDoctrines(o);if(o>0){ReligionAI(o);FaithBuildingAI(o);}if(o%8==7)yield return 3;}
  yield return 4;var adds=new Dictionary<City,int[]>();int counted=0;
  foreach(var s in cities.ToList()){if(++counted%8==0)yield return 5;if(s.religion<0)continue;int r=s.religion,power=(IsHolyCity(s)&&(nations.Any(n=>n.holyCity==s.id&&n.founded==r)||faithRecords!=null&&faithRecords.Any(f=>f.religion==r&&f.holyCity==s.id))?8:4)+(HasBuilding(s,36)?2:0);if(FaithTenet(r)==6)power=power*3/2;power=power*SendFactor(s,r)/100;int range=PressureRange(r);power=power*CivPressure(s.owner)/100;
   foreach(var t in cities){int d=Distance(s.x,s.y,t.x,t.y);if(d>range||!FaithCanPass(s.x,s.y,t.x,t.y))continue;int gain=t==s?power:Math.Max(1,power*(range+1-d)/(range)*ReceiveFactor(s,t,r)/100);int[] a;if(!adds.TryGetValue(t,out a)){a=new int[ReligionCatalog.Count];adds[t]=a;}a[r]+=gain;}}
  foreach(var c in cities){if(c.faithPressure==null||c.faithPressure.Length!=ReligionCatalog.Count)c.faithPressure=Grow(c.faithPressure??new int[0],ReligionCatalog.Count);int[] a;adds.TryGetValue(c,out a);for(int r=0;r<ReligionCatalog.Count;r++){c.faithPressure[r]-=c.faithPressure[r]/50;if(a!=null)c.faithPressure[r]=Math.Min(3000,c.faithPressure[r]+a[r]);}UpdateMajority(c,false);}
 }
 void ReligionAI(int owner){var n=nations[owner];var r=new Random(seed+turn*131+owner*17);
  if(n.pantheon<0&&n.faith>=PantheonCost)ChoosePantheon(owner,r.Next(ReligionCatalog.PantheonNames.Length));
  if(n.founded<0&&n.pantheon>=0&&!IsNativeNation(owner)){int wanted=PreferredFaith(owner);var options=Enumerable.Range(0,ReligionCatalog.Count).Where(f=>FoundingReason(owner,f)=="").ToList();if(wanted>=0)FoundReligion(owner,wanted);else if(options.Count>0)FoundReligion(owner,options[r.Next(options.Count)]);}
  PriestBuyingAI(owner);
  if(n.founded>=0&&n.faith>=MissionCost+10){var home=cities.Where(c=>c.owner==owner&&c.religion==n.founded).ToList();var target=cities.Where(c=>c.religion!=n.founded&&home.Any(h=>Distance(h.x,h.y,c.x,c.y)<=12&&FaithCanPass(h.x,h.y,c.x,c.y))).OrderBy(c=>c.owner==owner?0:1).ThenBy(c=>home.Min(h=>Distance(h.x,h.y,c.x,c.y))).FirstOrDefault();if(target!=null)SendMissionaries(owner,target);}
 }
 bool ReligionValid(){if(nations.Any(n=>n.faith<0||n.pantheon< -1||n.pantheon>=ReligionCatalog.PantheonNames.Length||n.founded< -1||n.founded>=ReligionCatalog.Count))return false;var founded=nations.Where(n=>n.founded>=0).Select(n=>n.founded).ToList();if(founded.Distinct().Count()!=founded.Count)return false;
  return cities.All(c=>c.faithPressure!=null&&c.faithPressure.Length==ReligionCatalog.Count&&c.faithPressure.All(v=>v>=0)&&c.religion>=-1&&c.religion<ReligionCatalog.Count)&&tiles.All(t=>t.swayCiv>=-1&&t.swayCiv<civCount&&t.sway>=0&&t.sway<=100);}
 void UpgradeReligion(){foreach(var n in nations){n.faith=0;n.pantheon=-1;n.founded=-1;n.holyCity=-1;}foreach(var c in cities){c.faithPressure=new int[ReligionCatalog.Count];c.religion=-1;}foreach(var t in tiles){t.swayCiv=-1;t.sway=0;}}
}
}
namespace ParadigmRealm {
// Border influence (owner request, 31 Oct 2026). Cities of one civilisation share a single territory, so their borders merge.
// Where two civilisations' borders meet, each tile in reach of both feels the culture and piety of the nearby cities
// (CityInfluence, weakened with distance). When a rival's influence is stronger, the tile slowly swings towards it, a few
// percent a turn; at 90% it changes hands and joins that civilisation's territory. If the owner is stronger again the swing
// fades. Tiles next to a city never change hands.
public partial class World {
 public int TerritoryRadius(City c){return Math.Max(Math.Min(4,2+c.age/25),WorkRadius(c));}
 public int CityInfluence(City c){return 2+c.pop/2+(HasBuilding(c,36)?2:0)+(HasBuilding(c,42)?1:0)+c.buildings.Count(IsWonder)*2+FaithYield(c)+(c.religion>=0&&c.religion==nations[c.owner].founded?1:0)+CivInfluence(c);}
 public void SpreadInfluence(){foreach(int part in SpreadInfluenceSteps()){}}
 // In pieces (owner report, 15 Nov 2026): a dozen cities at a time, then the border tiles.
 public IEnumerable<int> SpreadInfluenceSteps(){
  int n=tiles.Length;var own=new float[n];var near=new bool[n];var rivals=new Dictionary<int,Dictionary<int,float>>();int spread=0;
  foreach(var c in cities.ToList()){if(++spread%12==0)yield return 1;float s=CityInfluence(c);int radius=TerritoryRadius(c);
   for(int dy=-radius;dy<=radius;dy++)for(int dx=-radius;dx<=radius;dx++){var t=StepIn(c.x,c.y,dx,dy,radius);if(t==null)continue;int d=Distance(t.x,t.y,c.x,c.y);if(d>radius)continue;int i=t.y*Width+t.x;if(d<=1){near[i]=true;continue;}float p=s/(1+d);
    if(t.owner==c.owner)own[i]+=p;else{Dictionary<int,float> m;if(!rivals.TryGetValue(i,out m)){m=new Dictionary<int,float>();rivals[i]=m;}float was;m.TryGetValue(c.owner,out was);m[c.owner]=was+p;}}}
  yield return 2;bool changed=false;int lost=0,gained=0;string taker="";
  for(int i=0;i<n;i++){var t=tiles[i];Dictionary<int,float> m;if(t.owner<0||near[i]||!rivals.TryGetValue(i,out m)){if(t.sway>0){t.sway=Math.Max(0,t.sway-3);if(t.sway==0)t.swayCiv=-1;}continue;}
   var best=m.OrderByDescending(kv=>kv.Value).First();float pa=own[i],pb=best.Value;
   if(pb>pa){if(t.swayCiv!=best.Key){t.swayCiv=best.Key;t.sway=0;}t.sway=Math.Min(100,t.sway+Math.Max(2,Math.Min(6,(int)Math.Round(12*(pb-pa)/(pb+pa)))));
    if(t.sway>=90){int old=t.owner;t.owner=best.Key;t.swayCiv=-1;t.sway=0;changed=true;if(old==0){lost++;taker=NationName(best.Key);}if(best.Key==0)gained++;}}
   else if(t.sway>0){t.sway=Math.Max(0,t.sway-3);if(t.sway==0)t.swayCiv=-1;}}
  if(lost>0)Note(lost+(lost==1?" border tile":" border tiles")+" passed to "+taker+", whose culture and faith there are stronger.");
  if(gained>0)Note(gained+(gained==1?" border tile":" border tiles")+" joined your territory, drawn by your culture and faith.");
  if(changed)networks=null;
 }
}
}
namespace ParadigmRealm {
public partial class World {
 // One plain next step for the Religion screen (owner request, 8 Nov 2026: fewer things at once).
 public string FaithNextStep(int owner){
  var n=nations[owner];var e=NextFaithEvent();if(owner==0&&e!=null)return "A decision awaits: "+FaithCatalog.EventNames[e.kind]+".";
  if(n.pantheon<0){string why=PantheonReason(owner);return why==""?"Your people are ready to choose a pantheon, the gods of their fields and hearths.":"Gather faith for a pantheon: "+n.faith+" of "+PantheonCost+" (+"+FaithPerTurn(owner)+" a turn). Every city makes some faith.";}
  int state=StateReligion(owner);
  if(n.founded<0&&state<0){string why=FoundingReason(owner,-1);return why==""?"You can found a faith. Choose what it teaches.":"Next, found a faith. "+why;}
  if(modernRules&&n.doctrine<0&&Enumerable.Range(0,DoctrineCatalog.Count).Any(d=>DoctrineReason(owner,d)==""))return "Choose a doctrine in the Faith Tree: your devotion is waiting.";
  var noTemple=cities.Where(c=>c.owner==owner&&!HasBuilding(c,36)).OrderByDescending(c=>c.pop).FirstOrDefault();
  if(noTemple!=null)return "Give "+noTemple.name+" a Shrine, then a Temple: they raise faith and press your beliefs on the cities around.";
  if(n.founded>=0)return "Spread your faith: send missionaries to cities nearby, and keep learning the Faith Tree.";
  return "Your people follow "+TheFaith(state)+". Keep learning the Faith Tree.";
 }
}
}
