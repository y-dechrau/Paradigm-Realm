# The fantasy world's own research tree (21 December 2026)

Owner's order: "using fantasy both old and modern create an entire research tree that is bespoke for fantasy world with the elves dwarves and orcs. create pictures for each type. it must be as detailed as the standard earths research tech tree."

## What was built

A game played on the fantasy world (`World.FantasyLand`: the rivals are elves, orcs and dwarves, or the player leads one of them) shows a research tree of its own:

- **101 technologies**, the same number as Earth's tree: 36 great ones and 65 lesser, each with its own name, its own lore and its own painted picture.
- **Six ages of its own**: Waking, Rune, Banner, Forge, Aether, Gate.
- **A people credited with each discovery**: Elven lore 29, Dwarven craft 34, Orcish way 28, known to all three 10. The credit is lore only. Any people may research anything.
- **The rules are Earth's.** Costs, what each technology needs, what it gives and the place it holds in a saved game are unchanged, so no balance changed and every save reads as before. An Earth game shows the Earth tree exactly as it was.

The whole tree, as written, is `fantasy-tree.txt` (id | name | people | lore). The pictures are `contact-sheet.jpg`; screens from the built game are in `screens`.

## Where the ideas come from

Names and lore are this game's own. No name owned by another author or company is used. The older and newer writing drawn on for kinds of idea:

- **Old**: the Eddas and sagas (dwarves as smiths under the mountain, runes, ring-giving lords, the moot or thing as a law court held in a ring), the Kalevala (things sung into being, the forged wonder), the Mabinogion (the cauldron or well that restores), Beowulf (the hall, the ring-giver), Germanic and Celtic folk belief (the Wild Hunt, standing stones, swan ships), medieval alchemy and its alembic, the golem of Jewish legend.
- **Modern**: the general picture of the three peoples that twentieth and twenty-first century fantasy shares (long-lived woodland elves, deep-delving craftsman dwarves, clan-bound orcs who are a people with law and trades and not only raiders), sky-ships and crystal engines from steam-and-magic fantasy, golems and rune-scripts as thinking machines.
- **The game's own world**: the Aether and Gate ages lean on the fantasy world's ten resources (aether crystals, voidstone, resonance quartz, chronite, stariron, etherbloom, celestial salt, luminous fungi, titanbone, gravity shards) and on its land names.

## How it works in the code

- `FantasyTech.cs`: `TechnologyCatalog.UseSkin(0|1)` writes the names, descriptions and age names in place; `RealmGame.SyncLandSkin` calls it whenever the world on show changes kind. `TechnologyCatalog.Called(id)` gives a technology's current name: **any new text for the player that names a technology must use it, never a written-out Earth name.**
- `FantasyTechData.cs`: the words, generated from `fantasy-tree.txt` by `gen_ftech.sh`. A lesser technology's lore is followed by its rule sentence, added by the catalogue, so the words can never promise a different rule.
- Pictures: `Resources/UI/TechFantasy/tech-<id>.png` (128 x 128, the Earth icons' gold frame, ground tinted by people: jade for elves, amber for dwarves, red for orcs, violet for all). `RealmGame.FantasyTechArt` loads them; Earth's picture stands in if one is missing.
- About 40 messages that wrote "The Wheel", "Mysticism", "Sailing" and so on now ask `Called(id)`.
- The research card shows one benefit line instead of two when two would not fit (fantasy land names are longer); the detail panel shrinks a long first sentence. Nothing is cut.
- Checks: `FantasyTechChecks` (with `-ruleChecks`): every researched technology has fantasy words, a unique name of at most 24 letters, a description, a credit; lesser ones state their rule; each people has at least twenty; Earth's names come back. `-hudShot <folder> -setupOnly` begins an orc game, checks every technology has its picture and saves `fantasy-research-0..5.bmp` and `fantasy-research-info.bmp`.

## Pictures

Seven SpriteCook sheets (sixteen objects a sheet on a clear ground, 14 credits each, 98 credits; 716 left). `picture-brief.txt` is what was asked for each; `slice_icons.ps1` cuts each object out by its own shape, scales it and sets it in the frame; `manifest.txt` says which sheet and cell each picture came from. Small copies of the sheets are in `sheets` (the full-size originals are not in the repository).

**Unity is still signed out**, so the pictures are also loose files in `ParadigmRealm_Data\TechFantasy` of both `BUILDS\0.29` folders with a csc-built DLL. After the owner signs in: editor build to both, then delete the loose `TechFantasy` folders.

## Working with ChatGPT

ChatGPT (read-only) reviewed the first draft of all 101 names and texts and the plan. Its full answer is `CHATGPT-REVIEW.md`.

Taken:
- Keep Earth's rules, costs and order; give the fantasy world its own names, lore, pictures and ages.
- Credit records who pioneered a discovery and restricts nobody.
- About twenty renames where a name was vague or sounded like Earth (for example Greenwood Bowcraft, Copperfire, Vault Engineering, Everfire Foundries, Spiral Gunnery, Thinking Runes, Skybound Beacons, Crystal Communion, The Branching Oracle, Arrow-Wards, Saltbinding).
- Twelve descriptions rewritten because they promised more than the rule gives.
- More credit to the orcs (22 to 28), so they are not only the people of war.
- The late ages written from the world's own crystals and stones instead of renamed computers and reactors.
- A hard-coded "Requires Mysticism." it found in `Religion.cs`.
- Picture direction: one clear object, no lettering, a colour for each people, the common gold frame added after cutting.

Not taken:
- Renaming Transcendence to "The Last Crossing": the victory, the buildings and the tutorial all say Transcendence, so the name stays; the lore speaks of the last crossing.
- "Thunder Legions" for Thunder Powder and "Root and Marrow" for The Healing Lore: the plainer names say what the thing is.
- "Dragonfire Propulsion": written as Firedrake Engines.
- Sheets of 25: sheets of 16 gave each object more detail for the same cost.

## Not built

- The peoples do not have different trees or different rules; a tree for each people would be a rules change for the owner to decide.
- The seven other worlds' peoples (demons, tree people, minotaurs, insects) have no tree of their own; they are locked out of new games.
- Not hand-played.
