"""Rezanje klipova: vertikalni 9:16 format sa utisnutim titlovima (ffmpeg)."""
from __future__ import annotations

import subprocess
from pathlib import Path

from .highlights import Highlight
from .transcript import Segment, to_srt

# libass za SRT računa na platnu 384x288, pa se vrijednosti množe sa 1920/288 ≈ 6,67 pri izlazu 1080x1920:
# FontSize 9 ≈ 60 px, MarginV 60 ≈ 400 px od dna (iznad dijela koji Shorts prekriva interfejsom), Outline 1 ≈ 7 px.
SUBTITLE_STYLE = (
    "FontName=DejaVu Sans,FontSize=9,Bold=1,PrimaryColour=&H00FFFFFF,OutlineColour=&H00000000,"
    "BorderStyle=1,Outline=1,Shadow=0,Alignment=2,MarginV=60,MarginL=10,MarginR=10"
)


def clip_segments(segments: list[Segment], h: Highlight) -> list[Segment]:
    out = []
    for s in segments:
        if s.end > h.start and s.start < h.end:
            out.append(Segment(max(s.start, h.start), min(s.end, h.end), s.text))
    return out


def crop_filter(h: Highlight) -> str:
    """Kropuje na 9:16. `crop_x` pomjera kadar lijevo-desno; sa `crop_x_end` kadar klizi tokom klipa."""
    if h.crop_x_end is None or h.crop_x_end == h.crop_x or h.duration <= 0:
        x = f"(iw-ow)*{h.crop_x:.4f}"
    else:
        x = f"(iw-ow)*({h.crop_x:.4f}+({h.crop_x_end - h.crop_x:.4f})*min(t/{h.duration:.3f},1))"
    return f"crop=w='min(iw,ih*9/16)':h='min(ih,iw*16/9)':x='{x}':y='(ih-oh)/2'"


def build_ffmpeg_command(source: Path, output: Path, h: Highlight, srt_name: str | None) -> list[str]:
    """Izvor se reže tačno (-ss ispred -i, vrijeme klipa počinje od nule, pa klizanje kadra i titlovi ostaju poravnati), kadar se kropuje na 9:16 i skalira na 1080x1920."""
    vf = f"{crop_filter(h)},scale=1080:1920,setsar=1"
    if srt_name:
        vf += f",subtitles={srt_name}:force_style='{SUBTITLE_STYLE}'"
    return [
        "ffmpeg", "-y", "-hide_banner", "-loglevel", "error",
        "-ss", f"{h.start:.3f}", "-i", str(source), "-t", f"{h.duration:.3f}",
        "-vf", vf, "-c:v", "libx264", "-preset", "medium", "-crf", "20", "-pix_fmt", "yuv420p",
        "-c:a", "aac", "-b:a", "160k", "-movflags", "+faststart", str(output),
    ]


def render_clip(source: Path, out_dir: Path, index: int, h: Highlight, segments: list[Segment], captions: bool = True) -> Path:
    out_dir.mkdir(parents=True, exist_ok=True)
    output = out_dir / f"clip_{index:02}.mp4"
    srt_name = None
    if captions:
        srt_name = f"clip_{index:02}.srt"
        (out_dir / srt_name).write_text(to_srt(clip_segments(segments, h), offset=h.start), encoding="utf-8")
    # cwd = out_dir da putanja titlova u filteru bude običan naziv (bez escape-ovanja)
    cmd = build_ffmpeg_command(source.resolve(), Path(output.name), h, srt_name)
    subprocess.run(cmd, cwd=out_dir, check=True)
    return output


def render_clip_thumbnail(source: Path, out_dir: Path, index: int, h: Highlight, title: str) -> Path:
    """Vertikalni thumbnail 1080x1920 (isti kadar kao klip); naslov je na jeziku govora."""
    from .thumbnail import make_thumbnail

    focus = (h.crop_x + (h.crop_x_end if h.crop_x_end is not None else h.crop_x)) / 2
    return make_thumbnail(source, title, out_dir / f"clip_{index:02}.jpg", h.start, h.end, h.thumb_time,
                          size=(1080, 1920), focus_x=focus)
