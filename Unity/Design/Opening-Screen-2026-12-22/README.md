# Opening screen picture (22 Dec 2026)

Owner: "we need to change the opening screen graphic, it no longer represents the style of the game. the graphics should only
portray the game in the players starting world earth".

The old painting (`previous/title-world.png`) was half a purple other world with a glowing gateway, in the style the game had
in November. The new one, `Resources/Visuals/title-earth.png`, shows the home world only: a walled blue-roofed town at a river
mouth, patchwork farmland, woods, raised green hills, a snowy range, a lake and savanna. It was painted by SpriteCook
(gemini-nano-banana-3, 24 credits, 358 left) with a real screenshot of the game's map as the style reference. `as-made/` holds
both candidates; A is in the game.

It is also the backdrop of the Council and Religion pages, which used the same picture (`Art("title-earth")` in
`MainMenuUI.cs`, `DiplomacyScreen.cs`, `FaithScreen.cs`).

Unity is signed out, so the picture is not inside the build: `Art` falls back to a loose file,
`ParadigmRealm_Data\Look\title-earth.png`, in both `BUILDS\0.29`. Delete it after an editor build.

ChatGPT looked at both candidates beside the screenshot (`CHATGPT-ADVICE.txt`): B is a little closer in outline and contrast,
A is fine and it would keep A; nothing in A is not Earth; no flaw to fix. Its one caution, noted for the owner: the town is
drawn larger and in more detail than towns are on the map.

Checked with `-hudShot <folder> -setupOnly` (89 probes pass); `opening-screen-after.png` is that run's picture.
