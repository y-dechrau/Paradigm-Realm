using System;
using System.Threading.Tasks;
using UnityEngine;
namespace ParadigmRealm {
// The mini-map's own zoom (owner request, 25 Nov 2026: "when hovering the cursor over the mini map and zooming in and out this should
// apply to the mini map only"). The wheel over the mini-map zooms it round the pointer and leaves the map alone; a middle-drag over it
// moves its window. Zoomed in, the window is painted again at full sharpness (MiniMapPaint.cs), over the stretched whole picture. When
// the map's view leaves the window, the window follows it.
public partial class RealmGame {
 float miniZoom=1,miniU=.5f,miniV=.5f,miniTouched=-9;bool miniPan;Vector2 miniCamera;World miniZoomWorld;int miniZoomRealm=-1;

 static Rect MiniInner{get{return new Rect(MiniMap.x+4,MiniMap.y+4,MiniMap.width-8,MiniMap.height-8);}}
 // The whole world's rectangle at the present zoom; larger than the panel when zoomed in, and then clipped to it.
 Rect MiniDrawn(){
  if(miniZoomWorld!=world||miniZoomRealm!=viewRealm){miniZoomWorld=world;miniZoomRealm=viewRealm;miniZoom=1;miniU=miniV=.5f;}
  var inner=MiniInner;float w,h;MiniBase(out w,out h);w*=miniZoom;h*=miniZoom;
  // A round world has no east or west edge (owner request, 4 Dec 2026): the window goes on round it instead of stopping.
  if(world.Sphere&&w>inner.width)miniU=Mathf.Repeat(miniU,1f);
  float x=w<=inner.width?inner.center.x-w/2:world.Sphere?inner.center.x-miniU*w:Mathf.Clamp(inner.center.x-miniU*w,inner.xMax-w,inner.x),y=h<=inner.height?inner.center.y-h/2:Mathf.Clamp(inner.center.y-miniV*h,inner.yMax-h,inner.y);
  miniU=(inner.center.x-x)/w;miniV=(inner.center.y-y)/h;return new Rect(x,y,w,h);}
 // Staggered rows are a quarter of a tile width apart (16 of 64 pixels), so a row is a quarter as tall as a column is wide.
 void MiniBase(out float w,out float h){var inner=MiniInner;float aspect=world.Width/(world.Hex?ViewRows*PixelArt.HR/(float)PixelArt.HW:world.Staggered?ViewRows*.25f:(float)ViewRows);w=inner.width;h=w/aspect;if(h>inner.height){h=inner.height;w=h*aspect;}}
 // As close as a tile 14 units wide, ten times at most.
 float MiniZoomMost(){float w,h;MiniBase(out w,out h);return Mathf.Clamp(14f*world.Width/w,4f,10f);}
 void MiniWheel(Vector2 at,float delta){
  var was=MiniDrawn();var inner=MiniInner;float u=Mathf.Clamp01((at.x-was.x)/was.width),v=Mathf.Clamp01((at.y-was.y)/was.height);
  float most=MiniZoomMost();miniZoom=Mathf.Clamp(miniZoom*(delta<0?1.25f:.8f),1f,most);if(miniZoom<1.02f)miniZoom=1;if(miniZoom>most*.98f)miniZoom=most;
  float w,h;MiniBase(out w,out h);w*=miniZoom;h*=miniZoom;miniU=(inner.center.x-at.x)/w+u;miniV=(inner.center.y-at.y)/h+v;MiniDrawn();miniTouched=Time.realtimeSinceStartup;}
 void MiniDrag(Vector2 by){var d=MiniDrawn();miniU-=by.x/d.width;miniV-=by.y/d.height;MiniDrawn();miniTouched=Time.realtimeSinceStartup;}
 // The wheel and the middle button over the mini-map belong to it alone. True: the map must not have this event.
 bool MiniInput(Event e){
  if(world==null||!MiniMap.Contains(e.mousePosition)&&!(miniPan&&e.type==EventType.MouseDrag)){if(e.type==EventType.MouseUp)miniPan=false;return false;}
  if(e.type==EventType.ScrollWheel){if(!turnRunning)MiniWheel(e.mousePosition,e.delta.y);e.Use();return true;}
  if(e.type==EventType.MouseDown&&e.button==2){miniPan=true;e.Use();return true;}
  if(e.type==EventType.MouseDrag&&e.button==2&&miniPan){MiniDrag(e.delta);e.Use();return true;}
  if(e.type==EventType.MouseUp)miniPan=false;return false;}
 // The map's view has moved: keep its middle inside the window.
 void MiniFollow(Rect view){
  var c=view.center;if((c-miniCamera).sqrMagnitude<.0000001f)return;miniCamera=c;if(miniZoom<=1)return;
  var d=MiniDrawn();var inner=MiniInner;var p=new Vector2(d.x+c.x*d.width,d.y+c.y*d.height);
  // On a round world the view is followed the short way round, to whichever copy of it is nearest.
  if(world.Sphere)p.x+=Mathf.Round((inner.center.x-p.x)/d.width)*d.width;
  if(inner.Contains(p))return;
  miniU+=(p.x<inner.x?p.x-inner.x-inner.width*.25f:p.x>inner.xMax?p.x-inner.xMax+inner.width*.25f:0)/d.width;miniV+=(p.y<inner.y?p.y-inner.y-inner.height*.25f:p.y>inner.yMax?p.y-inner.yMax+inner.height*.25f:0)/d.height;MiniDrawn();}
 // ---------- the sharp picture of the window ----------
 Texture2D miniDetail;Rect miniDetailAt;int miniDetailFrom=-1,miniDetailLayer=-1;World miniDetailWorld;int miniDetailRealm=-1;float miniDetailScale;
 int detailFrame=-1;
 // The window in tiles (columns, rows).
 Rect MiniWindow(Rect drawn){var inner=MiniInner;float sx=drawn.width/world.Width,sy=drawn.height/ViewRows;return new Rect((inner.x-drawn.x)/sx,(inner.y-drawn.y)/sy,inner.width/sx,inner.height/sy);}
 // A window may reach past the edge of the world where the world is narrower than the panel.
 // On a round world the picture may lie a whole world to the side of the window: the copies draw it there.
 bool Covers(Rect a,Rect win){if(world.Sphere&&win.width<world.Width)a.x+=Mathf.Round((win.center.x-a.center.x)/world.Width)*world.Width;
  bool wide=world.Sphere&&win.width<world.Width;float left=wide?win.x:Mathf.Max(0,win.x),right=wide?win.xMax:Mathf.Min(world.Width,win.xMax);
  return a.x<=left+.01f&&a.y<=Mathf.Max(0,win.y)+.01f&&a.xMax>=right-.01f&&a.yMax>=Mathf.Min(ViewRows,win.yMax)-.01f;}
 static Rect Wider(Rect r,float share){float x=r.width*share,y=r.height*share;return new Rect(r.x-x,r.y-y,r.width+2*x,r.height+2*y);}
 // The close-up this window wants from a sheet, a quarter wider on every side so that dragging does not run out of it; null when not zoomed in.
 MiniClose MiniCloseFor(MiniSheet sheet,Rect drawn){
  if(miniZoom<1.5f)return null;var win=MiniWindow(drawn);bool round=world.Sphere&&win.width*1.16f<world.Width;win=Wider(win,round?Mathf.Min(.25f,(world.Width/win.width-1)/2):.25f);
  var at=Rect.MinMaxRect(round?win.x:Mathf.Max(0,win.x),Mathf.Max(0,win.y),round?win.xMax:Mathf.Min(world.Width,win.xMax),Mathf.Min(ViewRows,win.yMax));if(at.width<=0||at.height<=0)return null;
  float tile=drawn.width/world.Width,want=tile*1.6f;var c=new MiniClose{sheet=sheet,at=at,scale=want,w=Mathf.Clamp(Mathf.RoundToInt(at.width*want),16,960),h=Mathf.Clamp(Mathf.RoundToInt(at.height*want*MiniRowShare()),16,640)};c.unit=c.w/at.width/tile;return c;}
 void ShowClose(MiniClose c){MiniUpload(ref miniDetail,c.pixels,c.w,c.h);c.pixels=null;miniDetailAt=c.at;miniDetailFrom=miniRepaints;miniDetailWorld=world;miniDetailRealm=viewRealm;miniDetailLayer=miniLayerBuilt;miniDetailScale=c.scale;}
 // Once a frame: the close-up is painted again from the sheet on screen before the window leaves it or its scale is far off.
 void MiniDetailStep(Rect drawn){
  if(Event.current.type!=EventType.Repaint||detailFrame==Time.frameCount)return;detailFrame=Time.frameCount;
  if(miniClose!=null&&miniClose.task.IsCompleted){var done=miniClose;miniClose=null;if(done.task.IsFaulted)Debug.LogException(done.task.Exception);else if(done.sheet==miniSheet)ShowClose(done);}
  if(miniZoom<1.5f||miniSheet==null||miniWorld!=world||turnRunning||miniClose!=null)return;
  var win=MiniWindow(drawn);float want=drawn.width/world.Width*1.6f;
  if(miniDetail!=null&&miniDetailWorld==world&&miniDetailRealm==viewRealm&&miniDetailLayer==miniLayerBuilt&&miniDetailFrom==miniRepaints&&Mathf.Abs(miniDetailScale/want-1)<.05f&&Covers(miniDetailAt,Wider(win,.08f)))return;
  var next=MiniCloseFor(miniSheet,drawn);if(next==null)return;miniClose=next;next.task=Task.Run(()=>PaintClose(next));}
 void DrawMiniDetail(Rect drawn,float width){
  if(miniZoom<1.5f||miniDetail==null||miniDetailWorld!=world||miniDetailRealm!=viewRealm||miniDetailLayer!=miniLayerBuilt||miniDetailFrom!=miniRepaints)return;
  float sx=drawn.width/world.Width,sy=drawn.height/ViewRows;var r=new Rect(drawn.x+miniDetailAt.x*sx,drawn.y+miniDetailAt.y*sy,miniDetailAt.width*sx,miniDetailAt.height*sy);if(r.xMax<0||r.x>width)return;
  GUI.DrawTexture(r,miniDetail,ScaleMode.StretchToFill);}
}
}
