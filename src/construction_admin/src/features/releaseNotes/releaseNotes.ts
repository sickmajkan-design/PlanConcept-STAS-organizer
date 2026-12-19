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
export const RELEASE_ID = '2026-12-19.113';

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
    id: 'signin1219',
    titleKey: 'releaseNotes.signin1219.title',
    itemKeys: ['releaseNotes.signin1219.refresh', 'releaseNotes.signin1219.retry', 'releaseNotes.signin1219.unsent', 'releaseNotes.signin1219.diary'],
    audience: (user) => user.role !== 'Worker',
  },
  {
    id: 'diary1212',
    titleKey: 'releaseNotes.diary1212.title',
    itemKeys: ['releaseNotes.diary1212.entry', 'releaseNotes.diary1212.filled', 'releaseNotes.diary1212.lock', 'releaseNotes.diary1212.phone'],
    audience: (user) => canManageAssignments(user) || user.role === 'Foreman' || user.role === 'ProjectManager',
  },
  {
    id: 'app1143',
    titleKey: 'releaseNotes.app1143.title',
    itemKeys: ['releaseNotes.app1143.sheets', 'releaseNotes.app1143.rent'],
    audience: (user) => canManageAssignments(user) || user.role === 'Foreman' || user.role === 'ProjectManager',
  },
  {
    id: 'access1212',
    titleKey: 'releaseNotes.access1212.title',
    itemKeys: ['releaseNotes.access1212.money', 'releaseNotes.access1212.sites', 'releaseNotes.access1212.phone'],
    audience: (user) => canManageAssignments(user) || user.role === 'Foreman' || user.role === 'ProjectManager',
  },
  {
    id: 'housingTemplate1212',
    titleKey: 'releaseNotes.housingTemplate1212.title',
    itemKeys: ['releaseNotes.housingTemplate1212.template', 'releaseNotes.housingTemplate1212.creates', 'releaseNotes.housingTemplate1212.guide'],
    audience: canManageAssignments,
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
