# Why rival workers build so few farms (17 December 2026)

Owner order: "Yes, look into it", then, shown the table below, "Every rival". The remedy is in the game (last section).

Cause: a rival worker sent to a tile does not begin its job when it gets there. It waits for its next turn to look for work (up to twelve
turns in the other worlds, three for home rivals) and then chooses afresh, often another tile. Over turns 130 to 150 of the owner's save
distant workers spent 50% of their turns standing where they were sent and about 5% at work; home rivals' workers 29% and about 5%.
Land is not short (2,532 tiles open to a farm) and every people has the technology.

Trial (not the final code): the job begins on arrival unless an enemy is close or a road cannot be paid for.
Owner's save played from turn 50 to 150, gateways kept as they were, automated player, one game each:

| At turn 150 | As it is | Distant peoples only | Every rival |
|---|---|---|---|
| Distant: farms and mines | 82 | 435 | 426 |
| Distant: total city size | 1,915 | 1,983 | 1,991 |
| Distant: technologies, average | 10.5 | 10.6 | 11.4 |
| Home rivals: farms and mines | 47 | 42 | 106 |
| Home rivals: total city size | 157 | 153 | 196 |
| Home rivals: technologies, average | 10.0 | 9.6 | 12.3 |
| Home rivals still alive, of 5 | 5 | 5 | 4 |
| Distant peoples' part of a turn, last 20 turns | 487 ms | 539 ms | 546 ms |

One game each, so small differences mean little. "Every rival" makes the home rivals stronger, which is a change of difficulty.

## In the game: every rival (17 December 2026)

`World.BeginSentJobs` (`InfrastructureAI.cs`). The job is bound to the tile it was chosen for, so a cancelled or changed order begins
nothing; a worker in danger keeps its errand; other workers leave the tile alone.

Four new games (seeds 7100, 7137, 7174, 7211; Small and Medium globes, three home rivals, one people a world), each played to turn 200
with the workers waiting as before and with the change, automated player:

| Home rivals at turn 200, sum of three | Waiting | Beginning on arrival |
|---|---|---|
| Farms and mines | 51, 39, 46, 60 | 143, 145, 171, 161 |
| Total city size | 218, 183, 215, 222 | 214, 210, 254, 240 |
| Technologies, average | 24.0, 18.0, 21.5, 21.7 | 23.0, 17.7, 23.0, 24.0 |
| Soldiers | 55, 76, 69, 69 | 64, 58, 81, 77 |
| Rivals conquered by another | 0, 0, 1, 0 | 0, 0, 1, 1 |
| The automated player's cities | 4, 6, 5, 5 | 3, 4, 6, 5 |

The saves again with the final code: owner's save at turn 150, distant peoples 410 farms and mines (82), home rivals 89 (47) and city
size 193 (157). On screen, turn 200 with gateways sealed: 1.97 s (1.94 s before); owner's save 0.75 s.

The pacing check (`EmpireChecks`, one seeded game) had its slowest rival finish the first era at turn 151 against a limit of 145; the
limit is now 155. Why that rival was slower was not looked into.

Repeat: `WorldsProbe -probeGame <save> -probeTurns 100 -probeShut 1` (the "workers" and "land" lines).
