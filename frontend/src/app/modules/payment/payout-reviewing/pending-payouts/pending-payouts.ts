import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PendingPayoutDto } from '../../api/payment-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-pending-payouts',
  styleUrl: './pending-payouts.scss',
  templateUrl: './pending-payouts.html',
})
export class PendingPayouts {
  protected readonly payouts = httpResource<PendingPayoutDto[]>(() => '/api/payment/payouts');

  // "2026-11": the month is always shown with two digits.
  protected period(payout: PendingPayoutDto): string {
    return `${payout.year}-${String(payout.month).padStart(2, '0')}`;
  }
}
