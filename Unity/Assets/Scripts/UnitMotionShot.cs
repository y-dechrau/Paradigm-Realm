using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (1 Jan 2027): "-hudShot <folder> -motionOnly" lines up every home-world unit, has each strike a stand-in beside it and
// photographs the blow at five moments, then has them all walk; it checks that no home unit is left without movement (UnitMotion.cs).
public partial class RealmGame {
 System.Collections.IEnumerator UnitMotionShots(string folder){
  System.IO.Directory.CreateDirectory(folder);seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.LearnHomeWorldForShots();for(int k=0;k<world.met.Length;k++)world.met[k]=true;while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();
  var types=Enumerable.Range(0,24).Concat(Enumerable.Range(38,5)).ToList();int still=0;foreach(int t in types){bool moves=World.IsNaval(t)||WalkFrame(t,.3f)!=null||UnitMotion.Walking(t,.2f).up>0;if(!moves)still++;}
  Probe("motion: every home-world unit moves as it walks or sails ("+(types.Count-still)+" of "+types.Count+")",still==0);
  int dumb=types.Count(t=>World.Power[t]>0&&CombatFrames(t,"attack").Length==0&&Enumerable.Range(1,9).All(k=>{var p=UnitMotion.Striking(t,k/10f);return Mathf.Abs(p.along)<.005f&&Mathf.Abs(p.turn)<.3f;}));
  Probe("motion: every home-world soldier, engine and warship has a blow or a shot ("+dumb+" without)",dumb==0);
  Probe("motion: a blow starts and ends where the figure stands, and a walk never sinks into the ground",types.All(t=>{var a=UnitMotion.Striking(t,0);var b=UnitMotion.Striking(t,1);return Mathf.Abs(a.along)<.002f&&Mathf.Abs(b.along)<.006f&&Mathf.Abs(b.turn)<.4f&&Enumerable.Range(0,60).All(k=>UnitMotion.Walking(t,k*.05f).up>=0);}));
  // A plain of grass with a strip of sea along its foot.
  var home=world.units.First(u=>u.owner==0);int cx=home.x,cy=Mathf.Clamp(home.y,12,world.Height/2+6);int sea=world.tiles.First(n=>n.realm==0&&PixelArt.IsWater(n.terrain)).terrain;world.units.Clear();if(world.animals!=null)world.animals.Clear();world.cities.Clear();
  foreach(var n in world.tiles){int d=world.Distance(n.x,n.y,cx,cy);if(n.realm!=0||d>16)continue;int dy=n.y-cy;n.terrain=dy>=4?sea:0;n.woods=0;n.resource=0;n.village=false;n.farm=n.mine=n.road=n.cleared=false;n.oldSite=0;n.oldWay=0;n.seen=true;}
  world.seeAll=true;world.Reveal();world.RebuildTerritory();miniBuilt=-99;ClearIso();var made=new List<Unit>();var foes=new List<Unit>();int a1=0,s1=0;
  foreach(int t in types){bool ship=World.IsNaval(t);if(World.Power[t]<=0&&!ship&&t!=0&&t!=10&&t!=15&&t!=11)continue;int k=ship?s1++:a1++,x=cx-7+(k%5)*3,y=ship?cy+4+(k/5)*2:cy-5+(k/5)*2;x=(x+world.Width)%world.Width;var u=world.Add(0,t,x,y);u.fortified=false;made.Add(u);var f=world.Add(1,ship?World.GalleyUnit:2,(x+1)%world.Width,y);foes.Add(f);}
  world.Reveal();selected=-1;cityId=-1;cityScreen=false;detailsScreen="";yield return Frames(5);isoWidth=128;
  foreach(float at in new[]{.2f,.34f,.45f,.62f,.85f}){float until=Time.realtimeSinceStartup+1.2f;while(Time.realtimeSinceStartup<until){FocusTile(cx,cy);strikes.Clear();for(int k=0;k<made.Count;k++)if(World.Power[made[k].type]>0)strikes[made[k].id]=new Strike{from=new Vector2Int(made[k].x,made[k].y),target=new Vector2Int(foes[k].x,foes[k].y),t=at};gateScene=null;detailsScreen="";world.newContacts.Clear();yield return null;}
   yield return Shot(folder,"strike-"+Mathf.RoundToInt(at*100)+".bmp",1);}
  Probe("motion: the code moved those without clips ("+codeMoved+" drawings) and no error was thrown",codeMoved>50);
  strikes.Clear();foreach(var f in foes)world.units.Remove(f);int was=codeMoved;
  foreach(float w in new[]{.15f,.45f,.8f}){float until=Time.realtimeSinceStartup+.8f;while(Time.realtimeSinceStartup<until){FocusTile(cx,cy);detailsScreen="";for(int k=0;k<made.Count;k++){if(World.IsNaval(made[k].type))continue;var g=new Glide();g.path.Add(new Vector2Int(made[k].x,made[k].y));g.path.Add(new Vector2Int(foes[k].x,foes[k].y));g.t=w;g.walk=w;unitGlides[made[k].id]=g;}yield return null;}
   yield return Shot(folder,"walk-"+Mathf.RoundToInt(w*100)+".bmp",1);}
  Probe("motion: marching figures are moved by the code ("+(codeMoved-was)+")",codeMoved-was>50);Application.Quit();
 }
}
}
