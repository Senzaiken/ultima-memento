# Atlantis furnished-interior preview (revision 14)

[Open the whole-city map](Atlantis.html) in a browser. Uncheck **Our decorations** to see the original city. Uncheck **Original statics** to hide the original floors, walls and objects. Terrain stays visible, and switching layers keeps your position and zoom.

Drag to pan, scroll or pinch to zoom, and double-click to zoom at a point. Press **W** to fade the walls while original statics are visible. Use **Home** or the fit button to see all of Atlantis. The arrow keys and **+** and **−** also work. The readout gives floor coordinates and approximate room names.

The map is a standalone snapshot of the lower city on logical map 6 at Z −127. It combines the local terrain, existing statics and **6,893 decorative items in 135 arrangements**. It uses a single animation frame and omits live lighting, creatures and changes held only in a save. To rebuild it from the current manifest, run `python World/Source/Tools/build-atlantis-map.py` with Pillow installed. This step only writes the HTML file.

## Review notes

Zoom in and open **Notes** on the left. Choose **+ Item** and click a visible sprite, or **+ Area** and drag between opposite floor tiles. The turquoise highlight shows the selection. Enter the note and choose **Save**.

Click a numbered pin or choose a note in the list to return to it. **Show resolved** reveals finished notes and their recorded fixes. Item pins follow their layer visibility. If a rebuild moves an item, its note points to the old tile.

**Mark area complete** lets you drag a rectangle on the floor, optionally give it a name and press **Save**. You can also tick **Area complete** on an existing area note. **Hide completed** filters the new decorations whose anchor tiles fall inside those rectangles, including both endpoints. The original city stays visible. To reopen a section, choose it in the notes list, clear **Area complete** and save. Resolving feedback alone leaves the area visible.

The shared review lives in [Atlantis-notes.json](Atlantis-notes.json) beside the map. In Chrome, **Link notes file** connects this file for automatic writes on save and delete. Choose **All Files** if macOS greys out the JSON. The viewer remembers the file handle where supported. If Chrome needs permission again, click **Reconnect notes file**. Check for **Synced with Atlantis-notes.json**. The browser copy and **Export JSON** are backups. Rebuilding the HTML leaves the review file untouched.

For a design pass, read the shared file directly. Treat area notes as approximate. Follow the castle walls and room entrances, ignoring any part of a selection that spills outdoors. Preserve each note’s ID, target and text. After checking the change, set `resolved` to true, record the fix in `resolution` and advance `updated` in Unix milliseconds. Leave `complete` to the reviewer. The viewer merges by ID and timestamp on save, focus and **Sync now**. The `deleted` map records deletion times so older copies cannot restore removed notes.

## Revision 14 trees, walls and displays

[Compare the square, gallery and armoury](interior-preview-v14-interior.jpg) or [view the full square](interior-preview-v14-square.jpg). Ten of the original 33 preview trees remain, mainly at garden edges. The gallery monument now stands alone between the two cloaked figures. In the completed watch armoury, two banners spanned the doorway and three shields extended above the masonry. Only those five fixtures were removed from completed areas. Both completion marks remain.

[Compare the displays](interior-preview-v14-displays.jpg). Potters use stone counters for the wider vessels, the vestry table holds folded cloth, a brush and a candle and the trophy hall displays a model ship, rope, a pearl and plans. The [walking map](interior-preview-v14-routes.png) includes all 45 tested approaches and 25,157 floor positions reachable from the west gate and back.

Run `python World/Source/Tools/check-atlantis-sprites.py` with Pillow installed to review the generated placements against the local artwork. It reports tall silhouettes above nearby walls, wide tabletop sprites and items with little visible contact with their supports. These are visual checks for the offline map. Review side edges at doorways and corners in the viewer with both layers visible.

## Revision 13 tide gardens

[View the whole square](interior-preview-v13-square.jpg) or [compare the three changes](interior-preview-v13-gardens.jpg). Shallow lily pools and benches replace the throne and Neptune shrine south of the sphere. From the council, walk straight between the stair guards or turn east along the north bank of the pools. In the mariners’ bunks, the fishing net is visible again after removing the sea serpent mount that clipped through the wall.

The [walking map](interior-preview-v13-routes.png) includes both garden paths among 45 tested approaches. A player can reach 25,113 floor positions and return to the west gate. The two completed areas retain all 250 placements.

## Revision 12 facing and walking routes

[Compare the gallery, counting house and kitchen](interior-preview-v12-facing.jpg). The gallery monument stands against the north wall. The kitchen table and stools sit along the back of the room. In the counting house, the chest latches face the open floor.

The [walking map](interior-preview-v12-routes.png) shows where a regular player can walk from the west gate and back with the preview installed. North is up. The pale green area is the connected set of two-by-two footprints. The yellow markers show all 43 tested approaches. The darker teal includes narrower spaces and steps. These results use the lower castle floor, original statics and all 135 preview arrangements. Live objects, mobiles and teleporter callbacks are outside this test.

## Revision 11 colour review

- [Sphere court, tidal archive and atrium](interior-preview-v11-palette.jpg) shows the original wall and carpet colours on the new furniture and fabrics. The gold seals still mark the sphere approaches.
- [Banquet hall, quay and crypt](interior-preview-v11-interiors.jpg) shows how the new carpet sits beside the old torn rugs and how the nets, coral and stonework read against the walls.

Revision 11 changes 1,912 hues and uses a blue jellyfish in the atrium. The layout, completed areas and original statics are unchanged. See the [palette notes](style-guide.md#revision-11-colour-matching) for the source hues.

## Revision 10 walkthrough

- [Sphere court](interior-preview-v10-sphere.jpg) shows the central crossing at 4378,2610. Follow any of the four gold seals between the columns. [Compare the approaches and lantern avenue](interior-preview-v10-court.jpg) to see where the stone strips came out.
- [Western rooms](interior-preview-v10-west.jpg) compares the original shrine, training hall, banquet hall and vaults with the additions. In the viewer, toggle **Our decorations** to see the original furnishings underneath.
- [Southern interiors](interior-preview-v10-south.jpg) shows the pilgrims’ hall, galley and memorial rooms. The crypt has four aligned sarcophagi and a clear crossing from the chapel.

## Revision 9 walkthrough

- [Halls and crossings](interior-preview-v9-halls.jpg) compares the archive, leviathan hall and market approach. Follow the matched reading bays east, then look for the pairs of low lights marking the exits from the exhibit hall.
- [Southern interiors](interior-preview-v9-south.jpg) compares the crypt, banquet hall and stair. The stair route starts at the pair of guards south of the council. The colonnade leads from the market to the turn into the salt store.

## Revision 8 northwest interiors

[Compare the three rooms before and after](interior-preview-v8-northwest.jpg). The western archive now has a chart desk, and the passage to the shops has a weighing station. The armory’s guards frame the north arch. Both side arches open onto the central rug.

## Revision 7 layout pass

The sphere at 4378,2610 marks the junction of the council, garden and agora. A low lily pool replaces the fountain. One leviathan display remains in the north hall. The vestry has a single west-facing chest and the kitchen has a separate store. Cave-floor fragments cut through the exposed carpet at the mariners’ table.

## Earlier comparisons from revision 5

These comparisons use the local Memento MUL art, hues and lower-level statics. They show one frame of animated art. The live client adds lighting, animation and any items already in the save.

- [Council, agora and tide bell](interior-preview-v5-civic.jpg)
- [Baths, west sluice and east intake](interior-preview-v5-water.jpg)
- [Shipwrights’ dock, archive and crypt](interior-preview-v5-harbour.jpg)

See the [style guide](style-guide.md) for the dungeon references and art choices. The v4 images and asset inventory describe the previous layouts.

**Refreshing a preview** — Run `[AtlantisDecor status` first. The server skips groups that already exist. Preserve any hand-placed work before using `[AtlantisDecor clear`, which also removes palette items. From outside the rooms, use `[AtlantisDecor check` and then `[AtlantisDecor preview`. All three accept a district to limit their scope.

## Commands

The decoration lives in **`Data/Atlantis/Decorations.json`**: a `placements` array where each entry is `district, group, art, hue, x, y, z, mode`. The generator writes it, the game reads it, and `[AtlantisSave` writes back into it. Nothing here touches MUL files; every piece is a normal saved world item (`AtlantisPreviewItem`, immovable unless unfrozen).

| Command | Behavior |
| --- | --- |
| `[AtlantisDecor` | Open the palette: every art/hue pair used in Atlantis, six by five per page, with a name or `0x` filter. Tap an item, target a spot, and a movable copy is placed there (on top of whatever you target). The palette reopens after each placement. |
| `[AtlantisDecor preview [district]` | Place every arrangement from the JSON that fits |
| `[AtlantisDecor check [district]` | Report what would be placed without creating items |
| `[AtlantisDecor go [district]` | Travel to the first arrangement of a district |
| `[AtlantisDecor status` | Count placed items by district |
| `[AtlantisDecor clear [district]` | Remove placed items (including anything placed from the palette or saved in game) |
| `[AtlantisSave` | Target two corners; everything between them that is a `Static` or a placed item is written into the JSON as one arrangement named after the corner (`saved_X_Y`), and fixed in place |
| `[AtlantisSave <name>` | Same, with your own arrangement name (letters, digits, underscores) |
| `[AtlantisSave unfreeze [district]` | Make the placed items movable so you can drag them around |
| `[AtlantisSave freeze [district]` | Fix them in place again without saving |

Districts are `north`, `central`, `east`, `south`, or `all` (the default; `go` defaults to north).

### Editing loop

1. `[AtlantisDecor preview` once after a restart to spawn the current JSON.
2. Walk a room. `[AtlantisSave unfreeze` lets you drag pieces; `[AtlantisDecor` places new pieces from the palette; `[Delete` removes; `[Props` changes hue or art.
3. `[AtlantisSave` and target the two corners of the room. The whole of any arrangement the rectangle touches is absorbed and replaced, so partial selections never leave a torn group behind. Teleporters, doors, containers and other typed items are ignored and listed. Placement modes are inferred from the world: floor items, flat passable decals as overlays, raised items as `surface` when something under them supports them and `north`/`west` when a wall backs them; a raised item with neither is skipped and reported. Groups over 300 items or 32 tiles are split automatically.
4. The complete manifest is validated before anything is written. On success the previous file is copied to `Data/Atlantis/Backups/`, the JSON is replaced with `"savedInGame": true`, plain Statics you added become owned items, everything saved is fixed in place, and `status`/`clear`/`preview` keep working without a restart.

Once `savedInGame` is true, `build-atlantis-preview.py` refuses to overwrite the JSON unless run with `--force`, so in-game edits are not lost by re-running the generator. Apply `preview` from outside the rooms; a mobile or unexpected item inside an arrangement causes that arrangement to be skipped and reported, and `preview` never re-places an arrangement that is already present (clear first).

## Arrangements

Centres are approximate landmarks. They may contain furniture. The north has 2,479 items, central 1,024, east 1,278 and south 2,112.

| District | Arrangement | Centre (X, Y) at Z −127 | Items | What it is |
| --- | --- | --- | ---: | --- |
| North | Tidal archive | 4335, 2526 | 204 | Vine-covered stacks and reading tables. Loose folios drift past a broken cabinet in the flooded east corner. |
| North | Chart annex | 4315, 2527 | 79 | Wall chart, globe and marble desk with a sextant and spyglass. A broken shelf spills pages into a shallow pool. |
| North | Provisioners’ passage | 4315, 2546 | 86 | A weighing desk and supplies line the west wall. A runner leads to the crystal lamps at the service entrance. |
| North | City watch armory | 4331, 2563 | 157 | Paired guards, a blue and gold crossing, repair bench, horse armor, training dummies and a watch desk. |
| North | Navigators chartroom | 4379, 2547 | 73 | Wall maps and three chart desks. A sextant and spyglass share a marble work surface. |
| North | Officers refectory | 4411, 2547 | 149 | Seven-tile log table with wooden benches on a sea-green carpet, marble serving counter, kegs and cauldron, curtains and banners, gaming table, hammock and cot in the south bay, a collapsed corner |
| North | Watch barracks | 4363, 2563 | 119 | Five cots with foot lockers (two still occupied), hammocks, a dice table, weapon stand, mosaic medallion, hay, mushrooms in the leaking corner |
| North | Bath house | 4395, 2562 | 220 | A single scalloped spring with a rising jet, fish and a jellyfish, wall basins, maritime statues and perimeter benches. |
| North | Hall of the leviathan west | 4435, 2539 | 86 | Bordered runner, one skull and rib display and paired lights at the south opening. |
| North | Hall of the leviathan east | 4459, 2539 | 91 | A matching runner passes a model ship and charts. Low lights mark the turn into the armorial hall. |
| North | Harbour storehouse | 4419, 2575 | 120 | Crates on a wooden deck, barrels and sacks, hanging nets, anchor, buoy, a clerk's log table, a crushed worker, squid and crabs |
| North | Refectory kitchen | 4382, 2535 | 63 | Hanging cauldrons, log and wood tables of food, water tub, sacks and jars, cook's skeleton, fish heads and mushrooms |
| North | Kitchen stores | 4370, 2530 | 13 | Shelves of provisions, crates and barrels in the corner beside the kitchen. |
| North | Weavers workshop | 4351, 2539 | 30 | A loom and a cloth shelf against the west wall, two spinning wheels, worktable and wool baskets. |
| North | Chandlery | 4331, 2539 | 54 | Candle and oil shop: shelves of candles, wax pots and beeswax, oil flasks, unlit and lit lanterns, lantern posts, a cauldron for wax |
| North | Granary | 4347, 2546 | 48 | Hay and grain sacks separated by a clear loading aisle, with baskets, casks and crates at the far end. |
| North | Brewery | 4443, 2579 | 54 | Two rows of barrels and kegs, grape tubs, mash cauldron, a log table of wine bottles and glasses, broken barrels, a drunkard's skeleton |
| North | Trophy hall | 4447, 2551 | 61 | A ship model, harpoon rope, pearl and plans on the display table between a net and a ship’s wheel. |
| North | Counting house | 4455, 2571 | 40 | Writing tables with abacus, scales and ledgers, a marble table of silver, gold and copper ingots, strongboxes and metal chests, royal vault, scattered coins |
| North | Collapsed passage | 4379, 2563 | 34 | Broken pillars, rubble and ruined wall stubs, sinkholes and cracks, fallen statue fragments, crystals, a crushed skeleton |
| North | Rope walk | 4379, 2579 | 47 | Posts with rope coils between them, racks of canvas, harpoon rope, oars, a workbench of tools, anchor, buoy, cargo |
| North | Avenue of lanterns west | 4422, 2563 | 14 | Paired lanterns guide the crossing, with benches and a crystal at the edge. |
| North | Avenue of lanterns east | 4449, 2563 | 14 | Paired lanterns continue toward the armorial hall. Coral and benches sit to one side. |
| North | Drain channel west | 4330, 2579 | 102 | Twin grated falls feed a broad pool. A short iron crossing spans the narrowing channel. |
| North | Drain channel east | 4350, 2579 | 94 | Dark water under a collapsed intake, flowstone, a hanging net, a stranded chest and an octopus. |
| North | Gallery of busts | 4427, 2552 | 75 | Portraits on the west wall facing busts and statuettes on pedestals, marble benches, candelabra, a sea-green runner |
| North | Armorial hall | 4459, 2552 | 63 | A wall of shields, armour stands, sword displays and a sword in a stone on a teal runner, braziers |
| North | Minstrels gallery | 4366, 2539 | 23 | Four music stands facing the benches, a harp, lute, drum, flute and the remains of a minstrel. |
| North | Pantry passage | 4394, 2543 | 32 | Shelves of cheese, ham and sausage, crates and sacks of food, baskets of bread, water barrels |
| North | Vestry | 4358, 2531 | 19 | One chest, wall hangings and a marble table for vestments flanked by candelabra. |
| North | Root cellar | 4322, 2546 | 22 | Sacks, an apple basket, turnip crate, garlic, water barrels, mushrooms |
| North | Smokehouse | 4331, 2546 | 20 | Shelves of hams, fish and sausage, a small brazier and cauldron, water barrel and baskets |
| North | Cooperage | 4435, 2571 | 22 | Barrel staves, unfinished and broken barrels, woodworker's bench with saw and hammer, boards, wood curls |
| North | Pitch store | 4443, 2571 | 19 | Pitch cauldron, tar barrels, buckets and brushes, ship planks, rope |
| North | Sentry corridor | 4347, 2563 | 28 | Three cells: a sentry post with brazier and bench, a bannered passage, and a tapestried niche with a statue |
| North | Bath vestibule | 4394, 2579 | 17 | Basin, water tub, marble benches, towels, urn, suds |
| North | Oubliette | 4459, 2579 | 18 | Two cages with prisoners, chains, grate, skulls, a small brazier |
| North | Stair niche | 4362, 2546 | 16 | Tapestry, statue, marble bench, urn, crystal |
| North | East gate niche | 4467, 2547 | 14 | Statue between two small braziers, coral and a crystal light |
| North | Serpent offerings | 4296, 2567 | 23 | Blue lights at the shrine end of a dark rug between the existing pews. |
| North | Processional gallery | 4309, 2562 | 8 | Seats and candelabra against the long wall beyond the serpent. |
| North | Quartermasters desk | 4307, 2572 | 8 | Ledger, helmet and secure chest at the entrance to the training hall. |
| Central | West promenade | 4336, 2634 | 9 | Benches and lanterns along the approach from the west. |
| Central | Stair crossing | 4360, 2634 | 11 | A pair of guards marks the turn from the promenade toward the stair. |
| Central | Scriptorium | 4343, 2603 | 67 | Dusty bookcases, two writing tables, easel, covered chair, torn Atlantis carpet |
| Central | Council of tides | 4366, 2614 | 106 | Paired council tables beside the west colonnade and its gold seal. |
| Central | West tide garden | 4362, 2627 | 89 | A lily pool and a sheltered coral basin flank the open path from the council to the stair guards. |
| Central | Gatehouse watch | 4350, 2619 | 30 | Guards' dice table, weapon rack, two cages with prisoners' skeletons, iron grates |
| Central | Fishmongers arcade | 4336, 2587 | 93 | Four fish stalls with scales, cut fish, nets, baskets, barrels, lanterns and a fish pool. |
| Central | Votive path | 4357, 2594 | 49 | A line of votive candles and offerings (coins, gems, pearls, dried flowers) beside the existing central pool, a small altar, floor runes, statues |
| Central | Poolside garden | 4371, 2599 | 12 | Marble benches, kelp and coral along the old pool. |
| Central | Forecourt of the tide bell | 4368, 2587 | 35 | A bell and two pearls on a marble table flanked by seahorses, with blue chimes behind. |
| Central | Pottery | 4323, 2599 | 50 | Stone counters with vases and urns, a kiln, water tub and stool, rows of urns, vases and jars on the floor, a potter's skeleton |
| Central | Wash house | 4331, 2623 | 40 | Water tubs and troughs, boiling cauldron, marble table of folded cloth, buckets, baskets, drying sheets on the walls, suds |
| Central | Lecture hall | 4339, 2594 | 47 | Paired two-seat benches face the lecturer. Books lie on the seats and a transverse aisle connects to the scriptorium. |
| Central | Timekeepers alcove | 4343, 2627 | 25 | Marble table of hourglasses, grandfather clock, broken clock, benches, a fallen timekeeper |
| Central | Scroll store | 4351, 2611 | 29 | Shelves and crates of scrolls, scrolls scattered on the floor, broken armoire, ladder, damaged books |
| Central | Well of tides | 4324, 2611 | 21 | A stone well with buckets and rope, troughs, benches, lamp post |
| Central | Lantern corner | 4338, 2611 | 10 | Lanterns mark the turn beside a marble seat, urns and coral. |
| Central | Sphere court | 4378, 2607 | 130 | At 4378,2610 a blue sphere rises above a gilt pedestal between four crystal lights. The northern and southern approaches mirror one another. |
| Central | West gate gallery | 4259, 2602 | 20 | Sconces, hanging banners and seats behind the original columns. |
| Central | West gate seats | 4258, 2618 | 27 | Matching marble seats and a pocket of coral along the south edge of the gate hall. |
| Central | Old armory forge | 4311, 2587 | 14 | Anvil, forge tools and equipment bench beside the training floor. |
| Central | Training seats | 4300, 2585 | 6 | Two marble benches and a pair of armour displays near the dummies. |
| Central | Wine station | 4297, 2596 | 13 | Casks, cups and a service table beside the original banquet hall. |
| Central | Banquet minstrels | 4299, 2617 | 47 | Harp, instruments and seating on a bordered rug clear of the torn carpets. |
| Central | Feast garden | 4297, 2625 | 33 | A marble seat beside a small pool of coral and jellyfish. |
| Central | Scholars alcove | 4312, 2596 | 11 | Reading table, lamp and marble bench by the old shelves. |
| East | Keepers library | 4411, 2595 | 95 | Paired marble reading tables with matching rugs and chairs, tall bookcases and a ladder. |
| East | Curators treasury | 4455, 2595 | 76 | Treasure piles, coins and gems, crown and orb on a marble table, ornate chests and a royal vault, display pedestals, gem veins, a thief's skeleton with lockpicks |
| East | Sculpture gallery | 4407, 2613 | 45 | A three-piece monument against the north wall, cloaked figures and paired swans around the open crossing. |
| East | Residential music room | 4443, 2603 | 77 | Harp, lute, drum and flute on an algae-green carpet, game table, armoire and drawers, potted plants, sheet music |
| East | Atrium | 4443, 2611 | 79 | A blue jellyfish suspended between banks of gold and teal sea fans, framed by columns and benches. |
| East | Noble bedchamber | 4443, 2619 | 80 | Ruined four-post bed with its occupant, dresser with mirror, wash basin, writing table, harp, broken bed, servant's cot, moss and mushrooms |
| East | Agora north | 4390, 2603 | 72 | Dolphins flank a shallow lily pool. The east seal lines up with the colonnade and the sphere. |
| East | East tide garden | 4390, 2624 | 86 | The agora opens onto paired benches, potted trees and pools with a view towards the sphere. |
| East | Mosaic gallery west | 4442, 2587 | 69 | Four small mosaics in four hues between columns, statues, benches, tapestries on the west wall |
| East | Mosaic gallery east | 4462, 2587 | 62 | Three framed mosaics, columns, banners and a collapsed end with rubble and kelp. |
| East | Stables | 4467, 2611 | 56 | Four railed stalls with hay and sheaves, troughs and buckets, saddle and bridle, barding, sea-horse statues, a groom in the hay |
| East | Memorial wall | 4419, 2614 | 46 | Tattered banners along the west wall, rows of gravestones with candles and dried flowers, a stone altar, memorial statues |
| East | Nursery | 4415, 2627 | 51 | Rocking horse, music box, doll, two cots and a ruined bed, pillows, a table with cake and muffins, colourful paintings |
| East | Private bath | 4427, 2623 | 45 | Bathtub, basins and water tub, mirror, curtains, towels, urns, a lily pool |
| East | Priests cell | 4459, 2623 | 25 | Small altar with a rune, tome on a pedestal, cot, chest, tapestry, a kneeling skeleton |
| East | Rubble fall | 4403, 2627 | 31 | A collapsed passage of rocks, ruined walls, sinkholes, statue fragments, coral and crystals, a crushed skeleton and a rusty chest |
| East | Antechamber | 4395, 2586 | 56 | Banners and weapons on the north wall, paired guard statues flanking the door, braziers, a teal runner, petition table, marble benches |
| East | Cartwrights yard | 4419, 2587 | 43 | Timber, spare wheels, a three-piece workbench and a tool table grouped along the sides of the yard. |
| East | Bindery | 4427, 2599 | 34 | Shelves of books, writing table with quill, a wood table of thread and scissors, damaged books, a binder's skeleton |
| East | Illuminators studio | 4435, 2594 | 17 | Colourful paintings on the north wall, two easels, table of paints and brushes, stool |
| East | Vault niche | 4467, 2594 | 14 | Lit sconces, statue, small braziers, gem vein, scattered coins, rusty chest, east of the treasury door |
| East | Lamp niche | 4458, 2603 | 15 | Tapestry, lamp post, marble bench, urn and vase |
| East | Shrine niche | 4459, 2610 | 16 | Trident altar on a plinth, banner and tapestry, candelabra, statue, rune, dried flowers |
| East | Linen store | 4443, 2628 | 20 | Shelves of folded cloth, baskets, chests, yarn, stool |
| East | Servants quarters | 4450, 2628 | 16 | Two cots (one occupied), foot locker, stool, candle, pillow |
| East | Tack room | 4467, 2630 | 24 | Saddles, barding, bridle, whip and horseshoes, pegboard and brush shelf, hay, chest |
| East | Galley stores | 4415, 2633 | 28 | Nets, shelving and a fish preparation table at the back of the mess. |
| South | Portrait walk | 4331, 2643 | 53 | A bordered runner and viewing benches opposite the original paintings. |
| South | Treasury counter | 4350, 2644 | 10 | Scales, coins and a ledger beside the existing treasure. |
| South | Heralds walk | 4364, 2642 | 40 | A sea-green runner leads through the arch from the council toward the stair. |
| South | Stair charts | 4370, 2643 | 18 | A marble chart desk and bookcase in the side room by the stair. |
| South | Stair landing | 4363, 2652 | 42 | Paired crystal lamps, seating and an inset mosaic at the stair. |
| South | Banquet service | 4330, 2651 | 21 | Serving tables with casks behind the north row of dining tables. |
| South | Banquet lounge | 4331, 2668 | 10 | Stone seats and candles on either side of the southern exit. |
| South | Stair garden | 4364, 2666 | 45 | Small pool with coral and fish beside the landing. |
| South | Guild records | 4329, 2682 | 14 | An accounting desk with two chairs, scales and crates of ledgers. |
| South | Stair guard | 4363, 2679 | 20 | Short sea-green runner and paired braziers at the southern passage. |
| South | Quay passage | 4379, 2659 | 20 | Lamps, nets and cargo connect the harbour to the chapel turn. |
| South | Quay turn | 4372, 2675 | 18 | Cargo, shelves, nets and a chart desk beside the turn. |
| South | Mariners mess | 4413, 2647 | 247 | Broken banquet table on torn carpet (as at 4287,2617), a bar with kegs and skull mugs, hammocks, hanging nets, ship’s wheel, anchor, dice table, octopus pool |
| South | Sunken household | 4447, 2667 | 65 | Kitchen with cauldron and log table, spinning wheel and loom, ruined bed and cot, algae-green carpet, hay and mushrooms |
| South | Crypt of the tide lords | 4415, 2673 | 124 | Swans flank the memorial. Four sarcophagi line the aisle, with two urns on dry stone at the south end. |
| South | Chapel annex | 4403, 2678 | 55 | Tapestries, a knight, benches, a stone table with a crystal ball and a lily pool. |
| South | Shipwrights dock | 4395, 2659 | 293 | A long slip with a boat at the rail opening and a flooded hull at the plank pile. Cargo, shipwright’s table, hammock and leviathan skull. |
| South | Infirmary | 4443, 2641 | 114 | Four cots with basins (two occupied), bandages, a marble table of herbs and flasks, troughs, alchemy stand, sea-green carpet, moss and mushrooms |
| South | Tide mages laboratory | 4463, 2647 | 102 | Tentacles in the summoning circle, floor runes, candles, alchemy benches and a dark specimen pool. |
| South | Colonnade of the drowned | 4447, 2659 | 113 | Paired columns frame the market crossing. Guards and crystal lamps mark the turn into the salt store. |
| South | Embalmers workshop | 4463, 2677 | 47 | A stone slab with a body, canopic jars, marble table of mortar, scales and alchemy stand, clean bandages, cauldron, an open sarcophagus |
| South | Ossuary | 4427, 2673 | 90 | A bordered dark runner flanked by paired coffins, skulls, blue lights and chains. |
| South | Net menders | 4419, 2658 | 47 | Two full drying nets with spools and stools, wall nets, cargo, a buoy and a clear lane beside the quay. |
| South | Salt store | 4459, 2667 | 21 | Sea-salt crates and salt piles, sacks, salt crystals, a barrel and a crate of scales |
| South | Reagent store | 4467, 2663 | 47 | Shelves of potions, dried herbs, garlic, nightshade, mandrake, ginseng and bloodmoss, giant mushrooms and a fungus patch, cauldron |
| South | Well court | 4446, 2676 | 21 | A stone well with buckets, troughs, benches, lamp post |
| South | Harbour steps | 4385, 2642 | 21 | Nets and lamp on the wall, anchor, plank, anchor rope, buoy, barrel and crates, a crab pot, fishing pole |
| South | Wreck scatter | 4385, 2675 | 24 | Ship planks, flowstone, cannon, broken barrels, rusty chest, bones, coral, sinkholes |
| South | Chapel porch | 4394, 2678 | 25 | Tapestry, marble benches, statue, candelabra, votive candles, dried flowers, urns |
| South | Market stalls | 4442, 2651 | 43 | Three log-table stalls divided by walls: cloth, pottery and fruit, with baskets, urns and a lamp post |
| South | Ossuary nook | 4434, 2667 | 11 | Tapestry, stone bench, urn, skull pile and skull candle |
| South | Alchemists bench | 4294, 2643 | 13 | A marble workbench with scales, flasks and a mortar. |
| South | Vault appraisal | 4298, 2658 | 13 | Scales and ledger beside the original treasure piles. |
| South | Vault stores | 4311, 2649 | 11 | Crated goods, casks and a counting table at the edge of the vault. |
| South | Bonded stores | 4323, 2693 | 8 | Barrels, crates and rope in the old storeroom. |
| South | Customs ledger | 4339, 2691 | 13 | A writing desk and lockbox beside the stored goods. |
| South | Pilgrims hall | 4379, 2687 | 147 | Twin banks of marble seats face a book between dolphins. Coral grows along the west wall. |
| South | Memorial register | 4435, 2676 | 40 | A writing desk, records and waiting benches between the ossuary and well. |
| South | Vigil gallery | 4447, 2683 | 27 | Urns and candles along the outer wall opposite the seats. |
| South | Galley pass | 4416, 2637 | 19 | Paired serving tables leave an opening for the mess. |

## Implementation and verification

The command reads [Decorations.json](../../Data/Atlantis/Decorations.json) (format 2; room keys keep the `_v2_` prefix the command requires). The generator [build-atlantis-preview.py](../../Source/Tools/build-atlantis-preview.py) holds the palette, the reusable assemblies and every layout, and validates clear floors, wall backing, raised supports, overlay artwork (height ≤ 1, passable), room separation, district bounds and walking connectivity against the MUL files before writing the manifest. It also checks the footprints of multi-part assemblies, overlapping wall fixtures and two-tile-wide routes between 45 public landmarks. Other checks cover 78 desk and dining chairs, 15 mirrored pairs and straight approaches through 138 openings in the original walls. The four approaches to the sphere must stay three tiles wide for twelve tiles.

Placement modes are `floor`, `overlay`, `surface`, `north` and `west`. The manifest cap in `AtlantisDecor.cs` is 8,000 items. The JSON reader is a small parser inside the script (no library), tolerant of trailing commas so hand edits survive. Items lit in the client: crystal fixtures and sconces, salt crystals, braziers, candelabra, candles, lanterns, gem veins and floor runes.

```powershell
python World/Source/Tools/build-atlantis-preview.py
powershell -NoProfile -File World/Source/Tools/test-atlantis-preview.ps1
```

The harness checks preview placement against the real map in an isolated world, including conflict handling, persistence and cleanup. Revision 14 passed all 41 checks with 6,893 placements. On macOS the isolated Mono test runner needs the same Unix platform setting that server startup normally supplies, so the map reader uses libc. No shard saves or MUL files are written by the harness.
