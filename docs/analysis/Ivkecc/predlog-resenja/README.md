# Predlog rešenja: testovi posla isteka cilja

`testovi-isteka-cilja.patch` dodaje u `Games.Tests`:

- `Explorer_sets_a_goal_and_its_expiry_is_scheduled_for_its_deadline`, koji pada ako nestane zakazivanje u
  `GoalSettingService.cs:35`;
- `Explorer_changes_the_deadline_of_a_goal_and_its_expiry_is_moved_to_the_new_deadline`, koji pada ako nestane
  pomeranje u `GoalSettingService.cs:52`;
- seed `ActiveGoalPastItsDeadlineExpiry` u `GamesJobSeed`: posao sa starim rokom, bez kog drugi test ne bi
  proveravao pomeranje, nego pravljenje novog posla.

Na commitu `b130cac` prolazi svih 566 testova modula Games. Patch nije primenjen na kod projekta.
Primena iz korena repozitorijuma: `git apply docs/analysis/Ivkecc/predlog-resenja/testovi-isteka-cilja.patch`.

Otkazivanje posla cilja i dalje nema test: `GoalSettingService.cs:48` i `:62`,
`LocationChallengeActivationService.cs:107` i `TreasureHuntPlayingService.cs:162`.
