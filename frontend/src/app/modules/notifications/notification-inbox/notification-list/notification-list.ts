import { Component, input, output } from '@angular/core';
import { NotificationDto } from '../../api/notifications-api-types';

@Component({
  selector: 'app-notification-list',
  styleUrl: './notification-list.scss',
  templateUrl: './notification-list.html',
})
export class NotificationList {
  readonly notifications = input.required<NotificationDto[]>();
  readonly pending = input(false);

  readonly openNotification = output<NotificationDto>();
  readonly deleteNotification = output<NotificationDto>();

  protected localTime(time: string): string {
    return new Date(time).toLocaleString();
  }
}
