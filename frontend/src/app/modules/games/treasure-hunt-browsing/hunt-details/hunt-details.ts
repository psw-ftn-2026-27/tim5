import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MapPin, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { TreasureHuntDetailsDto } from '../../api/games-api-types';
import { TreasureHuntBrowsing } from '../treasure-hunt-browsing';

@Component({
  imports: [MapView, RouterLink],
  selector: 'app-hunt-details',
  styleUrl: './hunt-details.scss',
  templateUrl: './hunt-details.html',
})
export class HuntDetails {
  private readonly treasureHuntBrowsing = inject(TreasureHuntBrowsing);
  private readonly router = inject(Router);

  readonly id = input.required<string>();

  // A fresh resource on every visit, so returning from a purchase reads again whether the hunt is bought.
  protected readonly hunt = httpResource<TreasureHuntDetailsDto>(
    () => `/api/games/treasure-hunts/${this.id()}/details`,
  );

  // The server sends the start point only to an explorer who may play the hunt.
  protected readonly pins = computed<MapPin[]>(() => {
    if (!this.hunt.hasValue()) {
      return [];
    }
    const startPoint = this.hunt.value().startPoint;
    return startPoint
      ? [{ latitude: startPoint.latitude, longitude: startPoint.longitude, label: 'Start' }]
      : [];
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async start(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.treasureHuntBrowsing.start(this.id());
      await this.router.navigate(['/games/hunts', this.id(), 'attempt']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not start the treasure hunt.'));
      this.hunt.reload();
    } finally {
      this.pending.set(false);
    }
  }
}
