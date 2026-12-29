# A reason to play on, rivals who march, leaders who remember (29 Dec 2026)

Owner: "the game doesnt feel like the player is driven by something. other civs declare war but then never attack. there are too many tabs within the religion tab. the other civs AI dont feel like real people".

## Goals (`RealmGoals.cs`, `RealmGoalsUI.cs`)
A card under the research card shows the next goal and a Show button that takes the player there. The first chapter is shared: found a town, search a ruin, grow to 3. Then the people ask what they are for, and the player chooses **Rebuild**, **Remember** or **Unite**: four chapters of three goals each, with a page of story at the end of each. A goal pays gold, a chapter pays research, and the calling gives something for good that grows with each chapter: shields in the capital, science in the capital, or the good opinion of every other people. A goal never asks for more ruins than are left. Not in the fantasy world or the tutorial. Older saves join in at the right place without back pay.

## Rivals march (`RivalCampaign.cs`)
Before: 3 of 6 measured wars never reached the player's towns. A rival now picks a town, gathers a host during the warning, marches together, besieges, storms when it is worth it, and gives up after a time. It does not declare a war it cannot reach. After: all 18 wars in three games of 160 turns came to a town and to blows. End Turn averages 103 to 141 ms, worst 333. A player who builds no army can now lose.

## Leaders (`LeaderMind.cs`, `LeaderMindUI.cs`)
Each leader has an aim, a failing, a mood with its cause, and dated memories of what was done to them. Memories change what they say, whom they march on and how long they fight. Before war on the player a leader states a reason and a price, with five turns to pay or refuse. Old help is repaid. The Court shows it under "What moves ...".

## Religion
Two tabs instead of the long row, with direct buttons for the rest. Nothing was cut.

## ChatGPT's reviews
Taken: one role for each soldier, waiting for the middle of the host, deadlines, no hidden troop news, dated memories, two tabs; and from the review of the finished code: goals that could become impossible, towns lost again, demands after loading, wars without a way there, archers before an empty town, two rivals blocking one another's war, a second debt of thanks, starts changing the Earth's coasts, and the lasting gift of a calling. Not taken: a full negotiation cycle for demands.
