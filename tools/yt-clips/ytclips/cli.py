"""Komandna linija: transcribe -> highlights -> render -> upload (ili `run` za sve odjednom)."""
from __future__ import annotations

import argparse
import json
from dataclasses import asdict
from pathlib import Path

from . import highlights as hl
from . import render as rd
from . import thumbnail as th
from . import transcript as tr
from . import upload as up

LANGS = ("sr", "en")


def _load_highlights(path: Path) -> list[hl.Highlight]:
    return [hl.Highlight(**item) for item in json.loads(path.read_text(encoding="utf-8"))]


def cmd_transcribe(a) -> Path:
    segs = tr.transcribe(Path(a.video), a.lang, a.whisper_model)
    out = Path(a.work) / "transcript.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    tr.save_json(segs, out)
    print(f"Transkript: {out} ({len(segs)} segmenata)")
    return out


def cmd_highlights(a, transcript: Path | None = None) -> Path:
    segs = tr.load_transcript(transcript or Path(a.transcript))
    found = hl.find_highlights(segs, list(a.languages), a.min_len, a.max_len, a.max_clips, a.model)
    out = Path(a.work) / "highlights.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps([asdict(h) for h in found], ensure_ascii=False, indent=2), encoding="utf-8")
    for i, h in enumerate(found, 1):
        print(f"{i:>2}. [{tr.format_srt_time(h.start)[:8]}–{tr.format_srt_time(h.end)[:8]}] {h.score:g}/10  {h.title[a.languages[0]]}")
    print(f"Izabrano klipova: {len(found)} -> {out}")
    return out


def cmd_render(a, transcript: Path | None = None, highlights: Path | None = None) -> Path:
    segs = tr.load_transcript(transcript or Path(a.transcript))
    found = _load_highlights(highlights or Path(a.highlights))
    out_dir = Path(a.work) / "clips"
    for i, h in enumerate(found, 1):
        print(f"Renderujem klip {i}/{len(found)} ({h.duration:.0f}s)…")
        if a.crop_x is not None:  # opšti kadar za sve klipove koji nemaju svoj
            h.crop_x = a.crop_x if h.crop_x == 0.5 else h.crop_x
        rd.render_clip(Path(a.video), out_dir, i, h, segs, captions=not a.no_captions)
        if not a.no_thumbnails:
            rd.render_clip_thumbnail(Path(a.video), out_dir, i, h, h.title[a.lang])
    print(f"Klipovi: {out_dir}")
    return out_dir


def cmd_thumbnail(a) -> Path:
    """Thumbnail 1280x720 za dugi video (glavni kanal)."""
    w, h = (int(x) for x in a.size.lower().split("x"))
    out = Path(a.output)
    th.make_thumbnail(Path(a.video), a.title, out, a.start, a.end, a.at, (w, h), a.focus_x)
    print(f"Thumbnail: {out} ({out.stat().st_size // 1024} KB)")
    return out


def cmd_upload(a, highlights: Path | None = None) -> None:
    found = _load_highlights(highlights or Path(a.highlights))
    clips = Path(a.work) / "clips"
    other = [l for l in LANGS if l != a.lang]
    for i, h in enumerate(found, 1):
        desc = h.description[a.lang]
        for l in other:  # opis na drugom jeziku ide ispod glavnog
            if h.description.get(l):
                desc += f"\n\n[{l.upper()}] {h.description[l]}"
        body = up.build_body(h.title[a.lang], desc, h.hashtags, a.lang, a.privacy)
        video = clips / f"clip_{i:02}.mp4"
        thumb = clips / f"clip_{i:02}.jpg"
        if not a.execute:
            print(f"[probni rad] {video.name}: {body['snippet']['title']} ({a.privacy}){' + thumbnail' if thumb.exists() else ''}")
            continue
        video_id = up.upload_video(video, body, Path(a.client_secret), Path(a.token), thumb)
        print(f"Poslato: https://youtu.be/{video_id} ({a.privacy})")
    if not a.execute:
        print("Ništa nije poslato. Dodaj --execute da stvarno pošalješ.")


def build_parser() -> argparse.ArgumentParser:
    p = argparse.ArgumentParser(prog="yt-clips", description=__doc__)
    sub = p.add_subparsers(dest="cmd", required=True)

    def common(s, video=False, transcript=False, highlights=False, work=True):
        if video:
            s.add_argument("video")
        if transcript:
            s.add_argument("--transcript", help="SRT, VTT ili JSON transkript")
        if highlights:
            s.add_argument("--highlights", help="highlights.json")
        if work:
            s.add_argument("--work", default="work", help="radna fascikla (podrazumijevano: work)")

    def hl_opts(s):
        s.add_argument("--languages", nargs="+", choices=LANGS, default=list(LANGS))
        s.add_argument("--min-len", type=float, default=20)
        s.add_argument("--max-len", type=float, default=60)
        s.add_argument("--max-clips", type=int, default=8)
        s.add_argument("--model", default=hl.DEFAULT_MODEL)

    def up_opts(s):
        s.add_argument("--lang", choices=LANGS, required=True, help="jezik govora u snimku")
        s.add_argument("--privacy", choices=["private", "unlisted", "public"], default="private")
        s.add_argument("--execute", action="store_true", help="stvarno pošalji (bez ovoga je probni rad)")
        s.add_argument("--client-secret", default="client_secret.json")
        s.add_argument("--token", default="token.json")

    def render_opts(s, lang=True):
        s.add_argument("--crop-x", type=float, help="opšti vodoravni položaj kadra 0–1 (0 lijevo, 1 desno); pojedinačno u highlights.json")
        s.add_argument("--no-thumbnails", action="store_true")
        if lang:
            s.add_argument("--lang", choices=LANGS, default="sr", help="jezik naslova na thumbnailu")

    s = sub.add_parser("transcribe", help="prepis govora (faster-whisper)")
    common(s, video=True)
    s.add_argument("--lang", choices=LANGS)
    s.add_argument("--whisper-model", default="small")
    s.set_defaults(fn=cmd_transcribe)

    s = sub.add_parser("highlights", help="izbor najboljih trenutaka (Claude)")
    common(s, transcript=True)
    hl_opts(s)
    s.set_defaults(fn=cmd_highlights)

    s = sub.add_parser("render", help="rezanje u vertikalne klipove sa titlovima")
    common(s, video=True, transcript=True, highlights=True)
    s.add_argument("--no-captions", action="store_true")
    render_opts(s)
    s.set_defaults(fn=cmd_render)

    s = sub.add_parser("thumbnail", help="thumbnail 1280x720 za dugi video")
    s.add_argument("video")
    s.add_argument("--title", required=True, help="kratak naslov preko slike")
    s.add_argument("--at", type=float, help="sekunda kadra (bez ovoga se bira najbolji u intervalu)")
    s.add_argument("--start", type=float, default=0, help="početak intervala za automatski izbor")
    s.add_argument("--end", type=float, default=60, help="kraj intervala za automatski izbor")
    s.add_argument("--size", default="1280x720")
    s.add_argument("--focus-x", type=float, default=0.5)
    s.add_argument("-o", "--output", default="thumbnail.jpg")
    s.set_defaults(fn=cmd_thumbnail)

    s = sub.add_parser("upload", help="upload na YouTube (podrazumijevano probni rad)")
    common(s, highlights=True)
    up_opts(s)
    s.set_defaults(fn=cmd_upload)

    s = sub.add_parser("run", help="sve odjednom: transkript -> izbor -> render -> upload")
    common(s, video=True, transcript=True)
    hl_opts(s)
    up_opts(s)
    s.add_argument("--whisper-model", default="small")
    s.add_argument("--no-captions", action="store_true")
    render_opts(s, lang=False)
    s.add_argument("--skip-review", action="store_true", help="ne zaustavljaj se prije rendera radi pregleda")
    s.set_defaults(fn=cmd_run)
    return p


def cmd_run(a) -> None:
    transcript = Path(a.transcript) if a.transcript else cmd_transcribe(a)
    highlights = cmd_highlights(a, transcript)
    if not a.skip_review:
        input(f"Pregledaj {highlights} (možeš da urediš naslove i vremena), pa pritisni Enter…")
    cmd_render(a, transcript, highlights)
    cmd_upload(a, highlights)


def main(argv: list[str] | None = None) -> None:
    a = build_parser().parse_args(argv)
    a.fn(a)


if __name__ == "__main__":  # pragma: no cover
    main()
