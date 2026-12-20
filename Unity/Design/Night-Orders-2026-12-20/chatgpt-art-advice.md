# Art direction and rendering review

My recommendation is to fix all three in code first. The existing artwork is good enough. The problem is that three different rendering conventions are operating on the same map.

All file references below are relative to `Unity/Assets/Scripts/`.

## 1. Farmland — match the painted landscape

**Diagnosis.** The first screenshot makes the problem particularly clear. The trees have irregular silhouettes, broken highlights, strong shadows and granular colour transitions. The farms resemble miniature vector illustrations laid over them.

`FarmFields.cs` contains the reasons.

- Lines 97–99 define relatively bright greens and golds, with `Ink` at `#1C2816`.
- Lines 102–112 supersample boundaries four times, smoothing their edges.
- Lines 152–174 produce continuous tonal variation and mathematically regular crop stripes.
- Lines 176–180 calculate hedge outlines using `Max(.28,.95/(k*thick))`. Their apparent weight changes with zoom.

`FarmFieldsMap.cs:46–54` generates textures at the current display scale. Consequently, farmland gains finer detail as you zoom in, while painted scenery retains its original pixel structure.

**What I would change**

Keep the field layout, irregular plots, gateways and agricultural variety. Replace the pixel treatment.

| Material | Highlight | Midtone | Shadow |
|---|---|---|---|
| Green crops | `#96A754` | `#74863F` | `#495D2B` |
| Wheat | `#DEC16D` | `#BA9548` | `#896432` |
| Ploughed earth | `#A47C50` | `#805B3D` | `#553C2B` |
| Hedgerows | `#859344` | `#53652D` | `#34421F` |

These are proposed starting colours judged from the screenshots.

- Rasterise at **128 × 80 texels per nominal tile**, including equivalent extra bleed. Use point sampling when enlarged.
- Use `#241E16` for a one-texel outline, thickening to two texels on lower-right shadow edges.
- Replace continuous `Lit()` colour multiplication with discrete palette ramps and world-anchored, irregular 2×2 dithering. Use approximately 25% and 50% coverage in transitions.
- Break crop stripes with small clusters of missing highlights. Vary hedge silhouettes by one or two texels.
- Remove colour averaging on internal outlines. Retain coverage handling at external terrain boundaries.

**SpriteCook:** Unnecessary. Procedural fields are particularly valuable because they join across tiles.

**Regression risks:** Preserve `FieldRoom`, river clearance, `Grows()`, `Crops()` and road reservations. Check world-wrap seams, animated wheat alignment and distant-zoom aliasing. Fixed-resolution caching should reduce repainting during zoom, although memory usage needs profiling.

## 2. Hills — follow the terrain without stretching the artwork

**Diagnosis.** The road genuinely is being stretched. The mine uses a different mechanism.

`HillReliefMap.cs:52–56` supplies a flat 64×40 road texture to the relief renderer. `HillRelief.cs:21–24,147–152,196` projects the ground upwards by up to **19 design pixels**, filling vertical gaps between samples. Road colour participates in that fill. A narrow road therefore becomes a broad grey smear on steep faces.

**Road fix**

Remove road colour from `HillRelief.Colour()`. Generate a separate projected road ribbon.

1. Preserve existing neighbour connection points and road-era styling.
2. Route around the summit along the gentlest accessible shoulder, penalising slopes above approximately 0.35 using `ReliefSteep()` (`HillReliefMap.cs:83`).
3. Sample the centreline every 0.5 design pixels and project each point to `y - ground.At(x,y)`.
4. Stroke the projected path at a constant **2.5 design pixels**, with a 0.5-pixel darker verge on each side. Clip portions hidden behind the crest using the relief surface’s visibility information.
5. Cache the result with the relief texture. Ensure `IsoRenderer.cs:434–437` does not also display the ordinary flat road underneath.

**Mines, forts and camps.** `ImprovementArt.cs:17–24` already preserves aspect ratio. `HillImprovementArt.cs:12,19–35` uses `.47/.56/.50` widths and fades the original ground plate. `HillSpot()` chooses one of three building locations without checking the full improvement footprint.

I would use `.40/.48/.42`, choose the flattest suitable footprint across the available locations, and anchor the actual opaque base to the surface. Reject locations exceeding two design pixels of elevation difference across the base. Keep buildings upright and leave hill geometry untouched.

**SpriteCook:** Only if the existing cutouts retain conspicuous ground fragments. For the mine, generate a 128×128 transparent PNG:

> Single ancient hillside mine entrance, dark recessed opening, weathered timber supports, small ore cart and compact rubble pile, three-quarter elevated strategy-map perspective, hand-painted historical pixel art, dark brown one-pixel outlines, muted earthy palette, clustered dithering, upper-left sunlight. Isolated transparent sprite. No hill, terrain platform, grass, road, background or text.

Use it as the upright hill improvement, bypassing `Cut()`.

**Regression risks:** Road junctions, river bridges, coastal clipping, wall gates, fog memory, draw ordering and CPU cost. Never solve routing every frame.

## 3. Cities — restore the map’s scale

**Diagnosis.** This is explicitly programmed behaviour.

`LookSample.cs:403–405` sets city width to **86–92%, 122%, or 150%** of tile width according to population and walls. Distant zoom multiplies that again by **1.10 or 1.22**. A large city can reach **183% of its tile width**.

My replacement:

| Population | Open | Walled |
|---|---:|---:|
| 1–3 | 0.52 | 0.58 |
| 4–7 | 0.68 | 0.72 |
| 8+ | 0.80 | 0.84 |

Remove both zoom multipliers. Preserve aspect ratio and fit the visible ground footprint inside the hex, allowing roofs to project vertically. Retain existing growth and wall variants (`LookSample.cs:386–396`).

Apply equivalent limits to remembered cities and river settlements (`IsoRenderer.cs:535–548`). Reduce hill wall radii from `16/21/26` to `13/17/21` and constrain house placement accordingly (`HillReliefMap.cs:31–32,109–123`).

**SpriteCook:** Unnecessary.

**Regression risks:** Recheck shadows, hearths, district and suburb clearance, walls, population transitions and plate positions. Keep selection rings tile-sized and labels readable independently of sprite scale (`IsoRenderer.cs:393,653–656`).

**Verification limitation:** This is a read-only source and screenshot review. I have not run Unity, measured original sprite palettes or validated the proposed values in motion. No files were changed.