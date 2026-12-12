import 'package:flutter/material.dart';

import '../l10n/app_locales.dart';
import '../network/api_exception.dart';

/// Whether a list was refused for lack of rights, so adding to it would be refused too.
bool isRefused(Object? error) => error is ApiException && error.statusCode == 403;

/// Says which part is closed to this account, and nothing about it.
Future<void> showNoRightDialog(BuildContext context, String what) => showDialog<void>(
      context: context,
      builder: (context) => AlertDialog(
        title: Text(context.l10n.noRightTitle),
        content: Text('$what\n\n${context.l10n.noRightFinance}'),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(context).pop(),
            child: Text(MaterialLocalizations.of(context).okButtonLabel),
          ),
        ],
      ),
    );
