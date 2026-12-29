using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
public partial class RealmGame {
 // "What moves them" in the Court: the leader's mood and its cause, what they want, their failing, and what they remember of you
 // (LeaderMind.cs, 29 Dec 2026). Every line wraps to its own height, so nothing is cut.
 float DrawLeaderMind(int partner,float left,float y,float wide){
  if(!world.livingWorld||world.IsNativeNation(partner))return y;var n=world.nations[partner];string why,mood=world.LeaderMood(partner,out why);
  y+=4;CourtHeading(new Rect(left,y,wide,22),"What moves "+(string.IsNullOrEmpty(n.leader)?"them":n.leader));y+=28;
  var label=new GUIStyle(courtText){fontSize=14,alignment=TextAnchor.UpperLeft,wordWrap=true};var strong=new GUIStyle(label){normal={textColor=CourtGold}};
  var rows=new List<KeyValuePair<string,string>>{new KeyValuePair<string,string>("Mood",mood+(why==""?".":": "+world.ConcealUnmet(why)+".")),new KeyValuePair<string,string>("Wants",world.LeaderAim(partner)),new KeyValuePair<string,string>("Failing",world.LeaderFlaw(partner))};
  var told=world.MemoriesOf(partner,0).Take(4).ToList();for(int k=0;k<told.Count;k++)rows.Add(new KeyValuePair<string,string>(k==0?"Remembers":"",char.ToUpperInvariant(world.MemoryWords(told[k],false)[0])+world.MemoryWords(told[k],false).Substring(1)+"."));
  foreach(var row in rows){float h=label.CalcHeight(new GUIContent(row.Value),wide-92);GUI.Label(new Rect(left,y,88,Mathf.Max(20,h)),row.Key,strong);GUI.Label(new Rect(left+92,y,wide-92,h),row.Value,label);y+=Mathf.Max(20,h)+3;}
  return y+4;}
}
}
