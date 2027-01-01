using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// A settlement beyond a gateway keeps watch over its own land and can be reached from the map (owner, 1 Jan 2027: "why when
// establishing a settlement in another world is the settlement unreachable?"). It used to see its surroundings once, as it was
// founded, so the mist closed over it as soon as its Settler was gone; and a click on it did nothing, since only cities were asked for.
public partial class World {
 public int ColonyReach(Colony c){return FamilyAt(At(c.x,c.y))==DimensionFamily.Resonant&&Knows(c.owner,DimensionFamily.Resonant,AdaptationCatalog.ListeningStones)?4:2;}
 // The land it sees: never that of another world, which may lie only two rows off on the sheet (ChatGPT's review).
 IEnumerable<Tile> ColonyLand(Colony c){int reach=ColonyReach(c),realm=At(c.x,c.y).realm;for(int dy=-reach;dy<=reach;dy++)for(int dx=-reach;dx<=reach;dx++){var t=StepIn(c.x,c.y,dx,dy,reach);if(t!=null&&t.realm==realm)yield return t;}}
 bool ColonySees(int owner,int x,int y){if(colonies==null||colonies.Count==0)return false;var t=At(x,y);if(t==null||t.realm==0)return false;foreach(var c in colonies)if(c.owner==owner&&At(c.x,c.y).realm==t.realm&&Distance(x,y,c.x,c.y)<=ColonyReach(c))return true;return false;}
}
public partial class RealmGame {
 int colonyShown=-1;// the settlement its own page opens on
 Colony OwnColonyAt(int x,int y){if(world==null)return null;var c=world.ColonyAt(x,y);return c!=null&&c.owner==0?c:null;}
 // Its page: Empire, Gates and colonies, with this settlement at the top.
 void OpenColony(Colony c){if(c==null)return;tilePicker=false;moveMode=false;colonyShown=c.id;dimensionTab=2;detailsScroll=Vector2.zero;ResetMapGesture();detailsScreen="Dimensions";}
}
}
