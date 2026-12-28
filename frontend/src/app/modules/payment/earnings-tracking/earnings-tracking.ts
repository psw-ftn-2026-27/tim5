import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

const BASE_URL = '/api/payment/earnings';

@Injectable({ providedIn: 'root' })
export class EarningsTracking {
  private readonly http = inject(HttpClient);

  async requestPayout(statementId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${statementId}/payout-request`, null));
  }
}
