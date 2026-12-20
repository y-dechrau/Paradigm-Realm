## A. Realms screen responsiveness

**Fix this first.** There are two independent performance problems, and the new gateway tab introduces the more dangerous one.

- `InterfaceV4.cs:65,86` dispatches to the appropriate tab.
- `EmpireUI.cs:131–150` calls `DrawWorldSwitcher()` before drawing the globe.
- `RealmsUI.cs:66–76` repeatedly calls `RealmDiscovered`, which scans entire realm regions (`Realms.cs:54`), then counts gateways across the entire map. This happens on every IMGUI event.
- `RealmGatesUI.cs:31–70` rebuilds the sorted gateway list, descriptions, reports and available orders. `GateOrders.cs:20–47` repeatedly searches units and cities, including routefinding for investigators and potentially six guard positions per candidate. Names and disabled reasons perform overlapping searches.

**Recommended fix**

Cache two separate screen snapshots.

1. **World summary** — discovered realms, hidden count, known gateways and descriptions.
2. **Gateway entries** — sorted gates, knowledge, ownership, nearest town, reports, available investigators, guards, guard positions, project towns and disabled reasons. Calculate each candidate once.

Rebuild on screen entry, world replacement/load, turn change, realm discovery, exploration, gate-state change and relevant unit, ownership, diplomatic or production changes. For a modal screen, invalidating after every successful screen action plus reopening and turn changes is a practical first implementation. Revalidate orders when clicked.

`GlobeArt.cs:18–20,55–80` already caches source pixels, projection geometry and rendered textures. Preserve that. Move `EnsureGlobeSource()` (`EmpireUI.cs:108`) behind the repaint check, avoid repeatedly computing `MiniSignature()` (`MiniMapArt.cs:140`), and retain reduced resolution while rotating. Cache the small flat map's rendering too.

**Verify** large late-game saves, stationary globe, continuous rotation, scrolling, switching tabs and issuing consecutive orders. Profile Layout, Repaint and mouse events separately. A stationary screen should perform zero route searches.

## B. Leaders talking about tiles

The main offender is the shared `PlaceName()` formatter at `ValleyTalks.cs:43–48`. Keep its terrain recognition, compass direction and named town. Replace numerical distance with natural geography.

| Distance | Suggested wording |
|---|---|
| 1 | the ford just west of Kesh-e-Nur |
| 2–5 | the woods west of Kesh-e-Nur |
| 6+ | the lands far to the west of Kesh-e-Nur |

The spoken consumers I found are:

- `ValleyTalks.cs:128–131` — both settler and general land-request openings.
- `ValleyTalks.cs:139` — farmland explanation.
- `ValleyTalks.cs:170,181` — rejected and accepted timber counteroffers.
- `ValleyProposals.cs:21,44–52` — painted-area proposals, including promises to leave land alone, leave it unsettled and accept payment. Replace “the 9 tiles around…” with “the country around…” or “the lands surrounding…”.

**Keep exact tiles in the rules text** (`ValleyTalksUI.cs:61–64`). Write “37 marked tiles within a radius of 3 tiles.” Players need contractual precision. Keep Show the land.

Check existing saved `issue.opening` strings (`ValleyTalksUI.cs:56`), all counteroffers, single-cell proposals and unnamed regions.

## C. Worker order — Connect city

`World.cs:8–10` serializes worker jobs, destinations, `roadOrder`, `roadPath` and `autoWork`. `Workers.cs:9–31` executes road orders. `EmpireSystems.cs:203` dispatches automation. Saves serialize the world (`FoundationUI.cs:84`).

Add **Connect city** beside the road command (`HudTheme.cs:418–421`), before the in-city restriction. A worker should be able to begin this assignment inside a town.

- Prefer the disconnected friendly town the worker occupies. Otherwise choose the reachable disconnected town requiring the fewest estimated travel and construction turns. Break ties by distance and city ID.
- Connect it to the cheapest reachable point of the capital's existing network (`World.cs:414–418`). Use weighted pathfinding over owned, legal territory. Existing connections cost no construction. Charge actual worker travel and road-building time.
- Respect `TradeNetwork.cs:31–51` exactly. Sailing enables rivers and eligible sea links, including harbour range, shared seas, blockades and enemy interruptions. Workers never construct sea lanes or unnecessary river roads.
- Save a dedicated connection-order flag and target city ID. Recalculate remaining work after loading or obstruction. Reuse movement and individual road jobs. Ordinary `RoadStep` builds every missing road, making it unsuitable unchanged.
- Finish immediately when `Connected(target)` succeeds. Cancel cleanly on city loss, manual replacement or permanent failure. Preserve worker-team and fleeing behaviour.

Disabled explanations should include **All cities connected**, **Requires The Wheel**, and **No reachable road connection inside your borders**.

The AI already plans capital connections (`RivalRoads.cs:15–28`, `InfrastructureAI.cs:83–92`). Share improved planning where practical.

Check mixed river/road networks, blockades, interrupted construction, grouped workers and mid-order saves.

## D. Sleeping passengers and Offload

`Naval.cs:22–42,113` infers cargo from friendly land units sharing a transport's water cell. `CarryCargo` explicitly clears fortification. `World.cs:733–739` moves passengers with ships.

**Give passengers a distinct transported state.** Ordinary `fortified`, `sentry` and `recover` have other gameplay meanings.

- Record carrier ID on boarding, cancel independent orders and suppress passenger commands.
- Exclude passengers in `Workers.cs:9` (`UnitIdle`), feeding `IdlePrompt.cs:15,45–52`, military lists and end-turn prompts.
- Add **Offload (2)** to the ship. Choose passengers or all, then highlight legal adjacent landing cells. Validate movement, capacity and territorial access. Wake only successfully landed passengers.
- Preserve carrier identity during movement. Reconstruct legacy cargo where unambiguous. Handle sinking, harbour arrival and multiple transports.

`NavalAI.cs:81–94,168–217` already handles ferries and invasions. Route AI landing through the same authorized offload operation. A blanket movement prohibition would strand invasions.

I found no independent ocean embarkation in `Naval.cs:29–39` and `WorldContent.cs:9`. Nevertheless, require an actual carrier for sleep.

Check full boats, partial unloading, sinking, save/load and AI invasions.

## E. Clickable notifications

`World.cs:277` stores capped Chronicle strings. `HudTheme.cs:79–80` combines recent strings with transient `status`. Every notification currently opens Chronicle (`HudTheme.cs:256–264`). No location survives.

Preserve the existing log. Add optional serialized companion metadata aligned with insertions and trimming, carrying target kind, entity ID and fallback coordinates. Give transient status equivalent metadata.

Populate targets at event creation. Combat uses the battle location, production uses the town, idle prompts use the unit ID. Resolve live friendly entities first, then recorded coordinates. Call `FocusTile()` (`IsoRenderer.cs:140–144`), which already handles realm switching. Exit globe zoom and briefly highlight the destination.

Legacy or genuinely locationless notices retain Chronicle behaviour. Never parse prose for coordinates. Invalidate the notice cache on insertion, including when the log remains capped at 150.

Check duplicate messages, dead units, captured towns, cross-realm events, fog and older saves.

**Review scope:** Static source inspection only. No files changed, builds run or Unity playtesting performed. Performance rankings require profiler confirmation.