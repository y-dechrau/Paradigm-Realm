# Improvements keep the hill (20 December 2026)

Owner order: mines and other improvements must work with the landscape; a hill stays a hill.

Cause: nothing in the rules flattened the hill. The mine, fort and camp pictures each carry their own flat hexagon of painted ground and were drawn most of a tile wide, which covered the slope.

Now, on a hill tile only (`HillImprovementArt.cs`, `ImprovementArt.cs`): the picture loses its painted plate (`plates-cut.png`: above as painted, below as used on hills), is drawn at about half a tile, and stands on a place of the hill's own ground at that place's height. The hill's height is still never read from an improvement. Level ground is unchanged.

`hills-256.jpg`, `hills-128.jpg`: mines, forts, timber and stone camps on hills round a town (`-hudShot <folder> -improveOnly`).

Not checked: Unity's own test run; mountains and river tiles are unchanged and were not re-shot.
