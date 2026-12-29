using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// What stands where on the Earth map (EarthWorld.cs): straits, volcanoes, reefs, the valleys where a people can begin, the regions of
// each resource and the sites of the old world. Latitude first, then longitude, in degrees; a third figure is a radius in degrees.
public partial class World {
 // from (lat, lon), to (lat, lon), 1 water or 0 land.
 static readonly double[][] EarthPassages={
  new double[]{36,-9.5,36.2,-1.5,1},new double[]{34.5,24.5,43,33.5,1},new double[]{57.5,4,56.8,18.5,1},new double[]{12,48,18,39.5,1},new double[]{23,61,27.3,51,1},new double[]{49.5,-4,53.5,3.5,1},new double[]{7,95,4,106,1},new double[]{61,-62,58,-84,1},new double[]{66.5,-169,60,-174,1},new double[]{34,128.5,39,133,1},new double[]{43.5,8,37.5,19.5,1},
  new double[]{15.5,-90.5,5.5,-75,0.0},new double[]{29.5,31,31,36,0.0},new double[]{17,99,3.5,102.5,0.0}};
 static readonly double[][] EarthVolcanoes={new double[]{64.4,-19.0},new double[]{37.8,15.0},new double[]{40.8,14.4},new double[]{19.5,-155.5},new double[]{35.4,138.7},new double[]{-7.6,110.4},new double[]{-8.2,114.2},new double[]{-3.1,37.3},new double[]{-1.5,29.3},new double[]{13.6,40.7},new double[]{-0.7,-78.4},new double[]{-16.0,-70.5},new double[]{-39.4,-71.9},new double[]{19.0,-98.6},new double[]{14.4,-90.9},new double[]{12.0,-86.2},new double[]{46.2,-122.2},new double[]{44.5,-110.5},new double[]{58.3,-155.0},new double[]{56.0,160.6},new double[]{54.0,159.0},new double[]{-38.8,176.2},new double[]{13.3,123.7},new double[]{2.6,98.8},new double[]{-5.0,152.0},new double[]{39.7,44.3},new double[]{4.2,9.2},new double[]{42.0,128.1},new double[]{-6.3,155.2}};
 static readonly double[][] EarthCoral={new double[]{-17,147.5,9.0},new double[]{22,-80,9},new double[]{18,-87,5},new double[]{14,-62,6},new double[]{22,38,9},new double[]{4,73,7},new double[]{0,124,14},new double[]{11,121,9},new double[]{-8,150,11},new double[]{-17,178,9},new double[]{-17,-149,9},new double[]{21,-157,4},new double[]{-10,46,9},new double[]{-20,57,6},new double[]{8,155,14},new double[]{26,127,4},new double[]{10,99,5},new double[]{-12,97,4},new double[]{-20,117,6}};
 // Where people can live well from the first year.
 static readonly double[][] EarthCradles={new double[]{38.5,-89.5},new double[]{42.5,-84},new double[]{38.5,-78},new double[]{37.5,-121},new double[]{19.6,-99.5},new double[]{15,-90},new double[]{5,-74},new double[]{-12,-75.5},new double[]{-22.5,-48},new double[]{-34,-60},new double[]{-34.5,-71.2},new double[]{48.5,2.5},new double[]{38.5,-5.5},new double[]{45.2,10},new double[]{46.8,20},new double[]{49.5,32},new double[]{53.5,47},new double[]{52.2,-1.3},new double[]{30.3,31},new double[]{33.8,-6.3},new double[]{12.8,-5},new double[]{8.5,7.5},new double[]{10,38},new double[]{-0.8,35.5},new double[]{-18.3,30.5},new double[]{-28,28},new double[]{39.5,33},new double[]{33.5,44},new double[]{36.3,52.5},new double[]{30.8,72.8},new double[]{26.3,82},new double[]{17.5,77},new double[]{24.3,89},new double[]{40.7,71},new double[]{35.2,115},new double[]{30.6,116.5},new double[]{30.3,105},new double[]{23.6,113},new double[]{44.6,125.5},new double[]{36.6,127.6},new double[]{35.4,137},new double[]{15.5,102.5},new double[]{-7.2,110.5},new double[]{15.5,120.8},new double[]{-34.6,146},new double[]{-26.8,151.8},new double[]{-37.8,175.8},new double[]{-12.5,-39.5},new double[]{53,20},new double[]{33,-86}};
 // The first units stand east and south of the Settler, on land that is there: no start may change a coast.
 bool EarthRoom(Tile t){foreach(var d in new[]{new[]{-1,0},new[]{0,0},new[]{1,0},new[]{2,0},new[]{0,1}}){var n=Step(t.x,t.y,d[0],d[1]);if(n==null||Barren(n.terrain))return false;}return true;}
 // One people to a valley. The player's is drawn from the seed, one neighbour lives within reach of it where there is a valley, and the
 // rest are spread over the world.
 bool ChooseEarthStarts(int[] sx,int[] sy){
  var r=new System.Random(unchecked(seed*48271+977));int gap=Math.Max(5,Width/18),reach=Math.Max(2,(int)Math.Ceiling(3.5/EarthTile));var mass=new Dictionary<int,int>();foreach(var m in Landmasses())foreach(int i in m)mass[i]=m.Count;
  var sites=new List<Tile>();foreach(var c in EarthCradles.OrderBy(c=>r.Next())){var at=PlaceAt(c[0],c[1]);Tile best=null;int score=0;for(int dj=-reach*2;dj<=reach*2;dj++)for(int di=-reach;di<=reach;di++){var t=Step(at.x,at.y,di,dj);if(t==null)continue;int i=t.y*Width+t.x,size;if(!mass.TryGetValue(i,out size)||size<8||t.terrain==7||t.terrain==9||t.terrain==3||t.terrain==10||!EarthRoom(t)||DegreesTo(t,c[0],c[1])>Math.Max(3.5,EarthTile*1.6))continue;int s=SiteScore(i)*2-Distance(t.x,t.y,at.x,at.y);if(s>score){score=s;best=t;}}if(best!=null&&!sites.Contains(best))sites.Add(best);}
  if(sites.Count<sx.Length)return false;var picked=new List<Tile>{sites[0]};
  for(int k=1;k<sx.Length;k++){Func<Tile,int> room=t=>picked.Min(p=>Distance(p.x,p.y,t.x,t.y));var open=sites.Where(t=>!picked.Contains(t)&&room(t)>=gap).ToList();if(open.Count==0)open=sites.Where(t=>!picked.Contains(t)).OrderByDescending(room).Take(1).ToList();
   Tile next=k==1?open.OrderBy(room).First():open.OrderByDescending(room).ThenBy(t=>t.y*Width+t.x).Skip(r.Next(Math.Min(3,open.Count))).First();picked.Add(next);}
  for(int k=0;k<sx.Length;k++){sx[k]=picked[k].x;sy[k]=picked[k].y;}return true;}
 // Resource number, then regions. Living things: where they are at home or widely kept today. Minerals: the great known fields.
 static readonly string EarthRegions=@"
wheat 47 35 9;50 3 6;39 -98 8;50 -105 7;30 73 5;35 114 6;-34 -62 5;-33 147 5;-32 117 3;38 35 5;34 43 4;30 31 2
rice 27 85 6;22 90 5;28 115 8;15 102 7;-7 110 5;36 138 3;15 121 5;11 106 4;17 81 4;35 -91 2;10 -5 5;-19 47 3;36 127 2
maize 41 -92 7;20 -99 5;-24 -52 6;-34 -62 4;45 125 5;36 115 5;46 20 5;-27 27 4;8 5 5;-13 30 6
barley 52 12 6;55 40 8;52 -108 7;34 40 5;10 39 4;56 -3 3;38 -4 4;30 90 4;-34 140 5
sorghum 12 5 12;13 30 7;18 77 6;36 -98 4;9 38 5;-23 146 5
potatoes -13 -73 6;53 25 8;53 -7 3;44 -115 4;27 87 5;40 110 6;52 6 5;46 -67 2
oats 60 25 6;55 45 9;55 -4 4;53 -105 7;45 -92 4
rye 53 20 6;55 35 8;60 15 5;51 -105 5
bananas 0 -78 5;14 -87 4;12 77 5;1 32 5;8 124 4;-7 110 4;5 8 5;-20 -44 4;-17 145 2
citrus 28 -82 3;36 -119 3;39 -1 3;-22 -48 4;38 15 3;25 112 6;32 35 2;30 31 2;-33 25 3
dates 30 31 3;25 46 7;31 47 4;33 6 6;29 54 5;27 14 7;20 58 3;26 68 3
mangoes 23 82 8;15 105 6;12 122 4;-15 -44 5;20 -103 4;12 -3 5;-15 131 4
cocoa 6 -5 4;6 7 4;4 11 4;0 -78 4;-14 -40 3;-2 120 4;-3 -53 5
coconuts 8 77 4;10 123 6;-3 118 12;7 80 3;-17 178 6;14 -61 5;-15 -39 3;-5 39 3;0 110 9;18 -76 4
sugar_cane -21 -49 6;22 -80 4;27 80 6;17 101 4;23 109 5;-29 31 2;-21 148 3;19 -97 3;30 -91 2;27 31 2
tea 26 92 4;10 77 3;7 81 2;27 118 6;-1 36 3;35 138 2;24 101 5;41 41 2;-7 107 2;22 105 3
coffee 8 38 4;-20 -45 5;4 -75 4;13 108 4;15 -90 4;1 32 3;-3 104 4;15 44 2;13 76 2
grapes 45 3 5;42 13 5;40 -4 5;38 -122 3;-33 -69 3;-34 19 2;-35 139 4;41 45 3;38 28 3;47 8 3
saffron 35 58 4;34 75 2;39 -3 2;39 22 2
sage 42 18 5;38 -118 4;37 30 4
truffles 45 2 3;44 9 3;42 -1 2;44 -123 2;45 15 3
goats 33 70 7;12 5 10;38 40 6;5 42 7;46 105 7;-20 17 5;25 75 6;34 0 6;27 -103 4;20 45 5
llamas -15 -71 7;-22 -67 5;-3 -79 3
bison 45 -104 8;60 -113 4;53 23 2;38 -98 5
deer 58 -5 4;45 -80 9;62 15 8;60 100 14;50 12 7;45 -115 6;-45 169 3;52 130 8;22 80 7;65 -135 8
wild_game 5 20 10;-3 33 6;-5 -62 12;55 90 16;60 -100 14;50 -120 6;-19 24 6;-20 133 8;-2 113 7;47 25 5;20 100 6
hides -35 -62 6;47 105 8;-28 145 7;40 -103 7;9 40 6;13 0 9;-20 25 7
sheep -33 146 7;-44 170 3;53 -3 3;33 -5 5;38 38 6;47 100 8;-46 -69 6;-31 23 5;40 -4 4;35 60 6;43 80 7;42 -109 5
cattle -34 -60 5;35 -98 7;-17 -52 7;-22 145 6;25 78 8;47 1 4;9 38 5;13 5 9;53 -8 3;-22 29 5;8 -69 4;50 -108 5
pigs 32 113 9;52 10 5;42 -92 5;-27 -52 3;40 -4 3;17 104 5;-8 148 5;47 20 4
horses 47 105 9;48 62 10;42 -108 7;-37 -63 6;45 -1 4;24 45 4;48 35 6;33 -100 4;38 60 5
camels 23 5 14;22 45 8;42 105 7;8 46 5;27 71 3;-25 133 8;40 62 6;15 30 6
spices -4 128 6;10 76 3;7 81 2;0 102 5;-19 48 3;-6 39 2;20 74 4;17 -88 4;13 109 3
timber 62 20 7;60 90 25;52 -122 6;55 -95 22;46 -71 6;47 -123 4;-40 -73 3;50 130 9;48 15 5;60 45 9;34 -85 4
hardwood -4 -60 13;0 20 9;1 114 6;20 97 5;38 -84 5;6 -4 4;48 17 5;-6 145 5
bamboo 28 110 7;25 93 4;35 137 3;20 101 6;10 77 3;15 121 4;6 38 3
rubber 8 99 4;0 102 4;12 107 3;-4 -62 7;5 -7 3;1 114 4;10 76 2;20 101 3
aromatic_resin 16 51 4;10 48 4;18 45 4;13 38 3;-22 47 3
ebony 3 11 5;-19 48 3;7 81 2;12 77 3;6 -3 3
papyrus 30 31 2;8 31 4;-1 32 3;-19 23 3;0 18 5
tobacco 36 -79 4;22 -83 3;-18 31 3;25 103 4;-29 -52 3;41 24 3;17 78 3;-13 34 3
quinine -8 -76 5;1 -77 4;-7 107 2;-3 29 3
medicinal_herbs 30 103 7;28 85 5;45 8 4;-6 -65 8;37 -81 4;10 77 3;-4 37 4;35 45 4
stone 30 31 3;38 23 3;52 -2 3;-13 -72 3;40 -76 4;15 76 5;42 13 3;34 112 5;-30 25 6;46 5 4;20 -99 3;61 27 5;-26 134 8;35 53 6
clay 34 44 4;30 31 2;51 5 4;25 87 5;34 113 5;40 -91 5;-3 -58 6;47 20 4;10 106 3
gypsum 37 -3 3;34 53 5;36 -99 4;33 -107 3;36 5 4;30 47 4
sand 25 10 14;22 50 7;40 85 6;43 104 6;-24 124 8;-25 15 3;33 -114 4;40 60 5
gravel 62 -120 9;65 80 12;47 -100 6;53 0 4;47 9 4;-45 170 3
granite 61 25 6;55 -75 12;13 77 5;48 -3 2;-20 30 5;44 -71 3;25 118 4;57 -4 2;-10 -38 5;36 128 2
slate 53 -4 2;42 -7 2;51 7 2;43 -73 2;27 88 3
copper -22 -68 5;-14 -73 4;40 -112 4;33 -110 3;-12 27 4;50 58 5;51 20 3;69 89 4;35 33 2;-4 137 2;47 74 4;30 104 5;-30 137 4;46 -88 3;37 -7 2;43 105 3;40 39 3
tin 50 -5 2;25 103 3;4 102 3;-2 106 3;-18 -66 3;50 13 2;-42 146 2;10 9 3;60 150 6;-6 -62 5
lead -21 140 4;37 -91 3;26 105 5;-10 -76 3;37 -4 2;50 -116 3;54 -8 2;24 74 3;54 103 6
zinc 68 -163 3;-17 139 4;26 104 5;-10 -76 3;24 74 3;54 -8 2;46 -81 3;32 55 4
iron -22 118 4;-20 -44 3;-6 -50 3;47 -92 3;51 37 3;48 33 2;67 20 3;41 123 3;22 86 3;-28 23 3;49 6 3;43 -3 2;39 112 5;55 60 6;53 -67 4;53 -2 3;42 11 2;8 -62 3;8 -11 3;40 38 4;12 37 4;33 73 4;36 137 4
nickel 69 88 4;46 -81 3;-21 165 3;-3 121 3;-31 121 3;20 -76 3;55 -98 4;8 126 2
aluminium_ore -13 142 3;11 -12 4;18 -77 2;-2 -56 4;20 84 3;6 -56 3;-33 116 2;43 6 2;25 107 4
silver 23 -102 4;-19 -66 3;-10 -77 3;39 -119 3;51 13 2;37 -3 2;51 21 2;-30 142 4;60 150 7
platinum -25 28 3;69 88 4;59 60 4;-19 30 2;46 -110 2
gold -26 27 3;-31 121 4;38 -120 3;64 -140 4;58 108 7;6 -2 3;42 63 3;-7 -56 6;-4 137 2;-37 144 3;7 -74 3;13 -11 4;49 -80 4;15 77 2;37 119 4;18 -70 2;-8 -78 3;22 34 4
titanium -32 116 3;-29 32 2;9 77 2;-25 47 2;50 -63 4;48 34 3;28 -82 2;60 6 2
lithium -21 -67 4;-24 -67 3;-34 116 2;39 -117 2;32 83 6;-20 30 3
cobalt -11 26 4;69 88 4;-21 165 3;47 -83 3;33 -6 3
tungsten 25 115 5;43 43 3;21 105 3;40 -8 2;50 80 5;47 14 2;38 128 2
rare_earth_ore 42 110 4;35 -115 3;-28 122 4;25 115 4;-22 -47 3;61 -46 4;67 33 4
coal 39 112 6;38 -81 4;44 -106 4;51 7 3;50 19 3;53 -1 3;48 38 3;55 87 6;-23 148 4;-26 29 3;23 85 4;52 75 4;2 104 4;62 130 9;7 -74 4;50 -113 4;67 64 4;-33 151 2
oil 26 49 5;31 48 4;34 44 3;32 -102 4;28 -96 3;61 74 7;53 52 5;40 50 3;9 -64 4;5 6 3;29 19 4;32 6 4;57 -112 4;70 -149 4;46 125 3;0 101 3;46 53 4;-1 -76 4;36 -119 2;48 -103 3;19 -92 3;44 26 2
natural_gas 66 76 6;38 61 4;27 51 4;33 3 4;41 -77 3;53 6 3;28 54 4;-28 140 4;71 70 5;38 107 5;31 -94 4;-20 -64 4;49 35 3
uranium 58 -104 4;45 67 5;-30 137 4;18 8 3;-22 15 3;38 -109 4;50 118 5;-13 132 3;50 13 2;-27 27 3
salt 40 -113 3;23 -4 6;48 13 3;50 20 2;-21 -68 3;24 71 3;34 52 4;14 40 2;38 34 3;37 95 5;53 -2 2;-32 137 5;43 -80 3
saltpetre -22 -69.5 4;26 84 5;28 72 4;30 31 3;37 60 4
sulphur 37 14 2;-8 114 3;30 -93 3;36 138 2;34 44 4;38 60 4;-18 -68 3;44 -110 3;37 15 2
mercury 39 -5 2;46 14 2;37 -121 2;27 109 4;-13 -75 2;43 12 2
diamonds -28 24 4;-22 25 3;63 114 6;-7 21 4;64 -110 4;-16 128 3;16 78 3;-8 20 4;8 -11 3;-18 -44 3
emeralds 5 -74 3;-13 28 2;-20 -43 3;35 71 2;24 34 3;57 61 2
rubies 23 96 3;13 102 3;-13 39 3;36 72 2;7 80 2;0 38 3
fish 46 -52 7;58 -4 7;65 -10 9;69 15 8;-10 -79 7;40 145 9;56 -160 10;30 124 6;20 -18 6;-33 17 5;57 5 6;44 -66 5;-43 -62 7;0 -78 6;10 78 6;60 150 9;42 33 5
whales 60 -30 14;-55 -40 20;-60 60 40;-60 150 40;21 -157 6;58 -150 10;-36 20 6;65 -170 9;-25 -110 14;37 -28 7;75 0 14
pearls 26 51 4;9 79 3;-18 122 5;12 -65 4;-8 133 6;21 109 3;8 -79 3;-23 -135 6;11 120 5
crabs 56 -168 9;58 -152 5;38 -76 2;60 150 8;47 -124 4;70 32 5;46 -60 4;53 1 3;43 143 4
kelp 36 -122 5;58 -7 5;-43 147 3;52 -129 6;-52 -72 5;43 145 5;60 5 5;-33 17 3;37 126 4
oysters 48 -3 3;38 -76 2;44 0 3;35 135 4;29 -89 3;52 1 3;-33 151 2;23 113 3;47 -123 2;41 29 3;42 -71 2
seals 72 -80 16;75 60 20;-62 -55 20;-65 90 60;-65 -150 60;70 20 8;50 -55 6;57 -170 6;-24 14 4;80 0 20;45 52 4
tuna 0 -150 30;0 60 20;35 18 7;0 150 25;38 -65 6;0 -25 16;36 142 6;15 -100 9;-30 100 15
sponges 37 25 5;24 -77 5;35 11 4;28 -83 3;21 -80 4
clams 42 -71 3;33 126 5;45 13 2;47 -124 3;-41 173 3;37 122 3;12 99 5;40 -74 2;53 5 4
ambergris 4 73 6;18 60 6;-22 48 6;24 -76 5;-10 100 10;13 48 5
offshore_oil 58 2 5;28 -91 4;26 52 4;4 5 4;-23 -41 3;40 51 3;-7 11 4;10 107 3;72 45 6;5 113 4;70 -145 5;19 71 3;-38 148 3;47 -48 3";
 class EarthField{public int res;public double lat,lon,far;}
 static List<EarthField> earthFields;
 static List<EarthField> EarthFields(){
  if(earthFields!=null)return earthFields;var l=new List<EarthField>();var inv=System.Globalization.CultureInfo.InvariantCulture;
  foreach(var line in EarthRegions.Split('\n')){var s=line.Trim();if(s=="")continue;int k=s.IndexOf(' ');string id=s.Substring(0,k);int res=0;for(int i=1;i<ResourceRegistry.Count;i++)if(ResourceRegistry.Of(i)!=null&&ResourceRegistry.Of(i).id==id)res=i;if(res==0)throw new Exception("No resource "+id);
   foreach(var p in s.Substring(k+1).Split(';')){var q=p.Split(' ');l.Add(new EarthField{res=res,lat=double.Parse(q[0],inv),lon=double.Parse(q[1],inv),far=double.Parse(q[2],inv)});}}
  return earthFields=l;}
 public static IEnumerable<int> EarthResources(){return EarthFields().Select(f=>f.res).Distinct();}
 // Is this resource at home here? The edge of a region is given a tile's width, because a small map's tile is wider than many regions.
 public bool EarthHas(int res,Tile t){double la=LatitudeOf(t),lo=LongitudeOf(t),slack=EarthTile*.8;return EarthFields().Any(f=>f.res==res&&Degrees(la,lo,f.lat,f.lon)<=f.far+slack);}
 static readonly int[] EarthOre={0,2,3,10,11,13,16,17,20,1,8},EarthGraze={0,16,20,2,3},EarthField0={0,20,16,7,2},EarthHot={11,16,19,2};
 bool EarthLegal(int res,Tile t){
  if(t.resource!=0||t.gateLink>0||t.realm!=0||t.ruin)return false;var d=ResourceRegistry.Of(res);bool sea=IsSeaResource(res)||d.place==ResourceRegistry.Place.Sea;if(sea)return (t.terrain==4||t.terrain==12)&&BesideLand(t);
  if(IsWater(t.terrain)||Barren(t.terrain)||IsImpassable(t.terrain))return false;if(d.need==ResourceRegistry.Need.FreshWater&&!BesideFreshWater(t)&&EarthTile<2)return false;if(d.need==ResourceRegistry.Need.Coast&&!BesideSea(t))return false;
  if(d.develop==ResourceRegistry.Develop.Mine)return Array.IndexOf(EarthOre,t.terrain)>=0||Array.IndexOf(d.terrains,t.terrain)>=0;
  if(d.terrains!=null&&d.terrains.Length>0)return Array.IndexOf(d.terrains,t.terrain)>=0;
  return Array.IndexOf(res==1?EarthField0:res==5?EarthHot:EarthGraze,t.terrain)>=0;}
 public void PlaceEarthResources(int[] sx,int[] sy,int civs){
  foreach(var t in tiles)if(t.realm==0)t.resource=0;var r=new System.Random(unchecked(seed*7919+0xEA27));var fields=EarthFields();double tile=EarthTile;
  var land=tiles.Where(t=>t.realm==0&&!IsWater(t.terrain)&&!Barren(t.terrain)).ToList();var coast=tiles.Where(t=>t.realm==0&&(t.terrain==4||t.terrain==12)&&BesideLand(t)).ToList();int budget=(int)(.19*(land.Count+coast.Count)),placed=0;
  Func<Tile,int,bool> crowd=(t,res)=>{for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&n!=t&&n.resource==res)return true;}return false;};
  // First every great field at its own place, as far as a map of this size has room; then the rest of each region, thinly.
  int room=budget*6/10;foreach(var f in fields.OrderBy(f=>r.Next())){if(placed>=room)break;Tile best=null;double near=f.far+tile*.8;int reach=Math.Max(1,(int)Math.Ceiling(Math.Min(f.far,3)/tile));var at=PlaceAt(f.lat,f.lon);
   for(int dj=-reach*2;dj<=reach*2;dj++)for(int di=-reach;di<=reach;di++){var t=Step(at.x,at.y,di,dj);if(t==null||t.realm!=0||!EarthLegal(f.res,t)||crowd(t,f.res))continue;double d=DegreesTo(t,f.lat,f.lon)+r.NextDouble()*.4*f.far;if(DegreesTo(t,f.lat,f.lon)<=f.far+tile*.8&&(best==null||d<near)){near=d;best=t;}}
   if(best!=null){best.resource=f.res;placed++;}}
  foreach(var t in land.Concat(coast).OrderBy(t=>r.Next())){if(placed>=budget)break;if(t.resource!=0)continue;double la=LatitudeOf(t),lo=LongitudeOf(t);
   var fit=fields.Where(f=>Math.Abs(f.lat-la)<=f.far+tile&&Degrees(la,lo,f.lat,f.lon)<=f.far+tile*.5).Select(f=>f.res).Distinct().Where(q=>EarthLegal(q,t)&&!crowd(t,q)).ToList();if(fit.Count==0)continue;
   int total=fit.Sum(EarthWeight),roll=r.Next(total);foreach(int q in fit){roll-=EarthWeight(q);if(roll<0){t.resource=q;placed++;break;}}}
  // Each people finds two foods of its own country beside its first town; stone, copper and iron near by are seen to by PlaceStartMetals.
  for(int k=0;k<civs;k++){var near=TilesAround(sx[k],sy[k],2).Where(t=>t.realm==0&&(t.x!=sx[k]||t.y!=sy[k])).OrderBy(t=>r.Next()).ToList();int foods=near.Count(t=>t.resource>0&&ResourceRegistry.Of(t.resource).food>0);
   foreach(var t in near){if(foods>=2)break;if(t.resource!=0)continue;var fit=EarthResources().Where(q=>ResourceRegistry.Of(q).food>0&&EarthHas(q,t)&&EarthLegal(q,t)&&!crowd(t,q)).ToList();if(fit.Count==0)continue;t.resource=fit[r.Next(fit.Count)];foods++;}}}
 static int EarthWeight(int res){var d=ResourceRegistry.Of(res);return Math.Max(d.food>0?4:2,d.weight);}
 // ---------- the old world's places ----------
 // Kind, latitude, longitude and the name the old people gave it. The first in the list have the first claim to a place on a small map.
 // 1 city, 2 what fell from the sky, 3 city now under sand, 4 power station, 5 sky elevator (never built in our time: on the equator, where
 // one would stand), 6 sealed vault, 7 garden, 8 city now under the sea, 9 great mine, 10 glassed ground.
 static readonly string EarthSitesText=@"1 51.5 -0.1 London;1 40.7 -74.5 New York;1 48.9 2.3 Paris;1 35.7 139.6 Tokyo;3 30.0 31.2 Cairo;8 25.8 -80.2 Miami;1 55.8 37.6 Moscow;1 -23.5 -46.6 São Paulo;4 51.4 30.1 Chernobyl;6 78.2 15.6 Svalbard;9 40.5 -112.2 Bingham Canyon;3 25.2 55.3 Dubai;1 28.6 77.2 Delhi;1 39.9 116.4 Beijing;8 -6.2 106.8 Jakarta;1 -33.9 150.9 Sydney;5 -0.2 -78.5 Quito;1 41.9 -87.8 Chicago;1 19.4 -99.1 Mexico City;1 -26.2 28.0 Johannesburg;2 45.9 63.3 Baikonur;10 37.1 -116.0 Yucca Flat;7 50.4 -4.7 Eden;8 45.4 12.3 Venice;1 41.0 29.0 Istanbul;1 34.1 -118.2 Los Angeles;8 31.2 121.6 Shanghai;9 -22.3 -68.9 Chuquicamata;10 50.1 78.8 Semipalatinsk;4 37.4 141.0 Fukushima;1 -34.6 -58.6 Buenos Aires;1 6.5 3.4 Lagos;3 24.7 46.7 Riyadh;1 52.5 13.4 Berlin;1 40.4 -3.7 Madrid;1 41.9 12.5 Rome;1 13.8 100.5 Bangkok;5 -1.3 36.8 Nairobi;9 -30.8 121.5 Kalgoorlie;2 28.5 -80.8 Canaveral;6 38.7 -104.8 Cheyenne Mountain;8 30.0 -90.1 New Orleans;1 19.1 73.0 Mumbai;1 37.5 127.0 Seoul;1 -22.8 -43.3 Rio de Janeiro;3 29.3 47.8 Kuwait;9 62.5 114.0 Mirny;1 43.7 -79.5 Toronto;1 30.6 114.3 Wuhan;1 33.3 44.4 Baghdad;1 35.7 51.4 Tehran;1 -12.0 -76.9 Lima;1 59.9 30.4 Saint Petersburg;1 4.7 -74.1 Bogotá;2 -33.6 122.3 Esperance;1 47.6 -122.2 Seattle;1 33.7 -84.4 Atlanta;1 32.8 -96.8 Dallas;4 -23.0 -44.5 Angra;4 33.4 -112.9 Palo Verde;4 47.5 34.6 Zaporizhzhia;4 -33.7 18.5 Koeberg;4 40.2 -76.7 Three Mile Island;7 32.6 -110.9 Biosphere;6 61.2 21.5 Onkalo;9 -28.7 24.8 Kimberley;9 -4.1 137.1 Grasberg;10 41.5 88.5 Lop Nor;10 -30.2 131.6 Maralinga;10 33.7 -106.5 Trinity;2 5.2 -52.8 Kourou;5 0.5 101.5 Pekanbaru;8 52.4 4.9 Amsterdam;8 22.6 88.4 Calcutta;8 10.4 107.0 Saigon;8 6.4 2.4 Cotonou;
1 45.5 -73.6 Montreal;1 49.3 -123.0 Vancouver;1 51.0 -114.1 Calgary;1 39.7 -105.0 Denver;1 37.7 -122.2 San Francisco;1 29.8 -95.4 Houston;1 42.4 -71.2 Boston;1 38.9 -77.0 Washington;1 44.9 -93.3 Minneapolis;1 61.2 -149.9 Anchorage;1 20.7 -103.3 Guadalajara;1 25.7 -100.3 Monterrey;1 23.1 -82.4 Havana;1 14.6 -90.5 Guatemala;1 10.5 -66.9 Caracas;1 -3.1 -60.0 Manaus;1 -8.1 -35.0 Recife;1 -15.8 -47.9 Brasília;1 -33.4 -70.7 Santiago;1 -16.5 -68.1 La Paz;1 -30.0 -51.2 Porto Alegre;1 -31.4 -64.2 Córdoba;1 53.4 -2.2 Manchester;1 53.3 -6.3 Dublin;1 38.7 -9.1 Lisbon;1 45.8 4.8 Lyon;1 48.1 11.6 Munich;1 48.2 16.4 Vienna;1 52.2 21.0 Warsaw;1 50.5 30.5 Kiev;1 44.4 26.1 Bucharest;1 47.5 19.0 Budapest;1 38.0 23.7 Athens;1 59.3 18.0 Stockholm;1 59.9 10.7 Oslo;1 60.2 24.9 Helsinki;1 55.8 49.1 Kazan;1 56.8 60.6 Yekaterinburg;1 55.0 82.9 Novosibirsk;1 56.0 92.9 Krasnoyarsk;1 52.3 104.3 Irkutsk;1 62.0 129.7 Yakutsk;1 43.1 131.9 Vladivostok;1 69.3 88.2 Norilsk;1 39.9 32.9 Ankara;1 33.5 36.3 Damascus;1 41.3 69.2 Tashkent;1 43.2 76.9 Almaty;1 34.5 69.2 Kabul;1 24.9 67.0 Karachi;1 31.5 74.3 Lahore;1 13.0 77.6 Bangalore;1 17.4 78.5 Hyderabad;1 23.8 90.4 Dhaka;1 27.7 85.3 Kathmandu;1 16.9 96.2 Rangoon;1 21.0 105.8 Hanoi;1 3.1 101.7 Kuala Lumpur;1 14.6 121.0 Manila;1 23.1 113.3 Canton;1 29.6 106.5 Chongqing;1 34.3 108.9 Xi'an;1 45.8 126.6 Harbin;1 43.8 87.6 Ürümqi;1 47.9 106.9 Ulan Bator;1 34.7 135.5 Osaka;1 43.1 141.3 Sapporo;1 33.6 -7.6 Casablanca;1 36.7 3.1 Algiers;1 14.7 -17.3 Dakar;1 5.6 -0.2 Accra;1 12.6 -8.0 Bamako;1 12.0 8.5 Kano;3 15.6 32.5 Khartoum;1 9.0 38.7 Addis Ababa;1 -4.3 15.3 Kinshasa;1 -8.8 13.3 Luanda;1 -6.8 39.2 Dar es Salaam;1 -15.4 28.3 Lusaka;1 -33.9 18.6 Cape Town;1 -29.8 30.9 Durban;1 -18.9 47.5 Antananarivo;1 -37.8 145.0 Melbourne;1 -27.5 153.0 Brisbane;1 -32.0 115.9 Perth;1 -36.9 174.8 Auckland;1 64.1 -21.9 Reykjavík;3 18.1 -15.9 Nouakchott;3 24.5 54.4 Abu Dhabi;3 36.2 -115.1 Las Vegas;3 33.4 -112.0 Phoenix";
 class EarthSite{public int kind;public double lat,lon;public string name;}
 static List<EarthSite> earthSites;
 static List<EarthSite> EarthSites(){
  if(earthSites!=null)return earthSites;var l=new List<EarthSite>();var inv=System.Globalization.CultureInfo.InvariantCulture;foreach(var part in EarthSitesText.Split(';')){var q=part.Trim().Split(new[]{' '},4);l.Add(new EarthSite{kind=int.Parse(q[0]),lat=double.Parse(q[1],inv),lon=double.Parse(q[2],inv),name=q[3]});}return earthSites=l;}
 public static int EarthSiteCount{get{return EarthSites().Count;}}
 // Which place each site is: tile * 1024 + its number in the list.
 [SerializeField] List<int> earthRuins=new List<int>();[NonSerialized] Dictionary<int,int> earthRuinAt;[NonSerialized] int earthRuinsRead=-1;
 EarthSite EarthSiteAt(Tile t){if(earthRuins==null||earthRuins.Count==0||t==null||t.realm!=0)return null;if(earthRuinAt==null||earthRuinsRead!=earthRuins.Count){earthRuinAt=new Dictionary<int,int>();foreach(int e in earthRuins)earthRuinAt[e>>10]=e&1023;earthRuinsRead=earthRuins.Count;}int k;return earthRuinAt.TryGetValue(t.y*Width+t.x,out k)&&k<EarthSites().Count?EarthSites()[k]:null;}
 // The name the old people gave a place, or nothing. It is only told to a people that knows what such a place was.
 public string OldName(Tile t){var s=EarthSiteAt(t);return s==null?"":s.name;}
 public double[] OldPlace(Tile t){var s=EarthSiteAt(t);return s==null?null:new[]{s.lat,s.lon};}
 public void SeedEarthRuins(){
  earthRuins=new List<int>();double tile=EarthTile;int gap=Math.Max(2,(int)Math.Round(3/tile));int most=Math.Max(6,tiles.Length/260);var l=EarthSites();
  for(int k=0;k<l.Count&&earthRuins.Count<most;k++){var s=l[k];bool sea=s.kind==OldWorld.Sunken;var at=PlaceAt(s.lat,s.lon);Tile best=null;double near=tile*2.6;
   for(int dj=-4;dj<=4;dj++)for(int di=-2;di<=2;di++){var t=Step(at.x,at.y,di,dj);if(t==null||t.realm!=0||t.ruin||t.village||t.resource!=0)continue;
    if(sea?t.terrain!=4||!BesideLand(t)||!OpenSea(t,40):IsWater(t.terrain)||IsImpassable(t.terrain)||Barren(t.terrain)&&s.kind!=OldWorld.Vault||t.terrain==14||t.terrain==15||t.terrain==7||t.terrain==9||t.terrain==17||t.terrain==18||t.terrain==19)continue;
    if(cities.Any(c=>Distance(c.x,c.y,t.x,t.y)<3)||units.Any(u=>Distance(u.x,u.y,t.x,t.y)<3)||tiles.Length>0&&earthRuins.Any(e=>Distance((e>>10)%Width,(e>>10)/Width,t.x,t.y)<gap))continue;double d=DegreesTo(t,s.lat,s.lon);if(d<near){near=d;best=t;}}
   if(best==null)continue;best.ruin=true;best.oldSite=s.kind==OldWorld.SandCity&&best.terrain!=3?OldWorld.City:s.kind==OldWorld.City&&best.terrain==3?OldWorld.SandCity:s.kind;best.resource=0;best.woods=0;earthRuins.Add((best.y*Width+best.x)*1024+k);}
  LayOldRoads();}
}
}
