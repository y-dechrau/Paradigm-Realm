using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// The fantasy world moves (owner, 19 Dec 2026: "just like earth the biomes need to feel alive, subtle movements"). The same
// rules as AmbientTerrain.cs: nothing is kept, everything is worked out from the place and the clock while a tile in sight is
// drawn, and nothing in the rules reads it. No weather: what moves belongs to the plants, the water and the stone
// (spores rising from a mushroom wood, a slow glow under its caps, lantern motes, frost glitter beside the trees it falls
// from, wandering marsh lights, stars on the water, light running over crystal).
public partial class RealmGame {
 static readonly Color FaeViolet=new Color(.86f,.66f,1f),FaeSilver=new Color(.9f,.95f,1f),FaeLilac=new Color(.82f,.7f,.96f),FaeTeal=new Color(.5f,1f,.92f),FaeGold=new Color(1f,.86f,.5f),FaeIce=new Color(.8f,.93f,1f),FaeRose=new Color(1f,.9f,.94f),FaeBlue=new Color(.7f,.78f,1f);
 // Small lights that rise a little way, sway and go out.
 void Motes(Tile t,Rect g,float s,Color c,int n,float rise,int what){
  for(int m=0;m<n;m++){float life;int turn;if(!Cycle(t,what+m,5.5f,.7f,out life,out turn))continue;var p=Spot(t,turn,what+m,g,.9f);float x=p.x+Mathf.Sin(life*6+m)*2.2f*s,y=p.y-life*rise*s,k=Swell(life);
   PutRow("glow",x,y,5.5f*s,5.5f*s,c,k*.3f);PutRow("dot",x,y,1.5f*s,1.5f*s,c,k*.95f);CountLife(t.terrain);}}
 // A soft light that breathes: always there, slowly brighter and dimmer.
 void Pulse(Tile t,float x,float y,float w,float h,Color c,float strength){
  float beat=.5f+.5f*Mathf.Sin(ambientNow*(.55f+.3f*H01(t.x,t.y,131))+H01(t.y,t.x,133)*6.28f);PutRow("glow",x,y,w,h,c,strength*(.35f+.65f*beat));CountLife(t.terrain);}
 // A marsh light: it comes up, wanders over the water and sinks.
 void MarshLight(Tile t,Rect g,float s,Color c){
  float life;int turn;if(!Cycle(t,141,11f,.62f,out life,out turn))return;var p=Spot(t,turn,143,g,.6f);float x=p.x+Mathf.Sin(life*5.2f)*7*s,y=p.y-5*s+Mathf.Cos(life*3.3f)*3*s,k=Swell(life);
  PutRow("glow",x,y,9*s,9*s,c,k*.42f);PutRow("dot",x,y,2.1f*s,2.1f*s,Color.white,k*.9f);CountLife(t.terrain);}
 void FantasyGroundLife(Tile t,int i,int j,Rect g,float sx,float sy,float s,bool built,bool close,Vector2 place){
  switch(t.terrain){
   case 0:if(!t.farm){Grass(t,i,j,g,s,new Color(.42f,.84f,.68f),close?9:5);Motes(t,g,s,FaeGold,close?2:1,9,151);if(close&&!built)Butterfly(t,g,s);}break;
   case 2:Motes(t,g,s,FaeLilac,close?2:1,6,157);break;
   case 3:if(!t.farm){Glints(t,g,s,FaeRose,close?3:2,.85f);Devil(t,s,g,FaeRose);}break;
   case 10:Glints(t,g,s,FaeBlue,close?4:2,.95f);Pulse(t,g.center.x,g.center.y,34*s,20*s,FaeBlue,.16f);break;
   case 8:Grass(t,i,j,g,s,new Color(.7f,.84f,.9f),close?5:3);Glints(t,g,s,FaeIce,1,.7f);break;
   case 14:Glints(t,g,s,FaeIce,close?3:2,.95f);Pulse(t,g.center.x,g.center.y,40*s,22*s,FaeTeal,.1f);break;
   case 15:Glints(t,g,s,FaeIce,2,.9f);break;
   case 16:if(!t.farm){Grass(t,i,j,g,s,new Color(.96f,.7f,.36f),close?9:5);Motes(t,g,s,FaeGold,1,7,153);}break;
   case 20:if(!t.farm){Grass(t,i,j,g,s,new Color(.78f,.62f,.92f),close?8:4);Motes(t,g,s,FaeLilac,close?2:1,5,155);}break;
   case 4:{int n=close?3:2;for(int m=0;m<n;m++){float life;int turn;if(!Cycle(t,41+m,5.4f,.5f,out life,out turn))continue;var p=Spot(t,turn,m,g,.85f);float k=Swell(life),w=(4.5f+5.5f*k)*s,run=(life-.5f)*7*s;Put("arc",p.x+run,p.y+run*.3f-k*s,w,w*.36f,FaeSilver,k*.5f);CountLife(4);}
    Glints(t,g,s,FaeSilver,close?3:2,.8f);Flock(t,sx,sy,s,LifeWhite,.03f,6f);break;}
   case 6:Ripples(t,g,s,FaeSilver,6.5f,.5f);Glints(t,g,s,FaeLilac,close?3:2,.75f);CatsPaw(t,place,g,s);break;
   case 12:Glints(t,g,s,FaeTeal,close?4:2,.85f);Pulse(t,g.center.x,g.center.y,36*s,20*s,FaeTeal,.14f);Fish(t,g,s);break;
   case 7:StreamMarks(t,g,s);if(!t.farm)Grass(t,i,j,g,s,new Color(.42f,.84f,.68f),close?4:2);break;
   case 9:Bubbles(t,g,s);MarshLight(t,g,s,FaeTeal);break;
   case 19:Ripples(t,g,s,FaeSilver,7f,.4f);MarshLight(t,g,s,FaeGold);break;
   case 18:Spray(t,g,s);Glints(t,g,s,FaeBlue,1,.6f);break;}}
 void FantasyAirLife(Rect r,Tile t,int i,int j,float s,float cx,float foot,Rect g){
  var crown=new Rect(r.x+r.width*.14f,r.y+r.height*.28f,r.width*.72f,r.height*.46f);
  switch(t.terrain){
   case 1:{int kind=World.FantasyWoodAt(t.x,t.y);var c=kind==0?FaeViolet:kind==1?FaeSilver:FaeLilac;Motes(t,crown,s,c,ambientLevel==2?3:2,13,161);if(kind==0)Pulse(t,cx,r.y+r.height*.58f,40*s,22*s,FaeViolet,.2f);break;}
   case 11:Pulse(t,cx,r.y+r.height*.5f,44*s,26*s,FaeTeal,.26f);Motes(t,crown,s,FaeTeal,ambientLevel==2?3:2,10,163);
    {float life;int turn;if(Cycle(t,93,10,.6f,out life,out turn)){float w=(16+12*life)*s;PutRow("mist",cx+(H01(turn,t.x,t.y)-.5f)*18*s+life*6*s,r.y+r.height*(.52f-.22f*life),w,w*.4f,FaeTeal,Swell(life)*.3f);}}break;
   case 13:{float life;int turn;if(Cycle(t,95,6.2f,.34f,out life,out turn)){float x=r.x+r.width*(.2f+.6f*H01(turn,t.x,t.y)),y=r.y+r.height*(.3f+.25f*H01(turn,t.y,1));for(int d=0;d<5;d++)PutRow("dot",x+(H01(turn,d,1)-.5f)*6*s,y+(life*10+H01(d,turn,2)*4)*s,1.4f*s,1.4f*s,FaeIce,(1-life)*.95f);CountLife(13);}Glints(t,crown,s,FaeIce,2,.85f);break;}
   case 9:{float life;int turn;if(Cycle(t,101,11,.7f,out life,out turn)){float w=30*s;PutRow("mist",cx+(life-.5f)*16*s,foot-4*s,w,w*.34f,FaeTeal,Swell(life)*.26f);CountLife(9);}break;}
   case 19:Motes(t,crown,s,FaeGold,2,9,165);break;
   case 5:Glints(t,new Rect(r.x+r.width*.2f,r.y+r.height*.12f,r.width*.6f,r.height*.5f),s,FaeBlue,ambientLevel==2?3:2,.95f);Pulse(t,cx,r.y+r.height*.42f,r.width*.5f,r.height*.3f,FaeBlue,.1f);Hawk(t,cx,foot-8*s,s,.06f);break;}}
}
}
