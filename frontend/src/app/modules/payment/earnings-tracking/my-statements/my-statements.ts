import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { StatementSummaryDto } from '../../api/payment-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-my-statements',
  styleUrl: './my-statements.scss',
  templateUrl: './my-statements.html',
})
export class MyStatements {
  protected readonly statements = httpResource<StatementSummaryDto[]>(() => '/api/payment/earnings');

  // "2026-11": the month is always shown with two digits.
  protected period(statement: StatementSummaryDto): string {
    return `${statement.year}-${String(statement.month).padStart(2, '0')}`;
  }
}
