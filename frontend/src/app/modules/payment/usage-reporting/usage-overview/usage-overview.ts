import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { UsageOverviewDto } from '../../api/payment-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-usage-overview',
  styleUrl: './usage-overview.scss',
  templateUrl: './usage-overview.html',
})
export class UsageOverview {
  protected readonly overview = httpResource<UsageOverviewDto>(() => '/api/payment/usage');

  protected overviewError(): string {
    return serverMessage(this.overview.error(), 'Could not load the usage overview. Try again later.');
  }

  // The server sends unrounded percentages; the page shows whole percents.
  protected percentage(value: number): string {
    return value.toFixed(0);
  }

  protected rating(value: number): string {
    return value.toFixed(1);
  }
}
