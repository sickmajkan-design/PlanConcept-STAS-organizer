// ignore: unused_import
import 'package:intl/intl.dart' as intl;
import 'app_localizations.dart';

// ignore_for_file: type=lint

/// The translations for Serbian (`sr`).
class AppLocalizationsSr extends AppLocalizations {
  AppLocalizationsSr([String locale = 'sr']) : super(locale);

  @override
  String get appName => 'QPlan';

  @override
  String get noRightTitle => 'Nemate pravo';

  @override
  String get noRightVehicleRates =>
      'Nemate pravo da vidite ni upisujete cijene najma vozila.';

  @override
  String get noRightVehicleRentals =>
      'Nemate pravo da vidite ni upisujete iznajmljivanja vozila i njihove cijene.';

  @override
  String get noRightToolRates =>
      'Nemate pravo da vidite ni upisujete cijene najma alata.';

  @override
  String get noRightToolRentals =>
      'Nemate pravo da vidite ni upisujete iznajmljivanja alata i njihove cijene.';

  @override
  String get noRightFinance => 'Pravo na finansije dodjeljuje Super Admin.';

  @override
  String get commonCancel => 'Otkaži';

  @override
  String get commonDelete => 'Obriši';

  @override
  String get commonEdit => 'Izmijeni';

  @override
  String get commonAdd => 'Dodaj';

  @override
  String get commonStatus => 'Status';

  @override
  String get vehicleFormAddTitle => 'Dodaj vozilo';

  @override
  String get vehicleFormEditTitle => 'Izmijeni vozilo';

  @override
  String get vehicleFormBrand => 'Marka';

  @override
  String get vehicleFormModel => 'Model';

  @override
  String get vehicleFormAdded => 'Vozilo dodato.';

  @override
  String get vehicleFormSaved => 'Vozilo izmijenjeno.';

  @override
  String get vehicleDeleteTitle => 'Obrisati ovo vozilo?';

  @override
  String vehicleDeleteBody(String name) {
    return '$name će biti uklonjeno. Ovo se ne može poništiti.';
  }

  @override
  String get commonRetry => 'Pokušaj ponovo';

  @override
  String get commonLoadMore => 'Učitaj još';

  @override
  String commonTotalCount(int count) {
    return 'Ukupno $count';
  }

  @override
  String commonCountOfTotal(int shown, int total) {
    return '$shown od $total';
  }

  @override
  String get commonSignIn => 'Prijavi se';

  @override
  String get commonSignOut => 'Odjavi se';

  @override
  String get accountDeleteTitle => 'Zatraži brisanje naloga';

  @override
  String get accountDeleteQuestion => 'Zatražiti brisanje naloga?';

  @override
  String get accountDeleteBody =>
      'Kancelarija će dobiti vaš zahtjev i obrisati vaše lične podatke (kontakt, lokaciju, razloge odsustva). Sati rada i plate čuvaju se onoliko koliko zakon nalaže. Nalog se ne briše odmah.';

  @override
  String get accountDeleteSend => 'Pošalji zahtjev';

  @override
  String get accountDeleteSent => 'Zahtjev je poslat kancelariji.';

  @override
  String get commonSignOutQuestion => 'Odjaviti se?';

  @override
  String get commonSignOutBody =>
      'Za korištenje aplikacije morat ćete se ponovo prijaviti.';

  @override
  String get commonNotSet => '—';

  @override
  String get commonDetails => 'Detalji';

  @override
  String get commonAssignment => 'Zaduženje';

  @override
  String get commonContact => 'Kontakt';

  @override
  String get commonEmployment => 'Zaposlenje';

  @override
  String get commonAccount => 'Nalog';

  @override
  String get commonResources => 'Resursi';

  @override
  String get commonCompany => 'Firma';

  @override
  String get commonEmployee => 'Zaposleni';

  @override
  String get commonMaterial => 'Materijal';

  @override
  String get commonTool => 'Alat';

  @override
  String get commonVehicle => 'Vozilo';

  @override
  String get commonProject => 'Projekat';

  @override
  String get commonAlerts => 'Obavještenja';

  @override
  String get authSignInSubtitle => 'Prijavite se na svoj radni nalog';

  @override
  String get authEmail => 'E-mail';

  @override
  String get authPassword => 'Lozinka';

  @override
  String get authCurrentPassword => 'Trenutna lozinka';

  @override
  String get authNewPassword => 'Nova lozinka';

  @override
  String get authConfirmPassword => 'Potvrdi novu lozinku';

  @override
  String get authShowPassword => 'Prikaži lozinku';

  @override
  String get authHidePassword => 'Sakrij lozinku';

  @override
  String get authForgotPassword => 'Zaboravljena lozinka?';

  @override
  String get authResetPassword => 'Resetovanje lozinke';

  @override
  String get authResetIntro =>
      'Unesite e-mail adresu svog radnog naloga. Ako nalog postoji, poslat ćemo link za izbor nove lozinke.';

  @override
  String get authResetSent =>
      'Ako ta adresa pripada nalogu, link za resetovanje je na putu.';

  @override
  String get authSendResetLink => 'Pošalji link';

  @override
  String get authSendAgain => 'Pošalji ponovo';

  @override
  String get authChangePassword => 'Promjena lozinke';

  @override
  String get authPasswordChanged => 'Lozinka je promijenjena';

  @override
  String get authPasswordChangedBody =>
      'Vaša lozinka je izmijenjena. Radi bezbednosti, svi vaši prijavljeni uređaji su odjavljeni.';

  @override
  String get authSignInAgain => 'Prijavi se ponovo';

  @override
  String get authSessionExpired => 'Sesija je istekla. Prijavite se ponovo.';

  @override
  String get validationEmailRequired => 'E-mail je obavezan.';

  @override
  String get validationEmailInvalid => 'Unesite ispravnu e-mail adresu.';

  @override
  String get validationPasswordRequired => 'Lozinka je obavezna.';

  @override
  String get validationPasswordMinLength =>
      'Lozinka mora imati najmanje 8 karaktera.';

  @override
  String validationFieldRequired(String field) {
    return '$field je obavezno polje.';
  }

  @override
  String get validationPasswordUpper => 'Lozinka mora sadržati veliko slovo.';

  @override
  String get validationPasswordLower => 'Lozinka mora sadržati malo slovo.';

  @override
  String get validationPasswordDigit => 'Lozinka mora sadržati cifru.';

  @override
  String get validationPasswordsDiffer => 'Lozinke se ne poklapaju.';

  @override
  String get validationConfirmPassword => 'Potvrdite novu lozinku.';

  @override
  String get errorNoConnection =>
      'Nema veze sa serverom. Provjerite internet i pokušajte ponovo.';

  @override
  String get errorTimeout => 'Server predugo ne odgovara. Pokušajte ponovo.';

  @override
  String get errorCancelled => 'Zahtjev je otkazan.';

  @override
  String get errorCertificate =>
      'Sertifikat servera nije mogao biti provjeren.';

  @override
  String get errorServer => 'Došlo je do greške na serveru. Pokušajte kasnije.';

  @override
  String get errorNotFound => 'Traženi zapis nije pronađen.';

  @override
  String get errorForbidden => 'Nemate dozvolu za ovu radnju.';

  @override
  String get errorBadRequest =>
      'Zahtjev je odbijen. Provjerite unijete podatke.';

  @override
  String get errorConflict => 'Radnja je u sukobu sa trenutnim podacima.';

  @override
  String get errorUnknown => 'Došlo je do greške. Pokušajte ponovo.';

  @override
  String get navHome => 'Početna';

  @override
  String get navEmployees => 'Zaposleni';

  @override
  String get navProjects => 'Projekti';

  @override
  String get navVehicles => 'Vozila';

  @override
  String get navTools => 'Alat';

  @override
  String get navMaterials => 'Materijal';

  @override
  String get navNotifications => 'Obavještenja';

  @override
  String get employeesSearchHint => 'Ime, broj, radno mjesto…';

  @override
  String get employeesEmpty => 'Nema zaposlenih za vašu pretragu.';

  @override
  String get employeeNumber => 'Matični broj';

  @override
  String get employeePosition => 'Radno mjesto';

  @override
  String get employeePhone => 'Telefon';

  @override
  String get employeeEmail => 'E-mail';

  @override
  String get employeeAddress => 'Adresa';

  @override
  String get employeeDateOfBirth => 'Datum rođenja';

  @override
  String get employeeEmployedSince => 'Zaposlen od';

  @override
  String get employeeAppAccount => 'Nalog u aplikaciji';

  @override
  String get employeeNoProjects => 'Nije dodijeljen ni na jedan projekat';

  @override
  String get projectsSearchHint => 'Naziv, klijent, adresa…';

  @override
  String get projectsEmpty => 'Nema projekata za vašu pretragu.';

  @override
  String get projectClient => 'Klijent';

  @override
  String projectSubOf(String name) {
    return 'Dio projekta $name';
  }

  @override
  String get projectAddress => 'Adresa';

  @override
  String get projectStartDate => 'Datum početka';

  @override
  String get projectEndDate => 'Datum završetka';

  @override
  String get projectCoordinates => 'Koordinate';

  @override
  String get projectCrewEmpty => 'Još niko nije dodijeljen';

  @override
  String projectAssignedCount(int count) {
    return 'Dodijeljeno: $count';
  }

  @override
  String get projectCrewTitle => 'Posada';

  @override
  String projectCrewCount(int count) {
    return 'Posada ($count)';
  }

  @override
  String employeeProjectsCount(int count) {
    return 'Projekti ($count)';
  }

  @override
  String projectAssignedOn(String date) {
    return 'Dodijeljen $date';
  }

  @override
  String projectMemberSubtitle(String position, String number) {
    return '$position · $number';
  }

  @override
  String get vehiclesSearchHint => 'Marka, model, registracija…';

  @override
  String get vehiclesEmpty => 'Nema vozila za vašu pretragu.';

  @override
  String get vehicleRegistration => 'Registarski broj';

  @override
  String get vehicleTdNumber => 'TD (interni broj)';

  @override
  String get vehicleTdNumberHint =>
      'Neobavezno. Ako ne znaš, ostavi prazno, kancelarija će ga dopuniti.';

  @override
  String get vehicleRegistrationValidUntil => 'Registrovano do';

  @override
  String get vehicleInspectionValidUntil => 'Tehnički do';

  @override
  String get vehicleInsuranceValidUntil => 'Osiguranje do';

  @override
  String get vehicleNextServiceDue => 'Servis do';

  @override
  String get vehicleRentedUntil => 'Iznajmljeno do';

  @override
  String get vehicleDueBack => 'Povratak do';

  @override
  String get vehicleOwnershipType => 'Vlasništvo';

  @override
  String get vehicleFuelType => 'Vrsta goriva';

  @override
  String get vehicleUnassigned => 'Nije zaduženo ni na koga';

  @override
  String get toolsSearchHint => 'Naziv, kategorija, serijski broj…';

  @override
  String get toolsEmpty => 'Nema alata za vašu pretragu.';

  @override
  String get toolSerialNumber => 'Serijski broj';

  @override
  String get toolFormAddTitle => 'Dodaj alat';

  @override
  String get toolFormEditTitle => 'Izmijeni alat';

  @override
  String get toolFormName => 'Naziv';

  @override
  String get toolFormCategory => 'Kategorija';

  @override
  String get toolFormAdded => 'Alat dodat.';

  @override
  String get toolFormSaved => 'Alat izmijenjen.';

  @override
  String get toolDeleteTitle => 'Obrisati ovaj alat?';

  @override
  String toolDeleteBody(String name) {
    return '$name će biti uklonjen. Ovo se ne može poništiti.';
  }

  @override
  String get toolQrCode => 'QR kod';

  @override
  String get toolUncategorised => 'Bez kategorije';

  @override
  String get toolNotHeld => 'Nije ni na koga zaduženo';

  @override
  String get toolNotOnProject => 'Nije ni na jednom projektu';

  @override
  String get toolLookUp => 'Pronađi alat';

  @override
  String get toolLookUpAction => 'Pronađi';

  @override
  String get toolLookUpByQr => 'Pronađi po QR kodu';

  @override
  String get toolByQrCode => 'Po QR kodu';

  @override
  String get vehicleQrCode => 'QR kod';

  @override
  String get vehicleOwnershipTypeOwned => 'U vlasništvu';

  @override
  String get vehicleOwnershipTypeRented => 'Iznajmljeno';

  @override
  String get vehicleRentalProvider => 'Iznajmljeno od';

  @override
  String get vehicleRentalMonthlyAmount => 'Mjesečna rata';

  @override
  String vehicleLoanedOutTo(String name) {
    return 'Izdano na korištenje: $name';
  }

  @override
  String get rentalRatesTitle => 'Renta / lizing';

  @override
  String get rentalRatesAdd => 'Dodaj cijenu';

  @override
  String get rentalRatesEditTitle => 'Izmijeni cijenu';

  @override
  String get rentalRatesEmpty => 'Još nema unesene rente ili lizinga.';

  @override
  String get rentalRatesProvider => 'Davalac (opciono)';

  @override
  String get rentalRatesNote => 'Napomena (opciono)';

  @override
  String get rentalRatesMonthlyAmount => 'Mjesečni iznos';

  @override
  String get rentalRatesStartDate => 'Od';

  @override
  String get rentalRatesEndDate => 'Do (opciono, otvoreno ako je prazno)';

  @override
  String get rentalRatesOpenEnded => 'Otvoreno';

  @override
  String get rentalRatesDeleteTitle => 'Obrisati ovu cijenu?';

  @override
  String get rentalRatesDeleteBody => 'Ovo se ne može poništiti.';

  @override
  String get rentalRatesSaved => 'Cijena rente sačuvana.';

  @override
  String get vehicleTollsTitle => 'Vinjete i tuneli';

  @override
  String get vehicleTollsEmpty => 'Nema unesenih vinjeta/tunela';

  @override
  String vehicleTollValidUntil(String date) {
    return 'Vrijedi do $date';
  }

  @override
  String get vehicleTollTypeVignette => 'Vinjeta';

  @override
  String get vehicleTollTypeTunnel => 'Tunel';

  @override
  String get vehicleTollTypePassage => 'Prolaz';

  @override
  String get vehicleTollStatePaid => 'Plaćeno';

  @override
  String get vehicleTollStateUnpaid => 'Nije plaćeno';

  @override
  String get vehicleTollStateExpiringSoon => 'Ističe uskoro';

  @override
  String get vehicleTollStateExpired => 'Isteklo';

  @override
  String get rentalOutTitle => 'Izdavanje u zakup';

  @override
  String get rentalOutAdd => 'Izdaj u zakup';

  @override
  String get rentalOutEditTitle => 'Izmijeni izdavanje';

  @override
  String get rentalOutEmpty => 'Trenutno nije izdato nikome.';

  @override
  String get rentalOutRenterName => 'Ime/naziv zakupca';

  @override
  String get rentalOutCustomer => 'Povezan klijent (opciono)';

  @override
  String get rentalOutNoCustomer => 'Bez povezanog klijenta';

  @override
  String get rentalOutDailyRate => 'Dnevna cijena';

  @override
  String get rentalOutStartDate => 'Od';

  @override
  String get rentalOutStillOut => 'Još nije vraćeno';

  @override
  String get rentalOutReturn => 'Označi kao vraćeno';

  @override
  String get rentalOutReturned => 'Označeno kao vraćeno.';

  @override
  String get rentalOutDeleteTitle => 'Obrisati ovo izdavanje?';

  @override
  String get rentalOutDeleteBody => 'Ovo se ne može poništiti.';

  @override
  String get rentalOutSaved => 'Izdavanje sačuvano.';

  @override
  String get scanTitle => 'Skeniraj ili pronađi';

  @override
  String get scanHint =>
      'Skenirajte QR naljepnicu na alatu ili vozilu, ili unesite kod ispod.';

  @override
  String get scanAction => 'Skeniraj QR kod';

  @override
  String get scanToggleFlash => 'Uključi/isključi lampu';

  @override
  String get scanCodeLabel => 'QR kod';

  @override
  String get scanToolFound => 'Alat';

  @override
  String get scanVehicleFound => 'Vozilo';

  @override
  String get scanCheckOutToMe => 'Zaduži na mene';

  @override
  String get scanReturn => 'Razduži';

  @override
  String get scanCheckedOutToYou => 'Zaduženo na vas';

  @override
  String scanCheckedOutToOther(String name) {
    return 'Zaduženo na $name';
  }

  @override
  String get scanNotCheckedOut => 'Trenutno nije zaduženo';

  @override
  String get scanCheckOutSuccess => 'Zaduženo na vas.';

  @override
  String get scanReturnSuccess => 'Razduženo.';

  @override
  String get scanCameraPermissionDenied =>
      'Potrebna je dozvola za kameru radi skeniranja QR koda.';

  @override
  String get scanTransferToEmployee => 'Prebaci na radnika';

  @override
  String get scanTransferToProject => 'Prebaci na gradilište';

  @override
  String get scanPickEmployee => 'Radnik';

  @override
  String get scanPickProject => 'Gradilište';

  @override
  String get scanTransferConfirm => 'Prebaci';

  @override
  String scanTransferSuccess(String name) {
    return 'Prebačeno na $name.';
  }

  @override
  String scanTransferProjectSuccess(String name) {
    return 'Postavljeno na $name.';
  }

  @override
  String toolCategoryLine(String category) {
    return 'Kategorija: $category';
  }

  @override
  String toolSerialLine(String serial) {
    return 'Serijski broj: $serial';
  }

  @override
  String get materialsSearchHint => 'Naziv, magacin…';

  @override
  String get materialsEmpty => 'Nema materijala za vašu pretragu.';

  @override
  String get materialStock => 'Stanje';

  @override
  String get materialWarehouse => 'Magacin';

  @override
  String get materialWarehouseStock => 'Zalihe u magacinu';

  @override
  String get materialWarehouseOnly => 'Samo zalihe u magacinu';

  @override
  String get materialFormAddTitle => 'Dodaj materijal';

  @override
  String get materialFormEditTitle => 'Izmijeni materijal';

  @override
  String get materialFormName => 'Naziv';

  @override
  String get materialFormUnit => 'Jedinica mjere';

  @override
  String get materialFormUnitPrice => 'Cijena po jedinici (opciono)';

  @override
  String get materialFormAdded => 'Materijal dodat.';

  @override
  String get materialFormSaved => 'Materijal izmijenjen.';

  @override
  String get materialDeleteTitle => 'Obrisati ovaj materijal?';

  @override
  String materialDeleteBody(String name) {
    return '$name će biti uklonjen. Ovo se ne može poništiti.';
  }

  @override
  String get materialWarehouseNote =>
      'Zalihe u magacinu, nisu vezane za projekat';

  @override
  String get materialLastUpdated => 'Posljednja izmjena';

  @override
  String get materialNoAssignment => 'Nije zaduženo';

  @override
  String get employeeFormAddTitle => 'Dodaj zaposlenog';

  @override
  String get employeeFormEditTitle => 'Izmijeni zaposlenog';

  @override
  String get employeeFormNumber => 'Broj zaposlenog';

  @override
  String get employeeFormFirstName => 'Ime';

  @override
  String get employeeFormLastName => 'Prezime';

  @override
  String get employeeFormEmploymentDate => 'Datum zaposlenja';

  @override
  String get employeeFormAdded => 'Zaposleni dodat.';

  @override
  String get employeeFormSaved => 'Zaposleni izmijenjen.';

  @override
  String get employeeDeleteTitle => 'Obrisati ovog zaposlenog?';

  @override
  String employeeDeleteBody(String name) {
    return '$name će biti uklonjen. Ovo se ne može poništiti.';
  }

  @override
  String get employeeType => 'Tip';

  @override
  String get employeeTypeEmployee => 'Zaposleni';

  @override
  String get employeeTypeSubcontractor => 'Kooperant';

  @override
  String get projectFormAddTitle => 'Dodaj projekat';

  @override
  String get projectFormEditTitle => 'Izmijeni projekat';

  @override
  String get projectFormName => 'Naziv projekta';

  @override
  String get projectFormDescription => 'Opis (opciono)';

  @override
  String get projectFormParentProject => 'Nadređeni projekat (opciono)';

  @override
  String get projectFormNoParent => 'Bez nadređenog — glavni projekat';

  @override
  String get projectFormNoCustomer => 'Bez klijenta';

  @override
  String get projectFormCountryCode => 'Šifra države (npr. BA)';

  @override
  String get projectFormShiftStartTime => 'Početak smjene (opciono)';

  @override
  String get projectFormContractValue => 'Vrijednost ugovora (opciono)';

  @override
  String get projectFormLatitude => 'Geografska širina';

  @override
  String get projectFormLongitude => 'Geografska dužina';

  @override
  String get projectFormAdded => 'Projekat dodat.';

  @override
  String get projectFormSaved => 'Projekat izmijenjen.';

  @override
  String get projectDeleteTitle => 'Obrisati ovaj projekat?';

  @override
  String projectDeleteBody(String name) {
    return '$name će biti uklonjen. Ovo se ne može poništiti.';
  }

  @override
  String get notificationsEmpty => 'Još nema obavještenja.';

  @override
  String get notificationsUnreadEmpty => 'Nema nepročitanih.';

  @override
  String get notificationsUnread => 'Nepročitano';

  @override
  String notificationsUnreadCount(int count) {
    return 'Nepročitano ($count)';
  }

  @override
  String get notificationsMarkAllRead => 'Označi sve pročitanim';

  @override
  String notificationsAcknowledgedOn(String date) {
    return 'Potvrđeno $date';
  }

  @override
  String get notificationsOpenRelated => 'Otvori';

  @override
  String get notificationProjectAssignedTitle =>
      'Dodijeljeni ste na novo gradilište';

  @override
  String notificationProjectAssignedBody(String projectName) {
    return 'Dodijeljeni ste na gradilište \"$projectName\".';
  }

  @override
  String notificationProjectAssignedBodyWithAddress(
    String projectName,
    String address,
  ) {
    return 'Dodijeljeni ste na gradilište \"$projectName\", na adresi $address.';
  }

  @override
  String notificationProjectAssignedBodyFull(
    String projectName,
    String address,
    String shiftStartTime,
  ) {
    return 'Dodijeljeni ste na gradilište \"$projectName\", na adresi $address. Smjena počinje u $shiftStartTime.';
  }

  @override
  String notificationScheduleTitle(String date) {
    return 'Raspored za $date';
  }

  @override
  String notificationScheduleBody(String date, String projectName) {
    return 'Za $date ste raspoređeni na gradilište \"$projectName\".';
  }

  @override
  String get notificationScheduleReminderTitle => 'Potvrdite raspored';

  @override
  String notificationScheduleReminderBody(String date, String projectName) {
    return 'Raspored za $date čeka vašu potvrdu: gradilište \"$projectName\".';
  }

  @override
  String notificationScheduleAddress(String address) {
    return ' Na adresi $address.';
  }

  @override
  String notificationScheduleShift(String shiftStartTime) {
    return ' Smjena počinje u $shiftStartTime.';
  }

  @override
  String get notificationEmployeeAssignedTitle =>
      'Radnik dodijeljen na vaše gradilište';

  @override
  String notificationEmployeeAssignedBody(
    String employeeName,
    String projectName,
  ) {
    return '$employeeName je dodijeljen(a) na gradilište \"$projectName\".';
  }

  @override
  String get notificationVehicleAssignedTitle => 'Vozilo dodijeljeno';

  @override
  String notificationVehicleAssignedBody(
    String brand,
    String model,
    String registration,
  ) {
    return 'Vozilo $brand $model ($registration) vam je dodijeljeno.';
  }

  @override
  String get notificationToolAssignedTitle => 'Alat dodijeljen';

  @override
  String notificationToolAssignedBody(String toolName) {
    return 'Alat \"$toolName\" vam je dodijeljen.';
  }

  @override
  String get notificationDocumentExpiringTitle => 'Dokument uskoro ističe';

  @override
  String get notificationDocumentExpiredTitle => 'Dokument je istekao';

  @override
  String notificationDocumentExpiringBody(String fileName, String expiresAt) {
    return '$fileName ($expiresAt)';
  }

  @override
  String notificationDocumentExpiringBodyWithOwner(
    String fileName,
    String ownerName,
    String expiresAt,
  ) {
    return '$fileName — $ownerName ($expiresAt)';
  }

  @override
  String get notificationTaskAssignedTitle => 'Zadatak vam je dodijeljen';

  @override
  String get notificationDefectAssignedTitle => 'Kvar vam je dodijeljen';

  @override
  String notificationWorkItemAssignedBodyWithDueDate(
    String title,
    String dueDate,
  ) {
    return '$title — rok $dueDate';
  }

  @override
  String get notificationWorkItemOverdueTitle => 'Kasni';

  @override
  String get notificationWorkItemDueSoonTitle => 'Uskoro dospijeva';

  @override
  String notificationWorkItemDueBody(String title, String dueDate) {
    return '$title ($dueDate)';
  }

  @override
  String get notificationShiftAutoClosedTitle => 'Smjena automatski zatvorena';

  @override
  String notificationShiftAutoClosedBody(String shiftDate) {
    return 'Niste odjavili smjenu $shiftDate, pa je automatski zatvorena i čeka pregled.';
  }

  @override
  String get notificationAbsenceEditProposedTitle =>
      'Predložena izmjena odobrenog odsustva';

  @override
  String notificationAbsenceEditProposedBody(String startDate, String endDate) {
    return '$startDate–$endDate — potvrdite ili odbijte.';
  }

  @override
  String get notificationAbsenceEditConfirmedTitle =>
      'Izmjena odsustva potvrđena';

  @override
  String notificationAbsenceEditConfirmedBody(
    String startDate,
    String endDate,
  ) {
    return '$startDate–$endDate';
  }

  @override
  String get notificationAbsenceEditDeclinedTitle =>
      'Izmjena odsustva odbijena';

  @override
  String get notificationAbsenceEditDeclinedBody =>
      'Druga strana je odbila predloženu izmjenu.';

  @override
  String get notificationWeeklyReportDueTitle =>
      'Sedmični izvještaj još nije predat';

  @override
  String notificationWeeklyReportDueBody(
    String projectName,
    String isoWeek,
    String isoYear,
  ) {
    return '$projectName — KW$isoWeek/$isoYear';
  }

  @override
  String get notificationEmployeeClockedInTitle => 'Prijava na posao';

  @override
  String notificationEmployeeClockedInBody(
    String employeeName,
    String projectName,
  ) {
    return '$employeeName se prijavio(la) na gradilištu $projectName.';
  }

  @override
  String get notificationEmployeeClockedOutTitle => 'Odjava s posla';

  @override
  String notificationEmployeeClockedOutBody(
    String employeeName,
    String projectName,
    String hours,
    String minutes,
  ) {
    return '$employeeName se odjavio(la) sa gradilišta $projectName nakon ${hours}h ${minutes}min.';
  }

  @override
  String get notificationUnassignedClockInTitle =>
      'Prijava na nedodijeljeno gradilište';

  @override
  String notificationUnassignedClockInBody(
    String employeeName,
    String projectName,
  ) {
    return '$employeeName se prijavio(la) na gradilištu $projectName, iako trenutno nije tamo raspoređen(a).';
  }

  @override
  String get notificationClockInLocationMismatchTitle =>
      'Neslaganje lokacije prijave';

  @override
  String notificationClockInLocationMismatchBody(
    String employeeName,
    String projectName,
  ) {
    return '$employeeName se prijavio(la) na gradilištu $projectName, ali GPS lokacija ne odgovara gradilištu.';
  }

  @override
  String get notificationDefectReportedTitle => 'Prijavljen novi kvar';

  @override
  String notificationDefectReportedBody(String reporterName, String title) {
    return '$reporterName je prijavio(la): $title';
  }

  @override
  String get notificationAccommodationAssignedTitle => 'Novi smještaj';

  @override
  String notificationAccommodationAssignedBody(
    String accommodationName,
    String startDate,
  ) {
    return 'Smješteni ste na adresi $accommodationName od $startDate';
  }

  @override
  String get notificationTypeAccommodationAssigned => 'Novi smještaj';

  @override
  String get businessUnit => 'Poslovna jedinica';

  @override
  String get notificationEmployeeBranchChangedTitle =>
      'Promjena poslovne jedinice';

  @override
  String notificationEmployeeBranchChangedBody(
    String branchName,
    String startDate,
  ) {
    return 'Zaposleni ste u jedinici $branchName od $startDate';
  }

  @override
  String notificationEmployeeBranchChangedNoneBody(String startDate) {
    return 'Od $startDate niste raspoređeni ni u jednu poslovnu jedinicu';
  }

  @override
  String get notificationTypeEmployeeBranchChanged => 'Poslovna jedinica';

  @override
  String get notificationAccommodationContractExpiringTitle =>
      'Ističe ugovor o smještaju';

  @override
  String notificationAccommodationContractExpiringBody(
    String accommodationName,
    String contractEnd,
  ) {
    return 'Ugovor za $accommodationName ističe $contractEnd';
  }

  @override
  String get notificationTypeAccommodationContractExpiring =>
      'Ističe ugovor o smještaju';

  @override
  String get notificationMaterialLowStockTitle => 'Niska zaliha';

  @override
  String notificationMaterialLowStockBody(
    String materialName,
    String quantity,
    String unit,
    String minimum,
  ) {
    return '$materialName: preostalo $quantity $unit, ispod minimuma od $minimum.';
  }

  @override
  String get notificationTimeEntryRejectedTitle => 'Sati vraćeni na doradu';

  @override
  String notificationTimeEntryRejectedBody(String date, String note) {
    return 'Vaši sati za $date su vraćeni: $note';
  }

  @override
  String get notificationAbsenceApprovedTitle => 'Odsustvo odobreno';

  @override
  String notificationAbsenceApprovedBody(String startDate, String endDate) {
    return 'Vaše odsustvo od $startDate do $endDate je odobreno.';
  }

  @override
  String get notificationAbsenceRefusedTitle => 'Odsustvo odbijeno';

  @override
  String notificationAbsenceRefusedBody(
    String startDate,
    String endDate,
    String note,
  ) {
    return 'Vaše odsustvo od $startDate do $endDate je odbijeno: $note';
  }

  @override
  String notificationAbsenceRefusedBodyNoReason(
    String startDate,
    String endDate,
  ) {
    return 'Vaše odsustvo od $startDate do $endDate je odbijeno.';
  }

  @override
  String get notificationVehicleExpenseSubmittedTitle => 'Trošak čeka pregled';

  @override
  String notificationVehicleExpenseSubmittedBody(
    String vehicleName,
    String date,
  ) {
    return '$vehicleName ($date) čeka pregled.';
  }

  @override
  String get notificationVehicleExpenseSubmittedBulkTitle =>
      'Troškovi čekaju pregled';

  @override
  String notificationVehicleExpenseSubmittedBulkBody(int count) {
    return '$count troškova čeka pregled.';
  }

  @override
  String get notificationVehicleExpenseRejectedTitle =>
      'Trošak vraćen na doradu';

  @override
  String notificationVehicleExpenseRejectedBody(
    String vehicleName,
    String date,
    String note,
  ) {
    return '$vehicleName ($date) je vraćen: $note';
  }

  @override
  String get notificationAbsenceRequestedTitle => 'Zahtjev za odsustvo';

  @override
  String notificationAbsenceRequestedBody(
    String employeeName,
    String startDate,
    String endDate,
  ) {
    return '$employeeName je zatražio(la) odsustvo, od $startDate do $endDate';
  }

  @override
  String get notificationDocumentRetentionEndedTitle =>
      'Period čuvanja dokumenta je istekao';

  @override
  String notificationDocumentRetentionEndedBody(
    String fileName,
    String retainUntil,
  ) {
    return '$fileName više ne mora biti sačuvan (rok čuvanja je bio do $retainUntil). Obrišite ga sami ako više nije potreban.';
  }

  @override
  String notificationDocumentRetentionEndedBodyWithOwner(
    String fileName,
    String ownerName,
    String retainUntil,
  ) {
    return '$fileName — $ownerName više ne mora biti sačuvan (rok čuvanja je bio do $retainUntil). Obrišite ga sami ako više nije potreban.';
  }

  @override
  String get notificationTypeDirectMessage => 'Direktna poruka';

  @override
  String get notificationTypeDocumentExpiring => 'Dokument ističe';

  @override
  String get notificationTypeTaskAssigned => 'Zadatak dodijeljen';

  @override
  String get notificationTypeDefectAssigned => 'Kvar dodijeljen';

  @override
  String get notificationTypeWorkItemDue => 'Rok za posao';

  @override
  String get notificationTypeShiftAutoClosed => 'Smjena automatski zatvorena';

  @override
  String get notificationTypeBulletinPosted => 'Objava na oglasnoj tabli';

  @override
  String get notificationTypeAbsenceEditProposed => 'Izmjena odsustva';

  @override
  String get notificationTypeWeeklyReportDue => 'Sedmični izvještaj';

  @override
  String get notificationTypeEmployeeClockedIn => 'Prijava na posao';

  @override
  String get notificationTypeEmployeeClockedOut => 'Odjava s posla';

  @override
  String get notificationTypeUnassignedProjectClockIn =>
      'Prijava bez rasporeda';

  @override
  String get notificationTypeDefectReported => 'Prijavljen kvar';

  @override
  String get notificationTypeVehicleExpenseRejected => 'Trošak vraćen';

  @override
  String get notificationTypeVehicleExpenseSubmitted => 'Trošak čeka pregled';

  @override
  String get notificationTypeTimeEntryRejected => 'Sati vraćeni';

  @override
  String get notificationTypeMaterialLowStock => 'Niska zaliha';

  @override
  String get notificationTypeAbsenceDecided => 'Odluka o odsustvu';

  @override
  String get notificationTypeAbsenceRequested => 'Zahtjev za odsustvo';

  @override
  String get notificationTypeDocumentRetentionEnded =>
      'Isteklo čuvanje dokumenta';

  @override
  String get announceTitle => 'Pošalji obavještenje';

  @override
  String get announceSubject => 'Naslov';

  @override
  String get announceMessage => 'Poruka';

  @override
  String get announceAudienceRole => 'Uloga';

  @override
  String get announceEveryRole => 'Svaka uloga';

  @override
  String get announceAudienceProject => 'Projekat';

  @override
  String get announceEveryProject => 'Svaki projekat';

  @override
  String get announceAudienceGroup => 'Grupa';

  @override
  String get announceEveryGroup => 'Svaka grupa';

  @override
  String get announceRequiresAcknowledgment =>
      'Zahtijevaj potvrdu prije nego što primaoci mogu da rade bilo šta drugo';

  @override
  String get announceHint =>
      'Obavještenje na telefonu se ne može povući — publika je jedina stvar koju vrijedi provjeriti dvaput.';

  @override
  String get announceSend => 'Pošalji';

  @override
  String announceSent(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: 'Poslato $count osoba.',
      few: 'Poslato $count osobama.',
      one: 'Poslato jednoj osobi.',
      zero: 'Poslato nikome — niko nije odgovarao uslovima.',
    );
    return '$_temp0';
  }

  @override
  String get notificationsDisabled =>
      'Obavještenja su isključena za ovu aplikaciju.';

  @override
  String get notificationsNotConfigured =>
      'Push obavještenja nisu podešena u ovoj verziji.';

  @override
  String get notificationsNotConfiguredBody =>
      'Slanje push obavještenja nije podešeno u ovoj verziji. Obavještenja se i dalje prikazuju ovdje.';

  @override
  String get notificationsBlockedBody =>
      'Push obavještenja su isključena za ovu aplikaciju. I dalje ih možete čitati ovdje.';

  @override
  String get notificationsOpenSettings => 'Otvori podešavanja aplikacije';

  @override
  String get notificationsTokenFailed => 'Nije moguće dobiti token uređaja.';

  @override
  String get notificationsFirebaseFailed => 'Firebase poruke nisu uspjele.';

  @override
  String get locationSharingOn => 'Dijeljenje lokacije je uključeno';

  @override
  String get locationSharingOnBody =>
      'Vaša pozicija se šalje kancelariji svakog minuta dok ste na smjeni.';

  @override
  String get locationOffShift => 'Dijeljenje lokacije je isključeno';

  @override
  String get locationOffShiftBody =>
      'Vaša pozicija se dijeli sa kancelarijom samo dok ste prijavljeni na smjenu.';

  @override
  String get locationStarting => 'Pokretanje dijeljenja lokacije…';

  @override
  String get locationProblem => 'Problem sa dijeljenjem lokacije';

  @override
  String get locationNotShared => 'Vaša pozicija se ne dijeli sa kancelarijom.';

  @override
  String get locationServicesOff => 'Usluge lokacije su isključene';

  @override
  String get locationPermissionDenied => 'Dozvola za lokaciju nije data';

  @override
  String get locationPermissionBlocked => 'Dozvola za lokaciju je blokirana';

  @override
  String get locationAllow => 'Dozvoli lokaciju';

  @override
  String get locationOpenSettings => 'Otvori podešavanja lokacije';

  @override
  String get locationNoFix => 'Još nema GPS signala.';

  @override
  String get locationReadFailed => 'Nije moguće očitati lokaciju uređaja.';

  @override
  String locationQueued(String reason) {
    return 'Na čekanju — $reason';
  }

  @override
  String get locationServiceNotificationTitle =>
      'Dijeljenje lokacije je u toku';

  @override
  String get locationServiceNotificationBody =>
      'Kancelarija vidi na kom ste gradilištu. Odjavite se da prekinete.';

  @override
  String get locationServiceChannelName => 'Dijeljenje lokacije';

  @override
  String locationPending(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count očitavanja čeka slanje',
      few: '$count očitavanja čekaju slanje',
      one: '$count očitavanje čeka slanje',
      zero: 'Sve je poslato',
    );
    return '$_temp0';
  }

  @override
  String locationLastSent(String when) {
    return 'Posljednji put poslato $when.';
  }

  @override
  String get locationOpenAppSettings => 'Otvori podešavanja aplikacije';

  @override
  String get roleSuperAdmin => 'Super administrator';

  @override
  String get roleAdmin => 'Administrator';

  @override
  String get roleProjectManager => 'Rukovodilac projekta';

  @override
  String get roleForeman => 'Poslovođa';

  @override
  String get roleWorker => 'Radnik';

  @override
  String get relativeNever => 'nikad';

  @override
  String get relativeJustNow => 'upravo sada';

  @override
  String relativeMinutes(int count) {
    return 'prije $count min';
  }

  @override
  String relativeHours(int count) {
    return 'prije $count h';
  }

  @override
  String relativeDays(int count) {
    return 'prije $count d';
  }

  @override
  String get employeeStatusActive => 'Aktivan';

  @override
  String get employeeStatusOnLeave => 'Na odsustvu';

  @override
  String get employeeStatusSuspended => 'Suspendovan';

  @override
  String get employeeStatusTerminated => 'Raskinut ugovor';

  @override
  String get projectStatusPlanned => 'Planiran';

  @override
  String get projectStatusActive => 'Aktivan';

  @override
  String get projectStatusOnHold => 'Pauziran';

  @override
  String get projectStatusCompleted => 'Završen';

  @override
  String get projectStatusCancelled => 'Otkazan';

  @override
  String get vehicleStatusAvailable => 'Slobodno';

  @override
  String get vehicleStatusAssigned => 'Zaduženo';

  @override
  String get vehicleStatusInService => 'Na servisu';

  @override
  String get vehicleStatusOutOfService => 'Van upotrebe';

  @override
  String get vehicleStatusRentedOut => 'Izdato u zakup';

  @override
  String get toolStatusAvailable => 'Slobodan';

  @override
  String get toolStatusAssigned => 'Zadužen';

  @override
  String get toolStatusUnderRepair => 'Na popravci';

  @override
  String get toolStatusLost => 'Izgubljen';

  @override
  String get toolStatusRetired => 'Rashodovan';

  @override
  String get toolStatusRentedOut => 'Izdato u zakup';

  @override
  String get fuelPetrol => 'Benzin';

  @override
  String get fuelDiesel => 'Dizel';

  @override
  String get fuelElectric => 'Električno';

  @override
  String get fuelHybrid => 'Hibrid';

  @override
  String get fuelLpg => 'LPG';

  @override
  String get notificationTypeEmployeeAssigned => 'Zaposleni dodijeljen';

  @override
  String get notificationTypeProjectAssigned => 'Projekat dodijeljen';

  @override
  String get notificationTypeToolAssigned => 'Alat zadužen';

  @override
  String get notificationTypeVehicleAssigned => 'Vozilo zaduženo';

  @override
  String get notificationTypeAnnouncement => 'Obavještenje';

  @override
  String get settingsLanguage => 'Jezik';

  @override
  String get settingsLanguageSerbian => 'Srpski';

  @override
  String get settingsLanguageEnglish => 'English';

  @override
  String get navTimeEntries => 'Radno vrijeme';

  @override
  String get shiftTitle => 'Moje radno vrijeme';

  @override
  String get shiftRunning => 'Prijavljeni ste na smjenu';

  @override
  String get shiftOff => 'Niste prijavljeni na smjenu';

  @override
  String get shiftUnknown => 'Stanje smjene nije poznato';

  @override
  String get shiftUnknownHint =>
      'Server ne odgovara. Ono što zabilježite biće poslato kad bude signala.';

  @override
  String get shiftClockOutAnyway => 'Odjavi se sa smjene';

  @override
  String shiftSince(String time) {
    return 'Od $time';
  }

  @override
  String shiftElapsed(int hours, int minutes) {
    return '$hours h $minutes min';
  }

  @override
  String get shiftClockIn => 'Prijavi se na smjenu';

  @override
  String get shiftSwipeIn => 'Povuci za dolazak';

  @override
  String get shiftSwipeOut => 'Povuci za odlazak';

  @override
  String get shiftClockOut => 'Odjavi se sa smjene';

  @override
  String get shiftWorking => 'Određujem lokaciju…';

  @override
  String get shiftClockOutTitle => 'Završetak smjene';

  @override
  String get shiftBreakLabel => 'Neplaćena pauza (minuta)';

  @override
  String get shiftBreakHint => 'Ostavite 0 ako je niste koristili.';

  @override
  String get shiftProject => 'Gradilište';

  @override
  String get shiftNoProject => 'Bez gradilišta';

  @override
  String get shiftWorkType => 'Vrsta rada';

  @override
  String get shiftConfirm => 'Potvrdi';

  @override
  String get shiftHistory => 'Posljednji unosi';

  @override
  String get shiftHistoryEmpty => 'Još nema evidentiranih sati.';

  @override
  String get shiftWorked => 'Odrađeno';

  @override
  String get shiftBreak => 'Pauza';

  @override
  String shiftBreakMinutes(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count minuta',
      few: '$count minuta',
      one: '$count minut',
      zero: 'Bez pauze',
    );
    return '$_temp0';
  }

  @override
  String shiftSentBack(String reason) {
    return 'Vraćeno: $reason';
  }

  @override
  String get shiftNotAnEmployee =>
      'Ovaj nalog nije povezan sa zaposlenim, pa ne može da evidentira radno vrijeme.';

  @override
  String get shiftAutoClosed => 'Automatski zatvorena';

  @override
  String get shiftLocationMismatch => 'Prijava van lokacije gradilišta';

  @override
  String get shiftTimeMismatch => 'Prijava van očekivanog vremena smjene';

  @override
  String get timeEntryStatusInProgress => 'U toku';

  @override
  String get timeEntryStatusSubmitted => 'Čeka pregled';

  @override
  String get timeEntryStatusApproved => 'Odobreno';

  @override
  String get timeEntryStatusRejected => 'Vraćeno na doradu';

  @override
  String get workTypeRegular => 'Redovan rad';

  @override
  String get workTypeOvertime => 'Prekovremeni';

  @override
  String get workTypeWeekend => 'Vikend';

  @override
  String get workTypePublicHoliday => 'Praznik';

  @override
  String get workTypeTravel => 'Putovanje';

  @override
  String get attachmentsTitle => 'Dokumenti';

  @override
  String get attachmentsEmpty => 'Na ovom zapisu nema dokumenata.';

  @override
  String get attachmentsExpired => 'Isteklo';

  @override
  String attachmentsExpiresOn(String date) {
    return 'Važi do $date';
  }

  @override
  String get attachmentsOpenFailed => 'Fajl nije moguće otvoriti.';

  @override
  String get attachmentsAddPhoto => 'Dodaj fotografiju';

  @override
  String get attachmentsTakePhoto => 'Slikaj';

  @override
  String get attachmentsFromGallery => 'Izaberi iz galerije';

  @override
  String get attachmentsPhotoNote => 'Napomena (opciono)';

  @override
  String get attachmentsUploading => 'Otpremanje…';

  @override
  String get attachmentsUploaded => 'Fotografija je dodata.';

  @override
  String attachmentsTooLarge(int limit) {
    return 'Fotografija je veća od ograničenja od $limit MB.';
  }

  @override
  String get attachmentsNotAnImage =>
      'Moguće je priložiti samo dokument ili sliku.';

  @override
  String get attachmentsAddDocument => 'Dodaj dokument';

  @override
  String get attachmentsPickFile => 'Izaberi fajl';

  @override
  String get attachmentsChangeFile => 'Izaberi drugi fajl';

  @override
  String get attachmentsCategory => 'Kategorija';

  @override
  String get attachmentsDescription => 'Opis (opciono)';

  @override
  String get attachmentsExpiryDate => 'Datum isteka (opciono)';

  @override
  String get attachmentsRetainUntil => 'Čuvati do (opciono)';

  @override
  String get attachmentsSaved => 'Dokument dodat.';

  @override
  String get attachmentsDeleteTitle => 'Obrisati ovaj dokument?';

  @override
  String attachmentsDeleteBody(String name) {
    return '$name će biti uklonjen. Ovo se ne može poništiti.';
  }

  @override
  String attachmentsRetainedCannotDelete(String date) {
    return 'Čuva se do $date — još se ne može obrisati.';
  }

  @override
  String get attachmentsOpen => 'Otvori';

  @override
  String get attachmentsOpeningExternally => 'Otvaranje u drugoj aplikaciji…';

  @override
  String get attachmentsOpenExternalFailed =>
      'Nijedna aplikacija na telefonu ne može otvoriti ovaj tip fajla.';

  @override
  String get attachmentCategoryContract => 'Ugovor';

  @override
  String get attachmentCategoryCertificate => 'Sertifikat';

  @override
  String get attachmentCategoryMedicalCheck => 'Lekarski pregled';

  @override
  String get attachmentCategoryLicence => 'Licenca';

  @override
  String get attachmentCategoryInsurance => 'Osiguranje';

  @override
  String get attachmentCategorySiteDocument => 'Gradilišna dokumentacija';

  @override
  String get attachmentCategoryPhoto => 'Fotografija';

  @override
  String get attachmentCategoryIdentity => 'Lična karta ili pasoš';

  @override
  String get attachmentCategoryVisa => 'Viza ili dozvola boravka';

  @override
  String get attachmentCategoryDiploma => 'Diploma';

  @override
  String get attachmentCategoryOther => 'Ostalo';

  @override
  String get navWorkItems => 'Moji zadaci';

  @override
  String get workItemsEmpty => 'Nemate ništa na spisku.';

  @override
  String get shiftPickSiteTitle => 'Na kojem ste gradilištu?';

  @override
  String get shiftPickSiteHint =>
      'Danas ste raspoređeni na više gradilišta. Izaberite na kojem radite.';

  @override
  String get workItemsSearchHint => 'Naslov, opis…';

  @override
  String get notificationBulletinPostedTitle => 'Nova objava na oglasnoj ploči';

  @override
  String get workItemsIncludeFinished => 'Prikaži i završeno';

  @override
  String workItemsDue(String date) {
    return 'Rok $date';
  }

  @override
  String get workItemsOverdue => 'Kasni';

  @override
  String get workItemsConfirmMoveTitle => 'Promijeniti status?';

  @override
  String workItemsConfirmMove(String title, String status) {
    return 'Označiti „$title“ kao $status?';
  }

  @override
  String get workItemsNoDueDate => 'Bez roka';

  @override
  String get workItemsNoProject => 'Bez gradilišta';

  @override
  String get workItemsReportDefect => 'Prijavi nedostatak';

  @override
  String get workItemsDefectTitle => 'Šta nije u redu';

  @override
  String get workItemsDefectDescription => 'Detalji (opciono)';

  @override
  String get workItemsDefectSend => 'Prijavi';

  @override
  String get workItemsDefectSent => 'Nedostatak je prijavljen.';

  @override
  String get workItemsDefectNeedsTitle => 'Opišite problem u par riječi.';

  @override
  String workItemsPhotoCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count fotografija',
      few: '$count fotografije',
      one: '$count fotografija',
      zero: 'Bez fotografija',
    );
    return '$_temp0';
  }

  @override
  String get workItemKindTask => 'Zadatak';

  @override
  String get workItemKindDefect => 'Nedostatak';

  @override
  String get workItemStatusOpen => 'Otvoreno';

  @override
  String get workItemStatusInProgress => 'U toku';

  @override
  String get workItemStatusResolved => 'Urađeno, za provjeru';

  @override
  String get workItemStatusClosed => 'Zatvoreno';

  @override
  String get workItemStatusCancelled => 'Otkazano';

  @override
  String get workItemPriorityLow => 'Nizak';

  @override
  String get workItemPriorityNormal => 'Normalan';

  @override
  String get workItemPriorityHigh => 'Visok';

  @override
  String get workItemPriorityUrgent => 'Hitno';

  @override
  String get navSchedule => 'Moj raspored';

  @override
  String get navAbsences => 'Odsustva';

  @override
  String get projectOpenInMaps => 'Otvori u mapama';

  @override
  String get projectOpenInMapsFailed =>
      'Nije bilo moguće otvoriti aplikaciju za mape.';

  @override
  String get navArticleOrders => 'Narudžbe';

  @override
  String get navRefunds => 'Refundacije';

  @override
  String get refundsNew => 'Zatraži refundaciju';

  @override
  String get refundsEmpty => 'Ovdje nema ničega.';

  @override
  String get refundAmount => 'Iznos';

  @override
  String get refundCurrency => 'Valuta';

  @override
  String get refundExpenseDate => 'Dan kad je plaćeno';

  @override
  String get refundReason => 'Zašto firma treba da vrati novac?';

  @override
  String get refundReasonHint => 'Obavezno. Napišite čemu je služilo.';

  @override
  String get refundAttachReceipt => 'Slikaj račun';

  @override
  String get refundSend => 'Pošalji zahtjev';

  @override
  String get refundSent => 'Zahtjev je poslan.';

  @override
  String get refundStatusRequested => 'Čeka odluku';

  @override
  String get refundStatusApproved => 'Odobreno';

  @override
  String get refundStatusRejected => 'Odbijeno';

  @override
  String get refundStatusCancelled => 'Povučeno';

  @override
  String get refundApprove => 'Odobri';

  @override
  String get refundDecline => 'Odbij';

  @override
  String get refundWithdraw => 'Povuci';

  @override
  String get refundDeclineTitle => 'Odbij zahtjev';

  @override
  String get refundDeclineReason => 'Razlog';

  @override
  String refundPaidWith(String month) {
    return 'isplata uz platu za $month';
  }

  @override
  String get notificationTypeRefundRequested => 'Zahtjev za refundaciju';

  @override
  String get notificationTypeRefundDecided => 'Odluka o refundaciji';

  @override
  String get articleOrdersNew => 'Zatraži artikle';

  @override
  String get articleOrdersEmpty => 'Ovdje nema ničega.';

  @override
  String get articleOrdersOpenOnly => 'Samo otvoreno';

  @override
  String get articleOrdersAll => 'Sve';

  @override
  String get articleOrdersItemName => 'Artikal';

  @override
  String get articleOrdersQuantity => 'Količina';

  @override
  String get articleOrdersUnit => 'Jedinica';

  @override
  String get articleOrdersItemNote => 'Veličina, model, ostalo';

  @override
  String get articleOrdersAddItem => 'Dodaj još jedan artikal';

  @override
  String get articleOrdersRemoveItem => 'Ukloni';

  @override
  String get articleOrdersNote => 'Napomena';

  @override
  String get articleOrdersUrgent => 'Hitno';

  @override
  String get articleOrdersSend => 'Pošalji zahtjev';

  @override
  String get articleOrdersSent => 'Zahtjev je poslan.';

  @override
  String get articleOrderStatusRequested => 'Zatraženo';

  @override
  String get articleOrderStatusOrdered => 'Naručeno';

  @override
  String get articleOrderStatusInDelivery => 'U dostavi';

  @override
  String get articleOrderStatusDelivered => 'Dostavljeno';

  @override
  String get articleOrderStatusRejected => 'Odbijeno';

  @override
  String get articleOrderStatusCancelled => 'Povučeno';

  @override
  String get articleOrdersActionOrder => 'Označi kao naručeno';

  @override
  String get articleOrdersActionShip => 'Označi kao u dostavi';

  @override
  String get articleOrdersActionReceived => 'Primio sam';

  @override
  String get articleOrdersActionDelivered => 'Označi kao dostavljeno';

  @override
  String get articleOrdersActionDecline => 'Odbij';

  @override
  String get articleOrdersActionWithdraw => 'Povuci';

  @override
  String get articleOrdersDeclineTitle => 'Odbij zahtjev';

  @override
  String get articleOrdersDeclineReason => 'Razlog';

  @override
  String get notificationTypeArticleOrderRequested => 'Zahtjev za artikle';

  @override
  String get notificationTypeArticleOrderStatusChanged =>
      'Promjena zahtjeva za artikle';

  @override
  String get navWeeklyReports => 'Sedmični izvještaji';

  @override
  String get navMyHousing => 'Moj smještaj';

  @override
  String get requestsSection => 'Zahtjevi uprave';

  @override
  String get requestTitle => 'Zahtjev';

  @override
  String get requestStatusOpen => 'Čeka vas';

  @override
  String get requestStatusOverdue => 'Kasni';

  @override
  String get requestStatusSubmitted => 'Poslano, čeka provjeru';

  @override
  String get requestStatusAccepted => 'Prihvaćeno';

  @override
  String get requestStatusReturned => 'Vraćeno, pošaljite ponovo';

  @override
  String get requestStatusCancelled => 'Povučeno';

  @override
  String requestDue(String date) {
    return 'Rok $date';
  }

  @override
  String get requestReturnedBecause => 'Zašto je vraćeno';

  @override
  String get requestSentFiles => 'Šta ste poslali';

  @override
  String get requestSendHint => 'Pošaljite dokument';

  @override
  String get requestSendNew => 'Pošaljite novi dokument';

  @override
  String get requestTakePhoto => 'Slikaj';

  @override
  String get requestFromGallery => 'Iz galerije';

  @override
  String get requestChooseFile => 'Izaberi datoteku';

  @override
  String get requestRemoveFile => 'Ukloni';

  @override
  String get requestSend => 'Pošalji';

  @override
  String get requestSent => 'Poslano. Uprava će ga provjeriti.';

  @override
  String requestTooManyFiles(int count) {
    return 'Najviše $count datoteka za jedan dokument.';
  }

  @override
  String get requestHistory => 'Istorija';

  @override
  String get requestByYou => 'vi';

  @override
  String get requestByOffice => 'uprava';

  @override
  String get requestEventCreated => 'Zatraženo';

  @override
  String get requestEventSubmitted => 'Poslano';

  @override
  String get requestEventAccepted => 'Prihvaćeno';

  @override
  String get requestEventReturned => 'Vraćeno';

  @override
  String get requestEventCancelled => 'Povučeno';

  @override
  String get scanLicenceMissing =>
      'Zaduženo. Na vašem kartonu nema vozačke dozvole: pošaljite je upravi.';

  @override
  String get scanLicenceExpired =>
      'Zaduženo. Vozačka dozvola na vašem kartonu je istekla: pošaljite novu upravi.';

  @override
  String get navMyDocuments => 'Moji dokumenti';

  @override
  String get myDocumentsTitle => 'Moji dokumenti';

  @override
  String get myDocumentsEmpty => 'Još ništa nije podijeljeno s vama.';

  @override
  String get myDocumentsPersonal => 'Moji dokumenti';

  @override
  String get myDocumentsMyVehicle => 'Vozilo koje vam je zaduženo';

  @override
  String get myDocumentsRegistration => 'Registracija vrijedi do';

  @override
  String get myDocumentsInspection => 'Tehnički pregled do';

  @override
  String get myDocumentsInsurance => 'Osiguranje do';

  @override
  String get myDocumentsTolls => 'Vinjete i putarine';

  @override
  String get myDocumentsVehicleDocuments => 'Dokumenti vozila';

  @override
  String get myDocumentsTollVignette => 'Vinjeta';

  @override
  String get myDocumentsTollTunnel => 'Tunel';

  @override
  String get myDocumentsTollPassage => 'Prolaz';

  @override
  String get myDocumentsTollPaid => 'Plaćeno';

  @override
  String get myDocumentsTollUnpaid => 'Nije plaćeno';

  @override
  String myDocumentsExpiredOn(String date) {
    return 'isteklo $date';
  }

  @override
  String myDocumentsValidUntil(String date) {
    return 'vrijedi do $date';
  }

  @override
  String get myHousingTitle => 'Moj smještaj';

  @override
  String get myHousingEmpty => 'Nemate dodijeljen smještaj.';

  @override
  String myHousingFloor(String floor) {
    return 'Sprat $floor';
  }

  @override
  String myHousingRooms(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count soba',
      few: '$count sobe',
      one: '1 soba',
    );
    return '$_temp0';
  }

  @override
  String myHousingStarts(String date) {
    return 'Useljenje $date';
  }

  @override
  String myHousingSince(String date) {
    return 'Stanujete ovdje od $date';
  }

  @override
  String myHousingUntil(String date) {
    return 'Do $date';
  }

  @override
  String get myHousingNotes => 'Ključevi i kućni red';

  @override
  String get myHousingLandlord => 'Stanodavac';

  @override
  String get myHousingRoommates => 'Stanuju s vama';

  @override
  String get navBulletin => 'Oglasna ploča';

  @override
  String get bulletinTitle => 'Oglasna ploča';

  @override
  String get bulletinEmpty => 'Trenutno nema oglasa.';

  @override
  String bulletinPostedBy(String name) {
    return 'Objavio/la $name';
  }

  @override
  String get scheduleTitle => 'Moj raspored';

  @override
  String get scheduleEmpty => 'Nema rasporeda za naredne dve sedmice.';

  @override
  String get scheduleToday => 'Danas';

  @override
  String get scheduleTomorrow => 'Sutra';

  @override
  String get scheduleContinues => 'Traje dalje';

  @override
  String get scheduleUpcoming => 'Naredne dve sedmice';

  @override
  String scheduleDateRange(String from, String to) {
    return '$from – $to';
  }

  @override
  String get scheduleAway => 'Odsutan';

  @override
  String get scheduleOnSite => 'Raspoređen(a)';

  @override
  String get scheduleAcknowledge => 'Potvrdi';

  @override
  String get scheduleAcknowledged => 'Potvrđeno';

  @override
  String get scheduleAcknowledgeHint =>
      'Pritisni Potvrdi da kancelarija zna da si ovo vidio/la.';

  @override
  String get scheduleAcknowledgeFailed =>
      'Potvrda nije poslana. Provjeri vezu i pokušaj ponovo.';

  @override
  String get absencesTitle => 'Odsustva';

  @override
  String get absencesEmpty => 'Niste tražili nijedno odsustvo.';

  @override
  String get absencesPendingOnly => 'Čeka odgovor';

  @override
  String get absencesRequest => 'Zatraži odsustvo';

  @override
  String get absencesType => 'Vrsta';

  @override
  String get absencesStartDate => 'Od';

  @override
  String get absencesEndDate => 'Do';

  @override
  String get absencesReason => 'Razlog (opciono)';

  @override
  String get absencesSend => 'Pošalji zahtjev';

  @override
  String get absencesSent => 'Zahtjev je poslat.';

  @override
  String get absencesPickDates => 'Izaberi prvi i posljednji dan odsustva.';

  @override
  String get absencesEndsBeforeStart =>
      'Posljednji dan ne može biti prije prvog.';

  @override
  String absencesDayCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count dana',
      few: '$count dana',
      one: '$count dan',
    );
    return '$_temp0';
  }

  @override
  String get absencesWithdraw => 'Povuci';

  @override
  String get absencesWithdrawTitle => 'Povući ovaj zahtjev?';

  @override
  String get absencesWithdrawBody =>
      'Nadređeni više neće vidjeti da tražiš te dane.';

  @override
  String get absencesWithdrawn => 'Zahtjev je povučen.';

  @override
  String get absencesGrantedLocked =>
      'Odobreno odsustvo može da otkaže samo nadređeni.';

  @override
  String absencesAnsweredBy(String name) {
    return 'Odgovorio $name';
  }

  @override
  String get absenceTypeAnnualLeave => 'Godišnji odmor';

  @override
  String get absenceTypeSickLeave => 'Bolovanje';

  @override
  String get absenceTypeUnpaidLeave => 'Neplaćeno odsustvo';

  @override
  String get absenceTypePaidSpecialLeave => 'Plaćeno odsustvo';

  @override
  String get absenceTypeTraining => 'Obuka';

  @override
  String get absenceTypeOther => 'Ostalo';

  @override
  String get absenceStatusRequested => 'Na čekanju';

  @override
  String get absenceStatusApproved => 'Odobreno';

  @override
  String get absenceStatusRejected => 'Odbijeno';

  @override
  String get absenceStatusCancelled => 'Povučeno';

  @override
  String get weeklyReportsTitle => 'Sedmični izvještaji sa gradilišta';

  @override
  String get weeklyReportsDescription =>
      'Pošaljite potpisane sate, Aufmaß ili drugi dokaz o radu za gradilište na koje ste raspoređeni.';

  @override
  String get weeklyReportsSubmit => 'Pošalji izvještaj';

  @override
  String get weeklyReportsProject => 'Gradilište';

  @override
  String get weeklyReportsProjectsFailed =>
      'Nije moguće učitati vaša gradilišta.';

  @override
  String get weeklyReportsIsoYear => 'Godina';

  @override
  String get weeklyReportsIsoWeek => 'Sedmica';

  @override
  String get weeklyReportsType => 'Vrsta';

  @override
  String get weeklyReportsHours => 'Sati';

  @override
  String get weeklyReportsNote => 'Napomena (opciono)';

  @override
  String get weeklyReportsAttachFile => 'Dodaj fajl';

  @override
  String get weeklyReportsFileTooLarge => 'Fajl je veći od dozvoljenih 20 MB.';

  @override
  String get weeklyReportsSend => 'Pošalji';

  @override
  String get notifyEmployeeAction => 'Obavještenja';

  @override
  String get notifyEmployeeTitle => 'Pošalji poruku';

  @override
  String get notifyEmployeeSubject => 'Naslov';

  @override
  String get notifyEmployeeMessage => 'Poruka';

  @override
  String get notifyEmployeeRequireAck => 'Zahtijevaj potvrdu';

  @override
  String get notifyEmployeeRequireAckHint =>
      'Neće moći ništa drugo da radi u aplikaciji dok ne potvrdi da je vidio/vidjela ovo.';

  @override
  String get notifyEmployeeSend => 'Pošalji';

  @override
  String get notifyEmployeeSent => 'Poruka poslata.';

  @override
  String get teamTodayAction => 'Ekipa danas';

  @override
  String get teamTodayTitle => 'Ekipa danas';

  @override
  String get teamTodayEmpty => 'Još niko nije prijavio dolazak danas.';

  @override
  String teamTodayStillWorking(String time) {
    return 'Od $time — još uvijek radi';
  }

  @override
  String get weeklyReportsSent => 'Izvještaj poslat.';

  @override
  String get weeklyReportTypeSignedHours => 'Potpisani sati';

  @override
  String get weeklyReportTypeAufmass => 'Aufmaß';

  @override
  String get weeklyReportTypeOther => 'Ostalo';

  @override
  String get weeklyReportStatusSubmitted => 'Čeka pregled';

  @override
  String get weeklyReportStatusProcessed => 'Obrađeno';

  @override
  String get weeklyReportsHistoryTitle => 'Do sada poslato';

  @override
  String get weeklyReportsHistoryEmpty => 'Još ništa nije poslato.';

  @override
  String weeklyReportsIsoWeekLabel(int isoWeek, int isoYear) {
    return 'KW$isoWeek/$isoYear';
  }

  @override
  String weeklyReportsProcessedOn(String date) {
    return 'Obrađeno $date';
  }

  @override
  String get navVehicleExpenses => 'Troškovi vozila';

  @override
  String get navToolExpenses => 'Troškovi alata';

  @override
  String get vehicleExpensesTitle => 'Troškovi vozila';

  @override
  String get vehicleExpensesEmpty => 'Još nema evidentiranih troškova.';

  @override
  String get vehicleExpensesFuelOnly => 'Samo točenja';

  @override
  String get vehicleExpensesRecord => 'Evidentiraj trošak';

  @override
  String get vehicleExpensesVehicle => 'Vozilo';

  @override
  String get vehicleExpensesKind => 'Vrsta';

  @override
  String get vehicleExpensesAmount => 'Iznos';

  @override
  String get vehicleExpensesLitres => 'Litara';

  @override
  String get vehicleExpensesOdometer => 'Kilometraža';

  @override
  String get vehicleExpensesSupplier => 'Gdje';

  @override
  String get vehicleExpensesNote => 'Napomena';

  @override
  String get vehicleExpensesSend => 'Evidentiraj';

  @override
  String get vehicleExpensesSent => 'Trošak je evidentiran.';

  @override
  String get vehicleExpensesNeedsVehicle => 'Izaberi vozilo.';

  @override
  String get vehicleExpensesNeedsAmount => 'Upiši koliko je koštalo.';

  @override
  String get vehicleExpensesFuelNeedsLitres => 'Upiši koliko je litara sipano.';

  @override
  String get vehicleExpensesOdometerHint =>
      'Nije obavezno, ali dva stanja daju potrošnju.';

  @override
  String get vehicleExpensesCardNumber => 'Broj kartice (DKV)';

  @override
  String get vehicleExpensesCardNumberHint =>
      'Broj otisnut na kartici kojom si platio/la.';

  @override
  String get vehicleExpensesOdometerRequired =>
      'Upiši stanje kilometraže (km).';

  @override
  String get vehicleExpensesReceiptAttach => 'Slikaj račun';

  @override
  String get vehicleExpensesReceiptNeeded =>
      'Točenje goriva traži sliku računa.';

  @override
  String get vehicleExpensesReceiptUploadFailed =>
      'Trošak je snimljen, ali slika računa nije poslana. Pritisni dugme ponovo da je pošalješ.';

  @override
  String get vehicleExpensesNoVehicle =>
      'Nijedno vozilo nije zaduženo na vas. Skeniraj njegov QR kod i zaduži ga prvo.';

  @override
  String vehicleExpensesPerLitre(String price) {
    return '$price po litru';
  }

  @override
  String get vehicleExpenseKindFuel => 'Gorivo';

  @override
  String get vehicleExpenseKindService => 'Servis';

  @override
  String get vehicleExpenseKindRepair => 'Popravka';

  @override
  String get vehicleExpenseKindInsurance => 'Osiguranje';

  @override
  String get vehicleExpenseKindRegistration => 'Registracija';

  @override
  String get vehicleExpenseKindOther => 'Ostalo';

  @override
  String get vehicleExpenseStatusPending => 'Čeka pregled';

  @override
  String get vehicleExpenseStatusApproved => 'Odobreno';

  @override
  String get vehicleExpenseStatusRejected => 'Vraćeno';

  @override
  String vehicleExpensesRejectedReason(String reason) {
    return 'Vraćeno: $reason';
  }

  @override
  String get toolExpensesTitle => 'Troškovi alata';

  @override
  String get toolExpensesEmpty => 'Još nema evidentiranih troškova.';

  @override
  String get toolExpensesRecord => 'Evidentiraj trošak';

  @override
  String get toolExpensesTool => 'Alat';

  @override
  String get toolExpensesKind => 'Vrsta';

  @override
  String get toolExpensesAmount => 'Iznos';

  @override
  String get toolExpensesSupplier => 'Gdje';

  @override
  String get toolExpensesNote => 'Napomena';

  @override
  String get toolExpensesSend => 'Evidentiraj';

  @override
  String get toolExpensesSent => 'Trošak evidentiran.';

  @override
  String get toolExpensesNeedsTool => 'Izaberite alat.';

  @override
  String get toolExpensesNeedsAmount => 'Unesite koliko je koštalo.';

  @override
  String get toolExpenseKindRepair => 'Popravka';

  @override
  String get toolExpenseKindMaintenance => 'Održavanje';

  @override
  String get toolExpenseKindCalibration => 'Kalibracija';

  @override
  String get toolExpenseKindOther => 'Ostalo';

  @override
  String get companySettingsTitle => 'Profil firme';

  @override
  String get companySettingsLogo => 'Logo';

  @override
  String get companySettingsUploadLogo => 'Otpremi logo';

  @override
  String get companySettingsRemoveLogo => 'Ukloni logo';

  @override
  String companySettingsLogoTooLarge(int limit) {
    return 'Logo je veći od $limit MB ograničenja.';
  }

  @override
  String get companySettingsName => 'Naziv firme';

  @override
  String get companySettingsAddress => 'Adresa';

  @override
  String get companySettingsTaxId => 'PIB';

  @override
  String get companySettingsRegistrationNumber => 'Matični broj';

  @override
  String get companySettingsVatNumber => 'PDV broj';

  @override
  String get companySettingsPhone => 'Telefon';

  @override
  String get companySettingsEmail => 'Email';

  @override
  String get companySettingsWeeklyReportsForwardEmail =>
      'Prosljeđivanje sedmičnih izvještaja na';

  @override
  String get companySettingsWeeklyReportsForwardEmailHint =>
      'Opciono — kopija svakog podnijetog sedmičnog izvještaja se šalje na ovaj email.';

  @override
  String get companySettingsSaved => 'Profil firme sačuvan.';

  @override
  String get ledgersTitle => 'Evidencija';

  @override
  String get ledgersEmpty => 'Još nema evidencija.';

  @override
  String get ledgersSearchHint => 'Naziv…';

  @override
  String get ledgersSectionsTitle => 'Sekcije';

  @override
  String get ledgersSectionEmpty => 'Nema redova u ovoj sekciji.';

  @override
  String ledgersRowCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count redova',
      one: '1 red',
    );
    return '$_temp0';
  }

  @override
  String get ledgersNetTotal => 'Neto ukupno';

  @override
  String get workItemsDefectPhoto => 'Fotografija';

  @override
  String get workItemsDefectPhotoAdded => 'Fotografija priložena';

  @override
  String get workItemsDefectPhotoHint => 'Slika je obično cio izvještaj.';

  @override
  String get workItemsDefectPhotoFailed =>
      'Nedostatak je prijavljen, ali fotografija nije priložena.';

  @override
  String get workItemsAddPhoto => 'Dodaj fotografiju';

  @override
  String get failureOffline =>
      'Nema veze sa serverom. Provjerite mrežu i pokušajte ponovo.';

  @override
  String get failureTimeout => 'Server predugo ne odgovara. Pokušajte ponovo.';

  @override
  String get failureCancelled => 'Zahtjev je otkazan.';

  @override
  String get failureCertificate =>
      'Sertifikat servera nije mogao da se provjeri.';

  @override
  String get failureBadRequest =>
      'Zahtjev je odbijen. Provjerite unijete podatke.';

  @override
  String get failureUnauthorized => 'Sesija je istekla. Prijavite se ponovo.';

  @override
  String get failureForbidden => 'Nemate dozvolu za ovu radnju.';

  @override
  String get failureNotFound => 'Traženi podatak nije pronađen.';

  @override
  String get failureConflict => 'Radnja je u sukobu sa trenutnim podacima.';

  @override
  String get failureServer => 'Greška na serveru. Pokušajte kasnije.';

  @override
  String get failureClockDropped =>
      'Prijava ili odjava sa smjene nije poslata jer je predugo čekala bez signala. Javite se nadređenom da upiše tačno vrijeme.';

  @override
  String get failureUnknown => 'Došlo je do greške. Pokušajte ponovo.';

  @override
  String get crashTitle => 'Ovaj ekran ne može da se prikaže';

  @override
  String get crashBody =>
      'Nešto na ovom ekranu je otkazalo pri iscrtavanju. Vratite se nazad i pokušajte ponovo.';

  @override
  String offlineDataNoticeTime(String time) {
    return 'Nema veze — prikazani su podaci sačuvani u $time.';
  }

  @override
  String offlineDataNoticeDate(String date) {
    return 'Nema veze — prikazani su podaci sačuvani $date.';
  }

  @override
  String get offlineDataRetry => 'Pokušaj ponovo';

  @override
  String get toolLookUpHint => 'Unesite QR kod odštampan na pločici alata.';

  @override
  String get serverAddressTitle => 'Adresa servera';

  @override
  String get serverAddressHint =>
      'Adresa servera vaše firme. Pitajte onoga ko ga je postavio; na istom Wi-Fi-ju kao server obično izgleda kao http://192.168.1.20:5000.';

  @override
  String get serverAddressLabel => 'Adresa';

  @override
  String get serverAddressInvalid =>
      'Unesite punu adresu, koja počinje sa https:// (http:// samo za server u lokalnoj mreži)';

  @override
  String get commonSave => 'Sačuvaj';

  @override
  String get shiftWaitingToSend =>
      'Zabilježeno na ovom telefonu. Biće poslato kad bude signala.';

  @override
  String get ackBannerHeading => 'Potrebna potvrda';

  @override
  String get ackConfirmButton => 'Vidio sam';

  @override
  String get ackGatedMessage => 'Prvo potvrdite obavještenje koje čeka';

  @override
  String outboxWaiting(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count prijava čeka slanje',
      few: '$count prijave čekaju slanje',
      one: '$count prijava čeka slanje',
    );
    return '$_temp0';
  }

  @override
  String outboxDefectRefused(String reason) {
    return 'Prijava nedostatka napravljena bez signala je odbijena: $reason';
  }

  @override
  String outboxAbsenceRefused(String reason) {
    return 'Zahtjev za odsustvo napravljen bez signala je odbijen: $reason';
  }

  @override
  String get workItemsNoSiteToday =>
      'Danas niste raspoređeni na gradilište, pa nema na šta prijaviti nedostatak. Zamolite kancelariju da vas rasporedi.';

  @override
  String homeGreetingMorning(String name) {
    return 'Dobro jutro, $name';
  }

  @override
  String homeDateLine(String weekday, String date) {
    return '$weekday, $date';
  }

  @override
  String homeWeekday(String day) {
    String _temp0 = intl.Intl.selectLogic(day, {
      '1': 'ponedjeljak',
      '2': 'utorak',
      '3': 'srijeda',
      '4': 'četvrtak',
      '5': 'petak',
      '6': 'subota',
      'other': 'nedjelja',
    });
    return '$_temp0';
  }

  @override
  String homeGreetingDay(String name) {
    return 'Dobar dan, $name';
  }

  @override
  String homeGreetingEvening(String name) {
    return 'Dobro veče, $name';
  }

  @override
  String get homeOnShift => 'Na smjeni';

  @override
  String get homeOffShift => 'Niste na smjeni';

  @override
  String get homeOffShiftHint => 'Prijavite se kad stignete na gradilište.';

  @override
  String get homeTasksToday => 'Danas na gradilištu';

  @override
  String get homeAllTasks => 'Svi zadaci';

  @override
  String get homeNoTasks => 'Danas vam ništa nije dodijeljeno.';

  @override
  String homeCrewCount(int onSite, int total) {
    return '$onSite od $total';
  }

  @override
  String get homeCrewOnSite => 'na gradilištu';

  @override
  String get navTimeEntriesShort => 'Sati';

  @override
  String get homeCrewNone => 'Danas nema raspoređenih radnika.';

  @override
  String homeNotClockedIn(int count) {
    return 'Nisu prijavljeni: $count';
  }

  @override
  String homeOutsideSite(int count) {
    return 'Izvan gradilišta: $count';
  }

  @override
  String get homeNeedsAttention => 'Traži pažnju';

  @override
  String get homeAllClear => 'Trenutno ništa ne traži vašu pažnju.';

  @override
  String get homeNoShiftYet => 'danas nema prijave';

  @override
  String homeDefectReported(String when) {
    return 'nedostatak prijavljen $when';
  }

  @override
  String homeSitesCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count gradilišta',
      few: '$count gradilišta',
      one: '$count gradilište',
    );
    return '$_temp0';
  }

  @override
  String get moreTitle => 'Više';

  @override
  String get shiftReminderTitle => 'Podsjetnici za smjenu';

  @override
  String get shiftReminderIntro =>
      'Dobijte podsjetnik na ovom telefonu da se prijavite i odjavite. Podešava se ovdje i radi bez interneta.';

  @override
  String get shiftReminderStartSwitch => 'Podsjeti me da se prijavim';

  @override
  String get shiftReminderEndSwitch => 'Podsjeti me da se odjavim';

  @override
  String get shiftReminderEndHint =>
      'Samo ako sam u to vrijeme još prijavljen.';

  @override
  String get shiftReminderTime => 'Vrijeme';

  @override
  String get shiftReminderDays => 'Ovim danima';

  @override
  String get shiftReminderPermissionDenied =>
      'Obavještenja su isključena za ovu aplikaciju, pa se podsjetnik ne može uključiti. Dozvolite ih u postavkama telefona.';

  @override
  String get shiftReminderStartTitle => 'Vrijeme je za prijavu';

  @override
  String get shiftReminderStartBody =>
      'Otvorite aplikaciju i započnite smjenu.';

  @override
  String get shiftReminderEndTitle => 'Jeste li zaboravili da se odjavite?';

  @override
  String get shiftReminderEndBody =>
      'Još ste prijavljeni. Otvorite aplikaciju da završite smjenu.';

  @override
  String get shiftReminderChannel => 'Podsjetnici za smjenu';

  @override
  String get shiftReminderDayMon => 'Pon';

  @override
  String get shiftReminderDayTue => 'Uto';

  @override
  String get shiftReminderDayWed => 'Sri';

  @override
  String get shiftReminderDayThu => 'Čet';

  @override
  String get shiftReminderDayFri => 'Pet';

  @override
  String get shiftReminderDaySat => 'Sub';

  @override
  String get shiftReminderDaySun => 'Ned';

  @override
  String get authMfaTitle => 'Provjera u dva koraka';

  @override
  String get authMfaHint =>
      'Unesite šestocifreni kod iz aplikacije za autentikaciju ili jedan od kodova za oporavak.';

  @override
  String get authMfaCode => 'Kod';

  @override
  String get authMfaConfirm => 'Potvrdi';

  @override
  String get authMfaBack => 'Nazad na prijavu';

  @override
  String get weeklyReportsWorkers => 'Radnici i sati';

  @override
  String get weeklyReportsAddWorker => 'Dodaj radnika';

  @override
  String get weeklyReportsSearchWorker => 'Pretraga po imenu';

  @override
  String get weeklyReportsNoWorkerFound => 'Niko nije pronađen.';

  @override
  String get weeklyReportsRemoveRow => 'Ukloni';

  @override
  String weeklyReportsHoursInMonth(String month) {
    return 'Sati u $month';
  }

  @override
  String weeklyReportsSplitHint(String first, String second) {
    return 'Sedmica prelazi u novi mjesec. Za svakog radnika upišite sate za $first i za $second.';
  }

  @override
  String weeklyReportsTotalHours(String hours) {
    return 'Ukupno: $hours h';
  }

  @override
  String get weeklyReportsTotalOnly => 'Ukupno sati (bez radnika)';

  @override
  String get weeklyReportsPictures => 'Slike potpisane satnice';

  @override
  String get weeklyReportsPicturesHint =>
      'Ako je sedmica na više listova, dodajte sve slike u isti izvještaj.';

  @override
  String get weeklyReportsTakePhoto => 'Slikaj';

  @override
  String get weeklyReportsChooseFiles => 'Izaberi datoteke';

  @override
  String weeklyReportsPagesWorkers(int pages, int workers) {
    return 'Slika: $pages · radnika: $workers';
  }

  @override
  String weeklyReportsPagesOnly(int pages) {
    return 'Slika: $pages';
  }

  @override
  String get weeklyReportsResend => 'Pošalji ponovo';

  @override
  String weeklyReportsCorrectionNote(String note) {
    return 'Vraćeno na ispravku: $note';
  }

  @override
  String get weeklyReportsEnteredByOffice => 'Unijela uprava';

  @override
  String get weeklyReportStatusCorrectionRequested => 'Potrebna korekcija';

  @override
  String get notificationWeeklyReportCorrectionTitle =>
      'Sedmični izvještaj treba korekciju';

  @override
  String notificationWeeklyReportCorrectionBody(
    String projectName,
    String isoWeek,
    String isoYear,
    String note,
  ) {
    return '$projectName — KW$isoWeek/$isoYear: $note';
  }

  @override
  String get notificationWeeklyReportApprovedTitle =>
      'Sedmični izvještaj odobren';

  @override
  String notificationWeeklyReportApprovedBody(
    String projectName,
    String isoWeek,
    String isoYear,
  ) {
    return '$projectName — KW$isoWeek/$isoYear';
  }

  @override
  String get notificationWeeklyReportEnteredByOfficeTitle =>
      'Uprava je unijela sedmični izvještaj';

  @override
  String notificationWeeklyReportEnteredByOfficeBody(
    String projectName,
    String isoWeek,
    String isoYear,
  ) {
    return '$projectName — KW$isoWeek/$isoYear';
  }

  @override
  String get notificationTypeWeeklyReportCorrection =>
      'Sedmični izvještaj treba korekciju';

  @override
  String get notificationTypeWeeklyReportApproved =>
      'Sedmični izvještaj odobren';

  @override
  String get notificationTypeWeeklyReportEnteredByOffice =>
      'Uprava je unijela sedmični izvještaj';

  @override
  String get diaryTitle => 'Dnevnik';

  @override
  String get diarySite => 'Gradilište';

  @override
  String get diaryNoSites =>
      'Niste raspoređeni ni na jedno aktivno gradilište.';

  @override
  String get diaryToday => 'Danas';

  @override
  String get diaryLocked => 'Zaključan';

  @override
  String get diaryDraft => 'Nacrt';

  @override
  String get diaryMissing => 'Nema unosa';

  @override
  String get diaryNoWork => 'Bez rada';

  @override
  String get diaryNotStarted => 'Nije pisan';

  @override
  String diarySummary(int workers, String hours) {
    return '$workers radnika · $hours h';
  }

  @override
  String diaryPhotoCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count fotografija',
      few: '$count fotografije',
      one: '$count fotografija',
    );
    return '$_temp0';
  }

  @override
  String get diaryNeedsText => 'fali opis radova';

  @override
  String get diaryTakePhoto => 'Slikaj';

  @override
  String get diaryFromGallery => 'Iz galerije';

  @override
  String get diaryFinish => 'Dopuni i zaključi';

  @override
  String get diaryFill => 'Popuni';

  @override
  String diaryWaiting(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count dana dnevnika čeka slanje. Ništa se ne briše.',
      few: '$count dana dnevnika čekaju slanje. Ništa se ne briše.',
      one: '$count dan dnevnika čeka slanje. Ništa se ne briše.',
    );
    return '$_temp0';
  }

  @override
  String get diaryWhatDone => 'Šta se radilo?';

  @override
  String get diaryAsYesterday => 'Kao prošli put';

  @override
  String get diaryDetail => 'Dodaj detalj: sprat, osa…';

  @override
  String diaryNoShift(String names) {
    return 'Bez smjene: $names';
  }

  @override
  String diaryNotScheduled(String names) {
    return 'Nisu na rasporedu: $names';
  }

  @override
  String diaryRunning(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count smjena još traje',
      few: '$count smjene još traju',
      one: '$count smjena još traje',
    );
    return '$_temp0';
  }

  @override
  String get diaryWeather => 'Vrijeme';

  @override
  String get diaryStall => 'Zastoj';

  @override
  String get diaryMaterial => 'Materijal';

  @override
  String get diaryVisitors => 'Posjetioci';

  @override
  String get diaryIncident => 'Incident';

  @override
  String get diaryIncidentHelp =>
      'Ne upisujte dijagnoze ni druge podatke o zdravlju.';

  @override
  String get diaryLock => 'Zaključaj dan';

  @override
  String get diaryIsLocked => 'Dan je zaključan';

  @override
  String get diaryLockWaiting => 'Zaključavanje čeka signal.';

  @override
  String get diaryUndo => 'Poništi';

  @override
  String diaryLockedBy(String name) {
    return 'Zaključao: $name';
  }

  @override
  String get diaryStillNeeds => 'Još fali: šta se radilo';

  @override
  String get diarySavedPhone => 'Sačuvano na telefonu, čeka slanje';

  @override
  String get diarySaved => 'Sačuvano';

  @override
  String get diaryOffline =>
      'Nema signala: pišite kao i obično, poslaće se kad se telefon vrati na mrežu.';

  @override
  String get diaryConflict => 'Neko drugi je mijenjao ovaj dan.';

  @override
  String diaryTheirs(String text) {
    return 'Njegov tekst: $text';
  }

  @override
  String get diaryKeepMine => 'Zadrži moje';

  @override
  String get diaryKeepTheirs => 'Uzmi njegovo';

  @override
  String diaryRefused(String reason) {
    return 'Nije prihvaćeno: $reason';
  }

  @override
  String get diaryDiscard => 'Odustani od neposlatog';

  @override
  String get diaryDiscardConfirm =>
      'Tekst i slike koji nisu poslati brišu se s ovog telefona.';

  @override
  String get diaryRemovePhoto => 'Ukloniti ovu sliku?';

  @override
  String get diaryWorkRebar => 'Armatura';

  @override
  String get diaryWorkMasonry => 'Zidanje';

  @override
  String get diaryWorkConcrete => 'Betoniranje';

  @override
  String get diaryWorkFormwork => 'Oplata';

  @override
  String get diaryWorkExcavation => 'Iskop';

  @override
  String get diaryWorkPlaster => 'Malter';

  @override
  String get diaryWeatherSunny => 'Sunčano';

  @override
  String get diaryWeatherCloudy => 'Oblačno';

  @override
  String get diaryWeatherRain => 'Kiša';

  @override
  String get diaryWeatherSnow => 'Snijeg';

  @override
  String get diaryReasonWeather => 'Vrijeme';

  @override
  String get diaryReasonMaterial => 'Materijal';

  @override
  String get diaryReasonBreakdown => 'Kvar';

  @override
  String get diaryReasonCustomer => 'Kupac';

  @override
  String get diaryReasonOther => 'Drugo';

  @override
  String get diaryReminderSwitch => 'Podsjeti me na dnevnik';

  @override
  String get diaryReminderHint =>
      'Izostaje onog dana kad ste dnevnik zaključali.';

  @override
  String get diaryReminderTitle => 'Dnevnik gradilišta';

  @override
  String get diaryReminderBody => 'Slikajte i upišite šta se danas radilo.';
}
