import 'package:construction_mobile/core/models/paged_list.dart';
import 'package:flutter_test/flutter_test.dart';

PagedList<int> _page(int number, int totalPages, List<int> items) => PagedList<int>(
      items: items,
      pageNumber: number,
      pageSize: 2,
      totalCount: 5,
      totalPages: totalPages,
      hasNextPage: number < totalPages,
      hasPreviousPage: number > 1,
    );

void main() {
  test('one request when everything fits on the first page', () async {
    var calls = 0;
    final all = await loadAllPages((n) async {
      calls++;
      return _page(1, 1, [1, 2]);
    });
    expect(calls, 1);
    expect(all, [1, 2]);
  });

  test('joins the pages in order', () async {
    final pages = [_page(1, 3, [1, 2]), _page(2, 3, [3, 4]), _page(3, 3, [5])];
    expect(await loadAllPages((n) async => pages[n - 1]), [1, 2, 3, 4, 5]);
  });

  test('stops at the page cap', () async {
    var calls = 0;
    await loadAllPages((n) async {
      calls++;
      return _page(n, 100, [n]);
    }, maxPages: 3);
    expect(calls, 3);
  });

  test('a page is never larger than the server allows', () {
    expect(maxServerPageSize, 100);
  });
}
