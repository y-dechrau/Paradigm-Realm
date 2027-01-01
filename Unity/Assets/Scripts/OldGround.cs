using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
// The ground under the painted lands (PixelArt.ComposeHex): the sea and lakes, the shores and what lies beneath a river. It used to be
// painted on the main thread, six milliseconds of it a frame and more for every tile never seen before, which was most of the lag when the
// map was moved (measured 30 Dec 2026: up to 200 ms a frame). It is painted on worker threads now, all three frames of the water at once,
// and a tile whose picture is still being painted shows what it showed last, or plain ground of its colour.
public partial class RealmGame {
 sealed class GroundJob{public Task<uint[][]> task;public int[] frames;public int sig,index,w,h;public bool sharp;}
 sealed class GroundNow{public Texture2D[] frame=new Texture2D[3];public int terrain;public bool sharp;}
 readonly Dictionary<long,GroundJob> groundJobs=new Dictionary<long,GroundJob>();readonly Dictionary<int,GroundNow> groundNow=new Dictionary<int,GroundNow>();int[] groundBusy=new int[1];long isoTilePixels;
 // Enough for the widest view of open sea in its three frames; the oldest go when it is full.
 const long GroundPixels=40L<<20;readonly Dictionary<int,Texture2D> roadNow=new Dictionary<int,Texture2D>();
 // Jobs begun before the look of the land changed end with nobody waiting for them.
 void ForgetGround(){groundJobs.Clear();groundNow.Clear();roadNow.Clear();roadJobs.Clear();groundBusy=new int[1];isoTilePixels=0;}
 void KeepGround(long key,Texture2D tex)
 {
  isoTilePixels+=tex.width*tex.height;isoTiles[key]=tex;isoTileOrder.Enqueue(key);
  while(isoTilePixels>GroundPixels&&isoTileOrder.Count>1){long oldest=isoTileOrder.Dequeue();Texture2D gone;if(isoTiles.TryGetValue(oldest,out gone)&&gone!=null&&gone!=tex){isoTilePixels-=gone.width*gone.height;Destroy(gone);isoTiles.Remove(oldest);}}
 }
 static long GroundKey(int sig,int index,int frame,bool sharp){return ((long)(uint)sig<<32)|(uint)(index*8+frame+(sharp?4:0));}
 // The picture for what IsoGround has just worked out (isoN9, isoTones); null while there is none to show yet.
 Texture2D OldGround(Tile t,int index,int sig,int frame,int mask,bool moves,bool sharp)
 {
  Texture2D tex;long key=GroundKey(sig,index,frame,sharp),work=GroundKey(sig,index,0,sharp);
  if(!isoTiles.TryGetValue(key,out tex)||tex==null)
  {
   GroundJob job;if(groundJobs.TryGetValue(work,out job))TakeGround(work,job);
   else if(Volatile.Read(ref groundBusy[0])<Painters&&PaintersFree())
   {
    LookVolcanoReady();var n9=(int[])isoN9.Clone();var tones=world.Hex&&NewLook.On?(int[])isoTones.Clone():null;int x=t.x,y=t.y;var busy=groundBusy;Interlocked.Increment(ref busy[0]);
    job=new GroundJob{sig=sig,index=index,sharp=sharp,frames=moves?new[]{0,1,2}:new[]{0},w=PixelArt.HW*(sharp?2:1),h=PixelArt.HH*(sharp?2:1)};var frames=job.frames;
    job.task=PaintAside(()=>{try{var all=new uint[3][];foreach(int f in frames){var cv=PixelArt.ComposeHex(n9,x,y,f,mask,tones);all[f]=(sharp?PixelArt.Scale2x(cv):cv).p;}return all;}finally{Interlocked.Decrement(ref busy[0]);}});groundJobs[work]=job;
   }
   isoTiles.TryGetValue(key,out tex);
  }
  isoFound=tex!=null;if(isoFound){isoShown[index]=tex;return tex;}Texture2D last;return isoShown.TryGetValue(index,out last)&&last!=null?last:null;
 }
 void TakeGround(long work,GroundJob job)
 {
  if(!job.task.IsCompleted||!PaceRoom())return;PaceIn(13);groundJobs.Remove(work);
  if(job.task.IsFaulted)Debug.LogException(job.task.Exception);
  else foreach(int f in job.frames)
  {
   Texture2D live;if(isoTiles.TryGetValue(GroundKey(job.sig,job.index,f,job.sharp),out live)&&live!=null)continue;/* this frame of it was never let go */
   if(paceRows.Length!=job.w*job.h)paceRows=new uint[job.w*job.h];var px=job.task.Result[f];for(int y=0;y<job.h;y++)Array.Copy(px,y*job.w,paceRows,(job.h-1-y)*job.w,job.w);
   var tex=new Texture2D(job.w,job.h,TextureFormat.BGRA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};tex.SetPixelData(paceRows,0);tex.Apply(false,true);KeepGround(GroundKey(job.sig,job.index,f,job.sharp),tex);
  }
  PaceOut();
 }
 // Finished for tiles that have left the view: nobody asks for them again, so they are let go now and then.
 void SweepGround(){if(roadJobs.Count>100){var past=new List<string>();foreach(var r in roadJobs)if(r.Value.IsCompleted)past.Add(r.Key);foreach(string k in past)roadJobs.Remove(k);}if(groundJobs.Count<400)return;var done=new List<long>();foreach(var g in groundJobs)if(g.Value.task.IsCompleted)done.Add(g.Key);foreach(long k in done)groundJobs.Remove(k);}
 // The tile's old ground on the map. always: water or a river, which it is; else a land whose painted ground may leave a hole at a shore.
 void DrawOldGround(Tile source,Tile t,int i,int j,int frame,Rect ground,bool always)
 {
  int cell=source.y*world.Width+source.x;SandShown e=null;
  if(!always&&GroundKindNow(source)>=0){if(sandsWorld==world)sands.TryGetValue(cell,out e);if(e==null||e.due<=0||e.shut==0){PlainGround(source,t,ground);return;}}/* its painted ground will cover it whole */
  bool sharp=isoWidth>=64;GroundNow now;if(!groundNow.TryGetValue(cell,out now)){now=new GroundNow();groundNow[cell]=now;}
  if(LookTurn(cell)||now.sharp!=sharp||now.terrain!=t.terrain){now.frame[0]=now.frame[1]=now.frame[2]=null;now.sharp=sharp;now.terrain=t.terrain;}
  var tex=now.frame[frame];
  if(tex==null){tex=IsoGround(t,i,j,frame);if(tex!=null&&isoFound)now.frame[frame]=tex;}
  if(tex==null)PlainGround(source,t,ground);else GUI.DrawTexture(ground,tex);
 }
 bool isoFound;
 // One colour, for the moment until the picture is there.
 void PlainGround(Tile source,Tile t,Rect ground)
 {
  int land=world.ShownTerrain(source,t.terrain);uint c=PixelArt.PlainTone(land);var was=GUI.color;GUI.color=new Color(((c>>16)&255)/255f*was.r,((c>>8)&255)/255f*was.g,(c&255)/255f*was.b,was.a);GUI.DrawTexture(ground,IsoPicture(4,5,0));GUI.color=was;
 }
 // The road on a tile, asked anew when it is the tile's turn; a road picture not yet drawn waits for a frame with room for it.
 bool roadLazy,roadPut;
 Texture2D TileRoadNow(Tile source,Tile t)
 {
  if(!compositeBudgetOn)return TileRoad(source,t);int cell=source.y*world.Width+source.x;Texture2D had;bool known=roadNow.TryGetValue(cell,out had);
  if(known&&!LookTurn(cell)&&(had!=null)==(t.road||had!=null&&source.oldWay!=0))return had;
  roadLazy=true;roadPut=false;Texture2D road;PaceIn(3);try{road=TileRoad(source,t);}finally{roadLazy=false;PaceOut();}if(roadPut)return had;roadNow[cell]=road;return road;
 }
 // What a road's picture needs, worked out at once, or for a road of the map (roadLazy) on a worker thread: false until it is there.
 readonly Dictionary<string,Task> roadJobs=new Dictionary<string,Task>();
 bool Aside<T>(string key,Func<T> make,out T made)
 {
  if(!roadLazy){made=make();return true;}made=default(T);Task job;
  if(!roadJobs.TryGetValue(key,out job))
  {
   if(PaintersFree()&&roadJobs.Count<200){var count=sandJobs;Interlocked.Increment(ref count[0]);roadJobs[key]=PaintAside(()=>{try{return make();}finally{Interlocked.Decrement(ref count[0]);}});}
   roadPut=true;return false;
  }
  if(!job.IsCompleted||!PaceSpare()){roadPut=true;return false;}roadJobs.Remove(key);if(job.IsFaulted){Debug.LogException(job.Exception);roadPut=true;return false;}made=((Task<T>)job).Result;return true;
 }
 bool HexRoadAside(int a,int b,out PixelCanvas made){return Aside("road/"+a+"/"+b,()=>PixelArt.HexRoad(a&63,b&7,b>>3,PixelArt.RoadFine,a>>6),out made);}
 // Within PaceIn: is there still time?
 bool PaceSpare(){return paceSpent+paceClock.Elapsed.TotalMilliseconds<PaceMs;}
}
public static partial class PixelArt {
 // The colour of a kind of land seen from afar, for a tile whose picture is still being painted.
 internal static uint PlainTone(int t)
 {
  if(t<0)return 0xff000000u;if(t==4)return Rgb(20,62,146);if(t==12)return Rgb(44,150,176);if(IsWater(t))return Rgb(40,110,170);
  if(t==17&&Skin==2)return MagmaGround.Mean;int kind=PaintedKind(t);uint c=kind==0?SandGround.Mean:kind>0?LandGround.Mean(kind):t==5||t==2?Rgb(112,118,84):Rgb(104,140,66);return Skin==0?c:SkinTone(c,t,Skin);
 }
}
}
