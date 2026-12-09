import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { TreasureHuntCardDto } from '../../api/games-api-types';
import { HuntCard } from '../hunt-card/hunt-card';
import { TreasureHuntBrowsing } from '../treasure-hunt-browsing';

@Component({
  imports: [HuntCard, RouterLink],
  selector: 'app-hunt-list',
  styleUrl: './hunt-list.scss',
  templateUrl: './hunt-list.html',
})
export class HuntList {
  private readonly treasureHuntBrowsing = inject(TreasureHuntBrowsing);

  protected readonly hunts = httpResource<TreasureHuntCardDto[]>(
    () => '/api/games/treasure-hunts/published',
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async abandon(huntId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.treasureHuntBrowsing.abandon(huntId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not abandon the treasure hunt.'));
    } finally {
      this.pending.set(false);
      // On success the card shows the interrupted attempt; on failure the attempt may have expired meanwhile.
      this.hunts.reload();
    }
  }
}
