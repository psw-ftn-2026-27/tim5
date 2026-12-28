import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, min, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { MyRaceDto, OpenRacesDto, RaceSortOrder } from '../../api/games-api-types';
import { RaceRegistration } from '../race-registration';

const DAY_IN_MILLISECONDS = 24 * 60 * 60 * 1000;

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-open-race-list',
  styleUrl: './open-race-list.scss',
  templateUrl: './open-race-list.html',
})
export class OpenRaceList {
  private readonly raceRegistration = inject(RaceRegistration);
  private readonly router = inject(Router);

  // The races of the explorer's teams, so a race stays reachable once it runs and leaves the search.
  protected readonly myRaces = httpResource<MyRaceDto[]>(() => '/api/games/open-races/mine');

  // The search starts with the races of the coming week within 10 km; the explorer narrows it from there.
  protected readonly filter = form(
    signal({
      startsFrom: toLocalDateTime(new Date()),
      startsTo: toLocalDateTime(new Date(Date.now() + 7 * DAY_IN_MILLISECONDS)),
      maxDistanceInMeters: 10000 as number | null,
      sortBy: 'Distance' as RaceSortOrder,
    }),
    (path) => {
      required(path.startsFrom, { message: 'Start of the range is required.' });
      required(path.startsTo, { message: 'End of the range is required.' });
      required(path.maxDistanceInMeters, { message: 'Max distance is required.' });
      min(path.maxDistanceInMeters, 0, { message: 'Max distance cannot be negative.' });
    },
  );

  // Every change of the filters loads the list again; while a filter is incomplete, nothing is requested.
  protected readonly races = httpResource<OpenRacesDto>(() => {
    if (!this.filter().valid()) {
      return undefined;
    }
    const startsFrom = toUtc(this.filter.startsFrom().value());
    const startsTo = toUtc(this.filter.startsTo().value());
    const maxDistanceInMeters = this.filter.maxDistanceInMeters().value();
    const sortBy = this.filter.sortBy().value();
    return (
      `/api/games/open-races?startsFrom=${startsFrom}&startsTo=${startsTo}` +
      `&maxDistanceInMeters=${maxDistanceInMeters}&sortBy=${sortBy}`
    );
  });

  protected readonly joinForm = form(signal({ code: '' }), (path) => {
    required(path.code, { message: 'Code is required.' });
  });

  protected readonly joinPending = signal(false);
  protected readonly joinError = signal<string | null>(null);

  protected async join(event: Event): Promise<void> {
    event.preventDefault();
    this.joinPending.set(true);
    this.joinError.set(null);
    try {
      const joined = await this.raceRegistration.joinTeam({ code: this.joinForm.code().value() });
      await this.router.navigate(['/games/open-races', joined.raceId]);
    } catch (failure) {
      this.joinError.set(serverMessage(failure, 'Could not join the team.'));
    } finally {
      this.joinPending.set(false);
    }
  }

  protected distance(meters: number): string {
    return `${Math.round(meters)} m`;
  }

  protected formatTime(time: string): string {
    return new Date(time).toLocaleString();
  }
}

// The date-time field holds a local time without a zone; the server expects UTC.
function toUtc(localDateTime: string): string {
  return new Date(localDateTime).toISOString();
}

// The date-time field shows a moment as local time, "YYYY-MM-DDTHH:mm".
function toLocalDateTime(time: Date): string {
  const pad = (value: number) => String(value).padStart(2, '0');
  return (
    `${time.getFullYear()}-${pad(time.getMonth() + 1)}-${pad(time.getDate())}` +
    `T${pad(time.getHours())}:${pad(time.getMinutes())}`
  );
}
