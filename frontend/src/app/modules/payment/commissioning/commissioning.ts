import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { ChangeCommissionDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/commission';

@Injectable({ providedIn: 'root' })
export class Commissioning {
  private readonly http = inject(HttpClient);

  async changeCommission(dto: ChangeCommissionDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(BASE_URL, dto));
  }
}
