# The game's icon (30 December 2026)

The owner asked for an icon of a gate and chose **Gate A**: the Mountain Shutter with a glowing blue edge and black liquid in its opening. ChatGPT, shown the three designs (`three-gate-icons.png`), also preferred A; its advice to enlarge the gate and thicken the blue edge was taken.

- `ParadigmRealm-Gate.ico` (256 to 16 pixels) also lies in the Work File's `BUILDS\0.29`, and the desktop shortcut "Paradigm Realm v.0.29" uses it from there. **Keep that file when the build folder is replaced**, or the shortcut loses its icon.
- `gate-a-1024.png` is the picture to set as Default Icon in Unity's Player Settings at the next editor build. Until then the program file itself still carries Unity's icon.
- **Do not write the icon into `ParadigmRealm.exe` by hand**: the file is unsigned and Smart App Control is on, so a changed file may be blocked.
- `IconMaker.cs.txt` and `make-icon.ps1.txt` made it from `Resources/Gates/gate-03-active.png` and `BlackLiquid.cs`.
- **Windows remembers an icon by its file name.** A first, faulty file called `ParadigmRealm.ico` left a black square on the desktop even after it was put right. A changed icon needs a new file name, and the shortcut pointed at it.
