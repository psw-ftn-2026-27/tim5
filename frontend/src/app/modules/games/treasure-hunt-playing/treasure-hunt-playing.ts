import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { QuizResultDto, QuizSubmissionDto } from '../api/games-api-types';

const BASE_URL = '/api/games/treasure-hunts';

@Injectable({ providedIn: 'root' })
export class TreasureHuntPlaying {
  private readonly http = inject(HttpClient);

  async abandon(huntId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${huntId}/attempt/abandon`, null));
  }

  submitQuizAnswers(huntId: string, dto: QuizSubmissionDto): Promise<QuizResultDto> {
    return firstValueFrom(
      this.http.post<QuizResultDto>(`${BASE_URL}/${huntId}/attempt/quiz-answers`, dto),
    );
  }
}
