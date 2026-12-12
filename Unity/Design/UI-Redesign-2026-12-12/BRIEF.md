# PARADIGM REALM
## UI redesign and strategic information development
**Implementation brief for Claude • 12 December 2026**

### 1. Objective and implementation instructions

Act as the senior Unity UI/UX developer and systems designer for Paradigm Realm. Implement the following improvements to the existing game, using the seven supplied screenshots as the starting point. The aim is to make governing a living civilisation feel majestic, meaningful and intuitive rather than like administering a database.

Retain the game's original dark navy, antique gold, classical typography and pixel/painterly artwork. The design should be sophisticated and majestic without becoming gaudy. Do not replicate another game's interface or assets; use other games' design principles only.

Before implementation:
- Inspect the existing Unity project, screen builders, data models, navigation, save formats, flag rendering and existing tests. Identify the actual source files and dependencies; do not assume a named class is still present.
- Preserve all existing gameplay, controls, links, production queues, policies, naming options, flags and save compatibility. Preserve the Ctrl-click queue behaviour and existing navigation.
- Separate visual refactoring from new simulation features. Derive all displayed values, tooltips, forecasts and recommendations from authoritative game state. Never fabricate statistics or present planned features as implemented.
- Implement in manageable stages, test each stage, and report changes, trade-offs, remaining gaps and evidence from tests. Do not silently remove existing functionality.

### 2. Shared visual language — pictures 1 and 2

Replace the repetitive blue-gradient, full-width buttons with reusable components differentiated by purpose:

| Component | Appearance and behaviour |
|---|---|
| Entity selection | Dark slate row, illustrated icon, title, secondary details and chevron |
| Technology/knowledge card | Icon, title, research cost, age and availability status |
| Active selection | Restrained teal surface, clear border and checkmark |
| Primary action | Subtle raised navy surface, antique gold border and ivory label |
| Secondary navigation | Lightweight text and back arrow, without excessive borders |

Palette:
- Deep navy #081421
- Panel surface #142434
- Interactive surface #243548
- Antique gold #C7A76C
- Ivory text #E8DFCA
- Active selection #38696D
- Prosperity #86AD82
- Caution #C6A05C
- Conflict #AD5956

Use serif headings and readable body typography; clear icon labels; thin muted borders; sparse decorative corner flourishes; consistent spacing; hierarchy through scale and contrast rather than ornament. Distinguish hovered, focused, pressed, disabled and selected states. Keep headings and navigation fixed where appropriate. Ensure scroll content never clips behind headers. Adapt to supported resolutions and UI scaling; avoid wide empty areas or overcrowding. Reuse native game artwork and original icons.

### 3. Cities — Imperial City Ledger (picture 1)

Replace the flat list with an administration screen that answers which cities are developing, which require attention and what the player can do about them.

**Layout:** fixed title and back navigation; realm-wide summary; city list; administration shortcuts; wonders section.

Summary tiles: settlement count, urban population, food surplus and optionally production where accurately available.

Illustrative screenshot-based examples:
- Lionmarch: capital, size 5, 25,000 inhabitants, food +8, production (shields) 10, unit/building selection required.
- Aldousgate: size 1, 1,000 inhabitants, food +6, production 2, Worker in 9 turns, no building selected.
- Combined: two settlements, 26,000 urban population, +14 food.

Each city card should include the city name, capital marker, age-appropriate illustration or icon, population, yield icons, current unit and building production, queue details, growth forecast, happiness/disorder, local resources, strategic importance, actual threats, and verified development obstacles. Hide or mark unavailable data rather than inventing it.

Allow quick access to city details and production selection; preserve the current separate unit/building production behaviour and Ctrl-click queue functionality. Show progress and turns remaining when known; communicate unassigned production without inventing penalties.

Provide a compact sortable ledger for larger empires, with sorting/filtering by name, population, growth, production and urgency where applicable. Maintain selected city and scroll position during updates.

Replace the three full-width navigation bars with compact illustrated shortcuts: World Atlas, Gates & Colonies, Military Adviser. Preserve their existing destinations.

**World Wonders:** retain Grand Archive, Sun Gardens, Merchant Exchange, War Academy and Gatekeeper's Key, plus any other actual wonders. Use cards displaying artwork/icon, benefits, prerequisites, available/locked/in-progress/completed state, owning city and completion information. Rival progress is visible only when legitimately known.

### 4. Technology information (picture 2)

Create a refined, compact technology detail panel with:
1. Age/category and a restrained period-appropriate illustration.
2. Technology title and short evocative description.
3. Research cost, current progress, turns remaining when calculable, and status.
4. Prerequisites with complete/incomplete indicators.
5. Linked technologies accessible via compact icon cards.
6. Implemented unlocks grouped by buildings, units, improvements, resources and effects.
7. **Why research this?** Explain actual mechanical benefits and relevance to current circumstances.
8. Consistent return navigation.

Illustrative Agriculture panel: Dawn Age, 90 science; Stone Tools prerequisite; pathways to The Wheel, Writing, Basketry and Animal Husbandry. Suggested description: "From the wandering peoples emerge the first settled communities."

The screenshot lists Farm, Settler, Pasture and Horses revealed under original design unlocks, explicitly noting that not all are implemented. Verify each against the code before displaying it. Remove internal design notes from the normal player-facing interface; do not promise unimplemented unlocks. Preserve the complete technology graph, requirements and navigation.

### 5. Civics — State of the Realm (pictures 3 and 4)

This is the highest-impact strategic redesign. Make the screen answer:
- Is my civilisation prospering?
- Where are its weaknesses?
- How does it compare with known rivals?
- What decisions should I consider?
- Which historical events still have consequences?

Proposed tabs: Overview, Society, Economy, Military, The Court, Chronicles. Reuse existing navigation and ensure all current information remains accessible.

#### Overview and meaningful statistics

Use compact summary cards and drill-down panels, rather than a text wall. Show current values, definitions, recent trends, causes and relevant action links.

| Existing statistic | Improved presentation |
|---|---|
| Crop yield 26 | Production, consumption, +14 surplus and change over time |
| Science 6 | Per-turn output, active research, discovery forecast |
| Soldiers 2 | Unit composition, readiness and defensive coverage |
| Army strength 6 | Definition and relative strength where intelligence permits |
| Living in cities 5% | Population distribution and urbanisation trend |
| Roads 2 tiles | Connected settlements and isolated cities, if measurable |
| Tribal rule / Dawn Age | Government benefits, restrictions and alternatives |
| Faith: none yet | Spiritual development and available belief options |
| Ruler stress 16 | Causes, actual effects and recovery options |
| Cities in disorder 0 | Civil stability and emerging problems |

Preserve all society and military data, including largest city, technologies known, wonders, military upkeep (2 gold per turn in screenshot), peace/war state, food and unit consumption.

#### Imperial advisers
Construct deterministic, contextual advice from genuine game data. Display a short diagnosis, evidence, potential consequence and link to the relevant action. Prioritise urgent and relevant issues; do not overwhelm the player or repeatedly recommend unavailable actions. Guidance should be advisory, not automatic control.

Example agricultural adviser: "Our fields are producing a healthy surplus. This may be an opportunity to support growth or establish another settlement." Link to city growth and settler availability only if relevant.
Example military adviser: "Our armed forces consist of two warriors. The strength of foreign powers remains unknown." Encourage reconnaissance, not an unsupported claim of weakness.
Example scholar: "One technology has been mastered. The foundations of our civilisation's development have only just been laid."

#### Historical trends
Inspired by the historical reports of Civilization, Europa Universalis and Galactic Civilizations. Display real historical series for food, production, science, population, wealth, military strength and other supported metrics. Select last 10 turns, last 50 turns, current age or entire history. Record snapshots efficiently at consistent turn boundaries; do not reconstruct fictional history for older saves. Mark tracking start where history is unavailable.

Annotate relevant events such as city founding/destruction, war, famine, discoveries, government changes, religious movements and gate opening. Allow players to relate decisions to changes in prosperity.

#### International standings and fog of war
Remove meaningless "1 of 1" ranking before contact. Instead: "The wider world remains unknown. Our scholars have insufficient knowledge of foreign kingdoms to compare their prosperity, military strength or advancement with our own."

After legitimate contact/intelligence, show ranking among sufficiently known civilisations, known average, highest observed value, changes over time and intelligence confidence or last-observed dates. Never reveal hidden cities, unknown powers, undiscovered gates, unseen military strength or exact rival data without the appropriate information source. Distinguish estimates from confirmed knowledge.

### 6. The Court and imperial directives

Display ruler portrait, name, title, traits, stress and their actual effects. Screenshot example: Ulfric of the Long Road, Drunkard, Paranoid, stress 16. Do not invent consequences for traits.

Replace ordinary priority buttons with compact illustrated directive cards:
- Fortify the Realm — defence
- Feed the People — food security and growth
- Expand the Borders — settlement and expansion
- Pursue Knowledge — science
- Encourage Commerce — wealth and trade
- Local Autonomy — existing None option; cities follow their own needs

These are proposed presentation names, not new or altered rules. Inspect the current imperial priority logic, show exactly what it changes, scope, costs or restrictions, active state and interaction with manual player orders. Preserve existing behaviour.

### 7. What Is Remembered — Chronicle of the Realm

Elevate the existing historical grievances into a meaningful timeline of positive and negative civilisational memories.

Existing examples: Burning of Dunmere by the Aurelian Republic, 400 years ago; murder of the envoys of Ambergate by the Sahel Empire, 225 years ago. Show event date/turn, participants, context, actual current diplomatic consequences and links to known parties.

Potential further entries: help from an ally, generations of peaceful trade, oath broken before Divus Maximus, successful homeland defence, first passage through an ancient gate. Integrate with existing diplomacy, religion, oath, historical memory and Book of Legends systems. Do not create duplicate histories or new modifiers as part of a visual refactor. Where mechanics do not exist, treat entries as historical flavour or defer implementation.

### 8. Flag and identity — Heraldry & Identity (pictures 5–7)

Redesign the long scrolling form as a dedicated creative workspace. Maintain the game's visual palette and original identity. Draw inspiration from:
- Crusader Kings III: heraldic composition and layered, transformable symbols.
- Mount & Blade II: Bannerlord: legible faction colours and sigils.
- Stellaris: categorised emblems and recognisable empire identity.
- Spore: approachable creative tools and immediate visual feedback.

Do not copy proprietary layouts or assets.

**Desktop layout:** left panel with identity fields and field/pattern library; central persistent large live flag canvas; right inspector with symbol categories, layers and selected-layer properties; bottom strip with realistic banner, city label, shield and world-map previews; fixed apply/cancel/undo/redo controls. Adapt the columns into tabs at narrower resolutions. Changes to controls must always update the preview without scrolling it out of view.

#### Field and colour customisation
Preserve every existing field layout and colour. Present patterns as visual thumbnails using the current colours, rather than text. Group into plain, bands, bicolours/tricolours, crosses/saltires, quarters, chevrons/triangles, borders, geometric patterns and other existing choices. Include independent primary, secondary and third field colours where needed; show only relevant colour controls. Keep emblem colours independent of all field colours. Include named swatches and optionally a custom colour picker/hex input if compatible with the game. Provide contrast and small-scale legibility advice, not forced design restrictions.

#### Heraldic symbol library
Use original high-quality illustrated symbols with thumbnails, category filters and search:
- Animals: lions, wolves, eagles
- Nature: trees, leaves, mountains
- Celestial: stars, moons, suns
- Authority: crowns, seals, sceptres
- Warfare: swords, axes, shields
- Maritime: ships, waves, anchors
- Trade: wheels, scales, coins
- Sacred: religious symbolism
- Otherworldly: gates, runes and realm symbols, without spoiling undiscovered content

Retain all existing simple shapes and heraldic charges. Keep original assets consistent with the game; add new original symbols incrementally. Existing flags must render as before unless edited.

#### Layered emblem editor
Initially support up to eight independent emblem layers (adjust if profiling shows constraints). Each supports:
- Symbol and independent primary/secondary colours where the asset supports them.
- Continuous scale, X/Y positioning, 360-degree rotation.
- Horizontal/vertical mirroring; optional outline colour and thickness.
- Direct dragging, alignment guides, snapping, preset anchor positions (centre, hoist, canton, fly) and reset transform.
- Duplicate, hide/show, delete, reorder and select layers.
- Undo/redo for all editing operations, including randomisation.
- Save/load reusable designs as presets; random generation with lockable colours, patterns and symbols.

Example: navy field with a gold border, ivory shield, sacred tree, royal crown and twin gold stars on separate layers. The simple editor must remain easy to use; advanced functionality should be optional.

#### Rendering and previews
Use original vector masks or high-resolution transparent source textures (512–1024 px where appropriate), with subtle cloth shading in the large preview, clear composition and proper downscaling. Maintain existing pixel-art style at actual map/city/unit scale. Show preview at several real use sizes and shapes; optional banner and heraldic shield masks must not change faction identification or game mechanics. Use caching and avoid regenerating textures every frame. Make all previews reflect the same design data.

#### Civilisation identity
Preserve the existing civilisation-name field and apply behaviour. Consider optional people/demonym, adjective, royal house and national motto fields, with safe defaults. Use them throughout diplomacy, chronicles, court and military banners only wherever supported by existing data and localisation. Move leader traits and difficulty information to appropriate Empire Overview sections, not out of the game; retain all details and controls.

Illustrative identity: Lionmarch Kingdom; Lionmarchians; Lionmarchian; House of Aldous; "Through courage, we endure." These are examples, not forced defaults.

#### Historical flag evolution (optional later phase)
Allow the player to update heraldry across ages and preserve previous versions in the Book of Legends. Example timeline: Tribal Standard → Royal Banner → Standard of the Empire → Banner of the Realms. Age names and gate-related options must match actual game progression and knowledge constraints. Keep this cosmetic unless explicitly authorised to expand gameplay.

#### Persistence and migration
Design a versioned, backward-compatible flag data structure. Migrate legacy single-emblem designs into a single layer while preserving layout, all colours, emblem position, size and outline. Keep old save loading, AI flags, map ownership, diplomatic identity and all flag consumers functional. Use a draft for live editing: apply commits the design, cancel restores the last committed version. Test save/load, preset round-trip, undo/redo, legacy migration, and rendering at all target sizes.

### 9. Implementation sequence
1. Shared UI components, typography, colours and scrolling/layout fixes.
2. State of the Realm and verified adviser system.
3. City ledger and production management.
4. Technology information panels.
5. Heraldry editor, asset quality and migration.
6. Historical statistics and chronicles.
7. Optional historical flag evolution and expanded identity.

Do not block foundational improvements on future features. Keep optional new simulation systems separate from the UI redesign. The strongest recommendation is the State of the Realm because it directly improves strategic knowledge and decision-making.

### 10. Acceptance criteria and reporting
- Every existing action remains accessible and works as before, including navigation, Ctrl-click queueing and active imperial directives.
- Existing saves load without altering city state, production, civilisation identity, flags or historical events unintentionally.
- Screens render cleanly at supported resolutions: no clipping, overlap, unreadable text or inaccessible controls.
- Technology panels contain only verified implemented benefits and valid prerequisites.
- Current statistics reconcile with authoritative simulation state; trends use recorded snapshots; forecasts disclose assumptions or unavailable data.
- Adviser recommendations are factual, contextual, non-spoiling and actionable.
- Rival statistics respect intelligence and fog of war.
- Existing flag designs are preserved; all layers and previews remain consistent; apply/cancel and undo/redo work.
- Test small and large empires, no-contact and known-rival scenarios, idle and queued production, locked/unlocked technologies, old saves and newly created games.
- Profile expensive texture generation and history tracking; avoid per-frame unnecessary rebuilds.
- Report files changed, behaviour preserved, tests executed/results, visual before/after screenshots where available, and any deferred or unsupported mechanics. Do not claim success for tests that were not run.

### Reference material
Use these for design principles, not copied assets or interfaces:
- CK3 coat-of-arms data model: https://github.com/jesec/ck3-modding-wiki/blob/master/wiki_pages/Coat_of_arms_modding.md
- Bannerlord official modding documentation: https://moddocs.bannerlord.com/asset-management/creating_custom_banner_icons/
- Community CK3 editor example: https://github.com/Nargodian/CK3CoatOfArmsEditor

This brief consolidates the proposed redesigns into implementation requirements. All screenshot values and mockups are illustrative, not hard-coded game state. The interactive chat prototype is represented here by its functional and visual specifications; implement it natively in Unity.
