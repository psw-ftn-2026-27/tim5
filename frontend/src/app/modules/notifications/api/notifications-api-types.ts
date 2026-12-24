export type NotificationType = 'Payment' | 'Club' | 'Announcement' | 'Challenge';

export interface NotificationDto {
  id: string;
  type: NotificationType;
  title: string;
  text: string;
  link: string | null;
  createdAt: string;
  isRead: boolean;
}

export interface NotificationTypePreferenceDto {
  type: NotificationType;
  isEnabled: boolean;
}

export interface NotificationPreferencesInputDto {
  disabledTypes: NotificationType[];
}

export interface NotificationDemoInputDto {
  recipientId: string;
  text: string;
}
