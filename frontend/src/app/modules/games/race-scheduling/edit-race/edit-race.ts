import { httpResource } from '@angular/common/http';
import { Component, inject, input, signal } from '@angular/core';
import { FormField, form, max, min, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { RaceDto } from '../../api/games-api-types';
import { RaceScheduling } from '../race-scheduling';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-edit-race',
  styleUrl: './edit-race.scss',
  templateUrl: './edit-race.html',
})
export class EditRace {
  private readonly raceScheduling = inject(RaceScheduling);
  private readonly router = inject(Router);

  readonly id = input.required<string>();

  protected readonly race = httpResource<RaceDto>(() => `/api/games/races/${this.id()}`);

  protected readonly editing = signal(false);

  protected readonly form = form(
    signal({
      name: '',
      startsAt: '',
      durationInMinutes: null as number | null,
      maxTeams: null as number | null,
    }),
    (path) => {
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

  protected startEdit(race: RaceDto): void {
    this.error.set(null);
    this.form().reset({
      name: race.name,
      startsAt: toLocalDateTime(race.startsAt),
      durationInMinutes: race.durationInMinutes,
      maxTeams: race.maxTeams,
    });
    this.editing.set(true);
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    const durationInMinutes = this.form.durationInMinutes().value();
    const maxTeams = this.form.maxTeams().value();
    if (durationInMinutes === null || maxTeams === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.raceScheduling.change(this.id(), {
        name: this.form.name().value(),
        startsAt: toUtc(this.form.startsAt().value()),
        durationInMinutes,
        maxTeams,
      });
      await this.router.navigate(['/games/races']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not change the race.'));
    } finally {
      this.pending.set(false);
    }
  }
}

// The date-time field holds a local time without a zone; the server expects UTC.
function toUtc(localDateTime: string): string {
  return new Date(localDateTime).toISOString();
}

// The server sends the start time in UTC; the date-time field shows it as local time, "YYYY-MM-DDTHH:mm".
function toLocalDateTime(utcTime: string): string {
  const time = new Date(utcTime);
  const pad = (value: number) => String(value).padStart(2, '0');
  return (
    `${time.getFullYear()}-${pad(time.getMonth() + 1)}-${pad(time.getDate())}` +
    `T${pad(time.getHours())}:${pad(time.getMinutes())}`
  );
}
