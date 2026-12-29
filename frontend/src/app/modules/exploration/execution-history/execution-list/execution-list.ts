import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  ExecutionHistoryItemDto,
  ExplorationStatisticsDto,
} from '../../api/exploration-api-types';

const pageSize = 20;

@Component({
  imports: [RouterLink],
  selector: 'app-execution-list',
  styleUrl: './execution-list.scss',
  templateUrl: './execution-list.html',
})
export class ExecutionList {
  protected readonly page = signal(1);

  // The server returns the explorer's own executions, newest first.
  protected readonly executions = httpResource<PageResult<ExecutionHistoryItemDto>>(
    () => `/api/exploration/executions?page=${this.page()}&pageSize=${pageSize}`,
  );

  protected readonly loadError = computed(() =>
    serverMessage(this.executions.error(), 'Could not load your tour history.'),
  );

  // Read apart from the table: it covers all executions, so paging does not reload it,
  // and its failure leaves the table working.
  protected readonly statistics = httpResource<ExplorationStatisticsDto>(
    () => '/api/exploration/executions/statistics',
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

  protected localDate(startedAt: string): string {
    return new Date(startedAt).toLocaleString();
  }

  protected minutes(value: number): string {
    return `${Math.round(value)} min`;
  }

  protected percent(value: number): string {
    return `${Math.round(value)}%`;
  }

  // Null means there is no completed execution to average.
  protected averageMinutes(value: number | null): string {
    return value === null ? '—' : this.minutes(value);
  }

  protected kilometres(value: number): string {
    return `${value.toFixed(2)} km`;
  }

  protected tags(tags: string[]): string {
    return tags.length === 0 ? '—' : tags.join(', ');
  }
}
