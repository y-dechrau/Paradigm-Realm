using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (18 Dec 2026): "-hudShot <folder> -resourceFilterOnly" starts a game with the home world known, opens the mini-map's
// Resources view and works its "Show:" list with real clicks, the wheel and Escape, photographing each step.
public partial class RealmGame {
 System.Collections.IEnumerator ResourceFilterShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  // Everything is known in the second run (-resourceAll), to fill the list past what fits; in the first only what a new player knows.
  bool all=System.Environment.GetCommandLineArgs().Contains("-resourceAll");world.LearnHomeWorldForShots();if(all)for(int k=0;k<world.nations[0].tech.Length;k++)world.nations[0].tech[k]=true;
  world.Reveal();while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();detailsScreen="";selected=-1;int keep=MiniLayer;MiniLayer=ResourcesLayer;miniBuilt=-99;resBuilt=-99;yield return Frames(30);
  System.Func<Rect,Vector2> mid=r=>{var p=wideMatrix.MultiplyPoint3x4(new Vector3(r.center.x,r.center.y,0));return new Vector2(p.x,p.y);};
  int hidden=world.tiles.Count(t=>t.realm==0&&t.resource>0&&!world.ResourceSeen(0,t.resource));
  Probe("resource filter: the bar shows on the Resources view, "+resFound.Count+" kinds found, "+MiniResCount(0)+" places ("+hidden+" places are of resources not yet known)",resFound.Count>0&&resFound.All(r=>world.ResourceSeen(0,r))&&(all||hidden>0));
  yield return Shot(folder,"resfilter-0-all.bmp",20);
  var at=mid(MiniResBar);yield return ClickAt(at.x,at.y);yield return Frames(5);Probe("resource filter: a click on the bar opens the list",miniResOpen);
  var list=MiniResLayout();Probe("resource filter: the list lies inside the screen ("+list+")",list.x>=0&&list.y>=40&&list.xMax<=MapW&&list.yMax<=MiniResBar.y);
  {var st=MiniResStyle();bool fits=miniResEntries.All(e=>st.CalcSize(new GUIContent(MiniResName(e.Key))).x+st.CalcSize(new GUIContent(MiniResCount(e.Key).ToString())).x+36<=e.Value.width);Probe("resource filter: every name and count fits its entry",fits);}
  yield return Shot(folder,"resfilter-1-list.bmp",10);
  if(miniResRows>ResRowsShown){float zoom=miniZoom;float mapZoom=isoWidth;var over=mid(list);yield return ClickAt(over.x,over.y,1);yield return Frames(4);bool stays=miniResOpen&&miniResFilter==0;/* Unity reads a wheel turn at the real pointer, wherever the owner left it, so the turn is handed straight to the list's own handler. */bool took=MiniResBlocks(new Event{type=EventType.ScrollWheel,mousePosition=list.center,delta=new Vector2(0,3)})&&MiniResBlocks(new Event{type=EventType.ScrollWheel,mousePosition=list.center,delta=new Vector2(0,3)});bool outside=MiniResBlocks(new Event{type=EventType.ScrollWheel,mousePosition=new Vector2(300,400),delta=new Vector2(0,3)});yield return Frames(5);
   Probe("resource filter: a right-click on the list changes nothing",stays);Probe("resource filter: the wheel over the list scrolls it and is taken; elsewhere it is left for the map ("+miniResScroll+")",took&&!outside&&miniResScroll==2&&miniZoom==zoom&&isoWidth==mapZoom);yield return Shot(folder,"resfilter-1b-scrolled.bmp",10);MiniResLayout();}
  int want=miniResEntries.Select(e=>e.Key).First(id=>id>0);var row=miniResEntries.First(e=>e.Key==want).Value;int camBefore=Mathf.RoundToInt(camI*100+camJ);
  at=mid(row);yield return ClickAt(at.x,at.y);yield return Frames(8);
  Probe("resource filter: choosing "+MiniResName(want)+" shows only it ("+resDots.Count(d=>MiniResMatch(d.r))+" of "+resDots.Count+")",miniResFilter==want&&!miniResOpen&&resDots.Count(d=>MiniResMatch(d.r))==MiniResCount(want)&&resDots.Where(d=>MiniResMatch(d.r)).All(d=>d.r==want));
  Probe("resource filter: the click did not reach the map or anything under the list",Mathf.RoundToInt(camI*100+camJ)==camBefore&&detailsScreen==""&&selected==-1);
  yield return Shot(folder,"resfilter-2-one.bmp",20);
  at=mid(MiniResBar);yield return ClickAt(at.x,at.y);yield return Frames(5);MiniResLayout();var kind=miniResEntries.First(e=>e.Key<0);at=mid(kind.Value);yield return ClickAt(at.x,at.y);yield return Frames(8);
  Probe("resource filter: choosing a kind ("+MiniResName(kind.Key)+") shows that kind",miniResFilter==kind.Key&&resDots.Where(d=>MiniResMatch(d.r)).All(d=>-ResKind(d.r)==kind.Key)&&resDots.Any(d=>MiniResMatch(d.r)));yield return Shot(folder,"resfilter-3-kind.bmp",20);
  at=mid(MiniResBar);yield return ClickAt(at.x,at.y);yield return Frames(5);bool open=miniResOpen;yield return Send(new Event{type=EventType.KeyDown,keyCode=KeyCode.Escape});yield return Frames(5);
  Probe("resource filter: Escape closes the list and nothing else",open&&!miniResOpen&&!pauseMenu&&miniResFilter==kind.Key);pauseMenu=false;
  at=mid(MiniResBar);yield return ClickAt(at.x,at.y);yield return Frames(5);MiniResLayout();at=mid(miniResEntries.First(e=>e.Key==0).Value);yield return ClickAt(at.x,at.y);yield return Frames(8);
  Probe("resource filter: All resources brings them all back",miniResFilter==0&&resDots.All(d=>MiniResMatch(d.r)));
  // A resource under a town is found too.
  if(!world.cities.Any(c=>c.owner==0))world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();cityScreen=false;detailsScreen="";yield return Frames(5);
  {var town=world.cities.First(c=>c.owner==0);var under=world.At(town.x,town.y);int was=under.resource;int r=resFound[0];under.resource=r;resBuilt=-99;miniResFilter=r;yield return Frames(5);
   Probe("resource filter: a chosen resource under your town is among the dots",resDots.Any(d=>d.x==town.x&&d.y==town.y&&d.r==r));yield return Shot(folder,"resfilter-4-under-town.bmp",20);under.resource=was;miniResFilter=0;resBuilt=-99;}
  MiniLayer=keep;Application.Quit();
 }
}
}
