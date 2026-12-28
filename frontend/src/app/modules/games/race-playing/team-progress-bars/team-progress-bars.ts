import { Component, input } from '@angular/core';
import { TeamProgressDto } from '../../api/games-api-types';

@Component({
  selector: 'app-team-progress-bars',
  styleUrl: './team-progress-bars.scss',
  templateUrl: './team-progress-bars.html',
})
export class TeamProgressBars {
  readonly teams = input.required<TeamProgressDto[]>();
  readonly stepCount = input.required<number>();
}
