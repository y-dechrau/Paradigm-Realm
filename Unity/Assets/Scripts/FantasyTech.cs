using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The fantasy world's own research tree (owner order, 21 Dec 2026; read Unity/Design/Fantasy-Research-2026-12-21/README.md).
// As with the land (FantasyLand.cs), every technology keeps its number, what it needs, what it costs and what it does, so
// saves, rivals and balance are the same in both worlds. What changes on the fantasy world is what the player reads and
// sees: each technology's name, its lore, the people it is credited to, its painted picture, and the names of the six ages.
// The words are in FantasyTechData.cs (one line a technology, by the catalogue's id).
//
// How it is switched: the catalogue's Names, Descriptions and EraNames arrays are written over in place (UseSkin), because
// every screen and message reads those arrays (World.TechNames is the same array as Names). RealmGame.SyncLandSkin calls it
// when the world on show changes kind. Nothing in the rules looks a technology up by its name; they use ids and numbers.
// A sentence shown to the player must never spell a technology's name out: use TechnologyCatalog.Called("id").
public static partial class TechnologyCatalog {
 // 0 the Earth's tree, 1 the fantasy world's.
 public static int Skin;
 public static readonly string[] FantasyEraNames={"Waking Age","Rune Age","Banner Age","Forge Age","Aether Age","Gate Age"};
 // What the people of this world call a technology, by its id or the id of an older technology folded into it.
 public static string Called(string id){int i=Index(id);return i>=0?Names[i]:id;}
 static string[] earthNames,earthDescriptions,earthEras,fantasyNames,fantasyDescriptions;
 // 'E' elves, 'D' dwarves, 'O' orcs, 'A' all three; '\0' where the fantasy tree has no entry.
 public static readonly char[] FantasyPeople=new char[Count];
 public static string PeopleCredit(int t){
  if(Skin!=1||t<0||t>=Count)return "";
  switch(FantasyPeople[t]){case 'E':return "Elven lore";case 'D':return "Dwarven craft";case 'O':return "Orcish way";case 'A':return "Known to all three peoples";}
  return "";}
 // Whether the fantasy tree has its own words for this technology (every one in the researched tree must: FantasyTechChecks).
 public static bool HasFantasy(int t){Build();return t>=0&&t<Count&&fantasyNames[t]!=null;}
 public static string FantasyName(int t){Build();return t>=0&&t<Count?fantasyNames[t]??earthNames[t]:"";}
 public static string EarthName(int t){Build();return t>=0&&t<Count?earthNames[t]:"";}
 static void Build(){
  if(earthNames!=null)return;
  // Taken while the arrays still hold the Earth's words: UseSkin is the only thing that ever writes over them.
  earthNames=(string[])Names.Clone();earthDescriptions=(string[])Descriptions.Clone();earthEras=(string[])EraNames.Clone();
  fantasyNames=new string[Count];fantasyDescriptions=new string[Count];
  int was=Skin;Skin=1; // EffectText names the fantasy world's land while the fantasy descriptions are written
  try{
   foreach(var line in FantasyTechData.Lines){
    var f=line.Split('|');if(f.Length<4)continue;int i=Index(f[0]);if(i<0||Ids[i]!=f[0])continue;
    fantasyNames[i]=f[1];FantasyPeople[i]=f[2].Length>0?f[2][0]:'A';
    string about=f[3];
    if(!IsKeystone(i)){string effect=EffectText(Effects[i]);if(effect!="")about+=" "+char.ToUpperInvariant(effect[0])+effect.Substring(1)+".";if(Ids[i]==World.BridgeTech)about+=" "+World.BridgeDescription;}
    fantasyDescriptions[i]=about;
   }
  }finally{Skin=was;}
 }
 public static void UseSkin(int skin){
  skin=skin==1?1:0;Build();if(skin==Skin)return;Skin=skin;
  for(int i=0;i<Count;i++){
   Names[i]=skin==1&&fantasyNames[i]!=null?fantasyNames[i]:earthNames[i];
   Descriptions[i]=skin==1&&fantasyDescriptions[i]!=null?fantasyDescriptions[i]:earthDescriptions[i];}
  for(int e=0;e<EraNames.Length;e++)EraNames[e]=skin==1&&e<FantasyEraNames.Length?FantasyEraNames[e]:earthEras[e];
 }
 // The first sentence of a technology's description, for the one line under its picture.
 public static string FirstSentence(int t){
  string d=t>=0&&t<Count?Descriptions[t]:null;if(string.IsNullOrEmpty(d))return "";
  int cut=d.IndexOf(". ",StringComparison.Ordinal);return (cut>0?d.Substring(0,cut):d.TrimEnd('.'))+".";}
}
public partial class RealmGame {
 readonly Dictionary<string,Texture2D> fantasyTechArt=new Dictionary<string,Texture2D>();
 // The fantasy tree's picture for a technology: Resources/UI/TechFantasy/tech-<id>, or, in a build the editor did not make,
 // the loose file ParadigmRealm_Data/TechFantasy/tech-<id>.png. Null where there is none: the Earth's picture stands in.
 Texture2D FantasyTechArt(string id){
  Texture2D t;if(fantasyTechArt.TryGetValue(id,out t))return t;
  t=Resources.Load<Texture2D>("UI/TechFantasy/tech-"+id);
  if(t==null)try{string file=System.IO.Path.Combine(Application.dataPath,"TechFantasy","tech-"+id+".png");
   if(System.IO.File.Exists(file)){t=new Texture2D(2,2,TextureFormat.RGBA32,true);if(!t.LoadImage(System.IO.File.ReadAllBytes(file),true)){Destroy(t);t=null;}else{t.name="tech-"+id;t.wrapMode=TextureWrapMode.Clamp;}}}catch(Exception){t=null;}
  if(t!=null)t.filterMode=FilterMode.Trilinear;
  fantasyTechArt[id]=t;return t;}
}
// Rules of the fantasy tree's words, run with -ruleChecks (inside the built game; not a Unity test run).
public static class FantasyTechChecks {
 public static string Run(){
  var bad=new List<string>();Action<bool,string> Check=(ok,what)=>{if(!ok)bad.Add(what);};
  int was=TechnologyCatalog.Skin;
  try{
   TechnologyCatalog.UseSkin(0);
   var earth=(string[])TechnologyCatalog.Names.Clone();var earthAges=(string[])TechnologyCatalog.EraNames.Clone();
   Check(TechnologyCatalog.Called("wheel")=="The Wheel"&&TechnologyCatalog.Called("mining")=="Bronze Working","on Earth a technology is called by its Earth name, folded ones by their keystone");
   TechnologyCatalog.UseSkin(1);
   int active=0;var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);var credit=new Dictionary<char,int>();
   for(int i=0;i<TechnologyCatalog.Count;i++){
    if(!TechnologyCatalog.IsActive(i))continue;active++;string n=TechnologyCatalog.Names[i],d=TechnologyCatalog.Descriptions[i];
    Check(TechnologyCatalog.HasFantasy(i),"the fantasy tree has its own words for "+earth[i]);
    Check(seen.Add(n),"no two fantasy technologies share the name "+n);
    Check(i==TechnologyCatalog.Index("transcendence")||n!=earth[i],earth[i]+" has a name of its own on the fantasy world");
    Check(!string.IsNullOrEmpty(d)&&d.Length>=40&&d.EndsWith("."),n+" has a description");
    Check(n.Length<=24,n+" fits a research card (24 letters at most)");
    Check(d==null||d.IndexOf("Concord",StringComparison.OrdinalIgnoreCase)<0&&d.IndexOf("Divus",StringComparison.OrdinalIgnoreCase)<0,n+" names nothing the owner removed");
    char p=TechnologyCatalog.FantasyPeople[i];Check(p=='E'||p=='D'||p=='O'||p=='A',n+" is credited to a people");int c;credit.TryGetValue(p,out c);credit[p]=c+1;
    if(!TechnologyCatalog.IsKeystone(i))Check(d!=null&&d.Contains(char.ToUpperInvariant(TechnologyCatalog.EffectText(TechnologyCatalog.Effects[i])[0])+TechnologyCatalog.EffectText(TechnologyCatalog.Effects[i]).Substring(1)),n+" says what its rule gives");
   }
   Check(active==TechnologyCatalog.ActiveCount,"every researched technology was looked at ("+active+")");
   foreach(char p in "EDO"){int c;credit.TryGetValue(p,out c);Check(c>=20,"each people is credited with at least twenty ("+p+": "+c+")");}
   Check(TechnologyCatalog.EraNames[0]=="Waking Age"&&TechnologyCatalog.EraNames.Distinct().Count()==6&&TechnologyCatalog.EraNames.All(e=>e.EndsWith(" Age")),"the six ages have their fantasy names");
   Check(TechnologyCatalog.Called("wheel")==TechnologyCatalog.Names[TechnologyCatalog.Index("wheel")]&&TechnologyCatalog.Called("wheel")!="The Wheel","messages call a technology what this world calls it");
   Check(TechnologyCatalog.EffectText("F:0").Contains(World.FantasyTerrainNames[0]),"effects name the fantasy world's land");
   Check(World.TechNames==TechnologyCatalog.Names,"the world's names are the catalogue's own array");
   TechnologyCatalog.UseSkin(0);
   bool back=true;for(int i=0;i<TechnologyCatalog.Count;i++)back&=TechnologyCatalog.Names[i]==earth[i];for(int e=0;e<6;e++)back&=TechnologyCatalog.EraNames[e]==earthAges[e];
   Check(back&&TechnologyCatalog.EffectText("F:0").Contains(World.TerrainNames[0]),"and the Earth's tree comes back whole");
  }finally{TechnologyCatalog.UseSkin(was);}
  return bad.Count==0?"":string.Join("; ",bad.ToArray());
 }
}
}
