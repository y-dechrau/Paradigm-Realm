using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Heraldry & Identity (owner brief, 12 Dec 2026, section 8): the flag designer remade as a workspace. Left: the
// civilisation's name and the field (layouts as pictures in your colours, by kind; only the colours the layout shows).
// Middle: the flag itself, always in view, where a symbol is dragged into place; how it will look on a banner, a city
// plate, a shield and at map size; advice on legibility; designs saved for later. Right: the layers, and the chosen
// layer's symbol (by shelf or by name), colours and placing. Undo, Redo, Cancel and Apply are fixed at the top.
// Everything is a draft until Apply: the flag in the world changes only then (World.ApplyFlagDesign), and Cancel puts the
// draft back to the flag that flies. Every preview is drawn from the one draft by Heraldry.Draw.
public partial class RealmGame {
 internal FlagDesign hDraft;FlagDesign hStable;string hStableKey="",hCommittedKey="";World hWorld;
 readonly List<FlagDesign> hUndo=new List<FlagDesign>(),hRedo=new List<FlagDesign>();
 internal int hLayer=-1,hTab,hGroup,hCat;string hSearch="",hPresetName="";internal bool hKeepColours,hKeepPattern,hKeepSymbols;
 GUIStyle kitSymbolStyle;GUIStyle kitSymbol{get{if(kitSymbolStyle==null)kitSymbolStyle=new GUIStyle(kitSmall){alignment=TextAnchor.UpperCenter,fontSize=12};return kitSymbolStyle;}}
 Vector2 hFieldScroll,hSymbolScroll,hAdviceScroll;bool hDragging;Vector2 hGrab;int hSnapX=-1,hSnapY=-1;float hSymbolHeight=300;
 FlagPresetBook hBook;internal string hPresetKey="RealmFlagPresets";
 internal Rect hCanvas,hApplyRect,hUndoRect,hRedoRect,hCancelRect,hAddRect,hRandomRect;internal readonly Dictionary<int,Rect> hSymbolRects=new Dictionary<int,Rect>();
 readonly Dictionary<int,Heraldry.Art> chargeArt=new Dictionary<int,Heraldry.Art>();
 readonly Dictionary<string,Texture2D> designTextures=new Dictionary<string,Texture2D>();
 readonly Dictionary<int,Texture2D> symbolThumbs=new Dictionary<int,Texture2D>();
 readonly Dictionary<int,KeyValuePair<int,Texture2D>> layeredFlags=new Dictionary<int,KeyValuePair<int,Texture2D>>();World layeredWorld;
 internal int designsDrawn;
 // ---------- pictures ----------
 Heraldry.Art ChargeArt(int charge){
  Heraldry.Art a;if(chargeArt.TryGetValue(charge,out a))return a;a=null;var art=SpriteSlot("charge-"+charge.ToString("00"));
  if(art!=null){try{a=new Heraldry.Art{w=art.width,h=art.height,px=ReadArtPixels(art)};}catch(Exception){a=null;}}
  chargeArt[charge]=a;return a;
 }
 // A design as a picture, at the 96 x 64 the map uses (times 1) or larger; drawn once and kept until many have gathered.
 Texture2D DesignTexture(FlagDesign d,int times){
  string key=d.Key()+"@"+times;Texture2D t;if(designTextures.TryGetValue(key,out t)&&t!=null)return t;
  if(designTextures.Count>140){foreach(var old in designTextures.Values)if(old!=null)Destroy(old);designTextures.Clear();layeredFlags.Clear();}
  t=PixelTexture(Heraldry.Draw(d,FlagArt.W*times,FlagArt.H*times,ChargeArt));t.filterMode=times>1?FilterMode.Bilinear:FilterMode.Point;designTextures[key]=t;designsDrawn++;return t;
 }
 // The flag a civilisation flies when it is kept as layers (FlagTexture sends those here).
 Texture2D LayeredFlag(int owner,Nation n){
  if(layeredWorld!=world){layeredFlags.Clear();layeredWorld=world;}
  KeyValuePair<int,Texture2D> hit;if(layeredFlags.TryGetValue(owner,out hit)&&hit.Key==n.flagStamp&&hit.Value!=null)return hit.Value;
  var t=DesignTexture(world.FlagDesignOf(owner),1);layeredFlags[owner]=new KeyValuePair<int,Texture2D>(n.flagStamp,t);return t;
 }
 Texture2D SymbolThumb(int s){
  Texture2D t;if(symbolThumbs.TryGetValue(s,out t)&&t!=null)return t;
  if(Heraldry.IsCharge(s))t=SpriteSlot("charge-"+(s-Heraldry.ChargeBase).ToString("00"));
  else{var cv=new PixelCanvas(44,44);uint ink=PixelArt.Rgb(232,223,202);for(int y=0;y<44;y++)for(int x=0;x<44;x++)if(Heraldry.ShapeAt(s,(x+.5-22)/2.0,(y+.5-22)/2.0))cv.Set(x,y,ink);t=PixelTexture(cv);t.filterMode=FilterMode.Bilinear;}
  symbolThumbs[s]=t;return t;
 }
 // The middle of the flag on a heater shield, for the shield preview.
 Texture2D ShieldTexture(FlagDesign d){
  string key=d.Key()+"@shield";Texture2D t;if(designTextures.TryGetValue(key,out t)&&t!=null)return t;
  var flag=Heraldry.Draw(d,102,68,ChargeArt);int W=60,H=68,shield=FlagArt.Emblems.Length;var cv=new PixelCanvas(W,H);uint rim=PixelArt.Rgb(20,16,12);
  Func<int,int,bool> inside=(x,y)=>x>=0&&y>=0&&x<W&&y<H&&Heraldry.ShapeAt(shield,(x+.5-W/2.0)/3.6,(y+.5-H/2.0+2)/3.6);
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){if(!inside(x,y))continue;bool edge=!inside(x-1,y)||!inside(x+1,y)||!inside(x,y-1)||!inside(x,y+1);cv.Set(x,y,edge?rim:flag.Get(x+21,y));}
  t=PixelTexture(cv);t.filterMode=FilterMode.Bilinear;designTextures[key]=t;return t;
 }
 // ---------- the draft ----------
 void HeraldryBegin(){
  if(hDraft!=null&&hWorld==world)return;hWorld=world;hDraft=world.FlagDesignOf(0);hCommittedKey=hDraft.Key();hStable=hDraft.Copy();hStableKey=hCommittedKey;hUndo.Clear();hRedo.Clear();hLayer=hDraft.layers.Count>0?0:-1;hTab=0;hDragging=false;
 }
 void OpenHeraldry(){HeraldryBegin();renameText=world.civilisationName;OpenDetails("Heraldry");}
 internal bool HeraldryDirty{get{return hDraft!=null&&hDraft.Key()!=hCommittedKey;}}
 // One step for Undo is whatever changed between two moments of rest (a whole drag, a whole slide, one press).
 internal void HeraldrySettle(){if(hDraft==null)return;string key=hDraft.Key();if(key==hStableKey)return;hUndo.Add(hStable);if(hUndo.Count>80)hUndo.RemoveAt(0);hRedo.Clear();hStable=hDraft.Copy();hStableKey=key;}
 internal void HeraldryUndo(){HeraldrySettle();if(hUndo.Count==0)return;hRedo.Add(hDraft.Copy());hDraft=hUndo[hUndo.Count-1];hUndo.RemoveAt(hUndo.Count-1);hStable=hDraft.Copy();hStableKey=hDraft.Key();HeraldryPickLayer();}
 internal void HeraldryRedo(){HeraldrySettle();if(hRedo.Count==0)return;hUndo.Add(hDraft.Copy());hDraft=hRedo[hRedo.Count-1];hRedo.RemoveAt(hRedo.Count-1);hStable=hDraft.Copy();hStableKey=hDraft.Key();HeraldryPickLayer();}
 // A layer is always chosen while there is one.
 void HeraldryPickLayer(){int count=hDraft.layers.Count;if(count==0)hLayer=-1;else if(hLayer<0||hLayer>=count)hLayer=count-1;}
 internal void HeraldryApply(){HeraldrySettle();hDraft=Heraldry.Clean(hDraft);world.ApplyFlagDesign(0,hDraft);hCommittedKey=hDraft.Key();hStable=hDraft.Copy();hStableKey=hCommittedKey;status="The new flag flies over "+world.NationName(0)+".";}
 internal void HeraldryCancel(){HeraldrySettle();hDraft=world.FlagDesignOf(0);HeraldryPickLayer();HeraldrySettle();}
 FlagLayer HeraldryLayer{get{return hDraft!=null&&hLayer>=0&&hLayer<hDraft.layers.Count?hDraft.layers[hLayer]:null;}}
 internal void HeraldryAddLayer(int symbol=1){
  if(hDraft.layers.Count>=Heraldry.MaxLayers)return;int under=Heraldry.FieldColourAt(hDraft,500,500);int ink=new[]{14,3,15,4,31,11}.OrderByDescending(c=>Heraldry.Contrast(c,under)).First();
  hDraft.layers.Add(new FlagLayer{symbol=symbol,ink=ink});hLayer=hDraft.layers.Count-1;hTab=0;
 }
 // ---------- saved designs (kept with the player's settings, not in a saved game) ----------
 FlagPresetBook HeraldryBook(){
  if(hBook!=null)return hBook;hBook=new FlagPresetBook();string json=PlayerPrefs.GetString(hPresetKey,"");
  if(json!=""){try{var read=JsonUtility.FromJson<FlagPresetBook>(json);if(read!=null&&read.presets!=null)foreach(var p in read.presets.Take(Heraldry.MaxPresets))if(p!=null&&p.design!=null&&PresetName(p.name)!="")hBook.presets.Add(new FlagPreset{name=PresetName(p.name),design=Heraldry.Clean(p.design)});}catch(Exception){}}
  return hBook;
 }
 internal void HeraldryForgetBook(){hBook=null;}
 // A saved design's name as it is kept: no control marks, no more than 24 letters; empty stays empty.
 internal static string PresetName(string value){var t=new string((value??"").Where(ch=>!char.IsControl(ch)&&ch!='<'&&ch!='>').ToArray()).Trim();return t.Length>24?t.Substring(0,24).Trim():t;}
 // Saves the draft under a name. With no name it takes the first unused "Design N"; a name already in use is replaced.
 internal bool HeraldrySavePreset(string name){
  var book=HeraldryBook();name=PresetName(name);if(name=="")for(int k=1;k<=Heraldry.MaxPresets+1;k++){name="Design "+k;if(!book.presets.Any(p=>p.name==name))break;}var same=book.presets.FirstOrDefault(p=>p.name==name);
  if(same!=null)same.design=Heraldry.Clean(hDraft);else{if(book.presets.Count>=Heraldry.MaxPresets)return false;book.presets.Add(new FlagPreset{name=name,design=Heraldry.Clean(hDraft)});}
  PlayerPrefs.SetString(hPresetKey,JsonUtility.ToJson(book));PlayerPrefs.Save();return true;
 }
 internal void HeraldryLoadPreset(int i){var book=HeraldryBook();if(i<0||i>=book.presets.Count)return;hDraft=Heraldry.Clean(book.presets[i].design);hLayer=hDraft.layers.Count>0?0:-1;}
 void HeraldryDropPreset(int i){var book=HeraldryBook();if(i<0||i>=book.presets.Count)return;book.presets.RemoveAt(i);PlayerPrefs.SetString(hPresetKey,JsonUtility.ToJson(book));PlayerPrefs.Save();}
 // ---------- small controls ----------
 // A slide between two values: a track, the part filled, and a knob that follows the pointer while held.
 float KitSlider(Rect r,float v,float min,float max){
  int id=GUIUtility.GetControlID(FocusType.Passive);var e=Event.current;float t=Mathf.InverseLerp(min,max,v);bool moved=false;
  switch(e.GetTypeForControl(id)){
   case EventType.MouseDown:if(e.button==0&&GUI.enabled&&r.Contains(e.mousePosition)){GUIUtility.hotControl=id;t=Mathf.Clamp01((e.mousePosition.x-r.x-6)/(r.width-12));moved=true;e.Use();}break;
   case EventType.MouseDrag:if(GUIUtility.hotControl==id){t=Mathf.Clamp01((e.mousePosition.x-r.x-6)/(r.width-12));moved=true;e.Use();}break;
   case EventType.MouseUp:if(GUIUtility.hotControl==id){GUIUtility.hotControl=0;e.Use();}break;
   case EventType.Repaint:{bool held=GUIUtility.hotControl==id,over=KitOver(r);Fill(new Rect(r.x,r.center.y-2,r.width,4),KitNavy);KitOutline(new Rect(r.x,r.center.y-3,r.width,6),KitEdge);float kx=r.x+t*(r.width-12);
    Fill(new Rect(r.x+1,r.center.y-2,kx-r.x+5,4),KitHex(0xC7A76C,.6f));KitBox(new Rect(kx,r.center.y-9,12,18),held?KitIvory:over?KitGold:KitHex(0xC7A76C,.85f),KitIvory);}break;}
  return moved?Mathf.Lerp(min,max,t):v;
 }
 // A named row of the thirty-two colours; the chosen one is ringed and the one under the pointer is named. 52 tall.
 int ColourRow(float x,float y,string label,int value,bool none=false){
  int hover=-1;for(int i=0;i<FlagArt.ColourNames.Length;i++){var r=new Rect(x+(i%16)*17,y+20+(i/16)*17,15,15);if(KitOver(r))hover=i;}
  KitText(new Rect(x,y,272,18),label+":  "+(hover>=0?FlagArt.ColourNames[hover]:none||value<0?"automatic":FlagArt.ColourNames[Mathf.Clamp(value,0,FlagArt.ColourNames.Length-1)]),kitLabel,hover>=0?KitIvory:KitGold);
  for(int i=0;i<FlagArt.ColourNames.Length;i++){var r=new Rect(x+(i%16)*17,y+20+(i/16)*17,15,15);Fill(r,PaletteColour(i));KitOutline(r,new Color(0,0,0,.5f));if(i==value&&!none)KitOutline(new Rect(r.x-2,r.y-2,19,19),KitIvory);else if(i==hover)KitOutline(new Rect(r.x-1,r.y-1,17,17),KitGold);if(KitClick(r))value=i;}
  return value;
 }
 static void HeraldryGlyph(Rect r,int kind,Color c){
  float cx=Mathf.Round(r.center.x),cy=Mathf.Round(r.center.y);
  if(kind==0)for(int i=0;i<5;i++)Fill(new Rect(cx-i,cy-3+i,2*i+1,1.2f),c);        // towards the front
  else if(kind==1)for(int i=0;i<5;i++)Fill(new Rect(cx-i,cy+2-i,2*i+1,1.2f),c);   // towards the back
  else if(kind==2){KitOutline(new Rect(cx-5,cy-5,8,8),c);KitOutline(new Rect(cx-2,cy-2,8,8),c);} // a copy
  else if(kind==3)for(int i=-4;i<=4;i++){Fill(new Rect(cx+i,cy+i,1.6f,1.6f),c);Fill(new Rect(cx+i,cy-i,1.6f,1.6f),c);} // remove
 }
 bool HeraldryMini(Rect r,int kind,bool enabled=true){bool over=enabled&&KitOver(r);KitBox(r,over?KitSurface:KitHex(0x081421,.6f),over?KitEdgeLit:KitEdge);HeraldryGlyph(r,kind,!enabled?KitHex(0xC7A76C,.25f):over?KitIvory:KitGold);return enabled&&KitClick(r);}
 // ---------- the screen ----------
 void DrawHeraldry(){
  KitStyles();HeraldryBegin();var e=Event.current;if(e.type==EventType.Repaint&&!Input.GetMouseButton(0)&&!hDragging)HeraldrySettle();
  var d=hDraft;HeraldryPickLayer();bool dirty=HeraldryDirty;
  RealmFrame(new Rect(24,60,1232,724),1f,false,false,true);
  KitText(new Rect(54,72,640,40),"Heraldry & Identity",kitTitle,KitGold);
  KitText(new Rect(56,110,640,20),world.NationName(0)+(dirty?"   •   changes not yet applied":"   •   this flag flies over your realm"),kitLine,dirty?KitWarn:KitMuted);
  hUndoRect=new Rect(756,80,84,28);hRedoRect=new Rect(846,80,84,28);hCancelRect=new Rect(936,80,92,28);hApplyRect=new Rect(1034,80,100,28);
  if(KitPrimary(hUndoRect,"Undo",hUndo.Count>0||d.Key()!=hStableKey))HeraldryUndo();if(KitPrimary(hRedoRect,"Redo",hRedo.Count>0))HeraldryRedo();
  if(KitPrimary(hCancelRect,"Cancel",dirty))HeraldryCancel();if(KitPrimary(hApplyRect,"Apply",dirty))HeraldryApply();
  if(KitBack(new Rect(1146,80,82,28))){HeraldrySettle();if(HeraldryDirty)status="Your flag changes are kept as a draft; they fly only once applied.";detailsScreen="Economy";empireTab=1;GUI.FocusControl(null);GUIUtility.ExitGUI();}
  d=hDraft;var body=new Rect(52,140,1176,630);GUI.BeginGroup(body);
  HeraldryLeft(d);HeraldryMiddle(d);HeraldryRight(d);
  GUI.EndGroup();
 }
 void HeraldryLeft(FlagDesign d){
  KitHeading(new Rect(0,0,292,22),"Identity");
  GUI.SetNextControlName("rename");renameText=GUI.TextField(new Rect(0,28,190,26),renameText??"",32);
  if(KitPrimary(new Rect(196,28,96,26),"Apply name",(renameText??"").Trim()!=""&&World.CleanName(renameText)!=world.civilisationName)){world.civilisationName=World.CleanName(renameText);renameText=world.civilisationName;status="Your civilisation is now "+world.civilisationName+".";}
  KitHeading(new Rect(0,62,292,22),"Field: "+FlagArt.Patterns[d.pattern]);
  for(int g=0;g<Heraldry.FieldGroups.Length;g++)if(KitChip(new Rect((g%4)*74,88+(g/4)*25,70,22),Heraldry.FieldGroups[g],hGroup==g)){hGroup=g;hFieldScroll=Vector2.zero;}
  var shown=Enumerable.Range(0,FlagArt.Patterns.Length).Where(p=>Heraldry.InFieldGroup(p,hGroup)).ToList();int rows=(shown.Count+3)/4;
  var view=new Rect(0,140,292,196);hFieldScroll=GUI.BeginScrollView(view,hFieldScroll,new Rect(0,0,274,Mathf.Max(196,rows*49)));
  for(int k=0;k<shown.Count;k++){int p=shown[k];var r=new Rect((k%4)*68+2,(k/4)*49+2,64,43);bool on=p==d.pattern,over=KitOver(r);
   GUI.DrawTexture(r,FlagPicture(p,d.a,d.b,d.c,0,0,0,0,0,0),ScaleMode.StretchToFill,true);if(on)KitOutline(new Rect(r.x-2,r.y-2,r.width+4,r.height+4),KitIvory);else if(over)KitOutline(new Rect(r.x-1,r.y-1,r.width+2,r.height+2),KitGold);
   if(KitClick(r))d.pattern=p;}
  GUI.EndScrollView();
  int used=Heraldry.FieldColours(d.pattern);float y=344;
  d.a=ColourRow(0,y,"First colour",d.a);y+=56;if(used>=2){d.b=ColourRow(0,y,"Second colour",d.b);y+=56;}if(used>=3){d.c=ColourRow(0,y,"Third colour",d.c);y+=56;}
  if(used<3)KitText(new Rect(0,y,292,36),used==1?"This layout shows one colour. The others are kept for layouts that use them.":"This layout shows two colours. The third is kept for layouts that use it.",kitSmall,KitMuted);
  KitHeading(new Rect(0,522,292,22),"By chance");hRandomRect=new Rect(0,550,120,26);
  if(KitPrimary(hRandomRect,"Random flag")){var next=Heraldry.Randomised(Environment.TickCount,d,hKeepColours,hKeepPattern,hKeepSymbols);hDraft=next;hLayer=next.layers.Count>0?0:-1;}
  KitText(new Rect(128,550,164,26),"keeping what is lit below",kitSmall,KitMuted);
  if(GUI.Button(new Rect(0,584,94,24),GUIContent.none,GUIStyle.none))hKeepColours=!hKeepColours;if(GUI.Button(new Rect(99,584,94,24),GUIContent.none,GUIStyle.none))hKeepPattern=!hKeepPattern;if(GUI.Button(new Rect(198,584,94,24),GUIContent.none,GUIStyle.none))hKeepSymbols=!hKeepSymbols;
  HeraldryToggle(new Rect(0,584,94,24),"Colours",hKeepColours);HeraldryToggle(new Rect(99,584,94,24),"Layout",hKeepPattern);HeraldryToggle(new Rect(198,584,94,24),"Symbols",hKeepSymbols);
 }
 // A chip that is lit or not; the press is taken by the caller (a lit KitChip would refuse a second press).
 void HeraldryToggle(Rect r,string label,bool on){bool over=KitOver(r);KitBox(r,on?KitHex(0x38696D,.75f):over?KitSurface:KitHex(0x142434,.9f),on?KitActiveEdge:over?KitEdgeLit:KitEdge);KitText(new Rect(r.x+4,r.y,r.width-8,r.height),label,kitButton,on||over?KitIvory:KitMuted,8);}
 readonly Dictionary<string,bool[]> hitMasks=new Dictionary<string,bool[]>();
 bool[] HitMask(FlagLayer L){string key=L.Key();bool[] m;if(hitMasks.TryGetValue(key,out m))return m;if(hitMasks.Count>60)hitMasks.Clear();m=Heraldry.LayerMask(L,FlagArt.W,FlagArt.H,ChargeArt,null);hitMasks[key]=m;return m;}
 static bool InLayerBox(FlagLayer L,float tx,float ty){float half=12f*2f*L.scale/100f,dx=(tx-L.x)/1000f*FlagArt.W,dy=(ty-L.y)/1000f*FlagArt.H;return Mathf.Abs(dx)<=half&&Mathf.Abs(dy)<=half;}
 // The layer under a point of the flag (in thousandths), or -1: the topmost whose own shape is there (so a star seen
 // through a ring is the star); failing that the chosen layer if the point is within its bounds, then any layer's bounds.
 internal int HeraldryHit(FlagDesign d,float tx,float ty){
  int W=FlagArt.W,H=FlagArt.H,px=Mathf.Clamp((int)(tx/1000f*W),0,W-1),py=Mathf.Clamp((int)(ty/1000f*H),0,H-1);
  for(int i=d.layers.Count-1;i>=0;i--){var L=d.layers[i];if(L.hidden)continue;var m=HitMask(L);for(int oy=-1;oy<=1;oy++)for(int ox=-1;ox<=1;ox++){int x=px+ox,y=py+oy;if(x>=0&&y>=0&&x<W&&y<H&&m[y*W+x])return i;}}
  var chosen=HeraldryLayer;if(chosen!=null&&!chosen.hidden&&InLayerBox(chosen,tx,ty))return hLayer;
  for(int i=d.layers.Count-1;i>=0;i--)if(!d.layers[i].hidden&&InLayerBox(d.layers[i],tx,ty))return i;
  return -1;
 }
 static readonly int[] SnapX={500,250,750,230},SnapY={500,300};
 void HeraldryMiddle(FlagDesign d){
  var c=new Rect(372,2,432,288);hCanvas=c;KitBox(new Rect(c.x-3,c.y-2,c.width+6,c.height+5),KitNavy,KitEdgeLit);
  GUI.DrawTexture(c,DesignTexture(d,3),ScaleMode.StretchToFill,true);
  // Dragging a symbol on the flag itself.
  int id=GUIUtility.GetControlID(FocusType.Passive);var e=Event.current;float tx=(e.mousePosition.x-c.x)/c.width*1000f,ty=(e.mousePosition.y-c.y)/c.height*1000f;
  switch(e.GetTypeForControl(id)){
   case EventType.MouseDown:if(e.button==0&&c.Contains(e.mousePosition)){int hit=HeraldryHit(d,tx,ty);if(hit>=0){hLayer=hit;GUIUtility.hotControl=id;hDragging=true;hGrab=new Vector2(tx-d.layers[hit].x,ty-d.layers[hit].y);GUI.FocusControl(null);e.Use();}}break;
   case EventType.MouseDrag:if(GUIUtility.hotControl==id&&HeraldryLayer!=null){var L=HeraldryLayer;int nx=Mathf.Clamp(Mathf.RoundToInt(tx-hGrab.x),0,1000),ny=Mathf.Clamp(Mathf.RoundToInt(ty-hGrab.y),0,1000);hSnapX=hSnapY=-1;
     if(!e.shift){foreach(int s in SnapX)if(Mathf.Abs(nx-s)<=18){nx=s;hSnapX=s;break;}foreach(int s in SnapY)if(Mathf.Abs(ny-s)<=24){ny=s;hSnapY=s;break;}}
     L.x=nx;L.y=ny;e.Use();}break;
   case EventType.MouseUp:if(GUIUtility.hotControl==id){GUIUtility.hotControl=0;hDragging=false;hSnapX=hSnapY=-1;e.Use();}break;}
  if(hDragging){Fill(new Rect(c.center.x,c.y,1,c.height),new Color(1,1,1,.12f));Fill(new Rect(c.x,c.center.y,c.width,1),new Color(1,1,1,.12f));
   if(hSnapX>=0)Fill(new Rect(c.x+c.width*hSnapX/1000f-1,c.y,2,c.height),KitGold);if(hSnapY>=0)Fill(new Rect(c.x,c.y+c.height*hSnapY/1000f-1,c.width,2),KitGold);}
  {var L=HeraldryLayer;if(L!=null&&!L.hidden){float half=12f*2f*L.scale/100f*c.width/FlagArt.W;var box=new Rect(c.x+c.width*L.x/1000f-half,c.y+c.height*L.y/1000f-half,half*2,half*2);
    float x0=Mathf.Max(c.x,box.x),y0=Mathf.Max(c.y,box.y),x1=Mathf.Min(c.xMax,box.xMax),y1=Mathf.Min(c.yMax,box.yMax);if(x1-x0>12&&y1-y0>12){var mark=KitHex(0xE8DFCA,.8f);float len=8;
     Fill(new Rect(x0,y0,len,1),mark);Fill(new Rect(x0,y0,1,len),mark);Fill(new Rect(x1-len,y0,len,1),mark);Fill(new Rect(x1-1,y0,1,len),mark);Fill(new Rect(x0,y1-1,len,1),mark);Fill(new Rect(x0,y1-len,1,len),mark);Fill(new Rect(x1-len,y1-1,len,1),mark);Fill(new Rect(x1-1,y1-len,1,len),mark);}}}
  KitText(new Rect(308,296,560,18),d.layers.Count==0?"The field alone. Add a layer on the right to place a symbol.":"Drag a symbol to move it. It settles on the centre and the anchor places; hold Shift to place it freely.",kitSmall,KitMuted);
  // The same design where it will be seen, at the sizes the game draws it there: 15 x 10 on a city's plate and on the
  // far map; an army's banner grows with the zoom, from about that to about 36 x 24.
  KitHeading(new Rect(308,320,560,22),"As it will fly, at its true sizes");var small=DesignTexture(d,1);float py=348;
  Fill(new Rect(318,py+4,2,34),new Color(.36f,.26f,.15f));GUI.DrawTexture(new Rect(320,py+5,15,10),small,ScaleMode.StretchToFill,true);
  Fill(new Rect(352,py,3,58),new Color(.36f,.26f,.15f));GUI.DrawTexture(new Rect(355,py+2,36,24),small,ScaleMode.StretchToFill,true);KitText(new Rect(308,py+64,130,16),"Army banner",kitLabel,KitMuted);
  {var plate=new Rect(456,py+18,150,20);KitBox(plate,KitHex(0x081421,.92f),KitEdgeLit);GUI.DrawTexture(new Rect(plate.x+4,plate.y+5,15,10),small,ScaleMode.StretchToFill,true);var cap=world.CapitalCity(0);KitText(new Rect(plate.x+24,plate.y,plate.width-28,plate.height),cap!=null?cap.name:world.civilisationName,kitLine,KitIvory,9);KitText(new Rect(456,py+64,150,16),"City plate",kitLabel,KitMuted);}
  GUI.DrawTexture(new Rect(646,py,54,61),ShieldTexture(d),ScaleMode.StretchToFill,true);KitText(new Rect(628,py+64,100,16),"Shield",kitLabel,KitMuted);
  GUI.DrawTexture(new Rect(772,py+6,48,32),small,ScaleMode.StretchToFill,true);KitText(new Rect(748,py+64,120,16),"Diplomacy",kitLabel,KitMuted);
  // Advice: everything said, in a list that scrolls when it is longer than its space.
  KitHeading(new Rect(308,432,560,22),"Legibility");var advice=Heraldry.Advice(d);
  if(advice.Count==0)KitText(new Rect(308,458,560,20),"Nothing stands in the way of reading this flag.",kitSmall,KitGood);
  else{float total=0;foreach(string line in advice)total+=AdviceHeight(line);var view=new Rect(308,456,560,72);bool scrolls=total>view.height;if(scrolls)hAdviceScroll=GUI.BeginScrollView(view,hAdviceScroll,new Rect(0,0,540,total));else GUI.BeginGroup(view);
   float ay=0;foreach(string line in advice){float h=AdviceHeight(line);Fill(new Rect(0,ay+9,5,5),KitWarn);KitText(new Rect(12,ay,528,h),line,kitSmall,KitIvory);ay+=h;}
   if(scrolls)GUI.EndScrollView();else GUI.EndGroup();}
  // Designs kept for later.
  var book=HeraldryBook();KitHeading(new Rect(308,536,560,22),"Saved designs ("+book.presets.Count+" of "+Heraldry.MaxPresets+")");
  GUI.SetNextControlName("rename");hPresetName=GUI.TextField(new Rect(308,562,190,26),hPresetName??"",24);
  if(KitPrimary(new Rect(504,562,120,26),"Save this design",book.presets.Count<Heraldry.MaxPresets||book.presets.Any(p=>p.name==World.CleanName(hPresetName??"")))){if(HeraldrySavePreset(hPresetName)){status="Design saved.";hPresetName="";GUI.FocusControl(null);}}
  KitText(new Rect(632,562,236,26),"Kept with your settings, for any game.",kitSmall,KitMuted);
  for(int i=0;i<book.presets.Count;i++){var r=new Rect(308+(i%5)*113,596+(i/5)*17,108,16);var del=new Rect(r.xMax-16,r.y,16,16);var load=new Rect(r.x,r.y,r.width-18,16);bool over=KitOver(load);
   KitBox(load,over?KitSurface:KitHex(0x142434,.9f),over?KitEdgeLit:KitEdge);KitText(new Rect(load.x+4,load.y,load.width-8,16),book.presets[i].name,kitSmall,over?KitIvory:KitMuted,8);if(KitClick(load)){HeraldryLoadPreset(i);break;}
   bool overDel=KitOver(del);KitBox(del,overDel?KitHex(0xAD5956,.7f):KitHex(0x142434,.9f),KitEdge);HeraldryGlyph(del,3,overDel?KitIvory:KitMuted);if(KitClick(del)){HeraldryDropPreset(i);break;}}
 }
 // A note's height in whole rows of 24, so the list shows three whole rows and never half of one.
 float AdviceHeight(string line){return Mathf.Max(1,Mathf.Ceil(KitHeight(line,kitSmall,528)/24f))*24f;}
 void HeraldryRight(FlagDesign d){
  float x=884,w=292;KitHeading(new Rect(x,0,w,22),"Layers ("+d.layers.Count+" of "+Heraldry.MaxLayers+")");float y=26;
  // Front first: what is listed higher is drawn over what is listed lower.
  for(int i=d.layers.Count-1;i>=0;i--){var L=d.layers[i];var row=new Rect(x,y,w,24);bool on=i==hLayer,over=KitOver(row);KitBox(row,on?KitHex(0x38696D,.6f):over?KitSurface:KitPanel,on?KitActiveEdge:KitEdge);
   var eye=new Rect(x+3,y+3,18,18);KitBox(eye,L.hidden?KitNavy:KitHex(0xC7A76C,.8f),KitEdgeLit);if(L.hidden)Fill(new Rect(eye.x+4,eye.center.y,10,1),KitMuted);
   var thumb=SymbolThumb(L.symbol);if(thumb!=null){var keep=GUI.color;GUI.color=L.hidden?new Color(1,1,1,.35f):PaletteColour(L.ink);GUI.DrawTexture(new Rect(x+26,y+2,20,20),thumb,ScaleMode.ScaleToFit,true);GUI.color=keep;}
   KitText(new Rect(x+52,y,142,24),Heraldry.SymbolName(L.symbol)+(L.hidden?"  (hidden)":""),kitLine,L.hidden?KitMuted:KitIvory,9);
   if(KitClick(eye)){L.hidden=!L.hidden;break;}
   if(HeraldryMini(new Rect(x+198,y+2,20,20),0,i<d.layers.Count-1)){d.layers[i]=d.layers[i+1];d.layers[i+1]=L;hLayer=i+1;break;}
   if(HeraldryMini(new Rect(x+222,y+2,20,20),1,i>0)){d.layers[i]=d.layers[i-1];d.layers[i-1]=L;hLayer=i-1;break;}
   if(HeraldryMini(new Rect(x+246,y+2,20,20),2,d.layers.Count<Heraldry.MaxLayers)){var copy=L.Copy();copy.x=Math.Min(1000,copy.x+40);copy.y=Math.Min(1000,copy.y+60);d.layers.Insert(i+1,copy);hLayer=i+1;break;}
   if(HeraldryMini(new Rect(x+270,y+2,20,20),3)){d.layers.RemoveAt(i);hLayer=Mathf.Min(hLayer>i?hLayer-1:hLayer,d.layers.Count-1);break;}
   if(KitClick(new Rect(x+24,y,172,24)))hLayer=i;
   y+=26;}
  hAddRect=new Rect(x,y,w,24);if(d.layers.Count<Heraldry.MaxLayers){if(KitPrimary(hAddRect,d.layers.Count==0?"Add a symbol":"Add another layer"))HeraldryAddLayer();}
  var sel=HeraldryLayer;string[] tabs={"Symbol","Colour","Placing"};for(int t=0;t<3;t++)if(KitTab(new Rect(x+t*98,242,96,28),tabs[t],hTab==t))hTab=t;Fill(new Rect(x,270,w,1),KitEdge);
  if(sel==null){KitText(new Rect(x,282,w,60),"No layer is chosen. Add a symbol, or choose one from the list above or on the flag.",kitSmall,KitMuted);return;}
  if(hTab==0)HeraldrySymbols(sel,x,278,w);else if(hTab==1)HeraldryColours(sel,x,278,w);else HeraldryPlacing(sel,x,278,w);
 }
 void HeraldrySymbols(FlagLayer L,float x,float y,float w){
  // The shelves: four, three and three to a row, so every name is whole.
  float[][] widths={new[]{70f,70f,70f,70f},new[]{94.6f,94.6f,94.6f},new[]{78f,82f,124f}};int c=0;
  for(int row=0;row<3;row++){float cx=x;for(int k=0;k<widths[row].Length;k++,c++){if(KitChip(new Rect(cx,y+row*25,widths[row][k],22),Heraldry.Categories[c],hCat==c)){hCat=c;hSymbolScroll=Vector2.zero;}cx+=widths[row][k]+4;}}
  KitText(new Rect(x,y+78,40,24),"Find",kitLabel,KitGold);GUI.SetNextControlName("rename");hSearch=GUI.TextField(new Rect(x+42,y+78,w-42,24),hSearch??"",20);
  string find=(hSearch??"").Trim().ToLowerInvariant();var shown=Heraldry.AllSymbols().Where(s=>Heraldry.InCategory(s,hCat)&&(find==""||Heraldry.SymbolName(s).ToLowerInvariant().Contains(find))).ToList();
  var view=new Rect(x,y+108,w,244);hSymbolRects.Clear();
  if(shown.Count==0){KitText(new Rect(x,y+112,w,40),"No symbol of that name on this shelf.",kitSmall,KitMuted);return;}
  hSymbolScroll=GUI.BeginScrollView(view,hSymbolScroll,new Rect(0,0,w-18,Mathf.Max(view.height,hSymbolHeight)));
  // Five to a row, four rows in sight; a long name takes two lines under its picture.
  for(int k=0;k<shown.Count;k++){int s=shown[k];var r=new Rect((k%5)*54.8f,(k/5)*61,52,58);hSymbolRects[s]=r;bool on=L.symbol==s,over=KitOver(r);KitBox(r,on?KitHex(0x38696D,.7f):over?KitSurface:KitPanel,on?KitActiveEdge:over?KitEdgeLit:KitEdge);
   var thumb=SymbolThumb(s);if(thumb!=null)GUI.DrawTexture(new Rect(r.x+11,r.y+3,30,30),thumb,ScaleMode.ScaleToFit,true);KitText(new Rect(r.x+2,r.y+33,r.width-4,24),Heraldry.SymbolName(s),kitSymbol,on||over?KitIvory:KitMuted,8);
   if(KitClick(r))L.symbol=s;}
  hSymbolHeight=((shown.Count+4)/5)*61;GUI.EndScrollView();
 }
 void HeraldryColours(FlagLayer L,float x,float y,float w){
  L.ink=ColourRow(x,y,"Symbol colour",L.ink);y+=62;
  KitText(new Rect(x,y,w,18),"Outline",kitLabel,KitGold);y+=22;string[] widths={"None","Thin","Medium","Thick"};
  for(int k=0;k<4;k++)if(KitChip(new Rect(x+k*74,y,70,24),widths[k],L.outline==k))L.outline=k;y+=34;
  if(L.outline>0){
   if(KitChip(new Rect(x,y,140,24),"Automatic colour",L.outlineInk<0))L.outlineInk=-1;y+=28;KitText(new Rect(x,y,w,20),"Dark round a light symbol, light round a dark one.",kitSmall,KitMuted);y+=26;
   int pick=ColourRow(x,y,"Outline colour",L.outlineInk,L.outlineInk<0);if(pick!=L.outlineInk&&pick>=0)L.outlineInk=pick;y+=62;}
  KitText(new Rect(x,y,w,70),Heraldry.IsCharge(L.symbol)?"A painted symbol takes one colour; its inner lines are darker and lighter shades of it. It has no second colour of its own.":"A drawn shape takes one colour. For two colours, lay a second, smaller layer over it.",kitSmall,KitMuted);
 }
 void HeraldryPlacing(FlagLayer L,float x,float y,float w){
  KitText(new Rect(x,y,62,24),"Size",kitLine,KitMuted);L.scale=Mathf.RoundToInt(KitSlider(new Rect(x+64,y,164,24),L.scale,Heraldry.MinScale,Heraldry.MaxScale));KitText(new Rect(x+234,y,58,24),L.scale+"%",kitLineRight,KitIvory);y+=34;
  KitText(new Rect(x,y,62,24),"Turn",kitLine,KitMuted);L.rot=Mathf.Clamp(Mathf.RoundToInt(KitSlider(new Rect(x+64,y,164,24),L.rot,0,359)),0,359);KitText(new Rect(x+234,y,58,24),L.rot+"°",kitLineRight,KitIvory);y+=34;
  KitText(new Rect(x,y,62,24),"Across",kitLine,KitMuted);L.x=Mathf.RoundToInt(KitSlider(new Rect(x+64,y,164,24),L.x,0,1000));KitText(new Rect(x+234,y,58,24),(L.x/10f).ToString("0.#")+"%",kitLineRight,KitIvory);y+=34;
  KitText(new Rect(x,y,62,24),"Down",kitLine,KitMuted);L.y=Mathf.RoundToInt(KitSlider(new Rect(x+64,y,164,24),L.y,0,1000));KitText(new Rect(x+234,y,58,24),(L.y/10f).ToString("0.#")+"%",kitLineRight,KitIvory);y+=38;
  if(GUI.Button(new Rect(x,y,142,24),GUIContent.none,GUIStyle.none))L.flipX=!L.flipX;if(GUI.Button(new Rect(x+150,y,142,24),GUIContent.none,GUIStyle.none))L.flipY=!L.flipY;
  HeraldryToggle(new Rect(x,y,142,24),"Mirror left to right",L.flipX);HeraldryToggle(new Rect(x+150,y,142,24),"Mirror top to bottom",L.flipY);y+=34;
  KitText(new Rect(x,y,w,18),"Anchor",kitLabel,KitGold);y+=22;
  for(int k=0;k<4;k++){int ax=k==1?250:k==2?230:k==3?750:500,ay=k==2?300:500;if(KitChip(new Rect(x+k*74,y,70,24),FlagArt.Positions[k],L.x==ax&&L.y==ay)){L.x=ax;L.y=ay;}}y+=34;
  if(KitPrimary(new Rect(x,y,150,26),"Reset placing",L.scale!=100||L.rot!=0||L.flipX||L.flipY||L.x!=500||L.y!=500)){L.scale=100;L.rot=0;L.flipX=L.flipY=false;L.x=500;L.y=500;}y+=36;
  KitText(new Rect(x,y,w,50),"Size 100% is the older medium emblem; 70% and 135% the older small and large.",kitSmall,KitMuted);
 }
 // The leader's traits and the difficulty, on the Empire overview (the brief moves them there from the identity page).
 void DrawRulerAndDifficulty(){
  var me=world.nations[0];int level=Mathf.Clamp(world.difficultyLevel,0,DifficultyTable.Names.Length-1);
  GUILayout.Label((string.IsNullOrEmpty(me.leader)?"Your rule":"Led by "+me.leader)+"   •   Difficulty: "+DifficultyTable.Names[level],heading);
  GUILayout.Label(me.traits!=null&&me.traits.Any(t=>t>=0)?CivilisationCatalog.TraitLine(me.traits):"No traits.",body);GUILayout.Label(DifficultyTable.Describe(level),small);GUILayout.Space(6);
 }
 // The flag as the Empire screen's identity page shows it, with the way into the workspace.
 void DrawHeraldrySummary(){
  GUILayout.Label("Flag",heading);GUILayout.BeginHorizontal();
  {var big=GUILayoutUtility.GetRect(240,160,GUILayout.Width(240));GUI.DrawTexture(big,FlagTexture(0),ScaleMode.StretchToFill,true);}
  GUILayout.Space(16);GUILayout.BeginVertical();GUILayout.Label("Layout, colours and up to eight symbols, each placed, sized and turned as you wish.",small);
  if(GUILayout.Button("Open Heraldry & Identity",button,GUILayout.Width(300)))OpenHeraldry();
  GUILayout.EndVertical();GUILayout.EndHorizontal();
 }
}
}
