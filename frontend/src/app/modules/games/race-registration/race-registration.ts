import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { JoinedRaceDto, TeamCodeDto, TeamInputDto } from '../api/games-api-types';

const BASE_URL = '/api/games/open-races';

@Injectable({ providedIn: 'root' })
export class RaceRegistration {
  private readonly http = inject(HttpClient);

  async registerTeam(raceId: string, dto: TeamInputDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${raceId}/teams`, dto));
  }

  // Returns the race of the team, so the page knows which race page to open.
  async joinTeam(dto: TeamCodeDto): Promise<JoinedRaceDto> {
    return await firstValueFrom(this.http.post<JoinedRaceDto>(`${BASE_URL}/teams/join`, dto));
  }

  async leaveTeam(raceId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${raceId}/teams/leave`, null));
  }
}
