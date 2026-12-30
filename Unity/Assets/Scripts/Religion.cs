using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The twenty-three faiths, invented for a world that began again (owner order, 29 Dec 2026; Design/New-Faiths-2026-12-29/README.md):
// none is a real faith or a memory of one, and none says what a work of the old world truly was. They stand in the places of the real
// faiths the game had before, with the same gifts; what a saved game founded under the earlier names keeps its name (OlderFaiths.cs).
// How faith works is in SimpleFaith.cs; winning by it in FaithVictory.cs.
public static class ReligionCatalog {
 // name (every name takes "the" in a sentence: World.TheFaith) | family | what its people believe | gift kind | what the gift is called. Families: "The old works" and "The great loss" belong to the home world, whose people live among
 // the remains; "Ancestors" and "Land and life" know nothing of them and are the only ones on the fantasy map (HomeOnly).
 // Gift kinds: 0 +1 food, 1 +1 production, 2 +2 gold, 3 +2 science, 4 +1 content, 5 +2 faith, 6 spreads half again as fast
 // (all in the cities that follow the faith, whoever owns them).
 static readonly string[][] Table={
  new[]{"Found Kin","Ancestors","All people were one family once, before the paths parted. Every stranger is a cousin who has not been found yet.","6","The Search"},
  new[]{"Fair Scale","The great loss","The old world took and never gave back. Whatever is taken from the land must be weighed against what is returned to it.","2","What Is Owed"},
  new[]{"Story Circle","Ancestors","The world is held together by the telling of it. Nobody is truly dead while their story is told at the fire.","4","Evening Tellings"},
  new[]{"Empty Chair","Ancestors","Every house keeps a chair for those who are gone. They sit with us, and we behave as if they are watching.","4","Remembered Guests"},
  new[]{"Healing Leaf","Land and life","For every sickness the earth has grown a cure, and it is our work to find it.","3","Herb Lore"},
  new[]{"Saved Seed","Land and life","Part of every harvest belongs to people not yet born. A people that eats its seed sees one more winter and no more.","0","Seed Houses"},
  new[]{"Skyroot","The old works","A tree once held up the sky, and greed cut it down to the Great Stump. Its root still lives, and every tree planted helps it grow back.","0","Planting Days"},
  new[]{"Unbroken Tally","The great loss","Someone has cut a notch for every year since the towers went dark. As long as we count, we have not forgotten.","3","Tally Houses"},
  new[]{"Answering Echo","Ancestors","Call into the hills and somebody answers. Those who went before are still listening.","5","High Places"},
  new[]{"Slow River","Land and life","The river never hurries and it always arrives. Most quarrels are only haste.","4","Patience"},
  new[]{"Closed Door","The old works","Whoever shut the Door in the Stone had a reason. Some things are kept safe by waiting.","5","Long Vigil"},
  new[]{"Open Letter","The great loss","We know now that we fell. What was learned must be told to everyone, and never again be kept in one place.","6","Letter Carriers"},
  new[]{"Raised Stone","Ancestors","A name spoken is soon gone, but a stone stands. Each generation raises one for those before it.","1","Stone Raisers"},
  new[]{"Giants' Table","The old works","Giants once cooked for the whole world in the Giants' Kettles. Nobody ate alone, so nobody should eat alone now.","0","Common Table"},
  new[]{"Drowned Harbour","The old works","The sea took the Drowned Towers, and the sea still feeds us. Every crew pours the first cup over the side in thanks.","4","Harbour Feasts"},
  new[]{"Hearth Oath","Ancestors","One fire kept our first mothers alive, and every hearth was lit from it. An oath sworn at a hearth binds the whole house.","1","Forge and Hearth"},
  new[]{"Shared Salt","Land and life","Those who have eaten salt together cannot cheat each other. Every bargain begins with a meal.","2","Salt Bond"},
  new[]{"Working Hand","The great loss","The old people let others do everything for them, until their hands forgot. What you need, learn to make.","1","Every Hand Skilled"},
  new[]{"Great Herd","Land and life","The herds were here before us and will be here after. We travel with them for a while, and then we join them.","5","Following the Herd"},
  new[]{"Mended Earth","The old works","The Shattered Earth and the Great Hollow are wounds. The land will not be whole until people fill, dig and build it better.","1","Mending Work"},
  new[]{"Kept Garden","The old works","In the Sacred Garden the world is still as it should be. Every field is a small copy of it.","0","Garden Plots"},
  new[]{"Star Keepers","The old works","The Fallen Star was a light that lost its place. They watch the others every night and write down where each one stands.","3","Night Watch"},
  new[]{"Long Road","The old works","The straight roads were laid before anyone's grandmother, and they must lead somewhere good. To keep a road open is a prayer.","2","Road Tolls"},
  // Eight places for the branches of older faiths in games saved before 30 Dec 2026; their names and gifts are in the save (FaithRecord).
  new[]{"Branch","Branch","A branch that broke away from an older faith.","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","4","Inherited rites"},
  new[]{"Branch","Branch","A branch that broke away from an older faith.","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","4","Inherited rites"},new[]{"Branch","Branch","A branch that broke away from an older faith.","4","Inherited rites"}
 };
 public const int BranchSlots=8;
 public static readonly int Count=Table.Length,FoundableCount=Table.Length-BranchSlots;
 public static string Name(int r){return r>=0&&r<Count?Table[r][0]:"None";}
 public static string Tradition(int r){return Table[r][1];}
 public static string History(int r){return Table[r][2];}
 public static int Tenet(int r){return r>=0&&r<Count?int.Parse(Table[r][3]):-1;}
 public static string TenetName(int r){return Table[r][4];}
 public static readonly string[] GiftTexts={"+1 food in the cities that follow it.","+1 production in the cities that follow it.","+2 gold in the cities that follow it.","+2 science in the cities that follow it.","+1 content citizen in the cities that follow it.","+2 faith in the cities that follow it.","It spreads half again as fast."};
 public static string TenetText(int r){return GiftTexts[Tenet(r)];}
 public static bool HomeOnly(int r){return Table[r][1]=="The old works"||Table[r][1]=="The great loss";}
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
 public int CityInfluence(City c){return 2+c.pop/2+(HasBuilding(c,36)?2:0)+(HasBuilding(c,42)?1:0)+c.buildings.Count(IsWonder)*2+FaithYield(c)+(c.religion>=0&&c.religion==OwnFaith(c.owner)?1:0)+CivInfluence(c);}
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
