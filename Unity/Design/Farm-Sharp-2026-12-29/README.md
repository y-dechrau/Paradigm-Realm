# Sharper farms (29 Dec 2026)

Owner: "i think the farm sprites need to sharpen up as well".

**What was soft.** `FarmFields` was painted once at two pixels to a design pixel and then stretched or shrunk, smoothed, to the zoom. The ground round it is painted at the screen's own pixels, so farms were the one smeared thing on it. The farm track and the bending wheat were soft pictures too.

**What it is now**
- Fields are painted for the zoom they are seen at, each screen pixel taking one whole tone of the half design pixel it lies on (as `SandGround.Snap`); far off, the likeliest of the tones under it, never a blend. Drawn pixel for pixel.
- While the zoom moves the last picture is stretched; it is painted anew when the zoom rests.
- Drawing (ChatGPT's measurements): closer, unbroken furrows with hardly any dither, never nearer than three screen pixels; slimmer hedges with one dark side; crowns of three leaf clumps; one field a little lighter or darker than the next.
- `FieldPixels` brings the farm track (`FarmRoads.cs`) and the gusts (`AmbientLife.Stalks`) down to the same pixels. Roads outside farms followed the same day (`Road-Sharp-2026-12-29`).

**Dots along tile edges.** Two causes: fields must be cut at exactly the pixels the ground is cut at (`FarmFields.Mine`, never by their own bigger pixels), and the old base picture's stepped edge reached over the tile above (it is no longer drawn where the painted ground covers the whole tile, `GroundWhole`). `FarmFieldsChecks` asks both of five zooms.

Layout, crops, sizes and rules are unchanged. See it with `-hudShot <folder> -blurOnly -blurSave <save> -blurFarm`.
