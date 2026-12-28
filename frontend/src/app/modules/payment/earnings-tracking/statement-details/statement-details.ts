import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { StatementDto } from '../../api/payment-api-types';
import { EarningsTracking } from '../earnings-tracking';

@Component({
  imports: [RouterLink],
  selector: 'app-statement-details',
  styleUrl: './statement-details.scss',
  templateUrl: './statement-details.html',
})
export class StatementDetails {
  private readonly earningsTracking = inject(EarningsTracking);

  readonly statementId = input.required<string>();

  protected readonly statement = httpResource<StatementDto>(
    () => `/api/payment/earnings/${this.statementId()}`,
  );

  // 404 means the statement does not exist or belongs to another author; both read as not found.
  protected readonly isNotFound = computed(() => {
    const failure = this.statement.error();
    return failure instanceof HttpErrorResponse && failure.status === 404;
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly success = signal<string | null>(null);

  // The button follows the state and total the server returned; the server still decides.
  protected canRequestPayout(statement: StatementDto): boolean {
    return (statement.status === 'Calculated' || statement.status === 'Rejected') && statement.total > 0;
  }

  // "2026-11": the month is always shown with two digits.
  protected period(statement: StatementDto): string {
    return `${statement.year}-${String(statement.month).padStart(2, '0')}`;
  }

  protected localTime(time: string): string {
    return new Date(time).toLocaleString();
  }

  protected async requestPayout(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.success.set(null);
    try {
      await this.earningsTracking.requestPayout(this.statementId());
      this.statement.reload();
      this.success.set('Payout requested.');
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The payout was not requested.'));
    } finally {
      this.pending.set(false);
    }
  }
}
