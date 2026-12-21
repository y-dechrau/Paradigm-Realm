# The owner's orders of 21 December 2026: the town card, classic view, caravans, worlds, roads into towns

Worked with ChatGPT: its design advice is in `chatgpt-design-advice.md`, its review of the finished code in `chatgpt-code-review.md`.

1. **The town card shows the town.** The card at the bottom left drew an old generic castle. It now draws the picture the map draws for that town (`CardTown.cs` `DrawCardTown`). `town-card.jpg`.
2. **Classic view removed.** Its minimap button, the V key and the menu line are gone; three buttons remain beside the minimap. The drawing code is kept only for development pictures.
3. **Caravans keep to roads** (`CaravanRoads.cs`, `Naval.cs` `Passable`). A caravan steps only onto a road or a town: no open country, no water, no ships. One that an older save left off the road, or aboard a ship, may walk on land until it reaches a road.
4. **A town builds a Caravan only if a road leads from it to another town** (`World.BuildReason` -> `CaravanReason`): one of your own, or a foreign one you are not at war with (a caravan trades from the tile beside it). One already being built waits for the road; a rival drops it and builds something else. The rivals' caravans now head for a town a road leads to.
5. **Quick world button both ways** (`RealmsUI.cs` `DrawRealmBanner`). At home, once another world is known, the same strip shows a button to the world last looked at (before that: the first where you have units or a town). It sits where "Home world" sits, so the pointer need not move.
6. **The card says how a town is joined** (`World.JoinLine`): "Joined to Zarevan by road / river / sea", "Cut off from Zarevan; road to Narenjan", and for the capital "Capital: 1 of 10 towns joined to it". The city screen already said it (18 Dec).
7. **Road into the town** (`TilePrompts.cs` `RoadKey`, `CaravanRoads.cs` `OrderTownRoad`). The Road button is no longer greyed for a worker standing in a town: it lays the road that joins that town, to the capital's roads when none leads there, otherwise to the nearest roads of another of your towns, and then stops (`Unit.connectGoal`). Also in All orders as "Lay the road into this town", with the reason when there is nothing to lay. On the owner's save a worker in Golrida laid its 6 tiles and the card then read "Joined to Zarevan by road".

## ChatGPT's advice
Taken: the card uses the map's art; roads and towns only for caravans, no ships; the rule sits in `BuildReason` so the city screen greys it and the rivals obey it; last world looked at as the button's target; roads only (no Sailing) for the road into a town, capital first. From its code review: a rival no longer waits for ever on a blocked Caravan; an off-road caravan can no longer board a ship; rivals' caravans try every town; the world lookup is done once a second; the goal is cleared wherever the order is.
Not taken: "another town at least four tiles away" (the owner said connected to another city, and a caravan can also supply a wonder nearby); a special recovery order for off-road caravans (they may simply walk to a road).

## Checked
In the built game: `-ruleChecks` eight sets pass, with `RoadsChecks` for these rules; `-hudShot -lookOnly` 30 probes pass; `-nightProbe` on the owner's save (`owner-save-probe.txt`). Not checked: Unity's test runner, a hand-played game, the rivals' caravans over a long game.

## To know
On the owner's save only Zarevan, Shamsira, Narenjan and Tavrin can build caravans today: the other seven towns have no road to another town.
