import { request } from './client';

export interface ActivityPerson {
  userId: string;
  name: string;
  email: string;
  role: string;
  lastLoginAt: string | null;
  changes: number;
  denied: number;
}

export interface ActivityEvent {
  occurredAt: string;
  userId: string;
  name: string;
  kind: 'Login' | 'Change' | 'Viewed' | 'Export' | 'Denied';
  action: string | null;
  entity: string | null;
  subject: string | null;
  fields: string[] | null;
  method: string | null;
  route: string | null;
  client: 'web' | 'app' | null;
  reason: string | null;
}

export interface ActivityDenied {
  userId: string;
  name: string;
  role: string;
  method: string;
  route: string;
  count: number;
  lastAt: string;
  reason: string | null;
}

export interface ActivityAlert {
  userId: string;
  name: string;
  role: string;
  count: number;
  from: string;
  to: string;
}

export interface Activity {
  activePeople: number;
  changes: number;
  logins: number;
  failedLogins: number;
  denied: number;
  people: ActivityPerson[];
  log: ActivityEvent[];
  logTruncated: boolean;
  deniedRequests: ActivityDenied[];
  alerts: ActivityAlert[];
}

export interface ActivityParams {
  from: string;
  to: string;
  role?: string;
  userId?: string;
}

export const activityApi = {
  get: (params: ActivityParams) => request<Activity>({ method: 'GET', url: '/api/v1/activity', params }),
};
