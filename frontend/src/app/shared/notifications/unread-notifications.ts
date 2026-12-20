import { httpResource } from '@angular/common/http';
import { Injectable, computed, effect, inject, signal } from '@angular/core';
import { HubConnectionBuilder } from '@microsoft/signalr';
import { Auth } from '../../core/auth/auth';

// Holds the signed-in user's unread notification count for the header, and the live
// connection that says when a new notification arrived. It outlives every page, so it is a
// root service. See README.md next to this file.
@Injectable({ providedIn: 'root' })
export class UnreadNotifications {
  private readonly auth = inject(Auth);

  // The URL depends on the user: the count loads on login and empties on logout.
  private readonly unread = httpResource<number>(() =>
    this.auth.isLoggedIn() ? '/api/notifications/mine/unread-count' : undefined,
  );

  private readonly received = signal(0);

  readonly count = computed(() => (this.unread.hasValue() ? this.unread.value() : 0));

  // Changes every time a notification arrives live or the connection reconnects.
  readonly arrivals = computed(() => this.received());

  constructor() {
    // effect(): the signed-in user drives a WebSocket connection, which is outside the component tree.
    effect((onCleanup) => {
      const token = this.auth.accessToken();
      if (!this.auth.isLoggedIn() || token === null) {
        return;
      }

      const connection = new HubConnectionBuilder()
        .withUrl('/hubs/notifications', { accessTokenFactory: () => token })
        .withAutomaticReconnect()
        .build();
      connection.on('NotificationReceived', () => this.refresh());
      connection.onreconnected(() => this.refresh());

      // A refused or failed connection only means nothing arrives live; the app works as before.
      connection.start().catch(() => undefined);

      // On logout or a new token the old connection closes.
      onCleanup(() => connection.stop());
    });
  }

  reload(): void {
    this.unread.reload();
  }

  private refresh(): void {
    this.unread.reload();
    this.received.update((received) => received + 1);
  }
}
