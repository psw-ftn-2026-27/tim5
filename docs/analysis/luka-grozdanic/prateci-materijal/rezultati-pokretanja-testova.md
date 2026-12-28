# Rezultati pokretanja testova

Pun `dotnet test` iz `backend/`, pet puta zaredom, na lokalnom PostgreSQL serveru (Windows).
Svaki red je sažetak jednog test projekta, kako ga ispisuje `dotnet test`.

## Pre ispravke: 3 od 5 pokretanja zeleno

```
=== RUN 1
Passed!  - Failed:     0, Passed:    43, Skipped:     0, Total:    43, Duration: 1 m - Notifications.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    64, Skipped:     0, Total:    64, Duration: 51 s - Host.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 1 m 8 s - Shared.Jobs.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 1 m 18 s - Identity.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   140, Skipped:     0, Total:   140, Duration: 1 m 35 s - Social.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 1 m - Shared.Mail.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   228, Skipped:     0, Total:   228, Duration: 2 m 54 s - Exploration.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   320, Skipped:     0, Total:   320, Duration: 4 m 12 s - Payment.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   508, Skipped:     0, Total:   508, Duration: 4 m 51 s - Games.Tests.dll (net10.0)
=== RUN 2
Failed!  - Failed:   250, Passed:   258, Skipped:     0, Total:   508, Duration: 35 s - Games.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    43, Skipped:     0, Total:    43, Duration: 37 s - Notifications.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 38 s - Shared.Jobs.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 42 s - Identity.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   140, Skipped:     0, Total:   140, Duration: 55 s - Social.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    64, Skipped:     0, Total:    64, Duration: 45 s - Host.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 32 s - Shared.Mail.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   228, Skipped:     0, Total:   228, Duration: 1 m 58 s - Exploration.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   320, Skipped:     0, Total:   320, Duration: 2 m 59 s - Payment.Tests.dll (net10.0)
=== RUN 3
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 36 s - Shared.Jobs.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    43, Skipped:     0, Total:    43, Duration: 44 s - Notifications.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 49 s - Identity.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    64, Skipped:     0, Total:    64, Duration: 45 s - Host.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   140, Skipped:     0, Total:   140, Duration: 1 m - Social.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 38 s - Shared.Mail.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   228, Skipped:     0, Total:   228, Duration: 2 m 10 s - Exploration.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   320, Skipped:     0, Total:   320, Duration: 3 m 9 s - Payment.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   508, Skipped:     0, Total:   508, Duration: 3 m 26 s - Games.Tests.dll (net10.0)
=== RUN 4
Failed!  - Failed:   250, Passed:   258, Skipped:     0, Total:   508, Duration: 33 s - Games.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    43, Skipped:     0, Total:    43, Duration: 36 s - Notifications.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 37 s - Shared.Jobs.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 45 s - Identity.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   140, Skipped:     0, Total:   140, Duration: 52 s - Social.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    64, Skipped:     0, Total:    64, Duration: 50 s - Host.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 34 s - Shared.Mail.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   228, Skipped:     0, Total:   228, Duration: 1 m 46 s - Exploration.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   320, Skipped:     0, Total:   320, Duration: 2 m 32 s - Payment.Tests.dll (net10.0)
=== RUN 5
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 32 s - Shared.Jobs.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    43, Skipped:     0, Total:    43, Duration: 39 s - Notifications.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 43 s - Identity.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    64, Skipped:     0, Total:    64, Duration: 41 s - Host.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   140, Skipped:     0, Total:   140, Duration: 58 s - Social.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 41 s - Shared.Mail.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   228, Skipped:     0, Total:   228, Duration: 2 m 2 s - Exploration.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   320, Skipped:     0, Total:   320, Duration: 2 m 58 s - Payment.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   508, Skipped:     0, Total:   508, Duration: 3 m 24 s - Games.Tests.dll (net10.0)
```

## Greška u pokretanjima 2 i 4

Svih 250 palih testova u `Games.Tests` ima istu grešku, nastalu dok fabrika testova pravi bazu:

```
  Failed Games.Tests.Integration.ChallengeOverview.ChallengeOverviewQueryTests.Explorer_cannot_see_the_overview [1 ms]
  Error Message:
   Npgsql.NpgsqlException : Exception while reading from stream
---- System.TimeoutException : Timeout during reading attempt
  Stack Trace:
     at Npgsql.Internal.NpgsqlReadBuffer.<Ensure>g__EnsureLong|54_0(NpgsqlReadBuffer buffer, Int32 count, Boolean async, Boolean readingNotifications)
   at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource.GetResult(Int16 token)
   at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
   at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlDataReader.NextResult()
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteNonQuery(Boolean async, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteNonQuery()
   at Shared.Tests.ExplorerApiFactory.RecreateDatabase() in backend\Shared\Shared.Tests\ExplorerApiFactory.cs:line 161
   at Shared.Tests.ExplorerApiFactory..ctor() in backend\Shared\Shared.Tests\ExplorerApiFactory.cs:line 34
   at Games.Tests.Integration.GamesApiFactory..ctor()
```

Red 161 je bio `DROP DATABASE IF EXISTS ... WITH (FORCE)`. Podrazumevani rok naredbe u Npgsql-u je 30 sekundi,
a oba neuspela pokretanja `Games.Tests` su trajala 33–35 s.

## Posle ispravke (`command.CommandTimeout = 120;`): 5 od 5 pokretanja zeleno

Ukupno 1358 testova: 1356 postojećih i 2 nova (rupe 1 i 2 iz analize).

```
=== RUN 1
Passed!  - Failed:     0, Passed:    65, Skipped:     0, Total:    65, Duration: 22 s - Host.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    32, Skipped:     0, Total:    32, Duration: 32 s - Shared.Jobs.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    43, Skipped:     0, Total:    43, Duration: 43 s - Notifications.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 45 s - Identity.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   140, Skipped:     0, Total:   140, Duration: 1 m 3 s - Social.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 53 s - Shared.Mail.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   228, Skipped:     0, Total:   228, Duration: 1 m 58 s - Exploration.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   320, Skipped:     0, Total:   320, Duration: 3 m - Payment.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   508, Skipped:     0, Total:   508, Duration: 3 m 21 s - Games.Tests.dll (net10.0)
=== RUN 2
Passed!  - Failed:     0, Passed:    43, Skipped:     0, Total:    43, Duration: 31 s - Notifications.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    32, Skipped:     0, Total:    32, Duration: 30 s - Shared.Jobs.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 42 s - Identity.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   140, Skipped:     0, Total:   140, Duration: 50 s - Social.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    65, Skipped:     0, Total:    65, Duration: 45 s - Host.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 37 s - Shared.Mail.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   228, Skipped:     0, Total:   228, Duration: 1 m 50 s - Exploration.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   320, Skipped:     0, Total:   320, Duration: 2 m 51 s - Payment.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   508, Skipped:     0, Total:   508, Duration: 3 m 16 s - Games.Tests.dll (net10.0)
=== RUN 3
Passed!  - Failed:     0, Passed:    32, Skipped:     0, Total:    32, Duration: 32 s - Shared.Jobs.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    43, Skipped:     0, Total:    43, Duration: 36 s - Notifications.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 43 s - Identity.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   140, Skipped:     0, Total:   140, Duration: 59 s - Social.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    65, Skipped:     0, Total:    65, Duration: 55 s - Host.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 40 s - Shared.Mail.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   228, Skipped:     0, Total:   228, Duration: 2 m 6 s - Exploration.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   320, Skipped:     0, Total:   320, Duration: 3 m 8 s - Payment.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   508, Skipped:     0, Total:   508, Duration: 3 m 36 s - Games.Tests.dll (net10.0)
=== RUN 4
Passed!  - Failed:     0, Passed:    32, Skipped:     0, Total:    32, Duration: 21 s - Shared.Jobs.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    43, Skipped:     0, Total:    43, Duration: 26 s - Notifications.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 28 s - Identity.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   140, Skipped:     0, Total:   140, Duration: 42 s - Social.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    65, Skipped:     0, Total:    65, Duration: 39 s - Host.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 27 s - Shared.Mail.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   228, Skipped:     0, Total:   228, Duration: 1 m 35 s - Exploration.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   320, Skipped:     0, Total:   320, Duration: 2 m 26 s - Payment.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   508, Skipped:     0, Total:   508, Duration: 2 m 47 s - Games.Tests.dll (net10.0)
=== RUN 5
Passed!  - Failed:     0, Passed:    43, Skipped:     0, Total:    43, Duration: 24 s - Notifications.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 26 s - Identity.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    65, Skipped:     0, Total:    65, Duration: 32 s - Host.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    32, Skipped:     0, Total:    32, Duration: 36 s - Shared.Jobs.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   140, Skipped:     0, Total:   140, Duration: 42 s - Social.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 42 s - Shared.Mail.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   228, Skipped:     0, Total:   228, Duration: 1 m 31 s - Exploration.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   320, Skipped:     0, Total:   320, Duration: 2 m 18 s - Payment.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   508, Skipped:     0, Total:   508, Duration: 2 m 39 s - Games.Tests.dll (net10.0)
```
