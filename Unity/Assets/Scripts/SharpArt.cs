using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // Towns drawn pixel for pixel (owner, 17 Dec 2026). A picture stretched by the graphics card to whatever size and place the map
 // asks for is always a little soft. Here it is fitted once, with care, to the very number of screen pixels it will cover, and laid
 // on whole pixels: a Lanczos filter in linear light (so dark lines stay dark and edges gain no fringe), then a slight sharpening.
 // ChatGPT reviewed the method. Kept by picture and size; the map has five zoom steps, so there are few.
 struct SharpKey:IEquatable<SharpKey>{public int id,w,h;public bool Equals(SharpKey o){return id==o.id&&w==o.w&&h==o.h;}public override bool Equals(object o){return o is SharpKey&&Equals((SharpKey)o);}public override int GetHashCode(){unchecked{return (id*397^w)*397^h;}}}
 readonly Dictionary<SharpKey,Texture2D> sharpArt=new Dictionary<SharpKey,Texture2D>();readonly Dictionary<int,uint[]> sharpSource=new Dictionary<int,uint[]>();
 readonly Dictionary<SharpKey,Task<uint[]>> sharpJobs=new Dictionary<SharpKey,Task<uint[]>>();int sharpFrame,sharpNow;internal int sharpDrawn,sharpSoft;
 // Where a point of the interface falls in screen pixels, and back. Worked out from the interface's own scale and the corner of
 // the clipped area being drawn in (pixelOrigin, set beside GUI.BeginGroup), because Unity's own two conversions do not undo each
 // other inside such an area: on the city screen the town was drawn smaller and off its tile, more so the further the land was
 // zoomed in (owner report, 19 Dec 2026). The fields and the desert sand use the same pair.
 internal Vector2 pixelOrigin;
 Vector2 ToPixels(Vector2 p){var m=GUI.matrix;return new Vector2(m.m00*(p.x+pixelOrigin.x)+m.m03,m.m11*(p.y+pixelOrigin.y)+m.m13);}
 Vector2 FromPixels(Vector2 s){var m=GUI.matrix;return new Vector2((s.x-m.m03)/m.m00-pixelOrigin.x,(s.y-m.m13)/m.m11-pixelOrigin.y);}
 // Draws the picture as large as fits the rect, standing on its lower edge's middle as ScaleToFit leaves it.
 void DrawSharp(Rect r,Texture2D art)
 {
  if(Event.current.type!=EventType.Repaint||art==null||r.width<=0||r.height<=0)return;
  float fit=Mathf.Min(r.width/art.width,r.height/art.height);r=new Rect(r.center.x-art.width*fit/2,r.center.y-art.height*fit/2,art.width*fit,art.height*fit);
  Vector2 a=ToPixels(r.min),b=ToPixels(r.max);int w=Mathf.RoundToInt(b.x-a.x),h=Mathf.RoundToInt(b.y-a.y);
  if(w<4||h<4||w>1600||h>1600){GUI.DrawTexture(r,art);return;}
  var tex=SharpCopy(art,w,h);if(tex==null){sharpSoft++;GUI.DrawTexture(r,art);return;}
  Vector2 to=FromPixels(new Vector2(Mathf.Round((a.x+b.x-w)/2),Mathf.Round(b.y)-h)),far=FromPixels(new Vector2(Mathf.Round((a.x+b.x-w)/2)+w,Mathf.Round(b.y)));
  GUI.DrawTexture(Rect.MinMaxRect(to.x,to.y,far.x,far.y),tex);sharpDrawn++;
 }
 static Task<uint[]> SharpAside(uint[] from,int sw,int sh,int w,int h){return PaintAside(()=>SharpFit.Resize(from,sw,sh,w,h));}
 // Copies nobody asked for again (the map moved on, or the zoom changed) are put by all the same, or they would hold the six places for good
 // (ChatGPT's review).
 void SharpSweep()
 {
  var done=new List<SharpKey>();foreach(var j in sharpJobs)if(j.Value.IsCompleted)done.Add(j.Key);
  foreach(var k in done){if(!PaceRoom())return;var job=sharpJobs[k];sharpJobs.Remove(k);if(job.IsFaulted){Debug.LogException(job.Exception);continue;}Texture2D had;if(sharpArt.TryGetValue(k,out had)&&had!=null)continue;PaceIn(11);sharpArt[k]=PictureOf(job.Result,k.w,k.h);PaceOut();}
 }
 Texture2D SharpCopy(Texture2D art,int w,int h)
 {
  var key=new SharpKey{id=art.GetInstanceID(),w=w,h=h};Texture2D tex;if(sharpArt.TryGetValue(key,out tex)&&tex!=null)return tex;
  // On the map the fitting is done on a worker thread (30 Dec 2026), and one new picture a frame is read for it.
  if(compositeBudgetOn)
  {
   Task<uint[]> job;
   if(sharpJobs.TryGetValue(key,out job)){if(!job.IsCompleted||!PaceRoom())return null;sharpJobs.Remove(key);if(job.IsFaulted){Debug.LogException(job.Exception);return null;}PaceIn(11);if(sharpArt.Count>900){foreach(var t in sharpArt.Values)if(t!=null)Destroy(t);sharpArt.Clear();}tex=PictureOf(job.Result,w,h);sharpArt[key]=tex;PaceOut();return tex;}
   if(sharpJobs.Count>=6)SharpSweep();if(sharpJobs.Count>=6)return null;uint[] from;if(!sharpSource.TryGetValue(key.id,out from)){if(sharpFrame==Time.frameCount)return null;sharpFrame=Time.frameCount;sharpNow=0;from=ReadArtPixels(art);sharpSource[key.id]=from;}
   int sw=art.width,sh=art.height;sharpJobs[key]=SharpAside(from,sw,sh,w,h);return null;
  }
  // A few milliseconds' work a frame at most: the rest wait a frame or two in the ordinary drawing.
  if(sharpFrame!=Time.frameCount){sharpFrame=Time.frameCount;sharpNow=0;}if(sharpNow>90000)return null;sharpNow+=w*h+art.width*art.height;
  uint[] px;if(!sharpSource.TryGetValue(key.id,out px)){px=ReadArtPixels(art);sharpSource[key.id]=px;}
  if(sharpArt.Count>900){foreach(var t in sharpArt.Values)if(t!=null)Destroy(t);sharpArt.Clear();}
  var cv=new PixelCanvas(w,h);Array.Copy(SharpFit.Resize(px,art.width,art.height,w,h),cv.p,w*h);tex=PixelTexture(cv);sharpArt[key]=tex;return tex;
 }
}
// The arithmetic alone: no Unity types, so it can be checked by itself.
public static class SharpFit
{
 static float[] linear;
 static float Lanczos(double x){x=Math.Abs(x);if(x<1e-6)return 1;if(x>=3)return 0;double p=Math.PI*x;return (float)(3*Math.Sin(p)*Math.Sin(p/3)/(p*p));}
 static void Weights(int from,int to,out int[] start,out float[][] weight)
 {
  start=new int[to];weight=new float[to][];double step=from/(double)to,wide=Math.Max(1,step);
  for(int i=0;i<to;i++){double mid=(i+.5)*step-.5;int a=(int)Math.Ceiling(mid-3*wide),b=(int)Math.Floor(mid+3*wide);var w=new float[b-a+1];float sum=0;for(int k=a;k<=b;k++)sum+=w[k-a]=Lanczos((k-mid)/wide);for(int k=0;k<w.Length;k++)w[k]/=sum;start[i]=a;weight[i]=w;}
 }
 public static uint[] Resize(uint[] src,int sw,int sh,int w,int h)
 {
  if(linear==null){var t=new float[256];for(int i=0;i<256;i++)t[i]=(float)Math.Pow(i/255.0,2.2);linear=t;}
  // Premultiplied linear colour; beyond the picture's edge there is nothing.
  var s=new float[sw*sh*4];for(int i=0;i<sw*sh;i++){uint c=src[i];float a=(c>>24)/255f;s[i*4]=linear[c>>16&255]*a;s[i*4+1]=linear[c>>8&255]*a;s[i*4+2]=linear[c&255]*a;s[i*4+3]=a;}
  int[] at;float[][] we;Weights(sw,w,out at,out we);var m=new float[w*sh*4];
  for(int y=0;y<sh;y++)for(int x=0;x<w;x++){var q=we[x];int o=(y*w+x)*4;for(int k=0;k<q.Length;k++){int sx=at[x]+k;if(sx<0||sx>=sw)continue;int p=(y*sw+sx)*4;float f=q[k];m[o]+=s[p]*f;m[o+1]+=s[p+1]*f;m[o+2]+=s[p+2]*f;m[o+3]+=s[p+3]*f;}}
  Weights(sh,h,out at,out we);var d=new float[w*h*4];
  for(int y=0;y<h;y++){var q=we[y];for(int k=0;k<q.Length;k++){int sy=at[y]+k;if(sy<0||sy>=sh)continue;float f=q[k];int p=sy*w*4,o=y*w*4;for(int i=0;i<w*4;i++)d[o+i]+=m[p+i]*f;}}
  // Back to ordinary colour.
  var g=new float[w*h*3];var al=new float[w*h];for(int i=0;i<w*h;i++){float a=Math.Max(0,Math.Min(1,d[i*4+3]));al[i]=a;if(a<.004f)continue;for(int c=0;c<3;c++)g[i*3+c]=(float)(Math.Pow(Math.Max(0,Math.Min(1,d[i*4+c]/a)),1/2.2)*255);}
  // Sharpening against the solid pixels round each one; more where the picture was made much smaller.
  float much=sw<=w?.12f:.2f+.2f*Math.Min(1,sw/(float)w-1);var r=new uint[w*h];
  for(int y=0;y<h;y++)for(int x=0;x<w;x++)
  {
   int i=y*w+x;if(al[i]<.004f)continue;uint v=0;
   for(int c=0;c<3;c++){float sum=0,n=0;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int xx=x+dx,yy=y+dy;if(dx==0&&dy==0||xx<0||yy<0||xx>=w||yy>=h)continue;int j=yy*w+xx;float f=al[j]*(dx==0||dy==0?2:1);sum+=g[j*3+c]*f;n+=f;}
    float own=g[i*3+c],to=n<=0?own:own+(own-sum/n)*much;v=v<<8|(uint)Math.Max(0,Math.Min(255,(int)(to+.5f)));}
   // A firmer edge than the filter's own, without losing the smooth one.
   float e=Math.Max(0,Math.Min(1,(al[i]-.5f)*1.5f+.5f));r[i]=(uint)(e*255+.5f)<<24|v;
  }
  return r;
 }
}
}
