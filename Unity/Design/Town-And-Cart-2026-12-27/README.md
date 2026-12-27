# A town stays the same town when a cart comes in (27 Dec 2026)

The owner, with two pictures of Anarbad: "why does the city sprite fluctuate?" Drawing only: no rule, no save change.

**Cause.** When a flour cart reaches its town, the town is laid over it again so that the cart goes in behind the houses. That step
(`AmbientLife.cs`, `FlushAmbientRow`) always drew the one whole town picture. A town on a river is separate houses along both banks
(`RiverTown.cs`), so for as long as a cart stood at it, another town with other walls covered it.

**Now.** `TownOverCart` lays over the cart what really stands there: the river town's own houses in front of the cart
(`riverTownDrawn`), or the ordinary town's picture without its shadow (which used to darken), and only inside the cart's own rectangle.
Hill towns get nothing laid over. **Anything that draws a town a second time on the map goes through this, never `DrawCityArt`.**

ChatGPT reviewed (`CHATGPT-REVIEW.txt`). Left for the owner: the town card still shows the one whole picture for river and hill towns.
Its other point, that the soft edges of a house are laid twice within the cart's rectangle, is too small to see and was left.

`-hudShot <folder> -cartOnly` photographs a river town and a level town with the cart away and at the gate, at two zooms
(`-cartSave <file>` adds the river towns of a copy of a save).

**Installed in both builds and seen in a real game window** (`on-screen-*.png`): the test towns, and Anarbad itself from a copy of the
owner's autosave, each with the cart away (left) and arriving (right). Not hand-played.
