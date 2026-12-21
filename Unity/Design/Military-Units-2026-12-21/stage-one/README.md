# Soldiers, stage one — built 21 December 2026

Owner order: "Build stage one" of `../README.md` (the soldiers proposal).

## In the game

Eight soldiers, appended after the Priest so saved unit numbers keep their meaning:

| No. | Soldier | Technology (id) | Needs | Attack / Defence | Moves | Arms | Service | Words on the card |
|---|---|---|---|---|---|---|---|---|
| 16 | Swordsman | maths | Iron | 3 / 2 | 4 | 70 | 1 | Infantry |
| 17 | Pikeman | feudalism | Iron | 2 / 4 | 4 | 85 | 1 | Against mounted |
| 18 | Crossbowman | engineering | Iron | 3 / 2 | 4 | 90 | 1 | Ranged |
| 19 | Trebuchet | engineering | (timber, where towns' materials apply) | 5 / 1 | 4 | 125 | 2 | Siege, Ranged |
| 20 | Musketeer | military_science | Saltpetre | 4 / 4 | 4 | 125 | 2 | Infantry |
| 21 | Bombard | military_science | Saltpetre; Iron as second | 6 / 1 | 4 | 150 | 2 | Siege, Ranged |
| 22 | Cavalry | rifling | Horses, a Stable | 6 / 3 | 6 | 150 | 2 | Mounted |
| 23 | Frigate | printing | a port; Iron as second | 5 / 4 | 10 | 150 | 3 | Warship |

- **Second resource is soft** (`World.UnitResource2`, `ArmsPrice`): without it the formation costs half as much again in arms. The first resource is still a lock.
- **Stable** (building 48, The Wheel, 40 shields, icon `UI/CityIcons/icon-48`): Horsemen, Knights and Cavalry are raised only in a town with one (`HomeReason`). Orders already in the programme finish; refits need none. A rival with horses builds one in its capital first.
- **Refit lines** (`UpgradeOf`): Warrior > Swordsman > Musketeer > Rifleman; Spearman > Pikeman > Musketeer > Rifleman; Archer > Crossbowman > Musketeer > Rifleman; Horseman > Knight > Cavalry; Catapult > Trebuchet > Bombard; War Galley > Frigate. A refit goes to the first later soldier that can really be fielded (`RefitTargetFor`), so a people without saltpetre takes Pikemen straight to Riflemen.
- **A soldier who shoots is never taken off the list by one who cannot** (`IsObsolete`): Archers go when Crossbowmen come; Crossbowmen stay beside Musketeers.
- **Card words** (`CardWords`) on both Forces lists and in the hover text; each names a rule in force.
- **Rivals choose by role** (`FormationChoice`, `SoldierRole`): 40 line / 20 against mounted / 20 ranged / 10 mounted / 10 siege, the share of a role they cannot field going to the others. Rivals at war with a port now raise a warship (`WarshipAI`); before, under national forces, none ever did.
- Pikemen have the Spearman's +2 defence against riders; Trebuchet and Bombard knock walls down as the Catapult does; every ranged soldier fires from two tiles and cannot take a town.
- **Changed for older soldiers**: the Warrior now refits to the Swordsman (Mathematics and iron), not the Spearman, and stays on the list until then. Horsemen and Knights need a Stable.

## Decisions taken without the owner (say if any should change)

1. Second resource soft, as the proposal recommended.
2. Only the Stable is asked for; Barracks, Workshop and Harbour requirements (the fuller model) are not built.
3. Only card words with a real rule are shown: **Skirmish and Guard are left out** (every lone attacker already keeps half its moves, every fortified soldier already gets +1, so they would distinguish nobody).
4. The Pikeman's "strong on level ground only" is not built: it has the Spearman's bonus everywhere.
5. The Bombard's "walls count for less" is the Catapult's rule (first shot knocks them down).
6. Arms costs, upkeep, moves and service are first guesses in line with the old soldiers.

## Pictures

SpriteCook, in the existing soldiers' style (reference sheet of units 02-14): one sheet of eight, Pikeman and Cavalry repainted for a more compact pose, one Stable icon. 52 credits; 664 left. Stills only: **no walking, attack or guard clips** for the new soldiers (they glide and strike as a still; the guard pose is the code-made one). Elves, orcs and dwarves show their own archer, rider and engine art for Crossbowman, Cavalry, Trebuchet and Bombard, and their warrior for the rest.

Unity is signed out, so the nine pictures are loose files in `ParadigmRealm_Data\Units` and `ParadigmRealm_Data\CityIcons` of both `BUILDS\0.29` (loaders `LooseUnit`, `BuildingArt`). After signing in: editor build to both, then delete those two loose folders.

## ChatGPT (read-only)

Its survey and advice are in `CHATGPT-ADVICE.md`. Taken: the list of hard-coded places; Frigate outside the ships' number range; price function `(cost*3+1)/2` stored on the order; Stable as building 48 checked when the home town is chosen, old orders left alone; rivals by role with its shares; rivals' warships; keeping Skirmish and Guard, new saved fields and per-people troops out. Not taken: a timber *resource* for the Trebuchet and Frigate (they draw timber from the stockpile where materials apply, as the Catapult and War Galley do); teaching rival trade to want second resources. Its warning about the Bombard (6/1, safe shots, walls) stands: unmeasured.

## Checked

- `-ruleChecks`: 10 sets pass, among them `SoldierChecks` (tables, lines, card words, Pikeman, Stable, second resource, refit target, list rule, rival's choice) and the older `ForcesChecks`.
- `-hudShot -forcesOnly` on a copy of the build: 11 probes pass (each new picture and the Stable icon load); `screens/` shows the raise list without and with iron and a chosen Pikeman.
- Older check files (`EmpireChecks`, `FoundationChecks`, `ContentChecks`) were brought into line with the Warrior's new refit but **not run**: Unity is signed out.
- Not a Unity test run. Not hand-played. No whole games were played, so balance and rival behaviour over a game are unmeasured.
