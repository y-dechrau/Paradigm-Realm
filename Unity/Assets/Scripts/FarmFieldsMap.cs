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
 public static float[] FieldRoom(bool[] shut,int wx,int wy,int river)
 {
  int W=FarmFields.RW,H=FarmFields.RH,M=FarmFields.Room;bool any=river!=0;var n9=new int[9];for(int k=0;k<9;k++){n9[k]=shut[k]?1:0;if(shut[k])any=true;}if(!any)return null;
  var far=new float[W*H];int ox=(wx*2+(wy&1))*HW/2-HW/2,oy=wy*HR-HH/2;var stream=river!=0?HexRiver(river,(wx*7+wy*3)%3,0):null;
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){int hx=x-M,hy=y-M;bool no=WarpedHexTerrain(n9,ox+hx,oy+hy,hx-HW/2.0,hy-HH/2.0)==1;if(stream!=null&&hx>=0&&hy>=0&&hx<HW&&hy<HH&&(stream.Get(hx,hy)>>24)!=0)no=true;far[y*W+x]=no?0:99;}
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){int p=y*W+x;float d=far[p];if(x>0)d=Math.Min(d,far[p-1]+1);if(y>0){d=Math.Min(d,far[p-W]+1);if(x>0)d=Math.Min(d,far[p-W-1]+1.41f);if(x<W-1)d=Math.Min(d,far[p-W+1]+1.41f);}far[p]=d;}
  for(int y=H-1;y>=0;y--)for(int x=W-1;x>=0;x--){int p=y*W+x;float d=far[p];if(x<W-1)d=Math.Min(d,far[p+1]+1);if(y<H-1){d=Math.Min(d,far[p+W]+1);if(x<W-1)d=Math.Min(d,far[p+W+1]+1.41f);if(x>0)d=Math.Min(d,far[p+W-1]+1.41f);}far[p]=d;}
  return far;
 }
}
public partial class RealmGame {
 // The map's side of the fields (FarmFields.cs). One entry for each tile looked at: its picture for the zoom last seen, painted on a
 // worker thread; until a new one is ready the one before is shown. Only what the player knows to be farmed is drawn.
 sealed class FieldShown{public FarmFields.Site site;public long sig,shape;public float due,used;public Texture2D tex;public double scale;public Task<uint[]> job;public FarmFields.Site next;public long nextSig;}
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
  if(fieldsWorld!=world){ClearFields();fieldsWorld=world;}int cell=source.y*world.Width+source.x;float now=Time.realtimeSinceStartup;FieldShown e;if(!fields.TryGetValue(cell,out e)){e=new FieldShown();fields[cell]=e;}e.used=now;if(now<e.due)return e;e.due=now+.6f+(cell%13)*.03f;
  var site=new FarmFields.Site{col=source.x,row=source.y,width=world.Sphere?world.Width:0};bool any=false;long shape=7;for(int k=0;k<7;k++){var n=k==6?source:world.Step(source.x,source.y,World.HexDi[k],World.HexDj[k]);site.farm[k]=FieldTile(n)||HillField(n);site.road[k]=n!=null&&n.seen&&(world.Visible(n.x,n.y)?n.road:n.rememberedRoad);/* never a road built out of sight */any|=site.farm[k];shape=shape*4+(site.farm[k]?1:0)+(site.road[k]?2:0);}
  if(!any||PixelArt.IsWater(IsoKnownTerrain(source))){e.site=null;e.sig=0;if(e.tex!=null){Destroy(e.tex);e.tex=null;}return e;}
  var shut=new bool[9];for(int k=0;k<9;k++){var n=world.Step(source.x,source.y,k%3-1,k/3-1);int land=n==null?0:k==4?IsoKnownTerrain(source):IsoKnownTerrain(n);shut[k]=n!=null&&!HillField(n)&&(land<0||land==2||land==5||land==17||PixelArt.IsWater(land)||land==7&&!FieldTile(n)||n.gateLink>0);shape=shape*2+(shut[k]?1:0);}
  int river=IsoKnownTerrain(source)==7&&site.farm[6]?RiverMaskOf(source):0;shape=shape*1000003+river;
  if(e.site==null||shape!=e.shape){site.room=PixelArt.FieldRoom(shut,source.x,source.y,river);e.site=site;e.shape=shape;}return e;
 }
 int FieldCrop(Tile t,float x,float y){if(IsoKnownTerrain(world.At(t.x,t.y))==2)return -1;var s=FieldsOf(world.At(t.x,t.y)).site;int grows=s==null?-1:FarmFields.Grows(s,x,y);return grows==0||grows==1?grows:-1;}
 void DrawFields(Tile source,Rect ground)
 {
  if(Event.current.type!=EventType.Repaint)return;var e=FieldsOf(source);
  if(e.job!=null&&e.job.IsCompleted){if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{if(e.tex!=null)Destroy(e.tex);var cv=new PixelCanvas(FarmFields.Wide(e.next),FarmFields.Tallness(e.next));Array.Copy(e.job.Result,cv.p,cv.p.Length);e.tex=SoftTexture(cv);e.tex.mipMapBias=-.5f;e.scale=e.next.scale;e.sig=e.nextSig;fieldsPainted++;}e.job=null;}
  if(e.site==null)return;Vector2 a=ToPixels(ground.min),b=ToPixels(ground.max);double k=Math.Round((b.x-a.x)/64.0*1000)/1000;if(k<=0)return;/* painted once at the art's own two pixels to a design pixel, whatever the zoom (20 Dec 2026, night): the picture is enlarged or reduced as the painted trees and ground are, so the fields keep the same pixels as everything round them */long sig=e.shape*31+(long)(FarmFields.Texel*1000);
  if(sig!=e.sig&&e.job==null&&Volatile.Read(ref fieldJobs[0])<16)
  {
   var s=new FarmFields.Site{col=e.site.col,row=e.site.row,width=e.site.width,farm=e.site.farm,road=e.site.road,room=e.site.room,scale=FarmFields.Texel};var count=fieldJobs;Interlocked.Increment(ref count[0]);e.next=s;e.nextSig=sig;
   e.job=Task.Run(()=>{try{return FarmFields.Paint(s);}finally{Interlocked.Decrement(ref count[0]);}});
  }
  if(e.tex==null)return;Vector2 mid=(a+b)/2;float w=e.tex.width,h=e.tex.height;if(Math.Abs(e.scale-k)>.0005){w=(float)(w*k/e.scale);h=(float)(h*k/e.scale);}
  float x=Mathf.Round(mid.x-(float)(FarmFields.Side*k)),y=Mathf.Round(mid.y-(float)(FarmFields.High*k));Vector2 p=FromPixels(new Vector2(x,y)),q=FromPixels(new Vector2(x+w,y+h));GUI.DrawTexture(Rect.MinMaxRect(p.x,p.y,q.x,q.y),e.tex);fieldsDrawn++;
  float now=Time.realtimeSinceStartup;if(now-fieldSwept>5&&fields.Count>2500){fieldSwept=now;var old=new List<int>();foreach(var f in fields)if(now-f.Value.used>8&&(f.Value.job==null||f.Value.job.IsCompleted))old.Add(f.Key);foreach(int c in old){if(fields[c].tex!=null)Destroy(fields[c].tex);fields.Remove(c);}}
 }
}
}
