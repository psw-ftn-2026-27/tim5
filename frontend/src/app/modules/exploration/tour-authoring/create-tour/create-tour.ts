import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, min, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { MapPin, MapPoint, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  CreateTourDto,
  GeoBoundsDto,
  TourDifficulty,
  ZoneDemandDto,
} from '../../api/exploration-api-types';
import { TourAuthoring } from '../tour-authoring';

interface ZoneInPeriod {
  row: number;
  column: number;
  from: string;
  to: string;
}

@Component({
  imports: [FormField, MapView, RouterLink],
  selector: 'app-create-tour',
  styleUrl: './create-tour.scss',
  templateUrl: './create-tour.html',
})
export class CreateTour {
  private readonly tourAuthoring = inject(TourAuthoring);
  private readonly router = inject(Router);

  // Route parameters. All four are missing on the plain create route.
  readonly row = input<string>();
  readonly column = input<string>();
  readonly from = input<string>();
  readonly to = input<string>();

  // Null means an ordinary tour, without a zone.
  private readonly zone = computed<ZoneInPeriod | null>(() => {
    const row = this.row();
    const column = this.column();
    const from = this.from();
    const to = this.to();
    if (row === undefined || column === undefined || from === undefined || to === undefined) {
      return null;
    }
    return { row: Number(row), column: Number(column), from, to };
  });

  protected readonly zoneDemand = httpResource<ZoneDemandDto>(() => {
    const zone = this.zone();
    if (zone === null) {
      return undefined;
    }
    const url = `/api/exploration/location-searches/demand/zones/${zone.row}/${zone.column}`;
    return `${url}?from=${zone.from}&to=${zone.to}`;
  });

  protected readonly zoneDemandError = computed(() =>
    serverMessage(this.zoneDemand.error(), 'Could not load the zone details. Try again later.'),
  );

  protected readonly pins = computed<MapPin[]>(() =>
    this.zoneDemand.hasValue() ? [this.centre(this.zoneDemand.value().bounds)] : [],
  );

  // A tour from a zone shows the suggestion first; an ordinary tour shows the form at once.
  private readonly suggestionUsed = signal(false);
  protected readonly formOpen = computed(() => this.zone() === null || this.suggestionUsed());

  protected readonly form = form(
    signal({
      name: '',
      description: '',
      difficulty: 'Easy' as TourDifficulty,
      tags: '',
      groupSizeMin: null as number | null,
      groupSizeMax: null as number | null,
    }),
    (path) => {
      required(path.name, { message: 'Name is required.' });
      required(path.description, { message: 'Description is required.' });
      required(path.groupSizeMin, { message: 'Min is required.' });
      min(path.groupSizeMin, 1, { message: 'Min must be at least 1.' });
      required(path.groupSizeMax, { message: 'Max is required.' });
    },
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // A field without a suggestion keeps its initial value.
  protected useSuggestion(details: ZoneDemandDto): void {
    const model = this.form().value();
    this.form().reset({
      ...model,
      difficulty: details.topDifficulties[0] ?? model.difficulty,
      tags: details.topTags.join(', '),
    });
    this.suggestionUsed.set(true);
  }

  protected centreText(bounds: GeoBoundsDto): string {
    const centre = this.centre(bounds);
    return `${centre.latitude.toFixed(4)}, ${centre.longitude.toFixed(4)}`;
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const groupSizeMin = this.form.groupSizeMin().value();
    const groupSizeMax = this.form.groupSizeMax().value();
    if (groupSizeMin === null || groupSizeMax === null) {
      return;
    }
    const tour: CreateTourDto = {
      name: this.form.name().value(),
      description: this.form.description().value(),
      difficulty: this.form.difficulty().value(),
      tags: this.form
        .tags()
        .value()
        .split(',')
        .map((tag) => tag.trim())
        .filter((tag) => tag !== ''),
      recommendedGroupSize: { min: groupSizeMin, max: groupSizeMax },
    };
    const zone = this.zone();
    this.pending.set(true);
    this.error.set(null);
    try {
      if (zone === null) {
        await this.tourAuthoring.create(tour);
      } else {
        await this.tourAuthoring.createFromZone({ ...zone, tour });
      }
      await this.router.navigate(['/exploration/mine']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not create the tour.'));
    } finally {
      this.pending.set(false);
    }
  }

  private centre(bounds: GeoBoundsDto): MapPoint {
    return {
      latitude: (bounds.minLatitude + bounds.maxLatitude) / 2,
      longitude: (bounds.minLongitude + bounds.maxLongitude) / 2,
    };
  }
}
