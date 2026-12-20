import { httpResource } from '@angular/common/http';
import { Component, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LeaderboardDto } from '../../api/games-api-types';

const pageSize = 20;

@Component({
  imports: [RouterLink],
  selector: 'app-hunt-leaderboard',
  styleUrl: './hunt-leaderboard.scss',
  templateUrl: './hunt-leaderboard.html',
})
export class HuntLeaderboard {
  readonly id = input.required<string>();

  protected readonly page = signal(1);

  // The server returns the shortest durations first, and answers with an error for a hunt that does not exist.
  protected readonly leaderboard = httpResource<LeaderboardDto>(
    () => `/api/games/treasure-hunts/${this.id()}/leaderboard?page=${this.page()}&pageSize=${pageSize}`,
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

  protected formatDuration(durationInMinutes: number): string {
    const minutes = Math.round(durationInMinutes);
    if (minutes < 60) {
      return `${minutes} min`;
    }
    return `${Math.floor(minutes / 60)} h ${minutes % 60} min`;
  }

  protected formatTime(time: string): string {
    return new Date(time).toLocaleString();
  }
}
