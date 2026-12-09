import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { ImagePicker, PickedImage } from '../../../../shared/image-picker/image-picker';
import { MapPin, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { MyTourReviewDto, TourPreviewDto, TourReviewDto } from '../../api/exploration-api-types';
import { TourBrowsing } from '../tour-browsing';

// The select binds strings, so the rating is turned into a number when the review is sent.
const EMPTY_REVIEW_FORM = { rating: '5', comment: '' };

@Component({
  imports: [FormField, ImagePicker, MapView, RouterLink],
  selector: 'app-tour-preview',
  styleUrl: './tour-preview.scss',
  templateUrl: './tour-preview.html',
})
export class TourPreview {
  private readonly tourBrowsing = inject(TourBrowsing);
  private readonly router = inject(Router);
  private readonly auth = inject(Auth);

  readonly id = input.required<string>();

  protected readonly tour = httpResource<TourPreviewDto>(
    () => `/api/exploration/tours/published/${this.id()}`,
  );

  // Only an explorer writes reviews, so only an explorer loads the "Your review" section.
  protected readonly isExplorer = computed(
    () => this.auth.user()?.roles.includes('explorer') ?? false,
  );

  protected readonly myReview = httpResource<MyTourReviewDto>(() =>
    this.isExplorer() ? `/api/exploration/tours/${this.id()}/reviews/mine` : undefined,
  );

  // Only the public key points are shown, as pins without a path: a path through them
  // alone would not match the real tour.
  protected readonly pins = computed<MapPin[]>(() =>
    (this.tour.value()?.publicKeyPoints ?? []).map((keyPoint) => ({
      latitude: keyPoint.location.latitude,
      longitude: keyPoint.location.longitude,
      label: keyPoint.name,
    })),
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  // A 404 from starting means the explorer has not set a position yet, so the page links to the simulator.
  protected readonly needsPosition = signal(false);

  // The review form is open for a new review whenever the explorer has none; for an
  // existing review it opens only after "Edit".
  protected readonly editingReview = signal(false);
  protected readonly reviewPending = signal(false);
  protected readonly reviewError = signal<string | null>(null);

  protected readonly reviewForm = form(signal({ ...EMPTY_REVIEW_FORM }), (path) => {
    required(path.comment, { message: 'Comment is required.' });
  });

  // While an image is uploading its key is a temporary one; once the server accepts it,
  // the key becomes the image id the server returned.
  protected readonly reviewImages = signal<PickedImage[]>([]);
  protected readonly reviewImageError = signal<string | null>(null);
  protected readonly canSendReview = computed(
    () =>
      this.reviewForm().valid() &&
      !this.reviewImages().some((image) => image.uploading) &&
      !this.reviewPending(),
  );

  private nextTemporaryKey = 0;

  protected async start(tourId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.needsPosition.set(false);
    try {
      await this.tourBrowsing.startTour(tourId);
      await this.router.navigate(['/exploration/execution']);
    } catch (failure) {
      this.needsPosition.set(failure instanceof HttpErrorResponse && failure.status === 404);
      this.error.set(serverMessage(failure, 'Could not start the tour.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async uploadReviewImage(file: File): Promise<void> {
    this.reviewImageError.set(null);
    const picked: PickedImage = {
      key: `uploading-${this.nextTemporaryKey++}`,
      previewUrl: URL.createObjectURL(file),
      uploading: true,
    };
    this.reviewImages.update((images) => [...images, picked]);

    try {
      const uploaded = await this.tourBrowsing.uploadImage(file);
      this.reviewImages.update((images) =>
        images.map((image) =>
          image.key === picked.key
            ? { key: uploaded.id, previewUrl: uploaded.url, uploading: false }
            : image,
        ),
      );
    } catch (failure) {
      this.reviewImages.update((images) => images.filter((image) => image.key !== picked.key));
      this.reviewImageError.set(serverMessage(failure, 'Could not upload the image.'));
    } finally {
      URL.revokeObjectURL(picked.previewUrl);
    }
  }

  // There is no endpoint for deleting an image; it is only taken out of the form.
  protected removeReviewImage(removed: PickedImage): void {
    this.reviewImageError.set(null);
    this.reviewImages.update((images) => images.filter((image) => image.key !== removed.key));
  }

  protected startEditReview(review: TourReviewDto): void {
    this.reviewError.set(null);
    this.reviewImageError.set(null);
    this.reviewForm().reset({ rating: String(review.rating), comment: review.comment });
    this.reviewImages.set(
      review.images.map((image) => ({ key: image.id, previewUrl: image.url, uploading: false })),
    );
    this.editingReview.set(true);
  }

  protected cancelEditReview(): void {
    this.editingReview.set(false);
    this.clearReviewForm();
  }

  protected async sendReview(event: Event): Promise<void> {
    event.preventDefault();
    const dto = {
      rating: Number(this.reviewForm.rating().value()),
      comment: this.reviewForm.comment().value(),
      imageIds: this.reviewImages().map((image) => image.key),
    };

    this.reviewPending.set(true);
    this.reviewError.set(null);
    try {
      if (this.editingReview()) {
        await this.tourBrowsing.editReview(this.id(), dto);
      } else {
        await this.tourBrowsing.writeReview(this.id(), dto);
      }
      this.editingReview.set(false);
      this.clearReviewForm();
      this.myReview.reload();
    } catch (failure) {
      // The entered values stay, so the explorer can read the reason and try again.
      this.reviewError.set(serverMessage(failure, 'Could not save the review.'));
    } finally {
      this.reviewPending.set(false);
    }
  }

  protected localTime(time: string): string {
    return new Date(time).toLocaleString();
  }

  private clearReviewForm(): void {
    this.reviewForm().reset({ ...EMPTY_REVIEW_FORM });
    this.reviewImages.set([]);
    this.reviewImageError.set(null);
    this.reviewError.set(null);
  }
}
