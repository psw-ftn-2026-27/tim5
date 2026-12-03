import { httpResource } from '@angular/common/http';
import { Injectable, computed, inject } from '@angular/core';
import { Auth } from '../../core/auth/auth';

// Holds the signed-in user's unread notification count for the header. It outlives every
// page, so it is a root service. See README.md next to this file.
@Injectable({ providedIn: 'root' })
export class UnreadNotifications {
  private readonly auth = inject(Auth);

  // The URL depends on the user: the count loads on login and empties on logout.
  private readonly unread = httpResource<number>(() =>
    this.auth.isLoggedIn() ? '/api/notifications/mine/unread-count' : undefined,
  );

  readonly count = computed(() => (this.unread.hasValue() ? this.unread.value() : 0));

  reload(): void {
    this.unread.reload();
  }
}
