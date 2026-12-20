**Verdict — hold the commit.** I found three gameplay defects worth fixing first.

### 1. High — Sleeping passengers can still move without Offload

`Naval.cs:119–123`, `World.cs:696–703,735`, `Workers.cs:9`

Board a worker with an existing movement order, or select a sleeping passenger and issue another order. Sleep excludes it from the idle list, but neither movement nor standing-order execution checks it. A passenger can therefore leave the ship without Offload.

**Smallest fix:** Reject movement and suspend standing orders for `u.owner==0 && AsleepAboard(u)`. Clear incompatible player orders on boarding. Keep the owner check so rival ferries and invasions retain their existing behaviour.

### 2. High — Connect survives replacement orders

`World.cs:531,633,782`, `HudTheme.cs:406,439`, `ConnectTowns.cs:62`

Give a worker Connect, then manually order a farm or move it elsewhere. `CancelOrder` leaves `connectOrder` set. Once the replacement job or journey finishes, Connect resumes unexpectedly. An outstanding `roadOrder` can also resume.

**Smallest fix:** Clear Connect and its subordinate road state when accepting a replacement player command. Preserve them explicitly for internal Connect movement and construction. Avoid blindly changing `CancelOrder`, since internal jobs use it too.

### 3. High — Connect can split worker teams

`ConnectTowns.cs:57,67`, `World.cs:776`, `FoundationUI.cs:21`, `EmpireSystems.cs:203`

Group two workers without forming a stack and order Connect from several tiles away. Only the initiating worker receives `Order`. Once it moves, `WorkerTeam(u)` excludes the worker left behind. The second worker subsequently plans independently and can choose a different gap.

**Smallest fix:** Snapshot the team before movement and issue travel to every member, following `OrderTeam`’s approach. Process one coordinated Connect decision per team. Account for stack members already moved by the leader.

### 4. Medium — Connect can retry an obstructed road forever

`Workers.cs:25–28`, `ConnectTowns.cs:62`, `EmpireSystems.cs:203`

An enemy occupies the next plotted road tile after construction starts. `Move` fails, `RoadStep` returns with `roadOrder` still set, and `ConnectStep` refuses to reconsider the route. The worker remains non-idle indefinitely.

**Smallest fix:** On a genuine movement failure with sufficient movement remaining, invalidate the plotted route and replan. Stop with a notice after repeated failures.

### 5. Medium — Gateway cache survives relevant same-turn changes

`RealmGatesUI.cs:34–38,70–76,99`, `InterfaceV4.cs:51`

Open gateways, return to the map, move the proposed investigator or guard, then reopen gateways during the same turn. Unit count, gold and discovery count can remain identical while eligibility and displayed names change.

**Smallest fix:** Invalidate on entering Atlas and whenever relevant orders change. The gateway buttons’ existing invalidation looks correct.

### 6. Medium — Connect eligibility can cause recurring frame stalls

`HudTheme.cs:423`, `ConnectTowns.cs:20–27,44–53`

Leave the worker panel open in a large empire with several disconnected towns. Every second, eligibility runs two course searches per candidate through `ConnectWork` and `ConnectRun`, plus reachability searches. The one-second throttle limits frequency but leaves the expensive frame.

**Smallest fix:** Compute each course once per candidate and derive both work and runs from it. Cache eligibility until relevant world or worker state changes.

### 7. Low — Notice cache can cross saves

`HudTheme.cs:78–83`, `NoticePlaces.cs:14`

Load another save with the same turn, status and log epoch. Cached text and destinations can belong to the previous world.

**Smallest fix:** Include world identity in the cache key.

### Looks correct

- `NoticePlaces.cs:15–21,29` handles missing `logAt`, parallel trimming and movement-context restoration correctly.
- `World.cs:12` uses safe inactive defaults for the new unit flags. `connectCity` is harmless while Connect is inactive.
- `HillRelief.cs:146–165` uses invocation-local scratch arrays and guarded indexing. No new shared-write race apparent.
- `FarmFieldsMap.cs:46,53` and `IsoRenderer.cs:42–45` retain mipmaps and scale compensation. Far-zoom appearance still needs visual verification.
- The place wording and town-width changes look sound.

**Verification limits:** Read-only static review. I did not run Unity, deserialize historical saves, exercise rival invasions, measure frame times or inspect rendered output. I found no definite new array-bounds crash. No files changed.