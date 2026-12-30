using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The First Peoples (owner, 29 Dec 2026: "the current ones dont really make sense as they all look medieval/renaissance and the
// premise of this game is that the civs are starting from a stone age tech again. i think we start with 8 new ones and for now they
// will go into their own tab"). Eight peoples as they are in Year 1, a thousand years after the fall: hide, reed, bone and stone, and
// a few worn scraps of the old world that nobody can explain. Two more followed on 30 Dec (168, 169). Written with ChatGPT; every name is made up, and no real people, faith
// or living culture is pictured. They are numbered after everyone else (160-169), at the end of FantasyKingdoms.People, so no save,
// portrait or rule changes number. Lead one of them and the other seven are the first of your rivals; lead a kingdom and they stay
// away. Portraits: ParadigmRealm_Data/Look/leader-160 ... 169 (loose files, see LookSample.LooseLook).
public static class FirstPeoples {
 public const int First=160,Count=10;
 public static bool Is(int civ){return civ>=First&&civ<First+Count;}
 // Is this nation one of them, or a people of the player's own making with one of their faces ("Create your own" on their page)?
 public static bool Is(int civ,int portrait){return Is(civ)||civ<0&&Is(portrait);}
 // The towns of a people the player made on this page.
 public static readonly string[] OwnTowns={"First Hearth","Crossing Stone","Long Shelter","Bright Water","Old Wall","Windbreak","Berry Hollow","Quiet Ford","Smoke Hill","Bonefield","Broad Oak","The Leaning Tower","Cold Spring","Herdgate","Sunward","Rustmere","Two Paths","Moss Steps","Glasswell","Far Fire"};
 public static IEnumerable<int> All(){return Enumerable.Range(First,Count).Where(c=>c<CivilisationCatalog.Count&&CivilisationCatalog.Enabled[c]);}
 static PeopleRule R(int food=0,int production=0,int science=0,int gold=0,int content=0,int faith=0,int attack=0,int defence=0,int sight=0){return new PeopleRule{Food=food,Production=production,Science=science,Gold=gold,Content=content,Faith=faith,Attack=attack,Defence=defence,Sight=sight};}
 // Traits: 0 Seafaring 1 Mercantile 2 Agrarian 3 Spiritual 4 Monumental 5 Diplomatic 6 Scholarly 7 Stalwart 8 Industrious 9 Militaristic
 // 10 Horse Lords 11 Expansionist. Agendas: CivLore.AgendaNames. Units: 2 Warrior 4 Archer 7 Spearman 8 Horseman. Buildings: BuildingIds.
 public static IEnumerable<SealedPerson> Make(){
  yield return SealedPeoples.Make(0,"Reedwake People","Old Ennu","Keeper of the Reeds",
   "Sit, you are dripping on my floor. I am Ennu. I have outlived three floods and two husbands, and I have no quarrel with you yet.",
   10,2,2,5,5,
   new[]{"Reedwake","Stillwater","Eelmoor","Heronstand","Mudlark","Low Causeway","Nettle Isle","Bittern","Three Punts","Sedgeholm","Otterslide","Wet Hearth","Willowbank","Mistlanding","Frogsong","Long Ditch"},
   "The people of the marsh",
   "They live on stilts above the slow brown water where two rivers forgot their banks. Everything they own is woven, and everything they own floats. Their oldest say the people before them kept the rivers in stone cages, and that one night the water simply took everything back.",
   "When the great floods came, the hill peoples ran uphill and starved there. Ennu's foremothers tied themselves to the reeds and waited. They learned to read the water by its colour, to smoke eel, to build a house that rises with the river, and to share a boat with anyone who had none. Nobody owns the marsh; whoever feeds the most mouths in a bad year is listened to in a good one, and for forty years that has been Ennu. She wears the beads her grandmother sieved out of the mud, blue and green, too round for any hand to have made. She does not know what they were for. She has decided they were for her.",
   "Plenty to eat from the first year; quick to make friends and slow to lose them.",
   "Nothing they build is heavy, and their workshops are slow.",
   "Fields that Float",R(food:1),"Reed Spear",7,0,1,0,"Smokehouse",7,R(food:1),"Built of Reed",R(production:-1));
  yield return SealedPeoples.Make(0,"Flintward Clans","Othrek Threefinger","Warden of the High Valley",
   "That is near enough. I am Othrek. Say what you want from there, and keep your hands where my sister can see them.",
   3,1,7,8,6,
   new[]{"Flintward","Coldgate","Ramscar","High Fold","Knapper's Rest","Slate Hollow","Windlass","Stonebyre","Last Cairn","Greyfell","Tarn Head","Split Rock","Hollin","Frostlow","Bracken Hold","The Narrows"},
   "Wardens of the high valley",
   "Seven clans hold one cold valley and trust nobody who walks up it. They knap the best flint anywhere, build in dry stone and sew the white shards of the old people's bowls over their hearts, where a blade would go. They say the fallen cities were shelters, and that whatever they were sheltering from only went to sleep.",
   "A child of the Flintward learns the three signals before it learns to count: stranger, stranger with a weapon, run. They were not always so. In his grandfather's day the valley took in a hungry band from the low country, fed them through a winter, and was burned by them in the spring. Othrek was nine. He went back into the smoke for his sister and came out with her and without two fingers. He is gentle with his own people, sings badly and often, and has never once been the first to lower a spear. No clan has starved in his time and no wall has fallen. He would like, before he dies, to meet one stranger he was wrong about.",
   "Hard to dislodge; every soldier stands firmer on every ground.",
   "Few traders make the climb, and fewer come back.",
   "Dry-stone Walls",R(defence:1),"Valley Warden",7,0,2,0,"Watch Cairn",9,R(production:1),"No Strangers",R(gold:-1));
  yield return SealedPeoples.Make(0,"Saltwind Kin","Sennavi","Speaker of the Drying Shore",
   "You came a long way with very little. Good: you will want things. I am Sennavi. Let us find out what you are carrying.",
   10,6,0,1,0,
   new[]{"Saltwind","Drying Shore","Shellmere","Outrigger","Tidewatch","Gull Rock","Amber Spit","Net Haven","Dunefoot","Low Lantern","Whelkstone","Sandbar","Far Landing","Kelp Row","White Strand","Longshore"},
   "The people of the drying shore",
   "A bright dry coast, a thousand fish on racks, and canoes that will go anywhere there is somebody to talk to. They believe the old roads once joined every family in the world, and that the sea is the only one of those roads nobody could break.",
   "The Saltwind have no chiefs, only a Speaker, and the Speaker is whoever the last market would not leave without hearing. Sennavi was nineteen when she took a canoe of dried fish to an island nobody visited and came home with obsidian, a feud settled and a cousin married. She keeps every debt she is owed on a knotted cord and every debt she owes on another, and she is prouder of the second. The rings at her throat came from a wreck of the old world: grey metal that has never rusted. She has been offered a boat for them. She says a thing nobody understands is worth exactly as much as you can keep people wondering.",
   "Rich coasts and richer markets; the first to know what everyone wants.",
   "They fight only when they must, and badly.",
   "Every Shore a Market",R(gold:1),"Netcaster",4,1,0,0,"Fish Market",31,R(gold:2),"Open Hands",R(defence:-1));
  yield return SealedPeoples.Make(0,"Ashroot Hearths","Dorrun of the Tally","Counter of the Mountain's Breath",
   "One moment. Forty-one. There. I am Dorrun, and you have come on a quiet day; the mountain has only breathed twice.",
   3,5,6,2,1,
   new[]{"Ashroot","Ninth Hearth","Cinderbed","Blackloam","Warm Spring","Tally Stone","Smokewood","Fernash","The Quiet Vent","Obsidian Step","Redclay","Old Kiln","Steamfield","Rootcellar","Emberlee","Pumice"},
   "Those who count the mountain",
   "They farm the black soil under a living volcano, because nothing grows as well anywhere else and because somebody ought to be watching it. They mark each tremor on sticks and have done for nine lifetimes. The old people, they say, could make a mountain breathe when they wanted. They would very much like to know how.",
   "There were eleven hearths once. The mountain took two in a morning, and among the few who came out was a boy with half his face burned who asked, before he asked for water, whether anyone had noticed it coming. Nobody had. Dorrun has carried a tally stick ever since. He found that the springs warm first, then the birds leave, then the ground hums; he has moved nine hearths out of the way four times and lost nobody. He teaches the counting to any child of any people who will sit still, which is the only thing he is strict about. The cracked bowl on his belt is smoother than any potter can make, and he has been trying to make one like it for thirty years.",
   "Quick to learn, and generous with what they know.",
   "Living under the mountain wears on people.",
   "Nine Lifetimes of Tallies",R(science:1),"Ash Runner",2,0,0,1,"Tally House",8,R(science:2),"Uneasy Sleep",R(content:-1));
  yield return SealedPeoples.Make(0,"Longshade Bands","Kelsha Greenglass","First Carver",
   "Do not lean on that, it is not finished. I am Kelsha. When it is finished, you will be able to see it from where you live.",
   10,4,8,4,3,
   new[]{"Longshade","Tall Post","Greenglass","Fig Clearing","The Carvers","Vine Gate","Heartwood","Drumhollow","Broadleaf","Parrot Steps","Rainroof","Second Post","Orchid Fall","Deepshade","Kapok","Stonegarden"},
   "Carvers of the tall posts",
   "In every clearing they have made stands a post taller than the trees, carved from foot to crown. They hold that the forest covered the old cities on purpose, to keep their secret, and that the way to be remembered is to leave something even a forest will not cover.",
   "The Longshade bands competed long before they had anything to compete over: who could climb highest, sing longest, carve deepest. Most years it kept them from killing each other. Kelsha took the First Carver's chisel at twenty-six by carving a post with her mother's whole life on it, and three bands walked four days just to stand beneath it. She has been trying to beat it ever since. She sleeps little, forgets to eat, and can tell you which of her rivals has the better eye, which she hates. Her collar is made from the green stone that is not stone, found in the roots of a fallen tree with a word on it nobody can read. She has carved the word on every post since, in case somebody comes who can.",
   "Strong backs and great works; what they start, they finish.",
   "They would sooner carve a thing than ask how it works.",
   "Every Hand a Chisel",R(production:1),"Post Guard",2,1,1,0,"Carving Yard",30,R(production:1),"Told, Not Tested",R(science:-1));
  yield return SealedPeoples.Make(0,"Farstep Herds","Irroven the Lame","Who Walks in Front",
   "Ha! A new face. I am Irroven. Yes, I limp; yes, I still walk in front; no, you cannot have the stick. Come, eat.",
   10,7,10,11,4,
   new[]{"Farstep","Windrow","Foal's Rest","Grasswater","First Camp","Second Camp","Longsky","Tetherstone","Dustmane","Lark Rise","Halfway","Open Ground","Hoofprint","Greenrun","Evening Fire","Next Hill Over"},
   "The people who keep walking",
   "They follow the horses, and lately the horses have begun to follow them. The old world died, they say, because everybody stopped moving. They mean to have a fire burning in every place a horse can reach, and to have left most of them by morning.",
   "Irroven broke his leg at eleven, under the first wild horse any Farstep had ever stayed on for longer than a breath. The herds do not leave anybody behind, but they do not stop either, and he learned to keep up before he learned to walk straight again. At fifteen he rode to the edge of the grass and came back to tell them there was no edge. They have been going to look ever since. He is easy to like, hard to pin down, and has promised the same meadow to three different cousins. The toothed wheel on his staff turned up in a dry stream bed; he likes it because it was plainly made to go round and round and has not gone anywhere in a thousand years. He takes it with him so that it can.",
   "First over every hill, and settled there before you have heard of it.",
   "Nothing they make is meant to last the winter.",
   "Always the Next Hill",R(sight:1),"Herd Rider",8,1,0,1,"Horse Lines",32,R(food:1),"Never Unpacked",R(production:-1));
  yield return SealedPeoples.Make(0,"White Hollow","Maerit Lampkeeper","Lampkeeper of the Hollow",
   "Come in out of the wind. I am Maerit. Tell me who you have lost, and I will light one for them. Then we can talk.",
   10,3,3,6,2,
   new[]{"White Hollow","Lamplight","Birchen","Snowlee","Frozen Lake","Turfroof","Kept Names","Antler Gate","Quiet Bay","Hare's Form","Deepdrift","Winter Store","Long Night","Thawing","Pinesmoke","Morning Star"},
   "Keepers of the names",
   "Where the night lasts all winter they keep a lamp burning for every person anyone can still name. They believe the dead stay in the things they touched, and so they handle the scraps of the old world very gently indeed, for there must be so many people in them.",
   "The Hollow was settled by the ones who were left: from this family two, from that one a grandmother and a dog. They had nothing in common but whom they missed, so they told each other, every night, until they all missed the same people. That is still how one joins. Maerit has kept the lamps for twenty years and knows eleven hundred names by heart. She is the kindest person most people have met, and has never forgiven a broken promise, because to her a promise is how the living stay in each other when they are apart. The copper at her wrist was a cord once, inside some wall, and she is certain it carried voices. She holds it to her ear sometimes. She does not say what she hears.",
   "A people who hold together through anything, and draw others to what they believe.",
   "They have little to sell, and do not much care.",
   "Eleven Hundred Lamps",R(faith:1),"Lamp Guard",2,0,1,0,"House of Lamps",36,R(faith:2),"Little to Trade",R(gold:-1));
  yield return SealedPeoples.Make(0,"Splitstone Wells","Tovrak Dry-Eye","Digger of the Ninth Well",
   "You walked here? In this heat? Then you are a fool or you are strong. Sit in the shade. I am Tovrak. We will see which.",
   10,0,9,7,7,
   new[]{"Splitstone","Ninth Well","Red Shelf","Dry Eye","Overhang","Lizard Wall","Thornwell","Bone Dry","Shade at Noon","Rustcliff","Echo Steps","Potsherd","Sweetwater","The Long Walk","Sun's Anvil","Deep Bucket"},
   "Diggers of deep wells",
   "They live under the red cliffs in rooms cut by hand and drink from wells a child could fall down for a whole breath. The old people died, they say, when they forgot how to do without. The Splitstone have never had anything to forget.",
   "There is one law at Splitstone: whoever can dig, digs. Tovrak has dug nine wells. The first eight were dry, and he will tell you about each of them, because he thinks a man ought to be introduced by his failures. The ninth has not failed in thirty-one summers, and nobody has argued with him since about anything important. He mocks himself, his knees and all his sons, admires anyone who can do a hard thing well, and has no patience at all with people who are strong only in talk. The bright squares on his chest came off the wall of a small room under the sand, blue and yellow, every one the same size. What a people that must have been, he says, to have had the time.",
   "Hard fighters who respect hard fighting.",
   "The desert feeds nobody well.",
   "Whoever Can Dig, Digs",R(attack:1),"Well Guard",7,1,1,0,"Deep Well",37,R(food:1),"Short Rations",R(food:-1));
  // Two more (owner, 30 Dec 2026: "make 2 more Caucasian civs with all the same steps"). Written with ChatGPT.
  yield return SealedPeoples.Make(0,"Underspan Folk","Heska Last-Across","Keeper of the Lower Walk",
   "You can look down if you like. It is much the same river you saw yesterday. I am Heska. Give me your hand.",
   10,1,8,1,3,
   new[]{"Underspan","Lower Walk","Swallow Ledge","Long Knot","Far Pier","Windhang","Second Rope","Ninepost","Slow Crossing","Bellhang","Gullside","Plaitwell","Handhold","The Broken End","Cradle Rock","Over-and-Back"},
   "The people under the bridge",
   "One bridge of the old world still hangs across the gorge, broken in the middle, and they live beneath it: on ledges, in net houses, along rope walks as thin as a wrist. They say the people before them built it to prove that nowhere was too far, and that somebody ought to finish the job.",
   "There is one law on the Lower Walk, and it is about rope: whoever makes it is the first to hang from it. There is one custom, which is kept harder than the law: whoever leads a crossing goes back for the slowest. Heska was seventeen when a line parted in a wind and the leader did not go back. She did, four times, and the fourth time she carried a man who had never liked her. She has been last across ever since. She is quick, dry and hard to thank. She says her apprentices plait better rope than she ever did, and it is true, and in all these years she has not once let any of them hang from it before her, which breaks her own law every time. Everybody knows, and nobody says so. She keeps a frayed handful of the bridge's own hair, grey strands no fire will take, and has spent twenty years wondering how anybody persuaded a stone to grow it.",
   "Clever hands, good trade, and nobody left behind.",
   "Little grows on a ledge, and every mouthful is carried down a rope.",
   "Back for the Slowest",R(content:1),"Line Warden",7,0,1,1,"Hanging Plots",33,R(food:1),"Every Mouthful Carried",R(food:-1));
  yield return SealedPeoples.Make(0,"Honeyoak Steads","Orven Softword","Hearer of Both Sides",
   "I have heard your neighbour's account of you. Sit down. I am Orven, and I expect yours will be a good deal more entertaining.",
   3,3,2,3,5,
   new[]{"Honeyoak","Hearing Tree","Applegarth","Crooked Orchard","Lifted Road","Bee Hollow","Windfall","Nutwood","Medlar","Waxhouse","Acorn Stead","Brother's Field","Drowsy Lane","Sloe Bank","Late Blossom","Hazelturn"},
   "Those who hear both sides",
   "They keep bees and crooked orchards in the old broad woods, where the roots have lifted a whole road of the people before them clean into the air. They believe that world ended in an argument, and that it was probably about something small.",
   "In the Steads a tree belongs to whoever tends it, and that has always worked until the spring, when the blossom opens and the bees go wherever they please, and nobody alive can say whose flowers made whose honey. So every spring there is a quarrel, and every spring there is Orven. He hears one side, then the other, then goes and looks at his hives until both of them are embarrassed. He has not raised his voice in thirty years and is a little vain about it. He owns a jar you can see straight through, with a ridge winding round its neck like a vine, and he has had forty-three different stoppers made for it, none of which will stay in; he keeps the stoppers too. There is always an empty place beside him on his seat, so that nobody has to plead standing. He has settled every quarrel in the woods but one. His brother lives two orchards away, and has not sat there in nineteen years.",
   "Full stores, contented steads, and honey that everybody wants.",
   "They will talk until the last moment, and a little after it.",
   "Honey Keeps",R(gold:1),"Hive Slinger",4,1,0,0,"Hearing Oak",34,R(content:1),"Slow to Strike",R(attack:-1));
 }
}
}
