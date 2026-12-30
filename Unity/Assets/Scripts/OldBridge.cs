using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// The great bridges of the old world (owner order, 29 Dec 2026: "the highways sprite should not overlap water. unless its the remnants of
// an ancient mega bridge, or an ancient dam"). A highway ends at the shore (OldRoadGround.Site.land); where its line runs straight on
// into a sea, a lake or a river, what is left of a bridge stands in the water: the same two carriageways on piers, a pair of broken
// towers over them, and bare piers further out. With highway on both shores it reaches out from both and the middle has fallen. All of it
// is concrete: cables and steel would not have lasted a thousand years. Drawing only: no rule reads it, ships pass and nobody
// crosses on it. Whole tones, no blends; painted once for each way it can run. No Unity types in Paint.
public static class OldBridge {
 public const int Left=52,Up=66,Wide=104,High=106,Fine=2;// the picture in design pixels round the middle of the water's tile, and its pixels to one of them
 const double Edge=12.9,Shore=-46,Thick=4,Deep=14;
 static readonly double[] Ax={1,.5,-.5},Ay={0,.8660254,.8660254};
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 static readonly uint Face=C(108,99,83),FaceDark=C(82,75,63),Lit=C(150,142,122),Pier=C(124,115,97),PierDark=C(88,80,67),Gap=C(60,54,45),Foam=C(214,236,236),Moss=C(84,118,58),MossLit=C(120,152,74),Tower=C(158,150,130),TowerLit=C(186,178,155),TowerDark=C(112,103,86);
 // way: from the land out over the water (World.HexDi); both: highway on the far shore too.
 public static uint[] Paint(int way,bool both,int variant)
 {
  int w=Wide*Fine,h=High*Fine,a=way%3;var o=new uint[w*h];double slant=a==0?OldRoadGround.Level:OldRoadGround.Slant,turn=way<3?1:-1;
  var road=new OldRoadGround.Site{col=variant*3,row=0,width=0,axes=1<<a,arms=63,terrain=0,scale=Fine,reach=60};double ox=road.col*64;
  double stop=both?-6:9;var towers=both?new[]{-19.0,19.0}:new[]{-6.0};
  // Where a place of the picture lies along the bridge (from the land outwards) and across it.
  Func<double,double,double[]> at=(x,y)=>{double gy=y*slant;return new[]{(x*Ax[a]+gy*Ay[a])*turn,-x*Ay[a]+gy*Ax[a]};};
  Func<double,double,double[]> spot=(d,v)=>{double u=d*turn;return new[]{u*Ax[a]-v*Ay[a],(u*Ay[a]+v*Ax[a])/slant};};
  Func<double,double,double> gone=(d,v)=>(SandGround.Hash((int)Math.Floor(v/3.4)+variant*31,d>0?7:3,1601)-.5)*9+(v>0?3:-3);/* it broke off in steps */
  Func<double,double,int> deck=(x,y)=>
  {
   var p=at(x,y);double d=p[0],v=p[1];if(both&&d>0)d=-d;if(Math.Abs(v)>Edge||d<Shore||d>stop+gone(p[0],v))return 0;
   int k=OldRoadGround.Kind(road,a,SandGround.Snap(ox+x),SandGround.Snap(y),ox,0,0);return k>=1&&k<=7?k:0;
  };
  // The piers: under the deck, and further out with nothing left on them.
  var piers=new List<double>{-27,-13,1};if(both)piers=new List<double>{-27,-13,13,27};else{piers.Add(18);piers.Add(31);}
  Func<double,double,bool> foot=(x,y)=>{var p=at(x,y);if(Math.Abs(p[1])>9.6)return false;foreach(double d in piers)if(Math.Abs(p[0]-d)<2.1)return true;return false;};
  Func<double,double,double> thick=(x,y)=>{var p=at(x,y);double d=both&&p[0]>0?-p[0]:p[0];return Thick*Math.Max(0,Math.Min(1,(d-Shore)/14));};/* it rises from the road on the shore */
  for(int py=0;py<h;py++)for(int px=0;px<w;px++)
  {
   double x=(px+.5)/Fine-Left,y=(py+.5)/Fine-Up;uint c=0;int k=deck(x,y);
   if(k!=0)c=OldRoadGround.Tones(k);
   else
   {
    for(double up=.5;up<=Thick&&c==0;up+=.5)if(deck(x,y-up)!=0&&up<=thick(x,y-up))c=up<1?Lit:up<3?Face:FaceDark;
    if(c==0)for(double up=0;up<=Deep;up+=.5)
    {
     if(!foot(x,y-up))continue;var p=at(x,y-up);double near=both?Math.Abs(p[0]):p[0];bool bare=!both&&near>stop+6;if(bare&&up<5+SandGround.Hash((int)p[0],variant,1605)*4)continue;
     if(both&&near<6)continue;bool top=bare&&!foot(x,y-up+5.5);c=up>Deep-1?!both&&p[0]>-8&&SandGround.Hash(px/2,py,1603)<.7?Foam/* surf only where the sea is sure to be */:PierDark:up>Deep-3?Moss:foot(x+1.5,y-up)?foot(x-1,y-up)?Pier:Lit:PierDark;break;
    }
   }
   if(c!=0)o[py*w+px]=c;
  }
  // The towers: two legs and what is left of the beams between them. The far leg stands behind the deck, the near one before it.
  foreach(double d in towers)
  {
   var p=spot(d,-Edge-.6);var q=spot(d,Edge+.6);if(p[1]>q[1]){var s=p;p=q;q=s;}double tallFar=31-SandGround.Hash(variant,(int)d+40,1607)*7,tallNear=24+SandGround.Hash(variant,(int)d+80,1609)*8;
   Action<double[],double,bool> leg=(b,tall,before)=>
   {
    for(double ly=-tall;ly<=(before?Deep-2:0);ly+=.5)for(double lx=-2.6;lx<2.6;lx+=.5)
    {
     double ragged=SandGround.Hash((int)Math.Floor(lx*1.2)+90,(int)(b[0]*3)+variant,1611)*5;if(ly<-tall+ragged)continue;int qx=(int)Math.Floor((b[0]+lx+Left)*Fine),qy=(int)Math.Floor((b[1]+ly+Up)*Fine);if(qx<0||qy<0||qx>=w||qy>=h)continue;
     uint c=lx<-1.5?TowerLit:lx>1.2?TowerDark:Tower;double seam=(ly+60)%7;if(seam<.5)c=PierDark;double worn=SandGround.Noise(qx,qy,5,4,1613+variant,0);if(worn>.78)c=TowerDark;if(ly>-5&&worn<.36||ly<-tall+ragged+2&&worn<.45)c=worn<.24?MossLit:Moss;
     if(before&&ly>Deep-3)c=!both&&SandGround.Hash(qx/2,qy,1603)<.7?Foam:PierDark;if(!before&&o[qy*w+qx]!=0&&ly>-1)continue;o[qy*w+qx]=c;
    }
   };
   Action<double,double,double> beam=(up,from,to)=>
   {
    for(double t=from;t<=to;t+=.01)for(double e=-1.6;e<1.6;e+=.5){double bx=p[0]+(q[0]-p[0])*t,by=p[1]+(q[1]-p[1])*t-up+e;int qx=(int)Math.Floor((bx+Left)*Fine),qy=(int)Math.Floor((by+Up)*Fine);if(qx>=0&&qy>=0&&qx<w&&qy<h)o[qy*w+qx]=e<-1?TowerLit:e>.6?TowerDark:Tower;}
   };
   leg(p,tallFar,false);if(a!=0){beam(19,0,1);beam(11,0,(variant&1)==0?.42:.3);}else beam(19,0,1);leg(q,tallNear,true);
  }
  // A thin dark line round it, as the towns and soldiers have, or it melts into the water.
  var done=(uint[])o.Clone();for(int py=1;py<h-1;py++)for(int px=1;px<w-1;px++)if(o[py*w+px]==0){double x=(px+.5)/Fine-Left,y=(py+.5)/Fine-Up,d=at(x,y)[0];if(both&&d>0)d=-d;if(d>-34&&(Solid(o[py*w+px-1])||Solid(o[py*w+px+1])||Solid(o[(py-1)*w+px])||Solid(o[(py+1)*w+px])))done[py*w+px]=Gap;}
  return done;
 }
 static bool Solid(uint c){return c!=0&&c!=Foam;}
}
public partial class World {
 // A town as the player knows it: one founded out of sight must not betray itself by taking the bridge away.
 bool BridgeCity(Tile w){return Visible(w.x,w.y)?CityCentres().Contains(w.y*Width+w.x):!string.IsNullOrEmpty(w.rememberedCity);}
 // The ways (HexDi) in which a highway runs from its shore out over this water; known is the tile as the player knows it.
 public int OldBridgeWays(Tile w,Tile known)
 {
  if(w==null||known==null||!known.seen||known.realm!=0&&w.realm!=0||FantasyLand||!hexGrid||w.gateLink!=0||known.road||known.farm||!(IsWater(known.terrain)||known.terrain==7)||known.terrain==7&&BridgeCity(w))return 0;
  int ways=0;for(int k=0;k<6;k++){var a=Step(w.x,w.y,HexDi[(k+3)%6],HexDj[(k+3)%6]);if(a==null||!a.seen||(a.oldWay>>(k%3)&1)==0||!OldRoadShown(a,KnownTile(a)))continue;ways|=1<<k;}
  for(int k=0;k<6;k++)if((ways>>k&1)!=0){int both=(ways>>((k+3)%6)&1)!=0?1<<((k+3)%6):0;return 1<<k|both;}/* one line only */
  return 0;
 }
}
public partial class RealmGame {
 readonly Dictionary<int,Texture2D> oldBridges=new Dictionary<int,Texture2D>();internal int oldBridgesDrawn;
 bool OldBridgeAside(int k,bool both,int variant,out uint[] px){return Aside("bridge/"+k+both+variant,()=>OldBridge.Paint(k,both,variant),out px);}
 void DrawOldBridge(Tile source,Tile t,float sx,float sy,float s)
 {
  if(!world.Hex||source.realm!=0||Event.current.type!=EventType.Repaint||!PixelArt.IsWater(t.terrain)&&t.terrain!=7)return;int ways=world.OldBridgeWays(source,t);if(ways==0)return;
  int k=0;while((ways>>k&1)==0)k++;bool both=(ways>>k)>1;if(t.terrain==7){int river=RiverMaskOf(source);if((river>>k&1)!=0&&(river>>((k+3)%6)&1)!=0)return;}/* the river runs the same way: there was nothing to cross */
  int variant=(source.x*7+source.y*5)&1,key=k*4+(both?2:0)+variant;Texture2D art;if(!oldBridges.TryGetValue(key,out art)||art==null)
  {
   // Painting one takes 80 ms, so on the map a worker thread does it (30 Dec 2026).
   uint[] px;roadLazy=compositeBudgetOn;bool there;PaceIn(17);try{there=OldBridgeAside(k,both,variant,out px);}finally{roadLazy=false;PaceOut();}if(!there)return;
   var cv=new PixelCanvas(OldBridge.Wide*OldBridge.Fine,OldBridge.High*OldBridge.Fine);Array.Copy(px,cv.p,cv.p.Length);art=PixelTexture(cv);themeTextures.Add(art);oldBridges[key]=art;}
  DrawSharp(new Rect(sx-OldBridge.Left*s,sy-OldBridge.Up*s,OldBridge.Wide*s,OldBridge.High*s),art);oldBridgesDrawn++;
 }
}
}
