using System;
using UnityEngine;

namespace ParadigmRealm
{
// The ground of the Infernal Depths (owner, 1 Jan 2027, with four pictures: "i dont think that the demon world looks like a hellscape").
// Until then it was the Earth's ground in other tones: turquoise fens, mustard flats, brown plains. Now each land there has a ground of
// its own, painted like all the others (one whole tone to a pixel of the ground; no blend, no soft shade), and what the pictures have in
// common holds it together: nearly black rock, lit from below. Cinder plains are charred crust with glowing cracks; the floor of the
// Bloodroot forest is ropes of something like sinew with fire in the folds; the Brimstone flats are scorched plates under a crust of
// sulphur; the Soulfen is a field of skulls round pools of blood; the Obsidian ridges are black glass. Colours kept apart in hue and
// brightness, so that a player still tells them at a glance. The magma (MagmaFields.cs) stays the brightest thing there.
// No Unity types in HellGround: it runs on the painters' threads and holds only read-only tables.
public static class HellGround
{
 public const int Ash=1,Sinew=2,Sulphur=3,Skulls=4,Glass=5;
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 static double N(double gx,double gy,double sx,double sy,int s,double round){return SandGround.Noise(gx,gy,sx,sy,1800+s,round);}
 // Which of them a painted kind of land is there.
 public static int Of(int kind)
 {
  switch(kind){case LandGround.Wood:case LandGround.Jungle:case LandGround.Snowwood:return Sinew;case 0:case LandGround.Waste:return Sulphur;case LandGround.Bog:case LandGround.Mangrove:return Skulls;
   case LandGround.Downs:case LandGround.Peak:case LandGround.Crag:case LandGround.Ice:return Glass;default:return Ash;}
 }
 static readonly uint[] AshTone={C(20,14,15),C(31,22,22),C(43,30,28),C(57,39,35),C(74,51,44)},SinewTone={C(26,10,14),C(44,16,20),C(66,25,27),C(90,36,35),C(118,52,46)},
  SulphurTone={C(34,25,18),C(50,37,24),C(70,52,30),C(132,100,38),C(170,134,50),C(204,170,76)},Bone={C(64,46,42),C(98,76,64),C(132,108,88),C(162,138,112),C(188,166,136)},
  GlassTone={C(14,15,22),C(23,25,34),C(33,37,48),C(48,54,68),C(82,92,110)},Blood={C(60,8,12),C(92,12,16),C(128,22,20),C(170,44,32)};
 static readonly uint Fire=C(244,128,36),Glow=C(206,70,24),Coal=C(128,34,20),Scorch=C(70,26,22),Black=C(12,8,10),Socket=C(22,12,14);
 public static readonly uint Bank=C(16,10,12);
 // The colour of a land from far off: the small map, and what lies under the painted ground.
 public static uint Flat(int terrain)
 {
  if(terrain==17)return MagmaGround.Mean;if(terrain==5)return C(40,32,36);int kind=terrain==2?LandGround.Downs:terrain==3?0:LandGround.Kind(terrain);switch(Of(kind)){case Sinew:return C(84,26,30);case Sulphur:return C(122,94,38);case Skulls:return C(128,104,86);case Glass:return C(38,44,58);default:return C(44,31,29);}
 }
 public static uint Tone(int kind,double gx,double gy,double round,bool fine)
 {
  switch(Of(kind)){case Sinew:return Ropes(gx,gy,round);case Sulphur:return Brim(gx,gy,round);case Skulls:return Heap(gx,gy,round);case Glass:return Shard(gx,gy,round);default:return Char(gx,gy,round);}
 }
 // Uneven plates: how far a place is from the crack between the two nearest (design pixels), and the nearest one's own number.
 static void Plates(double gx,double gy,double round,double pw,double ph,int sd,double push,out double gap,out double id)
 {
  double x=gx+(N(gx,gy,64/5.0,7,sd,round)-.5)*pw*push+(N(gx,gy,4,2.5,sd+1,round)-.5)*3,y=gy+(N(gx,gy,64/5.0,7,sd+2,round)-.5)*ph*push+(N(gx,gy,4,2.5,sd+3,round)-.5)*2;
  int cx=(int)Math.Floor(x/pw),cy=(int)Math.Floor(y/ph),n=round>0?(int)Math.Round(round/pw):0;double d1=99,d2=99;id=0;
  for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++)
  {
   int ix=cx+i,iy=cy+j,hx=n>0?((ix%n)+n)%n:ix;double ex=x/pw-(ix+.5+((iy&1)==0?.25:-.25)+(SandGround.Hash(hx,iy,1800+sd+4)-.5)*.7),ey=y/ph-(iy+.5+(SandGround.Hash(hx,iy,1800+sd+5)-.5)*.7),d=ex*ex+ey*ey;
   if(d<d1){d2=d1;d1=d;id=SandGround.Hash(hx,iy,1800+sd+6);}else if(d<d2)d2=d;
  }
  gap=(Math.Sqrt(d2)-Math.Sqrt(d1))*ph;
 }
 // How much fire lies under a place, 0 to 1: broad, so that whole stretches are cold and others glow.
 static double Heat(double gx,double gy,double round){return N(gx,gy,64*1.25,40,90,round)*.6+N(gx,gy,64/3.0,13,91,round)*.4;}
 static uint Crack(double heat){return heat>.66?Fire:heat>.56?Glow:heat>.45?Coal:Black;}
 static uint Char(double gx,double gy,double round)
 {
  double gap,id,heat=Heat(gx,gy,round);Plates(gx,gy,round,64/6.0,7,100,.8,out gap,out id);double w=heat>.6?.85:.6;
  if(gap<w)return Crack(heat);if(gap<w+.7&&heat>.58)return Scorch;
  double face=N(gx,gy,64/8.0,3.5,108,round)*.65+N(gx,gy,2.6,1.4,109,round)*.35;int tone=(id<.3?1:id<.8?2:3)+(face>.64?1:face<.36?-1:0);return AshTone[tone<0?0:tone>4?4:tone];
 }
 static uint Ropes(double gx,double gy,double round)
 {
  double x=gx+(N(gx,gy,64/3.0,14,120,round)-.5)*40,y=gy+(N(gx,gy,64/3.0,14,121,round)-.5)*26,v=N(x,y,64/2.0,16,122,round)*7+N(gx,gy,8,4,123,round)*.5,f=v-Math.Floor(v),heat=Heat(gx,gy,round);
  if(f<.11)return heat>.6?(f<.05?Fire:Glow):heat>.47?(f<.06?Glow:Coal):heat>.38&&f<.06?Coal:SinewTone[0];
  double back=1-Math.Abs(f-.52)/.45+(N(gx,gy,2.6,1.4,124,round)-.5)*.35;return SinewTone[back<.22?0:back<.5?1:back<.76?2:back<.98?3:4];
 }
 static uint Brim(double gx,double gy,double round)
 {
  double gap,id,heat=Heat(gx,gy,round);Plates(gx,gy,round,64/5.0,8,140,.7,out gap,out id);if(gap<.7)return heat>.5?Crack(heat):Black;
  double crust=N(gx,gy,64/2.0,15,148,round)*.5+N(gx,gy,8,4.5,149,round)*.35+N(gx,gy,3,1.6,150,round)*.15,face=N(gx,gy,64/8.0,3.5,151,round)*.6+N(gx,gy,2.6,1.4,152,round)*.4;
  if(crust>.55)return SulphurTone[crust>.67&&face>.5?5:crust>.6?4:3];int tone=(id<.4?0:1)+(face>.56?1:0);return SulphurTone[tone];
 }
 static uint Shard(double gx,double gy,double round)
 {
  double gap,id,heat=Heat(gx,gy,round);Plates(gx,gy,round,64/4.0,11,160,.5,out gap,out id);if(gap<.55)return heat>.55?Crack(heat-.03):Black;
  // Each shard is cut in flat faces; the light catches the upper edge of some.
  double lean=round>0?Math.Round(round/14)*7/round:.5/* a whole number of stripes round the world */,cut=gx*lean+gy*(id<.5?1:-1)*1.1+id*37+(N(gx,gy,8,5,168,round)-.5)*5,f=cut/7-Math.Floor(cut/7);int tone=f<.32?1:f<.7?2:id>.6?3:1;if(gap<1.3&&id>.45&&f>.45)tone=4;else if(f>.66&&f<.72)tone=3;return GlassTone[tone];
 }
 // A field of skulls, row behind row, the nearer ones over those behind; fire or blood shows where there are none.
 const double SW=64/11.0,SH=3.6;
 static uint Heap(double gx,double gy,double round)
 {
  double pool=N(gx,gy,64/2.0,15,180,round)*.7+N(gx,gy,8,5,181,round)*.3;
  if(pool>.64){if(pool<.655)return Black;double w=N(gx,gy,10,2.2,182,round)*.7+N(gx,gy,4,1.2,183,round)*.3;return Blood[w>.7?3:w>.55?2:w>.36?1:0];}
  int row=(int)Math.Floor(gy/SH),n=round>0?(int)Math.Round(round/SW):0;
  for(int r=row+1;r>=row-1;r--)
  {
   double off=(r&1)==0?0:SW/2;int c0=(int)Math.Floor((gx-off)/SW);
   for(int k=0;k<3;k++)
   {
    int c=c0+(k==0?0:k==1?-1:1),h=n>0?((c%n)+n)%n:c;double a=SandGround.Hash(h,r,1984);if(a<.1)continue;double size=.86+.3*SandGround.Hash(h,r,1985),sx=off+(c+.5+(SandGround.Hash(h,r,1986)-.5)*.3)*SW,sy=(r+.5+(SandGround.Hash(h,r,1987)-.5)*.4)*SH;
    // The pool takes those that would stand in it.
    double dx=(gx-sx)/size*(a<.55?1:-1),dy=(gy-sy)/size;if(Math.Abs(dx)>3.1||dy<-3||dy>3)continue;int tone=a<.35?1:a<.75?2:3;
    bool dome=dx*dx/7.3+(dy+.5)*(dy+.5)/4.9<1,jaw=Math.Abs(dx-.3)<1.55&&dy>0&&dy<2.5;if(!dome&&!jaw){continue;}
    if(dy>-.5&&dy<.75&&(dx>-1.45&&dx<-.25||dx>.75&&dx<1.95))return Socket;if(dy>.75&&dy<1.35&&Math.Abs(dx-.3)<.4)return Socket;if(jaw&&dy>1.6&&((int)Math.Floor((gx+64)*2)&1)==0)return Bone[0];
    bool edge=dome&&!jaw&&dx*dx/7.3+(dy+.5)*(dy+.5)/4.9>.74;if(edge)return dx+dy*1.4<-1.4?Bone[Math.Min(4,tone+1)]:Bone[tone-1];return Bone[dx+dy<-1.2?tone+1:tone];
   }
  }
  double heat=Heat(gx,gy,round);return heat>.6?Glow:heat>.5?Coal:Black;
 }
}
public static partial class PixelArt
{
 // The Depths' colours for what is still drawn from the Earth's (the old ground beneath, the small map).
 static uint HellTo(uint c,int t){if(t<0||t==17||IsWater(t)||t==7)return c;double l=(R(c)*.3+G(c)*.59+B(c)*.11)/255.0;uint flat=HellGround.Flat(t);return MixC(flat,l<.5?Rgb(12,8,10):Rgb(210,180,150),Math.Min(.35,Math.Abs(l-.5)*.5));}
}
public partial class RealmGame
{
 // A standing fire in six frames, drawn in code: whole tones, no soft edge.
 Texture2D[] hellFlame;
 Texture2D HellFlame(int k)
 {
  if(hellFlame==null||hellFlame[0]==null)
  {
   hellFlame=new Texture2D[6];uint[] ink={SandGround.C(150,36,18),SandGround.C(222,78,24),SandGround.C(250,150,40),SandGround.C(255,226,120)};
   for(int f=0;f<6;f++)
   {
    var cv=new PixelCanvas(18,26);for(int y=0;y<26;y++)for(int x=0;x<18;x++)
    {
     double up=(25-y)/25.0,sway=(SandGround.Noise(f*3.1+40,y+f*5,5,6,2101,0)-.5)*6*up,d=Math.Abs(x+.5-9-sway),lick=SandGround.Noise(x+f*7.3,y+f*6.1,3.2,5,2103,0),wide=7.6*Math.Pow(1-up,.75)*(.72+.56*lick)+(up<.12?-1.4*(1-up/.12):0),v=wide-d;
     if(v<=0||up>.55+.45*lick)continue;cv.p[y*18+x]=ink[v<1.3?0:v<2.9?1:v<4.6||up>.45?2:3];
    }
    hellFlame[f]=PixelTexture(cv);themeTextures.Add(hellFlame[f]);
   }
  }
  return hellFlame[((k%6)+6)%6];
 }
 // What burns on the lands of the Depths: fires that have always burned there (one turn can be many years: nothing here comes or goes),
 // sparks over them, and smoke from the flats. One tile in three or so; never on a town, a farm or a road.
 void HellLife(Tile t,Rect g,float sx,float sy,float s,bool built)
 {
  if(built||t.terrain==17||t.terrain==5||t.terrain==2)return;int h=LookHash(t.x,t.y,2111);bool wood=t.terrain==1||t.terrain==11||t.terrain==13;int of=wood?6:t.terrain==10||t.terrain==3?2:3;
  if(h%of==0)for(int m=0;m<1+(h>>5)%2;m++)
  {
   float x=sx+(((h>>(7+m*6))%41)-20)*s,y=sy+(((h>>(12+m*5))%19)-7)*s,w=(5.2f+(h>>(9+m))%3)*s,tall=w*1.45f;float beat=.8f+.2f*Mathf.Sin(ambientNow*3.1f+h%97+m);
   Put("dot",x,y,w*3.4f,w*1.7f,new Color(1f,.36f,.08f),.3f*beat);GUI.DrawTexture(new Rect(x-w/2,y-tall*.9f,w,tall),HellFlame(Mathf.FloorToInt(ambientNow*9+h%6+m*2)));CountLife(t.terrain);
  }
  float life;int turn;for(int m=0;m<(ambientLevel==2?2:1);m++)if(Cycle(t,191+m,6.5f,.6f,out life,out turn)){var p=Spot(t,turn,m+60,g);float up=(10+12*H01(turn,m,t.y))*s;PutHigh(AmbientMark("dot"),p.x+(Mathf.Sin(life*6+m)*2+life*5)*s,p.y-up*life,1.3f*s,1.3f*s,Color.Lerp(new Color(1f,.74f,.28f),new Color(.9f,.2f,.08f),life),Swell(life));}
  if(t.terrain==10&&h%4==1&&Cycle(t,195,9,.6f,out life,out turn)){float w=(8+10*life)*s;PutHigh(AmbientMark("mist"),sx+life*7*s,sy-(4+18*life)*s,w,w*.6f,new Color(.44f,.36f,.3f),Swell(life)*.42f);}
 }
 // The light of the place: a burning sky behind the peaks at the world's rim, where the map was black, and a red dusk over the whole.
 Texture2D hellSky,hellDusk;
 void HellSky(float rimY)
 {
  if(rimY<=0)return;if(hellSky==null)
  {
   // Banks of black smoke with fire behind them, in whole tones like the rest of the map.
   uint[] ink={SandGround.C(10,6,8),SandGround.C(22,9,11),SandGround.C(40,12,13),SandGround.C(64,16,14),SandGround.C(94,22,16),SandGround.C(128,32,18),SandGround.C(164,48,20),SandGround.C(200,74,26),SandGround.C(232,112,38)};
   var cv=new PixelCanvas(768,256);for(int y=0;y<256;y++)for(int x=0;x<768;x++)
   {
    double v=y/255.0,wx=x+(SandGround.Noise(x,y*1.5,64,30,2124,768)-.5)*50,wy=y*1.5+(SandGround.Noise(x,y*1.5,48,24,2125,768)-.5)*26,cloud=SandGround.Noise(wx,wy,192,58,2121,768)*.46+SandGround.Noise(wx,wy,64,22,2122,768)*.3+SandGround.Noise(wx,wy,24,9,2123,768)*.16+SandGround.Noise(x,y,6,3,2126,768)*.08;
    double l=.1+.5*Math.Pow(v,1.3)+(cloud-.5)*1.9*(.3+.7*v);int tone=(int)(l*ink.Length);cv.p[y*768+x]=ink[tone<0?0:tone>=ink.Length?ink.Length-1:tone];
   }
   hellSky=SoftPicture(cv);hellSky.wrapMode=TextureWrapMode.Repeat;
  }
  float high=Mathf.Max(300,MapH*.55f),wide=high*3f,drift=ambientNow*.0012f+(float)camI*.02f;GUI.DrawTextureWithTexCoords(new Rect(0,rimY-high,MapW,high),hellSky,new Rect(drift,0,MapW/wide,1));
 }
 void HellDusk()
 {
  if(hellDusk==null)
  {
   var cv=new PixelCanvas(64,36);for(int y=0;y<36;y++)for(int x=0;x<64;x++){double dx=(x-31.5)/32,dy=(y-17.5)/18,d=Math.Min(1,(dx*dx+dy*dy)*.62);cv.p[y*64+x]=(uint)((int)(255*(.05+.3*d*d))<<24)|0x1c0404u;}
   hellDusk=SoftPicture(cv);hellDusk.wrapMode=TextureWrapMode.Clamp;
  }
  GUI.DrawTexture(new Rect(0,0,MapW,MapH),hellDusk);
 }
}
}
