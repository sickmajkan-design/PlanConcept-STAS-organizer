import type { User } from '../../api/types';
import {
  canAdministerAccounts,
  canManageAssignments,
  canViewBook,
  canViewDirectory,
  canViewFinanceStatistics,
  isSuperAdmin,
} from '../../auth/authHelpers';
import { paths } from '../../routes/paths';

export type HelpLocale = 'sr' | 'en';
export type HelpGroup = 'documents' | 'money' | 'work' | 'account';

export interface HelpContent {
  title: string;
  /** One or two sentences: what it is for. */
  summary: string;
  /** In order, each one a thing to do. */
  steps: string[];
  /** A worked case from daily practice. */
  example?: string;
  /** Things that are easy to miss. */
  tips: string[];
  /** Other words people may type when they look for it (the palette matches these too). */
  keywords: string[];
}

export interface HelpTopic {
  id: string;
  group: HelpGroup;
  /** The screen the topic is about, so the page can offer to go there. */
  path: string;
  /** Who gets the topic; a topic about a screen someone cannot open is not shown to them. */
  audience: (user: User | null | undefined) => boolean;
  content: Record<HelpLocale, HelpContent>;
}

const everyone = () => true;
const office = (user: User | null | undefined) => canAdministerAccounts(user);
const staff = (user: User | null | undefined) => canViewDirectory(user);
/** The money widgets are for whoever may see the company's money, as amounts or as percentages. */
const moneyView = (user: User | null | undefined) => canViewFinanceStatistics(user);

export const helpGroups: { id: HelpGroup; sr: string; en: string }[] = [
  { id: 'documents', sr: 'Dokumenti', en: 'Documents' },
  { id: 'money', sr: 'Novac', en: 'Money' },
  { id: 'work', sr: 'Rad i organizacija', en: 'Work and organisation' },
  { id: 'account', sr: 'Nalog i sigurnost', en: 'Account and security' },
];

export const helpTopics: HelpTopic[] = [
  {
    id: 'dokumenti-dodavanje',
    group: 'documents',
    path: paths.expiringDocuments,
    audience: staff,
    content: {
      sr: {
        title: 'Dodavanje dokumenata',
        summary:
          'Dokument se vezuje za zapis kojem pripada: zaposlenog, vozilo, alat, gradilište ili smještaj. Može se dodati na kartici zapisa ili sa stranice Dokumenti.',
        steps: [
          'Otvorite zapis (npr. zaposlenog) i na kartici Dokumenti prevucite datoteke u okvir, ili kliknite na okvir i izaberite ih. Na računaru možete zalijepiti i sliku iz međuspremnika (Ctrl+V).',
          'Pri pravljenju novog zaposlenog, vozila, alata, gradilišta ili smještaja obrazac ima odjeljak Dokumenti: dodajte ih odmah, pa se spremaju uz zapis čim se napravi. U brzom unosu Evidencije dugme Dokument vezuje račun uz red koji ukucate.',
          'Ili idite na Dokumenti (Dokumenti na lijevoj traci), kliknite Otpremi i prvo izaberite zapis. Na toj stranici datoteku možete ispustiti bilo gdje; dodavanje se otvara s datotekom već unutra.',
          'Dozvoljeno je do 25 MB po datoteci: PDF, slike (JPG, PNG, WEBP, HEIC), Word, Excel, tekst i CSV. Server provjerava da sadržaj odgovara nazivu i svaku datoteku skenira na viruse prije spremanja.',
          'Više datoteka može odjednom. Svaka ima svoj napredak; ona koja zakaže može se poslati ponovo, a ostale ostaju. Uz svaku datoteku možete izabrati njenu vlastitu vrstu, a ostale prate opštu vrstu iznad.',
          'Naslov (samo za jednu datoteku), napomena i oznake pomažu da dokument kasnije nađete. Datume (Važi do, Čuvati do, podsjetnici) otvorite i popunite samo ako vrijede.',
          'Pritisnite Otpremi. Kad sve prođe, prozor se sam zatvara.',
        ],
        example:
          'Dobili ste skenirani ugovor i skeniranu vizu za radnika Marka. Otvorite Markov karton i prevucite ugovor: vrsta Ugovor, bez datuma. Zatim prevucite vizu: izaberite vrstu Viza ili dozvola boravka, otvorite Datumi i podsjetnici, upišite Važi do 30.06.2027. i podsjetnike 90 i 30 dana. Dokumente s različitim rokovima šaljite odvojeno, jer datumi iz prozora vrijede za sve datoteke koje se šalju zajedno.',
        tips: [
          'Fotografija ne ističe, pa za nju datum isteka nije moguć.',
          'Datoteka koja ne odgovara svom nazivu (npr. program preimenovan u .pdf) se odbija.',
          'Isti dokument se ne dodaje dvaput u istom prozoru; ponovljena datoteka se preskače uz poruku.',
          'Na telefonu umjesto okvira stoje dugmad Izaberi i Slikaj.',
        ],
        keywords: ['upload', 'otpremi', 'prilog', 'datoteka', 'prevuci', 'drag', 'ispusti', 'pdf', 'skeniraj', 'slika', 'prilozi'],
      },
      en: {
        title: 'Adding documents',
        summary:
          'A document belongs to the record it is about: an employee, a vehicle, a tool, a site or an accommodation. Add it on the record\'s card or from the Documents page.',
        steps: [
          'Open the record (an employee, say) and on the Documents card drag files into the box, or click it and choose them. On a computer you can also paste a picture (Ctrl+V).',
          'When making a new employee, vehicle, tool, site or accommodation, the form has a Documents section: add them straight away and they are filed with the record as soon as it is made. In the book\'s quick entry the Document button ties a receipt to the line you type.',
          'Or go to Documents (Documents on the left rail), click Upload and choose the record first. On that page you can drop a file anywhere; the upload opens with the file already in it.',
          'Up to 25 MB per file: PDF, images (JPG, PNG, WEBP, HEIC), Word, Excel, text and CSV. The server checks that the content fits the name and scans every file for viruses before it is stored.',
          'Several files at once. Each has its own progress; one that fails can be sent again and the others stay. Beside each file you can pick its own type; the rest follow the general type above.',
          'The title (one file only), a note and labels help you find it later. Open the dates (Valid until, Keep until, reminders) only if they apply.',
          'Press Upload. When everything has gone through, the window closes on its own.',
        ],
        example:
          'You received a scanned contract and a scanned visa for the worker Marko. Open his record and drag the contract: type Contract, no dates. Then drag the visa: choose the type Visa or permit, open Dates and reminders, enter Valid until 30.06.2027 with reminders at 90 and 30 days. Send documents with different deadlines separately, because the dates in the window apply to all files sent together.',
        tips: [
          'A photograph does not expire, so it cannot have an expiry date.',
          'A file that does not match its name (a program renamed to .pdf) is refused.',
          'The same file is not added twice in one window; a repeat is skipped with a message.',
          'On a phone the box is replaced by the Choose and Take a photo buttons.',
        ],
        keywords: ['upload', 'attach', 'file', 'drag', 'drop', 'pdf', 'scan', 'photo'],
      },
    },
  },
  {
    id: 'dokumenti-trazenje',
    group: 'documents',
    path: paths.expiringDocuments,
    audience: staff,
    content: {
      sr: {
        title: 'Pronalaženje, pregled i preuzimanje dokumenata',
        summary:
          'Stranica Dokumenti pokazuje dokumente cijele firme. Počinje s onima kojima uskoro ističe rok, a pretraga i filteri nalaze sve ostalo.',
        steps: [
          'Otvorite Dokumenti na lijevoj traci. Zadano se vide dokumenti koji ističu u sljedećih 30 dana; promijenite period ili izaberite Sve.',
          'Uključite Prikaži i dokumente bez roka isteka da vidite sve, ne samo one koji ističu.',
          'Upišite riječ u pretragu: traže se naslov, ime datoteke, vlasnik, napomena i oznake. Kad upišete više riječi, sve moraju da se podudaraju.',
          'Sužavajte filterima Zapis (vrsta vlasnika), Vrsta i Oznaka.',
          'Dvoklik na red otvara pregled bez preuzimanja: slike, PDF (stranicu po stranicu u samom panelu), tabele i tekst. Strelica preuzima datoteku.',
          'Dugme ZIP preuzima tačno ono što je trenutno prikazano, razvrstano po vlasniku i vrsti.',
        ],
        example:
          'Tražite sve ljekarske preglede koji ističu do kraja godine: izaberite period Sve, vrstu Ljekarski pregled i sortirajte po Važi do. Zatim kliknite ZIP da cijeli spisak pošaljete ljekaru.',
        tips: [
          'Pretraga radi nad učitanim dokumentima, pa za potpunu pretragu izaberite Sve i uključite dokumente bez roka.',
          'Vrlo dugački PDF prikazuje prvih 40 stranica; preuzimanjem dobijate cijeli.',
          'Ctrl+K pronalazi dokument i po naslovu ili oznaci i odmah ga otvara.',
        ],
        keywords: ['pretraga', 'traži', 'pregled', 'preuzmi', 'zip', 'filter', 'oznaka', 'tag', 'nađi dokument', 'ističe', 'istek'],
      },
      en: {
        title: 'Finding, previewing and downloading documents',
        summary:
          'The Documents page shows the whole company\'s documents. It starts with those expiring soon; search and filters find the rest.',
        steps: [
          'Open Documents on the left rail. By default you see documents expiring in the next 30 days; change the period or choose All.',
          'Switch on Also show documents with no expiry to see everything, not only those that lapse.',
          'Type a word in the search box: the title, file name, owner, note and labels are searched. With several words, all must match.',
          'Narrow with the Record (owner kind), Type and Label filters.',
          'Double-click a row to preview without downloading: images, PDF (page by page inside the panel), tables and text. The arrow downloads the file.',
          'The ZIP button downloads exactly what is shown, filed by owner and type.',
        ],
        example:
          'You want every medical check expiring before the end of the year: choose period All, type Medical check and sort by Valid until. Then click ZIP to send the whole list to the doctor.',
        tips: [
          'Search works on the documents loaded, so for a full search choose All and include documents with no expiry.',
          'A very long PDF shows the first 40 pages; the download is complete.',
          'Ctrl+K finds a document by title or label and opens it straight away.',
        ],
        keywords: ['search', 'find', 'preview', 'download', 'zip', 'filter', 'label', 'tag', 'expiring'],
      },
    },
  },
  {
    id: 'dokumenti-rokovi',
    group: 'documents',
    path: paths.expiringDocuments,
    audience: staff,
    content: {
      sr: {
        title: 'Rokovi važenja i podsjetnici',
        summary:
          'Dokument može imati datum do kojeg važi, rok do kojeg se mora čuvati i vlastite podsjetnike. Tako ništa ne ističe nezapaženo.',
        steps: [
          'Pri dodavanju ili izmjeni dokumenta otvorite Datumi i upišite Važi do.',
          'Ispod toga se pojave Podsjetnici prije isteka: dodajte ponuđene rokove (90, 60, 30, 14 dana) ili upišite svoj broj dana (1 do 365). Najviše pet po dokumentu.',
          'Po potrebi upišite Čuvati do: dokument se ne može obrisati prije tog datuma (npr. zakonski rok čuvanja).',
          'Kad rok stigne, svi administratori dobiju obavještenje Dokument ističe. Onaj ko je dokument dodao vidi dodatak da ga je dodao on.',
          'Kad obnovite dokument (nova viza), promijenite datum Važi do; podsjetnici kreću ispočetka za novi datum.',
        ],
        example:
          'Viza ističe 30.06.2027. Postavite podsjetnike 90 i 30 dana: 1. aprila i 31. maja administratori dobiju obavještenje. Ljekarski pregled istog radnika ima samo podsjetnik od 30 dana.',
        tips: [
          'Svaki rok javlja se jednom. Ako je više rokova prošlo dok niko nije gledao, stiže jedno obavještenje, ne više.',
          'Dokument bez vlastitih podsjetnika ostaje na opštem pravilu (zadano 30 dana).',
          'Lista Dokumenti sortirana po Važi do uvijek pokazuje šta je najhitnije; istekli su označeni crveno.',
        ],
        keywords: ['istek', 'ističe', 'rok', 'važi do', 'čuvati do', 'podsjetnik', 'viza', 'ljekarski', 'obnova', 'obavještenje'],
      },
      en: {
        title: 'Expiry dates and reminders',
        summary:
          'A document can have a valid-until date, a date until which it must be kept, and its own reminders. That way nothing lapses unnoticed.',
        steps: [
          'When adding or editing a document, open Dates and enter Valid until.',
          'Below it Reminders before expiry appear: add the offered times (90, 60, 30, 14 days) or type your own number of days (1 to 365). Five at most per document.',
          'If needed enter Keep until: the document cannot be deleted before that date (a legal retention period, say).',
          'When a time arrives, all administrators get a Document expiring notice. Whoever added the document sees a note that they added it.',
          'When you renew a document (a new visa), change Valid until; the reminders start over for the new date.',
        ],
        example:
          'A visa expires on 30.06.2027. Set reminders at 90 and 30 days: on 1 April and 31 May the administrators are notified. The same worker\'s medical check has only a 30-day reminder.',
        tips: [
          'Each time is announced once. If several passed while nobody looked, one notice arrives, not several.',
          'A document with no reminders of its own stays on the general rule (30 days by default).',
          'The Documents list sorted by Valid until always shows what is most urgent; lapsed ones are marked red.',
        ],
        keywords: ['expiry', 'expires', 'deadline', 'valid until', 'keep until', 'reminder', 'visa', 'medical', 'renew', 'notification'],
      },
    },
  },
  {
    id: 'raspored-oprema',
    group: 'work',
    path: paths.schedule,
    audience: staff,
    content: {
      sr: {
        title: 'Raspored: oprema, slobodno i upozorenja',
        summary:
          'Raspored pokazuje ne samo ko je na kom gradilištu nego i šta je na koga zaduženo: vozila, kofere, aku setove, mjerne setove i setove za kablove.',
        steps: [
          'Otvorite Planiranje, Raspored, prikaz Gradilišta.',
          'Uz naziv gradilišta stoje ikonice s brojem opreme. Pređite mišem preko njih: prozor pokazuje gradilište, radnike s njihovom opremom i šta je slobodno na gradilištu.',
          'Uz svakog radnika pređite preko ikonica opreme da vidite tačne nazive. Narandžasta tačka znači da oprema nije tamo gdje bi trebalo da bude.',
          'Iznad table kliknite na stavku (slobodna oprema, pogrešno gradilište, kod slobodnih i odsutnih) da se istakne ono što se tiče te stavke.',
        ],
        example:
          'Ibrahim je prebačen na drugo gradilište, a kofer K-09 je ostao vezan za prvo. Uz njega stoji narandžasta tačka, a prozor kaže "Vezano za drugo gradilište: Amalienstrasse". Kliknete na stavku Oprema na pogrešnom gradilištu i vidite sve takve slučajeve.',
        tips: [
          'Oprema se prikazuje za dan koji gledate: raniji dan iz evidencije (vodi se od uvođenja ove mogućnosti), kasniji dan prema planiranim promjenama. U odluci o opremi birate od kojeg dana važi; kasniji dan samo zakazuje, a planirane promjene se otkazuju pod tablom desno.',
          'Vrsta setova (aku set, mjerni set, set za kablove) bira se u formi alata, u polju Vrsta u Rasporedu. Kofer se prepoznaje sam.',
          'Oprema koja ne pripada nijednoj osobi ni gradilištu stoji u kartici Slobodna oprema.',
          'Kad radnika oslobodite s gradilišta, Raspored pita šta s njegovom opremom: ostaje kod njega, predaje se drugome ili ide u skladište. Za slobodnog ili odsutnog radnika koji drži opremu stoji dugme Odluči o opremi. Ništa se ne mijenja samo od sebe.',
          'Danas uz radnika stoje sat i pin. Sat: zeleno prijavljen, narandžasto kasni (15 minuta poslije početka smjene gradilišta), sivo još nije prijavljen. Pin: zeleno je do 100 m od gradilišta, crveno dalje. Pređite mišem za detalje; stavke Kasne i Nisu na gradilištu iznad table istaknu one o kojima je riječ.',
        ],
        keywords: ['raspored', 'oprema', 'vozilo', 'kofer', 'aku set', 'mjerni set', 'slobodno', 'zaduženo'],
      },
      en: {
        title: 'Schedule: equipment, free and warnings',
        summary:
          'The Schedule shows not only who is on which site but also what is assigned to whom: vehicles, tool cases, battery sets, measuring sets and cable sets.',
        steps: [
          'Open Planning, Schedule, the Sites view.',
          'Beside a site name are icons with the number of equipment. Point at them: the card shows the site, the workers with their equipment and what is free on the site.',
          'Beside each worker point at the equipment icons to see exact names. An orange dot means the equipment is not where it should be.',
          'Above the board click an item (free equipment, wrong site, with free and absent workers) to highlight what concerns it.',
        ],
        example:
          'Ibrahim was moved to another site, but tool case K-09 stayed tied to the first. An orange dot stands beside him and the card says "Tied to another site: Amalienstrasse". Click the item Equipment on the wrong site and you see every such case.',
        tips: [
          'Equipment is shown for the day you look at: an earlier day from the history (kept since this feature arrived), a later day with the planned changes applied. In the equipment decision you pick the day it takes effect; a later day only plans it, and planned changes can be cancelled below the board on the right.',
          'The kind of sets (battery set, measuring set, cable set) is chosen in the tool form, in the field Kind on the Schedule. A tool case is recognised by itself.',
          'Equipment that belongs to no person and no site is in the card Free equipment.',
          'When you free a worker from a site, the Schedule asks what to do with their equipment: it stays with them, goes to someone else, or goes to the store. For a free or absent worker who holds equipment there is the button Decide about equipment. Nothing changes by itself.',
          'Today a clock and a pin stand next to each worker. Clock: green clocked in, orange late (15 minutes after the site\'s shift start), grey not clocked in yet. Pin: green within 100 m of the site, red further away. Hover for the details; the pills Late and Not on the site above the board highlight who they are about.',
        ],
        keywords: ['schedule', 'equipment', 'vehicle', 'tool case', 'battery set', 'measuring set', 'free', 'assigned'],
      },
    },
  },
  {
    id: 'raspored-planer',
    group: 'work',
    path: paths.schedule,
    audience: staff,
    content: {
      sr: {
        title: 'Planer: šta traži odluku, sedmica i kapacitet',
        summary:
          'Planer je prva kartica Rasporeda. Na jednom mjestu pokazuje šta danas traži odluku, kako stoji sedmica po gradilištima i hoće li ljudi biti dovoljni za sljedećih osam sedmica.',
        steps: [
          'Otvorite Planiranje, Raspored, karticu Planer.',
          'Danas: brojke na vrhu, lista Treba odluku i gradilišta s ljudima. Dugme uz stavku otvara isti prozor koji Raspored već ima: Nađi zamjenu, Otvori radnika, Pogledaj na tabli.',
          'Sedmica: ljudi naspram potreba po gradilištu i danu. Pritisnite dan da ga otvorite u kartici Danas.',
          'Ekipe: imenovane grupe radnika. Napravite ekipu, pa je dugmetom Stavi na gradilište rasporedite sve odjednom, za izabrane dane.',
          'Kapacitet: potrebe projekata naspram ljudi koji nisu na odsustvu, osam sedmica unaprijed. Ispod je računica Šta ako dobijemo novi projekat.',
          'Sati: planirani sati svakog gradilišta naspram prijavljenih, za sedmicu ili mjesec.',
        ],
        example:
          'Dobijete upit za montažu s 6 električara od 15. decembra. U Kapacitetu izaberete Električar, 6 ljudi, od 15.12., 12 sedmica, i vidite da fale najviše 2, u sedmici od 15.12. Ništa se ne snima u raspored.',
        tips: [
          'Raspored se i dalje otvara na kartici Gradilišta. Ako želite da se otvara na Planeru, u meniju Više izaberite Uvijek otvori Raspored na kartici „Planer“. Izbor važi samo u ovom pregledniku i može se poništiti istim menijem.',
          'U Kapacitetu odsustva ljudi smanjuju broj dostupnih, a projekti bez unesenih potreba se ne računaju. Zato prvo unesite potrebe po vještinama u kartici Potreba.',
          'U Sedmici dugme Kopiraj drugu sedmicu prepisuje raspored druge sedmice na prikazanu, a Šabloni čuvaju sedmicu da se kasnije stavi na bilo koju drugu. Prije upisa dijalog kaže koliko će dana biti upisano i šta je preskočeno (već zauzeto, odsustvo, završeno gradilište). Upisuju se samo slobodni dani i može se poništiti.',
          'Radnik je u najviše jednoj ekipi. Vozila i alat idu uz radnika kad se premjesti, kao i inače. Ekipe i šablone vode voditelji projekata i iznad; poslovođa ograničen na jedinicu ih ne vidi.',
          'Iznad dana u Danas stoji Objavi raspored. Prije objave dijalog provjerava dan: dvostruko raspoređena osoba zaustavlja objavu, a nepokrivena mjesta, sukobi i problemi s opremom su upozorenja. Objava ne mijenja raspored (on je na snazi čim se upiše): svako ko je tog dana raspoređen, a nije na odsustvu, dobije obavijest gdje ide i kad počinje smjena, a Planer pokazuje kad je dan objavljen i koliko je ljudi obaviješteno. Objaviti se može danas i do 90 dana unaprijed.',
          'Uz stavku Čeka potvrdu na listi Treba odluku stoji Podsjeti: radnici koji nisu potvrdili raspoređivanje za taj dan dobiju obavijest.',
          'Svaka izmjena u Planeru koja piše u raspored može se poništiti odmah, ostale kartice ostaju kakve jesu.',
        ],
        keywords: ['planer', 'raspored', 'danas', 'kasne', 'nepokriveno', 'zamjena', 'kapacitet', 'sedmica', 'šta ako', 'novi projekat'],
      },
      en: {
        title: 'Planner: what needs a decision, the week and capacity',
        summary:
          'The Planner is the first tab of the Schedule. In one place it shows what needs a decision today, how the week stands per site, and whether the people will last for the next eight weeks.',
        steps: [
          'Open Planning, Schedule, the Planner tab.',
          'Today: the figures at the top, the list Needs a decision and the sites with their people. The button beside an item opens a dialog the Schedule already has: Find a stand-in, open the worker, look on the board.',
          'Week: people against needs per site and day. Press a day to open it in Today.',
          'Crews: named groups of workers. Make a crew, then put all of it on a site at once with Put on a site, for the days you choose.',
          'Capacity: the needs of the projects against the people who are not on leave, eight weeks ahead. Below it is the calculation What if we take a new project.',
          'Hours: the planned hours of each site against the reported ones, for a week or a month.',
        ],
        example:
          'You get an enquiry for an installation with 6 electricians from 15 December. In Capacity you pick Electrician, 6 people, from 15.12., 12 weeks, and see that up to 2 are missing, worst in the week of 15.12. Nothing is saved in the schedule.',
        tips: [
          'The Schedule still opens on the Sites tab. If you want it to open on the Planner, choose Always open the Schedule on “Planner” in the More menu. The choice applies to this browser only and can be undone from the same menu.',
          'In Capacity, people on leave reduce who is available, and projects without needs entered are not counted. Enter the needs per skill in the Needs tab first.',
          'In Week the button Copy another week writes the schedule of another week onto the one shown, and Templates keep a week to be put on any other later. Before writing, the dialog says how many days will be filled and what is left out (already taken, leave, finished site). Only free days are filled and it can be undone.',
          'A worker is in one crew at most. Vehicles and tools follow a worker who is moved, as usual. Crews and templates are kept by project managers and above; a foreman limited to a unit does not see them.',
          'Above the day in Today there is Publish the schedule. Before publishing, the dialog checks the day: a person posted twice stops it, while uncovered places, conflicts and equipment problems are warnings. Publishing does not change the schedule (it is live as soon as it is written): everybody posted that day who is not on leave is told where they go and when the shift starts, and the Planner shows when the day was published and how many people were told. A day can be published from today up to 90 days ahead.',
          'Beside the item Awaiting confirmation in the list Needs a decision there is Remind: workers who have not confirmed their posting for that day get a notice.',
          'Every change the Planner writes to the schedule can be undone at once; the other tabs stay as they are.',
        ],
        keywords: ['planner', 'schedule', 'today', 'late', 'uncovered', 'stand-in', 'capacity', 'week', 'what if', 'new project'],
      },
    },
  },
  {
    id: 'kooperanti',
    group: 'work',
    path: paths.employeeNew,
    audience: staff,
    content: {
      sr: {
        title: 'Kooperanti: unos i oznaka',
        summary:
          'Kooperant radi po ugovoru za drugu firmu, ali je u platformi radnik. Vidi se po ljubičastoj boji i oznaci Kooperant na svakom mjestu gdje se pojavljuje.',
        steps: [
          'Otvorite Ljudi, Zaposleni, Dodaj zaposlenog i u polju Vrsta izaberite Kooperant.',
          'Upišite ime, prezime, radno mjesto, telefon i e-mail, firmu za koju radi i poslovnu jedinicu s kojom sarađuje. Sve to je obavezno.',
          'Upišite početak angažmana, a kraj samo ako je poznat; prazan kraj znači do daljnjeg.',
          'Sačuvajte, pa kooperanta rasporedite na gradilište kao i svakog radnika.',
        ],
        example:
          'Kenan radi za firmu Zidar d.o.o. i sarađuje s jedinicom Sjever. U listi zaposlenih, u Rasporedu, na mapi, u radnom vremenu, Excel izvozima i u Android aplikaciji stoji uz njegovo ime ljubičasta oznaka Kooperant.',
        tips: [
          'Kooperant je uvijek radnik u hijerarhiji: ne može dobiti višu ulogu naloga ni viši rang na organizacionoj šemi.',
          'Kada angažman istekne, status prelazi na Raskinut ugovor, nalog za prijavu se gasi, a sati i troškovi ostaju. Za produženje upišite novi kraj, vratite status na Aktivan i ponovo uključite nalog.',
          'Kod kooperanata unesenih prije ove izmjene firma je prazna i treba je dopisati.',
        ],
        keywords: ['kooperant', 'podizvođač', 'ugovor', 'firma', 'angažman', 'ljubičasta', 'vanjski radnik'],
      },
      en: {
        title: 'Subcontractors: entering and marking them',
        summary:
          'A subcontractor works under a contract for another firm, but is a worker in the platform. They are shown in purple, with the label Subcontractor, everywhere they appear.',
        steps: [
          'Open People, Employees, Add employee and in the Type field choose Subcontractor.',
          'Enter first name, last name, position, phone and email, the firm they work for and the business unit they work with. All of these are required.',
          'Enter the start of the engagement, and the end only if it is known; an empty end means until further notice.',
          'Save, then assign the subcontractor to a site like any worker.',
        ],
        example:
          'Kenan works for the firm Zidar d.o.o. and works with the North unit. In the employee list, the Schedule, the map, working hours, Excel exports and the Android app the purple label Subcontractor stands beside his name.',
        tips: [
          'A subcontractor is always a worker in the hierarchy: no higher account role and no higher rank on the org chart.',
          'When the engagement ends, the status changes to Contract terminated, the sign-in is switched off, and hours and costs stay. To extend, enter a new end, set the status back to Active and switch the account on again.',
          'For subcontractors entered before this change the firm is empty and has to be filled in.',
        ],
        keywords: ['subcontractor', 'contractor', 'contract', 'firm', 'engagement', 'purple', 'external worker'],
      },
    },
  },
  {
    id: 'dokumenti-dijeljenje',
    group: 'documents',
    path: paths.employees,
    audience: office,
    content: {
      sr: {
        title: 'Dijeljenje dokumenata s radnikom',
        summary:
          'Radnik u aplikaciji vidi samo ono što uprava podijeli s njim. Zadano se ništa ne dijeli.',
        steps: [
          'Otvorite zaposlenog ili vozilo i na kartici Dokumenti kliknite ikonicu oka uz dokument koji želite podijeliti.',
          'Za više dokumenata odjednom izaberite Podijeli sve; isto tako se dijeljenje može povući.',
          'Radnik podijeljeni dokument vidi u aplikaciji, na ekranu Moji dokumenti (izbornik Više). Dokumente vozila koje mu je zaduženo vidi i vozač.',
          'Da biste povukli pristup, ponovo kliknite oko. Dokument nestaje iz aplikacije osobe.',
        ],
        example:
          'Markova radna dozvola je na njegovom kartonu. Kliknite oko uz nju i Marko je odmah vidi na telefonu, pa je ne mora tražiti od kancelarije. Njegov ljekarski nalaz ostaje nepodijeljen.',
        tips: [
          'Dijeliti se mogu samo dokumenti uz zaposlenog ili vozilo.',
          'Kad uprava prihvati dokument koji je osoba poslala na zahtjev, on se sam stavlja na karton i dijeli s njom.',
          'Kad neko osim same osobe otvori ljekarski pregled, lični dokument ili vizu, to ostaje upisano u reviziji.',
        ],
        keywords: ['dijeli', 'podijeli', 'oko', 'moji dokumenti', 'radnik vidi', 'aplikacija', 'vidljivo', 'privatnost'],
      },
      en: {
        title: 'Sharing documents with a worker',
        summary:
          'In the app a worker sees only what the office shares with them. By default nothing is shared.',
        steps: [
          'Open the employee or vehicle and on the Documents card click the eye icon beside the document you want to share.',
          'For several at once choose Share all; sharing can be taken back the same way.',
          'The worker sees a shared document in the app, on the My documents screen (More menu). The driver also sees the documents of the vehicle assigned to them.',
          'To take access back, click the eye again. The document disappears from the person\'s app.',
        ],
        example:
          'Marko\'s work permit is on his record. Click the eye beside it and Marko sees it on his phone at once, so he need not ask the office. His medical report stays unshared.',
        tips: [
          'Only documents on an employee or a vehicle can be shared.',
          'When the office accepts a document the person sent on request, it is filed on the record and shared with them automatically.',
          'When anyone other than the person opens a medical check, an ID or a visa, it stays recorded in the audit.',
        ],
        keywords: ['share', 'eye', 'my documents', 'worker sees', 'app', 'visible', 'privacy'],
      },
    },
  },
  {
    id: 'dokumenti-brisanje',
    group: 'documents',
    path: paths.expiringDocuments,
    audience: office,
    content: {
      sr: {
        title: 'Brisanje dokumenata i čišćenje servera',
        summary:
          'Dokument koji više nije potreban briše se zauvijek: i datoteka na serveru i zapis. Više njih se bira odjednom, a Super Admin čisti i ono što je ostalo iza obrisanih zapisa.',
        steps: [
          'Otvorite Dokumenti. Suzite listu pretragom i filterima (zapis, vrsta, oznaka) i izaberite period Sve, pa uključite Prikaži i dokumente bez roka isteka.',
          'Označite dokumente koje brišete kvačicom u prvom stupcu. Kvačica u zaglavlju bira sve prikazane. Dokument kojem traje rok čuvanja, i dokument knjige troškova ili potpisanog sata, ne može se izabrati.',
          'Iznad liste piše koliko je izabrano i koliko to zauzima. Pritisnite Obriši izabrano zauvijek i potvrdite.',
          'Server briše datoteke i zapise bez traga i javi koliko je oslobođeno. Ovo se ne može poništiti.',
          'Super Admin: na stranici Trag izmjena, na kartici Prostor na serveru, dugme Očisti pokazuje ostatke: datoteke bez zapisa, dokumente obrisanih zaposlenika, projekata i vozila, i tragove obrisanih dokumenata. Svaka vrsta se briše posebno, uz potvrdu.',
        ],
        example:
          'Završen je projekat i njegovi stari skenovi više ne trebaju. U Dokumentima izaberite zapis Projekat i naziv projekta, označite sve prikazano, pritisnite Obriši izabrano zauvijek. Ako je neki od njih pod rokom čuvanja do 2030, ostaje, a poruka kaže koliko ih je ostalo.',
        tips: [
          'Dokument obrisan pojedinačno (korpa na redu) takođe gubi datoteku sa servera; razlika je samo što mu u bazi ostaje mali trag da je postojao. Grupno brisanje i čišćenje tragova uklanjaju i taj trag.',
          'Kopije za slučaj kvara čuvaju obrisani dokument još do 14 dana, dok se ne obnove. To je namjerno: kopija služi da se vrati stanje poslije greške.',
          'Slike Docker-a (stara izdanja aplikacije) čiste se na samom serveru, ne iz panela; vidi docs/SECURITY.md, odjeljak Cleaning the server.',
        ],
        keywords: ['brisanje', 'obrisi', 'obriši', 'zauvijek', 'ocisti', 'očisti', 'server', 'prostor', 'disk', 'dokumenti', 'grupno', 'vise odjednom'],
      },
      en: {
        title: 'Deleting documents and cleaning the server',
        summary:
          'A document that is no longer needed is deleted for good: the file on the server and the record. Several can be picked at once, and the Super Admin also cleans what was left behind by deleted records.',
        steps: [
          'Open Documents. Narrow the list with the search and filters (record, type, label), choose the period All, and switch on Also show documents without an expiry date.',
          'Tick the documents to delete in the first column. The box in the header picks everything shown. A document still under a retention date, and a document of the book of costs or a signed timesheet, cannot be picked.',
          'Above the list it says how many are picked and how much they take. Press Delete selected for good and confirm.',
          'The server deletes the files and the records without a trace and says how much it freed. This cannot be undone.',
          'Super Admin: on the Audit trail page, on the Server disk space card, the Clean up button shows what was left behind: files with no record, documents of deleted employees, projects and vehicles, and the traces of deleted documents. Each kind is deleted on its own, after a confirmation.',
        ],
        example:
          'A project is finished and its old scans are no longer needed. In Documents choose the record Project and the project name, tick everything shown, press Delete selected for good. If one of them is under a retention date to 2030 it stays, and the message says how many were kept.',
        tips: [
          'A document deleted one by one (the bin on its row) also loses its file on the server; the only difference is that a small trace in the database says it existed. Bulk delete and the clean-up of traces remove that trace too.',
          'The safety copies keep a deleted document for up to 14 days, until they are replaced. That is on purpose: a copy is there to bring the state back after a mistake.',
          'Docker images (old releases of the application) are cleaned on the server itself, not from the panel; see docs/SECURITY.md, section Cleaning the server.',
        ],
        keywords: ['delete', 'remove', 'for good', 'permanently', 'clean', 'cleanup', 'server', 'space', 'disk', 'documents', 'bulk', 'several'],
      },
    },
  },
  {
    id: 'widgeti-server',
    group: 'account',
    path: paths.home,
    audience: (user) => isSuperAdmin(user),
    content: {
      sr: {
        title: 'Widgeti: server',
        summary: 'Četiri widgeta za Super Admina koji prate server s početne stranice: stanje, procesor, memorija i disk, rezervne kopije te prijave i greške.',
        steps: [
          'Stanje servera. Jedna rečenica o tome da li je server u redu, uz ono što može da padne. Kako se računa: Rečenica dolazi s iste liste upozorenja kao stranica Stanje servera (pun disk, server nije dostupan, nema noćne kopije, antivirus ne radi, poruke se ne šalju, certifikat ističe). Tačke pokazuju bazu, antivirus i red poruka. Dostupnost je koliko je aplikacija radila u poslednjih 30 dana, po otkucajima koje sama upisuje svakog minuta.',
          'Procesor, memorija i disk. Tri prstena koji pokazuju šta se puni. Kako se računa: Procesor je opterećenje u poslednjem minutu po jezgru (100% znači da su sva jezgra zauzeta); memorija je zauzeta memorija računara; disk je zauzeti prostor. Žuto i crveno se javljaju kad se približi granici, a disk ima i granice upozorenja koje važe za obavještenje o punom disku.',
          'Rezervne kopije. Da se vidi bez otvaranja stranice da li kopije rade. Kako se računa: Poslednja kopija je najnovija na serveru (crveno kad je starija od 36 sati); izvan servera znači da postoji provjerena kopija na drugom mjestu; vraćanje je poslednja uspješna probna rekonstrukcija, koja se radi sama svake nedjelje.',
          'Prijave i greške servera. Napadi i kvarovi na jednom mjestu. Kako se računa: Neuspjele prijave su pokušaji prijave u poslednja 24 sata (pogrešna lozinka, nepoznat nalog, zaključan nalog, pogrešan kod druge provjere); blokirane SSH adrese su one koje fail2ban trenutno drži; greške danas su neočekivane greške servera od ponoći. Detalji su na stranici Stanje servera.',
        ],
        example: 'Na početnoj stranici vidite žutu tačku na rezervnim kopijama: poslednja je stara dva dana. Pritisak na „Otvori stanje servera“ pokazuje zašto.',
        tips: ['Widgeti se dodaju na „Dodaj widget“ i vide ih samo Super Admini. Osvježavaju se sami.', 'Ako ne vidite podatke o kopijama ili SSH-u, skript na serveru još nije javio stanje.'],
        keywords: ['server', 'widget', 'disk', 'memorija', 'kopije', 'prijave', 'greške', 'procesor'],
      },
      en: {
        title: 'Widgets: server',
        summary: 'Four widgets for the Super Admin that watch the server from the home page: status, processor, memory and disk, backups, and sign-ins and errors.',
        steps: [
          'Server status. One sentence on whether the server is all right, with what can be down. How it is counted: The sentence comes from the same list of notices as the Server status page (full disk, server unavailable, no nightly backup, antivirus not working, messages not going out, certificate running out). The dots show the database, the antivirus and the message queue. Availability is how much of the last 30 days the application was running, by the heartbeats it writes itself every minute.',
          'Processor, memory and disk. Three rings that show what is filling up. How it is counted: Processor is the load of the last minute per core (100% means all cores are busy); memory is the machine\'s memory in use; disk is the space in use. Yellow and red appear as a limit nears, and the disk has the same limits as the full-disk notice.',
          'Backups. To see without opening the page whether backups are working. How it is counted: The last backup is the newest one on the server (red when older than 36 hours); off the server means a verified copy exists elsewhere; the restore is the last successful rehearsal, which runs by itself every Sunday.',
          'Server sign-ins and errors. Attacks and faults in one place. How it is counted: Failed sign-ins are sign-in attempts in the last 24 hours (wrong password, unknown account, locked account, wrong second-step code); blocked SSH addresses are those fail2ban holds right now; errors today are unexpected server errors since midnight. The detail is on the Server status page.',
        ],
        example: 'On the home page you see a yellow dot on Backups: the last one is two days old. Pressing "Open server status" shows why.',
        tips: ['Add the widgets with "Add widget"; only Super Admins see them. They refresh by themselves.', 'If the backups or SSH figures are missing, the script on the server has not reported yet.'],
        keywords: ['server', 'widget', 'disk', 'memory', 'backups', 'sign-ins', 'errors', 'processor'],
      },
    },
  },
  {
    id: 'kvalitet-evidencije',
    group: 'work',
    path: paths.timeQuality,
    audience: (user) => canManageAssignments(user) || user?.role === 'Foreman' || user?.role === 'ProjectManager',
    content: {
      sr: {
        title: 'Kvalitet evidencije sati',
        summary: 'Pokazuje ko se prijavljuje i odjavljuje kako treba: smjene koje je zatvorila kancelarija, odjave bez lokacije, preduge i prekratke smjene. Ne mijenja nijedan sat.',
        steps: [
          'Otvorite Kvalitet evidencije u grupi sa Radnim vremenom, ili kroz Ctrl+K.',
          'Izaberite period: 7, 30 ili 90 dana.',
          'Gore su kartice za cijelu firmu, ispod radnici kojima treba pažnja i tabela po gradilištima.',
          'Kliknite na ime radnika: vidite njegove smjene sa oznakama i ranije poruke.',
          'Dugme Pošalji radniku (Skreni pažnju) šalje poruku u aplikaciju; tekst možete izmijeniti prije slanja.',
          'Poslovođa vidi samo gradilišta na kojima je raspoređen i može poslati poruku samo radniku sa svog gradilišta.',
        ],
        example: 'Radnik ima sedam smjena koje je zatvorila kancelarija: razgovarajte sa njim i podsjetite ga da se odjavi kad završi posao.',
        tips: [
          'Gdje podatak ne postoji piše „—“ ili „premalo podataka“. „Odjava u krugu“ se pojavi čim gradilište dobije koordinate, a „kasna prijava“ čim dobije početak smjene.',
          'Odjava bez lokacije je rupa u podacima, ne dokaz da je radnik pogriješio.',
          'Odbijene smjene nisu uračunate; smjena pripada danu u kojem je počela.',
        ],
        keywords: ['kvalitet', 'evidencija', 'statistika', 'odjava', 'prijava', 'lokacija', 'gps', 'automatski zatvorene', 'kasna prijava'],
      },
      en: {
        title: 'Clocking quality',
        summary: 'Shows who clocks in and out properly: shifts closed by the system, clock-outs without location, very long and very short shifts. It changes no hours.',
        steps: [
          'Open Clocking quality in the Work time group, or through Ctrl+K.',
          'Choose a period: 7, 30 or 90 days.',
          'Cards for the whole company are on top, then the workers who need attention and a table by site.',
          'Click a worker’s name: you see their shifts with tags and earlier messages.',
          'The Send to worker (Draw attention) button sends a message to the app; you can edit the text first.',
          'A foreman sees only the sites they are posted to and can message only a worker from their own site.',
        ],
        example: 'A worker has seven shifts closed by the system: talk to them and remind them to clock out when the work is done.',
        tips: [
          'Where the data does not exist it says “—” or “not enough data”. “Clock-out on site” appears once a site has coordinates, and “late clock-in” once it has a shift start.',
          'A clock-out without location is a gap in the data, not proof of a mistake.',
          'Rejected shifts are not counted; a shift belongs to the day it started.',
        ],
        keywords: ['quality', 'clocking', 'statistics', 'clock out', 'clock in', 'location', 'gps', 'auto closed', 'late'],
      },
    },
  },
  {
    id: 'aktivnost',
    group: 'account',
    path: paths.activity,
    audience: (user) => isSuperAdmin(user),
    content: {
      sr: {
        title: 'Aktivnost: ko je šta radio',
        summary: 'Na jednom mjestu prijave, izmjene i odbijeni pokušaji, po ulozi, osobi i periodu. Vidi je samo Super Admin.',
        steps: [
          'Otvorite Aktivnost u grupi Super admin ili kroz Ctrl+K.',
          'Izaberite ulogu i period. Dugme Dnevnik uz osobu prikazuje samo njene zapise.',
          'Dnevnik niže prijave, izmjene, otvorene osjetljive dokumente i odbijene pokušaje, od najnovijeg.',
          'Odbijeni pokušaji pokazuju šta je neko pokušao, a nije smio, zašto je odbijen i koliko puta. Zapisi stariji od ove mogućnosti nemaju razlog.',
          'Upozorenje se pojavi kad ima deset ili više odbijenih pokušaja u deset minuta koji liče na isprobavanje: pokušaj izmjene ili brisanja, traženje određenog ili tuđeg zapisa, čitanje osjetljivih dijelova (korisnici, knjige, Evidencija, sistem) ili mnogo različitih dijelova sistema. Kad ekran samo iznova traži iste spiskove na koje nalog nema pravo, to ostaje u dnevniku, ali bez upozorenja. Sistem ništa sam ne ograničava; ako treba, nalog uredite u Korisničkim nalozima.',
        ],
        example: 'Želite znati šta su poslovođe radile ove sedmice: Uloga Poslovođa, period poslednjih 7 dana, pa Dnevnik.',
        tips: [
          'Odbijen pokušaj ne znači zlu namjeru: može nastati zbog starog linka ili ekrana koji traži nešto što uloga nema.',
          'Prijave i odbijeni pokušaji se čuvaju 12 mjeseci, izmjene trajno (vrijednosti su u Tragu izmjena).',
          'U dnevniku su i izvozi u Excel ili ZIP, a odbijenim pokušajem se računa i otvaranje tuđeg zapisa na koji server odgovori sa „nije pronađeno“.',
          'Obavještenja (deset odbijenih pokušaja, promjena prava, postavljena tuđa lozinka) stižu Super adminima u roku od pet minuta; uključuju se u Stanju servera.',
          'Radnike treba unaprijed obavijestiti da se aktivnost bilježi.',
        ],
        keywords: ['aktivnost', 'izvoz', 'lozinka', 'obavještenje', 'sigurnost', 'ko je šta radio', 'praćenje', 'odbijeno', 'pokušaj', 'uloga', 'rola', 'dnevnik', 'nadzor'],
      },
      en: {
        title: 'Activity: who did what',
        summary: 'Sign-ins, changes and refused attempts in one place, by role, person and period. Only a Super Admin sees it.',
        steps: [
          'Open Activity in the Super admin group, or through Ctrl+K.',
          'Choose a role and a period. The Journal button beside a person shows only their entries.',
          'The journal lists sign-ins, changes, opened sensitive documents and refused attempts, newest first.',
          'Refused attempts show what somebody tried without being allowed, and how many times.',
          'A warning appears when there are ten or more refused attempts within ten minutes that look like somebody trying things: an attempt to change or delete something, asking for a particular or foreign record, reading sensitive areas (users, ledgers, Evidencija, system), or many different parts of the system. A screen asking again and again for the same lists the account may not read is still in the journal, without a warning. Nothing is restricted automatically; change the account under User accounts if needed.',
        ],
        example: 'To see what foremen did this week: role Foreman, last 7 days, then Journal.',
        tips: [
          'A refused attempt does not mean bad intent: an old link or a screen asking for something the role lacks causes one too.',
          'Sign-ins and refused attempts are kept for 12 months, changes for good (the values are in the audit trail).',
          'The journal also shows Excel and ZIP exports, and opening somebody else’s record, which the server answers with “not found”, counts as a refused attempt.',
          'Notices (ten refused attempts, rights changed, a password set for somebody else) reach the Super Admins within five minutes; switch them under Server status.',
          'Staff should be told beforehand that activity is recorded.',
        ],
        keywords: ['activity', 'export', 'password', 'notice', 'security', 'who did what', 'monitoring', 'refused', 'attempt', 'role', 'journal'],
      },
    },
  },
  {
    id: 'server-stanje',
    group: 'account',
    path: paths.system,
    audience: (user) => isSuperAdmin(user),
    content: {
      sr: {
        title: 'Stanje servera',
        summary:
          'Jedna stranica koja pokazuje šta se trenutno dešava sa serverom: računar, aplikacija, baza i servisi. Osvježava se sama svakih 30 sekundi. Vidi je samo Super Admin.',
        steps: [
          'Raspored: gore je jedna rečenica o stanju s oznakama za bazu, antivirus, red poruka i sigurnost, pa četiri pločice (procesor, memorija, disk, dostupnost). Ispod su grafikon i rezervne kopije, kontejneri i izdanja, sigurnost, certifikat i obavještenja; tehnički detalji su na dnu.',
          'Otvorite je kroz Ctrl+K (upišite server) ili dugmetom Stanje servera na kartici Prostor na serveru.',
          'Na vrhu piše Sve je u redu, ili spisak onoga što traži pažnju (disk, memorija, opterećenje, veze prema bazi, antivirus, poruke koje se ne šalju).',
          'Računar: koliko radi bez prekida, opterećenje u posljednjih 1, 5 i 15 minuta prema broju jezgara, slobodna memorija i swap.',
          'Aplikacija: verzija, kada je pokrenuta, memorija procesa i broj niti. Poslije svakog izdanja vidite novu verziju i novo vrijeme pokretanja.',
          'Baza: veličina, broj veza prema granici, koliko se čitanja služi iz memorije i najveće tabele.',
          'Servisi: antivirus, gdje se čuvaju datoteke, broj dokumenata i red poruka (e-pošta i obavještenja koja čekaju ili su odbačena).',
          'Dugme Očisti na kartici prostora otvara čišćenje servera (datoteke bez zapisa, dokumenti obrisanih zapisa, tragovi).',
          'Sigurnost servera: osnovne zaštite računara koje skript na serveru čita na 5 minuta (zakrpe jednom na sat). Zeleno je u redu, žuto traži radnju, sivo je samo informacija. Ispod svakog žutog reda piše šta se kuca na serveru. Oprez: prije isključivanja prijave lozinkom provjerite da vam radi prijava ključem, inače se zaključavate izvan servera. Zakrpe i restart radite u mirno vrijeme.',
          'Opterećenje, 7 dana: tri grafikona po satima za poslednju nedelju: procesor (opterećenje po jezgru, 100% znači da su sva jezgra zauzeta), memorija i disk u upotrebi, s isprekidanom linijom upozorenja. Prevucite prstom ili mišem preko grafikona da pročitate vrijednost za taj sat. Uz disk piše koliko dnevno raste i za koliko dana bi se napunio, ako raste; čišćenje Docker slika svake noći tu procjenu blago smanjuje. Grafikoni se pune tek od uključivanja skripta, pa u početku ima malo podataka.',
          'Izdanja: poslednjih pet izdanja koja su radila na serveru (kratak kod izdanja i vrijeme). Ako novo izdanje ne radi kako treba, uz starije kliknite Kopiraj komandu, otvorite server (PowerShell, ssh) i nalijepite je. Skript prvo pravi rezervnu kopiju, pa vraća samo api i admin; aplikacija je nedostupna oko pola minuta. Povratak na najnovije: rollback.sh latest. Podaci upisani novim izdanjem ostaju, a ako je baza dobila nove izmjene, kartica upozori da je povratak siguran samo kad su to bila dodavanja.',
          'Dnevnik grešaka: neočekivane greške servera iz poslednjih 7 dana, grupisane po vrsti (tip greške, mesto u kodu, adresa), s brojem za danas i za nedelju, vremenom poslednje pojave i izdanjem od kog se javlja. Ako se isti red pojavi odmah poslije novog izdanja, greška dolazi iz tog izdanja. Poruke i lični podaci se ne čuvaju; zapisi se brišu poslije 30 dana.',
          'Pokušaji prijave: neuspjele prijave u poslednjih 7 dana po danima i razlogu (nepoznat nalog, pogrešna lozinka, zaključan nalog, pogrešan kod druge provjere), adrese s kojih se pokušavalo (broj pokušaja i broj različitih naloga; žuta oznaka znači da je adresa probala tri ili više naloga, što liči na pogađanje, a ne na zaboravljenu lozinku) i nalozi na kojima se pokušavalo. Imenuju se samo nalozi koji postoje. Ispod je stanje fail2ban-a na SSH vratima servera: koliko je adresa blokirano sada, koliko ukupno i koje su. Ako kartica kaže da server još nije javio stanje, skript na serveru treba osvježiti (vidi dokumentaciju).',
          'HTTPS certifikat: do kada važi i ko ga je izdao. Server ga obnavlja sam; upozorenje se javlja kad je do isteka manje od 14 dana (žuto), a manje od 7 dana ili istekao je crveno. Datum čita isti skript na serveru kao i Docker, pa kartica nema podataka dok se taj skript ne uključi.',
          'Docker i izdanja: kontejneri (api, admin, baza, antivirus, kopije, proxy) sa verzijom i stanjem, broj slika i koliko se može osloboditi, i poslednje noćno čišćenje. Podatke upisuje skript na serveru na svakih 5 minuta; ako kartica kaže da se server još ne javlja, skript treba uključiti jednom naredbom (docs/UPUTSTVO_CISCENJE_SERVERA.md).',
          'Obavještenja o serveru: za svaku vrstu problema (pun disk, server nije bio dostupan, nema noćne kopije, antivirus ne radi, poruke se ne šalju) uključite e-poštu, push ili oboje. Server provjerava svakih nekoliko minuta i isti problem ponavlja najviše na svakih 6 sati. Dugme Pošalji probno obavještenje šalje po jedno obavještenje vama.',
          'Dostupnost aplikacije: koliko je aplikacija radila u poslednjih 30 dana i spisak prekida dužih od 3 minuta. Bilježi se svakog minuta, pa se vidi i kad je pao ceo server. Ispod je adresa koju spoljni servis za nadzor (npr. UptimeRobot) treba da proverava što češće plan dozvoljava (besplatni plan UptimeRobota: svakih 5 minuta); on javlja i kad vi ne gledate.',
          'Rezervne kopije: kada je poslednja napravljena, koliko je velika, da li postoji provjerena kopija izvan servera i kada je poslednji put uspješno probano vraćanje. Povrat se proba sam svake nedjelje.',
        ],
        example:
          'Poslije izdanja otvorite Stanje servera: verzija je nova, vrijeme pokretanja je prije minut, baza i antivirus rade, a opterećenje je nisko. Ako piše da poruke čekaju duže od 15 minuta, e-pošta ili obavještenja se ne šalju i treba pogledati servis za slanje.',
        tips: [
          'Žuto znači da treba djelovati uskoro, crveno da treba odmah.',
          'Kontejneri i Docker slike su na samom serveru i nisu vidljivi odavde; za njih služi uputstvo docs/UPUTSTVO_CISCENJE_SERVERA.md.',
          'Kopija bez provjerenog povrata nije prava kopija: ako je povrat star više od 10 dana, javlja se žuto upozorenje.',
          'Ako se aplikacija pokrene na Windowsu (razvoj), podaci o računaru se ne vide i prikazuju se kao crtica.',
        ],
        keywords: ['server', 'stanje', 'status', 'disk', 'memorija', 'procesor', 'opterećenje', 'baza', 'antivirus', 'zdravlje', 'prostor', 'kopija', 'kopije', 'backup', 'rezervna', 'dostupnost', 'prekid', 'uptime', 'obavještenje', 'obavestenje', 'greška', 'greške', 'povratak', 'rollback', 'opterećenje', 'procesor', 'memorija', 'grafikon', 'sigurnost', 'ssh', 'zakrpe', 'push', 'docker', 'kontejner', 'izdanje'],
      },
      en: {
        title: 'Server status',
        summary:
          'One page that shows what is happening on the server right now: the machine, the application, the database and the services. It refreshes by itself every 30 seconds. Only the Super Admin sees it.',
        steps: [
          'Layout: at the top one sentence about the state with markers for the database, antivirus, message queue and security, then four tiles (processor, memory, disk, availability). Below are the chart and backups, containers and releases, security, certificate and notices; the technical details are at the bottom.',
          'Open it with Ctrl+K (type server) or with the Server status button on the Server disk space card.',
          'The top says All is well, or lists what needs attention (disk, memory, load, database connections, antivirus, messages that are not being sent).',
          'Machine: how long it has been running, the load of the last 1, 5 and 15 minutes against the number of cores, free memory and swap.',
          'Application: the version, when it started, the process memory and the number of threads. After a release you see the new version and a new start time.',
          'Database: the size, the connections against the limit, how many reads are served from memory and the largest tables.',
          'Services: the antivirus, where files are kept, the number of documents and the message queue (e-mail and notices waiting or given up on).',
          'The Clean up button on the disk card opens the server clean-up (files with no record, documents of deleted records, traces).',
          'Server security: basic protections of the machine, read by a script on the server every 5 minutes (updates once an hour). Green is fine, yellow needs action, grey is only information. Under each yellow row it says what to type on the server. Careful: before turning password sign-in off check that sign-in with your key works, or you lock yourself out of the server. Do updates and restarts at a quiet time.',
          'Load, 7 days: three charts by the hour for the last week: processor (load per core, 100% means every core is busy), memory and disk in use, with a dashed warning line. Drag a finger or the pointer across a chart to read the value for that hour. Beside the disk it says how much it grows per day and in how many days it would fill, if it is growing; the nightly Docker clean-up lowers that estimate slightly. The charts fill only from the moment the script is switched on, so at first there is little data.',
          'Releases: the last five releases that ran on the server (short release code and time). If a new release does not work properly, click Copy command beside an older one, open the server (PowerShell, ssh) and paste it. The script takes a backup first and then restores only api and admin; the application is unavailable for about half a minute. Back to the newest: rollback.sh latest. Data written by the newer release stays, and if the database has had new changes the card warns that a rollback is safe only when they only added things.',
          'Error log: unexpected server errors of the last 7 days, grouped by kind (error type, place in the code, route), with the count for today and for the week, when it was last seen and since which release. If the same row appears right after a new release, the error comes from that release. Messages and personal data are not kept; records are deleted after 30 days.',
          'Sign-in attempts: failed sign-ins of the last 7 days by day and reason (unknown account, wrong password, locked account, wrong second-step code), the addresses that tried (number of attempts and number of different accounts; a yellow mark means the address tried three or more accounts, which looks like guessing and not a forgotten password) and the accounts that were tried. Only accounts that exist are named. Below is the state of fail2ban at the server\'s SSH door: how many addresses are blocked now, how many in total and which. If the card says the server has not reported the state yet, the script on the server needs refreshing (see the documentation).',
          'HTTPS certificate: until when it is valid and who issued it. The server renews it by itself; a warning shows when under 14 days are left (yellow), and under 7 days or expired is red. The same script on the server that reads Docker reads the date, so the card has no data until that script is switched on.',
          'Docker and releases: the containers (api, admin, database, antivirus, backups, proxy) with version and state, the number of images and how much can be freed, and the last nightly clean-up. A script on the server writes the data every 5 minutes; if the card says the server is not reporting yet, the script needs to be switched on with one command (docs/UPUTSTVO_CISCENJE_SERVERA.md).',
          'Server notices: for each kind of problem (full disk, server was unavailable, no nightly backup, antivirus down, messages not being sent) switch on e-mail, push or both. The server checks every few minutes and repeats the same problem at most every 6 hours. The Send a test notice button sends one notice to you.',
          'Application availability: how much of the last 30 days the application was running and a list of outages longer than 3 minutes. It is recorded every minute, so a stretch when the whole server was down shows too. Below is the address an outside monitoring service (e.g. UptimeRobot) should check as often as the plan allows (on the free UptimeRobot plan: every 5 minutes); it alerts you even when you are not looking.',
          'Backups: when the last one was made, how big it is, whether a verified copy exists off the server and when a restore was last rehearsed successfully. A restore is rehearsed by itself every Sunday.',
        ],
        example:
          'After a release open Server status: the version is new, the start time is a minute ago, the database and the antivirus are up, and the load is low. If it says messages have waited more than 15 minutes, e-mail or notices are not going out and the sending service needs a look.',
        tips: [
          'Yellow means act soon, red means act now.',
          'Containers and Docker images are on the server itself and cannot be seen from here; the guide docs/UPUTSTVO_CISCENJE_SERVERA.md covers them.',
          'A backup without a verified restore is not a real backup: if the last rehearsal is older than 10 days a yellow warning appears.',
          'When the application runs on Windows (development) the figures of the machine are not available and show as a dash.',
        ],
        keywords: ['server', 'status', 'disk', 'memory', 'cpu', 'load', 'database', 'antivirus', 'health', 'space', 'backup', 'backups', 'copy', 'availability', 'outage', 'uptime', 'notice', 'alert', 'error', 'errors', 'rollback', 'load', 'cpu', 'memory', 'chart', 'security', 'ssh', 'updates', 'push', 'docker', 'container', 'release'],
      },
    },
  },
  {
    id: 'zahtjevi-dokumenti',
    group: 'documents',
    path: paths.documentRequests,
    audience: office,
    content: {
      sr: {
        title: 'Zahtjevi za dokumente',
        summary:
          'Uprava traži od ljudi dokument koji nedostaje; osoba ga pošalje s telefona, a uprava provjeri i prihvati ili vrati s razlogom.',
        steps: [
          'Otvorite Dokumenti na lijevoj traci, pa Zahtjevi za dokumente, i kliknite Zatraži dokument. Izaberite jednu ili više osoba i šta se traži; paket Novi radnik traži uobičajeni set odjednom. Po želji dodajte rok.',
          'Osobe su odmah obaviještene u aplikaciji. Tamo vide šta se traži i šalju fotografije ili PDF.',
          'Ono što stigne čeka pod Za provjeru. Otvorite zahtjev (Provjeri) i pogledajte poslane datoteke.',
          'Prihvatite: upišite Vrijedi do ako dokument ističe. Dokument se stavlja na karton osobe i dijeli s njom.',
          'Ili vratite s razlogom (najmanje pet znakova, ništa o zdravlju osobe): osoba dobija obavještenje i šalje ponovo. Ponuđeni su gotovi razlozi, npr. slika je mutna.',
          'Zahtjev koji više ne treba povucite; povučen zahtjev se može i trajno obrisati.',
        ],
        example:
          'Za tri nova radnika zatražite paket Novi radnik s rokom za pet dana. Za svakoga stiže pet slika. Jednoj fotografiji pasoša vratite s razlogom Slika je mutna, a ostale prihvatite. Lista Samo kojima je rok istekao pokazuje ko kasni.',
        tips: [
          'Rok: osoba je podsjećena u aplikaciji dan prije i na dan roka, a vama stiže jedno obavještenje ako rok prođe i ništa nije poslano. Zahtjev koji čeka na vašu provjeru se ne podsjeća.',
          'Isti zahtjev za istu osobu se ne pravi dvaput dok prvi čeka.',
          'Za svaki zahtjev se vidi broj pokušaja i cijela istorija.',
          'Brisanje zahtjeva se upisuje u reviziju; poslane datoteke ostaju na kartonu, nepodijeljene.',
        ],
        keywords: ['zahtjev', 'traži dokument', 'novi radnik', 'paket', 'prihvati', 'vrati', 'provjera', 'za provjeru', 'kasni', 'rok', 'pasoš'],
      },
      en: {
        title: 'Requests for documents',
        summary:
          'The office asks people for a missing document; the person sends it from the phone, and the office checks it and accepts it or sends it back with a reason.',
        steps: [
          'Open Documents on the left rail, then Document requests, and click Request a document. Choose one or more people and what is needed; the New worker package asks for the usual set at once. Add a deadline if you like.',
          'The people are notified in the app straight away. There they see what is asked and send photos or a PDF.',
          'What arrives waits under To check. Open the request (Check) and look at the files sent.',
          'Accept: enter Valid until if the document expires. The document is filed on the person\'s record and shared with them.',
          'Or send it back with a reason (at least five characters, nothing about the person\'s health): the person is notified and sends again. Ready-made reasons are offered, such as the picture is blurred.',
          'Withdraw a request that is no longer needed; a withdrawn request can also be deleted for good.',
        ],
        example:
          'For three new workers request the New worker package with a deadline in five days. Five pictures arrive for each. Send one passport photo back with the reason The picture is blurred and accept the rest. The Only overdue filter shows who is late.',
        tips: [
          'Deadline: the person is reminded in the app the day before and on the day, and you get one notice if the deadline passes with nothing sent. A request waiting for your check is not reminded.',
          'The same request for the same person is not made twice while the first waits.',
          'Each request shows the number of attempts and the whole history.',
          'Deleting a request is recorded in the audit; the files sent stay on the record, unshared.',
        ],
        keywords: ['request', 'ask for document', 'new worker', 'package', 'accept', 'return', 'check', 'overdue', 'passport'],
      },
    },
  },
  {
    id: 'revizija-citanja',
    group: 'documents',
    path: paths.audit,
    audience: office,
    content: {
      sr: {
        title: 'Ko je otvarao osjetljive dokumente',
        summary:
          'Ljekarski pregled, lični dokument i viza su osjetljivi. Kad ih otvori ili izveze neko osim same osobe, to se upisuje u reviziju.',
        steps: [
          'Otvorite Trag izmjena u izborniku Administracija.',
          'Filtrirajte po radnji Otvoreno i vrsti zapisa Prilog (Attachment).',
          'Za svaki upis vidite ko je otvorio dokument, kada i odakle. Vlastiti dokument osobe se ne bilježi.',
        ],
        example:
          'Želite znati ko je pogledao Markov ljekarski nalaz u oktobru: Trag izmjena > radnja Otvoreno > vrsta Prilog > period oktobar.',
        tips: [
          'Aplikacija na telefonu ne dozvoljava snimak ekrana dok je takav dokument otvoren, a privremena kopija se briše kad osoba zatvori ekran ili se odjavi.',
          'Brisanje zahtjeva za dokument i drugi osjetljivi koraci takođe ostavljaju trag u reviziji.',
        ],
        keywords: ['revizija', 'audit', 'ko je otvorio', 'trag', 'osjetljivo', 'gdpr', 'privatnost', 'ljekarski'],
      },
      en: {
        title: 'Who opened sensitive documents',
        summary:
          'A medical check, an ID and a visa are sensitive. When anyone other than the person opens or exports one, it is recorded in the audit.',
        steps: [
          'Open Audit trail in the Administration menu.',
          'Filter by the action Viewed and the record type Attachment.',
          'For each entry you see who opened the document, when and from where. A person\'s own document is not recorded.',
        ],
        example:
          'To know who looked at Marko\'s medical report in October: Audit trail > action Viewed > type Attachment > period October.',
        tips: [
          'The phone app does not allow a screenshot while such a document is open, and its temporary copy is deleted when the person leaves the screen or signs out.',
          'Deleting a document request and other sensitive steps also leave a trace in the audit.',
        ],
        keywords: ['audit', 'who opened', 'trace', 'sensitive', 'gdpr', 'privacy', 'medical'],
      },
    },
  },
  {
    id: 'knjiga-pregled',
    group: 'money',
    path: paths.bookOverview,
    audience: canViewBook,
    content: {
      sr: {
        title: 'Knjiga troškova: kako teče novac',
        summary:
          'Svaki prihod, trošak, uplata i isplata upiše se samo jednom, kao jedan red u Knjizi. Zbirovi, dobit, ko nam duguje i obračun mjeseca računaju se sami iz tih redova.',
        steps: [
          'Počnite od Pregleda novca i dobiti: ulaz, izlaz i dobit za izabrani period, s grafikonom po mjesecima. Period biraju dugmad ili ručno Od i Do.',
          'Troškove upisujte u Knjizi zapisa, brzim unosom na vrhu: datum, vrsta, opis, gradilište, druga strana i iznos. Zbir se odmah promijeni.',
          'Gorivo (DKV izvod), smještaj i vozila nastaju sami; njih ne upisujete.',
          'Pogledajte Ko nam duguje, kome dugujemo: otvorene fakture, plate i računi sa rokovima. Označite plaćeno kad se uplata desi.',
          'Pred kraj mjeseca otvorite Obračun mjeseca, provjerite listu Za provjeru, zaključajte mjesec i izvezite za knjigovođu.',
        ],
        example:
          'Upišite Gorivo sedmica 41, 1.980 € za gradilište Hala B. Zbir troškova i dobit se odmah promijene, a obračun Hale B pokazuje novu maržu.',
        tips: [
          'Prihod (izdata faktura) i trošak mijenjaju dobit. Uplata i isplata samo mijenjaju ko kome šta duguje.',
          'Knjiga je zatvorena za sve osim Super Admina, dok joj Super Admin ne dodijeli pristup.',
          'Program ne vodi porez, PDV ni doprinose i nije zamjena za knjigovođu; knjigovođa dobija uredan izvoz.',
        ],
        keywords: ['knjiga', 'evidencija', 'troškovi', 'prihod', 'dobit', 'novac', 'zapis', 'unos', 'faktura', 'gorivo', 'dkv'],
      },
      en: {
        title: 'The book of money: how money flows',
        summary:
          'Every income, cost, payment and payout is entered once, as one row in the Book. Totals, profit, who owes us and the month\'s settlement are all worked out from those rows.',
        steps: [
          'Start from the Money and profit overview: money in, out and profit for the chosen period, with a chart by month. Choose the period with the buttons or From and To.',
          'Enter costs in the Book of entries with the quick entry on top: date, kind, description, site, other party and amount. The total changes at once.',
          'Fuel (the DKV statement), accommodation and vehicles arise on their own; you do not enter them.',
          'Look at Who owes us, whom we owe: open invoices, pay and bills with due dates. Mark paid when the payment happens.',
          'Near the end of the month open the Month settlement, check the To check list, lock the month and export for the accountant.',
        ],
        example:
          'Enter Fuel week 41, 1,980 € for the site Hall B. The cost total and profit change at once, and Hall B\'s settlement shows the new margin.',
        tips: [
          'Income (an issued invoice) and a cost change profit. A payment or payout only changes who owes whom.',
          'The Book is closed to everybody but the Super Admin until the Super Admin grants access.',
          'The program does not keep tax, VAT or contributions and does not replace the accountant; the accountant gets a tidy export.',
        ],
        keywords: ['book', 'ledger', 'costs', 'income', 'profit', 'money', 'entry', 'invoice', 'fuel', 'dkv'],
      },
    },
  },
  {
    id: 'knjiga-uvoz',
    group: 'money',
    path: paths.bookImport,
    audience: canViewBook,
    content: {
      sr: {
        title: 'Uvoz mjeseca iz Excela',
        summary:
          'Stare mjesece iz tabele možete prebaciti bez prekucavanja. Uvoz ide u četiri koraka, s provjerom svakog reda prije upisa.',
        steps: [
          'Otvorite Knjiga troškova > Uvoz iz Excela. Prevucite Excel datoteku u okvir ili kliknite Izaberi datoteku (isprobati možete i s Učitaj primjer).',
          'Izaberite list i mjesec na koji se odnosi.',
          'Program pogodi koja kolona je šta (sati, cijena, akontacija…). Ispravite gdje pogriješi, a nepotrebne kolone preskočite.',
          'Pregledajte provjeru: Upozorenje (žuto) se uvozi, ali ga treba pogledati; Greška (crveno) se ne uvozi.',
          'Potvrdite. Uvoz se može poništiti, osim ako se mjesec poslije ručno mijenjao ili je zaključan.',
        ],
        example:
          'Imate tabelu za septembar s gradilištima u redovima i sedmicama u kolonama. Učitajte je, označite kolone sedmica kao Sati (sedmica), ispravite Hala B ako je pogrešno prepoznata, pa potvrdite. Septembar se pojavi kao obračun s istim brojkama.',
        tips: [
          'Samo Super Admin uvozi cijele mjesece.',
          'Mjesec koji već ima zapise uvozi se samo u prazna polja, ili izaberite drugi mjesec.',
          'Datoteka se čita u pregledniku i ne čuva; upisuje se samo ono što potvrdite.',
        ],
        keywords: ['uvoz', 'import', 'excel', 'xlsx', 'tabela', 'stari mjeseci', 'prebaci'],
      },
      en: {
        title: 'Importing a month from Excel',
        summary:
          'Old months from a spreadsheet can be brought in without retyping. The import goes in four steps, with every row checked before it is written.',
        steps: [
          'Open Book of money > Import from Excel. Drag the Excel file into the box or click Choose file (you can also try Load an example).',
          'Choose the sheet and the month it is about.',
          'The program guesses which column is what (hours, price, advance…). Correct it where it is wrong and skip columns you do not need.',
          'Review the check: a Warning (yellow) is imported but should be looked at; an Error (red) is not imported.',
          'Confirm. The import can be undone unless the month was changed by hand afterwards or is locked.',
        ],
        example:
          'You have a September sheet with sites in rows and weeks in columns. Load it, mark the week columns as Hours (week), correct Hall B if it was misread, then confirm. September appears as a settlement with the same figures.',
        tips: [
          'Only the Super Admin imports whole months.',
          'A month that already has entries is imported only into its empty cells, or choose another month.',
          'The file is read in the browser and not kept; only what you confirm is written.',
        ],
        keywords: ['import', 'excel', 'xlsx', 'spreadsheet', 'old months', 'bring in'],
      },
    },
  },
  {
    id: 'knjiga-obracun',
    group: 'money',
    path: paths.bookSettlement,
    audience: canViewBook,
    content: {
      sr: {
        title: 'Obračun mjeseca i paket za knjigovođu',
        summary:
          'Obračun je tabela po gradilištima kao u Excelu, ali izračunata iz Knjige. Kad je sve provjereno, mjesec se zaključa i izveze.',
        steps: [
          'Otvorite Obračun mjeseca i izaberite mjesec. Sate upišite iz potpisanih satnica.',
          'Za svako gradilište izaberite način naplate: satnica (sati × cijena), paušal ili mjerenje (iznos izdatih faktura). Vidite i koliko bi bilo po satnici.',
          'Pregledajte listu Za provjeru: previše sati, paušal bez fakture, kašnjenje. Označite riješeno ono što jeste.',
          'U Isplatama radnicima dodajte akontacije (više puta u mjesecu, gotovinom ili prenosom); konačna isplata je zarada minus akontacije.',
          'Zaključajte mjesec. Brojke se više ne mijenjaju; ispravka traži otključavanje i upisuje ko je i kada.',
          'Na stranici Knjiga zapisa otvorite Izvoz i izaberite Izvoz s dokumentima (ZIP): tabela zapisa i dokumenti priloženi uz njih, jedna mapa po zapisu.',
        ],
        example:
          'Za Zgradu D (paušal) promijenite način na satnicu i odmah vidite razliku u marži. Zaključajte oktobar kad su sve kućice označene, pa knjigovođi pošaljite ZIP.',
        tips: [
          'Kratka napomena u ZIP-u navodi koliko troškova nije imalo priložen dokument.',
          'Obračun mjeseca upozorava na troškove proknjižene bez dokumenta; to je samo podsjetnik i ne sprječava zaključivanje.',
          'Zaključavanje zamrzava tabelu obračuna, ne i unose: red dodat poslije vidi se u Knjizi zapisa, ali ne mijenja zaključanu tabelu. Završite unose prije zaključavanja.',
          'Zaključan mjesec se ne može obrisati dok se ne otključa.',
        ],
        keywords: ['obračun', 'zaključaj', 'isplata', 'akontacija', 'knjigovođa', 'zip', 'izvoz', 'paušal', 'satnica', 'marža'],
      },
      en: {
        title: 'Month settlement and the accountant package',
        summary:
          'The settlement is a table by site like the Excel one, but worked out from the Book. When everything is checked the month is locked and exported.',
        steps: [
          'Open Month settlement and choose the month. Enter the hours from the signed timesheets.',
          'For each site choose the billing: hourly (hours × price), flat rate or measured (the amount of invoices issued). You also see what it would be hourly.',
          'Review the To check list: too many hours, a flat rate with no invoice, lateness. Mark as resolved what is.',
          'In Payouts add advances (several times a month, cash or transfer); the final payout is earnings minus advances.',
          'Lock the month. The figures no longer change; a correction needs unlocking and records who and when.',
          'On the Book of entries page open Export and choose Export with documents (ZIP): the table of entries and the documents attached to them, one folder per entry.',
        ],
        example:
          'For Building D (flat rate) switch the billing to hourly and see the difference in margin at once. Lock October when every box is ticked, then send the accountant the ZIP.',
        tips: [
          'A short note inside the ZIP states how many costs had no document attached.',
          'The settlement warns about costs booked with no document; it is only a reminder and does not prevent locking.',
          'Locking freezes the settlement table, not the entries: a line added afterwards shows in the book of entries but does not change the locked table. Finish the entries before locking.',
          'A locked month cannot be deleted until it is unlocked.',
        ],
        keywords: ['settlement', 'lock', 'payout', 'advance', 'accountant', 'zip', 'export', 'flat rate', 'hourly', 'margin'],
      },
    },
  },
  {
    id: 'dnevnik-gradilista',
    group: 'work',
    path: paths.diaryOverview,
    audience: staff,
    content: {
      sr: {
        title: 'Dnevnik gradilišta',
        summary: 'Radni dnevnik firme: jedan unos po gradilištu i danu. Ne zamjenjuje zakonski propisan građevinski dnevnik.',
        steps: [
          'Otvorite Projekti, izaberite gradilište i pritisnite Dnevnik. Lijevo su dani mjeseca sa stanjem, desno izabrani dan.',
          'Na telefonu: Više, Dnevnik, ili Dnevnik na stranici gradilišta. Slikaj je prvo dugme. Bez signala se sve čuva na telefonu i šalje se kad se veza vrati; ništa se ne briše samo.',
          'Radnici, sati i oprema popunjavaju se sami iz smjena, rasporeda i opreme. Sati se računaju kao svuda u programu: cijele minute po smjeni minus pauza, bez odbijenih; smjena koja još traje nije u zbiru.',
          'Izaberite vrste radova i vrijeme, upišite detalje, zastoje, materijal, posjetioce i incidente, pa dodajte slike. Sačuvajte.',
          'Zaključaj dan zamrzava brojke. Ko je zaključao može otključati u roku od 10 minuta; poslije toga voditelj projekta ili kancelarija, uz razlog.',
          'Štampaj dan ili Štampaj mjesec daje list za PDF. Imena radnika se ne štampaju, a incidenti samo ako to izaberete.',
          'Sva gradilišta (ili Ctrl+K, Dnevnici gradilišta) pokazuje za posljednjih sedam dana gdje je dan zaključan, gdje je nacrt, a gdje ima smjena bez unosa.',
        ],
        example: 'Poslovođa popodne doda tri slike, izabere Armatura i Zidanje i zaključa dan. Kancelarija u pregledu vidi da Objekat B nema unos i pozove poslovođu.',
        tips: [
          'Poslovođa piše samo svoja gradilišta, i najviše 14 dana unazad.',
          'Ako se smjene isprave poslije zaključavanja, dnevnik zadržava stare brojke i ispiše i sadašnje.',
        ],
        keywords: ['dnevnik', 'građevinski dnevnik', 'dnevni izvještaj', 'zastoj', 'fotografije', 'zaključaj', 'štampa'],
      },
      en: {
        title: 'Site diary',
        summary: 'The company\'s own work diary: one entry per site and day. It does not replace a legally required construction diary.',
        steps: [
          'Open Projects, choose the site and press Diary. The days of the month and their state are on the left, the chosen day on the right.',
          'On the phone: More, Site diary, or the Site diary button on the site. Take a picture is the first button. With no signal everything is kept on the phone and sent when it is back; nothing is deleted by itself.',
          'Workers, hours and equipment fill in by themselves from shifts, the schedule and equipment. Hours are counted as everywhere in the program: whole minutes per shift less the break, rejected shifts left out; a running shift is not added.',
          'Choose the kinds of work and the weather, write details, stoppages, material, visitors and incidents, then add pictures. Save.',
          'Lock the day freezes the numbers. Whoever locked it can unlock it within 10 minutes; after that the project manager or the office, with a reason.',
          'Print day or Print month gives a sheet for PDF. Workers\' names are not printed, and incidents only if you choose.',
          'All sites (or Ctrl+K, Site diaries) shows for the last seven days where a day is locked, where it is a draft and where there are shifts and no entry.',
        ],
        example: 'In the afternoon the foreman adds three pictures, chooses Rebar and Masonry and locks the day. The office sees in the overview that Site B has no entry and calls its foreman.',
        tips: [
          'A foreman writes only their own sites, and at most 14 days back.',
          'If shifts are corrected after locking, the diary keeps the old numbers and shows the current ones too.',
        ],
        keywords: ['diary', 'site diary', 'daily report', 'stoppage', 'pictures', 'lock', 'print'],
      },
    },
  },
  {
    id: 'sedmicni-izvjestaji',
    group: 'work',
    path: paths.weeklyReports,
    audience: office,
    content: {
      sr: {
        title: 'Sedmični izvještaji sa gradilišta',
        summary:
          'Poslovođa svake sedmice pošalje potpisane sate ili Aufmaß za gradilište; kancelarija ih pregleda u programu i odobri ili vrati na korekciju.',
        steps: [
          'Otvorite Planiranje, pa Sedmični izvještaji. Čipovi iznad liste pokazuju šta čeka: Čeka pregled, Potrebna korekcija i Kasni.',
          'Pregledaj otvara izvještaj u programu, bez skidanja: lijevo su sve slike (listanje i uvećanje), a desno radnici i sati koje je poslovođa unio. Podaci su uredivi: promijenite sate, zamijenite radnika, dodajte ili obrišite red. Preuzmi snima sliku na računar.',
          'Odobri i upiši u Evidenciju stavlja sate svakog radnika u pravu sedmicu mjesečne tabele (Finansije > Evidencija). Uz svaki red piše šta je trenutno u tabeli; ako se razlikuje, birate Zamijeni ili Zadrži staro. Mjesec mora imati Evidenciju i ne smije biti zaključan. Upisane ćelije su zelene. Poslovođa dobija obavještenje.',
          'Potrebna korekcija traži razlog (šta treba ispraviti). Poslovođa ga vidi u obavještenju i šalje izvještaj ponovo; novi izvještaj zamjenjuje stari, pa za gradilište i sedmicu uvijek postoji jedan.',
          'Izvještaj koji je stigao mailom, telefonom ili poštom unesite sami: Unesi izvještaj. Izaberite gradilište, sedmicu i poslovođu, upišite odakle je došao (npr. mail od kupca 20.10.), dodajte slike i radnike. Admin odmah dobije pregled za provjeru i odobravanje; Sačuvaj za kasnije ostavlja izvještaj u Čeka pregled. Voditelj projekta može unijeti izvještaj, a odobrava Admin. Poslovođa dobija obavještenje da je uprava unijela izvještaj, a ako za tu sedmicu već postoji izvještaj, unos se dodaje u njega.',
          'Kasni pokazuje gradilišta koja su prošle sedmice imala raspoređene radnike, a do ponedjeljka u 12:00 nemaju izvještaj, s imenom poslovođe kojeg treba pitati.',
          'Sedmica koja prelazi u novi mjesec: poslovođa upisuje sate za oba mjeseca, a svaki ide u Evidenciju svog mjeseca. Iznad tabele piše koliko je sati odobreno iz izvještaja, a koliko upisano ručno; sate uvijek možete ručno ispraviti u tabeli (ćelija prestaje biti zelena).',
        ],
        example:
          'U utorak ujutro poslovođa Hale B dobije opomenu jer izvještaj za KW42 nije stigao. Pošalje ga u srijedu; kancelarija dobija obavještenje, otvara Pregledaj, vidi da nema potpisa kupca i vraća ga s razlogom. Poslovođa pošalje novi, kancelarija ga odobri.',
        tips: [
          'Rok za slanje je ponedjeljak u 12:00; opomena poslovođi ide u utorak ujutro, jednom po gradilištu i sedmici.',
          'Kancelarija dobija obavještenje čim izvještaj stigne, a na početnoj stranici se može dodati widget Sedmični izvještaji.',
          'Izvještaj vraćen na korekciju se ne računa kao da nije poslat: gradilište se ne pojavljuje pod Kasni.',
        ],
        keywords: ['sedmični izvještaj', 'izvještaj', 'satnica', 'aufmaß', 'pregled', 'odobri', 'korekcija', 'kasni', 'poslovođa', 'kw'],
      },
      en: {
        title: 'Weekly site reports',
        summary:
          'Every week the foreman sends the signed hours or the Aufmaß for a site; the office reviews them in the program and approves them or sends them back for correction.',
        steps: [
          'Open Planning, then Weekly reports. The chips above the list show what waits: Waiting for review, Needs correction and Late.',
          'Preview opens the report in the program, without downloading: all the pictures are on the left (turn the pages, zoom), and on the right the workers and hours the foreman entered. The data is editable: change the hours, replace a worker, add or delete a row. Download saves the picture to your computer.',
          'Approve and enter in the Ledger puts each worker\'s hours in the right week of the monthly sheet (Finance > Ledger). Each row says what the sheet holds now; if it differs you choose Replace or Keep the old. The month must have a Ledger and not be closed. Entered cells are green. The foreman is notified.',
          'Needs correction asks for a reason (what to fix). The foreman sees it in the notice and sends the report again; the new report replaces the old one, so there is always one per site and week.',
          'Enter a report that came by e-mail, phone or post yourself: Enter a report. Choose the site, week and foreman, say where it came from (e.g. e-mail from the customer 20.10.), add the pictures and workers. An Admin gets the review straight away to check and approve; Save for later leaves the report under Waiting for review. A Project manager can enter a report, and an Admin approves it. The foreman is notified that the office entered a report, and if a report for that week already exists the entry is added to it.',
          'Late shows the sites that had workers posted to them last week and have no report by Monday 12:00, with the foreman to ask.',
          'A week that runs over a month\'s end: the foreman enters hours for both months, and each goes to the Ledger of its own month. Above the sheet it says how many hours were approved from reports and how many typed by hand; you can always correct the hours in the sheet by hand (the cell stops being green).',
        ],
        example:
          'On Tuesday morning the foreman of Hall B gets a reminder because the report for KW42 has not come in. He sends it on Wednesday; the office is notified, opens Preview, sees the customer\'s signature is missing and sends it back with a reason. The foreman sends a new one and the office approves it.',
        tips: [
          'The deadline is Monday 12:00; the foreman\'s reminder goes out on Tuesday morning, once per site and week.',
          'The office is notified as soon as a report arrives, and the Weekly reports widget can be added to the home page.',
          'A report sent back for correction does not count as missing: the site does not appear under Late.',
        ],
        keywords: ['weekly report', 'report', 'timesheet', 'aufmaß', 'review', 'approve', 'correction', 'late', 'foreman', 'kw'],
      },
    },
  },
  {
    id: 'obavjestenja',
    group: 'work',
    path: paths.notificationsNew,
    audience: office,
    content: {
      sr: {
        title: 'Obavještenja: slanje i ko je pročitao',
        summary:
          'Pošaljite poruku radniku, grupi, ekipi gradilišta, poslovnoj jedinici, ulozi ili svima, i pratite ko ju je pročitao i potvrdio.',
        steps: [
          'Otvorite zvonce, pa Novo obavještenje. Upišite naslov i poruku.',
          'U Kome šaljem dodajte primaoce: Radnik (po imenu), Grupa, Projekat (ekipa koja je sada na gradilištu), Jedinica, Uloga ili Svi. Možete dodati više izvora; svaka osoba dobija obavještenje jednom.',
          'Desno se uživo vidi ko će ga dobiti i preko kog izvora. Osobe bez korisničkog naloga su označene i ne mogu primiti obavještenje.',
          'Uključite Traži potvrdu ako primalac mora potvrditi da je pročitao (ne može ništa drugo u aplikaciji dok ne potvrdi), pa Pošalji.',
          'Poslana obavještenja (zvonce > Poslana obavještenja) pokazuju šta je poslato, kome, i traku pročitalo i potvrdilo. Klik na red pokazuje po osobi: isporuka (push ili samo zvonce), kada je pročitao i kada potvrdio.',
          'Podsjeti šalje ponovo samo onima koji nisu pročitali (ili nisu potvrdili), najviše jednom dnevno.',
          'Poruku jednoj osobi šaljete i sa njenog kartona: dugme Pošalji poruku.',
        ],
        example:
          'Sutra je sastanak u 6:30 na Hali B. Izaberete Projekat: Hala B i Radnik: Igor P. (koji je na pozajmici), uključite Traži potvrdu i pošaljete. Navečer u pregledu vidite da su 4 od 5 pročitala, a jedan nije; kliknete Podsjeti i podsjetnik ide samo njemu.',
        tips: [
          'Svi traži potvrdu prije slanja, jer se slanje ne može povući.',
          'Izvor Projekat uzima ljude koji su na gradilištu danas, a Jedinica ljude koje jedinica trenutno zapošljava.',
          'Zapis poslanog obavještenja se čuva 12 mjeseci; obavještenja u sandučetu osobe ostaju.',
        ],
        keywords: ['obavještenje', 'poruka', 'poslano', 'pročitao', 'potvrda', 'podsjetnik', 'grupa', 'projekat', 'svi', 'zvonce'],
      },
      en: {
        title: 'Announcements: sending and who has read',
        summary:
          'Send a message to a worker, a group, a site crew, a business unit, a role or everyone, and see who has read and confirmed it.',
        steps: [
          'Open the bell, then New announcement. Enter a title and a message.',
          'Under Who it is for add recipients: Worker (by name), Group, Project (the crew on the site now), Unit, Role or Everyone. You can add several sources; each person gets the announcement once.',
          'On the right you see live who will get it and through which source. People without a user account are marked and cannot receive it.',
          'Switch on Ask for confirmation if the recipient has to confirm they read it (they cannot do anything else in the app until they do), then Send.',
          'Sent announcements (bell > Sent announcements) shows what was sent, to whom, and a bar for read and confirmed. A click on a row shows per person: delivery (push or bell only), when it was read and when confirmed.',
          'Remind sends it again only to those who have not read (or not confirmed), at most once a day.',
          'A message to one person can also be sent from their card: the Send a message button.',
        ],
        example:
          'Tomorrow there is a meeting at 6:30 on Hall B. You choose Project: Hall B and Worker: Igor P. (who is on loan), switch on Ask for confirmation and send. In the evening you see 4 of 5 have read it and one has not; you click Remind and the reminder goes only to him.',
        tips: [
          'Everyone asks for confirmation before sending, because a sending cannot be taken back.',
          'The Project source takes the people who are on the site today, and Unit the people the unit employs now.',
          'The record of a sent announcement is kept for 12 months; the notices in a person\'s inbox stay.',
        ],
        keywords: ['announcement', 'message', 'sent', 'read', 'confirm', 'reminder', 'group', 'project', 'everyone', 'bell'],
      },
    },
  },
  {
    id: 'raspored',
    group: 'work',
    path: paths.schedule,
    audience: staff,
    content: {
      sr: {
        title: 'Raspored i planiranje radne snage',
        summary:
          'Raspored pokazuje ko je gdje i kada, šta svakom gradilištu nedostaje i ko je odsutan, te upozorava prije nego što nastane problem.',
        steps: [
          'Otvorite Raspored. Izaberite prikaz (po danu, vremenska traka i dr.) i razdoblje.',
          'Kliknite radnika (ili traku u vremenskoj traci): u prozoru izaberite razdoblje Od/Do i gradilište na koje se raspoređuje, ili Slobodan. Izmjena postavlja raspored za to razdoblje.',
          'Ili ga povucite: u prikazu Po gradilištima na karticu gradilišta, na drugog radnika (zamjena) ili među Slobodne; u vremenskoj traci traku radnika na gradilište iznad tabele. Na telefonu radnika zadržite prstom. Nakon puštanja prozor piše radnika, gradilište i datume, a raspored se mijenja tek kad potvrdite.',
          'Na kartici gradilišta kliknite prazno mjesto: nudi se lista slobodnih u razdoblju i prebacivanje s drugog gradilišta; radnici prave vještine su na vrhu.',
          'Za odsutnog izaberite zamjenu: dvojica mogu razmijeniti raspored, ili popunite mjesto slobodnim radnikom s potrebnim uvjerenjima.',
          'Svaka izmjena prikazuje poruku s dugmetom Poništi. Pregledajte i upozorenja, Zahtijeva pažnju te Raspored na papiru ako ga treba odštampati.',
        ],
        example:
          'Ana ima godišnji odmor od 20. do 24. oktobra, a stoji na Hali B. Raspored označi prazno mjesto; kliknete ga i među slobodnima izaberete zidara s uvjerenjem za skele.',
        tips: [
          'Predradnik raspoređuje samo ljude i gradilišta svoje poslovne jedinice.',
          'Izmjene se pamte u istoriji promjena.',
          'Praznici i radni dani se uzimaju u obzir.',
          'Raspored se otvara na prikazu Po gradilištima, a prikaz koji izaberete se pamti. Upozorenja (Provjerite, Treba zamjenu) su jedan tihi red s brojevima: otvorite ga za stavke, a krstićem sakrijte onu koja vas ne zanima. Sakrivena ostaje dok se problem ne promijeni; Prikaži sakrivene vraća sve.',
        ],
        keywords: ['raspored', 'planiranje', 'smjena', 'gradilište', 'zamjena', 'odsutni', 'potreba', 'tim', 'ekipa', 'papir'],
      },
      en: {
        title: 'Schedule and workforce planning',
        summary:
          'The schedule shows who is where and when, what each site lacks and who is absent, and warns before a problem arises.',
        steps: [
          'Open Schedule. Choose a view (by day, timeline and so on) and the period.',
          'Click a worker (or a bar in the timeline): in the window choose the period From/To and the site to schedule on, or Free. The change sets the schedule for that period.',
          'Or drag them: in By site onto a site card, onto another worker (swap) or into Free; in the timeline the bar of a worker onto a site in the strip above the table. On a phone, hold the worker with a finger. After you let go the window names the worker, the site and the dates, and the schedule changes only when you confirm.',
          'On the card of a site click an empty place: you get the list of those free in the period and the option to move someone from another site; people with the right skill are on top.',
          'For an absent person choose a replacement: two people can swap their schedule, or fill the place with a free worker who holds the needed certificates.',
          'Every change shows a message with an Undo button. Also review the warnings, Needs attention and the paper schedule if you need to print it.',
        ],
        example:
          'Ana is on annual leave from 20 to 24 October and is on Hall B. The schedule marks the empty place; you click it and pick a free bricklayer with the scaffolding certificate.',
        tips: [
          'A foreman schedules only the people and sites of their own business unit.',
          'Changes are kept in the history.',
          'Holidays and working days are taken into account.',
          'The schedule opens on By site, and the view you pick is remembered. The warnings (Worth a look, Needs a stand-in) are one quiet line with counts: open it for the items and hide one you do not care about with the cross. It stays hidden until the problem changes; Show hidden brings them all back.',
        ],
        keywords: ['schedule', 'planning', 'shift', 'site', 'replace', 'absent', 'needs', 'team', 'crew', 'paper'],
      },
    },
  },
  {
    id: 'poslovne-jedinice',
    group: 'work',
    path: paths.organization,
    audience: office,
    content: {
      sr: {
        title: 'Poslovne jedinice',
        summary:
          'Poslovna jedinica je dio vaše organizacije: filijala, predstavništvo ili zasebno pravno lice. Nije firma klijenta. Mogu biti jedna ispod druge.',
        steps: [
          'Otvorite Administracija > Firma i poslovne jedinice. Na kartici Poslovne jedinice dodajte jedinicu: naziv, tip i boju.',
          'Dodijelite joj gradilišta i zaposlene (zaposlenje u jedinici ima datume).',
          'Po potrebi postavite jedinicu ispod druge i rukovodioca.',
          'Otvorite jedinicu za izmjenu i dodajte logo (SVG, PNG, JPG ili WEBP do 2 MB). Po želji dodajte i logo za tamnu temu. Logo se čuva odmah.',
          'U zaglavlju izaberite jedinicu: liste, troškovi, prihodi i početna stranica sužavaju se na nju, a logo, naziv i adresa te jedinice pojavljuju se u traci menija i u sredini gornje trake.',
          'Za sate i plate izaberite računaju li se po gradilištu ili po poslodavcu.',
        ],
        example:
          'Firma ima Sarajevo i Banja Luku. Dodajte obje jedinice, prebacite Marka iz Sarajeva u Banja Luku od 1. novembra (zatvara prethodnu jedinicu dan ranije) i u zaglavlju izaberite Banja Luka da vidite samo njene brojke.',
        tips: [
          'Podaci jedinice nisu tajna: vide ih svi s nalogom na panelu. Poreske i registracione brojeve mijenja samo Super Admin.',
          'Jedinica koja ima pod-jedinice ili projekte ne može se obrisati, samo isključiti.',
          'Jedinice se mogu gnijezditi do ograničenog broja nivoa.',
          'Kad su izabrane sve poslovne jedinice, vidi se logo glavne jedinice. Glavna je samo jedna, a bira se uključivanjem opcije Glavna jedinica na ekranu jedinice.',
          'Jedinica bez loga u traci ima isprekidan okvir koji vas podsjeća da dodate logo.',
          'Logo i naziv jedinice nalaze se i na fakturi te u Excel izvozima sužene na tu jedinicu.',
          'Adresa, kontakt i brojevi jedinice vide se svima koji imaju nalog na panelu; mijenjaju ih Admin i Super Admin, a poreske brojeve samo Super Admin.',
        ],
        keywords: ['poslovna jedinica', 'filijala', 'predstavništvo', 'organizacija', 'firma', 'branch', 'jedinica', 'logo', 'glavna jedinica'],
      },
      en: {
        title: 'Business units',
        summary:
          'A business unit is a part of your own organisation: a branch, an office or a separate legal entity. It is not a client company. Units can be nested.',
        steps: [
          'Open Administration > Company and business units. On the Business units tab add a unit: name, kind and colour.',
          'Assign it sites and employees (employment in a unit has dates).',
          'If needed place the unit under another and set its head.',
          'Open the unit for editing and add its logo (SVG, PNG, JPG or WEBP up to 2 MB). Optionally add a logo for the dark theme too. The logo is saved at once.',
          'Choose a unit in the header: lists, costs, income and the home page narrow to it, and the logo, name and address of that unit appear on the menu bar and in the middle of the top bar.',
          'For hours and pay choose whether they are counted by site or by employer.',
        ],
        example:
          'The company has Sarajevo and Banja Luka. Add both units, move Marko from Sarajevo to Banja Luka from 1 November (this closes the previous unit a day earlier) and choose Banja Luka in the header to see only its figures.',
        tips: [
          'The data of a unit is not secret: everyone with a panel account sees it. Only the Super Admin changes the tax and registration numbers.',
          'A unit with sub-units or projects cannot be deleted, only switched off.',
          'Units can be nested to a limited number of levels.',
          'While all business units are chosen, the logo of the main unit is shown. Only one unit is main, chosen by switching on Main unit on the unit screen.',
          'A unit without a logo shows a dashed frame in the bar as a reminder to add one.',
          'The logo and name of a unit are also on the invoice and in the Excel exports narrowed to that unit.',
          'The address, contacts and numbers of a unit are visible to everyone who has an account on the panel; Admins and Super Admins change them, and only the Super Admin the tax numbers.',
        ],
        keywords: ['business unit', 'branch', 'office', 'organisation', 'company', 'unit', 'logo', 'main unit'],
      },
    },
  },
  {
    id: 'prijava-sigurnost',
    group: 'account',
    path: paths.changePassword,
    audience: everyone,
    content: {
      sr: {
        title: 'Prijava, lozinka i drugi faktor',
        summary:
          'Kako se prijaviti, promijeniti lozinku i, kad se uključi, zaštititi nalog dodatnim kodom iz aplikacije.',
        steps: [
          'Prijavite se e-poštom i lozinkom. Ako ste zaboravili lozinku, na stranici za prijavu izaberite Zaboravili ste lozinku.',
          'Lozinku promijenite iz izbornika naloga (Promijeni lozinku): najmanje 8 znakova, s velikim i malim slovom i cifrom.',
          'Kad je drugi faktor uključen za vašu ulogu, nakon lozinke upisujete šestocifreni kod iz aplikacije za provjeru (TOTP) ili jedan od kodova za oporavak.',
          'Prvo uključivanje: u izborniku naloga skenirajte QR kod aplikacijom, upišite kod i sačuvajte kodove za oporavak na sigurno mjesto.',
        ],
        example:
          'Izgubili ste telefon s aplikacijom za provjeru: prijavite se jednim od sačuvanih kodova za oporavak i uključite drugi faktor na novom telefonu. Ako nemate kodove, Super Admin može resetovati vaš drugi faktor.',
        tips: [
          'Nalog se privremeno zaključava nakon više pogrešnih pokušaja.',
          'Drugi faktor je na testnom serveru pripremljen, ali se uključuje tek kad Super Admin to odluči.',
          'Svaka promjena lozinke i uloge ostavlja trag u reviziji.',
        ],
        keywords: ['prijava', 'lozinka', 'šifra', 'password', 'mfa', 'totp', 'dvofaktorska', 'drugi faktor', 'kod', 'zaboravljena', 'nalog', 'sigurnost'],
      },
      en: {
        title: 'Signing in, password and the second factor',
        summary:
          'How to sign in, change your password and, once switched on, protect the account with an extra code from an app.',
        steps: [
          'Sign in with your e-mail and password. If you forgot the password, choose Forgot your password on the sign-in page.',
          'Change the password from the account menu (Change password): at least 8 characters, with an upper-case and a lower-case letter and a digit.',
          'When the second factor is switched on for your role, after the password you enter the six-digit code from the authenticator app (TOTP) or one of the recovery codes.',
          'First time: in the account menu scan the QR code with the app, enter the code and keep the recovery codes somewhere safe.',
        ],
        example:
          'You lost the phone with the authenticator app: sign in with one of the saved recovery codes and set up the second factor on the new phone. If you have no codes, a Super Admin can reset your second factor.',
        tips: [
          'The account is locked for a while after several wrong attempts.',
          'The second factor is prepared on the test server but is switched on only when the Super Admin decides.',
          'Every password and role change leaves a trace in the audit.',
        ],
        keywords: ['sign in', 'login', 'password', 'mfa', 'totp', 'two-step', 'second factor', 'code', 'forgot', 'account', 'security'],
      },
    },
  },
  {
    id: 'pretraga-precice',
    group: 'account',
    path: paths.home,
    audience: everyone,
    content: {
      sr: {
        title: 'Pretraga (Ctrl+K) i prečice',
        summary:
          'Jedno polje za sve: stranice, radnje, zapisi, dokumenti i ova uputstva. Otvara se prečicom Ctrl+K (na Macu Cmd+K).',
        steps: [
          'Pritisnite Ctrl+K bilo gdje u panelu.',
          'Upišite bar dva slova. Prikazuju se stranice menija, radnje (npr. Otpremi dokument), zapisi (zaposleni, projekti, vozila, dokumenti, zahtjevi…) i uputstva.',
          'Strelicama gore i dolje birajte, Enter otvara, Esc zatvara.',
          'Bez upisa vidite nedavno otvorene zapise, radnje i sve stranice koje možete otvoriti.',
          'Zvjezdicom uz stranicu je dodajete u favorite.',
          'Tipka ? (kad ne pišete u polje) otvara popis svih prečica.',
        ],
        example:
          'Upišite viza: odmah vidite dokumente s tom riječi u naslovu ili oznaci, uputstvo o rokovima važenja i radnju Otpremi dokument. Upišite hala: nalazite projekat Hala B i njegove zapise.',
        tips: [
          'Rezultati su samo ono što vaša uloga smije otvoriti.',
          'Pretraga dokumenata traži naslov, ime datoteke, vlasnika i oznake.',
          'Uputstva se traže i po srodnim riječima (npr. otpremi, rok, uvoz).',
          'Dugme Izgled u zaglavlju (na telefonu u meniju naloga) bira svijetao ili taman izgled, ili prati uređaj; izbor se pamti.',
        ],
        keywords: ['pretraga', 'ctrl+k', 'prečice', 'komanda', 'palette', 'traži', 'brzo', 'tipkovnica', 'prečica'],
      },
      en: {
        title: 'Search (Ctrl+K) and shortcuts',
        summary:
          'One box for everything: pages, actions, records, documents and these guides. It opens with Ctrl+K (Cmd+K on a Mac).',
        steps: [
          'Press Ctrl+K anywhere in the panel.',
          'Type at least two letters. Menu pages, actions (such as Upload document), records (employees, projects, vehicles, documents, requests…) and guides are shown.',
          'Use the up and down arrows to choose, Enter opens, Esc closes.',
          'With nothing typed you see recently opened records, actions and every page you can open.',
          'The star beside a page adds it to favourites.',
          'The ? key (when you are not typing in a field) opens the list of all shortcuts.',
        ],
        example:
          'Type visa: you immediately see documents with that word in the title or label, the guide about expiry dates and the Upload document action. Type hall: you find the project Hall B and its records.',
        tips: [
          'Results are only what your role may open.',
          'The document search covers the title, file name, owner and labels.',
          'Guides are also found by related words (such as upload, deadline, import).',
          'The Appearance button in the header (in the account menu on a phone) chooses light, dark or following the device; the choice is remembered.',
        ],
        keywords: ['search', 'ctrl+k', 'shortcuts', 'command', 'palette', 'find', 'quick', 'keyboard'],
      },
    },
  },
  {
    id: 'pocetna-od-jucer',
    group: 'work',
    path: paths.home,
    audience: staff,
    content: {
      sr: {
        title: 'Početna: šta se promijenilo od jučer',
        summary:
          'Uz brojeve na početnoj piše koliko su veći ili manji nego što ste ih vidjeli jučer, pa odmah znate da li ono što čeka raste ili se smanjuje.',
        steps: [
          'Otvorite Početnu. Uz broj u widgetu Zahtijeva pažnju, u kartici Danas na telefonu, uz Aktivne radnike, Otvorene radne naloge, Vozila i alate te Narudžbe pojavi se sitan natpis, npr. +2 od jučer.',
          'Boja govori šta promjena znači: zelena je bolje, crvena je lošije (više onoga što čeka odgovor, manje slobodnih vozila), siva je samo promjena (broj aktivnih radnika).',
          'Natpis nestaje kad je broj isti kao jučer. Klik na red ili pločicu vodi na listu gdje se to rješava.',
          'Ako izaberete poslovnu jedinicu u zaglavlju, brojevi se porede s jučerašnjim brojevima te iste jedinice.',
        ],
        example:
          'Jučer je 3 zahtjeva za odsustvo čekalo odgovor, danas ih je 5. Uz Zahtjevi za odsustvo piše crveno +2 od jučer: dvoje je novih, pa ih pogledajte prvo.',
        tips: [
          'Poredi se s onim što je vaš nalog poslednji put vidio jučer. Prvog dana korištenja, i dan poslije dana kad Početna nije otvarana, nema natpisa.',
          'Pamte se samo broj i dan, nikad sadržaj, i samo za vaš nalog; čuvaju se tri dana.',
          'Trošak i prihod već pokazuju promjenu u odnosu na prethodni mjesec ili razdoblje.',
        ],
        keywords: ['od jučer', 'promjena', 'početna', 'widget', 'poređenje', 'jučer', 'broj', 'raste', 'pada', 'trend'],
      },
      en: {
        title: 'Home: what changed since yesterday',
        summary:
          'Next to the figures on the home page it says how much larger or smaller they are than when you saw them yesterday, so you know at once whether what waits is growing or shrinking.',
        steps: [
          'Open Home. Next to a figure in the Needs attention widget, in the Today card on the phone, and next to Active employees, Open work items, Vehicles and tools, and Orders a small note appears, for example +2 since yesterday.',
          'The colour says what the change means: green is better, red is worse (more waiting for an answer, fewer free vehicles), grey is only a change (the number of active employees).',
          'The note disappears when the figure is the same as yesterday. A press on the row or the tile goes to the list where it is dealt with.',
          "If you choose a business unit in the header, the figures are compared with yesterday's figures of that same unit.",
        ],
        example:
          'Yesterday 3 leave requests were waiting for an answer, today there are 5. Leave requests shows a red +2 since yesterday: two are new, so look at them first.',
        tips: [
          'It is compared with what your account last saw yesterday. On the first day of use, and the day after a day when Home was not opened, there is no note.',
          'Only the number and the day are kept, never the content, and only for your account; they are kept for three days.',
          'Cost and income already show the change from the previous month or period.',
        ],
        keywords: ['since yesterday', 'change', 'home', 'widget', 'comparison', 'yesterday', 'figure', 'growing', 'falling', 'trend'],
      },
    },
  },
  {
    id: 'pocetna-widgeti',
    group: 'work',
    path: paths.home,
    audience: staff,
    content: {
      sr: {
        title: 'Početna: widgeti, Finansije i traka za prazno',
        summary:
          'Početna se sastavlja od widgeta koje birate. Novi nalog dobija šest najvažnijih; ostale dodajete, premještate i uklanjate sami.',
        steps: [
          'Pritisnite Dodaj widget i izaberite iz spiska. Widget uklanjate × na kartici, a premještate hvatanjem ručke s tačkicama.',
          'Finansije su jedna kartica s tri taba: Pregled (prihod, rashod, zarada u odnosu na prethodni period), Trend (po mjesecima ili u izabranom periodu) i Struktura (na šta odlazi novac). Dugme za postavke u Strukturi bira jedan projekat ili cijelu firmu. Period se bira na vrhu stranice.',
          'Widget kojem nema šta da pokaže postaje tanka traka s kvačicom i jednom rečenicom; kad ima sadržaja, sam se proširi.',
          'Na računaru je kartica visoka koliko njen sadržaj. Ako je razvučete po visini, ostaje kakvu ste je namjestili.',
          'Podešavanje sistema je mala značka desno iznad widgeta. Pritisak je otvara, a × je sakriva dok se ne pojavi nešto novo.',
        ],
        example:
          'Nemate nijednu poslovnu jedinicu, pa je Poslovne jedinice traka s „Još nema poslovnih jedinica” i vezom na strukturu firme. Kad dodate prvu, ista kartica pokaže jedinice i brojeve.',
        tips: [
          'Starih pet finansijskih widgeta zamijenila je jedna kartica Finansije; postojeći raspored je dobio jednu na mjestu prve.',
          'Nalog koji smije vidjeti samo postotke dobija postotke, bez tabova.',
          'Na telefonu se widgeti slažu u jedan stub; ispod kartice „Danas” widget „Još čeka” pokazuje ono što kartica ne nabraja.',
        ],
        keywords: ['početna', 'widget', 'raspored', 'finansije', 'trend', 'struktura', 'traka', 'prazno', 'značka', 'podešavanje'],
      },
      en: {
        title: 'Home: widgets, Finance and the strip for empty',
        summary:
          'The home page is built from widgets you choose. A new account gets the six most important; you add, move and remove the rest yourself.',
        steps: [
          'Press Add widget and pick from the list. Remove a widget with × on its card, and move it by grabbing the dotted handle.',
          'Finance is one card with three tabs: Overview (income, spending, profit against the previous period), Trend (by month or in the chosen period) and Structure (where the money goes). The settings button in Structure picks one project or the whole company. The period is chosen at the top of the page.',
          'A widget with nothing to show becomes a thin strip with a tick and one sentence; when there is something, it expands by itself.',
          'On the computer a card is as tall as its content. If you stretch it by height, it stays as you set it.',
          'System setup is a small badge above the widgets on the right. Pressing it opens it, and × hides it until something new comes up.',
        ],
        example:
          'You have no business unit yet, so Business units is a strip saying "No business units yet" with a link to the company structure. When you add the first, the same card shows the units and the figures.',
        tips: [
          'The five old finance widgets were replaced by the one Finance card; an existing layout got one in the place of the first.',
          'An account that may see only percentages gets percentages, without tabs.',
          'On the phone the widgets stack in one column; under the Today card the Still waiting widget shows what the card does not list.',
        ],
        keywords: ['home', 'widget', 'layout', 'finance', 'trend', 'structure', 'strip', 'empty', 'badge', 'setup'],
      },
    },
  },
  {
    id: 'widgeti-pregled',
    group: 'work',
    path: paths.home,
    audience: staff,
    content: {
      sr: {
        title: 'Widgeti: pregled i pažnja',
        summary:
          'Widgeti koji govore šta je danas važno: ključni brojevi, šta nekoga čeka, šta ističe, šta je novo i kako su podijeljene jedinice.',
        steps: [
          'Ključni pokazatelji. Pet brojeva o firmi na jednom mjestu, da za pola minute vidite stanje. Kako se računa: Trošak ovog mjeseca je ukupan trošak firme od 1. u mjesecu do danas (odobreni sati po stopi radnika, ručna plaćanja, izdat materijal s cijenom, opšti troškovi, smještaj, vozila i alati), uz promjenu u odnosu na ISTE dane prošlog mjeseca; vidi ga samo nalog s punim finansijskim pravom. Aktivnih radnika su radnici sa statusom Aktivan. Otvoreni radni nalozi su svi koji nisu Zatvoreni ni Otkazani (računaju se i Riješeni), a „u kašnjenju” su oni kojima je rok prije današnjeg dana. Vozila i alati dostupni su oni sa statusom Slobodno, od ukupnog broja. Sve se sužava na izabranu poslovnu jedinicu.',
          'Zahtijeva pažnju. Jedan spisak svega što nekoga čeka, tako da ništa ne propadne: svaka vrsta ima broj i vodi na stranicu gdje se rješava. Kako se računa: Pokazuje se samo ono što uloga može i riješiti. Vrste: zahtjevi za odsustvo na odobravanju; radni sati na pregledu (smjene u statusu Poslano); troškovi vozila na pregledu; narudžbe artikala na čekanju (Zatraženo); zahtjevi za povrat troškova (Zatraženo); zakasnjele fakture (izdate, rok prošao, nisu plaćene u cijelosti; samo uz pravo na Knjigu); zakasnjeli troškovi iz Evidencije (neplaćeni, rok prošao); DKV redovi koji traže pregled; rasporedi koje radnik nije potvrdio (počinju u narednih 7 dana ili traju, aktivan radnik); datumi vozila koji ističu (registracija, tehnički, osiguranje, servis u 30 dana ili prošli; jedan red po vozilu, vozila van upotrebe se ne računaju); uvjerenja radnika koja ističu (30 dana); dokumenti koji ističu (30 dana); zapisi za sređivanje; i, samo za administratora, servis za provjeru virusa koji ne odgovara. Uz svaki broj stoji „od jučer”. Sa izabranom poslovnom jedinicom broje se samo njene stavke; servis za viruse, zapisi za sređivanje i DKV redovi bez vozila (nepoznata kartica) pripadaju firmi u cjelini. Na telefonu je ovo „Još čeka” i izostavlja prve tri vrste, koje već nabraja kartica „Danas”.',
          'Dokumenti koji uskoro ističu. Da nijedan dokument (lična karta, dozvola, certifikat, osiguranje) ne istekne neprimijećen. Kako se računa: Dokumenti s datumom isteka u narednih 30 dana ili već istekli, najbliži prvo (do 8). Crveno je 7 dana ili manje, ili prošlo; dani se broje po kalendaru organizacije. Sa izabranom poslovnom jedinicom: dokumenti njenih radnika, gradilišta, vozila i alata. Kad nema ništa, kartica je jedan red.',
          'Obavještenja i oglasna tabla. Šta je novo za vas: obavještenja koja niste otvorili i poslednje objave firme. Kako se računa: Broj je Vaših nepročitanih obavještenja (lični je, ne zavisi od poslovne jedinice). Ispod su posljednjih 5 objava s oglasne ploče, koje su za cijelu firmu.',
          'Poslovne jedinice. Da vlasnik s više jedinica vidi koliko je koja velika. Kako se računa: Aktivne jedinice kao stablo: ko je šef i koliko radnika (trenutno zaposlenih u njoj) i gradilišta ima, računajući i jedinice ispod nje. Stubići su u odnosu na najveću. Bez jedinica je jedan red s vezom na strukturu firme.',
        ],
        example:
          'Dokumenti ističu za 12 dana, a tri zahtjeva za odsustvo čekaju: „Zahtijeva pažnju” ih nabroji, a pritisak na red otvara listu gdje se rješavaju.',
        tips: [
          'Brojevi se sužavaju na poslovnu jedinicu izabranu u zaglavlju; „od jučer” se poredi s onim što je Vaš nalog vidio jučer.',
          '„Danas”, „ovaj mjesec” i sati računaju se po vremenskoj zoni organizacije, koja se podešava u Podešavanjima firme.',
        ],
        keywords: ['overview', 'brojevi', 'pažnja', 'widget', 'dokumenti', 'ključni', 'pokazatelji', 'jedinice', 'oglasna'],
      },
      en: {
        title: 'Widgets: overview and attention',
        summary:
          'Widgets that say what matters today: the key figures, what is waiting for someone, what is running out, what is new and how the units divide.',
        steps: [
          'Key figures. Five figures about the company in one place, so you can see how things stand in half a minute. How it is counted: Cost this month is the company\'s whole cost from the 1st of the month to today (approved hours at each person\'s rate, manual pay, issued material with a price, general costs, housing, vehicles and tools), with the change against the SAME days of last month; only an account with the full finance right sees it. Active employees are those with the status Active. Open work items are all that are not Closed or Cancelled (Resolved ones count), and "overdue" are those whose deadline is before today. Vehicles and tools available are those with the status Available, out of the total. Everything narrows to the chosen business unit.',
          'Needs attention. One list of everything that is waiting for someone, so nothing is missed: each kind has a number and leads to the page where it is dealt with. How it is counted: Only what the role can act on is shown. Kinds: leave requests to answer; hours to review (shifts with the status Submitted); vehicle costs to review; article orders waiting (Requested); refund requests (Requested); late invoices (issued, past due, not paid in full; only with the right to the Book); late costs from the Book (unpaid, past due); DKV rows that need a look; postings the worker has not confirmed (starting within 7 days or running, active worker); vehicle dates running out (registration, inspection, insurance, service within 30 days or past; one row per vehicle, vehicles out of service are left out); workers\' certificates running out (30 days); documents running out (30 days); records to tidy; and, for an administrator only, the virus scanner not answering. Each number carries "since yesterday". With a business unit chosen only its items are counted; the virus scanner, the records to tidy and DKV rows with no vehicle (unknown card) belong to the company as a whole. On the phone this is "Still waiting" and leaves out the first three kinds, which the Today card already lists.',
          'Documents expiring soon. So that no document (ID, permit, certificate, insurance) runs out unnoticed. How it is counted: Documents with an expiry date within the next 30 days or already past, nearest first (up to 8). Red is 7 days or fewer, or past; days are counted on the organisation\'s calendar. With a business unit chosen: the documents of its people, sites, vehicles and tools. When there is nothing, the card is one line.',
          'Notifications and bulletin board. What is new for you: notifications you have not opened and the company\'s latest posts. How it is counted: The number is your own unread notifications (personal, not tied to a business unit). Below are the latest 5 posts of the bulletin board, which are for the whole company.',
          'Business units. So an owner with several units can see how large each one is. How it is counted: Active units as a tree: who heads each, and how many employees (currently employed in it) and sites it has, counting the units under it. The bars are against the largest. With no units it is one line with a link to the company structure.',
        ],
        example:
          'A document runs out in 12 days and three leave requests are waiting: "Needs attention" lists them, and a press on the row opens the list where they are dealt with.',
        tips: [
          'The numbers narrow to the business unit chosen in the header; "since yesterday" compares with what your account saw yesterday.',
          '"Today", "this month" and hours are counted in the organisation\'s time zone, which is set in the company settings.',
        ],
        keywords: ['overview', 'figures', 'attention', 'widget', 'documents', 'key', 'units', 'bulletin'],
      },
    },
  },
  {
    id: 'widgeti-ljudi',
    group: 'work',
    path: paths.home,
    audience: staff,
    content: {
      sr: {
        title: 'Widgeti: ljudi i rad',
        summary:
          'Widgeti o radnicima: ko je na terenu, koliko je odrađeno, ko je odsutan i šta traže.',
        steps: [
          'Prisutnost danas. Ko je sada na terenu i koliko je danas odrađeno. Kako se računa: Prsten i „na terenu” su radnici s otvorenom smjenom (prijavljeni, nisu odjavljeni), od aktivnih radnika; ako je prijavljenih više nego aktivnih, imenilac je broj prijavljenih. „Sati danas” su završene smjene koje se preklapaju s današnjim danom organizacije (trajanje minus pauza) plus koliko traju smjene koje još traju. „Čekaju odobrenje” su ti završeni sati u statusu Poslano. Lista su do 8 najranije prijavljenih. „Danas” je dan u vremenskoj zoni organizacije, od njene ponoći do sljedeće.',
          'Radna snaga. Raspoloživa radna snaga u jednom pogledu: ko radi, ko čeka odluku o odsustvu, ko je odsutan. Kako se računa: Veliki broj su radnici s otvorenom smjenom, „od N aktivnih” su radnici sa statusom Aktivan. Traka: Na gradilištu (prijavljeni), Zahtjevi na čekanju (zahtjevi za odsustvo u statusu Zahtjev) i Na odsustvu danas (odobrena odsustva čiji period obuhvata današnji dan organizacije). Trake po projektima su broj prijavljenih na svakom (šest najvećih). Ispod su prva najviše 5 zahtjeva za odsustvo na čekanju. Sa izabranom poslovnom jedinicom broji se samo ona.',
          'Zahtjevi za odsustvo. Odgovorite na zahtjeve za odsustvo bez odlaska na drugu stranicu. Kako se računa: Zahtjevi u statusu Zahtjev, s tipom, periodom i brojem dana; kvačica odobrava, krstić odbija (traži razlog). Odgovara samo administrator i nikad na vlastiti zahtjev. Isti odgovor odmah spušta brojeve u meniju i u „Zahtijeva pažnju”.',
          'Narudžbe. Zahtjevi radnika za artikle (odjeća, obuća, šljemovi, alat) koji još nisu u njihovim rukama. Kako se računa: Tri broja su brojevi koje daje server po koraku: Zatraženo, Naručeno, U dostavi (ne računa se Isporučeno, Odbijeno ni Otkazano). Ispod je 5 najnovijih otvorenih narudžbi sa sljedećim korakom na jedan pritisak. „Hitno” je oznaka koju je postavio onaj ko traži. Uz Zatraženo stoji „od jučer”. Sa izabranom poslovnom jedinicom: narudžbe njenih gradilišta.',
          'Sedmični izvještaji. Šta čeka kancelariju: izvještaji za pregled, vraćeni na korekciju i gradilišta koja kasne. Kako se računa: Tri broja su brojevi koje daje server: Čeka pregled (status Poslato), Potrebna korekcija (vraćeni poslovođi, čeka se novi) i Kasni. Gradilište kasni ako je prošle sedmice (ponedjeljak do nedjelje) imalo raspoređene radnike, a do ponedjeljka u 12:00 po vremenu organizacije nema izvještaja; izvještaj vraćen na korekciju se računa kao poslat. Lista prvo pokazuje gradilišta koja kasne (s poslovođom), zatim najranije poslate izvještaje. Pregled i odobravanje su na stranici Sedmični izvještaji.',
        ],
        example:
          'Osam radnika je prijavljeno, a dva sata čekaju odobrenje: „Prisutnost danas” pokazuje prsten 8 od 16, „7h 30min danas” i „2 čekaju odobrenje”.',
        tips: [
          'Brojevi se sužavaju na poslovnu jedinicu izabranu u zaglavlju; „od jučer” se poredi s onim što je Vaš nalog vidio jučer.',
          '„Danas”, „ovaj mjesec” i sati računaju se po vremenskoj zoni organizacije, koja se podešava u Podešavanjima firme.',
        ],
        keywords: ['prisutnost', 'radna snaga', 'odsustvo', 'narudžbe', 'sati', 'radnici', 'smjena', 'zahtjevi'],
      },
      en: {
        title: 'Widgets: people and work',
        summary:
          'Widgets about the workers: who is on site, how much has been worked, who is away and what they are asking for.',
        steps: [
          'Attendance today. Who is on site now and how much has been worked today. How it is counted: The ring and "on site" are the workers with an open shift (clocked in, not out), out of the active workers; if more are clocked in than are active, the denominator is the number clocked in. "Hours today" are the finished shifts that overlap today on the organisation\'s calendar (duration less break) plus how long the shifts still running have run. "Waiting for approval" are those finished hours with the status Submitted. The list is up to 8 who clocked in earliest. "Today" is the day in the organisation\'s time zone, from its midnight to the next.',
          'Workforce. The available workforce in one look: who is working, who is waiting for a leave decision, who is away. How it is counted: The large number is the workers with an open shift, "of N active" the workers with the status Active. The bar: On site (clocked in), Requests waiting (leave requests with the status Requested) and On leave today (approved leave whose period covers the organisation\'s today). The bars per project are the number clocked in on each (the six largest). Below are the first 5 leave requests waiting. With a business unit chosen only it is counted.',
          'Leave requests. Answer leave requests without going to another page. How it is counted: Requests with the status Requested, with the type, period and number of days; the tick approves, the cross rejects (a reason is asked for). Only an administrator answers, and never their own request. The same answer drops the numbers in the menu and in "Needs attention" at once.',
          'Orders. Workers\' requests for articles (clothing, footwear, helmets, tools) that are not yet in their hands. How it is counted: The three numbers are the server\'s own counts per step: Requested, Ordered, In delivery (Delivered, Rejected and Cancelled are not counted). Below are the 5 newest open orders with the next step one press away. "Urgent" is a mark set by whoever asks. Requested carries "since yesterday". With a business unit chosen: the orders of its sites.',
          'Weekly reports. What waits for the office: reports to review, reports sent back and sites that are late. How it is counted: The three numbers are the server\'s own counts: Waiting for review (status Submitted), Needs correction (sent back to the foreman, a new one is awaited) and Late. A site is late if it had workers posted to it last week (Monday to Sunday) and has no report by Monday 12:00 organisation time; a report sent back for correction counts as sent. The list shows the late sites first (with the foreman), then the oldest reports sent. Review and approval are on the Weekly reports page.',
        ],
        example:
          'Eight workers are clocked in and two sets of hours are waiting for approval: "Attendance today" shows the ring 8 of 16, "7h 30m today" and "2 waiting for approval".',
        tips: [
          'The numbers narrow to the business unit chosen in the header; "since yesterday" compares with what your account saw yesterday.',
          '"Today", "this month" and hours are counted in the organisation\'s time zone, which is set in the company settings.',
        ],
        keywords: ['attendance', 'workforce', 'leave', 'orders', 'hours', 'workers', 'shift', 'requests'],
      },
    },
  },
  {
    id: 'widgeti-projekti',
    group: 'work',
    path: paths.home,
    audience: staff,
    content: {
      sr: {
        title: 'Widgeti: projekti i oprema',
        summary:
          'Widgeti o gradilištima i opremi: gdje se radi, koliko je naplaćeno, ko prelazi budžet i šta je slobodno.',
        steps: [
          'Vozila i alati. Šta je slobodno, šta izdato, a šta ne radi. Kako se računa: Dvije trake, za vozila i za alate: broj po statusu (vozila: Slobodno, Zaduženo, Na servisu, Van upotrebe, Iznajmljeno; alati: Slobodan, Zadužen, Na popravci, Izgubljen, Otpisan, Iznajmljen), kao brojevi koje daje server, pa flota veća od sto stavki ne staje na sto. Ispod su po imenu vozila Van upotrebe i alati Na popravci ili Izgubljeni. Sa izabranom poslovnom jedinicom: njena vozila i alati.',
          'Aktivni projekti. Gdje se radi i šta traži pogled: projekti bez ekipe i oni kojima ističe rok. Kako se računa: Oznake su broj projekata po fazi (Planiran, Aktivan, Na čekanju, Završen, Otkazan; prikazuju se faze koje imaju projekata), brojevi koje daje server. Lista su svi Aktivni projekti: prvo oni bez radnika („Bez ekipe”), zatim po roku; oznake „Završava za N dana” (14 dana ili manje) i „Rok je prošao” računaju se po kalendaru organizacije. Sa izabranom poslovnom jedinicom: njeni projekti.',
          'Projekti — realizacija. Koliko je od ugovorenog naplaćeno i na šta ove godine odlazi novac. Kako se računa: Do 5 projekata s ugovorenom vrijednošću, po udjelu realizacije: zbir uplata naručioca do danas podijeljen vrijednošću ugovora (traka stane na 100%, a veći udio je zelen i vidi se u broju). Ispod: sastav troška cijele firme od 1. januara (rad, ručna plaćanja, materijal, opšti troškovi, smještaj, vozila, alati) i realizovan prihod po mjesecima ove godine, zbir uplata po projektima. Samo uz puno finansijsko pravo.',
          'Projekti van budžeta. Upozorenje prije nego što projekat pređe budžet. Kako se računa: Projekti koji nisu Završeni ni Otkazani, a imaju budžet ili vrijednost ugovora (mjeri se prema onom što je izabrano na projektu, a zadano je budžet). Potrošeno je ukupan trošak projekta od početka do danas podijeljen granicom. Upozorenje je od praga koji je zadan na projektu (zadano 80%), a „prekoračen” od 100%. Ne prati period s vrha stranice. Kad nema projekata s granicom ili su svi ispod nje, kartica je jedan red.',
          'Projekt u fokusu. Jedan projekat pod povećalom. Kako se računa: Projekat birate u postavkama kartice. Za izabrani period i „od početka”: prihod (uplate), rashod (troškovi projekta), zarada i marža; udio budžeta koji je potrošen (rashod od početka / budžet) i udio ugovora koji je naplaćen (prihod od početka / vrijednost ugovora). Samo uz puno finansijsko pravo.',
          'Mapa uživo. Gdje su ljudi u ovom trenutku. Kako se računa: Posljednja poznata lokacija svakog aktivnog radnika koji prijavljuje lokaciju; broj je koliko ih je na mapi. Sa izabranom poslovnom jedinicom: radnici koje ona zapošljava. Potreban je Google Maps ključ.',
        ],
        example:
          'Projekat s budžetom 28.000 EUR potrošio je 25.200: u „Projektima van budžeta” je na 90% i žut, a na 100% postaje crven „prekoračen”.',
        tips: [
          'Brojevi se sužavaju na poslovnu jedinicu izabranu u zaglavlju; „od jučer” se poredi s onim što je Vaš nalog vidio jučer.',
          '„Danas”, „ovaj mjesec” i sati računaju se po vremenskoj zoni organizacije, koja se podešava u Podešavanjima firme.',
        ],
        keywords: ['projekti', 'realizacija', 'budžet', 'vozila', 'alati', 'mapa', 'gradilište', 'fokus'],
      },
      en: {
        title: 'Widgets: projects and equipment',
        summary:
          'Widgets about sites and equipment: where work is going on, how much has been collected, who is going over budget and what is free.',
        steps: [
          'Vehicles and tools. What is free, what is issued and what is not working. How it is counted: Two bars, for vehicles and for tools: the number per status (vehicles: Available, Assigned, In service, Out of service, Rented out; tools: Available, Assigned, Under repair, Lost, Retired, Rented out), as the server\'s own counts, so a fleet of more than a hundred is not cut at a hundred. Below are, by name, the vehicles Out of service and the tools Under repair or Lost. With a business unit chosen: its vehicles and tools.',
          'Active projects. Where work is going on and what needs a look: projects with nobody on them and those whose deadline is near. How it is counted: The tags are the number of projects per stage (Planned, Active, On hold, Completed, Cancelled; the stages that have projects are shown), the server\'s own counts. The list is all the Active projects: first those with no workers ("No crew"), then by deadline; the marks "Ends in N days" (14 days or fewer) and "Past its end date" are counted on the organisation\'s calendar. With a business unit chosen: its projects.',
          'Projects — realization. How much of what was contracted has been collected, and where the money goes this year. How it is counted: Up to 5 projects with a contract value, by share realized: the sum of the customer\'s payments to date divided by the contract value (the bar stops at 100%, a larger share is green and shows in the number). Below: the make-up of the whole company\'s cost since 1 January (labour, manual pay, material, general costs, housing, vehicles, tools) and the realized income per month this year, the sum of payments per project. Only with the full finance right.',
          'Projects over budget. A warning before a project goes over its budget. How it is counted: Projects that are not Completed or Cancelled and have a budget or a contract value (measured against what is chosen on the project; the default is the budget). Spent is the project\'s whole cost from its start to today divided by the limit. The warning starts at the threshold set on the project (default 80%), and "over" is from 100%. It does not follow the period at the top of the page. With no project with a limit, or all below it, the card is one line.',
          'Project in focus. One project under the magnifying glass. How it is counted: You choose the project in the card\'s settings. For the chosen period and "since the start": income (payments), spending (the project\'s costs), profit and margin; the share of the budget spent (spending since the start / budget) and the share of the contract collected (income since the start / contract value). Only with the full finance right.',
          'Live map. Where people are at this moment. How it is counted: The last known location of every active worker who reports one; the number is how many are on the map. With a business unit chosen: the workers it employs. A Google Maps key is needed.',
        ],
        example:
          'A project with a budget of 28,000 EUR has spent 25,200: in "Projects over budget" it is at 90% and amber, and at 100% it turns red "over".',
        tips: [
          'The numbers narrow to the business unit chosen in the header; "since yesterday" compares with what your account saw yesterday.',
          '"Today", "this month" and hours are counted in the organisation\'s time zone, which is set in the company settings.',
        ],
        keywords: ['projects', 'realization', 'budget', 'vehicles', 'tools', 'map', 'site', 'focus'],
      },
    },
  },
  {
    id: 'widgeti-novac',
    group: 'work',
    path: paths.home,
    audience: moneyView,
    content: {
      sr: {
        title: 'Widgeti: novac',
        summary:
          'Widgeti o novcu firme: prihod, rashod, zarada i njihova raspodjela. Vidi ih samo nalog s finansijskim pravom (nalog s pravom na statistiku vidi postotke).',
        steps: [
          'Finansije. Novac firme na jednom mjestu, u tri pogleda. Kako se računa: Pregled: prihod je zbir uplata po projektima i ostalih prihoda firme u periodu; rashod je ukupan trošak firme u periodu (isti trošak koji je u Ključnim pokazateljima); zarada je prihod minus rashod; marža je zarada kao dio prihoda. Uz svaki iznos je promjena u odnosu na isti broj dana neposredno prije perioda. Trend: „Po mjesecima” su poslednjih 6 mjeseci (broj je ovaj mjesec do danas, s promjenom prema istim danima prošlog mjeseca); „U periodu” su stubići po danima, sedmicama ili mjesecima prema dužini perioda, uz prosjek (ukupno podijeljeno brojem stubića) i najviši. Struktura: raspodjela rashoda po vrstama (rad, ručna plaćanja, materijal, opšti troškovi, smještaj, vozila, alati), za cijelu firmu ili jedan projekat (postavke). Nalog koji smije vidjeti samo postotke dobija promjene i udjele u postotku, bez iznosa. Period se bira na vrhu stranice.',
          'Prihod i rashod. Da vidite jesu li mjeseci, sedmice ili dani u plusu. Kako se računa: Par stubića po danu, sedmici ili mjesecu izabranog perioda: prihod (uplate po projektima i ostali prihodi) i rashod (ukupan trošak firme tog dana). Ispod je zarada za cijeli period, zbir stubića. Samo uz puno finansijsko pravo.',
          'Najveći troškovi po projektu. Gdje novac najviše odlazi. Kako se računa: Projekti koji su u izabranom periodu najviše koštali (prvih 5 ili 10, postavka kartice), najveći prvi; svaka traka je u odnosu na najveći. Prikazuju se projekti s troškom većim od nule. Samo uz puno finansijsko pravo.',
          'Zarada po projektu. Koji projekti zarađuju, a koji gube. Kako se računa: Tabela po projektu za izabrani period: prihod, rashod, zarada i marža, sortirana po zaradi od najvećeg gubitka; svaka kolona se može sortirati. Redovi „Nisu prikazani projekti” i „Bez projekta” (trošak i prihod koji ne pripadaju nijednom projektu) i ukupno firme sabiraju se tačno u zbir. Samo uz puno finansijsko pravo.',
        ],
        example:
          'Prihod 66.420,54, rashod 6.968,84: zarada je 59.451,70 i marža 89,5% (zarada kao dio prihoda). Isti rashod je u Ključnim pokazateljima i u „Prihodu i rashodu”.',
        tips: [
          'Brojevi se sužavaju na poslovnu jedinicu izabranu u zaglavlju; „od jučer” se poredi s onim što je Vaš nalog vidio jučer.',
          '„Danas”, „ovaj mjesec” i sati računaju se po vremenskoj zoni organizacije, koja se podešava u Podešavanjima firme.',
        ],
        keywords: ['finansije', 'prihod', 'rashod', 'zarada', 'marža', 'trend', 'struktura', 'novac'],
      },
      en: {
        title: 'Widgets: money',
        summary:
          'Widgets about the company\'s money: income, spending, profit and how they divide. Only an account with the finance right sees them (an account with the statistics right sees percentages).',
        steps: [
          'Finance. The company\'s money in one place, in three views. How it is counted: Overview: income is the sum of payments per project and the company\'s other income in the period; spending is the company\'s whole cost in the period (the same cost as in Key figures); profit is income less spending; margin is profit as a share of income. Each amount carries the change against the same number of days just before the period. Trend: "By month" is the last 6 months (the number is this month so far, with the change against the same days of last month); "In the period" is bars per day, week or month depending on the period\'s length, with the average (total divided by the number of bars) and the highest. Structure: how spending divides by kind (labour, manual pay, material, general costs, housing, vehicles, tools), for the whole company or one project (settings). An account that may see only percentages gets the changes and shares in percent, with no amounts. The period is chosen at the top of the page.',
          'Income vs spending. To see whether months, weeks or days are in the black. How it is counted: A pair of bars per day, week or month of the chosen period: income (payments per project and other income) and spending (the company\'s whole cost for that day). Below is the profit for the whole period, the sum of the bars. Only with the full finance right.',
          'Top projects by spending. Where the money goes the most. How it is counted: The projects that cost the most in the chosen period (the top 5 or 10, a setting of the card), largest first; each bar is against the largest. Projects with a cost above zero are shown. Only with the full finance right.',
          'Profit by project. Which projects earn and which lose. How it is counted: A table per project for the chosen period: income, spending, profit and margin, sorted by profit from the biggest loss; every column can be sorted. The rows "Projects not shown" and "No project" (cost and income that belong to no project) and the company\'s total add up exactly. Only with the full finance right.',
        ],
        example:
          'Income 66,420.54, spending 6,968.84: profit is 59,451.70 and the margin 89.5% (profit as a share of income). The same spending is in Key figures and in "Income vs spending".',
        tips: [
          'The numbers narrow to the business unit chosen in the header; "since yesterday" compares with what your account saw yesterday.',
          '"Today", "this month" and hours are counted in the organisation\'s time zone, which is set in the company settings.',
        ],
        keywords: ['finance', 'income', 'spending', 'profit', 'margin', 'trend', 'structure', 'money'],
      },
    },
  },
  {
    id: 'odsustva-pregled',
    group: 'work',
    path: paths.absences,
    audience: office,
    content: {
      sr: {
        title: 'Odsustva: pregled zahtjeva i drugi datum',
        summary:
          'Zahtjev za odsustvo otvorite dvoklikom da vidite razlog i stanje godišnjeg, pa ga odobrite, odbijte ili radniku ponudite drugi datum.',
        steps: [
          'Otvorite Planiranje, pa Odsustva. Dvoklik (na telefonu dodir) na red otvara pregled: razlog radnika, termin, stanje godišnjeg, ko je podnio zahtjev i ko je o njemu odlučio.',
          'Iz pregleda zahtjev na čekanju odobrite ili odbijte (odbijanje traži obrazloženje).',
          'Ako termin godišnjeg ne odgovara planu, pritisnite Predloži drugi datum, upišite nove datume i, po želji, poruku radniku.',
          'Radnik na svom ekranu Moj rad vidi oba termina i bira Prihvatam ili Ostajem pri svom.',
          'Kad radnik prihvati, mijenjaju se samo datumi. Zahtjev ostaje na čekanju dok ga vi ne odobrite.',
          'Ako radnik ostane pri svom, zahtjev se vraća vama na odluku: odobrite, odbijte ili predložite novi termin.',
        ],
        example:
          'Radnik traži godišnji od 26. do 30. decembra, a te sedmice je velika isporuka. U pregledu pritisnete Predloži drugi datum, upišete 14. do 18. decembra i poruku Tada je velika isporuka, molimo ranije. Radnik prihvati, a vi zatim odobrite novi termin.',
        tips: [
          'Drugi datum se nudi za godišnji odmor koji čeka ili je već odobren, a dok jedan prijedlog čeka odgovor ne može se dati drugi.',
          'Ako sami odlučite o zahtjevu dok prijedlog čeka, prijedlog se briše.',
          'Red se otvara i tasterom Enter. Isti način otvaranja (dvoklik) radi i na listama narudžbi, refundacija, zahtjeva za dokumente, sedmičnih izvještaja, zadataka i faktura.',
          'Predlagati smiju svi koji mogu odobriti ili odbiti odsustvo.',
        ],
        keywords: ['odsustvo', 'godišnji', 'drugi datum', 'prijedlog', 'pregled', 'dvoklik', 'razlog', 'termin', 'zahtjev'],
      },
      en: {
        title: 'Absences: opening a request and proposing other dates',
        summary:
          'Double-click a request for time off to see the reason and the leave balance, then approve it, refuse it or offer the worker other dates.',
        steps: [
          'Open Planning, then Absences. A double-click (a tap on the phone) on a row opens a preview: the worker\'s reason, the dates, the leave balance, who submitted the request and who decided it.',
          'From the preview approve or refuse a waiting request (refusing needs a reason).',
          'If the dates of annual leave do not fit the plan, press Propose another date, enter the new dates and, if you like, a message to the worker.',
          'The worker sees both dates on their My work screen and chooses Accept or Keep my dates.',
          'When the worker accepts, only the dates change. The request stays waiting until you approve it.',
          'If the worker keeps their dates, the request comes back to you to decide: approve, refuse or propose new dates.',
        ],
        example:
          'A worker asks for annual leave from 26 to 30 December, but that week has a big delivery. In the preview you press Propose another date, enter 14 to 18 December and the message Big delivery that week, please earlier. The worker accepts, and you then approve the new dates.',
        tips: [
          'Other dates can be offered for annual leave that is waiting or already approved, and while one proposal waits for an answer another cannot be made.',
          'If you decide the request yourself while a proposal waits, the proposal is removed.',
          'A row also opens with the Enter key. The same way of opening (double-click) works on the lists of orders, refunds, document requests, weekly reports, tasks and invoices.',
          'Anyone who can approve or refuse absences may propose.',
        ],
        keywords: ['absence', 'leave', 'annual', 'other dates', 'proposal', 'preview', 'double-click', 'reason', 'request'],
      },
    },
  },
  {
    id: 'koferi-alat',
    group: 'work',
    path: paths.tools,
    audience: office,
    content: {
      sr: {
        title: 'Koferi s alatom: sastav, nestanak, kvar i kopiranje',
        summary:
          'Kofer je alat koji ima popis onoga što je u njemu, sa količinom i cijenom svake stavke. Uvijek se zna šta kofer sadrži, šta fali i šta se kome duguje.',
        steps: [
          'Napravite kofer: Alati, Dodaj alat, pa označite „Ovo je kofer s više alata“. To se kasnije ne mijenja.',
          'Otvorite kofer i u kartici Sastav kofera dodajte stavke: naziv, količina i cijena jednog komada. Zbir je vrijednost kofera. Stavku izmijenite dvostrukim klikom ili s menija (tri tačke).',
          'Kad stavka nestane: meni stavke, Prijavi da nedostaje. Zatim Zaduži radnika (cijena ide radniku, a vi je kasnije označite kao Naplaćeno), Otpiši (niko se ne zadužuje) ili Radnik kupio zamjenu (birate Refundirati radniku ili Bez refundacije ako je štetu napravio radnik; pri refundaciji birate Uz platu ili Gotovinom na ruke, a vi iznos označite kao Isplaćeno kad ga isplatite). Iznos je unaprijed puna cijena i možete ga promijeniti.',
          'Kad se stavka pokvari: Prijavi kvar. Pokvarena stavka mora doći do uprave, pa kad stigne izaberite Uprava primila pokvarenu stavku. Tek tada je možete otpisati, vratiti u kofer ili označiti zamjenu koju je radnik kupio.',
          'Zaduženje i refundacija se računaju radniku koji drži kofer. Ako ga niko ne drži, ili je kriv neko drugi, izaberite radnika u prozoru.',
          'Kopiranje: u kofer ili alat kliknite Kopiraj. Upišite koliko primjeraka, naziv s oznakom {n} za broj (npr. „Kofer električara E-{n}“) i od kog broja počinje. Svaki primjerak dobija novi naziv i novi QR kod, a sastav i cijene se kopiraju ako to izaberete.',
        ],
        example:
          'Kofer električara E-014 ima 12 stavki i vrijedi 186 KM. Marko prijavi da su nestala kliješta (12 KM). Zadužite ga za iznos, a kad ga naplatite, kliknete Naplaćeno. Zatim kopirate kofer 3 puta i dobijete E-015, E-016 i E-017, svaki s novim QR kodom.',
        tips: [
          'Serijski broj, ko drži kofer, istorija i dokumenti se ne kopiraju. Novi primjerak kreće slobodan.',
          'Stavka koja je uklonjena iz popisa ostaje u istoriji kofera.',
          'Cijene se mogu izostaviti pri kopiranju, pa ih upišete poslije.',
          'Platforma sama ne isplaćuje: bilježi šta se kome duguje i kako. Uz platu znači da kancelarija iznos uključi u platu radnika pa označi Isplaćeno.',
        ],
        keywords: ['kofer', 'alat', 'sastav', 'stavke', 'nestalo', 'kvar', 'zaduženje', 'refundacija', 'kopiranje', 'qr', 'inventar'],
      },
      en: {
        title: 'Tool cases: contents, missing and broken items, copying',
        summary:
          'A case is a tool that has a list of what is inside it, with a count and a price for each item. You always know what the case holds, what is missing and what is owed to whom.',
        steps: [
          'Create a case: Tools, Add tool, then tick "This is a case with several tools". It cannot be changed later.',
          'Open the case and in the card What is in the case add items: name, count and the price of one piece. The total is the worth of the case. Change an item by double-clicking it or from its menu (three dots).',
          'When an item goes missing: item menu, Report missing. Then Charge the worker (the price goes to the worker, and you later mark it Collected), Write off (nobody is charged) or Worker bought a replacement (you choose Refund the worker, or No refund if the worker caused the damage; for a refund you choose With the pay or In cash, and you mark the amount Paid out when you pay it). The amount starts as the full price and you can change it.',
          'When an item breaks: Report broken. A broken item has to reach the office; when it does choose Office received the broken item. Only then can you write it off, put it back in the case or mark a replacement the worker bought.',
          'A charge and a refund are about the worker who holds the case. If nobody holds it, or somebody else is responsible, choose the worker in the window.',
          'Copying: in a case or a tool click Copy. Enter how many, a name with {n} for the number (for example "Electrician case E-{n}") and the number to start at. Every copy gets a new name and a new QR code, and the contents and prices are copied if you choose so.',
        ],
        example:
          'Electrician case E-014 has 12 items and is worth 186 KM. Marko reports the pliers (12 KM) missing. You charge him the amount, and when you collect it you click Collected. Then you copy the case 3 times and get E-015, E-016 and E-017, each with a new QR code.',
        tips: [
          'Serial number, holder, history and documents are not copied. A new copy starts free.',
          'An item removed from the list stays in the history of the case.',
          'Prices can be left out when copying, and entered afterwards.',
          'The platform does not pay out by itself: it records what is owed to whom and how. With the pay means the office puts the amount into the worker\'s pay and then marks it Paid out.',
        ],
        keywords: ['case', 'tool', 'contents', 'items', 'missing', 'broken', 'charge', 'refund', 'copy', 'qr', 'inventory'],
      },
    },
  },
  {
    id: 'brzi-unos',
    group: 'work',
    path: paths.vehiclesQuickEntry,
    audience: office,
    content: {
      sr: {
        title: 'Brzi unos vozila i alata, i kupac uz projekat',
        summary:
          'Brzi unos je tabela u kojoj se sva polja vozila ili alata mijenjaju na mjestu. Uz ime projekta svugdje piše i kupac.',
        steps: [
          'Otvorite Vozila ili Alati, pa kliknite Brzi unos.',
          'Kliknite ćeliju i pišite. Tab vodi udesno, Enter nadolje. Datumi se pišu kao 2027-03-31. Izmijenjene ćelije dobijaju plavi rub.',
          'Za istu vrijednost u više redova označite redove, izaberite polje i vrijednost, pa Primijeni na označene. Vrijednost se upiše u izabrane redove, a tek tada je snimate.',
          'Snimi izmjene šalje samo redove koje ste mijenjali. Ako neki red ne uspije, piše koji i zašto, a ostali su snimljeni.',
          'Zaposleni: Ljudi, Zaposleni, Brzi unos. Osnovni podaci se mijenjaju u ćeliji. Dugme Cijene sata (za one s pravom na finansije) mijenja cijene više radnika: datum Važi od, pa Povećaj za %, za iznos ili Postavi tačan iznos, Primijeni na označene, Pregled i snimi. Dosadašnja cijena se zatvara dan prije novog datuma.',
          'Zaglavlje vozila i alata pokazuje VIN ili serijski broj, QR, ko ih drži i na kom su projektu.',
          'Uz ime projekta (raspored, liste, sati, materijal, alati, vozila, Knjiga troškova, Evidencija, smještaj) piše i kupac ljubičastom bojom. Projekat bez kupca pokazuje „Bez kupca“, pa se vidi šta treba popuniti. Kupac s upisanom državom (Kupci, polje Država) ima zastavicu i oznaku (npr. CH); filter Država kupca je na listi projekata, a Predloži iz projekata na listi kupaca nudi državu gradilišta kao prijedlog za potvrdu.',
        ],
        example:
          'Pet vozila ima osiguranje do 31. marta. U Brzom unosu vozila označite petoro, izaberete Osiguranje do, upišete 2027-03-31, kliknete Primijeni na 5 i Snimi izmjene.',
        tips: [
          'Brzi unos je i u Ctrl+K: upišite „brzi unos“.',
          'Kupac se uzima sa projekta. Da ga promijenite, izmijenite projekat.',
          'Lijepljenje iz Excela i skeniranje QR u tabeli još nisu dodati.',
        ],
        keywords: ['brzi unos', 'tabela', 'masovno', 'radnici', 'zaposleni', 'cijena sata', 'povišica', 'vozila', 'alati', 'datumi', 'registracija', 'osiguranje', 'kupac', 'projekat'],
      },
      en: {
        title: 'Quick entry of vehicles and tools, and the customer next to the project',
        summary:
          'Quick entry is a table in which every field of the vehicles or the tools is changed in place. The customer is written next to the project name everywhere.',
        steps: [
          'Open Vehicles or Tools, then click Quick entry.',
          'Click a cell and type. Tab moves right, Enter moves down. Dates are typed like 2027-03-31. Changed cells get a blue edge.',
          'For the same value in several rows tick the rows, choose the field and the value, then Apply to selected. The value is written into the chosen rows, and only then do you save.',
          'Save changes sends only the rows you changed. If a row fails it says which and why, and the others are saved.',
          'Employees: People, Employees, Quick entry. Basic data is changed in the cell. The Hourly rates button (for those with the finance right) changes the rates of several people: the date Valid from, then Raise by %, by amount or Set exact amount, Apply to selected, Review and save. The earlier rate is closed the day before the new date.',
          'The header of a vehicle and of a tool shows the VIN or serial number, QR, who holds it and on which project it is.',
          'Next to the project name (schedule, lists, hours, materials, tools, vehicles, the Book of costs, the Ledger, housing) the customer is written in purple. A project with no customer shows "No customer", so you see what needs filling in. A customer with a country entered (Customers, Country field) has a flag and a code (for example CH); the filter Customer country is on the projects list, and Suggest from projects on the customers list offers the country of the sites as a suggestion to confirm.',
        ],
        example:
          'Five vehicles have insurance until 31 March. In Quick entry of vehicles tick the five, choose Insurance until, type 2027-03-31, click Apply to 5 and Save changes.',
        tips: [
          'Quick entry is also in Ctrl+K: type "quick entry".',
          'The customer comes from the project. To change it, edit the project.',
          'Pasting from Excel and scanning a QR code in the table are not added yet.',
        ],
        keywords: ['quick entry', 'table', 'bulk', 'employees', 'hourly rate', 'raise', 'vehicles', 'tools', 'dates', 'registration', 'insurance', 'customer', 'project'],
      },
    },
  },
  {
    id: 'smjestaj-uvoz',
    group: 'work',
    // Opens the step-by-step guide on the page itself.
    path: `${paths.accommodationImport}?vodic=1`,
    audience: canManageAssignments,
    content: {
      sr: {
        title: 'Uvoz smještaja iz šablona',
        summary: 'Sve stanove, radnike u njima, firme i gradilišta upisujete jednim fajlom, s provjerom prije upisa.',
        steps: [
          'Dugme „Otvori“ ispod pokreće vodič koji sve pokazuje na samoj stranici.',
        'Prvo provjerite da radnici postoje u Zaposlenima. Uvoz ih traži po punom imenu i prezimenu ili broju radnika i ne pravi nove.',
          'Otvorite Smještaji > Uvoz iz fajla i kliknite Preuzmi šablon. Na listu „Uputstvo“ piše šta ide u koju kolonu.',
          'Obrišite primjere i upišite svoje redove. Nazive kolona u prvom redu ne mijenjajte.',
          'Jedan red je jedan stan i radnici koji su se uselili istog dana. Više radnika upišite u isto polje, odvojene zarezom.',
          'Ko ulazi kasnije, dobija novi red s istom adresom stana i svojim datumom. Stan se ne pravi dvaput.',
          'Prevucite fajl na stranicu. Pregled pokazuje za svaki red šta će nastati i zašto se neki red preskače.',
          'Ako je sve u redu, kliknite Uvezi.',
        ],
        example: 'U stan Gartenstraße 18 1. decembra ulaze Amar, Ivan i Nikola: jedan red, sva tri imena u polju „Ime i prezime radnika“. Petar dolazi 15. decembra: drugi red, ista adresa, njegovo ime i 15.12.2026.',
        tips: [
          'Naziv firme i gradilišta pišite uvijek isto. „SPIE“ i „SPIE GmbH“ su za uvoz dvije firme, pa pogledajte u pregledu šta se označava kao novo.',
          'Kod postojeće firme i gradilišta uvoz popunjava samo prazna polja, ništa ne prepisuje.',
          'Novom gradilištu upišite državu (Projekti > izmjena). Bez države se na njemu ne računa praznična satnica.',
          'Isti fajl možete uvesti ponovo: već upisani boravci se preskaču.',
        ],
        keywords: [
          'uvoz',
          'šablon',
          'excel',
          'xlsx',
          'smještaj',
          'stan',
          'radnici',
          'više ljudi',
          'gradilište',
          'firma',
        ],
      },
      en: {
        title: 'Importing housing from the template',
        summary: 'Flats, the employees in them, companies and sites are entered with one file, checked before anything is saved.',
        steps: [
          'The Open button below starts a guide that shows all of this on the page itself.',
        'First make sure the employees exist. The import finds them by full name or employee number and does not create them.',
          'Open Accommodations > Import from file and click Download template. The instructions sheet says what goes in each column (the template is in Serbian).',
          'Delete the examples and add your rows. Leave the column names in the first row as they are.',
          'One row is one flat and the employees who moved in the same day. Put several names in one cell, separated by commas.',
          'Whoever arrives later gets a new row with the same flat address and their own date. The flat is not created twice.',
          'Drop the file on the page. The preview shows for every row what will be created and why a row is skipped.',
          'If all is well, click Import.',
        ],
        example: 'Amar, Ivan and Nikola move into Gartenstraße 18 on 1 December: one row with all three names. Petar arrives on 15 December: a second row with the same address, his name and 15.12.2026.',
        tips: [
          'Always spell a company and a site the same way. “SPIE” and “SPIE GmbH” are two companies to the import, so check what the preview marks as new.',
          'For an existing company or site only empty fields are filled in; nothing is overwritten.',
          'Set the country of a new site (Projects > edit). Without it no holiday rate applies there.',
          'The same file can be imported again: stays already recorded are skipped.',
        ],
        keywords: [
          'import',
          'template',
          'excel',
          'xlsx',
          'housing',
          'flat',
          'employees',
          'site',
          'company',
        ],
      },
    },
  },
  {
    id: 'smjestaj-vise-ljudi',
    group: 'work',
    path: paths.accommodations,
    audience: staff,
    content: {
      sr: {
        title: 'Više ljudi u smještaj odjednom',
        summary:
          'Cijela ekipa se smješta u jednom koraku, svaki radnik sa svojim datumima i projektom na teret, uz pregled prije snimanja.',
        steps: [
          'Otvorite smještaj, pa Dodaj više ljudi.',
          'Dodajte radnike jednog po jednog ili kliknite Dodaj ekipu projekta (možete za više projekata, jedan za drugim). Gore upišite zajedničke datume i kliknite Primijeni na sve, pa svakom radniku prepravite Od, Do i projekat na teret.',
          'Dalje: pregled. Vidite najveći broj ljudi koji stanuju istovremeno i za svakoga: Može, Preko kapaciteta (samo upozorenje) ili Ne može (već stanuje drugdje, dva puta je na listi, kraj prije početka).',
          'Snimi. Snimaju se svi koji su u redu, a za ostale piše razlog; Ponovi za nesnimljene vraća samo njih. Svaki smješteni radnik dobija svoje obavještenje.',
        ],
        example:
          'U apartman sa 8 ležajeva dolazi 4 radnika s jednog gradilišta od 2.11. i 3 s drugog od 9.11. Dodate ekipe oba projekta, svakom ostaje njegov projekat na teret, a pregled pokazuje da se 10.11. nađe 7 ljudi na 8 ležajeva.',
        tips: [
          'Radnik koji već stanuje drugdje se ne smješta; prvo završite taj smještaj.',
          'Ako broj ležajeva nije upisan, kapacitet se ne računa.',
          'Pritisak na dugme dvaput ne pravi duplikate.',
        ],
        keywords: ['smještaj', 'više ljudi', 'ekipa', 'odjednom', 'ležajevi', 'kapacitet', 'boravak', 'stanovanje'],
      },
      en: {
        title: 'Several people into housing at once',
        summary:
          'A whole crew is housed in one step, each worker with their own dates and project to charge, with a check before saving.',
        steps: [
          'Open the accommodation, then Add several people.',
          'Add workers one by one or click Add the team of a project (for several projects, one after another). Enter shared dates at the top and click Apply to all, then change From, To and the project to charge for each worker.',
          'Next: check. You see the most people living there at once and for each person: Can be housed, Over the beds (only a warning) or Cannot (already lives elsewhere, listed twice, ends before it starts).',
          'Save. Everyone who is in order is saved and the rest show a reason; Try again for those not saved brings only them back. Each housed worker gets their own notification.',
        ],
        example:
          'An apartment with 8 beds gets 4 workers from one site from 2 November and 3 from another from 9 November. You add the teams of both projects, each keeps their own project to charge, and the check shows 7 people on 8 beds on 10 November.',
        tips: [
          'A worker who already lives elsewhere is not housed; end that stay first.',
          'If the number of beds is not entered, capacity is not calculated.',
          'Pressing the button twice does not make duplicates.',
        ],
        keywords: ['accommodation', 'housing', 'several people', 'crew', 'at once', 'beds', 'capacity', 'stay'],
      },
    },
  },
  {
    id: 'vozila-stanje-kazne',
    group: 'work',
    path: paths.vehicles,
    audience: staff,
    content: {
      sr: {
        title: 'Stanje vozila, vinjete i kazne',
        summary:
          'Lista vozila ima jedan znak stanja, kolone za vinjete i otvorene kazne, a uprava dobija obavještenja prije nego što rok istekne.',
        steps: [
          'Otvorite Vozila. Prva kolona je tačka: zelena (u redu), žuta (nešto ističe u 30 dana ili ima otvorena kazna), crvena (isteklo, neplaćena vinjeta ili kazni je prošao rok), siva (rokovi nisu uneseni). Klik na tačku kaže zašto.',
          'Prekidač Traže pažnju ostavlja samo žuta i crvena vozila.',
          'Vinjete: vozilo može imati više njih. Kolona Vinjete do pokazuje najbliži rok i broj ostalih, a neplaćena se vidi odmah. Unos je na detalju vozila.',
          'Kazne (Admin i Super Admin): detalj vozila, Dodaj kaznu. Upišite datum, iznos, rok plaćanja, opis, vozača i ko snosi: firma ili vozač. Kad snosi vozač, mora biti imenovan i kazna se bilježi kao njegov dug; platforma ga ne naplaćuje.',
          'Obavještenja: rokovi vozila 30 i 7 dana prije i na dan isteka; nova kazna odmah; kazna kojoj ističe rok 7 i 2 dana prije i kad je rok prošao.',
        ],
        example:
          'Stigne rješenje za brzinu, 120 KM, rok 2.11. Unesete kaznu i izaberete Snosi vozač, pa vozača. Ostali admini dobiju obavještenje, a na listi vozilo dobije žutu tačku i „1 · 120,00“.',
        tips: [
          'Siva tačka nije zelena: znači da za vozilo nije unesen nijedan rok.',
          'Predloženi vozač je onaj ko trenutno ima vozilo zaduženo; promijenite ga ako je vozio neko drugi.',
          'Osporena i plaćena kazna se više ne javlja kao otvorena.',
        ],
        keywords: ['vozila', 'kazne', 'vinjeta', 'osiguranje', 'registracija', 'rok', 'stanje', 'pažnja', 'putarina', 'obavještenja'],
      },
      en: {
        title: 'Vehicle state, vignettes and fines',
        summary:
          'The vehicles list has one sign of state, columns for vignettes and open fines, and the management is told before a date runs out.',
        steps: [
          'Open Vehicles. The first column is a dot: green (all in order), amber (something runs out within 30 days or a fine is open), red (something has run out, a vignette is unpaid or a fine is past its due date), grey (no dates entered). A click says why.',
          'The Needs attention switch leaves only amber and red vehicles.',
          'Vignettes: a vehicle can have several. The column Vignettes until shows the nearest date and how many more there are, and an unpaid one shows at once. They are entered on the vehicle.',
          'Fines (Admin and Super Admin): vehicle, Add a fine. Enter the date, amount, due date, description, driver and who bears it: the firm or the driver. When the driver bears it, they must be named and the fine is recorded as their debt; the platform does not collect it.',
          'Notifications: vehicle dates 30 and 7 days before and on the day; a new fine at once; a fine close to its due date 7 and 2 days before and once when it is past.',
        ],
        example:
          'A notice arrives for speeding, 120 KM, due 2 November. You enter the fine and choose Driver bears it, then the driver. The other admins are notified, and the vehicle gets an amber dot and "1 · 120.00" on the list.',
        tips: [
          'A grey dot is not green: it means no date was ever entered for the vehicle.',
          'The suggested driver is whoever has the vehicle now; change it if somebody else drove.',
          'A contested or paid fine is no longer reported as open.',
        ],
        keywords: ['vehicles', 'fines', 'vignette', 'insurance', 'registration', 'due', 'state', 'attention', 'toll', 'notifications'],
      },
    },
  },
]

export function helpTopicsFor(user: User | null | undefined): HelpTopic[] {
  return helpTopics.filter((topic) => topic.audience(user))
}

export function helpLocale(locale: string): HelpLocale {
  return locale === 'en' ? 'en' : 'sr'
}

export function helpTopicById(id: string | undefined): HelpTopic | undefined {
  return helpTopics.find((topic) => topic.id === id)
}

/** Whether every word typed appears in the topic's title, summary, steps or keywords. */
export function helpMatches(content: HelpContent, query: string): boolean {
  const words = query
    .trim()
    .toLowerCase()
    .split(/\s+/)
    .filter(Boolean)

  if (words.length === 0) return true

  const text = [content.title, content.summary, ...content.steps, ...content.tips, ...content.keywords]
    .join(' ')
    .toLowerCase()

  return words.every((word) => text.includes(word))
}
