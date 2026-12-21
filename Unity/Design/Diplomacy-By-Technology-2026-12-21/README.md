# Diplomacy by technology, the exchange of maps, and varied starts

Owner order, 21 December 2026: "commercial pacts should not be available so early in the game, map sharing and other deals should be reliant on varying technologies. the spawn point of the player should be random, not on the equator every time. confer with gpt research and develop these ideas. find out when in history certain diplomacy strategies were implemented and use other games to fit it in".

**Rules.** No save version change (`DiplomaticPair.mapsTurn` loads as 0). Code in `DiplomacyTech.cs`. On in games from the menu and on loading (`EnableDiplomacyTech`); `World.New` alone keeps the old rules, as older checks expect.

## 1. Research

Earliest well-attested examples, and how other games unlock the same thing. Dates and game facts are from ChatGPT's research (`CHATGPT-ADVICE.txt`, with its links) and general knowledge; the links were not opened and checked one by one in this work.

| Practice | In history | In other games |
|---|---|---|
| Peace and border treaties | Lagash and Umma, about 2450 BC; Egypt and the Hittites after Kadesh, about 1259 BC | Civilization IV and Europa Universalis IV: no technology |
| Defensive alliance, calling an ally to war | The same Egyptian-Hittite treaty promised help against enemies | Civilization IV: Military Tradition. Civilization V: Chivalry. Civilization VI: Civil Service |
| Trade on credit | Old Assyrian merchants, about 1900 BC | Civilization IV: gold in deals needs Currency |
| Commercial treaty | Ebla and Abarsal, about 2400 BC; Rome and Carthage, 509 BC; standing privileges of trading leagues in the Middle Ages | Civilization VI: economic alliance needs Civil Service on both sides |
| Right of passage | Safe conduct for the Greek army in Persia, 401 BC | Civilization IV: Writing, either side. Civilization V: Civil Service. Civilization VI: Early Empire |
| Resident envoys | Messengers are ancient; permanent embassies began in Italy about 1450 | Civilization III and V: Writing. Civilization VI: Diplomatic Service for embassies |
| Exchange of maps | Spain and Portugal agreed matching charts at Zaragoza, 1529 | Civilization III: Map Making. Civilization IV: Paper, either side |
| Research agreements | Shared observation of the transit of Venus, 1761; the Metre Convention, 1875 | Civilization V: Education (after an embassy and friendship) |
| Claims as a just cause | Lagash over the Gu-edina, about 2450 BC | Europa Universalis IV: fabricated claims. Civilization VI: a later civic |

History would allow almost all of it very early. Games delay the standing institutions for pace; that is what the owner asked for, and what is done here.

## 2. What is built

| Dealing | Technology | Who must know it |
|---|---|---|
| Peace; gifts of gold; naming a rival; Withdraw, Make way, Stop a war and Send aid requests; talks over land and timber | none | |
| Asking another people to join a war | Bronze Working | either side |
| Non-aggression pact | Writing | either side |
| An envoy at their court | Writing | the sender |
| Open borders | Code of Laws | either side |
| A claim on a town | Code of Laws | the claimant |
| Payments by the turn and resources in a trade deal; the Share a resource request | Currency | either side |
| **Exchange of maps (new)** | Mathematics | either side |
| Defensive pact | Feudalism | both |
| Research agreement | Education | both |
| **Commercial pact** | **Banking** | both |
| Gate access pact | as before | |

- For the player and rivals alike, through `OfferProblem`, `RequestProblem`, `EnvoyReason` and `ClaimReason`.
- **Only new dealings wait.** A pact, envoy or claim that already stands, stands; an envoy can always be recalled. An offer still unanswered from before is judged by the new rule when it is answered.
- Reparations by the turn in a peace are not held back, so a war can always be ended.
- The Court shows the reason on each line ("Both sides need Banking."), by the name the game's world gives the technology (`TechnologyCatalog.Called`). Each of the eight technologies says on its research card what it opens (`DiplomacyGain`).
- Before this, the research agreement waited for Writing and the defensive pact for Code of Laws; nothing else waited for anything.

### The exchange of maps

Court > Diplomatic Actions > **Exchange Maps**. Each side copies the other's map of the home world; the button says how many tiles each would gain. A leader agrees if any pact stands between you or its opinion of you is 10 or more. Once every 20 turns with each people. Rivals exchange among themselves every tenth turn.

- The land is shown as it is now, with towns; nobody's units are shown and nothing is "in view".
- Gateways are on nobody's map, so an exchange never sets off a discovery.
- Other worlds are never exchanged.

## 3. The player's start

- **Flat maps**: the player's start was always the candidate nearest one fifth of the way across and **exactly half-way down**. That is the equator every time. It is now a row drawn from the seed between about a quarter and three quarters of the way down (`StartRowFor`), also in three-civilisation games, which used three fixed places.
- **Globe maps**: the player was given the best-scoring site on the map. Over ten seeds that already lay between rows 0.25 and 0.68 of the height, so it was not always the equator, but it was always the richest land. The player now takes the good site (at least 70% of the best score, in a habitable climate) nearest the drawn row.
- Rivals' places are chosen as before, after the player's. The same seed still gives the same world.
- Only games from the menu (`World.variedStarts` is set round its `World.New` call), so seeded check worlds keep their starts.

## ChatGPT's part

**Taken**: Banking for the commercial pact with ordinary trade kept earlier; "both sides" for the three late pacts and "either" for the rest; Bronze Working for the call to war (alliances in war are ancient); Send aid left free, since it is a gift; gate payments by the turn apart from the kind of deal, so gifts and passage in a trade deal are not held back; `LearnTile` for the maps, only tiles not yet known, no change to what is in view; the finding that flat maps fix the player's row.

**Not taken**: a different technology for every single dealing (Philosophy for envoys, Engineering for passage): Writing and Code of Laws each open two. Its suggested start fix, swapping the player's place with a rival's: a drawn latitude was used instead. Three ways round the rule are left open on purpose and are for the owner to judge: timber deliveries agreed in talks over land (`ValleyProposals`, `ValleyTalks`), and the open borders a gateway negotiation grants (`GateExpedition`).

## Checks

- `DiplomacyTechChecks` (`-ruleChecks`): every pact with neither, one and both sides knowing; payments, requests, envoy, claim; a standing pact left alone; the exchange of maps (technology, refusal, what is learned, the wait, the save); starts over ten globe seeds and eight flat seeds. 15 rule-check sets pass.
- `-hudShot <folder> -dipTechOnly`: the Court early and late in a real game; 5 probes pass (`screens/`).
- Rule checks and screenshots in the built game, not Unity playtesting. Not hand-played.

## Not measured

Whole games were not run. Rivals now sign nothing but peace until they know Writing, and no commercial pact before Banking: their gold, their wars and how soon the first pacts appear are unmeasured. Every number (20 turns, opinion 10, 70%) is a first guess.
