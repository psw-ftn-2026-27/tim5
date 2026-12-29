import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MapPin, MapPoint, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { ExecutionDetailsDto, LocationDto } from '../../api/exploration-api-types';

@Component({
  imports: [MapView, RouterLink],
  selector: 'app-execution-details',
  styleUrl: './execution-details.scss',
  templateUrl: './execution-details.html',
})
export class ExecutionDetails {
  readonly id = input.required<string>();

  protected readonly execution = httpResource<ExecutionDetailsDto>(
    () => `/api/exploration/executions/${this.id()}`,
  );

  // Another explorer's execution and a missing one both arrive as 404 and show the same message.
  protected readonly doesNotExist = computed(() => {
    const failure = this.execution.error();
    return failure instanceof HttpErrorResponse && failure.status === 404;
  });

  protected readonly loadError = computed(() =>
    serverMessage(this.execution.error(), 'Could not load the execution.'),
  );

  // The server sends the planned path only when the rules allow it (a completed or an abandoned
  // execution); then the pins are the tour's key points in order and the map draws the route
  // through them. Otherwise the pins are only the reached key points, without a route.
  protected readonly showPlannedPath = computed(
    () => this.execution.hasValue() && this.execution.value().plannedPath.length > 0,
  );

  // Each pin is labelled with the key point it stands for: a reached one with its arrival time,
  // a missed one as missed. A planned point is matched to its key point by its location.
  protected readonly pins = computed<MapPin[]>(() => {
    if (!this.execution.hasValue()) {
      return [];
    }
    const current = this.execution.value();
    if (current.plannedPath.length === 0) {
      return current.reachedKeyPoints.map((keyPoint) => ({
        latitude: keyPoint.location.latitude,
        longitude: keyPoint.location.longitude,
        label: `${keyPoint.name} · ${this.localTime(keyPoint.reachedAt)}`,
      }));
    }
    return current.plannedPath.map((location) => {
      const reached = current.reachedKeyPoints.find((keyPoint) =>
        this.isSameLocation(keyPoint.location, location),
      );
      const missed = current.missedKeyPoints.find((keyPoint) =>
        this.isSameLocation(keyPoint.location, location),
      );
      let label: string | undefined = undefined;
      if (reached !== undefined) {
        label = `${reached.name} · ${this.localTime(reached.reachedAt)}`;
      } else if (missed !== undefined) {
        label = `${missed.name} · missed`;
      }
      return { latitude: location.latitude, longitude: location.longitude, label };
    });
  });

  // The recorded path is one line; an execution without a recorded path has none.
  protected readonly tracks = computed<MapPoint[][]>(() => {
    if (!this.execution.hasValue() || this.execution.value().actualPath.length === 0) {
      return [];
    }
    return [this.execution.value().actualPath];
  });

  private isSameLocation(first: LocationDto, second: LocationDto): boolean {
    return first.latitude === second.latitude && first.longitude === second.longitude;
  }

  protected localDate(value: string): string {
    return new Date(value).toLocaleString();
  }

  protected localTime(value: string): string {
    return new Date(value).toLocaleTimeString();
  }

  protected minutes(value: number): string {
    return `${Math.round(value)} min`;
  }

  protected percent(value: number): string {
    return `${Math.round(value)}%`;
  }

  protected kilometres(meters: number): string {
    return `${(meters / 1000).toFixed(2)} km`;
  }
}
