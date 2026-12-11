import type { User } from '../../api/types';
import { canManageAssignments } from '../../auth/authHelpers';
import type { MessageKey } from '../../i18n/en';

/**
 * The id of the release the notes describe. Change it, and write the new notes
 * below, when there is something people using the platform should be told about;
 * everybody sees the dialog once more, and only once.
 *
 * Keep the sections of the last five releases only. The dialog is a summary of
 * what changed recently, not a changelog: when a release is added, drop the
 * sections older than the fifth (and their `releaseNotes.*` keys in i18n).
 */
export const RELEASE_ID = '2026-12-11.101';

/** The day of the release, `YYYY-MM-DD`, read from {@link RELEASE_ID}. */
export const RELEASE_DATE = RELEASE_ID.slice(0, 10);

export interface ReleaseSection {
  id: string;
  titleKey: MessageKey;
  itemKeys: MessageKey[];
  /** Who the section is for. A section nobody in the audience needs is not shown to them. */
  audience: (user: User) => boolean;
}

export const releaseSections: ReleaseSection[] = [
  {
    id: 'hours1203',
    titleKey: 'releaseNotes.hours1203.title',
    itemKeys: ['releaseNotes.hours1203.day', 'releaseNotes.hours1203.widget', 'releaseNotes.hours1203.close'],
    audience: (user) => canManageAssignments(user) || user.role === 'Foreman',
  },
  {
    id: 'activity1204',
    titleKey: 'releaseNotes.activity1204.title',
    itemKeys: ['releaseNotes.activity1204.screen', 'releaseNotes.activity1204.alert'],
    audience: (user) => user.role === 'SuperAdmin',
  },
  {
    id: 'security1204',
    titleKey: 'releaseNotes.security1204.title',
    itemKeys: ['releaseNotes.security1204.history', 'releaseNotes.security1204.notice', 'releaseNotes.security1204.keep'],
    audience: (user) => user.role === 'SuperAdmin',
  },
  {
    id: 'refusals1204',
    titleKey: 'releaseNotes.refusals1204.title',
    itemKeys: ['releaseNotes.refusals1204.branches'],
    audience: (user) => user.role === 'SuperAdmin',
  },
  {
    id: 'horizon1211',
    titleKey: 'releaseNotes.horizon1211.title',
    itemKeys: ['releaseNotes.horizon1211.ahead'],
    audience: (user) => canManageAssignments(user) || user.role === 'Foreman',
  },
];

/** The sections this account should be told about, in order. */
export function sectionsFor(user: User): ReleaseSection[] {
  return releaseSections.filter((section) => section.audience(user));
}

function storageKey(userId: string): string {
  return `releaseNotes.seen.${userId}`;
}

/** Whether this account has already dismissed these notes. Storage that cannot be read counts as "not seen". */
export function hasSeen(userId: string): boolean {
  try {
    return window.localStorage.getItem(storageKey(userId)) === RELEASE_ID;
  } catch {
    return false;
  }
}

export function markSeen(userId: string): void {
  try {
    window.localStorage.setItem(storageKey(userId), RELEASE_ID);
  } catch {
    // Storage blocked: the notes will show again next time, which is harmless.
  }
}
