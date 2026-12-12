## Findings, most serious first

1. **Saving unnamed presets silently overwrites earlier designs.** `HeraldryUI.cs:81–84, 188–189`, `World.cs:264`. `World.CleanName("")` returns `"Verdant Union"`, so the fallback to `"Design 1"` is unreachable. Save two different designs with the name field blank. The second replaces the first without warning.

2. **Dragging can move the wrong layer.** `HeraldryUI.cs:153–166`. Hit-testing uses a square bounding box, ignoring the symbol's actual mask, transparency, rotation and outline. Put a ring above a star at the same centre. Dragging the visible star through the ring's hole moves the ring instead. A large foreground symbol can intercept virtually the entire canvas.

3. **The charge renderer is not universally pixel-identical.** `Heraldry.cs:84–85`, `FlagUI.cs:33–34`. The sampling expressions use different floating-point operation orders. For a 42×84 charge, Small, Centre, destination pixel `(42,32)`:
   - Legacy samples source `(6,43)`.
   - Layered samples source `(5,43)`.

   Different alpha or brightness at those source pixels produces a visible difference, potentially affecting neighbouring outline pixels too. Use the original arithmetic for untransformed legacy charges.

   **Important qualification:** I checked both sampling expressions against all 32 shipped PNG dimensions, all three sizes and all four positions. I found no differing source indices for those assets. I also found no discrepancy in the existing shape equations, outline growth, tint, rim or cloth shading at 96×64.

4. **Undo/redo can leave a restored layer unselected.** `HeraldryUI.cs:65–66, 118, 206, 211`. Delete the last remaining layer, then Undo. `hLayer` remains `-1` because `Mathf.Min(-1,0)` is `-1`. The symbol returns but its inspector disappears. Adding the first layer, undoing and redoing produces the same result.

5. **The test can fail to restore the original flag.** `HeraldryShot.cs:13–14, 67–69`, `Heraldry.cs:112–113, 118, 185`. Start with a valid emblem-free legacy flag retaining Large, Canton and outline enabled. Conversion produces an empty layer list. Restoration resets size, position and outline to zero. The test's final assertion fails and the original stored values are lost. It also assumes the original flag has no layers, so an initially layered flag fails the final assertion.

6. **Legibility advice makes incorrect claims.** `Heraldry.cs:148–153`, `HeraldryUI.cs:183–185`. A centred 300% shield can extend beyond the flag without triggering the edge warning. Conversely, a 20% shield at `x=55`, `y=500` fits but triggers “hangs over the edge.” The check uses centre position alone. Additional advice is also inaccessible once the panel displays “and N more notes.”

7. **The previews misrepresent actual gameplay sizes.** `HeraldryUI.cs:177–181`, `HudTheme.cs:469`, `VisualOverhaul.cs:228–231`. The advertised city-plate preview is 36×24, whereas the actual plate flag is 15×10. Neither map preview shows that size. Army flags scale with unit size, unlike the fixed 72×48 preview. Fine detail can therefore appear readable in the editor and disappear in play.

8. **The painted-charge test overstates its coverage.** `HeraldryShot.cs:15–18`. `pos%2` checks only one outline setting per position, giving 384 comparisons instead of 768. It also silently skips missing legacy masks. The test can report that every charge matches without comparing every combination. `HeraldryChecks.cs:26–29` exercises both outline settings using synthetic art only.

## Save compatibility, IMGUI and caching

- **Save compatibility:** I found no `World.Valid()` failure for correctly generated old or layered saves under the proposed integration. The serialization choices are appropriate. However, `Flags.cs:121` validates only the legacy fields, and `Heraldry.cs:176–179` ignores `flagVersion`. A save containing only an invalid layer symbol such as `999` passes the existing flag validation and displays an empty field after cleaning. `LayersValid()` is never connected to `World.Valid()`.
- **Undo and drafts:** I found no shared mutable layer references between presets, undo snapshots, drafts or applied designs. Apply and Cancel restore the expected flag data in ordinary use.
- **IMGUI:** All three text fields use `"rename"` (`HeraldryUI.cs:132,188,217`), matching both hotkey guards. I found no definite overlapping button interception, unmatched group or scroll-view termination, or Layout/Repaint failure caused by the loop breaks. Slider undo grouping depends on physical mouse state at Repaint (`117`) rather than slider capture, which needs runtime testing.
- **Texture lifetime:** `HeraldryUI.cs:33–41` destroys the shared texture cache without clearing `layeredFlags`. This leaves stale references after eviction, but the Unity null check at line 40 should regenerate destroyed textures. I could not establish a visible use-after-destroy failure from the code alone.

## Section 8 omissions

| Brief | Missing or incomplete |
|---|---|
| §8, line 160 | Narrow-resolution column-to-tab adaptation. The workspace has fixed coordinates throughout. |
| Lines 165–177 | Seals and sceptres are absent from the authority library. No knowledge-dependent symbol filtering exists. |
| Lines 179–189 | No distinct simple/optional advanced editing mode. Secondary symbol colours are absent, although the requirement is conditional on asset support. |
| Line 192 | Actual city-plate-size preview and representative gameplay-scale validation. Existing painted charges remain at most 128 pixels across. |
| Line 195 | Leader traits and difficulty remain on the identity page under the described installation, instead of moving to Empire Overview. |
| Line 203 | Version-aware layer migration and complete target-size rendering tests. |

The optional custom colour picker, additional identity fields and historical flag evolution are also absent, but the brief explicitly makes those optional.

**Verification limits:** Read-only source review and independent sampling arithmetic checks. I did not compile, run Unity, execute the staged tests or verify actual Unity serialization, IMGUI event sequencing or texture destruction timing. No files were changed.