using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// World news and rival voices (owner request, 29 Nov 2026: "rivals feel flat"; they should talk more, show their ambition and
// play differently; read Design/OWNER-PRIORITIES-2026-11-29.md). Nothing here changes the rules: the world is photographed when
// End Turn starts and again when it ends, and what changed in between becomes news (NewsTurn) and, now and then, a leader's
// remark on the call panel (LeaderVoices). The Chronicle rules hold: an unmet people is never named (ConcealUnmet), and their
// deeds reach you only as travellers' tales of great works. Parallel-world peoples count only once met.
[Serializable] public class NewsItem{public int turn,kind,who=-1,x=-1,y=-1;public string text="";}
public static class NewsKinds{public const int Founded=0,Captured=1,Fallen=2,WonderBegun=3,WonderDone=4,NewAge=5,War=6,Peace=7,Rumour=8;}
public partial class World {
 public List<NewsItem> news=new List<NewsItem>();
 public const int NewsKept=60;
 // The turn each leader last spoke unasked (index = civilisation), and the last turn anyone did.
 public List<int> voiceLast=new List<int>();public int voiceAny=-99;
 public const int VoiceGapPerLeader=12,VoiceGapAny=3;
 public sealed class NewsSnapshot{
  public readonly Dictionary<int,int> owner=new Dictionary<int,int>();public readonly Dictionary<int,string> name=new Dictionary<int,string>();
  public readonly Dictionary<int,int> cx=new Dictionary<int,int>(),cy=new Dictionary<int,int>();
  public readonly Dictionary<int,int> project=new Dictionary<int,int>();public readonly HashSet<long> wonders=new HashSet<long>();
  public readonly Dictionary<int,int> era=new Dictionary<int,int>();public readonly HashSet<long> wars=new HashSet<long>();
 }
 // A people whose doings make news: a home-world rival, or anyone you have met.
 bool NewsAbout(int o){return o>0&&o<civCount&&nations[o]!=null&&(Known(o)||!IsNativeNation(o));}
 public NewsSnapshot TakeNewsSnapshot(){
  var s=new NewsSnapshot();
  foreach(var c in cities){s.owner[c.id]=c.owner;s.name[c.id]=c.name;s.cx[c.id]=c.x;s.cy[c.id]=c.y;s.project[c.id]=c.buildingProject;foreach(int b in c.buildings)if(IsWonder(b))s.wonders.Add((long)c.id*1000+b);}
  for(int o=0;o<civCount;o++)if(o==0||NewsAbout(o))s.era[o]=Era(o);
  var who=Enumerable.Range(1,civCount-1).Where(NewsAbout).ToList();
  for(int i=0;i<who.Count;i++)for(int j=i+1;j<who.Count;j++)if(AtWar(who[i],who[j]))s.wars.Add(PairKey(who[i],who[j]));
  return s;
 }
 static long PairKey(int a,int b){return a<b?(long)a*100000+b:(long)b*100000+a;}
 void AddNews(int kind,int who,int x,int y,string text){
  if(news==null)news=new List<NewsItem>();news.Insert(0,new NewsItem{turn=turn,kind=kind,who=who,x=x,y=y,text=ConcealUnmet(text)});
  while(news.Count>NewsKept)news.RemoveAt(news.Count-1);}
 bool SeenAt(int x,int y){var t=At(x,y);return t!=null&&t.seen;}
 string Direction(int x,int y){var home=CapitalOf(0);return home==null?"":" to the "+CompassNames[Compass(home.x,home.y,x,y)];}
 public string AgeName(int era){return era>=0&&era<TechnologyCatalog.EraNames.Length?TechnologyCatalog.EraNames[era]:"a new age";}
 // What changed between the two pictures; also the leaders' remarks it gives rise to.
 public void NewsTurn(NewsSnapshot was){
  if(was==null)return;var now=TakeNewsSnapshot();var voices=new List<VoiceCandidate>();
  foreach(var c in cities){
   int before;bool existed=was.owner.TryGetValue(c.id,out before);
   if(!existed){
    if(c.owner==0){foreach(int o in NeighboursOf(c))voices.Add(new VoiceCandidate(o,5,VoiceOnYourCity(o,c)));continue;}
    if(!NewsAbout(c.owner))continue;
    if(Known(c.owner)||SeenAt(c.x,c.y))AddNews(NewsKinds.Founded,c.owner,c.x,c.y,NationName(c.owner)+" founded "+c.name+".");
    if(Known(c.owner)&&Agenda(c.owner)==4&&cities.Any(m=>m.owner==0&&Distance(m.x,m.y,c.x,c.y)<=8))voices.Add(new VoiceCandidate(c.owner,4,VoiceLandHunger(c.owner,c)));
    continue;}
   if(before!=c.owner&&before==0&&c.owner>0&&Known(c.owner))voices.Add(new VoiceCandidate(c.owner,6,VoiceTownTaken(c.owner,c.name)));
   if(before>0&&c.owner==0&&Known(before)&&Survives(before))voices.Add(new VoiceCandidate(before,6,VoiceTownLost(before,c.name)));
   if(before!=c.owner&&before!=0&&c.owner!=0&&(NewsAbout(before)||NewsAbout(c.owner))&&(Known(before)||Known(c.owner)||SeenAt(c.x,c.y)))
    AddNews(NewsKinds.Captured,c.owner,c.x,c.y,NationName(c.owner)+" took "+c.name+" from "+NationName(before)+".");
   // Wonders begun and finished.
   int had;was.project.TryGetValue(c.id,out had);
   if(c.owner!=0&&NewsAbout(c.owner)&&IsWonder(c.buildingProject)&&had!=c.buildingProject&&Known(c.owner)){
    AddNews(NewsKinds.WonderBegun,c.owner,c.x,c.y,NationName(c.owner)+" has begun the "+BuildNameFor(c.owner,c.buildingProject)+" in "+c.name+".");
    if(Agenda(c.owner)==3)voices.Add(new VoiceCandidate(c.owner,3,VoiceWonderRace(c.owner,c,c.buildingProject)));}
   foreach(int b in c.buildings){if(!IsWonder(b)||was.wonders.Contains((long)c.id*1000+b))continue;
    if(c.owner==0){var builder=Enumerable.Range(1,civCount-1).Where(o=>Known(o)&&nations[o]!=null).OrderByDescending(o=>Agenda(o)==3?1:0).ThenByDescending(o=>Attitude(o,0)==Attitudes.Friendly||Attitude(o,0)==Attitudes.Loyal?1:0).FirstOrDefault();
     if(builder>0)voices.Add(new VoiceCandidate(builder,3,VoiceYourWonder(builder,BuildNameFor(0,b))));continue;}
    if(!NewsAbout(c.owner))continue;
    if(Known(c.owner))AddNews(NewsKinds.WonderDone,c.owner,c.x,c.y,NationName(c.owner)+" has completed the "+BuildNameFor(c.owner,b)+" in "+c.name+".");
    else AddNews(NewsKinds.Rumour,-1,-1,-1,"Travellers tell of a great work raised by a people you have not met"+Direction(c.x,c.y)+": the "+BuildNameFor(c.owner,b)+".");}
  }
  // Cities gone from the map without changing hands.
  foreach(var kv in was.owner){if(cities.Any(c=>c.id==kv.Key))continue;int o=kv.Value;if(o==0||!NewsAbout(o))continue;int x=was.cx[kv.Key],y=was.cy[kv.Key];
   if(Known(o)||SeenAt(x,y))AddNews(NewsKinds.Fallen,o,x,y,was.name[kv.Key]+" of "+NationName(o)+" has fallen and is no more.");}
  // New ages.
  foreach(var kv in now.era){int o=kv.Key,before;if(o==0||!was.era.TryGetValue(o,out before)||kv.Value<=before||!Known(o))continue;var cap=CapitalOf(o);
   AddNews(NewsKinds.NewAge,o,cap!=null?cap.x:-1,cap!=null?cap.y:-1,NationName(o)+" has entered the "+AgeName(kv.Value)+".");
   if(kv.Value>Era(0))voices.Add(new VoiceCandidate(o,2,VoiceNewAge(o,kv.Value)));}
  // Wars and peace between other peoples.
  foreach(long k in now.wars){if(was.wars.Contains(k))continue;int a=(int)(k/100000),b=(int)(k%100000);if(!Known(a)&&!Known(b))continue;var at=CapitalOf(Known(a)?a:b);
   AddNews(NewsKinds.War,a,at!=null?at.x:-1,at!=null?at.y:-1,NationName(a)+" and "+NationName(b)+" are at war.");
   foreach(int o in new[]{a,b})if(Known(o)&&Agenda(o)==7)voices.Add(new VoiceCandidate(o,2,VoiceStrength(o,o==a?b:a)));}
  foreach(long k in was.wars){if(now.wars.Contains(k))continue;int a=(int)(k/100000),b=(int)(k%100000);if(a>=civCount||b>=civCount||!Known(a)&&!Known(b))continue;var at=CapitalOf(Known(a)?a:b);
   AddNews(NewsKinds.Peace,a,at!=null?at.x:-1,at!=null?at.y:-1,NationName(a)+" and "+NationName(b)+" have made peace.");}
  LeaderVoices(voices);
 }
 int Agenda(int o){var e=Civ(o);return e==null?-1:e.Agenda;}
 // Met peoples whose land lies within 5 tiles of the city.
 IEnumerable<int> NeighboursOf(City c){var seen=new HashSet<int>();foreach(var t in TilesAround(c.x,c.y,5))if(t.owner>0&&t.owner<civCount&&Known(t.owner)&&seen.Add(t.owner))yield return t.owner;}
 public bool NewsThisTurn(){return news!=null&&news.Count>0&&news[0].turn==turn;}
}
}
