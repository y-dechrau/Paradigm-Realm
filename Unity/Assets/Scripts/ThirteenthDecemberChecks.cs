using System;
using System.Linq;
namespace ParadigmRealm {
// The owner's reports of 13 Dec 2026 (run from ContentChecks): a fortified unit stays fortified when a wild animal or a raider
// strikes it; a neighbour's talk about land it wants for farming has no timber answer.
public static class ThirteenthDecemberChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("13 December: "+what);}
 public static void Run(){
  {var w=World.New(1313,"Fort",0,1,1,0,1,2,2,hex:true);
   var open=w.tiles.First(t=>t.realm==0&&t.terrain==0&&!w.units.Any(u=>u.x==t.x&&u.y==t.y)&&!w.cities.Any(c=>c.x==t.x&&c.y==t.y));
   var guard=w.Add(0,2,open.x,open.y);guard.fortified=true;
   w.AnimalAttacks(new Animal{id=9001,kind=3,x=open.x,y=open.y},guard);
   Check(w.units.Contains(guard)&&guard.fortified,"a fortified Warrior struck by a wild animal stays fortified");
   Check(!w.UnitIdle(guard),"and is not counted as idle afterwards");
   guard.hp=10;w.RaiderStrikes(new Raider{id=9002,x=open.x,y=open.y},guard);
   Check(w.units.Contains(guard)&&guard.fortified,"a fortified Warrior struck by a raider stays fortified");
   // What was true before stays true: a sentry is woken, a unit on a route carries on.
   guard.hp=10;guard.fortified=false;guard.sentry=true;w.AnimalAttacks(new Animal{id=9003,kind=3,x=open.x,y=open.y},guard);
   Check(!guard.sentry&&!guard.fortified,"a sentry struck by an animal is woken, as before");
   guard.hp=10;guard.hasOrder=true;guard.destinationX=open.x;guard.destinationY=open.y;w.RaiderStrikes(new Raider{id=9004,x=open.x,y=open.y},guard);
   Check(guard.hasOrder,"a unit on a route struck by a raider keeps its route, as before");
   // Another civilisation's attack leaves the defender's stance alone too.
   System.Func<Tile,bool> free=t=>t!=null&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&!w.units.Any(u=>u.x==t.x&&u.y==t.y)&&!w.cities.Any(c=>c.x==t.x&&c.y==t.y);
   int[] sx={1,-1,0,0,1,-1},sy={0,0,1,-1,-1,1};Tile stand=null,beside=null;
   foreach(var t in w.tiles){if(t.realm!=0||t.terrain!=0||!free(t))continue;for(int k=0;k<6&&beside==null;k++){var n=w.Step(t.x,t.y,sx[k],sy[k]);if(free(n)&&n.terrain==0&&w.Distance(n.x,n.y,t.x,t.y)==1)beside=n;}if(beside!=null){stand=t;break;}}
   Check(stand!=null,"the test world has two open tiles side by side");
   guard.hasOrder=false;guard.hp=10;guard.x=stand.x;guard.y=stand.y;guard.fortified=true;var foe=w.Add(1,2,beside.x,beside.y);foe.hp=3;foe.moves=w.MaxMoves(foe);w.DeclareWar(1,0);w.Move(foe,stand.x,stand.y);
   Check(!w.units.Contains(guard)||guard.fortified,"a fortified Warrior attacked by another civilisation's soldier stays fortified");}
 }
}
}
