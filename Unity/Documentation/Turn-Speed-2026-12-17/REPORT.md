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

The owner's autosave (turn 50, gateways shut) hardly changes: 0.90 to 0.86 s on screen. Step 2 follows; step 3 is not built.
## Slower pace for distant peoples, built the same day (owner: "Yes, next step", then "Yes, put it in" after seeing the cost)

`QuietPeoples.cs`. Once every gateway is open, a people of another world is *quiet* while it is at war with nobody, owes nobody soldiers
(an active request), has nobody outside its own world, and no home civilisation has a unit, city or colony in its world. A quiet people
plans four turns in thirteen; its idle troops look round one of those times in four; its whole view is refreshed when it plans. Its
economy, research and works in hand run every turn. Thirteen shares no factor with the counts of 3, 4 and 5 that units and caravans go
by, so each gets its turn. Nothing depends on the camera, and no rule that reads `gatesLocked` was changed.

On screen, turn 200, every gateway open: 4.52 to 3.72 s (average of five). With a gateway still sealed the game is unchanged (12 turns
identical by fingerprint).

Two games played 100 turns on with every gateway open and every people met, slower pace against full pace:

| Distant peoples | Owner's save, turn 150 | Late game, turn 300 |
|---|---|---|
| Technologies, average | 11.7 against 12.7 | 28.7 against 30.6 |
| Total city size | 1,754 against 1,859 | 4,192 against 4,571 |
| Farms and mines | 449 against 606 | 765 against 764 |
| Cities | 276 against 277 | 319 against 320 |
| Soldiers | 483 against 490 | 848 against 850 |
| End Turn over the 100 turns, no drawing | 1.16 against 1.57 s | 2.69 against 3.14 s |

Tried and left out: workers looking one time in four (farms fell to 191 against 606), and towns with nothing to build choosing at once
(technology no better, most of the time saved lost). One pair of games each, with an automated player; not hand-played.

**Found, changed in step 4:** while a gateway is sealed, peoples plan when (turn+owner)%3 is 0 and after turn 80 their workers look for work
only when (turn+id)%3 is 0, so about two workers in three never look.

## Step 3: less redrawing (17 December 2026)

The whole map and interface were drawn afresh about 48 times in a late turn. Now one picture of the screen, taken a tenth of a second
into the turn, stands in for it until the turn ends; only the progress bar is drawn live. The rules run the same steps in the same order.

Average of five turns, same build, with the screen's refresh lock on as in play:

| | Full redraw | Still picture | Of which rules |
|---|---|---|---|
| Turn 200, every gateway open | 3.57 s | 2.63 s | 2.40 s |
| Owner's save, turn 50 | 0.88 s | 0.73 s | 0.61 s |

The picture was compared with the screen it was taken from: no pixel differs outside the progress bar. A pan in mid-turn moved the map at
once. The autosave wait (turn 60 of the owner's save, 1.19 s in all) also shows the picture. What is left is nearly all rules.

Cost: the map stands still while a turn runs. Movement is played when it ends; the move log's limits (4,000 steps, 12 a unit) are as before.
## Step 4: idle workers of the other worlds (17 December 2026)

A repair of behaviour, not of speed: every distant worker now looks for work once in twelve turns while a gateway is sealed. One pair of
games each, gateways kept as they were in the save, with an automated player:

| Distant peoples, before and after | Owner's save, turn 150 | Late game, turn 260 |
|---|---|---|
| Farms and mines | 42, now 82 | 138, now 176 |
| Roads | 666, now 882 | 971, now 1,013 |
| Technologies, average | 10.7, now 10.5 | 23.0, now 23.0 |
| Total city size | 1,913, now 1,915 | 3,546, now 3,554 |
| Their share of End Turn, last 20 turns | 436, now 487 ms | 805, now 860 ms |

Farms stay few for the number of cities. That has another cause, not looked into.
Repeat: `-executeMethod ParadigmRealm.WorldsProbe.Run -probeOut <folder>` (add `-probeLate <save>` for the second table, `-probeState 4` for the six-against-seven run), and
`ParadigmRealm.exe -turnProbe <save> <folder> -probeRuns 5` for the first.
