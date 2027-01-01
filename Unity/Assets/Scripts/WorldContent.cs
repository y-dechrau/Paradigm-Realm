using System;
using System.Linq;
namespace ParadigmRealm
{
    public partial class World
    {
        public bool HasTech(int owner,string id){int i=TechnologyCatalog.Index(id);return i>=0&&nations[owner].tech.Length>i&&nations[owner].tech[i];}
        // The poles (ice sheet 14, glacier 15) can be crossed at great cost but not settled (owner request).
        public static bool IsImpassable(int t){return t==4||t==5||t==6||t==12;}
        // Volcanoes burn (owner request, 10 Nov 2026): a land unit loses 2 health when it steps onto one and 2 more each turn it ends
        // there, and does not heal on it. Like the polar ice it never takes the last point of health. Routes count a volcano as six
        // extra movement, so units ordered across the map go round one unless that is far longer.
        public const int VolcanoDamage=2,VolcanoDetour=6;
        // What burning ground is called where it lies: the home world's volcano, the fantasy world's ember vent, the Depths' magma.
        public string BurnPlace(Tile t){return t!=null&&HasRealms&&t.realm==Infernal.Realm?"magma":FantasyLand&&(t==null||t.realm==0)?"ember vent":"volcano";}
        internal void VolcanoBurn(Unit u,bool entering){var t=At(u.x,u.y);if(t==null||t.terrain!=17||IsNaval(u.type)||u.hp<=1)return;if(cities.Any(c=>c.x==t.x&&c.y==t.y))return;/* a town already standing on burning ground (older saves) shelters those inside */int burn=MagmaBurn(u,t,entering);if(burn<=0)return;u.hp=Math.Max(1,u.hp-burn);if(u.owner==0)NoteAt(u,(entering?"The "+BurnPlace(t)+" scorches your ":"Still on the "+BurnPlace(t)+", your ")+UnitName(u)+(entering?": ":" burns: ")+"-"+burn+" health.");}
        // Not ordinary land: water, peaks or polar ice. World generation, villages and workers use this, not IsImpassable.
        public static bool Barren(int t){return IsImpassable(t)||t==14||t==15;}
        public static bool Wooded(int t){return t==1||t==11||t==13||t==19;}
        public static bool RoughTerrain(int t){return Wooded(t)||t==2||t==7||t==9||t==17||t==18;}
        // Desert is farmed only once Engineering can bring water to it (owner order, 29 Dec 2026); until then neither fields nor pastures.
        // In the Depths the same number is brimstone, which nobody farms.
        public const string DesertFarmTech="engineering";
        public static bool Desert(Tile t){return t!=null&&t.terrain==3&&t.realm!=Infernal.Realm;}
        public string DesertFarmMissing(int owner){return HasTech(owner,DesertFarmTech)?"":"Too dry to farm. "+TechnologyCatalog.Called(DesertFarmTech)+" brings water to the "+LandName(3).ToLower()+".";}
        public static bool Farmable(int t){return t==0||t==1||t==2||t==7||t==8||t==11||t==16||t==20;}
        // Climate bands and broad seeded patches; starting clearings and land links are restored afterwards.
        void GenerateBiomes(){
            var random=new Random(seed^17071);
            foreach(var t in tiles){
                double latitude=Math.Abs(t.y-(Height-1)/2.0)/(Height/2.0);
                double patch=Math.Sin((t.x+seed%31)*.39)+Math.Cos((t.y+seed%17)*.55);
                if(t.terrain==4){if(latitude>.83)t.terrain=14;else if(latitude<.42&&patch>.6)t.terrain=12;continue;}
                if(t.terrain==5){if(latitude>.65)t.terrain=15;continue;}
                if(latitude>.75){t.terrain=t.terrain==1?13:8;continue;}
                if(t.terrain==1&&latitude<.38)t.terrain=11;
                else if(t.terrain==0&&patch>1.1)t.terrain=9;
                else if(t.terrain==0&&latitude<.4&&patch<-.5)t.terrain=16;
                else if(t.terrain==0&&latitude>.45&&patch<-.5)t.terrain=20;
                else if(t.terrain==3&&patch<-.4)t.terrain=10;
                else if(t.terrain==2&&patch>1.4)t.terrain=17;
            }
            // Coast and mangrove tiles are traversable shoreline land; reefs remain water.
            foreach(var t in tiles.Where(t=>!Barren(t.terrain)).ToList()){
                bool coast=new[]{Step(t.x,t.y,-1,0),Step(t.x,t.y,1,0),Step(t.x,t.y,0,-1),Step(t.x,t.y,0,1)}.Any(a=>a!=null&&(a.terrain==4||a.terrain==12));
                if(!coast)continue;if(t.terrain==11){t.terrain=19;continue;}
                // Rocky coastline only where high ground meets the sea (owner, 14 Dec 2026); other shores keep their own land.
                if(t.terrain==2||new[]{Step(t.x,t.y,-1,0),Step(t.x,t.y,1,0),Step(t.x,t.y,0,-1),Step(t.x,t.y,0,1)}.Any(a=>a!=null&&(a.terrain==2||a.terrain==5||a.terrain==15||a.terrain==17)))t.terrain=18;
            }
            for(int i=0,lakes=Math.Max(2,tiles.Length/360);i<lakes;i++){
                int x=random.Next(5,Width-5),y=random.Next(5,Height-5);var lake=At(x,y);
                if(!Barren(lake.terrain))lake.terrain=6;
            }
            // The supplied river artwork runs north/south, so short connected streams follow that axis.
            for(int i=0,rivers=Math.Max(1,(Width-5)/14);i<rivers;i++){
                int x=5+i*14+random.Next(4),start=random.Next(6,12);if(Height>30)start+=random.Next(Height-24);
                for(int y=start;y<Math.Min(Height-4,start+9);y++)if(!Barren(At(x,y).terrain))At(x,y).terrain=7;
            }
        }
        void ApplyResearchYields(City c,ref int food,ref int production,ref int science){
            int owner=c.owner;
            if(HasTech(owner,"alphabet")&&c.library)science++;
            int sciencePercent=(HasTech(owner,"printing")?10:0)+(HasTech(owner,"computers")?10:0)+(HasTech(owner,"quantum")?20:0);
            science=science*(100+sciencePercent)/100;
            if(HasTech(owner,"nanotech"))production=production*115/100;
        }
        // Saves before version 5 used the original tree, so this step works on LegacyTechnologyCatalog; MigrateKeystones (version 13)
        // later folds the result into the 36 keystones.
        void GrantAncestors(bool[] values,int id){foreach(int pre in LegacyTechnologyCatalog.Requirements[id]){if(values[pre])continue;values[pre]=true;GrantAncestors(values,pre);}}
        void MigrateTechnologySave(){
            if(nations==null||nations.Length!=3||nations.Any(n=>n==null)||tech==null)return;
            for(int owner=0;owner<3;owner++){
                var n=nations[owner];if(owner==0)n.research=research;var old=owner==0?tech:n.tech;var progress=n.progress;
                if(old==null||progress==null)return;
                var upgraded=new bool[LegacyTechnologyCatalog.Count];var upgradedProgress=new int[LegacyTechnologyCatalog.Count];
                Array.Copy(old,upgraded,Math.Min(12,old.Length));Array.Copy(progress,upgradedProgress,Math.Min(12,progress.Length));
                if(owner==0&&research>=0&&research<12)upgradedProgress[research]=science;
                // Existing unlocks remain usable, while all newly introduced research starts undiscovered.
                if(old.Length>3&&old[3])upgraded[LegacyTechnologyCatalog.Index("chivalry")]=true;
                if(old.Length>4&&old[4])upgraded[LegacyTechnologyCatalog.Index("rifling")]=true;
                if(old.Length>7&&old[7])upgraded[LegacyTechnologyCatalog.Index("horseback")]=true;
                if(old.Length>0&&old[0])upgraded[LegacyTechnologyCatalog.Index("pottery")]=true;
                upgraded[LegacyTechnologyCatalog.Index("wheel")]=true; // roads were unrestricted in earlier saves
                for(int i=0;i<upgraded.Length;i++)if(upgraded[i])GrantAncestors(upgraded,i);
                n.tech=upgraded;n.progress=upgradedProgress;
                if(n.research<0||n.research>=12||upgraded[n.research]||!LegacyTechnologyCatalog.Requirements[n.research].All(j=>upgraded[j]))
                    n.research=Enumerable.Range(0,LegacyTechnologyCatalog.Count).Where(t=>!upgraded[t]&&LegacyTechnologyCatalog.Requirements[t].All(j=>upgraded[j])).OrderBy(t=>LegacyTechnologyCatalog.Costs[t]).DefaultIfEmpty(-1).First();
            }
            tech=nations[0].tech;research=nations[0].research;science=research<0?0:nations[0].progress[research];version=5;
            Note("Save upgraded: full technology tree. Existing technology prerequisites and road access preserved.");
        }
        void GrantKeystoneAncestors(bool[] values,int id){foreach(int pre in TechnologyCatalog.Requirements[id]){if(values[pre])continue;values[pre]=true;GrantKeystoneAncestors(values,pre);}}
        // Version 13: the 124-technology tree becomes 36 keystones. A keystone is known if any technology folded into it was
        // known (so no unlock or effect is lost), along with its prerequisites; progress on unknown keystones is the sum of
        // progress on their folded technologies, kept just short of completion; research moves to the matching keystone.
        void MigrateKeystones(){
            if(nations==null)return;
            for(int owner=0;owner<nations.Length;owner++){
                var n=nations[owner];if(n==null)continue;
                if(owner==0){n.tech=tech;n.research=research;if(research>=0&&n.progress!=null&&research<n.progress.Length)n.progress[research]=science;}
                if(n.tech!=null&&n.tech.Length==LegacyTechnologyCatalog.Count){
                    var known=TechnologyCatalog.Starting();var progress=new int[TechnologyCatalog.Count];
                    for(int i=0;i<n.tech.Length;i++)if(n.tech[i]&&TechnologyCatalog.LegacyMap[i]>=0)known[TechnologyCatalog.LegacyMap[i]]=true;
                    for(int k=0;k<known.Length;k++)if(known[k])GrantKeystoneAncestors(known,k);
                    if(n.progress!=null)for(int i=0;i<Math.Min(n.progress.Length,TechnologyCatalog.LegacyMap.Length);i++){int k=TechnologyCatalog.LegacyMap[i];if(k>=0&&!known[k]&&!n.tech[i])progress[k]+=Math.Max(0,n.progress[i]);}
                    for(int k=0;k<progress.Length;k++)progress[k]=Math.Min(progress[k],Math.Max(0,TechCosts[k]*(speed==0?1:speed==2?3:2)/2-1));
                    int target=n.research>=0&&n.research<TechnologyCatalog.LegacyMap.Length?TechnologyCatalog.LegacyMap[n.research]:-1;
                    n.tech=known;n.progress=progress;
                    var open=Enumerable.Range(0,TechnologyCatalog.Count).Where(t=>!known[t]&&TechnologyCatalog.Requirements[t].All(j=>known[j])).ToList();
                    n.research=target>=0&&open.Contains(target)?target:open.OrderBy(t=>TechCosts[t]).DefaultIfEmpty(-1).First();
                }
                if(n.edicts==null||n.edicts.Length!=TechnologyCatalog.EraCount)n.edicts=NoEdicts();
            }
            tech=nations[0].tech;research=nations[0].research;science=research<0?0:nations[0].progress[research];
            Note("Save upgraded: 36 keystone technologies in 6 eras. Everything you had discovered is kept; choose edicts for completed eras on the Research screen.");
        }        // Only active game effects are advertised as playable. Source unlocks are preserved separately.
        public static string[] ActiveTechBenefits(int id){
            var benefits=new System.Collections.Generic.List<string>();
            if(TechnologyCatalog.IsKeystone(id)&&!string.IsNullOrEmpty(TechnologyCatalog.KeystoneEffect(id)))benefits.Add(TechnologyCatalog.EffectText(TechnologyCatalog.KeystoneEffect(id)));
            if(id==BridgeTechIndex)benefits.Add("Roads bridge rivers");
            if(!TechnologyCatalog.IsKeystone(id)&&id<TechnologyCatalog.Count&&!string.IsNullOrEmpty(TechnologyCatalog.Effects[id])){benefits.Add(TechnologyCatalog.EffectText(TechnologyCatalog.Effects[id]));return benefits.ToArray();}
            for(int i=0;i<UnitNames.Length;i++)if(UnitTech[i]==id&&(UnitRace[i]==0?SwapFor(ViewerRace,i)==i:UnitRace[i]==ViewerRace||ViewerLearned!=null&&ViewerLearned.Contains(i))&&!PromotedOnly(i))benefits.Add("Train "+UnitNames[i]);
            {string dg=DiplomacyGain(TechnologyCatalog.Ids[id]);if(dg!="")benefits.Add(dg);}
            for(int i=0;i<BuildingIds.Length;i++)if(BuildingTech[i]==id&&(BuildingIds[i]!=KennelBuilding||ViewerRace==SpeciesPeoples.Orcs||ViewerLearned!=null&&ViewerLearned.Contains(WolfRiderUnit)))benefits.Add("Build "+BuildingNames[i]);
            for(int g=1;g<Governments.Length;g++)if(TechnologyCatalog.Index(GovernmentTech[g])==id)benefits.Add("Government: "+Governments[g]);
            foreach(string key in TechnologyCatalog.Folded[id])switch(key){
                // Research agreements and defensive pacts were listed here at Writing and Code of Laws; since 21 Dec they wait for Education and
                // Feudalism (DiplomacyGain, above, says so on those cards), so the old lines promised what the Court refused (review, 22 Dec 2026).
                case "laws":benefits.Add("Choose a Statecraft");break;
                case "agriculture":benefits.Add("Workers can build farms / pastures");break;
                case "wheel":benefits.Add("Workers can build roads, which cost nothing to keep");benefits.Add("Roads join towns to your capital: a joined town pays gold by its size, a town left cut off keeps only half its trade");break;
                case "sailing":benefits.Add("Towns on or beside one river trade without a road; so do coastal towns on one sea, up to "+TradeRules.SeaReach+" tiles apart (any distance with a Harbour or Port)");break;
                case "mining":benefits.Add("Workers can build mines");break;
                case "engineering":benefits.Add("Workers can build highways: +"+HighwayRules.Moves+" movement, +"+HighwayRules.TradePercent+"% trade for a town joined to your capital by one; "+HighwayRules.TileGold+" gold a turn for each tile");benefits.Add("Workers can build forts");benefits.Add("Workers can build farms / pastures on "+(TechnologyCatalog.Skin==1?FantasyTerrainNames:TerrainNames)[3].ToLower());break;
                case "fire":benefits.Add("Found cities in tundra / arctic forest");break;
                case "electricity":benefits.Add("+3 science per city");break;
                case "irrigation":benefits.Add("+1 food per worked farm beside a river");break;
                case "chemistry":benefits.Add("+1 food per worked farm");if(ViewerHushed)benefits.Add("Your people can live and heal on the sick ground of the Hushed Land; dead ground costs 1 health a turn, not 2");break;
                case "steam":benefits.Add("+1 production per worked mine");break;
                case "alphabet":benefits.Add("+1 science per Library");break;
                case "printing":case "computers":benefits.Add("+10% city science");break;
                case "quantum":benefits.Add("+20% city science");break;
                case "nanotech":benefits.Add("+15% city production");break;
                case "satellites":benefits.Add("Reveal the whole of the home world");break;
                case "longevity":benefits.Add("+2 content citizens in every city");break;
                case "uploading":benefits.Add("Population no longer consumes food");break;
                case "transcendence":benefits.Add("Transcendence project stages activate in 5 turns instead of 10");break;
            }
            return benefits.ToArray();
        }
    }
}
