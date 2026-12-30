using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
public partial class RealmGame {
 // The map's side of the painted rivers (RiverGround.cs), kept as the sea is (SeaGroundMap.cs): one picture for each river
 // tile and zoom with its two further frames, painted on a worker thread and laid over the river of the ground picture.
 sealed class RiverShown{public int[] land;/* where its sea lies, for a river that ends at the first sea */public float due,used;public long sig=-1,nextSig,shape;public int mask;public bool[] water;public double outX,outY;public bool flows;public Texture2D tex;public Texture2D[] more;public double scale;public Task<uint[][]> job;public RiverGround.Site next;}
 readonly Dictionary<int,RiverShown> rivers=new Dictionary<int,RiverShown>();World riversWorld;float riverSwept;internal int riversPainted,riversDrawn;
 void RiverDrop(RiverShown e){if(e.tex!=null)Destroy(e.tex);e.tex=null;if(e.more!=null)foreach(var t in e.more)if(t!=null)Destroy(t);e.more=null;}
 void ClearRivers(){foreach(var e in rivers.Values)RiverDrop(e);rivers.Clear();}
 // The turf of a river's tile runs on under the river, whose picture has banks of its own; so it waits until that picture is there.
 bool RiverReady(int cell){RiverShown e;return riversWorld==world&&rivers.TryGetValue(cell,out e)&&e.tex!=null;}
 // Apart from DrawRiver, which every tile of land calls every frame: what a job carries with it is made at the top of the method it is in.
 RiverGround.Site RiverSite(Tile source,RiverShown e,double scale,int phase){return new RiverGround.Site{col=source.x,row=source.y,width=world.Sphere?world.Width:0,water=e.water,mask=e.mask,outX=e.outX,outY=e.outY,flows=e.flows,scale=scale,phase=phase};}
 void RiverBegin(Tile source,RiverShown e,double scale,bool moving,long sig)
 {
  var land=e.land;var s=RiverSite(source,e,scale,0);var s1=RiverSite(source,e,scale,1);var s2=RiverSite(source,e,scale,2);var count=sandJobs;Interlocked.Increment(ref count[0]);e.next=s;e.nextSig=sig;
  e.job=PaintAside(()=>{try{var field=RiverGround.FieldOf(s);var first=RiverGround.Paint(s,field);uint[] second=null,third=null;if(moving){second=RiverGround.Paint(s1,field);third=RiverGround.Paint(s2,field);}if(land!=null)foreach(var p in new[]{first,second,third})if(p!=null)SeaGround.EndAtShore(land,s.col,s.row,s.scale,p,RiverGround.Wide(s));return new[]{first,second,third};}finally{Interlocked.Decrement(ref count[0]);}});
 }
 void DrawRiver(Tile source,Rect ground,bool visible)
 {
  if(Event.current.type!=EventType.Repaint||PixelArt.Skin==2||IsoKnownTerrain(source)!=7)return;if(riversWorld!=world){ClearRivers();riversWorld=world;}
  int cell=source.y*world.Width+source.x;float now=Time.realtimeSinceStartup;RiverShown e;if(!rivers.TryGetValue(cell,out e)){e=new RiverShown();rivers[cell]=e;}e.used=now;
  if(LookDue(cell,e.due))
  {
   PaceIn(12);e.due=now;int mask=RiverMaskOf(source),variant=(source.x*7+source.y*3)%3;long shape=(long)mask*4+variant+1;var sh=SeaIsPainted?null:SeaAround(source,7);e.land=sh!=null&&sh.mouths!=0?sh.land:null;if(e.land!=null)foreach(int l in e.land)shape=shape*31+l+2;
   if(shape!=e.shape||e.water==null)
   {
    var cv=PixelArt.RiverShape(true,mask,variant);var water=new bool[RiverGround.W*RiverGround.H];for(int wy=0;wy<RiverGround.H;wy++)for(int wx=0;wx<RiverGround.W;wx++)water[wy*RiverGround.W+wx]=(cv.Get(wx,wy)>>24)!=0;
    int down=((mask>>PixelArt.RiverDownShift)&7)-1;e.flows=down>=0&&down<6;e.outX=e.flows?LookEdgeX[down]:0;e.outY=e.flows?LookEdgeY[down]:0;e.water=water;e.mask=mask;e.shape=shape;
   }
   PaceOut();
  }
  if(e.job!=null&&e.job.IsCompleted&&PaceRoom()){PaceIn(11);if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{int pw=RiverGround.Wide(e.next),ph=RiverGround.Tallness(e.next);var got=e.job.Result;e.tex=PictureOf(got[0],pw,ph,e.tex);if(got[1]==null){if(e.more!=null)foreach(var m in e.more)if(m!=null)Destroy(m);e.more=null;}else{if(e.more==null)e.more=new Texture2D[2];for(int k=0;k<2;k++)e.more[k]=PictureOf(got[k+1],pw,ph,e.more[k]);}e.scale=e.next.scale;e.sig=e.nextSig;riversPainted++;}e.job=null;PaceOut();}
  if(now-riverSwept>5&&rivers.Count>900){riverSwept=now;var old=new List<int>();foreach(var f in rivers)if(now-f.Value.used>8&&(f.Value.job==null||f.Value.job.IsCompleted))old.Add(f.Key);foreach(int c in old){RiverDrop(rivers[c]);rivers.Remove(c);}if(!rivers.ContainsKey(cell))return;}
  if(e.water==null)return;
  Vector2 a=ToPixels(ground.min),b=ToPixels(ground.max);double scale=Math.Round((b.x-a.x)/64.0*1000)/1000;if(scale<=0)return;bool moving=SeaMoves&&scale>=.7;long sig=((e.shape*1000003+(long)(scale*1000))*7+PixelArt.Skin)*2+(moving?1:0);if(sig==-1)sig=-2;
  if(sig!=e.sig&&e.job==null&&PaintersFree())
  {
   RiverBegin(source,e,scale,moving,sig);
  }
  if(e.tex==null)return;
  Vector2 mid=(a+b)/2;float w=e.tex.width,h=e.tex.height;if(Math.Abs(e.scale-scale)>.0005){w=(float)(w*scale/e.scale);h=(float)(h*scale/e.scale);}
  float x=Mathf.Round(mid.x-(float)(FarmFields.Side*scale)),y=Mathf.Round(mid.y-(float)(FarmFields.High*scale));Vector2 p=FromPixels(new Vector2(x,y)),q=FromPixels(new Vector2(x+w,y+h));var at=Rect.MinMaxRect(p.x,p.y,q.x,q.y);riversDrawn++;
  if(e.more!=null&&SeaMoves&&visible){float T=Time.realtimeSinceStartup*SeaRate;int f=(int)T%3,g=(f+1)%3;float k=T-Mathf.Floor(T);k=k*k*(3-2*k);GUI.DrawTexture(at,f==0?e.tex:e.more[f-1]);var was=GUI.color;GUI.color=new Color(was.r,was.g,was.b,was.a*k);GUI.DrawTexture(at,g==0?e.tex:e.more[g-1]);GUI.color=was;}
  else GUI.DrawTexture(at,e.tex);
 }
}
}
