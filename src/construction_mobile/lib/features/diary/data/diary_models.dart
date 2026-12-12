/// The API's values, kept as the strings it sends; the screens translate them.
const diaryWorkTypes = ['Rebar', 'Masonry', 'Concrete', 'Formwork', 'Excavation', 'Plaster'];
const diaryWeathers = ['Sunny', 'Cloudy', 'Rain', 'Snow'];
const diaryStallReasons = ['Weather', 'Material', 'Breakdown', 'Customer', 'Other'];

/// `h:mm`, the way hours are shown everywhere.
String diaryHours(int minutes) => '${minutes ~/ 60}:${(minutes % 60).toString().padLeft(2, '0')}';

class DiaryStall {
  const DiaryStall({required this.reason, required this.minutes, this.note});

  factory DiaryStall.fromJson(Map<String, dynamic> json) => DiaryStall(
        reason: json['reason'] as String,
        minutes: json['minutes'] as int,
        note: json['note'] as String?,
      );

  final String reason;
  final int minutes;
  final String? note;

  Map<String, dynamic> toJson() => {'reason': reason, 'minutes': minutes, 'note': note};

  DiaryStall copyWith({String? reason, int? minutes}) =>
      DiaryStall(reason: reason ?? this.reason, minutes: minutes ?? this.minutes, note: note);
}

/// The part of a day a person types.
class DiaryFields {
  const DiaryFields({
    this.workText,
    this.workTypes = const [],
    this.weather,
    this.materialNote,
    this.visitorsNote,
    this.incidentNote,
    this.stalls = const [],
  });

  factory DiaryFields.fromJson(Map<String, dynamic> json) => DiaryFields(
        workText: json['workText'] as String?,
        workTypes: [for (final w in json['workTypes'] as List<dynamic>? ?? const []) w as String],
        weather: json['weather'] as String?,
        materialNote: json['materialNote'] as String?,
        visitorsNote: json['visitorsNote'] as String?,
        incidentNote: json['incidentNote'] as String?,
        stalls: [
          for (final s in json['stalls'] as List<dynamic>? ?? const [])
            DiaryStall.fromJson(s as Map<String, dynamic>),
        ],
      );

  final String? workText;
  final List<String> workTypes;
  final String? weather;
  final String? materialNote;
  final String? visitorsNote;
  final String? incidentNote;
  final List<DiaryStall> stalls;

  /// What the server asks for before a day can be locked.
  bool get describesWork => (workText?.trim().isNotEmpty ?? false) || workTypes.isNotEmpty;

  Map<String, dynamic> toJson() => {
        'workText': workText,
        'workTypes': workTypes,
        'weather': weather,
        'materialNote': materialNote,
        'visitorsNote': visitorsNote,
        'incidentNote': incidentNote,
        'stalls': [for (final s in stalls) s.toJson()],
      };

  /// Null is passed through [clear] because a null argument means "keep".
  DiaryFields copyWith({
    String? workText,
    List<String>? workTypes,
    String? weather,
    String? materialNote,
    String? visitorsNote,
    String? incidentNote,
    List<DiaryStall>? stalls,
    bool clearWeather = false,
  }) =>
      DiaryFields(
        workText: workText ?? this.workText,
        workTypes: workTypes ?? this.workTypes,
        weather: clearWeather ? null : weather ?? this.weather,
        materialNote: materialNote ?? this.materialNote,
        visitorsNote: visitorsNote ?? this.visitorsNote,
        incidentNote: incidentNote ?? this.incidentNote,
        stalls: stalls ?? this.stalls,
      );

  /// Whether the server would store the two the same: blank is nothing, and it sorts the work types.
  bool sameAs(DiaryFields other) {
    String clean(String? v) => v?.trim() ?? '';
    Set<String> stallKeys(List<DiaryStall> all) =>
        {for (final s in all) '${s.reason}|${s.minutes}|${clean(s.note)}'};

    return clean(workText) == clean(other.workText) &&
        workTypes.toSet().length == other.workTypes.toSet().length &&
        workTypes.toSet().containsAll(other.workTypes) &&
        weather == other.weather &&
        clean(materialNote) == clean(other.materialNote) &&
        clean(visitorsNote) == clean(other.visitorsNote) &&
        clean(incidentNote) == clean(other.incidentNote) &&
        stalls.length == other.stalls.length &&
        stallKeys(stalls).containsAll(stallKeys(other.stalls));
  }
}

class DiaryPhoto {
  const DiaryPhoto({required this.id, required this.clientId, this.takenAt});

  factory DiaryPhoto.fromJson(Map<String, dynamic> json) => DiaryPhoto(
        id: json['id'] as String,
        clientId: json['clientId'] as String,
        takenAt: json['takenAt'] == null ? null : DateTime.parse(json['takenAt'] as String),
      );

  final String id;
  final String clientId;
  final DateTime? takenAt;
}

class DiaryNumbers {
  const DiaryNumbers({
    this.workers = 0,
    this.minutes = 0,
    this.runningShifts = 0,
    this.positions = const [],
    this.equipment = const [],
  });

  factory DiaryNumbers.fromJson(Map<String, dynamic> json) => DiaryNumbers(
        workers: json['workers'] as int,
        minutes: json['minutes'] as int,
        runningShifts: json['runningShifts'] as int,
        positions: [
          for (final p in json['positions'] as List<dynamic>) '${(p as Map)['position']} ${p['count']}',
        ],
        equipment: [for (final e in json['equipment'] as List<dynamic>) e as String],
      );

  final int workers;
  final int minutes;
  final int runningShifts;
  final List<String> positions;
  final List<String> equipment;
}

/// A day as the server has it.
class DiaryDay {
  const DiaryDay({
    required this.date,
    this.exists = false,
    this.locked = false,
    this.fields = const DiaryFields(),
    this.photos = const [],
    this.version,
    this.lockedByName,
    this.lockedAt,
    this.numbers,
    this.noShift = const [],
    this.notScheduled = const [],
  });

  factory DiaryDay.fromJson(Map<String, dynamic> json) {
    final locked = json['status'] == 'Locked';
    final mismatch = json['mismatch'] as Map<String, dynamic>?;
    List<String> names(String key) =>
        [for (final p in mismatch?[key] as List<dynamic>? ?? const []) (p as Map)['name'] as String];

    return DiaryDay(
      date: json['date'] as String,
      exists: json['exists'] as bool,
      locked: locked,
      fields: DiaryFields.fromJson(json),
      photos: [for (final p in json['photos'] as List<dynamic>) DiaryPhoto.fromJson(p as Map<String, dynamic>)],
      version: json['version'] as int?,
      lockedByName: json['lockedByName'] as String?,
      lockedAt: json['lockedAt'] == null ? null : DateTime.parse(json['lockedAt'] as String),
      numbers: DiaryNumbers.fromJson((json['snapshot'] ?? json['live']) as Map<String, dynamic>),
      noShift: names('scheduledWithoutShift'),
      notScheduled: names('shiftWithoutSchedule'),
    );
  }

  final String date;
  final bool exists;
  final bool locked;
  final DiaryFields fields;
  final List<DiaryPhoto> photos;
  final int? version;
  final String? lockedByName;
  final DateTime? lockedAt;
  final DiaryNumbers? numbers;
  final List<String> noShift;
  final List<String> notScheduled;
}

class DiaryMonthDay {
  const DiaryMonthDay({
    required this.date,
    this.exists = false,
    this.locked = false,
    this.workers = 0,
    this.minutes = 0,
    this.photos = 0,
  });

  factory DiaryMonthDay.fromJson(Map<String, dynamic> json) => DiaryMonthDay(
        date: json['date'] as String,
        exists: json['exists'] as bool,
        locked: json['status'] == 'Locked',
        workers: json['workers'] as int,
        minutes: json['minutes'] as int,
        photos: json['photos'] as int,
      );

  final String date;
  final bool exists;
  final bool locked;
  final int workers;
  final int minutes;
  final int photos;
}
