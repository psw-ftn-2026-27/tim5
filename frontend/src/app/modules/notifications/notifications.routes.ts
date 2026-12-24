import { Routes } from '@angular/router';
import { MyNotifications } from './notification-inbox/my-notifications/my-notifications';
import { SendDemoNotification } from './notification-demo/send-demo-notification/send-demo-notification';
import { NotificationSettings } from './notification-preferences/notification-settings/notification-settings';

export const notificationsRoutes: Routes = [
  { path: '', component: MyNotifications },
  { path: 'settings', component: NotificationSettings },
  { path: 'demo', component: SendDemoNotification },
];
