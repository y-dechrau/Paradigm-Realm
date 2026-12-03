using System;
using System.IO;
using UnityEngine;
namespace ParadigmRealm {
// The patron god on the simple Religion page (stage 1a, Gods.cs): its mood and any named grievance, the boon or wrath under way,
// what it values, what angers it and how to mend it, and the offering when one is possible. Only in the private test build.
public partial class RealmGame {
 // The private test build: started with -gods. New games then have gods, and the hand-played test position is written once as
 // a named save ("Gods test - Harvest Mother") so it appears under Load.
 public static readonly bool GodsTest=Array.IndexOf(Environment.GetCommandLineArgs(),"-gods")>=0;
 void PrepareGodsTest(){if(!GodsTest)return;try{string path=Path.Combine(Application.persistentDataPath,"earth-named-Gods test - Harvest Mother.json");if(!File.Exists(path))File.WriteAllText(path,JsonUtility.ToJson(World.GodsScenario()));}catch(Exception){}}
 public const float GodBandHeight=126;
 void DrawGodBand(Rect r){
  Fill(r,new Color(.03f,.05f,.1f,.92f));Fill(new Rect(r.x,r.y,3,r.height),CourtGold);
  float x=r.x+12,w=r.width-20;
  WayLabel(new Rect(x,r.y+4,w,36),world.GodLine(0),courtText,14,11);
  WayLabel(new Rect(x,r.y+40,w,54),world.GodNeeds(0),courtItalic,13,10);
  if(GodRules.Mood(world.GodOf(0).favour)<=1){string why=world.OfferingReason(0);
   if(WayButton(new Rect(x,r.y+96,300,26),world.OfferingLabel(0),false,why)){if(world.MakeOffering(0))status="Offering made to "+world.GodName(0)+".";}
   if(why!="")WayLabel(new Rect(x+310,r.y+98,w-310,22),why,courtItalic,13,10);}
  else WayLabel(new Rect(x,r.y+98,w,22),"Offerings only make amends; a blessing has to be earned with deeds.",courtItalic,13,10);}
}
}
