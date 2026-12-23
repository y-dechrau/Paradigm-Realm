using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
public partial class RealmGame {
 // The flag a soldier carries, as cloth (owner, 23 Dec 2026: "the flags icon on the units pole needs to look more defined, more
 // like a flag"). It was the flag's flat picture as a plain rectangle beside a bar. Here the same design (FlagTexture: the
 // owner's own flag, whole) is hung from its hoist: the cloth ripples more the further it is from the pole and sags a little at
 // the fly, its folds are lit and shaded, and a dark line runs round it so it stands out from the land. Six pictures of it are
 // made for each flag and played round where the living countryside moves; drawing only (ChatGPT advised the cloth and the fittings).
 const int ClothFrames=6,ClothW=58,ClothH=46,ClothX=3,ClothY=7,ClothWide=48,ClothTall=32;
 sealed class ClothFlag{public Texture2D src;public Texture2D[] frames;}
 readonly Dictionary<int,ClothFlag> clothFlags=new Dictionary<int,ClothFlag>();
 Texture2D ClothFlagFrame(int owner,int frame)
 {
  var src=FlagTexture(owner);if(src==null)return null;ClothFlag e;
  if(!clothFlags.TryGetValue(owner,out e)){e=new ClothFlag();clothFlags[owner]=e;}
  if(e.src!=src||e.frames==null||e.frames[0]==null)
  {
   if(e.frames!=null)foreach(var t in e.frames)if(t!=null)Destroy(t);
   Color32[] from;try{from=src.GetPixels32();}catch(Exception){return null;}
   e.frames=new Texture2D[ClothFrames];for(int k=0;k<ClothFrames;k++){e.frames[k]=PixelTexture(ClothPaint(from,src.width,src.height,k/(double)ClothFrames));e.frames[k].filterMode=FilterMode.Bilinear;}e.src=src;
  }
  return e.frames[((frame%ClothFrames)+ClothFrames)%ClothFrames];
 }
 static PixelCanvas ClothPaint(Color32[] from,int sw,int sh,double phase)
 {
  var cv=new PixelCanvas(ClothW,ClothH);var cover=new bool[ClothW*ClothH];
  for(int x=0;x<ClothW;x++)
  {
   double u=(x+.5-ClothX)/ClothWide;if(u<0||u>1)continue;
   // Pinned at the hoist; further out the cloth rides the wave, and the fly hangs a little lower.
   double turn=2*Math.PI*(u*1.2-phase),sway=Math.Pow(u,.8),dy=3.1*sway*Math.Sin(turn)+1.6*u*u,fold=Math.Cos(turn)*sway;
   double light=1+(fold>0?.13:.22)*fold;
   for(int y=0;y<ClothH;y++)
   {
    double v=(y+.5-ClothY-dy)/ClothTall;if(v<0||v>1)continue;
    // The design, whole: each cloth pixel is the mean of the flag's pixels it covers.
    int x0=(int)(u*sw-.5),y0=(int)(v*sh-.5);double r=0,g=0,b=0;int n=0;
    for(int j=0;j<2;j++)for(int i=0;i<2;i++){int qx=Math.Min(sw-1,Math.Max(0,x0+i)),qy=Math.Min(sh-1,Math.Max(0,y0+j));var c=from[(sh-1-qy)*sw+qx];r+=c.r;g+=c.g;b+=c.b;n++;}
    double l=light*(1-.1*v);/* a little shade down the cloth */int R=(int)(r/n*l),G=(int)(g/n*l),B=(int)(b/n*l);
    cv.p[y*ClothW+x]=0xff000000u|(uint)((R>255?255:R)<<16|(G>255?255:G)<<8|(B>255?255:B));cover[y*ClothW+x]=true;
   }
  }
  // A dark line round the cloth, and a faint one beyond it, so the flag is cut out from whatever lies behind.
  for(int y=0;y<ClothH;y++)for(int x=0;x<ClothW;x++)
  {
   if(cover[y*ClothW+x])continue;int near=9;
   for(int j=-2;j<=2;j++)for(int i=-2;i<=2;i++){int qx=x+i,qy=y+j;if(qx<0||qy<0||qx>=ClothW||qy>=ClothH||!cover[qy*ClothW+qx])continue;int d=Math.Max(Math.Abs(i),Math.Abs(j))+(i!=0&&j!=0?1:0);if(d<near)near=d;}
   if(near==1)cv.p[y*ClothW+x]=0xf0000000u|(uint)(34<<16|26<<8|22);else if(near==2)cv.p[y*ClothW+x]=0x50000000u|(uint)(20<<16|16<<8|14);
  }
  return cv;
 }
 // The pole and its flag beside a unit: a wooden shaft with a light side, a brass knob on top, two ties, and the cloth.
 void DrawUnitFlag(Unit u,Vector2 feet,float size,bool flip)
 {
  float pole=Mathf.Max(2,Mathf.Round(size*.03f)),px=Mathf.Round(flip?feet.x-size*.26f-pole:feet.x+size*.26f),top=Mathf.Round(feet.y-size*1.04f),tall=size*.93f;
  Fill(new Rect(px-1,top-1,pole+2,tall+2),new Color(.12f,.09f,.07f,.9f));Fill(new Rect(px,top,pole,tall),new Color(.36f,.25f,.14f));Fill(new Rect(flip?px+pole*.5f:px,top,Mathf.Max(1,pole*.5f),tall),new Color(.58f,.43f,.26f));
  float knob=pole+2;Fill(new Rect(px-2,top-knob-1,knob+2,knob+2),new Color(.12f,.09f,.07f,.9f));Fill(new Rect(px-1,top-knob,knob,knob),new Color(.86f,.68f,.24f));Fill(new Rect(px-1,top-knob,Mathf.Max(1,knob*.5f),Mathf.Max(1,knob*.5f)),new Color(1f,.9f,.55f));
  float fh=size*.27f,fw=fh*1.5f,W=fw*ClothW/ClothWide,H=fh*ClothH/ClothTall,fy=top+size*.03f;
  int frame=AmbientOn?(int)(Time.realtimeSinceStartup*5f)+u.id*5:u.id*5;var cloth=ClothFlagFrame(u.owner,frame);
  if(cloth==null){var ink=nations[u.owner];Fill(new Rect(flip?px-fw:px+pole,fy,fw,fh),ink*.75f+new Color(0,0,0,.25f));return;}
  float hoist=W*ClothX/ClothW,y0=fy-H*ClothY/ClothH;
  if(flip)GUI.DrawTextureWithTexCoords(new Rect(px-W+hoist,y0,W,H),cloth,new Rect(1,0,-1,1));else GUI.DrawTexture(new Rect(px+pole-hoist,y0,W,H),cloth,ScaleMode.StretchToFill,true);
  // The ties that hold the hoist to the pole.
  float tie=Mathf.Max(2,pole*.9f);var dark=new Color(.16f,.12f,.09f);Fill(new Rect(px-1,fy+fh*.06f,pole+2,tie),dark);Fill(new Rect(px-1,fy+fh*.86f,pole+2,tie),dark);
 }
}
}
