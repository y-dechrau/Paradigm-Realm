# Building icons: brief (18 December 2026)

Owner request: better icons for the buildings shown on the city screen (the yellow code-drawn glyphs are blocky and hard to read). **Nothing is built yet**: this is ChatGPT's advice (read-only review), kept for when the owner gives the go-ahead to paint them. Painting about 31 icons with SpriteCook would cost credits (the 46 interface icons of 8 Nov cost 152).

## 1. Generator style brief

Paint a traditional fantasy strategy-game building icon, matching the existing `icon-cities`, `icon-food` and `icon-faith` artwork. Use a slightly elevated three-quarter view, warm golden highlights, rich natural colours, deep shadows and a crisp dark outline. Give each building one unmistakable silhouette and one exaggerated identifying feature. Centre the subject on a transparent 128×128 canvas, filling approximately 90% of the available space. Design for readability at 26 px, avoiding fine detail, scenery, lettering and decorative frames.

## 2. Building motifs

- 7 Granary: round thatched silo with wheat.
- 8 Library: large open blue book.
- 9 Walls: crenellated stone rampart.
- 30 Workshop: hammer striking anvil.
- 31 Market: red striped awning.
- 32 Barracks: crossed spears behind shield.
- 33 Gardens: flowering tree in planter.
- 34 Courthouse: golden balance scales.
- 35 Hospital: white building with red cross.
- 36 Temple: triangular pediment above columns.
- 37 Aqueduct: three tall water-bearing arches.
- 38 University: domed hall with graduation cap.
- 39 Bank: circular steel vault door.
- 40 Factory: twin smoking chimneys.
- 41 Sewer system: round pipe pouring water.
- 42 Colosseum: oval tiered arena.
- 43 Harbour: anchor with mooring rope.
- 44 Port: merchant ship beside crane.
- 45 Shrine: glowing candle on stone altar.
- 46 Monastery: squat cloister with bell tower.
- 47 Cathedral: soaring twin Gothic spires.
- 60 Grand Archive: towering golden scroll rack.
- 61 Sun Gardens: radiant sun above terraces.
- 62 Merchant Exchange: overflowing coin chest.
- 63 War Academy: plumed helmet above swords.
- 64 Gatekeeper's Key: ornate luminous key.
- 70 Transcendence stage 1: floating crystal.
- 71 Transcendence stage 2: ringed crystal.
- 72 Transcendence stage 3: radiant ascending crystal.
- 65 Study a Strange Place: magnifying glass over ruins.
- 66 Repair Gateway: broken portal with hammer.

## 3. Confusion risks

Prioritise Library/University/Archive, Harbour/Port, Barracks/War Academy and the four religious buildings. Preserve their distinct outlines even in monochrome. Test every icon at actual display size.

## 4. Implementation

Use `Resources/UI/CityIcons/icon-7.png` etc., keyed by stable building ID. Load through `UiTex("Buildings/icon-"+id)` with a shared `DrawBuildingIcon` helper. Preserve existing glyph and faith fallbacks.

## 5. Code findings

- `World.cs:164–165`, `FaithBuildings.cs:10–12` — IDs and names. Temple overlaps. 65–66 are projects.
- `UiArt.cs:16–18` — cached loading.
- `CityScreenV5.cs:117,159,192` — owned buildings, production picker and current production.
- `InterfaceV4.cs:335,375`, `EmpireUI.cs:157` — additional picker and actual glyph rendering path, distinct from `PixelArt.HudIcon`.

Read-only review. Existing artwork inspected, Unity rendering untested.