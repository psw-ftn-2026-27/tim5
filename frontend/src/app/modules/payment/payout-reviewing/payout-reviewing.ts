import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { RejectPayoutDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/payouts';

@Injectable({ providedIn: 'root' })
export class PayoutReviewing {
  private readonly http = inject(HttpClient);

  async approvePayout(statementId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${statementId}/approval`, null));
  }

  async rejectPayout(statementId: string, dto: RejectPayoutDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${statementId}/rejection`, dto));
  }
}
