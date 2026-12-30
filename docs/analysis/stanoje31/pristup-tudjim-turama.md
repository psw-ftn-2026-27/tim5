# Pristup tuđim turama: primeri testova

Propratni materijal uz analizu testova modula Exploration (30. 12. 2026, commit `5564eae`). Ovo nije
deo test projekta, pa se primeri ne pokreću automatski. Provereni su u privremenoj kopiji koda.

Pravilo koje se čuva: tuđa tura se ponaša kao da ne postoji. Odgovor je 404, a u bazi se ništa ne menja.

## Čitanje: `GET /api/exploration/tours/mine/{id}`

Mesto u projektu: `TourAuthoringQueryTests`. Klasi treba dodati `using System.Net;`.

```cs
[Fact]
public async Task Tour_of_another_author_does_not_exist_among_the_explorers_own_tours()
{
    var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

    var response = await client.GetAsync($"/api/exploration/tours/mine/{TourSeed.PublishedFortressWithSecrets.Id}");

    response.StatusCode.Should().Be(HttpStatusCode.NotFound);
}
```

Tura je objavljena i ima tajne, jer je to slučaj sa najvećom štetom: njen ID je javan.

## Brisanje: `DELETE /api/exploration/tours/{id}/key-points/{keyPointId}`

Mesto u projektu: `KeyPointAuthoringCommandTests`.

```cs
[Fact]
public async Task Explorer_cannot_remove_a_key_point_from_another_authors_tour_and_the_key_point_stays()
{
    var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
    var keyPointId = TourSeed.MeasuredDraftQuay.KeyPoints[0].Id;

    var response = await client.DeleteAsync($"/api/exploration/tours/{TourSeed.MeasuredDraftQuay.Id}/key-points/{keyPointId}");

    response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    using var assertContext = Factory.CreateContext<ExplorationDbContext>();
    assertContext.Tours.Single(tour => tour.Id == TourSeed.MeasuredDraftQuay.Id)
        .KeyPoints.Should().Contain(keyPoint => keyPoint.Id == keyPointId);
}
```

Tura mora da bude nacrt. Kod objavljene ture brisanje odbija i domen (400), pa test ne bi izolovao proveru vlasnika.

## Alternativa: jedan parametrizovan test za sve četiri nepokrivene komande

```cs
public static TheoryData<HttpMethod, Guid, string, object?> ChangesOfAnotherAuthorsTour()
{
    var draft = TourSeed.MeasuredDraftQuay;
    var keyPoint = draft.KeyPoints[0];
    return new()
    {
        { HttpMethod.Put, draft.Id, $"key-points/{keyPoint.Id}", new ChangeKeyPointDto("Izmenjeno", "Izmenjen opis.", keyPoint.ImageId, null, true, new LocationDto(45.2485, 19.8555)) },
        { HttpMethod.Delete, draft.Id, $"key-points/{keyPoint.Id}", null },
        { HttpMethod.Put, draft.Id, "length", new TourLengthDto(9.9m) },
        { HttpMethod.Post, TourSeed.PublishedOldTown.Id, "transport-times", new TransportTimeDto(TransportMode.Car, 15) }
    };
}

[Theory]
[MemberData(nameof(ChangesOfAnotherAuthorsTour))]
public async Task Explorer_cannot_change_another_authors_tour_and_it_stays_as_it_was(HttpMethod method, Guid tourId, string path, object? body)
{
    var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
    using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
    var before = arrangeContext.Tours.Single(tour => tour.Id == tourId);
    var request = new HttpRequestMessage(method, $"/api/exploration/tours/{tourId}/{path}")
    {
        Content = body is null ? null : JsonContent.Create(body)
    };

    var response = await client.SendAsync(request);

    response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    using var assertContext = Factory.CreateContext<ExplorationDbContext>();
    assertContext.Tours.Single(tour => tour.Id == tourId).Should().BeEquivalentTo(before);
}
```

Nova komanda nije pokrivena dok je neko ne doda u listu. Čitanje ostaje poseban test, jer se upiti
proveravaju samo kroz odgovor.

## Provera primera

Sa ispravnim kodom prolaze svi primeri. Zatim je u svakoj akciji posebno uklonjena provera vlasnika:

| Uklonjena provera u | Pao primer |
|---|---|
| `GetOwnedWithKeyPointsAsync` | test za čitanje |
| `RemoveKeyPointAsync` | test za brisanje i red `DELETE` parametrizovanog testa |
| `ChangeKeyPointAsync` | red `PUT key-points` |
| `RecordLengthAsync` | red `PUT length` |
| `AddTransportTimeAsync` | red `POST transport-times` |
