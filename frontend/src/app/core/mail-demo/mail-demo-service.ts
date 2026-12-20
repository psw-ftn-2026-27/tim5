import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DemoMailDto } from './mail-demo-api-types';

const BASE_URL = '/api/platform/mail-demo';

@Injectable({ providedIn: 'root' })
export class MailDemoService {
  private readonly http = inject(HttpClient);

  // The server only hands the mail over for sending, so this returns before any mail is sent.
  async send(dto: DemoMailDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(BASE_URL, dto));
  }
}
