using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
// The mini-map's painter (owner, 30 Dec 2026: "minimap needs to render faster"). Before, the whole picture and then the close-up were
// painted between frames, four thousandths of a second at a time, one after the other: more than half a second for a move to show, and a blurred
// close-up meanwhile. Now the game's own thread only notes what every tile shows (Ground), and the picture and the close-up are painted
// from that note by several worker threads at once and shown together. Nothing here may ask the world or draw: a note, once made, never changes.
public static class MiniPainter {
 public sealed class Ground {
  public int W,H,top;public bool wrap,rows;public float share;
  public int[] key;     // what a tile shows: 0 unknown, 1 water, 2 land, 10 + owner
  public Color32[] ink; // its colour on this layer
  public bool[] land;   // known to be dry land, whoever owns it
  public Color[] border;// the colour of each people's border
  public Color32 unknown;
  public bool[] plain;  // every tile that can have a say in a pixel nearest to this one shows the same: no vote is needed
  public float Shift(int y){return rows&&(y&1)!=0?.5f:0f;}
 }
 static int Hands{get{return Math.Max(1,Math.Min(6,Environment.ProcessorCount-2));}}
 const int Band=12;
 internal static bool Joins=true;// off only to photograph the map as it was (MiniProbe.cs)
 // work(first,last,...) for bands of rows, on several threads; it returns when all are done.
 public static void Rows(int count,Action<int,int> work){
  if(Hands==1||count<=Band){work(0,count);return;}
  Parallel.For(0,(count+Band-1)/Band,new ParallelOptions{MaxDegreeOfParallelism=Hands},b=>work(b*Band,Math.Min(count,(b+1)*Band)));}
 public static void Prepare(Ground g){
  var plain=new bool[g.key.Length];int reach=Mathf.CeilToInt(1.9f/g.share);
  Rows(g.H,(from,to)=>{for(int y=from;y<to;y++)for(int x=0;x<g.W;x++){int k=g.key[y*g.W+x];bool same=true;
   for(int dy=-reach;dy<=reach&&same;dy++){int qy=y+dy;if(qy<0||qy>=g.H)continue;for(int dx=-3;dx<=3;dx++){int qx=x+dx;if(qx<0||qx>=g.W){if(!g.wrap)continue;qx=(qx+g.W)%g.W;}if(g.key[qy*g.W+qx]!=k){same=false;break;}}}
   plain[y*g.W+x]=same;}});
  g.plain=plain;}
 // A picture whose corner is at column x0, row y0 of the world, scale pixels a column and rowPixels a row, with its borders.
 public static Color32[] Picture(Ground g,int tw,int th,float scale,float rowPixels,float x0,float y0,bool wrap,out int[] kinds){
  if(g.plain==null)Prepare(g);var pixels=new Color32[tw*th];var keys=new int[tw*th];
  Rows(th,(from,to)=>{var vote=new Vote();for(int py=from;py<to;py++)Row(g,vote,py,tw,th,scale,rowPixels,x0,y0,pixels,keys);});
  var made=(Color32[])pixels.Clone();Rows(th,(from,to)=>Edge(g,pixels,made,keys,tw,th,wrap,from,to));kinds=keys;return made;}
 sealed class Vote{public readonly int[] key=new int[12],at=new int[12];public readonly float[] sum=new float[12],near=new float[12];public readonly float[] dx=new float[16],dy=new float[16];public readonly int[] row=new int[16],tile=new int[16];}
 // One row of pixels: the tiles round each pixel vote for their group, near tiles counting most, which rounds the borders.
 static void Row(Ground g,Vote v,int py,int tw,int th,float scale,float rowPixels,float x0,float y0,Color32[] pixels,int[] keys){
  int W=g.W,H=g.H;float share=rowPixels/scale,reach=1.18f*scale,reach2=reach*reach;float fy=(py+.5f)/rowPixels-.5f+y0;int r0=Math.Max(0,Mathf.FloorToInt(fy-1.2f/share*.75f)),r1=Math.Min(H-1,Mathf.CeilToInt(fy+1.2f/share*.75f));
  for(int px=0;px<tw;px++){int to=(th-1-py)*tw+px;
   float nearest=float.MaxValue;int nearAt=-1;
   for(int ry=r0;ry<=r1;ry++){float dy=(ry-fy)*rowPixels;if(dy>reach||dy<-reach)continue;float fx=(px+.5f)/scale-.5f-g.Shift(ry+g.top)+x0;int c=Mathf.RoundToInt(fx);
    for(int k=c-1;k<=c+1;k++){int qx=k;if(qx<0||qx>=W){if(!g.wrap)continue;qx=(qx%W+W)%W;}float dx=(k-fx)*scale,d=dx*dx+dy*dy;if(d<=reach2&&d<nearest){nearest=d;nearAt=ry*W+qx;}}}
   if(nearAt<0){keys[to]=0;pixels[to]=g.unknown;continue;}
   if(g.plain[nearAt]){keys[to]=g.key[nearAt];pixels[to]=g.ink[nearAt];continue;}
   int n=0;
   for(int ry=r0;ry<=r1;ry++){float dy=(ry-fy)*rowPixels;if(dy>reach||dy<-reach)continue;float fx=(px+.5f)/scale-.5f-g.Shift(ry+g.top)+x0;int c=Mathf.RoundToInt(fx);
    for(int k=c-1;k<=c+1;k++){int qx=k;if(qx<0||qx>=W){if(!g.wrap)continue;qx=(qx%W+W)%W;}float dx=(k-fx)*scale,d=dx*dx+dy*dy;if(d>reach2)continue;
     int at=ry*W+qx;float weight=reach-Mathf.Sqrt(d);weight*=weight;int kind=g.key[at],slot=0;while(slot<n&&v.key[slot]!=kind)slot++;if(slot==n){if(n>=v.key.Length)continue;n++;v.key[slot]=kind;v.sum[slot]=0;v.at[slot]=at;v.near[slot]=float.MaxValue;}
     v.sum[slot]+=weight;if(d<v.near[slot]){v.near[slot]=d;v.at[slot]=at;}}}
   int best=0;for(int s=1;s<n;s++)if(v.sum[s]>v.sum[best])best=s;int shown=v.at[best];
   if(Joins&&g.land!=null&&!g.land[shown]&&n>1){int dry=Bridge(g,v,px,fy,r0,r1,scale,rowPixels,x0,reach);if(dry>=0){keys[to]=g.key[dry];pixels[to]=g.ink[dry];continue;}}
   keys[to]=v.key[best];pixels[to]=g.ink[shown];}}
 // Land one tile wide was outvoted by the water on both sides of it, so the two ends of a land bridge stood apart (owner, 1 Jan 2027: "why
 // doesnt the minimap show that the land is continuous"). Two land tiles that touch on the map are joined here by a strip, and a tile of land
 // by itself keeps its middle. The tile such a pixel belongs to, or -1 where the water is right.
 static int Bridge(Ground g,Vote v,int px,float fy,int r0,int r1,float scale,float rowPixels,float x0,float reach){
  float half=Mathf.Max(1.5f,.34f*scale),half2=half*half;int n=0;
  for(int ry=r0;ry<=r1;ry++){float dy=(ry-fy)*rowPixels;if(dy>reach*1.3f||dy<-reach*1.3f)continue;float fx=(px+.5f)/scale-.5f-g.Shift(ry+g.top)+x0;int c=Mathf.RoundToInt(fx);
   for(int k=c-1;k<=c+1;k++){int qx=k;if(qx<0||qx>=g.W){if(!g.wrap)continue;qx=(qx%g.W+g.W)%g.W;}int at=ry*g.W+qx;if(!g.land[at]||n>=v.dx.Length)continue;float dx=(k-fx)*scale;if(dx*dx+dy*dy<=half2)return at;v.dx[n]=dx;v.dy[n]=dy;v.row[n]=ry;v.tile[n++]=at;}}
  for(int a=0;a<n;a++)for(int b=a+1;b<n;b++){int rows=Math.Abs(v.row[a]-v.row[b]);float ex=v.dx[b]-v.dx[a],ey=v.dy[b]-v.dy[a],wide=Mathf.Abs(ex)/scale;if(rows>1||wide>(g.rows&&rows==1?.6f:1.1f))continue;
   float t=Mathf.Clamp01(-(v.dx[a]*ex+v.dy[a]*ey)/Mathf.Max(.001f,ex*ex+ey*ey)),hx=v.dx[a]+ex*t,hy=v.dy[a]+ey*t;if(hx*hx+hy*hy<=half2)return t<.5f?v.tile[a]:v.tile[b];}
  return -1;}
 // Borders: two bright pixels inside a civilisation's land, a dark one outside it, and a fine line where known land meets water.
 static void Edge(Ground g,Color32[] pixels,Color32[] made,int[] keys,int tw,int th,bool wrap,int y0,int y1){
  for(int y=y0;y<y1;y++)for(int x=0;x<tw;x++){int at=y*tw+x,k=keys[at];int near=0;bool otherOwner=false,land=false;
   for(int d=1;d<=2&&near==0;d++)for(int q=0;q<4;q++){int nx=x+(q==0?d:q==1?-d:0),ny=y+(q==2?d:q==3?-d:0);if(ny<0||ny>=th)continue;if(nx<0||nx>=tw){if(!wrap)continue;nx=(nx+tw)%tw;}int o=keys[ny*tw+nx];if(o==k)continue;
     if(k>=10){near=d;break;}
     if(o>=10&&d==1)otherOwner=true;if(d==1&&(k==1&&o==2||k==2&&o==1))land=true;}
   if(k>=10&&near>0)made[at]=Color.Lerp(g.border[k-10],Color.white,near==1?.38f:.12f);
   else if(otherOwner)made[at]=Color.Lerp(pixels[at],Color.black,.7f);
   else if(land)made[at]=Color.Lerp(pixels[at],RealmGame.MiniCoast,.75f);}}
}
public partial class RealmGame {
 // One painting of the mini-map: the note of the tiles, the marks over them, and the pictures made from it.
 sealed class MiniDot{public int x,y,more;public Color32 ink;}
 sealed class MiniSheet{
  public World world;public int realm,layer;public long sig;public MiniPainter.Ground ground;public List<TradeLine> lines;public List<MiniDot> dots;public float unit;/* the whole picture's pixels to one unit of the screen */
  public int tw,th;public float scale;public Color32[] whole;public Task task;}
 // The window close up, painted from a sheet.
 sealed class MiniClose{public MiniSheet sheet;public Rect at;public int w,h;public float scale,unit;public Color32[] pixels;public Task task;}
 MiniSheet miniSheet;/* the one on screen */MiniSheet miniNext;/* being painted */MiniClose miniNextClose,miniClose;IEnumerator<int> miniNote;
 Texture2D miniTexture;World miniWorld;float miniBuilt=-99;int miniRealm=-1;long miniSig;int miniRepaints;readonly Tile miniScratch=new Tile();
 const float MiniEvery=.25f;/* seconds between two repaints while units move */
 bool MiniNeedsRebuild(){return miniTexture==null||miniSheet==null||miniWorld!=world||miniRealm!=viewRealm||miniLayerBuilt!=MiniLayer||miniBuilt<0;}
 bool MiniOfNow(MiniSheet s){return s!=null&&s.world==world&&s.realm==viewRealm&&s.layer==MiniLayer;}
 // At once, close-up and all: the first picture, another world or another view.
 void BuildMiniTexture(){
  miniNote=null;miniNext=null;miniNextClose=null;miniClose=null;var sheet=new MiniSheet();var note=MiniNoteSteps(sheet);while(note.MoveNext()){}
  var close=MiniCloseFor(sheet,MiniDrawn());PaintSheet(sheet,close);ShowSheet(sheet);if(close!=null)ShowClose(close);}
 // Each frame: note the tiles again when something changed, a slice at a time, hand the note to the painters, and show what they have finished.
 void MiniRepaintStep(){
  if(MiniNeedsRebuild()){BuildMiniTexture();return;}
  if(Event.current.type!=EventType.Repaint)return;
  if(miniNext!=null&&miniNext.task!=null&&miniNext.task.IsCompleted){var done=miniNext;var close=miniNextClose;miniNext=null;miniNextClose=null;if(done.task.IsFaulted)Debug.LogException(done.task.Exception);else if(MiniOfNow(done)){ShowSheet(done);if(close!=null)ShowClose(close);}}
  if(miniNext==null&&!turnRunning&&Time.realtimeSinceStartup-miniBuilt>MiniEvery&&MiniSignature()!=miniSig){miniNext=new MiniSheet();miniNote=MiniNoteSteps(miniNext);}
  if(miniNote==null)return;
  if(!MiniOfNow(miniNext)&&miniNext.world!=null){miniNote=null;miniNext=null;return;}
  float until=Time.realtimeSinceStartup+.0025f;while(Time.realtimeSinceStartup<until)if(!miniNote.MoveNext()){miniNote=null;break;}
  if(miniNote==null){var sheet=miniNext;var close=miniNextClose=MiniCloseFor(sheet,MiniDrawn());sheet.task=Task.Run(()=>PaintSheet(sheet,close));}
 }
 // What every tile shows, its colour on this layer, and the marks over the land: the only part that asks the world.
 IEnumerator<int> MiniNoteSteps(MiniSheet s){
  s.sig=MiniSignature();s.world=world;s.realm=viewRealm;s.layer=MiniLayer;PrepareMiniLayer();
  int W=world.Width,H=ViewRows,top=ViewTop;var g=new MiniPainter.Ground{W=W,H=H,top=top,wrap=world.Sphere,rows=world.Rows,share=MiniRowShare(),key=new int[W*H],ink=new Color32[W*H],land=new bool[W*H],unknown=MiniUnknown,border=new Color[world.civCount]};
  for(int o=0;o<g.border.Length;o++)g.border[o]=BorderInk(o);
  for(int y=0;y<H;y++){for(int x=0;x<W;x++){int at=y*W+x,cell=(y+top)*W+x;var t=world.KnownTileInto(world.tiles[cell],miniScratch);if(!t.seen){g.ink[at]=MiniUnknown;continue;}
    int shown=world.ShownTerrain(world.tiles[cell],t.terrain);bool water=PixelArt.IsWater(shown)&&shown!=7;g.land[at]=!water;g.key[at]=t.owner>=0?10+t.owner:water?1:2;g.ink[at]=MiniTileColour(cell,t,water);}
   if((y&3)==3)yield return 0;}
  s.ground=g;s.scale=Mathf.Clamp(640/Math.Max(1,W),3,9);s.tw=W*(int)s.scale;s.th=Mathf.Max(8,Mathf.RoundToInt(H*s.scale*g.share));float baseW,baseH;MiniBase(out baseW,out baseH);s.unit=s.tw/baseW;
  if(MiniLayer==3){s.lines=TradeLinesNow();yield return 0;}if(MiniLayer==5)s.dots=MiniUnitDots();}
 // On a worker thread, or at once.
 static void PaintSheet(MiniSheet s,MiniClose close){int[] kinds;MiniPainter.Prepare(s.ground);s.whole=MiniPainter.Picture(s.ground,s.tw,s.th,s.scale,s.scale*s.ground.share,0,0,s.ground.wrap,out kinds);PaintMiniOverlay(s,s.whole,s.tw,s.th,s.scale,s.scale*s.ground.share,0,0,s.unit);if(close!=null)PaintClose(close);}
 static void PaintClose(MiniClose c){int[] kinds;var g=c.sheet.ground;float sx=c.w/c.at.width,sy=c.h/c.at.height;var made=MiniPainter.Picture(g,c.w,c.h,sx,sy,c.at.x,c.at.y,false,out kinds);PaintMiniOverlay(c.sheet,made,c.w,c.h,sx,sy,c.at.x,c.at.y,c.unit);c.pixels=made;}
 static void MiniUpload(ref Texture2D texture,Color32[] pixels,int w,int h){
  if(texture==null||texture.width!=w||texture.height!=h){if(texture!=null)Destroy(texture);texture=new Texture2D(w,h,TextureFormat.RGBA32,true){filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp,anisoLevel=2};}
  texture.SetPixels32(pixels);texture.Apply(true);}
 void ShowSheet(MiniSheet s){
  MiniUpload(ref miniTexture,s.whole,s.tw,s.th);s.whole=null;miniSheet=s;if(s.lines!=null)tradeLines=s.lines;miniSig=s.sig;miniRepaints++;miniWorld=world;miniBuilt=Time.realtimeSinceStartup;miniRealm=viewRealm;miniLayerBuilt=MiniLayer;}
}
}
