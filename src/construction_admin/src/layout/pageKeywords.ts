import { paths } from '../routes/paths';

/**
 * Other words people type when they look for a page, so Ctrl+K finds it by what it does and not only by what
 * the menu calls it ("upload" for the documents page, "advance" for payouts). Matched in both languages.
 */
const KEYWORDS: Record<string, string> = {
  [paths.expiringDocuments]:
    'dokumenti prilozi datoteke otpremi upload pdf viza ljekarski ugovor istek rok važi do podsjetnik oznaka tag documents files attachments expiry visa contract',
  [paths.documentRequests]:
    'zahtjev dokument traži novi radnik paket za provjeru prihvati vrati pasoš request document new worker package check accept return passport',
  [paths.timeQuality]: 'kvalitet evidencije statistika radno vrijeme odjava prijava gps lokacija automatski zatvorene kasna prijava teren ko se ne odjavljuje time quality statistics clock out location auto closed late',
  [paths.audit]: 'revizija trag izmjena ko je otvorio osjetljivo audit trail history who opened sensitive',
  [paths.activity]: 'aktivnost ko je šta radio praćenje prijave odbijeni pokušaji role dnevnik activity who did what sign-ins refused attempts monitoring izvoz lozinka sigurnost export password security',
  [paths.organization]: 'firma poslovne jedinice filijala predstavništvo organizacija logo glavna jedinica company branch business units logo main unit',
  [paths.schedule]: 'raspored planiranje planer smjena zamjena odsutni ekipa potreba kasne nepokriveno kapacitet sedmica schedule planning planner shift replacement crew late uncovered capacity week',
  [paths.bookOverview]: 'knjiga evidencija novac dobit prihod trošak ulaz izlaz book money profit income cost',
  [paths.bookEntries]: 'zapisi unos trošak prihod faktura gorivo izvoz zip knjigovođa entries costs invoice export accountant',
  [paths.bookCategories]: 'kategorije pravila kategorija categories rules',
  [paths.bookReceivables]: 'potraživanja dugovanja ko duguje faktura rok kašnjenje receivables debts overdue invoice',
  [paths.bookPayouts]: 'isplate plate akontacija radnici konačna isplata payouts wages advance pay',
  [paths.bookRecurring]: 'ponavljajući troškovi kirija zakup osiguranje šablon recurring rent lease insurance template',
  [paths.bookSettlement]: 'obračun mjeseca zaključaj paušal satnica marža settlement lock month flat rate hourly margin',
  [paths.bookImport]: 'uvoz excel xlsx tabela stari mjeseci import spreadsheet',
  [paths.bookGuide]: 'kako radi uputstvo vodič evidencija how it works guide',
  [paths.help]: 'uputstva pomoć vodič kako se koristi help guide how to manual',
  [paths.users]: 'nalozi korisnici lozinka uloge mfa drugi faktor accounts users password roles',
  [paths.ledgers]: 'evidencija mjesečne tabele ledger monthly sheets',
};

export function pageKeywords(path: string): string {
  return KEYWORDS[path] ?? '';
}
