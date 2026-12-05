# yt-clips

Od dugog snimka (npr. rad sa Claude Codeom) do vertikalnih klipova sa titlovima i uploada na YouTube Shorts.
Radi na srpskom i engleskom: naslovi i opisi se prave na oba jezika, a upload ide na jeziku govora u snimku.

```
snimak ─► transkript ─► Claude bira trenutke ─► (tvoj pregled) ─► ffmpeg 9:16 + titlovi ─► upload
```

## Priprema

```bash
cd tools/yt-clips
pip install -r requirements.txt     # ffmpeg mora biti instaliran
export ANTHROPIC_API_KEY=...        # za izbor trenutaka
```

Za upload: u Google Cloud konzoli uključi *YouTube Data API v3*, napravi OAuth klijent tipa „Desktop app“ i sačuvaj ga
kao `client_secret.json` u ovoj fascikli. Prvi upload otvara prijavu u pregledaču i pravi `token.json`.
Oba fajla su u `.gitignore` i nikad se ne šalju u git.

## Upotreba

```bash
# sve odjednom (zaustavlja se radi pregleda, upload je probni dok ne dodaš --execute)
python -m ytclips run snimak.mp4 --lang sr

# ili po fazama
python -m ytclips transcribe snimak.mp4 --lang sr
python -m ytclips highlights --transcript work/transcript.json
python -m ytclips render snimak.mp4 --transcript work/transcript.json --highlights work/highlights.json
python -m ytclips upload --lang sr --highlights work/highlights.json            # probni rad
python -m ytclips upload --lang sr --highlights work/highlights.json --execute  # stvarno slanje
```

Ako već imaš transkript (SRT, VTT ili JSON), daj ga sa `--transcript` i preskoči prepis govora.

## Pomjeranje kadra

Snimak 16:9 se kropuje na 9:16, pa treba odlučiti koji dio ostaje. Podrazumijevano je sredina. Za svaki klip u
`work/highlights.json` možeš zadati:

```json
{ "crop_x": 0.0, "crop_x_end": 1.0, "thumb_time": 123.4 }
```

- `crop_x`: vodoravni položaj kadra, od 0 (sasvim lijevo) do 1 (sasvim desno).
- `crop_x_end`: ako je zadat, kadar klizi od `crop_x` do `crop_x_end` tokom klipa (korisno kad se radnja pomjera sa lijeve na desnu stranu ekrana).
- Za sve klipove odjednom: `render --crop-x 0.3` (važi za klipove koji nemaju svoj `crop_x`).

Poslije izmjene ponovo pokreni samo `render`; transkript i izbor trenutaka se ne ponavljaju.

## Thumbnail

- **Klipovi:** `render` uz svaki `clip_NN.mp4` pravi `clip_NN.jpg` (1080×1920). Kadar se bira automatski (preskače crne i prazne
  kadrove), prati isti položaj kao klip, a naslov je na jeziku govora (`--lang`). Isključuje se sa `--no-thumbnails`;
  `thumb_time` u `highlights.json` bira tačnu sekundu.
- **Dugi video (glavni kanal):** `python -m ytclips thumbnail snimak.mp4 --title "Kratak naslov" --start 120 --end 600 -o thumbnail.jpg`
  daje 1280×720 JPEG ispod 2 MB. Sa `--at 305.5` uzima tačno tu sekundu.
- Upload postavlja thumbnail poslije videa. Ako YouTube to odbije (Shorts ili neprovjeren kanal), klip je već poslat, a ispiše se
  upozorenje.

## Šta pipeline garantuje

- **Klipovi počinju i završavaju na granici rečenice.** Vremena koja predloži model se poravnavaju na transkript.
- **Provjera izlaza modela.** Odbacuju se klipovi van dozvoljenog trajanja, bez naslova ili preklopljeni (ostaje bolji).
- **Upload je podrazumijevano probni i privatan.** Stvarno slanje traži `--execute`, a klip ostaje `private` dok ga ne objaviš.
- **Pregled je dio procesa.** `run` staje prije rendera da urediš `work/highlights.json`. To je namjerno: YouTube ne monetizuje
  masovno proizvedene kanale, a ti klipovi dolaze iz tvog stvarnog rada, uz tvoj pregled.

## Ograničenja

- Kadar se kropuje na sredinu slike. Za snimke ekrana gdje je važan jedan dio, kasnije dodati ručno pomjeranje kadra.
- Dnevna kvota YouTube API-ja je 10.000 jedinica, a jedan upload košta oko 1.600 (oko 6 klipova dnevno).
- Videi poslati preko projekta koji nije prošao Googleovu provjeru ostaju privatni dok ne prođe provjera.
- TikTok i Instagram nisu uključeni; izlazni `clip_NN.mp4` se može slati i ručno.
- Klipovi se prave samo iz tvojih snimaka ili snimaka za koje imaš dozvolu.

## Testovi

```bash
python -m pytest -q
```
