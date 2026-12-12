# UI redesign, 12 December 2026: what was built, tested and left

The brief is `BRIEF.md` in this folder. This report covers its stages 1 to 6. Stage 7 (identity fields and flag evolution) is optional in the brief and was not started.

**Not hand-played.** Everything below was checked by the rule checks, a build, and on-screen tests that drive the real game with real mouse presses and photograph each screen. Nobody has sat and played with the new screens.

The seven reference screenshots the brief mentions were not supplied, so the "before" pictures in `Unity/Documentation/UI-Redesign-2026-12-12/before/` are the game's own screens as they were.

## What changed, stage by stage

### 1. Shared components (`UiKit.cs`)

One palette (the brief's nine colours) and one set of parts: panel, section heading, primary button, back link, tab, chip, row, statistic tile, card, meter, value pair and trend chart. Text is fitted to its box: it shrinks to a floor and then wraps, and is never cut. The four new screens are drawn only with these parts.

### 2. State of the Realm (`RealmStateUI.cs`, replaces the Civics page)

- Tabs: Overview, Society, Economy, Military, The Court, Chronicles.
- **Overview:** seven tiles with a small trend each; four advisers ranked by urgency (treasurer, scholar, marshal, master of works, steward, chancellor), each with the evidence for what it says and a button that goes to the place to act; standing among known powers; the realm over time.
- **Standings respect what you know.** Before contact nothing is compared. After contact you get your rank and a rough measure in words ("about twice ours", "far above ours"), never a rival's figure. Foreign soldiers are counted only where your people can see them; foreign army strength is never stated.
- **The Court:** ruler, traits and stress with a forecast, and the six directives as cards that say exactly what each does.
- **Chronicles:** charts of seven measures over 10 turns, 50 turns, this age or the whole record; turning points; grievances and dealings on record.
- Every figure is read from the rules (`civicsMine`, `BudgetDetail`, `Yield`, `StatsFor`). Nothing is invented.

### 3. Imperial City Ledger (`CityLedgerUI.cs`, replaces the Cities table)

- A card for each city (or a compact row, the default above six cities): yields, growth, citizens, resources, what needs attention, and both production lines.
- Pressing a line opens its choices in place. Click chooses, Ctrl-click adds to the queue: the same `ChooseProject` call as before.
- Order by founding, name, size, growth, production or attention. Ordering never reorders the world's own city list.
- Shortcuts to the World Atlas, Gates & Colonies (only once another world, a colony or an explained gateway is known) and the Military Adviser.
- World wonders with their real effect. The Gatekeeper's Key does not say what it is for until a gateway is understood; a wonder's holder is named only if you have met them and can see the city.

### 4. Technology information (`TechInfoUI.cs`, replaces "View unlocks")

Age, description, cost and discounts, progress, status, what it requires and leads to (each a link), what it gives grouped as buildings, units, improvements, government and effects, the resources it reveals, and reasons to research it. It lists only what the rules actually grant: the old "original design unlocks" list of planned features is gone. Gateway projects are hidden until a gateway is understood; that also closes the same leak on the existing overview panel.

### 5. Heraldry & Identity (`Heraldry.cs`, `HeraldryUI.cs`, replaces the flag designer)

- Left: civilisation name (same field, same apply), field layouts as thumbnails in your colours grouped by kind, and only the colours the layout uses.
- Middle: the flag, always in view; drag a symbol to move it, with guides and snapping to centre, hoist, canton and fly (Shift to place freely); previews at the sizes the game really draws (city plate, army banner, shield, diplomacy); legibility advice that advises and never forbids; saved designs.
- Right: up to eight layers (select, hide, reorder, duplicate, delete), and for the chosen layer its symbol (nine shelves and a search), colour and outline (three thicknesses, any colour or automatic), and placing (size 20 to 300%, turn 0 to 359 degrees, position, mirror either way, anchors, reset).
- Undo and redo cover every change including Random and Cancel; a whole drag or slide is one step. Random can keep colours, layout or symbols.
- Nothing changes in the world until Apply. Cancel returns to the flag that flies.
- **Old flags are untouched.** A flag the ten old numbers can hold is still saved as those numbers and drawn by the old code. Only a design that needs more is saved as layers (`Nation.flagLayers`, `flagVersion` 2). No save version change; old saves load as they were. A legacy emblem turned into a layer is drawn pixel for pixel as before: proved for all 15 shapes and all 32 painted symbols at every size, place and outline.
- Rival flags stay as generated.
- Leader traits and difficulty moved to the Empire overview, as the brief asks. Lore stays on the identity page.
- Eight new drawn symbols: Shield, Coin, Scales, Arch, Rune, Spiral, Seal, Sceptre.

### 6. Historical record (`RealmHistory.cs`)

One line of the realm's figures is written at the end of each turn and saved with the game. A save from before the record loads with an empty one and starts recording from the turn it is played; nothing is made up for the past.

## Behaviour preserved

- Every screen is reached the way it was (rail buttons, hotkeys, `OpenDetails`). Civics and Cities keep their names in the rail.
- Ctrl-click queueing, production choice rules, city opening, research focus and queue, edicts, the rename field and its apply.
- Saves: version 48 unchanged. New fields load empty.
- Flags on the map, plates, banners and diplomacy come from the same `FlagTexture` call as before.

## Tests run and results

| Test | Result |
|---|---|
| Rule checks (`RealmTools.Checks`), including new history and heraldry checks and their save round trips | Pass |
| Graphics checks (`GraphicsChecks.Run`) | Pass, 616 assets |
| Windows build | Success |
| On-screen tests at 1920 by 1080 (`-hudShot <folder> -realmOnly`) | 59 of 59 pass |
| On-screen tests at 1280 by 800 | 59 of 59 pass |
| Every picture from both sizes read for cut, overlapping or shrunken text | Clean after the fixes listed below |

What the on-screen tests do with real mouse presses: open each tab; choose a directive and confirm every city follows it; open a city's production list from the ledger, start an item, add one with the queue rule; add a flag layer, pick a symbol from the library, drag it on the flag until it snaps to the hoist, undo, redo, apply, cancel, randomise. They also compare all 768 painted-symbol flags against the old drawing, confirm a layered flag survives a save and load, and put the game's flag back exactly as found.

## Faults the pictures showed, and fixed

- State of the Realm: tile figures overlapping their captions, a chip and a trend note wrapping, a column squeezed on the overview, the treasurer's long remedy shrunk too small.
- City ledger: shrunken shortcut titles; the Gates & Colonies shortcut was offered before any other world was found, which gave them away (now hidden until one is known, with a test).
- Technology panel: figures touching the scroll bar, a long name shrunk, and a description that said a technology "includes" others that are researched separately.
- Heraldry: a symbol name cut, the symbol grid cut mid-row, a tiny caption, advice naming layers by number instead of by symbol.
- Two older faults outside the brief, found on the way: the top bar cut the year on a 16:10 screen (now two small lines when there is no room), and a long benefit line on the research overview was cut at the panel edge (now shrinks, then wraps).

Lists that scroll (cities, symbols, legibility advice, the technology panel) still show a part row at the edge of their window; that is the list scrolling, with its bar beside it.

## Pictures

`Unity/Documentation/UI-Redesign-2026-12-12/`: `before/` (Civics, Cities, Empire and research as they were), `after-1920x1080/` (every new screen) and `after-1280x800/` (a sample).

## ChatGPT's part

ChatGPT (Codex, read-only) mapped the existing screens before work began and reviewed the draft code twice. Its reviews are kept here as `CHATGPT-MAP-OF-EXISTING-SCREENS.md`, `CHATGPT-REVIEW-STAGES-1-4.md` and `CHATGPT-REVIEW-HERALDRY.md`. Claude checked each point against the code before acting.

**Taken:** rival figures removed from standings (rank and words only); wars with peoples that have no city now counted; food, treasury and stress forecasts corrected; grudges no longer name unmet peoples; gateway projects hidden in technology benefits until discovered; unnamed saved designs no longer overwrite each other; dragging picks the symbol you can see; old-flag arithmetic made identical to the old code; undo keeps a restored layer selected; legibility advice judged by real size; previews at true game sizes; wider test coverage.

**Not taken:** columns turning into tabs at narrow resolutions (the whole screen scales as one piece, so the columns never run out of room).

## Deferred, and why

- **Second colour per symbol.** The painted symbols are single-colour silhouettes; the brief makes this conditional on the art supporting it.
- **Custom colour picker or hex input.** Flags use the game's 32 indexed colours throughout (saves, rivals, map). Optional in the brief.
- **New painted symbols at 512 to 1024 pixels.** The eight additions are code-drawn shapes. The existing painted symbols are at most 128 pixels.
- **Demonym, adjective, royal house and motto fields.** Optional in the brief (stage 7).
- **Flag evolution through the ages.** Optional later phase in the brief.
- **A separate "simple" and "advanced" mode.** The editor opens on the Symbol tab with one layer; colour and placing are a tab away. There is no mode switch.
- **Intelligence sources for exact rival data.** The game has none for home-world rivals, so standings stay as rank and rough words.

## Files

New: `UiKit.cs`, `RealmStateUI.cs`, `RealmHistory.cs`, `RealmHistoryChecks.cs`, `CityLedgerUI.cs`, `TechInfoUI.cs`, `Heraldry.cs`, `HeraldryUI.cs`, `HeraldryChecks.cs`, `RealmStateShot.cs`, `HeraldryShot.cs`.

Changed: `HudTheme.cs` (turn and year on two lines when the top bar is full), `World.cs` (history call at end of turn; three flag fields on `Nation`), `InterfaceV4.cs` (routes Civics, Cities and Heraldry to the new screens; ruler and difficulty on the Empire overview), `CivicsUI.cs` and `EmpireUI.cs` (old pages removed, their figures kept), `TechTreeScreen.cs` (calls the new panel), `FlagUI.cs` (old designer removed, layered flags drawn), `Flags.cs` (`EmblemAt` public, layers validated), `HudShot.cs` (`-realmOnly`), `ContentChecks.cs` (new checks).
