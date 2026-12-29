import { httpResource } from '@angular/common/http';
import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GoalDto, GoalType } from '../../api/games-api-types';

const TYPE_LABELS: Record<GoalType, string> = {
  CollectXp: 'Collect XP',
  SolveLocationChallenges: 'Solve location challenges',
};

@Component({
  imports: [RouterLink],
  selector: 'app-goal-details',
  styleUrl: './goal-details.scss',
  templateUrl: './goal-details.html',
})
export class GoalDetails {
  readonly id = input.required<string>();

  // The server returns the goal in any status, so a notification can lead to a finished goal.
  protected readonly goal = httpResource<GoalDto>(() => `/api/games/goals/${this.id()}`);

  protected typeLabel(type: GoalType): string {
    return TYPE_LABELS[type];
  }

  protected formatTime(time: string): string {
    return new Date(time).toLocaleString();
  }
}
