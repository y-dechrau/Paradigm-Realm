using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Where each notice happened (owner order, 20 Dec 2026: "the notifications on the right hand side of the screen, if the user
// selects a note it should take the user to what the note is referencing on the map"). World.logAt runs beside World.log, one
// entry for each line: a tile (y*Width+x) or -1 when the notice is about no place. A notice gets its place, in this order, from
//  - the caller (NoteAt with a unit, or Note with a tile);
//  - the step being taken when it was written (every notice written inside Move belongs to the tile stepped onto);
//  - one of your own towns named in it ("Archer raised at Narenjan.").
// Notices in older saves, and notices about nothing on the map, have no place and open the Chronicle as before.
public partial class World {
 public List<int> logAt=new List<int>();
 [NonSerialized] public int noteHere=-1,logEpoch;
 void MatchLogAt(){if(logAt==null)logAt=new List<int>();while(logAt.Count<log.Count)logAt.Add(-1);if(logAt.Count>log.Count)logAt.RemoveRange(log.Count,logAt.Count-log.Count);}
 void LogInsert(string line,int cell){logEpoch++;MatchLogAt();log.Insert(0,line);logAt.Insert(0,cell>=0&&cell<tiles.Length?cell:-1);if(log.Count>150){log.RemoveAt(log.Count-1);logAt.RemoveAt(logAt.Count-1);}}
 public void Note(string s){Note(s,-1);}
 public void Note(string s,int cell){if(cell<0)cell=noteHere;if(cell<0)cell=TownNamedIn(s);LogInsert("Turn "+turn+": "+ConcealUnmet(s),cell);}
 public void NoteAt(Unit u,string s){Note(s,u!=null?u.y*Width+u.x:-1);}
 // The tile of the notice at this place in the log, or -1.
 public int LogPlace(int index){return logAt!=null&&index>=0&&index<logAt.Count&&index<log.Count?logAt[index]:-1;}
 // One of your own towns named in the text (the longest name, whole words only).
 int TownNamedIn(string s){
  if(string.IsNullOrEmpty(s))return -1;City best=null;
  foreach(var c in cities){if(c.owner!=0||string.IsNullOrEmpty(c.name)||best!=null&&c.name.Length<=best.name.Length)continue;int at=s.IndexOf(c.name,StringComparison.Ordinal);
   if(at<0)continue;int end=at+c.name.Length;if(at>0&&char.IsLetter(s[at-1])||end<s.Length&&char.IsLetter(s[end]))continue;best=c;}
  return best!=null?best.y*Width+best.x:-1;}
 // A land unit that has stepped aboard a ship goes to sleep there (Naval.cs).
 public bool Move(Unit u,int x,int y){/* asleep aboard: nothing moves it but its ship, until the ship offloads it (the rivals move their own passengers) */if(u!=null&&u.owner==0&&AsleepAboard(u))return false;int was=noteHere;var to=At(x,y);noteHere=to!=null?to.y*Width+to.x:-1;try{bool moved=MoveStep(u,x,y);if(moved&&!IsNaval(u.type)){var on=At(u.x,u.y);if(on!=null&&IsWater(on.terrain)){u.landing=false;if(u.owner==0){u.hasOrder=false;u.exploring=false;u.autoWork=false;u.roadOrder=false;u.connectOrder=false;u.connectGoal=-1;}}}return moved;}finally{noteHere=was;}}
}
}
