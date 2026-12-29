using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The Earth as a map (owner, 29 Dec 2026: "add a accurate scale earth as a map option. populate the biomes exactly as earth. resource
// distribution the same. ruins should also be placed in accurate areas"). Land type 5, always a globe. Every tile is laid over the
// survey picture in EarthData.cs by its own latitude and longitude, so distances and shapes are the real ones at the size of a tile:
// about 1.2 degrees across on the largest map, 10 on the smallest, where narrow lands and seas have to be simplified. Then:
//  - an island or lake too small to win a tile outright still gets one if it is a fair part of a tile;
//  - the straits ships need stay open and the two land bridges stay whole;
//  - ranges are peaks with passes between them, worn old ranges are hills; great volcanoes stand where they stand;
//  - the great rivers run along their real courses, more of them on larger maps.
// The land is the same in every game; the seed chooses who starts where, small deposits and wildlife. The rules that shape and balance
// made-up worlds (LevelUplands, HarmoniseBiomes, PlaceBalancedResources) are not used. Places: EarthPlaces.cs. Checks: EarthChecks.cs.
public partial class World {
 public const int EarthLand=5;const int EarthW=720,EarthH=360,EarthSeed=4242;
 public bool IsEarth{get{return mapType==EarthLand&&mapShape==2;}}
 static byte[] earthCells;static int[] earthPart;static double[] earthPartSize;
 static byte[] EarthCells(){
  if(earthCells!=null)return earthCells;var run=Convert.FromBase64String(EarthData.Cells);var c=new byte[EarthW*EarthH];int at=0;
  for(int i=0;i+1<run.Length;i+=2)for(int k=0;k<run[i+1]&&at<c.Length;k++)c[at++]=run[i];
  // Which island or lake each cell belongs to, and how big that is in cells of the equator.
  var part=new int[c.Length];var size=new List<double>{0};var q=new Queue<int>();
  for(int i=0;i<c.Length;i++){if(part[i]!=0||c[i]==4)continue;bool lake=c[i]==6;int id=size.Count;double area=0;part[i]=id;q.Enqueue(i);
   while(q.Count>0){int a=q.Dequeue(),ax=a%EarthW,ay=a/EarthW;area+=Math.Cos((.5-(ay+.5)/EarthH)*Math.PI);for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int ny=ay+dy;if(ny<0||ny>=EarthH)continue;int n=ny*EarthW+(ax+dx+EarthW)%EarthW;if(part[n]!=0||c[n]==4||(c[n]==6)!=lake)continue;part[n]=id;q.Enqueue(n);}}
   size.Add(area);}
  earthPart=part;earthPartSize=size.ToArray();return earthCells=c;}
 // Degrees north and east of a tile, and the tile that holds a place.
 public double LatitudeOf(Tile t){return 90-180*(t.y+.5)/mapHeight;}/* mapHeight, not Height: the worlds beyond the gateways lie below in the same list of tiles */
 public double LongitudeOf(Tile t){double lo=360*(t.x+.5+RowShift(t.y))/Width-180;return lo>180?lo-360:lo;}
 public Tile PlaceAt(double lat,double lon){int y=Math.Max(0,Math.Min(mapHeight-1,(int)((90-lat)/180*mapHeight)));double x=(lon+180)/360*Width-RowShift(y);int c=(int)Math.Floor(x);return tiles[y*Width+((c%Width)+Width)%Width];}
 public static double Degrees(double la,double lo,double lb,double lp){double r=Math.PI/180,d=Math.Sin(la*r)*Math.Sin(lb*r)+Math.Cos(la*r)*Math.Cos(lb*r)*Math.Cos((lo-lp)*r);return Math.Acos(Math.Max(-1,Math.Min(1,d)))/r;}
 double DegreesTo(Tile t,double lat,double lon){return Degrees(LatitudeOf(t),LongitudeOf(t),lat,lon);}
 // A tile's breadth on the ground at the equator, in degrees.
 double EarthTile{get{return Math.Sqrt(360.0/Width*180.0/mapHeight);}}
 double EarthNoise(int i,double fine,int salt){double px,py,pz;SpherePoint(i%Width,i/Width,out px,out py,out pz);return Fbm(EarthSeed+salt,px*fine+3,py*fine+3,pz*fine+3,3);}
 void BuildEarth(){
  var c=EarthCells();int W=Width,H=Height,n=W*H;var land=new double[n];var lake=new double[n];var biome=new int[n];var high=new int[n];
  var partTile=new Dictionary<int,int>();var partBest=new Dictionary<int,double>();var held=new HashSet<int>();
  double cellsWide=EarthW/(double)W*.5*1.0,cellsHigh=EarthH/(double)H*.5*1.2;
  for(int i=0;i<n;i++){
   var t=tiles[i];double cy=(t.y+.5)/H*EarthH,cx=(t.x+.5+RowShift(t.y))/W*EarthW;int y0=(int)Math.Floor(cy-cellsHigh+.5),y1=(int)Math.Ceiling(cy+cellsHigh-.5),x0=(int)Math.Floor(cx-cellsWide+.5),x1=(int)Math.Ceiling(cx+cellsWide-.5);if(y1<=y0)y1=y0+1;if(x1<=x0)x1=x0+1;
   var votes=new int[32];int all=0,l=0,k=0,h1=0,h2=0;var here=new Dictionary<int,int>();
   for(int y=y0;y<y1;y++){if(y<0||y>=EarthH)continue;for(int x=x0;x<x1;x++){int a=y*EarthW+((x%EarthW)+EarthW)%EarthW;int v=c[a];all++;if(v==4)continue;int p=earthPart[a],had;here.TryGetValue(p,out had);here[p]=had+1;if(v==6){k++;continue;}l++;votes[v%32]++;if(v>=64)h2++;else if(v>=32)h1++;}}
   if(all==0)continue;land[i]=l/(double)all;lake[i]=k/(double)all;int b=-1;for(int v=0;v<32;v++)if(votes[v]>0&&(b<0||votes[v]>votes[b]))b=v;biome[i]=b;high[i]=l==0?0:h2*20>=l*7?2:(h1+h2)*20>=l*8?1:0;
   bool isLake=k>l&&k*2>=all,isLand=!isLake&&(l+k)*2>=all;t.terrain=isLake?6:isLand?0:4;
   foreach(var p in here){double share=p.Value/(double)all,best;if(earthPartSize[p.Key]>0&&(isLand&&c[FirstOf(p.Key)]!=6||isLake&&c[FirstOf(p.Key)]==6))held.Add(p.Key);if(!partBest.TryGetValue(p.Key,out best)||share>best){partBest[p.Key]=share;partTile[p.Key]=i;}}}
  // Small islands and lakes.
  double tile=EarthW/(double)W*EarthH/(double)H;
  foreach(var p in partTile.OrderByDescending(p=>earthPartSize[p.Key]).ThenBy(p=>p.Key)){if(held.Contains(p.Key)||earthPartSize[p.Key]<tile*.3&&!(tile<4&&earthPartSize[p.Key]>=1.5))continue;var t=tiles[p.Value];bool isLake=c[FirstOf(p.Key)]==6;if(isLake&&t.terrain==0)t.terrain=6;else if(!isLake&&t.terrain==4)t.terrain=0;}
  // Straits and land bridges: from, to, and whether it is water that must pass.
  foreach(var g in EarthPassages)OpenPassage(g[0],g[1],g[2],g[3],g[4]>0,land);
  climateTemperature=new int[n];climateMoisture=new int[n];elevation=new double[n];
  for(int i=0;i<n;i++){var t=tiles[i];double lat=LatitudeOf(t),a=Math.Abs(lat);int b=t.terrain==4||t.terrain==6?-1:biome[i]<0?NearBiome(biome,i):biome[i];
   int warm=(int)(8*Math.Pow(Math.Cos(lat*Math.PI/180),1.3));climateTemperature[i]=b==15?0:b==8?Math.Min(1,warm):b==13?Math.Min(2,Math.Max(1,warm)):Math.Max(b<0?0:3,Math.Min(7,warm));climateMoisture[i]=b<0?4:b==3||b==10?0:b==20?1:b==0||b==16?3:b==11||b==9?7:b==1?5:4;
   if(b<0){if(t.terrain==4){double edge=(EarthNoise(i,7,1)-.5)*26;/* the pack ice has a ragged edge, and lies farther south off Canada and Greenland than off Norway */double lo=LongitudeOf(t);if(lat+edge>(lo>-20&&lo<60?81:lo<-20&&lo>-130?75:77)||lat<-69+edge*.35)t.terrain=14;}elevation[i]=0;continue;}
   int ground=EarthGround(i,b,a);int tall=high[i];
   if(tall==2&&b!=15)t.terrain=Lattice(EarthSeed+7,t.x,t.y,3)<.74?5:2;/* a range has passes */
   else if(tall>=1&&b!=15)t.terrain=Lattice(EarthSeed+11,t.x,t.y,3)<.6?2:ground;else t.terrain=ground;
   elevation[i]=.3+tall*.3;}
  foreach(var v in EarthVolcanoes){var t=PlaceAt(v[0],v[1]);if(!IsWater(t.terrain)&&t.terrain!=15)t.terrain=17;}
  EarthRivers();EarthShores();OceanTiles(true);}
 static Dictionary<int,int> earthFirst;static int FirstOf(int part){if(earthFirst==null){earthFirst=new Dictionary<int,int>();for(int i=0;i<earthPart.Length;i++)if(earthPart[i]>0&&!earthFirst.ContainsKey(earthPart[i]))earthFirst[earthPart[i]]=i;}return earthFirst[part];}
 int NearBiome(int[] biome,int i){foreach(int j in SphereNeighbours(i))if(biome[j]>=0)return biome[j];double a=Math.Abs(LatitudeOf(tiles[i]));return a>66?8:a>56?13:a>35?1:16;}
 // No belt is one thing from end to end: clearings in the forest, woods on the plains, stony ground in the desert.
 int EarthGround(int i,int b,double a){double f=EarthNoise(i,17,5);switch(b){
  case 1:return f>.545?0:1;case 13:return f>.66?9:1<0?0:13;case 0:return f>.63?1:0;case 11:return f>.68?16:11;case 3:return f>.66?10:3;case 20:return f>.64?0:20;case 16:return f>.66?0:f<.31?20:16;default:return b;}}
 // The way from one place to the other that needs the fewest tiles changed, near the straight line; those tiles are changed.
 void OpenPassage(double la,double lo,double lb,double lp,bool water,double[] land){
  var s=PlaceAt(la,lo);var e=PlaceAt(lb,lp);double reach=Degrees(la,lo,lb,lp)*.8+EarthTile*2;int from=s.y*Width+s.x,to=e.y*Width+e.x;if(from==to)return;
  var best=new Dictionary<int,int>{{from,0}};var came=new Dictionary<int,int>();var open=new SortedSet<long>{from};
  while(open.Count>0){long top=open.Min;open.Remove(top);int cost=(int)(top>>32),i=(int)(top&0xFFFFFFFF);if(best[i]!=cost)continue;if(i==to)break;
   foreach(int j in PassageSteps(i)){var t=tiles[j];if(DegreesTo(t,(la+lb)/2,MidLon(lo,lp))>reach)continue;bool fits=(t.terrain==4)==water&&t.terrain!=6;int step=fits?1:20+(int)(60*(water?land[j]:1-land[j]));int total=cost+step,had;if(best.TryGetValue(j,out had)&&had<=total)continue;best[j]=total;came[j]=i;open.Add(((long)total<<32)|(uint)j);}}
  if(!came.ContainsKey(to))return;for(int i=to;;i=came[i]){tiles[i].terrain=water?4:0;if(i==from)break;}}
 static double MidLon(double a,double b){if(Math.Abs(a-b)<=180)return (a+b)/2;double m=(a+b)/2+180;return m>180?m-360:m;}
 IEnumerable<int> PassageSteps(int i){if(!hexGrid)return SphereNeighbours(i);var l=new List<int>(6);for(int k=0;k<6;k++){var n=Step(i%Width,i/Width,HexDi[k],HexDj[k]);if(n!=null)l.Add(n.y*Width+n.x);}return l;}
 void EarthRivers(){
  var b=Convert.FromBase64String(EarthData.Rivers);double tile=EarthTile;int most=tile<1?5:tile<1.6?4:tile<2.2?3:tile<3.5?2:1;int at=0;Func<int> next=()=>{int v=b[at]|b[at+1]<<8;at+=2;return v;};
  while(at+3<b.Length){int rank=next(),count=next();double px=0,py=0;var course=new List<Tile>();for(int k=0;k<count;k++){double x=next()/4.0-180,y=90-next()/4.0;if(k>0&&Math.Abs(x-px)<180){int steps=(int)Math.Max(1,Math.Ceiling(Math.Max(Math.Abs(x-px),Math.Abs(y-py))/(tile*.25)));for(int s=0;s<=steps;s++){var t=PlaceAt(py+(y-py)*s/steps,px+(x-px)*s/steps);if(course.Count==0||course[course.Count-1]!=t)course.Add(t);}}px=x;py=y;}
   if(rank>most||course.Count<2)continue;foreach(var t in course)if(t.terrain!=4&&t.terrain!=6&&t.terrain!=14&&t.terrain!=15&&t.terrain!=17)t.terrain=7;}
  // A river is one tile wide: a tile whose river neighbours already touch one another in one unbroken arc is not needed.
  if(hexGrid)for(int pass=0;pass<3;pass++)foreach(var t in tiles){if(t.terrain!=7)continue;int wet=0,arcs=0;var ring=new bool[6];for(int k=0;k<6;k++){var n=Step(t.x,t.y,HexDi[k],HexDj[k]);ring[k]=n!=null&&(n.terrain==7||IsWater(n.terrain));if(ring[k])wet++;}for(int k=0;k<6;k++)if(ring[k]&&!ring[(k+1)%6])arcs++;if(wet==6||arcs==1&&wet>=2){int i=t.y*Width+t.x;t.terrain=climateMoisture[i]<=0?3:climateMoisture[i]==1?20:climateTemperature[i]<=2?13:climateMoisture[i]==7?11:0;}}}
 // Coral in warm shallows where it grows, mangrove on hot wet coasts, rock where high or ice-scraped land meets the open ocean.
 void EarthShores(){
  int n=tiles.Length;var was=new int[n];for(int i=0;i<n;i++)was[i]=tiles[i].terrain;var ocean=OceanTiles(false);
  for(int i=0;i<n;i++){var t=tiles[i];double lat=LatitudeOf(t),a=Math.Abs(lat),roll=Lattice(EarthSeed+13,t.x,t.y,1);int open=0;bool shore=false,tall=false;
   foreach(int j in SphereNeighbours(i)){int w=was[j];if(ocean[j]&&w==4)open++;if(!IsWater(w)&&w!=14)shore=true;if(w==2||w==5||w==17)tall=true;}
   if(t.terrain==4){if(shore&&a<27&&roll<.5&&EarthCoral.Any(q=>DegreesTo(t,q[0],q[1])<q[2]))t.terrain=12;continue;}
   if(IsWater(t.terrain)||t.terrain==14||t.terrain==15||t.terrain==7||t.terrain==17||open==0)continue;
   if(a<26&&(was[i]==11||was[i]==9)&&roll<.4)t.terrain=19;else if(t.terrain!=2&&t.terrain!=5&&t.terrain!=9&&t.terrain!=3&&t.terrain!=11&&open>=2&&(tall&&roll<.5||a>57&&roll<.3))t.terrain=18;}}
}
}
