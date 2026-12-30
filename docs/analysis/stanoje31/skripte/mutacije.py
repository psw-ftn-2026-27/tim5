"""Rucno mutaciono testiranje modula Exploration.

Pravi privremenu kopiju koda iz HEAD-a, u njoj primenjuje jednu po jednu izmenu, pokrece
Exploration.Tests i ispisuje da li je neki test pao. Radni direktorijum se ne menja.
Pokrece se iz korena repozitorijuma; svaka izmena traje oko 40 sekundi:

    python docs/analysis/stanoje31/skripte/mutacije.py 01 05 15   # izabrane izmene
    python docs/analysis/stanoje31/skripte/mutacije.py            # spisak izmena

01-15 su mutacije iz analize, V1-V3 provera vlasnika po akciji, K1 i K2 kontrole koje testovi
moraju da uhvate, a "seed" dodaje tri ispravna reda u seme da pokaze krhke testove.
Koristi bazu explorer-mutacije-exploration na lokalnom PostgreSQL serveru; posle rada se moze obrisati.
"""
import io,os,pathlib,re,subprocess,sys,tarfile,tempfile,time

X='Modules/Exploration/Exploration.'
D,A,I=X+'Domain/',X+'Application/',X+'Infrastructure/Persistence/'
M={
'01':('blizina tacke 20 -> 90 m',D+'TourExecutions/TourProgress.cs','NearbyDistanceInMeters = 20;','NearbyDistanceInMeters = 90;'),
'02':('min. opis 100 -> 50',D+'Tours/Tour.cs','MinimumDescriptionLengthForPublishing = 100;','MinimumDescriptionLengthForPublishing = 50;'),
'03':('ocena: > 7 dana -> >=',D+'TourReviews/TourReviewer.cs','LastActivity > ActivityLimit','LastActivity >= ActivityLimit'),
'04':('ocena: poslednja -> prva izvedba',D+'TourReviews/TourReviewer.cs','executions.MaxBy(','executions.MinBy('),
'05':('RemoveKeyPoint bez provere vlasnika',A+'KeyPointAuthoring/KeyPointAuthoringService.cs','var tour = await GetOwnedTourAsync(tourId, authorId);\n\n        tour.RemoveKeyPoint','var tour = (await _tourRepository.GetByIdAsync(tourId))!;\n\n        tour.RemoveKeyPoint'),
'06':('mine/{id} bez provere vlasnika',I+'Tours/TourAuthoringReadRepository.cs','tour.Id == tourId && tour.AuthorId == authorId','tour.Id == tourId'),
'07':('AddKeyPoint: tajna=null, javna=true',A+'KeyPointAuthoring/KeyPointAuthoringService.cs','tour.AddKeyPoint(dto.Name, dto.Description, dto.ImageId, dto.Secret, dto.IsPublic,','tour.AddKeyPoint(dto.Name, dto.Description, dto.ImageId, null, true,'),
'08':('RecordLength dozvoljen i objavljenoj',D+'Tours/Tour.cs','if (Status != TourStatus.Draft)\n        {\n            throw new DomainException("The length','if (Status == TourStatus.Archived)\n        {\n            throw new DomainException("The length'),
'09':('Archive dozvoljen vec arhiviranoj',D+'Tours/Tour.cs','if (Status != TourStatus.Published)','if (Status == TourStatus.Draft)'),
'10':('istorija: CanBeContinued bez roka i poslednje',I+'TourExecutions/TourExecutionReadRepository.cs',' && row.LastActivity >= resumableSince && row.IsLastOfTour',''),
'11':('CanResume ignorise drugu aktivnu',D+'TourExecutions/TourExecutionStarter.cs','if (otherExecution is not null && !otherExecution.IsAbandonedAt(at))','if (otherExecution is not null && otherExecution.TouristId == Guid.Empty)'),
'12':('sirina zone 0.0127 -> 0.0125',D+'LocationSearches/Zone.cs','WidthInDegrees = 0.0127;','WidthInDegrees = 0.0125;'),
'13':('zona: tura koja samo prolazi pokriva',D+'LocationSearches/DemandAnalysis.cs','CoveringIn(period, tours).Where(tour => tour.StartZone() == zone)','CoveringIn(period, tours)'),
'14':('zone: pokrivene pre istaknutih',D+'LocationSearches/DemandAnalysis.cs','.OrderBy(demand => demand.Status() == ZoneStatus.Covered)','.OrderByDescending(demand => demand.Status() == ZoneStatus.Covered)'),
'15':('izmena ocene bez SaveChangesAsync',A+'TourReviewing/TourReviewingService.cs','foreach (var image in newImages)\n        {\n            image.LinkTo(touristId);\n        }\n\n        await _unitOfWork.SaveChangesAsync();','foreach (var image in newImages)\n        {\n            image.LinkTo(touristId);\n        }'),
}
M['K1']=('KONTROLA blizina 20 -> 5 m',D+'TourExecutions/TourProgress.cs','NearbyDistanceInMeters = 20;','NearbyDistanceInMeters = 5;')
M['K2']=('KONTROLA aktivna bez roka od 24h',I+'TourExecutions/TourExecutionReadRepository.cs','                && execution.LastActivity >= inactiveBefore)',')')
T=X+'Tests/Integration/Seeds/'
SEED=[
(T+'TourSeed.cs','    public static Tour[] All => [FortressWalk,','''    private static Tour Extra()
    {
        var tour = new Tour(WellKnownUsers.Explorer, "Noćni obilazak grada", new string('o', 120), TourDifficulty.Easy, ["grad", "istorija"], new GroupSize(1, 9));
        tour.AddTransportTime(TransportMode.Walking, 60);
        tour.AddKeyPoint("A", "Opis.", Guid.NewGuid(), null, true, new Location(45.2560, 19.8400));
        tour.AddKeyPoint("B", "Opis.", Guid.NewGuid(), null, false, new Location(45.2570, 19.8410));
        tour.Publish(new Price(true, 0), DateTime.UtcNow);
        return tour;
    }
    private static readonly Lazy<Tour> ExtraTour = new(Extra);

    public static Tour[] All => [ExtraTour.Value, FortressWalk,'''),
(T+'LocationSearchSeed.cs','    public static LocationSearch[] All =>\n    [','''    private static readonly LocationSearch Extra = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.2986, 19.8016), 2), new DateTime(2026, 11, 10, 9, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Hard], ["reka"], null, 1, false);

    public static LocationSearch[] All =>
    [
        Extra,'''),
(T+'TourReviewSeed.cs','    public static TourReview[] All =>\n        [','''    private static readonly TourReview Extra = new(TourSeed.PublishedMonasteries.Id, Guid.Parse("00000000-0000-0000-0008-000000000077"),
        new Rating(3), "Solidno.", [], 60m, new DateTime(2026, 11, 12, 9, 0, 0, DateTimeKind.Utc));

    public static TourReview[] All =>
        [Extra, '''),
]
G='var tour = await GetOwnedTourAsync(tourId, authorId);\n\n        '
B='var tour = (await _tourRepository.GetByIdAsync(tourId))!;\n\n        '
KS=A+'KeyPointAuthoring/KeyPointAuthoringService.cs'
C='        // The image the key point already shows'
M['V1']=('ChangeKeyPoint bez provere vlasnika',KS,G.rstrip(' ').rstrip('\n')+'\n'+C,B.rstrip(' ').rstrip('\n')+'\n'+C)
M['V2']=('RecordLength bez provere vlasnika',KS,G+'tour.RecordLength(',B+'tour.RecordLength(')
M['V3']=('AddTransportTime bez provere vlasnika',A+'TourAuthoring/TourAuthoringService.cs',G+'tour.AddTransportTime(',B+'tour.AddTransportTime(')

ids=sys.argv[1:]
if not ids:
    for i,m in M.items(): print(i,m[0])
    print('seed','dodati redovi u seme')
    sys.exit()

env=dict(os.environ)
env.setdefault('EXPLORER_TEST_DATABASE','Host=localhost;Port=5432;Database=explorer-mutacije;Username=postgres;Password=admin')
arhiva=subprocess.run(['git','archive','HEAD','backend'],capture_output=True,check=True).stdout
with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as kopija:
    tarfile.open(fileobj=io.BytesIO(arhiva)).extractall(kopija,filter='data')
    root=pathlib.Path(kopija)/'backend'
    for i in ids:
        naziv,izmene=('dodati redovi u seme',SEED) if i=='seed' else (M[i][0],[M[i][1:]])
        orig={}
        for f,staro,novo in izmene:
            p=root/f; orig[p]=p.read_bytes()
            s=orig[p].decode('utf-8').replace('\r\n','\n')
            assert s.count(staro)==1,f'{i}: kod se promenio, izmena vise ne odgovara fajlu {f}'
            p.write_bytes(s.replace(staro,novo).encode('utf-8'))
        t=time.time()
        r=subprocess.run(['dotnet','test',X+'Tests','--nologo','-v','q','-m:2','-nodeReuse:false'],
            cwd=root,env=env,capture_output=True,text=True,encoding='utf-8',errors='replace')
        for p,raw in orig.items(): p.write_bytes(raw)
        o=r.stdout+r.stderr
        zbir=re.search(r'(?:Passed|Failed)!.*?Failed:\s*(\d+).*?Total:\s*(\d+)',o)
        if not zbir:
            print(f'[{i}] {naziv}: GRESKA PRI POKRETANJU\n{o[-1500:]}'); continue
        ishod='UHVACENA' if int(zbir[1]) else 'PREZIVELA'
        print(f'[{i}] {naziv}: {ishod}, palo {zbir[1]} od {zbir[2]} ({time.time()-t:.0f}s)')
        for ime in sorted(set(re.findall(r'(Exploration\.Tests\.[\w.]+)[^\n]*\[FAIL\]',o))): print('    -',ime)
        sys.stdout.flush()
