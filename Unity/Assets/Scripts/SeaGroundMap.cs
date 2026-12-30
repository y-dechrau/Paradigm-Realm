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
public static partial class PixelArt {
 // The first sea's own pixel near the shore (BasePixel, and the shallows of LookGrade), for a river's mouth that opens into it. Thread-safe.
 public static uint FirstWater(int t,int gx,int gy,double d){uint c=BasePixel(t,gx,gy,0,0);if(d<24){double k=1-d/24.0;c=MixC(c,Rgb(64,206,214),.6*k*Math.Sqrt(k));}return c;}
}
public partial class RealmGame {
 // Which sea the map shows. The owner put the first one back on 27 Dec 2026 ("return the sea and the lakes back to origional look"):
 // the pixel-art water of PixelArt (BasePixel, LookGrade), stepping through its three frames. The painted sea of 23 Dec stays here,
 // unused, except for the mouths of rivers. Both follow the same wandering shore, so whatever asks where the shore runs
 // (SeaGround.IsSea, ShoreNear) is right for either.
 internal static bool SeaIsPainted=false;
 // The map's side of the painted sea (SeaGround.cs), kept as the sand is (SandGroundMap.cs): one picture for each tile that is water
 // or has water beside it, for the zoom last seen, painted on a worker thread; the one before is shown until the new one is ready.
 // Only what the player knows goes to the painter, so unseen land never shows as shallows.
 sealed class SeaShown{public float due,used;public long sig=-1,nextSig,known;public int mouths,widths;public int[] land;public Texture2D tex;public Texture2D[] more;/* frames 1 and 2 */public double scale;public Task<uint[][]> job;public SeaGround.Site next;}
 readonly Dictionary<int,SeaShown> seas=new Dictionary<int,SeaShown>();World seasWorld;float seaSwept;internal int seasPainted,seasDrawn;
 void ClearSeas(){foreach(var e in seas.Values)SeaDrop(e);seas.Clear();}
  Tile SeaStep(Tile from,int di,int dj){var t=SeaWalk(from,di,dj,true);return t!=null?t:SeaWalk(from,di,dj,false);}/* either way round, so the edge of a map does not hide a tile that is on it */
 Tile SeaWalk(Tile from,int di,int dj,bool rowsFirst){var t=from;if(!rowsFirst)for(int k=0;k<Math.Abs(di)&&t!=null;k++)t=world.Step(t.x,t.y,di>0?1:-1,0);for(int k=0;k<Math.Abs(dj)&&t!=null;k++)t=world.Step(t.x,t.y,0,dj>0?1:-1);if(rowsFirst)for(int k=0;k<Math.Abs(di)&&t!=null;k++)t=world.Step(t.x,t.y,di>0?1:-1,0);return t;}
 // Frames of the sea a second (the first sea stepped at 2.5; these melt into each other, so slower). The sea moves where the living countryside does (Settings), on land in view.
 const float SeaRate=1.25f;void SeaDrop(SeaShown e){if(e.tex!=null)Destroy(e.tex);e.tex=null;if(e.more!=null)foreach(var t in e.more)if(t!=null)Destroy(t);e.more=null;}
 bool SeaMoves{get{return AmbientOn;}}
 // What the player knows of the land and water round a tile: the shore for the sea, the jetties and the dunes, and the mouths of rivers.
 void SeaLook(Tile source,int mine,SeaShown e)
 {
   bool wet=PixelArt.IsWater(mine);
   if(!wet){for(int k=0;k<6&&!wet;k++){int n=IsoKnownTerrain(world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]));if(n>=0&&PixelArt.IsWater(n))wet=true;}}
   if(!wet){e.land=null;e.known=0;}
   else
   {
    var land=new int[SeaGround.Count];long h=17;for(int k=0;k<SeaGround.Count;k++){int di=k%SeaGround.Cols-3,dj=k/SeaGround.Cols-2;land[k]=di==0&&dj==0?mine:IsoKnownTerrain(SeaStep(source,di,dj));h=h*31+land[k]+2;}
    int mouths=0,mask=RiverMaskOf(source);if(mine==7||PixelArt.IsWater(mine))for(int k=0;k<6;k++)if((mask>>k&1)!=0){int n=IsoKnownTerrain(world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]));if(mine==7?n>=0&&PixelArt.IsWater(n):n==7)mouths|=1<<k;}
    // How wide the river is that comes to each mouth, by its own tile's reckoning, so that both tiles paint it alike.
    int widths=0;for(int k=0;k<6;k++)if((mouths>>k&1)!=0){int m=mine==7?mask:RiverMaskOf(world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k])),side=mine==7?k:(k+3)%6;widths|=((m>>(PixelArt.RiverWidthShift+2*side))&3)<<(2*k);}
    e.land=land;e.mouths=mouths;e.widths=widths;e.known=(h*31+mouths+1)*31+widths;
   }
 }
 // What is known round a tile, looked at again about twice a second. The river asks before the sea is drawn, so that it ends at the shore from the first.
 SeaShown SeaAround(Tile source,int mine)
 {
  if(seasWorld!=world){ClearSeas();seasWorld=world;}int cell=source.y*world.Width+source.x;float now=Time.realtimeSinceStartup;SeaShown e;if(!seas.TryGetValue(cell,out e)){e=new SeaShown();seas[cell]=e;}e.used=now;
  if(LookDue(cell,e.due,true)){e.due=now;SeaLook(source,mine,e);}return e;
 }
 // For whoever stands at the shore or keeps off it: jetties, towns by the water, dunes. They ask for themselves, because the sea is no longer
 // drawn, or looked at, on tiles without a river's mouth. null: no water beside it that the player knows of.
 SeaShown ShoreOf(Tile source){if(PixelArt.Skin==2)return null;int mine=IsoKnownTerrain(source);if(mine<0)return null;var e=SeaAround(source,mine);return e.land==null?null:e;}
 // While only the mouths of rivers are painted (SeaIsPainted false), every other tile is passed over: is there water beside this river, or a
 // river beside this water? Looked at when it is the tile's turn. One that had a mouth is seen through until its picture is gone.
 byte[] mouthNear;World mouthWorld;
 bool MouthNear(int cell,Tile source,int mine)
 {
  if(mouthWorld!=world||mouthNear==null||mouthNear.Length!=world.tiles.Length){mouthNear=new byte[world.tiles.Length];mouthWorld=world;}
  if(mouthNear[cell]==0||LookTurn(cell))
  {
   bool wet=PixelArt.IsWater(mine),near=false;if(wet||mine==7)for(int k=0;k<6&&!near;k++){int n=IsoKnownTerrain(world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]));near=mine==7?n>=0&&PixelArt.IsWater(n):n==7;}
   mouthNear[cell]=(byte)(near?2:1);
  }
  if(mouthNear[cell]==2)return true;SeaShown e;return seasWorld==world&&seas.TryGetValue(cell,out e)&&(e.tex!=null||e.job!=null);
 }
 void DrawSea(Tile source,Rect ground,bool visible)
 {
  if(Event.current.type!=EventType.Repaint||PixelArt.Skin==2)return;int mine=IsoKnownTerrain(source);if(mine<0)return;int cell=source.y*world.Width+source.x;if(!SeaIsPainted&&!MouthNear(cell,source,mine))return;float now=Time.realtimeSinceStartup;var e=SeaAround(source,mine);
  if(e.job!=null&&e.job.IsCompleted&&PaceRoom()){PaceIn(11);if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{int pw=SeaGround.Wide(e.next),ph=SeaGround.Tallness(e.next);var got=e.job.Result;e.tex=PictureOf(got[0],pw,ph,e.tex);if(got[1]==null){if(e.more!=null)foreach(var m in e.more)if(m!=null)Destroy(m);e.more=null;}else{if(e.more==null)e.more=new Texture2D[2];for(int k=0;k<2;k++)e.more[k]=PictureOf(got[k+1],pw,ph,e.more[k]);}e.scale=e.next.scale;e.sig=e.nextSig;seasPainted++;}e.job=null;PaceOut();}
  if(now-seaSwept>5&&seas.Count>900){seaSwept=now;var old=new List<int>();foreach(var f in seas)if(now-f.Value.used>8&&(f.Value.job==null||f.Value.job.IsCompleted))old.Add(f.Key);foreach(int c in old){SeaDrop(seas[c]);seas.Remove(c);}if(!seas.ContainsKey(cell))return;}
  if(e.land==null||!SeaIsPainted&&e.mouths==0){if(e.tex!=null){SeaDrop(e);e.sig=-1;}return;}
  Vector2 a=ToPixels(ground.min),b=ToPixels(ground.max);double scale=Math.Round((b.x-a.x)/64.0*1000)/1000;if(scale<=0)return;bool moving=SeaIsPainted&&SeaMoves&&scale>=.7;long sig=((e.known*1000003+(long)(scale*1000))*7+PixelArt.Skin)*2+(moving?1:0);if(sig==-1)sig=-2;
  if(sig!=e.sig&&e.job==null&&PaintersFree())
  {
   var s=new SeaGround.Site{skin=PixelArt.Skin,col=source.x,row=source.y,width=world.Sphere?world.Width:0,scale=scale,land=e.land,mouths=e.mouths,widths=e.widths,first=!SeaIsPainted};var count=sandJobs;bool lively=moving;/* the job's own, or one would be made for it at every call */Interlocked.Increment(ref count[0]);e.next=s;e.nextSig=sig;
   e.job=PaintAside(()=>{try{var first=SeaGround.Paint(s);uint[] second=null,third=null;if(lively){second=SeaGround.Paint(new SeaGround.Site{skin=s.skin,col=s.col,row=s.row,width=s.width,scale=s.scale,land=s.land,mouths=s.mouths,widths=s.widths,phase=1});third=SeaGround.Paint(new SeaGround.Site{skin=s.skin,col=s.col,row=s.row,width=s.width,scale=s.scale,land=s.land,mouths=s.mouths,widths=s.widths,phase=2});}return new[]{first,second,third};}finally{Interlocked.Decrement(ref count[0]);}});
  }
  if(e.tex!=null)
  {
   Vector2 mid=(a+b)/2;float w=e.tex.width,h=e.tex.height;if(Math.Abs(e.scale-scale)>.0005){w=(float)(w*scale/e.scale);h=(float)(h*scale/e.scale);}
   float x=Mathf.Round(mid.x-(float)(FarmFields.Side*scale)),y=Mathf.Round(mid.y-(float)(FarmFields.High*scale));Vector2 p=FromPixels(new Vector2(x,y)),q=FromPixels(new Vector2(x+w,y+h));var at=Rect.MinMaxRect(p.x,p.y,q.x,q.y);seasDrawn++;
   // The sea plays three frames round as the first sea did (owner, 23 Dec 2026), each melting into the next: waves roll in, foam and ripples come and go.
   if(e.more!=null&&SeaMoves&&visible){float T=Time.realtimeSinceStartup*SeaRate;int f=(int)T%3,g=(f+1)%3;float k=T-Mathf.Floor(T);k=k*k*(3-2*k);GUI.DrawTexture(at,f==0?e.tex:e.more[f-1]);var was=GUI.color;GUI.color=new Color(was.r,was.g,was.b,was.a*k);GUI.DrawTexture(at,g==0?e.tex:e.more[g-1]);GUI.color=was;}
   else GUI.DrawTexture(at,e.tex);
  }
 }
}
}
