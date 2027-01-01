# A hellscape, touching borders and farms on one bank (1 Jan 2027)

Owner's orders: "the magma fields look like volcanoes, the tiles should be magma with some volcanoes"; "i dont think that the demon world looks like a hellscape"; "rework where borders of two or more civs meet. there shouldnt be a gap"; "no tile improvement (excluding bridges and dams) should cross a river"; "the direction arrow shouldnt be so pixelated".

Drawing only: no rule, save or yield changed.

- **Magma** (`MagmaFields.cs`): a Magma tile is flat molten rock with dark plates of crust. A volcano stands only on the tile that is highest-numbered within two tiles in a field of three tiles or more: 54 of 348 on the test map, where every tile had one. It glows, bubbles and throws sparks.
- **The Depths** (`HellGround.cs`): charred crust with glowing cracks (Cinder plains), sinew-like floor (Bloodroot), sulphur crust (Brimstone flats), fields of skulls with pools of blood (Soulfen), glassy shards (Obsidian). A burning sky stands behind the world's rim; standing fires, sparks and smoke; a red dusk at the screen's edge. New recoloured pictures `hbone-*`, `hsulf-*`. No lightning (a turn is many years) and no real faith's signs. The owner's four pictures were used for mood only.
- **Borders** (`BorderGround.cs`, `BorderGroundMap.cs`): where two or more peoples' lands touch, both draw to one shared line, each its own half, with no strip between. Toward land nobody owns the border is as before.
- **Farms by rivers** (`FarmBanks.cs`): the fields of a farm on a river tile lie on its wider bank, and no field runs on across a river, a neighbour's included. Mines, forts and camps already stood on the dry part.
- **Back arrow** (`KitArrow` in `UiKit.cs`): a smooth, pointed pen stroke in the lettering's gold, in place of five small squares; every small arrow of the same kit changed with it.

ChatGPT's review (read-only) found seven points; all were taken: a river with no neighbour counted as dry land, a spring's line left a bare strip, glass stripes jumped at the world's seam, the sky was painted when not in view, three small savings.

Checked in a csc-built copy, not in the Unity editor: 36 rule checks; `-infernalOnly` 24, `-riverFarmOnly` 2 (new), `-borderOnly` 2, `-volcanoOnly` 3, `-groundOnly` 7, `-realmOnly` 60, `-setupOnly` 92; photographs looked at. Not hand-played.

![The Depths](depths.png)
![Farms by a river](river-farms.png)
![Borders](borders.png)
