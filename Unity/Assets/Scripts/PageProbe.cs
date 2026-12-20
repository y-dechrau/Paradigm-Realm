using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (20 Dec 2026): "-pageProbe <save> <folder>" loads a saved game in the real build and photographs the pages
// changed that day: Realms > Landmarks and gateways, Military > Forces with its town picker, and both ends of every gateway
// pair the player has found. It also writes <folder>/pages.txt: each town's muster and the realm's limit, and both ends'
// designs. Autosaves go to <folder>, never beside the player's saves.
public partial class RealmGame {
 IEnumerator PageProbe(string save,string folder){
  var log=new StringBuilder();yield return Frames(5);tutorialOn=false;tutorialStep=-1;LoadFile(save);activeSavePath=null;autoSaveFolder=folder;
  if(world==null){File.WriteAllText(Path.Combine(folder,"pages.txt"),"could not load: "+status);Application.Quit();yield break;}
  mainMenu=false;nameSetup=false;yield return Frames(30);
  log.AppendLine("turn "+world.turn+": service capacity "+world.ServiceCapacity(0)+", unrest -"+world.ServiceMoodLoss(0)+", treasury -"+world.ServiceMoneyLoss(0)+", limit "+world.ServiceLimit(0)+", serving "+world.ServiceServing(0)+", reserved "+world.ServiceReserved(0)+", room "+world.ServiceRoom(0));
  foreach(var c in world.cities.Where(c=>c.owner==0).OrderBy(c=>c.id))log.AppendLine("  "+c.name+" size "+c.pop+" age "+c.age+": muster "+world.MusterOf(c)+", serving "+world.HomeServing(c)+", free "+world.MusterFree(c)+", bears "+world.ConscriptionBorne(c)+", conscription "+world.ConscriptionContent(c)+", unhappy "+world.UnhappyCitizens(c)+(world.Disorder(c)?" DISORDER":""));
  log.AppendLine("formations without a home town: "+world.units.Count(u=>u.owner==0&&ForcesRules.Formation(u.type)&&!world.cities.Any(c=>c.id==u.homeCity&&c.owner==0)));
  for(int o=1;o<world.civCount;o++){if(world.IsNativeNation(o)||!world.cities.Any(c=>c.owner==o))continue;log.AppendLine("  rival "+world.NationName(o)+": limit "+world.ServiceLimit(o)+" of capacity "+world.ServiceCapacity(o)+", serving "+world.ServiceServing(o)+", towns in disorder "+world.cities.Count(c=>c.owner==o&&world.Disorder(c))+" of "+world.cities.Count(c=>c.owner==o)+", conscription places lost "+world.cities.Where(c=>c.owner==o).Sum(c=>-world.ConscriptionContent(c)));}
  detailsScreen="Atlas";realmsTab=1;yield return Frames(20);yield return Shot(folder,"realms-gateways.bmp",20);
  realmsTab=0;detailsScreen="Military";militaryTab=0;yield return Frames(20);yield return Shot(folder,"forces.bmp",20);
  forcesTownPick=-1;yield return Frames(10);yield return Shot(folder,"forces-town-picker.bmp",20);forcesTownPick=0;detailsScreen="";
  int n=0;foreach(var g in world.HomeGates().Where(q=>world.gatesFound!=null&&world.gatesFound.Contains(q.y*world.Width+q.x))){
   var twin=world.GateTwin(g);var a=world.SiteOf(g);var b=twin==null?null:world.SiteOf(twin);
   log.AppendLine("gateway at "+g.x+","+g.y+": home design "+(a==null?0:a.design)+", far design "+(b==null?0:b.design)+" in realm "+(twin==null?-1:twin.realm)+"; shown "+world.ShownDesign(g)+" and "+(twin==null?0:world.ShownDesign(twin))+"; named "+world.LandmarkName(g)+" and "+(twin==null?"":world.LandmarkName(twin)));
   if(n++>=3||twin==null)continue;isoWidth=160;viewRealm=0;FocusTile(g.x,g.y);yield return Frames(60);yield return Shot(folder,"gate-"+n+"-home.bmp",20);
   foreach(var t in world.tiles)if(t.realm==twin.realm&&world.Distance(t.x,t.y,twin.x,twin.y)<=4)t.seen=true;world.Reveal();
   viewRealm=twin.realm;atlasTexture=null;FocusTile(twin.x,twin.y);yield return Frames(60);yield return Shot(folder,"gate-"+n+"-far.bmp",20);viewRealm=0;atlasTexture=null;}
  File.WriteAllText(Path.Combine(folder,"pages.txt"),log.ToString());Application.Quit();
 }
}
}
