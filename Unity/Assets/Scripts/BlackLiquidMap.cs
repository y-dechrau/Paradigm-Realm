using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
// The map's side of the black liquid (BlackLiquid.cs). Each design has one moving picture for each size it is seen at, painted about
// fifteen times a second on a worker thread, and only while a gateway of that design is being drawn; gateways of one design share
// it. The first picture is painted at once, so the old view of the world beyond never flashes up. A gateway out of sight is drawn
// with a still one, as it was last seen. The picture has about one pixel to a screen pixel, so it stays crisp at every zoom.
public partial class RealmGame {
 sealed class LiquidShown{public BlackLiquid.Shape shape;public Texture2D tex;public float[] field;public byte[] tones;public uint[] buffer;public Task job;public double shown=-1;}
 readonly Dictionary<int,LiquidShown> liquids=new Dictionary<int,LiquidShown>();internal readonly int[] liquidPainted=new int[BlackLiquid.Designs+1];/* pictures shown of each design */internal static double liquidClock=-1;/* checks set the time; below 0: the real one */
 static readonly float[] LiquidSizes={.2f,.28f,.4f,.56f,.8f,1.1f,1.5f};const double LiquidRate=15;
 static void LiquidBuffer(LiquidShown e){var s=e.shape;/* bottom row first, as textures are kept: red in the lowest byte */for(int n=0;n<s.px.Length;n++){int p=s.px[n];uint c=BlackLiquid.Tones[e.tones[n]];e.buffer[(s.h-1-p/s.w)*s.w+p%s.w]=(uint)s.cover[n]<<24|(c&0xFF)<<16|(c&0xFF00)|c>>16;}}
 LiquidShown LiquidFor(int design,float scale,bool moving)
 {
  int size=0;while(size<LiquidSizes.Length-1&&LiquidSizes[size]<scale*.95f)size++;int key=(design*16+size)*2+(moving?1:0);double now=liquidClock>=0?liquidClock:Time.realtimeSinceStartupAsDouble,t=Math.Floor(now*LiquidRate)/LiquidRate;LiquidShown e;
  if(!liquids.TryGetValue(key,out e)||e.tex==null)
  {
   var s=BlackLiquid.Make(design,LiquidSizes[size]);e=new LiquidShown{shape=s,field=new float[s.wide*(s.h+2)],tones=new byte[s.px.Length],buffer=new uint[s.w*s.h],shown=moving?t:20};
   e.tex=new Texture2D(s.w,s.h,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};BlackLiquid.Paint(s,e.shown+design*3.1,e.field,e.tones);LiquidBuffer(e);e.tex.SetPixelData(e.buffer,0);e.tex.Apply(false,false);themeTextures.Add(e.tex);liquids[key]=e;return e;
  }
  if(!moving)return e;
  if(e.job!=null&&e.job.IsCompleted){if(e.job.IsFaulted)Debug.LogException(e.job.Exception);else{e.tex.SetPixelData(e.buffer,0);e.tex.Apply(false,false);liquidPainted[design]++;}e.job=null;}
  if(e.job==null&&t!=e.shown){e.shown=t;var mine=e;double at=t+design*3.1;e.job=Task.Run(()=>{BlackLiquid.Paint(mine.shape,at,mine.field,mine.tones);LiquidBuffer(mine);});}
  return e;
 }
 // Lays the liquid over the opening of a gateway whose cut (Resources/Gates/gate-NN-active, w x h) is drawn in r.
 void DrawLiquid(int design,Rect r,float w,bool mirror,bool moving,float alpha=1)
 {
  if(Event.current.type!=EventType.Repaint||alpha<=0||design<1||design>BlackLiquid.Designs)return;float k=r.width/w;var e=LiquidFor(design,k*Mathf.Abs(GUI.matrix.m00),moving);var s=e.shape;
  float x=s.x0*k,y=s.y0*k,cw=s.cw*k,ch=s.ch*k;var at=new Rect(mirror?r.xMax-x-cw:r.x+x,r.y+y,cw,ch);var was=GUI.color;GUI.color=new Color(was.r,was.g,was.b,was.a*Mathf.Min(1,alpha));DrawGateLayer(e.tex,at,mirror);if(GateTrim.Trims(design))DrawGateLayer(GateTex(design,"front"),r,mirror);/* stones before the liquid */GUI.color=was;
 }
 // The open pictures of a design whose liquid is held back (GateTrim.cs), made once from the sealed and open ones.
 Texture2D TrimmedGate(int design,string part)
 {
  string stem="Gates/gate-"+design.ToString("00")+"-";bool panel=part=="panel-active";var shutArt=Resources.Load<Texture2D>(stem+(panel?"panel-dormant":"dormant"));if(shutArt==null)return null;int w=shutArt.width,h=shutArt.height;uint[] made;
  if(part=="front")made=GateTrim.Front(ReadArtPixels(shutArt),w,h);
  else{var art=Resources.Load<Texture2D>(stem+part);if(art==null)return null;if(art.width!=w||art.height!=h)return art;made=ReadArtPixels(art);if(part=="glow")GateTrim.Glow(made,w,h);else GateTrim.Open(made,ReadArtPixels(shutArt),w,h,panel?GateCutX[design]:0,panel?GateCutY[design]:0);}
  var cv=new PixelCanvas(w,h);Array.Copy(made,cv.p,made.Length);var t=SoftTexture(cv);t.name="gate-"+design.ToString("00")+"-"+part+"-trimmed";themeTextures.Add(t);return t;
 }
 // Where each cut was taken from the owner's whole panel (506 x 506; Design/Gateways-2026-12-01/gate_cut.py).
 static readonly int[] GateCutX={0,160,100,150,170,160,105,120,60,110,70,90,130},GateCutY={0,165,150,120,115,120,185,135,90,165,120,135,80};
 // The liquid over a whole panel drawn in r (a square).
 void DrawPanelLiquid(Tile gate,Rect r){var site=world.ShownSite(gate);if(site==null)return;int d=site.design;var cut=GateTex(d,"active");var panel=GateTex(d,"panel-active");if(cut==null||panel==null)return;float k=r.width/panel.width;DrawLiquid(d,new Rect(r.x+GateCutX[d]*k,r.y+GateCutY[d]*k,cut.width*k,cut.height*k),cut.width,false,true);}
 // An open gateway's panel with still liquid in it, for lists and as the ground of the moving ones.
 readonly Dictionary<int,Texture2D> liquidPanels=new Dictionary<int,Texture2D>();
 Texture2D LiquidPanel(int design)
 {
  Texture2D made;if(liquidPanels.TryGetValue(design,out made)&&made!=null)return made;var panel=GateTex(design,"panel-active");if(panel==null)return null;
  var cv=new PixelCanvas(panel.width,panel.height);Array.Copy(ReadArtPixels(panel),cv.p,cv.p.Length);var s=BlackLiquid.Make(design,1);var tones=new byte[s.px.Length];BlackLiquid.Paint(s,20+design*3.1,new float[s.wide*(s.h+2)],tones);
  int ox=GateCutX[design]+(int)s.x0,oy=GateCutY[design]+(int)s.y0;
  for(int n=0;n<s.px.Length;n++){int x=ox+s.px[n]%s.w,y=oy+s.px[n]/s.w;if(x<0||y<0||x>=cv.w||y>=cv.h)continue;uint c=cv.p[y*cv.w+x],l=BlackLiquid.Tones[tones[n]],a=s.cover[n],o=0;for(int b=0;b<24;b+=8)o|=(((c>>b&255)*(255-a)+(l>>b&255)*a)/255)<<b;cv.p[y*cv.w+x]=Math.Max(c>>24,a)<<24|o;}
  var stones=GateTrim.Trims(design)?GateTex(design,"front"):null;if(stones!=null){var f=ReadArtPixels(stones);for(int i=0;i<f.Length;i++){int x=GateCutX[design]+i%stones.width,y=GateCutY[design]+i/stones.width;uint a=f[i]>>24;if(a==0||x>=cv.w||y>=cv.h)continue;uint c=cv.p[y*cv.w+x],o=0;for(int b=0;b<24;b+=8)o|=(((c>>b&255)*(255-a)+(f[i]>>b&255)*a)/255)<<b;cv.p[y*cv.w+x]=Math.Max(c>>24,a)<<24|o;}}
  made=SoftTexture(cv);made.name=panel.name+"-liquid";themeTextures.Add(made);liquidPanels[design]=made;return made;
 }
}
}
