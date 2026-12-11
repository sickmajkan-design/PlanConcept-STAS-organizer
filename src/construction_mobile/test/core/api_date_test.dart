import 'package:construction_mobile/core/utils/formatting.dart';
import 'package:flutter_test/flutter_test.dart';

void main() {
  test('a date goes to the API as the calendar day alone', () {
    // The server answers 400 to "2026-01-05T00:00:00.000" in a DateOnly field.
    expect(apiDate(DateTime(2026, 1, 5)), '2026-01-05');
    expect(apiDate(DateTime(2026, 12, 31, 23, 59, 59)), '2026-12-31');
  });
}
