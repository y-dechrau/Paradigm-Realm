using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Realms > Landmarks and gateways (owner order, 20 Dec 2026: "in the realms tab - there should be the information known about
// various gates depending on the gate/world type. the user and AI if they have the gate within their borders they should be
// able to make changes and orders to the gate from the realms UI"). One entry for each strange place your people have found,
// telling exactly as much as they know (the rule of 6 Dec: nothing calls a place a gateway, or names the world beyond, before
// it is explained):
//  - a rumour: the travellers' tale, nothing on the map;
//  - an unexplained landmark: its picture, where it stands, whose land, what was seen there, how far its study has come;
//  - its seal read: the world beyond and what kind of world it is, the kind of seal, its state and timetable, the danger, what
//    opening it needs and what fails beyond it;
//  - open: who can pass, how much it carries, your colonies beyond it, what is confirmed about the far side.
// A place inside your borders also has Orders (GateOrders.cs); each order that cannot be given says why beside its button.
public partial class RealmGame {
 int realmsTab;
 void DrawRealmsTabs(){
  if(world==null||!world.HasRealms){realmsTab=0;return;}
  for(int k=0;k<2;k++){var r=new Rect(250+k*250,117,k==0?240:330,32);if(realmsTab==k)Fill(new Rect(r.x-2,r.y-2,r.width+4,r.height+4),UiAccent);if(GUI.Button(r,k==0?"World map":"Landmarks and gateways",button)){realmsTab=k;detailsScroll=Vector2.zero;GUIUtility.ExitGUI();}}
 }
 string GateWhere(Tile g){
  var near=world.cities.Where(c=>c.owner==0&&world.At(c.x,c.y).realm==g.realm).OrderBy(c=>world.Distance(c.x,c.y,g.x,g.y)).FirstOrDefault();
  string land=g.owner==0?"inside your borders":g.owner>0&&g.owner<world.civCount?"in the land of "+world.NationName(g.owner):"on unclaimed land";
  return (near!=null?world.Distance(near.x,near.y,g.x,g.y)==1?"beside "+near.name+", ":world.Distance(near.x,near.y,g.x,g.y)+" tiles from "+near.name+", ":"")+land+".";}
 void GateOrderButton(string label,string reason,System.Action act,float width=300){
  GUILayout.BeginHorizontal();if(Small(label,width,reason=="")){act();GUIUtility.ExitGUI();}if(reason!="")GUILayout.Label(reason,new GUIStyle(small){wordWrap=true,normal={textColor=new Color(1f,.72f,.55f)}},GUILayout.Width(600));GUILayout.EndHorizontal();}
 void DrawRealmGateways()
 {
  var wrap=new GUIStyle(body){wordWrap=true};var note=new GUIStyle(small){wordWrap=true};
  var hints=world.OpenHints();if(hints.Count>0){GUILayout.Label("Rumours",heading);foreach(var h in hints)GUILayout.Label(world.HintText(h),wrap,GUILayout.Width(1100));GUILayout.Space(10);}
  var gates=world.HomeGates().Where(g=>world.gatesFound!=null&&world.gatesFound.Contains(g.y*world.Width+g.x)).OrderBy(g=>world.GateInBorders(0,g)?0:1).ThenByDescending(g=>world.GateKnowledge(0,g)).ToList();
  if(gates.Count==0){GUILayout.Label(hints.Count>0?"Your people have found none of these places yet.":"Your people have found no strange place yet. They are found by exploring, like anything else on the map.",wrap,GUILayout.Width(1100));return;}
  foreach(var g in gates)
  {
   int know=world.GateKnowledge(0,g),realm=world.GateRealm(g),cond=world.ConditionOf(g);bool mine=world.GateInBorders(0,g),open=world.GateOpen(g),steady=world.GateSteady(g);var study=world.StudyOf(0,g);var end=world.GateEndInBorders(0,g);
   GUILayout.BeginHorizontal();
   var art=GatePanelArt(g,open);GUILayout.Box(art!=null?new GUIContent(art):new GUIContent(""),GUILayout.Width(132),GUILayout.Height(132));
   GUILayout.BeginVertical(GUILayout.Width(950));
   GUILayout.BeginHorizontal();GUILayout.Label("The "+world.LandmarkName(g)+(know>=2?" — gateway to the "+World.RealmNames[realm]:" — unexplained"),heading,GUILayout.Width(740));if(Small("Show on map",150))ShowOnMap(g.x,g.y);GUILayout.EndHorizontal();
   GUILayout.Label("Stands "+GateWhere(g),note,GUILayout.Width(930));
   if(know==1)
   {
    GUILayout.Label(world.LandmarkDiscovery(g),wrap,GUILayout.Width(930));
    GUILayout.Label("Nobody of yours knows what it is. "+(study!=null&&study.turns>0?"Its study has come "+study.turns+" of "+GateApproach.StudyTurns+" turns. ":"")+"A Scout, Medic or Priest who stays on it for "+GateApproach.StudyTurns+" turns can find out, or a town within "+DimensionSettings.InvestigateRange+" tiles can investigate it.",note,GUILayout.Width(930));
   }
   else
   {
    if(realm>0&&realm<World.RealmTexts.Length)GUILayout.Label(World.RealmTexts[realm],wrap,GUILayout.Width(930));
    GUILayout.Label((steady?"Open for good.":open?"Open now. "+world.GateSchedule(g):GateCondition.Names[cond]+". "+world.GateSchedule(g))+"   Seal: "+World.GateStyleNames[world.GateStyle(g)]+".   Danger beyond: "+world.DangerText(g,0)+".",note,GUILayout.Width(930));
    if(study!=null&&study.known)GUILayout.Label("Seal read"+(study.method>0||study.turns>0?" by "+GateMethod.Names[study.method].ToLower():"")+".   Carries "+world.GateCapacityFor(0,g)+" loads a turn for you."+(open?(world.GateUsable(0,g)?"   Your people can pass.":"   Shut to you: "+world.GateBlock(0,g)):""),note,GUILayout.Width(930));
    else if(open)GUILayout.Label(world.GateUsable(0,g)?"Your people can pass. Its seal was never read by yours, so what lies beyond is known only by going.":"Shut to you: "+world.GateBlock(0,g),note,GUILayout.Width(930));
    if(!steady&&study!=null&&study.known){string need=world.ApproachReason(0,g,GateApproach.Stabilise);GUILayout.Label(study.approach!=GateApproach.None?GateApproach.Names[study.approach]+" is under way.":"To open it for good: "+(need==""?world.GateOutlook(0,g,GateApproach.Stabilise):need),note,GUILayout.Width(930));}
    if(open){int through=world.ColoniesOf(0).Count(c=>c.gate>=0&&world.StateOf(g)!=null&&world.StateOf(g).pair==c.gate);if(through>0)GUILayout.Label("Your colonies beyond it: "+through+".",note,GUILayout.Width(930));}
    if(study!=null&&study.known||open)foreach(string l in world.CompatibilityReport(0,g))GUILayout.Label(l,note,GUILayout.Width(930));
   }
   // ---- orders ----
   if(mine)
   {
    GUILayout.Space(4);GUILayout.Label("Orders (it stands in your land)",new GUIStyle(body){fontStyle=FontStyle.Bold});
    if(know==1)
    {
     string who=world.InvestigatorName(0,g);GateOrderButton(who!=""?"Send "+who+" to study it":"Send someone to study it",world.SendInvestigatorReason(0,g),()=>{var res=world.SendInvestigator(0,g);status=res==""?"On the way to the "+world.LandmarkName(g)+".":res;});
     var town=world.GateWorkCity(0,g,World.InvestigateProject);GateOrderButton(town!=null?"Have "+town.name+" investigate it":"Have a town investigate it",world.GateWorkReason(0,g,World.InvestigateProject),()=>{var res=world.OrderGateWork(0,g,World.InvestigateProject);status=res==""?"The investigation begins.":res;});
    }
    if(know==2&&cond==GateCondition.Damaged){var town=world.GateWorkCity(0,g,World.RepairProject);GateOrderButton(town!=null?"Have "+town.name+" repair it":"Have a town repair it",world.GateWorkReason(0,g,World.RepairProject),()=>{var res=world.OrderGateWork(0,g,World.RepairProject);status=res==""?"The repair begins.":res;});}
    {string soldier=world.GuardName(0,end);GateOrderButton(open?(soldier!=""?"Post "+soldier+" beside it":"Post a guard beside it"):(soldier!=""?"Send "+soldier+" to hold it":"Send a soldier to hold it"),world.SendGuardReason(0,end),()=>{var res=world.SendGuard(0,end);status=res==""?"On the way to the "+world.LandmarkName(g)+".":res;});}
    if(know==2&&!open)GateOrderButton("Seal orders…",study!=null&&study.known?"":"Its seal has not been read.",()=>{detailsScreen="";FocusTile(g.x,g.y);OpenGatePanel(g);});
    if(steady){string why=world.ClosingGate(g)?"It is closing: it seals at the start of next turn if you still hold it.":world.CloseReason(0,g);GateOrderButton("Close the gateway",why,()=>{if(world.BeginClose(0,g))status="The gateway is closing.";});}
    var partners=know==1?world.JointStudyPartners(0,g):new List<int>();if(partners.Count>0)GateOrderButton("Buy "+world.NationName(partners[0])+"'s reading ("+AccordCatalog.JointGold+" gold)","",()=>{if(world.JointStudy(0,partners[0],g))status=world.NationName(partners[0])+" shares its reading of the seal.";},420);
   }
   else GUILayout.Label("It stands outside your borders: orders are given on the spot, by a unit of yours standing on it.",note,GUILayout.Width(930));
   GUILayout.EndVertical();GUILayout.EndHorizontal();GUILayout.Space(14);
  }
 }
}
}
