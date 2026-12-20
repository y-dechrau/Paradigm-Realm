using System;
using System.Linq;
namespace ParadigmRealm {
// A gateway as a landmark (owner decision, 6 Dec 2026). Until a civilisation has read its seal or seen it open, a gateway is only a
// strange place with a name: the name of its design (GateDesigns.Names), given by the scouts who found it. Every player-facing
// surface uses that name while it is unexplained: the discovery screen, the map plate, the tile card, the unit's order, the Book of
// Legends. Once explained, the name gains "Gateway" ("The Broken Ring — Gateway") and the world beyond enters the Book of Legends.
// Presentation only: the gate's internal identity, its seals and every rule that opens it are unchanged (GateSites.cs, Realms.cs,
// GateExpedition.cs). The discovery text describes only what that design's picture shows (Resources/Gates/gate-NN-panel-dormant).
public static class GateLandmarks {
 // The plain fallback gateway (a gate end with no design, from an unresolved older save): two pillars and a lintel.
 public const string FallbackName="Standing Stones";
 // Index by design (1-12); 0 is the fallback. Two paragraphs: what the scouts saw, then how the place got its name.
 public static readonly string[] Discovery={
  "Two weathered pillars of stone stand in the open with a lintel laid across them. They hold up nothing and frame only the land behind.\n\nWhen the scouts return, they scratch the shape in the earth to show the others. From then on, your people call the place the Standing Stones.",
  "In a clearing among the trees stands an arch of grey stone, green with moss. Fallen blocks lie in the grass beside it.\n\nWhen the scouts return, they scratch its shape in the earth to show the others. From then on, your people call the place the Broken Arch.",
  "Between green hills, a flight of stone steps runs down into the hillside, walled on either side. The bottom is lost in shadow.\n\nWhen the scouts return, they tell of steps that lead down into the ground. From then on, your people call the place the Sunken Steps.",
  "Set into the mountainside is a smooth face of cut stone, taller than ten men. Three narrow slits cross it, and a faint cold light shows in them.\n\nThe scouts say it looks like a shutter drawn across the rock. From then on, your people call the place the Mountain Shutter.",
  "A great curve of stone rises from the gravel. A smaller piece lies a few paces away. The same dark bands run across both.\n\nWhen the scouts return, they scratch its shape in the earth to show the others: most of a circle, broken off. From then on, your people call the place the Broken Ring.",
  "In a clearing deep in the jungle stand two tall blades of dark stone. A thin rod of metal runs from one to the other, and a point of light glints on it.\n\nThe scouts cannot say who cut them. From then on, your people call the place the Jungle Blades.",
  "Set in the water lies a great round plate of green bronze, its face cut into curved leaves that meet at the centre. The water laps at its rim.\n\nThe scouts say it is like the eye of some huge beast, closed. From then on, your people call the place the Shoreline Iris.",
  "Among the trees, a square shaft lined with stone drops into the dark. A frame of old timber leans over it, and roots have grown down its walls.\n\nThe scouts drop a stone in and wait a long time for the sound. From then on, your people call the place the Old Shaft.",
  "Among the dunes, frames of green bronze rise from the sand, one inside the next, each smaller than the last. Most of each is still buried.\n\nThe scouts dig at the sand, but the wind fills the hole again. From then on, your people call the place the Buried Frames.",
  "On a green hilltop, a great stone lid has been pushed aside from a dark opening in the ground. Standing stones lean in the grass around it.\n\nThe scouts take it for an old grave, opened long ago. From then on, your people call the place the Unsealed Barrow.",
  "Where the river runs under a cliff, an opening of cut stone stands at the waterline, barred with iron. An old wooden jetty rots beside it.\n\nThe river flows in under the bars. From then on, your people call the place the Drowned Passage.",
  "On the stony ground lies a square plate of bronze, set flush with the earth and edged in stone. A great toothed wheel shows at one side, and a short pillar beside it holds a small glowing light.\n\nThe scouts say the plate rang hollow under their feet. From then on, your people call the place the Deep Lift.",
  "In a cliff face is a square opening, and before it a block of stone the size of a house hangs in the air, a hand's breadth off the ground. Blue lights glimmer beneath it.\n\nThe scouts would not stand under it. From then on, your people call the place the Weightless Seal.",
 };
}
public partial class World {
 // The design shown for a gate end, or 0 for the plain fallback.
 public int LandmarkDesign(Tile t){var s=ShownSite(t)??SiteOf(t);return s!=null&&s.design>=1&&s.design<=GateDesigns.Count?s.design:0;}
 // "Broken Ring": the landmark's name, without "the".
 public string LandmarkName(Tile t){int d=LandmarkDesign(t);return d>0?GateDesigns.Names[d]:GateLandmarks.FallbackName;}
 // Has this civilisation learned what the place is? Its seal read by one of its people, or the gate open.
 public bool GateExplained(int owner,Tile t){if(t==null||t.gateLink<=0)return false;if(GateOpen(t)||GateSteady(t))return true;var s=StudyOf(owner,t);return s!=null&&s.known;}
 // The name on the map, the tile card and screen titles: "The Broken Ring", and "The Broken Ring — Gateway" once explained.
 public string LandmarkTitle(int owner,Tile t){return "The "+LandmarkName(t)+(GateExplained(owner,t)?" — Gateway":"");}
 // A quiet status for the Book of Legends.
 public string LandmarkStatus(int owner,Tile t){if(GateOpen(t))return "Open";if(GateExplained(owner,t))return "Its seal has been read";return "Unexplained";}
 public string LandmarkDiscovery(Tile t){return GateLandmarks.Discovery[LandmarkDesign(t)];}
 // Home-world landmarks the player has found, nearest the capital first.
 public System.Collections.Generic.List<Tile> FoundLandmarks(){
  if(gatesFound==null)return new System.Collections.Generic.List<Tile>();var capital=cities.Find(c=>c.id==nations[0].capital&&c.owner==0);
  return gatesFound.Where(i=>i>=0&&i<tiles.Length&&tiles[i].gateLink>0).Select(i=>tiles[i]).OrderBy(g=>capital==null?0:Distance(capital.x,capital.y,g.x,g.y)).ToList();}
}
}
