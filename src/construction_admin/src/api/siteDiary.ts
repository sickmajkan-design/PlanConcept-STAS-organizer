import { request } from './client';
import { idempotencyHeaders } from './idempotency';

export type DiaryStatus = 'Draft' | 'Locked';
export type DiaryWeather = 'Sunny' | 'Cloudy' | 'Rain' | 'Snow';
export type DiaryWorkType = 'Rebar' | 'Masonry' | 'Concrete' | 'Formwork' | 'Excavation' | 'Plaster';
export type DiaryStallReason = 'Weather' | 'Material' | 'Breakdown' | 'Customer' | 'Other';
export type DiaryCellState = 'NoWork' | 'Missing' | 'Draft' | 'Locked';

export const DIARY_WEATHER: DiaryWeather[] = ['Sunny', 'Cloudy', 'Rain', 'Snow'];
export const DIARY_WORK_TYPES: DiaryWorkType[] = ['Rebar', 'Masonry', 'Concrete', 'Formwork', 'Excavation', 'Plaster'];
export const DIARY_STALL_REASONS: DiaryStallReason[] = ['Weather', 'Material', 'Breakdown', 'Customer', 'Other'];

export interface DiaryStall {
  reason: DiaryStallReason;
  minutes: number;
  note: string | null;
}

export interface DiaryPhoto {
  id: string;
  clientId: string;
  fileName: string;
  sizeBytes: number;
  takenAt: string | null;
  caption: string | null;
}

/** The part of a day nobody types. */
export interface DiaryNumbers {
  workers: number;
  positions: { position: string; count: number }[];
  minutes: number;
  runningShifts: number;
  equipment: string[];
}

export interface DiaryPerson {
  id: string;
  name: string;
  position: string;
}

export interface DiaryFields {
  workText: string | null;
  workTypes: DiaryWorkType[];
  weather: DiaryWeather | null;
  materialNote: string | null;
  visitorsNote: string | null;
  incidentNote: string | null;
  stalls: DiaryStall[];
}

export interface DiaryDay extends DiaryFields {
  projectId: string;
  projectName: string;
  date: string;
  exists: boolean;
  status: DiaryStatus;
  photos: DiaryPhoto[];
  version: number | null;
  lockedAt: string | null;
  lockedByName: string | null;
  unlockReason: string | null;
  live: DiaryNumbers;
  snapshot: DiaryNumbers | null;
  mismatch: { scheduledWithoutShift: DiaryPerson[]; shiftWithoutSchedule: DiaryPerson[] };
}

export interface DiaryMonthDay {
  date: string;
  exists: boolean;
  status: DiaryStatus;
  workers: number;
  minutes: number;
  runningShifts: number;
  stallMinutes: number;
  photos: number;
}

export interface DiaryOverview {
  days: string[];
  sites: { projectId: string; projectName: string; days: DiaryCellState[] }[];
}

const base = (projectId: string) => `/api/v1/projects/${projectId}/diary`;

export const siteDiaryApi = {
  month: (projectId: string, year: number, month: number) =>
    request<DiaryMonthDay[]>({ method: 'GET', url: base(projectId), params: { year, month } }),

  day: (projectId: string, date: string) => request<DiaryDay>({ method: 'GET', url: `${base(projectId)}/${date}` }),

  save: (projectId: string, date: string, fields: DiaryFields & { version: number | null }, key: string) =>
    request<void>({
      method: 'PUT',
      url: `${base(projectId)}/${date}`,
      data: fields,
      headers: idempotencyHeaders(key),
    }),

  lock: (projectId: string, date: string) => request<void>({ method: 'POST', url: `${base(projectId)}/${date}/lock` }),

  unlock: (projectId: string, date: string, reason: string | null) =>
    request<void>({ method: 'POST', url: `${base(projectId)}/${date}/unlock`, data: { reason } }),

  addPhoto: (projectId: string, date: string, file: File, clientId: string) => {
    const form = new FormData();
    form.append('clientId', clientId);
    form.append('takenAt', new Date(file.lastModified).toISOString());
    form.append('file', file);

    return request<string>({ method: 'POST', url: `${base(projectId)}/${date}/photos`, data: form });
  },

  deletePhoto: (projectId: string, date: string, photoId: string) =>
    request<void>({ method: 'DELETE', url: `${base(projectId)}/${date}/photos/${photoId}` }),

  photoBlob: (projectId: string, date: string, photoId: string) =>
    request<Blob>({ method: 'GET', url: `${base(projectId)}/${date}/photos/${photoId}/content`, responseType: 'blob' }),

  overview: (branchId?: string) =>
    request<DiaryOverview>({ method: 'GET', url: '/api/v1/diary/overview', params: { branchId } }),
};
