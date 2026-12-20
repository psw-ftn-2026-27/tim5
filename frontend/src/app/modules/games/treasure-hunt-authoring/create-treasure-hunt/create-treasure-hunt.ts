import { Component, inject, signal } from '@angular/core';
import { FormField, form, min, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { TreasureHuntAuthoring } from '../treasure-hunt-authoring';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-create-treasure-hunt',
  styleUrl: './create-treasure-hunt.scss',
  templateUrl: './create-treasure-hunt.html',
})
export class CreateTreasureHunt {
  private readonly huntAuthoring = inject(TreasureHuntAuthoring);
  private readonly router = inject(Router);

  protected readonly form = form(
    signal({
      name: '',
      description: '',
      xp: null as number | null,
    }),
    (path) => {
      required(path.name, { message: 'Name is required.' });
      required(path.description, { message: 'Description is required.' });
      required(path.xp, { message: 'XP is required.' });
      min(path.xp, 1, { message: 'XP must be greater than 0.' });
    },
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const xp = this.form.xp().value();
    if (xp === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      const hunt = await this.huntAuthoring.create({
        name: this.form.name().value(),
        description: this.form.description().value(),
        xp,
      });
      await this.router.navigate(['/games/treasure-hunts', hunt.id]);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not create the treasure hunt.'));
    } finally {
      this.pending.set(false);
    }
  }
}
