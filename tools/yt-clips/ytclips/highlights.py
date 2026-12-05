"""Izbor najboljih trenutaka: Claude predlaže, kod provjerava i poravnava na granice rečenica."""
from __future__ import annotations

import json
import re
from dataclasses import dataclass, field

from .transcript import Segment, format_srt_time

DEFAULT_MODEL = "claude-sonnet-5-5"

PROMPT = """Ti biraš najbolje trenutke iz transkripta dugog videa o AI alatima (Claude Code, skillovi, agenti, automatizacija) \
za kratke vertikalne videe (Shorts/Reels/TikTok).

Pravila izbora:
- Klip mora biti razumljiv sam za sebe, bez konteksta ostatka videa.
- Prve 3 sekunde moraju imati udicu (pitanje, tvrdnja, rezultat).
- Trajanje od {min_len} do {max_len} sekundi; početak i kraj na granici rečenice.
- Biraj konkretan, koristan sadržaj (korak, trik, rezultat), ne uvod, pozdrave ni ponavljanje.
- Najviše {max_clips} klipova, klipovi se ne smiju preklapati.

Za svaki klip daj naslove i opise na svim traženim jezicima ({languages}); naslov do 80 znakova, bez navodnika i emodžija. \
Srpski piši ijekavicom. Ne izmišljaj tvrdnje kojih nema u transkriptu.

Odgovori ISKLJUČIVO JSON nizom ovog oblika:
[{{"start": <sekunde>, "end": <sekunde>, "score": <1-10>, "reason": "<zašto>",
  "title": {{"sr": "...", "en": "..."}}, "description": {{"sr": "...", "en": "..."}}, "hashtags": ["..."]}}]

Transkript (svaki red: [početak-kraj] tekst):
{transcript}
"""


@dataclass
class Highlight:
    start: float
    end: float
    score: float
    reason: str
    title: dict[str, str]
    description: dict[str, str]
    hashtags: list[str] = field(default_factory=list)
    # Kadar: 0 = sasvim lijevo, 0.5 = sredina, 1 = sasvim desno. Ako je `crop_x_end` zadat, kadar klizi od `crop_x` do `crop_x_end`.
    crop_x: float = 0.5
    crop_x_end: float | None = None
    thumb_time: float | None = None  # sekunda u izvornom snimku za thumbnail (None = automatski izbor)

    def __post_init__(self) -> None:
        self.crop_x = min(max(float(self.crop_x), 0.0), 1.0)
        if self.crop_x_end is not None:
            self.crop_x_end = min(max(float(self.crop_x_end), 0.0), 1.0)

    @property
    def duration(self) -> float:
        return self.end - self.start


def format_transcript(segments: list[Segment]) -> str:
    return "\n".join(f"[{s.start:.1f}-{s.end:.1f}] {s.text}" for s in segments)


def extract_json_array(text: str) -> list[dict]:
    text = re.sub(r"^```(?:json)?|```$", "", text.strip(), flags=re.MULTILINE).strip()
    start, end = text.find("["), text.rfind("]")
    if start < 0 or end < start:
        raise ValueError("Odgovor modela ne sadrži JSON niz.")
    data = json.loads(text[start : end + 1])
    if not isinstance(data, list):
        raise ValueError("Očekivan je JSON niz.")
    return data


def _snap(segments: list[Segment], start: float, end: float) -> tuple[float, float] | None:
    """Poravnava na granice rečenica: početak na segment koji sadrži `start`, kraj na segment koji sadrži `end`."""
    first = next((s for s in segments if s.end > start), None)
    last = next((s for s in reversed(segments) if s.start < end), None)
    if first is None or last is None or last.end <= first.start:
        return None
    return first.start, last.end


def validate_highlights(
    raw: list[dict],
    segments: list[Segment],
    languages: list[str],
    min_len: float = 20,
    max_len: float = 60,
    max_clips: int = 8,
) -> list[Highlight]:
    video_end = segments[-1].end
    candidates: list[Highlight] = []
    for item in raw:
        try:
            start, end = max(float(item["start"]), 0.0), min(float(item["end"]), video_end)
            snapped = _snap(segments, start, end)
            if snapped is None:
                continue
            start, end = snapped
            title = {lang: str(item["title"][lang]).strip()[:100] for lang in languages}
            desc = {lang: str(item["description"][lang]).strip() for lang in languages}
            if not all(title.values()):
                continue
            h = Highlight(start, end, float(item.get("score", 0)), str(item.get("reason", "")), title, desc,
                          [str(t).lstrip("#") for t in item.get("hashtags", [])][:6])
        except (KeyError, TypeError, ValueError):
            continue
        if min_len <= h.duration <= max_len:
            candidates.append(h)
    # najbolji prvi; preklapanje se odbacuje
    chosen: list[Highlight] = []
    for h in sorted(candidates, key=lambda x: -x.score):
        if len(chosen) < max_clips and all(h.end <= c.start or h.start >= c.end for c in chosen):
            chosen.append(h)
    return sorted(chosen, key=lambda x: x.start)


def find_highlights(
    segments: list[Segment],
    languages: list[str],
    min_len: float = 20,
    max_len: float = 60,
    max_clips: int = 8,
    model: str = DEFAULT_MODEL,
    client=None,
) -> list[Highlight]:
    if client is None:  # pragma: no cover - zahtijeva ANTHROPIC_API_KEY
        import anthropic

        client = anthropic.Anthropic()
    prompt = PROMPT.format(
        min_len=min_len, max_len=max_len, max_clips=max_clips,
        languages=", ".join(languages), transcript=format_transcript(segments),
    )
    reply = client.messages.create(model=model, max_tokens=4096, messages=[{"role": "user", "content": prompt}])
    text = "".join(b.text for b in reply.content if getattr(b, "type", "") == "text")
    return validate_highlights(extract_json_array(text), segments, languages, min_len, max_len, max_clips)
