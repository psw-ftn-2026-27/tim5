import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { serverMessage } from '../../shared/util/server-message';
import { JobsDemoDto, ScheduledJobStatus } from './jobs-demo-api-types';
import { JobsDemoService } from './jobs-demo-service';

const STATUS_LABELS: Record<ScheduledJobStatus, string> = {
  Scheduled: 'Zakazan',
  Executed: 'Izvršen',
  Cancelled: 'Otkazan',
};

@Component({
  imports: [FormField],
  selector: 'app-jobs-demo',
  styleUrl: './jobs-demo.scss',
  templateUrl: './jobs-demo.html',
})
export class JobsDemo {
  private readonly jobsDemoService = inject(JobsDemoService);

  // The server does not push changes, so the page shows a new state only after a reload.
  protected readonly demo = httpResource<JobsDemoDto>(() => '/api/platform/jobs-demo');

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // A time in the past is allowed: such a job runs right away.
  protected readonly scheduleForm = form(signal({ runAt: '' }), (path) => {
    required(path.runAt, { message: 'Vreme je obavezno.' });
  });

  // The subject of the job whose move section is open, or null when it is closed.
  protected readonly movingSubjectId = signal<string | null>(null);

  protected readonly moveForm = form(signal({ runAt: '' }), (path) => {
    required(path.runAt, { message: 'Novo vreme je obavezno.' });
  });

  protected async schedule(event: Event): Promise<void> {
    event.preventDefault();
    const runAt = this.scheduleForm.runAt().value();
    if (runAt === '') {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.jobsDemoService.schedule(crypto.randomUUID(), { runAt: toUtc(runAt) });
      this.scheduleForm().reset({ runAt: '' });
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Zakazivanje posla nije uspelo.'));
    } finally {
      this.pending.set(false);
      this.demo.reload();
    }
  }

  protected openMove(subjectId: string): void {
    this.movingSubjectId.set(subjectId);
    this.moveForm().reset({ runAt: '' });
    this.error.set(null);
  }

  protected closeMove(): void {
    this.movingSubjectId.set(null);
  }

  protected async move(event: Event): Promise<void> {
    event.preventDefault();
    const subjectId = this.movingSubjectId();
    const runAt = this.moveForm.runAt().value();
    if (subjectId === null || runAt === '') {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.jobsDemoService.schedule(subjectId, { runAt: toUtc(runAt) });
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Pomeranje posla nije uspelo.'));
    } finally {
      this.pending.set(false);
      this.movingSubjectId.set(null);
      this.demo.reload();
    }
  }

  protected async cancel(subjectId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.jobsDemoService.cancel(subjectId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Otkazivanje posla nije uspelo.'));
    } finally {
      this.pending.set(false);
      this.movingSubjectId.set(null);
      this.demo.reload();
    }
  }

  protected refresh(): void {
    this.demo.reload();
  }

  protected statusLabel(status: ScheduledJobStatus): string {
    return STATUS_LABELS[status];
  }

  protected localTime(time: string): string {
    return new Date(time).toLocaleString();
  }
}

// The date-time field holds a local time without a zone; the server expects UTC.
function toUtc(localDateTime: string): string {
  return new Date(localDateTime).toISOString();
}
