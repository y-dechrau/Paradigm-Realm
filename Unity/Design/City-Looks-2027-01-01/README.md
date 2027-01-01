# Every civilisation its own towns (1 January 2027)

Owner: "different homeworld civilisations cities should have their own unique aesthetic please design and implement".

## Built, at no cost (`TownDress.cs`, `TownDressMap.cs`)

**Materials.** Roofs, walls, stone and thatch of every town picture and every single house are repainted in what that people builds with.
**Forms.** A people builds from the pictures that suit it: `Sun` keeps flat roofs, colonnades and brick walls through the Medieval Age;
`North` lives in steep timber houses behind a palisade already in the Classical; `Felt` keeps round houses an age longer.

| People | Roof and walls | Form |
|---|---|---|
| Azure Crown | blue slate, limewash | settled |
| Oasis Sultanate | turquoise tile, sandstone | sun |
| Holy Imperium | purple tile, ivory stone | settled |
| Sahel Empire | river mud, red ochre | sun |
| Hellenic League | terracotta, marble | sun |
| Frostpeak Realm | dark slate and stone | north |
| Aurelian Republic | red tile, ochre plaster | settled |
| Lutetian Empire | lead roofs, cream limestone | settled |
| Rising Isles | black tile, white plaster | east |
| Steppe Horde | white felt | felt |
| Northmarch Kingdom | turf, tarred timber | north |
| Sunspire Emirate | gilded tile, rose stone | sun |
| Lionmarch Kingdom | crimson tile, honey stone | settled |
| Zarevan Crown | emerald tile, rose plaster | settled |
| Reedwake People | reed | felt |
| Flintward Clans | split slate, dry stone | north |
| Saltwind Kin | bleached shingle, sea-blue limewash | north |
| Ashroot Hearths | black lava stone, red clay | settled |
| Longshade Bands | broad leaves, carved posts | felt |
| Farstep Herds | ochre hide | felt |
| White Hollow | snow-white turf, bone | north |
| Splitstone Wells | red rock | sun |
| Underspan Folk | rusted plate, old concrete | settled |
| Honeyoak Steads | honey thatch, oak | north |

The historical peoples that are switched off have theirs too. A people the player makes takes its first flag colour for its roofs.
Seen on the map, on hills, on rivers and on the town's card. Photos: `-hudShot <folder> -dressOnly`.

## Painted shapes (1 Jan 2027, in the game since that night)

Owner: "Paint all four: desert, northern, felt-and-reed and eastern towns, three ages". All 24 sheets are painted on SpriteCook: 168 credits, and 7 for the first sample, instead of the 329 estimated. Pictures: `painted-towns.jpg`, `painted-houses.jpg` (screen captures). The full sheets are in `sheets`, downloaded on the owner's yes.

| | Classical towns | Medieval towns | Industrial towns |
|---|---|---|---|
| Sun | `bd6abe27-31fa-4ea3-902d-783b311e4547` | `ac46a843-3048-4bcc-956f-895b82c5d4dc` | `fe3f23db-5a72-471f-afa8-491104002f1c` |
| North | `4176ffa8-1419-40c3-8347-fbff051c1f9d` | `33a91e3e-5cc5-4fbc-8e01-d4610a0ba335` | `da801b54-06e3-49a3-b489-26ce92313166` |
| Felt | `40a74573-fdc7-437e-8fc0-05142c863a89` | `5c193e11-c999-4b50-8bd4-8504d34347ed` | `d5a52ccb-5998-4bf7-9ef4-b36926a2a09c` |
| East | `429c209b-df8b-4f8d-a010-cd7fe70a79fe` | `8de75c99-5bb8-4767-b0e3-4e8329f1e38b` | `e3ad54a8-10c7-4281-81b5-7c8d31dc85db` |

| | Classical houses | Medieval houses | Industrial houses |
|---|---|---|---|
| Sun | `6d286bb5-5008-49ff-8f34-bd5865572e02` | `419d2986-26fc-47fb-b99d-3e808afbc3fe` | `f558c6be-f42f-4695-9004-51fe36214b4d` |
| North | `85f10dae-12f2-46eb-b6cc-eec005b49fc5` | `b4a476b1-02ce-4bd1-b408-6b70389f1cd0` | `41463a2d-2762-4880-a248-d0e445843c51` |
| Felt | `d3c38084-73d5-4657-87a9-da1fa060782a` | `d16f9b0c-249c-4acc-ab52-e21e1dcb2a71` | `d32acba6-0c8e-4459-b4a2-2d908741bb43` |
| East | `b58e985a-a9a8-4538-b6a5-0d49cbf26e2b` | `0bc6de05-0397-4157-9df8-a0a74a4fea03` | `bda67e64-3c41-4483-8485-eb1b04d77dc5` |

Towns: 3 by 2 (open, then walled; small, middle, large). Houses: 4 by 2 (kinds 0 to 7). Roofs and walls are in the marker colours `TownDress.Paint` repaints. East serves the Rising Isles only, while the Jade Dynasty is switched off.

ChatGPT (`CHATGPT-painted-sheets.txt`): no sheet needs painting again. To watch: the northern classical and medieval towns may look alike once recoloured; the desert medieval dome beside a tall tower can suggest a mosque (kind 5's wind tower: do not place it beside kind 7); dark slate roofs at small sizes.

In the game: `cut_towns.ps1` cuts each sheet into six towns or eight houses at today's sizes: 168 pictures in `Resources/Look`, named `<sun|north|felt|east>-` before today's names. `TownDress.Heads` and `RealmGame.TownHead` choose the family; the Dawn and Modern Ages, the settled kingdoms and the dwarves keep the shared pictures, and so does any family whose pictures are missing. The desert's domed hall and its tall wind tower never stand in one town (`HouseKind`). Loose in `ParadigmRealm_Data\Look` of both `BUILDS\0.29` until an editor build.

Checked: `-dressOnly` (6), `-hillOnly` (photographs the four families on hills), 43 rule sets, six engine sets, all usual picture tests. ChatGPT reviewed: taken, a guard for a missing house; not taken, a light edge round dark roofs in forest (no outlines on figures or towns). Seen and left: the shared `build-medieval-6` and `build-industrial-6` are churches with crosses; the owner has been told. Not hand-played.
