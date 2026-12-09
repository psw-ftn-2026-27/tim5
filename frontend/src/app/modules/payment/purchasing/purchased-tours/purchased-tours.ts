import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PurchasedBundleDto, PurchasedTourDto } from '../../api/payment-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-purchased-tours',
  styleUrl: './purchased-tours.scss',
  templateUrl: './purchased-tours.html',
})
export class PurchasedTours {
  protected readonly purchases = httpResource<PurchasedTourDto[]>(() => '/api/payment/purchases');
  protected readonly bundles = httpResource<PurchasedBundleDto[]>(() => '/api/payment/purchases/bundles');

  protected localTime(purchasedAt: string): string {
    return new Date(purchasedAt).toLocaleString();
  }

  protected productNames(bundle: PurchasedBundleDto): string {
    return bundle.products.map((product) => product.name).join(', ');
  }
}
