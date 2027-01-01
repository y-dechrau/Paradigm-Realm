using System;
using UnityEngine;
namespace ParadigmRealm {
// How the Hushed Land looks (HushedLand.cs holds the rules; design in Unity/Design/Hushed-Land-2027-01-01): the floor of its three lands,
// its trees, grass and ruins (Look/hush-*), the spears a needle pine has dropped, its colours on the mini-map and globe.
// Painted ground of the three lands, one pixel from its place in the world; no Unity types, safe on any thread.
public static class HushedGround
{
 static uint C(int r,int g,int b){return SandGround.C(r,g,b);}
 static readonly uint Deep=C(25,67,67),Water=C(36,86,86),Shallow=C(58,112,108),Glint=C(117,160,154),Rim=C(37,47,41),Wall=C(118,134,122),WallDeep=C(74,106,102);
 public static readonly uint[] Mean={C(56,80,74),C(216,201,159),C(48,105,101),C(92,86,77)};// Combwood, White Sea, Drowned Streets, dead ground
 // Dead ground: ash-dark earth, torn by cracks that run where they will, with crumbs of something bone-white. Whole tones.
 static readonly uint AshLow=C(74,69,63),Ash=C(92,86,77),AshHigh=C(108,101,90),Torn=C(38,35,34),Lip=C(126,118,104),Bone=C(198,190,168);
 public static uint Foot{get{return Torn;}}
 public static uint Dead(double gx,double gy,double round,bool fine)
 {
  double v=SandGround.Noise(gx,gy,64/3.0,11,2221,round)*.65+SandGround.Noise(gx,gy,8,4,2222,round)*.35+(SandGround.Ragged(gx,gy,round)-.5)*.1;uint c=v<.4?AshLow:v>.62?AshHigh:Ash;if(!fine)return c;
  double a=Tear(gx,gy,round);if(a<.021)return Torn;if(a<.05&&Tear(gx,gy+.9,round)<.021)return Lip;
  int cx=(int)Math.Floor(gx/4),cy=(int)Math.Floor(gy/3),n=round>0?(int)Math.Round(round/4):0,hx=n>0?((cx%n)+n)%n:cx;if(SandGround.Hash(hx,cy,2224)<.045){double fx=gx-cx*4,fy=gy-cy*3,w=1+SandGround.Hash(hx,cy,2225)*1.6;if(fy>=1&&fy<1.6&&fx>=1&&fx<1+w)return Bone;}
  return c;
 }
 static double Tear(double gx,double gy,double round){return Math.Min(Math.Abs(SandGround.Noise(gx,gy,64/4.0,8,2223,round)*.8+SandGround.Noise(gx,gy,4,3,2226,round)*.2-.5),Math.Abs(SandGround.Noise(gx,gy,64/5.0,10,2227,round)*.8+SandGround.Noise(gx,gy,4,3,2228,round)*.2-.46));}
 // Still, too clear water over the plan of a drowned town: broad pools with a dark rim, straight walls seen through them.
 public static uint Streets(uint c,double gx,double gy,double round)
 {
  double v=SandGround.Noise(gx,gy,64/2.0,16,2211,round)*.72+SandGround.Noise(gx,gy,64/7.0,5,2212,round)*.28+(SandGround.Ragged(gx,gy,round)-.5)*.05;
  if(v<.44)return c;if(v<.462)return Rim;double low=(v-.462)/.3;
  // The streets: blocks 16 by 10, a wall gone here and there.
  double bx=gx/16,by=gy/10;int ix=(int)Math.Floor(bx),iy=(int)Math.Floor(by),n=round>0?(int)Math.Round(round/16):0,hx=n>0?((ix%n)+n)%n:ix;double fx=(bx-ix)*16,fy=(by-iy)*10;
  bool wall=fx<1&&SandGround.Hash(hx,iy,2213)<.84||fy<1&&SandGround.Hash(hx,iy,2214)<.84||Math.Abs(fx-8.5)<.5&&fy<6&&SandGround.Hash(hx,iy,2215)<.45;
  if(wall&&low<.75)return low<.3?Wall:WallDeep;
  return low<.16?Shallow:low<.55?Water:SandGround.Noise(gx,gy,8,1.5,2216,round)>.8?Glint:Deep;
 }
}
public partial class RealmGame {
 static readonly string[] HushComb={"hush-comb-1","hush-comb-3","hush-comb-0","hush-comb-4","hush-comb-2","hush-comb-5","hush-comb-3"},HushStilt={"hush-stilt-0","hush-stilt-1","hush-stilt-3","hush-stilt-2","hush-stilt-0","hush-stilt-3"},HushGrass={"hush-grass-0","hush-grass-0","hush-grass-1","hush-grass-0"};
 // The painted floor of a tile of the Hushed Land; -1 for any other. Dead ground is bare and grey, so it is seen from afar.
 static int HushGroundKind(Tile n){if(n==null||n.blight==0)return -1;if(n.terrain!=Hushed.Combwood&&n.terrain!=Hushed.WhiteSea&&n.terrain!=Hushed.Streets)return -1;return n.blight==Hushed.Dead?LandGround.HushDead:n.terrain==Hushed.Combwood?LandGround.HushWood:n.terrain==Hushed.WhiteSea?LandGround.HushGrass:LandGround.HushStreets;}
 internal static bool HushScenery(Tile t){return HushGroundKind(t)>=0;}
 // A land's own colour on the mini-map and the globe.
 Color LandInk(Tile t){if(t.blight==0||!HushScenery(t))return AtlasColour(t.terrain);uint c=HushedGround.Mean[t.blight==Hushed.Dead?3:t.terrain==Hushed.Combwood?0:t.terrain==Hushed.WhiteSea?1:2];return new Color((c>>16&255)/255f,(c>>8&255)/255f,(c&255)/255f,1);}
 float HushPiece(string name){return name.StartsWith("hush-comb-5")?19f:name=="hush-comb-4"?30f:name.StartsWith("hush-comb")?37f:name.StartsWith("hush-stilt")?25f:name=="hush-seed-0"?12.5f:name=="hush-seed-1"?10f:name.StartsWith("hush-grass")?28f:name=="hush-broad-0"?38f:name=="hush-broad-1"?31f:name=="hush-slab-0"?31f:name.StartsWith("hush-slab")?23f:name.StartsWith("hush-strangler")?36f:42f;}
 void HushPut(string name,float px,float py,float sx,float gy,float s,int h,float grow=1){LookPut(LookArt(name),sx+px*s,gy+py*s,HushPiece(name)*s*grow*(.86f+(h%28)/100f));}
 void LookHushed(Tile source,Tile t,float sx,float gy,float s)
 {
  // Where a needle pine beside it points, its spears lie on this tile: the mark that says "not here".
  if(source.blight>0&&world.NeedlesOver(source))for(int k=0;k<6;k++){var from=world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(from==null||IsoKnownTerrain(from)<0)continue;var aim=world.NeedleAim(from);if(aim==null||aim.x!=source.x||aim.y!=source.y)continue;
    lookShades.Add(new LookPiece{r=new Rect(sx+LookEdgeX[k]*.3f*s-24*s,gy+LookEdgeY[k]*.3f*s-15*s,48*s,30*s),tex=NeedleLitter(k),ink=GUI.color});}
  int h0=LookHash(t.x,t.y,411);bool site=source.oldSite>0,bare=t.road||t.farm||t.mine||t.fort||t.oldWay>0;
  if(t.blight==Hushed.Dead)
  {
   if(site){int h=LookHash(t.x,t.y,412);HushPut(t.terrain==Hushed.Streets?"hush-stilt-1":"hush-comb-5",-22,-9,sx,gy,s,h,.9f);return;}
   HushPut(h0%3==0?"hush-slab-1":"hush-slab-2",(h0>>4)%13-6,2+(h0>>8)%5,sx,gy,s,h0);if((h0>>12)%2==0)HushPut("hush-comb-5",(h0>>13)%2==0?-17:16,-8,sx,gy,s,h0>>5,.85f);return;
  }
  bool marked=source.resource>0;// room for what lies there
  if(t.terrain==Hushed.Combwood)
  {
   if(!bare&&world.NeedlePineAt(source)){var aim=world.NeedleAim(source);bool right=true;if(aim!=null)for(int k=0;k<6;k++){var n=world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(n!=null&&n.x==aim.x&&n.y==aim.y)right=LookEdgeX[k]>0;}
    HushPut("hush-comb-5",right?-22:22,-8,sx,gy,s,h0);HushPut(right?"hush-needle-0":"hush-needle-1",0,9,sx,gy,s,h0>>6,1.08f);return;}
   int[] slots=LookSlots[s>=1.5f?3:s>=1f?2:s>=.75f?1:0];float grow=slots.Length==3?1.14f:1f;
   foreach(int q in slots){if(bare&&(q==2||q==5)||marked&&q>1)continue;int h=LookHash(t.x,t.y,420+q);if(slots.Length>3&&(h>>9)%3==0)continue;/* gaps: a wood that lets one look in */if(q!=0&&q!=1&&world.Visible(source.x,source.y)&&world.TroddenDown(source))continue;
    HushPut(HushComb[(h>>11)%HushComb.Length],LookSlotX[q]+(h%9-4)*.9f,LookSlotY[q]+((h>>4)%7-3)*.8f,sx,gy,s,h>>18,grow);}
   return;
  }
  if(t.terrain==Hushed.WhiteSea)
  {
   if(!bare&&world.StranglerAt(source)){HushPut("hush-grass-0",-19,-6,sx,gy,s,h0);HushPut("hush-strangler-"+(h0>>3)%2,1,8,sx,gy,s,h0>>6);HushPut("hush-grass-0",17,12,sx,gy,s,h0>>8,.8f);return;}
   bool broad=!bare&&!marked&&h0%5==0;if(broad)HushPut("hush-broad-"+(h0>>5)%2,(h0>>7)%9-4,4,sx,gy,s,h0>>9);int count=s>=1f?6:4;
   for(int n=0;n<count;n++){int q=(h0+n*2+(n>2?1:0))%6;if(count==4&&q==2)continue;if(bare&&(q==2||q==5)||broad&&q>1&&q<5||marked&&q>1)continue;int h=LookHash(t.x,t.y,430+q);bool seed=(h>>9)%5<2;HushPut(seed?"hush-seed-"+(h>>13)%2:HushGrass[(h>>13)%4],LookSlotX[q]+(h%9-4)*.9f,LookSlotY[q]+((h>>4)%7-3)*.8f,sx,gy,s,h>>18,count==4?1.14f:1f);}
   return;
  }
  if(!bare&&!marked&&!site&&h0%19==0){HushPut("hush-ring-0",0,9,sx,gy,s,h0>>6);return;}
  {int count=s>=1f?3:2;bool slab=!marked&&!bare&&(h0>>6)%4==0;if(slab)HushPut((h0>>8)%2==0?"hush-slab-0":"hush-stilt-2",3,7,sx,gy,s,h0>>10);
   for(int n=0;n<count;n++){int q=(h0+n*2)%6;if(bare&&(q==2||q==5)||slab&&q>1||marked&&q>1)continue;int h=LookHash(t.x,t.y,440+q);if((h>>9)%4==0)continue;HushPut(HushStilt[(h>>13)%HushStilt.Length],LookSlotX[q]+(h%9-4)*.9f,LookSlotY[q]+((h>>4)%7-3)*.8f,sx,gy,s,h>>18,count==2?1.14f:1f);}}
 }
 // Fallen spears in a fan, pointing away from the pine that dropped them, in the ground's own pixels (k: the side it stands on).
 readonly Texture2D[] needleLitter=new Texture2D[6];
 Texture2D NeedleLitter(int k)
 {
  if(needleLitter[k]!=null)return needleLitter[k];const int w=96,h=60;var px=new Color32[w*h];Color32 dark=new Color32(70,46,26,255),ochre=new Color32(206,132,42,255),lit=new Color32(235,176,84,255),tip=new Color32(244,232,196,255);
  float ax=-LookEdgeX[k],ay=-LookEdgeY[k],al=Mathf.Sqrt(ax*ax+ay*ay*2.4f),way=Mathf.Atan2(ay*1.55f/al,ax/al);// seen from above at a slant
  Action<int,int,Color32,bool> dot=(x,y,c,over)=>{if(x<0||y<0||x>=w||y>=h)return;int at=(h-1-y)*w+x;if(over||px[at].a==0)px[at]=c;};
  for(int pass=0;pass<2;pass++)for(int n=0;n<9;n++)
  {
   int a=Hushed.Hash(n,k,77);float turn=way+((n%5)-2)*.2f+((a>>3)%9-4)*.025f,off=n<5?0:13+(a>>7)%6,side=((a>>11)%15-7)+(n%5-2)*3.2f;int len=15+(a>>15)%10;
   float dx=Mathf.Cos(turn),dy=Mathf.Sin(turn)*.64f,x0=w/2f-Mathf.Cos(way)*22+dx*off-Mathf.Sin(way)*side,y0=h/2f-Mathf.Sin(way)*14+dy*off+Mathf.Cos(way)*side*.64f;
   for(float q=0;q<len;q+=.5f){int x=Mathf.RoundToInt(x0+dx*q),y=Mathf.RoundToInt(y0+dy*q);if(pass==0){dot(x,y+2,dark,false);dot(x+1,y+2,dark,false);}else{bool end=q>len-5;dot(x,y,end?tip:lit,true);if(q<len-2)dot(x,y+1,end?tip:ochre,true);}}
  }
  var t=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};t.SetPixels32(px);t.Apply(false);themeTextures.Add(t);return needleLitter[k]=t;
 }
 // ---------- New Game: whether there is one ----------
 int setupHushed=Hushed.Surprise;static readonly string[] HushedChoices={"Surprise","Always","Never"};static readonly int[] HushedRules={Hushed.Surprise,Hushed.Always,Hushed.Never};internal const float SetupHushedY=687;
 bool HushedOffered{get{return setupMap!=World.EarthLand&&!setupFantasyRivals&&!(setupCiv>=0&&setupCiv<CivilisationCatalog.Count&&CivilisationCatalog.InFantasyWorld(setupCiv));}}
 Rect SetupHushedRect(int i){const float w=(342-12)/3f;return new Rect(729+i*(w+6),SetupHushedY,w,28);}
 void DrawHushedChoice(ref string hint)
 {
  SetupWrite(new Rect(596,SetupHushedY+2,130,24),"Hushed Land",new GUIStyle(setBody){fontSize=19,wordWrap=false});
  for(int i=0;i<3;i++){var r=SetupHushedRect(i);if(SetupOption(r,HushedChoices[i],HushedOffered?setupHushed==HushedRules[i]:i==2)&&HushedOffered)setupHushed=HushedRules[i];if(r.Contains(Event.current.mousePosition))hint=HushedText(i);}
 }
 string HushedText(int i){return !HushedOffered?"The Hushed Land is no part of the Earth map or of a game with the elves, orcs and dwarves.":(i==0?"One new world in "+Hushed.OneIn+" has it, unannounced. ":i==1?"This world has it. ":"This world is without it. ")+"The Hushed Land is a continent the old world poisoned: overgrown, harmful to all who stay there, and rich in ruins.";}
}
}
