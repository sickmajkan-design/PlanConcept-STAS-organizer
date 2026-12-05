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


# ---------- kadar i thumbnail ----------

from PIL import Image  # noqa: E402

from ytclips import thumbnail as th  # noqa: E402


@pytest.fixture(scope="module")
def red_blue(tmp_path_factory):
    """Lijeva polovina crvena, desna plava; prvih 2 sekunde crno (za provjeru izbora kadra)."""
    d = tmp_path_factory.mktemp("rb")
    src = d / "rb.mp4"
    subprocess.run([
        "ffmpeg", "-y", "-loglevel", "error",
        "-f", "lavfi", "-i", "color=c=red:s=640x720:r=25", "-f", "lavfi", "-i", "color=c=blue:s=640x720:r=25",
        "-f", "lavfi", "-i", "sine=frequency=440",
        "-filter_complex", "[0][1]hstack,drawbox=x=0:y=0:w=iw:h=ih:color=black:t=fill:enable='lt(t,2)'",
        "-t", "20", "-shortest", str(src)], check=True)
    return src


def frame_color(video: Path, at: float, tmp: Path) -> tuple[int, int, int]:
    out = th.extract_frame(video, at, tmp / f"f{at}.png")
    return Image.open(out).convert("RGB").getpixel((540, 960))


def render_with(src, tmp_path, segs, **crop):
    h = hl.Highlight(4.0, 12.0, 8, "", {}, {}, **crop)
    out = rd.render_clip(src, tmp_path / "c", 1, h, segs, captions=False)
    return out, h


def test_crop_x_moves_the_frame(red_blue, tmp_path, segs):
    left, _ = render_with(red_blue, tmp_path / "l", segs, crop_x=0.0)
    right, _ = render_with(red_blue, tmp_path / "r", segs, crop_x=1.0)
    (tmp_path / "l").mkdir(exist_ok=True), (tmp_path / "r").mkdir(exist_ok=True)
    r, _, b = frame_color(left, 3, tmp_path / "l")
    assert r > 200 and b < 60
    r, _, b = frame_color(right, 3, tmp_path / "r")
    assert b > 200 and r < 60


def test_crop_pan_slides_from_left_to_right(red_blue, tmp_path, segs):
    out, _ = render_with(red_blue, tmp_path, segs, crop_x=0.0, crop_x_end=1.0)
    r0, _, b0 = frame_color(out, 0.2, tmp_path)
    r1, _, b1 = frame_color(out, 7.7, tmp_path)
    assert r0 > 200 and b0 < 60 and b1 > 200 and r1 < 60


def test_crop_x_is_clamped():
    h = hl.Highlight(0, 30, 1, "", {}, {}, crop_x=-3, crop_x_end=9)
    assert (h.crop_x, h.crop_x_end) == (0.0, 1.0)


def test_old_highlights_json_without_crop_fields_still_loads(tmp_path):
    old = {"start": 1, "end": 30, "score": 5, "reason": "", "title": {"sr": "a"}, "description": {"sr": "b"}, "hashtags": []}
    (tmp_path / "h.json").write_text(json.dumps([old]))
    assert cli._load_highlights(tmp_path / "h.json")[0].crop_x == 0.5


def test_auto_frame_skips_black_frames(red_blue, tmp_path):
    frame = th.pick_frame(red_blue, 0.0, 6.0, tmp_path, samples=7)  # prva dva sekunda su crna
    assert th.frame_score(frame) > 0


def test_thumbnail_is_16x9_jpeg_under_limit_with_serbian_letters(red_blue, tmp_path):
    out = th.make_thumbnail(red_blue, "Kako napraviti skill za provjeru koda čitko, šta, žurno, đak", tmp_path / "t.jpg", 3, 15)
    img = Image.open(out)
    assert img.size == (1280, 720) and img.format == "JPEG" and out.stat().st_size < 2_000_000


def test_thumbnail_text_fits_inside_image(red_blue, tmp_path):
    from PIL import ImageDraw
    d = ImageDraw.Draw(Image.new("RGB", (1280, 720)))
    font, lines, size = th.fit_text(d, "OVO JE VRLO DUG NASLOV ZA PROVJERU DA SE TEKST UKLAPA U KUTIJU " * 2, 1100, 300)
    assert len(lines) <= 3 and all(d.textlength(l, font=font) <= 1100 for l in lines)


def test_clip_thumbnail_is_vertical_and_follows_crop(red_blue, tmp_path):
    h = hl.Highlight(4.0, 12.0, 8, "", {}, {}, crop_x=1.0)
    out = rd.render_clip_thumbnail(red_blue, tmp_path, 1, h, "Naslov klipa")
    img = Image.open(out).convert("RGB")
    assert img.size == (1080, 1920)
    r, _, b = img.getpixel((540, 300))  # gornji dio, iznad gradijenta i teksta
    assert b > 150 and r < 80


def test_captions_are_timed_from_clip_start(red_blue, tmp_path):
    """Titl koji počinje u 1. sekundi klipa mora biti vidljiv tada, a ne ranije ni kasnije."""
    segs = [tr.Segment(5.0, 11.0, "ZZZZZZZZ ZZZZZZZZ")]  # klip 4–12 s: titl od 1.0 do 7.0 s klipa
    h = hl.Highlight(4.0, 12.0, 8, "", {}, {})
    out = rd.render_clip(red_blue, tmp_path, 1, h, segs, captions=True)

    def bottom_has_text(at):
        img = Image.open(th.extract_frame(out, at, tmp_path / f"c{at}.png")).convert("RGB")
        band = img.crop((0, 1100, 1080, 1700))  # titlovi su u donjoj trećini, iznad dijela koji Shorts prekriva
        return any(min(band.getpixel((x, y))) > 240 for y in range(0, band.height, 2) for x in range(0, band.width, 3))  # bijela slova

    assert not bottom_has_text(0.3) and bottom_has_text(3.0) and not bottom_has_text(7.6)
