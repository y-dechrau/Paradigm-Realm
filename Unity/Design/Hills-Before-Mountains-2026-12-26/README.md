# Hills before mountains (26 Dec 2026; drawing only)

Owner: "the hill sprite where it blends into the mountain sprite you can see that the small trees on the mountin get unnaturally obscurred by the hill. please fix this".

**Cause.** The map is drawn row by row from the back. Since 17 Dec hills climbed towards a joined range, and a hill's land is a raised picture that comes up over the tile behind it; so the hills in front were drawn across the foot of the mountain picture, where its pines stand, and ended there in a scalloped edge (`before.png`, taken in the dark of unseen land).

**Now** (`HillRelief.cs`, `HillReliefMap.cs`): no painted mountain or volcano is high ground to a hill. It is a place the land runs down to (`Site.peak`): a hill has no height within 38 of the mountain's middle and its whole height from 61 (`PeakClear`, `PeakFull`), 24 nearer behind the mountain, where it is drawn first and covers nothing. It depends only on the distance to the mountain, so two hills beside it still meet without a step. **`PeakFull` must stay at 61 or less** (ChatGPT's review): further, a hill two tiles off would have to know of the mountain.

Wooded hills' own trees may still stand before a mountain, as trees nearer to the eye do. The Depths' magma ground is unchanged.

Checks: `HillReliefChecks` (the same rule as the map, and no hill over a mountain's foot); `-hudShot <folder> -hillPeakOnly` (`HillPeakShot.cs`). Not hand-played.
