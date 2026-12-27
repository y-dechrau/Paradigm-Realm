# The open gateway as black liquid (27 Dec 2026): the drawings, and what was built

The owner, in turn: "the open portal doorway aesthetic needs to change, it should resemble a constantly shifting veil. confer with gpt and
draw something up please"; "make the open gate animation more space like."; and of the space drawing: "no i dont think a picture of a
galaxy will do it. can you make it look like flowing black liquid".

**Third drawing, `liquid.html` (the one to judge):** **Black Liquid** (Claude's and ChatGPT's pick: thick, glossy, pouring slowly down the
doorway), Black Oil (the same with a faint sheen of violet, teal and bronze), Black Mirror (a still surface with slow rings). The liquid
hides the far world. **The owner chose Black Liquid the same day and it is in the game** (below); the other two are not.

Turned down: `space.html` (stars, star-clouds, a galaxy). Passed over: `veil.html` (cloth).

All move and need nothing but a browser. `build.sh` makes them from the `*-source.html` files and the game's own gateway pictures.

When built: the openings are the `HOLE` outlines. The surface is a height worked out from place and time (`pour`, `mirror`), and each pixel is
coloured by what its slope would mirror: a cold light, a dim one opposite, and black (`paint`). Upright openings pour downwards; those in
the ground (`FLAT`) turn over slowly like a pool. The liquid climbs a little where it meets the stone (`wet`). Seven whole tones (`INK`)
with a fine 4 x 4 pattern where two meet. **Keep the swells rounded: long upright streaks alone look like satin curtains.** Today's
pictures in the game show the world beyond as soon as a gateway is open; the liquid would hide it.

## Built

- `BlackLiquid.cs` paints (no Unity types; safe on worker threads), `BlackLiquidMap.cs` keeps the pictures and draws them, `DrawGateSite`
  lays the liquid over the opening, after the glow that breathes on the stone. No rule or save change.
- One moving picture for each design and size, about fifteen a second, only while such a gateway is drawn in sight. Out of sight: a still one.
- Also in the gate panel, the discovery page, the list of gateways (still) and on a gateway your people are waking.
- **A new or altered gateway cut needs its outline in `BlackLiquid.Holes` and its place in the panel in `GateCutX/Y`.**
- The plain fallback gateway (old saves whose design no longer fits) keeps its old picture.
- Checks: `BlackLiquidChecks` (`-ruleChecks`), `-hudShot <folder> -gateOnly`. `in-game-liquid-all-twelve.png` is painted by the game's code
  over the game's pictures, outside the game.

**Checked in a real game window** (`-hudShot <folder> -gateOnly`, 60 probes pass; `on-screen-*.png`): the liquid flows on every design in
sight and stands still out of sight; 15 pictures of it a second; 60 frames a second with the gateway open and shut. That test had drawn
the Shoreline Iris in place of every design since 20 Dec (one design to a pair) and is mended. Not hand-played.

**Left so by the owner (27 Dec: "Leave them hidden"; do not clear these trees unasked):** in forest and jungle the tall trees of the new look cover a gateway almost wholly (designs 1 and 7; 5 in part),
sealed or open, so its liquid can hardly be seen there.

**The Broken Ring held back** (owner, the same day, with a line drawn on the picture: "the portal animation is too big on the design
youve shown, the mark up shows how much should be shown"): its liquid fills only the half-circle between the arch and a line from the
arch's foot to its broken tip (`GateTrim.cs`; map, panel and discovery page). Beyond the line the sealed gateway's own fallen stones and
the bare ground are put back, and the heaps of stone stand before the liquid. `broken-ring-held-back.png`, `CHATGPT-REVIEW-BROKEN-RING.txt`.
