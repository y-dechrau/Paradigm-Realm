using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (1 Jan 2027): "-hudShot <folder> -dressOnly" founds towns of many peoples side by side on level ground, a hill and a
// river, photographs them through the ages and checks that no two peoples' towns look alike (TownDress.cs).
public partial class RealmGame {
 System.Collections.IEnumerator TownDressShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText=LookSampleSeed;setupSize=LookSampleSize;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.LearnHomeWorldForShots();for(int k=0;k<world.met.Length;k++)world.met[k]=true;
  int score;var focus=LookBestSpot(out score);if(focus==null){var home=world.units.First(u=>u.owner==0);focus=world.At(home.x,home.y);}
  int[][] sets={new[]{0,1,3,4,5,7,8,9},new[]{10,11,12,13,14,15,159,160},new[]{161,162,163,164,165,166,167,169}};
  int many=Mathf.Min(8,world.civCount);var made=new List<City>();var flat=new List<Tile>();
  foreach(var spot in world.tiles.Where(n=>n.realm==0&&n.gateLink==0&&!n.village&&!PixelArt.IsWater(n.terrain)&&n.terrain!=5&&n.terrain!=17&&n.terrain!=7&&n.owner<0&&world.Distance(n.x,n.y,focus.x,focus.y)<=9&&Mathf.Abs(n.y-focus.y)<=4).OrderBy(n=>world.Distance(n.x,n.y,focus.x,focus.y)).ToList()){
   if(made.Count>=12)break;if(made.Any(c=>world.Distance(c.x,c.y,spot.x,spot.y)<3))continue;spot.terrain=made.Count>=8?2:0;spot.woods=0;spot.resource=0;
   var c2=new City{id=world.nextId++,owner=made.Count%many,x=spot.x,y=spot.y,name="Town "+made.Count,pop=made.Count%3==0?10:6,walls=made.Count%2==0};world.cities.Add(c2);made.Add(c2);}
  world.RebuildTerritory();world.Reveal();foreach(var n in world.tiles)if(n.realm==0){n.seen=true;n.rememberedTerrain=n.terrain;n.rememberedOwner=n.owner;}
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();{int sat=TechnologyCatalog.Index("satellites");if(sat>=0)world.nations[0].tech[sat]=true;world.Reveal();}
  var looks=new HashSet<string>();int asked=0;
  for(int set=0;set<3;set++)for(int age=0;age<5;age++){
   lookAgeTest=new[]{"dawn-","classic-","","industrial-","modern-"}[age];for(int k=0;k<many;k++)world.nations[k].civ=sets[set][k];
   for(int k=0;k<many;k++){var c=made[k];var d=DressOf(c.owner);asked++;looks.Add(LookTownName(c)+d.Roof+"/"+d.Wall+"/"+d.Stone+"/"+d.Thatch+"/"+age);}
   if(set>0&&age>2)continue;ClearIso();isoWidth=64;cityId=-1;cityScreen=false;detailsScreen="";selected=-1;FocusTile(focus.x,focus.y);yield return Frames(age==0&&set==0?90:45);FocusTile(focus.x,focus.y);yield return Shot(folder,"dress-"+set+"-"+age+".bmp",15);}
  {var gone=new List<string>();for(int f=1;f<TownDress.Heads.Length;f++)foreach(string a in new[]{"classic","","industrial"}){foreach(string k in new[]{"open-0","open-1","open-2","walled-0","walled-1","walled-2"}){string n=TownDress.Heads[f]+(a==""?"":a+"-")+k;if(LookArtOf(n)==null)gone.Add(n);}for(int k=0;k<8;k++){string n=TownDress.Heads[f]+"build-"+(a==""?"medieval":a)+"-"+k;if(LookArtOf(n)==null)gone.Add(n);}}
   Probe("town looks: all 168 painted towns and houses of the four families are there"+(gone.Count>0?", missing "+string.Join(" ",gone.Take(4)):""),gone.Count==0);
   world.nations[0].civ=10;world.nations[1].civ=13;world.nations[2].civ=7;world.nations[3].civ=11;lookAgeTest="";var heads=Enumerable.Range(0,4).Select(k=>LookTownName(made[k])).ToList();
   Probe("town looks: each family builds its own shapes ("+string.Join(", ",heads)+"), and the desert's dome stands without its tower",heads[0].StartsWith("east-")&&heads[1].StartsWith("sun-")&&heads[2].StartsWith("north-")&&heads[3].StartsWith("felt-")&&HouseKind(1,5,9)==4&&HouseKind(1,5,5)==5&&HouseKind(0,5,9)==5);
   lookAgeTest="dawn-";Probe("town looks: in the Dawn Age all still live in the shared huts",Enumerable.Range(0,4).All(k=>LookTownName(made[k]).StartsWith("dawn-")));}
  Probe("town looks: every people builds in its own materials and forms ("+looks.Count+" looks of "+asked+" asked)",looks.Count==asked);
  {var all=dressedBy.Values.SelectMany(v=>v).ToList();Probe("town looks: the pictures were made ("+all.Count+") and none fell back to the shared one",all.Count>40&&all.All(p=>p.Value!=null&&p.Value!=LookArt(p.Key)));}
  {var art=LookArt("walled-2");var d=TownDress.Of(0,0);var px=ReadArtPixels(art).ToArray();var w=System.Diagnostics.Stopwatch.StartNew();d.Paint(px,art.width,art.height,2);Probe("town looks: a picture is painted quickly ("+w.ElapsedMilliseconds+" ms) and keeps its outline",w.ElapsedMilliseconds<60&&px.Zip(ReadArtPixels(art),(a,b)=>a>>24==b>>24).All(x=>x));}
  lookAgeTest=null;Application.Quit();
 }
}
}
