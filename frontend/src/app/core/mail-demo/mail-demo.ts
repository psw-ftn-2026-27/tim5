import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { serverMessage } from '../../shared/util/server-message';
import { DemoUserDto } from './mail-demo-api-types';
import { MailDemoService } from './mail-demo-service';

// A copy of the demo template the server sends (DemoMailTemplate.cs), shown as static text.
const TEMPLATE_SUBJECT = 'Okupljanje ekipe {teamName}';
const TEMPLATE_BODY =
  'Zdravo,\n\n' +
  'ekipa {teamName} se okuplja. Vreme okupljanja: {meetingTime}.\n\n' +
  'Vidimo se!\n' +
  'Explorer';

@Component({
  imports: [FormField],
  selector: 'app-mail-demo',
  styleUrl: './mail-demo.scss',
  templateUrl: './mail-demo.html',
})
export class MailDemo {
  private readonly mailDemoService = inject(MailDemoService);

  protected readonly templateSubject = TEMPLATE_SUBJECT;
  protected readonly templateBody = TEMPLATE_BODY;

  protected readonly users = httpResource<DemoUserDto[]>(() => '/api/platform/mail-demo/users');

  // The fields are not required here: the server checks that the template has all its data,
  // so sending without a value shows the server's rejection.
  protected readonly mailForm = form(signal({ teamName: '', meetingTime: '' }));

  // The users picked as recipients. The list of users comes from the server, so the checkboxes
  // update this signal from their change events instead of being fields of the form.
  protected readonly selectedIds = signal<string[]>([]);

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly sentCount = signal<number | null>(null);

  protected isSelected(userId: string): boolean {
    return this.selectedIds().includes(userId);
  }

  protected toggle(userId: string): void {
    this.selectedIds.update((ids) =>
      ids.includes(userId) ? ids.filter((id) => id !== userId) : [...ids, userId],
    );
  }

  protected async send(event: Event): Promise<void> {
    event.preventDefault();
    const recipientIds = this.selectedIds();
    this.pending.set(true);
    this.error.set(null);
    this.sentCount.set(null);
    try {
      await this.mailDemoService.send({
        recipientIds,
        data: {
          teamName: this.mailForm.teamName().value(),
          meetingTime: this.mailForm.meetingTime().value(),
        },
      });
      this.sentCount.set(recipientIds.length);
      this.mailForm().reset({ teamName: '', meetingTime: '' });
      this.selectedIds.set([]);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Slanje mejla nije uspelo.'));
    } finally {
      this.pending.set(false);
    }
  }
}
