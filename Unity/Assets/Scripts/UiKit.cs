using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The shared interface kit (owner brief, 12 Dec 2026; Unity/Design/UI-Redesign-2026-12-12/BRIEF.md, section 2).
// One set of parts for the redesigned screens, told apart by purpose instead of every control being the same blue bar:
//   KitRow      choosing a thing (a city, a people): dark slate row, picture, title, details, chevron
//   KitTile     one figure with its name, a line under it and a small trend
//   KitCard     a choice with a picture and what it does; the chosen one is teal with a tick
//   KitPrimary  an action: raised navy face, antique gold border, ivory label
//   KitBack     going back or elsewhere: light text and an arrow, no box
//   KitTab      the pages of one screen
// Every part shows when the pointer is over it, when it is pressed, when it cannot be used and when it is the chosen one.
// The game is played with the mouse, so there is no keyboard-focus state. Text is shrunk to fit its place, never cut.
// The colours are the brief's palette. Whole-screen frames still come from RealmFrame (the game's one border).
public partial class RealmGame {
 static Color KitHex(int v,float a=1f){return new Color(((v>>16)&255)/255f,((v>>8)&255)/255f,(v&255)/255f,a);}
 static readonly Color KitNavy=KitHex(0x081421),KitPanel=KitHex(0x142434),KitSurface=KitHex(0x243548),KitGold=KitHex(0xC7A76C),KitIvory=KitHex(0xE8DFCA),
  KitActive=KitHex(0x38696D),KitGood=KitHex(0x86AD82),KitWarn=KitHex(0xC6A05C),KitBad=KitHex(0xAD5956),KitMuted=KitHex(0xA9AFB2),
  KitEdge=KitHex(0xC7A76C,.3f),KitEdgeLit=KitHex(0xC7A76C,.9f),KitActiveEdge=KitHex(0x8FC4BE);
 GUIStyle kitTitle,kitHead,kitLabel,kitTab,kitLink,kitButton,kitBody,kitSmall,kitLine,kitLineRight,kitName,kitValue;
 static readonly GUIContent kitTmp=new GUIContent();
 void KitStyles(){
  if(kitTitle!=null)return;HudStyles();ChronicleOfDiscoveryStyles();
  GUIStyle Make(Font f,int size,TextAnchor a,bool wrap){var s=new GUIStyle(GUI.skin.label){font=f,fontSize=size,alignment=a,wordWrap=wrap,clipping=TextClipping.Overflow,richText=false,fontStyle=FontStyle.Normal,padding=new RectOffset(0,0,0,0),margin=new RectOffset(0,0,0,0)};s.normal.textColor=KitIvory;return s;}
  kitTitle=Make(displayFont,27,TextAnchor.MiddleLeft,false);kitHead=Make(displayFont,15,TextAnchor.MiddleLeft,false);kitLabel=Make(displayFont,11,TextAnchor.MiddleLeft,false);
  kitTab=Make(displayFont,14,TextAnchor.MiddleCenter,false);kitLink=Make(displayFont,13,TextAnchor.MiddleLeft,false);kitButton=Make(displayFont,13,TextAnchor.MiddleCenter,false);
  kitBody=Make(garamond,16,TextAnchor.UpperLeft,true);kitSmall=Make(garamond,14,TextAnchor.UpperLeft,true);
  kitLine=Make(garamond,15,TextAnchor.MiddleLeft,false);kitLineRight=Make(garamond,15,TextAnchor.MiddleRight,false);
  kitName=Make(garamondBold??garamond,18,TextAnchor.MiddleLeft,false);kitValue=Make(garamondBold??garamond,28,TextAnchor.MiddleLeft,false);
 }
 // Text in a colour, made smaller until it fits its place: one line by width, wrapped text by height.
 void KitText(Rect r,string text,GUIStyle s,Color c,int smallest=9){
  if(string.IsNullOrEmpty(text)||r.width<2)return;var keepColour=s.normal.textColor;int keepSize=s.fontSize;s.normal.textColor=c;kitTmp.text=text;
  if(s.wordWrap){while(s.fontSize>smallest&&s.CalcHeight(kitTmp,r.width)>r.height+.5f)s.fontSize--;}
  else{while(s.fontSize>smallest&&s.CalcSize(kitTmp).x>r.width+.5f)s.fontSize--;}
  // One line that is still too wide at its smallest is wrapped rather than cut (owner rule: no cropped text).
  if(!s.wordWrap&&s.CalcSize(kitTmp).x>r.width+.5f){s.wordWrap=true;GUI.Label(r,kitTmp,s);s.wordWrap=false;}else GUI.Label(r,kitTmp,s);
  s.fontSize=keepSize;s.normal.textColor=keepColour;
 }
 float KitWidth(string text,GUIStyle s){kitTmp.text=text;return s.CalcSize(kitTmp).x;}
 float KitHeight(string text,GUIStyle s,float width){kitTmp.text=text;return s.CalcHeight(kitTmp,width);}
 // A paragraph at its natural height; gives back the height it took.
 float KitPara(float x,float y,float w,string text,GUIStyle s,Color c){float h=KitHeight(text,s,w);KitText(new Rect(x,y,w,h+1),text,s,c);return h;}
 static bool KitOver(Rect r){return GUI.enabled&&r.Contains(Event.current.mousePosition);}
 static bool KitDown(Rect r){return KitOver(r)&&Input.GetMouseButton(0);}
 static bool KitClick(Rect r){return GUI.Button(r,GUIContent.none,GUIStyle.none);}
 static void KitOutline(Rect r,Color c){Fill(new Rect(r.x,r.y,r.width,1),c);Fill(new Rect(r.x,r.yMax-1,r.width,1),c);Fill(new Rect(r.x,r.y+1,1,r.height-2),c);Fill(new Rect(r.xMax-1,r.y+1,1,r.height-2),c);}
 static void KitBox(Rect r,Color fill,Color edge){Fill(r,fill);KitOutline(r,edge);}
 // Sparse decoration: a short gold mark in each corner of a large panel.
 static void KitCorners(Rect r,float len=10){var c=KitEdgeLit;float i=3;
  Fill(new Rect(r.x+i,r.y+i,len,1),c);Fill(new Rect(r.x+i,r.y+i,1,len),c);Fill(new Rect(r.xMax-i-len,r.y+i,len,1),c);Fill(new Rect(r.xMax-i-1,r.y+i,1,len),c);
  Fill(new Rect(r.x+i,r.yMax-i-1,len,1),c);Fill(new Rect(r.x+i,r.yMax-i-len,1,len),c);Fill(new Rect(r.xMax-i-len,r.yMax-i-1,len,1),c);Fill(new Rect(r.xMax-i-1,r.yMax-i-len,1,len),c);}
 // Drawn marks: the lettering has no arrows or ticks of its own.
 // The arrow of a way back or onward (owner, 1 Jan 2027: "the direction arrow shouldnt be so pixelated"; it was five small squares): a pointed
 // pen stroke, broad at the point and drawn out fine at its ends like the serifs of the lettering beside it.
 Texture2D kitArrowArt;
 void KitArrow(Rect r,bool left,Color c)
 {
  if(Event.current.type!=EventType.Repaint)return;
  if(kitArrowArt==null)
  {
   const int w=44,h=64;var cv=new PixelCanvas(w,h);
   for(int y=0;y<h;y++)for(int x=0;x<w;x++)
   {
    float best=99;for(int side=-1;side<=1;side+=2)for(int k=0;k<=70;k++)
    {
     float t=k/70f,q=1-t;Vector2 a=new Vector2(9,32),m=new Vector2(21,32+side*9.5f),b=new Vector2(37,32+side*28.5f);var p=q*q*a+2*q*t*m+t*t*b;best=Mathf.Min(best,(new Vector2(x+.5f,y+.5f)-p).magnitude-Mathf.Lerp(5.4f,1.9f,t));
    }
    cv.p[y*w+x]=((uint)Mathf.RoundToInt(255*Mathf.Clamp01(.5f-best*.7f))<<24)|0xffffffu;
   }
   kitArrowArt=SoftTexture(cv);themeTextures.Add(kitArrowArt);
  }
  var keep=GUI.color;GUI.color=new Color(keep.r*c.r,keep.g*c.g,keep.b*c.b,keep.a*c.a);var at=new Rect(r.center.x-4.8f,r.center.y-7,9.6f,14);GUI.DrawTextureWithTexCoords(at,kitArrowArt,left?new Rect(0,0,1,1):new Rect(1,0,-1,1),true);GUI.color=keep;
 }
 // The tick is one pen stroke, fine at its ends and full at the turn, as the lettering is (owner, 27 Dec 2026: the one built of squares
 // was "too blocky and doesnt match the new aesthetic"). Painted once in white with soft edges, and tinted where it is used.
 Texture2D kitTickArt;
 void KitTick(Rect r,Color c)
 {
  if(Event.current.type!=EventType.Repaint)return;
  if(kitTickArt==null)
  {
   const int w=64,h=56;var cv=new PixelCanvas(w,h);
   for(int y=0;y<h;y++)for(int x=0;x<w;x++)
   {
    float best=99;for(int k=0;k<=80;k++)
    {
     float t=k/80f;bool down=t<.35f;float s=down?t/.35f:(t-.35f)/.65f,q=1-s;
     Vector2 a=down?new Vector2(6,29):new Vector2(23,49),m=down?new Vector2(16,34):new Vector2(35,24),b=down?new Vector2(23,49):new Vector2(59,6);
     var p=q*q*a+2*q*s*m+s*s*b;float half=down?Mathf.Lerp(2.4f,4.6f,s):Mathf.Lerp(4.6f,1.7f,s);best=Mathf.Min(best,(new Vector2(x+.5f,y+.5f)-p).magnitude-half);
    }
    cv.p[y*w+x]=((uint)Mathf.RoundToInt(255*Mathf.Clamp01(.5f-best*.7f))<<24)|0xffffffu;
   }
   kitTickArt=SoftTexture(cv);themeTextures.Add(kitTickArt);
  }
  var keep=GUI.color;GUI.color=new Color(keep.r*c.r,keep.g*c.g,keep.b*c.b,keep.a*c.a);GUI.DrawTexture(r,kitTickArt,ScaleMode.ScaleToFit,true);GUI.color=keep;
 }
 void KitHeading(Rect r,string text){KitStyles();KitText(r,text,kitHead,KitGold);float w=Mathf.Min(r.width,KitWidth(text,kitHead)+10);if(r.width-w>12)Fill(new Rect(r.x+w,r.center.y,r.width-w,1),KitEdge);}
 // An action. Raised navy face, gold border, ivory label; it sinks when pressed.
 bool KitPrimary(Rect r,string label,bool enabled=true){
  KitStyles();bool was=GUI.enabled;GUI.enabled=was&&enabled;bool on=GUI.enabled,over=KitOver(r),down=KitDown(r);
  var face=down?new Rect(r.x,r.y+1,r.width,r.height):r;if(on&&!down)Fill(new Rect(r.x+1,r.yMax,r.width-2,2),new Color(0,0,0,.45f));
  KitBox(face,!on?KitHex(0x142434,.75f):down?KitNavy:over?KitHex(0x30475F):KitSurface,!on?KitHex(0xC7A76C,.22f):over?KitGold:KitHex(0xC7A76C,.7f));
  if(on)Fill(new Rect(face.x+1,face.y+1,face.width-2,1),new Color(1,1,1,.09f));
  KitText(new Rect(face.x+6,face.y,face.width-12,face.height),label,kitButton,on?KitIvory:KitHex(0xE8DFCA,.38f));
  bool hit=KitClick(r);GUI.enabled=was;return hit;
 }
 // Going back or elsewhere. Light text and an arrow, underlined under the pointer.
 bool KitBack(Rect r,string label="Back",bool forward=false){
  KitStyles();bool over=KitOver(r);var c=!GUI.enabled?KitHex(0xC7A76C,.35f):over?KitIvory:KitGold;float tw=Mathf.Min(r.width-16,KitWidth(label,kitLink));
  if(forward){KitText(new Rect(r.x,r.y,r.width-16,r.height),label,kitLink,c);KitArrow(new Rect(r.x+tw+8,r.center.y-5,7,10),false,c);if(over)Fill(new Rect(r.x,r.center.y+10,tw,1),c);}
  else{KitArrow(new Rect(r.x+1,r.center.y-5,7,10),true,c);KitText(new Rect(r.x+16,r.y,r.width-16,r.height),label,kitLink,c);if(over)Fill(new Rect(r.x+16,r.center.y+10,tw,1),c);}
  return KitClick(r);
 }
 bool KitTab(Rect r,string label,bool active){
  KitStyles();bool over=KitOver(r);if(over&&!active)Fill(r,KitHex(0x243548,.5f));KitText(new Rect(r.x+4,r.y,r.width-8,r.height),label,kitTab,active?KitIvory:over?KitGold:KitMuted);
  if(active)Fill(new Rect(r.x+6,r.yMax-2,r.width-12,2),KitGold);return KitClick(r)&&!active;
 }
 // A small chip for a choice among a few (a chart's measure or its span of turns).
 bool KitChip(Rect r,string label,bool active){
  KitStyles();bool over=KitOver(r);KitBox(r,active?KitHex(0x38696D,.75f):over?KitSurface:KitHex(0x142434,.9f),active?KitActiveEdge:over?KitEdgeLit:KitEdge);
  KitText(new Rect(r.x+4,r.y,r.width-8,r.height),label,kitButton,active?KitIvory:over?KitIvory:KitMuted,8);return KitClick(r)&&!active;
 }
 // Choosing a thing: picture, title, details and a chevron; teal with a tick when it is the chosen one.
 bool KitRow(Rect r,Texture icon,string title,string detail,bool selected=false,bool chevron=true){
  KitStyles();bool over=KitOver(r),down=KitDown(r);KitBox(r,selected?KitHex(0x38696D,.6f):down?KitNavy:over?KitSurface:KitPanel,selected?KitActiveEdge:over?KitEdgeLit:KitEdge);
  float x=r.x+10;if(icon!=null){float s=Mathf.Min(r.height-10,40);GUI.DrawTexture(new Rect(x,r.center.y-s/2,s,s),icon,ScaleMode.ScaleToFit,true);x+=s+10;}
  float w=r.xMax-x-(chevron||selected?28:8);bool two=!string.IsNullOrEmpty(detail);
  KitText(new Rect(x,two?r.y+5:r.y,w,two?24:r.height),title,kitName,KitIvory);if(two)KitText(new Rect(x,r.y+28,w,r.height-32),detail,kitLine,KitMuted);
  if(selected)KitTick(new Rect(r.xMax-24,r.center.y-7,16,14),KitIvory);else if(chevron)KitArrow(new Rect(r.xMax-16,r.center.y-5,7,10),false,over?KitGold:KitHex(0xC7A76C,.6f));
  return KitClick(r);
 }
 // One figure: its name, the number, a line beneath in the colour of its state, and a small trend where one is recorded.
 bool KitTile(Rect r,int icon,string label,string value,string sub,Color tone,Texture2D trend=null,bool link=true){
  KitStyles();bool over=link&&KitOver(r);KitBox(r,over?KitSurface:KitPanel,over?KitEdgeLit:KitEdge);
  float x=r.x+9;if(icon>=0){DrawIcon(icon,new Rect(x,r.y+6,20,20));x+=24;}KitText(new Rect(x,r.y+6,r.xMax-x-6,20),label,kitLabel,KitGold);
  float tw=trend!=null?Mathf.Min(64,r.width*.36f):0;if(trend!=null)GUI.DrawTexture(new Rect(r.xMax-tw-7,r.y+32,tw,30),trend,ScaleMode.StretchToFill,true);
  // A short tile sets its figure smaller, so the figure and the line under it never meet.
  if(r.height<90){int keep=kitValue.fontSize;kitValue.fontSize=22;KitText(new Rect(r.x+10,r.y+25,r.width-20-(tw>0?tw+4:0),28),value,kitValue,KitIvory,12);kitValue.fontSize=keep;}
  else KitText(new Rect(r.x+10,r.y+28,r.width-20-(tw>0?tw+4:0),36),value,kitValue,KitIvory,12);
  KitText(new Rect(r.x+10,r.yMax-(r.height<90?23:25),r.width-18,20),sub,kitLine,tone);
  return link&&KitClick(r);
 }
 // A choice with a picture and what it really does. The chosen one is teal with a tick.
 bool KitCard(Rect r,Texture icon,string title,string text,bool active,string tag=null){
  KitStyles();bool over=KitOver(r),down=KitDown(r);KitBox(r,active?KitHex(0x38696D,.62f):down?KitNavy:over?KitSurface:KitPanel,active?KitActiveEdge:over?KitEdgeLit:KitEdge);
  float x=r.x+10;if(icon!=null){GUI.DrawTexture(new Rect(x,r.y+9,34,34),icon,ScaleMode.ScaleToFit,true);x+=44;}
  KitText(new Rect(x,r.y+7,r.xMax-x-(active?30:8),24),title,kitName,KitIvory);if(!string.IsNullOrEmpty(tag))KitText(new Rect(x,r.y+29,r.xMax-x-8,16),tag,kitLabel,active?KitIvory:KitGold);
  float top=r.y+(string.IsNullOrEmpty(tag)?32:48);KitText(new Rect(x,top,r.xMax-x-10,r.yMax-top-6),text,kitSmall,active?KitIvory:KitMuted);
  if(active)KitTick(new Rect(r.xMax-26,r.y+8,16,14),KitIvory);
  return KitClick(r)&&!active;
 }
 // A level between nothing and full, with an optional mark (a threshold).
 static void KitMeter(Rect r,float share,Color ink,float mark=-1){KitBox(r,KitNavy,KitEdge);float w=(r.width-2)*Mathf.Clamp01(share);if(w>0){Fill(new Rect(r.x+1,r.y+1,w,r.height-2),ink);Fill(new Rect(r.x+1,r.y+1,w,1),Color.Lerp(ink,Color.white,.35f));}
  if(mark>=0)Fill(new Rect(r.x+1+(r.width-2)*Mathf.Clamp01(mark)-1,r.y-2,2,r.height+4),KitIvory);}
 // A name on the left and its value on the right, on one line.
 void KitPair(Rect r,string name,string value,Color tone){KitStyles();float vw=Mathf.Min(r.width*.62f,KitWidth(value??"",kitLineRight)+2);KitText(new Rect(r.x,r.y,r.width-vw-8,r.height),name,kitLine,KitMuted);KitText(new Rect(r.xMax-vw,r.y,vw,r.height),value,kitLineRight,tone);}
 // ---------- charts ----------
 // A line through recorded values, painted once into a small picture and kept until the key changes (the key names the game,
 // the turn, the measure and the span). zero: the scale always includes nothing, so the height of the line means something.
 readonly Dictionary<string,Texture2D> kitCharts=new Dictionary<string,Texture2D>();
 Texture2D KitChart(string key,int w,int h,IList<double> v,Color ink,bool zero,bool shade=true){
  Texture2D t;if(kitCharts.TryGetValue(key,out t)&&t!=null)return t;
  if(kitCharts.Count>48){foreach(var old in kitCharts.Values)if(old!=null)Destroy(old);kitCharts.Clear();}
  var px=new Color32[w*h];
  if(v!=null&&v.Count>=2){
   double lo=v.Min(),hi=v.Max();if(zero){lo=Math.Min(0,lo);hi=Math.Max(0,hi);}if(hi-lo<1e-9){hi=lo+1;if(!zero)lo-=1;}
   Color32 line=ink,soft=new Color(ink.r,ink.g,ink.b,.16f),faint=new Color(KitIvory.r,KitIvory.g,KitIvory.b,.22f);
   int Row(double value){return 1+(int)Math.Round((value-lo)/(hi-lo)*(h-3));}
   int zeroRow=Row(0),before=-1;
   for(int x=0;x<w;x++){
    double at=x*(v.Count-1)/(double)Math.Max(1,w-1);int i=Math.Min(v.Count-2,(int)at);double f=at-i;int y=Row(v[i]+(v[i+1]-v[i])*f);
    if(shade){int a=zero?Math.Min(y,zeroRow):0,b=zero?Math.Max(y,zeroRow):y;for(int k=Math.Max(0,a);k<=Math.Min(h-1,b);k++)px[k*w+x]=soft;}
    if(zero&&lo<0&&zeroRow>=0&&zeroRow<h&&x%4<2)px[zeroRow*w+x]=faint;
    int from=before<0?y:Math.Min(before,y),to=before<0?y:Math.Max(before,y);for(int k=Math.Max(0,from-1);k<=Math.Min(h-1,to);k++)px[k*w+x]=line;before=y;
   }
  }
  t=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};t.SetPixels32(px);t.Apply(false,true);kitCharts[key]=t;return t;
 }
}
}
