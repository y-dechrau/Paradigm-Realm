using System;
using System.Linq;
namespace ParadigmRealm {
// The mini-map's "Ruins & landmarks" view shows what has been found and nothing else (MiniMapPlaces.cs; owner request, 29 Dec 2026).
public static class FoundPlaceChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Ruins and landmarks: "+what);}
 public static void Run(){
  var w=World.New(733,"Verdant Union",0,1,2,0,2,1,5,0,hex:true,natives:false,rations:true,worlds:World.WorldsInPlay);
  foreach(var t in w.tiles)t.seen=false;w.gatesFound.Clear();Check(w.FoundPlaces(0).Count==0,"nothing is told of a world nobody has seen");
  var old=w.tiles.First(t=>t.realm==0&&OldWorld.Is(t.oldSite)&&t.ruin&&!w.Visible(t.x,t.y));old.seen=true;var one=w.FoundPlaces(0);
  Check(one.Count==1&&one[0].tile==old&&one[0].kind==World.PlaceOld&&!one[0].spent,"a place seen is shown, and only that one");
  for(int k=0;k<w.nations[0].tech.Length;k++)w.nations[0].tech[k]=false;string folk=w.PlaceTold(one[0],true);Check(folk.Contains(OldWorld.Folk[old.oldSite])&&!folk.Contains(OldWorld.Names[old.oldSite]),"by the name its look has given it: "+folk);
  old.ruin=old.oldDepths=false;Check(!w.FoundPlaces(0)[0].spent,"that others have searched it is not told while it is out of sight");
  var scout=w.Add(0,2,old.x,old.y);w.Reveal();var here=w.FoundPlaces(0).First(p=>p.tile==old);Check(here.spent&&w.PlaceTold(here,true).Contains("searched"),"and is told when one of yours stands there: "+w.PlaceTold(here,true));w.units.Remove(scout);
  var gate=w.HomeGates().First(g=>!w.GateOpen(g));int cell=gate.y*w.Width+gate.x;if(!w.gatesFound.Contains(cell)){Check(w.FoundPlaces(0).All(p=>p.tile!=gate),"an unfound gateway stays unknown");w.gatesFound.Add(cell);}
  var g1=w.FoundPlaces(0).First(p=>p.tile==gate);Check(g1.kind==World.PlaceLandmark&&w.PlaceTold(g1,true).IndexOf("gateway",StringComparison.OrdinalIgnoreCase)<0,"a found one is a strange landmark until it is explained: "+w.PlaceTold(g1,true));
  w.OpenGate(gate);g1=w.FoundPlaces(0).First(p=>p.tile==gate);Check(g1.kind==World.PlaceOpenGate&&w.PlaceTold(g1,true).Contains("Gateway"),"and a gateway once it stands open");
  var far=w.GateTwin(gate);if(far!=null&&far.realm!=0){far.seen=false;Check(w.FoundPlaces(far.realm).All(p=>p.tile!=far),"its far side waits until somebody has crossed");far.seen=true;Check(w.FoundPlaces(far.realm).Any(p=>p.tile==far),"and is then shown there");}
 }
}
}
