import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { RaceChangeDto, RaceInputDto } from '../api/games-api-types';

const BASE_URL = '/api/games/races';

@Injectable({ providedIn: 'root' })
export class RaceScheduling {
  private readonly http = inject(HttpClient);

  async schedule(dto: RaceInputDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(BASE_URL, dto));
  }

  async change(id: string, dto: RaceChangeDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  async cancel(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/cancel`, null));
  }
}
