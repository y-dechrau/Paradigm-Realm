using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace ParadigmRealm {
// Rule checks for the Earth map (EarthWorld.cs, EarthPlaces.cs), and "-earthProbe <folder>": a small picture and a count of every size.
public static class EarthChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception(what);}
 internal static World Earth(int seed,int size,int civs){return World.New(seed,"Azure Crown",World.EarthLand,1,1,0,size,1,civs,civChoice:0,hex:true,natives:false,rations:true,worlds:0);}
 static bool Dry(Tile t){return t.terrain!=4&&t.terrain!=6&&t.terrain!=12&&t.terrain!=14;}
 static bool Near(World w,double lat,double lon,Func<Tile,bool> test,double far=0){return w.tiles.Any(t=>t.realm==0&&World.Degrees(w.LatitudeOf(t),w.LongitudeOf(t),lat,lon)<=Math.Max(far,220.0/w.Width*1.6)&&test(t));}
 public static void Run(){
  Check(World.LandTypeNames[World.EarthLand]=="Earth"&&World.LandTypeTexts.Length==World.LandTypeNames.Length,"Earth is offered");
  foreach(int res in World.EarthResources())Check(ResourceRegistry.Of(res)!=null,"every region names a resource of the game");Check(World.EarthSiteCount>120,"the old cities are listed ("+World.EarthSiteCount+")");
  foreach(int size in new[]{0,2,3}){
   var w=Earth(41+size,size,size==0?4:6);string which=World.MapSizeNames[size]+" Earth: ";Check(w.IsEarth&&w.Valid(),which+"a valid world"+w.WhyInvalid());
   var home=w.tiles.Where(t=>t.realm==0).ToList();double all=0,dry=0;foreach(var t in home){double k=Math.Cos(w.LatitudeOf(t)*Math.PI/180);all+=k;if(Dry(t))dry+=k;}Check(dry/all>.25&&dry/all<.34,which+"three tenths of it is land ("+(dry/all).ToString("0.00")+")");
   // Known places are what they are.
   Action<string,double,double,Func<Tile,bool>> at=(name,la,lo,test)=>Check(Near(w,la,lo,test),which+name);
   at("the Sahara is desert",23,12,t=>t.terrain==3);at("the Amazon is jungle",-5,-64,t=>t.terrain==11);at("the Congo is jungle",0,20,t=>t.terrain==11);at("Greenland is ice",73,-40,t=>t.terrain==15);at("Siberia is taiga",62,105,t=>t.terrain==13);at("the Himalaya is high",29,85,t=>t.terrain==5||t.terrain==2);at("the Andes are high",-14,-72,t=>t.terrain==5||t.terrain==2);at("the Gobi is desert",43,104,t=>t.terrain==3);at("the Australian heart is desert",-25,130,t=>t.terrain==3);at("Serengeti is savanna",-3,34,t=>t.terrain==16);at("the Atlantic is sea",30,-45,t=>t.terrain==4);at("the Pacific is sea",0,-150,t=>t.terrain==4);at("Antarctica is ice",-80,40,t=>t.terrain==15||t.terrain==14);at("the Nile runs",24,32.5,t=>t.terrain==7);
   if(size>=2){at("Britain stands",53,-2,Dry);at("Japan stands",36,138,Dry);at("New Zealand stands",-41,174,Dry);at("Madagascar stands",-20,47,Dry);at("the Mediterranean is sea",35,18,t=>t.terrain==4||t.terrain==12);
    var land=w.LandOf(w.PlaceAt(46,3));Check(land.Contains(w.PlaceAt(30.5,114))&&!land.Contains(w.PlaceAt(40,-90)),which+"Europe is joined to China and not to America");var west=w.LandOf(w.PlaceAt(40,-90));Check(west.Contains(w.PlaceAt(-10,-55)),which+"the Americas are joined");Check(land.Contains(w.PlaceAt(8,8)),which+"and Africa to Asia");
    Check(w.SeaJoins(30,-45,35,18),which+"a ship can enter the Mediterranean");Check(w.SeaJoins(30,-45,43,34.5),which+"and the Black Sea");Check(w.SeaJoins(30,-45,0,-150),which+"and the oceans are one");}
   foreach(var t in home.Where(t=>t.resource>0))if(!World.IsSeaResource(t.resource))Check(!(t.terrain==4||t.terrain==6||t.terrain==12)||ResourceRegistry.Of(t.resource).place==ResourceRegistry.Place.Sea,which+"land resources lie on land");
   int astray=0,seen=0;foreach(var t in home.Where(t=>t.resource>0)){seen++;if(!w.EarthHas(t.resource,t)&&!w.NearStart(t))astray++;}Check(seen>home.Count/40&&astray==0,which+"every resource lies in a region of its own, but for those beside the first towns ("+astray+" of "+seen+")");
   var ruins=home.Where(t=>t.oldSite>0).ToList();Check(ruins.Count>=6&&ruins.All(t=>w.OldName(t)!=""),which+"every ruin is a place that was ("+ruins.Count+")");foreach(var t in ruins){var p=w.OldPlace(t);Check(World.Degrees(w.LatitudeOf(t),w.LongitudeOf(t),p[0],p[1])<=Math.Max(3,w.TileDegrees*2.7),which+w.OldName(t)+" lies where it lay");}
   Check(ruins.All(t=>!w.OldSiteText(t,true).Contains(w.OldName(t))),which+"nobody knows its old name in the first year");
   for(int o=0;o<w.civCount;o++)for(int p=0;p<o;p++){var a=w.units.Concat<object>(new object[0]).OfType<Unit>().FirstOrDefault(u=>u.owner==o);var b=w.units.FirstOrDefault(u=>u.owner==p);if(a!=null&&b!=null)Check(w.Distance(a.x,a.y,b.x,b.y)>=4,which+"no two peoples begin on top of each other");}
   for(int o=0;o<w.civCount;o++){var u=w.units.First(a=>a.owner==o);Check(w.ResourceNear(u.x,u.y,79,5)&&w.ResourceNear(u.x,u.y,69,5),which+"copper and stone are near every start");}
   var again=SaveCompaction.FromSave(UnityEngine.JsonUtility.ToJson(w));again.UpgradeSave();Check(again.Valid()&&ruins.All(t=>again.OldName(again.At(t.x,t.y))==w.OldName(t)),which+"a save keeps the names");
   for(int turn=0;turn<3;turn++)w.EndTurn();Check(w.Valid(),which+"it can be played");
   var same=Earth(90+size,size,size==0?4:6);int differ=0;for(int i=0;i<w.Width*w.Height;i++)if((w.tiles[i].terrain==4)!=(same.tiles[i].terrain==4))differ++;Check(differ==0,which+"the coasts are the same in every game ("+differ+")");}
  // Turned out by the old way of asking: a flat Earth is a globe.
  Check(World.New(3,"",World.EarthLand,1,1,0,0,0,3,civChoice:0,hex:true,natives:false).IsEarth,"the Earth is always round");
 }
 static readonly int[] Ink={0x7cb342,0x2e7d32,0x8d6e63,0xf0d58a,0x1e4e8c,0x4e342e,0x4fa3e0,0x3f9be8,0xb0bec5,0x6b7a4b,0xa1887f,0x0b5d1e,0x26c6da,0x4a7c6f,0xd0e7ee,0xffffff,0xc0b84a,0xbf360c,0x777777,0x2e8b77,0xc8b560};
 // One BMP a size: tiles 4 by 2, odd rows shifted; what is asked for is marked (resources white, ruins red, first towns magenta).
 public static void Probe(string folder){
  Directory.CreateDirectory(folder);var log=new List<string>();foreach(int size in new[]{0,1,2,3,4,5,6}){
   var clock=System.Diagnostics.Stopwatch.StartNew();var w=Earth(7,size,World.MaxCivsBySize[size]);long ms=clock.ElapsedMilliseconds;int k=size<=1?3:size<=3?2:1,W=w.Width*4*k+2*k,H=w.Height*2*k;var px=new int[W*H];
   var home=w.tiles.Take(w.Width*w.Height).ToList();
   foreach(var t in home){int x0=(t.x*4+((t.y&1)==1?2:0))*k,y0=t.y*2*k;int c=Ink[t.terrain];for(int y=0;y<2*k;y++)for(int x=0;x<4*k;x++)px[(y0+y)*W+x0+x]=c;if(t.oldSite>0)for(int y=0;y<2*k;y++)for(int x=0;x<2*k;x++)px[(y0+y)*W+x0+k+x]=0xff0000;else if(t.oldWay>0)for(int x=0;x<4*k;x++)px[(y0+k/2)*W+x0+x]=0x222222;}
   for(int o=0;o<w.civCount;o++){var u=w.units.First(a=>a.owner==o);for(int y=-2*k;y<=3*k;y++)for(int x=-2*k;x<=5*k;x++){int a=u.x*4*k+x,b=u.y*2*k+y;if(a>=0&&b>=0&&a<W&&b<H)px[b*W+a]=o==0?0xffff00:0xff00ff;}}
   Bmp(Path.Combine(folder,"earth-"+size+".bmp"),px,W,H);
   var land=home.Where(Dry).ToList();var by=home.GroupBy(t=>t.terrain).OrderByDescending(g=>g.Count()).Select(g=>World.TerrainNames[g.Key]+" "+g.Count());int kinds=home.Where(t=>t.resource>0).Select(t=>t.resource).Distinct().Count();
   log.Add(World.MapSizeNames[size]+" "+w.Width+"x"+w.Height+" "+ms+" ms, valid "+w.Valid()+", land "+land.Count+", resources "+home.Count(t=>t.resource>0)+" of "+kinds+" kinds, ruins "+home.Count(t=>t.oldSite>0)+", highway tiles "+home.Count(t=>t.oldWay>0)+", mountains "+(100*land.Count(t=>t.terrain==5)/land.Count)+"% hills "+(100*land.Count(t=>t.terrain==2)/land.Count)+"% rivers "+(100*land.Count(t=>t.terrain==7)/land.Count)+"%");log.Add("   "+string.Join(", ",by.ToArray()));
   log.Add("   starts: "+string.Join(" ",Enumerable.Range(0,w.civCount).Select(o=>w.units.First(a=>a.owner==o)).Select(u=>w.LatitudeOf(w.At(u.x,u.y)).ToString("0")+","+w.LongitudeOf(w.At(u.x,u.y)).ToString("0")).ToArray()));}
  File.WriteAllLines(Path.Combine(folder,"earth.txt"),log.ToArray());}
 static void Bmp(string file,int[] px,int w,int h){int row=(w*3+3)/4*4;var b=new byte[54+row*h];b[0]=66;b[1]=77;BitConverter.GetBytes(b.Length).CopyTo(b,2);b[10]=54;b[14]=40;BitConverter.GetBytes(w).CopyTo(b,18);BitConverter.GetBytes(h).CopyTo(b,22);b[26]=1;b[28]=24;for(int y=0;y<h;y++)for(int x=0;x<w;x++){int c=px[y*w+x],o=54+(h-1-y)*row+x*3;b[o]=(byte)c;b[o+1]=(byte)(c>>8);b[o+2]=(byte)(c>>16);}File.WriteAllBytes(file,b);}
}
public partial class World {
 internal double TileDegrees{get{return EarthTile;}}
 internal HashSet<Tile> LandOf(Tile from){var been=new HashSet<Tile>{from};var q=new Queue<Tile>();q.Enqueue(from);while(q.Count>0){var a=q.Dequeue();foreach(int j in PassageSteps(a.y*Width+a.x)){var n=tiles[j];if(n.realm==0&&n.terrain!=4&&n.terrain!=12&&n.terrain!=14&&been.Add(n))q.Enqueue(n);}}return been;}
 internal bool SeaJoins(double la,double lo,double lb,double lp){Func<double,double,Tile> sea=(a,b)=>tiles.Where(t=>t.realm==0&&t.terrain==4&&DegreesTo(t,a,b)<EarthTile*3).OrderBy(t=>DegreesTo(t,a,b)).FirstOrDefault();var s=sea(la,lo);var e=sea(lb,lp);if(s==null||e==null)return false;
  var been=new HashSet<Tile>{s};var q=new Queue<Tile>();q.Enqueue(s);while(q.Count>0){var a=q.Dequeue();if(a==e)return true;foreach(int j in PassageSteps(a.y*Width+a.x)){var n=tiles[j];if(n.realm==0&&(n.terrain==4||n.terrain==14)&&been.Add(n))q.Enqueue(n);}}return false;}
 internal bool NearStart(Tile t){return units.Any(u=>Distance(u.x,u.y,t.x,t.y)<=7)||cities.Any(c=>Distance(c.x,c.y,t.x,t.y)<=7);}
}
}
