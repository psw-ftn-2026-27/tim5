import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, max, min, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { SchedulableHuntDto } from '../../api/games-api-types';
import { RaceScheduling } from '../race-scheduling';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-create-race',
  styleUrl: './create-race.scss',
  templateUrl: './create-race.html',
})
export class CreateRace {
  private readonly raceScheduling = inject(RaceScheduling);
  private readonly router = inject(Router);

  protected readonly hunts = httpResource<SchedulableHuntDto[]>(
    () => '/api/games/races/schedulable-hunts',
  );

  protected readonly form = form(
    signal({
      huntId: '',
      name: '',
      startsAt: '',
      durationInMinutes: null as number | null,
      maxTeams: null as number | null,
    }),
    (path) => {
      required(path.huntId, { message: 'Treasure hunt is required.' });
      required(path.name, { message: 'Name is required.' });
      required(path.startsAt, { message: 'Start time is required.' });
      required(path.durationInMinutes, { message: 'Duration is required.' });
      min(path.durationInMinutes, 60, { message: 'Duration must be between 60 and 180 minutes.' });
      max(path.durationInMinutes, 180, { message: 'Duration must be between 60 and 180 minutes.' });
      required(path.maxTeams, { message: 'Max teams is required.' });
      min(path.maxTeams, 2, { message: 'Max teams must be between 2 and 10.' });
      max(path.maxTeams, 10, { message: 'Max teams must be between 2 and 10.' });
    },
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const durationInMinutes = this.form.durationInMinutes().value();
    const maxTeams = this.form.maxTeams().value();
    if (durationInMinutes === null || maxTeams === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.raceScheduling.schedule({
        huntId: this.form.huntId().value(),
        name: this.form.name().value(),
        startsAt: toUtc(this.form.startsAt().value()),
        durationInMinutes,
        maxTeams,
      });
      await this.router.navigate(['/games/races']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not schedule the race.'));
    } finally {
      this.pending.set(false);
    }
  }
}

// The date-time field holds a local time without a zone; the server expects UTC.
function toUtc(localDateTime: string): string {
  return new Date(localDateTime).toISOString();
}
