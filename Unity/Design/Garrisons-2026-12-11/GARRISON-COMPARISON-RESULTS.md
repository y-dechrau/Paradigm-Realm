# Garrison rules: do rivals suffer? (11 Dec 2026)

Made with `Editor/AiCompareProbe.cs -probeSwitch garrison -probeTurns 150`. "As built" is the game without the garrison rules, "Switched on" is with them.

**Reading:** the rivals are not hurt. Cities in disorder stay at about zero either way (0 to 2.5 city-turns in 150 turns), and citizens, technologies and city counts move by less than the difference between two games. The rivals do leave large cities unguarded a great deal (30 to 110 city-turns each), so they carry the lost content place, but their cities have enough content places to absorb it. Decision taken for the owner: the rule applies to everyone alike, with no exemption for rivals and no new garrison behaviour taught to them. Small differences in gold and where later cities stand are knock-on effects of moods changing which tiles are worked, not a trend.

# Rival behaviour, as built against the feature switched on

4 seeded games of 150 turns, each played twice (seeds 6100, 6137, 6174, 6211). Averages per game. The player is passive and kept at peace.

## Azure Crown: Maritime commerce

| Measure | As built | Switched on | Change |
|---|---:|---:|---:|
| cities | 4.8 | 4.8 | 0 |
| by the coast | 1.8 | 1.8 | 0 |
| by fresh water | 0.5 | 0.5 | 0 |
| hills/mountains beside (avg) | 0.9 | 1.0 | +0.2 |
| open ground beside (avg) | 3.0 | 3.0 | 0 |
| mined resources held | 9.8 | 10.0 | +0.3 |
| sea resources held | 6.5 | 6.8 | +0.3 |
| mounts held | 1.0 | 1.0 | 0 |
| trade-rich resources held | 2.0 | 2.0 | 0 |
| citizens | 60.0 | 58.3 | -1.8 |
| technologies | 15.0 | 15.3 | +0.3 |
| gold | 216.5 | 247.8 | +31.3 |
| soldiers | 11.8 | 11.8 | 0 |
| pacts held | 2.3 | 1.5 | -0.8 |
| trade routes | 1.5 | 2.3 | +0.8 |
| wars begun | 1.8 | 1.8 | 0 |
| turns at war | 62.8 | 62.5 | -0.3 |
| third city by turn | 48.0 | 48.5 | +0.5 |
| city-turns in disorder | 0.0 | 0.0 | 0 |
| city-turns size 6+ with no soldier near | 97.8 | 113.5 | +15.8 |

## Frostpeak Realm: Industry and defence

| Measure | As built | Switched on | Change |
|---|---:|---:|---:|
| cities | 6.8 | 6.8 | 0 |
| by the coast | 1.3 | 1.0 | -0.3 |
| by fresh water | 1.5 | 1.3 | -0.3 |
| hills/mountains beside (avg) | 1.0 | 0.9 | 0 |
| open ground beside (avg) | 2.5 | 2.6 | +0.2 |
| mined resources held | 9.0 | 9.5 | +0.5 |
| sea resources held | 6.3 | 6.3 | 0 |
| mounts held | 1.3 | 1.3 | 0 |
| trade-rich resources held | 2.5 | 2.0 | -0.5 |
| citizens | 50.8 | 51.5 | +0.8 |
| technologies | 11.8 | 11.5 | -0.3 |
| gold | 179.5 | 221.3 | +41.8 |
| soldiers | 23.3 | 24.5 | +1.3 |
| pacts held | 1.5 | 1.5 | 0 |
| trade routes | 0.8 | 0.8 | 0 |
| wars begun | 1.8 | 1.8 | 0 |
| turns at war | 87.5 | 86.0 | -1.5 |
| third city by turn | 37.5 | 37.3 | -0.3 |
| city-turns in disorder | 0.8 | 0.5 | -0.3 |
| city-turns size 6+ with no soldier near | 21.3 | 30.8 | +9.5 |

## Oasis Sultanate: Commercial prosperity

| Measure | As built | Switched on | Change |
|---|---:|---:|---:|
| cities | 4.3 | 4.3 | 0 |
| by the coast | 1.3 | 1.3 | 0 |
| by fresh water | 1.5 | 1.5 | 0 |
| hills/mountains beside (avg) | 0.5 | 0.5 | 0 |
| open ground beside (avg) | 2.6 | 2.6 | 0 |
| mined resources held | 4.5 | 4.5 | 0 |
| sea resources held | 4.8 | 4.8 | 0 |
| mounts held | 0.8 | 0.8 | 0 |
| trade-rich resources held | 1.3 | 1.3 | 0 |
| citizens | 45.3 | 48.0 | +2.8 |
| technologies | 14.0 | 14.3 | +0.3 |
| gold | 261.0 | 189.3 | -71.8 |
| soldiers | 13.0 | 13.0 | 0 |
| pacts held | 2.3 | 1.5 | -0.8 |
| trade routes | 1.3 | 1.3 | 0 |
| wars begun | 1.3 | 1.3 | 0 |
| turns at war | 51.3 | 49.5 | -1.8 |
| third city by turn | 40.0 | 40.0 | 0 |
| city-turns in disorder | 0.0 | 0.0 | 0 |
| city-turns size 6+ with no soldier near | 74.3 | 70.8 | -3.5 |

## Steppe Horde: Mobility and expansion

| Measure | As built | Switched on | Change |
|---|---:|---:|---:|
| cities | 3.8 | 3.8 | 0 |
| by the coast | 1.8 | 2.0 | +0.3 |
| by fresh water | 1.5 | 1.3 | -0.3 |
| hills/mountains beside (avg) | 4.0 | 3.2 | -0.8 |
| open ground beside (avg) | 5.7 | 6.5 | +0.8 |
| mined resources held | 4.0 | 4.0 | 0 |
| sea resources held | 3.8 | 3.5 | -0.3 |
| mounts held | 0.5 | 0.5 | 0 |
| trade-rich resources held | 1.3 | 1.3 | 0 |
| citizens | 30.5 | 30.0 | -0.5 |
| technologies | 10.3 | 10.3 | 0 |
| gold | 108.5 | 157.0 | +48.5 |
| soldiers | 10.5 | 9.8 | -0.8 |
| pacts held | 1.5 | 1.5 | 0 |
| trade routes | 0.3 | 1.0 | +0.8 |
| wars begun | 2.3 | 2.3 | 0 |
| turns at war | 69.0 | 66.0 | -3.0 |
| third city by turn | 35.5 | 35.5 | 0 |
| city-turns in disorder | 1.3 | 2.5 | +1.3 |
| city-turns size 6+ with no soldier near | 38.8 | 56.3 | +17.5 |

## Every city founded

```
seed 6100 off Azure Crown (seat 1): turn 2 Kaito Bay on Grassland, high 0, open 6; turn 28 Azurehold on Mangrove, coast, high 0, open 0; turn 50 Kingsport on Desert, high 0, open 6; turn 62 Bluewater on Savanna, coast, high 0, open 5; turn 86 Crownmere on Dry steppe, high 0, open 6
seed 6100 off Frostpeak Realm (seat 2): turn 2 Sanctum Aurea on Grassland, high 0, open 6; turn 25 Frostpeak on Desert, coast, high 0, open 3; turn 42 Snowhelm on Dry steppe, coast, high 0, open 5; turn 53 Icewater on Mangrove, coast, high 0, open 2; turn 89 Brynjaheim on Desert, high 0, open 6; turn 92 Winterhold on Forest, high 0, open 2
seed 6100 off Oasis Sultanate (seat 3): turn 2 Northmarch on Grassland, high 0, open 6; turn 23 Qasr al-Nur on Mangrove, coast, high 0, open 3; turn 42 Zahirah on River, coast, fresh water, high 0, open 0; turn 44 Palmwell on Mangrove, coast, high 0, open 0
seed 6100 off Steppe Horde (seat 4): turn 2 Kleonia on Grassland, high 0, open 6; turn 21 Temur's Camp on Hills, fresh water, high 4, open 1; turn 38 Grassyurt on River, coast, fresh water, high 0, open 0; turn 44 Windplain on Hills, fresh water, high 5, open 0
seed 6100 ON  Azure Crown (seat 1): turn 2 Kaito Bay on Grassland, high 0, open 6; turn 28 Azurehold on Mangrove, coast, high 0, open 0; turn 50 Kingsport on Desert, high 0, open 6; turn 62 Bluewater on Savanna, coast, high 0, open 5; turn 86 Crownmere on Dry steppe, high 0, open 6
seed 6100 ON  Frostpeak Realm (seat 2): turn 2 Sanctum Aurea on Grassland, high 0, open 6; turn 25 Frostpeak on Desert, coast, high 0, open 3; turn 42 Snowhelm on Dry steppe, coast, high 0, open 5; turn 53 Icewater on Mangrove, coast, high 0, open 2; turn 89 Brynjaheim on Desert, high 0, open 6; turn 92 Winterhold on Forest, high 0, open 2
seed 6100 ON  Oasis Sultanate (seat 3): turn 2 Northmarch on Grassland, high 0, open 6; turn 23 Qasr al-Nur on Mangrove, coast, high 0, open 3; turn 42 Zahirah on River, coast, fresh water, high 0, open 0; turn 44 Palmwell on Mangrove, coast, high 0, open 0
seed 6100 ON  Steppe Horde (seat 4): turn 2 Kleonia on Grassland, high 0, open 6; turn 21 Temur's Camp on Hills, fresh water, high 4, open 1; turn 38 Grassyurt on River, coast, fresh water, high 0, open 0; turn 44 Windplain on Hills, fresh water, high 5, open 0
seed 6137 off Frostpeak Realm (seat 1): turn 2 Northmarch on Grassland, high 0, open 6; turn 24 Frostpeak on Hills, high 3, open 3; turn 37 Snowhelm on Jungle, fresh water, high 0, open 1; turn 43 Icewater on Jungle, high 0, open 2
seed 6137 off Oasis Sultanate (seat 2): turn 2 Sunspire on Grassland, high 0, open 6; turn 23 Zahirah on Savanna, high 0, open 6; turn 38 Palmwell on Jungle, fresh water, high 0, open 2; turn 55 Sandgate on Hills, fresh water, high 4, open 0
seed 6137 off Steppe Horde (seat 3): turn 2 Qasr al-Nur on Grassland, high 1, open 5; turn 22 Temur's Camp on Forest, high 0, open 2; turn 40 Grassyurt on Hills, fresh water, high 3, open 2; turn 44 Windplain on River, fresh water, high 1, open 4
seed 6137 off Azure Crown (seat 4): turn 2 Aurelia on Grassland, high 0, open 6; turn 32 Azurehold on Hills, high 6, open 0; turn 51 Kingsport on Jungle, high 1, open 0; turn 63 Bluewater on Desert, high 3, open 3; turn 68 Crownmere on River, fresh water, high 0, open 1
seed 6137 ON  Frostpeak Realm (seat 1): turn 2 Northmarch on Grassland, high 0, open 6; turn 24 Frostpeak on Hills, high 3, open 3; turn 37 Snowhelm on Jungle, fresh water, high 0, open 1; turn 43 Icewater on Jungle, high 0, open 2
seed 6137 ON  Oasis Sultanate (seat 2): turn 2 Sunspire on Grassland, high 0, open 6; turn 23 Zahirah on Savanna, high 0, open 6; turn 38 Palmwell on Jungle, fresh water, high 0, open 2; turn 55 Sandgate on Hills, fresh water, high 4, open 0
seed 6137 ON  Steppe Horde (seat 3): turn 2 Qasr al-Nur on Grassland, high 1, open 5; turn 22 Temur's Camp on Forest, high 0, open 2; turn 40 Grassyurt on Hills, fresh water, high 3, open 2; turn 44 Windplain on River, fresh water, high 1, open 4
seed 6137 ON  Azure Crown (seat 4): turn 2 Aurelia on Grassland, high 0, open 6; turn 32 Azurehold on Hills, high 6, open 0; turn 51 Kingsport on Jungle, high 1, open 0; turn 63 Bluewater on Desert, high 3, open 3; turn 68 Crownmere on River, fresh water, high 0, open 1
seed 6174 off Oasis Sultanate (seat 1): turn 2 Kaito Bay on Grassland, high 0, open 6; turn 17 Zahirah on Jungle, high 0, open 0; turn 33 Palmwell on Hills, fresh water, high 3, open 0; turn 33 Sandgate on Savanna, coast, high 0, open 1
seed 6174 off Steppe Horde (seat 2): turn 2 Frostpeak on Grassland, high 0, open 5; turn 17 Temur's Camp on Forest, coast, high 0, open 0; turn 32 Grassyurt on Hills, high 2, open 4; turn 42 Windplain on Forest, coast, high 0, open 0; turn 50 Khanbalik on Grassland, fresh water, high 0, open 5; turn 125 Horsewater on Hills, high 6, open 0; turn 126 Blue Sky Ordu on Hills, high 3, open 2
seed 6174 off Azure Crown (seat 3): turn 2 Qasr al-Nur on Grassland, high 0, open 5; turn 21 Azurehold on Dry steppe, coast, high 0, open 5; turn 45 Kingsport on Rocky coastline, coast, high 0, open 2; turn 58 Bluewater on Forest, coast, high 0, open 0; turn 61 Crownmere on Bog, coast, high 0, open 0
seed 6174 off Frostpeak Realm (seat 4): turn 2 Kanto Ba on Grassland, high 0, open 5; turn 20 Snowhelm on Grassland, fresh water, high 1, open 4; turn 32 Icewater on Hills, fresh water, high 5, open 0; turn 41 Brynjaheim on Hills, coast, high 1, open 0; turn 43 Winterhold on Hills, fresh water, high 4, open 1
seed 6174 ON  Oasis Sultanate (seat 1): turn 2 Kaito Bay on Grassland, high 0, open 6; turn 17 Zahirah on Jungle, high 0, open 0; turn 33 Palmwell on Hills, fresh water, high 3, open 0; turn 33 Sandgate on Savanna, coast, high 0, open 1
seed 6174 ON  Steppe Horde (seat 2): turn 2 Frostpeak on Grassland, high 0, open 5; turn 17 Temur's Camp on Forest, coast, high 0, open 0; turn 32 Grassyurt on Hills, high 2, open 4; turn 45 Windplain on Dry steppe, coast, high 0, open 3; turn 50 Khanbalik on Dry steppe, coast, high 0, open 5; turn 123 Horsewater on Arctic forest, high 2, open 0; turn 129 Blue Sky Ordu on Hills, high 4, open 2
seed 6174 ON  Azure Crown (seat 3): turn 2 Qasr al-Nur on Grassland, high 0, open 5; turn 21 Azurehold on Dry steppe, coast, high 0, open 5; turn 47 Kingsport on Rocky coastline, coast, high 1, open 0; turn 55 Bluewater on Bog, coast, high 0, open 0; turn 59 Crownmere on Hills, coast, high 2, open 1
seed 6174 ON  Frostpeak Realm (seat 4): turn 2 Kanto Ba on Grassland, high 0, open 5; turn 20 Snowhelm on Grassland, fresh water, high 1, open 4; turn 31 Icewater on Hills, fresh water, high 4, open 0; turn 43 Brynjaheim on Hills, high 4, open 2; turn 46 Winterhold on Desolate wasteland, high 0, open 6
seed 6211 off Steppe Horde (seat 1): turn 2 Aurelia on Grassland, high 0, open 6; turn 19 Temur's Camp on Desert, coast, high 1, open 3; turn 32 Grassyurt on Forest, coast, high 0, open 1; turn 53 Windplain on Forest, coast, high 0, open 0; turn 56 Khanbalik on Rocky coastline, coast, high 1, open 1; turn 102 Horsewater on Hills, high 6, open 0
seed 6211 off Azure Crown (seat 2): turn 2 Sanctum Aurea on Grassland, high 0, open 6; turn 24 Azurehold on Grassland, high 0, open 6; turn 46 Kingsport on Forest, fresh water, high 0, open 1; turn 69 Bluewater on Bog, coast, high 0, open 0; turn 70 Crownmere on Hills, high 5, open 0
seed 6211 off Frostpeak Realm (seat 3): turn 2 Lionmarch on Grassland, high 0, open 6; turn 24 Frostpeak on Hills, high 4, open 2; turn 39 Snowhelm on Savanna, fresh water, high 2, open 1; turn 61 Icewater on Hills, fresh water, high 5, open 0; turn 74 Brynjaheim on Savanna, coast, high 0, open 4
seed 6211 off Oasis Sultanate (seat 4): turn 2 Kleonia on Grassland, high 0, open 6; turn 25 Qasr al-Nur on Grassland, high 1, open 5; turn 47 Zahirah on River, fresh water, high 0, open 2; turn 60 Palmwell on Savanna, coast, fresh water, high 0, open 2; turn 65 Sandgate on Jungle, high 1, open 0
seed 6211 ON  Steppe Horde (seat 1): turn 2 Aurelia on Grassland, high 0, open 6; turn 19 Temur's Camp on Desert, coast, high 1, open 3; turn 32 Grassyurt on Forest, coast, high 0, open 1; turn 53 Windplain on Forest, coast, high 0, open 0; turn 56 Khanbalik on Rocky coastline, coast, high 1, open 1; turn 110 Horsewater on Hills, high 6, open 0
seed 6211 ON  Azure Crown (seat 2): turn 2 Sanctum Aurea on Grassland, high 0, open 6; turn 24 Azurehold on Grassland, high 0, open 6; turn 46 Kingsport on Forest, fresh water, high 0, open 1; turn 69 Bluewater on Bog, coast, high 0, open 0; turn 70 Crownmere on Hills, high 5, open 0
seed 6211 ON  Frostpeak Realm (seat 3): turn 2 Lionmarch on Grassland, high 0, open 6; turn 24 Frostpeak on Hills, high 4, open 2; turn 39 Snowhelm on Savanna, fresh water, high 2, open 1; turn 61 Icewater on Hills, fresh water, high 5, open 0; turn 74 Brynjaheim on Savanna, coast, high 0, open 4
seed 6211 ON  Oasis Sultanate (seat 4): turn 2 Kleonia on Grassland, high 0, open 6; turn 25 Qasr al-Nur on Grassland, high 1, open 5; turn 47 Zahirah on River, fresh water, high 0, open 2; turn 60 Palmwell on Savanna, coast, fresh water, high 0, open 2; turn 65 Sandgate on Jungle, high 1, open 0
```
