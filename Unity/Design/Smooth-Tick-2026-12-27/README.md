# A smooth tick (27 Dec 2026; drawing only)

The owner: "the tick in the technology UI is too blocky and doesnt match the new aesthetic, please change". `KitTick` (`UiKit.cs`) was built
of small squares. It is now one pen stroke, fine at its ends, painted once with soft edges and tinted. Every page that uses `KitTick` has
it: technology information, city ledger, choice rows and cards, the editor. The arrows (`KitArrow`) are still built of squares.

Checked: `-hudShot <folder> -realmOnly`, 60 of 60 probes, with new pictures `tech-6-ticks` and `tech-7-ticks-leads-to`; `-ruleChecks` 22 of 22.
ChatGPT reviewed: both points taken (the editor's tick centred in its box; the test can no longer pass on a tick made earlier).
Not hand-played.
