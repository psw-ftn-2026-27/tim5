import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { DeadlineDto } from '../../api/games-api-types';
import { DeadlineCard } from '../deadline-card/deadline-card';
import { DeadlineTracking } from '../deadline-tracking';

@Component({
  imports: [DeadlineCard, FormField, RouterLink],
  selector: 'app-my-deadlines',
  styleUrl: './my-deadlines.scss',
  templateUrl: './my-deadlines.html',
})
export class MyDeadlines {
  private readonly deadlineTracking = inject(DeadlineTracking);

  // The server returns the deadlines with the least remaining time first.
  protected readonly deadlines = httpResource<DeadlineDto[]>(() => '/api/games/deadlines');

  protected readonly form = form(signal({ atRiskOnly: false }));

  // The server decides which deadline is at risk; the page only narrows the loaded list.
  protected readonly shownDeadlines = computed(() => {
    const deadlines = this.deadlines.value() ?? [];
    return this.form.atRiskOnly().value()
      ? deadlines.filter((deadline) => deadline.isAtRisk)
      : deadlines;
  });

  protected readonly pending = signal(false);

  // The message of the last failed command, shown next to the deadline it was about.
  protected readonly commandError = signal<{ deadlineId: string; message: string } | null>(null);

  // A failed command whose deadline is no longer on the reloaded list shows its message above the list.
  protected readonly errorAboveList = computed(() => {
    const error = this.commandError();
    if (error === null || this.deadlines.isLoading()) {
      return null;
    }
    const deadlines = this.deadlines.value() ?? [];
    return deadlines.some((deadline) => deadline.deadlineId === error.deadlineId)
      ? null
      : error.message;
  });

  protected async setReminder(deadline: DeadlineDto, hoursBefore: number): Promise<void> {
    this.pending.set(true);
    this.commandError.set(null);
    try {
      await this.deadlineTracking.setReminder({
        kind: deadline.kind,
        deadlineId: deadline.deadlineId,
        hoursBefore,
      });
    } catch (failure) {
      this.commandError.set({
        deadlineId: deadline.deadlineId,
        message: serverMessage(failure, 'Could not set the reminder.'),
      });
    } finally {
      this.pending.set(false);
      this.deadlines.reload();
    }
  }

  protected async removeReminder(deadline: DeadlineDto): Promise<void> {
    this.pending.set(true);
    this.commandError.set(null);
    try {
      await this.deadlineTracking.removeReminder({
        kind: deadline.kind,
        deadlineId: deadline.deadlineId,
      });
    } catch (failure) {
      this.commandError.set({
        deadlineId: deadline.deadlineId,
        message: serverMessage(failure, 'Could not remove the reminder.'),
      });
    } finally {
      this.pending.set(false);
      this.deadlines.reload();
    }
  }

  protected errorFor(deadline: DeadlineDto): string | null {
    const error = this.commandError();
    return error !== null && error.deadlineId === deadline.deadlineId ? error.message : null;
  }
}
