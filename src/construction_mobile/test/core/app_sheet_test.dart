import 'package:construction_mobile/core/theme/sheet_motion.dart';
import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';

void main() {
  testWidgets('the bottom button of a sheet opened inside a tab is not under the floating bar', (tester) async {
    var confirmed = false;
    var barTapped = false;

    await tester.pumpWidget(MaterialApp(
      home: Scaffold(
        extendBody: true,
        bottomNavigationBar: GestureDetector(
          behavior: HitTestBehavior.opaque,
          onTap: () => barTapped = true,
          child: const SizedBox(height: 90, width: double.infinity),
        ),
        body: Navigator(
          onGenerateRoute: (_) => MaterialPageRoute<void>(
            builder: (context) => Center(
              child: TextButton(
                onPressed: () => showAppSheet<void>(
                  context: context,
                  builder: (_) => SizedBox(
                    height: 200,
                    child: Align(
                      alignment: Alignment.bottomCenter,
                      child: FilledButton(onPressed: () => confirmed = true, child: const Text('confirm')),
                    ),
                  ),
                ),
                child: const Text('open'),
              ),
            ),
          ),
        ),
      ),
    ));

    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();
    await tester.tap(find.text('confirm'));

    expect(confirmed, isTrue);
    expect(barTapped, isFalse);
  });
}
