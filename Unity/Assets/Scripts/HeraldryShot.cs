using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Photographs and tests Heraldry & Identity in the running game (part of -hudShot <folder> -realmOnly): real presses on
// Add, a symbol, Undo, Redo, Apply, Cancel and Random, a real drag on the flag, and every painted charge compared with
// the older drawing. The player's saved designs are not touched: the test keeps its own under another name and removes it.
public partial class RealmGame {
 static int Differing(uint[] a,uint[] b){int n=0;for(int i=0;i<a.Length;i++)if(a[i]!=b[i])n++;return n;}
 System.Collections.IEnumerator ClickBody(Rect r){yield return ClickCentred(52+r.center.x,140+r.center.y);}
 System.Collections.IEnumerator HeraldryShots(string folder){
  var n=world.nations[0];if(n.flagPattern<0)world.EnsureFlags();var original=world.FlagDesignOf(0);string keepKey=hPresetKey;hPresetKey="RealmFlagPresetsTest";PlayerPrefs.DeleteKey(hPresetKey);HeraldryForgetBook();
  // The flag as found, number for number, to be put back at the end whatever it is.
  int[] found={n.flagPattern,n.flagA,n.flagB,n.flagC,n.flagEmblem,n.flagInk,n.flagSize,n.flagPos,n.flagCharge,n.flagOutline,n.flagVersion};var foundLayers=n.flagLayers.Select(l=>l.Copy()).ToList();
  // Every painted charge, at every older size and place, with and without its outline: the new drawing against the old.
  {int wrong=0,seen=0,missing=0;for(int charge=1;charge<=FlagArt.ChargeCount;charge++){if(ChargeArt(charge)==null){missing++;continue;}for(int size=0;size<3;size++)for(int pos=0;pos<4;pos++)for(int outline=0;outline<2;outline++){var m=ChargeMask(charge,size,pos);if(m.Key==null){missing++;continue;}
     var old=FlagArt.Draw(5,2,14,9,0,3,size,pos,outline,m.Key,m.Value);var now=Heraldry.Draw(Heraldry.FromLegacy(5,2,14,9,0,3,size,pos,charge,outline),FlagArt.W,FlagArt.H,ChargeArt);seen++;if(Differing(old.p,now.p)>0)wrong++;}}
   Probe("heraldry: all "+FlagArt.ChargeCount+" painted charges load",missing==0);Probe("heraldry: every painted charge, size, place and outline is drawn exactly as before ("+seen+" of "+FlagArt.ChargeCount*24+" flags compared)",seen==FlagArt.ChargeCount*24&&wrong==0);}
  // A star seen through the hole of a ring laid over it is the star.
  {var two=new FlagDesign{pattern=0,a=11,b=14,c=11};two.layers.Add(new FlagLayer{symbol=1,ink=3,scale=40});two.layers.Add(new FlagLayer{symbol=FlagArt.Emblems.Length+3,ink=14,scale=200});hLayer=-1;var keepDraft=hDraft;hDraft=two;
   Probe("heraldry: pointing at a star seen through the arch laid over it picks the star, and pointing at the arch picks the arch",HeraldryHit(two,500,500)==0&&HeraldryHit(two,500+6.3f*4f/96f*1000f,640)==1);hDraft=keepDraft;}
  // Unnamed designs do not overwrite one another.
  {var keepDraft=hDraft;hDraft=new FlagDesign{pattern=1,a=2,b=14};bool one=HeraldrySavePreset("");hDraft=new FlagDesign{pattern=2,a=6,b=3};bool two=HeraldrySavePreset("  ");var book=HeraldryBook();
   Probe("heraldry: two designs saved without a name are both kept ("+string.Join(", ",book.presets.Select(p=>p.name).ToArray())+")",one&&two&&book.presets.Count==2&&book.presets[0].name!=book.presets[1].name&&book.presets[0].design.pattern==1&&book.presets[1].design.pattern==2);
   PlayerPrefs.DeleteKey(hPresetKey);HeraldryForgetBook();hDraft=keepDraft;}
  hDraft=null;researchScreen=false;cityScreen=false;detailsScreen="Economy";empireTab=1;yield return Frames(10);yield return Shot(folder,"heraldry-0-identity-page.bmp",20);
  HeraldryBegin();detailsScreen="Heraldry";yield return Frames(10);
  Probe("heraldry: the workspace opens on the flag that flies",hDraft!=null&&hDraft.Key()==original.Key()&&!HeraldryDirty);
  yield return Shot(folder,"heraldry-1-flag-as-it-was.bmp",20);
  // A real press on Add, then on a symbol in the library.
  int layersWas=hDraft.layers.Count;yield return ClickBody(hAddRect);yield return Frames(4);Probe("heraldry: pressing Add puts a new layer on the flag",hDraft.layers.Count==layersWas+1&&hLayer==hDraft.layers.Count-1);
  if(hDraft.layers.Count==layersWas)HeraldryAddLayer();hTab=0;hCat=0;hSearch="";yield return Frames(4);
  {int shield=FlagArt.Emblems.Length;Rect r;if(hSymbolRects.TryGetValue(shield,out r)){yield return ClickCentred(52+884+r.center.x,140+278+108+r.center.y-hSymbolScroll.y);yield return Frames(4);}
   Probe("heraldry: pressing a symbol in the library gives it to the chosen layer",hDraft.layers[hLayer].symbol==shield);hDraft.layers[hLayer].symbol=shield;}
  // A real drag on the flag: from the middle towards the hoist, where it settles on the anchor.
  {hDraft.layers[hLayer].x=500;hDraft.layers[hLayer].y=500;hDraft.layers[hLayer].scale=100;yield return Frames(4);HeraldrySettle();int steps=hUndo.Count;var c=hCanvas;var pts=new List<Vector2>();
   for(int k=0;k<=8;k++){float fx=Mathf.Lerp(.5f,.257f,k/8f),fy=Mathf.Lerp(.5f,.51f,k/8f);var p=centredMatrix.MultiplyPoint3x4(new Vector3(52+c.x+c.width*fx,140+c.y+c.height*fy,0));pts.Add(new Vector2(p.x,p.y));}
   yield return DragThrough(pts);yield return Frames(6);var L=hDraft.layers[hLayer];
   Probe("heraldry: dragging a symbol on the flag moves it, and it settles on the hoist anchor ("+L.x+", "+L.y+")",L.x==250&&L.y==500);
   HeraldrySettle();Probe("heraldry: the whole drag is one step to undo",hUndo.Count==steps+1);
   L.x=250;L.y=500;HeraldrySettle();
   // Undo after removing the only layer brings it back chosen, not orphaned.
   {var keepDraft=hDraft.Copy();int keepLayer=hLayer;hDraft.layers.Clear();hLayer=-1;HeraldrySettle();HeraldryUndo();Probe("heraldry: undoing the removal of a layer brings it back chosen",hDraft.layers.Count==keepDraft.layers.Count&&hLayer>=0);hDraft=keepDraft;hLayer=keepLayer;HeraldrySettle();hDraft.layers[hLayer].x=500;HeraldrySettle();hDraft.layers[hLayer].x=250;HeraldrySettle();}
   yield return ClickCentred(hUndoRect.center.x,hUndoRect.center.y);yield return Frames(4);Probe("heraldry: pressing Undo puts it back",hDraft.layers[hLayer].x==500);
   yield return ClickCentred(hRedoRect.center.x,hRedoRect.center.y);yield return Frames(4);Probe("heraldry: pressing Redo moves it again",hDraft.layers[hLayer].x==250);}
  // The brief's own example: navy field, gold border, ivory shield, sacred tree, royal crown, twin gold stars.
  var ex=new FlagDesign{pattern=9,a=11,b=3,c=14};ex.layers.Add(new FlagLayer{symbol=FlagArt.Emblems.Length,ink=31,scale=150});ex.layers.Add(new FlagLayer{symbol=10,ink=7,scale=82,y=520});ex.layers.Add(new FlagLayer{symbol=5,ink=3,scale=44,y=185});
  ex.layers.Add(new FlagLayer{symbol=1,ink=3,scale=38,x=165,y=500,rot=15});ex.layers.Add(new FlagLayer{symbol=1,ink=3,scale=38,x=835,y=500,rot=345,flipX=true});
  hDraft=Heraldry.Clean(ex);hLayer=1;hTab=0;hCat=2;yield return Frames(6);HeraldrySettle();yield return Shot(folder,"heraldry-2-layers-and-symbols.bmp",20);
  hTab=1;hLayer=3;hDraft.layers[3].outline=2;hDraft.layers[3].outlineInk=15;hDraft.layers[4].outline=2;hDraft.layers[4].outlineInk=15;yield return Frames(6);HeraldrySettle();yield return Shot(folder,"heraldry-3-colour-and-outline.bmp",20);
  hTab=2;hLayer=4;hCat=0;yield return Frames(6);yield return Shot(folder,"heraldry-4-placing.bmp",20);
  {int drawnWas=designsDrawn;yield return Frames(40);Probe("heraldry: nothing is redrawn while nothing changes",designsDrawn==drawnWas);}
  Probe("heraldry: the draft is not yet the flag in the world",HeraldryDirty&&world.FlagDesignOf(0).Key()==original.Key()&&ReferenceEquals(FlagTexture(0),FlagTexture(0)));
  // Apply, pressed for real.
  string wanted=hDraft.Key();yield return ClickCentred(hApplyRect.center.x,hApplyRect.center.y);yield return Frames(6);
  Probe("heraldry: pressing Apply makes the draft the realm's flag",world.FlagDesignOf(0).Key()==wanted&&n.flagLayers.Count==5&&!HeraldryDirty);
  Probe("heraldry: the map, plates and diplomacy now draw that flag",FlagTexture(0)==DesignTexture(world.FlagDesignOf(0),1));
  Probe("heraldry: the world is still a valid save",world.Valid());
  {var back=SaveCompaction.FromSave(JsonUtility.ToJson(world));back.UpgradeSave();Probe("heraldry: the layered flag survives a save and a load",back.FlagDesignOf(0).Key()==wanted);}
  {int faithWas=n.faith;n.faith=0;detailsScreen="";yield return Frames(10);yield return Shot(folder,"heraldry-5-on-the-map.bmp",20);n.faith=faithWas;}
  detailsScreen="Diplomacy";yield return Frames(10);yield return Shot(folder,"heraldry-6-in-diplomacy.bmp",20);
  // Cancel, pressed for real, after a change.
  detailsScreen="Heraldry";yield return Frames(6);hDraft.pattern=4;hDraft.layers.RemoveAt(0);yield return Frames(4);HeraldrySettle();yield return ClickCentred(hCancelRect.center.x,hCancelRect.center.y);yield return Frames(4);
  Probe("heraldry: pressing Cancel puts the draft back to the flag that flies",hDraft.Key()==wanted&&!HeraldryDirty);
  HeraldryUndo();Probe("heraldry: and Cancel itself can be undone",hDraft.pattern==4);HeraldryCancel();HeraldrySettle();
  // Random, pressed for real, keeping colours; then undone.
  hKeepColours=true;hKeepPattern=false;hKeepSymbols=false;yield return Frames(4);yield return ClickBody(hRandomRect);yield return Frames(6);
  Probe("heraldry: Random with colours kept changes the flag and keeps its field colours",hDraft.Key()!=wanted&&hDraft.a==11&&hDraft.b==3&&hDraft.c==14);yield return Shot(folder,"heraldry-7-random.bmp",20);
  HeraldryUndo();Probe("heraldry: a random flag can be undone",hDraft.Key()==wanted);hKeepColours=false;
  // Saved designs, under the test's own name.
  Probe("heraldry: a design can be saved",HeraldrySavePreset("Royal banner")&&HeraldryBook().presets.Count==1);HeraldryForgetBook();
  hDraft.pattern=0;hDraft.layers.Clear();HeraldryLoadPreset(0);Probe("heraldry: and is read back exactly, from the settings",HeraldryBook().presets.Count==1&&HeraldryBook().presets[0].name=="Royal banner"&&hDraft.Key()==wanted);
  yield return Frames(6);yield return Shot(folder,"heraldry-8-saved-design.bmp",20);
  // A crowded flag: eight layers, advice shown.
  {var busy=new FlagDesign{pattern=17,a=6,b=7,c=22};for(int i=0;i<8;i++)busy.layers.Add(new FlagLayer{symbol=i%2==0?Heraldry.ChargeBase+1+i*3:2+i,ink=i<4?7:14,x=140+i*100,y=i%2==0?300:700,scale=i==7?35:70,rot=i*45});hDraft=Heraldry.Clean(busy);hLayer=7;hTab=2;}
  yield return Frames(6);Probe("heraldry: eight layers is the limit, and advice is offered",hDraft.layers.Count==8&&Heraldry.Advice(hDraft).Count>0);yield return Shot(folder,"heraldry-9-eight-layers.bmp",20);
  // Put everything back as it was found.
  n.flagPattern=found[0];n.flagA=found[1];n.flagB=found[2];n.flagC=found[3];n.flagEmblem=found[4];n.flagInk=found[5];n.flagSize=found[6];n.flagPos=found[7];n.flagCharge=found[8];n.flagOutline=found[9];n.flagVersion=found[10];n.flagLayers=foundLayers;n.flagStamp++;
  PlayerPrefs.DeleteKey(hPresetKey);PlayerPrefs.Save();hPresetKey=keepKey;HeraldryForgetBook();hDraft=null;detailsScreen="";
  Probe("heraldry: the flag the game began with is put back exactly",world.FlagDesignOf(0).Key()==original.Key()&&world.Valid());
  yield return Frames(4);
 }
}
}
