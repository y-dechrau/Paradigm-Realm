# Smarter rivals (1 January 2027)

Owner: "make the AI in the game smarter". `RivalWits.cs`, used by every rival and by the player's own automatic towns.

- **Building:** each possible building is tried on paper (the same preview the city screen uses) and scored by what the town would gain
  for the turns it takes. Nothing that deepens a loss of gold, unless it brings gold or order. Walls when foreign soldiers it can see are close.
- **People:** scientists and merchants are set one at a time where they gain most.
- **Research:** aims at what it lacks (iron and a soldier to use it, libraries, growth), nearer steps first; never a soldier its people cannot field.
- **Towns:** goes on past the usual number while it has income, peace and order; more than one settler at once only with room for them.
- **Army:** up to three more soldiers when a town is pressed. A full treasury pays for science.
- **Fairness:** only what the rival can see. ChatGPT found the old alarm counted hidden enemies; that is mended.
- Levels below Steward grow less. Nothing new is saved.

Old and new judgement in the same six worlds with the seats swapped, turn 160, Steward (first version): towns 4.4 to 10.6, science 62 to
219, soldiers 12 to 26, net gold 17 to 46. After the review's fixes, on six games: towns 4.7 to 9.5, science 82 to 207,
soldiers 16 to 26, net gold 11 to 39. This makes the game harder at every level; if it is too hard, the level below is the first answer.
Measure again: `-ecoProbe <dir> -oldWits 1|2` (odd or even peoples keep the old judgement).
