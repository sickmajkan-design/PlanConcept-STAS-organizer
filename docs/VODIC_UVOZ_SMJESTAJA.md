# Uvoz smještaja iz šablona

Jednim fajlom upisujete stanove, radnike koji u njima stanuju, firme i gradilišta. Ništa se ne upisuje dok ne vidite pregled i ne kliknete **Uvezi**. Uvoz mogu raditi voditelji, Admin i Super Admin.

**Vodič u aplikaciji:** na stranici uvoza kliknite **Vodič** (ili Ctrl+K pa „vodič uvoz“). Pokazuje korak po korak na samoj stranici, s primjerom pregleda koji ništa ne upisuje.

## Prije uvoza

Radnici moraju već postojati u **Zaposlenima**. Uvoz ih traži po punom imenu i prezimenu ili po broju radnika i ne pravi nove. Kvačice nisu presudne („Ilic“ i „Ilić“ su isto). Ako dva radnika imaju isto ime, upišite broj radnika.

## Koraci

1. **Smještaji > Uvoz iz fajla**, pa **Preuzmi šablon** (`smjestaj-sablon.xlsx`). Otvara se u Excelu i LibreOfficeu.
2. Na listu **Smještaj** obrišite tri primjera. Prvi red s nazivima kolona ostavite kakav jeste.
3. Upišite svoje redove i sačuvajte kao `.xlsx`.
4. Prevucite fajl na stranicu uvoza.
5. Pregledajte šta će nastati i koji redovi imaju problem.
6. Kliknite **Uvezi**.

## Kolone

| Kolona | Šta se upisuje | Primjer |
|---|---|---|
| Ulica i broj stana | obavezno | Gartenstraße 18 |
| Poštanski broj i grad stana | broj, razmak, grad | 68219 Mannheim |
| Vrsta smještaja | stan, kuća, soba, hotel; prazno znači stan | stan |
| Sprat | broj ili „prizemlje“ | 1 |
| Broj soba, Broj kreveta | cijeli broj | 2, 4 |
| Mjesečna kirija (EUR) | iznos bez znaka € | 950,00 |
| Telefon vlasnika stana | | +49 160 1234567 |
| Ime i prezime radnika | više njih odvojiti zarezom | Amar Hodžić, Ivan Marić |
| Datum useljenja | dan.mjesec.godina; prazno znači danas | 01.12.2026 |
| Datum iseljenja | prazno ako još stanuju | |
| Ime firme | firma za koju radnici rade | SPIE GmbH |
| Ulica i broj firme, Poštanski broj i grad firme | sjedište firme | Industriestraße 4, 68169 Mannheim |
| Ime gradilišta | | Škola Lindenweg |
| Ulica i broj gradilišta, Poštanski broj i grad gradilišta | | Lindenweg 12, 68219 Mannheim |
| Telefon nadređene osobe na gradilištu | | +49 171 1112223 |

## Više ljudi u jednom stanu

**Uselili se isti dan:** jedan red, sva imena u istom polju.

| Ulica i broj stana | Ime i prezime radnika | Datum useljenja |
|---|---|---|
| Gartenstraße 18 | Amar Hodžić, Ivan Marić, Nikola Ilić | 01.12.2026 |

**Neko dolazi kasnije:** novi red s istom adresom i njegovim datumom. Stan se ne pravi dvaput.

| Ulica i broj stana | Ime i prezime radnika | Datum useljenja |
|---|---|---|
| Gartenstraße 18 | Petar Kovač | 15.12.2026 |

Broj redova nije ograničen na jedan stan: u istom fajlu mogu biti svi stanovi i svi radnici.

## Šta uvoz pravi

- **Smještaj**, ako stan s tom adresom (ulica, broj, poštanski broj i grad) ne postoji. Kirija, telefon vlasnika, sobe i kreveti upisuju se samo uz novi stan. Kirija se upisuje samo kad uvoz radi nalog s pravom na finansije; bez tog prava stan i radnici se uvoze, a kirija se preskače.
- **Boravak** za svakog radnika, vezan za gradilište iz reda.
- **Firmu** (kupca), ako firma s tim nazivom ne postoji.
- **Gradilište** (projekat u stanju „Aktivan“), ako ne postoji, vezano za firmu.

Kod postojeće firme i gradilišta popunjavaju se samo **prazna** polja (adresa, telefon nadređenog, firma gradilišta). Ništa postojeće se ne prepisuje.

**Poslije uvoza novom gradilištu upišite državu** (Projekti > izmjena). Bez države se na tom gradilištu ne računa praznična satnica.

## Poruke u pregledu

| Poruka | Šta uraditi |
|---|---|
| Radnik nije pronađen | provjerite pisanje imena ili dodajte radnika u Zaposlene |
| Nedostaje adresa | upišite ulicu i broj stana |
| Datum nije ispravan | pišite `dan.mjesec.godina`; iseljenje ne može biti prije useljenja |
| Sobe, ležajevi ili kirija nisu ispravan broj | upišite samo broj |
| Osoba u tom periodu već stanuje drugdje | prvo upišite iseljenje iz starog stana |
| Već evidentirano | ništa; isti fajl se može uvesti ponovo |
| Neki tekst je predugačak | skratite polje |

Red s problemom se preskače, ostali se uvoze.

## Napomene

- Naziv firme i gradilišta pišite uvijek isto. „SPIE“ i „SPIE GmbH“ su dvije firme, pa u pregledu provjerite šta je označeno kao novo.
- Datum useljenja u budućnosti je dozvoljen, ali se ti radnici do tog dana ne vode kao smješteni.
