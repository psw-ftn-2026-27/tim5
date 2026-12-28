import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, max, min, required, validate } from '@angular/forms/signals';
import { serverMessage } from '../../../../shared/util/server-message';
import { CommissionDto } from '../../api/payment-api-types';
import { Commissioning } from '../commissioning';

const EMPTY_FORM = { rate: null as number | null };

@Component({
  imports: [FormField],
  selector: 'app-platform-commission',
  styleUrl: './platform-commission.scss',
  templateUrl: './platform-commission.html',
})
export class PlatformCommission {
  private readonly commissioning = inject(Commissioning);

  protected readonly commission = httpResource<CommissionDto>(() => '/api/payment/commission');

  protected readonly form = form(signal({ ...EMPTY_FORM }), (path) => {
    required(path.rate, { message: 'Enter a commission percentage.' });
    min(path.rate, 0, { message: 'The commission cannot be below 0%.' });
    max(path.rate, 50, { message: 'The commission cannot exceed 50%.' });
    validate(path.rate, ({ value }) =>
      value() === null || Number.isInteger(value())
        ? undefined
        : { kind: 'integer', message: 'The commission must be a whole number.' },
    );
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly success = signal<string | null>(null);

  protected localTime(time: string): string {
    return new Date(time).toLocaleString();
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    const rate = this.form.rate().value();
    if (rate === null) {
      return;
    }

    this.pending.set(true);
    this.error.set(null);
    this.success.set(null);
    try {
      await this.commissioning.changeCommission({ rate });
      this.commission.reload();
      this.success.set(`The commission is now ${rate}%.`);
      this.form().reset({ ...EMPTY_FORM });
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The commission was not changed.'));
    } finally {
      this.pending.set(false);
    }
  }
}
