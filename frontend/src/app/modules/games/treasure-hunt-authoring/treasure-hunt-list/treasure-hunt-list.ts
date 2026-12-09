import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { TreasureHuntSummaryDto } from '../../api/games-api-types';
import { TreasureHuntAuthoring } from '../treasure-hunt-authoring';

@Component({
  imports: [RouterLink],
  selector: 'app-treasure-hunt-list',
  styleUrl: './treasure-hunt-list.scss',
  templateUrl: './treasure-hunt-list.html',
})
export class TreasureHuntList {
  private readonly huntAuthoring = inject(TreasureHuntAuthoring);

  protected readonly hunts = httpResource<TreasureHuntSummaryDto[]>(() => '/api/games/treasure-hunts');

  protected readonly actionPending = signal(false);
  protected readonly actionError = signal<string | null>(null);

  protected async delete(huntId: string): Promise<void> {
    this.actionPending.set(true);
    this.actionError.set(null);
    try {
      await this.huntAuthoring.delete(huntId);
      this.hunts.reload();
    } catch (failure) {
      this.actionError.set(serverMessage(failure, 'Could not delete the treasure hunt.'));
      this.hunts.reload();
    } finally {
      this.actionPending.set(false);
    }
  }
}
