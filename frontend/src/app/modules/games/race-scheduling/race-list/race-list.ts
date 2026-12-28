import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { RaceSummaryDto } from '../../api/games-api-types';
import { RaceScheduling } from '../race-scheduling';

@Component({
  imports: [RouterLink],
  selector: 'app-race-list',
  styleUrl: './race-list.scss',
  templateUrl: './race-list.html',
})
export class RaceList {
  private readonly raceScheduling = inject(RaceScheduling);

  protected readonly races = httpResource<RaceSummaryDto[]>(() => '/api/games/races');

  protected readonly actionPending = signal(false);
  protected readonly actionError = signal<string | null>(null);

  protected async cancel(raceId: string): Promise<void> {
    this.actionPending.set(true);
    this.actionError.set(null);
    try {
      await this.raceScheduling.cancel(raceId);
      this.races.reload();
    } catch (failure) {
      this.actionError.set(serverMessage(failure, 'Could not cancel the race.'));
      this.races.reload();
    } finally {
      this.actionPending.set(false);
    }
  }

  protected formatTime(time: string): string {
    return new Date(time).toLocaleString();
  }
}
