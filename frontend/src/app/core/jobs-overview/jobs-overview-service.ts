import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

const BASE_URL = '/api/platform/jobs';

@Injectable({ providedIn: 'root' })
export class JobsOverviewService {
  private readonly http = inject(HttpClient);

  // The server only hands the job over again, so this returns before the job runs.
  async retry(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/retry`, null));
  }
}
