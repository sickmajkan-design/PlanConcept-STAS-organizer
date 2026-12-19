/// Mirrors the API's pagination envelope. Hand-written rather than generated
/// because the item type is generic.
class PagedList<T> {
  const PagedList({
    required this.items,
    required this.pageNumber,
    required this.pageSize,
    required this.totalCount,
    required this.totalPages,
    required this.hasNextPage,
    required this.hasPreviousPage,
  });

  final List<T> items;
  final int pageNumber;
  final int pageSize;
  final int totalCount;
  final int totalPages;
  final bool hasNextPage;
  final bool hasPreviousPage;

  factory PagedList.fromJson(
    Map<String, dynamic> json,
    T Function(Map<String, dynamic> item) itemFromJson,
  ) {
    final rawItems = (json['items'] as List<dynamic>? ?? const [])
        .cast<Map<String, dynamic>>()
        .map(itemFromJson)
        .toList();

    return PagedList<T>(
      items: rawItems,
      pageNumber: json['pageNumber'] as int? ?? 1,
      pageSize: json['pageSize'] as int? ?? rawItems.length,
      totalCount: json['totalCount'] as int? ?? rawItems.length,
      totalPages: json['totalPages'] as int? ?? 1,
      hasNextPage: json['hasNextPage'] as bool? ?? false,
      hasPreviousPage: json['hasPreviousPage'] as bool? ?? false,
    );
  }
}

/// The largest page the server serves; a bigger one is refused with a 400.
const int maxServerPageSize = 100;

/// Every row of a list the server serves a page at a time, for a picker. Asking for one page of 200 was refused,
/// and one page of 100 would leave out the 101st row. The first page is fetched alone, so a short list is one request.
Future<List<T>> loadAllPages<T>(
  Future<PagedList<T>> Function(int pageNumber) load, {
  int maxPages = 20,
}) async {
  final first = await load(1);
  final items = [...first.items];

  for (var page = 2; page <= first.totalPages && page <= maxPages; page++) {
    items.addAll((await load(page)).items);
  }

  return items;
}
