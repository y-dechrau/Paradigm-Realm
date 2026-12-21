**Pre-commit verdict — fix the first three findings before committing.**

1. **High — Rival unit production can stall indefinitely.** `World.cs:813,846`, `EmpireSystems.cs:204`. A rival starts a Caravan legally, then its only connecting road is pillaged. Production stops because `BuildReason` fails, but `c.build` remains occupied and the AI only selects replacements when `c.build<0`. Clear a blocked Caravan project for AI cities before production selection, preserving the deliberate waiting behaviour for human cities.

2. **High — Off-road caravans can board ships.** `CaravanRoads.cs:19`, `Naval.cs:37–41`. An older save contains a caravan on open coastal land beside a friendly transport. The off-road exception accepts the water destination, then normal boarding succeeds. The caravan can subsequently be stranded aboard because disembarking onto ordinary land fails. Reject water destinations explicitly for caravans and provide a recovery exception for existing passengers stepping ashore.

3. **High — AI can permanently overlook a reachable destination.** `EmpireSystems.cs:41`. The three nearest eligible towns are across water or disconnected, while the fourth has a continuous road. Every retry examines the same three and the caravan remains idle indefinitely. Remove `Take(3)` or rotate the candidate window between retries.

4. **Medium — Quick world button introduces repeated map searches.** `CardTown.cs:26–29`, `RealmsUI.cs:94`, `Realms.cs:54`, `RealmGame.cs:77`. Before discovering another world, every home-map GUI pass can scan every undiscovered realm’s tiles. Large maps pay this cost even though no button appears. Cache the discovery result by world and turn, with invalidation on discovery.

5. **Medium — Old-save compatibility needs an explicit migration.** `World.cs:12,868`, `SaveCompaction.cs:31`, `ConnectTowns.cs:75`. If Unity deserializes an absent `connectGoal` as zero, an existing Connect order becomes a single-road order targeting tile zero. Explicitly initialize legacy units to `-1` during save upgrade. I could not verify the serializer’s behaviour in the installed Unity version.

6. **Low — Several cancellation paths retain the destination.** `ConnectTowns.cs:84`, `Workers.cs:15,31`, `EmpireBalance.cs:188`, `NoticePlaces.cs:29`. Failed travel, manual road orders or automation can clear `connectOrder` while retaining `connectGoal`. Reset both destination fields wherever the order is abandoned.

**What looks correct**

- Road completion, pillage, territory rebuilding, war and peace invalidate the network in the principal paths inspected (`World.cs:409,801,807`, `Diplomacy.cs:282,293`). I found no confirmed stale Caravan memo there.
- `ConnectCourse` preserves the original capital-network and Sailing behaviour (`ConnectTowns.cs:20–33`).
- Town-card connectivity and worker road searches are throttled (`CardTown.cs:19–23`).
- Classic-view controls are removed consistently.

**Verification limits:** Static review only. No files changed, builds, rule checks, Unity playtesting or save/load testing performed. The pillage test explicitly resets networks (`RoadsChecks.cs:44`), so it cannot detect missing production invalidation itself.