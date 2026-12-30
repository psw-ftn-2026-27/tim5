import { PageResult } from '../../../shared/api/page-result';

export type TourDifficulty = 'Easy' | 'Moderate' | 'Hard';

export type TourStatus = 'Draft' | 'Published' | 'Archived';

export type TransportMode = 'Walking' | 'Bicycle' | 'Car';

export interface TransportTimeDto {
  transport: TransportMode;
  minutes: number;
}

export interface GroupSizeDto {
  min: number;
  max: number;
}

export interface PriceDto {
  isFree: boolean;
  amount: number;
}

export interface TourDto {
  id: string;
  authorId: string;
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  status: TourStatus;
  publishedAt: string | null;
  archivedAt: string | null;
  recommendedGroupSize: GroupSizeDto | null;
  transportTimes: TransportTimeDto[];
}

// executionCount, completionPercentage and averageRating are null for a draft tour; completionPercentage is also null
// for a tour without executions, and averageRating for a tour without ratings.
export interface TourWithIndicatorsDto {
  id: string;
  authorId: string;
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  status: TourStatus;
  publishedAt: string | null;
  archivedAt: string | null;
  recommendedGroupSize: GroupSizeDto | null;
  transportTimes: TransportTimeDto[];
  executionCount: number | null;
  completionPercentage: number | null;
  averageRating: number | null;
}

export interface CreateTourDto {
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  recommendedGroupSize: GroupSizeDto;
}

// The zone is a square of the demand grid, and the period is the one it was highlighted in.
export interface CreateTourFromZoneDto {
  row: number;
  column: number;
  from: string;
  to: string;
  tour: CreateTourDto;
}

export interface LocationDto {
  latitude: number;
  longitude: number;
}

export interface KeyPointDto {
  id: string;
  name: string;
  description: string;
  imageId: string;
  imageUrl: string;
  secret: string | null;
  isPublic: boolean;
  order: number;
  location: LocationDto;
}

export interface TourWithKeyPointsDto {
  id: string;
  name: string;
  status: TourStatus;
  lengthInKm: number | null;
  keyPoints: KeyPointDto[];
}

export interface AddKeyPointDto {
  name: string;
  description: string;
  imageId: string;
  secret: string | null;
  isPublic: boolean;
  location: LocationDto;
}

export interface ChangeKeyPointDto {
  name: string;
  description: string;
  imageId: string;
  secret: string | null;
  isPublic: boolean;
  location: LocationDto;
}

export interface TourLengthDto {
  lengthInKm: number;
}

export interface UploadedImageDto {
  id: string;
  url: string;
}

export type TourSortOrder =
  | 'Newest'
  | 'DifficultyAscending'
  | 'DifficultyDescending'
  | 'PriceAscending'
  | 'PriceDescending';

// The location is chosen when both coordinates are given; without them the radius has no effect.
export interface TourSearchCriteriaDto {
  name: string | null;
  difficulties: TourDifficulty[] | null;
  tags: string[] | null;
  transports: TransportMode[] | null;
  minPrice: number | null;
  maxPrice: number | null;
  sort: TourSortOrder;
  latitude: number | null;
  longitude: number | null;
  radiusInKm: number | null;
}

// Price comes from the Payment module: null means the tour is not for sale, 0 means it is free.
// StartLocation is the location of the tour's first key point, where its map pin goes.
export interface PublishedTourDto {
  id: string;
  authorId: string;
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  status: TourStatus;
  publishedAt: string | null;
  archivedAt: string | null;
  recommendedGroupSize: GroupSizeDto | null;
  transportTimes: TransportTimeDto[];
  price: number | null;
  startLocation: LocationDto | null;
}

export interface TouristPositionDto {
  latitude: number;
  longitude: number;
  markedAt: string;
}
export interface PublicKeyPointDto {
  id: string;
  name: string;
  description: string;
  imageUrl: string;
  location: LocationDto;
}

// A key point the buyer completed in any of their executions, the only kind whose secret the preview shows.
export interface CompletedKeyPointSecretDto {
  keyPointId: string;
  name: string;
  secret: string | null;
}

export interface TourPreviewDto {
  id: string;
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  lengthInKm: number | null;
  transportTimes: TransportTimeDto[];
  publicKeyPoints: PublicKeyPointDto[];
  isPurchased: boolean;
  hasActiveExecution: boolean;
  completedKeyPoints: CompletedKeyPointSecretDto[];
  hasCompletedTour: boolean;
}

export interface NextKeyPointDto {
  name: string;
  location: LocationDto;
}

export interface CompletedKeyPointDto {
  keyPointId: string;
  name: string;
  reachedAt: string;
  secret: string | null;
}

export interface ActiveTourExecutionDto {
  tourId: string;
  tourName: string;
  currentPosition: LocationDto;
  nextKeyPoint: NextKeyPointDto;
  completedKeyPoints: CompletedKeyPointDto[];
}

// The server answers with an empty body when the explorer cannot continue an execution of the tour now.
export interface ResumeOfferDto {
  completedKeyPointCount: number;
  keyPointCount: number;
  resumableUntil: string;
}

// The place before the first key point has no key point, so its key point fields are null.
export interface PlaceStatisticsDto {
  keyPointId: string | null;
  name: string | null;
  order: number | null;
  location: LocationDto | null;
  reached: number;
  reachedPercentage: number;
  averageMinutesFromPrevious: number | null;
  abandonments: number;
  isHighlighted: boolean;
}

export interface TourReviewDto {
  id: string;
  rating: number;
  comment: string;
  images: UploadedImageDto[];
  createdAt: string;
  completionPercentage: number;
  lastModifiedAt: string | null;
}

// Review is null when the explorer has not reviewed the tour yet; refusalReason is null
// when the explorer may write or edit a review.
export interface MyTourReviewDto {
  review: TourReviewDto | null;
  refusalReason: string | null;
}

export interface WriteReviewDto {
  rating: number;
  comment: string;
  imageIds: string[] | null;
}

export interface EditReviewDto {
  rating: number;
  comment: string;
  imageIds: string[] | null;
}

export type TourReviewSortOrder = 'Newest' | 'Oldest' | 'HighestRating' | 'LowestRating';

export interface RatingCountDto {
  rating: number;
  count: number;
}

// Covers every review of the tour, whatever page and order are shown. A tour without reviews has no average.
export interface TourReviewStatisticsDto {
  averageRating: number | null;
  totalCount: number;
  ratingCounts: RatingCountDto[];
}

// A review as any tourist sees it on the tour's page; the username comes from the Identity module.
export interface PublicTourReviewDto {
  id: string;
  touristId: string;
  touristUsername: string | null;
  rating: number;
  comment: string;
  images: UploadedImageDto[];
  createdAt: string;
  lastModifiedAt: string | null;
  completionPercentage: number;
}

export interface TourReviewsDto {
  statistics: TourReviewStatisticsDto;
  reviews: PageResult<PublicTourReviewDto>;
}

export interface TourExecutionStatisticsDto {
  tourId: string;
  tourName: string;
  started: number;
  completed: number;
  abandoned: number;
  inProgress: number;
  averageDurationInMinutes: number | null;
  places: PlaceStatisticsDto[];
}

// One row per month in which the tour received at least one rating, oldest first.
export interface MonthlyRatingDto {
  year: number;
  month: number;
  averageRating: number;
}

export type TourExecutionStatus = 'Active' | 'Completed' | 'Abandoned';

export interface ExecutionHistoryItemDto {
  id: string;
  tourId: string;
  tourName: string;
  status: TourExecutionStatus;
  startedAt: string;
  durationInMinutes: number;
  completionPercentage: number;
  canBeContinued: boolean;
}

// Covers all of the explorer's executions, whatever page of the history is shown. Without a
// completed execution there is no average duration and no favourite tag.
export interface ExplorationStatisticsDto {
  completed: number;
  abandoned: number;
  completionPercentage: number;
  distanceCoveredInKilometers: number;
  averageDurationInMinutes: number | null;
  favouriteTags: string[];
}

export interface ReachedKeyPointDto {
  keyPointId: string;
  name: string;
  location: LocationDto;
  reachedAt: string;
}

export interface MissedKeyPointDto {
  keyPointId: string;
  name: string;
  location: LocationDto;
}

// The planned path and the missed key points are empty whenever the rules do not allow showing them.
// The actual path is split into parts, a new one after every pause.
export interface ExecutionDetailsDto {
  id: string;
  tourId: string;
  tourName: string;
  status: TourExecutionStatus;
  startedAt: string;
  durationInMinutes: number;
  completionPercentage: number;
  canBeContinued: boolean;
  actualPath: LocationDto[][];
  distanceCoveredInMeters: number | null;
  reachedKeyPoints: ReachedKeyPointDto[];
  plannedPath: LocationDto[];
  missedKeyPoints: MissedKeyPointDto[];
}

// Either end may be left open.
export interface PriceRangeDto {
  min: number | null;
  max: number | null;
}

export interface GeoBoundsDto {
  minLatitude: number;
  maxLatitude: number;
  minLongitude: number;
  maxLongitude: number;
}

export type ZoneStatus = 'Highlighted' | 'Covered';

// Without searches in the zone there is no average; only a covered zone has the last three values.
export interface DemandZoneDto {
  status: ZoneStatus;
  row: number;
  column: number;
  bounds: GeoBoundsDto;
  searchCount: number;
  averageResultCount: number | null;
  publishedAt: string | null;
  searchCountBefore: number | null;
  searchCountAfter: number | null;
}

// Without searches in the area there is no average.
export interface DemandDto {
  searchCount: number;
  averageResultCount: number | null;
  topDifficulties: TourDifficulty[];
  topTags: string[];
  topPriceRanges: PriceRangeDto[];
  zones: DemandZoneDto[];
}

export interface WeeklyDemandDto {
  from: string;
  to: string;
  searchCount: number;
}

export interface ZoneCoverageDto {
  tourName: string;
  publishedAt: string;
  searchCountBefore: number;
  searchCountAfter: number;
}

// Without a tour that covers the zone there is no coverage.
export interface ZoneDemandDto {
  bounds: GeoBoundsDto;
  searchCount: number;
  topTags: string[];
  topDifficulties: TourDifficulty[];
  weeks: WeeklyDemandDto[];
  coverage: ZoneCoverageDto | null;
}
