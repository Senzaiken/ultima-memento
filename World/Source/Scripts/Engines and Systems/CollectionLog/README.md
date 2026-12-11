# Extending the Collection Log

## Items and categories

Add a `CollectionEntry` to the relevant category in `CollectionLogCatalog.cs`. The first graphic ID is the permanent account credit. Keep it stable when renaming an item, moving it to another category, or changing its preview. The default preview uses that graphic. Check that players can obtain the actual item before adding it.

- **Alternate artwork.** Put flipped or alternate scan IDs in the entry's `A(...)` list. Each ID can belong to only one entry. Both facings then count toward the same find.
- **Multipart or deed artwork.** Supply `D(T(graphic, x, y), ...)` with top-left pixel offsets for the assembled preview. The broken bed is an example. Displaying a component does not automatically make its graphic scannable.
- **Installations.** Declare the concrete deed and placed add-on types together in the entry's `InstallationTypes`. The scanner uses the registered parent when a player targets an installed component. Shared crate graphics can represent several distinct finds this way.
- **Shared inventory art.** Use the entry's `AcceptsItem` predicate when only certain item classes with the same graphic qualify. Winter Beacon and Bloody Water show positive and negative checks.
- **Categories.** Add a named `CollectionCategory` with a unique positive ID and a list of entries. The gump builds its buttons, grid pages, filters and percentages from the catalog.

Retire an item by removing its entry. Saved dates remain in the account tag, and only active catalog entries contribute to completion. Reusing a retired credit ID for an unrelated item would carry the old credit over.

## Missing artwork

New entries use the standard missing hue, silver frame and black overlay automatically. To give a sprite a custom grayscale preview, add its original static ID and an unused destination static ID to `World/Data/System/CFG/CollectionLogArtwork.xml`. Published destination IDs are permanent. The shard and the client-art builder both read this file.

Run `python World/Source/Tools/build-collection-art.py "<plant-enabled Client Data Files>" "<new output directory>"` for an artwork change. Ship the generated MUL files with the shard's matching artwork manifest. Adding a normal entry, alternate facing or category using existing client art requires only a shard script update.
