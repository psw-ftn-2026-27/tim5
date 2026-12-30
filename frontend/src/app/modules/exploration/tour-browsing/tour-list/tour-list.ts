import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, min, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { MapCircle, MapPin, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  ActiveTourExecutionDto,
  PublishedTourDto,
  TourDifficulty,
  TourSearchCriteriaDto,
  TourSortOrder,
  TransportMode,
} from '../../api/exploration-api-types';
import { TourBrowsing } from '../tour-browsing';
import { TourCard } from '../tour-card/tour-card';

const pageSize = 20;

// The server rejects a larger radius.
const maxRadiusInKm = 100;

// One shared empty array, so the map sees no change while there are no pins.
const noPins: MapPin[] = [];

@Component({
  imports: [FormField, MapView, RouterLink, TourCard],
  selector: 'app-tour-list',
  styleUrl: './tour-list.scss',
  templateUrl: './tour-list.html',
})
export class TourList {
  protected readonly auth = inject(Auth);
  private readonly tourBrowsing = inject(TourBrowsing);

  protected readonly isExplorer = computed(() => this.auth.user()?.roles.includes('explorer') ?? false);

  // Only an explorer can have an active tour. Any error, including 404 (no active tour), hides the link.
  protected readonly activeExecution = httpResource<ActiveTourExecutionDto>(() =>
    this.isExplorer() ? '/api/exploration/executions/active' : undefined,
  );

  // The point picked on the map. Without it the radius has no effect.
  protected readonly location = signal<MapPin | null>(null);

  protected readonly form = form(
    signal({
      name: '',
      easy: false,
      moderate: false,
      hard: false,
      walking: false,
      bicycle: false,
      car: false,
      tags: '',
      minPrice: null as number | null,
      maxPrice: null as number | null,
      sort: 'Newest' as TourSortOrder,
      radiusInKm: null as number | null,
    }),
    (path) => {
      min(path.minPrice, 0, { message: 'Price cannot be negative.' });
      min(path.maxPrice, 0, { message: 'Price cannot be negative.' });
      validate(path.maxPrice, ({ value, valueOf }) => {
        const minPrice = valueOf(path.minPrice);
        const maxPrice = value();
        return minPrice !== null && maxPrice !== null && minPrice > maxPrice
          ? { kind: 'minAboveMax', message: 'Price from cannot be greater than price to.' }
          : null;
      });
      validate(path.radiusInKm, ({ value }) => {
        const radiusInKm = value();
        if (this.location() === null) {
          return null;
        }
        if (radiusInKm === null || radiusInKm <= 0) {
          return { kind: 'radiusNotPositive', message: 'Radius must be greater than 0 km.' };
        }
        if (radiusInKm > maxRadiusInKm) {
          return {
            kind: 'radiusTooLarge',
            message: `Radius cannot be greater than ${maxRadiusInKm} km.`,
          };
        }
        return null;
      });
    },
  );

  // The circle shows around the picked point as soon as the radius is valid, before any search.
  protected readonly circle = computed<MapCircle | null>(() => {
    const location = this.location();
    const radiusInKm = this.form.radiusInKm().value();
    if (location === null || radiusInKm === null || !this.form.radiusInKm().valid()) {
      return null;
    }
    return {
      latitude: location.latitude,
      longitude: location.longitude,
      radiusInMeters: radiusInKm * 1000,
    };
  });

  // The criteria of the last executed search. Paging reuses them, not the current form contents.
  private readonly criteria = signal<TourSearchCriteriaDto>({
    name: null,
    difficulties: null,
    tags: null,
    transports: null,
    minPrice: null,
    maxPrice: null,
    sort: 'Newest',
    latitude: null,
    longitude: null,
    radiusInKm: null,
  });

  protected readonly page = signal(1);

  protected readonly tours = httpResource<PageResult<PublishedTourDto>>(() => {
    const criteria = this.criteria();
    const parts = [`page=${this.page()}`, `pageSize=${pageSize}`, `sort=${criteria.sort}`];
    if (criteria.name !== null) {
      parts.push(`name=${encodeURIComponent(criteria.name)}`);
    }
    for (const difficulty of criteria.difficulties ?? []) {
      parts.push(`difficulties=${difficulty}`);
    }
    for (const tag of criteria.tags ?? []) {
      parts.push(`tags=${encodeURIComponent(tag)}`);
    }
    for (const transport of criteria.transports ?? []) {
      parts.push(`transports=${transport}`);
    }
    if (criteria.minPrice !== null) {
      parts.push(`minPrice=${criteria.minPrice}`);
    }
    if (criteria.maxPrice !== null) {
      parts.push(`maxPrice=${criteria.maxPrice}`);
    }
    if (criteria.latitude !== null && criteria.longitude !== null) {
      parts.push(`latitude=${criteria.latitude}`, `longitude=${criteria.longitude}`);
      parts.push(`radiusInKm=${criteria.radiusInKm}`);
    }
    return `/api/exploration/tours/published?${parts.join('&')}`;
  });

  protected readonly toursError = computed(() =>
    serverMessage(this.tours.error(), 'Could not load tours. Log in and try again.'),
  );

  // Pins show the tours of the current page, only after a search with a location.
  protected readonly pins = computed<MapPin[]>(() => {
    if (this.criteria().latitude === null || !this.tours.hasValue()) {
      return noPins;
    }
    const pins: MapPin[] = [];
    for (const tour of this.tours.value().items) {
      if (tour.startLocation !== null) {
        pins.push({
          latitude: tour.startLocation.latitude,
          longitude: tour.startLocation.longitude,
          label: tour.name,
        });
      }
    }
    return pins;
  });

  protected clearLocation(): void {
    this.location.set(null);
  }

  protected async search(event: Event): Promise<void> {
    event.preventDefault();
    // An impossible price range or radius keeps the current list and shows the error under its field.
    if (!this.form().valid()) {
      return;
    }
    const model = this.form().value();

    const difficulties: TourDifficulty[] = [];
    if (model.easy) {
      difficulties.push('Easy');
    }
    if (model.moderate) {
      difficulties.push('Moderate');
    }
    if (model.hard) {
      difficulties.push('Hard');
    }

    const transports: TransportMode[] = [];
    if (model.walking) {
      transports.push('Walking');
    }
    if (model.bicycle) {
      transports.push('Bicycle');
    }
    if (model.car) {
      transports.push('Car');
    }

    const tags = model.tags
      .split(',')
      .map((tag) => tag.trim())
      .filter((tag) => tag !== '');

    const location = this.location();
    const criteria: TourSearchCriteriaDto = {
      name: model.name === '' ? null : model.name,
      difficulties: difficulties.length > 0 ? difficulties : null,
      tags: tags.length > 0 ? tags : null,
      transports: transports.length > 0 ? transports : null,
      minPrice: model.minPrice,
      maxPrice: model.maxPrice,
      sort: model.sort,
      latitude: location?.latitude ?? null,
      longitude: location?.longitude ?? null,
      radiusInKm: location !== null ? model.radiusInKm : null,
    };
    this.criteria.set(criteria);
    this.page.set(1);

    // Only an explorer's search with a location is recorded; paging does not record.
    // The results come from the separate query, so a failed recording is not shown.
    if (location !== null && this.isExplorer()) {
      try {
        await this.tourBrowsing.recordLocationSearch(criteria);
      } catch {
        // The explorer still sees the results, so there is nothing to show.
      }
    }
  }

  protected isLastPage(totalCount: number): boolean {
    return this.page() * pageSize >= totalCount;
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }
}
