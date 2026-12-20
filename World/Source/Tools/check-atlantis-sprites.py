"""Review lower-castle decoration silhouettes against Memento's MUL artwork."""
from functools import lru_cache
import json
from pathlib import Path
import runpy

viewer = runpy.run_path(str(Path(__file__).with_name('build-atlantis-map.py')))
layout = viewer['layout']
FLOOR = viewer['FLOOR']
art = viewer['Art']()


@lru_cache(None)
def profile(tile):
    """First and last opaque pixels by column, relative to the bottom centre."""
    image = art.decode((tile, 0, False)).getchannel('A')
    w, h = image.size
    result = {}
    for x in range(w):
        box = image.crop((x, 0, x + 1, h)).getbbox()
        if box:
            result[x - w // 2] = (box[1] - h, box[3] - h)
    return result


def wall_rise(walls, x, y, z, tile, west):
    """Compare against the nearest backing wall, including stepped upper courses."""
    def at(depth, along):
        point = (x - depth, y + along) if west else (x + along, y - depth)
        return walls.get(point, ())

    for depth in range(1, 4):
        if not at(depth, 0):
            continue
        edge = {}
        # A step along the wall shifts the image by 22 pixels in each axis.
        # Only the tiles whose projections touch this sprite can contribute.
        shape = profile(tile)
        sign = -1 if west else 1
        radius = max(map(abs, shape)) // 22 + 1
        for offset in range(-radius, radius + 1):
            along = offset - depth
            for wall, wall_z in at(depth, along):
                dy = 22 * (along - depth) - 4 * (wall_z - z)
                for u, (top, _) in profile(wall).items():
                    column = u + sign * 22 * offset
                    edge[column] = min(edge.get(column, 0), top + dy)
        return max((edge[u] - top for u, (top, _) in shape.items()
                    if u in edge and edge[u] < 0), default=0)
    return 0


def supported(tile, base, elevation):
    # Compare the lowest six pixels of the object's foot with the projected
    # support. A flared rim or a weapon above the foot can legitimately be wide.
    shape = profile(tile)
    support = profile(base)
    lowest = max(b for _, b in shape.values())
    foot = [(u, b - elevation * 4) for u, (_, b) in shape.items() if b > lowest - 6]
    contact = sum(u in support and support[u][0] - 2 <= b <= support[u][1] for u, b in foot)
    return contact >= 0.7 * len(foot)


def main():
    data = json.loads((viewer['WORLD'] / 'Data/Atlantis/Decorations.json').read_text())
    walls = {}
    for point, items in layout['load_statics']().items():
        for item in items:
            if layout['is_wall'](item) and item[1] >= FLOOR:
                walls.setdefault(point, []).append(item[:2])
    bases = {}
    for p in data['placements']:
        if p['mode'] in ('north', 'west', 'floor'):
            tile = int(p['art'], 16)
            bases[p['x'], p['y'], p['z'] + layout['height'](tile)] = tile, p['z']
    warnings = []
    for p in data['placements']:
        if p['mode'] == 'overlay':
            continue
        x, y, z, tile = p['x'], p['y'], p['z'], int(p['art'], 16)
        label = f"{p['group']} {p['art']} at {x},{y}"
        rise = max(wall_rise(walls, x, y, z, tile, west) for west in (True, False))
        if rise > 2:
            warnings.append(f'{label} extends {rise} px above the wall')
        if p['mode'] == 'surface':
            if (x, y, z) not in bases:
                warnings.append(f'{label} has no support at this height')
                continue
            base, bottom = bases[x, y, z]
            # The central sphere intentionally hovers over its pedestal.
            if (tile, base, x, y) == (0x37E5, 0x32F2, 4378, 2610):
                continue
            if not supported(tile, base, z - bottom):
                warnings.append(f'{label} has little contact with its support')
            # A tile extends 22 pixels either side of its centre. Allow eight
            # extra pixels for the tips of spears, wings and crystal facets.
            if max(map(abs, profile(tile))) > 30:
                warnings.append(f'{label} extends too far sideways')
            if max(abs(u) + b for u, (_, b) in profile(tile).items()) > 6:
                warnings.append(f'{label} extends beyond the front edge of its tile')
    if warnings:
        raise SystemExit('\n'.join(warnings))
    print('No wall-top or raised-item warnings.')


if __name__ == '__main__':
    main()
