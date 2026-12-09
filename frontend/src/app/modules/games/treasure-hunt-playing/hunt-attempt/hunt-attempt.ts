import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MapPin, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { HuntAttemptDto } from '../../api/games-api-types';
import { TreasureHuntPlaying } from '../treasure-hunt-playing';

@Component({
  imports: [MapView, RouterLink],
  selector: 'app-hunt-attempt',
  styleUrl: './hunt-attempt.scss',
  templateUrl: './hunt-attempt.html',
})
export class HuntAttempt {
  private readonly treasureHuntPlaying = inject(TreasureHuntPlaying);
  private readonly router = inject(Router);

  readonly id = input.required<string>();

  protected readonly attempt = httpResource<HuntAttemptDto>(
    () => `/api/games/treasure-hunts/${this.id()}/attempt`,
  );

  // The quiz is the active challenge, and its location is where it is solved.
  protected readonly pins = computed<MapPin[]>(() => {
    if (!this.attempt.hasValue()) {
      return [];
    }
    const { name, location } = this.attempt.value().quiz;
    return [{ latitude: location.latitude, longitude: location.longitude, label: name }];
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected localTime(time: string): string {
    return new Date(time).toLocaleString();
  }

  protected async abandon(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.treasureHuntPlaying.abandon(this.id());
      await this.router.navigate(['/games/hunts', this.id()]);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not abandon the treasure hunt.'));
      // The attempt may have expired meanwhile.
      this.attempt.reload();
    } finally {
      this.pending.set(false);
    }
  }
}
