import type { BackupItem } from '../../api/system';
import type { useT } from '../../i18n/useI18n';
import { formatDateTime } from '../../utils/formatting';

/** "yes", or for a copy somebody pulled to their own computer, where and when. */
export function offsiteText(
  item: BackupItem,
  t: ReturnType<typeof useT>,
  when: (iso: string) => string = formatDateTime,
): string {
  return item.offsiteKind === 'laptop' && item.offsiteAtUtc
    ? t('serverStatus.backupOnLaptop', { when: when(item.offsiteAtUtc) })
    : t('serverStatus.backupYes');
}
