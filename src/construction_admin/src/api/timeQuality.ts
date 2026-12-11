import { request } from './client';

export interface TimeQualityCounts {
  finished: number;
  running: number;
  autoClosed: number;
  endWithoutLocation: number;
  endWithLocation: number;
  endInside: number;
  endOutside: number;
  long: number;
  short: number;
  viaWeb: number;
  late: number;
  lateJudged: number;
}

export interface TimeQualityWorker {
  employeeId: string;
  name: string;
  counts: TimeQualityCounts;
}

export interface TimeQualitySite {
  projectId: string | null;
  name: string;
  hasCoordinates: boolean;
  startTime: string | null;
  counts: TimeQualityCounts;
}

export interface TimeQuality {
  from: string;
  to: string;
  totals: TimeQualityCounts;
  workers: TimeQualityWorker[];
  sites: TimeQualitySite[];
  sitesInPeriod: number;
  sitesWithCoordinates: number;
  sitesWithStartTime: number;
}

export interface TimeQualityShift {
  id: string;
  startedAt: string;
  endedAt: string | null;
  breakMinutes: number;
  site: string | null;
  viaWeb: boolean;
  flags: string[];
}

export interface TimeQualityMessage {
  sentAt: string;
  title: string;
  body: string;
  read: boolean;
}

export interface TimeQualityWorkerDetail {
  employeeId: string;
  name: string;
  canBeNotified: boolean;
  from: string;
  to: string;
  counts: TimeQualityCounts;
  shifts: TimeQualityShift[];
  messages: TimeQualityMessage[];
}

export const timeQualityApi = {
  worker: (employeeId: string, params: { from: string; to: string }) =>
    request<TimeQualityWorkerDetail>({ method: 'GET', url: `/api/v1/timeentries/quality/${employeeId}`, params }),

  /** A free-typed message to one worker; the office's way of drawing attention to a clock-out. */
  notify: (data: { employeeId: string; title: string; body: string; requiresAcknowledgment: boolean }) =>
    request<void>({ method: 'POST', url: '/api/v1/notifications/notify-employee', data }),

  get: (params: { from: string; to: string }) =>
    request<TimeQuality>({ method: 'GET', url: '/api/v1/timeentries/quality', params }),
};
