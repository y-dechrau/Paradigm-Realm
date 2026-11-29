using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Rival voices (see WorldNews.cs): a met leader speaks up on the call panel when something touches them or their ambition. The
// tone follows how they regard you (warm, cool or hostile, from Attitude) and what they announce follows their agenda: the
// Builder of Wonders races for wonders, the Hungry for Land settles near you and says so, Respects Only Strength crows over a war.
// At most one remark a turn, none within VoiceGapAny turns of the last, and a leader waits VoiceGapPerLeader turns before
// speaking unasked again; the most personal remark wins (priority). Remarks are only words: no rule reads them.
public sealed class VoiceCandidate{public int from,priority;public string text;public VoiceCandidate(int from,int priority,string text){this.from=from;this.priority=priority;this.text=text;}}
public partial class World {
 const int ToneWarm=0,ToneCool=1,ToneHostile=2;
 int Tone(int o){int a=Attitude(o,0);return a==Attitudes.Cordial||a==Attitudes.Friendly||a==Attitudes.Loyal?ToneWarm:a==Attitudes.Hostile||a==Attitudes.Unfriendly||a==Attitudes.Rival||a==Attitudes.Domineering||a==Attitudes.AtWar?ToneHostile:ToneCool;}
 // One of the lines for this tone, chosen by turn and speaker so it varies but replays the same.
 string Pick(int o,params string[] lines){return lines[(int)((uint)(turn*31+o*7)%(uint)lines.Length)];}
 static string Says(string words){return "says: “"+words+"”";}
 public bool VoiceReady(int o){if(voiceLast==null)voiceLast=new List<int>();while(voiceLast.Count<civCount)voiceLast.Add(-99);return turn-voiceLast[o]>=VoiceGapPerLeader;}
 void LeaderVoices(List<VoiceCandidate> candidates){
  if(candidates.Count==0||turn-voiceAny<VoiceGapAny)return;
  var pick=candidates.Where(v=>v.from>0&&v.from<civCount&&Known(v.from)&&!string.IsNullOrEmpty(v.text)&&VoiceReady(v.from)&&(rivalCalls==null||!rivalCalls.Any(c=>c.from==v.from)))
   .OrderByDescending(v=>v.priority).ThenBy(v=>v.from).FirstOrDefault();
  if(pick==null)return;voiceLast[pick.from]=turn;voiceAny=turn;AddRivalCall(pick.from,0,ConcealUnmet(pick.text));
 }
 // You founded a city near their land.
 string VoiceOnYourCity(int o,City c){switch(Tone(o)){
  case ToneWarm:return Says(Pick(o,"A new neighbour at "+c.name+"! May our roads meet and our markets fill.","We see your people have settled "+c.name+". Good neighbours make long peace."));
  case ToneHostile:return Says(Pick(o,c.name+" sits too close to our land. Remember whose valleys those are.","You plant "+c.name+" on our doorstep? Bold. We will remember it."));
  default:return Says(Pick(o,c.name+", so near our borders. We will be watching how your people behave.","So you have founded "+c.name+". Keep to your side of the hills."));}}
 // A land-hungry rival founds a city near yours.
 string VoiceLandHunger(int o,City c){switch(Tone(o)){
  case ToneWarm:return Says("Our people have settled "+c.name+". There is land enough for both of us, friend, for now.");
  case ToneHostile:return Says(Pick(o,c.name+" is ours now. Our people settle where they please, and they please to settle here.","Every valley we fill is one you will not. "+c.name+" is only the beginning."));
  default:return Says("Our people have founded "+c.name+". The land does not wait for the slow.");}}
 // A Builder of Wonders begins one.
 string VoiceWonderRace(int o,City c,int b){string w=BuildNameFor(o,b);switch(Tone(o)){
  case ToneWarm:return Says("We have begun the "+w+" at "+c.name+". Come and see it when it stands.");
  case ToneHostile:return Says(Pick(o,"The "+w+" rises at "+c.name+". Try to match it, if you can.","Let the world watch "+c.name+": the "+w+" will be ours."));
  default:return Says("Our masons have begun the "+w+" at "+c.name+". We mean to finish it first.");}}
 // You completed a wonder.
 string VoiceYourWonder(int o,string w){bool builder=Agenda(o)==3;switch(Tone(o)){
  case ToneWarm:return Says(builder?"The "+w+"! I confess some envy, but it is a fine thing you have made.":"Word of your "+w+" has reached us. Our people speak of nothing else.");
  case ToneHostile:return Says(builder?"Your "+w+" will crumble long before ours.":"A "+w+"? Stone does not make a people great.");
  default:return Says(builder?"So you finished the "+w+" first. It will not happen again.":"We have heard of your "+w+". Impressive, for a young people.");}}
 // A rival enters a new age before you.
 string VoiceNewAge(int o,int era){string age=AgeName(era);switch(Tone(o)){
  case ToneWarm:return Says("Our scholars have opened the "+age+". If your people wish to learn, our doors are open.");
  case ToneHostile:return Says(Pick(o,"We have entered the "+age+". Yours, I hear, are still counting on their fingers.","The "+age+" belongs to us. Try to keep up."));
  default:return Says("Our people have entered the "+age+". The world is changing; do try to keep pace.");}}
 // A leader who respects only strength goes to war with someone else.
 string VoiceStrength(int o,int foe){switch(Tone(o)){
  case ToneWarm:return Says("We march on "+NationName(foe)+". Stay out of it, friend, and you have nothing to fear.");
  case ToneHostile:return Says("Watch what becomes of "+NationName(foe)+", and think on it.");
  default:return Says("We are at war with "+NationName(foe)+". The weak will learn their place.");}}
}
}
