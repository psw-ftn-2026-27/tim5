import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MapCircle, MapPin, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { QuizResultDto, RacePlayDto } from '../../api/games-api-types';
import { RacePlaying } from '../race-playing';
import { TeamProgressBars } from '../team-progress-bars/team-progress-bars';

const REFRESH_INTERVAL_MS = 5_000;

@Component({
  imports: [MapView, RouterLink, TeamProgressBars],
  selector: 'app-race-play',
  styleUrl: './race-play.scss',
  templateUrl: './race-play.html',
})
export class RacePlay {
  private readonly racePlaying = inject(RacePlaying);

  readonly id = input.required<string>();

  protected readonly play = httpResource<RacePlayDto>(
    () => `/api/games/open-races/${this.id()}/play`,
  );

  // The map refits whenever it gets a new pins array or circle. Both are built from plain
  // values, so the reload every few seconds makes a new one only when the active step changes.
  private readonly quizName = computed(() =>
    this.play.hasValue() ? (this.play.value().quiz?.name ?? null) : null,
  );
  private readonly quizLatitude = computed(() =>
    this.play.hasValue() ? (this.play.value().quiz?.location.latitude ?? null) : null,
  );
  private readonly quizLongitude = computed(() =>
    this.play.hasValue() ? (this.play.value().quiz?.location.longitude ?? null) : null,
  );
  private readonly areaLatitude = computed(() =>
    this.play.hasValue() ? (this.play.value().locationChallenge?.center.latitude ?? null) : null,
  );
  private readonly areaLongitude = computed(() =>
    this.play.hasValue() ? (this.play.value().locationChallenge?.center.longitude ?? null) : null,
  );
  private readonly areaRadius = computed(() =>
    this.play.hasValue() ? (this.play.value().locationChallenge?.radiusInMeters ?? null) : null,
  );

  // While the quiz is the team's active step, its location is where it is solved.
  protected readonly pins = computed<MapPin[]>(() => {
    const name = this.quizName();
    const latitude = this.quizLatitude();
    const longitude = this.quizLongitude();
    if (name === null || latitude === null || longitude === null) {
      return [];
    }
    return [{ latitude, longitude, label: name }];
  });

  // While a location challenge is active, its hidden points lie somewhere inside this circle.
  protected readonly circle = computed<MapCircle | null>(() => {
    const latitude = this.areaLatitude();
    const longitude = this.areaLongitude();
    const radiusInMeters = this.areaRadius();
    if (latitude === null || longitude === null || radiusInMeters === null) {
      return null;
    }
    return { latitude, longitude, radiusInMeters };
  });

  // The position of the picked answer for each question, in question order. The questions come
  // from the server, so the radio buttons update this signal from their change events instead of
  // being fields of a form. A question without a picked answer has no entry yet.
  protected readonly selectedAnswers = signal<number[]>([]);

  protected readonly allAnswered = computed(() => {
    if (!this.play.hasValue()) {
      return false;
    }
    const quiz = this.play.value().quiz;
    if (!quiz) {
      return false;
    }
    const selected = this.selectedAnswers();
    return quiz.questions.every((_, index) => selected[index] !== undefined);
  });

  protected readonly pending = signal(false);
  protected readonly quizError = signal<string | null>(null);
  protected readonly quizResult = signal<QuizResultDto | null>(null);
  protected readonly checkError = signal<string | null>(null);
  protected readonly checkSuccess = signal<string | null>(null);

  // The page reloads the race every few seconds, so it also shows the steps that the other
  // members of the team solved and the progress of the other teams.
  private readonly timer = setInterval(() => this.refresh(), REFRESH_INTERVAL_MS);

  constructor() {
    inject(DestroyRef).onDestroy(() => clearInterval(this.timer));
  }

  protected localTime(time: string): string {
    return new Date(time).toLocaleString();
  }

  protected isSelected(questionIndex: number, answerIndex: number): boolean {
    return this.selectedAnswers()[questionIndex] === answerIndex;
  }

  protected select(questionIndex: number, answerIndex: number): void {
    this.selectedAnswers.update((selected) => {
      const changed = [...selected];
      changed[questionIndex] = answerIndex;
      return changed;
    });
  }

  protected async submitAnswers(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.quizError.set(null);
    this.quizResult.set(null);
    try {
      const result = await this.racePlaying.submitQuizAnswers(this.id(), {
        selectedAnswers: this.selectedAnswers(),
      });
      this.quizResult.set(result);
      // An unsolved quiz starts over with the same questions.
      this.selectedAnswers.set([]);
      if (result.isSolved) {
        // The first location challenge of the hunt is now the team's active step.
        this.play.reload();
      }
    } catch (failure) {
      this.quizError.set(serverMessage(failure, 'Could not submit the answers.'));
      // Another member may have solved the quiz meanwhile, or the race may have finished.
      this.play.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected async checkLocation(): Promise<void> {
    this.pending.set(true);
    this.checkError.set(null);
    this.checkSuccess.set(null);
    try {
      await this.racePlaying.checkLocation(this.id());
      this.checkSuccess.set('You found a point!');
      // The point is now discovered, the next challenge is active, or the team has arrived.
      this.play.reload();
    } catch (failure) {
      this.checkError.set(serverMessage(failure, 'Could not check your location.'));
      // The race may have finished meanwhile.
      this.play.reload();
    } finally {
      this.pending.set(false);
    }
  }

  private refresh(): void {
    // A command reloads the race itself when it is done.
    if (this.pending()) {
      return;
    }
    this.play.reload();
  }
}
