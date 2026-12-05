"""Transkript: učitavanje (SRT, VTT, JSON) i opcioni prepis govora pomoću faster-whisper."""
from __future__ import annotations

import json
import re
from dataclasses import dataclass
from pathlib import Path


@dataclass(frozen=True)
class Segment:
    start: float  # sekunde
    end: float
    text: str


_TIME = re.compile(r"(?:(\d+):)?(\d+):(\d+)[.,](\d+)")


def _parse_time(value: str) -> float:
    m = _TIME.fullmatch(value.strip())
    if not m:
        raise ValueError(f"Neispravno vrijeme: {value!r}")
    h, mi, s, frac = m.groups()
    return int(h or 0) * 3600 + int(mi) * 60 + int(s) + int(frac) / 10 ** len(frac)


def format_srt_time(seconds: float) -> str:
    ms = round(max(seconds, 0) * 1000)
    h, ms = divmod(ms, 3_600_000)
    m, ms = divmod(ms, 60_000)
    s, ms = divmod(ms, 1000)
    return f"{h:02}:{m:02}:{s:02},{ms:03}"


def parse_subtitles(text: str) -> list[Segment]:
    """Čita SRT i VTT. Redovi sa vremenom sadrže '-->'."""
    segments: list[Segment] = []
    for block in re.split(r"\n\s*\n", text.replace("\r\n", "\n").strip()):
        lines = [ln for ln in block.split("\n") if ln.strip()]
        idx = next((i for i, ln in enumerate(lines) if "-->" in ln), None)
        if idx is None:
            continue
        left, right = lines[idx].split("-->", 1)
        body = " ".join(lines[idx + 1 :]).strip()
        body = re.sub(r"<[^>]+>", "", body)
        if body:
            segments.append(Segment(_parse_time(left), _parse_time(right.split()[0]), body))
    return segments


def parse_json(text: str) -> list[Segment]:
    data = json.loads(text)
    items = data["segments"] if isinstance(data, dict) else data
    return [Segment(float(i["start"]), float(i["end"]), str(i["text"]).strip()) for i in items if str(i["text"]).strip()]


def load_transcript(path: Path) -> list[Segment]:
    raw = path.read_text(encoding="utf-8")
    segments = parse_json(raw) if path.suffix.lower() == ".json" else parse_subtitles(raw)
    if not segments:
        raise ValueError(f"Transkript je prazan: {path}")
    return sorted(segments, key=lambda s: s.start)


def transcribe(video: Path, language: str | None, model: str = "small") -> list[Segment]:
    """Prepis govora. Traži `pip install faster-whisper`; jezik 'sr' ili 'en' (None = automatski)."""
    try:
        from faster_whisper import WhisperModel
    except ImportError as exc:  # pragma: no cover
        raise SystemExit("Za prepis govora instaliraj: pip install faster-whisper (ili daj gotov transkript sa --transcript).") from exc
    result, _ = WhisperModel(model, compute_type="int8").transcribe(str(video), language=language, vad_filter=True)
    return [Segment(s.start, s.end, s.text.strip()) for s in result if s.text.strip()]


def save_json(segments: list[Segment], path: Path) -> None:
    path.write_text(
        json.dumps([{"start": s.start, "end": s.end, "text": s.text} for s in segments], ensure_ascii=False, indent=2),
        encoding="utf-8",
    )


def to_srt(segments: list[Segment], offset: float = 0.0) -> str:
    """SRT sa pomjerenim vremenom (za klip koji počinje u `offset`)."""
    out = []
    for i, s in enumerate(segments, 1):
        out.append(f"{i}\n{format_srt_time(s.start - offset)} --> {format_srt_time(s.end - offset)}\n{s.text}\n")
    return "\n".join(out)
