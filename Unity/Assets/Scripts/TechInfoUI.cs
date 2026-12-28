using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Technology information (owner brief, 12 Dec 2026, section 4): the page behind "Details and unlocks" on the research
// screen's side panel, remade. It gives the age, the full description, cost, progress and status, what the technology
// needs (done or not) and leads to (each a click away), what it really gives, grouped, and why it may matter now.
// What it gives is World.ActiveTechBenefits (the rules' own list of what is in play) and the resources whose technology
// this is. The old "original design unlocks" list is no longer shown: it named things the game does not do, such as a
// Settler and horses under Agriculture. Edicts waiting to be chosen and those already adopted stay at the top, as before.
public partial class RealmGame {
 float techInfoHeight=640;internal readonly List<int> techInfoLinks=new List<int>();
 // Resources whose technology this is; those never placed on a map (their art awaits redrawing) are left out.
 static List<string> TechResources(int i){
  var list=new List<string>();for(int r=1;r<ResourceRegistry.Count;r++){var d=ResourceRegistry.Of(r);if(d==null||string.IsNullOrEmpty(d.tech)||d.weight<=0&&r>19)continue;if(TechnologyCatalog.Index(d.tech)==i&&!list.Contains(d.name))list.Add(d.name);}return list;
 }
 // The rules' list of benefits sorted by kind: buildings, units, improvements, government, effects.
 // What the rules say a technology gives, less what would give away a secret: the gateway projects are named only once a
 // gateway has been explained to the player (ChatGPT's review, 12 Dec 2026; the overview's list uses this too).
 string[] TechBenefitsShown(int i){
  bool gates=false;foreach(var t in world.tiles)if(t.gateLink>0&&t.seen&&world.GateExplained(0,t)){gates=true;break;}
  if(gates)return World.ActiveTechBenefits(i);var hidden=World.BuildingIds.Where(World.IsGateProject).Select(b=>"Build "+World.BuildingNames[Array.IndexOf(World.BuildingIds,b)]).ToList();
  return World.ActiveTechBenefits(i).Where(b=>!hidden.Contains(b)).ToArray();
 }
 List<string>[] TechGroups(int i){
  var g=new[]{new List<string>(),new List<string>(),new List<string>(),new List<string>(),new List<string>()};
  foreach(string b in TechBenefitsShown(i)){if(b.StartsWith("Build "))g[0].Add(b.Substring(6));else if(b.StartsWith("Train "))g[1].Add(b.Substring(6));else if(b.StartsWith("Workers can ")||b.StartsWith("Roads "))g[2].Add(b);else if(b.StartsWith("Government: "))g[3].Add(b.Substring(12));else g[4].Add(b);}
  return g;
 }
 static readonly string[] TechGroupNames={"Buildings","Units","Improvements","Government","Effects"};
 // Why it may matter now, from the state of the realm; at most four lines, each a plain fact.
 List<string> TechReasons(int i,List<int> available){
  var why=new List<string>();if(world.tech[i]){why.Add("Already discovered: what it gives is in play.");return why;}
  var groups=TechGroups(i);
  if(groups[2].Count>0){int workers=world.units.Count(u=>u.owner==0&&u.type==1);why.Add(workers>0?"You have "+Several(workers,"Worker")+" to do that work once it is known.":"You have no Worker yet to do that work.");}
  var last=Enumerable.Range(0,TechnologyCatalog.Count).Where(t=>TechnologyCatalog.Active[t]&&!world.tech[t]&&World.Requirements[t].Contains(i)&&World.Requirements[t].All(p=>p==i||world.tech[p])).Select(t=>World.TechNames[t]).ToList();
  if(last.Count>0)why.Add("It is the last step before "+NamesOf(last,3)+".");
  if(world.WidelyKnown(i,0))why.Add("A fifth cheaper than it was: two civilisations you know already have it.");
  if(!available.Contains(i)&&world.research!=i){string need=Requires(i);if(need!="")why.Add("It cannot be started yet. "+need+".");}
  if(why.Count==0)why.Add("It opens the next steps of research.");
  return why.Take(4).ToList();
 }
 void DrawTechnologyInfo(Rect area,List<int> available){
  KitStyles();int i=inspectedTech;if(i<0)return;float cw=area.width-26;techInfoLinks.Clear();var n=world.nations[0];
  techUnlockScroll=GUI.BeginScrollView(area,techUnlockScroll,new Rect(0,0,cw,Mathf.Max(area.height,techInfoHeight)),false,false,GUIStyle.none,GUI.skin.verticalScrollbar);float y=0;
  // Edicts: one to choose when an age is complete, and those already adopted.
  int pending=world.PendingEdict(0);
  if(pending>=0){KitHeading(new Rect(0,y,cw,22),TechnologyCatalog.EraNames[pending]+" complete");y+=26;y+=KitPara(0,y,cw,"Choose one edict. It is permanent.",kitSmall,KitWarn)+6;
   for(int k=0;k<3;k++){float h=Mathf.Max(64,KitHeight(World.EdictTexts[pending][k],kitSmall,cw-20)+40);if(k==0)TutMark("tech:edicts",new Rect(0,y,cw,h),area.position-techUnlockScroll,area);if(KitCard(new Rect(0,y,cw,h),null,World.EdictNames[pending][k],World.EdictTexts[pending][k],false)){world.ChooseEdict(0,pending,k);GUIUtility.ExitGUI();}y+=h+6;}y+=6;}
  var adopted=Enumerable.Range(0,TechnologyCatalog.EraCount).Where(e=>n.edicts!=null&&n.edicts[e]>=0).Select(e=>World.EdictNames[e][n.edicts[e]]).ToArray();
  if(adopted.Length>0){KitHeading(new Rect(0,y,cw,22),"Your edicts");y+=26;y+=KitPara(0,y,cw,string.Join(", ",adopted),kitSmall,KitIvory)+10;}
  // The age and what it is.
  KitText(new Rect(0,y,cw,18),TechnologyCatalog.EraNames[TechnologyCatalog.Eras[i]]+"   •   "+(TechnologyCatalog.IsKeystone(i)?"Keystone discovery":"Lesser discovery"),kitLabel,KitGold);y+=22;if(TechnologyCatalog.PeopleCredit(i)!=""){KitText(new Rect(0,y,cw,18),TechnologyCatalog.PeopleCredit(i),kitLabel,KitGold);y+=22;}y+=2;
  {string about=TechnologyCatalog.Descriptions[i]??"";int cut=about.IndexOf(" Includes ",System.StringComparison.Ordinal);if(cut>=0)about=about.Substring(0,cut); // the catalogue's "Includes ..." names older technologies folded in, some of which are researched separately again
   if(about.Length>0)y+=KitPara(0,y,cw,about,kitBody,KitIvory)+8;}
  // Cost, progress and where it stands.
  bool known=world.tech[i],now=world.research==i,open=available.Contains(i);int cost=world.ResearchCost(i),have=known?cost:TechProgress(i),at=world.ResearchQueue().IndexOf(i);
  y+=6;KitHeading(new Rect(0,y,cw,22),"Research");y+=28;
  KitPair(new Rect(0,y,cw,22),"Cost",cost.ToString("N0")+" science",KitIvory);y+=22;
  if(world.WidelyKnown(i,0))y+=KitPara(0,y,cw,"A fifth off: two civilisations you know have it.",kitSmall,KitGood)+2;
  if(world.SizeTechPercent(0)>0)y+=KitPara(0,y,cw,"+"+world.SizeTechPercent(0)+"% for the size of your realm.",kitSmall,KitWarn)+2;
  KitPair(new Rect(0,y,cw,22),"Progress",have.ToString("N0")+" of "+cost.ToString("N0"),KitIvory);y+=24;KitMeter(new Rect(0,y,cw,10),have/(float)Math.Max(1,cost),known?KitGood:KitGold);y+=18;
  {string state=known?"Discovered":now?"Being researched: "+TurnsWords(i):open?"Ready: "+TurnsWords(i)+" at your rate":at>=0?"In the queue ("+(at+1)+")":"Not yet open";KitPair(new Rect(0,y,cw,22),"Status",state,known?KitGood:now||open?KitIvory:KitMuted);y+=26;}
  // What it needs and where it leads.
  y+=6;KitHeading(new Rect(0,y,cw,22),"Requires");y+=28;
  if(World.Requirements[i].Length==0){KitText(new Rect(0,y,cw,20),"Nothing: it can be studied from the start.",kitLine,KitMuted);y+=24;}
  foreach(int pre in World.Requirements[i]){var r=new Rect(0,y,cw,32);bool got=world.tech[pre],over=KitOver(r);KitBox(r,over?KitSurface:KitPanel,over?KitEdgeLit:KitEdge);DrawTechnologyGlyph(new Rect(4,y+3,26,26),pre);
   KitText(new Rect(36,y,cw-36-30,32),World.TechNames[pre],kitLine,KitIvory,9);if(got)KitTick(new Rect(cw-24,y+9,16,14),KitGood);else KitOutline(new Rect(cw-22,y+10,12,12),KitWarn);
   techInfoLinks.Add(pre);if(KitClick(r))FocusTechnology(pre);y+=36;}
  var leads=Enumerable.Range(0,TechnologyCatalog.Count).Where(t=>TechnologyCatalog.Active[t]&&World.Requirements[t].Contains(i)).ToList();
  y+=6;KitHeading(new Rect(0,y,cw,22),"Leads to");y+=28;
  if(leads.Count==0){KitText(new Rect(0,y,cw,20),"Nothing further in the tree.",kitLine,KitMuted);y+=24;}
  foreach(int next in leads){var r=new Rect(0,y,cw,32);bool over=KitOver(r);KitBox(r,over?KitSurface:KitPanel,over?KitEdgeLit:KitEdge);DrawTechnologyGlyph(new Rect(4,y+3,26,26),next);
   KitText(new Rect(36,y,cw-36-30,32),World.TechNames[next],kitLine,world.tech[next]?KitGood:KitIvory,9);if(world.tech[next])KitTick(new Rect(cw-24,y+9,16,14),KitGood);else KitArrow(new Rect(cw-17,y+11,7,10),false,over?KitGold:KitHex(0xC7A76C,.6f));
   techInfoLinks.Add(next);if(KitClick(r))FocusTechnology(next);y+=36;}
  // What it gives, by kind: only what the rules do.
  y+=6;KitHeading(new Rect(0,y,cw,22),"What it gives");y+=28;var groups=TechGroups(i);var found=TechResources(i);bool any=false;
  for(int g=0;g<groups.Length;g++){if(groups[g].Count==0)continue;any=true;KitText(new Rect(0,y,cw,16),TechGroupNames[g],kitLabel,KitGold);y+=19;foreach(var line in groups[g])y+=KitPara(8,y,cw-8,"•  "+line,kitSmall,KitIvory)+2;y+=6;}
  if(found.Count>0){any=true;KitText(new Rect(0,y,cw,16),"Resources it reveals or puts to use",kitLabel,KitGold);y+=19;y+=KitPara(8,y,cw-8,NamesOf(found,12)+".",kitSmall,KitIvory)+8;}
  if(!any)y+=KitPara(0,y,cw,"Nothing of its own: it opens the next steps of research.",kitSmall,KitMuted)+8;
  y+=4;KitHeading(new Rect(0,y,cw,22),"Why research this?");y+=28;foreach(var line in TechReasons(i,available))y+=KitPara(0,y,cw,line,kitSmall,KitIvory)+5;
  techInfoHeight=y+10;GUI.EndScrollView();
 }
}
}
