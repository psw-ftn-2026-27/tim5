import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { EditReviewDto, UploadedImageDto, WriteReviewDto } from '../api/exploration-api-types';

const EXECUTIONS_URL = '/api/exploration/executions';
const TOURS_URL = '/api/exploration/tours';
const IMAGES_URL = '/api/exploration/images';

@Injectable({ providedIn: 'root' })
export class TourBrowsing {
  private readonly http = inject(HttpClient);

  // Served by the backend's TourExecution group, but run from the tour preview page.
  async startTour(tourId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${EXECUTIONS_URL}/tours/${tourId}`, null));
  }

  // Served by the backend's TourExecution group, but run from the tour preview page.
  async resumeTour(tourId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${EXECUTIONS_URL}/tours/${tourId}/resume`, null));
  }

  // Served by the backend's TourReviewing group, but run from the tour preview page.
  async writeReview(tourId: string, dto: WriteReviewDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${TOURS_URL}/${tourId}/reviews`, dto));
  }

  // Served by the backend's TourReviewing group, but run from the tour preview page.
  async editReview(tourId: string, dto: EditReviewDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${TOURS_URL}/${tourId}/reviews/mine`, dto));
  }

  async uploadImage(file: File): Promise<UploadedImageDto> {
    const body = new FormData();
    body.append('file', file);
    return firstValueFrom(this.http.post<UploadedImageDto>(IMAGES_URL, body));
  }
}
