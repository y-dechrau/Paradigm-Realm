using System;
using UnityEngine;

namespace ParadigmRealm
{
// The Magma fields of the Infernal Depths (owner, 1 Jan 2027: "the magma fields look like volcanoes, the tiles should be magma with
// some volcanoes"). Until then every tile of them was a volcano's cone on grey rock. Now the ground itself is molten rock with plates
// of dark crust lying on it, painted as the other lands are (LandGround.cs, SandGroundMap.cs): one whole tone to a pixel of the
// ground, never a blend. A cone stands only here and there in a field (MagmaCone). Drawing only; the rules are as they were.
public static class MagmaGround
{
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 // From the cooling edge of the melt to its white heart, and the crust from its shade to its light.
 static readonly uint[] Melt={C(142,34,18),C(196,58,20),C(232,94,24),C(250,138,36),C(255,184,62),C(255,222,118)};
 static readonly uint[] Crust={C(30,22,26),C(42,31,34),C(55,41,42),C(72,54,52)};
 static readonly uint Ember=C(96,30,22),Vein=C(178,54,22);
 public static readonly uint Mean=C(190,74,28),Bank=C(36,24,26);
 const double PlateW=64/4.0,PlateH=10;const int Sd=1700;
 public static uint Tone(double gx,double gy,double round)
 {
  double x=gx+(SandGround.Noise(gx,gy,64/5.0,7,Sd+1,round)-.5)*12+(SandGround.Noise(gx,gy,4,2.5,Sd+2,round)-.5)*3,y=gy+(SandGround.Noise(gx,gy,64/5.0,7,Sd+3,round)-.5)*7+(SandGround.Noise(gx,gy,4,2.5,Sd+4,round)-.5)*2;
  int cx=(int)Math.Floor(x/PlateW),cy=(int)Math.Floor(y/PlateH),n=round>0?(int)Math.Round(round/PlateW):0;double d1=99,d2=99,id=0;
  for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++)
  {
   int ix=cx+i,iy=cy+j,hx=n>0?((ix%n)+n)%n:ix;double ex=x/PlateW-(ix+.5+((iy&1)==0?.25:-.25)+(SandGround.Hash(hx,iy,Sd+5)-.5)*.7),ey=y/PlateH-(iy+.5+(SandGround.Hash(hx,iy,Sd+6)-.5)*.7),d=ex*ex+ey*ey;
   if(d<d1){d2=d1;d1=d;id=SandGround.Hash(hx,iy,Sd+7);}else if(d<d2)d2=d;
  }
  // How hot the place is: between cool plates the melt is a seam, in a hot place it is a pool with little crust left on it.
  double gap=(Math.Sqrt(d2)-Math.Sqrt(d1))*PlateH,heat=SandGround.Noise(gx,gy,64,30,Sd+8,round)*.55+SandGround.Noise(gx,gy,64/3.0,12,Sd+9,round)*.45,wide=1.3+6.5*SandGround.Smooth((heat-.36)/.38);
  if(gap<wide)
  {
   double flow=SandGround.Noise(x,y,64/4.0,3.4,Sd+10,round)*.6+SandGround.Noise(x,y,64/12.0,1.8,Sd+11,round)*.4,v=(1-gap/wide)*.5+flow*.6+(SandGround.Ragged(gx,gy,round)-.5)*.06;
   return Melt[v<.24?0:v<.4?1:v<.58?2:v<.76?3:v<.92?4:5];
  }
  if(gap-wide<.8)return Ember;
  double crack=Math.Abs(SandGround.Noise(x,y,64/6.0,5,Sd+12,round)-.5);if(crack<.018&&gap-wide<4.5)return Vein;
  double face=SandGround.Noise(gx,gy,64/8.0,3.5,Sd+13,round)*.7+SandGround.Noise(gx,gy,3.2,1.6,Sd+14,round)*.3;int tone=(id<.35?1:2)+(face>.66?1:face<.34?-1:0);return Crust[tone<0?0:tone>3?3:tone];
 }
}
public partial class RealmGame
{
 // Whether a volcano stands on this tile of a magma field: the one whose number is the highest of all the magma within two tiles, so that
 // volcanoes keep apart and most fields of three tiles or more have one; a lone tile or a pair is magma only. Worked out from the map,
 // which never changes here, once for each tile; nothing is saved.
 readonly System.Collections.Generic.Dictionary<int,bool> magmaCones=new System.Collections.Generic.Dictionary<int,bool>();World magmaConesWorld;
 internal bool MagmaCone(Tile t)
 {
  if(t==null||t.terrain!=Infernal.Magma||t.realm!=Infernal.Realm||t.gateLink>0)return false;if(magmaConesWorld!=world){magmaCones.Clear();magmaConesWorld=world;}
  int cell=t.y*world.Width+t.x;bool cone;if(!magmaCones.TryGetValue(cell,out cone)){cone=MagmaConeAt(t);magmaCones[cell]=cone;}return cone;
 }
 bool MagmaConeAt(Tile t)
 {
  int mine=LookHash(t.x,t.y,1717),beside=0;Tile other=null;
  for(int k=0;k<6;k++)
  {
   var n=world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);if(n==null)continue;if(n.realm==t.realm&&n.terrain==Infernal.Magma){beside++;other=n;}
   for(int m=-1;m<6;m++){var q=m<0?n:world.Step(n.x,n.y,World.HexDi[m],World.HexDj[m]);if(q==null||q==t||q.realm!=t.realm||q.terrain!=Infernal.Magma)continue;int its=LookHash(q.x,q.y,1717);if(its>mine||its==mine&&(q.y<t.y||q.y==t.y&&q.x<t.x))return false;}
  }
  return beside>=2||beside==1&&MagmaBeside(other)>=2;
 }
 int MagmaBeside(Tile t){int c=0;for(int k=0;k<6;k++){var n=world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);if(n!=null&&n.realm==t.realm&&n.terrain==Infernal.Magma)c++;}return c;}
 // The melt is alive: slow swells of light, a bubble that rises and bursts, sparks, and now and then a breath of smoke.
 void MagmaLife(Tile t,float sx,float gy,float s)
 {
  if(ambientLevel<1)return;var g=new Rect(sx-24*s,gy-13*s,48*s,26*s);float life;int turn;
  for(int m=0;m<2;m++)if(Cycle(t,171+m,5.5f,.8f,out life,out turn)){var p=Spot(t,turn,m+40,g);float w=(15+5*Swell(life))*s;Put("dot",p.x,p.y,w,w*.5f,new Color(1f,.55f,.14f),Swell(life)*.34f);}
  for(int m=0;m<(ambientLevel==2?2:1);m++)if(Cycle(t,175+m,3.8f,.3f,out life,out turn)){var p=Spot(t,turn,m+44,g);float w=(2+5*life)*s;Put(life<.6f?"dot":"arc",p.x,p.y,w,w*.6f,new Color(1f,.9f,.5f),(1-life*.6f)*.85f);}
  for(int m=0;m<(ambientLevel==2?3:2);m++)if(Cycle(t,179+m,2.9f,.55f,out life,out turn)){var p=Spot(t,turn,m+48,g);float h=(7+8*H01(turn,m,t.x))*s;PutHigh(AmbientMark("dot"),p.x+Mathf.Sin(life*5+m)*1.6f*s,p.y-h*life,1.4f*s,1.4f*s,Color.Lerp(new Color(1f,.84f,.36f),new Color(1f,.3f,.08f),life),1-life);}
  if(Cycle(t,183,11,.4f,out life,out turn)){var p=Spot(t,turn,52,g);float w=(8+9*life)*s;PutHigh(AmbientMark("mist"),p.x+life*6*s,p.y-(2+15*life)*s,w,w*.6f,new Color(.42f,.37f,.36f),Swell(life)*.4f);}
  CountLife(17);
 }
}
}
