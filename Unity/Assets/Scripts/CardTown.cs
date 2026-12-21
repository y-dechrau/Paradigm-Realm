using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The selected town's card (owner, 21 Dec 2026: "the picture of the city in the bottom left of the screen does not represent the
// city itself"): the card shows the very picture the map draws for that town, by its size, walls and people, whole and unstretched,
// standing on the card's ground. The old drawn castle is kept only for a town whose art is missing.
public partial class RealmGame {
 void DrawCardTown(City c,Rect box)
 {
  var art=LookOnMap?LookTownArt(c):null;
  if(art==null){GUI.DrawTexture(box,SettlementTexture(CityVisualEra(c.owner),c.pop,SettlementFlags(c),c.id),ScaleMode.ScaleToFit,true);return;}
  float room=box.width-12,tall=box.height-10,scale=Mathf.Min(room/art.width,tall/art.height);float w=art.width*scale,h=art.height*scale;
  var r=new Rect(box.x+(box.width-w)/2,box.yMax-4-h,w,h);
  var keep=GUI.color;GUI.color=new Color(0,0,0,.4f);GUI.DrawTexture(new Rect(r.x+w*.04f,r.yMax-w*.2f,w*.96f,w*.22f),IsoPicture(4,8,0));GUI.color=keep;
  DrawSharp(r,art);
 }
 // How the town is joined, worked out once a second at most (it searches the roads).
 string cardJoin="";int cardJoinCity=-1,cardJoinTurn=-1;float cardJoinAt=-99;World cardJoinWorld;
 string CardJoinLine(City c){float now=Time.realtimeSinceStartup;if(cardJoinWorld!=world||cardJoinCity!=c.id||cardJoinTurn!=world.turn||now-cardJoinAt>1f||now<cardJoinAt){cardJoin=world.JoinLine(c);cardJoinWorld=world;cardJoinCity=c.id;cardJoinTurn=world.turn;cardJoinAt=now;}return cardJoin;}
 // Why a worker in a town cannot be told to lay the road into it, kept the same way.
 string townRoadWhy="";long townRoadKey=-1;float townRoadAt=-99;
 string TownRoadWhy(Unit u){float now=Time.realtimeSinceStartup;long key=((long)u.id*4001+world.turn)*8191+u.y*world.Width+u.x;if(townRoadKey!=key||now-townRoadAt>2f||now<townRoadAt){townRoadWhy=world.TownRoadReason(u);townRoadKey=key;townRoadAt=now;}return townRoadWhy;}
 // The world last looked at besides home, for the quick button (RealmsUI.cs DrawRealmBanner).
 int lastOtherRealm,quickRealm;float quickRealmAt=-99;World quickRealmWorld;
 int QuickRealm(){float now=Time.realtimeSinceStartup;if(quickRealmWorld!=world||now-quickRealmAt>1f||now<quickRealmAt){quickRealm=FindQuickRealm();quickRealmWorld=world;quickRealmAt=now;}return quickRealm;}
 int FindQuickRealm(){
  if(world==null)return 0;if(lastOtherRealm>0&&lastOtherRealm<=World.RealmCount&&world.RealmDiscovered(0,lastOtherRealm))return lastOtherRealm;
  int first=0;for(int r=1;r<=World.RealmCount;r++){if(!world.RealmDiscovered(0,r))continue;if(first==0)first=r;if(world.units.Any(u=>u.owner==0&&world.RealmOf(u.x,u.y)==r)||world.cities.Any(c=>c.owner==0&&world.RealmOf(c.x,c.y)==r))return r;}
  return first;}
}
}
