using System;
using System.Collections.Generic;
using System.Linq;

namespace ParadigmRealm
{
    // Climate-driven world generation for sphere maps (mapShape 1).
    // Pipeline: seeded 3D noise on a unit sphere -> elevation and sea level -> temperature and moisture bands (0-7)
    // -> Whittaker-style biome table onto the 21 terrain types -> coasts, lakes, rivers, coral and polar ice
    // -> start sites on the largest landmass. Everything gameplay-relevant (bands, terrain ids, starts) is integer;
    // floating point is used only inside the generator and never saved.
    public partial class World
    {
        static double Lattice(int s,int x,int y,int z)
        {
            unchecked
            {
                uint h=(uint)s*374761393u+(uint)x*668265263u+(uint)y*2147483647u+(uint)z*1274126177u;
                h=(h^(h>>13))*1274126177u;h^=h>>16;
                return (h&0xFFFFFF)/16777216.0;
            }
        }
        static double SmoothStep(double t){return t*t*(3-2*t);}
        static double Noise3(int s,double x,double y,double z)
        {
            int x0=(int)Math.Floor(x),y0=(int)Math.Floor(y),z0=(int)Math.Floor(z);
            double fx=SmoothStep(x-x0),fy=SmoothStep(y-y0),fz=SmoothStep(z-z0);
            double c000=Lattice(s,x0,y0,z0),c100=Lattice(s,x0+1,y0,z0),c010=Lattice(s,x0,y0+1,z0),c110=Lattice(s,x0+1,y0+1,z0);
            double c001=Lattice(s,x0,y0,z0+1),c101=Lattice(s,x0+1,y0,z0+1),c011=Lattice(s,x0,y0+1,z0+1),c111=Lattice(s,x0+1,y0+1,z0+1);
            double a=c000+(c100-c000)*fx,b=c010+(c110-c010)*fx,c=c001+(c101-c001)*fx,d=c011+(c111-c011)*fx;
            double e=a+(b-a)*fy,f=c+(d-c)*fy;
            return e+(f-e)*fz;
        }
        static double Fbm(int s,double x,double y,double z,int octaves)
        {
            double sum=0,amp=1,norm=0,freq=1;
            for(int i=0;i<octaves;i++){sum+=amp*Noise3(s+i*101,x*freq,y*freq,z*freq);norm+=amp;amp*=.5;freq*=2;}
            return sum/norm;
        }

        // Biome table: temperature band 0 (polar) to 7 (hot) against moisture band 0 (arid) to 7 (soaked).
        public static int BiomeFor(int t,int m)
        {
            if(t<=0)return 8;
            if(t==1)return m<=3?8:13;
            if(t==2)return m<=1?20:m<=3?0:13;
            if(t==3)return m<=1?20:m<=3?0:1;
            if(t==4)return m==0?3:m==1?20:m<=3?0:1;
            if(t==5)return m<=1?3:m==2?20:m<=4?0:1;
            if(t==6)return m<=1?3:m<=4?16:11;
            return m<=2?3:m<=4?16:11;
        }

        // Last generated climate, kept for the harness and the globe view. Not saved.
        [NonSerialized] public int[] climateTemperature,climateMoisture;
        [NonSerialized] double[] elevation;

        int[] SphereNeighbours(int i)
        {
            int x=i%Width,y=i/Width,count=0;var buffer=new int[8];
            for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
            {
                if(dx==0&&dy==0)continue;
                var t=Step(x,y,dx,dy);if(t==null)continue;
                buffer[count++]=t.y*Width+t.x;
            }
            var result=new int[count];Array.Copy(buffer,result,count);return result;
        }

        double[] BoxSmooth(double[] a,int passes)
        {
            int n=a.Length;
            for(int pass=0;pass<passes;pass++)
            {
                var b=new double[n];
                for(int i=0;i<n;i++){double sum=a[i];int count=1;foreach(int j in SphereNeighbours(i)){sum+=a[j];count++;}b[i]=sum/count;}
                a=b;
            }
            return a;
        }

        // Point on the unit sphere for a tile centre, so noise is continuous across the east-west seam.
        // Staggered rows: odd rows sit half a tile east, so their longitude is half a column further on.
        double RowShift(int y){return Staggered&&(y&1)==1?.5:0;}
        void SpherePoint(int x,int y,out double px,out double py,out double pz)
        {
            double lat=Math.PI*(0.5-(y+.5)/Height),lon=2*Math.PI*(x+.5+RowShift(y))/Width,cl=Math.Cos(lat);
            px=cl*Math.Cos(lon);py=Math.Sin(lat);pz=cl*Math.Sin(lon);
        }

        // Fills tiles (already allocated with coordinates) with terrain for one seed variant.
        double pangaeaX,pangaeaY,pangaeaZ;
        public static readonly string[] LandTypeNames={"Continents","One landmass","Archipelago","Small continents","Inland seas","Earth"};
        public static readonly string[] LandTypeTexts={"A few large continents with open oceans between them.","A single great landmass surrounded by ocean.","Many islands; most of the world is sea. Ships matter early, and neighbours may be far apart.","Several mid-sized continents.","More land, broken by lakes and enclosed inland seas.","The real Earth: its coasts, climates and ores, and what is left of its cities."};
        // Water bodies too small to be ocean become lakes (used for the lakes-and-inland-seas land type).
        void SmallSeasToLakes(int limit)
        {
            int n=tiles.Length;var seen=new bool[n];
            for(int i=0;i<n;i++){int ti=tiles[i].terrain;if(seen[i]||ti!=4&&ti!=12&&ti!=14)continue;var part=new List<int>();var q=new Queue<int>();q.Enqueue(i);seen[i]=true;
                while(q.Count>0){int k=q.Dequeue();part.Add(k);foreach(int j in SphereNeighbours(k)){int tj=tiles[j].terrain;if(!seen[j]&&(tj==4||tj==12||tj==14)){seen[j]=true;q.Enqueue(j);}}}
                if(part.Count<limit)foreach(int k in part)if(tiles[k].terrain!=14)tiles[k].terrain=6;}
        }
        // Realistic neighbours (Whittaker biome model): neighbouring land tiles may differ by at most one temperature step
        // (polar, cold, temperate, hot) and dry land may not touch wet land. Where they clash, the hotter tile is cooled one step
        // (desert to steppe, jungle to forest, grassland to tundra next to ice) and dry tiles are moistened one step (desert to
        // savanna, steppe and wasteland to grassland). Water, rivers, mountains, volcanoes and rocky coasts are neutral.
        public static int TemperatureClass(int t){switch(t){case 14:case 15:return 0;case 8:case 13:return 1;case 3:case 16:case 11:case 19:return 3;case 0:case 1:case 2:case 9:case 10:case 20:return 2;default:return -1;}}
        public static int MoistureClass(int t){switch(t){case 3:case 10:case 20:return 0;case 9:case 11:case 19:return 2;case 0:case 1:case 2:case 8:case 13:case 16:return 1;default:return -1;}}
        static int Cooler(int t){switch(t){case 3:return 20;case 16:return 0;case 11:case 19:return 1;case 1:return 13;case 0:case 2:case 9:case 10:case 20:return 8;default:return t;}}
        static int Wetter(int t){switch(t){case 3:return 16;case 10:case 20:return 0;default:return t;}}
        public int HarmoniseBiomes()
        {
            int changes=0;
            for(int pass=0;pass<8;pass++)
            {
                bool any=false;
                foreach(var t in tiles)
                {
                    int tc=TemperatureClass(t.terrain),wc=MoistureClass(t.terrain);if(tc<0)continue;
                    for(int dy=-1;dy<=1&&tc>=0;dy++)for(int dx=-1;dx<=1;dx++)
                    {
                        if(dx==0&&dy==0)continue;var n=Step(t.x,t.y,dx,dy);if(n==null)continue;int nc=TemperatureClass(n.terrain),nw=MoistureClass(n.terrain);
                        if(nc>=0&&tc-nc>=2){int to=Cooler(t.terrain);if(to!=t.terrain){t.terrain=to;changes++;any=true;}break;}
                        if(nw>=0&&wc==0&&nw==2){int to=Wetter(t.terrain);if(to!=t.terrain){t.terrain=to;changes++;any=true;}break;}
                    }
                }
                if(!any)break;
            }
            return changes;
        }
        public bool BiomeClash(Tile a,Tile b){int ta=TemperatureClass(a.terrain),tb=TemperatureClass(b.terrain),wa=MoistureClass(a.terrain),wb=MoistureClass(b.terrain);return ta>=0&&tb>=0&&Math.Abs(ta-tb)>=2||wa>=0&&wb>=0&&Math.Abs(wa-wb)>=2;}
        void BuildClimateWorld(int s)
        {
            int W=Width,H=Height,n=W*H;
            var elev=new double[n];var ridge=new double[n];var lat=new double[H];
            {var pr=new Random(s^0x2a);double a=pr.NextDouble()*Math.PI*2,b=(pr.NextDouble()-.5)*.8;pangaeaX=Math.Cos(b)*Math.Cos(a);pangaeaY=Math.Sin(b);pangaeaZ=Math.Cos(b)*Math.Sin(a);}
            for(int y=0;y<H;y++)
            {
                lat[y]=Math.PI*(0.5-(y+.5)/H);
                for(int x=0;x<W;x++)
                {
                    double lon=2*Math.PI*(x+.5+RowShift(y))/W,cl=Math.Cos(lat[y]);
                    double px=cl*Math.Cos(lon),py=Math.Sin(lat[y]),pz=cl*Math.Sin(lon);
                    // Land types (New Game): 0 continents, 1 one landmass, 2 archipelago, 3 small continents, 4 lakes and inland seas.
                    double broad=mapType==3?2.6:1.4;
                    double c=Fbm(s,px*broad+7,py*broad+7,pz*broad+7,2),d=Fbm(s+17,px*4+3,py*4+3,pz*4+3,4);
                    double e=c*.62+d*.38;
                    if(mapType==1){double dot=px*pangaeaX+py*pangaeaY+pz*pangaeaZ;e=e*.55+Math.Max(0,dot)*.45;}
                    if(mapType==2)e=c*.28+Fbm(s+71,px*7+5,py*7+5,pz*7+5,3)*.72;
                    elev[y*W+x]=e-.10*Math.Pow(Math.Abs(Math.Sin(lat[y])),4);
                    ridge[y*W+x]=1-Math.Abs(2*Fbm(s+31,px*5+1,py*5+1,pz*5+1,3)-1);
                }
            }
            // Colliding plates lift land into ranges; spreading ones open rifts and seas.
            double[] rift;var uplift=TectonicUplift(s,out rift);for(int i=0;i<n;i++)elev[i]+=.22*uplift[i]-.10*rift[i];
            var sorted=(double[])elev.Clone();Array.Sort(sorted);
            double sea=sorted[(int)(n*(mapType==2?.78:mapType==3?.64:mapType==4?.47:mapType==1?.6:.62))],top=sorted[n-1];
            var land=new bool[n];var hn=new double[n];
            for(int i=0;i<n;i++){land[i]=elev[i]>sea;hn[i]=land[i]?(elev[i]-sea)/(top-sea):0;}
            elevation=elev;
            // Distance to the nearest ocean tile (capped), for continental dryness.
            var dist=new int[n];var queue=new Queue<int>();
            for(int i=0;i<n;i++){if(land[i])dist[i]=99;else{dist[i]=0;queue.Enqueue(i);}}
            while(queue.Count>0){int i=queue.Dequeue();foreach(int j in SphereNeighbours(i))if(dist[j]>dist[i]+1){dist[j]=dist[i]+1;queue.Enqueue(j);}}
            // Temperature falls with latitude and altitude; moisture follows the global wind belts, the distance
            // from the sea and rain shadows behind high ground.
            var temp=new double[n];var wet=new double[n];
            for(int y=0;y<H;y++)
            {
                double al=Math.Abs(lat[y]);
                int wind=(al<Math.PI/6||al>Math.PI/3)?-1:1; // +1 blows towards the east (westerlies), -1 towards the west (trade winds, polar easterlies)
                for(int x=0;x<W;x++)
                {
                    int i=y*W+x;
                    double t=Math.Pow(Math.Cos(lat[y]),1.5);
                    if(land[i])t-=hn[i]*.45;
                    double qx,qy,qz;SpherePoint(x,y,out qx,out qy,out qz);t+=(Fbm(s+53,qx*4+9,qy*4+9,qz*4+9,2)-.5)*.12;
                    temp[i]=t;
                    double m=.62+.33*Math.Cos(6*lat[y]);
                    if(land[i])m-=Math.Min(dist[i],14)/14.0*.30;
                    m+=(Fbm(s+71,qx*3+5,qy*3+5,qz*3+5,3)-.5)*.5;
                    if(land[i])
                    {
                        for(int k=1;k<8;k++)
                        {
                            var up=At(x-wind*k,y);if(up==null)break;
                            int j=up.y*W+up.x;
                            if(land[j]&&hn[j]>.5){m-=.28*(1-k/9.0);break;}
                        }
                        if(hn[i]>.5)m+=.15;
                    }
                    ClimateShift(ref t,ref m);temp[i]=t;wet[i]=m;
                }
            }
            temp=BoxSmooth(temp,2);wet=BoxSmooth(wet,2);
            var tb=new int[n];var mb=new int[n];
            for(int i=0;i<n;i++){tb[i]=Math.Max(0,Math.Min(7,(int)(temp[i]*8)));mb[i]=Math.Max(0,Math.Min(7,(int)(wet[i]*8)));}
            climateTemperature=tb;climateMoisture=mb;
            for(int i=0;i<n;i++)
            {
                var tile=tiles[i];tile.resource=0;tile.road=false;tile.farm=false;tile.mine=false;tile.fort=false;tile.village=false;
                if(!land[i]){tile.terrain=(tb[i]==0&&Math.Abs(lat[i/W])>1.2)?14:4;continue;}
                double h=hn[i];int t2=tb[i],m2=mb[i];
                // Mountains stand along converging plate boundaries (broken up by the ridge noise) or on the very highest ground;
                // hills fringe the ranges and cover high plateaus.
                if(h>.86||(uplift[i]>.55&&h>.22&&ridge[i]>.5))tile.terrain=t2<=1?15:5;
                else if(h>.55||(uplift[i]>.3&&h>.12&&ridge[i]>.35))tile.terrain=t2>0?2:8;
                else
                {
                    int b=BiomeFor(t2,m2);
                    if(b==3&&t2>=4&&m2==0&&WastelandNoise(s,i%W,i/W)>.62)b=10;
                    if(h<.06&&m2>=6&&t2>=2)b=9;
                    tile.terrain=b;
                }
            }
            CapMountainRanges(hn,tb);
            // Volcanic ground on warm high hills, with a deterministic hash choosing a few clusters.
            for(int i=0;i<n;i++){var t=tiles[i];if(t.terrain==2&&tb[i]>=3&&hn[i]>.6&&Lattice(s+5,i%W/3,i/W/3,0)>.9)t.terrain=17;}
            // High ground as it was first laid out: rivers still rise there after the uplands are levelled.
            var upland=new bool[n];for(int i=0;i<n;i++){int tt=tiles[i].terrain;upland[i]=tt==2||tt==5||tt==17;}
            LevelUplands(s,hn,tb,mb,land);
            // Coasts: low ground beside the sea becomes rocky shoreline where hills are near, mangrove in the wet tropics.
            // Small enclosed waters are lakes, not sea; only water joined to a real ocean counts as one below.
            var ocean=OceanTiles(true);var was=new int[n];for(int i=0;i<n;i++)was[i]=tiles[i].terrain;/* the coast is judged from the land as it stood, so the order tiles are visited in cannot change the result */
            for(int i=0;i<n;i++)
            {
                var t=tiles[i];if(Barren(t.terrain))continue;
                bool coast=false,highNear=false,soft=false;int open=0;
                foreach(int j in SphereNeighbours(i)){int tj=was[j];if(tj==4||tj==12||tj==14)coast=true;if(ocean[j])open++;if(tj==2||tj==5||tj==15||tj==17)highNear=true;if(tj==9||tj==19)soft=true;}
                if(!coast)continue;
                if(t.terrain==11||(tb[i]>=6&&mb[i]>=5&&t.terrain!=2))t.terrain=19;
                // Rocky coastline (owner, 14 Dec 2026: "rocky coastline can only exist where land meets an ocean"). A cliffed, rocky
                // shore is cut by ocean waves into hard, high ground: so it needs the open ocean beside it (never a lake, a river or a
                // small enclosed sea, whose waves are too weak), high ground at its back (hills, mountains, a volcano, or land that itself
                // stands well above the sea), and exposure: a headland with the ocean on two or more sides, seldom the sheltered head of a
                // bay. Low coasts where rivers and tides lay down mud and sand (bog, mangrove) have none. Cold coasts scraped bare by ice
                // (fjords and skerries) are rocky without the high ground.
                else if(open>0&&!soft&&t.terrain!=9)
                {
                    bool relief=highNear||hn[i]>.34,cold=tb[i]<=1;double roll=Lattice(s+13,i%W,i/W,1);
                    if(relief&&(open>=2?roll<.6:roll<.15)||!relief&&cold&&open>=2&&Lattice(s+17,i%W,i/W,1)<.3)t.terrain=18;
                }
            }
            // Coral reefs grow in shallow warm water; ice sheets cap cold seas (already set above).
            for(int i=0;i<n;i++)
            {
                var t=tiles[i];if(t.terrain!=4||tb[i]<6||dist[i]>2||dist[i]==0)continue;
                if(Lattice(s+29,i%W,i/W,2)>.45)t.terrain=12;
            }
            MakeLakes(s,land,dist,hn,tb);
            MakeRivers(s,land,hn,mb,upland);
        }
        // Landforms in the proportions of the real world (owner, 14 Dec 2026: "hills dominate the vast majority of the map which isnt
        // the case for the world in real life"). The first pass made every stretch of high ground hills, so plateaus and whole
        // interiors were hills (a fifth of all land on average, a third on small maps, in unbroken blocks of hundreds of tiles). On
        // Earth most land is level, high or low: plains, basins and tablelands. Hills are found in three places, and are kept in
        // those: as foothills flanking a mountain range (thick beside it, thinning two tiles out, in lobes with valleys between);
        // as the worn-down stumps of old ranges (a few compact uplands far from today's plate edges, like the Appalachians or the
        // Urals); and as rare lone outliers on the plains. Every other high tile becomes the level land of its own climate, which
        // on a plateau is cooler and usually drier than the lowland beside it (steppe, grassland, tundra). Impassable peaks are
        // held to about a sixteenth of the land; the lowest of any beyond that become foothills.
        void LevelUplands(int s,double[] hn,int[] tb,int[] mb,bool[] land)
        {
            int n=tiles.Length,W=Width,landCount=0;var peaks=new List<int>();
            for(int i=0;i<n;i++){if(!land[i])continue;landCount++;if(IsMountain(tiles[i].terrain))peaks.Add(i);}
            int most=Math.Max(6,landCount*6/100);
            if(peaks.Count>most)foreach(int k in peaks.OrderByDescending(k=>hn[k]).ThenBy(k=>k).Skip(most))tiles[k].terrain=tb[k]>0?2:8;
            // Steps to the nearest peak or volcano, up to three.
            var far=new int[n];var queue=new Queue<int>();
            for(int i=0;i<n;i++){int tt=tiles[i].terrain;if(IsMountain(tt)||tt==17){far[i]=0;queue.Enqueue(i);}else far[i]=9;}
            while(queue.Count>0){int i=queue.Dequeue();if(far[i]>=3)continue;foreach(int j in SphereNeighbours(i))if(land[j]&&far[j]>far[i]+1){far[j]=far[i]+1;queue.Enqueue(j);}}/* over land only: an island across a strait from a range is not its foothills */
            for(int i=0;i<n;i++)
            {
                var t=tiles[i];if(t.terrain!=2)continue;
                double px,py,pz;SpherePoint(i%W,i/W,out px,out py,out pz);
                double lobe=Fbm(s+301,px*11+4,py*11+4,pz*11+4,2),old=Fbm(s+317,px*3.4+6,py*3.4+6,pz*3.4+6,2),worn=Fbm(s+331,px*9+2,py*9+2,pz*9+2,2);
                bool keep=far[i]==1?lobe>.36:far[i]==2?lobe>.6:false;
                if(!keep&&old>.66&&worn>.45)keep=true;
                if(!keep&&Lattice(s+337,i%W,i/W,7)<.012)keep=true;
                if(keep)continue;
                int b=BiomeFor(tb[i],mb[i]);if(b==3&&tb[i]>=4&&mb[i]==0&&WastelandNoise(s,i%W,i/W)>.62)b=10;
                t.terrain=b;
            }
        }
        // Which water tiles belong to a real ocean. Sea, coral and sea ice joined together are one body; a body of fewer than
        // about a sixtieth of the map's tiles (never fewer than 30) is an enclosed sea or less. With settle, a body too small even
        // for that (a dozen tiles on a Small map) is turned into a lake, as geography names it.
        bool[] OceanTiles(bool settle)
        {
            int n=tiles.Length,limit=Math.Max(30,n/60),pond=Math.Max(6,n/250);var seen=new bool[n];var ocean=new bool[n];
            for(int i=0;i<n;i++)
            {
                int ti=tiles[i].terrain;if(seen[i]||tiles[i].realm!=0||ti!=4&&ti!=12&&ti!=14)continue;
                var part=new List<int>();var q=new Queue<int>();q.Enqueue(i);seen[i]=true;
                while(q.Count>0){int k=q.Dequeue();part.Add(k);foreach(int j in SphereNeighbours(k)){int tj=tiles[j].terrain;if(!seen[j]&&(tj==4||tj==12||tj==14)){seen[j]=true;q.Enqueue(j);}}}
                if(part.Count>=limit)foreach(int k in part)ocean[k]=true;
                else if(settle&&part.Count<pond)foreach(int k in part)if(tiles[k].terrain!=14)tiles[k].terrain=6;
            }
            return ocean;
        }
        // Last of all, once lakes, rivers and inland seas are settled: a rocky coastline that no longer has the ocean beside it
        // goes back to the land of its climate.
        internal void RockyCoastsNeedOcean()
        {
            var ocean=OceanTiles(false);
            for(int i=0;i<tiles.Length;i++)
            {
                var t=tiles[i];if(t.terrain!=18||t.realm!=0)continue;bool open=false;foreach(int j in SphereNeighbours(i))if(ocean[j]){open=true;break;}
                if(open)continue;
                t.terrain=climateTemperature!=null&&i<climateTemperature.Length?BiomeFor(climateTemperature[i],climateMoisture[i]):0;
            }
        }

        // Land resources where they occur on Earth (owner request, 31 Oct): metal ores in hills and volcanic ground, strongest
        // in the mountain belts; gold also in river gravels and old desert shields; horses on steppe, grassland and savanna
        // (domesticated on the Eurasian steppe); wheat on temperate grassland and steppe, twice as likely beside fresh water;
        // spices in the tropics (jungle, mangrove, wet savanna). Seeded, so a world is repeatable.
        void PlaceLandResources(Random r)
        {
            foreach(var t in tiles)
            {
                if(t.resource!=0||IsWater(t.terrain)||Barren(t.terrain))continue;
                bool mountainsNear=false,water=false;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n==null)continue;if(n.terrain==5||n.terrain==15)mountainsNear=true;if(n.terrain==6||n.terrain==7)water=true;}
                int roll=r.Next(1000);
                switch(t.terrain)
                {
                    // Livestock (owner request, 14 Nov 2026: too many horses): sheep on hills and steppe, cattle on grassland and
                    // savanna, pigs at the forest edge and on grassland, camels in desert and dry steppe; horses about a third as common.
                    case 2:  t.resource=roll<(mountainsNear?330:220)?2:roll<(mountainsNear?420:265)?3:roll<(mountainsNear?480:345)?16:0;break; // hills: iron, gold near ranges, sheep
                    case 17: t.resource=roll<180?2:roll<230?3:0;break;                                              // volcanic: iron, some gold
                    case 7:  t.resource=roll<45?3:roll<150?1:roll<185?17:0;break;                                   // river: placer gold, wheat, cattle
                    case 3:  t.resource=roll<40?3:roll<120?19:0;break;                                              // desert: rare gold, camels
                    case 20: t.resource=roll<50?4:roll<120?16:roll<170?19:roll<(water?270:220)?1:0;break;           // dry steppe: horses, sheep, camels, wheat
                    case 0:  t.resource=roll<(water?140:70)?1:roll<(water?160:90)?4:roll<(water?210:140)?17:roll<(water?250:180)?16:roll<(water?285:215)?18:0;break; // grassland: wheat, horses, cattle, sheep, pigs
                    case 16: t.resource=roll<20?4:roll<80?17:roll<110?19:roll<170?5:0;break;                        // savanna: horses, cattle, camels, spices
                    case 1:  t.resource=roll<55?18:0;break;                                                          // forest: pigs
                    case 11: t.resource=roll<160?5:0;break;                                                          // jungle: spices
                    case 19: t.resource=roll<90?5:0;break;                                                           // mangrove: spices
                }
            }
        }
        // Plate tectonics (owner request, 31 Oct): 8-14 plates seeded on the globe, each turning about its own axis. A tile
        // belongs to the nearest plate centre (with a little noise so borders wander). Where two plates move towards each other
        // the crust is pushed up into long ranges, as along the Andes or the Himalaya; where they move apart it sinks into rifts
        // and seas. Returns uplift 0..1 per tile (convergence, fading over three tiles from the boundary) and rift 0..1.
        double[] TectonicUplift(int s,out double[] rift)
        {
            int n=tiles.Length;var rng=new Random(s^0x5eed);int plates=8+rng.Next(7);
            var cx=new double[plates];var cy=new double[plates];var cz=new double[plates];var ax=new double[plates];var ay=new double[plates];var az=new double[plates];
            for(int k=0;k<plates;k++){double u=rng.NextDouble()*2-1,a=rng.NextDouble()*Math.PI*2,r=Math.Sqrt(1-u*u);cx[k]=r*Math.Cos(a);cy[k]=u;cz[k]=r*Math.Sin(a);
                double v=rng.NextDouble()*2-1,b=rng.NextDouble()*Math.PI*2,q=Math.Sqrt(1-v*v),speed=.5+rng.NextDouble();ax[k]=q*Math.Cos(b)*speed;ay[k]=v*speed;az[k]=q*Math.Sin(b)*speed;}
            var plate=new int[n];var px=new double[n];var py=new double[n];var pz=new double[n];
            for(int i=0;i<n;i++){double x,y,z;SpherePoint(i%Width,i/Width,out x,out y,out z);px[i]=x;py[i]=y;pz[i]=z;
                double wx=x+(Fbm(s+211,x*3+2,y*3+2,z*3+2,2)-.5)*.35,wy=y+(Fbm(s+223,x*3+5,y*3+5,z*3+5,2)-.5)*.35,wz=z+(Fbm(s+227,x*3+8,y*3+8,z*3+8,2)-.5)*.35;
                int best=0;double bd=double.MinValue;for(int k=0;k<plates;k++){double d=wx*cx[k]+wy*cy[k]+wz*cz[k];if(d>bd){bd=d;best=k;}}plate[i]=best;}
            var conv=new double[n];var apart=new double[n];
            for(int i=0;i<n;i++)foreach(int j in SphereNeighbours(i))
            {
                int a=plate[i],b=plate[j];if(a==b)continue;
                // Surface velocity of each plate at the boundary (rotation axis x position); approaching when the relative
                // velocity points from this tile towards the neighbour.
                double vax=ay[a]*pz[i]-az[a]*py[i],vay=az[a]*px[i]-ax[a]*pz[i],vaz=ax[a]*py[i]-ay[a]*px[i];
                double vbx=ay[b]*pz[j]-az[b]*py[j],vby=az[b]*px[j]-ax[b]*pz[j],vbz=ax[b]*py[j]-ay[b]*px[j];
                double dx=px[j]-px[i],dy=py[j]-py[i],dz=pz[j]-pz[i],len=Math.Sqrt(dx*dx+dy*dy+dz*dz)+1e-9;
                double c=((vax-vbx)*dx+(vay-vby)*dy+(vaz-vbz)*dz)/len;
                if(c>0)conv[i]=Math.Max(conv[i],Math.Min(1,c));else apart[i]=Math.Max(apart[i],Math.Min(1,-c));
            }
            // Spread outwards from the boundary: full strength on it, then .7, .45, .25.
            var uplift=new double[n];rift=new double[n];double[] fall={1,.7,.45,.25};
            for(int i=0;i<n;i++){uplift[i]=conv[i];rift[i]=apart[i];}
            for(int ring=1;ring<fall.Length;ring++){double m=fall[ring]/fall[ring-1];var nextU=(double[])uplift.Clone();var nextR=(double[])rift.Clone();
                for(int i=0;i<n;i++)foreach(int j in SphereNeighbours(i)){nextU[i]=Math.Max(nextU[i],uplift[j]*m);nextR[i]=Math.Max(nextR[i],rift[j]*m*.8);}
                uplift=nextU;rift=nextR;}
            return uplift;
        }
        // The relief noise is laid on the globe, so a range covers the same share of any map and dominates a small one (owner
        // request: massive ranges less likely on small maps). A connected range keeps at most about sqrt(tiles)/4 peaks (8 on
        // Tiny, more on bigger maps), the highest; the lower rest become hills (tundra where it is too cold for hills).
        void CapMountainRanges(double[] hn,int[] tb)
        {
            int n=tiles.Length,cap=Math.Max(4,(int)Math.Round(Math.Sqrt(n)/4));var seen=new bool[n];
            for(int i=0;i<n;i++)
            {
                if(seen[i]||!IsMountain(tiles[i].terrain))continue;
                var range=new List<int>();var stack=new Stack<int>();stack.Push(i);seen[i]=true;
                while(stack.Count>0){int k=stack.Pop();range.Add(k);foreach(int j in SphereNeighbours(k))if(!seen[j]&&IsMountain(tiles[j].terrain)){seen[j]=true;stack.Push(j);}}
                if(range.Count<=cap)continue;
                foreach(int k in range.OrderByDescending(k=>hn[k]).ThenBy(k=>k).Skip(cap))tiles[k].terrain=tb[k]>0?2:8;
            }
        }
        static bool IsMountain(int terrain){return terrain==5||terrain==15;}
        double WastelandNoise(int s,int x,int y){double px,py,pz;SpherePoint(x,y,out px,out py,out pz);return Fbm(s+9,px*6+2,py*6+2,pz*6+2,2);}

        void MakeLakes(int s,bool[] land,int[] dist,double[] hn,int[] tb)
        {
            int n=tiles.Length,wanted=Math.Max(2,land.Count(l=>l)/170);
            var candidates=new List<int>();
            for(int i=0;i<n;i++)if(land[i]&&dist[i]>=3&&hn[i]<.3&&!Barren(tiles[i].terrain)&&tb[i]>=2)candidates.Add(i);
            candidates.Sort((a,b)=>{int c=Lattice(s+43,a%Width,a/Width,3).CompareTo(Lattice(s+43,b%Width,b/Width,3));return c!=0?c:a.CompareTo(b);});
            int made=0;
            foreach(int i in candidates)
            {
                if(made>=wanted)break;
                if(SphereNeighbours(i).Any(j=>tiles[j].terrain==6))continue;
                tiles[i].terrain=6;made++;
                if(Lattice(s+47,i%Width,i/Width,4)>.5)
                {
                    foreach(int j in SphereNeighbours(i)){if(land[j]&&!Barren(tiles[j].terrain)&&tiles[j].terrain!=7){tiles[j].terrain=6;break;}}
                }
            }
        }

        // Rivers start on high ground in wet country and run downhill until they meet the sea, a lake or another river.
        void MakeRivers(int s,bool[] land,double[] hn,int[] mb,bool[] upland)
        {
            // Owner request (31 Oct): more rivers, following the land: each rises on a hill or mountain (or right beside one), runs
            // steepest-downhill and ends in the sea, a lake or another river; a river trapped in a hollow ends in a new lake there.
            int n=tiles.Length,wanted=Math.Max(3,land.Count(l=>l)/45);
            var sources=new List<int>();
            for(int i=0;i<n;i++){if(!land[i]||hn[i]<.3||mb[i]<2||tiles[i].terrain==15)continue;int tt=tiles[i].terrain;bool high=upland[i]||tt==2||tt==5||tt==17||SphereNeighbours(i).Any(j=>tiles[j].terrain==5||tiles[j].terrain==2||upland[j]);if(high)sources.Add(i);}
            sources.Sort((a,b)=>{int c=Lattice(s+61,a%Width,a/Width,5).CompareTo(Lattice(s+61,b%Width,b/Width,5));return c!=0?c:a.CompareTo(b);});
            int made=0;
            foreach(int source in sources)
            {
                if(made>=wanted)break;
                if(SphereNeighbours(source).Any(j=>tiles[j].terrain==7))continue;
                var path=new List<int>();int current=source;bool reached=false;
                for(int step=0;step<80;step++)
                {
                    int next=-1;double best=elevation[current];
                    foreach(int j in SphereNeighbours(current))if(elevation[j]<best){best=elevation[j];next=j;}
                    if(next<0){if(path.Count>=3&&!Barren(tiles[current].terrain)&&tiles[current].terrain!=5&&tiles[current].terrain!=15){tiles[current].terrain=6;path.RemoveAt(path.Count-1);reached=true;}break;}
                    int tt=tiles[next].terrain;
                    if(tt==4||tt==12||tt==14||tt==6||tt==7){reached=true;break;}
                    path.Add(next);current=next;
                }
                if(!reached||path.Count<4)continue;
                foreach(int i in path){int tt=tiles[i].terrain;if(tt==5||tt==15||tt==17)continue;tiles[i].terrain=7;}
                made++;
            }
        }

        // Landmass labelling on tiles a unit can walk across (8 directions, wrapping).
        List<List<int>> Landmasses()
        {
            int n=tiles.Length;var seen=new bool[n];var result=new List<List<int>>();
            for(int i=0;i<n;i++)
            {
                if(seen[i]||Barren(tiles[i].terrain))continue;
                var group=new List<int>();var q=new Queue<int>();q.Enqueue(i);seen[i]=true;
                while(q.Count>0)
                {
                    int c=q.Dequeue();group.Add(c);
                    foreach(int j in SphereNeighbours(c))if(!seen[j]&&!Barren(tiles[j].terrain)){seen[j]=true;q.Enqueue(j);}
                }
                result.Add(group);
            }
            return result;
        }

        int SiteScore(int i)
        {
            int score=0;var t=tiles[i];
            if(Barren(t.terrain)||t.terrain==2||t.terrain==17)return -1;
            for(int dy=-3;dy<=3;dy++)for(int dx=-3;dx<=3;dx++)
            {
                var n=StepIn(t.x,t.y,dx,dy,3);if(n==null)continue;
                int r=Math.Max(Math.Abs(dx),Math.Abs(dy));int w=r<=1?3:r==2?2:1;
                switch(n.terrain)
                {
                    case 0:case 16:score+=3*w;break;
                    case 1:case 20:case 7:score+=2*w;break;
                    case 2:case 11:case 13:case 18:case 19:score+=1*w;break;
                    case 4:case 12:score+=1*w;break;
                    case 3:case 8:case 9:case 10:score-=1*w;break;
                    case 5:case 15:case 14:score-=2*w;break;
                }
            }
            if(climateTemperature!=null&&i<climateTemperature.Length&&(climateTemperature[i]<3||climateTemperature[i]>6))score-=40;
            return score;
        }

        // Varied starts (owner, 21 Dec 2026): set by the menu round its World.New only, so seeded check worlds keep their starts.
        public static bool variedStarts;public const int VariedStartShare=70;
        public static int StartRowFor(int seed,int height){unchecked{uint h=(uint)seed*2654435761u+977u;h^=h>>15;h*=2246822519u;h^=h>>13;h*=3266489917u;h^=h>>16;return (int)(height*(.24+.52*((h&0xFFFFFF)/16777216.0)));}}
        internal bool StartClimateOk(int i){return climateTemperature==null||i>=climateTemperature.Length||climateTemperature[i]>=3&&climateTemperature[i]<=6;}
        // Picks one well-spaced start site per civilisation on the largest landmass. Returns false if the world is unsuitable.
        bool ChooseSphereStarts(int[] sx,int[] sy,bool relaxed)
        {
            var masses=Landmasses();if(masses.Count==0)return false;
            var main=masses.OrderByDescending(m=>m.Count).First();
            if(!relaxed&&main.Count<tiles.Length*8/100)return false;
            int minGap=sx.Length<=3?Math.Max(8,Width/9):Math.Max(5,Math.Min(Width/9,(int)(Math.Sqrt(main.Count/(double)sx.Length)*.8)));
            var picked=new List<int>();
            for(int k=0;k<sx.Length;k++)
            {
                int bestTile=-1,bestScore=int.MinValue;
                // Owner, 21 Dec 2026: the player's start is no longer simply the best site on the map, which was the same warm
                // belt every game. A latitude is drawn from the seed and the player takes the good site nearest to it.
                if(k==0&&variedStarts)
                {
                    int top=int.MinValue;var good=new List<int>();
                    foreach(int i in main){int y=i/Width;if(y<Height*2/10||y>=Height*8/10||!StartClimateOk(i))continue;int sc=SiteScore(i);if(sc>top)top=sc;}
                    if(top>=20)
                    {
                        int need=Math.Max(20,top*VariedStartShare/100),want=StartRowFor(seed,Height),far=int.MaxValue;
                        foreach(int i in main){int y=i/Width;if(y<Height*2/10||y>=Height*8/10||!StartClimateOk(i))continue;int sc=SiteScore(i);if(sc<need)continue;int d=Math.Abs(y-want);if(d<far||d==far&&sc>bestScore){far=d;bestScore=sc;bestTile=i;}}
                    }
                    if(bestTile>=0){picked.Add(bestTile);continue;}
                    bestTile=-1;bestScore=int.MinValue;
                }
                foreach(int i in main)
                {
                    int y=i/Width;if(y<Height*2/10||y>=Height*8/10)continue;
                    if(picked.Any(p=>Distance(i%Width,y,p%Width,p/Width)<minGap))continue;
                    int sc=SiteScore(i);
                    if(sc>bestScore||(sc==bestScore&&i<bestTile)){bestScore=sc;bestTile=i;}
                }
                if(bestTile<0||bestScore<20&&!relaxed)
                {
                    if(!relaxed)return false;
                    if(bestTile<0)
                    {
                        foreach(int i in main)if(!picked.Contains(i)&&picked.All(p=>Distance(i%Width,i/Width,p%Width,p/Width)>=3)){bestTile=i;break;}
                        if(bestTile<0)return false;
                    }
                }
                picked.Add(bestTile);
            }
            if(variedStarts&&spreadStarts)SpreadStarts(main,picked);
            for(int k=0;k<sx.Length;k++){sx[k]=picked[k]%Width;sy[k]=picked[k]/Width;}
            return true;
        }

        // Owner, 27 Dec 2026 ("why ... do all the civs start all clustered together"): the sites above are the best on the map with only a
        // small gap asked for, so on a large map four peoples shared one good region. In the menu's games each rival now takes the good
        // site farthest from everyone else, and the rivals are then moved in turn while that widens their own gap. The player stays put.
        public const int SpreadSiteShare=50,SpreadNearly=92;
        internal static bool spreadStarts=true;// off only in "-startProbe", to compare
        void SpreadStarts(List<int> main,List<int> picked)
        {
            var sites=new List<int>();var scores=new List<int>();int top=int.MinValue;
            foreach(int i in main){int y=i/Width;if(y<Height*2/10||y>=Height*8/10||!StartClimateOk(i))continue;int sc=SiteScore(i);if(sc<20)continue;sites.Add(i);scores.Add(sc);if(sc>top)top=sc;}
            int need=Math.Max(20,top*SpreadSiteShare/100);var gaps=new int[sites.Count];var spread=new List<int>{picked[0]};
            for(int k=1;k<picked.Count;k++){int gap,at=FarthestSite(sites,scores,gaps,need,spread,-1,out gap);if(at<0)return;spread.Add(at);}
            for(int pass=0;pass<8;pass++){bool moved=false;for(int k=1;k<spread.Count;k++){int gap,at=FarthestSite(sites,scores,gaps,need,spread,k,out gap);if(at>=0&&gap>StartGap(spread,spread[k],k)){spread[k]=at;moved=true;}}if(!moved)break;}
            if(LeastGap(spread)>LeastGap(picked))for(int k=1;k<picked.Count;k++)picked[k]=spread[k];
        }
        int StartGap(List<int> starts,int site,int but){int d=int.MaxValue;for(int k=0;k<starts.Count;k++)if(k!=but)d=Math.Min(d,Distance(site%Width,site/Width,starts[k]%Width,starts[k]/Width));return d;}
        int LeastGap(List<int> starts){int d=int.MaxValue;for(int k=0;k<starts.Count;k++)d=Math.Min(d,StartGap(starts,starts[k],k));return d;}
        // The best land among the sites whose nearest neighbour is nearly as far off as can be had. "but" is the start being moved.
        int FarthestSite(List<int> sites,List<int> scores,int[] gaps,int need,List<int> starts,int but,out int gap)
        {
            int far=-1;gap=-1;
            for(int i=0;i<gaps.Length;i++){if(scores[i]<need){gaps[i]=-1;continue;}gaps[i]=StartGap(starts,sites[i],but);if(gaps[i]>far)far=gaps[i];}
            int best=-1,bestScore=int.MinValue;for(int i=0;i<gaps.Length;i++)if(gaps[i]>=0&&gaps[i]*100>=far*SpreadNearly&&(scores[i]>bestScore||scores[i]==bestScore&&gaps[i]>gap)){best=sites[i];bestScore=scores[i];gap=gaps[i];}
            return best;
        }

        void GenerateSphere(int[] sx,int[] sy)
        {
            if(IsEarth){BuildEarth();if(ChooseEarthStarts(sx,sy))return;flatStartSeed=seed;FlatStarts(sx.Length,Width,Height,sx,sy);return;}
            for(int attempt=0;attempt<8;attempt++)
            {
                int s=seed*7919+attempt*104729+12345;
                BuildClimateWorld(s);if(mapType==4)SmallSeasToLakes(Math.Max(6,tiles.Length/60));RockyCoastsNeedOcean();
                if(ChooseSphereStarts(sx,sy,attempt==7))return;
            }
            flatStartSeed=seed;FlatStarts(sx.Length,Width,Height,sx,sy);// no world of the eight had room (not known to happen): spread them evenly, never all on tile 0,0 (ChatGPT's review)
        }
    }
}
namespace ParadigmRealm {
public partial class World {
 // Natural rivers on the home world (owner request, 9 Nov 2026): a river tile is drawn joined only to the tile it flows into and
 // to the streams that feed it, never to every river tile beside it, so channels branch like a real drainage tree and never form
 // loops or a mesh. Each river system is traced back from its mouth (a river tile beside the sea or a lake). Parallel worlds keep
 // the old look (every neighbouring river joined). Bits follow HexDi/HexDj on hex maps, else north, east, south, west.
 [NonSerialized] Dictionary<int,int> riverLinks,riverDown,riverFlow;[NonSerialized] int riverLinksCount=-1,riverLinksTurn=-1;
 public int RiverLinks(Tile t){
  if(t==null||t.terrain!=7||t.realm!=0)return -1;
  if(riverLinks!=null&&riverLinksTurn==turn){int hit;return riverLinks.TryGetValue(t.y*Width+t.x,out hit)?hit:0;}
  int count=0;foreach(var x in tiles)if(x.terrain==7&&x.realm==0)count++;riverLinksTurn=turn;
  if(riverLinks==null||riverLinksCount!=count){BuildRiverLinks();riverLinksCount=count;}
  int m;return riverLinks.TryGetValue(t.y*Width+t.x,out m)?m:0;
 }
 // The side a river tile's water leaves by (-1 if it has none) and how many tiles of river drain through it (owner report,
 // 11 Nov 2026: channels join as real rivers do; PixelArt.RiverChannel).
 public void ResetRiverLinks(){riverLinks=null;}
 public int RiverDown(Tile t){if(RiverLinks(t)<0||riverDown==null)return -1;int d;return riverDown.TryGetValue(t.y*Width+t.x,out d)?d:-1;}
 public int RiverFlow(Tile t){if(RiverLinks(t)<0||riverFlow==null)return 1;int f;return riverFlow.TryGetValue(t.y*Width+t.x,out f)?f:1;}
 int[] RiverDi(){return hexGrid?HexDi:new[]{0,1,0,-1};}int[] RiverDj(){return hexGrid?HexDj:new[]{-1,0,1,0};}
 int Opposite(int k){return hexGrid?(k+3)%6:(k+2)%4;}
 void BuildRiverLinks(){
  riverLinks=new Dictionary<int,int>();riverDown=new Dictionary<int,int>();riverFlow=new Dictionary<int,int>();var order=new List<int>();var di=RiverDi();var dj=RiverDj();int dirs=di.Length;var visited=new HashSet<int>();
  var rivers=new List<Tile>();foreach(var x in tiles)if(x.terrain==7&&x.realm==0)rivers.Add(x);
  // Mouths first: each joins one neighbouring sea tile. Lakes come second (11 Nov 2026): a river that runs from a lake to the sea is
  // traced whole from the sea and the lake feeds its head; it used to be traced from both ends and left broken where they met.
  var queue=new Queue<Tile>();System.Action<Queue<Tile>> spread=null;
  for(int pass=0;pass<2;pass++){foreach(var r in rivers){if(visited.Contains(r.y*Width+r.x))continue;for(int k=0;k<dirs;k++){var n=Step(r.x,r.y,di[k],dj[k]);if(n!=null&&IsWater(n.terrain)&&n.terrain!=7&&(n.terrain==6)==(pass==1)){int cell=r.y*Width+r.x;riverLinks[cell]=1<<k;riverDown[cell]=k;order.Add(cell);visited.Add(cell);queue.Enqueue(r);break;}}}
  spread=q=>{while(q.Count>0){var c=q.Dequeue();for(int k=0;k<dirs;k++){var n=Step(c.x,c.y,di[k],dj[k]);if(n==null||n.terrain!=7||n.realm!=0)continue;int nc=n.y*Width+n.x;if(visited.Contains(nc))continue;visited.Add(nc);
   int cc=c.y*Width+c.x,m;riverLinks.TryGetValue(cc,out m);riverLinks[cc]=m|(1<<k);riverLinks.TryGetValue(nc,out m);riverLinks[nc]=m|(1<<Opposite(k));riverDown[nc]=Opposite(k);order.Add(nc);q.Enqueue(n);}}};
  spread(queue);
   // A headwater tile beside a lake is fed by it.
   if(pass==0)foreach(var r in rivers){int cell=r.y*Width+r.x,m,d;if(!riverLinks.TryGetValue(cell,out m)||!riverDown.TryGetValue(cell,out d)||m!=1<<d)continue;for(int k=0;k<dirs;k++){var n=Step(r.x,r.y,di[k],dj[k]);if(k!=d&&n!=null&&n.terrain==6){riverLinks[cell]=m|(1<<k);break;}}}
  }
  // Any river system with no mouth (it ends inland) is traced from one end.
  foreach(var r in rivers){int cell=r.y*Width+r.x;if(visited.Contains(cell))continue;visited.Add(cell);riverLinks[cell]=0;order.Add(cell);var q=new Queue<Tile>();q.Enqueue(r);spread(q);}
  // How much water each tile carries: itself and every tile upstream of it. Tiles were reached mouth first, so going back through
  // them adds each one's water to the tile it flows into.
  foreach(int cell in order)riverFlow[cell]=1;
  for(int i=order.Count-1;i>=0;i--){int cell=order[i],d;if(!riverDown.TryGetValue(cell,out d))continue;var to=Step(cell%Width,cell/Width,di[d],dj[d]);if(to==null||to.terrain!=7)continue;int tc=to.y*Width+to.x,f;if(riverFlow.TryGetValue(tc,out f))riverFlow[tc]=f+riverFlow[cell];}
 }
}
}
