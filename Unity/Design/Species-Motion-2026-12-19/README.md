# Elf, orc and dwarf units move (19 December 2026)

Owner request: "animate the movements of every dwarven, orc and elven sprite use sprite cook and liaise with Chatgpt".

## What is in the game

Each of the 21 unit pictures (`Resources/Visuals/Species/{elf,orc,dwarf}-{settler,worker,warrior,scout,archer,cavalry,siege}`)
now has clips made in SpriteCook from that same picture (image to animation, detailed mode, 8 frames):

| Role | Clips |
|---|---|
| settler | walk |
| worker | walk, work (one loop for every job) |
| warrior (also Spearman, Rifleman and the other units that wear this picture) | walk, attack, guard |
| scout | walk, guard |
| archer | walk, attack, guard |
| cavalry (Horseman and Knight) | walk, attack, guard |
| siege | walk, attack |

48 clips. A clip is one PNG, a row of eight 160 x 160 frames facing right:
`Resources/Visuals/Species/Motion/<art>-<role>-<clip>.png`. `SpeciesMotion.cs` cuts the row and lays every frame over the
unit's standing picture (`MatchFrames` in `CombatMotion.cs`, the same work the kingdoms' clips go through), so size, footing
and finish agree. They play where the kingdoms' clips play: walking while a unit glides, the attack on a blow, the guard on
fortifying (last frame held), the work loop while a Worker has a job. Drawing only; no rule or save change.

## Unity was signed out

The pictures could not be imported into a build, so the loader falls back to loose files:
`ParadigmRealm_Data\SpeciesMotion\<name>.png` (both `BUILDS\0.29` folders carry the 48 files and a csc-built
`Assembly-CSharp.dll`). **After signing in to Unity Hub: make an editor build (it takes `Resources/Visuals/Species/Motion`
in), then delete the two loose `SpeciesMotion` folders.** Unity's default import squeezes 1280 x 160 to 1024 x 128, which
keeps eight square frames, so the loader still reads them.

## How they were made

- Each 128 x 128 picture enlarged to 512 x 512 (SpriteCook needs 256 or more), uploaded, animated. Asset and job numbers:
  `spritecook-sources.txt`, `spritecook-jobs.txt`. 20 credits a clip; 48 jobs, 960 credits (1,966 before, 1,006 after).
- The 5120 x 640 sheets were scaled to 1280 x 160 with `strip.ps1`. The 640-pixel sheets are not in the repository.
- Two siege walks came out firing the engine however they were asked. The orc and dwarf walks are therefore put together
  from the frames with the arm at rest (`pick.ps1`), and the firing versions are used as those engines' attack clips;
  the elf engine's attack was ordered to match.
- `elf-*.jpg`, `orc-*.jpg`, `dwarf-*.jpg` show every clip as it came back (before the siege walks were put together).

## ChatGPT (Codex, read-only)

- Plan advice (`chatgpt-plan-advice.txt`). Taken: frames cut first and matched against the original standing picture,
  loose files loaded readable, right-facing only, missing clips fall back to the still, prompts by role, guard ends in its
  pose. Partly taken: siege attack (it came free, see above). Not taken, for cost: scout attack, siege guard, three tool
  loops per worker (parity with the kingdoms' units instead).
- Code review (`chatgpt-code-review.txt`). Taken: the loose-file loader reads the bytes before making the texture; the
  test asks for exactly eight frames.

## Checked

`-hudShot <folder> -setupOnly` on a copy of the build: 46 probes pass (five new: every elf, orc and dwarf clip loads with
eight frames; an orc Warrior has walk, attack and guard; an orc Worker has its loop) and it saves `motion-elf|orc|dwarf.bmp`.
Not hand-played: walking and fighting are seen only in play (a glide is not photographed).

Known rough edges: some archer guards barely move (the still is already aiming); the scout guards crouch low; the dwarf
rider turns away for a frame in his attack; a raised weapon can touch the edge of the 128-pixel frame.
