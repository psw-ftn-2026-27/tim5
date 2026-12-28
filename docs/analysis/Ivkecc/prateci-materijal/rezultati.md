# Rezultati pokretanja

Tabele su izvučene iz izveštaja `dotnet test` (trx). „Nijedan“ kod unetog kvara znači da je kvar preživeo.

## 15 kvarova

Commit `b2df14b`, postojeći testovi, svaki put ceo skup testova modula Games (`skripte/kvarovi.py`).

| Šta je pokvareno | Prošlo | Palo | Testovi koji su pali |
|---|---|---|---|
| 01 RegisterTeam: >= MaxTeams -> > | 563 | 1 | `Team_beyond_the_race_team_limit_is_rejected` |
| 02 Reschedule: no overlap check | 564 | 0 | nijedan |
| 03 Change: start may be in the past | 564 | 0 | nijedan |
| 04 Change: maxTeams < Count -> <= | 564 | 0 | nijedan |
| 05 Overlaps: touching races overlap | 564 | 0 | nijedan |
| 06 RemoveMember: MinBy -> MaxBy | 563 | 1 | `Member_who_joined_the_earliest_becomes_captain_when_the_captain_leaves_and_the_code_stays` |
| 07 RaceEntry.Join: solo attempt not interrupted | 562 | 2 | `Player_joins_a_team_by_its_code_and_is_stored_as_a_member_with_their_solo_attempt_interrupted`<br>`Started_solo_attempt_of_the_hunt_is_interrupted_when_the_player_joins_a_team` |
| 08 EarnXp: title threshold <= -> < | 564 | 0 | nijedan |
| 09 Advance: gain exactly at deadline not counted | 564 | 0 | nijedan |
| 10 Expire: deadline ignored | 564 | 0 | nijedan |
| 11 Goal.Change: no validation | 564 | 0 | nijedan |
| 12 SetGoalAsync: expiry job not scheduled | 564 | 0 | nijedan |
| 13 ChangeGoalAsync: expiry job not moved | 564 | 0 | nijedan |
| 14 RemoveGoalAsync: not saved | 564 | 0 | nijedan |
| 15 GetOpenAsync: every team code visible | 564 | 0 | nijedan |
| CONTROL after restore | 564 | 0 | nijedan |

## Poslovi isteka

Commit `b130cac` (`skripte/poslovi.py`). Provere B, C i E pokreću samo testove odgovarajuće grupe.

| Šta je pokvareno | Prošlo | Palo | Testovi koji su pali |
|---|---|---|---|
| A clean + 2 new tests, full suite | 566 | 0 | nijedan |
| B line 35 removed | 13 | 1 | `Explorer_sets_a_goal_and_its_expiry_is_scheduled_for_its_deadline` |
| C line 52 removed | 13 | 1 | `Explorer_changes_the_deadline_of_a_goal_and_its_expiry_is_moved_to_the_new_deadline` |
| D six suspected-unchecked calls removed, existing tests, full suite | 564 | 0 | nijedan |
| E five suspected-checked calls removed, existing tests | 19 | 5 | `Explorer_discovers_the_last_hidden_point_of_a_challenge_that_is_not_the_last_and_the_attempt_is_stored_with_the_next_challenge_active_and_its_expiry_moved_to_the_new_deadline`<br>`Explorer_abandons_a_hunt_and_the_attempt_is_stored_as_interrupted_with_its_expiry_cancelled`<br>`Explorer_discovers_the_last_hidden_point_of_the_hunt_learns_it_is_completed_and_the_attempt_is_stored_as_completed_with_the_hunt_xp_in_their_progress_and_its_expiry_cancelled`<br>`Explorer_submits_enough_correct_answers_gets_the_result_and_the_attempt_is_stored_with_the_quiz_solved_a_new_deadline_and_its_expiry_moved_to_it`<br>`Explorer_starts_a_bought_hunt_at_its_quiz_and_the_attempt_is_stored_with_its_expiry_scheduled_for_its_deadline` |
| F four cancels throw when reached, existing tests, full suite | 564 | 0 | nijedan |
