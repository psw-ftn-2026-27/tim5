import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import {
  HuntHiddenPointInputDto,
  HuntLocationChallengeInputDto,
  HuntLocationChallengeMoveDto,
  HuntQuizInputDto,
  PriceDto,
  TreasureHuntDto,
  TreasureHuntInputDto,
  UploadedImageDto,
} from '../api/games-api-types';

const BASE_URL = '/api/games/treasure-hunts';
const IMAGES_URL = '/api/games/images';

@Injectable({ providedIn: 'root' })
export class TreasureHuntAuthoring {
  private readonly http = inject(HttpClient);

  async create(dto: TreasureHuntInputDto): Promise<TreasureHuntDto> {
    return firstValueFrom(this.http.post<TreasureHuntDto>(BASE_URL, dto));
  }

  async update(id: string, dto: TreasureHuntInputDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  async publish(id: string, dto: PriceDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/publish`, dto));
  }

  async retire(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/retire`, null));
  }

  async archive(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/archive`, null));
  }

  async delete(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }

  async addQuiz(id: string, dto: HuntQuizInputDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/quiz`, dto));
  }

  async changeQuiz(id: string, dto: HuntQuizInputDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}/quiz`, dto));
  }

  async removeQuiz(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}/quiz`));
  }

  async addLocationChallenge(id: string, dto: HuntLocationChallengeInputDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/location-challenges`, dto));
  }

  async changeLocationChallenge(
    id: string,
    challengeId: string,
    dto: HuntLocationChallengeInputDto,
  ): Promise<void> {
    await firstValueFrom(
      this.http.put<void>(`${BASE_URL}/${id}/location-challenges/${challengeId}`, dto),
    );
  }

  async moveLocationChallenge(
    id: string,
    challengeId: string,
    dto: HuntLocationChallengeMoveDto,
  ): Promise<void> {
    await firstValueFrom(
      this.http.put<void>(`${BASE_URL}/${id}/location-challenges/${challengeId}/order`, dto),
    );
  }

  async removeLocationChallenge(id: string, challengeId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<void>(`${BASE_URL}/${id}/location-challenges/${challengeId}`),
    );
  }

  async addHiddenPoint(id: string, challengeId: string, dto: HuntHiddenPointInputDto): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(`${BASE_URL}/${id}/location-challenges/${challengeId}/hidden-points`, dto),
    );
  }

  async changeHiddenPoint(
    id: string,
    challengeId: string,
    pointId: string,
    dto: HuntHiddenPointInputDto,
  ): Promise<void> {
    await firstValueFrom(
      this.http.put<void>(
        `${BASE_URL}/${id}/location-challenges/${challengeId}/hidden-points/${pointId}`,
        dto,
      ),
    );
  }

  async removeHiddenPoint(id: string, challengeId: string, pointId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<void>(
        `${BASE_URL}/${id}/location-challenges/${challengeId}/hidden-points/${pointId}`,
      ),
    );
  }

  async uploadImage(file: File): Promise<UploadedImageDto> {
    const body = new FormData();
    body.append('file', file);
    return firstValueFrom(this.http.post<UploadedImageDto>(IMAGES_URL, body));
  }
}
