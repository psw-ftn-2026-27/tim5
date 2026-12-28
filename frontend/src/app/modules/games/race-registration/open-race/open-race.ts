import { httpResource } from '@angular/common/http';
import { Component, inject, input, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { OpenRaceDto, RaceTeamDto, TeamMemberDto } from '../../api/games-api-types';
import { RaceRegistration } from '../race-registration';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-open-race',
  styleUrl: './open-race.scss',
  templateUrl: './open-race.html',
})
export class OpenRace {
  private readonly raceRegistration = inject(RaceRegistration);

  readonly id = input.required<string>();

  protected readonly race = httpResource<OpenRaceDto>(() => `/api/games/open-races/${this.id()}`);

  protected readonly form = form(signal({ name: '' }), (path) => {
    required(path.name, { message: 'Team name is required.' });
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly actionPending = signal(false);
  protected readonly actionError = signal<string | null>(null);

  protected async register(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.raceRegistration.registerTeam(this.id(), { name: this.form.name().value() });
      this.form().reset({ name: '' });
      this.race.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not register the team.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async leave(): Promise<void> {
    this.actionPending.set(true);
    this.actionError.set(null);
    try {
      await this.raceRegistration.leaveTeam(this.id());
      this.race.reload();
    } catch (failure) {
      this.actionError.set(serverMessage(failure, 'Could not leave the team.'));
      this.race.reload();
    } finally {
      this.actionPending.set(false);
    }
  }

  // The caller's team plays only while the race runs and if the start did not exclude it.
  protected canPlay(race: OpenRaceDto): boolean {
    return (
      race.status === 'Running' &&
      race.teams.some((team) => this.isOwnTeam(team) && !team.isExcluded)
    );
  }

  // The server sends the code only for the team of the explorer asking.
  protected isOwnTeam(team: RaceTeamDto): boolean {
    return team.code !== null;
  }

  protected memberName(member: TeamMemberDto): string {
    return member.username ?? 'Unknown user';
  }

  protected formatTime(time: string): string {
    return new Date(time).toLocaleString();
  }
}
