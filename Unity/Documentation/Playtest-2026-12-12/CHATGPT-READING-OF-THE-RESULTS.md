## Executive verdict

**Religious victory is ending the game far too early relative to the technology tree.** I would rebalance that before accelerating research or changing difficulty. The simulation suggests that much of Paradigm Realm's later content risks going unplayed.

I independently analysed all 666 CSV rows, separating the 100 final results from the milestone records.

## 1. Five most important balance findings

### 1. Religion dominates victory

| Final result | Games | Median turn | Turn range |
|---|---:|---:|---:|
| Religious defeat | 33 | 232 | 132–297 |
| Player civilisation destroyed | 19 | 136 | 81–295 |
| Conquest defeat | 1 | 221 | 221 |
| Still running | 47 | — | 300 |
| Other victories | 0 | — | — |

Religion accounts for **62% of all completed games**, and 33 of the 34 explicitly identified victory-condition results.

Five religious victories occurred before turn 200. Twenty-four occurred before turn 250.

That is a serious imbalance between victory paths.

### 2. The victory timetable is disconnected from technological progression

| Turn | Games reaching milestone | Average rival technologies |
|---:|---:|---:|
| 25 | 100 | 1.3 |
| 50 | 100 | 2.4 |
| 100 | 98 | 7.0 |
| 150 | 84 | 12.5 |
| 200 | 80 | 17.7 |
| 250 | 57 | 22.9 |
| 300 | 47 | 29.2 |

At religious victory, surviving rivals averaged **21.9 of 99 technologies**. In 28 of those 33 games, the average was below 25 technologies.

The earliest religious victory occurred at turn 132. Even the most technologically advanced religious-victory game averaged only 33.3 technologies.

Unless religious victory is deliberately intended as an ancient or medieval rush strategy, this is much too early. The game needs meaningful opportunities for later victory paths to compete.

### 3. Territorial expansion slows considerably after the opening

Comparing the **same 47 games** that survived to turn 300 avoids distortion from earlier eliminations.

| Turn | Rival cities | Rival citizens | Rival soldiers |
|---:|---:|---:|---:|
| 100 | 4.25 | 30.1 | 9.4 |
| 150 | 4.85 | 40.6 | 11.7 |
| 200 | 5.50 | 56.1 | 13.8 |
| 300 | 6.54 | 90.1 | 16.7 |

Between turns 100 and 300, population triples while city count increases by just 54%.

The economy increasingly favours developing existing settlements. That can be desirable, but I would investigate whether settlement restrictions, available land or AI priorities are making the territorial game become static prematurely.

### 4. Wars are frequent but rarely decisive

- 83 games recorded wars between home rivals.
- 67 recorded wars involving the player.
- The 47 long games averaged 5.36 rival-versus-rival war starts by turn 300.
- Only six of those 47 games had lost any home rival by then.
- Only one game produced a conquest victory.

The AI is willing to declare war. Its ability to translate warfare into lasting strategic success deserves investigation, particularly siege behaviour, reinforcement, peace agreements and capital capture.

### 5. Rival finances become increasingly comfortable

Again using the same 47 long games:

| Turn | Average rival treasury | Average net income |
|---:|---:|---:|
| 100 | 79 | +8.1 |
| 150 | 146 | +13.8 |
| 200 | 253 | +22.3 |
| 300 | 862 | +51.1 |

**No game recorded a single surviving home-rival turn with negative gold.** Meanwhile, 79 games recorded some ration shortages.

I would investigate whether the AI has sufficient worthwhile expenditure, especially on expansion, military campaigns and infrastructure. The evidence suggests increasing financial slack, although it does not establish that gold generation itself is excessive.

## 2. Why religious victory happens so early

### The actual rule

`Unity/Assets/Scripts/FaithWorld.cs:356–369` requires all four conditions simultaneously for **20 consecutive turns**.

| Requirement | Current rule |
|---|---|
| Population | 50% of home-world population follows the faith |
| Capitals | At least half of surviving other home civilisations' capitals follow it, rounded up |
| Sacred territory | Own the holy city and two sacred sites |
| Institution | Reach level 8 |

The `p >= .9f` check looks suspicious initially, but the progress calculation reserves the last 10% for the hold period. Under ordinary arithmetic, all four requirements must be complete before the countdown begins.

The problem lies in how easily those requirements can become satisfied.

### A. Faith spreads across parallel worlds without requiring gateways

`Religion.cs:85–104`, `FaithWorld.cs:185`, `World.cs:204–211`, `Realms.cs:15,36–37`.

- Ordinary religious pressure reaches ten tiles, increasing to fifteen with Computers.
- Missionaries add 150 pressure.
- AI missionaries search for targets within twelve tiles.
- Every converted city becomes another pressure source.
- Parallel worlds are physically separated by only two map rows.
- These religious distance checks contain no same-realm or open-gateway requirement.

Consequently, geographically adjacent cities in separate worlds can spread religion across the divide, potentially before their populations have legitimate contact.

Native civilisations are also prevented from founding their own faith through the normal AI founding routine (`Religion.cs:102`).

### B. Parallel peoples can inflate institution strength

This is the most important inconsistency.

`FaithWorld.cs:140–145` calculates institution level using:

- Three temples.
- Twelve following cities.
- At least two following civilisations.
- Authority of at least 75.
- Following capitals numbering at least half the home civilisations, with a minimum of two.

**The following cities, civilisations and qualifying capitals are counted across all worlds.** The capital target is calculated using only home civilisations.

With seven parallel worlds, the standard setup supplies 21 native peoples, and the larger setting supplies 70.

Their converted cities and capitals can therefore help satisfy a requirement scaled to a much smaller home-world population of nations.

There is an important qualification. `WorldFollowers()` at `FaithWorld.cs:198` explicitly counts only realm-zero population. The separate victory capital check at line 359 also excludes native nations.

Parallel peoples can accelerate institution progression, but they do **not** directly supply the 50% victory population requirement.

### C. Other requirements are comparatively cheap

- A city adopts its leading religion at just **60 pressure**, without requiring an actual 50% follower share (`Religion.cs:88`).
- Founding immediately provides 300 pressure (`Religion.cs:82`).
- Sacred sites are selected within three tiles of the holy city (`FaithWorld.cs:132–138`).
- Holding the holy city naturally increases authority every second turn, with additional gains from sacred sites and church arrangements (`FaithWorld.cs:156–163`).
- There is no minimum technology, era or turn requirement for victory.

A successful early founder can therefore accumulate much of the victory infrastructure through ordinary development and passive conversion.

The CSV does not record individual faiths, conversion histories or institution levels, so it cannot establish how much each mechanism contributed to the 33 victories.

### My two recommended rule changes

**Change 1 — Make religious geography consistent.**

- Allow zero passive pressure across different realms while their gateways are closed.
- Require gateway access for cross-realm missionaries.
- Count only home-world cities, owners and capitals toward the existing level-eight institution requirements.
- Retain the twelve-city and three-temple requirements initially.

This removes the unintended advantage from converting otherwise inaccessible peoples.

**Change 2 — Make religious victory a mature-civilisation achievement.**

| Requirement | Current | Proposed |
|---|---:|---:|
| Home-world followers | 50% | 65% |
| Other home capitals | 50% | 67% |
| Consecutive turns | 20 | 40 |
| Founder technologies | No minimum | 45 of 99 |

I would retain the holy city, two sacred sites and level-eight institution.

The technology requirement is particularly important. Increasing conversion thresholds alone could still permit an uncontested founder to win centuries before competing victory paths become available.

These are initial tuning proposals, requiring another simulation to establish their actual effect.

## 3. Conclusions that are unsafe because of the bot

`PlaytestProbe.cs:76–110` implements a limited automation player.

I would **not** conclude that:

- **The game is too difficult for humans.** Zero player victories is unsurprising given the bot's limitations.
- **Higher difficulties are unfair.** Player destruction occurred in zero of 39 games at levels 0–2 and seven of twelve at level 7, but difficulty is also correlated with starting civilisation count through the probe's setup formula.
- **Religion is impossible for humans to counter.** The bot chooses a pantheon but never actively competes through religious strategy.
- **The player economy, settlement adviser or city management is fundamentally broken.** Their performance reflects automation without human intervention.
- **Gateways, diplomacy or alternative victory paths are unattractive to players.** The bot cannot meaningfully demonstrate their value.
- **Research must be accelerated.** The data establishes a mismatch between research and victory timing. It does not establish the intended duration of a complete campaign.

## 4. Probable bugs and technical concerns

| Finding | Evidence | Assessment |
|---|---|---|
| Invalid world state | 12 games failed `World.Valid()` | **Highest priority.** Investigate validation failures before trusting save/load integrity. |
| Unrestricted cross-realm religious spread | Distance-based pressure and missionary checks | Likely rules bug. |
| Mixed-world institution counting | All-world qualifiers against home-world targets | Likely rules inconsistency. |
| Severe turn-time spikes | 78 slow-turn reports across eight games, worst 9.94 seconds | Significant performance issue. Games 78 and 88 deserve profiling. |
| Cityless surviving rivals | Games 47, 70 and 90 | Investigate stranded units or failed resettlement. `Victory.cs:15` deliberately allows survival through units alone. |
| Final turn numbering | All 47 unfinished games have final rows at turn 301 | Probe bookkeeping issue arising from turn advancement. Use the turn-300 milestones for comparisons. |

The 12 invalid worlds comprise eleven unfinished games and one religious defeat. Excluding the eleven invalid unfinished games still leaves average rival research at **27.7 technologies** at turn 300, so the main pacing conclusion remains intact.

No crashes or recorded End Turn exceptions appeared in the error log.

## Recommended priority

1. Diagnose the twelve invalid worlds.
2. Correct cross-realm religion and institution counting.
3. Rebalance religious victory.
4. Repeat the same 100 seeds to at least turn 600, recording religious progress, individual victory requirements and founder technology counts.
5. Investigate military decisiveness and late-game AI spending.

**I would leave global research speed unchanged until that repeat test.**

### Evidence reviewed

- `Unity/Documentation/Playtest-2026-12-12/run/games.csv:1–667`
- `Unity/Documentation/Playtest-2026-12-12/run/errors.txt:1–93`
- `Unity/Assets/Editor/PlaytestProbe.cs:52–72,76–110,136–149`
- `Unity/Assets/Scripts/FaithWorld.cs:130–145,156–163,185–198,356–369`
- `Unity/Assets/Scripts/Religion.cs:82–104`
- `Unity/Assets/Scripts/Realms.cs:15–37,139–163`
- `Unity/Assets/Scripts/World.cs:204–211,818`
- `Unity/Assets/Scripts/CivLore.cs:303`
- `Unity/Assets/Scripts/Victory.cs:15`

This was a read-only analysis of existing automated results and source code. I could not verify human gameplay, reproduce the invalid worlds, or measure the proposed changes. No files were changed, and no builds or Unity sessions were run.