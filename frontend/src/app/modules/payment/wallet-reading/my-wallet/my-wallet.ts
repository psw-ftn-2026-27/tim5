import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TransactionDto, WalletDto } from '../../api/payment-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-my-wallet',
  styleUrl: './my-wallet.scss',
  templateUrl: './my-wallet.html',
})
export class MyWallet {
  protected readonly wallet = httpResource<WalletDto>(() => '/api/payment/wallets/mine');

  protected localTime(occurredAt: string): string {
    return new Date(occurredAt).toLocaleString();
  }

  // "2026-11": the month of the paid-out statement, always with two digits.
  protected period(transaction: TransactionDto): string {
    return `${transaction.statementYear}-${String(transaction.statementMonth).padStart(2, '0')}`;
  }
}
