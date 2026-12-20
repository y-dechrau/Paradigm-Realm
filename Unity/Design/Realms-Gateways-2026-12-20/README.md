# Gateways: one picture for a pair, and the Realms page (20 December 2026)

Owner orders: "what ever gate sprite a unit passes through the same gate sprite should be on the other world", and the Realms tab should tell what is known of each gateway by its kind and world, with orders for gateways inside your borders, for the player and the rivals. Designed with ChatGPT (`chatgpt-design.md`).

## One picture for a pair
`World.ShownSite` (GateSites.cs). Each end keeps its own saved site (where it may stand, its facing, the Iris's water). What is drawn and named at both ends is the pair's one design: the home world's end decides, except that an Iris standing in water decides for its pair. Nothing is saved or moved, so older saves show it at once. A borrowed design stands upright on the tile's middle; the Iris on land keeps its ring of water as a pool (`iris-home-end.jpg`, `iris-far-end.jpg`).

## Realms > Landmarks and gateways
`RealmGatesUI.cs`. A second tab on the Realms screen (only in games that have other worlds). Each place shows what your people know:
- rumour: the travellers' tale only;
- unexplained landmark: picture, where it stands and whose land, what was seen, how far its study has come (never called a gateway);
- seal read: the world beyond and what kind of world it is, the kind of seal, state and timetable, danger, what opening needs, what fails beyond;
- open: who can pass, loads carried, your colonies beyond, what is confirmed.

## Orders (GateOrders.cs)
Only for a place inside your borders: send the nearest Scout, Medic or Priest to study it; have the nearest town investigate or repair it; send a spare soldier to hold a shut gateway or stand guard beside an open one; open the seal orders panel; close it; buy another people's reading. Every order goes through the rules the map already uses, and a blocked order says why beside its button.
Rivals: Scouts go first to unexplained places in their own land, and a spare soldier is posted beside an open gateway in their land (never a town's last soldier).

## Owner decision, 20 December: keep needing a unit
Borders give command from the screen, but the work still needs the people it always needed: a unit must stand on a gateway to steady, force or close it. ChatGPT advised this and it is what is built. Asked whether orders from the screen should work with nobody standing there, the owner answered "Keep needing a unit".

## Taken from ChatGPT, and not
Taken: the home end decides the picture, nothing saved or moved, tiers of knowledge, orders through existing guarded rules, a guard posted beside (not on) an open gateway, rivals favouring their own gateways.
Not taken: its Map / Discoveries / Colonies three-tab layout (one new tab; colonies stay on Gates and colonies), and a drawn stone base under mountain designs on foreign ground (their own painted rock is used).

## Checked
`GateSiteChecks` (both ends show and name one design, the home end decides, no saved site changes): pass in the built game. Screenshots from the owner's save. Not checked: every design on every far-world ground, the orders played by hand.
