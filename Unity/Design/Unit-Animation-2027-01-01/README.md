# Every home-world unit in motion (1 January 2027)

Owner: "every single unit type in the payers starting world needs to be animated, refer to human physiology online".

## Built, at no cost (`UnitMotion.cs`, `UnitMotionMap.cs`)

All 29 home-world types now move when they walk or sail, and every one that fights has a blow or a shot.

- **Walking** without painted frames (Swordsman, Pikeman, Crossbowman, Musketeer, Infantry): the body rises twice in a stride, lowest with
  both feet down and highest over the standing leg, leans into the walk and sways from leg to leg.
- **Riding** (Cavalry): a canter's rock, once a stride. **Engines** shudder instead of bouncing.
- **A blow** is wound up, driven through and recovered. **A gun** kicks at once and settles slowly, with flash, smoke, shot and impact.
  Catapult and Trebuchet throw a stone in a high arc. The one who is struck gives way.

These move a whole picture. They do not bend a knee or an elbow: that needs painted clips.

## The painted clips still missing (about 20 credits each)

| | Units | Clips | Credits |
|---|---|---|---|
| 1. Walk | Swordsman, Pikeman, Crossbowman, Musketeer, Cavalry, Infantry | 6 | 120 |
| 2. Attack | Scout, Rifleman, Swordsman, Pikeman, Crossbowman, Musketeer, Cavalry, Infantry; the arms of Catapult and Trebuchet | 10 | 200 |
| 3. Guard | Rifleman, Swordsman, Pikeman, Crossbowman, Musketeer, Cavalry, Infantry | 7 | 140 |
| 4. Civil work | Settler making camp, Medic tending, Priest blessing | 3 | 60 |
| 5. Falling | thirteen fighting types | 13 | 260 |

**Everything: about 780 credits. Steps 1 and 2, which show most: about 320.** Repeats of a bad clip would come on top. The four
redrawn units already agreed (Priest, Medic, Warrior, Worker; up to 260 credits, 7 spent) are separate; Medic's and Priest's work may be
among theirs. Ships, wheels, tracks, guns and smoke stay in code.

## What the clips must show

- Walk: each foot is down about 60% of the stride; twice in it both are down; knee bends about 60 degrees as the leg swings; arms opposite to legs.
  [Gait cycle](https://en.wikipedia.org/wiki/Bipedal_gait_cycle), [Calstate](https://pressbooks.calstate.edu/humanneuromechanics/?p=48)
- Blow: legs, hips, trunk, shoulder, arm, in that order. [Frontiers](https://www.frontiersin.org/articles/10.3389/fspor.2022.975107/pdf), [PMC3445080](https://pmc.ncbi.nlm.nih.gov/articles/PMC3445080), [lunge](https://pubmed.ncbi.nlm.nih.gov/29249174)
- Axe: hands slide together as it falls, knees give. [US Forest Service](https://www.fs.usda.gov/t-d/pubs/htmlpubs/htm99232823/page04.htm)
- Horse: walk four beats, trot two, canter three; the rider follows the saddle. [Montana State](https://animalrangeextension.montana.edu/equine/locomotion.html), [PMC6826507](https://pmc.ncbi.nlm.nih.gov/articles/PMC6826507), [PMC7446812](https://pmc.ncbi.nlm.nih.gov/articles/PMC7446812)
- No good source was found for drawing a bow, a rifle's kick or shovelling.

Photos and checks: `-hudShot <folder> -motionOnly`.
