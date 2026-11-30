PtDesigns — Repair Shop and Workshop v1.0 (Small Business)

24 static 2D Small Business props for shops and service businesses. A repair
shop and workshop: heavy workbench, rolling tool cabinet, tool board, parts
bin cabinet, drill press, bench grinder, air compressor, mechanic's stool,
electronics bench, bicycle repair stand, parts washer, stepladder, vise,
cordless drill, socket set, multimeter, soldering station, bench power supply,
parts tray, cable reel, jack stands, drain pan, gloves and goggles, and a work
light.

Designed by PtDesigns, Packaged with AI tools. Released under CC0 1.0 (see
LICENSE.txt) — free for personal and commercial use, no attribution required.

WHAT THESE ARE (AND ARE NOT)
- Individual transparent PNG props (RGBA), mixed sizes (49–202 px wide, 47–222
  px tall).
- Painted pixel-art style with an isometric-inspired viewpoint; full-size
  pieces keep their edge anti-aliasing, reduced items have crisp edges.
- All props share one consistent scale: 256 px per floor tile (a 256×128
  isometric tile, about 1.5 m per tile edge and 100 px per metre of height;
  Cozy Shops Foundations tiles at 2x).
- Not a tile set or grid-aligned, and not animated (single frame per prop).

CONTENTS
- sprites/ — 24 trimmed PNGs, 8 px transparent padding on every side, named
  NN_name.png.
- atlas.png — all sprites in one sheet (808×1332).
- manifest.json — world scale, and per sprite: file, size, suggested pivot,
  atlas_rect [x, y, w, h] (top-left origin), scale_factor, approximate real
  size in metres, sha256.
- asset_index.csv — same data as a spreadsheet.
- previews/ — labelled contact sheets on dark and light backgrounds. For easy
  viewing each prop is enlarged by the whole-number nearest-neighbour factor
  shown in its cell; the sprite files are at true shared scale. The _2x sheets
  use larger cells.
- examples/ — 3 furnished example rooms (tiles drawn at 2x, props at their
  native size): mechanical workbench, electronics repair, service bay. Every
  prop in this pack appears at least once. The rooms are built from the
  separate free Cozy Shops Foundations tile pack (floor and wall tiles are not
  included here).
- source/source_sheet.png — the original generated sheet the sprites were cut
  from, before resizing (alpha-cleaned).
- LICENSE.txt, README.txt.

SPRITES
  No.  name                              size (px)   scale
  01   heavy_repair_workbench            202×174     3/4
  02   rolling_tool_cabinet              148×163     2/3
  03   stocked_wall_tool_board           118×120     1/2
  04   tall_parts_bin_cabinet            144×222     3/4
  05   tabletop_drill_press              91×140      1/2
  06   twin_wheel_bench_grinder          87×76       1/3
  07   portable_air_compressor           130×122     1/2
  08   low_mechanics_stool               97×115      1/2
  09   electronics_repair_bench          202×202     3/4
  10   bicycle_repair_stand              168×203     3/4
  11   floor_standing_parts_washer       121×145     1/2
  12   folding_stepladder                146×191     2/3
  13   bench_vise                        61×53       1/5
  14   cordless_drill_battery_set        61×56       1/5
  15   socket_ratchet_case               61×63       1/5
  16   multimeter_probe_set              49×49       1/6
  17   soldering_station                 72×62       1/4
  18   bench_power_supply                63×61       1/4
  19   small_parts_sorting_tray          63×48       1/5
  20   portable_cable_reel               77×86       1/3
  21   axle_jack_stand_pair              88×91       1/3
  22   oil_drain_pan                     96×66       1/3
  23   work_gloves_safety_goggles        62×47       1/5
  24   caged_inspection_work_light       55×70       1/4

USING IN GODOT 4
Tested in Godot 4.7.2 (Compatibility renderer): all 24 sprites import, match
their atlas regions pixel-for-pixel and display correctly.
- Set Project Settings → Rendering → Textures → Default Texture Filter =
  Nearest; leave mipmaps off.
- Sprite2D: centered = false, offset = -pivot_pixels (from manifest.json), so
  the node position is the prop's ground point.
- Atlas: AtlasTexture with atlas = atlas.png and region = Rect2(atlas_rect).
- Use every prop at the same scale; scale the whole scene by whole numbers for
  a crisp look.

PIVOTS
Suggested pivot is bottom-centre (width/2, height−8) — the bottom of the 8 px
padding. It is not a measured ground-contact point: wall-mounted, hanging and
countertop items need adjustment.

ROOM TILES
These props share the 128×64 isometric look of the free PtDesigns Cozy Shops
Foundations tile pack, which the example rooms use. Tile pieces use a 132×196
canvas with origin (66,130); a piece at map cell (u, v) is drawn at (origin_x
+ 64*(u-v) - 66, origin_y + 32*(u+v) - 130). To match these props, draw the
tiles at 2x (nearest-neighbour): (origin_x + 128*(u-v) - 132, origin_y +
64*(u+v) - 260).

KNOWN LIMITATIONS
- Real-world sizes in manifest.json are approximate typical sizes, used only
  to set the shared scale.
- One viewpoint only: no rotations, alternate views, animation or collision
  shapes.

QC APPLIED FOR V1.0
- Opaque areas made fully opaque; invisible alpha haze removed around every
  sprite; hidden RGB under fully transparent pixels zeroed (prevents halos
  when filtering).
- Resized to one shared real-world scale: small items reduced with nearest-
  neighbour at whole-number factors (1/2 to 1/8); a few larger pieces use 3/4
  or 2/3 with a crisp method that only copies existing pixels. No blur, no new
  colours.
- PNG metadata chunks stripped.
- Verified: every PNG opens, RGBA, consistent 8 px padding, no clipping, no
  empty or duplicate sprites, manifest/CSV sizes and atlas rects match the
  sprites pixel-for-pixel.
- 07 air compressor: yellow tank and frame recoloured to neutral grey using
  only colours already in the sprite, for a generic look; applied to the
  sprite, atlas, source sheet and examples.
- 14 cordless drill and battery: orange housing recoloured to neutral grey
  using only colours already in the sprite, for a generic look; applied to the
  sprite, atlas, source sheet and examples.
- 16 multimeter: yellow case recoloured to plain grey using only colours
  already in the sprite, for a generic look; applied to the sprite, atlas,
  source sheet and examples.

PtDesigns
