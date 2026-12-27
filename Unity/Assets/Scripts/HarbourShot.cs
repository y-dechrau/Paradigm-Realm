using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (27 Dec 2026): "-hudShot <folder> -harbourOnly" lays out a coast with a bay, a lake and a river's mouth, photographs
// harbour towns in all five ages with their jetties, every ship afloat, and a boat under sail, on the game's first sea.
public partial class RealmGame {
 IEnumerator HarbourShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  var home=world.cities.First(c=>c.owner==0);var mid=world.At(home.x+12,home.y);var area=new List<Tile>();
  for(int dy=-8;dy<=8;dy++)for(int dx=-11;dx<=11;dx++){var a=world.StepIn(mid.x,mid.y,dx,dy,12);if(a==null||a.realm!=0||area.Contains(a))continue;area.Add(a);
   bool land=dx<-3+2.2f*Mathf.Sin(dy*.9f)+(dy>3?1:0)||dx>7||dy<-6;int t=land?(dx<-7&&dy>-2&&dy<2?3:0):4;if(land&&dx==-8&&(dy==4||dy==5)||land&&dx==-7&&dy==4)t=6;
   a.terrain=t;a.woods=0;a.resource=0;a.seen=true;a.village=a.ruin=a.oldDepths=false;a.oldSite=0;a.oldWay=0;a.gateLink=0;a.farm=a.road=false;a.owner=-1;}
  // A river running into the bay.
  {int y=mid.y+2,x=mid.x;while(world.At(x,y)!=null&&area.Contains(world.At(x,y))&&!PixelArt.IsWater(world.At(x,y).terrain)==false)x--;for(int k=0;k<5;k++){var a=world.At(x-k,y);if(a!=null&&area.Contains(a)&&!PixelArt.IsWater(a.terrain))a.terrain=7;}}
  world.ResetRiverLinks();
  world.units.RemoveAll(u=>area.Contains(world.At(u.x,u.y)));if(world.animals!=null)world.animals.Clear();
  for(int k=0;k<world.met.Length;k++)world.met[k]=true;world.seeAll=true;/* a photograph, no turn is played */
  // Harbour towns on shores that face different ways.
  var towns=new List<City>();foreach(var spot in area.Where(a=>a.terrain==0&&Enumerable.Range(0,6).Any(k=>{var n=world.Step(a.x,a.y,World.HexDi[k],World.HexDj[k]);return n!=null&&PixelArt.IsWater(n.terrain);})).OrderBy(a=>(a.x*7+a.y*13)%11)){
   if(towns.Count>=7)break;if(world.cities.Any(c=>world.Distance(c.x,c.y,spot.x,spot.y)<4))continue;var settler=world.Add(0,0,spot.x,spot.y);var city=world.Found(settler);if(city==null){world.units.Remove(settler);continue;}city.pop=towns.Count%2==0?4:8;city.walls=towns.Count%3==1;towns.Add(city);}
  world.RebuildTerritory();world.Reveal();foreach(var a in area){a.seen=true;a.rememberedTerrain=a.terrain;}
  var open=area.Where(a=>a.terrain==4&&!world.units.Any(u=>u.x==a.x&&u.y==a.y)).OrderBy(a=>world.Distance(a.x,a.y,mid.x,mid.y)).ToList();var ships=new List<Unit>();int[] kinds={12,13,14,23,41,42};
  foreach(int type in kinds){var at=open.FirstOrDefault(a=>!ships.Any(u=>world.Distance(u.x,u.y,a.x,a.y)<2));if(at!=null)ships.Add(world.Add(0,type,at.x,at.y));}
  Quiet();LookRangesForget();ClearIso();yield return Frames(5);Quiet();
  string[] ages={"dawn-","classic-","","industrial-","modern-"};int found=0;
  for(int n=0;n<towns.Count;n++){var at=world.At(towns[n].x,towns[n].y);lookAgeTest=ages[n%5];if(Application.isBatchMode){SheetKnow(at,5);Sheet(folder,"harbour-"+n+".bmp",at,3,2,8,0,0);}else{isoWidth=256;FocusTile(at.x,at.y);yield return Frames(70);}var spot=PierPlace(towns[n],at);if(spot!=null)found++;Debug.Log("PROBE info: harbour "+n+" "+ages[n%5]+" jetty "+(spot!=null?"mirror "+spot.mirror+" behind "+spot.behind+" boat "+spot.boat:"none"));Quiet();if(!Application.isBatchMode)yield return Shot(folder,"harbour-"+n+".bmp",10);}
  Probe("harbour: most harbour towns have a jetty ("+found+" of "+towns.Count+")",found*2>towns.Count);
  foreach(var age in ages){lookAgeTest=age;Probe("harbour: the "+PierAge(0)+" jetty and its boat are in the game",LookArt("pier-"+PierAge(0))!=null&&LookArt("pierboat-"+PierAge(0))!=null);}
  lookAgeTest="classic-";foreach(int z in new[]{128,64}){if(Application.isBatchMode){SheetKnow(mid,13);for(int f=0;f<(z==128?3:1);f++)Sheet(folder,"bay-"+z+(f==0?"":"-"+f)+".bmp",mid,z==128?6:11,z==128?5:8,z/32,f,0);continue;}isoWidth=z;FocusTile(mid.x,mid.y);yield return Frames(90);Quiet();yield return Shot(folder,"bay-"+z+".bmp",10);}
  Probe("sea: the map shows the first sea, and only river mouths are painted",!SeaIsPainted&&(Application.isBatchMode||seas.Values.All(e=>e.tex==null||e.mouths!=0)&&seas.Values.Any(e=>e.tex!=null)));
  Probe("ships: every ship can be drawn afloat",ships.All(u=>AfloatShip(u.type,UnitPicture(u))!=null)&&ships.All(ShipOnWater));
  // Under way: a course of several tiles, photographed as it goes.
  {Unit boat=ships[0];Tile way=null;foreach(var u in ships){way=open.FirstOrDefault(a=>{if(world.units.Any(o=>o.x==a.x&&o.y==a.y))return false;u.moves=9;int n=world.Route(u,a.x,a.y).Count;return n>=3&&n<=5;});if(way!=null){boat=u;break;}}Probe("ships: one of them has open water to sail",way!=null);isoWidth=128;FocusTile(boat.x,boat.y);yield return Frames(60);
   if(way!=null){boat.moves=9;world.moveLog=world.moveLog??new List<int[]>();world.Order(boat,way.x,way.y);world.ContinueOrder(boat);for(int k=0;k<4;k++){Quiet();if(Application.isBatchMode)yield return Frames(8);else yield return Shot(folder,"sailing-"+k+".bmp",8);}Debug.Log("PROBE info: boat "+boat.x+","+boat.y+" for "+way.x+","+way.y+" order "+boat.hasOrder+" moves "+boat.moves+" of type "+boat.type);Probe("ships: a sailing boat is on its way or has come to its place",boat.x==way.x&&boat.y==way.y);}}
  lookAgeTest=null;Application.Quit();
 }
 void Quiet(){while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;}
 // ---------- a picture of the map without a window ----------
 // While the owner's game is open a second window cannot be, and a run without a window has no GUI. So the map's own painters are asked
 // for their pictures and those are laid together here as DrawLookRows lays them: ground, sand and grass, river, sea mouth, town, jetty, ships.
 void SheetKnow(Tile mid,int reach){for(int dj=-reach;dj<=reach;dj++)for(int di=-reach*2;di<=reach*2;di++){var t=SeaStep(mid,di,dj);if(t==null)continue;int mine=IsoKnownTerrain(t);if(mine<0)continue;int cell=t.y*world.Width+t.x;SeaShown e;if(!seas.TryGetValue(cell,out e)){e=new SeaShown();seas[cell]=e;}SeaLook(t,mine,e);}seasWorld=world;}
 sealed class SheetPaper{public int w,h;public uint[] p;}
 static void SheetPut(SheetPaper to,uint[] px,int w,int h,float x,float y,float dw,float dh,bool flip,float alpha,float v0=0,float v1=1)
 {
  // Every pixel of the paper takes the mean of what lies under it, so a picture made smaller is not torn.
  float sx=w/dw,sy=h/dh;for(int py=Mathf.Max(0,Mathf.FloorToInt(y));py<Mathf.Min(to.h,Mathf.CeilToInt(y+dh));py++)for(int qx=Mathf.Max(0,Mathf.FloorToInt(x));qx<Mathf.Min(to.w,Mathf.CeilToInt(x+dw));qx++)
  {
   float ux=(qx-x)*sx,uy=(py-y)*sy;int x0=Mathf.FloorToInt(ux+(sx<1?.5f*sx:0)),x1=Mathf.Max(x0+1,Mathf.FloorToInt(ux+sx)),y0=Mathf.FloorToInt(uy+(sy<1?.5f*sy:0)),y1=Mathf.Max(y0+1,Mathf.FloorToInt(uy+sy));if(sx<1)x1=x0+1;if(sy<1)y1=y0+1;
   float a=0,r=0,g=0,b=0;int n=0;for(int j=y0;j<y1;j++)for(int i=x0;i<x1;i++){n++;if(i<0||j<0||i>=w||j>=h||j<v0*h||j>=v1*h)continue;uint c=px[j*w+(flip?w-1-i:i)];float ca=(c>>24)/255f;a+=ca;r+=ca*(c>>16&255);g+=ca*(c>>8&255);b+=ca*(c&255);}
   if(a<=0)continue;r/=a;g/=a;b/=a;a=a/n*alpha;uint was=to.p[py*to.w+qx];to.p[py*to.w+qx]=0xff000000u|(uint)((was>>16&255)*(1-a)+r*a)<<16|(uint)((was>>8&255)*(1-a)+g*a)<<8|(uint)((was&255)*(1-a)+b*a);
  }
 }
 void Sheet(string folder,string name,Tile mid,int across,int down,int S,int frame,float beat)
 {
  var to=new SheetPaper{w=(across*2+1)*64*S/2,h=(down*2+1)*30*S/2+20*S};to.p=new uint[to.w*to.h];var row=new List<KeyValuePair<Tile,Vector2>>();
  for(int dj=-down-1;dj<=down+1;dj++)for(int di=-across*2;di<=across*2;di++){float cx=to.w/2f+(di+dj*.5f)*64*S,cy=to.h/2f+dj*30*S;if(cx<-40*S||cx>to.w+40*S)continue;var t=SeaStep(mid,di,dj);if(t!=null)row.Add(new KeyValuePair<Tile,Vector2>(t,new Vector2(cx,cy)));}
  int wide=world.Sphere?world.Width:0;
  foreach(var k in row)
  {
   var t=k.Key;float cx=k.Value.x,cy=k.Value.y;int mine=IsoKnownTerrain(t);var g=IsoGround(t,t.x,t.y,frame);SheetPut(to,ReadArtPixels(g),g.width,g.height,cx-32*S,cy-PixelArt.HH*S/2f,64*S,PixelArt.HH*S,false,1);
   System.Action<uint[],int,int> lay=(px,w,h)=>SheetPut(to,px,w,h,Mathf.Round(cx-(float)(FarmFields.Side*S)),Mathf.Round(cy-(float)(FarmFields.High*S)),w,h,false,1);
   int kind=PixelArt.PaintedKind(mine),own=mine==7?RiverMaskOf(t):0;
   if(kind>=0){var no=new bool[9];var ends=new bool[6];for(int q=0;q<9;q++){if(q==4)continue;int l=IsoKnownTerrain(world.Step(t.x,t.y,q%3-1,q/3-1));no[q]=l>=0&&PixelArt.PaintedKind(l)!=kind;}for(int q=0;q<6;q++){int l=IsoKnownTerrain(world.Step(t.x,t.y,World.HexDi[q],World.HexDj[q]));ends[q]=l>=0&&PixelArt.PaintedKind(l)!=kind;}
    var s=new SandGround.Site{skin=0,kind=kind,river=own,col=t.x,row=t.y,width=wide,scale=S,ends=ends};s.room=PixelArt.FieldRoom(no,t.x,t.y,own);lay(kind==0?SandGround.Paint(s):LandGround.Paint(s),SandGround.Wide(s),SandGround.Tallness(s));}
   if(mine==7){var cv=PixelArt.RiverShape(true,own,(t.x*7+t.y*3)%3);var water=new bool[RiverGround.W*RiverGround.H];for(int q=0;q<water.Length;q++)water[q]=(cv.Get(q%RiverGround.W,q/RiverGround.W)>>24)!=0;int out2=((own>>PixelArt.RiverDownShift)&7)-1;bool flows=out2>=0&&out2<6;
    var s=new RiverGround.Site{col=t.x,row=t.y,width=wide,water=water,outX=flows?LookEdgeX[out2]:0,outY=flows?LookEdgeY[out2]:0,flows=flows,scale=S,phase=frame};var px=RiverGround.Paint(s,RiverGround.FieldOf(s));SeaShown sh;if(seas.TryGetValue(t.y*world.Width+t.x,out sh)&&sh.mouths!=0)SeaGround.EndAtShore(sh.land,t.x,t.y,S,px,RiverGround.Wide(s));lay(px,RiverGround.Wide(s),RiverGround.Tallness(s));}
   SeaShown e;if(seas.TryGetValue(t.y*world.Width+t.x,out e)&&e.land!=null&&(SeaIsPainted||e.mouths!=0)){var s=new SeaGround.Site{col=t.x,row=t.y,width=wide,scale=S,land=e.land,mouths=e.mouths,first=!SeaIsPainted,phase=frame};lay(SeaGround.Paint(s),SeaGround.Wide(s),SeaGround.Tallness(s));}
  }
  foreach(var k in row)
  {
   var t=k.Key;float cx=k.Value.x,cy=k.Value.y;var c=world.cities.FirstOrDefault(a=>a.x==t.x&&a.y==t.y);
   if(c!=null){SheetPier(to,c,t,cx,cy,S,true);var art=LookTownArt(c);if(art!=null){var r=ShoreTownRect(c,t,LookTownRect(c,cx,cy,S),S);SheetPut(to,ReadArtPixels(art),art.width,art.height,r.x,r.y,r.width,r.height,false,1);}SheetPier(to,c,t,cx,cy,S,false);}
   foreach(var u in world.units.Where(a=>a.x==t.x&&a.y==t.y&&World.IsNaval(a.type)))
   {
    var art=UnitPicture(u);bool painted=u.type==World.IroncladUnit||u.type==World.BattleshipUnit;int depth=Mathf.Max(2,Mathf.RoundToInt(ShipDepth(u.type)*art.height/128f));float size=40*S;
    SheetBoat(to,art,depth,painted,new Rect(cx-size/2,cy+6*S-size*62f/64f+size*ShipDepth(u.type)/128f,size,size),ShipLooksLeft(u.type),true,nations[u.owner],frame);
   }
  }
  foreach(var k in row){SeaShown e;if(seas.TryGetValue(k.Key.y*world.Width+k.Key.x,out e)&&e.mouths!=0&&S==4&&frame==0){var s=new SeaGround.Site{col=k.Key.x,row=k.Key.y,width=wide,scale=1,land=e.land,mouths=e.mouths,first=true};Debug.Log("PROBE info: mouth tile "+k.Key.x+","+k.Key.y+" land "+IsoKnownTerrain(k.Key)+" sides "+e.mouths+" painted "+SeaGround.Paint(s).Count(c=>c!=0)+" at "+k.Value);}}
  int stride=(to.w*3+3)&~3;var bytes=new byte[54+stride*to.h];System.Action<int,int> put=(at,v)=>{bytes[at]=(byte)v;bytes[at+1]=(byte)(v>>8);bytes[at+2]=(byte)(v>>16);bytes[at+3]=(byte)(v>>24);};
  bytes[0]=(byte)'B';bytes[1]=(byte)'M';put(2,bytes.Length);put(10,54);put(14,40);put(18,to.w);put(22,to.h);bytes[26]=1;bytes[28]=24;put(34,stride*to.h);
  for(int y=0;y<to.h;y++)for(int x=0;x<to.w;x++){uint c=to.p[(to.h-1-y)*to.w+x];int at=54+y*stride+x*3;bytes[at]=(byte)c;bytes[at+1]=(byte)(c>>8);bytes[at+2]=(byte)(c>>16);}
  System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,name),bytes);
 }
 // As DrawAfloat and DrawShip, at rest.
 void SheetBoat(SheetPaper to,Texture2D art,int depth,bool painted,Rect r,bool flip,bool ring,Color owner,int turn)
 {
  int w=art.width,h=art.height;var body=new uint[w*h];var fa=new uint[w*h];var fb=new uint[w*h];float mx,my,wide;if(!Waterline.Cut(ReadArtPixels(art),w,h,depth,painted,body,fa,fb,out mx,out my,out wide))return;
  if(ring){float mid=r.x+r.width*(flip?1-(mx+.5f)/w:(mx+.5f)/w),line=r.y+r.height*(my+.5f)/h,rw=Mathf.Clamp(wide/w*1.08f,.62f,1.06f)*r.width,rh=rw*.36f;var plate=IsoPicture(4,7,0);var px=ReadArtPixels(plate);for(int k=0;k<px.Length;k++){uint c=px[k];px[k]=(c&0xff000000u)|(uint)((c>>16&255)*owner.r)<<16|(uint)((c>>8&255)*owner.g)<<8|(uint)((c&255)*owner.b);}SheetPut(to,px,plate.width,plate.height,mid-rw/2,line-r.width*.035f-rh/2,rw,rh,false,1);}
  SheetPut(to,body,w,h,r.x,r.y,r.width,r.height,flip,1);SheetPut(to,turn==1?fb:fa,w,h,r.x,r.y,r.width,r.height,flip,.75f);
 }
 void SheetPier(SheetPaper to,City c,Tile t,float sx,float gy,float s,bool behind)
 {
  var spot=PierPlace(c,t);if(spot==null||spot.behind!=behind)return;var pier=LookArt("pier-"+PierAge(c.owner));var art=LookArt("pierboat-"+PierAge(c.owner));if(pier==null)return;
  bool berth=!float.IsNaN(spot.boat.x)&&art!=null,first=berth&&spot.boat.y<spot.corner.y+PierHigh*.61f;float ph=PierWide*s*pier.height/pier.width;
  System.Action boat=()=>{float w=art.width*PierWide/pier.width*s,h=w*art.height/art.width;var a=Afloat(art,3,false);float mid=spot.mirror?1-a.midX:a.midX;SheetBoat(to,art,3,false,new Rect(sx+spot.boat.x*s-w*mid,gy+spot.boat.y*s-h*a.midY,w,h),spot.mirror,false,Color.white,0);};
  if(first)boat();SheetPut(to,ReadArtPixels(pier),pier.width,pier.height,sx+spot.corner.x*s,gy+(spot.corner.y+PierHigh)*s-ph,PierWide*s,ph,spot.mirror,1);if(berth&&!first)boat();
 }
}
}
