// ignore: unused_import
import 'package:intl/intl.dart' as intl;
import 'app_localizations.dart';

// ignore_for_file: type=lint

/// The translations for English (`en`).
class AppLocalizationsEn extends AppLocalizations {
  AppLocalizationsEn([String locale = 'en']) : super(locale);

  @override
  String get appName => 'QPlan';

  @override
  String get noRightTitle => 'Not allowed';

  @override
  String get noRightVehicleRates =>
      'You may not see or enter vehicle rental prices.';

  @override
  String get noRightVehicleRentals =>
      'You may not see or enter vehicle rentals and their prices.';

  @override
  String get noRightToolRates => 'You may not see or enter tool rental prices.';

  @override
  String get noRightToolRentals =>
      'You may not see or enter tool rentals and their prices.';

  @override
  String get noRightFinance => 'The finance right is given by a Super Admin.';

  @override
  String get commonCancel => 'Cancel';

  @override
  String get commonDelete => 'Delete';

  @override
  String get commonEdit => 'Edit';

  @override
  String get commonAdd => 'Add';

  @override
  String get commonStatus => 'Status';

  @override
  String get vehicleFormAddTitle => 'Add a vehicle';

  @override
  String get vehicleFormEditTitle => 'Edit vehicle';

  @override
  String get vehicleFormBrand => 'Brand';

  @override
  String get vehicleFormModel => 'Model';

  @override
  String get vehicleFormAdded => 'Vehicle added.';

  @override
  String get vehicleFormSaved => 'Vehicle updated.';

  @override
  String get vehicleDeleteTitle => 'Delete this vehicle?';

  @override
  String vehicleDeleteBody(String name) {
    return '$name will be removed. This cannot be undone.';
  }

  @override
  String get commonRetry => 'Try again';

  @override
  String get commonLoadMore => 'Load more';

  @override
  String commonTotalCount(int count) {
    return '$count total';
  }

  @override
  String commonCountOfTotal(int shown, int total) {
    return '$shown of $total';
  }

  @override
  String get commonSignIn => 'Sign in';

  @override
  String get commonSignOut => 'Sign out';

  @override
  String get accountDeleteTitle => 'Request account deletion';

  @override
  String get accountDeleteQuestion => 'Request account deletion?';

  @override
  String get accountDeleteBody =>
      'The office will receive your request and erase your personal data (contact details, location, absence reasons). Hours and pay records are kept for as long as the law requires. The account is not deleted right away.';

  @override
  String get accountDeleteSend => 'Send request';

  @override
  String get accountDeleteSent => 'Your request was sent to the office.';

  @override
  String get commonSignOutQuestion => 'Sign out?';

  @override
  String get commonSignOutBody =>
      'You will need to sign in again to use the app.';

  @override
  String get commonNotSet => '—';

  @override
  String get commonDetails => 'Details';

  @override
  String get commonAssignment => 'Assignment';

  @override
  String get commonContact => 'Contact';

  @override
  String get commonEmployment => 'Employment';

  @override
  String get commonAccount => 'Account';

  @override
  String get commonResources => 'Resources';

  @override
  String get commonCompany => 'Company';

  @override
  String get commonEmployee => 'Employee';

  @override
  String get commonMaterial => 'Material';

  @override
  String get commonTool => 'Tool';

  @override
  String get commonVehicle => 'Vehicle';

  @override
  String get commonProject => 'Project';

  @override
  String get commonAlerts => 'Alerts';

  @override
  String get authSignInSubtitle => 'Sign in to your work account';

  @override
  String get authEmail => 'Email';

  @override
  String get authPassword => 'Password';

  @override
  String get authCurrentPassword => 'Current password';

  @override
  String get authNewPassword => 'New password';

  @override
  String get authConfirmPassword => 'Confirm new password';

  @override
  String get authShowPassword => 'Show password';

  @override
  String get authHidePassword => 'Hide password';

  @override
  String get authForgotPassword => 'Forgot password?';

  @override
  String get authResetPassword => 'Reset password';

  @override
  String get authResetIntro =>
      'Enter the email address of your work account. If an account exists, we will send a link to choose a new password.';

  @override
  String get authResetSent =>
      'If that address belongs to an account, a reset link is on its way.';

  @override
  String get authSendResetLink => 'Send reset link';

  @override
  String get authSendAgain => 'Send again';

  @override
  String get authChangePassword => 'Change password';

  @override
  String get authPasswordChanged => 'Password changed';

  @override
  String get authPasswordChangedBody =>
      'Your password has been updated. For security, all your signed-in devices have been signed out.';

  @override
  String get authSignInAgain => 'Sign in again';

  @override
  String get authSessionExpired =>
      'Your session has expired. Please sign in again.';

  @override
  String get validationEmailRequired => 'Email is required.';

  @override
  String get validationEmailInvalid => 'Enter a valid email address.';

  @override
  String get validationPasswordRequired => 'Password is required.';

  @override
  String get validationPasswordMinLength =>
      'Password must be at least 8 characters long.';

  @override
  String validationFieldRequired(String field) {
    return '$field is required.';
  }

  @override
  String get validationPasswordUpper =>
      'Password must contain an upper-case letter.';

  @override
  String get validationPasswordLower =>
      'Password must contain a lower-case letter.';

  @override
  String get validationPasswordDigit => 'Password must contain a digit.';

  @override
  String get validationPasswordsDiffer => 'The passwords do not match.';

  @override
  String get validationConfirmPassword => 'Confirm the new password.';

  @override
  String get errorNoConnection =>
      'No connection to the server. Check your network and try again.';

  @override
  String get errorTimeout =>
      'The server took too long to respond. Please try again.';

  @override
  String get errorCancelled => 'The request was cancelled.';

  @override
  String get errorCertificate =>
      'The server certificate could not be verified.';

  @override
  String get errorServer =>
      'The server encountered an error. Please try again later.';

  @override
  String get errorNotFound => 'The requested item could not be found.';

  @override
  String get errorForbidden =>
      'You do not have permission to perform this action.';

  @override
  String get errorBadRequest =>
      'The request was rejected. Please check the entered data.';

  @override
  String get errorConflict => 'The action conflicts with the current data.';

  @override
  String get errorUnknown => 'Something went wrong. Please try again.';

  @override
  String get navHome => 'Home';

  @override
  String get navEmployees => 'Employees';

  @override
  String get navProjects => 'Projects';

  @override
  String get navVehicles => 'Vehicles';

  @override
  String get navTools => 'Tools';

  @override
  String get navMaterials => 'Materials';

  @override
  String get navNotifications => 'Notifications';

  @override
  String get employeesSearchHint => 'Name, number, position…';

  @override
  String get employeesEmpty => 'No employees match your search.';

  @override
  String get employeeNumber => 'Employee number';

  @override
  String get employeePosition => 'Position';

  @override
  String get employeePhone => 'Phone';

  @override
  String get employeeEmail => 'Email';

  @override
  String get employeeAddress => 'Address';

  @override
  String get employeeDateOfBirth => 'Date of birth';

  @override
  String get employeeEmployedSince => 'Employed since';

  @override
  String get employeeAppAccount => 'App account';

  @override
  String get employeeNoProjects => 'Not assigned to any project';

  @override
  String get projectsSearchHint => 'Name, client, address…';

  @override
  String get projectsEmpty => 'No projects match your search.';

  @override
  String get projectClient => 'Client';

  @override
  String projectSubOf(String name) {
    return 'Part of $name';
  }

  @override
  String get projectAddress => 'Address';

  @override
  String get projectStartDate => 'Start date';

  @override
  String get projectEndDate => 'End date';

  @override
  String get projectCoordinates => 'Coordinates';

  @override
  String get projectCrewEmpty => 'Nobody assigned yet';

  @override
  String projectAssignedCount(int count) {
    return '$count assigned';
  }

  @override
  String get projectCrewTitle => 'Crew';

  @override
  String projectCrewCount(int count) {
    return 'Crew ($count)';
  }

  @override
  String employeeProjectsCount(int count) {
    return 'Projects ($count)';
  }

  @override
  String projectAssignedOn(String date) {
    return 'Assigned $date';
  }

  @override
  String projectMemberSubtitle(String position, String number) {
    return '$position · $number';
  }

  @override
  String get vehiclesSearchHint => 'Brand, model, registration…';

  @override
  String get vehiclesEmpty => 'No vehicles match your search.';

  @override
  String get vehicleRegistration => 'Registration number';

  @override
  String get vehicleTdNumber => 'TD (internal number)';

  @override
  String get vehicleTdNumberHint =>
      'Optional. Leave blank if you do not know it; the office will fill it in.';

  @override
  String get vehicleRegistrationValidUntil => 'Registered until';

  @override
  String get vehicleInspectionValidUntil => 'Inspection until';

  @override
  String get vehicleInsuranceValidUntil => 'Insurance until';

  @override
  String get vehicleNextServiceDue => 'Service due';

  @override
  String get vehicleRentedUntil => 'Rented until';

  @override
  String get vehicleDueBack => 'Due back';

  @override
  String get vehicleOwnershipType => 'Ownership';

  @override
  String get vehicleFuelType => 'Fuel type';

  @override
  String get vehicleUnassigned => 'Not assigned to any employee';

  @override
  String get toolsSearchHint => 'Name, category, serial number…';

  @override
  String get toolsEmpty => 'No tools match your search.';

  @override
  String get toolSerialNumber => 'Serial number';

  @override
  String get toolFormAddTitle => 'Add a tool';

  @override
  String get toolFormEditTitle => 'Edit tool';

  @override
  String get toolFormName => 'Name';

  @override
  String get toolFormCategory => 'Category';

  @override
  String get toolFormAdded => 'Tool added.';

  @override
  String get toolFormSaved => 'Tool updated.';

  @override
  String get toolDeleteTitle => 'Delete this tool?';

  @override
  String toolDeleteBody(String name) {
    return '$name will be removed. This cannot be undone.';
  }

  @override
  String get toolQrCode => 'QR code';

  @override
  String get toolUncategorised => 'Uncategorised';

  @override
  String get toolNotHeld => 'Not held by an employee';

  @override
  String get toolNotOnProject => 'Not assigned to any project';

  @override
  String get toolLookUp => 'Look up a tool';

  @override
  String get toolLookUpAction => 'Look up';

  @override
  String get toolLookUpByQr => 'Look up by QR code';

  @override
  String get toolByQrCode => 'By QR code';

  @override
  String get vehicleQrCode => 'QR code';

  @override
  String get vehicleOwnershipTypeOwned => 'Owned';

  @override
  String get vehicleOwnershipTypeRented => 'Rented';

  @override
  String get vehicleRentalProvider => 'Rented from';

  @override
  String get vehicleRentalMonthlyAmount => 'Monthly rate';

  @override
  String vehicleLoanedOutTo(String name) {
    return 'Loaned out to $name';
  }

  @override
  String get rentalRatesTitle => 'Rental / lease';

  @override
  String get rentalRatesAdd => 'Add a rate';

  @override
  String get rentalRatesEditTitle => 'Edit rate';

  @override
  String get rentalRatesEmpty => 'No rate on file yet.';

  @override
  String get rentalRatesProvider => 'Provider (optional)';

  @override
  String get rentalRatesNote => 'Note (optional)';

  @override
  String get rentalRatesMonthlyAmount => 'Monthly amount';

  @override
  String get rentalRatesStartDate => 'From';

  @override
  String get rentalRatesEndDate => 'To (optional, open-ended if blank)';

  @override
  String get rentalRatesOpenEnded => 'Open';

  @override
  String get rentalRatesDeleteTitle => 'Delete this rate?';

  @override
  String get rentalRatesDeleteBody => 'This cannot be undone.';

  @override
  String get rentalRatesSaved => 'Rental rate saved.';

  @override
  String get vehicleTollsTitle => 'Vignettes and tunnels';

  @override
  String get vehicleTollsEmpty => 'No vignettes or tunnels on file';

  @override
  String vehicleTollValidUntil(String date) {
    return 'Valid until $date';
  }

  @override
  String get vehicleTollTypeVignette => 'Vignette';

  @override
  String get vehicleTollTypeTunnel => 'Tunnel';

  @override
  String get vehicleTollTypePassage => 'Passage';

  @override
  String get vehicleTollStatePaid => 'Paid';

  @override
  String get vehicleTollStateUnpaid => 'Not paid';

  @override
  String get vehicleTollStateExpiringSoon => 'Expiring soon';

  @override
  String get vehicleTollStateExpired => 'Expired';

  @override
  String get rentalOutTitle => 'Loaned out';

  @override
  String get rentalOutAdd => 'Loan it out';

  @override
  String get rentalOutEditTitle => 'Edit loan';

  @override
  String get rentalOutEmpty => 'Not currently loaned out to anyone.';

  @override
  String get rentalOutRenterName => 'Renter\'s name';

  @override
  String get rentalOutCustomer => 'Linked customer (optional)';

  @override
  String get rentalOutNoCustomer => 'No linked customer';

  @override
  String get rentalOutDailyRate => 'Daily rate';

  @override
  String get rentalOutStartDate => 'From';

  @override
  String get rentalOutStillOut => 'Still out';

  @override
  String get rentalOutReturn => 'Mark returned';

  @override
  String get rentalOutReturned => 'Marked as returned.';

  @override
  String get rentalOutDeleteTitle => 'Delete this loan?';

  @override
  String get rentalOutDeleteBody => 'This cannot be undone.';

  @override
  String get rentalOutSaved => 'Loan saved.';

  @override
  String get scanTitle => 'Scan or look up';

  @override
  String get scanHint =>
      'Scan the QR label on the tool or vehicle, or enter its code below.';

  @override
  String get scanAction => 'Scan QR code';

  @override
  String get scanToggleFlash => 'Toggle flashlight';

  @override
  String get scanCodeLabel => 'QR code';

  @override
  String get scanToolFound => 'Tool';

  @override
  String get scanVehicleFound => 'Vehicle';

  @override
  String get scanCheckOutToMe => 'Check out to me';

  @override
  String get scanReturn => 'Return';

  @override
  String get scanCheckedOutToYou => 'Checked out to you';

  @override
  String scanCheckedOutToOther(String name) {
    return 'Checked out to $name';
  }

  @override
  String get scanNotCheckedOut => 'Not currently checked out';

  @override
  String get scanCheckOutSuccess => 'Checked out to you.';

  @override
  String get scanReturnSuccess => 'Returned.';

  @override
  String get scanCameraPermissionDenied =>
      'Camera permission is required to scan a QR code.';

  @override
  String get scanTransferToEmployee => 'Transfer to employee';

  @override
  String get scanTransferToProject => 'Transfer to site';

  @override
  String get scanPickEmployee => 'Employee';

  @override
  String get scanPickProject => 'Site';

  @override
  String get scanTransferConfirm => 'Transfer';

  @override
  String scanTransferSuccess(String name) {
    return 'Transferred to $name.';
  }

  @override
  String scanTransferProjectSuccess(String name) {
    return 'Placed on $name.';
  }

  @override
  String toolCategoryLine(String category) {
    return 'Category: $category';
  }

  @override
  String toolSerialLine(String serial) {
    return 'Serial number: $serial';
  }

  @override
  String get materialsSearchHint => 'Name, warehouse…';

  @override
  String get materialsEmpty => 'No materials match your search.';

  @override
  String get materialStock => 'Stock';

  @override
  String get materialWarehouse => 'Warehouse';

  @override
  String get materialWarehouseStock => 'Warehouse stock';

  @override
  String get materialWarehouseOnly => 'Warehouse stock only';

  @override
  String get materialFormAddTitle => 'Add a material';

  @override
  String get materialFormEditTitle => 'Edit material';

  @override
  String get materialFormName => 'Name';

  @override
  String get materialFormUnit => 'Unit';

  @override
  String get materialFormUnitPrice => 'Unit price (optional)';

  @override
  String get materialFormAdded => 'Material added.';

  @override
  String get materialFormSaved => 'Material updated.';

  @override
  String get materialDeleteTitle => 'Delete this material?';

  @override
  String materialDeleteBody(String name) {
    return '$name will be removed. This cannot be undone.';
  }

  @override
  String get materialWarehouseNote => 'Warehouse stock, not tied to a project';

  @override
  String get materialLastUpdated => 'Last updated';

  @override
  String get materialNoAssignment => 'No assignment';

  @override
  String get employeeFormAddTitle => 'Add an employee';

  @override
  String get employeeFormEditTitle => 'Edit employee';

  @override
  String get employeeFormNumber => 'Employee number';

  @override
  String get employeeFormFirstName => 'First name';

  @override
  String get employeeFormLastName => 'Last name';

  @override
  String get employeeFormEmploymentDate => 'Employment date';

  @override
  String get employeeFormAdded => 'Employee added.';

  @override
  String get employeeFormSaved => 'Employee updated.';

  @override
  String get employeeDeleteTitle => 'Delete this employee?';

  @override
  String employeeDeleteBody(String name) {
    return '$name will be removed. This cannot be undone.';
  }

  @override
  String get employeeType => 'Type';

  @override
  String get employeeTypeEmployee => 'Employee';

  @override
  String get employeeTypeSubcontractor => 'Subcontractor';

  @override
  String get projectFormAddTitle => 'Add a project';

  @override
  String get projectFormEditTitle => 'Edit project';

  @override
  String get projectFormName => 'Project name';

  @override
  String get projectFormDescription => 'Description (optional)';

  @override
  String get projectFormParentProject => 'Parent project (optional)';

  @override
  String get projectFormNoParent => 'No parent — a main project';

  @override
  String get projectFormNoCustomer => 'No customer';

  @override
  String get projectFormCountryCode => 'Country code (e.g. BA)';

  @override
  String get projectFormShiftStartTime => 'Shift start time (optional)';

  @override
  String get projectFormContractValue => 'Contract value (optional)';

  @override
  String get projectFormLatitude => 'Latitude';

  @override
  String get projectFormLongitude => 'Longitude';

  @override
  String get projectFormAdded => 'Project added.';

  @override
  String get projectFormSaved => 'Project updated.';

  @override
  String get projectDeleteTitle => 'Delete this project?';

  @override
  String projectDeleteBody(String name) {
    return '$name will be removed. This cannot be undone.';
  }

  @override
  String get notificationsEmpty => 'No notifications yet.';

  @override
  String get notificationsUnreadEmpty => 'Nothing unread.';

  @override
  String get notificationsUnread => 'Unread';

  @override
  String notificationsUnreadCount(int count) {
    return 'Unread ($count)';
  }

  @override
  String get notificationsMarkAllRead => 'Mark all read';

  @override
  String notificationsAcknowledgedOn(String date) {
    return 'Confirmed on $date';
  }

  @override
  String get notificationsOpenRelated => 'Open';

  @override
  String get notificationProjectAssignedTitle => 'New project assigned';

  @override
  String notificationProjectAssignedBody(String projectName) {
    return 'You have been assigned to project \"$projectName\".';
  }

  @override
  String notificationProjectAssignedBodyWithAddress(
    String projectName,
    String address,
  ) {
    return 'You have been assigned to project \"$projectName\", at $address.';
  }

  @override
  String notificationProjectAssignedBodyFull(
    String projectName,
    String address,
    String shiftStartTime,
  ) {
    return 'You have been assigned to project \"$projectName\", at $address. Shift starts at $shiftStartTime.';
  }

  @override
  String notificationScheduleTitle(String date) {
    return 'Schedule for $date';
  }

  @override
  String notificationScheduleBody(String date, String projectName) {
    return 'On $date you are posted to \"$projectName\".';
  }

  @override
  String get notificationScheduleReminderTitle =>
      'Please confirm your schedule';

  @override
  String notificationScheduleReminderBody(String date, String projectName) {
    return 'Your schedule for $date is waiting for you to confirm it: \"$projectName\".';
  }

  @override
  String notificationScheduleAddress(String address) {
    return ' At $address.';
  }

  @override
  String notificationScheduleShift(String shiftStartTime) {
    return ' Shift starts at $shiftStartTime.';
  }

  @override
  String get notificationEmployeeAssignedTitle =>
      'Employee assigned to your project';

  @override
  String notificationEmployeeAssignedBody(
    String employeeName,
    String projectName,
  ) {
    return '$employeeName has been assigned to project \"$projectName\".';
  }

  @override
  String get notificationVehicleAssignedTitle => 'Vehicle assigned';

  @override
  String notificationVehicleAssignedBody(
    String brand,
    String model,
    String registration,
  ) {
    return 'Vehicle $brand $model ($registration) has been assigned to you.';
  }

  @override
  String get notificationToolAssignedTitle => 'Tool assigned';

  @override
  String notificationToolAssignedBody(String toolName) {
    return 'Tool \"$toolName\" has been assigned to you.';
  }

  @override
  String get notificationDocumentExpiringTitle => 'Document expiring soon';

  @override
  String get notificationDocumentExpiredTitle => 'Document has expired';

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
  String get notificationTaskAssignedTitle => 'Task assigned to you';

  @override
  String get notificationDefectAssignedTitle => 'Defect assigned to you';

  @override
  String notificationWorkItemAssignedBodyWithDueDate(
    String title,
    String dueDate,
  ) {
    return '$title — due $dueDate';
  }

  @override
  String get notificationWorkItemOverdueTitle => 'Overdue';

  @override
  String get notificationWorkItemDueSoonTitle => 'Due soon';

  @override
  String notificationWorkItemDueBody(String title, String dueDate) {
    return '$title ($dueDate)';
  }

  @override
  String get notificationShiftAutoClosedTitle => 'Shift closed automatically';

  @override
  String notificationShiftAutoClosedBody(String shiftDate) {
    return 'You did not clock out on $shiftDate, so the shift was closed automatically and is waiting for review.';
  }

  @override
  String get notificationAbsenceEditProposedTitle =>
      'Change proposed for approved leave';

  @override
  String notificationAbsenceEditProposedBody(String startDate, String endDate) {
    return '$startDate–$endDate — please confirm or decline.';
  }

  @override
  String get notificationAbsenceEditConfirmedTitle => 'Leave change confirmed';

  @override
  String notificationAbsenceEditConfirmedBody(
    String startDate,
    String endDate,
  ) {
    return '$startDate–$endDate';
  }

  @override
  String get notificationAbsenceEditDeclinedTitle => 'Leave change declined';

  @override
  String get notificationAbsenceEditDeclinedBody =>
      'The other side declined your proposed change.';

  @override
  String get notificationWeeklyReportDueTitle =>
      'Weekly hours not yet submitted';

  @override
  String notificationWeeklyReportDueBody(
    String projectName,
    String isoWeek,
    String isoYear,
  ) {
    return '$projectName — KW$isoWeek/$isoYear';
  }

  @override
  String get notificationEmployeeClockedInTitle => 'Clocked in';

  @override
  String notificationEmployeeClockedInBody(
    String employeeName,
    String projectName,
  ) {
    return '$employeeName clocked in at $projectName.';
  }

  @override
  String get notificationEmployeeClockedOutTitle => 'Clocked out';

  @override
  String notificationEmployeeClockedOutBody(
    String employeeName,
    String projectName,
    String hours,
    String minutes,
  ) {
    return '$employeeName clocked out from $projectName after ${hours}h ${minutes}m.';
  }

  @override
  String get notificationUnassignedClockInTitle =>
      'Clock-in at an unassigned site';

  @override
  String notificationUnassignedClockInBody(
    String employeeName,
    String projectName,
  ) {
    return '$employeeName clocked in at $projectName, but is not currently posted there.';
  }

  @override
  String get notificationClockInLocationMismatchTitle =>
      'Clock-in location mismatch';

  @override
  String notificationClockInLocationMismatchBody(
    String employeeName,
    String projectName,
  ) {
    return '$employeeName clocked in at $projectName, but their GPS location does not match the site.';
  }

  @override
  String get notificationDefectReportedTitle => 'New defect reported';

  @override
  String notificationDefectReportedBody(String reporterName, String title) {
    return '$reporterName reported: $title';
  }

  @override
  String get notificationAccommodationAssignedTitle => 'New accommodation';

  @override
  String notificationAccommodationAssignedBody(
    String accommodationName,
    String startDate,
  ) {
    return 'You have been housed at $accommodationName from $startDate';
  }

  @override
  String get notificationTypeAccommodationAssigned => 'New accommodation';

  @override
  String get businessUnit => 'Business unit';

  @override
  String get notificationEmployeeBranchChangedTitle => 'Business unit changed';

  @override
  String notificationEmployeeBranchChangedBody(
    String branchName,
    String startDate,
  ) {
    return 'You are employed in $branchName from $startDate';
  }

  @override
  String notificationEmployeeBranchChangedNoneBody(String startDate) {
    return 'From $startDate you are not assigned to any business unit';
  }

  @override
  String get notificationTypeEmployeeBranchChanged => 'Business unit';

  @override
  String get notificationAccommodationContractExpiringTitle =>
      'Housing contract ending';

  @override
  String notificationAccommodationContractExpiringBody(
    String accommodationName,
    String contractEnd,
  ) {
    return 'The contract for $accommodationName ends on $contractEnd';
  }

  @override
  String get notificationTypeAccommodationContractExpiring =>
      'Housing contract ending';

  @override
  String get notificationMaterialLowStockTitle => 'Low stock';

  @override
  String notificationMaterialLowStockBody(
    String materialName,
    String quantity,
    String unit,
    String minimum,
  ) {
    return '$materialName: $quantity $unit left, below the minimum of $minimum.';
  }

  @override
  String get notificationTimeEntryRejectedTitle => 'Hours sent back';

  @override
  String notificationTimeEntryRejectedBody(String date, String note) {
    return 'Your hours for $date were sent back: $note';
  }

  @override
  String get notificationAbsenceApprovedTitle => 'Time off approved';

  @override
  String notificationAbsenceApprovedBody(String startDate, String endDate) {
    return 'Your time off from $startDate to $endDate was approved.';
  }

  @override
  String get notificationAbsenceRefusedTitle => 'Time off refused';

  @override
  String notificationAbsenceRefusedBody(
    String startDate,
    String endDate,
    String note,
  ) {
    return 'Your time off from $startDate to $endDate was refused: $note';
  }

  @override
  String notificationAbsenceRefusedBodyNoReason(
    String startDate,
    String endDate,
  ) {
    return 'Your time off from $startDate to $endDate was refused.';
  }

  @override
  String get notificationVehicleExpenseSubmittedTitle => 'Cost to review';

  @override
  String notificationVehicleExpenseSubmittedBody(
    String vehicleName,
    String date,
  ) {
    return '$vehicleName ($date) is waiting for review.';
  }

  @override
  String get notificationVehicleExpenseSubmittedBulkTitle => 'Costs to review';

  @override
  String notificationVehicleExpenseSubmittedBulkBody(int count) {
    return '$count costs are waiting for review.';
  }

  @override
  String get notificationVehicleExpenseRejectedTitle => 'Cost sent back';

  @override
  String notificationVehicleExpenseRejectedBody(
    String vehicleName,
    String date,
    String note,
  ) {
    return '$vehicleName ($date) was sent back: $note';
  }

  @override
  String get notificationAbsenceRequestedTitle => 'Time off requested';

  @override
  String notificationAbsenceRequestedBody(
    String employeeName,
    String startDate,
    String endDate,
  ) {
    return '$employeeName asked for time off, from $startDate to $endDate.';
  }

  @override
  String get notificationDocumentRetentionEndedTitle =>
      'Document retention period ended';

  @override
  String notificationDocumentRetentionEndedBody(
    String fileName,
    String retainUntil,
  ) {
    return '$fileName no longer has to be kept (was until $retainUntil). Delete it yourself if it is no longer needed.';
  }

  @override
  String notificationDocumentRetentionEndedBodyWithOwner(
    String fileName,
    String ownerName,
    String retainUntil,
  ) {
    return '$fileName — $ownerName no longer has to be kept (was until $retainUntil). Delete it yourself if it is no longer needed.';
  }

  @override
  String get notificationTypeDirectMessage => 'Direct message';

  @override
  String get notificationTypeDocumentExpiring => 'Document expiring';

  @override
  String get notificationTypeTaskAssigned => 'Task assigned';

  @override
  String get notificationTypeDefectAssigned => 'Defect assigned';

  @override
  String get notificationTypeWorkItemDue => 'Work due';

  @override
  String get notificationTypeShiftAutoClosed => 'Shift auto-closed';

  @override
  String get notificationTypeBulletinPosted => 'Bulletin post';

  @override
  String get notificationTypeAbsenceEditProposed => 'Leave change';

  @override
  String get notificationTypeWeeklyReportDue => 'Weekly report due';

  @override
  String get notificationTypeEmployeeClockedIn => 'Clocked in';

  @override
  String get notificationTypeEmployeeClockedOut => 'Clocked out';

  @override
  String get notificationTypeUnassignedProjectClockIn => 'Unassigned clock-in';

  @override
  String get notificationTypeDefectReported => 'Defect reported';

  @override
  String get notificationTypeVehicleExpenseRejected => 'Cost sent back';

  @override
  String get notificationTypeVehicleExpenseSubmitted => 'Cost to review';

  @override
  String get notificationTypeTimeEntryRejected => 'Hours sent back';

  @override
  String get notificationTypeMaterialLowStock => 'Low stock';

  @override
  String get notificationTypeAbsenceDecided => 'Time off decision';

  @override
  String get notificationTypeAbsenceRequested => 'Leave requested';

  @override
  String get notificationTypeDocumentRetentionEnded =>
      'Document retention ended';

  @override
  String get announceTitle => 'Send an announcement';

  @override
  String get announceSubject => 'Subject';

  @override
  String get announceMessage => 'Message';

  @override
  String get announceAudienceRole => 'Role';

  @override
  String get announceEveryRole => 'Every role';

  @override
  String get announceAudienceProject => 'Project';

  @override
  String get announceEveryProject => 'Every project';

  @override
  String get announceAudienceGroup => 'Group';

  @override
  String get announceEveryGroup => 'Every group';

  @override
  String get announceRequiresAcknowledgment =>
      'Require confirmation before recipients can do anything else';

  @override
  String get announceHint =>
      'A phone notification cannot be recalled — the audience is the one thing worth checking twice.';

  @override
  String get announceSend => 'Send';

  @override
  String announceSent(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: 'Sent to $count people.',
      one: 'Sent to 1 person.',
      zero: 'Sent to nobody — nobody matched.',
    );
    return '$_temp0';
  }

  @override
  String get notificationsDisabled =>
      'Notifications are turned off for this app.';

  @override
  String get notificationsNotConfigured =>
      'Push notifications are not configured in this build.';

  @override
  String get notificationsNotConfiguredBody =>
      'Push delivery is not configured in this build. Notifications are still listed here.';

  @override
  String get notificationsBlockedBody =>
      'Push notifications are turned off for this app. You can still read them here.';

  @override
  String get notificationsOpenSettings => 'Open app settings';

  @override
  String get notificationsTokenFailed => 'Could not obtain a device token.';

  @override
  String get notificationsFirebaseFailed => 'Firebase messaging failed.';

  @override
  String get locationSharingOn => 'Location sharing is on';

  @override
  String get locationSharingOnBody =>
      'Your position is sent to the office every minute while you are on shift.';

  @override
  String get locationOffShift => 'Location sharing is off';

  @override
  String get locationOffShiftBody =>
      'Your position is shared with the office only while you are clocked in to a shift.';

  @override
  String get locationStarting => 'Starting location sharing…';

  @override
  String get locationProblem => 'Location sharing has a problem';

  @override
  String get locationNotShared =>
      'Your position is not being shared with the office.';

  @override
  String get locationServicesOff => 'Location services are switched off';

  @override
  String get locationPermissionDenied => 'Location permission not granted';

  @override
  String get locationPermissionBlocked => 'Location permission is blocked';

  @override
  String get locationAllow => 'Allow location';

  @override
  String get locationOpenSettings => 'Open location settings';

  @override
  String get locationNoFix => 'No GPS fix yet.';

  @override
  String get locationReadFailed => 'Could not read the device location.';

  @override
  String locationQueued(String reason) {
    return 'Queued — $reason';
  }

  @override
  String get locationServiceNotificationTitle => 'Sharing your location';

  @override
  String get locationServiceNotificationBody =>
      'The office can see which site you are on. Sign out to stop.';

  @override
  String get locationServiceChannelName => 'Location sharing';

  @override
  String locationPending(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count readings waiting to be sent',
      one: '$count reading waiting to be sent',
      zero: 'Everything sent',
    );
    return '$_temp0';
  }

  @override
  String locationLastSent(String when) {
    return 'Last sent $when.';
  }

  @override
  String get locationOpenAppSettings => 'Open app settings';

  @override
  String get roleSuperAdmin => 'Super Admin';

  @override
  String get roleAdmin => 'Admin';

  @override
  String get roleProjectManager => 'Project Manager';

  @override
  String get roleForeman => 'Foreman';

  @override
  String get roleWorker => 'Worker';

  @override
  String get relativeNever => 'never';

  @override
  String get relativeJustNow => 'just now';

  @override
  String relativeMinutes(int count) {
    return '$count min ago';
  }

  @override
  String relativeHours(int count) {
    return '$count h ago';
  }

  @override
  String relativeDays(int count) {
    return '$count d ago';
  }

  @override
  String get employeeStatusActive => 'Active';

  @override
  String get employeeStatusOnLeave => 'On leave';

  @override
  String get employeeStatusSuspended => 'Suspended';

  @override
  String get employeeStatusTerminated => 'Terminated';

  @override
  String get projectStatusPlanned => 'Planned';

  @override
  String get projectStatusActive => 'Active';

  @override
  String get projectStatusOnHold => 'On hold';

  @override
  String get projectStatusCompleted => 'Completed';

  @override
  String get projectStatusCancelled => 'Cancelled';

  @override
  String get vehicleStatusAvailable => 'Available';

  @override
  String get vehicleStatusAssigned => 'Assigned';

  @override
  String get vehicleStatusInService => 'In service';

  @override
  String get vehicleStatusOutOfService => 'Out of service';

  @override
  String get vehicleStatusRentedOut => 'Loaned out';

  @override
  String get toolStatusAvailable => 'Available';

  @override
  String get toolStatusAssigned => 'Assigned';

  @override
  String get toolStatusUnderRepair => 'Under repair';

  @override
  String get toolStatusLost => 'Lost';

  @override
  String get toolStatusRetired => 'Retired';

  @override
  String get toolStatusRentedOut => 'Loaned out';

  @override
  String get fuelPetrol => 'Petrol';

  @override
  String get fuelDiesel => 'Diesel';

  @override
  String get fuelElectric => 'Electric';

  @override
  String get fuelHybrid => 'Hybrid';

  @override
  String get fuelLpg => 'LPG';

  @override
  String get notificationTypeEmployeeAssigned => 'Employee assigned';

  @override
  String get notificationTypeProjectAssigned => 'Project assigned';

  @override
  String get notificationTypeToolAssigned => 'Tool assigned';

  @override
  String get notificationTypeVehicleAssigned => 'Vehicle assigned';

  @override
  String get notificationTypeAnnouncement => 'Announcement';

  @override
  String get settingsLanguage => 'Language';

  @override
  String get settingsLanguageSerbian => 'Srpski';

  @override
  String get settingsLanguageEnglish => 'English';

  @override
  String get navTimeEntries => 'Work time';

  @override
  String get shiftTitle => 'My work time';

  @override
  String get shiftRunning => 'You are clocked in';

  @override
  String get shiftOff => 'You are not clocked in';

  @override
  String get shiftUnknown => 'Shift status unknown';

  @override
  String get shiftUnknownHint =>
      'No answer from the server. Whatever you record is sent when there is signal.';

  @override
  String get shiftClockOutAnyway => 'Clock out';

  @override
  String shiftSince(String time) {
    return 'Since $time';
  }

  @override
  String shiftElapsed(int hours, int minutes) {
    return '$hours h $minutes min';
  }

  @override
  String get shiftClockIn => 'Clock in';

  @override
  String get shiftSwipeIn => 'Slide to clock in';

  @override
  String get shiftSwipeOut => 'Slide to clock out';

  @override
  String get shiftClockOut => 'Clock out';

  @override
  String get shiftWorking => 'Finding your location…';

  @override
  String get shiftClockOutTitle => 'End the shift';

  @override
  String get shiftBreakLabel => 'Unpaid break (minutes)';

  @override
  String get shiftBreakHint => 'Leave at 0 if you did not take one.';

  @override
  String get shiftProject => 'Site';

  @override
  String get shiftNoProject => 'No site';

  @override
  String get shiftWorkType => 'Type of work';

  @override
  String get shiftConfirm => 'Confirm';

  @override
  String get shiftHistory => 'Recent entries';

  @override
  String get shiftHistoryEmpty => 'No hours recorded yet.';

  @override
  String get shiftWorked => 'Worked';

  @override
  String get shiftBreak => 'Break';

  @override
  String shiftBreakMinutes(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count minutes',
      few: '$count minutes',
      one: '$count minute',
      zero: 'No break',
    );
    return '$_temp0';
  }

  @override
  String shiftSentBack(String reason) {
    return 'Sent back: $reason';
  }

  @override
  String get shiftNotAnEmployee =>
      'This account is not linked to an employee, so it cannot record work time.';

  @override
  String get shiftAutoClosed => 'Auto-closed';

  @override
  String get shiftLocationMismatch => 'Clocked in away from the site';

  @override
  String get shiftTimeMismatch => 'Clocked in outside the expected shift time';

  @override
  String get timeEntryStatusInProgress => 'Running';

  @override
  String get timeEntryStatusSubmitted => 'Awaiting review';

  @override
  String get timeEntryStatusApproved => 'Approved';

  @override
  String get timeEntryStatusRejected => 'Sent back';

  @override
  String get workTypeRegular => 'Regular';

  @override
  String get workTypeOvertime => 'Overtime';

  @override
  String get workTypeWeekend => 'Weekend';

  @override
  String get workTypePublicHoliday => 'Public holiday';

  @override
  String get workTypeTravel => 'Travel';

  @override
  String get attachmentsTitle => 'Documents';

  @override
  String get attachmentsEmpty => 'No documents on this record.';

  @override
  String get attachmentsExpired => 'Expired';

  @override
  String attachmentsExpiresOn(String date) {
    return 'Valid until $date';
  }

  @override
  String get attachmentsOpenFailed => 'The file could not be opened.';

  @override
  String get attachmentsAddPhoto => 'Add a photo';

  @override
  String get attachmentsTakePhoto => 'Take a photo';

  @override
  String get attachmentsFromGallery => 'Choose from gallery';

  @override
  String get attachmentsPhotoNote => 'Note (optional)';

  @override
  String get attachmentsUploading => 'Uploading…';

  @override
  String get attachmentsUploaded => 'Photo added.';

  @override
  String attachmentsTooLarge(int limit) {
    return 'The photo is larger than the $limit MB limit.';
  }

  @override
  String get attachmentsNotAnImage =>
      'Only a document or image can be attached.';

  @override
  String get attachmentsAddDocument => 'Add a document';

  @override
  String get attachmentsPickFile => 'Choose a file';

  @override
  String get attachmentsChangeFile => 'Choose a different file';

  @override
  String get attachmentsCategory => 'Category';

  @override
  String get attachmentsDescription => 'Description (optional)';

  @override
  String get attachmentsExpiryDate => 'Expiry date (optional)';

  @override
  String get attachmentsRetainUntil => 'Retain until (optional)';

  @override
  String get attachmentsSaved => 'Document added.';

  @override
  String get attachmentsDeleteTitle => 'Delete this document?';

  @override
  String attachmentsDeleteBody(String name) {
    return '$name will be removed. This cannot be undone.';
  }

  @override
  String attachmentsRetainedCannotDelete(String date) {
    return 'Kept until $date — cannot be deleted yet.';
  }

  @override
  String get attachmentsOpen => 'Open';

  @override
  String get attachmentsOpeningExternally => 'Opening in another app…';

  @override
  String get attachmentsOpenExternalFailed =>
      'No app on this phone can open this file type.';

  @override
  String get attachmentCategoryContract => 'Contract';

  @override
  String get attachmentCategoryCertificate => 'Certificate';

  @override
  String get attachmentCategoryMedicalCheck => 'Medical check';

  @override
  String get attachmentCategoryLicence => 'Licence';

  @override
  String get attachmentCategoryInsurance => 'Insurance';

  @override
  String get attachmentCategorySiteDocument => 'Site document';

  @override
  String get attachmentCategoryPhoto => 'Photo';

  @override
  String get attachmentCategoryIdentity => 'ID or passport';

  @override
  String get attachmentCategoryVisa => 'Visa or permit';

  @override
  String get attachmentCategoryDiploma => 'Diploma';

  @override
  String get attachmentCategoryOther => 'Other';

  @override
  String get navWorkItems => 'My work';

  @override
  String get workItemsEmpty => 'Nothing on your list.';

  @override
  String get shiftPickSiteTitle => 'Which site are you on?';

  @override
  String get shiftPickSiteHint =>
      'You are posted to more than one site today. Choose where you are working.';

  @override
  String get workItemsSearchHint => 'Title, description…';

  @override
  String get notificationBulletinPostedTitle =>
      'New notice on the bulletin board';

  @override
  String get workItemsIncludeFinished => 'Include finished';

  @override
  String workItemsDue(String date) {
    return 'Due $date';
  }

  @override
  String get workItemsOverdue => 'Overdue';

  @override
  String get workItemsConfirmMoveTitle => 'Change the status?';

  @override
  String workItemsConfirmMove(String title, String status) {
    return 'Mark \"$title\" as $status?';
  }

  @override
  String get workItemsNoDueDate => 'No deadline';

  @override
  String get workItemsNoProject => 'No site';

  @override
  String get workItemsReportDefect => 'Report a defect';

  @override
  String get workItemsDefectTitle => 'What is wrong';

  @override
  String get workItemsDefectDescription => 'Details (optional)';

  @override
  String get workItemsDefectSend => 'Report';

  @override
  String get workItemsDefectSent => 'Defect reported.';

  @override
  String get workItemsDefectNeedsTitle =>
      'Describe the problem in a few words.';

  @override
  String workItemsPhotoCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count photos',
      one: '$count photo',
      zero: 'No photos',
    );
    return '$_temp0';
  }

  @override
  String get workItemKindTask => 'Task';

  @override
  String get workItemKindDefect => 'Defect';

  @override
  String get workItemStatusOpen => 'Open';

  @override
  String get workItemStatusInProgress => 'In progress';

  @override
  String get workItemStatusResolved => 'Done, to check';

  @override
  String get workItemStatusClosed => 'Closed';

  @override
  String get workItemStatusCancelled => 'Cancelled';

  @override
  String get workItemPriorityLow => 'Low';

  @override
  String get workItemPriorityNormal => 'Normal';

  @override
  String get workItemPriorityHigh => 'High';

  @override
  String get workItemPriorityUrgent => 'Urgent';

  @override
  String get navSchedule => 'My schedule';

  @override
  String get navAbsences => 'Time off';

  @override
  String get projectOpenInMaps => 'Open in maps';

  @override
  String get projectOpenInMapsFailed => 'No maps application could be opened.';

  @override
  String get navArticleOrders => 'Orders';

  @override
  String get navRefunds => 'Refunds';

  @override
  String get refundsNew => 'Ask to be paid back';

  @override
  String get refundsEmpty => 'Nothing here.';

  @override
  String get refundAmount => 'Amount';

  @override
  String get refundCurrency => 'Currency';

  @override
  String get refundExpenseDate => 'Day it was spent';

  @override
  String get refundReason => 'Why should the firm pay it back?';

  @override
  String get refundReasonHint => 'Required. Say what it was for.';

  @override
  String get refundAttachReceipt => 'Photograph the receipt';

  @override
  String get refundSend => 'Send request';

  @override
  String get refundSent => 'Request sent.';

  @override
  String get refundStatusRequested => 'Waiting';

  @override
  String get refundStatusApproved => 'Approved';

  @override
  String get refundStatusRejected => 'Declined';

  @override
  String get refundStatusCancelled => 'Withdrawn';

  @override
  String get refundApprove => 'Approve';

  @override
  String get refundDecline => 'Decline';

  @override
  String get refundWithdraw => 'Withdraw';

  @override
  String get refundDeclineTitle => 'Decline the request';

  @override
  String get refundDeclineReason => 'Reason';

  @override
  String refundPaidWith(String month) {
    return 'paid with the payroll of $month';
  }

  @override
  String get notificationTypeRefundRequested => 'Request to be paid back';

  @override
  String get notificationTypeRefundDecided => 'Refund decision';

  @override
  String get articleOrdersNew => 'Ask for articles';

  @override
  String get articleOrdersEmpty => 'Nothing here.';

  @override
  String get articleOrdersOpenOnly => 'Open only';

  @override
  String get articleOrdersAll => 'All';

  @override
  String get articleOrdersItemName => 'Article';

  @override
  String get articleOrdersQuantity => 'Quantity';

  @override
  String get articleOrdersUnit => 'Unit';

  @override
  String get articleOrdersItemNote => 'Size, model, other';

  @override
  String get articleOrdersAddItem => 'Add another article';

  @override
  String get articleOrdersRemoveItem => 'Remove';

  @override
  String get articleOrdersNote => 'Note';

  @override
  String get articleOrdersUrgent => 'Urgent';

  @override
  String get articleOrdersSend => 'Send request';

  @override
  String get articleOrdersSent => 'Request sent.';

  @override
  String get articleOrderStatusRequested => 'Requested';

  @override
  String get articleOrderStatusOrdered => 'Ordered';

  @override
  String get articleOrderStatusInDelivery => 'In delivery';

  @override
  String get articleOrderStatusDelivered => 'Delivered';

  @override
  String get articleOrderStatusRejected => 'Declined';

  @override
  String get articleOrderStatusCancelled => 'Withdrawn';

  @override
  String get articleOrdersActionOrder => 'Mark as ordered';

  @override
  String get articleOrdersActionShip => 'Mark as in delivery';

  @override
  String get articleOrdersActionReceived => 'I received it';

  @override
  String get articleOrdersActionDelivered => 'Mark as delivered';

  @override
  String get articleOrdersActionDecline => 'Decline';

  @override
  String get articleOrdersActionWithdraw => 'Withdraw';

  @override
  String get articleOrdersDeclineTitle => 'Decline the request';

  @override
  String get articleOrdersDeclineReason => 'Reason';

  @override
  String get notificationTypeArticleOrderRequested => 'Request for articles';

  @override
  String get notificationTypeArticleOrderStatusChanged =>
      'Request for articles changed';

  @override
  String get navWeeklyReports => 'Weekly reports';

  @override
  String get navMyHousing => 'My housing';

  @override
  String get requestsSection => 'Requests from the office';

  @override
  String get requestTitle => 'Request';

  @override
  String get requestStatusOpen => 'Waiting for you';

  @override
  String get requestStatusOverdue => 'Overdue';

  @override
  String get requestStatusSubmitted => 'Sent, waiting to be checked';

  @override
  String get requestStatusAccepted => 'Accepted';

  @override
  String get requestStatusReturned => 'Sent back, please send again';

  @override
  String get requestStatusCancelled => 'Withdrawn';

  @override
  String requestDue(String date) {
    return 'Due $date';
  }

  @override
  String get requestReturnedBecause => 'Why it was sent back';

  @override
  String get requestSentFiles => 'What you sent';

  @override
  String get requestSendHint => 'Send the document';

  @override
  String get requestSendNew => 'Send a new document';

  @override
  String get requestTakePhoto => 'Take a photo';

  @override
  String get requestFromGallery => 'From gallery';

  @override
  String get requestChooseFile => 'Choose a file';

  @override
  String get requestRemoveFile => 'Remove';

  @override
  String get requestSend => 'Send';

  @override
  String get requestSent => 'Sent. The office will check it.';

  @override
  String requestTooManyFiles(int count) {
    return 'At most $count files for one document.';
  }

  @override
  String get requestHistory => 'History';

  @override
  String get requestByYou => 'you';

  @override
  String get requestByOffice => 'the office';

  @override
  String get requestEventCreated => 'Requested';

  @override
  String get requestEventSubmitted => 'Sent';

  @override
  String get requestEventAccepted => 'Accepted';

  @override
  String get requestEventReturned => 'Sent back';

  @override
  String get requestEventCancelled => 'Withdrawn';

  @override
  String get scanLicenceMissing =>
      'Checked out. There is no driving licence on your record: please send it to the office.';

  @override
  String get scanLicenceExpired =>
      'Checked out. Your driving licence on record has expired: please send a new one to the office.';

  @override
  String get navMyDocuments => 'My documents';

  @override
  String get myDocumentsTitle => 'My documents';

  @override
  String get myDocumentsEmpty => 'Nothing has been shared with you yet.';

  @override
  String get myDocumentsPersonal => 'My documents';

  @override
  String get myDocumentsMyVehicle => 'The vehicle assigned to you';

  @override
  String get myDocumentsRegistration => 'Registration valid until';

  @override
  String get myDocumentsInspection => 'Technical inspection until';

  @override
  String get myDocumentsInsurance => 'Insurance until';

  @override
  String get myDocumentsTolls => 'Vignettes and tolls';

  @override
  String get myDocumentsVehicleDocuments => 'Vehicle documents';

  @override
  String get myDocumentsTollVignette => 'Vignette';

  @override
  String get myDocumentsTollTunnel => 'Tunnel';

  @override
  String get myDocumentsTollPassage => 'Road passage';

  @override
  String get myDocumentsTollPaid => 'Paid';

  @override
  String get myDocumentsTollUnpaid => 'Not paid';

  @override
  String myDocumentsExpiredOn(String date) {
    return 'expired $date';
  }

  @override
  String myDocumentsValidUntil(String date) {
    return 'valid until $date';
  }

  @override
  String get myHousingTitle => 'My housing';

  @override
  String get myHousingEmpty => 'You have no housing assigned.';

  @override
  String myHousingFloor(String floor) {
    return 'Floor $floor';
  }

  @override
  String myHousingRooms(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count rooms',
      one: '1 room',
    );
    return '$_temp0';
  }

  @override
  String myHousingStarts(String date) {
    return 'Moving in $date';
  }

  @override
  String myHousingSince(String date) {
    return 'Living here since $date';
  }

  @override
  String myHousingUntil(String date) {
    return 'Until $date';
  }

  @override
  String get myHousingNotes => 'Keys and house rules';

  @override
  String get myHousingLandlord => 'Landlord';

  @override
  String get myHousingRoommates => 'Living with you';

  @override
  String get navBulletin => 'Bulletin board';

  @override
  String get bulletinTitle => 'Bulletin board';

  @override
  String get bulletinEmpty => 'Nothing posted right now.';

  @override
  String bulletinPostedBy(String name) {
    return 'Posted by $name';
  }

  @override
  String get scheduleTitle => 'My schedule';

  @override
  String get scheduleEmpty => 'Nothing scheduled for the next two weeks.';

  @override
  String get scheduleToday => 'Today';

  @override
  String get scheduleTomorrow => 'Tomorrow';

  @override
  String get scheduleContinues => 'Continues';

  @override
  String get scheduleUpcoming => 'Next two weeks';

  @override
  String scheduleDateRange(String from, String to) {
    return '$from – $to';
  }

  @override
  String get scheduleAway => 'Away';

  @override
  String get scheduleOnSite => 'Posted';

  @override
  String get scheduleAcknowledge => 'Confirm';

  @override
  String get scheduleAcknowledged => 'Confirmed';

  @override
  String get scheduleAcknowledgeHint =>
      'Tap Confirm to tell the office you have seen this.';

  @override
  String get scheduleAcknowledgeFailed =>
      'Could not confirm. Check the connection and try again.';

  @override
  String get absencesTitle => 'Time off';

  @override
  String get absencesEmpty => 'You have not asked for any time off.';

  @override
  String get absencesPendingOnly => 'Waiting for an answer';

  @override
  String get absencesRequest => 'Ask for time off';

  @override
  String get absencesType => 'Kind';

  @override
  String get absencesStartDate => 'From';

  @override
  String get absencesEndDate => 'To';

  @override
  String get absencesReason => 'Reason (optional)';

  @override
  String get absencesSend => 'Send request';

  @override
  String get absencesSent => 'Request sent.';

  @override
  String get absencesPickDates =>
      'Pick the first and last day you will be away.';

  @override
  String get absencesEndsBeforeStart =>
      'The last day cannot be before the first.';

  @override
  String absencesDayCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count days',
      few: '$count days',
      one: '$count day',
    );
    return '$_temp0';
  }

  @override
  String get absencesWithdraw => 'Withdraw';

  @override
  String get absencesWithdrawTitle => 'Withdraw this request?';

  @override
  String get absencesWithdrawBody =>
      'Your supervisor will no longer see you asking for these days.';

  @override
  String get absencesWithdrawn => 'Request withdrawn.';

  @override
  String get absencesGrantedLocked =>
      'Granted time off has to be cancelled by your supervisor.';

  @override
  String absencesAnsweredBy(String name) {
    return 'Answered by $name';
  }

  @override
  String get absenceTypeAnnualLeave => 'Annual leave';

  @override
  String get absenceTypeSickLeave => 'Sick leave';

  @override
  String get absenceTypeUnpaidLeave => 'Unpaid leave';

  @override
  String get absenceTypePaidSpecialLeave => 'Paid special leave';

  @override
  String get absenceTypeTraining => 'Training';

  @override
  String get absenceTypeOther => 'Other';

  @override
  String get absenceStatusRequested => 'Waiting';

  @override
  String get absenceStatusApproved => 'Granted';

  @override
  String get absenceStatusRejected => 'Refused';

  @override
  String get absenceStatusCancelled => 'Withdrawn';

  @override
  String get weeklyReportsTitle => 'Weekly site reports';

  @override
  String get weeklyReportsDescription =>
      'Send the week\'s signed hours, Aufmaß, or other proof of work for a site you are posted to.';

  @override
  String get weeklyReportsSubmit => 'Submit report';

  @override
  String get weeklyReportsProject => 'Site';

  @override
  String get weeklyReportsProjectsFailed => 'Could not load your sites.';

  @override
  String get weeklyReportsIsoYear => 'Year';

  @override
  String get weeklyReportsIsoWeek => 'Week';

  @override
  String get weeklyReportsType => 'Kind';

  @override
  String get weeklyReportsHours => 'Hours';

  @override
  String get weeklyReportsNote => 'Note (optional)';

  @override
  String get weeklyReportsAttachFile => 'Attach file';

  @override
  String get weeklyReportsFileTooLarge =>
      'That file is larger than the 20 MB limit.';

  @override
  String get weeklyReportsSend => 'Send';

  @override
  String get notifyEmployeeAction => 'Notify';

  @override
  String get notifyEmployeeTitle => 'Send a message';

  @override
  String get notifyEmployeeSubject => 'Subject';

  @override
  String get notifyEmployeeMessage => 'Message';

  @override
  String get notifyEmployeeRequireAck => 'Require confirmation';

  @override
  String get notifyEmployeeRequireAckHint =>
      'They cannot use anything else in the app until they confirm they saw this.';

  @override
  String get notifyEmployeeSend => 'Send';

  @override
  String get notifyEmployeeSent => 'Message sent.';

  @override
  String get teamTodayAction => 'Team today';

  @override
  String get teamTodayTitle => 'Team today';

  @override
  String get teamTodayEmpty => 'Nobody has clocked in today yet.';

  @override
  String teamTodayStillWorking(String time) {
    return 'Since $time — still working';
  }

  @override
  String get weeklyReportsSent => 'Report sent.';

  @override
  String get weeklyReportTypeSignedHours => 'Signed hours';

  @override
  String get weeklyReportTypeAufmass => 'Aufmaß';

  @override
  String get weeklyReportTypeOther => 'Other';

  @override
  String get weeklyReportStatusSubmitted => 'Awaiting review';

  @override
  String get weeklyReportStatusProcessed => 'Processed';

  @override
  String get weeklyReportsHistoryTitle => 'Sent so far';

  @override
  String get weeklyReportsHistoryEmpty => 'Nothing sent yet.';

  @override
  String weeklyReportsIsoWeekLabel(int isoWeek, int isoYear) {
    return 'KW$isoWeek/$isoYear';
  }

  @override
  String weeklyReportsProcessedOn(String date) {
    return 'Processed $date';
  }

  @override
  String get navVehicleExpenses => 'Vehicle costs';

  @override
  String get navToolExpenses => 'Tool costs';

  @override
  String get vehicleExpensesTitle => 'Vehicle costs';

  @override
  String get vehicleExpensesEmpty => 'No costs recorded yet.';

  @override
  String get vehicleExpensesFuelOnly => 'Fill-ups only';

  @override
  String get vehicleExpensesRecord => 'Record a cost';

  @override
  String get vehicleExpensesVehicle => 'Vehicle';

  @override
  String get vehicleExpensesKind => 'Kind';

  @override
  String get vehicleExpensesAmount => 'Amount';

  @override
  String get vehicleExpensesLitres => 'Litres';

  @override
  String get vehicleExpensesOdometer => 'Odometer (km)';

  @override
  String get vehicleExpensesSupplier => 'Where';

  @override
  String get vehicleExpensesNote => 'Note';

  @override
  String get vehicleExpensesSend => 'Record';

  @override
  String get vehicleExpensesSent => 'Cost recorded.';

  @override
  String get vehicleExpensesNeedsVehicle => 'Pick the vehicle.';

  @override
  String get vehicleExpensesNeedsAmount => 'Enter what it cost.';

  @override
  String get vehicleExpensesFuelNeedsLitres => 'Say how many litres went in.';

  @override
  String get vehicleExpensesOdometerHint =>
      'Optional, but two readings are what give you consumption.';

  @override
  String get vehicleExpensesCardNumber => 'Fuel card number (DKV)';

  @override
  String get vehicleExpensesCardNumberHint =>
      'The number printed on the card you paid with.';

  @override
  String get vehicleExpensesOdometerRequired =>
      'Enter the odometer reading (km).';

  @override
  String get vehicleExpensesReceiptAttach => 'Photograph the receipt';

  @override
  String get vehicleExpensesReceiptNeeded =>
      'A fill-up needs a photo of the receipt.';

  @override
  String get vehicleExpensesReceiptUploadFailed =>
      'The cost was saved, but the receipt photo did not upload. Press the button again to send it.';

  @override
  String get vehicleExpensesNoVehicle =>
      'No vehicle is signed out to you. Scan its QR label and take it first.';

  @override
  String vehicleExpensesPerLitre(String price) {
    return '$price per litre';
  }

  @override
  String get vehicleExpenseKindFuel => 'Fuel';

  @override
  String get vehicleExpenseKindService => 'Service';

  @override
  String get vehicleExpenseKindRepair => 'Repair';

  @override
  String get vehicleExpenseKindInsurance => 'Insurance';

  @override
  String get vehicleExpenseKindRegistration => 'Registration';

  @override
  String get vehicleExpenseKindOther => 'Other';

  @override
  String get vehicleExpenseStatusPending => 'Pending review';

  @override
  String get vehicleExpenseStatusApproved => 'Approved';

  @override
  String get vehicleExpenseStatusRejected => 'Sent back';

  @override
  String vehicleExpensesRejectedReason(String reason) {
    return 'Sent back: $reason';
  }

  @override
  String get toolExpensesTitle => 'Tool costs';

  @override
  String get toolExpensesEmpty => 'No costs recorded yet.';

  @override
  String get toolExpensesRecord => 'Record a cost';

  @override
  String get toolExpensesTool => 'Tool';

  @override
  String get toolExpensesKind => 'Kind';

  @override
  String get toolExpensesAmount => 'Amount';

  @override
  String get toolExpensesSupplier => 'Where';

  @override
  String get toolExpensesNote => 'Note';

  @override
  String get toolExpensesSend => 'Record';

  @override
  String get toolExpensesSent => 'Cost recorded.';

  @override
  String get toolExpensesNeedsTool => 'Pick the tool.';

  @override
  String get toolExpensesNeedsAmount => 'Enter what it cost.';

  @override
  String get toolExpenseKindRepair => 'Repair';

  @override
  String get toolExpenseKindMaintenance => 'Maintenance';

  @override
  String get toolExpenseKindCalibration => 'Calibration';

  @override
  String get toolExpenseKindOther => 'Other';

  @override
  String get companySettingsTitle => 'Company profile';

  @override
  String get companySettingsLogo => 'Logo';

  @override
  String get companySettingsUploadLogo => 'Upload logo';

  @override
  String get companySettingsRemoveLogo => 'Remove logo';

  @override
  String companySettingsLogoTooLarge(int limit) {
    return 'The logo is larger than the $limit MB limit.';
  }

  @override
  String get companySettingsName => 'Company name';

  @override
  String get companySettingsAddress => 'Address';

  @override
  String get companySettingsTaxId => 'Tax ID';

  @override
  String get companySettingsRegistrationNumber => 'Registration number';

  @override
  String get companySettingsVatNumber => 'VAT number';

  @override
  String get companySettingsPhone => 'Phone';

  @override
  String get companySettingsEmail => 'Email';

  @override
  String get companySettingsWeeklyReportsForwardEmail =>
      'Forward weekly reports to';

  @override
  String get companySettingsWeeklyReportsForwardEmailHint =>
      'Optional — a copy of every submitted weekly report is emailed here.';

  @override
  String get companySettingsSaved => 'Company profile saved.';

  @override
  String get ledgersTitle => 'Ledger';

  @override
  String get ledgersEmpty => 'No ledgers yet.';

  @override
  String get ledgersSearchHint => 'Name…';

  @override
  String get ledgersSectionsTitle => 'Sections';

  @override
  String get ledgersSectionEmpty => 'No rows in this section.';

  @override
  String ledgersRowCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count rows',
      one: '1 row',
    );
    return '$_temp0';
  }

  @override
  String get ledgersNetTotal => 'Net total';

  @override
  String get workItemsDefectPhoto => 'Photo';

  @override
  String get workItemsDefectPhotoAdded => 'Photo attached';

  @override
  String get workItemsDefectPhotoHint =>
      'The picture is usually the whole report.';

  @override
  String get workItemsDefectPhotoFailed =>
      'The defect was reported, but the photo could not be attached.';

  @override
  String get workItemsAddPhoto => 'Add a photo';

  @override
  String get failureOffline =>
      'No connection to the server. Check your network and try again.';

  @override
  String get failureTimeout =>
      'The server took too long to respond. Please try again.';

  @override
  String get failureCancelled => 'The request was cancelled.';

  @override
  String get failureCertificate =>
      'The server certificate could not be verified.';

  @override
  String get failureBadRequest =>
      'The request was rejected. Please check the entered data.';

  @override
  String get failureUnauthorized =>
      'Your session has expired. Please sign in again.';

  @override
  String get failureForbidden =>
      'You do not have permission to perform this action.';

  @override
  String get failureNotFound => 'The requested item could not be found.';

  @override
  String get failureConflict => 'The action conflicts with the current data.';

  @override
  String get failureServer =>
      'The server encountered an error. Please try again later.';

  @override
  String get failureClockDropped =>
      'A clock-in or clock-out was not sent because it waited too long without signal. Tell your supervisor so the correct time can be recorded.';

  @override
  String get failureUnknown => 'Something went wrong. Please try again.';

  @override
  String get crashTitle => 'This screen could not be displayed';

  @override
  String get crashBody =>
      'Something on this screen failed while it was being drawn. Go back and try again.';

  @override
  String offlineDataNoticeTime(String time) {
    return 'No connection — showing data saved at $time.';
  }

  @override
  String offlineDataNoticeDate(String date) {
    return 'No connection — showing data saved on $date.';
  }

  @override
  String get offlineDataRetry => 'Try again';

  @override
  String get toolLookUpHint => 'Enter the QR code printed on the tool\'s tag.';

  @override
  String get serverAddressTitle => 'Server address';

  @override
  String get serverAddressHint =>
      'The address of your organisation\'s server. Ask whoever set it up; on the same Wi-Fi as the server it usually looks like http://192.168.1.20:5000.';

  @override
  String get serverAddressLabel => 'Address';

  @override
  String get serverAddressInvalid =>
      'Enter a full address, starting with https:// (http:// only for a server on your local network)';

  @override
  String get commonSave => 'Save';

  @override
  String get shiftWaitingToSend =>
      'Recorded on this phone. It will be sent when there is signal.';

  @override
  String get ackBannerHeading => 'Confirmation needed';

  @override
  String get ackConfirmButton => 'I\'ve seen this';

  @override
  String get ackGatedMessage => 'Confirm the pending notification first';

  @override
  String outboxWaiting(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count reports are waiting to be sent',
      one: '$count report is waiting to be sent',
    );
    return '$_temp0';
  }

  @override
  String outboxDefectRefused(String reason) {
    return 'A defect report made with no signal was refused: $reason';
  }

  @override
  String outboxAbsenceRefused(String reason) {
    return 'A leave request made with no signal was refused: $reason';
  }

  @override
  String get workItemsNoSiteToday =>
      'You are not posted to a site today, so there is nothing to report a defect on. Ask the office to post you.';

  @override
  String homeGreetingMorning(String name) {
    return 'Good morning, $name';
  }

  @override
  String homeDateLine(String weekday, String date) {
    return '$weekday, $date';
  }

  @override
  String homeWeekday(String day) {
    String _temp0 = intl.Intl.selectLogic(day, {
      '1': 'Monday',
      '2': 'Tuesday',
      '3': 'Wednesday',
      '4': 'Thursday',
      '5': 'Friday',
      '6': 'Saturday',
      'other': 'Sunday',
    });
    return '$_temp0';
  }

  @override
  String homeGreetingDay(String name) {
    return 'Hello, $name';
  }

  @override
  String homeGreetingEvening(String name) {
    return 'Good evening, $name';
  }

  @override
  String get homeOnShift => 'On shift';

  @override
  String get homeOffShift => 'You are not on shift';

  @override
  String get homeOffShiftHint => 'Clock in when you get to the site.';

  @override
  String get homeTasksToday => 'Today on site';

  @override
  String get homeAllTasks => 'All tasks';

  @override
  String get homeNoTasks => 'Nothing is assigned to you today.';

  @override
  String homeCrewCount(int onSite, int total) {
    return '$onSite of $total';
  }

  @override
  String get homeCrewOnSite => 'on site';

  @override
  String get navTimeEntriesShort => 'Hours';

  @override
  String get homeCrewNone => 'No one is scheduled for today.';

  @override
  String homeNotClockedIn(int count) {
    return 'Not clocked in: $count';
  }

  @override
  String homeOutsideSite(int count) {
    return 'Outside the site: $count';
  }

  @override
  String get homeNeedsAttention => 'Needs attention';

  @override
  String get homeAllClear => 'Nothing needs your attention right now.';

  @override
  String get homeNoShiftYet => 'no shift recorded today';

  @override
  String homeDefectReported(String when) {
    return 'defect reported $when';
  }

  @override
  String homeSitesCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count sites',
      one: '$count site',
    );
    return '$_temp0';
  }

  @override
  String get moreTitle => 'More';

  @override
  String get shiftReminderTitle => 'Shift reminders';

  @override
  String get shiftReminderIntro =>
      'Get a reminder on this phone to clock in and out. It is set here and works without a connection.';

  @override
  String get shiftReminderStartSwitch => 'Remind me to clock in';

  @override
  String get shiftReminderEndSwitch => 'Remind me to clock out';

  @override
  String get shiftReminderEndHint =>
      'Only if I am still clocked in at that time.';

  @override
  String get shiftReminderTime => 'Time';

  @override
  String get shiftReminderDays => 'On these days';

  @override
  String get shiftReminderPermissionDenied =>
      'Notifications are turned off for this app, so the reminder cannot be turned on. Allow them in the phone settings.';

  @override
  String get shiftReminderStartTitle => 'Time to clock in';

  @override
  String get shiftReminderStartBody => 'Open the app and start your shift.';

  @override
  String get shiftReminderEndTitle => 'Did you forget to clock out?';

  @override
  String get shiftReminderEndBody =>
      'You are still clocked in. Open the app to end your shift.';

  @override
  String get shiftReminderChannel => 'Shift reminders';

  @override
  String get shiftReminderDayMon => 'Mon';

  @override
  String get shiftReminderDayTue => 'Tue';

  @override
  String get shiftReminderDayWed => 'Wed';

  @override
  String get shiftReminderDayThu => 'Thu';

  @override
  String get shiftReminderDayFri => 'Fri';

  @override
  String get shiftReminderDaySat => 'Sat';

  @override
  String get shiftReminderDaySun => 'Sun';

  @override
  String get authMfaTitle => 'Two-step verification';

  @override
  String get authMfaHint =>
      'Enter the six-digit code from your authenticator app, or one of your recovery codes.';

  @override
  String get authMfaCode => 'Code';

  @override
  String get authMfaConfirm => 'Confirm';

  @override
  String get authMfaBack => 'Back to sign in';

  @override
  String get weeklyReportsWorkers => 'Workers and hours';

  @override
  String get weeklyReportsAddWorker => 'Add a worker';

  @override
  String get weeklyReportsSearchWorker => 'Search by name';

  @override
  String get weeklyReportsNoWorkerFound => 'No one found.';

  @override
  String get weeklyReportsRemoveRow => 'Remove';

  @override
  String weeklyReportsHoursInMonth(String month) {
    return 'Hours in $month';
  }

  @override
  String weeklyReportsSplitHint(String first, String second) {
    return 'The week runs into the next month. Enter each worker\'s hours for $first and for $second.';
  }

  @override
  String weeklyReportsTotalHours(String hours) {
    return 'Total: $hours h';
  }

  @override
  String get weeklyReportsTotalOnly => 'Total hours (no workers listed)';

  @override
  String get weeklyReportsPictures => 'Pictures of the signed sheet';

  @override
  String get weeklyReportsPicturesHint =>
      'If the week is on several sheets, add all of them to the same report.';

  @override
  String get weeklyReportsTakePhoto => 'Take a photo';

  @override
  String get weeklyReportsChooseFiles => 'Choose files';

  @override
  String weeklyReportsPagesWorkers(int pages, int workers) {
    return '$pages pictures · $workers workers';
  }

  @override
  String weeklyReportsPagesOnly(int pages) {
    return 'Pictures: $pages';
  }

  @override
  String get weeklyReportsResend => 'Send again';

  @override
  String weeklyReportsCorrectionNote(String note) {
    return 'Sent back: $note';
  }

  @override
  String get weeklyReportsEnteredByOffice => 'Entered by the office';

  @override
  String get weeklyReportStatusCorrectionRequested => 'Needs correction';

  @override
  String get notificationWeeklyReportCorrectionTitle =>
      'Weekly report needs a correction';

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
  String get notificationWeeklyReportApprovedTitle => 'Weekly report approved';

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
      'Weekly report entered by the office';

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
      'Weekly report needs a correction';

  @override
  String get notificationTypeWeeklyReportApproved => 'Weekly report approved';

  @override
  String get notificationTypeWeeklyReportEnteredByOffice =>
      'Weekly report entered by the office';

  @override
  String get diaryTitle => 'Site diary';

  @override
  String get diarySite => 'Site';

  @override
  String get diaryNoSites => 'You are not posted to any active site.';

  @override
  String get diaryToday => 'Today';

  @override
  String get diaryLocked => 'Locked';

  @override
  String get diaryDraft => 'Draft';

  @override
  String get diaryMissing => 'No entry';

  @override
  String get diaryNoWork => 'No work';

  @override
  String get diaryNotStarted => 'Not written';

  @override
  String diarySummary(int workers, String hours) {
    return '$workers workers · $hours h';
  }

  @override
  String diaryPhotoCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count pictures',
      one: '$count picture',
    );
    return '$_temp0';
  }

  @override
  String get diaryNeedsText => 'still needs what was done';

  @override
  String get diaryTakePhoto => 'Take a picture';

  @override
  String get diaryFromGallery => 'From the gallery';

  @override
  String get diaryFinish => 'Fill in and lock';

  @override
  String get diaryFill => 'Fill in';

  @override
  String diaryWaiting(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count diary days are waiting to be sent. Nothing is deleted.',
      one: '$count diary day is waiting to be sent. Nothing is deleted.',
    );
    return '$_temp0';
  }

  @override
  String get diaryWhatDone => 'What was done?';

  @override
  String get diaryAsYesterday => 'As last time';

  @override
  String get diaryDetail => 'Add a detail: floor, axis…';

  @override
  String diaryNoShift(String names) {
    return 'No shift: $names';
  }

  @override
  String diaryNotScheduled(String names) {
    return 'Not on the schedule: $names';
  }

  @override
  String diaryRunning(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count shifts are still running',
      one: '$count shift is still running',
    );
    return '$_temp0';
  }

  @override
  String get diaryWeather => 'Weather';

  @override
  String get diaryStall => 'Stoppage';

  @override
  String get diaryMaterial => 'Material';

  @override
  String get diaryVisitors => 'Visitors';

  @override
  String get diaryIncident => 'Incident';

  @override
  String get diaryIncidentHelp =>
      'Do not write diagnoses or other health details.';

  @override
  String get diaryLock => 'Lock the day';

  @override
  String get diaryIsLocked => 'The day is locked';

  @override
  String get diaryLockWaiting => 'The lock is waiting for a signal.';

  @override
  String get diaryUndo => 'Undo';

  @override
  String diaryLockedBy(String name) {
    return 'Locked by $name';
  }

  @override
  String get diaryStillNeeds => 'Still needed: what was done';

  @override
  String get diarySavedPhone => 'Saved on the phone, waiting to be sent';

  @override
  String get diarySaved => 'Saved';

  @override
  String get diaryOffline =>
      'No signal: write as usual, it goes when the phone is back.';

  @override
  String get diaryConflict => 'Somebody else changed this day.';

  @override
  String diaryTheirs(String text) {
    return 'Their text: $text';
  }

  @override
  String get diaryKeepMine => 'Keep mine';

  @override
  String get diaryKeepTheirs => 'Take theirs';

  @override
  String diaryRefused(String reason) {
    return 'Not accepted: $reason';
  }

  @override
  String get diaryDiscard => 'Give up what was not sent';

  @override
  String get diaryDiscardConfirm =>
      'The text and pictures that were not sent are deleted from this phone.';

  @override
  String get diaryRemovePhoto => 'Remove this picture?';

  @override
  String get diaryWorkRebar => 'Rebar';

  @override
  String get diaryWorkMasonry => 'Masonry';

  @override
  String get diaryWorkConcrete => 'Concreting';

  @override
  String get diaryWorkFormwork => 'Formwork';

  @override
  String get diaryWorkExcavation => 'Excavation';

  @override
  String get diaryWorkPlaster => 'Plaster';

  @override
  String get diaryWeatherSunny => 'Sunny';

  @override
  String get diaryWeatherCloudy => 'Cloudy';

  @override
  String get diaryWeatherRain => 'Rain';

  @override
  String get diaryWeatherSnow => 'Snow';

  @override
  String get diaryReasonWeather => 'Weather';

  @override
  String get diaryReasonMaterial => 'Material';

  @override
  String get diaryReasonBreakdown => 'Breakdown';

  @override
  String get diaryReasonCustomer => 'Customer';

  @override
  String get diaryReasonOther => 'Other';

  @override
  String get diaryReminderSwitch => 'Remind me to write the diary';

  @override
  String get diaryReminderHint =>
      'Left out on a day whose diary you have locked.';

  @override
  String get diaryReminderTitle => 'Site diary';

  @override
  String get diaryReminderBody =>
      'Take a picture and write what was done today.';
}
