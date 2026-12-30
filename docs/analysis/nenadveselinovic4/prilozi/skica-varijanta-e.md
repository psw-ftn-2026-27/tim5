# Skica varijante E: pravilo napuštanja kao statička domenska metoda

Skica iz analize, nije primenjena na kod. Pravilo „izvedba se smatra napuštenom” postoji na
jednom mestu u domenu, nad običnim vrednostima. Projekcije iz baze čitaju samo te vrednosti i
primenjuju pravilo u memoriji, posle čitanja. Pretpostavka koja nije proverena: EF dozvoljava
konstrukciju DTO-a unutar anonimnog tipa u završnoj projekciji (današnji kod koristi iste
konstrukcije).

Procena: 2–3 h. Ponašanje se ne menja, pa postojećih 298 testova treba da prođe.

## Domen: `Exploration.Domain/TourExecutions/TourExecution.cs`

```csharp
private static readonly TimeSpan InactivityLimit = TimeSpan.FromHours(24);

// The one place of the abandonment rule. Projections call it with the values they read,
// so the rule is never repeated in SQL.
public static bool IsAbandoned(TourExecutionStatus status, DateTime lastActivity, DateTime at)
{
    return status == TourExecutionStatus.Abandoned
        || (status == TourExecutionStatus.Active && at - lastActivity > InactivityLimit);
}

public bool IsAbandonedAt(DateTime at)
{
    return IsAbandoned(status: Status, lastActivity: LastActivity, at: at);
}
```

`InactivityLimit` postaje `private`. Danas ga van domena koriste samo tri projekcije, pa nova
kopija pravila u SQL-u više ne može da ga referencira.

## Aktivna tura: `TourExecutionReadRepository.GetActiveAsync` (postaje `async`)

```csharp
var row = await _dbContext.TourExecutions
    .Where(execution => execution.TouristId == touristId && execution.Status == TourExecutionStatus.Active)
    .Join(/* tours, unchanged */)
    .Join(/* positions */, (executionTour, position) => new
    {
        executionTour.Execution.Status,
        executionTour.Execution.LastActivity,
        Execution = new ActiveTourExecutionDto(/* unchanged */)
    })
    .FirstOrDefaultAsync();

return row is null || TourExecution.IsAbandoned(status: row.Status, lastActivity: row.LastActivity, at: now)
    ? null
    : row.Execution;
```

## Istorija: `TourExecutionReadRepository.GetHistoryAsync`

Linija `:82-84` postaje `Status = execution.Status,`, a `inactiveBefore` na `:67` nestaje.

```csharp
var items = rows
    .Select(row =>
    {
        var status = TourExecution.IsAbandoned(status: row.Status, lastActivity: row.LastActivity, at: now)
            ? TourExecutionStatus.Abandoned
            : row.Status;
        return new ExecutionHistoryItemDto(
            row.Id, row.TourId, row.TourName, status, row.StartedAt,
            TimeWithoutPauses(/* unchanged */).TotalMinutes,
            row.CompletionPercentage,
            status == TourExecutionStatus.Abandoned && row.LastActivity >= resumableSince && row.IsLastOfTour);
    })
    .ToList();
```

## Pregled ture: `TourPreviewReadRepository.GetPreviewAsync`

`inactiveBefore` na `:23` nestaje, a podupit na `:49-52` postaje `hasActiveExecution,`.

```csharp
var activeExecution = await _dbContext.TourExecutions
    .Where(execution => execution.TouristId == userId && execution.Status == TourExecutionStatus.Active)
    .Select(execution => new { execution.Status, execution.LastActivity })
    .FirstOrDefaultAsync();
var hasActiveExecution = activeExecution is not null
    && !TourExecution.IsAbandoned(status: activeExecution.Status, lastActivity: activeExecution.LastActivity, at: now);
```

## Poznate mane

- Parametri `lastActivity` i `at` su oba `DateTime`. Zamenjen redosled se prevodi bez greške,
  zato svi pozivi koriste imenovane argumente.
- Ne radi za filtriranje, brojanje ili sortiranje po napuštenosti u SQL-u. Takvog upita danas nema.
- Pregled ture dobija jedan upit više.
- Aktivna tura i pregled se oslanjaju na invarijantu „najviše jedna sačuvana aktivna izvedba po
  turisti”, koju čuva `TourExecutionStarter.CloseOtherActiveExecution`.
- Ista tehnika rešava i rok za nastavak (`TourExecutionReadRepository.cs:68,108`,
  `ExecutionHistoryQueries.cs:54-56`), za još oko 30 min.
