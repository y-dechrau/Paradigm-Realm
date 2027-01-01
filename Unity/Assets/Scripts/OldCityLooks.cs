namespace ParadigmRealm {
// The fallen cities of the old world in many states (owner, 1 Jan 2027: "create 3 more collapsed city scaped in different states of
// decay for each biome"). Twenty-seven pictures, Resources/Look/oldcity-<land>-<1..3>: still standing, half fallen, nearly gone, for
// nine kinds of land (sheets and cutting: Design/Ruined-Cities-2027-01-01). Where the first picture suits the land as well (green
// land, sand and sea) it is the fourth. Which one a city wears follows from its tile alone: nothing is saved, names and rules are
// unchanged, and it never changes as the game goes on unless the land itself does.
public static class OldCityLooks {
 public const int States=3;
 public static readonly string[] Lands={"grass","hills","desert","snow","waste","savanna","forest","jungle","sea"};
 public static string Land(int kind,int terrain){
  if(kind==OldWorld.Sunken)return "sea";if(kind==OldWorld.SandCity)return "desert";if(kind!=OldWorld.City)return "";
  switch(terrain){case 1:return "forest";case 2:return "hills";case 3:return "desert";case 8:case 13:case 14:case 15:return "snow";case 10:case 17:return "waste";case 11:return "jungle";case 16:case 20:return "savanna";default:return "grass";}}
 static bool FirstSuits(string land){return land=="grass"||land=="forest"||land=="desert"||land=="sea";}
 // 0: the picture of 25 Dec 2026; 1 to 3: still standing, half fallen, nearly gone.
 public static int State(string land,int x,int y){if(land=="")return 0;unchecked{int h=x*73856093^y*19349663^land.Length*83492791;h^=h>>13;h*=1274126177;h^=h>>16;h&=0x7fffffff;return FirstSuits(land)?h%(States+1):1+h%States;}}
 public static string Name(string land,int state){return "oldcity-"+land+"-"+state;}
}
public partial class RealmGame {
 static string OldSitePicture(Tile t){string land=OldCityLooks.Land(t.oldSite,t.terrain);int state=OldCityLooks.State(land,t.x,t.y);return state==0?"oldworld-"+t.oldSite:OldCityLooks.Name(land,state);}
}
}
