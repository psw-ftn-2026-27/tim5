"""Proverava dva nova testa i svih 11 mesta u modulu Games koja diraju zakazani posao.

Radi u privremenom direktorijumu, nad klonom commita b130cac, pa ne menja radni direktorijum.
Traži .NET SDK, psql i lokalni PostgreSQL sa razvojnom lozinkom iz projekta; test baze briše na kraju.
Pokretanje: python3 poslovi.py [oznake provera, npr. A B C]
"""
import subprocess,sys,os,shutil,tempfile,xml.etree.ElementTree as ET
from concurrent.futures import ThreadPoolExecutor
R=subprocess.run(['git','rev-parse','--show-toplevel'],cwd=os.path.dirname(os.path.abspath(__file__)),capture_output=True,text=True,check=True).stdout.strip()
S=os.path.realpath(tempfile.mkdtemp());  # MSBuild ne podnosi simbolički link /var na macOS-u
G='backend/Modules/Games/'
A=G+'Games.Application/'; GS=A+'GoalSetting/GoalSettingService.cs'; TP=A+'TreasureHuntPlaying/TreasureHuntPlayingService.cs'; LC=A+'LocationChallengeActivation/LocationChallengeActivationService.cs'
CT=G+'Games.Tests/Integration/GoalSetting/GoalSettingCommandTests.cs'; SD=G+'Games.Tests/Integration/Seeds/GamesJobSeed.cs'
TESTS='''
    [Fact]
    public async Task Explorer_sets_a_goal_and_its_expiry_is_scheduled_for_its_deadline()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var request = new GoalInputDto(GoalType.CollectXp, 100, FutureDeadline);

        var response = await client.PostAsJsonAsync("/api/games/goals", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.PlayerProgresses
            .Single(progress => progress.UserId == WellKnownUsers.SecondExplorer)
            .Goals.Single();
        var job = Factory.GetScheduledJob(GoalExpiryJobHandler.GoalExpiryKind, stored.Id);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, FutureDeadline));
    }

    [Fact]
    public async Task Explorer_changes_the_deadline_of_a_goal_and_its_expiry_is_moved_to_the_new_deadline()
    {
        var seeded = PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline;
        var goalId = seeded.Goals[0].Id;
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");

        var response = await client.PutAsJsonAsync($"/api/games/goals/{goalId}", new GoalChangeDto(300, FutureDeadline));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var job = Factory.GetScheduledJob(GoalExpiryJobHandler.GoalExpiryKind, goalId);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, FutureDeadline));
    }
}
'''
def edit(c,f,fn):
    s=open(f'{c}/{f}').read(); t=fn(s); assert s!=t,f; open(f'{c}/{f}','w').write(t)
def addtests(c):
    edit(c,CT,lambda s:s.replace('using Shared.Jobs.Contracts;','using Shared.Domain.Jobs;\nusing Shared.Jobs.Contracts;',1).rstrip()[:-1]+TESTS)
    edit(c,SD,lambda s:s.replace('using Games.Application.TreasureHuntPlaying;','using Games.Application.GoalSetting;\nusing Games.Application.TreasureHuntPlaying;').replace('    public static ScheduledJob[] All =>\n    [\n','''    // Still scheduled for the goal's old deadline, because it has not run yet.
    public static readonly ScheduledJob ActiveGoalPastItsDeadlineExpiry = new(
        GoalExpiryJobHandler.GoalExpiryKind,
        PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline.Goals[0].Id,
        PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline.Goals[0].Deadline,
        "920006");

    public static ScheduledJob[] All =>
    [
        ActiveGoalPastItsDeadlineExpiry,
'''))
def lines(c,sites,new):
    for f,n in sites:
        L=open(f'{c}/{f}').read().split('\n'); assert 'await _jobScheduler.' in L[n-1],(f,n); L[n-1]=new; open(f'{c}/{f}','w').write('\n'.join(L))
THROW='if (System.Environment.ProcessId > 0) throw new System.InvalidOperationException("REACHED");'
jobs=[
('A clean + 2 new tests, full suite',1,[],'',None),
('B line 35 removed',1,[(GS,35)],'','GoalSetting'),
('C line 52 removed',1,[(GS,52)],'','GoalSetting'),
('D six suspected-unchecked calls removed, existing tests, full suite',0,[(GS,35),(GS,48),(GS,52),(GS,62),(LC,107),(TP,162)],'',None),
('E five suspected-checked calls removed, existing tests',0,[(TP,66),(TP,80),(TP,102),(TP,148),(TP,152)],'','TreasureHuntPlaying'),
('F four cancels throw when reached, existing tests, full suite',0,[(GS,48),(GS,62),(LC,107),(TP,162)],THROW,None)]
def run(x):
    i,(label,t,sites,new,filt)=x; c=f'{S}/j{i}'
    subprocess.run(['git','clone','-q',R,c],check=True); subprocess.run(['git','checkout','-q','b130cac'],cwd=c,check=True)
    if t: addtests(c)
    lines(c,sites,new); trx=f'{S}/j{i}.trx'
    env=dict(os.environ,EXPLORER_TEST_DATABASE=f'Host=localhost;Port=5432;Database=mutation-j{i};Username=postgres;Password=admin',PGPASSWORD='admin')
    a=['dotnet','test',f'{c}/{G}Games.Tests/Games.Tests.csproj','--nologo','-v','q','-m:2','--disable-build-servers','--logger',f'trx;LogFileName={trx}']
    if filt: a+=['--filter','FullyQualifiedName~'+filt]
    p=subprocess.run(a,cwd=c,env=env,capture_output=True,text=True); r=f'## {label}\n'
    if os.path.exists(trx):
        ns={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}; root=ET.parse(trx).getroot(); k=root.find('.//t:Counters',ns)
        r+=f"passed {k.get('passed')} failed {k.get('failed')} total {k.get('total')}\n"
        for u in root.iterfind('.//t:UnitTestResult[@outcome="Failed"]',ns): r+='  FAIL '+u.get('testName').split('.')[-1]+'\n       '+' '.join(u.find('.//t:Message',ns).text.split())[:330]+'\n'
    else: r+=p.stdout[-1500:]
    subprocess.run(['psql','-h','localhost','-U','postgres','-qc',f'DROP DATABASE IF EXISTS "mutation-j{i}-games"'],env=env)
    shutil.rmtree(c); return r
if sys.argv[1:]: jobs=[j for j in jobs if j[0][0] in sys.argv[1:]]
with ThreadPoolExecutor(5) as e: print('\n'.join(e.map(run,enumerate(jobs))))
shutil.rmtree(S)
