using UnityEngine;
namespace ParadigmRealm {
// Tile improvements in the map's own view (owner request, 2 Dec 2026: "they need to be scaled and the perspective changed to suit
// the angle of the game"). The pictures face the viewer, as the map's trees and houses do, instead of the old 45-degree isometric
// diamond, and each stands on its own patch of hexagonal ground (art in Design/Improvement-Art-2026-12-02). A picture is drawn a
// set share of the tile's width, its foot on the tile's lowest point, so it stays on its own tile at every zoom; on a river tile
// it is smaller and on the dry spot, as before.
public partial class RealmGame {
 public const float MineFit=.78f,FortFit=.9f,CampFit=.8f;
 // On a hill the picture loses its painted plate of ground, is drawn small and stands on a place of the hill itself, at that
 // place's own height, a little off the middle so the tile's marker and the summit stay clear (HillImprovementArt.cs).
 readonly System.Collections.Generic.Dictionary<Texture2D,Texture2D> hillCuts=new System.Collections.Generic.Dictionary<Texture2D,Texture2D>();
 Texture2D HillCut(Texture2D art,int kind){
  Texture2D cut;if(hillCuts.TryGetValue(art,out cut))return cut!=null?cut:art;
  try{var px=ReadArtPixels(art);var cv=new PixelCanvas(art.width,art.height);System.Array.Copy(HillImprovementArt.Cut(px,art.width,art.height,kind),cv.p,cv.p.Length);cut=SoftTexture(cv);}catch(System.Exception){cut=null;}
  hillCuts[art]=cut;return cut!=null?cut:art;}
 bool HillSpot(Tile source,Tile t,float sx,float sy,float s,out float x,out float foot){
  x=sx;foot=sy;var e=ReliefOf(source,t);if(e==null||e.tex==null||e.town.Count<4)return false;var at=e.town[1+LookHash(t.x,t.y,53)%3];x=sx+at.x*s;foot=sy+(at.y-at.z)*s;return true;}
 void DrawHillImprovement(Texture2D art,int kind,float x,float foot,float s,float fit){
  var cut=HillCut(art,kind);float w=64*s*fit,h=w*art.height/Mathf.Max(1,art.width);GUI.DrawTexture(new Rect(x-w/2,foot-h*.86f,w,h),cut,ScaleMode.StretchToFill,true);}
 void DrawImprovementArt(Texture2D art,float sx,float gy,float s,Vector2 dry,float dryScale,bool river,float fit){
  float w=64*s*fit*(river?Mathf.Max(.55f,dryScale):1f),h=w*art.height/Mathf.Max(1,art.width);
  float cx=river?sx+dry.x:sx,foot=river?gy+dry.y+h*.22f:gy+TileHalf()*s*.92f;
  GUI.DrawTexture(new Rect(cx-w/2,foot-h,w,h),art,ScaleMode.StretchToFill,true);
 }
}
}
