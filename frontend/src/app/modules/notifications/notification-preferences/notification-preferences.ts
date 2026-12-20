import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { NotificationPreferencesInputDto } from '../api/notifications-api-types';

const BASE_URL = '/api/notifications/preferences';

@Injectable({ providedIn: 'root' })
export class NotificationPreferences {
  private readonly http = inject(HttpClient);

  async save(dto: NotificationPreferencesInputDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/mine`, dto));
  }
}
