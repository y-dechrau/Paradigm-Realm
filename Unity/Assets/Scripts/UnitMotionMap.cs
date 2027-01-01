using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// UnitMotion.cs on the map: the figure is moved and tilted about its feet, and a gun's flash, smoke and shot are drawn with it.
public partial class RealmGame {
 readonly Dictionary<Texture2D,Vector2> muzzles=new Dictionary<Texture2D,Vector2>();Texture2D gunFlash,gunSmoke;internal int codeMoved;
 // The code's own blow for a unit whose type has no painted one.
 Strike PlainStrike(Unit u){Strike s;return strikes.TryGetValue(u.id,out s)?s:null;}
 UnitMotion.Pose PlainPose(Unit u,Strike strike)
 {
  if(strike!=null){codeMoved++;return UnitMotion.Striking(u.type,strike.t);}
  Glide g;if(!unitGlides.TryGetValue(u.id,out g)||g.path.Count<2||World.IsNaval(u.type))return new UnitMotion.Pose();codeMoved++;return UnitMotion.Walking(u.type,g.walk);
 }
 // How far a unit that is being struck gives way, in screen pixels.
 Vector2 FlinchOf(Unit u,float size){if(strikes.Count==0)return Vector2.zero;foreach(var kv in strikes){var s=kv.Value;if(s.target.x!=u.x||s.target.y!=u.y||kv.Key==u.id||!world.Visible(s.from.x,s.from.y))continue;/* never the direction of a blow out of the dark */Vector2 dir;float len;float f=UnitMotion.Flinch(s.t);if(f>0&&StrikeVector(s,out dir,out len))return dir*(f*size);}return Vector2.zero;}
 void DrawFigure(Rect r,Texture2D art,bool flip,Vector2 foot,float turn)
 {
  var keep=GUI.matrix;if(Mathf.Abs(turn)>.05f)GUI.matrix=keep*Matrix4x4.Translate(foot)*Matrix4x4.Rotate(Quaternion.Euler(0,0,flip?-turn:turn))*Matrix4x4.Translate(-foot);
  if(flip)GUI.DrawTextureWithTexCoords(r,art,new Rect(1,0,-1,1));else GUI.DrawTexture(r,art,ScaleMode.ScaleToFit,true);GUI.matrix=keep;
 }
 // Where a gun's mouth is in its picture: the farthest solid pixel to the right, looking only above the hull, tracks or feet.
 Vector2 MuzzleOf(int type,Texture2D art)
 {
  Vector2 at;if(muzzles.TryGetValue(art,out at))return at;at=new Vector2(.9f,.4f);
  try{var px=ReadArtPixels(art);int w=art.width,h=art.height,x0,y0,x1,y1;if(Box(px,w,h,out x0,out y0,out x1,out y1)){if(type==23)at=new Vector2((x0+(x1-x0)*.62f)/w,(y0+(y1-y0)*.84f)/h);else{int last=y0+(int)((y1-y0)*(type==40?.34f:type==41?.62f:type==42?.7f:.55f)),best=-1,row=0,n=0;for(int y=y0;y<=last;y++)for(int x=w-1;x>best-3&&x>=0;x--)if(px[y*w+x]>>24>140){if(x>best+2){best=x;row=y;n=1;}else{row+=y;n++;}break;}if(best>=0)at=new Vector2((best+1f)/w,(row/(float)Mathf.Max(1,n)+.5f)/h);}}}catch(System.Exception){}
  muzzles[art]=at;return at;
 }
 void GunPictures()
 {
  if(gunFlash!=null&&gunSmoke!=null)return;
  var f=new PixelCanvas(24,16);for(int y=0;y<16;y++)for(int x=0;x<24;x++){float dx=x/23f,dy=Mathf.Abs(y-7.5f)/7.5f,edge=(1-dx)*(.45f+.55f*Mathf.Abs(Mathf.Sin(dx*7+.6f)));if(dy<edge)f.Set(x,y,dy<edge*.35f?0xfffff6d0u:dy<edge*.7f?0xffffd05au:0xfff07a24u);}gunFlash=SoftTexture(f);themeTextures.Add(gunFlash);
  var s=new PixelCanvas(16,16);for(int y=0;y<16;y++)for(int x=0;x<16;x++){float dx=(x-7.5f)/7.5f,dy=(y-7.5f)/7.5f,d=dx*dx+dy*dy+.18f*Mathf.Sin(x*2.1f)*Mathf.Cos(y*1.7f);if(d<.95f)s.Set(x,y,(d<.5f?0xe0000000u:0x90000000u)|(dy<-.1f?0xe6e2dau:0xb9b4acu));}gunSmoke=SoftTexture(s);themeTextures.Add(gunSmoke);
 }
 void Puff(Vector2 at,float w,float alpha){if(alpha<=0||w<=.5f)return;var keep=GUI.color;GUI.color=new Color(keep.r,keep.g,keep.b,keep.a*alpha);GUI.DrawTexture(new Rect(at.x-w/2,at.y-w/2,w,w),gunSmoke);GUI.color=keep;}
 // The shot itself: flash, smoke, what flies and where it lands.
 void DrawShot(Unit u,Strike s,Texture2D art,Rect figure,bool flip,float size,Vector2 foot,float turn)
 {
  if(Event.current.type!=EventType.Repaint)return;int type=u.type;bool small=UnitMotion.SmallGun(type),great=UnitMotion.GreatGun(type),stone=UnitMotion.Throws(type);if(!small&&!great&&!stone)return;
  GunPictures();Vector2 dir;float len;if(!StrikeVector(s,out dir,out len))return;float t=s.t-UnitMotion.FireAt;if(t<0)return;
  var m=MuzzleOf(type,art);var at=new Vector2(figure.x+figure.width*(flip?1-m.x:m.x),figure.y+figure.height*m.y);{float q0=(flip?-turn:turn)*Mathf.Deg2Rad,c0=Mathf.Cos(q0),s0=Mathf.Sin(q0);var d0=at-foot;at=foot+new Vector2(d0.x*c0-d0.y*s0,d0.x*s0+d0.y*c0);}/* the mouth turns with the gun */float face=flip?-1:1;var end=new Vector2(figure.center.x,figure.y+figure.height*.62f)+dir*len;
  if(!stone)
  {
   float big=size*(small?.13f:.24f);if(t<.07f){float w=big*(1-t*5),h=w*.62f;var keep=GUI.matrix;float tip=Mathf.Atan2(-(small?0:.25f),1)*Mathf.Rad2Deg;if(type==21)GUI.matrix=keep*Matrix4x4.Translate(at)*Matrix4x4.Rotate(Quaternion.Euler(0,0,flip?-tip:tip))*Matrix4x4.Translate(-at);if(flip)GUI.DrawTextureWithTexCoords(new Rect(at.x-w,at.y-h/2,w,h),gunFlash,new Rect(1,0,-1,1));else GUI.DrawTexture(new Rect(at.x,at.y-h/2,w,h),gunFlash);GUI.matrix=keep;}
   int puffs=small?3:6;for(int k=0;k<puffs;k++){float go=(1-Mathf.Exp(-t*(5+k)))*(.12f+.09f*k)*(small?.7f:1.25f),side=((k*37)%7-3)/3f*.05f*(small?.6f:1)*Mathf.Clamp01(t*5);Puff(at+new Vector2(face*go*size,(side-.10f*t)*size),size*(small?.07f:.13f)*(1+t*2.2f),Mathf.Clamp01(t*30)*Mathf.Clamp01((.7f-t)/.45f)*.8f);}
  }
  if(small)return;// a bullet is not seen
  float from=stone?.02f:0,fly=stone?.5f:.26f,q=(t-from)/fly;
  if(q>0&&q<1){var p=Vector2.Lerp(at,end,q);p.y-=Mathf.Sin(q*Mathf.PI)*(stone?.85f:.16f)*size;float b=size*(stone?.085f:.05f);Fill(new Rect(p.x-b/2,p.y-b/4,b,b/2),new Color(.16f,.15f,.15f));Fill(new Rect(p.x-b/4,p.y-b/2,b/2,b),new Color(.16f,.15f,.15f));Fill(new Rect(p.x-b/4,p.y-b/4,b/4,b/4),new Color(.55f,.53f,.5f));}
  else if(q>=1){float a=(t-from-fly)/(.7f-from-fly);for(int k=0;k<5;k++)Puff(end+new Vector2((k-2)*.07f*size*(.4f+a),-Mathf.Abs(2-k)*-.01f*size-a*.14f*size*(1+(k*3)%4*.25f)),size*(.08f+.10f*a),(1-a)*.85f);}
 }
}
}
