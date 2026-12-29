using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // "-hudShot <folder> -earthOnly": Earth on the setup page, and a Large Earth begun and seen from several places (29 Dec 2026).
 IEnumerator EarthShots(string folder){
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;mainMenu=false;nameSetup=true;setupPage=1;setupGroup=FirstPage;setupCiv=165;proposedName="Farstep Herds";setupSize=3;setupShape=1;setupMap=World.EarthLand;setupCivs=8;seedText="29";
  yield return Frames(10);Probe("earth: the page keeps the choice",setupMap==World.EarthLand&&setupShape==1);yield return Shot(folder,"earth-setup.bmp");
  setupShape=0;yield return Frames(4);Probe("earth: choosing Flat afterwards leaves the Earth",setupMap!=World.EarthLand&&setupShape==0);setupShape=1;setupMap=World.EarthLand;yield return Frames(3);
  float began=Time.realtimeSinceStartup;StartGame();guide=false;openingStory=false;Debug.Log("PROBEINFO earth: begun in "+((Time.realtimeSinceStartup-began)*1000).ToString("0")+" ms");nameSetup=false;yield return Frames(30);Probe("earth: the game is on the Earth",world.IsEarth&&world.Valid());yield return Shot(folder,"earth-start.bmp",30);
  int turns=0;began=Time.realtimeSinceStartup;for(;turns<5;turns++)world.EndTurn();Debug.Log("PROBEINFO earth: a turn takes "+((Time.realtimeSinceStartup-began)*200).ToString("0")+" ms");
  world.seeAll=true;world.gatesLocked=false;gateScene=null;foreach(var t in world.tiles)if(t.realm==0)t.seen=true;world.EndVisibilityCache();atlasTexture=null;selected=-1;cityId=-1;
  var places=new[]{new{n="europe",la=47.0,lo=8.0},new{n="nile",la=27.0,lo=33.0},new{n="amazon",la=-6.0,lo=-64.0},new{n="japan",la=36.0,lo=130.0},new{n="himalaya",la=30.0,lo=84.0},new{n="bering",la=64.0,lo=-178.0}};
  foreach(var p in places){isoWidth=70;var t=world.PlaceAt(p.la,p.lo);FocusTile(t.x,t.y);yield return Frames(60);yield return Shot(folder,"earth-"+p.n+".bmp",30);}
  isoWidth=26;{var t=world.PlaceAt(44,12);FocusTile(t.x,t.y);yield return Frames(60);yield return Shot(folder,"earth-wide.bmp",40);}
  Application.Quit();
 }
}
}
