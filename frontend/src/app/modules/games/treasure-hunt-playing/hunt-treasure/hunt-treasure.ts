import { httpResource } from '@angular/common/http';
import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TreasureDto } from '../../api/games-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-hunt-treasure',
  styleUrl: './hunt-treasure.scss',
  templateUrl: './hunt-treasure.html',
})
export class HuntTreasure {
  readonly id = input.required<string>();

  // The server answers with an error when the explorer has no completed attempt of this hunt.
  protected readonly treasure = httpResource<TreasureDto>(
    () => `/api/games/treasure-hunts/${this.id()}/treasure`,
  );

  protected formatDuration(durationInMinutes: number): string {
    const minutes = Math.round(durationInMinutes);
    if (minutes < 60) {
      return `${minutes} min`;
    }
    return `${Math.floor(minutes / 60)} h ${minutes % 60} min`;
  }
}
