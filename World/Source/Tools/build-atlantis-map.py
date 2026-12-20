"""Build a standalone, offline lower Atlantis map. Requires Python 3 and Pillow."""
import base64
from collections import defaultdict
from io import BytesIO
import json
from pathlib import Path
import runpy
import struct

from PIL import Image

TOOLS = Path(__file__).resolve().parent
layout = runpy.run_path(str(TOOLS / 'build-atlantis-preview.py'))
WORLD, FILES = layout['WORLD'], layout['FILES']
OUTPUT = WORLD / 'Documentation/Atlantis/Atlantis.html'
BOUNDS = (4125, 2424, 4543, 2760)  # Hall of Ktulu in Regions.xml, inclusive
FLOOR = layout['FLOOR_Z']
# Flags belong to individual draws. A tinted sprite can occur in both layers.
STATIC, DECORATION, WALL = 0x2000, 0x4000, 0x8000


def rgb(value):
    return tuple(((value >> shift) & 31) * 255 // 31 for shift in (10, 5, 0)) + (255,)


class Art:
    def __init__(self):
        self.index = (FILES / 'artidx.mul').read_bytes()
        self.art = (FILES / 'art.mul').read_bytes()
        self.hues = (FILES / 'hues.mul').read_bytes()

    def decode(self, key):
        tile, hue, land = key
        entry = tile if land else tile + 0x4000
        offset, size, _ = struct.unpack_from('<iii', self.index, entry * 12)
        if offset < 0 or size < 10:
            raise ValueError(f'Missing art {key}')
        if land:
            # Land diamonds have no row headers and two 44-pixel middle rows.
            image = Image.new('RGBA', (44, 44))
            pixels = iter(struct.unpack_from('<1012H', self.art, offset))
            for y in range(44):
                margin = max(21 - y, y - 22)
                for x in range(margin, 44 - margin):
                    image.putpixel((x, y), rgb(next(pixels)))
            return image

        width, height = struct.unpack_from('<HH', self.art, offset + 4)
        image = Image.new('RGBA', (width, height))
        pixels = image.load()
        palette = None
        if hue & 0x3FFF:
            block, row = divmod((hue & 0x3FFF) - 1, 8)
            palette = struct.unpack_from('<32H', self.hues, block * 708 + 4 + row * 88)
        start = offset + 8 + height * 2
        for y, row in enumerate(struct.unpack_from(f'<{height}H', self.art, offset + 8)):
            pos = start + 2 * row
            x = 0
            while True:
                skip, count = struct.unpack_from('<HH', self.art, pos)
                pos += 4
                if not skip and not count:
                    break
                x += skip
                for value in struct.unpack_from(f'<{count}H', self.art, pos):
                    red = (value >> 10) & 31
                    if palette and (not hue & 0x8000 or red == (value >> 5) & 31 == value & 31):
                        value = palette[red]
                    pixels[x, y] = rgb(value)
                    x += 1
                pos += count * 2
        return image


def scene(placements):
    # File index 1 has both the surface and the submerged dungeon. Exclude
    # surface water, the all-black 580 void, no-draw tiles and invisible lights.
    left, top, right, bottom = BOUNDS
    terrain = (FILES / 'map1.mul').read_bytes()
    for x in range(left, right + 1):
        for y in range(top, bottom + 1):
            block = (x // 8) * 512 + y // 8
            pos = block * 196 + 4 + (x % 8 + 8 * (y % 8)) * 3
            tile, z = struct.unpack_from('<Hb', terrain, pos)
            if z < -87 and tile != 580:
                yield x, y, z, 0, (tile, 0, True), 0

    for (x, y), items in layout['load_statics']().items():
        if left <= x <= right and top <= y <= bottom:
            for tile, z, hue in items:
                if tile in (0x21A3, 0x1647, 0x17F3):
                    continue
                floor = layout['is_floor']((tile, z, hue))
                wall = layout['is_wall']((tile, z, hue)) or 0x2D <= tile <= 0x30
                flags = STATIC | (WALL if wall else 0)
                yield x, y, z, 1 if floor else 3, (tile, hue, False), flags
    for p in placements:
        tile = int(p['art'], 16)
        yield p['x'], p['y'], p['z'], 2 if p['mode'] == 'overlay' else 4, (tile, p['hue'], False), DECORATION


def sprites(rows):
    art = Art()
    images = {}
    for key in sorted({r[4] for r in rows}):
        tile, hue, land = key
        # The initial frame of the bubble animation is entirely transparent.
        image = art.decode((0x79A9, hue, False) if tile == 0x79A7 and not land else key)
        if not image.getbbox():
            raise ValueError(f'Empty sprite {key}')
        images[key] = image
    return images


def pack(images):
    # Store one copy of each tinted sprite, even for the 30,000 stone pavers.
    width = 2048
    x = y = height = 0
    rects = []
    ids = {}
    for key, image in sorted(images.items(), key=lambda entry: -entry[1].height):
        w, h = image.size
        if x + w > width:
            x, y, height = 0, y + height + 1, 0
        ids[key] = len(rects)
        rects.append((x, y, w, h))
        height = max(height, h)
        x += w + 1
    atlas = Image.new('RGBA', (width, y + height))
    for key, index in ids.items():
        atlas.paste(images[key], rects[index][:2])
    png = BytesIO()
    atlas.save(png, 'PNG')
    return ids, rects, png.getvalue()


def art_details(key):
    tile, hue, land = key
    if land:
        return [tile, hue, 'Terrain']
    # Same 41-byte static records as metadata() in the layout generator.
    offset = 493568 + (tile // 32) * (4 + 32 * 41) + 4 + (tile % 32) * 41 + 21
    name = layout['TILEDATA'][offset:offset+20].split(b'\0')[0].decode('latin-1')
    return [tile, hue, name.split('%')[0].strip() or 'Item']


def project(rows, images, ids):
    # Anchor at bottom centre. Bound the artwork itself, including tall props
    # on the outermost tiles. X+Y orders the isometric diagonals back to front.
    draws = []
    if len(ids) > STATIC:
        raise ValueError('Sprite index exceeds the 13 bits reserved in the map format')
    for x, y, z, _, key, flags in sorted(rows, key=lambda r: (r[0]+r[1], r[0], r[2], r[3])):
        w, h = images[key].size
        u = (x - y) * 22 - w // 2
        v = (x + y) * 22 + 44 - 4 * (z - FLOOR) - h
        draws.append((u, v, w, h, ids[key] | flags, z))
    left = min(d[0] for d in draws)
    top = min(d[1] for d in draws)
    width = max(x + w for x, _, w, _, _, _ in draws) - left
    height = max(y + h for _, y, _, h, _, _ in draws) - top
    data = b''.join(struct.pack('<HHHb', x-left, y-top, index, z) for x, y, _, _, index, z in draws)
    return [left, top, width, height], data


def room_labels(placements):
    groups = defaultdict(list)
    for p in placements:
        groups[p['group']].append((p['x'], p['y']))
    for key, tiles in groups.items():
        xs, ys = zip(*tiles)
        name = key.split('_v2_')[-1].replace('_', ' ').title()
        yield [min(xs), min(ys), max(xs), max(ys), name]


def main():
    placements = json.loads((WORLD / 'Data/Atlantis/Decorations.json').read_text())['placements']
    rows = list(scene(placements))
    images = sprites(rows)
    ids, rects, png = pack(images)
    bounds, data = project(rows, images, ids)
    config = dict(bounds=bounds, rooms=list(room_labels(placements)), sprites=rects,
                  art=[art_details(key) for key in ids], floor=FLOOR, region=BOUNDS,
                  flags=dict(original=STATIC, decorations=DECORATION, wall=WALL),
                  draws=base64.b64encode(data).decode(), atlas=base64.b64encode(png).decode())
    template = (TOOLS / 'atlantis-map.html').read_text(encoding='utf-8')
    payload = json.dumps(config, separators=(',', ':')).replace('<', r'\u003c')
    notes = (TOOLS / 'atlantis-notes.js').read_text(encoding='utf-8')
    OUTPUT.write_text(template.replace('/*NOTES*/', notes).replace('/*SCENE*/', payload), encoding='utf-8')
    print(f'{OUTPUT.name}: {bounds[2]} × {bounds[3]}, {len(rows)} draws, '
          f'{len(placements)} decorations, {len(rects)} sprites, {OUTPUT.stat().st_size:,} bytes')


if __name__ == '__main__':
    main()
