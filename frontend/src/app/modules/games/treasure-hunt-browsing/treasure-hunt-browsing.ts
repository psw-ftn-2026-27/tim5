import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

const BASE_URL = '/api/games/treasure-hunts';

@Injectable({ providedIn: 'root' })
export class TreasureHuntBrowsing {
  private readonly http = inject(HttpClient);

  // Served by the backend's TreasureHuntPlaying group, but run from the hunt details page.
  // The server reads the explorer's saved position itself, so the request has no body.
  async start(huntId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${huntId}/attempt`, null));
  }

  // Served by the backend's TreasureHuntPlaying group, but run from the hunt list page.
  async abandon(huntId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${huntId}/attempt/abandon`, null));
  }
}
