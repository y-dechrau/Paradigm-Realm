# The ground as pixel art (23 Dec 2026, late)

The owner, with a picture ChatGPT had drawn of grassland and desert in pixel art: "chat gpt has redesigned the grass and desert
styles. i think the redesigns i asked for for the likes of the steppe/bog, glacier ended up looking too oil painting like. look
at the attached and make the adjustments please." Watching the test runs, the owner then turned down three attempts: "its not
good. please design it like the picture", "it still doesnt look right, work with chat gpt to get it right", and of the version
that followed ChatGPT's specification at one design pixel, "it looks too patchy and pixelated". Drawing only.

## What stands

- **One colour to a pixel of the ground** (`SandGround.Texel`, half a design pixel; `Snap`), in whole tones, never blended; one
  tone meets the next through a ragged scatter (`Weave`), not a chequer.
- **Grass, savanna, bog, tundra, dry steppe** (`LandGround.Turf`): seven tones each (`TurfTone`, drawn in towards the middle
  tone by `Seven` so the land is calm); quiet ground in the three middle tones, small broken tufts darkest at their feet, and
  gatherings of upright blades two pixels high with a brighter tip here and there (`BladeTop`, `BladeFoot`), thick in one place
  and absent in the next. The steppe shows dust in ragged patches. No relief shading, hollows or clumps: those (`Lie`, `Mass`,
  `Dab`, `Height`) are no longer used for these lands.
- **Desert** (`SandGround.Paint`): the picture's seven sand tones; sweeping broken dune bands, each a long lit back, a stepped
  rise, a pale crest and a short dark lee, fading out along their length; short runs of pebbles.
- Wasteland and ice keep their painting, at the same pixel size.

## ChatGPT

`CHATGPT-ADVICE.txt`: its reading of its own picture (palettes, tuft and blade shapes, dune bands, the other lands). Taken: the
seven greens, the three-layer structure, the blade shapes, the dune profile and sand palette, palettes for steppe, bog and
tundra. Changed after the owner's word: its sizes were whole design pixels; they are halved, tones drawn together and tufts
made fewer. Not taken: bog puddle reflections, tundra snow fragments, ice plates and fissures.

## Not done

- **The glacier picture** (`Look/glacier-0..1`) is still the painted one the owner called too like an oil painting: a new one
  needs SpriteCook credits (298 in hand) and the owner's word.
- The soft blend between one kind of land and the next (`PixelArt.LookBlend`) is unchanged.

Checked: csc build; `-hudShot -lookOnly` (17 probes) and `-groundOnly` (4) pass; pictures in this folder. `-ruleChecks` not
re-run. Not a Unity test run; not hand-played.
