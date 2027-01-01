# Four units for the new world, sharper farms, and six rules (1 January 2027)

Owner orders of the day: animate the Priest, Medic, Warrior and Worker; give the farms the mountains' definition; no resource on an
ancient road; who protects each town; why a settlement in another world could not be reached; one river joins its towns after Sailing; the minimap broke land the map shows as one; "First contact required" before a people in plain sight.

## Units (`NewUnits.cs`)
- `four-units-sheet.png`: the painted sheet (SpriteCook, gpt-image-2). `cut.ps1`, `grid.ps1`: figures cut from it at their true pixel
  size, the axe roughened to flint by hand. `clips.ps1`, `make.ps1`: clips laid over the standing figure, specks cleaned, bad frames left out.
- Game pictures: `Resources/Visuals/NewUnits` (until an editor build: loose in `ParadigmRealm_Data/Units`). Eight frames in a row; a clip
  with a raised tool has a canvas a quarter larger, drawn a quarter larger (`FigureGrows`). Every frame is set down as the still is.
- Priest, Medic, Warrior in every age; the Worker with stone tools in the Dawn Age, the steel spade afterwards. Peoples with art of
  their own keep it. 234 credits of the 260 agreed.

## Farms (`FarmFields.cs`)
The fields were painted at two pixels to a design pixel, the mountains at about four. Now four (`Texel`), near at hand every screen pixel
for itself: one-pixel lines on the dark side only, hedges of bushes, plants in the rows, five tones to a colour. Hills stay at two
(`OnHills`), as `HillRelief.Fine` is. About 8 ms a tile on a worker thread (4 before). No plot has moved.

## Rules
- `OldRoadClear.cs`: a resource on an ancient road moves to like ground near by; on owned ground in a begun game the road gives way instead.
- `TownGuard.cs`: units in a town, beside it and on the way, in the "Which town raises" list.
- `ColonySight.cs`: a settlement beyond a gateway saw its land only on the day it was founded and nothing answered a click on it. It
  now lights two tiles round it (four with Listening Stones) and a click opens Gates and colonies with it on top. Drawn larger.
- `World.RiverCarries`: after Sailing the whole river joins every own town on or beside it, also through other peoples' land (not in
  a war with them) and along stretches never explored. An enemy unit on the river still cuts it.
- `MiniMapPaint.Bridge`: each dot of the minimap takes a vote of the land round it, so water on both sides outvoted land one tile wide. A strip
  now joins two touching land tiles. Pictures before and after: `-miniProbe <save> <folder> -miniNarrow`.
- `World.ShutAway` (`DormantWorlds.cs`): the peoples of another world could not be met until EVERY gateway in the game was open, so
  they could be seen but not fought or talked to. Now the world's own gateway, or a unit, colony or sight there, is enough. Contact itself: a unit,
  town or border of theirs comes into your view. An attack order looks once more first. A visitor in plain sight is met even when its own world is shut. While gateways are still sealed they plan wars and take the difficulty bonuses of a rival only once a home people is at war with them (`ActiveRival`).

## Later the same day
- **The way through a country** (`PassageRoute.cs`, `PassageRouteUI.cs`): whoever gives passage decides the way. The player drags it over their own
  land with the tool that marks land for a proposal; a guest may not leave it. To cross a rival's land you click where you want to
  go and they choose the way: by roads, away from towns; friends open all their land. One way costs less than all the land. Old
  deals, and deals between rivals, stay "all their land". The game's check: `-wayOnly`.
- **Wonders** (`WonderRace.cs`): one town of each people on a given wonder. When somebody finishes it, all other work ends: gold paid and
  materials laid come back whole, half the work becomes timber and stone (gold before). Two towns on one in an older game: the one furthest on keeps it.
- **Training** (`TownTraining.cs`): one national list made a unit in one town wait for a unit in another. Now each town with orders is a line:
  3 arms of its own smiths, what it makes itself, an equal share of what the idle towns make. One town alone is as fast as before; three towns
  of eight citizens raise three Warriors in 8 turns where the list took 5, 10 and 15. A lost town's order goes to the capital. `-trainOnly`.
- **Explore**: a Boat may only sail beside land. The owner's had seen all the shore it can reach, so Explore stopped at once without a word and the boat
  was asked about again each turn. It now says so and keeps watch until ordered.
- **Timber trade**: ChatGPT and Claude both advise taking the timber trades out and keeping timber as a building material. Not done: the owner decides.

ChatGPT's review, taken: each request keeps its own marked way; a town ceded at a peace table does not hand over what its old owner paid; strips one tile
wide may be crossed; the search for a rival's way tries every opening; a captured town trains nobody. Not taken: a finished formation waiting for room may still be
sent to any town (as designed 20 Nov 2026); replacing a begun building in the Cities list gives back what was paid, where
the city screen's Abandon does not (left: a silent loss there would be worse).

Checks: `-newUnitsOnly`, `MiniBridgeChecks`, `DormantChecks`, `TradeNetworkChecks`, `OldWorldChecks`, `FarmFieldsChecks`, `-riverFarmOnly`.
