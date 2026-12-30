using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (owner, 30 Dec 2026: "minimap needs to render faster"): "-miniProbe <save> <folder>" times the mini-map in the real
// build at 60 frames a second: from a change (a unit has moved, another view, the window dragged) to the finished picture, and the
// longest single frame meanwhile. Written to <folder>/mini.txt.
public partial class RealmGame {
 IEnumerator MiniProbe(string save,string folder){
  var lines=new List<string>();yield return Frames(5);tutorialOn=false;tutorialStep=-1;LoadFile(save);activeSavePath=null;autoSaveFolder=folder;if(world==null){Application.Quit();yield break;}
  mainMenu=false;nameSetup=false;QualitySettings.vSyncCount=0;Application.targetFrameRate=60;Quiet();var home=world.CapitalCity(0);FocusTile(home.x,home.y);MiniLayer=0;yield return Frames(200);
  Func<bool> ready=()=>miniRepaints>=probeWant&&miniLayerBuilt==MiniLayer&&(miniZoom<1.5f||miniDetail!=null&&miniDetailFrom==miniRepaints&&miniDetailLayer==MiniLayer&&Covers(miniDetailAt,MiniWindow(MiniDrawn())));
  var clock=new Stopwatch();var frame=new Stopwatch();
  foreach(int layer in new[]{0,3})foreach(float z in new[]{1f,5f}){MiniLayer=layer;miniZoom=z;var p=MiniPoint(new Rect(0,0,1,1),home.x,home.y);miniU=p.x;miniV=p.y;miniTouched=-9;yield return Frames(150);Quiet();string line="view "+layer+" zoom "+z+":";
   foreach(string what in new[]{"unit moved","view changed","dragged"}){if(what=="dragged"&&z<1.5f)continue;var took=new List<double>();double worst=0;
    for(int k=0;k<3;k++){yield return Frames(60);Quiet();probeWant=miniRepaints;if(what=="unit moved"){miniSig=-1;probeWant++;}else if(what=="view changed"){MiniLayer=layer==0?1:0;yield return Frames(90);MiniLayer=layer;probeWant=miniRepaints+1;}else{var d=MiniDrawn();MiniDrag(new Vector2((k&1)==0?-120:120,0));}
     clock.Restart();frame.Restart();double slow=0;while(clock.ElapsedMilliseconds<6000){yield return null;slow=Math.Max(slow,frame.Elapsed.TotalMilliseconds);frame.Restart();if(ready())break;}took.Add(clock.Elapsed.TotalMilliseconds);worst=Math.Max(worst,slow);}
    line+="  "+what+" "+took.Average().ToString("0")+" ms (longest frame "+worst.ToString("0")+")";}
   lines.Add(line);File.WriteAllLines(Path.Combine(folder,"mini.txt"),lines.ToArray());}
  // Where a round world meets itself: is the close-up sharp from side to side?
  MiniLayer=3;miniZoom=5;miniU=.001f;miniTouched=-9;yield return Frames(200);Quiet();yield return Shot(folder,"seam.bmp",10);
  clock.Restart();BuildMiniTexture();lines.Add("whole picture at once "+clock.ElapsedMilliseconds+" ms");clock.Restart();BuildAtlasTexture();lines.Add("atlas picture "+clock.ElapsedMilliseconds+" ms");
  File.WriteAllLines(Path.Combine(folder,"mini.txt"),lines.ToArray());Application.Quit();}
 int probeWant;
}
}
