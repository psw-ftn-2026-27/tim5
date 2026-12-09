import { httpResource } from '@angular/common/http';
import { Component, inject, input, signal } from '@angular/core';
import { FormField, form, min, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { GoalDto } from '../../api/games-api-types';
import { GoalSetting } from '../goal-setting';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-edit-goal',
  styleUrl: './edit-goal.scss',
  templateUrl: './edit-goal.html',
})
export class EditGoal {
  private readonly goalSetting = inject(GoalSetting);
  private readonly router = inject(Router);

  readonly id = input.required<string>();

  protected readonly goal = httpResource<GoalDto>(() => `/api/games/goals/${this.id()}`);

  protected readonly editing = signal(false);

  protected readonly form = form(
    signal({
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

  protected startEdit(goal: GoalDto): void {
    this.error.set(null);
    this.form().reset({
      targetValue: goal.targetValue,
      deadline: toLocalDateTime(goal.deadline),
    });
    this.editing.set(true);
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    const targetValue = this.form.targetValue().value();
    if (targetValue === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.goalSetting.change(this.id(), {
        targetValue,
        deadline: toUtc(this.form.deadline().value()),
      });
      await this.router.navigate(['/games/goals']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not change the goal.'));
    } finally {
      this.pending.set(false);
    }
  }
}

// The date-time field holds a local time without a zone; the server expects UTC.
function toUtc(localDateTime: string): string {
  return new Date(localDateTime).toISOString();
}

// The server sends the deadline in UTC; the date-time field shows it as local time, "YYYY-MM-DDTHH:mm".
function toLocalDateTime(utcTime: string): string {
  const time = new Date(utcTime);
  const pad = (value: number) => String(value).padStart(2, '0');
  return (
    `${time.getFullYear()}-${pad(time.getMonth() + 1)}-${pad(time.getDate())}` +
    `T${pad(time.getHours())}:${pad(time.getMinutes())}`
  );
}
