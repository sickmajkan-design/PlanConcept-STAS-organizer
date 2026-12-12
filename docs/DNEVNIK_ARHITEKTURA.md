# Dnevnik radova: arhitektura (prijedlog)

Stanje na dan 12.12.2026. **Napravljene su sve četiri faze** (server, panel i štampa, Android 1.1.44, rad bez mreže i podsjetnik), samo lokalno. Android je provjeren na emulatoru, uključujući gašenje mreže i aplikacije prije slanja.

Razlike od prijedloga ispod:
- Komande su `PUT` (dan i zastoji zajedno) i posebne za slike, zaključavanje, otključavanje i brisanje; uz slike postoji i `GET .../photos/{photoId}/content`.
- „Na rasporedu bez smjene“ se ne prijavljuje za subotu i nedjelju bez ijedne smjene. Državni praznici još nisu uzeti u obzir.
- Dnevna granica slika po nalogu je stalna (300 u 24 sata).
- Telefon ne proširuje postojeći red za slanje, nego ima svoj spisak neposlatih dana (`diary.drafts`), jer se pravila razlikuju: ništa ne stari i ništa se ne briše bez pitanja.
- Na telefonu se unosi jedan zastoj; ostali, upisani u panelu, samo se vide. Otključavanje uz razlog radi se u panelu.
- Podsjetnik se uključuje na ekranu podsjetnika za smjenu i važi za dane izabrane tamo.

Ovo je radni dnevnik firme, a ne zakonski propisan građevinski dnevnik. Propisi nisu provjereni.

## 1. Obim prve verzije

Unutra: jedan unos po gradilištu i danu, opis radova, fotografije, vrijeme, zastoji, materijal, posjetioci, incidenti, automatski radnici, sati i oprema, „Kao juče“, upozorenje na nesklad, zaključavanje, rad bez signala, podsjetnik, štampa u PDF iz pregledača.

Nije unutra: potpis prstom, automatska prognoza, količine i aufmaß, portal kupca, AI sažetak, WhatsApp.

## 2. Podaci

| Tabela | Polja | Pravilo |
|---|---|---|
| `site_diary_days` | `ProjectId`, `Date`, `WorkText`, `Weather`, `MaterialNote`, `VisitorsNote`, `IncidentNote`, `Status` (nacrt, zaključan), `LockedAt`, `LockedByUserId`, `UnlockReason`, `Snapshot` (JSON), `Version` | jedinstveno `(ProjectId, Date)`; `Date` je dan po satu firme; `IAuditable`, meko brisanje |
| `site_diary_stalls` | `DayId`, `Reason` (vrijeme, materijal, kvar, kupac, drugo), `Minutes`, `Note` | cijele minute |
| `site_diary_photos` | `DayId`, `ClientId`, `SortOrder`, `FileName`, `ContentType`, `SizeBytes`, `StorageKey`, `TakenAt`, `Latitude`, `Longitude`, `Caption` | `ClientId` pravi telefon, jedinstven po danu |

Fotografije imaju svoju tabelu, kao `WeeklySiteReportPage`, jer nose vrijeme i mjesto.

**Obavezno uz novu tabelu:** `StorageKey` dodati u `StorageCleanup.cs`. Bez toga čišćenje iz panela vidi slike dnevnika kao siročad i briše ih. Za to ide test.

## 3. Brojke koje se popunjavaju same

Računaju se pri čitanju. Pri zaključavanju se snimaju u `Snapshot`.

| Podatak | Izvor |
|---|---|
| Sati | `TimeEntry` tog gradilišta, po pravilima iz `docs/PRAVILA_SATI.md` |
| Radnici po struci | različiti radnici sa smjenom tog dana |
| Na rasporedu | ista logika kao Raspored, bez odobrenih odsustava |
| Oprema | `EquipmentHold` za gradilište i dan, po istom pravilu kao Raspored |

Za sate važi: cijele minute po smjeni minus pauza; smjena pripada danu u kojem je počela; broje se odobrene i one koje čekaju, odbijene nikad; smjena koja traje nije u zbiru, ali se navodi posebno. Test `Hours_are_floored_per_shift_belong_to_the_start_day_and_leave_rejected_ones_out` dopunjuje se ovim putem, uz smjenu sa sekundama, noćnu preko kraja mjeseca, odbijenu i onu koja traje.

**Poslije zaključavanja** dnevnik pokazuje snimljene brojke. Ako se živi podaci razlikuju, panel to ispiše (snimljeno i sadašnje). Snimak se ne mijenja sam.

**Nesklad** je razlika dva spiska: na rasporedu bez smjene, i smjena bez rasporeda. Vidi se u aplikaciji i panelu, a **ne štampa se**.

## 4. Prava

| Radnja | Radnik | Poslovođa | Voditelj projekta | Administrator |
|---|---|---|---|---|
| Čitanje | ne | svoja gradilišta | svoja gradilišta | sva |
| Unos i zaključavanje | ne | svoja gradilišta | svoja gradilišta | sva |
| Otključavanje, uz razlog | ne | ne | svoja gradilišta | sva |
| Brisanje | ne | ne | ne | samo nacrt |

Kupac nema pristup. Komande nose `ISiteScoped`, a upiti `SiteScope`, tako da tuđe gradilište daje „nije pronađeno“. Filter poslovne jedinice važi preko projekta.

## 5. API

| Metoda i putanja | Svrha |
|---|---|
| `GET /api/projects/{id}/diary?month=2026-12` | spisak dana sa stanjem i danima bez unosa |
| `GET /api/projects/{id}/diary/{date}` | unos, živi podaci, snimak i nesklad |
| `PUT /api/projects/{id}/diary/{date}` | napravi ili izmijeni nacrt; nosi `version` |
| `POST /api/projects/{id}/diary/{date}/photos` | jedna fotografija; ponovljen `ClientId` ne pravi drugu |
| `DELETE .../photos/{photoId}` | samo dok je nacrt |
| `POST .../lock`, `POST .../unlock` | zaključavanje, otključavanje uz razlog |

Pravila: unos za budući dan se odbija; unazad se smije do 14 dana (prijedlog), poslije toga samo voditelj projekta; zaključan dan odbija izmjene (409). Pisanja nose `[Idempotent]`.

Fajlovi prolaze istu provjeru sadržaja, antivirus i dnevne kvote kao ostala otpremanja.

## 6. Telefon i rad bez signala

Postojeći red za slanje dobija vrstu `diaryDay`, ali ga treba **proširiti**, jer današnja pravila za dnevnik nisu dovoljna:

| Danas | Za dnevnik |
|---|---|
| jedna slika uz kvar; ako ne ode, ostaje se bez nje | više slika; stavka ostaje u redu dok sve ne stignu |
| stavke starije od 7 dana brišu se same | dnevnik se nikad ne briše sam |
| odbijena stavka se skida s reda | tekst i slike ostaju kao nacrt na telefonu, uz razlog odbijanja |

Redoslijed slanja: dan (`PUT`), zatim slike jedna po jedna, na kraju zaključavanje. Ako je neko drugi u međuvremenu mijenjao dan, server vraća sukob, a poslovođa bira koji tekst ostaje. Ništa se ne prepisuje prešutno.

„Kao juče“ prepisuje samo tekst poslednjeg ranijeg unosa za to gradilište. Slike, zastoji i incidenti se ne prepisuju.

Podsjetnik je lokalan, preko postojećeg rasporeda podsjetnika, i ne zavisi od Firebasea. Pali se radnim danom u izabrano vrijeme, a zaključavanje dana ga gasi. Telefon bez signala ne zna da je neko drugi popunio dan, pa poruka to ne tvrdi.

## 7. Panel i štampa

- Nova stranica `/projects/{id}/dnevnik`, otvara se dugmetom na stranici projekta. Glavni meni se ne mijenja.
- Štampa koristi `window.print()` i poseban raspored za A4, bez nove biblioteke. Mjesec je isti prikaz s više dana.
- Štampa sadrži struke i broj radnika, **bez imena**.
- Ctrl+K, pomoć, uputstvo u `docs/` i bilješka o izdanju idu uz istu isporuku.

## 7a. Dorade upotrebe (12.12.2026.)

| Dorada | Šta traži od sistema |
|---|---|
| „Slikaj“ kao prva i najveća radnja, i sa spiska dana | ništa na serveru |
| Vrste radova na dodir (armatura, zidanje, betoniranje, oplata, iskop, malter) | polje `WorkTypes` u `site_diary_days`; spisak je u prvoj verziji stalan |
| Vrijeme je izabrano kao kod poslednjeg unosa; zastoj se otvara samo kad ga ima, trajanje na dodir | ništa na serveru |
| Ispod dugmeta piše šta još fali; za zaključavanje treba opis ili vrsta radova | provjera i na serveru |
| „Poništi“ 10 minuta poslije zaključavanja | isti korisnik otključava bez razloga u tom roku; poslije toga važi pravilo iz poglavlja 4; upisuje se u istoriju |
| Sedmična traka i „Popuni“ za dan bez unosa | već pokriveno spiskom po mjesecu |
| Pregled svih gradilišta u panelu | `GET /api/v1/diary/overview?to=&branchId=`, poslednjih sedam dana, ista prava i filter jedinice; napravljeno u fazi 2 |

## 8. Privatnost

- Na slikama mogu biti ljudi, a uz sliku se čuva mjesto. To treba ući u obavijest radnicima i procjenu uticaja.
- Mjesto se uzima samo u trenutku slikanja i samo ako je dozvola već data.
- Polje za incidente može sadržati zdravstvene podatke. Uz njega stoji napomena da se ne upisuju dijagnoze, i ne ulazi u izvoz za kupca bez izričitog izbora.
- Rok čuvanja nije odlučen.

## 9. Faze

| Faza | Sadržaj | Gotovo kada | Procjena |
|---|---|---|---|
| 1 | tabele, API, prava, brojke, snimak, čišćenje fajlova, testovi | prolaze testovi prava, sati i čišćenja | 3 do 4 dana |
| 2 | stranica u panelu i štampa, pomoć, Ctrl+K | provjereno u pregledaču, i na širini telefona | 2 do 3 dana |
| 3 | Android: dani, unos, slike | provjereno na emulatoru | 3 do 4 dana |
| 4 | rad bez signala i podsjetnik | isprobano gašenje mreže usred slanja | 2 do 3 dana |

Procjene su grube. Poslije faze 2 ured već može isprobati dnevnik, ali ga s gradilišta bez faze 3 niko neće redovno voditi.

## 10. Testovi koji ne smiju izostati

1. Sati dnevnika po pravilima iz poglavlja 3.
2. Poslovođa tuđeg gradilišta ne čita i ne piše.
3. Dva unosa za isti dan ne mogu nastati, ni istovremeno.
4. Ponovljeno slanje slike ne pravi drugu.
5. Čišćenje fajlova ne dira slike dnevnika.
6. Snimak se ne mijenja kad se smjena kasnije ispravi.
7. Red za slanje ne gubi tekst ni slike poslije odbijanja i poslije 7 dana.

## 11. Odluke koje čekaju

| Pitanje | Prijedlog |
|---|---|
| Ko otključava | voditelj projekta i iznad |
| Koliko unazad smije poslovođa | 14 dana |
| Da li kupac vidi dnevnik | ne u prvoj verziji |
| Vodi li se sada dnevnik i kako izgleda | tražiti sliku popunjenog lista od Darija |
| Države gradilišta i propisan obrazac | Darijo i pravnik |
| Rok čuvanja | pravnik |
