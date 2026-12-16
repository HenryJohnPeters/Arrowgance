# Premium eras: The Extended Warranty

**Status: Pyramid Schemes is built; the other four eras are a design proposal.** This page sets out
the five new eras and their 100 contracts. The Pyramid Schemes table records the missions as built;
the decisions taken are listed at the end.

## The offer

| | |
|---|---|
| Name | **The Extended Warranty** |
| What it is | A non-consumable purchase: five further eras, 20 contracts each, 100 in total |
| Product id | `arrowdynamics.warranty` |
| Suggested price | £4.99 (see open decisions) |
| Pitch | "The Old Yew came with no instructions and one previous owner. This is the small print." |

The name follows from the bow's own description in `Balance.Bows`: *"Came with no instructions and
one previous owner, deceased."* The premium arc is about that previous owner.

## The story thread

The launch campaign ends in 2491 with the bow going quiet, and the narrator saying the hero was
right not to trust it. In the Extended Warranty the bow starts up again, and he notices that
somebody has been here before him.

* In each premium era the client has met, or heard of, an earlier archer with the same bow: a
  woman who did the same work, charged more, and always said she was about to retire.
* The final era takes him to the end of history, where he meets her. She is **Wenna Fletcher**,
  the previous owner. "Deceased," she points out, "is a strong word."
* Wenna's problem is **the Curator**. He has been taking the best pieces of every century for his
  Museum of Everything. Some of those pieces are the hero's former clients. When the collection
  is complete, he closes the doors and history stops.

The final era calls back to the whole game: freed clients from every era, galleries built from each
era's set pieces, and a boss arena holding one exhibit from every age. It also reuses existing art,
which keeps the cost down.

## The five eras at a glance

| # | Id | Name | Period | Client | Antagonist | Signature mechanics |
|---|---|---|---|---|---|---|
| 7 | `egypt` | **Pyramid Schemes** | The Nile, 1250 BC, give or take a dynasty | Khentet, Overseer of Royal Works | Vizier Merenkau | Cranes and sand hoppers, bronze sun-mirrors, doors opened by weight, sluices and the Nile, loose obelisks and colossi |
| 8 | `norse` | **Norse Code** | Norway, AD 880, the dark half of the year | Thorunn, shipwright | Jarl Hrafn the Loud | Icicles, thin ice, avalanches, longships, geyser updrafts, gusting blizzards |
| 9 | `renaissance` | **Renaissance Rivalry** | Venice, 1503 | Maestro Benedetto Fumagalli, inventor | Maestro Ottavio Ladrone, plagiarist | Clockwork and gear wheels, flying machines, glassworks, gondolas, fireworks, masked balls |
| 10 | `caribbean` | **Rum Business** | Port Mercy, the Caribbean, 1715 | Captain Hester Quill, privateer | Commodore Augustus Gant | Cannons, rigging and cargo nets, powder magazines, careened ships, tides, swaying masts |
| 11 | `afterwards` | **Closing Time** | The Afterwards: the last evening of history | Wenna Fletcher, previous owner | The Curator | Galleries from every era, time-stopped pieces, portals, gravity, conveyors, callbacks |

Era `order` values: 70, 80, 90, 100, 110. Mission ids follow the existing pattern
(`egypt_01` … `afterwards_20`), so saves need no migration.

Each era keeps the house mix of mission types: **5 Assassination, 3 Rescue, 2 Ambush, 3 Siege,
2 Hunt, 4 Sabotage, 1 Boss** (checked per era in the tables below).

---

## Era 7: Pyramid Schemes

*The Nile, 1250 BC, give or take a dynasty.* **Tagline:** "Built to last. Mostly to last you."

**Client:** Khentet, Overseer of Royal Works. She has been building the Pharaoh's pyramid for
nineteen years. Her budget has not arrived for eleven of them.
**Antagonist:** Vizier Merenkau, who has been diverting the Pharaoh's stone into a larger pyramid
for himself. The Pharaoh inspects at the end of the season.

**Palette:** lapis sky to sand-gold haze; accent lapis `3B5BD6`; terrain `Mat.Dirt` (sand).
**Wildlife:** ibis, scarab, desert cat. **Quadruped:** Nile crocodile (`egy_croc`).
**Cast:** labourer and scribe (civilians), Medjay guard, temple archer, overseer, priest, the
Vizier's bodyguard (armoured), Vizier Merenkau (boss).

| # | Title | Type | Contract | Focus |
|---|---|---|---|---|
| 1 | Site Visit | Assassination | Two Treasury overseers have taken Khentet's best quarry face. A block on the lip above is held by one rope. | Roped block, crane hopper |
| 2 | Counterweight | Rescue | Khentet's surveyor hangs in a cage on a shaduf over the Nile. Land him on the ferry or the bank, not in the river. | Shaduf, ferry mover |
| 3 | Mirror Image | Assassination | Two priests are auditing Khentet's offerings in a sealed temple. The sun gets in by mirror. So can an arrow. | Bronze mirrors (ricochet) |
| 4 | Building Regulations | Siege | The Treasury has built three granaries out of Khentet's bread allowance. None of them has planning permission. | Rotten staging, mudbrick piers, oil |
| 5 | Feeding Time | Hunt | Sobek's Darling has eaten four tax collectors, only one of them the Vizier's. An obelisk leans over its sunbathing spot. | Loose obelisk, crocodile |
| 6 | Chain of Command | Assassination | Three Treasury overseers stand on three steps of Khentet's pyramid, each one higher than the last. | Loose casing, crane, oil |
| 7 | Avenue of Opportunity | Ambush | Two overseers are walking the gold for Khentet's capstone to the Treasury, under an avenue of sphinxes. | Marchers, loose sphinx heads |
| 8 | Sealed Bid | Rescue | The Treasury has sealed two of Khentet's masons in two tombs. The doors open by weight on a plate. | Pressure plates, doors |
| 9 | Paper Trail | Sabotage | The Treasury's case against Khentet is written down, in triplicate, in three papyrus stores. | Torches, fire bowls, fire spread |
| 10 | Ramp Up | Siege | The Treasury is building a ramp to Khentet's summit to set its own capstone. It stands on three timber cribs. | Oil, a tipping fire bowl, a crane drop |
| 11 | Seasonal Adjustment | Sabotage | The Treasury has dug three quarry pits below the reservoirs. The flood is due. Bring it forward. | Sluices, water switched on |
| 12 | Head of State | Assassination | A Treasury priest prays in a covered shrine at the feet of a colossus whose head was fitted in a hurry. | Colossus head, mirror |
| 13 | Sand Timer | Rescue | Three masons are locked in a tomb as the sand comes in. Two hang on ropes; the third needs a pin knocked out. | Time limit, mirror to a switch |
| 14 | Cash Flow | Ambush | The Treasury's gold barge sails past the cliff temples at noon. Its paymaster and his overseer are on deck. | Barge mover, cliff-top drops |
| 15 | Pest Control | Hunt | Two of Sobek's Darling's relatives have moved into Khentet's irrigation channels, and into her labourers. | Counterweight, trapdoor lever |
| 16 | Monumental Error | Sabotage | The Vizier has carved his own name on three obelisks meant for the Pharaoh. They need taking down a peg. | Obelisks off a ledge, a shore and a rope |
| 17 | Lap of Honour | Assassination | The Vizier's master of chariots is taking a lap of honour. He has never been beaten. He has never been aimed at, either. | Fast mover, timed drops |
| 18 | Smoke and Mirrors | Sabotage | The Vizier's oracle has three miracles: a statue that speaks, an altar that lights itself and a god who weeps. | A slot shot, a mirror, a lob |
| 19 | Inspection Day | Siege | The Vizier's tomb is being inspected before he moves in. Its false casing, false door and real gate should fail. | Oil, torch fire, capstone drop |
| 20 | Final Resting Place | Boss | Vizier Merenkau is dedicating his own pyramid today, under a gilded capstone he charged to Khentet. | Hoppers, a flood surge, the capstone. Phases: sand chutes, his statue, the capstone lowered |

**Arrival**
> **narrator:** The bow, having been quiet for a week, made up for it.
> **hero:** Sand. Half a pyramid. Everyone carrying something heavy uphill.
> **client:** You arrived through my scaffolding. I have notes. I also have a list.
> **client:** The last archer with that bow charged double and left before the mortar was dry.

**Departure**
> **client:** The Vizier is entombed, ahead of schedule. It is the first thing in this kingdom to be ahead of schedule.
> **hero:** The bow's humming. North, I think. Somewhere colder.

---

## Era 8: Norse Code

*Norway, AD 880, the dark half of the year.* **Tagline:** "Long winters. Short tempers. Shorter lives."

**Client:** Thorunn, shipwright. She owns the only longship in the fjord that floats the right way up.
**Antagonist:** Jarl Hrafn the Loud, who wants her ships. His skald, Kolli Half-Rhyme, writes the
hero's work into Hrafn's saga as Hrafn's own. That runs as a joke through the era until Kolli
changes sides at the end.

**Palette:** polar night to aurora green; accent `5FE08A`; terrain `Mat.Stone` under snow.
**Wildlife:** raven, puffin, seal. **Quadruped:** wolf (`nor_wolf`).
**Cast:** karl (civilian), raider, shieldman (helmet + shield), berserker (brute), archer,
Kolli the skald, Jarl Hrafn (boss).

| # | Title | Type | Contract | Focus |
|---|---|---|---|---|
| 1 | Cold Reception | Assassination | Two of Hrafn's raiders shelter under a longhouse eave. The icicles above them are as long as spears. | Icicles (precarious hazards) |
| 2 | Thin Ice | Rescue | Three of Thorunn's fishermen are held on the frozen fjord. Their guards have not checked the ice. You have. | Fragile ice over deep water |
| 3 | Snow Job | Siege | Hrafn's watchtower stands below a cornice of fresh snow. The tower is timber. The cornice is patient. | Avalanche |
| 4 | Short Notice | Sabotage | Three of Hrafn's longships wait in the boathouse on one mooring rope each. The fjord runs fast to the falls. | Mooring ropes, current |
| 5 | Grey Area | Hunt | Old Grey has taken eleven sheep, two dogs and a skald's left boot. The skald would like it noted. | Wolf, log stacks |
| 6 | Hall Pass | Assassination | Hrafn's three hersir feast in his mead hall under a cauldron on a chain and lamps full of whale oil. | Fire and heavy drops |
| 7 | Rowing Commentary | Ambush | Hrafn's tax boat rows down the fjord with the year's silver. The cliffs are high and the boat is slow. | Longship mover, cliff drops |
| 8 | Ransom Saga | Rescue | Hrafn holds three of Thorunn's shipwrights in cages in an ice cave, behind a frozen waterfall. | Ice curtains, hanging cages |
| 9 | Revisionist History | Sabotage | Kolli is carving Hrafn's deeds on three rune stones. None of them happened. Put the stones in the fjord. | Toppling, seesaws, water |
| 10 | In Hot Water | Siege | Hrafn's bathhouse fort sits among the hot springs. The steam goes straight up. So, steered properly, do arrows. | Geyser updrafts |
| 11 | Falling Out | Assassination | Two of Hrafn's archers keep watch from a frozen waterfall. The ice they stand on has doubts about them. | Breakable ice ledges |
| 12 | No Way Through | Sabotage | Hrafn's raiders cross the gorge by three rope bridges. Thorunn would prefer they went round. All the way round. | Rope bridges, crosswind |
| 13 | Whiteout | Assassination | Hrafn's two best trackers cross the high pass in a blizzard. The wind changes its mind every few seconds. | Gusting wind bands, long flights |
| 14 | Stacked Odds | Ambush | Hrafn's fleet leaves the fjord at dawn, past a sea stack that has leaned towards the channel for centuries. | Moving ships, big topple |
| 15 | Pack Mentality | Hunt | Three wolves have the run of the frozen lake. The lake has thin patches. The wolves know where. Mostly. | Thin ice, quadrupeds |
| 16 | Strike While It's Hot | Sabotage | Hrafn's smith is forging him a mail coat: bellows, crucible, quenching trough. It is never to be finished. | Forge fire, heavy anvils |
| 17 | Point of Order | Assassination | Hrafn's lawspeakers will name him king at the Thing tomorrow. Three are rehearsing on the mound tonight. | Night, multi-target |
| 18 | Funeral Arrangements | Rescue | Hrafn's late uncle goes to sea on a burning ship with three of Thorunn's crew. They did not volunteer. | Time limit, fire, moving ship |
| 19 | Shield Wall | Siege | Hrafn's clifftop hall: a palisade gate, a great roof and the boathouse where his flagship waits. | Long multi-structure siege |
| 20 | Saga's End | Boss | Jarl Hrafn the Loud meets you on his flagship among the ice floes, in a storm. Kolli is taking notes. | Phases: mast, burning sail, hull on ice |

**Arrival**
> **hero:** Cold. Dark at noon. Everyone has an axe, and most of them have two.
> **client:** You fell through my boathouse roof. I'll add it to the list.
> **client:** Hrafn the Loud wants my ships. I want Hrafn somewhere quieter.
> **client:** My grandmother's grandmother met a woman with a bow like that. Said she was on her way to retire.

**Departure**
> **client:** Hrafn's saga ends at the bottom of the fjord. Kolli says it scans.
> **hero:** The bow's warm. In this weather, that's almost welcome.

---

## Era 9: Renaissance Rivalry

*Venice, 1503.* **Tagline:** "Everything is a work of art. Including the poisonings."

**Client:** Maestro Benedetto Fumagalli, painter and inventor. He is brilliant, vain, behind on rent
and owed by everyone.
**Antagonist:** Maestro Ottavio Ladrone, who steals Benedetto's designs, signs them, and sells them
to the Council's war office. Mid-era, Ladrone kidnaps the client.

**Palette:** warm stone, lagoon blue, candle gold; accent lapis violet `6A4FC8`; terrain `Mat.Stone`.
**Wildlife:** heron, swallow, canal crab. **Quadruped:** Benedetto's clockwork lion
(`ren_lion`, a machine, so shock arrows work well on it).
**Cast:** apprentice (civilian), masked guest (civilian), bravo, halberdier (helmet + armour),
crossbowman, patron, Maestro Ladrone (boss).

| # | Title | Type | Contract | Focus |
|---|---|---|---|---|
| 1 | Wound Up | Assassination | Two of Ladrone's bravos meet in the clock tower. The great counterweight hangs above them on one cord. | Clockwork, pendulums |
| 2 | Right of Way | Rescue | Benedetto's apprentice hangs in a cage under the Bridge of Coins. Gondolas pass beneath. Choose one. | Gondola movers, timed drops |
| 3 | Glass Ceiling | Assassination | Ladrone's buyer studies stolen drawings beneath the glassworks skylight. It is a very thin skylight. | Fragile glass |
| 4 | Test Flight | Sabotage | Ladrone has built three flying machines from Benedetto's drawings. Two are on the roof. One is already up. | Moving flyers, fragile frames |
| 5 | Overwound | Hunt | Benedetto's clockwork lion was wound twelve turns too far. It is loose in the piazza and it is not purring. | Machine quadruped |
| 6 | Critical Reception | Assassination | Three critics who called Benedetto 'derivative' attend Ladrone's exhibition. The other guests are not to be harmed. | Civilians, chandeliers |
| 7 | Moving Pictures | Ambush | Ladrone's couriers ride the carnival floats with Benedetto's notebooks. The procession ends at the Council steps. | Moving floats, fireworks |
| 8 | Apprenticeship Scheme | Rescue | Three apprentices hang in cages from the great gear wheel in Ladrone's workshop. It turns. Slowly. Mostly. | Rotating gear (motor hinge) |
| 9 | Premature Celebration | Sabotage | The Council's victory fireworks were designed by Ladrone, from Benedetto's notes. Let them off early. On the barge. | Chained explosives, water |
| 10 | Press Release | Siege | Ladrone prints forged patents in a shop by the canal. The press, the type cases and the paper store must go. | Heavy press, fire, collapse |
| 11 | Blown Out of Proportion | Siege | Ladrone's glassworks makes lenses for his telescopes. Its furnaces run very hot and its walls very thin. | Furnace fire zones, glass |
| 12 | Unmasked | Assassination | Ladrone's three backers attend the masked ball. Everyone wears a mask. The backers, helpfully, wear gold ones. | Civilians, ballroom |
| 13 | Against the Clock | Sabotage | Ladrone's tower clock drives every machine in his workshop. Stop its three escapements. Mind the gears. | Rotating gears, long interior steer |
| 14 | Grand Exit | Ambush | Two of Ladrone's agents flee down the Grand Canal by gondola. There are eleven bridges and a great deal of washing. | Gondola chase, washing lines |
| 15 | Copycats | Hunt | Ladrone has built two clockwork lions from Benedetto's design. He improved the teeth. | Machine quadrupeds, cranes |
| 16 | Ship Shape | Sabotage | Ladrone's war galley waits on the slipway for its guns. Knock away the chocks and it leaves early, sideways. | Slipway, ropes, tar fire |
| 17 | Ringing Endorsement | Assassination | Ladrone's chief engineer has the bell tower to himself. Four bells, one ladder, no witnesses. | Heavy bells, vertical shaft |
| 18 | Client Retention | Rescue | Ladrone has taken Benedetto. He is strapped to the mill wheel, explaining how it could be improved. | Water wheel, rescuing the client |
| 19 | Grand Design | Siege | Ladrone's palazzo: the gate, the gallery of stolen drawings and the tower where he is building the Great Kite. | Long multi-structure siege |
| 20 | Magnum Opus | Boss | Maestro Ladrone takes off in the Great Kite, Benedetto's finest design, over the lagoon. Benedetto wants it back. | Phases: wings, fireworks, glassworks |

**Arrival**
> **hero:** Canals. Bells. Every wall has a painting on it and every painting has a price.
> **client:** You came through the ceiling of my studio, which I had just finished. I'll paint you in. As a cherub.
> **client:** Ladrone steals my designs, signs them and sells them to the Council. I want him stopped. Then embarrassed.
> **client:** I once drew a woman with a bow like yours. She didn't pay for the sitting either.

**Departure**
> **client:** Ladrone is finished and the Kite is in the lagoon. I am already designing a better one. Hold this.
> **hero:** I'd rather not. The bow's started again.

---

## Era 10: Rum Business

*Port Mercy, the Caribbean, 1715.* **Tagline:** "Everyone here is a pirate. Some of them have paperwork."

**Client:** Captain Hester Quill, privateer. She holds a letter of marque, which she will show you,
at length.
**Antagonist:** Commodore Augustus Gant, who owns the harbour, the governor and the rum. His flagship
is the *Indisputable*.

**Palette:** turquoise sea, white sand, sunset coral; accent `FF6F5A`; terrain `Mat.Dirt` (sand).
**Wildlife:** parrot, crab, gull. **Quadruped:** jaguar (`rum_jaguar`, Gant's menagerie).
**Cast:** deckhand, gunner (heavy), marine (helmet + breastplate), quartermaster, colonist
(civilian), sailor (captive), Commodore Gant (boss).

| # | Title | Type | Contract | Focus |
|---|---|---|---|---|
| 1 | Shore Leave | Assassination | Two of Gant's crew drink on the quay beneath a cargo net of rum barrels. The crane holding it is not theirs. | Cargo nets, cranes |
| 2 | Overboard Policy | Rescue | Quill's bosun is caged on Gant's yardarm, over a harbour with fins in it. Drop him on the deck, not past it. | Hanging cage, rigging |
| 3 | Loose Cannon | Assassination | Gant's beach crew stand downrange of their own cannon. The fuse wants fire. There is a brazier by the gun. | Cannons, igniters |
| 4 | Dry Powder | Sabotage | Gant's beach fort keeps its powder in three magazines. He was told to keep his powder dry. He has. | Explosive chains |
| 5 | Spotted | Hunt | Gant's jaguar, Duchess, has slipped her collar in the jungle fort. She is fond of high places. | Quadruped, rope ladders |
| 6 | High Command | Assassination | Gant's three officers keep the lookouts on three masts of a ship at anchor. The masts sway. So do the officers. | Swaying rigging, timing |
| 7 | Following Seas | Ambush | Gant's mule train carries the island's taxes along the cliff road to his fort. The cliff battery has old guns. | Marchers, cannons, cliff drops |
| 8 | Hanging Around | Rescue | Three of Quill's crew hang in gibbets from the harbour fort's walls. Below them, rocks. Further out, water. | Hanging cages, drop judgement |
| 9 | Bottom Scraping | Sabotage | Gant's sloop is careened on the beach for cleaning, tilted on ropes and props. The tide is coming in. | Ropes, props, falling hull |
| 10 | Sea Defences | Siege | Gant's harbour fort: a sea gate, a gun battery and a tower. Cannon fire works in both directions. | Cannons turned on the fort |
| 11 | Proof of Spirit | Assassination | Gant's quartermaster counts the rum in a warehouse made mostly of rum. The lamps are not well secured. | Fire, explosive barrels |
| 12 | False Light | Sabotage | Gant's wreckers run a false lighthouse on the point. Break the lamp, the lens and the bell. | Tower climb, ricochets |
| 13 | Tide Tables | Rescue | Three castaways are chained in the sea cave where Gant hides his loot. The tide comes in at sundown. | Time limit, cave steering |
| 14 | Making Way | Ambush | Gant's sloop slips out of harbour with Quill's letter of marque aboard. The headland guns are loaded and unmanned. | Moving ship, headland cannon |
| 15 | Big Game | Hunt | Two jaguars guard the ruined fort where Gant buries his money. They are better fed than his crew. | Quadrupeds, ruins |
| 16 | Slipshod | Sabotage | Gant is building three ships on Careen Cay: cranes, slipways, tar pots. None of them is to launch. | Slipways, tar fire, ropes |
| 17 | Dress Uniform | Assassination | Gant's three captains attend the Governor's ball in borrowed uniforms. The other guests are not to be harmed. | Civilians, chandeliers |
| 18 | Hulking | Siege | Gant has moored a gun hulk across the harbour mouth. Its batteries, its mast and its magazine must all go. | Floating structure, chained blasts |
| 19 | No Quarter | Siege | Gant's mansion on the hill: the walls, a gatehouse and a strongroom full of other people's money. | Long climbing siege |
| 20 | Broadside | Boss | Commodore Gant meets you aboard the Indisputable in a hurricane, guns run out and the deck at an angle. | Phases: masts, magazine, the ship lists |

**Arrival**
> **hero:** Hot, wet and loud. Every ship in the harbour flies a different flag, and none of them means it.
> **client:** Captain Hester Quill, privateer. I have a letter of marque. Would you like to see it?
> **hero:** Not especially.
> **client:** There's a ballad about a woman with a bow like that. Sank three of Gant's grandfather's ships, then retired. Nobody retires here.

**Departure**
> **client:** Gant went down with his ship. Somebody had to, and it was never going to be me.
> **hero:** The bow's humming again. Different note. Lower.
> **narrator:** It was counting down.

---

## Era 11: Closing Time

*The Afterwards: the last evening of history.* **Tagline:** "Everything ends. Some of it on purpose."

**Client:** Wenna Fletcher, the bow's previous owner. She is cheerful, ancient and retired, she says,
for about four hundred years.
**Antagonist:** The Curator, who keeps the Museum of Everything. He has collected the hero's former
clients as exhibits, and when his collection is complete he will close the doors on history.

The era is a museum. Each mission is a gallery dressed in an earlier era's art, so most props,
cast and backgrounds are reused. New art is mainly the museum itself: plinths, display cases,
velvet ropes, gallery walls and the Curator's staff.

**Palette:** a sunset that has stopped; accent museum brass `C9B27A`; terrain `Mat.Stone` (marble).
**Wildlife:** moths, gallery pigeons, dust motes. **Quadrupeds:** the escaped exhibits (reused
mammoth, sabre-tooth, Princess, K-9000, grizzly).
**Cast:** attendant, warder (helmet + armour), conservator, trustee, visitor (civilian), the
Curator (boss). Captive clients from earlier eras: Pemberton, Oona, Cautus, Thorne, Hale and MABEL,
then Khentet, Thorunn, Benedetto and Quill in the final arena.

**New idea:** *stopped moments.* Precarious pieces hang in mid-fall, frozen in time, until a clock
gong is struck. Then they all carry on falling. This uses existing `Precarious` and `Gong`
`Release` wiring.

| # | Title | Type | Contract | Focus |
|---|---|---|---|---|
| 1 | Opening Hours | Assassination | Two attendants guard the Medieval Gallery beneath a chandelier you recognise. You dropped it once already. | Exhibits, velvet ropes |
| 2 | Lost Property | Rescue | Lord Pemberton and Oona are on display in cases marked 'Clients, Assorted'. Pemberton has a list of complaints. | Display cases, plinths |
| 3 | Do Not Touch | Siege | In the Gallery of Stopped Moments things hang mid-fall until the clock strikes. Three cases sit beneath them. | Stopped moments, the gong |
| 4 | Acquisitions Policy | Sabotage | The Curator's acquisition hooks reach into history and take what he likes. Three are fishing tonight. | Portals, cranes |
| 5 | Natural History | Hunt | The mammoth and the sabre-tooth have left the Natural History wing. Neither has paid for a ticket. | Reused quadrupeds, big hall |
| 6 | Classical Education | Assassination | Three warders patrol the Roman Gallery under a bronze of Brutus Magnanimus. It is not a good likeness. It is heavy. | Heavy statuary |
| 7 | Guided Tour | Ambush | The Curator's assessors walk the tour route to sign away the seventeenth century. It is a short tour. | Conveyors, marchers |
| 8 | Private Collection | Rescue | Senator Cautus and Mrs Thorne share a vault in the Curator's private collection. They have formed an alliance. Hurry. | Vault, locks |
| 9 | Climate Control | Sabotage | The machines that stop the exhibits ageing are stopping all of history too. Three of them. Off. | Gravity and wind zones |
| 10 | Extension Work | Siege | The Curator's new wing is built from a castle wall, a Roman arch and a sixties crane. All three come down. | Mixed-era structures |
| 11 | Conservation | Assassination | Two conservators are 'restoring' the Renaissance Gallery. They are painting out Benedetto's ceiling. | Scaffolds, glass, fire |
| 12 | Overdue | Sabotage | The Curator finds what he takes with a card index the size of a cathedral. Three cabinets. Burn them. | Fire, ladders, long interior |
| 13 | Living History | Rescue | DI Hale and MABEL are exhibits in the Future Gallery, behind lasers. MABEL has been reporting the Curator to nobody. | Lasers, portals |
| 14 | Last Admission | Ambush | The Curator's collectors are wheeling in a barrow from 1257. If it arrives, a certain mercenary never finds a bow. | Hover sledge, portals |
| 15 | Strays | Hunt | Princess, a K-9000 and a grizzly are loose in the stores. They do not get on, which is the only thing in your favour. | Mixed quadrupeds |
| 16 | Closing Procedures | Sabotage | The Master Clock counts down to closing on three great weights. Its case has upside-down ideas about gravity. | Clockwork, inverted gravity |
| 17 | Board of Trustees | Assassination | The Curator's trustees meet in the boardroom: a Roman, a gangster and an executive. All three sold history cheap. | Interior, mixed cast |
| 18 | Staff Only | Siege | Behind the Staff Only door: the Curator's office, his storeroom and the lift to the Hall of Everything. | Long multi-structure siege |
| 19 | Front of House | Assassination | Two head warders hold the Grand Stair. Everything on it is an exhibit, and all of it is loose. | Huge chain reaction |
| 20 | Closing Time | Boss | The Curator, in the Hall of Everything, with one exhibit from every age and four of your clients in glass cases. | Phases: one set piece per era wakes |

**Arrival**
> **narrator:** There was no weather this time. There was no time this time, either, which took some getting used to.
> **client:** You'll be the new one. I'm Wenna. I had the bow before you.
> **hero:** The previous owner. Deceased.
> **client:** Resting. There's a difference, and it's mostly paperwork.

**Departure**
> **client:** History's open again. The Curator's in a case of his own. I've labelled it.
> **client:** The bow's yours, if you want it. I'd think about it. I took four hundred years.
> **hero:** I'll keep it. Somebody has to finish the list.
> **narrator:** The bow hummed. It sounded, for once, pleased.

---

## Rewards

The game's rule is that everything affecting play can be earned in play (see
[MONETISATION.md](MONETISATION.md)). Premium bows are behind a purchase, so they are **sidegrades**:
each is strong in one way and weaker in another, and none beats the Mag-Rail Longbow overall. Trails
and outfits are cosmetic.

| Era | After mission 5 (trail) | After the boss (bow) | Bow perk |
|---|---|---|---|
| Pyramid Schemes | Sandstorm | The Overseer's Composite: "Horn, sinew and gold leaf, signed off by three scribes and a priest." | +30% focus, −8% power |
| Norse Code | Aurora | Hrafn's Elkhorn: "Carved with runes. They all say 'Hrafn'." | +3 arrows, −10% steering |
| Renaissance Rivalry | Fresco | The Fumagalli Patent: "Fourteen moving parts, nine of them decorative." | +30% steering, −10% penetration |
| Rum Business | Powder Smoke | Letter of Marque: "Entirely legal, within certain waters." | +25% power, −20% focus |
| Closing Time | Entropy | Wenna's Bow: "The one before the Old Yew. Or after. She is vague about it." | +20% composure, +1 arrow |

There is also an outfit for finding all 100 premium relics: **Wenna's Travelling Cloak**. New special
arrow types are not proposed, because each would need runtime work and balancing (see open
decisions).

## Difficulty

* Premium eras use the standard per-era curve from [LEVEL_DESIGN.md](LEVEL_DESIGN.md): one idea in
  missions 1–5, combinations in 6–12, long flights and multiple objectives in 13–19, and a boss in 20.
  The floor is higher: missions 1–5 run 110–160 m and assume the player can already steer.
* Every mission must still have a solution that uses **standard arrows and no upgrades**, because a
  buyer may start these eras before finishing the launch campaign.
* The plain-arc reach percentage from `tools/level.sh <Era> shots` should fall from era to era.
  Closing Time is the hardest chapter in the game.

## What building this will take

Most of it is content in the existing pipeline. The runtime needs very little that is new.

| Area | Work |
|---|---|
| **Gating** | `EraDef.pack` names the purchase an era belongs to (`Balance.PackWarranty`); `Premium` is true when it is set. In `Profile.IsEraUnlocked`, premium eras need the pack and chain only to each other, the first opening once the Medieval boss falls. `EraCatalog.Next`/`Previous` stay on their own track. `Frontier()` skips eras the player can't play. The product is `Balance.ProductWarranty` and is handled by Restore. |
| **UI** | A second shelf on the Timeline, "The Extended Warranty". Locked eras show a price and lead to the shop. |
| **Meta** | Daily challenges and achievements leave out premium missions for players who haven't bought them. Achievements: one per era, plus all 100 relics. |
| **Runtime (new)** | A **cannon** element for Rum Business: lit by fire or a switch, it fires a heavy ball along its barrel. Optional extras: a `Rock` mover for swaying masts and decks, and a water zone that rises for tides. Everything else uses existing elements (Tar for quicksand, Crystal for bronze mirrors, Precarious + Gong for stopped moments, motor hinges for gears). |
| **Catalogue** | Roughly 7 actor kinds and 25–40 props per new era. Rigged character sheets for the captive former clients in Closing Time. |
| **Art** | Four complete era sets (props, cast, backgrounds, tiles, UI) following [ART_PIPELINE.md](ART_PIPELINE.md). Closing Time mostly reuses art, plus a museum kit. |
| **Music** | Five tracks in `MusicBank.Tracks`. |
| **Missions** | 100 missions written with `MissionBuilder`, validated, and given recorded playtest solutions in CI like the current 120. |
| **Tooling and tests** | Add the eras to `tools/LevelTool/Program.cs` and the music list in `tools/AudioTool`. `CoreTests` counts six launch eras and checks every era has twenty missions ending in a boss; gating tests cover the pack, tracks, frontier, daily pool and sidegrade bows. |

## Status

**Pyramid Schemes is built** end to end: gating, Timeline shelf and shop, catalogue, art, music, the
Sandstorm trail and the Overseer's Composite, and all 20 missions with recorded playtest solutions
in CI. The other four eras are design only and follow as content.

## Decisions

1. **When premium eras open:** on purchase, once the player has beaten the Medieval boss and so knows
   the controls. Within the premium track, each era opens when the previous premium boss falls. A
   premium era with nothing after it returns to the Timeline; the credits stay with the launch story.
2. **Price:** £4.99 for the pack, against £3.99 for the cosmetic Wardrobe.
3. **Premium bows:** sidegrades, never better than the Mag-Rail Longbow overall (tested).
4. **New arrow types:** none. If wanted later, the strongest candidates are a *Grapnel* for Rum
   Business, which pulls loose pieces towards the archer, and a *Stopwatch* for Closing Time, which
   freezes whatever it hits in time for a few seconds.
