using System;
using System.IO;
using System.Linq;
using System.Text;
using ParadigmRealm;
// Writes every civilisation's lore, straight from the game's own tables, to one Markdown file the owner can edit (owner request,
// 6 Dec 2026). Each civilisation keeps a heading with its catalogue number so edited text can be brought back into the right place.
// Unity -batchmode -quit -executeMethod LoreExport.Run -loreOut <file.md>
public static class LoreExport {
 public static void Run(){
  var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-loreOut");string path=i>=0&&i+1<args.Length?args[i+1]:"CIVILISATION-LORE.md";
  var sb=new StringBuilder();int missingCount=0;
  sb.AppendLine("# Paradigm Realm: civilisation lore");sb.AppendLine();
  sb.AppendLine("Exported from the game's data on "+DateTime.Now.ToString("d MMMM yyyy")+". Every civilisation in the catalogue is here, with exactly the text the game shows.");sb.AppendLine();
  sb.AppendLine("**How to edit:** change any text under a heading. Keep the headings, including the number in brackets, so the changes can be put back into the game in the right place. A line marked *(missing)* has no text in the game yet.");sb.AppendLine();
  sb.AppendLine("Groups:");sb.AppendLine();
  sb.AppendLine("1. Fantasy kingdoms: the playable civilisations and home-world rivals.");
  sb.AppendLine("2. Real-world civilisations: set aside on 26 Nov 2026 (not offered, never rivals; kept for old saves).");
  sb.AppendLine("3. The peoples of the other worlds, world by world, with each world's history. These are the peoples new games use.");
  sb.AppendLine("4. Earlier peoples of the other worlds: no longer placed in new games, kept for older saves.");sb.AppendLine();
  Func<int,string> status=c=>{if(c<17||c==FantasyKingdoms.First)return CivilisationCatalog.Enabled[c]?"Playable":CivilisationCatalog.AwaitingArt[c]?(UnityEngine.Resources.Load<UnityEngine.Texture2D>("Leaders/leader-"+CivilisationCatalog.Portraits[c].ToString("00"))!=null?"Playable (its portrait is in the game)":"Waiting for portrait art"):"Set aside";if(c<29)return "Set aside (real world)";return c>=SpeciesPeoples.First&&c<FantasyKingdoms.First?"Native people of another world":"Older saves only";};
  Action<int> civ=c=>{
   var e=CivLore.Of(c);sb.AppendLine("### "+CivilisationCatalog.Names[c]+" ("+c+")");sb.AppendLine();
   Action<string,string> line=(label,text)=>{if(string.IsNullOrWhiteSpace(text)){sb.AppendLine("**"+label+":** *(missing)*");missingCount++;}else sb.AppendLine("**"+label+":** "+text.Trim());sb.AppendLine();};
   Action<string,string> block=(label,text)=>{sb.AppendLine("**"+label+":**");sb.AppendLine();if(string.IsNullOrWhiteSpace(text)){sb.AppendLine("*(missing)*");missingCount++;}else foreach(var para in text.Trim().Split(new[]{"\n\n"},StringSplitOptions.None))sb.AppendLine(para.Trim()+"\n");sb.AppendLine();};
   sb.AppendLine("*"+status(c)+(c>=29&&CivilisationCatalog.NativeRealm(c)>0?" · "+World.RealmNames[CivilisationCatalog.NativeRealm(c)]:"")+"*");sb.AppendLine();
   line("Leader",CivilisationCatalog.Leaders[c]);
   {int p=CivilisationCatalog.Portraits[c];if(CivilisationCatalog.PortraitTitles!=null&&p<CivilisationCatalog.PortraitTitles.Length)line("Leader's title",CivilisationCatalog.PortraitTitles[p]);}
   line("Traits",string.Join(", ",CivilisationCatalog.Traits[c].Select(t=>CivilisationCatalog.TraitNames[t]).ToArray()));
   if(CivilisationCatalog.Greetings!=null&&c<CivilisationCatalog.Greetings.Length)line("Greeting",CivilisationCatalog.Greetings[c]);
   if(e==null){sb.AppendLine("*(no lore entry at all)*");sb.AppendLine();missingCount++;return;}
   line("Epithet",e.Epithet);block("Background",e.Background);block("History",e.History);
   line("Strengths",e.Strengths);line("Weaknesses",e.Weaknesses);
   line("Ability: "+(e.Ability??""),e.AbilityText);line("Unique unit: "+(e.Unit??""),e.UnitText);line("Unique building: "+(e.Building??""),e.BuildingText);line("Weakness: "+(e.Weakness??""),e.WeaknessText);
   line("Agenda",e.Agenda>=0&&e.Agenda<CivLore.AgendaNames.Length?CivLore.AgendaNames[e.Agenda]+": "+CivLore.AgendaTexts[e.Agenda]:"");
   sb.AppendLine("---");sb.AppendLine();};
  sb.AppendLine("## 1. Fantasy kingdoms");sb.AppendLine();
  foreach(int c in Enumerable.Range(0,17).Concat(new[]{FantasyKingdoms.First}))civ(c);
  sb.AppendLine("## 2. Real-world civilisations (set aside)");sb.AppendLine();
  for(int c=17;c<29;c++)civ(c);
  sb.AppendLine("## 3. Peoples of the other worlds");sb.AppendLine();
  for(int r=1;r<=World.RealmCount;r++){
   var peoples=Enumerable.Range(SpeciesPeoples.First,FantasyKingdoms.First-SpeciesPeoples.First).Where(c=>CivilisationCatalog.NativeRealm(c)==r).ToList();if(peoples.Count==0)continue;
   sb.AppendLine("## "+World.RealmNames[r]);sb.AppendLine();
   sb.AppendLine("### World history: "+World.RealmNames[r]);sb.AppendLine();
   var h=r<SpeciesPeoples.WorldHistories.Length?SpeciesPeoples.WorldHistories[r]:null;if(string.IsNullOrWhiteSpace(h)){sb.AppendLine("*(missing)*");missingCount++;}else foreach(var para in h.Trim().Split(new[]{"\n\n"},StringSplitOptions.None))sb.AppendLine(para.Trim()+"\n");
   if(r<World.RealmTexts.Length){sb.AppendLine("**Short description:** "+World.RealmTexts[r]);sb.AppendLine();}
   sb.AppendLine("---");sb.AppendLine();foreach(int c in peoples)civ(c);}
  sb.AppendLine("## 4. Earlier peoples of the other worlds (older saves only)");sb.AppendLine();
  for(int r=1;r<=World.RealmCount;r++){
   var peoples=Enumerable.Range(29,SpeciesPeoples.First-29).Where(c=>CivilisationCatalog.NativeRealm(c)==r).ToList();if(peoples.Count==0)continue;
   sb.AppendLine("## Earlier: "+World.RealmNames[r]);sb.AppendLine();
   var h=r<SealedPeoples.WorldHistories.Length?SealedPeoples.WorldHistories[r]:null;if(!string.IsNullOrWhiteSpace(h)){sb.AppendLine("### Earlier world history: "+World.RealmNames[r]);sb.AppendLine();foreach(var para in h.Trim().Split(new[]{"\n\n"},StringSplitOptions.None))sb.AppendLine(para.Trim()+"\n");sb.AppendLine("---");sb.AppendLine();}
   foreach(int c in peoples)civ(c);}
  var text=sb.ToString().Replace("*(missing)*","*(missing)*");
  text=text.Replace("Groups:","Lines with no text yet: "+missingCount+".\n\nGroups:");
  Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));File.WriteAllText(path,text,new UTF8Encoding(false));
  UnityEngine.Debug.Log("LORE: wrote "+path+" ("+missingCount+" missing lines)");
 }
}
