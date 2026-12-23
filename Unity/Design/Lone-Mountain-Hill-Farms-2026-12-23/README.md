# A lone mountain among green hills, and farms on hills (23 Dec 2026, late)

Owner: "a small snow topped mountain surrounded by green lush hills doesnt make any sense. also look at the base of the
mountain and see how it doesnt blend with the hills or tiles", and "farmland on hills should not stretch, they should maintain
the same aesthetic as farmland on flatter ground". Drawing only.

- **No snow on a lesser mountain in country that is not cold** (`LookPeakPlan`): a mountain with at most one mountain neighbour
  takes the bare grey rock with pines (`mountpine-`) unless its range's climate is cold or it is in the Stonehold Deeps.
- **A mountain's foot thins out into the ground** (`MountainFoot.cs` `SoftFoot`, a copy of each mountain picture made once), a
  lesser mountain always has rocks at both ends of its foot, and **hills no longer count a mountain standing alone as high
  ground** (`HillReliefMap.cs`), so they slope down to it and do not end in a cut face round its tile.
- **A farmed hill carries the level land's own fields** (`HillRelief.Site.field`, filled in `ReliefOf` from `FarmFields.Paint`
  as if the hill were level): hedges, plots and trees as on flat ground, lit by the slope, left off bare rock. The contour
  ledges are gone.

ChatGPT reviewed (`CHATGPT-REVIEW.txt`). Taken: neighbours' farms under the mist are read from what the player remembers.
Not taken: fields are still sampled on the ground before it is lifted, so a steep face spreads them a little; a level farm
beside a farmed hill still stops its fields at the hill; the field picture stays cached with the hill's survey; the softened
mountain pictures are not destroyed on teardown.

`CHATGPT-ON-CONFORMING.txt` is its answer to the owner's wider question (objects pasted onto flat land); nothing of it is built.

Checked: csc build; `-hudShot -peakOnly` (6 probes, one new: a lone mountain in green country has no snow), `-hillOnly` (10),
`-lookOnly` (17); picture in this folder. `-ruleChecks` not re-run. Not hand-played.
