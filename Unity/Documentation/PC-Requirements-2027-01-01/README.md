# What a Huge map with 10 civilisations asks of a PC (1 Jan 2027)

Owner's question. Measured with version 0.29: a Huge globe (144 by 153 hexagons), ten civilisations at home and four demon peoples in the Infernal Depths, played by a simple bot, seed 4711, nobody at the screen.

## Measured

Owner's PC: Intel Core 7 240H, 16 GB, RTX 5060 laptop, window 1920 x 1080.

| | This PC | Same PC held to 4 processor threads and its built-in Intel graphics (Direct3D 11) |
|---|---|---|
| End Turn, turn 200, on screen | not measured | 2.7 to 3.3 s |
| End Turn, turn 100, on screen | 1.2 to 1.8 s | not measured |
| Frames a second, close / middle / far zoom | 144-154 / 82-105 / 51-59 | 60-84 / 55-71 / 39-43 |
| Memory in use, at most | 1.2 GB | 1.5 GB |
| Graphics memory | about 0.4 GB | shared with the PC's memory |

Rules of a turn alone, average of 25 turns (no window):

- turn 25: 98 ms, slowest 189 ms; towns 15, units 51
- turn 50: 188 ms, slowest 346 ms; towns 34, units 120
- turn 75: 559 ms, slowest 1041 ms; towns 64, units 232
- turn 100: 1180 ms, slowest 1399 ms; towns 105, units 375
- turn 125: 1214 ms, slowest 1684 ms; towns 118, units 450
- turn 150: 1903 ms, slowest 2274 ms; towns 132, units 491
- turn 175: 2196 ms, slowest 2531 ms; towns 142, units 538
- turn 200: 2518 ms, slowest 3075 ms; towns 148, units 531
- turn 225: 2684 ms, slowest 3478 ms; towns 153, units 561
- turn 250: 2988 ms, slowest 3499 ms; towns 157, units 529
- turn 251: 2983 ms, slowest 3499 ms; towns 157, units 544

The game takes 0.54 GB on disk; one save of this game is about 72 MB, and the automatic saves with their copies come to about 450 MB.

## Proposed

| | Minimum | Recommended |
|---|---|---|
| Windows | 10 or 11, 64-bit | 11, 64-bit |
| Processor | 4 cores, about 3 GHz | 6 cores or more, 4.5 GHz or faster |
| Memory | 8 GB | 16 GB |
| Graphics | built-in graphics with Direct3D 11 | any dedicated card with 2 GB |
| Disk | 2 GB free | SSD, 3 GB free |

**The processor's speed on one core decides the length of a turn**; more cores and a better graphics card do not shorten it. The minimum is an estimate: no older PC was tested, and holding this one to 4 threads does not slow its cores. An older processor at half the speed would take about 5 to 7 s a turn by turn 200.

The measuring tool is not in the project.
