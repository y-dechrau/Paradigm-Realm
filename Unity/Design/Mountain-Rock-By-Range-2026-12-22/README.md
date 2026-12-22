# One rock for a mountain range

Owner report, 22 December 2026, with a screenshot of a red desert mountain beside a grey one in green country: "mountain aesthetic must match ... the red mountain is clearly more suited to a desert or arid biome". Look only: no rule or save change. Code in `LookSample.cs`.

## The cause

Each mountain chose its rock alone, and **one** dry tile (desert, steppe, badlands) among its six neighbours was enough to make it red desert rock. So where green country met a little dry land, one peak of a range turned red and the next stayed grey. Hills had the same fault with sandstone.

## What is built

- **A range has one rock.** Mountains joined together (up to 30 peaks) are judged as one, by all the land the player knows round the range (`LookRangeClimate`). Water, other mountains and land not yet seen are not counted.
- **Red rock only in dry country**: more than half of that land must be dry.
- **Snow-grey** where cold land is at least a third of it and no less than the dry. Otherwise the temperate rock, grey or grey with pines by region as before.
- A range ringed only by water or unknown land asks one ring further out. A range of more than 30 peaks is judged peak by peak over the land within two tiles, so a very long range can pass from one rock to another along its length.
- **Hills**: sandstone only where at least half the land beside the hill is dry (`LookClimate`).
- The Ashen Waste and the Infernal Depths stay dry throughout, as before.
- It reads only what the player knows (`IsoKnownTerrain`), so a range can change rock as the land round it is discovered.

## ChatGPT's part

Read-only review (`CHATGPT-ADVICE.txt`). **Taken**: a hill in green country could still turn to sandstone from dry land two tiles away (the further ring is now asked only when no land at all lies beside the hill); the remembered answers are now also dropped whenever the map's pictures are cleared. **Not taken**: ranges crossing between worlds (worlds do not join on the map); long ranges splitting (accepted, see above).

## Checks

`-hudShot <folder> -peakOnly`: 5 probes pass (green country with one desert tile: no red peak; desert country: all red; half and half: one rock; cold: snow-grey; hill beside one desert tile stays green). Screens in `screens/` (dark because the test range lies outside the town's sight). 15 rule-check sets pass. Screenshots in the built game, not Unity playtesting; not hand-played; frame cost not profiled.
