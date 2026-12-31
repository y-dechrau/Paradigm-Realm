# The First Peoples through the ages, on their thrones, and two more of them (30 Dec 2026)

Owner: "Each one of these peoples picture should change to match the current technological age. also add a custom civ option"; "model these characters into their individual thrones ready for the diplomacy screen"; "make 2 more Caucasian civs with all the same steps". ChatGPT advised on the designs and reviewed the code.

## Built

- **A portrait for each age.** `Look/leader-<id>-e1..e5.png` (Classical to Dimensional), 300 x 400; the Dawn Age keeps `leader-<id>.png`. Same face, same keepsake, new clothes and view. `Portrait(id, era)` falls back an age at a time when one is missing.
- **Where they are seen.** Everywhere a rival's face is drawn (Court, council, calls, land talks). The player's own leader stands at the head of State of the Realm, a card shows the new picture when the player's people reach an age (`AgeFaces.cs`), and the History and lore page has a strip of all six.
- **Create your own** on the First Peoples page: their faces only, own town names (`FirstPeoples.OwnTowns`), other First Peoples as the first rivals, and nobody else wearing the chosen face.
- **Thrones.** `Look/court-<id>-e0..e5.jpg` (all six ages since 31 Dec), 776 x 560, cut to one size so `CourtPaintings.Throne` serves all: Ennu between reed floats, Othrek in a breach of flint-faced slabs, Sennavi across a canoe hung with debt cords, Dorrun among basalt columns of water, Kelsha in a half-carved stump, Irroven on a travelling saddle, Maerit under her lamps, Tovrak on the rim of the ninth well. The Modern and Dimensional Ages followed on 31 Dec (below). A custom people sits on the seat of the leader whose face it wears.
- **Two more peoples, rules and story only**: Underspan Folk (168, Heska Last-Across) and Honeyoak Steads (169, Orven Softword). **Their pictures were painted and added on 31 Dec (below).** A First People without its Dawn portrait is not offered and is never dealt as a rival. Eleven cards fit on the page.
- The strength figure in the Court no longer touches the line beside it.

## The last two ages (31 Dec 2026)

Twenty thrones, Modern and Dimensional, for all ten leaders: five sheets, 35 SpriteCook credits, 6,982 left; downloaded with the owner's yes. `thrones-modern.jpg`, `thrones-dimensional.jpg` (Ennu, Othrek, Sennavi, Dorrun / Kelsha, Irroven, Maerit, Tovrak / Heska, Orven), `late-thrones-in-court.jpg` the game's screens. Each is an edit of the Industrial sheet, clothes from the portrait sheet of the age. Sheets: Modern `f83f9a14`, `ae80be6a`; Dimensional `01adaa3f`, `c6ea82eb`; Heska and Orven `189e3bf8`. ChatGPT's seven points were put in the orders (a river station, not flood control; the breach; two cords; enclosed flames; all eight cups; the crooked footrest; a hollow for the one not yet come). Its look at the results: keep nineteen. Ennu's Dimensional seat first came out as a silver boat; repainted with the two reed floats on the owner's order (sheet `55e94dd5`, only its top left panel is used; 7 credits, 6,975 left). Nobody falls back to the portrait in the Court now; the code still can, for a people without thrones.

## The two new peoples painted (31 Dec 2026)

Twelve portraits and eight thrones (Dawn to Industrial), five sheets, 35 SpriteCook credits, 7,017 left; downloaded with the owner's yes. `heska-and-orven.jpg` shows them all, `heska-and-orven-in-the-game.jpg` the game's screens ("White Hollow" there is the test's stand-in rival). Sheets: portraits `76f026d8`, `8f3cf148`, `f20fd8f1`, thrones `f1b2a4a8`, `02dc500c`. Cut as the others, but Orven's portraits begin at 62 of 1024 so that both arms show. ChatGPT looked at all of them: nothing worth repainting.

The plan they were painted to:

Four panels to a sheet, two leaders by two ages: three sheets of portraits and two of thrones (Dawn to Industrial), 7 credits each, 35 in all, 42 with thrones for the last two ages. Thrones of the last two ages for the eight older leaders would be four sheets more, 28. Same settings as before: gpt-image-2, medium, 2K, not pixel, background kept. Paint the Dawn sheet first; every later age is an edit of it, with that age's portrait sheet given as style guide for the throne.

- **Heska Last-Across**: light-skinned, 44, wiry, freckled, short ash-blond hair, roughened palms, a frayed bundle of grey steel strands. View: the broken underside of a colossal bridge, inhabited ledges, washing over a gulf full of swallows. Clothes: grey hide vest and wrapped palms / sleeveless flax tunic, red waist cord / split wool coat, leather wrist guards / rust canvas jacket, work gloves / slate climbing jacket, orange harness / graphite weave, amber seams. Seat hung from two lines with a crooked footrest: forked wood and plaited bark / bent ash, flax, bronze / dark timber, hemp, iron / riveted iron, steel cable / brushed aluminium, webbing / floating ceramic, glowing fibres.
- **Orven Softword**: light-skinned, 59, broad, ruddy, chestnut beard whitening under the chin, a clear lidless jar with a spiral ridge at its neck. View: old broadleaf woods, crooked orchards, log hives, an old road lifted into the air by roots. Clothes: ochre hide apron over bark-fibre shirt / cream linen, amber fastening / moss-green coat, waxed apron / shirtsleeves, brown waistcoat / open-neck shirt, olive field jacket / ivory smartcloth, translucent cuffs. A very wide seat with a second, empty hollow beside Orven: hollow oak, deerskin / oiled fruitwood, rush / jointed oak, padded wool / bentwood, cast iron, leather / laminated timber, honey upholstery / living wood, clear amber.

## Taken from ChatGPT, and not

Taken: most clothes, seats and views; Heska breaking her own law, Orven's brother and the empty place; the first available face when one is missing; the age card even when a picture is missing. Not taken: gateways in the last age (the game's look different), a separate saved mark for custom First Peoples (the portrait number tells), refusing a custom name that is another people's (only matters until the two new faces exist).

SpriteCook: 126 credits spent, 2 left. Checks: `-ruleChecks`; `-hudShot <folder> -driveOnly`, `-driveOnly -throneOnly`, `-setupOnly`. Not hand-played.
