import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, min, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { BundleDto, BundleableProductDto } from '../../api/payment-api-types';
import { Bundling } from '../bundling';

const EMPTY_FORM = { name: '', price: null as number | null };

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-bundles',
  styleUrl: './bundles.scss',
  templateUrl: './bundles.html',
})
export class Bundles {
  private readonly bundling = inject(Bundling);

  protected readonly bundles = httpResource<BundleDto[]>(() => '/api/payment/bundles');
  protected readonly products = httpResource<BundleableProductDto[]>(
    () => '/api/payment/bundles/products',
  );

  protected readonly form = form(signal({ ...EMPTY_FORM }), (path) => {
    required(path.name, { message: 'Bundle name is required.' });
    required(path.price, { message: 'Bundle price is required.' });
    min(path.price, 1, { message: 'Price must be greater than 0.' });
    validate(path.price, ({ value }) =>
      value() === null || Number.isInteger(value())
        ? undefined
        : { kind: 'integer', message: 'Price must be a whole number.' },
    );
  });

  protected readonly showForm = signal(false);
  protected readonly editingId = signal<string | null>(null);
  protected readonly selectedProductIds = signal<string[]>([]);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  // An error of a command run from the bundle list (delete, publish, archive).
  protected readonly listError = signal<string | null>(null);

  protected readonly selectedProducts = computed(() =>
    (this.products.value() ?? []).filter((product) =>
      this.selectedProductIds().includes(product.productId),
    ),
  );

  protected readonly selectedTotal = computed(() =>
    this.selectedProducts().reduce((total, product) => total + product.price, 0),
  );

  protected openCreate(): void {
    this.form().reset({ ...EMPTY_FORM });
    this.selectedProductIds.set([]);
    this.editingId.set(null);
    this.error.set(null);
    this.showForm.set(true);
  }

  protected openEdit(bundle: BundleDto): void {
    this.form().reset({ name: bundle.name, price: bundle.price });
    this.selectedProductIds.set(bundle.products.map((product) => product.productId));
    this.editingId.set(bundle.id);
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
    if (values.price === null || !this.form().valid()) {
      return;
    }

    const dto = {
      name: values.name,
      price: values.price,
      productIds: this.selectedProductIds(),
    };
    const editingId = this.editingId();

    this.pending.set(true);
    this.error.set(null);
    try {
      if (editingId) {
        await this.bundling.changeBundle(editingId, dto);
      } else {
        await this.bundling.createBundle(dto);
      }
      this.closeForm();
      this.bundles.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The bundle was not saved. Check the details and try again.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async delete(bundle: BundleDto): Promise<void> {
    this.pending.set(true);
    this.listError.set(null);
    try {
      await this.bundling.deleteBundle(bundle.id);
      this.bundles.reload();
    } catch (failure) {
      this.listError.set(serverMessage(failure, 'The bundle was not deleted.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async publish(bundle: BundleDto): Promise<void> {
    this.pending.set(true);
    this.listError.set(null);
    try {
      await this.bundling.publishBundle(bundle.id);
      this.bundles.reload();
    } catch (failure) {
      this.listError.set(serverMessage(failure, 'The bundle was not published.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async archive(bundle: BundleDto): Promise<void> {
    this.pending.set(true);
    this.listError.set(null);
    try {
      await this.bundling.archiveBundle(bundle.id);
      this.bundles.reload();
    } catch (failure) {
      this.listError.set(serverMessage(failure, 'The bundle was not archived.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected productNames(bundle: BundleDto): string {
    return bundle.products.map((product) => product.name).join(', ');
  }
}
