# One faith, one page (proposal, 30 December 2026)

**Status: a proposal. Nothing of this is in the game. It waits for the owner's word.**

Owner: "i still think that the religion aspect of the game is way to complex, there are too many submenus, consult with GPT and
research other games that implement highly successful but simple and effective systems". Third time asked (26 Nov, 29 Dec): the
earlier passes tidied screens and kept every rule. This one cuts rules.

Pictures: `new-religion-page.png` (mock-up, made from `mock.html`; numbers and names in it are examples), `today-1-your-faith.jpg`,
`today-2-peoples-ways.jpg`.

## Today
Nine pages (2 tabs, 6 faith pages behind them, 1 page of practices and vows). 6 pantheons, 23 faiths, 5 core beliefs, 10 social and
6 economic doctrines, 7 afterlives, 18 doctrines in a tree, 8 institution levels, authority, church and state, 4 policies, faith
events, reform and schism, missionaries, priests, 4 buildings, pilgrimage, council, condemnation, clergy, treaty, holy war; and beside
it four traditions with favour, commitments, practices, houses and vows.

## What other games show
- Civilization IV: a faith spreads by itself, helped by trade routes; the player's standing choice is one state religion, which gives
  happiness and warms or cools neighbours. (Apolyton 2005 preview; GamePressure guide.)
- Humankind: spread is wholly passive; one tenet is picked at each of four tiers. One guide still found it "tacked on": it needs to matter.
- Civilization VI and VII: player threads complain of moving missionaries city by city and of conversions with no answer.
- Old World's own religion page could not be read, so nothing is drawn from it.

## The proposal
1. **Faith is one bar, not money.** Cities, Shrines and Temples fill it. A full bar is one choice. Four in a whole game, each bar dearer.
2. **First choice: a faith.** With Mysticism known: three of the 23 suggested by the land, "show all" beneath, or join a faith already
   in your towns. Its gift works in every city that follows it. No pantheon first, no technology for each faith.
3. **Then three teachings**, one of three each time:
   - Shared Bread (+1 food), Sacred Craft (+1 production), Open Hearth (+1 content), in following cities with a Shrine
   - Keepers of Knowledge (+2 science), Honest Measure (+2 gold), in following cities with a Temple; Travelling Voices (spreads a quarter faster)
   - Golden Road (+1 gold) or Great Library (+1 science) for each foreign city that follows, at most 15; Common Brotherhood (+10 opinion
     with peoples of your faith)
   After the fourth, faith strengthens spread.
4. **Faith spreads by itself**, by nearness, roads and trade. A Temple makes it stronger and helps a city hold to its faith.
5. **Two buildings**, Shrine and Temple, built like any other.
6. **One switch**: Welcome other faiths (+1 content in your cities of another faith, +5 opinion with its founders) or Keep to our own
   (spreads half again as fast at home, -5 opinion with other faiths).
7. **Victory by faith stays** with its New Game choice, but asks only for people and rival capitals held for the same turns; the holy
   city, sacred sites and institution level go.
8. **Traditions, practices, houses and vows are retired.**
9. **One page**, no tabs, no pages behind it. No religion pop-ups except the short notice that a choice is ready.

The interesting question it leaves: a rival who takes up your faith gets its gift, but becomes a friend and brings victory nearer.

## ChatGPT (read-only, 30 Dec)
Taken: no city-count gates on the choices (they reward the large twice); joining an existing faith; every following city spreads, Temples
only strengthen; faith must keep a use after the fourth choice; the nine teachings; retiring the traditions wholly; dropping the hidden
victory conditions. Not taken: renaming the faiths of older saves (the owner had them keep their names, 29 Dec); removing the Priest
entirely (kept as a healer and for the rite at a gateway, no longer bought with faith and no longer preaching).

## Needs care when built
`Religion.cs`, `FaithWorld.cs`, `FaithBuildings.cs`, `Priests.cs`, `Doctrines.cs`, `Lifeways*.cs`, `Gods.cs`; the priest's rite costs 100
faith (`Realms.cs`) and needs another price; `KingdomUnits.cs` (Bishop, sermons, units that ask for another faith); `CivLore.cs` (peoples
with faith bonuses); technology cards that promise faith things; border influence reads faith (`Religion.cs`, `CityInfluence`); vows forbid war
(`Diplomacy.cs`); Monasteries and Cathedrals already standing (keep their yield, build no more); tutorial (`Tutorial.cs`,
`TutorialGame.cs`); a new save version that keeps each faith, its founder and followers.
Order: rules, save step and checks; then buildings, units, gateways, peoples, technologies; then spread, rivals, diplomacy, victory; then
the one page and removal of the old pages; then old saves and a full check. All numbers are first guesses, unmeasured.
