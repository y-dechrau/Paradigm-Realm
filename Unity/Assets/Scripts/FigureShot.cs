using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The sizes of figures on the map (FigureSize.cs, 27 Dec 2026): the rule checks, and "-hudShot <folder> -figureOnly", which stands
// people, riders, engines, a barbarian and wild animals round a town and photographs them at four zooms.
public partial class RealmGame {
 static void FigureSizeChecks()
 {
  Action<bool,string> check=(ok,what)=>{if(!ok)throw new Exception(what);};Func<float,float,bool> same=(a,b)=>Mathf.Abs(a-b)<.0005f;
  OutlineChecks(check);
  foreach(int w in new[]{64,96,128,192})
  {
   for(int t=0;t<World.UnitNames.Length;t++)
   {
    bool big=World.Mounted(t)||World.IsSiege(t)||t==World.TankUnit||t==World.WarWagonUnit;
    check(same(FigureSize.At(FigureSize.Of(t),w),World.IsNaval(t)?.56f:big?.85f:.80f),World.UnitNames[t]+" is drawn at "+(World.IsNaval(t)?56:big?85:80)+"% at a tile width of "+w);
   }
   check(same(RaiderSize(w/64f),w*.80f),"a barbarian is drawn at 80%");
  }
  check(same(FigureSize.At(FigureSize.Ships,32),.63f),"zoomed out ships stay seven tenths of a figure on foot");check(same(FigureSize.At(.8f,48),.85f)&&same(FigureSize.At(.8f,32),.90f),"zoomed out figures shrink less");
  for(int a=0;a<AnimalKinds;a++)
  {
   float share=AnimalSize(a,1)/(64*AnimalScale[a]);check(share>=.6995f&&share<=.8505f,AnimalCatalog.Names[a]+" is drawn at 70 to 85% ("+share.ToString("0.00")+")");
   for(int b=0;b<AnimalKinds;b++)foreach(float s in new[]{.5f,.75f,1f,2f})if(AnimalScale[a]<AnimalScale[b])check(AnimalSize(a,s)<AnimalSize(b,s),AnimalCatalog.Names[a]+" stays smaller than "+AnimalCatalog.Names[b]);
   check(AnimalSize(a,1)<64,AnimalCatalog.Names[a]+" is narrower than its tile");
  }
 }
 // "-hudShot <folder> -cartOnly" (27 Dec 2026): a walled town on a river, then on level ground, with a flour cart away and with one at its
 // gate. The town must be the same town in both. "-cartSave <file>" also does it for the towns of a save (read only).
 IEnumerator CartShots(string folder)
 {
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=Path.Combine(Application.temporaryCachePath,"cart-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;selected=-1;cityId=-1;
  var home=world.cities.First(c=>c.owner==0);var at=world.At(home.x,home.y);home.pop=4;home.walls=true;/* a larger one would be in disorder, and send no carts */world.units.RemoveAll(u=>world.Distance(u.x,u.y,home.x,home.y)<=3);if(world.animals!=null)world.animals.Clear();
  for(int k=0;k<6;k++){var t=world.Step(home.x,home.y,World.HexDi[k],World.HexDj[k]);if(t==null)continue;t.terrain=k%3==1?7:0;t.woods=0;t.resource=0;t.village=t.ruin=false;t.owner=0;t.road=true;t.farm=k%3!=1;t.mine=false;
   var far=world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);if(k%3!=1&&far!=null&&!world.cities.Any(c=>c.x==far.x&&c.y==far.y)){far.terrain=0;far.woods=0;far.resource=0;far.village=far.ruin=false;far.owner=0;far.road=far.farm=true;far.mine=false;}}
  home.pop=6;
  at.road=true;world.Reveal();Debug.Log("PROBE info: disorder "+world.Disorder(home)+", worked "+world.Worked(home).Count(t=>t.road&&t.farm)+" farms with a road");
  foreach(bool river in new[]{true,false}){at.terrain=river?7:0;world.ResetRiverLinks();LookRangesForget();ClearIso();foreach(int z in new[]{128,64}){if(river)for(int k=0;k<6;k++){var t=world.Step(home.x,home.y,World.HexDi[k],World.HexDj[k]);if(t!=null)t.farm=false;}/* a longer way in: a field next door sends no cart over the river */yield return CartPair(folder,(river?"river-":"level-")+z,home,river,z);}}
  var args=Environment.GetCommandLineArgs();int from=Array.IndexOf(args,"-cartSave");
  if(from>0&&from+1<args.Length){string copy=Path.Combine(Application.temporaryCachePath,"cart-save.json");File.Copy(args[from+1],copy,true);LoadFile(copy);activeSavePath=null;mainMenu=false;viewRealm=0;selected=-1;cityId=-1;foreach(var c in world.cities.Where(c=>c.owner==0&&world.At(c.x,c.y).terrain==7).Take(3).ToList())yield return CartPair(folder,"save-"+c.name,c,true,128);}
  Application.Quit();
 }
 // No figure is ringed in black (FigureOutline.cs, 29 Dec 2026).
 static void OutlineChecks(Action<bool,string> check)
 {
  uint ink=PixelArt.Rgb(16,14,18),skin=PixelArt.Rgb(170,110,70);var p=new uint[128*128];for(int y=30;y<90;y++)for(int x=30;x<90;x++)p[y*128+x]=x<33||y<33||x>86||y>86?ink:skin;
  FigureOutline.Thin(p,128,128);int solid=p.Count(c=>(c>>24)!=0);check(FigureOutline.BlackEdge(p,128,128)==0,"a painted black line is given the colour of what it borders");
  check(solid>=54*54&&solid<=57*57,"and three pixels of it are worn to one ("+solid+")");check(p[60*128+60]==skin,"the figure inside keeps its colours");
  var dark=new uint[128*128];for(int y=30;y<90;y++)for(int x=30;x<90;x++)dark[y*128+x]=ink;var kept=(uint[])dark.Clone();FigureOutline.Thin(dark,128,128);check(dark.SequenceEqual(kept),"a black coat or a dark mane is left as painted");
  var shaft=new uint[128*128];for(int y=20;y<100;y++){shaft[y*128+60]=ink;shaft[y*128+61]=skin;shaft[y*128+62]=ink;}FigureOutline.Thin(shaft,128,128);check(Enumerable.Range(20,80).All(y=>(shaft[y*128+60]>>24)!=0&&(shaft[y*128+62]>>24)!=0),"a spear keeps its breadth");
 }
 IEnumerator CartPair(string folder,string name,City c,bool river,int zoom)
 {
  carts.Clear();Quiet();isoWidth=zoom;FocusTile(c.x,c.y);yield return Frames(120);Quiet();var mine=carts.Where(a=>a.city==c&&!a.dying).ToList();Probe("cart: "+name+" has a cart ("+mine.Count+")",mine.Count>0);if(mine.Count==0)yield break;
  foreach(bool here in new[]{false,true})
  {
   cartTownDrawn="";for(int n=0;n<12;n++){foreach(var a in mine)a.start=Time.realtimeSinceStartup-(a.length/CartSpeed+(here?.15f:CartStop+.5f));yield return null;}
   if(here)Probe("cart: "+name+" is laid over the cart as it stands ("+cartTownDrawn+")",cartTownDrawn==""||cartTownDrawn==(river?"houses":"picture"));/* nothing, where the cart stands before the town */
   foreach(var a in mine)a.start=Time.realtimeSinceStartup-(a.length/CartSpeed+(here?.05f:CartStop+.5f));yield return Shot(folder,"cart-"+name+(here?"-in":"-away")+".bmp",0);
  }
 }
 IEnumerator FigureShots(string folder)
 {
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=Path.Combine(Application.temporaryCachePath,"figure-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;selected=-1;cityId=-1;
  world.wildlife=true;world.barbarians=true;if(world.animals==null)world.animals=new List<Animal>();world.animals.Clear();if(world.raiders==null)world.raiders=new List<Raider>();
  var home=world.cities.First(c=>c.owner==0);world.units.RemoveAll(u=>world.Distance(u.x,u.y,home.x,home.y)<=5);
  Func<Tile,bool> dry=t=>!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.gateLink==0&&!world.cities.Any(c=>c.x==t.x&&c.y==t.y);
  var near=world.tiles.Where(t=>t.realm==0&&world.Distance(t.x,t.y,home.x,home.y)>=1&&world.Distance(t.x,t.y,home.x,home.y)<=4).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y)).ThenBy(t=>t.y).ThenBy(t=>t.x).ToList();
  var free=near.Where(dry).ToList();int n=0;
  foreach(int type in new[]{2,0,1,8,9,World.SwordsmanUnit,World.CavalryUnit,World.TankUnit,4,3})if(n<free.Count){var u=world.Add(0,type,free[n].x,free[n].y);n++;if(type==World.SwordsmanUnit)u.hp=6;}
  if(n<free.Count){world.raiders.Add(new Raider{id=99501,x=free[n].x,y=free[n].y,camp=-1,hp=7});n++;}
  foreach(int kind in new[]{5,0,2,3,7,11})if(n<free.Count){world.animals.Add(new Animal{id=99510+kind,kind=kind,x=free[n].x,y=free[n].y,hp=10});n++;}
  var sea=near.FirstOrDefault(t=>PixelArt.IsWater(t.terrain));if(sea!=null)world.Add(0,World.GalleyUnit,sea.x,sea.y);
  world.Reveal();Quiet();Probe("figures: "+n+" stand round the town",n>=17);
  foreach(int zoom in new[]{128,64,48,32}){isoWidth=zoom;FocusTile(home.x,home.y);yield return Frames(60);Quiet();yield return Shot(folder,"figures-"+zoom+".bmp",20);}
  Application.Quit();
 }
}
}
