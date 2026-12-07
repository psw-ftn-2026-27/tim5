import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CreatedDiscountDto, SaveDiscountDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/discounts';

@Injectable({ providedIn: 'root' })
export class Discounting {
  private readonly http = inject(HttpClient);

  async createDiscount(dto: SaveDiscountDto): Promise<CreatedDiscountDto> {
    return firstValueFrom(this.http.post<CreatedDiscountDto>(BASE_URL, dto));
  }

  async changeDiscount(id: string, dto: SaveDiscountDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  async deleteDiscount(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }

  async endDiscountEarly(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/end`, null));
  }
}
