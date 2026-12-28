import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { QuizResultDto, QuizSubmissionDto } from '../api/games-api-types';

const BASE_URL = '/api/games/open-races';

@Injectable({ providedIn: 'root' })
export class RacePlaying {
  private readonly http = inject(HttpClient);

  submitQuizAnswers(raceId: string, dto: QuizSubmissionDto): Promise<QuizResultDto> {
    return firstValueFrom(
      this.http.post<QuizResultDto>(`${BASE_URL}/${raceId}/play/quiz-answers`, dto),
    );
  }

  // The server reads the explorer's saved position itself, so the request has no body. It
  // answers with no content: the page reloads the race to see what changed.
  async checkLocation(raceId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${raceId}/play/location-check`, null));
  }
}
