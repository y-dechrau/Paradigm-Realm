using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
public static partial class PixelArt {
 // How far each point of a tile (and a little round it) is from ground no field can lie on: shut marks those of the nine tiles that
 // hold none (water, hills, a river with no farm, land not known), along the same wandering borders as the ground itself; river is
 // the tile's own river, or 0.
 public static float[] FieldRoom(bool[] shut,int wx,int wy,int river,bool[] wet=null)// wet: RW x RH, rivers worked out already (FarmBanks.cs)
 {
  int W=FarmFields.RW,H=FarmFields.RH,M=FarmFields.Room;bool any=river!=0||wet!=null;var n9=new int[9];for(int k=0;k<9;k++){n9[k]=shut[k]?1:0;if(shut[k])any=true;}if(!any)return null;
  var far=new float[W*H];int ox=(wx*2+(wy&1))*HW/2-HW/2,oy=wy*HR-HH/2;var stream=river!=0?HexRiver(river,(wx*7+wy*3)%3,0):null;
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){int hx=x-M,hy=y-M;bool no=WarpedHexTerrain(n9,ox+hx,oy+hy,hx-HW/2.0,hy-HH/2.0)==1;if(stream!=null&&hx>=0&&hy>=0&&hx<HW&&hy<HH&&(stream.Get(hx,hy)>>24)!=0)no=true;if(wet!=null&&wet[y*W+x])no=true;far[y*W+x]=no?0:99;}
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){int p=y*W+x;float d=far[p];if(x>0)d=Math.Min(d,far[p-1]+1);if(y>0){d=Math.Min(d,far[p-W]+1);if(x>0)d=Math.Min(d,far[p-W-1]+1.41f);if(x<W-1)d=Math.Min(d,far[p-W+1]+1.41f);}far[p]=d;}
  for(int y=H-1;y>=0;y--)for(int x=W-1;x>=0;x--){int p=y*W+x;float d=far[p];if(x<W-1)d=Math.Min(d,far[p+1]+1);if(y<H-1){d=Math.Min(d,far[p+W]+1);if(x<W-1)d=Math.Min(d,far[p+W+1]+1.41f);if(x>0)d=Math.Min(d,far[p+W-1]+1.41f);}far[p]=d;}
  return far;
 }
}
public partial class RealmGame {
 // The map's side of the fields (FarmFields.cs). One entry for each tile looked at: its picture for the zoom last seen, painted on a
 // worker thread; until a new one is ready the one before is shown. Only what the player knows to be farmed is drawn.
 sealed class FieldShown{public Task<PixelArt.FieldLand> roomJob;public FarmFields.Site roomSite;public long roomShape;public double zoom;public float zoomed,began;public long shown,nextShape;/* the zoom last asked for and since when; when its last painting began; the shape on show */public FarmFields.Site site;public long sig,shape;public float due,used;public Texture2D tex;public double scale;public Task<uint[]> job;public FarmFields.Site next;public long nextSig;}
 readonly Dictionary<int,FieldShown> fields=new Dictionary<int,FieldShown>();World fieldsWorld;int[] fieldJobs=new int[1];float fieldSwept;internal int fieldsPainted,fieldsDrawn;
 void ClearFields(){foreach(var e in fields.Values)if(e.tex!=null)Destroy(e.tex);fields.Clear();farmKeepOffs.Clear();foreach(var r in farmRoadPictures.Values)if(r!=null)Destroy(r);farmRoadPictures.Clear();fieldJobs=new int[1];}
 // Level farmland: a hill's farm is terraced (HillRelief.cs), and a town or gateway has no field under it.
 bool FieldTile(Tile n)
 {
  if(n==null||!n.seen||n.gateLink>0)return false;int land=IsoKnownTerrain(n);if(land<0||land==2||land==5||land==17||PixelArt.IsWater(land))return false;bool inView=world.Visible(n.x,n.y);
  return (inView?n.farm:n.rememberedFarm)&&!(inView?viewCities.ContainsKey(n.y*world.Width+n.x):!string.IsNullOrEmpty(n.rememberedCity));
 }
 // A hill's farm has the same fields, laid over its slopes (HillReliefMap.cs); where they reach over its edge the level tiles draw them.
 bool HillField(Tile n)
 {
  if(n==null||!n.seen||n.gateLink>0||IsoKnownTerrain(n)!=2||!ReliefOn)return false;bool inView=world.Visible(n.x,n.y);
  return (inView?n.farm:n.rememberedFarm)&&!(inView?viewCities.ContainsKey(n.y*world.Width+n.x):!string.IsNullOrEmpty(n.rememberedCity));
 }
 FieldShown FieldsOf(Tile source)
 {
  if(fieldsWorld!=world){ClearFields();fieldsWorld=world;}int cell=source.y*world.Width+source.x;float now=Time.realtimeSinceStartup;FieldShown e;if(!fields.TryGetValue(cell,out e)){e=new FieldShown();fields[cell]=e;}e.used=now;if(e.roomJob!=null&&(e.roomJob.IsCompleted||!compositeBudgetOn))
  {
   var done=e.roomJob;e.roomJob=null;try{done.Wait();var laid=e.roomSite;LandOn(laid,done.Result);e.site=laid;e.shape=e.roomShape;}catch(Exception x){Debug.LogException(x);}
  }
  if(!LookDue(cell,e.due,true))return e;e.due=now;
  var site=new FarmFields.Site{col=source.x,row=source.y,width=world.Sphere?world.Width:0};bool any=false;long shape=7;for(int k=0;k<7;k++){var n=k==6?source:world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);site.farm[k]=FieldTile(n)||HillField(n);site.road[k]=n!=null&&n.seen&&(world.Visible(n.x,n.y)?n.road:n.rememberedRoad);/* never a road built out of sight */any|=site.farm[k];shape=shape*4+(site.farm[k]?1:0)+(site.road[k]?2:0);}
  if(!any||PixelArt.IsWater(IsoKnownTerrain(source))){e.site=null;e.sig=0;e.roomJob=null;if(e.tex!=null){Destroy(e.tex);e.tex=null;}return e;}
  var shut=new bool[9];for(int k=0;k<9;k++){var n=world.Step(source.x,source.y,k%3-1,k/3-1);int land=n==null?0:k==4?IsoKnownTerrain(source):IsoKnownTerrain(n);shut[k]=n!=null&&!HillField(n)&&(land<0||land==2||land==5||land==17||PixelArt.IsWater(land)||land==7&&!FieldTile(n)||n.gateLink>0);shape=shape*2+(shut[k]?1:0);}
  int river=IsoKnownTerrain(source)==7&&site.farm[6]?RiverMaskOf(source):0;
  // The rivers of the seven tiles, so that a farm keeps to its own bank (FarmBanks.cs).
  for(int k=0;k<7;k++){var n=k==6?source:world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);unchecked{shape=shape*1000003+FieldRiver(n);}}
  int ore=site.farm[6]&&OreInField(source)?1+((source.x*73+source.y*151)&0x7fffffff)%6:0;shape=shape*7+ore;
  if(e.site==null||shape!=e.shape)
  {
   // How much room the fields have takes some milliseconds to work out, so on the map a worker thread does it (30 Dec 2026).
   if(e.roomJob!=null&&e.roomShape==shape)return e;var masks=new int[7];var nx=new int[7];var ny=new int[7];for(int k=0;k<7;k++){var n=k==6?source:world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(n!=null){nx[k]=n.x;ny[k]=n.y;masks[k]=FieldRiver(n);}}int x=source.x,y=source.y;float size=ore>0?ResourceRegistry.Scale[source.resource]:0;Vector2 shift=ore>0&&(river>0||IsoKnownTerrain(source)==7)?RiverOre(source):Vector2.zero;
   Func<PixelArt.FieldLand> room=()=>{var r=PixelArt.FieldsBy(shut,x,y,masks,nx,ny);if(ore>0)r.room=OrePatch(r.room,ore-1,size,x*31+y*17,shift);return r;};
   if(compositeBudgetOn){e.roomSite=site;e.roomShape=shape;e.roomJob=PaintAside(room);}else{e.roomJob=null;LandOn(site,room());e.site=site;e.shape=shape;}
  }
  return e;
 }
 int FieldRiver(Tile t){if(t==null||IsoKnownTerrain(t)!=7)return 0;int mask=RiverMaskOf(t);return mask==0?PixelArt.Pool:mask;}
 static void LandOn(FarmFields.Site s,PixelArt.FieldLand l){s.room=l.room;s.bank=l.bank;s.keep=l.keep;s.side=l.side;}
 // Stone and ore are not ploughed over (owner, 29 Dec 2026: a lump of copper lay across the crops of a farm): the fields leave the patch
 // it stands on (DrawResourceArt) as open ground with a hedge round it, as they do a river's bank.
 bool OreInField(Tile t){return t.resource>0&&t.resource<ResourceRegistry.Count&&ResourceRegistry.All[t.resource-1].develop==ResourceRegistry.Develop.Mine&&world.ResourceSeen(0,t.resource);}
 // On a river tile the marker stands on the dry bank, a little up (DrawTileUpper), so its patch does too.
 Vector2 RiverOre(Tile t){double fx,fy,wide;PixelArt.DrySpot(world.Hex,RiverMaskOf(t),(t.x*7+t.y*3)%3,out fx,out fy,out wide);return new Vector2((float)(fx-.5)*64,(float)(fy-.5)*PixelArt.HH-10);}
 internal static float[] OrePatch(float[] room,int spot,float size,int turn,Vector2 shift)
 {
  int W=FarmFields.RW,H=FarmFields.RH;if(room==null){room=new float[W*H];for(int p=0;p<room.Length;p++)room[p]=99;}
  float cx=(spot%3-1)*9+shift.x,cy=(spot/3%2)*4+6-9.5f*size+shift.y,rx=10.5f*size,ry=7.5f*size;
  for(int j=0;j<H;j++)for(int i=0;i<W;i++){float x=i-FarmFields.Room-32+.5f-cx,y=j-FarmFields.Room-20+.5f-cy,a=Mathf.Atan2(y/ry,x/rx),edge=1+.15f*Mathf.Sin(a*2+turn)+.13f*Mathf.Sin(a*3+turn*2.3f)+.07f*Mathf.Sin(a*5+turn*4.1f)/* no plain oval */,d=(Mathf.Sqrt(x*x/(rx*rx)+y*y/(ry*ry))-edge)*ry;room[j*W+i]=Math.Min(room[j*W+i],Math.Max(0,d));}
  return room;
 }
 int FieldCrop(Tile t,float x,float y){if(IsoKnownTerrain(world.At(t.x,t.y))==2)return -1;var s=FieldsOf(world.At(t.x,t.y)).site;int grows=s==null?-1:FarmFields.Grows(s,x,y);return grows==0||grows==1?grows:-1;}
 void DrawFields(Tile source,Rect ground)
 {
  if(Event.current.type!=EventType.Repaint)return;var e=FieldsOf(source);
  if(e.job!=null&&e.job.IsCompleted&&PaceRoom()){PaceIn(11);if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{e.tex=PictureOf(e.job.Result,FarmFields.Wide(e.next),FarmFields.Tallness(e.next),e.tex);e.scale=e.next.scale;e.sig=e.nextSig;e.shown=e.nextShape;fieldsPainted++;}e.job=null;PaceOut();}
  if(e.site==null)return;Vector2 a=ToPixels(ground.min),b=ToPixels(ground.max);double k=Math.Round((b.x-a.x)/64.0*1000)/1000;if(k<=0)return;/* painted for the zoom it is seen at and drawn pixel for pixel, as the ground is; meanwhile the last one is shown (29 Dec 2026) */long sig=e.shape*31+(long)(k*1000);
  // While the zoom is moving the picture already there is stretched; it is painted anew once the zoom rests, not at every step (ChatGPT's review).
  float at=Time.realtimeSinceStartup;if(e.zoom!=k){e.zoom=k;e.zoomed=at;}bool rested=e.tex==null||e.shown!=e.shape||at-e.zoomed>.1f||at-e.began>.6f;
  if(sig!=e.sig&&e.job==null&&rested&&PaintersFree())
  {
   var s=new FarmFields.Site{col=e.site.col,row=e.site.row,width=e.site.width,farm=e.site.farm,road=e.site.road,room=e.site.room,bank=e.site.bank,keep=e.site.keep,side=e.site.side,scale=k};var count=fieldJobs;Interlocked.Increment(ref count[0]);e.next=s;e.nextSig=sig;e.nextShape=e.shape;e.began=at;
   e.job=PaintAside(()=>{try{return FarmFields.Paint(s);}finally{Interlocked.Decrement(ref count[0]);}});
  }
  if(e.tex==null)return;Vector2 mid=(a+b)/2;float w=e.tex.width,h=e.tex.height;if(Math.Abs(e.scale-k)>.0005){w=(float)(w*k/e.scale);h=(float)(h*k/e.scale);}
  float x=Mathf.Round(mid.x-(float)(FarmFields.Side*k)),y=Mathf.Round(mid.y-(float)(FarmFields.High*k));Vector2 p=FromPixels(new Vector2(x,y)),q=FromPixels(new Vector2(x+w,y+h));GUI.DrawTexture(Rect.MinMaxRect(p.x,p.y,q.x,q.y),e.tex);fieldsDrawn++;
  float now=Time.realtimeSinceStartup;if(now-fieldSwept>5&&fields.Count>1200){fieldSwept=now;var old=new List<int>();foreach(var f in fields)if(now-f.Value.used>8&&(f.Value.job==null||f.Value.job.IsCompleted))old.Add(f.Key);foreach(int c in old){if(fields[c].tex!=null)Destroy(fields[c].tex);fields.Remove(c);}}
 }
}
}
