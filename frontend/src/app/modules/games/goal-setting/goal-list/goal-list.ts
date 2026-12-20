import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, min, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import { GoalDto, GoalStatisticsDto, GoalType } from '../../api/games-api-types';
import { GoalSetting } from '../goal-setting';

const pageSize = 20;

const TYPE_LABELS: Record<GoalType, string> = {
  CollectXp: 'Collect XP',
  SolveLocationChallenges: 'Solve location challenges',
};

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-goal-list',
  styleUrl: './goal-list.scss',
  templateUrl: './goal-list.html',
})
export class GoalList {
  private readonly goalSetting = inject(GoalSetting);

  protected readonly statistics = httpResource<GoalStatisticsDto>(() => '/api/games/goals/statistics');

  protected readonly goals = httpResource<GoalDto[]>(() => '/api/games/goals');

  protected readonly page = signal(1);

  // The server returns the newest fulfilled and expired goals first.
  protected readonly history = httpResource<PageResult<GoalDto>>(
    () => `/api/games/goals/history?page=${this.page()}&pageSize=${pageSize}`,
  );

  protected readonly form = form(
    signal({
      type: 'CollectXp' as GoalType,
      targetValue: null as number | null,
      deadline: '',
    }),
    (path) => {
      required(path.targetValue, { message: 'Target value is required.' });
      min(path.targetValue, 1, { message: 'Target value must be greater than 0.' });
      required(path.deadline, { message: 'Deadline is required.' });
    },
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly actionPending = signal(false);
  protected readonly actionError = signal<string | null>(null);

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const targetValue = this.form.targetValue().value();
    if (targetValue === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.goalSetting.set({
        type: this.form.type().value(),
        targetValue,
        deadline: toUtc(this.form.deadline().value()),
      });
      this.form().reset({ type: 'CollectXp', targetValue: null, deadline: '' });
      this.goals.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not set the goal.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async remove(goalId: string): Promise<void> {
    this.actionPending.set(true);
    this.actionError.set(null);
    try {
      await this.goalSetting.remove(goalId);
      this.goals.reload();
    } catch (failure) {
      this.actionError.set(serverMessage(failure, 'Could not delete the goal.'));
      this.goals.reload();
    } finally {
      this.actionPending.set(false);
    }
  }

  protected isLastPage(totalCount: number): boolean {
    return this.page() * pageSize >= totalCount;
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }

  protected typeLabel(type: GoalType): string {
    return TYPE_LABELS[type];
  }

  protected formatPercentage(percentage: number | null): string {
    return percentage === null ? 'No finished goals yet' : `${Math.round(percentage)}% fulfilled`;
  }

  protected formatHours(hours: number | null): string {
    return hours === null ? 'No fulfilled goals yet' : `${hours.toFixed(1)} hours`;
  }

  protected formatTime(time: string): string {
    return new Date(time).toLocaleString();
  }

  // Counted from the moment the list was rendered; the page does not tick.
  protected remainingTime(deadline: string): string {
    const minutes = Math.floor((new Date(deadline).getTime() - Date.now()) / 60000);
    if (minutes <= 0) {
      return 'Deadline passed';
    }
    const days = Math.floor(minutes / (60 * 24));
    const hours = Math.floor((minutes % (60 * 24)) / 60);
    if (days > 0) {
      return `${days} d ${hours} h left`;
    }
    return `${hours} h ${minutes % 60} min left`;
  }
}

// The date-time field holds a local time without a zone; the server expects UTC.
function toUtc(localDateTime: string): string {
  return new Date(localDateTime).toISOString();
}
