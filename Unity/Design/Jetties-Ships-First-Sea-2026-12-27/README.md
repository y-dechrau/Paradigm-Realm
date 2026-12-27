# Jetties, ships, the first sea and workers inside borders (27 Dec 2026)

Four orders of the owner on one day. One of them is a **rule**; the rest is drawing. No save version change (`Unit.fleeNext` loads as 0).

## 1. A jetty in the style of each age
"the artwork is very blocky rather than matching the same style of each city era". The code-drawn pier is gone. `Look/pier-<age>` and
`Look/pierboat-<age>` for dawn, classic, medieval, industrial and modern (SpriteCook, 60 credits, 166 left; `originals/`), chosen by the
same age as the town's own picture (`PierAge`). `PierPlace` (`Shoreline.cs`) finds where the jetty meets the real waterline, which way
it runs and where a boat has water all round it. A jetty on the far shore is drawn before the town (`behind`).
**The ten pictures are loose in `ParadigmRealm_Data\Look` of both `BUILDS\0.29` until an editor build.**

## 2. Ships smooth, and in the water
`Afloat.cs`: every ship and jetty boat is cut once at its waterline: hull below it seen through water, foam along it, the owner's ring
round the hull. A sailing ship is one still picture on one curve through its whole way (no walking frames, hop or stop at each tile),
with a wake. The boat, galley and war galley are drawn facing left, so they are turned (`ShipLooksLeft`).
**The screen rounds each drawn edge to a whole pixel by itself: a picture laid in strips must go through `DrawOnPixels`**, or the sea
shows between the strips. Pictures made without a window cannot show this fault; it was found only on screen.

## 3. The first sea and lakes again
"return the sea and the lakes back to origional look": the pixel-art water from before 23 Dec. `RealmGame.SeaIsPainted` is false; the
painted sea stays in the project, unused but for the mouths of rivers (`SeaGround.Site.first`, `PixelArt.FirstWater`). Rivers end at the
shore (`EndAtShore`). Both seas share one shore, so `ShoreNear` and `SeaGround.IsSea` hold for either.

## 4. Workers inside borders (rule)
"workers do not flee from wild animals if they are in their own or any other civilisations borders. if they have been assigned a task or
are on auto then they will just ignore the wild animal and continue". They already did not start to run there, but one that ran in from
outside kept running and then stood idle while any animal was within five tiles. Now (`WorkersFlee`): inside anybody's borders it stops
at once. On auto it takes the next work; bound for a place it goes on; with no task it is free. If the way back to its task passes an
animal outside borders it waits (`BeastFreeWay`), or it would run in and out each turn. A job is taken up only on its own tile, and a
two-part job keeps its second part. Enemy soldiers still frighten workers anywhere.

## Checked
- `-ruleChecks`: 22 of 22 sets (new set "workers and animals inside borders"; it fails with the old code).
- `-fullChecks`: only the two failures known since 23 Dec (grassland tones; sand where a round world meets itself). They ran before the
  last changes, which were drawing only (strips on whole pixels, the small medieval boat moved clear of its jetty).
- `-hudShot <folder> -harbourOnly` in a real window: 10 of 10 probes; the three `on-screen-*` pictures. With `-batchmode` it composes the
  pictures itself, for when the owner's game is open.
- Not hand-played. Motion was seen as still pictures taken along the way, not watched. Frame rate unmeasured.
