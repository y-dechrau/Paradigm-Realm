using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Each world has its own wild creatures (owner order, 22 Dec 2026: "add new wild animals into the fantasy realm the wild animals
// in the home world should not appear in any of the other worlds"). Three sets: the home world's animals (kinds 0-12) on a home
// map of the kingdoms, eight creatures of the fantasy world (kinds 20-27, appended, so saves still read) on a home map that is
// the fantasy world (World.FantasyLand), and the seven of the Infernal Depths (13-19, InfernalDepths.cs). No other world has
// any. Every rule of Wildlife.cs is shared: none is stronger than a Warrior, none enters borders, no reward for hunting.
// The eight are our own, in the spirit of grim folklore and of worlds where nature has its spirits: the glimmer hart and the
// lantern moth never fight; the shellback ox and the bellcap strider graze; the barrow wolf runs in pairs and has dens; the dusk
// lynx hunts the woods, the scree drake the downs and sands, and the mire lurker never leaves the water's edge.
public static class Fauna {
 public const int Home=0,Fantasy=1,Depths=2,Blighted=3;/* the Hushed Land (HushedLand.cs) */
 public const int FirstFantasy=20,FantasyKinds=8,PackKind=22;
 public static int Of(int kind){return Hushed.Creature(kind)?Blighted:kind>=FirstFantasy&&kind<FirstFantasy+FantasyKinds?Fantasy:kind>=Infernal.FirstCreature&&kind<Infernal.FirstCreature+Infernal.Creatures?Depths:Home;}
 public static readonly int[] Hunters={22,22,24,25,27},Grazers={20,20,21,23,23,26};
 // What a home animal of an older fantasy save becomes (by its number): a hunter a hunter, a grazer a grazer, the crocodile
 // the mire lurker. -1: it is simply gone (the Megatherium).
 public static readonly int[] Instead={25,25,27,22,-1,21,21,22,25,24,21,23,20};
}
public partial class World {
 // Whose creatures live on this tile; -1 where no wild creature lives at all.
 public int FaunaAt(Tile t){if(t==null)return -1;if(t.blight>0)return Fauna.Blighted;if(t.realm==0)return FantasyLand?Fauna.Fantasy:Fauna.Home;return HasRealms&&t.realm==Infernal.Realm&&WorldMade(Infernal.Realm)?Fauna.Depths:-1;}
 // Loading: a creature in a world that is not its own (a fantasy game saved before its creatures existed held the home world's
 // animals) becomes its counterpart there or is gone, and a den sends out that world's pack hunter.
 public void SettleFauna(){
  if(animals==null)return;
  foreach(var a in animals.ToList()){
   if(a.kind<0||a.kind>=AnimalCatalog.Names.Length){animals.Remove(a);continue;}
   // Nor does one stay where no creature can stand: on water, on a peak or in a town (land changed in the world editor; ChatGPT's
   // second review, 22 Dec 2026).
   {var on=At(a.x,a.y);if(on==null||PixelArt.IsWater(on.terrain)||World.IsImpassable(on.terrain)||cities.Any(c=>c.x==a.x&&c.y==a.y)){animals.Remove(a);continue;}}
   int here=FaunaAt(At(a.x,a.y));if(here==Fauna.Of(a.kind))continue;
   int to=here==Fauna.Fantasy&&a.kind<Fauna.Instead.Length?Fauna.Instead[a.kind]:-1;if(to<0)animals.Remove(a);else a.kind=to;}
  if(dens!=null)dens.RemoveAll(d=>{var on=At(d.x,d.y);return on==null||PixelArt.IsWater(on.terrain)||World.IsImpassable(on.terrain)||cities.Any(c=>c.x==d.x&&c.y==d.y);});
  if(dens!=null)foreach(var d in dens){bool fey=FaunaAt(At(d.x,d.y))==Fauna.Fantasy;if(fey&&d.kind!=Fauna.PackKind)d.kind=Fauna.PackKind;else if(!fey&&d.kind==Fauna.PackKind)d.kind=3;}
 }
}
}
