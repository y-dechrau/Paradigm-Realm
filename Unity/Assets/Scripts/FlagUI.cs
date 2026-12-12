using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Flag pictures and the flag designer (owner request, 9 Nov 2026: much more comprehensive, and a part of the Empire screen rather
// than its own menu entry). Layout thumbnails in your own colours, three field colours from 32, simple shapes or 32 painted
// heraldic charges (SpriteCook, Resources/Sprites/charge-01..32, drawn as white silhouettes and tinted here), emblem size,
// position and outline, live previews at banner and plate size, random and undo.
public partial class RealmGame {
 readonly Dictionary<string,Texture2D> flagTextures=new Dictionary<string,Texture2D>();
 readonly Dictionary<string,KeyValuePair<bool[],float[]>> chargeMasks=new Dictionary<string,KeyValuePair<bool[],float[]>>();
 int[] flagUndo;int flagEmblemTab;
 Texture2D FlagTexture(int owner){
  if(world==null||owner<0||owner>=world.nations.Length)return null;var n=world.nations[owner];if(n.flagPattern<0)world.EnsureFlags();
  if(n.flagLayers!=null&&n.flagLayers.Count>0)return LayeredFlag(owner,n);
  return FlagPicture(n.flagPattern,n.flagA,n.flagB,n.flagC,n.flagEmblem,n.flagInk,n.flagSize,n.flagPos,n.flagCharge,n.flagOutline);}
 Texture2D FlagPicture(int pattern,int a,int b,int c,int emblem,int ink,int size,int pos,int charge,int outline){
  string key=pattern+"."+a+"."+b+"."+c+"."+emblem+"."+ink+"."+size+"."+pos+"."+charge+"."+outline;Texture2D t;
  if(flagTextures.TryGetValue(key,out t))return t;
  bool[] mask=null;float[] shade=null;if(charge>0){var m=ChargeMask(charge,size,pos);if(m.Key!=null){mask=m.Key;shade=m.Value;}}
  t=PixelTexture(FlagArt.Draw(pattern,a,b,c,mask==null?emblem:0,ink,size,pos,outline,mask,shade));t.filterMode=FilterMode.Point;
  if(flagTextures.Count>400){foreach(var old in flagTextures.Values)Destroy(old);flagTextures.Clear();}
  flagTextures[key]=t;return t;}
 // A painted charge scaled into the emblem box: which flag pixels it covers, and how light each is (its inner detail lines).
 KeyValuePair<bool[],float[]> ChargeMask(int charge,int size,int pos){
  string key=charge+"."+size+"."+pos;KeyValuePair<bool[],float[]> hit;if(chargeMasks.TryGetValue(key,out hit))return hit;
  var art=SpriteSlot("charge-"+charge.ToString("00"));if(art==null){chargeMasks[key]=new KeyValuePair<bool[],float[]>(null,null);return chargeMasks[key];}
  uint[] px;try{px=ReadArtPixels(art);}catch(Exception){chargeMasks[key]=new KeyValuePair<bool[],float[]>(null,null);return chargeMasks[key];}
  int W=FlagArt.W,H=FlagArt.H;double cx,cy,k;FlagArt.EmblemBox(size,pos,out cx,out cy,out k);double box=22*k;
  float aspect=art.width/(float)Mathf.Max(1,art.height);double bw=aspect>=1?box:box*aspect,bh=aspect>=1?box/aspect:box;
  var mask=new bool[W*H];var shade=new float[W*H];
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){
   double u=(x+.5-(cx-bw/2))/bw,v=(y+.5-(cy-bh/2))/bh;if(u<0||v<0||u>=1||v>=1)continue;
   int sx=Mathf.Clamp((int)(u*art.width),0,art.width-1),sy=Mathf.Clamp((int)(v*art.height),0,art.height-1);uint p=px[sy*art.width+sx];
   if((p>>24)<128)continue;float lum=(((p>>16)&255)+((p>>8)&255)+(p&255))/765f;mask[y*W+x]=true;shade[y*W+x]=Mathf.Lerp(.62f,1.05f,lum);}
  hit=new KeyValuePair<bool[],float[]>(mask,shade);chargeMasks[key]=hit;return hit;}
 static Color PaletteColour(int i){int v=FlagArt.Hex(i);return new Color(((v>>16)&255)/255f,((v>>8)&255)/255f,(v&255)/255f);}
 static readonly HashSet<int> ThreeColourLayouts=new HashSet<int>{3,4,16,17,23,24};
 // The identity page: name, flag designer, leader and lore (owner request, 9 Nov 2026: a part of the Empire screen).
 int empireTab;
 void DrawIdentityPage(){
                GUI.SetNextControlName("rename");renameText=GUILayout.TextField(renameText,32);if(Button("Apply civilisation name"))world.civilisationName=World.CleanName(renameText);
                DrawHeraldrySummary();
                DrawOwnCivilisationLore();
 }
 // The designer itself is now the Heraldry & Identity workspace (HeraldryUI.cs, owner brief 12 Dec 2026).
}
}
