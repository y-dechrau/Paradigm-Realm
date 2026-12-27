# The strip's button to another world (27 December 2026)

Owner, with a picture of the strip "In the home world [Stonehold Deeps]": "selecting the button for the stonehold deeps doesnt take the
player to the other world".

**The cause.** The map reads the mouse before the strip is drawn and takes every press that `BuildHudRects` has not marked as part of the
interface. The strip was marked only while another world was on the map, so "Home world" worked and the button at home never got its press.
The strip also rises when the tile card under it grows, and its mark did not rise with it.

**The change.** `RealmBannerRect` (`RealmsUI.cs`) is the strip's one place, for drawing and for marking. The strip holds still, and the
tile card stays small, while the pointer is on the strip, so that it cannot move away from under the pointer. In the world editor a press
on the strip no longer edits the tile beneath.

**The rule for later work.** Anything drawn over the map that can be pressed must be in `BuildHudRects`, at the place where it is drawn.

**ChatGPT's review** (`CHATGPT-REVIEW.txt`): cause and fix right. Taken: the editor (its advice was to hide the strip there; the press is
kept for the button instead). Not changed: the grown part of the tile card lets presses through to the map; marking it would make the card
shrink under the pointer.

**Checks.** `WorldStripChecks` (in `-ruleChecks`) fails with the old marking and passes now. `-hudShot <folder> -realmMenuOnly` presses the
button there and back with real mouse events; **not yet run**, because the owner's game was open. Not hand-played.
