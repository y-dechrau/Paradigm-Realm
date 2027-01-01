using System.Collections;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (1 Jan 2027): "-hudShot <folder> -hushedOnly" starts a game with the Hushed Land (HushedLand.cs), uncovers it and
// photographs its three lands, both deadly trees, the dead ground and the five creatures. "-hushedSeed <n>" takes another world.
public partial class RealmGame {
 IEnumerator HushedShots(string folder){
  System.IO.Directory.CreateDirectory(folder);var args=System.Environment.GetCommandLineArgs();int si=System.Array.IndexOf(args,"-hushedSeed");seedText=si>=0?args[si+1]:"358";setupSize=3;setupShape=1;setupMap=0;setupHushed=Hushed.Always;setupFantasyRivals=false;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();setupHushed=Hushed.Surprise;hasSession=true;guide=false;openingStory=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  Probe("hushed: a game started with it has it ("+world.BlightLand()+" tiles)",world.HasHushedLand);int notes=world.log.Count(l=>l.Contains("no bird sings"));
  var land=world.tiles.Where(t=>t.blight>0).ToList();var all=new System.Collections.Generic.HashSet<Tile>(land);foreach(var t in land)foreach(var n in world.tiles)if(world.Distance(n.x,n.y,t.x,t.y)<=3)all.Add(n);foreach(var t in all){t.seen=true;t.rememberedTerrain=t.terrain;t.rememberedResource=t.resource;t.rememberedOwner=t.owner;}
  world.wildlife=true;world.seeAll=true;world.turn=60;world.nations[0].tech[TechnologyCatalog.Index("fission")]=true;world.tech=world.nations[0].tech;world.SpawnHushedAnimalsForChecks(60);Probe("hushed: its creatures are there ("+world.HushedAnimalCount()+")",world.HushedAnimalCount()>=4);
  foreach(var n in new[]{"hush-comb-0","hush-comb-1","hush-comb-2","hush-comb-3","hush-comb-4","hush-comb-5","hush-needle-0","hush-needle-1","hush-grass-0","hush-grass-1","hush-seed-0","hush-seed-1","hush-broad-0","hush-broad-1","hush-strangler-0","hush-strangler-1","hush-stilt-0","hush-stilt-1","hush-stilt-2","hush-stilt-3","hush-slab-0","hush-slab-1","hush-slab-2","hush-ring-0"})if(LookArtOf(n)==null)Probe("hushed: picture "+n,false);Probe("hushed: its map pictures load",LookArtOf("hush-ring-0")!=null);
  for(int k=Hushed.First;k<Hushed.First+Hushed.Kinds;k++)Probe("hushed: "+AnimalCatalog.Names[k]+" has its picture",SpriteSlot("animal-"+k)!=null);Probe("hushed: Heavy Sand has its picture",SpriteSlot("res-128")!=null);
  int cx=0,cy=0;{var mid=land.OrderByDescending(t=>world.DepthInBlight(t)*10-land.Min(o=>o.terrain==t.terrain?99:world.Distance(o.x,o.y,t.x,t.y))).First();cx=mid.x;cy=mid.y;}
  System.Func<Tile,int,IEnumerator> go=(t,wide)=>HushLook(t,wide);
  isoWidth=32;FocusTile(cx,cy);yield return Frames(50);yield return Shot(folder,"hushed-far.bmp",20);isoWidth=64;FocusTile(cx,cy);yield return Frames(50);yield return Shot(folder,"hushed-wide.bmp",20);
  world.animals.Clear();
  foreach(var pick in new[]{new{n="combwood",b=Hushed.Combwood},new{n="white-sea",b=Hushed.WhiteSea},new{n="drowned-streets",b=Hushed.Streets}}){var at=land.Where(t=>t.terrain==pick.b).OrderByDescending(t=>land.Count(o=>o.terrain==pick.b&&world.Distance(o.x,o.y,t.x,t.y)<=2)).First();yield return go(at,128);yield return Shot(folder,"hushed-"+pick.n+".bmp",20);}
  // The trees that kill, and the words that say so.
  var pine=land.FirstOrDefault(t=>world.NeedleAim(t)!=null);Probe("hushed: a needle pine stands there",pine!=null);if(pine!=null){var aim=world.NeedleAim(pine);yield return go(pine,128);selected=-1;yield return Shot(folder,"hushed-needle.bmp",20);Probe("hushed: the tile it points at says so ("+world.HushText(aim)+")",world.HushText(aim).Contains("spears"));}
  var root=land.FirstOrDefault(t=>world.StranglerAt(t));Probe("hushed: a strangler stands there",root!=null);if(root!=null){yield return go(root,128);yield return Shot(folder,"hushed-strangler.bmp",20);Probe("hushed: its tile says so ("+world.HushText(root)+")",world.HushText(root).Contains("strangler"));}
  var dead=land.FirstOrDefault(t=>t.oldSite>0);if(dead!=null){yield return go(dead,128);yield return Shot(folder,"hushed-dead.bmp",20);}
  // One of each creature, side by side.
  {var mid=world.At(cx,cy);int kind=Hushed.First;foreach(var t in land.Where(t=>t.terrain!=5&&t.oldSite==0).OrderBy(t=>world.Distance(t.x,t.y,cx,cy)).ThenBy(t=>t.x)){if(kind>=Hushed.First+Hushed.Kinds)break;if(world.animals.Any(a=>world.Distance(a.x,a.y,t.x,t.y)<2))continue;world.animals.Add(new Animal{id=world.nextId++,kind=kind++,x=t.x,y=t.y,hp=10});}yield return go(mid,128);yield return Shot(folder,"hushed-creatures.bmp",20);}
  // A soldier inside, and what the way to the next tile costs.
  {var start=land.Where(t=>t.terrain!=5&&world.AnimalAt(t.x,t.y)==null&&!world.NeedlesOver(t)).OrderByDescending(t=>world.DepthInBlight(t)).First();var u=world.Add(0,2,start.x,start.y);u.hp=8;world.LearnPlaceForChecks(0,start.x,start.y,5);selected=u.id;yield return go(start,96);var goal=land.Where(t=>t.terrain!=5&&world.Distance(t.x,t.y,start.x,start.y)==3).First();var plan=world.RoutePlan(u,goal.x,goal.y);Probe("hushed: the way says what it costs ("+plan.note+")",plan.note.Contains("health"));yield return Shot(folder,"hushed-soldier.bmp",20);}
  Probe("hushed: nothing was told before it was seen",notes==0||land.Any(t=>world.Distance(t.x,t.y,world.cities[0].x,world.cities[0].y)<5));
  Application.Quit();
 }
 IEnumerator HushLook(Tile t,int wide){isoWidth=wide;FocusTile(t.x,t.y);yield return Frames(45);}
}
}
