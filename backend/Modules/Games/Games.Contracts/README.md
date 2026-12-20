# Potrage za blagom iz drugog modula (npr. Payment): kontrakt `IGamesApi`

Modul Games vodi potrage za blagom (treasure hunts). Potraga prolazi kroz statuse Draft,
Published, Retired i Archived. Samo objavljena (Published) potraga može da se započne, pa
samo nju ima smisla prodavati. Plaćenu potragu Games prijavljuje Payment-u pri objavi, preko
`IPaymentApi.ListProductAsync`, sa ID-jem potrage kao ID-jem entiteta proizvoda.

```cs
public interface IGamesApi
{
    Task<IReadOnlyCollection<Guid>> GetUnavailableHuntsAsync(IReadOnlyCollection<Guid> huntIds);
    Task<IReadOnlyDictionary<Guid, HuntStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> huntIds);
}

public sealed record HuntStartLocation(Guid HuntId, double Latitude, double Longitude);
```

- `GetUnavailableHuntsAsync` vraća, od traženih, ID-jeve potraga koje postoje, a nisu
  objavljene: povučene (Retired), arhivirane (Archived) i nacrti. Takva potraga ne može da se
  kupi. ID koji nije potraga (npr. ID ture) se ne vraća, pa smeš da pošalješ ID-jeve svih
  proizvoda iz korpe.
- `GetStartLocationsAsync` vraća početnu lokaciju svake tražene potrage, a to je lokacija
  njenog kviza, jer se potraga uvek započinje kvizom. Potraga bez kviza i ID koji nije potraga
  nemaju unos u rečniku, pa proveri da li ključ postoji.
- Obe metode primaju više ID-jeva odjednom, da ne pitaš Games jednom po proizvodu.
- `IGamesApi` ubrizgaj u svoju `*Queries` ili `*Service` klasu, kao bilo koji drugi kontrakt.
  Implementaciju registruje modul Games.
- Tvoj `Application` projekat treba referencu na `Games.Contracts`. Izmena `.csproj` ide preko
  platformskog tima, po protokolu `docs/protocols/zahtevi-platformskom-timu.md`.
- Ne čuvaj kopiju statusa ili lokacije potrage u svom modulu. Pitaj kontrakt kada ti treba.
