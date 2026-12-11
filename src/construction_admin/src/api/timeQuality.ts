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

export const timeQualityApi = {
  get: (params: { from: string; to: string }) =>
    request<TimeQuality>({ method: 'GET', url: '/api/v1/timeentries/quality', params }),
};
