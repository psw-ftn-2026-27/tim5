import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { UnreadNotifications } from '../../../../shared/notifications/unread-notifications';
import { serverMessage } from '../../../../shared/util/server-message';
import { NotificationDto } from '../../api/notifications-api-types';
import { NotificationList } from '../notification-list/notification-list';
import { NotificationInbox } from '../notification-inbox';

const PAGE_SIZE = 20;

@Component({
  selector: 'app-my-notifications',
  imports: [NotificationList, RouterLink],
  styleUrl: './my-notifications.scss',
  templateUrl: './my-notifications.html',
})
export class MyNotifications {
  private readonly notificationInbox = inject(NotificationInbox);
  private readonly unreadNotifications = inject(UnreadNotifications);
  private readonly router = inject(Router);

  protected readonly page = signal(1);

  // On the first page the list also reads the live arrivals, so it loads again whenever a
  // notification arrives. Later pages do not read them and stay as they are while being read.
  protected readonly notifications = httpResource<PageResult<NotificationDto>>(() => {
    if (this.page() === 1) {
      this.unreadNotifications.arrivals();
    }
    return `/api/notifications/mine?page=${this.page()}&pageSize=${PAGE_SIZE}`;
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // Marks the notification as read first; only when that succeeds does it follow the link.
  protected async open(notification: NotificationDto): Promise<void> {
    const succeeded = await this.run(
      () => this.notificationInbox.markAsRead(notification.id),
      'The notification could not be marked as read.',
    );
    if (succeeded && notification.link !== null) {
      await this.router.navigateByUrl(notification.link);
    }
  }

  protected async markAllAsRead(): Promise<void> {
    await this.run(
      () => this.notificationInbox.markAllAsRead(),
      'The notifications could not be marked as read.',
    );
  }

  protected async delete(notification: NotificationDto): Promise<void> {
    await this.run(
      () => this.notificationInbox.delete(notification.id),
      'The notification could not be deleted.',
    );
  }

  protected isLastPage(totalCount: number): boolean {
    return this.page() * PAGE_SIZE >= totalCount;
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }

  // Runs one command, then reloads the list and the unread count in the header.
  private async run(command: () => Promise<void>, fallback: string): Promise<boolean> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await command();
      this.notifications.reload();
      this.unreadNotifications.reload();
      return true;
    } catch (failure) {
      this.error.set(serverMessage(failure, fallback));
      return false;
    } finally {
      this.pending.set(false);
    }
  }
}
