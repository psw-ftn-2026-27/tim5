import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TreasureHuntCardDto } from '../../api/games-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-hunt-card',
  styleUrl: './hunt-card.scss',
  templateUrl: './hunt-card.html',
})
export class HuntCard {
  readonly hunt = input.required<TreasureHuntCardDto>();
  readonly pending = input(false);

  readonly abandon = output<string>();
}
