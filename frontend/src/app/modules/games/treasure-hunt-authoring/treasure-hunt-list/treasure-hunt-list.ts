import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, min, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { TreasureHuntSummaryDto } from '../../api/games-api-types';
import { TreasureHuntAuthoring } from '../treasure-hunt-authoring';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-treasure-hunt-list',
  styleUrl: './treasure-hunt-list.scss',
  templateUrl: './treasure-hunt-list.html',
})
export class TreasureHuntList {
  private readonly huntAuthoring = inject(TreasureHuntAuthoring);

  protected readonly hunts = httpResource<TreasureHuntSummaryDto[]>(() => '/api/games/treasure-hunts');

  protected readonly actionPending = signal(false);
  protected readonly actionError = signal<string | null>(null);

  // The publish section is open under at most one hunt's row.
  protected readonly publishHuntId = signal<string | null>(null);
  protected readonly priceChoice = signal<'Free' | 'Paid' | null>(null);

  private readonly priceModel = signal({ amount: null as number | null });

  protected readonly priceForm = form(this.priceModel, (path) => {
    required(path.amount, { message: 'Amount is required.' });
    min(path.amount, 1, { message: 'Amount must be greater than 0.' });
  });

  // While the publish section is open or a command is running, the table actions are disabled.
  protected readonly actionsLocked = computed(
    () => this.publishHuntId() !== null || this.actionPending(),
  );

  protected readonly canConfirm = computed(
    () =>
      !this.actionPending() &&
      (this.priceChoice() === 'Free' || (this.priceChoice() === 'Paid' && this.priceForm().valid())),
  );

  protected selectPublish(huntId: string): void {
    this.publishHuntId.set(huntId);
    this.priceChoice.set(null);
    this.priceForm().reset({ amount: null });
    this.actionError.set(null);
  }

  protected choosePrice(choice: 'Free' | 'Paid'): void {
    this.priceChoice.set(choice);
  }

  protected closePublish(): void {
    this.publishHuntId.set(null);
    this.priceChoice.set(null);
  }

  protected async publish(event: Event): Promise<void> {
    event.preventDefault();
    const huntId = this.publishHuntId();
    const choice = this.priceChoice();
    const amount = choice === 'Free' ? 0 : this.priceForm.amount().value();
    if (huntId === null || choice === null || amount === null) {
      return;
    }
    this.actionPending.set(true);
    this.actionError.set(null);
    try {
      await this.huntAuthoring.publish(huntId, { isFree: choice === 'Free', amount: amount });
      this.closePublish();
      this.hunts.reload();
    } catch (failure) {
      this.actionError.set(serverMessage(failure, 'Could not publish the treasure hunt.'));
      this.hunts.reload();
    } finally {
      this.actionPending.set(false);
    }
  }

  protected async retire(huntId: string): Promise<void> {
    this.actionPending.set(true);
    this.actionError.set(null);
    try {
      await this.huntAuthoring.retire(huntId);
      this.hunts.reload();
    } catch (failure) {
      this.actionError.set(serverMessage(failure, 'Could not retire the treasure hunt.'));
      this.hunts.reload();
    } finally {
      this.actionPending.set(false);
    }
  }

  protected async archive(huntId: string): Promise<void> {
    this.actionPending.set(true);
    this.actionError.set(null);
    try {
      await this.huntAuthoring.archive(huntId);
      this.hunts.reload();
    } catch (failure) {
      this.actionError.set(serverMessage(failure, 'Could not archive the treasure hunt.'));
      this.hunts.reload();
    } finally {
      this.actionPending.set(false);
    }
  }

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
