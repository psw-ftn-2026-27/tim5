import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Login } from './auth/login/login';
import { Register } from './auth/register/register';
import { MapDemo } from './map-demo/map-demo';
import { JobsDemo } from './jobs-demo/jobs-demo';
import { MailDemo } from './mail-demo/mail-demo';
import { JobsOverview } from './jobs-overview/jobs-overview';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'platform/map-demo', component: MapDemo },
  { path: 'platform/jobs-demo', component: JobsDemo },
  { path: 'platform/mail-demo', component: MailDemo },
  { path: 'platform/jobs', component: JobsOverview },
  {
    path: 'exploration',
    loadChildren: () =>
      import('../modules/exploration/exploration.routes').then((m) => m.explorationRoutes),
  },
  {
    path: 'games',
    loadChildren: () => import('../modules/games/games.routes').then((m) => m.gamesRoutes),
  },
  {
    path: 'social',
    loadChildren: () => import('../modules/social/social.routes').then((m) => m.socialRoutes),
  },
  {
    path: 'payment',
    loadChildren: () => import('../modules/payment/payment.routes').then((m) => m.paymentRoutes),
  },
  {
    path: 'notifications',
    loadChildren: () =>
      import('../modules/notifications/notifications.routes').then((m) => m.notificationsRoutes),
  },
];
