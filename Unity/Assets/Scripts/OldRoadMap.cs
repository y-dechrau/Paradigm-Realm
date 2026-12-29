using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
public partial class RealmGame {
 // The map's side of the old highways (OldRoadGround.cs), kept as the rivers are (RiverGroundMap.cs): one picture for each such tile
 // and zoom, painted on a worker thread and laid on the ground before fields and the player's own roads.
 sealed class OldRoadPicture{public float due,used;public long sig=-1,nextSig;public int arms,terrain;public long shore,nextShore;/* the shoreline it was painted for */public Texture2D tex;public double scale;public Task<uint[]> job;public OldRoadGround.Site next;}
 readonly Dictionary<int,OldRoadPicture> oldRoads=new Dictionary<int,OldRoadPicture>();World oldRoadsWorld;float oldRoadsSwept;internal int oldRoadsDrawn;
 void ClearOldRoads(){foreach(var e in oldRoads.Values)if(e.tex!=null)Destroy(e.tex);oldRoads.Clear();}
 // Which ways it goes on: to the next tile's piece, to the old city it came from, or into land the player has not seen.
 int OldRoadArms(Tile t)
 {
  int arms=0;for(int k=0;k<6;k++){if((t.oldWay>>(k%3)&1)==0)continue;var n=world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);if(n==null)continue;
   if(n.seen&&(world.OldBridgeWays(n,world.KnownTile(n))>>k&1)!=0){arms|=1<<k;continue;}/* up to the shore, where its bridge begins */
   if(!n.seen){arms|=1<<k;continue;}/* it runs on into the unknown whatever is there, so that its end tells nothing */
   if(n.oldSite==OldWorld.City||n.oldSite==OldWorld.SandCity||(n.oldWay>>(k%3)&1)!=0&&world.OldRoadShown(n,world.KnownTile(n)))arms|=1<<k;}
  return arms;
 }
 void DrawOldRoad(Tile source,Tile t,Rect ground)
 {
  if(source.oldWay==0||Event.current.type!=EventType.Repaint||!world.OldRoadShown(source,t))return;if(oldRoadsWorld!=world){ClearOldRoads();oldRoadsWorld=world;}
  int cell=source.y*world.Width+source.x;float now=Time.realtimeSinceStartup;OldRoadPicture e;if(!oldRoads.TryGetValue(cell,out e)){e=new OldRoadPicture();oldRoads[cell]=e;}e.used=now;
  if(now>=e.due){e.due=now+.6f+(cell%13)*.03f;e.arms=OldRoadArms(source);e.terrain=t.terrain;}
  if(e.job!=null&&e.job.IsCompleted){if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{if(e.tex!=null)Destroy(e.tex);var g=new SandGround.Site{scale=e.next.scale};var cv=new PixelCanvas(SandGround.Wide(g),SandGround.Tallness(g));Array.Copy(e.job.Result,cv.p,cv.p.Length);e.tex=PixelTexture(cv);e.scale=e.next.scale;e.sig=e.nextSig;e.shore=e.nextShore;}e.job=null;}
  if(now-oldRoadsSwept>5&&oldRoads.Count>400){oldRoadsSwept=now;var old=new List<int>();foreach(var f in oldRoads)if(now-f.Value.used>8&&(f.Value.job==null||f.Value.job.IsCompleted))old.Add(f.Key);foreach(int c in old){if(oldRoads[c].tex!=null)Destroy(oldRoads[c].tex);oldRoads.Remove(c);}}
  Vector2 a=ToPixels(ground.min),b=ToPixels(ground.max);double scale=Math.Round((b.x-a.x)/64.0*1000)/1000;if(scale<=0)return;long sig=((long)(scale*1000)*64+e.arms)*8+source.oldWay;sig=sig*32+e.terrain;var sea=SeaAround(source,t.terrain);var land=sea.land;if(land!=null)sig=sig*1000003+sea.known;if(sig==-1)sig=-2;
  if(sig!=e.sig&&e.job==null&&Volatile.Read(ref sandJobs[0])<16)
  {
   var s=new OldRoadGround.Site{col=source.x,row=source.y,width=world.Sphere?world.Width:0,axes=source.oldWay,arms=e.arms,terrain=e.terrain,scale=scale,land=land};var count=sandJobs;Interlocked.Increment(ref count[0]);e.next=s;e.nextSig=sig;e.nextShore=land==null?0:sea.known;
   e.job=Task.Run(()=>{try{return OldRoadGround.Paint(s);}finally{Interlocked.Decrement(ref count[0]);}});
  }
  if(e.tex==null||e.shore!=(land==null?0:sea.known))return;/* a coast has just come to light: nothing for a moment, sooner than a road on the water */Vector2 mid=(a+b)/2;float w=e.tex.width,h=e.tex.height;if(Math.Abs(e.scale-scale)>.0005){w=(float)(w*scale/e.scale);h=(float)(h*scale/e.scale);}
  float x=Mathf.Round(mid.x-(float)(FarmFields.Side*scale)),y=Mathf.Round(mid.y-(float)(FarmFields.High*scale));Vector2 p=FromPixels(new Vector2(x,y)),q=FromPixels(new Vector2(x+w,y+h));GUI.DrawTexture(Rect.MinMaxRect(p.x,p.y,q.x,q.y),e.tex);oldRoadsDrawn++;
 }
}
}
