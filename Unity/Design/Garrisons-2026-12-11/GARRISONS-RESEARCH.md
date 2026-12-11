# Soldiers, garrisons and city mood: research and rules

Written 11 December 2026. The rules in the last section are in the game (`Garrison.cs`), on for new and loaded games. Not hand-played.

## What other games do

Numbers marked (V) were confirmed in a source during the research. Those marked (M) are from memory only, and (C) means sources disagree. Several wikis refused to load.

**Civilization I and II**
- Martial law: under Anarchy, Despotism, Monarchy and Communism each military unit in a city makes one unhappy citizen content, up to 3 units (V). Some sources say Communism calms 2 per unit (C).
- Republic and Democracy have no martial law (V), and military units away from home make citizens unhappy (V). Freeciv, which follows Civilization II, charges 1 unhappy per aggressive unit beyond the first under Republic and 2 per unit under Democracy (V).

**Civilization III**
- Units that count as military police per city: Despotism 2, Monarchy 3, Communism 4, Republic 0, Democracy 0 (V).
- War weariness is absent under the authoritarian governments and high under Democracy (V).

**Civilization IV**
- A city with no military unit is unhappy: "We fear for our safety" (V). About 1 unhappy at small sizes and 2 at larger ones (M).
- Hereditary Rule: +1 happiness per military unit in the city (V).
- Police State halves war weariness (V).

**Civilization V and VI**
- V: Oligarchy removes upkeep for garrisoned units (V); Military Caste gives +1 happiness and +2 culture per garrisoned city (V).
- VI: Limitanei gives +2 loyalty and Retainers +1 amenity in a city with a garrison (V). Occupied cities lose loyalty each turn and a garrison offsets it (C on the figure).

**Alpha Centauri**
- Each police unit turns one drone back into a worker, up to a limit set by the society's Police rating; at very low ratings units abroad create drones (V).

**Others**
- Humankind: a Garrison district gives +5 stability (V).
- Europa Universalis IV: troops in a province lower unrest, capped at -5 (V).
- Stellaris: martial law adds soldier jobs and stability at a cost to output (V, 2020 figures).
- Rome: Total War: the garrison's public order bonus depends on soldiers as a share of population, capped at 80% (V, player test).
- Master of Magic, Master of Orion II: not confirmed. FreeCol, Imperator and Victoria: not researched.

**History, in brief (general knowledge, not sourced):** garrisons reassured frontier towns and fed local markets, but billeting was a lasting grievance (the Quartering Acts, the dragonnades). Occupation garrisons held down revolt at a cost. Republics distrusted standing armies at home; autocracies leaned on them.

## The common pattern

1. A city with no defender is uneasy. Small effect, growing with size.
2. A garrison suppresses disorder; it does not create happiness. The effect is always capped, strongest under authoritarian rule and absent under free governments.
3. Free governments pay for troops abroad instead.
4. A conquered city needs holding.
5. It is never free: upkeep, and soldiers tied down away from the front.

## What the game did before

- A captured city lost 3 content places while occupied.
- War exhaustion cost up to 4 content places everywhere.
- Under Democracy, soldiers fighting on an enemy's land cost 2 content places in every city.
- Soldiers on their own land paid half upkeep, and the capital kept one soldier free.
- Soldiers in or near a city had no effect on its mood.

## Rules now in the game

All numbers are in `GarrisonRules`. A "soldier" is any land unit that can fight; ships do not count.

| Rule | Effect |
|---|---|
| **Unguarded city** | A city of size 6 or more with no soldier in it or within 2 tiles loses 1 content place; size 13 or more loses 2. |
| **Garrison keeps order** | Each soldier standing in the city keeps 1 citizen content, up to a limit by government: Tribal rule 2, Monarchy 3, Collectivism 3, Republic 0, Democracy 0. Never more than half the city's size. |
| **Holding a captured city** | Under any government, each soldier in an occupied city gives back 1 of its 3 lost places, up to 2. Those soldiers are not counted again for keeping order. |

- A garrison never makes anyone happy. Content places beyond the number of working citizens do nothing, so in a city with nobody unhappy a garrison changes nothing.
- Troops abroad were already covered (war exhaustion; the Democracy rule), so nothing was added there.
- The city screen's "Why?" panel lists each effect and suggests stationing a soldier where it would help.
- Nothing is saved; older saves load unchanged and get the rules.

## Open points

- Rivals are not taught to garrison for mood. Whether the unguarded-city rule hurts them is measured with `Editor/AiCompareProbe.cs -probeSwitch garrison`; see `GARRISON-COMPARISON-RESULTS.md` beside this one. Result (4 games of 150 turns): rivals are not hurt (disorder stays near zero), so the rule applies to everyone alike.
- Numbers are first guesses in line with the genre, not tuned.

## Sources

- Civilization II mechanics: https://lparchive.org/Civilization-2/Update%2002
- Civilization I manual: https://www.civfanatics.com/civ1/manual/civ1_man.htm
- Freeciv manual, governments: https://tecfa.unige.ch/guides/games/freeciv/manual/game-11.html
- Civilization III governments: https://civfanatics.com/civ3/civilopedia/governments/
- Civilization IV civics: https://civfanatics.com/civ4/strategy/introductory/a-guide-to-civics/
- Civilization V Autocracy: https://www.carlsguides.com/strategy/civilization5/ideology/autocracy.php
- Civilization VI Limitanei: https://www.civilopedia.net/rise-and-fall/governments/policy_limitanei
- Civilization VI loyalty guide: https://forums.civfanatics.com/resources/civ-vi-loyalty-guide.27114
- Alpha Centauri drones: https://lilura1.blogspot.com/2022/03/Drones-SMAC-Sid-Meiers-Alpha-Centauri.html
- Humankind Garrison district: https://humankind-encyclopedia.games2gether.com/en-us/city/game-content/districts/District_Extension_Base_Military
- Europa Universalis IV developer diary, 12 June 2018: https://admin-forum.paradoxplaza.com/forum/developer-diary/eu4-development-diary-12th-of-june-2018.1104798/page-4
- Stellaris martial law: https://steamcommunity.com/app/281990/discussions/0/3825286048537309359
- Rome: Total War garrison test: https://forums.totalwar.org/vb/showthread.php/44476-Garrison-Effects/page2
