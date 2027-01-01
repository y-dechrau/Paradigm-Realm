# Rivals look for land overseas and settle it (1 January 2027)

Owner's order: "All far lands: rivals learn to scout and settle any land overseas; makes them stronger everywhere."

## What kept them at home

1. `NavalUnitAI` sent a rival's exploring Boat with `AutoExplore`, which refuses every unit but the player's: **no rival's Boat ever left its harbour.**
2. A Boat must stay beside land, and no Galley was ever sent to look across open water.
3. A Settler with nowhere to go waited where it stood, often inland, where no ship could fetch it; the ferry looked for a coast within 15 tiles only.
4. Nobody trained a Settler *for* land across the sea.

## What they do now (`RivalSeas.cs`; numbers in `RivalSeaRules`)

- **Look:** Boats follow the shores; a Galley with nothing else to do crosses the open sea (`SeaScout`, the player's own automatic exploring). A port town in funds builds one Galley for it while over a twelfth of the world is unseen. With nothing left to find a ship rests 12 turns.
- **Choose:** `FarSite`: the best coast they have seen on another landmass than their capital's, by the land's yields, fresh water, resources and the length of the voyage (at most 90 tiles of known sea).
- **Towns:** once their towns at home are as many as their level wants, up to 1, 1, 2, 2, 3, 3, 4, 4 more overseas by level, one Settler at a time; 30 gold in hand (60 at war) and an income of 2. A war far off does not stop them, enemies near a town do.
- **Go:** the Settler walks to a linked port, boards, sails, lands on the chosen tile and founds. If the coast is gone by then the ship brings it home.
- **Fallen peoples:** a Settler at sea whose homeland has fallen takes the nearest shore; ships alone no longer keep a people in the game (`LastShips`).

Same rules, prices, movement and sight as the player's. **A rival does not know of a town or border it has not seen** (`FarReason`, `farTowns`): a new check of a place for a rival must go through `FarReason`, not `SiteReason(...,false)`, which reads what stands there now. Only the home world's peoples. Nothing is saved; after loading they plan anew. The Hushed Land is one far land among others, from Chemistry on.

## Measured

Nine computer-played games of 200 turns, the same starts with the old rivals (`-oldSeas`) and the new; all rivals of all nine games together (33 old, 32 new):

| | turn 140 old | turn 140 new | turn 200 old | turn 200 new |
|---|---|---|---|---|
| towns | 247 | 249 | 331 | 334 |
| of them overseas | 0 | 6 | 2 | 29 |
| towns founded since the start | 208 | 210 | 266 | 280 |
| size of all towns | 2136 | 2512 | 4094 | 4096 |
| trade | 3029 | 3516 | 5155 | 5534 |
| technologies | 498 | 463 | 725 | 713 |
| soldiers | 649 | 617 | 880 | 908 |

So their overseas towns are new, their middle game is larger, and by turn 200 they are about as large as before: **the far lands fill up; no rival runs away.** One game in nine saw no overseas town. Single games differ widely (wars), so read only the sums.

- **What held them back longest was the port.** It needs Engineering, learned about turn 145 in the middle; a coastal people that sails now wants it before other things (`SeaPortLonged`), and has it about turn 120. The larger middle game comes with that too (Engineering also opens desert farms and bridges); it costs them some smaller technologies.
- **Turn time** (six games at once, to turn 175): 239 ms on average before, 256 ms after.
- These games were played before the six small corrections of ChatGPT's second review, which touch only ships that are shut in and peoples that lost their ports.

ChatGPT advised on the plan (`CHATGPT-plan.txt`) and reviewed the code twice (`CHATGPT-code-review.txt`, `-2.txt`): all eight and all six points taken. Checks: `-ruleChecks <folder> -only overseas`. Not built: soldiers sent along with a Settler. Not hand-played.
