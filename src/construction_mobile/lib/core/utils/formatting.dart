import '../../l10n/app_localizations.dart';
import '../time/company_time.dart';

/// Turns API enum names such as `ProjectManager` or `OnLeave` into
/// `Project Manager` / `On Leave` for display.
String humanizeEnum(String value) {
  return value
      .replaceAllMapped(
        RegExp('(?<=[a-z])[A-Z]'),
        (match) => ' ${match.group(0)}',
      )
      .trim();
}

/// Avatar initials from a name, falling back to the first character of
/// [fallback] (usually an email) when no name is available.
String initialsOf(String? firstName, String? lastName, {String? fallback}) {
  final first = firstName?.trim() ?? '';
  final last = lastName?.trim() ?? '';

  if (first.isNotEmpty && last.isNotEmpty) {
    return '${first[0]}${last[0]}'.toUpperCase();
  }

  final single = first.isNotEmpty ? first : last;

  if (single.isNotEmpty) {
    return single[0].toUpperCase();
  }

  final alternative = fallback?.trim() ?? '';
  return alternative.isEmpty ? '?' : alternative[0].toUpperCase();
}

String _twoDigits(int value) => value.toString().padLeft(2, '0');

/// A date as the API takes it (`DateOnly`): the calendar day, with no time and no zone, which the server refuses.
String apiDate(DateTime value) => '${value.year}-${_twoDigits(value.month)}-${_twoDigits(value.day)}';

/// Day-first date, the convention on site paperwork.
String formatDate(DateTime? value) {
  if (value == null) {
    return '—';
  }

  final local = value.isUtc ? CompanyTime.wallClock(value) : value;
  return '${_twoDigits(local.day)}.${_twoDigits(local.month)}.${local.year}.';
}

String formatDateTime(DateTime? value) {
  if (value == null) {
    return '—';
  }

  final local = value.isUtc ? CompanyTime.wallClock(value) : value;
  return '${formatDate(local)} ${_twoDigits(local.hour)}:${_twoDigits(local.minute)}';
}

/// `HH:MM` alone, for lists where the date is already on the row.
String formatTime(DateTime? value) {
  if (value == null) {
    return '—';
  }

  final local = value.isUtc ? CompanyTime.wallClock(value) : value;
  return '${_twoDigits(local.hour)}:${_twoDigits(local.minute)}';
}

/// Compact "how long ago" label for timestamps such as the last GPS fix.
String formatRelative(DateTime? value, AppLocalizations l10n) {
  if (value == null) {
    return l10n.relativeNever;
  }

  final elapsed = DateTime.now().toUtc().difference(value.toUtc());

  if (elapsed.isNegative || elapsed.inSeconds < 60) {
    return l10n.relativeJustNow;
  }

  if (elapsed.inMinutes < 60) {
    return l10n.relativeMinutes(elapsed.inMinutes);
  }

  if (elapsed.inHours < 24) {
    return l10n.relativeHours(elapsed.inHours);
  }

  if (elapsed.inDays < 7) {
    return l10n.relativeDays(elapsed.inDays);
  }

  return formatDate(value);
}

/// A money amount, to two decimals.
///
/// No currency symbol: the system stores one currency and never says which, so
/// printing a symbol would be the app inventing a fact the data does not
/// carry — and getting it wrong on the one deployment where it differs.
String formatAmount(double? value) {
  if (value == null) {
    return '—';
  }

  return value.toStringAsFixed(2);
}

/// A quantity, which unlike money may legitimately be a fraction of a unit.
///
/// Trailing zeroes are trimmed, so 60 litres reads as "60" rather than
/// "60.000" on a card where the space is already tight.
String formatQuantity(double? value) {
  if (value == null) {
    return '—';
  }

  final text = value.toStringAsFixed(3);

  if (!text.contains('.')) {
    return text;
  }

  return text.replaceFirst(RegExp(r'\.?0+$'), '');
}

/// A file size in bytes, in the coarsest readable unit.
String formatFileSize(int bytes) {
  if (bytes < 1024) {
    return '$bytes B';
  }

  if (bytes < 1024 * 1024) {
    return '${(bytes / 1024).round()} kB';
  }

  return '${(bytes / (1024 * 1024)).toStringAsFixed(1)} MB';
}
