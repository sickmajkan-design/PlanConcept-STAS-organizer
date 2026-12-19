import 'dart:async';

import 'package:flutter/foundation.dart';
import 'package:flutter/widgets.dart';
import 'package:flutter_localizations/flutter_localizations.dart';
import 'package:intl/intl.dart' as intl;

import 'app_localizations_en.dart';
import 'app_localizations_sr.dart';

// ignore_for_file: type=lint

/// Callers can lookup localized strings with an instance of AppLocalizations
/// returned by `AppLocalizations.of(context)`.
///
/// Applications need to include `AppLocalizations.delegate()` in their app's
/// `localizationDelegates` list, and the locales they support in the app's
/// `supportedLocales` list. For example:
///
/// ```dart
/// import 'l10n/app_localizations.dart';
///
/// return MaterialApp(
///   localizationsDelegates: AppLocalizations.localizationsDelegates,
///   supportedLocales: AppLocalizations.supportedLocales,
///   home: MyApplicationHome(),
/// );
/// ```
///
/// ## Update pubspec.yaml
///
/// Please make sure to update your pubspec.yaml to include the following
/// packages:
///
/// ```yaml
/// dependencies:
///   # Internationalization support.
///   flutter_localizations:
///     sdk: flutter
///   intl: any # Use the pinned version from flutter_localizations
///
///   # Rest of dependencies
/// ```
///
/// ## iOS Applications
///
/// iOS applications define key application metadata, including supported
/// locales, in an Info.plist file that is built into the application bundle.
/// To configure the locales supported by your app, you’ll need to edit this
/// file.
///
/// First, open your project’s ios/Runner.xcworkspace Xcode workspace file.
/// Then, in the Project Navigator, open the Info.plist file under the Runner
/// project’s Runner folder.
///
/// Next, select the Information Property List item, select Add Item from the
/// Editor menu, then select Localizations from the pop-up menu.
///
/// Select and expand the newly-created Localizations item then, for each
/// locale your application supports, add a new item and select the locale
/// you wish to add from the pop-up menu in the Value field. This list should
/// be consistent with the languages listed in the AppLocalizations.supportedLocales
/// property.
abstract class AppLocalizations {
  AppLocalizations(String locale)
    : localeName = intl.Intl.canonicalizedLocale(locale.toString());

  final String localeName;

  static AppLocalizations of(BuildContext context) {
    return Localizations.of<AppLocalizations>(context, AppLocalizations)!;
  }

  static const LocalizationsDelegate<AppLocalizations> delegate =
      _AppLocalizationsDelegate();

  /// A list of this localizations delegate along with the default localizations
  /// delegates.
  ///
  /// Returns a list of localizations delegates containing this delegate along with
  /// GlobalMaterialLocalizations.delegate, GlobalCupertinoLocalizations.delegate,
  /// and GlobalWidgetsLocalizations.delegate.
  ///
  /// Additional delegates can be added by appending to this list in
  /// MaterialApp. This list does not have to be used at all if a custom list
  /// of delegates is preferred or required.
  static const List<LocalizationsDelegate<dynamic>> localizationsDelegates =
      <LocalizationsDelegate<dynamic>>[
        delegate,
        GlobalMaterialLocalizations.delegate,
        GlobalCupertinoLocalizations.delegate,
        GlobalWidgetsLocalizations.delegate,
      ];

  /// A list of this localizations delegate's supported locales.
  static const List<Locale> supportedLocales = <Locale>[
    Locale('en'),
    Locale('sr'),
  ];

  /// No description provided for @appName.
  ///
  /// In en, this message translates to:
  /// **'QPlan'**
  String get appName;

  /// No description provided for @noRightTitle.
  ///
  /// In en, this message translates to:
  /// **'Not allowed'**
  String get noRightTitle;

  /// No description provided for @noRightVehicleRates.
  ///
  /// In en, this message translates to:
  /// **'You may not see or enter vehicle rental prices.'**
  String get noRightVehicleRates;

  /// No description provided for @noRightVehicleRentals.
  ///
  /// In en, this message translates to:
  /// **'You may not see or enter vehicle rentals and their prices.'**
  String get noRightVehicleRentals;

  /// No description provided for @noRightToolRates.
  ///
  /// In en, this message translates to:
  /// **'You may not see or enter tool rental prices.'**
  String get noRightToolRates;

  /// No description provided for @noRightToolRentals.
  ///
  /// In en, this message translates to:
  /// **'You may not see or enter tool rentals and their prices.'**
  String get noRightToolRentals;

  /// No description provided for @noRightFinance.
  ///
  /// In en, this message translates to:
  /// **'The finance right is given by a Super Admin.'**
  String get noRightFinance;

  /// No description provided for @commonCancel.
  ///
  /// In en, this message translates to:
  /// **'Cancel'**
  String get commonCancel;

  /// No description provided for @commonDelete.
  ///
  /// In en, this message translates to:
  /// **'Delete'**
  String get commonDelete;

  /// No description provided for @commonEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit'**
  String get commonEdit;

  /// No description provided for @commonAdd.
  ///
  /// In en, this message translates to:
  /// **'Add'**
  String get commonAdd;

  /// No description provided for @commonStatus.
  ///
  /// In en, this message translates to:
  /// **'Status'**
  String get commonStatus;

  /// No description provided for @vehicleFormAddTitle.
  ///
  /// In en, this message translates to:
  /// **'Add a vehicle'**
  String get vehicleFormAddTitle;

  /// No description provided for @vehicleFormEditTitle.
  ///
  /// In en, this message translates to:
  /// **'Edit vehicle'**
  String get vehicleFormEditTitle;

  /// No description provided for @vehicleFormBrand.
  ///
  /// In en, this message translates to:
  /// **'Brand'**
  String get vehicleFormBrand;

  /// No description provided for @vehicleFormModel.
  ///
  /// In en, this message translates to:
  /// **'Model'**
  String get vehicleFormModel;

  /// No description provided for @vehicleFormAdded.
  ///
  /// In en, this message translates to:
  /// **'Vehicle added.'**
  String get vehicleFormAdded;

  /// No description provided for @vehicleFormSaved.
  ///
  /// In en, this message translates to:
  /// **'Vehicle updated.'**
  String get vehicleFormSaved;

  /// No description provided for @vehicleDeleteTitle.
  ///
  /// In en, this message translates to:
  /// **'Delete this vehicle?'**
  String get vehicleDeleteTitle;

  /// No description provided for @vehicleDeleteBody.
  ///
  /// In en, this message translates to:
  /// **'{name} will be removed. This cannot be undone.'**
  String vehicleDeleteBody(String name);

  /// No description provided for @commonRetry.
  ///
  /// In en, this message translates to:
  /// **'Try again'**
  String get commonRetry;

  /// No description provided for @commonLoadMore.
  ///
  /// In en, this message translates to:
  /// **'Load more'**
  String get commonLoadMore;

  /// No description provided for @commonTotalCount.
  ///
  /// In en, this message translates to:
  /// **'{count} total'**
  String commonTotalCount(int count);

  /// No description provided for @commonCountOfTotal.
  ///
  /// In en, this message translates to:
  /// **'{shown} of {total}'**
  String commonCountOfTotal(int shown, int total);

  /// No description provided for @commonSignIn.
  ///
  /// In en, this message translates to:
  /// **'Sign in'**
  String get commonSignIn;

  /// No description provided for @commonSignOut.
  ///
  /// In en, this message translates to:
  /// **'Sign out'**
  String get commonSignOut;

  /// No description provided for @accountDeleteTitle.
  ///
  /// In en, this message translates to:
  /// **'Request account deletion'**
  String get accountDeleteTitle;

  /// No description provided for @accountDeleteQuestion.
  ///
  /// In en, this message translates to:
  /// **'Request account deletion?'**
  String get accountDeleteQuestion;

  /// No description provided for @accountDeleteBody.
  ///
  /// In en, this message translates to:
  /// **'The office will receive your request and erase your personal data (contact details, location, absence reasons). Hours and pay records are kept for as long as the law requires. The account is not deleted right away.'**
  String get accountDeleteBody;

  /// No description provided for @accountDeleteSend.
  ///
  /// In en, this message translates to:
  /// **'Send request'**
  String get accountDeleteSend;

  /// No description provided for @accountDeleteSent.
  ///
  /// In en, this message translates to:
  /// **'Your request was sent to the office.'**
  String get accountDeleteSent;

  /// No description provided for @commonSignOutQuestion.
  ///
  /// In en, this message translates to:
  /// **'Sign out?'**
  String get commonSignOutQuestion;

  /// No description provided for @commonSignOutBody.
  ///
  /// In en, this message translates to:
  /// **'You will need to sign in again to use the app.'**
  String get commonSignOutBody;

  /// No description provided for @commonNotSet.
  ///
  /// In en, this message translates to:
  /// **'—'**
  String get commonNotSet;

  /// No description provided for @commonDetails.
  ///
  /// In en, this message translates to:
  /// **'Details'**
  String get commonDetails;

  /// No description provided for @commonAssignment.
  ///
  /// In en, this message translates to:
  /// **'Assignment'**
  String get commonAssignment;

  /// No description provided for @commonContact.
  ///
  /// In en, this message translates to:
  /// **'Contact'**
  String get commonContact;

  /// No description provided for @commonEmployment.
  ///
  /// In en, this message translates to:
  /// **'Employment'**
  String get commonEmployment;

  /// No description provided for @commonAccount.
  ///
  /// In en, this message translates to:
  /// **'Account'**
  String get commonAccount;

  /// No description provided for @commonResources.
  ///
  /// In en, this message translates to:
  /// **'Resources'**
  String get commonResources;

  /// No description provided for @commonCompany.
  ///
  /// In en, this message translates to:
  /// **'Company'**
  String get commonCompany;

  /// No description provided for @commonEmployee.
  ///
  /// In en, this message translates to:
  /// **'Employee'**
  String get commonEmployee;

  /// No description provided for @commonMaterial.
  ///
  /// In en, this message translates to:
  /// **'Material'**
  String get commonMaterial;

  /// No description provided for @commonTool.
  ///
  /// In en, this message translates to:
  /// **'Tool'**
  String get commonTool;

  /// No description provided for @commonVehicle.
  ///
  /// In en, this message translates to:
  /// **'Vehicle'**
  String get commonVehicle;

  /// No description provided for @commonProject.
  ///
  /// In en, this message translates to:
  /// **'Project'**
  String get commonProject;

  /// No description provided for @commonAlerts.
  ///
  /// In en, this message translates to:
  /// **'Alerts'**
  String get commonAlerts;

  /// No description provided for @authSignInSubtitle.
  ///
  /// In en, this message translates to:
  /// **'Sign in to your work account'**
  String get authSignInSubtitle;

  /// No description provided for @authEmail.
  ///
  /// In en, this message translates to:
  /// **'Email'**
  String get authEmail;

  /// No description provided for @authPassword.
  ///
  /// In en, this message translates to:
  /// **'Password'**
  String get authPassword;

  /// No description provided for @authCurrentPassword.
  ///
  /// In en, this message translates to:
  /// **'Current password'**
  String get authCurrentPassword;

  /// No description provided for @authNewPassword.
  ///
  /// In en, this message translates to:
  /// **'New password'**
  String get authNewPassword;

  /// No description provided for @authConfirmPassword.
  ///
  /// In en, this message translates to:
  /// **'Confirm new password'**
  String get authConfirmPassword;

  /// No description provided for @authShowPassword.
  ///
  /// In en, this message translates to:
  /// **'Show password'**
  String get authShowPassword;

  /// No description provided for @authHidePassword.
  ///
  /// In en, this message translates to:
  /// **'Hide password'**
  String get authHidePassword;

  /// No description provided for @authForgotPassword.
  ///
  /// In en, this message translates to:
  /// **'Forgot password?'**
  String get authForgotPassword;

  /// No description provided for @authResetPassword.
  ///
  /// In en, this message translates to:
  /// **'Reset password'**
  String get authResetPassword;

  /// No description provided for @authResetIntro.
  ///
  /// In en, this message translates to:
  /// **'Enter the email address of your work account. If an account exists, we will send a link to choose a new password.'**
  String get authResetIntro;

  /// No description provided for @authResetSent.
  ///
  /// In en, this message translates to:
  /// **'If that address belongs to an account, a reset link is on its way.'**
  String get authResetSent;

  /// No description provided for @authSendResetLink.
  ///
  /// In en, this message translates to:
  /// **'Send reset link'**
  String get authSendResetLink;

  /// No description provided for @authSendAgain.
  ///
  /// In en, this message translates to:
  /// **'Send again'**
  String get authSendAgain;

  /// No description provided for @authChangePassword.
  ///
  /// In en, this message translates to:
  /// **'Change password'**
  String get authChangePassword;

  /// No description provided for @authPasswordChanged.
  ///
  /// In en, this message translates to:
  /// **'Password changed'**
  String get authPasswordChanged;

  /// No description provided for @authPasswordChangedBody.
  ///
  /// In en, this message translates to:
  /// **'Your password has been updated. For security, all your signed-in devices have been signed out.'**
  String get authPasswordChangedBody;

  /// No description provided for @authSignInAgain.
  ///
  /// In en, this message translates to:
  /// **'Sign in again'**
  String get authSignInAgain;

  /// No description provided for @authSessionExpired.
  ///
  /// In en, this message translates to:
  /// **'Your session has expired. Please sign in again.'**
  String get authSessionExpired;

  /// No description provided for @validationEmailRequired.
  ///
  /// In en, this message translates to:
  /// **'Email is required.'**
  String get validationEmailRequired;

  /// No description provided for @validationEmailInvalid.
  ///
  /// In en, this message translates to:
  /// **'Enter a valid email address.'**
  String get validationEmailInvalid;

  /// No description provided for @validationPasswordRequired.
  ///
  /// In en, this message translates to:
  /// **'Password is required.'**
  String get validationPasswordRequired;

  /// No description provided for @validationPasswordMinLength.
  ///
  /// In en, this message translates to:
  /// **'Password must be at least 8 characters long.'**
  String get validationPasswordMinLength;

  /// No description provided for @validationFieldRequired.
  ///
  /// In en, this message translates to:
  /// **'{field} is required.'**
  String validationFieldRequired(String field);

  /// No description provided for @validationPasswordUpper.
  ///
  /// In en, this message translates to:
  /// **'Password must contain an upper-case letter.'**
  String get validationPasswordUpper;

  /// No description provided for @validationPasswordLower.
  ///
  /// In en, this message translates to:
  /// **'Password must contain a lower-case letter.'**
  String get validationPasswordLower;

  /// No description provided for @validationPasswordDigit.
  ///
  /// In en, this message translates to:
  /// **'Password must contain a digit.'**
  String get validationPasswordDigit;

  /// No description provided for @validationPasswordsDiffer.
  ///
  /// In en, this message translates to:
  /// **'The passwords do not match.'**
  String get validationPasswordsDiffer;

  /// No description provided for @validationConfirmPassword.
  ///
  /// In en, this message translates to:
  /// **'Confirm the new password.'**
  String get validationConfirmPassword;

  /// No description provided for @errorNoConnection.
  ///
  /// In en, this message translates to:
  /// **'No connection to the server. Check your network and try again.'**
  String get errorNoConnection;

  /// No description provided for @errorTimeout.
  ///
  /// In en, this message translates to:
  /// **'The server took too long to respond. Please try again.'**
  String get errorTimeout;

  /// No description provided for @errorCancelled.
  ///
  /// In en, this message translates to:
  /// **'The request was cancelled.'**
  String get errorCancelled;

  /// No description provided for @errorCertificate.
  ///
  /// In en, this message translates to:
  /// **'The server certificate could not be verified.'**
  String get errorCertificate;

  /// No description provided for @errorServer.
  ///
  /// In en, this message translates to:
  /// **'The server encountered an error. Please try again later.'**
  String get errorServer;

  /// No description provided for @errorNotFound.
  ///
  /// In en, this message translates to:
  /// **'The requested item could not be found.'**
  String get errorNotFound;

  /// No description provided for @errorForbidden.
  ///
  /// In en, this message translates to:
  /// **'You do not have permission to perform this action.'**
  String get errorForbidden;

  /// No description provided for @errorBadRequest.
  ///
  /// In en, this message translates to:
  /// **'The request was rejected. Please check the entered data.'**
  String get errorBadRequest;

  /// No description provided for @errorConflict.
  ///
  /// In en, this message translates to:
  /// **'The action conflicts with the current data.'**
  String get errorConflict;

  /// No description provided for @errorUnknown.
  ///
  /// In en, this message translates to:
  /// **'Something went wrong. Please try again.'**
  String get errorUnknown;

  /// No description provided for @navHome.
  ///
  /// In en, this message translates to:
  /// **'Home'**
  String get navHome;

  /// No description provided for @navEmployees.
  ///
  /// In en, this message translates to:
  /// **'Employees'**
  String get navEmployees;

  /// No description provided for @navProjects.
  ///
  /// In en, this message translates to:
  /// **'Projects'**
  String get navProjects;

  /// No description provided for @navVehicles.
  ///
  /// In en, this message translates to:
  /// **'Vehicles'**
  String get navVehicles;

  /// No description provided for @navTools.
  ///
  /// In en, this message translates to:
  /// **'Tools'**
  String get navTools;

  /// No description provided for @navMaterials.
  ///
  /// In en, this message translates to:
  /// **'Materials'**
  String get navMaterials;

  /// No description provided for @navNotifications.
  ///
  /// In en, this message translates to:
  /// **'Notifications'**
  String get navNotifications;

  /// No description provided for @employeesSearchHint.
  ///
  /// In en, this message translates to:
  /// **'Name, number, position…'**
  String get employeesSearchHint;

  /// No description provided for @employeesEmpty.
  ///
  /// In en, this message translates to:
  /// **'No employees match your search.'**
  String get employeesEmpty;

  /// No description provided for @employeeNumber.
  ///
  /// In en, this message translates to:
  /// **'Employee number'**
  String get employeeNumber;

  /// No description provided for @employeePosition.
  ///
  /// In en, this message translates to:
  /// **'Position'**
  String get employeePosition;

  /// No description provided for @employeePhone.
  ///
  /// In en, this message translates to:
  /// **'Phone'**
  String get employeePhone;

  /// No description provided for @employeeEmail.
  ///
  /// In en, this message translates to:
  /// **'Email'**
  String get employeeEmail;

  /// No description provided for @employeeAddress.
  ///
  /// In en, this message translates to:
  /// **'Address'**
  String get employeeAddress;

  /// No description provided for @employeeDateOfBirth.
  ///
  /// In en, this message translates to:
  /// **'Date of birth'**
  String get employeeDateOfBirth;

  /// No description provided for @employeeEmployedSince.
  ///
  /// In en, this message translates to:
  /// **'Employed since'**
  String get employeeEmployedSince;

  /// No description provided for @employeeAppAccount.
  ///
  /// In en, this message translates to:
  /// **'App account'**
  String get employeeAppAccount;

  /// No description provided for @employeeNoProjects.
  ///
  /// In en, this message translates to:
  /// **'Not assigned to any project'**
  String get employeeNoProjects;

  /// No description provided for @projectsSearchHint.
  ///
  /// In en, this message translates to:
  /// **'Name, client, address…'**
  String get projectsSearchHint;

  /// No description provided for @projectsEmpty.
  ///
  /// In en, this message translates to:
  /// **'No projects match your search.'**
  String get projectsEmpty;

  /// No description provided for @projectClient.
  ///
  /// In en, this message translates to:
  /// **'Client'**
  String get projectClient;

  /// No description provided for @projectSubOf.
  ///
  /// In en, this message translates to:
  /// **'Part of {name}'**
  String projectSubOf(String name);

  /// No description provided for @projectAddress.
  ///
  /// In en, this message translates to:
  /// **'Address'**
  String get projectAddress;

  /// No description provided for @projectStartDate.
  ///
  /// In en, this message translates to:
  /// **'Start date'**
  String get projectStartDate;

  /// No description provided for @projectEndDate.
  ///
  /// In en, this message translates to:
  /// **'End date'**
  String get projectEndDate;

  /// No description provided for @projectCoordinates.
  ///
  /// In en, this message translates to:
  /// **'Coordinates'**
  String get projectCoordinates;

  /// No description provided for @projectCrewEmpty.
  ///
  /// In en, this message translates to:
  /// **'Nobody assigned yet'**
  String get projectCrewEmpty;

  /// No description provided for @projectAssignedCount.
  ///
  /// In en, this message translates to:
  /// **'{count} assigned'**
  String projectAssignedCount(int count);

  /// No description provided for @projectCrewTitle.
  ///
  /// In en, this message translates to:
  /// **'Crew'**
  String get projectCrewTitle;

  /// No description provided for @projectCrewCount.
  ///
  /// In en, this message translates to:
  /// **'Crew ({count})'**
  String projectCrewCount(int count);

  /// No description provided for @employeeProjectsCount.
  ///
  /// In en, this message translates to:
  /// **'Projects ({count})'**
  String employeeProjectsCount(int count);

  /// No description provided for @projectAssignedOn.
  ///
  /// In en, this message translates to:
  /// **'Assigned {date}'**
  String projectAssignedOn(String date);

  /// No description provided for @projectMemberSubtitle.
  ///
  /// In en, this message translates to:
  /// **'{position} · {number}'**
  String projectMemberSubtitle(String position, String number);

  /// No description provided for @vehiclesSearchHint.
  ///
  /// In en, this message translates to:
  /// **'Brand, model, registration…'**
  String get vehiclesSearchHint;

  /// No description provided for @vehiclesEmpty.
  ///
  /// In en, this message translates to:
  /// **'No vehicles match your search.'**
  String get vehiclesEmpty;

  /// No description provided for @vehicleRegistration.
  ///
  /// In en, this message translates to:
  /// **'Registration number'**
  String get vehicleRegistration;

  /// No description provided for @vehicleTdNumber.
  ///
  /// In en, this message translates to:
  /// **'TD (internal number)'**
  String get vehicleTdNumber;

  /// No description provided for @vehicleTdNumberHint.
  ///
  /// In en, this message translates to:
  /// **'Optional. Leave blank if you do not know it; the office will fill it in.'**
  String get vehicleTdNumberHint;

  /// No description provided for @vehicleRegistrationValidUntil.
  ///
  /// In en, this message translates to:
  /// **'Registered until'**
  String get vehicleRegistrationValidUntil;

  /// No description provided for @vehicleInspectionValidUntil.
  ///
  /// In en, this message translates to:
  /// **'Inspection until'**
  String get vehicleInspectionValidUntil;

  /// No description provided for @vehicleInsuranceValidUntil.
  ///
  /// In en, this message translates to:
  /// **'Insurance until'**
  String get vehicleInsuranceValidUntil;

  /// No description provided for @vehicleNextServiceDue.
  ///
  /// In en, this message translates to:
  /// **'Service due'**
  String get vehicleNextServiceDue;

  /// No description provided for @vehicleRentedUntil.
  ///
  /// In en, this message translates to:
  /// **'Rented until'**
  String get vehicleRentedUntil;

  /// No description provided for @vehicleDueBack.
  ///
  /// In en, this message translates to:
  /// **'Due back'**
  String get vehicleDueBack;

  /// No description provided for @vehicleOwnershipType.
  ///
  /// In en, this message translates to:
  /// **'Ownership'**
  String get vehicleOwnershipType;

  /// No description provided for @vehicleFuelType.
  ///
  /// In en, this message translates to:
  /// **'Fuel type'**
  String get vehicleFuelType;

  /// No description provided for @vehicleUnassigned.
  ///
  /// In en, this message translates to:
  /// **'Not assigned to any employee'**
  String get vehicleUnassigned;

  /// No description provided for @toolsSearchHint.
  ///
  /// In en, this message translates to:
  /// **'Name, category, serial number…'**
  String get toolsSearchHint;

  /// No description provided for @toolsEmpty.
  ///
  /// In en, this message translates to:
  /// **'No tools match your search.'**
  String get toolsEmpty;

  /// No description provided for @toolSerialNumber.
  ///
  /// In en, this message translates to:
  /// **'Serial number'**
  String get toolSerialNumber;

  /// No description provided for @toolFormAddTitle.
  ///
  /// In en, this message translates to:
  /// **'Add a tool'**
  String get toolFormAddTitle;

  /// No description provided for @toolFormEditTitle.
  ///
  /// In en, this message translates to:
  /// **'Edit tool'**
  String get toolFormEditTitle;

  /// No description provided for @toolFormName.
  ///
  /// In en, this message translates to:
  /// **'Name'**
  String get toolFormName;

  /// No description provided for @toolFormCategory.
  ///
  /// In en, this message translates to:
  /// **'Category'**
  String get toolFormCategory;

  /// No description provided for @toolFormAdded.
  ///
  /// In en, this message translates to:
  /// **'Tool added.'**
  String get toolFormAdded;

  /// No description provided for @toolFormSaved.
  ///
  /// In en, this message translates to:
  /// **'Tool updated.'**
  String get toolFormSaved;

  /// No description provided for @toolDeleteTitle.
  ///
  /// In en, this message translates to:
  /// **'Delete this tool?'**
  String get toolDeleteTitle;

  /// No description provided for @toolDeleteBody.
  ///
  /// In en, this message translates to:
  /// **'{name} will be removed. This cannot be undone.'**
  String toolDeleteBody(String name);

  /// No description provided for @toolQrCode.
  ///
  /// In en, this message translates to:
  /// **'QR code'**
  String get toolQrCode;

  /// No description provided for @toolUncategorised.
  ///
  /// In en, this message translates to:
  /// **'Uncategorised'**
  String get toolUncategorised;

  /// No description provided for @toolNotHeld.
  ///
  /// In en, this message translates to:
  /// **'Not held by an employee'**
  String get toolNotHeld;

  /// No description provided for @toolNotOnProject.
  ///
  /// In en, this message translates to:
  /// **'Not assigned to any project'**
  String get toolNotOnProject;

  /// No description provided for @toolLookUp.
  ///
  /// In en, this message translates to:
  /// **'Look up a tool'**
  String get toolLookUp;

  /// No description provided for @toolLookUpAction.
  ///
  /// In en, this message translates to:
  /// **'Look up'**
  String get toolLookUpAction;

  /// No description provided for @toolLookUpByQr.
  ///
  /// In en, this message translates to:
  /// **'Look up by QR code'**
  String get toolLookUpByQr;

  /// No description provided for @toolByQrCode.
  ///
  /// In en, this message translates to:
  /// **'By QR code'**
  String get toolByQrCode;

  /// No description provided for @vehicleQrCode.
  ///
  /// In en, this message translates to:
  /// **'QR code'**
  String get vehicleQrCode;

  /// No description provided for @vehicleOwnershipTypeOwned.
  ///
  /// In en, this message translates to:
  /// **'Owned'**
  String get vehicleOwnershipTypeOwned;

  /// No description provided for @vehicleOwnershipTypeRented.
  ///
  /// In en, this message translates to:
  /// **'Rented'**
  String get vehicleOwnershipTypeRented;

  /// No description provided for @vehicleRentalProvider.
  ///
  /// In en, this message translates to:
  /// **'Rented from'**
  String get vehicleRentalProvider;

  /// No description provided for @vehicleRentalMonthlyAmount.
  ///
  /// In en, this message translates to:
  /// **'Monthly rate'**
  String get vehicleRentalMonthlyAmount;

  /// No description provided for @vehicleLoanedOutTo.
  ///
  /// In en, this message translates to:
  /// **'Loaned out to {name}'**
  String vehicleLoanedOutTo(String name);

  /// No description provided for @rentalRatesTitle.
  ///
  /// In en, this message translates to:
  /// **'Rental / lease'**
  String get rentalRatesTitle;

  /// No description provided for @rentalRatesAdd.
  ///
  /// In en, this message translates to:
  /// **'Add a rate'**
  String get rentalRatesAdd;

  /// No description provided for @rentalRatesEditTitle.
  ///
  /// In en, this message translates to:
  /// **'Edit rate'**
  String get rentalRatesEditTitle;

  /// No description provided for @rentalRatesEmpty.
  ///
  /// In en, this message translates to:
  /// **'No rate on file yet.'**
  String get rentalRatesEmpty;

  /// No description provided for @rentalRatesProvider.
  ///
  /// In en, this message translates to:
  /// **'Provider (optional)'**
  String get rentalRatesProvider;

  /// No description provided for @rentalRatesNote.
  ///
  /// In en, this message translates to:
  /// **'Note (optional)'**
  String get rentalRatesNote;

  /// No description provided for @rentalRatesMonthlyAmount.
  ///
  /// In en, this message translates to:
  /// **'Monthly amount'**
  String get rentalRatesMonthlyAmount;

  /// No description provided for @rentalRatesStartDate.
  ///
  /// In en, this message translates to:
  /// **'From'**
  String get rentalRatesStartDate;

  /// No description provided for @rentalRatesEndDate.
  ///
  /// In en, this message translates to:
  /// **'To (optional, open-ended if blank)'**
  String get rentalRatesEndDate;

  /// No description provided for @rentalRatesOpenEnded.
  ///
  /// In en, this message translates to:
  /// **'Open'**
  String get rentalRatesOpenEnded;

  /// No description provided for @rentalRatesDeleteTitle.
  ///
  /// In en, this message translates to:
  /// **'Delete this rate?'**
  String get rentalRatesDeleteTitle;

  /// No description provided for @rentalRatesDeleteBody.
  ///
  /// In en, this message translates to:
  /// **'This cannot be undone.'**
  String get rentalRatesDeleteBody;

  /// No description provided for @rentalRatesSaved.
  ///
  /// In en, this message translates to:
  /// **'Rental rate saved.'**
  String get rentalRatesSaved;

  /// No description provided for @vehicleTollsTitle.
  ///
  /// In en, this message translates to:
  /// **'Vignettes and tunnels'**
  String get vehicleTollsTitle;

  /// No description provided for @vehicleTollsEmpty.
  ///
  /// In en, this message translates to:
  /// **'No vignettes or tunnels on file'**
  String get vehicleTollsEmpty;

  /// No description provided for @vehicleTollValidUntil.
  ///
  /// In en, this message translates to:
  /// **'Valid until {date}'**
  String vehicleTollValidUntil(String date);

  /// No description provided for @vehicleTollTypeVignette.
  ///
  /// In en, this message translates to:
  /// **'Vignette'**
  String get vehicleTollTypeVignette;

  /// No description provided for @vehicleTollTypeTunnel.
  ///
  /// In en, this message translates to:
  /// **'Tunnel'**
  String get vehicleTollTypeTunnel;

  /// No description provided for @vehicleTollTypePassage.
  ///
  /// In en, this message translates to:
  /// **'Passage'**
  String get vehicleTollTypePassage;

  /// No description provided for @vehicleTollStatePaid.
  ///
  /// In en, this message translates to:
  /// **'Paid'**
  String get vehicleTollStatePaid;

  /// No description provided for @vehicleTollStateUnpaid.
  ///
  /// In en, this message translates to:
  /// **'Not paid'**
  String get vehicleTollStateUnpaid;

  /// No description provided for @vehicleTollStateExpiringSoon.
  ///
  /// In en, this message translates to:
  /// **'Expiring soon'**
  String get vehicleTollStateExpiringSoon;

  /// No description provided for @vehicleTollStateExpired.
  ///
  /// In en, this message translates to:
  /// **'Expired'**
  String get vehicleTollStateExpired;

  /// No description provided for @rentalOutTitle.
  ///
  /// In en, this message translates to:
  /// **'Loaned out'**
  String get rentalOutTitle;

  /// No description provided for @rentalOutAdd.
  ///
  /// In en, this message translates to:
  /// **'Loan it out'**
  String get rentalOutAdd;

  /// No description provided for @rentalOutEditTitle.
  ///
  /// In en, this message translates to:
  /// **'Edit loan'**
  String get rentalOutEditTitle;

  /// No description provided for @rentalOutEmpty.
  ///
  /// In en, this message translates to:
  /// **'Not currently loaned out to anyone.'**
  String get rentalOutEmpty;

  /// No description provided for @rentalOutRenterName.
  ///
  /// In en, this message translates to:
  /// **'Renter\'s name'**
  String get rentalOutRenterName;

  /// No description provided for @rentalOutCustomer.
  ///
  /// In en, this message translates to:
  /// **'Linked customer (optional)'**
  String get rentalOutCustomer;

  /// No description provided for @rentalOutNoCustomer.
  ///
  /// In en, this message translates to:
  /// **'No linked customer'**
  String get rentalOutNoCustomer;

  /// No description provided for @rentalOutDailyRate.
  ///
  /// In en, this message translates to:
  /// **'Daily rate'**
  String get rentalOutDailyRate;

  /// No description provided for @rentalOutStartDate.
  ///
  /// In en, this message translates to:
  /// **'From'**
  String get rentalOutStartDate;

  /// No description provided for @rentalOutStillOut.
  ///
  /// In en, this message translates to:
  /// **'Still out'**
  String get rentalOutStillOut;

  /// No description provided for @rentalOutReturn.
  ///
  /// In en, this message translates to:
  /// **'Mark returned'**
  String get rentalOutReturn;

  /// No description provided for @rentalOutReturned.
  ///
  /// In en, this message translates to:
  /// **'Marked as returned.'**
  String get rentalOutReturned;

  /// No description provided for @rentalOutDeleteTitle.
  ///
  /// In en, this message translates to:
  /// **'Delete this loan?'**
  String get rentalOutDeleteTitle;

  /// No description provided for @rentalOutDeleteBody.
  ///
  /// In en, this message translates to:
  /// **'This cannot be undone.'**
  String get rentalOutDeleteBody;

  /// No description provided for @rentalOutSaved.
  ///
  /// In en, this message translates to:
  /// **'Loan saved.'**
  String get rentalOutSaved;

  /// No description provided for @scanTitle.
  ///
  /// In en, this message translates to:
  /// **'Scan or look up'**
  String get scanTitle;

  /// No description provided for @scanHint.
  ///
  /// In en, this message translates to:
  /// **'Scan the QR label on the tool or vehicle, or enter its code below.'**
  String get scanHint;

  /// No description provided for @scanAction.
  ///
  /// In en, this message translates to:
  /// **'Scan QR code'**
  String get scanAction;

  /// No description provided for @scanToggleFlash.
  ///
  /// In en, this message translates to:
  /// **'Toggle flashlight'**
  String get scanToggleFlash;

  /// No description provided for @scanCodeLabel.
  ///
  /// In en, this message translates to:
  /// **'QR code'**
  String get scanCodeLabel;

  /// No description provided for @scanToolFound.
  ///
  /// In en, this message translates to:
  /// **'Tool'**
  String get scanToolFound;

  /// No description provided for @scanVehicleFound.
  ///
  /// In en, this message translates to:
  /// **'Vehicle'**
  String get scanVehicleFound;

  /// No description provided for @scanCheckOutToMe.
  ///
  /// In en, this message translates to:
  /// **'Check out to me'**
  String get scanCheckOutToMe;

  /// No description provided for @scanReturn.
  ///
  /// In en, this message translates to:
  /// **'Return'**
  String get scanReturn;

  /// No description provided for @scanCheckedOutToYou.
  ///
  /// In en, this message translates to:
  /// **'Checked out to you'**
  String get scanCheckedOutToYou;

  /// No description provided for @scanCheckedOutToOther.
  ///
  /// In en, this message translates to:
  /// **'Checked out to {name}'**
  String scanCheckedOutToOther(String name);

  /// No description provided for @scanNotCheckedOut.
  ///
  /// In en, this message translates to:
  /// **'Not currently checked out'**
  String get scanNotCheckedOut;

  /// No description provided for @scanCheckOutSuccess.
  ///
  /// In en, this message translates to:
  /// **'Checked out to you.'**
  String get scanCheckOutSuccess;

  /// No description provided for @scanReturnSuccess.
  ///
  /// In en, this message translates to:
  /// **'Returned.'**
  String get scanReturnSuccess;

  /// No description provided for @scanCameraPermissionDenied.
  ///
  /// In en, this message translates to:
  /// **'Camera permission is required to scan a QR code.'**
  String get scanCameraPermissionDenied;

  /// No description provided for @scanTransferToEmployee.
  ///
  /// In en, this message translates to:
  /// **'Transfer to employee'**
  String get scanTransferToEmployee;

  /// No description provided for @scanTransferToProject.
  ///
  /// In en, this message translates to:
  /// **'Transfer to site'**
  String get scanTransferToProject;

  /// No description provided for @scanPickEmployee.
  ///
  /// In en, this message translates to:
  /// **'Employee'**
  String get scanPickEmployee;

  /// No description provided for @scanPickProject.
  ///
  /// In en, this message translates to:
  /// **'Site'**
  String get scanPickProject;

  /// No description provided for @scanTransferConfirm.
  ///
  /// In en, this message translates to:
  /// **'Transfer'**
  String get scanTransferConfirm;

  /// No description provided for @scanTransferSuccess.
  ///
  /// In en, this message translates to:
  /// **'Transferred to {name}.'**
  String scanTransferSuccess(String name);

  /// No description provided for @scanTransferProjectSuccess.
  ///
  /// In en, this message translates to:
  /// **'Placed on {name}.'**
  String scanTransferProjectSuccess(String name);

  /// No description provided for @toolCategoryLine.
  ///
  /// In en, this message translates to:
  /// **'Category: {category}'**
  String toolCategoryLine(String category);

  /// No description provided for @toolSerialLine.
  ///
  /// In en, this message translates to:
  /// **'Serial number: {serial}'**
  String toolSerialLine(String serial);

  /// No description provided for @materialsSearchHint.
  ///
  /// In en, this message translates to:
  /// **'Name, warehouse…'**
  String get materialsSearchHint;

  /// No description provided for @materialsEmpty.
  ///
  /// In en, this message translates to:
  /// **'No materials match your search.'**
  String get materialsEmpty;

  /// No description provided for @materialStock.
  ///
  /// In en, this message translates to:
  /// **'Stock'**
  String get materialStock;

  /// No description provided for @materialWarehouse.
  ///
  /// In en, this message translates to:
  /// **'Warehouse'**
  String get materialWarehouse;

  /// No description provided for @materialWarehouseStock.
  ///
  /// In en, this message translates to:
  /// **'Warehouse stock'**
  String get materialWarehouseStock;

  /// No description provided for @materialWarehouseOnly.
  ///
  /// In en, this message translates to:
  /// **'Warehouse stock only'**
  String get materialWarehouseOnly;

  /// No description provided for @materialFormAddTitle.
  ///
  /// In en, this message translates to:
  /// **'Add a material'**
  String get materialFormAddTitle;

  /// No description provided for @materialFormEditTitle.
  ///
  /// In en, this message translates to:
  /// **'Edit material'**
  String get materialFormEditTitle;

  /// No description provided for @materialFormName.
  ///
  /// In en, this message translates to:
  /// **'Name'**
  String get materialFormName;

  /// No description provided for @materialFormUnit.
  ///
  /// In en, this message translates to:
  /// **'Unit'**
  String get materialFormUnit;

  /// No description provided for @materialFormUnitPrice.
  ///
  /// In en, this message translates to:
  /// **'Unit price (optional)'**
  String get materialFormUnitPrice;

  /// No description provided for @materialFormAdded.
  ///
  /// In en, this message translates to:
  /// **'Material added.'**
  String get materialFormAdded;

  /// No description provided for @materialFormSaved.
  ///
  /// In en, this message translates to:
  /// **'Material updated.'**
  String get materialFormSaved;

  /// No description provided for @materialDeleteTitle.
  ///
  /// In en, this message translates to:
  /// **'Delete this material?'**
  String get materialDeleteTitle;

  /// No description provided for @materialDeleteBody.
  ///
  /// In en, this message translates to:
  /// **'{name} will be removed. This cannot be undone.'**
  String materialDeleteBody(String name);

  /// No description provided for @materialWarehouseNote.
  ///
  /// In en, this message translates to:
  /// **'Warehouse stock, not tied to a project'**
  String get materialWarehouseNote;

  /// No description provided for @materialLastUpdated.
  ///
  /// In en, this message translates to:
  /// **'Last updated'**
  String get materialLastUpdated;

  /// No description provided for @materialNoAssignment.
  ///
  /// In en, this message translates to:
  /// **'No assignment'**
  String get materialNoAssignment;

  /// No description provided for @employeeFormAddTitle.
  ///
  /// In en, this message translates to:
  /// **'Add an employee'**
  String get employeeFormAddTitle;

  /// No description provided for @employeeFormEditTitle.
  ///
  /// In en, this message translates to:
  /// **'Edit employee'**
  String get employeeFormEditTitle;

  /// No description provided for @employeeFormNumber.
  ///
  /// In en, this message translates to:
  /// **'Employee number'**
  String get employeeFormNumber;

  /// No description provided for @employeeFormFirstName.
  ///
  /// In en, this message translates to:
  /// **'First name'**
  String get employeeFormFirstName;

  /// No description provided for @employeeFormLastName.
  ///
  /// In en, this message translates to:
  /// **'Last name'**
  String get employeeFormLastName;

  /// No description provided for @employeeFormEmploymentDate.
  ///
  /// In en, this message translates to:
  /// **'Employment date'**
  String get employeeFormEmploymentDate;

  /// No description provided for @employeeFormAdded.
  ///
  /// In en, this message translates to:
  /// **'Employee added.'**
  String get employeeFormAdded;

  /// No description provided for @employeeFormSaved.
  ///
  /// In en, this message translates to:
  /// **'Employee updated.'**
  String get employeeFormSaved;

  /// No description provided for @employeeDeleteTitle.
  ///
  /// In en, this message translates to:
  /// **'Delete this employee?'**
  String get employeeDeleteTitle;

  /// No description provided for @employeeDeleteBody.
  ///
  /// In en, this message translates to:
  /// **'{name} will be removed. This cannot be undone.'**
  String employeeDeleteBody(String name);

  /// No description provided for @employeeType.
  ///
  /// In en, this message translates to:
  /// **'Type'**
  String get employeeType;

  /// No description provided for @employeeTypeEmployee.
  ///
  /// In en, this message translates to:
  /// **'Employee'**
  String get employeeTypeEmployee;

  /// No description provided for @employeeTypeSubcontractor.
  ///
  /// In en, this message translates to:
  /// **'Subcontractor'**
  String get employeeTypeSubcontractor;

  /// No description provided for @projectFormAddTitle.
  ///
  /// In en, this message translates to:
  /// **'Add a project'**
  String get projectFormAddTitle;

  /// No description provided for @projectFormEditTitle.
  ///
  /// In en, this message translates to:
  /// **'Edit project'**
  String get projectFormEditTitle;

  /// No description provided for @projectFormName.
  ///
  /// In en, this message translates to:
  /// **'Project name'**
  String get projectFormName;

  /// No description provided for @projectFormDescription.
  ///
  /// In en, this message translates to:
  /// **'Description (optional)'**
  String get projectFormDescription;

  /// No description provided for @projectFormParentProject.
  ///
  /// In en, this message translates to:
  /// **'Parent project (optional)'**
  String get projectFormParentProject;

  /// No description provided for @projectFormNoParent.
  ///
  /// In en, this message translates to:
  /// **'No parent — a main project'**
  String get projectFormNoParent;

  /// No description provided for @projectFormNoCustomer.
  ///
  /// In en, this message translates to:
  /// **'No customer'**
  String get projectFormNoCustomer;

  /// No description provided for @projectFormCountryCode.
  ///
  /// In en, this message translates to:
  /// **'Country code (e.g. BA)'**
  String get projectFormCountryCode;

  /// No description provided for @projectFormShiftStartTime.
  ///
  /// In en, this message translates to:
  /// **'Shift start time (optional)'**
  String get projectFormShiftStartTime;

  /// No description provided for @projectFormContractValue.
  ///
  /// In en, this message translates to:
  /// **'Contract value (optional)'**
  String get projectFormContractValue;

  /// No description provided for @projectFormLatitude.
  ///
  /// In en, this message translates to:
  /// **'Latitude'**
  String get projectFormLatitude;

  /// No description provided for @projectFormLongitude.
  ///
  /// In en, this message translates to:
  /// **'Longitude'**
  String get projectFormLongitude;

  /// No description provided for @projectFormAdded.
  ///
  /// In en, this message translates to:
  /// **'Project added.'**
  String get projectFormAdded;

  /// No description provided for @projectFormSaved.
  ///
  /// In en, this message translates to:
  /// **'Project updated.'**
  String get projectFormSaved;

  /// No description provided for @projectDeleteTitle.
  ///
  /// In en, this message translates to:
  /// **'Delete this project?'**
  String get projectDeleteTitle;

  /// No description provided for @projectDeleteBody.
  ///
  /// In en, this message translates to:
  /// **'{name} will be removed. This cannot be undone.'**
  String projectDeleteBody(String name);

  /// No description provided for @notificationsEmpty.
  ///
  /// In en, this message translates to:
  /// **'No notifications yet.'**
  String get notificationsEmpty;

  /// No description provided for @notificationsUnreadEmpty.
  ///
  /// In en, this message translates to:
  /// **'Nothing unread.'**
  String get notificationsUnreadEmpty;

  /// No description provided for @notificationsUnread.
  ///
  /// In en, this message translates to:
  /// **'Unread'**
  String get notificationsUnread;

  /// No description provided for @notificationsUnreadCount.
  ///
  /// In en, this message translates to:
  /// **'Unread ({count})'**
  String notificationsUnreadCount(int count);

  /// No description provided for @notificationsMarkAllRead.
  ///
  /// In en, this message translates to:
  /// **'Mark all read'**
  String get notificationsMarkAllRead;

  /// No description provided for @notificationsAcknowledgedOn.
  ///
  /// In en, this message translates to:
  /// **'Confirmed on {date}'**
  String notificationsAcknowledgedOn(String date);

  /// No description provided for @notificationsOpenRelated.
  ///
  /// In en, this message translates to:
  /// **'Open'**
  String get notificationsOpenRelated;

  /// No description provided for @notificationProjectAssignedTitle.
  ///
  /// In en, this message translates to:
  /// **'New project assigned'**
  String get notificationProjectAssignedTitle;

  /// No description provided for @notificationProjectAssignedBody.
  ///
  /// In en, this message translates to:
  /// **'You have been assigned to project \"{projectName}\".'**
  String notificationProjectAssignedBody(String projectName);

  /// No description provided for @notificationProjectAssignedBodyWithAddress.
  ///
  /// In en, this message translates to:
  /// **'You have been assigned to project \"{projectName}\", at {address}.'**
  String notificationProjectAssignedBodyWithAddress(
    String projectName,
    String address,
  );

  /// No description provided for @notificationProjectAssignedBodyFull.
  ///
  /// In en, this message translates to:
  /// **'You have been assigned to project \"{projectName}\", at {address}. Shift starts at {shiftStartTime}.'**
  String notificationProjectAssignedBodyFull(
    String projectName,
    String address,
    String shiftStartTime,
  );

  /// No description provided for @notificationScheduleTitle.
  ///
  /// In en, this message translates to:
  /// **'Schedule for {date}'**
  String notificationScheduleTitle(String date);

  /// No description provided for @notificationScheduleBody.
  ///
  /// In en, this message translates to:
  /// **'On {date} you are posted to \"{projectName}\".'**
  String notificationScheduleBody(String date, String projectName);

  /// No description provided for @notificationScheduleReminderTitle.
  ///
  /// In en, this message translates to:
  /// **'Please confirm your schedule'**
  String get notificationScheduleReminderTitle;

  /// No description provided for @notificationScheduleReminderBody.
  ///
  /// In en, this message translates to:
  /// **'Your schedule for {date} is waiting for you to confirm it: \"{projectName}\".'**
  String notificationScheduleReminderBody(String date, String projectName);

  /// No description provided for @notificationScheduleAddress.
  ///
  /// In en, this message translates to:
  /// **' At {address}.'**
  String notificationScheduleAddress(String address);

  /// No description provided for @notificationScheduleShift.
  ///
  /// In en, this message translates to:
  /// **' Shift starts at {shiftStartTime}.'**
  String notificationScheduleShift(String shiftStartTime);

  /// No description provided for @notificationEmployeeAssignedTitle.
  ///
  /// In en, this message translates to:
  /// **'Employee assigned to your project'**
  String get notificationEmployeeAssignedTitle;

  /// No description provided for @notificationEmployeeAssignedBody.
  ///
  /// In en, this message translates to:
  /// **'{employeeName} has been assigned to project \"{projectName}\".'**
  String notificationEmployeeAssignedBody(
    String employeeName,
    String projectName,
  );

  /// No description provided for @notificationVehicleAssignedTitle.
  ///
  /// In en, this message translates to:
  /// **'Vehicle assigned'**
  String get notificationVehicleAssignedTitle;

  /// No description provided for @notificationVehicleAssignedBody.
  ///
  /// In en, this message translates to:
  /// **'Vehicle {brand} {model} ({registration}) has been assigned to you.'**
  String notificationVehicleAssignedBody(
    String brand,
    String model,
    String registration,
  );

  /// No description provided for @notificationToolAssignedTitle.
  ///
  /// In en, this message translates to:
  /// **'Tool assigned'**
  String get notificationToolAssignedTitle;

  /// No description provided for @notificationToolAssignedBody.
  ///
  /// In en, this message translates to:
  /// **'Tool \"{toolName}\" has been assigned to you.'**
  String notificationToolAssignedBody(String toolName);

  /// No description provided for @notificationDocumentExpiringTitle.
  ///
  /// In en, this message translates to:
  /// **'Document expiring soon'**
  String get notificationDocumentExpiringTitle;

  /// No description provided for @notificationDocumentExpiredTitle.
  ///
  /// In en, this message translates to:
  /// **'Document has expired'**
  String get notificationDocumentExpiredTitle;

  /// No description provided for @notificationDocumentExpiringBody.
  ///
  /// In en, this message translates to:
  /// **'{fileName} ({expiresAt})'**
  String notificationDocumentExpiringBody(String fileName, String expiresAt);

  /// No description provided for @notificationDocumentExpiringBodyWithOwner.
  ///
  /// In en, this message translates to:
  /// **'{fileName} — {ownerName} ({expiresAt})'**
  String notificationDocumentExpiringBodyWithOwner(
    String fileName,
    String ownerName,
    String expiresAt,
  );

  /// No description provided for @notificationTaskAssignedTitle.
  ///
  /// In en, this message translates to:
  /// **'Task assigned to you'**
  String get notificationTaskAssignedTitle;

  /// No description provided for @notificationDefectAssignedTitle.
  ///
  /// In en, this message translates to:
  /// **'Defect assigned to you'**
  String get notificationDefectAssignedTitle;

  /// No description provided for @notificationWorkItemAssignedBodyWithDueDate.
  ///
  /// In en, this message translates to:
  /// **'{title} — due {dueDate}'**
  String notificationWorkItemAssignedBodyWithDueDate(
    String title,
    String dueDate,
  );

  /// No description provided for @notificationWorkItemOverdueTitle.
  ///
  /// In en, this message translates to:
  /// **'Overdue'**
  String get notificationWorkItemOverdueTitle;

  /// No description provided for @notificationWorkItemDueSoonTitle.
  ///
  /// In en, this message translates to:
  /// **'Due soon'**
  String get notificationWorkItemDueSoonTitle;

  /// No description provided for @notificationWorkItemDueBody.
  ///
  /// In en, this message translates to:
  /// **'{title} ({dueDate})'**
  String notificationWorkItemDueBody(String title, String dueDate);

  /// No description provided for @notificationShiftAutoClosedTitle.
  ///
  /// In en, this message translates to:
  /// **'Shift closed automatically'**
  String get notificationShiftAutoClosedTitle;

  /// No description provided for @notificationShiftAutoClosedBody.
  ///
  /// In en, this message translates to:
  /// **'You did not clock out on {shiftDate}, so the shift was closed automatically and is waiting for review.'**
  String notificationShiftAutoClosedBody(String shiftDate);

  /// No description provided for @notificationAbsenceEditProposedTitle.
  ///
  /// In en, this message translates to:
  /// **'Change proposed for approved leave'**
  String get notificationAbsenceEditProposedTitle;

  /// No description provided for @notificationAbsenceEditProposedBody.
  ///
  /// In en, this message translates to:
  /// **'{startDate}–{endDate} — please confirm or decline.'**
  String notificationAbsenceEditProposedBody(String startDate, String endDate);

  /// No description provided for @notificationAbsenceEditConfirmedTitle.
  ///
  /// In en, this message translates to:
  /// **'Leave change confirmed'**
  String get notificationAbsenceEditConfirmedTitle;

  /// No description provided for @notificationAbsenceEditConfirmedBody.
  ///
  /// In en, this message translates to:
  /// **'{startDate}–{endDate}'**
  String notificationAbsenceEditConfirmedBody(String startDate, String endDate);

  /// No description provided for @notificationAbsenceEditDeclinedTitle.
  ///
  /// In en, this message translates to:
  /// **'Leave change declined'**
  String get notificationAbsenceEditDeclinedTitle;

  /// No description provided for @notificationAbsenceEditDeclinedBody.
  ///
  /// In en, this message translates to:
  /// **'The other side declined your proposed change.'**
  String get notificationAbsenceEditDeclinedBody;

  /// No description provided for @notificationWeeklyReportDueTitle.
  ///
  /// In en, this message translates to:
  /// **'Weekly hours not yet submitted'**
  String get notificationWeeklyReportDueTitle;

  /// No description provided for @notificationWeeklyReportDueBody.
  ///
  /// In en, this message translates to:
  /// **'{projectName} — KW{isoWeek}/{isoYear}'**
  String notificationWeeklyReportDueBody(
    String projectName,
    String isoWeek,
    String isoYear,
  );

  /// No description provided for @notificationEmployeeClockedInTitle.
  ///
  /// In en, this message translates to:
  /// **'Clocked in'**
  String get notificationEmployeeClockedInTitle;

  /// No description provided for @notificationEmployeeClockedInBody.
  ///
  /// In en, this message translates to:
  /// **'{employeeName} clocked in at {projectName}.'**
  String notificationEmployeeClockedInBody(
    String employeeName,
    String projectName,
  );

  /// No description provided for @notificationEmployeeClockedOutTitle.
  ///
  /// In en, this message translates to:
  /// **'Clocked out'**
  String get notificationEmployeeClockedOutTitle;

  /// No description provided for @notificationEmployeeClockedOutBody.
  ///
  /// In en, this message translates to:
  /// **'{employeeName} clocked out from {projectName} after {hours}h {minutes}m.'**
  String notificationEmployeeClockedOutBody(
    String employeeName,
    String projectName,
    String hours,
    String minutes,
  );

  /// No description provided for @notificationUnassignedClockInTitle.
  ///
  /// In en, this message translates to:
  /// **'Clock-in at an unassigned site'**
  String get notificationUnassignedClockInTitle;

  /// No description provided for @notificationUnassignedClockInBody.
  ///
  /// In en, this message translates to:
  /// **'{employeeName} clocked in at {projectName}, but is not currently posted there.'**
  String notificationUnassignedClockInBody(
    String employeeName,
    String projectName,
  );

  /// No description provided for @notificationClockInLocationMismatchTitle.
  ///
  /// In en, this message translates to:
  /// **'Clock-in location mismatch'**
  String get notificationClockInLocationMismatchTitle;

  /// No description provided for @notificationClockInLocationMismatchBody.
  ///
  /// In en, this message translates to:
  /// **'{employeeName} clocked in at {projectName}, but their GPS location does not match the site.'**
  String notificationClockInLocationMismatchBody(
    String employeeName,
    String projectName,
  );

  /// No description provided for @notificationDefectReportedTitle.
  ///
  /// In en, this message translates to:
  /// **'New defect reported'**
  String get notificationDefectReportedTitle;

  /// No description provided for @notificationDefectReportedBody.
  ///
  /// In en, this message translates to:
  /// **'{reporterName} reported: {title}'**
  String notificationDefectReportedBody(String reporterName, String title);

  /// No description provided for @notificationAccommodationAssignedTitle.
  ///
  /// In en, this message translates to:
  /// **'New accommodation'**
  String get notificationAccommodationAssignedTitle;

  /// No description provided for @notificationAccommodationAssignedBody.
  ///
  /// In en, this message translates to:
  /// **'You have been housed at {accommodationName} from {startDate}'**
  String notificationAccommodationAssignedBody(
    String accommodationName,
    String startDate,
  );

  /// No description provided for @notificationTypeAccommodationAssigned.
  ///
  /// In en, this message translates to:
  /// **'New accommodation'**
  String get notificationTypeAccommodationAssigned;

  /// No description provided for @businessUnit.
  ///
  /// In en, this message translates to:
  /// **'Business unit'**
  String get businessUnit;

  /// No description provided for @notificationEmployeeBranchChangedTitle.
  ///
  /// In en, this message translates to:
  /// **'Business unit changed'**
  String get notificationEmployeeBranchChangedTitle;

  /// No description provided for @notificationEmployeeBranchChangedBody.
  ///
  /// In en, this message translates to:
  /// **'You are employed in {branchName} from {startDate}'**
  String notificationEmployeeBranchChangedBody(
    String branchName,
    String startDate,
  );

  /// No description provided for @notificationEmployeeBranchChangedNoneBody.
  ///
  /// In en, this message translates to:
  /// **'From {startDate} you are not assigned to any business unit'**
  String notificationEmployeeBranchChangedNoneBody(String startDate);

  /// No description provided for @notificationTypeEmployeeBranchChanged.
  ///
  /// In en, this message translates to:
  /// **'Business unit'**
  String get notificationTypeEmployeeBranchChanged;

  /// No description provided for @notificationAccommodationContractExpiringTitle.
  ///
  /// In en, this message translates to:
  /// **'Housing contract ending'**
  String get notificationAccommodationContractExpiringTitle;

  /// No description provided for @notificationAccommodationContractExpiringBody.
  ///
  /// In en, this message translates to:
  /// **'The contract for {accommodationName} ends on {contractEnd}'**
  String notificationAccommodationContractExpiringBody(
    String accommodationName,
    String contractEnd,
  );

  /// No description provided for @notificationTypeAccommodationContractExpiring.
  ///
  /// In en, this message translates to:
  /// **'Housing contract ending'**
  String get notificationTypeAccommodationContractExpiring;

  /// No description provided for @notificationMaterialLowStockTitle.
  ///
  /// In en, this message translates to:
  /// **'Low stock'**
  String get notificationMaterialLowStockTitle;

  /// No description provided for @notificationMaterialLowStockBody.
  ///
  /// In en, this message translates to:
  /// **'{materialName}: {quantity} {unit} left, below the minimum of {minimum}.'**
  String notificationMaterialLowStockBody(
    String materialName,
    String quantity,
    String unit,
    String minimum,
  );

  /// No description provided for @notificationTimeEntryRejectedTitle.
  ///
  /// In en, this message translates to:
  /// **'Hours sent back'**
  String get notificationTimeEntryRejectedTitle;

  /// No description provided for @notificationTimeEntryRejectedBody.
  ///
  /// In en, this message translates to:
  /// **'Your hours for {date} were sent back: {note}'**
  String notificationTimeEntryRejectedBody(String date, String note);

  /// No description provided for @notificationAbsenceApprovedTitle.
  ///
  /// In en, this message translates to:
  /// **'Time off approved'**
  String get notificationAbsenceApprovedTitle;

  /// No description provided for @notificationAbsenceApprovedBody.
  ///
  /// In en, this message translates to:
  /// **'Your time off from {startDate} to {endDate} was approved.'**
  String notificationAbsenceApprovedBody(String startDate, String endDate);

  /// No description provided for @notificationAbsenceRefusedTitle.
  ///
  /// In en, this message translates to:
  /// **'Time off refused'**
  String get notificationAbsenceRefusedTitle;

  /// No description provided for @notificationAbsenceRefusedBody.
  ///
  /// In en, this message translates to:
  /// **'Your time off from {startDate} to {endDate} was refused: {note}'**
  String notificationAbsenceRefusedBody(
    String startDate,
    String endDate,
    String note,
  );

  /// No description provided for @notificationAbsenceRefusedBodyNoReason.
  ///
  /// In en, this message translates to:
  /// **'Your time off from {startDate} to {endDate} was refused.'**
  String notificationAbsenceRefusedBodyNoReason(
    String startDate,
    String endDate,
  );

  /// No description provided for @notificationVehicleExpenseSubmittedTitle.
  ///
  /// In en, this message translates to:
  /// **'Cost to review'**
  String get notificationVehicleExpenseSubmittedTitle;

  /// No description provided for @notificationVehicleExpenseSubmittedBody.
  ///
  /// In en, this message translates to:
  /// **'{vehicleName} ({date}) is waiting for review.'**
  String notificationVehicleExpenseSubmittedBody(
    String vehicleName,
    String date,
  );

  /// No description provided for @notificationVehicleExpenseSubmittedBulkTitle.
  ///
  /// In en, this message translates to:
  /// **'Costs to review'**
  String get notificationVehicleExpenseSubmittedBulkTitle;

  /// No description provided for @notificationVehicleExpenseSubmittedBulkBody.
  ///
  /// In en, this message translates to:
  /// **'{count} costs are waiting for review.'**
  String notificationVehicleExpenseSubmittedBulkBody(int count);

  /// No description provided for @notificationVehicleExpenseRejectedTitle.
  ///
  /// In en, this message translates to:
  /// **'Cost sent back'**
  String get notificationVehicleExpenseRejectedTitle;

  /// No description provided for @notificationVehicleExpenseRejectedBody.
  ///
  /// In en, this message translates to:
  /// **'{vehicleName} ({date}) was sent back: {note}'**
  String notificationVehicleExpenseRejectedBody(
    String vehicleName,
    String date,
    String note,
  );

  /// No description provided for @notificationAbsenceRequestedTitle.
  ///
  /// In en, this message translates to:
  /// **'Time off requested'**
  String get notificationAbsenceRequestedTitle;

  /// No description provided for @notificationAbsenceRequestedBody.
  ///
  /// In en, this message translates to:
  /// **'{employeeName} asked for time off, from {startDate} to {endDate}.'**
  String notificationAbsenceRequestedBody(
    String employeeName,
    String startDate,
    String endDate,
  );

  /// No description provided for @notificationDocumentRetentionEndedTitle.
  ///
  /// In en, this message translates to:
  /// **'Document retention period ended'**
  String get notificationDocumentRetentionEndedTitle;

  /// No description provided for @notificationDocumentRetentionEndedBody.
  ///
  /// In en, this message translates to:
  /// **'{fileName} no longer has to be kept (was until {retainUntil}). Delete it yourself if it is no longer needed.'**
  String notificationDocumentRetentionEndedBody(
    String fileName,
    String retainUntil,
  );

  /// No description provided for @notificationDocumentRetentionEndedBodyWithOwner.
  ///
  /// In en, this message translates to:
  /// **'{fileName} — {ownerName} no longer has to be kept (was until {retainUntil}). Delete it yourself if it is no longer needed.'**
  String notificationDocumentRetentionEndedBodyWithOwner(
    String fileName,
    String ownerName,
    String retainUntil,
  );

  /// No description provided for @notificationTypeDirectMessage.
  ///
  /// In en, this message translates to:
  /// **'Direct message'**
  String get notificationTypeDirectMessage;

  /// No description provided for @notificationTypeDocumentExpiring.
  ///
  /// In en, this message translates to:
  /// **'Document expiring'**
  String get notificationTypeDocumentExpiring;

  /// No description provided for @notificationTypeTaskAssigned.
  ///
  /// In en, this message translates to:
  /// **'Task assigned'**
  String get notificationTypeTaskAssigned;

  /// No description provided for @notificationTypeDefectAssigned.
  ///
  /// In en, this message translates to:
  /// **'Defect assigned'**
  String get notificationTypeDefectAssigned;

  /// No description provided for @notificationTypeWorkItemDue.
  ///
  /// In en, this message translates to:
  /// **'Work due'**
  String get notificationTypeWorkItemDue;

  /// No description provided for @notificationTypeShiftAutoClosed.
  ///
  /// In en, this message translates to:
  /// **'Shift auto-closed'**
  String get notificationTypeShiftAutoClosed;

  /// No description provided for @notificationTypeBulletinPosted.
  ///
  /// In en, this message translates to:
  /// **'Bulletin post'**
  String get notificationTypeBulletinPosted;

  /// No description provided for @notificationTypeAbsenceEditProposed.
  ///
  /// In en, this message translates to:
  /// **'Leave change'**
  String get notificationTypeAbsenceEditProposed;

  /// No description provided for @notificationTypeWeeklyReportDue.
  ///
  /// In en, this message translates to:
  /// **'Weekly report due'**
  String get notificationTypeWeeklyReportDue;

  /// No description provided for @notificationTypeEmployeeClockedIn.
  ///
  /// In en, this message translates to:
  /// **'Clocked in'**
  String get notificationTypeEmployeeClockedIn;

  /// No description provided for @notificationTypeEmployeeClockedOut.
  ///
  /// In en, this message translates to:
  /// **'Clocked out'**
  String get notificationTypeEmployeeClockedOut;

  /// No description provided for @notificationTypeUnassignedProjectClockIn.
  ///
  /// In en, this message translates to:
  /// **'Unassigned clock-in'**
  String get notificationTypeUnassignedProjectClockIn;

  /// No description provided for @notificationTypeDefectReported.
  ///
  /// In en, this message translates to:
  /// **'Defect reported'**
  String get notificationTypeDefectReported;

  /// No description provided for @notificationTypeVehicleExpenseRejected.
  ///
  /// In en, this message translates to:
  /// **'Cost sent back'**
  String get notificationTypeVehicleExpenseRejected;

  /// No description provided for @notificationTypeVehicleExpenseSubmitted.
  ///
  /// In en, this message translates to:
  /// **'Cost to review'**
  String get notificationTypeVehicleExpenseSubmitted;

  /// No description provided for @notificationTypeTimeEntryRejected.
  ///
  /// In en, this message translates to:
  /// **'Hours sent back'**
  String get notificationTypeTimeEntryRejected;

  /// No description provided for @notificationTypeMaterialLowStock.
  ///
  /// In en, this message translates to:
  /// **'Low stock'**
  String get notificationTypeMaterialLowStock;

  /// No description provided for @notificationTypeAbsenceDecided.
  ///
  /// In en, this message translates to:
  /// **'Time off decision'**
  String get notificationTypeAbsenceDecided;

  /// No description provided for @notificationTypeAbsenceRequested.
  ///
  /// In en, this message translates to:
  /// **'Leave requested'**
  String get notificationTypeAbsenceRequested;

  /// No description provided for @notificationTypeDocumentRetentionEnded.
  ///
  /// In en, this message translates to:
  /// **'Document retention ended'**
  String get notificationTypeDocumentRetentionEnded;

  /// No description provided for @announceTitle.
  ///
  /// In en, this message translates to:
  /// **'Send an announcement'**
  String get announceTitle;

  /// No description provided for @announceSubject.
  ///
  /// In en, this message translates to:
  /// **'Subject'**
  String get announceSubject;

  /// No description provided for @announceMessage.
  ///
  /// In en, this message translates to:
  /// **'Message'**
  String get announceMessage;

  /// No description provided for @announceAudienceRole.
  ///
  /// In en, this message translates to:
  /// **'Role'**
  String get announceAudienceRole;

  /// No description provided for @announceEveryRole.
  ///
  /// In en, this message translates to:
  /// **'Every role'**
  String get announceEveryRole;

  /// No description provided for @announceAudienceProject.
  ///
  /// In en, this message translates to:
  /// **'Project'**
  String get announceAudienceProject;

  /// No description provided for @announceEveryProject.
  ///
  /// In en, this message translates to:
  /// **'Every project'**
  String get announceEveryProject;

  /// No description provided for @announceAudienceGroup.
  ///
  /// In en, this message translates to:
  /// **'Group'**
  String get announceAudienceGroup;

  /// No description provided for @announceEveryGroup.
  ///
  /// In en, this message translates to:
  /// **'Every group'**
  String get announceEveryGroup;

  /// No description provided for @announceRequiresAcknowledgment.
  ///
  /// In en, this message translates to:
  /// **'Require confirmation before recipients can do anything else'**
  String get announceRequiresAcknowledgment;

  /// No description provided for @announceHint.
  ///
  /// In en, this message translates to:
  /// **'A phone notification cannot be recalled — the audience is the one thing worth checking twice.'**
  String get announceHint;

  /// No description provided for @announceSend.
  ///
  /// In en, this message translates to:
  /// **'Send'**
  String get announceSend;

  /// No description provided for @announceSent.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, =0{Sent to nobody — nobody matched.} =1{Sent to 1 person.} other{Sent to {count} people.}}'**
  String announceSent(int count);

  /// No description provided for @notificationsDisabled.
  ///
  /// In en, this message translates to:
  /// **'Notifications are turned off for this app.'**
  String get notificationsDisabled;

  /// No description provided for @notificationsNotConfigured.
  ///
  /// In en, this message translates to:
  /// **'Push notifications are not configured in this build.'**
  String get notificationsNotConfigured;

  /// No description provided for @notificationsNotConfiguredBody.
  ///
  /// In en, this message translates to:
  /// **'Push delivery is not configured in this build. Notifications are still listed here.'**
  String get notificationsNotConfiguredBody;

  /// No description provided for @notificationsBlockedBody.
  ///
  /// In en, this message translates to:
  /// **'Push notifications are turned off for this app. You can still read them here.'**
  String get notificationsBlockedBody;

  /// No description provided for @notificationsOpenSettings.
  ///
  /// In en, this message translates to:
  /// **'Open app settings'**
  String get notificationsOpenSettings;

  /// No description provided for @notificationsTokenFailed.
  ///
  /// In en, this message translates to:
  /// **'Could not obtain a device token.'**
  String get notificationsTokenFailed;

  /// No description provided for @notificationsFirebaseFailed.
  ///
  /// In en, this message translates to:
  /// **'Firebase messaging failed.'**
  String get notificationsFirebaseFailed;

  /// No description provided for @locationSharingOn.
  ///
  /// In en, this message translates to:
  /// **'Location sharing is on'**
  String get locationSharingOn;

  /// No description provided for @locationSharingOnBody.
  ///
  /// In en, this message translates to:
  /// **'Your position is sent to the office every minute while you are on shift.'**
  String get locationSharingOnBody;

  /// No description provided for @locationOffShift.
  ///
  /// In en, this message translates to:
  /// **'Location sharing is off'**
  String get locationOffShift;

  /// No description provided for @locationOffShiftBody.
  ///
  /// In en, this message translates to:
  /// **'Your position is shared with the office only while you are clocked in to a shift.'**
  String get locationOffShiftBody;

  /// No description provided for @locationStarting.
  ///
  /// In en, this message translates to:
  /// **'Starting location sharing…'**
  String get locationStarting;

  /// No description provided for @locationProblem.
  ///
  /// In en, this message translates to:
  /// **'Location sharing has a problem'**
  String get locationProblem;

  /// No description provided for @locationNotShared.
  ///
  /// In en, this message translates to:
  /// **'Your position is not being shared with the office.'**
  String get locationNotShared;

  /// No description provided for @locationServicesOff.
  ///
  /// In en, this message translates to:
  /// **'Location services are switched off'**
  String get locationServicesOff;

  /// No description provided for @locationPermissionDenied.
  ///
  /// In en, this message translates to:
  /// **'Location permission not granted'**
  String get locationPermissionDenied;

  /// No description provided for @locationPermissionBlocked.
  ///
  /// In en, this message translates to:
  /// **'Location permission is blocked'**
  String get locationPermissionBlocked;

  /// No description provided for @locationAllow.
  ///
  /// In en, this message translates to:
  /// **'Allow location'**
  String get locationAllow;

  /// No description provided for @locationOpenSettings.
  ///
  /// In en, this message translates to:
  /// **'Open location settings'**
  String get locationOpenSettings;

  /// No description provided for @locationNoFix.
  ///
  /// In en, this message translates to:
  /// **'No GPS fix yet.'**
  String get locationNoFix;

  /// No description provided for @locationReadFailed.
  ///
  /// In en, this message translates to:
  /// **'Could not read the device location.'**
  String get locationReadFailed;

  /// No description provided for @locationQueued.
  ///
  /// In en, this message translates to:
  /// **'Queued — {reason}'**
  String locationQueued(String reason);

  /// No description provided for @locationServiceNotificationTitle.
  ///
  /// In en, this message translates to:
  /// **'Sharing your location'**
  String get locationServiceNotificationTitle;

  /// No description provided for @locationServiceNotificationBody.
  ///
  /// In en, this message translates to:
  /// **'The office can see which site you are on. Sign out to stop.'**
  String get locationServiceNotificationBody;

  /// No description provided for @locationServiceChannelName.
  ///
  /// In en, this message translates to:
  /// **'Location sharing'**
  String get locationServiceChannelName;

  /// No description provided for @locationPending.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, =0{Everything sent} one{{count} reading waiting to be sent} other{{count} readings waiting to be sent}}'**
  String locationPending(int count);

  /// No description provided for @locationLastSent.
  ///
  /// In en, this message translates to:
  /// **'Last sent {when}.'**
  String locationLastSent(String when);

  /// No description provided for @locationOpenAppSettings.
  ///
  /// In en, this message translates to:
  /// **'Open app settings'**
  String get locationOpenAppSettings;

  /// No description provided for @roleSuperAdmin.
  ///
  /// In en, this message translates to:
  /// **'Super Admin'**
  String get roleSuperAdmin;

  /// No description provided for @roleAdmin.
  ///
  /// In en, this message translates to:
  /// **'Admin'**
  String get roleAdmin;

  /// No description provided for @roleProjectManager.
  ///
  /// In en, this message translates to:
  /// **'Project Manager'**
  String get roleProjectManager;

  /// No description provided for @roleForeman.
  ///
  /// In en, this message translates to:
  /// **'Foreman'**
  String get roleForeman;

  /// No description provided for @roleWorker.
  ///
  /// In en, this message translates to:
  /// **'Worker'**
  String get roleWorker;

  /// No description provided for @relativeNever.
  ///
  /// In en, this message translates to:
  /// **'never'**
  String get relativeNever;

  /// No description provided for @relativeJustNow.
  ///
  /// In en, this message translates to:
  /// **'just now'**
  String get relativeJustNow;

  /// No description provided for @relativeMinutes.
  ///
  /// In en, this message translates to:
  /// **'{count} min ago'**
  String relativeMinutes(int count);

  /// No description provided for @relativeHours.
  ///
  /// In en, this message translates to:
  /// **'{count} h ago'**
  String relativeHours(int count);

  /// No description provided for @relativeDays.
  ///
  /// In en, this message translates to:
  /// **'{count} d ago'**
  String relativeDays(int count);

  /// No description provided for @employeeStatusActive.
  ///
  /// In en, this message translates to:
  /// **'Active'**
  String get employeeStatusActive;

  /// No description provided for @employeeStatusOnLeave.
  ///
  /// In en, this message translates to:
  /// **'On leave'**
  String get employeeStatusOnLeave;

  /// No description provided for @employeeStatusSuspended.
  ///
  /// In en, this message translates to:
  /// **'Suspended'**
  String get employeeStatusSuspended;

  /// No description provided for @employeeStatusTerminated.
  ///
  /// In en, this message translates to:
  /// **'Terminated'**
  String get employeeStatusTerminated;

  /// No description provided for @projectStatusPlanned.
  ///
  /// In en, this message translates to:
  /// **'Planned'**
  String get projectStatusPlanned;

  /// No description provided for @projectStatusActive.
  ///
  /// In en, this message translates to:
  /// **'Active'**
  String get projectStatusActive;

  /// No description provided for @projectStatusOnHold.
  ///
  /// In en, this message translates to:
  /// **'On hold'**
  String get projectStatusOnHold;

  /// No description provided for @projectStatusCompleted.
  ///
  /// In en, this message translates to:
  /// **'Completed'**
  String get projectStatusCompleted;

  /// No description provided for @projectStatusCancelled.
  ///
  /// In en, this message translates to:
  /// **'Cancelled'**
  String get projectStatusCancelled;

  /// No description provided for @vehicleStatusAvailable.
  ///
  /// In en, this message translates to:
  /// **'Available'**
  String get vehicleStatusAvailable;

  /// No description provided for @vehicleStatusAssigned.
  ///
  /// In en, this message translates to:
  /// **'Assigned'**
  String get vehicleStatusAssigned;

  /// No description provided for @vehicleStatusInService.
  ///
  /// In en, this message translates to:
  /// **'In service'**
  String get vehicleStatusInService;

  /// No description provided for @vehicleStatusOutOfService.
  ///
  /// In en, this message translates to:
  /// **'Out of service'**
  String get vehicleStatusOutOfService;

  /// No description provided for @vehicleStatusRentedOut.
  ///
  /// In en, this message translates to:
  /// **'Loaned out'**
  String get vehicleStatusRentedOut;

  /// No description provided for @toolStatusAvailable.
  ///
  /// In en, this message translates to:
  /// **'Available'**
  String get toolStatusAvailable;

  /// No description provided for @toolStatusAssigned.
  ///
  /// In en, this message translates to:
  /// **'Assigned'**
  String get toolStatusAssigned;

  /// No description provided for @toolStatusUnderRepair.
  ///
  /// In en, this message translates to:
  /// **'Under repair'**
  String get toolStatusUnderRepair;

  /// No description provided for @toolStatusLost.
  ///
  /// In en, this message translates to:
  /// **'Lost'**
  String get toolStatusLost;

  /// No description provided for @toolStatusRetired.
  ///
  /// In en, this message translates to:
  /// **'Retired'**
  String get toolStatusRetired;

  /// No description provided for @toolStatusRentedOut.
  ///
  /// In en, this message translates to:
  /// **'Loaned out'**
  String get toolStatusRentedOut;

  /// No description provided for @fuelPetrol.
  ///
  /// In en, this message translates to:
  /// **'Petrol'**
  String get fuelPetrol;

  /// No description provided for @fuelDiesel.
  ///
  /// In en, this message translates to:
  /// **'Diesel'**
  String get fuelDiesel;

  /// No description provided for @fuelElectric.
  ///
  /// In en, this message translates to:
  /// **'Electric'**
  String get fuelElectric;

  /// No description provided for @fuelHybrid.
  ///
  /// In en, this message translates to:
  /// **'Hybrid'**
  String get fuelHybrid;

  /// No description provided for @fuelLpg.
  ///
  /// In en, this message translates to:
  /// **'LPG'**
  String get fuelLpg;

  /// No description provided for @notificationTypeEmployeeAssigned.
  ///
  /// In en, this message translates to:
  /// **'Employee assigned'**
  String get notificationTypeEmployeeAssigned;

  /// No description provided for @notificationTypeProjectAssigned.
  ///
  /// In en, this message translates to:
  /// **'Project assigned'**
  String get notificationTypeProjectAssigned;

  /// No description provided for @notificationTypeToolAssigned.
  ///
  /// In en, this message translates to:
  /// **'Tool assigned'**
  String get notificationTypeToolAssigned;

  /// No description provided for @notificationTypeVehicleAssigned.
  ///
  /// In en, this message translates to:
  /// **'Vehicle assigned'**
  String get notificationTypeVehicleAssigned;

  /// No description provided for @notificationTypeAnnouncement.
  ///
  /// In en, this message translates to:
  /// **'Announcement'**
  String get notificationTypeAnnouncement;

  /// No description provided for @settingsLanguage.
  ///
  /// In en, this message translates to:
  /// **'Language'**
  String get settingsLanguage;

  /// No description provided for @settingsLanguageSerbian.
  ///
  /// In en, this message translates to:
  /// **'Srpski'**
  String get settingsLanguageSerbian;

  /// No description provided for @settingsLanguageEnglish.
  ///
  /// In en, this message translates to:
  /// **'English'**
  String get settingsLanguageEnglish;

  /// No description provided for @navTimeEntries.
  ///
  /// In en, this message translates to:
  /// **'Work time'**
  String get navTimeEntries;

  /// No description provided for @shiftTitle.
  ///
  /// In en, this message translates to:
  /// **'My work time'**
  String get shiftTitle;

  /// No description provided for @shiftRunning.
  ///
  /// In en, this message translates to:
  /// **'You are clocked in'**
  String get shiftRunning;

  /// No description provided for @shiftOff.
  ///
  /// In en, this message translates to:
  /// **'You are not clocked in'**
  String get shiftOff;

  /// No description provided for @shiftUnknown.
  ///
  /// In en, this message translates to:
  /// **'Shift status unknown'**
  String get shiftUnknown;

  /// No description provided for @shiftUnknownHint.
  ///
  /// In en, this message translates to:
  /// **'No answer from the server. Whatever you record is sent when there is signal.'**
  String get shiftUnknownHint;

  /// No description provided for @shiftClockOutAnyway.
  ///
  /// In en, this message translates to:
  /// **'Clock out'**
  String get shiftClockOutAnyway;

  /// No description provided for @shiftSince.
  ///
  /// In en, this message translates to:
  /// **'Since {time}'**
  String shiftSince(String time);

  /// No description provided for @shiftElapsed.
  ///
  /// In en, this message translates to:
  /// **'{hours} h {minutes} min'**
  String shiftElapsed(int hours, int minutes);

  /// No description provided for @shiftClockIn.
  ///
  /// In en, this message translates to:
  /// **'Clock in'**
  String get shiftClockIn;

  /// No description provided for @shiftSwipeIn.
  ///
  /// In en, this message translates to:
  /// **'Slide to clock in'**
  String get shiftSwipeIn;

  /// No description provided for @shiftSwipeOut.
  ///
  /// In en, this message translates to:
  /// **'Slide to clock out'**
  String get shiftSwipeOut;

  /// No description provided for @shiftClockOut.
  ///
  /// In en, this message translates to:
  /// **'Clock out'**
  String get shiftClockOut;

  /// No description provided for @shiftWorking.
  ///
  /// In en, this message translates to:
  /// **'Finding your location…'**
  String get shiftWorking;

  /// No description provided for @shiftClockOutTitle.
  ///
  /// In en, this message translates to:
  /// **'End the shift'**
  String get shiftClockOutTitle;

  /// No description provided for @shiftBreakLabel.
  ///
  /// In en, this message translates to:
  /// **'Unpaid break (minutes)'**
  String get shiftBreakLabel;

  /// No description provided for @shiftBreakHint.
  ///
  /// In en, this message translates to:
  /// **'Leave at 0 if you did not take one.'**
  String get shiftBreakHint;

  /// No description provided for @shiftProject.
  ///
  /// In en, this message translates to:
  /// **'Site'**
  String get shiftProject;

  /// No description provided for @shiftNoProject.
  ///
  /// In en, this message translates to:
  /// **'No site'**
  String get shiftNoProject;

  /// No description provided for @shiftWorkType.
  ///
  /// In en, this message translates to:
  /// **'Type of work'**
  String get shiftWorkType;

  /// No description provided for @shiftConfirm.
  ///
  /// In en, this message translates to:
  /// **'Confirm'**
  String get shiftConfirm;

  /// No description provided for @shiftHistory.
  ///
  /// In en, this message translates to:
  /// **'Recent entries'**
  String get shiftHistory;

  /// No description provided for @shiftHistoryEmpty.
  ///
  /// In en, this message translates to:
  /// **'No hours recorded yet.'**
  String get shiftHistoryEmpty;

  /// No description provided for @shiftWorked.
  ///
  /// In en, this message translates to:
  /// **'Worked'**
  String get shiftWorked;

  /// No description provided for @shiftBreak.
  ///
  /// In en, this message translates to:
  /// **'Break'**
  String get shiftBreak;

  /// No description provided for @shiftBreakMinutes.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, =0{No break} one{{count} minute} few{{count} minutes} other{{count} minutes}}'**
  String shiftBreakMinutes(int count);

  /// No description provided for @shiftSentBack.
  ///
  /// In en, this message translates to:
  /// **'Sent back: {reason}'**
  String shiftSentBack(String reason);

  /// No description provided for @shiftNotAnEmployee.
  ///
  /// In en, this message translates to:
  /// **'This account is not linked to an employee, so it cannot record work time.'**
  String get shiftNotAnEmployee;

  /// No description provided for @shiftAutoClosed.
  ///
  /// In en, this message translates to:
  /// **'Auto-closed'**
  String get shiftAutoClosed;

  /// No description provided for @shiftLocationMismatch.
  ///
  /// In en, this message translates to:
  /// **'Clocked in away from the site'**
  String get shiftLocationMismatch;

  /// No description provided for @shiftTimeMismatch.
  ///
  /// In en, this message translates to:
  /// **'Clocked in outside the expected shift time'**
  String get shiftTimeMismatch;

  /// No description provided for @timeEntryStatusInProgress.
  ///
  /// In en, this message translates to:
  /// **'Running'**
  String get timeEntryStatusInProgress;

  /// No description provided for @timeEntryStatusSubmitted.
  ///
  /// In en, this message translates to:
  /// **'Awaiting review'**
  String get timeEntryStatusSubmitted;

  /// No description provided for @timeEntryStatusApproved.
  ///
  /// In en, this message translates to:
  /// **'Approved'**
  String get timeEntryStatusApproved;

  /// No description provided for @timeEntryStatusRejected.
  ///
  /// In en, this message translates to:
  /// **'Sent back'**
  String get timeEntryStatusRejected;

  /// No description provided for @workTypeRegular.
  ///
  /// In en, this message translates to:
  /// **'Regular'**
  String get workTypeRegular;

  /// No description provided for @workTypeOvertime.
  ///
  /// In en, this message translates to:
  /// **'Overtime'**
  String get workTypeOvertime;

  /// No description provided for @workTypeWeekend.
  ///
  /// In en, this message translates to:
  /// **'Weekend'**
  String get workTypeWeekend;

  /// No description provided for @workTypePublicHoliday.
  ///
  /// In en, this message translates to:
  /// **'Public holiday'**
  String get workTypePublicHoliday;

  /// No description provided for @workTypeTravel.
  ///
  /// In en, this message translates to:
  /// **'Travel'**
  String get workTypeTravel;

  /// No description provided for @attachmentsTitle.
  ///
  /// In en, this message translates to:
  /// **'Documents'**
  String get attachmentsTitle;

  /// No description provided for @attachmentsEmpty.
  ///
  /// In en, this message translates to:
  /// **'No documents on this record.'**
  String get attachmentsEmpty;

  /// No description provided for @attachmentsExpired.
  ///
  /// In en, this message translates to:
  /// **'Expired'**
  String get attachmentsExpired;

  /// No description provided for @attachmentsExpiresOn.
  ///
  /// In en, this message translates to:
  /// **'Valid until {date}'**
  String attachmentsExpiresOn(String date);

  /// No description provided for @attachmentsOpenFailed.
  ///
  /// In en, this message translates to:
  /// **'The file could not be opened.'**
  String get attachmentsOpenFailed;

  /// No description provided for @attachmentsAddPhoto.
  ///
  /// In en, this message translates to:
  /// **'Add a photo'**
  String get attachmentsAddPhoto;

  /// No description provided for @attachmentsTakePhoto.
  ///
  /// In en, this message translates to:
  /// **'Take a photo'**
  String get attachmentsTakePhoto;

  /// No description provided for @attachmentsFromGallery.
  ///
  /// In en, this message translates to:
  /// **'Choose from gallery'**
  String get attachmentsFromGallery;

  /// No description provided for @attachmentsPhotoNote.
  ///
  /// In en, this message translates to:
  /// **'Note (optional)'**
  String get attachmentsPhotoNote;

  /// No description provided for @attachmentsUploading.
  ///
  /// In en, this message translates to:
  /// **'Uploading…'**
  String get attachmentsUploading;

  /// No description provided for @attachmentsUploaded.
  ///
  /// In en, this message translates to:
  /// **'Photo added.'**
  String get attachmentsUploaded;

  /// No description provided for @attachmentsTooLarge.
  ///
  /// In en, this message translates to:
  /// **'The photo is larger than the {limit} MB limit.'**
  String attachmentsTooLarge(int limit);

  /// No description provided for @attachmentsNotAnImage.
  ///
  /// In en, this message translates to:
  /// **'Only a document or image can be attached.'**
  String get attachmentsNotAnImage;

  /// No description provided for @attachmentsAddDocument.
  ///
  /// In en, this message translates to:
  /// **'Add a document'**
  String get attachmentsAddDocument;

  /// No description provided for @attachmentsPickFile.
  ///
  /// In en, this message translates to:
  /// **'Choose a file'**
  String get attachmentsPickFile;

  /// No description provided for @attachmentsChangeFile.
  ///
  /// In en, this message translates to:
  /// **'Choose a different file'**
  String get attachmentsChangeFile;

  /// No description provided for @attachmentsCategory.
  ///
  /// In en, this message translates to:
  /// **'Category'**
  String get attachmentsCategory;

  /// No description provided for @attachmentsDescription.
  ///
  /// In en, this message translates to:
  /// **'Description (optional)'**
  String get attachmentsDescription;

  /// No description provided for @attachmentsExpiryDate.
  ///
  /// In en, this message translates to:
  /// **'Expiry date (optional)'**
  String get attachmentsExpiryDate;

  /// No description provided for @attachmentsRetainUntil.
  ///
  /// In en, this message translates to:
  /// **'Retain until (optional)'**
  String get attachmentsRetainUntil;

  /// No description provided for @attachmentsSaved.
  ///
  /// In en, this message translates to:
  /// **'Document added.'**
  String get attachmentsSaved;

  /// No description provided for @attachmentsDeleteTitle.
  ///
  /// In en, this message translates to:
  /// **'Delete this document?'**
  String get attachmentsDeleteTitle;

  /// No description provided for @attachmentsDeleteBody.
  ///
  /// In en, this message translates to:
  /// **'{name} will be removed. This cannot be undone.'**
  String attachmentsDeleteBody(String name);

  /// No description provided for @attachmentsRetainedCannotDelete.
  ///
  /// In en, this message translates to:
  /// **'Kept until {date} — cannot be deleted yet.'**
  String attachmentsRetainedCannotDelete(String date);

  /// No description provided for @attachmentsOpen.
  ///
  /// In en, this message translates to:
  /// **'Open'**
  String get attachmentsOpen;

  /// No description provided for @attachmentsOpeningExternally.
  ///
  /// In en, this message translates to:
  /// **'Opening in another app…'**
  String get attachmentsOpeningExternally;

  /// No description provided for @attachmentsOpenExternalFailed.
  ///
  /// In en, this message translates to:
  /// **'No app on this phone can open this file type.'**
  String get attachmentsOpenExternalFailed;

  /// No description provided for @attachmentCategoryContract.
  ///
  /// In en, this message translates to:
  /// **'Contract'**
  String get attachmentCategoryContract;

  /// No description provided for @attachmentCategoryCertificate.
  ///
  /// In en, this message translates to:
  /// **'Certificate'**
  String get attachmentCategoryCertificate;

  /// No description provided for @attachmentCategoryMedicalCheck.
  ///
  /// In en, this message translates to:
  /// **'Medical check'**
  String get attachmentCategoryMedicalCheck;

  /// No description provided for @attachmentCategoryLicence.
  ///
  /// In en, this message translates to:
  /// **'Licence'**
  String get attachmentCategoryLicence;

  /// No description provided for @attachmentCategoryInsurance.
  ///
  /// In en, this message translates to:
  /// **'Insurance'**
  String get attachmentCategoryInsurance;

  /// No description provided for @attachmentCategorySiteDocument.
  ///
  /// In en, this message translates to:
  /// **'Site document'**
  String get attachmentCategorySiteDocument;

  /// No description provided for @attachmentCategoryPhoto.
  ///
  /// In en, this message translates to:
  /// **'Photo'**
  String get attachmentCategoryPhoto;

  /// No description provided for @attachmentCategoryIdentity.
  ///
  /// In en, this message translates to:
  /// **'ID or passport'**
  String get attachmentCategoryIdentity;

  /// No description provided for @attachmentCategoryVisa.
  ///
  /// In en, this message translates to:
  /// **'Visa or permit'**
  String get attachmentCategoryVisa;

  /// No description provided for @attachmentCategoryDiploma.
  ///
  /// In en, this message translates to:
  /// **'Diploma'**
  String get attachmentCategoryDiploma;

  /// No description provided for @attachmentCategoryOther.
  ///
  /// In en, this message translates to:
  /// **'Other'**
  String get attachmentCategoryOther;

  /// No description provided for @navWorkItems.
  ///
  /// In en, this message translates to:
  /// **'My work'**
  String get navWorkItems;

  /// No description provided for @workItemsEmpty.
  ///
  /// In en, this message translates to:
  /// **'Nothing on your list.'**
  String get workItemsEmpty;

  /// No description provided for @shiftPickSiteTitle.
  ///
  /// In en, this message translates to:
  /// **'Which site are you on?'**
  String get shiftPickSiteTitle;

  /// No description provided for @shiftPickSiteHint.
  ///
  /// In en, this message translates to:
  /// **'You are posted to more than one site today. Choose where you are working.'**
  String get shiftPickSiteHint;

  /// No description provided for @workItemsSearchHint.
  ///
  /// In en, this message translates to:
  /// **'Title, description…'**
  String get workItemsSearchHint;

  /// No description provided for @notificationBulletinPostedTitle.
  ///
  /// In en, this message translates to:
  /// **'New notice on the bulletin board'**
  String get notificationBulletinPostedTitle;

  /// No description provided for @workItemsIncludeFinished.
  ///
  /// In en, this message translates to:
  /// **'Include finished'**
  String get workItemsIncludeFinished;

  /// No description provided for @workItemsDue.
  ///
  /// In en, this message translates to:
  /// **'Due {date}'**
  String workItemsDue(String date);

  /// No description provided for @workItemsOverdue.
  ///
  /// In en, this message translates to:
  /// **'Overdue'**
  String get workItemsOverdue;

  /// No description provided for @workItemsConfirmMoveTitle.
  ///
  /// In en, this message translates to:
  /// **'Change the status?'**
  String get workItemsConfirmMoveTitle;

  /// No description provided for @workItemsConfirmMove.
  ///
  /// In en, this message translates to:
  /// **'Mark \"{title}\" as {status}?'**
  String workItemsConfirmMove(String title, String status);

  /// No description provided for @workItemsNoDueDate.
  ///
  /// In en, this message translates to:
  /// **'No deadline'**
  String get workItemsNoDueDate;

  /// No description provided for @workItemsNoProject.
  ///
  /// In en, this message translates to:
  /// **'No site'**
  String get workItemsNoProject;

  /// No description provided for @workItemsReportDefect.
  ///
  /// In en, this message translates to:
  /// **'Report a defect'**
  String get workItemsReportDefect;

  /// No description provided for @workItemsDefectTitle.
  ///
  /// In en, this message translates to:
  /// **'What is wrong'**
  String get workItemsDefectTitle;

  /// No description provided for @workItemsDefectDescription.
  ///
  /// In en, this message translates to:
  /// **'Details (optional)'**
  String get workItemsDefectDescription;

  /// No description provided for @workItemsDefectSend.
  ///
  /// In en, this message translates to:
  /// **'Report'**
  String get workItemsDefectSend;

  /// No description provided for @workItemsDefectSent.
  ///
  /// In en, this message translates to:
  /// **'Defect reported.'**
  String get workItemsDefectSent;

  /// No description provided for @workItemsDefectNeedsTitle.
  ///
  /// In en, this message translates to:
  /// **'Describe the problem in a few words.'**
  String get workItemsDefectNeedsTitle;

  /// No description provided for @workItemsPhotoCount.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, =0{No photos} one{{count} photo} other{{count} photos}}'**
  String workItemsPhotoCount(int count);

  /// No description provided for @workItemKindTask.
  ///
  /// In en, this message translates to:
  /// **'Task'**
  String get workItemKindTask;

  /// No description provided for @workItemKindDefect.
  ///
  /// In en, this message translates to:
  /// **'Defect'**
  String get workItemKindDefect;

  /// No description provided for @workItemStatusOpen.
  ///
  /// In en, this message translates to:
  /// **'Open'**
  String get workItemStatusOpen;

  /// No description provided for @workItemStatusInProgress.
  ///
  /// In en, this message translates to:
  /// **'In progress'**
  String get workItemStatusInProgress;

  /// No description provided for @workItemStatusResolved.
  ///
  /// In en, this message translates to:
  /// **'Done, to check'**
  String get workItemStatusResolved;

  /// No description provided for @workItemStatusClosed.
  ///
  /// In en, this message translates to:
  /// **'Closed'**
  String get workItemStatusClosed;

  /// No description provided for @workItemStatusCancelled.
  ///
  /// In en, this message translates to:
  /// **'Cancelled'**
  String get workItemStatusCancelled;

  /// No description provided for @workItemPriorityLow.
  ///
  /// In en, this message translates to:
  /// **'Low'**
  String get workItemPriorityLow;

  /// No description provided for @workItemPriorityNormal.
  ///
  /// In en, this message translates to:
  /// **'Normal'**
  String get workItemPriorityNormal;

  /// No description provided for @workItemPriorityHigh.
  ///
  /// In en, this message translates to:
  /// **'High'**
  String get workItemPriorityHigh;

  /// No description provided for @workItemPriorityUrgent.
  ///
  /// In en, this message translates to:
  /// **'Urgent'**
  String get workItemPriorityUrgent;

  /// No description provided for @navSchedule.
  ///
  /// In en, this message translates to:
  /// **'My schedule'**
  String get navSchedule;

  /// No description provided for @navAbsences.
  ///
  /// In en, this message translates to:
  /// **'Time off'**
  String get navAbsences;

  /// No description provided for @projectOpenInMaps.
  ///
  /// In en, this message translates to:
  /// **'Open in maps'**
  String get projectOpenInMaps;

  /// No description provided for @projectOpenInMapsFailed.
  ///
  /// In en, this message translates to:
  /// **'No maps application could be opened.'**
  String get projectOpenInMapsFailed;

  /// No description provided for @navArticleOrders.
  ///
  /// In en, this message translates to:
  /// **'Orders'**
  String get navArticleOrders;

  /// No description provided for @navRefunds.
  ///
  /// In en, this message translates to:
  /// **'Refunds'**
  String get navRefunds;

  /// No description provided for @refundsNew.
  ///
  /// In en, this message translates to:
  /// **'Ask to be paid back'**
  String get refundsNew;

  /// No description provided for @refundsEmpty.
  ///
  /// In en, this message translates to:
  /// **'Nothing here.'**
  String get refundsEmpty;

  /// No description provided for @refundAmount.
  ///
  /// In en, this message translates to:
  /// **'Amount'**
  String get refundAmount;

  /// No description provided for @refundCurrency.
  ///
  /// In en, this message translates to:
  /// **'Currency'**
  String get refundCurrency;

  /// No description provided for @refundExpenseDate.
  ///
  /// In en, this message translates to:
  /// **'Day it was spent'**
  String get refundExpenseDate;

  /// No description provided for @refundReason.
  ///
  /// In en, this message translates to:
  /// **'Why should the firm pay it back?'**
  String get refundReason;

  /// No description provided for @refundReasonHint.
  ///
  /// In en, this message translates to:
  /// **'Required. Say what it was for.'**
  String get refundReasonHint;

  /// No description provided for @refundAttachReceipt.
  ///
  /// In en, this message translates to:
  /// **'Photograph the receipt'**
  String get refundAttachReceipt;

  /// No description provided for @refundSend.
  ///
  /// In en, this message translates to:
  /// **'Send request'**
  String get refundSend;

  /// No description provided for @refundSent.
  ///
  /// In en, this message translates to:
  /// **'Request sent.'**
  String get refundSent;

  /// No description provided for @refundStatusRequested.
  ///
  /// In en, this message translates to:
  /// **'Waiting'**
  String get refundStatusRequested;

  /// No description provided for @refundStatusApproved.
  ///
  /// In en, this message translates to:
  /// **'Approved'**
  String get refundStatusApproved;

  /// No description provided for @refundStatusRejected.
  ///
  /// In en, this message translates to:
  /// **'Declined'**
  String get refundStatusRejected;

  /// No description provided for @refundStatusCancelled.
  ///
  /// In en, this message translates to:
  /// **'Withdrawn'**
  String get refundStatusCancelled;

  /// No description provided for @refundApprove.
  ///
  /// In en, this message translates to:
  /// **'Approve'**
  String get refundApprove;

  /// No description provided for @refundDecline.
  ///
  /// In en, this message translates to:
  /// **'Decline'**
  String get refundDecline;

  /// No description provided for @refundWithdraw.
  ///
  /// In en, this message translates to:
  /// **'Withdraw'**
  String get refundWithdraw;

  /// No description provided for @refundDeclineTitle.
  ///
  /// In en, this message translates to:
  /// **'Decline the request'**
  String get refundDeclineTitle;

  /// No description provided for @refundDeclineReason.
  ///
  /// In en, this message translates to:
  /// **'Reason'**
  String get refundDeclineReason;

  /// No description provided for @refundPaidWith.
  ///
  /// In en, this message translates to:
  /// **'paid with the payroll of {month}'**
  String refundPaidWith(String month);

  /// No description provided for @notificationTypeRefundRequested.
  ///
  /// In en, this message translates to:
  /// **'Request to be paid back'**
  String get notificationTypeRefundRequested;

  /// No description provided for @notificationTypeRefundDecided.
  ///
  /// In en, this message translates to:
  /// **'Refund decision'**
  String get notificationTypeRefundDecided;

  /// No description provided for @articleOrdersNew.
  ///
  /// In en, this message translates to:
  /// **'Ask for articles'**
  String get articleOrdersNew;

  /// No description provided for @articleOrdersEmpty.
  ///
  /// In en, this message translates to:
  /// **'Nothing here.'**
  String get articleOrdersEmpty;

  /// No description provided for @articleOrdersOpenOnly.
  ///
  /// In en, this message translates to:
  /// **'Open only'**
  String get articleOrdersOpenOnly;

  /// No description provided for @articleOrdersAll.
  ///
  /// In en, this message translates to:
  /// **'All'**
  String get articleOrdersAll;

  /// No description provided for @articleOrdersItemName.
  ///
  /// In en, this message translates to:
  /// **'Article'**
  String get articleOrdersItemName;

  /// No description provided for @articleOrdersQuantity.
  ///
  /// In en, this message translates to:
  /// **'Quantity'**
  String get articleOrdersQuantity;

  /// No description provided for @articleOrdersUnit.
  ///
  /// In en, this message translates to:
  /// **'Unit'**
  String get articleOrdersUnit;

  /// No description provided for @articleOrdersItemNote.
  ///
  /// In en, this message translates to:
  /// **'Size, model, other'**
  String get articleOrdersItemNote;

  /// No description provided for @articleOrdersAddItem.
  ///
  /// In en, this message translates to:
  /// **'Add another article'**
  String get articleOrdersAddItem;

  /// No description provided for @articleOrdersRemoveItem.
  ///
  /// In en, this message translates to:
  /// **'Remove'**
  String get articleOrdersRemoveItem;

  /// No description provided for @articleOrdersNote.
  ///
  /// In en, this message translates to:
  /// **'Note'**
  String get articleOrdersNote;

  /// No description provided for @articleOrdersUrgent.
  ///
  /// In en, this message translates to:
  /// **'Urgent'**
  String get articleOrdersUrgent;

  /// No description provided for @articleOrdersSend.
  ///
  /// In en, this message translates to:
  /// **'Send request'**
  String get articleOrdersSend;

  /// No description provided for @articleOrdersSent.
  ///
  /// In en, this message translates to:
  /// **'Request sent.'**
  String get articleOrdersSent;

  /// No description provided for @articleOrderStatusRequested.
  ///
  /// In en, this message translates to:
  /// **'Requested'**
  String get articleOrderStatusRequested;

  /// No description provided for @articleOrderStatusOrdered.
  ///
  /// In en, this message translates to:
  /// **'Ordered'**
  String get articleOrderStatusOrdered;

  /// No description provided for @articleOrderStatusInDelivery.
  ///
  /// In en, this message translates to:
  /// **'In delivery'**
  String get articleOrderStatusInDelivery;

  /// No description provided for @articleOrderStatusDelivered.
  ///
  /// In en, this message translates to:
  /// **'Delivered'**
  String get articleOrderStatusDelivered;

  /// No description provided for @articleOrderStatusRejected.
  ///
  /// In en, this message translates to:
  /// **'Declined'**
  String get articleOrderStatusRejected;

  /// No description provided for @articleOrderStatusCancelled.
  ///
  /// In en, this message translates to:
  /// **'Withdrawn'**
  String get articleOrderStatusCancelled;

  /// No description provided for @articleOrdersActionOrder.
  ///
  /// In en, this message translates to:
  /// **'Mark as ordered'**
  String get articleOrdersActionOrder;

  /// No description provided for @articleOrdersActionShip.
  ///
  /// In en, this message translates to:
  /// **'Mark as in delivery'**
  String get articleOrdersActionShip;

  /// No description provided for @articleOrdersActionReceived.
  ///
  /// In en, this message translates to:
  /// **'I received it'**
  String get articleOrdersActionReceived;

  /// No description provided for @articleOrdersActionDelivered.
  ///
  /// In en, this message translates to:
  /// **'Mark as delivered'**
  String get articleOrdersActionDelivered;

  /// No description provided for @articleOrdersActionDecline.
  ///
  /// In en, this message translates to:
  /// **'Decline'**
  String get articleOrdersActionDecline;

  /// No description provided for @articleOrdersActionWithdraw.
  ///
  /// In en, this message translates to:
  /// **'Withdraw'**
  String get articleOrdersActionWithdraw;

  /// No description provided for @articleOrdersDeclineTitle.
  ///
  /// In en, this message translates to:
  /// **'Decline the request'**
  String get articleOrdersDeclineTitle;

  /// No description provided for @articleOrdersDeclineReason.
  ///
  /// In en, this message translates to:
  /// **'Reason'**
  String get articleOrdersDeclineReason;

  /// No description provided for @notificationTypeArticleOrderRequested.
  ///
  /// In en, this message translates to:
  /// **'Request for articles'**
  String get notificationTypeArticleOrderRequested;

  /// No description provided for @notificationTypeArticleOrderStatusChanged.
  ///
  /// In en, this message translates to:
  /// **'Request for articles changed'**
  String get notificationTypeArticleOrderStatusChanged;

  /// No description provided for @navWeeklyReports.
  ///
  /// In en, this message translates to:
  /// **'Weekly reports'**
  String get navWeeklyReports;

  /// No description provided for @navMyHousing.
  ///
  /// In en, this message translates to:
  /// **'My housing'**
  String get navMyHousing;

  /// No description provided for @requestsSection.
  ///
  /// In en, this message translates to:
  /// **'Requests from the office'**
  String get requestsSection;

  /// No description provided for @requestTitle.
  ///
  /// In en, this message translates to:
  /// **'Request'**
  String get requestTitle;

  /// No description provided for @requestStatusOpen.
  ///
  /// In en, this message translates to:
  /// **'Waiting for you'**
  String get requestStatusOpen;

  /// No description provided for @requestStatusOverdue.
  ///
  /// In en, this message translates to:
  /// **'Overdue'**
  String get requestStatusOverdue;

  /// No description provided for @requestStatusSubmitted.
  ///
  /// In en, this message translates to:
  /// **'Sent, waiting to be checked'**
  String get requestStatusSubmitted;

  /// No description provided for @requestStatusAccepted.
  ///
  /// In en, this message translates to:
  /// **'Accepted'**
  String get requestStatusAccepted;

  /// No description provided for @requestStatusReturned.
  ///
  /// In en, this message translates to:
  /// **'Sent back, please send again'**
  String get requestStatusReturned;

  /// No description provided for @requestStatusCancelled.
  ///
  /// In en, this message translates to:
  /// **'Withdrawn'**
  String get requestStatusCancelled;

  /// No description provided for @requestDue.
  ///
  /// In en, this message translates to:
  /// **'Due {date}'**
  String requestDue(String date);

  /// No description provided for @requestReturnedBecause.
  ///
  /// In en, this message translates to:
  /// **'Why it was sent back'**
  String get requestReturnedBecause;

  /// No description provided for @requestSentFiles.
  ///
  /// In en, this message translates to:
  /// **'What you sent'**
  String get requestSentFiles;

  /// No description provided for @requestSendHint.
  ///
  /// In en, this message translates to:
  /// **'Send the document'**
  String get requestSendHint;

  /// No description provided for @requestSendNew.
  ///
  /// In en, this message translates to:
  /// **'Send a new document'**
  String get requestSendNew;

  /// No description provided for @requestTakePhoto.
  ///
  /// In en, this message translates to:
  /// **'Take a photo'**
  String get requestTakePhoto;

  /// No description provided for @requestFromGallery.
  ///
  /// In en, this message translates to:
  /// **'From gallery'**
  String get requestFromGallery;

  /// No description provided for @requestChooseFile.
  ///
  /// In en, this message translates to:
  /// **'Choose a file'**
  String get requestChooseFile;

  /// No description provided for @requestRemoveFile.
  ///
  /// In en, this message translates to:
  /// **'Remove'**
  String get requestRemoveFile;

  /// No description provided for @requestSend.
  ///
  /// In en, this message translates to:
  /// **'Send'**
  String get requestSend;

  /// No description provided for @requestSent.
  ///
  /// In en, this message translates to:
  /// **'Sent. The office will check it.'**
  String get requestSent;

  /// No description provided for @requestTooManyFiles.
  ///
  /// In en, this message translates to:
  /// **'At most {count} files for one document.'**
  String requestTooManyFiles(int count);

  /// No description provided for @requestHistory.
  ///
  /// In en, this message translates to:
  /// **'History'**
  String get requestHistory;

  /// No description provided for @requestByYou.
  ///
  /// In en, this message translates to:
  /// **'you'**
  String get requestByYou;

  /// No description provided for @requestByOffice.
  ///
  /// In en, this message translates to:
  /// **'the office'**
  String get requestByOffice;

  /// No description provided for @requestEventCreated.
  ///
  /// In en, this message translates to:
  /// **'Requested'**
  String get requestEventCreated;

  /// No description provided for @requestEventSubmitted.
  ///
  /// In en, this message translates to:
  /// **'Sent'**
  String get requestEventSubmitted;

  /// No description provided for @requestEventAccepted.
  ///
  /// In en, this message translates to:
  /// **'Accepted'**
  String get requestEventAccepted;

  /// No description provided for @requestEventReturned.
  ///
  /// In en, this message translates to:
  /// **'Sent back'**
  String get requestEventReturned;

  /// No description provided for @requestEventCancelled.
  ///
  /// In en, this message translates to:
  /// **'Withdrawn'**
  String get requestEventCancelled;

  /// No description provided for @scanLicenceMissing.
  ///
  /// In en, this message translates to:
  /// **'Checked out. There is no driving licence on your record: please send it to the office.'**
  String get scanLicenceMissing;

  /// No description provided for @scanLicenceExpired.
  ///
  /// In en, this message translates to:
  /// **'Checked out. Your driving licence on record has expired: please send a new one to the office.'**
  String get scanLicenceExpired;

  /// No description provided for @navMyDocuments.
  ///
  /// In en, this message translates to:
  /// **'My documents'**
  String get navMyDocuments;

  /// No description provided for @myDocumentsTitle.
  ///
  /// In en, this message translates to:
  /// **'My documents'**
  String get myDocumentsTitle;

  /// No description provided for @myDocumentsEmpty.
  ///
  /// In en, this message translates to:
  /// **'Nothing has been shared with you yet.'**
  String get myDocumentsEmpty;

  /// No description provided for @myDocumentsPersonal.
  ///
  /// In en, this message translates to:
  /// **'My documents'**
  String get myDocumentsPersonal;

  /// No description provided for @myDocumentsMyVehicle.
  ///
  /// In en, this message translates to:
  /// **'The vehicle assigned to you'**
  String get myDocumentsMyVehicle;

  /// No description provided for @myDocumentsRegistration.
  ///
  /// In en, this message translates to:
  /// **'Registration valid until'**
  String get myDocumentsRegistration;

  /// No description provided for @myDocumentsInspection.
  ///
  /// In en, this message translates to:
  /// **'Technical inspection until'**
  String get myDocumentsInspection;

  /// No description provided for @myDocumentsInsurance.
  ///
  /// In en, this message translates to:
  /// **'Insurance until'**
  String get myDocumentsInsurance;

  /// No description provided for @myDocumentsTolls.
  ///
  /// In en, this message translates to:
  /// **'Vignettes and tolls'**
  String get myDocumentsTolls;

  /// No description provided for @myDocumentsVehicleDocuments.
  ///
  /// In en, this message translates to:
  /// **'Vehicle documents'**
  String get myDocumentsVehicleDocuments;

  /// No description provided for @myDocumentsTollVignette.
  ///
  /// In en, this message translates to:
  /// **'Vignette'**
  String get myDocumentsTollVignette;

  /// No description provided for @myDocumentsTollTunnel.
  ///
  /// In en, this message translates to:
  /// **'Tunnel'**
  String get myDocumentsTollTunnel;

  /// No description provided for @myDocumentsTollPassage.
  ///
  /// In en, this message translates to:
  /// **'Road passage'**
  String get myDocumentsTollPassage;

  /// No description provided for @myDocumentsTollPaid.
  ///
  /// In en, this message translates to:
  /// **'Paid'**
  String get myDocumentsTollPaid;

  /// No description provided for @myDocumentsTollUnpaid.
  ///
  /// In en, this message translates to:
  /// **'Not paid'**
  String get myDocumentsTollUnpaid;

  /// No description provided for @myDocumentsExpiredOn.
  ///
  /// In en, this message translates to:
  /// **'expired {date}'**
  String myDocumentsExpiredOn(String date);

  /// No description provided for @myDocumentsValidUntil.
  ///
  /// In en, this message translates to:
  /// **'valid until {date}'**
  String myDocumentsValidUntil(String date);

  /// No description provided for @myHousingTitle.
  ///
  /// In en, this message translates to:
  /// **'My housing'**
  String get myHousingTitle;

  /// No description provided for @myHousingEmpty.
  ///
  /// In en, this message translates to:
  /// **'You have no housing assigned.'**
  String get myHousingEmpty;

  /// No description provided for @myHousingFloor.
  ///
  /// In en, this message translates to:
  /// **'Floor {floor}'**
  String myHousingFloor(String floor);

  /// No description provided for @myHousingRooms.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, =1{1 room} other{{count} rooms}}'**
  String myHousingRooms(int count);

  /// No description provided for @myHousingStarts.
  ///
  /// In en, this message translates to:
  /// **'Moving in {date}'**
  String myHousingStarts(String date);

  /// No description provided for @myHousingSince.
  ///
  /// In en, this message translates to:
  /// **'Living here since {date}'**
  String myHousingSince(String date);

  /// No description provided for @myHousingUntil.
  ///
  /// In en, this message translates to:
  /// **'Until {date}'**
  String myHousingUntil(String date);

  /// No description provided for @myHousingNotes.
  ///
  /// In en, this message translates to:
  /// **'Keys and house rules'**
  String get myHousingNotes;

  /// No description provided for @myHousingLandlord.
  ///
  /// In en, this message translates to:
  /// **'Landlord'**
  String get myHousingLandlord;

  /// No description provided for @myHousingRoommates.
  ///
  /// In en, this message translates to:
  /// **'Living with you'**
  String get myHousingRoommates;

  /// No description provided for @navBulletin.
  ///
  /// In en, this message translates to:
  /// **'Bulletin board'**
  String get navBulletin;

  /// No description provided for @bulletinTitle.
  ///
  /// In en, this message translates to:
  /// **'Bulletin board'**
  String get bulletinTitle;

  /// No description provided for @bulletinEmpty.
  ///
  /// In en, this message translates to:
  /// **'Nothing posted right now.'**
  String get bulletinEmpty;

  /// No description provided for @bulletinPostedBy.
  ///
  /// In en, this message translates to:
  /// **'Posted by {name}'**
  String bulletinPostedBy(String name);

  /// No description provided for @scheduleTitle.
  ///
  /// In en, this message translates to:
  /// **'My schedule'**
  String get scheduleTitle;

  /// No description provided for @scheduleEmpty.
  ///
  /// In en, this message translates to:
  /// **'Nothing scheduled for the next two weeks.'**
  String get scheduleEmpty;

  /// No description provided for @scheduleToday.
  ///
  /// In en, this message translates to:
  /// **'Today'**
  String get scheduleToday;

  /// No description provided for @scheduleTomorrow.
  ///
  /// In en, this message translates to:
  /// **'Tomorrow'**
  String get scheduleTomorrow;

  /// No description provided for @scheduleContinues.
  ///
  /// In en, this message translates to:
  /// **'Continues'**
  String get scheduleContinues;

  /// No description provided for @scheduleUpcoming.
  ///
  /// In en, this message translates to:
  /// **'Next two weeks'**
  String get scheduleUpcoming;

  /// No description provided for @scheduleDateRange.
  ///
  /// In en, this message translates to:
  /// **'{from} – {to}'**
  String scheduleDateRange(String from, String to);

  /// No description provided for @scheduleAway.
  ///
  /// In en, this message translates to:
  /// **'Away'**
  String get scheduleAway;

  /// No description provided for @scheduleOnSite.
  ///
  /// In en, this message translates to:
  /// **'Posted'**
  String get scheduleOnSite;

  /// No description provided for @scheduleAcknowledge.
  ///
  /// In en, this message translates to:
  /// **'Confirm'**
  String get scheduleAcknowledge;

  /// No description provided for @scheduleAcknowledged.
  ///
  /// In en, this message translates to:
  /// **'Confirmed'**
  String get scheduleAcknowledged;

  /// No description provided for @scheduleAcknowledgeHint.
  ///
  /// In en, this message translates to:
  /// **'Tap Confirm to tell the office you have seen this.'**
  String get scheduleAcknowledgeHint;

  /// No description provided for @scheduleAcknowledgeFailed.
  ///
  /// In en, this message translates to:
  /// **'Could not confirm. Check the connection and try again.'**
  String get scheduleAcknowledgeFailed;

  /// No description provided for @absencesTitle.
  ///
  /// In en, this message translates to:
  /// **'Time off'**
  String get absencesTitle;

  /// No description provided for @absencesEmpty.
  ///
  /// In en, this message translates to:
  /// **'You have not asked for any time off.'**
  String get absencesEmpty;

  /// No description provided for @absencesPendingOnly.
  ///
  /// In en, this message translates to:
  /// **'Waiting for an answer'**
  String get absencesPendingOnly;

  /// No description provided for @absencesRequest.
  ///
  /// In en, this message translates to:
  /// **'Ask for time off'**
  String get absencesRequest;

  /// No description provided for @absencesType.
  ///
  /// In en, this message translates to:
  /// **'Kind'**
  String get absencesType;

  /// No description provided for @absencesStartDate.
  ///
  /// In en, this message translates to:
  /// **'From'**
  String get absencesStartDate;

  /// No description provided for @absencesEndDate.
  ///
  /// In en, this message translates to:
  /// **'To'**
  String get absencesEndDate;

  /// No description provided for @absencesReason.
  ///
  /// In en, this message translates to:
  /// **'Reason (optional)'**
  String get absencesReason;

  /// No description provided for @absencesSend.
  ///
  /// In en, this message translates to:
  /// **'Send request'**
  String get absencesSend;

  /// No description provided for @absencesSent.
  ///
  /// In en, this message translates to:
  /// **'Request sent.'**
  String get absencesSent;

  /// No description provided for @absencesPickDates.
  ///
  /// In en, this message translates to:
  /// **'Pick the first and last day you will be away.'**
  String get absencesPickDates;

  /// No description provided for @absencesEndsBeforeStart.
  ///
  /// In en, this message translates to:
  /// **'The last day cannot be before the first.'**
  String get absencesEndsBeforeStart;

  /// No description provided for @absencesDayCount.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, one{{count} day} few{{count} days} other{{count} days}}'**
  String absencesDayCount(int count);

  /// No description provided for @absencesWithdraw.
  ///
  /// In en, this message translates to:
  /// **'Withdraw'**
  String get absencesWithdraw;

  /// No description provided for @absencesWithdrawTitle.
  ///
  /// In en, this message translates to:
  /// **'Withdraw this request?'**
  String get absencesWithdrawTitle;

  /// No description provided for @absencesWithdrawBody.
  ///
  /// In en, this message translates to:
  /// **'Your supervisor will no longer see you asking for these days.'**
  String get absencesWithdrawBody;

  /// No description provided for @absencesWithdrawn.
  ///
  /// In en, this message translates to:
  /// **'Request withdrawn.'**
  String get absencesWithdrawn;

  /// No description provided for @absencesGrantedLocked.
  ///
  /// In en, this message translates to:
  /// **'Granted time off has to be cancelled by your supervisor.'**
  String get absencesGrantedLocked;

  /// No description provided for @absencesAnsweredBy.
  ///
  /// In en, this message translates to:
  /// **'Answered by {name}'**
  String absencesAnsweredBy(String name);

  /// No description provided for @absenceTypeAnnualLeave.
  ///
  /// In en, this message translates to:
  /// **'Annual leave'**
  String get absenceTypeAnnualLeave;

  /// No description provided for @absenceTypeSickLeave.
  ///
  /// In en, this message translates to:
  /// **'Sick leave'**
  String get absenceTypeSickLeave;

  /// No description provided for @absenceTypeUnpaidLeave.
  ///
  /// In en, this message translates to:
  /// **'Unpaid leave'**
  String get absenceTypeUnpaidLeave;

  /// No description provided for @absenceTypePaidSpecialLeave.
  ///
  /// In en, this message translates to:
  /// **'Paid special leave'**
  String get absenceTypePaidSpecialLeave;

  /// No description provided for @absenceTypeTraining.
  ///
  /// In en, this message translates to:
  /// **'Training'**
  String get absenceTypeTraining;

  /// No description provided for @absenceTypeOther.
  ///
  /// In en, this message translates to:
  /// **'Other'**
  String get absenceTypeOther;

  /// No description provided for @absenceStatusRequested.
  ///
  /// In en, this message translates to:
  /// **'Waiting'**
  String get absenceStatusRequested;

  /// No description provided for @absenceStatusApproved.
  ///
  /// In en, this message translates to:
  /// **'Granted'**
  String get absenceStatusApproved;

  /// No description provided for @absenceStatusRejected.
  ///
  /// In en, this message translates to:
  /// **'Refused'**
  String get absenceStatusRejected;

  /// No description provided for @absenceStatusCancelled.
  ///
  /// In en, this message translates to:
  /// **'Withdrawn'**
  String get absenceStatusCancelled;

  /// No description provided for @weeklyReportsTitle.
  ///
  /// In en, this message translates to:
  /// **'Weekly site reports'**
  String get weeklyReportsTitle;

  /// No description provided for @weeklyReportsDescription.
  ///
  /// In en, this message translates to:
  /// **'Send the week\'s signed hours, Aufmaß, or other proof of work for a site you are posted to.'**
  String get weeklyReportsDescription;

  /// No description provided for @weeklyReportsSubmit.
  ///
  /// In en, this message translates to:
  /// **'Submit report'**
  String get weeklyReportsSubmit;

  /// No description provided for @weeklyReportsProject.
  ///
  /// In en, this message translates to:
  /// **'Site'**
  String get weeklyReportsProject;

  /// No description provided for @weeklyReportsProjectsFailed.
  ///
  /// In en, this message translates to:
  /// **'Could not load your sites.'**
  String get weeklyReportsProjectsFailed;

  /// No description provided for @weeklyReportsIsoYear.
  ///
  /// In en, this message translates to:
  /// **'Year'**
  String get weeklyReportsIsoYear;

  /// No description provided for @weeklyReportsIsoWeek.
  ///
  /// In en, this message translates to:
  /// **'Week'**
  String get weeklyReportsIsoWeek;

  /// No description provided for @weeklyReportsType.
  ///
  /// In en, this message translates to:
  /// **'Kind'**
  String get weeklyReportsType;

  /// No description provided for @weeklyReportsHours.
  ///
  /// In en, this message translates to:
  /// **'Hours'**
  String get weeklyReportsHours;

  /// No description provided for @weeklyReportsNote.
  ///
  /// In en, this message translates to:
  /// **'Note (optional)'**
  String get weeklyReportsNote;

  /// No description provided for @weeklyReportsAttachFile.
  ///
  /// In en, this message translates to:
  /// **'Attach file'**
  String get weeklyReportsAttachFile;

  /// No description provided for @weeklyReportsFileTooLarge.
  ///
  /// In en, this message translates to:
  /// **'That file is larger than the 20 MB limit.'**
  String get weeklyReportsFileTooLarge;

  /// No description provided for @weeklyReportsSend.
  ///
  /// In en, this message translates to:
  /// **'Send'**
  String get weeklyReportsSend;

  /// No description provided for @notifyEmployeeAction.
  ///
  /// In en, this message translates to:
  /// **'Notify'**
  String get notifyEmployeeAction;

  /// No description provided for @notifyEmployeeTitle.
  ///
  /// In en, this message translates to:
  /// **'Send a message'**
  String get notifyEmployeeTitle;

  /// No description provided for @notifyEmployeeSubject.
  ///
  /// In en, this message translates to:
  /// **'Subject'**
  String get notifyEmployeeSubject;

  /// No description provided for @notifyEmployeeMessage.
  ///
  /// In en, this message translates to:
  /// **'Message'**
  String get notifyEmployeeMessage;

  /// No description provided for @notifyEmployeeRequireAck.
  ///
  /// In en, this message translates to:
  /// **'Require confirmation'**
  String get notifyEmployeeRequireAck;

  /// No description provided for @notifyEmployeeRequireAckHint.
  ///
  /// In en, this message translates to:
  /// **'They cannot use anything else in the app until they confirm they saw this.'**
  String get notifyEmployeeRequireAckHint;

  /// No description provided for @notifyEmployeeSend.
  ///
  /// In en, this message translates to:
  /// **'Send'**
  String get notifyEmployeeSend;

  /// No description provided for @notifyEmployeeSent.
  ///
  /// In en, this message translates to:
  /// **'Message sent.'**
  String get notifyEmployeeSent;

  /// No description provided for @teamTodayAction.
  ///
  /// In en, this message translates to:
  /// **'Team today'**
  String get teamTodayAction;

  /// No description provided for @teamTodayTitle.
  ///
  /// In en, this message translates to:
  /// **'Team today'**
  String get teamTodayTitle;

  /// No description provided for @teamTodayEmpty.
  ///
  /// In en, this message translates to:
  /// **'Nobody has clocked in today yet.'**
  String get teamTodayEmpty;

  /// No description provided for @teamTodayStillWorking.
  ///
  /// In en, this message translates to:
  /// **'Since {time} — still working'**
  String teamTodayStillWorking(String time);

  /// No description provided for @weeklyReportsSent.
  ///
  /// In en, this message translates to:
  /// **'Report sent.'**
  String get weeklyReportsSent;

  /// No description provided for @weeklyReportTypeSignedHours.
  ///
  /// In en, this message translates to:
  /// **'Signed hours'**
  String get weeklyReportTypeSignedHours;

  /// No description provided for @weeklyReportTypeAufmass.
  ///
  /// In en, this message translates to:
  /// **'Aufmaß'**
  String get weeklyReportTypeAufmass;

  /// No description provided for @weeklyReportTypeOther.
  ///
  /// In en, this message translates to:
  /// **'Other'**
  String get weeklyReportTypeOther;

  /// No description provided for @weeklyReportStatusSubmitted.
  ///
  /// In en, this message translates to:
  /// **'Awaiting review'**
  String get weeklyReportStatusSubmitted;

  /// No description provided for @weeklyReportStatusProcessed.
  ///
  /// In en, this message translates to:
  /// **'Processed'**
  String get weeklyReportStatusProcessed;

  /// No description provided for @weeklyReportsHistoryTitle.
  ///
  /// In en, this message translates to:
  /// **'Sent so far'**
  String get weeklyReportsHistoryTitle;

  /// No description provided for @weeklyReportsHistoryEmpty.
  ///
  /// In en, this message translates to:
  /// **'Nothing sent yet.'**
  String get weeklyReportsHistoryEmpty;

  /// No description provided for @weeklyReportsIsoWeekLabel.
  ///
  /// In en, this message translates to:
  /// **'KW{isoWeek}/{isoYear}'**
  String weeklyReportsIsoWeekLabel(int isoWeek, int isoYear);

  /// No description provided for @weeklyReportsProcessedOn.
  ///
  /// In en, this message translates to:
  /// **'Processed {date}'**
  String weeklyReportsProcessedOn(String date);

  /// No description provided for @navVehicleExpenses.
  ///
  /// In en, this message translates to:
  /// **'Vehicle costs'**
  String get navVehicleExpenses;

  /// No description provided for @navToolExpenses.
  ///
  /// In en, this message translates to:
  /// **'Tool costs'**
  String get navToolExpenses;

  /// No description provided for @vehicleExpensesTitle.
  ///
  /// In en, this message translates to:
  /// **'Vehicle costs'**
  String get vehicleExpensesTitle;

  /// No description provided for @vehicleExpensesEmpty.
  ///
  /// In en, this message translates to:
  /// **'No costs recorded yet.'**
  String get vehicleExpensesEmpty;

  /// No description provided for @vehicleExpensesFuelOnly.
  ///
  /// In en, this message translates to:
  /// **'Fill-ups only'**
  String get vehicleExpensesFuelOnly;

  /// No description provided for @vehicleExpensesRecord.
  ///
  /// In en, this message translates to:
  /// **'Record a cost'**
  String get vehicleExpensesRecord;

  /// No description provided for @vehicleExpensesVehicle.
  ///
  /// In en, this message translates to:
  /// **'Vehicle'**
  String get vehicleExpensesVehicle;

  /// No description provided for @vehicleExpensesKind.
  ///
  /// In en, this message translates to:
  /// **'Kind'**
  String get vehicleExpensesKind;

  /// No description provided for @vehicleExpensesAmount.
  ///
  /// In en, this message translates to:
  /// **'Amount'**
  String get vehicleExpensesAmount;

  /// No description provided for @vehicleExpensesLitres.
  ///
  /// In en, this message translates to:
  /// **'Litres'**
  String get vehicleExpensesLitres;

  /// No description provided for @vehicleExpensesOdometer.
  ///
  /// In en, this message translates to:
  /// **'Odometer (km)'**
  String get vehicleExpensesOdometer;

  /// No description provided for @vehicleExpensesSupplier.
  ///
  /// In en, this message translates to:
  /// **'Where'**
  String get vehicleExpensesSupplier;

  /// No description provided for @vehicleExpensesNote.
  ///
  /// In en, this message translates to:
  /// **'Note'**
  String get vehicleExpensesNote;

  /// No description provided for @vehicleExpensesSend.
  ///
  /// In en, this message translates to:
  /// **'Record'**
  String get vehicleExpensesSend;

  /// No description provided for @vehicleExpensesSent.
  ///
  /// In en, this message translates to:
  /// **'Cost recorded.'**
  String get vehicleExpensesSent;

  /// No description provided for @vehicleExpensesNeedsVehicle.
  ///
  /// In en, this message translates to:
  /// **'Pick the vehicle.'**
  String get vehicleExpensesNeedsVehicle;

  /// No description provided for @vehicleExpensesNeedsAmount.
  ///
  /// In en, this message translates to:
  /// **'Enter what it cost.'**
  String get vehicleExpensesNeedsAmount;

  /// No description provided for @vehicleExpensesFuelNeedsLitres.
  ///
  /// In en, this message translates to:
  /// **'Say how many litres went in.'**
  String get vehicleExpensesFuelNeedsLitres;

  /// No description provided for @vehicleExpensesOdometerHint.
  ///
  /// In en, this message translates to:
  /// **'Optional, but two readings are what give you consumption.'**
  String get vehicleExpensesOdometerHint;

  /// No description provided for @vehicleExpensesCardNumber.
  ///
  /// In en, this message translates to:
  /// **'Fuel card number (DKV)'**
  String get vehicleExpensesCardNumber;

  /// No description provided for @vehicleExpensesCardNumberHint.
  ///
  /// In en, this message translates to:
  /// **'The number printed on the card you paid with.'**
  String get vehicleExpensesCardNumberHint;

  /// No description provided for @vehicleExpensesOdometerRequired.
  ///
  /// In en, this message translates to:
  /// **'Enter the odometer reading (km).'**
  String get vehicleExpensesOdometerRequired;

  /// No description provided for @vehicleExpensesReceiptAttach.
  ///
  /// In en, this message translates to:
  /// **'Photograph the receipt'**
  String get vehicleExpensesReceiptAttach;

  /// No description provided for @vehicleExpensesReceiptNeeded.
  ///
  /// In en, this message translates to:
  /// **'A fill-up needs a photo of the receipt.'**
  String get vehicleExpensesReceiptNeeded;

  /// No description provided for @vehicleExpensesReceiptUploadFailed.
  ///
  /// In en, this message translates to:
  /// **'The cost was saved, but the receipt photo did not upload. Press the button again to send it.'**
  String get vehicleExpensesReceiptUploadFailed;

  /// No description provided for @vehicleExpensesNoVehicle.
  ///
  /// In en, this message translates to:
  /// **'No vehicle is signed out to you. Scan its QR label and take it first.'**
  String get vehicleExpensesNoVehicle;

  /// No description provided for @vehicleExpensesPerLitre.
  ///
  /// In en, this message translates to:
  /// **'{price} per litre'**
  String vehicleExpensesPerLitre(String price);

  /// No description provided for @vehicleExpenseKindFuel.
  ///
  /// In en, this message translates to:
  /// **'Fuel'**
  String get vehicleExpenseKindFuel;

  /// No description provided for @vehicleExpenseKindService.
  ///
  /// In en, this message translates to:
  /// **'Service'**
  String get vehicleExpenseKindService;

  /// No description provided for @vehicleExpenseKindRepair.
  ///
  /// In en, this message translates to:
  /// **'Repair'**
  String get vehicleExpenseKindRepair;

  /// No description provided for @vehicleExpenseKindInsurance.
  ///
  /// In en, this message translates to:
  /// **'Insurance'**
  String get vehicleExpenseKindInsurance;

  /// No description provided for @vehicleExpenseKindRegistration.
  ///
  /// In en, this message translates to:
  /// **'Registration'**
  String get vehicleExpenseKindRegistration;

  /// No description provided for @vehicleExpenseKindOther.
  ///
  /// In en, this message translates to:
  /// **'Other'**
  String get vehicleExpenseKindOther;

  /// No description provided for @vehicleExpenseStatusPending.
  ///
  /// In en, this message translates to:
  /// **'Pending review'**
  String get vehicleExpenseStatusPending;

  /// No description provided for @vehicleExpenseStatusApproved.
  ///
  /// In en, this message translates to:
  /// **'Approved'**
  String get vehicleExpenseStatusApproved;

  /// No description provided for @vehicleExpenseStatusRejected.
  ///
  /// In en, this message translates to:
  /// **'Sent back'**
  String get vehicleExpenseStatusRejected;

  /// No description provided for @vehicleExpensesRejectedReason.
  ///
  /// In en, this message translates to:
  /// **'Sent back: {reason}'**
  String vehicleExpensesRejectedReason(String reason);

  /// No description provided for @toolExpensesTitle.
  ///
  /// In en, this message translates to:
  /// **'Tool costs'**
  String get toolExpensesTitle;

  /// No description provided for @toolExpensesEmpty.
  ///
  /// In en, this message translates to:
  /// **'No costs recorded yet.'**
  String get toolExpensesEmpty;

  /// No description provided for @toolExpensesRecord.
  ///
  /// In en, this message translates to:
  /// **'Record a cost'**
  String get toolExpensesRecord;

  /// No description provided for @toolExpensesTool.
  ///
  /// In en, this message translates to:
  /// **'Tool'**
  String get toolExpensesTool;

  /// No description provided for @toolExpensesKind.
  ///
  /// In en, this message translates to:
  /// **'Kind'**
  String get toolExpensesKind;

  /// No description provided for @toolExpensesAmount.
  ///
  /// In en, this message translates to:
  /// **'Amount'**
  String get toolExpensesAmount;

  /// No description provided for @toolExpensesSupplier.
  ///
  /// In en, this message translates to:
  /// **'Where'**
  String get toolExpensesSupplier;

  /// No description provided for @toolExpensesNote.
  ///
  /// In en, this message translates to:
  /// **'Note'**
  String get toolExpensesNote;

  /// No description provided for @toolExpensesSend.
  ///
  /// In en, this message translates to:
  /// **'Record'**
  String get toolExpensesSend;

  /// No description provided for @toolExpensesSent.
  ///
  /// In en, this message translates to:
  /// **'Cost recorded.'**
  String get toolExpensesSent;

  /// No description provided for @toolExpensesNeedsTool.
  ///
  /// In en, this message translates to:
  /// **'Pick the tool.'**
  String get toolExpensesNeedsTool;

  /// No description provided for @toolExpensesNeedsAmount.
  ///
  /// In en, this message translates to:
  /// **'Enter what it cost.'**
  String get toolExpensesNeedsAmount;

  /// No description provided for @toolExpenseKindRepair.
  ///
  /// In en, this message translates to:
  /// **'Repair'**
  String get toolExpenseKindRepair;

  /// No description provided for @toolExpenseKindMaintenance.
  ///
  /// In en, this message translates to:
  /// **'Maintenance'**
  String get toolExpenseKindMaintenance;

  /// No description provided for @toolExpenseKindCalibration.
  ///
  /// In en, this message translates to:
  /// **'Calibration'**
  String get toolExpenseKindCalibration;

  /// No description provided for @toolExpenseKindOther.
  ///
  /// In en, this message translates to:
  /// **'Other'**
  String get toolExpenseKindOther;

  /// No description provided for @companySettingsTitle.
  ///
  /// In en, this message translates to:
  /// **'Company profile'**
  String get companySettingsTitle;

  /// No description provided for @companySettingsLogo.
  ///
  /// In en, this message translates to:
  /// **'Logo'**
  String get companySettingsLogo;

  /// No description provided for @companySettingsUploadLogo.
  ///
  /// In en, this message translates to:
  /// **'Upload logo'**
  String get companySettingsUploadLogo;

  /// No description provided for @companySettingsRemoveLogo.
  ///
  /// In en, this message translates to:
  /// **'Remove logo'**
  String get companySettingsRemoveLogo;

  /// No description provided for @companySettingsLogoTooLarge.
  ///
  /// In en, this message translates to:
  /// **'The logo is larger than the {limit} MB limit.'**
  String companySettingsLogoTooLarge(int limit);

  /// No description provided for @companySettingsName.
  ///
  /// In en, this message translates to:
  /// **'Company name'**
  String get companySettingsName;

  /// No description provided for @companySettingsAddress.
  ///
  /// In en, this message translates to:
  /// **'Address'**
  String get companySettingsAddress;

  /// No description provided for @companySettingsTaxId.
  ///
  /// In en, this message translates to:
  /// **'Tax ID'**
  String get companySettingsTaxId;

  /// No description provided for @companySettingsRegistrationNumber.
  ///
  /// In en, this message translates to:
  /// **'Registration number'**
  String get companySettingsRegistrationNumber;

  /// No description provided for @companySettingsVatNumber.
  ///
  /// In en, this message translates to:
  /// **'VAT number'**
  String get companySettingsVatNumber;

  /// No description provided for @companySettingsPhone.
  ///
  /// In en, this message translates to:
  /// **'Phone'**
  String get companySettingsPhone;

  /// No description provided for @companySettingsEmail.
  ///
  /// In en, this message translates to:
  /// **'Email'**
  String get companySettingsEmail;

  /// No description provided for @companySettingsWeeklyReportsForwardEmail.
  ///
  /// In en, this message translates to:
  /// **'Forward weekly reports to'**
  String get companySettingsWeeklyReportsForwardEmail;

  /// No description provided for @companySettingsWeeklyReportsForwardEmailHint.
  ///
  /// In en, this message translates to:
  /// **'Optional — a copy of every submitted weekly report is emailed here.'**
  String get companySettingsWeeklyReportsForwardEmailHint;

  /// No description provided for @companySettingsSaved.
  ///
  /// In en, this message translates to:
  /// **'Company profile saved.'**
  String get companySettingsSaved;

  /// No description provided for @ledgersTitle.
  ///
  /// In en, this message translates to:
  /// **'Ledger'**
  String get ledgersTitle;

  /// No description provided for @ledgersEmpty.
  ///
  /// In en, this message translates to:
  /// **'No ledgers yet.'**
  String get ledgersEmpty;

  /// No description provided for @ledgersSearchHint.
  ///
  /// In en, this message translates to:
  /// **'Name…'**
  String get ledgersSearchHint;

  /// No description provided for @ledgersSectionsTitle.
  ///
  /// In en, this message translates to:
  /// **'Sections'**
  String get ledgersSectionsTitle;

  /// No description provided for @ledgersSectionEmpty.
  ///
  /// In en, this message translates to:
  /// **'No rows in this section.'**
  String get ledgersSectionEmpty;

  /// No description provided for @ledgersRowCount.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, =1{1 row} other{{count} rows}}'**
  String ledgersRowCount(int count);

  /// No description provided for @ledgersNetTotal.
  ///
  /// In en, this message translates to:
  /// **'Net total'**
  String get ledgersNetTotal;

  /// No description provided for @workItemsDefectPhoto.
  ///
  /// In en, this message translates to:
  /// **'Photo'**
  String get workItemsDefectPhoto;

  /// No description provided for @workItemsDefectPhotoAdded.
  ///
  /// In en, this message translates to:
  /// **'Photo attached'**
  String get workItemsDefectPhotoAdded;

  /// No description provided for @workItemsDefectPhotoHint.
  ///
  /// In en, this message translates to:
  /// **'The picture is usually the whole report.'**
  String get workItemsDefectPhotoHint;

  /// No description provided for @workItemsDefectPhotoFailed.
  ///
  /// In en, this message translates to:
  /// **'The defect was reported, but the photo could not be attached.'**
  String get workItemsDefectPhotoFailed;

  /// No description provided for @workItemsAddPhoto.
  ///
  /// In en, this message translates to:
  /// **'Add a photo'**
  String get workItemsAddPhoto;

  /// No description provided for @failureOffline.
  ///
  /// In en, this message translates to:
  /// **'No connection to the server. Check your network and try again.'**
  String get failureOffline;

  /// No description provided for @failureTimeout.
  ///
  /// In en, this message translates to:
  /// **'The server took too long to respond. Please try again.'**
  String get failureTimeout;

  /// No description provided for @failureCancelled.
  ///
  /// In en, this message translates to:
  /// **'The request was cancelled.'**
  String get failureCancelled;

  /// No description provided for @failureCertificate.
  ///
  /// In en, this message translates to:
  /// **'The server certificate could not be verified.'**
  String get failureCertificate;

  /// No description provided for @failureBadRequest.
  ///
  /// In en, this message translates to:
  /// **'The request was rejected. Please check the entered data.'**
  String get failureBadRequest;

  /// No description provided for @failureUnauthorized.
  ///
  /// In en, this message translates to:
  /// **'Your session has expired. Please sign in again.'**
  String get failureUnauthorized;

  /// No description provided for @failureForbidden.
  ///
  /// In en, this message translates to:
  /// **'You do not have permission to perform this action.'**
  String get failureForbidden;

  /// No description provided for @failureNotFound.
  ///
  /// In en, this message translates to:
  /// **'The requested item could not be found.'**
  String get failureNotFound;

  /// No description provided for @failureConflict.
  ///
  /// In en, this message translates to:
  /// **'The action conflicts with the current data.'**
  String get failureConflict;

  /// No description provided for @failureServer.
  ///
  /// In en, this message translates to:
  /// **'The server encountered an error. Please try again later.'**
  String get failureServer;

  /// No description provided for @failureClockDropped.
  ///
  /// In en, this message translates to:
  /// **'A clock-in or clock-out was not sent because it waited too long without signal. Tell your supervisor so the correct time can be recorded.'**
  String get failureClockDropped;

  /// No description provided for @failureUnknown.
  ///
  /// In en, this message translates to:
  /// **'Something went wrong. Please try again.'**
  String get failureUnknown;

  /// No description provided for @crashTitle.
  ///
  /// In en, this message translates to:
  /// **'This screen could not be displayed'**
  String get crashTitle;

  /// No description provided for @crashBody.
  ///
  /// In en, this message translates to:
  /// **'Something on this screen failed while it was being drawn. Go back and try again.'**
  String get crashBody;

  /// No description provided for @offlineDataNoticeTime.
  ///
  /// In en, this message translates to:
  /// **'No connection — showing data saved at {time}.'**
  String offlineDataNoticeTime(String time);

  /// No description provided for @offlineDataNoticeDate.
  ///
  /// In en, this message translates to:
  /// **'No connection — showing data saved on {date}.'**
  String offlineDataNoticeDate(String date);

  /// No description provided for @offlineDataRetry.
  ///
  /// In en, this message translates to:
  /// **'Try again'**
  String get offlineDataRetry;

  /// No description provided for @toolLookUpHint.
  ///
  /// In en, this message translates to:
  /// **'Enter the QR code printed on the tool\'s tag.'**
  String get toolLookUpHint;

  /// No description provided for @serverAddressTitle.
  ///
  /// In en, this message translates to:
  /// **'Server address'**
  String get serverAddressTitle;

  /// No description provided for @serverAddressHint.
  ///
  /// In en, this message translates to:
  /// **'The address of your organisation\'s server. Ask whoever set it up; on the same Wi-Fi as the server it usually looks like http://192.168.1.20:5000.'**
  String get serverAddressHint;

  /// No description provided for @serverAddressLabel.
  ///
  /// In en, this message translates to:
  /// **'Address'**
  String get serverAddressLabel;

  /// No description provided for @serverAddressInvalid.
  ///
  /// In en, this message translates to:
  /// **'Enter a full address, starting with https:// (http:// only for a server on your local network)'**
  String get serverAddressInvalid;

  /// No description provided for @commonSave.
  ///
  /// In en, this message translates to:
  /// **'Save'**
  String get commonSave;

  /// Shown on the shift card when a clock action is queued offline.
  ///
  /// In en, this message translates to:
  /// **'Recorded on this phone. It will be sent when there is signal.'**
  String get shiftWaitingToSend;

  /// No description provided for @ackBannerHeading.
  ///
  /// In en, this message translates to:
  /// **'Confirmation needed'**
  String get ackBannerHeading;

  /// No description provided for @ackConfirmButton.
  ///
  /// In en, this message translates to:
  /// **'I\'ve seen this'**
  String get ackConfirmButton;

  /// Shown when a mutating action is blocked by an unconfirmed required notification.
  ///
  /// In en, this message translates to:
  /// **'Confirm the pending notification first'**
  String get ackGatedMessage;

  /// Strip shown while defect reports or leave requests made with no signal are still on the phone.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, one{{count} report is waiting to be sent} other{{count} reports are waiting to be sent}}'**
  String outboxWaiting(int count);

  /// No description provided for @outboxDefectRefused.
  ///
  /// In en, this message translates to:
  /// **'A defect report made with no signal was refused: {reason}'**
  String outboxDefectRefused(String reason);

  /// No description provided for @outboxAbsenceRefused.
  ///
  /// In en, this message translates to:
  /// **'A leave request made with no signal was refused: {reason}'**
  String outboxAbsenceRefused(String reason);

  /// No description provided for @workItemsNoSiteToday.
  ///
  /// In en, this message translates to:
  /// **'You are not posted to a site today, so there is nothing to report a defect on. Ask the office to post you.'**
  String get workItemsNoSiteToday;

  /// No description provided for @homeGreetingMorning.
  ///
  /// In en, this message translates to:
  /// **'Good morning, {name}'**
  String homeGreetingMorning(String name);

  /// No description provided for @homeDateLine.
  ///
  /// In en, this message translates to:
  /// **'{weekday}, {date}'**
  String homeDateLine(String weekday, String date);

  /// No description provided for @homeWeekday.
  ///
  /// In en, this message translates to:
  /// **'{day, select, 1{Monday} 2{Tuesday} 3{Wednesday} 4{Thursday} 5{Friday} 6{Saturday} other{Sunday}}'**
  String homeWeekday(String day);

  /// No description provided for @homeGreetingDay.
  ///
  /// In en, this message translates to:
  /// **'Hello, {name}'**
  String homeGreetingDay(String name);

  /// No description provided for @homeGreetingEvening.
  ///
  /// In en, this message translates to:
  /// **'Good evening, {name}'**
  String homeGreetingEvening(String name);

  /// No description provided for @homeOnShift.
  ///
  /// In en, this message translates to:
  /// **'On shift'**
  String get homeOnShift;

  /// No description provided for @homeOffShift.
  ///
  /// In en, this message translates to:
  /// **'You are not on shift'**
  String get homeOffShift;

  /// No description provided for @homeOffShiftHint.
  ///
  /// In en, this message translates to:
  /// **'Clock in when you get to the site.'**
  String get homeOffShiftHint;

  /// No description provided for @homeTasksToday.
  ///
  /// In en, this message translates to:
  /// **'Today on site'**
  String get homeTasksToday;

  /// No description provided for @homeAllTasks.
  ///
  /// In en, this message translates to:
  /// **'All tasks'**
  String get homeAllTasks;

  /// No description provided for @homeNoTasks.
  ///
  /// In en, this message translates to:
  /// **'Nothing is assigned to you today.'**
  String get homeNoTasks;

  /// No description provided for @homeCrewCount.
  ///
  /// In en, this message translates to:
  /// **'{onSite} of {total}'**
  String homeCrewCount(int onSite, int total);

  /// No description provided for @homeCrewOnSite.
  ///
  /// In en, this message translates to:
  /// **'on site'**
  String get homeCrewOnSite;

  /// No description provided for @navTimeEntriesShort.
  ///
  /// In en, this message translates to:
  /// **'Hours'**
  String get navTimeEntriesShort;

  /// No description provided for @homeCrewNone.
  ///
  /// In en, this message translates to:
  /// **'No one is scheduled for today.'**
  String get homeCrewNone;

  /// No description provided for @homeNotClockedIn.
  ///
  /// In en, this message translates to:
  /// **'Not clocked in: {count}'**
  String homeNotClockedIn(int count);

  /// No description provided for @homeOutsideSite.
  ///
  /// In en, this message translates to:
  /// **'Outside the site: {count}'**
  String homeOutsideSite(int count);

  /// No description provided for @homeNeedsAttention.
  ///
  /// In en, this message translates to:
  /// **'Needs attention'**
  String get homeNeedsAttention;

  /// No description provided for @homeAllClear.
  ///
  /// In en, this message translates to:
  /// **'Nothing needs your attention right now.'**
  String get homeAllClear;

  /// No description provided for @homeNoShiftYet.
  ///
  /// In en, this message translates to:
  /// **'no shift recorded today'**
  String get homeNoShiftYet;

  /// No description provided for @homeDefectReported.
  ///
  /// In en, this message translates to:
  /// **'defect reported {when}'**
  String homeDefectReported(String when);

  /// No description provided for @homeSitesCount.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, one{{count} site} other{{count} sites}}'**
  String homeSitesCount(int count);

  /// No description provided for @moreTitle.
  ///
  /// In en, this message translates to:
  /// **'More'**
  String get moreTitle;

  /// No description provided for @shiftReminderTitle.
  ///
  /// In en, this message translates to:
  /// **'Shift reminders'**
  String get shiftReminderTitle;

  /// No description provided for @shiftReminderIntro.
  ///
  /// In en, this message translates to:
  /// **'Get a reminder on this phone to clock in and out. It is set here and works without a connection.'**
  String get shiftReminderIntro;

  /// No description provided for @shiftReminderStartSwitch.
  ///
  /// In en, this message translates to:
  /// **'Remind me to clock in'**
  String get shiftReminderStartSwitch;

  /// No description provided for @shiftReminderEndSwitch.
  ///
  /// In en, this message translates to:
  /// **'Remind me to clock out'**
  String get shiftReminderEndSwitch;

  /// No description provided for @shiftReminderEndHint.
  ///
  /// In en, this message translates to:
  /// **'Only if I am still clocked in at that time.'**
  String get shiftReminderEndHint;

  /// No description provided for @shiftReminderTime.
  ///
  /// In en, this message translates to:
  /// **'Time'**
  String get shiftReminderTime;

  /// No description provided for @shiftReminderDays.
  ///
  /// In en, this message translates to:
  /// **'On these days'**
  String get shiftReminderDays;

  /// No description provided for @shiftReminderPermissionDenied.
  ///
  /// In en, this message translates to:
  /// **'Notifications are turned off for this app, so the reminder cannot be turned on. Allow them in the phone settings.'**
  String get shiftReminderPermissionDenied;

  /// No description provided for @shiftReminderStartTitle.
  ///
  /// In en, this message translates to:
  /// **'Time to clock in'**
  String get shiftReminderStartTitle;

  /// No description provided for @shiftReminderStartBody.
  ///
  /// In en, this message translates to:
  /// **'Open the app and start your shift.'**
  String get shiftReminderStartBody;

  /// No description provided for @shiftReminderEndTitle.
  ///
  /// In en, this message translates to:
  /// **'Did you forget to clock out?'**
  String get shiftReminderEndTitle;

  /// No description provided for @shiftReminderEndBody.
  ///
  /// In en, this message translates to:
  /// **'You are still clocked in. Open the app to end your shift.'**
  String get shiftReminderEndBody;

  /// No description provided for @shiftReminderChannel.
  ///
  /// In en, this message translates to:
  /// **'Shift reminders'**
  String get shiftReminderChannel;

  /// No description provided for @shiftReminderDayMon.
  ///
  /// In en, this message translates to:
  /// **'Mon'**
  String get shiftReminderDayMon;

  /// No description provided for @shiftReminderDayTue.
  ///
  /// In en, this message translates to:
  /// **'Tue'**
  String get shiftReminderDayTue;

  /// No description provided for @shiftReminderDayWed.
  ///
  /// In en, this message translates to:
  /// **'Wed'**
  String get shiftReminderDayWed;

  /// No description provided for @shiftReminderDayThu.
  ///
  /// In en, this message translates to:
  /// **'Thu'**
  String get shiftReminderDayThu;

  /// No description provided for @shiftReminderDayFri.
  ///
  /// In en, this message translates to:
  /// **'Fri'**
  String get shiftReminderDayFri;

  /// No description provided for @shiftReminderDaySat.
  ///
  /// In en, this message translates to:
  /// **'Sat'**
  String get shiftReminderDaySat;

  /// No description provided for @shiftReminderDaySun.
  ///
  /// In en, this message translates to:
  /// **'Sun'**
  String get shiftReminderDaySun;

  /// No description provided for @authMfaTitle.
  ///
  /// In en, this message translates to:
  /// **'Two-step verification'**
  String get authMfaTitle;

  /// No description provided for @authMfaHint.
  ///
  /// In en, this message translates to:
  /// **'Enter the six-digit code from your authenticator app, or one of your recovery codes.'**
  String get authMfaHint;

  /// No description provided for @authMfaCode.
  ///
  /// In en, this message translates to:
  /// **'Code'**
  String get authMfaCode;

  /// No description provided for @authMfaConfirm.
  ///
  /// In en, this message translates to:
  /// **'Confirm'**
  String get authMfaConfirm;

  /// No description provided for @authMfaBack.
  ///
  /// In en, this message translates to:
  /// **'Back to sign in'**
  String get authMfaBack;

  /// No description provided for @weeklyReportsWorkers.
  ///
  /// In en, this message translates to:
  /// **'Workers and hours'**
  String get weeklyReportsWorkers;

  /// No description provided for @weeklyReportsAddWorker.
  ///
  /// In en, this message translates to:
  /// **'Add a worker'**
  String get weeklyReportsAddWorker;

  /// No description provided for @weeklyReportsSearchWorker.
  ///
  /// In en, this message translates to:
  /// **'Search by name'**
  String get weeklyReportsSearchWorker;

  /// No description provided for @weeklyReportsNoWorkerFound.
  ///
  /// In en, this message translates to:
  /// **'No one found.'**
  String get weeklyReportsNoWorkerFound;

  /// No description provided for @weeklyReportsRemoveRow.
  ///
  /// In en, this message translates to:
  /// **'Remove'**
  String get weeklyReportsRemoveRow;

  /// No description provided for @weeklyReportsHoursInMonth.
  ///
  /// In en, this message translates to:
  /// **'Hours in {month}'**
  String weeklyReportsHoursInMonth(String month);

  /// No description provided for @weeklyReportsSplitHint.
  ///
  /// In en, this message translates to:
  /// **'The week runs into the next month. Enter each worker\'s hours for {first} and for {second}.'**
  String weeklyReportsSplitHint(String first, String second);

  /// No description provided for @weeklyReportsTotalHours.
  ///
  /// In en, this message translates to:
  /// **'Total: {hours} h'**
  String weeklyReportsTotalHours(String hours);

  /// No description provided for @weeklyReportsTotalOnly.
  ///
  /// In en, this message translates to:
  /// **'Total hours (no workers listed)'**
  String get weeklyReportsTotalOnly;

  /// No description provided for @weeklyReportsPictures.
  ///
  /// In en, this message translates to:
  /// **'Pictures of the signed sheet'**
  String get weeklyReportsPictures;

  /// No description provided for @weeklyReportsPicturesHint.
  ///
  /// In en, this message translates to:
  /// **'If the week is on several sheets, add all of them to the same report.'**
  String get weeklyReportsPicturesHint;

  /// No description provided for @weeklyReportsTakePhoto.
  ///
  /// In en, this message translates to:
  /// **'Take a photo'**
  String get weeklyReportsTakePhoto;

  /// No description provided for @weeklyReportsChooseFiles.
  ///
  /// In en, this message translates to:
  /// **'Choose files'**
  String get weeklyReportsChooseFiles;

  /// No description provided for @weeklyReportsPagesWorkers.
  ///
  /// In en, this message translates to:
  /// **'{pages} pictures · {workers} workers'**
  String weeklyReportsPagesWorkers(int pages, int workers);

  /// No description provided for @weeklyReportsPagesOnly.
  ///
  /// In en, this message translates to:
  /// **'Pictures: {pages}'**
  String weeklyReportsPagesOnly(int pages);

  /// No description provided for @weeklyReportsResend.
  ///
  /// In en, this message translates to:
  /// **'Send again'**
  String get weeklyReportsResend;

  /// No description provided for @weeklyReportsCorrectionNote.
  ///
  /// In en, this message translates to:
  /// **'Sent back: {note}'**
  String weeklyReportsCorrectionNote(String note);

  /// No description provided for @weeklyReportsEnteredByOffice.
  ///
  /// In en, this message translates to:
  /// **'Entered by the office'**
  String get weeklyReportsEnteredByOffice;

  /// No description provided for @weeklyReportStatusCorrectionRequested.
  ///
  /// In en, this message translates to:
  /// **'Needs correction'**
  String get weeklyReportStatusCorrectionRequested;

  /// No description provided for @notificationWeeklyReportCorrectionTitle.
  ///
  /// In en, this message translates to:
  /// **'Weekly report needs a correction'**
  String get notificationWeeklyReportCorrectionTitle;

  /// No description provided for @notificationWeeklyReportCorrectionBody.
  ///
  /// In en, this message translates to:
  /// **'{projectName} — KW{isoWeek}/{isoYear}: {note}'**
  String notificationWeeklyReportCorrectionBody(
    String projectName,
    String isoWeek,
    String isoYear,
    String note,
  );

  /// No description provided for @notificationWeeklyReportApprovedTitle.
  ///
  /// In en, this message translates to:
  /// **'Weekly report approved'**
  String get notificationWeeklyReportApprovedTitle;

  /// No description provided for @notificationWeeklyReportApprovedBody.
  ///
  /// In en, this message translates to:
  /// **'{projectName} — KW{isoWeek}/{isoYear}'**
  String notificationWeeklyReportApprovedBody(
    String projectName,
    String isoWeek,
    String isoYear,
  );

  /// No description provided for @notificationWeeklyReportEnteredByOfficeTitle.
  ///
  /// In en, this message translates to:
  /// **'Weekly report entered by the office'**
  String get notificationWeeklyReportEnteredByOfficeTitle;

  /// No description provided for @notificationWeeklyReportEnteredByOfficeBody.
  ///
  /// In en, this message translates to:
  /// **'{projectName} — KW{isoWeek}/{isoYear}'**
  String notificationWeeklyReportEnteredByOfficeBody(
    String projectName,
    String isoWeek,
    String isoYear,
  );

  /// No description provided for @notificationTypeWeeklyReportCorrection.
  ///
  /// In en, this message translates to:
  /// **'Weekly report needs a correction'**
  String get notificationTypeWeeklyReportCorrection;

  /// No description provided for @notificationTypeWeeklyReportApproved.
  ///
  /// In en, this message translates to:
  /// **'Weekly report approved'**
  String get notificationTypeWeeklyReportApproved;

  /// No description provided for @notificationTypeWeeklyReportEnteredByOffice.
  ///
  /// In en, this message translates to:
  /// **'Weekly report entered by the office'**
  String get notificationTypeWeeklyReportEnteredByOffice;

  /// No description provided for @diaryTitle.
  ///
  /// In en, this message translates to:
  /// **'Site diary'**
  String get diaryTitle;

  /// No description provided for @diarySite.
  ///
  /// In en, this message translates to:
  /// **'Site'**
  String get diarySite;

  /// No description provided for @diaryNoSites.
  ///
  /// In en, this message translates to:
  /// **'You are not posted to any active site.'**
  String get diaryNoSites;

  /// No description provided for @diaryToday.
  ///
  /// In en, this message translates to:
  /// **'Today'**
  String get diaryToday;

  /// No description provided for @diaryLocked.
  ///
  /// In en, this message translates to:
  /// **'Locked'**
  String get diaryLocked;

  /// No description provided for @diaryDraft.
  ///
  /// In en, this message translates to:
  /// **'Draft'**
  String get diaryDraft;

  /// No description provided for @diaryMissing.
  ///
  /// In en, this message translates to:
  /// **'No entry'**
  String get diaryMissing;

  /// No description provided for @diaryNoWork.
  ///
  /// In en, this message translates to:
  /// **'No work'**
  String get diaryNoWork;

  /// No description provided for @diaryNotStarted.
  ///
  /// In en, this message translates to:
  /// **'Not written'**
  String get diaryNotStarted;

  /// No description provided for @diarySummary.
  ///
  /// In en, this message translates to:
  /// **'{workers} workers · {hours} h'**
  String diarySummary(int workers, String hours);

  /// No description provided for @diaryPhotoCount.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, one{{count} picture} other{{count} pictures}}'**
  String diaryPhotoCount(int count);

  /// No description provided for @diaryNeedsText.
  ///
  /// In en, this message translates to:
  /// **'still needs what was done'**
  String get diaryNeedsText;

  /// No description provided for @diaryTakePhoto.
  ///
  /// In en, this message translates to:
  /// **'Take a picture'**
  String get diaryTakePhoto;

  /// No description provided for @diaryFromGallery.
  ///
  /// In en, this message translates to:
  /// **'From the gallery'**
  String get diaryFromGallery;

  /// No description provided for @diaryFinish.
  ///
  /// In en, this message translates to:
  /// **'Fill in and lock'**
  String get diaryFinish;

  /// No description provided for @diaryFill.
  ///
  /// In en, this message translates to:
  /// **'Fill in'**
  String get diaryFill;

  /// No description provided for @diaryWaiting.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, one{{count} diary day is waiting to be sent. Nothing is deleted.} other{{count} diary days are waiting to be sent. Nothing is deleted.}}'**
  String diaryWaiting(int count);

  /// No description provided for @diaryWhatDone.
  ///
  /// In en, this message translates to:
  /// **'What was done?'**
  String get diaryWhatDone;

  /// No description provided for @diaryAsYesterday.
  ///
  /// In en, this message translates to:
  /// **'As last time'**
  String get diaryAsYesterday;

  /// No description provided for @diaryDetail.
  ///
  /// In en, this message translates to:
  /// **'Add a detail: floor, axis…'**
  String get diaryDetail;

  /// No description provided for @diaryNoShift.
  ///
  /// In en, this message translates to:
  /// **'No shift: {names}'**
  String diaryNoShift(String names);

  /// No description provided for @diaryNotScheduled.
  ///
  /// In en, this message translates to:
  /// **'Not on the schedule: {names}'**
  String diaryNotScheduled(String names);

  /// No description provided for @diaryRunning.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, one{{count} shift is still running} other{{count} shifts are still running}}'**
  String diaryRunning(int count);

  /// No description provided for @diaryWeather.
  ///
  /// In en, this message translates to:
  /// **'Weather'**
  String get diaryWeather;

  /// No description provided for @diaryStall.
  ///
  /// In en, this message translates to:
  /// **'Stoppage'**
  String get diaryStall;

  /// No description provided for @diaryMaterial.
  ///
  /// In en, this message translates to:
  /// **'Material'**
  String get diaryMaterial;

  /// No description provided for @diaryVisitors.
  ///
  /// In en, this message translates to:
  /// **'Visitors'**
  String get diaryVisitors;

  /// No description provided for @diaryIncident.
  ///
  /// In en, this message translates to:
  /// **'Incident'**
  String get diaryIncident;

  /// No description provided for @diaryIncidentHelp.
  ///
  /// In en, this message translates to:
  /// **'Do not write diagnoses or other health details.'**
  String get diaryIncidentHelp;

  /// No description provided for @diaryLock.
  ///
  /// In en, this message translates to:
  /// **'Lock the day'**
  String get diaryLock;

  /// No description provided for @diaryIsLocked.
  ///
  /// In en, this message translates to:
  /// **'The day is locked'**
  String get diaryIsLocked;

  /// No description provided for @diaryLockWaiting.
  ///
  /// In en, this message translates to:
  /// **'The lock is waiting for a signal.'**
  String get diaryLockWaiting;

  /// No description provided for @diaryUndo.
  ///
  /// In en, this message translates to:
  /// **'Undo'**
  String get diaryUndo;

  /// No description provided for @diaryLockedBy.
  ///
  /// In en, this message translates to:
  /// **'Locked by {name}'**
  String diaryLockedBy(String name);

  /// No description provided for @diaryStillNeeds.
  ///
  /// In en, this message translates to:
  /// **'Still needed: what was done'**
  String get diaryStillNeeds;

  /// No description provided for @diarySavedPhone.
  ///
  /// In en, this message translates to:
  /// **'Saved on the phone, waiting to be sent'**
  String get diarySavedPhone;

  /// No description provided for @diarySaved.
  ///
  /// In en, this message translates to:
  /// **'Saved'**
  String get diarySaved;

  /// No description provided for @diaryOffline.
  ///
  /// In en, this message translates to:
  /// **'No signal: write as usual, it goes when the phone is back.'**
  String get diaryOffline;

  /// No description provided for @diaryConflict.
  ///
  /// In en, this message translates to:
  /// **'Somebody else changed this day.'**
  String get diaryConflict;

  /// No description provided for @diaryTheirs.
  ///
  /// In en, this message translates to:
  /// **'Their text: {text}'**
  String diaryTheirs(String text);

  /// No description provided for @diaryKeepMine.
  ///
  /// In en, this message translates to:
  /// **'Keep mine'**
  String get diaryKeepMine;

  /// No description provided for @diaryKeepTheirs.
  ///
  /// In en, this message translates to:
  /// **'Take theirs'**
  String get diaryKeepTheirs;

  /// No description provided for @diaryRefused.
  ///
  /// In en, this message translates to:
  /// **'Not accepted: {reason}'**
  String diaryRefused(String reason);

  /// No description provided for @diaryDiscard.
  ///
  /// In en, this message translates to:
  /// **'Give up what was not sent'**
  String get diaryDiscard;

  /// No description provided for @diaryDiscardConfirm.
  ///
  /// In en, this message translates to:
  /// **'The text and pictures that were not sent are deleted from this phone.'**
  String get diaryDiscardConfirm;

  /// No description provided for @diaryRemovePhoto.
  ///
  /// In en, this message translates to:
  /// **'Remove this picture?'**
  String get diaryRemovePhoto;

  /// No description provided for @diaryWorkRebar.
  ///
  /// In en, this message translates to:
  /// **'Rebar'**
  String get diaryWorkRebar;

  /// No description provided for @diaryWorkMasonry.
  ///
  /// In en, this message translates to:
  /// **'Masonry'**
  String get diaryWorkMasonry;

  /// No description provided for @diaryWorkConcrete.
  ///
  /// In en, this message translates to:
  /// **'Concreting'**
  String get diaryWorkConcrete;

  /// No description provided for @diaryWorkFormwork.
  ///
  /// In en, this message translates to:
  /// **'Formwork'**
  String get diaryWorkFormwork;

  /// No description provided for @diaryWorkExcavation.
  ///
  /// In en, this message translates to:
  /// **'Excavation'**
  String get diaryWorkExcavation;

  /// No description provided for @diaryWorkPlaster.
  ///
  /// In en, this message translates to:
  /// **'Plaster'**
  String get diaryWorkPlaster;

  /// No description provided for @diaryWeatherSunny.
  ///
  /// In en, this message translates to:
  /// **'Sunny'**
  String get diaryWeatherSunny;

  /// No description provided for @diaryWeatherCloudy.
  ///
  /// In en, this message translates to:
  /// **'Cloudy'**
  String get diaryWeatherCloudy;

  /// No description provided for @diaryWeatherRain.
  ///
  /// In en, this message translates to:
  /// **'Rain'**
  String get diaryWeatherRain;

  /// No description provided for @diaryWeatherSnow.
  ///
  /// In en, this message translates to:
  /// **'Snow'**
  String get diaryWeatherSnow;

  /// No description provided for @diaryReasonWeather.
  ///
  /// In en, this message translates to:
  /// **'Weather'**
  String get diaryReasonWeather;

  /// No description provided for @diaryReasonMaterial.
  ///
  /// In en, this message translates to:
  /// **'Material'**
  String get diaryReasonMaterial;

  /// No description provided for @diaryReasonBreakdown.
  ///
  /// In en, this message translates to:
  /// **'Breakdown'**
  String get diaryReasonBreakdown;

  /// No description provided for @diaryReasonCustomer.
  ///
  /// In en, this message translates to:
  /// **'Customer'**
  String get diaryReasonCustomer;

  /// No description provided for @diaryReasonOther.
  ///
  /// In en, this message translates to:
  /// **'Other'**
  String get diaryReasonOther;

  /// No description provided for @diaryReminderSwitch.
  ///
  /// In en, this message translates to:
  /// **'Remind me to write the diary'**
  String get diaryReminderSwitch;

  /// No description provided for @diaryReminderHint.
  ///
  /// In en, this message translates to:
  /// **'Left out on a day whose diary you have locked.'**
  String get diaryReminderHint;

  /// No description provided for @diaryReminderTitle.
  ///
  /// In en, this message translates to:
  /// **'Site diary'**
  String get diaryReminderTitle;

  /// No description provided for @diaryReminderBody.
  ///
  /// In en, this message translates to:
  /// **'Take a picture and write what was done today.'**
  String get diaryReminderBody;
}

class _AppLocalizationsDelegate
    extends LocalizationsDelegate<AppLocalizations> {
  const _AppLocalizationsDelegate();

  @override
  Future<AppLocalizations> load(Locale locale) {
    return SynchronousFuture<AppLocalizations>(lookupAppLocalizations(locale));
  }

  @override
  bool isSupported(Locale locale) =>
      <String>['en', 'sr'].contains(locale.languageCode);

  @override
  bool shouldReload(_AppLocalizationsDelegate old) => false;
}

AppLocalizations lookupAppLocalizations(Locale locale) {
  // Lookup logic when only language code is specified.
  switch (locale.languageCode) {
    case 'en':
      return AppLocalizationsEn();
    case 'sr':
      return AppLocalizationsSr();
  }

  throw FlutterError(
    'AppLocalizations.delegate failed to load unsupported locale "$locale". This is likely '
    'an issue with the localizations generation tool. Please file an issue '
    'on GitHub with a reproducible sample app and the gen-l10n configuration '
    'that was used.',
  );
}
