using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Faith keeps to its own world until a gateway is open (12 Dec 2026). The parallel worlds are stored as rows below the home world,
// two rows apart, and faith spread by plain map distance: a religion leaked into sealed worlds nobody had reached, and those
// converts counted towards its institution. In the hundred-game run a rival's faith "won the world" in 33 games, about turn 232,
// with 22 of 99 technologies known. Now pressure and missionaries pass between two worlds only while a gateway between them is
// open, and a faith's institution counts home-world cities, peoples and capitals only, as its victory always did.
public partial class World {
 [NonSerialized] HashSet<int> realmLinks;[NonSerialized] int realmLinksTurn=-1;
 bool RealmsJoined(int a,int b){
  if(a==b)return true;
  if(realmLinks==null||realmLinksTurn!=turn){realmLinks=new HashSet<int>();realmLinksTurn=turn;if(tiles!=null)foreach(var t in tiles){if(t.gateLink<=0||!GateOpen(t))continue;var twin=GateTwin(t);if(twin!=null&&twin.realm!=t.realm){realmLinks.Add(t.realm*100+twin.realm);realmLinks.Add(twin.realm*100+t.realm);}}}
  return realmLinks.Contains(a*100+b);
 }
 public bool FaithCanPass(int fromX,int fromY,int toX,int toY){var a=At(fromX,fromY);var b=At(toX,toY);return a!=null&&b!=null&&RealmsJoined(a.realm,b.realm);}
 bool HomeWorldCity(City c){var t=At(c.x,c.y);return t!=null&&t.realm==0;}
}
}
