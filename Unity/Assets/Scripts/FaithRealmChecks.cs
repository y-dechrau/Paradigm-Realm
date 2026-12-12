using System;
using System.Linq;
namespace ParadigmRealm {
// Checks for FaithRealms.cs: faith stays in its own world until a gateway between the two worlds is open.
public static class FaithRealmChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Faith and worlds: "+what);}
 public static void Run(){
  var w=World.New(7741,"Faith",0,1,1,0,1,2,3,hex:true);
  var gate=w.tiles.FirstOrDefault(t=>t.realm==0&&t.gateLink>0);Check(gate!=null,"a new world has a gateway on the home world");
  var twin=w.GateTwin(gate);Check(twin!=null&&twin.realm!=0,"the gateway leads to another world");
  var home=w.tiles.First(t=>t.realm==0&&t!=gate);var far=w.tiles.First(t=>t.realm==twin.realm&&t!=twin);var other=w.tiles.FirstOrDefault(t=>t.realm!=0&&t.realm!=twin.realm);
  Check(w.FaithCanPass(home.x,home.y,gate.x,gate.y),"faith passes freely inside one world");
  Check(!w.FaithCanPass(home.x,home.y,far.x,far.y)&&!w.FaithCanPass(far.x,far.y,home.x,home.y),"faith does not cross a sealed gateway");
  w.OpenGate(gate,"Check:");w.turn++;
  Check(w.FaithCanPass(home.x,home.y,far.x,far.y)&&w.FaithCanPass(far.x,far.y,home.x,home.y),"faith crosses once the gateway is open");
  if(other!=null)Check(!w.FaithCanPass(home.x,home.y,other.x,other.y),"and still not into a world whose gateway is shut");
 }
}
}
