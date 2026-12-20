# Towns supply the soldiers (20 December 2026)

Owner order: raising soldiers must be linked to population; the towns offered for a formation depend on the town's quality (older, larger towns raise more); a hard national limit tied to economy, soldiers and civilian mood; soldiers in a town steady it, but taking too many of its people costs it mood.

Designed with ChatGPT (its answer: `chatgpt-design.md`). Rules in `Assets/Scripts/Muster.cs`; every number in `MusterRules`.

## The rules as built
- One currency, the existing service point (Warrior 1, Horseman 2, warship 3).
- **Town muster**: 1, +1 for every two citizens, +1 once Established (25 turns), +1 with a Barracks; never more than the town's size; the capital at least 2. A town in disorder or under occupation gives nobody.
- **Home town**: a formation is raised at a town and stays on that town's count for life, wherever it marches (`Unit.homeCity`, already saved). A death or disbanding frees the place at once.
- **Hard limit** for new soldiers: the population's service capacity (unchanged) less 1 for every two unhappy citizens in the realm, less the gold lost each turn beyond what a tenth of the treasury covers; never below 2. It only blocks new orders. Nobody is disbanded. A realm with a town and no soldier may always raise one Warrior.
- **Conscription**: a town bears one service point for every 3 citizens (every 2 when mobilised); each 2 points beyond that cost it 1 content place. The garrison rules of 7 December are unchanged, so soldiers standing in a town still keep it quiet.
- **Rivals** use the same rules: they raise where a town can give the soldiers at least cost to its mood, and refit when no town can.
- **Older saves** (version 48 to 49): soldiers are shared out once among the towns so that no town is pressed if another can take them. Soldiers with no home town take the nearest town with room.

## The screen
Military > Forces: the service meter shows the hard limit (hover for population, unrest, treasury). "Choose town" and each order's "Town" button open a list of every town, best first, with what it can spare, what raising there would cost it, or exactly why it cannot (`town-picker.jpg`). The town's Why? list has a line for conscription.

## Taken from ChatGPT, and not
Taken: the muster formula, home towns counted wherever the unit is, the two deductions from the limit, never disbanding, the emergency Warrior, the conscription formula, the rivals' fallback to refits, the town list in place of the cycling button.
Not taken: refits counted against the home town (left national only); a mood and economy line printed on the meter (it is in the hover text, to keep the panel uncrowded); mobilising rivals only when it opens a real option, and redirecting stranded rival orders (left as they were); its before-and-after comparison over many seeded games (the owner's rule is no long automated runs unless asked). Casualty grief, recruit pools and road requirements were set aside by both of us.

## Checked
`ForcesChecks` scenarios 8 to 12 (muster, home, limit, emergency levy, rivals over 40 turns, older saves), run inside the built game with `-ruleChecks`: pass. The owner's turn-120 save: `owner-save-turn-120.txt`. Not checked: Unity's own test run, a full played game, long-run balance of the rivals.
