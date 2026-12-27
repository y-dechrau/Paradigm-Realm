using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
public static partial class PixelArt {
 // What lies under the painted sand, and what sand fades to on a neighbour's tile: the same sand with nothing on it.
 static uint LookBase(int t,int gx,int gy,int frame){if(t==3)return Shade(SandGround.Mean,.97+.06*VNoise(gx/40.0,gy/28.0,949));if(t==18)return LandGround.Bedrock(gx+.25,gy+.25,0);/* the same slabs, coarser: the painted picture thins out over them at the shore */int k=t>=0&&t!=7?LandGround.Kind(t):0;return k!=0?Shade(LandGround.Mean(k),.97+.06*VNoise(gx/40.0,gy/28.0,949)):Ground(t,gx,gy,frame);}
 // The painted ground of a kind of land: -1 none, 0 desert sand, else LandGround's kind (22 Dec 2026).
 public static int PaintedKind(int t){return t==3?0:t<0?-1:LandGround.Kind(t)==0?-1:LandGround.Kind(t);}
}
public partial class RealmGame {
 // The map's side of the desert sand (SandGround.cs), kept as the fields are (FarmFieldsMap.cs): one picture for each desert tile looked
 // at, for the zoom last seen, painted on a worker thread; the one before is shown until the new one is ready.
 sealed class SandShown{public float due,used;public int shut=-1,round;public int[] lands;public long sig;public Texture2D tex;public double scale;public Task<uint[]> job;public SandGround.Site next;public long nextSig;}
 readonly Dictionary<int,SandShown> sands=new Dictionary<int,SandShown>();World sandsWorld;int[] sandJobs=new int[1];float sandSwept;internal int sandsPainted,sandsDrawn;
 void ClearSands(){foreach(var e in sands.Values)if(e.tex!=null)Destroy(e.tex);sands.Clear();sandJobs=new int[1];}
 // What the player knows round a tile of painted ground. shut: the neighbours that are not painted land (bits 0-8 the nine tiles, 9-14
 // the six sides); lands: the painted kind of each side, for SandGround.KindAt, null where all are this tile's own. Land not yet known says
 // nothing, so it ends nothing.
 int GroundLook(Tile source,int mine,out int[] lands)
 {
  int bits=0;lands=null;var kinds=new int[6];bool other=false;
  for(int k=0;k<9;k++){if(k==4)continue;var n=world.Step(source.x,source.y,k%3-1,k/3-1);if(n==null)continue;int land=IsoKnownTerrain(n);if(land>=0&&PixelArt.PaintedKind(land)<0)bits|=1<<k;}
  for(int k=0;k<6;k++){kinds[k]=-1;var n=world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(n==null)continue;int land=IsoKnownTerrain(n);if(land<0)continue;kinds[k]=PixelArt.PaintedKind(land);if(kinds[k]<0)bits|=1<<(9+k);else if(kinds[k]!=mine)other=true;}
  if(other)lands=kinds;return bits;
 }
 // The tile as the painter needs it; the room is worked out here, so call it off the main thread on the map.
 static void GroundRoom(SandGround.Site s,int shut)
 {
  var no=new bool[9];for(int k=0;k<9;k++)no[k]=(shut>>k&1)!=0;s.room=PixelArt.FieldRoom(no,s.col,s.row,s.river);if(shut>>9!=0){s.ends=new bool[6];for(int k=0;k<6;k++)s.ends[k]=(shut>>(9+k)&1)!=0;}
 }
 void DrawSand(Tile source,Rect ground)
 {
  if(Event.current.type!=EventType.Repaint)return;int mine=PixelArt.PaintedKind(IsoKnownTerrain(source));if(mine<0)return;bool stream=IsoKnownTerrain(source)==7,painted=stream&&PixelArt.Skin!=2;/* the Depths keep the old river, which is part of the ground beneath: the turf ends at its banks */int own=stream&&!painted?RiverMaskOf(source):0;if(sandsWorld!=world){ClearSands();sandsWorld=world;}
  int cell=source.y*world.Width+source.x;float now=Time.realtimeSinceStartup;SandShown e;if(!sands.TryGetValue(cell,out e)){e=new SandShown();sands[cell]=e;}e.used=now;
  if(now>=e.due){e.due=now+.6f+(cell%13)*.03f;e.shut=GroundLook(source,mine,out e.lands);e.round=0;if(e.lands!=null)foreach(int k in e.lands)e.round=e.round*10+k+1;}
  if(e.job!=null&&e.job.IsCompleted){if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{if(e.tex!=null)Destroy(e.tex);var cv=new PixelCanvas(SandGround.Wide(e.next),SandGround.Tallness(e.next));Array.Copy(e.job.Result,cv.p,cv.p.Length);e.tex=PixelTexture(cv);e.scale=e.next.scale;e.sig=e.nextSig;sandsPainted++;}e.job=null;}
  Vector2 a=ToPixels(ground.min),b=ToPixels(ground.max);double scale=Math.Round((b.x-a.x)/64.0*1000)/1000;if(scale<=0)return;long sig=((e.shut+1L)*1000003+(long)(scale*1000))*31+mine+own*37L+e.round*7368787L;
  if(sig!=e.sig&&e.job==null&&Volatile.Read(ref sandJobs[0])<16)
  {
   var s=new SandGround.Site{skin=PixelArt.Skin,kind=mine,river=own,col=source.x,row=source.y,width=world.Sphere?world.Width:0,scale=scale,lands=e.lands};int shut=e.shut;var count=sandJobs;Interlocked.Increment(ref count[0]);e.next=s;e.nextSig=sig;
   e.job=Task.Run(()=>{try{GroundRoom(s,shut);return SandGround.Paint(s);}finally{Interlocked.Decrement(ref count[0]);}});
  }
  if(e.tex!=null&&(!painted||RiverReady(cell)))
  {
   Vector2 mid=(a+b)/2;float w=e.tex.width,h=e.tex.height;if(Math.Abs(e.scale-scale)>.0005){w=(float)(w*scale/e.scale);h=(float)(h*scale/e.scale);}
   float x=Mathf.Round(mid.x-(float)(FarmFields.Side*scale)),y=Mathf.Round(mid.y-(float)(FarmFields.High*scale));Vector2 p=FromPixels(new Vector2(x,y)),q=FromPixels(new Vector2(x+w,y+h));GUI.DrawTexture(Rect.MinMaxRect(p.x,p.y,q.x,q.y),e.tex);sandsDrawn++;
  }
  if(now-sandSwept>5&&sands.Count>900){sandSwept=now;var old=new List<int>();foreach(var f in sands)if(now-f.Value.used>8&&(f.Value.job==null||f.Value.job.IsCompleted))old.Add(f.Key);foreach(int c in old){if(sands[c].tex!=null)Destroy(sands[c].tex);sands.Remove(c);}}
 }
}
}
