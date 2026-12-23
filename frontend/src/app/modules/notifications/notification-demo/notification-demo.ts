import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { NotificationDemoInputDto } from '../api/notifications-api-types';

const BASE_URL = '/api/notifications/demo';

@Injectable({ providedIn: 'root' })
export class NotificationDemo {
  private readonly http = inject(HttpClient);

  async send(dto: NotificationDemoInputDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(BASE_URL, dto));
  }
}
