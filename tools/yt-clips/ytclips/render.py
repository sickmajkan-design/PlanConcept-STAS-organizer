"""Rezanje klipova: vertikalni 9:16 format sa utisnutim titlovima (ffmpeg)."""
from __future__ import annotations

import subprocess
from pathlib import Path

from .highlights import Highlight
from .transcript import Segment, to_srt

SUBTITLE_STYLE = (
    "FontName=DejaVu Sans,FontSize=14,Bold=1,PrimaryColour=&H00FFFFFF,OutlineColour=&H00000000,"
    "BorderStyle=1,Outline=3,Shadow=0,Alignment=2,MarginV=140"
)


def clip_segments(segments: list[Segment], h: Highlight) -> list[Segment]:
    out = []
    for s in segments:
        if s.end > h.start and s.start < h.end:
            out.append(Segment(max(s.start, h.start), min(s.end, h.end), s.text))
    return out


def build_ffmpeg_command(source: Path, output: Path, h: Highlight, srt_name: str | None) -> list[str]:
    """Izvor se reže tačno (-ss poslije -i), centar kadra se kropuje na 9:16 i skalira na 1080x1920."""
    vf = "crop='min(iw,ih*9/16)':'min(ih,iw*16/9)',scale=1080:1920,setsar=1"
    if srt_name:
        vf += f",subtitles={srt_name}:force_style='{SUBTITLE_STYLE}'"
    return [
        "ffmpeg", "-y", "-hide_banner", "-loglevel", "error",
        "-i", str(source), "-ss", f"{h.start:.3f}", "-t", f"{h.duration:.3f}",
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
