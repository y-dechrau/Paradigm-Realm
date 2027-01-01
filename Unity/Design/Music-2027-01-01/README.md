# Music while you play (1 January 2027)

Owner: "create a meaningful in game playlists of background music in the same style as the main menu screen. create the new music to
the same standard, like on Suno".

## What is built

`GameMusic.cs`. Seven playlists; what is happening in the game decides which is heard.

| Playlist | Heard when | File names begin with |
|---|---|---|
| First Fires | the Dawn Age, in peace | `dawn` |
| The Long Peace | Classical and Medieval Ages, in peace | `realm` |
| Iron and Steam | the Industrial Age | `industry` |
| What They Left Us | the Modern Age and after | `future` |
| War | at war with a people you have met (two war pieces, then one of the age: a war can last centuries) | `war` |
| Beyond the Gate | looking at another world | `wonder` |
| The Infernal Depths | looking at the demons' world | `infernal` |

Pieces fade in and out over four seconds, with 35 to 80 seconds of quiet between them. A piece does not return until its whole
playlist has been heard. War, the Depths and other worlds take over at once; a change of age waits for the piece to end. Settings has
"Music while you play" and its volume (40% to begin with). An empty playlist borrows from the age's; with no files at all the owner's
theme, "Paradigm Reborn", plays now and then.

**To add music:** put `.ogg`, `.mp3` or `.wav` files in a folder named `Music` beside `ParadigmRealm.exe`. No rebuild. The name decides
the playlist: `war-1.mp3`, `dawn-First Fires.ogg`.

## What is not built: the new pieces

None of Claude's or ChatGPT's tools here can make music to Suno's standard. The Paradigm Composer in Downloads was looked at and
left alone: its sounds are small 22 kHz samples under the GPL-2, and its own notes say to review that before a commercial release.
So the pieces are for the owner to make in Suno with the prompts below. Before release, check that the Suno plan in use at the time
gives commercial rights to the songs.

### How to use the prompts

Custom mode, **Instrumental on**. Paste the style text. If Suno offers to start from an existing song (Cover, Extend or Persona), use
"Paradigm Reborn" as the source: that keeps the theme's own sound better than words can. Make each twice, keep the better one.
Measured from the theme: G minor, no firm beat, starts very quietly and swells; the pieces below stay calmer, because they play under
thinking, not over a title screen.

**1. `dawn-1` First Fires** - Instrumental cinematic ambient, G minor, 62 BPM. Solo bone flute over soft frame drum and low string
drone, distant wordless choir hum, crackling warmth, small humble melody that slowly finds itself. Intimate, hopeful, ancient. No
vocals, no big climax.

**2. `dawn-2` Tall Grass** - Instrumental world orchestral, D minor to F major, 74 BPM. Plucked lyre and kalimba pattern, hand drums,
breathy flute, warm cellos. Walking pace, curiosity, wide open land. Gentle dynamics, no vocals.

**3. `dawn-3` What Stood Here Before** - Instrumental dark ambient orchestral, G minor, 54 BPM. Bowed metal, deep cello, far-off
piano notes with long echo, faint broken radio texture. Mystery of giant ruins nobody can explain. Sparse, never frightening.

**4. `realm-1` The Long Peace** - Instrumental orchestral, B flat major with G minor turns, 76 BPM. Warm strings, solo oboe, harp,
soft horns. Noble, patient, a kingdom growing for generations. Medium-quiet throughout, no percussion hits.

**5. `realm-2` Market Roads** - Instrumental medieval chamber folk with orchestra, D dorian, 92 BPM. Lute, recorder, light tambourine,
pizzicato strings. Busy but relaxed. No vocals.

**6. `realm-3` Stone upon Stone** - Instrumental cinematic orchestral, G minor to B flat major, 68 BPM. Low strings ostinato, French
horn theme, wordless choir pad entering halfway. Slow pride of builders. One gentle swell, then quiet.

**7. `industry-1` Iron and Steam** - Instrumental orchestral with soft mechanical percussion, C minor, 88 BPM. Muted brass, piano
ostinato, ticking rhythm, strings. Progress with a shadow over it. Restrained.

**8. `industry-2` Lamplight** - Instrumental chamber piece, G minor, 70 BPM. Solo piano, string quartet, clarinet. A city at night that
does not sleep. Tender, thoughtful.

**9. `future-1` What They Left Us** - Instrumental hybrid orchestral electronic, G minor, 80 BPM. Warm analogue synth pads, the same
strings and choir as the early pieces, soft pulse, piano. Humanity standing again where it once fell. Hope with caution.

**10. `future-2` Quiet Satellites** - Instrumental ambient electronic with cello, E flat major, 64 BPM. Glassy bells, slow pads, solo
cello. Weightless, clear, calm.

**11. `war-1` Drums at the Border** - Instrumental epic orchestral, G minor, 104 BPM. Low taiko and frame drums, driving cello ostinato,
muted brass, no choir. Tense and steady rather than triumphant; loops well, no trailer hits.

**12. `war-2` The Cost** - Instrumental orchestral lament, C minor, 60 BPM. Solo cello, low choir, distant snare, slow swell. Grief and
resolve.

**13. `wonder-1` Beyond the Gate** - Instrumental ethereal orchestral, lydian mode, 66 BPM. Glass harmonica, celesta, harp glissandi,
high strings, airy wordless voices. Beautiful and slightly wrong, as if the laws were different here.

**14. `infernal-1` The Burning Floor** - Instrumental dark orchestral ambient, C sharp minor, 58 BPM. Sub-bass drones, scraped cymbals,
low male choir without words, slow distorted cello, distant anvils. Huge, hot, oppressive. No metal guitars, no drum kit.

## Checks

`-hudShot <folder> -musicOnly [-musicFile <path>]`, silent: every age, war and world gives its playlist; an unmet enemy gives nothing
away; no piece repeats early; a broken file is passed over; war takes over from peace; `.wav` and `.ogg` were loaded and played.
`.mp3` uses the same path but has not been tried: there was none to try with.
