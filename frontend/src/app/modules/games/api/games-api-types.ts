import { PageResult } from '../../../shared/api/page-result';

export type ChallengeStatus = 'Draft' | 'Published' | 'Retired' | 'Archived';

export interface TimeWindowDto {
  start: string;
  end: string;
}

export interface SocialChallengeDto {
  id: string;
  name: string;
  exitMessage: string;
  requiredPeople: number;
  rangeInMeters: number;
  xp: number;
  window: TimeWindowDto;
  status: ChallengeStatus;
}

export interface SocialChallengeInputDto {
  name: string;
  exitMessage: string;
  requiredPeople: number;
  rangeInMeters: number;
  xp: number;
  window: TimeWindowDto;
}

export interface LocationDto {
  latitude: number;
  longitude: number;
}

export interface AnswerDto {
  text: string;
  isCorrect: boolean;
}

export interface QuestionDto {
  text: string;
  answers: AnswerDto[];
}

export interface QuizSummaryDto {
  id: string;
  name: string;
  xp: number;
  questionCount: number;
  status: ChallengeStatus;
}

export interface QuizDto {
  id: string;
  name: string;
  instructions: string;
  xp: number;
  location: LocationDto;
  questions: QuestionDto[];
  status: ChallengeStatus;
}

export interface QuizInputDto {
  name: string;
  instructions: string;
  xp: number;
  location: LocationDto;
  questions: QuestionDto[];
}

export interface HiddenPointDto {
  id: string;
  imageId: string;
  imageUrl: string;
  location: LocationDto;
}

export interface LocationChallengeSummaryDto {
  id: string;
  name: string;
  xp: number;
  hiddenPointCount: number;
  status: ChallengeStatus;
}

export interface LocationChallengeDto {
  id: string;
  name: string;
  xp: number;
  status: ChallengeStatus;
  startLocation: LocationDto;
  hiddenPoints: HiddenPointDto[];
}

export interface LocationChallengeInputDto {
  name: string;
  xp: number;
  startLocation: LocationDto;
}

export interface HiddenPointInputDto {
  imageId: string;
  location: LocationDto;
}

export interface UploadedImageDto {
  id: string;
  url: string;
}

export type ChallengeKind = 'Quiz' | 'SocialChallenge' | 'LocationChallenge';

export interface ChallengeOverviewItemDto {
  id: string;
  name: string;
  kind: ChallengeKind;
  xp: number;
  status: ChallengeStatus;
}

export interface ChallengeOverviewFilterDto {
  status: ChallengeStatus | null;
}

export interface NearbyLocationChallengeDto {
  id: string;
  name: string;
  xp: number;
  hiddenPointCount: number;
  startLocation: LocationDto;
  distanceInMeters: number;
  isActivated: boolean;
}

export interface NearbyLocationChallengesDto {
  position: LocationDto | null;
  challenges: NearbyLocationChallengeDto[];
}

export interface HiddenPointPhotoDto {
  photoUrl: string;
  isDiscovered: boolean;
  location: LocationDto | null;
}

export interface CompletionDto {
  completedAt: string;
  xp: number;
}

export interface ActiveLocationChallengeDto {
  challengeId: string;
  name: string;
  center: LocationDto;
  radiusInMeters: number;
  photos: HiddenPointPhotoDto[];
  discoveredPointCount: number;
  completion: CompletionDto | null;
}

export interface NextTitleDto {
  title: string;
  missingXp: number;
}

export interface AchievedTitleDto {
  title: string;
  achievedAt: string;
}

export interface PlayerProgressDto {
  totalXp: number;
  currentTitle: string;
  nextTitle: NextTitleDto | null;
  titleHistory: AchievedTitleDto[];
}

export interface XpGainDto {
  source: string;
  sourceId: string;
  xp: number;
  earnedAt: string;
}

export interface BadgeDto {
  name: string | null;
  image: string | null;
  place: number;
  huntId: string;
  huntName: string;
  awardedAt: string;
}

export interface TreasureHuntSummaryDto {
  id: string;
  name: string;
  xp: number;
  challengeCount: number;
  status: ChallengeStatus;
}

export interface HuntQuizDto {
  id: string;
  name: string;
  instructions: string;
  location: LocationDto;
  questions: QuestionDto[];
}

export interface HuntLocationChallengeSummaryDto {
  id: string;
  name: string;
  orderNumber: number;
  startLocation: LocationDto;
}

export interface TreasureHuntDto {
  id: string;
  name: string;
  description: string;
  xp: number;
  status: ChallengeStatus;
  quiz: HuntQuizDto | null;
  locationChallenges: HuntLocationChallengeSummaryDto[];
}

export interface TreasureHuntInputDto {
  name: string;
  description: string;
  xp: number;
}

export interface HuntHiddenPointDto {
  id: string;
  imageId: string;
  imageUrl: string;
  location: LocationDto;
}

export interface HuntLocationChallengeDto {
  id: string;
  name: string;
  orderNumber: number;
  startLocation: LocationDto;
  hiddenPoints: HuntHiddenPointDto[];
  huntStatus: ChallengeStatus;
}

export interface HuntQuizInputDto {
  name: string;
  instructions: string;
  location: LocationDto;
  questions: QuestionDto[];
}

export interface HuntLocationChallengeInputDto {
  name: string;
  startLocation: LocationDto;
}

export interface HuntLocationChallengeMoveDto {
  orderNumber: number;
}

export interface HuntHiddenPointInputDto {
  imageId: string;
  location: LocationDto;
}

export interface PriceDto {
  isFree: boolean;
  amount: number;
}

export type GoalType = 'CollectXp' | 'SolveLocationChallenges';

export type GoalStatus = 'Active' | 'Fulfilled' | 'Expired';

export interface GoalInputDto {
  type: GoalType;
  targetValue: number;
  deadline: string;
}

export interface GoalChangeDto {
  targetValue: number;
  deadline: string;
}

export interface GoalDto {
  id: string;
  type: GoalType;
  targetValue: number;
  progress: number;
  deadline: string;
  setAt: string;
  status: GoalStatus;
  fulfilledAt: string | null;
  expiredAt: string | null;
}

export interface GoalTypeStatisticsDto {
  type: GoalType;
  fulfilledPercentage: number | null;
}

export interface GoalStatisticsDto {
  byType: GoalTypeStatisticsDto[];
  averageFulfillmentHours: number | null;
}

export type AttemptStatus = 'Started' | 'Interrupted' | 'Completed';

export interface TreasureHuntCardDto {
  id: string;
  name: string;
  description: string;
  xp: number;
  price: number | null;
  lastAttemptStatus: AttemptStatus | null;
}

export interface TreasureHuntDetailsDto {
  id: string;
  name: string;
  description: string;
  xp: number;
  price: number | null;
  canPlay: boolean;
  startPoint: LocationDto | null;
  lastAttemptStatus: AttemptStatus | null;
}

export interface HuntQuizQuestionDto {
  text: string;
  answers: string[];
}

export interface ActiveHuntQuizDto {
  name: string;
  instructions: string;
  location: LocationDto;
  questions: HuntQuizQuestionDto[];
}

export interface HuntHiddenPointPhotoDto {
  photoUrl: string;
  isDiscovered: boolean;
}

export interface ActiveHuntLocationChallengeDto {
  name: string;
  orderNumber: number;
  challengeCount: number;
  center: LocationDto;
  radiusInMeters: number;
  photos: HuntHiddenPointPhotoDto[];
}

export interface HuntAttemptDto {
  huntId: string;
  huntName: string;
  startedAt: string;
  quiz: ActiveHuntQuizDto | null;
  locationChallenge: ActiveHuntLocationChallengeDto | null;
}

export interface QuizSubmissionDto {
  selectedAnswers: number[];
}

export interface QuizResultDto {
  correctCount: number;
  questionCount: number;
  isSolved: boolean;
}

export interface HuntLocationCheckResultDto {
  isHuntCompleted: boolean;
}

export interface TreasureDto {
  huntName: string;
  durationInMinutes: number;
  xp: number;
  titles: string[];
}

export interface LeaderboardEntryDto {
  userId: string;
  username: string | null;
  durationInMinutes: number;
  completedAt: string;
}

export interface LeaderboardDto {
  huntName: string;
  entries: PageResult<LeaderboardEntryDto>;
}

export type RaceStatus = 'Scheduled' | 'Running' | 'Finished' | 'Cancelled';

export interface RaceInputDto {
  huntId: string;
  name: string;
  startsAt: string;
  durationInMinutes: number;
  maxTeams: number;
}

export interface RaceChangeDto {
  name: string;
  startsAt: string;
  durationInMinutes: number;
  maxTeams: number;
}

export interface RaceDto {
  id: string;
  huntId: string;
  name: string;
  startsAt: string;
  durationInMinutes: number;
  maxTeams: number;
  status: RaceStatus;
}

export interface RaceSummaryDto {
  id: string;
  huntId: string;
  huntName: string;
  name: string;
  startsAt: string;
  durationInMinutes: number;
  maxTeams: number;
  status: RaceStatus;
}

export interface SchedulableHuntDto {
  id: string;
  name: string;
}

export type RaceSortOrder = 'Distance' | 'StartTime';

export interface RaceSearchDto {
  startsFrom: string;
  startsTo: string;
  maxDistanceInMeters: number;
  sortBy: RaceSortOrder;
}

export interface OpenRaceSummaryDto {
  id: string;
  huntName: string;
  name: string;
  startsAt: string;
  durationInMinutes: number;
  maxTeams: number;
  distanceInMeters: number;
}

export interface MyRaceDto {
  id: string;
  huntName: string;
  name: string;
  startsAt: string;
  status: RaceStatus;
}

export interface OpenRacesDto {
  position: LocationDto | null;
  races: OpenRaceSummaryDto[];
}

export interface TeamMemberDto {
  userId: string;
  username: string | null;
  joinedAt: string;
}

export interface RaceTeamDto {
  id: string;
  name: string;
  code: string | null;
  captainId: string;
  isExcluded: boolean;
  members: TeamMemberDto[];
}

export interface OpenRaceDto {
  id: string;
  huntName: string;
  name: string;
  startsAt: string;
  durationInMinutes: number;
  maxTeams: number;
  status: RaceStatus;
  teams: RaceTeamDto[];
}

export interface TeamInputDto {
  name: string;
}

export interface TeamCodeDto {
  code: string;
}

export interface JoinedRaceDto {
  raceId: string;
}

export interface TeamProgressDto {
  teamId: string;
  teamName: string;
  solvedStepCount: number;
  hasArrived: boolean;
  isOwnTeam: boolean;
}

export interface RacePlayDto {
  raceId: string;
  raceName: string;
  huntName: string;
  status: RaceStatus;
  startsAt: string;
  durationInMinutes: number;
  stepCount: number;
  teams: TeamProgressDto[];
  quiz: ActiveHuntQuizDto | null;
  locationChallenge: ActiveHuntLocationChallengeDto | null;
  arrivedAt: string | null;
  place: number | null;
}

export interface MemberStepsDto {
  userId: string;
  username: string | null;
  solvedStepCount: number;
}

export interface TeamResultDto {
  teamId: string;
  teamName: string;
  place: number;
  arrivedAt: string | null;
  solvedStepCount: number;
  averageStepMinutes: number | null;
  gapToWinnerMinutes: number | null;
  members: MemberStepsDto[];
}

export interface FastestStepDto {
  teamId: string;
  teamName: string;
  userId: string;
  username: string | null;
  stepNumber: number;
  durationInMinutes: number;
}

export interface RaceResultsDto {
  raceId: string;
  raceName: string;
  huntName: string;
  teams: TeamResultDto[];
  fastestStep: FastestStepDto | null;
}

export type DeadlineKind = 'Goal' | 'HuntAttempt';

export interface DeadlineDto {
  kind: DeadlineKind;
  deadlineId: string;
  huntId: string | null;
  name: string;
  deadline: string;
  progressPercentage: number | null;
  solvedChallengeCount: number | null;
  challengeCount: number | null;
  isAtRisk: boolean;
  reminderHoursBefore: number | null;
  offeredReminderHours: number[];
}

export interface ReminderInputDto {
  kind: DeadlineKind;
  deadlineId: string;
  hoursBefore: number;
}

export interface DeadlineReferenceDto {
  kind: DeadlineKind;
  deadlineId: string;
}
