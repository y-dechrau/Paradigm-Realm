using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
// The pace of the map's own work (owner, 30 Dec 2026: "when navigating through the main map there is still too much lag"). Each tile's
// ground, river, field, border and hill is a picture painted on a worker thread. What the main thread does for them was done whenever it
// fell due: dozens of finished pictures were taken up in one frame, and tiles that came into view together were all looked at again
// together, over and over. Now each frame has a few milliseconds for it, and the rest waits for the next.
public partial class RealmGame {
 const double PaceMs=4;int paceFrame=-1,paceOf=30,paceAt;double paceSpent;readonly Stopwatch paceClock=new Stopwatch();
 void PaceStep()
 {
  if(paceFrame==Time.frameCount)return;paceFrame=Time.frameCount;paceSpent=0;
  if(++paceAt>=paceOf){paceAt=0;paceOf=Mathf.Clamp(Mathf.RoundToInt(.7f/Mathf.Max(.004f,Time.smoothDeltaTime)),6,120);}
 }
 // Is it this tile's turn to be looked at again? Every tile once in about .7 of a second, so many each frame and never all at once. seen: when
 // it was last looked at, 0 for never: then now, if this frame has the time (must: whether it has or not).
 bool LookTurn(int cell){PaceStep();return cell%paceOf==paceAt;}
 bool LookDue(int cell,float seen,bool must=false){PaceStep();return seen<=0?must||paceSpent<PaceMs:cell%paceOf==paceAt;}
 // May another finished picture be taken up in this frame?
 bool PaceRoom(){PaceStep();return paceSpent<PaceMs;}
 // Around whatever is done for LookDue and PaceRoom, so that it is counted. They do not nest.
 void PaceIn(int lap){paceLap=Lap.Now;Lap.To(lap);paceClock.Restart();}int paceLap;
 void PaceOut(){paceSpent+=paceClock.Elapsed.TotalMilliseconds;Lap.To(paceLap);}
 // The painters leave the processor to the game itself: a few fewer than it has threads, and below it in rank.
 internal static readonly int Painters=Mathf.Clamp(Environment.ProcessorCount-4,2,12);
 internal static Task<T> PaintAside<T>(Func<T> paint)
 {
  int skin=PixelArt.Skin+1;return Task.Run(()=>{var me=Thread.CurrentThread;var rank=me.Priority;try{PixelArt.skinOfJob=skin;me.Priority=System.Threading.ThreadPriority.BelowNormal;return paint();}finally{PixelArt.skinOfJob=0;me.Priority=rank;}});
 }
 bool PaintersFree(){return Volatile.Read(ref sandJobs[0])+Volatile.Read(ref fieldJobs[0])+Volatile.Read(ref reliefJobs[0])<Painters;}
 // A finished picture as the graphics card has it. The painters' colours are laid in memory just as this format wants them, so a row is copied
 // whole, and a picture of the same size is written over the one before.
 static uint[] paceRows=new uint[0];
 internal static Texture2D PictureOf(uint[] px,int w,int h,Texture2D was=null)
 {
  if(was!=null&&(was.width!=w||was.height!=h||was.format!=TextureFormat.BGRA32)){Destroy(was);was=null;}
  if(was==null)was=new Texture2D(w,h,TextureFormat.BGRA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
  if(paceRows.Length!=w*h)paceRows=new uint[w*h];for(int y=0;y<h;y++)Array.Copy(px,y*w,paceRows,(h-1-y)*w,w);
  was.SetPixelData(paceRows,0);was.Apply(false,false);return was;
 }
 // When the view last moved, by any means.
 float mapMovedAt=-9,mapWasI,mapWasJ,mapWasZoom;
 bool MapMoving{get{return Time.realtimeSinceStartup-mapMovedAt<.4f;}}
 void NoteMapMove(){if(mapWasI==camI&&mapWasJ==camJ&&mapWasZoom==isoWidth)return;mapWasI=camI;mapWasJ=camJ;mapWasZoom=isoWidth;mapMovedAt=Time.realtimeSinceStartup;}
}
}
