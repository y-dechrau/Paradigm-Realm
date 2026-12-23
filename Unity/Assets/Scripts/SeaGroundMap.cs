using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
public static partial class PixelArt {
 // How far the ground's wandering shore moves a place (the warp of WarpedHexTerrain), for the painted sea (SeaGround.cs). Thread-safe.
 public static void CoastWarp(double gx,double gy,out double ox,out double oy)
 {
  ox=(VNoise(gx/26.0,gy/26.0,101)-.5)*2*WarpBroad+(VNoise(gx/7.0,gy/7.0,103)-.5)*2*WarpFine;
  oy=((VNoise(gx/26.0,gy/26.0,107)-.5)*2*WarpBroad+(VNoise(gx/7.0,gy/7.0,109)-.5)*2*WarpFine)*.65;
 }
}
public partial class RealmGame {
 // The map's side of the painted sea (SeaGround.cs), kept as the sand is (SandGroundMap.cs): one picture for each tile that is water
 // or has water beside it, for the zoom last seen, painted on a worker thread; the one before is shown until the new one is ready.
 // Only what the player knows goes to the painter, so unseen land never shows as shallows.
 sealed class SeaShown{public float due,used;public long sig=-1,nextSig,known;public int mouths;public int[] land;public Texture2D tex;public double scale;public Task<uint[]> job;public SeaGround.Site next;}
 readonly Dictionary<int,SeaShown> seas=new Dictionary<int,SeaShown>();World seasWorld;float seaSwept;internal int seasPainted,seasDrawn;
 void ClearSeas(){foreach(var e in seas.Values)if(e.tex!=null)Destroy(e.tex);seas.Clear();}
  Tile SeaStep(Tile from,int di,int dj){var t=SeaWalk(from,di,dj,true);return t!=null?t:SeaWalk(from,di,dj,false);}/* either way round, so the edge of a map does not hide a tile that is on it */
 Tile SeaWalk(Tile from,int di,int dj,bool rowsFirst){var t=from;if(!rowsFirst)for(int k=0;k<Math.Abs(di)&&t!=null;k++)t=world.Step(t.x,t.y,di>0?1:-1,0);for(int k=0;k<Math.Abs(dj)&&t!=null;k++)t=world.Step(t.x,t.y,0,dj>0?1:-1);if(rowsFirst)for(int k=0;k<Math.Abs(di)&&t!=null;k++)t=world.Step(t.x,t.y,di>0?1:-1,0);return t;}
 void DrawSea(Tile source,Rect ground)
 {
  if(Event.current.type!=EventType.Repaint||PixelArt.Skin==2)return;int mine=IsoKnownTerrain(source);if(mine<0)return;if(seasWorld!=world){ClearSeas();seasWorld=world;}
  int cell=source.y*world.Width+source.x;float now=Time.realtimeSinceStartup;SeaShown e;if(!seas.TryGetValue(cell,out e)){e=new SeaShown();seas[cell]=e;}e.used=now;
  if(now>=e.due)
  {
   e.due=now+.6f+(cell%13)*.03f;bool wet=PixelArt.IsWater(mine);
   if(!wet){for(int k=0;k<6&&!wet;k++){int n=IsoKnownTerrain(world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]));if(n>=0&&PixelArt.IsWater(n))wet=true;}}
   if(!wet){e.land=null;e.known=0;}
   else
   {
    var land=new int[SeaGround.Count];long h=17;for(int k=0;k<SeaGround.Count;k++){int di=k%SeaGround.Cols-3,dj=k/SeaGround.Cols-2;land[k]=di==0&&dj==0?mine:IsoKnownTerrain(SeaStep(source,di,dj));h=h*31+land[k]+2;}
    int mouths=0,mask=RiverMaskOf(source);if(mine==7||PixelArt.IsWater(mine))for(int k=0;k<6;k++)if((mask>>k&1)!=0){int n=IsoKnownTerrain(world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]));if(mine==7?n>=0&&PixelArt.IsWater(n):n==7)mouths|=1<<k;}
    e.land=land;e.mouths=mouths;e.known=h*31+mouths+1;
   }
  }
  if(e.job!=null&&e.job.IsCompleted){if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{if(e.tex!=null)Destroy(e.tex);var cv=new PixelCanvas(SeaGround.Wide(e.next),SeaGround.Tallness(e.next));Array.Copy(e.job.Result,cv.p,cv.p.Length);e.tex=PixelTexture(cv);e.scale=e.next.scale;e.sig=e.nextSig;seasPainted++;}e.job=null;}
  if(now-seaSwept>5&&seas.Count>900){seaSwept=now;var old=new List<int>();foreach(var f in seas)if(now-f.Value.used>8&&(f.Value.job==null||f.Value.job.IsCompleted))old.Add(f.Key);foreach(int c in old){if(seas[c].tex!=null)Destroy(seas[c].tex);seas.Remove(c);}if(!seas.ContainsKey(cell))return;}
  if(e.land==null){if(e.tex!=null){Destroy(e.tex);e.tex=null;e.sig=-1;}return;}
  Vector2 a=ToPixels(ground.min),b=ToPixels(ground.max);double scale=Math.Round((b.x-a.x)/64.0*1000)/1000;if(scale<=0)return;long sig=(e.known*1000003+(long)(scale*1000))*7+PixelArt.Skin;if(sig==-1)sig=-2;
  if(sig!=e.sig&&e.job==null&&Volatile.Read(ref sandJobs[0])<16)
  {
   var s=new SeaGround.Site{skin=PixelArt.Skin,col=source.x,row=source.y,width=world.Sphere?world.Width:0,scale=scale,land=e.land,mouths=e.mouths};var count=sandJobs;Interlocked.Increment(ref count[0]);e.next=s;e.nextSig=sig;
   e.job=Task.Run(()=>{try{return SeaGround.Paint(s);}finally{Interlocked.Decrement(ref count[0]);}});
  }
  if(e.tex!=null)
  {
   Vector2 mid=(a+b)/2;float w=e.tex.width,h=e.tex.height;if(Math.Abs(e.scale-scale)>.0005){w=(float)(w*scale/e.scale);h=(float)(h*scale/e.scale);}
   float x=Mathf.Round(mid.x-(float)(FarmFields.Side*scale)),y=Mathf.Round(mid.y-(float)(FarmFields.High*scale));Vector2 p=FromPixels(new Vector2(x,y)),q=FromPixels(new Vector2(x+w,y+h));GUI.DrawTexture(Rect.MinMaxRect(p.x,p.y,q.x,q.y),e.tex);seasDrawn++;
  }
 }
}
}
