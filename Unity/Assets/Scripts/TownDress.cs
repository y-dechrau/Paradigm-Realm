using System;
using System.Collections.Generic;
namespace ParadigmRealm {
// A look of its own for every home-world people's towns (owner, 1 Jan 2027: "different homeworld civilisations cities should have their
// own unique aesthetic"). Until then every people built the same town, blue roofs and all. Two things are its own now:
//   its materials  the roofs, walls, stonework and thatch of every town picture and every single house are painted again in what that
//                  people builds with: turquoise tile and sandstone, turf and dark timber, white felt, jade tile over red walls.
//   its forms      which pictures it builds from in an age. A people of sun-baked brick keeps its flat roofs, colonnades and brick
//                  walls into the Medieval Age; one of the cold north lives in steep timber houses behind a palisade in the Classical;
//                  riders of the steppe keep their round felt houses a whole age longer.
// Drawing only, from the pictures the game already has: nothing is saved and no rule reads it.
public sealed class TownDress
{
 public const int Settled=0,Sun=1,North=2,Felt=3,East=4;
 // The family's own painted towns and houses (1 Jan 2027, Unity/Design/City-Looks-2027-01-01): Look/<Heads[form]><today's name>.
 public static readonly string[] Heads={"","sun-","north-","felt-","east-"};
 // A people with a family's forms but not its painted shapes (the dwarves build in stone, not in timber halls).
 public bool Shared;
 public string Head{get{return Shared?"":Heads[Form];}}
 // A town picture's name without its family and without "build-": what is left begins with its age.
 public static string AgePart(string name){for(int k=1;k<Heads.Length;k++)if(name.StartsWith(Heads[k])){name=name.Substring(Heads[k].Length);break;}return name.StartsWith("build-")?name.Substring(6):name;}
 public readonly uint Roof,Wall,Stone,Thatch;public readonly int Form;
 public TownDress(uint roof,uint wall,uint stone,uint thatch,int form){Roof=roof;Wall=wall;Stone=stone;Thatch=thatch;Form=form;}
 static readonly Dictionary<int,TownDress> by=new Dictionary<int,TownDress>{
  {0,new TownDress(0x2C66B8,0xF0E8D8,0xA9ABB0,0xD8B04C,Settled)},   // Azure Crown: blue slate, limewash
  {1,new TownDress(0x1F9C98,0xE8C48C,0xD2A66C,0xA9A458,Sun)},       // Oasis Sultanate: turquoise tile, sandstone, palm thatch
  {2,new TownDress(0x5E9A58,0xD8DCC4,0xA4AE98,0x9CA84C,North)},     // Sylvan Court
  {3,new TownDress(0x6E3E96,0xF2E6CC,0xD8CDB2,0xC8A060,Settled)},   // Holy Imperium: purple tile, ivory stone
  {4,new TownDress(0xA4602E,0xCC8A52,0xB87C48,0xC89848,Sun)},       // Sahel Empire: river mud, red ochre
  {5,new TownDress(0xD8683A,0xF6F2E8,0xDCD8CE,0xD0A850,Sun)},       // Hellenic League: terracotta and marble
  {6,new TownDress(0x8A6CC8,0xDCD4F0,0xA8A0C8,0xB09CC0,Settled)},   // Crystal Dominion
  {7,new TownDress(0x54708A,0xB4A490,0x8E9CAC,0x8C8468,North)},     // Frostpeak Realm: slate and dark stone
  {8,new TownDress(0xB83A28,0xE6B45E,0xD0BE9C,0xC8964A,Settled)},   // Aurelian Republic: red tile, ochre plaster, travertine
  {9,new TownDress(0x66788E,0xF0E2BC,0xD8CCAA,0xCCAC60,Settled)},   // Lutetian Empire: lead roofs, cream limestone
  {10,new TownDress(0x3A4656,0xF2EEE4,0x8A8C8A,0xA88C54,East)},     // Rising Isles: black tile, white plaster
  {11,new TownDress(0xE6D8B8,0xC89058,0xB48C5C,0xEEE4CC,Felt)},     // Steppe Horde: white felt
  {12,new TownDress(0x6E8E3C,0x9E6C44,0x86847E,0x7E9440,North)},    // Northmarch Kingdom: turf roofs, tarred timber
  {13,new TownDress(0xE0A42C,0xF4DCC4,0xD09A78,0xD8B45C,Sun)},      // Sunspire Emirate: gilded tile, rose stone
  {14,new TownDress(0xA8282C,0xE8C880,0xCFAF74,0xCC9C40,Settled)},  // Lionmarch Kingdom: crimson tile, honey stone
  {15,new TownDress(0x2F8C62,0xC25A3E,0xB8B09C,0xB89C50,Settled)},  // Jade Dynasty: jade tile, red walls
  {16,new TownDress(0x3C8A5C,0xE4D4A4,0xB4AC84,0x94A048,Sun)},      // Serpent League
  {17,new TownDress(0xD89A2C,0xB84A36,0xB4AEA0,0xC8A050,Settled)},{18,new TownDress(0xE0BC78,0xF0D8A4,0xE0C488,0xC4AC60,Sun)},{19,new TownDress(0xC24A2C,0xEAC48C,0xD6C8AC,0xC8984C,Settled)},{20,new TownDress(0xDA6E40,0xF8F4EA,0xE0DCD2,0xD0A850,Sun)},
  {21,new TownDress(0xB0402C,0xF0E8D4,0xB0A898,0xC09848,Sun)},{22,new TownDress(0xB89040,0xB0A48C,0x9C968A,0xC8A44C,Sun)},{23,new TownDress(0x9A3C34,0xE8DCB8,0xC4BC9C,0xA8A04C,Sun)},{24,new TownDress(0x80643C,0xB47850,0xA08068,0xB09048,Sun)},
  {25,new TownDress(0x2C8878,0xECD0A0,0xD4B080,0xB0A458,Sun)},{26,new TownDress(0x2A78A8,0xECC88C,0xD4AC74,0xC0A458,Sun)},{27,new TownDress(0xD07850,0xF0C49C,0xD88C6C,0xC8A04C,Sun)},{28,new TownDress(0x3454A0,0xD89C60,0xC88C54,0xB89C50,Sun)},
  {159,new TownDress(0x1E8A74,0xF0BCA8,0xDCB8A8,0xC0A850,Settled)}, // Zarevan Crown: emerald tile, rose plaster
  {160,new TownDress(0xA89C58,0xD0C090,0x9CA088,0xB0A868,Felt)},    // Reedwake People: reed on everything
  {161,new TownDress(0x6A727C,0xA09C94,0x8C9094,0x807C6C,North)},   // Flintward Clans: split slate, dry stone
  {162,new TownDress(0xD8CCB0,0xA8C4C8,0xB8BCB4,0xC4BC98,North)},   // Saltwind Kin: bleached shingle, sea-blue limewash
  {163,new TownDress(0x4A3E42,0xA85C40,0x6C6468,0x6E5A4C,Settled)}, // Ashroot Hearths: lava stone, red clay
  {164,new TownDress(0x3E7A44,0xA87848,0x7C8870,0x6E9440,Felt)},    // Longshade Bands: broad leaves, carved posts
  {165,new TownDress(0xC88A4C,0xE0B880,0xB0905C,0xC47C44,Felt)},    // Farstep Herds: ochre hide
  {166,new TownDress(0xB8CCDC,0xE4E8EC,0xB0BCC8,0xC8D4DC,North)},   // White Hollow: snow-white turf and bone
  {167,new TownDress(0xC26A40,0xE0A070,0xC07C54,0xC08850,Sun)},     // Splitstone Wells: red rock
  {168,new TownDress(0x8A4C34,0x9CA4A8,0x8C9498,0x94684C,Settled)}, // Underspan Folk: rust plate, old concrete
  {169,new TownDress(0xD49A2E,0xC88C50,0x9C9478,0xE0A838,North)}};  // Honeyoak Steads: honey thatch, oak
 // The peoples of elves, orcs and dwarves who can be set on the home map.
 static readonly TownDress elves=new TownDress(0x58A08C,0xE8ECDC,0xBCC4B8,0xA8B860,Settled),orcs=new TownDress(0x5C3A30,0x946048,0x706458,0x80603C,North),dwarves=new TownDress(0x8A5A34,0xB49C7C,0x8C8884,0x94784C,North){Shared=true};
 // civ below nought is a people the player made: its first flag colour roofs its towns.
 public static TownDress Of(int civ,uint flag)
 {
  TownDress d;if(by.TryGetValue(civ,out d))return d;int kin=civ<0?0:CivilisationCatalog.FantasySpeciesOf(civ);if(kin==SpeciesPeoples.Elves)return elves;if(kin==SpeciesPeoples.Orcs)return orcs;if(kin==SpeciesPeoples.Dwarves)return dwarves;
  if(civ>=0)return null;lock(own){if(!own.TryGetValue(flag,out d))own[flag]=d=new TownDress(flag&0xffffff,0xEADFC8,0xA8A49C,0xC8A24C,Settled);}return d;
 }
 static readonly Dictionary<uint,TownDress> own=new Dictionary<uint,TownDress>();
 // age: 0 dawn, 1 classic, 2 medieval, 3 industrial, 4 modern. Every pixel keeps its light and dark; only what it is made of changes.
 public void Paint(uint[] p,int w,int h,int age)
 {
  for(int i=0;i<p.Length;i++)
  {
   uint c=p[i];if(c>>24==0)continue;int r=(int)(c>>16&255),g=(int)(c>>8&255),b=(int)(c&255),hi=Math.Max(r,Math.Max(g,b)),lo=Math.Min(r,Math.Min(g,b)),span=hi-lo;double sat=hi==0?0:span/(double)hi,hue=span==0?0:hi==r?60.0*(g-b)/span:hi==g?120+60.0*(b-r)/span:240+60.0*(r-g)/span;if(hue<0)hue+=360;
   uint to=0;double mid=0,much=1;
   if(age==0){if(hue>=34&&hue<=54&&sat>.52&&hi>96){to=Thatch;mid=150;}}
   else if(age==1)
   {
    if((hue<=21||hue>352||hue<=27&&sat>.72)&&sat>.64&&hi>88){to=Roof;mid=122;}
    else if(hue>=12&&hue<=30&&sat>.42&&sat<=.66&&hi>110){to=Stone;mid=142;}
    else if(hue>=20&&hue<=60&&sat<.24&&hi>150){to=Wall;mid=222;much=.9;}
    else if(hue>=26&&hue<=48&&sat>=.24&&sat<.56&&hi>90){to=Stone;mid=176;much=.62;}
   }
   else if(age==2)
   {
    if(hue>=196&&hue<=240&&sat>.34&&hi>34){to=Roof;mid=92;}
    else if(hue>=34&&hue<=50&&sat>.6&&hi>120){to=Thatch;mid=160;}
    else if(hue>=18&&hue<=52&&sat>.1&&sat<.48&&hi>158){to=Wall;mid=196;}
    else if(sat<=.24&&hi>62&&hi<232){to=Stone;mid=128;much=.8;}
   }
   else if(age==3)
   {
    if((hue<=20||hue>350)&&sat>.36&&hi>58){to=Wall;mid=96;much=.72;}
    else if(hue>=170&&hue<=250&&sat<.4&&hi<128){to=Roof;mid=66;much=.85;}
    else if(hue>=24&&hue<=54&&sat>.1&&sat<.42&&hi>90){to=Stone;mid=138;much=.7;}
   }
   else
   {
    if(hue>=205&&hue<=240&&sat>.3&&hi<118){to=Roof;mid=66;much=sat<.62&&hi<92?1:.25;/* a tiled roof; dark glass keeps its own colour */}
    else if((hue<=18||hue>350)&&sat>.4&&hi>70){to=Roof;mid=100;much=.7;}
    else if(hue>=185&&hue<=222&&sat>.3&&hi>=118){to=Roof;mid=150;much=.22;}
    else if(hue>=22&&hue<=54&&sat>.06&&sat<.42&&hi>140){to=Wall;mid=196;much=.85;}
   }
   if(mid==0)continue;double lum=r*.3+g*.59+b*.11,k=lum/mid;int tr=(int)(to>>16&255),tg=(int)(to>>8&255),tb=(int)(to&255);
   double nr=tr*k,ng=tg*k,nb=tb*k;if(k>1){double over=Math.Min(1,(k-1)*.55);nr=tr+(255-tr)*over;ng=tg+(255-tg)*over;nb=tb+(255-tb)*over;}
   p[i]=c&0xff000000u|(uint)Cap(r+(nr-r)*much)<<16|(uint)Cap(g+(ng-g)*much)<<8|(uint)Cap(b+(nb-b)*much);
  }
 }
 static int Cap(double v){return v<0?0:v>255?255:(int)v;}
}
}
