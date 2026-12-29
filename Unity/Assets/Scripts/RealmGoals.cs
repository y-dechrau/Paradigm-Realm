using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// What the player is working towards (owner, 29 Dec 2026: "the game doesnt feel like the player is driven by something"). A story in
// chapters, three plain goals to each, told from the premise: the first chapter is the same for everyone; then the player says what
// their people are for (a calling: to rebuild, to remember or to unite) and four more chapters follow from the answer. One goal is
// always in view under the research card with a button that shows where it is; a goal reached pays once, a chapter ends with a short
// page. Nothing is taken away by leaving goals alone, and the ways of winning are what they were. What is already done when a
// chapter opens counts at once. Only the player has goals; rivals have motives of their own (LeaderMind.cs). Off in rule checks and
// probes until StartGoals is called. Designed with ChatGPT.
public class RealmGoal {
 public int Id,Calling,Chapter;public string Text,How,Screen;public Func<World,int> Have,Need;public Func<World,Tile> Where;
}
public static class GoalBook {
 public const int Shared=0,Rebuild=1,Remember=2,Unite=3,Last=5;
 public static readonly string[] Callings={"","Rebuild","Remember","Unite"};
 public static readonly string[] CallingWords={"",
  "They built towers above the clouds. We will build again, and this time it will stand.",
  "They knew everything, and it is all still lying there. Somebody has to go in and read it.",
  "They died in a world of strangers. We will make one people of the many, by friendship or by force."};
 // Chapter names, by calling and chapter (2 to 5); the first is shared.
 public const string FirstChapter="The first fires";
 static readonly string[][] Names={null,
  new[]{"Roofs and fields","The old roads","Stone upon stone","As high as they did"},
  new[]{"Where nobody goes","What the signs say","The truth of it","Never lost again"},
  new[]{"Other fires","A promise kept","Two hands, one work","One people of many"}};
 public static string ChapterName(int calling,int chapter){return chapter<=1||calling<1||calling>3?FirstChapter:Names[calling][Math.Min(chapter,Last)-2];}
 // The page that closes a chapter: what happened, in the people's own terms.
 public const string FirstEnd="There is smoke over the roofs in the morning now, and children who have never slept anywhere else. Your people have walked in among the works of the old world and come out again. At night, by the fire, they have begun to ask each other a new question: not where shall we go, but what are we for?";
 static readonly string[][] Ends={null,
  new[]{"Three towns, and grain in the store for a bad year. An old woman walked from the first to the last of them this spring just to see whether it was true. She says the roofs are crooked. She says it again, very pleased.",
   "The road runs from door to door, and nobody living can remember it being mud. In places your road lies beside theirs. Yours is narrower, and rougher, and people are on it.",
   "Strangers stop at the top of the last hill to look. Nobody has seen so many lights in one place, not in any story. The masons have started putting their names on the undersides of the stones.",
   "It is finished. It does not reach as high as theirs did; you have stood at the foot of theirs and you know. But theirs is empty, and in yours somebody is lighting the lamps. Your people no longer say the old people and us. They say the builders, and mean both."},
  new[]{"They came back from the silent places with cold hands and full pockets, and one of them began to scratch the shapes she had seen into wet clay so as not to forget them. Now there is a house for the clay. It is the first room your people have ever built for something that cannot be eaten.",
   "They went down. The stories said nobody returns, and all of them returned, talking over one another. There was no monster at the bottom. There was a room, and a chair, and a great many things with words on them.",
   "So that is what they were: not giants, not spirits. People, who were cold and bored and in love and late for things. It is a stranger thought than giants. Your scholars have stopped lowering their voices when they speak of them.",
   "Every town keeps a copy now, and every copy is read aloud once a year, so that no single fire and no single silence can take it all again. The old world put everything it knew in one place and let the place do the remembering. Yours will not."},
  new[]{"There are others. You had begun to think there might not be. They hold their food differently and laugh in the wrong places, and they had begun to think so too.",
   "One people, at least, now knows what your word is worth. It is told in both towns, and each tells it with their own side a little braver.",
   "There are children in the market who shout in two tongues at once and do not notice. Their grandmothers do, and pretend not to mind.",
   "It cannot be said on which day it happened. There were many fires on the hills and each was afraid of the next, and then there were many fires on the hills. The old world had a word for everyone alive. Your people have needed one, and have made it."}};
 public static string End(int calling,int chapter){return chapter<=1?FirstEnd:Ends[calling][Math.Min(chapter,Last)-2];}
 static RealmGoal G(int id,int calling,int chapter,string text,string how,Func<World,int> have,int need,string screen,Func<World,Tile> where){return new RealmGoal{Id=id,Calling=calling,Chapter=chapter,Text=text,How=how,Have=have,Need=w=>need,Screen=screen,Where=where};}
 static RealmGoal V(RealmGoal g,Func<World,int> need){g.Need=need;return g;}
 static Func<World,int> Yes(Func<World,bool> test){return w=>test(w)?1:0;}
 static Func<World,int> Raised(int building){return Yes(w=>w.GoalBuilt(building)>0);}
 public static readonly List<RealmGoal> All=new List<RealmGoal>{
  G(1,0,1,"Found your first town","Select the Settler and choose Found city.",w=>w.GoalTowns(),1,"",w=>w.GoalSettler()),
  V(G(2,0,1,"Search a ruin of the old world","Walk a unit onto a ruin. If you have seen none yet, send the Scout to look.",w=>w.goalSearched,1,"",w=>w.GoalRuin(false)),w=>w.GoalRuinsLeft(false,1)),
  G(3,0,1,"Let a town grow to 3 people","A town grows when it has more food than it eats: farms, herds and fresh water help.",w=>w.GoalLargest(),3,"",w=>w.GoalTown(false)),
  G(10,1,2,"Hold three towns","Train a Settler in a town, then walk it to good land.",w=>w.GoalTowns(),3,"",w=>w.GoalSettler()??w.GoalTown(true)),
  G(11,1,2,"Work the land in six places","Workers lay farms and dig mines on tiles your towns own.",w=>w.GoalWorked(),6,"",w=>w.GoalWorker()),
  G(12,1,2,"Raise a Granary","Any town can build it once Agriculture is known.",Raised(7),1,"Cities",w=>w.GoalTown(true)),
  G(13,1,3,"Join two towns by road","Give a Worker the order Connect city, and it finds the way itself.",w=>w.GoalJoined(),1,"",w=>w.GoalWorker()),
  G(14,1,3,"Reach the Classical Age","Learn enough of the Dawn Age's technologies.",Yes(w=>w.Era(0)>=1),1,"Research",null),
  G(15,1,3,"Raise a Workshop","It makes everything after it quicker to build.",Raised(30),1,"Cities",w=>w.GoalTown(true)),
  G(16,1,4,"Let a town grow to 8 people","Fresh water, farms and content people make a great town.",w=>w.GoalLargest(),8,"",w=>w.GoalTown(false)),
  G(17,1,4,"Raise an Aqueduct","It brings water, and so people, to a town.",Raised(37),1,"Cities",w=>w.GoalTown(false)),
  G(18,1,4,"Hold five towns","Settle new land, or take what others hold.",w=>w.GoalTowns(),5,"",w=>w.GoalSettler()??w.GoalTown(true)),
  G(19,1,5,"Finish a wonder","Choose one in your busiest town. Others may be building it too.",w=>w.GoalWonders(),1,"Cities",w=>w.GoalTown(true)),
  G(20,1,5,"Raise a University","Education opens it.",Raised(38),1,"Cities",w=>w.GoalTown(false)),
  G(21,1,5,"Reach the Industrial Age","Learn enough of the Medieval Age's technologies.",Yes(w=>w.Era(0)>=3),1,"Research",null),
  V(G(30,2,2,"Search a second ruin","Each kind of place holds something different.",w=>w.goalSearched,2,"",w=>w.GoalRuin(false)),w=>w.GoalRuinsLeft(false,2)),
  G(31,2,2,"Learn Writing","What is written down is not lost when somebody dies.",Yes(w=>w.HasTech(0,"writing")),1,"Research",null),
  G(32,2,2,"Raise a Library","Writing opens it.",Raised(8),1,"Cities",w=>w.GoalTown(false)),
  G(33,2,3,"Learn what opens a ruin's depths","Click a ruin you know: its card names the technology your people need.",Yes(w=>w.GoalBrave()),1,"Research",w=>w.GoalRuin(true)),
  V(G(34,2,3,"Go down into the depths","Send a unit into a ruin whose depths your people no longer fear.",w=>w.goalDepths,1,"",w=>w.GoalRuin(true)),w=>w.GoalRuinsLeft(true,1)),
  V(G(35,2,3,"Search more ruins","Look farther: across the hills, and along the coast.",w=>w.goalSearched,4,"",w=>w.GoalRuin(false)),w=>w.GoalRuinsLeft(false,4)),
  V(G(36,2,4,"Go down into more depths","Every depth asks for a technology of its own.",w=>w.goalDepths,3,"",w=>w.GoalRuin(true)),w=>w.GoalRuinsLeft(true,3)),
  G(37,2,4,"Raise a University","Education opens it.",Raised(38),1,"Cities",w=>w.GoalTown(false)),
  G(38,2,4,"Reach the Medieval Age","Learn enough of the Classical Age's technologies.",Yes(w=>w.Era(0)>=2),1,"Research",null),
  G(39,2,5,"Raise a Library in four towns","So that no single fire can take it all again.",w=>w.GoalBuilt(8),4,"Cities",w=>w.GoalTown(true)),
  G(40,2,5,"Finish a wonder","Choose one in your busiest town. Others may be building it too.",w=>w.GoalWonders(),1,"Cities",w=>w.GoalTown(true)),
  G(41,2,5,"Reach the Industrial Age","Learn enough of the Medieval Age's technologies.",Yes(w=>w.Era(0)>=3),1,"Research",null),
  V(G(50,3,2,"Meet two other peoples","Send Scouts beyond your borders, and boats along the coast.",w=>w.GoalMet(),2,"",w=>w.GoalScout()),w=>Math.Max(1,Math.Min(2,w.GoalLiving()))),
  G(51,3,2,"Win one people over","Be liked by them (+15 or better), or hold a town that was theirs.",w=>w.GoalWon(15),1,"Diplomacy",null),
  G(52,3,2,"Hold three towns","Train a Settler in a town, then walk it to good land.",w=>w.GoalTowns(),3,"",w=>w.GoalSettler()??w.GoalTown(true)),
  G(53,3,3,"Bind one people to you","Agree not to attack each other, or hold a town that was theirs.",w=>w.GoalBound(),1,"Diplomacy",null),
  G(54,3,3,"Raise a Market","Currency opens it. People who trade have a reason to talk.",Raised(31),1,"Cities",w=>w.GoalTown(false)),
  G(55,3,3,"Reach the Classical Age","Learn enough of the Dawn Age's technologies.",Yes(w=>w.Era(0)>=1),1,"Research",null),
  V(G(56,3,4,"Bind two peoples to you","By agreement, or by taking a town of theirs.",w=>w.GoalBound(),2,"Diplomacy",null),w=>Math.Max(1,Math.Min(2,w.GoalLiving()))),
  G(57,3,4,"Set up a trade route with another people","Send a Caravan to a town of theirs.",w=>w.GoalTrade(),1,"",w=>w.GoalTown(false)),
  G(58,3,4,"Hold five towns","Settle new land, or take what others hold.",w=>w.GoalTowns(),5,"",w=>w.GoalSettler()??w.GoalTown(true)),
  V(G(59,3,5,"Bind most of the living peoples to you","By agreement, or by taking a town of theirs.",w=>w.GoalBound(),3,"Diplomacy",null),w=>Math.Max(1,w.GoalLiving()/2+1)),
  G(60,3,5,"Finish a wonder","Something every people will come to see.",w=>w.GoalWonders(),1,"Cities",w=>w.GoalTown(true)),
  G(61,3,5,"Be at war with nobody","Make peace, or finish what was begun.",Yes(w=>w.GoalAtPeace()),1,"Diplomacy",null)};
 public static RealmGoal Of(int id){return All.Find(g=>g.Id==id);}
}
public partial class World {
 // goalsOn: the player of this game has goals. goalPage: 0 none, otherwise the chapter just closed whose page is still to be read.
 public bool goalsOn;public int goalCalling,goalChapter=1,goalPage,goalSearched,goalDepths,goalPaid;public List<int> goalsDone=new List<int>();
 public bool GoalsFinished{get{return goalChapter>GoalBook.Last;}}
 public bool GoalsWaiting{get{return goalsOn&&goalChapter==2&&goalCalling==0;}}
 // A new game; or an older save, whose past deeds are counted without pay so that nobody is told to found a first town in Year 900.
 public void StartGoals(bool older){if(goalsOn||FantasyLand)return;goalsOn=true;goalChapter=1;if(!older)return;
  if(tiles.Any(t=>t.realm==0&&t.seen&&t.oldDepths))goalSearched=1;if(turn>30)foreach(int id in new[]{1,2,3})if(id!=1||GoalTowns()>0)goalsDone.Add(id);
  if(goalsDone.Count==3){goalChapter=2;goalPage=1;}}
 public List<RealmGoal> GoalsNow(){if(!goalsOn||GoalsFinished||GoalsWaiting)return new List<RealmGoal>();return GoalBook.All.Where(g=>g.Chapter==goalChapter&&(goalChapter==1||g.Calling==goalCalling)).ToList();}
 public bool GoalDone(int id){return goalsDone.Contains(id);}
 public RealmGoal NextGoal(){return GoalsNow().Find(g=>!GoalDone(g.Id));}
 public bool ChooseCalling(int calling){if(!GoalsWaiting||calling<1||calling>3)return false;goalCalling=calling;goalPage=0;Note("Your people have chosen what they are for: to "+GoalBook.Callings[calling].ToLower()+".");return true;}
 public void CloseGoalPage(){if(!GoalsWaiting)goalPage=0;}
 public int GoalPay(int chapter){return 10+10*Math.Min(chapter,GoalBook.Last);}
 // Looks at the goals of the open chapter: pays for each newly reached and, with the third, closes the chapter.
 public bool CheckGoals(){
  if(!goalsOn||goalPage>0||result!=""||turn<1)return false;var now=GoalsNow();if(now.Count==0)return false;bool any=false;
  foreach(var g in now){if(GoalDone(g.Id)||g.Have(this)<g.Need(this))continue;goalsDone.Add(g.Id);any=true;int pay=GoalPay(goalChapter);gold+=pay;nations[0].gold=gold;goalPaid+=pay;Note("Goal reached: "+g.Text.ToLower()+". Your people bring gifts worth "+pay+" gold.");}
  if(now.All(g=>GoalDone(g.Id))){
   goalPage=goalChapter;string name=GoalBook.ChapterName(goalCalling,goalChapter);goalChapter++;
   if(nations[0].research>=0){int gain=Math.Max(5,ResearchCost(nations[0].research,0)/4);FindResearch(0,gain);Note("The chapter "+name+" is complete: +"+gain+" towards "+TechNames[nations[0].research]+".");}else Note("The chapter "+name+" is complete.");}
  return any;}
 bool GoalsValid(){if(goalsDone==null)goalsDone=new List<int>();if(!goalsOn&&goalChapter<1)goalChapter=1;/* a save from before the goals */return goalCalling>=0&&goalCalling<=3&&goalChapter>=1&&goalChapter<=GoalBook.Last+1&&goalPage>=0&&goalPage<=GoalBook.Last&&(goalChapter<=2||goalCalling>0)&&goalSearched>=0&&goalDepths>=0&&goalsDone.All(id=>GoalBook.Of(id)!=null);}
 // What the goals count. All of it is the player's own.
 IEnumerable<City> GoalCities(){return cities.Where(c=>c.owner==0);}
 internal int GoalTowns(){return GoalCities().Count();}
 internal int GoalLargest(){return GoalCities().Select(c=>c.pop).DefaultIfEmpty(0).Max();}
 internal int GoalBuilt(int b){return GoalCities().Count(c=>HasBuilding(c,b));}
 internal int GoalWonders(){return World.BuildingIds.Where(IsWonder).Count(b=>GoalBuilt(b)>0);}
 internal int GoalWorked(){return tiles.Count(t=>t.owner==0&&(t.farm||t.mine));}
 internal int GoalJoined(){return Math.Max(0,GoalCities().Count(c=>Connected(c))-1);}
 internal int GoalMet(){return Enumerable.Range(1,Math.Max(0,civCount-1)).Count(o=>Known(o));}
 internal int GoalLiving(){return Enumerable.Range(1,Math.Max(0,civCount-1)).Count(o=>!IsNativeNation(o)&&cities.Any(c=>c.owner==o));}
 internal bool GoalTook(int o){return MemoriesOf(o,0).Any(m=>m.kind==MemoryKinds.TookTown&&CityById(m.city)!=null&&CityById(m.city).owner==0)&&!AtWar(0,o);}
 // A goal never asks for more ruins than the rivals have left: what is done, and what can still be done.
 internal int GoalRuinsLeft(bool depths,int want){return Math.Min(want,(depths?goalDepths:goalSearched)+tiles.Count(t=>t.realm==0&&t.ruin&&t.oldSite>0&&(depths||!t.oldDepths)));}
 // What a calling gives for good (29 Dec 2026): from the day it is chosen, and more with every chapter closed.
 public int CallingLevel{get{return goalsOn&&goalCalling>0?Clamp(goalChapter-1,1,GoalBook.Last):0;}}
 internal int CallingYield(City c,int stat){if(c.owner!=0||CallingLevel==0||!(goalCalling==1&&stat==1||goalCalling==2&&stat==2)||CapitalOf(0)!=c)return 0;return 1+CallingLevel;}
 internal int CallingOpinion(int of){return of==0&&goalCalling==3?4*CallingLevel:0;}
 public static string CallingGift(int calling,int level){return calling==1?"Your capital makes +"+(1+level)+" shields a turn":calling==2?"Your capital makes +"+(1+level)+" science a turn":"Every other people thinks better of you: +"+4*level;}
 internal int GoalWon(int mark){return Enumerable.Range(1,Math.Max(0,civCount-1)).Count(o=>Known(o)&&(!AtWar(0,o)&&Opinion(o,0)>=mark||GoalTook(o)));}
 internal int GoalBound(){return Enumerable.Range(1,Math.Max(0,civCount-1)).Count(o=>Known(o)&&(Friends(0,o)||GoalTook(o)));}
 internal int GoalTrade(){return tradeRoutes==null?0:tradeRoutes.Count(r=>r.originOwner!=r.destinationOwner&&(r.originOwner==0||r.destinationOwner==0)&&RouteActive(r));}
 internal bool GoalAtPeace(){return !Enumerable.Range(1,Math.Max(0,civCount-1)).Any(o=>AtWar(0,o)&&HasPeople(o));}
 // Where to look.
 internal Tile GoalSettler(){var u=units.Find(a=>a.owner==0&&a.type==0);return u==null?null:At(u.x,u.y);}
 internal Tile GoalWorker(){var u=units.Where(a=>a.owner==0&&a.type==1).OrderBy(a=>a.job>0||a.hasOrder?1:0).FirstOrDefault();return u==null?GoalTown(true):At(u.x,u.y);}
 internal Tile GoalScout(){var u=units.Where(a=>a.owner==0).OrderBy(a=>a.type==3?0:Power[a.type]>0?1:2).FirstOrDefault();return u==null?null:At(u.x,u.y);}
 internal Tile GoalTown(bool busiest){var c=GoalCities().OrderByDescending(a=>busiest?a.production*0+Yield(a)[1]:a.pop).FirstOrDefault();return c==null?null:At(c.x,c.y);}
 bool GoalDeep(Tile t){return t.oldDepths&&HasTech(0,OldWorld.DepthTech(t.oldSite))||t.ruin&&!t.oldDepths&&t.oldSite>0&&HasTech(0,OldWorld.DepthTech(t.oldSite));}
 // The nearest ruin the player has seen that still has something in it for them; the depths a people fears are not shown for a
 // search, and for the depths those it may enter come first.
 internal Tile GoalRuin(bool depths){var home=GoalTown(false)??GoalScout();if(home==null)return null;
  return tiles.Where(t=>t.seen&&t.realm==0&&t.ruin&&t.oldSite>0&&(depths||!t.oldDepths||GoalDeep(t))).OrderBy(t=>depths&&!GoalDeep(t)?1:0).ThenBy(t=>Distance(t.x,t.y,home.x,home.y)).FirstOrDefault();}
 internal bool GoalBrave(){return goalDepths>0||!tiles.Any(t=>t.realm==0&&t.ruin&&t.oldSite>0)||tiles.Any(t=>t.seen&&t.realm==0&&GoalDeep(t));}
}
}
