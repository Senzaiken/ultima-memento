"""Build the four collection-log client MULs from the peculiar-plant release assets."""
import argparse
from pathlib import Path
import xml.etree.ElementTree as ET
import shutil
import struct
from tempfile import TemporaryDirectory

ENTRY = struct.Struct("<iii")
WORD = struct.Struct("<H")
PAIR = struct.Struct("<HH")


def read_entry(index, data, slot):
    offset, size, extra = ENTRY.unpack_from(index, slot * ENTRY.size)
    if offset < 0 or size <= 0:
        raise ValueError(f"Missing source slot {slot:#x}")
    data.seek(offset)
    raw = bytearray(data.read(size))
    if len(raw) != size:
        raise ValueError(f"Truncated source slot {slot:#x}")
    return raw, extra


def gray(color):
    if not color:
        return 0
    red, green, blue = color >> 10 & 31, color >> 5 & 31, color & 31
    level = max(1, (2126 * red + 7152 * green + 722 * blue + 5000) // 10000)
    return (color & 0x8000) | (level * 0x421)


def gray_frame(raw, dimensions):
    width, height = dimensions >> 16, dimensions & 65535
    for offset in set(struct.unpack_from(f"<{height}I", raw)):
        pos = offset * 4
        remaining = width
        while remaining > 0:
            color, count = PAIR.unpack_from(raw, pos)
            if not 0 < count <= remaining:
                raise ValueError("Invalid gump run")
            WORD.pack_into(raw, pos, gray(color))
            pos += 4
            remaining -= count


def gray_static(raw, unused):
    width, height = PAIR.unpack_from(raw, 4)
    pixels = {}
    start = 8 + 2 * height
    for offset in set(struct.unpack_from(f"<{height}H", raw, 8)):
        pos = start + 2 * offset
        x = 0
        while True:
            skip, count = PAIR.unpack_from(raw, pos)
            pos += 4
            if not (skip or count):
                break
            x += skip + count
            if x > width:
                raise ValueError("Invalid static run")
            for _ in range(count):
                color = WORD.unpack_from(raw, pos)[0]
                red, green, blue = color >> 10 & 31, color >> 5 & 31, color & 31
                pixels[pos] = 2126 * red + 7152 * green + 722 * blue
                pos += 2

    # Keep small, low-contrast sprites legible after the single black overlay.
    levels = sorted(pixels.values())
    low, high = levels[len(levels) // 50], levels[-1 - len(levels) // 50]
    for pos, value in pixels.items():
        t = max(0, min(1, (value - low) / (high - low))) if high > low else 0.65
        WORD.pack_into(raw, pos, round(12 + 19 * t ** 0.75) * 0x421)


def build_pair(source, output, idx_name, data_name, slots, convert):
    index = bytearray((source / idx_name).read_bytes())
    shutil.copyfile(source / data_name, output / data_name)
    with (source / data_name).open("rb") as original, (output / data_name).open("ab") as patched:
        for src, dst in slots:
            raw, extra = read_entry(index, original, src)
            convert(raw, extra)
            offset, size, _ = ENTRY.unpack_from(index, dst * ENTRY.size)
            if offset >= 0 and size > 0:
                old, old_extra = read_entry(index, original, dst)
                if old != raw or old_extra != extra:
                    raise ValueError(f"Occupied {idx_name} slot {dst:#x}")
                continue
            ENTRY.pack_into(index, dst * ENTRY.size, patched.tell(), len(raw), extra)
            patched.write(raw)
    (output / idx_name).write_bytes(index)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path, help="Client Data Files with plant art at 0x9930–0x993B")
    parser.add_argument("output", type=Path, help="New output directory")
    args = parser.parse_args()
    source, output = args.source.resolve(), args.output.resolve()
    if output.exists():
        parser.error("Choose a new output directory")
    manifest = Path(__file__).resolve().parents[2] / "Data/System/CFG/CollectionLogArtwork.xml"
    artwork = ET.parse(manifest).getroot()
    frame = artwork.find("frame")
    frame_src, frame_dst = (int(frame.attrib[key], 16) for key in ("original", "missing"))
    statics = [(int(row.attrib["original"], 16), int(row.attrib["missing"], 16)) for row in artwork.findall("static")]
    for column in zip(*statics):
        if len(set(column)) != len(column):
            parser.error("Duplicate static ID in collection artwork manifest")
    art_index = (source / "artidx.mul").read_bytes()
    with (source / "art.mul").open("rb") as art:
        for plant in range(0x9930, 0x993C):
            read_entry(art_index, art, 0x4000 + plant)
    with TemporaryDirectory(dir=output.parent) as tmp:
        stage = Path(tmp) / "files"
        stage.mkdir()
        build_pair(source, stage, "Gumpidx.mul", "Gumpart.mul",
                   [(frame_src + i, frame_dst + i) for i in range(9)], gray_frame)
        build_pair(source, stage, "artidx.mul", "art.mul",
                   [(0x4000 + src, 0x4000 + dst) for src, dst in statics], gray_static)
        stage.rename(output)


if __name__ == "__main__":
    main()
