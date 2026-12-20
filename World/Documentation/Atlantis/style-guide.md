# Atlantis decoration style guide

This guide records how Atlantis is decorated today, what the comparison dungeons do differently, and the palette the furnished-interior preview draws from. Coordinates are on the logical `Map.Atlantis` facet (file index 1). The lower floor is Z −127.

## What Atlantis already looks like

Atlantis is a drowned stone city, not a cave. Its existing decorated rooms (west and south-central interior, the wreck at 4452–4482 × 2518–2526, the cells at 4300–4345 × 2672–2699) establish these rules:

| Element | How Atlantis does it |
| --- | --- |
| Walls and floor | Teal stone walls (`0xC7`–`0xE6`) on grey stone floor tiles (`0x519`–`0x524`). Every hue below was chosen to sit against these. |
| Light | Blue crystal fixtures on walls (`0x6385` north, `0x6380` west, hue 2319) and blue salt-crystal clusters (`0x61DA`–`0x61E1`) standing on the floor. No torches or braziers. |
| Water inside rooms | Irregular puddles built from the ground blobs `0x5C46`–`0x5C4D` and `0x5C7C`–`0x5C83`, light (hue 0) for small pools and deep blue (hue 2879) with full tiles `0x5C16`/`0x5C17`/`0x5D1F`/`0x5D29` for large ones. Pools always contain a jellyfish (`0x6210`–`0x6215`), bubbles (`0x79A7`), rushes or a snake plant (hue 2977) and often a fish (`0x540D`). |
| Growth | Bright green grasses and vines, hue 2977 (`0xCB0`, `0xCAD`, `0xCEE`, `0xC5E` over shelves). Coral "rocks" (`0x6247`, `0x624B`, `0x62BD`) and shells only outside rooms. |
| Furniture | Blue stone desks and chairs (`0x1201`–`0x121B`, hue 2722, with an olive variant hue 2001), dark wood banquet tables (`0xB77`–`0xB7B`, hue 2739) with brass settings (hue 2766), sandstone benches (hue 2748). |
| Cases and walls | Shelves and bookcases hue 2764 draped in vines, paintings hue 2764/2767, curtains `0x980` hue 2767, lattice windows `0x155`/`0x156` hue 2748, weapon and armour displays hue 2831. |
| Ornament | Pale marble statues and busts (hue 2826) on stone pedestals (`0x750`, hue 2747), clay urns hue 2767, stone urns hue 0, the green sea-serpent statue (`0x4D0A`, hue 2897). |
| Ruin | Broken pillars `0x45B4`/`0x45B5` (hue 2748), rocks and ruined walls hue 2827, floor holes `0x1B71`, torn cave-floor carpet edges (`0x540`–`0x553`, hue 2746). |
| Macabre | Skeletons and bones hue 2765, dark red cages `0x570F`/`0x2019` (hue 2859), chains, an iron maiden and rack in the cells. |
| Nautical | The wreck: ship planks `0x7B9C`–`0x7B9F`, deck boards `0x4AB` and rails `0x880`/`0x886` (hue 2747), cannons hue 2767, barrels, sea chests `0x4FF5`, a boat `0x2299`. |

The two rooms Uri pointed to (4304,2579 armoury and 4287,2617 banquet hall) are the densest examples: full weapon walls, a long damaged table with settings, torn carpets, two pools beside the table, statues on pedestals in the corners.

## What the comparison dungeons add

Renders of each are in `reference-*.jpg`.

| Dungeon | Aesthetic | Borrowed for Atlantis |
| --- | --- | --- |
| Tower of Brass (main) | Earthen floors, wooden platforms and stairs, stacked crates and barrels on raised decks, hay, skull piles, a table piled with goods, ponds and snow inside rooms, torches everywhere. | Stacked cargo on a wooden deck (harbour storehouse, shipwrights' dock), goods heaped on tables, mixed elevation via a stone dais. |
| Tower of Brass (annex) | Rows of sarcophagi in long halls, a throne on a red carpet flanked by columns, tomb niches. | The crypt’s two rows of sarcophagi and tombs. |
| Undersea Castle | Sandstone castle standing in water; deep red carpets, blue mosaic floors, tall curtains, candelabra, potted trees, marble tables and benches, water channels, skulls. | Ornate carpet family `0xAEE`–`0xAFA`, mosaic family `0x56B8`–`0x56E2`, tall curtains `0x12DB`/`0x160E`, marble tables `0x1DC1`–`0x1DC6` and benches `0x1DD0`/`0x1DD1`, potted plants in hue 2005. |
| Azure Castle | Blue architecture, marble furniture, webs, runes on the floor, blood, bones. | Marble tables, floor runes, mosaic carpet; webs and blood were left out as they read dry, not drowned. |
| Caverns of Poseidon | Wooden huts standing in water with beds and rugs, docks with lanterns, shipwrecks, campfires on islets, a dark-tiled temple with weapons on walls, rows of tombs. | Hammocks and cots, lantern posts, nets and anchors, the dock in a flooded hall, log tables. |
| Dungeon Ankh | Brick rooms with ruined beds, broken dressers and armoires, barrels, tables of goods, banners and paintings, cave sections with crates. | Ruined bed sets `0x1898`–`0x189B` and `0xC26`–`0xC28`, broken dressers `0xC22`/`0xC23`, broken armoire `0xC13`, covered chairs `0xC17`. |

## Revision 14 clearances

Limit potted trees to selected garden edges and the west entry. Keep the four approaches to the [sphere court](interior-preview-v14-square.jpg) free of topiary. Inspect the tops of wall hangings and the edges of doorways with the walls visible. Even a valid anchor on a corner can leave a fixture suspended across an opening.

Use the [display comparisons](interior-preview-v14-displays.jpg) to judge the actual base of an object. The swans and dolphins have their own sculpted bases and sit directly on the floor. Large pots need full-depth counters. Reserve a single raised item for each support tile. The central sphere deliberately floats above its pedestal.

## Revision 13 gardens beside the sphere

Keep the [south side of the square](interior-preview-v13-square.jpg) at floor level. Low pools, marble seats and trees frame the view back to the sphere. The original stair beyond the guards is the destination for anyone heading south from the council. Keep X 4362–4364 clear from Y 2620–2654 and leave the east–west crossing at Y 2623–2624 open between the two gardens. The [walking map](interior-preview-v13-routes.png) shows the two new approaches.

Check mounted art against the visible wall edge as well as its anchor tile. The [mariners’ bunks](interior-preview-v13-gardens.jpg) show how a trophy with valid wall backing can still extend through the masonry.

## Revision 12 orientation and access

Check facing in map coordinates. Increasing X projects down-right and increasing Y projects down-left. A chest aligned with a wall needs the latch on the accessible side. For example, the wooden chest `0xE42` opens toward increasing X and `0xE43` toward increasing Y. For grouped statues, check the direction of the gaze, hands and weapons against the intended approach. The [sculpture gallery](interior-preview-v12-facing.jpg) uses mirrored swans and cloaked figures. Keep the three-piece monument together and leave the crossing open.

The generator checks desk and dining chairs against their actual table tiles, checks the order of nearby mirrored pairs and reserves the gallery crossing, kitchen aisle and rope walk. The [walking map](interior-preview-v12-routes.png) comes from a separate server check. It starts at 4250,2610 on the lower floor and calls `Movement.CheckMovement` for each cardinal step with a normal player. It carries the returned elevation through stairs and raised surfaces and traces legal routes back to the gate. The furnished layout has 25,087 reachable floor positions. Every arrangement has a reachable approach. One unused corner tile at 4312,2536 stays behind the shelves in the completed provisioners’ passage.

## Revision 11 colour matching

The original floor uses grey-green hue 2743 and the walls use sea green 2747. On the lower floor, the original furnishings include 28 stone and sandstone bench pieces in 2748, 39 blue desk pieces in 2722 and 294 carpet tiles in 2746. These are the references for seating, work surfaces and textiles. The colour strips in the [civic comparison](interior-preview-v11-palette.jpg) come from Memento’s `hues.mul`. Check the colour on each material because the same hue produces different highlights on carved stone and cloth.

- **Reading and dining rooms** use algae green 2746, taken from the original torn carpets. The [banquet hall comparison](interior-preview-v11-interiors.jpg) shows the old and new fabrics side by side.
- **Public passages** use a sea-green field with a weathered teal border. The crypt uses a darker stone field. Keep the paving visible outside the border.
- **Sphere court** uses deep teal with a pale edge. The four seals keep their gold motifs. The blue orb carries the strongest colour at the crossing.
- **Water and growth** keep the original deep blue for pools and cyan for crystal lighting. Use moss, sea green and pale teal for coral. Keep the natural colouring of the blue jellyfish, shells and fish.

The completed provisioners’ passage and watch armoury keep their reviewed colours. The colour pass kept all 7,151 placements from revision 10 in place.

## Palette used by the preview

Hues are named in `build-atlantis-preview.py`. The preview combines the original Atlantis hues with two colours sampled from Poseidon.

| Name | Hue | Used for |
| --- | --- | --- |
| STONE | 2722 | Blue stone and marble tables, chairs, banners and the provisioners’ carpet |
| OLIVE | 2001 | Olive stone chairs |
| WOOD | 2739 | Wood and log tables, wooden chairs and benches, hammocks, spinning wheel, easel |
| MARBLE | 2826 | Statues, busts, glazed urns, vases, ornate chests and watch armoury benches |
| TEAL | 2748 | Benches, columns, stairs, sarcophagi, nets, tall curtains and pennants |
| PED / SEA_GREEN | 2747 | Pedestals, decking, sea-green carpets, mosaics and coral |
| SHELF | 2764 | Bookcases, shelves, dressers, paintings, ceramic mugs, wall maps, foot lockers |
| ITEM | 2767 | Urns, candelabra, small props, jars, baskets, sacks, kegs, lamp posts |
| SETTING | 2766 | Brass plates, goblets and candelabra on tables |
| BONE | 2765 | Skeletons, bones, skulls, cots, ruined beds, chains |
| ARMOR | 2831 | Weapon racks, shields, armour stands, forge, cauldrons, distillery |
| CRATE | 2859 | Crates, cages, iron grates |
| SEA | 2879 | Deep pools and the reviewed watch armoury carpet |
| CRYS | 2319 | Crystal fixtures and sconces, blue braziers, floor runes, small glowing crystals |
| PLANT | 2977 | Grasses and shelf vines |
| REEF | 2487 | Poseidon flowstone, sea fans and the laboratory tentacles |
| ABYSS | 2886 | Dark water in the crypt and east drain, deep teal fields in the sphere court, council, agora and shrines |
| MOSS | 2005 | Muted plants, mushrooms, algae, silt and rounded coral |
| RUG / ALGAE | 2746 | Torn carpet, woven rugs, tapestries and mosaic accents |
| DARK | 2944 | Charcoal pentagram |
| ROCK / PALE_TEAL | 2827 | Rubble, ruined wall stubs, rug borders, mosaics and pale coral |
| VERDIGRIS | 2897 | Green sea-serpent statues, corroded armour |
| 0 | 0 | Marine life, shells, treasure, nautical gear and gold seals |

## Revision 10 sphere court and original rooms

[The sphere](interior-preview-v10-sphere.jpg) stands at 4378,2610 on a fifteen-unit pedestal. Each approach has the same small gold seal eight tiles from the centre, framed by two columns. Keep all four approaches clear for the last twelve tiles, three tiles across. The council tables and pools sit outside this crossing.

Leave the original stone floor visible between destinations. The old [strips in the lantern avenue](interior-preview-v10-court.jpg) used step art (`0x0917` and `0x0918`) as flat paving. Their bright edges read as stair treads. The generator now rejects those overlays. Use pairs of lights or seats beside a route and reserve bordered carpets for furnished spaces.

In [rooms with original furnishings](interior-preview-v10-west.jpg), add details that explain how the space was used. For example, wine service and a group of musicians share the banquet hall with the original table. Leave the original table, pools and torn carpets intact. Each new arrangement must clear the existing furnishings by a tile around its bounding rectangle.

## Revision 9 wayfinding

Use the walls and the next visible destination to decide where to place a landmark. In the [halls](interior-preview-v9-halls.jpg), paired lights sit beside exits, and runners have a field, two sides and both ends. Keep the figures facing into the space they mark. The [southern stair](interior-preview-v9-south.jpg) has a single entrance axis at X 4363. The pair of guards, runner and landing line up along it. Keep the side passages open around the original stair.

The generator checks straight approaches two tiles deep on each side of openings in straight wall sections. It reserves three adjacent lanes where the original floor allows them and one at single doors. It separately checks connected two-by-two approaches to 45 landmarks. These checks measure space for movement, independent of player pathfinding or visibility in a live client.

## Revision 8 review

[Northwest interiors](interior-preview-v8-northwest.jpg) follow the original interior walls. Keep the service passage clear from X 4314 through 4316. In the watch court, the two polearm statues face inward from X 4327 and 4335. Their axis runs through X 4331 to the watch desk. Keep the crossing at Y 2562 through 2564 clear between the side arches. The horse armor uses the increasing-Y pair so its head faces the court.

## Revision 7 review

The [review file](Atlantis-notes.json) records the first twelve fixes. The civic square now has one landmark, the orb at 4378,2610. The low reflecting pool faces the audience dais, and the council tables sit west of the crossing. The older fountain comparisons below show revision 5.

Use continuous wall faces for hangings. Short arch returns can pass the backing check and still leave a curtain looking suspended. At the mariners’ table, adjacent carpet tiles share damaged corners so the cave-floor edges meet along the visible aisle. Keep wear visible outside the furniture footprint.

## Revision 6 layout and art checks

The [offline map](Atlantis.html) shows the whole lower level. The stone walls and older rooms stay in place. Furnishings set out the routes through the newer quarters. The west well leads to the council and agora, the north avenue links the public baths and galleries, and the south market opens onto the working quay. Each of the approaches in the generator must belong to the same connected area when tested with a two-by-two footprint. This measures space for circulation, independent of game movement rules.

Use map axes to orient assemblies. In the table below each sequence starts at its first tile and continues in the indicated direction.

| Assembly | Increasing X | Increasing Y |
| --- | --- | --- |
| Marble bench | `1DD1 1DD0` | `1DCE 1DCD` |
| Water trough | `0B43 0B44` | `0B41 0B42` |
| Tapestry | `0FD9 0FDA` | `0FDC 0FDB` |
| Barding | `1376 1377` | `1379 1378` |

The three-part gallery statue uses `12A2` at 4405,2609, `12A3` one tile north and `12A4` one tile west. The sculpted base spans all three pieces. Use a single complete figure in a tight niche. For the drying nets and the summoning circle, follow the two-dimensional pattern in `assembly_rules()`. Consecutive art IDs can turn a corner or return to the centre.

## Revision 5 design notes

The first view of a room should explain its use. At the archive the east shelves are wet and loose pages lead back to dry desks. The shipyard has a loading gap opposite the boat. The four ceremonial dolphins surround a working fountain, while a smaller pocket of fish collects under the broken edge of the plaza. The orb over the council seal is a visual landmark. All of these use the existing decorative item class.

| Reference in the local MULs | What carries over |
| --- | --- |
| Poseidon wreck, Sosaria 5258–5281 × 2098–2121 | Stalagmites and flowstone in hue 2487 form uneven, dense banks. At the east intake, tall pieces `0x08E0` and `0x08E8` step down to `0x08E6`, seaweed and fan coral. |
| Poseidon chamber, Sosaria 5218–5241 × 1958–1981 | The dark masonry hue 2886 separates deeper water from ordinary blue shallows. |
| Flooded Temple, Serpent Island 2458–2487 × 821–847 | Swamp edges soften the boundary of ruined paving. The four small corners `0x3278`–`0x327B` close into a patch of algae. |
| Undersea Castle, Savaged Empire 620–643 × 4036–4059 | Falls meet foam beside masonry. At the west sluice, each portcullis `0x06F5` backs a curtain of water `0x3517`, foam `0x351D` and a splash `0x352D`. |
| Furnace Vorpal Dock, Serpent Island 1965–1996 × 1738–1763 | Keep nautical gear together at the shore. A rope coil marks the break in the shipyard rails, with work tables and cargo on the dry side. |

The client calls `0x6598`–`0x659B` weeds. Their branching silhouettes work as gold, teal and bone-coloured sea fans. A stone block `0x0750` supports each cluster of salt crystals `0x61DE` at the four corners of the sphere court. The bath uses a water spout `0x23B2` over the spring. The agora and tide gardens use matching water edges around their lily pools.

## Assemblies

* **Water** uses the shore artwork from the existing Atlantis pools at 4288,2602 and 4362,2593. Each call to `inlet` describes a different shoreline with a span of wet corners per row. Adjacent tiles share corners, so the edges match and the interior fills completely. The generator checks for collisions with rugs and paving. These are passable overlays.
* **Tables** are one tile wide with matching end pieces: stone, marble, wood and log. Chairs and benches use the hues above; officers get log tables with wooden benches, scholars get marble, the council gets stone and marble, the household a log table with stools.
* **Floors** rotate between torn Atlantis carpet, ornate carpet, mosaic and bare stone with moss patches, so no two neighbouring rooms share a floor treatment.
* **Marine life** gathers near damage, grates and quay walls. Jellyfish appear in the public baths and atrium. Fish, lilies, bone deposits and an octopus distinguish other pools. The laboratory has a single animated tangle of tentacles inside its floor circle.
* **Whole sprites only.** Match the mates, hue, elevation and placement mode of split artwork. The generator checks each registered part independently, including the end pieces. Keep any deliberate wreckage separate from intact assemblies. Narrow runners use field tiles so they have a visible centre.
* **Light** alternates crystal fixtures and sconces on walls, blue braziers at doorways and dais corners, standing candelabra beside altars and tables, lantern posts on decks.
