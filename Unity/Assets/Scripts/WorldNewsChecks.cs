using System;
using System.Linq;
namespace ParadigmRealm {
// World news and rival voices (owner request 29 Nov 2026; WorldNews.cs, LeaderVoices.cs).
public static class WorldNewsChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("World news: "+what);}
 static World Fresh(){var w=World.New(2911,"Newsland",civs:4,natives:false);if(w.rivalCalls!=null)w.rivalCalls.Clear();w.news.Clear();return w;}
 static Tile OpenLand(World w,Func<Tile,bool> ok){return w.tiles.FirstOrDefault(t=>t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&!w.cities.Any(c=>c.x==t.x&&c.y==t.y)&&ok(t));}
 public static void Run(){
  // A met rival founds a city: news, with the place.
  {var w=Fresh();w.met[1]=true;var before=w.TakeNewsSnapshot();var t=OpenLand(w,x=>true);w.cities.Add(new City{id=w.nextId++,owner=1,x=t.x,y=t.y,name="Lanternford"});
   w.NewsTurn(before);var n=w.news.FirstOrDefault(i=>i.kind==NewsKinds.Founded);
   Check(n!=null&&n.text.Contains("Lanternford")&&n.text.Contains(w.NationName(1))&&n.x==t.x&&n.y==t.y,"a met rival's new city is news, with its place ("+(n!=null?n.text:"none")+")");}
  // An unmet rival's city out of sight is not news; an unmet rival's wonder is a tale with no name.
  {var w=Fresh();w.met[2]=false;var t=OpenLand(w,x=>!x.seen);var city=new City{id=w.nextId++,owner=2,x=t.x,y=t.y,name="Hiddenmere"};var before=w.TakeNewsSnapshot();w.cities.Add(city);w.NewsTurn(before);
   Check(!w.news.Any(),"an unmet people's city out of sight is not news");
   before=w.TakeNewsSnapshot();city.buildings.Add(60);w.NewsTurn(before);var n=w.news.FirstOrDefault();
   Check(n!=null&&n.kind==NewsKinds.Rumour&&!n.text.Contains(w.NationName(2))&&!n.text.Contains("Hiddenmere"),"an unmet people's wonder reaches you as a tale, unnamed ("+(n!=null?n.text:"none")+")");}
  // War and peace between two others.
  {var w=Fresh();w.met[1]=w.met[2]=true;var before=w.TakeNewsSnapshot();
   // The two have not met each other, so DeclareWar would refuse; the check needs only a war, set on their relation directly.
   var pair=typeof(World).GetMethod("Relation",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public).Invoke(w,new object[]{1,2});
   pair.GetType().GetField("atWar").SetValue(pair,true);Check(w.AtWar(1,2),"the test pair is at war");w.NewsTurn(before);
   Check(w.news.Any(i=>i.kind==NewsKinds.War&&i.text.Contains(w.NationName(1))&&i.text.Contains(w.NationName(2))),"a war between two others is news");
   if(w.AtWar(1,2)){before=w.TakeNewsSnapshot();pair.GetType().GetField("atWar").SetValue(pair,false);w.NewsTurn(before);Check(w.news.Any(i=>i.kind==NewsKinds.Peace),"and so is their peace");}}
  // You found a city beside a met rival's land: that leader speaks, once; another such city soon after brings no second remark.
  {var w=Fresh();w.met[1]=true;var rivalCity=w.cities.First(c=>c.owner==1);
   foreach(var t in w.tiles.Where(t=>t.realm==0&&w.Distance(t.x,t.y,rivalCity.x,rivalCity.y)<=2))t.owner=1;
   var spot=OpenLand(w,x=>x.owner<0&&w.Distance(x.x,x.y,rivalCity.x,rivalCity.y)>=3&&w.Distance(x.x,x.y,rivalCity.x,rivalCity.y)<=5);Check(spot!=null,"a spot near the rival");
   var before=w.TakeNewsSnapshot();w.cities.Add(new City{id=w.nextId++,owner=0,x=spot.x,y=spot.y,name="Brashwick"});w.NewsTurn(before);
   var call=w.rivalCalls.FirstOrDefault(c=>c.from==1);Check(call!=null&&call.text.Contains("Brashwick")&&call.text.StartsWith("says:"),"the neighbour remarks on your new city ("+(call!=null?call.text:"none")+")");
   w.rivalCalls.Clear();w.turn+=World.VoiceGapAny;var spot2=OpenLand(w,x=>x.owner<0&&x!=spot&&w.Distance(x.x,x.y,rivalCity.x,rivalCity.y)>=3&&w.Distance(x.x,x.y,rivalCity.x,rivalCity.y)<=5&&w.Distance(x.x,x.y,spot.x,spot.y)>=2);
   if(spot2!=null){before=w.TakeNewsSnapshot();w.cities.Add(new City{id=w.nextId++,owner=0,x=spot2.x,y=spot2.y,name="Secondwick"});w.NewsTurn(before);Check(!w.rivalCalls.Any(c=>c.from==1),"a leader does not speak unasked again so soon");}
   Check(!w.news.Any(i=>i.text.Contains("Brashwick")),"your own city is not world news");}
  // Remarks never name a people you have not met.
  {var w=Fresh();w.met[1]=true;w.met[2]=false;w.voiceAny=-99;
   var said=typeof(World).GetMethod("VoiceStrength",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(w,new object[]{1,2}) as string;
   Check(said!=null&&said.Contains(w.NationName(2)),"the raw line names the foe");Check(!w.ConcealUnmet(said).Contains(w.NationName(2)),"and is hidden before it is shown");}
  // News is kept with the game, and a long game keeps only the newest.
  {var w=Fresh();w.met[1]=true;for(int k=0;k<World.NewsKept+10;k++){var before=w.TakeNewsSnapshot();var t=OpenLand(w,x=>!w.cities.Any(c=>w.Distance(c.x,c.y,x.x,x.y)<1));w.cities.Add(new City{id=w.nextId++,owner=1,x=t.x,y=t.y,name="Town"+k});w.NewsTurn(before);}
   Check(w.news.Count==World.NewsKept,"only the newest "+World.NewsKept+" items are kept ("+w.news.Count+")");
   var back=SaveCompaction.FromSave(UnityEngine.JsonUtility.ToJson(w));Check(back.news.Count==w.news.Count&&back.news[0].text==w.news[0].text,"news is saved with the game");}
  // Whole turns run with news on.
  {var w=World.New(2912,"Newsland",civs:4,natives:false);for(int k=0;k<1;k++)w.met[1]=true;for(int t=0;t<25;t++)w.EndTurn();Check(w.news.Count<=World.NewsKept&&w.Valid(),"twenty-five turns run with news ("+w.news.Count+" items)");}
 }
}
}
