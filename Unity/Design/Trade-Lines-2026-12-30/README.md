# Trade routes on the mini-map as smooth lines (30 December 2026)

Owner, with a picture of the mini-map's "Trade routes" view: "the trade routes be smoother lines not pixel like icons". Every road and river tile of a network was painted whole in gold. Drawing only; no rule or save change.

- `TradeWays.cs`: `World.FindTradeWays` finds the lines, `RealmGame.BuildTradeLines` smooths them, `PaintTradeLines` paints them into the mini-map's picture with soft edges, about as wide on screen at every zoom.
- **Gold**: from each joined town the shortest way to its capital over the network's own roads and rivers; routes that share a stretch are one line. **Thin brown**: every other known road (spurs, second roads between the same towns, ancient highways). River tiles that lead to no town are no longer coloured.
- Towns joined only by sea have no line, as before.
- **Rivals' ways are worked out from the known tiles alone**, never from their real network, which would tell of cuts and roads out of sight.
- The dotted lines of commercial pacts are round dots and go the short way round a round world.
- ChatGPT reviewed the code (`CHATGPT-REVIEW.txt`); all six points were taken, the fifth in part: finding and painting are separate steps and lines outside the picture are skipped, but painting itself is one step, since it takes a few milliseconds.
- Checks: "trade lines" in `-ruleChecks`; pictures `-hudShot <folder> -blurOnly -blurSave <save> -blurTrade`. Not hand-played.
