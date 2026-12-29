import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { DailyEarningsDto, DiscountableProductDto, SalesOverviewDto } from '../../api/payment-api-types';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-sales-overview',
  styleUrl: './sales-overview.scss',
  templateUrl: './sales-overview.html',
})
export class SalesOverview {
  // Empty values leave the choice to the server: the last 30 days and all of the author's products.
  protected readonly form = form(signal({ from: '', to: '', productId: '' }));

  protected readonly products = httpResource<DiscountableProductDto[]>(
    () => '/api/payment/discounts/products',
  );

  // Every change of the period or the product builds a new URL, so the overview is read again.
  protected readonly overview = httpResource<SalesOverviewDto>(() => {
    const params = new URLSearchParams();
    const from = this.form.from().value();
    const to = this.form.to().value();
    const productId = this.form.productId().value();
    if (from) {
      params.set('from', from);
    }
    if (to) {
      params.set('to', to);
    }
    if (productId) {
      params.set('productId', productId);
    }
    const query = params.toString();
    return `/api/payment/sales${query ? `?${query}` : ''}`;
  });

  // The highest daily value is the full height of the chart.
  protected readonly highestDay = computed(() =>
    Math.max(0, ...(this.overview.value()?.dailyEarnings.map((day) => day.earnings) ?? [])),
  );

  protected overviewError(): string {
    return serverMessage(this.overview.error(), 'Could not load the sales overview. Try again later.');
  }

  protected hasSales(overview: SalesOverviewDto): boolean {
    return overview.singleSales.salesCount + overview.bundleSales.salesCount > 0;
  }

  protected barHeight(day: DailyEarningsDto): number {
    const highest = this.highestDay();
    return highest === 0 ? 0 : (day.earnings / highest) * 100;
  }

  protected amount(value: number): string {
    return value.toFixed(2);
  }
}
