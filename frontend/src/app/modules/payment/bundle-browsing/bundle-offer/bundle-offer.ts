import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { FormField, form, max, min, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  BundleSearchCriteriaDto,
  BundleSortOrder,
  OfferedBundleDto,
} from '../../api/payment-api-types';

const pageSize = 20;

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-bundle-offer',
  styleUrl: './bundle-offer.scss',
  templateUrl: './bundle-offer.html',
})
export class BundleOffer {
  protected readonly form = form(
    signal({
      name: '',
      latitude: null as number | null,
      longitude: null as number | null,
      radiusKm: null as number | null,
      sort: 'PriceAscending' as BundleSortOrder,
    }),
    (path) => {
      min(path.latitude, -90, { message: 'Latitude must be between -90 and 90.' });
      max(path.latitude, 90, { message: 'Latitude must be between -90 and 90.' });
      min(path.longitude, -180, { message: 'Longitude must be between -180 and 180.' });
      max(path.longitude, 180, { message: 'Longitude must be between -180 and 180.' });
      validate(path.radiusKm, ({ value }) => {
        const radiusKm = value();
        return radiusKm !== null && radiusKm <= 0
          ? { kind: 'radiusNotPositive', message: 'Radius must be greater than 0.' }
          : null;
      });
      validate(path.radiusKm, ({ value, valueOf }) => {
        const given = [valueOf(path.latitude), valueOf(path.longitude), value()].filter(
          (part) => part !== null,
        ).length;
        return given !== 0 && given !== 3
          ? { kind: 'partialArea', message: 'Give latitude, longitude and radius together, or none of them.' }
          : null;
      });
    },
  );

  // The criteria of the last executed search. Paging reuses them, not the current form contents.
  private readonly criteria = signal<BundleSearchCriteriaDto>({
    name: null,
    latitude: null,
    longitude: null,
    radiusKm: null,
    sort: 'PriceAscending',
  });

  protected readonly page = signal(1);

  protected readonly bundles = httpResource<PageResult<OfferedBundleDto>>(() => {
    const criteria = this.criteria();
    const parts = [`page=${this.page()}`, `pageSize=${pageSize}`, `sort=${criteria.sort}`];
    if (criteria.name !== null) {
      parts.push(`name=${encodeURIComponent(criteria.name)}`);
    }
    if (criteria.latitude !== null) {
      parts.push(`latitude=${criteria.latitude}`);
    }
    if (criteria.longitude !== null) {
      parts.push(`longitude=${criteria.longitude}`);
    }
    if (criteria.radiusKm !== null) {
      parts.push(`radiusKm=${criteria.radiusKm}`);
    }
    return `/api/payment/offer?${parts.join('&')}`;
  });

  // A refused search is reported in the search section, above the list.
  protected readonly searchError = computed(() => {
    const failure = this.bundles.error();
    return failure
      ? serverMessage(failure, 'Could not load the bundle offer. Log in as an explorer and try again.')
      : null;
  });

  protected search(event: Event): void {
    event.preventDefault();
    // An invalid area keeps the current list and shows the error under its field.
    if (!this.form().valid()) {
      return;
    }
    const model = this.form().value();
    this.criteria.set({
      name: model.name === '' ? null : model.name,
      latitude: model.latitude,
      longitude: model.longitude,
      radiusKm: model.radiusKm,
      sort: model.sort,
    });
    this.page.set(1);
  }

  protected productNames(bundle: OfferedBundleDto): string {
    return bundle.products.map((product) => product.name).join(', ');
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
