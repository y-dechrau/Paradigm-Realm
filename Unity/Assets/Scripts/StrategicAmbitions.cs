using System;
using System.Collections.Generic;
namespace ParadigmRealm {
// Strategic ambitions (owner brief, 6 Dec 2026): what a kingdom wants over the long run, beside its traits, agenda and diplomatic
// flavours, which are untouched. A PROTOTYPE, OFF unless World.ambitionsOn is set (nothing sets it in play; Editor/AiCompareProbe.cs
// sets it to measure the effect). Four home-world kingdoms only.
// An ambition is a small table of soft weights added to a decision the rivals already make. So far that is one decision: how a
// rival scores a place for a new city (AssessSettlement). The addition is capped at Ambitions.Cap either way, against site scores
// that usually run from about 20 to 70, so it tips a choice between similar places and never overrules a clearly better one.
// It gives no resources, sight or knowledge: it reads only what AssessSettlement already reads (the tiles the rival knows) and
// counts a resource only once the rival has the technology to use it. With nothing it likes in reach, the bonus is nothing and
// the rival behaves exactly as before. The player's own site suggestions are never touched. Not saved.
public sealed class Ambition {
 public string name,text;
 // Per site: by the coast, by fresh water; per usable resource in its land: mined, from the sea, mounts (horses, camels), rich in
 // trade; per tile of the six around the centre: open ground, hills or mountains; per point of the site's own food, shields, gold.
 public int coast,water,mined,sea,mounts,tradeRich,open,high,food,shields,gold;
}
public static class Ambitions {
 public const int Cap=14;
 static readonly Dictionary<int,Ambition> byCiv=new Dictionary<int,Ambition>{
  {0,new Ambition{name="Maritime commerce",text="Harbours, sea harvests and trade.",coast=8,sea=4,gold=1}},                 // Azure Crown
  {7,new Ambition{name="Industry and defence",text="Mines, high ground and workshops.",mined=4,high=1,shields=1}},          // Frostpeak Realm
  {1,new Ambition{name="Commercial prosperity",text="Water, fertile land and rich goods.",water=6,tradeRich=3,food=1,gold=1}},// Oasis Sultanate
  {11,new Ambition{name="Mobility and expansion",text="Mounts and open country.",mounts=7,open=1}}};                        // Steppe Horde
 public static Ambition Of(int civ){Ambition a;return byCiv.TryGetValue(civ,out a)?a:null;}
 public static IEnumerable<int> Civs{get{return byCiv.Keys;}}
}
public partial class World {
 [NonSerialized] public bool ambitionsOn;
 public Ambition AmbitionOf(int owner){if(!ambitionsOn||owner<=0||owner>=civCount||IsNativeNation(owner))return null;return Ambitions.Of(nations[owner].civ);}
 // What a rival's ambition adds to a city site's score, from -Cap to +Cap; 0 for the player and with ambitions off.
 public int AmbitionSiteBonus(int owner,int x,int y,SettlementReport r){
  var a=AmbitionOf(owner);if(a==null||r==null)return 0;int b=0;
  if(r.coastal)b+=a.coast;if(r.freshWater)b+=a.water;
  foreach(int res in r.resources){
   if(!ResourceKnown(owner,res))continue;// not before the technology that uses it
   if(ResourceRegistry.Mined[res])b+=a.mined;if(ResourceRegistry.Sea[res])b+=a.sea;if(res==4||res==19)b+=a.mounts;if(ResourceRegistry.TradeYield[res]>=2)b+=a.tradeRich;}
  if(a.open!=0||a.high!=0)for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){
   if(dx==0&&dy==0)continue;var actual=StepIn(x,y,dx,dy,1);if(actual==null)continue;var t=SettlementTile(owner,actual.x,actual.y);if(t==null)continue;
   if(t.terrain==2||t.terrain==5)b+=a.high;else if(!PixelArt.IsWater(t.terrain)&&!RoughTerrain(t.terrain)&&!IsImpassable(t.terrain))b+=a.open;}
  b+=Math.Max(0,Math.Min(3,r.food))*a.food+Math.Max(0,Math.Min(4,r.production))*a.shields+Math.Max(0,Math.Min(4,r.gold))*a.gold;
  return Math.Max(-Ambitions.Cap,Math.Min(Ambitions.Cap,b));}
}
}
