import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ImagePicker, PickedImage } from '../../../../shared/image-picker/image-picker';
import { MapPin, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { HuntHiddenPointDto, HuntLocationChallengeDto } from '../../api/games-api-types';
import { TreasureHuntAuthoring } from '../treasure-hunt-authoring';

@Component({
  imports: [ImagePicker, MapView, RouterLink],
  selector: 'app-hunt-location-challenge-details',
  styleUrl: './hunt-location-challenge-details.scss',
  templateUrl: './hunt-location-challenge-details.html',
})
export class HuntLocationChallengeDetails {
  private readonly huntAuthoring = inject(TreasureHuntAuthoring);

  readonly id = input.required<string>();
  readonly challengeId = input.required<string>();

  protected readonly challenge = httpResource<HuntLocationChallengeDto>(
    () => `/api/games/treasure-hunts/${this.id()}/location-challenges/${this.challengeId()}`,
  );

  protected readonly startPin = computed<MapPin | null>(() => {
    if (!this.challenge.hasValue()) {
      return null;
    }
    const start = this.challenge.value().startLocation;
    return { latitude: start.latitude, longitude: start.longitude, label: 'Start' };
  });

  protected readonly hiddenPointPins = computed<MapPin[]>(() => {
    if (!this.challenge.hasValue()) {
      return [];
    }
    return this.challenge.value().hiddenPoints.map((point, index) => ({
      latitude: point.location.latitude,
      longitude: point.location.longitude,
      label: `Point ${index + 1}`,
    }));
  });

  // The main map shows the start location and every saved hidden point.
  protected readonly pins = computed<MapPin[]>(() => {
    const start = this.startPin();
    return start ? [start, ...this.hiddenPointPins()] : this.hiddenPointPins();
  });

  // One command runs at a time; its server message is shown under the map of the hidden
  // point form, and a short message confirms each command the server accepted.
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly success = signal<string | null>(null);

  // The hidden point form adds a point, or changes the point whose id it holds.
  protected readonly editingPointId = signal<string | null>(null);
  // The picked location is also handed back to the map as its initial location, so
  // clearing the form also clears the picked dot on the map.
  protected readonly pointLocation = signal<MapPin | null>(null);
  // While a point is being changed, its own pin is left out: the picked dot stands for it.
  protected readonly pointFormPins = computed<MapPin[]>(() => {
    const start = this.startPin();
    const editingPointId = this.editingPointId();
    const points = this.challenge.hasValue() ? this.challenge.value().hiddenPoints : [];
    const others = this.hiddenPointPins().filter((_, index) => points[index]?.id !== editingPointId);
    return start ? [start, ...others] : others;
  });

  // The form holds a single image. While it uploads its key is a temporary one; once the
  // server accepts it, the key becomes the image id the server returned.
  protected readonly image = signal<PickedImage | null>(null);
  protected readonly images = computed(() => {
    const image = this.image();
    return image ? [image] : [];
  });
  protected readonly imageError = signal<string | null>(null);
  // A missing image or location is reported only after the user has tried to save the point.
  protected readonly saveAttempted = signal(false);
  protected readonly saveBlocked = computed(() => this.pending() || this.image()?.uploading === true);

  protected async upload(file: File): Promise<void> {
    this.imageError.set(null);
    const previewUrl = URL.createObjectURL(file);
    this.image.set({ key: 'uploading', previewUrl, uploading: true });
    try {
      const uploaded = await this.huntAuthoring.uploadImage(file);
      this.image.set({ key: uploaded.id, previewUrl: uploaded.url, uploading: false });
    } catch (failure) {
      this.image.set(null);
      this.imageError.set(serverMessage(failure, 'Could not upload the image.'));
    } finally {
      URL.revokeObjectURL(previewUrl);
    }
  }

  // There is no endpoint for deleting an image; it is only taken out of the form.
  protected removeImage(): void {
    this.imageError.set(null);
    this.image.set(null);
  }

  protected startEditPoint(point: HuntHiddenPointDto): void {
    this.error.set(null);
    this.success.set(null);
    this.editingPointId.set(point.id);
    this.saveAttempted.set(false);
    this.pointLocation.set({ latitude: point.location.latitude, longitude: point.location.longitude });
    this.imageError.set(null);
    this.image.set({ key: point.imageId, previewUrl: point.imageUrl, uploading: false });
  }

  protected clearPointForm(): void {
    this.editingPointId.set(null);
    this.saveAttempted.set(false);
    this.pointLocation.set(null);
    this.image.set(null);
    this.imageError.set(null);
  }

  protected async savePoint(event: Event): Promise<void> {
    event.preventDefault();
    this.saveAttempted.set(true);
    const image = this.image();
    const location = this.pointLocation();
    if (image === null || location === null) {
      return;
    }
    const dto = {
      imageId: image.key,
      location: { latitude: location.latitude, longitude: location.longitude },
    };
    const pointId = this.editingPointId();

    this.pending.set(true);
    this.error.set(null);
    this.success.set(null);
    try {
      if (pointId === null) {
        await this.huntAuthoring.addHiddenPoint(this.id(), this.challengeId(), dto);
        this.success.set('The hidden point was added.');
      } else {
        await this.huntAuthoring.changeHiddenPoint(this.id(), this.challengeId(), pointId, dto);
        this.success.set('The hidden point was changed.');
      }
      this.clearPointForm();
      this.challenge.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not save the hidden point.'));
      this.challenge.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected async removePoint(pointId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.success.set(null);
    try {
      await this.huntAuthoring.removeHiddenPoint(this.id(), this.challengeId(), pointId);
      this.success.set('The hidden point was removed.');
      this.challenge.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not remove the hidden point.'));
      this.challenge.reload();
    } finally {
      this.pending.set(false);
    }
  }
}
