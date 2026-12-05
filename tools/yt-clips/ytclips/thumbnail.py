"""Thumbnail: izbor dobrog kadra iz snimka + naslov preko slike (Pillow + ffmpeg)."""
from __future__ import annotations

import subprocess
import tempfile
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageStat

FONT_CANDIDATES = [
    "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
    "/usr/share/fonts/dejavu/DejaVuSans-Bold.ttf",
    "/Library/Fonts/Arial Bold.ttf",
    "C:/Windows/Fonts/arialbd.ttf",
]
MAX_BYTES = 2_000_000  # YouTube ograničenje za thumbnail


def _font(size: int) -> ImageFont.FreeTypeFont | ImageFont.ImageFont:
    for path in FONT_CANDIDATES:
        if Path(path).exists():
            return ImageFont.truetype(path, size)
    return ImageFont.load_default(size)  # bez dijakritika na nekim sistemima


def extract_frame(video: Path, at: float, out: Path) -> Path:
    subprocess.run(["ffmpeg", "-y", "-hide_banner", "-loglevel", "error", "-ss", f"{max(at, 0):.3f}", "-i", str(video),
                    "-frames:v", "1", "-q:v", "2", str(out)], check=True)
    return out


def frame_score(path: Path) -> float:
    """Veći je bolji: dovoljno svjetla i dovoljno detalja (kontrast). Crni i prazni kadrovi dobijaju ~0."""
    img = Image.open(path).convert("L").resize((160, 90))
    stat = ImageStat.Stat(img)
    mean, std = stat.mean[0], stat.stddev[0]
    if mean < 25 or mean > 235:
        return 0.0
    return std * (1 - abs(mean - 128) / 160)


def pick_frame(video: Path, start: float, end: float, work: Path, samples: int = 7) -> Path:
    """Uzorkuje kadrove u [start, end] (bez prvih i poslednjih 10%) i vraća najbolji."""
    work.mkdir(parents=True, exist_ok=True)
    span = end - start
    best, best_score = None, -1.0
    for i in range(samples):
        t = start + span * (0.1 + 0.8 * i / max(samples - 1, 1))
        frame = extract_frame(video, t, work / f"frame_{i}.jpg")
        score = frame_score(frame)
        if score > best_score:
            best, best_score = frame, score
    assert best is not None
    return best


def wrap_text(draw: ImageDraw.ImageDraw, text: str, font, max_width: int) -> list[str]:
    lines: list[str] = []
    for word in text.split():
        trial = f"{lines[-1]} {word}" if lines else word
        if lines and draw.textlength(trial, font=font) > max_width:
            lines.append(word)
        elif lines:
            lines[-1] = trial
        else:
            lines.append(word)
    return lines


def fit_text(draw: ImageDraw.ImageDraw, text: str, box_w: int, box_h: int, max_lines: int = 3):
    """Najveći font pri kome se tekst uklapa u kutiju sa najviše `max_lines` redova."""
    for size in range(box_h // 2, 15, -4):
        font = _font(size)
        lines = wrap_text(draw, text, font, box_w)
        if len(lines) <= max_lines and len(lines) * size * 1.15 <= box_h:
            return font, lines, size
    font = _font(16)
    return font, wrap_text(draw, text, font, box_w), 16


def cover(img: Image.Image, size: tuple[int, int], focus_x: float = 0.5) -> Image.Image:
    """Popunjava cijelu površinu (kao CSS cover); `focus_x` bira dio slike koji ostaje."""
    w, h = size
    scale = max(w / img.width, h / img.height)
    img = img.resize((round(img.width * scale), round(img.height * scale)), Image.LANCZOS)
    left = round((img.width - w) * min(max(focus_x, 0), 1))
    top = (img.height - h) // 2
    return img.crop((left, top, left + w, top + h))


def compose(frame: Path, title: str, out: Path, size: tuple[int, int] = (1280, 720), focus_x: float = 0.5) -> Path:
    img = cover(Image.open(frame).convert("RGB"), size, focus_x)
    w, h = size
    # tamni prelaz pri dnu radi čitljivosti naslova
    shade = Image.new("L", (1, h))
    for y in range(h):
        shade.putpixel((0, y), int(215 * max(0.0, (y - h * 0.35) / (h * 0.65)) ** 1.3))
    img = Image.composite(Image.new("RGB", size, (0, 0, 0)), img, shade.resize(size))
    draw = ImageDraw.Draw(img)
    pad = round(w * 0.06)
    font, lines, fsize = fit_text(draw, title.upper(), w - 2 * pad, round(h * 0.42))
    y = h - pad - round(len(lines) * fsize * 1.15)
    for line in lines:
        draw.text((pad, y), line, font=font, fill=(255, 255, 255), stroke_width=max(3, fsize // 12), stroke_fill=(0, 0, 0))
        y += round(fsize * 1.15)
    out.parent.mkdir(parents=True, exist_ok=True)
    for quality in (92, 85, 75, 60):
        img.save(out, "JPEG", quality=quality, optimize=True)
        if out.stat().st_size <= MAX_BYTES:
            break
    return out


def make_thumbnail(video: Path, title: str, out: Path, start: float, end: float, at: float | None = None,
                   size: tuple[int, int] = (1280, 720), focus_x: float = 0.5) -> Path:
    with tempfile.TemporaryDirectory() as tmp:
        frame = extract_frame(video, at, Path(tmp) / "frame.jpg") if at is not None else pick_frame(video, start, end, Path(tmp))
        return compose(frame, title, out, size, focus_x)
