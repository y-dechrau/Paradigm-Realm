# Learned from others

Owner order, 21 December 2026: "Learned from others", chosen from stage five of `../README.md` (section 5, row D). Rules only: no new soldier, no picture, no save version change (five new lists on `Nation` load empty). With national forces only, for every people. Code in `ForeignArms.cs`.

## The rule

A people may learn another race's soldier and raise its own copy. What can be learned: each race's formations, not its elites or healers.

| Race | Can be learned |
|---|---|
| Elves | Greenwood Bow, Stag Rider |
| Orcs | Warband, Wolf Rider, Arena Champion |
| Dwarves | Hearthguard, Sapper, War Wagon, Forge Bombard |

Three ways:

1. **Fighting it.** Every real exchange, attacking or defending, with that soldier in the hands of a people of its own race counts 1. At 5 it is learned (`StudyFight`, called beside the two real `Exchange` calls in `World.cs`; previews do not count).
2. **Taking a town.** A town of that race that has a Barracks, or was its capital, teaches one soldier of that race: the first not yet known. A town teaches a people once (`StudyCapture`, `Nation.armsTowns`).
3. **A defensive pact.** While the pact stands with a people of that race, one soldier is learned every 10 turns, in order (`ForeignArmsTurn`). Two allies of one race are no faster. The count for a race starts again if the pact ends.

A learned soldier:

- is raised like any other: its technology, service, arms, resources, and what its town must have. A learned Wolf Rider still needs a Kennel, so a people that has learned it may build one; a Stag Rider still needs a Deer pasture; a Greenwood Bow still needs a wooded town.
- has **1 attack less** than in its makers' hands (`IsCopy`, in `RaceStrength`). Defence and its special rule are unchanged.
- does not arrive a Veteran as the elves' own do.
- teaches nobody: only the makers' own soldiers can be studied.

The kingdoms have no soldier of their own, so nothing is learned from them. Rivals learn by the same rules and may raise copies through their usual choice by role. A rival that has learned the Wolf Rider builds one Kennel for it, as the orcs do (`WantsKennel`; owner, 21 Dec, "Teach the rivals").

## What the player sees

- A note at the first fight ("Your captains study the orcs' Warband: 1 of 5 fights"), and one when a soldier is learned.
- The refusal on a race's soldier now ends with how it could be learned and the fights so far.
- Military > Forces, on the service line: "Foreign arms: learned Greenwood Bow · Warband 3/5 fights · instructors of the orcs in 4 turns" (`ForeignArmsLine`; more than three learned are given as a number, so the line is never cut).
- The raise card of a learned soldier shows its lower attack with "(learned)".
- Research cards list a learned soldier under its technology (`World.ViewerLearned`).

## Decisions taken (first guesses, for the owner)

- 5 fights, 10 turns, 1 attack less.
- The proposal's row D speaks of "an allied military mission" as a diplomatic clause. No new clause was built: the existing defensive pact brings the instructors by itself.
- Learning opens no refit line: a Spearman does not refit into a learned Hearthguard.

## ChatGPT's part (`CHATGPT-ADVICE.txt`)

**Taken**: a copy must not arrive a Veteran through the elves' rule (`Forces.cs`); the Kennel was barred to non-orcs in two places (`BuildReason`, `TechAllows`); research cards hid foreign soldiers; count beside the real exchanges only, never inside `Exchange` (previews call it); a town must not teach again on recapture; one count per race however many allies.

**Not taken**: rivals' `MilitaryValue` does not know of the 1 attack less, so a rival may slightly overvalue a copy; only the leading attacker of a stack is studied, not every type in it.

## Checks

- `ForeignArmsChecks` (`-ruleChecks`): what can be learned, the five fights, an attack made through the game's own `Move`, copies teach nobody, the capture rule and its once-per-town guard, the pact and its countdown, the Kennel, the weaker copy, save round trip, an older save. 14 rule-check sets pass.
- `-hudShot <folder> -forcesOnly`: 47 probes pass, no exceptions; saves `arms-top.bmp` and `arms-1..3.bmp` (`screens/arms-top.png`).
- Rule checks and screenshots in the built game, not Unity playtesting. Not hand-played. No whole games were run, so how often rivals learn anything is unmeasured.
