using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
public partial class RealmGame {
 // The map's side of the soft border (BorderGround.cs), kept as the sea is (SeaGroundMap.cs): one picture for each owned tile with
 // other ground beside it, for the zoom last seen, painted on a worker thread. Only owners the player knows go to the painter.
 // A border may lie a little outside its tile, so it is drawn after the ground of the rows round it (DrawLookRows, FlushBorders).
 sealed class BorderShown{public float due,used;public long sig=-1,nextSig,known;public int[] owner;public Texture2D tex;public double scale;public Task<uint[]> job;public BorderGround.Site next;}
 struct BorderDue{public Tile source,t;public bool visible;public Rect ground;}
 readonly Dictionary<int,BorderShown> borders=new Dictionary<int,BorderShown>();readonly List<BorderDue> bordersDue=new List<BorderDue>();World bordersWorld;float borderSwept;internal int bordersPainted,bordersDrawn;
 void ClearBorders(){foreach(var e in borders.Values)if(e.tex!=null)Destroy(e.tex);borders.Clear();}
 void FlushBorders(){foreach(var d in bordersDue)DrawBorder(d.source,d.t,d.visible,d.ground,1f);bordersDue.Clear();}
 void DrawBorder(Tile source,Tile t,bool visible,Rect ground,float strength)
 {
  if(Event.current.type!=EventType.Repaint||!world.Hex||t.owner<0||t.owner>=nations.Length)return;if(bordersWorld!=world){ClearBorders();bordersWorld=world;}
  int cell=source.y*world.Width+source.x;float now=Time.realtimeSinceStartup;BorderShown e;if(!borders.TryGetValue(cell,out e)){e=new BorderShown();borders[cell]=e;}e.used=now;
  if(now>=e.due||e.owner!=null&&e.owner[SeaGround.Centre]!=t.owner)
  {
   e.due=now+.6f+(cell%13)*.03f;bool edge=false;
   for(int k=0;k<6&&!edge;k++){var n=world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(n==null||!n.seen||world.KnownOwner(n)!=t.owner)edge=true;}
   if(!edge){e.owner=null;e.known=0;}
   else
   {
    var own=new int[SeaGround.Count];long h=17;for(int k=0;k<SeaGround.Count;k++){int di=k%SeaGround.Cols-3,dj=k/SeaGround.Cols-2;if(di==0&&dj==0)own[k]=t.owner;else{var n=SeaStep(source,di,dj);own[k]=n!=null&&n.seen?world.KnownOwner(n):-1;}h=h*31+own[k]+2;}
    e.owner=own;e.known=h;
   }
  }
  if(e.job!=null&&e.job.IsCompleted){if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{if(e.tex!=null)Destroy(e.tex);var cv=new PixelCanvas(BorderGround.Wide(e.next),BorderGround.Tallness(e.next));Array.Copy(e.job.Result,cv.p,cv.p.Length);e.tex=PixelTexture(cv);e.scale=e.next.scale;e.sig=e.nextSig;bordersPainted++;}e.job=null;}
  if(now-borderSwept>5&&borders.Count>900){borderSwept=now;var old=new List<int>();foreach(var f in borders)if(now-f.Value.used>8&&(f.Value.job==null||f.Value.job.IsCompleted))old.Add(f.Key);foreach(int c in old){if(borders[c].tex!=null)Destroy(borders[c].tex);borders.Remove(c);}if(!borders.ContainsKey(cell))return;}
  if(e.owner==null){if(e.tex!=null){Destroy(e.tex);e.tex=null;e.sig=-1;}return;}
  Vector2 a=ToPixels(ground.min),b=ToPixels(ground.max);double scale=Math.Round((b.x-a.x-GUI.matrix.m00)/64.0*1000)/1000;/* less the pixel by which tiles overlap, so the pictures meet exactly (ChatGPT.s review) */if(scale<=0)return;Color ink=nations[t.owner];int ir=(int)(ink.r*255),ig=(int)(ink.g*255),ib=(int)(ink.b*255);
  long sig=(e.known*1000003+(long)(scale*1000))*16777259+(ir<<16|ig<<8|ib);if(sig==-1)sig=-2;
  if(sig!=e.sig&&e.job==null&&Volatile.Read(ref sandJobs[0])<16)
  {
   var s=new BorderGround.Site{col=source.x,row=source.y,width=world.Sphere?world.Width:0,scale=scale,owner=e.owner,r=ir,g=ig,b=ib};var count=sandJobs;Interlocked.Increment(ref count[0]);e.next=s;e.nextSig=sig;
   e.job=Task.Run(()=>{try{return BorderGround.Paint(s);}finally{Interlocked.Decrement(ref count[0]);}});
  }
  if(e.tex!=null)
  {
   Vector2 mid=(a+b)/2;float w=e.tex.width,h=e.tex.height;if(Math.Abs(e.scale-scale)>.0005){w=(float)(w*scale/e.scale);h=(float)(h*scale/e.scale);}
   float x=Mathf.Round(mid.x-(float)(BorderGround.Side*scale)),y=Mathf.Round(mid.y-(float)(BorderGround.High*scale));Vector2 p=FromPixels(new Vector2(x,y)),q=FromPixels(new Vector2(x+w,y+h));
   var was=GUI.color;GUI.color=new Color(1,1,1,(visible?1f:.72f)*strength);GUI.DrawTexture(Rect.MinMaxRect(p.x,p.y,q.x,q.y),e.tex);GUI.color=was;bordersDrawn++;
  }
 }
}
}
