using System;
using System.Linq;
namespace ParadigmRealm {
// The tutorial's lessons (owner request, 2 Dec 2026; Tutorial.cs): every lesson is there once, short enough for its panel, and the
// facts it states that the rules also hold are checked against them, so a rule change that makes a lesson wrong fails here.
public static class TutorialChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Tutorial: "+what);}
 static string Text(string id){for(int i=0;i<RealmGame.LessonCount;i++)if(RealmGame.LessonId(i)==id)return RealmGame.LessonBody(i);throw new Exception("Tutorial: no lesson "+id);}
 public static void Run(){
  int n=RealmGame.LessonCount;var ids=Enumerable.Range(0,n).Select(RealmGame.LessonId).ToList();
  Check(n==23&&ids.Distinct().Count()==n,"23 lessons, each once");
  Check(ids.IndexOf("look")==0&&ids.IndexOf("found")<ids.IndexOf("city")&&ids.IndexOf("city")<ids.IndexOf("build")&&ids.Last()=="victory","the lessons run from looking around, through the first city, to winning");
  Check(Enumerable.Range(0,n).All(i=>RealmGame.LessonBody(i).Length>80&&RealmGame.LessonBody(i).Length<=480),"every lesson says something and fits its panel (at most 480 characters)");
  Check(RealmGame.LessonWaits(ids.IndexOf("found"))&&RealmGame.LessonWaits(ids.IndexOf("turn"))&&!RealmGame.LessonWaits(ids.IndexOf("ages")),"action lessons wait for the action; reading lessons have Next");
  // What the lessons say, against the rules.
  Check(Text("found").Contains("Found, or B")&&!Enumerable.Range(0,n).Any(i=>RealmGame.LessonBody(i).Contains("or F.")),"a city is founded with Found or B (there is no F key)");
  Check(Text("ages").Contains("six great")&&Text("ages").Contains("four of the six")&&TechnologyCatalog.PerEra==6&&World.EraThreshold==4,"an age is complete with four of its six keystones");
  Check(new[]{"Road","Farm","Mine"}.All(j=>World.JobNames.Contains(j)),"the Worker jobs named exist");
  Check(Text("victory").Contains("Transcendence")&&Text("victory").Contains("faith")&&Text("victory").Contains("every rival capital")&&!Text("victory").Contains("pact"),"all three victories are named, and no pact wins");
  Check(Text("build").Contains("Military > Forces"),"soldiers are raised on Military > Forces, not in cities");
  // The guide character was removed (owner request, 12 Dec 2026): plain words, no name, no drunk voice.
  Check(!Enumerable.Range(0,n).Any(i=>RealmGame.LessonBody(i).Contains("Divus")||RealmGame.LessonBody(i).Contains("*hic*")||RealmGame.LessonBody(i).Contains("wine")),"no lesson speaks in the removed guide's voice");
  Check(Text("look").Contains("arrow keys")&&Text("look").Contains("screen's edge")&&!Text("move").Contains("arrow keys"),"the arrow keys and the screen's edge move the map; they no longer step a unit");
 }
}
}
