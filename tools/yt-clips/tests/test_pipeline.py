import json
import subprocess
from pathlib import Path

import pytest

from ytclips import cli, highlights as hl, render as rd, transcript as tr, upload as up

SRT = """1
00:00:00,000 --> 00:00:10,000
Danas pokazujem Claude Code.

2
00:00:10,500 --> 00:00:30,000
Prvo napravimo skill za provjeru koda.

3
00:00:30,000 --> 00:00:55,250
Onda ga pokrenemo i vidimo rezultat.

4
00:01:00,000 --> 00:01:40,000
Kraj, hvala na gledanju.
"""


@pytest.fixture
def segs():
    return tr.parse_subtitles(SRT)


def item(start, end, score=5, sr="Naslov", en="Title"):
    return {"start": start, "end": end, "score": score, "reason": "r",
            "title": {"sr": sr, "en": en}, "description": {"sr": "opis", "en": "desc"}, "hashtags": ["#AI", "claude"]}


def test_srt_and_vtt_parsing(segs):
    assert len(segs) == 4 and segs[1].start == 10.5 and segs[2].end == 55.25
    vtt = "WEBVTT\n\n00:01.000 --> 00:03.500\n<c>Zdravo</c>\n"
    assert tr.parse_subtitles(vtt)[0] == tr.Segment(1.0, 3.5, "Zdravo")


def test_json_roundtrip(tmp_path, segs):
    p = tmp_path / "t.json"
    tr.save_json(segs, p)
    assert tr.load_transcript(p) == segs


def test_clip_srt_is_shifted_to_clip_start(segs):
    h = hl.Highlight(10.5, 55.25, 8, "", {}, {})
    srt = tr.to_srt(rd.clip_segments(segs, h), offset=h.start)
    assert srt.startswith("1\n00:00:00,000 --> 00:00:19,500")
    assert "Kraj" not in srt and "Danas" not in srt


def test_highlights_snap_to_sentence_bounds(segs):
    out = hl.validate_highlights([item(12, 50)], segs, ["sr", "en"])
    assert (out[0].start, out[0].end) == (10.5, 55.25)


def test_highlights_reject_too_short_too_long_and_bad_items(segs):
    raw = [item(0, 10), item(0, 100, 9), {"start": 1}, item(10.5, 55.25, sr="")]
    assert hl.validate_highlights(raw, segs, ["sr", "en"], min_len=20, max_len=60) == []


def test_highlights_overlap_keeps_higher_score(segs):
    raw = [item(10.5, 55.25, score=4), item(0, 30, score=9, sr="Bolji")]
    out = hl.validate_highlights(raw, segs, ["sr", "en"], min_len=20, max_len=60)
    assert [h.title["sr"] for h in out] == ["Bolji"]


def test_extract_json_handles_code_fence():
    assert hl.extract_json_array('```json\n[{"a": 1}]\n```') == [{"a": 1}]
    with pytest.raises(ValueError):
        hl.extract_json_array("nema niza")


def test_find_highlights_with_fake_client(segs):
    class Block:
        type = "text"
        text = json.dumps([item(10.5, 55.25, 8)])

    class Client:
        class messages:
            @staticmethod
            def create(**kw):
                assert "Claude Code" in kw["messages"][0]["content"]
                return type("R", (), {"content": [Block]})

    out = hl.find_highlights(segs, ["sr", "en"], client=Client)
    assert len(out) == 1 and out[0].hashtags == ["AI", "claude"]


def test_upload_body_is_private_and_tagged_as_short():
    body = up.build_body("N" * 150, "opis", ["AI"], "sr")
    assert body["status"]["privacyStatus"] == "private" and len(body["snippet"]["title"]) == 100
    assert "#Shorts" in body["snippet"]["description"] and body["snippet"]["defaultAudioLanguage"] == "sr"


def test_cli_upload_dry_run_sends_nothing(tmp_path, capsys, monkeypatch):
    h = hl.Highlight(10.5, 55.25, 8, "", {"sr": "Naslov", "en": "Title"}, {"sr": "opis", "en": "desc"}, ["AI"])
    from dataclasses import asdict
    (tmp_path / "highlights.json").write_text(json.dumps([asdict(h)]))
    monkeypatch.setattr(up, "upload_video", lambda *a, **k: pytest.fail("ne smije slati"))
    cli.main(["upload", "--lang", "sr", "--work", str(tmp_path), "--highlights", str(tmp_path / "highlights.json")])
    assert "probni rad" in capsys.readouterr().out


def test_render_produces_vertical_clip_with_captions(tmp_path, segs):
    src = tmp_path / "src.mp4"
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-f", "lavfi", "-i", "testsrc=size=1280x720:rate=25",
                    "-f", "lavfi", "-i", "sine=frequency=440", "-t", "60", "-shortest", str(src)], check=True)
    h = hl.Highlight(10.5, 30.0, 8, "", {}, {})
    out = rd.render_clip(src, tmp_path / "clips", 1, h, segs)
    probe = subprocess.run(["ffprobe", "-v", "error", "-select_streams", "v:0", "-show_entries",
                            "stream=width,height:format=duration", "-of", "json", str(out)],
                           capture_output=True, text=True, check=True)
    data = json.loads(probe.stdout)
    assert (data["streams"][0]["width"], data["streams"][0]["height"]) == (1080, 1920)
    assert abs(float(data["format"]["duration"]) - 19.5) < 0.3
