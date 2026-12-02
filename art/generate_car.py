"""Draw the native 32px car sprites and a nearest-neighbor contact sheet."""

from pathlib import Path

from PIL import Image, ImageDraw, ImageFont, ImageOps


TILE = 32
PALETTE = {
    "outline": "#36232c",
    "tire": "#302d36",
    "tread": "#4b4650",
    "hub": "#9aa3a7",
    "steel_dark": "#53505d",
    "steel": "#8c9096",
    "steel_light": "#bbc0b5",
    "red_dark": "#852a3a",
    "red_shade": "#a93643",
    "red": "#c8484c",
    "red_light": "#e46355",
    "sun": "#f78465",
    "glass_dark": "#233943",
    "glass": "#31545d",
    "glass_light": "#477079",
    "glass_shine": "#78a29b",
    "cream": "#ffe3a2",
    "lamp": "#dc9e6f",
    "tail": "#ffab75",
}


class Tile:
    def __init__(self):
        self.image = Image.new("RGBA", (TILE, TILE))
        self.draw = ImageDraw.Draw(self.image)

    def polygon(self, color, *points):
        self.draw.polygon(points, fill=PALETTE[color])

    def rect(self, color, x0, y0, x1, y1):
        self.draw.rectangle((x0, y0, x1, y1), fill=PALETTE[color])

    def line(self, color, *points):
        self.draw.line(points, fill=PALETTE[color])


def side_wheel(tile, x, y, phase):
    tile.polygon("outline", (x-2, y-4), (x+2, y-4), (x+4, y-2),
                 (x+4, y+2), (x+2, y+4), (x-2, y+4), (x-4, y+2), (x-4, y-2))
    tile.polygon("tire", (x-2, y-3), (x+2, y-3), (x+3, y-2), (x+3, y+2),
                 (x+2, y+3), (x-2, y+3), (x-3, y+2), (x-3, y-2))
    tile.line("tread", (x-2, y-2), (x-1, y-3), (x+1, y-3))
    tile.rect("steel_dark", x-2, y-1, x+2, y+1)
    tile.rect("steel_dark", x-1, y-2, x+1, y+2)
    tile.rect("hub", x, y, x, y)
    # Keep the center anchored and rotate the lighter hub and tread pixels.
    if phase == 0:
        tile.line("steel", (x-1, y), (x-1, y-1), (x, y-1))
        tile.rect("tread", x+1, y+3, x+1, y+3)
    elif phase == 1:
        tile.line("steel", (x-1, y+1), (x, y+1), (x+1, y))
        tile.rect("tread", x-2, y+3, x-2, y+3)
    else:
        tile.line("steel", (x, y-1), (x+1, y-1), (x+1, y+1))
        tile.rect("tread", x+2, y+2, x+2, y+2)


def end_tires(tile, upper_y, lower_y, phase):
    for x in (4, 23):
        tile.polygon("outline", (x, upper_y+2), (x+2, upper_y), (x+4, upper_y),
                     (x+4, lower_y-1), (x+3, lower_y), (x+1, lower_y), (x, lower_y-1))
        tile.rect("tire", x+1, upper_y+3, x+3, lower_y-1)
        tile.rect("tread", x+1, lower_y-1, x+2, lower_y-1)
        tread_x = x + (1, 2, 3)[phase]
        tile.rect("tread", tread_x, lower_y, tread_x, lower_y)


def right(phase):
    tile = Tile()
    tile.polygon("outline", (2, 13), (4, 11), (6, 7), (9, 4), (18, 4), (21, 6),
                 (24, 12), (28, 14), (29, 16), (29, 24), (27, 26), (4, 26), (2, 24))
    tile.polygon("red_shade", (3, 14), (5, 12), (7, 8), (9, 5), (18, 5), (20, 7),
                 (23, 13), (28, 15), (28, 23), (26, 25), (4, 25), (3, 23))
    tile.polygon("red_light", (5, 12), (8, 6), (10, 5), (18, 5), (20, 6),
                 (21, 8), (20, 9), (8, 10))
    tile.line("sun", (9, 6), (17, 6), (19, 7))
    tile.polygon("glass_dark", (7, 12), (9, 8), (19, 8), (21, 10), (23, 14), (6, 14))
    tile.polygon("glass", (8, 12), (10, 9), (13, 9), (13, 13), (7, 13))
    tile.polygon("glass", (15, 9), (19, 9), (21, 12), (21, 13), (15, 13))
    tile.line("glass_light", (9, 12), (11, 10), (12, 10))
    tile.line("glass_shine", (16, 10), (18, 10), (19, 11))
    tile.line("red_shade", (14, 9), (14, 13))
    tile.polygon("red", (4, 14), (22, 14), (25, 14), (28, 16), (28, 21), (4, 21))
    tile.line("sun", (5, 15), (20, 15))
    tile.line("red_light", (22, 15), (25, 15), (26, 16))
    tile.line("red_dark", (14, 15), (14, 22), (18, 22), (20, 19), (22, 18))
    tile.line("red_dark", (11, 17), (12, 17))
    tile.line("cream", (15, 16), (16, 16))
    tile.line("red_light", (7, 21), (12, 21))
    tile.rect("tail", 3, 16, 4, 17)
    tile.rect("lamp", 26, 17, 28, 18)
    tile.rect("cream", 26, 17, 27, 17)
    tile.rect("steel_dark", 2, 22, 5, 24)
    tile.rect("steel", 2, 22, 4, 22)
    tile.rect("steel_dark", 26, 22, 29, 24)
    tile.rect("steel_light", 27, 22, 29, 22)
    tile.rect("steel_dark", 11, 24, 20, 25)
    for x in (8, 23):
        side_wheel(tile, x, 25, phase)
    return tile.image


def down(phase):
    tile = Tile()
    end_tires(tile, 19, 29, phase)
    tile.polygon("outline", (8, 5), (11, 3), (20, 3), (23, 5), (25, 9), (26, 14),
                 (29, 19), (29, 24), (27, 27), (4, 27), (2, 24), (2, 19), (5, 14), (6, 9))
    tile.polygon("red_shade", (9, 5), (11, 4), (20, 4), (22, 5), (24, 9), (25, 15),
                 (28, 19), (28, 24), (26, 26), (5, 26), (3, 24), (3, 19), (6, 15), (7, 9))
    tile.polygon("red_light", (8, 8), (9, 6), (12, 4), (19, 4), (22, 6), (23, 8))
    tile.line("sun", (10, 6), (12, 5), (19, 5), (21, 6))
    tile.polygon("glass_dark", (9, 8), (22, 8), (24, 11), (25, 15), (6, 15), (7, 11))
    tile.polygon("glass", (10, 9), (21, 9), (23, 11), (24, 14), (7, 14), (8, 11))
    tile.line("glass_light", (9, 12), (11, 10), (15, 10))
    tile.line("glass_shine", (10, 12), (12, 10), (14, 10))
    tile.line("glass_dark", (8, 14), (12, 14), (14, 13))
    tile.line("glass_dark", (17, 14), (21, 14), (22, 13))
    tile.polygon("red_light", (6, 16), (25, 16), (27, 19), (4, 19))
    tile.line("sun", (8, 17), (23, 17))
    tile.rect("red_dark", 5, 20, 26, 24)
    tile.rect("glass_dark", 11, 21, 20, 23)
    tile.line("steel_dark", (12, 21), (19, 21))
    for x in (5, 22):
        tile.rect("lamp", x, 20, x+4, 22)
        tile.rect("cream", x, 20, x+3, 21)
    tile.polygon("steel_dark", (3, 23), (6, 24), (25, 24), (28, 23), (28, 24),
                 (26, 26), (5, 26), (3, 24))
    tile.line("steel", (5, 24), (6, 25), (25, 25), (26, 24))
    tile.rect("steel_light", 14, 24, 17, 25)
    return tile.image


def up(phase):
    tile = Tile()
    end_tires(tile, 19, 29, phase)
    tile.polygon("outline", (7, 7), (10, 5), (21, 5), (24, 7), (27, 13), (28, 17),
                 (28, 25), (26, 28), (5, 28), (3, 25), (3, 17), (4, 13))
    tile.polygon("red_shade", (8, 7), (10, 6), (21, 6), (23, 7), (26, 13), (27, 17),
                 (27, 25), (25, 27), (6, 27), (4, 25), (4, 17), (5, 13))
    tile.polygon("red", (8, 7), (23, 7), (25, 11), (23, 16), (8, 16), (6, 11))
    tile.polygon("red_light", (9, 8), (22, 8), (24, 11), (23, 14), (8, 14), (7, 11))
    tile.line("sun", (9, 10), (11, 9), (20, 9), (22, 10))
    tile.line("red_dark", (8, 14), (23, 14))
    tile.polygon("glass_dark", (8, 15), (23, 15), (25, 17), (25, 20), (6, 20), (6, 17))
    tile.polygon("glass", (9, 16), (22, 16), (24, 18), (24, 19), (7, 19), (7, 18))
    tile.line("glass_light", (8, 18), (10, 16), (14, 16))
    tile.line("glass_shine", (10, 17), (13, 17))
    tile.rect("red", 5, 21, 26, 24)
    tile.rect("red_dark", 10, 21, 21, 24)
    tile.rect("red_shade", 11, 21, 20, 24)
    tile.rect("steel_dark", 13, 22, 18, 24)
    tile.rect("cream", 14, 22, 17, 23)
    for x in (5, 22):
        tile.rect("tail", x, 21, x+4, 23)
        tile.rect("lamp", x, 23, x+4, 23)
    tile.polygon("steel_dark", (4, 24), (7, 25), (24, 25), (27, 24), (27, 25),
                 (25, 27), (6, 27), (4, 25))
    tile.line("steel", (5, 25), (7, 26), (24, 26), (26, 25))
    return tile.image


def make_atlas():
    atlas = Image.new("RGBA", (TILE * 4, TILE * 3))
    for phase in range(3):
        right_frame = right(phase)
        frames = (down(phase), right_frame, up(phase), ImageOps.mirror(right_frame))
        for column, frame in enumerate(frames):
            atlas.paste(frame, (column * TILE, phase * TILE))
    return atlas


def make_preview(atlas):
    scale = 5
    frame_size = TILE * scale
    padding, gutter = 18, 8
    row_label_width, heading_height = 88, 40
    grid_x, grid_y = padding + row_label_width, padding + heading_height
    preview = Image.new("RGB", (grid_x + 4*frame_size + 3*gutter + padding,
                                grid_y + 3*frame_size + 2*gutter + padding), "#222228")
    draw = ImageDraw.Draw(preview)
    font = ImageFont.load_default(size=15)
    for column, caption in enumerate(("Down", "Right", "Up", "Left")):
        x = grid_x + column * (frame_size + gutter)
        draw.text((x + frame_size//2, grid_y - 13), caption, font=font, fill="#f6e7cf", anchor="ms")
    for phase, caption in enumerate(("Parked", "Rolling A", "Rolling B")):
        y = grid_y + phase * (frame_size + gutter)
        draw.text((padding, y + frame_size//2), caption, font=font, fill="#f6e7cf", anchor="lm")
        for column in range(4):
            x = grid_x + column * (frame_size + gutter)
            frame = atlas.crop((column*TILE, phase*TILE, (column+1)*TILE, (phase+1)*TILE))
            frame = frame.resize((frame_size, frame_size), Image.Resampling.NEAREST)
            draw.rectangle((x, y, x+frame_size-1, y+frame_size-1), fill="#7c8c59")
            preview.paste(frame, (x, y), frame)
    return preview


if __name__ == "__main__":
    art_dir = Path(__file__).resolve().parent
    assets_dir = art_dir.parent / "assets"
    assets_dir.mkdir(exist_ok=True)
    atlas = make_atlas()
    atlas.save(assets_dir / "car.png")
    make_preview(atlas).save(art_dir / "car-preview.png")
