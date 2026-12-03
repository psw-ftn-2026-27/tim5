export type ScheduledJobStatus = 'Scheduled' | 'Executed' | 'Cancelled';

export interface ScheduledJobDto {
  subjectId: string;
  runAt: string;
  status: ScheduledJobStatus;
  executedAt: string | null;
}

export interface JobsDemoDto {
  jobs: ScheduledJobDto[];
  periodicJobLastExecutedAt: string | null;
}

export interface DemoJobTimeDto {
  runAt: string;
}
