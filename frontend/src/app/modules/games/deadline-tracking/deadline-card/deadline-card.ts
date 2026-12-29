import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DeadlineDto, DeadlineKind } from '../../api/games-api-types';

const KIND_LABELS: Record<DeadlineKind, string> = {
  Goal: 'Goal',
  HuntAttempt: 'Treasure hunt',
};

@Component({
  imports: [RouterLink],
  selector: 'app-deadline-card',
  styleUrl: './deadline-card.scss',
  templateUrl: './deadline-card.html',
})
export class DeadlineCard {
  readonly deadline = input.required<DeadlineDto>();
  readonly pending = input(false);
  readonly error = input<string | null>(null);

  readonly setReminder = output<number>();
  readonly removeReminder = output<void>();

  // A hunt attempt continues on its attempt page, a goal on the goal list.
  protected link(): string[] {
    const deadline = this.deadline();
    return deadline.kind === 'HuntAttempt' && deadline.huntId !== null
      ? ['/games/hunts', deadline.huntId, 'attempt']
      : ['/games/goals'];
  }

  protected kindLabel(): string {
    return KIND_LABELS[this.deadline().kind];
  }

  protected formatTime(time: string): string {
    return new Date(time).toLocaleString();
  }

  // Counted from the moment the card was rendered; the page does not tick.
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
