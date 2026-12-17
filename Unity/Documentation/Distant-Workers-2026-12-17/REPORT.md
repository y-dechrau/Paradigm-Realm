# Why rival workers build so few farms (17 December 2026)

Owner order: "Yes, look into it". Measurement only: the game itself is unchanged. The owner decides about the remedy.

Cause: a rival worker sent to a tile does not begin its job when it gets there. It waits for its next turn to look for work (up to twelve
turns in the other worlds, three for home rivals) and then chooses afresh, often another tile. Over turns 130 to 150 of the owner's save
distant workers spent 50% of their turns standing where they were sent and about 5% at work; home rivals' workers 29% and about 5%.
Land is not short (2,532 tiles open to a farm) and every people has the technology.

Trial (`begin-on-arrival.patch`, not in the game): the job begins on arrival unless an enemy is close or a road cannot be paid for.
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
Before it goes in: a stale order could begin a job on the wrong tile (ChatGPT's review): `CancelOrder` keeps `autoJob` and the destination.

Repeat: `WorldsProbe -probeGame <save> -probeTurns 100 -probeShut 1` (the "workers" and "land" lines).
