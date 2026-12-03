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
