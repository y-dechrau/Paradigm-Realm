# Smaller figures on the map (27 Dec 2026)

The owner asked whether units, barbarians and wild animals are too big for the map. Claude and ChatGPT both said yes (each was drawn in
a box one whole tile wide, while towns had been cut to 60-92% of a tile on 20 Dec). Of the choices offered the owner took: **"People,
barbarians and ships 80%, riders and siege 85%, animals 70-85%"**. Drawing only: no rule, no save change, clicks are by tile as before.

- `FigureSize.cs` holds every number, as a share of the old size. Riders, siege engines, the Tank and the War Wagon keep 85%, because
  the people in those pictures are painted smaller.
- Animals shrink by one even slope, the largest kind most (`FigureSize.Animal`), so that the kinds keep their order.
- Zoomed out figures shrink less: 5 points at a tile width of 48, 10 at 32.
- Flag, ring, shadow, wake, arrow, red food mark and health bar follow the figure. The number on a stack keeps its size, to be readable.
- **Anything new that draws a figure on the map asks `FigureSize` (or `AnimalSize`, `RaiderSize`), never `40*s*1.6f`.**
- Trees are unchanged: to be judged beside the smaller figures.

Checks: "the sizes of figures on the map" (`-ruleChecks`, 25 sets); `-hudShot <folder> -figureOnly` photographs a town with units,
a barbarian and animals at four zooms. `comparison-mock-up.png` was made before the change and is not a screenshot of it.

**State at the first backup:** rule checks and long checks passed; not yet seen in a real game window and not yet installed, because the
owner was playing.
