# River shapes asked for by several threads (27 December 2026)

Owner's order: "Fix it", of a fault found on 26 December while the gateways were being photographed.

**The fault.** The grass and sand of the map are painted on worker threads. A tile with a river asks `PixelArt.HexRiver` for the river's
shape there, while the map itself (and other workers) may be asking for another. Finished shapes were kept in one plain `Dictionary`,
which is not made for that: two additions at once damaged it ("A concurrent update was performed on this collection and corrupted its
state"), and a damaged list can go on failing until the game is restarted. In the test runs the ground of the tiles concerned was not
repainted and the error was logged fourteen times in two runs. The other shared part, `flowAlong`, had been made one to a thread on 24 December; the
list had been missed.

**The change.** The list is a `ConcurrentDictionary`; a shape painted twice at the same moment is kept once (`GetOrAdd`). Nothing drawn
is different, no rule or save is touched.

**The rule for later work.** Whatever a painter on a worker thread reaches (`SandGroundMap`, `SeaGroundMap`, `RiverGroundMap`,
`FarmFieldsMap`, `HillReliefMap`, `BorderGroundMap`, `OldRoadMap`) must own its data, be read-only, or be made for several threads.

**A second case, found by ChatGPT.** The painters took the colours of the world on screen at that moment (`PixelArt.Skin`), not of the
world their tile was asked for in, so a change of world in the middle of a job could mix two palettes in one tile. Such pictures are
thrown away when the world changes, so it is not known to have been seen. `SkinTone` is now told the skin (`Site.skin`).

**The check.** `FarmFieldsChecks.RiverShapesTogether` (in `-ruleChecks` and `-fullChecks`): eight threads ask for the same six hundred new
shapes in step. With the old list it fails with the very error above; with the new one it passes.
`FarmFieldsChecks` also paints grass, sand and sea for one world while another is on screen; this fails with the old code too.

**ChatGPT's review** (`CHATGPT-REVIEW.txt`): the river fix right and complete. Taken: the colours above; new shapes at every run of the
check; one time limit for all its threads. Its point that the broken list could now and then pass by luck stands: the check failed on it
in the one run made, but threads cannot be made to clash for certain.

Checked with csc-built engine checks only. Not hand-played.
