# The playable tutorial (28 Dec 2026)

Owner order: "please create a full tutorial that can be played selected from the main game menu".

## What was built

**Tutorial** stands first on the main menu. It opens a page with nine chapters, each a few minutes long, with a mark on those already finished:

1. The map - 2. Your first town - 3. Workers and the land - 4. Knowledge and ages - 5. Exploring - 6. Soldiers and danger - 7. A growing realm - 8. Neighbours and faith - 9. Winning and carrying on

- Each step asks for one thing and moves on when it has been done. A gold ring shows where to press, on the map or on a button.
- "Do it for me" does the step; "Show me" moves the map to the place; "Start chapter again" and "Chapters" are always there.
- Under a full page (town, research, military and so on) the page is drawn a little smaller and the lesson stands in a strip below it, so it covers nothing.
- At the end: start a new game, go on in the tutorial's own small land, or return to the menu.

## How it works

| File | What it holds |
|---|---|
| `TutorialWorld.cs` | The small country, made afresh for each chapter from fixed starting positions. No chapter depends on the one before. |
| `TutorialGame.cs` | The chapters. A step has words, what to do, `done` (when it counts), `act` (does it), `rings` (what to point at), `begin`, `allow` (what may open by itself) and `mend` (other words when something must be put right first). |
| `TutorialGameUI.cs` | Starting, leaving and keeping; each frame's check; rings, panel, strip, the tutorial's own game menu and the chapter page. |
| `TutorialGameChecks.cs` | The checks. |

Rules to keep:

- **A game paused at the menu is held whole in memory (`tutKept`) and put back on leaving.** The tutorial is never saved and never autosaves. `TutDrop` runs in `StartGame` and `LoadFile`, so no other game inherits its state.
- **A question that waits for a yes must be dropped when the world changes: add any new one to `TutAsksClear`.**
- **Anything new that opens by itself must stay closed while `tutorialGame` is true**, or ask `TutAllows("...")`.
- A new thing to point at: `TutMark("key", rect)` where the button is drawn. Inside a scrolled list or an area, pass where its first point stands and the part that shows.
- Finished chapters: PlayerPrefs `RealmTutorialGame`. The 23 short lessons over an ordinary game (`Tutorial.cs`) are separate and unchanged.

## Changed for every game

- Esc now closes the town page, as it does every other page. It used to open the game menu over the town.
- The small line on a unit's card (rank, victories, gear) no longer runs past the card's edge.
- The main menu's other buttons stand a little closer together to make room.

## ChatGPT

Advised first (`chatgpt-advice.txt`): fixed starting positions instead of mending any state, guarded saving, restart throughout - taken. Its advice to drop the automatic doing of steps was not taken: a stuck newcomer needs it, but it now counts only if the step has truly been done. It then reviewed the code twice (`chatgpt-review.txt`, `chatgpt-review-2.txt`): seven findings and three smaller ones, all right and all mended. The most serious: losing every unit in a lesson left the tutorial by a side door and mixed it with the paused game.

## Checks

- `-ruleChecks <folder> -only tutorial`: every chapter played through by each step's own work, no step done before it is asked for, the land sound and fit to save, the review's cases. All 26 rule sets pass.
- `-hudShot <folder> -tutorialGameOnly [-chapters 1,2]`: every step played with real mouse and key presses at the rings, and photographed. All nine chapters at 1600x900, chapters 4 and 6 also at 1280x800.
- Long checks: only the known outdated line fails ("grassland is painted in many tones (45)").
- `-hudShot <folder> -setupOnly`: two failures (a Scout seeing a rival's town; an orc game's look), the same in the version installed before this one.

Not played by hand by a person.
