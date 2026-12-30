using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ParadigmRealm
{
    // Development aid only. Launching the game with "-autoShot <folder>" starts a fixed-seed new game, founds the capital,
    // saves screenshots of the map, a selected unit, the city screen and the economy screen, then quits.
    // Without that argument nothing here runs.
    public partial class RealmGame
    {
        void Start()
        {
            var args=Environment.GetCommandLineArgs();int i;
            // "-freezeTest": stalls the main thread for 6 s once the menu is up, to prove the freeze recorder (FreezeWatch) reports it, then quits.
            if(Array.IndexOf(args,"-freezeTest")>=0){StartCoroutine(FreezeTest());}
            // A test run keeps its saves and autosaves in its own output folder, never among the player's saved games.
            foreach(string probe in new[]{"-autoShot","-frameProbe","-inputProbe","-flickerProbe","-walkProbe","-dipShot","-mapShot","-lookShot","-dimShot","-speciesShot","-hudShot","-valleyShot"}){i=Array.IndexOf(args,probe);if(i>=0&&i+1<args.Length){probeFolder=autoSaveFolder=args[i+1];Directory.CreateDirectory(probeFolder);Application.runInBackground=true;}}// a test run carries on behind another window (27 Nov 2026: it stalled while the owner played)
            i=Array.IndexOf(args,"-autoShot");
            if(i>=0&&i+1<args.Length)StartCoroutine(AutoShot(args[i+1]));
            i=Array.IndexOf(args,"-frameProbe");if(i>=0&&i+1<args.Length)StartCoroutine(FrameProbe(args[i+1],i+2<args.Length?int.Parse(args[i+2]):4,i+3<args.Length?int.Parse(args[i+3]):120));
            i=Array.IndexOf(args,"-unitProbe");if(i>=0&&i+2<args.Length)StartCoroutine(UnitProbe(args[i+1],args[i+2]));
            i=Array.IndexOf(args,"-routeProbe");if(i>=0&&i+1<args.Length)StartCoroutine(RouteProbe(args[i+1]));
            i=Array.IndexOf(args,"-earthProbe");if(i>=0&&i+1<args.Length){try{EarthChecks.Probe(args[i+1]);}catch(Exception e){Debug.LogException(e);}Application.Quit();return;}
            i=Array.IndexOf(args,"-warProbe");if(i>=0&&i+1<args.Length){Directory.CreateDirectory(args[i+1]);int st=Array.IndexOf(args,"-soakTurns"),sg=Array.IndexOf(args,"-soakGame"),n=200,only=-1;if(st>=0&&st+1<args.Length)int.TryParse(args[st+1],out n);if(sg>=0&&sg+1<args.Length)int.TryParse(args[sg+1],out only);StartCoroutine(WarProbe(args[i+1],n,only));}/* rival wars (WarProbe.cs) */ i=Array.IndexOf(args,"-soak");if(i>=0&&i+1<args.Length){Directory.CreateDirectory(args[i+1]);int st=Array.IndexOf(args,"-soakTurns"),sg=Array.IndexOf(args,"-soakGame"),ss=Array.IndexOf(args,"-soakShift"),n=150,only=-1;if(ss>=0&&ss+1<args.Length)int.TryParse(args[ss+1],out Soak.Shift);if(st>=0&&st+1<args.Length)int.TryParse(args[st+1],out n);if(sg>=0&&sg+1<args.Length)int.TryParse(args[sg+1],out only);StartCoroutine(SoakProbe(args[i+1],n,only));}
            i=Array.IndexOf(args,"-traceFlat");if(i>=0&&i+1<args.Length){Directory.CreateDirectory(args[i+1]);StartCoroutine(TraceFlat(args[i+1]));}
            i=Array.IndexOf(args,"-fullChecks");if(i>=0&&i+1<args.Length){Directory.CreateDirectory(args[i+1]);StartCoroutine(FullChecksProbe(args[i+1]));}
            i=Array.IndexOf(args,"-oldWorldCensus");if(i>=0&&i+1<args.Length){Directory.CreateDirectory(args[i+1]);StartCoroutine(OldWorldCensus(args[i+1]));}
            i=Array.IndexOf(args,"-startProbe");if(i>=0&&i+1<args.Length){Directory.CreateDirectory(args[i+1]);StartCoroutine(StartProbe(args[i+1]));}
            i=Array.IndexOf(args,"-ruleChecks");if(i>=0&&i+1<args.Length){Directory.CreateDirectory(args[i+1]);StartCoroutine(RuleChecksProbe(args[i+1]));}
            i=Array.IndexOf(args,"-pageProbe");if(i>=0&&i+2<args.Length){probeFolder=autoSaveFolder=args[i+2];Directory.CreateDirectory(probeFolder);StartCoroutine(PageProbe(args[i+1],args[i+2]));}
            i=Array.IndexOf(args,"-goldProbe");if(i>=0&&i+2<args.Length){probeFolder=autoSaveFolder=args[i+2];Directory.CreateDirectory(probeFolder);StartCoroutine(GoldProbe(args[i+1],args[i+2]));}
            i=Array.IndexOf(args,"-nightProbe");if(i>=0&&i+2<args.Length){probeFolder=autoSaveFolder=args[i+2];Directory.CreateDirectory(probeFolder);StartCoroutine(NightProbe(args[i+1],args[i+2]));}
            i=Array.IndexOf(args,"-turnProbe");if(i>=0&&i+2<args.Length){probeFolder=autoSaveFolder=args[i+2];Directory.CreateDirectory(probeFolder);StartCoroutine(TurnProbe(args[i+1],args[i+2]));}
            i=Array.IndexOf(args,"-lifeShot");if(i>=0&&i+1<args.Length)StartCoroutine(LifeShot(args[i+1]));
            i=Array.IndexOf(args,"-inputProbe");if(i>=0&&i+1<args.Length)StartCoroutine(InputProbeRun(args[i+1]));
            i=Array.IndexOf(args,"-flickerProbe");if(i>=0&&i+1<args.Length)StartCoroutine(FlickerProbe(args[i+1]));
            i=Array.IndexOf(args,"-walkProbe");if(i>=0&&i+1<args.Length)StartCoroutine(WalkProbe(args[i+1]));
            i=Array.IndexOf(args,"-dipShot");if(i>=0&&i+1<args.Length)StartCoroutine(DipShot(args[i+1]));
            i=Array.IndexOf(args,"-mapShot");if(i>=0&&i+1<args.Length)StartCoroutine(MapShot(args[i+1]));
            i=Array.IndexOf(args,"-lookShot");if(i>=0&&i+1<args.Length)StartCoroutine(LookShot(args[i+1]));
            i=Array.IndexOf(args,"-dimShot");if(i>=0&&i+1<args.Length)StartCoroutine(DimShot(args[i+1]));
            i=Array.IndexOf(args,"-speciesShot");if(i>=0&&i+1<args.Length)StartCoroutine(SpeciesShot(args[i+1]));
            i=Array.IndexOf(args,"-hudShot");if(i>=0&&i+1<args.Length)StartCoroutine(HudShot(args[i+1]));
            // "-granary": opens the First Granary scenario at once (a capital that cannot feed itself; Beliefs & Traditions, 23 Nov 2026).
            i=Array.IndexOf(args,"-valleyTalk");if(i>=0){string variant=i+1<args.Length&&!args[i+1].StartsWith("-")?args[i+1]:"lasting";string scenario=System.IO.Path.Combine(Application.temporaryCachePath,"valley-talk.json");System.IO.File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario(variant)));LoadFile(scenario);activeSavePath=null;guide=false;tutorialOn=false;tutorialStep=-1;var ford=world.tiles.Where(t=>world.units.Any(u=>u.owner==1&&u.type==3&&world.Distance(u.x,u.y,t.x,t.y)==1)&&world.units.Any(u=>u.owner==0&&u.type==0&&world.Distance(u.x,u.y,t.x,t.y)==2)).FirstOrDefault();if(ford!=null)FocusTile(ford.x,ford.y);status="The valley ("+variant+"): end the turn and see whether your neighbour calls.";}
            i=Array.IndexOf(args,"-woodland");if(i>=0){string scenario=System.IO.Path.Combine(Application.temporaryCachePath,"woodland-scenario.json");System.IO.File.WriteAllText(scenario,JsonUtility.ToJson(World.WoodlandScenario()));LoadFile(scenario);activeSavePath=null;guide=false;tutorialOn=false;tutorialStep=-1;var ws=world.WoodlandSite();if(ws!=null)FocusTile(ws.x,ws.y);status="The woodland: click the woods your Scout stands in.";}
            i=Array.IndexOf(args,"-granary");if(i>=0){string scenario=System.IO.Path.Combine(Application.temporaryCachePath,"granary-scenario.json");System.IO.File.WriteAllText(scenario,JsonUtility.ToJson(World.GranaryScenario()));LoadFile(scenario);activeSavePath=null;guide=false;tutorialOn=false;tutorialStep=-1;status="The First Granary: end the turn twice.";}
            // "-valley": opens the river valley of the living countryside (Valley.cs, 26 Nov 2026); "-valley awaken" with its gateway stirring.
            i=Array.IndexOf(args,"-valley");if(i>=0)OpenValley(i+1<args.Length&&args[i+1]=="awaken");
            i=Array.IndexOf(args,"-valleyShot");if(i>=0&&i+1<args.Length)StartCoroutine(ValleyShot(args[i+1]));
            i=Array.IndexOf(args,"-resourceGallery");if(i>=0&&i+1<args.Length)StartCoroutine(ResourceGalleryRun(args[i+1]));
            i=Array.IndexOf(args,"-spriteCompare");if(i>=0&&i+1<args.Length)StartCoroutine(SpriteCompareRun(args[i+1]));
            i=Array.IndexOf(args,"-listCivs");if(i>=0&&i+1<args.Length)StartCoroutine(ListCivs(args[i+1]));
        }
        // Development aid: "-mapShot <folder>" starts a fixed game with the whole home world found and saves close views of a river
        // mouth, a farm and a fort on a river, hills, a volcano with a unit on it, sealed and open gateways, resources on land
        // not in view, and a city plate with its hover note, then quits.
        bool plateHoverProbe;
        // A shot of the map alone: any story panel, first-contact talk or message the test game raised is closed first.
        IEnumerator CleanShot(string folder,string name){for(int k=0;k<3;k++){gateScene=null;detailsScreen="";diplomacyChooser=false;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();world.researchPrompts.Clear();world.buildPrompts.Clear();yield return null;}yield return Shot(folder,name);}
        // Development aid: "-lookShot <folder>" photographs the owner's requests of 11 Nov 2026: river junctions, gateways in jungle,
        // forest, desert and snow, smaller ruins, the village camp, resources behind trees and under units, guard pictures, roads of
        // all six ages and painted grassland. Then quits.
        IEnumerator LookShot(string folder)
        {
            Directory.CreateDirectory(folder);yield return Frames(5);
            seedText="421";mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;
            var founder=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);var home=founder!=null?world.Found(founder):null;
            if(world.gatesFound==null)world.gatesFound=new System.Collections.Generic.List<int>();foreach(var g in world.tiles.Where(t=>t.gateLink>0)){int cell=g.y*world.Width+g.x;if(!world.gatesFound.Contains(cell))world.gatesFound.Add(cell);}
            foreach(var t in world.tiles)if(t.realm==0)t.seen=true;for(int k=0;k<world.nations[0].tech.Length;k++)world.nations[0].tech[k]=true;world.tech=world.nations[0].tech;yield return Frames(3);
            var log=new System.Text.StringBuilder();int[] di=world.Hex?World.HexDi:new[]{0,1,0,-1},dj=world.Hex?World.HexDj:new[]{-1,0,1,0};
            Func<int,int> bits=m=>{int n=0;for(int k=0;k<6;k++)if(m>0&&(m&(1<<k))!=0)n++;return n;};
            // River junctions: the largest rivers where two streams meet, and a river beside a lake.
            // This map's rivers are short, so two tributaries are dug into the longest ones for the pictures.
            {Func<Tile,Tile,bool> clear=(q,but)=>q!=null&&q.realm==0&&!PixelArt.IsWater(q.terrain)&&q.terrain!=7&&q.gateLink==0&&!world.cities.Any(c=>c.x==q.x&&c.y==q.y)&&Enumerable.Range(0,di.Length).All(k=>{var z=world.Step(q.x,q.y,di[k],dj[k]);return z==null||z==but||z.terrain!=7&&!PixelArt.IsWater(z.terrain);});int dug=0;
             foreach(var trunk in world.tiles.Where(t=>t.realm==0&&t.terrain==7&&world.RiverDown(t)>=0).OrderByDescending(t=>world.RiverFlow(t)).ToList()){if(dug>=2)break;
                 for(int k=0;k<di.Length;k++){var a=world.Step(trunk.x,trunk.y,di[k],dj[k]);if(!clear(a,trunk))continue;Tile b=null;for(int k2=0;k2<di.Length&&b==null;k2++){var z=world.Step(a.x,a.y,di[k2],dj[k2]);if(z!=trunk&&clear(z,a))b=z;}if(b==null)continue;a.terrain=7;b.terrain=7;dug++;break;}}
             world.ResetRiverLinks();log.AppendLine("tributaries dug for the pictures: "+dug);}
            {var rivers=world.tiles.Where(t=>t.realm==0&&t.terrain==7).ToList();var joins=rivers.Where(t=>bits(world.RiverLinks(t))>=3).OrderByDescending(t=>world.RiverFlow(t)).Take(3).ToList();
             log.AppendLine("river tiles "+rivers.Count+", junctions "+rivers.Count(t=>bits(world.RiverLinks(t))>=3)+", largest flow "+(rivers.Count>0?rivers.Max(t=>world.RiverFlow(t)):0)+", without outflow "+rivers.Count(t=>world.RiverDown(t)<0));
             int n=0;foreach(var j in joins){isoWidth=128;FocusTile(j.x,j.y);yield return CleanShot(folder,"1-river-junction-"+(n++)+".bmp");}
             if(joins.Count>0){isoWidth=64;FocusTile(joins[0].x,joins[0].y);yield return CleanShot(folder,"1b-river-junction-far.bmp");}
             var outlet=rivers.FirstOrDefault(t=>Enumerable.Range(0,di.Length).Any(k=>{var q=world.Step(t.x,t.y,di[k],dj[k]);return q!=null&&q.terrain==6;}));
             if(outlet!=null){isoWidth=128;FocusTile(outlet.x,outlet.y);yield return CleanShot(folder,"1c-river-and-lake.bmp");}}
            // Gateways standing in jungle, forest, desert and snow forest.
            {var gates=world.tiles.Where(t=>t.realm==0&&t.gateLink>0).OrderBy(t=>world.GateStyle(t)).ToList();int[] lands={11,1,3,13};log.AppendLine("gateways "+gates.Count+", on rivers "+gates.Count(g=>g.terrain==7));
             for(int i=0;i<Math.Min(4,gates.Count);i++){var g=gates[i];g.terrain=lands[i];g.farm=false;g.road=false;
                 for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){var q=world.StepIn(g.x,g.y,dx,dy,2);if(q!=null&&!PixelArt.IsWater(q.terrain)&&q.terrain!=7&&!world.cities.Any(c=>c.x==q.x&&c.y==q.y))q.terrain=lands[i];}
                 isoWidth=128;FocusTile(g.x,g.y);yield return CleanShot(folder,"2-gate-land-"+lands[i]+".bmp");if(i==0){isoWidth=64;yield return CleanShot(folder,"2b-gate-jungle-far.bmp");}}
             if(gates.Count>0){world.OpenGate(gates[0]);gateScene=null;isoWidth=128;FocusTile(gates[0].x,gates[0].y);yield return CleanShot(folder,"2c-gate-open-jungle.bmp");}}
            // Ruins, the village camp, resources and guards, set out round the capital.
            if(home!=null){var spots=world.tiles.Where(t=>t.realm==0&&world.Distance(t.x,t.y,home.x,home.y)>=2&&world.Distance(t.x,t.y,home.x,home.y)<=3&&!World.IsImpassable(t.terrain)&&!PixelArt.IsWater(t.terrain)&&t.terrain!=7&&t.gateLink==0).OrderBy(t=>t.y*world.Width+t.x).ToList();
                log.AppendLine("spots round the capital "+spots.Count);
                if(spots.Count>=9){foreach(var q in spots){q.resource=0;q.village=false;q.ruin=false;}
                    spots[0].terrain=0;spots[0].ruin=true;spots[1].terrain=16;spots[1].ruin=true;spots[2].terrain=11;spots[2].ruin=true;spots[3].terrain=0;spots[3].village=true;
                    spots[4].terrain=0;spots[4].resource=3;world.Add(0,2,spots[4].x,spots[4].y);spots[5].terrain=1;spots[5].resource=2;
                    int[] types={2,7,5};for(int k=0;k<3;k++){spots[6+k].terrain=0;var guard=world.Add(0,types[k],spots[6+k].x,spots[6+k].y);guard.fortified=true;}
                    isoWidth=128;FocusTile(home.x,home.y);yield return CleanShot(folder,"3-ruins-village-resources-guards.bmp");isoWidth=64;yield return CleanShot(folder,"3b-round-the-capital-far.bmp");
                    foreach(int k in new[]{0,3,5,6}){isoWidth=128;FocusTile(spots[k].x,spots[k].y);yield return CleanShot(folder,"3c-close-"+k+".bmp");}}
                // Roads of every age: a road out of the capital with a bend and a branch.
                {var at=world.At(home.x,home.y);var line=new System.Collections.Generic.List<Tile>();int[] turns={0,0,1,0,0,5,0};Tile fork=null;
                 foreach(int d in turns){var q=world.Step(at.x,at.y,di[d%di.Length],dj[d%dj.Length]);if(q==null||PixelArt.IsWater(q.terrain)||World.IsImpassable(q.terrain))break;q.road=true;q.terrain=0;q.cleared=true;q.resource=0;line.Add(q);at=q;if(line.Count==3)fork=q;}
                 if(fork!=null){at=fork;for(int k=0;k<3;k++){var q=world.Step(at.x,at.y,di[2%di.Length],dj[2%dj.Length]);if(q==null||PixelArt.IsWater(q.terrain)||World.IsImpassable(q.terrain))break;q.road=true;q.terrain=0;q.cleared=true;q.resource=0;at=q;}}
                 log.AppendLine("road tiles laid "+line.Count);var mid=line.Count>2?line[2]:world.At(home.x,home.y);
                 for(int era=0;era<PixelArt.RoadEras;era++){roadEraProbe=era;isoWidth=128;FocusTile(mid.x,mid.y);yield return CleanShot(folder,"4-road-age-"+era+".bmp");}
                 roadEraProbe=2;isoWidth=64;yield return CleanShot(folder,"4b-road-far.bmp");roadEraProbe=-1;}}
            // On river tiles: a city built on both banks, a gateway on the bank, and a road carried over by a bridge.
            {var mid=world.tiles.Where(t=>t.realm==0&&t.terrain==7&&world.RiverDown(t)>=0&&world.RiverFlow(t)>=2&&t.gateLink==0&&bits(world.RiverLinks(t))==2&&(home==null||world.Distance(t.x,t.y,home.x,home.y)>=6)).OrderBy(t=>home==null?0:world.Distance(t.x,t.y,home.x,home.y)).ToList();
             log.AppendLine("mid-river tiles for the pictures: "+mid.Count);
             if(mid.Count>0){var site=mid[0];var settler=world.Add(0,0,site.x,site.y);var town=world.Found(settler);log.AppendLine("city on a river: "+(town!=null)+(town==null?" ("+world.FoundReason(settler)+")":""));if(town!=null){town.pop=6;isoWidth=128;FocusTile(site.x,site.y);yield return CleanShot(folder,"6-city-on-river.bmp");town.pop=12;town.walls=true;yield return CleanShot(folder,"6b-large-city-on-river.bmp");isoWidth=64;yield return CleanShot(folder,"6c-city-on-river-far.bmp");}}
             var gateOld=world.tiles.Where(t=>t.realm==0&&t.gateLink>0&&!world.GateOpen(t)).FirstOrDefault();var bank=mid.Skip(1).FirstOrDefault(t=>!world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<3));
             if(gateOld!=null&&bank!=null){var twin=world.GateTwin(gateOld);bank.gateLink=gateOld.gateLink;gateOld.gateLink=0;if(twin!=null)twin.gateLink=bank.y*world.Width+bank.x+1;world.gatesFound.Add(bank.y*world.Width+bank.x);gateScene=null;
                 isoWidth=128;FocusTile(bank.x,bank.y);yield return CleanShot(folder,"7-gate-on-river.bmp");}
             var ford=mid.Skip(2).FirstOrDefault(t=>t.gateLink==0&&(bank==null||world.Distance(t.x,t.y,bank.x,bank.y)>=4)&&!world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<2));
             if(ford!=null){int links=world.RiverLinks(ford);for(int k=0;k<di.Length;k++){if((links&(1<<k))!=0||(links&(1<<((k+di.Length/2)%di.Length)))!=0)continue;var a=world.Step(ford.x,ford.y,di[k],dj[k]);var b=world.Step(ford.x,ford.y,di[(k+di.Length/2)%di.Length],dj[(k+di.Length/2)%di.Length]);if(a==null||b==null||PixelArt.IsWater(a.terrain)||PixelArt.IsWater(b.terrain)||a.terrain==7||b.terrain==7)continue;
                 foreach(var q in new[]{a,b}){q.terrain=0;q.cleared=true;q.road=true;}ford.road=true;break;}
                 for(int era=0;era<PixelArt.RoadEras;era+=2){roadEraProbe=era;isoWidth=128;FocusTile(ford.x,ford.y);yield return CleanShot(folder,"8-bridge-age-"+era+".bmp");}roadEraProbe=-1;}}
            // A road that runs along a river for four tiles and then leaves it: it keeps to the bank.
            {Tile head=null;foreach(var t in world.tiles.Where(t=>t.realm==0&&t.terrain==7&&!t.road&&t.gateLink==0&&world.RiverDown(t)>=0).OrderByDescending(t=>world.RiverFlow(t))){var c=t;int n=0;while(n<4&&c!=null&&c.terrain==7&&!world.cities.Any(z=>z.x==c.x&&z.y==c.y)){int d=world.RiverDown(c);if(d<0)break;c=world.Step(c.x,c.y,di[d],dj[d]);n++;}if(n>=3){head=t;break;}}
             if(head!=null){var c=head;var along=new System.Collections.Generic.List<Tile>();for(int n=0;n<4&&c!=null&&c.terrain==7;n++){c.road=true;c.farm=false;along.Add(c);int d=world.RiverDown(c);if(d<0)break;c=world.Step(c.x,c.y,di[d],dj[d]);}
                 for(int k=0;k<di.Length;k++){var side=world.Step(head.x,head.y,di[k],dj[k]);if(side!=null&&side.terrain!=7&&!PixelArt.IsWater(side.terrain)&&!World.IsImpassable(side.terrain)&&along.All(a=>a==head||world.Distance(a.x,a.y,side.x,side.y)>1)){side.road=true;side.terrain=0;side.cleared=true;break;}}
                 log.AppendLine("road laid along the river: "+along.Count+" tiles");var mid=along[along.Count/2];
                 foreach(int era in new[]{1,4}){roadEraProbe=era;isoWidth=128;FocusTile(mid.x,mid.y);yield return CleanShot(folder,"9-road-along-river-age-"+era+".bmp");}roadEraProbe=-1;}}
            // Grassland.
            {var meadow=world.tiles.Where(t=>t.realm==0&&t.terrain==0).OrderByDescending(t=>{int n=0;for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){var q=world.StepIn(t.x,t.y,dx,dy,2);if(q!=null&&q.terrain==0)n++;}return n;}).ThenBy(t=>t.y*world.Width+t.x).FirstOrDefault();
             if(meadow!=null){isoWidth=128;FocusTile(meadow.x,meadow.y);yield return CleanShot(folder,"5-grassland.bmp");isoWidth=64;yield return CleanShot(folder,"5b-grassland-far.bmp");}}
            File.WriteAllText(Path.Combine(folder,"look.txt"),log.ToString());Application.Quit();
        }
        // Development aid: "-dimShot <folder>" plays the dimensional loop with the rules themselves (found a gateway, read it, plant a
        // colony, run some turns) and photographs the Gates and colonies screen, the gateway panel and the colony on the map.
        IEnumerator DimShot(string folder)
        {
            Directory.CreateDirectory(folder);yield return Frames(5);
            seedText="421";mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;
            var founder=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);var home=founder!=null?world.Found(founder):null;var log=new System.Text.StringBuilder();log.AppendLine("dimension rules on: "+world.dimensionRules);
            if(world.gatesFound==null)world.gatesFound=new System.Collections.Generic.List<int>();foreach(var g in world.HomeGates()){int cell=g.y*world.Width+g.x;if(!world.gatesFound.Contains(cell))world.gatesFound.Add(cell);g.seen=true;}
            foreach(var g in world.HomeGates())log.AppendLine(World.GateStyleNames[world.GateStyle(g)]+" to "+World.RealmNames[world.GateRealm(g)]+": "+GateCondition.Names[world.ConditionOf(g)]+"; "+world.GateSchedule(g));
            world.gold=600;world.nations[0].gold=600;world.nations[0].influence=80;foreach(string id in new[]{"agriculture","bronze","writing","wheel"})world.nations[0].tech[TechnologyCatalog.Index(id)]=true;world.tech=world.nations[0].tech;
            for(int o=1;o<world.civCount;o++){world.met[o]=true;world.AddOpinion(o,0,OpinionMods.Dealings,30);}world.newContacts.Clear();
            var cyc=world.HomeGates().First(g=>world.ConditionOf(g)==GateCondition.Cycling);var dormant=world.HomeGates().First(g=>world.ConditionOf(g)==GateCondition.Dormant);
            // The gateway panel: unread, then read by a scout standing on it.
            var reader=world.Add(0,3,dormant.x,dormant.y);OpenGatePanel(dormant);yield return Shot(folder,"1-gate-panel-dormant-unread.bmp");world.GateExpeditionTurn();world.GateExpeditionTurn();if(world.gateNotices!=null)world.gateNotices.Clear();
            OpenGatePanel(dormant);yield return Shot(folder,"2-gate-panel-dormant-read.bmp");OpenGatePanel(cyc);yield return Shot(folder,"3-gate-panel-cycling.bmp");gatePanel=null;
            // A colony beyond the cycling gateway, a foothold beside it, and a few turns of supply.
            world.StudyOfForShot(0,cyc);world.OpenGate(cyc);gateScene=null;var far=world.GateTwin(cyc);foreach(var t in world.tiles)if(t.realm==far.realm&&world.Distance(t.x,t.y,far.x,far.y)<=9)t.seen=true;
            var sites=world.ColonySites(0,far.realm);log.AppendLine("colony sites near the far gate: "+sites.Count);
            if(sites.Count>0){var settler=world.Add(0,0,sites[0].x,sites[0].y);settler.moves=4;world.Found(settler,"Emberwatch");}
            sites=world.ColonySites(0,far.realm);if(sites.Count>0){var scout=world.Add(0,3,sites[0].x,sites[0].y);scout.moves=4;world.FoundColony(scout);}
            world.StudyDiscovery(0,DimensionFamily.Ember,AdaptationCatalog.BankedEmbers);world.SetAdaptationFunding(0,DimensionFamily.Ember,1);
            for(int k=0;k<4;k++){world.EndTurn();yield return null;}world.researchPrompts.Clear();world.buildPrompts.Clear();world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();gateScene=null;
            foreach(var c in world.ColoniesOf(0))log.AppendLine(c.name+": level "+c.level+", stock "+c.stock+", sent "+c.shipShields+" production, home "+(world.ColonyHome(c)==null?"none":world.ColonyHome(c).name));
            log.AppendLine("known Ember discoveries: "+(world.AdaptationOf(0,DimensionFamily.Ember)==null?0:world.AdaptationOf(0,DimensionFamily.Ember).known.Count));
            for(int tab=0;tab<5;tab++){detailsScreen="Dimensions";dimensionTab=tab;yield return Frames(3);yield return Shot(folder,"4-screen-"+tab+"-"+DimensionTabs[tab].ToLower().Replace(' ','-')+".bmp");}detailsScreen="";
            var first=world.ColoniesOf(0).FirstOrDefault();if(first!=null){isoWidth=128;FocusTile(first.x,first.y);yield return CleanShot(folder,"5-colony-on-map.bmp");isoWidth=64;yield return CleanShot(folder,"5b-colony-far.bmp");}
            // The city's building list with the gateway project in it.
            if(home!=null){var near=world.tiles.Where(t=>t.realm==0&&t.gateLink==0&&world.Distance(t.x,t.y,dormant.x,dormant.y)==2&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)).FirstOrDefault();var probeGate=world.HomeGates().FirstOrDefault(g=>!world.GateSteady(g)&&(world.StudyOf(0,g)==null||!world.StudyOf(0,g).known));
                if(probeGate!=null){near=world.tiles.Where(t=>t.realm==0&&t.gateLink==0&&world.Distance(t.x,t.y,probeGate.x,probeGate.y)==2&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)).FirstOrDefault();if(near!=null){home.x=near.x;home.y=near.y;world.RebuildTerritory();}}
                log.AppendLine("Investigate Gateway offered in "+home.name+": "+world.TechAllows(home,World.InvestigateProject)+" ("+world.BuildReason(home,World.InvestigateProject)+"), cost "+world.CostFor(home,World.InvestigateProject));Probe("a city near an unread gateway is offered the investigation",world.TechAllows(home,World.InvestigateProject));
                cityId=home.id;selected=-1;cityScreen=true;yield return Frames(3);yield return Shot(folder,"6-city-with-gateway-project.bmp");cityScreen=false;}
            Probe("the game is valid after the dimensional loop",world.Valid());File.WriteAllText(Path.Combine(folder,"dimensions.txt"),log.ToString());Application.Quit();
        }
        // Development aid: "-speciesShot <folder>" starts a game with ten peoples in each of the seven worlds and photographs, for
        // each world, a native city with that species' archer, mounted soldier, siege engine, warrior, settler and worker beside it, and the Legends page of one
        // of its peoples with the leader's portrait.
        IEnumerator SpeciesShot(string folder)
        {
            Directory.CreateDirectory(folder);yield return Frames(5);
            seedText="421";mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;setupPeoples=10;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;
            var founder=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(founder!=null)world.Found(founder);var log=new System.Text.StringBuilder();log.AppendLine("worlds: "+world.RealmsHere+", nations: "+world.civCount);
            if(world.gatesFound==null)world.gatesFound=new System.Collections.Generic.List<int>();
            for(int r=1;r<=world.RealmsHere;r++)
            {
                var peoples=Enumerable.Range(0,world.civCount).Where(o=>world.IsNativeNation(o)&&CivilisationCatalog.NativeRealm(world.nations[o].civ)==r).ToList();log.AppendLine(World.RealmNames[r]+": "+string.Join(", ",peoples.Select(o=>world.NationName(o)+" ["+SpeciesPeoples.ArtOf(world.nations[o].civ)+"]").ToArray()));
                if(peoples.Count==0)continue;foreach(var t in world.tiles)if(t.realm==r)t.seen=true;
                foreach(var g in world.tiles.Where(t=>t.gateLink>0&&(t.realm==r||t.realm==0&&world.GateRealm(t)==r))){g.seen=true;if(g.realm==0&&!world.gatesFound.Contains(g.y*world.Width+g.x))world.gatesFound.Add(g.y*world.Width+g.x);}
                int shown=0;foreach(int o in peoples.Take(r==3||r==6?4:1))
                {
                    var city=world.cities.FirstOrDefault(c=>c.owner==o);if(city==null)continue;world.met[o]=true;world.nations[o].intel=2;int type=0;
                    int[] kinds={4,8,9,2,0,1};for(int dy=-1;dy<=1&&type<kinds.Length;dy++)for(int dx=-1;dx<=1&&type<kinds.Length;dx++){var n=world.Step(city.x,city.y,dx,dy);if(n==null||n.realm!=r||(dx==0&&dy==0)||PixelArt.IsWater(n.terrain)||World.IsImpassable(n.terrain)||world.units.Any(u=>u.x==n.x&&u.y==n.y)||world.cities.Any(c=>c.x==n.x&&c.y==n.y))continue;world.Add(o,kinds[type],n.x,n.y);type++;}
                    Tile watch=null;for(int ring=2;ring<=3&&watch==null;ring++)for(int dy=-ring;dy<=ring&&watch==null;dy++)for(int dx=-ring;dx<=ring&&watch==null;dx++){var n=world.StepIn(city.x,city.y,dx,dy,ring);if(n!=null&&n.realm==r&&world.Distance(n.x,n.y,city.x,city.y)==ring&&!PixelArt.IsWater(n.terrain)&&!World.IsImpassable(n.terrain)&&!world.units.Any(u=>u.x==n.x&&u.y==n.y))watch=n;}
                    if(watch!=null)world.Add(0,3,watch.x,watch.y);world.Reveal();world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();
                    isoWidth=128;FocusTile(city.x,city.y);yield return CleanShot(folder,"world-"+r+"-units-"+(shown++)+".bmp");
                }
                world.newContacts.Clear();legendsOpen=true;legendsWorld=r;legendsPeople=world.nations[peoples[0]].civ;detailsScreen="Atlas";yield return Frames(3);yield return Shot(folder,"world-"+r+"-legend.bmp");legendsPeople=-1;legendsOpen=false;detailsScreen="";
            }
            Probe("the game with seven peopled worlds is valid",world.Valid());var sw=System.Diagnostics.Stopwatch.StartNew();world.EndTurn();log.AppendLine("one end of turn with "+world.civCount+" nations: "+sw.ElapsedMilliseconds+" ms");
            File.WriteAllText(Path.Combine(folder,"species.txt"),log.ToString());Application.Quit();
        }
        IEnumerator MapShot(string folder)
        {
            Directory.CreateDirectory(folder);yield return Frames(5);
            seedText="421";mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;
            var founder=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);var home=founder!=null?world.Found(founder):null;
            // Every gateway counts as already found, so its story panel does not open over the pictures.
            if(world.gatesFound==null)world.gatesFound=new System.Collections.Generic.List<int>();foreach(var g in world.tiles.Where(t=>t.gateLink>0)){int cell=g.y*world.Width+g.x;if(!world.gatesFound.Contains(cell))world.gatesFound.Add(cell);}
            foreach(var t in world.tiles)if(t.realm==0)t.seen=true;yield return Frames(3);gateScene=null;foreach(string id in new[]{"agriculture","iron","bronze","horseback","currency","sailing"})world.nations[0].tech[TechnologyCatalog.Index(id)]=true;world.tech=world.nations[0].tech;
            if(world.rivalCalls!=null)world.rivalCalls.Clear();world.newContacts.Clear();world.researchPrompts.Clear();world.buildPrompts.Clear();
            var log=new System.Text.StringBuilder();int[] di=world.Hex?World.HexDi:new[]{0,1,0,-1},dj=world.Hex?World.HexDj:new[]{-1,0,1,0};
            Func<Tile,bool> sea=t=>t!=null&&PixelArt.IsWater(t.terrain);
            // Resources on land that is known but not in view, beside resources in view around the capital.
            if(home!=null){var far=world.tiles.Where(t=>t.realm==0&&t.resource>0&&!World.IsSeaResource(t.resource)&&!world.Visible(t.x,t.y)&&world.Distance(t.x,t.y,home.x,home.y)<=9).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y)).FirstOrDefault();
                if(far==null){far=world.tiles.Where(t=>t.realm==0&&!World.IsImpassable(t.terrain)&&!world.Visible(t.x,t.y)).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y)).FirstOrDefault();if(far!=null){far.resource=2;foreach(int k in new[]{0,2,4}){var n=world.Step(far.x,far.y,di[k%di.Length],dj[k%dj.Length]);if(n!=null&&!World.IsImpassable(n.terrain)&&!world.Visible(n.x,n.y))n.resource=1+k;}}}
                log.AppendLine("resource probe: "+(far==null?"no unseen land":"unseen tile "+far.x+","+far.y));
                foreach(var n in world.tiles.Where(t=>t.realm==0&&world.Distance(t.x,t.y,home.x,home.y)<=2&&!World.IsImpassable(t.terrain)&&t.resource==0).Take(3))n.resource=1+(n.x%4);
                if(far!=null){isoWidth=96;FocusTile((far.x+home.x)/2,(far.y+home.y)/2);yield return CleanShot(folder,"6-resources.bmp");log.AppendLine("nearest unseen resource "+world.Distance(far.x,far.y,home.x,home.y)+" tiles from home");}
                // The city plate with its hover note.
                home.buildingProject=0;isoWidth=128;FocusTile(home.x,home.y);plateHoverProbe=true;yield return CleanShot(folder,"7-city-hover.bmp");plateHoverProbe=false;}
            // The rest is photographed in full view: with every technology the whole home world is watched.
            for(int k=0;k<world.nations[0].tech.Length;k++)world.nations[0].tech[k]=true;world.tech=world.nations[0].tech;yield return Frames(3);
            // River mouths: the two river tiles nearest home that touch the sea.
            var mouths=world.tiles.Where(t=>t.realm==0&&t.terrain==7&&Enumerable.Range(0,di.Length).Any(k=>sea(world.Step(t.x,t.y,di[k],dj[k])))).OrderBy(t=>home==null?0:world.Distance(t.x,t.y,home.x,home.y)).Take(3).ToList();
            log.AppendLine("river mouths found: "+mouths.Count);int shot=0;
            foreach(var m in mouths){isoWidth=128;FocusTile(m.x,m.y);yield return CleanShot(folder,"1-river-mouth-"+(shot++)+".bmp");}
            // A farm and a fort on river tiles a little upstream of the first mouth.
            if(mouths.Count>0){var river=world.tiles.Where(t=>t.realm==0&&t.terrain==7&&!mouths.Contains(t)).OrderBy(t=>world.Distance(t.x,t.y,mouths[0].x,mouths[0].y)).Take(4).ToList();
                for(int k=0;k<river.Count;k++){if(k==1)river[k].fort=true;else river[k].farm=true;if(k==2)river[k].resource=1;if(k==3)river[k].village=true;river[k].owner=0;}
                if(river.Count>0){isoWidth=128;FocusTile(river[0].x,river[0].y);yield return CleanShot(folder,"2-farm-on-river.bmp");isoWidth=64;yield return CleanShot(folder,"2b-farm-on-river-far.bmp");}}
            // Hills.
            {var hill=world.tiles.Where(t=>t.realm==0&&t.terrain==2).OrderByDescending(t=>Enumerable.Range(0,di.Length).Count(k=>{var n=world.Step(t.x,t.y,di[k],dj[k]);return n!=null&&n.terrain==2;})).ThenBy(t=>t.y*world.Width+t.x).FirstOrDefault();
                if(hill!=null){isoWidth=128;FocusTile(hill.x,hill.y);yield return CleanShot(folder,"3-hills.bmp");isoWidth=64;yield return CleanShot(folder,"3b-hills-far.bmp");}}
            // A volcano with a unit that has just walked onto it.
            {var volcano=world.tiles.FirstOrDefault(t=>t.realm==0&&t.terrain==17);if(volcano==null&&home!=null){volcano=world.Step(home.x,home.y,2,0);if(volcano!=null)volcano.terrain=17;}
                if(volcano!=null){var from=Enumerable.Range(0,di.Length).Select(k=>world.Step(volcano.x,volcano.y,di[k],dj[k])).FirstOrDefault(n=>n!=null&&!World.IsImpassable(n.terrain)&&n.terrain!=17);
                    if(from!=null){var walker=world.Add(0,2,from.x,from.y);walker.moves=9;bool moved=world.Move(walker,volcano.x,volcano.y);log.AppendLine("unit onto volcano: moved "+moved+", health "+walker.hp+" of 10");Probe("a volcano burns a unit that walks onto it",moved&&walker.hp==10-World.VolcanoDamage);selected=walker.id;}
                    isoWidth=128;FocusTile(volcano.x,volcano.y);yield return Frames(40);yield return CleanShot(folder,"4-volcano.bmp");selected=-1;}}
            // Gateways: sealed, then open.
            {var gates=world.tiles.Where(t=>t.realm==0&&t.gateLink>0).OrderBy(t=>world.GateStyle(t)).ToList();log.AppendLine("gateways: "+gates.Count+", designs "+string.Join(",",gates.Select(g=>world.GateStyle(g).ToString()).ToArray()));
                if(world.gatesFound==null)world.gatesFound=new System.Collections.Generic.List<int>();foreach(var g in gates)if(!world.gatesFound.Contains(g.y*world.Width+g.x))world.gatesFound.Add(g.y*world.Width+g.x);gateScene=null;
                int n=0;foreach(var g in gates.Take(4)){isoWidth=128;FocusTile(g.x,g.y);gateScene=null;yield return CleanShot(folder,"5-gate-sealed-"+world.GateStyle(g)+".bmp");n++;}
                foreach(var g in gates)world.OpenGate(g);gateScene=null;
                foreach(var g in gates.Take(4)){isoWidth=128;FocusTile(g.x,g.y);gateScene=null;yield return CleanShot(folder,"5-gate-open-"+world.GateStyle(g)+".bmp");}
                if(gates.Count>0){isoWidth=64;FocusTile(gates[0].x,gates[0].y);yield return CleanShot(folder,"5b-gate-far.bmp");}}
            // The gateway panel: before the seal is read, once it is read, and with work under way (a second game, gates still sealed).
            {StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;var f2=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(f2!=null)world.Found(f2);
             foreach(var g in world.tiles.Where(t=>t.gateLink>0)){int cell=g.y*world.Width+g.x;if(!world.gatesFound.Contains(cell))world.gatesFound.Add(cell);}
             for(int o=1;o<world.civCount;o++){if(world.IsNativeNation(o))continue;var s2=world.units.FirstOrDefault(u=>u.owner==o&&u.type==0);if(s2!=null)world.Found(s2);world.met[o]=true;world.AddOpinion(o,0,OpinionMods.Dealings,30);world.nations[o].gold=300;}
             world.newContacts.Clear();var door=world.tiles.Where(t=>t.realm==0&&t.gateLink>0).OrderBy(t=>world.GateNeed(t).resource).First();foreach(var t in world.tiles)if(t.realm==0&&world.Distance(t.x,t.y,door.x,door.y)<=4)t.seen=true;
             var reader=world.Add(0,3,door.x,door.y);world.Add(0,2,door.x,door.y);selected=reader.id;isoWidth=96;FocusTile(door.x,door.y);yield return CleanShot(folder,"8-gate-unit-actions.bmp");
             OpenGatePanel(door);yield return Shot(folder,"8a-gate-panel-unread.bmp");
             world.GateExpeditionTurn();world.GateExpeditionTurn();if(world.gateNotices!=null)world.gateNotices.Clear();world.gold=400;world.nations[0].gold=400;world.nations[0].faith=120;world.nations[0].influence=60;foreach(string id in new[]{"writing","bronze"})world.nations[0].tech[TechnologyCatalog.Index(id)]=true;
             OpenGatePanel(door);yield return Shot(folder,"8b-gate-panel-read.bmp");Probe("the gateway panel offers an approach once the seal is read",world.ApproachReason(0,door,GateApproach.Force)==""||world.ApproachReason(0,door,GateApproach.Stabilise)=="");
             bool begun=world.BeginApproach(0,door,GateApproach.Stabilise);log.AppendLine("stabilise begun: "+begun+" ("+world.ApproachReason(0,door,GateApproach.Stabilise)+")");yield return Shot(folder,"8c-gate-panel-under-way.bmp");world.OpenGate(door);gateScene=null;OpenGatePanel(door);yield return Shot(folder,"8d-gate-panel-open.bmp");gatePanel=null;}
            File.WriteAllText(Path.Combine(folder,"map.txt"),log.ToString());Application.Quit();
        }
        // Development aid: "-dipShot <folder>" starts a fixed game, meets every rival and saves the diplomacy screen in each of its
        // states (first meeting, agreements signed, a row's reasons, claims, a trade deal, war, the More page), then quits.
        IEnumerator DipShot(string folder)
        {
            Directory.CreateDirectory(folder);yield return Frames(5);
            seedText="421";mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;
            var founder=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(founder!=null)world.Found(founder);
            for(int o=1;o<world.civCount;o++){if(world.IsNativeNation(o))continue;world.met[o]=true;var s=world.units.FirstOrDefault(u=>u.owner==o&&u.type==0);if(s!=null)world.Found(s);}
            world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();world.gold=400;world.nations[0].gold=400;world.nations[0].influence=80;world.turn=30;
            int partner=Enumerable.Range(1,world.civCount-1).First(o=>world.met[o]);int other=Enumerable.Range(1,world.civCount-1).First(o=>world.met[o]&&o!=partner);
            foreach(var c in world.cities.Where(c=>c.owner==partner||c.owner==other))world.At(c.x,c.y).seen=true;
            detailsScreen="Diplomacy";diplomacyChooser=true;yield return Shot(folder,"1-chooser.bmp");
            diplomacyChooser=false;diplomacyPartner=partner;ResetDiplomacyUI();yield return Shot(folder,"2-first-meeting.bmp");
            // Hover the non-aggression row: the reasons for its answer.
            hoverProbe=new Vector2(900,335);yield return Shot(folder,"3-reasons.bmp");hoverProbe=null;
            world.AddOpinion(partner,0,OpinionMods.Dealings,45);world.Relation(0,partner).pacts=1<<Pacts.Borders|1<<Pacts.NonAggression|1<<Pacts.Commercial;world.SetTrust(partner,0,34);world.SetEnvoy(0,partner,true);world.GiftGold(partner);
            yield return Shot(folder,"4-agreements.bmp");
            diplomacyPartner=other;ResetDiplomacyUI();world.DeclareRival(0,other);claimsView=true;var theirs=world.cities.FirstOrDefault(c=>c.owner==other);if(theirs!=null)world.MakeClaim(0,theirs);yield return Shot(folder,"5-claims.bmp");
            claimsView=false;yield return Shot(folder,"6-rival.bmp");
            diplomacyPartner=partner;ResetDiplomacyUI();customDeal=true;giveGold="50";askPerTurn="3";yield return Shot(folder,"7-trade-deal.bmp");customDeal=false;
            diplomacyPartner=other;world.turn+=4;world.DeclareWar(0,other);if(world.rivalCalls!=null)world.rivalCalls.Clear();world.turn+=12;world.AddExhaustion(0,other,22);world.AddExhaustion(other,0,47);yield return Shot(folder,"8-war.bmp");
            diplomacyPartner=partner;diplomacyDiscuss=true;world.nations[0].tech[TechnologyCatalog.Index("writing")]=world.nations[partner].tech[TechnologyCatalog.Index("writing")]=true;world.Propose(new DiplomaticOffer{from=partner,to=0,kind=TreatyKind.Research});if(world.rivalCalls!=null)world.rivalCalls.Clear();yield return Shot(folder,"9-more.bmp");
            Application.Quit();
        }
        string probeFolder;
        // Set by the screenshot run to stand in for the pointer, so hover notes can be captured.
        Vector2? hoverProbe;
        // Development aid: "-walkProbe <folder>" makes every unit type's walking frames, times them, then sets one unit of each
        // type walking near the capital and saves screenshots part-way through the glide (walk-0..3.bmp, walk.txt), then quits.
        IEnumerator WalkProbe(string folder)
        {
            Directory.CreateDirectory(folder);yield return Frames(5);
            seedText="421";mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;
            var founder=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(founder!=null)world.Found(founder);
            int cx=founder.x,cy=founder.y;
            foreach(var t in world.tiles)if(t.realm==0&&world.Distance(t.x,t.y,cx,cy)<=9)t.seen=true;
            var log=new System.Text.StringBuilder();int types=Math.Min(16,people.Length);bool all=true;
            for(int type=0;type<types;type++){var sw=System.Diagnostics.Stopwatch.StartNew();var made=new Texture2D[WalkFrameCount];for(int f=0;f<WalkFrameCount;f++)made[f]=WalkFrame(type,(f+.5f)/WalkFramesPerTile);
                bool ok=made.All(t=>t!=null)&&made.Distinct().Count()==WalkFrameCount;all&=ok;Probe("walking frames for "+World.UnitNames[type],ok);log.AppendLine(World.UnitNames[type]+": "+(ok?"6 frames":"MISSING")+" made in "+sw.ElapsedMilliseconds+" ms, "+(made[0]!=null?made[0].width+"x"+made[0].height:"-"));}
            // One unit of each type on a free tile within 5 of the capital (vessels on water), stepping in from the tile to its west.
            // The map is drawn first: UpdateGlides empties the move log the first time it sees a new world.
            FocusTile(cx,cy);yield return Frames(3);
            var used=new System.Collections.Generic.HashSet<int>();int placed=0;
            for(int type=0;type<types;type++){bool naval=World.IsNaval(type);
                var spot=world.tiles.Where(t=>t.realm==0&&t.x>0&&!used.Contains(t.y*world.Width+t.x)&&TerrainPainter.Water(t.terrain)==naval&&!(t.x==cx&&t.y==cy)&&world.Distance(t.x,t.y,cx,cy)<=5).OrderBy(t=>world.Distance(t.x,t.y,cx,cy)).ThenBy(t=>t.y*world.Width+t.x).FirstOrDefault();
                if(spot==null){log.AppendLine(World.UnitNames[type]+": no tile to stand on");continue;}
                used.Add(spot.y*world.Width+spot.x);var u=world.Add(0,type,spot.x,spot.y);placed++;
                if(world.moveLog==null)world.moveLog=new System.Collections.Generic.List<int[]>();world.moveLog.Add(new[]{u.id,spot.x-1,spot.y,spot.x,spot.y});}
            log.AppendLine("placed "+placed+" walking units");
            FocusTile(cx,cy);yield return null;
            int w=Screen.width,h=Screen.height;var frame=new Texture2D(w,h,TextureFormat.RGBA32,false);int gliding=0;
            for(int shot=0;shot<4;shot++){yield return new WaitForEndOfFrame();if(shot==0)gliding=unitGlides.Count;frame.ReadPixels(new Rect(0,0,w,h),0,0);WriteBmp(Path.Combine(folder,"walk-"+shot+".bmp"),frame.GetPixels32(),w,h);yield return Frames(3);}
            Destroy(frame);log.AppendLine("gliding at first shot: "+gliding);Probe("units glide with walking frames",gliding>=placed&&placed>0);Probe("all walking frames made",all);
            yield return Frames(90);Probe("glides finish and units stand",unitGlides.Count==0);log.AppendLine("gliding after 1.5 s: "+unitGlides.Count);
            File.WriteAllText(Path.Combine(folder,"walk.txt"),log.ToString());Application.Quit();
        }
        IEnumerator FreezeTest(){yield return Frames(60);FreezeWatch.Where("freeze test");System.Threading.Thread.Sleep(6000);yield return Frames(60);Application.Quit();}
        IEnumerator Frames(int n){for(int k=0;k<n;k++)yield return null;}
        // Real input for the autoShot run: the next OnGUI handles this event as if the player had done it.
        Event probeEvent;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool PostMessage(IntPtr h,uint m,IntPtr w,IntPtr l);
        [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)] static extern IntPtr FindWindow(string c,string t);
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr GetActiveWindow();
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
        // This game's own window only (27 Nov 2026): looking a window up by title could find another copy of the game the owner is
        // playing, and send it the probe's clicks. With no window of our own the input is simply not sent.
        static IntPtr ownWindow;bool probeDouble;// a true double click, as Windows reports one
        static IntPtr OwnWindow(){
            if(ownWindow!=IntPtr.Zero)return ownWindow;uint me=(uint)System.Diagnostics.Process.GetCurrentProcess().Id,pid;
            var h=GetActiveWindow();if(h!=IntPtr.Zero){GetWindowThreadProcessId(h,out pid);if(pid==me)return ownWindow=h;}
            h=System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;if(h!=IntPtr.Zero){GetWindowThreadProcessId(h,out pid);if(pid==me)return ownWindow=h;}
            return IntPtr.Zero;}
        // Mouse events cannot be injected into OnGUI (groups forget the position), so they go to this game's own window as Windows messages.
        void PostMouse(Event e){var h=OwnWindow();if(h==IntPtr.Zero)return;var at=new IntPtr(((int)e.mousePosition.y<<16)|((int)e.mousePosition.x&0xffff));PostMessage(h,0x0200,IntPtr.Zero,at);bool left=e.button==0;uint msg=e.type==EventType.MouseDown?(left?(probeDouble&&e.clickCount==2?0x0203u:0x0201u):0x0204u):(left?0x0202u:0x0205u);PostMessage(h,msg,new IntPtr(e.type==EventType.MouseDown?(left?1:2):0),at);}
#else
        void PostMouse(Event e){probeEvent=e;}
#endif
        IEnumerator Send(Event e){if(e.isMouse)PostMouse(e);else probeEvent=e;yield return Frames(3);}
        static Event Mouse(EventType type,float x,float y,int button=0,int clicks=1){return new Event{type=type,mousePosition=new Vector2(x,y),button=button,clickCount=clicks};}
        // A held left-button drag through screen points (window pixels), as the player paints land on the map.
        IEnumerator DragThrough(System.Collections.Generic.List<Vector2> pts){
            yield return Send(Mouse(EventType.MouseDown,pts[0].x,pts[0].y));
            for(int k=1;k<pts.Count;k++){
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
                var h=OwnWindow();if(h==IntPtr.Zero)yield break;PostMessage(h,0x0200,new IntPtr(1),new IntPtr(((int)pts[k].y<<16)|((int)pts[k].x&0xffff)));
#else
                probeEvent=Mouse(EventType.MouseDrag,pts[k].x,pts[k].y);
#endif
                yield return Frames(2);}
            yield return Send(Mouse(EventType.MouseUp,pts[pts.Count-1].x,pts[pts.Count-1].y));}
        IEnumerator ClickAt(float x,float y,int button=0,int clicks=1){yield return Send(Mouse(EventType.MouseDown,x,y,button,clicks));yield return Send(Mouse(EventType.MouseUp,x,y,button,clicks));}
        // The New Game world screen: pictures of it as in the owner's mockup and in other states, and every control pressed for real.
        IEnumerator SetupShots(string folder){
            int keepOn=PlayerPrefs.GetInt("RealmTutorialOn",1),keepStep=PlayerPrefs.GetInt("RealmTutorialStep",-1);
            // The main menu in the pages' look (1 Dec 2026): as at start, its buttons pressed for real, and the "start again?" question.
            {Func<float,float,Vector2> at=(x,y)=>{var m=SetupMatrix();return m.MultiplyPoint3x4(new Vector3(x,y,0));};
             bool keepSession=hasSession;hasSession=false;mainMenu=true;nameSetup=false;loadScreen=false;guide=false;confirmNew=false;confirmQuit=false;yield return Frames(20);
             yield return Shot(folder,"menu-main.bmp");
             {var p=at(475,858);yield return ClickAt(p.x,p.y);}yield return Frames(3);Probe("New game opens the civilisation page",nameSetup&&setupPage==0);
             nameSetup=false;mainMenu=true;yield return Frames(3);{var p=at(1364,450);yield return ClickAt(p.x,p.y);}yield return Frames(3);Probe("How to play opens the guide",guide);
             guide=false;yield return Frames(3);{var p=at(1364,380);yield return ClickAt(p.x,p.y);}yield return Frames(3);Probe("Load a saved game opens the saved games",loadScreen);
             loadScreen=false;mainMenu=true;hasSession=true;yield return Frames(5);yield return Shot(folder,"menu-session.bmp");
             {var p=at(475,858);yield return ClickAt(p.x,p.y);}yield return Frames(5);Probe("New game in a session asks first",confirmNew);yield return Shot(folder,"menu-confirm.bmp");
             {var p=at(1000,499);yield return ClickAt(p.x,p.y);}yield return Frames(3);Probe("Cancel closes the question",!confirmNew&&mainMenu);
             hasSession=keepSession;}
            // The civilisation page (owner's picture, 27 Nov 2026): Frostpeak Realm chosen, a click on another card, Create your own, the lore.
            {mainMenu=false;nameSetup=true;setupPage=0;civGroupReal=false;int frost=Array.IndexOf(CivilisationCatalog.Names,"Frostpeak Realm");setupCiv=frost>=0?frost:0;proposedName=CivilisationCatalog.Names[setupCiv];civLoreOpen=false;yield return Frames(20);
             yield return Shot(folder,"setup-civ.bmp");
             Func<float,float,Vector2> at=(x,y)=>{var m=SetupMatrix();return m.MultiplyPoint3x4(new Vector3(x,y,0));};
             {var p=at(180,200);yield return ClickAt(p.x,p.y);}Probe("clicking the first card chooses it ("+setupCiv+")",setupCiv==CivilisationCatalog.Offered(false).First());
             setupCiv=CivilisationCatalog.Count;proposedName="The Most Serene Republic of Verdalen";customLeader="Doge Alessandra";customTraitA=2;customTraitB=9;yield return Frames(5);yield return Shot(folder,"setup-civ-custom.bmp");
             setupCiv=frost>=0?frost:0;proposedName=CivilisationCatalog.Names[setupCiv];yield return Frames(3);{var p=at(1480,560);yield return ClickAt(p.x,p.y);}yield return Frames(5);Probe("History and lore opens",civLoreOpen);yield return Shot(folder,"setup-civ-lore.bmp");civLoreOpen=false;
             for(int g=1;g<=3;g++){var gr=CivGroupRect(g);var p=at(gr.center.x,gr.center.y);yield return ClickAt(p.x,p.y);yield return Frames(5);Probe("the "+SpeciesPeoples.SpeciesNames[CivilisationCatalog.FantasySpecies[g-1]]+" page shows its ten civilisations ("+setupCiv+")",setupGroup==g&&CivilisationCatalog.FantasySpeciesOf(setupCiv)==CivilisationCatalog.FantasySpecies[g-1]&&setupFantasyRivals);yield return Shot(folder,"setup-civ-group-"+g+".bmp");}
             // The fifth page and the locks (owner order, 22 Dec 2026; WorldMastery.cs). A development run sees every people open, so the lock is tried by hand here and put back.
             {var gr=CivGroupRect(4);var p=at(gr.center.x,gr.center.y);yield return ClickAt(p.x,p.y);yield return Frames(5);Probe("the Demons page shows its civilisations ("+setupCiv+")",setupGroup==4&&Mastery.Needed(setupCiv)==Mastery.Depths&&!setupFantasyRivals&&!setupPageLocked);yield return Shot(folder,"setup-civ-group-4.bmp");}
             {int keep=masteryOverride;masteryOverride=0;var gr=CivGroupRect(1);var p=at(gr.center.x,gr.center.y);yield return ClickAt(p.x,p.y);yield return Frames(5);Probe("with nothing earned the Elves page is locked and a kingdom stays chosen ("+setupCiv+")",setupGroup==1&&setupPageLocked&&PeopleOpen(setupCiv)&&Mastery.Needed(setupCiv)<0);yield return Shot(folder,"setup-civ-locked-1.bmp");
              {var q=at(474,858);yield return ClickAt(q.x,q.y);}yield return Frames(3);Probe("Next does nothing on a locked page",setupPage==0);
              gr=CivGroupRect(4);p=at(gr.center.x,gr.center.y);yield return ClickAt(p.x,p.y);yield return Frames(5);Probe("the Demons page is locked too",setupGroup==4&&setupPageLocked&&Mastery.Needed(setupCiv)<0);yield return Shot(folder,"setup-civ-locked-4.bmp");
              masteryOverride=1<<Mastery.Fantasy;gr=CivGroupRect(2);p=at(gr.center.x,gr.center.y);yield return ClickAt(p.x,p.y);yield return Frames(5);Probe("the fantasy realm's achievement opens the Orcs page and not the Demons",setupGroup==2&&!setupPageLocked&&Mastery.Needed(setupCiv)==Mastery.Fantasy&&!MasteryOpen(Mastery.Depths));masteryOverride=keep;}
             {var gr=CivGroupRect(0);var p=at(gr.center.x,gr.center.y);yield return ClickAt(p.x,p.y);yield return Frames(5);Probe("back to the kingdoms",setupGroup==0&&setupCiv>=0&&CivilisationCatalog.Enabled[setupCiv]);
              {var fr=CivGroupRect(FirstPage);var fp=at(fr.center.x,fr.center.y);yield return ClickAt(fp.x,fp.y);yield return Frames(5);Probe("the First Peoples have a page of their own with their pictures ("+FirstPeoples.All().Count()+", "+setupCiv+")",setupGroup==FirstPage&&FirstPeoples.Is(setupCiv)&&FirstPeoples.All().Count()>=8&&!setupPageLocked);{var last=FirstPeoples.All().Count();foreach(int w0 in new[]{0}){setupCiv=CivilisationCatalog.Count;proposedName="People of the Long Low Morning";customLeader="Anwe Who Counts the Rivers";customTraitA=2;customTraitB=9;yield return Frames(5);int faces=0;for(int k=0;k<last;k++){if(FirstPeoples.Is(customPortrait))faces++;customPortrait=NextPortrait(customPortrait,1);}Probe("Create your own stands with the First Peoples and offers their faces ("+faces+", "+customPortrait+")",setupCiv==CivilisationCatalog.Count&&faces==last&&customPortrait==FirstPeoples.First&&CustomValid());customPortrait=164;yield return Shot(folder,"setup-first-custom.bmp");}}
               foreach(int fc in new[]{160,165}){setupCiv=fc;proposedName=CivilisationCatalog.Names[fc];yield return Shot(folder,"setup-first-"+fc+".bmp");}setupCiv=167;civLoreOpen=true;civLoreScroll=Vector2.zero;yield return Shot(folder,"setup-first-story.bmp");foreach(int la in new[]{3,5}){loreAge=la;yield return Shot(folder,"setup-first-story-"+la+".bmp");}loreAge=-1;civLoreOpen=false;yield return ClickAt(p.x,p.y);yield return Frames(5);Probe("and the kingdoms come back",setupGroup==0&&!FirstPeoples.Is(setupCiv));}setupFantasyRivals=false;}
             {var p=at(474,858);yield return ClickAt(p.x,p.y);}yield return Frames(3);Probe("Next opens the world page",setupPage==1);}
            mainMenu=false;nameSetup=true;setupPage=1;civGroupReal=false;setupCiv=FantasyKingdoms.First;proposedName=CivilisationCatalog.Names[setupCiv];
            setupSpeed=1;setupLevel=1;setupShape=1;setupSize=3;setupMap=0;setupClimate=0;setupCivs=6;setupPeoples=10;setupAnimals=3;setupFaith=2;setupBarbarians=true;tutorialOn=true;seedText="";yield return Frames(20);
            yield return Shot(folder,"setup-mockup.bmp");
            Func<float,float,Vector2> on=(x,y)=>{var m=SetupMatrix();return m.MultiplyPoint3x4(new Vector3(x,y,0));};
            Func<float,float,IEnumerator> press=(x,y)=>ClickAt(on(x,y).x,on(x,y).y);
            yield return press(133,274);Probe("Quick",setupSpeed==0);yield return press(462,274);Probe("Long",setupSpeed==2);yield return press(115,548);Probe("Veteran",setupLevel==4);yield return press(484,548);Probe("Ascendant",setupLevel==7);
            yield return press(711,203);Probe("Flat",setupShape==0);yield return press(672,318);Probe("Tiny",setupSize==0);yield return press(672,388);Probe("Colossal",setupSize==6);yield return press(836,512);Probe("Inland seas",setupMap==4);yield return press(836,640);Probe("Arid",setupClimate==4);
            yield return press(1168,SetupAnimalsY+15);Probe("No animals",setupAnimals==0);
            Probe("religious victory starts at Standard",World.ReligiousChoices[setupFaith]==World.FaithStandard);
            for(int k=0;k<4;k++){var fr=SetupFaithRect(k);yield return press(fr.center.x,fr.center.y);Probe("religious victory: "+World.ReligiousChoiceNames[k],setupFaith==k);if(k==0)yield return Shot(folder,"setup-faith-off.bmp");}
            {var fr=SetupFaithRect(1);yield return press(fr.center.x,fr.center.y);Probe("religious victory: back to Late",setupFaith==1);for(int k=0;k<4;k++){setupFaithShot=k;yield return Frames(3);yield return Shot(folder,"setup-faith-note-"+k+".bmp");}setupFaithShot=-1;}
            yield return press(1200,434);Probe("Barbarians off",!setupBarbarians);yield return press(1250,509);Probe("Tutorial off",!tutorialOn);
            if(World.WorldsInPlay==World.AllWorlds){yield return press(1140,SetupPeoplesY);Probe("the peoples slider ("+setupPeoples+")",setupPeoples<10);}else{yield return press(1500,SetupRivalsY+15);Probe("rivals: elves, orcs and dwarves",setupFantasyRivals);yield return Shot(folder,"setup-rivals-fantasy.bmp");yield return press(1200,SetupRivalsY+15);Probe("rivals: back to the kingdoms",!setupFantasyRivals);}yield return press(1600,SetupCivsY);Probe("the civilisations slider ("+setupCivs+")",setupCivs>6);yield return press(1508,766);Probe("Competitive rivals",setupProfile==1);
            yield return press(250,404);yield return Frames(3);seedText="8675309123";setupLevel=7;yield return Shot(folder,"setup-changed.bmp");
            setupCiv=CivilisationCatalog.Count;proposedName="The Most Serene Republic of Verdalen";customLeader="Doge Alessandra";customTraitA=2;customTraitB=9;setupSize=3;setupCivs=12;for(int k=0;k<8;k+=2){setupLevel=k;yield return Shot(folder,"setup-level-"+k+".bmp");}
            yield return press(1186,857);Probe("Back returns to the civilisations",setupPage==0);setupPage=1;setupCiv=4;setupSize=0;setupCivs=2;setupPeoples=1;seedText="421";yield return Frames(3);yield return press(485,857);yield return Frames(30);Probe("Begin starts the game",!nameSetup&&world!=null&&world.turn==1);Probe("the game keeps the chosen religious victory (Late)",world!=null&&world.religiousVictory==World.FaithLate);
            if(world!=null){detailsScreen="Victory";yield return Frames(6);yield return Shot(folder,"setup-victory-late.bmp");world.religiousVictory=World.FaithOff;yield return Frames(3);yield return Shot(folder,"setup-victory-off.bmp");world.religiousVictory=World.FaithEarly;yield return Frames(3);yield return Shot(folder,"setup-victory-early.bmp");world.religiousVictory=World.FaithLate;}
            // The fantasy world (19 Dec 2026): a game begun as an orc civilisation with elf, orc and dwarf rivals and no other world.
            {detailsScreen="";setupGroup=2;setupCiv=CivilisationCatalog.FantasyPeoples(SpeciesPeoples.Orcs)[0];proposedName=CivilisationCatalog.Names[setupCiv];setupFantasyRivals=true;setupSize=1;setupShape=1;setupCivs=6;setupAnimals=2;setupBarbarians=true;seedText="777";mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;
             {int keep=masteryOverride,had=world.masteries;masteryOverride=0;Probe("a locked people cannot be begun: with nothing earned the orc choice falls back to a kingdom",!PeopleOpen(setupCiv));world.masteries=1<<Mastery.Depths;yield return Frames(4);Probe("an achievement earned in the game opens its panel and is kept",MasteryPanelOpen()&&masteryShow==Mastery.Depths&&MasteryOpen(Mastery.Depths)&&!MasteryOpen(Mastery.Fantasy)&&PromptOpen());yield return Shot(folder,"achievement-panel.bmp");masteryShow=-1;world.masteries=had;masteryOverride=keep;yield return Frames(2);
              detailsScreen="Victory";detailsScroll=new Vector2(0,400);yield return Frames(6);yield return Shot(folder,"achievement-victory-page.bmp");detailsScreen="";}
             Probe("the fantasy game has the Infernal Depths and no other world (owner, 22 Dec 2026)",world!=null&&world.WorldMade(3)&&Enumerable.Range(1,World.RealmCount).All(r=>r==3||!world.WorldMade(r))&&Enumerable.Range(0,world.civCount).Where(world.IsNativeNation).All(o=>world.HomeRealm(o)==3));
             Probe("you are the orc civilisation chosen and the five rivals are elves, orcs and dwarves",world!=null&&world.nations[0].civ==setupCiv&&Enumerable.Range(1,world.civCount-1).Where(o=>!world.IsNativeNation(o)).All(o=>CivilisationCatalog.InFantasyWorld(world.nations[o].civ)));
             var first=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(first!=null)world.Found(first);cityScreen=false;cityId=-1;world.lifeways=false;/* its prompts would cover the map */for(int t=0;t<25;t++)world.EndTurn();world.Reveal();world.newContacts.Clear();cityScreen=false;cityId=-1;detailsScreen="";selected=-1;if(world.nations[0].pantheon<0)world.nations[0].pantheon=0;{var home=world.CapitalCity(0);if(home!=null)FocusTile(home.x,home.y);}yield return Frames(30);
             Probe("twenty-five turns of it stay valid ("+world.WhyInvalid()+")",world.Valid());yield return Shot(folder,"fantasy-map.bmp");
             // A walk-through for the owner: your soldiers close up, your city's screen, and a rival town seen by a Scout of yours.
             {var home=world.CapitalCity(0);if(home!=null){Func<int,int,int,bool> free=(x,y,d)=>{var t=world.tiles[y*world.Width+x];return t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&world.Distance(x,y,home.x,home.y)==d&&!world.units.Any(u=>u.x==x&&u.y==y)&&!world.cities.Any(c=>c.x==x&&c.y==y);};
               var put=new System.Collections.Generic.List<Unit>();var spots=world.tiles.Where(t=>free(t.x,t.y,1)).Concat(world.tiles.Where(t=>free(t.x,t.y,2))).ToList();int[] kinds={2,4,8,3,1,9};for(int k=0;k<kinds.Length&&k<spots.Count;k++)put.Add(world.Add(0,kinds[k],spots[k].x,spots[k].y));
               world.Reveal();world.newContacts.Clear();int wasWidth=isoWidth;isoWidth=128;FocusTile(home.x,home.y);yield return Frames(30);yield return Shot(folder,"fantasy-units.bmp");isoWidth=wasWidth;
               // Every clip of the elf, orc and dwarf units loads, and a picture of each people's frames (SpeciesMotion.cs).
               foreach(string art in SpeciesMotionArts){int have=0,want=0;foreach(string role in SpeciesRoles)foreach(string clip in SpeciesClipsOf(role)){want++;var set=SpeciesClipOf(art+"-"+role,clip);if(set!=null&&set.Length==8)have++;else Debug.Log("MOTION missing: "+art+"-"+role+"-"+clip);}
                Probe("every "+art+" unit has its clips ("+have+" of "+want+")",have==want);motionSheet=art;yield return Shot(folder,"motion-"+art+".bmp",20);motionSheet=null;}
               {var w0=put.Find(a=>a.type==2);Probe("an orc Warrior of yours has walking frames, an attack and a guard",w0!=null&&SpeciesWalkFrame(w0,.3f)!=null&&SpeciesClip(w0,"attack")!=null&&SpeciesClip(w0,"guard")!=null);var k0=put.Find(a=>a.type==1);Probe("an orc Worker of yours has its work loop",k0!=null&&SpeciesClip(k0,"work")!=null);}foreach(var u in put)world.units.Remove(u);
               cityId=home.id;selected=-1;cityScreen=true;yield return Frames(10);yield return Shot(folder,"fantasy-city.bmp");cityScreen=false;cityId=-1;}}
             var rival=world.cities.Where(c=>c.owner!=0).OrderByDescending(c=>c.pop).FirstOrDefault();if(rival!=null){var beside=world.tiles.FirstOrDefault(t=>t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&world.Distance(t.x,t.y,rival.x,rival.y)==2&&!world.units.Any(u=>u.x==t.x&&u.y==t.y));Unit eye=beside!=null?world.Add(0,3,beside.x,beside.y):null;world.Reveal();world.newContacts.Clear();detailsScreen="";cityScreen=false;selected=-1;int wasWidth=isoWidth;isoWidth=96;FocusTile(rival.x,rival.y);yield return Frames(30);Probe("a Scout of yours beside a rival's town sees it",world.VisibleTo(0,rival.x,rival.y));yield return Shot(folder,"fantasy-rival-town.bmp");isoWidth=wasWidth;if(eye!=null)world.units.Remove(eye);}
             for(int o=1;o<world.civCount;o++)world.met[o]=true;detailsScreen="Diplomacy";yield return Frames(20);yield return Shot(folder,"fantasy-council.bmp");detailsScreen="";yield return FantasyShots(folder);}
            PlayerPrefs.SetInt("RealmTutorialOn",keepOn);PlayerPrefs.SetInt("RealmTutorialStep",keepStep);PlayerPrefs.Save();}
        void Probe(string name,bool ok){Debug.Log("PROBE "+(ok?"pass":"FAIL")+": "+name);}
        // Development aid: "-frameProbe <folder> <size> <turns>" plays the rivals forward, then measures frames and turns uncapped.
        IEnumerator FrameProbe(string folder,int size,int turns)
        {
            Directory.CreateDirectory(folder);yield return Frames(5);var log=new System.Text.StringBuilder();
            QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
            seedText="4242";setupSize=size;setupShape=1;setupCivs=World.MaxCivsBySize[size];setupPeoples=10;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;
            var founder=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);var made=world.Found(founder);log.AppendLine("screen "+Screen.width+"x"+Screen.height+" tiles "+world.tiles.Length+" nations "+world.civCount+" "+System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription);
            var clock=new System.Diagnostics.Stopwatch();double sum=0,worst=0;
            for(int t=1;t<=turns&&world.result=="";t++){if(world.research<0||!world.AvailableTech(0).Contains(world.research))world.SelectResearch(world.AvailableTech(0).DefaultIfEmpty(0).First());for(int o=1;o<world.civCount;o++)world.Relation(0,o).pacts|=1<<Pacts.NonAggression;clock.Restart();world.EndTurn();double ms=clock.Elapsed.TotalMilliseconds;sum+=ms;worst=Math.Max(worst,ms);if(t%20==0){var homes=Enumerable.Range(1,world.civCount-1).Where(o=>!world.IsNativeNation(o)&&world.cities.Any(c=>c.owner==o)).ToList();log.AppendLine("turn "+t+": average "+(sum/20).ToString("0")+" ms, worst "+worst.ToString("0")+" ms, cities "+world.cities.Count+", units "+world.units.Count+", animals "+world.animals.Count+", rival ages "+(homes.Count==0?"-":homes.Min(o=>world.Era(o))+"-"+homes.Max(o=>world.Era(o)))+", techs "+(homes.Count==0?"-":homes.Max(o=>world.nations[o].tech.Take(36).Count(a=>a))+"")+", science "+(homes.Count==0?"-":homes.Max(o=>world.SciencePerTurn(o))+"")+", broke "+homes.Count(o=>world.nations[o].gold==0)+", net "+(homes.Count==0?"-":homes.Sum(o=>world.Budget(o)[2])/homes.Count+"")+", people "+world.characters.Count+", grudges "+world.grudges.Count+", graveyards "+world.stories.Count(s=>s.deaths>=LivingCatalog.GraveyardAt)+", breaks "+world.characters.Count(p=>p.breakTurns>0)+", result '"+world.result+"'");File.WriteAllText(Path.Combine(folder,"frames.txt"),log.ToString());sum=0;worst=0;}if(t%5==0)yield return null;}
            world.researchPrompts.Clear();world.buildPrompts.Clear();world.buildNotices.Clear();world.rivalCalls.Clear();world.newContacts.Clear();for(int o=1;o<world.civCount;o++)world.met[o]=o<6;
            foreach(var t in world.tiles)if(t.realm==0&&world.Distance(t.x,t.y,made.x,made.y)<=24)t.seen=true;world.Reveal();selected=world.units.Where(u=>u.owner==0).Select(u=>u.id).DefaultIfEmpty(-1).First();
            foreach(int zoom in new[]{64,32,128})
            {
                isoWidth=zoom;FocusTile(made.x,made.y);yield return Frames(90);guiClock.Reset();mapClock.Reset();hudClock.Reset();guiPasses=0;long before=GC.GetTotalMemory(false);int gcs=GC.CollectionCount(0);clock.Restart();const int N=120;for(int n=0;n<N;n++)yield return null;double total=clock.Elapsed.TotalMilliseconds;
                log.AppendLine("zoom "+zoom+": frame "+(total/N).ToString("0.0")+" ms; OnGUI "+(guiClock.Elapsed.TotalMilliseconds/N).ToString("0.0")+" (map "+(mapClock.Elapsed.TotalMilliseconds/N).ToString("0.0")+", HUD "+(hudClock.Elapsed.TotalMilliseconds/N).ToString("0.0")+"), passes/frame "+(guiPasses/(float)N).ToString("0.0")+", GC gen0 "+(GC.CollectionCount(0)-gcs));
            }
            isoWidth=64;FocusTile(made.x,made.y);yield return Frames(30);{clock.Restart();const int N=60;for(int n=0;n<N;n++){IsoPan(6,3);yield return null;}log.AppendLine("panning: frame "+(clock.Elapsed.TotalMilliseconds/N).ToString("0.0")+" ms");}
            clock.Restart();AutoSaveMeasure();log.AppendLine("save "+clock.Elapsed.TotalMilliseconds.ToString("0")+" ms");
            autoSaveFolder=folder;for(int run=0;run<3;run++){world.researchPrompts.Clear();world.buildPrompts.Clear();world.nations[0].pantheon=0;if(run==2)while((world.turn+1)%10!=0)world.turn++;turnStepLog=new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string,double>>();clock.Restart();EndTurn();double slowest=0;var one=new System.Diagnostics.Stopwatch();one.Start();int frames=0;var frameTimes=new System.Collections.Generic.List<double>();while(turnRunning){yield return null;double ft=one.Elapsed.TotalMilliseconds;frameTimes.Add(ft);slowest=Math.Max(slowest,ft);one.Reset();one.Start();frames++;}
                // The frames just after the turn, while the screen catches up with what moved.
                var after=new System.Collections.Generic.List<double>();for(int k=0;k<20;k++){yield return null;after.Add(one.Elapsed.TotalMilliseconds);one.Reset();one.Start();}
                log.AppendLine("End Turn"+(run==2?" with autosave":"")+": "+clock.Elapsed.TotalMilliseconds.ToString("0")+" ms, "+frames+" frames drawn meanwhile, slowest frame "+slowest.ToString("0")+" ms; frames over 33 ms: "+frameTimes.Count(f=>f>33)+"; next 20 frames: "+string.Join(" ",after.Select(f=>f.ToString("0")).ToArray()));
                foreach(var s in turnStepLog.OrderByDescending(s=>s.Value).Take(8))log.AppendLine("   "+s.Value.ToString("0.0")+" ms  "+s.Key);
                turnStepLog=null;}log.AppendLine("autosave file written: "+(Directory.GetFiles(folder,"earth-auto-*.json").Length>0)+"; status "+status);autoSaveFolder=null;
            File.WriteAllText(Path.Combine(folder,"frames.txt"),log.ToString());Application.Quit();
        }
        void AutoSaveMeasure(){JsonUtility.ToJson(world,false);}
        // Development aid: "-routeProbe <save>" loads a save and times orders from a settler to each of the player's cities.
        IEnumerator RouteProbe(string save)
        {
            yield return Frames(5);tutorialOn=false;tutorialStep=-1;LoadFile(save);activeSavePath=null;autoSaveFolder=Path.GetDirectoryName(save);Debug.Log("PROBE loaded: "+status+" turn "+world.turn+" tiles "+world.tiles.Length+" nations "+world.civCount+" cities "+world.cities.Count+" units "+world.units.Count);
            foreach(var line in world.units.Where(u=>u.owner==0).GroupBy(u=>u.type).Select(g=>g.Count()+" "+World.UnitNames[g.Key]))Debug.Log("PROBE own "+line);
            yield return Frames(30);var own=world.cities.Where(c=>c.owner==0).ToList();var clock=new System.Diagnostics.Stopwatch();
            var settler=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(settler==null&&own.Count>0){var near=own[0];settler=world.Add(0,0,near.x,near.y);Debug.Log("PROBE added a settler at "+near.name);}
            if(settler==null){Debug.Log("PROBE no settler or city");Application.Quit();yield break;}
            selected=settler.id;cityId=-1;FocusTile(settler.x,settler.y);int sx=settler.x,sy=settler.y;
            foreach(var c in own.Take(12)){
             settler.x=sx;settler.y=sy;settler.moves=World.Moves[0];settler.hasOrder=false;clock.Restart();string error="";bool ok=false;Debug.Log("PROBE ordering to "+c.name+" at "+c.x+","+c.y+" from "+sx+","+sy+" distance "+world.Distance(sx,sy,c.x,c.y)+" civilians there "+world.units.Count(a=>a.owner==0&&a.x==c.x&&a.y==c.y&&World.Power[a.type]==0));
             try{ok=world.Order(settler,c.x,c.y);}catch(Exception e){error=e.ToString();}
             Debug.Log("PROBE order to "+c.name+": "+ok+" "+clock.ElapsedMilliseconds+" ms; order "+settler.hasOrder+" to "+settler.destinationX+","+settler.destinationY+" now at "+settler.x+","+settler.y+" "+error);
             clock.Restart();yield return Frames(3);Debug.Log("PROBE frames after: "+clock.ElapsedMilliseconds+" ms");
            }
            settler.x=sx;settler.y=sy;settler.hasOrder=false;Application.Quit();
        }
        // Development aid: "-unitProbe <save> <city>" explains why the player's units in or beside that city cannot move.
        IEnumerator UnitProbe(string save,string cityName)
        {
            yield return Frames(5);tutorialOn=false;tutorialStep=-1;LoadFile(save);activeSavePath=null;Debug.Log("PROBE loaded: "+status+" turn "+world.turn+" gold "+world.gold+" food state "+world.FoodStateName(0)+" short "+world.nations[0].rationShort+" unfed "+world.UnfedUnits(0));
            var c=world.cities.Find(a=>a.name==cityName);if(c==null){Debug.Log("PROBE no city "+cityName);Application.Quit();yield break;}
            Debug.Log("PROBE city "+c.name+" owner "+c.owner+" at "+c.x+","+c.y);
            foreach(var u in world.units.Where(a=>a.owner==0&&world.Distance(a.x,a.y,c.x,c.y)<=1)){
             Debug.Log("PROBE unit "+u.id+" "+World.UnitNames[u.type]+" at "+u.x+","+u.y+" moves "+u.moves+"/"+world.MaxMoves(u)+" unfed "+u.unfed+" stack "+u.stack+" order "+u.hasOrder+" to "+u.destinationX+","+u.destinationY+" job "+u.job+" flee "+u.flee+" fortified "+u.fortified+" sentry "+u.sentry+" exploring "+u.exploring+" auto "+u.autoWork+" road "+u.roadOrder+" hp "+u.hp);
             for(int k=0;k<6;k++){var n=world.Step(u.x,u.y,World.HexDi[k],World.HexDj[k]);if(n==null)continue;Debug.Log("PROBE   to "+n.x+","+n.y+" "+World.TerrainNames[n.terrain]+" owner "+n.owner+": "+(world.MoveProblem(u,n.x,n.y) is var why&&why==""?"can move":why));}
            }
            {var mover=world.units.FirstOrDefault(a=>a.owner==0&&a.x==c.x&&a.y==c.y&&World.Power[a.type]>0);if(mover!=null){var land=Enumerable.Range(0,6).Select(k=>world.Step(c.x,c.y,World.HexDi[k],World.HexDj[k])).FirstOrDefault(n=>n!=null&&world.MoveProblem(mover,n.x,n.y)=="");Debug.Log("PROBE move test: "+(land!=null&&world.Move(mover,land.x,land.y)?"moved to "+mover.x+","+mover.y+" with "+world.StackOf(mover).Count+" in its stack":"could not move"));}}
            Application.Quit();
        }
        IEnumerator InputProbeRun(string folder)
        {
            Directory.CreateDirectory(folder);yield return Frames(5);
            seedText="421";mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;
            var founder=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);var made=world.Found(founder);world.Reveal();selected=-1;cityId=made.id;yield return Frames(60);
            yield return InputProbes(folder,made);Application.Quit();
        }
        IEnumerator InputProbes(string folder,City city)
        {
            // Saves go to the screenshot folder, so a real saved game is never touched.
            activeSavePath=Path.Combine(folder,"probe-save.json");toastText="";yield return Send(Event.KeyboardEvent("^s"));Probe("Ctrl+S saves ("+toastText+")",toastText=="Game saved"&&File.Exists(activeSavePath));
            yield return Shot(folder,"10a-saved-toast.bmp");
            // Double click on a city with a unit on it.
            cityScreen=false;detailsScreen="";isoWidth=64;FocusTile(city.x,city.y);var guard=world.Add(0,2,city.x,city.y);yield return Frames(5);float sx,sy;IsoScreen(city.x,city.y,out sx,out sy);
            yield return Send(Mouse(EventType.MouseDown,sx,sy));Debug.Log("PROBEINFO after down pointer "+mapPointerDown+" press "+pressX+","+pressY+" city "+city.x+","+city.y+" result '"+world.result+"' screens "+cityScreen+detailsScreen+researchScreen+" prompt "+PromptOpen());yield return Send(Mouse(EventType.MouseUp,sx,sy));Probe("first click on a city with a unit opens the chooser",tilePicker);yield return Send(Mouse(EventType.MouseDown,sx,sy,0,2));Probe("double click opens the city whatever stands there",cityScreen&&!tilePicker);
            yield return Send(Mouse(EventType.MouseUp,sx,sy,0,2));
            // Right-click cancels a chosen building, though greyed out; then the building list.
            cityBuildingTab=true;int pot=TechnologyCatalog.Index("pottery");bool hadPot=world.tech[pot];world.tech[pot]=true;world.tech[TechnologyCatalog.Index("writing")]=true;var opts=World.BuildingIds.Where(b=>world.TechAllows(city,b)).ToList();city.buildingProject=opts[0];city.buildingQueue.Clear();if(opts.Count>1)city.buildingQueue.Add(opts[1]);buildingQueueScroll=Vector2.zero;
            foreach(var u in new[]{2,3,4,7,2,3,2,3})city.queue.Add(World.UnitBuild(u));city.build=World.UnitBuild(2);yield return Shot(folder,"10b-building-greyed.bmp");
            yield return ClickAt(1000,470,1);Probe("right click cancels a chosen building",city.buildingProject!=opts[0]);
            cityBuildingTab=false;yield return Shot(folder,"10c-unit-queue.bmp");city.queue.Clear();city.build=-1;
            // The All Orders panel lies over the left menu: a click on it must reach the order, never the menu behind.
            {bool wasScreen=cityScreen;int wasCity=cityId;cityScreen=false;detailsScreen="";isoWidth=64;var tile=world.tiles.First(t=>t.realm==0&&t.owner==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&world.Distance(t.x,t.y,city.x,city.y)==1);
             var hand=world.Add(0,1,tile.x,tile.y);selected=hand.id;cityId=-1;moreActions=true;FocusTile(hand.x,hand.y);bool hit=false,leak=false;string opened="";yield return Frames(5);yield return Shot(folder,"10y-all-orders.bmp");
             for(float y=252;y<480;y+=9){selected=hand.id;moreActions=true;yield return ClickAt(80,y);if(hand.autoWork){hit=true;hand.autoWork=false;}if(detailsScreen!=""||researchScreen||faithsView||cityScreen){leak=true;opened+=" "+detailsScreen+"@"+y;detailsScreen="";researchScreen=false;cityScreen=false;}}
             Probe("no click on All Orders opens a menu tab behind it"+opened,!leak);Probe("and the orders over the menu take the click",hit);
             selected=hand.id;moreActions=false;yield return Frames(3);yield return ClickAt(80,289);Probe("with the panel closed the menu works as before ("+detailsScreen+")",detailsScreen!=""||researchScreen);detailsScreen="";researchScreen=false;
             moreActions=false;selected=-1;world.units.Remove(hand);cityScreen=wasScreen;cityId=wasCity;}
            // Zoom to city.
            yield return ClickAt(955,127);Probe("Zoom to city returns to the map on the city",!cityScreen&&isoWidth==128);yield return Shot(folder,"10d-zoomed-city.bmp");isoWidth=64;world.units.Remove(guard);
            // The wheel does nothing while the research prompt waits.
            world.researchPrompts.Add(TechnologyCatalog.Index("agriculture"));yield return Frames(3);int zoom=isoWidth;var wheel=new Event{type=EventType.ScrollWheel,mousePosition=new Vector2(200,500),delta=new Vector2(0,3)};yield return Send(wheel);Probe("the wheel is still while the research prompt waits",isoWidth==zoom);world.researchPrompts.Clear();yield return Frames(3);yield return Send(new Event{type=EventType.ScrollWheel,mousePosition=new Vector2(200,500),delta=new Vector2(0,3)});Probe("and works again afterwards",isoWidth!=zoom);isoWidth=64;
            // The wheel over the mini-map zooms it alone, round the pointer; elsewhere it zooms the map alone.
            {isoWidth=64;selected=-1;cityId=-1;FocusTile(city.x,city.y);yield return Frames(5);var d0=MiniDrawn();var at=MiniPoint(d0,city.x,city.y);
             Func<float,Event> roll=dy=>new Event{type=EventType.ScrollWheel,mousePosition=at,delta=new Vector2(0,dy)};
             yield return Shot(folder,"10z-mini-0.bmp");for(int k=0;k<5;k++){yield return Send(Mouse(EventType.MouseMove,at.x,at.y));yield return Send(roll(-3));};var d1=MiniDrawn();
             Probe("the wheel over the mini-map zooms it ("+miniZoom.ToString("0.0")+")",miniZoom>2.5f);Probe("and not the map",isoWidth==64);Probe("round the pointer",(MiniPoint(d1,city.x,city.y)-at).magnitude<8);
             yield return Frames(60);Probe("the zoomed window is painted sharp",miniDetail!=null&&miniDetailFrom==miniRepaints&&Covers(miniDetailAt,MiniWindow(MiniDrawn())));yield return Shot(folder,"10z-mini-1.bmp");
             var aim=new Vector2(MiniInner.x+60,MiniInner.y+40);int wantX=Mathf.FloorToInt((aim.x-d1.x)/d1.width*world.Width),wantY=ViewTop+Mathf.FloorToInt((aim.y-d1.y)/d1.height*ViewRows);yield return ClickAt(aim.x,aim.y);Probe("a click on the zoomed mini-map goes to the tile under it ("+wantX+","+wantY+" view "+camI.ToString("0.0")+","+camJ.ToString("0.0")+")",world.Hex&&Mathf.Abs(camI-wantX)<1.6f);yield return Shot(folder,"10z-mini-2.bmp");
             float keep=miniZoom;FocusTile(city.x,city.y);yield return Frames(5);Probe("the window follows the view",MiniInner.Contains(MiniPoint(MiniDrawn(),city.x,city.y))&&miniZoom==keep);
             yield return Send(Mouse(EventType.MouseMove,640,400));yield return Send(new Event{type=EventType.ScrollWheel,mousePosition=new Vector2(640,400),delta=new Vector2(0,-3)});Probe("the wheel over the map zooms the map and not the mini-map",isoWidth>64&&miniZoom==keep);isoWidth=64;
             MiniLayer=5;yield return Frames(90);yield return Shot(folder,"10z-mini-3.bmp");MiniLayer=0;yield return Frames(90);yield return Shot(folder,"10z-mini-4.bmp");MiniLayer=1;
             for(int k=0;k<14;k++){yield return Send(Mouse(EventType.MouseMove,at.x,at.y));yield return Send(roll(-3));};Probe("the closest zoom stops at "+miniZoom.ToString("0.0"),Mathf.Approximately(miniZoom,MiniZoomMost()));yield return Frames(90);yield return Shot(folder,"10z-mini-5.bmp");
             for(int k=0;k<20;k++){yield return Send(Mouse(EventType.MouseMove,at.x,at.y));yield return Send(roll(3));};var d2=MiniDrawn();Probe("and rolling back shows the whole world again",miniZoom==1&&(d2.position-d0.position).magnitude<.5f&&isoWidth==64);}
            // Realms: the Legends button, and the Close button of a people's page.
            detailsScreen="Atlas";viewRealm=0;legendsOpen=false;legendsPeople=-1;yield return Shot(folder,"10e-realms.bmp");yield return Send(Mouse(EventType.MouseDown,1030,458));Debug.Log("PROBEINFO hot "+GUIUtility.hotControl);yield return Send(Mouse(EventType.MouseUp,1030,458));Probe("the Legends button opens the book",legendsOpen);yield return Shot(folder,"10f-legends-empty.bmp");
            var gate=world.tiles.FirstOrDefault(t=>t.realm==0&&t.gateLink>0);if(gate!=null){gate.seen=true;int far=world.GateTwin(gate).realm;world.turn++;legendsWorld=far;var people=CivilisationCatalog.PeoplesOf(far).Where(c=>world.NationOfPeople(c)>=0).ToList();if(people.Count>1){world.nations[world.NationOfPeople(people[0])].intel=2;world.nations[world.NationOfPeople(people[1])].intel=3;}yield return Shot(folder,"10g-legends-known.bmp");
                if(people.Count>0){legendsPeople=people[0];yield return Shot(folder,"10h-people-partial.bmp");yield return ClickAt(234,710);Probe("Close leaves a people's page",legendsPeople==-1&&legendsOpen);}
                world.turn--;gate.seen=false;}
            legendsOpen=false;detailsScreen="Civics";yield return Shot(folder,"10i-civics.bmp");detailsScroll=new Vector2(0,520);world.nations[0].priority=4;yield return Shot(folder,"10r-court.bmp");world.nations[0].priority=0;detailsScroll=Vector2.zero;detailsScreen="";
            {detailsScreen="Cities";citiesPick=city.id;citiesPickBuilding=false;yield return Shot(folder,"10m-cities.bmp");citiesPick=-1;detailsScreen="";}
            {var door=world.tiles.FirstOrDefault(t=>t.realm==0&&t.gateLink>0);if(door!=null){door.seen=true;StartGateScene(door);if(world.gatesFound==null)world.gatesFound=new System.Collections.Generic.List<int>();world.gatesFound.Add(door.y*world.Width+door.x);yield return new WaitForSeconds(5f);yield return Shot(folder,"10n-gate-scene.bmp");yield return ClickAt(680,610);Probe("Continue closes the gateway scene",gateScene==null);FocusTile(door.x,door.y);isoWidth=64;BuildAtlasTexture();yield return Shot(folder,"10o-gate-on-map.bmp");door.seen=false;world.gatesFound.Clear();FocusTile(city.x,city.y);}}
            {world.tech[TechnologyCatalog.Index("wheel")]=true;var hand=world.Add(0,1,city.x,city.y);selected=hand.id;cityId=-1;isoWidth=96;FocusTile(city.x,city.y);RoadKey(hand);Probe("R starts road plotting",roadMode);float rx,ry;var aim=world.tiles.First(t=>t.realm==0&&t.seen&&world.Distance(t.x,t.y,city.x,city.y)==3&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain));IsoScreen(aim.x,aim.y,out rx,out ry);yield return Send(Mouse(EventType.MouseUp,rx,ry));yield return Shot(folder,"10p-road-plot.bmp");yield return ClickAt(rx,ry);Probe("a click orders the plotted road",!roadMode&&hand.roadOrder&&hand.roadX==aim.x&&hand.roadY==aim.y);world.units.Remove(hand);selected=-1;isoWidth=64;}
            {detailsScreen="Religion";detailsScroll=Vector2.zero;yield return Shot(folder,"10q-faith-tree.bmp");detailsScreen="";}
            {var me=world.nations[0];int keepFaith=me.faith;me.faith=World.PantheonCost;me.pantheon=-1;yield return Shot(folder,"10l-god-prompt.bmp");Probe("the god prompt is waiting",PromptOpen());me.faith=keepFaith;}
            {// A crowded tile: the box must show every word.
             var spot=world.tiles.FirstOrDefault(t=>t.realm==0&&t.owner==0&&!PixelArt.IsWater(t.terrain)&&world.Distance(t.x,t.y,city.x,city.y)==1);if(spot!=null){spot.road=true;spot.farm=true;spot.village=true;var a=world.Add(0,2,spot.x,spot.y);var b=world.Add(0,4,spot.x,spot.y);var beast=new Animal{id=9901,kind=5,x=spot.x,y=spot.y};world.animals.Add(beast);selected=a.id;cityId=-1;isoWidth=64;FocusTile(spot.x,spot.y);yield return Send(Mouse(EventType.MouseUp,640,20));yield return Shot(folder,"10k-tile-card.bmp");world.animals.Remove(beast);world.units.Remove(a);world.units.Remove(b);selected=-1;}}
            world.tech[pot]=hadPot;
            // Esc menu.
            pauseMenu=true;yield return Shot(folder,"10j-pause.bmp");pauseMenu=false;activeSavePath=null;
        }
        // Development aid: "-flickerProbe <folder>" watches the idle map frame by frame and reports thin horizontal bands that change
        // while the rows beside them do not, then saves the worst pair of frames and their difference.
        void WriteBmp(string path,Color32[] px,int w,int h)
        {
            int row=(w*3+3)&~3;var bytes=new byte[54+row*h];Action<int,int> put=(at,v)=>{bytes[at]=(byte)v;bytes[at+1]=(byte)(v>>8);bytes[at+2]=(byte)(v>>16);bytes[at+3]=(byte)(v>>24);};
            bytes[0]=(byte)'B';bytes[1]=(byte)'M';put(2,bytes.Length);put(10,54);put(14,40);put(18,w);put(22,h);bytes[26]=1;bytes[28]=24;put(34,row*h);
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){var c=px[y*w+x];int at=54+y*row+x*3;bytes[at]=c.b;bytes[at+1]=c.g;bytes[at+2]=c.r;}
            File.WriteAllBytes(path,bytes);
        }
        IEnumerator FlickerProbe(string folder)
        {
            Directory.CreateDirectory(folder);yield return Frames(5);
            seedText="421";mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;
            var founder=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(founder!=null)world.Found(founder);
            foreach(var t in world.tiles)if(t.realm==0&&world.Distance(t.x,t.y,founder.x,founder.y)<=9)t.seen=true;
            var log=new System.Text.StringBuilder();log.AppendLine("screen "+Screen.width+"x"+Screen.height+" vsync "+QualitySettings.vSyncCount+" zoom "+isoWidth);
            foreach(int zoom in new[]{64,48,96})
            {
                isoWidth=zoom;yield return Frames(120);int w=Screen.width,h=Screen.height;Color32[] last=null,worstA=null,worstB=null;float worst=0;int worstRow=-1,hits=0;var seen=new int[h];var frame=new Texture2D(w,h,TextureFormat.RGBA32,false);
                for(int n=0;n<180;n++)
                {
                    yield return new WaitForEndOfFrame();frame.ReadPixels(new Rect(0,0,w,h),0,0);var px=frame.GetPixels32();
                    if(last!=null)
                    {
                        var changed=new int[h];for(int y=0;y<h;y++){int at=y*w,count=0;for(int x=0;x<w;x++){var a=px[at+x];var b=last[at+x];if(Math.Abs(a.r-b.r)+Math.Abs(a.g-b.g)+Math.Abs(a.b-b.b)>9)count++;}changed[y]=count;}
                        for(int y=4;y<h-4;y++){float beside=(changed[y-4]+changed[y+4])/2f,score=(changed[y]-beside)/w;if(score>.03f){seen[y]++;hits++;if(score>worst){worst=score;worstRow=y;worstA=last;worstB=px;}}}
                    }
                    last=px;yield return null;
                }
                Destroy(frame);log.AppendLine("zoom "+zoom+": thin-band hits "+hits+", worst score "+worst.ToString("0.00")+" at row "+(worstRow<0?-1:h-1-worstRow)+" (from top); rows: "+string.Join(",",Enumerable.Range(0,h).Where(y=>seen[y]>0).OrderByDescending(y=>seen[y]).Take(20).Select(y=>(h-1-y)+"x"+seen[y]).ToArray()));
                if(worstA!=null){WriteBmp(Path.Combine(folder,"z"+zoom+"-a.bmp"),worstA,w,h);WriteBmp(Path.Combine(folder,"z"+zoom+"-b.bmp"),worstB,w,h);var d=new Color32[w*h];for(int k=0;k<d.Length;k++){int v=Math.Min(255,(Math.Abs(worstA[k].r-worstB[k].r)+Math.Abs(worstA[k].g-worstB[k].g)+Math.Abs(worstA[k].b-worstB[k].b))*2);d[k]=new Color32((byte)v,(byte)v,(byte)v,255);}WriteBmp(Path.Combine(folder,"z"+zoom+"-diff.bmp"),d,w,h);}
            }
            // Then pan slowly: a straight one or two pixel line across the view, unlike the rows beside it, is a seam between tiles.
            foreach(int zoom in new[]{64,48,96,32})
            {
                isoWidth=zoom;FocusTile(founder.x,founder.y);yield return Frames(60);int w=Screen.width,h=Screen.height;var frame=new Texture2D(w,h,TextureFormat.RGBA32,false);int lines=0,linesRow=-1;float top=0;Color32[] topFrame=null;var rows=new System.Collections.Generic.Dictionary<int,int>();
                for(int n=0;n<240;n++)
                {
                    camI+=.013f;camJ+=.019f;compositeBudgetOn=false;
                    yield return new WaitForEndOfFrame();frame.ReadPixels(new Rect(0,0,w,h),0,0);var px=frame.GetPixels32();
                    for(int y=2;y<h-2;y++){int count=0;for(int x=0;x<w;x+=2){var a=px[y*w+x];var u=px[(y+1)*w+x];var d=px[(y-1)*w+x];int au=Math.Abs(a.r-u.r)+Math.Abs(a.g-u.g)+Math.Abs(a.b-u.b),ad=Math.Abs(a.r-d.r)+Math.Abs(a.g-d.g)+Math.Abs(a.b-d.b),ud=Math.Abs(u.r-d.r)+Math.Abs(u.g-d.g)+Math.Abs(u.b-d.b);if(au>30&&ad>30&&ud<au/2&&ud<ad/2)count++;}
                        float share=count*2f/w;if(share>.12f){lines++;int key=h-1-y;int was;rows.TryGetValue(key,out was);rows[key]=was+1;if(share>top){top=share;linesRow=key;topFrame=px;}}}
                    yield return null;
                }
                Destroy(frame);log.AppendLine("pan zoom "+zoom+": line rows "+lines+", widest "+top.ToString("0.00")+" of screen at row "+linesRow+"; common rows: "+string.Join(",",rows.OrderByDescending(a=>a.Value).Take(12).Select(a=>a.Key+"x"+a.Value).ToArray()));
                if(topFrame!=null)WriteBmp(Path.Combine(folder,"pan"+zoom+".bmp"),topFrame,w,h);
            }
            File.WriteAllText(Path.Combine(folder,"flicker.txt"),log.ToString());Application.Quit();
        }
        IEnumerator Shot(string folder,string name,int settle=90)
        {
            // Terrain pictures are composed under a per-frame budget, so give the view time to fill in first
            // (settle 0 catches a short animation mid-way).
            yield return Frames(settle);
            yield return new WaitForEndOfFrame();
            // The project has no screenshot or image-encoding modules, so read the frame back and write a 24-bit BMP.
            int w=Screen.width,h=Screen.height;var frame=new Texture2D(w,h,TextureFormat.RGBA32,false);
            frame.ReadPixels(new Rect(0,0,w,h),0,0);frame.Apply();var px=frame.GetPixels32();Destroy(frame);
            int row=(w*3+3)&~3;var bytes=new byte[54+row*h];
            Action<int,int> put=(at,v)=>{bytes[at]=(byte)v;bytes[at+1]=(byte)(v>>8);bytes[at+2]=(byte)(v>>16);bytes[at+3]=(byte)(v>>24);};
            bytes[0]=(byte)'B';bytes[1]=(byte)'M';put(2,bytes.Length);put(10,54);put(14,40);put(18,w);put(22,h);bytes[26]=1;bytes[28]=24;put(34,row*h);
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){var c=px[y*w+x];int at=54+y*row+x*3;bytes[at]=c.b;bytes[at+1]=c.g;bytes[at+2]=c.r;}
            File.WriteAllBytes(Path.Combine(folder,name),bytes);
            yield return Frames(5);
        }
        IEnumerator AutoShot(string folder)
        {
            Directory.CreateDirectory(folder);
            // The player's own tutorial setting and progress are restored at the end (screenshots must not change them).
            int keepTutorialOn=PlayerPrefs.GetInt("RealmTutorialOn",1),keepTutorialStep=PlayerPrefs.GetInt("RealmTutorialStep",-1);
            yield return Frames(5);
            mainMenu=false;nameSetup=true;setupPage=0;setupCiv=4;
            yield return Shot(folder,"0-new-game.bmp");
            civGroupReal=true;setupCiv=17;yield return Shot(folder,"0a-real-civilisation.bmp");civLoreOpen=true;yield return Shot(folder,"0a2-civilisation-lore.bmp");setupCiv=26;yield return Shot(folder,"0a3-lore-persia.bmp");civLoreOpen=false;
            setupCiv=CivilisationCatalog.Count;proposedName="Free Cantons";customLeader="Mayor Tell";customPortrait=18;yield return Shot(folder,"0a4-real-custom.bmp");civGroupReal=false;setupCiv=4;
            setupCiv=CivilisationCatalog.Count;proposedName="Ember Clans";customLeader="Chief Oru";customPortrait=13;customTraitA=2;customTraitB=9;
            yield return Shot(folder,"0b-custom.bmp");
            setupCiv=0;setupPage=1;
            yield return Shot(folder,"0c-world.bmp");
            seedText="421";nameSetup=false;guide=false;StartGame();hasSession=true;guide=false;
            tutorialOn=true;tutorialStep=0;tutorialMinimised=false;yield return Shot(folder,"1a-tutorial-welcome.bmp");tutorialStep=1;yield return Shot(folder,"1b-tutorial-step.bmp");tutorialStep=6;yield return Shot(folder,"1c-tutorial-workers.bmp");tutorialOn=false;tutorialStep=-1;
            yield return Shot(folder,"1-map.bmp");
            var settler=world.units.FirstOrDefault(u=>u.owner==0&&u.type==0);
            if(settler!=null)world.Found(settler);
            var unit=world.units.FirstOrDefault(u=>u.owner==0&&World.Power[u.type]>0)??world.units.FirstOrDefault(u=>u.owner==0);
            if(unit!=null){selected=unit.id;Center();}
            yield return Shot(folder,"2-unit.bmp");{var fc=world.cities.FirstOrDefault(a=>a.owner==0);if(fc!=null){world.buildNotices.Add(new BuildNotice{city=fc.id,text=fc.name+" trained Warrior.",building=false});world.met[1]=true;world.rivalCalls.Add(new RivalCall{from=1,offer=0,text="proposes a trade."});yield return Shot(folder,"2a-messages.bmp");{var hc=world.cities.FirstOrDefault(a=>a.owner==0);if(hc!=null&&world.wildlife){world.buildNotices.Clear();world.rivalCalls.Clear();int placed=0;foreach(var ring in world.tiles.Where(t=>t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&world.Visible(t.x,t.y)&&world.Distance(t.x,t.y,hc.x,hc.y)>=1&&world.Distance(t.x,t.y,hc.x,hc.y)<=4&&world.AnimalAt(t.x,t.y)==null&&!world.units.Any(u=>u.x==t.x&&u.y==t.y)&&!world.cities.Any(u=>u.x==t.x&&u.y==t.y)).OrderBy(t=>(t.x*37+t.y*11)%13).ToList()){if(placed>=7)break;world.animals.Add(new Animal{id=world.nextId++,kind=placed,x=ring.x,y=ring.y});placed++;}FocusTile(hc.x,hc.y);int keepZoom=isoWidth;isoWidth=128;yield return Shot(folder,"2b-animals.bmp");isoWidth=keepZoom;world.animals.Clear();}}world.buildNotices.Clear();world.rivalCalls.Clear();world.met[1]=false;}}
            var city=world.cities.FirstOrDefault(c=>c.owner==0);
            if(city!=null){selected=-1;cityId=city.id;cityScreen=true;var spot=world.Workable(city).FirstOrDefault();if(spot!=null)world.ToggleLock(city,spot);}
            yield return Shot(folder,"3-city.bmp");
            cityScreen=false;detailsScreen="Economy";
            yield return Shot(folder,"4-economy.bmp");
            // Owner requests of 6 Nov 2026, on this throwaway game: Chronicle, guard pictures and route line, guide prompts, wide city view.
            detailsScreen="Chronicle";yield return Shot(folder,"4c-chronicle.bmp");detailsScreen="";
            if(city!=null){
                var extras=new System.Collections.Generic.List<Unit>();isoWidth=96;int slot=0;
                foreach(int kind in new[]{2,3,4,5,6,7,8,9}){var at=world.tiles.Where(t=>t.realm==0&&!World.IsImpassable(t.terrain)&&!PixelArt.IsWater(t.terrain)&&world.Distance(t.x,t.y,city.x,city.y)==2&&!world.units.Any(a=>a.x==t.x&&a.y==t.y)).Skip(slot++%2).FirstOrDefault();if(at==null)continue;var g=world.Add(0,kind,at.x,at.y);g.fortified=true;extras.Add(g);}
                world.Reveal();FocusTile(city.x,city.y);var walker=extras.FirstOrDefault(a=>a.type==2);if(walker!=null){walker.fortified=false;var far=world.tiles.Where(t=>t.realm==0&&t.seen&&world.Distance(t.x,t.y,walker.x,walker.y)==5&&world.Route(walker,t.x,t.y).Count>3).FirstOrDefault();if(far!=null){walker.hasOrder=true;walker.destinationX=far.x;walker.destinationY=far.y;selected=walker.id;}}
                yield return Shot(folder,"4d-guard-and-route.bmp");selected=-1;
                foreach(var g in extras)world.units.Remove(g);
                world.researchPrompts.Add(TechnologyCatalog.Index("agriculture"));yield return Shot(folder,"4e-research-prompt.bmp");world.researchPrompts.Clear();
                {int keepB=city.buildingProject;var keepQ=city.buildingQueue.ToList();city.buildingProject=-1;city.buildingQueue.Clear();int pot=TechnologyCatalog.Index("pottery");bool hadPot=world.tech[pot],hadWrite=world.tech[TechnologyCatalog.Index("writing")];world.tech[pot]=true;world.tech[TechnologyCatalog.Index("writing")]=true;
                 world.buildPrompts.Add(new BuildPrompt{city=city.id,tech=pot,options=World.BuildingIds.Where(b=>world.BuildReason(city,b)=="").Take(3).ToList()});yield return Shot(folder,"4f-build-prompt.bmp");world.buildPrompts.Clear();world.tech[pot]=hadPot;world.tech[TechnologyCatalog.Index("writing")]=hadWrite;city.buildingProject=keepB;city.buildingQueue=keepQ;}
                int keepAge=city.age;city.age=60;isoWidth=64;world.RebuildTerritory();world.Reveal();selected=-1;cityId=city.id;cityScreen=true;cityMapScroll=new Vector2(30,20);yield return Shot(folder,"4g-city-scroll.bmp");cityScreen=false;city.age=keepAge;world.RebuildTerritory();
                world.SetPriority(0,World.AxisMilitary,20);detailsScreen="Economy";yield return Shot(folder,"4h-priorities.bmp");detailsScreen="";world.SetPriority(0,World.AxisMilitary,0);world.SetPriority(0,World.AxisScience,50);
                yield return InputProbes(folder,city);
            }
            // Research screen with the Dawn completed (this throwaway game only), so the edict choice shows.
            detailsScreen="";foreach(var id in new[]{"agriculture","archery","bronze"})world.tech[TechnologyCatalog.Index(id)]=true;
            world.research=TechnologyCatalog.Index("writing");world.nations[0].research=world.research;inspectedTech=-1;researchScreen=true;
            yield return Shot(folder,"4b-research.bmp");{int keepEra=researchEra,keepResearch=world.research,keepInspect=inspectedTech;researchEra=0;inspectedTech=-1;researchScroll=Vector2.zero;var dawn=world.AvailableTech(0).Where(t=>TechnologyCatalog.Eras[t]==0).DefaultIfEmpty(-1).First();if(dawn>=0){world.research=dawn;world.nations[0].research=dawn;}LayoutTechnologyTree();yield return Shot(folder,"4b1-research-dawn.bmp");researchEra=keepEra;inspectedTech=keepInspect;world.research=keepResearch;world.nations[0].research=keepResearch;LayoutTechnologyTree();}
            techZoom=.6f;researchScroll=Vector2.zero;yield return Shot(folder,"4b2-research-zoomed-out.bmp");techZoom=1.4f;yield return Shot(folder,"4b3-research-zoomed-in.bmp");techZoom=1f;
            researchScreen=false;
            // Religion screen with a pantheon and a founded faith (this throwaway game only).
            if(city!=null){var me=world.nations[0];foreach(var id in new[]{"mysticism","laws","philosophy"})world.tech[TechnologyCatalog.Index(id)]=true;if(!city.buildings.Contains(36))city.buildings.Add(36);me.faith=200;world.ChoosePantheon(0,0);world.FoundReligion(0,3);}
            {var pr=world.BuyPriest(0,city);if(pr==null&&city!=null){pr=world.Add(0,World.PriestUnit,city.x,city.y);pr.faith=city.religion;pr.charges=2;}}detailsScreen="Religion";yield return Shot(folder,"4b4-religion.bmp");religionElder=true;yield return Shot(folder,"4b5-religion-ancient.bmp");religionElder=false;for(faithTab=1;faithTab<4;faithTab++)yield return Shot(folder,"4b6-faith-tab-"+faithTab+".bmp");faithTab=0;detailsScreen="";world.RaiseEventForChecks(new FaithEvent{kind=FaithCatalog.ProphetEvent,owner=0,religion=world.nations[0].founded,city=city!=null?city.id:-1});yield return Shot(folder,"4b7-faith-event.bmp");world.faithEvents.Clear();
            // Victory screen with a stage-1 project activating (this throwaway game only).
            if(city!=null){world.tech[TechnologyCatalog.Index("computers")]=true;city.pop=8;var n=world.nations[0];n.projectCity=city.id;n.projectStage=1;n.projectActivation=6;}
            detailsScreen="Victory";
            yield return Shot(folder,"4c-victory.bmp");
            detailsScreen="";
            // First contact opens Diplomacy by itself, with both leaders and a greeting.
            world.newContacts.Add(1);world.met[1]=true;
            yield return Shot(folder,"4d-first-contact.bmp");
            diplomacyChooser=true;yield return Shot(folder,"4e-diplomacy-chooser.bmp");diplomacyChooser=false;
            // The native peoples of the parallel worlds in diplomacy (this throwaway game only).
            {int demons=Enumerable.Range(1,world.civCount-1).FirstOrDefault(o=>world.nations[o].civ==33);if(demons>0){for(int o=1;o<world.civCount;o++)if(world.IsNativeNation(o))world.met[o]=true;detailsScreen="Diplomacy";diplomacyChooser=true;yield return Shot(folder,"4f-natives-chooser.bmp");diplomacyChooser=false;diplomacyPartner=demons;ResetDiplomacyUI();yield return Shot(folder,"4g-demon-talks.bmp");for(int o=1;o<world.civCount;o++)if(world.IsNativeNation(o))world.met[o]=false;}}
            detailsScreen="";
            // A revealed, zoomed-out view so coastlines and banks are visible (this throwaway game only).
            detailsScreen="";foreach(var t in world.tiles){t.seen=true;t.rememberedTerrain=t.terrain;t.rememberedResource=t.resource;t.rememberedOwner=t.owner;t.rememberedRoad=t.road;t.rememberedFarm=t.farm;t.rememberedMine=t.mine;t.rememberedFort=t.fort;}
            isoWidth=48;ClearIso();
            // Every gateway counts as found from here, so the gate scene does not cover the map pictures that follow.
            {if(world.gatesFound==null)world.gatesFound=new System.Collections.Generic.List<int>();for(int gi=0;gi<world.tiles.Length;gi++)if(world.tiles[gi].gateLink>0&&!world.gatesFound.Contains(gi))world.gatesFound.Add(gi);gateScene=null;gateScenePicture=null;}
            yield return Shot(folder,"5-world.bmp");
            var coast=world.tiles.FirstOrDefault(t=>!PixelArt.IsWater(t.terrain)&&world.At(t.x,t.y+1)!=null&&PixelArt.IsWater(world.At(t.x,t.y+1).terrain)&&world.At(t.x-1,t.y)!=null&&!PixelArt.IsWater(world.At(t.x-1,t.y).terrain));
            if(coast!=null){isoWidth=96;FocusTile(coast.x,coast.y);}
            yield return Shot(folder,"6-coast-close.bmp");
            // Close views of hills and dry steppe in full daylight (this throwaway game only; Satellites shows every tile).
            {int sat=TechnologyCatalog.Index("satellites");bool had=world.tech[sat];world.tech[sat]=true;
             var hill=world.tiles.Where(t=>t.terrain==2).OrderByDescending(t=>Enumerable.Range(0,9).Count(k=>{var n=world.Step(t.x,t.y,k%3-1,k/3-1);return n!=null&&n.terrain==2;})).FirstOrDefault();
             if(hill!=null){isoWidth=128;FocusTile(hill.x,hill.y);yield return Shot(folder,"6a-hills.bmp");}
             var steppe=world.tiles.Where(t=>t.terrain==20||t.terrain==0).OrderByDescending(t=>Enumerable.Range(0,9).Count(k=>{var n=world.Step(t.x,t.y,k%3-1,k/3-1);return n!=null&&n.terrain==t.terrain;})*10+(t.terrain==20?5:0)).FirstOrDefault();
             if(steppe!=null){isoWidth=128;FocusTile(steppe.x,steppe.y);yield return Shot(folder,"6a2-open-land.bmp");}
             world.tech[sat]=had;}
            // A grown, walled medieval capital with farmsteads around it (this throwaway game only).
            if(city!=null){city.pop=11;city.walls=true;city.granary=true;city.library=true;if(!city.buildings.Contains(36))city.buildings.Add(36);if(!city.buildings.Contains(31))city.buildings.Add(31);
                world.tech[TechnologyCatalog.Index("feudalism")]=true;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=world.Step(city.x,city.y,dx,dy);if(n!=null)n.owner=0;}
                isoWidth=128;FocusTile(city.x,city.y);}
            yield return Shot(folder,"6b-grown-city.bmp");
            // A port with ships (this throwaway game only): the nearest stretch of sea to the capital gets a port, a road, a Galley and a Boat.
            if(city!=null){var sea=world.tiles.Where(t=>t.terrain==4).OrderBy(t=>world.Distance(t.x,t.y,city.x,city.y)).FirstOrDefault();
                if(sea!=null){foreach(var t in world.tiles)if(world.Distance(t.x,t.y,city.x,city.y)<=3&&!World.IsImpassable(t.terrain))t.owner=0;
                    world.tech[TechnologyCatalog.Index("engineering")]=true;world.tech[TechnologyCatalog.Index("sailing")]=true;
                    if(!city.buildings.Contains(World.PortBuilding))city.buildings.Add(World.PortBuilding);var port=world.PortTile(city);
                    if(port!=null){foreach(var t in world.tiles)if(world.Distance(t.x,t.y,city.x,city.y)<=world.Distance(port.x,port.y,city.x,city.y)&&world.Distance(t.x,t.y,port.x,port.y)<=world.Distance(city.x,city.y,port.x,port.y)&&!World.IsImpassable(t.terrain))t.road=true;
                        world.UpdatePortLinks();var g=world.LaunchTile(city,World.GalleyUnit);if(g!=null)world.Add(0,World.GalleyUnit,g.x,g.y);var b=world.LaunchTile(city,World.WarGalleyUnit);if(b!=null)world.Add(0,World.BoatUnit,b.x,b.y);
                        isoWidth=96;FocusTile(port.x,port.y);}}}
            yield return Shot(folder,"6c-harbour.bmp");
            // Zoomed all the way out once the world is known to be round (Mysticism folds in astronomy).
            world.tech[TechnologyCatalog.Index("mysticism")]=true;isoWidth=32;IsoZoom(-1);
            yield return Shot(folder,"7-globe.bmp");
            // An ancient gateway, each parallel world beyond it and the Realms screen switcher (this throwaway game only).
            {var g=world.tiles.FirstOrDefault(t=>t.realm==0&&t.gateLink>0);if(g!=null){globeZoom=false;diamondView=true;isoWidth=128;FocusTile(g.x,g.y);yield return Shot(folder,"9a-gateway.bmp");foreach(var gt in world.tiles.Where(t=>t.gateLink>0&&t.realm==0).ToList())world.OpenGate(gt);yield return Shot(folder,"9a2-gateway-open.bmp");StartGateScene(g);gateScenePicture=null;yield return Shot(folder,"9a3-gate-open-scene.bmp");gateScene=null;gateScenePicture=null;
              foreach(int r in new[]{3,1,2,4,5}){var gate=world.tiles.FirstOrDefault(t=>t.realm==r&&t.gateLink>0);if(gate==null)continue;var visitor=world.Add(0,2,gate.x,gate.y);world.Reveal();selected=visitor.id;isoWidth=96;FocusTile(gate.x,gate.y);yield return Shot(folder,"9b-realm-"+r+".bmp");}
              detailsScreen="Atlas";yield return Shot(folder,"9c-realms-screen.bmp");legendsOpen=true;legendsWorld=3;yield return Shot(folder,"9d-legends.bmp");legendsPeople=CivilisationCatalog.PeoplesOf(3).Last();yield return Shot(folder,"9e-legend-people.bmp");legendsPeople=-1;legendsOpen=false;civLoreOpen=false;detailsScreen="";ShowRealm(0);isoWidth=96;}}
            // Classic view scrolled across the east-west seam.
            globeZoom=false;diamondView=false;tilePixels=48;mapScroll=new Vector2(world.Width*tilePixels-420,Mathf.Max(0,world.Height*tilePixels/2-300));
            yield return Shot(folder,"8-classic-wrap.bmp");
            PlayerPrefs.SetInt("RealmTutorialOn",keepTutorialOn);PlayerPrefs.SetInt("RealmTutorialStep",keepTutorialStep);PlayerPrefs.Save();
            Application.Quit();
        }
    }
}
