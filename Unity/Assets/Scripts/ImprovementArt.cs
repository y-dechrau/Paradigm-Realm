using UnityEngine;
namespace ParadigmRealm {
// Tile improvements in the map's own view (owner request, 2 Dec 2026: "they need to be scaled and the perspective changed to suit
// the angle of the game"). The pictures face the viewer, as the map's trees and houses do, instead of the old 45-degree isometric
// diamond, and each stands on its own patch of hexagonal ground (art in Design/Improvement-Art-2026-12-02). A picture is drawn a
// set share of the tile's width, its foot on the tile's lowest point, so it stays on its own tile at every zoom; on a river tile
// it is smaller and on the dry spot, as before.
public partial class RealmGame {
 public const float MineFit=.78f,FortFit=.9f,CampFit=.8f;
 void DrawImprovementArt(Texture2D art,float sx,float gy,float s,Vector2 dry,float dryScale,bool river,float fit){
  float w=64*s*fit*(river?Mathf.Max(.55f,dryScale):1f),h=w*art.height/Mathf.Max(1,art.width);
  float cx=river?sx+dry.x:sx,foot=river?gy+dry.y+h*.22f:gy+TileHalf()*s*.92f;
  GUI.DrawTexture(new Rect(cx-w/2,foot-h,w,h),art,ScaleMode.StretchToFill,true);
 }
}
}
