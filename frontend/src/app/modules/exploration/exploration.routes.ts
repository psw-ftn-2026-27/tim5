import { Routes } from '@angular/router';
import { SearchDemand } from './demand-analytics/search-demand/search-demand';
import { ExecutionDetails } from './execution-history/execution-details/execution-details';
import { ExecutionList } from './execution-history/execution-list/execution-list';
import { CreateTour } from './tour-authoring/create-tour/create-tour';
import { MyTours } from './tour-authoring/my-tours/my-tours';
import { Simulator } from './position-simulator/simulator/simulator';
import { TourKeyPoints } from './tour-authoring/tour-key-points/tour-key-points';
import { TourList } from './tour-browsing/tour-list/tour-list';
import { TourPreview } from './tour-browsing/tour-preview/tour-preview';
import { ActiveTour } from './tour-execution/active-tour/active-tour';
import { ExecutionStatistics } from './tour-statistics/execution-statistics/execution-statistics';

export const explorationRoutes: Routes = [
  { path: '', component: TourList },
  { path: 'mine', component: MyTours },
  // Before mine/:id, which would otherwise take "demand" for a tour id.
  { path: 'mine/demand', component: SearchDemand },
  { path: 'mine/:id', component: TourKeyPoints },
  { path: 'mine/:id/statistics', component: ExecutionStatistics },
  { path: 'create', component: CreateTour },
  { path: 'create/:row/:column/:from/:to', component: CreateTour },
  { path: 'simulator', component: Simulator },
  { path: 'execution', component: ActiveTour },
  { path: 'history', component: ExecutionList },
  { path: 'history/:id', component: ExecutionDetails },
  { path: ':id', component: TourPreview },
];
