using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The faiths by name (owner order, 29 Dec 2026). Before that day the home world's faiths were real ones; a game saved then keeps the
// names of the faiths it had already founded (World.olderFaiths, noted once when it is loaded: save version 52). They are never offered.
public static class OlderFaithNames {
 public static readonly string[] Names={"Christianity","Islam","Hinduism","Buddhism","Judaism","Sikhism","Taoism","Confucianism","Shinto","Jainism","Zoroastrianism","Baha'i Faith","Egyptian Religion","Mesopotamian Religion","Greco-Roman Religion","Norse Religion","Manichaeism","Mithraism","Tengrism","Aztec Religion","Inca Religion","Celtic Druidism","Canaanite Religion"};
}
public partial class World {
 public List<int> olderFaiths=new List<int>();
 public bool OlderFaith(int r){return olderFaiths!=null&&olderFaiths.Contains(r);}
 void NoteOlderFaiths(){olderFaiths=new List<int>();for(int r=0;r<ReligionCatalog.Count;r++)if(Record(r)!=null||nations!=null&&nations.Any(n=>n!=null&&n.founded==r)||cities!=null&&cities.Any(c=>c!=null&&c.religion==r))olderFaiths.Add(r);}
 bool OlderFaithsValid(){return olderFaiths!=null&&olderFaiths.All(r=>r>=0&&r<ReligionCatalog.Count);}
 public string FaithName(int r){var f=Record(r);if(f!=null&&f.name!="")return f.name;return OlderFaith(r)&&r>=0&&r<OlderFaithNames.Names.Length?OlderFaithNames.Names[r]:ReligionCatalog.Name(r);}
 // In a sentence: "the Long Road". The older names stand alone, and so does "None".
 public string TheFaith(int r){return r<0||r>=ReligionCatalog.Count||OlderFaith(r)?FaithName(r):"the "+FaithName(r);}
 public string FaithFamily(int r){return OlderFaith(r)?"Older faith":ReligionCatalog.Tradition(r);}
 public string FaithStory(int r){return OlderFaith(r)?"A faith this world already had.":ReligionCatalog.History(r);}
 public string FaithGift(int r){string gift=ReligionCatalog.GiftTexts[FaithTenet(r)];return OlderFaith(r)||IsBranchSlot(r)?gift:ReligionCatalog.TenetName(r)+": "+gift;}
 // The elves, orcs and dwarves of the fantasy map never knew the old world, so a faith about it cannot be founded there.
 public bool FaithFits(int r){return !FantasyLand||!ReligionCatalog.HomeOnly(r);}
}
}
