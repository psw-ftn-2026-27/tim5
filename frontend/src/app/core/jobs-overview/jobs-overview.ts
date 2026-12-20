import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { serverMessage } from '../../shared/util/server-message';
import {
  JobDetailsDto,
  JobOverviewDto,
  JobsOverviewDto,
  ScheduledJobStatus,
} from './jobs-overview-api-types';
import { JobsOverviewService } from './jobs-overview-service';

const PAGE_SIZE = 20;

const STATUS_LABELS: Record<ScheduledJobStatus, string> = {
  Scheduled: 'Zakazan',
  Executed: 'Izvršen',
  Cancelled: 'Otkazan',
  Failed: 'Neuspešan',
};

@Component({
  selector: 'app-jobs-overview',
  styleUrl: './jobs-overview.scss',
  templateUrl: './jobs-overview.html',
})
export class JobsOverview {
  private readonly jobsOverviewService = inject(JobsOverviewService);

  protected readonly page = signal(1);

  // The server does not push changes, so the page shows a new state only after a reload.
  protected readonly overview = httpResource<JobsOverviewDto>(
    () => `/api/platform/jobs?page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );

  // The failed job whose details section is open, or null before any is clicked.
  protected readonly selectedId = signal<string | null>(null);

  protected readonly details = httpResource<JobDetailsDto>(() => {
    const id = this.selectedId();
    return id ? `/api/platform/jobs/${id}` : undefined;
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly retried = signal(false);

  // Only a failed job has details to show and can be retried.
  protected select(job: JobOverviewDto): void {
    if (job.status !== 'Failed') {
      return;
    }
    this.selectedId.set(job.id);
    this.error.set(null);
    this.retried.set(false);
  }

  // The retry is a background job, so success means only that the job was handed over again.
  protected async retry(): Promise<void> {
    const id = this.selectedId();
    if (id === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    this.retried.set(false);
    try {
      await this.jobsOverviewService.retry(id);
      this.retried.set(true);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Ponovno pokretanje posla nije uspelo.'));
    } finally {
      this.pending.set(false);
      this.overview.reload();
    }
  }

  protected refresh(): void {
    this.retried.set(false);
    this.overview.reload();
    this.details.reload();
  }

  protected isLastPage(totalCount: number): boolean {
    return this.page() * PAGE_SIZE >= totalCount;
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }

  protected statusLabel(status: ScheduledJobStatus): string {
    return STATUS_LABELS[status];
  }

  protected localTime(time: string): string {
    return new Date(time).toLocaleString();
  }
}
