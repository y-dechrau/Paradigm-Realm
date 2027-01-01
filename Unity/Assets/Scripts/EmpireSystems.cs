using System;
using System.Linq;
using System.Collections.Generic;
namespace ParadigmRealm {
[Serializable] public class TradeRoute {public int origin,destination,originOwner,destinationOwner;}
public partial class World {
    public List<TradeRoute> tradeRoutes=new List<TradeRoute>();
    public static readonly string[] Governments={"Tribal rule","Monarchy","Republic","Democracy","Collectivism"};
    public static readonly string[] GovernmentTech={"","laws","philosophy","printing","industrialisation"};
    public static readonly string[] GovernmentEffects={"6 free unit upkeep; basic economy", "8 free unit upkeep; +1 content/city", "2 free unit upkeep; +2 gold and +2 science/city", "No free unit upkeep; +3 gold and +4 science/city; overseas wars cause unrest", "10 free unit upkeep; +3 production/city, -2 science"};
    public static bool IsWonder(int b){return b>=60&&b<=64;}
    public static bool IsProject(int b){return b>=70&&b<=72;}
    public bool OwnWonder(int owner,int id){return cities.Any(c=>c.owner==owner&&HasBuilding(c,id));}
    public bool AdjacentWater(City c){for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){if(dx==0&&dy==0)continue;var t=Step(c.x,c.y,dx,dy);if(t!=null&&(t.terrain==4||t.terrain==6||t.terrain==12))return true;}return false;}
    public int GovernmentSupport(int owner){return new[]{6,8,2,0,10}[nations[owner].government];}
    public bool ChangeGovernment(int owner,int government){if(owner<0||owner>=civCount||government<0||government>=Governments.Length||result!="")return false;var n=nations[owner];if(n.government==government||n.revolution>0||(government>0&&!HasTech(owner,GovernmentTech[government])))return false;n.government=government;n.revolution=2;if(owner==0)Note("Revolution: two turns of reduced output before "+Governments[government]+".");return true;}
    public int ExtraHappiness(City c){var n=nations[c.owner];return c.entertainers*2+n.luxury*2+(n.government==1?1:0)+(HasBuilding(c,36)?2:0)+(HasBuilding(c,CathedralBuilding)?3:0)+(HasBuilding(c,42)?3:0)+(OwnWonder(c.owner,61)?2:0)-(n.revolution>0?2:0)-(n.government==3&&units.Any(u=>u.owner==c.owner&&Power[u.type]>0&&At(u.x,u.y).owner>=0&&At(u.x,u.y).owner!=c.owner&&AtWar(c.owner,At(u.x,u.y).owner))?2:0);}
    public void NormaliseSpecialists(City c){while(c.scientists+c.merchants+c.entertainers>c.pop){if(c.scientists>0)c.scientists--;else if(c.merchants>0)c.merchants--;else c.entertainers--;}}
    public bool AdjustSpecialist(City c,int type,int delta){if(c==null||!cities.Contains(c)||result!=""||type<0||type>2||(delta!=1&&delta!=-1))return false;int value=type==0?c.scientists:type==1?c.merchants:c.entertainers;if(delta<0&&value==0||delta>0&&c.scientists+c.merchants+c.entertainers>=c.pop)return false;if(type==0)c.scientists+=delta;else if(type==1)c.merchants+=delta;else c.entertainers+=delta;return true;}
    // With a Sewer system cities grow to 20, to 30 with Electricity and 40 with Computing, so the work area keeps widening
// to size 30 (owner request, 31 Oct).
public int GrowthLimit(City c){return ResourceGrowth(c)+(HasBuilding(c,41)?20+(HasTech(c.owner,"electricity")?10:0)+(HasTech(c.owner,"computers")?10:0):HasBuilding(c,37)?12:FreshWater(c.x,c.y)?8:6);}
    void ApplyEmpireYields(City c,ref int food,ref int production,ref int science,ref int goldYield){var n=nations[c.owner];science+=c.scientists*3+(n.capital==c.id?DiplomaticScience(c.owner):0);goldYield+=c.merchants*3;
        // Stage 8: flat building bonuses as the design states (University +3); research pacts count once, at the capital.
        if(HasBuilding(c,38))science+=3;if(HasBuilding(c,MonasteryBuilding))science+=2;if(HasBuilding(c,40))production=production*3/2;
        if(OwnWonder(c.owner,60))science+=3;if(OwnWonder(c.owner,62))goldYield+=3;
        if(n.government==2){science+=2;goldYield+=2;}if(n.government==3){science+=4;goldYield+=3;}if(n.government==4){production+=3;science=Math.Max(1,science-2);}
        if(HasBuilding(c,39))goldYield+=3;
        if(n.revolution>0){production=Math.Max(1,production/2);science=Math.Max(1,science/2);goldYield/=2;}
    }
    public static string BuildingEffect(int b){switch(b){case 64:return "WORLD WONDER: opens the nearest sealed gateway within 10 tiles";case 65:return "PROJECT: your people study the nearest unexplained place within 8 tiles until they understand what it is";case 66:return "PROJECT: repairs the nearest damaged gateway within 8 tiles";case World.ShrineBuilding:return "+1 faith; the first teachings work in cities with one";case World.StableBuilding:return "Riders (Horseman, Knight, Cavalry) can be raised in this town";case World.KennelBuilding:return "Keeps 2 Wolf Rider formations, raised in this town";case 7:return "Retains food after growth";case 8:return "+2 science";case 9:return "+2 defence for units in the city";case 30:return "+3 production";case 31:return "+2 gold";case 32:return "New units start as Veterans; units in this city heal fully each turn";case 33:return "+2 content citizens";case 34:return "Reduces city upkeep by 2";case 35:return "+2 healing in city";case 36:return "+2 content citizens, +2 faith; spreads your faith further and holds the city to it";case 37:return "Allows population up to 12";case 38:return "+3 science";case 39:return "+3 gold";case 40:return "+50% production before government bonuses";case 41:return "Allows population up to 20";case 42:return "+3 content citizens";case 43:return "+1 food per worked water tile";case 44:return "On the coast of the city's territory; while a road joins it to the city: +2 gold, +1 food on worked sea resources, builds Galleys and War Galleys";case 60:return "WORLD WONDER: +3 science in all your cities";case 61:return "WORLD WONDER: +2 content citizens in all your cities";case 62:return "WORLD WONDER: +3 gold in all your cities";case 63:return "WORLD WONDER: all new units start as Veterans";case 70:case 71:case 72:return "TRANSCENDENCE: stage "+(b-69)+" of 3; activates over "+ProjectActivationBase+" turns. Complete all three to win. Losing this city loses the project.";default:return "";}}
    public int RushPrice(City c,bool building){int b=building?c.buildingProject:c.build;if(b<0)return 0;int progress=building?c.buildingProduction:c.production;return Math.Max(0,CostFor(c,b)-progress)*2*(progress==0?2:1);}
    public bool Rush(City c,bool building){if(c==null||c.owner!=0||result!="")return false;int b=building?c.buildingProject:c.build,price=RushPrice(c,building);if(b<0||IsProject(b)||BuildReason(c,b)!=""||price<=0||gold<price)return false;gold-=price;nations[0].gold=gold;if(building)c.buildingProduction=CostFor(c,b);else c.production=CostFor(c,b);Note(c.name+": paid "+price+" gold; project ready next turn (unit space permitting).");return true;}
    public bool RouteActive(TradeRoute r){var a=cities.Find(c=>c.id==r.origin);var b=cities.Find(c=>c.id==r.destination);return a!=null&&b!=null&&a.owner==r.originOwner&&b.owner==r.destinationOwner&&!AtWar(a.owner,b.owner)&&!Embargoed(a.owner,b.owner);}
    public int TradeIncome(int owner){return tradeRoutes.Where(RouteActive).Sum(r=>(r.originOwner==owner?3:0)+(r.destinationOwner==owner?3:0));}
    public string TradeReason(Unit u,City c){if(u==null||c==null||u.type!=11||!units.Contains(u)||u.moves<=0)return "Caravan needs movement";var origin=cities.Find(a=>a.id==u.homeCity&&a.owner==u.owner);if(origin==null)return "No surviving home city";if(origin==c||Distance(origin.x,origin.y,c.x,c.y)<4)return "Choose another, more distant city";if(Distance(u.x,u.y,c.x,c.y)>1)return "Move beside the destination city";if(c.owner!=u.owner&&Embargoed(u.owner,c.owner))return "Rivalry blocks trade";if(c.owner!=u.owner&&(AtWar(u.owner,c.owner)||!CanEnter(u.owner,At(c.x,c.y))))return "Requires peaceful open borders";if(tradeRoutes.Any(r=>r.origin==origin.id&&r.destination==c.id||r.origin==c.id&&r.destination==origin.id))return "These cities already trade";if(tradeRoutes.Count(r=>r.origin==origin.id||r.destination==origin.id)>=3||tradeRoutes.Count(r=>r.origin==c.id||r.destination==c.id)>=3)return "A city already has three routes";return "";}
    public bool DeliverCaravan(Unit u,City c){if(result!=""||TradeReason(u,c)!="")return false;var origin=cities.Find(a=>a.id==u.homeCity);int reward=20+Distance(origin.x,origin.y,c.x,c.y)*2+(c.owner!=u.owner?20:0)+KingdomRouteGold(u);tradeRoutes.Add(new TradeRoute{origin=origin.id,destination=c.id,originOwner=u.owner,destinationOwner=c.owner});if(u.owner==0){gold+=reward;nations[0].gold=gold;Note("Trade established: "+origin.name+" to "+c.name+". +"+reward+" gold; +3 gold/turn per endpoint while peaceful.");}else nations[u.owner].gold+=reward;units.Remove(u);return true;}
    public bool HelpWonder(Unit u,City c){if(result!=""||u==null||c==null||!units.Contains(u)||u.type!=11||u.owner!=c.owner||Distance(u.x,u.y,c.x,c.y)>1||u.moves<=0||!IsWonder(c.buildingProject)||BuildReason(c,c.buildingProject)!="")return false;c.buildingProduction+=40;units.Remove(u);if(c.owner==0)Note("Caravan supplied 40 production to "+BuildName(c.buildingProject)+".");return true;}
    // A caravan with nowhere to deliver keeps walking its order rather than planning a new one every turn, and tries again only now and then.
    void AICaravan(Unit u){if(gatesLocked&&IsNativeNation(u.owner)&&(turn+u.id)%4!=0)return;var target=cities.Where(c=>Distance(u.x,u.y,c.x,c.y)<=1&&TradeReason(u,c)=="").FirstOrDefault();if(target!=null){DeliverCaravan(u,target);return;}if(u.hasOrder){ContinueOrder(u);return;}if((turn+u.id)%5!=0)return;/* caravans keep to roads (21 Dec 2026): the nearest of its own towns far enough to trade with that a road leads to */var home=cities.Find(c=>c.id==u.homeCity);foreach(var c in cities.Where(c=>c.owner==u.owner&&c.id!=u.homeCity&&(home==null||Distance(home.x,home.y,c.x,c.y)>=4)).OrderBy(c=>Distance(u.x,u.y,c.x,c.y)).Take(8)){if(Distance(u.x,u.y,c.x,c.y)<=1)continue;if(Order(u,c.x,c.y))return;}}
    public bool GiftGold(int other){if(result!=""||other<1||other>=civCount||!met[other]||war[other]||gold<25)return false;gold-=25;nations[0].gold=gold;nations[other].gold+=25;nations[other].relations=Math.Min(100,nations[other].relations+10);AddOpinion(other,0,OpinionMods.Gifts,10);Note("Gift to "+NationName(other)+": relations improved.");return true;}
    public int TechPrice(int id){return Math.Max(25,ResearchCost(id)/2);}
    public bool BuyTechnology(int other,int id){if(result!=""||other<1||other>=civCount||id<0||id>=TechnologyCatalog.Count||!met[other]||war[other]||!nations[other].tech[id]||!AvailableTech().Contains(id)||gold<TechPrice(id)||Opinion(other,0)<0||Embargoed(0,other))return false;gold-=TechPrice(id);nations[0].gold=gold;nations[other].gold+=TechPrice(id);tech[id]=true;nations[0].tech=tech;if(research==id){research=AvailableTech().OrderBy(t=>ResearchCost(t)).DefaultIfEmpty(-1).First();nations[0].research=research;science=research<0?0:nations[0].progress[research];}Note("Purchased "+TechNames[id]+" from "+NationName(other)+".");OldWorldLearned(0,id);CheckVictory();return true;}
    public string CombatPreview(Unit attacker,int x,int y){
        if(attacker==null||Power[attacker.type]==0||!VisibleTo(attacker.owner,x,y)||Distance(attacker.x,attacker.y,x,y)!=1)return "";
        var enemy=BestDefender(attacker,x,y);if(enemy==null)return "";
        return ExchangeText(attacker,enemy,"Attack")+DefenceNote(x,y)+SiegeNote(attacker,x,y)+(AtWar(attacker.owner,enemy.owner)?"":" Declares war.");
    }
    // Hills, forest, rivers and mountains add to the defender's strength (owner request, 8 Nov 2026: shown wherever a battle is judged).
    public string DefenceNote(int x,int y){var t=At(x,y);if(t==null)return "";int d=TerrainDefence(t.terrain);return (d>0?" Defender's "+LandName(t.terrain,t.x,t.y).ToLower()+": +"+d+" defence (included).":"")+(t.terrain==17?" "+char.ToUpper(BurnPlace(t)[0])+BurnPlace(t).Substring(1)+": land units lose "+VolcanoDamage+" health entering it and each turn they stay"+(t.realm==Infernal.Realm&&HasRealms?", less with the lore of the Depths.":"."):"");
    }
    // Exact outcome of one exchange, as the real attack will resolve it (combat is deterministic).
    public string ExchangeText(Unit attacker,Unit enemy,string kind){
        int dealt,taken;Exchange(attacker,enemy,out dealt,out taken);var group=IsRanged(attacker.type)?new List<Unit>{attacker}:AttackGroup(attacker,enemy.x,enemy.y);int a=GroupAttack(group,enemy),d=Strength(enemy,attacker,true)*CityRatio(attacker,enemy);int share=group.Count>1?(taken+group.Count-1)/group.Count:taken;
        return kind+" preview: "+(group.Count>1?"Stack of "+group.Count:UnitNames[attacker.type])+" "+a+" vs "+UnitNames[enemy.type]+" "+d+". You deal "+dealt+" (enemy health "+enemy.hp+" to "+Math.Max(0,enemy.hp-dealt)+(enemy.hp<=dealt?", destroyed":"")+"), you take "+taken+(taken==0?" (no retaliation against ranged attacks)":group.Count>1?" shared across the stack, about "+share+" each":" (your health "+attacker.hp+" to "+Math.Max(0,attacker.hp-taken)+(attacker.hp<=taken?", destroyed":"")+")")+".";
    }
    public string RangedPreview(Unit attacker,Unit target){var e=target==null?null:BestDefender(attacker,target.x,target.y);return e==null?"":ExchangeText(attacker,e,"Ranged");}
    void SeedVillages(){var r=new Random(seed^317);foreach(var t in tiles)if(t.blight==0&&!Barren(t.terrain)&&cities.All(c=>Distance(c.x,c.y,t.x,t.y)>4)&&units.All(u=>Distance(u.x,u.y,t.x,t.y)>4)&&r.Next(60)==0)t.village=true;}
    // Tribal villages (owner request): the first visitor still gets a gift (gold, research, or healing and a victory); any
    // civilisation whose unit occupies the village gains the tribe's local knowledge (the land within 4 tiles is revealed)
    // and its allegiance. A village allied to a civilisation pays it tax every turn while the village lies inside that
    // civilisation's borders or within 4 tiles of them. Another civilisation can win the village over by occupying it.
    void VisitVillage(Unit u){var t=At(u.x,u.y);if(!t.village||t.villageOwner==u.owner)return;
        if(t.villageOwner<0){int reward=new Random(seed^u.x*73^u.y*997).Next(3);string message;if(reward==0){nations[u.owner].gold+=30;if(u.owner==0)gold+=30;message="30 gold";}else if(reward==1){int researchId=u.owner==0?research:nations[u.owner].research;if(researchId>=0){nations[u.owner].progress[researchId]+=20;if(u.owner==0)science+=20;}message="20 research points";}else{u.hp=10;Victory(u);message="full healing and a victory towards the next rank";}if(u.owner==0)Note("Tribal village: "+message+".");}
        int before=t.villageOwner;t.villageOwner=u.owner;
        foreach(var near in tiles)if(Distance(near.x,near.y,t.x,t.y)<=4)LearnTile(u.owner,near);
        if(u.owner==0)Note("The tribe shares its knowledge of the land around it and pledges allegiance"+(before>=0?" (won over from "+NationName(before)+")":"")+"; it pays "+VillageTax+" gold a turn while within 4 tiles of your borders.");
        else if(before==0)Note("A tribal village has been won over by "+NationName(u.owner)+".");}
    public const int VillageTax=2;
    public bool VillageInReach(int owner,Tile t){if(t.owner==owner)return true;for(int dy=-4;dy<=4;dy++)for(int dx=-4;dx<=4;dx++){var n=StepIn(t.x,t.y,dx,dy,4);if(n!=null&&n.owner==owner)return true;}return false;}
    public int VillageTribute(int owner){int sum=0;foreach(var t in tiles)if(t.village&&t.villageOwner==owner&&VillageInReach(owner,t))sum+=VillageTax;return sum;}
    // Scouts and every combat unit can explore on their own (owner request); exploring stops when an enemy comes near.
    public static bool CanExplore(int type){return type==3||Power[type]>0||IsNaval(type);}
    public bool AutoExplore(Unit u){if(u==null||u.owner!=0||!units.Contains(u)||!CanExplore(u.type)||result!="")return false;CancelActivity(u);u.exploring=true;exploreAsked=true;ExploreStep(u);exploreAsked=false;return true;}
    // Told to explore with nothing left to find, a unit says why and keeps watch, so it is not asked about again every turn (owner, 1 Jan
    // 2027: "the boat is waiting for orders, selecting explore makes no difference": it had seen all the shore a Boat can reach).
    [NonSerialized] bool exploreAsked;
    void NothingToExplore(Unit u){bool asked=exploreAsked;StopExploring(u,(u.type==BoatUnit?"has seen every shore it can reach. A Boat must stay beside land; a Galley can cross open sea.":"has explored everything it can reach.")+(asked?" It keeps watch here until you give it an order.":""));if(asked)u.sentry=true;}
    // Auto-explore: a breadth-first search over known, enterable land finds the nearest tile beside unexplored ground, and the
    // unit follows a proper route there, so it no longer gets stuck in dead ends (owner request).
        // An explorer never waits in silence (owner report, 6 Dec 2026: "a warrior became stuck while automatically exploring"; measured
        // with Editor/ExploreProbe.cs: explorers stood still for many turns while recovering from a beast, or held by beasts they
        // would not pass). Every wait now has an end and a reason the player is told:
        //  - recovering: a healed unit explores on at once, even with a hunter near; a hurt one that cannot get clear and heal within
        //    RecoverLimit turns stops exploring;
        //  - a Scout with no way past the animals it keeps clear of stops after HeldLimit turns;
        //  - a target whose route turned out blocked is left alone for FailedTurns turns and another is chosen in the same turn;
        //  - whatever the cause, an explorer that has not moved for StuckLimit turns stops exploring.
        // Stopping only clears the order: nothing is moved or revealed, and the unit then counts as idle, so the player is asked.
        public const int RecoverLimit=12,HeldLimit=3,FailedTurns=3,StuckLimit=5;
        [NonSerialized] Dictionary<int,int> recoverSince,heldSince,exploreCell,exploreCellTurn,exploreWait;[NonSerialized] Dictionary<int,Dictionary<int,int>> exploreFailed;
        void ExploreGuard(){if(recoverSince==null){recoverSince=new Dictionary<int,int>();heldSince=new Dictionary<int,int>();exploreCell=new Dictionary<int,int>();exploreCellTurn=new Dictionary<int,int>();exploreWait=new Dictionary<int,int>();exploreFailed=new Dictionary<int,Dictionary<int,int>>();}if(exploreClaims==null)exploreClaims=new Dictionary<int,int>();}
        void ForgetExplorer(Unit u){ExploreGuard();recoverSince.Remove(u.id);heldSince.Remove(u.id);exploreCell.Remove(u.id);exploreCellTurn.Remove(u.id);exploreWait.Remove(u.id);exploreFailed.Remove(u.id);exploreClaims.Remove(u.id);}
        void StopExploring(Unit u,string why){u.exploring=false;u.recover=false;ForgetExplorer(u);if(u.owner==0&&why!="")Note(UnitNames[u.type]+" "+why);}
        // What an exploring unit is doing, for its card: 0 exploring, 1 recovering from a beast, 2 held by wild animals.
        public int ExploreWait(Unit u){int k;return u!=null&&u.exploring&&exploreWait!=null&&exploreWait.TryGetValue(u.id,out k)?k:u!=null&&u.exploring&&u.recover?1:0;}
        public string ExploreActivity(Unit u){int k=ExploreWait(u);return k==1?"Recovering ("+u.hp+"/10), then exploring on":k==2?"Waiting: wild animals block the way":"Auto-exploring";}
        void ExploreStep(Unit u){
            ExploreGuard();
            // Nobody wanders about on sick ground by themselves (1 Jan 2027, HushedLand.cs).
            if(u.owner==0&&At(u.x,u.y).blight>0&&!HushProof(0)){StopExploring(u,"will not explore the sick land by itself: lead it, and watch its health.");return;}
            // The watchdog: where the unit stood when it last moved, and since which turn.
            {int cell=u.y*Width+u.x,was;if(!exploreCell.TryGetValue(u.id,out was)||was!=cell){exploreCell[u.id]=cell;exploreCellTurn[u.id]=turn;}}
            if(u.recover){
                if(!Recover(u)){
                    if(!units.Contains(u))return;exploreWait[u.id]=1;int since;if(!recoverSince.TryGetValue(u.id,out since)){since=turn;recoverSince[u.id]=turn;}
                    if(turn-since>=RecoverLimit)StopExploring(u,"cannot get clear of the wild animals to heal, and has stopped exploring.");
                    return;}
                recoverSince.Remove(u.id);exploreCell[u.id]=u.y*Width+u.x;exploreCellTurn[u.id]=turn;}
            exploreWait.Remove(u.id);
            if(turn-exploreCellTurn[u.id]>=StuckLimit){StopExploring(u,"has found no way onward for "+StuckLimit+" turns, and has stopped exploring.");return;}
            // Targets that failed lately are left alone until their turn comes round again.
            Dictionary<int,int> failed;if(exploreFailed.TryGetValue(u.id,out failed)){foreach(int cell in failed.Where(p=>p.Value<=turn).Select(p=>p.Key).ToList())failed.Remove(cell);}
            // The route to the target is plotted once and walked step by step; it is re-plotted only when a step is blocked or the
            // target is reached (owner report, 21 Nov 2026: re-plotting it before every step made explorers 140 ms of each turn).
            for(int guard=0;guard<4&&u.exploring&&u.moves>0&&units.Contains(u);guard++){
                if(VisibleThreat(u)){StopExploring(u,"stopped exploring: enemy nearby.");return;}
                // Nearest land tile beside undiscovered ground (owner request); one the unit cannot reach is skipped, not a reason to stop.
                var skip=failed!=null?new HashSet<int>(failed.Keys):new HashSet<int>();Tile target=null;List<Tile> path=null;var beasts=u.type==3?AnimalsInSight(u):null;
                // A tribal village nobody has visited, seen within reach, comes first (owner request, 1 Dec 2026); then exploring goes on.
                target=VillageLure(u,beasts,out path);if(target!=null&&skip.Contains(target.y*Width+target.x)){target=null;path=null;}if(target!=null)exploreClaims[u.id]=target.y*Width+target.x;else
                for(int tries=0;tries<6;tries++){long tT=System.Diagnostics.Stopwatch.GetTimestamp();target=ExploreTarget(u,skip,beasts);if(decisionTimes!=null)AddProfile("explore: find target",tT);if(target==null)break;long tR=System.Diagnostics.Stopwatch.GetTimestamp();path=Route(u,target.x,target.y);if(decisionTimes!=null)AddProfile(path.Count>0?"explore: route found":"explore: route failed",tR);if(path.Count>0&&(beasts==null||!path.Take(4).Any(p=>NearBeast(p,beasts)))){exploreClaims[u.id]=target.y*Width+target.x;break;}skip.Add(target.y*Width+target.x);target=null;}
                if(target==null){
                    // Animals in the way: a Scout waits for them to move on, but not for ever.
                    if(beasts!=null&&beasts.Count>0){exploreWait[u.id]=2;int since;if(!heldSince.TryGetValue(u.id,out since)){since=turn;heldSince[u.id]=turn;}if(turn-since>=HeldLimit)StopExploring(u,"is hemmed in by wild animals, and has stopped exploring.");return;}
                    // Only blocked for now (a unit in the way, a full tile): wait for the way to clear; the watchdog ends a wait that does not.
                    if(failed!=null&&failed.Count>0)return;
                    NothingToExplore(u);return;}
                heldSince.Remove(u.id);
                bool blocked=false;foreach(var t in path){if(!u.exploring||!units.Contains(u))return;if(VisibleThreat(u)){StopExploring(u,"stopped exploring: enemy nearby.");return;}if(u.moves<StepCost(u,u.x,u.y,t))return;if(!Move(u,t.x,t.y)){blocked=true;break;}exploreCell[u.id]=u.y*Width+u.x;exploreCellTurn[u.id]=turn;}
                if(!blocked)continue;
                // The way was shut (another people's unit, a full tile, a border): leave this target for a few turns and choose again now.
                if(!units.Contains(u)||!u.exploring)return;
                if(failed==null){failed=new Dictionary<int,int>();exploreFailed[u.id]=failed;}failed[target.y*Width+target.x]=turn+FailedTurns;exploreClaims.Remove(u.id);
            }
        }
    // Explorers detour to tribal villages (owner request, 1 Dec 2026: "when scouts or military units are exploring if they spot a
    // village for the first time they should detour to it and then continue to explore"): the nearest village this civilisation
    // knows of that no civilisation has visited yet, within VillageLureReach tiles and VillageLureSteps steps by road or field, on
    // the explorer's own world, not claimed by another of its explorers, and with no beast near the first steps. Stepping onto it
    // is the visit (VisitVillage in Move), after which it is no longer a lure and the unit explores on.
    public const int VillageLureReach=10,VillageLureSteps=14;
    Tile VillageLure(Unit u,List<Animal> beasts,out List<Tile> path){
        path=null;if(IsNaval(u.type))return null;var here=At(u.x,u.y);if(here==null)return null;var known=nations[u.owner].known;
        var others=units.Where(a=>a!=u&&a.owner==u.owner&&a.exploring).Select(ExploreClaim).ToList();
        foreach(var t in TilesAround(u.x,u.y,VillageLureReach).Where(t=>t.village&&t.villageOwner<0&&t.realm==here.realm&&known[t.y*Width+t.x]&&!others.Contains(t.y*Width+t.x)).OrderBy(t=>Distance(u.x,u.y,t.x,t.y))){
            if(!CanEnter(u.owner,t)||units.Any(a=>a.owner!=u.owner&&a.x==t.x&&a.y==t.y))continue;
            var route=Route(u,t.x,t.y);if(route.Count==0||route.Count>VillageLureSteps)continue;
            if(beasts!=null&&route.Take(4).Any(p=>NearBeast(p,beasts)))continue;
            path=route;return t;}
        return null;}
    internal void AutoExploreStepForChecks(Unit u){ExploreStep(u);}
    internal string ExploreReasonForChecks(Unit u,int x,int y){var known=nations[u.owner].known;var seen=new HashSet<int>{u.y*Width+u.x};var q=new Queue<Tile>();q.Enqueue(At(u.x,u.y));int reach=0,edge=0,shutLand=0,shutBorder=0;while(q.Count>0){var t=q.Dequeue();reach++;bool e=false;foreach(var n in TilesAround(t.x,t.y,1)){int i=n.y*Width+n.x;if(!known[i]){e=true;continue;}if(!seen.Add(i))continue;if(Sailable(n.terrain)&&!Passable(u,n,n.terrain)){shutLand++;continue;}if(!Passable(u,n,n.terrain))continue;if(!CanEnter(u.owner,n)){shutBorder++;continue;}q.Enqueue(n);}if(e)edge++;}return "reaches "+reach+" tiles, "+edge+" beside the unknown; "+shutLand+" open-sea tiles and "+shutBorder+" foreign tiles shut; threat "+VisibleThreat(u);}
    internal Tile VillageLureForChecks(Unit u){List<Tile> p;return VillageLure(u,null,out p);}
    // Scouts keep two clear tiles from any wild animal they can see (owner request, 6 Nov 2026).
    const int ScoutGap=2;
    List<Animal> AnimalsInSight(Unit u){var seen=new List<Animal>();if(!wildlife||animals==null)return seen;foreach(var a in animals)if(Distance(u.x,u.y,a.x,a.y)<=12&&VisibleTo(u.owner,a.x,a.y))seen.Add(a);return seen;}
    bool NearBeast(Tile t,List<Animal> beasts){foreach(var a in beasts)if(Distance(t.x,t.y,a.x,a.y)<=ScoutGap)return true;return false;}
    // An explorer that a hunter attacked (owner request, 8 Nov 2026) keeps moving away from every hunter within four tiles, then
    // rests where it is until healed (a unit that does not move heals), then explores on. True once it may explore again.
    const int RecoverGap=4;
    bool Recover(Unit u){
        Func<Tile,int> gap=t=>{int least=99;if(animals!=null)foreach(var a in animals)if(a.hp>0&&AnimalCatalog.Carnivore[a.kind]){int d=Distance(t.x,t.y,a.x,a.y);if(d<least)least=d;}return least;};
        for(int guard=0;guard<12&&u.moves>0&&units.Contains(u);guard++){
            var here=At(u.x,u.y);int now=gap(here);if(now>=RecoverGap)break;Tile best=null;int bestGap=now;
            for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){
                if(dx==0&&dy==0)continue;var n=Step(u.x,u.y,dx,dy);if(n==null||IsWater(n.terrain)&&!IsNaval(u.type)||!IsNaval(u.type)&&(IsImpassable(n.terrain)||Barren(n.terrain))||!CanEnter(u.owner,n)||AnimalAt(n.x,n.y)!=null)continue;
                if(units.Any(a=>a.owner!=u.owner&&a.x==n.x&&a.y==n.y)||!Capacity(u,n.x,n.y)||u.moves<StepCost(u,u.x,u.y,n))continue;
                int g=gap(n);if(g>bestGap){bestGap=g;best=n;}
            }
            if(best==null||!Move(u,best.x,best.y))break;
        }
        if(!units.Contains(u))return false;
        // A healed unit explores on even with a hunter still near (6 Dec 2026: hunters stalk, so waiting for them to leave never ended).
        if(u.hp<10)return false;
        u.recover=false;if(u.owner==0)Note(UnitNames[u.type]+" has recovered and explores on.");return true;
    }
    // Several explorers spread out (owner request, 8 Nov 2026): each claims the frontier tile it heads for, and a tile is chosen by
    // how much unknown land it would uncover, how far it is, and how close it lies to another explorer's claim or position.
    [NonSerialized] Dictionary<int,int> exploreClaims=new Dictionary<int,int>();
    public int ExploreClaim(Unit u){int cell;return exploreClaims!=null&&exploreClaims.TryGetValue(u.id,out cell)?cell:-1;}
    int UnknownAround(Tile t,bool[] known){int n=0;for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){var k=StepIn(t.x,t.y,dx,dy,2);if(k!=null&&!known[k.y*Width+k.x])n++;}return n;}
    Tile ExploreTarget(Unit u,HashSet<int> skip=null,List<Animal> beasts=null){
        if(exploreClaims==null)exploreClaims=new Dictionary<int,int>();
        var others=units.Where(a=>a!=u&&a.owner==u.owner&&(a.exploring||a.owner!=0&&a.type==3&&u.type==3)&&IsNaval(a.type)==IsNaval(u.type)).ToList();
        var known=nations[u.owner].known;var seen=new HashSet<int>{u.y*Width+u.x};var queue=new Queue<Tile>();var depth=new Dictionary<int,int>{{u.y*Width+u.x,0}};queue.Enqueue(At(u.x,u.y));int budget=4000;
        Tile best=null;int bestScore=int.MinValue,firstDepth=-1;
        while(queue.Count>0&&budget-->0){
            var t=queue.Dequeue();int dt=depth[t.y*Width+t.x];
            if(firstDepth>=0&&dt>firstDepth+10)break;
            if(t.x!=u.x||t.y!=u.y){bool frontier=false;for(int dy=-1;dy<=1&&!frontier;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&!known[n.y*Width+n.x]){frontier=true;break;}}
                if(frontier&&(skip==null||!skip.Contains(t.y*Width+t.x))&&!units.Any(a=>a.owner!=u.owner&&a.x==t.x&&a.y==t.y)&&(beasts==null||!NearBeast(t,beasts)))
                {
                    if(firstDepth<0)firstDepth=dt;int score=UnknownAround(t,known)*2-dt*3;
                    foreach(var o in others){int claim=ExploreClaim(o);if(claim>=0&&Distance(t.x,t.y,claim%Width,claim/Width)<=4)score-=14;if(Distance(t.x,t.y,o.x,o.y)<=3)score-=6;}
                    if(score>bestScore){bestScore=score;best=t;}
                }}
            for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){
                if(dx==0&&dy==0)continue;var n=Step(t.x,t.y,dx,dy);if(n==null)continue;int idx=n.y*Width+n.x;
                if(seen.Contains(idx)||!known[idx])continue;seen.Add(idx);depth[idx]=dt+1;
                int terrain=u.owner==0&&!Visible(n.x,n.y)?KnownTerrain(n):n.terrain;
                // Land explorers keep to land: water is never a target or a way through.
                if((IsNaval(u.type)?!Passable(u,n,terrain):Barren(terrain)||IsWater(terrain)||IsImpassable(terrain))||!CanEnter(u.owner,n)||(beasts!=null&&beasts.Count>0&&NearBeast(n,beasts)))continue;
                queue.Enqueue(n);
            }
        }
        return best;
    }    bool VisibleThreat(Unit u){return units.Any(e=>AtWar(u.owner,e.owner)&&VisibleTo(u.owner,e.x,e.y)&&Distance(u.x,u.y,e.x,e.y)<=4);}
    void ProcessEmpireOrders(int owner){P("orders: fleeing",()=>WorkersFlee(owner));foreach(var u in units.Where(a=>a.owner==owner).ToList()){if(u.flee!=0)continue;if(u.connectOrder)P("orders: joining towns",()=>ConnectStep(u));if(u.roadOrder)P("orders: roads",()=>RoadStep(u));else if(u.autoWork&&u.job==0&&!u.hasOrder&&u.moves>0)P("orders: auto workers",()=>ImproveAI(u));if(u.sentry&&VisibleThreat(u)){u.sentry=false;if(owner==0)Note(UnitNames[u.type]+" sentry spotted an enemy.");}if(u.exploring)P("orders: explorers (owner "+owner+")",()=>ExploreStep(u));}}
    void EmpireAI(int owner){var n=nations[owner];AIChooseEdicts(owner);if(n.government==0&&HasTech(owner,"laws"))ChangeGovernment(owner,1);n.luxury=cities.Any(c=>c.owner==owner&&Happiness(c)<0)&&n.gold>20?1:0;foreach(var c in cities.Where(c=>c.owner==owner)){/* a Caravan whose road is gone gives way to something else (ChatGPT review, 21 Dec 2026) */if(c.build==UnitBuild(CaravanUnit)&&CaravanReason(c)!="")c.build=-1;if(c.build<0&&HasTech(owner,"currency")&&cities.Count(a=>a.owner==owner)>1&&units.Count(u=>u.owner==owner&&u.type==11)==0&&tradeRoutes.Count(r=>r.originOwner==owner)<2&&CaravanReason(c)=="")ChooseProject(c,UnitBuild(11),false);}}
    void UpgradeEmpireSave(){if(tradeRoutes==null)tradeRoutes=new List<TradeRoute>();if(cities!=null)foreach(var c in cities)if(c!=null)NormaliseSpecialists(c);}
    bool EmpireValid(){if(tradeRoutes==null||nations==null||cities==null)return false;if(nations.Any(n=>n!=null&&(n.government<0||n.government>=Governments.Length||n.revolution<0||n.revolution>2||n.luxury<0||n.luxury>2)))return false;if(cities.Any(c=>c!=null&&(c.scientists<0||c.merchants<0||c.entertainers<0||c.scientists+c.merchants+c.entertainers>c.pop)))return false;return tradeRoutes.All(r=>r!=null&&r.origin!=r.destination&&r.originOwner>=0&&r.originOwner<civCount&&r.destinationOwner>=0&&r.destinationOwner<civCount&&cities.Any(c=>c.id==r.origin)&&cities.Any(c=>c.id==r.destination));}
}
}
