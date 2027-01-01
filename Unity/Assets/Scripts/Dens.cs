using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random=System.Random;
namespace ParadigmRealm {
// Owner decisions, 12 Dec 2026 (Design/Animals-2026-12-11/ANIMALS-REWORK-PROPOSAL.md, questions 4 and 5).
// Dying out: a turn can be decades, so the Ice Age animals (cave lion, smilodon, mammoth, woolly rhinoceros) are placed half as
// often once any home civilisation reaches the Classical Age and not at all from the Medieval Age, when those still alive and out
// of your sight die off over a few turns. Wolves, bears and the animals added on 11 Dec stay for the whole game.
// Dens: a lair of dire wolves or hyenas on unclaimed land sends one animal out every few turns while fewer than a pack is near
// it, until a soldier walks onto it. Clearing a den pays nothing (the owner said no to hunting rewards); it stops the animals.
// Dens are saved in World.dens, which loads empty from older saves; they appear in any game with wild animals.
[Serializable] public class AnimalDen{public int id,kind,x,y;public bool seen;}
public static class DenRules{
 public const int From=12,Apart=10,ClearOf=7,Every=8,Pack=3,PackReach=5,PlaceOneIn=4,LandPerDen=500,MostDens=8,FadeOneIn=6;
 public static readonly int[] Kinds={3,7};
 // The fantasy world's dens are the barrow wolf's (FantasyCreatures.cs).
 public static string Den(int kind){return kind==7?"hyena den":kind==Fauna.PackKind?"barrow-wolf den":"wolf den";}
 public static string Beasts(int kind){return kind==7?"hyenas":kind==Fauna.PackKind?"barrow wolves":"dire wolves";}
 public static readonly int[] IceAge={0,1,4,5,6};
 // Percent of Ice Age spawns kept, by the most advanced home civilisation's age (Dawn, Classical); none after.
 public static readonly int[] IceAgeShare={100,50};
 public static int ShareAt(int era){return era>=0&&era<IceAgeShare.Length?IceAgeShare[era]:0;}
}
public partial class World {
 public List<AnimalDen> dens=new List<AnimalDen>();
 public int WildEra(){int e=0;for(int o=0;o<civCount;o++)if(!IsNativeNation(o))e=Math.Max(e,Era(o));return e;}
 public static bool IceAgeKind(int kind){return Array.IndexOf(DenRules.IceAge,kind)>=0;}
 // The kind actually placed: an Ice Age animal that the age no longer allows gives way to a living kind from the same pool.
 int LivingKind(int kind,int[] pool,Random r){
  if(!IceAgeKind(kind))return kind;int share=DenRules.ShareAt(WildEra());if(share>=100||share>0&&r.Next(100)<share)return kind;
  var rest=pool.Where(k=>!IceAgeKind(k)).ToArray();return rest.Length==0?kind:rest[r.Next(rest.Length)];
 }
 void IceAgeFades(Random r){
  if(animals==null||DenRules.ShareAt(WildEra())>0||!animals.Any(a=>IceAgeKind(a.kind)))return;
  animals.RemoveAll(a=>IceAgeKind(a.kind)&&!VisibleTo(0,a.x,a.y)&&r.Next(DenRules.FadeOneIn)==0);
  if(!animals.Any(a=>IceAgeKind(a.kind)))Note("The great beasts of the ice are seen no more: the last mammoths, woolly rhinoceroses and sabre-toothed cats have died out.");
 }
 public AnimalDen DenAt(int x,int y){if(dens==null)return null;for(int k=0;k<dens.Count;k++)if(dens[k].x==x&&dens[k].y==y)return dens[k];return null;}
 public int DenLimit(){if(!wildlife)return 0;AnimalLimit();return Math.Min(DenRules.MostDens,Math.Max(1,openLandCount/DenRules.LandPerDen));}
 public static string DenName(AnimalDen d){return DenRules.Den(d.kind);}
 public string DenLabel(AnimalDen d){string n=DenName(d);return char.ToUpper(n[0])+n.Substring(1)+" (sends out "+DenRules.Beasts(d.kind)+" until a soldier walks onto it)";}
 void DensTurn(Random r){
  if(dens==null)dens=new List<AnimalDen>();
  foreach(var d in dens){
   if(!d.seen&&VisibleTo(0,d.x,d.y)){d.seen=true;Note("Your scouts have found a "+DenName(d)+". It will keep sending out "+DenRules.Beasts(d.kind)+" until a soldier walks onto it and clears it.");}
   // Dens may lift the world a pack each above its animal limit and no further (review, 12 Dec 2026).
   if(animals.Count-AwayAnimalCount()>=AnimalLimit()+DenRules.Pack*dens.Count)continue;// the home map's animals only: the Depths' creatures have their own budget
   if((turn+d.id)%DenRules.Every!=0||animals.Count(a=>a.kind==d.kind&&Distance(a.x,a.y,d.x,d.y)<=DenRules.PackReach)>=DenRules.Pack)continue;
   steppingKind=d.kind;for(int k=0;k<6;k++){var n=Step(d.x,d.y,HexOr(k,true),HexOr(k,false));if(n!=null&&OpenToAnimal(n)){animals.Add(new Animal{id=nextId++,kind=d.kind,x=n.x,y=n.y});break;}}steppingKind=-1;}
  if(keepAnimalsFromSpawning||turn<DenRules.From||dens.Count>=DenLimit()||r.Next(DenRules.PlaceOneIn)!=0)return;
  int kind=FantasyLand?Fauna.PackKind:DenRules.Kinds[r.Next(DenRules.Kinds.Length)];var homes=AnimalCatalog.Homes[kind];
  for(int attempt=0;attempt<60;attempt++){
   var t=tiles[r.Next(mapHeight*Width)];if(!AnimalGround(t)||t.blight>0||t.owner>=0||t.resource!=0||t.village||t.ruin||t.oldSite>0||t.road||t.farm||t.mine||t.fort||t.terrain==7)continue;
   if(attempt<45&&!homes.Contains(t.terrain))continue;if(AnimalAt(t.x,t.y)!=null||dens.Any(d=>Distance(d.x,d.y,t.x,t.y)<DenRules.Apart))continue;
   if(camps!=null&&camps.Any(c=>Distance(c.x,c.y,t.x,t.y)<4))continue;
   if(units.Any(u=>Distance(u.x,u.y,t.x,t.y)<DenRules.ClearOf)||cities.Any(c=>Distance(c.x,c.y,t.x,t.y)<DenRules.ClearOf))continue;
   dens.Add(new AnimalDen{id=nextId++,kind=kind,x=t.x,y=t.y});return;}
 }
 // A soldier stepping onto a den clears it; anyone else passes by. Called once the step has really been taken, for the unit and
 // every unit moving with it, so a refused or failed move never clears a den and a civilian leading soldiers does.
 void ClearDenUnder(Unit u,int x,int y){
  if(!wildlife||dens==null||dens.Count==0||Power[u.type]<=0)return;var d=DenAt(x,y);if(d==null)return;dens.Remove(d);
  if(u.owner==0)Note("Your "+UnitNames[u.type]+" cleared the "+DenName(d)+". No more animals will come from it.");
  else if(d.seen)Note("The "+DenName(d)+" your scouts found has been cleared by "+NationName(u.owner)+".");
 }
 void ClearDensInBorders(){
  if(dens==null||dens.Count==0)return;
  foreach(var d in dens.ToList()){var t=At(d.x,d.y);if(t==null||t.owner<0)continue;dens.Remove(d);if(t.owner==0)Note("The "+DenName(d)+" inside your borders has been abandoned.");}
 }
 internal void DensTurnForChecks(){DensTurn(new Random(seed+turn));}
}
public partial class RealmGame {
 bool DenShown(Tile t,bool visible){if(!world.wildlife||world.dens==null||world.dens.Count==0)return false;var d=world.DenAt(t.x,t.y);return d!=null&&(visible||d.seen);}
 // The den on its tile, in front of the land and behind any unit standing there; dimmed when remembered under the fog.
 void DrawDenArt(int x,int y,float sx,float gy,float s,bool visible){
  if(world.dens==null||world.dens.Count==0)return;var d=world.DenAt(x,y);if(d==null||!(visible||d.seen))return;
  var tex=Art("animal-den");var keep=GUI.color;if(!visible)GUI.color=new Color(keep.r*.55f,keep.g*.55f,keep.b*.62f,keep.a);
  var r=new Rect(sx-25*s,gy-32*s,50*s,44*s);if(tex!=null)GUI.DrawTexture(r,tex,ScaleMode.ScaleToFit,true);else Fill(new Rect(sx-8*s,gy-10*s,16*s,10*s),new Color(.25f,.22f,.2f));
  GUI.color=keep;
 }
}
}
