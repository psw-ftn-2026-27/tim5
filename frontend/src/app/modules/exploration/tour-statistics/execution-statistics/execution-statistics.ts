import { httpResource } from '@angular/common/http';
import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MapPin, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { TourExecutionStatisticsDto } from '../../api/exploration-api-types';

@Component({
  imports: [MapView, RouterLink],
  selector: 'app-execution-statistics',
  styleUrl: './execution-statistics.scss',
  templateUrl: './execution-statistics.html',
})
export class ExecutionStatistics {
  readonly id = input.required<string>();

  protected readonly statistics = httpResource<TourExecutionStatisticsDto>(
    () => `/api/exploration/tours/mine/${this.id()}/statistics`,
  );

  // Not found and a draft tour both arrive here; the server's message says which.
  protected readonly loadError = computed(() =>
    serverMessage(this.statistics.error(), 'Could not load the statistics.'),
  );

  // Only key points have a location, so the place before the first key point gets no pin.
  // The map cannot colour a pin, so its label carries the percentage instead.
  protected readonly pins = computed<MapPin[]>(() => {
    const places = this.statistics.hasValue() ? this.statistics.value().places : [];
    const pins: MapPin[] = [];
    for (const place of places) {
      if (place.location !== null) {
        pins.push({
          latitude: place.location.latitude,
          longitude: place.location.longitude,
          label: `${place.order} · ${this.percent(place.reachedPercentage)}`,
        });
      }
    }
    return pins;
  });

  protected percent(value: number): string {
    return `${Math.round(value)}%`;
  }

  // Durations arrive as minutes; null means there is nothing to average.
  protected minutes(value: number | null): string {
    return value === null ? '—' : `${Math.round(value)} min`;
  }
}
