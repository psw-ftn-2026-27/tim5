import { Component, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import { NotificationDemo } from '../notification-demo';

@Component({
  imports: [FormField],
  selector: 'app-send-demo-notification',
  styleUrl: './send-demo-notification.scss',
  templateUrl: './send-demo-notification.html',
})
export class SendDemoNotification {
  private readonly auth = inject(Auth);
  private readonly notificationDemo = inject(NotificationDemo);

  // The text is not required here: the server checks it, so sending an empty text shows
  // the server's rejection.
  protected readonly demoForm = form(signal({ text: '' }));

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly sent = signal(false);

  protected async send(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.error.set(null);
    this.sent.set(false);
    try {
      // The administrator sends the notification to themselves, so it arrives live in their
      // own inbox as long as they have not disabled Announcement notifications.
      await this.notificationDemo.send({
        recipientId: this.auth.user()?.id ?? '',
        text: this.demoForm.text().value(),
      });
      this.sent.set(true);
      this.demoForm().reset({ text: '' });
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The notification could not be sent.'));
    } finally {
      this.pending.set(false);
    }
  }
}
