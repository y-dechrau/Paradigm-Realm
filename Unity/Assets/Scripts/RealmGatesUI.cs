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
  for(int k=0;k<2;k++){var r=new Rect(250+k*250,117,k==0?240:330,32);if(realmsTab==k)Fill(new Rect(r.x-2,r.y-2,r.width+4,r.height+4),UiAccent);if(GUI.Button(r,k==0?"World map":"Landmarks and gateways",button)){realmsTab=k;gatePageStale=true;detailsScroll=Vector2.zero;GUIUtility.ExitGUI();}}
 }
 string GateWhere(Tile g){
  var near=world.cities.Where(c=>c.owner==0&&world.At(c.x,c.y).realm==g.realm).OrderBy(c=>world.Distance(c.x,c.y,g.x,g.y)).FirstOrDefault();
  string land=g.owner==0?"inside your borders":g.owner>0&&g.owner<world.civCount?"in the land of "+world.NationName(g.owner):"on unclaimed land";
  return (near!=null?world.Distance(near.x,near.y,g.x,g.y)==1?"beside "+near.name+", ":world.Distance(near.x,near.y,g.x,g.y)+" tiles from "+near.name+", ":"")+land+".";}
 // What the page shows is worked out once and kept (owner report, 20 Dec 2026: "the new realms menu is very slow and
 // unresponsive"): the first version asked the rules for every line, and searched for the nearest scout, town and guard post,
 // on every mouse movement and repaint. Now the page is a list of ready lines and orders. It is worked out again only when the
 // page opens, the turn changes, one of your units moves, your gold changes, or an order is given from it. An order is still
 // checked by the rules at the moment it is clicked.
 sealed class GateOrderRow{public string label,reason;public System.Action act;public float width=300;}
 sealed class GateRow{public Tile tile;public bool open,mine;public string title;public List<KeyValuePair<int,string>> lines=new List<KeyValuePair<int,string>>();public List<GateOrderRow> orders=new List<GateOrderRow>();}
 sealed class GatePage{public World world;public int turn,gold,found;public long units;public List<string> rumours=new List<string>();public List<GateRow> rows=new List<GateRow>();}
 GatePage gatePage;bool gatePageStale;float gatePageSeen=-99;
 GatePage GatePageNow(){
  {float now=Time.realtimeSinceStartup;if(now-gatePageSeen>.5f||now<gatePageSeen)gatePageStale=true;gatePageSeen=now;}
  long units=MiniSignature();int found=world.gatesFound!=null?world.gatesFound.Count:0;
  if(gatePage!=null&&!gatePageStale&&gatePage.world==world&&gatePage.turn==world.turn&&gatePage.gold==world.gold&&gatePage.found==found&&gatePage.units==units)return gatePage;
  gatePageStale=false;gatePage=BuildGatePage();gatePage.world=world;gatePage.turn=world.turn;gatePage.gold=world.gold;gatePage.found=found;gatePage.units=units;return gatePage;}
 void GateOrder(GateRow row,string label,string reason,System.Action act,float width=300){row.orders.Add(new GateOrderRow{label=label,reason=reason,act=act,width=width});}
 GatePage BuildGatePage()
 {
  var page=new GatePage();foreach(var h in world.OpenHints())page.rumours.Add(world.HintText(h));
  var gates=world.HomeGates().Where(g=>world.gatesFound!=null&&world.gatesFound.Contains(g.y*world.Width+g.x)).OrderBy(g=>world.GateInBorders(0,g)?0:1).ThenByDescending(g=>world.GateKnowledge(0,g)).ToList();
  foreach(var gate in gates)
  {
   var g=gate;var row=new GateRow{tile=g};page.rows.Add(row);System.Action<int,string> line=(style,text)=>row.lines.Add(new KeyValuePair<int,string>(style,text));
   int know=world.GateKnowledge(0,g),realm=world.GateRealm(g),cond=world.ConditionOf(g);bool mine=world.GateInBorders(0,g),open=world.GateOpen(g),steady=world.GateSteady(g);var study=world.StudyOf(0,g);var end=world.GateEndInBorders(0,g);
   row.open=open;row.mine=mine;row.title="The "+world.LandmarkName(g)+(know>=2?" — gateway to the "+World.RealmNames[realm]:" — unexplained");
   line(1,"Stands "+GateWhere(g));
   if(know==1)
   {
    line(0,world.LandmarkDiscovery(g));
    line(1,"Nobody of yours knows what it is. "+(study!=null&&study.turns>0?"Its study has come "+study.turns+" of "+GateApproach.StudyTurns+" turns. ":"")+"A Scout, Medic or Priest who stays on it for "+GateApproach.StudyTurns+" turns can find out, or a town within "+DimensionSettings.InvestigateRange+" tiles can investigate it.");
   }
   else
   {
    if(realm>0&&realm<World.RealmTexts.Length)line(0,World.RealmTexts[realm]);
    line(1,(steady?"Open for good.":open?"Open now. "+world.GateSchedule(g):GateCondition.Names[cond]+". "+world.GateSchedule(g))+"   Seal: "+World.GateStyleNames[world.GateStyle(g)]+".   Danger beyond: "+world.DangerText(g,0)+".");
    if(study!=null&&study.known)line(1,"Seal read"+(study.method>0||study.turns>0?" by "+GateMethod.Names[study.method].ToLower():"")+".   Carries "+world.GateCapacityFor(0,g)+" loads a turn for you."+(open?(world.GateUsable(0,g)?"   Your people can pass.":"   Shut to you: "+world.GateBlock(0,g)):""));
    else if(open)line(1,world.GateUsable(0,g)?"Your people can pass. Its seal was never read by yours, so what lies beyond is known only by going.":"Shut to you: "+world.GateBlock(0,g));
    if(!steady&&study!=null&&study.known){string need=world.ApproachReason(0,g,GateApproach.Stabilise);line(1,study.approach!=GateApproach.None?GateApproach.Names[study.approach]+" is under way.":"To open it for good: "+(need==""?world.GateOutlook(0,g,GateApproach.Stabilise):need));}
    if(open){int through=world.ColoniesOf(0).Count(c=>c.gate>=0&&world.StateOf(g)!=null&&world.StateOf(g).pair==c.gate);if(through>0)line(1,"Your colonies beyond it: "+through+".");}
    if(study!=null&&study.known||open)foreach(string l in world.CompatibilityReport(0,g))line(1,l);
   }
   // ---- orders ----
   if(mine)
   {
    if(know==1)
    {
     string who=world.InvestigatorName(0,g);GateOrder(row,who!=""?"Send "+who+" to study it":"Send someone to study it",world.SendInvestigatorReason(0,g),()=>{var res=world.SendInvestigator(0,g);status=res==""?"On the way to the "+world.LandmarkName(g)+".":res;});
     var town=world.GateWorkCity(0,g,World.InvestigateProject);GateOrder(row,town!=null?"Have "+town.name+" investigate it":"Have a town investigate it",world.GateWorkReason(0,g,World.InvestigateProject),()=>{var res=world.OrderGateWork(0,g,World.InvestigateProject);status=res==""?"The investigation begins.":res;});
    }
    if(know==2&&cond==GateCondition.Damaged){var town=world.GateWorkCity(0,g,World.RepairProject);GateOrder(row,town!=null?"Have "+town.name+" repair it":"Have a town repair it",world.GateWorkReason(0,g,World.RepairProject),()=>{var res=world.OrderGateWork(0,g,World.RepairProject);status=res==""?"The repair begins.":res;});}
    {string soldier=world.GuardName(0,end);GateOrder(row,open?(soldier!=""?"Post "+soldier+" beside it":"Post a guard beside it"):(soldier!=""?"Send "+soldier+" to hold it":"Send a soldier to hold it"),world.SendGuardReason(0,end),()=>{var res=world.SendGuard(0,end);status=res==""?"On the way to the "+world.LandmarkName(g)+".":res;});}
    if(know==2&&!open)GateOrder(row,"Seal orders…",study!=null&&study.known?"":"Its seal has not been read.",()=>{detailsScreen="";FocusTile(g.x,g.y);OpenGatePanel(g);});
    if(steady){string why=world.ClosingGate(g)?"It is closing: it seals at the start of next turn if you still hold it.":world.CloseReason(0,g);GateOrder(row,"Close the gateway",why,()=>{if(world.BeginClose(0,g))status="The gateway is closing.";});}
    var partners=know==1?world.JointStudyPartners(0,g):new List<int>();if(partners.Count>0){int partner=partners[0];GateOrder(row,"Buy "+world.NationName(partner)+"'s reading ("+AccordCatalog.JointGold+" gold)","",()=>{if(world.JointStudy(0,partner,g))status=world.NationName(partner)+" shares its reading of the seal.";},420);}
   }
  }
  return page;
 }
 GUIStyle gateWrap,gateNote,gateWhy,gateBold;
 void DrawRealmGateways()
 {
  if(gateWrap==null){gateWrap=new GUIStyle(body){wordWrap=true};gateNote=new GUIStyle(small){wordWrap=true};gateWhy=new GUIStyle(small){wordWrap=true,normal={textColor=new Color(1f,.72f,.55f)}};gateBold=new GUIStyle(body){fontStyle=FontStyle.Bold};}
  var page=GatePageNow();
  if(page.rumours.Count>0){GUILayout.Label("Rumours",heading);foreach(var h in page.rumours)GUILayout.Label(h,gateWrap,GUILayout.Width(1100));GUILayout.Space(10);}
  if(page.rows.Count==0){GUILayout.Label(page.rumours.Count>0?"Your people have found none of these places yet.":"Your people have found no strange place yet. They are found by exploring, like anything else on the map.",gateWrap,GUILayout.Width(1100));return;}
  foreach(var row in page.rows)
  {
   GUILayout.BeginHorizontal();
   var art=GatePanelArt(row.tile,row.open);GUILayout.Box(art!=null?new GUIContent(art):new GUIContent(""),GUILayout.Width(132),GUILayout.Height(132));
   GUILayout.BeginVertical(GUILayout.Width(950));
   GUILayout.BeginHorizontal();GUILayout.Label(row.title,heading,GUILayout.Width(740));if(Small("Show on map",150))ShowOnMap(row.tile.x,row.tile.y);GUILayout.EndHorizontal();
   foreach(var l in row.lines)GUILayout.Label(l.Value,l.Key==0?gateWrap:gateNote,GUILayout.Width(930));
   if(row.mine)
   {
    GUILayout.Space(4);GUILayout.Label("Orders (it stands in your land)",gateBold);
    foreach(var o in row.orders){GUILayout.BeginHorizontal();if(Small(o.label,o.width,o.reason=="")){gatePageStale=true;o.act();GUIUtility.ExitGUI();}if(o.reason!="")GUILayout.Label(o.reason,gateWhy,GUILayout.Width(600));GUILayout.EndHorizontal();}
   }
   else GUILayout.Label("It stands outside your borders: orders are given on the spot, by a unit of yours standing on it.",gateNote,GUILayout.Width(930));
   GUILayout.EndVertical();GUILayout.EndHorizontal();GUILayout.Space(14);
  }
 }
}
}
