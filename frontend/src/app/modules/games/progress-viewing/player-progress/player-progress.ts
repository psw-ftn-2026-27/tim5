import { httpResource } from '@angular/common/http';
import { Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { BadgeDto, PlayerProgressDto, XpGainDto } from '../../api/games-api-types';

const pageSize = 20;

@Component({
  imports: [RouterLink],
  selector: 'app-player-progress',
  styleUrl: './player-progress.scss',
  templateUrl: './player-progress.html',
})
export class PlayerProgress {
  protected readonly progress = httpResource<PlayerProgressDto>(() => '/api/games/progress');

  // A resource of its own, so badges that fail to load leave the rest of the page in place.
  protected readonly badges = httpResource<BadgeDto[]>(() => '/api/games/progress/badges');

  protected readonly page = signal(1);

  // The server returns the newest gains first.
  protected readonly xpHistory = httpResource<PageResult<XpGainDto>>(
    () => `/api/games/progress/xp-history?page=${this.page()}&pageSize=${pageSize}`,
  );

  protected isLastPage(totalCount: number): boolean {
    return this.page() * pageSize >= totalCount;
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }

  protected formatTime(time: string): string {
    return new Date(time).toLocaleString();
  }
}
