# Painted ground, the glacier, villages, and water styles to choose from (22 Dec 2026, night)

Owner, with four pictures from play: "i think we need to look at other water art styles / glacier art style need changing as
well / villages need to blend into the environment they are too stark with the surrounding tile biome graphic / all main
backgrounds i.e. grassland, bogs, savanna their art style needs to be changed to suit the style that we are now adopting. you
have already made the change with the desert tile".

## Ground (drawing only; no rule, no save change)

The old ground was noise at one pixel's grain: speckled grass, grey static for tundra, hard blue squares in a bog. Now grassland
(and a river's banks), savanna, bog, tundra, dry steppe, wasteland and the ice sheet are painted as the desert sand is
(`LandGround.cs`; `SandGroundMap.cs` caches one picture per tile and zoom on worker threads): calm ground in a few clean
tones, broad light and shade, a second colour in patches, and a few small things lit from the north-west (tufts, flowers,
stones, bog pools, cracks in the waste, snow drifts). Under it and on neighbours' tiles lies the same colour, plain
(`PixelArt.LookBase`). Woodland, hills, mountains, the rocky coast, mangrove and water are not painted this way.

Rules for anything added (as for the sand): the same pixels for neighbouring tiles, meeting itself round the world (noise cell
widths must divide 64 times a whole number: use 64/k), gone at a side that faces other land, and nothing cut by its grid cell.

## Glacier

Two painted pictures, `Resources/Look/glacier-0..1` (SpriteCook, gemini-nano-banana-3, `mount-0` as the style reference, 24
credits): an ice tongue between snowy rock shoulders, low and broad, standing on the ice sheet's painted snow
(`LookGlacierHere`, `LookGlacier` in `LookSample.cs`). `as-made/` holds them as they came; `crop.ps1` makes the game's copies.
The fantasy world and the Depths keep their own.

## Villages

A tribal village loses its painted mound of turf and its dark rim (`VillagePicture` in `BarbarianArt.cs`): the tents stand on
a little trodden earth that fades into the land's own ground.

## Water: three styles for the owner to choose from (nothing changed in the game)

`water-options/`: A calm painted water (flat tones, pale shallows, one foam line), B lively painted sea (waves, surf, reefs),
C old sea-chart water (muted wash, contour lines). Concept pictures only (SpriteCook, 36 credits; 298 left).

## ChatGPT

Reviewed the code (`CHATGPT-ADVICE.txt`). Taken: noise widths that did not go round every world a whole number of times; bog
pools and tufts that their grid cell could cut; the cache now sweeps from 900 pictures, not 2,500. Not taken: passing the skin
into `SkinTone` (the cache is cleared when the world on screen changes, as for the sand). It could not see the picture.

## Checked

`-hudShot <folder> -groundOnly` (new, `GroundShot.cs`, 4 probes), `-lookOnly` 17, `-hillOnly` 10, `-volcanoOnly` 3,
`-infernalOnly` 20, `-peakOnly` 5, `-cityZoomOnly` 1, `-ruleChecks` 18 sets. Built with csc, Unity signed out: the two glacier
pictures are loose files in `ParadigmRealm_Data\Look` of both `BUILDS\0.29`. Frame rate with the many more cached pictures was
not measured. Not hand-played.

## 23 Dec 2026: grass fans removed

The owner: "i dont like those small triangular like features". The tufts described above are no longer painted (`Tufts` all 0), and the fans of grass a gust raised (`AmbientTerrain.Grass`) are no longer drawn. ChatGPT (read-only) confirmed nothing else paints such a shape and that no check needs them; it pointed out the gust-blown kind, which was taken.

## 23 Dec 2026: grassland after the owner's picture

The owner, of a painted coast: "make the grassland in the game look like that in the picture. what you produced in
that drawing is how i want the game to look". Grassland and river banks (`LandGround` kind Grass) now have a richer
green, light and shade that melt into each other instead of seven hard tones, the warmer grass blended in softly, and
small round dabs of darker and lighter grass (`Dab`; never a pointed shape). The other lands are unchanged.
That picture is the look the owner wants for the whole game. Checked in `-lookOnly`, `-seaOnly` and `-groundOnly`
screenshots; not hand-played. ChatGPT was not consulted on this change.
