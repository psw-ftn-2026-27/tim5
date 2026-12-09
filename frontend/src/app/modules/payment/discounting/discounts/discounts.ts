import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, max, min, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { DiscountDto, DiscountResultsDto, DiscountableProductDto } from '../../api/payment-api-types';
import { Discounting } from '../discounting';

type RowAction = 'delete' | 'end';

const EMPTY_FORM = { percentage: null as number | null, startDate: '', endDate: '' };

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-discounts',
  styleUrl: './discounts.scss',
  templateUrl: './discounts.html',
})
export class Discounts {
  private readonly discounting = inject(Discounting);

  protected readonly discounts = httpResource<DiscountDto[]>(() => '/api/payment/discounts');
  protected readonly products = httpResource<DiscountableProductDto[]>(
    () => '/api/payment/discounts/products',
  );

  // The ended discount whose results section is open, or null when the section is closed.
  protected readonly resultsId = signal<string | null>(null);

  protected readonly results = httpResource<DiscountResultsDto>(() => {
    const id = this.resultsId();
    return id ? `/api/payment/discounts/${id}/results` : undefined;
  });

  protected readonly form = form(signal({ ...EMPTY_FORM }), (path) => {
    required(path.percentage, { message: 'Discount percentage is required.' });
    min(path.percentage, 1, { message: 'Discount must be at least 1%.' });
    max(path.percentage, 99, { message: 'Discount cannot exceed 99%.' });
    validate(path.percentage, ({ value }) =>
      value() === null || Number.isInteger(value())
        ? undefined
        : { kind: 'integer', message: 'Discount must be a whole number.' },
    );
    required(path.startDate, { message: 'Start date is required.' });
    required(path.endDate, { message: 'End date is required.' });
  });

  protected readonly showForm = signal(false);
  protected readonly editingId = signal<string | null>(null);
  protected readonly selectedProductIds = signal<string[]>([]);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly confirming = signal<{ id: string; action: RowAction } | null>(null);
  protected readonly rowError = signal<{ id: string; message: string } | null>(null);

  protected openCreate(): void {
    this.form().reset({ ...EMPTY_FORM });
    this.selectedProductIds.set([]);
    this.editingId.set(null);
    this.error.set(null);
    this.showForm.set(true);
  }

  protected openEdit(discount: DiscountDto): void {
    this.form().reset({
      percentage: discount.percentage,
      startDate: discount.startDate,
      endDate: discount.endDate,
    });
    this.selectedProductIds.set(discount.products.map((product) => product.productId));
    this.editingId.set(discount.id);
    this.error.set(null);
    this.showForm.set(true);
  }

  protected closeForm(): void {
    this.showForm.set(false);
    this.editingId.set(null);
    this.error.set(null);
  }

  protected isSelected(productId: string): boolean {
    return this.selectedProductIds().includes(productId);
  }

  protected addProduct(productId: string): void {
    this.selectedProductIds.update((ids) => [...ids, productId]);
  }

  protected removeProduct(productId: string): void {
    this.selectedProductIds.update((ids) => ids.filter((id) => id !== productId));
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    const values = this.form().value();
    if (values.percentage === null || !this.form().valid()) {
      return;
    }

    const dto = {
      productIds: this.selectedProductIds(),
      percentage: values.percentage,
      startDate: values.startDate,
      endDate: values.endDate,
    };
    const editingId = this.editingId();

    this.pending.set(true);
    this.error.set(null);
    try {
      if (editingId) {
        await this.discounting.changeDiscount(editingId, dto);
      } else {
        await this.discounting.createDiscount(dto);
      }
      this.closeForm();
      this.discounts.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The discount was not saved. Check the details and try again.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected askToConfirm(discount: DiscountDto, action: RowAction): void {
    this.rowError.set(null);
    this.confirming.set({ id: discount.id, action });
  }

  protected isConfirming(discount: DiscountDto, action: RowAction): boolean {
    const confirming = this.confirming();
    return confirming?.id === discount.id && confirming.action === action;
  }

  protected cancelConfirm(): void {
    this.confirming.set(null);
  }

  protected rowErrorFor(discount: DiscountDto): string | null {
    const rowError = this.rowError();
    return rowError?.id === discount.id ? rowError.message : null;
  }

  protected async confirm(discount: DiscountDto, action: RowAction): Promise<void> {
    this.pending.set(true);
    this.rowError.set(null);
    try {
      if (action === 'delete') {
        await this.discounting.deleteDiscount(discount.id);
      } else {
        await this.discounting.endDiscountEarly(discount.id);
      }
    } catch (failure) {
      const fallback = action === 'delete' ? 'The discount was not deleted.' : 'The discount was not ended.';
      this.rowError.set({ id: discount.id, message: serverMessage(failure, fallback) });
    } finally {
      this.confirming.set(null);
      this.pending.set(false);
      this.discounts.reload();
    }
  }

  protected openResults(discount: DiscountDto): void {
    this.resultsId.set(discount.id);
  }

  protected closeResults(): void {
    this.resultsId.set(null);
  }

  protected resultsError(): string {
    return serverMessage(this.results.error(), 'Could not load the discount results. Try again later.');
  }

  // "1 sale", "2 sales": the word is singular only for exactly one.
  protected count(value: number, word: string): string {
    return value === 1 ? `${value} ${word}` : `${value} ${word}s`;
  }

  protected productNames(discount: DiscountDto): string {
    return discount.products.map((product) => product.name).join(', ');
  }
}
