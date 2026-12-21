# Soldiers, stage four: after Rifling

Owner order, 21 December 2026: "Build stage four". This is stage 4 of `../README.md` section 7: "Infantry, Field Artillery, Tank, Ironclad, Battleship, then the optional ones." The five named soldiers are built. The optional ones are not (see the end). No save version change: the five are appended after the Runesmith (37), so saved unit numbers keep their meaning.

## The five

| No. | Soldier | Technology | Needs | Attack / Defence | Moves | Arms | Service | Upkeep | Words |
|---|---|---|---|---|---|---|---|---|---|
| 38 | Infantry | industrialisation | Iron; Coal as second | 7 / 6 | 4 | 190 | 2 | 5 | Infantry |
| 39 | Field Artillery | rifling | Iron | 7 / 2 | 4 | 180 | 2 | 4 | Siege, Ranged |
| 40 | Tank | chemistry | Oil; Iron as second; a Factory in the town | 9 / 7 | 6 | 240 | 3 | 6 | Armoured |
| 41 | Ironclad | industrialisation | Iron; Coal as second; a port | 7 / 7 | 8 | 200 | 3 | 5 | Warship |
| 42 | Battleship | chemistry | Oil; Iron as second; a port | 10 / 9 | 10 | 260 | 4 | 6 | Warship, Ranged |

Strengths are the proposal's (section 3). Arms, service and upkeep are first guesses on the line of the earlier soldiers. A second resource is soft, as in stage one: without it the soldier costs half as much again in arms.

- **Refit lines** now run: ... Musketeer > Rifleman > Infantry; Horseman > Knight > Cavalry > Tank; War Wagon > Tank; Catapult > Trebuchet > Bombard > Field Artillery; Forge Bombard > Field Artillery; War Galley > Frigate > Ironclad > Battleship.
- **Tank** ("Armoured"): rides no horse, so it needs no horse support or Stable and pikes gain nothing against it. It is raised only in a town with a Factory (`TownNeed`); a Cavalry formation refitted to a Tank frees its horse support. Until a people has a Factory, Cavalry is not taken off its raise list (`CanField`).
- **Battleship**: shoots as archers and engines do (any enemy unit within two tiles, no blow in return, cannot take a town). It does not knock down walls; only siege engines do.
- **Elves** field no Field Artillery, as they field no Bombard. Orcs and dwarves field all five; the dwarves' Forge Bombard refits to Field Artillery.
- **Warships refit beside a port.** A ship cannot stand in a town, so a warship may now refit or take replacements lying next to the port of one of its own towns (`CityUnder` in `Forces.cs`). Before this, the War Galley to Frigate refit of stage one could only be ordered where a ship could enter the town itself.
- **Beyond a gateway** where combustion fails, Infantry, Field Artillery and Tank lose their attack bonus as the Rifleman does (`CapabilityCatalog`). The other worlds are locked, so this is not played.
- **Rivals** count the three land soldiers by role as before (`LandFormations`), try Battleship, then Ironclad, then Frigate when they want a warship, and a rival Battleship shoots at what is in reach before it hunts ships (`NavalUnitAI`).
- **Stage three applies**: the new soldiers take a home-town word (not the engine or the ships), are issued arms, and are under-supplied without their first resource.

## Simplified from the proposal

- The Tank asks for one technology (chemistry), not chemistry and industrialisation together: every table and screen reads one technology per soldier. The Factory it needs comes with industrialisation, so in practice both are needed.
- The Battleship "may bombard a coastal town" is the ordinary ranged rule, as above.
- Field Artillery has range 2 like every ranged soldier; nothing is new there.

## Pictures

One SpriteCook sheet in the style of the Rifleman, Cavalry, Bombard and Frigate (`sheets/late-soldiers.png`), cut to `Resources/Visuals/unit-38..42.png` (128 x 128, feet on the bottom edge; `sheets/cut.jpg`). A first sheet came back at a quarter of the size and was used only as the design reference for the second. 52 credits in all, 538 left. Stills only: no walk, attack or guard clips.

Unity is signed out, so the five pictures are also loose files in `ParadigmRealm_Data\Units` of both `BUILDS\0.29`, with a csc-built `Assembly-CSharp.dll`.

## ChatGPT's part (`CHATGPT-ADVICE.txt`)

Read-only review of the plan while the code was being written.

**Taken**
- `CanField` ignored the Factory, so Cavalry would have left the raise list before any Tank could be built.
- A town in a game without national forces could have trained Tanks with no Factory (`BuildReason`).
- Rival Battleships would never have fired: ships are handled before the ranged step of the rivals' unit loop.
- A ranged leader of a stack must shoot alone (`AttackGroup`), or ships beside it are spent by its shot.
- The older naval build path counted only War Galleys and Frigates as guards (`NavalAI`).
- Combustion needs for the three land soldiers beyond a gateway.

**Not taken**
- Requiring a Factory for the refit of Cavalry to Tank as well. Stage one lets a Horseman refit without a Stable; the same rule is kept here. For the owner to judge.
- Timber for the two steel ships: none is asked.
- Its note that a ranged unit attacking an adjacent enemy by moving onto it takes no blow and may keep movement: true of archers since before these stages, and unchanged.

## Checks

- `LateSoldierChecks` (run with `-ruleChecks`): tables, words, refit lines, resources, the Factory, the elves, warships, under-supply. All 13 rule-check sets pass; the stage-one and stage-two checks were brought up to 43 soldiers.
- `-hudShot <folder> -forcesOnly`: 44 probes pass, no exceptions; saves `late-0..2.bmp` and `late-picked.bmp` (copies in `screens/`). Every soldier from 16 to 42 is probed for its own picture.
- Rule checks and screenshots in the built game, not Unity playtesting. Not hand-played.

## Not built, not measured

- The optional soldiers of the proposal (Grenadier, Machine Gun, Slinger, Horse Archer, War Elephant, Camel Rider, Battering Ram, Rocket Artillery, Submarine, Modern Armour, Drone Infantry) and the essential ones the stage did not name (Man-at-Arms, Lancer, Chariot, Mechanised Infantry, Gate Warden).
- Balance. Attack 10 against defence 3 kills in one blow; a town's defenders are tripled, so a Battleship does little to a defended town. No whole games were run.
- Whether new maps always hold Coal and Oil within reach of every people: the balanced placement guarantees copper, iron and horses only.
- Clips for the five.
