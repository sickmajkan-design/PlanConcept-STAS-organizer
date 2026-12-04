# Pravila za rad u ovom repozitoriju

## Sati (obavezno)

Sati su osnova naplate i plate. Prije svake izmjene koja čita smjene (`TimeEntry`), sabira, prikazuje ili izvozi sate,
pročitaj i poštuj [docs/PRAVILA_SATI.md](docs/PRAVILA_SATI.md). Takva izmjena nije gotova bez testa koji pokriva
sekunde, noćnu smjenu, odbijenu smjenu i smjenu koja traje, i bez pokrenutih testova sati.

## Jezik (obavezno)

Sve što čita korisnik (panel, aplikacija, poruke servera, uputstva, bilješke o izdanju, dokumenti u `docs/` i razgovor)
piše se **srpski, ijekavicom**, bez bosanskih, hrvatskih i ekavskih oblika:

| Ne | Da |
| --- | --- |
| historija, povijest | istorija |
| zadnji | poslednji |
| tko, netko, nitko | ko, neko, niko |
| tjedan | sedmica |
| poslužitelj | server |
| tisuća | hiljada |
| izvješće | izvještaj |
| mleko, vreme, posle | mlijeko, vrijeme, poslije |

Test u `src/construction_admin/src/features/help/helpTopics.test.ts` pada na ove oblike u tekstovima i u `docs/`. Nova
riječ s ovog spiska dodaje se i u test.
