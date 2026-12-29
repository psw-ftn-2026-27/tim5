import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { PayoutStatementDto } from '../../api/payment-api-types';
import { PayoutReviewing } from '../payout-reviewing';

const EMPTY_FORM = { reason: '' };

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-payout-statement',
  styleUrl: './payout-statement.scss',
  templateUrl: './payout-statement.html',
})
export class PayoutStatement {
  private readonly payoutReviewing = inject(PayoutReviewing);

  readonly statementId = input.required<string>();

  protected readonly statement = httpResource<PayoutStatementDto>(
    () => `/api/payment/payouts/${this.statementId()}`,
  );

  protected readonly isNotFound = computed(() => {
    const failure = this.statement.error();
    return failure instanceof HttpErrorResponse && failure.status === 404;
  });

  protected readonly form = form(signal({ ...EMPTY_FORM }), (path) => {
    required(path.reason, { message: 'Enter the reason for the rejection.' });
  });

  // The approve button and the rejection form show only while the server says Requested;
  // the server still decides.
  protected readonly pending = signal(false);
  protected readonly approveError = signal<string | null>(null);
  protected readonly rejectError = signal<string | null>(null);
  protected readonly success = signal<string | null>(null);

  // "2026-11": the month is always shown with two digits.
  protected period(statement: PayoutStatementDto): string {
    return `${statement.year}-${String(statement.month).padStart(2, '0')}`;
  }

  protected localTime(time: string): string {
    return new Date(time).toLocaleString();
  }

  protected async approve(): Promise<void> {
    this.pending.set(true);
    this.approveError.set(null);
    this.rejectError.set(null);
    this.success.set(null);
    try {
      await this.payoutReviewing.approvePayout(this.statementId());
      this.statement.reload();
      this.success.set('Payout approved.');
    } catch (failure) {
      this.approveError.set(serverMessage(failure, 'The payout was not approved.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async reject(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.form().valid()) {
      return;
    }
    const reason = this.form.reason().value();

    this.pending.set(true);
    this.approveError.set(null);
    this.rejectError.set(null);
    this.success.set(null);
    try {
      await this.payoutReviewing.rejectPayout(this.statementId(), { reason });
      this.statement.reload();
      this.success.set('Payout rejected.');
      this.form().reset({ ...EMPTY_FORM });
    } catch (failure) {
      this.rejectError.set(serverMessage(failure, 'The payout was not rejected.'));
    } finally {
      this.pending.set(false);
    }
  }
}
