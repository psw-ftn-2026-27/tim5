import { Routes } from '@angular/router';
import { ChallengeOverviewList } from './challenge-overview/challenge-overview-list/challenge-overview-list';
import { GamesHome } from './games-home/games-home';
import { EditGoal } from './goal-setting/edit-goal/edit-goal';
import { GoalList } from './goal-setting/goal-list/goal-list';
import { HuntLeaderboard } from './leaderboard-viewing/hunt-leaderboard/hunt-leaderboard';
import { ActiveLocationChallenge } from './location-challenge-activation/active-location-challenge/active-location-challenge';
import { CreateLocationChallenge } from './location-challenge-authoring/create-location-challenge/create-location-challenge';
import { LocationChallengeDetails } from './location-challenge-authoring/location-challenge-details/location-challenge-details';
import { LocationChallengeList } from './location-challenge-authoring/location-challenge-list/location-challenge-list';
import { NearbyLocationChallenges } from './location-challenge-browsing/nearby-location-challenges/nearby-location-challenges';
import { PlayerProgress } from './progress-viewing/player-progress/player-progress';
import { CreateQuiz } from './quiz-authoring/create-quiz/create-quiz';
import { EditQuiz } from './quiz-authoring/edit-quiz/edit-quiz';
import { QuizList } from './quiz-authoring/quiz-list/quiz-list';
import { OpenRace } from './race-registration/open-race/open-race';
import { OpenRaceList } from './race-registration/open-race-list/open-race-list';
import { CreateRace } from './race-scheduling/create-race/create-race';
import { EditRace } from './race-scheduling/edit-race/edit-race';
import { RaceList } from './race-scheduling/race-list/race-list';
import { CreateSocialChallenge } from './social-challenge-authoring/create-social-challenge/create-social-challenge';
import { SocialChallengeList } from './social-challenge-authoring/social-challenge-list/social-challenge-list';
import { CreateTreasureHunt } from './treasure-hunt-authoring/create-treasure-hunt/create-treasure-hunt';
import { HuntLocationChallengeDetails } from './treasure-hunt-authoring/hunt-location-challenge-details/hunt-location-challenge-details';
import { TreasureHuntDetails } from './treasure-hunt-authoring/treasure-hunt-details/treasure-hunt-details';
import { TreasureHuntList } from './treasure-hunt-authoring/treasure-hunt-list/treasure-hunt-list';
import { HuntDetails } from './treasure-hunt-browsing/hunt-details/hunt-details';
import { HuntList } from './treasure-hunt-browsing/hunt-list/hunt-list';
import { HuntAttempt } from './treasure-hunt-playing/hunt-attempt/hunt-attempt';
import { HuntTreasure } from './treasure-hunt-playing/hunt-treasure/hunt-treasure';

export const gamesRoutes: Routes = [
  { path: '', component: GamesHome },
  { path: 'overview', component: ChallengeOverviewList },
  { path: 'challenges', component: SocialChallengeList },
  { path: 'challenges/create', component: CreateSocialChallenge },
  { path: 'quizzes', component: QuizList },
  { path: 'quizzes/create', component: CreateQuiz },
  { path: 'quizzes/:id/edit', component: EditQuiz },
  { path: 'location-challenges', component: LocationChallengeList },
  { path: 'location-challenges/create', component: CreateLocationChallenge },
  { path: 'location-challenges/:id', component: LocationChallengeDetails },
  { path: 'treasure-hunts', component: TreasureHuntList },
  { path: 'treasure-hunts/create', component: CreateTreasureHunt },
  { path: 'treasure-hunts/:id', component: TreasureHuntDetails },
  {
    path: 'treasure-hunts/:id/location-challenges/:challengeId',
    component: HuntLocationChallengeDetails,
  },
  { path: 'hunts', component: HuntList },
  { path: 'hunts/:id', component: HuntDetails },
  { path: 'hunts/:id/attempt', component: HuntAttempt },
  { path: 'hunts/:id/treasure', component: HuntTreasure },
  { path: 'hunts/:id/leaderboard', component: HuntLeaderboard },
  { path: 'nearby', component: NearbyLocationChallenges },
  { path: 'active/:id', component: ActiveLocationChallenge },
  { path: 'progress', component: PlayerProgress },
  { path: 'goals', component: GoalList },
  { path: 'goals/:id/edit', component: EditGoal },
  { path: 'races', component: RaceList },
  { path: 'races/create', component: CreateRace },
  { path: 'races/:id/edit', component: EditRace },
  { path: 'open-races', component: OpenRaceList },
  { path: 'open-races/:id', component: OpenRace },
];
