# How long is a late turn with every gateway open? (17 December 2026)

Step 1 of `Design/WORLDS-ONE-AT-A-TIME-2026-12-16.md`. The first fix below was made the same day; everything above it is the state before.

**Set-up.** Large globe, 100,872 tiles, 4 home civilisations, 70 peoples in seven other worlds (the owner's own set-up), one seed
(4242), an automated player that reached only 4 cities. Intel Core 7 240H, 16 GB. The owner's own game was open during the runs,
so times may be slightly high. Not hand-played.

## On screen, in the real build (average of five End Turns at 1920 x 1080)

| Game | Rules | On screen |
|---|---|---|
| Owner's autosave, turn 50, all gateways shut | 0.64 s | 0.90 s |
| Test game, turn 200, 3 of 7 gateways open | 1.78 s | 2.56 s |
| The same game with every gateway opened | 3.96 s | 5.90 s |

## What the gateways cost (turn 200, ten turns each, no drawing, every run loaded afresh from the same save)

| State | End Turn |
|---|---|
| 3 of 7 open, four worlds asleep | 1.84 s |
| 3 of 7 open, no world asleep | 2.03 s |
| All open, every people met | 3.86 s |
| All open, nobody met yet | 5.21 s |

A second run, from the same save with every people met: **six gateways open 1.85 s, all seven open 3.72 s.** So the last gateway
alone doubles the turn; waking the other worlds costs about 0.2 s.

**Why.** `World.gatesLocked` is one switch for the whole game, true while any gateway is sealed. While it is on, peoples of the other
worlds rest their planning (`SealedRest`), their units and Workers, and some of their sight, and peoples of different worlds do not
look for each other (`SealedApart`). When the last gateway opens, all of that stops at once. Largest rises: rival diplomacy 0.13 to
0.95 s (every pair of 74 peoples looks for the other), Workers 0.10 to 0.40 s. With nobody met, sight and first contact add
about 0.6 s more. The busier peoples also ended with about 100 fewer units, so a little of the gap is a different game, not the switch.
## Other findings

- About a third of the wait on screen is drawing between slices of the turn, not rules (5.9 s against 4.0 s).
- Memory is not a problem: about 125 MB of game data either way.
- Saving the game (0.45 s, every 10 turns on this size) already writes on another thread.

## Suggested next step (not built)

1. **Make the search for new contacts between peoples cheaper without changing any rule** (`DiplomacyAISteps`, `VisibleTo`): the
   largest single rise, and the safest to change, since the results can be compared exactly.
2. **Then keep the resting pace for Workers and planning** of peoples the player has nothing to do with after the last gateway opens.
   This changes how those peoples play, so it needs a comparison of outcomes. `gatesLocked` also decides rules (who may go to war,
   research catch-up, who may win): speed and rules must be separated, not switched together, and what the player is looking at must
   never change how a world plays.
3. **Then the drawing between slices.** Separate processor cores come last: by this measurement about 1.2 s against 1.8 s at best,
   and much the hardest to make safe.

No target time is given: none of this has been tried. ChatGPT (read-only) reviewed the first draft. Taken: the six-against-seven run,
keeping rules apart from speed, the contact search first, and dropping an unproven 2.0 s estimate.
## First fix, built the same day (owner: "Yes, fix it")

The search for new contacts between peoples asked every unit in the game, for each place looked at, whether it belonged to the
onlooker. It now asks only the onlooker's own units and cities (`SeesWith` in `DiplomacyDeals.cs`; the rule is `VisibleTo`'s, and the two
must be kept in step). No rule changed: the whole saved state's fingerprint after each of 12 turns, in three states of two games,
is the same before and after (72 of 72; `-probeSame <save>`).

| Every gateway open, turn 200 | Before | After |
|---|---|---|
| Rules only, every people met | 3.97 s | 2.77 s |
| Rules only, nobody met | 5.42 s | 4.09 s |
| On screen in the real build (average of five) | 5.90 s | 4.52 s |

The owner's autosave (turn 50, gateways shut) hardly changes: 0.90 to 0.86 s on screen. Steps 2 and 3 above are not built.
Repeat: `-executeMethod ParadigmRealm.WorldsProbe.Run -probeOut <folder>` (add `-probeLate <save>` for the second table, `-probeState 4` for the six-against-seven run), and
`ParadigmRealm.exe -turnProbe <save> <folder> -probeRuns 5` for the first.
