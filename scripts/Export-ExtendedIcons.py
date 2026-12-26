"""Export the Extended mark from the unlettered Hu Tao artwork using Pillow."""

from argparse import ArgumentParser
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

CLIENT = Path(__file__).resolve().parents[1]
ART = CLIENT / "res" / "HutaoLogo3"
ASSETS = CLIENT / "src" / "Snap.Hutao.Remastered" / "Snap.Hutao.Remastered" / "Assets"
INK = "#5A1722"
RUBY = "#A82136"
GOLD = "#FFD69D"
CREAM = "#FFF8E9"
ICON_SIZES = (16, 20, 24, 32, 40, 48, 64, 96, 128, 256)


def wordmark(font_path: Path) -> Image.Image:
    image = Image.open(ART / "1.png").convert("RGBA")
    draw = ImageDraw.Draw(image)
    # The folded ends sit behind the enamel plate, below the face and hands.
    for side in (1, -1):
        def mirrored(points):
            return [(738 + side * x, y) for x, y in points]

        draw.polygon(mirrored([(361, 1288), (583, 1251), (540, 1325),
                               (596, 1398), (356, 1398)]), fill=INK)
        draw.polygon(mirrored([(380, 1294), (565, 1265), (528, 1325),
                               (575, 1388), (380, 1388)]), fill=RUBY)
        draw.polygon(mirrored([(365, 1396), (434, 1396), (365, 1450)]), fill=INK)

    def plate(inset: int, color: str):
        left, top, right, bottom = 294 + inset, 1272 + inset, 1182 - inset, 1450 - inset
        cut = 74 - inset // 2
        draw.polygon([(left, 1361), (left + cut, top), (right - cut, top),
                      (right, 1361), (right - cut, bottom), (left + cut, bottom)], fill=color)

    plate(0, CREAM)
    plate(8, INK)
    plate(16, GOLD)
    plate(22, INK)
    for x in (374, 1102):
        draw.polygon([(x, 1340), (x + 7, 1354), (x + 19, 1361), (x + 7, 1368),
                      (x, 1382), (x - 7, 1368), (x - 19, 1361), (x - 7, 1354)], fill=GOLD)

    font = ImageFont.truetype(str(font_path), 104)
    label = "EXTENDED"
    spacing = 10
    width = sum(font.getlength(letter) for letter in label) + spacing * (len(label) - 1)
    x = (image.width - width) / 2
    for letter in label:
        draw.text((round(x), 1398), letter, anchor="ls", font=font, fill=CREAM)
        x += font.getlength(letter) + spacing
    return image


def compact_mark() -> Image.Image:
    image = Image.open(ART / "No-padding.png").convert("RGBA")
    draw = ImageDraw.Draw(image)
    for radius, fill in ((313, CREAM), (274, INK)):
        draw.ellipse((1158 - radius, 1158 - radius, 1158 + radius, 1158 + radius), fill=fill)
    for width, height in ((326, 94), (94, 326)):
        draw.rounded_rectangle((1158 - width // 2, 1158 - height // 2,
                                1158 + width // 2, 1158 + height // 2), radius=22, fill=GOLD)
    return image


def export(font_path: Path):
    full = wordmark(font_path)
    compact = compact_mark()
    full.save(ASSETS / "InAppLogo.png")
    frames = [compact.resize((size, size), Image.Resampling.LANCZOS) for size in ICON_SIZES]
    frames[-1].save(ASSETS / "Logo.ico", sizes=[frame.size for frame in frames], append_images=frames[:-1])
    for path in ASSETS.glob("*.png"):
        if path.name == "InAppLogo.png":
            continue
        with Image.open(path) as template:
            width, height = template.size
        # Keep the original Windows scale/target-size contracts and transparent wide-tile gutters.
        artwork = full if height >= 150 else compact
        tile = Image.new("RGBA", (width, height))
        tile.paste(artwork.resize((height, height), Image.Resampling.LANCZOS), ((width - height) // 2, 0))
        tile.save(path)


if __name__ == "__main__":
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("--font", type=Path, default=Path("C:/Windows/Fonts/segoeuib.ttf"))
    export(parser.parse_args().font)
