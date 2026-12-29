# One .exe for testers (29 Dec 2026)

Owner: "please add it as a .exe". The tester zip in one file: a small unpacker (`Unpacker.cs`) with the zip laid behind it. It asks where the game's folder should go, unpacks it there and starts the game. No administrator, nothing written outside that folder.

Make it again: `build.ps1 "<tester zip>" "<out.exe>"` (Windows' own compiler). The zip must hold one folder named as `Pack.Folder` in `Unpacker.cs`; change that name and the version words for a new version. The result goes in `Tester copy`, not in git (303 MB).

It is not signed, so Windows and browsers may warn about it more than about the zip, and Smart App Control may refuse it outright on a tester's PC. Then send the zip.

A copy already unpacked is never overwritten: the new one is made beside it under a free name, and an unpacking that is stopped leaves nothing behind (ChatGPT's review; it also found that network folders failed, mended but not tried on a real network folder).
