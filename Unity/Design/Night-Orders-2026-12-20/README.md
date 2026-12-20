# The owner's eight orders of 20 December 2026, night

Given with seven screenshots before the owner went to bed ("i trust your decisions"). Worked with ChatGPT throughout: its advice on the art (`chatgpt-art-advice.md`), on the rules and screens (`chatgpt-gameplay-advice.md`), and its review of the finished code (`chatgpt-code-review.md`). No SpriteCook art was needed: ChatGPT and Claude both judged that code could do all three art points.

## 1. Farms in the map's own style
"the style of the farms is still not the same, compare the textures, the lines to the trees"
The fields were brighter and purer than anything else on the map, shaded smoothly, with fine lines, and painted at the screen's pixels. Now (`FarmFields.cs`): the palette is measured from the painted trees and ground (the trees' near-black teal line, their leaf greens, olive and ochre crops); every colour is one of four tones of a short ramp and light is shown by dithering in the next tone, never by blending; hedges are a little thicker with the dark line round them, heavier on the shadow side; and the picture is painted once at the art's own two pixels to a design pixel and scaled like every other picture. `farms-capital.jpg`, `farms-zoomed-out.jpg`, `fields-enlarged.png`.

## 2. Roads and improvements on hills
The road was laid on the hill's ground and drawn as deep as the slope facing you, so a path became a grey smear. Where a road crosses such a slope it is now only as deep as it is wide (`HillRelief.cs`, `RoadAcross`). Mines, forts and camps were already upright at their own shape (earlier the same day); the test picture `roads-on-hills.jpg` shows both.

## 3. The Realms screen was slow
Measured on the owner's save: working out the Landmarks and gateways page took 435 ms, and it was done on every mouse movement and repaint. The page is now worked out once and kept until something changes (`RealmGatesUI.cs`), and working it out takes 12 ms (the searches for a scout and a guard now try the nearest unit first). The world list beside the globe scanned the whole map on every event; it is kept for two seconds (`RealmsUI.cs`).

## 4. Leaders do not count tiles; Connect for workers
A place is "the land a short way west of Kesh-e-Nur" (just / a short way / some way / far to the), and a painted area is "the country around ...". The exact terms under a leader's words still count tiles, because that is the contract (ChatGPT's advice, taken).
Connect (`ConnectTowns.cs`): on the worker's bar and in All orders. The worker joins the cut-off towns to the capital one after another: the nearest first, by the trade rules themselves, laying road only on the gaps between roads, towns and (with Sailing) your rivers. Several workers spread over different towns. Any other order ends it; the button says why when it cannot work. On the owner's save three workers joined Shamsira in 10 turns and went on to Sunhold, Golrida and Anarbad.

## 5. Towns fit their tile
A large walled town was drawn 1.5 tiles wide, 1.83 when zoomed out. Now 0.60 to 0.92 of a tile by size and walls, the same at every zoom (`LookSample.cs`). `town-within-its-tile.jpg`.

## 6. Passengers sleep
A land unit aboard a ship is asleep: never counted idle, never shown as waiting for orders, and it takes no step of its own. The ship's new Offload order wakes its passengers and puts the first in your hand to send ashore; they sleep again if the ship sails on (`Naval.cs`). The rivals' ferries are untouched.

## 7. Notes take you there
Each notice remembers its tile (`NoticePlaces.cs`): the unit it is about, the tile stepped onto when it was written, or your town named in it. Selecting a note centres the map there (changing world if need be) and rings the tile for two seconds. A note about nothing on the map, and notes from older saves, open the Chronicle as before.

## ChatGPT's advice: taken and not
Taken: fix the art in code; the palette ramps, dithering and fixed pixel density; the road stretch diagnosis; smaller towns with no zoom boost; the two caches for Realms; natural distance words, tiles kept in the terms; Connect by the trade rules with its own saved flag; passengers excluded from idle and an Offload order; places stored beside the log. From its code review: a sleeping passenger can no longer be moved by hand, a job given by hand ends Connect, a team walks together, a blocked road is thought out again after three turns, the gateway page is refreshed on opening, one search per town.
Not taken: its smaller town sizes (0.52 to 0.84; 0.60 to 0.92 was used, so a size-1 town is not lost under a unit); re-routing hill roads round the summit and a separately drawn road ribbon (the stretch is removed in the existing painter instead); shrinking hill improvements again; a carrier id saved on each passenger and a landing-tile picker (the ship under a unit is the carrier; the woken unit is simply moved); "never read a town's name out of a notice" (used as the last resort, whole words only, your own towns only).

## Checked
In the built game: `-ruleChecks` (forces, garrisons, gateway sites, statecraft, hill relief, farm fields, and `NightChecks` for these orders): all pass. `-hudShot -lookOnly`: 26 probes pass, no errors. `-nightProbe` on the owner's turn-120 save: `owner-save-turn-120-probe.txt`.
Not checked: Unity's own test run, a hand-played game, the Offload and note clicks by hand (their rules are checked; the clicks are not), rival ferries over a long game.

## Seen and left
Rudhaven cannot be joined by road: its land does not meet the capital's, and only roads on your own land carry trade (the rule of 18 December). It needs a sea lane (Sailing and a coast) or more border.
