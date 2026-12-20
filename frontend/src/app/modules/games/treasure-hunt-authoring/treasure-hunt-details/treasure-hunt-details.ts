import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, min, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { MapPin, MapView } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  HuntLocationChallengeSummaryDto,
  HuntQuizDto,
  QuestionDto,
  TreasureHuntDto,
} from '../../api/games-api-types';
import { TreasureHuntAuthoring } from '../treasure-hunt-authoring';

@Component({
  imports: [FormField, MapView, RouterLink],
  selector: 'app-treasure-hunt-details',
  styleUrl: './treasure-hunt-details.scss',
  templateUrl: './treasure-hunt-details.html',
})
export class TreasureHuntDetails {
  private readonly huntAuthoring = inject(TreasureHuntAuthoring);

  readonly id = input.required<string>();

  protected readonly hunt = httpResource<TreasureHuntDto>(() => `/api/games/treasure-hunts/${this.id()}`);

  // One command runs at a time.
  protected readonly pending = signal(false);
  // A rejected card action (Delete, Move up, Move down) is shown above the challenges.
  protected readonly listError = signal<string | null>(null);

  // At most one form is open on the page; its rejected save is shown inside it.
  protected readonly openForm = signal<
    'hunt' | 'addQuiz' | 'changeQuiz' | 'addChallenge' | 'changeChallenge' | null
  >(null);
  protected readonly formError = signal<string | null>(null);

  // The basic data form: name, description and XP.
  protected readonly huntForm = form(
    signal({
      name: '',
      description: '',
      xp: null as number | null,
    }),
    (path) => {
      required(path.name, { message: 'Name is required.' });
      required(path.description, { message: 'Description is required.' });
      required(path.xp, { message: 'XP is required.' });
      min(path.xp, 1, { message: 'XP must be greater than 0.' });
    },
  );
  protected readonly canSaveHunt = computed(() => this.huntForm().valid() && !this.pending());

  // The quiz form: name, instructions and questions in the form, the location picked on its map.
  private readonly quizModel = signal({
    name: '',
    instructions: '',
    questions: [] as QuestionDto[],
  });
  protected readonly quizForm = form(this.quizModel, (path) => {
    required(path.name, { message: 'Name is required.' });
    required(path.instructions, { message: 'Instructions are required.' });
    validate(path.questions, ({ value }) => {
      const questions = value();
      if (questions.length === 0) {
        return { kind: 'noQuestions', message: 'Add at least one question.' };
      }
      for (const [index, question] of questions.entries()) {
        const number = index + 1;
        if (question.text.trim() === '') {
          return { kind: 'questionText', message: `Question ${number} needs a text.` };
        }
        if (question.answers.length < 2) {
          return { kind: 'tooFewAnswers', message: `Question ${number} needs at least two answers.` };
        }
        if (question.answers.some((answer) => answer.text.trim() === '')) {
          return { kind: 'answerText', message: `Every answer of question ${number} needs a text.` };
        }
        if (question.answers.filter((answer) => answer.isCorrect).length !== 1) {
          return { kind: 'correctAnswer', message: `Question ${number} needs exactly one correct answer.` };
        }
      }
      return null;
    });
  });
  protected readonly quizLocation = signal<MapPin | null>(null);
  protected readonly canSaveQuiz = computed(
    () => this.quizForm().valid() && this.quizLocation() !== null && !this.pending(),
  );

  // The location challenge form adds a challenge, or changes the challenge whose id it holds.
  protected readonly editingChallengeId = signal<string | null>(null);
  // The server gives a new challenge the next order number; Move up and Move down change it.
  protected readonly challengeForm = form(
    signal({
      name: '',
    }),
    (path) => {
      required(path.name, { message: 'Name is required.' });
    },
  );
  protected readonly startLocation = signal<MapPin | null>(null);
  protected readonly canSaveChallenge = computed(
    () => this.challengeForm().valid() && this.startLocation() !== null && !this.pending(),
  );

  protected startEditHunt(hunt: TreasureHuntDto): void {
    this.formError.set(null);
    this.huntForm().reset({ name: hunt.name, description: hunt.description, xp: hunt.xp });
    this.openForm.set('hunt');
  }

  protected startAddQuiz(): void {
    this.formError.set(null);
    this.quizForm().reset({ name: '', instructions: '', questions: [] });
    this.quizLocation.set(null);
    this.openForm.set('addQuiz');
  }

  protected startChangeQuiz(quiz: HuntQuizDto): void {
    this.formError.set(null);
    this.quizForm().reset({
      name: quiz.name,
      instructions: quiz.instructions,
      questions: quiz.questions.map((question) => ({
        text: question.text,
        answers: question.answers.map((answer) => ({ ...answer })),
      })),
    });
    this.quizLocation.set({ latitude: quiz.location.latitude, longitude: quiz.location.longitude });
    this.openForm.set('changeQuiz');
  }

  protected startAddChallenge(): void {
    this.formError.set(null);
    this.challengeForm().reset({ name: '' });
    this.startLocation.set(null);
    this.editingChallengeId.set(null);
    this.openForm.set('addChallenge');
  }

  protected startChangeChallenge(challenge: HuntLocationChallengeSummaryDto): void {
    this.formError.set(null);
    this.challengeForm().reset({ name: challenge.name });
    this.startLocation.set({
      latitude: challenge.startLocation.latitude,
      longitude: challenge.startLocation.longitude,
    });
    this.editingChallengeId.set(challenge.id);
    this.openForm.set('changeChallenge');
  }

  protected closeForm(): void {
    this.formError.set(null);
    this.editingChallengeId.set(null);
    this.openForm.set(null);
  }

  protected addQuestion(): void {
    this.quizModel.update((model) => ({
      ...model,
      questions: [
        ...model.questions,
        {
          text: '',
          answers: [
            { text: '', isCorrect: false },
            { text: '', isCorrect: false },
          ],
        },
      ],
    }));
  }

  protected removeQuestion(questionIndex: number): void {
    this.quizModel.update((model) => ({
      ...model,
      questions: model.questions.filter((_, index) => index !== questionIndex),
    }));
  }

  protected addAnswer(questionIndex: number): void {
    this.quizModel.update((model) => ({
      ...model,
      questions: model.questions.map((question, index) =>
        index === questionIndex
          ? { ...question, answers: [...question.answers, { text: '', isCorrect: false }] }
          : question,
      ),
    }));
  }

  protected removeAnswer(questionIndex: number, answerIndex: number): void {
    this.quizModel.update((model) => ({
      ...model,
      questions: model.questions.map((question, index) =>
        index === questionIndex
          ? { ...question, answers: question.answers.filter((_, i) => i !== answerIndex) }
          : question,
      ),
    }));
  }

  protected async saveHunt(event: Event): Promise<void> {
    event.preventDefault();
    const xp = this.huntForm.xp().value();
    if (xp === null) {
      return;
    }
    this.pending.set(true);
    this.formError.set(null);
    try {
      await this.huntAuthoring.update(this.id(), {
        name: this.huntForm.name().value(),
        description: this.huntForm.description().value(),
        xp,
      });
      this.closeForm();
      this.hunt.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, 'Could not change the treasure hunt.'));
      this.hunt.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected async saveQuiz(event: Event): Promise<void> {
    event.preventDefault();
    const location = this.quizLocation();
    if (location === null) {
      return;
    }
    const dto = {
      name: this.quizForm.name().value(),
      instructions: this.quizForm.instructions().value(),
      location: { latitude: location.latitude, longitude: location.longitude },
      questions: this.quizForm.questions().value(),
    };
    this.pending.set(true);
    this.formError.set(null);
    try {
      if (this.openForm() === 'addQuiz') {
        await this.huntAuthoring.addQuiz(this.id(), dto);
      } else {
        await this.huntAuthoring.changeQuiz(this.id(), dto);
      }
      this.closeForm();
      this.hunt.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, 'Could not save the quiz.'));
      this.hunt.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected async saveChallenge(event: Event): Promise<void> {
    event.preventDefault();
    const startLocation = this.startLocation();
    if (startLocation === null) {
      return;
    }
    const dto = {
      name: this.challengeForm.name().value(),
      startLocation: { latitude: startLocation.latitude, longitude: startLocation.longitude },
    };
    const challengeId = this.editingChallengeId();
    this.pending.set(true);
    this.formError.set(null);
    try {
      if (challengeId === null) {
        await this.huntAuthoring.addLocationChallenge(this.id(), dto);
      } else {
        await this.huntAuthoring.changeLocationChallenge(this.id(), challengeId, dto);
      }
      this.closeForm();
      this.hunt.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, 'Could not save the location challenge.'));
      this.hunt.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected async removeQuiz(): Promise<void> {
    this.pending.set(true);
    this.listError.set(null);
    try {
      await this.huntAuthoring.removeQuiz(this.id());
      this.hunt.reload();
    } catch (failure) {
      this.listError.set(serverMessage(failure, 'Could not delete the quiz.'));
      this.hunt.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected async moveChallenge(challengeId: string, orderNumber: number): Promise<void> {
    this.pending.set(true);
    this.listError.set(null);
    try {
      await this.huntAuthoring.moveLocationChallenge(this.id(), challengeId, { orderNumber });
      this.hunt.reload();
    } catch (failure) {
      this.listError.set(serverMessage(failure, 'Could not move the location challenge.'));
      this.hunt.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected async removeChallenge(challengeId: string): Promise<void> {
    this.pending.set(true);
    this.listError.set(null);
    try {
      await this.huntAuthoring.removeLocationChallenge(this.id(), challengeId);
      this.hunt.reload();
    } catch (failure) {
      this.listError.set(serverMessage(failure, 'Could not delete the location challenge.'));
      this.hunt.reload();
    } finally {
      this.pending.set(false);
    }
  }
}
