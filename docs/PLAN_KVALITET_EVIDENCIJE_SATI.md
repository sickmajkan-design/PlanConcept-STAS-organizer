# Plan: kvalitet evidencije sati (pregled za kancelariju)

Status: predlog, ništa nije građeno. Mockup: `docs/mockups/kvalitet-sati/`.

## Cilj

Kancelarija vidi ko se ne odjavljuje kako treba, pa može da reaguje na vrijeme i skrene pažnju radniku. Statistika se
prikazuje samo tamo gdje ima smisla; gdje podataka nema, ekran to kaže.

## Šta podaci danas dozvoljavaju (poslednjih 30 dana, test server)

| Podatak | Stanje |
| --- | --- |
| Završene smjene | 249 (256 sa onima koje traju), 44 radnika, 32 gradilišta |
| Smjene koje je zatvorila kancelarija (automatski) | 45 (18%) |
| Odjava sa lokacijom | 85 od 249 (34%) |
| Prijava preko panela | 116 od 256 (45%), skoro nikad sa lokacijom |
| Telefonske prijave bez lokacije | 59 od 140 |
| Gradilišta sa koordinatama | **0 od 32** |
| Gradilišta sa početkom smjene | **1 od 32** |
| Smjene duže od 12 h / kraće od 5 min | 35 / 12 |

Zaključak: pitanje „odjavljuju li se u krugu gradilišta” danas nema odgovor, jer nijedno gradilište nema koordinate.
Prvo se dopunjavaju podaci, tek onda se prikazuje procenat.

## Pokazatelji

1. **Zatvorila ih je kancelarija**: smjene sa oznakom automatskog zatvaranja. Najjasniji znak da se radnik nije odjavio.
2. **Odjava bez lokacije**: telefonska odjava bez GPS-a. Prikazuje se kao rupa u podacima, ne kao krivica.
3. **Odjava u krugu 100 m**: samo kad gradilište ima koordinate i odjava ima lokaciju (ista tolerancija kao pri prijavi).
4. **Kasna prijava**: samo za gradilišta sa početkom smjene, prag 15 minuta.
5. **Preduge (preko 12 h) i prekratke (ispod 5 min) smjene**.
6. **Udio prijava preko panela**: informacija, ne ocjena.

Svi zbirovi poštuju `docs/PRAVILA_SATI.md`: odbijene smjene nisu u zbirovima, smjena koja traje se vodi odvojeno,
dan pripada danu početka smjene po vremenu firme. Ispod 5 smjena u periodu piše „premalo podataka”.

## Obim: samo statistika, ništa se ne mijenja (odluka 11.12.2026)

Ne dira se unos podataka, forma „Novi projekat”, telefon ni pravila sati. Gradi se samo čitanje onoga što već postoji:

1. **Server**: jedan upit (samo čitanje) koji vraća pokazatelje po radniku i po gradilištu, sa pravilima pristupa po gradilištu.
   Testovi: sekunde, noćna smjena, odbijena smjena, smjena koja traje.
2. **Ekran** „Kvalitet evidencije” (Evidencija › Radno vrijeme): pregled, tabela radnika, tabela gradilišta, detalj radnika.
   Pokazatelji kojima podaci fale (krug 100 m, kasna prijava) pišu „nema podataka” dok se podaci ne pojave sami od sebe.
3. **Kasnije, odvojeno**: skretanje pažnje radniku (poruka u aplikaciju) i dopuna koordinata. Ne ulazi u ovaj posao.

## Pristup i privatnost

- Ekran vide samo uloge sa dodijeljenim pristupom (početno: SuperAdmin i administracija).
- Koristi se lokacija koja se već čuva uz smjenu; rokovi čuvanja ostaju kao u `docs/PRIVACY.md`.
- Radnik u aplikaciji vidi iste pokazatelje o sebi, a radnike treba unaprijed obavijestiti šta se prati i zašto.
- Pokazatelji služe za razgovor i podsjetnik; automatskih kazni i ograničenja nema.

## Za izdanje

Bilješka o izdanju, tema u uputstvu (help), stavka u Ctrl+K, test jezika (ijekavica), pregled na telefonu.

## Odluke (11.12.2026)

1. Ekran vide kancelarija i poslovođe, poslovođe samo za svoja gradilišta.
2. Prag kasne prijave (15 min) i krug (100 m) ostaju.
3. Odjava bez lokacije se samo bilježi, ne blokira se.
4. Koordinate gradilišta se unose pri pravljenju novog projekta; unose ih kancelarija ili vlasnik. Za postojećih 32
   projekata dopunjavaju se naknadno, preko popisa „Podaci koje treba dopuniti”.
