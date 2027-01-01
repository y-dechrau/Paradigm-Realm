# Ruined cities, no timber trade, stack limits (1 Jan 2027)

The owner's yes to three offers, in one message: "do the other stuff as well".

## Ruined cities

"please create 3 more collapsed city scaped in different states of decay for each biome". Twenty-seven pictures: still standing, half
fallen, nearly gone, for grassland, hills, desert, snow, wasteland, savanna, forest, jungle and sea (`all-27.png`, `on-the-map.png`).

- SpriteCook, gpt-image-2, three sheets, 21 credits, 6,720 left. Style guide: the game's own `oldworld-1, 2, 3, 8`. Downloaded with the owner's yes.
- `cut.ps1 <sheets> <out>` cuts and scales them; `soft.ps1 <out>` then breaks up the rim of the snow and sea patches and draws the sea to the map's blue.
- `OldCityLooks.cs` chooses by land and tile; nothing is saved, names and rules are unchanged, and older games show them too. On green land, sand
  and sea the first picture stays as a fourth. Only the ruined city, the city under the sand and the drowned city have them.
- Loose copies go to `ParadigmRealm_Data/Look` of both builds until the next editor build.

## Timber is not traded

Both advisers' view: nobody ever needed to. Removed: a leader's request to buy timber, selling and buying it under Court, and timber shipments
on a contested site (stone shipments stay). Timber is still a building material. A small shortage is now the rival's own affair; a lasting one
still makes it ask for the land. In older games an open request lapses without a grudge and agreed deliveries run to their end; the numbers
of the kinds are kept.

## Soldiers on one tile

Three on open ground, four in a fort, five in an own town or colony, three ships at sea (six on any land before). `World.SoldierRoom`.

- Nobody is turned out of a fuller tile in an older game; it takes no more in until there is room.
- A stack's route goes round a tile with room for only some of it, where that costs little (`SplitDetour`).
- **A town is stormed from several sides** (Claude's addition, so that towns can still fall): when a stack attacks a town, the same people's other
  stacks beside it join, six soldiers at most, and share the damage. Soldiers in no stack, dug in or spent stay out. The preview counts them.
- Rivals mass on up to four sides of a town.

Measured with `-warProbe`, the same five games of 150 turns: 14 towns taken in 23 wars before, 12 in 25 with the new limits (7, 3, 3, 1, 0 a game
before; 7, 2, 2, 1, 0 in the final version). Turn time the same (289 ms before, 273 after, the slowest game alone).

## ChatGPT's review (read-only)

All four points taken: a stack is split only after the fight, so four in a fort strike as four; a rival's storm starts from the side it was
reckoned from; a settler leading an escort also goes round a full tile; rivals count only archers that can shoot, and those two tiles off now do.

## Checks

43 rule sets pass (new: "how many soldiers a tile holds"). Screens: ruins 45, land talk 21, old world 31, drive and thrones 126, tutorial 121,
realms 60, units 21, boat 18, way 8, ground 7, training 5: none fail. Full checks pass.
A copy of the owner's newest save loads. Not hand-played.

## Checks brought up to date

Five lines that had failed since December were looked into. None was a fault of the game:

- "a leaf is seen in the valley", "a gateway being opened shows colour on its stone": nobody stood by the test map's gateway, so it lay in the mist. Somebody does now.
- "canopy is seen in the valley": the painted trees of 13 December stand still. No longer looked for.
- "roads on farm tiles go round the fields": the fields fill their tile since 20 December; the limit is now half of the old crossing (it is 41%), not a third.
- "grassland is painted in many tones": written for the earlier blended ground; now at least 30 (it has 45).

ChatGPT looked for a fault hidden by these changes and found none. Taken: the farm road line now also fails when any single tile is worse than
the plain road. Not taken: a check for the older swaying groves, which are only drawn with the old map look.
