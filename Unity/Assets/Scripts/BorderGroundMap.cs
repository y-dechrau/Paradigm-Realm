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
 // The shade over the land outside a city's own, in the city's screen: one sheet, larger than the view so that a small scroll only moves it.
 // around: how far round the city the land is bright besides its kingdom's own.
 Texture2D cityShade;int cityShadeLeft,cityShadeTop;long cityShadeSig;Color32[] cityShadePixels;internal int cityShadesPainted;internal double cityShadeMs;
 void DrawCityShade(City city,float s,float cx,float cy,Rect view,int around)
 {
  if(Event.current.type!=EventType.Repaint||!world.Hex)return;const int Spare=126;/* pixels of scrolling; its half, like every corner, falls on the painter's mesh of three, so the edge never shivers */
  Vector2 mid=ToPixels(new Vector2(cx,cy)),a=ToPixels(view.min),b=ToPixels(view.max);mid=new Vector2(Mathf.Round(mid.x),Mathf.Round(mid.y));double scale=Math.Round(GUI.matrix.m00*s*1000)/1000;if(scale<=0)return;
  var r=new BorderGround.Area{col=city.x,row=city.y,width=world.Sphere?world.Width:0,scale=scale,left=cityShadeLeft,top=cityShadeTop,wide=Mathf.CeilToInt(b.x-a.x)+Spare+4,high=Mathf.CeilToInt(b.y-a.y)+Spare+4};
  // The sheet stays where it is while it covers the view, and is laid anew with the view in its middle.
  if(cityShade==null||mid.x+r.left>a.x||mid.y+r.top>a.y||mid.x+r.left+r.wide<b.x||mid.y+r.top+r.high<b.y){r.left=Mathf.FloorToInt((a.x-mid.x)/3)*3-Spare/2;r.top=Mathf.FloorToInt((a.y-mid.y)/3)*3-Spare/2;}cityShadeLeft=r.left;cityShadeTop=r.top;
  double low=r.top/scale/30,deep=(r.top+r.high)/scale/30,west=r.left/scale/64,east=(r.left+r.wide)/scale/64;r.dj=(int)Math.Floor(low)-3;r.rows=(int)Math.Ceiling(deep)+4-r.dj;r.di=(int)Math.Floor(west-Math.Max(r.dj+r.rows,0)*.5)-3;r.cols=(int)Math.Ceiling(east-Math.Min(r.dj,0)*.5)+4-r.di;
  r.bright=new bool[r.cols*r.rows];r.other=new int[r.cols*r.rows];long sig=17;unchecked{sig=sig*31+city.id;sig=sig*31+(long)(scale*1000);sig=sig*31+r.left;sig=sig*31+r.top;sig=sig*31+r.wide;sig=sig*31+r.high;sig=sig*31+world.seed;sig=sig*31+city.y*world.Width+city.x;}
  for(int j=0;j<r.rows;j++)for(int i=0;i<r.cols;i++)
  {
   int di=r.di+i,dj=r.dj+j;double at=di+dj*.5;if(at<west-3||at>east+3)continue;bool lit=Math.Max(Math.Max(Math.Abs(di),Math.Abs(dj)),Math.Abs(di+dj))<=around;int theirs=0;
   if(!lit){var t=world.StepIn(city.x,city.y,di,dj,9999);if(t!=null&&t.seen){int o=world.KnownOwner(t);lit=o==city.owner;if(!lit&&o>=0)theirs=o+2;}}
   r.bright[j*r.cols+i]=lit;r.other[j*r.cols+i]=theirs;unchecked{sig=sig*31+(lit?1:2+theirs);}
  }
  if(cityShade==null||sig!=cityShadeSig)
  {
   if(cityShade==null||cityShade.width!=r.wide||cityShade.height!=r.high){if(cityShade!=null)Destroy(cityShade);cityShade=new Texture2D(r.wide,r.high,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};cityShadePixels=new Color32[r.wide*r.high];}
   var clock=System.Diagnostics.Stopwatch.StartNew();var dark=BorderGround.Shade(r);for(int y=0;y<r.high;y++)for(int x=0;x<r.wide;x++)cityShadePixels[(r.high-1-y)*r.wide+x]=new Color32(255,255,255,dark[y*r.wide+x]);
   cityShade.SetPixels32(cityShadePixels);cityShade.Apply(false);cityShadeSig=sig;cityShadesPainted++;cityShadeMs=Math.Max(cityShadeMs,clock.Elapsed.TotalMilliseconds);
  }
  Vector2 p=FromPixels(new Vector2(mid.x+r.left,mid.y+r.top)),q=FromPixels(new Vector2(mid.x+r.left+r.wide,mid.y+r.top+r.high));var was=GUI.color;GUI.color=new Color(.04f,.05f,.08f,.55f);GUI.DrawTexture(Rect.MinMaxRect(p.x,p.y,q.x,q.y),cityShade);GUI.color=was;
 }
 void DrawBorder(Tile source,Tile t,bool visible,Rect ground,float strength)
 {
  if(Event.current.type!=EventType.Repaint||!world.Hex||t.owner<0||t.owner>=nations.Length)return;if(bordersWorld!=world){ClearBorders();bordersWorld=world;}
  int cell=source.y*world.Width+source.x;float now=Time.realtimeSinceStartup;BorderShown e;if(!borders.TryGetValue(cell,out e)){e=new BorderShown();borders[cell]=e;}e.used=now;
  if(LookDue(cell,e.due)||e.owner!=null&&e.owner[SeaGround.Centre]!=t.owner)
  {
   PaceIn(12);e.due=now;bool edge=false;
   for(int k=0;k<6&&!edge;k++){var n=world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);if(n==null||!n.seen||world.KnownOwner(n)!=t.owner)edge=true;}
   if(!edge){e.owner=null;e.known=0;}
   else
   {
    var own=new int[SeaGround.Count];long h=17;for(int k=0;k<SeaGround.Count;k++){int di=k%SeaGround.Cols-3,dj=k/SeaGround.Cols-2;if(di==0&&dj==0)own[k]=t.owner;else{var n=SeaStep(source,di,dj);own[k]=n!=null&&n.seen?world.KnownOwner(n):-1;}h=h*31+own[k]+2;}
    e.owner=own;e.known=h;
   }
   PaceOut();
  }
  if(e.job!=null&&e.job.IsCompleted&&PaceRoom()){PaceIn(11);if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{e.tex=PictureOf(e.job.Result,BorderGround.Wide(e.next),BorderGround.Tallness(e.next),e.tex);e.scale=e.next.scale;e.sig=e.nextSig;bordersPainted++;}e.job=null;PaceOut();}
  if(now-borderSwept>5&&borders.Count>900){borderSwept=now;var old=new List<int>();foreach(var f in borders)if(now-f.Value.used>8&&(f.Value.job==null||f.Value.job.IsCompleted))old.Add(f.Key);foreach(int c in old){if(borders[c].tex!=null)Destroy(borders[c].tex);borders.Remove(c);}if(!borders.ContainsKey(cell))return;}
  if(e.owner==null){if(e.tex!=null){Destroy(e.tex);e.tex=null;e.sig=-1;}return;}
  Vector2 a=ToPixels(ground.min),b=ToPixels(ground.max);double scale=Math.Round((b.x-a.x-GUI.matrix.m00)/64.0*1000)/1000;/* less the pixel by which tiles overlap, so the pictures meet exactly (ChatGPT.s review) */if(scale<=0)return;Color ink=nations[t.owner];int ir=(int)(ink.r*255),ig=(int)(ink.g*255),ib=(int)(ink.b*255);
  long sig=(e.known*1000003+(long)(scale*1000))*16777259+(ir<<16|ig<<8|ib);if(sig==-1)sig=-2;
  if(sig!=e.sig&&e.job==null&&PaintersFree())
  {
   var s=new BorderGround.Site{col=source.x,row=source.y,width=world.Sphere?world.Width:0,scale=scale,owner=e.owner,r=ir,g=ig,b=ib};var count=sandJobs;Interlocked.Increment(ref count[0]);e.next=s;e.nextSig=sig;
   e.job=PaintAside(()=>{try{return BorderGround.Paint(s);}finally{Interlocked.Decrement(ref count[0]);}});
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
