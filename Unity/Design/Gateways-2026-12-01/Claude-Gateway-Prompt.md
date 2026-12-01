# Implement the twelve biome-specific gateways in Paradigm Realm

Work directly in the existing Unity C# project. Replace the old generic gateway presentation with the twelve approved dormant/active pairs in the accompanying archive. Implement and verify the change through the normal game entry points. Preserve discovery, investigation, activation requirements, travel, destination links, AI use and fog-of-war rules. Players must still be able to play a homeworld campaign without engaging with gateways.

## Art direction and placement contract

Each numbered folder holds the same site dormant and active. Use this table to select a variant from the actual map data. The terrain names below are descriptions. Inspect the project's terrain IDs, vegetation, relief, river edges and shoreline data and map them explicitly to the rules. A visually similar colour is insufficient. Where a required feature cannot be represented reliably, exclude that variant until a reliable predicate exists.

| ID and design | Required setting | Active opening |
|---|---|---|
| 01 Broken Arch | Temperate woodland on land, with a small clearing | Torn green veil follows the surviving arch and frays at the missing stones. |
| 02 Sunken Steps | Grassy hill with a visible slope | Steps descend into an amber city. Keep the threshold at the foot of the stairs. |
| 03 Mountain Shutter | Exposed mountain rock face | Narrow upright cyan aperture with scan lines inside the cut stone. |
| 04 Broken Ring | Dry, rocky scrub or barren stony ground | Tilted violet star field breaks up at the missing rim segment. |
| 05 Jungle Blades | Dense tropical or palm jungle | Red sunset membrane stretches between the two blades. |
| 06 Shoreline Iris | Shallow water directly adjoining land | Bronze petals retract around a horizontal turquoise opening in the water. |
| 07 Old Shaft | Temperate woodland on land | Lilac depth below the square stone curb. Keep the hoist above it. |
| 08 Buried Frames | Sandy desert or dunes | Nested bronze triangles frame successively deeper coral-gold desert horizons. |
| 09 Unsealed Barrow | Grassy upland or meadow hill | Silver moonlight appears only through the exposed gap under the displaced lid. |
| 10 Drowned Passage | Riverbank with a rock face or compatible steep bank directly against the river | The rectangular entrance opens at water level onto a violet ocean. The landing faces the river. |
| 11 Deep Lift | Exposed dry, firm rocky ground or stony scrub | The square platform drops to reveal an amber industrial shaft. Retain the cog and controls. |
| 12 Weightless Seal | Sheer exposed mountain rock face | The floating cube stays solid in front of the magenta square socket. |

## Integrate with the existing world

1. Trace gateway creation, tile suitability, render ordering, state transitions, save/load and every call site that can create or move a gate. Reuse the existing gateway entity and terrain queries. Keep one authoritative eligibility check for a variant, tile and, where relevant, edge direction. Run it for procedural generation, scripted placement, editor placement and migration wherever those paths exist.
2. Select from valid site/variant combinations after terrain, vegetation, relief and water edges are final. A shared biome can host multiple valid designs. Choose among them deterministically from stable IDs, world seed and tile coordinates. Keep the chosen variant and orientation for the life of that gate. Respect current spacing, accessibility and gate-count rules. Search other eligible sites if a candidate fails. If a map cannot support the requested number, record the shortfall and prevent incompatible placement. For required gates, use the project's generation recovery path to find a valid arrangement.
3. Distinguish visual footprint from interaction location. For the iris and drowned passage, orient the artwork to the actual shore or river edge. Preserve existing land-unit access by using a legal bank approach if required. Check actual navigability and interaction range, including mountain gates, before committing the site. Preserve real terrain and movement costs. If terrain can change later, validate edits affecting an occupied site or its required neighbouring edge using the same rules.
4. Store stable variant and orientation identifiers in saves. For legacy saves, resolve a compatible design at the existing coordinate first. If none fits, deterministically find a valid unoccupied replacement site and atomically update all coordinate-based references. Preserve site identity, existing links, revealed status and activation progress. If safe relocation is impossible, preserve the save and record the unresolved site for recovery. Never display a mismatched variant. Verify repeated loads do not reroll or duplicate a site.
5. Replace the old visual references in every supported view. The PNGs are landscape concept panels with baked-in terrain and some units, flags and neighbouring objects. Prepare isolated transparent gate sprites or terrain-integrated overlays from the references. Do not import whole panels as tile sprites. Where a foreground object occludes an opening, layer terrain, portal surface and foreground separately. Match the existing tile art's pixel density, camera angle, palette, filtering, pivot, sorting and contact shadow. Size against the actual hex, trees and warrior at normal gameplay zoom. Anchor both states identically so activation never moves or enlarges the site.
6. Trigger each active visual from the existing authoritative activation state. Use aperture-shaped masks so light and motion follow the mechanism. Preserve opaque masonry, bars, rims and the floating cube. If animating, use subtle, inexpensive local effects. Respect fog-of-war visibility for emissive layers as well as sprites.

## Verify before handing back

Exercise every variant in both states on real tiles at gameplay zoom. Check positive and negative placement cases, including plain grass versus grassy hills, forest versus jungle, sandy desert versus rocky scrub, lake versus river, inland rock versus a rock face adjoining water, and deep water versus shallows. Check multiple valid water-edge orientations. Generate several seeded maps and assert every committed gate satisfies its predicate. Repeat a seed and compare positions, variants and orientations. Activate a gate, travel through it and reload both modern and legacy saves. Verify persistent identity, biome validity, access, visual anchoring and fog behaviour. Include actual terrain-ID mappings, modified files, test results and any limits on verification in the handover. Provide gameplay screenshots where the environment permits.
