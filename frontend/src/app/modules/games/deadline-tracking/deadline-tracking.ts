import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DeadlineReferenceDto, ReminderInputDto } from '../api/games-api-types';

const BASE_URL = '/api/games/deadlines';

@Injectable({ providedIn: 'root' })
export class DeadlineTracking {
  private readonly http = inject(HttpClient);

  // Also changes a reminder that is already set.
  async setReminder(dto: ReminderInputDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/reminder`, dto));
  }

  async removeReminder(dto: DeadlineReferenceDto): Promise<void> {
    await firstValueFrom(
      this.http.delete<void>(`${BASE_URL}/reminder?kind=${dto.kind}&deadlineId=${dto.deadlineId}`),
    );
  }
}
