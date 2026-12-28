import { httpResource } from '@angular/common/http';
import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { RaceResultsDto } from '../../api/games-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-race-results',
  styleUrl: './race-results.scss',
  templateUrl: './race-results.html',
})
export class RaceResults {
  readonly id = input.required<string>();

  protected readonly results = httpResource<RaceResultsDto>(
    () => `/api/games/open-races/${this.id()}/results`,
  );

  protected localTime(time: string): string {
    return new Date(time).toLocaleString();
  }

  protected minutes(value: number): string {
    return `${value.toFixed(1)} min`;
  }

  // Used for both a team's members and the member who solved the fastest step.
  protected memberName(member: { username: string | null }): string {
    return member.username ?? 'Unknown user';
  }

  // Step 1 is the quiz; step n + 1 is the location challenge with order number n.
  protected stepName(stepNumber: number): string {
    return stepNumber === 1 ? 'the quiz' : `location challenge ${stepNumber - 1}`;
  }
}
