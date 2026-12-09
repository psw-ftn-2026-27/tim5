import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CreatedBundleDto, SaveBundleDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/bundles';

@Injectable({ providedIn: 'root' })
export class Bundling {
  private readonly http = inject(HttpClient);

  async createBundle(dto: SaveBundleDto): Promise<CreatedBundleDto> {
    return firstValueFrom(this.http.post<CreatedBundleDto>(BASE_URL, dto));
  }

  async changeBundle(id: string, dto: SaveBundleDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  async deleteBundle(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }

  async publishBundle(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/publish`, null));
  }

  async archiveBundle(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/archive`, null));
  }
}
