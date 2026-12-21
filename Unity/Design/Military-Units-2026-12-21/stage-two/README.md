# Soldiers, stage two: the races fight in their own way (21 December 2026)

Owner order: "Build stage two" (section 7 of the proposal in the folder above: the three tables of section 4, beasts,
promotion of elites, what each race lacks). Rules in `Unity/Assets/Scripts/RaceSoldiers.cs`.

Applies to the elf, orc and dwarf peoples of the home map (`World.RaceOf`). The kingdoms and the peoples of the locked
worlds are unchanged. No save version change; the fourteen soldiers are appended as numbers 24 to 37.

## What each race has

| No | Soldier | In place of | Att/Def/Moves | Needs | Its own rule |
|---|---|---|---|---|---|
| 24 | Greenwood Bow (elf) | Archer, Crossbowman | 2/1/4, ranged | Archery; a town with 3 woodland tiles | +1 strength standing in woodland |
| 25 | Stag Rider (elf) | Horseman, Knight, Cavalry | 3/2/6 | The Wheel; a pasture on Deer joined to the capital (2 formations each); no Stable | woods cost no extra movement |
| 26 | Wild Hunt (elf) | none | 5/2/6 | Chivalry; only as the refit of an Elite Stag Rider; one for every three towns | +2 attack against a wounded enemy |
| 27 | Mist-Singer (elf) | Medic | town-trained | Medicine; Gardens | heals as a Medic, 1 more inside your borders |
| 28 | Warband (orc) | Warrior, Swordsman | 2/1/4 | Stone Tools; 25 arms, 1 service | +1 attack with another of your soldiers on its tile |
| 29 | Wolf Rider (orc) | Horseman | 3/1/6 | The Wheel; a Kennel in its town (2 formations each); no horses | hills and woods cost no extra movement |
| 30 | Berserker (orc) | none | 4/1/4 | Bronze Working; only as the refit of an Elite Warband | +2 attack below half health; gains nothing from fortifying |
| 31 | Arena Champion (orc) | none | 5/3/4 | Feudalism; Iron; a Colosseum in its town, one champion for each | none |
| 32 | War Drummer (orc) | Medic | town-trained | Mysticism; Temple | your soldiers on its tile attack at +1 (a second drummer adds nothing) |
| 33 | Hearthguard (dwarf) | Swordsman | 3/4/3 | Mathematics; Iron; Workshop | +1 more defence when fortified |
| 34 | Sapper (dwarf) | none | 2/2/3 | Mathematics; a mine in its town's land | 3 turns running beside a walled enemy town bring the walls down |
| 35 | War Wagon (dwarf) | Horseman, Knight, Cavalry | 3/4/3, ranged | Mathematics; Iron; 10 timber | +2 defence against riders; not a rider itself |
| 36 | Forge Bombard (dwarf) | Trebuchet, Bombard | 5/2/3, siege, ranged | Engineering; Iron; Workshop | none |
| 37 | Runesmith (dwarf) | Medic | town-trained | Medicine; Workshop and University | soldiers on its tile have unworn arms of good make; heals as a Medic |

New building: the **Kennel** (49, The Wheel, 40 shields, orc towns only).

**What each race lacks:** elves no Bombard; orcs no Crossbowman; dwarves no rider of any kind.
Elf soldiers cost 1 more service and arrive as Veterans. The orcs' first soldier and their emergency levy are a Warband.

## Decisions taken for the owner (say if any should change)

1. **A race may lack units.** The proposal left this open; stage two cannot be built without it.
2. **A people keeps the common soldier that its own written unit replaces.** Ten peoples have one on a swapped soldier
   (for example the Thornhunt Clans' Stag Lancer on the Horseman): they keep it and so still need horses and a Stable for it.
3. **"Arena Champion", not "Ring Champion":** the Karrag people already have a unit of that name.
4. **Elites need Elite rank (two promotions).** Elf soldiers arrive as Veterans, so Veteran would have made every Stag
   Rider a Wild Hunt at once.
5. **Simplified from the proposal:** the Mist-Singer hides nothing; the Wild Hunt has no extra sight or first strike;
   the orcs simply have no Crossbowman (the proposal said one age late, and Field Artillery is not in the game yet);
   the dwarves' slowness applies to their own soldiers (3 moves), not to the common ones they still raise;
   the elves' extra service is on their own soldiers only.
6. Wolf Riders come from a Kennel, not from dens, because the owner said no to hunting rewards.

## ChatGPT (read-only)

Its full answer is in `CHATGPT-ADVICE.txt`.

**Taken:** a race reason is given before the technology reason (a kingdom asking for a race soldier would have crashed the
page); the orcs' first soldier and emergency levy; "rides horses" separated from "is a rider in battle"; towns that cannot
raise a soldier are no longer picked for it (player's list and rivals); refits asked of the unit, not its type, so an
elite refit is possible and never retires its parent; a healer rule (`IsHealer`) for the gateway expedition and limits;
the name clash; elite rank raised; drummers do not stack; rivals' Stable priority only where riders can be raised, and a
Kennel priority for orcs; pictures refused to the species stand-ins so each soldier shows its own.

**Not taken:** it advised leaving out the Sapper, the champion and the Runesmith. They are built in simple form because
the owner asked for the whole stage. It advised an owner-aware service function for the elves; the surcharge is in the
table of their own soldiers instead. It wanted the Forge Bombard kept apart from the Trebuchet; the dwarves have the one
engine in place of both.

## Pictures

Three SpriteCook sheets in the style of each race's existing units and one icon (`sheets/`), cut to
`Resources/Visuals/unit-24..37.png` and `UI/CityIcons/icon-49.png`. 74 credits, 590 left. Stills only: no walk or attack
clips. Unity is signed out, so the fifteen pictures are loose files in `ParadigmRealm_Data\Units` and `\CityIcons` of
both `BUILDS\0.29` with a csc-built DLL.

## Checked

- `-ruleChecks`: 11 sets pass, 0 fail, including the new "race soldiers" set (`RaceSoldierChecks.cs`) and stage one's.
- `-hudShot -forcesOnly` on a private copy: exit 0, no exceptions, 29 probes pass, none fail. `screens/` shows the page
  as an elf, an orc and a dwarf people see it.

**Not checked:** the Mist-Singer's extra healing, the elves' Veteran arrival and the movement rules are written but have
no check. Rivals of these races train no healer of their own yet (they no longer train the Medic). No whole game was
played, by hand or by machine, so balance is unmeasured. These are rule checks inside the built game, not Unity playtesting.
