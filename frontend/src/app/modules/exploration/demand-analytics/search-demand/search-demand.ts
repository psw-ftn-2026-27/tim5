import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { FormField, form, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { MapCircle, MapPin, MapPoint, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  DemandDto,
  DemandZoneDto,
  GeoBoundsDto,
  PriceRangeDto,
  ZoneDemandDto,
} from '../../api/exploration-api-types';

// The server rejects a larger radius.
const maxRadiusInKm = 100;

const defaultPeriodInDays = 30;

// The colour mark depends only on the number of searches in the zone, never on the other zones shown.
// A highlighted zone has at least 10 searches.
const mediumDemandFrom = 25;
const highDemandFrom = 50;

// One shared empty array, so the map sees no change while there are no pins.
const noPins: MapPin[] = [];

interface DemandCriteria {
  latitude: number;
  longitude: number;
  radiusInKm: number;
  from: string;
  to: string;
}

@Component({
  imports: [FormField, MapView, RouterLink],
  selector: 'app-search-demand',
  styleUrl: './search-demand.scss',
  templateUrl: './search-demand.html',
})
export class SearchDemand {
  protected readonly location = signal<MapPin | null>(null);

  // The first and the last day both count, so the first day is 29 days before today.
  protected readonly form = form(
    signal({
      radiusInKm: null as number | null,
      from: this.utcDay(defaultPeriodInDays - 1),
      to: this.utcDay(0),
    }),
    (path) => {
      validate(path.radiusInKm, ({ value }) => {
        const radiusInKm = value();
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
      required(path.from, { message: 'Start date is required.' });
      required(path.to, { message: 'End date is required.' });
      validate(path.to, ({ value, valueOf }) => {
        const from = valueOf(path.from);
        const to = value();
        return from !== '' && to !== '' && from > to
          ? { kind: 'fromAfterTo', message: 'The start date cannot be after the end date.' }
          : null;
      });
      validate(path.to, ({ value, valueOf }) => {
        const from = valueOf(path.from);
        const to = value();
        return from !== '' && to !== '' && to >= this.sameDayNextYear(from)
          ? { kind: 'periodTooLong', message: 'The period cannot be longer than one year.' }
          : null;
      });
    },
  );

  // Set by the first "Show", so the missing point is not reported before the author tries.
  protected readonly showAttempted = signal(false);

  // The circle shows around the picked point as soon as the radius is valid, before any "Show".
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

  // The circle and period of the last "Show". Everything below the form uses them, not the current
  // form contents.
  private readonly criteria = signal<DemandCriteria | null>(null);

  protected readonly demand = httpResource<DemandDto>(() => {
    const criteria = this.criteria();
    if (criteria === null) {
      return undefined;
    }
    const parts = [
      `latitude=${criteria.latitude}`,
      `longitude=${criteria.longitude}`,
      `radiusInKm=${criteria.radiusInKm}`,
      `from=${criteria.from}`,
      `to=${criteria.to}`,
    ];
    return `/api/exploration/location-searches/demand?${parts.join('&')}`;
  });

  protected readonly demandError = computed(() =>
    serverMessage(this.demand.error(), 'Could not load the search demand. Try again later.'),
  );

  // A zone has the numbers of the whole zone, so it is shown even when the circle has no searches.
  protected readonly pins = computed<MapPin[]>(() => {
    if (!this.demand.hasValue()) {
      return noPins;
    }
    const demand = this.demand.value();
    if (demand.zones.length === 0) {
      return noPins;
    }
    return demand.zones.map((zone) => ({
      ...this.centre(zone.bounds),
      label: zone.status === 'Covered' ? `Covered · ${zone.searchCount}` : `${zone.searchCount}`,
    }));
  });

  protected readonly selectedZone = signal<DemandZoneDto | null>(null);

  protected readonly zoneDemand = httpResource<ZoneDemandDto>(() => {
    const zone = this.selectedZone();
    const criteria = this.criteria();
    if (zone === null || criteria === null) {
      return undefined;
    }
    const url = `/api/exploration/location-searches/demand/zones/${zone.row}/${zone.column}`;
    return `${url}?from=${criteria.from}&to=${criteria.to}`;
  });

  protected readonly zoneDemandError = computed(() =>
    serverMessage(this.zoneDemand.error(), 'Could not load the zone details. Try again later.'),
  );

  // Only a highlighted zone can start a tour. The period is the one its details are shown for.
  protected readonly createTourLink = computed(() => {
    const zone = this.selectedZone();
    const criteria = this.criteria();
    if (zone === null || criteria === null || zone.status !== 'Highlighted') {
      return null;
    }
    return ['/exploration/create', zone.row, zone.column, criteria.from, criteria.to];
  });

  protected show(event: Event): void {
    event.preventDefault();
    this.showAttempted.set(true);
    this.form().markAsTouched();
    const location = this.location();
    const model = this.form().value();
    // An invalid form keeps the shown data and reports the error under its field.
    if (location === null || model.radiusInKm === null || !this.form().valid()) {
      return;
    }
    this.selectedZone.set(null);
    // Always a new object, so the demand is read again even when the values are the same.
    this.criteria.set({
      latitude: location.latitude,
      longitude: location.longitude,
      radiusInKm: model.radiusInKm,
      from: model.from,
      to: model.to,
    });
  }

  protected centreText(bounds: GeoBoundsDto): string {
    const centre = this.centre(bounds);
    return `${centre.latitude.toFixed(4)}, ${centre.longitude.toFixed(4)}`;
  }

  // Only a covered zone has the moment of publishing.
  protected statusText(zone: DemandZoneDto): string {
    return zone.publishedAt === null
      ? 'Highlighted'
      : `Covered since ${this.day(zone.publishedAt)}`;
  }

  // The UTC day of the moment, in the same format as the period and the weeks.
  protected day(moment: string): string {
    return moment.slice(0, 10);
  }

  // Null means there is nothing to average.
  protected average(value: number | null): string {
    return value === null ? '—' : value.toFixed(2);
  }

  protected list(values: string[]): string {
    return values.length === 0 ? '—' : values.join(', ');
  }

  protected priceRanges(ranges: PriceRangeDto[]): string {
    return this.list(ranges.map((range) => this.priceRange(range)));
  }

  protected isMediumDemand(zone: DemandZoneDto): boolean {
    return zone.searchCount >= mediumDemandFrom && zone.searchCount < highDemandFrom;
  }

  protected isHighDemand(zone: DemandZoneDto): boolean {
    return zone.searchCount >= highDemandFrom;
  }

  // Either end of the range may be open.
  private priceRange(range: PriceRangeDto): string {
    if (range.min === null) {
      return `up to ${range.max} EC`;
    }
    if (range.max === null) {
      return `from ${range.min} EC`;
    }
    return `${range.min}–${range.max} EC`;
  }

  private centre(bounds: GeoBoundsDto): MapPoint {
    return {
      latitude: (bounds.minLatitude + bounds.maxLatitude) / 2,
      longitude: (bounds.minLongitude + bounds.maxLongitude) / 2,
    };
  }

  // Both ends of the period count, so a period of exactly one year ends the day before this one.
  private sameDayNextYear(day: string): string {
    const nextYear = Number(day.slice(0, 4)) + 1;
    return `${String(nextYear).padStart(4, '0')}${day.slice(4)}`;
  }

  // The server's days are UTC, so the default period is too. The format is yyyy-MM-dd.
  private utcDay(daysAgo: number): string {
    const day = new Date();
    day.setUTCDate(day.getUTCDate() - daysAgo);
    return day.toISOString().slice(0, 10);
  }
}
