# Pravila računanja sati

Sati su osnova naplate i plate. Svako mjesto koje ih računa, prikazuje zbir ili izvozi mora poštovati ova pravila.

1. **Minute jedne smjene** = cijele minute između početka i kraja (sekunde se odsijecaju), minus pauza.
   Zbir je zbir tako dobijenih smjena. U upitu koji ide u bazu piši `(int)Math.Floor((kraj - početak).TotalMinutes) - pauza`.
   Goli `(int)` u PostgreSQL-u zaokružuje i zbir se razilazi s redovima.
2. **Smjena pripada danu u kojem je počela**, cijela, po satu firme (`CompanyTime`). Noćna smjena i smjena preko
   kraja mjeseca ne dijele se i ne broje se dva puta. Zbir za period: `početak >= od && početak < do`, nikad "dodiruje period".
3. **Koje smjene se broje:**
   - novac (troškovi, Evidencija, obračun): samo odobrene;
   - zbir sati: odobrene i one koje čekaju pregled; odbijene nikad;
   - smjena koja još traje nema trajanje u zbiru. Widget "Danas" dodaje proteklo vrijeme samo smjenama početim danas; one od ranijih
     dana prikazuje u posebnom redu (broj i trajanje). Sati koji ne ulaze u zbir nikad se ne izostavljaju prešutno.
4. **Lista smjena** smije prikazati i smjenu koja samo dodiruje period. Čim se nešto sabira, važi pravilo 2.
5. **Automatsko zatvaranje** (svaki sat): samo smjene počete prije danas i otvorene duže od 16 h. Kraj je početak + 8 h,
   status "čeka pregled".
6. **Ko šta vidi:** zbir sati ima isto ograničenje na gradilišta kao lista smjena.
7. **Osvježavanje:** brojke koje se zajedno sabiraju osvježavaju se zajedno.

## Kad dodaješ ili mijenjaš računanje sati

- Prođi pravila 1–7.
- Dopuni test `Hours_are_floored_per_shift_belong_to_the_start_day_and_leave_rejected_ones_out` novim putem računanja.
- Testiraj smjenu sa sekundama, noćnu smjenu preko kraja mjeseca, odbijenu smjenu i smjenu koja traje.
