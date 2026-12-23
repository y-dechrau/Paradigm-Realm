using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
public partial class RealmGame {
 // A mountain's foot (owner, 23 Dec 2026: "look at the base of the mountain and see how it doesnt blend with the hills or
 // tiles"). The painted mountains end in a hard line of rock, as if set down on the land. Here a copy of each picture is made
 // once whose lowest part thins out raggedly, so the ground it stands on shows through its foot. Drawing only.
 readonly Dictionary<Texture2D,Texture2D> softFeet=new Dictionary<Texture2D,Texture2D>();
 Texture2D SoftFoot(Texture2D src)
 {
  if(src==null)return null;Texture2D made;if(softFeet.TryGetValue(src,out made)&&made!=null)return made;
  int w=src.width,h=src.height;var rt=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);var before=RenderTexture.active;Graphics.Blit(src,rt);RenderTexture.active=rt;
  made=new Texture2D(w,h,TextureFormat.RGBA32,true);made.ReadPixels(new Rect(0,0,w,h),0,0,false);RenderTexture.active=before;RenderTexture.ReleaseTemporary(rt);
  var px=made.GetPixels32();int top=0,low=h;for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(px[y*w+x].a>40){if(y>top)top=y;if(y<low)low=y;}
  float reach=Mathf.Max(4,(top-low)*.2f);
  for(int x=0;x<w;x++)
  {
   int foot=-1;for(int y=0;y<h;y++)if(px[y*w+x].a>40){foot=y;break;}if(foot<0)continue;
   // Ragged: the fade is deeper in one place than the next, and single pixels drop out before their neighbours.
   float deep=reach*(.55f+.9f*Mathf.PerlinNoise(x*.07f+3.1f,w*.013f));
   for(int y=foot;y<h&&y<foot+deep;y++)
   {
    float t=(y-foot+.5f)/deep,keep=t*t*(3-2*t),luck=(LookHash(x,y,91)%1000)/1000f;keep=Mathf.Clamp01(keep+(luck-.5f)*.5f*(1-t));
    var c=px[y*w+x];c.a=(byte)(c.a*keep);px[y*w+x]=c;
   }
  }
  made.SetPixels32(px);made.Apply(true);made.filterMode=src.filterMode;made.wrapMode=TextureWrapMode.Clamp;made.mipMapBias=src.mipMapBias;softFeet[src]=made;return made;
 }
}}
