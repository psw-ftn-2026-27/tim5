import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, min, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import {
  ActiveTourExecutionDto,
  PublishedTourDto,
  TourDifficulty,
  TourSearchCriteriaDto,
  TourSortOrder,
  TransportMode,
} from '../../api/exploration-api-types';
import { TourCard } from '../tour-card/tour-card';

const pageSize = 20;

@Component({
  imports: [FormField, RouterLink, TourCard],
  selector: 'app-tour-list',
  styleUrl: './tour-list.scss',
  templateUrl: './tour-list.html',
})
export class TourList {
  protected readonly auth = inject(Auth);

  protected readonly isExplorer = computed(() => this.auth.user()?.roles.includes('explorer') ?? false);

  // Only an explorer can have an active tour. Any error, including 404 (no active tour), hides the link.
  protected readonly activeExecution = httpResource<ActiveTourExecutionDto>(() =>
    this.isExplorer() ? '/api/exploration/executions/active' : undefined,
  );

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
    },
  );

  // The criteria of the last executed search. Paging reuses them, not the current form contents.
  private readonly criteria = signal<TourSearchCriteriaDto>({
    name: null,
    difficulties: null,
    tags: null,
    transports: null,
    minPrice: null,
    maxPrice: null,
    sort: 'Newest',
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
    return `/api/exploration/tours/published?${parts.join('&')}`;
  });

  protected search(event: Event): void {
    event.preventDefault();
    // An impossible price range keeps the current list and shows the error under the price field.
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

    this.criteria.set({
      name: model.name === '' ? null : model.name,
      difficulties: difficulties.length > 0 ? difficulties : null,
      tags: tags.length > 0 ? tags : null,
      transports: transports.length > 0 ? transports : null,
      minPrice: model.minPrice,
      maxPrice: model.maxPrice,
      sort: model.sort,
    });
    this.page.set(1);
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
