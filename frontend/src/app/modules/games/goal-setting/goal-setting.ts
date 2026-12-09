import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { GoalChangeDto, GoalInputDto } from '../api/games-api-types';

const BASE_URL = '/api/games/goals';

@Injectable({ providedIn: 'root' })
export class GoalSetting {
  private readonly http = inject(HttpClient);

  async set(dto: GoalInputDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(BASE_URL, dto));
  }

  async change(id: string, dto: GoalChangeDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  async remove(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }
}
