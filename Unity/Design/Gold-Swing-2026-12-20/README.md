# Gold a turn swinging between -1 and +87 (20 December 2026)

Owner question: "why does the gold per turn fluctuate between -1 and +87 in one turn?"

Found by replaying the owner's autosave (turn 120) in the real build with `-goldProbe` (GoldProbe.cs). Before the fix the budget read, turn after turn: +84, -9, +97, -10, +100. City gold went 188, 97, 206, 99, 210.

Cause: every automatically run town chose its focus from one reading of the budget. When the budget was under nought they all turned to Commerce in the same turn; the budget then stood far above nought, so next turn they all turned back to shields or growth; and so on for ever. The rivals' towns used the same rule.

Fix (`World.ManagedFocus`, CityCare.cs): each town is asked in turn against the budget as it stands that moment, so only as many towns go to Commerce as are needed, and a town on Commerce leaves it only if the budget would still hold 3 gold without it.

After (`after-fix.txt`): +4, +3, +5, +10, -2, +8, +8, +2 over eight turns.

The +87 on the top bar against +88 on the Forces page is not a second formula: both read the same budget; the top bar refreshes every 0.3 seconds, and one more gold of upkeep or income had changed between the two screens.

Also seen in that save, not changed: 10 of the 11 towns are not joined to the capital (each keeps half its Trade).
