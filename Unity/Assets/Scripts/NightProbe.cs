using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (20 Dec 2026, night): "-nightProbe <save> <folder>" loads a saved game in the real build and tries the day's
// last changes on it, writing <folder>/night.txt and pictures: how leaders name places, which towns are cut off and what the
// Connect order does over twelve turns, where each new notice points, how long a frame takes on the map and on both Realms
// pages, and the map round the capital at three zooms. Autosaves go to <folder>, never beside the player's saves.
public partial class RealmGame {
 IEnumerator NightProbe(string save,string folder){
  var log=new StringBuilder();yield return Frames(5);tutorialOn=false;tutorialStep=-1;LoadFile(save);activeSavePath=null;autoSaveFolder=folder;
  if(world==null){File.WriteAllText(Path.Combine(folder,"night.txt"),"could not load: "+status);Application.Quit();yield break;}
  mainMenu=false;nameSetup=false;yield return Frames(30);var cap=world.CapitalCity(0);
  // ---- the map, before anything is changed ----
  if(cap!=null)foreach(int zoom in new[]{96,150,256}){isoWidth=zoom;viewRealm=0;FocusTile(cap.x,cap.y);yield return Frames(90);yield return Shot(folder,"map-"+zoom+".bmp",30);}
  {var big=world.cities.Where(c=>c.owner==0).OrderByDescending(c=>c.pop).First();isoWidth=150;FocusTile(big.x,big.y);yield return Frames(90);yield return Shot(folder,"town-largest.bmp",30);}
  // ---- words ----
  if(cap!=null)foreach(int d in new[]{1,2,5,9,13}){var t=world.KeepTiles(cap.y*world.Width+cap.x,d).FirstOrDefault(n=>world.Distance(n.x,n.y,cap.x,cap.y)==d&&!PixelArt.IsWater(n.terrain));if(t!=null)log.AppendLine("place "+d+" away: "+world.PlaceName(1,t.y*world.Width+t.x));}
  // ---- frame times ----
  float t0;
  t0=Time.realtimeSinceStartup;yield return Frames(60);log.AppendLine("map: "+((Time.realtimeSinceStartup-t0)/60*1000).ToString("0.0")+" ms a frame");
  detailsScreen="Atlas";realmsTab=0;yield return Frames(20);t0=Time.realtimeSinceStartup;yield return Frames(60);log.AppendLine("Realms, world map: "+((Time.realtimeSinceStartup-t0)/60*1000).ToString("0.0")+" ms a frame");yield return Shot(folder,"realms-map.bmp",10);
  realmsTab=1;gatePageStale=true;yield return Frames(20);t0=Time.realtimeSinceStartup;yield return Frames(60);log.AppendLine("Realms, landmarks and gateways: "+((Time.realtimeSinceStartup-t0)/60*1000).ToString("0.0")+" ms a frame");yield return Shot(folder,"realms-gateways.bmp",10);
  {var sw=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<20;i++)BuildGatePage();log.AppendLine("working the gateway page out afresh costs "+(sw.ElapsedMilliseconds/20f).ToString("0.0")+" ms; it used to be done on every event");
   sw.Restart();worldsKnown=null;WorldsNow();log.AppendLine("working the world list out afresh costs "+sw.ElapsedMilliseconds+" ms; it used to be done on every event");}
  realmsTab=0;detailsScreen="";yield return Frames(5);
  // ---- joining towns ----
  log.AppendLine("cut off before: "+string.Join(", ",world.cities.Where(c=>c.owner==0&&world.Isolated(c)).Select(c=>c.name+" (road to lay: "+world.ConnectWork(c)+")").ToArray()));
  var workers=world.units.Where(u=>u.owner==0&&u.type==1).ToList();log.AppendLine("workers: "+workers.Count);
  foreach(var w in workers.Take(3)){log.AppendLine(" worker "+w.id+" at "+w.x+","+w.y+": "+(world.ConnectReason(w)==""?world.OrderConnect(w):"cannot: "+world.ConnectReason(w))+" | idle "+world.UnitIdle(w)+" | "+world.Activity(w));}
  int logBefore=world.logEpoch;
  for(int t=0;t<12;t++){EndTurn();while(turnRunning)yield return null;yield return Frames(10);
   log.AppendLine("turn "+world.turn+": cut off "+world.cities.Count(c=>c.owner==0&&world.Isolated(c))+"; "+string.Join(" | ",workers.Where(w=>world.units.Contains(w)).Take(3).Select(w=>w.x+","+w.y+" "+world.Activity(w)+(w.connectOrder?"":" (order ended)")).ToArray()));}
  log.AppendLine("cut off after: "+string.Join(", ",world.cities.Where(c=>c.owner==0&&world.Isolated(c)).Select(c=>c.name+" ("+world.ConnectWork(c)+")").ToArray()));
  // ---- notices and their places ----
  for(int i=0;i<world.log.Count&&i<40;i++){int at=world.LogPlace(i);log.AppendLine((at<0?"  (no place)  ":"  at "+at%world.Width+","+at/world.Width+"  ")+world.log[i]);}
  // ---- passengers ----
  foreach(var ship in world.units.Where(u=>u.owner==0&&World.CargoSpace(u.type)>0))log.AppendLine("ship "+World.UnitNames[ship.type]+" at "+ship.x+","+ship.y+": "+string.Join(", ",world.Cargo(ship).Select(a=>world.UnitName(a)+(world.AsleepAboard(a)?" asleep":" awake")+" idle "+world.UnitIdle(a)).ToArray())+" | offload: "+world.OffloadReason(ship));
  if(cap!=null){isoWidth=150;viewRealm=0;FocusTile(cap.x,cap.y);yield return Frames(90);yield return Shot(folder,"map-after.bmp",30);}
  // 21 Dec 2026: the town card's picture and joined line, the worker's road into a town, the quick world button both ways.
  {viewRealm=0;isoWidth=150;moreActions=false;var mine=world.cities.Where(c=>c.owner==0).OrderByDescending(c=>c.pop).ToList();
   foreach(var c in mine)log.AppendLine("joined: "+c.name+" (size "+c.pop+(c.walls?", walled":"")+"): "+world.JoinLine(c)+" | caravan: "+(world.CaravanReason(c)==""?"may be built":world.CaravanReason(c)));
   int shot=0;foreach(var c in new[]{mine[0],mine[mine.Count-1],mine[mine.Count/2]}.Distinct()){selected=-1;cityId=c.id;FocusTile(c.x,c.y);yield return Frames(60);yield return Shot(folder,"card-"+(shot++)+".bmp",30);}
   var cut=mine.FirstOrDefault(c=>world.Isolated(c)&&world.TownRoadCourse(c)!=null)??mine[0];var man=world.units.FirstOrDefault(u=>u.owner==0&&u.type==1);
   if(man!=null){world.CancelActivity(man);man.job=0;man.x=cut.x;man.y=cut.y;man.moves=world.MaxMoves(man);cityId=-1;selected=man.id;FocusTile(cut.x,cut.y);log.AppendLine("worker in "+cut.name+": "+(world.TownRoadReason(man)==""?"may lay the road":world.TownRoadReason(man)));
    moreActions=true;yield return Frames(60);yield return Shot(folder,"worker-in-town.bmp",30);moreActions=false;RoadKey(man);log.AppendLine("order: "+status+" | "+world.Activity(man));yield return Frames(30);yield return Shot(folder,"worker-laying.bmp",30);
    for(int t=0;t<34&&man.connectOrder;t++){EndTurn();while(turnRunning)yield return null;yield return Frames(5);}log.AppendLine("after "+(world.turn)+": order "+(man.connectOrder?"still running":"ended")+"; "+cut.name+": "+world.JoinLine(cut));}
   foreach(var v in world.units.Where(u=>u.owner==0&&u.type==World.CaravanUnit)){var on=world.At(v.x,v.y);log.AppendLine("caravan at "+v.x+","+v.y+(on.road?" on a road":" off the road"));}
   int to=QuickRealm();log.AppendLine("quick world button at home leads to: "+(to>0?World.RealmNames[to]:"(no other world known)"));if(to>0){selected=-1;cityId=-1;ShowRealm(to);yield return Frames(60);yield return Shot(folder,"other-world.bmp",30);ShowRealm(0);yield return Frames(60);yield return Shot(folder,"home-again.bmp",30);}}
  File.WriteAllText(Path.Combine(folder,"night.txt"),log.ToString());Application.Quit();
 }
}
}
