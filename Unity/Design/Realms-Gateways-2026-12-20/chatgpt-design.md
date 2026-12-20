## A. Give each gateway one visual identity

**The home-world design wins, permanently and in both directions.** The Shoreline Iris beside Tavrin should emerge as the Shoreline Iris in Stonehold Deeps. Players should recognise the crossing immediately.

Separate the **picture of the gateway** from the **physical suitability of its site**.

- Add `World.GateVisualSite(Tile)` returning the home end's saved design, falling back to the other end's design if necessary. Use a deterministic pair ordering if neither end is home.
- Change `GateArt.cs:20–49` — `GatePanelArt`, `GateSiteRect` and `GateDrawsLate`. `DrawGateSite` and `DrawGateWaking` should inherit the shared picture. Preserve local positioning where compatible. Otherwise centre the sprite without directional lean or mirroring.
- For the Iris on land, draw a small enclosed pool beneath it as a decorative foundation. Keep the hill, movement and terrain yields intact. Similarly, give incompatible cliff designs a neutral stone foundation.
- Change `GateDisplayName` (`GateSites.cs:117`) and `LandmarkDesign` (`GateLandmarks.cs:32–41`) to use the shared identity.

**Leave saved `gateSites` alone.** Existing saves benefit immediately. Preserve `DesignFits`, `SiteValid`, `SeaOf`, `MoveGateEnd`, `ResolveGateSites` and terrain protection (`GateSites.cs:60–166`). The handover explicitly documents the extensive consequences of relocation (`HANDOVER.md:7–22`).

Do not change `GateStyle`, `FarStyle`, `GateNeed` or `ShapeLanding`. These govern gameplay independently of artwork (`GateExpedition.cs:45–74,185–194`).

## B. Make Realms the gateway headquarters

Today left-click opens `Atlas`, the world switcher and map (`InterfaceV4.cs:85`, `EmpireUI.cs:131–146`). Right-click lists discovered worlds (`RealmMenu.cs:10–32`). Keep both.

Add **Map | Discoveries | Colonies** inside Realms. Reuse `DimensionUI.cs:41–90` rather than maintain two competing gateway lists. Empire can link directly there.

Respect the 19 December decision (`CLAUDE.md:84`). Home-only games should retain their map without suggesting inaccessible worlds exist.

Use one expandable row per known pair.

| Knowledge | Information shown |
|---|---|
| Rumour | Source, approximate distance, compass direction and reference settlement. No marker or picture. Use `GateHints.cs:25–27`. |
| Unexplained landmark | Dormant picture, `LandmarkName`, nearest known city, territory, discovery description, investigation progress and Show on map. |
| Seal read | Gateway name, destination, investigation method, danger estimate, requirements, missing resources, opening choices and expected completion. |
| Open | Both known endpoints, current accessibility, passage schedule, available loads, connected colonies and known hazards. |
| Inside your borders | Add an Orders section, local holder, work in progress and reasons unavailable orders are disabled. |

Territorial ownership is independent of knowledge. Owning an unexplained ruin must never identify it as a gateway.

Use `GateExplained` consistently (`GateLandmarks.cs:32–41`). The existing `DrawGatewayList` prematurely reveals schedules and gateway terminology. Also avoid exposing unseen occupants through `GateBlock`.

Condition-specific details (`Dimensions.cs:13–36`, `DimensionGates.cs:35–43`) should include sealed requirements, dormant activation, damaged repair remaining, cycling countdown or constructed builder if known.

Use `CompatibilityReport` (`DimensionGates.cs:83–99`) for confirmed intelligence. Ember warns about combustion, Resonant about electrical equipment. Include applicable attrition, plague and adaptation benefits. Preserve uncertainty until confirmed.

## C. Orders

**Borders grant administrative access. Physical work still requires suitable units or cities.** Keep existing field actions outside borders.

| Order | Guard and implementation |
|---|---|
| Send investigator | Select reachable Scout, Medic or Priest and `Order` them there. Study automatically takes two turns (`GateExpedition.cs:146–155`). |
| Investigate / Repair | Eligible city within 12 tiles, correct target, `GateProjectReason` clear. Repair requires Bronze Working. Call `ChooseProject` (`DimensionGates.cs:46–69`, `World.cs:504`). |
| Buy another people's reading | `JointStudyReason` clear, then `JointStudy` (`DimensionAI.cs:48–63`). |
| Stabilise / Force / Negotiate | Read seal, repaired, holder present, affordable. Force needs a soldier. Negotiate needs an eligible partner. Use `ApproachReason`, `GateOutlook`, `BeginApproach`, including Rift side choice (`GateExpedition.cs:99–145`, `GateUI.cs:27–72`). |
| Close | Steady, held at either end, no adjacent enemy, no closure underway. `CloseReason` → `BeginClose`. Rechecked next turn (`GateExpedition.cs:196–216`). |
| Request make way | Shut, visible, foreign occupant, legal access. `RequestProblem` → `Ask` with `RequestKinds.MakeWay` (`GateMakeWay.cs:17–23,54–62`). |

Capacity is informational. Display `GateCapacityFor` and `TroopRoom`. **Never call `GateTroopHold` while drawing UI** because it consumes a load (`Colonies.cs:159–169`).

Add one new order, **Guard approaches**, dispatching a spare soldier to an adjacent friendly tile. Open gateways automatically transport entrants (`Realms.cs:181–187`). Defer tolls, passage policies and permanent sealing.

## D. Rivals

`GateErrand` already dispatches investigators and soldiers, and rivals automatically stabilise affordable seals (`DimensionAI.cs:122–146`, `GateExpedition.cs:161–164`).

Prioritise owned gateways, repair owned damaged crossings, and station one spare defender beside threatened open crossings. Reuse `NearestSpare` (`DimensionAI.cs:147`). Never strip a city's last defender. Avoid automatic closure until colony isolation is evaluated.

## E. Saves and checks

**No new persistent fields or save migration required.** Derive ownership, artwork and intelligence. Use existing movement orders for guarding.

Extend `GateSiteChecks.cs:15`, `ContentChecks.cs:369–420`, `DimensionChecks.cs:73,245` and `MakeWayChecks.cs:14` for paired artwork, incompatible terrain, old-save stability, discovery secrecy, ownership changes, cycling, capacity and order guards.

I reviewed the source and supplied screenshots only. No files changed, builds run or Unity playtesting performed.