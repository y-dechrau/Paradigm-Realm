## Recommendation — local muster, national service

Keep the national arms programme. Make every formation draw its people from a particular city. **A city supplies the soldiers, the civilisation equips and supports them, and their families feel their absence.**

Use existing service points throughout. A Warrior costs one, a Horseman two and a Warship three. No additional manpower currency.

### 1. City muster

Each city has a maximum number of service points it can supply.

| Contribution | Service |
|---|---:|
| Every city | 1 |
| Every two citizens | +1 |
| Established for 25 turns | +1 |
| Barracks | +1 |
| In disorder | No new recruitment |

Cap muster at the city's population, except that the capital always has at least two places.

A new population-three settlement supplies two service. A population-eight established city with Barracks supplies seven.

Use `City.age`, which already supports border growth. Keep connectivity an indirect advantage through existing economic and happiness penalties. Requiring roads would make frontier defence unnecessarily difficult.

**Home city already exists.** `Unit.homeCity` is assigned by `Deploy`. Count serving formations against their home regardless of location, plus outstanding local reservations. Refits consume only additional service against the original home. Replacements consume none.

Rank eligible cities by free muster descending, then happiness, age and ID. Respect an eligible player preference. Keep unavailable cities visible below.

*World.cs:8–12, 453–459; EmpireBalance.cs:44; Forces.cs:18–23, 80–98, 112–127, 160–168.*

### 2. National hard limit

Retain `ServiceCapacity`, including Expansive and mobilisation. Add two deductions.

```text
P = Citizens(owner)
U = sum of UnhappyCitizens across owned cities
B = existing ServiceCapacity(owner)
D = max(0, -net income - floor(treasury / 10))

Limit = max(2, B - floor(U / 2) - D)
Free  = Limit - ServiceServing - ServiceReserved
```

Every two unhappy citizens remove one service place. Savings can sustain ten turns of deficit. Surplus wealth never buys extra population capacity.

Use `BudgetDetail(owner).Net`, `Treasury(owner)` and existing army upkeep. **Avoid recursion:** `BudgetDetail` already calls `ServiceShortfall`. Calculate the economic deduction from budget before the shortfall charge, keeping that charge exclusively against the original population ceiling.

Never delete existing armies when limits fall. Block additional service. Guarantee a zero-army civilisation with a city an emergency Warrior, overriding disorder and financial restrictions, with normal arms cost and upkeep.

*Forces.cs:41–48, 85–93; EmpireBalance.cs:250–258; Diplomacy.cs:122; Statecraft.cs:89.*

### 3. Happiness cuts both ways

Keep `GarrisonContent` unchanged.

- Population 6–12 loses one content place without protection within two tiles. Population 13+ loses two.
- Occupying soldiers relieve up to two occupation penalties.
- Martial law retains government limits and its half-population ceiling.

Add **conscription pressure** based on serving home service, excluding reservations.

```text
Allowance = max(1, floor(population / 3))
Mobilised allowance = max(1, floor(population / 2))
Penalty = ceil(max(0, serving - allowance) / 2)
```

An eight-person city supplying five service loses two content places in peace, one mobilised. Apply through `ContentSlots`. Actual unhappy citizens depend on spare content places.

Death or disbandment releases pressure immediately. Keep mobilisation's existing production sacrifice and minimum duration. No separate wartime exemption.

*Garrison.cs:9–14, 24–39; World.cs:453–459; Forces.cs:27, 134–137; CityCare.cs:10–17.*

### 4. Rivals

Keep `SoldierLimit` as the strategic target. Change `FormationChoice` to evaluate legal **unit–city pairs**. Prefer threatened cities, then cities avoiding another unhappy citizen, then spare muster.

- Try cheaper formations when preferred ones fail.
- Allow refits when recruitment fails. The current early return can prevent this.
- Redirect stranded orders before adding more.
- Mobilise only when it actually opens a usable recruitment option.
- Preserve existing queue limits and ranged-unit preference.

Apply identical rules to both sides.

*ForcesAI.cs:12–32; Forces.cs:139–168.*

### 5. Saves

**No new persistent fields required.** Reuse `homeCity`, `age`, `ForceOrder.city` and `service`. Current `World.SaveVersion` is 48 (`Dimensions.cs:81`). Bump to 49 for deterministic migration.

For formations with zero, missing or foreign homes, assign the nearest owned city with spare muster, otherwise the nearest owned city, breaking ties by ID. Repeat upon home-city loss. Preserve excess armies and paid orders. Leave civilian home fields untouched.

### 6. UI

Replace both cycling buttons with one shared scrollable picker.

**Forces summary**
```text
Service  12 / 16
9 serving · 3 reserved · 4 free
Population 19 · Mood −2 · Economy −1
```

**Programme**, retaining the existing two-line space beneath progress
```text
0 / 45 arms · in 2 turns
Zarevan · 1 reserved
```

**City picker**
```text
Zarevan     3 free · Pop 8
Golrida     1 free · Pop 4
Westhaven   Needs 2 · 1 free
Eastford    In disorder
Ironhill    No port
```

**City Why?**
```text
Conscription (5 serving)       −2
Martial law                    +1
```

Use fixed status columns, measured text fitting and full-name tooltips. Keep detailed calculations in hover explanations.

*MilitaryScreenUI.cs:47–53, 108–125, 144–149; ForcesUI.cs:23–25.*

### 7. Risks and first release

The principal risk is a recruitment–unhappiness spiral. Compare identical seeds before and after, measuring army strength, disorder, recruitment failures, bankruptcies and stranded orders. Target median rival strength within 10% at turns 50, 100 and 170. Preserve the existing era-one window of 50–155 turns and fewer than 75% Warriors at turn 170.

Extend `ForcesChecks.cs:35–51` and `EmpireChecks.cs:187–206`.

**Cut initially:** casualty grief timers, individual recruit pools, connectivity requirements and additional military buildings. Keep age, Barracks and conscription. Those deliver the owner's request directly.

Read-only review completed. No files changed, simulations run or Unity layout verified. The proposed numbers are starting balance values.