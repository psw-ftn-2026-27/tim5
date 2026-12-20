import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DemoJobTimeDto } from './jobs-demo-api-types';

const BASE_URL = '/api/platform/jobs-demo/jobs';

@Injectable({ providedIn: 'root' })
export class JobsDemoService {
  private readonly http = inject(HttpClient);

  // Schedules a new demo job, or moves the existing one with the same subject.
  async schedule(subjectId: string, dto: DemoJobTimeDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${subjectId}`, dto));
  }

  async cancel(subjectId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${subjectId}`));
  }
}
