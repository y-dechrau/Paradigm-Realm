# Rivers that carry trade, a quicker map, and no ruler to look after (30 Dec 2026)

Owner's words: "foxhollow is connected to splitstone (capital) via river to bone dry"; the mini-map "needs to render faster"; "when navigating through the main map there is still too much lag"; "the player is the ruler i dont think this game mechanics is needed"; and, for the night, "make any changes you and gpt see fit".

## 1. Rivers carry trade over unclaimed land (rule)

A river joins towns as a road does: over a people's own land **and over land nobody owns**, once that people knows Sailing (`World.RiverCarries`, `TradeNetwork.cs`; `CarriesTrade` in `ConnectTowns.cs`). Never over a rival's land. On the owner's save (a copy) Foxhollow is now "joined by river, +1 gold". Deepwell and Eastmere there are still not joined; both have gaps with no road. Checks: `-ruleChecks <folder> -only trade`.

## 2. The map (drawing only)

| 1920 x 1080, the owner's save | before | after |
|---|---|---|
| Standing still, closest zoom | 57-89 frames a second | 131 |
| Moving over new land, closest / middle / far | 21-45 for all three | 115 / 76 / 30 |
| Longest single stop while moving over new land | 113-542 ms | 33-72 ms |
| Longest single stop over land already drawn | 58-170 ms | 15-30 ms |
| Mini-map redrawn after a unit moves | 655-1,043 ms | 220-278 ms |

Measured with `-panProbe <save> <folder>` and `-miniProbe <save> <folder>`. Far out is still the slowest view.

- `MapPace.cs`: a time budget for each frame. Whatever is over it waits for the next frame.
- Ground, roads, farm roads and old bridges are painted on worker threads (`PaintAside`, `Aside`, `OldGround.cs`). **A painter there may touch only its own data, read-only data, or data made for several threads; `PixelArt.Skin` is per thread for it.**
- **A closure that captures a parameter takes memory at every call, even where it is not reached.** In code called for every tile, keep the search in a method of its own (`SeenByAny`, `RiverBegin`).
- **Tiles without a river's mouth no longer look at the shore by themselves. Whoever needs the shore asks `ShoreOf(tile)`, never the `seas` list**: jetties vanished from every harbour town until this was mended (found by `-hudShot <folder> -harbourOnly`).
- The mini-map is repainted in parts (`MiniMapPaint.cs`). Rivals' towns there are shown only as seen or remembered (`TownKnownOf`).

## 3. The ruler's stress and breakdowns are gone (rule)

ChatGPT and Claude agreed: the player is the ruler, a random personality took choices out of their hands, and stress punished twice what hunger, debt and disorder punish already. Gone: the player's own ruler and traits, stress, breakdowns (for rivals too), the Court's ruler panel, and the diplomacy penalty for a strained ruler. Rival leaders keep their personalities. The Court holds the six directives. Fields stay in the save so older games load; an older game's own ruler is removed on loading. **Do not bring it back unasked.** To see the old code: `git show 9d5e806:Unity/Assets/Scripts/LivingWorld.cs`.

Ten automated games of 160 turns, before and after: rivals about the same (technologies 15.7 and 15.5, towns 6.6 and 6.1, gold a turn 23.9 and 25.2). The games differ in their dice, so small gaps mean little.

## ChatGPT's review

Six faults found, all mended: finished pictures nobody asked for held places in the queue; frames still in use could be left behind; an exchange of maps did not refresh trade lines or the mini-map; the land's skin was read across threads; rivals' unseen towns could show on trade lines. Not taken: hiding whether a rival knows Sailing; leaving "Stoic" out of new leaders.
