import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MapCircle, MapPin, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { HuntAttemptDto, QuizResultDto } from '../../api/games-api-types';
import { TreasureHuntPlaying } from '../treasure-hunt-playing';

@Component({
  imports: [MapView, RouterLink],
  selector: 'app-hunt-attempt',
  styleUrl: './hunt-attempt.scss',
  templateUrl: './hunt-attempt.html',
})
export class HuntAttempt {
  private readonly treasureHuntPlaying = inject(TreasureHuntPlaying);
  private readonly router = inject(Router);

  readonly id = input.required<string>();

  protected readonly attempt = httpResource<HuntAttemptDto>(
    () => `/api/games/treasure-hunts/${this.id()}/attempt`,
  );

  // While the quiz is the active challenge, its location is where it is solved.
  protected readonly pins = computed<MapPin[]>(() => {
    if (!this.attempt.hasValue()) {
      return [];
    }
    const quiz = this.attempt.value().quiz;
    if (!quiz) {
      return [];
    }
    return [{ latitude: quiz.location.latitude, longitude: quiz.location.longitude, label: quiz.name }];
  });

  // While a location challenge is active, its hidden points lie somewhere inside this circle.
  protected readonly circle = computed<MapCircle | null>(() => {
    if (!this.attempt.hasValue()) {
      return null;
    }
    const challenge = this.attempt.value().locationChallenge;
    if (!challenge) {
      return null;
    }
    const { center, radiusInMeters } = challenge;
    return { latitude: center.latitude, longitude: center.longitude, radiusInMeters };
  });

  // The position of the picked answer for each question, in question order. The questions come
  // from the server, so the radio buttons update this signal from their change events instead of
  // being fields of a form. A question without a picked answer has no entry yet.
  protected readonly selectedAnswers = signal<number[]>([]);

  protected readonly allAnswered = computed(() => {
    if (!this.attempt.hasValue()) {
      return false;
    }
    const quiz = this.attempt.value().quiz;
    if (!quiz) {
      return false;
    }
    const selected = this.selectedAnswers();
    return quiz.questions.every((_, index) => selected[index] !== undefined);
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly quizError = signal<string | null>(null);
  protected readonly quizResult = signal<QuizResultDto | null>(null);
  protected readonly checkError = signal<string | null>(null);
  protected readonly checkSuccess = signal<string | null>(null);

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
      const result = await this.treasureHuntPlaying.submitQuizAnswers(this.id(), {
        selectedAnswers: this.selectedAnswers(),
      });
      this.quizResult.set(result);
      // An unsolved quiz starts over with the same questions.
      this.selectedAnswers.set([]);
      if (result.isSolved) {
        // The first location challenge of the hunt is now the active challenge.
        this.attempt.reload();
      }
    } catch (failure) {
      this.quizError.set(serverMessage(failure, 'Could not submit the answers.'));
      // The attempt may have been interrupted meanwhile.
      this.attempt.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected async checkLocation(): Promise<void> {
    this.pending.set(true);
    this.checkError.set(null);
    this.checkSuccess.set(null);
    try {
      const result = await this.treasureHuntPlaying.checkLocation(this.id());
      if (result.isHuntCompleted) {
        // A completed attempt is no longer served here; the treasure page reads its outcome.
        await this.router.navigate(['/games/hunts', this.id(), 'treasure']);
        return;
      }
      this.checkSuccess.set('You found a point!');
      // The point is now discovered, or the next challenge is now the active challenge.
      this.attempt.reload();
    } catch (failure) {
      this.checkError.set(serverMessage(failure, 'Could not check your location.'));
      // The attempt may have been interrupted meanwhile.
      this.attempt.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected async abandon(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.treasureHuntPlaying.abandon(this.id());
      await this.router.navigate(['/games/hunts', this.id()]);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not abandon the treasure hunt.'));
      // The attempt may have expired meanwhile.
      this.attempt.reload();
    } finally {
      this.pending.set(false);
    }
  }
}
