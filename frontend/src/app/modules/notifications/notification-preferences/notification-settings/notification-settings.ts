import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { NotificationTypePreferenceDto } from '../../api/notifications-api-types';
import { NotificationPreferences } from '../notification-preferences';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-notification-settings',
  styleUrl: './notification-settings.scss',
  templateUrl: './notification-settings.html',
})
export class NotificationSettings {
  private readonly notificationPreferences = inject(NotificationPreferences);

  // The server returns every notification type, so the client never lists the types itself.
  protected readonly preferences = httpResource<NotificationTypePreferenceDto[]>(
    () => '/api/notifications/preferences/mine',
  );

  protected readonly editing = signal(false);

  private readonly model = signal({
    preferences: [] as NotificationTypePreferenceDto[],
  });

  protected readonly form = form(this.model);

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly saved = signal(false);

  protected startEdit(preferences: NotificationTypePreferenceDto[]): void {
    this.error.set(null);
    this.saved.set(false);
    this.form().reset({
      preferences: preferences.map((preference) => ({ ...preference })),
    });
    this.editing.set(true);
  }

  protected cancelEdit(): void {
    this.error.set(null);
    this.editing.set(false);
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.notificationPreferences.save({
        disabledTypes: this.form
          .preferences()
          .value()
          .filter((preference) => !preference.isEnabled)
          .map((preference) => preference.type),
      });
      this.saved.set(true);
      this.editing.set(false);
      this.preferences.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The settings could not be saved.'));
    } finally {
      this.pending.set(false);
    }
  }
}
