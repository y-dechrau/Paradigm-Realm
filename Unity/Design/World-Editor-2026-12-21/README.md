# World editor

Owner order, 21 December 2026: "as we are developing the game please add an editor for the user (me) to look at everything on the map etc. create this feature based on other games like civ 4". Modelled on Civilization IV's WorldBuilder: it stops the game, uncovers the map and lets the world be changed by hand. Code in `WorldEditor.cs`. **A development tool: it is in every build for now and should be hidden or removed before a public release.**

## Using it

**Ctrl+W** on the map opens and closes it (Escape or the Close button also close it). While it is open:

- the game stands still: End Turn is refused, units take no orders, nobody is met and no discovery screen opens;
- every tile of every world is shown, with every people's towns and units;
- the usual panels are replaced by the editor's panel on the left and the mini-map; the map still pans and zooms as usual;
- saving (Ctrl+S) is refused until it is closed, so a save never keeps the uncovered map by accident.

Five tabs:

| Tab | What a click on the map does |
|---|---|
| Look | Reads everything on the tile: land, resource, improvements, owner, the town and what it is building, and every unit of every people with health, orders, rank and strength. |
| Land | Lays the chosen terrain (click or drag), places or removes a resource, builds or removes a road, farm, mine or fort. |
| Units | Sets down the chosen unit for the chosen people, or removes every unit on the tile. A ship is refused on land and a land unit on water. |
| Towns | On a town: size up or down, walls, any building given or taken. On an empty tile: found a town for the chosen people, by the game's own founding rule. |
| Peoples | For any people: age, towns, units, whether met; treasury -100 / +100 / +1000; go to its capital; teach or take away any technology. |

**Closing** puts the player's own knowledge of the map back exactly as it was, unless "Keep the map uncovered when I close" is ticked. If anything was changed, borders, ports and trade networks are worked out again. If the world has been changed into one the save rules reject, the status line says why.

## How it works

- `World.seeAll` (never saved) makes the player's screen see every tile; `OpenEditor` remembers each tile's `seen` and sets them all; `CloseEditor` restores them.
- `EditorMapInput` is asked first by the map's input; `RealmGame.Update` skips meetings and gateway discovery while `editorOn`.
- Nothing in a turn reads any of it.

## What it does not ask

Changes are made as they are: no cost, technology, worker, climate or placement rule is asked (the exceptions are ships on land and founding a town). It is possible to make a world the rules would never make.

## Checks

`-hudShot <folder> -editorOnly` opens it in a real game and uses each tab as a click does: 10 probes pass, no exceptions (uncovering, End Turn refused, reading an unseen rival town, land, units, treasury, and the player's knowledge restored exactly on closing). Screens in `screens/`. Screenshots in the built game, not Unity playtesting. Not hand-played.

## Not built

Rivers by hand, moving a unit by dragging, changing who owns a town, war and peace between peoples, scenarios saved as their own files, and a button for it in the menus (Ctrl+W only).

## On the game menu, behind a password (owner, 22 Dec 2026)

The owner asked where the editor's menu was: there was none, only Ctrl+W. The game menu (Esc, or the menu button at the top
right) now has a **Dev** entry. It asks for the owner's password once in a session and then offers "Open the world editor".
Ctrl+W asks for the password too until it has been given. Only a SHA-256 of the password is kept in `DevMenu.cs`, because the
repository is public; the password is written nowhere in it. ChatGPT reviewed the code: no way round the password in a normal
run; one fault taken (the editor opened from the menu now closes a city, research or details page left open beneath it).
`-hudShot <folder> -devMenuOnly` photographs the menu, the password page, a refusal and the open page.
