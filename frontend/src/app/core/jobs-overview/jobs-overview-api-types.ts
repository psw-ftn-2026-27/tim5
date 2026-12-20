import { PageResult } from '../../shared/api/page-result';

export type ScheduledJobStatus = 'Scheduled' | 'Executed' | 'Cancelled' | 'Failed';

export interface JobOverviewDto {
  id: string;
  kind: string;
  subjectId: string;
  runAt: string;
  status: ScheduledJobStatus;
  executedAt: string | null;
}

export interface PeriodicJobDto {
  kind: string;
  lastExecutedAt: string | null;
}

export interface JobsOverviewDto {
  jobs: PageResult<JobOverviewDto>;
  periodicJobs: PeriodicJobDto[];
}

export interface JobFailureDto {
  failedAt: string;
  exceptionType: string;
  exceptionMessage: string;
}

export interface JobDetailsDto {
  attemptCount: number;
  failures: JobFailureDto[];
}
